# Bastion — LOT-1T : observation tactique (MEC-0007)

**Date :** 12 décembre 2026.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md` (message du propriétaire du 11 décembre 2026, 21:15:33 UTC). **Autorisation de nuit :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-AUTORISATION-NUIT-transcription.md` (21:18:58 UTC). **Correction de l'emprise couchée :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-CORRECTION-EMPRISE-COUCHEE-transcription.md` (message du 12 décembre 2026, 09:26:25 UTC ; §16). **Correctif final et clôture (mandat v1.1) :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-transcription.md` (message du 12 décembre 2026, 12:15:01 UTC ; §17, procédure de validation avant fusion : §18). **Dernières observations de validation :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-OBSERVATIONS-VALIDATION-transcription.md` (message du 12 décembre 2026, 15:10:42 UTC ; §19). **Ancrage du couché par la tête :** `docs/mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md` (décision du 12 décembre 2026, 19:13:14 UTC) et `docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md` (autorisation de nuit, 20:45:55 UTC ; §20).

**Branche :** `claude/lot-1t-observation-tactique`, créée depuis `origin/main` = `0b0fcb97a1e07affa2914e7237ab09ce0cd54298` (fusion de la PR nº 41).

**Fiche :** `MEC-0007` dans `docs/gameplay/GAMEPLAY-DECISIONS.md` ; clôture de la tranche I3 : `MEC-0006` §13.

**Captures :** `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE-CAPTURES/`. **Proposition pour l'incrément suivant (priorité 3) :** `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md`.

Traçabilité simulation : MEC-0007 — postures, rotation sur place, ligne de vue 3D exacte, champ et portée, contact au repos, interruption de marche à la découverte d'un ennemi, non-fuite ; mandat v1.1 : position d'observation configurable (œil du couché à la tête), rotation directe vers une case

Quatre états sont distingués : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Résumé

Le propriétaire peut, dans Godot, touche 5 puis **0** (« à » en AZERTY), jouer le scénario « observation tactique » : une ferme abordée par quatre soldats, où rien n'est connu au départ.
- Changer la posture d'un soldat (**D**, **G**, **C** ou boutons) et le faire pivoter sur place (**Z**, **X**), au coût en TU de son profil ; **Q** / **E** restent la rotation de la vue.
- Découvrir un ennemi à distance, derrière un angle, par-dessus une caisse en se relevant, en se tournant ; le perdre en s'agenouillant ou en se détournant, sans trace.
- Voir une marche s'interrompre au pas où un nouvel ennemi apparaît (pas payé acquis, pas suivants non tentés) ; un civil ou un corps découverts ne l'interrompent pas.
- Constater le partage immédiat dans le camp : ce que voit un soldat est connu de tous, et sort de la zone atteignable des autres.

**Simulation** (`src/Bastion.Simulation/`) : profils par type et posture ; trois postures, six transitions directes ; rotation volontaire sur place avec volume balayé ; yeux et six points visés ; ligne de vue 3D en arithmétique exacte, sans tolérance ; champ (90° expérimental) et portée 3D ; contact au repos (remplace le « maintien » d'I3) ; composition des sources déclaration / obstruction / contact / vue, rencontre transitoire ; interruption de marche (M7-C08) ; perception de tous les camps, mêmes règles, stockée dans l'état et réévaluée de façon incrémentale ; non-fuite.

**Client Godot** (`src/Bastion.Client.Godot/`) : touche 0 ; rangée d'actions (posture, pivot, coûts) ; obstacles à leur hauteur réelle (touche 0) ; secteur du champ de vision ; repères « ! » ; bandeau d'interruption et d'événements, phrases du moteur ; source « vue » au survol ; vue d'un autre camp au seul panneau de débogage. Les deux modes de ciblage et le curseur stabilisé sont conservés. Le client ne calcule aucune règle.

**Tests et contrôles** (§8) : `dotnet test` 465 sur 465 ; contrôle fumée 377 contrôles, 0 échec ; hooks 75, 0 échec ; compilations sans avertissement ; format propre ; harnais intact. Relectures indépendantes de la simulation, du client, puis de la correction de l'emprise couchée : aucun défaut bloquant ; constats corrigés (§9).

**Anomalie de la validation manuelle** (§16) : le personnage couché était dessiné perpendiculairement à son emprise physique. Par décision du propriétaire du 12 décembre 2026, l'emprise couchée du profil expérimental est de 600 mm de large, 1 200 mm de long dans le sens de l'orientation, 500 mm de haut, corps morts ou inconscients compris. La correction porte sur les données, sans rotation graphique ; la concordance du dessin, de l'emprise, des collisions, du cadre de sélection, du ciblage, des points de perception et de la rotation dans les huit orientations est prouvée par des tests et des contrôles nouveaux.

**Mandat v1.1** (§17) : le propriétaire tranche les points du §12. L'œil du soldat couché passe à sa tête (M7-C02 modifiée : position d'observation configurable par type et posture, exacte dans les huit orientations ; couché : 350 mm de haut, 450 mm devant le centre). Une commande oriente le soldat vers une case désignée (touche **F**), par la rotation existante. Les corps sont peints et ciblés à leur volume, en trois états distincts (couché, inconscient, mort). Le bandeau d'événements tient dans une bande réservée sous le plateau, repliable, avec un bouton Journal. Les paramètres expérimentaux sont confirmés. `dotnet test` 529 sur 529 ; contrôle fumée 404 sans affichage. Procédure courte de validation de tout le lot avant fusion : §18.

**Dernières observations de validation** (§19) : six des neuf essais du propriétaire sont satisfaisants. Le gabarit humain couché passe à 600 × 1 800 × 500 mm (proposition expérimentale confirmée par la transmission du mandat), sans raccourcir le personnage, qui dépasse de sa case ; l'œil couché suit la tête, à 750 mm devant le centre (décalage adapté au gabarit par le développeur, vérifié dans les huit orientations ; le message du propriétaire se termine par « La position des yeux est validée ») ; chaque événement occupe sa ligne au bandeau d'événements et au journal, messages du moteur inchangés. Trois unités couchées placées au bord de la carte sont déplacées d'une case. `dotnet test` 563 sur 563 ; contrôle fumée 412 sans affichage.

**Ancrage du couché par la tête** (§20) : par décision du propriétaire, un couché, conscient, inconscient ou mort, a la tête sur sa case et le corps étendu vers l'arrière, centre du volume 750 mm derrière le centre de la case ; l'œil reste au centre de la case dans toutes les postures ; collisions, contacts et vue portent sur le volume réel, sans réserver les deux cases, qui servent à la lecture et à la désignation. Le couché pivote autour de sa tête, par le noyau à pivot décentré (`docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE.md`). C1 revient en (15,1). Tests : 660 sur 660 (584 avant l'intégration), dont 76 cas d'acceptation indépendants ; contrôle fumée : 428 contrôles ; relecture indépendante : « conforme avec réserves », aucun constat important, constats mineurs traités.

**Consolidation** (§21) : se coucher face à un obstacle quand l'arrière est libre est désormais un geste du scénario de la touche 0, P4 face à sa caisse. Couché, P4 pivote vers SE puis S, et son pivot vers SW est refusé, dans le client comme dans le moteur. Tests : 671 sur 671, dont 11 cas du scénario écrits par un agent indépendant. Contrôle fumée : 438 contrôles, dont la vérification de toutes les images relevées. Relecture indépendante : « conforme avec réserves », constats mineurs traités. Aucun défaut trouvé. Validation manuelle courte au §21.7.

**Hors périmètre (mandat §12) :** combat, IA, radio, mémoire de dernière position, sons ; aucun changement de direction artistique.

## 2. Gouvernance

- **Registre** (mandat §3, autorisé) : fiche `MEC-0007` créée, `MODIFICATION-VALIDEE`, décision « acceptée — pour le seul périmètre de cette fiche, le 11 décembre 2026 » ; décisions A1 à E4 du mandat citées ; règles M7-C01 à M7-C10, invariants M7-I01 à M7-I04, mécanismes de `MEC-0006` remplacés (§5 de la fiche), données expérimentales (§6), exclusions, critères. `MEC-0006` §13 consigne la clôture d'I3 (PR nº 38, 39, 41). Les précisions marquées « Technique » dans la fiche sont des choix techniques, signalés comme tels à l'endroit même. Le 12 décembre 2026, sur instruction du propriétaire (« Mettre à jour les décisions concernées »), la décision complémentaire sur l'emprise couchée est inscrite dans la fiche (ligne « Décision du propriétaire », section 6) et annotée sous Q1.6 et GE-03, textes historiques conservés (§16).
- **Séparation des rôles** (`CLAUDE.md` §10) : contrats d'interface écrits avant le travail parallèle ; agents producteurs distincts pour le moteur, le client Godot et les tests d'acceptation (scénario et oracle indépendant compris, écrits à partir des contrats, en parallèle du moteur) ; deux relecteurs indépendants, l'un pour la simulation, l'autre pour le client, qui n'ont pas modifié le dépôt. Le coordinateur a intégré, corrigé et commité.
- **Méthode d'édition** : fichiers du dépôt modifiés par les seuls outils d'édition ; sabotages sur des copies hors dépôt, restaurées et comparées.
- **Git** : commits et push sur la seule branche autorisée ; aucune fusion ; `main` intact ; `CLAUDE.md` et le harnais inchangés (`git diff --quiet 0b0fcb9 HEAD -- .claude scripts/harness .github CLAUDE.md` : code 0).

### 2.1 Décisions techniques (dans le périmètre autorisé, `CLAUDE.md` §2)

| Décision | Raison |
|---|---|
| Arithmétique exacte : rationnels et ℚ(√2) (`Surd`) pour les coins d'une unité orientée en diagonale ; champ testé par comparaisons linéaires (90, 180, 270, 360°) ; portée comparée au carré | M6-I04, M7-I02 : aucune tolérance, aucun flottant dans les règles |
| Perception stockée dans l'état (`Observation` par paire), calculée en entier à la création, puis réévaluée pour les seules unités touchées par l'événement (`Perception.Update`) | performance ; égalité avec le calcul complet garantie par des tests de parité, contre le calcul complet et contre un oracle indépendant |
| Préfiltre de portée (distance au carré, borne sur les points visés) et cache géométrique par carte (`SightGeometry`) | performance, sans effet sur le résultat (test dédié, §5) |
| Demi-tour : sens horaire s'il est libre sur la vue du Joueur ; contrôle réel sans repli | M6-C16 ; constat géométrique : un rectangle centré balaie la même région dans les deux sens, la branche antihoraire n'a pas d'effet observable (fiche, M7-C04) |
| Ordre des contrôles d'une action : refus de commande, sans profil, inchangée, TU, énergie, place | une action trop chère ne révèle rien (M7-C03, M7-C04) |
| `PathOutcome.Interrupted` | un ordre interrompu n'est pas « complété » : le compte rendu de l'ordre ne dit plus « Destination atteinte » |
| `UnitActionResult.Events` (phrases du moteur) | le bandeau d'une action montre les phrases du moteur, contacts compris, comme celui d'une marche |
| Unités sans profil (scénarios des touches 5 à 9) : aucune vue, actions refusées ; contact au repos appliqué à toute unité consciente | A2 et E1 ; les scénarios d'I3 restent sans perception visuelle |
| Client : hauteurs réelles seulement en touche 0 ; un pivot = un huitième ; atténuation d'un volume qui cache le dessus d'un obstacle bas | présentation validée des touches 5 à 9 conservée ; caisse de P4 lisible (§9) |

## 3. Règles implémentées

| Règle | Code | Tests principaux |
|---|---|---|
| M7-C01 profils, validation | `UnitProfile.cs`, `BattleValidation.cs` | `ObservationEngineTests` (profils invalides, unités sans profil), `ObservationAcceptanceTests` |
| M7-C02 yeux, points visés | `Perception.cs` | `SightGeometryTests`, oracle |
| M7-C03 posture | `BattleActions.cs` | refus, ordre des contrôles, révélation par obstruction |
| M7-C04 rotation | `BattleActions.cs` | sens, volume balayé, demi-tour, rencontres |
| M7-C05 ligne de vue | `SightGeometry.cs` | frôlements, jonctions, hauteurs ; parité avec l'oracle |
| M7-C06 champ, portée | `SightGeometry.cs`, `Perception.cs` | limites dans les 8 orientations ; portée par les coins seuls |
| M7-C07 contact au repos | `PhysicalDetection.cs`, `Perception.cs` | essais d'I3 adaptés ; contact dès la création |
| M7-C08 interruption | `BattleWalk.cs` | objectifs 2, 3, 8 ; dernier pas ; corps et Neutres |
| M7-C09 sources, moments | `BattleState.cs`, `Perception.cs` | parité moteur / oracle après chaque commande et chaque pas |
| M7-C10 non-fuite | `BattleState.cs`, `BattleResults.cs` | jumeaux ; contrôle fumée (touches 0 et 9) |

## 4. Fichiers

- **Mandat** : deux transcriptions archivées, index `docs/mandates/README.md`.
- **Registre** : `docs/gameplay/GAMEPLAY-DECISIONS.md`.
- **Simulation** : nouveaux `Battle/BattleActions.cs`, `Battle/Perception.cs`, `Battle/UnitProfile.cs`, `Movement/Geometry/SightGeometry.cs` ; modifiés `BattleResults.cs`, `BattleRules.cs`, `BattleScenario.cs`, `BattleState.cs`, `BattleValidation.cs`, `BattleWalk.cs`, `PhysicalDetection.cs`, `SideView.cs`, `Movement/StepResults.cs`, `Movement/TacticalMap.cs` (hauteur des cases bloquées).
- **Tests** : nouveaux `SightGeometryTests`, `ObservationEngineTests` (producteur du moteur) ; `ObservationScenario`, `ObservationOracle`, `ObservationOracleTests`, `ObservationKit`, `ObservationAcceptanceTests`, `ObservationParityTests`, `ObservationPerformanceTests` (agent des tests d'acceptation) ; tests d'I3 adaptés au contact au repos (`BattleHidden*`, `BattleDevelopmentTests`, `BattleWalkTests`).
- **Client** : nouveau `ObservationScenario.cs` (copie identique, au code près, de celui des tests : `diff` vide hors commentaires et espace de noms) ; modifiés `BattleBoard.cs`, `BattleInterface.cs`, `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs`, `README.md`.
- **Rapports** : ce rapport, ses captures, la proposition de l'incrément suivant.
- **Correction de l'emprise couchée** (12 décembre 2026, §16) : transcription et index ; registre ; données (`ObservationScenario.cs` des tests et du client, `BattleScenarios.cs`, données d'essai d'I3) ; tests adaptés ; nouveau `ProneFootprintConcordanceTests` ; contrôle fumée (`BattleSmokeTest.cs`) et accesseurs de relevé (`BattleBoard.cs`, `BattleScene.cs`) ; README du client ; captures `03` (remplacée), `09` et `10`. `src/Bastion.Simulation/` inchangé.
- **Mandat v1.1** (12 décembre 2026, §17) : transcription et index ; registre ; simulation (`UnitProfile.cs`, `Perception.cs`, `UnitFootprints.cs`, `BattleValidation.cs`, `BattleActions.cs`, `BattleRules.cs`, `BattleResults.cs`, `Movement/Geometry/Footprint.cs`) ; données (`ObservationScenario.cs` des tests et du client) ; tests (nouveaux `ObservationEyeEngineTests`, `ObservationEyeAcceptanceTests` ; modifiés `ObservationOracle`, `ObservationOracleTests`, `ObservationKit`, `ObservationParityTests`, `ProneFootprintConcordanceTests`) ; client (`BattleBoard.cs`, `BattleInterface.cs`, `BattleScene.cs`, `BattleSmokeTest.cs`, `README.md`) ; captures `11` à `16`.

## 5. Tests

- **Total** : 465 tests, 465 réussis (§8) : 438 avant la correction de l'emprise couchée, 27 cas ajoutés par `ProneFootprintConcordanceTests` (§16).
- **Oracle indépendant** (`ObservationOracle`, écrit par l'agent des tests à partir des contrats) : ligne de vue, champ, portée, contact, sources. Ses prémisses sur le scénario sont certifiées (`ObservationOracleTests`).
- **Parité** (`ObservationParityTests`) : moteur = oracle sur le scénario après chaque commande et chaque pas, sur des batailles aléatoires à la création et sous commandes aléatoires ; calcul incrémental = calcul complet.
- **Acceptation** (`ObservationAcceptanceTests`) : les huit objectifs du scénario, champ et portée dans les 8 orientations, refus et ordre des contrôles, interruption, corps et Neutres, jumeaux de non-fuite, essais d'I3 sous contact au repos.
- **Sabotages de la simulation** : la relecture en a appliqué une trentaine ; tous détectés sauf quatre, qui ont donné lieu à des tests (TU avant place pour la rotation, énergie avant place pour la posture, préfiltre de portée : détectés ensuite, 1 échec chacun) ou à une limite déclarée (remplacer la réévaluation incrémentale par le calcul complet ne change aucun résultat : seule la mesure de durée peut le voir, §6). Le défaut « Destination atteinte » après interruption, corrigé, est détecté par sabotage (1 échec).
- **Sabotages du client** : §9.2.

## 6. Performance

Mesures du moteur seul (banc hors dépôt, `Stopwatch`, moyennes de 10 après chauffe, compilation Release, machine du conteneur, rien d'autre en cours ; trois séries, plus petite et plus grande valeur) :

| Scénario | Création + perception initiale | Ordre de marche | Rotation | Posture | Zone atteignable seule |
|---|---|---|---|---|---|
| Touche 0, 16 × 12, 10 unités ; P1 vers (11,1), interrompue au pas 7 | 0,7 – 1,7 ms | 163 – 234 ms | 1,8 – 2,1 ms | 0,16 – 0,17 ms | 160 – 173 ms |
| (a) 16 × 12, 10 unités, ferme et obstacles bas ; 9 pas | 1,1 – 1,8 ms | 201 – 231 ms | 1,2 – 1,3 ms | 0,26 – 0,28 ms | 184 – 224 ms |
| (b) 30 × 30, 36 unités, 30 obstacles tirés au hasard ; 10 pas | 4,4 – 7,3 ms | 353 – 522 ms | 4,3 – 6,6 ms | 0,50 – 0,80 ms | 364 – 472 ms |

Lecture : rotation et posture sont instantanées à l'échelle d'un clic ; un ordre de marche coûte à peu près autant que le seul calcul de la zone atteignable de MEC-0003, antérieur au lot et inchangé : perception et pas ajoutés y restent dans le bruit de mesure. Aucune mesure « avant le lot » n'est publiée : les API mesurées n'existaient pas. Les tests de performance (`ObservationPerformanceTests`) ne bornent que les dérives grossières, en Debug ; ils ne détectent pas le remplacement du calcul incrémental par le calcul complet (limite déclarée). Côté client, les contrôles fumée de la touche 0 durent 15,9 s sans affichage et 24,3 s sous Xvfb avec captures (lignes `SMOKE INFO`, compilation Debug), relectures pas à pas comprises.

## 7. Client Godot

- **Scénario** (touche 0) : carte de 16 × 12 cases ; ferme de blocs de 3 m, mur de clôture, caisses de 1 300 mm, muret de 1 000 mm ; P1 à P4 (Joueur), H1 à H4 (Hostile, dont H4 couché), N1 (civil), C1 (corps). Plan et rôles : README du client, section « Observation tactique ».
- **Commandes** : D / G / C, Z / X ou boutons de la rangée d'actions, coût lu dans le profil de la vue sous chaque bouton ; sans effet avec Ctrl ou Cmd ; rien n'est envoyé sans sélection ; touches 5 à 9 : le moteur refuse (unité sans profil).
- **Présentation** : hauteurs réelles (touche 0) ; obstacle bas en brique claire avec couvercle ; volume qui cache une unité ou le dessus d'un obstacle bas atténué ; forme de posture tirée de la vue ; secteur du champ au sol ; « ! » sur les unités repérées ; bandeaux d'interruption et d'événements ; « Source : vue » ; vue consultée au débogage.
- **Contrôle fumée** : 377 contrôles, dont 329 antérieurs dans le même ordre (ceux de la touche 9 adaptés au contact au repos, comme les tests d'I3), 29 pour la touche 0 et 19 pour la concordance de l'emprise couchée (§16), qui jouent la procédure de validation manuelle par clics et touches injectés et comparent chaque effet au moteur ; formes et champ de vision mesurés sur le dessin ; coûts affichés comparés aux coûts débités ; non-fuite à chaque point de contrôle.
- **Captures** : 10 captures choisies, `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE-CAPTURES/` (§13 ; `09` et `10` : §16).

## 8. Commandes et relevés

Exécutées dans le conteneur le 12 décembre 2026, sur l'arbre de la correction de l'emprise couchée (§16), après la dernière modification du code et des tests ; ce rapport et ses captures exceptés. Les relevés antérieurs, sur l'arbre du commit `a624290`, donnaient 438 tests, 358 contrôles sans affichage et 767 sous Xvfb.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 465 réussis sur 465 ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 (harnais et `CLAUDE.md` inchangés) |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 377 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| client : même contrôle sous `xvfb-run`, avec `--capture` | 849 contrôles réussis (mesures de pixels en plus), 0 échec ; code 0. Un premier lancement avait donné 472 échecs, un par capture : le dossier de captures n'existait pas, car le script de contrôle l'avait supprimé sans le recréer. Relancé avec le dossier créé : résultat ci-contre. |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |

## 9. Relectures indépendantes

### 9.1 Simulation

Verdict du relecteur : « NON CONFORME » pour des lacunes de couverture, sans défaut de code bloquant. Constats et suites :
- **I-1** TU avant place (rotation) et énergie avant place (posture) non testés : tests ajoutés ; sabotages détectés.
- **I-2** préfiltre de portée non testé : test « portée atteinte par les seuls coins » ajouté ; sabotage détecté.
- **I-3** « Destination atteinte » après une interruption : corrigé (`PathOutcome.Interrupted`) ; sabotage détecté.
- **I-4** test de performance trompeur : en-tête rendu honnête, bataille dense à 360° ajoutée ; limite déclarée.
- **M-1, M-2** en-tête et noms de tests périmés : corrigés. **M-3, M-4, R-1, R-2** formulations du registre : corrigées. **R-3, R-4** conformes. **R-5** emprise couchée : soumise au propriétaire (§12), tranchée par lui le 12 décembre 2026 et corrigée (§16). **R-6** jumeau de non-fuite faible : noté.

### 9.2 Client

Verdict du relecteur : « CONFORME, avec réserves ». Constats et suites :
- **I1** caisse de P4 invisible dans la vue de départ (mur de clôture devant) : un volume qui cache le dessus d'un obstacle bas est désormais atténué ; contrôle de l'ensemble exact des volumes atténués au départ.
- **I2** aucune garde de non-fuite en touche 0 : garde ajoutée à chaque point de contrôle (actions, pas rejoués, survols, R).
- **M1** deux contrôles qui ne pouvaient pas échouer (dimensions de posture, champ de vision) : le plateau relève désormais la forme peinte (emprise, hauteur, face) et le champ mesuré sur l'arc (axe, ouverture, rayon).
- **M2** bandeau d'action aux phrases du client : il montre maintenant `UnitActionResult.Events`, phrases du moteur (contacts compris).
- **M3** titre d'interruption au singulier : accordé au nombre d'ennemis.
- **M4** README inexact : corrigé (touches 5 à 9, vue consultée au débogage). **M5** code mort : supprimé. **M6** coût affiché : donnée du profil lue, non calculée ; le contrôle fumée le compare au coût débité par le moteur.
- **Remarques** : Ctrl+Z / Ctrl+C déclenchaient une action payante : ignorés désormais ; en-tête du panneau mis à jour ; pivot d'un seul huitième par commande et bandeau d'événements remonté : soumis au propriétaire (§12).

**Sabotages du client** (copie hors dépôt, contrôle fumée sans affichage ; témoin non saboté : 358 réussis, 0 échec ; chaque fichier restauré puis comparé à l'original : conforme) :

| Sabotage | Contrôle qui le signale | Échecs |
|---|---|---|
| A — bandeau d'action qui nomme une unité inconnue (fuite) | non-fuite aux points de contrôle | 1 |
| B — soldat agenouillé peint debout | forme peinte comparée à la vue | 2 |
| C — champ de vision tourné de 90° | champ mesuré sur l'arc | 4 |
| D — volumes devant le dessus d'un obstacle bas non atténués | ensemble des volumes atténués au départ | 1 |
| E — Ctrl ignoré (Ctrl+Z pivote) | Ctrl+Z sans effet | 1 |
| F — emprise couchée inversée (largeur et profondeur) | forme peinte comparée à la vue ; ciblage d'un corps couché (touche 9) | 2 |
| G — bandeau d'action aux phrases du client | bandeau comparé aux phrases du moteur (objectifs 4 et 6) | 2 |

Les sabotages S5 (fuite au bandeau d'action) et S9 (posture peinte debout) du relecteur, non détectés lors de sa relecture, correspondent à A et B ; son sabotage S1 (hauteurs réelles en touche 8) était déjà détecté (2 échecs).

### 9.3 Correction de l'emprise couchée (12 décembre 2026)

Le relecteur est un agent distinct des producteurs : le coordinateur pour les données, un agent pour les tests du moteur, un autre pour le client. Il n'a pas modifié le dépôt.

**Verdict** : « CONFORME AVEC RÉSERVES », aucun défaut bloquant. Selon lui, les données suivent la décision ; plus aucune unité couchée n'a la longueur en travers dans `src/` ni dans les scénarios ; le moteur et le client passent par une seule emprise orientée ; aucune règle n'est modifiée ; aucune rotation graphique n'est ajoutée. Les tests adaptés gardent leur intention (géométries recalculées à la main), les nouveaux tests ont des attendus indépendants du code, et les citations du registre sont exactes octet pour octet.

Ses vérifications : `dotnet test` 465 sur 465, contrôle fumée 377 réussis, hooks 75, compilations et format propres, harnais intact, `ObservationScenario` identiques. Ses sabotages refaits sont tous détectés :
- profil couché remis à 1 200 × 600 : 29 échecs ;
- corps d'I3 remis à 1 200 × 600 : 3 échecs ;
- points visés du couché tournés : 12 échecs ;
- place d'un changement de posture calculée sur l'emprise tournée : 5 échecs ;
- données couchées du client remises à 1 200 × 600 : 16 échecs, tous dans les nouveaux contrôles, les 358 antérieurs restant réussis.

Constats et suites :
- **I-1** œil du couché au centre, tête dessinée 420 mm devant : préexistant, accentué par la correction ; soumis au propriétaire (§12, point 9).
- **I-2** corps peint en dalle de 120 mm pour une emprise de 500 mm de haut : préexistant ; soumis (§12, point 8).
- **M-1** unité Q couchée de 2 400 × 600 encore en travers (`BattleHiddenAcceptanceTests`) : corrigée en 600 × 2 400 face E, même emprise.
- **M-2** commentaire périmé (`BattleWalkTests`) : corrigé.
- **M-3** tableau du §8 non mis à jour : mis à jour.
- **R-1** P4 de la touche 5, couchée consciente, au-delà de la lettre de la décision : soumise au propriétaire (§12, point 10).
- **R-2** section 6 de `MEC-0007`, une phrase décrivait l'implémentation, et « aux volumes de Q1.6 » se heurtait à « couché 600 × 1 200 » : reformulée, la description de l'implémentation est retirée du registre (elle reste au §16.2).
- **R-3** deux contrôles du client faibles : limite déclarée (§16.7).
- Prisme du couché peint à 310 mm, tête jusqu'à 500 mm : remarque de présentation, sans action.

## 10. CI

La CI (`.github/workflows/ci.yml`, inchangée) s'exécute à chaque push et sur la PR : restauration, compilation Release, format, `dotnet test`, hooks, contrôle de traçabilité (PR seulement), puis client : compilation Release, format, installation de Godot, compilation Debug, contrôle fumée sans affichage.

Résultats effectifs sur le commit `a62429017081220b8cfe4d15fe9c489af7d04fae` (code, rapport et captures), relevés par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [48904694354](https://github.com/mengpo1/bastion/actions/runs/48904694354) | push | succès (00:17:59 à 00:22:06 UTC) | toutes les étapes réussies ; `dotnet test` 438 sur 438 ; hooks 75, 0 échec ; contrôle fumée 358 réussis, 0 échec, « SMOKE : RÉUSSITE » |
| [48904706157](https://github.com/mengpo1/bastion/actions/runs/48904706157) | PR nº 42 | succès (00:18:05 à 00:22:16 UTC) | idem, et « Traçabilité simulation (PR) » réussie : « Déclaration MEC-0007 reconnue (fiche présente, décision « acceptée ») » |

Ce relevé a été publié par le commit `67cddcde5ca4af66dcae11217748551e86bc1c06`, qui ne modifiait que ce rapport. Sa CI : [48905313710](https://github.com/mengpo1/bastion/actions/runs/48905313710) (push), [48905317940](https://github.com/mengpo1/bastion/actions/runs/48905317940) et [48905333992](https://github.com/mengpo1/bastion/actions/runs/48905333992) (PR nº 42), toutes en succès (00:22:55 à 00:27:02 UTC).

**Correction de l'emprise couchée** (§16). Résultats effectifs sur le commit `d02b9b9b53bf28115c7b5bcdf66ea636f187915f` (données, tests, client, registre, rapport et captures), relevés par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [48964265302](https://github.com/mengpo1/bastion/actions/runs/48964265302) | push | succès (10:38:51 à 10:42:08 UTC) | toutes les étapes réussies ; `dotnet test` 465 sur 465 ; hooks 75, 0 échec ; contrôle fumée 377 réussis, 0 échec, « SMOKE : RÉUSSITE » |
| [48964268829](https://github.com/mengpo1/bastion/actions/runs/48964268829) | PR nº 42 | succès (10:38:54 à 10:41:09 UTC) | idem, et « Traçabilité simulation (PR) » réussie : « Déclaration MEC-0007 reconnue (fiche présente, décision « acceptée ») » |
| [48964308240](https://github.com/mengpo1/bastion/actions/runs/48964308240) | PR nº 42 (description mise à jour) | succès (10:39:21 à 10:42:06 UTC) | idem |

Ce relevé est publié par un commit qui ne modifie que ce rapport ; la CI de ce dernier commit est relevée dans la notification au propriétaire.

## 11. Limites et points non vérifiés

- **Non vérifié** : écran, souris et clavier réels ; AZERTY physique ; macOS (Cmd, Option) ; Windows. Les contrôles injectent des événements.
- La lisibilité du secteur de vision et de la caisse de P4 vue au travers des murs atténués est à juger à l'essai (captures `01` et `07`).
- Le test de performance ne détecte pas le remplacement du calcul incrémental par le calcul complet (résultats identiques).
- Coût de la planification de MEC-0003 sur grande carte (antérieur au lot) : de l'ordre de 1,2 à 1,5 s en Debug pour un ordre sur 30 × 30 cases, 0,35 à 0,5 s en Release (§6).
- Une unité rencontrée pendant une rotation puis perdue figure dans `Disappeared` (même règle que la marche d'I3).

## 12. Points soumis au propriétaire

*Tous tranchés par le mandat v1.1 du 12 décembre 2026, sauf le point 7 ; suites : §17.1.*

1. **Emprise couchée** — *tranché le 12 décembre 2026, corrigé (§16).* Point d'origine : Q1.6 donne « couché 1 200 × 600 × 500, orienté selon le corps » en largeur × profondeur × hauteur, et A8 met la largeur perpendiculaire à la face. Appliquée à la lettre, un soldat couché avait 1 200 mm en travers de sa face. La recommandation était une profondeur de 1 200 mm, le long de la face. Le propriétaire a retenu 600 × 1 200 × 500, « La longueur du corps doit suivre l'orientation du personnage. »
2. **Valeurs expérimentales** choisies par le coordinateur (fiche §6) : portée 18 m, 1 TU par huitième, caisses 1 300 mm, murets 1 000 mm.
3. **Interface de rotation** : une commande pivote d'un huitième ; la rotation directe de 2 à 4 huitièmes (M7-C04) n'est pas offerte. Garder, ou ajouter une rotation vers une case visée ?
4. **Bandeau d'événements** remonté au-dessus de la rangée d'actions : il couvre une part du plateau quand il est long (capture `03`).
5. **Touches 5 à 9** : présentation validée à 0,95 case conservée ; les hauteurs réelles restent propres à la touche 0.
6. **Règle du demi-tour** : sa branche antihoraire est sans effet pour des volumes rectangulaires centrés (fiche, M7-C04).
7. **Incrément suivant** : décisions D1 à D11 de la proposition (priorité 3).
8. **Hauteur peinte des corps** (préexistant, relevé lors de la vérification de concordance, §16.7) : un corps, mort ou inconscient, est peint en dalle basse de 120 mm (0,08 case), présentation antérieure au lot (README du client : « un corps est une dalle basse »). Sa silhouette de ciblage s'arrête donc à 120 mm, alors que son emprise physique a 500 mm de haut. L'emprise au sol concorde. Garder cette présentation, ou peindre le corps à sa hauteur réelle ?
9. **Œil du soldat couché** (préexistant, §16.7) : la règle M7-C02 met l'œil sur l'axe du centre de la case, à 350 mm. La tête est dessinée au bout du corps, du côté de la face, à environ 420 mm devant ce centre (environ 120 mm avant la correction). La vue part donc du milieu du corps dessiné, et non de la tête. Garder la règle, ou avancer l'œil du couché vers la tête ? Ce serait une modification de règle de `MEC-0007`.
10. **P4 de la touche 5** (extension à confirmer, §16.4) : P4 est une unité consciente inapte, couchée, sans profil. Elle n'est donc ni du profil expérimental ni un corps. Le mandat LOT-1Q-I1 lui donnait 1 200 × 600 × 500 ; elle passe à 600 × 1 200 × 500, comme les autres unités couchées des scénarios. Elle est dessinée avec une tête : gardée en travers, elle montrerait l'anomalie que vous avez constatée. Ce choix applique « La longueur du corps doit suivre l'orientation du personnage » au-delà de la lettre de la décision. Le registre ne l'inscrit pas. Le confirmez-vous, ou faut-il rendre à P4 son emprise d'origine ?

## 13. Validation manuelle (scénario jouable)

*Depuis le mandat v1.1 : procédure courte de tout le lot avant fusion au §18 ; étapes détaillées nouvelles au README du client (étapes 6 et 7 de « Validation manuelle (touche 0) » ; section « Œil et orienter vers une case »).*

Procédure complète, pas à pas, avec les messages attendus : README du client, section « Validation manuelle (touche 0) ». En bref, chaque essai depuis **R** :
1. **Départ** : touche 5, puis 0. Seuls P1 à P4 sont dessinés ; la caisse de P4 se lit au travers des murs atténués (Q / E pour la voir de face). Capture `01`.
2. **Découvrir à distance** : P2, puis (3,10) : H2 apparaît au 2e pas, sans interruption.
3. **Être interrompu** : P1, puis (11,1) : N1 (pas 1) et le corps C1 (pas 2) n'arrêtent rien ; au pas 7, en (8,1), H1 apparaît derrière la ferme et la marche s'arrête (32 / 60 TU, 86 / 100 d'énergie). Capture `03`.
4. **Se relever, partager, s'agenouiller** : P4 ne marche pas à genou (refus) ; **D** : H3 apparaît par-dessus la caisse ; P3, qui ne le voit pas, perd la case de H3 dans sa zone ; **G** : H3 disparaît, sans trace. Captures `04` à `06`.
5. **Orienter** : P3, **X**, **X** : H3 apparaît à l'est ; **Z** : il disparaît. Capture `07`.
6. **Débogage** : DEBUG, puis « Hostile » : vue de l'adversaire, au seul panneau. Capture `08`.

| Capture | Contenu |
|---|---|
| `01-depart-abris.png` | vue de départ, volumes atténués devant la caisse de P4 |
| `02-objectif-1-h2.png` | H2 repérée au dernier pas de P2 |
| `03-objectif-3-interruption.png` | marche de P1 interrompue, bandeau et repères (reprise le 12 décembre 2026 : le corps C1 y est peint avec l'emprise corrigée) |
| `04-objectif-5-p4-debout.png` | P4 debout voit H3 par-dessus la caisse |
| `05-objectif-7-zone-p3.png` | zone de P3 sans la case de H3 |
| `06-objectif-4-p4-a-genou.png` | P4 agenouillé, H3 perdu |
| `07-objectif-6-p3-est.png` | P3 tourné à l'est, champ de vision, H3 repéré |
| `08-vue-hostile-debogage.png` | vue Hostile au panneau de débogage |
| `09-couche-huit-orientations.png` | P3 couché dans les huit orientations, de NE à N dans le sens horaire, ligne par ligne : corps long dans le sens de la face, tête du côté de la face, cadre de sélection orienté de même (§16) |
| `10-couches-et-corps-touche-5.png` | touche 5 : P4 couché (face E), corps P5 (NE), N2 (SE) et H4 inconscient (N), chacun long dans le sens de son orientation (§16) |

## 14. Audit de consolidation (priorité 2)

- **Cohérence** : registre, contrats, code, tests et README relus ensemble ; formulations corrigées (§9.1) ; `ObservationScenario` du client identique à celui des tests ; procédure du README rejouée par le contrôle fumée et comparée au moteur.
- **Régressions** : 329 contrôles fumée antérieurs dans le même ordre ; tests d'I3 adaptés au contact au repos à l'identique côté simulation et côté client ; touches 5 à 8 inchangées (sabotage « hauteurs réelles en touche 8 » détecté).
- **Fuites** : non-fuite vérifiée par les jumeaux de la simulation, par le contrôle fumée de la touche 9 et, désormais, à chaque point de contrôle de la touche 0.
- **Ergonomie** : caisse de P4 rendue lisible ; Ctrl+Z / Ctrl+C neutralisés ; titres accordés ; phrases du moteur partout.
- **Performance** : §6.
- **Anomalies corrigées** : « Destination atteinte » après interruption ; bandeau d'action incomplet (contacts) ; caisse invisible ; contrôles inopérants ; raccourcis Ctrl ; README ; emprise couchée perpendiculaire au dessin, relevée à la validation manuelle du propriétaire (§16).

## 15. Pièces conservées hors dépôt

Contrat de travail, rapports complets des deux relecteurs, journaux des sabotages et des contrôles, banc de performance : dossier de travail de la session (non publié).

## 16. Anomalie de la validation manuelle : emprise couchée (12 décembre 2026)

### 16.1 Constat

Message du propriétaire du 12 décembre 2026, 09:26:25 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-CORRECTION-EMPRISE-COUCHEE-transcription.md`) : « Anomalie confirmée lors de la validation manuelle du LOT-1T : la représentation graphique du personnage couché est perpendiculaire à son emprise physique. » Le point avait été relevé par la relecture de la simulation (R-5, §9.1) et soumis au propriétaire (§12, point 1).

### 16.2 Cause

Le profil de test donnait « couché 1 200 × 600 × 500 », Q1.6 lu à la lettre en largeur × profondeur × hauteur. Or la convention A8 met la largeur perpendiculaire à la face : les 1 200 mm du corps étaient donc en travers de son orientation. Le client peint la dalle sur cette emprise, et la tête au bord du côté de la face, au milieu : la silhouette se lisait comme un corps couché en travers de sa propre direction.

Le moteur et le client emploient une seule et même emprise orientée :
- moteur : `UnitFootprints.Pose`, pour les collisions, le contact, la rotation et les points visés ;
- client : `BattleBoard.Footprint`, pour le dessin, le cadre de sélection et la silhouette de ciblage.

L'erreur était donc dans la donnée seule. Les contrôles du client comparaient le dessin aux dimensions de la vue : ils ne pouvaient pas voir une donnée fausse. Le sabotage F du §9.2, qui échangeait largeur et profondeur par rapport à la donnée, restait détecté.

### 16.3 Décision et registre

Décision du propriétaire : « Retenir une emprise de 600 mm de largeur, 1 200 mm de profondeur et 500 mm de hauteur pour le profil expérimental. La longueur du corps doit suivre l'orientation du personnage. » Elle s'applique aussi aux corps morts ou inconscients en posture couchée, et la correction porte sur les données, sans rotation graphique artificielle.

Inscriptions, sur l'instruction « Mettre à jour les décisions concernées » :
- `MEC-0007` : décision complémentaire dans la ligne « Décision du propriétaire » ; section 6 corrigée, avec un paragraphe « Emprise couchée » ;
- annotations datées sous Q1.6 et GE-03, textes historiques conservés ;
- index `docs/mandates/README.md`.

Aucune règle n'est modifiée.

### 16.4 Correction

- **Profil couché** : 600 × 1 200 × 500, yeux à 350, dans les deux `ObservationScenario.cs`, tests et client. Ils restent identiques hors commentaires, `using` et espace de noms.
- **Unités couchées sans profil** des touches 5, 8 et 9 (`Lying` de `BattleScenarios.cs`) : 600 × 1 200 × 500. Cela couvre les corps P5, N2 et H3, H4 inconscient, et aussi P4 couchée consciente inapte. Pour P4, c'est une extension de la décision, soumise au propriétaire (§12, point 10).
- **Données d'essai** correspondantes : `BattleHiddenAcceptanceKit`, `BattleTestData`, `ObservationKit`, `ObservationEngineTests`, `ObservationParityTests`.
- **Corps dotés du profil** (C1 mort et H4 couché, touche 0) : ils prennent l'emprise du profil, car la validation l'impose (`BodyInconsistentWithProfile`).
- **Inchangés** : `src/Bastion.Simulation/` (`git diff` vide) et le rendu du client. Aucune rotation n'est ajoutée au dessin.

### 16.5 Tests existants adaptés

Après le changement de données, 8 tests sur 438 échouaient. Chacun est adapté sans changer ce qu'il prouve :

| Test | Adaptation | Intention conservée |
|---|---|---|
| `ObservationAcceptanceTests`, caisse | dimensions couchées attendues : 600 × 1 200 × 500 | volume de posture tiré du profil |
| idem, ordre des refus | soldat orienté W, et non plus N : couché, son corps s'étend jusqu'à x = 2 100 et chevauche G, caché à l'est, derrière lui donc non vu | ordre des contrôles d'une action (ressources avant la place) |
| idem, place pour se coucher | profil couché long de 1 600 mm, soldat orienté W pour atteindre le bloc et les unités de l'est ; corps posé face E, 600 × 2 000 (même emprise que D) | refus faute de place, corps traversable et connu par contact |
| idem, composition des sources | départ face W, même raison ; le passage face E devient un demi-tour (4 TU, sens horaire) | composition des sources au fil des actions |
| `ObservationEngineTests`, postures | unités réorientées ; le grand couché, toujours bloqué, l'est par le bord nord ; marche de P3 vers (0,4) | refus et admissions de posture |
| `BattleHiddenAcceptanceTests`, comportement 8 | dalle orientée SE (même emprise que 3 000 × 600 face NE) ; contact du corps à t = 3/5 du pas, au lieu de 2/5 | rencontre d'un corps pendant un pas |
| `BattleCreationTests`, T1K-53 | couchée orientée E | contact et chevauchement exacts à la création |
| `BattleHiddenDevelopmentTests`, essai 3 | N2 attendu 600 × 1 200 ; contact dès t = 0,6 | corps neutre rencontré par P2 |

Corps synthétiques des tests d'acceptation et de l'oracle, et unité Q couchée de `BattleHiddenAcceptanceTests` (constat M-1 de la relecture, §9.3) : largeur et profondeur échangées, orientation tournée d'un quart de tour. L'emprise est identique, les tests restent inchangés en substance. Suite complète après adaptation : 438 sur 438.

### 16.6 Concordance vérifiée

| Demande du propriétaire | Moteur : `ProneFootprintConcordanceTests` (27 cas, agent indépendant, attendus calculés à la main, arithmétique exacte) | Client : contrôle fumée, partie `LyingAsync` (19 contrôles, valeurs du propriétaire écrites en clair) |
|---|---|---|
| représentation graphique | — (le moteur ne dessine pas) ; la vue publique, d'où le client tire son dessin, désigne exactement l'emprise du moteur | forme peinte 600 × 1 200 × 500, face = orientation, dans les 8 orientations ; toute unité couchée peinte, corps compris, relevée à chaque image (touches 5 à 9 et 0) |
| emprise physique | sommets de `Pose` / `Polygon` = centre ± 600·avant ± 300·droite, 8 orientations, et en toutes lettres pour E, N, NE | sommets de l'emprise peinte, mêmes valeurs |
| volumes de collision | contact et chevauchement le long du corps, pas en travers : à la création, en se couchant, contre un obstacle fixe, au passage d'un marcheur | (le client ne calcule aucune collision) |
| cadre de sélection et ciblage | — | cadre orienté (± 690 · avant ± 390 · droite, marge comprise) ; un point du grand axe vise le soldat au survol et au clic ; un point en travers, hors du corps, ne le vise pas |
| points de perception | œil sur l'axe du centre à 350 ; points visés (dessus 500, mi-hauteur 250, quatre coins à 500) dans les 8 orientations, moteur = oracle indépendant ; une cible couchée vue par les coins de sa longueur, puis perdue en tournant | secteur du champ issu du centre de la case, axe selon la face |
| rotation, 8 orientations | 16 pivots d'un huitième : emprise et points visés suivent ; pivot refusé quand le corps long atteindrait le voisin (un corps en travers serait passé), et l'inverse | 8 pivots par X et par le bouton, comparés au moteur, mesures à chaque orientation (capture `09`) |
| corps morts ou inconscients | profil imposé (1 200 × 600 refusé), contact et points visés selon l'orientation ; corps sans profil d'I3, même emprise orientée | C1 et H4 (touche 0), P4, P5, H4, N2 (touches 5 à 7), H3 (8), N2 (9) peints 600 × 1 200 selon leur orientation (capture `10`) |

Sabotages, sur copies hors dépôt, un à la fois :

| Sabotage | Tests du moteur en échec (sur 27) | Contrôles du client en échec |
|---|---|---|
| profil couché remis à 1 200 × 600 | 26 | 11 (touche C, 9 orientations, relevé de la touche 0) |
| `Lying` du client remis à 1 200 × 600 | — | 5 (relevés des touches 5 à 9) |
| `Pose` du moteur qui échange largeur et profondeur | 25 | — |
| points visés calculés sur l'emprise tournée d'un quart de tour | 12 | — |
| rectangle du terrain fixe (`StepGeometry`) qui échange largeur et profondeur | 1 | — |
| `BattleBoard.Footprint` qui échange largeur et profondeur, pour les seules unités couchées | — | 17, dont 2 contrôles antérieurs |
| cadre de sélection tourné d'un quart de tour | — | 9 (aucun contrôle antérieur ne le voyait) |

Échanger largeur et profondeur pour toutes les unités arrête le contrôle plus tôt, à la touche 8 (code 2, exception). Témoins non sabotés : 27 sur 27 et 377 contrôles réussis.

### 16.7 Constats et limites

- **Emprise centrée.** Faces E et W donnent le même rectangle, comme N et S : le moteur ne situe pas la tête, seul le dessin la montre (unité centrée sur sa case, 1P-Q2).
- **Deux codes de rectangle.** `Footprint` (unités) et `StepGeometry` (terrain fixe) concordent. Une divergence ne serait vue que par le test du terrain fixe (sabotage ci-dessus).
- **Hauteur des corps.** Un corps est peint en dalle de 120 mm, et sa silhouette de ciblage s'arrête là ; son emprise physique a 500 mm de haut. Le soldat couché est peint à 310 mm, tête jusqu'à 500 mm ; sa silhouette et sa forme relevée montent à 500 mm. Point soumis au propriétaire (§12, point 8).
- **Œil du couché.** Il est au centre de la case (M7-C02), la tête dessinée à environ 420 mm devant. Point soumis au propriétaire (§12, point 9).
- **Deux contrôles du client sont faibles** (relecture, R-3). Le sommet du secteur de vision est comparé au centre de la case par deux calculs proches. Le point « en travers » face E n'est qu'à 3,4 px hors de la silhouette attendue, pour une tolérance de 3 px du curseur ; le résultat est juste et déterministe.
- **Captures.** `03` reprise, le corps C1 y étant peint avec l'emprise corrigée ; nouvelles `09` (huit orientations) et `10` (touche 5). Les autres captures ne montrent aucune unité couchée. Captures du contrôle sous Xvfb : `bataille-368-couche-…` à `bataille-430-couche-…`, hors dépôt.
- **Relecture indépendante** de la correction : §9.3.

## 17. Mandat LOT-1T v1.1 : correctif final et clôture (12 décembre 2026)

Mandat : `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-transcription.md`, message du propriétaire du 12 décembre 2026, 12:15:01 UTC, archivé et indexé (`docs/mandates/README.md`). Le propriétaire « valide les derniers arbitrages relatifs à MEC-0007 et autorise leur implémentation » : terminer le LOT-1T, sans refonte générale, sans combat. `git fetch origin main` au démarrage : `origin/main` = `0b0fcb9`, ancêtre de la branche.

### 17.1 Arbitrages du propriétaire et suites

| Point du §12 | Arbitrage (mandat v1.1) | Suite |
|---|---|---|
| 1. Emprise couchée | confirmée (§2) ; étendue à « toutes les unités humaines couchées utilisant ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes » ; autres morphologies possibles | données déjà conformes (§16) ; registre : `MEC-0007` §6, annotations sous Q1.6 et GE-03 |
| 2. Valeurs expérimentales | confirmées (§7), « configurables et expérimentales » | registre : `MEC-0007` §6 ; aucune valeur changée |
| 3. Interface de rotation | « Ajouter une commande permettant d'orienter directement le personnage sélectionné vers une case désignée. » ; Z et X conservés | `BattleRules.RotateToward` ; mode « orienter », touche **F** (17.3) ; registre : M7-C04 complétée |
| 4. Bandeau | ne plus masquer la zone tactique utile (§6) | bande de commandes réservée sous le plateau (17.3) |
| 5. Touches 5 à 9 | présentation validée conservée, sauf corrections autorisées (§8) | conservée ; seuls les corps et le bandeau changent |
| 6. Demi-tour | « Ne pas modifier la règle actuelle du demi-tour. » | inchangée |
| 7. Incrément suivant | non tranché : « engager le développement du combat » après l'essai du propriétaire | ouvert |
| 8. Hauteur peinte des corps | corps dessinés et ciblés à leur volume ; trois états distincts (§3) | 17.3 |
| 9. Œil du soldat couché | « Modifier explicitement M7-C02. » : vision depuis la tête, position configurable par type et posture (§4) | 17.2 ; registre : M7-C01, M7-C02, M7-C06, §6 |
| 10. P4 de la touche 5 | « La correction de P4 dans le scénario de la touche 5 est explicitement validée. » | inchangée (§16.4) |

### 17.2 Simulation et registre

- **Position d'observation** (M7-C02 modifiée). `PostureShape` porte, outre la hauteur des yeux, un décalage longitudinal (vers la face) et un décalage latéral (vers la droite), nuls par défaut : les profils existants ne changent pas. L'œil est le centre de la case plus ces décalages dans le cadre de l'orientation (A8), exact dans ℚ(√2), et suit donc les huit orientations. Un seul calcul (`Perception.Eye`) sert à la perception et à l'affichage. La création refuse un œil qui n'est pas strictement à l'intérieur de l'emprise de sa posture (`InvalidProfile`) : l'œil reste dans le volume de l'unité, donc jamais dans un obstacle.
- **Valeur expérimentale du couché** : yeux à 350 mm, 450 mm devant le centre, sans décalage latéral, dans les deux `ObservationScenario.cs` (fantassin et civil). Le volume de 1 200 mm représente le corps de la tête aux pieds, la tête du côté de la face : l'œil est à 150 mm en retrait de l'avant du volume, là où le client dessine la tête (rayon 150 mm, sommet à 500 mm). Ce n'est pas une constante : chaque profil donne la sienne ; debout et agenouillé restent sur l'axe, à 1 650 et 1 050 mm.
- **Préfiltre de portée** élargi de l'écart de l'œil, |avant| + |latéral| sur chaque axe : sans cela, une cible à portée de la tête mais pas du centre serait écartée à tort (test dédié).
- **`BattleRules.ObservationPoint(KnownUnit, largeur de case)`** : l'œil exact converti en `double`, pour l'affichage seulement ; `null` quand la vue ne donne pas de profil, donc pour toute unité d'un autre camp (non-fuite).
- **`BattleRules.DirectionToward`** : l'orientation dont le secteur de 45° contient la direction d'une case vers une autre, en entiers exacts ; aucune direction entre centres de cases ne tombe sur une limite (tan 22,5° = √2 − 1, irrationnel).
- **`BattleRules.RotateToward`** : refus de commande de `Rotate`, dans le même ordre, sans orientation demandée ; la propre case de l'unité : « orientation inchangée », sans coût ; sinon `Rotate` vers `DirectionToward`, sans autre règle (sens, demi-tour, coût par huitième, volume balayé, refus sans coût, révélation par obstruction, rencontres, perception). La case n'est contrôlée ni contre la carte ni contre la connaissance.
- **Inchangés** : demi-tour, collisions, franchissement, règles des corps, points visés, ordre des contrôles, coûts.
- **Registre** (instruction « Mettre à jour MEC-0007 et les décisions concernées, en conservant leur historique ») : décision complémentaire dans la ligne « Décision du propriétaire » ; tableau « Décisions du 12 décembre 2026 » en section 2, extraits exacts du mandat ; annotations datées de M7-C01 (décalages, validation), M7-C02 (**modifiée**, règle en vigueur), M7-C04 (rotation vers une case), M7-C06 (origine du champ, de la portée et de la ligne de vue) ; section 6 (valeurs confirmées, emprise étendue, positions d'observation) ; annotations sous Q1.6 et GE-03. Aucun texte antérieur n'est effacé.

### 17.3 Client Godot

- **Corps** (§3) : la dalle de 120 mm est abandonnée ; toute unité couchée, corps compris, est peinte et ciblée à son volume (600 × 1 200 × 500 mm, orienté). Même forme pour les trois états ; la peinture les distingue, dans les palettes existantes, selon la direction de Kowlting (« la perte de couleur dit la mort ») : **couché volontaire**, couleur du camp, tête crème et nez (inchangé) ; **inconscient**, couleur à demi perdue, tête éteinte, sans nez, un « z » cerné d'encre ; **mort**, couleur de corps seule (gris, sarcelle sombre, bleu sombre), tête grise, sans nez, croix d'encre sur le buste. Aucune règle de ciblage n'est changée : la priorité M2 du clic s'applique à la nouvelle silhouette.
- **Bandeau d'événements** (§6) : une bande de commandes de 88 px est réservée entre le plateau et le bandeau d'unité, et le cadrage y fait tenir le plateau, qui ne passe plus sous le bandeau, à aucune taille de fenêtre. Dans la bande : la rangée d'actions, le bandeau d'événements, replié par défaut (titre et premières lignes, molette pour le reste), dépliable vers le haut par un chevron, et un bouton **Journal** qui y montre le journal du Joueur. Contenu inchangé : phrases du moteur, découvertes, cause d'interruption, ressources.
- **Œil** (§4) : le secteur de vision part de `ObservationPoint` ; la tête du couché, de 150 mm de rayon, est centrée sur l'œil (au bout du corps, au même endroit, quand l'œil n'est pas connu : autre camp, touches 5 à 9). Debout et à genou : inchangés.
- **Orienter vers une case** (§5) : touche **F** (« faire face », libre, à côté de D et G en AZERTY comme en QWERTY) ou bouton « Orienter » ; mode visible (bouton enfoncé, consigne et case survolée en cyan, cartouche « (5,3) → NE », flèche d'aperçu par `DirectionToward`, zone atteignable masquée) ; un clic gauche sur une case envoie `RotateToward`, sans marche ni sélection, même sur une case occupée ; mode à un coup (il se ferme après la commande : un clic d'habitude ne déclenche jamais une rotation payante) ; Échap, clic droit, F ou toute autre commande l'annulent. Z, X, Q, E, Alt / Option et la marche sont inchangés. Le client ne calcule ni coût, ni refus, ni orientation retenue.

### 17.4 Choix techniques (`CLAUDE.md` §2)

| Choix | Raison |
|---|---|
| Décalages de l'œil dans `PostureShape`, paramètres facultatifs nuls | position configurable par type et posture (§4), sans toucher les profils existants |
| Œil strictement dans l'emprise | l'œil ne peut être ni dans un obstacle ni au-delà d'un mur, l'emprise n'en chevauchant aucun |
| Cadre unique des huit orientations (`Footprint.Frame`, rendu interne) pour l'emprise et l'œil | l'œil et l'emprise ne peuvent pas diverger ; frontière du noyau respectée (`KernelBoundaryTests`) |
| `ObservationPoint` en `double`, calculé par le moteur | le client dessine depuis l'œil fourni (§4) sans rien calculer ; aucune règle ne relit ce `double` |
| `DirectionToward` et `RotateToward` dans le moteur | le client ne calcule aucune règle ; même chemin que `Rotate` |
| `RequestedOrientation` nulle sur un refus de commande de `RotateToward` | l'orientation dépendrait de la case d'une unité peut-être cachée (M6-C16) |
| Couché : 450 mm devant le centre | tête au bout du corps de 1 200 mm, cohérente avec le dessin ; les 420 mm relevés précédemment ne sont pas repris (§4) |
| Bande réservée plutôt que bandeau superposé | seule disposition où le bandeau ne peut jamais couvrir le plateau, à toute taille ; taille du plateau stable pendant une relecture (curseur stable) |
| Mode orienter à un coup, touche F | sécurité contre une rotation payante involontaire ; touche libre, proche des autres actions |

### 17.5 Tests et contrôles

- **Tests** : 529 sur 529 (465 avant v1.1). 16 cas du développeur du moteur (`ObservationEyeEngineTests` : validation, œil dans les 8 orientations, préfiltre, `DirectionToward`, `RotateToward` comparé à `Rotate`, non-fuite de `ObservationPoint`) ; 48 cas d'un agent indépendant, écrits à partir du contrat avec des attendus à la main : `ObservationEyeAcceptanceTests` (45 cas : œil dans les 8 orientations pour deux profils, champ et portée depuis l'œil comparés à un jumeau à l'œil centré, dans les deux sens ; couché derrière l'extrémité d'un mur et derrière un muret de 1 000 mm ; découverte en se couchant ; marche interrompue un pas plus tôt par un œil avancé ; rotation directe : coût, demi-tour, blocage avec et sans révélation, TU insuffisantes, propre case, tous les refus de commande, rencontres, objectif 6 ; aucun déplacement, posture, zone ni chemin changés ; jumeaux de non-fuite) et 3 tests de parité (scénario avec couchés et rotations directes ; batailles aléatoires à yeux décalés ; rotations directes aléatoires), qui exigent des situations où l'œil décalé change la perception.
- **Oracle** : `ObservationOracle.Eye` suit M7-C02 modifiée, par sa propre rotation exacte (`ExactOracles.EighthTurns`), sans le code du moteur.
- **Adaptations** (intention conservée) : `ObservationOracleTests`, œil couché attendu en (1 500 + 225√2, 3 000 − 225√2, 350) au lieu du centre (soldat face NE) ; `ProneFootprintConcordanceTests`, œil du moteur et de l'oracle attendu à la tête (450 mm devant le centre, 8 orientations) au lieu du centre. Prémisses du scénario certifié inchangées : aucun objectif ne change.
- **Contrôle fumée** : 404 contrôles sans affichage (377 avant v1.1). Adaptés, avec un commentaire : le relevé des couchés attend 500 mm pour un corps et la figure de son état ; le contrôle M2 sur un corps (touche 8) vise un point du volume ; le secteur du couché part de l'œil (9 contrôles). Ajoutés : 7 pour les corps et le bandeau (`BodiesAndEventsAsync` : trois états, ciblage des corps, bandeau à chaque pas d'une relecture, repli et dépliage, sept tailles de fenêtre, journal) ; 20 pour l'œil et l'orientation (`OrientAndEyeAsync` : debout et à genou inchangés, mode et annulations, huit cases désignées comparées au moteur avec œil, secteur et tête mesurés, rotations de 4 et 2 huitièmes, refus, non-fuite à 61 points de contrôle, touche 8 ; relevé des couchés réaffirmé à la fin, constat M1 de la relecture, §17.6). Aucun contrôle antérieur n'est réordonné.
- **Sabotages** (copies hors dépôt, suite complète à chaque fois) :

| Sabotage | Détecté par |
|---|---|
| œil laissé au centre (moteur) | 53 tests en échec, dont 34 d'acceptation et de parité, 11 du développeur |
| signe du décalage latéral, puis avant, inversé | 19 ; 54 |
| préfiltre non élargi | 6 |
| validation de l'œil à la limite incluse | 1 |
| propre case tournée au nord ; secteur voisin ; seuil de secteur approché | 3 ; 16 ; 4 |
| `RotateToward` sans contrôle de commande | 3 |
| corps revenus à la dalle de 120 mm (client) | 9 contrôles en échec |
| plateau remis sous la bande (client) | 6 |
| secteur remis au centre de la case (client) | 17 |
| clic du mode orienter qui marche ou sélectionne (client) | 12 |

### 17.6 Relecture indépendante

Agent distinct des producteurs (moteur, client, tests d'acceptation) ; il n'a pas modifié le dépôt. **Verdict** : « CONFORME AVEC RÉSERVES (mineures) », aucun constat important. Il a refait les commandes du dépôt et du client (529 tests, hooks 75, contrôle fumée 403 réussis avant la correction de M1, harnais intact, `ObservationScenario` identiques), vérifié la transcription contre le message du propriétaire et les 38 citations du registre octet pour octet, et appliqué 13 sabotages, tous détectés : 8 du moteur (œil au centre : 53 échecs ; préfiltre : 6 ; seuil de secteur : 4 ; fuite de l'orientation demandée sur un refus de commande : 2 ; propre case avant les refus de commande : 3 ; limite de la validation : 1 ; latéral inversé : 19 ; affichage sans √2 : 15) et 5 du client (secteur au centre : 17 ; clic du mode qui sélectionne : 7 ; inconscient peint comme mort : 4 ; plateau sous le bandeau : 6 ; mode non refermé après une commande : 14).

Constats et suites :
- **M1** le relevé des couchés du contrôle fumée n'était affirmé qu'à la fin de `LyingAsync` : les images des deux parties du LOT-1T v1.1 étaient relevées sans être vérifiées. Corrigé : contrôle réaffirmé à la fin d'`OrientAndEyeAsync`. Sabotage de vérification : emprise couchée peinte en travers seulement en mode orienter ; voir §17.7.
- **M2** parenthèse technique de M7-C02 écrite comme une règle générale (« debout ou agenouillée … décalages nuls »), alors que le profil admet des décalages à toute posture : reformulée, « avec les données expérimentales de la section 6 ».
- **R2** « 8 TU de debout à couché » : « entre debout et couché », comme le mandat.
- **R1** la validation de l'œil à l'intérieur strict de l'emprise est inscrite comme précision technique (M7-C01) : à confirmer par le propriétaire (§17.8).
- **R7** croix et « z » ajoutés à la perte de couleur de Kowlting : choix graphique du développeur, que le mandat lui laisse (§3), soumis au jugement du propriétaire (§17.8).
- **R3** homonymie du type et de la méthode `ObservationPoint` ; **R4, R5** couverture étroite mais suffisante du préfiltre et de la limite de validation ; **R6** touche F dans les touches 5 à 9, refus du moteur au clic, comme Z et X ; **R9** blocage d'une rotation testé au moteur seulement : notés, sans action.

### 17.7 Commandes et relevés

Exécutées dans le conteneur le 12 décembre 2026 sur l'arbre final, après la correction des constats de la relecture ; ce rapport et ses captures exceptés.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 529 réussis sur 529 (2 min 35 s) ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 (harnais et `CLAUDE.md` inchangés) |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 404 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| client : même contrôle sous `xvfb-run`, avec `--capture` (dossier créé avant) | 999 contrôles réussis (mesures de pixels en plus), 0 échec, 595 captures ; code 0 |
| sabotage de vérification de M1 (emprise couchée peinte en travers en mode orienter seulement), sans affichage | avant la correction : 403 réussis, 0 échec (non vu) ; après : 1 échec, le relevé réaffirmé (touche 8 : 1 écart, touche 0 : 11) ; code 1 |

Captures nouvelles, `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE-CAPTURES/` :

| Capture | Contenu |
|---|---|
| `11-v11-trois-etats-couches-touche-5.png` | touche 5 : P4 couché volontaire (jaune terni, tête crème, nez), H4 inconsciente (couleur à demi perdue, tête éteinte, « z »), P5 et N2 morts (gris et bleu sombre, tête grise, croix), chacun à son volume |
| `12-v11-bandeau-replie-interruption.png` | touche 0, marche de P1 interrompue au pas 7 : bandeau replié dans la bande sous le plateau, chevron, Journal ; corps C1 à son volume |
| `13-v11-bandeau-deplie.png` | même situation, bandeau déplié : cause, ressources, trois découvertes |
| `14-v11-fenetre-portrait-900x1200.png` | fenêtre en portrait, après Origine : le plateau tient au-dessus de la bande |
| `15-v11-mode-orienter.png` | P3, touche F : bouton enfoncé, consigne et case en cyan, cartouche « (5,3) → NE », flèche d'aperçu |
| `16-v11-couche-oeil-rotation-vers-h3.png` | P3 couché, tourné vers (12,7) par la rotation directe : « P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue). » ; secteur issu de la tête |

### 17.8 Limites et points à décider

- **Non vérifié** : souris, clavier et écran réels ; vrai plein écran (F11) et redimensionnement à la main, simulés par la taille de la fenêtre ; macOS et Windows. Les contrôles injectent des événements.
- **Plateau plus petit** : la bande réservée au bandeau réduit la zone du plateau de 708 à 620 px de haut à 1 280 × 900 (environ 12 %), dans tous les scénarios, touches 5 à 9 comprises, même quand le bandeau est vide. C'est le prix d'un bandeau qui ne recouvre jamais le plateau ; déplié à la demande, il en couvre le bas jusqu'au repli ou à la commande suivante. À juger à l'essai.
- **Lisibilité, à juger à l'essai** : les trois états couchés, dont la croix et le « z » ajoutés à la perte de couleur (R7) ; le cyan du mode orienter ; la tête du couché, plus petite (150 mm de rayon).
- **Valeur expérimentale** de l'œil du couché (350 mm de haut, 450 mm devant le centre) et **validation** de l'œil à l'intérieur strict de l'emprise (R1) : à confirmer en jeu.
- **Rotation bloquée** : aucune situation simple de la touche 0 ne la produit (le balayage d'un soldat reste dans sa case) ; elle est couverte par les tests du moteur.
- En mode orienter, l'étiquette d'une unité survolée garde sa bordure jaune, alors que le curseur passe au cyan : détail de présentation, sans effet.
- La parité aléatoire attribue les secteurs par `atan2`, en flottants, dans les tests seulement : sûr pour les petits écarts tirés, à plus de 0,01 rad de toute limite.
- **Captures** `01` à `10` : état antérieur au mandat v1.1 (corps en dalle, bandeau au-dessus de la rangée d'actions, secteur issu du centre), conservées comme trace ; l'état final est montré par `11` à `16`.
- **Ouvert** : décisions D1 à D11 de l'incrément de combat (§12, point 7).

### 17.9 CI

CI du commit `5a478cf` (relevé de la correction de l'emprise couchée) : [48964613982](https://github.com/mengpo1/bastion/actions/runs/48964613982) (push) et [48964619564](https://github.com/mengpo1/bastion/actions/runs/48964619564) (PR nº 42), en succès ; 465 tests, hooks 75, contrôle fumée 377, déclaration MEC-0007 reconnue. Résultats effectifs sur le commit du mandat v1.1, `5d02a6f856ecca9fbd20bad5e15f5977a2ced2a1` (code, tests, registre, rapport et captures), relevés par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [48986038954](https://github.com/mengpo1/bastion/actions/runs/48986038954) | push | succès (14:32:43 à 14:36:23 UTC) | toutes les étapes réussies ; `dotnet test` 529 sur 529 ; hooks 75, 0 échec ; contrôle fumée 404 réussis, 0 échec, « SMOKE : RÉUSSITE » |
| [48986043659](https://github.com/mengpo1/bastion/actions/runs/48986043659) | PR nº 42 | succès (14:32:45 à 14:37:11 UTC) | idem, et « Traçabilité simulation (PR) » réussie : « Déclaration MEC-0007 reconnue (fiche présente, décision « acceptée ») » |
| [48986062096](https://github.com/mengpo1/bastion/actions/runs/48986062096) | PR nº 42 (description mise à jour) | succès (14:32:57 à 14:35:52 UTC) | idem |

Ce relevé est publié par un commit qui ne modifie que ce rapport ; la CI de ce dernier commit est relevée dans la notification au propriétaire.

## 18. Validation du LOT-1T avant fusion (procédure courte)

Une quinzaine de minutes, dans Godot (section « Ouverture et lancement » du README du client). Chaque essai part de **R**. Les messages entre guillemets sont ceux du moteur, constatés par le contrôle fumée ; le détail pas à pas est au README du client (« Validation manuelle (touche 0) », dont les sections du LOT-1T v1.1). Un écart à l'une de ces étapes est une anomalie à signaler.

1. **Départ** : **5**, puis **0** (« à »). Seuls P1 à P4 sont dessinés ; la ferme et le mur à pleine hauteur, caisses et muret plus bas.
2. **Découverte à distance** : **P2**, puis **(3,10)** : au pas 2, H2 apparaît (« ! »), sans interruption.
3. **Interruption, bandeau, corps** : **P1**, puis **(11,1)**. N1 et le corps C1, repérés ensemble au pas 1 depuis les dernières observations (§19), n'arrêtent rien ; au pas 7, H1 apparaît et la marche s'arrête (32 / 60 TU). Le bandeau reste sous le plateau, replié : chevron pour le déplier puis le replier, molette pour défiler, bouton **Journal** pour le journal. C1 est peint à son volume, en sarcelle sombre, tête grise, croix ; tête en (15,1), corps sur (14,1) depuis l'ancrage (§20).
4. **Postures et partage** : **P4**, **D** : H3 apparaît par-dessus la caisse ; **P3** ne le voit pas et la case de H3 sort de sa zone ; **P4**, **G** : H3 disparaît, sans trace.
5. **Pivot (Z, X)** : **P3**, **X**, **X** : « P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue). » ; **Z** : H3 disparaît. **Q** / **E** tournent la vue, pas le soldat.
6. **Orienter vers une case (F)** : **P3**, **F** : bouton enfoncé, consigne et case survolée en cyan, flèche d'aperçu. Clic sur **(5,3)** : « P3 tourne vers NE, sens horaire ; coût : 1 TU. » ; P3 ne bouge pas et reste sélectionné, le mode se ferme. **F**, **Échap** : annulé, sans coût. **F**, clic sur la case de P3 : « P3 est déjà orientée NE : aucune rotation, aucun coût. ».
7. **Œil du couché** : **P3**, **C** (8 TU). Le secteur de vision part de la tête, au centre de la case depuis l'ancrage du couché (§20 ; 750 mm devant ce centre aux dernières observations, §19), et la tête est dessinée sur ce point ; le corps s'étend vers l'arrière. **F**, **(5,3)** : NE, 1 TU ; **F**, **(12,7)**, case de H3 encore caché (le survol n'en montre rien) : « P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue). » ; tête et secteur suivent la face, dans toutes les orientations essayées.
8. **Trois états couchés** : touche **5**. P4 couché volontairement (jaune terni, tête crème, nez) ; H4 inconsciente (couleur à demi perdue, tête éteinte, « z ») ; P5 et N2 morts (gris et bleu sombre, tête grise, croix). Chaque corps a la tête sur sa case et s'étend vers l'arrière, sur la case opposée à sa face (§20) ; il se vise par tout son volume.
9. **Acquis des touches 5 à 9** : touche **8**. Présentation inchangée, hormis le plateau un peu plus petit (bande réservée) et les corps ; **Terrain** ou **Alt** / **Option** tenue : les cases masquées se visent ; le curseur reste stable. **P1**, **F**, clic sur une case voisine : refus « sans profil », ni marche ni débit.
10. **Fenêtre** : redimensionner (plus petite, plus large, portrait), puis **F11** : le bandeau ne recouvre jamais le plateau.
11. **Débogage** : **DEBUG**, puis **Hostile** : la vue adverse n'apparaît qu'au panneau ; le plateau garde la vue du Joueur.

Si tout est conforme, le LOT-1T peut être clos ; la fusion de la PR nº 42 reste une décision distincte du propriétaire.

## 19. Dernières observations de validation (12 décembre 2026)

Mandat : `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-OBSERVATIONS-VALIDATION-transcription.md`, message du propriétaire du 12 décembre 2026, 15:10:42 UTC, archivé et indexé (`docs/mandates/README.md`). `git fetch origin main` au démarrage : `origin/main` = `0b0fcb9`, ancêtre de la branche.

### 19.1 Résultats de la validation du propriétaire

« Six des neuf essais du propriétaire sont satisfaisants. Traiter uniquement les observations restantes. » Observations restantes et suites :

| Observation | Constat ou décision du propriétaire | Suite |
|---|---|---|
| 1. Emprise couchée | « les jambes dépassent » ; nouvelle proposition expérimentale de 600 × 1 800 × 500 mm, « sous réserve de confirmation du propriétaire par transmission du présent mandat » ; « Ne pas raccourcir artificiellement le personnage pour le faire tenir dans sa case. » | mandat transmis, donc gabarit confirmé ; appliqué à toutes les unités humaines couchées (19.2) |
| 2. Position des yeux | « Aucun défaut précis n'est confirmé. » ; adapter le décalage longitudinal au nouveau gabarit ; le message se termine par « La position des yeux est validée » | couché : 350, **750**, 0 ; vérification automatique dans les huit orientations (19.4) |
| 3. Bandeau et journal | « Afficher chaque événement sur une ligne distincte. » au bandeau et au journal ; messages, contenu et chronologie conservés ; pas de refonte | 19.3 |

### 19.2 Gabarit couché de 1 800 mm et données

- **Profil** (fantassin et civil, les deux `ObservationScenario.cs`) : couché `PostureShape(new UnitBody(600m, 1800m, 500m), 350, 750)`. **Corps** des autres scénarios : `BattleScenarios.Lying` (client) et les copies des tests (`BattleTestData.Prone`, `BattleHiddenAcceptanceKit.Lying`, `ObservationKit`, constantes locales). Aucune règle ne change : le moteur applique au nouveau volume les collisions, contacts, rotations et la perception existants.
- **Dépassement** : en orientation cardinale, le corps dépasse de sa case de 150 mm devant et derrière ; en diagonale, ses coins vont à 600√2 ≈ 848,5 mm du centre par axe. Conséquences, toutes par les règles existantes : un corps ne se pose pas à moins de 900 mm du bord de la carte, d'un mur ou d'une case infranchissable dans le sens de sa longueur ; tout mur d'arête d'une case de 1 500 mm touche un couché diagonal ; se coucher contre un obstacle proche est refusé faute de place ; la rotation d'un couché balaie un disque de √(900² + 300²) ≈ 948,7 mm et se refuse donc près d'un obstacle (par exemple au pied de la ferme de la touche 0) ; deux couchés conscients dans deux cases voisines alignées se chevauchent.
- **Positions déplacées**, parce que le corps sortait de la carte (orientations inchangées) : touche 0, C1 de (15,1) à **(14,1)** et H4 de (15,3) à **(14,3)** ; touches 5 à 7, N2 de (0,0) à **(1,1)**, face SE (copie des tests comprise). Prémisses de l'oracle revérifiées : à la création, le Joueur ne voit personne ; H4 couché reste franchement caché pendant toute la marche de P1. Deux changements, inévitables : **N1 et C1 sont repérés ensemble au pas 1** (et non plus N1 au pas 1 puis C1 au pas 2 : tout emplacement de C1 dans le potager qui tient dans la carte est à portée dès le premier pas) ; H4 **agenouillé** serait vu à partir de la colonne 7 (et non 6). L'objectif 8 reste démontré : un neutre et un corps découverts à plus de 17 m n'interrompent pas la marche.
- **Registre** : décision complémentaire dans la ligne « Décision du propriétaire » de `MEC-0007`, annotation datée de la section 6 (gabarit et position d'observation), annotations sous Q1.6 et GE-03 ; aucun texte antérieur n'est effacé.

### 19.3 Une ligne par événement

- **Moteur** (`BattleResults.cs`, ajout sans changement de règle) : `WalkResult.Lines` et `UnitActionResult.Lines` donnent le compte rendu, puis un événement de connaissance par ligne ; `WalkStepReport.Events`, les événements d'un pas. `Message` est désormais `string.Join(" ", Lines)` : son texte est inchangé, ce que prouvent les tests existants qui comparent les messages mot pour mot.
- **Client** : le bandeau d'une marche écrit la cause, les ressources, puis chaque événement de chaque pas sur sa ligne ; la relecture écrit le message du pas, puis chacun de ses événements, puis la cause et l'invite ; les actions gardaient déjà une phrase par ligne. Le journal (débogage et historique du bandeau) garde chaque message du moteur et l'affiche ligne par ligne, l'entrée la plus récente en premier, les lignes d'une entrée dans l'ordre du moteur. Le message du haut de l'écran n'est pas modifié (hors du périmètre nommé par le mandat).

### 19.4 Choix techniques (`CLAUDE.md` §2)

| Choix | Raison |
|---|---|
| Déplacer d'une case les corps du bord de la carte, orientation conservée | plus petit changement de donnée qui garde les objectifs ; le personnage n'est pas raccourci |
| Œil couché à 750 mm | même retrait de 150 mm derrière l'avant du corps qu'en v1.1, donc toujours au niveau de la tête |
| `Lines` et `Events` calculés par le moteur | le client affiche sans découper de chaîne ni recomposer de phrase ; contenu identique par construction |
| Test du seuil de mur sur des cases de 1 800 mm (`ProneFacingNorthEast_…`) | avec des cases de 1 500 mm, aucun mur d'arête ne laisse passer un couché diagonal ; le seuil (e &gt; 1 800 − 1 200√2 ≈ 102,94 mm) montre toujours que le volume réel décide, et non le disque circonscrit |

### 19.5 Tests et contrôles

- **Tests** : 563 sur 563 (529 avant). 80 tests existants échouaient après les seuls changements de données de l'étape 1 (profils, `BattleScenarios.Lying`, `BattleTestData.Prone`), avant la mise à jour des constantes locales des tests ; la relecture, avec toutes les données de test à 1 800 mm, en compte 108 (76 méthodes) ; un agent les a adaptés, attendus recalculés depuis la géométrie (±900 au lieu de ±600, œil à 750 et 375√2 en diagonale), données de test devenues invalides déplacées au minimum avec un commentaire, aucun test supprimé, ignoré ni affaibli de propos délibéré. Intentions retouchées, à juger par la relecture : largeurs des voisins des tests de contact (1 200 et 1 600 mm) ; épaisseurs de mur du test de l'axe long (900 et 1 000 mm) ; muret ou caisse placés une case plus loin du couché ; le test de parité des couchés qui pivotent les fait d'abord marcher jusqu'à (4,1), la rotation étant refusée au pied de la ferme.
- **Tests d'acceptation indépendants** (34, agent distinct, attendus écrits à la main à partir du contrat) : `ProneTemplate1800AcceptanceTests` (emprise exacte dans les huit orientations, conscient, inconscient et mort, avec et sans profil ; dépassement ; refus au bord, contre un mur ou une case infranchissable ; contact et chevauchement ; se coucher refusé faute de place, coûts ; rotations refusées et acceptées ; œil à 750 mm dans les huit orientations, debout et à genou inchangés ; cible vue grâce à l'œil avancé ; muret ; cible vue par la seule partie qui déborde de sa case) et `MessageLinesAcceptanceTests` (`Message` = lignes jointes, compte rendu en tête, un événement par ligne, pour des ordres refusés, suspendus, complets, interrompus, à deux événements par pas, et des actions). Sensibilité vérifiée par l'agent : avec le gabarit 1 200 et l'œil à 450, 19 de ses 24 tests de gabarit échouent.
- **Contrôle fumée** : 412 sans affichage (404 avant). Adaptés, même intention : relevé des couchés à 1 800 et 750 mm, découverte conjointe de N1 et C1, bandeau de relecture et journal ligne par ligne. Ajoutés : `LyingOverhangAsync` (touche 5 : P4, P5, H4, N2 ; touche 0 : P3 dans les huit orientations ; emprise peinte et cadre de sélection hors de la case ; pointeur sur les pieds et la tête au-dessus d'une case voisine : l'unité en mode « unités », la case en mode « terrain », survol et clic ; tête sur l'œil du moteur) et `LinesAsync` (lignes du bandeau, de la relecture, du journal et de l'historique comparées aux lignes du moteur, sur une marche, un pas à deux événements et une action).

### 19.6 Procédure manuelle (complément au §18)

Touche **0**, **R** : **P1**, puis **(11,1)** : « Pas 1 : C1, N1 repérées (vue). » et « Pas 7 : H1 repérée (vue). » chacun sur sa ligne au bandeau (le déplier ou le défiler) et au **Journal**. Touche **5** : le corps de P4, en (1,2), dépasse sur (0,2) et (2,2) ; le pointeur sur ses pieds, au-dessus de (0,2), désigne P4 ; **Alt** tenue (ou **Terrain**), il désigne (0,2). Même essai pour la tête et les autres corps. Touche **0**, **P3**, **C** : la tête est au bout du corps, le secteur part d'elle. Détail : README du client, « Dernières observations du LOT-1T ».

| Capture | Contenu |
|---|---|
| `17-v12-couche-1800-debord-pieds-touche-5.png` | touche 5 : corps de P4 de 1 800 mm, qui dépasse de sa case ; pointeur sur ses pieds, au-dessus de (0,2) : P4 désigné |
| `18-v12-relecture-un-evenement-par-ligne.png` | touche 0, relecture d'une marche de P1 : message du pas, puis un événement par ligne (bandeau replié : seul le premier des deux événements du pas est visible ; le second se lit en dépliant) |
| `19-v12-journal-ligne-par-ligne.png` | journal du Joueur après la marche de P1 vers (11,1) : l'entrée, ligne par ligne (replié ; à déplier ou défiler) |

### 19.7 Limites et points à décider

- **Non vérifié** : souris, clavier et écran réels ; les contrôles injectent des événements.
- **Un pied non testé** : les pieds de P5 (touche 5) sont recouverts par P1 et P2 ; la règle vise à juste titre l'unité dessinée devant. Le contrôle le dit et vérifie l'autre extrémité.
- **Bandeau replié** : il montre le titre et les premières lignes ; les événements suivants se lisent au chevron ou à la molette, comme en v1.1.
- **Message du haut de l'écran** : toujours un seul paragraphe (le mandat nomme le bandeau et le journal). À dire si la même présentation est voulue là.
- **Rotation d'un couché près d'un obstacle** : plus souvent refusée qu'avec 1 200 mm (balayage de 948,7 mm), par la règle existante. À juger à l'essai.
- **Point de décision** : l'ordre de découverte N1 puis C1 de l'objectif 8 n'est plus réalisable avec ce gabarit dans le potager actuel ; ils apparaissent ensemble.
- **Point de décision, conséquence du gabarit** : un couché d'axe cardinal touche tout mur d'arête de sa case placé à ses extrémités, et un couché diagonal tout mur d'arête ; il est alors refusé (se coucher, s'y poser, y pivoter). À juger à l'essai si la règle actuelle (mur = obstacle fixe) reste voulue.
- **Point de décision, conséquence du gabarit** : deux couchés conscients dans deux cases voisines alignées dans le sens de leur longueur se chevauchent ; l'un des deux ne peut pas s'y coucher. À juger à l'essai.
- **Contrôles du client** : le cadre de sélection hors de la case n'est vérifié que pour P3 (les autres corps : emprise peinte et pointeur) ; le relevé « JournalLines » compte désormais des entrées, chacune affichée ligne par ligne.
- **Durée** : le générateur de parité (`TryAdd`) filtre par `BattleRules.Create` ; la classe de parité dure environ 39 s.

### 19.8 Relecture indépendante

Agent distinct des trois producteurs (adaptation des tests, client, tests d'acceptation) ; il n'a pas modifié le dépôt. **Verdict** : « CONFORME AVEC RÉSERVES (mineures) », aucun constat important. Il a refait les commandes du dépôt et du client (563 tests, hooks 75, contrôle fumée 412, harnais intact), vérifié la transcription du mandat contre le message du propriétaire (empreinte identique) et appliqué 9 sabotages, tous détectés : `Message` sans espace (56 échecs) ; œil couché à 450 (33) ; événements sur la première ligne (2) ; relecture jointe (15) ; bandeau d'un pas joint (1) ; journal de débogage d'une ligne par entrée (5) ; historique joint (4) ; emprise ramenée à la case (20) ; `BattleScenarios.Lying` à 1 200 (10).

Constats et suites :
- position des yeux de 750 mm dite « validée par le propriétaire » dans le résumé : reformulé (valeur du développeur ; citation exacte du propriétaire) ;
- « 80 » tests en échec non reproduit : conditions de mesure précisées (§19.5) ;
- « Trois corps » : H4, à la touche 0, est une unité couchée vivante ; corrigé en « trois unités couchées » ;
- commentaires et noms périmés : README du client (H4 en (14,3)), coordonnées de l'œil et du coin dans `ObservationEyeAcceptanceTests`, étendue de 900 mm dans `ObservationEngineTests`, gabarit et œil du commentaire de tête de `BattleBoard.cs`, phrase sur le disque circonscrit dans `BattleCreationTests` ; tests renommés `…SeesN1AndC1ThenH1BehindTheCorner` et `…WhoseHeadIsNearIt…` ; corrigés ;
- capture 18 repliée qui ne montre qu'un des deux événements : précisé (§19.6) ;
- murs d'arête et couchés voisins alignés : portés aux points à décider (§19.7) ; cadre de sélection vérifié pour P3 seulement, `JournalLines` en entrées, durée de la parité : notés (§19.7).

### 19.9 Commandes et relevés

Exécutées dans le conteneur le 12 décembre 2026 sur l'arbre final, après la correction des constats de la relecture ; ce rapport excepté.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 563 réussis sur 563 (1 min 47 s) ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 (harnais et `CLAUDE.md` inchangés) |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |
| `sha256sum` de la transcription du mandat | `89a81e55…291659d`, identique au relevé de la relecture |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 412 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| client : même contrôle sous `xvfb-run`, avec `--capture` (copie de travail du client, avant intégration) | 1 142 contrôles réussis, 0 échec ; captures `17` à `19` tirées de ce passage |

### 19.10 CI

CI du commit du mandat v1.1 (`5d02a6f`) et de son relevé (`6332559`) : succès (§17.9). Résultats effectifs sur le commit des dernières observations, `d5ed5b98a010266be048d5cff1214f578a04c723` (code, tests, registre, rapport et captures), relevés par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [48999000354](https://github.com/mengpo1/bastion/actions/runs/48999000354) | push | succès (16:40:37 à 16:45:14 UTC) | `dotnet test` 563 sur 563 ; hooks 75, 0 échec ; contrôle fumée 412 réussis, « SMOKE : RÉUSSITE » |
| [48999004960](https://github.com/mengpo1/bastion/actions/runs/48999004960) | PR nº 42 | succès (16:40:39 à 16:43:54 UTC) | idem, et « Déclaration MEC-0007 reconnue (fiche présente, décision « acceptée ») » |
| [48999031111](https://github.com/mengpo1/bastion/actions/runs/48999031111) | PR nº 42 (description mise à jour) | succès (16:40:55 à 16:44:59 UTC) | idem |

Ce relevé est publié par un commit qui ne modifie que ce rapport ; la CI de ce dernier commit est relevée dans la notification au propriétaire.

## 20. Ancrage du couché par la tête (nuit du 12 au 13 décembre 2026)

Décision du propriétaire du 12 décembre 2026, 19:13:14 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md`) ; autorisation de nuit du même jour, 20:45:55 UTC, priorité 2 (`docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md`). Étude : `docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md`. Condition de l'autorisation, remplie avant toute intégration : le noyau à pivot décentré est démontré, testé et jugé « CONFORME » par la relecture indépendante (`docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE.md`, §5), publié dans le commit `991f512`, CI verte (§20.9).

### 20.1 Règle intégrée

- Un couché, conscient, inconscient ou mort, est **ancré par la tête** : sa case (case de référence) est celle de sa tête ; son corps de 600 × 1 800 × 500 mm s'étend vers l'arrière, centre du volume 750 mm derrière le centre de la case, le long de la face. Debout et à genou, rien ne change.
- **Œil** : décalages (350, 750, 0) comptés depuis le centre du volume, donc au centre de la case ; sa position horizontale ne change plus d'une posture à l'autre.
- **Volumes réels** : collisions, contacts, vue, obstruction et occupation portent sur le volume exact, dans ℚ(√2) en diagonale. Les deux cases ne sont pas réservées ; elles servent à la lecture et à la désignation. Deux couchés de même sens sur deux cases voisines alignées se chevauchent toujours de 300 mm (précision du propriétaire) ; sur deux cases voisines en diagonale, 321,32 mm les séparent.
- **Rotations** : pivot au centre de la case de référence, volume balayé exact par le noyau, un rayon par coin (335,4 mm côté tête, 1 677,05 mm côté pieds). Se coucher face à un obstacle est admis quand l'arrière est libre (écart de 550 mm à un mur d'arête en orientation cardinale, 381,8 mm en diagonale) ; dos à un obstacle, refusé sans coût.
- Aucune autre règle n'est modifiée : marche, coûts, refus sans coût, révélation, interruption et non-fuite s'appliquent au nouveau volume.

### 20.2 Simulation

- `UnitBody.ForwardOffsetMm` : décalage signé du centre du volume le long de la face (−750 pour le couché, 0 sinon), validé (2 × |décalage| < profondeur) et compris dans l'égalité des volumes.
- Emprises (`UnitFootprints`, par `Footprint.AroundPivot`) ; géométrie des pas (`StepGeometry` : murs, cases infranchissables, bords, un rayon par coin) ; œil (`Perception.Eye`) ; préfiltres de la vue, du contact et des occupants majorés du décalage.
- Vue : `KnownUnit.ForwardOffsetMm` pour toute unité connue (il place le volume réel, sans rien dire du profil) ; `BattleRules.BodyCenter` (centre du volume, calculé exactement puis converti pour l'affichage) et `BattleRules.UnitCells` (case de référence, puis case arrière), lus par le seul client.
- Planification de la marche : le modèle reconstruit depuis la vue du Joueur reçoit le décalage des unités connues.

### 20.3 Données et scénarios

- Tous les couchés humains : `new UnitBody(600m, 1800m, 500m, -750m)` (client `BattleScenarios.Lying` ; profils des deux `ObservationScenario.cs` ; kits et constantes des tests).
- **Touche 0** : C1 revient de (14,1) à **(15,1)**, face à l'est, la colonne qu'il occupait avant les dernières observations ; ancré en (14,1), il aurait les pieds à 17,85 m de P1 et serait vu dès la création. Relevé au moteur : à la création, le Joueur ne voit personne ; marche de P1 vers (11,1) : « Pas 1 : C1, N1 repérées (vue). », « Pas 7 : H1 repérée (vue). », arrêt à 32 / 60 TU ; H4, couché derrière le muret, jamais vu. Les huit objectifs du scénario sont retrouvés par les tests et par le contrôle fumée.
- **Touches 5 à 9** : aucune position modifiée ; chaque couché a été relu contre l'intention de son essai (README du client, « Ancrage du couché (LOT-1T) »).
- **Données de test** déplacées au minimum, orientation conservée, avec un commentaire, là où le corps ancré chevauchait une unité ou un obstacle, ou sortait de la carte : `BattleSelectionTests`, `BattleViewTests`, `BattlePhaseTests` (carte de 4 × 2), `BattleHiddenAcceptanceTests`, `MessageLinesAcceptanceTests`, `ProneTemplate1800AcceptanceTests`, `ObservationEyeAcceptanceTests` (cibles et portées ; un muret ajouté au test de non-fuite), `BattleCreationTests` (seuils recalculés côté tête et côté pieds), `ProneFootprintConcordanceTests` (cas de rotation reconstruit).

### 20.4 Client Godot

- Corps, emprise peinte, silhouette de ciblage, cadre de sélection, étiquette et ordre de dessin autour du centre du volume, lu par `BattleRules.BodyCenter` et gardé en mémoire par pose : le recalcul exact à chaque mouvement du pointeur rendait la sonde du curseur 3,5 fois plus lente.
- Tête sur l'œil du moteur, au centre de la case ; le secteur de vision part de l'œil.
- Sélection et survol : les deux cases du couché (`BattleRules.UnitCells`), avec la présentation existante des cases mises en évidence ; en mode F, la seule case désignée.
- Règle du clic inchangée : les jambes, au-dessus de la case arrière, désignent le couché ; une partie vide de la case arrière, ou le mode terrain, désigne la case.

### 20.5 Choix techniques (`CLAUDE.md` §2)

| Choix | Raison |
|---|---|
| Décalage porté par le volume (`UnitBody`) | une seule donnée pour le moteur, la vue et le client ; un volume centré garde 0 et des résultats identiques (584 tests verts avec un décalage nul partout) |
| Œil compté depuis le centre du volume | la position dans le corps (350, 750) reste celle des dernières observations ; l'œil tombe au centre de la case sans cas particulier |
| Préfiltres majorés de 2 × \|décalage\| | majorants exacts en entiers, jamais plus serrés qu'avant ; éprouvés par sabotage (§20.7) |
| C1 en (15,1) | plus petit changement qui garde la création sans découverte et l'objectif 8 |
| Centre du volume gardé par pose dans le client | le client ne recalcule rien ; il évite de redemander le même calcul exact |
| Volumes synthétiques laissés centrés dans quelques tests (600 × 1 600, 600 × 2 200, 600 × 2 300, 1 200 × 600, préfiltre de l'œil) | dimensions étrangères au gabarit humain ; intention générique |
| Couché par défaut d'`ObservationKit.Custom` : œil 750 mm devant le centre du volume | l'œil reste au centre de la case, comme avant l'ancrage (constat 3 de la relecture) |

### 20.6 Tests et contrôles

- **Tests existants** : avec les seules données ancrées, 66 échouaient (518 réussis sur 584). Un agent les a adaptés (19 fichiers) : oracle indépendant mis à jour pour modéliser l'ancrage, attendus recalculés depuis la géométrie (coins dans ℚ(√2), œil au centre de la case), données déplacées (§20.3), huit tests renommés parce que leur nom énonçait un fait devenu faux. Aucun test n'a été supprimé, ignoré ni affaibli ; la relecture l'a vérifié (nombre de tests et d'assertions égal ou supérieur, aucun `Skip`). Deux intentions sont transformées, à connaître : dans `LyingDown_DiscoversAnEnemyThatOnlyTheHeadReaches`, l'œil descend au lieu d'avancer ; le profil couché local d'`ObservationEngineTests` prend l'œil du fantassin (350, 750), sans quoi l'œil, au-dessus d'un corps voisin, verrait ce que le test dit caché.
- **Tests d'acceptation indépendants** (`ProneAnchoringAcceptanceTests`, agent distinct, attendus calculés à la main depuis la spécification, API publique seulement) : 39 méthodes, 76 cas. Emprise et centre du volume dans les huit orientations, conscient, inconscient et mort, avec et sans profil ; arêtes du corps situées au millimètre par des sondes de contact ; œil au centre de la case dans toutes les postures et le long d'une suite de postures ; se coucher face à un mur d'arête, un muret ou une caisse, l'arrière libre (accepté ; écarts de 550 et 381,8 mm, de 600 et 431,8 mm), dos à un obstacle ou au bord de la carte (refusé sans coût) ; création au bord ; rotations autour de la tête (pieds sur un rayon de 1 677 mm, demi-tour dans le sens libre, sens choisi sur la vue du Joueur) ; couchés voisins (chevauchement de 300 mm, écart de 321,32 mm) ; case arrière (cardinale interdite à un debout, diagonale tenable à 47,06 mm des pieds, corps franchissables) ; vue par le seul centre du volume ou par les seules jambes, muret, révélation par obstruction ; contact au repos par les jambes ; vue du Joueur et non-fuite ; rotation vers une case calculée depuis la case de la tête ; zone et ordres d'un petit marcheur près d'un couché, connu ou caché, et d'un marcheur autour d'un couché en diagonale (trois cas ajoutés à la suite de la relecture, §20.7). Sensibilité : avec un décalage nul dans le corps couché du fichier, 62 cas sur 76 échouent. Une attente a été corrigée après lecture du moteur, ce que la relecture a accepté : la case de la tête d'un corps est dans la zone, les corps étant franchissables.
- **Contrôle fumée** : 428 contrôles (412 avant). Adaptés, même intention : relevés des couchés, emprise, cadre, ciblage, œil et tête, débord vers l'arrière. Ajoutés, 16 : P3 couché dans les huit orientations (centre du volume, emprise, deux cases au cadre et au survol) ; création et chargement des touches 5 à 9 et 0 ; retour.

### 20.7 Relecture indépendante

Agent distinct des producteurs ; il n'a rien modifié. **Verdict : « CONFORME AVEC RÉSERVES »**, aucun constat bloquant ni important ; 6 constats mineurs et 6 remarques. Il a refait les commandes (657 tests, contrôle fumée de 428 contrôles, compilations, format), vérifié à la main dans ℚ(√2) un échantillon d'attendus, les deux copies du scénario, la distance de 17,85 m et le registre (ajouts seulement, citations conformes aux transcriptions), et appliqué 10 sabotages, une modification à la fois :

| Sabotage | Échecs (sur 657) |
|---|---|
| emprise sans décalage (`UnitFootprints.Pose`) | 86 |
| décalage de signe inversé (`StepGeometry`) | 47 |
| préfiltre de la vue sans 2 × \|décalage\| | 10 |
| préfiltre du contact sans décalage | 8 |
| vue sans décalage (`BattleState.Describe`) | 49 |
| `UnitCells` de signe inversé | 6 |
| œil sans le décalage du corps | 61 |
| planification de la marche sans décalage | 1 (3 après les cas ajoutés, ci-dessous) |
| présélection des occupants sans 2 × \|décalage\| | **0** (2 après les cas ajoutés, ci-dessous) |
| rayons des coins permutés | 4 |

Suites données :
- constat 1, renvoi du registre à un §20 encore absent : le présent paragraphe ;
- constat 2, README du client « aucun n'a été déplacé » : corrigé (touches 5 à 9 ; C1 à la touche 0) ;
- constat 3, œil du couché par défaut du kit 750 mm derrière le centre de la case : corrigé comme proposé ;
- constat 4, présélection des occupants couverte par aucun test, alors que l'effet est observable (essai du relecteur) : l'agent des tests d'acceptation a ajouté deux cas, un marcheur de 100 × 100 mm tenu hors de la case arrière d'un couché connu, où seules les jambes arrivent, et le même marcheur près d'un couché caché, dont le pas est refusé sur l'état réel avec révélation par obstruction ; ce sabotage fait désormais échouer ces deux cas (« Failed: 2, Passed: 74, Total: 76 » sur la classe, constaté par l'agent puis refait par l'orchestrateur sur une copie neuve). Limite : seule la présélection des translations est couverte ; aucun cas ne rend la présélection d'une rotation dépendante de ce terme ;
- constats 5 et 6, champ inutilisé de `StepGeometry`, commentaire périmé de `BattleActions` : corrigés ;
- remarque 7, planification de la marche détectée par un seul cas : un troisième cas ajouté, la zone d'un marcheur autour d'un couché diagonal connu (case arrière exclue, 18 TU pour contourner la tête au lieu de 6), et le petit marcheur la détectent aussi : 3 échecs (« Failed: 3, Passed: 73, Total: 76 » sur la classe, refait de même) ;
- remarque 9, paramètres `ForwardOffsetMm = 0` facultatifs : conservés (paramètre ajouté en dernière position ; le seul constructeur du moteur le transmet, et son oubli fait échouer 49 tests) ;
- remarque 11, atténuation des volumes masquants selon deux axes : décrite au README du client ;
- remarque 12, valeur tronquée dans un commentaire : corrigée ;
- remarques 8 et 10 : sans suite (`UnitCells` réservé à l'affichage ; intention transformée signalée au §20.6).

### 20.8 Commandes et relevés

Exécutées dans le conteneur le 12 décembre 2026, sur l'arbre final du commit d'intégration, avant la rédaction des seuls champs de ce paragraphe.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 660 réussis sur 660 (1 min 52 s) ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 (harnais et `CLAUDE.md` inchangés) |
| `git diff --quiet HEAD -- .claude scripts/harness .github CLAUDE.md docs/decisions docs/references` | code 0 |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 428 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| sabotages (a) et (b) du §20.7, refaits sur une copie neuve de l'arbre : `dotnet test --filter "FullyQualifiedName~ProneAnchoring"` | « Failed: 2, Passed: 74, Total: 76 » puis « Failed: 3, Passed: 73, Total: 76 » ; codes 1 ; copie restaurée, identique à l'arbre (`diff -rq`) |

### 20.9 CI

CI du commit du noyau, `991f512191bde4e194447676d25b357da9804396`, relevée par l'API GitHub : trois exécutions « build-test », toutes réussies.

| Exécution | Déclencheur | Conclusion |
|---|---|---|
| [49026711448](https://github.com/mengpo1/bastion/actions/runs/49026711448) | push | succès (21:10:43 à 21:13:55 UTC) |
| [49026716726](https://github.com/mengpo1/bastion/actions/runs/49026716726) | PR nº 42 | succès (21:10:46 à 21:14:06 UTC) |
| [49026764280](https://github.com/mengpo1/bastion/actions/runs/49026764280) | PR nº 42 (description mise à jour) | succès (21:11:14 à 21:13:58 UTC) |

La CI du commit d'intégration est relevée par le commit suivant.

### 20.10 Procédure manuelle (complément au §18)

Dans Godot, chaque essai part de **R** ; détail au README du client, « Ancrage du couché (LOT-1T) ».
1. Touche **0**, **P3**, **C** : P3 se couche, tête en (2,5), face au nord ; le corps s'étend vers le sud, sur (2,6) ; la boîte jaune entoure le corps et chacune des deux cases ; le secteur part de la tête, au centre de (2,5).
2. **X** : P3 pivote vers le nord-est autour de sa tête ; le corps passe au-dessus du coin commun, vers (1,6).
3. Pointeur sur le corps : (2,5) et (1,6) s'allument ; sur les jambes, au-dessus de (1,6) : P3 ; **Alt** tenue : (1,6) seule ; sur une partie vide de (1,6) : (1,6) seule.
4. Touche **5** : P4 en (1,2), corps sur (0,2) ; P5 en (2,3), corps vers (1,4), où se tient P1, sans chevauchement ; H4 en (6,3), corps sur (6,4) ; N2 en (1,1), corps vers (0,0). Pointeur sur les jambes de P4, au-dessus de (0,2) : P4 désigné, ses deux cases allumées.
5. Touche **0**, **P1**, puis **(11,1)** : « Pas 1 : C1, N1 repérées (vue). » puis « Pas 7 : H1 repérée (vue). », 32 / 60 TU ; C1 a la tête en (15,1) et le corps sur (14,1).

| Capture | Contenu |
|---|---|
| `20-v13-ancrage-touche-5.png` | touche 5 : P4 (est), P5 (nord-est), H4 (nord) et N2 (sud-est), chacun la tête sur sa case et le corps vers l'arrière |
| `21-v13-ancrage-p4-jambes-deux-cases.png` | pointeur sur les jambes de P4, au-dessus de (0,2) : P4 désigné, (1,2) et (0,2) mises en évidence |
| `22-v13-ancrage-p3-diagonale-survol.png` | touche 0 : P3 couché face au nord-est, survolé : (2,5) et (1,6) mises en évidence (P3 est derrière le mur de la ferme, rendu translucide) |

Les captures viennent du passage sous Xvfb de la copie de travail du client, dont le code ne diffère de l'arbre publié que par des commentaires.

### 20.11 Limites et points à décider

- **Huit comportements validés** : le dépôt ne les énumère pas (« huit résultats satisfaisants sur neuf ») ; les essais du §18, du §19.6 et du README sont retrouvés par le contrôle fumée et les tests ; la correspondance un à un relève de la validation du propriétaire.
- **Rotation d'un couché** : plus libre côté tête (rayon de 335,4 mm), plus contrainte côté pieds (1 677,05 mm), conséquence du pivot sur la tête (étude, §2.4) ; aucun scénario du client n'exerce de refus. À juger à l'essai.
- **Ordre de dessin** d'un couché à cheval sur deux cases : il suit la profondeur du centre du volume et peut être imparfait près d'un voisin, comme pour les autres grands volumes.
- **Lisibilité** des boîtes et du curseur sur deux cases : jugement du propriétaire.
- **Non vérifié** : écran, souris et clavier réels (entrées simulées par le contrôle fumée).

## 21. Consolidation du LOT-1T (nuit du 12 au 13 décembre 2026)

Autorisation de nuit du 12 décembre 2026, 20:45:55 UTC, priorité 3 (même transcription qu'au §20) : concordance entre la simulation et le dessin, transitions de posture, rotations, collisions, contacts, perception, ciblage des parties du corps, non-fuite ; correction des défauts ; validation manuelle courte ; registre et rapport. Constats et contrôles seulement : aucune règle nouvelle, aucune modification du moteur, aucune refonte graphique ou ergonomique. Aucun défaut n'a été trouvé, ni dans le moteur ni dans le client.

### 21.1 CI du commit d'intégration

CI du commit d'intégration, `f961dc8dded8100f28b41ed345e722dff91c87e1`, relevée par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [49041265001](https://github.com/mengpo1/bastion/actions/runs/49041265001) | push | succès (23:38:37 à 23:43:38 UTC) | `dotnet test` 660 sur 660 ; hooks 75, 0 échec ; contrôle fumée 428 réussis, « SMOKE : RÉUSSITE » |
| [49041269261](https://github.com/mengpo1/bastion/actions/runs/49041269261) | PR nº 42 | succès (23:38:40 à 23:43:52 UTC) | idem ; déclarations de la description précédente reconnues (MEC-0007, TECHNIQUE) |
| [49041300900](https://github.com/mengpo1/bastion/actions/runs/49041300900) | PR nº 42 (description mise à jour) | succès (23:39:01 à 23:42:22 UTC) | idem ; trois déclarations reconnues, dont « MEC-0007 — ancrage du couché par la tête » |

### 21.2 Se coucher face à un obstacle, dans le scénario jouable

À sa priorité 2, l'autorisation demande de « vérifier la possibilité de se coucher face à un obstacle lorsque l'espace arrière est libre ». Le §20.1 l'a constaté par les tests, sur des cartes ouvertes, face à un mur d'arête. C'est désormais aussi un geste du scénario de la touche 0 :
- P4, à genou en (1,7) face à l'est, derrière la caisse pleine de 1 300 mm en (2,7), se couche : « P4 passe en posture couchée ; coût : 4 TU, 0 d'énergie. » Tête en (1,7) ; corps de x = −150 à 1 650 mm, sur (0,7) ; extrémité avant à 600 mm de la face de la caisse, pieds à 600 mm du bord de la carte. Avec le corps centré des dernières observations, le même geste est refusé sans coût : l'avant irait à 2 400 mm, 150 mm dans la caisse.
- Couché face à la caisse, P4 ne voit pas H3 et H3 ne le voit pas : la caisse coupe chaque ligne, ce que l'oracle vérifie point par point.
- Debout : « P4 passe en posture debout ; coût : 8 TU, 0 d'énergie. H3 repérée (vue). » L'œil reste à l'aplomb du centre de (1,7), à 1 050, 350 puis 1 650 mm de haut.
- Rotations du couché : vers N, NE, SE et S, acceptées, autour de la tête ; vers NW et SW, refusées sans coût, le coin de la caisse étant sur l'axe du corps ; demi-tour refusé dans les deux sens, demandé directement, par une case visée ou par quarts de tour.
- **À connaître pour l'essai** : tourné de côté (N, NE, SE ou S), P4 a les pieds hors de l'abri de la caisse ; H3 le voit alors par les deux coins des pieds, sans que le Joueur voie H3 ni reçoive de signal. C'est la vue sur le volume réel, telle que décidée ; ce n'est pas un défaut.

### 21.3 Couverture des thèmes

Relevé par l'agent de tests indépendant, complété des contrôles ajoutés (§21.4).

| Thème | Couverture | Reste |
|---|---|---|
| Concordance moteur, vue et dessin | `ProneAnchoringScenarioTests` (vue de P4 : volume, décalage, centre, cases, œil) ; `ProneAnchoringAcceptanceTests` ; `ProneFootprintConcordanceTests` ; `ObservationParityTests` (moteur et oracle après chaque commande et chaque pas) ; contrôle fumée : `LyingSurvey` à chaque image, désormais vérifié jusqu'à la dernière, `LyingAsync` (P3, huit orientations), `AnchorAsync`, `LyingAtCrateAsync` (P4) | — |
| Transitions de posture | `ProneAnchoringScenarioTests`, `ProneAnchoringAcceptanceTests`, `ProneTemplate1800AcceptanceTests`, `ObservationAcceptanceTests` ; contrôle fumée : tête au même point du sol pour P4 (à genou, couché, debout) et P3 (debout, couché, à genou, debout) | — |
| Rotations | `ProneAnchoringScenarioTests` (P4 près de la caisse), `ProneAnchoringAcceptanceTests`, `ProneTemplate1800AcceptanceTests`, `ProneFootprintConcordanceTests`, `PivotRotationTests` ; contrôle fumée : `LyingAsync`, `LyingAtCrateAsync` (P4 couché face à sa caisse : vers SE et S, puis refus vers SW) | présélection des occupants d'une rotation : aucun cas ne dépend du terme 2 × \|décalage\| (§20.7) |
| Collisions | les mêmes fichiers, dont les couchés voisins, la case arrière, les petits marcheurs et la création au bord | — |
| Contacts | sondes des flancs des jambes de P4 (`ProneAnchoringScenarioTests`) ; contact au repos par les jambes (`ProneAnchoringAcceptanceTests`) ; `ProneFootprintConcordanceTests` ; `ObservationAcceptanceTests` | — |
| Perception | `ProneAnchoringScenarioTests` (caisse, pieds vus par H3), `ProneAnchoringAcceptanceTests`, `ProneTemplate1800AcceptanceTests`, `ObservationEyeAcceptanceTests`, `ObservationAcceptanceTests`, `ObservationOracleTests` ; contrôle fumée : `ObservationAsync`, `ActionsAsync`, `OrientAndEyeAsync`, `LyingAtCrateAsync` (vue Hostile : P4 couché face au sud, source « vue ») | l'unité hostile qui voit P4 n'est pas relevée par le client : la vue du moteur ne le dit pas |
| Ciblage des parties du corps | moteur : points visés du volume réel dans les huit orientations (`ProneFootprintConcordanceTests`, `ObservationOracleTests`) ; client : jambes au-dessus de la case arrière, tête, deux cases, mode terrain (`LyingOverhangAsync`, `LyingAsync`, `LyingAtCrateAsync`) | l'API ne dit pas quels points sont vus ; les nouveaux cas jugent le verdict |
| Non-fuite | sondes cachées, vues inchangées après un refus ou une vue d'un seul camp (`ProneAnchoringScenarioTests`) ; `ProneAnchoringAcceptanceTests`, `ObservationAcceptanceTests`, `ObservationEyeAcceptanceTests`, `BattleHiddenNonLeakTests` ; contrôle fumée : non-fuite relevée aux 31 points de contrôle d'`ActionsAsync` et aux 61 d'`OrientAndEyeAsync` (touche 0), ainsi que dans `HiddenAsync`, `CursorAsync` et `TerrainAsync` ; `LyingAtCrateAsync` : après la vue Hostile, consultée au seul panneau de débogage, retour à la vue du Joueur sans H3, sans ligne au journal ni événement, état inchangé | `LyingAtCrateAsync` ne relève pas l'ensemble des textes de l'interface ; ses gestes sont couverts par `ProneAnchoringScenarioTests` |

### 21.4 Tests et contrôles ajoutés

- **`ProneAnchoringScenarioTests`** (agent de tests indépendant, distinct des producteurs ; attendus calculés à la main, coûts lus dans le profil) : 7 méthodes, 11 cas. Ils couvrent les gestes du §21.2. S'y ajoutent les flancs des jambes de P4, situés au millimètre par deux sondes cachées : avec le contact exact, le geste est admis ; avec 1 mm de chevauchement, il est refusé sans coût, et la sonde touchée est révélée par obstruction. Sensibilité : sur 12 sabotages, 11 font échouer au moins un cas, et chaque cas échoue sous au moins un sabotage. Le douzième sabotage (points visés sans décalage) ne fait échouer aucun de ces cas, mais 32 tests ailleurs.
- **Contrôle fumée**, de 428 à 438 contrôles :
  - `LyingAtCrateAsync`, 9 contrôles.
    - Le coucher et le lever de P4 (§21.2) sont comparés au moteur sur l'état d'avant, et le coût affiché au coût débité. Le corps, l'emprise et la tête sont comparés à des valeurs écrites en clair, ainsi que le cadre de sélection et le survol sur les deux cases.
    - Depuis R, P4 se couche, pivote vers SE puis S, puis son pivot vers SW est refusé ; chaque résultat est comparé au moteur de la même façon. Après chaque pivot, le centre du volume du moteur est à l'attendu, 750 mm derrière la tête, l'emprise peinte autour de lui, et la tête au centre de (1,7). Au refus, rien ne bouge et rien n'est débité.
    - Au débogage, la vue Hostile montre P4, source « vue », comme le moteur, sans que le Joueur voie H3 ; le retour à la vue du Joueur ne change ni l'état, ni le journal, ni le bandeau.
    - La tête est relevée au même point du sol à chaque posture, pour P4 puis pour P3.
  - Un contrôle final des relevés de `LyingSurvey`. Les images prises après sa dernière vérification (55 images, 52 relevés de couchés, touches 0 et 5 à 9) n'étaient vérifiées par aucun contrôle ; elles le sont maintenant, sans écart. Un sabotage limité à ces images ne fait échouer que ce contrôle.
- Aucun test ni contrôle existant n'est modifié : les messages des 428 contrôles antérieurs sont identiques, aux durées mesurées près.
- **README du client** : gestes 5 et 6 de la section « Ancrage du couché (LOT-1T) », paragraphe de consolidation, et phrase des limites corrigée : une rotation refusée d'un couché est désormais essayée par le contrôle fumée. **Registre** : une puce de constat dans le bloc d'ancrage de MEC-0007, sans règle nouvelle.

### 21.5 Relecture indépendante

Agent distinct des producteurs (tests : agent de tests indépendant ; client : agent du contrôle fumée), travaillant sur une copie de l'arbre, sans commande git d'écriture. Verdict : **« CONFORME AVEC RÉSERVES »** ; aucun constat bloquant ni important.

- **Ré-exécutions** : `dotnet test` 671 sur 671 ; contrôle fumée 436 réussis, 0 échec. Les messages des 428 contrôles antérieurs sont identiques à ceux du témoin `f961dc8` (428 réussis), à une durée mesurée près. CI de `f961dc8` relevée par l'API GitHub. `test-hooks.sh` n'a pas été lancé par le relecteur : il crée des dépôts git temporaires (`git init`, `commit`), ce que sa consigne excluait ; il l'est au §21.6.
- **Sabotages** : les 12 sabotages de l'agent de tests ont été rejoués, avec les mêmes résultats. Le relecteur en a ajouté 5 :

  | Sabotage | Résultat |
  |---|---|
  | M1, moteur : occupants d'un changement de posture calculés sur un corps centré | 5 échecs sur 671 |
  | M2, client : tête debout et à genou peinte 100 mm devant l'œil | 3 échecs au contrôle fumée |
  | M3, client : emprise peinte centrée | 35 échecs |
  | M4, client : repère d'orientation de P4 couché en (1,7) non dessiné | 1 échec, au seul contrôle final des relevés |
  | M5, contrôle fumée : marque des relevés posée plus tard | 1 échec |

- **Constats mineurs**, tous traités :
  1. README du client : la phrase selon laquelle aucun scénario n'essaie une rotation refusée d'un couché était inexacte. Corrigée : le refus est essayé par le contrôle fumée (touche 0, vers SW) et par les tests du moteur (`ProneAnchoringScenarioTests`, vers NW, SW et W).
  2. La validation manuelle n'essayait pas la rotation de P4 couché face à sa caisse. Deux contrôles sont ajoutés au contrôle fumée (§21.4 : pivots vers SE et S, vue Hostile, refus vers SW), avec l'étape 3 du §21.7, dont les phrases sont relevées par ces contrôles.
  3. Ligne « Non-fuite » du §21.3 trop générale : les points de contrôle sont désormais comptés et les fonctions nommées.
  4. §21.4 : les gestes comparés au moteur sont désormais nommés.
- **Remarques** :
  - suivies : étape 6 du §21.7 réécrite (partage dans le camp, phrases relevées) ; accords (P5 et N2 mortes) ; puce du registre datée ; §21.2 rattaché à la priorité 2 et au §20.1 ;
  - laissées en l'état, sans effet sur les verdicts : quelques assertions tautologiques ; limites de sensibilité connues (§21.4) ; contrôle final qui exige au moins un relevé de couché ; repli des lignes du README ; champ `Cost` d'une rotation refusée, égal au coût configuré comme le documente le moteur, sans aucun débit.

**Vérification du delta**, par le même relecteur, avant le commit : contrôles de rotation, README, rapport, registre et captures 25 et 26. Verdict : **« CONFORME »**.
- Les deux contrôles ajoutés ont des attendus en clair, comparent au moteur sur l'état d'avant et n'affectent aucun contrôle existant : sur les 436 messages déjà relevés, 434 sont identiques, un ne diffère que par une durée mesurée, et le contrôle final par ses seuls comptes.
- Contrôle fumée sur sa copie : 438 réussis, 0 échec. Trois sabotages ciblés font chacun échouer le seul contrôle visé :

  | Sabotage | Résultat |
  |---|---|
  | D1, phrase attendue du refus, « vers SW » remplacé par « vers W » | 1 échec |
  | D2, direction attendue après le refus | 1 échec |
  | D3, phrase du refus changée dans le moteur | 1 échec, bien que le client répète le moteur : l'attendu est écrit en clair |

- Constats 1 à 4 et remarques 5 à 8 réglés sans inexactitude ; chaque phrase du §21.7 se retrouve dans le journal de son exécution. Trois remarques de précision, appliquées : la raison donnée pour `test-hooks.sh`, la description de M2, et un commentaire d'en-tête de `LyingAtCrateAsync` qui attribuait à H3 la vue de P4, ce que le contrôle ne relève pas.

### 21.6 Commandes et relevés

Exécutées dans le conteneur le 13 décembre 2026, sur l'arbre final du commit de consolidation, sans autre exécution en cours, avant la rédaction des seuls champs de ce paragraphe.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 671 réussis sur 671 (1 min 55 s) ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 : harnais et `CLAUDE.md` inchangés ; `origin/main`, relevé par `git fetch`, est `0b0fcb9`, ancêtre de HEAD |
| `git diff --quiet HEAD -- .claude scripts/harness .github CLAUDE.md docs/decisions docs/references src/Bastion.Simulation` | code 0 : moteur inchangé depuis le commit d'intégration |
| `git diff --quiet HEAD -- tests/Bastion.Simulation.Tests` | code 0 : aucun test existant modifié, un fichier ajouté |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 438 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| client, sous Xvfb : `xvfb-run … -- --smoke-test --capture=<dossier>` (agent du contrôle fumée, avant la retouche de deux commentaires) | 1 167 « SMOKE OK » (438 contrôles et 729 captures), 0 échec, « SMOKE : RÉUSSITE » ; code 0 ; les captures 23 à 26 sont identiques octet pour octet (`cmp`) à ses images 670, 671, 678 et 681 |

### 21.7 Validation manuelle courte

Une dizaine de minutes, dans Godot (README du client, « Ouverture et lancement »). Elle reprend l'essai resté insatisfaisant, l'emprise du couché, et vérifie au passage les acquis. Chaque essai part de **R**. Les phrases entre guillemets sont celles qu'affiche le client (message du moteur, bandeau d'événements, panneau de débogage), relevées par le contrôle fumée. Un écart est une anomalie à signaler.

1. **Corps ancrés** : touche **5**. P4 couché en (1,2) face à l'est, corps sur (0,2) ; P5 et N2 mortes, H4 inconsciente : chaque corps a la tête sur sa case et s'étend vers l'arrière, en trois états distincts. Pointeur sur les jambes de P4, au-dessus de (0,2) : P4 désigné, (1,2) et (0,2) allumées ; **Alt** tenue : (0,2) seule.
2. **Se coucher face à la caisse** : touche **0**, **P4**, **C** : « P4 passe en posture couchée ; coût : 4 TU, 0 d'énergie. » Tête en (1,7), corps sur (0,7), à distance de la caisse ; la tête n'a pas bougé. **D** : « P4 passe en posture debout ; coût : 8 TU, 0 d'énergie. H3 repérée (vue). »
3. **Pivoter couché face à la caisse** : **R**, **P4**, **C** ; **X** : « P4 tourne vers SE, sens horaire ; coût : 1 TU. » ; **X** : « P4 tourne vers S, sens horaire ; coût : 1 TU. » Le corps pivote autour de la tête, qui reste en (1,7). **DEBUG**, puis **Hostile** : « P4 — Joueur, consciente apte, couchée, (1,7), face S ; source : vue », alors que le Joueur ne voit pas H3 (§21.2, « À connaître pour l'essai ») ; **Joueur**, puis **DEBUG** pour refermer le panneau. **X** : « Rotation de P4 vers SW refusée : le volume balayé chevaucherait un obstacle. » ; rien ne bouge, 54 TU avant et après.
4. **Pivoter couché** : **P3**, **C** (8 TU) : tête en (2,5), corps vers le sud, secteur partant de la tête. **X** : P3 pivote vers le nord-est autour de sa tête ; le corps passe au-dessus du coin commun. Survol : (2,5) et (1,6) allumées.
5. **Marche et découvertes** : **P1**, puis **(11,1)** : « Pas 1 : C1, N1 repérées (vue). » puis « Pas 7 : H1 repérée (vue). », arrêt à 32 / 60 TU ; C1 a la tête en (15,1) et le corps sur (14,1).
6. **Partage et pivot** : **P4**, **D** (4 TU) : « H3 repérée par la vue de P4. » ; **P3** : H3 reste dessinée, sa case (12,7) sort de la zone de P3 ; **P4**, **G** (4 TU) : « H3 n'est plus visible. », H3 disparaît, sans trace. **R**, **P3**, **X** : nord-est (1 TU), rien ; **X** : est (1 TU), « H3 repérée par la vue de P3. »
7. **Acquis** : touche **8**, **Terrain** ou **Alt** tenue : les cases masquées se visent. **DEBUG**, puis **Hostile** : la vue adverse n'apparaît qu'au panneau. Fenêtre redimensionnée : le bandeau ne recouvre pas le plateau.

| Capture | Contenu |
|---|---|
| `23-v13-p4-couche-face-caisse-survol.png` | touche 0 : P4 couché face à la caisse, survolé ; ses deux cases mises en évidence ; la caisse, devant lui pour la caméra, rendue translucide |
| `24-v13-p4-debout-voit-h3.png` | touche 0 : P4 debout après s'être couché ; H3 repérée par-dessus la caisse |
| `25-v13-p4-couche-face-sud-vue-hostile.png` | touche 0 : P4 couché, tourné vers le sud ; au débogage, la vue Hostile le compte, source « vue », alors que le plateau, vue du Joueur, ne montre pas H3 |
| `26-v13-p4-rotation-sw-refusee.png` | touche 0 : pivot de P4 vers SW refusé, phrase du moteur ; 54 / 60 TU, rien n'a bougé |

### 21.8 Limites et points à décider

- Les points du §20.11 restent ouverts : correspondance des huit comportements validés ; rotation plus contrainte côté pieds, désormais exercée dans le client (P4, couché face à sa caisse, ne peut pivoter vers SW ; étape 3 du §21.7) ; ordre de dessin d'un couché sur deux cases ; lisibilité des boîtes et du curseur.
- **Pieds exposés** d'un couché tourné de côté derrière un abri bas (§21.2) : conséquence de la règle, à juger à l'essai. Le Joueur n'en reçoit aucun signal ; mémoire et radio sont hors du périmètre (mandat LOT-1T, §12).
- **Présélection des occupants d'une rotation** : aucun cas ne la rend dépendante du décalage (§20.7).
- **Non vérifié** : écran, souris et clavier réels.

## 22. Bilan de la nuit du 12 au 13 décembre 2026

Autorisation de nuit du 12 décembre 2026, 20:45:55 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md`). Un commit par priorité, sur la branche `claude/lot-1t-observation-tactique` (PR nº 42, brouillon, non fusionnée).

| Priorité | Travail | Commit | CI |
|---|---|---|---|
| 1 — noyau géométrique | rotation autour d'un pivot décentré, démontrée en arithmétique exacte, tests indépendants, relecture conclue « CONFORME » (`docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE.md`) | `991f512` | trois exécutions réussies (§20.9) |
| 2 — intégration | ancrage du couché par la tête dans la simulation et le client ; 76 cas d'acceptation indépendants ; relecture « conforme avec réserves » (§20) | `f961dc8` | trois exécutions réussies (§21.1) |
| 3 — consolidation | se coucher et pivoter face à un obstacle dans le scénario jouable ; 11 cas indépendants ; contrôle fumée de 438 contrôles ; relecture « conforme avec réserves », puis delta « conforme » ; validation manuelle courte (§21) | `eec7c41` | trois exécutions réussies : [49051858751](https://github.com/mengpo1/bastion/actions/runs/49051858751) (push), [49051862048](https://github.com/mengpo1/bastion/actions/runs/49051862048) et [49051879337](https://github.com/mengpo1/bastion/actions/runs/49051879337) (PR) ; `dotnet test` 671 sur 671, hooks 75 sans échec, contrôle fumée 438 réussis ; trois déclarations de traçabilité reconnues |
| 4 — préparation du combat | synthèse des arbitrages du premier affrontement, sans implémentation : `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` ; relue trois fois par des agents indépendants, « conforme avec réserves » à chaque passage : sept constats importants à la première relecture, d'où une réécriture ; un arbitrage manquant (posture d'un Hostile avant de marcher, D19) et sept points mineurs à la deuxième ; trois précisions mineures à la vérification finale. Tous les constats sont intégrés | commit de ce paragraphe | relevée après publication |

- **Décisions techniques** (détail au §20.5) :
  - le décalage du couché est une donnée du volume (`UnitBody.ForwardOffsetMm`) ;
  - l'œil se compte depuis le centre du volume, sans changer ses décalages ;
  - les préfiltres de vue, de contact et d'occupants sont majorés du double du décalage ;
  - le client lit `BattleRules.BodyCenter` et `BattleRules.UnitCells`, et garde le centre du volume en mémoire par pose ;
  - la consolidation n'ajoute que des tests et des contrôles.
- **Restent à faire, hors de cette autorisation** :
  - la validation manuelle par le propriétaire (§21.7 ; §18 pour tout le lot) ;
  - la décision de fusionner la PR nº 42 ;
  - les réponses aux arbitrages de la synthèse (lignes D0 à D21) ;
  - le mandat d'inscription de `MEC-0008`.
- **Points soumis au propriétaire** : §20.11, §21.8 et la synthèse. Aucune règle de gameplay nouvelle n'a été inscrite, et le combat n'est pas commencé.

## 23. Validation finale du propriétaire

Le 13 décembre 2026, dans le mandat LOT-1U v1.0 (`docs/mandates/BASTION-MANDAT-LOT-1U-v1.0-transcription.md`, §2), le propriétaire déclare le LOT-1T « intégralement validé ». Les cinq derniers essais manuels sont « satisfaisants, sans observation » :
- ancrage et sélection ;
- se coucher face à un obstacle ;
- rotation couchée ;
- orientation diagonale ;
- acquis et ergonomie.

La PR nº 42 a été fusionnée dans `main` le 13 décembre 2026 à 07:47:13 UTC (commit de fusion `c032a58cb4d49c11a5bc52a39543662889fcaa0a`, relevé par l'API GitHub). La validation manuelle et la fusion, premiers points « Restent à faire » du §22, sont donc acquises ; la fusion remplit aussi le préalable D0 de la synthèse `MEC-0008`. Restent ouverts les arbitrages D1 à D21 de cette synthèse et le mandat d'inscription de `MEC-0008`. Le registre n'est pas modifié par cet archivage.
