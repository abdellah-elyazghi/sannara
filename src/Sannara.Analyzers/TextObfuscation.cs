using System.Text.RegularExpressions;

namespace Sannara.Analyzers;

/// <summary>Repère un texte déguisé pour échapper aux filtres.</summary>
internal static partial class TextObfuscation
{
    public static string? Find(string text)
    {
        if (DecorativeLetters().IsMatch(text))
            return "lettres décoratives à la place de lettres ordinaires";
        if (InvisibleInWord().IsMatch(text))
            return "caractères invisibles cachés à l'intérieur des mots";
        if (MixedAlphabets().IsMatch(text))
            return "mots qui mélangent plusieurs alphabets";
        return null;
    }

    // Au moins quatre lettres mathématiques de suite : 𝐔𝐫𝐠𝐞𝐧𝐭 (codées sur deux caractères).
    [GeneratedRegex(@"(\uD835[\uDC00-\uDFFF]){4,}")]
    private static partial Regex DecorativeLetters();

    // Zéro-largeur ou césure invisible entre deux lettres latines.
    [GeneratedRegex(@"[A-Za-z][\u200B\u2060\uFEFF\u00AD][A-Za-z]")]
    private static partial Regex InvisibleInWord();

    // Lettre cyrillique ou grecque collée à des lettres latines.
    [GeneratedRegex(@"[A-Za-z]{2}[\u0370-\u03FF\u0400-\u04FF][A-Za-z]|[A-Za-z][\u0370-\u03FF\u0400-\u04FF][A-Za-z]{2}")]
    private static partial Regex MixedAlphabets();
}
