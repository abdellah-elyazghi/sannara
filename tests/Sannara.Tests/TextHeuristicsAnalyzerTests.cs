using Sannara.Analyzers;

namespace Sannara.Tests;

public class TextHeuristicsAnalyzerTests
{
    [Theory]
    [InlineData("Votre compte sera suspendu sous 24 h.")]
    [InlineData("URGENT : confirmez vos identifiants")]
    [InlineData("Dernière chance ! Vérifiez votre mot de passe")]
    [InlineData("Your account will be locked. Act now.")]
    [InlineData("Please verify your password within 24 hours")]
    [InlineData("Félicitations, vous avez gagné ! Répondez sous 24 heures")]
    [InlineData("Sua conta foi suspensa, ação necessária")]
    [InlineData("Votre com\u200Bpte sera sus\u200Bpendu, action immédiatement requise")] // caractères invisibles
    public void Pression_EstDetectee(string text)
    {
        Assert.Equal("TEXT_URGENCY_COERCION", TextHeuristicsAnalyzer.Analyze(text)?.Rule);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Réunion urgente demain à 10 h")]              // urgence seule
    [InlineData("Le virement de décembre est arrivé")]         // argent seul
    [InlineData("Voici le compte rendu de la réunion")]
    public void TexteOrdinaire_NeSignaleRien(string text)
    {
        Assert.Null(TextHeuristicsAnalyzer.Analyze(text));
    }
}
