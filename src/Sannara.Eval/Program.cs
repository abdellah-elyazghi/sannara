using System.Text;
using Sannara.Analyzers;
using Sannara.Domain;
using Sannara.Eval;
using Sannara.Scoring;

// Usage : dotnet run -c Release --project src/Sannara.Eval -- <dossier> [rapport.md] [detail.csv]
// Un message est classé d'après son fichier ou son sous-dossier : « phishing… » ou « legitime… ».
// Un fichier « phishing….txt » ou « legitime….txt » est une liste de liens, un par ligne.
// Usage : dotnet run --project src/Sannara.Eval -- --site docs/regles.js
// Exporte les règles des liens et des SMS vers le site.
// Le rapport est anonyme. Le détail contient les noms de fichiers : gardez-le pour vous.

Console.OutputEncoding = Encoding.UTF8;

if (args is ["--site", string target])
{
    File.WriteAllText(target, SiteRules.Build(EvalSettings.Load().WatchedDomains));
    Console.WriteLine($"Règles écrites dans {target}.");
    return 0;
}

if (args.Length == 0 || !Directory.Exists(args[0]))
{
    Console.Error.WriteLine("Indiquez un dossier existant. Exemple : dotnet run --project src/Sannara.Eval -- eval/emails");
    return 1;
}

// Les réglages sont ceux de l'application, pour mesurer ce qui est vraiment utilisé.
var analyzer = new ArtifactAnalyzer(EvalSettings.Load());
var engine = new WeightedScoringEngine();
var results = new List<EvalResult>();
int unreadable = 0;

foreach (LabeledEmail email in EmailSource.Read(args[0]))
{
    try
    {
        ArtifactAnalysis analysis = analyzer.Analyze(email.Type, email.Content);
        results.Add(new EvalResult(results.Count + 1, email.Source, email.IsPhishing,
            engine.Evaluate(email.Type, analysis.Signals), analysis.NotEvaluated));
    }
    catch (UnreadableArtifactException)
    {
        unreadable++;
    }

    if ((results.Count + unreadable) % 500 == 0)
        Console.Error.WriteLine($"{results.Count + unreadable} messages lus...");
}

if (results.Count == 0)
{
    Console.Error.WriteLine("Aucun message trouvé. Rangez-les dans un sous-dossier « legitime » ou « phishing ».");
    return 1;
}

string report = EvalReport.Build(results, unreadable);
Console.WriteLine(report);

if (args.Length > 1)
    File.WriteAllText(args[1], report);

if (args.Length > 2)
    File.WriteAllLines(args[2], results.Select(EvalReport.ToCsv).Prepend("numero;fichier;phishing;score;regles"), new UTF8Encoding(true));

return 0;
