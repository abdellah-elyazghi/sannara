using System.Text;
using MimeKit;
using Sannara.Domain;

namespace Sannara.Eval;

/// <param name="Source">Fichier d'origine, avec le numéro du message pour un .mbox.</param>
public record LabeledEmail(string Source, bool IsPhishing, byte[] Content, ArtifactType Type = ArtifactType.Email);

/// <summary>
/// Lit un dossier d'e-mails : un fichier par message, ou des .mbox qui en contiennent beaucoup.
/// Un fichier .txt est une liste de liens, un par ligne, ou de SMS si son nom contient « sms ».
/// </summary>
public static class EmailSource
{
    public static IEnumerable<LabeledEmail> Read(string folder)
    {
        foreach (string file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Order())
        {
            string path = Path.GetRelativePath(folder, file).Replace('\\', '/');
            if (GetLabel(path) is not bool isPhishing)
                continue;

            if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                int line = 0;
                ArtifactType type = Path.GetFileName(file).Contains("sms", StringComparison.OrdinalIgnoreCase) ? ArtifactType.Sms : ArtifactType.Url;
                foreach (string item in File.ReadLines(file).Where(l => !string.IsNullOrWhiteSpace(l)))
                    yield return new LabeledEmail($"{path}#{++line}", isPhishing, Encoding.UTF8.GetBytes(item), type);
                continue;
            }

            if (!file.EndsWith(".mbox", StringComparison.OrdinalIgnoreCase))
            {
                yield return new LabeledEmail(path, isPhishing, File.ReadAllBytes(file));
                continue;
            }

            int number = 0;
            foreach (byte[] content in ReadMbox(file))
                yield return new LabeledEmail($"{path}#{++number}", isPhishing, content);
        }
    }

    /// <summary>Vrai pour un phishing, faux pour un message légitime, null si le chemin ne le dit pas.</summary>
    public static bool? GetLabel(string path)
    {
        foreach (string part in path.ToLowerInvariant().Split('/'))
        {
            if (part.StartsWith("phishing")) return true;
            if (part.StartsWith("legitime")) return false;
        }
        return null;
    }

    /// <summary>Lit les messages un par un : un export Gmail peut peser plusieurs gigaoctets.</summary>
    private static IEnumerable<byte[]> ReadMbox(string file)
    {
        using FileStream stream = File.OpenRead(file);
        var parser = new MimeParser(stream, MimeFormat.Mbox);

        while (!parser.IsEndOfStream)
        {
            MimeMessage message;
            try { message = parser.ParseMessage(); }
            catch (FormatException) { yield break; } // fin abîmée ou fichier qui n'est pas un .mbox

            using (message)
            using (var content = new MemoryStream())
            {
                message.WriteTo(content);
                yield return content.ToArray();
            }
        }
    }
}
