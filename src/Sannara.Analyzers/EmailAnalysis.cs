namespace Sannara.Analyzers;

/// <summary>Informations propres aux e-mails.</summary>
public record EmailDetails(string From, string Subject, Authentication Authentication);

/// <summary>Résultats donnés par le serveur de confiance (Source), s'il y en a un.</summary>
public record Authentication(string Spf, string Dkim, string Dmarc, string? Source);
