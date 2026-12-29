using System.Text.RegularExpressions;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>
/// Règles réservées aux liens soumis seuls ou par SMS, où l'adresse est le principal indice.
/// Dans un e-mail, les liens de suivi honnêtes leur ressemblent trop.
/// </summary>
internal partial class LinkShapeAnalyzer(UrlAnalyzer urls)
{
    public IEnumerable<Signal> Analyze(Uri uri)
    {
        if (urls.IsOfficial(uri))
            yield break;

        string host = uri.IdnHost.ToLowerInvariant().TrimEnd('.');
        string path = uri.PathAndQuery;

        if (HiddenData().IsMatch(path))
            yield return new Signal("URL_HIDDEN_DATA", "l'adresse contient un code encodé ou une adresse e-mail, souvent pour identifier la victime");

        if (HackedSite().IsMatch(uri.AbsolutePath))
            yield return new Signal("URL_HACKED_SITE", "page rangée dans les dossiers internes d'un site WordPress, comme sur un site piraté");

        if (urls.FindBrandInPath(uri) is string brand)
            yield return new Signal("URL_BRAND_IN_PATH", $"« {brand} » est cité dans l'adresse, mais le site est {host}");

        if (CountryPath().IsMatch(uri.AbsolutePath))
            yield return new Signal("URL_COUNTRY_PATH", $"chemin réduit à un code de pays ({uri.AbsolutePath}), courant dans les faux avis de colis ou de péage");

        if (uri.HostNameType is UriHostNameType.IPv4 or UriHostNameType.IPv6)
        {
            if (BaitWord().Match(path) is { Success: true } inPath)
                yield return Bait(inPath);
            yield break;
        }

        if (FakeEnding().Match(host) is { Success: true } fake)
            yield return new Signal("URL_FAKE_ENDING",
                $"« {fake.Groups["ending"].Value} » au milieu du nom fait croire à un autre site ; le vrai domaine est {DomainName.GetMain(host)}");

        bool cheap = UrlAnalyzer.IsCheap(host);

        if (HostingList.IsAbused(host))
            yield return new Signal("URL_ABUSED_HOST", $"dans nos mesures, les adresses de ce type sont bien plus souvent des pièges que de vrais sites ({host})");

        if (host.Split('.').FirstOrDefault(l => LooksGenerated(l) || (cheap && NumberedPage().IsMatch(l))) is string label)
            yield return new Signal("URL_RANDOM_NAME", $"nom qui semble fabriqué par une machine ({label})");

        if (host.Count(c => c == '-') >= 3 || host.Split('.').Length >= 5)
            yield return new Signal("URL_LONG_NAME", $"nom de site très découpé ({host})");

        if (BaitWord().Match(host + path) is { Success: true } bait || (bait = GluedBait().Match(host)).Success || (cheap && (bait = CheapBait().Match(host)).Success))
            yield return Bait(bait);
    }

    private static Signal Bait(Match match) =>
        new("URL_BAIT_WORD", $"mot souvent utilisé comme appât : « {match.Groups["word"].Value} »");

    // "863f75ec", "854545454321212", "a1b22c3d4" : ni un mot, ni un nom de marque.
    private static bool LooksGenerated(string label) =>
        !label.StartsWith("xn--") && (MixedLabel().IsMatch(label) || HexLabel().IsMatch(label) || NumberLabel().IsMatch(label)
            || Consonants().IsMatch(label));

    [GeneratedRegex(@"^(?=.{8,})(?=.*[a-z])[a-z-]*\d+[a-z-]+\d+[a-z-]+\d+")]
    private static partial Regex MixedLabel();

    [GeneratedRegex(@"^(?=.*\d)(?=.*[a-f])[0-9a-f]{8,}$")]
    private static partial Regex HexLabel();

    [GeneratedRegex(@"[bcdfghjklmnpqrstvwxz]{7,}")]
    private static partial Regex Consonants();

    [GeneratedRegex(@"^/[a-z]{2}/?(index\.(html?|php))?$")]
    private static partial Regex CountryPath();

    // Mots assez longs pour être cherchés à l'intérieur d'un nom : "accountssuspended".
    [GeneratedRegex(@"(?<word>account|banking|webmail|verif[iy]|recovery|suspend|payment|signin|wallet|confirm|securis|support)")]
    private static partial Regex GluedBait();

    // Chez un hébergeur gratuit seulement : ailleurs, ces mots sont trop courants.
    [GeneratedRegex(@"(?<word>log-?in|logon|invite|reward|hadiah|pemenang|bonus|giveaway|airdrop|gift|claim|soporte|member|helpdesk|help-?center|document|docu|pdf|e?mail|refund|desktop|suite|extension|extnsion|exten[st]|official|auth|secure|token|usdt|bank|clone|bill|customer|business|meta|unlock|broadband|invoice)")]
    private static partial Regex CheapBait();

    [GeneratedRegex(@"\d{5,}")]
    private static partial Regex NumberedPage();

    [GeneratedRegex(@"^\d{6,}[a-z]{0,3}$")]
    private static partial Regex NumberLabel();

    // "usps.com-track.top" ou "paypal.com.site.xyz". "site.com.br" est une extension normale.
    [GeneratedRegex(@"[.-](?<ending>com|gov|org|net|gouv)(-[a-z0-9-]+\.|\d+\.|\.[a-z0-9-]{3,}\.[a-z]{2,}$)|\.(?<ending>de|fr|uk|es|it|pl|pt|nl|be|ch|ma)-[a-z0-9]+\.|-(?<ending>com|gov|gouv)\.")]
    private static partial Regex FakeEnding();

    [GeneratedRegex(@"[A-Za-z0-9+_-]{12,}(=|%3D){1,2}(?=[/?&]|$)|aHR0c[A-Za-z0-9]{8,}|[/?&=][^/?&=\s]+(@|%40)[\w-]+\.\w{2,}", RegexOptions.IgnoreCase)]
    private static partial Regex HiddenData();

    [GeneratedRegex(@"/(wp-content|wp-includes|wp-admin/(css|js|images|includes|user|maint)|\.well-known)/(?!.*\.(pdf|jpe?g|png|gif|webp|svg|zip|docx?|xlsx?|pptx?|epub|mp[34]|css|js|json|txt)$)", RegexOptions.IgnoreCase)]
    private static partial Regex HackedSite();

    [GeneratedRegex(@"(^|[./_?&=-])(?<word>log-?in|logon|sign-?in|verif(y|ication|ied|ier)?|secur(e|ity|ise)|securis(e|er)|account|update|confirm(ation|er)?|wallet|banking|password|webmail|unlock|suspended|recovery?|billing|support|auth|connexion|compte|colis|livraison|amende|remboursement|otp|kyc|airdrop|claim|pay|payments?|notice|tracking|rewards?|bonus|tolls?|refund)(?=[./_?&=\d-]|$)", RegexOptions.IgnoreCase)]
    private static partial Regex BaitWord();
}
