using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Scoring;

namespace Sannara.Tests;

/// <summary>
/// Fige le score des e-mails du dossier eval. Si un réglage change un résultat, le test échoue :
/// à vous de dire si c'est une amélioration (mettez le score à jour) ou une régression.
/// </summary>
public class EvaluationTests
{
    [Theory]
    [InlineData("phishing-01-colis.eml", 65)]
    [InlineData("phishing-02-mot-de-passe.eml", 90)]
    [InlineData("phishing-03-lettre-cyrillique.eml", 70)]
    [InlineData("phishing-04-arobase.eml", 100)]
    [InlineData("phishing-05-anglais.eml", 100)]
    [InlineData("phishing-06-fraude-au-president.eml", 0)] // limite connue
    [InlineData("legitime-01-reinitialisation.eml", 0)]
    [InlineData("legitime-02-facture.eml", 0)]
    [InlineData("legitime-03-alerte-banque.eml", 25)]
    public void Email_GardeSonScore(string file, int expected)
    {
        var analyzer = new ArtifactAnalyzer(new(["acme-bank.example"], ["mx.lab.example"], []));
        byte[] content = File.ReadAllBytes(Path.Combine(FindRoot(), "eval", "emails", file));

        var analysis = analyzer.Analyze(ArtifactType.Email, content);

        Assert.Equal(expected, new WeightedScoringEngine().Evaluate(ArtifactType.Email, analysis.Signals).Score);
    }

    internal static string FindRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Sannara.sln")))
            folder = folder.Parent;

        return folder?.FullName ?? throw new InvalidOperationException("Sannara.sln est introuvable.");
    }
}
