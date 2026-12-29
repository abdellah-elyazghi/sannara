using System.Diagnostics;
using System.Text;
using Tesseract;

namespace Sannara.Analyzers;

/// <summary>Lit le texte d'une image (OCR), en français et en anglais, avec Tesseract.</summary>
internal static class OcrReader
{
    private const int MaxPixels = 10_000_000; // une page A4 numérisée à 300 points par pouce
    private static readonly TimeSpan MaxTime = TimeSpan.FromSeconds(4);

    /// <summary>Renvoie null si la lecture est impossible sur cet ordinateur ou ne donne rien.</summary>
    public static string? Read(IEnumerable<byte[]> images)
    {
        try
        {
            using var engine = new TesseractEngine(
                Path.Combine(AppContext.BaseDirectory, "tessdata"), "fra+eng", EngineMode.LstmOnly);
            engine.SetVariable("debug_file", OperatingSystem.IsWindows() ? "NUL" : "/dev/null");
            var text = new StringBuilder();
            var clock = Stopwatch.StartNew();

            foreach (byte[] image in images)
            {
                if (clock.Elapsed > MaxTime)
                    break; // les premières pages suffisent en général

                using Pix pix = Pix.LoadFromMemory(image);
                if ((long)pix.Width * pix.Height > MaxPixels)
                    continue;

                using Page page = engine.Process(pix, PageSegMode.Auto);
                text.AppendLine(page.GetText());
            }

            string result = text.ToString();
            return string.IsNullOrWhiteSpace(result) ? null : result;
        }
        // Composant Visual C++ absent, image non reconnue... : le document est signalé « non évalué ».
        catch (Exception e) when (e is not OutOfMemoryException)
        {
            return null;
        }
    }
}
