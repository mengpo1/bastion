# Bastion — LOT-1T : observation tactique (MEC-0007)

**Date :** 12 décembre 2026.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md` (message du propriétaire du 11 décembre 2026, 21:15:33 UTC). **Autorisation de nuit :** `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-AUTORISATION-NUIT-transcription.md` (21:18:58 UTC).

**Branche :** `claude/lot-1t-observation-tactique`, créée depuis `origin/main` = `0b0fcb97a1e07affa2914e7237ab09ce0cd54298` (fusion de la PR nº 41).

**Fiche :** `MEC-0007` dans `docs/gameplay/GAMEPLAY-DECISIONS.md` ; clôture de la tranche I3 : `MEC-0006` §13.

**Captures :** `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE-CAPTURES/`. **Proposition pour l'incrément suivant (priorité 3) :** `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md`.

Traçabilité simulation : MEC-0007 — postures, rotation sur place, ligne de vue 3D exacte, champ et portée, contact au repos, interruption de marche à la découverte d'un ennemi, non-fuite

Quatre états sont distingués : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Résumé

Le propriétaire peut, dans Godot, touche 5 puis **0** (« à » en AZERTY), jouer le scénario « observation tactique » : une ferme abordée par quatre soldats, où rien n'est connu au départ.
- Changer la posture d'un soldat (**D**, **G**, **C** ou boutons) et le faire pivoter sur place (**Z**, **X**), au coût en TU de son profil ; **Q** / **E** restent la rotation de la vue.
- Découvrir un ennemi à distance, derrière un angle, par-dessus une caisse en se relevant, en se tournant ; le perdre en s'agenouillant ou en se détournant, sans trace.
- Voir une marche s'interrompre au pas où un nouvel ennemi apparaît (pas payé acquis, pas suivants non tentés) ; un civil ou un corps découverts ne l'interrompent pas.
- Constater le partage immédiat dans le camp : ce que voit un soldat est connu de tous, et sort de la zone atteignable des autres.

**Simulation** (`src/Bastion.Simulation/`) : profils par type et posture ; trois postures, six transitions directes ; rotation volontaire sur place avec volume balayé ; yeux et six points visés ; ligne de vue 3D en arithmétique exacte, sans tolérance ; champ (90° expérimental) et portée 3D ; contact au repos (remplace le « maintien » d'I3) ; composition des sources déclaration / obstruction / contact / vue, rencontre transitoire ; interruption de marche (M7-C08) ; perception de tous les camps, mêmes règles, stockée dans l'état et réévaluée de façon incrémentale ; non-fuite.

**Client Godot** (`src/Bastion.Client.Godot/`) : touche 0 ; rangée d'actions (posture, pivot, coûts) ; obstacles à leur hauteur réelle (touche 0) ; secteur du champ de vision ; repères « ! » ; bandeau d'interruption et d'événements, phrases du moteur ; source « vue » au survol ; vue d'un autre camp au seul panneau de débogage. Les deux modes de ciblage et le curseur stabilisé sont conservés. Le client ne calcule aucune règle.

**Tests et contrôles** (§8) : `dotnet test` 438 sur 438 ; contrôle fumée 358 contrôles, 0 échec ; hooks 75, 0 échec ; compilations sans avertissement ; format propre ; harnais intact. Deux relectures indépendantes (simulation, client) : aucun défaut bloquant ; constats corrigés (§9).

**Hors périmètre (mandat §12) :** combat, IA, radio, mémoire de dernière position, sons ; aucun changement de direction artistique.

## 2. Gouvernance

- **Registre** (mandat §3, autorisé) : fiche `MEC-0007` créée, `MODIFICATION-VALIDEE`, décision « acceptée — pour le seul périmètre de cette fiche, le 11 décembre 2026 » ; décisions A1 à E4 du mandat citées ; règles M7-C01 à M7-C10, invariants M7-I01 à M7-I04, mécanismes de `MEC-0006` remplacés (§5 de la fiche), données expérimentales (§6), exclusions, critères. `MEC-0006` §13 consigne la clôture d'I3 (PR nº 38, 39, 41). Les précisions marquées « Technique » dans la fiche sont des choix techniques, signalés comme tels à l'endroit même.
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

## 5. Tests

- **Total** : 438 tests, 438 réussis (§8).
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
- **Contrôle fumée** : 358 contrôles, dont 329 antérieurs dans le même ordre (ceux de la touche 9 adaptés au contact au repos, comme les tests d'I3) et 29 pour la touche 0, qui jouent la procédure de validation manuelle par clics et touches injectés et comparent chaque effet au moteur ; formes et champ de vision mesurés sur le dessin ; coûts affichés comparés aux coûts débités ; non-fuite à chaque point de contrôle.
- **Captures** : 8 captures choisies, `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE-CAPTURES/` (§13).

## 8. Commandes et relevés

Exécutées dans le conteneur sur l'arbre final, celui du commit `a624290` (le rapport et ses captures exceptés), après la dernière modification du code.

| Commande | Résultat |
|---|---|
| `dotnet build` | 0 avertissement, 0 erreur ; code 0 |
| `dotnet test` | 438 réussis sur 438 ; code 0 |
| `dotnet format --verify-no-changes` | code 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec ; code 0 |
| `git diff --quiet 0b0fcb9 -- .claude scripts/harness .github CLAUDE.md` | code 0 (harnais et `CLAUDE.md` inchangés) |
| client : `dotnet build -c Release`, `dotnet build` | 0 avertissement, 0 erreur ; codes 0 |
| client : `dotnet format --verify-no-changes` | code 0 |
| client : `godot --headless --path src/Bastion.Client.Godot -- --smoke-test` | 358 contrôles réussis, 0 échec, « SMOKE : RÉUSSITE » ; code 0 |
| client : même contrôle sous `xvfb-run`, avec `--capture` | 767 contrôles réussis (mesures de pixels en plus), 0 échec ; code 0 |
| `diff` des deux `ObservationScenario.cs`, commentaires, `using` et espace de noms retirés | vide ; code 0 |

## 9. Relectures indépendantes

### 9.1 Simulation

Verdict du relecteur : « NON CONFORME » pour des lacunes de couverture, sans défaut de code bloquant. Constats et suites :
- **I-1** TU avant place (rotation) et énergie avant place (posture) non testés : tests ajoutés ; sabotages détectés.
- **I-2** préfiltre de portée non testé : test « portée atteinte par les seuls coins » ajouté ; sabotage détecté.
- **I-3** « Destination atteinte » après une interruption : corrigé (`PathOutcome.Interrupted`) ; sabotage détecté.
- **I-4** test de performance trompeur : en-tête rendu honnête, bataille dense à 360° ajoutée ; limite déclarée.
- **M-1, M-2** en-tête et noms de tests périmés : corrigés. **M-3, M-4, R-1, R-2** formulations du registre : corrigées. **R-3, R-4** conformes. **R-5** emprise couchée : soumise au propriétaire (§12). **R-6** jumeau de non-fuite faible : noté.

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

## 10. CI

La CI (`.github/workflows/ci.yml`, inchangée) s'exécute à chaque push et sur la PR : restauration, compilation Release, format, `dotnet test`, hooks, contrôle de traçabilité (PR seulement), puis client : compilation Release, format, installation de Godot, compilation Debug, contrôle fumée sans affichage.

Résultats effectifs sur le commit `a62429017081220b8cfe4d15fe9c489af7d04fae` (code, rapport et captures), relevés par l'API GitHub et dans les journaux des tâches :

| Exécution | Déclencheur | Conclusion | Relevés |
|---|---|---|---|
| [48904694354](https://github.com/mengpo1/bastion/actions/runs/48904694354) | push | succès (00:17:59 à 00:22:06 UTC) | toutes les étapes réussies ; `dotnet test` 438 sur 438 ; hooks 75, 0 échec ; contrôle fumée 358 réussis, 0 échec, « SMOKE : RÉUSSITE » |
| [48904706157](https://github.com/mengpo1/bastion/actions/runs/48904706157) | PR nº 42 | succès (00:18:05 à 00:22:16 UTC) | idem, et « Traçabilité simulation (PR) » réussie : « Déclaration MEC-0007 reconnue (fiche présente, décision « acceptée ») » |

Ce relevé est publié par un commit qui ne modifie que ce rapport ; la CI de ce dernier commit est relevée dans la PR et dans la notification au propriétaire.

## 11. Limites et points non vérifiés

- **Non vérifié** : écran, souris et clavier réels ; AZERTY physique ; macOS (Cmd, Option) ; Windows. Les contrôles injectent des événements.
- La lisibilité du secteur de vision et de la caisse de P4 vue au travers des murs atténués est à juger à l'essai (captures `01` et `07`).
- Le test de performance ne détecte pas le remplacement du calcul incrémental par le calcul complet (résultats identiques).
- Coût de la planification de MEC-0003 sur grande carte (antérieur au lot) : de l'ordre de 1,2 à 1,5 s en Debug pour un ordre sur 30 × 30 cases, 0,35 à 0,5 s en Release (§6).
- Une unité rencontrée pendant une rotation puis perdue figure dans `Disappeared` (même règle que la marche d'I3).

## 12. Points soumis au propriétaire

1. **Emprise couchée** : Q1.6 donne « couché 1 200 × 600 × 500, orienté selon le corps » en largeur × profondeur × hauteur, et A8 met la largeur perpendiculaire à la face. Appliquée à la lettre (c'est le cas), un soldat couché a 1 200 mm en travers de sa face. Reco. : profondeur 1 200 (le long de la face), ce que « orienté selon le corps » suggère ; c'est une donnée du profil de test, à changer avec ses tests.
2. **Valeurs expérimentales** choisies par le coordinateur (fiche §6) : portée 18 m, 1 TU par huitième, caisses 1 300 mm, murets 1 000 mm.
3. **Interface de rotation** : une commande pivote d'un huitième ; la rotation directe de 2 à 4 huitièmes (M7-C04) n'est pas offerte. Garder, ou ajouter une rotation vers une case visée ?
4. **Bandeau d'événements** remonté au-dessus de la rangée d'actions : il couvre une part du plateau quand il est long (capture `03`).
5. **Touches 5 à 9** : présentation validée à 0,95 case conservée ; les hauteurs réelles restent propres à la touche 0.
6. **Règle du demi-tour** : sa branche antihoraire est sans effet pour des volumes rectangulaires centrés (fiche, M7-C04).
7. **Incrément suivant** : décisions D1 à D11 de la proposition (priorité 3).

## 13. Validation manuelle (scénario jouable)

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
| `03-objectif-3-interruption.png` | marche de P1 interrompue, bandeau et repères |
| `04-objectif-5-p4-debout.png` | P4 debout voit H3 par-dessus la caisse |
| `05-objectif-7-zone-p3.png` | zone de P3 sans la case de H3 |
| `06-objectif-4-p4-a-genou.png` | P4 agenouillé, H3 perdu |
| `07-objectif-6-p3-est.png` | P3 tourné à l'est, champ de vision, H3 repéré |
| `08-vue-hostile-debogage.png` | vue Hostile au panneau de débogage |

## 14. Audit de consolidation (priorité 2)

- **Cohérence** : registre, contrats, code, tests et README relus ensemble ; formulations corrigées (§9.1) ; `ObservationScenario` du client identique à celui des tests ; procédure du README rejouée par le contrôle fumée et comparée au moteur.
- **Régressions** : 329 contrôles fumée antérieurs dans le même ordre ; tests d'I3 adaptés au contact au repos à l'identique côté simulation et côté client ; touches 5 à 8 inchangées (sabotage « hauteurs réelles en touche 8 » détecté).
- **Fuites** : non-fuite vérifiée par les jumeaux de la simulation, par le contrôle fumée de la touche 9 et, désormais, à chaque point de contrôle de la touche 0.
- **Ergonomie** : caisse de P4 rendue lisible ; Ctrl+Z / Ctrl+C neutralisés ; titres accordés ; phrases du moteur partout.
- **Performance** : §6.
- **Anomalies corrigées** : « Destination atteinte » après interruption ; bandeau d'action incomplet (contacts) ; caisse invisible ; contrôles inopérants ; raccourcis Ctrl ; README.

## 15. Pièces conservées hors dépôt

Contrat de travail, rapports complets des deux relecteurs, journaux des sabotages et des contrôles, banc de performance : dossier de travail de la session (non publié).
