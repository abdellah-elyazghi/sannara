using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace Sannara.Analyzers;

/// <summary>
/// Lit un PDF : liens et actions automatiques dans sa structure, texte affiché dans ses pages.
/// </summary>
internal static partial class PdfReader
{
    private const int MaxPages = 50;
    private const int MaxImagesPerPage = 10;
    private const int MaxImagePixels = 20_000_000;
    private const int MaxScans = 3; // la lecture d'une image prend une à deux secondes

    private static readonly TimeSpan ImageTime = TimeSpan.FromSeconds(4);

    private static readonly (string Name, string Meaning)[] ActiveNames =
    [
        ("JavaScript", "JavaScript"),
        ("JS", "JavaScript"),
        ("Launch", "lancement d'un programme"),
        ("SubmitForm", "envoi de formulaire"),
        ("ImportData", "import de données"),
        ("RichMedia", "contenu multimédia actif")
        // Pas « EmbeddedFile » : les factures électroniques Factur-X contiennent un fichier joint.
    ];

    public static DocumentContent Read(byte[] content)
    {
        string structure = ReadStructure(content, out bool fullyRead);

        // Un nom peut être masqué : /J#61vaScript vaut /JavaScript.
        var names = PdfName().Matches(structure)
            .Select(m => HexEscape().Replace(m.Groups["name"].Value, Unescape))
            .ToHashSet();

        var active = ActiveNames.Where(a => names.Contains(a.Name)).Select(a => a.Meaning).Distinct().ToList();

        var links = PdfUri().Matches(structure)
            .Select(m => m.Groups["text"].Success ? ReadText(m.Groups["text"].Value) : ReadHex(m.Groups["hex"].Value))
            .Where(LinkExtractor.IsWebAddress)
            .Distinct()
            .Select(url => new Link(url, url))
            .ToList();

        (string? text, List<Link> visibleLinks) = ReadPages(content);

        // Garde les liens dont le texte est connu, puis ceux trouvés seulement dans la structure.
        visibleLinks.AddRange(links.ExceptBy(visibleLinks.Select(l => l.Target), l => l.Target).ToList());

        return new DocumentContent(
            text, visibleLinks,
            active.Count > 0 ? "PDF : " + string.Join(", ", active) : null,
            fullyRead && !names.Contains("Encrypt"));
    }

    /// <summary>Texte affiché et liens cliquables. Le texte est null si même la lecture optique échoue.</summary>
    private static (string?, List<Link>) ReadPages(byte[] content)
    {
        var text = new StringBuilder();
        var links = new List<Link>();

        try
        {
            using PdfDocument document = PdfDocument.Open(content, new ParsingOptions { SkipMissingFonts = true });

            var scans = new List<byte[]>();
            var clock = Stopwatch.StartNew();

            foreach (Page page in document.GetPages().Take(MaxPages))
            {
                string pageText = ContentOrderTextExtractor.GetText(page);
                text.AppendLine(pageText);

                if (clock.Elapsed > ImageTime)
                    continue; // des images trop lourdes ne doivent pas faire perdre le reste de l'analyse

                foreach (byte[] image in ReadImages(page, clock).Take(MaxImagesPerPage))
                {
                    links.AddRange(ImageReader.FindQrLinks(image));

                    // Une page sans texte mais avec une image est sans doute un scan.
                    if (string.IsNullOrWhiteSpace(pageText) && scans.Count < MaxScans)
                        scans.Add(image);
                }

                links.AddRange(page.GetHyperlinks()
                    .Where(h => LinkExtractor.IsWebAddress(h.Uri))
                    .Select(h => new Link(h.Uri, h.Text?.Trim() ?? "")));
            }

            if (string.IsNullOrWhiteSpace(text.ToString()) && scans.Count > 0)
                text.Append(OcrReader.Read(scans));
        }
        // La bibliothèque lève des erreurs très variées sur les PDF abîmés.
        catch (Exception e) when (e is not OutOfMemoryException)
        {
        }

        string result = text.ToString();
        return (string.IsNullOrWhiteSpace(result) ? null : result, links);
    }

    private static IEnumerable<byte[]> ReadImages(Page page, Stopwatch clock)
    {
        foreach (IPdfImage image in page.GetImages())
        {
            if (clock.Elapsed > ImageTime || (long)image.WidthInSamples * image.HeightInSamples > MaxImagePixels)
                continue;

            byte[] raw = image.RawBytes.ToArray();

            if (ImageReader.IsImage(raw)) // JPEG, rangé tel quel dans le PDF
                yield return raw;
            else if (image.TryGetPng(out byte[]? png))
                yield return png;
        }
    }

    /// <summary>
    /// Garde la structure et laisse de côté les données (images, polices...).
    /// Seuls les flux « ObjStm » sont décompressés, car ils contiennent eux-mêmes de la structure.
    /// </summary>
    private static string ReadStructure(byte[] content, out bool fullyRead)
    {
        string raw = Encoding.Latin1.GetString(content); // un octet = un caractère
        var structure = new StringBuilder();
        int budget = DocumentReader.MaxExpandedBytes;
        int position = 0;
        fullyRead = true;

        while (true)
        {
            int start = raw.IndexOf("stream", position, StringComparison.Ordinal);
            if (start < 0) break;

            string before = raw[position..start];
            structure.Append(before).Append('\n');

            // Un vrai flux suit toujours un dictionnaire ">>" : sinon, c'est un leurre.
            if (!before.AsSpan().TrimEnd().EndsWith(">>"))
            {
                position = start + "stream".Length;
                continue;
            }

            int dataStart = start + "stream".Length;
            if (dataStart < raw.Length && raw[dataStart] == '\r') dataStart++;
            if (dataStart < raw.Length && raw[dataStart] == '\n') dataStart++;

            int end = raw.IndexOf("endstream", dataStart, StringComparison.Ordinal);
            if (end < 0)
            {
                structure.Append(raw, dataStart, raw.Length - dataStart);
                fullyRead = false;
                return structure.ToString();
            }

            string dictionary = before[Math.Max(0, before.LastIndexOf(" obj", StringComparison.Ordinal))..];
            if (dictionary.Contains("ObjStm"))
                fullyRead &= AppendObjects(content, dataStart, end, structure, ref budget);

            position = end + "endstream".Length;
        }

        structure.Append(raw, position, raw.Length - position);
        return structure.ToString();
    }

    private static bool AppendObjects(byte[] content, int start, int end, StringBuilder structure, ref int budget)
    {
        try
        {
            using var zlib = new ZLibStream(new MemoryStream(content, start, end - start), CompressionMode.Decompress);
            bool complete = DocumentReader.TryExpand(zlib, ref budget, out byte[] data);
            structure.Append(Encoding.Latin1.GetString(data)).Append('\n');
            return complete;
        }
        catch (InvalidDataException)
        {
            return false; // chiffré ou compressé autrement
        }
    }

    private static string Unescape(Match hex) =>
        ((char)byte.Parse(hex.ValueSpan[1..], NumberStyles.HexNumber)).ToString();

    private static string ReadText(string value) => Backslash().Replace(value, "$1");

    private static string ReadHex(string value)
    {
        string digits = string.Concat(value.Where(char.IsAsciiHexDigit));
        return Encoding.Latin1.GetString(Convert.FromHexString(digits.Length % 2 == 0 ? digits : digits + "0"));
    }

    [GeneratedRegex(@"/(?<name>[A-Za-z0-9#]{2,60})")]
    private static partial Regex PdfName();

    [GeneratedRegex(@"#[0-9A-Fa-f]{2}")]
    private static partial Regex HexEscape();

    [GeneratedRegex(@"/URI\s*(\((?<text>(\\.|[^\\)]){1,4000})\)|<(?<hex>[0-9A-Fa-f\s]{1,8000})>)")]
    private static partial Regex PdfUri();

    [GeneratedRegex(@"\\(.)")]
    private static partial Regex Backslash();
}
