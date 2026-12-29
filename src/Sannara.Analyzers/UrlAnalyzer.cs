using System.Globalization;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>
/// Inspecte le texte d'une URL. Aucune requête réseau : le lien n'est jamais ouvert.
/// </summary>
public class UrlAnalyzer
{
    private static readonly HashSet<string> Shorteners =
        ["bit.ly", "tinyurl.com", "t.co", "is.gd", "cutt.ly", "rb.gy", "ow.ly", "short.gy"];

    // Extensions peu chères, souvent en tête des classements d'abus. Indice faible à lui seul.
    private static readonly string[] RiskyExtensions =
    [
        "tk", "ml", "ga", "cf", "gq", "top", "xyz", "icu", "click", "shop", "online", "site", "live", "club", "buzz",
        "cfd", "sbs", "rest", "beauty", "bond", "monster", "quest", "cyou", "vip", "xin", "qpon", "life", "cc", "win", "bid",
        "ink", "lat", "autos", "hair", "skin", "makeup", "boats", "homes", "mom", "lol",
        "sa.com", "ru.com", "za.com", "co.com", "my.id"
    ];

    private readonly string[] _watchedDomains;

    /// <param name="watchedDomains">Domaines officiels à protéger, ex. "acme-bank.example".</param>
    public UrlAnalyzer(IEnumerable<string> watchedDomains)
    {
        _watchedDomains = watchedDomains.Select(d => d.Trim().ToLowerInvariant()).ToArray();
    }

    public IReadOnlyList<Signal> Analyze(string url)
    {
        Uri uri = Parse(url);
        var signals = new List<Signal>();

        if (FindSuspiciousForm(uri) is string form)
            signals.Add(new Signal("URL_SUSPICIOUS_FORM", form));

        string host = uri.IdnHost.ToLowerInvariant();
        if (HostingList.IsDisposable(host))
            signals.Add(new Signal("URL_DISPOSABLE_HOST", $"adresse jetable, créée sans compte ou presque ({host})"));
        else if (HostingList.IsFree(host))
            signals.Add(new Signal("URL_FREE_HOSTING", $"page hébergée chez un service gratuit ({host})"));

        if (RiskyExtensions.Any(e => host.EndsWith("." + e)))
            signals.Add(new Signal("DOMAIN_RISKY_TLD", $"extension très utilisée par les fraudeurs ({host})"));

        if (FindImitation(uri) is Signal imitation)
            signals.Add(imitation);

        return signals;
    }

    /// <summary>Lit une URL http(s) sans l'ouvrir.</summary>
    public static Uri Parse(string url)
    {
        string text = url.Trim();
        if (!text.Contains("://"))
            text = "http://" + text; // "exemple.com/page" est accepté

        if (Uri.TryCreate(text, UriKind.Absolute, out Uri? uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && uri.Host.Length > 0)
            return uri;

        throw new ArgumentException("URL http ou https invalide.", nameof(url));
    }

    private static string? FindSuspiciousForm(Uri uri)
    {
        var reasons = new List<string>();

        if (IsIpAddress(uri))
            reasons.Add($"adresse IP brute ({uri.Host})");
        if (uri.UserInfo.Length > 0)
            reasons.Add($"« @ » dans l'URL : la vraie destination est {uri.Host}");
        if (Shorteners.Contains(uri.IdnHost.ToLowerInvariant()))
            reasons.Add($"raccourcisseur de liens ({uri.Host})");

        return reasons.Count > 0 ? string.Join(" ; ", reasons) : null;
    }

    private Signal? FindImitation(Uri uri)
    {
        if (IsIpAddress(uri))
            return null;

        string host = uri.IdnHost.ToLowerInvariant().TrimEnd('.');

        // Ni le vrai domaine, ni ses sous-domaines, ni ses versions nationales comme "amazon.de".
        if (IsOfficial(uri))
            return null;

        // Toutes les parties du domaine, sauf l'extension finale.
        string[] labels = ToUnicode(host).Split('.')[..^1];
        bool cheap = IsCheap(host);

        foreach (string domain in _watchedDomains)
        {
            string brand = domain.Split('.')[0];
            string? imitation = labels.FirstOrDefault(label => Imitates(label, brand, cheap));

            if (imitation is null)
                continue;

            // Des lettres d'un autre alphabet ne sont presque jamais un hasard : règle plus sévère.
            return LookAlike.HasForeignLetters(imitation)
                ? new Signal("URL_HOMOGLYPH", $"{host} imite {domain} avec des lettres d'un autre alphabet")
                : new Signal("URL_TYPOSQUATTING", $"{host} imite {domain}");
        }

        return null;
    }

    /// <summary>Adresse gratuite, jetable ou très peu chère : le terrain préféré des fraudeurs.</summary>
    internal static bool IsCheap(string host) => HostingList.IsFree(host) || HostingList.IsDisposable(host)
        || RiskyExtensions.Any(e => host.EndsWith("." + e));

    private static bool Imitates(string label, string brand, bool cheap)
    {
        // Mots courants, trop proches de « icloud » et « amazon ».
        if (label is "cloud" or "amazonaws")
            return false;

        string a = LookAlike.Normalize(label);
        string b = LookAlike.Normalize(brand);

        // Marque présente en mot entier : "acme-bank-login"
        if ($"-{a}-".Contains($"-{b}-"))
            return true;

        // Marque collée à un autre mot, chez un hébergeur gratuit ou sous une extension à risque :
        // "facebookreward.blogspot.com". Ailleurs, "microsoftedge.com" serait accusé à tort.
        if (cheap && b.Length >= 6 && a.Contains(b))
            return true;

        // Marque maquillée sans ses voyelles ou avec des lettres doublées : « ledgr », « trezzr », « xfnty ».
        string bones = LookAlike.Skeleton(brand);
        if (cheap && bones.Length >= 4 && label.Split('-').Any(word => LookAlike.Skeleton(word) == bones))
            return true;

        // Une seule lettre d'écart, sauf pour les noms courts : "apply" n'imite pas "apple".
        return b.Length >= 6 && LookAlike.Distance(a, b) == 1;
    }

    /// <summary>Marque surveillée citée dans le chemin d'un autre site : "site.example/paypal/login".</summary>
    public string? FindBrandInPath(Uri uri)
    {
        string[] words = uri.AbsolutePath.ToLowerInvariant().Split('/', '-', '_', '.');
        return _watchedDomains.Select(d => d.Split('.')[0]).FirstOrDefault(brand => brand.Length >= 4 && words.Contains(brand));
    }

    /// <summary>Vrai pour les sites officiels des marques surveillées.</summary>
    public bool IsOfficial(Uri uri)
    {
        string host = uri.IdnHost.ToLowerInvariant().TrimEnd('.');
        return _watchedDomains.Any(d => DomainName.IsUnder(host, d) || DomainName.IsNationalVersion(host, d));
    }

    private static bool IsIpAddress(Uri uri) =>
        uri.HostNameType is UriHostNameType.IPv4 or UriHostNameType.IPv6;

    private static string ToUnicode(string host)
    {
        try { return new IdnMapping().GetUnicode(host); } // "xn--..." -> lettres réelles
        catch (ArgumentException) { return host; }
    }
}
