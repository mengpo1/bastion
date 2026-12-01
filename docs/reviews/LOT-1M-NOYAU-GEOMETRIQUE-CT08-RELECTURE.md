# Relecture indépendante — LOT-1M : noyau géométrique exact interne (CT-08)

> **Complément du 30 novembre 2026** : relecture ciblée des corrections de MI-1 et MI-2, avec un avis final actualisé, au **§8**. Les §1 à §7 restent l'état de la première relecture.

| Champ | Valeur |
|---|---|
| Date | 30 novembre 2026 |
| Relecteur | agent relecteur indépendant. Je n'ai écrit aucune ligne du lot : le code vient d'un premier agent, les tests d'un deuxième. |
| Dépôt et HEAD relus | `mengpo1/bastion`, copie locale, branche `claude/lot-1m-noyau-geometrique-ct08`, `HEAD` = `origin/main` = `6b5fb1a25e242908c29406fe6675d5631d9bc00f`. Rien n'est commité : 1 fichier modifié (`docs/mandates/README.md`) et 17 fichiers non suivis. |
| Référence du mandat | `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md`, SHA-256 `8ce8a21bf11b6f4889537a4bf6334879e851bf12edd2862172f9cb167d73d686`. Il est identique, octet pour octet, aux lignes 551 à 990 (livrable 4) de la consolidation v2 (SHA-256 `85ead84a06d210899b030af5a6948ce8a08ff316b3d01afd34c9a07878007107`). Autorisations G-1 à G-4 du propriétaire, 30 novembre 2026. |
| Énoncés de référence | Consolidation v2 : livrable 1 (§1.1 à §1.18) et livrable 5. Contre-expertise PA-1 : §4.8, §4.11, §5 et §6. |
| Portée | **Ce rapport ne valide ni le commit ni la publication.** La validation finale revient au coordinateur, puis au propriétaire. |

## Conventions

- **Vérifié** : j'ai exécuté la commande moi-même et observé sa sortie et son code de sortie.
- **Inspecté seulement** : lecture sans exécution probante.
- **Non vérifié** : ni l'un ni l'autre.

Je n'ai rien écrit dans le dépôt relu. Git n'y a servi qu'en lecture, avec `GIT_OPTIONAL_LOCKS=0` pour que `git status` ne réécrive pas l'index. Toutes les exécutions ont eu lieu dans des copies de travail hors dépôt : builds, tests, mutants, commit de contrôle de la traçabilité et sondes.

Avant le travail, j'ai relevé les SHA-256 des 17 fichiers non suivis et de `docs/mandates/README.md`. Je les ai recontrôlés à la fin (`sha256sum -c`) : **18 × OK**. `HEAD`, la branche et la liste `git status` sont inchangés, et il n'existe aucun stash.

Le producteur des tests avait exécuté sa campagne de mutation dans l'arbre de travail du dépôt relu (§10.6 du mandat). J'ai vérifié que les six fichiers de `src/` ont les SHA-256 de sa référence d'avant mutation, et que les dix fichiers de tests ont ceux de sa campagne 3 : 6 × OK et 10 × OK. Ce que j'ai relu est donc exactement ce qu'il a testé.

## 1. Vérifications exécutées

| N° | Vérification | Commande (résumé) | Code | Résultat |
|---|---|---|---|---|
| V1 | Empreintes initiales | `sha256sum` des 17 fichiers non suivis et de `docs/mandates/README.md` | 0 | 18 empreintes relevées |
| V2 | État Git | `git status --porcelain -uall`, `git rev-parse HEAD origin/main`, `git branch --show-current` | 0 | conforme au tableau d'en-tête |
| V3 | Mandat = livrable 4 | `sed -n '551,990p'` de la consolidation v2, puis `diff` avec le mandat versionné | 0 | identiques, même SHA-256 `8ce8a21b…d686` |
| V4 | Ligne d'index du README | `git diff docs/mandates/README.md` ; `--numstat` | 0 | une seule ligne ajoutée (1/0) ; l'empreinte citée est celle du mandat ; l'empreinte de la consolidation citée est exacte |
| V5 | Diff C2 | dans ma copie : `git add -A docs src tests`, commit local, puis `git diff --name-status origin/main...HEAD` | 0 | 17 × `A` (fichiers autorisés par le §4) et 1 × `M` (`docs/mandates/README.md`) ; aucun `D` ni `R` |
| V6 | Chemins protégés | `git diff --stat origin/main HEAD -- .claude scripts .github CLAUDE.md docs/gameplay docs/decisions docs/references Bastion.slnx Directory.Build.props global.json src/Bastion.Client.Godot '*.csproj'` ; `git diff --name-status --diff-filter=MDRT origin/main HEAD -- src tests` | 0 ; 0 | sorties vides : aucun fichier existant de `src/` ni de `tests/` n'est touché. Arbres de `origin/main` : `src` `72aa7b3a…`, `tests` `15de6f09…` (§14) |
| V7 | Critère C4 | `LC_ALL=C.UTF-8 git grep -n -i -E "\b(double\|float\|decimal)\b\|Math\.\|MathF\.\|epsilon\|toleran\|toléran"` sur les 6 nouveaux fichiers de `src/` | 1 | aucune occurrence |
| V8 | Critère C13 | motif du §11 C13 sur les nouveaux fichiers de `src/`, hors `InternalsVisibleToTests.cs` | 1 | aucune occurrence. Le fichier exclu ne correspond qu'à cause de `InternalsVisibleTo` (« visib »). Autre recherche (R1–R5, S11, S12, MEC-, PA1-, « non décidé ») : seulement « occupant immobile Q », vocabulaire du mandat lui-même |
| V9 | Égalité structurelle et visibilité | `git grep` de `==`, `!=`, `Equals`, `GetHashCode`, `HashSet`, `Dictionary`, `Distinct`, `IndexOf` et des déclarations de types sur les nouveaux fichiers de `src/`, puis lecture | 0 | `==` et `!=` ne portent que sur des `int`, des `int?`, des énumérations ou des `Direction`. Toute comparaison de `Surd` ou de `Vec` passe par `CompareTo` ou `Sign`. Les 11 types ajoutés sont `internal`. Même contrôle dans les tests : aucun `Assert.Equal` sur `Surd`, `Rational` ou `Vec` |
| V10 | Isolation du code existant | `git grep -E "Collision\|StepGeometry\|TacticalMap\|MovementModel\|Turns\|PathSearch\|UnitBody\|MovementRules"` sur le noyau ; recherche des types du noyau dans le reste de `src/` | 1 | le noyau ne dépend que de `Surd`, `Rational`, `Vec`, `Box`, `Direction` et `RotationSense`. Seul un commentaire de `Footprint.cs:6` cite StepGeometry. Aucun code de production n'appelle le noyau |
| V11 | Compilation | `dotnet build` (copie sans `bin/` ni `obj/`) | 0 | 0 avertissement, 0 erreur |
| V12 | Tests | `dotnet test` | 0 | **141 tests, 141 réussis** (durée 53 s, 4 cœurs) |
| V13 | Base de comparaison | `git archive HEAD` de `origin/main`, puis `dotnet test` | 0 | **65 tests, 65 réussis**. Le lot ajoute donc exactement 76 tests (somme des `[Fact]` : 4 + 16 + 12 + 5 + 3 + 12 + 10 + 14 = 76) |
| V14 | Format | `dotnet format --verify-no-changes` | 0 | aucune sortie |
| V15 | Harnais | `bash scripts/harness/test-hooks.sh` | 0 | « 75 tests, 0 échec(s) » |
| V16 | Chaîne de la CI | `dotnet restore` ; `dotnet build --no-restore --configuration Release` ; `dotnet format --verify-no-changes --no-restore` ; `dotnet test --no-build --configuration Release` | 0 × 4 | 141 / 141 en 30 s |
| V17 | Client Godot | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --configuration Release` | 0 | 0 avertissement |
| V18 | Le client Godot ne voit pas le noyau | fichier sonde temporaire dans le client : `typeof(Bastion.Simulation.Movement.Geometry.ContactGeometry)`, puis build Release ; sonde retirée ensuite | 1 | `error CS0122: 'ContactGeometry' is inaccessible due to its protection level` |
| V19 | Traçabilité (C14, G-2) | commit local dans ma copie, puis `bash scripts/harness/check-simulation-trace.sh origin/main <fichier>`, avec quatre descriptions | 0 ; 1 ; 1 ; 1 | voir le détail sous le tableau |
| V20 | Encodage | `git diff --check origin/main` ; BOM, CRLF et fin de ligne finale des 18 fichiers | 0 | aucune anomalie : UTF-8 sans BOM, LF, saut de ligne final partout |
| V21 | Mutants | rejeu de 12 mutants du producteur et de 10 mutants à moi (§4) : `git apply`, `dotnet build`, `dotnet test --no-build --filter "FullyQualifiedName~Bastion.Simulation.Tests.Movement.Geometry"`, `git apply -R`, contrôle SHA-256 | voir §4 | SHA des sources restauré après chaque mutant (22 × « oui ») |
| V22 | Sondes du relecteur (copie seulement, non versionnées) | trois tests jetables : polygones convexes quelconques en statique et en translation, rotations contre des Q quelconques ou construits, point unique de P-CE1 (a) | 0 | 3 / 3 réussis (§2, MI-1 et MI-2) |
| V23 | Recherche exhaustive bornée pour M-14 | test jetable, 440 960 appels de `RotationOverlaps` sur des Q dont les arêtes sont portées par les rayons des coins, sans mutant puis sous M-14 | 0 ; 0 | 0 exception, résultats identiques (431 500 chevauchements dans les deux cas) |
| V24 | Empreintes finales | `sha256sum -c` des 18 empreintes du V1 ; `git status`, `git rev-parse HEAD`, `git stash list` | 0 | 18 × OK ; état inchangé |

**Détail du V19 : contrôle de traçabilité contre la base `origin/main`**

| Description de PR | Code | Sortie |
|---|---|---|
| contient seule sur sa ligne `Traçabilité simulation : TECHNIQUE — noyau géométrique exact interne (CT-08), sans gameplay ni appel depuis le moteur existant` | 0 | « Déclaration TECHNIQUE reconnue (contrôle syntaxique) » |
| `Traçabilité simulation : MEC-0005 — …` | 1 | « la décision du propriétaire n'est pas « acceptée » » |
| aucune déclaration | 1 | « déclaration absente » |
| déclaration en puce, entre backticks | 1 | « déclaration mal formée » |

Dans les quatre cas, les 6 fichiers listés comme fichiers de simulation sont exactement les nouveaux fichiers de `src/Bastion.Simulation/`.

## 2. Constats

### Bloquants

Aucun.

### Majeurs

Aucun.

### Mineurs

**MI-1 — Les tests de relation statique et de translation n'emploient que des polygones centralement symétriques. Une perte partielle de normales n'est donc détectée par aucun test.** (vérifié)

- **Localisation.**
  - Noyau : `src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs:33` (`Classify`) et `:81` (`Translate`).
  - Tests : `tests/Bastion.Simulation.Tests/Movement/Geometry/StaticRelationTests.cs` et `TranslationContactTests.cs`. Tous leurs Q, ainsi que les cas statiques ou de translation de `DegenerateCaseTests`, `LatticePropertyTests`, `MetamorphicTests`, `CollisionParityTests` et `KernelBoundaryTests`, sont des rectangles ou des pavés. Les triangles n'apparaissent qu'en rotation.
- **Constat.** Trois mutants que j'ai écrits survivent aux 100 tests filtrés :
  - R-05 : `Classify` ignore la première normale du second polygone ;
  - R-06 : `Translate` ignore la première normale de Q ;
  - R-07 : `Translate` ignore la première normale du mobile.

  Ils sont équivalents pour un polygone centralement symétrique, dont les normales vont par paires opposées. Ils ne le sont pas pour un polygone quelconque. Or le noyau accepte tout polygone convexe (§3 du mandat : « relation statique de deux polygones convexes ; translation d'un polygone convexe »).
- **Cas reproductible, vérifié contre le noyau livré et sous les mutants.** K₀ = [−300, 300]², v = (1500, 0), Q = triangle [(0, 700), (700, 0), (700, 700)], dont la première arête est l'hypoténuse x + y = 700.
  - Attendu, et rendu par le noyau livré : `Classify` = séparé dans les deux ordres ; T_∩ = [1/15, 2/3] ; T_o = ]1/15, 2/3[ ; T_c = {1/15, 2/3} ; `OverlapAtInfimum` = faux.
  - Sous R-05 : `Classify(K, Q)` = chevauchement, alors que `Classify(Q, K)` = séparé.
  - Sous R-06 : T_∩ = [−1/5, 2/3], T_c = {2/3} et `OverlapAtInfimum` = vrai, alors que K₀ et Q sont séparés à t = 0.
- **Le noyau lui-même est correct sur ce point (vérifié).** Ma sonde passe par `KernelCheck.Static` (O1 et O2, dans les deux ordres) et `KernelCheck.Translation` (O3, O4, formes de D-5′, NV-5 non compris). Sur 1 800 translations et 1 800 paires statiques de polygones convexes quelconques (3 à 6 sommets, coordonnées dans ℚ(√2), deux sens de parcours), elle ne trouve aucun désaccord. L'échantillon compte 558 translations avec chevauchement, 260 de contact seul et 164 contacts statiques. La même sonde tue R-05, R-06 et R-07.
- **Portée réelle.** Faible pour les usages prévus, puisque les unités et les obstacles de carte sont des rectangles. Mais la non-régression ne couvre pas le domaine déclaré du noyau.
- **Correction minimale proposée** (tests seulement, sans toucher `src/`) :
  1. Ajouter dans `TranslationContactTests` (ou `DegenerateCaseTests`) le cas du triangle ci-dessus, par `KernelCheck.Static` et `KernelCheck.Translation`.
  2. Si possible, ajouter une petite énumération déterministe de polygones non symétriques confrontée à O2 et O3.
  3. Relancer ensuite toute la campagne de mutation, comme l'exige le §10.6.

**MI-2 — P-CE1 (a), le « point unique », n'est pas affirmé par la suite.** (inspecté, puis vérifié par sonde)

- **Localisation.** `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactAssert.cs:565` (`CertifyInterior`).
- **Constat.** Le §10.3 du mandat demande de tester la « finitude et point unique (P-CE1) ».
  - Les certificats vérifient c + R_θ* o_j = w, w ∈ Q, |w − c|² = R², ainsi que O2 et `Classify` = contact.
  - Ils ne vérifient pas que K(θ*) ∩ Q = {w}.
  - Le noyau s'appuie pourtant sur cette propriété : `Merge`, `ContactGeometry.cs:375–400`, lève une exception en cas de contradiction.
- **Vérification de la propriété (vérifié).** Ma sonde a contrôlé 463 angles intérieurs, sur des Q tangents construits pour produire des types (i) et (ii) : à chacun, `ExactOracles.ClipConvex(pose, Q)` se réduit au seul point w.
- **Correction minimale proposée.** Dans `CertifyInterior`, ajouter `Assert.True(ExactOracles.ClipConvex(rotation.Pose(angle.Cos, angle.Sin), fixedShape).All(p => ExactOracles.SamePoint(p, point)))`.

### Observations

**OB-1 — Portée de `InternalsVisibleTo`** (`src/Bastion.Simulation/InternalsVisibleToTests.cs:3`).

- **Ce qui a été vérifié.**
  - L'attribut nomme l'assembly sans clé publique. `Bastion.Simulation` n'étant pas signée, l'amitié vaut pour toute assembly nommée `Bastion.Simulation.Tests`.
  - Aucun autre projet ne porte ce nom.
  - Le client Godot (assembly `Bastion.Client.Godot`, faute de `AssemblyName` explicite) ne voit pas le noyau : CS0122, V18.
  - Le test `KernelBoundaryTests.C3_AddedTypesAreInternal_AndTheOnlyFriendIsTheTestAssembly` contrôle qu'il n'existe qu'un seul ami.
- **Évaluation.**
  - Le risque de sécurité est nul en pratique. `internal` n'est pas une frontière de sécurité, puisque la réflexion y donne accès de toute façon, et un projet tiers devrait choisir délibérément ce nom.
  - L'effet réel est d'ordre architectural. Les tests voient désormais **tous** les types internes de la simulation, pas seulement le noyau : les nouveaux tests utilisent `Surd`, `Rational`, `Vec`, `Box` et `Collision`, ce que C5 et le mode commun exigent.
  - Les relectures antérieures qui constataient « aucun `InternalsVisibleTo` dans `src/` » (LOT-1D L53, LOT-1F L53, L257 et L405) ne valent plus sur ce point. Le §2 du mandat demande que le rapport du lot le signale.

**OB-2 — Qualification TECHNIQUE** (inspecté et vérifié).

- Le diff n'ajoute que des fonctions géométriques internes, pures et exactes, sans aucun appelant en production (V10).
- Il ne contient ni règle de jeu, ni état d'occupant, ni « non décidé », ni vocabulaire fonctionnel (V8).
- MEC-0005 et les registres sont intacts (V6). La ligne prévue est acceptée par le contrôle de la CI (V19).
- La qualification TECHNIQUE est exacte au regard du code. Elle repose sur la dérogation G-2, limitée à ce lot.

**OB-3 — Complétude de la liste des contacts.**

- La liste exacte attendue (`ExactOracles.ExpectedContacts`, `ExactOracles.cs:742`) est une seconde implémentation, écrite indépendamment, de la même énumération P-CE1 : candidats de types (i) et (ii), fusion, tri.
- Le code est indépendant ; la théorie est commune.
- Une erreur de P-CE1 elle-même, par exemple un contact d'un type non prévu, ne serait détectée que faiblement :
  - O5 ne tombe presque jamais sur un angle de ℚ(√2) irrationnel ;
  - O7 ne contrôle que la non-vacuité.
- C'est inhérent à la stratégie du §10 et acceptable, puisque P-CE1 a été démontré par CE et relu par RA. Le rapport du lot devrait le dire.

**OB-4 — Gardes défensives inatteignables** (`ContactGeometry.cs:124`, `:387`, `:491`).

- Ce sont trois `InvalidOperationException`, qui ne se déclencheraient qu'en cas de contradiction avec NV-1, P-CE1 (a) ou CE-1.
- Ce ne sont pas des réponses « non décidé » : ce sont des assertions d'invariants. Aucun test ni aucune sonde ne les a déclenchées (V22, V23).

**OB-5 — Durée de la suite.**

- Elle passe de 65 tests en moins d'une seconde à 141 tests, en 53 s en Debug et 30 s en Release sur 4 cœurs.
- Le temps sur un exécutant de CI à 2 cœurs n'est pas mesuré.

**OB-6 — Calibrages de C7, admis par le mandat** (« taille calibrée pour la CI et consignée au rapport »).

- C1 n'énumère que v = (W, 0) ; les trois autres directions ne sont couvertes que par un argument de symétrie.
- Le lemme L utilise 5 gabarits, dont les trois exigés.
- C3 (b) n'utilise que 3 gabarits.
- Ces choix sont consignés dans `LatticePropertyTests.cs:18–22` et doivent l'être aussi dans le rapport du lot.

**OB-7 — Ligne du README.**

- Elle déclare une provenance « document produit dans la session, hors des trois catégories ci-dessus », alors que la liste des provenances de l'en-tête n'en compte que trois. C'est transparent, et cohérent avec l'interdiction de toucher plus d'une ligne.
- Elle renvoie à `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`, qui n'existe pas encore et doit être ajouté sur la même branche.

**OB-8 — Commentaire daté.** `Footprint.cs:6` cite « StepGeometry, L124–138 ». La référence de lignes vieillira, mais c'est sans effet.

**OB-9 — Duplication voulue.**

- `Footprint.Frame` et les rangs des coins reprennent la convention de `StepGeometry.Offsets` sans l'appeler, comme l'exige l'isolation (§7).
- Une divergence future serait détectée par les tests de parité C5 et par `RotationContactTests.FootprintCornerRanks_…`.

## 3. Relecture du code contre le mandat (§5 à §9)

Toute la section est inspectée, ligne à ligne. Les points marqués (V…) sont en outre vérifiés par exécution.

- **Préconditions (§6).**
  - `ConvexPolygon` (`ConvexPolygon.cs:21–78`) rejette les polygones de moins de 3 sommets, les sommets alignés ou répétés, les contours croisés ou non convexes. Le critère « tous les autres sommets strictement du même côté de chaque arête, avec le même côté partout » est correct : il impose que la suite des sommets soit exactement l'enveloppe convexe parcourue dans l'ordre, sans trois sommets alignés.
  - `Footprint` rejette les demi-dimensions ≤ 0 et les caps hors énumération.
  - `Translate` rejette le vecteur nul, y compris un vecteur nul obtenu par calcul (test `C8_ZeroDisplacement_Throws`).
  - Les rotations rejettent `None`, une valeur hors énumération, un cap final égal au cap initial et une amplitude de 5 à 7 huitièmes.
- **Classify (D-4).** Le noyau utilise les normales réelles des deux polygones, calcule les normales extérieures pour les deux sens de parcours, applique la séparation stricte, puis la séparation large. Le résultat est symétrique par construction.
- **Translate (D-5′).**
  - Les bornes (q⁻ − k⁺)/s et (q⁺ − k⁻)/s sont ordonnées selon le signe de s.
  - Les contraintes de pente nulle sont correctes : C_n = ∅ si k⁻ > q⁺ ou k⁺ < q⁻ ; O_n = ∅ dans les cas larges ; le glissement correspond à C_n = ℝ et O_n = ∅.
  - Si α ≤ β, T_∩ = [α, β] ; si α < β, T_o = ]α, β[.
- **IntersectUnit** (`ExactInterval.cs:92–123`). Une borne ramenée à 0 ou à 1 devient fermée ; une borne qui vaut déjà 0 ou 1 garde son inclusion.
- **T_c = T_∩ ∖ T_o** (`ExactInterval.cs:200–246`). Le calcul utilise le lemme D-5′ et contrôle que T_o ∩ [0, 1] a les mêmes bornes que T_∩ ∩ [0, 1].
- **τ_o** (`ContactResults.cs:40–41`). τ_o = max(0, α) et `OverlapAtInfimum` = (α < 0), sous la condition `Overlaps`. C'est exactement 0 ∈ T_o, y compris pour un chevauchement dès t = 0 et pour α < 0 = β (le cas est testé : `BoundsExactlyAtZeroOrOne`).
- **RotationOverlaps (D-2).**
  - Pour chaque huitième, le noyau teste les poses extrêmes et les quatre secteurs ouverts selon la méthode CE-1 : une pièce d'aire nulle donne faux sans calcul de distance (`ContactGeometry.cs:285`), puis la condition est dist² < R².
  - J'ai refait le raisonnement de la version ouverte. La version fermée de D-2, plus un argument de Baire sur une boule de int K(θ) ∩ int Q, donne la version pour les intérieurs.
  - Le sens antihoraire est traité par l'échange des rayons (`:275`).
- **RotationContacts (P-CE1).**
  - L'énumération porte sur tout I, avec les décalages du cap initial.
  - cos θ* = o_j·(w − c)/R² et sin θ* = o_j × (w − c)/R².
  - Un angle est intérieur si sin est du signe de σ et, quand θ_f < π, si cos > cos θ_f (`:359`).
  - Le type (ii) exige 0 ≤ λ ≤ 1 et dist² = R².
  - Le dédoublonnage compare exactement (cos, sin), donne priorité à `CornerOnVertex` et lève une exception si deux points différents tombent au même angle.
  - Le tri se fait par cos décroissant (`:335`). Après fusion, les cos sont distincts, puisque le signe de sin est fixé.
  - Les poses extrêmes sont ajoutées par `Classify` : (1, 0) en premier et (cos θ_f, sin θ_f) en dernier.
- **Cas limites examinés.**
  - Orientation des sommets : les deux sens de parcours sont testés, y compris dans mes sondes.
  - Demi-tour : endCos = −1, et la condition se réduit au signe de sin.
  - Caps diagonaux : le facteur √2/2 est exact.
  - Pas de débordement possible, grâce à `BigInteger`.
  - Une frontière de huitième intérieure est traitée comme un angle intérieur (test `ContactAtAnIntermediateFortyFiveDegreeBoundary`).
- **Pureté.**
  - Aucun champ statique mutable, aucun cache, aucun préfiltre.
  - Les sommets sont copiés et les listes exposées en lecture seule.
- **Exclusions (§9 et point 7 de la demande).**
  - Aucun calcul de θ_o, d'intervalle d'angles de chevauchement, d'ordre des bloqueurs ni de racine hors de ℚ(√2).
  - Une rotation qui chevauche rend `Overlaps` = vrai et aucun angle (E-19 vérifié).
  - `Surd` et `Rational` n'ont pas de diff (V6).

Je n'ai trouvé aucun défaut du noyau.

Mes sondes (V22) élargissent le domaine au-delà des tests du lot, et elles concordent avec tous les oracles :

- 700 rotations : 72 avec chevauchement, 388 avec contacts (258 de type (ii) et 290 de type (i)), 240 libres. Elles portent sur des gabarits jusqu'à 3000 × 2, des centres dans ℚ(√2)², des Q quelconques ou construits tangents, et des angles de triplets pythagoriciens ou de 45°, 90° et 135°.
- 1 800 translations et 1 800 paires statiques de polygones quelconques.

## 4. Mutation (C12)

**Rejeu des mutants du producteur** dans ma copie, avec ses correctifs :

- la méthode est celle du §10.6 du mandat ;
- le filtre `FullyQualifiedName~Bastion.Simulation.Tests.Movement.Geometry` sélectionne 100 tests, car il inclut les 24 cas existants de `GeometryTests` ;
- après chaque mutant, le SHA-256 des sources est restauré.

| Mutant | Mutation | Code de `dotnet test` | Tests en échec | Verdict (identique au tableau du producteur) |
|---|---|---|---|---|
| M-03 | T_∩ rendu ouvert | 1 | 24 | tué |
| M-10 | `OverlapAtInfimum` ⟺ α ≤ 0 | 1 | 3 (dont `Section54_ContactAtZeroThenOverlap_AlphaIsZero`) | tué |
| M-13 | secteur `<= R²` | 1 | 19 | tué |
| M-14 | contrôle d'aire nulle supprimé | 0 | 0 | survivant, **équivalent** (voir plus bas) |
| M-15 | pose finale non contrôlée | 1 | 1 (`M15Case_OnlyTheFinalPoseOverlaps`) | tué |
| M-16 | type (i) `<= R²` | 1 | 1 (`ElongatedFootprint_ThreeEighths_…`) | tué |
| M-16b | type (ii) `<= R²` | 1 | 1 (même test) | tué |
| M-17 | test « pied ∈ arête » supprimé | 1 | 1 (`FootOutsideTheEdge_NoContactAtAll`) | tué |
| M-18 | σ·sin ≥ 0 accepté | 1 | 6 | tué |
| M-24 | axes figés {X, Y, D1, D2} | 1 | 1 (`M24Case_…`) | tué |
| M-07b | `Translate` : normales du mobile seules | 1 | 5 | tué |
| M-22b | rang des coins décalé aux caps diagonaux | 1 | 9 | tué |

**Mutants du relecteur** : correctifs écrits par moi, générés par remplacement exact d'une occurrence unique.

| Mutant | Mutation | Code | Tests en échec | Verdict |
|---|---|---|---|---|
| R-01 | `SweepOverlaps` : poses intermédiaires non contrôlées (`step == eighths &&`, `:248`) | 0 | 0 | survivant, équivalent selon mon argument (voir plus bas) |
| R-02 | `SectorOverlaps` : échange des rayons supprimé (`:275–278`) | 0 | 0 | survivant, **équivalent démontré** (voir plus bas) |
| R-03 | priorité donnée à `CornerOnEdge` dans `Merge` | 1 | 1 (`FootOnAVertex_IsReportedAsCornerOnVertex`) | tué |
| R-04 | `IntersectUnit` : `lower.Sign <= 0` | 1 | 3 | tué |
| R-05 | `Classify` : première normale du second polygone ignorée | 0 | 0 | **survivant non équivalent** (MI-1) |
| R-06 | `Translate` : première normale de Q ignorée | 0 | 0 | **survivant non équivalent** (MI-1) |
| R-07 | `Translate` : première normale du mobile ignorée | 0 | 0 | **survivant non équivalent** (MI-1) |
| R-08 | second découpage du secteur supprimé (rayon `to`) | 1 | 4 | tué |
| R-09 | contact à la pose initiale jamais rendu | 1 | 6 | tué |
| R-10 | type (i) désactivé | 1 | 9 | tué |

R-05, R-06 et R-07 sont tués par ma sonde (V22) et par le cas du triangle de MI-1, exécutés dans une copie distincte.

### Avis sur l'équivalence de M-14 (§9.4 du rapport des tests)

**Avis : je confirme l'équivalence au niveau de l'API.** Je n'ai trouvé aucun contre-exemple atteignable.

J'ai relu la démonstration pas à pas.

1. **c ∉ Q.** C'est exact. Il suffit même du seul contrôle de la pose initiale (`ContactGeometry.cs:240`), qui précède toute découpe de secteur : c ∈ int K(θ) pour toute pose.
2. **Découpe d'un polygone strictement convexe par un demi-plan fermé.**
   - L'hypothèse « sommets distincts, jamais trois alignés » est bien garantie par `ConvexPolygon` : chaque sommet est extrême, puisqu'il borne une arête dont la droite laisse tous les autres sommets strictement d'un côté.
   - Le croisement n'est ajouté qu'en cas de changement de signe strict (`:460`), comme le suppose la preuve.
   - Les trois cas (a), (b) et (c) sont corrects. En (a), la droite coupe int Q, faute de quoi elle serait une droite d'appui.
3. **Seconde découpe.**
   - Avec deux points a, b sur L1, un troisième point n'apparaît que s'ils sont strictement de part et d'autre de L2. La liste devient alors [a, x, x] : c'est exactement le morceau dégénéré qui déclencherait la garde. Le croisement x vaut L1 ∩ L2 = c ∈ [a, b] ⊂ Q, ce qui contredit le point 1.
   - Dans le cas d'aire non nulle, au plus deux sommets de P1 sont sur L2, ce qui ramène aux cas (a) à (c).
4. **Complément.** Même un mutant « sémantique », qui compterait comme chevauchement une pièce segment ou point à distance < R, resterait équivalent. Une telle pièce est portée par un rayon de coin, donc par une diagonale de K à une pose extrême du huitième. Ses points à distance < R sont intérieurs à K à cette pose, qui est déjà contrôlée. C'est ce qu'annonçait le tableau du mandat (« équivalent au niveau de `RotationOverlaps` »).
5. **Indice empirique (V23).** 440 960 rotations, contre des Q dont les arêtes sont portées par les rayons des coins ou par leur prolongement opposé, n'ont donné aucune exception sous M-14, avec des résultats identiques à ceux du témoin.

**Réserve de forme.** La démonstration n'existe aujourd'hui que dans le rapport du producteur des tests, hors dépôt. C12 exige qu'elle figure au rapport du lot.

### Équivalence de R-02 (démontrée)

- Pour une rotation antihoraire, from × to < 0. Sans l'échange, le coin angulaire calculé est W′ = {from × p ≥ 0, p × to ≥ 0}.
- On vérifie que W′ = −W, où W est le coin angulaire correct.
- Or −W est exactement le coin angulaire du coin opposé j + 2, puisque o_{j+2} = −o_j à tout cap, et le rayon est le même.
- L'ensemble des quatre secteurs d'un huitième est donc inchangé. Les réponses de `RotationOverlaps` et de `RotationContacts` sont identiques pour toute entrée.

### Équivalence de R-01 (argument du relecteur, non relu par un tiers)

- Montrons que tout point p d'une pose intermédiaire K(θ_m), à distance ρ de c, appartient à K(0), à K(θ_f) ou à un secteur fermé.
  - Si ρ ≤ b, p appartient à toutes les poses.
  - Si ρ > a, l'arc de p relatif à K contient une direction de coin à moins de 45°. Un des deux huitièmes voisins de θ_m, tous deux inclus dans I, fait passer cette direction de coin sur p : p est dans un secteur.
  - Si b < ρ ≤ a, l'angle relatif de p atteint une direction de coin en au plus deux huitièmes. Sinon, après un huitième, p est encore dans une pose d'extrémité de I, ou dans une pose intermédiaire depuis laquelle le huitième suivant franchit la direction de coin.
- L'argument de Baire passe ensuite aux intérieurs.
- Le contrôle des poses intermédiaires est donc redondant, comme la garde d'aire. Ce mutant n'appartient pas aux 24 du mandat.

### Affirmation du §9.2 sur M-16 (rectangle allongé, 135°)

**Elle est exacte (vérifiée par calcul et par exécution).**

- Directions des coins : ±β et 180° ± β, avec β = arctan(b/a).
- Les quatre secteurs de 135° laissent non balayés les cônes ]135° + β, 180° − β[ et ]315° + β, 360° − β[. Ces cônes sont non vides si et seulement si β < 22,5°, c'est-à-dire b/a < tan 22,5°.
- Pour 3000 × 1, le sommet (−300, 100) est à l'angle 161,6°, avec ρ² = 100 000 < R². La distance de ce point à l'axe de l'aiguille vaut au moins ρ·sin 18,4°, soit environ 100, très supérieure à b = 1/2, sur tout I : le point n'est donc jamais couvert.
- Sous M-16, cos = (ρ/R)·cos φ ≈ −0,2 > cos 135° fait accepter un faux angle.
- Pour θ_f ≤ 90° ou θ_f = 180°, un tel candidat place w dans un secteur ouvert : M-16 n'y est pas tuable par ce noyau, ce qui justifie l'ajout du cas 3000 × 1.
- Le test ajouté tue M-16 et M-16b dans mon rejeu.

## 5. Avis sur les critères C1 à C14

| Critère | Avis | État |
|---|---|---|
| C1 — Commandes | Localement, les quatre commandes rendent 0 (V11 à V15), ainsi que la chaîne de la CI en Release et la compilation du client Godot (V16, V17). La CI GitHub, y compris le contrôle fumée Godot headless, reste à observer après le push. `git fetch origin main` n'a pas été rejoué par moi. | vérifié localement ; CI non vérifiée |
| C2 — Diff | Seulement des `A` de fichiers autorisés, plus le `M` de `docs/mandates/README.md` (une ligne) (V5, V6). Le rapport du lot et cette relecture restent à ajouter. | vérifié |
| C3 — Visibilité | 11 types ajoutés, tous `internal`. Surface publique inchangée, aucun fichier existant modifié. Le client Godot ne voit pas le noyau (V9, V18). | vérifié |
| C4 — Exactitude | La recherche ne trouve rien (V7). `Surd.cs` et `Rational.cs` ont un diff vide. Seules les classes 1 à 4 sont calculées. | vérifié |
| C5 — Parité | Domaine complet du mandat : 6 gabarits × 8 caps, pavés de −2 à 2 cases (cases, murs de 1, 100 et 3001 mm, occupants N/S et E/W). 10 800 cas statiques, 43 200 translations et 86 400 rotations. La parité est présentée comme une non-régression seulement, et n'intervient dans aucun oracle. | vérifié (exécution), inspecté (domaine) |
| C6 — Cas exacts | Toutes les valeurs attendues correspondent au §1.14 de la v2 et aux §4.8, §5 et §6.3 de la contre-expertise : D-4 (écart 1500 − 1050√2), D-8 a à d, construction A, §5.2, §5.4, §5.5, E-19, R-1 (29/30 − √2/3, sommet (750, 800)), les deux cas à deux instants, ℚ insuffisant, sens antihoraire, normale de Q seule, T1K-70 et T1K-71, D-3, échange de K et Q. Les attendus sont écrits à la main ou recalculés par les oracles, jamais recopiés du noyau. | vérifié |
| C7 — Lemme de réseau | W ∈ {2, 4, 1500} ; gabarits 1×1, 3000×1 et 2120×2120 (avec 600×800 et 1100×1000 pour le lemme L) ; 8 × 8 orientations ; décalages de −3 à 3 ; contre-test R-1. Les calibrages sont admis et consignés (OB-6). Aucun échec. | vérifié |
| C8 — Pas de « non décidé » | E-19 rend `Overlaps` sans angle. Q segment, rotation de 225°, vecteur nul et `None` lèvent chacun une exception. Les énumérations de sortie sont fermées. | vérifié |
| C9 — Oracles indépendants | `ExactOracles.cs` n'appelle aucun type du noyau, ni `Collision`, ni `StepGeometry` (recherche et lecture). Le mode commun `Surd`/`BigInteger` est testé (`CommonMode_…`, calcul direct par encadrement de √2, raisonnement relu : correct). O7 ne reprend pas `DistanceSquaredToOrigin` : la distance au segment est réécrite par (a × b)²/\|d\|², et les pièces dégénérées sont traitées. Réserve OB-3 sur la complétude de O6. | vérifié et inspecté |
| C10 — Métamorphisme | NV-5 (a) à (e), dans les énoncés corrigés du §1.18 (indirectes : (cos, −sin) et j ↦ 3 − j ; demi-tour : (−cos, −sin, j + 2) et liste renversée), plus D-3, sur 432 translations et 768 rotations d'origine. | vérifié |
| C11 — Cas dégénérés | Les 13 points du §10.5 sont tous couverts par `DegenerateCaseTests` et `KernelBoundaryTests`. | vérifié |
| C12 — Mutation | 23 mutants tués sur 24 et M-14 équivalent, conclusion confirmée par mon rejeu de l'échantillon et par la relecture de la démonstration. Complément : 3 survivants non équivalents parmi mes mutants hors liste (MI-1). La démonstration de M-14 doit entrer au rapport du lot. | vérifié (échantillon de 12 sur 31), inspecté (le reste) |
| C13 — Indépendance vis-à-vis du gameplay | La recherche ne trouve rien (V8). Aucune dépendance à `TacticalMap`, `MovementModel` ni `Turns` (V10). | vérifié |
| C14 — Rapport, traçabilité, relecture | Traçabilité TECHNIQUE : la ligne prévue passe le contrôle de la CI (V19). Le rapport `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md` n'existe pas encore. Il doit contenir au moins : résumé, fichiers, sorties et codes, tableau des mutants avec la démonstration de M-14, correspondance énoncés–fonctions, calibrages, constats historiques sur `InternalsVisibleTo` devenus caducs, limites, non-vérifié. | partiellement vérifié |

## 6. Non vérifié

- **La CI GitHub**, dont la compilation Godot sur l'exécutant, le contrôle fumée headless et l'étape « Traçabilité simulation (PR) » sur la vraie description de la PR. Rien n'a été poussé.
- **Le rapport du lot** (`docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`), qui n'existe pas encore.
- **La vérité des énoncés mathématiques eux-mêmes** : D-2, CE-1, P-CE1, lemme L, C3, RA-1 à RA-7.
  - Je les ai relus là où le noyau en dépend (version ouverte de D-2, méthode des secteurs, intériorité des angles, D-5′).
  - Je ne les ai pas redémontrés intégralement.
  - Les tests et mes sondes les confrontent à des cas finis, ce qui ne constitue pas une preuve.
- **La validation B** (`L2B-VALIDATION-INDEPENDANTE.md`) n'a pas été lue. Je me suis fié à la consolidation v2 et au mandat, qui en intègrent les corrections.
- **19 mutants sur 31** de la campagne du producteur n'ont pas été rejoués : M-01, M-01b, M-02, M-04 à M-09, M-08b, M-11, M-12, M-14b, M-19 à M-23 et M-23b. J'ai seulement lu leurs correctifs dans l'index et le tableau de son rapport.
- **L'équivalence de R-01** : c'est mon propre argument, non relu par un tiers.
- **La durée de la suite** sur un exécutant à 2 cœurs.
- **`git fetch origin main`** : je ne l'ai pas rejoué. `origin/main` = `6b5fb1a` est l'état local relevé.
- **L'effet de `InternalsVisibleTo` sur l'assembly de référence** de `Bastion.Simulation`, qui inclut les membres internes et peut provoquer des recompilations du client : non mesuré.

## 7. Avis final

**Favorable sous réserves.**

Le noyau est conforme au mandat, exact, pur, interne et isolé du moteur existant. Je n'y ai trouvé aucun défaut, y compris sur un domaine élargi par mes sondes. Les tests sont sérieux et leurs oracles réellement indépendants. Les valeurs de C6 sont exactes. Pour M-14, l'équivalence est confirmée.

Réserves, aucune bloquante :

1. **MI-1.** Ajouter au moins un cas statique et de translation avec un polygone non centralement symétrique (le triangle proposé), puis relancer toute la campagne de mutation. À défaut, le coordinateur doit accepter explicitement cette limite de couverture.
2. **MI-2.** Affirmer le point unique de P-CE1 (a) dans `CertifyInterior`. Correction recommandée, d'une ligne.
3. **C14.** Rédiger le rapport du lot avec le contenu listé au §5, en particulier la démonstration de M-14, les calibrages et le constat sur `InternalsVisibleTo`, et l'ajouter sur la branche avec cette relecture.
4. **C1.** Constater la CI au vert sur la PR brouillon, y compris les étapes Godot et « Traçabilité simulation (PR) », avant toute conclusion de validation.

## 8. Relecture ciblée des corrections de MI-1 et MI-2 (complément)

Mêmes règles que pour les §1 à §7 :

- lecture seule du dépôt relu, avec `GIT_OPTIONAL_LOCKS=0` pour Git ;
- toutes les exécutions dans deux copies neuves hors dépôt, faites après les corrections ;
- aucun commit, stash, reset, checkout ou clean dans le dépôt relu.

### 8.1 Objet et intégrité

- **Empreintes de départ** (SHA-256 des 17 fichiers non suivis et de `docs/mandates/README.md`). Par rapport à ma première relecture, seuls trois fichiers ont changé, et leurs empreintes sont exactement celles annoncées par le coordinateur :
  - `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactAssert.cs` : `b3ddeb32…c0dc` ;
  - `StaticRelationTests.cs` : `eb869dc7…bda0` ;
  - `TranslationContactTests.cs` : `e3696d57…a467`.

  Les six fichiers de `src/`, le mandat, le README et les sept autres fichiers de tests sont inchangés (`diff` des deux relevés).
- **Empreintes de fin.** `sha256sum -c` des 18 nouvelles empreintes : **18 × OK**. `HEAD` vaut toujours `6b5fb1a25e242908c29406fe6675d5631d9bc00f`, la branche est `claude/lot-1m-noyau-geometrique-ct08`, `git status` liste les mêmes 18 entrées, et il n'y a aucun stash.

### 8.2 Vérifications exécutées

| N° | Vérification | Commande (résumé) | Code | Résultat |
|---|---|---|---|---|
| W1 | Diff des trois fichiers | `diff -u` entre les versions de ma première relecture et les nouvelles | 1 (différences attendues) | `ExactAssert.cs` : 39 lignes ajoutées, 0 retirée. `StaticRelationTests.cs` : 36 ajoutées, 1 retirée. `TranslationContactTests.cs` : 50 ajoutées, 1 retirée. Dans les deux derniers, la ligne retirée est la déclaration de classe, remplacée par un constructeur principal qui reçoit `ITestOutputHelper`. Aucun test retiré, aucune assertion affaiblie |
| W2 | Compilation | `dotnet build` (copie neuve, sans `bin/` ni `obj/`) | 0 | 0 avertissement, 0 erreur |
| W3 | Tests | `dotnet test --logger "console;verbosity=detailed"` | 0 | **144 tests, 144 réussis** (141 + 3), en 1 min 20 s |
| W4 | Format | `dotnet format --verify-no-changes` | 0 | aucune sortie |
| W5 | Harnais | `bash scripts/harness/test-hooks.sh` | 0 | « 75 tests, 0 échec(s) » |
| W6 | Release, comme la CI | `dotnet build --configuration Release` ; `dotnet test --no-build --configuration Release` | 0 ; 0 | 144 / 144 en 18 s |
| W7 | Encodage des trois fichiers | BOM, CRLF, saut de ligne final, espaces en fin de ligne | — | aucune anomalie |
| W8 | Mutants R-05, R-06, R-07, M-14, R-01 et R-02 contre les nouveaux tests | même méthode qu'au V21 (`git apply`, build, `dotnet test --no-build` filtré, `git apply -R`, SHA des sources) ; 103 tests filtrés | voir 8.4 | SHA des sources restauré après chaque mutant (6 × « oui ») |
| W9 | MI-2 : l'assertion est-elle atteinte, et discrimine-t-elle ? | deux mutants **de test**, dans une autre copie neuve, puis restauration du fichier (SHA `b3ddeb32…` contrôlé) | 1 ; 1 | voir 8.3 |

### 8.3 MI-2 : point unique de P-CE1 (a)

L'assertion figure dans `CertifyInterior`, à `ExactAssert.cs:582–588` (vérifié).

- **Contenu.** Pour chaque angle intérieur rendu, l'assertion construit la pose K(θ*) par l'oracle (`rotation.Pose`). Elle découpe ensuite exactement par O2 dans les deux ordres : `ClipConvex(pose, Q)` puis `ClipConvex(Q, pose)`. Elle exige un morceau non vide dont tous les points valent w.
- **Exactitude de l'assertion.**
  - K(θ*) ∩ Q = {w} équivaut à « le découpage exact du convexe K(θ*) par Q rend une liste non vide réduite au point w ». Sutherland–Hodgman exact rend la frontière de l'intersection, qui vaut {w} répété ou est vide.
  - Faire la vérification dans les deux ordres ajoute une redondance sans risque.
  - Elle n'utilise que l'oracle ; aucun type du noyau n'intervient.
- **Elle est atteinte (vérifié).** Le mutant de test T-A remplace la condition par `false`. Il fait échouer **16 tests** du filtre, tous avec le message « P-CE1 (a), K(θ*) ∩ Q ≠ {w} ». Le chemin est donc exécuté par 16 tests.
- **Elle discrimine (vérifié).** Le mutant de test T-B découpe, dans ce seul bloc, la pose de l'angle miroir (cos, −sin) au lieu de (cos, sin). Il fait échouer **11 tests**, tous sur cette même assertion, car les autres certificats restent justes.
  - Les 5 autres tests atteints passent sous T-B, et c'est attendu : dans leurs configurations symétriques, la pose miroir touche aussi Q au seul point w. Par exemple en D-8 a, R_{−θ*}(300, 400) = (500, 0).
- **Avis : MI-2 est corrigé.**

### 8.4 MI-1 : polygones non centralement symétriques

**Cas du triangle** : `TranslationContactTests.MI1_ReviewerTriangle_NonSymmetricFixedShape_TwoIsolatedContactInstants`.

- Données : K₀ = [−300, 300]², v = (1500, 0), Q = [(0, 700), (700, 0), (700, 700)], dont la première arête est l'hypoténuse.
- Les attendus sont écrits à la main et sont exacts : je les avais calculés indépendamment au §2.
  - Séparation au repos.
  - T_∩ = [1/15, 2/3] et T_o = ]1/15, 2/3[, sur ℝ comme sur [0, 1].
  - T_c = {1/15, 2/3}, deux instants isolés.
  - τ_o = 1/15 et `OverlapAtInfimum` = faux.
- Le commentaire justifie les deux bornes : le coin (300 + 1500t, 300) atteint x + y = 700 en t = 1/15, et l'arête x = −300 + 1500t atteint x = 700 en t = 2/3.
- Le cas passe par `KernelCheck.Static` (O2 dans les deux ordres) et par `Case`, c'est-à-dire `KernelCheck.Translation` (O3, O4 avec O2 et `Classify` à chaque instant échantillonné, formes de D-5′) puis `SwapAndReverse` (NV-5 (a)(b), chaque variante repassant par les oracles).

**Énumérations** :

- `Shapes.NonSymmetricVariants()`, à `ExactAssert.cs:663–689` ;
- `StaticRelationTests.NonSymmetricPolygons_StaticEnumeration_KernelAgreesWithO2InBothOrders` ;
- `TranslationContactTests.NonSymmetricPolygons_TranslationEnumeration_KernelAgreesWithO3AndO4`.

Leur couverture :

- **Formes.** Deux triangles et deux pentagones, tous non centralement symétriques. J'ai vérifié par produits vectoriels que le pentagone P1 est strictement convexe.
  - T3 a des sommets à partie en √2 non nulle : (300 + 100√2, 0) et (50, 200√2).
  - P2 = R₄₅·P1.
- **Variantes.** Chaque base est déclinée dans les deux sens de parcours et pour toutes ses permutations circulaires. Chaque arête est donc la première, et porte la première normale, dans au moins une variante, en position de mobile comme de Q. Au total : 6 + 6 + 10 + 10 = 32 variantes.
- **Statique** :
  - 1 024 paires, contrôlées par O2 dans les deux ordres et par la symétrie du noyau. Sortie : 613 paires séparées, 411 chevauchements.
  - 136 contacts sommet/sommet, attendus littéralement : Q = 2p − K, symétrique de K par son sommet p, ne rencontre K qu'en p, puisque le cône tangent en p est saillant.
- **Translation** : 1 024 translations, contrôlées par O3 et O4. Elles comptent 675 chevauchements et 13 contacts seuls ; les vecteurs incluent un déplacement dans ℚ(√2).
- **Origine des attendus.** Aucun attendu n'est recopié du noyau. Ceux des énumérations sont calculés par les oracles. Ceux du triangle et des contacts par symétrie sont littéraux. Le bloc ajouté ne référence aucun type du noyau.

**Mutants (vérifié, W8)**

| Mutant | Code | Tests en échec (103 filtrés) | Verdict |
|---|---|---|---|
| R-05 (`Classify` sans la première normale du second polygone) | 1 | 3 : énumération statique, triangle, énumération de translation | **tué** |
| R-06 (`Translate` sans la première normale de Q) | 1 | 2 : triangle, énumération de translation | **tué** |
| R-07 (`Translate` sans la première normale du mobile) | 1 | 2 : triangle, énumération de translation | **tué** |
| M-14 (contrôle d'aire nulle supprimé) | 0 | 0 | survit ; **toujours équivalent**, puisque le noyau n'a pas changé et que l'argument du §4 ne dépend pas des tests |
| R-01 (poses intermédiaires non contrôlées) | 0 | 0 | survit ; équivalent (8.5) |
| R-02 (échange des rayons supprimé) | 0 | 0 | survit ; équivalent (§4) |

Ces verdicts concordent avec la campagne 4 du producteur (41 mutants), que j'ai seulement lue pour les 35 autres mutants.

**Observation (sans gravité).** Dans l'énumération statique, les contacts entre polygones non symétriques ne sont que de type sommet/sommet. Les contacts sommet/arête et arête/arête de ces polygones restent néanmoins contrôlés aux bornes des intervalles de translation, par O4 avec O2 et `Classify` : 675 translations avec chevauchement ont des bornes qui sont des instants de contact.

**Avis : MI-1 est corrigé.**

### 8.5 Avis sur R-01 (§9.6 du rapport des tests) et sur R-02 (§9.5)

**R-01 : la démonstration du producteur est juste, et meilleure que mon argument du §4.** Je l'ai relue pas à pas.

- **L'équivalence de départ est exacte.** p ∈ K(θ) ⟺ ψ − θ ∈ A_ρ, où A_ρ est l'ensemble des directions de K(0) à la distance ρ, car K(θ) = c + R_θ K₀.
- **La description de A_ρ est exacte, avec a ≥ b.**
  - Si ρ ≤ b, A_ρ est le cercle entier.
  - Si b < ρ ≤ a, A_ρ est fait de deux arcs |sin φ| ≤ b/ρ, qui contiennent ±γ et π ± γ, car sin γ = b/R ≤ b/ρ.
  - Si a < ρ ≤ R, A_ρ est fait de quatre arcs [arccos(a/ρ), arcsin(b/ρ)] et leurs symétriques, qui contiennent chacun une direction de coin, car cos γ = a/R ≤ a/ρ et sin γ ≤ b/ρ.
  - Dans les deux derniers cas, chaque composante est un arc propre, de longueur inférieure à π.
- **L'argument de connexité est correct sur le cercle.**
  - L'arc parcouru T = [ψ − θ_f, ψ] est fermé et de longueur au plus π.
  - La composante J contient ψ − θ_m, intérieur à T, et une direction de coin φ_j.
  - Si φ_j ∈ T, le coin j passe par la direction de p, à une distance ρ ≤ R : p est dans le secteur fermé de ce coin, sur le huitième correspondant.
  - Sinon, le sous-arc de J qui joint ψ − θ_m à φ_j sort de T, donc contient une extrémité de T : p ∈ K(0) ou p ∈ K(θ_f).
- **Le passage aux intérieurs est correct.** Un ouvert non vide contenu dans une réunion finie de fermés rencontre l'intérieur de l'un d'eux. Le noyau détecte alors ce fermé, par `Classify` pour K(0) ou K(θ_f), qui restent contrôlées sous R-01, ou par la version ouverte de CE-1 pour un secteur.
- **`RotationContacts` est bien inchangé.** Il ne lit les poses intermédiaires qu'à travers ce booléen.
- **Remarques.**
  1. La démonstration établit en fait l'inclusion de toute pose K(θ), θ ∈ I, dans K(0) ∪ K(θ_f) ∪ secteurs fermés. C'est l'identité D-2 étendue à plusieurs huitièmes, sans les poses intermédiaires. Ces contrôles sont donc redondants dans le noyau, ce qui ne constitue pas un défaut.
  2. Comme le dit le producteur, elle repose sur la correction de CE-1 dans le noyau. Ce point a été relu au §3 et confronté aux oracles.
  3. Statut : démonstration du producteur, relue par moi. **Avis : R-01 est équivalent au niveau de l'API.**

**R-02 : le résumé du §9.5 est fidèle à ma démonstration du §4, et sa vérification est juste.**

- Si p ∈ W′, alors −p ∈ W, et réciproquement.
- W′ est le coin de 45° opposé, et non le coin rentrant.
- o₀ = −o₂ et o₁ = −o₃ (`Footprint.cs:48–51`).
- **Avis : R-02 est équivalent.**

### 8.6 Nouveaux constats

**Aucun nouveau constat bloquant, majeur ni mineur.**

Observations :

1. **Durée de la suite** (complète l'OB-5). 144 tests en 1 min 20 s en Debug, avec le journal détaillé, et en 18 s en Release, sur 4 cœurs.
2. **Contacts statiques non symétriques** limités au type sommet/sommet (8.4), compensés par les contrôles O4 aux bornes des translations.
3. **Mutants R-01 à R-10.** Ils ne figurent pas dans la liste du mandat. Le producteur les a intégrés à sa campagne 4. Le rapport du lot devrait reprendre les démonstrations de M-14, R-01 et R-02.

### 8.7 Avis final actualisé

**Favorable sous réserves.** Il ne reste que des réserves de procédure, aucune technique.

- MI-1 et MI-2 sont corrigés par des ajouts de tests seulement :
  - aucun fichier de `src/` n'a changé ;
  - aucun test n'a été retiré ni affaibli ;
  - R-05, R-06 et R-07 sont désormais tués ;
  - l'assertion du point unique est atteinte et discriminante.
- M-14, R-01 et R-02 restent les seuls survivants, et tous trois sont équivalents.

Réserves restantes, reprises du §7 :

1. **C14.** Rédiger le rapport du lot, avec :
   - les démonstrations d'équivalence de M-14, R-01 et R-02 ;
   - les calibrages de C7 ;
   - le constat sur `InternalsVisibleTo`, qui rend caducs les constats historiques ;
   - le tableau complet des 41 mutants.

   L'ajouter sur la branche avec cette relecture.
2. **C1.** Constater la CI au vert sur la PR brouillon, y compris les étapes Godot et « Traçabilité simulation (PR) ». Cette relecture ne l'a pas vérifié.

Ce complément ne valide ni le commit ni la publication.
