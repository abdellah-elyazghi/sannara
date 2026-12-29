using System.Diagnostics;

namespace Sannara.Web;

/// <summary>Processus d'analyse en cours. Le libérer l'arrête de force.</summary>
public abstract class WorkerProcess : IDisposable
{
    protected const string MemoryLimit = "0x18000000"; // 384 Mo pour .NET, en hexadécimal

    public abstract Stream Input { get; }
    public abstract Stream Output { get; }

    private int _stopped;

    /// <summary>Peut être appelé plusieurs fois, y compris par le délai maximal.</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _stopped, 1) == 0)
            Stop();
    }

    protected abstract void Stop();

    protected static string FilePath => Path.Combine(
        AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "Sannara.Worker.exe" : "Sannara.Worker");

    /// <param name="sandboxed">Vrai pour enfermer le processus. Possible seulement sous Windows.</param>
    public static WorkerProcess Start(bool sandboxed, params string[] arguments) =>
        sandboxed && OperatingSystem.IsWindows()
            ? new AppContainerProcess(arguments)
            : new OrdinaryProcess(arguments);

    /// <summary>Processus séparé, mais avec les droits de l'utilisateur.</summary>
    private sealed class OrdinaryProcess : WorkerProcess
    {
        private readonly Process _process;

        public OrdinaryProcess(string[] arguments)
        {
            var start = new ProcessStartInfo(FilePath, arguments)
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            start.Environment["DOTNET_GCHeapHardLimit"] = MemoryLimit;
            _process = Process.Start(start) ?? throw new InvalidOperationException("Sannara.Worker ne démarre pas.");
        }

        public override Stream Input => _process.StandardInput.BaseStream;
        public override Stream Output => _process.StandardOutput.BaseStream;

        protected override void Stop()
        {
            if (!_process.HasExited)
                _process.Kill(entireProcessTree: true);
            _process.Dispose();
        }
    }
}
