# Mesures de fiabilité

Mesures du 28 décembre 2026, hors ligne : l'âge des domaines n'est pas compté.

## Données

| Source | Contenu |
|---|---|
| [phishing_pot](https://github.com/rf-peixoto/phishing_pot) | Vrais e-mails reçus par des adresses pièges |
| Boîte Gmail personnelle, catégories « Mises à jour » et « Promotions » | 1 692 messages légitimes récents |
| [SpamAssassin](https://github.com/stdlib-js/datasets-spam-assassin), groupes « ham » | Messages légitimes, début des années 2000 |

Ces messages ne sont pas dans le projet : ils contiennent des liens malveillants ou des données personnelles. Les doublons exacts des corpus publics ont été retirés. L'adresse masquée `phishing@pot` a été remplacée par `phishing@pot.example`, pour ne pas la compter comme une adresse invalide.

## Méthode

Les règles ont été choisies avec le lot de **réglage**. Le lot de **contrôle** a servi à mesurer chaque version terminée. Aucune règle n'a été modifiée après la dernière mesure.

| Lot | Phishings | Légitimes récents | Légitimes anciens |
|---|---|---|---|
| Réglage | 6 330 (jusqu'à 2025) | 846 | 2 597 |
| Contrôle | 7 483 (2026) | 846 | 1 515 |

## Résultats sur le contrôle

| Mesure | Objectif | Version 1 | Version 2 | **Version 3** |
|---|---|---|---|---|
| Phishings au moins « Suspects » | ≥ 80 % | 0,3 % | 42,1 % | **71,2 %** |
| Phishings en « Risque élevé » | — | 0 % | 6,3 % | **12,9 %** |
| Légitimes récents au moins « Suspects » | — | — | — | **0,7 %** |
| Légitimes récents en « Risque élevé » | ≤ 2 % | — | — | **0 %** |
| Légitimes anciens au moins « Suspects » | — | 0 % | 0 % | **0 %** |

Sur le réglage, la version 3 repère 74,2 % des phishings et signale 1,1 % des messages légitimes récents. Avant de séparer les messages récents en deux lots, la version 2 avait été mesurée sur l'ensemble : 0,5 % signalés (9 sur 1 692).

**L'objectif de 80 % n'est pas atteint.** Augmenter le poids de « DMARC absent » permettrait de s'en approcher, mais signalerait davantage de petites structures honnêtes.

## À lire avant de citer ces chiffres

- **Une seule boîte aux lettres.** Les messages légitimes récents viennent d'une personne, sans ses e-mails personnels ni professionnels. Une autre boîte donnerait un autre résultat.
- **Une boîte supposée propre.** Ces messages n'ont pas été relus un par un : un vrai phishing peut s'y trouver.
- **Le lot de contrôle a servi trois fois**, une par version. Il n'a pas servi à choisir les règles, mais une prochaine version devra être mesurée sur de nouveaux messages.
- **Tout n'est pas du phishing.** Le corpus contient beaucoup de spam ordinaire (rencontres, régimes, casinos).
- **Les phishings ont été reçus par quelques adresses**, surtout sur Outlook. Les langues sont variées, avec peu de français.

## Ce que les mesures ont appris

- Version 1 : les e-mails fictifs donnaient une fausse impression de réussite.
- Version 2 : la règle `Return-Path` se déclenchait sur 62 % des messages légitimes du réglage. Elle a été retirée. Les fraudeurs mettent surtout la marque dans le **nom affiché**.
- Version 3 : l'authentification est l'indice le plus net. Aucune méthode ne réussit pour 44 % des phishings du réglage, contre 0,1 % des messages légitimes récents.

## Liens seuls (version 4)

Jusqu'à la version 3, la détection des liens soumis seuls n'avait jamais été mesurée. Un test manuel a révélé un lien de phishing noté 0.

| Source | Contenu |
|---|---|
| [Phishing.Database](https://github.com/Phishing-Database/Phishing.Database) (licence MIT) | Liens de phishing, un seul par site |
| [OpenPhish](https://github.com/openphish/public_feed), flux gratuit du 28 décembre 2026 | 180 sites récents, un lien par site |
| Listes « awesome », free-programming-books et public-apis sur GitHub | Liens honnêtes, un seul par site |

Les sites ont été répartis au hasard entre réglage (19 738 phishings, 4 081 honnêtes) et contrôle. Les règles ont été figées avant la mesure de contrôle, faite une seule fois.

| Mesure sur le contrôle | Version 3 | **Version 4** |
|---|---|---|
| Liens de phishing au moins « Suspects » (19 556) | 13,6 % | **58,4 %** |
| Liens de phishing en « Risque élevé » | — | **10,6 %** |
| Liens OpenPhish au moins « Suspects » (180) | 17,2 % | **48,9 %** |
| Liens honnêtes au moins « Suspects » (4 026) | 0,3 % | **0,6 %** |
| Liens honnêtes en « Risque élevé » | 0 % | **0,02 %** (1) |

À savoir :

- **Le chiffre OpenPhish est le plus réaliste.** Le fichier de Phishing.Database est classé par ordre alphabétique et contient beaucoup de noms commençant par des chiffres, plus faciles à repérer. Une trentaine de liens OpenPhish avaient été affichés avant la fin du réglage.
- **Les liens honnêtes viennent de listes techniques.** Ils contiennent peu de pages de connexion et de liens de suivi. Les fausses alertes sont donc probablement sous-estimées.
- **Une liste noire seule n'aurait pas suffi.** Phishing.Database ne connaissait que 9 des 180 sites récents d'OpenPhish, et pas le lien du test manuel.
- **E-mails.** Les nouvelles règles les touchent peu : 72,9 % des phishings repérés au lieu de 71,2 %, et toujours aucune fausse alerte sur les messages anciens. Ce lot avait déjà servi trois fois, et la boîte Gmail n'a pas été remesurée : la version 3 reste la référence publiée pour les e-mails.

## SMS (version 5)

Jusqu'à la version 4, la détection des SMS n'avait jamais été mesurée. Mesurée sur de vrais SMS piégés, elle était presque nulle : 0 % en français, 0,1 % en anglais.

| Source | Contenu |
|---|---|
| [Smishing Dataset IMC 2025](https://github.com/reportsmishing/Smishing-Dataset-IMC25) (CC BY 4.0, Agarwal et al.) | SMS piégés signalés par le public, dans de nombreuses langues |
| [SMS camerounais](https://github.com/loicyoumbi9/Detection-of-SMS-SPAM-IN-CAMEROONIAN-CONTEXT) (sans licence déclarée) | SMS et messages honnêtes, surtout en français |
| SMS Spam Collection (UCI) | SMS honnêtes en anglais |
| [Arabic SMS Spam Data](https://github.com/KhalidAlsantali/Arabic-SMS-Spam-Data) (GPL-3.0) | SMS honnêtes en arabe |

Un seul message par modèle a été gardé, puis réparti au hasard entre réglage et contrôle. Les règles ont été figées avant la mesure de contrôle. Celle-ci a été refaite une fois, après la correction d'un défaut trouvé par un test (les mots de l'adresse étaient comptés deux fois) : l'anglais est passé de 43,1 à 43,3 %, le français n'a pas bougé. Ces messages ne sont pas copiés dans le projet.

| Mesure sur le contrôle | Français | Anglais | Arabe |
|---|---|---|---|
| SMS piégés au moins « Suspects » | **55,4 %** (sur 343) | **43,3 %** (sur 5 133) | 28,6 % (sur 28) |
| Même mesure, message complet (avec un lien ou un numéro) | **67,7 %** (sur 248) | **55,4 %** (sur 2 911) | — |
| SMS piégés en « Risque élevé » | 18,1 % | 16,2 % | 10,7 % |
| SMS honnêtes au moins « Suspects » | **0,3 %** (sur 9 017) | **0,1 %** (sur 2 204) | 0 % (sur 125) |
| SMS honnêtes en « Risque élevé » | 0 % | 0 % | 0 % |

Le scénario du faux proche est repéré dans 14 cas sur 20 du contrôle. En espagnol, 32,9 % des SMS piégés sont repérés (sur 1 039).

À savoir :

- **Les auteurs du jeu ont masqué les liens, les noms et les numéros.** Un faux lien neutre les remplace. Les règles sur les liens ne jouent donc presque aucun rôle ici, alors qu'elles comptent sur un vrai SMS.
- **Une partie des messages signalés n'est pas piégée** : tickets de bus, vrais codes, publicités. Le maximum possible n'est donc pas 100 %.
- **Les SMS honnêtes sont surtout des conversations.** Les vrais messages de banques et de livreurs y sont rares : les fausses alertes sont probablement sous-estimées.
- **Darija : aucune mesure.** Aucun jeu public de vrais SMS piégés en darija n'a été trouvé. Les règles n'ont été vérifiées que sur des exemples écrits pour le projet. L'arabe ne compte que 28 messages, ce qui est trop peu pour conclure.

## Version 6 : liens et SMS

Mesures du 29 décembre 2026.

### Liens

Les pièges viennent de l'historique daté d'[OpenPhish](https://github.com/openphish/public_feed), un lien par site. Ce flux est réservé à un usage non commercial : il a servi à mesurer, et ses liens ne sont pas dans le projet. Les règles ont été choisies avec les liens de septembre et octobre 2026, puis figées. Novembre et décembre n'ont servi qu'à mesurer.

| Mesure | Version 5 | **Version 6** | **Avec la liste des sites signalés** |
|---|---|---|---|
| Pièges de décembre au moins « Suspects » (10 039) | 50,9 % | **80,5 %** | **83,4 %** |
| Pièges de décembre en « Risque élevé » | 2,8 % | 33,8 % | **40,7 %** |
| Pièges de novembre au moins « Suspects » (11 932) | 57,6 % | **78,3 %** | **80,5 %** |
| Sites populaires au moins « Suspects » (6 000) | 0,4 % | 0,5 % | 0,5 % |
| Liens honnêtes de listes techniques (4 026) | 0,6 % | **1,7 %** | 1,7 % |

- **Le gain a un coût.** Les petits projets honnêtes hébergés sur `vercel.app` ou `pages.dev` deviennent « Suspects », jamais « Risque élevé » pour cette seule raison.
- **La liste a pu apprendre certains liens après leur apparition.** Son apport réel, le jour où un piège arrive, est donc sans doute plus faible.
- **Listes écartées.** Phishing.Database ne connaît que 0,2 % des pièges de décembre. HaGeZi TIF en connaît 12 %, mais accuse de vrais services comme file.io.

### SMS

Un nouveau lot de 130 messages d'entreprises honnêtes (banque, livraison, santé, transport) a été **écrit pour le projet**, car aucun jeu public n'en contient. Il est séparé en réglage (70) et contrôle (60).

Le lot de contrôle français contenait beaucoup de messages qui ne sont pas des pièges : rendez-vous, publicités, vaccination, politique. Ils ont été retirés à la main, sans voir les scores : 45 messages honnêtes ou publicitaires et 8 illisibles sur 343.

| Mesure sur le contrôle | Version 5 | **Version 6** |
|---|---|---|
| Vrais pièges en français au moins « Suspects » (290) | 64,1 % | **67,6 %** |
| Les mêmes, avec un lien ou un numéro (218) | — | **78,0 %** |
| Lot français complet, sans tri (343) | 55,4 % | 58,3 % |
| SMS piégés en anglais, sans tri (5 133) | 43,3 % | 44,0 % |
| Conversations honnêtes en français (9 017) | 0,3 % | 0,3 % |
| Messages d'entreprises honnêtes (60) | 3,3 % | **1,7 %** (1) |

- **Le tri a été fait par une seule personne**, l'auteur des règles. Le lot français a maintenant servi plusieurs fois : la prochaine version devra être mesurée sur de nouveaux messages.
- **Un modèle appris a été essayé, puis abandonné.** Il repérait 93 % des SMS piégés du contrôle, mais accusait 44 % des vrais messages d'entreprises. Il avait appris « message bien écrit = piège ».

### E-mails

Sur le lot de contrôle : 73,8 % des pièges repérés (7 483) et aucune fausse alerte sur 1 515 messages anciens. La boîte Gmail récente n'a pas été remesurée.
