using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>Repère la pression psychologique dans un texte, en français et en anglais.</summary>
public static class TextHeuristicsAnalyzer
{
    private const int MaxLength = 100_000;

    // Les textes sont comparés sans accents ni majuscules.
    // Français et anglais, puis les formules les plus courantes en espagnol, portugais et allemand.
    private static readonly (string Name, Regex Pattern)[] Families =
    [
        ("urgence", Build(
            @"urgent(e|es|s)?", @"immediatement", @"sans delai", @"derniere chance", @"dernier rappel",
            @"(sous|dans les|d'ici) (24|48|72) ?h(eures)?", @"expire(ra)? (aujourd'hui|bientot|dans|le)", @"a expire",
            @"immediately", @"(within|in) (the next )?(12|24|48|72) ?h(ou)?rs?", @"(final|last) (notice|warning|reminder|chance|attempt)",
            @"(expires?|expiring) (today|soon|in|on)", @"(has|have|is|are|about to) expired?", @"act (now|fast)", @"action (is )?(required|needed)",
            @"as soon as possible", @"time.sensitive", @"important (notice|update|security)",
            @"urgentemente", @"ultimo aviso", @"(en|em) 24 horas", @"expira (hoy|hoje|em|en)", @"acao necessaria",
            @"dringend", @"sofort", @"letzte (mahnung|erinnerung|chance)", @"innerhalb von (24|48) stunden", @"lauft ab|abgelaufen")),

        ("menace", Build(
            @"compte.{0,30}(suspendu|bloque|ferme|desactive|limite|restreint)", @"(suspension|fermeture|blocage) de votre compte",
            @"poursuites? judiciaires?", @"(activite|connexion) (suspecte|inhabituelle)", @"acces non autorise", @"paiement (refuse|echoue)",
            @"(account|wallet|access|mailbox|subscription|payment|card|service).{0,30}(suspended|locked|closed|disabled|limited|terminated|restricted|deactivated|declined|cancell?ed|blocked|on hold)",
            @"legal action", @"(suspicious|unusual|unrecognized) (activity|sign.?in|log.?in|signin activity)", @"unauthori[sz]ed (access|transaction|login)",
            @"(new device|just logged into) .{0,30}(account|sign)", @"data breach", @"avoid (suspension|interruption|losing)", @"(could not|unable to|failed to) (process|deliver)",
            @"(conta|cuenta|cartao|tarjeta).{0,30}(suspens[ao]|suspendida|bloquead[ao]|cancelad[ao])", @"atividade suspeita", @"actividad sospechosa",
            @"(intimacao|notificacao) judicial", @"(encomenda|paquete|pedido).{0,40}(retid[ao]|devolvid[ao]|retenido|taxad[ao])",
            @"konto.{0,30}(gesperrt|eingeschrankt|deaktiviert)", @"verdachtige aktivitat")),

        ("demande sensible", Build(
            @"(confirm|verifi|valid|mett|saisi|actualis)\w* (a jour )?(vos|votre) (identifiants?|mot de passe|coordonnees|informations|compte|identite|carte|paiement|abonnement)",
            @"code (de verification|de securite|recu par sms)", @"carte bancaire", @"virement", @"frais de (livraison|douane|port)",
            @"(confirm|verify|update|validate|restore|review|secure|unlock|reactivate|activate) (your|the) (account|password|identity|information|payment|billing|wallet|email|e-mail|details|mailbox|activity|subscription|address)",
            @"(sign|log) in to (your|continue|verify|review|confirm)", @"gift cards?", @"wire transfer", @"bank details", @"(seed|recovery|secret) phrase", @"connect your wallet",
            @"(confirme|verifique|atualize|actualice|regularize) (seus|sua|seu|su|sus) \w+", @"pague (as|a) taxas?", @"via pix|pagamento via",
            @"(bestatigen|aktualisieren|uberprufen|verifizieren) sie (ihre?n?|die)")),

        ("gain", Build(
            @"vous avez (gagne|ete (selectionne|choisi))", @"felicitations", @"(reclam|recuper)ez (votre|vos)", @"cadeau (gratuit|offert)", @"bon d'achat",
            @"(you have|you've|you) (won|been (selected|chosen))", @"claim (your|now|my|the)", @"(exclusive|free|special|loyalty|cash) (reward|gift|bonus|prize)s?",
            @"congratulations", @"airdrop", @"free spins", @"(answer|complete|take) (our|a|the|this) (short |quick |brief )?survey", @"your (reward|prize|winnings|inheritance|bonus)",
            @"voce (ganhou|foi (selecionado|sorteado))", @"(resgat|reclam)\w+ (seus?|suas?|su|tu)", @"parabens", @"pontos (acumulados|expira\w*|livelo)", @"ha ganado|has ganado|felicidades",
            @"sie haben gewonnen", @"herzlichen gluckwunsch", @"(kostenlos|gratis)\w* (geschenk|testen|sichern|freispiele)", @"freispiele", @"gewinnen sie|gewinner")),
    ];

    /// <summary>
    /// Signale le texte si deux familles différentes sont présentes.
    /// Le mot « urgent » seul est trop banal pour compter. Une seule famille dans l'objet du message
    /// est un indice plus faible, signalé à part.
    /// </summary>
    public static Signal? Analyze(string text)
    {
        string normalized = Normalize(text);

        var found = Families
            .Select(f => (f.Name, Match: f.Pattern.Match(normalized)))
            .Where(f => f.Match.Success)
            .Select(f => $"{f.Name} (« {f.Match.Value} »)")
            .ToList();

        return found.Count >= 2
            ? new Signal("TEXT_URGENCY_COERCION", string.Join(" + ", found))
            : null;
    }

    /// <summary>Première formule de pression trouvée dans un objet d'e-mail, ou null.</summary>
    public static Signal? AnalyzeSubject(string subject)
    {
        string normalized = Normalize(subject);

        foreach (var (name, pattern) in Families)
        {
            if (pattern.Match(normalized) is { Success: true } match)
                return new Signal("SUBJECT_PRESSURE", $"{name} dans l'objet (« {match.Value} »)");
        }

        return null;
    }

    private static Regex Build(params string[] expressions) =>
        // NonBacktracking : un texte piégé ne peut pas bloquer l'analyse.
        new($@"\b({string.Join('|', expressions)})\b", RegexOptions.NonBacktracking);

    internal static string Normalize(string text)
    {
        if (text.Length > MaxLength)
            text = text[..MaxLength];

        var result = new StringBuilder(text.Length);
        bool lastWasSpace = false;

        // FormKC ramène les lettres décoratives (𝐔𝐫𝐠𝐞𝐧𝐭) à des lettres ordinaires.
        foreach (char c in Clean(ToPlainLetters(text)).ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            bool isSpace = char.IsWhiteSpace(c);
            if (!(isSpace && lastWasSpace))
                result.Append(isSpace ? ' ' : c == '’' ? '\'' : c);
            lastWasSpace = isSpace;
        }

        return result.ToString();
    }

    private static string ToPlainLetters(string text)
    {
        try { return text.Normalize(NormalizationForm.FormKC); }
        catch (ArgumentException) { return text; } // texte mal encodé
    }

    // Retire les caractères invisibles, parfois glissés au milieu des mots pour tromper les filtres.
    private static string Clean(string text) => string.Concat(text.Where(c =>
        !char.IsSurrogate(c) && CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.Format));
}
