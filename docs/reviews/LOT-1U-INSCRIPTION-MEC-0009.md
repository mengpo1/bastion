# LOT-1U v1.1 — Inscription de `MEC-0009` (locomotion tactique dans les différentes postures)

**Date :** 13 décembre 2026. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1U-v1.1-transcription.md`. **Branche :** `claude/lot-1u-inscription-mec-0009`. **Base :** `main` = `2cfc403c6aa456ce2d1fc8f4527ce6cee9fbd54c` (vérifié après `git fetch origin main` : identique à la référence du mandat, fusion de la PR nº 43).

## Résumé

La fiche `MEC-0009` est inscrite dans `docs/gameplay/GAMEPLAY-DECISIONS.md` avec la décision du propriétaire « acceptée » du 13 décembre 2026 (L1 à L4, option A), pour les seules tranches U1 (marche basse et aperçu du trajet et du coût) et U2 (reptation). Elle n'autorise aucune implémentation : chaque tranche exige un mandat distinct. Aucun code, test, client, harnais ni `CLAUDE.md` n'est modifié.

La fiche distingue : règles acceptées (§3), paramètres expérimentaux (§4, tableau de coûts de L2 repris intégralement), choix techniques de l'étude (§5), règles existantes remplacées ou précisées (§6), fonctionnalités reportées (§7), limites géométriques consignées sans correction (§8), critères d'acceptation séparés de U1 et de U2 (§9), traçabilité (§10). La perception n'est pas modifiée (M9-C08). `MEC-0008` n'est pas créée ; D1 à D21 restent ouverts.

## Fichiers

- `docs/gameplay/GAMEPLAY-DECISIONS.md` : fiche `MEC-0009` ; annotations datées (texte historique conservé) sur l'en-tête, ARB-B, Q3.7, Q4.17, Q4.18, A2, B-8, M6-C04, M6-C09, section 9 et section 10 de `MEC-0006`, D4, « Maintenus », exclusions et M7-C03 de `MEC-0007`.
- `docs/mandates/BASTION-MANDAT-LOT-1U-v1.1-transcription.md` et ligne d'index dans `docs/mandates/README.md` (SHA-256 `53c3c1e1e2ebe7250818019b1e5f06233cbd43e59898db01cf6172d4d4d9c3fe`).
- `docs/reviews/LOT-1U-INSCRIPTION-MEC-0009.md` (ce rapport) et `docs/reviews/LOT-1U-INSCRIPTION-MEC-0009-RELECTURE.md`.

## Vérifications

| Contrôle | Résultat observé |
|---|---|
| `git fetch origin main` puis `git rev-parse origin/main` | `2cfc403c6aa456ce2d1fc8f4527ce6cee9fbd54c`, conforme au mandat |
| Identifiant `MEC-0009` libre | recherche dans le dépôt : seulement `scripts/harness/test-hooks.sh` (exemple de fiche inexistante, sur un registre d'essai temporaire) et un rapport historique (`LOT-1H-CLOTURE-MEC-0004.md`, C25) |
| Diff du registre par rapport à `main`, en mots | aucune suppression : annotations et fiche ajoutées seulement |
| `git diff --cached --check` | code 0 |
| Logique de `check-simulation-trace.sh` sur le registre modifié (clone jetable, fichier de simulation touché, ligne « Traçabilité simulation : MEC-0009 — essai ») | « Déclaration MEC-0009 reconnue (fiche présente, décision « acceptée ») », code 0 |
| `bash scripts/harness/test-hooks.sh` | « 75 tests, 0 échec(s) », code 0 |
| `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` | **non exécutés localement** : `dotnet` est absent de cet environnement (code 127). Aucun fichier de code n'est modifié ; la CI de la PR les exécute (voir la PR) |
| Relecture indépendante | conforme avec réserves, constats intégrés : voir `LOT-1U-INSCRIPTION-MEC-0009-RELECTURE.md` |

## Limites

- Les visibilités du scénario de l'étude restent non vérifiées ; la fiche ne les présente pas comme des résultats.
- La condition « profil sans barème : refus conservé » est un choix technique de l'étude, à confirmer par le mandat de U1 ; ce n'est pas une règle acceptée.
- Après correction des constats de relecture, aucune nouvelle relecture par agent n'a été faite (corrections documentaires) ; le contrôle ciblé est décrit dans le rapport de relecture.
- L'horodatage « 15:04:01 UTC » du mandat vient de la conversation et n'est pas vérifiable depuis le dépôt.

## Points à décider par le propriétaire

1. Valider et fusionner cette PR (aucune fusion n'est faite ici).
2. Délivrer le mandat d'implémentation de U1 (distinct) et, à ce moment, confirmer le choix technique du refus sans barème et la question ouverte de la levée d'obstruction par un pas de marche basse ou de reptation (étude §11).
3. U3 (pas à cap fixe debout et à genou) et la préparation de T2 restent reportés ; les arbitrages de `MEC-0008` restent ouverts.

## Modèles et efforts (bilan de session, hors livrables)

Coordination et inscription : Sonnet, effort medium demandé pour le fil, non observable de l'intérieur. Vérification de cohérence et relecture indépendante : deux agents Sonnet lancés avec les paramètres natifs `model` et `effort` (high) ; l'effort effectif n'est pas observable. Opérations Git : par le coordinateur, sans agent distinct (substitution).
