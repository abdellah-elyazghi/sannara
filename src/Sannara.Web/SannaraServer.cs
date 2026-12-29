using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Sannara.Analyzers;
using Sannara.Enrichment;
using Sannara.Scoring;
using Sannara.Web.Accounts;

namespace Sannara.Web;

/// <summary>Assemble le site : réglages, sécurité et adresses de l'API.</summary>
public static class SannaraServer
{
    private const string ScanLimit = "scan";

    public static WebApplication Create(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var options = builder.Configuration.GetSection("Sannara").Get<SannaraOptions>() ?? new();

        string dataPath = options.DataPath.Length > 0
            ? options.DataPath
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sannara");

        builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = ArtifactAnalyzer.MaxSizeBytes);
        builder.Services.ConfigureHttpJsonOptions(o => IncidentJson.Configure(o.SerializerOptions));

        AddAnalysis(builder.Services, options, dataPath);
        AddAccounts(builder.Services, dataPath, builder.Environment.IsDevelopment());
        AddRateLimits(builder.Services, options);

        var app = builder.Build();
        app.Services.GetRequiredService<Mailer>(); // arrête le démarrage si les e-mails ne sont pas réglés en ligne

        Protect(app);
        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            // Après une mise à jour, le navigateur ne doit pas mélanger l'ancienne et la nouvelle page.
            OnPrepareResponse = file => file.Context.Response.Headers.CacheControl = "no-cache"
        });
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();

        app.MapAccounts();
        MapScans(app, options);
        MapReports(app);
        return app;
    }

    // ---------- Services ----------

    private static void AddAnalysis(IServiceCollection services, SannaraOptions options, string dataPath)
    {
        services.AddSingleton(options);
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<WeightedScoringEngine>();
        services.AddSingleton<IDomainAgeLookup>(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<WhoisDomainAgeLookup>>();
            return new RegistryDomainAgeLookup(
                new RdapDomainAgeLookup(new HttpClient { Timeout = TimeSpan.FromSeconds(10) }),
                new WhoisDomainAgeLookup(log: reason => logger.LogWarning("Âge du domaine inconnu. {Reason}", reason)));
        });
        services.AddSingleton(new ReportedSites(new HttpClient { Timeout = TimeSpan.FromMinutes(2) }, dataPath));
        services.AddSingleton<IArtifactAnalysisClient>(new WorkerClient(
            new AnalyzerSettings(options.WatchedDomains, options.TrustedAuthServers, options.TrustedSenders),
            TimeSpan.FromSeconds(options.AnalysisTimeoutSeconds)));
        services.AddSingleton<ScanService>();
        services.AddScoped<Scanner>();
    }

    private static void AddAccounts(IServiceCollection services, string dataPath, bool local)
    {
        services.AddDataProtection();
        services.AddSingleton(new Database(dataPath));
        services.AddSingleton<AccountStore>();
        services.AddSingleton<IUserStore<Account>>(provider => provider.GetRequiredService<AccountStore>());
        services.AddSingleton<UsageCounter>();
        services.AddSingleton<IncidentStore>();
        services.AddSingleton<Mailer>();
        services.AddHostedService<DailyWork>();

        services.AddIdentityCore<Account>(identity =>
            {
                identity.User.RequireUniqueEmail = true;
                identity.User.AllowedUserNameCharacters = ""; // l'adresse e-mail est déjà vérifiée à l'inscription
                identity.SignIn.RequireConfirmedEmail = true;
                identity.Lockout.MaxFailedAccessAttempts = 5;
                identity.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                // Les règles sont dans PasswordRules.
                identity.Password.RequiredLength = 1;
                identity.Password.RequireDigit = identity.Password.RequireLowercase = false;
                identity.Password.RequireUppercase = identity.Password.RequireNonAlphanumeric = false;
            })
            .AddPasswordValidator<PasswordRules>()
            .AddSignInManager()
            .AddTokenProvider<DataProtectorTokenProvider<Account>>(TokenOptions.DefaultProvider) // liens des e-mails
            .AddTokenProvider<AuthenticatorTokenProvider<Account>>(TokenOptions.DefaultAuthenticatorProvider);

        services.Configure<PasswordHasherOptions>(hasher => hasher.IterationCount = 210_000); // conseil de l'OWASP pour PBKDF2-SHA512
        services.Configure<SecurityStampValidatorOptions>(stamp => stamp.ValidationInterval = TimeSpan.FromMinutes(1));

        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        foreach (string scheme in new[] { IdentityConstants.ApplicationScheme, IdentityConstants.TwoFactorUserIdScheme })
            services.Configure<CookieAuthenticationOptions>(scheme, cookie =>
            {
                cookie.Cookie.Name = scheme == IdentityConstants.ApplicationScheme ? "sannara" : "sannara-code";
                cookie.Cookie.HttpOnly = true;                 // illisible par le JavaScript
                cookie.Cookie.SameSite = SameSiteMode.Strict;  // jamais envoyé depuis un autre site
                cookie.Cookie.SecurePolicy = local ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
            });
        services.Configure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme, cookie =>
        {
            cookie.ExpireTimeSpan = TimeSpan.FromDays(14);
            cookie.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
            cookie.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
        });
        services.AddAuthorization();
    }

    private static void AddRateLimits(IServiceCollection services, SannaraOptions options) => services.AddRateLimiter(limiter =>
    {
        limiter.AddPolicy(AccountEndpoints.RateLimit, http => RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = options.AccountRequestsPerMinute, Window = TimeSpan.FromMinutes(1) }));

        limiter.AddPolicy(ScanLimit, http => RateLimitPartition.GetFixedWindowLimiter(
            http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));

        limiter.RejectionStatusCode = 429;
        limiter.OnRejected = async (context, cancellation) => await context.HttpContext.Response.WriteAsJsonAsync(
            new { error = "Trop de demandes en peu de temps. Réessayez dans une minute." }, cancellation);
    });

    // ---------- Protections communes ----------

    private static void Protect(WebApplication app)
    {
        // Derrière un serveur web placé sur la même machine, retrouve la vraie adresse du visiteur.
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.Use(async (context, next) =>
        {
            var headers = context.Response.Headers;
            // Si du code suspect atteignait la page malgré tout, le navigateur refuserait de l'exécuter.
            headers.ContentSecurityPolicy =
                "default-src 'self'; img-src 'self' blob:; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "no-referrer";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

            if (context.Request.Path.StartsWithSegments("/api"))
            {
                headers.CacheControl = "no-store";

                // Un autre site ne peut pas ajouter cet en-tête : il ne peut donc rien faire à votre place.
                if (!HttpMethods.IsGet(context.Request.Method) && !context.Request.Headers.ContainsKey("X-Sannara"))
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsJsonAsync(new { error = "Demande refusée." });
                    return;
                }
            }
            await next();
        });
    }

    // ---------- Analyses ----------

    private static void MapScans(WebApplication app, SannaraOptions options)
    {
        var scans = app.MapGroup("/api/scan").RequireAuthorization().RequireRateLimiting(ScanLimit);

        scans.MapPost("/file", async (HttpContext http, Scanner scanner) =>
        {
            if (!http.Request.Headers.TryGetValue("X-File-Name", out var name))
                return Error("Nom de fichier manquant.");

            using var body = new MemoryStream();
            await http.Request.Body.CopyToAsync(body, http.RequestAborted);
            byte[] content = body.ToArray();
            string fileName = Uri.UnescapeDataString(name.ToString());

            return await scanner.ScanAsync(http, ArtifactAnalyzer.DetectFileType(fileName, content), fileName, content);
        });

        scans.MapPost("/text", (TextRequest request, HttpContext http, Scanner scanner) =>
        {
            string text = (request.Text ?? "").Trim();

            // Une adresse sans espace est un lien, sinon c'est un message.
            bool isUrl = !text.Any(char.IsWhiteSpace) && (text.Contains('.') || text.Contains("://"));

            return scanner.ScanAsync(http, isUrl ? Domain.ArtifactType.Url : Domain.ArtifactType.Sms,
                isUrl ? text : "Message texte", Encoding.UTF8.GetBytes(text));
        });

        // Niveau d'isolation réellement constaté sur cette machine. Le détail d'un problème reste sur la machine.
        app.MapGet("/api/status", async (IArtifactAnalysisClient client) => new
        {
            isolation = await client.GetIsolationAsync(),
            problem = app.Environment.IsDevelopment() ? (client as WorkerClient)?.IsolationProblem : null
        });
    }

    // ---------- Rapports ----------

    private static void MapReports(WebApplication app)
    {
        var reports = app.MapGroup("/api/incidents").RequireAuthorization();

        reports.MapGet("/", (ClaimsPrincipal user, IncidentStore store) => store.GetAll(IdOf(user)));

        // Une ligne JSON par rapport : format lu par la plupart des outils de sécurité.
        reports.MapGet("/export", (ClaimsPrincipal user, IncidentStore store) => Results.File(
            Encoding.UTF8.GetBytes(string.Concat(store.GetAll(IdOf(user)).Select(i => JsonSerializer.Serialize(i, IncidentJson.Options) + "\n"))),
            "application/x-ndjson", "sannara-analyses.ndjson"));

        reports.MapDelete("/", (ClaimsPrincipal user, IncidentStore store) => Results.Ok(new { deleted = store.DeleteAll(IdOf(user)) }));

        reports.MapDelete("/{id}", (string id, ClaimsPrincipal user, IncidentStore store) =>
            store.Delete(IdOf(user), id) ? Results.Ok(new { deleted = id }) : Results.NotFound());
    }

    private static string IdOf(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier)!;

    internal static IResult Error(string message) => Results.BadRequest(new { error = message });
}

public record TextRequest(string? Text);
