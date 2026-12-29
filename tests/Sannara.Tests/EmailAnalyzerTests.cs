using System.Text;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Scoring;

namespace Sannara.Tests;

public class EmailAnalyzerTests
{
    private const string GoodAuth = "mx.lab.example; spf=pass; dkim=pass; dmarc=pass";

    private readonly EmailAnalyzer _analyzer = new(["acme-bank.example"], ["mx.lab.example"], ["journal.example"]);

    [Fact]
    public void EmailLegitime_NeSignaleRien()
    {
        var result = Analyze(GoodAuth, "contact@acme-bank.example",
            "<a href='https://www.acme-bank.example/compte'>acme-bank.example</a>");

        Assert.Empty(result.Signals);
        Assert.Empty(result.NotEvaluated);
    }

    [Theory]
    [InlineData("mx.lab.example; spf=fail; dkim=none; dmarc=fail")]
    [InlineData("mx.lab.example; spf=softfail; dkim=fail; dmarc=none")]
    public void AuthentificationEnEchec_EstSignalee(string auth)
    {
        var result = Analyze(auth, "contact@journal.example", "Bonjour");

        Assert.Equal("AUTH_DMARC_FAIL", Assert.Single(result.Signals).Rule);
    }

    [Theory]
    [InlineData(null)]                               // aucun résultat
    [InlineData("mx.pirate.test; dmarc=pass")]       // serveur inconnu
    [InlineData("mx.lab.example; spf=temperror; dkim=none; dmarc=temperror")] // panne passagère
    public void AuthentificationInconnue_EstNonEvaluee(string? auth)
    {
        var result = Analyze(auth, "contact@association.example", "Bonjour");

        Assert.Empty(result.Signals);
        Assert.Contains("AUTH_DMARC_FAIL", result.NotEvaluated);
        Assert.Contains("AUTH_MISSING", result.NotEvaluated);
    }

    [Theory]
    [InlineData("Reply-To: escroc@pirate.test", 1)]
    [InlineData("Reply-To: aide@support.journal.example", 0)] // sous-domaine normal
    [InlineData("Return-Path: <envoi@routeur.example>", 0)]   // prestataire d'envoi normal
    [InlineData("Reply-To: liste@groupe.example\r\nList-Id: <groupe.example>", 0)] // liste de diffusion
    public void AdresseDeReponse_EstComparee(string header, int expected)
    {
        var result = Analyze(GoodAuth, "contact@journal.example", "Bonjour", header);

        Assert.Equal(expected, result.Signals.Count(s => s.Rule == "REPLY_PATH_MISMATCH"));
    }

    [Theory]
    [InlineData("https://acme-bank.example", 1)]
    [InlineData("www.acme-<b>bank</b>.example/login", 1)] // texte coupé par une balise
    [InlineData("Cliquez ici", 0)]
    [InlineData("facture.pdf", 0)]
    [InlineData("pirate.test", 0)]
    public void TexteDuLien_EstCompareALaCible(string text, int expected)
    {
        var result = Analyze(GoodAuth, "contact@journal.example",
            $"<a href='https://pirate.test/login'>{text}</a>");

        Assert.Equal(expected, result.Signals.Count(s => s.Rule == "LINK_TEXT_MISMATCH"));
    }

    [Fact]
    public void FichierVide_EstRefuse()
    {
        Assert.Throws<FormatException>(() => _analyzer.Analyze(new MemoryStream()));
    }

    [Fact]
    public void UsurpationBancaire_DonneUnRisqueEleve()
    {
        var result = Analyze("mx.lab.example; spf=fail; dkim=none; dmarc=fail",
            "securite@acrne-bank.example",
            "<a href='https://acrne-bank.example/login'>https://acme-bank.example</a>",
            "Reply-To: escroc@pirate.test");

        var report = new WeightedScoringEngine().Evaluate(ArtifactType.Email, result.Signals);

        Assert.Equal(75, report.Score); // 30 + 10 + 20 + 15
        Assert.Equal(RiskLevel.HighRisk, report.Level);
    }

    [Theory]
    [InlineData(GoodAuth, 1)]
    [InlineData("mx.lab.example; spf=fail; dkim=none; dmarc=fail", 0)] // adresse usurpée
    public void ExpediteurDeConfiance_ExigeDmarcReussi(string auth, int expected)
    {
        var result = Analyze(auth, "contact@journal.example", "Bonjour");

        Assert.Equal(expected, result.Signals.Count(s => s.Rule == "TRUSTED_SENDER"));
    }

    [Theory]
    [InlineData("spf=none; dkim=none; dmarc=none", "AUTH_MISSING")]
    [InlineData("spf=fail; dkim=none; dmarc=none", "AUTH_DMARC_FAIL")]
    [InlineData("spf=pass; dkim=none; dmarc=none", "DMARC_ABSENT")]
    [InlineData("spf=pass; dkim=pass; dmarc=pass", null)]
    [InlineData("spf=pass; dkim=pass; dmarc=temperror", null)] // panne passagère
    public void Authentification_EstNuancee(string results, string? expected)
    {
        // Outlook n'écrit pas le nom de son serveur : il est appelé « outlook ».
        var analyzer = new EmailAnalyzer([], ["outlook"]);
        string eml = $"Authentication-Results: {results}\r\nFrom: <a@association.example>\r\nSubject: Test\r\n\r\nBonjour";

        var result = analyzer.Analyze(new MemoryStream(Encoding.UTF8.GetBytes(eml)));

        Assert.Equal(expected, result.Signals.SingleOrDefault()?.Rule);
    }

    [Theory]
    [InlineData("\"Acme Bank\" <info@pirate.test>", "SENDER_IMPERSONATION")]
    [InlineData("\"Acme-Bank Support\" <info@pirate.test>", "SENDER_IMPERSONATION")]
    [InlineData("\"Acme Bank\" <info@acme-bank.example>", null)]
    [InlineData("\"Paul de l'association\" <paul@association.example>", null)]
    [InlineData("\"Service client\" <contact@service>", "SENDER_INVALID")]
    [InlineData("\"Service client\" <>", "SENDER_INVALID")]
    public void Expediteur_EstControle(string from, string? expected)
    {
        string eml = $"Authentication-Results: {GoodAuth}\r\nFrom: {from}\r\nSubject: Test\r\n\r\nBonjour";

        var result = _analyzer.Analyze(new MemoryStream(Encoding.UTF8.GetBytes(eml)));

        Assert.Equal(expected, result.Signals.SingleOrDefault()?.Rule);
    }

    [Theory]
    [InlineData("\U0001D414\U0001D42B\U0001D420\U0001D41E\U0001D427\U0001D42D", 1)] // « Urgent » en lettres décoratives
    [InlineData("Votre com\u200Bpte", 1)]                                       // caractère invisible
    [InlineData("Votre compte \u200B", 0)]
    [InlineData("Свободный текст", 0)]                                          // vrai texte russe
    public void TexteDeguise_EstSignale(string subject, int expected)
    {
        string eml = $"Authentication-Results: {GoodAuth}\r\nFrom: <a@association.example>\r\nSubject: {subject}\r\n\r\nBonjour";

        var result = _analyzer.Analyze(new MemoryStream(Encoding.UTF8.GetBytes(eml)));

        Assert.Equal(expected, result.Signals.Count(s => s.Rule == "TEXT_OBFUSCATION"));
    }

    [Theory]
    [InlineData("To: undisclosed-recipients:;", "Bonjour", "RECIPIENTS_HIDDEN")]
    [InlineData("X-Test: 1", "<a href='https://journal.example'><img src='https://journal.example/a.png'></a>", "IMAGE_ONLY")]
    public void PresentationSuspecte_EstSignalee(string header, string html, string expected)
    {
        var result = Analyze(GoodAuth, "contact@association.example", html, header);

        Assert.Equal(expected, Assert.Single(result.Signals).Rule);
    }

    [Theory]
    [InlineData("Service \u2605", "Bonjour", "SENDER_DECORATED")]
    [InlineData("Service", "Recevez 500 \u20AC", "SUBJECT_MONEY")]
    [InlineData("Service", "Compte rendu du 12", null)]
    public void NomEtObjet_SontControles(string name, string subject, string? expected)
    {
        string eml = $"Authentication-Results: {GoodAuth}\r\nFrom: \"{name}\" <a@association.example>\r\nSubject: {subject}\r\n\r\nBonjour";

        var result = _analyzer.Analyze(new MemoryStream(Encoding.UTF8.GetBytes(eml)));

        Assert.Equal(expected, result.Signals.SingleOrDefault()?.Rule);
    }

    [Theory]
    [InlineData("<img src='data:image/png;base64,{0}'>")]
    public void QrCodeDansLeTexte_EstLu(string html)
    {
        string png = Convert.ToBase64String(File.ReadAllBytes(Path.Combine(EvaluationTests.FindRoot(), "tests", "fichiers", "qr.png")));

        var result = Analyze(GoodAuth, "contact@association.example", string.Format(html, png));

        Assert.Equal(1, result.Signals.Count(s => s.Rule == "QR_CODE_LINK"));
        Assert.Equal("https://acrne-bank.example/qr", Assert.Single(result.Urls));
    }

    [Fact]
    public void Indicateurs_SontExtraits()
    {
        var result = Analyze(GoodAuth, "contact@journal.example",
            "<a href='https://pirate.test/login'>Lien</a>",
            "Received: from pirate.test ([198.51.100.42]) by mx.lab.example with SMTP");

        Assert.Equal("198.51.100.42", Assert.Single(result.Ips));
        Assert.Equal("journal.example, pirate.test", string.Join(", ", result.Domains));
        Assert.Equal("https://pirate.test/login", Assert.Single(result.Urls));
    }

    private ArtifactAnalysis Analyze(string? auth, string from, string html, string? extraHeader = null)
    {
        var eml = new StringBuilder();
        if (auth is not null) eml.Append($"Authentication-Results: {auth}\r\n");
        if (extraHeader is not null) eml.Append($"{extraHeader}\r\n");
        eml.Append($"From: <{from}>\r\nSubject: Test\r\n");
        eml.Append("MIME-Version: 1.0\r\nContent-Type: text/html; charset=utf-8\r\n\r\n");
        eml.Append(html);

        return _analyzer.Analyze(new MemoryStream(Encoding.UTF8.GetBytes(eml.ToString())));
    }
}
