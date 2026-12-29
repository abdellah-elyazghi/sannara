using Microsoft.AspNetCore.Identity;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Web.Accounts;

namespace Sannara.Web;

/// <summary>Fait une analyse pour le compte connecté : compteur, analyse, puis enregistrement du rapport.</summary>
public class Scanner(UserManager<Account> accounts, UsageCounter usage, ScanService scan, IncidentStore store, SannaraOptions options)
{
    public async Task<IResult> ScanAsync(HttpContext http, ArtifactType type, string name, byte[] content)
    {
        if (await accounts.GetUserAsync(http.User) is not Account account)
            return Results.Unauthorized();

        if (usage.Reserve(account) is not string month)
            return Results.Json(new { error = "Vous avez utilisé toutes vos analyses de ce mois.", code = "limit" }, statusCode: 402);

        bool done = false;
        try
        {
            Incident incident = await scan.ScanAsync(type, name, content, options.CheckDomainAge, http.RequestAborted);
            store.Add(account.Id, incident);
            done = true;
            return Results.Ok(incident);
        }
        catch (UnreadableArtifactException e)
        {
            return SannaraServer.Error(e.Message);
        }
        finally
        {
            if (!done) // une analyse ratée ne compte pas
                usage.Refund(account, month);
        }
    }
}
