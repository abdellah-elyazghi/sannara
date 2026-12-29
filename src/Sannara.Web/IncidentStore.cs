using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Sannara.Web.Accounts;

namespace Sannara.Web;

/// <summary>
/// Garde les rapports de chaque compte, chiffrés, dans la base de données.
/// Le message analysé n'est jamais enregistré, seulement le rapport.
/// </summary>
public class IncidentStore(Database database, IDataProtectionProvider protection, SannaraOptions options, TimeProvider clock)
{
    private readonly IDataProtector _protector = protection.CreateProtector("Sannara.Reports");

    // Chaque demande porte le numéro du compte : personne ne peut lire le rapport d'un autre.
    public IEnumerable<Incident> GetAll(string accountId) => database
        .Query("SELECT content FROM reports WHERE account_id = $account AND received_at >= $oldest ORDER BY received_at DESC, rowid DESC",
            row => Read(row.GetString(0)), ("$account", accountId), ("$oldest", Oldest()))
        .OfType<Incident>();

    public Incident Add(string accountId, Incident incident)
    {
        database.Execute("INSERT INTO reports (account_id, id, received_at, content) VALUES ($account, $id, $date, $content)",
            ("$account", accountId), ("$id", incident.IncidentId), ("$date", incident.ReceivedAt.ToUnixTimeSeconds()),
            ("$content", _protector.Protect(JsonSerializer.Serialize(incident, IncidentJson.Options))));
        return incident;
    }

    public bool Delete(string accountId, string id) =>
        database.Execute("DELETE FROM reports WHERE account_id = $account AND id = $id", ("$account", accountId), ("$id", id)) == 1;

    public int DeleteAll(string accountId) => database.Execute("DELETE FROM reports WHERE account_id = $account", ("$account", accountId));

    public int DeleteExpired() => database.Execute("DELETE FROM reports WHERE received_at < $oldest", ("$oldest", Oldest()));

    private long Oldest() => clock.GetUtcNow().AddDays(-options.RetentionDays).ToUnixTimeSeconds();

    private Incident? Read(string content)
    {
        try { return JsonSerializer.Deserialize<Incident>(_protector.Unprotect(content), IncidentJson.Options); }
        catch (Exception e) when (e is CryptographicException or JsonException) { return null; } // rapport abîmé : ignoré
    }
}
