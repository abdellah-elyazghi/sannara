using System.Security.Cryptography;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Enrichment;
using Sannara.Scoring;

namespace Sannara.Web;

/// <summary>Enchaîne les étapes : analyse isolée, sites déjà signalés, âge des domaines, score, rapport.</summary>
public class ScanService(
    IArtifactAnalysisClient analyzer, IDomainAgeLookup domainAge, WeightedScoringEngine engine, TimeProvider clock,
    ReportedSites reported)
{
    private const string AgeRule = "DOMAIN_RECENT_AGE";
    private const string ReportedRule = "DOMAIN_REPORTED";
    private const int RecentDays = 7;
    private const int MaxLookups = 5;

    public async Task<Incident> ScanAsync(
        ArtifactType type, string name, byte[] content, bool online, CancellationToken cancellation = default)
    {
        ArtifactAnalysis analysis = await analyzer.AnalyzeAsync(type, content, cancellation);
        var signals = analysis.Signals.ToList();
        var notEvaluated = analysis.NotEvaluated.ToList();

        if (!reported.IsReady)
            notEvaluated.Add(ReportedRule);
        else if (analysis.Domains.Select(reported.Find).FirstOrDefault(site => site is not null) is string site)
            signals.Add(new Signal(ReportedRule, $"{site} figure dans une liste publique de sites piégés"));

        IReadOnlyList<DomainAge> ages = online ? await FindAgesAsync(analysis.Domains, cancellation) : [];

        if (FindRecent(ages) is Signal recent)
            signals.Add(recent);
        // « Évalué » seulement si l'âge de tous les domaines est connu.
        else if (!online || ages.Any(a => a.RegisteredAt is null) || CountNames(analysis.Domains) > MaxLookups)
            notEvaluated.Add(AgeRule);

        AnalysisReport report = engine.Evaluate(type, signals);
        int total = engine.GetRules(type).Count;
        DateTimeOffset now = clock.GetUtcNow();

        return new Incident(
            "1.0",
            $"INC-{now:yyyyMMdd}-{RandomNumberGenerator.GetHexString(6)}",
            now,
            new Artifact(type, name, analysis.Email?.From, analysis.Email?.Subject,
                content.Length, Convert.ToHexStringLower(SHA256.HashData(content))),
            new Verdict(report.Score, report.Level),
            new Coverage(online ? "online" : "offline", total - notEvaluated.Count, total, notEvaluated),
            report.Signals.OrderByDescending(s => s.Points).ToList(),
            analysis.Email?.Authentication,
            new Iocs(analysis.Ips, analysis.Domains, analysis.Urls, analysis.Attachments),
            ages);
    }

    private static IEnumerable<string> GetNames(IEnumerable<string> domains) => domains.Select(DomainName.GetMain).Distinct();

    private static int CountNames(IEnumerable<string> domains) => GetNames(domains).Count();

    private async Task<IReadOnlyList<DomainAge>> FindAgesAsync(IReadOnlyList<string> domains, CancellationToken cancellation) =>
        await Task.WhenAll(GetNames(domains).Take(MaxLookups).Select(async name =>
            new DomainAge(name, await domainAge.GetRegistrationDateAsync(name, cancellation))));

    private Signal? FindRecent(IReadOnlyList<DomainAge> ages)
    {
        foreach (DomainAge age in ages)
        {
            if (age.RegisteredAt is DateTimeOffset date && (clock.GetUtcNow() - date).TotalDays is var days and < RecentDays)
                return new Signal(AgeRule, $"{age.Domain} créé il y a {Math.Max(0, (int)days)} jour(s)");
        }

        return null;
    }
}
