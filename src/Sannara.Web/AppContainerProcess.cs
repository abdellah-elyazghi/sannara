using System.Collections;
using System.ComponentModel;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

// Les fonctions de Windows ne sont cherchées que dans le dossier système : un faux fichier placé à côté du programme est ignoré.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace Sannara.Web;

/// <summary>
/// Processus enfermé dans un « AppContainer », le bac à sable de Windows utilisé par les navigateurs.
/// Il n'a accès ni aux fichiers de l'utilisateur ni au réseau. Il ne peut pas lancer d'autre programme,
/// et Windows l'arrête s'il dépasse 1 Go de mémoire.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class AppContainerProcess : WorkerProcess
{
    private const string ContainerName = "Sannara.Worker";
    private const ulong MaxMemoryBytes = 1024UL * 1024 * 1024;

    private static readonly Lazy<SecurityIdentifier> Container = new(PrepareContainer);

    private readonly AnonymousPipeServerStream _input = new(PipeDirection.Out, HandleInheritability.Inheritable);
    private readonly AnonymousPipeServerStream _output = new(PipeDirection.In, HandleInheritability.Inheritable);
    private readonly IntPtr _job;

    public AppContainerProcess(string[] arguments)
    {
        try
        {
            _job = CreateJob();
            Launch(arguments);
        }
        catch
        {
            Dispose();
            throw;
        }
        finally
        {
            // L'enfant a sa propre copie : garder la nôtre empêcherait de voir la fin du flux.
            _input.DisposeLocalCopyOfClientHandle();
            _output.DisposeLocalCopyOfClientHandle();
        }
    }

    public override Stream Input => _input;
    public override Stream Output => _output;

    protected override void Stop()
    {
        // D'abord le groupe : le fermer arrête le processus, ce qui débloque une lecture en attente.
        if (_job != IntPtr.Zero)
            CloseHandle(_job);
        _input.Dispose();
        _output.Dispose();
    }

    // ---------- Préparation ----------

    /// <summary>Crée l'identité du bac à sable et l'autorise à lire le dossier du programme, rien d'autre.</summary>
    private static SecurityIdentifier PrepareContainer()
    {
        const int alreadyExists = unchecked((int)0x800700B7);

        int result = CreateAppContainerProfile(ContainerName, ContainerName, "Analyse isolée de Sannara", IntPtr.Zero, 0, out IntPtr sid);
        if (result == alreadyExists)
            result = DeriveAppContainerSidFromAppContainerName(ContainerName, out sid);
        Marshal.ThrowExceptionForHR(result);

        var identity = new SecurityIdentifier(sid);
        FreeSid(sid);

        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        DirectorySecurity security = folder.GetAccessControl();
        security.AddAccessRule(new FileSystemAccessRule(identity, FileSystemRights.ReadAndExecute,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
        folder.SetAccessControl(security);

        return identity;
    }

    private static IntPtr CreateJob()
    {
        const int extendedLimits = 9;
        const uint oneProcess = 0x8, processMemory = 0x100, dieOnCrash = 0x400, killOnClose = 0x2000;

        IntPtr job = Check(CreateJobObject(IntPtr.Zero, null));
        var limits = new JobLimits
        {
            LimitFlags = oneProcess | processMemory | dieOnCrash | killOnClose,
            ActiveProcessLimit = 1,
            ProcessMemoryLimit = (UIntPtr)MaxMemoryBytes
        };

        if (!SetInformationJobObject(job, extendedLimits, ref limits, Marshal.SizeOf<JobLimits>()))
        {
            int error = Marshal.GetLastWin32Error();
            CloseHandle(job);
            throw new Win32Exception(error);
        }

        return job;
    }

    // ---------- Lancement ----------

    private void Launch(string[] arguments)
    {
        const int inheritedHandles = 0x00020002, securityCapabilities = 0x00020009, jobList = 0x0002000D;
        const int useStandardHandles = 0x100;
        const uint noConsole = 0x8, unicodeEnvironment = 0x400, extendedStartup = 0x80000;

        byte[] sid = new byte[Container.Value.BinaryLength];
        Container.Value.GetBinaryForm(sid, 0);

        IntPtr input = _input.ClientSafePipeHandle.DangerousGetHandle();
        IntPtr output = _output.ClientSafePipeHandle.DangerousGetHandle();

        // Ces zones mémoire doivent rester en place jusqu'à la fin du lancement.
        IntPtr sidMemory = Marshal.AllocHGlobal(sid.Length);
        IntPtr capabilities = Marshal.AllocHGlobal(Marshal.SizeOf<SecurityCapabilities>());
        IntPtr handles = Marshal.AllocHGlobal(2 * IntPtr.Size);
        IntPtr jobs = Marshal.AllocHGlobal(IntPtr.Size);
        IntPtr environment = Marshal.StringToHGlobalUni(BuildEnvironment());

        nuint size = 0;
        InitializeProcThreadAttributeList(IntPtr.Zero, 3, 0, ref size); // renvoie seulement la taille nécessaire
        IntPtr attributes = Marshal.AllocHGlobal((nint)size);
        bool initialized = false;

        try
        {
            Marshal.Copy(sid, 0, sidMemory, sid.Length);
            // Aucune capacité accordée : c'est ce qui coupe le réseau.
            Marshal.StructureToPtr(new SecurityCapabilities { AppContainerSid = sidMemory }, capabilities, false);
            Marshal.WriteIntPtr(handles, 0, input);
            Marshal.WriteIntPtr(handles, IntPtr.Size, output);
            Marshal.WriteIntPtr(jobs, _job);

            Check(initialized = InitializeProcThreadAttributeList(attributes, 3, 0, ref size));
            Check(UpdateProcThreadAttribute(attributes, 0, securityCapabilities, capabilities, (nuint)Marshal.SizeOf<SecurityCapabilities>(), IntPtr.Zero, IntPtr.Zero));
            Check(UpdateProcThreadAttribute(attributes, 0, inheritedHandles, handles, (nuint)(2 * IntPtr.Size), IntPtr.Zero, IntPtr.Zero));
            Check(UpdateProcThreadAttribute(attributes, 0, jobList, jobs, (nuint)IntPtr.Size, IntPtr.Zero, IntPtr.Zero));

            var startup = new StartupInfoEx
            {
                Size = Marshal.SizeOf<StartupInfoEx>(),
                Flags = useStandardHandles,
                StandardInput = input,
                StandardOutput = output,
                AttributeList = attributes
            };
            var command = new StringBuilder(string.Join(' ', arguments.Prepend(FilePath).Select(a => $"\"{a}\"")));

            Check(CreateProcess(FilePath, command, IntPtr.Zero, IntPtr.Zero, true,
                noConsole | unicodeEnvironment | extendedStartup, environment, AppContext.BaseDirectory, ref startup, out ProcessInformation process));

            CloseHandle(process.Thread);
            CloseHandle(process.Process);
        }
        finally
        {
            if (initialized) DeleteProcThreadAttributeList(attributes);
            foreach (IntPtr memory in new[] { attributes, sidMemory, capabilities, handles, jobs, environment })
                Marshal.FreeHGlobal(memory);
        }
    }

    /// <summary>Format attendu par Windows : NOM=valeur, triés, séparés et terminés par des zéros.</summary>
    private static string BuildEnvironment()
    {
        var variables = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry variable in Environment.GetEnvironmentVariables())
            variables[(string)variable.Key] = (string?)variable.Value ?? "";

        variables["DOTNET_GCHeapHardLimit"] = MemoryLimit;
        variables["DOTNET_EnableDiagnostics"] = "0"; // évite des fichiers interdits au bac à sable

        return string.Concat(variables.Select(v => $"{v.Key}={v.Value}\0")) + "\0";
    }

    private static void Check(bool success)
    {
        if (!success) throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private static IntPtr Check(IntPtr handle) =>
        handle != IntPtr.Zero ? handle : throw new Win32Exception(Marshal.GetLastWin32Error());

    // ---------- Fonctions et structures de Windows ----------

    [StructLayout(LayoutKind.Sequential)]
    private struct SecurityCapabilities
    {
        public IntPtr AppContainerSid, Capabilities;
        public uint CapabilityCount, Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct StartupInfoEx
    {
        public int Size;
        public IntPtr Reserved, Desktop, Title;
        public int X, Y, XSize, YSize, XCountChars, YCountChars, FillAttribute, Flags;
        public short ShowWindow, Reserved2Size;
        public IntPtr Reserved2, StandardInput, StandardOutput, StandardError, AttributeList;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        public IntPtr Process, Thread;
        public int ProcessId, ThreadId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JobLimits
    {
        public long ProcessTimeLimit, JobTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSet, MaximumWorkingSet;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass, SchedulingClass;
        public ulong ReadCount, WriteCount, OtherCount, ReadBytes, WriteBytes, OtherBytes;
        public UIntPtr ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemory, PeakJobMemory;
    }

    [DllImport("userenv.dll", CharSet = CharSet.Unicode)]
    private static extern int CreateAppContainerProfile(string name, string displayName, string description, IntPtr capabilities, uint count, out IntPtr sid);

    [DllImport("userenv.dll", CharSet = CharSet.Unicode)]
    private static extern int DeriveAppContainerSidFromAppContainerName(string name, out IntPtr sid);

    [DllImport("advapi32.dll")]
    private static extern IntPtr FreeSid(IntPtr sid);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateJobObject(IntPtr security, string? name);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetInformationJobObject(IntPtr job, int infoClass, ref JobLimits info, int length);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool InitializeProcThreadAttributeList(IntPtr list, int count, int flags, ref nuint size);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UpdateProcThreadAttribute(IntPtr list, uint flags, nint attribute, IntPtr value, nuint size, IntPtr previous, IntPtr returnSize);

    [DllImport("kernel32.dll")]
    private static extern void DeleteProcThreadAttributeList(IntPtr list);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "CreateProcessW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CreateProcess(string application, StringBuilder command, IntPtr processSecurity, IntPtr threadSecurity,
        [MarshalAs(UnmanagedType.Bool)] bool inheritHandles, uint flags, IntPtr environment, string directory,
        ref StartupInfoEx startup, out ProcessInformation process);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(IntPtr handle);
}
