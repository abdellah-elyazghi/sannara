using System.Buffers.Binary;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Sannara.Web;
using Sannara.Web.Accounts;

namespace Sannara.Tests;

/// <summary>Parle au vrai serveur, comme un navigateur.</summary>
public sealed class AccountTests : IDisposable
{
    private const string Password = "trois lampes vertes";
    private const string Sms = "Votre colis est bloqué. Payez 12 DH sous 24 h : https://poste-ma-colis.test";

    private readonly string _folder = Directory.CreateTempSubdirectory("sannara-tests-").FullName;
    private readonly List<WebApplication> _servers = [];

    public void Dispose()
    {
        foreach (var server in _servers)
        {
            server.StopAsync().Wait();
            ((IDisposable)server).Dispose();
        }
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task SansConnexion_RienNEstPermis()
    {
        var visitor = Visit(Start());

        Assert.False((await visitor.Get("/api/account")).Bool("signed_in"));
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.Post("/api/scan/text", new { text = Sms })).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.Send(HttpMethod.Get, "/api/incidents")).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.Send(HttpMethod.Get, "/api/incidents/export")).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.Post("/api/account/plan", new { plan = "pro" })).Status);
    }

    [Fact]
    public async Task Inscription_DemandeUneAdresseConfirmee()
    {
        var visitor = Visit(Start());
        string link = (await visitor.Post("/api/account/signup", new { name = "Sara", email = "sara@exemple.ma", password = Password })).Text("link");

        var early = await visitor.Post("/api/account/login", new { email = "sara@exemple.ma", password = Password });
        Assert.Equal("unconfirmed", early.Text("code"));

        Assert.Equal(HttpStatusCode.BadRequest, (await visitor.Post("/api/account/confirm", new { id = Parts(link).Id, token = "faux" })).Status);
        await visitor.Follow(link);
        await visitor.Login("sara@exemple.ma", Password);

        var me = await visitor.Get("/api/account");
        Assert.True(me.Bool("signed_in"));
        Assert.Equal(10, me.Json.GetProperty("plan").GetProperty("limit").GetInt32());
    }

    [Fact]
    public async Task DixAnalysesParMois_PuisAbonnement()
    {
        var sara = await SignedIn(Start(), "sara@exemple.ma");

        // Douze demandes au même instant : dix passent, jamais onze.
        var answers = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => sara.Post("/api/scan/text", new { text = Sms })));

        Assert.Equal(10, answers.Count(a => a.Status == HttpStatusCode.OK));
        Assert.Equal(2, answers.Count(a => a.Status == HttpStatusCode.PaymentRequired));
        Assert.Equal(10, (await sara.Get("/api/account")).Int("used"));

        await sara.Post("/api/account/plan", new { plan = "plus" });
        Assert.Equal(HttpStatusCode.OK, (await sara.Post("/api/scan/text", new { text = Sms })).Status);
    }

    [Fact]
    public async Task AnalyseRatee_NEstPasComptee()
    {
        var sara = await SignedIn(Start(), "sara@exemple.ma");

        Assert.Equal(HttpStatusCode.BadRequest, (await sara.Post("/api/scan/text", new { text = "http://" })).Status);

        Assert.Equal(0, (await sara.Get("/api/account")).Int("used"));
    }

    [Fact]
    public async Task Rapports_SontSeparesParCompte()
    {
        var server = Start();
        Visitor sara = await SignedIn(server, "sara@exemple.ma"), omar = await SignedIn(server, "omar@exemple.ma");
        string id = (await sara.Post("/api/scan/text", new { text = Sms })).Text("incident_id");

        Assert.Equal(1, (await sara.Get("/api/incidents")).Json.GetArrayLength());
        Assert.Equal(0, (await omar.Get("/api/incidents")).Json.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, (await omar.Send(HttpMethod.Delete, "/api/incidents/" + id)).Status);
        Assert.Equal(HttpStatusCode.OK, (await sara.Send(HttpMethod.Delete, "/api/incidents/" + id)).Status);
    }

    [Fact]
    public async Task CinqMauvaisMotsDePasse_BloquentLeCompte()
    {
        var server = Start();
        await SignedIn(server, "sara@exemple.ma");
        var thief = Visit(server);

        for (int i = 0; i < 5; i++)
            await thief.Post("/api/account/login", new { email = "sara@exemple.ma", password = "mauvais essai " + i });

        Assert.Equal(HttpStatusCode.BadRequest, (await thief.Post("/api/account/login", new { email = "sara@exemple.ma", password = Password })).Status);
    }

    [Fact]
    public async Task Reponses_NeDisentPasQuiEstInscrit()
    {
        var server = Start();
        await SignedIn(server, "sara@exemple.ma");
        var thief = Visit(server);

        string known = (await thief.Post("/api/account/login", new { email = "sara@exemple.ma", password = "mauvais essai" })).Text("error");
        string unknown = (await thief.Post("/api/account/login", new { email = "personne@exemple.ma", password = "mauvais essai" })).Text("error");
        var again = await thief.Post("/api/account/signup", new { name = "X", email = "SARA@exemple.ma", password = Password });

        Assert.Equal(known, unknown);
        Assert.Equal(HttpStatusCode.OK, again.Status);
    }

    [Fact]
    public async Task CompteNonConfirme_NePeutPasEtrePrepareParUnAutre()
    {
        // Quelqu'un inscrit l'adresse de Sara avec son propre mot de passe, puis Sara s'inscrit vraiment.
        var server = Start();
        var thief = Visit(server);
        await thief.Post("/api/account/signup", new { name = "X", email = "sara@exemple.ma", password = "le secret du voleur" });
        await SignedIn(server, "sara@exemple.ma");

        Assert.Equal(HttpStatusCode.BadRequest, (await thief.Post("/api/account/login", new { email = "sara@exemple.ma", password = "le secret du voleur" })).Status);
    }

    [Fact]
    public async Task MotDePasseOublie_ChangeLeMotDePasseUneSeuleFois()
    {
        var server = Start();
        await SignedIn(server, "sara@exemple.ma");
        var visitor = Visit(server);
        string link = (await visitor.Post("/api/account/forgot", new { email = "sara@exemple.ma" })).Text("link");
        var (id, token) = Parts(link);

        Assert.Equal(HttpStatusCode.OK, (await visitor.Post("/api/account/reset", new { id, token, password = "quatre chaises bleues" })).Status);
        Assert.Equal(HttpStatusCode.BadRequest, (await visitor.Post("/api/account/reset", new { id, token, password = "encore une tentative" })).Status);
        await visitor.Login("sara@exemple.ma", "quatre chaises bleues");
        Assert.True((await visitor.Get("/api/account")).Bool("signed_in"));
    }

    [Fact]
    public async Task DoubleVerification_DemandeUnCode()
    {
        var server = Start();
        var sara = await SignedIn(server, "sara@exemple.ma");
        string key = (await sara.Post("/api/account/two-factor/start", new { })).Text("key");
        Assert.Equal(HttpStatusCode.BadRequest, (await sara.Post("/api/account/two-factor/enable", new { code = "000000" })).Status);
        var enabled = await sara.Post("/api/account/two-factor/enable", new { code = Totp(key) });
        string recovery = enabled.Json.GetProperty("recovery_codes")[0].GetString()!;

        var phone = Visit(server);
        Assert.True((await phone.Post("/api/account/login", new { email = "sara@exemple.ma", password = Password })).Bool("needs_code"));
        Assert.False((await phone.Get("/api/account")).Bool("signed_in"));
        Assert.Equal(HttpStatusCode.OK, (await phone.Post("/api/account/login/code", new { code = Totp(key) })).Status);
        Assert.True((await phone.Get("/api/account")).Bool("signed_in"));

        // Un code de secours marche une seule fois.
        var other = Visit(server);
        foreach (var expected in new[] { HttpStatusCode.OK, HttpStatusCode.BadRequest })
        {
            await other.Post("/api/account/login", new { email = "sara@exemple.ma", password = Password });
            Assert.Equal(expected, (await other.Post("/api/account/login/code", new { code = recovery })).Status);
            await other.Post("/api/account/logout", new { });
        }
    }

    [Fact]
    public async Task Suppression_DemandeLeMotDePasseEtEffaceTout()
    {
        var sara = await SignedIn(Start(), "sara@exemple.ma");
        await sara.Post("/api/scan/text", new { text = Sms });

        Assert.Equal(HttpStatusCode.BadRequest, (await sara.Post("/api/account/delete", new { current = "mauvais essai" })).Status);
        Assert.Equal(HttpStatusCode.OK, (await sara.Post("/api/account/delete", new { current = Password })).Status);

        var database = new Database(_folder);
        foreach (string table in new[] { "accounts", "usage", "reports" })
            Assert.Equal(0L, Assert.Single(database.Query($"SELECT COUNT(*) FROM {table}", r => r.GetInt64(0))));
    }

    [Fact]
    public async Task InjectionSql_NeMarchePas()
    {
        const string attack = "x'); DROP TABLE accounts; --";
        const string always = "' OR '1'='1";
        var server = Start();
        Visitor sara = await SignedIn(server, "sara@exemple.ma"), thief = await SignedIn(server, "omar@exemple.ma");
        await sara.Post("/api/scan/text", new { text = Sms });

        await thief.Post("/api/account/name", new { name = attack });
        await thief.Post("/api/scan/text", new { text = attack });
        Assert.Equal(HttpStatusCode.NotFound, (await thief.Send(HttpMethod.Delete, "/api/incidents/" + Uri.EscapeDataString(always))).Status);
        Assert.Equal(HttpStatusCode.BadRequest, (await Visit(server).Post("/api/account/login", new { email = always, password = always })).Status);
        Assert.Equal(HttpStatusCode.BadRequest, (await thief.Post("/api/account/confirm", new { id = always, token = always })).Status);

        // Le texte de l'attaque est gardé comme un simple nom, et rien n'a disparu.
        Assert.Equal(attack, (await thief.Get("/api/account")).Text("name"));
        Assert.Equal(1, (await sara.Get("/api/incidents")).Json.GetArrayLength());
    }

    [Fact]
    public async Task AutreSite_NePeutRienDemander()
    {
        using var http = new HttpClient { BaseAddress = new Uri(Start()) };

        Assert.Equal(HttpStatusCode.Forbidden, (await http.PostAsJsonAsync("/api/account/logout", new { })).StatusCode);
    }

    [Fact]
    public async Task TropDeDemandes_SontRefusees()
    {
        var visitor = Visit(Start("--Sannara:AccountRequestsPerMinute=3"));
        for (int i = 0; i < 3; i++)
            await visitor.Post("/api/account/forgot", new { email = "personne@exemple.ma" });

        Assert.Equal(HttpStatusCode.TooManyRequests, (await visitor.Post("/api/account/forgot", new { email = "personne@exemple.ma" })).Status);
    }

    [Fact]
    public void EnLigneSansEmail_LeSiteRefuseDeDemarrer() =>
        Assert.Throws<InvalidOperationException>(() => SannaraServer.Create(["--environment=Production", "--Sannara:DataPath=" + _folder]));

    [Theory]
    [InlineData("court", false)]
    [InlineData("motdepasse123", false)]
    [InlineData("aaaaaaaaaaaaaa", false)]
    [InlineData("sara.alami2026", false)]
    [InlineData("trois lampes vertes", true)]
    public void MotDePasseFacile_EstRefuse(string password, bool accepted) =>
        Assert.Equal(accepted, PasswordRules.Check(password, "sara.alami@exemple.ma") is null);

    // ---------- Outils ----------

    private string Start(params string[] settings)
    {
        var server = SannaraServer.Create(
        [
            "--environment=Development", "--urls=http://127.0.0.1:0", "--Logging:LogLevel:Default=Error",
            "--Sannara:DataPath=" + _folder, "--Sannara:CheckDomainAge=false", "--Sannara:CheckReportedSites=false", "--Sannara:AccountRequestsPerMinute=1000",
            "--Sannara:AnalysisTimeoutSeconds=60", .. settings
        ]);
        _servers.Add(server);
        server.StartAsync().Wait();
        return server.Urls.First();
    }

    private static Visitor Visit(string address) => new(address);

    private static async Task<Visitor> SignedIn(string address, string email)
    {
        var visitor = Visit(address);
        await visitor.Follow((await visitor.Post("/api/account/signup", new { name = "Test", email, password = Password })).Text("link"));
        await visitor.Login(email, Password);
        return visitor;
    }

    private static (string Id, string Token) Parts(string link)
    {
        string[] parts = link.Split('=', 2)[1].Split('.', 2);
        return (parts[0], parts[1]);
    }

    /// <summary>Calcule le code à six chiffres comme une application d'authentification (RFC 6238).</summary>
    private static string Totp(string key)
    {
        string bits = string.Concat(key.Replace(" ", "").Select(c => Convert.ToString("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(c), 2).PadLeft(5, '0')));
        byte[] secret = bits.Chunk(8).Where(b => b.Length == 8).Select(b => Convert.ToByte(new string(b), 2)).ToArray();
        byte[] step = new byte[8];
        BinaryPrimitives.WriteInt64BigEndian(step, DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30);
#pragma warning disable CA5350 // SHA-1 est imposé par la norme des codes à six chiffres
        byte[] hash = HMACSHA1.HashData(secret, step);
#pragma warning restore CA5350
        int number = BinaryPrimitives.ReadInt32BigEndian(hash.AsSpan(hash[^1] & 15)) & int.MaxValue;
        return (number % 1_000_000).ToString("D6");
    }

    private sealed record Answer(HttpStatusCode Status, JsonElement Json)
    {
        public string Text(string name) => Json.GetProperty(name).GetString()!;
        public bool Bool(string name) => Json.GetProperty(name).GetBoolean();
        public int Int(string name) => Json.GetProperty(name).GetInt32();
    }

    private sealed class Visitor
    {
        private readonly HttpClient _http;

        public Visitor(string address)
        {
            _http = new HttpClient { BaseAddress = new Uri(address) };
            _http.DefaultRequestHeaders.Add("X-Sannara", "1");
        }

        public Task<Answer> Get(string path) => Send(HttpMethod.Get, path);

        public Task<Answer> Post(string path, object body) => Send(HttpMethod.Post, path, body);

        public Task<Answer> Login(string email, string password) => Post("/api/account/login", new { email, password });

        public Task<Answer> Follow(string link) => Post("/api/account/confirm", new { id = Parts(link).Id, token = Parts(link).Token });

        public async Task<Answer> Send(HttpMethod method, string path, object? body = null)
        {
            using var request = new HttpRequestMessage(method, path) { Content = body is null ? null : JsonContent.Create(body) };
            using var response = await _http.SendAsync(request);
            string text = await response.Content.ReadAsStringAsync();
            return new Answer(response.StatusCode, text.StartsWith('{') || text.StartsWith('[') ? JsonDocument.Parse(text).RootElement : default);
        }
    }
}
