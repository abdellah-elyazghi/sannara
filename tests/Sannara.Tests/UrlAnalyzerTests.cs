using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Scoring;

namespace Sannara.Tests;

public class UrlAnalyzerTests
{
    private readonly UrlAnalyzer _analyzer = new(["acme-bank.example"]);

    [Theory]
    [InlineData("https://acme-bank.example/compte")]       // vrai domaine
    [InlineData("https://www.acme-bank.example")]          // vrai sous-domaine
    [InlineData("https://journal.example/actualites")]     // sans rapport
    [InlineData("https://journal.example/?mail=a@b.test")] // "@" après le domaine
    public void Analyze_NeSignaleRien(string url)
    {
        Assert.Empty(_analyzer.Analyze(url));
    }

    [Theory]
    [InlineData("https://acrne-bank.example/login")]         // rn ressemble à m
    [InlineData("https://acme-bank-login.example")]          // marque + mot
    [InlineData("https://acme-bank.example.pirate.test")]    // marque en sous-domaine
    [InlineData("https://acme-bamk.example")]                // une lettre changée
    [InlineData("https://acm\u00E9-bank.example")]           // accent ajouté
    public void Analyze_DetecteUneImitation(string url)
    {
        Signal signal = Assert.Single(_analyzer.Analyze(url));

        Assert.Equal("URL_TYPOSQUATTING", signal.Rule);
    }

    [Theory]
    [InlineData("https://\u0430cme-bank.example")]   // "a" cyrillique
    [InlineData("https://xn--cme-bank-06g.example")] // le même, en Punycode
    public void Analyze_DetecteUnAutreAlphabet(string url)
    {
        Signal signal = Assert.Single(_analyzer.Analyze(url));

        Assert.Equal("URL_HOMOGLYPH", signal.Rule);
    }

    [Theory]
    [InlineData("http://198.51.100.42/login")]
    [InlineData("https://journal.example@pirate.test/login")]
    [InlineData("https://bit.ly/abc123")]
    public void Analyze_DetecteUneFormeSuspecte(string url)
    {
        Signal signal = Assert.Single(_analyzer.Analyze(url));

        Assert.Equal("URL_SUSPICIOUS_FORM", signal.Rule);
    }

    [Theory]
    [InlineData("https://acme-bank.fr", null)]                      // version nationale de la marque
    [InlineData("https://acme-bank.tk", "DOMAIN_RISKY_TLD, URL_TYPOSQUATTING")]
    [InlineData("https://faux-site.web.app/login", "URL_FREE_HOSTING")]
    public void Analyze_JugeLExtension(string url, string? expected)
    {
        string rules = string.Join(", ", _analyzer.Analyze(url).Select(s => s.Rule));

        Assert.Equal(expected ?? "", rules);
    }

    [Theory]
    [InlineData("")]
    [InlineData("javascript://alert(1)")]
    [InlineData("ftp://journal.example")]
    public void Analyze_RefuseUneUrlInvalide(string url)
    {
        Assert.Throws<ArgumentException>(() => _analyzer.Analyze(url));
    }

    [Theory]
    // Lien réel signalé pendant les tests : il obtenait 0 avec la version 3.
    [InlineData("https://findings-contribution-watch-carefully.trycloudflare.com/ZWRiODZjOTg2NWIyMGQxODA5Y2E4NQ==/?orders=780858962", 75)]
    [InlineData("https://colis.com-track9.top/fr", 95)]               // fausse fin « .com »
    [InlineData("http://journal.example/wp-content/plugins/x/index.php", 30)]
    [InlineData("http://journal.example/acme-bank/", 0)]              // marque composée, non repérée dans un chemin
    [InlineData("http://journal.example/login", 15)]                  // une page de connexion n'est pas suspecte en soi
    [InlineData("https://www.acme-bank.example/login/verify?mail=a@b.test", 0)] // site officiel
    [InlineData("https://journal.example/wp-content/uploads/guide.pdf", 0)]
    [InlineData("https://www.12306.cn/index/", 0)]                    // vrai site au nom chiffré
    [InlineData("https://www.amtso.org/check-desktop-phishing-page/", 0)] // page de test inoffensive
    public void LienSeul_GardeSonScore(string url, int expected)
    {
        var analysis = new ArtifactAnalyzer(new(["acme-bank.example"], [], []))
            .Analyze(ArtifactType.Url, System.Text.Encoding.UTF8.GetBytes(url));

        Assert.Equal(expected, new WeightedScoringEngine().Evaluate(ArtifactType.Url, analysis.Signals).Score);
    }

    [Theory]
    [InlineData("https://www.roblox.com.py/users/1", "URL_TYPOSQUATTING")] // cette marque n'a pas de version nationale
    [InlineData("https://facebookreward.blogspot.com", "URL_FREE_HOSTING, URL_TYPOSQUATTING")]
    [InlineData("https://facebookresearch.example", "")]                  // marque collée, sans autre indice
    [InlineData("https://cloud.journal.example", "")]                     // « cloud » n'imite pas « icloud »
    public void Analyze_JugeLesMarques(string url, string expected)
    {
        var analyzer = new UrlAnalyzer(["roblox.com", "facebook.com", "icloud.com"]);

        Assert.Equal(expected, string.Join(", ", analyzer.Analyze(url).Select(r => r.Rule)));
    }

    [Theory]
    [InlineData("https://www.sendusdt-usd.vercel.app/", 45)]   // hébergeur dont les fraudeurs abusent, et mot appât
    [InlineData("https://starrt-ledgr-en.pages.dev/", 70)]     // marque maquillée sans ses voyelles
    [InlineData("https://mon-projet.github.io/", 20)]          // hébergeur gratuit surtout honnête
    [InlineData("https://leddgerr.example/", 0)]
    public void PageGratuite_EstMieuxJugee(string url, int expected)
    {
        var analysis = new ArtifactAnalyzer(new(["ledger.com"], [], []))
            .Analyze(ArtifactType.Url, System.Text.Encoding.UTF8.GetBytes(url));

        Assert.Equal(expected, new WeightedScoringEngine().Evaluate(ArtifactType.Url, analysis.Signals).Score);
    }

    [Fact]
    public void AnalyseurEtMoteur_FonctionnentEnsemble()
    {
        var signals = _analyzer.Analyze("https://acme-bank.example@acrne-bank.example/login");
        var report = new WeightedScoringEngine().Evaluate(ArtifactType.Url, signals);

        Assert.Equal(70, report.Score); // forme suspecte 30 + imitation 40
        Assert.Equal(RiskLevel.HighRisk, report.Level);
    }
}
