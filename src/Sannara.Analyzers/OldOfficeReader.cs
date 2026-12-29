using System.Buffers.Binary;
using System.Text;
using System.Text.RegularExpressions;
using OpenMcdf;

namespace Sannara.Analyzers;

/// <summary>Lit les anciens formats Office : .doc, .xls et .ppt.</summary>
internal static partial class OldOfficeReader
{
    public static DocumentContent Read(byte[] content) => OleFile.Read(content, Read);

    private static DocumentContent Read(Storage root)
    {
        var active = new List<string>();
        List<string> names = OleFile.ListNames(root);

        if (names.Contains("_VBA_PROJECT") || names.Contains("VBA"))
            active.Add("macro");
        if (names.Any(n => n.EndsWith("Ole10Native")))
            active.Add("fichier incorporé");

        string? text;
        bool readable = true;

        if (OleFile.ReadStream(root, "WordDocument") is byte[] word)
            text = ReadWord(root, word);
        else if ((OleFile.ReadStream(root, "Workbook") ?? OleFile.ReadStream(root, "Book")) is byte[] workbook)
            text = ReadExcel(workbook, active, out readable);
        else if (OleFile.ReadStream(root, "PowerPoint Document") is byte[] slides)
        {
            text = FindStrings(slides);
            readable = false; // ses macros sont rangées dans un format compressé que Sannara ne lit pas
        }
        else
            throw new FormatException("Ce fichier n'est pas un document Office.");

        return new DocumentContent(
            text is null ? null : FieldCode().Replace(text, "$2"),
            text is null ? [] : FindLinks(text),
            active.Count > 0 ? "Ancien document Office : " + string.Join(", ", active) : null,
            readable && text is not null);
    }

    // ---------- Word ----------

    /// <summary>
    /// Un .doc range son texte en morceaux. Une table (« Clx ») indique où est chaque morceau
    /// et s'il est écrit avec un ou deux octets par caractère. Renvoie null si le fichier est chiffré.
    /// </summary>
    private static string? ReadWord(Storage root, byte[] word)
    {
        const int flagsAt = 0x0A, clxOffsetAt = 0x01A2, clxLengthAt = 0x01A6;

        int flags = BinaryPrimitives.ReadUInt16LittleEndian(word.AsSpan(flagsAt));
        if ((flags & 0x0100) != 0)
            return null; // chiffré

        byte[] table = OleFile.ReadStream(root, (flags & 0x0200) != 0 ? "1Table" : "0Table")
            ?? throw new FormatException("Table absente.");
        ReadOnlySpan<byte> clx = table.AsSpan(ReadInt(word, clxOffsetAt), ReadInt(word, clxLengthAt));

        while (clx[0] == 1) // réglages de mise en forme, sans intérêt ici
            clx = clx[(3 + BinaryPrimitives.ReadInt16LittleEndian(clx[1..]))..];

        ReadOnlySpan<byte> pieces = clx.Slice(5, ReadInt(clx, 1));
        int count = (pieces.Length - 4) / 12;
        var text = new StringBuilder();

        for (int i = 0; i < count; i++)
        {
            int length = ReadInt(pieces, 4 * (i + 1)) - ReadInt(pieces, 4 * i);
            uint position = (uint)ReadInt(pieces, 4 * (count + 1) + 8 * i + 2);
            bool singleByte = (position & 0x40000000) != 0;
            int offset = (int)(position & 0x3FFFFFFF);

            text.Append(singleByte
                ? Encoding.Latin1.GetString(word, offset / 2, length)
                : Encoding.Unicode.GetString(word, offset, length * 2));

            if (text.Length > DocumentReader.MaxExpandedBytes)
                throw new FormatException("Contenu trop volumineux.");
        }

        return text.ToString();
    }

    // ---------- Excel ----------

    private static string? ReadExcel(byte[] workbook, List<string> active, out bool readable)
    {
        const int boundSheet = 0x0085, filePass = 0x002F, macroSheet = 1;
        readable = true;

        // Suite d'enregistrements : type (2 octets), longueur (2 octets), données.
        for (int at = 0; at + 4 <= workbook.Length;)
        {
            int type = BinaryPrimitives.ReadUInt16LittleEndian(workbook.AsSpan(at));
            int length = BinaryPrimitives.ReadUInt16LittleEndian(workbook.AsSpan(at + 2));

            if (type == filePass)
            {
                readable = false; // chiffré
                return null;
            }
            if (type == boundSheet && length >= 6 && at + 9 < workbook.Length && workbook[at + 9] == macroSheet && !active.Contains("macro Excel 4"))
                active.Add("macro Excel 4");

            at += 4 + length;
        }

        return FindStrings(workbook);
    }

    // ---------- Outils ----------

    /// <summary>Repère les suites de caractères lisibles, à un puis à deux octets par caractère.</summary>
    private static string FindStrings(byte[] data)
    {
        var parts = ReadableText().Matches(Encoding.Latin1.GetString(data)).Select(m => m.Value)
            .Concat(ReadableText().Matches(Encoding.Unicode.GetString(data)).Select(m => m.Value))
            .Concat(ReadableText().Matches(Encoding.Unicode.GetString(data, 1, Math.Max(0, data.Length - 1))).Select(m => m.Value));

        return string.Join('\n', parts);
    }

    private static List<Link> FindLinks(string text)
    {
        // Champ Word : ␓ HYPERLINK "cible" ␔ texte visible ␕
        var links = FieldCode().Matches(text)
            .Select(m => new Link(m.Groups[1].Value, m.Groups[2].Value.Trim()))
            .Where(l => LinkExtractor.IsWebAddress(l.Target))
            .ToList();

        links.AddRange(LinkExtractor.FromText(FieldCode().Replace(text, " "))
            .Where(l => !l.Target.Contains("://schemas.") // déclarations internes d'Office
                && links.All(known => known.Target != l.Target)).ToList());

        return links;
    }

    private static int ReadInt(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadInt32LittleEndian(data[at..]);

    [GeneratedRegex("\u0013\\s*HYPERLINK\\s+(?:\\\\\\w\\s+)*\"([^\"\u0014]+)\"[^\u0014\u0015]*\u0014([^\u0015]*)\u0015")]
    private static partial Regex FieldCode();

    [GeneratedRegex(@"[\u0020-\u007E\u00A0-\u00FD\u0100-\u024F]{5,}")]
    private static partial Regex ReadableText();
}
