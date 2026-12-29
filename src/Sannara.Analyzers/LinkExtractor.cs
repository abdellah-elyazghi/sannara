using System.Text;
using System.Text.RegularExpressions;
using MimeKit;
using MimeKit.Text;

namespace Sannara.Analyzers;

/// <summary>Lien trouvé dans un message : sa cible et le texte affiché.</summary>
internal record Link(string Target, string VisibleText, bool FromQrCode = false);

/// <summary>Extrait les liens web du corps d'un message, sans les ouvrir.</summary>
internal static partial class LinkExtractor
{
    // "facture.pdf" ressemble à un domaine, mais c'est un nom de fichier.
    private static readonly HashSet<string> FileExtensions =
        ["pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "zip", "html", "htm", "txt", "jpg", "png", "js"];

    public static bool LooksLikeFileName(string text) =>
        FileExtensions.Contains(text.Split('.')[^1].ToLowerInvariant());

    public static bool IsWebAddress(string? url) =>
        url is not null
        && (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase));

    public static List<Link> Extract(MimeMessage message)
    {
        var links = new List<Link>();

        if (message.HtmlBody is string html)
            links.AddRange(FromHtml(html));

        if (message.TextBody is string text)
            links.AddRange(FromText(text));

        return links.Distinct().ToList();
    }

    /// <summary>Images écrites directement dans le HTML : src="data:image/png;base64,...".</summary>
    public static IEnumerable<byte[]> FindInlineImages(string? html)
    {
        foreach (Match match in DataImage().Matches(html ?? "").Take(20))
        {
            byte[] buffer = new byte[match.Groups["data"].Length];
            if (Convert.TryFromBase64String(match.Groups["data"].Value, buffer, out int length))
                yield return buffer[..length];
        }
    }

    /// <summary>Trouve aussi les liens sans « https:// », fréquents dans les SMS : "bit.ly/abc".</summary>
    public static List<Link> FromText(string text) =>
        PlainUrl().Matches(text)
            .Select(m => m.Value.TrimEnd('.', ',', ';', ':', '!', '?', ')', '»', '"', '\''))
            .Select(url => IsWebAddress(url) ? url : "http://" + url)
            .Distinct()
            .Select(url => new Link(url, url))
            .ToList();

    private static IEnumerable<Link> FromHtml(string html)
    {
        var tokenizer = new HtmlTokenizer(new StringReader(html));
        string? target = null;
        var visible = new StringBuilder();

        while (tokenizer.ReadNextToken(out HtmlToken? token))
        {
            if (token is HtmlDataToken data && target is not null)
            {
                visible.Append(data.Data);
            }
            else if (token is HtmlTagToken { Id: HtmlTagId.A } tag)
            {
                // Un nouveau <a> ou un </a> termine le lien en cours.
                if (target is not null)
                    yield return new Link(target, visible.ToString().Trim());

                visible.Clear();
                target = tag.IsEndTag ? null : GetWebTarget(tag);
            }
        }

        if (target is not null) // </a> manquant
            yield return new Link(target, visible.ToString().Trim());
    }

    private static string? GetWebTarget(HtmlTagToken tag)
    {
        string? href = tag.Attributes
            .FirstOrDefault(a => a.Id == HtmlAttributeId.Href)?.Value?.Trim();

        return IsWebAddress(href) ? href : null; // ignore mailto:, tel:, #ancre...
    }

    [GeneratedRegex(@"data:image/[a-z+]+;base64,(?<data>[A-Za-z0-9+/=]+)", RegexOptions.IgnoreCase)]
    private static partial Regex DataImage();

    [GeneratedRegex(@"https?://[^\s<>""]+|(?<![\w@./-])(www\.([\w-]+\.)+\w{2,}(/[^\s<>""]*)?|([\w-]+\.)+\w{2,}/[^\s<>""]*)", RegexOptions.IgnoreCase)]
    private static partial Regex PlainUrl();
}
