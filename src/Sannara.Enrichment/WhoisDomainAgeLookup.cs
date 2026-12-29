using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Sannara.Enrichment;

/// <summary>
/// Demande la date d'enregistrement d'un domaine .ma au registre marocain, par WHOIS.
/// C'est un simple échange de texte : le nom de domaine à l'aller, une fiche au retour.
/// </summary>
/// <param name="log">Reçoit la raison d'un échec, pour le diagnostic.</param>
public partial class WhoisDomainAgeLookup(
    string server = "whois.registre.ma", int port = 43, Action<string>? log = null) : IDomainAgeLookup
{
    private const int MaxResponseBytes = 64 * 1024;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly ConcurrentDictionary<string, DateTimeOffset> _cache = new();

    public async Task<DateTimeOffset?> GetRegistrationDateAsync(
        string domain, CancellationToken cancellation = default)
    {
        // Le nom vient d'un message suspect : seul un nom de domaine simple est envoyé.
        if (!SafeDomain().IsMatch(domain))
            return null;
        if (_cache.TryGetValue(domain, out var known))
            return known;

        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        limit.CancelAfter(Timeout);

        try
        {
            // IPv4 seulement : une adresse IPv6 injoignable ferait perdre tout le temps prévu.
            using var client = new TcpClient(AddressFamily.InterNetwork);
            await client.ConnectAsync(server, port, limit.Token);
            await using NetworkStream stream = client.GetStream();
            await stream.WriteAsync(Encoding.ASCII.GetBytes(domain + "\r\n"), limit.Token);

            byte[] response = new byte[MaxResponseBytes];
            int length = 0, read;

            // Certains serveurs ne raccrochent pas : on s'arrête dès que la date est arrivée.
            while (length < response.Length && (read = await stream.ReadAsync(response.AsMemory(length), limit.Token)) > 0)
            {
                length += read;
                if (ReadCreationDate(Encoding.UTF8.GetString(response, 0, length)) is DateTimeOffset date)
                    return _cache[domain] = date;
            }

            log?.Invoke($"{server} a répondu sans date d'enregistrement ({length} octets).");
        }
        // Registre absent ou lent : l'âge reste simplement inconnu.
        catch (Exception e) when (e is SocketException or IOException or OperationCanceledException)
        {
            log?.Invoke($"{server}, port {port} : {(e is OperationCanceledException ? "aucune réponse à temps" : e.Message)}");
        }

        return null;
    }

    private static DateTimeOffset? ReadCreationDate(string response) =>
        CreationDate().Match(response) is { Success: true } match
        && DateTimeOffset.TryParse(match.Groups["date"].Value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal, out var date) ? date : null;

    [GeneratedRegex(@"^[a-z0-9-]+(\.[a-z0-9-]+)+$", RegexOptions.IgnoreCase)]
    private static partial Regex SafeDomain();

    [GeneratedRegex(@"^\s*Creation Date:\s*(?<date>\S+)[ \t]*\r?\n", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex CreationDate();
}

/// <summary>Choisit le bon registre : WHOIS pour .ma, RDAP pour les autres extensions.</summary>
public class RegistryDomainAgeLookup(IDomainAgeLookup rdap, IDomainAgeLookup moroccanWhois) : IDomainAgeLookup
{
    public Task<DateTimeOffset?> GetRegistrationDateAsync(string domain, CancellationToken cancellation = default) =>
        (domain.EndsWith(".ma", StringComparison.OrdinalIgnoreCase) ? moroccanWhois : rdap)
            .GetRegistrationDateAsync(domain, cancellation);
}
