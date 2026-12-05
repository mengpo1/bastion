# Bastion — LOT-1R : tranche I2 de MEC-0006 — déplacements multi-unités

**Date :** 1er décembre 2026.

**Mandat :**
- mandat LOT-1R, `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-transcription.md` : message du propriétaire du 1er décembre 2026 à 19:40:24 UTC ;
- addendum n° 1, `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-ADDENDUM-1-transcription.md` : direction visuelle et ergonomique dans la continuité de Kowlting, message de 19:42:15 UTC.

**Branche :** `claude/lot-1r-i2-deplacements-multi-unites`, créée depuis `origin/main` = `9d02c8ae674991df98867412ac48ec4660fb17d4`, qui est la fusion de la PR nº 38.

**Relecture indépendante :** `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES-RELECTURE.md`.

**Suite (5 décembre 2026) :** le propriétaire a validé les essais d'I2 et du correctif graphique, et tranché M2 (option B). Voir `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md`. Le présent rapport est conservé tel qu'il a été publié.

Quatre états sont distingués et jamais mélangés : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Résumé

La tranche I2 de MEC-0006 est implémentée : **marche multi-unités, occupants connus**. Le propriétaire peut, dans Godot :
- sélectionner librement plusieurs soldats et les faire marcher en alternance ;
- voir la zone atteignable de chacun ;
- contourner des obstacles et des unités conscientes ;
- traverser des corps ;
- gérer les TU et l'énergie de chaque soldat ;
- enchaîner les tours.

**Simulation** (`src/Bastion.Simulation/Battle/`, et `Movement/MovementModel.cs` par la voie (b)) :
- zone atteignable calculée sur la vue du Joueur (M6-C09, M6-I09) ;
- ordre de marche : chemin planifié puis exécuté pas à pas sur l'état réel, passages diagonaux figés, sans recalcul silencieux (M6-C10) ;
- pas refusé atomique et sans débit ;
- coûts calculés par le moteur, à partir du barème de MEC-0003 ;
- volumes réels des unités conscientes, par le noyau exact (classes 1 à 3) ; contact admis ; corps traversables (ARB-B) ;
- refus de marche pour une posture non debout, sans redressement automatique ;
- parité A-3 avec MEC-0003 pour une unité seule (M6-C11) ;
- garde d'incrément : un scénario doté d'un barème doit déclarer connues toutes les unités non-Joueur ; les scénarios d'I1, sans barème, gardent leurs unités cachées.

**Client Godot :**
- nouvelle **bataille de marche** (touche 8 de la scène de bataille) ;
- zone verte, marche en un clic, trace rose du chemin exécuté, refus affichés, TU et énergie, tour et phase ;
- palette et repères de Kowlting (addendum) ;
- anciens scénarios 5, 6 et 7 inchangés dans leur comportement.

**Exclus**, conformément au §12 du mandat : I3, révélations, changements de posture, combat, IA, radio, perception visuelle, étages, transition isométrique.

**Résultats sur l'état livré** (§8.2) :
- les neuf commandes du contrôle final rendent le code 0 ;
- la suite .NET compte **329 tests réussis** sur 329, contre 232 à la base, pour **11 s ajoutées** environ ;
- le harnais compte **75 tests**, sans échec ;
- le contrôle fumée compte **185 lignes « SMOKE OK »** : les 153 de la base, identiques, puis 32 lignes de la bataille de marche ;
- les tests d'acceptation ne montrent aucun désaccord avec MEC-0003 ni avec les oracles O3, O5 et O7, et les sabotages de l'auteur des tests (26) et du relecteur (7) détectent tous les défauts introduits.

La relecture indépendante est **favorable sous réserve** de deux corrections mineures, toutes deux faites. La relecture ciblée des corrections est **favorable** (§9). La CI est relevée au §10.

## 2. Gouvernance

### 2.1 Autorisation et préalables

| Élément | Constat |
|---|---|
| `origin/main` | `9d02c8ae674991df98867412ac48ec4660fb17d4` après `git fetch origin main`, conforme au mandat (fusion de la PR nº 38 ; la PR nº 37 l'y précède, `9016b888…`) |
| Autorisation | mandat LOT-1R, §1 et §13 : implémentation I2, branche, commits, push, PR brouillon ; aucune fusion, aucune modification directe de `main`, aucune suppression de branche |
| Archivage | les deux messages, transcrits mot pour mot avec un saut de ligne final ajouté, et indexés dans `docs/mandates/README.md` (SHA-256 `ac882ad6…4a26` et `91a819ea…bd89`) |
| Traçabilité | la PR porte la ligne MEC-0006 de la tranche I2, contrôlée par la CI (§10) |

### 2.2 Essais manuels de la tranche I1, déclarés par le propriétaire

Le mandat LOT-1R (§1) déclare la tranche I1 validée et ses **six essais manuels satisfaisants** :
1. affichage ;
2. sélection ;
3. fin de tour ;
4. suspensions ;
5. réinitialisation ;
6. ergonomie générale.

Ce sont des **déclarations du propriétaire**, distinctes des contrôles automatisés et non reproduites de façon indépendante. Le message ne précise ni le système, ni le commit essayé, ni les périphériques. Elles sont aussi consignées dans le README du client.

### 2.3 Séparation des responsabilités

| Rôle | Qui | Ce qu'il a fait |
|---|---|---|
| Coordinateur | session principale | préalables, branche, archivage du mandat, relevés de base, relevé des conventions de Kowlting, cadrage et arbitrages, délégations, contrôles finaux, rapport, commit, push, PR, CI |
| Producteur | agent distinct | code de la simulation et du client, 5 tests de développement ; aucun commit |
| Auteur des tests d'acceptation | agent distinct du producteur | 92 cas d'acceptation, écrits depuis le mandat, MEC-0006 et le livrable 4 ; 26 sabotages dans une copie jetable ; aucun code de production modifié |
| Relecteur indépendant | agent distinct des deux précédents, sans outil d'édition | relecture, ré-exécution des contrôles, sabotages ciblés, puis relecture ciblée des corrections (rapport distinct) |
| Producteur des corrections | agent distinct du relecteur | corrections MI-1 et MI-2, dans trois fichiers du client ; aucun commit |

Avant la relecture, le code de production n'a pas été modifié après la fin du producteur. La dernière écriture sous `src/` date de 20:10:16 ; les fichiers d'acceptation ont été écrits à partir de 21:13 et seulement sous `tests/Bastion.Simulation.Tests/Battle/`. Aucun test existant n'est modifié (`git status`, `git diff`).

Après la relecture, un **producteur des corrections**, agent distinct du relecteur, a corrigé MI-1 et MI-2 dans trois fichiers du client seulement (§9.1). Le coordinateur a ajouté au README du client les essais déclarés d'I1 (§2.2). Aucun fichier de `src/Bastion.Simulation/` ni de `tests/` n'a été modifié après la relecture.

## 3. Architecture : voie (b)

**Choix :** voie (b), privilégiée par le §4 du mandat. La planification et l'exécution d'un ordre de bataille passent par le **même** `MovementModel` que MEC-0003, auquel un constructeur interne fournit les occupants connus.

**Justification :**
- la voie (a) aurait recopié dans `Battle/` la recherche de chemin, le choix des passages et l'ordre des contrôles, soit une centaine de lignes selon le livrable 4 : c'est la duplication durable que le §4 demande d'éviter ;
- la voie (b) garantit la parité A-3 par construction : même `PlanStep`, même `PathSearch`, mêmes motifs de refus ; les unités sont contrôlées aux mêmes points que les obstacles fixes.

**Modifications de `MovementModel.cs`** (+84 −12), toutes internes :
1. interface interne `IStepOccupants`, déclarée dans `Movement/` pour que `Movement/` ne dépende pas de `Battle/` ;
2. constructeur interne qui reçoit les occupants ; le constructeur public lui délègue avec `null` ;
3. deux méthodes privées `RotationIsFree` et `TranslationIsFree` : contrôle des obstacles fixes, puis, seulement s'il y a des occupants, celui des unités. Elles remplacent les quatre appels directs à la géométrie de la carte ;
4. passage imposé (A-6) : `ComputeStepPlan` reçoit un passage facultatif ; s'il est donné, seul ce passage est essayé, sans repli. Surcharges internes de `EvaluateStep` et `ExecutePath` ; les méthodes publiques leur délèguent sans passage imposé.

**`PathSearch.cs` n'est pas modifié**, bien que le mandat l'autorise : la recherche appelle déjà `PlanStep`, qui porte désormais le contrôle des unités. Rien ne change sous `Movement/Geometry/` ni sous `Turns/`.

**Contrats publics et comportement mono-unité inchangés :**
- avec le constructeur public, les occupants valent `null`, et les méthodes privées se réduisent aux appels antérieurs ;
- signatures publiques, exceptions et messages sont inchangés ;
- les 232 tests existants passent, inchangés, dont T01 à T29 et RL01/RL02 ;
- la parité A-3 est contrôlée en plus par les tests d'acceptation (§6.1).

**Interprétation retenue pour le sens de rotation :** M6-C10 et A-6 figent le **passage** d'un pas diagonal. Le sens d'une rotation est rechoisi à l'exécution, sur l'état réel, selon la règle A7 de MEC-0003 et dans l'ordre de ses contrôles. En I2, ce choix ne peut produire aucune différence : un demi-tour balaie le même disque dans les deux sens, et l'état réel et la vue du Joueur ont les mêmes occupants (garde).

Le relecteur qualifie ce choix de **conforme** : M6-C10 ne fige que le passage, et M6-C12 (b) évalue un demi-tour dans ses deux sens (A7). Il est aussi **sans effet possible**, en I2 comme en I3 : un test jetable du relecteur sur 46 080 demi-tours face à des unités ne montre aucun désaccord entre les deux sens (N-1). Le sens rapporté reste gardé par les tests : un sabotage qui l'inverse à l'exécution est détecté par 37 cas.

**Indépendance de Godot :** `Bastion.Simulation` ne référence toujours pas Godot. L'état de bataille reste distinct de `TurnState`.

## 4. Fichiers

### 4.1 Simulation

| Fichier | Nature | Lignes | Contenu |
|---|---|---|---|
| `src/Bastion.Simulation/Movement/MovementModel.cs` | M | +84 −12 | voie (b), §3 |
| `src/Bastion.Simulation/Battle/BattleWalk.cs` | A | 119 | zone et ordre de marche, refus, modèles de planification (vue du Joueur) et d'exécution (état réel) |
| `src/Bastion.Simulation/Battle/UnitFootprints.cs` | M | +136 −8 | classe interne `UnitOccupants` : classes 2 et 3 du noyau, préfiltre, mémorisations (§5) |
| `src/Bastion.Simulation/Battle/BattleResults.cs` | M | +119 | code d'erreur de la garde, trois refus, `ReachableZone`, `WalkResult` |
| `src/Bastion.Simulation/Battle/BattleRules.cs` | M | +35 −3 | `ComputeReachableZone`, `OrderWalk`, textes des refus |
| `src/Bastion.Simulation/Battle/BattleValidation.cs` | M | +37 −1 | garde d'incrément |
| `src/Bastion.Simulation/Battle/BattleScenario.cs` | M | +8 −1 | barème de marche facultatif |
| `src/Bastion.Simulation/Battle/BattleState.cs` | M | +9 −1 | barème, propriété interne |

### 4.2 Tests (ajoutés, 97 cas)

| Fichier | Lignes | Cas | Auteur |
|---|---:|---:|---|
| `BattleMovementDevelopmentTests.cs` | 197 | 5 | producteur |
| `BattleWalkTests.cs` | 810 | 23 | auteur des tests |
| `BattleWalkParityTests.cs` | 353 | 61 | auteur des tests |
| `BattleWalkOracleTests.cs` | 681 | 8 | auteur des tests |

Tous sont sous `tests/Bastion.Simulation.Tests/Battle/`. Un test paramétré compte pour chacun de ses cas. `BattleTestData.cs`, d'I1, est réutilisé sans modification.

### 4.3 Client Godot

| Fichier | Nature | Diff |
|---|---|---|
| `src/Bastion.Client.Godot/BattleScene.cs` | M | +306 −86 |
| `src/Bastion.Client.Godot/BattleScenarios.cs` | M | +71 −7 |
| `src/Bastion.Client.Godot/BattleSmokeTest.cs` | M | +273 −1 |
| `src/Bastion.Client.Godot/README.md` | M | +79 −4 : section « Bataille de marche » ; puce « Carte » (MI-1) ; essais déclarés d'I1 (§2.2) |

Aucun script ajouté, donc aucun fichier `.uid`. `Battle.tscn`, `PrototypeScene.cs`, `SmokeTest.cs`, `Main.tscn`, `project.godot` et le `.csproj` du client sont inchangés.

### 4.4 Documentation

| Fichier | Nature | Contenu |
|---|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-transcription.md` | A | mandat LOT-1R |
| `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-ADDENDUM-1-transcription.md` | A | addendum n° 1 |
| `docs/mandates/README.md` | M | +2 : deux lignes d'index |
| `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES.md` | A | le présent rapport |
| `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES-RELECTURE.md` | A | relecture indépendante |

Rien n'est modifié sous `PathSearch.cs`, `Movement/Geometry/`, `Turns/`, les tests existants, `.github/`, `scripts/harness/`, `.claude/`, `CLAUDE.md`, `docs/gameplay/`, `docs/decisions/` ni `docs/references/`. Les registres ne changent pas : aucune décision n'est inscrite par ce lot.

## 5. API publique et noyau géométrique

### 5.1 API publique

Espace de noms `Bastion.Simulation.Battle`.

- **Scénario :** `BattleScenario(…, MovementRules? MovementRules = null)`. C'est un dernier paramètre positionnel facultatif : les scénarios d'I1 compilent et se comportent comme avant. Sur `BattleState`, le barème est interne.
- **Commandes :**
  - `ReachableZone BattleRules.ComputeReachableZone(BattleState, UnitId)` ;
  - `WalkResult BattleRules.OrderWalk(BattleState, UnitId, GridPosition)`.
- **`ReachableZone`** : `Cells` en ordre canonique, `Contains`, `PathTo` (un `PlannedPath` de MEC-0003), `Refusal`, `Message`.
- **`WalkResult`** : `State`, `Order` (l'`OrderOutcome` de MEC-0003, pas à pas), `Refusal`, `Message`.
- **Ordre des refus :**
  1. `NoMovementRules`, avant tout autre contrôle : la réponse est la même pour une unité connue, cachée ou inexistante ;
  2. refus de sélection d'I1 (`CheckSelection`, inchangée) ;
  3. `NotStanding` (« posture non debout »), sans redressement ;
  4. `DestinationOutsideZone` (ordre seulement).
- **Refus et état :** tout refus rend l'état d'entrée lui-même, sans débit.
- **Nouvelles valeurs :** les valeurs de refus sont ajoutées à la fin de `BattleCommandRefusal`, et `BattleSetupErrorCode.HiddenUnitsDeferredToI3` après les codes d'I1. Les ordres canoniques d'I1 sont conservés.

**Garde d'incrément** (§5.4 du mandat) : avec un barème, chaque unité non-Joueur non déclarée connue du Joueur, corps compris, produit une erreur de création :

> Unité « H2 » (camp Hostile) non déclarée connue du Joueur dans un scénario doté d'un barème de marche : unités cachées prises en charge à la tranche I3.

Sans barème, la garde ne s'applique pas. La garde est provisoire : elle tombe avec I3.

**Non-fuite :**
- la planification ne lit que la vue du Joueur ;
- une unité cachée reçoit la même réponse qu'une unité inexistante ;
- aucun type du noyau n'apparaît dans la surface publique ;
- `BattleStatus` et les motifs de suspension sont inchangés.

### 5.2 Noyau géométrique

La levée de D5 est appliquée dans ses limites (§6 du mandat). Tous les appels sont dans `Battle/UnitFootprints.cs`, seul point d'accès au noyau :

| Fonction | Classe | Emploi |
|---|---|---|
| `Footprint`, `ConvexPolygon` | 1 | emprises exactes, déjà en I1 |
| `ContactGeometry.Classify` | 1 | validation à la création, inchangée |
| `ContactGeometry.Translate(…).Overlaps` | 2 | translation du centre de la case de départ à celui de la case d'arrivée, arrivée comprise |
| `ContactGeometry.RotationOverlaps` | 3 | rotation préparatoire, huitième par huitième |

Ni `RotationContacts`, ni aucune fonction de classe 4 ou 5. Arithmétique exacte, sans virgule flottante ni tolérance dans une décision.

**Choix de performance du producteur**, justifiés et contrôlés par les oracles (§6.2). Sans eux, une zone sur la carte de la bataille de marche prenait environ 5,5 s ; avec eux, environ 300 ms. Ce sont des mesures du producteur, par un test jetable.
1. **Préfiltre de proximité en entiers**, en demi-millimètres : il n'écarte un occupant que si les pavés englobants sont disjoints ou seulement tangents, ce qui exclut tout chevauchement intérieur. Il ne décide rien.
2. **Mémorisation** des translations par (départ, arrivée, cap), et des huitièmes de rotation par (case, cap, sens), le temps d'un calcul.
3. **Découpage d'une rotation en huitièmes**, chacun soumis à `RotationOverlaps`. La réunion est identique à l'amplitude entière (définition D-2 de la surface balayée, que `StepGeometry` applique déjà de la même façon).


## 6. Tests

### 6.1 Critères du mandat (§10)

Les 92 cas d'acceptation ont été écrits par un agent distinct du producteur, à partir du mandat, de MEC-0006, du livrable 4, de la matrice LOT-1K/04 (TJ, T1K), des contrats LOT-1L/02 (CT) et des tests de MEC-0003 et MEC-0004. Le code n'a été lu que pour l'API. Chaque identifiant figure dans un nom de test ou un commentaire (CT-13). Le relecteur a recoupé la correspondance avec les noms des méthodes.

| Critère | Couverture |
|---|---|
| CT-01, CT-11 | déterminisme, permutations, immutabilité (`M6I07_M6I06_…`) |
| CT-04 | refus typés, dans tout `BattleWalkTests` |
| CT-06 | barème sans TU nulle, coût minimal 1 TU par pas, carte jamais modifiée (`T1K92_…_T1K94_…`) |
| CT-08 | oracles (`BattleWalkOracleTests`) |
| CT-09, CT-10 | exécution sur l'état réel, ordre des contrôles, voie interne (`Behaviour8_…`, `M6C16_M6I09_…`, banc B-4 g) |
| CT-12 | parité A-3 (`BattleWalkParityTests`) |
| CT-13 | identifiants tracés dans les noms et commentaires des tests |
| Parité A-3, T01 à T29, RL01/RL02 | 28 jeux de données de MEC-0003 rejoués par la bataille avec une seule unité : zones, chemins de toutes les cases, ordres, pas isolés (sens de rotation, passage, coût), motifs de refus. T29 n'est constructible ni sur une carte (registre) ni face à une unité. |
| Oracles O3, O5, O7 | énumération calibrée, sondes serrées du préfiltre, bout en bout par l'API publique (§6.2) |
| TJ d'I2 | TJ-07, TJ-11 à TJ-14, TJ-23 ; TJ-26 pour sa partie « occupant connu », la partie « obstruction inconnue » relevant d'I3 |
| T1K d'I2 | T1K-35, 36, 38, 49 à 53, 59, 60, 63, 64, 66, 68 à 72, 86, 88, 92 à 94, 96, 99 (parties d'I2) |
| Non-régression d'I1 | les 232 tests de base, inchangés, réussis ; contrôle fumée (§8) |

**Les dix comportements du §10 :**

| N° | Comportement | Tests principaux |
|---|---|---|
| 1 | déplacement et alternance entre plusieurs soldats | `Behaviours1_2_9_…` : A, B, puis A, restes conservés |
| 2 | ressources individuelles | `Behaviours1_2_9_…` : zones calculées sur les ressources propres ; 0 d'énergie puis 0 TU, sans zone ni ordre |
| 3 | contournement des obstacles et unités conscientes | `Behaviour3_…` (Hostile apte, Neutre inapte, Joueur inapte), `Behaviour5_T1K49_…` |
| 4 | traversée des corps | `Behaviour4_…`, `Behaviours4_5_6_…`, `TJ13_…BodiesEverywhere…` (un corps sur chaque case des 28 jeux : rien ne change) |
| 5 | grandes emprises | `Behaviour5_…` (2 700 × 1 200 ; 1 500 × 1 500 équivalente à une case infranchissable) ; parités T12 à T14, T19, T25, T26, T28, RL01, RL02 |
| 6 | rotations et diagonales | `Behaviour6_…` (priorité des passages N, E, S, W ; refus si les deux passages sont gênés), parités T20 à T28, bout en bout |
| 7 | refus de posture | `Behaviour7_…` : agenouillée et couchée refusées « posture non debout », sans redressement ni débit ; leurs volumes bloquent |
| 8 | pas refusé sans consommation | `Behaviour8_…` (voie interne : pas refusé à l'exécution, pas précédents conservés), banc B-4 (g) |
| 9 | récupération et reprise | `Behaviours1_2_9_…` : fin de phase, récupération de MEC-0004, nouvelle marche |
| 10 | anciens scénarios | tests d'I1, de MEC-0003 et de MEC-0004, inchangés et réussis ; 153 premières lignes du contrôle fumée identiques à la base |

**Refus à l'exécution : impossible par l'API publique en I2**, et pas seulement non exercé. La garde place toute unité non-Joueur dans la vue du Joueur, la carte est immuable et la planification contrôle déjà les ressources : chaque pas planifié est donc accepté. L'auteur des tests l'a exercé par une voie interne. La bataille est créée sans barème avec une unité cachée, commencée, puis dotée du barème par le constructeur interne de `BattleState`. Seuls M6-C10, M6-C16 et M6-I09 y sont contrôlés, aucune règle d'I3. Trois points sont vérifiés :
- un pas refusé ne change rien et ne coûte rien, et les pas précédents gardent leurs effets ;
- le passage figé ne se replie pas sur l'autre ;
- la rotation est contrôlée avant la translation.

### 6.2 Oracles et énumérations

Les durées sont celles qu'ont relevées les tests eux-mêmes.

| Énumération | Taille | Durée |
|---|---|---:|
| Calibrée (O3, O5, O7 contre `UnitOccupants`) | 5 gabarits mobiles × 4 gabarits d'occupants × 4 orientations, l'unité mobile dans les 8 cases voisines et sur ses 8 caps : 40 960 rotations et 7 680 translations | 3,3 à 5,0 s |
| Sondes serrées du préfiltre | 5 gabarits à rayon rationnel, occupant de 2 × 2 mm au rayon balayé : 1 280 rotations, 240 translations, décidées jusqu'à la profondeur 12 | 0,5 à 0,9 s |
| Bout en bout par l'API publique | 256 configurations, dont 192 valides à la création ; 1 536 pas prévus par les oracles composés dans l'ordre des contrôles de MEC-0003 | 3,5 à 3,7 s |

Aucun désaccord entre les oracles et le moteur. Une première version brute, de 1 600 instances décidées jusqu'à la profondeur 12, a été abandonnée parce qu'elle durait 288 s ; elle ne montrait aucun désaccord non plus.

**Constat de l'auteur des tests :** T1K-68 est constructible pour un pas orthogonal. Le départ et l'arrivée sont libres, et le milieu du trajet chevauche une unité de 2 400 × 1 200 mm orientée NE. Cela ne contredit pas CT-08, qui ne déclare impossible qu'un **contact** limité au milieu, pas un chevauchement.

### 6.3 Sabotages

Tous ont été faits dans des copies jetables du dépôt, jamais dans le dépôt.

- **Auteur des tests, 26 essais.** Tous les défauts introduits sont détectés. Les deux témoins sains ne le sont pas, comme il se doit : une portée resserrée à R, qui reste correcte, et un préfiltre plus prudent. Un essai n'a pas compilé ; sa variante qui compile est détectée.
  - Le sabotage que les tests du producteur ne voyaient pas, la portée de l'unité mobile divisée par quatre, est détecté par 5 tests d'acceptation. L'auteur des tests a vérifié que les 5 tests de développement passent sous ce même sabotage.
  - Sont aussi détectés : portée des occupants, mémorisations, rotation limitée au premier huitième, contrôles d'unités omis, passage imposé ignoré, planification sur l'état réel, corps bloquants, inaptes ignorés, ressources ou orientation non reportées, posture, ordre des refus, garde.
- **Relecteur, 7 essais, tous détectés** (6 en relecture, 1 en relecture ciblée) :
  - mauvais passage figé ;
  - sens du demi-tour inversé à l'exécution ;
  - posture contrôlée avant la sélection, ce qui créerait une fuite ;
  - garde satisfaite par une déclaration faite à n'importe quel camp ;
  - pas refusé qui débite 1 TU ;
  - mémorisation des rotations sans le cap ;
  - P6 ramenée à 1 400 mm de large, ce qui laisse un jeu de 50 mm au lieu du contact (contrôle fumée, §9.1).
- **Limite :** le passage figé, le refus atomique et la garde ne sont détectés que par un seul test chacun, par la voie interne. C'est acceptable en I2, où ces refus sont inatteignables par l'API publique ; c'est à renforcer en I3 (N-4 de la relecture).

### 6.4 Durées

| Mesure | Base `9d02c8a` | Livré |
|---|---|---|
| `dotnet test` (durée vstest) | 232 tests, 1 min 9 s (coordinateur et relecteur) | 329 tests, 1 min 16 s à 1 min 23 s selon l'exécution ; 1 min 16 s au contrôle final |
| Durée ajoutée | — | **+7 à +14 s** selon l'exécution, soit environ +11 s ; la cible fixée à l'auteur des tests était de moins de 15 s |
| Calcul d'une zone, carte de la touche 8 | MEC-0003 seul : 143 ms | 228 à 303 ms (test jetable du relecteur, supprimé) |

## 7. Client Godot

### 7.1 Bataille de marche (touche 8)

Dans le prototype, la touche 5 ouvre la scène de bataille, puis la touche 8 charge la bataille de marche. Ce sont des données de test au sens d'A-10.4 :
- carte de 8 × 6 cases de 1 500 mm ;
- cases infranchissables en (3,3) et (3,4), mur standard sur l'arête est de (2,5) ;
- barème initial de MEC-0003 ;
- toutes les unités non-Joueur déclarées connues.

| Unité | Données | Essai servi |
|---|---|---|
| P1 | Joueur, apte, debout, (0,1), N, 600 × 600 mm | contourner N1 ; pas SE de (3,1) à (4,2) par le passage **S**, le passage E étant gêné par H2 (MEC-0003 seul prendrait E) |
| P2 | Joueur, apte, debout, (0,3), N | traverser le corps H3 ; contourner les cases infranchissables |
| P3 | Joueur, apte, **agenouillée**, (0,5), E | refus « posture non debout » ; sélectionnable |
| P4 | Joueur, apte, debout, (1,5), N, 24/24 TU | épuiser ses TU, finir la phase, récupérer, remarcher |
| P5, P6 | Joueur, aptes, debout, (6,2) et (7,3), N, **1 500 × 600 mm** | essai du contact (MI-2) : un pas N de P6 la fait glisser le long de P5 et la laisse côte à côte avec elle, alignée, au contact exact |
| H1 | Hostile, apte, (6,4), N, **2 700 × 1 200 mm** | grande unité : ses cases voisines (5,4) et (7,4) sont hors de toute zone |
| H2 | Hostile, apte, (5,2), **NE**, **2 700 × 600 mm** | unité orientée en diagonale : un pas diagonal voisin change de passage ou devient impossible |
| H3 | Hostile, **morte**, couchée, (1,3) | corps traversable, et case où l'on peut s'arrêter |
| N1 | Neutre, apte, (1,1), S | unité consciente à contourner |

**Écart avec le livrable 4, assumé par le coordinateur :** le livrable prévoyait de doter la bataille principale d'un barème, en déclarant H2 ou en la retirant. Les scénarios 5, 6 et 7 restent sans barème, avec H2 cachée, et une bataille de marche distincte est ajoutée. Ainsi, les scénarios validés d'I1 et leurs 153 contrôles fumée restent inchangés, comme le demande le §7 du mandat (conserver les scénarios précédents). Un clic sur une case vide y garde sa réponse d'I1. Le client le décide sur le refus `NoMovementRules` rendu par le moteur, et non par une règle propre.

**Interaction :**
- **clic gauche**, au relâchement, sur la même case qu'à l'enfoncement :
  - case verte : ordre de marche en un clic ;
  - unité connue : sélection ;
  - autre case vide : ordre que le moteur refuse, avec son motif ;
- **clic droit** : désélection, qui ne défait jamais un déplacement ;
- **survol** : contour jaune clair ;
- **T, R, 5, 6, 7, Échap** : comme en I1 ; seule la touche 8 est ajoutée.

**Affichage :**
- unité sélectionnée, avec sa case et sa face ;
- zone en vert, la même `ReachableZone` servant au dessin et à l'acceptation du clic ;
- chemin exécuté en rose, case de passage du pas diagonal comprise, avec « Chemin exécuté : SE par S » dans le panneau ;
- TU et énergie avec leurs plafonds ;
- refus du moteur dans la ligne « Dernier résultat » ;
- tour, phase et journal du Joueur, qui reçoit aussi le compte rendu de chaque marche.

Le coordinateur a examiné les captures `bataille-19` (zone de P2) et `bataille-25` (pas SE par le passage S, trace par (3,2)).

### 7.2 Conventions de Kowlting (addendum)

Les conventions ont été relevées dans le dépôt Kowlting, en lecture seule, au commit `05eed1eb`. Ont été lus le rendu (`src/rendu/plateau.lua`, `src/rendu/interface.lua`), les décisions (`docs/gouvernance/DECISIONS.md`) et la chronique, sans lancer Kowlting. L'ordre de priorité appliqué est : mandat, puis I1 validée, puis Kowlting. Le relecteur a vérifié dans Kowlting les valeurs reprises.

**Appliquées :**
- **palette :** fond sombre ; sol gris bleuté ; zone vert sourd ; cases infranchissables et murs rouge brique ; Joueur jaune ; Hostile cramoisi ; corps en dalle sombre barrée de la teinte du camp ;
- **repères :** sélection en carré filaire jaune pur ; survol en contour jaune clair ;
- **zone verte**, sans coût par case ;
- **marche en un clic**, sans confirmation ;
- **souris** (`DEC-SOURIS`) : clic gauche au relâchement, clic droit qui annule sans défaire ;
- **message unique**, remplacé par le suivant ;
- **conversion entre pixels et cases centralisée** (§7.3).

**Adaptées ou non appliquées, et pourquoi :**
- **refus visibles :** le mandat (§7) prévaut sur le clic silencieux de Kowlting ;
- **chemin exécuté visible :** demandé par le mandat. Kowlting ne montre pas le chemin du Joueur ; sa teinte rose est celle du chemin adverse de Kowlting (N-2) ;
- **Neutre en bleu azur :** Kowlting n'a pas de troisième camp ; aucune de ses marques n'emploie le bleu (N-2) ;
- **panneau de droite, compteur de tours et journal d'I1 conservés :** ils ont été validés par le propriétaire avec I1 et le mandat exige le tour. Kowlting a une bande de messages et un bandeau bas, sans compteur de tours ;
- **touches T, R et chiffres conservées :** `DEC-CLAVIER` de Kowlting réserve le clavier aux commandes de vue. R et les touches de scénario sont imposées par le §7 du mandat ; seule la touche T reste en question (§12) ;
- **vue du dessus conservée :** pas de rotation Q/E ni de touche O. Ces touches appartiennent à la vue isométrique, exclue d'I2 ;
- **emprise réelle des corps :** Kowlting réduit la leur à 0,6 case ; Bastion garde l'emprise que traite le moteur ;
- **police, modale de fin de tour, clignotement du survol et indicateur de phase adverse par étapes d'une seconde :** hors du périmètre progressif d'I2. Les phases Hostile et Neutre sont instantanées, faute d'action.

### 7.3 Préparation de la transition isométrique (§8 du mandat)

Aucune implémentation isométrique. Points d'adaptation consignés :
- **moteur :** il ne connaît que des cases (`GridPosition`) et des millimètres. Zone, chemins, passages et traces sont rendus en cases. Aucune coordonnée écran n'entre dans la simulation, et la recherche de chemin n'est pas couplée au rendu ;
- **projection :** `CellRect`, `CellCenter`, `CellAt` (réciproque exacte de `CellRect`) et `PixelsPerMillimetre`, dans `BattleScene.cs`, sont les seuls points de passage entre cases et pixels. Un client isométrique les remplacerait par la projection 2:1 et son inverse ;
- **volumes :** `DrawUnit` projette les coins de l'emprise en millimètres autour du centre de la case. En isométrie, ces coins devront passer par la même transformation que les cases, ce qu'exigent les emprises qui débordent de leur case, comme H1 et H2 ;
- **murs :** ceux de Bastion sont des **bords** de case avec une épaisseur, ceux de Kowlting des cases pleines. Le volume isométrique d'un mur de bord, et sa transparence ou sa coupe quand il masque une unité, sont à concevoir ;
- **profondeur :** les repères (sélection, survol, identifiants, face, trace) sont peints au-dessus de tout. En isométrie, ils devront être triés à la profondeur de leur unité, comme dans Kowlting ;
- **repères :** les carrés de sélection et de survol deviendraient des boîtes filaires d'une case de haut, et les étiquettes iraient au-dessus de l'unité ;
- **survol :** la case survolée est à recalculer depuis le pointeur à chaque changement de vue.

Les tactiques (cases), le physique (volumes en millimètres) et le visuel (projection) restent séparés. Aucune abstraction anticipée n'a été ajoutée.

## 8. Commandes et relevés

### 8.1 Base de référence

Mesurée sur `9d02c8a`, avant toute écriture dans `src/` ou `tests/`, par le coordinateur, puis remesurée par le relecteur dans une extraction jetable :

| Commande | Code | Relevé |
|---|---:|---|
| `dotnet build` | 0 | 0 avertissement |
| `dotnet test` | 0 | **232 réussis**, durée vstest 1 min 9 s |
| `dotnet format --verify-no-changes` | 0 | — |
| `bash scripts/harness/test-hooks.sh` | 0 | **75 tests**, 0 échec |
| client : restauration, Release, format, Debug | 0 | 0 avertissement |
| contrôle fumée headless | 0 | **153 « SMOKE OK »** |

Les trois chiffres du mandat sont confirmés sur `origin/main` : 232 tests .NET, 75 tests du harnais, 153 lignes « SMOKE OK ».

### 8.2 Validation finale du coordinateur (état livré)

Commandes lancées une à la fois, depuis la racine du dépôt, sur l'état livré, après les corrections. Les durées sont celles du mur.

| # | Commande | État | Code | Durée | Relevé |
|---|---|---|---:|---:|---|
| 1 | `dotnet build` | exécuté et réussi | 0 | 2 s | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | exécuté et réussi | 0 | 80 s | **329 réussis sur 329**, durée vstest 1 min 16 s |
| 3 | `dotnet format --verify-no-changes` | exécuté et réussi | 0 | 13 s | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | exécuté et réussi | 0 | 1 s | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet restore src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | exécuté et réussi | 0 | 1 s | — |
| 6 | `dotnet build … --no-restore --configuration Release` (client) | exécuté et réussi | 0 | 2 s | 0 avertissement |
| 7 | `dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes --no-restore` | exécuté et réussi | 0 | 8 s | aucune sortie |
| 8 | `dotnet build … --no-restore` (client, Debug) | exécuté et réussi | 0 | 1 s | 0 avertissement |
| 9 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | exécuté et réussi | 0 | 6 s | **185 « SMOKE OK »**, 0 « ÉCHEC », 0 « EXCEPTION », aucune ligne `ERROR` ni `WARNING`, « SMOKE : RÉUSSITE » |
| 10 | `diff` des 153 premières lignes « SMOKE OK » avec le relevé de base | exécuté et réussi | 0 | — | identiques |

`git status --short --ignored` est identique avant et après le contrôle fumée : Godot n'a laissé aucun fichier.

**Lignes « SMOKE OK » nouvelles : 32**, après les 153 de la base, de la ligne 154 à la ligne 185.
- **Scénarios :** création de la bataille de marche ; absence de barème dans les scénarios 5 à 7 ; touche 8 et vue.
- **Zone :** sélection et zone de P2, case du corps comprise.
- **Marches :** P2 à travers le corps puis autour des cases infranchissables ; clic droit ; P1 autour de N1, puis pas SE par le passage S près de H2.
- **Refus et interface :** refus hors zone près de H1 ; clic glissé sans effet ; survol ; refus de posture de P3.
- **Ressources et tours :** épuisement des TU de P4, fin de phase, récupération et nouvelle marche.
- **Contact :** essai du contact entre P6 et P5, avec la zone de chacune ensuite.
- **Commandes :** touches R et Échap.

Chaque attendu est le résultat du moteur sur l'état d'avant l'action, ou une valeur du mandat.

## 9. Relecture indépendante

Le rapport complet est dans `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES-RELECTURE.md`. Le relecteur est un agent distinct du producteur, de l'auteur des tests et du coordinateur, sans outil d'édition.

**Travail du relecteur :**
- il a relu tout le diff et ré-exécuté les neuf contrôles, tous réussis ;
- il a remesuré la base dans une extraction jetable ;
- il a vérifié l'archivage du mandat octet pour octet, et les valeurs reprises de Kowlting dans son dépôt ;
- il a fait 6 sabotages ciblés, tous détectés, puis un septième en relecture ciblée, et deux tests jetables : la symétrie des deux sens d'un demi-tour sur 46 080 cas, et la durée d'un calcul de zone.

**Avis :** favorable sous réserve de MI-1 et MI-2 ; rien de bloquant ni de majeur.

| Constat | Gravité | Objet | Suite |
|---|---|---|---|
| MI-1 | mineur | la puce « Carte » du README du client décrivait encore l'ancienne palette | corrigé (§9.1) |
| MI-2 | mineur | l'étape 8 du livrable 4, « deux soldats côte à côte, alignés : contact admis », n'était pas jouable dans la bataille de marche | corrigé (§9.1) |
| N-1 | note | sens d'un demi-tour rechoisi à l'exécution : **conforme**, car M6-C10 ne fige que le passage et M6-C12 (b) évalue un demi-tour dans ses deux sens. Sans effet possible, car les deux sens balaient la même surface (46 080 cas, aucun désaccord). | aucune |
| N-2 | note | teinte rose du chemin exécuté, empruntée au chemin adverse de Kowlting ; bleu azur du Neutre, absent de Kowlting | jugement à l'écran par le propriétaire (§12) |
| N-3 | note | un clic de marche déclenche deux calculs de zone, soit environ 0,5 s sur cette carte, dont la moitié vient de MEC-0003 lui-même | à surveiller pendant l'essai réel ; sans correction en I2 |
| N-4 | note | passage figé, refus atomique et garde détectés chacun par un seul test, par la voie interne | acceptable en I2 ; à renforcer en I3 |
| N-5 | note | deux tests de développement recoupent en partie des tests d'acceptation | coût négligeable ; regroupement facultatif, non fait |
| N-6 | note | le banc B-4 (g) reconstruit le moteur d'exécution ; certaines rotations au seul contact sont tranchées à la profondeur 3 | limites déclarées (§11) |
| N-7 | note | le rapport de fin de lot restait à produire | le présent rapport |
| N-8 | note | sur `DEC-CLAVIER`, seule la touche T reste en question : le §7 du mandat impose de garder R et les touches de scénario | repris au §12 |
| N-9 | note | l'absence de barème est contrôlée avant la suspension ; la réponse est la même pour les deux motifs internes, donc aucune fuite | aucune |

### 9.1 Corrections après relecture

**MI-1.** La puce « Carte » du README du client décrit maintenant ce que dessine la scène : case infranchissable en rouge brique, barrée d'une croix de la couleur du fond, et mur en trait rouge brique. Correction du producteur des corrections.

**MI-2.** Deux soldats du Joueur sont ajoutés à la bataille de marche : **P5** en (6,2) et **P6** en (7,3), de 1 500 × 600 × 1 800 mm et orientés N, comme H5 et N3 de la bataille principale.
- **L'essai :** un pas N de P6, de (7,3) à (7,2), la fait glisser le long de P5 et la laisse côte à côte avec elle, alignée, au **contact exact**. Les centres sont à 1 500 mm et les demi-largeurs valent 750 + 750 mm ; le noyau classe la paire en `Contact` (essai jetable). L'ordre est admis sans refus : un pas, 4 TU et 2 d'énergie.
- **Contrôle fumée :** il vérifie l'essai par 5 lignes nouvelles. Le contact y est contrôlé sur les champs publics de la vue, et non par une règle de la scène ; `BattleScene.cs` n'a pas changé. Un sabotage du relecteur, qui ramène P6 à 1 400 mm, fait échouer cette seule ligne.
- **Effets sur les essais existants :** chemins, passages, coûts et refus inchangés. Seuls les comptes de cases des zones de P2, P1 et P4 changent : 35, 27 et 25 cases au lieu de 37, 31 et 26.
- **Choix des cases :** le producteur des corrections a écarté les cases d'abord proposées, (6,1) et (7,2). Le moteur y admettait le contact, mais laissait ensuite chaque soldat dans une impasse.

**Relecture ciblée des corrections : favorable.** MI-1 et MI-2 sont levés.
- **Contrôles du relecteur :** client en Release, format, Debug ; contrôle fumée à 185 « SMOKE OK » ; les 153 premières lignes identiques à la base.
- **Sonde :** elle rejoue par l'API publique la séquence du contrôle fumée. Chemins, passages, sens de rotation, coûts et refus sont identiques.
- **Ajout du coordinateur :** l'ajout au README sur les essais d'I1 est jugé fidèle au mandat.
- **Nouvelles notes :**
  - **NC-1 :** l'essai du contact repose sur des soldats de 1 500 mm de large, parce que deux soldats de 600 mm dans des cases voisines ne se touchent jamais. Le coordinateur l'a dit en une demi-phrase à l'étape 10 de la procédure du README.
  - **NC-2 :** les comptes de cases de l'étape 10 supposent les étapes précédentes suivies comme écrites. Aucune correction n'est requise.

**Retour du prototype, porté à la connaissance du propriétaire sans décision requise.** Le producteur des corrections l'a constaté et le relecteur l'a reproduit.
- **Rotation au contact :** deux unités au contact exact ne peuvent plus tourner sur place, car le disque balayé par la rotation entame l'emprise voisine.
- **Rotation au bord :** une unité de 1 500 mm de large dans la colonne du bord ne tourne jamais. Le bord de la carte compte comme obstacle, et MEC-0003 seul, sans aucune unité, refuse déjà ces rotations.
- **Impasses :** selon l'orientation d'arrivée, une case peut devenir une impasse, avec une zone vide. C'est le cas de (7,0) pour P6 et de (5,1) pour P5, arrivée face W contre H2.

Ce sont des conséquences de règles adoptées : rotation préparatoire au départ, sens d'un demi-tour (A7), contact admis, volumes réels, bords de carte comme obstacles. Ce ne sont pas des défauts. Elles touchent surtout les grandes emprises, et méritent d'être observées lors de l'essai réel (§9 de `CLAUDE.md` : évaluer les mécaniques dans leur contexte global).

## 10. CI

Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot adressé au propriétaire. Ce compte rendu donne aussi le résultat de l'étape « Traçabilité simulation (PR) » de la CI sur la description réelle de la PR.

## 11. Points non vérifiés, limites

- **Non vérifié :**
  - essai sur un écran réel, avec une souris et un clavier physiques, sous Linux, macOS ou Windows : clics, survol et touches sont simulés par le contrôle fumée ;
  - commandes de lancement sous macOS ;
  - touche 8 sur un clavier AZERTY de Mac ;
  - ressenti du délai d'environ 0,5 s après un clic de marche, dans une vraie fenêtre ;
  - comportement de l'exécution quand l'état réel diffère de la vue, au-delà de la voie interne testée : cela relève d'I3.
- **Inspecté seulement :**
  - absence de règle dans le client (lecture de `BattleScene.cs` par le producteur et le relecteur) ;
  - points d'adaptation isométrique (§7.3).
- **Limites :**
  - **refus à l'exécution :** il n'est atteignable que par la voie interne en I2. Les tests qui l'emploient, comme le banc B-4 (g), dépendent de constructeurs internes ; une refactorisation interne les ferait échouer à la compilation ;
  - **banc B-4 (g) :** il reconstruit le moteur d'exécution comme `BattleWalk` le construit, de même que la comparaison des motifs de refus de pas. Un changement de cette construction leur échapperait ; les autres tests de parité passent par l'API publique ;
  - **rotations au seul contact :** 480 rotations de l'énumération calibrée et 40 pas du bout en bout ne sont tranchés qu'à la profondeur 3. Un chevauchement plus fin, admis à tort, n'y serait pas vu ; les sondes serrées tranchent jusqu'à la profondeur 12 ;
  - **mode commun :** `Surd`, `Rational` et `Vec` sont partagés entre le noyau et les oracles. C'est documenté, et contrôlé par un test existant, `KernelBoundaryTests` ;
  - **préfiltre :** il est sûr mais pas serré (marge a + b − R). Une réduction de portée comprise entre R − 2 mm et R n'est pas garantie détectée pour les gabarits ordinaires ; une portée d'au moins R reste correcte.

## 12. Points à décider par le propriétaire

1. **Touche T et `DEC-CLAVIER` de Kowlting.** Dans Kowlting, le clavier est réservé aux commandes de vue. Bastion garde T pour terminer la phase du Joueur, comme en I1, où le propriétaire l'a validée. R et les touches de scénario sont imposées par le §7 du mandat. Faut-il, plus tard, déplacer la fin de phase vers un bouton ou un autre geste ?
2. **Teintes.** Le rose du chemin exécuté est emprunté au chemin adverse de Kowlting, et le bleu azur du Neutre n'existe pas dans Kowlting. Ces teintes sont à juger à l'écran, avant qu'I3 n'ajoute des déplacements adverses.
3. **Aperçu du chemin avant l'ordre.** Kowlting n'en a pas, et le mandat demande seulement de montrer le chemin exécuté. C'est une question pour plus tard, hors I2.
4. **Bataille principale sans barème.** Les scénarios 5, 6 et 7 restent sans marche, pour préserver I1 ; la marche se joue dans la touche 8. Faut-il, plus tard, doter la bataille principale d'un barème, comme le prévoyait le livrable 4 ? Cela demanderait de déclarer H2 ou de la retirer, tant que la garde d'I2 existe.
5. **Fusion de la PR :** non autorisée par le mandat ; c'est une décision distincte.

**À observer pendant l'essai, sans décision requise :** une grande unité au contact d'une autre unité, ou du bord de la carte, ne peut plus tourner sur place, et l'orientation d'arrivée peut produire une impasse (§9.1). Ce sont des conséquences des règles adoptées, visibles dans l'essai du contact.

Aucune règle de gameplay n'est modifiée par ce lot, et aucune décision n'est inscrite dans les registres. I3 n'est pas commencée ; elle demande un mandat distinct.

## 13. Essai manuel : lancement et procédure

### 13.1 Lancement

Prérequis : SDK .NET 10 et Godot 4.7.2 stable **.NET** (README du client, « Prérequis »).

**Linux.** Ce qui a été exécuté par Claude Code : la compilation, le contrôle fumée en mode headless, et le même contrôle sous affichage virtuel Xvfb avec captures. Le lancement dans une fenêtre réelle ne l'a pas été.

1. Récupérer la branche :

   ```bash
   git fetch origin claude/lot-1r-i2-deplacements-multi-unites
   ```

   ```bash
   git checkout claude/lot-1r-i2-deplacements-multi-unites
   ```

2. Compiler le client en Debug, depuis la racine du dépôt (exécuté) :

   ```bash
   dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
   ```

3. Lancer le prototype dans une fenêtre, `GODOT` désignant l'exécutable `Godot_v4.7.2-stable_mono_linux.x86_64` (non essayé sur un écran réel) :

   ```bash
   "$GODOT" --path src/Bastion.Client.Godot
   ```

4. Contrôle fumée sans affichage (exécuté, code 0) :

   ```bash
   timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test
   ```

**macOS.** Rien n'a été exécuté par Claude Code sous macOS. Avec l'application officielle `Godot_mono.app` 4.7.2 dans `/Applications` (chemin non vérifié) :

```bash
GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
```

Les étapes 1 à 3 sont ensuite les mêmes. On peut aussi ouvrir `src/Bastion.Client.Godot/project.godot` dans l'éditeur Godot, puis lancer le projet. Pour le contrôle fumée, `timeout` n'existe pas par défaut sous macOS ; `gtimeout`, du paquet `coreutils` de Homebrew, joue le même rôle (non vérifié).

### 13.2 Procédure courte

Dans le prototype, appuyer sur **5**, puis sur **8** : la bataille de marche s'ouvre au tour 1, phase Joueur.

1. **Plusieurs soldats, un corps, un obstacle.**
   - Cliquer sur **P2** : sa zone verte s'affiche, et la case du corps H3 en fait partie.
   - Cliquer sur **(2,3)** : P2 traverse le corps, la trace rose le montre, et le panneau affiche 52 / 60 TU.
   - Cliquer sur **(4,3)** : P2 contourne les cases infranchissables.
2. **Alterner et contourner une unité.**
   - Cliquer sur **P1** : la sélection passe à P1, sans coût.
   - Cliquer sur **(3,1)** : P1 contourne N1.
   - Cliquer sur **(4,2)** : pas en diagonale par le passage S, à cause du volume de H2.
3. **Refus.**
   - Cliquer sur **(5,4)**, case touchée par le volume de H1 : « destination hors de la zone atteignable », et rien ne bouge.
   - Cliquer sur **P3**, agenouillée : « posture non debout », sans redressement.
4. **Ressources et tours.**
   - Faire marcher **P4** jusqu'à ce que sa zone disparaisse : ses TU sont épuisées.
   - Appuyer sur **T** : au tour 2, ses TU sont récupérées et elle remarche.
5. **Contact.**
   - Cliquer sur **P6**, puis sur **(7,2)** : P6 se range contre P5, côte à côte et alignée, sans refus.
   - Ensuite, aucune des deux ne peut tourner sur place. P6 ne peut que monter vers le N. P5 repart vers le N et retrouve ses rotations en (6,1).
6. **Commandes générales.**
   - **Clic droit** : la sélection disparaît, les déplacements restent.
   - **R** recrée la bataille.
   - **5**, **6**, **7** et **Échap** se comportent comme en I1.

**Ergonomie à juger :**
- lisibilité de la zone verte, de la trace rose et des repères jaunes ;
- confort du clic au relâchement et du clic droit ;
- délai après un clic de marche, environ 0,5 s ;
- clarté des messages de refus ;
- teintes du chemin et du Neutre.

La section « Bataille de marche » du README du client donne la procédure détaillée et les données de chaque unité.

## 14. Pièces conservées hors dépôt

Elles sont dans le dossier de travail de la session, non versionné :
- rapports du producteur, de l'auteur des tests et du producteur des corrections ;
- relevé des conventions de Kowlting ;
- sorties brutes des commandes (base, producteur, auteur des tests, relecteur, coordinateur) ;
- captures Xvfb de la scène ;
- copies jetables du dépôt employées pour les sabotages, avec leurs scripts et résultats.
