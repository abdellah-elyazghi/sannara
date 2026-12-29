namespace Sannara.Domain;

/// <summary>Niveau de risque déduit du score.</summary>
public enum RiskLevel
{
    NoStrongSignal, // 0 à 29
    Suspicious,     // 30 à 69
    HighRisk        // 70 à 100
}
