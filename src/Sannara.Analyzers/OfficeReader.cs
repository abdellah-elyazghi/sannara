using System.IO.Compression;
using System.Text;
using System.Xml;

namespace Sannara.Analyzers;

/// <summary>Lit un fichier Office moderne (.docx, .xlsx, .pptx), qui est une archive ZIP de fichiers XML.</summary>
internal static class OfficeReader
{
    private const int MaxEntries = 5000;

    public static DocumentContent Read(ZipArchive archive, ref int budget)
    {
        if (archive.Entries.Count > MaxEntries)
            throw new FormatException("Document trop complexe.");

        var active = new List<string>();
        var relations = new Dictionary<string, string>(); // identifiant de lien Word -> adresse
        var links = new List<Link>();
        string? text = null;
        bool fullyRead = true;

        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            string name = entry.FullName.Replace('\\', '/').ToLowerInvariant();

            if (name.EndsWith("vbaproject.bin"))
                active.Add("macro");
            else if (name.Contains("/embeddings/") && name.EndsWith(".bin"))
                active.Add("objet incorporé");
            else if (name.EndsWith(".rels"))
            {
                if (TryRead(entry, ref budget, out byte[] xml))
                    ReadRelations(xml, name == "word/_rels/document.xml.rels", active, relations, links);
                else
                    fullyRead = false;
            }
            else if (name.Contains("/media/"))
            {
                if (TryRead(entry, ref budget, out byte[] image))
                    links.AddRange(ImageReader.FindQrLinks(image));
                else
                    fullyRead = false;
            }
        }

        if (archive.GetEntry("word/document.xml") is ZipArchiveEntry body)
        {
            if (TryRead(body, ref budget, out byte[] xml))
                text = ReadWordText(xml, relations, links);
            else
                fullyRead = false;
        }

        // Garde les liens au texte visible, puis ceux des autres parties du document.
        links.AddRange(relations.Values.Except(links.Select(l => l.Target)).Select(url => new Link(url, url)).ToList());

        return new DocumentContent(
            text,
            links.Where(l => LinkExtractor.IsWebAddress(l.Target)).Distinct().ToList(),
            active.Count > 0 ? "Document Office : " + string.Join(", ", active.Distinct()) : null,
            fullyRead);
    }

    private static bool TryRead(ZipArchiveEntry entry, ref int budget, out byte[] data)
    {
        using Stream stream = entry.Open();
        return DocumentReader.TryExpand(stream, ref budget, out data);
    }

    private static void ReadRelations(
        byte[] xml, bool isMainDocument, List<string> active, Dictionary<string, string> relations, List<Link> links)
    {
        using XmlReader reader = OpenXml(xml);

        while (reader.Read())
        {
            if (reader.NodeType != XmlNodeType.Element || reader.LocalName != "Relationship"
                || reader.GetAttribute("TargetMode") != "External"
                || reader.GetAttribute("Target") is not string target)
                continue;

            string type = reader.GetAttribute("Type") ?? "";

            if (type.EndsWith("/hyperlink"))
            {
                if (isMainDocument && reader.GetAttribute("Id") is string id)
                    relations[id] = target;
                else
                    links.Add(new Link(target, target));
            }
            else if (type.EndsWith("/attachedTemplate") || type.EndsWith("/oleObject") || type.EndsWith("/frame"))
            {
                // Word irait chercher ce contenu tout seul à l'ouverture.
                active.Add("contenu chargé depuis Internet");
                links.Add(new Link(target, target));
            }
        }
    }

    private static string ReadWordText(byte[] xml, Dictionary<string, string> relations, List<Link> links)
    {
        var text = new StringBuilder();
        using XmlReader reader = OpenXml(xml);
        string? target = null;
        int linkStart = 0;

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "hyperlink" && !reader.IsEmptyElement)
            {
                string? id = reader.GetAttribute("id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                target = id is null ? null : relations.GetValueOrDefault(id);
                linkStart = text.Length;
            }
            else if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "hyperlink")
            {
                if (target is not null)
                    links.Add(new Link(target, text.ToString(linkStart, text.Length - linkStart).Trim()));
                target = null;
            }
            else if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == "p")
            {
                text.Append('\n');
            }
            else if (reader.NodeType is XmlNodeType.Text or XmlNodeType.SignificantWhitespace)
            {
                text.Append(reader.Value);
            }
        }

        return text.ToString();
    }

    private static XmlReader OpenXml(byte[] xml) => XmlReader.Create(new MemoryStream(xml), new XmlReaderSettings
    {
        DtdProcessing = DtdProcessing.Prohibit, // bloque les attaques par entités XML
        XmlResolver = null                      // aucun accès réseau
    });
}
