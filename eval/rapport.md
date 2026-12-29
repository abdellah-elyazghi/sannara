# Évaluation de Sannara

6 phishings et 3 messages légitimes, hors ligne. Fichiers illisibles : 0.

| Mesure | Résultat | Objectif |
|---|---|---|
| Précision : phishings parmi les « Risque élevé » | 100 % (4/4) | ≥ 90 % |
| Rappel : phishings au moins « Suspects » | 83.3 % (5/6) | ≥ 80 % |
| Faux positifs : légitimes en « Risque élevé » | 0 % (0/3) | ≤ 2 % |
| Légitimes au moins « Suspects » | 0 % (0/3) | — |

**Attention : échantillon trop petit pour conclure** (moins de 100 messages dans un groupe).

## Phishings manqués (1)

- message 9 : 0/100 ()

## Messages légitimes signalés (0)

Aucun.

## Règles déclenchées

| Règle | Phishings | Légitimes |
|---|---|---|
| AUTH_DMARC_FAIL | 4 | 0 |
| LINK_TEXT_MISMATCH | 2 | 0 |
| REPLY_PATH_MISMATCH | 1 | 0 |
| SENDER_IMPERSONATION | 3 | 0 |
| SUBJECT_PRESSURE | 4 | 1 |
| TEXT_URGENCY_COERCION | 4 | 1 |
| URL_HOMOGLYPH | 1 | 0 |
| URL_SUSPICIOUS_FORM | 3 | 0 |
| URL_TYPOSQUATTING | 2 | 0 |

Authentification vérifiable : 100 % (6/6) des phishings, 100 % (3/3) des légitimes.
