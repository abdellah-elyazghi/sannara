using System.Text.RegularExpressions;

namespace Sannara.Analyzers;

public static partial class DomainName
{
    // Extensions en deux parties les plus courantes : "co.uk", "gov.ma"...
    private static readonly HashSet<string> SecondLevel =
        ["ac", "co", "com", "edu", "gob", "gouv", "gov", "net", "org"];

    /// <summary>Domaine principal : "mail.banque.example" donne "banque.example".</summary>
    /// <remarks>Version simplifiée : la liste complète est publiée sur publicsuffix.org.</remarks>
    public static string GetMain(string host)
    {
        string[] parts = host.Trim().TrimEnd('.').ToLowerInvariant().Split('.');

        bool twoPartSuffix = parts.Length >= 3
            && parts[^1].Length == 2
            && SecondLevel.Contains(parts[^2]);

        return string.Join('.', parts.TakeLast(twoPartSuffix ? 3 : 2));
    }

    // Extensions nationales gratuites ou très utilisées par les fraudeurs.
    private static readonly HashSet<string> RiskyCountries =
        ["tk", "ml", "ga", "cf", "gq", "cc", "ws", "to", "me", "io", "co", "tv", "su", "pw", "la", "cm"];

    // Marques qui n'utilisent que leur adresse principale : "roblox.com.py" est un piège.
    private static readonly HashSet<string> SingleAddressBrands =
        ["facebook", "instagram", "whatsapp", "netflix", "roblox", "steamcommunity", "coinbase", "metamask", "trustwallet"];

    /// <summary>Vrai si host est ce domaine ou l'un de ses sous-domaines.</summary>
    public static bool IsUnder(string host, string domain) => host == domain || host.EndsWith("." + domain);

    /// <summary>Vrai si host est la version nationale du domaine officiel : "marque.de" pour "marque.com".</summary>
    public static bool IsNationalVersion(string host, string official)
    {
        string[] main = GetMain(host).Split('.');
        return main[0] == GetMain(official).Split('.')[0]
            && !SingleAddressBrands.Contains(main[0])
            && main[^1].Length == 2
            && !RiskyCountries.Contains(main[^1]);
    }

    public static bool IsValid(string? domain) => domain is not null && Format().IsMatch(domain);

    [GeneratedRegex(@"^([\p{L}\p{N}_-]+\.)+[\p{L}\p{N}-]{2,}\.?$")]
    private static partial Regex Format();

    public static bool AreRelated(string a, string b) => GetMain(a) == GetMain(b);
}
