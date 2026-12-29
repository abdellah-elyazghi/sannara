using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;

namespace Sannara.Web.Accounts;

/// <summary>
/// Relie ASP.NET Core Identity à la base de données.
/// Identity décide (mots de passe, blocage, double vérification), cette classe ne fait que lire et écrire.
/// </summary>
public sealed class AccountStore(Database database, IDataProtectionProvider protection) :
    IUserPasswordStore<Account>, IUserEmailStore<Account>, IUserSecurityStampStore<Account>, IUserLockoutStore<Account>,
    IUserTwoFactorStore<Account>, IUserAuthenticatorKeyStore<Account>, IUserTwoFactorRecoveryCodeStore<Account>
{
    private const string Columns =
        "id, email, normalized_email, email_confirmed, name, password_hash, security_stamp, two_factor, authenticator_key, " +
        "recovery_codes, failed_count, lockout_end, plan, plan_until, created_at, version";

    private readonly IDataProtector _keys = protection.CreateProtector("Sannara.AuthenticatorKey");

    // ---------- Lecture et écriture ----------

    public Task<IdentityResult> CreateAsync(Account account, CancellationToken cancellation)
    {
        try
        {
            database.Execute($"INSERT INTO accounts ({Columns}) VALUES ({string.Join(", ", Columns.Split(", ").Select(c => "$" + c))})", Values(account));
            return Task.FromResult(IdentityResult.Success);
        }
        catch (SqliteException e) when (e.SqliteErrorCode == 19) // adresse déjà prise au même instant
        {
            return Task.FromResult(IdentityResult.Failed(new IdentityError { Code = "DuplicateEmail", Description = "Ce compte existe déjà." }));
        }
    }

    public Task<IdentityResult> UpdateAsync(Account account, CancellationToken cancellation)
    {
        string changes = string.Join(", ", Columns.Split(", ").Where(c => c is not ("id" or "version")).Select(c => $"{c} = ${c}"));
        int updated = database.Execute(
            $"UPDATE accounts SET {changes}, version = version + 1 WHERE id = $id AND version = $version", Values(account));

        if (updated == 0)
            return Task.FromResult(IdentityResult.Failed(new IdentityError { Code = "ConcurrencyFailure", Description = "Le compte vient d’être modifié ailleurs. Réessayez." }));

        account.Version++;
        return Task.FromResult(IdentityResult.Success);
    }

    public Task<IdentityResult> DeleteAsync(Account account, CancellationToken cancellation)
    {
        database.Execute("DELETE FROM accounts WHERE id = $id", ("$id", account.Id));
        return Task.FromResult(IdentityResult.Success);
    }

    public Task<Account?> FindByIdAsync(string id, CancellationToken cancellation) => Task.FromResult(Find("id", id));

    public Task<Account?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellation) =>
        Task.FromResult(Find("normalized_email", normalizedEmail));

    // L'adresse e-mail sert aussi de nom d'utilisateur.
    public Task<Account?> FindByNameAsync(string normalizedName, CancellationToken cancellation) => FindByEmailAsync(normalizedName, cancellation);

    /// <summary>Efface les comptes jamais confirmés.</summary>
    public int DeleteUnconfirmed(DateTimeOffset before) => database.Execute(
        "DELETE FROM accounts WHERE email_confirmed = 0 AND created_at < $before", ("$before", before.ToUnixTimeSeconds()));

    private Account? Find(string column, string value) =>
        database.Query($"SELECT {Columns} FROM accounts WHERE {column} = $value", Read, ("$value", value)).SingleOrDefault();

    private static (string, object?)[] Values(Account a) =>
    [
        ("$id", a.Id), ("$email", a.Email), ("$normalized_email", a.NormalizedEmail), ("$email_confirmed", a.EmailConfirmed ? 1 : 0),
        ("$name", a.Name), ("$password_hash", a.PasswordHash), ("$security_stamp", a.SecurityStamp), ("$two_factor", a.TwoFactor ? 1 : 0),
        ("$authenticator_key", a.AuthenticatorKey), ("$recovery_codes", a.RecoveryCodes), ("$failed_count", a.FailedCount),
        ("$lockout_end", a.LockoutEnd?.ToUnixTimeSeconds()), ("$plan", a.PlanId), ("$plan_until", a.PlanUntil?.ToUnixTimeSeconds()),
        ("$created_at", a.CreatedAt.ToUnixTimeSeconds()), ("$version", a.Version)
    ];

    private static Account Read(SqliteDataReader row) => new()
    {
        Id = row.GetString(0),
        Email = row.GetString(1),
        NormalizedEmail = row.GetString(2),
        EmailConfirmed = row.GetInt64(3) == 1,
        Name = row.GetString(4),
        PasswordHash = row.IsDBNull(5) ? null : row.GetString(5),
        SecurityStamp = row.GetString(6),
        TwoFactor = row.GetInt64(7) == 1,
        AuthenticatorKey = row.IsDBNull(8) ? null : row.GetString(8),
        RecoveryCodes = row.GetString(9),
        FailedCount = (int)row.GetInt64(10),
        LockoutEnd = ReadDate(row, 11),
        PlanId = row.GetString(12),
        PlanUntil = ReadDate(row, 13),
        CreatedAt = DateTimeOffset.FromUnixTimeSeconds(row.GetInt64(14)),
        Version = row.GetInt64(15)
    };

    private static DateTimeOffset? ReadDate(SqliteDataReader row, int column) =>
        row.IsDBNull(column) ? null : DateTimeOffset.FromUnixTimeSeconds(row.GetInt64(column));

    // ---------- Double vérification ----------

    public Task SetAuthenticatorKeyAsync(Account account, string key, CancellationToken cancellation) =>
        Set(() => account.AuthenticatorKey = _keys.Protect(key));

    public Task<string?> GetAuthenticatorKeyAsync(Account account, CancellationToken cancellation)
    {
        try { return Task.FromResult(account.AuthenticatorKey is null ? null : _keys.Unprotect(account.AuthenticatorKey)); }
        catch (CryptographicException) { return Task.FromResult<string?>(null); } // clé de chiffrement perdue
    }

    public Task ReplaceCodesAsync(Account account, IEnumerable<string> codes, CancellationToken cancellation) =>
        Set(() => account.RecoveryCodes = string.Join(';', codes.Select(Hash)));

    public async Task<bool> RedeemCodeAsync(Account account, string code, CancellationToken cancellation)
    {
        var codes = account.RecoveryCodes.Split(';').ToList();
        if (!codes.Remove(Hash(code)))
            return false;

        account.RecoveryCodes = string.Join(';', codes); // un code de secours ne sert qu'une fois
        return (await UpdateAsync(account, cancellation)).Succeeded;
    }

    public Task<int> CountCodesAsync(Account account, CancellationToken cancellation) =>
        Task.FromResult(account.RecoveryCodes.Split(';', StringSplitOptions.RemoveEmptyEntries).Length);

    private static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));

    // ---------- Accès simples demandés par Identity ----------

    public Task<string> GetUserIdAsync(Account account, CancellationToken c) => Task.FromResult(account.Id);
    public Task<string?> GetUserNameAsync(Account account, CancellationToken c) => Task.FromResult<string?>(account.Email);
    public Task SetUserNameAsync(Account account, string? name, CancellationToken c) => Set(() => account.Email = name ?? "");
    public Task<string?> GetNormalizedUserNameAsync(Account account, CancellationToken c) => Task.FromResult<string?>(account.NormalizedEmail);
    public Task SetNormalizedUserNameAsync(Account account, string? name, CancellationToken c) => Set(() => account.NormalizedEmail = name ?? "");
    public Task<string?> GetEmailAsync(Account account, CancellationToken c) => Task.FromResult<string?>(account.Email);
    public Task SetEmailAsync(Account account, string? email, CancellationToken c) => Set(() => account.Email = email ?? "");
    public Task<bool> GetEmailConfirmedAsync(Account account, CancellationToken c) => Task.FromResult(account.EmailConfirmed);
    public Task SetEmailConfirmedAsync(Account account, bool confirmed, CancellationToken c) => Set(() => account.EmailConfirmed = confirmed);
    public Task<string?> GetNormalizedEmailAsync(Account account, CancellationToken c) => Task.FromResult<string?>(account.NormalizedEmail);
    public Task SetNormalizedEmailAsync(Account account, string? email, CancellationToken c) => Set(() => account.NormalizedEmail = email ?? "");
    public Task<string?> GetPasswordHashAsync(Account account, CancellationToken c) => Task.FromResult(account.PasswordHash);
    public Task SetPasswordHashAsync(Account account, string? hash, CancellationToken c) => Set(() => account.PasswordHash = hash);
    public Task<bool> HasPasswordAsync(Account account, CancellationToken c) => Task.FromResult(account.PasswordHash is not null);
    public Task<string?> GetSecurityStampAsync(Account account, CancellationToken c) => Task.FromResult<string?>(account.SecurityStamp);
    public Task SetSecurityStampAsync(Account account, string stamp, CancellationToken c) => Set(() => account.SecurityStamp = stamp);
    public Task<bool> GetTwoFactorEnabledAsync(Account account, CancellationToken c) => Task.FromResult(account.TwoFactor);
    public Task SetTwoFactorEnabledAsync(Account account, bool enabled, CancellationToken c) => Set(() => account.TwoFactor = enabled);
    public Task<bool> GetLockoutEnabledAsync(Account account, CancellationToken c) => Task.FromResult(true);
    public Task SetLockoutEnabledAsync(Account account, bool enabled, CancellationToken c) => Task.CompletedTask; // toujours actif
    public Task<DateTimeOffset?> GetLockoutEndDateAsync(Account account, CancellationToken c) => Task.FromResult(account.LockoutEnd);
    public Task SetLockoutEndDateAsync(Account account, DateTimeOffset? end, CancellationToken c) => Set(() => account.LockoutEnd = end);
    public Task<int> GetAccessFailedCountAsync(Account account, CancellationToken c) => Task.FromResult(account.FailedCount);
    public Task<int> IncrementAccessFailedCountAsync(Account account, CancellationToken c) => Task.FromResult(++account.FailedCount);
    public Task ResetAccessFailedCountAsync(Account account, CancellationToken c) => Set(() => account.FailedCount = 0);

    private static Task Set(Action change)
    {
        change();
        return Task.CompletedTask;
    }

    public void Dispose() { }
}
