using System.Net;
using System.Net.Mail;

namespace Sannara.Web.Accounts;

public class MailOptions
{
    /// <summary>Serveur d'envoi (SMTP). Vide : aucun e-mail n'est envoyé, ce qui n'est permis qu'en local.</summary>
    public string Host { get; set; } = "";

    public int Port { get; set; } = 587;
    public string User { get; set; } = "";

    /// <summary>À donner par la variable d'environnement Sannara__Mail__Password, jamais dans un fichier du projet.</summary>
    public string Password { get; set; } = "";

    public string From { get; set; } = "";
}

public class Mailer
{
    private readonly MailOptions _options;
    private readonly ILogger<Mailer> _log;

    public Mailer(SannaraOptions options, IHostEnvironment environment, ILogger<Mailer> log)
    {
        _options = options.Mail;
        _log = log;
        IsLocal = _options.Host.Length == 0;

        if (IsLocal && !environment.IsDevelopment())
            throw new InvalidOperationException("Réglez Sannara:Mail avant de mettre le site en ligne : sans e-mail, personne ne peut confirmer son compte.");
    }

    /// <summary>Vrai si les e-mails ne partent pas. Le lien est alors montré dans la page.</summary>
    public bool IsLocal { get; }

    /// <summary>Envoie sans faire attendre : la durée de la réponse ne dit donc pas si le compte existe.</summary>
    public void Send(string to, string subject, string text)
    {
        if (!IsLocal)
            _ = Task.Run(() => SendAsync(to, subject, text));
    }

    private async Task SendAsync(string to, string subject, string text)
    {
        try
        {
            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_options.User, _options.Password)
            };
            using var message = new MailMessage(_options.From, to, subject, text);
            await client.SendMailAsync(message);
        }
        catch (Exception e)
        {
            _log.LogError(e, "Un e-mail n'a pas pu être envoyé.");
        }
    }
}
