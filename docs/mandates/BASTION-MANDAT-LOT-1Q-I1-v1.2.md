# BASTION — Mandat d'implémentation de la tranche I1 (MEC-0006) — LOT-1Q, version 1.2

> **STATUT : MANDAT AUTORISÉ.** Version 1.2, définitive, établie par le LOT-1Q. Le propriétaire a validé le projet de mandat v1.1 du LOT-1P et l'a adopté par référence, avec les décisions complémentaires du §0, par le mandat LOT-1Q du 1er décembre 2026 (`docs/mandates/BASTION-MANDAT-LOT-1Q-v1.0-transcription.md`). Le mandat LOT-1Q prévaut sur toute formulation incompatible. La version 1.1 reste conservée dans `docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md` (commit `7a5996ea`).

**Emplacement :** `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md`, archivé et indexé par le LOT-1Q (AN-1 ; mandat LOT-1Q, §4).

**Version :** 1.2 du 1er décembre 2026 (LOT-1Q). Versions antérieures : 1.0 et 1.1, projets non autorisés du LOT-1P.

**Références normatives.** Fiche **MEC-0006** (livrable 3 du LOT-1P, §3.3), comportements M6-C01 à M6-C08, invariants M6-I01 à M6-I09, blocs 6 à 11. Matrice normative (livrable 2). Découpage (livrable 4, §2). Registre : `docs/gameplay/GAMEPLAY-DECISIONS.md`. `CLAUDE.md`.

---

## 0. Validation et décisions complémentaires du propriétaire (LOT-1Q)

**Validation explicite.** Mandat LOT-1Q du 1er décembre 2026, §1 : « Je valide le projet de mandat I1 v1.1 du LOT-1P […]. Le présent mandat adopte ce document par référence et le complète. Il prévaut sur ses formulations incompatibles. J'autorise le LOT-1Q et l'implémentation effective de la tranche I1 de MEC-0006. […] Les autorisations AN-1 à AN-5 du mandat I1 sont accordées. AN-6, concernant la fusion de la future PR d'implémentation, reste exclue. »

**Décisions complémentaires** (mandat LOT-1Q, §2), consignées dans la fiche `MEC-0006`, section 12 :

| ID | Décision du propriétaire | Effet sur I1 |
|---|---|---|
| 1Q-T1 | « Confirmer Q4.18 pour le périmètre multi-unités de Bastion. Un ordre de marche ne provoque aucun changement automatique de posture. Le redressement constitue une action distincte, soumise aux conditions physiques et aux ressources nécessaires. Cette décision ne nécessite aucune implémentation du changement de posture en I1. » | aucun code ; changement de posture exclu (§7) |
| 1Q-T2 | « Conserver provisoirement le comportement prévu par R5 et Q10. Reporter son réexamen à l'intégration de la perception visuelle. Ne pas considérer cette exception comme une règle définitive du système général de perception. […] » | aucun code en I1 (aucune révélation en I1) |
| 1Q-A10.3 | « Conserver les deux motifs techniques de suspension A-10.3 et B-3. Utiliser pour les deux le même message destiné au joueur : « Bataille suspendue : aucune unité jouable. » Ne pas communiquer le motif interne de manière à révéler l'état ou l'existence d'unités adverses inconnues. Appliquer cette décision aux vues publiques, aux événements visibles, au journal du joueur, aux tests et aux scénarios de validation manuelle. Le moteur peut conserver les deux motifs distincts dans son état interne. » | §3.2, §3.4, §5, INV-8, §9 |
| 1Q-QF1 | « Aligner l'énergie sur les TU. Un pas refusé faute de TU ou d'énergie ne provoque aucune révélation par blocage. Cette décision modifie explicitement le comportement correspondant de R1. […] Son implémentation relève de la tranche I3, et non de I1. » | aucun code en I1 |

**Principes directeurs permanents** (mandat LOT-1Q, §3 et §6). Réutiliser les études existantes d'OXCE et de Kowlting ; privilégier les situations courantes, la simplicité et les incréments jouables ; ne pas multiplier les tests redondants lorsqu'un même scénario correctement tracé couvre plusieurs critères ; résoudre les détails techniques dans le périmètre autorisé, avec justification au rapport, sans solliciter le propriétaire ; arrêter les travaux en cas de contradiction normative non résolue, de modification de gameplay non autorisée ou de dépassement du périmètre. Les exigences de qualité, de traçabilité, de non-régression et de relecture indépendante restent applicables.

**Changements par rapport à la version 1.1 :** statut et emplacement ; §0 ajouté ; §2, statut des préalables et des autorisations ; §3.2, message unique de suspension ; §3.4, événements visibles sans motif ; §4, fichiers d'archivage et consignation au registre ; §5, motif de suspension interne et message unique ; §7, exclusions précisées ; INV-8 ; §9, tests et contrôle fumée du message unique, proportionnalité ; §15, étapes de validation manuelle conformes à 1Q-A10.3 et au §3.4 ; §16 ; §17.

---

## 1. Objet

Réaliser la tranche I1 de MEC-0006 : **état de bataille à trois camps, création atomique avec validation géométrique exacte, phases, récupérations, suspensions, sélection, vues des camps, et une scène de bataille dans le client Godot. Sans aucune marche.**

La tranche intègre au moteur la **relation statique exacte** entre deux emprises (classe 1 du noyau), au seul usage de la validation de l'état initial (1P-Q4).

---

## 2. Préalables et autorisations nommées

**Préalables.**

| ID | Préalable | Contrôle |
|---|---|---|
| P-1 | La PR du LOT-1P est fusionnée dans `main` : MEC-0006 figure dans le registre de `main`. Cette fusion relève d'une autorisation distincte du propriétaire. | `git fetch origin main` ; `git show origin/main:docs/gameplay/GAMEPLAY-DECISIONS.md \| grep -n "^### MEC-0006"` |
| P-2 | Le propriétaire a validé ce mandat explicitement, éventuellement modifié. | message du propriétaire, transcrit dans `docs/mandates/` |
| P-3 | La base est `origin/main` après P-1 ; son SHA est consigné au rapport. | `git rev-parse origin/main` |
| P-4 | La relecture indépendante du LOT-1P est favorable, ou ses corrections sont appliquées. | rapport de relecture du LOT-1P |

**État des préalables au 1er décembre 2026 :** P-1 rempli (PR nº 36 fusionnée, commit de fusion `7ddab28d25702a8de69292b2a68ce2117177f2ac` ; MEC-0006 « acceptée » dans le registre de `main`) ; P-2 rempli (mandat LOT-1Q) ; P-3 : base consignée au rapport ; P-4 rempli (relecture du LOT-1P favorable sous réserves, réserves traitées).

**Autorisations nommées.**

| ID | Autorisation | Statut |
|---|---|---|
| AN-1 | Ce mandat : périmètre, base, branche `claude/lot-1q-i1-bataille-phases-selection` ; archivage du mandat dans `docs/mandates/` et sa ligne d'index dans `docs/mandates/README.md` | **accordée** (mandat LOT-1Q, §1) |
| AN-2 | Intégration dans le moteur de `Footprint`, `ConvexPolygon` et `ContactGeometry.Classify`, **et d'aucune autre fonction du noyau** ; D5 n'est levée que pour elles (1P-Q4) | **accordée** (mandat LOT-1Q, §1) |
| AN-3 | Modification limitée de trois fichiers existants du client : `PrototypeScene.cs`, `SmokeTest.cs`, `README.md` (§4) | **accordée** (mandat LOT-1Q, §1) |
| AN-4 | Ligne de traçabilité « MEC-0006 » du §14 | **accordée** (mandat LOT-1Q, §1) |
| AN-5 | Commits sur la branche dédiée, `git push` sur cette seule branche, PR **brouillon** | **accordée** (mandat LOT-1Q, §1) |
| AN-6 | Fusion de la PR | **exclue** (mandat LOT-1Q, §1) : autorisation distincte, après relecture et essais du propriétaire |

---

## 3. Comportements attendus

Toutes les règles viennent de MEC-0006 ; les références entre parenthèses renvoient aux décisions qui les fondent. Le code n'en ajoute aucune.

### 3.1 Création (M6-C01 ; A-10.6, B-5, B-7, 1P-Q2, 1P-Q3, 1P-Q6 b, 1P-C-1)

`BattleRules.Create(scenario)` valide **tout** le scénario avant de créer quoi que ce soit. S'il existe au moins une erreur, elle rend la liste complète des erreurs, dans un ordre canonique, et **aucun état** (A-10.6). Sinon, elle rend l'état créé, au tour 1, phase Joueur, sans récupération (M6-C02).

Erreurs à détecter, chacune avec un code, un message en français et les identifiants en cause :

| Code (indicatif) | Condition | Fondement |
|---|---|---|
| `EmptyUnitId` | identifiant vide ou blanc | A-10.6 |
| `DuplicateUnitId` | deux unités de même identifiant (comparaison ordinale) | A-10.6 ; TJ-27, T1K-82 |
| `UnknownSide`, `UnknownCondition`, `UnknownPosture`, `UnknownOrientation` | valeur hors de l'énumération | A-10.6 ; TJ-17, T1K-85 ; 1P-Q3 |
| `InvalidResourceParameter` | plafond ≤ 0 ou récupération < 0 | MEC-0004 §3.2 ; T1K-34 |
| `ResourceOutOfBounds` | solde < 0 ou > plafond, sans écrêtage | MEC-0004 §3.2 ; T1K-34, T1K-83 |
| `PositionOutsideMap` | case hors de la carte | A-10.6 |
| `PositionOnImpassableCell` | case infranchissable | A-10.6 ; MEC-0003 L476 |
| `FootprintOverlapsFixedObstacle` | l'emprise au repos chevauche un mur, une case infranchissable ou un bord | A-10.6 ; A1 ; MEC-0003 L476 |
| `ConsciousUnitsOverlap` | deux unités conscientes (aptes ou inaptes) se chevauchent intérieurement | L878 ; A-5 ; B-5 ; TJ-22, T1K-84, T1K-95 |
| `UnknownFixedTerrain` | une case ou un mur est déclaré inconnu d'un camp | B-7 ; T1K-100 A |
| `DeclarationUnknownUnit`, `DeclarationOwnSide`, `DuplicateDeclaration` | déclaration qui vise une unité inexistante, une unité du camp observateur, ou qui est répétée | A-10.4, A-10.6 ; contrôle de données |
| `InvalidRelations` | libellé de relation vide | QO-14 ; contrôle de données |

**Admis, sans erreur :** le contact sans chevauchement (`Classify` = `Contact`) ; le chevauchement d'un corps mort ou inconscient avec une autre unité (section 2 de MEC-0005, point 2 ; B-5) ; une bataille sans unité apte, même sans aucune unité (A-10.3, T1K-76) ; une emprise qui dépasse sa case (Q1.2) ; les huit orientations pour toute posture et tout état (1P-Q3) ; la déclaration de toutes les unités non-Joueur (1P-Q6 b) ; des unités non déclarées, donc cachées (B-7, T1K-100 B).

**Géométrie exacte (1P-C-1, 1P-Q4).**
- Une unité est centrée sur sa case (1P-Q2) : sa position est une `GridPosition` ; un placement hors centre n'est pas représentable.
- Emprise contre la carte : `new StepGeometry(map, body).RestIsFree(position, orientation)`, code de MEC-0003 appelé sans modification, une instance par emprise distincte.
- Emprise contre emprise : `ContactGeometry.Classify(a, b)`, où chaque polygone vient de `new Footprint(centre, largeur/2, profondeur/2, orientation).ToPolygon()`, avec le centre de la case (c, l) en (c × W, l × W), W étant la largeur de case de la carte. C'est la convention de `StepGeometry` (L4–L6) ; le LOT-1M a établi la parité du noyau avec `Collision` sur cette convention.
- Seules les paires de deux unités conscientes sont comparées. Aucun préfiltre n'est nécessaire au premier incrément ; s'il en fallait un, il serait exact et testé.
- Aucune virgule flottante, aucune tolérance, aucun disque ou enveloppe à la place du volume réel.

**Emprise effective.** Le scénario donne, pour chaque unité, l'emprise de son type dans sa posture (`UnitBody` : largeur, profondeur, hauteur en millimètres entiers). Le moteur ne choisit aucune valeur par défaut et ne résout aucun profil (QO-11, CT-05).

### 3.2 Phases (M6-C02 à M6-C06 ; QO-01 à QO-06, QO-09, QO-12, A-2, A-9, A-10.1 à A-10.3, B-3, B-6, 1P-Q5)

- `BattleRules.Begin(état créé)` traite la **première entrée** en phase Joueur. Un second appel est refusé (`AlreadyStarted`).
- **Entrée de phase**, dans cet ordre (A-10.2) : le camp devient actif ; chaque unité **consciente** du camp, apte ou inapte, récupère une seule fois : `TU = min(TU + récupération, plafond)`, de même pour l'énergie, indépendamment (MEC-0004 §3.1) ; les inconscientes et les mortes ne récupèrent pas ; l'aptitude est évaluée par l'état tactique seul, jamais par les soldes (A-2) ; sans unité apte, la phase est passée automatiquement et comptée (QO-09) ; sinon, Hostile et Neutre sont terminées par leur contrôleur provisoire sans action (QO-12), et la phase Joueur attend une commande.
- `BattleRules.EndPlayerPhase(état)` n'est accepté qu'en attente du Joueur (refus typés sinon : `NotStarted`, `Suspended`). Il traite Hostile, puis Neutre, puis la clôture du cycle.
- **Clôture du cycle** : si le Joueur a une unité apte, le tour augmente de 1 et la phase Joueur s'ouvre, avec sa récupération (QO-02). Sinon, la bataille est suspendue, sans nouvelle phase ni récupération, et le numéro du cycle achevé est conservé (B-6) : motif `NoSideFit` (« aucun camp apte », A-10.3), prioritaire, si aucun camp n'a d'unité apte ; sinon motif B-3, de nom technique `joueur sans unité apte, contrôleurs inactifs` (1P-Q5, option B), les contrôleurs Hostile et Neutre étant toujours sans action dans MEC-0006. L'identifiant de code (par exemple `PlayerWithoutFitUnit`) reste libre ; le nom technique figure dans la documentation du code et dans le rapport.
- **Messages de suspension**, exacts :
  - B-3 : « Bataille suspendue : aucune unité jouable. » (1P-Q5 : texte affiché ; espaces ordinaires avant le deux-points) ;
  - A-10.3 : le **même** message, « Bataille suspendue : aucune unité jouable. » (1Q-A10.3). Les deux motifs restent distincts dans l'état interne du moteur ; aucun membre public, aucune vue, aucun événement visible, aucun message ni aucun journal du Joueur ne permet de les distinguer.
- Le code ne suppose pas que l'aptitude est constante : il évalue l'aptitude à chaque entrée de phase et à la clôture, même si aucune transition n'existe au premier incrément.

### 3.3 Sélection (M6-C07 ; QO-03, QO-05, QO-08, A-2)

- `BattleRules.CheckSelection(état, id)` ne modifie rien. Elle accepte une unité du Joueur, consciente apte, pendant l'attente du Joueur, quels que soient ses soldes et sa posture (T1K-59, T1K-99).
- Refus typés : `NotStarted`, `Suspended`, `UnknownUnit`, `NotOwnUnit`, `UnitNotFit`.
- **Non-fuite** (M6-C16) : un identifiant d'unité non-Joueur que le Joueur ne connaît pas reçoit `UnknownUnit`, comme un identifiant inexistant.
- La sélection courante est tenue par le client : elle n'est pas une activation (QO-03) et ne change pas l'état de bataille. Ce choix technique place la seule source de vérité des règles dans le moteur, qui valide chaque sélection.

### 3.4 Vues des camps (M6-C08 ; A-10.4, B-2, QO-13, 1P-Q6 a et b)

- `état.ViewOf(camp)` rend la vue de ce camp : la carte entière (B-7) ; ses unités, avec leurs ressources ; les unités déclarées connues de ce camp, **sans leurs ressources** ; aucune unité cachée.
- Chaque unité de la vue porte la ou les **sources** de sa connaissance : `Own` ou `Declared` en I1 ; d'autres sources s'ajouteront en I3 (addendum, points 2, 4 et 7).
- Une déclaration reste valable pendant toute la bataille (1P-Q6 a).
- Les événements de phase sont projetés pour un camp : `progrès.EventsVisibleTo(Side.Player)` détaille les récupérations des unités du Joueur ; pour les autres camps, il ne montre que l'entrée et la fin de phase, sans détail par unité ni motif de passage, car ce détail révélerait l'existence ou l'aptitude d'unités cachées (M6-C16). La suspension est montrée avec le seul message « Bataille suspendue : aucune unité jouable. », sans le motif interne : les événements visibles du Joueur ne le portent pas (1Q-A10.3).

### 3.5 Relations entre camps (QO-14)

Le scénario donne un libellé, non vide, pour chacune des trois paires de camps. Le moteur les conserve sans les interpréter et n'offre aucun moyen de les changer en cours de bataille (T1K-46, T1K-47). Aucune valeur de relation n'est inventée : leurs valeurs et leurs effets ne sont pas décidés (LOT-1K/06 L39).

### 3.6 Scène de bataille du client (1P-Q6 c)

- Nouvelle scène `Battle.tscn`, script `BattleScene.cs`. Les données des scénarios de bataille sont dans `BattleScenarios.cs` : ce sont des données de test au sens d'A-10.4, pas des règles.
- **Accès :** touche **5** depuis la scène du prototype (`ChangeSceneToFile`). Dans la scène de bataille : **5** recharge la bataille principale ; **6** charge la variante « Joueur sans unité apte » ; **7** la variante « aucun camp apte » ; **R** réinitialise la variante courante ; **T** termine la phase du Joueur ; **clic gauche** sur une unité du Joueur sélectionne ; **Échap** revient au prototype, au scénario 1. Comme pour les touches 1 à 4, la position physique des touches 5, 6 et 7 est reconnue sur un clavier AZERTY.
- **Affichage :** grille, terrain, murs et cases infranchissables lus dans la carte du moteur ; chaque unité de la vue du Joueur dessinée selon son emprise réelle orientée, en couleur par camp (Joueur bleu, Hostile rouge, Neutre jaune), avec une marque d'état (apte, inapte, inconscient, mort) et de posture ; l'unité sélectionnée mise en évidence ; panneau : tour, phase, statut ou message de suspension, unité sélectionnée (état, posture, TU, énergie, plafonds), dernier résultat, journal des événements visibles du Joueur, commandes.
- Le client ne calcule aucune règle : il convertit les clics en cases, appelle le moteur et dessine ce que la vue du Joueur contient. Les coordonnées flottantes ne servent qu'au dessin.
- **Données proposées** pour la bataille principale (carte de 8 × 6 cases de 1 500 mm ; case infranchissable en (3,1) ; mur standard sur l'arête est de (2,0)) :

| Unité | Camp | État | Posture | Case | Orientation | Emprise (mm) | Ressources (plafonds ; soldes) | Connue du Joueur |
|---|---|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (1,4) | N | 600 × 600 × 1 800 | 60/60, 100/20 ; 30 TU, 50 | propre |
| P2 | Joueur | apte | debout | (2,4) | NE | 600 × 600 × 1 800 | idem ; 60, 100 | propre |
| P3 | Joueur | apte | agenouillé | (3,5) | E | 600 × 600 × 1 200 | idem ; 0, 0 | propre |
| P4 | Joueur | inapte | couché | (1,2) | E | 1 200 × 600 × 500 | idem ; 10, 10 | propre |
| P5 | Joueur | mort | couché | (2,3) | NE | 1 200 × 600 × 500 | idem ; 0, 0 | propre |
| H1 | Hostile | apte | debout | (5,1) | S | 600 × 600 × 1 800 | idem ; 60, 100 | déclarée |
| H2 | Hostile | apte | debout | (6,1) | S | 600 × 600 × 1 800 | idem ; 60, 100 | **cachée** |
| H3 | Hostile | apte | debout | (5,4) | N | 2 400 × 600 × 1 800 (dépasse sa case) | idem ; 60, 100 | déclarée |
| H4 | Hostile | inconscient | couché | (6,3) | N | 1 200 × 600 × 500 | idem ; 0, 0 | déclarée |
| H5 | Hostile | apte | debout | (4,0) | N | 1 500 × 600 × 1 800 | idem ; 60, 100 | déclarée |
| N1 | Neutre | apte | debout | (7,5) | W | 600 × 600 × 1 800 | idem ; 60, 100 | déclarée |
| N2 | Neutre | mort | couché | (0,0) | SE | 1 200 × 600 × 500 | idem ; 0, 0 | déclarée |
| N3 | Neutre | apte | debout | (5,0) | N | 1 500 × 600 × 1 800 | idem ; 60, 100 | déclarée ; au contact exact de H5 |

  « 60/60, 100/20 » : 60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées (profil de test Q4.6). **Variante 6** (attendu : suspension B-3) : mêmes unités, mais P1, P2 et P3 conscientes inaptes ; P4 l'est déjà et P5 est mort, de sorte que le Joueur n'a plus aucune unité apte, tandis que H1, H2, H3, H5, N1 et N3 restent aptes. **Variante 7** (attendu : suspension A-10.3) : celles de la variante 6, plus H1, H2, H3, H5, N1 et N3 conscientes inaptes ; H4 est inconsciente et N2 morte, de sorte qu'aucun camp n'a d'unité apte. Le producteur peut corriger une donnée qui se révélerait invalide, ou qui ne produirait pas le comportement attendu de sa variante ; la correction est consignée au rapport. Un contrôle vérifie que chaque scénario de la scène est créé sans erreur et que chaque variante produit sa suspension attendue (§9).

---

## 4. Fichiers autorisés

`A` : ajout. `M` : modification, dans les limites indiquées. Tout autre fichier est hors périmètre.

| Fichier | Nature | Contenu ou limite |
|---|---|---|
| `src/Bastion.Simulation/Battle/BattleTypes.cs` | A | `Side`, `UnitCondition`, `Posture`, `UnitId` |
| `src/Bastion.Simulation/Battle/BattleScenario.cs` | A | `BattleScenario`, `BattleUnitSetup`, `UnitResources`, `SideRelations`, `DeclaredKnowledge`, `UnknownFixedTerrain` |
| `src/Bastion.Simulation/Battle/BattleState.cs` | A | `BattleState`, `BattleStatus`, `SuspensionReason` ; `BattleUnit` (interne) |
| `src/Bastion.Simulation/Battle/BattleRules.cs` | A | `Create`, `Begin`, `EndPlayerPhase`, `CheckSelection`, messages |
| `src/Bastion.Simulation/Battle/BattleResults.cs` | A | `BattleCreation`, `BattleSetupError`, `BattleSetupErrorCode`, `BattleProgress`, `PhaseEvent`, `PhaseEventKind`, `SelectionResult`, `BattleCommandRefusal` |
| `src/Bastion.Simulation/Battle/SideView.cs` | A | `SideView`, `KnownUnit`, `KnowledgeBasis` |
| `src/Bastion.Simulation/Battle/BattleValidation.cs` | A | validation (interne) |
| `src/Bastion.Simulation/Battle/PhaseEngine.cs` | A | entrées de phase, récupérations, clôture (interne) |
| `src/Bastion.Simulation/Battle/UnitFootprints.cs` | A | passage d'une unité au noyau : `Footprint`, `ConvexPolygon`, `Classify` (interne) |
| `tests/Bastion.Simulation.Tests/Battle/*.cs` | A | tests du §9 |
| `src/Bastion.Client.Godot/Battle.tscn` | A | scène de bataille |
| `src/Bastion.Client.Godot/BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs` | A | script, données, contrôle fumée de la scène |
| `src/Bastion.Client.Godot/*.cs.uid` des trois scripts ajoutés | A | fichiers générés par Godot 4.7.2 à l'import ; jamais écrits à la main |
| `src/Bastion.Client.Godot/PrototypeScene.cs` | M | **seulement** : la touche 5, qui ouvre `Battle.tscn` ; la mention de la touche 5 dans la légende ; une garde qui empêche une seconde exécution du contrôle fumée quand la scène du prototype est rechargée. Aucune autre ligne des scénarios 1 à 4 n'est modifiée |
| `src/Bastion.Client.Godot/SmokeTest.cs` | M | **seulement** la fin de `RunAsync` : avant de quitter, enchaîner `BattleSmokeTest`, dont les échecs s'ajoutent au compte, et quitter par l'arbre de scène. Les contrôles existants restent identiques et dans le même ordre ; le code de sortie reste 0, 1 ou 2 |
| `src/Bastion.Client.Godot/README.md` | M | section sur la scène de bataille, avec l'emplacement de l'unité cachée H2 |
| `docs/mandates/BASTION-MANDAT-LOT-1Q-v1.0-transcription.md`, `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md` et `docs/mandates/README.md` | A, M | archivage du mandat LOT-1Q et du présent mandat, lignes d'index (AN-1 ; mandat LOT-1Q, §4) |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | M | **seulement**, par le coordinateur : consignation des décisions complémentaires du §0 dans `MEC-0006` (section 12, annotations de M6-C06 et M6-C12) et renvoi dans la section 10 de `MEC-0005` (mandat LOT-1Q, §4) |
| `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION.md` et `…-RELECTURE.md` | A | rapport de fin de mandat et rapport de relecture |

**Hors périmètre, explicitement :** `src/Bastion.Simulation/Movement/**`, dont le noyau `Geometry/` (il est appelé, jamais modifié) ; `src/Bastion.Simulation/Turns/**` ; `src/Bastion.Simulation/InternalsVisibleToTests.cs` ; tous les tests existants ; `Main.tscn`, `project.godot`, le `.csproj` du client ; `.github/`, `scripts/harness/`, `.claude/`, `CLAUDE.md` ; `docs/gameplay/`, `docs/decisions/`, `docs/references/` ; le registre ne change que dans la limite de la ligne `docs/gameplay/GAMEPLAY-DECISIONS.md` ci-dessus.

---

## 5. Conception technique retenue

Ces choix sont techniques. Ils sont justifiés ici et peuvent être adaptés par le producteur sans changer aucun comportement ; tout écart est consigné au rapport.

| Choix | Justification |
|---|---|
| Espace de noms `Bastion.Simulation.Battle`, dossier `src/Bastion.Simulation/Battle/` | séparation de MEC-0003 (`Movement`) et MEC-0004 (`Turns`) ; QO-15 |
| Types utilisés par le client : **publics** ; validation, phases, passage au noyau : **internes** ; noyau inchangé et **interne** | le client n'est pas ami de l'assembly (mandat LOT-1M v1.1 L50) ; consigne du mandat LOT-1P ; mandat LOT-1M, critère C3 |
| État de bataille **immuable** : chaque commande rend un nouvel état | cohérence avec `UnitState` et `TurnState` ; refus atomiques simples (M6-I06) ; TJ-16 reste un choix technique, sans valeur de règle |
| Erreurs de création **collectées**, sans exception ; exceptions réservées aux arguments nuls | refus atomique avec explication complète (A-10.6, CT-02) |
| **Ordre canonique** des unités : identifiant, comparaison ordinale ; erreurs triées par code puis par identifiant | déterminisme (QO-13, CT-11) ; résultat indépendant de l'ordre des unités dans le scénario |
| `Create` puis `Begin` | rend observables « aucune récupération à la création » et « récupération à la première entrée » (A-9, T1K-61) ; CT-03 laisse ce choix ouvert |
| États exposés : seulement « créé », « attente du Joueur », « suspendu » ; les phases Hostile et Neutre sont traitées dans la commande | les contrôleurs sont sans action (QO-12) ; aucune commande humaine ne peut viser une phase automatique (TJ-24) |
| Sélection tenue par le client, validée par le moteur | QO-03 ; CT-04 laisse le choix ouvert ; pas d'état d'interface dans l'état de bataille |
| Vue par projection (`ViewOf`, `EventsVisibleTo`) ; ressources des autres camps absentes | trois couches d'information (CT-07, LOT-1K/11 L25–L31) ; non-fuite (M6-C16) |
| Sources de connaissance portées par chaque unité de la vue | distinguer les sources dès I1 (addendum, points 2, 4 et 7) |
| Relations : trois libellés opaques | QO-14, sans inventer de valeur (LOT-1K/06 L39) |
| Réemploi de `UnitBody`, `GridPosition`, `Direction`, `TacticalMap` (publics) et de `StepGeometry` (interne), sans modification | A-3, CT-12 ; aucun doublon de géométrie de carte |
| Pas de réemploi de `TurnRules` pour les ressources | `TurnRules` porte la fin de tour de MEC-0004, que MEC-0006 ne déclenche pas (QO-04, A-9) ; la parité des formules est testée |

**Signatures indicatives** (publiques sauf mention) :

```csharp
namespace Bastion.Simulation.Battle;

public enum Side { Player, Hostile, Neutral }                       // ordre des phases
public enum UnitCondition { ConsciousFit, ConsciousUnfit, Unconscious, Dead }
public enum Posture { Standing, Kneeling, Prone }
public readonly record struct UnitId(string Value) : IComparable<UnitId>;   // ordinal

public sealed record UnitResources(int MaxTu, int TuRecovery, int MaxEnergy, int EnergyRecovery, int Tu, int Energy);
public sealed record BattleUnitSetup(UnitId Id, Side Side, UnitCondition Condition, Posture Posture,
    GridPosition Position, Direction Orientation, UnitBody Body, UnitResources Resources);
public sealed record SideRelations(string PlayerHostile, string PlayerNeutral, string HostileNeutral);
public sealed record DeclaredKnowledge(Side Observer, UnitId Unit);
public sealed record UnknownFixedTerrain(Side Observer, GridPosition Cell, Direction? WallSide);
public sealed record BattleScenario(TacticalMap Map, IReadOnlyList<BattleUnitSetup> Units, SideRelations Relations,
    IReadOnlyList<DeclaredKnowledge> DeclaredKnowledge, IReadOnlyList<UnknownFixedTerrain> UnknownFixedTerrain);

public enum BattleStatus { Created, AwaitingPlayer, Suspended }
internal enum SuspensionReason { NoSideFit /* A-10.3, « aucun camp apte » */, PlayerWithoutFitUnit /* B-3, « joueur sans unité apte, contrôleurs inactifs » */ }
public sealed class BattleState            // constructeur interne ; immuable
{
    public int Turn { get; }
    public Side ActiveSide { get; }
    public BattleStatus Status { get; }
    internal SuspensionReason? Suspension { get; }   // motif interne (1Q-A10.3) : aucun membre public ne l'expose
    public TacticalMap Map { get; }
    public SideRelations Relations { get; }
    public SideView ViewOf(Side observer);
}

public enum KnowledgeBasis { Own, Declared }                         // I3 ajoutera d'autres sources
public sealed record KnownUnit(UnitId Id, Side Side, UnitCondition Condition, Posture Posture, GridPosition Position,
    Direction Orientation, int WidthMm, int DepthMm, int HeightMm, UnitResources? Resources, IReadOnlyList<KnowledgeBasis> Bases);
public sealed class SideView { public Side Observer { get; } public IReadOnlyList<KnownUnit> Units { get; } }

public enum BattleCommandRefusal { None, NotStarted, AlreadyStarted, Suspended, UnknownUnit, NotOwnUnit, UnitNotFit }
public enum PhaseEventKind { PhaseEntered, Recovered, PhasePassedWithoutFitUnit, ControllerEndedPhase, TurnStarted, Suspended }
public sealed record PhaseEvent(PhaseEventKind Kind, int Turn, Side Side, UnitId? Unit,
    int TuBefore, int TuAfter, int EnergyBefore, int EnergyAfter);   // aucun motif de suspension (1Q-A10.3)
public sealed record BattleProgress(BattleState State, IReadOnlyList<PhaseEvent> Events, BattleCommandRefusal Refusal)
{
    public IReadOnlyList<PhaseEvent> EventsVisibleTo(Side observer);
}
public sealed record BattleCreation(BattleState? State, IReadOnlyList<BattleSetupError> Errors);
public sealed record BattleSetupError(BattleSetupErrorCode Code, string Message, IReadOnlyList<UnitId> Units);
public sealed record SelectionResult(UnitId Unit, BattleCommandRefusal Refusal);

public static class BattleRules
{
    public static BattleCreation Create(BattleScenario scenario);
    public static BattleProgress Begin(BattleState created);
    public static BattleProgress EndPlayerPhase(BattleState state);
    public static SelectionResult CheckSelection(BattleState state, UnitId unit);
    public const string SuspendedMessage = "Bataille suspendue : aucune unité jouable.";   // A-10.3 et B-3 (1Q-A10.3)
}
```

---

## 6. Invariants

À tenir après chaque commande, et vérifiés par les tests :
- **INV-1** — Aucun type de `Bastion.Simulation` ne référence Godot (test existant `SimulationDoesNotReferenceGodot`) ; le client ne contient aucune règle (M6-I01).
- **INV-2** — `TurnState`, `TurnRules`, `MovementModel` et tout fichier de `Movement/` et `Turns/` sont inchangés (M6-I02, M6-I03).
- **INV-3** — Aucun type du noyau n'apparaît dans la surface publique : aucun membre public d'un type public de `Battle` n'expose `Footprint`, `ConvexPolygon`, `Surd`, `Rational`, `Vec` ni `ContactGeometry` (M6-I04).
- **INV-4** — Dans tout état créé, deux unités conscientes ne se chevauchent jamais intérieurement, et aucune emprise ne chevauche un obstacle fixe (M6-I05).
- **INV-5** — Un refus (création, commande) laisse l'état d'entrée intact et n'en produit aucun autre (M6-I06).
- **INV-6** — Mêmes entrées, même résultat ; une permutation des unités du scénario ne change ni l'état, ni les événements, ni les erreurs (M6-I07).
- **INV-7** — 0 ≤ solde ≤ plafond ; une récupération par entrée de phase du camp, jamais à la création ; le tour n'augmente qu'au retour effectif en phase Joueur (M6-I08).
- **INV-8** — Ni la vue du Joueur, ni les événements qui lui sont visibles, ni une réponse à une commande, ni un message, ni un membre public ne dépendent d'une unité qu'il ne connaît pas (M6-C16). Les deux motifs de suspension A-10.3 et B-3 restent internes et produisent le même message (1Q-A10.3).

---

## 7. Exclusions

Toute marche, zone, chemin, ordre de déplacement et révélation ; toute fonction du noyau autre que celles d'AN-2 ; changements de posture et d'état ; combats, IA, réactions ; effets des relations ; reprise d'une suspension ; issue de bataille ; perception visuelle, communication, mémoire ; les critères `X` et `O` ; toute exclusion du bloc 9 de MEC-0006 ; tout ce qui relève de I2 et I3 (livrable 4) ; le changement de posture, action distincte confirmée par 1Q-T1, n'est pas implémenté ; la règle de contact initial (1Q-T2) et l'alignement de l'énergie sur les TU (1Q-QF1) relèvent de la tranche I3.

---

## 8. Critères prévisionnels couverts

Identifiants de `docs/reviews/LOT-1K/04-MATRICE-TESTS-PREVISIONNELS.md`, à instancier en tests avec des données et des assertions concrètes : TJ-01 à TJ-06, TJ-08 à TJ-10, TJ-15, TJ-17 à TJ-19, TJ-21, TJ-22, TJ-24, TJ-27, TJ-28 ; T1K-29, T1K-31 à T1K-34, T1K-36 (sélection), T1K-43, T1K-44, T1K-46, T1K-47, T1K-49, T1K-53, T1K-70, T1K-71 (parties statiques), T1K-54 à T1K-57, T1K-59 à T1K-62 (parties phases et sélection), T1K-73, T1K-75, T1K-76, T1K-78, T1K-81 à T1K-85, T1K-87, T1K-91, T1K-95, T1K-97, T1K-98, T1K-99 (partie phase), T1K-100 (scénarios A et B). Les recouvrements de `LOT-1K/04` L147–L159 peuvent partager un test, en gardant la trace de chaque identifiant (CT-13).

---

## 9. Stratégie de test

**Tests unitaires et d'intégration** (`tests/Bastion.Simulation.Tests/Battle/`), répartis à titre indicatif :

| Fichier | Contenu |
|---|---|
| `BattleCreationTests.cs` | chaque code d'erreur du §3.1 ; refus atomique (aucun état) ; erreurs multiples dans l'ordre canonique ; cas admis du §3.1 ; contact exact admis (deux emprises de 1 500 × 600 mm orientées N dans deux cases voisines est-ouest) et chevauchement de 1 mm refusé (une emprise de 1 502 × 600 mm et une de 1 500 × 600 mm ; deux emprises de 1 502 mm donneraient 2 mm) ; grandes emprises dans des cases voisines ; couché orienté NE admis, puis refusé contre un mur ; huit orientations pour chaque posture et chaque état ; conscient sur un corps admis ; T1K-95 ; T1K-100 A et B ; déclaration totale admise ; TJ-15 |
| `BattleGeometryOracleTests.cs` | **intégration de la classe 1 contre des oracles indépendants** (1P-Q4-bis) : décision de la validation (chevauchement entre conscients) comparée à O2 `ClipRelation` et, quand il s'applique, à O1 `AlignedFrameRelation`, sur une énumération calibrée : gabarits 600 × 600, 1 200 × 600, 1 500 × 600, 1 600 × 1 600 et 2 400 × 600 ; huit caps pour chacune des deux unités ; décalages de −1 à 1 case en colonne et en ligne ; de 10 000 à 15 000 paires. Contrôle de propriété : tout contact trouvé l'est entre deux emprises orientées N, E, S ou W (lemme L, C2) |
| `BattleMapParityTests.cs` | parité de la validation contre la carte avec `MovementModel.CreateState`, sur les configurations de MEC-0003 (T12, T13, T14, T19, T24 à T28) et leurs variantes non debout |
| `BattlePhaseTests.cs` | TJ-01 à TJ-04, TJ-08 à TJ-10, TJ-19, TJ-21, TJ-28 ; T1K-29, T1K-31, T1K-33, T1K-54, T1K-55, T1K-57, T1K-61, T1K-62, T1K-73, T1K-75, T1K-76, T1K-78, T1K-91, T1K-97, T1K-98, T1K-99 ; refus de `Begin` et d'`EndPlayerPhase` ; messages exacts ; **parité des formules** de récupération avec `TurnRules.EndTurn` pour les mêmes paramètres |
| `BattleSelectionTests.cs` | TJ-05, TJ-06, TJ-24 ; T1K-36, T1K-59, T1K-60, T1K-99 ; identifiant d'unité cachée traité comme inexistant ; la sélection ne change pas l'état |
| `BattleViewTests.cs` | T1K-43, T1K-44, T1K-81, T1K-100 B ; ressources absentes pour les autres camps ; déclarations durables sur plusieurs cycles ; sources `Own` et `Declared` ; `EventsVisibleTo` sans détail des autres camps |
| `BattleRelationsTests.cs` | T1K-46, T1K-47 |
| `BattleDeterminismTests.cs` | TJ-18 ; permutation des unités (CT-11, essai supplémentaire proposé par LOT-1L/02 L112) |
| `BattleSurfaceTests.cs` | INV-3 et INV-8 par réflexion sur les membres publics : les types du noyau et le motif de suspension restent non publics |
| — | la création sans erreur de chacun des trois scénarios de la scène est contrôlée par le contrôle fumée du client, puisque le projet de tests ne référence pas le client ; un scénario équivalent à la bataille principale figure aussi dans les tests .NET |

**Proportionnalité** (mandat LOT-1Q, §6). Un même scénario peut couvrir plusieurs critères, à condition de tracer chaque identifiant ; pas de tests redondants. Les tests vérifient, par l'accès interne, que les deux motifs de suspension restent distincts dans l'état, et, par la surface publique, qu'ils produisent le même message.

**Indépendance.** Les tests d'acceptation et d'oracle sont écrits par un agent distinct du producteur, à partir de ce mandat, de MEC-0006 et des signatures du §5 (§12).

**Calibrage.** La durée ajoutée à `dotnet test` est mesurée et consignée. Cible : moins de 15 s de plus sur la machine de mesure. La décision D3 du LOT-1M a accepté la durée de la suite actuelle, pas une durée indéfinie.

**Contrôle fumée Godot** (`BattleSmokeTest.cs`), lancé par l'entrée `--smoke-test` existante, sans modifier `.github/` :
- après les contrôles inchangés des scénarios 1 à 4 : touche 5, puis scène de bataille chargée, les trois scénarios de la scène créés sans erreur, tour 1, phase Joueur, nombre d'unités de la vue du Joueur égal à celui que rend le moteur, H2 absente ;
- clic sur P1 : sélection ; clic sur H1 : refus ; T : tour 2 et événements visibles ;
- touche 6 : passage automatique des trois phases et suspension (motif interne B-3), message « Bataille suspendue : aucune unité jouable. », tour 1 ; touche 7 : suspension (motif interne A-10.3), même message, tour 1 ; le panneau et le journal n'affichent aucun autre libellé de suspension ; R ; 5 ; Échap : retour au prototype, scénario 1 dans son état initial ;
- code de sortie 0 si tout réussit.
- **Voie de repli**, si le changement de scène ne peut pas être contrôlé en mode headless sans relancer le contrôle des scénarios 1 à 4 : instancier `Battle.tscn` à côté de la scène du prototype, dont l'entrée est désactivée pendant ce contrôle, et contrôler la touche 5 séparément. Si aucune des deux voies ne fonctionne sans modifier la CI : **arrêt** (§13).

---

## 10. Critères d'acceptation

- **C1 — Commandes.** `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`, `bash scripts/harness/test-hooks.sh`, restauration, compilation Release et Debug, format du client, contrôle fumée headless : tous réussis, avec sorties et codes de sortie consignés au rapport.
- **C2 — Diff.** `git diff --name-status origin/main...HEAD` ne montre que les fichiers du §4, dans leurs limites. Aucun fichier de `Movement/`, de `Turns/` ni des tests existants n'est touché.
- **C3 — Surface.** Les types du §5 sont publics ou internes comme indiqué ; INV-3 testé.
- **C4 — Comportements.** Chaque comportement du §3 est couvert par au moins un test réussi ; les critères du §8 sont tous instanciés, avec leur identifiant en commentaire ou en nom de test.
- **C5 — Exactitude.** Aucun `float`, `double` ni `decimal` dans une décision de la simulation ajoutée (les millimètres de `UnitBody` sont entiers) ; aucune tolérance.
- **C6 — Oracles.** Le test d'oracle concorde sur toute l'énumération ; sa taille et sa durée sont consignées.
- **C7 — Parités.** Validation contre la carte identique à `MovementModel.CreateState` ; formules de récupération identiques à `TurnRules.EndTurn`.
- **C8 — Non-régression.** Tests existants inchangés et réussis, en nombre égal à celui de la base (144 .NET et 75 hooks à `97143ee`, à revérifier sur la base P-3) ; contrôles fumée des scénarios 1 à 4 identiques en nombre et en libellés.
- **C9 — Client.** Le client n'appelle que des types publics ; aucune règle n'y est écrite (lecture du code par le relecteur).
- **C10 — Traçabilité.** La description de la PR contient la ligne du §14, seule ligne de traçabilité ; l'étape « Traçabilité simulation (PR) » de la CI réussit.
- **C11 — CI.** CI de la PR réussie, état relevé par l'API et consigné.
- **C12 — Relecture.** Relecture indépendante favorable, ou réserves levées ; le relecteur ne s'accorde pas la validation finale.
- **C13 — Rapport.** Rapport de fin de mandat dans `docs/reviews/`, avec les quatre états distincts : exécuté et réussi, exécuté et échoué, inspecté seulement, non vérifié.

---

## 11. Stratégie de non-régression

1. Relever, sur la base P-3 et avant tout changement : le nombre de tests .NET, la durée de `dotnet test`, le nombre de tests des hooks, le nombre et la liste des lignes « SMOKE OK » du contrôle fumée.
2. Après chaque étape de production : `dotnet build` et `dotnet test` complets.
3. À la fin : refaire les relevés du point 1 ; les tests et contrôles anciens doivent être identiques en nombre et réussis ; les nouveaux s'y ajoutent.
4. `git diff origin/main...HEAD -- src/Bastion.Simulation/Movement src/Bastion.Simulation/Turns tests/Bastion.Simulation.Tests/Movement tests/Bastion.Simulation.Tests/Turns tests/Bastion.Simulation.Tests/SmokeTests.cs` doit être vide.
5. Le diff de `SmokeTest.cs` et de `PrototypeScene.cs` est relu ligne à ligne par le relecteur, au regard des limites du §4.

---

## 12. Responsabilités

| Rôle | Qui | Responsabilité |
|---|---|---|
| Propriétaire | humain | valide ce mandat (P-2) ; essaie la scène dans Godot (§15) ; décide de la fusion (AN-6) |
| Coordinateur | session principale Claude Code | prépare la branche ; délègue ; exécute et consigne les commandes ; commite, pousse, ouvre la PR brouillon ; relève la CI ; rédige le rapport ; s'arrête à la PR |
| Producteur | agent distinct | écrit le code de la simulation et du client, et ses tests de développement ; ne commite pas |
| Auteur des tests d'acceptation | agent distinct du producteur | écrit, depuis le mandat, MEC-0006 et les signatures du §5, les tests des critères du §8 et le test d'oracle ; ne modifie pas le code de production |
| Relecteur indépendant | agent distinct des deux précédents, sans outil d'édition | relit le diff, les risques, les tests et la conformité au mandat et à MEC-0006 ; rédige son rapport ; ne s'accorde pas la validation finale |
| Contrôles automatiques | CI, hooks, scripts | preuves partielles |

Le rapport d'un agent n'est jamais une preuve à lui seul : les commandes sont réexécutées et consignées par le coordinateur.

---

## 13. Conditions d'arrêt

Arrêter, ne rien contourner, et présenter la situation au propriétaire si :
- P-1 n'est pas rempli, ou si `origin/main` ne contient pas MEC-0006 avec une décision commençant par « acceptée » ;
- il faut modifier un fichier hors du §4, ou un fichier du §4 au-delà de sa limite (en particulier `Movement/`, `Turns/`, un test existant, la CI, le harnais, `CLAUDE.md`, le registre) ;
- il faut une règle de jeu absente de MEC-0006, ou trancher un point qu'elle ne tranche pas ;
- il faut un calcul non exact, une tolérance, ou une fonction du noyau autre que celles d'AN-2 ;
- il faut rendre public un type du noyau ;
- un test d'oracle ou un test du noyau échoue : arrêt et analyse contradictoire, sans ajuster le test pour le faire passer ;
- la durée de `dotnet test` augmente de plus de 20 s sur la machine de mesure ;
- le contrôle fumée de la scène de bataille est impossible sans modifier la CI ;
- un hook du harnais bloque une action : ne pas le contourner ;
- les fichiers `.uid` ne peuvent pas être générés par Godot 4.7.2.

---

## 14. Publication et traçabilité

- **Base :** `git fetch origin main`, puis branche `claude/lot-1q-i1-bataille-phases-selection` créée depuis `origin/main` (P-3).
- **Commits :** sur cette branche seulement, messages en français, avec les lignes d'attribution en vigueur.
- **Push :** sur cette seule branche (AN-5). Aucun push sur `main`, aucune réécriture d'historique, aucune suppression de branche.
- **PR :** brouillon, vers `main`. Sa description contient, **seule sur sa ligne**, sans puce, gras, citation ni backticks, hors de tout bloc de code, avec des espaces ordinaires, la ligne :

Traçabilité simulation : MEC-0006 — tranche I1 : état de bataille, validation initiale (noyau exact, classe 1), phases, suspensions, sélection et vue du Joueur, sans marche

  Aucune autre ligne de traçabilité, en particulier aucune ligne `TECHNIQUE` : la dérogation G-2 du LOT-1M ne s'applique pas. Cette ligne a été vérifiée contre le script de traçabilité du dépôt, sur une copie du registre modifié (livrable 3 du LOT-1P, §5 : code 0).
- **CI :** état réel relevé par `gh api repos/{owner}/{repo}/commits/{sha}/check-runs` et consigné.
- **Fusion :** non autorisée (AN-6).
- **Fin :** le coordinateur indique au propriétaire le chemin du rapport, la branche, le SHA du dernier commit, le lien de la PR et l'état réel de la CI, puis s'arrête. Il n'enchaîne pas sur I2.

---

## 15. Validation manuelle par le propriétaire

Dans Godot 4.7.2 .NET, après compilation Debug du client (README du client) : suivre les dix étapes de la section « Validation manuelle proposée » du README du client. Elles reprennent celles du livrable 4, §2 (« Scénarios de validation manuelle »), mises en conformité avec 1Q-A10.3 et le §3.4, qui prévalent : à l'étape 5, le journal du Joueur ne montre des phases Hostile et Neutre que leur début et leur fin, sans récupération ni autre détail ; à l'étape 7, le message attendu est « Bataille suspendue : aucune unité jouable. », comme à l'étape 6. Les observations du propriétaire sont des déclarations, distinctes des vérifications automatisées ; le rapport les consigne comme telles si elles lui sont transmises.

---

## 16. Rapport de fin de mandat

`docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION.md` : résumé ; fichiers ; commandes avec sorties et codes ; relevés avant et après (§11) ; durée ajoutée ; taille et durée de l'énumération d'oracle ; écarts aux choix du §5 ; données de la scène, et corrections éventuelles ; points non vérifiés ; limites ; points à décider ; relecture et traitement des constats ; état de la CI. Un rapport de relecture distinct, `…-RELECTURE.md`.

---

## 17. Historique

| Version | Date | Objet |
|---|---|---|
| 1.0 (projet) | 1er décembre 2026 | Rédaction par le producteur du LOT-1P ; non autorisé |
| 1.1 (projet) | 1er décembre 2026 | Corrections de la relecture du LOT-1P : variantes 6 et 7 (m-1), nom technique du motif B-3 (m-4), message d'A-10.3 soumis au propriétaire (o-3), essai de 1 mm (o-5) ; non autorisé |
| 1.2 | 1er décembre 2026 | **Mandat autorisé** (LOT-1Q) : validation du propriétaire, autorisations AN-1 à AN-5 accordées, AN-6 exclue ; décisions complémentaires 1Q-T1, 1Q-T2, 1Q-A10.3 et 1Q-QF1 (§0) ; message unique de suspension et motif interne, y compris dans la validation manuelle (§15) ; principes de proportionnalité |
