using System.Text;

namespace Sannara.Analyzers;

/// <summary>Marques surveillées, déduites de leurs domaines : "paypal.com" donne « paypal ».</summary>
internal class BrandList(IEnumerable<string> watchedDomains)
{
    private readonly string[] _domains = watchedDomains.Select(d => d.Trim().ToLowerInvariant()).ToArray();

    /// <summary>Renvoie la marque citée dans le nom affiché si l'adresse n'est pas la sienne.</summary>
    public string? FindImpersonated(string displayName, string senderDomain)
    {
        string sender = senderDomain.ToLowerInvariant();

        if (_domains.Any(d => sender == d || sender.EndsWith("." + d) || DomainName.IsNationalVersion(sender, d)))
            return null;

        string name = $" {ToWords(displayName)} ";
        string compact = name.Replace(" ", "");

        return _domains
            .Select(d => d.Split('.')[0])
            .FirstOrDefault(brand => name.Contains($" {ToWords(brand)} ")
                || (brand.Length >= 7 && compact.Contains(ToWords(brand).Replace(" ", ""))));
    }

    // "Pay-Paⅼ™ Support" -> "pay pal support" : lettres décoratives et signes retirés.
    private static string ToWords(string text)
    {
        var words = new StringBuilder();

        foreach (char c in LookAlike.ToLatin(text))
        {
            if (char.IsLetterOrDigit(c)) words.Append(c);
            else if (words.Length > 0 && words[^1] != ' ') words.Append(' ');
        }

        return words.ToString().Trim();
    }
}
