# LOT-1U v1.2 — U1 : marche basse et aperçu des déplacements

**Date :** 13 décembre 2026. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1U-v1.2-transcription.md`. **Branche :** `claude/lot-1u-u1-marche-basse`. **Base :** `main` = `cf9b34c6557beb20939ff0cc666ccef9e2f98482` (vérifié après `git fetch origin main` ; fusion de la PR nº 44 et fiche `MEC-0009` « acceptée » présentes dans `main`).

## Résumé

Une unité agenouillée dont le profil définit un barème de marche basse se déplace à genou, sans se relever : un seul ordre de déplacement, exécuté dans la posture courante (`MEC-0009`, M9-C01, M9-C02, M9-C04 à M9-C08). Barème du fantassin du scénario : 6 TU et 3 d'énergie par pas orthogonal, 9 TU et 5 par pas diagonal (4/2 et 6/3 debout), facteurs de terrain et arrondis inchangés. Le joueur voit, au survol d'une case de la zone atteignable, le trajet prévu, son coût, les ressources restantes, l'orientation finale et le mode (« marche » ou « marche basse »), tous fournis par le moteur. Aucune règle de perception n'est modifiée.

## Choix techniques

- **Barème dans le profil** : `UnitProfile.KneelingWalk` (`MovementRules?`, paramètre facultatif final : constructeurs et profils existants inchangés). Un point unique, `BattleWalk.RulesOf`, choisit le barème selon la posture courante (debout : barème du scénario ; à genou : barème du profil ; sinon aucun). Le modèle de marche (`MovementModel`, constructeurs publics, parité de `MEC-0003`) n'est pas modifié ; la zone, l'ordre, l'exécution pas à pas et le pas communiqué (M6-C16) passent tous par ce point.
- **Refus conservé** (mandat §5) : sans barème pour sa posture (agenouillé sans `KneelingWalk`, couché), l'unité reste refusée `NotStanding`, sans débit, sans déplacement, sans révélation ; les profils et scénarios techniques existants sont inchangés. L'ordre des refus est inchangé (`NoMovementRules`, sélection, posture).
- **Levée de l'obstruction** : le premier pas accepté de l'observateur lève déjà ses révélations par obstruction, quelle que soit la posture ; aucun code nouveau, couvert par des tests.
- **Aperçu** : `BattleRules.PreviewWalk` et `ReachableZone.PreviewTo` (`WalkPreview`, `LocomotionMode`). L'aperçu est le plan même de l'ordre, sur la vue du Joueur ; il réutilise la recherche de la zone (sans recalcul par case survolée, point relevé par la relecture). Sans effet sur l'état, sans anticipation d'une découverte, d'une obstruction cachée ou d'une interruption.
- **Extension à U2** : `RulesOf`, `ModeOf` et `LocomotionMode` sont les points d'extension ; la reptation exigera une fonction de coût selon la direction relative, sans refonte de la marche. Rien de U2 n'est implémenté.

## Fichiers

- Moteur (`src/Bastion.Simulation/Battle/`) : `UnitProfile.cs`, `BattleWalk.cs`, `BattleRules.cs`, `BattleResults.cs`, `WalkPreview.cs` (nouveau).
- Client (`src/Bastion.Client.Godot/`) : `BattleScene.cs`, `BattleBoard.cs` (aperçu : trait du trajet par la `Route` du moteur, flèche d'orientation finale, cartouche de quatre lignes, ligne de mode au panneau), `BattleSmokeTest.cs`, `ObservationScenario.cs`.
- Tests (`tests/Bastion.Simulation.Tests/Battle/`) : `LowWalkAcceptanceTests.cs` (28 méthodes, 72 cas, oracle indépendant fondé sur `MovementModel` de `MEC-0003`, barème écrit à la main), `LowWalkScenarioTests.cs` (12 tests de scénario contre `ObservationOracle`), `ObservationScenario.cs`.
- `docs/mandates/` : transcription du mandat v1.2 et ligne d'index (SHA-256 `dd93e48d00546e9563bd90d36be215d077228baea267493f99b5cdd3823887c5`) ; ce rapport.

Aucun fichier de `docs/gameplay/`, `docs/decisions/`, `docs/references/`, `.claude/`, `scripts/harness/`, `.github/workflows/` ni `CLAUDE.md` n'est modifié.

## Tests existants adaptés (justification)

| Test | Changement | Intention conservée |
|---|---|---|
| `ObservationAcceptanceTests.Objectives5_4_…` | l'ordre de P4 agenouillé, jadis refusé « posture non debout », est accepté à genou (profil du scénario doté du barème) : 6 TU, 3 d'énergie, P4 en (1,8) face au sud, **toujours agenouillé** ; l'état de départ du test est inchangé | aucun redressement automatique |
| `ProneTemplate1800AcceptanceTests.ScenarioProfile_…` | le profil attendu reçoit `KneelingWalk = (6, 3, 1,5)` | gabarits et yeux du profil inchangés |
| Contrôle fumée « noAutoStand » (client) | ordre de P4 accepté à genou, posture inchangée, débit 6/3 ; puis relance (touche R) | aucun redressement ; refus `NotStanding` conservés pour les profils sans barème (touches 5 à 9) et les couchés |

Aucune autre assertion n'est modifiée ni affaiblie.

## Vérifications (locales, sur le commit publié)

| Contrôle | Résultat observé |
|---|---|
| `git fetch origin main` ; `git rev-parse origin/main` | `cf9b34c6557beb20939ff0cc666ccef9e2f98482` |
| `dotnet build` ; `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | réussis, 0 avertissement, 0 erreur |
| `dotnet test` | « Passed! Failed: 0, Passed: 755, Skipped: 0, Total: 755 » (671 avant ce lot), code 0 |
| `dotnet format --verify-no-changes` (solution et client) | code 0 |
| `bash scripts/harness/test-hooks.sh` | « 75 tests, 0 échec(s) » |
| Contrôle fumée du client, Godot 4.7.2 stable .NET (SHA-512 vérifié) en mode headless | « SMOKE : RÉUSSITE », code 0 |
| CI de la PR | voir la PR (résultat réel relevé après publication) |

Les contrôles ci-dessus ont été exécutés localement ; ils ne remplacent pas ceux de la CI.

## Relecture indépendante

Relecteur distinct du développeur et des agents de tests, sur le diff `cf9b34c..fc2d696`, avec quatre sabotages du moteur dans des copies jetables (barème debout pour l'agenouillé : 57 échecs ; obstruction non levée à genou : 3 ; aperçu planifié sur l'état réel, donc fuite : 3 ; ressources restantes inversées : 14). Verdict : conforme avec réserves, aucun défaut bloquant ; périmètre, non-fuite, ordre des refus et tests adaptés conformes. Constats traités :
- **Latence de l'aperçu** (majeur, 110 à 180 ms par case en Release, côté moteur) : corrigée, l'aperçu d'une case réutilise la recherche de la zone (`ReachableZone.PreviewTo`) et le mode se lit dans `ReachableZone.Mode` (aussi pour une zone vide). Test ajouté ; la fumée du client repasse. Non mesuré à l'écran dans Godot.
- Procédure du scénario : paragraphe ajouté à l'en-tête de `ObservationScenario` (deux copies identiques).
- Une attente trop souple d'un test (R3 de la relecture) : renforcée par le mandat v1.3, après l'arbitrage A1.

## Limites

- Le scénario de la touche 0 n'est pas modifié (barème seul). À genou, la caisse (2,7) ne couvre P4 que sur (1,7) et (0,7) : dès qu'il en sort, H3 le voit. Les visibilités de l'étude (§10) n'étaient pas des résultats acquis ; toutes les valeurs ci-dessous sont relevées avec le moteur et l'oracle.
- L'aperçu décrit la marche entière : il n'anticipe pas l'interruption (M7-C08), voulu par le mandat.
- Le compte rendu d'un ordre exécuté (bandeau d'événements) et les textes du moteur sont inchangés ; le mode et la posture sont nommés dans le cartouche d'aperçu et au panneau. L'aspect (couleurs, flèche de 0,6 case, cartouche) est à juger à l'écran : le client n'a été exercé qu'en headless.
- Les tests de la simulation durent près de 5 minutes en Debug (appels du moteur d'environ 130 ms).
- Le garde `NoMovementRules` (scénario sans barème de marche) prime toujours : une unité agenouillée dotée d'un barème dans un scénario sans `MovementRules` est refusée (arbitrage A1, ci-dessous).

## Validation du propriétaire et arbitrages (mandat LOT-1U v1.3, 13 décembre 2026)

**Essai graphique du propriétaire** (client Godot, touche 0, procédure ci-dessous) : marche accroupie, lisibilité du trajet, affichage des coûts et des ressources, interruption et perception, ergonomie générale et fluidité : tous « Satisfaisant », aucune observation. Cet essai est le seul contrôle réalisé à l'écran : les contrôles de l'agent (fumée Godot, tests) sont exécutés en mode headless, sans rendu observé, et ne tiennent pas lieu de jugement graphique.

Arbitrages définitifs du propriétaire :

- **A1** : le refus `NoMovementRules` est conservé quand un scénario ne définit aucun barème général de marche, même si le profil possède un barème de marche basse. Le test correspondant est renforcé (voir ci-dessous).
- **A2** : les attributions Git automatiques imposées par l'environnement sont tolérées ; aucun identifiant de modèle n'est ajouté volontairement aux livrables techniques ; l'historique n'est pas réécrit.
- **A3** : l'agrandissement de l'abri de P4 sur la touche 0 est reporté.
- **A4** : l'annotation de l'état d'implémentation de `MEC-0009` est autorisée après la fusion de U1 (non faite ici : registre protégé jusqu'à la fusion).
- **A5** : ChatGPT est autorisé à fusionner la PR nº 45 après la correction du test, l'archivage de la validation et la réussite de la CI. Claude Code ne fusionne pas.

**Correction du test (v1.3, §5).** `WithoutAScenarioScale_StandingIsRefusedNoMovementRules_AndKneelingIsConsistent` devient `WithoutAScenarioScale_StandingAndKneelingAreBothRefusedNoMovementRules_WithoutAnyChange` : pour l'unité debout et pour l'unité agenouillée dotée d'un barème de marche basse, la zone, l'ordre de marche et l'aperçu sont refusés `NoMovementRules`, sans cases, sans pas, sans chemin, avec l'état, les vues et les ressources (60 TU, 100 d'énergie) et la position inchangés ; l'alternative qui admettait une exécution réussie est supprimée. Vérification : le test passe ; avec un sabotage temporaire du moteur qui laisserait marcher l'unité agenouillée sans barème de scénario, il échoue ; le moteur a été restauré (aucune modification de `src/`).

## Procédure de validation manuelle (client, touche 0)

Valeurs certifiées par `LowWalkScenarioTests`. Touche R entre deux cas. Au survol de la case, le cartouche indique mode, coût, ressources restantes et orientation finale.

1. **Coût comparé.** Sélectionner P4 (agenouillé en (1,7)), survoler (3,6) : « marche basse », 2 pas, 15 TU et 8 d'énergie, restant 45 TU et 92 ; orientation finale E. Puis R, relever P4 (D, 4 TU), survoler (3,6) : « marche », 10 TU et 5 d'énergie, restant 46 et 95 (14 TU avec le relèvement). Survoler (2,6) : 9/5 à genou, 6/3 debout.
2. **Marche sans relèvement.** P4 : cliquer (0,7) : 6/3, restant 54/97, orienté O, personne n'est repéré, P4 reste agenouillé. Cliquer (1,7) : 6/3, restant 48/94. Contraste : relevé (D), P4 fait repérer H3 et est vu par lui.
3. **Découverte progressive.** P4 : cliquer (2,6) (9/5, restant 51/95, rien de repéré), puis (3,6) : 6/3, restant 45/92, « Pas 1 : H3 repérée (vue). » ; puis (8,6) : cinq pas, 30/15, restant 15/77 ; H1, H2, H4 et N1 apparaissent.
4. **Interruption à genou.** P4 : survoler (6,6) : 5 pas, 33 TU et 17 d'énergie, restant 27/83, sans mention de H3 ; cliquer : « Marche interrompue après le pas 2 : ennemi repéré (H3). », deux pas payés (15/8), P4 agenouillé en (3,6), 45/92.
5. **Progression à couvert.** P1 : G (4 TU), survoler puis cliquer (7,1) : 6 pas, 36/18, restant 20/82, « Pas 1 : C1, N1 repérées (vue). », aucun ennemi ; en mode débogage, aucun Hostile ne voit P1. Retour à l'abri : P4 en (3,6), cliquer (1,7) : 15/8, restant 30/84, orienté SO, « H3 n'est plus visible. ».
6. **Interruption comparée.** P1 debout, survoler (10,1) : 9 pas, 36/18, restant 24/82 ; cliquer : interrompue en (8,1) sur H1, 28/14 payés, reste 32/86. Puis R, G, même destination : 54/27, restant 2/73 ; interrompue au même endroit, 42/21 payés, P1 agenouillé, 14/79.
7. **Refus.** Sélectionner une unité couchée (touches 5 à 9 : unités sans barème) : aucun aperçu, « posture non debout », aucun débit.
