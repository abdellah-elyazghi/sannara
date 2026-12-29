namespace Sannara.Web.Accounts;

public class Account
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Email { get; set; } = "";
    public string NormalizedEmail { get; set; } = "";
    public bool EmailConfirmed { get; set; }
    public string Name { get; set; } = "";
    public string? PasswordHash { get; set; }
    public string SecurityStamp { get; set; } = "";
    public bool TwoFactor { get; set; }

    /// <summary>Clé de la double vérification, chiffrée.</summary>
    public string? AuthenticatorKey { get; set; }

    /// <summary>Empreintes des codes de secours restants, séparées par des points-virgules.</summary>
    public string RecoveryCodes { get; set; } = "";

    public int FailedCount { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public string PlanId { get; set; } = Plans.Free.Id;
    public DateTimeOffset? PlanUntil { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Augmente à chaque modification, pour refuser deux modifications simultanées.</summary>
    public long Version { get; set; }
}
