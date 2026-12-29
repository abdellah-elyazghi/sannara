namespace Sannara.Analyzers;

/// <summary>Classement des fichiers d'après leur extension.</summary>
internal static class FileTypes
{
    // Capables d'exécuter du code dès leur ouverture.
    private static readonly HashSet<string> Executable =
        ["exe", "scr", "com", "bat", "cmd", "ps1", "vbs", "js", "jse", "wsf", "hta", "lnk", "jar", "msi", "iso", "img", "html", "htm", "svg"];

    // Peuvent cacher du code, mais Sannara ne sait pas toujours les lire.
    private static readonly HashSet<string> Opaque =
        ["pdf", "doc", "docx", "docm", "xls", "xlsx", "xlsm", "ppt", "pptx", "pptm", "rtf", "one", "zip", "rar", "7z", "gz", "eml", "msg"];

    public static bool IsExecutable(string name, ReadOnlySpan<byte> content) =>
        Executable.Contains(ExtensionOf(name)) || content.StartsWith("MZ"u8);

    public static bool IsOpaque(string name) => Opaque.Contains(ExtensionOf(name));

    public static string ExtensionOf(string name) => Path.GetExtension(name).TrimStart('.').ToLowerInvariant();
}
