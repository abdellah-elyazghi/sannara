using System.Globalization;
using System.Text;

namespace Sannara.Analyzers;

/// <summary>Compare des noms qui se ressemblent à l'œil.</summary>
internal static class LookAlike
{
    // Caractère trompeur -> lettre qu'il imite
    private static readonly Dictionary<char, char> Homoglyphs = new()
    {
        ['0'] = 'o', ['1'] = 'l', ['i'] = 'l',
        // Alphabet cyrillique
        ['\u0430'] = 'a', ['\u0435'] = 'e', ['\u043E'] = 'o', ['\u0440'] = 'p',
        ['\u0441'] = 'c', ['\u0445'] = 'x', ['\u0443'] = 'y', ['\u0456'] = 'l',
        ['\u0455'] = 's', ['\u043A'] = 'k', ['\u043C'] = 'm'
    };

    /// <summary>Vrai si le texte contient une lettre étrangère qui imite une lettre latine.</summary>
    public static bool HasForeignLetters(string text) => text.Any(c => c > 127 && Homoglyphs.ContainsKey(c));

    /// <summary>Ramène un nom à sa forme visuelle : "acrne" et "acme" deviennent identiques.</summary>
    public static string Normalize(string text)
    {
        var result = new StringBuilder();

        // FormD sépare les accents des lettres, pour pouvoir les retirer.
        foreach (char c in text.ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                result.Append(Homoglyphs.GetValueOrDefault(c, c));
        }

        return result.ToString().Replace("rn", "m").Replace("vv", "w");
    }

    /// <summary>Consonnes du nom, sans répétition : "ledger", "ledgr" et "leddgerr" donnent "ldgr".</summary>
    public static string Skeleton(string text)
    {
        var result = new StringBuilder();
        foreach (char c in text)
        {
            if (!"aeiouy0".Contains(c) && (result.Length == 0 || result[^1] != c))
                result.Append(c);
        }
        return result.ToString();
    }

    /// <summary>Lettres latines simples et minuscules : sans accents, décorations ni alphabets étrangers.</summary>
    public static string ToLatin(string text)
    {
        string plain;
        try { plain = text.Normalize(NormalizationForm.FormKD); }
        catch (ArgumentException) { plain = text; } // texte mal encodé

        return string.Concat(plain.ToLowerInvariant()
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) is not (UnicodeCategory.NonSpacingMark or UnicodeCategory.Format))
            .Select(c => c > 127 ? Homoglyphs.GetValueOrDefault(c, c) : c));
    }

    /// <summary>Distance de Levenshtein : nombre de lettres à changer, ajouter ou retirer.</summary>
    public static int Distance(string a, string b)
    {
        int[] previous = Enumerable.Range(0, b.Length + 1).ToArray();

        for (int i = 1; i <= a.Length; i++)
        {
            int[] current = new int[b.Length + 1];
            current[0] = i;

            for (int j = 1; j <= b.Length; j++)
            {
                int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                current[j] = Math.Min(
                    Math.Min(current[j - 1] + 1, previous[j] + 1),
                    previous[j - 1] + cost);
            }

            previous = current;
        }

        return previous[b.Length];
    }
}
