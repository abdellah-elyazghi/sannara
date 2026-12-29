using System.Text;
using System.Xml;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>Réglages communs aux analyseurs.</summary>
public record AnalyzerSettings(string[] WatchedDomains, string[] TrustedAuthServers, string[] TrustedSenders);

/// <summary>Le contenu soumis est illisible. Le message peut être montré à l'utilisateur.</summary>
public class UnreadableArtifactException(string message) : Exception(message);

/// <summary>Point d'entrée unique : choisit l'analyseur adapté au type d'artefact.</summary>
public class ArtifactAnalyzer(AnalyzerSettings settings)
{
    public const long MaxSizeBytes = 10 * 1024 * 1024;

    private readonly EmailAnalyzer _emails = new(
        settings.WatchedDomains, settings.TrustedAuthServers, settings.TrustedSenders);
    private readonly LinkChecker _links = new(new UrlAnalyzer(settings.WatchedDomains));
    private readonly LinkShapeAnalyzer _shapes = new(new UrlAnalyzer(settings.WatchedDomains));

    private readonly SmsLureAnalyzer _lures = new(new UrlAnalyzer(settings.WatchedDomains));

    /// <summary>Un fichier est un document d'après son contenu, sinon un e-mail (.eml ou .msg).</summary>
    public static ArtifactType DetectFileType(string fileName, byte[] content) =>
        DocumentReader.IsSupported(content) && !fileName.EndsWith(".msg", StringComparison.OrdinalIgnoreCase)
            ? ArtifactType.Document
            : ArtifactType.Email;

    public ArtifactAnalysis Analyze(ArtifactType type, byte[] content)
    {
        if (content.Length > MaxSizeBytes)
            throw new UnreadableArtifactException("Contenu trop volumineux (10 Mo maximum).");

        try
        {
            return type switch
            {
                ArtifactType.Email when OleFile.IsOle(content) => _emails.Analyze(MsgReader.Read(content), fromOutlook: true),
                ArtifactType.Email => _emails.Analyze(new MemoryStream(content)),
                ArtifactType.Document => AnalyzeDocument(content),
                ArtifactType.Sms => AnalyzeSms(Encoding.UTF8.GetString(content)),
                _ => AnalyzeUrl(Encoding.UTF8.GetString(content))
            };
        }
        catch (Exception e) when (e is FormatException or InvalidDataException or XmlException or ArgumentException)
        {
            throw new UnreadableArtifactException(type switch
            {
                ArtifactType.Email => "Ce fichier n'est pas un e-mail .eml ou .msg lisible.",
                ArtifactType.Document => "Ce fichier n'est pas un document, une image ou une archive .zip lisible.",
                ArtifactType.Sms => "Ce texte est vide.",
                _ => "Cette adresse n'est pas une URL http ou https valide."
            });
        }
    }

    private ArtifactAnalysis AnalyzeUrl(string url)
    {
        Uri uri = UrlAnalyzer.Parse(url);
        var links = new List<Link> { new(uri.OriginalString, uri.OriginalString) };

        return Build([.. _links.Check(links), .. _shapes.Analyze(uri)], [], links);
    }

    private ArtifactAnalysis AnalyzeSms(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException();

        List<Link> links = LinkExtractor.FromText(text);
        List<Signal> signals = _links.Check(links);

        foreach (Link link in links)
            if (Uri.TryCreate(link.Target, UriKind.Absolute, out Uri? uri))
                signals.AddRange(_shapes.Analyze(uri));

        if (TextHeuristicsAnalyzer.Analyze(text) is Signal pressure)
            signals.Add(pressure);

        signals.AddRange(_lures.Analyze(text, links));

        return Build(signals, [], links);
    }

    private ArtifactAnalysis AnalyzeDocument(byte[] content)
    {
        DocumentContent document = DocumentReader.Read(content);
        List<Signal> signals = _links.Check(document.Links);
        var notEvaluated = new List<string>();

        if (document.ActiveContent is string active)
            signals.Add(new Signal("DOC_ACTIVE_CONTENT", active));
        else if (!document.FullyRead)
            notEvaluated.Add("DOC_ACTIVE_CONTENT");

        if (document.Locked)
            signals.Add(new Signal("ARCHIVE_LOCKED", "archive protégée par mot de passe"));

        if (document.Text is null) // scan illisible ou document protégé
            notEvaluated.AddRange(["TEXT_URGENCY_COERCION", "LINK_TEXT_MISMATCH"]);
        else if (TextHeuristicsAnalyzer.Analyze(document.Text) is Signal pressure)
            signals.Add(pressure);

        return Build(signals, notEvaluated, document.Links);
    }

    private static ArtifactAnalysis Build(
        List<Signal> signals, List<string> notEvaluated, IReadOnlyList<Link> links) => new(
            signals.DistinctBy(s => s.Rule).ToList(),
            notEvaluated,
            LinkChecker.GetIps(links),
            LinkChecker.GetDomains(links),
            links.Select(l => l.Target).Distinct().ToList(),
            []);
}
