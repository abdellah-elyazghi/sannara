using Microsoft.AspNetCore.DataProtection;
using Sannara.Domain;
using Sannara.Web;
using Sannara.Web.Accounts;

namespace Sannara.Tests;

public sealed class IncidentStoreTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("sannara-tests-").FullName;
    private readonly EphemeralDataProtectionProvider _protection = new();

    public IncidentStoreTests()
    {
        foreach (string id in new[] { "sara", "omar" })
            new AccountStore(new Database(_folder), _protection)
                .CreateAsync(new Account { Id = id, NormalizedEmail = id }, default).Wait();
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Rapport_SurvitAuRedemarrage()
    {
        Open().Add("sara", Create("INC-1", DateTimeOffset.UtcNow));

        Incident incident = Assert.Single(Open().GetAll("sara"));

        Assert.Equal(RiskLevel.HighRisk, incident.Verdict.Level);
        Assert.Equal(2015, Assert.Single(incident.DomainAges!).RegisteredAt?.Year);
    }

    [Fact]
    public void Rapport_ResteInvisibleAuxAutresComptes()
    {
        Open().Add("sara", Create("INC-1", DateTimeOffset.UtcNow));

        Assert.Empty(Open().GetAll("omar"));
        Assert.False(Open().Delete("omar", "INC-1"));
        Assert.Equal(0, Open().DeleteAll("omar"));
        Assert.Single(Open().GetAll("sara"));
    }

    [Fact]
    public void Rapport_EstChiffreDansLaBase()
    {
        Open().Add("sara", Create("INC-1", DateTimeOffset.UtcNow));

        string content = Assert.Single(new Database(_folder).Query("SELECT content FROM reports", r => r.GetString(0)));

        Assert.DoesNotContain("exemple.ma", content);
        Assert.DoesNotContain("verdict", content);
    }

    [Fact]
    public void RapportTropAncien_EstEfface()
    {
        Open().Add("sara", Create("INC-1", DateTimeOffset.UtcNow.AddDays(-31)));

        Assert.Empty(Open().GetAll("sara"));
        Assert.Equal(1, Open().DeleteExpired());
    }

    [Fact]
    public void Suppression_EffaceUnRapportOuTous()
    {
        var store = Open();
        foreach (string id in new[] { "INC-1", "INC-2", "INC-3" })
            store.Add("sara", Create(id, DateTimeOffset.UtcNow));

        Assert.True(store.Delete("sara", "INC-1"));
        Assert.False(store.Delete("sara", "INC-1"));
        Assert.Equal(2, store.DeleteAll("sara"));
        Assert.Empty(store.GetAll("sara"));
    }

    [Fact]
    public void RapportAbime_EstIgnore()
    {
        Open().Add("sara", Create("INC-1", DateTimeOffset.UtcNow));
        new Database(_folder).Execute("UPDATE reports SET content = 'abîmé'");

        Assert.Empty(Open().GetAll("sara"));
    }

    private IncidentStore Open() => new(new Database(_folder), _protection, new SannaraOptions(), TimeProvider.System);

    private static Incident Create(string id, DateTimeOffset receivedAt) => new(
        "1.0", id, receivedAt,
        new Artifact(ArtifactType.Url, "test", null, null, 1, "00"),
        new Verdict(85, RiskLevel.HighRisk),
        new Coverage("offline", 1, 1, []), [], null, new Iocs([], [], [], []),
        [new DomainAge("exemple.ma", new DateTimeOffset(2015, 3, 6, 0, 0, 0, TimeSpan.Zero))]);
}
