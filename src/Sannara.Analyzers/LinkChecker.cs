using System.Text.RegularExpressions;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>Contrôle les liens trouvés dans un e-mail, un SMS ou un document.</summary>
internal partial class LinkChecker(UrlAnalyzer urls)
{
    public List<Signal> Check(IEnumerable<Link> links)
    {
        var signals = new List<Signal>();

        foreach (Link link in links)
        {
            signals.AddRange(CheckUrl(link.Target));

            if (link.FromQrCode)
                signals.Add(new Signal("QR_CODE_LINK", $"QR code qui mène à {link.Target}"));

            if (FindMismatch(link) is string evidence)
                signals.Add(new Signal("LINK_TEXT_MISMATCH", evidence));
        }

        return signals;
    }

    public IReadOnlyList<Signal> CheckUrl(string url)
    {
        try { return urls.Analyze(url); }
        catch (ArgumentException) { return []; } // lien mal formé : inutilisable
    }

    public static List<string> GetDomains(IEnumerable<Link> links) =>
        GetHosts(links, uri => uri.HostNameType == UriHostNameType.Dns);

    public static List<string> GetIps(IEnumerable<Link> links) =>
        GetHosts(links, uri => uri.HostNameType is UriHostNameType.IPv4 or UriHostNameType.IPv6);

    private static List<string> GetHosts(IEnumerable<Link> links, Func<Uri, bool> filter) =>
        links.Select(l => Uri.TryCreate(l.Target, UriKind.Absolute, out Uri? uri) ? uri : null)
            .Where(uri => uri is not null && filter(uri))
            .Select(uri => uri!.IdnHost.ToLowerInvariant())
            .Distinct()
            .ToList();

    private static string? FindMismatch(Link link)
    {
        // On ne compare que si le texte affiché est lui-même une adresse web.
        Match shown = ShownDomain().Match(link.VisibleText);
        if (!shown.Success || !Uri.TryCreate(link.Target, UriKind.Absolute, out Uri? target))
            return null;

        string domain = shown.Groups["domain"].Value;
        if (LinkExtractor.LooksLikeFileName(domain))
            return null;

        return DomainName.AreRelated(domain, target.Host) || DomainName.AreRelated(domain, target.IdnHost)
            ? null
            : $"le lien affiche {domain} mais mène à {target.Host}";
    }

    [GeneratedRegex(@"^(https?://)?(?<domain>([\w-]+\.)+[a-z]{2,})([/:?#]\S*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex ShownDomain();
}
