using System.IO.Compression;

namespace Sannara.Analyzers;

/// <summary>Contenu lu dans un document, sans l'ouvrir dans un logiciel bureautique.</summary>
/// <param name="Text">Texte du document, ou null s'il n'est pas extrait.</param>
/// <param name="ActiveContent">Description du code trouvé, ou null.</param>
/// <param name="FullyRead">Faux si une partie du document n'a pas pu être lue.</param>
/// <param name="Locked">Vrai pour une archive protégée par mot de passe.</param>
internal record DocumentContent(string? Text, List<Link> Links, string? ActiveContent, bool FullyRead, bool Locked = false);

internal static class DocumentReader
{
    // Quantité maximale de données décompressées, contre les « bombes » de décompression.
    public const int MaxExpandedBytes = 30 * 1024 * 1024;

    /// <summary>Le type est déduit du contenu : l'extension d'un fichier peut mentir.</summary>
    public static bool IsPdf(ReadOnlySpan<byte> content) =>
        content[..Math.Min(1024, content.Length)].IndexOf("%PDF-"u8) >= 0;

    public static bool IsZip(ReadOnlySpan<byte> content) => content.StartsWith("PK\x03\x04"u8);

    public static bool IsSupported(ReadOnlySpan<byte> content) => 
        IsPdf(content) || IsZip(content) || OleFile.IsOle(content) || ImageReader.IsImage(content);

    public static DocumentContent Read(byte[] content)
    {
        int budget = MaxExpandedBytes;
        return Read(content, depth: 0, ref budget);
    }

    public static DocumentContent Read(byte[] content, int depth, ref int budget)
    {
        if (IsPdf(content)) return PdfReader.Read(content);
        if (IsZip(content)) return ReadZip(content, depth, ref budget);
        if (OleFile.IsOle(content)) return OldOfficeReader.Read(content);
        if (ImageReader.IsImage(content))
            return new DocumentContent(OcrReader.Read([content]), ImageReader.FindQrLinks(content), null, true);

        throw new FormatException("Format de document non pris en charge.");
    }

    // Un .docx est aussi un ZIP : c'est son contenu qui les distingue.
    private static DocumentContent ReadZip(byte[] content, int depth, ref int budget)
    {
        using var archive = new ZipArchive(new MemoryStream(content), ZipArchiveMode.Read);

        return archive.GetEntry("[Content_Types].xml") is not null
            ? OfficeReader.Read(archive, ref budget)
            : ArchiveReader.Read(archive, depth, ref budget);
    }

    /// <summary>Lit un flux décompressé. Renvoie faux si la limite est dépassée.</summary>
    public static bool TryExpand(Stream source, ref int budget, out byte[] data)
    {
        using var result = new MemoryStream();
        byte[] buffer = new byte[81920];
        int read;

        while ((read = source.Read(buffer)) > 0)
        {
            budget -= read;
            if (budget < 0)
            {
                data = [];
                return false;
            }
            result.Write(buffer, 0, read);
        }

        data = result.ToArray();
        return true;
    }
}
