using Sannara.Domain;
using Sannara.Scoring;

namespace Sannara.Tests;

public class WeightedScoringEngineTests
{
    private readonly WeightedScoringEngine _engine = new();

    [Theory]
    // Usurpation bancaire
    [InlineData(ArtifactType.Email, 90, RiskLevel.HighRisk,
        "AUTH_DMARC_FAIL", "DOMAIN_RECENT_AGE", "URL_TYPOSQUATTING", "TEXT_URGENCY_COERCION")]
    // Domaine imité et récent
    [InlineData(ArtifactType.Url, 75, RiskLevel.HighRisk,
        "URL_TYPOSQUATTING", "DOMAIN_RECENT_AGE")]
    // Newsletter légitime
    [InlineData(ArtifactType.Email, 10, RiskLevel.NoStrongSignal,
        "LINK_TEXT_MISMATCH", "REPLY_PATH_MISMATCH", "TRUSTED_SENDER")]
    // Compte légitime compromis
    [InlineData(ArtifactType.Email, 15, RiskLevel.NoStrongSignal,
        "TEXT_URGENCY_COERCION")]
    public void Evaluate_DonneLeScoreAttendu(
        ArtifactType type, int expectedScore, RiskLevel expectedLevel, params string[] rules)
    {
        var report = _engine.Evaluate(type, ToSignals(rules));

        Assert.Equal(expectedScore, report.Score);
        Assert.Equal(expectedLevel, report.Level);
    }

    [Fact]
    public void Evaluate_CompteUneRegleUneSeuleFois()
    {
        var report = _engine.Evaluate(ArtifactType.Email,
            ToSignals("URL_TYPOSQUATTING", "URL_TYPOSQUATTING"));

        Assert.Equal(20, report.Score);
        Assert.Single(report.Signals);
    }

    [Fact]
    public void Evaluate_PlafonneA100()
    {
        var report = _engine.Evaluate(ArtifactType.Url,
            ToSignals("DOMAIN_RECENT_AGE", "URL_TYPOSQUATTING", "URL_SUSPICIOUS_FORM"));

        Assert.Equal(100, report.Score); // 35 + 40 + 30 = 105
    }

    [Fact]
    public void Evaluate_NeDescendPasSousZero()
    {
        var report = _engine.Evaluate(ArtifactType.Email, ToSignals("TRUSTED_SENDER"));

        Assert.Equal(0, report.Score);
    }

    [Fact]
    public void Evaluate_RefuseUneRegleInconnue()
    {
        Assert.Throws<ArgumentException>(() =>
            _engine.Evaluate(ArtifactType.Email, ToSignals("REGLE_INCONNUE")));
    }

    private static IEnumerable<Signal> ToSignals(params string[] rules) =>
        rules.Select(rule => new Signal(rule, "preuve de test"));
}
