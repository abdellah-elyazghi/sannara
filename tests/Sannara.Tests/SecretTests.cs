using System.Text.RegularExpressions;

namespace Sannara.Tests;

/// <summary>Aucun mot de passe ni clé ne doit rester dans les fichiers du projet.</summary>
public partial class SecretTests
{
    private static readonly string[] Ignored = ["bin", "obj", ".git", ".vs", ".vscode", "bibliotheques", "mesure", "TestResults"];
    private static readonly string[] Read = [".cs", ".js", ".json", ".xml", ".yml", ".yaml", ".md", ".txt", ".html", ".cmd", ".ps1", ".csproj", ".props", ".config", ".env", ".pem", ".key"];

    [Fact]
    public void Projet_NeContientAucunSecret()
    {
        string project = FindProject();
        var found = Files(new DirectoryInfo(project))
            .Where(file => Secret().IsMatch(File.ReadAllText(file.FullName)))
            .Select(file => Path.GetRelativePath(project, file.FullName))
            .ToList();

        Assert.True(found.Count == 0, "Secret possible dans : " + string.Join(", ", found));
    }

    // Les exemples sont coupés en deux pour ne pas se signaler eux-mêmes.
    [Theory]
    [InlineData("AKIA" + "ABCDEFGHIJKLMNOP", true)]
    [InlineData("ghp_" + "abcdefghijklmnopqrstuvwxyz0123456789", true)]
    [InlineData("-----BEGIN RSA " + "PRIVATE KEY-----", true)]
    [InlineData("\"Password\"" + ": \"un-vrai-secret\"", true)]
    [InlineData("\"Password\": \"\"", false)]
    [InlineData("Sannara__Mail__Password", false)]
    public void Secret_EstReconnu(string text, bool expected) => Assert.Equal(expected, Secret().IsMatch(text));

    [GeneratedRegex("""
        \bAKIA[0-9A-Z]{16}\b
        |\b(ghp|gho|ghs)_[A-Za-z0-9]{36}\b|\bgithub_pat_\w{40,}
        |\bAIza[\w-]{35}\b
        |\bxox[abprs]-[\w-]{10,}
        |\bsk_live_\w{16,}
        |-----BEGIN\ [A-Z ]*PRIVATE\ KEY-----
        |"(Password|ApiKey|Secret|ConnectionString)"\s*:\s*"[^"]+"
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Secret();

    private static IEnumerable<FileInfo> Files(DirectoryInfo folder) => folder.EnumerateFiles()
        .Where(f => Read.Contains(f.Extension.ToLowerInvariant()))
        .Concat(folder.EnumerateDirectories().Where(d => !Ignored.Contains(d.Name)).SelectMany(Files));

    private static string FindProject()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Sannara.sln")))
            folder = folder.Parent;
        return folder?.FullName ?? throw new DirectoryNotFoundException("Sannara.sln est introuvable.");
    }
}
