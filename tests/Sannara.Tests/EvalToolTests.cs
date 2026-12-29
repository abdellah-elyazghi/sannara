using Sannara.Domain;
using Sannara.Eval;

namespace Sannara.Tests;

public sealed class EvalToolTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("sannara-eval-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Mbox_EstLuMessageParMessage()
    {
        string folder = Directory.CreateDirectory(Path.Combine(_folder, "legitime", "Takeout")).FullName;
        File.WriteAllText(Path.Combine(folder, "Mises a jour.mbox"),
            "From 1@xxx Mon Dec 28 08:00:00 +0000 2026\r\nFrom: <a@journal.example>\r\nSubject: Un\r\n\r\nBonjour\r\n>From ici\r\n\r\n" +
            "From 2@xxx Mon Dec 28 09:00:00 +0000 2026\r\nFrom: <b@journal.example>\r\nSubject: Deux\r\n\r\nAu revoir\r\n");

        var emails = EmailSource.Read(_folder).ToList();

        Assert.Equal(2, emails.Count);
        Assert.Equal("legitime/Takeout/Mises a jour.mbox#2", emails[1].Source);
        Assert.False(emails[1].IsPhishing);
        Assert.Contains("Subject: Deux", System.Text.Encoding.UTF8.GetString(emails[1].Content));
    }

    [Fact]
    public void ListeDeLiens_EstLueLigneParLigne()
    {
        File.WriteAllText(Path.Combine(_folder, "phishing-liens.txt"), "https://a.example\n\nhttps://b.example\n");

        var links = EmailSource.Read(_folder).ToList();

        Assert.Equal(2, links.Count);
        Assert.Equal(ArtifactType.Url, links[1].Type);
    }

    [Fact]
    public void ListeDeSms_EstReconnueParSonNom()
    {
        File.WriteAllText(Path.Combine(_folder, "legitime-sms.txt"), "À ce soir !\n");

        Assert.Equal(ArtifactType.Sms, EmailSource.Read(_folder).Single().Type);
    }

    [Theory]
    [InlineData("phishing/a.eml", true)]
    [InlineData("legitime-2026/b.eml", false)]
    [InlineData("rapport.md", null)]
    public void Classement_VientDuChemin(string path, bool? expected)
    {
        Assert.Equal(expected, EmailSource.GetLabel(path));
    }

    [Fact]
    public void Rapport_NeCitePasLesFichiers()
    {
        var report = new AnalysisReport(ArtifactType.Email, 35, RiskLevel.Suspicious, [new ScoredSignal("SENDER_IMPERSONATION", 35, "preuve privée")]);

        string text = EvalReport.Build([new EvalResult(1, "legitime/Objet privé.eml", false, report, [])], 0);

        Assert.Contains("message 1 : 35/100 (SENDER_IMPERSONATION)", text);
        Assert.DoesNotContain("privé", text);
    }
}
