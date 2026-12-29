using Sannara.Enrichment;
using Sannara.Web.Accounts;

namespace Sannara.Web;

/// <summary>Chaque jour : efface les vieux rapports et les comptes jamais confirmés, puis met à jour la liste des sites piégés.</summary>
public class DailyWork(
    IncidentStore reports, AccountStore accounts, ReportedSites reported, SannaraOptions options, TimeProvider clock, ILogger<DailyWork> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(24), clock);
        do
        {
            try
            {
                reports.DeleteExpired();
                accounts.DeleteUnconfirmed(clock.GetUtcNow().AddDays(-7));
            }
            catch (Exception e) { log.LogError(e, "Le nettoyage quotidien a échoué."); }

            if (options.CheckReportedSites)
            {
                try { await reported.RefreshAsync(stop); }
                catch (Exception e) when (!stop.IsCancellationRequested) { log.LogWarning("Liste des sites piégés indisponible. {Reason}", e.Message); }
            }
        }
        while (await timer.WaitForNextTickAsync(stop));
    }
}
