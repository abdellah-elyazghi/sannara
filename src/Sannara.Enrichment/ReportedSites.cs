using System.Text.Json;
using Sannara.Analyzers;

namespace Sannara.Enrichment;

/// <summary>
/// Sites déjà signalés comme pièges, d'après la liste publique destroylist (licence MIT).
/// La liste est téléchargée une fois par jour et lue sur place : aucun lien analysé ne sort du serveur.
/// </summary>
public class ReportedSites(HttpClient http, string folder)
{
    private const string Source = "https://raw.githubusercontent.com/phishdestroy/destroylist/main/list.json";
    private static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

    private readonly string _file = Path.Combine(folder, "sites-signales.json");
    private volatile HashSet<string>? _sites;

    /// <summary>Faux tant que la liste n'a jamais été chargée : l'absence d'un site ne veut alors rien dire.</summary>
    public bool IsReady => _sites is not null;

    /// <summary>Renvoie le nom signalé, qui peut être celui du site ou d'un domaine au-dessus de lui.</summary>
    public string? Find(string host)
    {
        if (_sites is not HashSet<string> sites)
            return null;

        string name = host.Trim().TrimEnd('.').ToLowerInvariant();
        string main = DomainName.GetMain(name);

        while (name.Length >= main.Length)
        {
            // « vercel.app » ou « github.io » hébergent aussi des millions de sites honnêtes.
            if (sites.Contains(name) && !HostingList.IsService(name))
                return name;

            int dot = name.IndexOf('.');
            if (dot < 0)
                break;
            name = name[(dot + 1)..];
        }

        return null;
    }

    /// <summary>Relit la liste gardée sur le disque, et la télécharge si elle a plus d'un jour.</summary>
    public async Task RefreshAsync(CancellationToken cancellation = default)
    {
        bool fresh = File.Exists(_file) && DateTime.UtcNow - File.GetLastWriteTimeUtc(_file) < MaxAge;

        if (!fresh)
        {
            try
            {
                byte[] list = await http.GetByteArrayAsync(Source, cancellation);
                HashSet<string> sites = Read(list); // une réponse abîmée ne remplace pas la bonne liste
                Directory.CreateDirectory(folder);
                await File.WriteAllBytesAsync(_file, list, cancellation);
                _sites = sites;
                return;
            }
            catch when (_sites is null && File.Exists(_file))
            {
                // Pas de réseau : une liste d'hier vaut mieux que rien.
            }
        }

        _sites ??= Read(await File.ReadAllBytesAsync(_file, cancellation));
    }

    private static HashSet<string> Read(byte[] json)
    {
        string[] names = JsonSerializer.Deserialize<string[]>(json) ?? [];
        return names.Length > 0
            ? new HashSet<string>(names.Select(n => n.Trim().ToLowerInvariant()))
            : throw new JsonException("La liste est vide.");
    }
}
