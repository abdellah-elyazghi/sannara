using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml;
using MimeKit;
using MimeKit.Cryptography;
using MimeKit.Text;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>Lit un fichier .eml de façon statique : rien n'est exécuté ni téléchargé.</summary>
public partial class EmailAnalyzer
{
    private readonly LinkChecker _links;
    private readonly BrandList _brands;
    private readonly HashSet<string> _trustedAuthServers;
    private readonly HashSet<string> _trustedSenders;

    /// <param name="watchedDomains">Domaines officiels à protéger.</param>
    /// <param name="trustedAuthServers">
    /// Vos serveurs de réception, ex. "mx.lab.example". Seuls leurs résultats SPF/DKIM/DMARC
    /// sont crus, car un attaquant peut écrire de faux résultats dans son message.
    /// </param>
    /// <param name="trustedSenders">Domaines d'expéditeurs habituels, qui réduisent le score.</param>
    public EmailAnalyzer(
        IEnumerable<string> watchedDomains,
        IEnumerable<string> trustedAuthServers,
        IEnumerable<string>? trustedSenders = null)
    {
        _brands = new BrandList(watchedDomains);
        _links = new LinkChecker(new UrlAnalyzer(watchedDomains));
        _trustedAuthServers = new(trustedAuthServers, StringComparer.OrdinalIgnoreCase);
        _trustedSenders = new(trustedSenders ?? [], StringComparer.OrdinalIgnoreCase);
    }

    public ArtifactAnalysis Analyze(Stream eml)
    {
        var options = new ParserOptions { MaxMimeDepth = 20 };
        MimeMessage message = MimeMessage.Load(options, eml);

        return Analyze(message, fromOutlook: false);
    }

    /// <param name="fromOutlook">Un .msg interne ou brouillon peut ne pas avoir d'expéditeur : ce n'est pas suspect.</param>
    internal ArtifactAnalysis Analyze(MimeMessage message, bool fromOutlook)
    {
        if (message.Headers.Count == 0)
            throw new FormatException("Ce fichier n'est pas un e-mail.");

        var signals = new List<Signal>();
        var notEvaluated = new List<string>();
        string? fromDomain = message.From.Mailboxes.FirstOrDefault()?.Domain;
        AuthenticationResults? auth = FindTrustedResults(message);
        List<Link> links = LinkExtractor.Extract(message);
        var attachments = new List<Attachment>();

        CheckAttachments(message, attachments, links, signals, notEvaluated);
        links.AddRange(LinkExtractor.FindInlineImages(message.HtmlBody).SelectMany(ImageReader.FindQrLinks));
        CheckAuthentication(auth, fromDomain, signals, notEvaluated);
        CheckReplyPath(message, fromDomain, signals, notEvaluated);
        CheckStructure(message, links, signals);
        CheckSender(message, fromDomain, fromOutlook, signals, notEvaluated);
        // Le domaine de l'expéditeur peut lui aussi être une imitation.
        if (DomainName.IsValid(fromDomain))
            signals.AddRange(_links.CheckUrl("http://" + fromDomain));

        signals.AddRange(_links.Check(links));

        if (TextHeuristicsAnalyzer.Analyze(GetText(message)) is Signal pressure)
            signals.Add(pressure);
        if (TextHeuristicsAnalyzer.AnalyzeSubject(message.Subject ?? "") is Signal subject)
            signals.Add(subject);

        List<string> domains = LinkChecker.GetDomains(links);
        if (DomainName.IsValid(fromDomain))
            domains = domains.Prepend(fromDomain!.ToLowerInvariant()).Distinct().ToList();

        return new ArtifactAnalysis(
            signals.DistinctBy(s => s.Rule).ToList(),
            notEvaluated,
            GetRelayIps(message).Union(LinkChecker.GetIps(links)).ToList(),
            domains,
            links.Select(l => l.Target).Distinct().ToList(),
            attachments,
            new EmailDetails(
                message.From.ToString(),
                message.Subject ?? "",
                new Authentication(
                    Describe(GetResults(auth, "spf")),
                    Describe(GetResults(auth, "dkim")),
                    Describe(GetResults(auth, "dmarc")),
                    auth is null ? null : GetServerName(auth))));
    }

    private void CheckAuthentication(
        AuthenticationResults? results, string? fromDomain, List<Signal> signals, List<string> notEvaluated)
    {
        string[] dmarc = GetResults(results, "dmarc");
        string[] spf = GetResults(results, "spf");
        string[] dkim = GetResults(results, "dkim");

        if (dmarc.Contains("pass"))
        {
            // La réduction exige DMARC réussi : sinon l'adresse a pu être usurpée.
            if (fromDomain is not null && _trustedSenders.Contains(DomainName.GetMain(fromDomain)))
                signals.Add(new Signal("TRUSTED_SENDER", $"{fromDomain} est un expéditeur de confiance vérifié"));
            return;
        }

        string detail = $"SPF : {Describe(spf)}, DKIM : {Describe(dkim)}";

        if (dmarc.Contains("fail"))
        {
            signals.Add(new Signal("AUTH_DMARC_FAIL", $"DMARC en échec ({detail})"));
            return;
        }

        // Pas de politique DMARC : une seule des deux méthodes réussie suffit, mais elle ne prouve pas
        // que l'adresse affichée est la vraie. Presque tous les expéditeurs sérieux publient DMARC.
        if (spf.Contains("pass") || dkim.Contains("pass"))
        {
            if (!IsTemporary(dmarc))
                signals.Add(new Signal("DMARC_ABSENT", $"le domaine de l'expéditeur ne se protège pas contre l'usurpation ({detail})"));
            return;
        }

        if (spf.Length == 0 || dkim.Length == 0 || IsTemporary(spf) || IsTemporary(dkim))
        {
            notEvaluated.AddRange(["AUTH_DMARC_FAIL", "AUTH_MISSING", "DMARC_ABSENT"]);
            return;
        }

        bool failed = spf.Contains("fail") || spf.Contains("softfail") || dkim.Contains("fail");
        signals.Add(failed
            ? new Signal("AUTH_DMARC_FAIL", $"aucune méthode ne réussit ({detail})")
            : new Signal("AUTH_MISSING", $"l'expéditeur ne prouve pas son identité ({detail})"));
    }

    private AuthenticationResults? FindTrustedResults(MimeMessage message)
    {
        // Le serveur qui reçoit ajoute son en-tête en haut : seul le premier compte.
        Header? header = message.Headers
            .FirstOrDefault(h => h.Id == HeaderId.AuthenticationResults);

        if (header is null || !AuthenticationResults.TryParse(header.RawValue, out var results))
            return null;

        return _trustedAuthServers.Contains(GetServerName(results)) ? results : null;
    }

    // Outlook et Microsoft 365 n'écrivent pas toujours leur nom : on les appelle « outlook ».
    private static string GetServerName(AuthenticationResults results)
    {
        string? name = results.AuthenticationServiceIdentifier;
        return string.IsNullOrEmpty(name) || name.EndsWith(".microsoft.com") ? "outlook" : name;
    }

    private static string[] GetResults(AuthenticationResults? results, string method) =>
        results?.Results
            .Where(r => string.Equals(r.Method, method, StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Result.ToLowerInvariant())
            .ToArray() ?? [];

    // Panne passagère du serveur : on ne peut rien en conclure.
    private static bool IsTemporary(string[] results) => results.Contains("temperror");

    private static string Describe(string[] results) =>
        results.Length == 0 ? "absent" : string.Join(", ", results);

    private void CheckSender(MimeMessage message, string? fromDomain, bool fromOutlook, List<Signal> signals, List<string> notEvaluated)
    {
        string name = message.From.Mailboxes.FirstOrDefault()?.Name ?? "";

        // Un message normal a un seul expéditeur, avec une adresse complète.
        if (fromOutlook && message.From.Count == 0)
            notEvaluated.AddRange(["SENDER_INVALID", "SENDER_IMPERSONATION"]);
        else if (message.From.Mailboxes.Count() != 1 || !DomainName.IsValid(fromDomain))
            signals.Add(new Signal("SENDER_INVALID", $"adresse d'expéditeur absente, multiple ou invalide ({message.From})"));

        if (!notEvaluated.Contains("SENDER_IMPERSONATION") && _brands.FindImpersonated(name, fromDomain ?? "") is string brand)
            signals.Add(new Signal("SENDER_IMPERSONATION",
                $"le nom affiché « {name} » cite {brand}, mais l'adresse vient de {fromDomain ?? "nulle part"}"));

        if (TextObfuscation.Find($"{name} {message.Subject}\n{message.TextBody}") is string trick)
            signals.Add(new Signal("TEXT_OBFUSCATION", trick));
    }

    /// <summary>Présentation typique des envois frauduleux en masse.</summary>
    private static void CheckStructure(MimeMessage message, List<Link> links, List<Signal> signals)
    {
        const int shortText = 200;

        string recipients = message.Headers[HeaderId.To] ?? "";
        if (recipients.Contains("undisclosed", StringComparison.OrdinalIgnoreCase))
            signals.Add(new Signal("RECIPIENTS_HIDDEN", "destinataires masqués"));

        // Le message est une image cliquable : les filtres ne peuvent pas lire son texte.
        if (message.HtmlBody is string html && links.Count > 0
            && html.Contains("<img", StringComparison.OrdinalIgnoreCase)
            && new HtmlToText().Convert(html).Count(char.IsLetterOrDigit) < shortText)
            signals.Add(new Signal("IMAGE_ONLY", "presque aucun texte : le message est une image avec un lien"));

        if (Money().IsMatch(message.Subject ?? ""))
            signals.Add(new Signal("SUBJECT_MONEY", "somme d'argent dans l'objet"));

        string name = message.From.Mailboxes.FirstOrDefault()?.Name ?? "";
        if (Decoration().IsMatch(name))
            signals.Add(new Signal("SENDER_DECORATED", $"symbole ou emoji dans le nom d'expéditeur ({name})"));
    }

    [GeneratedRegex(@"[$€£]\s?\d|\d\s?[$€£]|\bbitcoins?\b|\bbtc\b", RegexOptions.IgnoreCase)]
    private static partial Regex Money();

    // Emojis (codés sur deux caractères), symboles et marques déposées.
    [GeneratedRegex(@"[\uD83C-\uD83E][\uDC00-\uDFFF]|[\u2600-\u27BF™®©]")]
    private static partial Regex Decoration();

    private static void CheckReplyPath(
        MimeMessage message, string? fromDomain, List<Signal> signals, List<string> notEvaluated)
    {
        if (string.IsNullOrEmpty(fromDomain))
        {
            notEvaluated.Add("REPLY_PATH_MISMATCH");
            return;
        }

        string? replyTo = message.ReplyTo.Mailboxes.FirstOrDefault()?.Domain;
        // Return-Path n'est pas comparé : les listes et les prestataires d'envoi y mettent leur propre domaine.
        if (!string.IsNullOrEmpty(replyTo) && !DomainName.AreRelated(replyTo, fromDomain)
            && !message.Headers.Contains(HeaderId.ListId) && !message.Headers.Contains(HeaderId.ListPost))
            signals.Add(new Signal("REPLY_PATH_MISMATCH",
                $"Reply-To ({replyTo}) différent de l'expéditeur ({fromDomain})"));
    }

    private static string GetText(MimeMessage message)
    {
        // Les deux versions du corps sont lues : la version texte peut être un leurre inoffensif.
        string html = message.HtmlBody is string body ? new HtmlToText().Convert(body) : "";
        return $"{message.Subject}\n{message.TextBody}\n{html}";
    }

    private static void CheckAttachments(
        MimeMessage message, List<Attachment> attachments, List<Link> links,
        List<Signal> signals, List<string> notEvaluated)
    {
        bool unreadable = false;

        foreach (MimePart part in message.BodyParts.OfType<MimePart>())
        {
            // Les images intégrées au texte n'ont pas toujours de nom.
            bool isFile = part.IsAttachment || part.FileName is not null;
            if (part.Content is null || !(isFile || part.ContentType.IsMimeType("image", "*")))
                continue;

            using var content = new MemoryStream();
            part.Content.DecodeTo(content); // décodage en mémoire, aucune ouverture
            byte[] data = content.ToArray();
            string name = part.FileName ?? "sans nom";

            if (isFile)
                attachments.Add(new Attachment(name, Convert.ToHexStringLower(SHA256.HashData(data))));
            unreadable |= !TryInspect(name, data, links, signals);
        }

        if (unreadable && !signals.Any(s => s.Rule == "DOC_ACTIVE_CONTENT"))
            notEvaluated.Add("DOC_ACTIVE_CONTENT");
    }

    /// <summary>Renvoie faux si la pièce jointe peut cacher du code mais n'a pas pu être lue.</summary>
    private static bool TryInspect(string name, byte[] data, List<Link> links, List<Signal> signals)
    {
        if (FileTypes.IsExecutable(name, data))
        {
            signals.Add(new Signal("DOC_ACTIVE_CONTENT", $"{name} : fichier capable d'exécuter du code"));
            return true;
        }

        if (ImageReader.IsImage(data))
        {
            links.AddRange(ImageReader.FindQrLinks(data));
            return true;
        }

        if (!DocumentReader.IsSupported(data) || FileTypes.ExtensionOf(name) == "msg")
            return !FileTypes.IsOpaque(name);

        try
        {
            DocumentContent document = DocumentReader.Read(data);
            links.AddRange(document.Links);

            if (document.Locked)
                signals.Add(new Signal("ARCHIVE_LOCKED", $"{name} : archive protégée par mot de passe"));
            if (document.ActiveContent is string active)
                signals.Add(new Signal("DOC_ACTIVE_CONTENT", $"{name} : {active}"));

            return document.FullyRead;
        }
        catch (Exception e) when (e is FormatException or InvalidDataException or XmlException)
        {
            return false;
        }
    }

    // Adresses publiques citées par les serveurs relais. L'expéditeur peut en falsifier une partie.
    private static List<string> GetRelayIps(MimeMessage message) =>
        message.Headers
            .Where(h => h.Id == HeaderId.Received)
            .SelectMany(h => BracketedIp().Matches(h.Value))
            .Select(m => m.Groups["ip"].Value)
            .Where(ip => IPAddress.TryParse(ip, out var address) && !IsPrivate(address))
            .Distinct()
            .ToList();

    private static bool IsPrivate(IPAddress address)
    {
        byte[] b = address.GetAddressBytes();
        return b[0] is 10 or 127 || (b[0] == 192 && b[1] == 168) || (b[0] == 172 && b[1] is >= 16 and <= 31);
    }

    [GeneratedRegex(@"\[(?<ip>\d{1,3}(\.\d{1,3}){3})\]")]
    private static partial Regex BracketedIp();
}
