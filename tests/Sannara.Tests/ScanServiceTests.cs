using System.Net;
using System.Text;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Enrichment;
using Sannara.Scoring;
using Sannara.Web;

namespace Sannara.Tests;

public class ScanServiceTests
{
    private static readonly AnalyzerSettings Settings = new(["acme-bank.example"], [], []);

    [Theory]
    [InlineData(3, 90, RiskLevel.HighRisk)]      // imitation 40 + mot appât 15 + domaine récent 35
    [InlineData(400, 55, RiskLevel.Suspicious)]  // imitation et mot appât
    public async Task AgeDuDomaine_ChangeLeScore(int days, int expectedScore, RiskLevel expectedLevel)
    {
        var incident = await ScanUrl(new FakeLookup(DateTimeOffset.UtcNow.AddDays(-days)), online: true);

        Assert.Equal(expectedScore, incident.Verdict.Score);
        Assert.Equal(expectedLevel, incident.Verdict.Level);
        Assert.Empty(incident.Coverage.NotEvaluated);
    }

    [Theory]
    [InlineData(false, 0)] // hors ligne : le réseau n'est jamais interrogé
    [InlineData(true, 1)]  // en ligne, mais date inconnue
    public async Task AgeInconnu_EstNonEvalue(bool online, int expectedCalls)
    {
        var lookup = new FakeLookup(null);

        var incident = await ScanUrl(lookup, online);

        Assert.Equal(55, incident.Verdict.Score);
        Assert.Equal("DOMAIN_RECENT_AGE", Assert.Single(incident.Coverage.NotEvaluated));
        Assert.Equal(incident.Coverage.RulesTotal - 1, incident.Coverage.RulesEvaluated);
        Assert.Equal(expectedCalls, lookup.Calls);
        Assert.Equal(expectedCalls, incident.DomainAges!.Count(a => a.Domain == "acrne-bank.example" && a.RegisteredAt is null));
    }

    [Theory]
    [InlineData("""{"events":[{"eventAction":"registration","eventDate":"2020-01-02T00:00:00Z"}]}""", 2020)]
    // Extrait d'une vraie réponse du registre des .com pour github.com.
    [InlineData("""{"objectClassName":"domain","ldhName":"GITHUB.COM","links":[{"value":"https:\/\/rdap.verisign.com\/com\/v1\/domain\/github.com"}],"entities":[{"events":[{"eventAction":"registration","eventDate":"1999-01-01T00:00:00Z"}]}],"events":[{"eventAction":"registration","eventDate":"2007-10-09T18:20:50Z"},{"eventAction":"expiration","eventDate":"2028-10-09T18:20:50Z"}]}""", 2007)]
    // Vraie réponse pour un domaine .ma, dont le registre n'a pas de service RDAP.
    [InlineData("""{"rdapConformance":["rdap_level_0"],"lang":"en","errorCode":404,"title":"No RDAP service is available for this resource"}""", null)]
    [InlineData("""{"events":[]}""", null)]
    [InlineData("pas du JSON", null)]
    public async Task ReponseRdap_EstLue(string body, int? expectedYear)
    {
        var http = new HttpClient(new FakeServer(body));

        var date = await new RdapDomainAgeLookup(http).GetRegistrationDateAsync("site.org");

        Assert.Equal(expectedYear, date?.Year);
    }

    [Fact]
    public async Task ProcessusIsole_RenvoieLaMemeAnalyse()
    {
        var worker = new WorkerClient(Settings, TimeSpan.FromSeconds(60));

        var analysis = await worker.AnalyzeAsync(ArtifactType.Url, "https://acrne-bank.example"u8.ToArray());

        Assert.Equal("URL_TYPOSQUATTING", Assert.Single(analysis.Signals).Rule);
    }

    [Fact]
    public async Task ProcessusIsole_LitUnDocumentScanne()
    {
        // Vérifie que la lecture optique fonctionne aussi à l'intérieur du bac à sable.
        var worker = new WorkerClient(Settings, TimeSpan.FromSeconds(60));
        byte[] scan = File.ReadAllBytes(Path.Combine(EvaluationTests.FindRoot(), "tests", "fichiers", "scan.pdf"));

        var analysis = await worker.AnalyzeAsync(ArtifactType.Document, scan);

        Assert.Contains("TEXT_URGENCY_COERCION", analysis.Signals.Select(s => s.Rule));
    }

    [Theory]
    [InlineData("Domain Name: exemple.ma\r\nUpdated Date: 2026-02-26T09:57:51Z\r\nCreation Date: 2015-03-06T18:35:34Z\r\n", 2015)]
    [InlineData("No match for exemple.ma\r\n", null)]
    public async Task RegistreMarocain_EstLu(string response, int? expectedYear)
    {
        using var server = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        server.Start();
        Task<string> question = AnswerOnce(server, response);

        var date = await new WhoisDomainAgeLookup("127.0.0.1", ((IPEndPoint)server.LocalEndpoint).Port)
            .GetRegistrationDateAsync("exemple.ma");

        Assert.Equal(expectedYear, date?.Year);
        Assert.Equal("exemple.ma", await question);
    }

    [Fact]
    public async Task RegistreQuiNeRaccrochePas_EstLuQuandMeme()
    {
        using var server = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        server.Start();
        var lookup = new WhoisDomainAgeLookup("127.0.0.1", ((IPEndPoint)server.LocalEndpoint).Port);

        Task<DateTimeOffset?> answer = lookup.GetRegistrationDateAsync("exemple.ma");
        using var client = await server.AcceptTcpClientAsync(); // reste ouvert jusqu'à la fin du test
        await client.GetStream().WriteAsync("Creation Date: 2015-03-06T18:35:34Z\r\nRegistrar: Test\r\n"u8.ToArray());

        Assert.Equal(2015, (await answer.WaitAsync(TimeSpan.FromSeconds(5)))?.Year);
    }

    [Theory]
    [InlineData("exemple.ma", 0, 1)]
    [InlineData("exemple.com", 1, 0)]
    public async Task Registre_DependDeLExtension(string domain, int rdapCalls, int whoisCalls)
    {
        var rdap = new FakeLookup(null);
        var whois = new FakeLookup(null);

        await new RegistryDomainAgeLookup(rdap, whois).GetRegistrationDateAsync(domain);

        Assert.Equal(rdapCalls, rdap.Calls);
        Assert.Equal(whoisCalls, whois.Calls);
    }

    private static async Task<string> AnswerOnce(System.Net.Sockets.TcpListener server, string response)
    {
        using var client = await server.AcceptTcpClientAsync();
        var stream = client.GetStream();
        string? question = await new StreamReader(stream).ReadLineAsync();
        await stream.WriteAsync(Encoding.UTF8.GetBytes(response));
        return question ?? "";
    }

    [Theory]
    [InlineData("pas une url", 60_000)]              // contenu refusé par l'analyseur
    [InlineData("https://acrne-bank.example", 0)]    // délai dépassé : processus arrêté
    public async Task ProcessusIsole_SignaleUnEchec(string url, int timeout)
    {
        var worker = new WorkerClient(Settings, TimeSpan.FromMilliseconds(timeout));

        await Assert.ThrowsAsync<UnreadableArtifactException>(
            () => worker.AnalyzeAsync(ArtifactType.Url, Encoding.UTF8.GetBytes(url)));
    }

    [Fact]
    public async Task BacASable_BloqueLesFichiersEtLeReseau()
    {
        if (!OperatingSystem.IsWindows())
            return; // le bac à sable n'existe que sous Windows

        var worker = new WorkerClient(Settings, TimeSpan.FromSeconds(60));

        Isolation isolation = await worker.GetIsolationAsync();

        Assert.True(isolation == Isolation.Full, worker.IsolationProblem);
    }

    [Fact]
    public async Task ProcessusOrdinaire_PeutLireEtSeConnecter()
    {
        // Prouve que le contrôle d'isolation sait aussi répondre « oui ».
        string file = Path.GetTempFileName();
        await File.WriteAllTextAsync(file, "contenu");
        using var server = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        server.Start();

        using var process = WorkerProcess.Start(sandboxed: false, "--check", file, ((IPEndPoint)server.LocalEndpoint).Port.ToString());
        var check = await System.Text.Json.JsonSerializer.DeserializeAsync<IsolationCheck>(process.Output);
        File.Delete(file);

        Assert.Equal(new IsolationCheck(true, true), check);
    }

    [Fact]
    public void Analyseurs_NUtilisentPasLeReseau()
    {
        var used = typeof(ArtifactAnalyzer).Assembly.GetReferencedAssemblies().Select(a => a.Name);

        Assert.DoesNotContain(used, name => name is "System.Net.Http" or "System.Net.Sockets" or "System.Net.Requests");
    }

    private static async Task<Incident> ScanUrl(IDomainAgeLookup lookup, bool online, string list = """["autre.example"]""")
    {
        string folder = Directory.CreateTempSubdirectory("sannara-tests-").FullName;
        try
        {
            var reported = new ReportedSites(new HttpClient(new FakeServer(list)), folder);
            await reported.RefreshAsync();
            return await new ScanService(new DirectClient(), lookup, new WeightedScoringEngine(), TimeProvider.System, reported)
                .ScanAsync(ArtifactType.Url, "test", "https://acrne-bank.example/login"u8.ToArray(), online);
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    [Fact]
    public async Task SiteDejaSignale_DonneUnRisqueEleve()
    {
        var incident = await ScanUrl(new FakeLookup(DateTimeOffset.UtcNow.AddDays(-400)), online: true, """["acrne-bank.example"]""");

        Assert.Equal(RiskLevel.HighRisk, incident.Verdict.Level);
        Assert.Contains("DOMAIN_REPORTED", incident.Signals.Select(s => s.Rule));
    }

    [Theory]
    [InlineData("piege.example", "piege.example")]
    [InlineData("www.login.piege.example", "piege.example")]
    [InlineData("faux.vercel.app", "faux.vercel.app")]
    [InlineData("honnete.vercel.app", null)] // le service entier n'est jamais accusé
    [InlineData("monpiege.example", null)]
    public async Task ListeDesSitesSignales_EstLue(string host, string? expected)
    {
        string folder = Directory.CreateTempSubdirectory("sannara-tests-").FullName;
        try
        {
            var reported = new ReportedSites(new HttpClient(new FakeServer("""["piege.example","vercel.app","faux.vercel.app"]""")), folder);
            Assert.False(reported.IsReady);
            await reported.RefreshAsync();
            Assert.Equal(expected, reported.Find(host));

            // Au redémarrage, la liste gardée sur le disque suffit.
            var restarted = new ReportedSites(new HttpClient(new FakeServer("en panne")), folder);
            await restarted.RefreshAsync();
            Assert.Equal(expected, restarted.Find(host));
        }
        finally { Directory.Delete(folder, recursive: true); }
    }

    /// <summary>Analyse sans processus séparé, pour des tests rapides.</summary>
    private class DirectClient : IArtifactAnalysisClient
    {
        public Task<ArtifactAnalysis> AnalyzeAsync(ArtifactType type, byte[] content, CancellationToken cancellation = default) =>
            Task.FromResult(new ArtifactAnalyzer(Settings).Analyze(type, content));

        public Task<Isolation> GetIsolationAsync() => Task.FromResult(Isolation.Partial);
    }

    private class FakeLookup(DateTimeOffset? date) : IDomainAgeLookup
    {
        public int Calls { get; private set; }

        public Task<DateTimeOffset?> GetRegistrationDateAsync(string domain, CancellationToken cancellation = default)
        {
            Calls++;
            return Task.FromResult(date);
        }
    }

    private class FakeServer(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
    }
}
