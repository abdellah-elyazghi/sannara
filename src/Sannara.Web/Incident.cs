using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sannara.Analyzers;
using Sannara.Domain;

namespace Sannara.Web;

// Ces classes définissent le JSON de l'API, des exports et des fichiers sauvegardés.

public record Incident(
    string SchemaVersion,
    string IncidentId,
    DateTimeOffset ReceivedAt,
    Artifact Artifact,
    Verdict Verdict,
    Coverage Coverage,
    IReadOnlyList<ScoredSignal> Signals,
    Authentication? Authentication,
    Iocs Iocs,
    IReadOnlyList<DomainAge>? DomainAges = null);

public record Artifact(ArtifactType Type, string Name, string? From, string? Subject, long SizeBytes, string Sha256);

public record Verdict(int Score, RiskLevel Level);

public record Coverage(string Mode, int RulesEvaluated, int RulesTotal, IReadOnlyList<string> NotEvaluated);

public record Iocs(
    IReadOnlyList<string> Ips,
    IReadOnlyList<string> Domains,
    IReadOnlyList<string> Urls,
    IReadOnlyList<Attachment> Attachments);

/// <param name="RegisteredAt">Date de création du domaine, ou null si le registre ne la publie pas.</param>
public record DomainAge(string Domain, DateTimeOffset? RegisteredAt);

public static class IncidentJson
{
    public static readonly JsonSerializerOptions Options = Configure(new JsonSerializerOptions());

    public static JsonSerializerOptions Configure(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.PropertyNameCaseInsensitive = true;
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
        options.Encoder = JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All); // garde les accents
        return options;
    }
}
