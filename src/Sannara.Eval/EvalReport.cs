using System.Text;
using Sannara.Domain;

namespace Sannara.Eval;

public record EvalResult(
    int Number, string Source, bool IsPhishing, AnalysisReport Report, IReadOnlyList<string> NotEvaluated);

public static class EvalReport
{
    /// <summary>Ligne du fichier de détail, qui relie un numéro du rapport à son fichier.</summary>
    public static string ToCsv(EvalResult r) =>
        $"{r.Number};\"{r.Source.Replace("\"", "\"\"")}\";{(r.IsPhishing ? "oui" : "non")};{r.Report.Score};{Rules(r)}";

    /// <summary>Rapport anonyme : des numéros, des scores et des règles, jamais d'objet ni d'adresse.</summary>
    public static string Build(IReadOnlyList<EvalResult> results, int unreadable)
    {
        var phishing = results.Where(r => r.IsPhishing).ToList();
        var legitimate = results.Where(r => !r.IsPhishing).ToList();
        var high = results.Where(r => r.Report.Level == RiskLevel.HighRisk).ToList();

        var text = new StringBuilder();
        text.AppendLine("# Évaluation de Sannara").AppendLine();
        text.AppendLine($"{phishing.Count} phishings et {legitimate.Count} messages légitimes, hors ligne. Fichiers illisibles : {unreadable}.").AppendLine();
        text.AppendLine("| Mesure | Résultat | Objectif |").AppendLine("|---|---|---|");
        text.AppendLine($"| Précision : phishings parmi les « Risque élevé » | {Rate(high.Count(r => r.IsPhishing), high.Count)} | ≥ 90 % |");
        text.AppendLine($"| Rappel : phishings au moins « Suspects » | {Rate(phishing.Count(r => r.Report.Level != RiskLevel.NoStrongSignal), phishing.Count)} | ≥ 80 % |");
        text.AppendLine($"| Faux positifs : légitimes en « Risque élevé » | {Rate(high.Count(r => !r.IsPhishing), legitimate.Count)} | ≤ 2 % |");
        text.AppendLine($"| Légitimes au moins « Suspects » | {Rate(legitimate.Count(r => r.Report.Level != RiskLevel.NoStrongSignal), legitimate.Count)} | — |");

        if (phishing.Count is > 0 and < 100 || legitimate.Count is > 0 and < 100)
            text.AppendLine().AppendLine("**Attention : échantillon trop petit pour conclure** (moins de 100 messages dans un groupe).");

        AppendList(text, "Phishings manqués", phishing.Where(r => r.Report.Level == RiskLevel.NoStrongSignal));
        AppendList(text, "Messages légitimes signalés", legitimate.Where(r => r.Report.Level != RiskLevel.NoStrongSignal));

        text.AppendLine().AppendLine("## Règles déclenchées").AppendLine();
        text.AppendLine("| Règle | Phishings | Légitimes |").AppendLine("|---|---|---|");
        foreach (string rule in results.SelectMany(r => r.Report.Signals).Select(s => s.Rule).Distinct().Order())
            text.AppendLine($"| {rule} | {Count(phishing, rule)} | {Count(legitimate, rule)} |");

        // Sans résultat SPF/DKIM/DMARC, les fausses alertes de ces règles ne sont pas mesurées.
        text.AppendLine().AppendLine($"Authentification vérifiable : {Rate(phishing.Count(HasAuthentication), phishing.Count)} des phishings, {Rate(legitimate.Count(HasAuthentication), legitimate.Count)} des légitimes.");

        return text.ToString();
    }

    private static string Rules(EvalResult result) => string.Join(' ', result.Report.Signals.Select(s => s.Rule));

    private static int Count(List<EvalResult> results, string rule) =>
        results.Count(r => r.Report.Signals.Any(s => s.Rule == rule));

    private static bool HasAuthentication(EvalResult result) => !result.NotEvaluated.Contains("AUTH_MISSING");

    private static string Rate(int count, int total) =>
        total == 0 ? "non mesurable" : $"{100.0 * count / total:0.#} % ({count}/{total})";

    private static void AppendList(StringBuilder text, string title, IEnumerable<EvalResult> results)
    {
        const int max = 50;
        var list = results.ToList();
        text.AppendLine().AppendLine($"## {title} ({list.Count})").AppendLine();

        if (list.Count == 0)
            text.AppendLine("Aucun.");
        foreach (EvalResult result in list.OrderByDescending(r => r.Report.Score).Take(max))
            text.AppendLine($"- message {result.Number} : {result.Report.Score}/100 ({Rules(result)})");
        if (list.Count > max)
            text.AppendLine($"- … et {list.Count - max} autres");
    }
}
