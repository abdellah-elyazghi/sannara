using System.Text;
using MimeKit;
using MimeKit.IO;
using MimeKit.Text;
using MimeKit.Tnef;
using OpenMcdf;

namespace Sannara.Analyzers;

/// <summary>Convertit un message Outlook (.msg) en e-mail ordinaire, pour lui appliquer les mêmes règles.</summary>
internal static class MsgReader
{
    // Numéros de propriétés Outlook (MAPI).
    private const string Subject = "0037", Headers = "007D", SenderName = "0C1A", SenderAddress = "0C1F", SenderSmtp = "5D01";
    private const string TextBody = "1000", HtmlBody = "1013", RtfBody = "1009";
    private const string AttachmentData = "3701", LongFileName = "3707", ShortFileName = "3704";

    public static MimeMessage Read(byte[] content) => OleFile.Read(content, Convert);

    private static MimeMessage Convert(Storage root)
    {
        if (!root.ContainsEntry("__properties_version1.0"))
            throw new FormatException("Ce fichier n'est pas un message Outlook.");

        var message = new MimeMessage();
        message.Headers.Clear();
        AddHeaders(root, message);

        if (message.From.Count == 0)
            AddSender(root, message);
        if (string.IsNullOrEmpty(message.Subject))
            message.Subject = OleFile.ReadText(root, Subject) ?? "";

        var body = new BodyBuilder { TextBody = OleFile.ReadText(root, TextBody), HtmlBody = ReadHtml(root) };

        foreach (EntryInfo entry in root.EnumerateEntries().Where(e => e.Name.StartsWith("__attach_version1.0_")))
        {
            Storage attachment = root.OpenStorage(entry.Name);
            string name = OleFile.ReadText(attachment, LongFileName) ?? OleFile.ReadText(attachment, ShortFileName) ?? "sans nom";

            // Pas de données : c'est un message joint à l'intérieur du message, signalé comme non lu.
            byte[]? data = OleFile.ReadBinary(attachment, AttachmentData);
            body.Attachments.Add(data is null ? "message-joint.msg" : name, data ?? [], new ContentType("application", "octet-stream"));
        }

        message.Body = body.ToMessageBody();
        return message;
    }

    /// <summary>En-têtes reçus d'Internet, absents d'un message interne ou jamais envoyé.</summary>
    private static void AddHeaders(Storage root, MimeMessage message)
    {
        if (OleFile.ReadText(root, Headers) is not { Length: > 0 } text)
            return;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text.TrimEnd() + "\r\n\r\n"));
        foreach (Header header in HeaderList.Load(stream))
        {
            // Le corps est reconstruit : ses anciens en-têtes ne correspondent plus.
            if (!header.Field.StartsWith("Content-", StringComparison.OrdinalIgnoreCase) && header.Id != HeaderId.MimeVersion)
                message.Headers.Add(header);
        }
    }

    private static void AddSender(Storage root, MimeMessage message)
    {
        string name = OleFile.ReadText(root, SenderName) ?? "";
        string address = OleFile.ReadText(root, SenderSmtp) ?? OleFile.ReadText(root, SenderAddress) ?? "";

        if (address.Contains('@'))
            message.From.Add(new MailboxAddress(name, address));
    }

    private static string? ReadHtml(Storage root)
    {
        if (OleFile.ReadBinary(root, HtmlBody) is byte[] html)
            return Encoding.UTF8.GetString(html);
        if (OleFile.ReadText(root, HtmlBody) is string text)
            return text;
        if (OleFile.ReadBinary(root, RtfBody) is not byte[] compressed)
            return null;

        // Outlook range souvent le HTML d'origine dans un RTF compressé.
        using var rtf = new FilteredStream(new MemoryStream(compressed));
        rtf.Add(new RtfCompressedToRtf());

        int budget = DocumentReader.MaxExpandedBytes;
        return DocumentReader.TryExpand(rtf, ref budget, out byte[] data)
            ? new RtfToHtml().Convert(Encoding.Latin1.GetString(data))
            : throw new FormatException("Contenu trop volumineux.");
    }
}
