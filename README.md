# Sannara

[![Sécurité et tests](https://github.com/abdellah-elyazghi/sannara/actions/workflows/securite.yml/badge.svg)](https://github.com/abdellah-elyazghi/sannara/actions/workflows/securite.yml)

**Le piège, preuve par preuve.** Sannara vérifie un lien, un SMS, un PDF, un QR code ou un e-mail suspect. Il donne un score sur 100 et montre chaque preuve, au lieu d'un simple verdict.

*Sannara* veut dire « hameçon » en arabe.

![Résultat d'une fausse alerte de banque : score 100, avec les points de chaque preuve](docs/captures/resultat.png)

> **In English:** Sannara is an explainable phishing checker for links, text messages, PDFs, QR codes, documents and emails. It never opens a link. It is an ASP.NET Core website with accounts, monthly quotas and two-factor authentication.

## Lancer le site

Il faut le [SDK .NET 10](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/Sannara.Web
```

Ouvrez ensuite <http://localhost:5080> et créez un compte. En local, aucun e-mail n'est envoyé : la page donne le lien de confirmation.

- **Accueil, guide, quiz et arnaques récentes** sont ouverts à tous.
- **Analyser demande un compte.** Chacun a 10 analyses gratuites par mois, puis le choix entre deux formules, Plus et Pro.
- **Chaque preuve est expliquée** avec des mots simples. Le mode Expert affiche les détails techniques.
- **« Qui a vraiment envoyé ce message ? »** Les vérifications SPF, DKIM et DMARC sont posées comme trois questions.
- **Le résultat se partage** en PDF, en image ou par WhatsApp. Les adresses y sont désamorcées (`hxxps://`, `[.]`).

**Aucun paiement n'existe pour l'instant.** En local, une formule s'active 30 jours sans rien payer. En ligne, elle affiche « Bientôt disponible ». Les prix et les limites sont dans `src/Sannara.Web/Accounts/Plans.cs`.

## Fiabilité mesurée

Ces mesures portent sur des messages **jamais utilisés pour choisir les règles**.

| Type | Pièges repérés | Messages honnêtes signalés à tort |
|---|---|---|
| Liens de décembre 2026 | **83,4 %** sur 10 039 | 0,5 % sur 6 000 sites populaires |
| E-mails | **73,8 %** sur 7 483 | 0,7 % sur 846 (version 3) |
| SMS en français | **67,6 %** sur 290 | 0,3 % sur 9 017 |
| SMS en anglais | **44,0 %** sur 5 133 | 0,1 % sur 2 204 |

« Repéré » veut dire un score d'au moins 30. Les SMS anglais n'ont pas été triés : le lot contient aussi des messages qui ne sont pas des pièges.

**Un score bas ne veut donc jamais dire « sans danger ».** Sources, méthode et limites : [eval/mesures.md](eval/mesures.md).

## Comment le score est calculé

Chaque règle a un nombre de points, selon le type de message. Quelques exemples pour un SMS :

| Preuve | Points |
|---|---|
| Faux proche qui écrit d'un nouveau numéro | 55 |
| Fausse amende | 55 |
| Fausse alerte de compte | 40 |
| Adresse qui imite une marque | 35 |
| Pression (« sous 24 h », « compte suspendu ») | 25 |

- **0 à 29 : aucun signe fort**
- **30 à 69 : suspect**
- **70 à 100 : risque élevé**

Liste complète : [eval/regles.md](eval/regles.md).

## Sécurité et vie privée

**Comptes** (ASP.NET Core Identity)
- Mots de passe hachés (PBKDF2-SHA512, 210 000 tours), jamais stockés en clair. Les plus courants sont refusés.
- Adresse e-mail confirmée, blocage 15 minutes après cinq essais, double vérification avec codes de secours.
- Les réponses ne disent pas si une adresse est inscrite.
- Cookie illisible par le JavaScript et jamais envoyé depuis un autre site. Nombre de demandes limité par minute.
- Suppression du compte immédiate, avec ses rapports et son compteur.

**Messages**
- Le message analysé n'est jamais enregistré. Le rapport l'est, chiffré, pendant 30 jours : il contient l'expéditeur, l'objet, les liens et de courts extraits.
- Chaque fichier est lu dans un processus jetable, limité à 15 secondes et 384 Mo. Sous Windows, il est enfermé dans un AppContainer : ni fichiers personnels, ni réseau.
- Le nom des sites cités est envoyé à rdap.org ou au registre marocain pour connaître leur âge. La liste des sites déjà signalés est téléchargée chaque jour et lue sur place.
- Une politique de sécurité (CSP) interdit à la page de contacter un autre serveur.

**Contrôles automatiques**

`securite.cmd` lance trois vérifications et s'arrête à la première erreur :
1. failles connues dans les composants, même installés indirectement ;
2. analyse de sécurité du code, avec toutes les règles de .NET ;
3. tests : clés et mots de passe oubliés dans les fichiers, attaques sur les comptes, règles de détection.

GitHub lance la même commande à chaque envoi de code, et une fois par semaine pour repérer les failles découvertes entre-temps.

**Avant une mise en ligne**
- Réglez `Sannara:Mail` et `Sannara:PublicUrl`, ainsi qu'`AllowedHosts`. Le mot de passe d'envoi se donne par la variable `Sannara__Mail__Password`. Sans e-mail, le site refuse de démarrer.
- Placez le site derrière HTTPS et sauvegardez la base `sannara.db` avec les clés de chiffrement d'ASP.NET Core.
- Sur un serveur Linux, l'enfermement complet des analyses n'existe pas encore.

## Organisation du code

| Dossier | Rôle |
|---|---|
| `src/Sannara.Web` | Site : pages, API et base de données SQLite |
| `src/Sannara.Web/Accounts` | Comptes, formules et compteur d'analyses |
| `src/Sannara.Analyzers` | Lecture des messages et des fichiers, et toutes les règles |
| `src/Sannara.Scoring` | Points de chaque règle (`weights.json`) |
| `src/Sannara.Worker` | Processus isolé qui fait une analyse, puis s'arrête |
| `src/Sannara.Enrichment` | Âge des domaines et liste des sites déjà signalés |
| `src/Sannara.Eval` | Mesure de la qualité et export des règles |
| `docs` | Première version, sans compte, qui analyse les liens et les SMS dans le navigateur |
| `tests` | Tests automatiques |

**Les règles sont écrites une seule fois, en C#.** La version sans compte utilise `docs/regles.js`, exporté depuis ce code. Sur 83 115 liens et SMS comparés, les deux moteurs ont donné le même résultat sauf pour un, dont l'adresse est mal écrite.

## Développer

```bash
dotnet test                                                       # tests automatiques
dotnet run --project src/Sannara.Eval -- --site docs/regles.js  # à relancer après un changement de règle
```

Un test échoue si `docs/regles.js` n'est plus à jour.

Pour mesurer la qualité sur vos propres messages, rangez-les **hors du projet**, dans deux sous-dossiers nommés `phishing` et `legitime` :

```bash
dotnet run -c Release --project src/Sannara.Eval -- "chemin/du/dossier" rapport.md detail.csv
```

Formats acceptés : `.eml`, `.msg`, `.mbox`, et des listes `.txt` avec un lien par ligne (ou un SMS par ligne si le nom du fichier contient « sms »). Le rapport est anonyme. Le détail contient les noms de vos fichiers : ne le publiez pas.

Les réglages de l'application sont dans `src/Sannara.Web/appsettings.json` :

- `WatchedDomains` : sites officiels dont on cherche les imitations. Ajoutez votre banque.
- `TrustedAuthServers` : votre serveur de messagerie, par exemple `mx.google.com` pour Gmail.
- `TrustedSenders` : expéditeurs habituels.
- `CheckDomainAge` : demande ou non l'âge des sites cités.
- `CheckReportedSites` : télécharge ou non la liste des sites déjà signalés.

L'application et le site partagent leur style, leurs textes et leurs exports. Après un changement dans `docs/style.css`, `textes.js`, `pages.js`, `partage.js` ou `rapport.js`, copiez le fichier dans `src/Sannara.Web/wwwroot/commun`. Un test vérifie que les copies sont identiques.

## Limites connues

- Un site honnête piraté ou un nom de domaine banal ne laissent souvent aucune trace dans l'adresse. La liste des sites signalés ne connaît que 9 % des pièges récents.
- Une fraude sans lien, envoyée depuis un compte légitime, passe inaperçue.
- Seules les imitations des marques surveillées sont repérées.
- La lecture des scans demande [Visual C++ 2019 x64](https://aka.ms/vs/17/release/vc_redist.x64.exe) et se limite aux trois premières images.
- Sannara aide à décider. Il ne remplace ni un spécialiste ni une protection de messagerie.

## Dossier de projet

L'idée, l'architecture, les mesures et les limites sont résumées dans [ce PDF](docs/Sannara%20-%20Dossier%20de%20projet.pdf).

## Licence

Le code est sous [licence MIT](LICENSE) : vous pouvez le réutiliser en gardant le nom de l'auteur.

Les bibliothèques gardent leur propre licence :
- **Version sans compte :** [PDF.js](https://github.com/mozilla/pdf.js) et [jsQR](https://github.com/cozmo/jsQR) (Apache 2.0), police [Manrope](https://github.com/sharanda/manrope) (OFL).
- **Site :** [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite/), [MimeKit](https://github.com/jstedfast/MimeKit), [OpenMcdf](https://github.com/ironfede/openmcdf), [PdfPig](https://github.com/UglyToad/PdfPig), [StbImageSharp](https://github.com/StbSharp/StbImageSharp), [Tesseract](https://github.com/charlesw/tesseract) avec [tessdata_fast](https://github.com/tesseract-ocr/tessdata_fast), et [ZXing.Net](https://github.com/micjahn/ZXing.Net).

La liste des sites déjà signalés vient de [destroylist](https://github.com/phishdestroy/destroylist) (MIT).

Projet étudiant d'[Abdellah El Yazghi](https://github.com/abdellah-elyazghi).
