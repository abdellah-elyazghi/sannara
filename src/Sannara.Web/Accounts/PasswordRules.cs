using Microsoft.AspNetCore.Identity;

namespace Sannara.Web.Accounts;

/// <summary>
/// Un mot de passe long vaut mieux qu'un mot de passe compliqué : 10 caractères au moins, et rien de courant.
/// </summary>
public class PasswordRules : IPasswordValidator<Account>
{
    public const int MinLength = 10;
    public const int MaxLength = 128;

    private static readonly string[] Common =
    [
        "password", "motdepasse", "azerty", "qwerty", "123456", "654321", "111111", "000000", "abcdef", "iloveyou", "jetaime",
        "bonjour", "admin", "welcome", "soleil", "maroc", "casablanca", "sannara", "bismillah", "football", "raja", "wydad"
    ];

    public Task<IdentityResult> ValidateAsync(UserManager<Account> manager, Account account, string? password) =>
        Task.FromResult(Check(password ?? "", account.Email) is string problem
            ? IdentityResult.Failed(new IdentityError { Code = "Password", Description = problem })
            : IdentityResult.Success);

    public static string? Check(string password, string email)
    {
        if (password.Length < MinLength)
            return $"Choisissez un mot de passe d’au moins {MinLength} caractères.";
        if (password.Length > MaxLength)
            return $"Ce mot de passe dépasse {MaxLength} caractères.";
        if (password.Distinct().Count() < 5)
            return "Ce mot de passe répète trop les mêmes caractères.";

        // Il doit rester assez de caractères une fois les mots les plus courants et l'adresse retirés.
        string rest = password.ToLowerInvariant();
        string user = email.Split('@')[0].ToLowerInvariant();
        if (user.Length >= 4)
            rest = rest.Replace(user, "");
        foreach (string word in Common)
            rest = rest.Replace(word, "");

        return rest.Length < 6 ? "Ce mot de passe est trop facile à deviner. Essayez trois ou quatre mots sans rapport entre eux." : null;
    }
}
