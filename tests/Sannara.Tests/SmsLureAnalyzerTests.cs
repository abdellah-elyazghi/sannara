using System.Text;
using Sannara.Analyzers;
using Sannara.Domain;

namespace Sannara.Tests;

/// <summary>Scénarios d'arnaque par SMS : ce qui doit alerter, et surtout ce qui ne doit pas.</summary>
public class SmsLureAnalyzerTests
{
    private readonly ArtifactAnalyzer _analyzer = new(new(["acme-bank.example"], [], []));

    [Theory]
    [InlineData("SMS_FAKE_FINE", "Vous avez une amende de 300 DH non payée. Réglez avant 48h : https://amende-maroc.example/pay")]
    [InlineData("SMS_FAKE_FINE", "You have an unpaid parking fine. Pay now: https://fine.example/a")]
    [InlineData("SMS_FAKE_FINE", "عندك مخالفة ديال السير خاصك تخلص دابا قبل المتابعة https://a.example/a")]
    [InlineData("SMS_FAKE_FINE", "عندك مخالفة ديال السير خاصك تخلص دابا https://a.example/a")]
    [InlineData("SMS_FAKE_FINE", "3andek mokhalafa dyal radar, khelles daba: https://radar.example/a")]
    [InlineData("SMS_FAKE_PARCEL", "Votre colis est en attente, payez 14,90 DH de douane: https://colis.example/a")]
    [InlineData("SMS_FAKE_PARCEL", "طردك محجوز، المرجو دفع رسوم الجمارك https://colis.example/a")]
    [InlineData("SMS_FAKE_PRIZE", "Félicitations, vous avez gagné un numéro 0661 gratuit : https://numero.example/a")]
    [InlineData("SMS_FAKE_PRIZE", "مبروك ربحتي هدية، اضغط هنا https://hdiya.example/a")]
    [InlineData("SMS_FAKE_PRIZE", "Mabrouk rbe7ti 5000 dh, dkhol l had lien https://rbe7.example/a")]
    [InlineData("SMS_FAKE_RELATIVE", "Bonjour papa, j'ai cassé mon téléphone. Écris-moi sur ce nouveau numéro")]
    [InlineData("SMS_FAKE_RELATIVE", "Hi mum, I dropped my phone, this is my new number, text me on WhatsApp")]
    [InlineData("SMS_FAKE_RELATIVE", "ماما هذا رقمي الجديد تلفوني تكسر")]
    [InlineData("SMS_FAKE_RELATIVE", "Salam mama hada ra9mi jdid, telephone tkhesser")]
    [InlineData("SMS_MONEY_REQUEST", "Papa, j'ai changé de numéro, envoie 2000 dh vite")]
    [InlineData("SMS_ACCOUNT_THREAT", "Votre compte est suspendu. Appelez le 0612345678 pour le débloquer")]
    [InlineData("SMS_ACCOUNT_THREAT", "lcompte dyalek tbloka, dkhol hna https://b.example/a")]
    [InlineData("SMS_DATA_REQUEST", "Je suis de la banque, envoyez-moi le code que vous venez de recevoir")]
    [InlineData("SMS_DATA_REQUEST", "عافاك صيفط ليا الكود اللي وصلك")]
    [InlineData("SMS_EASY_MONEY", "Gagnez 500 DH par jour depuis chez vous, WhatsApp 0612345678")]
    [InlineData("SMS_FAKE_PARCEL", "Chronopost : votre colis a rencontré une erreur lors de sa livraison. Suivez : https://colis.example/a")]
    [InlineData("SMS_FAKE_PARCEL", "DPD: we tried to deliver, no one was available. Rearrange here: https://dpd.example/a")]
    [InlineData("SMS_DATA_REQUEST", "Votre nouvelle carte vitale est disponible, commandez-la : https://carte.example/a")]
    [InlineData("SMS_DATA_REQUEST", "Le dossier de votre ligne est incomplet, envoyez une copie de votre CIN : https://ligne.example/a")]
    [InlineData("SMS_ACCOUNT_THREAT", "Your account will be bl0cked, call 0612345678")]
    public void Piege_EstReconnu(string rule, string text)
    {
        Assert.Contains(rule, Rules(text));
    }

    [Theory]
    [InlineData("Votre code de validation est 482913. Ne le communiquez à personne.")]
    [InlineData("Votre banque ne vous demandera jamais d'envoyer votre code par SMS.")]
    [InlineData("Votre facture de mai est disponible, montant 199 DH, à régler avant le 25/05.")]
    [InlineData("Votre colis arrive demain entre 9h et 12h. Aucune action nécessaire.")]
    [InlineData("Votre avis d'infraction peut être payé sur https://amendes.justice.gov.ma")] // site de l'État
    [InlineData("Votre compte est bloqué. Vérifiez vos informations sur https://acme-bank.example")] // site officiel
    [InlineData("Maman tu peux m'envoyer 100 dh stp c'est pour le taxi")]
    [InlineData("Salut, j'ai changé de numéro, c'est Karim")]
    [InlineData("Tu as gagné hier au foot ?")]
    [InlineData("Safi sift liya lcode dyal lwifi")]
    [InlineData("رمز التحقق الخاص بك هو 482913. لا تشاركه مع أي شخص.")]
    [InlineData("طردك جاهز للاستلام من وكالة بريد المغرب")]
    [InlineData("Paiement de 245 DH par carte. Si vous n'êtes pas à l'origine de cette opération, appelez le numéro au dos de votre carte.")]
    [InlineData("Votre mot de passe a été modifié. Si ce n'est pas vous, contactez votre conseiller.")]
    [InlineData("Payment of $24.90 with card ending 4421. If this was not you, call the number on the back of your card.")]
    public void MessageOrdinaire_NeDitRien(string text)
    {
        Assert.DoesNotContain(Rules(text), rule => rule.StartsWith("SMS_"));
    }

    [Fact]
    public void FauxSiteDeLEtat_NeProtegePas()
    {
        Assert.Contains("SMS_FAKE_FINE", Rules("Amende impayée : https://amendes.gov.ma.exemple-paiement.example/a"));
    }

    private IEnumerable<string> Rules(string text) =>
        _analyzer.Analyze(ArtifactType.Sms, Encoding.UTF8.GetBytes(text)).Signals.Select(s => s.Rule);
}
