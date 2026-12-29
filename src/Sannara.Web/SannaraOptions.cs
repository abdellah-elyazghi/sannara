using Sannara.Web.Accounts;

namespace Sannara.Web;

/// <summary>Réglages lus dans la section « Sannara » d'appsettings.json.</summary>
public class SannaraOptions
{
    /// <summary>Domaines officiels dont on cherche les imitations.</summary>
    public string[] WatchedDomains { get; set; } = [];

    /// <summary>Serveurs de réception dont les résultats SPF/DKIM/DMARC sont crus.</summary>
    public string[] TrustedAuthServers { get; set; } = [];

    /// <summary>Expéditeurs habituels, qui réduisent le score si DMARC réussit.</summary>
    public string[] TrustedSenders { get; set; } = [];

    /// <summary>Demande l'âge des domaines aux registres. Seuls les noms de domaine leur sont envoyés.</summary>
    public bool CheckDomainAge { get; set; } = true;

    /// <summary>Télécharge chaque jour une liste publique de sites piégés, et y cherche les sites cités.</summary>
    public bool CheckReportedSites { get; set; } = true;

    /// <summary>Dossier de la base de données. Vide : dossier personnel de l'utilisateur.</summary>
    public string DataPath { get; set; } = "";

    /// <summary>Durée de conservation des rapports, en jours.</summary>
    public int RetentionDays { get; set; } = 30;

    public int AnalysisTimeoutSeconds { get; set; } = 15;

    /// <summary>Adresse du site, utilisée dans les liens des e-mails.</summary>
    public string PublicUrl { get; set; } = "http://localhost:5080";

    public MailOptions Mail { get; set; } = new();

    /// <summary>Demandes de connexion, d'inscription ou de mot de passe permises par minute et par adresse IP.</summary>
    public int AccountRequestsPerMinute { get; set; } = 10;
}
