namespace Sannara.Web.Accounts;

/// <param name="Limit">Analyses par mois.</param>
/// <param name="Price">Prix par mois, en dirhams.</param>
public record Plan(string Id, string Name, int Limit, int Price);

/// <summary>Les formules proposées. Changez ici les prix et les limites.</summary>
public static class Plans
{
    public static readonly Plan Free = new("gratuit", "Gratuit", 10, 0);

    public static readonly IReadOnlyList<Plan> All =
    [
        Free,
        new("plus", "Plus", 100, 29),
        new("pro", "Pro", 1000, 99)
    ];

    /// <summary>Formule en cours : un abonnement terminé redevient gratuit.</summary>
    public static Plan Of(Account account, DateTimeOffset now) =>
        account.PlanUntil is DateTimeOffset until && until > now ? All.FirstOrDefault(p => p.Id == account.PlanId) ?? Free : Free;
}

/// <summary>Compte les analyses de chaque mois. Le mois suivant repart de zéro.</summary>
public sealed class UsageCounter(Database database, TimeProvider clock)
{
    public int Count(Account account) =>
        (int)database.Query("SELECT count FROM usage WHERE account_id = $id AND month = $month", r => r.GetInt64(0),
            ("$id", account.Id), ("$month", Month())).SingleOrDefault();

    /// <summary>
    /// Réserve une analyse et renvoie son mois, ou null si la limite est atteinte.
    /// Tout se fait en une seule commande : dix demandes au même instant ne peuvent pas dépasser la limite.
    /// </summary>
    public string? Reserve(Account account)
    {
        string month = Month();
        int added = database.Execute(
            """
            INSERT INTO usage (account_id, month, count) VALUES ($id, $month, 1)
            ON CONFLICT (account_id, month) DO UPDATE SET count = count + 1 WHERE count < $limit
            """,
            ("$id", account.Id), ("$month", month), ("$limit", Plans.Of(account, clock.GetUtcNow()).Limit));
        return added == 1 ? month : null;
    }

    /// <summary>Rend l'analyse réservée quand elle n'a pas pu se faire.</summary>
    public void Refund(Account account, string month) => database.Execute(
        "UPDATE usage SET count = count - 1 WHERE account_id = $id AND month = $month AND count > 0", ("$id", account.Id), ("$month", month));

    private string Month() => clock.GetUtcNow().ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture);
}
