using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Sannara.Analyzers;
using Sannara.Scoring;

namespace Sannara.Eval;

/// <summary>
/// Écrit les règles du moteur C# dans un fichier JavaScript lu par le site (docs/regles.js).
/// Les règles n'existent ainsi qu'à un seul endroit : le C#.
/// </summary>
public static class SiteRules
{
    private const BindingFlags Hidden = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;

    // Seuls ces modules servent aux liens et aux SMS.
    private static readonly string[] Modules =
        ["UrlAnalyzer", "DomainName", "HostingList", "LinkShapeAnalyzer", "LinkExtractor", "LinkChecker", "LookAlike", "TextHeuristicsAnalyzer", "SmsLureAnalyzer"];

    public static string Build(IEnumerable<string> watchedDomains)
    {
        var rules = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["WatchedDomains"] = watchedDomains.Select(d => d.Trim().ToLowerInvariant()).ToArray(),
            ["Weights"] = ReadWeights()
        };

        foreach (string module in Modules)
        {
            Type type = typeof(UrlAnalyzer).Assembly.GetType("Sannara.Analyzers." + module, throwOnError: true)!;

            foreach (FieldInfo field in type.GetFields(Hidden).Where(f => f.IsInitOnly && !f.Name.StartsWith('<')))
                rules[$"{module}.{field.Name}"] = Convert(field.GetValue(null));

            foreach (MethodInfo method in type.GetMethods(Hidden).Where(m => m.ReturnType == typeof(Regex) && m.GetParameters().Length == 0))
                rules[$"{module}.{method.Name}"] = Convert(method.Invoke(null, null));
        }

        var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, NewLine = "\n" };
        return "// Fichier généré depuis le C#. Ne pas modifier à la main :\n"
            + "// dotnet run --project src/Sannara.Eval -- --site docs/regles.js\n"
            + $"globalThis.SANNARA_REGLES = {JsonSerializer.Serialize(rules, options)};\n";
    }

    private static JsonElement ReadWeights()
    {
        using Stream stream = typeof(WeightedScoringEngine).Assembly.GetManifestResourceStream("weights.json")!;
        return JsonDocument.Parse(stream).RootElement.Clone();
    }

    private static object? Convert(object? value) => value switch
    {
        Regex regex => new { source = ToJavaScript(regex.ToString()), flags = regex.Options.HasFlag(RegexOptions.IgnoreCase) ? "iu" : "u" },
        Dictionary<char, char> map => map.ToDictionary(p => p.Key.ToString(), p => p.Value.ToString()),
        string text => text,
        ITuple tuple => Enumerable.Range(0, tuple.Length).Select(i => Convert(tuple[i])).ToArray(),
        IEnumerable list => list.Cast<object?>().Select(Convert).ToArray(),
        _ => value
    };

    // En C#, \w, \d et \b connaissent toutes les langues. En JavaScript, seulement l'anglais.
    private static string ToJavaScript(string pattern)
    {
        const string word = @"\p{L}\p{Mn}\p{Nd}\p{Pc}";
        var result = new System.Text.StringBuilder();
        bool inClass = false;

        for (int i = 0; i < pattern.Length; i++)
        {
            char c = pattern[i];
            if (c == '\\')
            {
                char next = pattern[++i];
                result.Append(next switch
                {
                    'w' => inClass ? word : $"[{word}]",
                    'd' => @"\p{Nd}",
                    'b' => $"(?:(?<=[{word}])(?![{word}])|(?<![{word}])(?=[{word}]))",
                    _ => "\\" + next
                });
                continue;
            }

            if (c == '[') inClass = true;
            if (c == ']') inClass = false;
            result.Append(c);
        }

        // Un nom de groupe répété est permis en C#, pas dans tous les navigateurs. Le site n'utilise que « word ».
        return result.ToString().Replace("(?<ending>", "(?:");
    }
}
