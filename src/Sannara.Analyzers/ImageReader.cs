using StbImageSharp;
using ZXing;
using ZXing.Common;
using ZXing.Multi.QrCode;

namespace Sannara.Analyzers;

/// <summary>Cherche des QR codes dans une image PNG, JPEG, GIF ou BMP.</summary>
internal static class ImageReader
{
    private const int MaxPixels = 40_000_000;
    private const int TargetPixels = 1_500_000;
    private const int MinSide = 21; // plus petit QR code possible

    public static bool IsImage(ReadOnlySpan<byte> data) =>
        data.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47])
        || data.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
        || data.StartsWith("GIF8"u8) || data.StartsWith("BM"u8);

    /// <summary>Adresses web contenues dans les QR codes de l'image.</summary>
    public static List<Link> FindQrLinks(byte[] data)
    {
        if (!IsImage(data) || !HasReasonableSize(data))
            return [];

        ImageResult image;
        try { image = ImageResult.FromMemory(data, ColorComponents.RedGreenBlueAlpha); }
        catch (Exception e) when (e is not OutOfMemoryException) { return []; } // image abîmée

        (byte[] gray, int width, int height) = ToSmallGray(image);
        var source = new RGBLuminanceSource(gray, width, height, RGBLuminanceSource.BitmapFormat.Gray8);
        var hints = new Dictionary<DecodeHintType, object> { [DecodeHintType.TRY_HARDER] = true };

        // Un QR code clair sur fond sombre n'est lu qu'une fois les couleurs inversées.
        return Decode(source, hints) is { Count: > 0 } found ? found : Decode(source.invert(), hints);
    }

    private static List<Link> Decode(LuminanceSource source, Dictionary<DecodeHintType, object> hints)
    {
        try
        {
            Result[]? codes = new QRCodeMultiReader().decodeMultiple(new BinaryBitmap(new HybridBinarizer(source)), hints);

            return (codes ?? [])
                .Select(c => c.Text.Trim())
                .Where(LinkExtractor.IsWebAddress)
                .Distinct()
                .Select(url => new Link(url, url, FromQrCode: true))
                .ToList();
        }
        catch (Exception e) when (e is ReaderException or IndexOutOfRangeException or ArgumentException)
        {
            return [];
        }
    }

    // Lit seulement l'en-tête : une petite image peut annoncer des dimensions énormes.
    private static bool HasReasonableSize(byte[] data)
    {
        try
        {
            return ImageInfo.FromStream(new MemoryStream(data)) is ImageInfo info
                && info.Width >= MinSide && info.Height >= MinSide
                && (long)info.Width * info.Height <= MaxPixels;
        }
        catch (Exception e) when (e is not OutOfMemoryException) { return false; }
    }

    /// <summary>
    /// Niveaux de gris sur fond blanc, réduits si l'image est grande : un QR code reste lisible
    /// et la recherche va beaucoup plus vite. Sans fond blanc, un QR code transparent serait tout noir.
    /// </summary>
    private static (byte[], int Width, int Height) ToSmallGray(ImageResult image)
    {
        int step = Math.Max(1, (int)Math.Ceiling(Math.Sqrt((double)image.Width * image.Height / TargetPixels)));
        int width = image.Width / step, height = image.Height / step;
        byte[] gray = new byte[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int sum = 0;
                for (int dy = 0; dy < step; dy++)
                {
                    for (int dx = 0; dx < step; dx++)
                    {
                        int at = 4 * ((y * step + dy) * image.Width + x * step + dx);
                        int light = (299 * image.Data[at] + 587 * image.Data[at + 1] + 114 * image.Data[at + 2]) / 1000;
                        int alpha = image.Data[at + 3];
                        sum += (light * alpha + 255 * (255 - alpha)) / 255;
                    }
                }
                gray[y * width + x] = (byte)(sum / (step * step));
            }
        }

        return (gray, width, height);
    }
}
