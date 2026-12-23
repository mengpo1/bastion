# LOT-1W-T1b — Relecture indépendante

**Date :** 23 décembre 2026. **Objet :** différentiel `43f1a4b...41d1bcb`. **Relecteur :** agent distinct du développeur et de l'auteur des tests d'acceptation, en lecture seule. Constats rapportés par le développeur d'après son compte rendu.

## Verdict

**Conforme avec réserves.** Aucun défaut trouvé dans les règles de simulation, l'arithmétique ou la non-fuite, dans les états que les règles permettent d'atteindre. La validation finale revient au propriétaire.

## Constats et suites

| Nº | Gravité | Constat | Suite (commit `6ca25c9`) |
|---|---|---|---|
| 1 | Majeur | rapport du lot sans preuves de vérification | complété |
| 2 | Mineur | documentation du client contraire à M8-C23 (lignes 263 et 300) | corrigée |
| 3 | Mineur | invite « Clic ou touche : fin de la relecture. » devenue trompeuse | remplacée, puis précisée par R1 pour Échap |
| 4 | Mineur | message de non-exécution hors de vue si le bandeau avait défilé | bandeau ramené à sa première ligne |
| 5 | Mineur | guide de réception : deux écarts avec le guide de T1 omis | ajoutés |

**Observations, sans correction exigée :**
- Une unité mémorisée qui se trouverait réellement ailleurs ne serait pas révélée en bloquant un pas ou une rotation. Cas inatteignable en T1b ; inscrit aux limites du rapport.
- La source « mémoire » n'est citée que quand l'unité n'est pas vue. Documenté.
- Texte de la v1.0 absent au moment de la relecture : conformité jugée sur la fiche. Il a été reçu et comparé depuis (`LOT-1W-T1B-EXECUTION.md`).

## Vérifié sans rien trouver

- **M8-C15** : formule, borne, arrondi unique, racines, débordements ; 3 millions de cas aléatoires comparés à un calcul flottant, hors voisinage immédiat des seuils d'arrondi, sans écart.
- **M8-C16** : acquisition, expiration à la seule clôture de la phase du détenteur, mort, corps et Neutres exclus, symétrie, marche non interrompue.
- **Non-fuite** : vue, zone, chemin, aperçu, refus, sens de rotation et décisions des Hostiles.
- **M8-C23**, par lecture : pas de double exécution, répétition, Alt, relâchement, boutons désactivés ou masqués, mise à l'échelle.
- **Guide** : situations S3 à S6, N2 et N3 rejouées dans le moteur.
- **Tests adaptés** : aucun affaiblissement. **Périmètre** : harnais, CI, registre et `CLAUDE.md` inchangés.

## Non vérifié par le relecteur

Suite complète, contrôle fumée, formats, harnais et CI (exécutés par ailleurs) ; client en fonctionnement, sous Linux comme sous macOS.

La contre-relecture du correctif R1, faite sur le SHA final, est publiée dans la PR nº 53.
