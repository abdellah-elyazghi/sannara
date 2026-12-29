using System.Text;
using OpenMcdf;

namespace Sannara.Analyzers;

/// <summary>
/// Accès au format OLE, sorte de mini-disque dans un fichier.
/// Il est utilisé par les .msg d'Outlook et les anciens .doc, .xls et .ppt.
/// </summary>
internal static class OleFile
{
    private const int MaxDepth = 8;
    private const int MaxEntries = 5000;

    public static bool IsOle(ReadOnlySpan<byte> content) =>
        content.StartsWith((ReadOnlySpan<byte>)[0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1]);

    /// <summary>Ouvre le fichier et convertit toute anomalie en « fichier illisible ».</summary>
    public static T Read<T>(byte[] content, Func<Storage, T> read)
    {
        try
        {
            using RootStorage root = RootStorage.Open(new MemoryStream(content));
            return read(root);
        }
        catch (Exception e) when (e is not (FormatException or OutOfMemoryException))
        {
            throw new FormatException("Fichier OLE illisible.", e);
        }
    }

    public static byte[]? ReadStream(Storage storage, string name)
    {
        if (!storage.TryOpenStream(name, out CfbStream? stream))
            return null;

        using (stream)
        {
            int budget = DocumentReader.MaxExpandedBytes;
            return DocumentReader.TryExpand(stream, ref budget, out byte[] data)
                ? data
                : throw new FormatException("Contenu trop volumineux.");
        }
    }

    /// <summary>Noms de tous les éléments, sous-dossiers compris.</summary>
    public static List<string> ListNames(Storage storage)
    {
        var names = new List<string>();
        Collect(storage, 0, names);
        return names;
    }

    private static void Collect(Storage storage, int depth, List<string> names)
    {
        foreach (EntryInfo entry in storage.EnumerateEntries())
        {
            if (names.Count >= MaxEntries || depth > MaxDepth)
                throw new FormatException("Fichier trop complexe.");

            names.Add(entry.Name);
            if (entry.Type == EntryType.Storage)
                Collect(storage.OpenStorage(entry.Name), depth + 1, names);
        }
    }

    /// <summary>Texte d'une propriété Outlook : Unicode (001F) ou ancien (001E).</summary>
    public static string? ReadText(Storage storage, string property)
    {
        if (ReadStream(storage, $"__substg1.0_{property}001F") is byte[] unicode)
            return Encoding.Unicode.GetString(unicode).TrimEnd('\0');
        if (ReadStream(storage, $"__substg1.0_{property}001E") is byte[] ansi)
            return Encoding.Latin1.GetString(ansi).TrimEnd('\0');
        return null;
    }

    public static byte[]? ReadBinary(Storage storage, string property) =>
        ReadStream(storage, $"__substg1.0_{property}0102");
}
