# Règles et points

Chaque preuve trouvée ajoute des points, une seule fois par règle. Le score est limité à 100.

| Règle | E-mail | SMS | Lien | Document |
|---|---|---|---|---|
| Authentification en échec (SPF, DKIM, DMARC) | 30 | | | |
| Aucune authentification | 30 | | | |
| Domaine sans protection DMARC | 20 | | | |
| Adresse d'expéditeur absente ou invalide | 30 | | | |
| Nom affiché d'une marque surveillée, adresse d'un autre domaine | 35 | | | |
| Symbole ou emoji dans le nom d'expéditeur | 10 | | | |
| Destinataires masqués | 15 | | | |
| `Reply-To` d'un autre domaine (hors listes de diffusion) | 10 | | | |
| Texte déguisé : lettres décoratives, caractères invisibles | 20 | | | |
| Pression dans l'objet | 10 | | | |
| Somme d'argent dans l'objet | 10 | | | |
| Message presque sans texte : une image avec un lien | 15 | | | |
| Pression dans le texte (deux familles : urgence, menace, demande, gain) | 15 | 25 | | 15 |
| Faux proche qui écrit d'un nouveau numéro | | 55 | | |
| Fausse amende ou faux péage | | 55 | | |
| Faux cadeau | | 45 | | |
| Compte présenté comme bloqué, activité inconnue | | 40 | | |
| Faux colis ; fausse facture ; argent facile ; demande d'informations ou de code | | 35 chacun | | |
| Demande d'argent par un faux proche | | 20 | | |
| Site déjà signalé dans une liste publique (en ligne) | 40 | 60 | 70 | 45 |
| Domaine enregistré depuis moins de 7 jours (en ligne) | 25 | 30 | 35 | 25 |
| Adresse jetable : tunnel anonyme, nom dynamique | 30 | 45 | 45 | 30 |
| Domaine qui imite une marque surveillée | 20 | 35 | 40 | 25 |
| Imitation avec des lettres d'un autre alphabet | 35 | 45 | 60 | 40 |
| Lien de forme suspecte (IP, `@`, raccourcisseur) | 10 | 20 | 30 | 15 |
| Page chez un hébergeur gratuit | 15 | 20 | 20 | 15 |
| Hébergeur ou extension où les pièges dépassent largement les vrais sites | | 10 | 10 | |
| Extension de domaine très utilisée par les fraudeurs | 10 | 20 | 20 | 10 |
| Fausse fin de domaine (`colis.com-suivi.top`) | | 40 | 40 | |
| Nom fabriqué par une machine | | 30 | 30 | |
| Page dans les dossiers internes d'un site WordPress | | 30 | 30 | |
| Code encodé ou adresse e-mail dans le lien | | 20 | 20 | |
| Mot appât (`login`, `verify`, `colis`…) | | 15 | 15 | |
| Marque surveillée dans l'adresse d'un autre site | | 15 | 15 | |
| Chemin réduit à un pays (`/fr`), nom très découpé | | 10 chacun | 10 chacun | |
| Texte du lien différent de sa cible | 15 | | | 20 |
| Lien caché dans un QR code | 20 | | | 15 |
| Macro, JavaScript, fichier exécutable | 15 | | | 35 |
| Archive protégée par mot de passe | 15 | | | 15 |
| Expéditeur de confiance, avec DMARC réussi | −15 | | | |

- **0 à 29 : aucun signal fort.** Cela ne veut pas dire que le message est sûr.
- **30 à 69 : suspect.**
- **70 à 100 : risque élevé.**

Les poids sont dans `src/Sannara.Scoring/weights.json`. Une règle qui n'a pas pu être vérifiée est affichée comme « non évaluée ».
