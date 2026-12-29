using System.Collections.Concurrent;
using System.Text.Json;

namespace Sannara.Enrichment;

/// <summary>
/// Demande la date d'enregistrement d'un domaine au service public RDAP (successeur de WHOIS).
/// Seul le nom de domaine est envoyé, jamais le message ni l'URL complète.
/// </summary>
public class RdapDomainAgeLookup(HttpClient http) : IDomainAgeLookup
{
    // Extensions réservées aux tests : inutile d'interroger le réseau.
    private static readonly string[] ReservedSuffixes = [".example", ".test", ".invalid", ".localhost"];

    private readonly ConcurrentDictionary<string, DateTimeOffset> _cache = new();

    public async Task<DateTimeOffset?> GetRegistrationDateAsync(
        string domain, CancellationToken cancellation = default)
    {
        if (ReservedSuffixes.Any(domain.EndsWith))
            return null;
        if (_cache.TryGetValue(domain, out var known))
            return known;

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get, $"https://rdap.org/domain/{Uri.EscapeDataString(domain)}");
            request.Headers.UserAgent.ParseAdd("Sannara/1.0");
            request.Headers.Accept.ParseAdd("application/rdap+json");

            // rdap.org redirige vers le registre concerné. Une extension sans registre RDAP, comme .ma, donne 404.
            using HttpResponseMessage response = await http.SendAsync(request, cancellation);
            response.EnsureSuccessStatusCode();
            using var stream = await response.Content.ReadAsStreamAsync(cancellation);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellation);

            if (ReadRegistrationDate(json.RootElement) is DateTimeOffset date)
                return _cache[domain] = date;
        }
        // Service absent, lent ou réponse illisible : l'âge reste simplement inconnu.
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or JsonException)
        {
        }

        return null;
    }

    private static DateTimeOffset? ReadRegistrationDate(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("events", out var events)
            || events.ValueKind != JsonValueKind.Array)
            return null;

        foreach (JsonElement e in events.EnumerateArray())
        {
            if (e.ValueKind == JsonValueKind.Object
                && e.TryGetProperty("eventAction", out var action) && action.ValueEquals("registration")
                && e.TryGetProperty("eventDate", out var value)
                && value.ValueKind == JsonValueKind.String
                && value.TryGetDateTimeOffset(out var date))
                return date;
        }

        return null;
    }
}
