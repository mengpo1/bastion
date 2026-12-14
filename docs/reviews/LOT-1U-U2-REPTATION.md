# LOT-1U v1.4 et v1.5 — U2 : reptation tactique

**Date :** 13 et 14 décembre 2026. **Mandats :** `docs/mandates/BASTION-MANDAT-LOT-1U-v1.4-transcription.md` (U2) et `docs/mandates/BASTION-MANDAT-LOT-1U-v1.5-AUTORISATION-NUIT-transcription.md` (autorisation de nuit, priorités 1 et 2 ; la priorité 3, préparation de `MEC-0008`, est publiée à part). **Branche :** `claude/lot-1u-u2-reptation`. **Base :** `main` = `b4e6b103c037e950018f6a165704bf1335790cc4` (PR nº 45 fusionnée le 13 décembre 2026 à 20:49:47 UTC ; CI post-fusion de `main` réussie, vérifiée avant toute modification ; U1 et `MEC-0009` présents).

## Résumé

Un personnage couché dont le profil définit un barème de reptation se déplace dans les huit directions sans tourner ni changer de posture, par le même ordre de déplacement que la marche (`MEC-0009`, M9-C01, M9-C03 à M9-C08). Il peut progresser, reculer en gardant la menace dans son champ et se décaler derrière un obstacle. Le volume couché réel (600 × 1 800 × 500 mm, ancré par la tête, centre 750 mm en arrière) est contrôlé à chaque pas, jambes comprises, contre les obstacles, les murs, les bords et les unités ; les diagonales se font en L, passage figé à la planification. Barème du fantassin de la touche 0 : 8 TU et 4 d'énergie par pas orthogonal vers l'avant ou l'avant-oblique, 12 et 6 en diagonale ; 10 et 5, 15 et 8 pour les pas latéraux, arrière-obliques et arrière. L'aperçu montre le trajet, le coût, les ressources restantes, l'orientation finale « conservée » et le volume final prévu. Aucune règle de perception n'est modifiée.

L'état d'implémentation de U1 est annoté dans `MEC-0009` (autorisation A4), dans un commit documentaire isolé (`75209ae`), avant toute modification de la simulation ; aucune autre évolution du registre.

## Choix techniques

- **Barème** : `CrawlRules` (deux `MovementRules` : avant et avant-oblique ; latéral, arrière-oblique et arrière) et `RelativeDirection` (r = min(k, 8 − k)). Chaque barème garde le calcul de `MovementRules.CostOf` : facteur de terrain, puis règle des diagonales de la grille. Rangé dans le profil : `UnitProfile.ProneCrawl`, paramètre facultatif final ; profils et constructeurs existants inchangés.
- **Un seul point de décision du cap** : `MovementModel.HeadingOf(orientation, direction)` rend la direction du pas pour la marche et la marche basse, l'orientation inchangée pour la reptation. Un constructeur interne de `MovementModel` crée le modèle de reptation ; les constructeurs publics et la parité de `MEC-0003` sont intacts. La recherche de chemin (état suivant), les plans de pas (rotation absente, translations et passages au cap), l'état d'arrivée, le plan figé de `BattleWalk`, le pas communiqué (même modèle) et la détection physique (`PhysicalDetection` : portion bloquée et rencontres au même cap) lisent tous ce cap.
- **Mode** : `BattleWalk.ModeOf` (debout : marche ; à genou avec barème : marche basse ; couché avec barème : reptation ; sinon aucun). Ordre des refus inchangé : `NoMovementRules` (arbitrage A1), sélection, puis `NotStanding` pour une posture sans barème (touches 5 à 9 inchangées).
- **Garde du contrat orthogonal** (mandat §7) : `StepGeometry.TranslationIsFree` lève `ArgumentException` si les cases ne sont pas voisines orthogonales. Son test des axes séparateurs n'est exact que dans ce cas (Dém. 2 de l'étude, section 8 de `MEC-0009`) ; aucun appel valide n'est changé. Aucun recours au lemme du réseau, réservé aux volumes centrés ; les préfiltres tiennent compte du décalage.
- **Aperçu** : `WalkPreview.FinalOrientation` (orientation conservée en reptation), `FinalBodyCenter` et `FinalCells` (mêmes calculs que `BattleRules.BodyCenter` et `UnitCells`), pour le dessin du volume final par le client, qui ne calcule aucune règle.
- **Client** : contour du volume final prévu, tête et face, cases soulignées, en reptation seulement (aperçus de la marche et de la marche basse inchangés) ; « (conservée) » sur la ligne d'orientation. Le recul vise la case sous les jambes en mode Terrain ou avec Alt/Option ; en mode normal, un clic sur la silhouette sélectionne toujours l'unité (arbitrage M2). Aucune nouvelle commande.

## Fichiers

- Moteur (`src/Bastion.Simulation/`) : `Movement/CrawlRules.cs` (nouveau), `Movement/MovementModel.cs`, `Movement/PathSearch.cs`, `Movement/Geometry/StepGeometry.cs`, `Battle/BattleWalk.cs`, `Battle/PhysicalDetection.cs`, `Battle/WalkPreview.cs`, `Battle/BattleRules.cs`, `Battle/UnitProfile.cs`.
- Client (`src/Bastion.Client.Godot/`) : `BattleBoard.cs`, `BattleScene.cs`, `BattleSmokeTest.cs`, `ObservationScenario.cs` (barème seul), `README.md`.
- Tests (`tests/Bastion.Simulation.Tests/`) : `Battle/CrawlGeometryAcceptanceTests.cs` et `Movement/Geometry/CrawlSweepOracle.cs` (72 cas, oracle exact indépendant), `Battle/CrawlScenarioTests.cs` (13 tests, touche 0), `Battle/CrawlAcceptanceTests.cs` (49 cas), `Movement/Geometry/TranslationContractTests.cs` (7 cas, garde orthogonale), `Battle/ObservationScenario.cs` (barème seul) ; deux tests existants adaptés (ci-dessous).
- `docs/` : annotation A4 de `MEC-0009` ; transcriptions des mandats v1.4 et v1.5 et leurs lignes d'index ; ce rapport ; la relecture indépendante `LOT-1U-U2-REPTATION-RELECTURE.md` ; la consolidation `LOT-1U-CONSOLIDATION-LOCOMOTION.md` et six captures (`LOT-1U-U2-REPTATION-CAPTURES/`).

Aucun fichier de `docs/decisions/`, `docs/references/`, `.claude/`, `scripts/harness/`, `.github/workflows/` ni `CLAUDE.md` n'est modifié. Carte, unités et abri de P4 de la touche 0 inchangés.

## Tests existants adaptés (justification)

| Test | Changement | Intention conservée |
|---|---|---|
| `ObservationEyeAcceptanceTests.RotateToward_NeverMovesNorStandsUp_…` | l'ordre de P couché (profil du scénario, désormais doté du barème), jadis refusé « posture non debout », est exécuté en reptation : un pas latéral, 10 TU et 5 d'énergie, P en (2,2), **toujours couché, face au sud** | aucun redressement, aucune rotation |
| `ProneTemplate1800AcceptanceTests.ScenarioProfile_…` | le profil attendu reçoit aussi `ProneCrawl` | gabarits et yeux inchangés |
| Contrôles fumée du client sur un couché de la touche 0 (P1 couché ; « point en travers » de P3 couché) | l'ordre devient une reptation acceptée, posture et orientation vérifiées ; le contrôle du point en travers vérifie la case du sol sans cliquer, pour ne pas déplacer P3 entre ses huit mesures | aucun redressement ; refus `NotStanding` des profils sans barème (touches 5 à 9) inchangés |

Aucune autre assertion existante n'est modifiée ni affaiblie.

## Vérifications

| Contrôle | Résultat observé |
|---|---|
| `git fetch origin main` ; CI post-fusion de `main` | `b4e6b103…` ; exécution « build-test » réussie |
| Tests géométriques indépendants | 72 cas réussis ; dix sabotages, dont les quatre de l'étude (§3.4 : signe du décalage inversé, décalage supprimé, cap remplacé par la direction dans `MovementModel` puis dans `PhysicalDetection` seul, rayon de préfiltre de 948,7 mm au lieu de 1 677,05 mm pour la carte et pour les unités) : chacun fait échouer de 7 à 50 cas |
| Tests fonctionnels | 62 tests réussis ; deux sabotages (barème avant pour tout pas ; orientation finale de l'aperçu prise au dernier pas) : 31 échecs chacun |
| Garde orthogonale | 7 cas réussis ; garde supprimée : 6 échecs |
| `dotnet build` ; `dotnet test` | voir « Contrôles finaux » |

Les sabotages ont été faits dans des copies jetables ; le moteur publié n'en contient aucun.

### Contrôles finaux (local, sur le contenu publié)

| Contrôle | Résultat observé |
|---|---|
| `dotnet build` | réussi, 0 avertissement, 0 erreur |
| `dotnet test` | « Passed! - Failed: 0, Passed: 896, Skipped: 0, Total: 896 » (755 avant ce lot), code 0 |
| `dotnet format --verify-no-changes` (solution et client) | code 0 |
| `bash scripts/harness/test-hooks.sh` | « 75 tests, 0 échec(s) », code 0 |
| Client : compilation Release et Debug | réussies, 0 avertissement |
| Contrôle fumée Godot 4.7.2 .NET, headless | « SMOKE : RÉUSSITE », code 0 |
| CI de la PR | voir la PR (résultat réel relevé après publication) |

## Relecture indépendante

`docs/reviews/LOT-1U-U2-REPTATION-RELECTURE.md`. Relecteur distinct du développeur et des producteurs des tests, avec un oracle exact distinct (axes séparateurs complets et différence de Minkowski dans ℤ[√2]) : 480 122 comparaisons avec le moteur, aucun écart ; sept sabotages propres, six détectés. Verdict : **conforme avec réserves**, aucun constat bloquant ni majeur. Suite donnée :

- **m1** (garde orthogonale sans test, sabotage S4 non détecté) : corrigé, `TranslationContractTests` (commit `05334b3`).
- **r1, r2, r6** (rapport, transcriptions, ligne de traçabilité) : produits avec la publication.
- **r3** (`MovementModel.Rules` d'un modèle de reptation = barème avant) : documenté, non utilisé ; à garder en tête pour l'IA.
- **r4** (contrôle fumée du point en travers) : intention conservée, reptation couverte par un contrôle dédié.
- **r5** (`FinalCells` d'un couché en cap diagonal : tête et case diagonale arrière, comme `UnitCells`) : affichage seulement, à juger à l'essai.

## Consolidation des trois modes (priorité 2)

`docs/reviews/LOT-1U-CONSOLIDATION-LOCOMOTION.md`. Chaînes de postures et d'ordres dans les trois modes, aperçus égaux aux ordres exécutés sur toutes les cases des zones, non-fuite : aucune anomalie, aucune régression, aucun fichier modifié. Performances (Release, machine partagée, ±20 %) : zone de reptation de 10 à 26 ms (touche 0 et carte de 30 × 30 à 24 unités), marche et marche basse dans les fourchettes de la base (jusqu'à environ 1,2 s pour une zone debout de 506 cases sur la grande carte) ; aperçu par case de 2 à 3 µs. Au survol, le client ne recalcule pas la zone : il lit un aperçu en cache et redessine (environ 1 ms en headless). Seul coût perceptible, antérieur à ce lot : le calcul de zone en marche et en marche basse après chaque action ; le cache de géométrie reste reporté à la préparation de T2. Six captures sous Xvfb (rendu logiciel llvmpipe, pointeur simulé) : aperçu de la marche, de la marche basse, zone et aperçus de reptation avec volume final, recul en mode Terrain.

## Limites

- Aucun essai sur un écran réel : rendu logiciel sous Xvfb et pointeur simulé seulement. La lisibilité du volume prévu (petit au zoom par défaut, superposé au corps actuel lors d'un pas en avant) est à juger par le propriétaire.
- Une destination où les jambes ne tiendraient pas est refusée par le motif général « destination hors de la zone atteignable » (Z1), sans motif propre aux jambes ; un pas refusé en cours d'ordre par une unité cachée garde son motif physique et la révélation par obstruction.
- Les mesures de performance viennent d'une machine partagée et chargée ; le client a été mesuré en Debug.
- Les tests de la simulation durent de 5 à 13 minutes en Debug selon la charge.

## Points soumis au propriétaire

Aucune décision fonctionnelle n'est requise pour publier U2. À l'essai : lisibilité du volume final prévu, affichage des cases d'un couché en cap diagonal (r5), formulation du refus quand les jambes ne tiennent pas.

## Validation du propriétaire et clôture U2

Validation manuelle du propriétaire, le 14 décembre 2026, sur la PR nº 47 (commit `ccc6aaa58e168763a428a1e7b8a372a0393d341e`) :

| Critère | Résultat déclaré par le propriétaire |
|---|---|
| Reptation dans les différentes directions | Satisfaisant |
| Conservation de l'orientation | Satisfaisant |
| Collisions et refus liés aux jambes | Satisfaisant |
| Interruption et perception | Satisfaisant |
| Lisibilité du volume final prévu | Satisfaisant |
| Affichage de l'emprise diagonale | Satisfaisant |
| Ergonomie générale et fluidité | Satisfaisant |

Observations : aucune. Cet essai manuel est distinct des contrôles headless et des captures sous Xvfb des agents.

Décisions explicites de clôture du propriétaire :

- Archiver la validation manuelle U2.
- Conserver l'affichage actuel de l'emprise diagonale.
- Conserver le message de refus générique lorsque les jambes sont bloquées.
- Autoriser la fusion de la PR nº 47 après archivage et réussite de la CI.
- Autoriser l'annotation définitive de l'état d'implémentation de `MEC-0009` après fusion.
- Autoriser la fusion documentaire de la PR nº 46, sans acceptation implicite de ses propositions de combat.

Cette annotation clôt les points soumis au propriétaire ci-dessus. Elle ne modifie aucun comportement du moteur, du client ou des tests. La fusion U2 et l'annotation définitive du registre restent conditionnées aux contrôles et opérations autorisés.

## Procédure de validation manuelle (client, touche 0)

Ouvrir la bataille (touche 5 du prototype), puis la touche 0. Touche R avant chaque cas. Valeurs certifiées par `CrawlScenarioTests` (moteur et oracle d'observation). « Restant » : TU et énergie.

1. **Avancer à couvert.** Sélectionner P1 (1,1), C : « P1 passe en posture couchée ; coût : 8 TU, 0 d'énergie. » (52/100). Survoler (7,1) : « reptation (couchée) », 6 pas, 48 TU et 24 d'énergie, restant 4/76, orientation finale E (conservée), volume final dessiné. Cliquer : « P1 : Destination (7,1) atteinte. Pas exécutés : 6 ; coût : 48 TU, 24 d'énergie. Pas 1 : C1, N1 repérées (vue). » Tête en (7,1), corps sur (6,1), face E ; en mode débogage, aucun Hostile ne voit P1. (8,1) est hors de la zone.
2. **Reculer par la case des jambes.** P1, C, cliquer (4,1) : 3 pas, 24 TU et 12 d'énergie (28/88). Maintenir Alt (ou bouton Terrain) et survoler (3,1), sous les jambes : aperçu du recul ; cliquer : « P1 : Destination (3,1) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie. » (18/83), face E inchangée. Sans Alt, un clic sur la silhouette sélectionne P1.
3. **Reculer face à la menace.** P3 (2,5), C (52), X, X : « P3 tourne vers NE… coût : 1 TU. », puis « P3 tourne vers E… coût : 1 TU. H3 repérée (vue). » (50). Alt, survoler (1,5) : 1 pas, 10 TU et 5 d'énergie, restant 40/95, orientation E ; cliquer : P3 recule d'une case, face E, H3 toujours vue. (0,5) est hors de la zone : les jambes sortiraient de la carte.
4. **Pas latéral.** P3, C, cliquer (5,5) : 3 pas, 30 TU et 15 d'énergie, restant 22/85, orientation N ; P3 se décale vers l'est sans tourner.
5. **Oblique en L.** P4 (1,7), C (4 TU, 56/100), survoler (2,8) : 1 pas, 12 TU et 6 d'énergie, restant 44/94, orientation E ; le trait passe par (1,8), la caisse (2,7) fermant le passage par l'est. Cliquer : « … Pas 1 : H1, H3 repérées (vue). » Tête en (2,8), jambes en (1,8).
6. **Interruption.** P4, C, survoler (3,6) : 2 pas, 20 TU et 10 d'énergie ; cliquer : « P4 : Marche interrompue après le pas 1 : ennemi repéré (H3). Pas exécutés : 1 ; coût : 12 TU, 6 d'énergie. … », P4 en (2,6), face E, 44/94.
7. **Se décaler derrière la caisse.** P4, C, cliquer (1,6) : 10 TU et 5 d'énergie, « H3 repérée (vue) » ; puis cliquer (1,7) : 10 TU et 5 d'énergie, « Pas 1 : H3 n'est plus visible. » (36/90) ; face E tout du long.
8. **Jambes bloquées.** P3, C, puis Alt et survol ou clic sur (2,6) (les jambes seraient sur la caisse) : « Aperçu de P3 vers (2,6) indisponible : destination hors de la zone atteignable. », ordre refusé, rien n'est débité (52/100).
9. **Rotation et reptation, deux actions.** P3, C, cliquer (3,5) : 10 TU et 5 d'énergie (pas latéral), face N. Puis R, P3, C, X, X (2 TU), cliquer (3,5) : 8 TU et 4 d'énergie (pas vers l'avant), face E.
10. **Refus conservés.** Touches 5 à 9 : une unité couchée sans barème reste refusée « posture non debout », sans aperçu ni débit. Debout et à genou, la procédure de U1 (`docs/reviews/LOT-1U-U1-MARCHE-BASSE.md`) est inchangée.
