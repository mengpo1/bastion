# BASTION — LOT-1P — Livrable 4 : découpage révisé des tranches I1 à I3

**Statut :** production de l'agent producteur du LOT-1P, version 1.1 du 1er décembre 2026, corrigée après la relecture indépendante (constats m-5 et m-6, observation o-1 ; détail : livrable 2, « Traitement de la relecture »). Phase 3 du mandat. Ce document n'est pas un mandat : chaque tranche exige un mandat distinct du propriétaire (1P-Q0). Le projet de mandat de I1 est le livrable 5.

**Destination :** `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md`.

**Références.** Fiche MEC-0006 (livrable 3, §3.3 : comportements M6-C01 à M6-C16, invariants M6-I01 à M6-I09, blocs 1 à 11). Matrice normative (livrable 2). Découpage initial du LOT-1O (1O L741–L877), révisé ici selon 1P-Q4.

---

## 1. Ce qui change par rapport au LOT-1O

| Découpage du LOT-1O (voie A) | Découpage révisé (1P-Q4 = B) |
|---|---|
| I0 : préalables documentaires | **réalisé par le LOT-1P** : MEC-0006, consolidation, découpage, projet de mandat I1 ; il ne reste que la fusion de sa PR, sur autorisation distincte |
| I1 à I3 sans noyau, domaine des emprises restreint au disque inscrit de la case | **noyau intégré progressivement**, sans aucune restriction de dimension ; Q1.2, QO-11 et la parité A-3 valent en entier dès I1 |
| I4 : intégration du noyau, fin de la restriction | **supprimée** : son contenu est réparti dans I1 (classe 1), I2 (classes 2 et 3) et I3 (classe 4, instants de contact) |
| AF-04, AF-06, AF-11 nécessaires en I4 | tranchées (1P-Q10, 1P-Q12, 1P-Q11), appliquées en I3 et dès I1 pour CT-08 |
| essais d'équivalence de la voie A contre l'oracle | **sans objet** (1P-Q4-bis) ; les oracles indépendants testent les intégrations |

**Principes communs à toutes les tranches.**
- `Bastion.Simulation` reste indépendant de Godot ; le client ne contient aucune règle (`CLAUDE.md` §7 ; M6-I01).
- L'état de bataille est distinct de `TurnState` (QO-15 ; M6-I02).
- MEC-0003, MEC-0004 et les scénarios Godot 1 à 4 restent inchangés : contrat public, comportement, tests (M6-I03). Leur code interne n'est modifié que sur autorisation explicite d'un mandat (CT-12 ; LOT-1L/02 L134).
- Arithmétique exacte, tolérance nulle (1P-C-1 ; M6-I04). Le noyau reste `internal` ; les types utilisés par le client sont publics.
- Aucune restriction de dimension, aucune suspension de Q1.2 ni limitation de QO-11.
- Une tranche n'implémente que ses comportements ; ce qu'elle ne réalise pas encore est refusé par une **garde explicite**, jamais remplacé par un comportement différent (MEC-0006, bloc 6).
- Chaque tranche : mandat distinct, branche dédiée, PR brouillon, ligne de traçabilité MEC-0006, relecture indépendante, rapport dans `docs/reviews/`, CI observée. La fusion est une autorisation distincte.
- TJ-20 (non-régression .NET, Godot et harnais) est un critère de chaque tranche.

**Intégration du noyau, au moment où elle devient nécessaire.**

| Tranche | Pourquoi le noyau devient nécessaire | Fonctions intégrées (`Movement/Geometry/`) |
|---|---|---|
| I1 | la validation de l'état initial doit distinguer contact admis et chevauchement interdit entre deux unités conscientes orientées, dont l'emprise peut dépasser la case (L878, Q1.2, 1P-Q3) ; le code existant ne compare une emprise qu'à des pavés alignés | `Footprint`, `ConvexPolygon`, `ContactGeometry.Classify` (classe 1) |
| I2 | une rotation ou une translation peut être bloquée par une autre unité, en planification (vue du Joueur) comme en exécution (état réel) | `ContactGeometry.Translate` (T_o, classe 2), `ContactGeometry.RotationOverlaps` (classe 3) |
| I3 | une rencontre se définit par un contact à un instant quelconque autre que l'instant initial, en rotation, en translation ou à l'arrivée ; le maintien par contact au repos | `ContactGeometry.RotationContacts` (classe 4), `Translate` (T_∩, T_c), `Classify` (maintien) |

---

## 2. Tranche I1 — Bataille, phases et sélection, sans marche

Taille visée, à titre indicatif : de l'ordre de 800 à 1 000 lignes de simulation, autant de tests, 400 lignes de client. Le détail est au projet de mandat (livrable 5).

**Fonctionnalités.**
- Création atomique d'une bataille depuis un scénario : carte, unités des trois camps, relations entre camps, connaissances déclarées (M6-C01). Validation exacte des emprises : contre les obstacles fixes par `StepGeometry.RestIsFree`, code de MEC-0003 appelé sans modification ; entre unités conscientes par `ContactGeometry.Classify`.
- Départ au tour 1, phase Joueur, sans récupération à la création ; entrée de phase en quatre temps ; contrôleurs Hostile et Neutre sans action ; fin explicite de la phase Joueur ; cycles et tours ; suspensions A-10.3 et B-3, ce dernier avec le message « Bataille suspendue : aucune unité jouable. » (M6-C02 à M6-C06).
- Sélection libre des unités aptes du Joueur ; refus typés (M6-C07).
- Vues des camps : terrain, unités propres, unités déclarées ; aucune unité cachée ; le modèle distingue les **sources** de connaissance (M6-C08 ; addendum, point 7).
- Scène de bataille Godot, atteinte par la touche 5 depuis le prototype.

**Dépendances.** Fusion de la PR du LOT-1P (MEC-0006 dans `main`) ; validation du mandat I1 par le propriétaire. Aucun arbitrage ouvert.

**Fichiers potentiellement concernés.**
- Ajouts : `src/Bastion.Simulation/Battle/*.cs` ; `tests/Bastion.Simulation.Tests/Battle/*.cs` ; `src/Bastion.Client.Godot/Battle.tscn`, `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs` et leurs fichiers `.uid` ; mandat archivé et rapport.
- Modifications limitées : `src/Bastion.Client.Godot/PrototypeScene.cs` (touche 5, garde contre une seconde exécution du contrôle fumée), `SmokeTest.cs` (enchaînement du contrôle de la scène de bataille), `src/Bastion.Client.Godot/README.md`, `docs/mandates/README.md` (ligne d'index).
- Non touchés : `src/Bastion.Simulation/Movement/**`, `src/Bastion.Simulation/Turns/**`, tests existants, `.github/`, `scripts/harness/`, `.claude/`, `CLAUDE.md`, registre.

**Contrats.** CT-01, CT-02, CT-03, CT-04, CT-05, CT-06, CT-07, CT-08 (relation statique), CT-11, CT-12, CT-13.

**Critères d'acceptation** (identifiants de `LOT-1K/04`, instanciés par le mandat).
- TJ-01 à TJ-06, TJ-08 à TJ-10, TJ-15, TJ-17 à TJ-19, TJ-21, **TJ-22 en entier**, TJ-24, TJ-27, TJ-28 ; TJ-16 : choix technique du mandat (état immuable), sans valeur de règle.
- T1K-29, T1K-31 à T1K-34, T1K-36 (sélection), T1K-43, T1K-44, T1K-46, T1K-47, **T1K-49, T1K-53, T1K-70 et T1K-71 dans leur partie statique**, T1K-54 à T1K-57, T1K-59 à T1K-62 (parties phases et sélection), T1K-73, T1K-75, T1K-76, T1K-78, T1K-81 à T1K-85, T1K-87, T1K-91, T1K-95, T1K-97, T1K-98, T1K-99 (partie phase), T1K-100 (scénarios A et B).
- Intégration de la classe 1 testée contre les oracles O1 et O2, sur une énumération calibrée (1P-Q4-bis).
- Parité de la validation contre la carte avec `MovementModel.CreateState` ; parité des formules de récupération avec `TurnRules.EndTurn`.

**Tests de non-régression.** Les 144 tests .NET existants, inchangés et réussis ; les 75 tests des hooks ; `dotnet format --verify-no-changes` ; compilation, format et contrôle fumée du client, contrôles des scénarios 1 à 4 inchangés ; `git diff` sans modification de `Movement/`, `Turns/` ni des tests existants.

**Scénarios de validation manuelle, dans Godot** (ce que le propriétaire essaiera).
1. Lancer le prototype : scénario 1 comme aujourd'hui. Appuyer sur **5** : la scène de bataille s'ouvre.
2. Voir la carte, les unités des trois camps (couleurs distinctes) avec leur emprise réelle : une unité dont l'emprise dépasse sa case, un soldat orienté en diagonale, un corps couché orienté NE, une unité au contact d'une autre. Le panneau affiche « Tour 1 — phase Joueur » et le journal des récupérations de l'entrée en phase.
3. Cliquer sur un soldat apte : il est sélectionné ; le panneau montre son état, sa posture, ses TU et son énergie. Cliquer sur un autre soldat : la sélection change, rien d'autre.
4. Cliquer sur un soldat agenouillé apte : sélectionnable. Cliquer sur un blessé inapte, un inconscient, un mort, une unité Hostile ou Neutre : refus, avec motif.
5. Appuyer sur **T** : le journal montre la phase Hostile (récupérations, fin sans action), la phase Neutre, puis « Tour 2 — phase Joueur » et les récupérations du Joueur. Recommencer.
6. Appuyer sur **6** : variante « Joueur sans unité apte ». Les phases passent seules ; message « Bataille suspendue : aucune unité jouable. », tour 1 ; T est refusée.
7. Appuyer sur **7** : variante où aucun camp n'a d'unité apte. Message « Bataille suspendue : aucun camp apte. », tour 1.
8. **R** : réinitialise la variante courante ; **5** : revient à la bataille principale.
9. Une unité Hostile cachée figure dans les données, à l'emplacement indiqué par le README : rien ne s'affiche.
10. **Échap** : retour au prototype, scénario 1 ; les touches 1 à 4 se comportent comme avant.

**Exclusions.** Toute marche, zone et révélation ; tout ce qui relève de I2 et I3 ; les critères `X` et `O` ; tout effet des relations entre camps.

---

## 3. Tranche I2 — Marche multi-unités, occupants connus : le prototype jouable

**Fonctionnalités.**
- Ordre de marche d'une unité du Joueur, apte et debout, en phase Joueur, vers une case de sa zone atteignable calculée sur la vue du Joueur ; refus B-8 sans débit, sans changement d'état ni révélation (M6-C09).
- Zone et chemin : critères de G4 et Q4.16 ; volumes réels des unités conscientes connues ; corps traversables.
- Exécution pas à pas sur l'état réel : ordre des contrôles de MEC-0003, passage diagonal figé à la planification, sans repli ni recalcul ; refus atomique ; coûts réels (M-05) (M6-C10).
- Parité mono-unité complète avec MEC-0003, grandes emprises comprises (M6-C11).
- **Garde d'incrément, portée par la définition du scénario.** Le barème de marche (`MovementRules`) devient une donnée facultative du scénario. Une bataille créée sans barème accepte des unités cachées, comme en I1 (T1K-100 B inchangé), mais tout ordre de marche y est refusé, avec un motif technique explicite qui ne dépend que de l'absence de barème. Un scénario qui fournit un barème, donc qui permet la marche, doit déclarer connues du Joueur toutes les unités non-Joueur (1P-Q6 b) ; sinon sa **création** est refusée, avec un code technique explicite (« unités cachées prises en charge à la tranche I3 »). Justification : la validation d'un scénario porte sur sa définition, donnée de son auteur, et non sur la connaissance du Joueur ; aucune réponse à une commande du Joueur ne dépend d'une unité cachée (M6-C16, M6-I09). La garde évite tout comportement contraire à R1 ou à 1P-Q7 tant que la révélation n'existe pas ; elle ne restreint aucune dimension et disparaît en I3. La bataille principale de la scène de I2 reçoit un barème et déclare donc toutes ses unités non-Joueur, H2 comprise, ou retire H2.

**Dépendances.** I1 fusionnée ; mandat I2. **Choix technique** à arrêter par le mandat I2, sans enjeu de gameplay :
- (a) **recommandé** : réutiliser le code de MEC-0003 sans le modifier. `StepGeometry` (interne) pour les obstacles fixes, `TacticalMap` (publique) et le noyau pour les unités ; une recherche de chemin propre à la bataille, qui reprend l'ordre de `PathSearch` ; parité démontrée par des tests sur les données de MEC-0003. Coût : une centaine de lignes reprises, garanties par la parité ;
- (b) refactorisation interne minimale de `PathSearch` et du choix de passage de `MovementModel`, pour injecter un contrôle des unités : moins de code, mais elle touche MEC-0003 et exige une autorisation explicite (LOT-1L/02 L134).

**Fichiers potentiellement concernés.** `src/Bastion.Simulation/Battle/` (ordres, évaluation d'un pas, recherche de chemin, résultats) ; `tests/Bastion.Simulation.Tests/Battle/` (marche, parité, oracles de translation et de rotation) ; `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs`, README du client. Option (b) seulement : `Movement/PathSearch.cs`, `Movement/MovementModel.cs`.

**Contrats.** CT-01, CT-04, CT-06, CT-08 (translation et rotation), CT-09, CT-10, CT-11, CT-12, CT-13.

**Critères d'acceptation.**
- TJ-07, TJ-11 à TJ-14, TJ-23, TJ-26 (occupant connu) ; T1K-35, T1K-36 (ordre), T1K-38, T1K-49, T1K-50 à T1K-52, T1K-53 (ordre refusé), T1K-59 (seules les actions payables), T1K-60 (inapte bloquant), T1K-63, T1K-64, T1K-66, **T1K-68 à T1K-71 en mouvement**, T1K-72, T1K-86, T1K-88, T1K-92 à T1K-94, T1K-96, T1K-99 (ordre).
- **Parité A-3 complète** sur les données de MEC-0003 : T01 à T29, dont T12, T13, T14, le cas de T19 en 1 600 × 1 600 mm, et les essais RL01 et RL02 de l'avenant nº 2 (`GeometryTests.cs` L235, L263) : zones, chemins, passages, sens de rotation, coûts, motifs de refus.
- Intégration des classes 2 et 3 testée contre les oracles O3, O5 et O7.
- Essais B-4 (g) limités aux hausses de coût et au blocage de la case d'arrivée (1O L1010).

**Tests de non-régression.** Ceux de I1, plus tous les tests de I1 ; si l'option (b) est retenue, les tests de MEC-0003 inchangés et réussis prouvent l'absence de changement de comportement.

**Scénarios de validation manuelle.**
1. Sélectionner un soldat : sa zone atteignable s'affiche ; les cases des unités conscientes connues en sont exclues, une case portant un corps en fait partie.
2. Cliquer sur une case de la zone : le soldat s'y rend ; le chemin et les ressources s'affichent ; le chemin contourne les unités.
3. Faire passer un soldat en diagonale à côté d'une unité orientée en diagonale : passage pris selon la priorité N, E, S, W, ou refusé si le volume ne passe pas.
4. Approcher une grande unité qui dépasse sa case : les cases voisines touchées par son volume sont exclues de la zone.
5. Traverser un corps connu.
6. Donner un ordre à un soldat agenouillé : refus « posture non debout », sans changement.
7. Épuiser les TU d'un soldat, terminer la phase, constater la récupération et rejouer.
8. Deux soldats côte à côte, alignés : contact admis, aucun refus.
9. R, 5, 6, 7 et Échap comme en I1.

**Exclusions.** Unités cachées (garde) ; révélations ; S12 ; tout ce qui relève de I3 ; critères `X` et `O`.

---

## 4. Tranche I3 — Unités cachées, rencontres et observation

**Fonctionnalités.**
- Planification sur la vue du Joueur, exécution sur l'état réel ; non-fuite (M6-C16) ; suppression de la garde d'incrément de I2.
- Blocage par une unité cachée : portions, première portion bloquée, garde des TU, fin de l'obstruction (M6-C12).
- Rencontres pendant un pas accepté, en rotation, en translation ou à l'arrivée, corps compris ; restitution R2 par portion (M6-C13).
- Composition des sources, maintien par contact de toute unité du Joueur, disparition sans trace (M6-C14) ; vue du camp sans mémoire (M6-C15).

**Dépendances.** I2 fusionnée ; mandat I3. **Question facultative QF-1, pour le mandat I3 seulement :** un pas refusé parce que l'énergie manque, les TU suffisant, révèle une unité cachée qui le bloque aussi, selon R1, L905 et L978 (M6-C12 (b)), puisque 1P-C-2 b1 ne vise que les TU ; ce cas ne survient qu'en essai B-4 (g) ; le propriétaire peut, s'il le souhaite, aligner l'énergie sur les TU par une décision distincte, faute de quoi ce comportement s'applique. Détails techniques que le mandat I3 arrêtera : évaluation des TU même quand la carte refuse déjà le pas, pour appliquer M6-C12 (a), ce qu'A9 permet (« tous les contrôles […] sont effectués avant de modifier l'état ») ; motif rendu dans les cas d'essai où la carte et une unité cachée bloquent des portions différentes, sans désigner une unité non révélée ; présentation de la restitution R2 (le prototype déplace l'unité sans animation ; une relecture pas à pas de l'ordre, avec l'unité rencontrée affichée pendant la portion concernée, satisfait R2 sans durée de visibilité nouvelle) ; ordre de présentation des unités révélées ensemble (ordre canonique des identifiants, Q3.5).

**Fichiers potentiellement concernés.** `src/Bastion.Simulation/Battle/` (sources de connaissance, détection des rencontres, évaluation par portions, réévaluation) ; `tests/Bastion.Simulation.Tests/Battle/` (cas PA1, non-fuite, oracles O3, O4 et O6) ; client (affichage des révélations, restitution, scénario à unités cachées), README.

**Contrats.** CT-01, CT-04, CT-07, CT-08 (rotation et contacts), CT-09, CT-10, CT-11, CT-12, CT-13.

**Critères d'acceptation.**
- TJ-25, TJ-26 (occupant caché) ; T1K-39 à T1K-42, T1K-65, T1K-66 (avec unité cachée), T1K-79, T1K-80, T1K-90, T1K-100 (scénario B, en marche).
- Cas PA1 constructibles (PA-1/02), instanciés selon MEC-0006 et non selon les « questions restantes » de PA-1 : PA1-12 à PA1-22, PA1-24 à PA1-38, PA1-40 à PA1-49. **PA1-23** seulement si sa constructibilité est démontrée (contre-expertise §9 : non constructible pour un occupant conscient ; version avec un corps à examiner). **PA1-39** exclu (hors premier incrément). PA1-43 et les formes « translation seule » de PA1-13, PA1-28 et PA1-38 : versions avec un corps seulement (contre-expertise §9). Conséquences désormais tranchées autrement : PA1-25 (TU : 1P-C-2 b1, aucune révélation ; énergie : R1, révélation d'un vrai bloqueur), PA1-34 et PA1-46 (1P-Q11), PA1-48 (1P-Q8).
- Essais propres aux décisions du LOT-1P : pas impayable en TU avec bloqueur caché (aucune révélation) ; rotation bloquée par la carte et unité cachée plus loin (aucune révélation) ; deux bloqueurs dans la même portion (tous deux) ; contact frontal à l'arrivée (rencontre) ; contact seulement à l'instant initial (rien) ; seconde unité au contact statique (maintien).
- Intégration de la classe 4 et des instants de contact testée contre les oracles O3, O4 et O6.

**Tests de non-régression.** Ceux de I1 et I2, dont la parité A-3 : aucune unité cachée en mono-unité, donc aucun effet sur MEC-0003.

**Scénarios de validation manuelle** (l'emplacement des unités cachées est décrit dans le README de la scène, puisque le jeu ne l'affiche pas).
1. Envoyer un soldat dans un couloir où se tient un garde caché : le pas qui le heurte est refusé, sans coût ; le garde apparaît.
2. Changer de sélection, terminer la phase, revenir au tour suivant : le garde reste visible. Faire faire un pas accepté au soldat : le garde disparaît, sans marque.
3. Faire marcher un soldat sur un corps caché : il apparaît pendant le pas et reste visible tant que le soldat se tient dessus ; il disparaît quand le soldat repart.
4. Longer une unité cachée alignée : elle apparaît. Arrêter un second soldat à son contact, puis éloigner le premier : elle reste visible tant que le second la touche.
5. Arriver au contact frontal d'une unité cachée : elle apparaît à l'arrivée.
6. Pas diagonal dont la première branche est bloquée par une unité cachée et la seconde par une autre : seule la première apparaît.
7. Donner un ordre trop lointain : refusé faute de TU, rien n'apparaît. Donner un ordre à un soldat agenouillé voisin d'une unité cachée : refusé, rien n'apparaît.
8. Un soldat au contact d'une unité cachée dès le départ : rien n'apparaît tant qu'il ne bouge pas (mécanisme provisoire : pas de perception visuelle).

**Exclusions.** Toute perception visuelle, communication, mémoire ; changements de posture ; événements pendant un pas engagé ; classe 5 ; information des camps non-Joueur ; critères `X` et `O`.

---

## 5. Couverture des cent critères prévisionnels

| Statut (`LOT-1L/03`) | Nombre | Répartition |
|---|---:|---|
| `V` | 69 | I1, I2, I3 selon les listes ci-dessus ; certains critères ont une partie dans deux tranches (T1K-36, T1K-49, T1K-53, T1K-59, T1K-60, T1K-70, T1K-71, T1K-99, T1K-100) |
| `C` | 21 | contrats arrêtés par les mandats : TJ-06, TJ-15, TJ-20, TJ-23, TJ-24, TJ-26, T1K-32, T1K-40, T1K-41, T1K-47, T1K-49, T1K-53, T1K-68 à T1K-71, T1K-79, T1K-81, T1K-86, T1K-90, T1K-100 |
| `O` | 2 | T1K-45 et T1K-48 : aucune assertion positive (CT-13) |
| `X` | 7 | T1K-30, T1K-37, T1K-58, T1K-67, T1K-74, T1K-77, T1K-89 : aucun test exécutable de la fonction exclue |
| `P` | 1 | TJ-16 : choix d'architecture du mandat I1 |

À la différence du LOT-1O, aucune partie « contact » n'est reportée : la voie B rend constructibles, dès I1 au repos et dès I2 en mouvement, les cas que la voie A excluait.
