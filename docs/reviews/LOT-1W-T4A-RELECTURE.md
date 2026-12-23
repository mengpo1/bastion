# Relecture indépendante — LOT-1W-T4a « riposte »

**Date :** 23 décembre 2026. Rapport du relecteur, distinct du développeur et de l'auteur des tests d'acceptation, reproduit tel quel ; les suites données et la contre-vérification sont ajoutées à la fin.

Diff relu : `9860c8d..121b3e8`. Relecteur distinct du développeur ; ce rapport n'accorde pas la validation finale.

## Verdict : conforme avec réserves

Aucun écart de comportement trouvé dans le moteur ni dans le client. Les réserves portent sur les tests (deux trous de couverture, sur des règles que le moteur applique correctement) et sur deux points mineurs.

## Constats

### Bloquant
Aucun.

### Majeur
Aucun.

### Mineur
1. **Riposte au rechargement Hostile de fin d'activation non testée.** M8-C18 : « chaque rechargement accepté ». Le code est juste (`HostileController.cs`, bloc « Fin d'activation », appel à `Answered`), mais le supprimer (mutation M13) laisse verts les 128 tests `Riposte*` et les 461 tests `Battle.Combat*`. `Soldiers_AnswerAHostileReload` ne couvre que le chargeur vide.
   Correction : ajouter le cas `H1(Direction.E, tu: 27, loaded: 5)`, attendu `R:P1>H1`, 15 TU restantes. Sonde exécutée : passe sur le moteur, échoue sous M13.
2. **Condition 1 (vue directe) non isolée par ses propres tests.** `Condition1_OnlyTheReactorsOwnSightAllowsARiposte` et `Condition1_ContactIsNotSight` tournent le dos du réacteur : la condition « sans rotation » suffit à l'écarter. Sans le contrôle de vue (M01), tous les tests `Condition1_*` restent verts ; seul `OrdinaryShotsAtZeroPercent_AreKept` échoue, dont ce n'est pas l'objet. La section 17 demande chaque condition isolée.
   Correction : réacteur H2 orienté vers P1, à 15 cases (au-delà des 12 de vue, dans la portée de 24), P1 connu par la vue de H1 sans TU ; attendu : aucune riposte. Sonde exécutée : tir instantané planifiable (45 %, sans rotation), aucune riposte ; échoue sous M01.
3. **Couverture perdue dans un test existant.** `CombatHostileAcceptanceTests.Reload_WhenEmpty_AndAtTheEndOfTheActivation`, cas « a » : la suite tir, rechargement, tir dans une même activation n'est plus vérifiée. La perte vient de la réserve (24 + 12 + 24 TU ne laissent rien sur 60) ; elle est partiellement compensée par « a, vide au départ ».
   Correction facultative : un cas avec un profil d'au moins 75 TU.
4. **Référence de règle erronée.** `CombatScenarioTests.cs`, commentaire de `Table.Walk` : l'interruption par riposte est M8-C20, pas M8-C21. Le même commentaire ne dit pas que `Walk` et `Posture` rétablissent le flux de tirages d'avant l'ordre ; le dire.

## Conformité, point par point

| Règle | Résultat | Preuve |
|---|---|---|
| Déclencheurs (M8-C18) | conforme : pas, posture, tir, rechargement, une fois chacun | `BattleWalk.cs:201`, `BattleActions.cs:314`, `CombatCommands.cs:61` et `:95`, `HostileController.cs` (`Answered`) |
| Exclusions | conforme : rotation, refus, fin de phase, riposte | mêmes lignes ; `Riposte.Resolve` ne s'appelle pas lui-même |
| Pas de découverte, dernier pas compris | conforme | `BattleWalk.cs:201` |
| Six conditions, 0 % exclu | conforme | `Riposte.cs`, `CanRiposte` |
| Initiative après débit, produits croisés en `long` | conforme | `Riposte.cs`, `TuShare` |
| Ordre, une riposte par réacteur, nouveau contrôle, arrêt à la mort ou à l'issue | conforme | `Riposte.cs`, `Resolve` |
| Interruption de marche (M8-C20) | conforme | `BattleWalk.cs:237` |
| Révélation (M8-C21) | conforme | `CombatState.Reveal` |
| Réserve, visé puis instantané, rotation comprise, chargeur vide (M8-C22, arbitrages du mandat) | conforme ; l'Hostile entrant sous 15 TU ne peut que recharger un chargeur vide | `HostileController.cs`, `KeepsReserve`, `ChooseTarget` |
| Non-fuite | conforme : `Chance` et `HitPointsAfter` nuls quand ils révéleraient l'ennemi ; pendant une relecture, ni mort, ni riposte, ni issue annoncées avant leur pas | `Riposte.cs`, `CombatResults.cs` (`ShotReport`), `BattleScene.cs` (`ShownStatus`, `WalkReplay`) |
| Ordre de restitution | conforme, tirs et ripostes entrelacés | `HostileController.Answered`, `BattleScene.EndPlayerPhase` |
| M8-C23 | conforme à la lecture : entrées inchangées ; marcheur mort désélectionné avant l'exécution de la touche | `BattleScene._Input`, `RecordWalk` |
| Périmètre | aucune fonctionnalité exclue ; harnais, `CLAUDE.md`, `docs/gameplay`, `docs/decisions`, `docs/references` non modifiés | `git diff --stat` vide sur ces chemins |

Simplicité : un seul fichier nouveau dans le moteur (105 lignes), qui réutilise la planification et la résolution existantes. Atomicité : état immuable, ripostes résolues dans la commande.

Performance (Release, machine partagée, moyenne de 10 appels) : P4 se lève, 3,8 ms ; P4 tire, 2,6 ms ; phase Hostile, 2,6 ms ; un pas de P3, 276 ms, contre 335 ms pour le seul aperçu de la même marche, donc un coût de planification et non de riposte.

## Tests existants modifiés par `121b3e8`

| Fichier | Appréciation |
|---|---|
| `CombatHostileAcceptanceTests` | TU des Hostiles relevées de 15, soldats sans TU pour isoler le tir Hostile : propos gardé. Tir à 0 % : le rechargement final n'y a plus lieu, le cas « d » le couvre. Voir constat 3. |
| `CombatMemoryMessage…`, `CombatPerception…`, `CombatPhaseMemory…`, `CombatShortRange…` | seules les données changent (TU, chargeur vide) ; assertions identiques ou recalculées ; non affaiblis |
| `CombatScenarioTests` | attendus précisés (liste exacte des tirs et ripostes) ; le test du muret est renommé, car H1 riposte désormais à la sortie du couvert : justifié |
| `CombatScenario.cs` | commentaires seulement |

Contrôle fumée du client : les assertions modifiées sont plus strictes (suite exacte des marques, couleurs comprises).

## Mutations du moteur

Une à la fois, contre `Riposte*`, puis `Battle.Combat*` si la première suite reste verte.

| Mutation | Résultat |
|---|---|
| M01 vue directe non exigée | tuée, 2 échecs, par un test étranger à la règle (constat 2) |
| M02 égalité défavorable au réacteur | tuée (4) |
| M03 ripostes à 0 % admises | tuée (1) |
| M04 ordre canonique seul | tuée (5) |
| M05 TU absolues au lieu de la part | tuée (2) |
| M06 part en flottants | tuée (1) |
| M07 dernier pas de découverte exposé | tuée (2) |
| M08 marche non interrompue | tuée (6) |
| M09 révélation prolongée d'un tour | tuée (1) |
| M10 rechargement partiel sans réserve | tuée (30) |
| M11 réserve strictement supérieure à 15 | tuée (13) |
| M12 rotation hors du coût comparé à la réserve | tuée (2) |
| **M13 rechargement Hostile final sans riposte** | **survit** (constat 1) |
| M14 rechargement à vide sans riposte | tuée (7) |
| M15 chance ennemie restituée | tuée (4) |
| M16 points de vie ennemis restitués | tuée (5) |
| M17 rotation volontaire déclenchante | tuée (2) |
| M18 nouveau contrôle réduit à l'acteur conscient | survit ; jugée équivalente : en T4a, une riposte ne change que son auteur et l'acteur |
| M19 perte de vue par riposte non restituée | tuée (1) |
| M20 rotation du réacteur admise | survit ; jugée équivalente tant que la vue directe est exigée, puisqu'elle place un point visé dans le champ |
| M21 chargeur vide soumis à la réserve | tuée (13) |

## Vérifications exécutées

| Commande ou sonde | Résultat |
|---|---|
| `dotnet build -c Release` (projet de tests) | 0 avertissement, 0 erreur |
| `dotnet test -c Release --filter FullyQualifiedName~Riposte` | 128 réussis, 0 échec |
| `dotnet test -c Release --filter FullyQualifiedName~Battle.Combat` | 461 réussis, 0 échec |
| `dotnet format --verify-no-changes` | code 0 |
| Sondes des constats 1 et 2 | réussies, code 0 ; chacune échoue sous sa mutation |
| Sonde : 25 parties pseudo-aléatoires du scénario de combat, 194 ripostes, 362 pas | code 0 : une riposte au plus par réacteur et par ordre, réacteurs dans la vue du Joueur, aucune chance ennemie, arrêt au pas concerné ; seule unité inconnue nommée : la cible de l'ordre même du testeur, refusé « cible inconnue » |

## Limites

- Suite complète, essai du client et harnais non exécutés (consigne) : le client est relu, non observé.
- Codes de sortie de la compilation et des deux premières suites non relevés (sortie filtrée) ; leur bilan affiché fait foi.
- Équivalence de M18 et M20 établie par raisonnement, non démontrée.
- Le panneau de débogage donne, pour la vue consultée d'un autre camp, l'état final pendant une relecture. Comportement antérieur, documenté au README du client.
- `docs/mandates/README.md` renvoie à `docs/reviews/LOT-1W-T4A-EXECUTION.md`, absent de `121b3e8` ; ce rapport et le guide de réception, exigés par le mandat, restent à livrer et n'ont pas été relus.

## Suites données (développeur)

| Constat | Suite |
|---|---|
| 1 | cas ajoutés : `Soldiers_AnswerAHostileReload_AtTheEndOfItsActivation` (27 TU, et jumeau à 26 TU) |
| 2 | cas ajoutés : `Condition1_APlannableShotIsNotEnough_WithoutTheReactorsOwnSight` (vue ordinaire, et jumeau à vue longue) |
| 3 | cas « a, 75 TU » ajouté : tir, rechargement, tir, 15 TU restantes |
| 4 | commentaires corrigés |

## Contre-vérification

Commit relu : `bb45526`, après la relecture de `9860c8d..121b3e8`. Le contre-vérificateur est distinct du développeur ; il n'accorde pas la validation finale.

### Verdict : conforme avec réserves, documentaires seulement

Les quatre constats sont corrigés. Aucun nouvel écart n'a été trouvé dans le moteur. Le guide donne les bons chiffres, messages et ordres pour R1 à R9, mais une explication de R2 est fausse et deux généralités de sa section 2 sont inexactes.

### Constats de la première relecture

| Constat | État | Preuve |
|---|---|---|
| 1. Rechargement Hostile final | corrigé | `Soldiers_AnswerAHostileReload_AtTheEndOfItsActivation` (27 TU) échoue sous M13, seul échec sur 132 ; réussit sans elle. Le jumeau à 26 TU ne recharge pas. |
| 2. Vue directe isolée | corrigé | `Condition1_APlannableShotIsNotEnough_WithoutTheReactorsOwnSight(false)` échoue sous M01 ; réussit sans elle. Le jumeau à vue longue riposte. |
| 3. Tir, rechargement, tir | corrigé | cas « a, 75 TU » : deux tirs, 9 cartouches, 15 TU ; réussi |
| 4. Référence de règle | corrigé | M8-C20 citée ; rétablissement du flux de tirages indiqué pour `Walk` et `Posture` |

`git diff 121b3e8..bb45526` ne touche que quatre fichiers de tests, le guide et quatre captures. Rien sous `src/`, ni dans le harnais, `CLAUDE.md` ou les registres.

### Nouveaux constats (guide de réception)

**Bloquant, majeur** : aucun.

**Mineur**

1. **R2, étape 2 : cause fausse.** « La ferme et la clôture le cachent à H3 » est inexact sur deux points.
   - La clôture n'y est pour rien : sans elle, l'exposition reste 0/18 ; sans la ferme, elle passe à 12/18.
   - P3 n'est pas caché : en (4,5), H3 le **voit** encore (un point visé suffit), mais n'a aucune ligne de tir.

   Correction proposée : « sans riposte : H3 le voit encore, mais la ferme lui ôte toute ligne de tir (exposition nulle) ».
2. **Section 2, « connaissance » dite encore valable.** Une riposte révèle son auteur (M8-C21), ce qui change des attendus de T1 et de T1b. Exemple rejoué en R1, étape 3 : après **G**, le message « H4 perdu de vue — mémorisé » attendu par T1b (S3, étape 5) n'apparaît plus ; H4 reste connu par « tir » et mémoire. Correction proposée : retirer « connaissance » de la liste, ou préciser « sauf la source « tir » qu'ajoute une riposte ».
3. **Section 2, initiative attribuée au « camp ».** M8-C20 compare la part de TU de chaque réacteur à celle de l'acteur, unité par unité. R4, étape 2 le montre : H4 riposte, H3 non. Correction proposée : « Un ennemi ne riposte que si sa part de TU restante est au moins égale à celle du soldat qui agit. »

### Situations rejouées

| Réf. | Chiffres, messages, ordre | Explications |
|---|---|---|
| R1 | exacts | exactes : après **G**, aucun Hostile ne voit P4 |
| R2 | exacts | **fausse** à l'étape 2 (constat 1) |
| R3 | exacts | exactes : 45/60 contre 52/60 ; P3 ne voit personne |
| R4 | exacts | exacte : H3 à 45/60 n'a plus l'initiative, H4 à 60/60 l'a |
| R5 | exacts | sans objet |
| R6 | exacts | exacte : 18 TU contre 36, puis 21 |
| R7 | exacts | sans objet |
| R8 | exacts, y compris 21 points de vie perdus jusqu'au muret | exacte : pas de découverte |
| R9 | exacts | exacte : pas de découverte |

Autres généralités de la section 2 : exactes (déclencheurs, exclusions, arrêt de la marche, égalité au réacteur, visé puis instantané à 60 TU, S5 et N1 exposés). Titre de la phase Hostile de R1 : conforme au code du client.

### Lecture critique du moteur

`Riposte.cs`, `HostileController.cs` et `BattleWalk.cs`, avec leurs appelants : aucun défaut trouvé. Points examinés :

- mort du marcheur, au dernier pas compris ;
- pas refusé après des pas acceptés ;
- ennemi revu alors qu'il était en mémoire : ce n'est pas une découverte, la riposte est permise ;
- issue atteinte avant ou pendant les ripostes ;
- Hostile tué par une riposte avant son rechargement final ;
- échéance d'une révélation renouvelée ;
- exception levée si une riposte contrôlée était refusée : aucun chemin trouvé.

### Commandes et résultats

| Commande | Résultat |
|---|---|
| `dotnet build` du projet de tests, Release | 0 avertissement, 0 erreur |
| `dotnet test`, filtre `Riposte`, `CombatHostileAcceptance`, `CombatScenarioTests` | 179 réussis, code 0 |
| même commande, filtre `Riposte`, sous M13 | 1 échec sur 132, code 1 |
| même commande, filtre `Riposte`, sous M01 | 3 échecs sur 132, code 1 : le nouveau test et deux cas de `OrdinaryShotsAtZeroPercent_AreKept` |
| sonde R1 à R9 (graine par défaut) | code 0, sorties comparées au guide |
| sonde R2 sur cartes sans ferme, puis sans clôture | exécutée, résultats au constat 1 |
| `dotnet format --verify-no-changes` | code 0 |

### Limites

- Suite complète, harnais et client non exécutés. Pour R8, l'effet de **C** et d'**Échap** pendant la relecture est contrôlé par la suite d'ordres du moteur, pas dans le client.
- « Chance ennemie jamais affichée » : vérifié sur les lignes du moteur, et sur les captures 2 et 4 seulement ; captures 1 et 3 non examinées.
- Le rapport `LOT-1W-T4A-EXECUTION.md`, exigé par le mandat, est absent de `bb45526` ; il n'a pas été relu.
- Sondes et mutations faites dans une copie de travail séparée, supprimée ensuite ; dépôt principal non modifié.

**Suites (développeur)** : les trois inexactitudes du guide sont corrigées selon les textes proposés. Le rapport de lot a été écrit ensuite.
