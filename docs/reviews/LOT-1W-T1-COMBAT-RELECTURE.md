# LOT-1W — Rapport de relecture indépendante (combat de T1, `MEC-0008`)

- **Relecteur** : agent distinct du développeur du moteur, de l'auteur des tests d'acceptation et du producteur du client. Je n'ai écrit aucune partie du lot relu.
- **Date** : 14 décembre 2026.
- **Objet** : branche `lot1w/review`, commit `dc1e46effee4913cd260471eff43105b5fb98ab2`, comparé à `main` = `6fd9e6816822e68f1de1313bfe622119dbd80455` (`git diff 6fd9e68..dc1e46e`).
  - Volume : 15 commits, 45 fichiers, 8 406 insertions, 83 suppressions.
  - Attention particulière au dernier commit, `dc1e46e` : le contrôleur Hostile poursuit après un tir refusé et recharge en fin d'activation.
- **Référentiel** :
  - le mandat LOT-1W v1.0 et son complément (transcriptions de `docs/mandates/`) ;
  - `CLAUDE.md` ;
  - la fiche `MEC-0008` du registre : CB1 à CB8, M8-C01 à M8-C14, M8-Q1 à M8-Q3, R1 à R10, M8-I01 à M8-I05 ;
  - les règles de `MEC-0006` et `MEC-0007` qu'elle cite ou annote : M6-C08, M6-C12, M6-C13, M7-C02 à M7-C09 ;
  - les notes d'interprétation du développeur, prises comme des hypothèses à éprouver et non comme des preuves.
- **Statut** : ce document rend des constats ; il ne vaut pas validation, qui appartient au propriétaire. La relecture n'a modifié ni le code, ni les tests, ni les registres : son seul apport au dépôt est ce rapport.
- **États** : **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]**. Pour un sabotage, l'échec des tests est le résultat attendu : c'est la détection.

## 0. Synthèse

- **Verdict : conforme avec réserves.**
- **Constats** : aucun bloquant, un majeur, trois mineurs, des remarques.
- **Le majeur (M-1)**, que `dc1e46e` réduit sans le lever :
  - le contrôleur Hostile écarte pour toute l'activation une cible dont un tir a été refusé par le contrôle réel ;
  - or la révélation du bloqueur caché peut rendre cette cible de nouveau valable sur la connaissance du camp, par l'autre sens de rotation (départage de M8-C06) ;
  - le Hostile y renonce, contrairement à M8-C10 : « il continue tant qu'il a une cible et les TU d'un tir » ;
  - l'exclusion n'est pas nécessaire contre les boucles ;
  - le défaut est latent dans le scénario livré, dont les Hostiles sont debout, mais le moteur l'atteint avec un Hostile couché.
- **Conformes sur les points examinés** :
  - le périmètre de T1 seul ;
  - la géométrie des 18 points et la rotation nécessaire ;
  - l'arithmétique exacte, à arrondi unique ;
  - l'atomicité des refus et de la rotation de tir (complément) ;
  - le hasard reproductible ;
  - M8-C14, branchée sur les pas, les rotations, les postures et les morts, sans effet hors combat ;
  - la non-fuite : aperçus, refus, messages, restitution, IA, vues et client ;
  - l'issue ;
  - la jouabilité du scénario, et le contrôle fumée sur le commit relu ;
  - le harnais et les registres, intacts.
- **Contrôles principaux** (détails au §2) :

  | Contrôle | Résultat | Code de sortie |
  |---|---|---|
  | `dotnet build Bastion.slnx -c Debug` | 0 avertissement, 0 erreur | 0 |
  | `dotnet test Bastion.slnx -c Debug --no-build --filter "FullyQualifiedName~Combat"` | 313 réussis sur 313 | 0 |
  | Contrôle fumée Godot sous Xvfb, sur une copie identique au commit relu | `SMOKE : RÉUSSITE` : 483 contrôles, 788 captures | 0 |
  | Diff du harnais et des registres | vide | 0 |
  | Sabotages | 17 exécutions : 12 détectés, 5 survivants, tous expliqués | — |

## 1. Méthode

1. **Lectures** :
   - `CLAUDE.md`, le mandat en entier et son complément ;
   - la fiche `MEC-0008` (registre, lignes 1362 à 1611) et les règles qu'elle cite ;
   - les notes du développeur ;
   - le diff complet :
     - moteur : `src/Bastion.Simulation/Battle/Combat/` et les fichiers de bataille modifiés ;
     - tests : `Combat*.cs` et `BattlePhaseTests.cs` ;
     - client : `BattleScene.cs`, `BattleBoard.cs`, `BattleScenarios.cs`, `CombatScenario.cs`, `README.md`, et le contrôle fumée dans le diff.
2. **Contrôles dans le worktree relu**, en lecture seule : compilation, puis tests filtrés « Combat ». La suite complète n'a pas été lancée : la machine est partagée, et le coordinateur la lance.
3. **Copie jetable hors dépôt** (`/tmp/review-sabotage`) :
   - identique au commit relu : `diff -rq` ne trouve qu'un écart, le fichier de sondes ajouté ;
   - son fichier `.git` a été retiré, pour ne jamais toucher l'index du worktree.
4. **Sondes** : quatre sondes jetables (`ReviewProbes.cs`), dans la copie seulement (§2.4).
5. **Sabotages** :
   - un défaut est appliqué par remplacement exact, après vérification que la chaîne est unique ;
   - puis compilation, tests filtrés « Combat » et restauration.
6. **Client**, dans la copie : compilation du projet Godot, puis contrôle fumée avec captures sous Xvfb.
7. **Incident de méthode, corrigé** :
   - un premier passage des sondes et du contrôle fumée s'est fait sur une bibliothèque restée sabotée (S11) : le fichier restauré avait une date antérieure à la compilation, qui n'a donc pas été refaite ;
   - ce passage est écarté ;
   - les résultats rapportés viennent d'un second passage, après recompilation forcée (`touch` de toutes les sources) ;
   - l'incident n'affecte pas les sabotages : chacun modifiait un fichier, ce qui recompilait le projet entier.

## 2. Contrôles exécutés

### 2.1 Dépôt (worktree relu)

| Commande | Résultat | Code | État |
|---|---|---|---|
| `dotnet build Bastion.slnx -c Debug` | 0 avertissement, 0 erreur | 0 | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet test Bastion.slnx -c Debug --no-build --filter "FullyQualifiedName~Combat"` | 313 réussis, 0 échec | 0 | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet test Bastion.slnx -c Debug --no-build --filter "FullyQualifiedName~BattlePhaseTests.T1K78_T1K98"` (seul test antérieur modifié) | 1 réussi, 0 échec | 0 | [EXÉCUTÉ ET RÉUSSI] |
| `git diff --stat 6fd9e68..dc1e46e -- .claude scripts .github CLAUDE.md docs/gameplay docs/decisions docs/references` | vide | 0 | [EXÉCUTÉ ET RÉUSSI] |
| `sha256sum` des deux transcriptions du mandat | identiques aux empreintes de `docs/mandates/README.md` | 0 | [EXÉCUTÉ ET RÉUSSI] |

Non lancés par la relecture, sur consigne : la suite complète, `dotnet format --verify-no-changes` et `scripts/harness/test-hooks.sh`.

### 2.2 Client (copie identique au commit relu)

| Commande | Résultat | Code | État |
|---|---|---|---|
| `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj -c Debug` | 0 avertissement, 0 erreur | 0 | [EXÉCUTÉ ET RÉUSSI] |
| `timeout 600 xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" --path src/Bastion.Client.Godot -- --smoke-test --capture=/tmp/review-captures` | `SMOKE : RÉUSSITE` ; 483 contrôles et 788 captures, aucune ligne d'échec ; contrôles du combat en 5,9 s | 0 | [EXÉCUTÉ ET RÉUSSI] |

Le contrôle fumée vérifie notamment la non-fuite au chargement, après un tir et après la phase Hostile (4 unités adverses inconnues, aucune nommée, aucune donnée de combat adverse). Il vérifie aussi la source « tir » et les deux issues.

### 2.3 Sabotages (copie jetable, tests filtrés « Combat », 313 tests)

| Id | Défaut introduit | Échecs | Détection, ou explication |
|---|---|---|---|
| S1 | `roll <= chance` devient `roll < chance` | 9 | `DisplayedChance_IsTheResolvedChance`, `HundredChance_…` |
| S2 | points transversaux à ±L/4 au lieu de ±L/3 | 26 | `ExposurePoints_…`, `EngineExposure_MatchesTheOracle_AcrossTheFarm` |
| S3 | un tirage consommé par un refus | 18 | `EveryShotRefusal_IsAtomic…`, `PreviewsAndRefusals_DoNotAdvance…`, `HiddenBlocker_…` |
| S4 | cartouche non consommée par un tir manqué | 21 | `Rounds_AreSpentOnHitAndMiss_…`, `Hostiles_ShootAtZeroPercent_ObservedBehaviour`, `Reload_WhenEmpty_…` |
| S5 | planification : contrôle « cible connue » levé pour un tireur Hostile | 0 | survivant, neutralisé par la deuxième barrière (ci-dessous) |
| S5b | contrôleur : candidats lus dans la vue du Joueur | 0 | survivant, neutralisé par la première barrière (ci-dessous) |
| S5bc | S5 et S5b ensemble : IA omnisciente | 16 | `Twins_TheHostileControllerIgnoresAnUnknownPlayerUnit`, R1, R2, tests du scénario |
| S5c | sens de rotation choisi sur l'état réel | 3 | `HiddenBlocker_RefusesTheShot_…` et deux tests du contrôleur |
| S6 | révélation du tireur maintenue après un pas | 5 | R2, R7, `Road_P2_…` |
| S7a | pas de réévaluation de la perception à la mort | 1 | `ADeadObserver_StopsInformingItsSide`, seul |
| S7b | pas d'issue après une mort | 5 | `Victory_WhenNoHostileIsFit_…`, `Defeat_WhenNoPlayerUnitIsFit_…`, bataille complète du scénario |
| S8 | pas d'expiration de la révélation en fin de phase | 7 | R1, R4, R5, R6, R7, R9 |
| S9 | pas d'expiration M8-C14 à la rotation de tir | 3 | deux tests d'atomicité de la restitution, `M8C14_…` |
| S10 | double arrondi | 2 | `PartialExposure_ScalesTheChance_WithASingleRounding`, `ExactChance_AgreesWithTheOracle_…` |
| S11 | suppression de `refused.Add(target)` | 0 | survivant : aucun test ne fixe l'exclusion (M-1) |
| S12 | rencontres de la rotation de tir ignorées | 0 | survivant : trou de test (m-3) |
| S13 | rencontrées omises des disparitions | 0 | survivant : trou de test (m-3) |

S5 et S5b survivent par construction. Deux barrières indépendantes empêchent l'omniscience :

- première barrière : le contrôleur ne lit que la vue Hostile ;
- deuxième barrière : la planification refuse une cible inconnue du camp du tireur, avec la même réponse qu'une unité inexistante.

Chaque barrière neutralise à elle seule le sabotage de l'autre. Ensemble (S5bc), elles font échouer 16 tests, dont le test jumeau de non-fuite.

### 2.4 Sondes (copie jetable, `ReviewProbes`, 4 réussies, code 0)

1. **Sonde 1** : égalité de sens et bloqueur caché (M-1). Elle a aussi été rejouée sous S11.
2. **Sonde 2** : rotation connue bloquée ; `PreviewShot` comparé à `ShotResult.Preview` (m-1).
3. **Sonde 3** : persistance d'une révélation par obstruction au camp Hostile (§5).
4. **Sonde 4** : bornes de chance avec les paramètres expérimentaux (§5) :
   - Dextérité 6, tir visé, 18/18 : 99 % ;
   - Hostile (Dextérité 2, Perception 3) à 25 cases : 22 % visé, 7 % instantané, 1 % instantané à 3/18.

Le §5 complète ces bornes par un calcul indépendant de la formule exacte, fait hors du moteur, sur la carte de la ferme.

## 3. Constats

### 3.1 Bloquants

Aucun.

### 3.2 Majeurs

#### M-1 — Le contrôleur Hostile abandonne une cible encore valable après un refus réel

- **Où** :
  - `src/Bastion.Simulation/Battle/Combat/HostileController.cs:49` : l'ensemble `refused` ;
  - `:72-73` : `refused.Add(target); continue;` ;
  - `:108` : l'exclusion dans `ChooseTarget` ;
  - commentaires de doctrine `:15-18` et `:100`.
- **Règles** :
  - M8-C10 :
    - « il continue tant qu'il a une cible et les TU d'un tir » ;
    - la cible est « une unité du Joueur consciente, connue de son camp, qu'il peut viser », retenue par la meilleure chance, puis la plus proche, puis l'ordre canonique ;
  - M8-C06 : à égalité, le sens horaire « s'il est libre sur la vue du camp, sinon l'antihoraire » ;
  - mandat §14 : « Appliquer la doctrine M8-C10 », et « Éviter techniquement toute boucle sur une action refusée » ;
  - `CLAUDE.md` §3 : aucune modification de mécanique, même présentée comme une simplification.
- **Constat** :
  - Un refus réel ne vient que d'une unité cachée sur le volume balayé, qui est alors révélée au camp Hostile par obstruction (`ShotResolution.cs:56-71`).
  - La connaissance du camp a donc changé. Une nouvelle planification sur la même cible peut retenir l'autre sens, désormais seul libre sur la vue, et rendre un tir valable.
  - L'ensemble `refused` interdit cette replanification jusqu'à la fin de l'activation. Le Hostile tire alors sur une cible moins bonne, ou ne tire pas du tout.
  - Le « choix technique contre les boucles » modifie ainsi la doctrine dans ce cas.
- **Historique** : avant `dc1e46e`, tout refus terminait l'activation, sans rechargement de fin. `dc1e46e` poursuit avec les autres cibles et recharge en fin d'activation, mais garde l'exclusion de la cible refusée.
- **Cas reproductible** (sonde 1, [EXÉCUTÉ ET RÉUSSI]) :
  - carte ouverte de 14 × 9 cases ;
  - P1 en (0,4), déclaré au camp Hostile ;
  - N1, civil, en (5,3), inconnu du camp Hostile ;
  - H1 couché, tête en (5,4), face à l'est, avec 60 TU et un chargeur de 10 ;
  - tirages imposés : 100, 100 ; puis `BattleRules.EndPlayerPhase`.
- **Résultats** :

  | Étape | Résultat |
  |---|---|
  | Planification initiale | 3 huitièmes en sens horaire vers SW : égalité, et le sens horaire est libre sur la vue ; le corps de H1 balaie le nord, où se trouve N1 |
  | Phase Hostile, au commit relu | aucun tir ; N1 connu du camp Hostile par « Obstruction » ; H1 face à l'est, avec 60 TU |
  | Replanification sur l'état révélé | aucun refus, `KnownBlocked` faux, 3 huitièmes en sens antihoraire vers NW |
  | Même sonde sous S11 (exclusion supprimée) | H1 pivote vers NW et tire deux fois sur P1, comme le veut M8-C10 ; il termine avec 9 TU |

- **L'exclusion n'est pas nécessaire contre les boucles** :
  - le sens retenu est libre sur la vue ;
  - la vue et l'état réel emploient les mêmes prédicats : `RotationIsFree` pour la carte, `RotationOverlaps` pour les unités (`BattleActions.cs:196-215`) ;
  - les plans `KnownBlocked` sont écartés par le contrôleur (`HostileController.cs:117`) ;
  - tout refus réel révèle donc au moins une unité jusque-là inconnue du camp ;
  - une révélation par obstruction ne cesse qu'au pas de son révélateur (`BattleWalk.cs:171`), et un Hostile ne marche pas en T1 ;
  - le nombre de refus réels par activation est donc borné par le nombre d'unités ;
  - sous S11, les 313 tests passent et aucun ne boucle, y compris celui où un tirage de plus lèverait une exception.
- **Couverture** : aucun test ne distingue les deux lectures.
  - Le test `ARefusedShot_DoesNotEndTheActivation_TheRevealedTargetIsShot` affirme que H1 « ne retente jamais P1 ».
  - Mais dans sa position, l'orientation finale vers P1 place les pieds de H1 sur la case de P3, désormais connu : la rotation y est connue bloquée sur la vue.
  - P1 y est donc écarté par la planification, avec ou sans exclusion.
- **Portée** :
  - scénario livré : les Hostiles sont debout. Un volume debout ou à genou de 600 × 600 mm pivote dans un cercle de rayon ≈ 424 mm, intérieur à sa case de 1 500 mm, et ne peut pas être bloqué. En T1, un Hostile ne change pas de posture. Le défaut y est latent ;
  - moteur : le défaut apparaît dès qu'un scénario de combat place un Hostile couché, comme le font déjà les tests d'acceptation, et T2 en hériterait.
- **Correction suggérée** (simple, au choix du développeur) :
  - (a) n'écarter la cible que si le refus n'a rien révélé, c'est-à-dire si la connaissance du camp est inchangée : la garde mécanique contre les boucles est conservée, sans effet sur la doctrine ;
  - (b) ou supprimer l'ensemble et garder une borne défensive explicite : au plus autant de refus que d'unités, au-delà une exception d'invariant ;
  - dans les deux cas :
    - ajouter un test d'acceptation sur le cas de la sonde ; attendu : rotation antihoraire vers NW, deux tirs visés sur P1, N1 révélé, aucun tirage avant le premier tir accepté ;
    - mettre à jour les commentaires `HostileController.cs:15-18` et `:100`, et celui du test existant.

### 3.3 Mineurs

#### m-1 — `ShotResult.Preview` contredit l'aperçu quand la rotation est connue bloquée

- **Où** :
  - `src/Bastion.Simulation/Battle/Combat/CombatCommands.cs:46-47` : `Shoot` construit l'aperçu du résultat avec `resolution.Planned.Refusal` ;
  - à comparer avec `CombatCommands.cs:25`, où `Preview` convertit `KnownBlocked` en `Blocked` ;
  - documentation de `CombatResults.cs:186` : « mêmes valeurs que l'aperçu ».
- **Règles** : mandat §9, « L'aperçu et le tir utilisent la même planification sur la connaissance autorisée » ; contrat documenté de l'API.
- **Cas** (sonde 2, [EXÉCUTÉ ET RÉUSSI]) : carte de 14 × 8 cases, bloc en (4,4) ; P1 couché en (5,4), face au nord ; H1 déclaré au Joueur, en (12,6).
  - `PreviewShot` : `Blocked`, `Valid` faux.
  - `OrderShot` : `ShotRefusal` vaut `Blocked`, et le message est juste : « refusé : la rotation nécessaire au tir est bloquée ; aucun coût. ».
  - Mais `result.Preview.ShotRefusal` vaut `None`, `result.Preview.Valid` est vrai, et `result.Preview.Message` vaut « Tir de P1 sur H1 (…) ; TU restantes 34. ».
- **Impact** :
  - nul dans le client actuel, qui affiche `result.Message` ;
  - en revanche, l'API publique se contredit pour tout consommateur futur.
- **Correction suggérée** : employer dans `Shoot` la même conversion que dans `Preview`, ou une construction commune ; ajouter l'assertion au test du cas connu bloqué.

#### m-2 — Les captures fournies ne montrent pas le scénario du commit relu

- **Où** : `/tmp/captures-combat/bataille-7xx-combat-*.png`, hors dépôt.
  - Elles ont été produites entre 16:17 et 16:22:11, avant les commits du client, datés de 16:22:21.
- **Constat** : elles montrent le placement initial du scénario, et non celui du commit relu.

  | | Placement initial (`6c71489`) | Placement du commit relu (`93c59a1`) |
  |---|---|---|
  | H2 | à genou en (13,1), vue au départ | debout en (15,10) |
  | Ennemis connus au départ | « H2 (vue), H3 (vue) » | « H3 (vue) » |

- **Règle** : `CLAUDE.md` §6 : une réussite s'appuie sur des commandes réellement exécutées, sur l'objet annoncé.
- **Vérification** :
  - le contrôle fumée relancé sur une copie identique au commit relu réussit ;
  - ses captures montrent le bon placement (`/tmp/review-captures/bataille-724-combat-touche-a.png`, `-731-`, `-735-`, `-743-`).
- **Correction suggérée** : ne joindre au rapport de lot ou à la PR que des captures régénérées depuis le commit final, et nommer ce commit.

#### m-3 — Les rencontres de la rotation de tir ne sont pas testées

- **Où** :
  - `ShotResolution.cs:73-76` : rencontres de la rotation de tir d'une unité du Joueur ;
  - `CombatCommands.cs:56` et `:60` : les unités rencontrées puis inconnues après l'ordre entrent dans `Disappeared`.
- **Règles** : M7-C04, annotée par `MEC-0008` (la rotation nécessaire au tir « suit la présente règle », dont la restitution des rencontres) ; M6-C13 ; S12.
- **Constat** :
  - S12 (rencontres ignorées) et S13 (rencontrées omises des disparitions) survivent, 313 tests sur 313 ;
  - le seul test qui lit `ShotResult.Encountered` affirme qu'il est vide (`CombatPerceptionAcceptanceTests.cs:650`).
- **Correction suggérée** : un test d'acceptation avec un tireur du Joueur couché dont la rotation de tir touche :
  - une unité cachée, sans la chevaucher ;
  - ou un corps caché, qu'elle touche ou recouvre.
  - Attendu : l'unité figure dans `Encountered`, avec la source « rencontre ». Elle figure dans `Disappeared` si elle n'est plus connue après l'ordre. Le message porte la ligne « rencontrée (rotation) ».

### 3.4 Remarques

1. **Interprétations du développeur signalées par l'auteur des tests, examinées et jugées conformes** :
   - points transversaux à ±L/3 : choix délégué par le mandat (§8 : « Le placement transversal exact relève du choix technique autorisé dans M8-C04 ») ; c'est le milieu de trois bandes égales, comme les hauteurs sont les milieux de six tranches. Il est justifié dans `Exposure.cs:23` et vérifié par l'oracle (S2 : 26 échecs) ;
   - exposition mesurée depuis l'œil à l'orientation finale : c'est la lecture juste, puisque le tir suit la rotation. Pour le profil d'infanterie, l'œil coïncide avec le pivot dans les trois postures, si bien que le résultat est le même ;
   - 100 % inaccessible avec les tables expérimentales : la chance maximale est de 84 + 15 = 99 % (Dextérité 6, tir visé, à portée efficace, 18/18). Le cas de 100 % est testé avec des tables configurées (`HundredChance_IsNotCappedAt95_AndTheWorstRollHits`), ce qui respecte « Aucune modification des paramètres expérimentaux » ;
   - persistance d'une révélation par obstruction dont le révélateur est mort : lecture littérale de M6-C12 (c), qui la fait cesser au seul pas du révélateur, et de M7-C09 annotée, dont la mort ne fait cesser que la vue et le contact (§4 et §5).
2. **Choix du mode par l'IA** : le contrôleur compare des chances de modes éventuellement différents. Pour chaque cible, il prend le tir visé si les TU le permettent, rotation comprise, sinon l'instantané. C'est une lecture raisonnable de M8-C10.
3. **Couverture mince** : la réévaluation de la perception à la mort (S7a) n'est détectée que par un seul test.
4. **Robustesse des tables configurables** :
   - `HitChance.Chance` emploie une arithmétique contrôlée (`HitChance.cs:47-58`) ;
   - la validation n'impose que des valeurs positives ou nulles (`BattleValidation.cs:482-483`) ;
   - une pente absurde, au-delà d'environ 6,7 millions de demi-points par case, ferait lever `OverflowException` à l'aperçu au lieu d'un refus à la création ;
   - ce cas est inaccessible avec les paramètres de T1.
5. **Marques de tir superposées** (capture 735) : plusieurs tirs sur la même cible superposent leurs marques ; seuls les textes sont empilés, et la lecture reste possible. La présentation relève du propriétaire.
6. **Taille des fichiers du client** : `BattleScene.cs` compte 2 298 lignes (+587), `BattleSmokeTest.cs` 7 816 (+517) et `BattleBoard.cs` 2 061 (+182). Cette tendance est antérieure au lot, qui n'en demandait pas la refonte. Le module de combat du moteur reste compact : environ 1 570 lignes en 13 fichiers.
7. **Tests modifiés** :
   - dans `BattlePhaseTests.T1K78_T1K98_…`, seul test antérieur au lot à changer, l'énumération des statuts gagne `Ended`, et deux assertions s'ajoutent (`IsCombat` faux, `Outcome` nul). L'intention, « ni issue ni reprise hors combat », est conservée et précisée : la modification est légitime ;
   - le test d'acceptation `EndOfActivationReload_AlsoFollowsARefusedShot` a été adapté par le coordinateur dans `dc1e46e` : un civil remplace P3 comme bloqueur caché. L'adaptation est tracée dans son commentaire, et son intention (le rechargement de fin d'activation suit un tir refusé) est conservée.
8. **Démonstration de la bataille complète** : elle impose ses tirages. Avec la graine réelle, seule la première phase passive est démontrée (au plus deux tirs de H3, sur P3). L'équilibre réel relève de l'essai du propriétaire.

## 4. Points à soumettre au propriétaire

Aucun ne demande de modifier une règle ; ils éclairent les comportements du §5.

1. **Révélations par obstruction et mort du révélateur** :
   - M8-C08 et M7-C09 annotée disent qu'« un guetteur tué cesse aussitôt d'informer son camp » ;
   - le moteur ne l'applique qu'à la vue et au contact, selon leur lettre ;
   - une révélation par obstruction survit donc à la mort de son révélateur.
   - Le propriétaire dira si cette lecture lui convient. Elle restera sans enjeu en T1, mais deviendra sensible en T2 (§5).
2. **Aucun tir n'est certain en T1** : la chance plafonne à 99 % avec les paramètres expérimentaux, que le mandat interdit de modifier.

## 5. Comportements à observer (mandat §19)

### Tirs Hostiles à 0 %

- **Dans le scénario livré, aucun tir Hostile n'est à 0 %** :
  - données : Hostiles de Dextérité 2 et de Perception 3 ; carte de la ferme de 16 × 12 cases, soit au plus 18,6 cases entre deux centres ;
  - minimum d'un tir accepté, par un calcul indépendant de la formule exacte : 1 % en tir instantané, avec une exposition de 1/18, au coin opposé ;
  - en tir visé, le minimum est de 2 % ;
  - avec 60 TU, un Hostile tire presque toujours en visé : deux tirs coûtent 48 TU.
- **Le moteur produit des tirs à 0 %** avec d'autres caractéristiques ou distances :
  - `Hostiles_ShootAtZeroPercent_ObservedBehaviour` : un Hostile de Dextérité 1 et de Perception 1, à 25 cases, tire deux fois en visé à 0 %, consomme deux cartouches, puis recharge en fin d'activation ;
  - `ZeroChance_IsNotARefusal_AndNeverHits` : le même cas pour un tireur du Joueur, en instantané.
- **Tirs à très faible chance** : des tirs de 1 à 5 % sur une cible à peine exposée restent possibles. Ils consomment cartouches et TU. La doctrine ne les écarte pas (mandat §14).

### Persistance des révélations par obstruction

- **Sonde 3** :
  - P3, inconnu du camp Hostile, bloque la rotation de tir de H1, couché, et lui est révélé par obstruction ;
  - H1 tire deux fois sur P3 ;
  - P3 marche ensuite de 5 pas jusqu'en (1,9), hors de la vue de tout Hostile ;
  - il reste connu du camp Hostile par la seule source « Obstruction » ;
  - à la phase Hostile suivante, H1 pivote et tire de nouveau deux fois sur lui.
- **Durée** :
  - un Hostile ne marchant pas en T1, une telle révélation dure toute la bataille ;
  - elle survit aussi à la mort du révélateur : `Casualties` ne touche pas aux obstructions.
  - Il en résulte un suivi automatique, par l'IA, d'un soldat qui a un jour bloqué une rotation Hostile.
- **Atteignabilité** :
  - dans le scénario livré, le camp Hostile ne peut acquérir aucune connaissance par obstruction : ses rotations debout ne sont jamais bloquées, et il ne marche ni ne change de posture ;
  - le camp du Joueur, lui, peut en acquérir par un pas, une rotation ou une posture bloqués par un Hostile caché. Elle dure jusqu'au pas du révélateur, et indéfiniment s'il meurt. Les Hostiles étant immobiles en T1, elle reste exacte ;
  - la question deviendra sensible en T2, avec des unités mobiles des deux côtés.

## 6. Suites données (ajout du coordinateur, hors relecture)

Section ajoutée après la relecture par le coordinateur du lot ; elle ne fait pas partie des constats du relecteur et n'en vaut pas confirmation.

- **M-1** : corrigé au commit `d161994`. L'ensemble des cibles refusées est supprimé. Après un tir refusé par le contrôle réel, si le refus a révélé une unité au camp Hostile, la décision est reprise sur cette connaissance accrue ; sinon les tirs s'arrêtent. Le nombre de refus d'une activation reste borné par le nombre d'unités. Nouveau test d'acceptation sur le cas du relecteur : `CombatHostileAcceptanceTests.ARefusedShot_TheSameTargetIsRetriedInTheOtherSenseOnceTheBlockerIsRevealed` (rotation antihoraire vers NO, deux tirs visés sur P1, N1 révélé, 9 TU, deux tirages). Commentaire du test `ARefusedShot_DoesNotEndTheActivation_TheRevealedTargetIsShot` mis à jour.
- **m-1** : corrigé au même commit. L'aperçu rendu avec l'ordre convertit la rotation connue bloquée en refus `Blocked`, comme `PreviewShot`. Test : `CombatOrderAcceptanceTests.KnownBlockedRotation_ThePreviewOfTheOrderMatchesThePreview`.
- **m-2** : captures régénérées depuis le commit final pour le rapport de lot.
- **m-3** : tests ajoutés au même commit : `CombatOrderAcceptanceTests.EncounterDuringTheShotRotation_IsRestitutedOverTheWholeOrder` (corps rencontré puis quitté : disparition restituée ; corps rencontré et toujours au contact : connu par contact, sans disparition).
- Les deux comportements à observer (§5) sont signalés au propriétaire sans modification des règles.
