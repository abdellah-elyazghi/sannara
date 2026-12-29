using System.Net.Mail;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using ZXing.Common;
using ZXing.QrCode;

namespace Sannara.Web.Accounts;

public record SignUpRequest(string? Name, string? Email, string? Password);
public record LoginRequest(string? Email, string? Password, bool Remember);
public record CodeRequest(string? Code, bool Remember);
public record EmailRequest(string? Email);
public record TokenRequest(string? Id, string? Token, string? Password);
public record PasswordRequest(string? Current, string? Next);
public record NameRequest(string? Name);
public record PlanRequest(string? Plan);

/// <summary>Inscription, connexion et réglages du compte.</summary>
public static class AccountEndpoints
{
    public const string RateLimit = "account";

    private const string WrongLogin = "E-mail ou mot de passe incorrect. Après cinq essais, le compte est bloqué 15 minutes.";
    private const string BadLink = "Ce lien n’est plus valable. Demandez-en un nouveau.";

    public static void MapAccounts(this WebApplication app)
    {
        // Trial : sur l’ordinateur du développeur, une formule s’active sans paiement.
        app.MapGet("/api/plans", () => new { Plans = Plans.All, Trial = app.Environment.IsDevelopment() });

        var open = app.MapGroup("/api/account").WithMetadata(new RequestSizeLimitAttribute(16 * 1024));
        open.MapGet("/", Me);
        open.MapPost("/logout", async (SignInManager<Account> signIn) => { await signIn.SignOutAsync(); return Done(); });

        // Ces adresses sont celles qu'un pirate essaierait en boucle.
        var limited = open.MapGroup("/").RequireRateLimiting(RateLimit);
        limited.MapPost("/signup", SignUp);
        limited.MapPost("/confirm", Confirm);
        limited.MapPost("/resend", Resend);
        limited.MapPost("/login", Login);
        limited.MapPost("/login/code", LoginCode);
        limited.MapPost("/forgot", Forgot);
        limited.MapPost("/reset", Reset);

        var mine = open.MapGroup("/").RequireAuthorization().RequireRateLimiting(RateLimit);
        mine.MapPost("/name", ChangeName);
        mine.MapPost("/password", ChangePassword);
        mine.MapPost("/disconnect-others", DisconnectOthers);
        mine.MapPost("/two-factor/start", StartTwoFactor);
        mine.MapPost("/two-factor/enable", EnableTwoFactor);
        mine.MapPost("/two-factor/disable", DisableTwoFactor);
        mine.MapPost("/plan", ChangePlan);
        mine.MapPost("/delete", Delete);
    }

    // ---------- Inscription ----------

    private static async Task<IResult> Me(HttpContext http, UserManager<Account> accounts, UsageCounter usage, TimeProvider clock)
    {
        if (await accounts.GetUserAsync(http.User) is not Account account)
            return Results.Ok(new { SignedIn = false });

        DateTimeOffset now = clock.GetUtcNow();
        Plan plan = Plans.Of(account, now);
        return Results.Ok(new
        {
            SignedIn = true,
            account.Email,
            account.Name,
            account.TwoFactor,
            account.CreatedAt,
            Plan = plan,
            PlanUntil = plan == Plans.Free ? null : account.PlanUntil,
            Used = usage.Count(account),
            ResetsOn = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero).AddMonths(1)
        });
    }

    private static async Task<IResult> SignUp(SignUpRequest request, UserManager<Account> accounts, Mailer mailer, SannaraOptions options, TimeProvider clock)
    {
        string name = (request.Name ?? "").Trim(), email = (request.Email ?? "").Trim(), password = request.Password ?? "";

        if (name.Length is 0 or > 60)
            return Error("Indiquez votre nom, en 60 caractères au maximum.");
        if (!IsEmail(email))
            return Error("Cette adresse e-mail est illisible.");
        if (PasswordRules.Check(password, email) is string problem)
            return Error(problem);

        Account? existing = await accounts.FindByEmailAsync(email);
        if (existing is { EmailConfirmed: true })
        {
            // Même réponse et même durée que pour un nouveau compte : on ne dit pas qui est inscrit.
            accounts.PasswordHasher.HashPassword(existing, password);
            mailer.Send(email, "Vous avez déjà un compte Sannara",
                $"Bonjour,\n\nQuelqu’un, sans doute vous, a voulu créer un compte avec cette adresse. Elle a déjà un compte.\n\n" +
                $"Mot de passe oublié ? {options.PublicUrl}/#oubli\n\nSi ce n’était pas vous, ignorez ce message.");
            return Sent(mailer, null);
        }

        // Un compte jamais confirmé ne bloque pas la vraie personne : elle repart de zéro, avec son mot de passe.
        if (existing is not null)
            await accounts.DeleteAsync(existing);

        var account = new Account { Email = email, Name = name, CreatedAt = clock.GetUtcNow() };
        IdentityResult created = await accounts.CreateAsync(account, password);
        if (!created.Succeeded)
            return Error("Le compte n’a pas pu être créé. Réessayez.");

        return Sent(mailer, await SendConfirmation(account, accounts, mailer, options));
    }

    private static async Task<IResult> Resend(EmailRequest request, UserManager<Account> accounts, Mailer mailer, SannaraOptions options)
    {
        Account? account = await accounts.FindByEmailAsync((request.Email ?? "").Trim());
        return Sent(mailer, account is { EmailConfirmed: false } ? await SendConfirmation(account, accounts, mailer, options) : null);
    }

    private static async Task<IResult> Confirm(TokenRequest request, UserManager<Account> accounts)
    {
        Account? account = await accounts.FindByIdAsync(request.Id ?? "");
        if (account is null || !(await accounts.ConfirmEmailAsync(account, Decode(request.Token))).Succeeded)
            return Error(BadLink);
        return Results.Ok(new { account.Email });
    }

    private static async Task<string> SendConfirmation(Account account, UserManager<Account> accounts, Mailer mailer, SannaraOptions options)
    {
        string link = Link(options, "confirmer", account, await accounts.GenerateEmailConfirmationTokenAsync(account));
        mailer.Send(account.Email, "Confirmez votre compte Sannara",
            $"Bonjour,\n\nOuvrez ce lien pour confirmer votre adresse. Il est valable 24 heures :\n{link}\n\n" +
            "Vous n’avez pas créé de compte ? Ignorez ce message, il sera effacé.");
        return link;
    }

    // ---------- Connexion ----------

    private static async Task<IResult> Login(LoginRequest request, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        string password = request.Password ?? "";
        Account? account = await accounts.FindByEmailAsync((request.Email ?? "").Trim());

        if (password.Length > PasswordRules.MaxLength)
            return Error(WrongLogin);
        if (account is null)
        {
            // Même durée de calcul que pour un vrai compte.
            accounts.PasswordHasher.HashPassword(new Account(), password);
            return Error(WrongLogin);
        }

        // Le mot de passe passe d'abord : sans lui, on n'apprend rien sur le compte.
        if (!(await signIn.CheckPasswordSignInAsync(account, password, lockoutOnFailure: true)).Succeeded)
            return await IsUnconfirmed(account, password, accounts)
                ? Results.BadRequest(new { Error = "Confirmez d’abord votre adresse avec le lien reçu par e-mail.", Code = "unconfirmed" })
                : Error(WrongLogin);

        var result = await signIn.PasswordSignInAsync(account, password, request.Remember, lockoutOnFailure: true);
        return result.RequiresTwoFactor ? Results.Ok(new { NeedsCode = true })
            : result.Succeeded ? Results.Ok(new { NeedsCode = false })
            : Error(WrongLogin);
    }

    private static async Task<bool> IsUnconfirmed(Account account, string password, UserManager<Account> accounts)
    {
        if (account.EmailConfirmed || await accounts.IsLockedOutAsync(account))
            return false;
        if (await accounts.CheckPasswordAsync(account, password))
            return true;
        await accounts.AccessFailedAsync(account);
        return false;
    }

    private static async Task<IResult> LoginCode(CodeRequest request, SignInManager<Account> signIn)
    {
        string code = Clean(request.Code);

        // Six chiffres : application. Sinon : code de secours, écrit « ABCDE-FGHIJ ».
        var result = code.Length == 6 && code.All(char.IsAsciiDigit)
            ? await signIn.TwoFactorAuthenticatorSignInAsync(code, request.Remember, rememberClient: false)
            : await signIn.TwoFactorRecoveryCodeSignInAsync((request.Code ?? "").Trim().ToUpperInvariant());

        return result.Succeeded ? Done() : Error("Ce code est incorrect ou n’est plus valable.");
    }

    // ---------- Mot de passe oublié ----------

    private static async Task<IResult> Forgot(EmailRequest request, UserManager<Account> accounts, Mailer mailer, SannaraOptions options)
    {
        Account? account = await accounts.FindByEmailAsync((request.Email ?? "").Trim());
        if (account is null)
            return Sent(mailer, null);

        string link = Link(options, "nouveau", account, await accounts.GeneratePasswordResetTokenAsync(account));
        mailer.Send(account.Email, "Nouveau mot de passe Sannara",
            $"Bonjour,\n\nOuvrez ce lien pour choisir un nouveau mot de passe. Il est valable 24 heures :\n{link}\n\n" +
            "Vous n’avez rien demandé ? Ignorez ce message, votre mot de passe ne change pas.");
        return Sent(mailer, link);
    }

    private static async Task<IResult> Reset(TokenRequest request, UserManager<Account> accounts)
    {
        Account? account = await accounts.FindByIdAsync(request.Id ?? "");
        if (account is null)
            return Error(BadLink);

        var result = await accounts.ResetPasswordAsync(account, Decode(request.Token), request.Password ?? "");
        if (!result.Succeeded)
            return Error(PasswordProblem(result) ?? BadLink);

        // Le lien prouve que l'adresse est à cette personne, et le nouveau mot de passe lève le blocage.
        account.EmailConfirmed = true;
        account.LockoutEnd = null;
        account.FailedCount = 0;
        await accounts.UpdateAsync(account);
        return Done();
    }

    // ---------- Réglages ----------

    private static async Task<IResult> ChangeName(NameRequest request, HttpContext http, UserManager<Account> accounts)
    {
        string name = (request.Name ?? "").Trim();
        if (name.Length is 0 or > 60)
            return Error("Indiquez votre nom, en 60 caractères au maximum.");

        Account account = await Current(http, accounts);
        account.Name = name;
        return Answer(await accounts.UpdateAsync(account));
    }

    private static async Task<IResult> ChangePassword(PasswordRequest request, HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        if (await CheckPassword(account, request.Current, signIn) is IResult refused)
            return refused;

        var result = await accounts.ChangePasswordAsync(account, request.Current!, request.Next ?? "");
        if (result.Succeeded)
            await signIn.RefreshSignInAsync(account); // les autres appareils sont déconnectés, pas celui-ci
        return Answer(result);
    }

    private static async Task<IResult> DisconnectOthers(HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        var result = await accounts.UpdateSecurityStampAsync(account);
        await signIn.RefreshSignInAsync(account);
        return Answer(result);
    }

    private static async Task<IResult> StartTwoFactor(HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        if (account.TwoFactor)
            return Error("La double vérification est déjà active.");

        await accounts.ResetAuthenticatorKeyAsync(account);
        await signIn.RefreshSignInAsync(account);

        string key = (await accounts.GetAuthenticatorKeyAsync(account))!;
        string uri = $"otpauth://totp/Sannara:{UrlEncoder.Default.Encode(account.Email)}?secret={key}&issuer=Sannara&digits=6";
        BitMatrix qr = new QRCodeWriter().encode(uri, ZXing.BarcodeFormat.QR_CODE, 0, 0);
        return Results.Ok(new { Key = string.Join(' ', key.Chunk(4).Select(c => new string(c))), Size = qr.Width, Path = Draw(qr) });
    }

    private static async Task<IResult> EnableTwoFactor(CodeRequest request, HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        if (account.TwoFactor)
            return Error("La double vérification est déjà active.");
        if (!await accounts.VerifyTwoFactorTokenAsync(account, TokenOptions.DefaultAuthenticatorProvider, Clean(request.Code)))
            return Error("Ce code est incorrect. Vérifiez l’heure de votre téléphone, puis réessayez.");

        await accounts.SetTwoFactorEnabledAsync(account, true);
        var codes = await accounts.GenerateNewTwoFactorRecoveryCodesAsync(account, 8);
        await signIn.RefreshSignInAsync(account);
        return Results.Ok(new { RecoveryCodes = codes });
    }

    private static async Task<IResult> DisableTwoFactor(PasswordRequest request, HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        if (await CheckPassword(account, request.Current, signIn) is IResult refused)
            return refused;

        account.AuthenticatorKey = null;
        account.RecoveryCodes = "";
        var result = await accounts.SetTwoFactorEnabledAsync(account, false);
        await signIn.RefreshSignInAsync(account);
        return Answer(result);
    }

    private static async Task<IResult> ChangePlan(PlanRequest request, HttpContext http, UserManager<Account> accounts, IHostEnvironment environment, TimeProvider clock)
    {
        if (Plans.All.FirstOrDefault(p => p.Id == request.Plan) is not Plan plan)
            return Error("Cette formule n’existe pas.");

        // Aucun paiement n'existe encore : une formule payante ne s'active que sur l'ordinateur du développeur.
        if (plan != Plans.Free && !environment.IsDevelopment())
            return Error("Le paiement n’est pas encore ouvert.");

        Account account = await Current(http, accounts);
        account.PlanId = plan.Id;
        account.PlanUntil = plan == Plans.Free ? null : clock.GetUtcNow().AddDays(30);
        return Answer(await accounts.UpdateAsync(account));
    }

    private static async Task<IResult> Delete(PasswordRequest request, HttpContext http, UserManager<Account> accounts, SignInManager<Account> signIn)
    {
        Account account = await Current(http, accounts);
        if (await CheckPassword(account, request.Current, signIn) is IResult refused)
            return refused;

        await accounts.DeleteAsync(account); // la base efface aussi les rapports et le compteur
        await signIn.SignOutAsync();
        return Done();
    }

    // ---------- Petits outils ----------

    private static async Task<Account> Current(HttpContext http, UserManager<Account> accounts) =>
        await accounts.GetUserAsync(http.User) ?? throw new BadHttpRequestException("Ce compte n’existe plus.", 401);

    /// <summary>Redemande le mot de passe avant une action sensible. Les essais ratés comptent pour le blocage.</summary>
    private static async Task<IResult?> CheckPassword(Account account, string? password, SignInManager<Account> signIn) =>
        password is { Length: > 0 and <= PasswordRules.MaxLength }
        && (await signIn.CheckPasswordSignInAsync(account, password, lockoutOnFailure: true)).Succeeded
            ? null : Error("Votre mot de passe actuel est incorrect. Après cinq essais, le compte est bloqué 15 minutes.");

    private static bool IsEmail(string email) =>
        email.Length <= 254 && MailAddress.TryCreate(email, out var address) && address.Address == email && address.Host.Contains('.');

    private static string Link(SannaraOptions options, string page, Account account, string token) =>
        // Après le « # », le lien n'est envoyé à aucun serveur et n'apparaît dans aucun journal.
        $"{options.PublicUrl.TrimEnd('/')}/#{page}={account.Id}.{WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token))}";

    private static string Decode(string? token)
    {
        try { return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token ?? "")); }
        catch (FormatException) { return ""; }
    }

    private static string Clean(string? code) => (code ?? "").Replace(" ", "").Replace("-", "");

    private static string Draw(BitMatrix qr)
    {
        var path = new StringBuilder();
        for (int y = 0; y < qr.Height; y++)
            for (int x = 0; x < qr.Width; x++)
                if (qr[x, y])
                    path.Append($"M{x} {y}h1v1h-1z");
        return path.ToString();
    }

    private static string? PasswordProblem(IdentityResult result) => result.Errors.FirstOrDefault(e => e.Code == "Password")?.Description;

    private static IResult Answer(IdentityResult result) =>
        result.Succeeded ? Done() : Error(PasswordProblem(result) ?? result.Errors.FirstOrDefault(e => e.Code == "ConcurrencyFailure")?.Description ?? "La modification a échoué.");

    /// <summary>Sans serveur d'e-mail, en local seulement, le lien est rendu à la page.</summary>
    private static IResult Sent(Mailer mailer, string? link) => Results.Ok(new { Local = mailer.IsLocal, Link = mailer.IsLocal ? link : null });

    private static IResult Done() => Results.Ok(new { Ok = true });

    private static IResult Error(string message) => Results.BadRequest(new { Error = message });
}
