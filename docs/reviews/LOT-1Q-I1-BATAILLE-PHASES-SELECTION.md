# Bastion — LOT-1Q : tranche I1 de MEC-0006 — bataille, phases et sélection

**Date :** 1er décembre 2026.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md`, mandat définitif de la tranche I1, autorisé par le propriétaire dans le mandat LOT-1Q (`docs/mandates/BASTION-MANDAT-LOT-1Q-v1.0-transcription.md`, message du 1er décembre 2026 à 16:44:12 UTC).

**Branche :** `claude/lot-1q-i1-bataille-phases-selection`, créée depuis `origin/main` = `7ddab28d25702a8de69292b2a68ce2117177f2ac` (fusion de la PR nº 36, LOT-1P).

**Relecture indépendante :** `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION-RELECTURE.md`.

Quatre états sont distingués et jamais mélangés : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Résumé

La tranche I1 de MEC-0006 est implémentée, sans marche :
- **état de bataille multi-unités**, immuable, dans `src/Bastion.Simulation/Battle/` ;
- **création atomique** d'une bataille à partir d'un scénario : 17 codes d'erreur, toutes les erreurs rendues dans un ordre canonique, aucun état partiel ;
- **validation géométrique exacte** : contre la carte, par la géométrie de MEC-0003 inchangée ; entre unités conscientes, par le noyau exact du LOT-1M, classe 1 seulement (`Footprint`, `ConvexPolygon`, `ContactGeometry.Classify`) ; un contact exact est admis, un chevauchement de 1 mm refusé ;
- **trois camps**, phases Joueur, Hostile, Neutre, tours, récupération plafonnée des TU et de l'énergie à chaque entrée de phase ;
- **suspensions** à la clôture du cycle, avec deux motifs internes distincts (A-10.3 et B-3) et un **seul message public**, « Bataille suspendue : aucune unité jouable. » (décision 1Q-A10.3) ;
- **sélection** validée par le moteur ; une unité cachée est refusée exactement comme une unité inexistante ;
- **vues par camp** : chaque camp voit ses unités avec leurs ressources, les unités déclarées sans ressources, et les phases des autres camps sans détail ;
- **nouvelle scène Godot** (touche 5 du prototype), qui ne dessine que la vue du Joueur.

Exclus, conformément au §7 du mandat : marche multi-unités, changement de posture, révélations physiques, perception visuelle, combat, IA.

**Résultats :** les neuf commandes du critère C1 rendent le code 0 sur l'état livré (§5.2). La suite .NET compte **232 tests réussis** sur 232, contre 144 à la base, en 1 min 12 s, sans durée ajoutée mesurable. Le contrôle fumée compte **153 lignes « SMOKE OK »** : les 120 lignes de la base, identiques, puis 33 lignes de bataille. L'oracle de classe 1 concorde sur 14 400 paires. La relecture indépendante est **favorable sous réserve** de trois corrections mineures, toutes faites. La relecture ciblée des corrections les déclare levées et relève un nouveau constat mineur (NC-1), corrigé lui aussi (§8). La CI est relevée au §10.

## 2. Gouvernance

### 2.1 Autorisation et préalables

| Élément | Constat |
|---|---|
| P-1 : `origin/main` | `7ddab28d25702a8de69292b2a68ce2117177f2ac` après `git fetch origin main` ; MEC-0006 présente, décision commençant par « acceptée » |
| P-2 : validation du mandat | mandat LOT-1Q du propriétaire : projet v1.1 adopté par référence et complété ; archivé en v1.2 |
| AN-1 à AN-5 | accordées (mandat LOT-1Q, §1) |
| AN-6 (fusion) | **exclue** : aucune fusion |
| Traçabilité | la PR porte la ligne MEC-0006 du §14 du mandat ; aucune ligne `TECHNIQUE` |

### 2.2 Décisions complémentaires du propriétaire, consignées

Le mandat LOT-1Q autorise à consigner ses décisions dans le registre (§4 du mandat I1). Le coordinateur l'a fait dans `docs/gameplay/GAMEPLAY-DECISIONS.md`, sans autre modification :
- MEC-0006, nouvelle **section 12** : 1Q-T1, 1Q-T2, 1Q-A10.3, 1Q-QF1, chacune citée mot pour mot, avec ses coupes marquées « […] », et son effet normatif ;
- annotation de **M6-C06** (message unique) et de la puce énergie de **M6-C12** (remplacée par 1Q-QF1), le texte historique conservé ;
- renvoi dans la **section 10 de MEC-0005**, dont les statuts ne changent pas : `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.

Seule 1Q-A10.3 a un effet dans I1. 1Q-T1 et 1Q-T2 ne demandent rien en I1 ; 1Q-QF1 sera implémentée en I3.

### 2.3 Séparation des responsabilités

| Rôle | Qui | Ce qu'il a fait |
|---|---|---|
| Coordinateur | session principale | préalables, branche, archivage du mandat, registre, relevés de base, délégations, contrôles finaux, rapport, commit, push, PR, CI |
| Producteur | agent distinct | code de la simulation et du client, 8 tests de développement (3 après relecture) ; corrections MI-1, MI-3 et NC-1 ; aucun commit |
| Auteur des tests d'acceptation | agent distinct du producteur | 85 tests depuis le mandat et MEC-0006, oracle de classe 1, parités ; aucun code de production modifié |
| Relecteur indépendant | agent distinct des deux précédents, sans outil d'édition | relecture et ré-exécution des contrôles (rapport distinct) |
| Relecteur des corrections | second agent relecteur, sans outil d'édition | relecture ciblée des corrections (annexe du rapport de relecture) |

Le code de production n'a pas été modifié après la fin du producteur : dernière écriture sous `src/` à 17:08:46, avant le lancement de l'auteur des tests ; les tests d'acceptation n'ont été écrits que sous `tests/Bastion.Simulation.Tests/Battle/`. Après la relecture, les corrections ont porté sur la documentation et les tests de développement seulement (§8) : aucun fichier de `src/Bastion.Simulation/` ni de code du client n'a été modifié.

## 3. Fichiers

### 3.1 Simulation (ajoutés, 1 243 lignes)

| Fichier | Lignes | Contenu |
|---|---:|---|
| `src/Bastion.Simulation/Battle/BattleTypes.cs` | 94 | `Side`, `UnitCondition`, `Posture`, `UnitId` ; internes : `IsConscious`, `IsFit`, `ValueList<T>` |
| `src/Bastion.Simulation/Battle/BattleScenario.cs` | 57 | `BattleScenario`, `BattleUnitSetup`, `UnitResources`, `SideRelations`, `DeclaredKnowledge`, `UnknownFixedTerrain` |
| `src/Bastion.Simulation/Battle/BattleState.cs` | 162 | `BattleState`, `BattleStatus` ; internes : `SuspensionReason`, `BattleUnit` |
| `src/Bastion.Simulation/Battle/BattleRules.cs` | 117 | `Create`, `Begin`, `EndPlayerPhase`, `CheckSelection`, `SuspendedMessage`, messages et libellés |
| `src/Bastion.Simulation/Battle/BattleResults.cs` | 233 | résultats, erreurs, refus, événements |
| `src/Bastion.Simulation/Battle/SideView.cs` | 55 | `SideView`, `KnownUnit`, `KnowledgeBasis` |
| `src/Bastion.Simulation/Battle/BattleValidation.cs` | 370 | validation atomique (interne) |
| `src/Bastion.Simulation/Battle/PhaseEngine.cs` | 127 | phases, récupérations, clôture, suspensions (interne) |
| `src/Bastion.Simulation/Battle/UnitFootprints.cs` | 28 | passage au noyau : `Footprint`, `ConvexPolygon`, `Classify` (interne) |

### 3.2 Tests (ajoutés, 2 388 lignes, 88 tests)

| Fichier | Lignes | Tests | Auteur |
|---|---:|---:|---|
| `BattleDevelopmentTests.cs` | 88 | 3 | producteur (8 tests à l'origine : 6 redondants retirés, MI-3 ; 1 ajouté, NC-1) |
| `BattleTestData.cs` | 200 | 0 (outils) | auteur des tests |
| `BattleCreationTests.cs` | 523 | 42 | auteur des tests |
| `BattleGeometryOracleTests.cs` | 157 | 1 | auteur des tests |
| `BattleMapParityTests.cs` | 197 | 15 | auteur des tests |
| `BattlePhaseTests.cs` | 554 | 12 | auteur des tests |
| `BattleSelectionTests.cs` | 158 | 5 | auteur des tests |
| `BattleViewTests.cs` | 198 | 4 | auteur des tests |
| `BattleRelationsTests.cs` | 79 | 2 | auteur des tests |
| `BattleDeterminismTests.cs` | 118 | 2 | auteur des tests |
| `BattleSurfaceTests.cs` | 116 | 2 | auteur des tests |

Tous sous `tests/Bastion.Simulation.Tests/Battle/`. Les tests comptés sont les cas exécutés (un test paramétré compte pour chacun de ses cas).

### 3.3 Client Godot

| Fichier | Nature | Lignes ou diff |
|---|---|---|
| `src/Bastion.Client.Godot/Battle.tscn` | A | 23 |
| `src/Bastion.Client.Godot/BattleScene.cs` | A | 421 |
| `src/Bastion.Client.Godot/BattleScenarios.cs` | A | 96 |
| `src/Bastion.Client.Godot/BattleSmokeTest.cs` | A | 277 |
| `src/Bastion.Client.Godot/BattleScene.cs.uid`, `BattleScenarios.cs.uid`, `BattleSmokeTest.cs.uid` | A | 1 chacun, générés par Godot 4.7.2 (`--import` headless) |
| `src/Bastion.Client.Godot/PrototypeScene.cs` | M | +14 −1 : touche 5, mention dans la légende, garde contre une seconde exécution du contrôle fumée |
| `src/Bastion.Client.Godot/SmokeTest.cs` | M | +15 −1 : fin de `RunAsync` seulement, qui enchaîne `BattleSmokeTest` |
| `src/Bastion.Client.Godot/README.md` | M | +92 : section « Scène de bataille » |

### 3.4 Documentation

| Fichier | Nature | Contenu |
|---|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1Q-v1.0-transcription.md` | A | mandat LOT-1Q, mot pour mot (SHA-256 `1e809faf…c338`) |
| `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md` | A | mandat I1 définitif (SHA-256 `6f104064…3316`) |
| `docs/mandates/README.md` | M | +2 : deux lignes d'index |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | M | +15 −2 : §2.2 ci-dessus |
| `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION.md` | A | le présent rapport |
| `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION-RELECTURE.md` | A | relecture indépendante |

Rien n'est modifié sous `Movement/`, `Turns/`, `InternalsVisibleToTests.cs`, les tests existants, `Main.tscn`, `project.godot`, le `.csproj` du client, `.github/`, `scripts/harness/`, `.claude/`, `CLAUDE.md`, `docs/decisions/` ni `docs/references/` (§5.3).

## 4. API publique et écarts au §5

Espace de noms `Bastion.Simulation.Battle`. Points d'entrée : `BattleRules.Create`, `Begin`, `EndPlayerPhase`, `CheckSelection` ; `BattleState.ViewOf(Side)` ; `BattleProgress.EventsVisibleTo(Side)` ; constante `BattleRules.SuspendedMessage`. Le motif de suspension (`SuspensionReason`) et les événements réels (`BattleProgress.Events`) sont **internes** ; les tests y accèdent par `InternalsVisibleTo`, qui existait déjà.

Écarts aux signatures indicatives du §5, tous justifiés par le producteur et jugés justifiés et sans effet de bord par le relecteur (N-3) :

| # | Écart | Justification |
|---|---|---|
| E1 | `BattleProgress` est une classe à constructeur interne ; ses événements réels (`Events`) sont internes, seul `EventsVisibleTo` est public | les événements réels contiennent les récupérations des unités cachées et distinguent les fins de phase Hostile et Neutre : ils permettraient de déduire le motif A-10.3 ou B-3 (1Q-A10.3, INV-8) |
| E2 | valeur `PhaseEventKind.PhaseEnded` ajoutée | fin de phase **sans motif**, pour la fin de la phase Joueur et pour projeter la fin de phase d'un autre camp sans révéler l'aptitude de ses unités (M6-C16) |
| E3 | `SideView.Map` ajouté | le §3.4 met la carte entière dans la vue (B-7) |
| E4 | membres de commodité : `Succeeded`, `Accepted`, `Message`, `RefusalMessage`, `Label(...)` | le client affiche les textes du moteur au lieu d'en composer : une seule source pour le message de suspension |
| E5 | exceptions pour un argument nul et pour un camp hors de l'énumération passé à une projection | §5 : exceptions réservées aux arguments invalides ; un camp invalide de scénario reste une erreur de création |
| E6 | `ActiveSide` vaut `Neutral` après une suspension | la suspension est prononcée à la clôture, après la phase Neutre, sans nouvelle phase (B-6) ; valeur identique pour les deux motifs |
| E7 | listes publiques portées par une liste interne immuable à égalité de valeur | comparaison de deux résultats par `Equals` (INV-6, permutations) ; le type déclaré reste `IReadOnlyList<T>` |

**Écart de présentation :** le panneau de la scène nomme les variantes « variante 6 » et « variante 7 », et non « Joueur sans unité apte » et « aucun camp apte » comme le §3.6 : ces noms reprennent ceux des motifs internes, que 1Q-A10.3 interdit d'afficher.

## 5. Commandes et relevés

### 5.1 Base de référence (`7ddab28d`, avant toute écriture dans `src/` ou `tests/`)

| Commande | État | Code | Relevé |
|---|---|---:|---|
| `dotnet build` | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| `dotnet test` | exécuté et réussi | 0 | 144 réussis sur 144, 1 min 12 s |
| `bash scripts/harness/test-hooks.sh` | exécuté et réussi | 0 | 75 tests, 0 échec |
| compilation Debug du client | exécuté et réussi | 0 | 0 avertissement |
| contrôle fumée headless | exécuté et réussi | 0 | 120 lignes « SMOKE OK », « SMOKE : RÉUSSITE » |

### 5.2 Validation finale du coordinateur (état livré)

Commandes lancées une à la fois par le coordinateur sur l'état livré, après toutes les corrections :

| Commande | État | Code | Relevé |
|---|---|---:|---|
| `dotnet build` | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| `dotnet test` | exécuté et réussi | 0 | **232 réussis sur 232** ; « Duration: 1 m 12 s » ; 76 s de bout en bout |
| `dotnet format --verify-no-changes` | exécuté et réussi | 0 | aucune sortie |
| `bash scripts/harness/test-hooks.sh` | exécuté et réussi | 0 | « == 75 tests, 0 échec(s) == » |
| `dotnet restore src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | exécuté et réussi | 0 | — |
| `dotnet build … --no-restore --configuration Release` (client) | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| `dotnet format … --verify-no-changes --no-restore` (client) | exécuté et réussi | 0 | aucune sortie |
| `dotnet build … --no-restore` (client, Debug) | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | exécuté et réussi | 0 | 153 « SMOKE OK », 0 « ÉCHEC », 0 « EXCEPTION », « SMOKE : RÉUSSITE » |
| `diff` des 120 premières lignes « SMOKE OK » avec la base | exécuté et réussi | 0 | identiques ; 33 lignes nouvelles, toutes sur la bataille |

**Relevés avant et après (§11 du mandat) :**

| Relevé | Base `7ddab28d` | État livré |
|---|---|---|
| Tests .NET | 144 | 232 (144 inchangés + 88 de bataille) |
| Durée de `dotnet test` | 1 min 12 s | 1 min 12 s |
| Tests des hooks | 75 | 75 |
| Lignes « SMOKE OK » | 120 | 153 (les 120 de la base, identiques, + 33) |

**Durée ajoutée.** Elle est inférieure au bruit de mesure. Sur la même machine, les mesures vont de 1 min 10 s à 1 min 17 s selon l'exécution. Le relecteur a mesuré la base à 1 min 16 s et la branche à 1 min 17 s. La cible du §9 (moins de 15 s ajoutées) est tenue et le seuil d'arrêt de 20 s est loin. Les tests de bataille, environ 3 s de calcul, s'exécutent en parallèle des longs tests existants du noyau.

### 5.3 Périmètre (C2) et exactitude (C5)

- **Fichiers :** `git status` ne montre que les fichiers du §3, tous autorisés par le §4 du mandat. Le relecteur a dénombré 34 fichiers, tous dans le §4.
- **Chemins interdits :** `git diff origin/main` sur `src/Bastion.Simulation/Movement`, `src/Bastion.Simulation/Turns`, les tests existants (`Movement`, `Turns`, `SmokeTests.cs`), `InternalsVisibleToTests.cs`, `.github`, `scripts`, `.claude`, `CLAUDE.md`, `docs/decisions`, `docs/references`, `Main.tscn`, `project.godot` et le `.csproj` du client est vide (0 ligne). Aucun fichier non suivi n'est hors du périmètre.
- **Exactitude (C5) :** aucune occurrence de `double`, `float`, `decimal` ni `MathF` sous `src/Bastion.Simulation/Battle/`. Les millimètres sont entiers et aucune tolérance n'est employée.
- **Noyau (AN-2) :** les seuls appels au noyau sont `Footprint`, `ConvexPolygon` et `ContactGeometry.Classify`, plus le type de résultat `StaticRelation`. Les types arithmétiques `Vec` et `Rational` viennent de MEC-0003 et sont nécessaires à la formule du §3.1. Aucune fonction des classes 2 à 5 n'est employée.
- **Architecture :** `Bastion.Simulation` ne référence pas Godot.

## 6. Tests

### 6.1 Oracle de la classe 1 (C6)

- **Énumération :** gabarits 600 × 600, 1 200 × 600, 1 500 × 600, 1 600 × 1 600 et 2 400 × 600 ; huit caps pour chacune des deux unités ; l'unité B dans les neuf cases autour de A. Total : 5 × 8 × 9 × 5 × 8 = **14 400 paires**, chacune créée par `BattleRules.Create`.
- **Oracles indépendants :** chaque décision est comparée à O2 `ClipRelation` ; O1 `AlignedFrameRelation` est comparé à O2 sur les 7 200 paires où il s'applique. Les sommets viennent de `ExactOracles.FootprintVertices`, jamais de `Footprint` ni de `ConvexPolygon`.
- **Résultat :** 3 456 chevauchements, 208 contacts, 10 736 séparations, **0 désaccord**. Les 208 contacts sont tous entre deux emprises orientées N, E, S ou W (lemme L).
- **Durée :** 2,0 à 2,6 s (4 cœurs, rapport de l'auteur des tests).

### 6.2 Parités (C7)

- **Carte :** la validation contre la carte refuse exactement quand `MovementModel.CreateState` refuse, avec le code de la cause. Configurations de MEC-0003 T12, T13, T14, T19, T24 à T28 ; toutes les cases de chaque carte et de sa bordure ; les 8 orientations ; corps morts et inconscients, conscientes debout et couchées ; plus 14 points d'ancrage de MEC-0003 dans les trois postures.
- **Récupération :** formules identiques à `TurnRules.EndTurn` sur 72 profils, `int.MaxValue` compris, à l'entrée Joueur et à l'entrée Hostile.

### 6.3 Cas limites et non-fuite

- **Contact et chevauchement de 1 mm :** deux emprises orientées N dans des cases intérieures voisines est-ouest ; 1 500 + 1 500 mm (contact exact) admis ; 1 502 + 1 500 mm (chevauchement de 1 mm) refusé.
- **Couché orienté NE contre un mur :** admis jusqu'à 227 mm d'épaisseur, refusé à 228 mm, seuil exact 1 500 − 900√2 ≈ 227,21 mm. Un mur standard de 100 mm ne le touche pas.
- **1Q-A10.3 :** deux batailles identiques pour le Joueur, sauf une Hostile cachée apte ou inapte. Par l'accès interne, les motifs diffèrent (B-3, A-10.3) ; par réflexion, le relevé complet de la surface publique observable par le Joueur est identique ; le message est exact ; l'événement visible de suspension n'a pas de motif.
- **Unités cachées :** une unité cachée reçoit à la sélection la même réponse qu'une unité inexistante ; le relevé public du Joueur est identique avec ou sans unités cachées, même quand celles-ci changent la façon dont la phase Neutre se termine.

### 6.4 Correspondance avec les critères du §8 (C4)

Les 56 identifiants du §8 sont tous présents dans un nom de test ou un commentaire (contrôle par `grep`). Correspondance principale :

| Critères | Test |
|---|---|
| TJ-01, 02, 08, 09, 10, 21 ; T1K-73 | `TJ01_TJ02_TJ08_TJ09_TJ10_TJ21_T1K73_…` |
| TJ-03, 04 ; T1K-55 | `TJ03_TJ04_T1K55_…` |
| TJ-05 ; T1K-59, 99 | `TJ05_T1K59_T1K99_…` |
| TJ-06 ; T1K-36, 60 | `TJ06_T1K36_T1K60_…` |
| TJ-15, 27 ; T1K-82 | `TJ15_TJ27_T1K82_…` |
| TJ-17 ; T1K-85 | `A106_EachSetupErrorCode_…` (31 cas) |
| TJ-18 | `TJ18_SameInputsGiveTheSameResults` |
| TJ-19 ; T1K-54, 91, 99 | `TJ19_T1K54_T1K91_T1K99_…` |
| TJ-22 ; T1K-84, 95 | `B5_…_TJ22_T1K84_T1K95_…` |
| TJ-24 | `TJ24_NoHumanCommandCanTargetAnAutomaticPhase` |
| TJ-28 ; T1K-75 | `TJ28_T1K75_…` |
| T1K-29, 76, 97 | `T1K29_T1K76_T1K97_…`, `T1K76_…` |
| T1K-31, 32, 33 | `T1K31_T1K32_T1K33_…` |
| T1K-34, 83 | `A106_…` (8 cas de ressources), `T1K34_T1K83_…` |
| T1K-43, 44, 81 | `T1K43_T1K44_T1K81_…` |
| T1K-46, 47 | `BattleRelationsTests` |
| T1K-49, 53, 70, 71 | `T1K70_…_T1K71_…`, `T1K49_T1K53_…`, test d'oracle |
| T1K-56, 57, 87 | `C7_RecoveryFormulaMatchesTurnRulesEndTurn_…` |
| T1K-61, 62 | `M6C02_T1K61_T1K62_…` |
| T1K-78, 98 | `T1K78_T1K98_…` |
| T1K-100 | `T1K100_…`, `T1K100B_M6C16_…`, `M6C16_HiddenUnit…` |
| INV-3, INV-8 | `BattleSurfaceTests` (réflexion) |
| INV-5, INV-6 | `INV5_…`, `INV6_CT11_…` (quatre permutations) |

### 6.5 Essais de mutation

Hors exigence du mandat, l'auteur des tests a injecté 16 défauts, un par un, dans une **copie** de `src/` et `tests/` hors dépôt ; les 16 ont été détectés par les tests d'acceptation (le dépôt n'a pas été touché). L'un d'eux, l'inversion des phases Hostile et Neutre, fait boucler le moteur muté et n'est détecté que par non-terminaison. *Exécuté par l'auteur des tests, non ré-exécuté par le coordinateur.*

## 7. Données de la scène

Les données du §3.6 du mandat sont reprises **sans correction** (`BattleScenarios.cs`). La bataille principale et ses variantes 6 et 7 sont créées sans erreur ; la variante 6 se suspend avec le motif interne B-3, la variante 7 avec A-10.3, toutes deux au tour 1, avec le même message (tests .NET). L'unité cachée **H2 est en (6,1)**. Emprises lues en largeur × profondeur × hauteur (Q1.6). Relations : « non décidée » pour chaque paire.

Le détail des unités, des commandes et des dix étapes de validation manuelle figure dans `src/Bastion.Client.Godot/README.md`, section « Scène de bataille ».

## 8. Relecture indépendante

Relecture par un agent distinct du producteur, de l'auteur des tests et du coordinateur, sans outil d'édition. Rapport versionné : `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION-RELECTURE.md` (SHA-256 `150844f7bd84c9a39c84fe9820bbb133b4120c35451d50c8b588c711dd75728f`). Son corps est la première relecture, telle que remise ; la relecture ciblée des corrections y figure en annexe, telle que remise, et le coordinateur n'y a ajouté que le titre de l'annexe et une note d'introduction. Le relecteur a relancé lui-même les huit commandes du C1 (toutes réussies), remesuré la base sur un clone de `7ddab28` et injecté 17 défauts dans un clone jetable : 15 détectés, dont les 3 du client ; les 2 autres relèvent de la limite N-2.

**Avis : favorable sous réserve des corrections MI-1 à MI-3.** Aucun constat majeur.

| Constat | Objet | Traitement |
|---|---|---|
| MI-1 | étape 5 de la validation manuelle du README du client : après T, le journal annonce la fin de la phase Joueur, alors que T produit 11 événements visibles et que le panneau n'en garde que 10 | **corrigé par le producteur** : l'étape 5 liste les onze événements produits par T, indique que la fin de la phase Joueur sort du journal de dix lignes, et donne les dix lignes affichées ; aucun code modifié |
| MI-2 | §15 du mandat v1.2 : renvoi aux étapes du livrable 4 du LOT-1P, dont l'étape 7 attend « aucun camp apte » (contraire à 1Q-A10.3) et l'étape 5 les récupérations Hostile (contraire au §3.4) | **corrigé par le coordinateur** : le §15 renvoie aux dix étapes du README du client et précise les deux étapes mises en conformité ; liste des changements (§0) et historique (§17) complétés ; empreinte SHA-256 du mandat recalculée dans l'index (`6f104064…3316`, au lieu de `b694ad80…8366` relevée par le relecteur) |
| MI-3 | les 8 tests de développement doublent chacun un test d'acceptation (§9, proportionnalité) | **corrigé** : le producteur a vérifié chaque assertion. Six tests étaient entièrement couverts et sont retirés. Deux ne l'étaient pas : ils sont seuls à vérifier les textes exacts et l'ordre des événements visibles du Joueur, à l'entrée en phase et après T, sur lesquels reposent les étapes 2 et 5 du README ; ces textes sont des choix du producteur, que le mandat ne fixe pas. Décision du coordinateur : les conserver comme tests de développement. Leur copie locale des données de la scène est remplacée par `BattleTestData.MainBattle()` (identique, hors libellés de relation sans effet sur les assertions) : deux copies restent, celle du client et celle des tests. Le fichier passe de 263 à 71 lignes |
| N-1 | `ViewOf(Hostile)` et `ViewOf(Neutral)` publics (§3.4) : la non-fuite repose aussi sur le client | constaté conforme : la scène n'appelle que `ViewOf(Side.Player)` et `EventsVisibleTo(Side.Player)` ; le contrôle fumée lit les autres vues dans des conditions booléennes seulement ; consigné au §11 |
| N-2 | le contrôle INV-8 par réflexion ne couvre ni les membres statiques, ni `ToString`, ni les méthodes à plusieurs paramètres ; deux sabotages de ce type passent | consigné au §11 comme limite ; aucune fuite n'existe aujourd'hui (lecture de tous les membres publics par le relecteur) |
| N-3 | écarts E1 à E7 | justifiés, sans effet de bord ; E1 lève même une incohérence du §5 avec INV-8 |
| N-4 | titres « variante 6 » et « variante 7 » | consigné au §4 |
| N-5 | registre : trois citations écourtées sans « […] » ; « Q10 » sans le préfixe « 1P- » dans la section 10 de MEC-0005 | **corrigé par le coordinateur** : « […] » ajouté aux citations de 1Q-T1, 1Q-T2 et 1Q-QF1 (section 12 de MEC-0006) et à celle de 1Q-T2 du §0 du mandat ; « R5 et 1P-Q10 » |
| N-6 | types arithmétiques `Vec`, `Rational`, `Surd` et `StaticRelation` employés avec la classe 1 | conformes à AN-2 : types de MEC-0003, nécessaires à la formule du §3.1 |
| N-7 | le journal du contrôle fumée et le README nomment les motifs internes | textes destinés aux développeurs et au propriétaire ; rien n'est affiché au Joueur |
| N-8 | motifs des variantes vérifiés en .NET sur une copie des données de la scène | le projet de tests ne référence pas le client (§9) ; le contrôle fumée vérifie les conditions des motifs sur les données du client |

**Relecture ciblée des corrections**, par un second agent relecteur sans outil d'édition, versionnée en annexe du rapport de relecture :
- MI-1, MI-2, MI-3 et N-5 sont **levés** ;
- la ligne de traçabilité est de nouveau acceptée par le script du dépôt (code 0), et les témoins négatifs sont refusés (code 1) ;
- l'empreinte du mandat dans l'index est exacte.

Elle relève de nouveaux constats :

| Constat | Objet | Traitement |
|---|---|---|
| NC-1 (mineur) | deux assertions des six tests retirés n'étaient vérifiées par aucun autre test, ce que montrent deux sabotages : une unité inapte d'un autre camp (H4) doit être refusée `NotOwnUnit` et non `UnitNotFit` ; un libellé de relation blanc doit être refusé comme un libellé vide | **corrigé par le producteur.** Un test de développement court rétablit ces deux assertions, qui sont des choix du producteur non tranchés par le mandat. Le coordinateur a refait les deux sabotages sur une copie jetable : chacun fait échouer le nouveau test, et le premier fait aussi échouer `TJ06_…`. La copie restaurée est identique au dépôt |
| NC-2 (note) | le §15 ne cite que les étapes 5 et 7 ; le README diffère aussi du livrable 4 à l'étape 2 (format du panneau) et à l'étape 6 (titre de variante) | aucune correction : ce sont des différences de présentation, et le README fait référence |
| NC-3 (note) | le brouillon du rapport et le premier rapport de relecture citaient l'ancienne empreinte du mandat | brouillon corrigé ; le premier rapport de relecture est versionné tel quel, et son annexe porte l'empreinte exacte |
| NC-4 (note) | le mandat v1.2 a été modifié après la première relecture, sous le même numéro | il n'avait jamais été commité ; la modification est tracée au §0 et au §17 du mandat, et ici |
| NC-5 (note) | le §4 n'autorise sous `docs/reviews/` que deux fichiers | la relecture ciblée est versionnée en annexe de `…-RELECTURE.md` |

## 9. Critères d'acceptation (§10 du mandat)

| Critère | État | Preuve |
|---|---|---|
| C1 — Commandes | exécuté et réussi | §5.2 : neuf commandes, toutes de code 0 |
| C2 — Diff | exécuté et réussi | §5.3 ; diff du commit dans le compte rendu de fin de lot |
| C3 — Surface | exécuté et réussi | `INV3_…` et `INV8_…` par réflexion ; écarts E1 à E7 au §4 |
| C4 — Comportements | exécuté et réussi | §6.4 : les 56 identifiants du §8 sont présents dans des tests réussis |
| C5 — Exactitude | exécuté et réussi | §5.3 |
| C6 — Oracles | exécuté et réussi | §6.1 : 14 400 paires, 0 désaccord, 2,0 à 2,6 s |
| C7 — Parités | exécuté et réussi | §6.2 |
| C8 — Non-régression | exécuté et réussi | §5.2 : 144 tests anciens réussis, 75 hooks, 120 lignes de contrôle fumée identiques |
| C9 — Client | inspecté seulement | lecture du client par le relecteur (N-1) : seuls des types publics sont appelés, et aucune règle |
| C10 — Traçabilité | exécuté et réussi en local | script accepté sur le registre modifié (code 0) ; contrôle sur la PR dans le compte rendu de fin de lot (§10) |
| C11 — CI | non vérifié dans ce rapport | état réel dans le compte rendu de fin de lot (§10) |
| C12 — Relecture | exécuté et réussi | favorable sous réserve ; toutes les réserves sont levées et NC-1 est corrigé (§8) |
| C13 — Rapport | exécuté et réussi | le présent rapport et `…-RELECTURE.md` |

## 10. CI

Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot adressé au propriétaire. Ce compte rendu donne aussi le contrôle de la ligne de traçabilité sur la description réelle de la PR (étape « Traçabilité simulation (PR) » de la CI) et le diff du commit. Localement, le script de traçabilité du dépôt accepte la ligne du §14 sur le registre modifié (code 0), contrôle fait par les deux relecteurs dans des clones jetables.

## 11. Points non vérifiés, limites

- **Non vérifié :**
  - essai de la scène sur un écran réel, avec un clavier et une souris physiques, sous macOS ou Windows : les touches sont simulées par le contrôle fumée (positions AZERTY « ( », « - », « è ») ; la touche 6 d'un AZERTY de Mac (« § ») n'est pas essayée ;
  - ouverture de la scène dans l'éditeur Godot : l'import headless réussit, l'éditeur n'a pas été ouvert ;
  - observations manuelles du propriétaire (§15 du mandat) : aucune à ce jour.
- **Inspecté seulement :**
  - réévaluation de l'aptitude à chaque entrée de phase et à chaque clôture : aucune transition d'aptitude n'existe en I1, elle n'est donc pas observable par un test ;
  - langue française des messages d'erreur : les tests vérifient qu'ils ne sont pas vides et qu'ils nomment les identifiants en cause ;
  - absence de règle dans le client (lecture de `BattleScene.cs`).
- **Limites :**
  - le contrôle de INV-8 par réflexion couvre les propriétés publiques d'instance et les méthodes publiques à un seul paramètre `Side` ; il ne couvre ni les membres statiques (hors textes relevés), ni `ToString`, ni les autres méthodes. Deux sabotages de ce type passent tous les tests : une méthode statique publique et une surcharge de `ToString` qui exposent le motif (N-2). Aucun membre actuel n'expose le motif, d'après la lecture de tous les membres publics par le relecteur ;
  - `ViewOf(Hostile)` et `ViewOf(Neutral)` sont publics, comme le veut le §3.4, et permettent à qui les appelle de déduire le motif de suspension : la non-fuite repose donc aussi sur le client, qui n'affiche que la vue du Joueur (constaté par le relecteur, N-1 : la scène n'appelle que `ViewOf(Side.Player)` et `EventsVisibleTo(Side.Player)`) ;
  - durée de `dotnet test` : 1 min 10 s à 1 min 17 s selon l'exécution, contre 1 min 12 s pour la base, remesurée à 1 min 16 s par le relecteur ; les tests de bataille s'exécutent en parallèle des longs tests existants du noyau.

## 12. Points à décider par le propriétaire

- **Fusion de la PR** : non autorisée par le mandat LOT-1Q (AN-6) ; décision distincte.
- **Essai manuel de la scène** (§15 du mandat) : instructions au §13.

Aucun point de gameplay n'est ouvert par ce lot. La tranche I2 n'est pas commencée ; elle demande un mandat distinct.

## 13. Lancer et essayer la scène Godot

Prérequis : SDK .NET 10 et Godot 4.7.2 stable **.NET** (README du client, « Prérequis »).

1. Récupérer la branche :

   ```bash
   git fetch origin claude/lot-1q-i1-bataille-phases-selection
   git checkout claude/lot-1q-i1-bataille-phases-selection
   ```

2. Compiler le client en Debug, depuis la racine du dépôt :

   ```bash
   dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
   ```

3. Lancer le prototype, `GODOT` désignant l'exécutable Godot 4.7.2 .NET :

   ```bash
   "$GODOT" --path src/Bastion.Client.Godot
   ```

   Ou ouvrir `src/Bastion.Client.Godot/project.godot` dans l'éditeur Godot, puis lancer le projet.

4. Dans le prototype, appuyer sur **5** : la scène de bataille s'ouvre.

Commandes de la scène : **clic gauche** sélectionne une unité du Joueur ; **T** termine la phase du Joueur ; **5**, **6**, **7** chargent la bataille principale et les variantes 6 et 7 ; **R** recrée le scénario courant ; **Échap** revient au prototype.

Ce qu'il faut observer, en dix étapes, est décrit dans la section « Validation manuelle proposée » du README du client. En bref : unités des trois camps avec leur emprise réelle orientée ; rien en (6,1), où se trouve H2 cachée ; P1, P2 et P3 sélectionnables, les autres refusées avec leur motif ; T fait passer au tour 2 avec les récupérations ; les variantes 6 et 7 affichent toutes deux « Bataille suspendue : aucune unité jouable. » au tour 1.

Le contrôle fumée automatique se lance ainsi (code 0 attendu) :

```bash
"$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test
```

## 14. Pièces conservées hors dépôt

Dans le dossier de travail de la session, non versionné : rapports du producteur et de l'auteur des tests, sorties brutes des commandes (base, producteur, auteur des tests, coordinateur, relecteur), captures Xvfb de la scène (16 images `bataille-NN-*.png`), copies jetables du dépôt employées pour les sabotages.
