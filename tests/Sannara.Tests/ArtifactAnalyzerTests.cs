using System.IO.Compression;
using System.Text;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Scoring;

namespace Sannara.Tests;

/// <summary>SMS, documents et pièces jointes.</summary>
public class ArtifactAnalyzerTests
{
    private readonly ArtifactAnalyzer _analyzer = new(new(["acme-bank.example"], ["mx.lab.example"], []));

    // ---------- SMS ----------

    [Theory]
    [InlineData("Dernier rappel, réglez par carte bancaire : acrne-bank.example/colis", 75)] // 35 + 25
    [InlineData("Votre colis : https://bit.ly/abc.", 20)]
    [InlineData("Je suis en retard, commence sans moi", 0)]
    [InlineData("Écris-moi à jean@acrne-bank.example/bureau", 0)] // adresse e-mail, pas un lien
    public void Sms_DonneLeScoreAttendu(string text, int expected)
    {
        Assert.Equal(expected, Score(ArtifactType.Sms, Encoding.UTF8.GetBytes(text)));
    }

    // ---------- PDF ----------

    [Theory]
    [InlineData("<< /S /JavaScript /JS (app.alert) >>", 1)]
    [InlineData("<< /S /J#61vaScript >>", 1)]                    // nom masqué
    [InlineData("<< /S /Launch /F (calc.exe) >>", 1)]
    [InlineData("<< /Type /Page /Note (JavaScript) >>", 0)]      // simple texte
    public void Pdf_DetecteLeContenuActif(string content, int expected)
    {
        Assert.Equal(expected, Count(_analyzer.Analyze(ArtifactType.Document, Pdf(content)), "DOC_ACTIVE_CONTENT"));
    }

    [Fact]
    public void Pdf_LitAussiLesObjetsCompresses()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, CompressedPdf("<< /S /JavaScript >> << /URI (https://acrne-bank.example/a) >>"));

        Assert.Equal(1, Count(result, "DOC_ACTIVE_CONTENT"));
        Assert.Equal(1, Count(result, "URL_TYPOSQUATTING"));
    }

    [Fact]
    public void PdfChiffre_EstNonEvalue()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Pdf("<< /Encrypt 5 0 R >>"));

        Assert.Contains("DOC_ACTIVE_CONTENT", result.NotEvaluated);
    }

    // ---------- Vrais fichiers, créés avec LibreOffice ----------

    [Theory]
    [InlineData("piege.pdf", "LINK_TEXT_MISMATCH, TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")]
    [InlineData("piege.doc", "LINK_TEXT_MISMATCH, TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")]
    [InlineData("piege.docx", "LINK_TEXT_MISMATCH, TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")]
    [InlineData("piege.xls", "TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")]
    [InlineData("piege.zip", "DOC_ACTIVE_CONTENT, LINK_TEXT_MISMATCH, TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")] // un .docx et un .exe
    [InlineData("scan.pdf", "QR_CODE_LINK, TEXT_URGENCY_COERCION, URL_TYPOSQUATTING")]                           // lecture optique
    public void VraiDocument_EstLuEnEntier(string file, string expected)
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Fichier(file));

        Assert.Equal(expected, string.Join(", ", result.Signals.Select(s => s.Rule).Order()));
        Assert.Empty(result.NotEvaluated);
    }

    [Fact]
    public void QrCode_EstLuDansUneImage()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Fichier("qr.png"));

        Assert.Equal(1, Count(result, "QR_CODE_LINK"));
        Assert.Equal(1, Count(result, "URL_TYPOSQUATTING"));
    }

    [Fact]
    public void ArchiveProtegee_EstSignaleeEtNonEvaluee()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Fichier("protegee.zip"));

        Assert.Equal("ARCHIVE_LOCKED", Assert.Single(result.Signals).Rule);
        Assert.Contains("DOC_ACTIVE_CONTENT", result.NotEvaluated);
    }

    [Fact]
    public void ArchivesEmboitees_SontOuvertesJusquALaLimite()
    {
        byte[] two = ZipOf("b.zip", ZipOf("facture.exe", "contenu"u8.ToArray()));
        byte[] six = Enumerable.Range(0, 5).Aggregate(ZipOf("facture.exe", "contenu"u8.ToArray()), (inner, _) => ZipOf("a.zip", inner));

        Assert.Equal(1, Count(_analyzer.Analyze(ArtifactType.Document, two), "DOC_ACTIVE_CONTENT"));
        Assert.Contains("DOC_ACTIVE_CONTENT", _analyzer.Analyze(ArtifactType.Document, six).NotEvaluated);
    }

    private static byte[] Fichier(string name) =>
        File.ReadAllBytes(Path.Combine(EvaluationTests.FindRoot(), "tests", "fichiers", name));

    private static byte[] ZipOf(string name, byte[] content)
    {
        using var data = new MemoryStream();
        using (var archive = new ZipArchive(data, ZipArchiveMode.Create, leaveOpen: true))
        using (Stream entry = archive.CreateEntry(name).Open())
            entry.Write(content);
        return data.ToArray();
    }

    // ---------- Outlook ----------

    [Fact]
    public void Msg_EstAnalyseCommeUnEmail()
    {
        byte[] msg = Msg("From: Acme Bank <info@pirate.test>\r\nSubject: Votre dossier\r\nContent-Type: text/html\r\n");

        var result = _analyzer.Analyze(ArtifactType.Email, msg);

        Assert.Equal("Votre dossier", result.Email?.Subject);
        Assert.Equal(1, Count(result, "SENDER_IMPERSONATION"));
        Assert.Equal(1, Count(result, "TEXT_URGENCY_COERCION"));
        Assert.Equal("facture.exe", Assert.Single(result.Attachments).Name);
        Assert.Equal(1, Count(result, "DOC_ACTIVE_CONTENT"));
    }

    [Fact]
    public void MsgSansExpediteur_NEstPasSuspect()
    {
        var result = _analyzer.Analyze(ArtifactType.Email, Msg(headers: null));

        Assert.Equal(0, Count(result, "SENDER_INVALID"));
        Assert.Contains("SENDER_INVALID", result.NotEvaluated);
    }

    [Theory]
    [InlineData("message.msg", ArtifactType.Email)]
    [InlineData("rapport.doc", ArtifactType.Document)]
    public void TypeDeFichier_EstReconnu(string name, ArtifactType expected)
    {
        Assert.Equal(expected, ArtifactAnalyzer.DetectFileType(name, Msg(null)));
    }

    // ---------- Office ----------

    [Fact]
    public void Word_DetecteMacroEtLienTrompeur()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Word("https://pirate.test/x", "www.acme-bank.example", macro: true));

        Assert.Equal(1, Count(result, "DOC_ACTIVE_CONTENT"));
        Assert.Equal(1, Count(result, "LINK_TEXT_MISMATCH"));
        Assert.Equal("https://pirate.test/x", Assert.Single(result.Urls));
    }

    [Fact]
    public void WordOrdinaire_NeSignaleRien()
    {
        var result = _analyzer.Analyze(ArtifactType.Document, Word("https://journal.example", "Le journal", macro: false));

        Assert.Empty(result.Signals);
        Assert.Empty(result.NotEvaluated);
    }

    [Fact]
    public void BombeDeDecompression_EstNonEvaluee()
    {
        // 100 Mo de vide, qui ne pèsent presque rien une fois compressés.
        var result = _analyzer.Analyze(ArtifactType.Document, Zip(
            ("[Content_Types].xml", "<Types/>"), ("word/document.xml", new string(' ', 100_000_000))));

        Assert.Contains("DOC_ACTIVE_CONTENT", result.NotEvaluated);
    }

    // ---------- Contenus refusés ----------

    [Theory]
    [InlineData(ArtifactType.Document, "du texte")]
    [InlineData(ArtifactType.Document, "PK\u0003\u0004abîmé")]
    [InlineData(ArtifactType.Email, "")]
    [InlineData(ArtifactType.Sms, "   ")]
    [InlineData(ArtifactType.Url, "pas une url")]
    public void ContenuIllisible_EstRefuse(ArtifactType type, string content)
    {
        Assert.Throws<UnreadableArtifactException>(() => _analyzer.Analyze(type, Encoding.UTF8.GetBytes(content)));
    }

    [Fact]
    public void ContenuTropGros_EstRefuse()
    {
        Assert.Throws<UnreadableArtifactException>(
            () => _analyzer.Analyze(ArtifactType.Email, new byte[ArtifactAnalyzer.MaxSizeBytes + 1]));
    }

    // ---------- Pièces jointes ----------

    [Theory]
    [InlineData("facture.pdf", "%PDF-1.7 << /S /JavaScript >>", 1, 0)]
    [InlineData("facture.pdf", "%PDF-1.7 << /Type /Page >>", 0, 0)]
    [InlineData("facture.pdf.exe", "peu importe", 1, 0)]
    [InlineData("archive.zip", "illisible", 0, 1)] // pas trouvé, mais pas vérifié non plus
    [InlineData("photo.jpg", "image", 0, 0)]
    public void PieceJointe_EstInspectee(string name, string content, int signals, int notEvaluated)
    {
        string eml = $"""
            From: <contact@association.example>
            Subject: Test
            MIME-Version: 1.0
            Content-Type: application/octet-stream
            Content-Disposition: attachment; filename="{name}"

            {content}
            """;

        var result = _analyzer.Analyze(ArtifactType.Email, Encoding.UTF8.GetBytes(eml));

        Assert.Equal(signals, Count(result, "DOC_ACTIVE_CONTENT"));
        Assert.Equal(notEvaluated, result.NotEvaluated.Count(r => r == "DOC_ACTIVE_CONTENT"));
        Assert.Equal(name, Assert.Single(result.Attachments).Name);
    }

    // ---------- Outils ----------

    private int Score(ArtifactType type, byte[] content) =>
        new WeightedScoringEngine().Evaluate(type, _analyzer.Analyze(type, content).Signals).Score;

    private static int Count(ArtifactAnalysis result, string rule) => result.Signals.Count(s => s.Rule == rule);

    private static byte[] Pdf(string content) => Encoding.Latin1.GetBytes($"%PDF-1.7\n1 0 obj\n{content}\nendobj\n%%EOF");

    private static byte[] CompressedPdf(string content)
    {
        using var data = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionLevel.Optimal, leaveOpen: true))
            zlib.Write(Encoding.Latin1.GetBytes(content));

        return [.. "%PDF-1.7\n1 0 obj\n<< /Type /ObjStm /Filter /FlateDecode >>\nstream\n"u8, .. data.ToArray(), .. "\nendstream\nendobj\n"u8];
    }

    /// <summary>Fabrique un petit message Outlook.</summary>
    private static byte[] Msg(string? headers)
    {
        using var data = new MemoryStream();
        using (var root = OpenMcdf.RootStorage.Create(data, flags: OpenMcdf.StorageModeFlags.LeaveOpen))
        {
            Write(root, "__properties_version1.0", new byte[32]);
            if (headers is not null) Write(root, "__substg1.0_007D001F", Encoding.Unicode.GetBytes(headers));
            Write(root, "__substg1.0_1000001F", Encoding.Unicode.GetBytes("Votre compte sera suspendu sous 24 h."));

            var attachment = root.CreateStorage("__attach_version1.0_#00000000");
            Write(attachment, "__substg1.0_3707001F", Encoding.Unicode.GetBytes("facture.exe"));
            Write(attachment, "__substg1.0_37010102", "contenu"u8.ToArray());
        }
        return data.ToArray();

        static void Write(OpenMcdf.Storage storage, string name, byte[] content)
        {
            using var stream = storage.CreateStream(name);
            stream.Write(content);
        }
    }

    private static byte[] Word(string target, string text, bool macro)
    {
        const string office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        var files = new List<(string, string)>
        {
            ("[Content_Types].xml", "<Types/>"),
            ("word/_rels/document.xml.rels",
                $"<Relationships><Relationship Id=\"r1\" Type=\"{office}/hyperlink\" Target=\"{target}\" TargetMode=\"External\"/></Relationships>"),
            ("word/document.xml",
                $"<w:document xmlns:w=\"w\" xmlns:r=\"{office}\"><w:p><w:hyperlink r:id=\"r1\"><w:t>{text}</w:t></w:hyperlink></w:p></w:document>")
        };
        if (macro) files.Add(("word/vbaProject.bin", "macro"));

        return Zip([.. files]);
    }

    private static byte[] Zip(params (string Name, string Content)[] files)
    {
        using var data = new MemoryStream();
        using (var archive = new ZipArchive(data, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in files)
            {
                using var writer = new StreamWriter(archive.CreateEntry(name).Open());
                writer.Write(content);
            }
        }
        return data.ToArray();
    }
}
