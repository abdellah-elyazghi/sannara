namespace Sannara.Enrichment;

public interface IDomainAgeLookup
{
    /// <summary>Date d'enregistrement du domaine, ou null si elle est inconnue.</summary>
    Task<DateTimeOffset?> GetRegistrationDateAsync(string domain, CancellationToken cancellation = default);
}
