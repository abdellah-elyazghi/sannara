using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>Résultat commun à tous les analyseurs : ce qui a été trouvé et ce qui n'a pas pu être vérifié.</summary>
/// <remarks>Ces textes viennent d'un contenu suspect : il faut les échapper à l'affichage.</remarks>
public record ArtifactAnalysis(
    IReadOnlyList<Signal> Signals,
    IReadOnlyList<string> NotEvaluated,
    IReadOnlyList<string> Ips,
    IReadOnlyList<string> Domains,
    IReadOnlyList<string> Urls,
    IReadOnlyList<Attachment> Attachments,
    EmailDetails? Email = null);

public record Attachment(string Name, string Sha256);
