namespace Sannara.Domain;

/// <summary>Résultat final : le score et les preuves qui l'expliquent.</summary>
public record AnalysisReport(
    ArtifactType Type,
    int Score,
    RiskLevel Level,
    IReadOnlyList<ScoredSignal> Signals);
