using System.Text.Json;
using Sannara.Domain;

namespace Sannara.Scoring;

/// <summary>Transforme une liste de signaux en score explicable sur 100.</summary>
public class WeightedScoringEngine
{
    // Règle -> (type d'artefact -> points)
    private readonly Dictionary<string, Dictionary<ArtifactType, int>> _weights = LoadWeights();

    /// <summary>Règles qui peuvent augmenter le score pour ce type d'artefact.</summary>
    public IReadOnlyList<string> GetRules(ArtifactType type) =>
        _weights.Where(w => w.Value.GetValueOrDefault(type) > 0).Select(w => w.Key).ToList();

    public AnalysisReport Evaluate(ArtifactType type, IEnumerable<Signal> signals)
    {
        var scored = signals
            .DistinctBy(s => s.Rule) // une règle ne compte qu'une fois
            .Select(s => new ScoredSignal(s.Rule, GetPoints(type, s.Rule), s.Evidence))
            .ToList();

        int score = Math.Clamp(scored.Sum(s => s.Points), 0, 100);

        return new AnalysisReport(type, score, GetLevel(score), scored);
    }

    private int GetPoints(ArtifactType type, string rule)
    {
        if (_weights.TryGetValue(rule, out var byType) && byType.TryGetValue(type, out int points))
            return points;

        // Une faute de frappe doit se voir, pas donner 0 point en silence.
        throw new ArgumentException($"La règle '{rule}' n'existe pas pour le type {type}.");
    }

    private static RiskLevel GetLevel(int score) => score switch
    {
        >= 70 => RiskLevel.HighRisk,
        >= 30 => RiskLevel.Suspicious,
        _ => RiskLevel.NoStrongSignal
    };

    private static Dictionary<string, Dictionary<ArtifactType, int>> LoadWeights()
    {
        using var stream = typeof(WeightedScoringEngine).Assembly
            .GetManifestResourceStream("weights.json")
            ?? throw new InvalidOperationException("weights.json est introuvable.");

        return JsonSerializer.Deserialize<Dictionary<string, Dictionary<ArtifactType, int>>>(stream)
            ?? throw new InvalidOperationException("weights.json est vide.");
    }
}
