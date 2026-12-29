using System.IO.Compression;

namespace Sannara.Analyzers;

/// <summary>Inspecte une archive .zip en mémoire : rien n'est extrait sur le disque.</summary>
internal static class ArchiveReader
{
    private const int MaxEntries = 500;
    private const int MaxDepth = 3; // archive dans une archive dans une archive

    public static DocumentContent Read(ZipArchive archive, int depth, ref int budget)
    {
        var links = new List<Link>();
        var active = new List<string>();
        var texts = new List<string>();
        bool fullyRead = archive.Entries.Count <= MaxEntries;
        bool locked = false;

        foreach (ZipArchiveEntry entry in archive.Entries.Take(MaxEntries))
        {
            if (entry.FullName.EndsWith('/'))
                continue; // dossier

            // Même protégée par mot de passe, une archive montre le nom de ses fichiers.
            if (FileTypes.IsExecutable(entry.Name, []))
                active.Add($"{entry.Name}, capable d'exécuter du code");

            if (entry.IsEncrypted)
            {
                locked = true;
                continue;
            }

            byte[] data;
            using (Stream stream = entry.Open())
            {
                if (!DocumentReader.TryExpand(stream, ref budget, out data))
                    return new DocumentContent(null, links, Describe(active), false, locked);
            }

            if (FileTypes.IsExecutable(entry.Name, data))
                continue;

            if (depth >= MaxDepth || !DocumentReader.IsSupported(data) || FileTypes.ExtensionOf(entry.Name) == "msg")
            {
                fullyRead &= !FileTypes.IsOpaque(entry.Name);
                continue;
            }

            try
            {
                DocumentContent inner = DocumentReader.Read(data, depth + 1, ref budget);
                links.AddRange(inner.Links);
                if (inner.ActiveContent is string code) active.Add($"{entry.Name} ({code})");
                if (inner.Text is string text) texts.Add(text);
                fullyRead &= inner.FullyRead;
                locked |= inner.Locked;
            }
            catch (Exception e) when (e is FormatException or InvalidDataException or System.Xml.XmlException)
            {
                fullyRead = false;
            }
        }

        return new DocumentContent(string.Join('\n', texts), links, Describe(active), fullyRead && !locked, locked);
    }

    private static string? Describe(List<string> active) =>
        active.Count > 0 ? "archive contenant " + string.Join(", ", active.Distinct().Take(5)) : null;
}
