# LOT-1U v1.1 — Relecture indépendante de l'inscription de `MEC-0009`

**Date :** 13 décembre 2026. **Objet :** fiche `MEC-0009` et annotations du registre `docs/gameplay/GAMEPLAY-DECISIONS.md`, transcription et index du mandat. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1U-v1.1-transcription.md`, §7.

## Méthode

- Deux agents distincts du rédacteur, en lecture seule, sur le diff indexé : une vérification de cohérence fonctionnelle, puis une relecture indépendante sur les six points du §7 du mandat (conformité à L1–L4, cohérence avec `MEC-0003`, `MEC-0006` et `MEC-0007`, règles de perception, périmètre des tranches, absence d'autorisation implicite, traçabilité).
- Le relecteur indépendant n'a reçu ni les conclusions du rédacteur ni celles de l'autre agent.
- Contrôles par commandes : diff du registre en mots (`git diff -U0 --word-diff=porcelain`), somme SHA-256 de la transcription, rejeu de la logique de `scripts/harness/check-simulation-trace.sh`, recherche de l'identifiant `MEC-0009`.

## Verdicts

| Relecture | Verdict | Constats |
|---|---|---|
| Cohérence fonctionnelle | conforme avec réserves | 0 bloquant, 1 majeur, 9 mineurs |
| Relecture indépendante | conforme avec réserves | 0 bloquant, 1 majeur, 8 mineurs, 4 suggestions |

Aucun constat sur l'arithmétique des coûts (diagonales 6/3, 9/5, 12/6, 15/8 correctes), la définition de la classe de direction relative, l'exactitude des citations du mandat, ni sur la conservation des règles de perception. Aucune altération du texte historique : le diff du registre ne fait qu'ajouter des annotations.

## Constats et suites

| Constat | Gravité | Suite |
|---|---|---|
| Condition « profil sans barème → refus » présentée en §6 et en critère comme règle acceptée, alors que c'est un choix technique de l'étude | majeur | corrigé : reclassée « choix technique, à confirmer par le mandat de U1 » (§5, §6, §9) |
| Exclusion de la « marche non debout » de `MEC-0006` section 9 (et mention de `MEC-0005`) ni levée ni annotée | majeur | corrigé : annotation de la section 9, ligne du §6 ; `MEC-0005`, non acceptée, déclarée inchangée |
| Énoncés issus de l'étude seule (aucune touche nouvelle, ressources restantes dans l'aperçu, identité aperçu/exécution, destination, passage de A3) classés en règles acceptées sans le dire | mineur | corrigé : marqués « (déduit) » avec leur source ; provenance reformulée |
| « ni exclusivement ni autrement » plus fort que le mandat ; « notamment » supprimé ; « avant T1 ou avec lui » au lieu de « avant T1 » | mineur | corrigé : formules du mandat reprises |
| M7-C09 cité à tort parmi les mentions d'unités non debout ; A-6 attribué à `MEC-0003` ; A9 mal invoqué pour l'ordre des coûts ; « oblique » ambigu ; « rotation préparatoire » mal localisée ; § de l'étude ; touche 0 omise ; « recalcul après chaque pas accepté » | mineur | corrigés |
| Annotations sans réserve de calendrier ; annotation de Q4.18 non bornée au périmètre de `MEC-0009` | mineur | corrigées : « effet à l'implémentation de la tranche concernée » ; périmètre U1 et U2 précisé |
| « Écartés par l'option A » (rotation simultanée, quatrième posture… sont des lignes de l'étude) ; amendements D17/D19 | mineur, suggestion | corrigé : « écartés par l'étude et non retenus par L1 » ; amendements « non repris ni décidés » |
| Limites non consignées : identité de zone de la marche basse, ligne droite plus permissive entre unités, question de l'obstruction M7-C08, limite du contrôle CI | suggestions | consignées aux §5, §8 et §10 de la fiche |
| Références à des rapports non encore présents ; horodatage « 15:04:01 UTC » invérifiable dans le dépôt | mineur | rapports ajoutés au même commit ; horodatage qualifié « horodatage de la conversation » dans l'index et non vérifiable depuis le dépôt |

## Vérification après correction

Contrôle ciblé par le coordinateur, sans nouvel agent (corrections purement documentaires) : le diff du registre par rapport à `main` ne contient aucune suppression de mots ; `git diff --cached --check` réussit ; la logique de traçabilité reconnaît `MEC-0009` (fiche présente, décision « acceptée »). Les résultats complets figurent dans le rapport `docs/reviews/LOT-1U-INSCRIPTION-MEC-0009.md`.

## Verdict final

Conforme avec réserves au moment de la relecture ; les deux constats majeurs et les mineurs documentaires sont intégrés. Aucun écart avec L1 à L4 ni avec les règles de vision. La validation finale revient au propriétaire.
