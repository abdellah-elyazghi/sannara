using System.Text.RegularExpressions;
using Sannara.Domain;

namespace Sannara.Analyzers;

/// <summary>
/// Reconnaît les scénarios d'arnaque par SMS : amende, colis, cadeau, proche en détresse, compte bloqué…
/// Un sujet seul ne suffit jamais : il faut aussi un moyen de contact (lien, numéro, WhatsApp) ou une demande.
/// Langues : français, anglais, espagnol, arabe et darija (lettres arabes ou latines).
/// </summary>
internal class SmsLureAnalyzer(UrlAnalyzer urls)
{
    // Extensions réservées aux États : personne d'autre ne peut y créer un site.
    private static readonly string[] GovernmentSites = ["gov.ma", "gouv.fr", "gov", "gov.uk", "gc.ca", "gov.au", "gob.es", "gov.sa", "gov.ae", "gov.in"];

    // Les textes sont comparés sans accents, sans majuscules et sans voyelles arabes.
    private const string Pay =
        @"pay\w*|regl\w+|regularis\w*|acquitt\w*|settle\w*|pague|pagar|abon\w+|khell?es\w*|\w*ادفع\w*|\w*دفع\w*|\w*سداد\w*|\w*تسديد\w*|\w*اداء\w*|\w*خلص\w*";
    private const string Blocked =
        @"suspen\w+|bloqu\w+|block\w*|lock\w*|restrict\w*|restreint\w*|restric\w+|limit(e|ee|ado|ada)|(been|is|temporarily|are) limited|desactiv\w*|deactivat\w*|disabl\w+|clotur\w*|closed|terminat\w*|expir\w+|revoked|cancel\w*|annul\w*|on hold|deconnect\w*|disconnect\w*|bloka\w*|tbloka\w*|mbloqu\w*|\w*محظور\w*|\w*حظر\w*|\w*ايقاف\w*|\w*اغلاق\w*|\w*تجميد\w*|\w*موقوف\w*|\w*توقيف\w*|\w*بلوك\w*";
    private const string Account =
        @"comptes?|accounts?|accts?|acct|a/c|cartes?|cards?|cuentas?|tarjetas?|atm|online|banking|access|acces|acceso|abonnement|subscription|membership|suscripcion|ligne|sim|esim|wallet|kyc|yono|netbanking|paypal|netflix|amazon|apple ?id|icloud|electricity|power|profile?|service|documents?|pytm|pyt.?m|\w*حساب\w*|\w*بطاق\w*|lcompte\w*|lkart\w*";
    private const string Change =
        @"mettre a jour|mettez a jour|mise a jour|actualis\w+|confirm\w*|verif\w+|valid\w+|identifi\w+|renseignez (vos|votre)|remplir|remplissez|saisi\w+|complet\w+|incomplet\w*|incorrect\w*|updat\w+|re-?activ\w*|restor\w*|unlock\w*|deblo\w+|regularis\w*|retabl\w+|renouvel\w*|renew\w*|submit|provide|secure|link|actuali\w+|active|activa\w*|activer|authentif\w+|manqu\w+|\w*تحديث\w*|\w*تاكيد\w*|\w*تنشيط\w*|\w*تفعيل\w*|akked\w*";
    private const string Personal =
        @"informations?|infos?|coordonnees|donnees|identite|identity|details?|data|datos|informacion|password|mot de passe|pan|kyc|aadhar|bvn|ssn|carte (vitale|vitale?|bancaire|bleue)|compte|account|acct|cuenta|adresse|address|formulaire|form|identifiants?|espace client|dossier|securite|pass (securite|digital|cyberplus)|trusted (user|device)|copie de votre (cin|carte|piece|passeport)|mode de paiement|mobile (no|number)|\w*بيانات\w*|\w*معلومات\w*|\w*حساب\w*|\w*بطاق\w*|m3loumat\w*|ma3loumat\w*";
    private const string Parcel =
        @"colis|livraison|acheminement|frais de (port|reprogrammation|livraison|douane)|parcels?|packages?|pkg|deliver\w*|re-?deliver\w*|shipments?|shipping|courier|envoi|courrier|affranchissement|paquetes?|pedido|envio|entrega|\w*طرد\w*|\w*شحن\w*|\w*توصيل\w*|\w*كولي\w*|lcolis|koli\w*";
    private const string ParcelTrouble =
        @"frais|fees?|charges?|cost|postage|taxes?|customs|douan\w*|aduana\w*|tasas?|unpaid|attente|pending|suspend\w*|suspen\w*|bloqu\w*|interromp\w*|echou\w*|echec|fail\w*|missed|attempted|unable|couldn'?t|could not|not (be )?deliver\w*|tent\w+|essaye|retourn\w*|return\w*|reten\w*|retenu\w*|held|on hold|stopped|erron\w*|incorrect\w*|incomplet\w*|wrong|insuffis\w*|probleme|problem|issue|entrepot|depot|warehouse|arriv\w+|erreur|error|await\w*|re-?arrang\w*|expediteur|waiting|en route|on its way|scheduled?|re-?schedul\w*|re-?program\w*|reprogramm\w*|re-?book|rebook|confirm\w*|updat\w*|mise? a jour|mettre a jour|choisi\w*|suivez|suivi|track\w*|instructions?|recuper\w*|collect\w*|not home|absen\w*|"
        + Pay + @"|\w*رسوم\w*|\w*جمارك\w*|\w*عنوان\w*|\w*تعذر\w*|\w*معلق\w*|7bess?|m7bouss?";
    private const string Fine =
        @"amendes?|infractions?|contraventions?|proces[- ]verbal|exces de vitesse|radar|antai|stationnement|speeding|traffic (ticket|violation|offen[cs]e|fine)|parking (fine|ticket|charge|penalty|violation|invoice)|penalty charge|unpaid (fine|ticket|toll)s?|tolls?|e-?zpass|fastrak|sunpass|linkt|peage|multas?|sancion|peaje|crit'?air|vignette|permis .{0,20}suspendu|mokhalaf\w*|moukhalaf\w*|mukhalaf\w*|mou?khalfa|ghara?ma|\w*مخالف\w*|\w*غرام\w*|\w*محضر\w*";
    private const string FineDemand =
        @"impaye\w*|unpaid|outstanding|overdue|en retard|retard|relance|rappel|poursuites?|major\w+|dossier|montant|consult\w+|due|owed?|balance|penalt\w*|avoid|eviter|late fees?|pendiente|" + Pay + @"|\w*متابع\w*|\w*مستحق\w*";
    private const string Prize =
        @"(vous avez|tu as|avez) (ete )?(gagne|remporte|selectionne|choisi|tire au sort|recompense)\w*|(ete|etes) (l'heureux )?(gagnant|selectionne|recompense|tire au sort)\w*|vous (est|sont) (reserve|offert)\w*|(you|number|no|email|mobile|mob|sim)\.? ?(have|has|'ve|ve|are|was|were|is|just)? ?(been |a |the )?(won|win|winner|selected|awarded|chosen)|(have|has) (been )?(awarded|won|selected)|(claim|collect|redeem|reclame\w*|recuper\w*|recever\w*) (your|you|ur|the|now|votre|le|la|vos|a|my)? ?(free |exclusive |special )?(prize|gift|reward\w*|bonus|points|cadeau|prix|lot|recompense|gain|cheque|voucher|package|win\w*)|(your|votre|ur) (free |exclusive |special )?(prize|gift|reward|cadeau|recompense|lot)|reward points?|lucky (draw|winner)|lottery|loterie|jackpot|(ha|has) (sido )?(ganado|seleccionad[oa])|premio|rbe?7ti?\w*|rbahti?\w*|offre \d+ \w+ (gratuit|offert)\w*|(vous )?offre .{0,25}gratuit\w*|(obtenez|recevez) .{0,20}gratuit\w*|(get|claim) (your |a |the )?free|\w*ربحت\w*|\w*فزت\w*|\w*جائز\w*|\w*جايز\w*|\w*هديتك\w*|هديه\w* .{0,20}(بانتظارك|تنتظرك)|\w*مجانيه .{0,30}(للمطالبه|اضغط)|(numero|abonnement|forfait|iphone|samsung|smartphone) .{0,25}(gratuit|offert|reserve)\w*";
    private const string Refund =
        @"rembours\w+|indemnis\w+|refund\w*|rebates?|overcharged|reembolso|devolucion|surfactur\w*|debitee? (a )?(2|deux) (fois|reprises)|cheque energie|prime|aides? (de l'etat|a la|exceptionnelle|financiere)|(eligible|admissible) a |aide .{0,30}\d+([.,]\d+)? ?(€|euros?|dh)|(reclam\w+|convertir) .{0,20}(formation|solde|budget)|(funds?|payment|money|deposit) .{0,25}(sent to you|to you due|waiting for you)|sends? you (funds?|money)|cpf|c\.? ?p\.? ?f|(formation|droits) .{0,30}(gratuit\w*|financee?|prise en charge|expir\w*|active\w*)|allocation|stimulus|grants?|relief fund|compensation|tax return|trop.percu|\w*استرداد\w*|\w*تعويض\w*|\w*دعم مالي\w*|da3m";
    private const string Job =
        @"(earn|gagne[rz]|gana\w*) .{0,30}(\d{2,} ?(dh|dhs|mad|€|euros?|\$|rs)|money|argent|dinero|daily|day|jour|dia|week|semaine)|make money|(part|full)[- ]time|work (from|at) home|job (offer|vacanc\w*)|online job|offre d'emploi|teletravail|travail a domicile|travaill\w+ (a domicile|depuis|chez vous)|recrut\w+ .{0,40}(salaire|par jour|\d{2,})|(daily|monthly) (salary|income|wage)|salaire|investi(r|ssez|ssement)|invest(ment|ing)?|trading|crypto|bitcoin|usdt|(loan|credit|pret|prestamo)s? .{0,40}(approv\w*|instant|quick|cash|accept\w*|aprobad\w*)|(approv\w*|instant|quick|personal|pre-?approved) .{0,20}(loan|cash|credit)|\w*استثمار\w*|\w*(دخل|راتب) اضافي\w*|(million|billion)\w* .{0,60}(transfer|charity|business|fund\w*|partner)|inheritance|\w*قرض\w*|\w*وظيف\w*|khedma .{0,20}(dar|online)";
    private const string Relative =
        @"papa|maman|mamie|papi|papy|(mon|ma) (cher|chere|cheri\w*)|mum+y?|mom+y?|dad+y?|mam|grandma|grandpa|nan|mama|hijo|hija|baba|walida?|\w*ماما\w*|\w*امي\w*|\w*بابا\w*|\w*ابي\w*|\w*الوالد\w*|\w*يما\w*|(ton|ta|votre) (fils|fille)|your (son|daughter)";
    private const string PhoneTrouble =
        @"nouveau (numero|num|portable|telephone|tel)|(change|perdu|casse|vole|abime|cass[ée]e?) .{0,20}(numero|num|telephone|tel|portable|gsm)|(telephone|portable|tel|gsm) .{0,25}(casse|perdu|vole|tombe|abime|panne|hs|marche plus)|(new|temp|temporary|this|spare|other|different) (phone )?(number|num|no|phone|cell)|(broke\w*|smash\w*|lost|crack\w*|damag\w*|drop\w*|stolen|water damage\w*) .{0,25}(phone|mobile|cell)|(phone|mobile|cell|fone)\w* .{0,30}(broke\w*|smash\w*|lost|crack\w*|damag\w*|stolen|work|repair\w*|water|die|died|dead)|(friend\w*|mates?) (phone|mobile)|numero nuevo|nuevo numero|(numero|nmra|nemra|ra9mi?) (l?jdid\w*|tani\w*|lakhra?)|(tele\w*|tilifoun|portable|gsm) .{0,20}(khser\w*|tkhes?ser\w*|therres\w*|tserre9\w*|sre9\w*|da3\w*|mcha\w*)|\w*رقمي الجديد\w*|رقم\w* .{0,12}جديد\w*|\w*(هاتف|تلفون|تيليفون|تليفون|جوال)\w* .{0,20}(انكسر|تكسر|ضاع|سرق|تسرق|خسر|تعطل|طاح)\w*|(انكسر|تكسر|ضاع|سرق|تسرق|خسر|تعطل)\w* .{0,15}\w*(هاتف|تلفون|تيليفون|تليفون|جوال)\w*";
    private const string SendMoney =
        @"(envoie|envoyer|envoi|vire|virer|prete|preter|avance|depanne|send|transfer|lend|wire|pay|payer|borrow|sift|sifet|ssift|3tini|sellef\w*)\w* .{0,40}(argent|euros?|eur|dh|dhs|dirhams?|mad|€|\$|£|money|cash|flous|flouss|recharge|\d{2,5})|(ارسل|صيفط|سيفط|حول|سلف)\w* .{0,30}(فلوس|مال|مبلغ|درهم|دراهم|\d{2,5})\w*|besoin (d'argent|que tu (paies|payes|regles))|(pay|owe) .{0,20}(bill|invoice|debt)";
    private const string AskCode =
        @"(envoie|envoyez|envoyer|donne|donnez|renvoie|communique|transmet\w*|send|give|forward|tell|share|sift\w*|sifet\w*|3tini|gol\w*|ارسل|صيفط|سيفط|عطيني|اعطني)[ -].{0,37}(l?code|otp|\w*كود\w*|\w*رمز\w*)|(l?code|\w*كود\w*|\w*رمز\w*) .{0,50}(sift\w*|sifet\w*|3tih|3tini|صيفط\w*|سيفط\w*|عطيني|ارسله\w*)";
    private const string Bill =
        @"facture|invoice|bill|echeance|dette|debt|outstanding|unpaid|impaye\w*|overdue|(payment|paiement|prelevement|debit|direct debit|pago|cobro)|montant de";
    private const string BillTrouble =
        @"impaye\w*|unpaid|overdue|outstanding|en retard|retard de|reste a payer|en attente|fail\w*|declin\w*|refus\w*|reject\w*|rejet\w*|unable|unsuccessful|couldn'?t|could not|not (been )?(paid|processed|received|updated?)|(wasn'?t|was not) \w+|echou\w*|pendiente|regularis\w*|defaillance|erreur|processed|updated? your|update";
    private const string Alert =
        @"(suspicious|unusual|unrecogni[sz]ed|irregular|unauthori[sz]ed|unknown|new location|suspecte?s?|suspicieu\w+|inhabituell?e?s?|inconnue?|sospechos[oa]|no reconocid[oa]) .{0,25}(activit\w*|actividad|transaction\w*|transaccion\w*|log.?in\w*|sign.?in\w*|connexion|payee|device|appareil|dispositivo|payment|paiement|ip|acces\w*|attempts?|charge|cargo|retrait|beneficiary|inicio)|(new|nouvel(le)?|nuevo) .{0,12}(payee|device|log.?in|sign.?in|appareil|connexion|beneficiaire|dispositivo)|(retrait|esim|e-sim|transaction|activation) .{0,20}(a ete|est) (demande|commande)\w*|demande d'activation|(payee|login|log-in|device|payment|transaction|transfer|charge) .{0,60}(was not you|wasn'?t you|not you|if this was|if not|was added|unauthori[sz]ed|attempt\w*|detected|on hold)|connexions? (suspect\w*|suspicieu\w*|inhabituel\w*)|didn'?t (authenticate|authori[sz]e|make|request)|(lost |your )(iphone|device|phone).{0,20}(located|found)|(n'est|n'etes) pas (vous|a l'origine)|si (ce n'est|il ne s'agit) pas (de )?vous|si no (has sido|fue|eres|ha sido|reconoce)\w*";
    private const string Contact =
        @"whats.?app|watsap|telegram|viber|cliqu\w+|clic|reclame[rz]|mettre a jour imperativement|commandez|click|tap|lien|link|enlace|ci.dessous|below|call|appele\w*|rappele\w*|contact\w*|telephone\w* au|llame|reply|repond\w*|jaweb\w*|visit|اتصل\w*|اضغط\w*|\w*رابط\w*|\w*واتس\w*|\w*للتواصل\w*|\w*اتصال\w*|\w*زياره\w*|يرجي|الرجاء|المرجو|سجل|dkhol|dkhel|klik\w*|rendez-vous sur|formulaire|site (internet|web)|suivez|instructions?|(veuillez|please|pls|kindly|merci de|imperativement) .{0,30}(pay\w*|regl\w*|confirm\w*|updat\w*|verif\w*|mettre a jour|remplir|renouvel\w*|submit|provide|regularis\w*)";

    private static readonly Regex HasContact = Build(Contact);
    private static readonly Regex HasNumber = new(@"[+٠-٩0-9]([ .-]?[٠-٩0-9]){8,13}", RegexOptions.NonBacktracking);
    private static readonly Regex HasRelative = Build(Relative);
    private static readonly Regex HasPhoneTrouble = Build(PhoneTrouble);
    // « Mon téléphone est cassé, écris-moi sur mon nouveau numéro » : le scénario complet, même sans « maman ».
    private static readonly Regex BrokenThenNew = Build(
        @"(cass\w*|perdu|vole|broke\w*|smash\w*|lost|damag\w*|tkhes?ser\w*|تكسر\w*|انكسر\w*|ضاع\w*) .{0,80}(nouveau (numero|num)|new number|ra9mi? (l)?jdid|\w*رقمي الجديد\w*)");
    private static readonly Regex HasSendMoney = Build(SendMoney);
    private static readonly Regex HasAskCode = Build(AskCode);
    private static readonly Regex NeverShare = Build(
        @"(ne|jamais|pas|not|never|don'?t|no) .{0,25}(partag\w*|communiqu\w*|divulgu\w*|transmet\w*|donne\w*|envoye\w*|shar\w*|disclos\w*|giv\w*|send|compart\w*)|\w*مشارك\w*|l?wi-?fi|\w*واي ?فاي\w*|immeuble|portail|porte|door|gate|mat(3tich|siftch|3tiwch)\w*");

    // Un vrai message d'entreprise renvoie vers un contact déjà connu, sans donner de lien ni de numéro.
    private static readonly Regex KnownContact = Build(
        @"au dos de (votre|la) carte|(back|reverse) of (your|the) card|votre (conseiller|agence|banque|medecin)|(en|dans (une|nos|votre)|a l'|passez? (a l'|en ))agences?|(ignore[rz]?|ignorer) (ce|cet|this)|(can|please) ignore|call your bank");

    // « bl0cked », « m0ney » : un zéro caché dans un mot pour tromper les filtres.
    private static readonly Regex HiddenZero = new(@"([a-z])0([a-z])", RegexOptions.NonBacktracking);

    // Chaque scénario : son code, son explication, et les deux idées qui doivent être proches l'une de l'autre.
    private static readonly (string Rule, string Meaning, Regex Pattern)[] Lures =
    [
        ("SMS_FAKE_FINE", "amende ou péage à payer, avec un lien ou un numéro", Near(Fine, FineDemand)),
        ("SMS_FAKE_PARCEL", "colis à débloquer, avec un lien ou un numéro", Near(Parcel, ParcelTrouble)),
        ("SMS_FAKE_PARCEL", "livraison manquée, avec un lien ou un numéro", Near("(missed|tried) (you|to deliver)|no ?one was (available|home)", "deliver\\w*|redeliver\\w*|re-?arrange|re-?schedule|slot|visit")),
        ("SMS_FAKE_PRIZE", "cadeau ou gain à récupérer, avec un lien ou un numéro", Build(Prize)),
        ("SMS_ACCOUNT_THREAT", "compte ou carte présenté comme bloqué", Near(Account, Blocked)),
        ("SMS_ACCOUNT_THREAT", "activité inconnue annoncée pour faire réagir vite", Build(Alert)),
        ("SMS_DATA_REQUEST", "demande de mettre à jour ou de confirmer des informations", Near(Change, Personal)),
        ("SMS_DATA_REQUEST", "carte Vitale à commander ou à renouveler par message", Near("carte vi?tale", "expir\\w*|disponible|commande\\w*|renouvel\\w*|mettre a jour|mise a jour")),
        ("SMS_DATA_REQUEST", "renouvellement demandé par un lien", Near("renouvel\\w+|renew\\w*", "echeance|obligatoire|expir\\w*|required|nom de domaine|domain")),
        ("SMS_EASY_MONEY", "remboursement ou aide à réclamer par un lien", Build(Refund)),
        ("SMS_EASY_MONEY", "argent facile, emploi ou prêt proposé par un inconnu", Build(Job)),
        ("SMS_UNPAID_BILL", "facture ou paiement à régulariser", Near(Bill, BillTrouble))
    ];

    public IEnumerable<Signal> Analyze(string text, IReadOnlyList<Link> links)
    {
        // Un message dont tous les liens mènent à un site officiel ne tend pas de piège.
        if (links.Count > 0 && links.All(IsOfficial))
            yield break;

        // Les mots de l'adresse sont déjà jugés par les règles sur les liens.
        foreach (Link link in links)
            text = text.Replace(link.VisibleText, " ").Replace(link.VisibleText.Replace("http://", ""), " ");

        string message = TextHeuristicsAnalyzer.Normalize(text).Replace('ی', 'ي').Replace('ى', 'ي').Replace('ک', 'ك').Replace('ة', 'ه');
        message = HiddenZero.Replace(message, "$1o$2");

        if (HasPhoneTrouble.Match(message) is { Success: true } trouble
            && (HasRelative.IsMatch(message) || BrokenThenNew.IsMatch(message)))
        {
            yield return new Signal("SMS_FAKE_RELATIVE", $"un « proche » écrit d'un autre numéro ({Quote(trouble)})");

            if (HasSendMoney.Match(message) is { Success: true } money)
                yield return new Signal("SMS_MONEY_REQUEST", $"argent demandé par message ({Quote(money)})");
        }

        if (!NeverShare.IsMatch(message) && HasAskCode.Match(message) is { Success: true } code)
            yield return new Signal("SMS_DATA_REQUEST", $"code demandé par message ({Quote(code)})");

        if (links.Count == 0 && !HasContact.IsMatch(message) && !HasNumber.IsMatch(message))
            yield break;

        if (links.Count == 0 && KnownContact.IsMatch(message) && !HasNumber.IsMatch(message))
            yield break;

        foreach (var (rule, meaning, pattern) in Lures)
        {
            if (pattern.Match(message) is { Success: true } match)
                yield return new Signal(rule, $"{meaning} ({Quote(match)})");
        }
    }

    private bool IsOfficial(Link link) =>
        Uri.TryCreate(link.Target, UriKind.Absolute, out Uri? uri)
        && (urls.IsOfficial(uri) || GovernmentSites.Any(site => DomainName.IsUnder(uri.IdnHost.ToLowerInvariant().TrimEnd('.'), site)));

    private static string Quote(Match match) =>
        match.Length <= 70 ? $"« {match.Value.Trim()} »" : $"« {match.Value[..70].Trim()}… »";

    // NonBacktracking : un texte piégé ne peut pas bloquer l'analyse.
    private static Regex Build(string expression) => new($@"\b({expression})\b", RegexOptions.NonBacktracking);

    private static Regex Near(string first, string second) =>
        Build($@"({first})\b.{{0,60}}\b({second})|({second})\b.{{0,60}}\b({first})");
}
