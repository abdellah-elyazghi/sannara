using System.Text.Json;
using Sannara.Analyzers;

namespace Sannara.Eval;

public static class EvalSettings
{
    /// <summary>Lit les réglages de l'application web, en remontant depuis le dossier courant.</summary>
    public static AnalyzerSettings Load(string? start = null)
    {
        for (var folder = new DirectoryInfo(start ?? Environment.CurrentDirectory); folder is not null; folder = folder.Parent)
        {
            string file = Path.Combine(folder.FullName, "src", "Sannara.Web", "appsettings.json");
            if (!File.Exists(file))
                continue;

            using var json = JsonDocument.Parse(File.ReadAllText(file));
            JsonElement settings = json.RootElement.GetProperty("Sannara");
            return new AnalyzerSettings(Read(settings, "WatchedDomains"), Read(settings, "TrustedAuthServers"), Read(settings, "TrustedSenders"));
        }

        throw new FileNotFoundException("appsettings.json est introuvable. Lancez la commande depuis le dossier Sannara.");
    }

    private static string[] Read(JsonElement settings, string name) =>
        settings.GetProperty(name).EnumerateArray().Select(e => e.GetString()!).ToArray();
}
