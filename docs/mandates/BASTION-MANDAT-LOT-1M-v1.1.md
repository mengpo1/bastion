# Mandat d'implémentation du lot 1 (LOT-1M) — version 1.1

> **Mandat v1.1 — version rédactionnelle du 1er décembre 2026, publiée par le lot documentaire LOT-1N (décision D4 du propriétaire). Elle corrige les onze incohérences rédactionnelles recensées au §3 du rapport du LOT-1M (`docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`). Elle ne change pas le périmètre du LOT-1M. Ses retouches de l'en-tête, du §2, de C3, de C9, des §12, §14 et §15 et du tableau des mutants sont des rappels de règles existantes, des constats d'autorisations accordées ou des explicitations : elles ne changent la portée ni des critères d'acceptation, ni des conditions d'arrêt, ni des autorisations. Elle n'impose aucune exigence rétroactive. La version 1.0 (`BASTION-MANDAT-LOT-1M-v1.0.md`) reste la référence historique de l'autorisation initiale : le LOT-1M a été exécuté sur sa base. Le détail des corrections figure au §16.**
>
> Bandeau de la version 1.0, conservé pour mémoire : « Mandat v1.0 — autorisé par le propriétaire le 30 novembre 2026 (G-1 à G-4), sous réserve de la vérification des corrections par le coordinateur ; aucune fusion autorisée. »

**BASTION — Mandat : LOT-1M — Noyau géométrique exact CT-08, premier lot**

**En-tête**
- Version 1.1 du 1er décembre 2026, rédactionnelle. La version 1.0 du 30 novembre 2026 reste la référence historique de l'autorisation (G-1 à G-4).
- Dépôt : `mengpo1/bastion`.
- Référence : `main` = `6b5fb1a25e242908c29406fe6675d5631d9bc00f`, à revérifier au démarrage.
- Nature : implémentation d'un **noyau géométrique interne, sans gameplay**. Ce n'est pas une implémentation de MEC-0005, qui reste `MODIFICATION-PROPOSEE`, `reportée`, `non commencé`.
- Sources de preuve : livrables 1 et 3 de la consolidation, relecture A et sa validation B.
- Lecture des sources (v1.1, points 5 à 8 du §16) :
  - les étiquettes « non relue » et « [NOUVELLE — à relire] » du livrable 1, ainsi que les en-têtes de son §1.18, sont antérieures à la validation B : la matrice des preuves (livrable 3), actualisée après cette validation, fait foi ;
  - l'écart E-a, noté « à confirmer par le validateur » au livrable 1, est confirmé par la validation B ;
  - pour l'écart E-f, la formulation exacte est celle du §7 : `==` n'est défini que pour `Vec` et `Box`, et pour `Surd` et `Rational` c'est l'`Equals` hérité qui est en cause ;
  - la synthèse, le verdict et la section « Non vérifié » de la consolidation v2, restés dans leur état de la v1, ne font pas partie du mandat.

## 1. Objet
Ajouter des fonctions internes, pures et exactes dans ℚ(√2), qui calculent pour une paire (mobile K, occupant immobile Q) :
- la relation statique ;
- les ensembles T_∩, T_o, T_c et τ_o d'une translation ;
- le chevauchement d'une rotation et, s'il n'y en a pas, ses angles de contact.

Ces fonctions ne sont appelées par **aucun** code de production existant.

## 2. Préalables et autorisations nommées

| ID | Autorisation | Statut |
|---|---|---|
| AN-1 | Autorisation de ce mandat : périmètre, base et nom de branche, y compris l'écriture du mandat dans `docs/mandates/` (fichier du mandat et ligne d'index de `README.md`). Elle vaut aussi prise d'acte de la précision numérique (arithmétique exacte, tolérance nulle, classes 1 à 4 de D-1′ ; registre L907 et L938, CT-08 L84). | accordée (G-1) |
| AN-2 | Qualification **TECHNIQUE** du changement de `src/Bastion.Simulation/`, ligne de traçabilité comprise. Une ligne MEC-0005 échouerait en CI ; seule une déclaration TECHNIQUE est à la fois acceptée et exacte. | accordée (G-2) |
| AN-3 | Voie d'accès des tests : option A (voir ci-dessous) | accordée (G-3 option A) |
| AN-4 | `git push` sur la seule branche dédiée et PR **brouillon**, sans fusion | accordée (G-4) |
| AN-5 | Installation d'un outil de mutation (Stryker.NET), qui ajoute une dépendance et un accès réseau | non demandée (la mutation est manuelle par défaut) |

**Constat sur l'accès actuel des tests aux types `internal`** [Lecture du code]
- Les tests n'accèdent aujourd'hui à **aucun** type `internal` de la simulation. Ils n'importent que `Bastion.Simulation.Movement` et `.Turns`, qui sont publics.
- `TestWorld` est interne à l'assembly de tests (L9).
- `SmokeTests` n'utilise la réflexion que pour le nom et les références de l'assembly (L1, L10).
- La géométrie est testée indirectement par `MovementModel.EvaluateStep`, `ComputeReachability` et `ExecutePath`.
- `InternalsVisibleTo` n'apparaît nulle part dans `src/` ni dans `tests/`. Il n'est mentionné que dans `docs/reviews/`.

**Voie retenue pour AN-3 : option A (G-3)**

*Option A (retenue).* Ajouter un **nouveau** fichier `src/Bastion.Simulation/InternalsVisibleToTests.cs` qui contient seulement `[assembly: InternalsVisibleTo("Bastion.Simulation.Tests")]`.
- Aucun fichier existant n'est modifié.
- Effet : tous les types `internal` deviennent visibles des tests. Le client Godot n'est pas ami de l'assembly.
- Les constats historiques du type « aucun `InternalsVisibleTo` dans `src/` » figurent, à `4b3c627`, dans `LOT-1D-PROTOTYPE-GODOT-RELECTURE.md` L53, `LOT-1F-SCENARIOS-MOUVEMENT-RELECTURE.md` L53 et L257, et `LOT-1F-SCENARIOS-MOUVEMENT.md` L405. Le rapport du lot signale que ces constats historiques ne valent plus sur ce point (seul ami : `Bastion.Simulation.Tests`) ; les rapports antérieurs ne sont pas modifiés (C2).

*Variantes déconseillées* (sans objet depuis G-3, qui accorde l'option A ; conservées pour mémoire)
- Tests par réflexion, sans modifier aucun fichier : fragiles, puisqu'ils se lient à des noms en chaînes.
- Rendre le noyau public : c'est une nouvelle surface publique, hors mandat.

Condition sans objet depuis G-3, conservée pour mémoire : si aucune option n'avait été autorisée, le noyau n'aurait pas pu être testé, et le lot se serait arrêté.

## 3. Périmètre exact

**Inclus**
- Classes 1 à 4 de D-1′ :
  - relation statique de deux polygones convexes ;
  - translation d'un polygone convexe ;
  - rotation d'une emprise rectangulaire autour de son centre, de 45°, 90°, 135° ou 180°, dans le sens donné ;
  - contacts d'une rotation sans chevauchement, y compris un contact initial.

**Exclu** : voir §9.

## 4. Fichiers

**Création autorisée** (noms indicatifs ; l'implémenteur peut regrouper des fichiers sans changer la sémantique)
- `src/Bastion.Simulation/Movement/Geometry/ConvexPolygon.cs`
- `src/Bastion.Simulation/Movement/Geometry/Footprint.cs`
- `src/Bastion.Simulation/Movement/Geometry/ExactInterval.cs`, qui contient aussi `ContactTimes`
- `src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs`
- `src/Bastion.Simulation/Movement/Geometry/ContactResults.cs`
- `src/Bastion.Simulation/InternalsVisibleToTests.cs` (AN-3, option A, accordée : G-3)
- Sous `tests/Bastion.Simulation.Tests/Movement/Geometry/` :
  - `ExactAssert.cs`, `ExactOracles.cs` ;
  - `StaticRelationTests.cs`, `TranslationContactTests.cs`, `RotationContactTests.cs` ;
  - `LatticePropertyTests.cs`, `MetamorphicTests.cs`, `DegenerateCaseTests.cs` ;
  - `CollisionParityTests.cs`, `KernelBoundaryTests.cs`.
- `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md` (rapport), puis `…-RELECTURE.md` (relecteur indépendant).
- `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0[-transcription].md` (A) et une ligne d'index dans `docs/mandates/README.md` (M), chemins protégés, sur accord du propriétaire (AN-1).

**Inchangés, avec un diff vide exigé**
- Tous les fichiers existants de `src/`, y compris :
  - `Surd.cs`, `Rational.cs`, `Vec.cs`, `Box.cs`, `Collision.cs`, `StepGeometry.cs` ;
  - `MovementModel.cs`, `PathSearch.cs`, `StepResults.cs`, `Turns/*` ;
  - le `.csproj` et `src/Bastion.Client.Godot/**`.
- Tous les tests existants, ainsi que le `.csproj` des tests et `Bastion.slnx`.
- `Directory.Build.props` et `global.json`.
- `.claude/`, `scripts/harness/`, `.github/workflows/`, `CLAUDE.md`, `docs/gameplay/`, `docs/decisions/`, `docs/references/` et les fichiers existants de `docs/mandates/` hors de `README.md`.

## 5. Signatures indicatives (internes)

```csharp
namespace Bastion.Simulation.Movement.Geometry;

internal enum StaticRelation { Separated, Contact, Overlap }

/// Polygone convexe fermé, d'intérieur non vide, à sommets dans ℚ(√2)² (copiés, immuables).
internal sealed class ConvexPolygon
{
    internal ConvexPolygon(IReadOnlyList<Vec> vertices); // ArgumentException : < 3 sommets, aire nulle,
                                                         // non strictement convexe, orientation incohérente
    internal IReadOnlyList<Vec> Vertices { get; }
    internal IReadOnlyList<Vec> EdgeNormals { get; }     // une normale extérieure non normalisée par arête
    internal static ConvexPolygon FromBox(Box box);      // exige MinX < MaxX et MinY < MaxY
    internal ConvexPolygon Translated(Vec offset);
}

/// Emprise rectangulaire orientée (A8) ; rang des coins identique à StepGeometry.Offsets (L124–138).
internal sealed class Footprint
{
    internal Footprint(Vec center, Rational halfWidth, Rational halfDepth, Direction heading); // demi-dimensions > 0
    internal Vec Center { get; }
    internal Rational HalfWidth { get; }
    internal Rational HalfDepth { get; }
    internal Direction Heading { get; }
    internal Rational RadiusSquared { get; }             // a² + b²
    internal IReadOnlyList<Vec> CornerOffsets { get; }   // rangs 0..3
    internal ConvexPolygon ToPolygon();
}

/// Intervalle de ℝ, vide ou à bornes exactes ouvertes ou fermées (un singleton est [τ, τ]).
internal readonly struct ExactInterval
{
    internal static ExactInterval Empty { get; }
    internal static ExactInterval Closed(Surd lower, Surd upper); // lower ≤ upper
    internal static ExactInterval Open(Surd lower, Surd upper);   // lower < upper
    internal bool IsEmpty { get; }
    internal Surd Lower { get; }
    internal bool LowerIncluded { get; }
    internal Surd Upper { get; }
    internal bool UpperIncluded { get; }
    internal bool Contains(Surd t);
    internal ExactInterval IntersectUnit();               // ∩ [0,1]
}

internal enum ContactTimesShape { Empty, SinglePoint, TwoIsolatedPoints, ClosedInterval }

/// T_c ∩ [0,1] : ∅, {τ}, {τ1, τ2} avec τ1 < τ2, ou [τ1, τ2] avec τ1 < τ2.
internal readonly struct ContactTimes
{
    internal ContactTimesShape Shape { get; }
    internal Surd First { get; }
    internal Surd Second { get; }
    internal bool Contains(Surd t);
}

internal sealed class TranslationContact
{
    internal ExactInterval IntersectionOnLine { get; } // T_∩ sur ℝ : ∅ ou [α, β]
    internal ExactInterval OverlapOnLine { get; }      // T_o sur ℝ : ∅ ou ]α, β[
    internal ExactInterval Intersection { get; }       // T_∩ ∩ [0,1]
    internal ExactInterval Overlap { get; }            // T_o ∩ [0,1]
    internal ContactTimes Contact { get; }             // T_c ∩ [0,1]
    internal bool Overlaps { get; }                    // !Overlap.IsEmpty
    internal Surd? OverlapInfimum { get; }             // τ_o = max(0, α) si Overlaps, null sinon
    internal bool OverlapAtInfimum { get; }            // vrai ssi 0 ∈ T_o, soit Overlaps et α < 0 (τ_o = 0 ∈ T_o) ;
                                                       // faux si α ≥ 0 (α = 0 : τ_o = 0 ∈ T_c) ou si !Overlaps [précision v2]
}

internal enum RotationContactKind { StartPose, EndPose, CornerOnVertex, CornerOnEdge }

internal readonly struct RotationContactAngle
{
    internal Surd Cos { get; }    // angle signé depuis le cap initial ; θ > 0 = sens horaire
    internal Surd Sin { get; }
    internal RotationContactKind Kind { get; }
    internal int? Corner { get; } // rang j (angles intérieurs)
    internal Vec? Point { get; }  // point unique w (angles intérieurs)
}

internal sealed class RotationContactResult
{
    internal bool Overlaps { get; }                // vrai : angles non pris en charge (D-1′ classe 5)
    internal IReadOnlyList<RotationContactAngle> Angles { get; } // vide si Overlaps ; sinon bornes
                                                                 // comprises, dans l'ordre de parcours
}

internal static class ContactGeometry
{
    internal static StaticRelation Classify(ConvexPolygon first, ConvexPolygon second);
    internal static TranslationContact Translate(ConvexPolygon moving, Vec displacement, ConvexPolygon fixedShape);
    internal static bool RotationOverlaps(Footprint start, Direction end, RotationSense sense, ConvexPolygon fixedShape);
    internal static RotationContactResult RotationContacts(Footprint start, Direction end, RotationSense sense, ConvexPolygon fixedShape);
}
```

## 6. Préconditions et postconditions

**Préconditions** (sinon `ArgumentException` ou `ArgumentOutOfRangeException`)
- Polygone : au moins 3 sommets, strictement convexe, aire non nulle.
- Emprise : demi-dimensions strictement positives ; cap parmi les valeurs de `Direction`.
- `Translate` : déplacement non nul.
- Rotations :
  - `sense` vaut `Clockwise` ou `CounterClockwise` ;
  - l'amplitude, comptée dans ce sens, vaut de 1 à 4 huitièmes ;
  - `start.Heading` ≠ `end`.

**Postconditions**
- `Classify` : exactement une relation ; résultat symétrique ; conforme à D-4.
- `Translate` :
  - formes conformes au tableau du §1.5 ;
  - si `OverlapOnLine` n'est pas vide, alors `IntersectionOnLine` = adh(`OverlapOnLine`) ;
  - `Contact` = `Intersection` ∖ `Overlap` ;
  - τ_o et `OverlapAtInfimum` conformes à C-4 ;
  - **pour tout t exact dans [0,1]**, `Classify(moving + t·v, fixedShape)` vaut `Overlap` si t ∈ T_o, `Contact` si t ∈ T_c, et `Separated` sinon.
- `RotationOverlaps` : vrai si et seulement s'il existe θ ∈ I avec int K(θ) ∩ int Q ≠ ∅ (D-2).
- `RotationContacts` :
  - si `Overlaps` vaut faux, `Angles` est **exactement** l'ensemble des contacts sur I (P-CE1, réciproque et NV-4) ;
  - pour chaque angle intérieur : cos² + sin² = 1, c + R_θ* o_j = w exactement (w absolu, o_j décalage du coin j au cap initial), w ∈ Q, et `Classify` à θ* vaut `Contact` avec les normales tournées ; en cas de coïncidence des types (i) et (ii), `Kind` = `CornerOnVertex` ;
  - la liste est sans doublon et triée par cos décroissant (NV-3).

## 7. Invariants
- **Aucune virgule flottante ni tolérance.** Pas de `float`, `double`, `decimal`, `Math.*`, `MathF.*`, epsilon ni constante de tolérance. Toutes les comparaisons passent par `Sign` ou `CompareTo` de `Surd` et `Rational`.
- **Aucune égalité structurelle** (`==`, `Equals`, `GetHashCode`, égalité de record, `Assert.Equal`) sur `Rational`, `Surd` ou `Vec` (écart E-f), et sur tout type ajouté qui les contient (`ExactInterval`, `ContactTimes`, `RotationContactAngle`, `TranslationContact`). `==` n'est défini que pour `Vec` et `Box` ; pour `Surd` et `Rational`, c'est l'`Equals` hérité qui est en cause.
  - Les doublons s'éliminent par comparaison exacte.
  - On n'utilise ni ensemble haché ni dictionnaire indexé par ces types.
- **Normales réelles** des deux polygones : aucune liste d'axes figée (V-1, D-4).
- **Fonctions pures et déterministes.** Aucun cache, aucun état statique mutable, aucun préfiltre. En particulier, pas de `Near` ni de critère qui écarte un écart² égal à R² (D-9).
- **Isolation du code existant.**
  - Le noyau n'appelle ni `Collision` ni `StepGeometry`, pour que la parité reste une comparaison réelle.
  - Il ne dépend ni de `TacticalMap`, ni de `MovementModel`, ni de `Turns`.
  - Les seuls types de mouvement autorisés sont `Direction` et `RotationSense`.
- **`Surd` et `Rational` inchangés**, sans aucun membre ajouté, ni méthode d'extension sur `Surd`/`Rational`, ni nouveau type numérique (corps quadratique, flottant, décimal) dans `src/`.
- **Contacts de rotation.** Leur énumération porte sur tout I, et non huitième par huitième. Les frontières de huitièmes sont des angles intérieurs. Une coïncidence entre types (i) et (ii) est dédoublonnée.
- **Aucune réponse « non décidé ».** Les seules issues « non prises en charge » sont celles du §1.16.
- **Vocabulaire neutre.** Aucun identifiant ni commentaire ne renvoie à un camp, à la conscience, à l'inertie, à une révélation, à une rencontre, à R1–R5 ou à S11–S12.

## 8. Cas géométriques pris en charge
- **Statique** :
  - rectangle contre rectangle, dans les 8 × 8 orientations ;
  - rectangle contre pavé (mur, case bloquée, bord) ;
  - contacts arête/arête, coin/arête et coin/coin ;
  - chevauchement de 1 mm ;
  - emprises plus grandes que la case.
- **Translation** :
  - toutes les formes du §1.5 : vide, singleton, intervalle, deux points isolés ;
  - glissement (s = 0) ;
  - chevauchement initial (α < 0) ;
  - formes identiques (§5.2 à t = 1) ;
  - branches de L au cap diagonal.
- **Rotation** :
  - 45°, 90°, 135° et 180° dans les deux sens, depuis les huit caps ;
  - Q emprise ou pavé ;
  - contact initial ou final ;
  - contacts multiples ;
  - contact à une frontière de 45° intermédiaire ;
  - secteur tangent à une arête (distance² = R²) ;
  - sommet de Q à distance R ;
  - secteur colinéaire à une arête ;
  - angles à partie en √2 non nulle.

## 9. Exclusions
- **Classe 5** : θ_o, intervalles d'angles de chevauchement, T_c d'une rotation qui chevauche, comparaison de tels angles, ordre des bloqueurs (en rotation et en translation), toute racine hors de ℚ(√2), toute extension de `Surd`.
- **Qualifications fonctionnelles** : conscient ou inerte, ensemble (β) des contacts de frontières, « rencontre », R1 à R5, S11, S12, R2, R4.
- **Composition d'un pas** : choix du passage (A3), passage figé (CT-09), évaluateur, planificateur, vue V_J, motifs de refus, `StepRefusal`, branchement dans `MovementModel`, cache.
- **Hors domaine** : mobile non rectangulaire, cap hors des huit directions, centres hors de ℚ(√2)², rotation hors du centre, mobiles simultanés, postures, G2, 3D.
- **Interdits** : toute API publique et toute modification de fichier existant non autorisée.

## 10. Stratégie de test
1. **Oracles indépendants de `Collision` et du noyau**, dans `ExactOracles.cs` :
   - (O1) repère (u, v) pour les paires diagonales : après multiplication par √2, un test de pavés alignés rationnels ;
   - (O2) découpage exact de Sutherland–Hodgman pour la relation statique ;
   - (O3) différence de Minkowski (enveloppe des q_i − k_j) coupée par la droite {t·v} pour T_∩ et T_o ;
   - (O4) appartenance exacte aux bornes, aux milieux et hors des intervalles ;
   - (O5) échantillons de rotation à u = tan(θ/2) rationnel. Ce contrôle est **unilatéral** : un échantillon qui chevauche impose que le noyau réponde « chevauchement » ;
   - (O6) certificats des angles de contact (§6) ;
   - (O7) test de secteur fermé écrit dans les tests (P point ou segment ; ne jamais reprendre `DistanceSquaredToOrigin`) : contrôle T_∩(I) ≠ ∅ ⟺ `Overlaps` ∨ `Angles` ≠ ∅ (NV-4). Si `RotationOverlaps` est vrai, recherche d'un témoin à u = tan(θ/2) rationnel par subdivision. L'ensemble des angles de chevauchement est ouvert dans I, donc un tel témoin existe. Absence de témoin à la profondeur fixée : arrêt et analyse.
   - Les oracles réutilisent `Surd` et `Rational`. Ce mode commun est documenté. Un test dédié confronte `Surd.Sign` et `CompareTo` à un calcul direct en `BigInteger` sur une grille énumérée.
2. **Cas exacts construits à la main** : tableau du §1.14 et critère C6.
3. **Propriétés** : lemme L, C1 et C3 (a)(b) sur des énumérations finies ; formes de D-5′ ; finitude et point unique (P-CE1).
4. **Relations métamorphiques** : NV-5 (a) à (e), plus l'identité de D-3.
5. **Cas dégénérés** :
   - s = 0, avec large vrai et strict faux ;
   - α = β ;
   - bornes exactement en 0 ou en 1 ;
   - α < 0 ;
   - Q contenant K ;
   - gabarits 1 × 1 et 3000 × 1 ;
   - demi-dimensions demi-entières ;
   - a = b ;
   - contact à une frontière de 45° intermédiaire ;
   - deux Q touchés au même angle ;
   - pied situé sur un sommet ;
   - pied hors de l'arête, par exemple Q = [500, 2500] × [100, 300], sans aucun contact ;
   - Q segment, qui doit lever une exception.
6. **Mutation, manuelle et documentée.**
   - Outil : Stryker.NET est indisponible (absent de l'environnement, aucun manifeste d'outils dans le dépôt), et son installation exigerait AN-5. `dnx` est présent dans le SDK : une exécution ponctuelle de Stryker télécharge le paquet et relève donc aussi d'AN-5.
   - Mode d'exécution :
     - pour chaque mutant, `git apply` du correctif ;
     - lancer `dotnet test --filter "FullyQualifiedName~Bastion.Simulation.Tests.Movement.Geometry"` et relever le code de sortie (attendu ≠ 0) ainsi que les tests qui échouent ;
     - `git apply -R`, puis vérifier `git diff --stat`.
   - Aucun code muté n'est commité. Les correctifs figurent en texte dans le rapport.
   - Mutants minimaux :

| ID | Mutation | Cas qui doit la tuer |
|---|---|---|
| M-01 | `<` devient `<=` dans le test de séparation | T1K-70, D-8 b |
| M-02 | `>` devient `>=` dans le test de chevauchement | Contacts |
| M-03 | Contrainte large rendue stricte | D-8 c, mur à deux instants, §5.2 |
| M-04 | Contrainte stricte rendue large | §5.2, D-8 b |
| M-05 | s = 0 traité de façon identique en large et en strict | D-8 b, construction A |
| M-06 | Normales de pente nulle ignorées | Translation séparée par un axe de pente nulle |
| M-07 | Seules les normales du mobile sont utilisées | Cas Q en (700, 700) du §1.14 |
| M-08 | Seules les normales de Q sont utilisées | Cas symétrique |
| M-09 | τ_o = α | α < 0 |
| M-10 | `OverlapAtInfimum` ⇔ α ≤ 0 | §5.4 |
| M-11 | ]α, 1[ au lieu de ]α, 1] | §5.2, §5.4 |
| M-12 | T_c remplacé par T_∩ | §5.2, R-1 |
| M-13 | Secteur `< R²` devient `<= R²` | D-8 a |
| M-14 | Contrôle d'aire nulle supprimé | Équivalent au niveau de `RotationOverlaps` ; équivalence à documenter, ou mutant tué seulement par un test unitaire d'une fonction de secteur interne |
| M-15 | Pose finale non contrôlée | K 600×800 au cap N, rotation horaire N → NE, Q = [340, 370] × [50, 70] : départ séparé, quatre secteurs vides, seule K(NE) chevauche |
| M-16 | Égalité `= R²` remplacée par `≤ R²` | Construction A, certificats |
| M-17 | Test « pied ∈ arête » supprimé | Q = [500, 2500] × [100, 300] |
| M-18 | sin ≥ 0 accepté comme intérieur | Contact initial coin/sommet : K 600×800 au cap N, rotation horaire de 90°, Q = [300, 2000] × [−2000, −400]. Liste attendue exacte : [`StartPose` (1, 0) ; `CornerOnVertex` (7/25, 24/25), coin 3, en (300, −400)]. Le mutant y ajoute une entrée (1, 0, coin 0), de même couple (cos, sin) que `StartPose` : le test compare la liste exacte, `Kind` compris |
| M-19 | cos ≥ cos θ_f accepté | D-8 d |
| M-20 | Ordre du produit vectoriel inversé | D-8 a, cas antihoraire |
| M-21 | Tri par cos croissant | D-8 a |
| M-22 | Rang des coins modifié | Relation offsets(h + 1) = R₄₅ · offsets(h) |
| M-23 | Précondition supprimée | Q segment |
| M-24 | Axes figés {X, Y, D1, D2} | K(θ*) de D-8 a, θ* = (3/5, 4/5), contre Q′ = [321, 331] × [−250, −241] : attendu « Séparé » (axes figés : « Chevauchement ») |

   - Un mutant survivant doit être tué par un test ajouté (puis tous les mutants sont relancés), ou bien son équivalence doit être démontrée par écrit.
7. **Parité avec `Collision`** : contrôle de **non-régression seulement** (C5).

## 11. Critères d'acceptation

**C1 — Commandes.**
- Exécuter `git fetch origin main` au démarrage (`CLAUDE.md` §5).
- Sur la branche, quatre commandes doivent rendre le code 0, avec leurs sorties reproduites au rapport :
  - `dotnet build` (avertissements traités en erreurs, `Directory.Build.props` L7) ;
  - `dotnet test` ;
  - `dotnet format --verify-no-changes` ;
  - `bash scripts/harness/test-hooks.sh`.
- La CI de la PR doit être au vert, y compris les étapes Godot et « Traçabilité simulation (PR) ».

**C2 — Diff.** `git diff --name-status origin/main...HEAD` ne montre que des ajouts (A) de fichiers autorisés. Aucune ligne M, D ou R, sauf `docs/mandates/README.md` (AN-1).

**C3 — Visibilité.** Tout type ajouté est `internal` (ou imbriqué `private`). La surface publique est inchangée par construction : aucun fichier existant n'est modifié, hors la ligne d'index de `docs/mandates/README.md` (AN-1), sans effet sur le code.

**C4 (corrigé) — Exactitude.**
- `LC_ALL=C.UTF-8 git grep -n -i -E "\b(double|float|decimal)\b|Math\.|MathF\.|epsilon|toleran|toléran"` sur les nouveaux fichiers de `src/` ne renvoie rien. Les commentaires comptent (« tolérance », « racine double » seraient trouvés) : un faux positif se corrige en reformulant le commentaire.
- `Surd.cs` et `Rational.cs` ont un diff vide.
- Seules les classes 1 à 4 de D-1′ sont calculées : aucun angle de premier chevauchement ni ordre des bloqueurs.

**C5 (corrigé) — Parité avec `Collision`** (non-régression, pas une preuve indépendante).
- Domaine : **8 caps du mobile × pavés alignés**, à savoir :
  - cases bloquées ;
  - murs de 1, 100 et 3001 mm ;
  - occupants N, E, S ou W représentés par des pavés.
- Paramètres :
  - décalages de −2 à 2 cases ;
  - gabarits 600×600, 1400×200, 200×1400, 1600×1600, 600×800 et 1100×1000.
- Booléen attendu : chevauchement ⟺ `ConvexOverlapsBox` (statique, enveloppe de translation) ou composition par huitièmes de `ConvexOverlapsBox` et `SectorOverlapsBox` (rotations de 45° à 180°, dans les sens légaux).
- Les paires diagonale/diagonale ne passent que par les oracles indépendants.
- L'expression « 8 × 8 combinaisons » est retirée.

**C6 (corrigé) — Cas exacts.**
- Valeurs attendues :
  - D-4 ;
  - D-8 a : convention d'angle depuis le cap initial, en sens horaire ;
  - D-8 b et c : T_∩, avec T_o = ∅ ;
  - D-8 d : « un seul instant de contact, θ = θ_f, puis t = 0 », sans qualification ;
  - construction A, §5.2, §5.4 ;
  - §5.5 : trois ensembles seulement, ni « non décidé » ni ensemble (β) ;
  - E-19 : booléen seulement, avec un résultat `Overlaps` sans angle ;
  - R-1 : contact pur à 29/30 − √2/3 ;
  - les deux exemples à deux instants isolés ;
  - ℚ insuffisant et sens antihoraire.
- Analogues de T1K-70 (1500 + 1500, contact) et de T1K-71 (1501, chevauchement de 1 mm).
- Identité de D-3.
- Échange de K et Q.

**C7 (corrigé) — Lemme de réseau.**
- Test de propriété du lemme L, de C1 et de C3 (a)(b) sur une énumération finie :
  - W ∈ {2, 4, 1500} ;
  - gabarits incluant 1×1, 3000×1 et 2120×2120 ;
  - 8 × 8 orientations ;
  - décalages de −3 à 3 ;
  - taille calibrée pour la CI et consignée au rapport.
- R-1 sert de contre-test : C3 sans son hypothèse doit échouer.
- **Tout échec impose l'arrêt**, sans retoucher le test ni le code. Une analyse contradictoire exacte est alors confiée à un agent distinct : défaut du prédicat, de l'oracle, de l'énumération ou de la démonstration. Aucune conclusion automatique.

**C8 (corrigé) — Pas de « non décidé ».**
- Aucune valeur « non décidé » dans le noyau.
- Le contact initial suivi d'une rotation est calculé exactement (P-CE1).
- L'ancienne fonction (f) est supprimée.
- Tests : E-19 donne `Overlaps` vrai et aucun angle ; Q segment, rotation de 225°, vecteur nul et `RotationSense.None` lèvent chacun une exception.

**C9 — Oracles indépendants.** Les oracles O1 à O7 concordent sur tous les cas du critère C6 et sur les énumérations.

**C10 — Métamorphisme.** NV-5 (a) à (e), dans ses énoncés corrigés après validation B (§1.18), est vérifié sur les énumérations.

**C11 — Cas dégénérés.** La liste du §10.5 est couverte.

**C12 — Mutation.** Les 24 mutants sont tués, ou leur équivalence est démontrée ; tableau complet au rapport.

**C13 — Indépendance vis-à-vis du gameplay.**
- `LC_ALL=C.UTF-8 git grep -n -i -E "camp|faction|conscien|inert|incons|reveal|révél|rencontre|encounter|visib|connaiss|undecided|d[ée]cid" -- <nouveaux fichiers de src/> ':!src/Bastion.Simulation/InternalsVisibleToTests.cs'` ne renvoie rien ; un faux positif de commentaire se corrige en reformulant le commentaire, jamais le motif.
- Aucune dépendance à `TacticalMap`, `MovementModel` ou `Turns`.

**C14 — Rapport, traçabilité et relecture indépendante** : conformes au §14.

## 12. Conditions d'arrêt
- Échec d'un test du lemme L, de C1 ou de C3 (a)(b) : arrêt et analyse contradictoire.
- Désaccord entre le noyau et un oracle sur un cas exact : arrêt. Aucune correction par tolérance.
- Absence de témoin O7 à la profondeur fixée : arrêt et analyse (règle déjà posée au §10.1, O7, reprise ici).
- Besoin d'une quantité hors de ℚ(√2), ou d'une extension de `Surd`.
- Besoin de modifier un fichier existant (hors la ligne d'index de `docs/mandates/README.md` autorisée par AN-1), de créer un type public ou d'utiliser une notion de gameplay.
- Contradiction avec un énoncé consolidé (contre-exemple à P-CE1 ou à D-5′) : arrêt et rapport, sans modification silencieuse.
- Avertissement d'analyse imposé par `TreatWarningsAsErrors` sur des types internes non utilisés en production (par exemple CA1812, [Non vérifié]) : ne pas le neutraliser par `#pragma` sans le signaler ; arrêt et décision.
- Échec de la CI Godot ou du harnais sans explication.
- Mutant non équivalent qui survit encore après ajout de tests.

## 13. Preuves de non-régression
- Diff : **seulement des ajouts** (C2), à la seule exception de la ligne d'index de `docs/mandates/README.md` (AN-1).
- Fichiers existants listés au §4 : octet pour octet identiques (`git diff` vide sur `src/`, sur `tests/` hors du nouveau dossier, et sur le harnais).
- **Tous les tests existants** passent sans modification. Le nombre de tests est relevé au départ et à l'arrivée.
- CI Godot (compilation Release, format, contrôle fumée headless) et `test-hooks.sh` au vert.
- Parité C5 sur le domaine commun.
- Le client Godot ne peut pas voir le noyau : il n'est pas ami de l'assembly (option A).

## 14. Gouvernance
- **Branche** : `claude/lot-1m-noyau-geometrique-ct08` (nom indicatif), créée depuis `origin/main` après `git fetch origin main`.
  - Vérifier `6b5fb1a`, ou documenter l'écart et s'arrêter si les arbres `src` ou `tests` diffèrent de `72aa7b3a` ou `15de6f09`.
  - Aucun travail sur `main`.
- **Commits** sur cette branche seulement. Push et PR **brouillon** seulement avec AN-4. Aucune fusion.
- **Traçabilité.** La description de la PR contient, seule sur sa ligne, sans puce, gras ni backticks :
  `Traçabilité simulation : TECHNIQUE — noyau géométrique exact interne (CT-08), sans gameplay ni appel depuis le moteur existant`
  - Aucune autre ligne de traçabilité ne figure dans la description (formulation de G-2 au livrable 5 de la consolidation).
- **Rapport** : `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`. Il contient :
  - le résumé et la liste des fichiers ;
  - les commandes, sorties et codes de sortie ;
  - le tableau des mutants ;
  - la correspondance entre énoncés (livrable 1) et fonctions ;
  - les limites, les points à décider et le non-vérifié.
  - Il satisfait le hook Stop.
- **Relecture indépendante.** Un agent distinct relit le diff, les risques, les tests, la conformité, l'indépendance des oracles, la qualification TECHNIQUE et la portée d'`InternalsVisibleTo`. Il produit `…-RELECTURE.md` et ne s'accorde pas la validation finale.
- **Notification** selon `CLAUDE.md` §6.
- **Registre** inchangé ; MEC-0005 inchangée.
- Le mandat autorisé est versionné sur la branche du lot sous `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0[-transcription].md` (A), avec une ligne d'index dans `docs/mandates/README.md` (M) (`CLAUDE.md` §1 ; chemins protégés ; écriture accordée par le propriétaire : G-1).

## 15. Autorisations nommées
AN-1 à AN-4 sont accordées (G-1 à G-4, 30 novembre 2026). AN-5 n'a pas été demandée (§2).

## 16. Historique des versions

| Version | Date | Nature | Statut |
|---|---|---|---|
| 1.0 | 30 novembre 2026 | Extrait mécanique du livrable 4 de la consolidation v2 (lignes 551 à 990) | Autorisée (G-1 à G-4). Référence historique de l'autorisation ; le LOT-1M a été exécuté sur sa base et fusionné par la PR nº 34. |
| 1.1 | 1er décembre 2026 | Version rédactionnelle (LOT-1N, décision D4) | Corrige les onze incohérences ci-dessous. Elle ne crée aucune règle de jeu, aucune exigence rétroactive ni aucun changement du périmètre historique du LOT-1M. |

**Correspondance des corrections.** La numérotation est celle du tableau du §3 du rapport du LOT-1M. Les lignes de la v1.0 sont celles de `BASTION-MANDAT-LOT-1M-v1.0.md`.

| N° | Incohérence | Emplacement en v1.0 | Correction en v1.1 |
|---|---|---|---|
| 1 | C9 cite « O1 à O6 » alors que O7 existe ; la règle d'arrêt de O7 manque au §12 | C9 (L388) ; §12 (L402–L410) ; O7 au §10.1 (L266) | C9 cite « O1 à O7 » ; la règle d'arrêt de O7, déjà posée au §10.1, est reprise au §12 |
| 2 | C3 et le §12 ignorent l'exception de la ligne d'index du README, autorisée par AN-1 | C3 (L337) ; §12 (L406) | l'exception AN-1, déjà énoncée au §2, à C2 et au §13, est rappelée dans C3 et au §12 |
| 3 | « Variantes déconseillées » et « si aucune option n'est autorisée … arrêt » n'ont plus d'objet | §2 (L46, L50) | marqués « sans objet depuis G-3 », conservés pour mémoire |
| 4 | Les titres « Projet de mandat » et « Mandat proposé » ne correspondent pas au bandeau | L1, L3 (bandeau), L5 (dont le retrait de « (numéro indicatif) ») ; en-tête (L8) | titres et en-tête de version 1.1 ; bandeau de la v1.0 conservé en citation |
| 5 | Étiquettes « non relue » et « [NOUVELLE — à relire] » du livrable 1 non actualisées | hors du texte du mandat (livrable 1 de la consolidation) | note de lecture dans l'en-tête : la matrice validée fait foi |
| 6 | Écart E-a « à confirmer par le validateur » | hors du texte du mandat (livrable 1, §1.17) | note de lecture : confirmé par la validation B |
| 7 | E-f laisse entendre que `==` existe pour `Surd` | hors du texte du mandat (livrable 1, §1.17) ; le §7 du mandat (L213) est déjà exact | note de lecture qui renvoie au §7, inchangé |
| 8 | Synthèse, verdict et « Non vérifié » de la consolidation v2 restés dans l'état de la v1 | hors du texte du mandat | note de lecture : ces sections ne font pas partie du mandat |
| 9 | M-18 : la liste attendue contient aussi (7/25, 24/25) au coin 3 | tableau des mutants, §10.6 (L313) | liste attendue exacte écrite, et comparaison exacte `Kind` compris |
| 10 | « aucune autre ligne de traçabilité » ne figure qu'en G-2 (livrable 5 de la consolidation) | §14 (L426) | alignement du §14 sur cette formulation de G-2, ajouté sous la ligne de traçabilité ; la PR nº 34 la respectait déjà |
| 11 | Le §15 parle d'autorisations « requises » | §15 (L439–L440) | titre et texte : AN-1 à AN-4 accordées, AN-5 non demandée |

Le reste du texte est identique, octet pour octet, à la version 1.0.
