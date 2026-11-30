# Bastion — LOT-1M : noyau géométrique exact interne (CT-08)

**Date :** 30 novembre 2026.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md`, 440 lignes, SHA-256 `8ce8a21bf11b6f4889537a4bf6334879e851bf12edd2862172f9cb167d73d686`.
- C'est l'extrait mécanique, sans modification, du livrable 4 de la consolidation technique PA-1 / CT-08, version 2 (lignes 551 à 990, dernier séparateur `---` retiré).
- Il est indexé dans `docs/mandates/README.md`.

**Autorisation :** message du propriétaire du 2026-11-30T16:24:17.393Z (horodatage du journal de session), « BASTION — Autorisation conditionnelle du lot 1 — Noyau géométrique exact ». Le texte exact figure en annexe A. Il accorde :
- G-1 : le mandat, y compris son écriture dans `docs/mandates/` ;
- G-2 : la qualification `TECHNIQUE`, avec une dérogation limitée à ce lot ;
- G-3 : l'option A, `InternalsVisibleTo("Bastion.Simulation.Tests")` ;
- G-4 : la branche dédiée, le commit, le push et la PR en brouillon.

**Aucune fusion n'est autorisée. Aucune nouvelle règle fonctionnelle n'est adoptée.**

**Base :** `origin/main` au commit `6b5fb1a25e242908c29406fe6675d5631d9bc00f`, après `git fetch origin main` au démarrage du lot. Cette référence est celle qu'exige le mandat (§14).

**Branche :** `claude/lot-1m-noyau-geometrique-ct08`, créée depuis `origin/main`.

**État :** lot exécuté, contrôlé par un relecteur indépendant et validé localement par le coordinateur, puis publié par un commit unique sur la branche du lot avec une PR en brouillon. **Rien n'est fusionné.** Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot adressé au propriétaire.

**MEC-0005 conserve ses statuts :** `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`. Aucun registre n'est modifié.

Conventions d'état utilisées dans tout le rapport :
- **exécuté et réussi** ;
- **exécuté et échoué** ;
- **inspecté seulement** ;
- **non vérifié**.

## 1. Résumé

Le lot ajoute un noyau géométrique **interne** et **exact**, dans ℚ(√2), sous `src/Bastion.Simulation/Movement/Geometry/`. Il couvre les classes 1 à 4 de D-1′ :
- la relation statique ternaire de deux polygones convexes : séparés, contact ou chevauchement (D-4) ;
- la translation d'un polygone convexe, avec les trois ensembles d'instants (D-5′) :
  - T_∩, l'intersection fermée ;
  - T_o, le chevauchement intérieur ;
  - T_c = T_∩ ∖ T_o, le contact sans chevauchement ;
- leurs bornes ouvertes ou fermées, l'infimum τ_o = max(0, α) et l'indicateur `OverlapAtInfimum` ⟺ 0 ∈ T_o ;
- le booléen de chevauchement d'une rotation de 45°, 90°, 135° ou 180° autour du centre (D-2, méthode des secteurs ouverts CE-1) ;
- l'ensemble exact des contacts d'une rotation sans chevauchement (P-CE1), contact initial compris.

Ce qui ne change pas :
- aucun fichier existant de `src/` ni de `tests/` n'est modifié ;
- le moteur existant n'appelle pas le noyau ;
- aucune API publique n'est ajoutée ;
- `Surd` et `Rational` sont inchangés ;
- il n'y a ni virgule flottante ni tolérance ;
- aucune notion de jeu n'est introduite : ni camp, ni conscience, ni révélation, ni R1–R5, ni « non décidé » ;
- la classe 5 n'est pas calculée : ni angle de premier chevauchement, ni ordre des bloqueurs.

Les tests sont confiés à des oracles exacts **indépendants** du noyau et de `Collision`, de O1 à O7. S'y ajoutent :
- les cas exacts du §1.14 de la consolidation ;
- les propriétés du lemme de réseau ;
- les relations métamorphiques NV-5 ;
- les cas dégénérés ;
- une parité de **non-régression** avec `Collision`.

La campagne manuelle de mutation donne **23 mutants tués sur 24, et un mutant équivalent démontré (M-14)**. Les 7 mutants complémentaires sont tous tués.

Pour la suite complète, en local, `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` et `bash scripts/harness/test-hooks.sh` rendent tous le code 0. On compte **144 tests réussis**, contre 65 au départ.

## 2. Gouvernance et traçabilité

### 2.1 Qualification TECHNIQUE et dérogation G-2

- **Qualification :** `TECHNIQUE`, accordée par G-2. Le lot ne relève d'aucune fiche de mécanique, et aucune décision fonctionnelle non adoptée n'y est rattachée.
- **Dérogation G-2 :** elle est **explicite et limitée à ce seul lot**, et porte sur l'exigence de fiche de `docs/reviews/LOT-1L/02` L135. Elle ne s'étend à aucun lot ultérieur ; une intégration du noyau dans le moteur relèvera d'une fiche et d'une décision propres.
- **Ligne de traçabilité** de la description de la PR, seule sur sa ligne, sans puce, gras ni backticks, et sans autre ligne de traçabilité :

  Traçabilité simulation : TECHNIQUE — noyau géométrique exact interne (CT-08), sans gameplay ni appel depuis le moteur existant

- **Harnais :** ni `scripts/harness/`, ni `.github/workflows/`, ni `.claude/`, ni `CLAUDE.md` ne sont modifiés (§6). Le contrôle `check-simulation-trace.sh` est appliqué tel quel. Il ne fait qu'une vérification syntaxique de la déclaration `TECHNIQUE` : l'absence de gameplay est établie par la relecture (§8) et par le contrôle C13 (§9).
- **Skills :** le dépôt n'en définit aucune ; `.claude/` ne contient que `settings.json`, qui déclare les hooks `PreToolUse` et `Stop` du harnais.

### 2.2 Séparation des responsabilités

| Rôle | Exécutant | Production |
|---|---|---|
| Production du code | agent producteur du code, distinct des autres | les six fichiers de `src/` |
| Production et vérification des tests | agent producteur des tests, distinct ; n'a pas écrit le code | les dix fichiers de tests ; oracles ; campagne de mutation |
| Revue indépendante | agent relecteur, distinct ; n'a écrit aucune ligne du lot | `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08-RELECTURE.md` |
| Validation finale | coordinateur (session principale) | contrôles du §6, ce rapport, commit, push, PR |

Le coordinateur n'a écrit aucune ligne de `src/` ni de `tests/`. Les seuls fichiers qu'il a écrits dans le dépôt sont :
- le mandat ;
- la ligne d'index du README ;
- ce rapport ;
- la copie, à l'identique, du rapport du relecteur.

## 3. Phase préalable : correction du mandat

**Corrections intégrées par le producteur** dans la consolidation v2. Le coordinateur les a vérifiées sur le diff v1 → v2 (22 blocs) :
- AC-1 : incompatibilité entre C13 et `InternalsVisibleTo` ;
- AC-2 : contradiction sur `docs/mandates/` ;
- reformulation de NV-5 ;
- suppression de l'option B ;
- corrections des mutants M-14, M-15, M-18 et M-24 ;
- ajout de l'oracle O7 ;
- actualisation de la matrice des preuves ;
- statut accordé de G-1 à G-4.

Les autres changements du diff sont les corrections localisées du validateur (lignes L574, L741, L746, L755 et L818 de la consolidation v2) et la formulation `TECHNIQUE`. **Aucune règle fonctionnelle n'a été modifiée.**

**D-5′ : infimum du chevauchement.** Le coordinateur a vérifié à la main la formulation de D-TAU et D-SIG, y compris quand le chevauchement existe dès l'instant initial :
- τ_o = max(0, α) n'est défini que si T_o ∩ [0, 1] ≠ ∅ ;
- `OverlapAtInfimum` ⟺ 0 ∈ T_o ⟺ (`Overlaps` et α < 0).

Il a examiné les cas suivants :
- α = 0 : τ_o = 0 ∈ T_c, et l'indicateur est faux ;
- α < 0 < β, avec β < 1, β = 1 ou β > 1 : τ_o = 0 ∈ T_o, et l'indicateur est vrai ;
- α < 0 = β : T_o ∩ [0, 1] = ∅, τ_o n'est pas défini, et T_c ∩ [0, 1] = {0}.

Les illustrations α = −4/15, β = 7/15 et α = −4/5, β = 0 sont exactes. Ces cas sont testés (§7.2, C11).

**Incohérences rédactionnelles résiduelles.** Le producteur en a signalé onze, toutes sans portée sur le fond. Les numéros de ligne de la consolidation v2 donnent ceux du mandat en retirant 550.

| N° | Incohérence | Lecture retenue pour l'exécution |
|---|---|---|
| 1 | C9 (mandat L388) cite « O1 à O6 » alors que O7 est ajouté (L266) ; la règle d'arrêt de O7 manque au §12 | C9 inclut O7 ; l'absence de témoin O7 est traitée comme un arrêt |
| 2 | C3 (L337) dit « aucun fichier existant n'est modifié », et le §12 (L406) prévoit un arrêt sur une modification de fichier existant, alors que la ligne du README est autorisée | la ligne d'index du README, autorisée par G-1 et AN-1, est la seule exception |
| 3 | « Variantes déconseillées » et « si aucune option n'est autorisée … arrêt » (§2) | sans objet : l'option A est accordée (G-3) |
| 4 | titres « Projet de mandat » et « Mandat proposé » | conservés, puisque l'extraction est mécanique ; l'index du README en fait état |
| 5 | étiquettes « non relue » et « [NOUVELLE — à relire] » du livrable 1 | la matrice validée fait foi (validation B) |
| 6 | E-a « à confirmer par le validateur » | confirmé par la validation B |
| 7 | E-f laisse entendre que `==` existe pour `Surd` | lecture du §7 du mandat (L213) : `==` n'existe que pour `Vec` et `Box`, et l'`Equals` hérité est interdit |
| 8 | synthèse, verdict et section « non vérifié » de la v2, restés dans l'état de la v1 | hors mandat, sans effet |
| 9 | M-18 : la liste attendue contient aussi (7/25, 24/25), coin 3 | le test compare la liste EXACTE, `Kind` compris (§7.3) |
| 10 | « aucune autre ligne de traçabilité » ne figure qu'en G-2 | appliqué : une seule ligne dans la PR |
| 11 | le §15 parle d'autorisations « requises » | elles sont accordées (G-1 à G-4) ; sans effet |

Aucune contradiction substantielle n'est apparue. Rien n'a donc été soumis au propriétaire avant l'implémentation.

## 4. Fichiers

Liste exhaustive des changements par rapport à `origin/main` (`6b5fb1a`). A = ajouté, M = modifié. Il n'y a aucune suppression ni aucun renommage. Les empreintes sont en annexe C.

| État | Fichier | Lignes | Rôle |
|---|---|---:|---|
| M | `docs/mandates/README.md` | +1 | ligne d'index du mandat (G-1, AN-1) |
| A | `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md` | 440 | mandat autorisé (G-1) |
| A | `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md` | — | ce rapport |
| A | `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08-RELECTURE.md` | 507 | rapport du relecteur indépendant, versionné tel quel |
| A | `src/Bastion.Simulation/InternalsVisibleToTests.cs` | 3 | `[assembly: InternalsVisibleTo("Bastion.Simulation.Tests")]` (G-3) |
| A | `src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs` | 107 | polygone convexe strict, normales extérieures réelles, `FromBox`, `Translated` |
| A | `src/Bastion.Simulation/Movement/Geometry/Footprint.cs` | 101 | emprise rectangulaire orientée ; rangs des coins de `StepGeometry` L124–138 |
| A | `src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs` | 258 | `ExactInterval`, `ContactTimesShape`, `ContactTimes` (`Difference`) |
| A | `src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs` | 536 | `Classify`, `Translate`, `RotationOverlaps`, `RotationContacts` |
| A | `src/Bastion.Simulation/Movement/Geometry/ContactResults.cs` | 161 | `StaticRelation`, `TranslationContact`, `RotationContactKind`, `RotationContactAngle`, `RotationContactResult` |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactAssert.cs` | 699 | assertions exactes ; confrontation du noyau aux oracles ; formes de test, dont les polygones non symétriques |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactOracles.cs` | 1042 | oracles O1 à O7 et calcul direct en `BigInteger` |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/StaticRelationTests.cs` | 208 | relation statique (C6), dont l'énumération des polygones non symétriques |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/TranslationContactTests.cs` | 337 | translations (C6), dont le triangle de MI-1 et l'énumération des polygones non symétriques |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/RotationContactTests.cs` | 228 | rotations (C6, C9) |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/LatticePropertyTests.cs` | 373 | lemme L, C1, C3 (a)(b), contre-test R-1 (C7) |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/MetamorphicTests.cs` | 278 | NV-5 (a) à (e), identité de D-3 (C10) |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/DegenerateCaseTests.cs` | 246 | cas dégénérés (C11) |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/CollisionParityTests.cs` | 221 | parité de non-régression avec `Collision` (C5) |
| A | `tests/Bastion.Simulation.Tests/Movement/Geometry/KernelBoundaryTests.cs` | 246 | préconditions, C3, C8, mode commun `Surd`/`BigInteger` |

Tous les noms de fichiers sont ceux de la liste autorisée du §4 du mandat. Aucun autre fichier n'est touché, en particulier :
- ni les `.csproj`, ni `Bastion.slnx`, ni `Directory.Build.props`, ni `global.json` ;
- ni le client Godot ;
- ni le harnais ;
- ni `docs/gameplay`, `docs/decisions` ou `docs/references`.

## 5. Correspondance entre énoncés et fonctions

Les énoncés renvoient au livrable 1 de la consolidation. Toutes les fonctions sont `internal` (types de premier niveau) ou `private`.

| Énoncé | Fonctions (`src/Bastion.Simulation/Movement/Geometry/`) |
|---|---|
| D-4 : relation statique ternaire par axes séparateurs, sur les normales réelles des deux polygones | `ContactGeometry.Classify` (`ContactGeometry.cs` L27), `Project` (L431) ; `ConvexPolygon.EdgeNormals` |
| D-5′ : T_∩ (contraintes larges), T_o (contraintes strictes), cas s = 0 (glissement) | `ContactGeometry.Translate` (L67) ; `ExactInterval.Closed`, `Open`, `Contains`, `IntersectUnit` (`ExactInterval.cs` L52–L92) |
| D-5′ : T_c = T_∩ ∖ T_o, formes vide, singleton, intervalle et deux points isolés ; lemme T_∩ = adh(T_o) | `ContactTimes.Difference` (`ExactInterval.cs` L200) ; gardes de cohérence dans `Translate` |
| C-4 : τ_o = max(0, α), défini seulement si T_o ∩ [0, 1] ≠ ∅ ; `OverlapAtInfimum` ⟺ 0 ∈ T_o | constructeur de `TranslationContact` (`ContactResults.cs` L28) |
| D-2 : balayage d'une rotation = poses extrêmes et quatre secteurs de coin par huitième | `RotationOverlaps` (L154), `SweepOverlaps` (L237), `RotationAmplitude` (L207), `Pose` (L427) |
| CE-1 : secteur ouvert ; une pièce P d'aire nulle ne donne pas de chevauchement | `SectorOverlaps` (L273), `ClipByHalfPlane` (L446), `TwiceSignedArea` (L470), `DistanceSquaredToOrigin` (L486, qui lève une exception sur une pièce d'aire nulle), `DistanceSquaredToSegment` (L513) |
| P-CE1 : contacts de type (i) (coin sur un sommet à distance R) et (ii) (pied de la perpendiculaire sur une arête) ; cos = o_j·w/R², sin = (o_j × w)/R² ; énumération sur tout I | `RotationContacts` (L179), `InteriorContacts` (L294), `AddCornerCandidates` (L343), `EndAngle` (L413) |
| NV-3 : sans doublon, priorité `CornerOnVertex`, tri par cos décroissant | `Merge` (L375), `SamePoint` (L402), tri dans `InteriorContacts` |
| Préconditions (§6 du mandat) | constructeurs de `ConvexPolygon` (convexité stricte, aire non nulle) et de `Footprint` (demi-dimensions positives) ; `RotationAmplitude` (sens, amplitude de 1 à 4 huitièmes, cap final différent du cap initial) ; `Translate` (déplacement non nul) |
| A8 : rangs des coins | `Footprint.CornerOffsets`, `Frame` (`Footprint.cs` L84) |
| D-1′ : classes 1 à 4 seulement | une rotation qui chevauche renvoie `Overlaps` vrai **sans angle** ; ni θ_o ni ordre des bloqueurs |
| Lemme L, C1, C3 (a)(b), NV-5, D-3 | ce sont des propriétés, pas des fonctions : elles sont vérifiées par les tests (§7) |

**Conception.**
- Le noyau ne dépend que de `Surd`, `Rational`, `Vec`, `Box`, `Direction` et `RotationSense`.
- Il n'appelle ni `Collision` ni `StepGeometry`, ce qui garde à la parité C5 sa valeur de comparaison réelle.
- Il ne dépend pas non plus de `TacticalMap`, `MovementModel` ni `Turns`.
- Les comparaisons passent toutes par `Sign` ou `CompareTo`.
- Les doublons s'éliminent par comparaison exacte, sans ensemble haché ni dictionnaire.
- Les fonctions sont pures, sans cache ni état statique mutable.
- Le seul membre `public` est la redéfinition obligatoire de `ToString()`, présente trois fois. Elle ne change pas la surface publique de l'assembly, puisque les types qui la portent sont `internal`.

## 6. Vérifications exécutées

Commandes lancées à la racine du dépôt, sur la branche du lot. Les sorties complètes ont été conservées hors dépôt ; leurs lignes utiles sont reproduites ici.

### 6.1 Base de référence (avant toute écriture dans `src/` ou `tests/`)

| Commande | Code | Résultat |
|---|---|---|
| `git fetch origin main` ; `git rev-parse origin/main` | 0 | `6b5fb1a25e242908c29406fe6675d5631d9bc00f` |
| `dotnet build` | 0 | `0 Warning(s)`, `0 Error(s)` |
| `dotnet test` | 0 | `Passed!  - Failed: 0, Passed: 65, Skipped: 0, Total: 65` |
| `dotnet format --verify-no-changes` | 0 | aucune sortie |
| `bash scripts/harness/test-hooks.sh` | 0 | `== 75 tests, 0 échec(s) ==` |

### 6.2 Validation finale du coordinateur (état livré)

Exécutée sur le dépôt réel, après la campagne de mutation 4 et la relecture ciblée, les sources du noyau étant revenues à leurs empreintes de référence (`sha256sum -c` : 6 × OK).

| Commande | Code | Résultat |
|---|---|---|
| `git fetch origin main` ; `git rev-parse origin/main HEAD` | 0 | `origin/main` toujours en `6b5fb1a2…`, qui est aussi la base de la branche |
| `dotnet build` | 0 | `0 Warning(s)`, `0 Error(s)` |
| `dotnet build --no-incremental` | 0 | `0 Warning(s)`, `0 Error(s)` (aucun CA1812 : le §12 n'a pas été déclenché) |
| `dotnet test` | 0 | `Passed!  - Failed: 0, Passed: 144, Skipped: 0, Total: 144, Duration: 52 s` |
| `dotnet format --verify-no-changes` | 0 | aucune sortie |
| `bash scripts/harness/test-hooks.sh` | 0 | `== 75 tests, 0 échec(s) ==` |
| chaîne de la CI : `dotnet restore` ; `dotnet build --no-restore --configuration Release` ; `dotnet format --verify-no-changes --no-restore` ; `dotnet test --no-build --configuration Release` | 0 | `0 Warning(s)` ; `Passed: 144 … Duration: 32 s` |
| client Godot : `dotnet restore` puis `dotnet build --no-restore --configuration Release` sur `src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | 0 | `0 Warning(s)`, `0 Error(s)` |
| C4 : `LC_ALL=C.UTF-8 grep -n -i -E "\b(double\|float\|decimal)\b\|Math\.\|MathF\.\|epsilon\|toleran\|toléran"` sur les six fichiers de `src/` et les dix fichiers de tests | 1 | aucune occurrence |
| C13 : motif du §11 C13 sur les cinq fichiers du noyau (hors `InternalsVisibleToTests.cs`) | 1 | aucune occurrence |
| dépendances : `grep -E "TacticalMap\|MovementModel\|Turns\|Collision\|StepGeometry"` sur le noyau, hors commentaires | 1 | aucune occurrence. Seul le commentaire de `Footprint.cs` L6 cite `StepGeometry` pour la convention des coins. |

Bilan : **65 tests au départ, 144 à l'arrivée.** Les 65 tests existants passent sans modification, et 79 tests sont ajoutés.

Le diff après commit (C2) et le contrôle de traçabilité sur la description réelle de la PR sont donnés dans le compte rendu de fin de lot. Ils portent sur le commit qui contient ce rapport.

## 7. Tests et oracles indépendants

### 7.1 Oracles O1 à O7

Les oracles sont dans `ExactOracles.cs`. Ils n'appellent ni le noyau (`ContactGeometry`, `ConvexPolygon`, `Footprint`, `ExactInterval`, `ContactTimes`, types de résultats), ni `Collision`, ni `StepGeometry`. Le producteur des tests l'a vérifié par lecture, et le relecteur par recherche et par lecture. Le mode commun (`Surd`, `Rational`, `Vec`, `Box`) est documenté. Le test `KernelBoundaryTests.CommonMode_SurdSignAndCompareTo_MatchDirectBigIntegerEvaluation` confronte `Surd.Sign` et `Surd.CompareTo` à un calcul direct en `BigInteger` qui encadre √2. Il couvre 3 600 valeurs, 250 quasi-zéros de Pell et 6 561 comparaisons.

| Oracle | Méthode | Usage |
|---|---|---|
| O1 | repère (u, v) = (x + y, x − y) pour les paires diagonales ; pavés alignés comparés coordonnée par coordonnée | cas alignés ou tous deux diagonaux ; lemme L ; C1 |
| O2 | découpage exact de Sutherland–Hodgman : vide → séparés, aire non nulle → chevauchement, sinon contact | tous les cas statiques, dans les deux ordres ; échantillons O4 et O5 ; certificats O6 ; C3 (a) |
| O3 | différence de Minkowski (enveloppe convexe exacte des q_i − k_j) coupée par la droite {t·v} : demi-plans fermés pour T_∩, ouverts pour T_o | toute translation ; C1 ; C3 (b) |
| O4 | appartenance exacte aux bornes, aux milieux et hors des intervalles ; à chaque instant, O2 et `Classify` | tous les cas de translation |
| O5 | échantillons de rotation à u = tan(θ/2) rationnel ; **unilatéral** | toute rotation contrôlée |
| O6 | certificats des angles : cos² + sin² = 1 ; c + R_θ* o_j = w ; w ∈ Q ; \|w − c\|² = R² ; O2 et `Classify` = contact ; **K(θ*) ∩ Q = {w}** (ajouté après MI-2) ; liste attendue exacte, `Kind` compris | toute rotation sans chevauchement |
| O7 | secteurs FERMÉS écrits à neuf, sans reprendre `Collision.DistanceSquaredToOrigin` ; contrôle T_∩(I) ≠ ∅ ⟺ `Overlaps` ∨ `Angles` ≠ ∅ (NV-4) ; témoin de chevauchement à u rationnel, par subdivision jusqu'au niveau 12, dont l'absence provoquerait un arrêt | toute rotation contrôlée ; les 64 témoins de l'énumération « toutes amplitudes » sont trouvés aux niveaux 0, 1 ou 2 |

**Résultat :** **exécuté et réussi**. Aucune divergence entre le noyau et un oracle, ni sur les cas exacts ni sur les énumérations. Aucune condition d'arrêt du §12 n'a été rencontrée. Aucun défaut du noyau n'a été trouvé, et `src/` n'a jamais été corrigé après la production du code.

### 7.2 Cas exacts (C6) et cas dégénérés (C11)

Tous sont exécutés et réussis. Pour chacun, la valeur exacte attendue a été écrite à la main ou recalculée par un oracle, jamais recopiée du noyau ; elle coïncide avec la valeur du noyau et avec celle des oracles cités.

| Cas | Attendu exact | Oracles |
|---|---|---|
| D-4, deux branches | T_∩ = ∅ ; écart sur X de 1500 − 1050√2 | O1, O3, O4 |
| §5.2 | T_∩ = [3/5, 1], T_o = ]3/5, 1], T_c = {3/5}, τ_o = 3/5, `OverlapAtInfimum` faux | O1 à O4 |
| §5.4 (α = 0) | T_∩ = [0, 1], T_o = ]0, 1], T_c = {0}, τ_o = 0, `OverlapAtInfimum` faux | O1, O3, O4 |
| §5.5 | T_∩ = [2/5, 1], T_o = ]2/5, 1], T_c = {2/5} ; trois ensembles seulement, ni « non décidé » ni ensemble (β) | O1, O3, O4 |
| R-1 | contact pur à 29/30 − √2/3 = τ_o ; sommet (750, 800) | O3, O4 |
| deux instants (unités ; mur) | T_c = {1 − 7√2/30, −1 + 6√2/5} ; T_c = {4/15, 11/15} | O1, O3, O4 |
| D-8 a, horaire et antihoraire ; pose θ* ; translation finale | (3/5, 4/5) au coin 0 et (−3/5, 4/5) au coin 3, en (500, 0) ; pour l'antihoraire, coins 1 et 2 ; écart final 200 | O2, O5, O6, O7 |
| D-8 b ; D-8 c ; D-8 d | T_c = [0, 2/5] avec T_o = ∅ ; T_c = {0} ; un seul contact à θ_f = 90°, puis t = 0 | O1 à O7 |
| construction A | aucun angle intérieur ; `EndPose` ; translation avec T_c = [0, 1/15] | O1 à O7 |
| E-19 | `Overlaps` vrai, aucun angle ; témoin u = 4/11 | O5, O7 |
| ℚ insuffisant, dans les deux sens ; antihoraire N → W | (7√2/10, √2/10) et (√2/10, 7√2/10) ; (3/5, −4/5) au coin 1 | O5, O6, O7 |
| séparation par une seule normale de Q (et de K) | séparés ; écart sur D1 de 800 − 300√2 | O2 |
| T1K-70 et T1K-71, analogues | contact ; chevauchement de 1 mm exactement | O1, O2 |
| D-3 ; échange de K et Q | même polygone, même relation ; symétrie | O1, O2, O3 |
| M-15, M-18, M-24 (cas tueurs du mandat) | seule K(NE) chevauche ; liste exacte [`StartPose` (1, 0) ; `CornerOnVertex` (7/25, 24/25) coin 3] ; « séparé » | O2, O5, O6, O7 |
| triangle de MI-1 | `Classify` séparé ; T_∩ = [1/15, 2/3], T_o = ]1/15, 2/3[, T_c = {1/15, 2/3}, τ_o = 1/15 ; `OverlapAtInfimum` faux | O2, O3, O4 |

**C11.** Les treize points du §10.5 sont tous couverts par `DegenerateCaseTests` (16 tests) et `KernelBoundaryTests` :
- s = 0, avec large vrai et strict faux ;
- α = β ;
- bornes exactement en 0 ou en 1, y compris α < 0 = β ;
- α < 0 ;
- Q contenant K ;
- gabarits 1 × 1 et 3000 × 1 ;
- demi-dimensions demi-entières ;
- a = b ;
- frontière de 45° intermédiaire ;
- deux Q touchés au même angle ;
- pied sur un sommet ;
- pied hors de l'arête ;
- Q segment, qui lève une exception.

**C8.** Plusieurs entrées lèvent chacune une exception :
- Q segment ;
- rotation de 225° ;
- vecteur nul ;
- `RotationSense.None`.

E-19 rend `Overlaps` sans angle.

### 7.3 Énumérations

Ces mesures viennent de la campagne 4, en local, sur 4 cœurs, avec les classes exécutées en parallèle. Les durées varient selon la concurrence.

| Énumération | Paramètres | Taille | Résultat |
|---|---|---:|---|
| Lemme L (C7) | W ∈ {2, 4, 1500} ; gabarits 1×1, 3000×1, 2120×2120, 600×800, 1100×1000 ; 8 × 8 caps ; décalages de −3 à 3 | 235 200 paires | 16 contacts, tous entre emprises alignées ; noyau = O1 ou O2 partout |
| C1 (C7) | W ∈ {2, 4, 1500} ; gabarits 1×1, 3000×1, 2120×2120 ; 8 × 8 caps ; décalages de −3 à 3 ; v = (W, 0) | 84 672 translations | aucune intersection en diagonale ; contact en {0} ou {1} pour les emprises alignées ; noyau = O1 ou O3 |
| C3 (a) (C7) | K diagonal × 5 gabarits ; 347 pavés rationnels par W | 20 820 paires | aucun contact sans chevauchement ; noyau = O2 |
| C3 (b) (C7) | 3 gabarits exigés ; quatre directions | 49 968 translations | sans chevauchement, toujours T_∩ ∩ [0, 1] = ∅ ; noyau = O3 |
| contre-test R-1 (C7) | C3 privé de son hypothèse | 1 | la conclusion de C3 (b) est fausse, comme attendu |
| C5 statique, translation et rotation | 6 gabarits × 8 caps × 225 pavés (décalages de −2 à 2), 4 directions, 8 rotations légales | 10 800 + 43 200 + 86 400 | parité totale avec `Collision` (non-régression seulement) |
| NV-5 (C10) | translations : échange, renversement, 8 isométries, 2 homothéties ; rotations : 8 isométries, 2 homothéties, demi-tour opposé ; identité de D-3 | 432 + 768 cas | aucune divergence |
| rotations, toutes amplitudes (C6, C9) | 8 caps × 2 sens × 4 amplitudes × 6 Q | 384 | 64 chevauchements, 112 avec contacts, 208 libres |
| polygones non symétriques (MI-1) | 32 variantes : triangles, dont un à sommets en √2, pentagone et pentagone tourné ; deux sens de parcours ; toutes les permutations circulaires | 1 024 paires + 136 contacts ; 1 024 translations | noyau = O2 (deux ordres), O3 et O4 partout |

**Calibrages de C7**, admis par le mandat (« taille calibrée pour la CI et consignée au rapport ») :
- C1 n'énumère que v = (W, 0). Les trois autres directions s'en déduisent par les rotations de 90°, qui conservent l'énumération, et l'invariance par isométrie est testée par NV-5 (c). Ces trois directions restent **non vérifiées directement**.
- Le lemme L emploie 5 gabarits, dont les trois exigés.
- C3 (b) emploie les trois gabarits exigés.

**C5 n'admet pas de calibrage.** Une première version des tests restreignait les rotations aux décalages de −1 à 1. Le coordinateur l'a relevée comme écart. Elle a été corrigée au domaine complet (−2 à 2), puis toute la campagne de mutation a été relancée.

**Durée.** La suite passe de 65 tests en moins d'une seconde à 144 tests, en 52 s en Debug et 32 s en Release, sur 4 cœurs. La durée sur un exécutant de CI n'est connue que par la CI de la PR.

## 8. Mutation (C12)

### 8.1 Méthode et résultats

La mutation est manuelle (§10.6). Stryker.NET est absent, et son installation relèverait d'AN-5, non demandée. Pour chaque mutant :
1. `git apply` du correctif ;
2. `dotnet build`, pour classer à part un échec de compilation ;
3. `dotnet test --filter "FullyQualifiedName~Bastion.Simulation.Tests.Movement.Geometry"` : on relève le code de sortie et les tests en échec. Le filtre sélectionne 103 tests, dont les 24 cas existants de `GeometryTests`, qui partagent le préfixe ;
4. `git apply -R` ;
5. contrôle `git diff --stat`, puis SHA-256 du fichier muté, comparé à sa référence.

En fin de campagne, `sha256sum -c` des six fichiers de `src/` donne 6 × OK. **Aucun code muté n'est commité.** Les correctifs sont reproduits en annexe B.

**Historique des campagnes**

| Campagne | Mutants | Résultat |
|---|---|---|
| 1 | 31 | 28 tués ; M-14, M-16 et M-16b survivent |
| 2 | 31 | les cas tueurs du mandat (construction A, certificats) ne pouvaient pas tuer M-16 dans ce noyau ; un test a été ajouté (3000 × 1, 135°, région non balayée intérieure au disque) ; 30 tués, seul M-14 survit |
| 3 | 31 | relancée après la correction de C5 ; mêmes verdicts que la campagne 2 |
| 4 | 31 + 10 du relecteur | relancée après les corrections MI-1 et MI-2 |

**Campagne 4 (finale) :** les 41 correctifs compilent et le SHA du fichier muté revient à sa référence après chaque retrait.

| Groupe | Tués | Survivants (tous démontrés équivalents) |
|---|---|---|
| Mandat (M-01 à M-24) | **23 sur 24** | M-14 |
| Complémentaires du producteur des tests (M-01b, M-07b, M-08b, M-14b, M-16b, M-22b, M-23b) | 7 sur 7 | — |
| Relecteur (R-01 à R-10) | 8 sur 10, dont R-05, R-06 et R-07 (MI-1) | R-01, R-02 |

Un mutant n'est compté comme tué que si `dotnet test` rend un code non nul **et** qu'au moins un test est réellement en échec, la compilation ayant réussi. Aucun mutant n'a été compté tué sur un échec de compilation.

**Tableau complet de la campagne 4**

| ID | Lieu | Mutation | Compile | Code de `dotnet test` | Tests en échec (sur 103) | Verdict |
|---|---|---|---|---|---:|---|
| M-01 | `ContactGeometry.cs`:39 | Classify : séparation stricte rendue large (< devient <=) | oui | 1 | 45 | tué |
| M-02 | `ContactGeometry.cs`:44 | Classify : l'égalité des projections compte comme recouvrement (> devient >= dans le test de chevauchement ; le drapeau de contact n'est plus jamais levé) | oui | 1 | 46 | tué |
| M-03 | `ContactGeometry.cs`:128 | Translate : contrainte large α_n ≤ t ≤ β_n rendue stricte (T_∩ ouvert) | oui | 1 | 26 | tué |
| M-04 | `ContactGeometry.cs`:131 | Translate : contrainte stricte α_n < t < β_n rendue large (T_o fermé) | oui | 1 | 19 | tué |
| M-05 | `ContactGeometry.cs`:95 | Translate : pente nulle, test strict identique au test large | oui | 1 | 10 | tué |
| M-06 | `ContactGeometry.cs`:88 | Translate : normales de pente nulle ignorées | oui | 1 | 13 | tué |
| M-07 | `ContactGeometry.cs`:33 | Classify : seules les normales du premier polygone (le mobile) | oui | 1 | 29 | tué |
| M-08 | `ContactGeometry.cs`:33 | Classify : seules les normales du second polygone (Q) | oui | 1 | 24 | tué |
| M-09 | `ContactResults.cs`:40 | TranslationContact : τ_o = α au lieu de max(0, α) | oui | 1 | 9 | tué |
| M-10 | `ContactResults.cs`:41 | TranslationContact : OverlapAtInfimum ⟺ α ≤ 0 | oui | 1 | 3 | tué |
| M-11 | `ExactInterval.cs`:112 | IntersectUnit : une borne β > 1 ramenée à 1 garde son ouverture (]α, 1[ au lieu de ]α, 1]) | oui | 1 | 9 | tué |
| M-12 | `ContactResults.cs`:34 | TranslationContact : T_c remplacé par T_∩ | oui | 1 | 14 | tué |
| M-13 | `ContactGeometry.cs`:290 | SectorOverlaps : < R² devient <= R² | oui | 1 | 19 | tué |
| M-14 | `ContactGeometry.cs`:285 | SectorOverlaps : contrôle d'aire nulle supprimé | oui | 0 | 0 | survivant — **équivalent** (§8.2) |
| M-15 | `ContactGeometry.cs`:248 | SweepOverlaps : pose finale non contrôlée | oui | 1 | 1 | tué |
| M-16 | `ContactGeometry.cs`:306 | InteriorContacts, type (i) : \|q − c\|² = R² remplacé par ≤ R² | oui | 1 | 1 | tué |
| M-17 | `ContactGeometry.cs`:320 | InteriorContacts, type (ii) : test « pied ∈ arête » supprimé | oui | 1 | 1 | tué |
| M-18 | `ContactGeometry.cs`:359 | AddCornerCandidates : sin ≥ 0 (σ·sin ≥ 0) accepté comme intérieur | oui | 1 | 6 | tué |
| M-19 | `ContactGeometry.cs`:359 | AddCornerCandidates : cos ≥ cos θ_f accepté | oui | 1 | 4 | tué |
| M-20 | `ContactGeometry.cs`:358 | AddCornerCandidates : ordre du produit vectoriel inversé | oui | 1 | 17 | tué |
| M-21 | `ContactGeometry.cs`:335 | InteriorContacts : tri par cos croissant | oui | 1 | 11 | tué |
| M-22 | `Footprint.cs`:48 | Footprint : rang des coins modifié (permutation uniforme 0, 3, 2, 1) | oui | 1 | 24 | tué |
| M-23 | `ConvexPolygon.cs`:24 | ConvexPolygon : précondition « au moins trois sommets » supprimée | oui | 1 | 2 | tué |
| M-24 | `ContactGeometry.cs`:33 | Classify : axes figés {X, Y, D1, D2} | oui | 1 | 3 | tué |
| M-01b | `ContactGeometry.cs`:90 | Translate : séparation stricte rendue large sur les normales de pente nulle | oui | 1 | 9 | tué |
| M-07b | `ContactGeometry.cs`:81 | Translate : seules les normales du mobile | oui | 1 | 7 | tué |
| M-08b | `ContactGeometry.cs`:81 | Translate : seules les normales de Q | oui | 1 | 8 | tué |
| M-14b | `ContactGeometry.cs`:285 | SectorOverlaps : contrôle du nombre de sommets ET de l'aire supprimés | oui | 1 | 23 | tué |
| M-16b | `ContactGeometry.cs`:327 | InteriorContacts, type (ii) : dist² = R² remplacé par ≤ R² | oui | 1 | 1 | tué |
| M-22b | `Footprint.cs`:53 | Footprint : rang des coins décalé aux seuls caps diagonaux | oui | 1 | 9 | tué |
| M-23b | `ConvexPolygon.cs`:49 | ConvexPolygon : rejet des sommets alignés (aire nulle) supprimé | oui | 1 | 2 | tué |
| R-01 | `ContactGeometry.cs`:248 | (relecteur) SweepOverlaps : poses intermédiaires non contrôlées (seule la pose finale l'est) | oui | 0 | 0 | survivant — **équivalent** (§8.2) |
| R-02 | `ContactGeometry.cs`:275 | (relecteur) SectorOverlaps : échange des rayons supprimé | oui | 0 | 0 | survivant — **équivalent** (§8.2) |
| R-03 | `ContactGeometry.cs`:391 | (relecteur) Merge : priorité donnée à CornerOnEdge | oui | 1 | 1 | tué |
| R-04 | `ExactInterval.cs`:101 | (relecteur) IntersectUnit : lower.Sign <= 0 | oui | 1 | 3 | tué |
| R-05 | `ContactGeometry.cs`:33 | (relecteur) Classify : première normale du second polygone ignorée | oui | 1 | 3 | tué |
| R-06 | `ContactGeometry.cs`:81 | (relecteur) Translate : première normale de Q ignorée | oui | 1 | 2 | tué |
| R-07 | `ContactGeometry.cs`:81 | (relecteur) Translate : première normale du mobile ignorée | oui | 1 | 2 | tué |
| R-08 | `ContactGeometry.cs`:284 | (relecteur) SectorOverlaps : second découpage (rayon to) supprimé | oui | 1 | 4 | tué |
| R-09 | `ContactGeometry.cs`:191 | (relecteur) RotationContacts : contact à la pose initiale jamais rendu | oui | 1 | 6 | tué |
| R-10 | `ContactGeometry.cs`:306 | (relecteur) InteriorContacts : type (i) désactivé | oui | 1 | 9 | tué |

### 8.2 Mutants équivalents : démonstrations

Les trois démonstrations suivantes sont reproduites du rapport du producteur des tests, qui ne sera pas versionné, avec l'indication de qui les a écrites et relues. Elles valent au niveau de l'API : un mutant équivalent ne pourrait être tué que par un appel direct, par réflexion, d'une fonction privée avec des entrées inatteignables. Le mandat déconseille cette voie, qui n'a pas été prise. Dans les textes reproduits, « je » et « mon avis » désignent le producteur des tests.

#### M-14 : contrôle d'aire nulle supprimé dans `SectorOverlaps`

Démonstration écrite par le producteur des tests, **relue et confirmée par le relecteur indépendant**. Celui-ci y ajoute un complément sur les pièces segment ou point, et une recherche bornée sur 440 960 rotations, sans aucune exception sous M-14.

**Mutation.** `ContactGeometry.cs` L285 : `if (clipped.Count < 3 || TwiceSignedArea(clipped).Sign == 0)` devient
`if (clipped.Count < 3)`. Sous le mutant, un morceau d'aire nulle à au moins trois points atteindrait
`DistanceSquaredToOrigin`, qui lève alors `InvalidOperationException` (garde ajoutée par le producteur) ; le
mutant serait donc tué par n'importe quel test qui produirait un tel morceau. La campagne montre qu'aucun test
n'en produit ; la démonstration suivante montre qu'aucune entrée de l'API ne peut en produire.

**Énoncé.** Pour tout appel de `SectorOverlaps` atteignable depuis `RotationOverlaps` ou `RotationContacts`,
`clipped.Count ≥ 3` implique `TwiceSignedArea(clipped) ≠ 0`. La condition supprimée est donc redondante et le
mutant est équivalent au niveau de l'API (il ne pourrait être tué que par un test unitaire direct de la fonction
privée `SectorOverlaps` avec des entrées inatteignables, ce que je n'ai pas fait : la réflexion sur un membre
privé est la voie déconseillée par le mandat).

**Démonstration.**
1. *c ∉ Q.* `SectorOverlaps` n'est appelée que dans `SweepOverlaps`, après que la pose `from` du huitième a été
   classée non chevauchante (pose initiale avant la boucle, ou pose `to` de l'itération précédente). Or c ∈ int K
   pour toute pose ; si c ∈ Q, Q étant convexe d'intérieur non vide, int Q est dense dans Q, donc un voisinage de
   c contenu dans int K contient des points de int Q : chevauchement, contradiction.
2. *Découpage d'un polygone strictement convexe par un demi-plan fermé H = {s ≥ 0} de droite L.* Les sommets de
   Q sont distincts, sans trois alignés (précondition de `ConvexPolygon`). (a) Si un sommet a s > 0 et un autre
   s < 0, L traverse int Q ; la sortie décrit exactement Q ∩ H, qui contient un voisinage d'un sommet strictement
   intérieur à H : aire non nulle. (b) Si aucun sommet n'a s > 0, aucun point de croisement n'est ajouté (il
   faut un changement de signe strict) et seuls les sommets sur L (au plus 2) sont gardés. (c) Si aucun n'a
   s < 0, la sortie est Q. Donc : aire non nulle, ou au plus deux points, tous sur L.
3. *Premier découpage* (L1, rayon `from`) : sortie P1 d'aire non nulle, ou au plus deux points de L1.
4. *Second découpage* (L2, rayon `to`), L1 ∩ L2 = {c}.
   - Si P1 a au plus deux points a, b sur L1 : la liste [a, b] ne produit un troisième point que si a et b sont
     strictement de part et d'autre de L2 ; le croisement est alors L1 ∩ L2 = c, et c ∈ [a, b] ⊂ Q, ce qui
     contredit 1. Sinon la sortie a au plus deux points.
   - Si P1 est d'aire non nulle : P1 est convexe et ses sommets sont des sommets de Q ou des croisements sur L1
     distincts de c ; il a donc au plus deux sommets sur L2 (deux sommets de Q au plus, puisque Q n'en a pas trois
     alignés, et aucun croisement de L1 sur L2 puisque ce serait c). Le raisonnement de 2 (a)–(c) s'applique : aire
     non nulle, ou au plus deux points.
5. Conclusion : `clipped.Count ≥ 3` ⇒ aire non nulle, pour toute entrée atteignable. ∎

#### R-02 : échange des rayons supprimé dans `SectorOverlaps`

Démonstration écrite par le relecteur indépendant, **refaite et confirmée par le producteur des tests**.

**Mutation.** `ContactGeometry.cs` L275–278 : l'échange `(from, to) = (to, from)` quand `from × to < 0`
(rotation antihoraire) est supprimé.

**Démonstration du relecteur (résumée).** Sans l'échange, le coin angulaire calculé est
W′ = {p : from × p ≥ 0, p × to ≥ 0} avec from × to < 0. On a W′ = −W, où W est le coin angulaire correct
{p : to × p ≥ 0, p × from ≥ 0}. Or −W est exactement le coin angulaire du coin opposé j + 2, puisque
o_{j+2} = −o_j à tout cap, avec le même rayon R. L'ensemble des quatre secteurs testés à chaque huitième est donc
le même, permuté ; la disjonction qui décide le chevauchement est inchangée, pour toute entrée.

**Mon avis : juste.** Je l'ai refaite : si p ∈ W′, alors to × (−p) = p × to ≥ 0 et (−p) × from = from × p ≥ 0,
donc −p ∈ W ; la réciproque est symétrique. W′ est bien le coin de 45° opposé, non le coin rentrant de 315°.
Les offsets du noyau vérifient o_0 = −o_2 et o_1 = −o_3 (`Footprint.cs` L48–51). Le reste de `SectorOverlaps`
(découpage, aire signée, distance) ne dépend pas du sens de parcours. Constat empirique : R-02 survit à la
campagne 4 (voir le tableau).

#### R-01 : poses intermédiaires non contrôlées dans `SweepOverlaps`

Le relecteur a donné le premier argument. Le producteur des tests l'a relu de façon critique, puis l'a remplacé par la démonstration directe ci-dessous. Le relecteur indépendant a ensuite **relu et confirmé** cette démonstration, au §8.5 de sa relecture. Il note qu'elle établit l'identité D-2 étendue à plusieurs huitièmes, ce qui rend redondants les contrôles des poses intermédiaires.

**Mutation.** `ContactGeometry.cs` L248 : `if (step == eighths && Classify(to…) == Overlap)`. Seule la pose
finale reste contrôlée ; les poses des frontières intermédiaires de huitième (θ_m = m × 45°, 0 < m < k) ne le
sont plus. Les secteurs de tous les huitièmes et la pose initiale restent contrôlés. Contrairement à M-15 (pose
finale non contrôlée, tué), R-01 ne concerne que k ≥ 2.

**Recherche d'un contre-exemple atteignable.** Il en faudrait un où une pose intermédiaire K(θ_m) chevauche Q
sans que K(0), K(θ_f) ni aucun secteur ouvert ne le chevauche. J'ai cherché par l'argument suivant, plus
direct que celui du relecteur, et je n'en ai trouvé aucun : il ne peut pas en exister.

*Inclusion fermée.* Soit p ∈ K(θ_m), à distance ρ de c et d'argument ψ. Pour un angle θ, p ∈ K(θ) ⟺ ψ − θ ∈ A_ρ,
où A_ρ est l'ensemble des directions de K(0) à la distance ρ. Notons a ≥ b les demi-dimensions (quitte à les
échanger) et ±γ, π ± γ les directions des coins (tan γ = b/a).
- Si ρ ≤ b, A_ρ est le cercle entier : p ∈ K(0).
- Si b < ρ ≤ a, A_ρ est fait de deux arcs |sin φ| ≤ b/ρ ; chacun contient deux directions de coin
  (sin γ = b/R ≤ b/ρ).
- Si a < ρ ≤ R, A_ρ est fait de quatre arcs [arccos(a/ρ), arcsin(b/ρ)] et leurs symétriques ; chacun contient une
  direction de coin (cos γ = a/R ≤ a/ρ et sin γ = b/R ≤ b/ρ).
- Si ρ > R, p ∉ K(θ_m).

Soit J la composante connexe de A_ρ qui contient ψ − θ_m. Elle contient une direction de coin φ_j.
- Si φ_j appartient à l'arc parcouru [ψ − θ_f, ψ] (pour σ = +1 ; symétrique sinon), il existe θ ∈ I tel que le
  coin j passe par p : p est dans le secteur fermé du coin j, sur le huitième qui contient θ.
- Sinon, le chemin de ψ − θ_m à φ_j dans J sort de cet arc par une extrémité, qui est donc dans A_ρ : p ∈ K(0)
  ou p ∈ K(θ_f).

Donc K(θ_m) ⊆ K(0) ∪ K(θ_f) ∪ ⋃ secteurs fermés.

*Intérieurs.* Si U = int K(θ_m) ∩ int Q ≠ ∅, l'ouvert U est contenu dans une réunion finie de fermés ; l'un
d'eux, F, vérifie int F ∩ U ≠ ∅ (Baire, cas fini). Alors int F ∩ int Q ≠ ∅, et le noyau le détecte par
`Classify` (F = K(0) ou K(θ_f), toujours contrôlées sous R-01) ou par `SectorOverlaps` (version ouverte de CE-1,
F = secteur). `RotationOverlaps` est donc inchangé.

`RotationContacts` ne lit les poses intermédiaires que par ce booléen ; ses angles intérieurs, frontières de 45°
comprises, viennent des types (i) et (ii), indépendants de ce contrôle. Il est donc inchangé lui aussi.

**Avis : R-01 est équivalent au niveau de l'API.** L'argument du relecteur est juste sur le fond, mais elliptique
sur le cas b < ρ ≤ a (« en au plus deux huitièmes »). La version ci-dessus, par connexité de la composante J, le
remplace sans dépendre du nombre de huitièmes. Elle repose sur les mêmes outils que D-2 (identité d'union,
arguments de cercle) et sur la correction de CE-1 dans le noyau, que les oracles O5 et O7 confrontent. Statut :
démonstration écrite par moi, non relue par un tiers au moment où je l'écrivais. *(Note du coordinateur : elle a été relue depuis et confirmée par le relecteur indépendant, au §8.5 de sa relecture.)* Confirmation empirique : R-01 survit à la campagne 4,
dont les 86 400 rotations de C5 et les 768 + 384 rotations des énumérations NV-5 et toutes amplitudes, qui
confrontent `RotationOverlaps` à la composition de `Collision` (poses intermédiaires comprises) et aux témoins O7.

## 9. Relecture indépendante

**Rapport :** `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08-RELECTURE.md`, versionné tel que remis par le relecteur, sans aucune modification (SHA-256 `711359df032d4db64a6e04855abd8be253233da8f7e5d2b27aaf6bc6af931125`).
- Ses §1 à §7 donnent la première relecture.
- Son §8 donne la relecture ciblée des corrections.

**Relecteur :** agent distinct du producteur du code et du producteur des tests, qui n'a écrit aucune ligne du lot. Il a travaillé en lecture seule sur le dépôt et a tout exécuté dans des copies hors dépôt. Il a contrôlé les empreintes du dépôt réel au début et à la fin de chaque relecture : 18 × OK les deux fois. Il ne s'est pas accordé la validation finale.

**Première relecture : favorable sous réserves.**
- Aucun constat bloquant ni majeur, et aucun défaut du noyau, y compris sur un domaine élargi par ses propres sondes : 700 rotations, 1 800 translations et 1 800 paires statiques de polygones quelconques.
- Indépendance des oracles confirmée.
- Valeurs de C6 confirmées.
- Équivalence de M-14 confirmée.
- Le contrôle `check-simulation-trace.sh` a été rejoué dans sa copie avec la ligne prévue, contre `origin/main` : code 0. Les témoins rendent 1 :
  - une ligne `MEC-0005` ;
  - une description sans déclaration ;
  - une déclaration en puce.
- Le client Godot ne voit pas le noyau : erreur CS0122.

**Traitement des constats**

| Constat | Gravité | Traitement | État |
|---|---|---|---|
| MI-1 : aucun polygone non centralement symétrique en statique ni en translation ; R-05, R-06 et R-07 survivaient | mineur | tests ajoutés par le producteur des tests : cas du triangle, puis deux énumérations de 32 variantes ; campagne 4 complète | **corrigé**, vérifié par le relecteur (§8.4) : R-05, R-06 et R-07 tués |
| MI-2 : le point unique de P-CE1 (a) n'était pas affirmé | mineur | assertion K(θ*) ∩ Q = {w} dans `CertifyInterior` | **corrigé**, vérifié par le relecteur (§8.3) : l'assertion est atteinte par 16 tests et elle discrimine |
| OB-1 : portée d'`InternalsVisibleTo` | observation | consignée au §11 | traité |
| OB-2 : qualification TECHNIQUE | observation | jugée exacte au regard du code ; §2.1 | traité |
| OB-3 : la complétude de la liste O6 repose sur la même théorie P-CE1 | observation | limite consignée au §12 | accepté |
| OB-4 : trois gardes défensives inatteignables | observation | ce sont des assertions d'invariants, non des réponses « non décidé » ; §12 | accepté |
| OB-5 : durée de la suite | observation | §7.3 et §12 | accepté ; point à décider au §13 |
| OB-6 : calibrages de C7 | observation | §7.3 | traité |
| OB-7 : la ligne du README renvoie à un rapport encore absent ; provenance « hors des trois catégories » | observation | le rapport est ajouté dans le même commit que la ligne ; la provenance est déclarée telle quelle | traité |
| OB-8 : le commentaire de `Footprint.cs` L6 cite des numéros de ligne de `StepGeometry` | observation | sans effet ; aucune retouche du code après relecture | accepté |
| OB-9 : la convention des coins est dupliquée, comme l'isolation l'exige | observation | une divergence future serait détectée par C5 et par le test des rangs | accepté |
| §8 : les contacts statiques entre polygones non symétriques ne sont que de type sommet/sommet | observation | les contacts sommet/arête et arête/arête sont contrôlés aux bornes des translations ; §12 | accepté |

**Relecture ciblée (§8) : avis actualisé, favorable sous réserves.**
- MI-1 et MI-2 sont corrigés.
- La démonstration de R-01 par le producteur des tests est juste.
- R-01 et R-02 sont équivalents.
- Aucun nouveau constat bloquant, majeur ou mineur.
- Il ne reste que deux réserves de procédure :
  - C14 : ce rapport ;
  - C1 : la CI de la PR brouillon, dont l'état réel est donné dans le compte rendu de fin de lot, puisqu'il porte sur le commit qui contient ce rapport.

## 10. Matrice des critères d'acceptation

| Critère | Preuve | État |
|---|---|---|
| C1 — Commandes | `git fetch origin main` au démarrage et à la validation ; les quatre commandes rendent 0 en local (§6.2), en Debug et en Release, client Godot compris | **exécuté et réussi en local**. La CI de la PR est donnée dans le compte rendu de fin de lot. |
| C2 — Diff | §4 : 19 fichiers ajoutés, tous de la liste autorisée, plus la seule ligne du README ; le relecteur le vérifie sur un commit de sa copie (V5, V6) | exécuté et réussi. Le `git diff --name-status origin/main...HEAD` du commit réel figure dans le compte rendu. |
| C3 — Visibilité | les 11 types ajoutés sont `internal` (test `C3_AddedTypesAreInternal_…`, relecteur V9) ; aucun fichier existant n'est modifié ; client Godot : CS0122 (V18) | exécuté et réussi |
| C4 — Exactitude | grep vide (code 1) sur `src/` et sur les tests ; `Surd.cs` et `Rational.cs` inchangés ; classes 1 à 4 seulement | exécuté et réussi |
| C5 — Parité, non-régression | domaine complet du mandat : 10 800 cas statiques, 43 200 translations, 86 400 rotations ; parité totale | exécuté et réussi. Ce n'est pas une preuve indépendante. |
| C6 — Cas exacts | §7.2 : toutes les valeurs du §1.14 et de la contre-expertise ; échange de K et Q ; D-3 | exécuté et réussi |
| C7 — Lemme de réseau | §7.3 : lemme L, C1, C3 (a)(b), contre-test R-1 ; aucun échec, donc aucun arrêt | exécuté et réussi, avec les calibrages consignés |
| C8 — Pas de « non décidé » | E-19 rend `Overlaps` sans angle ; quatre entrées invalides lèvent chacune une exception ; énumérations de sortie fermées | exécuté et réussi |
| C9 — Oracles indépendants (O1 à O7) | §7.1 ; test du mode commun | exécuté et réussi. Limite OB-3 au §12. |
| C10 — Métamorphisme | NV-5 (a) à (e) dans leurs énoncés corrigés, plus D-3, sur 432 et 768 cas | exécuté et réussi |
| C11 — Cas dégénérés | les 13 points du §10.5 | exécuté et réussi |
| C12 — Mutation | 23 mutants du mandat tués sur 24 ; M-14 équivalent, démontré et relu ; complémentaires : 7 sur 7 ; relecteur : 8 sur 10, R-01 et R-02 équivalents, démontrés et relus ; tableau complet et correctifs en annexe B | exécuté et réussi |
| C13 — Indépendance vis-à-vis du gameplay | grep vide (code 1) ; aucune dépendance à `TacticalMap`, `MovementModel` ni `Turns` | exécuté et réussi |
| C14 — Rapport, traçabilité, relecture | ce rapport ; rapport du relecteur ; ligne TECHNIQUE acceptée par le contrôle de la CI dans la copie du relecteur | exécuté et réussi. Le contrôle sur la description réelle de la PR figure dans le compte rendu. |

## 11. `InternalsVisibleTo` : portée et constats historiques devenus caducs

**Portée.**
- L'attribut (`src/Bastion.Simulation/InternalsVisibleToTests.cs`, option A, G-3) nomme l'assembly `Bastion.Simulation.Tests` **sans clé publique**.
- `Bastion.Simulation` n'étant pas signée, l'amitié vaut pour toute assembly de ce nom. Aucun autre projet du dépôt ne le porte.
- Le client Godot (assembly `Bastion.Client.Godot`) ne voit pas le noyau : la sonde du relecteur échoue en CS0122.
- L'effet réel est architectural, et non de sécurité : les tests voient désormais **tous** les types internes de la simulation, et pas seulement le noyau. C5 et le test du mode commun ont besoin de `Collision`, `Surd`, `Rational`, `Vec` et `Box`.

**Constats historiques devenus caducs.** Plusieurs rapports antérieurs constataient l'absence d'`InternalsVisibleTo` :
- `docs/reviews/LOT-1D-PROTOTYPE-GODOT-RELECTURE.md` L53 : « Aucun `InternalsVisibleTo` dans `src/` ni `tests/` » ;
- `docs/reviews/LOT-1F-SCENARIOS-MOUVEMENT-RELECTURE.md` L53 et L257 ;
- `docs/reviews/LOT-1F-SCENARIOS-MOUVEMENT.md` L405.

Ces constats étaient exacts à leur date, mais ce lot les rend caducs sur ce point. Leur conclusion reste vraie : le client Godot n'utilise que les API publiques du moteur, puisque l'amitié ne vise que l'assembly de tests. Ces rapports datés ne sont pas modifiés.

## 12. Limites, incertitudes résiduelles et points non vérifiés

- **Énoncés mathématiques.** D-2, CE-1, P-CE1, D-5′, le lemme L et C3 ont été démontrés et relus pendant la consolidation (CE, RA, validation B). Ce lot les confronte à des cas finis, ce qui ne constitue pas une preuve. Ils n'ont pas été redémontrés intégralement ici. Le relecteur n'a pas lu la validation B ; il s'est fié à la consolidation v2 et au mandat.
- **Complétude des contacts en rotation (OB-3).** La liste attendue de O6 est une seconde implémentation, indépendante, de la même énumération P-CE1. Une erreur de P-CE1 lui-même, par exemple un contact d'un type non prévu, ne serait détectée que faiblement : O5 tombe rarement sur un angle irrationnel, et O7 ne contrôle que la non-vacuité.
- **Calibrages de C7.** C1 n'est énuméré que pour v = (W, 0). Les trois autres directions ne sont couvertes que par un argument de symétrie : **non vérifié directement**.
- **Démonstrations d'équivalence** (M-14, R-01, R-02). Chacune a été écrite par un agent et relue par un autre. Elles n'ont été relues ni par un troisième agent ni par le propriétaire.
- **Gardes défensives.** Trois `InvalidOperationException` ne se déclencheraient qu'en cas de contradiction avec NV-1, P-CE1 (a) ou CE-1. Aucune exécution ne les a déclenchées : elles sont **inatteignables par l'API**, d'après le code et les campagnes.
- **Polygones non symétriques au repos.** Leurs seuls contacts statiques énumérés sont de type sommet/sommet. Les contacts sommet/arête et arête/arête de ces polygones sont contrôlés aux bornes des translations.
- **Durée de la suite.** Sur 4 cœurs : 52 s en Debug et 32 s en Release dans le dépôt ; 1 min 20 s en Debug dans une copie neuve du relecteur. Avant le lot, elle prenait moins d'une seconde. La durée sur l'exécutant de la CI est celle de la PR.
- **Effet d'`InternalsVisibleTo` sur l'assembly de référence** (recompilations éventuelles du client) : **non mesuré**.
- **Incohérences rédactionnelles du mandat.** Les onze points du §3 ne sont pas corrigés dans le fichier versionné, qui reste un extrait mécanique. La lecture retenue pour chacun est indiquée au §3.
- **Outil de mutation.** Stryker.NET n'a pas été utilisé, puisqu'il aurait fallu AN-5. La mutation manuelle ne couvre que les 41 mutants listés.

## 13. Points à décider par le propriétaire

1. **Fusion de la PR brouillon** : elle n'est pas autorisée et reste votre décision.
2. **Calibrage de C1**, réduit à la seule direction v = (W, 0). Il est admis par le mandat ; une énumération des quatre directions est possible, au prix d'environ une minute de plus (estimation, non mesurée).
3. **Durée de la suite**, d'environ 30 à 80 s selon la configuration. Les leviers sont la parité C5 en rotation, C3 (b) et C1, mais toute réduction devrait être consignée, et C5 n'admet pas de calibrage.
4. **Incohérences rédactionnelles du mandat.** Faut-il en publier une version 1.1 corrigée, sous un nouveau nom ? C'est facultatif, puisqu'aucune n'a de portée sur le fond.
5. **Intégration future du noyau dans le moteur.** Elle n'est pas couverte par la dérogation G-2, limitée à ce lot, et relèvera d'une fiche et d'une décision propres. Les arbitrages ouverts recensés par la consolidation n'ont pas été pris :
   - PA1-21 / O-4 ;
   - PA1-48 / RI-10 ;
   - persistance de R1 ;
   - contact à un instant unique ;
   - S12 et connaissances initiales ;
   - CT-08 L88 ;
   - H3 et H4.

   Aucun ne bloque le noyau ; tous concernent l'intégration.

Conformément à l'autorisation, **le lot suivant n'est pas engagé.**

## 14. Pièces conservées hors dépôt

Certaines pièces ne sont pas versionnées : le rapport détaillé du producteur des tests, les journaux de chaque mutant pour les quatre campagnes, les sorties complètes des commandes et les sondes jetables du relecteur. Elles restent dans le répertoire de travail de la session, qui est éphémère.

Leur contenu probant est reproduit ici :
- les commandes, leurs codes de sortie et leurs lignes de résultat ;
- le tableau des mutants et leurs correctifs ;
- les démonstrations d'équivalence ;
- les valeurs exactes.

## Annexe A — Message du propriétaire, mot pour mot

Message du 2026-11-30T16:24:17.393Z (horodatage du journal de session), extrait mécaniquement du journal et reproduit sans modification (SHA-256 du texte : `50108f9bf59ab53c507c0df5887ed18c0a4f1369290e13da01eb9f11b3cb4bb3`).

```text
BASTION — Autorisation conditionnelle du lot 1 — Noyau géométrique exact
1. Décisions du propriétaire
Je valide les actes de gouvernance suivants :

* G-1 : autorisation du mandat du lot 1, y compris son écriture dans `docs/mandates/`.
* G-2 : qualification `TECHNIQUE` de la traçabilité, avec dérogation explicite et limitée à ce seul lot concernant l'exigence de fiche de LOT-1L/02 L135.
* G-3 : option A, ajout de `InternalsVisibleTo("Bastion.Simulation.Tests")`.
* G-4 : autorisation de créer une branche dédiée, de commiter, de pousser et d'ouvrir une PR en brouillon.

Aucune fusion n'est autorisée.
Aucune nouvelle règle fonctionnelle n'est adoptée.
2. Phase préalable obligatoire : correction du mandat
Faire intégrer par le producteur les corrections localisées du validateur, telles qu'elles figurent dans son rapport de validation :

* AC-1 : incompatibilité entre C13 et `InternalsVisibleTo` ;
* AC-2 : contradiction concernant `docs/mandates/` ;
* reformulation de NV-5 ;
* suppression de l'option B ;
* correction des mutants M-14, M-15, M-18 et M-24 ;
* ajout de l'oracle O7 ;
* actualisation de la matrice des preuves après validation.

Le coordinateur doit vérifier que seules les corrections autorisées ont été apportées et qu'aucune règle fonctionnelle n'a été modifiée.
Vérifier également la formulation de D-5′ concernant l'infimum de l'intervalle de chevauchement : elle doit prendre en compte le cas où un chevauchement existe dès l'instant initial.
Ne pas relancer une étude générale de faisabilité.
Si une contradiction substantielle subsiste, arrêter le travail et la soumettre au propriétaire.
3. Autorisation d'implémentation
Une fois les corrections intégrées et vérifiées, le lot 1 peut être lancé sans nouvelle demande d'autorisation, dans les limites du mandat consolidé.
Appliquer strictement le harnais, les skills et la gouvernance du dépôt.
Le noyau doit rester indépendant des règles de jeu et manipuler exclusivement des données et opérations géométriques.
Ne pas étendre `Surd`, introduire de tolérance numérique, modifier les contrats publics existants ou anticiper les arbitrages fonctionnels reportés.
4. Traçabilité
Consigner explicitement la qualification TECHNIQUE et la dérogation G-2.
Ne pas modifier les scripts de traçabilité, le harnais ou les workflows CI pour faire accepter artificiellement le lot.
Ne pas rattacher les modifications à une décision fonctionnelle non adoptée.
MEC-0005 conserve ses statuts :

* `MODIFICATION-PROPOSEE` ;
* décision `reportée` ;
* état `non commencé`.

5. Production et contrôle
Organiser les travaux avec des responsabilités distinctes :

* production du code ;
* production et vérification des tests ;
* revue indépendante ;
* validation finale par le coordinateur.

Appliquer les critères d'acceptation corrigés du mandat.
Exécuter réellement les compilations, les tests, les contrôles de formatage, les tests du harnais et les mutations manuelles prévues.
Les mutants équivalents doivent être justifiés. Aucun résultat de mutation ne doit être artificiellement comptabilisé comme réussi.
Les tests de parité avec le code existant ne remplacent pas les oracles indépendants.
Toute anomalie doit être corrigée dans le périmètre autorisé ou remontée au propriétaire si elle exige un nouvel arbitrage.
6. Publication
Après satisfaction des critères d'acceptation :

* vérifier le diff complet ;
* vérifier l'absence de changement hors périmètre ;
* vérifier les résultats de la revue indépendante ;
* commiter sur la seule branche dédiée ;
* pousser cette branche ;
* ouvrir une PR en brouillon ;
* vérifier les résultats effectifs de la CI.

Ne pas fusionner la PR.
7. Rapport final
Fournir :

* référence Git de départ ;
* référence Git finale ;
* liste exhaustive des fichiers modifiés et ajoutés ;
* résultats des compilations et tests ;
* résultats des oracles indépendants ;
* résultats des mutations ;
* matrice des critères d'acceptation ;
* rapport de revue indépendante ;
* résultats de la CI ;
* URL de la PR brouillon ;
* anomalies et incertitudes résiduelles.

Ne pas engager le lot suivant.
Arrêter les travaux après publication du rapport et de la PR brouillon.
```

## Annexe B — Correctifs des mutants (texte intégral)

Conformément au §10.6 du mandat, aucun code muté n'est commité et les correctifs sont reproduits ici. Ils s'appliquent à la racine du dépôt par `git apply` sur l'état livré et se retirent par `git apply -R`. Les lignes de contexte vides y sont écrites sans l'espace initial, pour ne pas laisser d'espace en fin de ligne dans ce rapport ; `git apply` les accepte sous cette forme, ce qui a été vérifié pour les 41 correctifs. Les correctifs R-01 à R-10 sont ceux du relecteur, copiés sans modification.

### M-01

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -36,7 +36,7 @@
             (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
             int firstBeforeSecond = firstMax.CompareTo(secondMin);
             int secondBeforeFirst = secondMax.CompareTo(firstMin);
-            if (firstBeforeSecond < 0 || secondBeforeFirst < 0)
+            if (firstBeforeSecond <= 0 || secondBeforeFirst <= 0)
             {
                 return StaticRelation.Separated;
             }
```

### M-02

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -41,7 +41,7 @@
                 return StaticRelation.Separated;
             }

-            if (firstBeforeSecond == 0 || secondBeforeFirst == 0)
+            if (firstBeforeSecond < 0 || secondBeforeFirst < 0)
             {
                 touching = true;
             }
```

### M-03

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -125,8 +125,8 @@
         }

         int order = alpha.CompareTo(beta);
-        ExactInterval intersectionOnLine = closedOnFlatNormals && order <= 0
-            ? ExactInterval.Closed(alpha, beta)
+        ExactInterval intersectionOnLine = closedOnFlatNormals && order < 0
+            ? ExactInterval.Open(alpha, beta)
             : ExactInterval.Empty;
         ExactInterval overlapOnLine = openOnFlatNormals && order < 0
             ? ExactInterval.Open(alpha, beta)
```

### M-04

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -128,8 +128,8 @@
         ExactInterval intersectionOnLine = closedOnFlatNormals && order <= 0
             ? ExactInterval.Closed(alpha, beta)
             : ExactInterval.Empty;
-        ExactInterval overlapOnLine = openOnFlatNormals && order < 0
-            ? ExactInterval.Open(alpha, beta)
+        ExactInterval overlapOnLine = openOnFlatNormals && order <= 0
+            ? ExactInterval.Closed(alpha, beta)
             : ExactInterval.Empty;
         return new TranslationContact(intersectionOnLine, overlapOnLine);
     }
```

### M-05

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -92,7 +92,7 @@
                     closedOnFlatNormals = false;
                 }

-                if (lowSide >= 0 || highSide <= 0)
+                if (lowSide > 0 || highSide < 0)
                 {
                     openOnFlatNormals = false;
                 }
```

### M-06

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -85,18 +85,6 @@
             Surd slope = displacement.Dot(normal);
             if (slope.Sign == 0)
             {
-                int lowSide = movingMin.CompareTo(fixedMax);
-                int highSide = movingMax.CompareTo(fixedMin);
-                if (lowSide > 0 || highSide < 0)
-                {
-                    closedOnFlatNormals = false;
-                }
-
-                if (lowSide >= 0 || highSide <= 0)
-                {
-                    openOnFlatNormals = false;
-                }
-
                 continue;
             }

```

### M-07

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -30,7 +30,7 @@
         ArgumentNullException.ThrowIfNull(second);

         bool touching = false;
-        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals))
+        foreach (Vec normal in first.EdgeNormals)
         {
             (Surd firstMin, Surd firstMax) = Project(first.Vertices, normal);
             (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
```

### M-08

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -30,7 +30,7 @@
         ArgumentNullException.ThrowIfNull(second);

         bool touching = false;
-        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals))
+        foreach (Vec normal in second.EdgeNormals)
         {
             (Surd firstMin, Surd firstMax) = Project(first.Vertices, normal);
             (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
```

### M-09

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
@@ -37,7 +37,7 @@
         {
             // T_o = ]α, β[ sur ℝ. C-4 : τ_o = inf(T_o ∩ [0, 1]) = max(0, α) ; 0 ∈ T_o si et seulement si α < 0.
             Surd alpha = overlapOnLine.Lower;
-            OverlapInfimum = Surd.Max(Surd.Zero, alpha);
+            OverlapInfimum = alpha;
             OverlapAtInfimum = alpha.Sign < 0;
         }
     }
```

### M-10

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
@@ -38,7 +38,7 @@
             // T_o = ]α, β[ sur ℝ. C-4 : τ_o = inf(T_o ∩ [0, 1]) = max(0, α) ; 0 ∈ T_o si et seulement si α < 0.
             Surd alpha = overlapOnLine.Lower;
             OverlapInfimum = Surd.Max(Surd.Zero, alpha);
-            OverlapAtInfimum = alpha.Sign < 0;
+            OverlapAtInfimum = alpha.Sign <= 0;
         }
     }

```

### M-11

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs
@@ -110,7 +110,7 @@
         if (upper.CompareTo(one) > 0)
         {
             upper = one;
-            upperIncluded = true;
+            upperIncluded = _upperIncluded;
         }

         int order = lower.CompareTo(upper);
```

### M-12

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
@@ -31,7 +31,7 @@
         OverlapOnLine = overlapOnLine;
         Intersection = intersectionOnLine.IntersectUnit();
         Overlap = overlapOnLine.IntersectUnit();
-        Contact = ContactTimes.Difference(Intersection, Overlap);
+        Contact = ContactTimes.Difference(Intersection, ExactInterval.Empty);
         Overlaps = !Overlap.IsEmpty;
         if (Overlaps)
         {
```

### M-13

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -287,7 +287,7 @@
             return false;
         }

-        return DistanceSquaredToOrigin(clipped).CompareTo(radiusSquared) < 0;
+        return DistanceSquaredToOrigin(clipped).CompareTo(radiusSquared) <= 0;
     }

     /// <summary>Angles intérieurs des types (i) et (ii) de P-CE1, sans doublon, par cos décroissant.</summary>
```

### M-14

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -282,7 +282,7 @@
         List<Vec> clipped = fixedShape.Vertices.Select(vertex => vertex - center).ToList();
         clipped = ClipByHalfPlane(clipped, new Vec(-from.Y, from.X));
         clipped = ClipByHalfPlane(clipped, new Vec(to.Y, -to.X));
-        if (clipped.Count < 3 || TwiceSignedArea(clipped).Sign == 0)
+        if (clipped.Count < 3)
         {
             return false;
         }
```

### M-15

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -245,7 +245,7 @@
         for (int step = 1; step <= eighths; step++)
         {
             Footprint to = Pose(start, (Direction)(((int)start.Heading + sigma * step + 8) % 8));
-            if (Classify(to.ToPolygon(), fixedShape) == StaticRelation.Overlap)
+            if (step < eighths && Classify(to.ToPolygon(), fixedShape) == StaticRelation.Overlap)
             {
                 return true;
             }
```

### M-16

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -303,7 +303,7 @@
         foreach (Vec vertex in vertices)
         {
             Vec relative = vertex - center;
-            if (relative.Dot(relative).CompareTo(radiusSquared) == 0)
+            if (relative.Dot(relative).CompareTo(radiusSquared) <= 0)
             {
                 AddCornerCandidates(found, start, relative, vertex, RotationContactKind.CornerOnVertex, sigma, eighths, endCos);
             }
```

### M-17

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -317,11 +317,6 @@
             Vec first = vertices[index];
             Vec edge = vertices[(index + 1) % vertices.Count] - first;
             Surd lambda = (center - first).Dot(edge) / edge.Dot(edge);
-            if (lambda.Sign < 0 || lambda.CompareTo(1) > 0)
-            {
-                continue;
-            }
-
             Vec foot = first + edge * lambda;
             Vec relative = foot - center;
             if (relative.Dot(relative).CompareTo(radiusSquared) == 0)
```

### M-18

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -356,7 +356,7 @@
             Vec offset = start.CornerOffsets[corner];
             Surd cos = offset.Dot(relative) / radiusSquared;
             Surd sin = offset.Cross(relative) / radiusSquared;
-            bool interior = sin.Sign == sigma && (eighths == 4 || cos.CompareTo(endCos) > 0);
+            bool interior = sin.Sign * sigma >= 0 && (eighths == 4 || cos.CompareTo(endCos) > 0);
             if (interior)
             {
                 Merge(found, new RotationContactAngle(cos, sin, kind, corner, point));
```

### M-19

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -356,7 +356,7 @@
             Vec offset = start.CornerOffsets[corner];
             Surd cos = offset.Dot(relative) / radiusSquared;
             Surd sin = offset.Cross(relative) / radiusSquared;
-            bool interior = sin.Sign == sigma && (eighths == 4 || cos.CompareTo(endCos) > 0);
+            bool interior = sin.Sign == sigma && (eighths == 4 || cos.CompareTo(endCos) >= 0);
             if (interior)
             {
                 Merge(found, new RotationContactAngle(cos, sin, kind, corner, point));
```

### M-20

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -355,7 +355,7 @@
         {
             Vec offset = start.CornerOffsets[corner];
             Surd cos = offset.Dot(relative) / radiusSquared;
-            Surd sin = offset.Cross(relative) / radiusSquared;
+            Surd sin = relative.Cross(offset) / radiusSquared;
             bool interior = sin.Sign == sigma && (eighths == 4 || cos.CompareTo(endCos) > 0);
             if (interior)
             {
```

### M-21

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -332,7 +332,7 @@

         // NV-3 : sur I, l'ordre de parcours est l'ordre décroissant de cos ; après fusion des doublons,
         // les cos des angles intérieurs sont deux à deux distincts.
-        found.Sort((left, right) => right.Cos.CompareTo(left.Cos));
+        found.Sort((left, right) => left.Cos.CompareTo(right.Cos));
         return found;
     }

```

### M-22

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/Footprint.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/Footprint.cs
@@ -46,9 +46,9 @@
         Vec[] offsets =
         [
             lateral + longitudinal,
+            Opposite(lateral) + longitudinal,
+            Opposite(lateral) - longitudinal,
             lateral - longitudinal,
-            Opposite(lateral) - longitudinal,
-            Opposite(lateral) + longitudinal,
         ];
         CornerOffsets = Array.AsReadOnly(offsets);
     }
```

### M-23

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs
@@ -21,11 +21,6 @@
     internal ConvexPolygon(IReadOnlyList<Vec> vertices)
     {
         ArgumentNullException.ThrowIfNull(vertices);
-        if (vertices.Count < 3)
-        {
-            throw new ArgumentException("Un polygone convexe exige au moins trois sommets.", nameof(vertices));
-        }
-
         Vec[] copy = vertices.ToArray();
         int count = copy.Length;

```

### M-24

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -30,7 +30,7 @@
         ArgumentNullException.ThrowIfNull(second);

         bool touching = false;
-        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals))
+        foreach (Vec normal in new Vec[] { new(1, 0), new(0, 1), new(1, 1), new(1, -1) })
         {
             (Surd firstMin, Surd firstMax) = Project(first.Vertices, normal);
             (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
```

### M-01b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -87,7 +87,7 @@
             {
                 int lowSide = movingMin.CompareTo(fixedMax);
                 int highSide = movingMax.CompareTo(fixedMin);
-                if (lowSide > 0 || highSide < 0)
+                if (lowSide >= 0 || highSide <= 0)
                 {
                     closedOnFlatNormals = false;
                 }
```

### M-07b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -78,7 +78,7 @@
         Surd beta = Surd.Zero;
         bool closedOnFlatNormals = true;
         bool openOnFlatNormals = true;
-        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals))
+        foreach (Vec normal in moving.EdgeNormals)
         {
             (Surd movingMin, Surd movingMax) = Project(moving.Vertices, normal);
             (Surd fixedMin, Surd fixedMax) = Project(fixedShape.Vertices, normal);
```

### M-08b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -78,7 +78,7 @@
         Surd beta = Surd.Zero;
         bool closedOnFlatNormals = true;
         bool openOnFlatNormals = true;
-        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals))
+        foreach (Vec normal in fixedShape.EdgeNormals)
         {
             (Surd movingMin, Surd movingMax) = Project(moving.Vertices, normal);
             (Surd fixedMin, Surd fixedMax) = Project(fixedShape.Vertices, normal);
```

### M-14b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -282,11 +282,6 @@
         List<Vec> clipped = fixedShape.Vertices.Select(vertex => vertex - center).ToList();
         clipped = ClipByHalfPlane(clipped, new Vec(-from.Y, from.X));
         clipped = ClipByHalfPlane(clipped, new Vec(to.Y, -to.X));
-        if (clipped.Count < 3 || TwiceSignedArea(clipped).Sign == 0)
-        {
-            return false;
-        }
-
         return DistanceSquaredToOrigin(clipped).CompareTo(radiusSquared) < 0;
     }

```

### M-16b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -324,7 +324,7 @@

             Vec foot = first + edge * lambda;
             Vec relative = foot - center;
-            if (relative.Dot(relative).CompareTo(radiusSquared) == 0)
+            if (relative.Dot(relative).CompareTo(radiusSquared) <= 0)
             {
                 AddCornerCandidates(found, start, relative, foot, RotationContactKind.CornerOnEdge, sigma, eighths, endCos);
             }
```

### M-22b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/Footprint.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/Footprint.cs
@@ -50,7 +50,7 @@
             Opposite(lateral) - longitudinal,
             Opposite(lateral) + longitudinal,
         ];
-        CornerOffsets = Array.AsReadOnly(offsets);
+        CornerOffsets = Array.AsReadOnly((int)heading % 2 == 1 ? new[] { offsets[1], offsets[2], offsets[3], offsets[0] } : offsets);
     }

     /// <summary>Centre de l'emprise, centre de toute rotation.</summary>
```

### M-23b

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs
@@ -46,12 +46,6 @@
                 }

                 int side = edge.Cross(copy[other] - start).Sign;
-                if (side == 0)
-                {
-                    throw new ArgumentException(
-                        "Polygone dégénéré : aire nulle, sommets alignés ou sommets répétés.", nameof(vertices));
-                }
-
                 if (orientation == 0)
                 {
                     orientation = side;
```

### R-01

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -245,7 +245,7 @@
         for (int step = 1; step <= eighths; step++)
         {
             Footprint to = Pose(start, (Direction)(((int)start.Heading + sigma * step + 8) % 8));
-            if (Classify(to.ToPolygon(), fixedShape) == StaticRelation.Overlap)
+            if (step == eighths && Classify(to.ToPolygon(), fixedShape) == StaticRelation.Overlap)
             {
                 return true;
             }
```

### R-02

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -272,10 +272,6 @@
     /// </summary>
     private static bool SectorOverlaps(Vec center, Vec from, Vec to, Rational radiusSquared, ConvexPolygon fixedShape)
     {
-        if (from.Cross(to).Sign < 0)
-        {
-            (from, to) = (to, from);
-        }

         // En coordonnées relatives à c : W = { p : from × p ≥ 0 et p × to ≥ 0 }, avec from × to > 0.
         // from × p = p·(−from.Y, from.X) et p × to = p·(to.Y, −to.X).
```

### R-03

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -388,7 +388,7 @@
                     "P-CE1 (a) : deux points de contact distincts au même angle intérieur d'une rotation sans chevauchement.");
             }

-            if (candidate.Kind == RotationContactKind.CornerOnVertex)
+            if (candidate.Kind == RotationContactKind.CornerOnEdge)
             {
                 found[index] = candidate;
             }
```

### R-04

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs
@@ -98,7 +98,7 @@

         Surd lower = _lower;
         bool lowerIncluded = _lowerIncluded;
-        if (lower.Sign < 0)
+        if (lower.Sign <= 0)
         {
             lower = Surd.Zero;
             lowerIncluded = true;
```

### R-05

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -30,7 +30,7 @@
         ArgumentNullException.ThrowIfNull(second);

         bool touching = false;
-        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals))
+        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals.Skip(1)))
         {
             (Surd firstMin, Surd firstMax) = Project(first.Vertices, normal);
             (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
```

### R-06

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -78,7 +78,7 @@
         Surd beta = Surd.Zero;
         bool closedOnFlatNormals = true;
         bool openOnFlatNormals = true;
-        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals))
+        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals.Skip(1)))
         {
             (Surd movingMin, Surd movingMax) = Project(moving.Vertices, normal);
             (Surd fixedMin, Surd fixedMax) = Project(fixedShape.Vertices, normal);
```

### R-07

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -78,7 +78,7 @@
         Surd beta = Surd.Zero;
         bool closedOnFlatNormals = true;
         bool openOnFlatNormals = true;
-        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals))
+        foreach (Vec normal in moving.EdgeNormals.Skip(1).Concat(fixedShape.EdgeNormals))
         {
             (Surd movingMin, Surd movingMax) = Project(moving.Vertices, normal);
             (Surd fixedMin, Surd fixedMax) = Project(fixedShape.Vertices, normal);
```

### R-08

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -281,7 +281,6 @@
         // from × p = p·(−from.Y, from.X) et p × to = p·(to.Y, −to.X).
         List<Vec> clipped = fixedShape.Vertices.Select(vertex => vertex - center).ToList();
         clipped = ClipByHalfPlane(clipped, new Vec(-from.Y, from.X));
-        clipped = ClipByHalfPlane(clipped, new Vec(to.Y, -to.X));
         if (clipped.Count < 3 || TwiceSignedArea(clipped).Sign == 0)
         {
             return false;
```

### R-09

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -188,10 +188,6 @@

         (Surd endCos, Surd endSin) = EndAngle(sigma, eighths);
         var angles = new List<RotationContactAngle>();
-        if (Classify(start.ToPolygon(), fixedShape) == StaticRelation.Contact)
-        {
-            angles.Add(new RotationContactAngle(1, 0, RotationContactKind.StartPose, null, null));
-        }

         angles.AddRange(InteriorContacts(start, sigma, eighths, endCos, fixedShape));

```

### R-10

```diff
--- a/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
+++ b/src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
@@ -303,7 +303,7 @@
         foreach (Vec vertex in vertices)
         {
             Vec relative = vertex - center;
-            if (relative.Dot(relative).CompareTo(radiusSquared) == 0)
+            if (relative.Dot(relative).CompareTo(radiusSquared) == 0 && false)
             {
                 AddCornerCandidates(found, start, relative, vertex, RotationContactKind.CornerOnVertex, sigma, eighths, endCos);
             }
```

## Annexe C — Empreintes SHA-256 des fichiers du lot

Ces empreintes correspondent à l'état commité. Ce rapport ne peut pas contenir la sienne : elle est donnée dans le compte rendu de fin de lot.

```text
7a178d514acaa1a0eed0a97b4063ca5f958aaa19e27e64e90eed6992cda6cb86  docs/mandates/README.md
8ce8a21bf11b6f4889537a4bf6334879e851bf12edd2862172f9cb167d73d686  docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md
711359df032d4db64a6e04855abd8be253233da8f7e5d2b27aaf6bc6af931125  docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08-RELECTURE.md
21a19e38115f934846e301759cb3303de25838c7fc3f445743d47811bfbc2798  src/Bastion.Simulation/InternalsVisibleToTests.cs
7050024046e47431680759aae191142cd9ca1fe76e30a6b33aa901ff2d242ec5  src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs
6823d5b4bd3b681f20a743b442985c1eca64466fc38f71462bc866fb6c93f422  src/Bastion.Simulation/Movement/Geometry/Footprint.cs
bc0534cfe2651e0620da3abd59d780c563e9a7e536138dda70d60541d5060313  src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs
0865c321ec3e6fdd3269feb68f5f256265a9ce768395fc813486ae3175b9090f  src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs
56642275007de75f36233b472d4019dfb6cbdb4612a48a2f987d501fb4b073e0  src/Bastion.Simulation/Movement/Geometry/ContactResults.cs
b3ddeb32500f7e29cb98b895406ed117294ca3805df90768c38bd848e8e6c0dc  tests/Bastion.Simulation.Tests/Movement/Geometry/ExactAssert.cs
8f3f4fd6ee992d3cc3ae1f9f245438a1ccf7c0eec57e35cc8524fd033d92da1d  tests/Bastion.Simulation.Tests/Movement/Geometry/ExactOracles.cs
eb869dc7f78777fb16dc3be06b72ab1b3fd20125cb8268575651087959babda0  tests/Bastion.Simulation.Tests/Movement/Geometry/StaticRelationTests.cs
e3696d57c35f727bacd1d4832ee9eb092feaa75064e8e68db973a9613987a467  tests/Bastion.Simulation.Tests/Movement/Geometry/TranslationContactTests.cs
941c49d69eae21144517f5eb0c77e669195df088952255900d406fbb855c604a  tests/Bastion.Simulation.Tests/Movement/Geometry/RotationContactTests.cs
2d6b511bab7c1df60b4d5aefe3f1112c53a37bfbb9dcde8ce8d1a2046238b5a7  tests/Bastion.Simulation.Tests/Movement/Geometry/LatticePropertyTests.cs
42e737fdedf75359e0fbb6ea0b0b33a9c63742d84d0a905d1e9775fbf5b970e1  tests/Bastion.Simulation.Tests/Movement/Geometry/MetamorphicTests.cs
bc790b3475b22334446964158da17d6fcaac0923b0793411b48cf1e29e8f749c  tests/Bastion.Simulation.Tests/Movement/Geometry/DegenerateCaseTests.cs
1dfae50d3a6f40f5547dc8ffaaa767ec08f96f1ad1076dcd1be85a3680828443  tests/Bastion.Simulation.Tests/Movement/Geometry/CollisionParityTests.cs
218250db93da89d1c4c324104caea628a0a593f7c816d0ce52defecbc3dc34c6  tests/Bastion.Simulation.Tests/Movement/Geometry/KernelBoundaryTests.cs
```
