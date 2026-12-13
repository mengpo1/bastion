# LOT-1U — Démonstrations géométriques de l'étude des déplacements dans les postures

**Date :** 13 décembre 2026. **Étude :** `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md`, §3, qui cite ces démonstrations sous les noms Dém. 1 à Dém. 9. **Base :** `main` à `c032a58` ; les lignes de code citées y ont été relevées, et les chemins sont relatifs à `src/Bastion.Simulation/`.

> Ces démonstrations ont été écrites par l'étude géométrique du LOT-1U ; leur relecture est rapportée au §12 de l'étude et dans `LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-RELECTURE.md`. Elles ne décident rien. Les calculs exacts et le banc du noyau réel qui les accompagnent ont tourné hors du dépôt et n'y sont pas conservés. Ils illustrent les énoncés et y cherchent des contre-exemples, mais ne prouvent rien.

**Notations.** K est un polygone convexe d'intérieur non vide : l'emprise de départ, à cap fixe, pivot décalé ou non. v ∈ ℝ², K(t) = K + t·v pour t ∈ [0, 1], et S = ⋃ₜ K(t). B est un convexe fermé d'intérieur non vide : pavé d'obstacle ou emprise d'un occupant. *Chevauchement* signifie int ∩ int ≠ ∅ ; le contact seul n'en est pas un (A-5). Pour un rectangle de demi-largeur a et de demi-profondeur b, dont le centre est à pivot + o·face, les coins valent pivot + (o ± b)·face ± a·droite. **HD** : le pivot est intérieur au corps, |o| < b. `UnitBody` l'impose (2|o| < D) et `Footprint` le vérifie (`Movement/Geometry/Footprint.cs`, l. 58-62). Pour le couché : a = 300, b = 900, o = −750.

Mouvements : *translation orthogonale* (de centre de case à centre de case voisine par un côté) ; *pas en L* (deux translations orthogonales par le centre d'une case intermédiaire, A2) ; *diagonale droite* (une seule translation de centre à centre en diagonale, non employée par le moteur) ; *rotation sur place* ou *sur la tête* (pivot fixe) ; *rotation et translation simultanées*.

## Dém. 1 — Volume balayé par une translation, et équivalence des chevauchements

**Énoncé.** (i) S = K ⊕ [0, v] = conv(K ∪ (K + v)). (ii) Il existe t ∈ [0, 1] tel que int K(t) ∩ int B ≠ ∅ si et seulement si int S ∩ int B ≠ ∅.

**Preuve.** (i) La première égalité est la définition de la somme de Minkowski. K ⊕ [0, v] est convexe, comme somme de convexes, et contient K et K + v ; il contient donc leur enveloppe convexe. Réciproquement, k + t·v = (1 − t)·k + t·(k + v) appartient à cette enveloppe.
(ii) Sens direct : int K(t) est un ouvert inclus dans S, donc dans int S. Réciproque : soit U = ⋃ₜ int K(t), qui est ouvert. K étant convexe d'intérieur non vide, il est l'adhérence de son intérieur. Tout point k + t·v de S est donc limite de points de U, et S ⊂ adh(U). L'ouvert O = int S ∩ int B est non vide et inclus dans adh(U) ; or un ouvert non vide inclus dans l'adhérence de U rencontre U. Il existe donc t et x ∈ int K(t) ∩ int B. ∎

**Portée.** Aucune hypothèse n'est faite sur v, orthogonal ou diagonal, ni sur la place du pivot dans K. Cela justifie, au sens des intérieurs, le commentaire de `StepGeometry.TranslationIsFree` (`Movement/Geometry/StepGeometry.cs`, l. 80 : « l'enveloppe convexe des deux emprises extrêmes »). C'est aussi le pont entre ce test et D-5′, qui cherche un instant t. Éprouvé : sur 12 160 contrôles du banc (D-5′ du noyau, mobiles debout et couché, huit déplacements), le résultat coïncide avec le test d'enveloppe de l'oracle exact.

## Dém. 2 — Complétude des axes séparateurs, et défaut de la diagonale droite

**Lemme (axes séparateurs, forme faible).** Soient P et Q des polygones convexes d'intérieurs non vides. int P ∩ int Q = ∅ si et seulement s'il existe une normale n d'une arête de P ou de Q telle que max_P n·x ≤ min_Q n·x, ou max_Q n·x ≤ min_P n·x.

**Preuve.** Réciproque : avec c = max_P n·x, les demi-plans ouverts {n·x < c} et {n·x > c} contiennent int P et int Q. Sens direct : D = P ⊕ (−Q) est un polygone convexe dont les normales d'arêtes figurent parmi celles de P et de Q, car les arêtes d'une somme de Minkowski sont celles des termes, triées par angle.

Pour des convexes d'intérieurs non vides, int(A ⊕ B) = int A ⊕ int B. En effet, soit z ∈ int(A ⊕ B), et c = a₀ + b₀ avec a₀ ∈ int A et b₀ ∈ int B. Pour δ > 0 assez petit, z′ = z + δ(z − c) appartient encore à A ⊕ B ; écrivons z′ = a′ + b′. Alors z = (a′ + δa₀)/(1 + δ) + (b′ + δb₀)/(1 + δ). Chaque terme est une combinaison convexe d'un point de l'ensemble et d'un point intérieur, avec un poids non nul, donc un point intérieur. L'autre inclusion est immédiate.

Il vient int D = int P − int Q, et 0 ∈ int D équivaut à int P ∩ int Q ≠ ∅. Si les intérieurs sont disjoints, 0 ∉ int D. D est l'intersection des demi-plans {n_e·z ≤ h_e} de ses arêtes, donc une arête e vérifie h_e ≤ 0, c'est-à-dire max_P n_e·x − min_Q n_e·y ≤ 0, et n_e est, au signe près, normale à une arête de P ou de Q. ∎

**Application.** D'après la Dém. 1, S = K ⊕ [0, v]. Ses normales sont celles de K (face, droite) et celles du segment (± perp(v)) ; celles d'un pavé sont X et Y. **L'ensemble {face, droite, perp(v), X, Y} est donc complet**, les signes étant indifférents puisque le minimum et le maximum sont comparés. Le noyau teste {face, droite} (`StepGeometry.Axes`, l. 160-164), plus X et Y (`Movement/Geometry/Collision.cs`, l. 20). Trois cas :
- v orthogonal : perp(v) est X ou Y. L'ensemble est complet quels que soient le cap et le décalage. C'est l'argument de la relecture de `MEC-0003` (`docs/reviews/MEC-0003-IMPLEMENTATION-LOT1-RELECTURE-2026-11-21.md`, §4.2), qui ne porte que sur des directions d'arêtes ;
- v diagonal et cap diagonal : la face vaut (± √2/2, ± √2/2), donc v est parallèle à la face ou à la droite, et perp(v) à l'autre. L'ensemble est complet ;
- v diagonal et cap cardinal : perp(v) ∥ (1, ± 1) manque. **L'ensemble est incomplet.**

**Erreur d'un seul côté.** Un sous-ensemble d'axes ne peut produire que des refus à tort, jamais une acceptation à tort. En effet, s'il trouve un axe séparateur, la réciproque du lemme vaut pour tout axe, et les intérieurs sont disjoints ; sinon, il annonce un chevauchement. ∎

**Contre-exemple exact**, confirmé par le noyau réel sur le banc. Corps centré de 1 600 × 1 600 (gabarit d'essai, pas un profil du jeu), cap N (face = −Y, droite = X), v = (1 500, −1 500), B = [−2 250, −750] × [−3 750, −2 250]. Sur X, S couvre [−800, 2 300] et B couvre [−2 250, −750] : recouvrement de 50. Sur Y, S couvre [−2 300, 800] et B couvre [−3 750, −2 250] : recouvrement de 50. Sur (1, 1), min_S(x + y) = −1 600 et max_B(x + y) = −3 000 : séparation de 1 400, soit 700√2 ≈ 989,9 mm sur la normale unitaire. Le cas est libre, et le noyau répond « bloqué ».

**Portée actuelle.** Le contrat de `Collision.ConvexOverlapsBox` (l. 12-17) demande les normales des arêtes non parallèles aux axes. Le moteur ne translate que le long d'un côté de case : pas orthogonal (`Movement/MovementModel.cs`, l. 249), branches du pas en L (l. 286) et portions de la détection physique (`Battle/PhysicalDetection.cs`, l. 82). Le contrat y est respecté, et le défaut est sans effet aujourd'hui. `TranslationIsFree` annonce une case voisine orthogonale (l. 78-79) sans le vérifier.

**Arithmétique du correctif.** perp(v) = (−v_y, v_x) est un vecteur entier. Les projections de points de ℚ(√2) sur un axe entier restent dans ℚ(√2), et la comparaison emploie le signe exact de `Surd`. Il n'y a ni racine ni tolérance nouvelle.

## Dém. 3 — Préfiltres et bords de carte, pour tout segment et tout décalage

**(a) `StepGeometry.Near` (l. 126-133).** La distance au pivot est convexe : elle atteint donc son maximum en un sommet de l'emprise. Avec les coins ci-dessus, |coin − pivot|² = a² + (o ± b)², d'où R_max² = max(a² + (b + o)², a² + (b − o)²) : c'est la portée calculée par le constructeur (l. 26-37). Pour le couché, 300² + 1 650² = 2 812 500, soit 1 677,05². Tout point z de K(t) vérifie |z − p(t)| ≤ R_max, et le pivot p(t) reste dans le pavé qui englobe les deux centres. Si l'écart g = B.minX − max x est strictement positif et que g² ≥ R_max², alors S ⊂ {x ≤ B.minX}, qui ne rencontre pas int B. Il en va de même dans les trois autres directions. Le préfiltre est donc sûr pour toute translation, droite ou diagonale, et pour tout décalage. Il est serré, car la borne est atteinte en un coin, et se calcule dans ℚ. ∎

**(b) `UnitOccupants.Reach` et `Bounds` (`Battle/UnitFootprints.cs`, l. 219-233), en demi-millimètres.** Reach = W + D + 2|o| = 2(a + b + |o|), et R_max = √(a² + (b + |o|)²) ≤ a + b + |o|, donc 2·R_max ≤ Reach. Le pavé du mobile, formé des deux centres ± Reach, contient S ; celui de l'occupant contient son emprise. Si les pavés ne se rencontrent pas au sens de `Box2.Meets` (inégalités strictes, l. 241-242), leurs intérieurs sont disjoints, donc aussi ceux des ensembles qu'ils contiennent. L'élimination est sûre, y compris en diagonale. Elle est prudente : 1 950 mm contre 1 677,05 pour le couché. ∎

**(c) Bords (`StepGeometry.cs`, l. 217-228).** La marge vaut m = W + D + case. On a R_max ≤ a + b + |o| < W/2 + D, car |o| < D/2, donc R_max < m. Les pivots restent dans la carte M, un rectangle convexe qui contient les centres et les segments qui les joignent. Soit z ∈ int S hors de M, par exemple z.x < minX. Alors minX − m < z.x, et minY − m < z.y < maxY + m, donc z ∈ int(pavé W) : chevauchement. Réciproquement, si int S ⊂ M, aucun pavé de bord n'est touché. Le traitement des bords est donc exact pour toute translation et pour le couché. ∎

## Dém. 4 — Suite de mouvements

**Énoncé.** Soit un mouvement M = M₁ ; … ; M_k, où chaque Mᵢ est une translation ou une rotation de domaine Tᵢ, les poses de jonction étant communes. M chevauche B si et seulement si l'un des Mᵢ chevauche B. Donc libre(M) = ∧ libre(Mᵢ), et la décision est exacte dès que chaque prédicat l'est.

**Preuve.** « M chevauche B » signifie qu'il existe un instant de la concaténation T₁ ∪ … ∪ T_k où l'intérieur de la pose rencontre int B. Cet instant appartient à l'un des Tᵢ. ∎

**Conséquences.** Aucune enveloppe globale n'est requise (B3-04). Le premier i en échec, dans l'ordre, est la portion révélée (M6-C12). Le contact à l'instant initial, exclu pour la première portion seulement (`PhysicalDetection.cs`, l. 117), se traite portion par portion, comme aujourd'hui.

## Dém. 5 — L'agenouillé et le debout ont la même géométrie plane

**Énoncé.** Pour toute carte, tout ensemble d'occupants, toute case et tout cap, les prédicats de déplacement donnent le même résultat pour `UnitBody(600, 600, 1800)` et pour `UnitBody(600, 600, 1200)`.

**Preuve, par inspection du flux de données.** `StepGeometry`, `Collision`, `ContactGeometry`, `Footprint`, `UnitFootprints`, `MovementModel` et `PhysicalDetection` ne lisent du corps que `WidthMm`, `DepthMm` et `ForwardOffsetMm`. La recherche de `HeightMm` dans ces fichiers donne 0 occurrence ; `BattleWalk` (l. 361) le recopie dans le `UnitBody` d'un occupant, qui ne s'en sert pas. Les deux profils ont (W, D, o) = (600, 600, 0) (`tests/Bastion.Simulation.Tests/Battle/ObservationScenario.cs`, l. 102-104 ; copie du client, l. 104-106). Chaque prédicat est une fonction des mêmes arguments. ∎

**Réserve.** L'énoncé ne tient que tant que ces profils et ce flux restent inchangés, et qu'aucun obstacle de hauteur partielle ne contraint le déplacement : aujourd'hui, la hauteur d'un bloc ne sert qu'à la ligne de vue (`docs/gameplay/GAMEPLAY-DECISIONS.md`, l. 1247).

## Dém. 6 — Les contrôles topologiques sont impliqués par les contrôles physiques (sous HD)

(i) **Case d'arrivée infranchissable.** L'emprise d'arrivée contient le centre c de la case dans son intérieur (HD), et le pavé de la case aussi : chevauchement.
(ii) **Mur sur l'arête traversée** par un segment orthogonal. À t = 1/2, le pivot est au milieu de l'arête. Un disque autour de ce point est inclus dans int K(1/2) (HD). Le pavé du mur, sur toute la longueur de l'arête et d'épaisseur strictement positive, contient ce milieu dans son intérieur : chevauchement.
(iii) **Case hors carte.** Le pivot d'arrivée est le centre d'une case voisine hors de M, à 750 mm du bord. Il est donc intérieur au pavé de bord, dont la marge m = W + D + case dépasse 750 mm. Comme il est aussi intérieur à l'emprise (HD), il y a chevauchement.

Les contrôles `OutsideMap`, `ArrivalBlocked` et `WallOnEdge` ne changent donc que le motif du refus, pas l'admission. Il en va de même pour la case intermédiaire et les deux arêtes d'un pas en L. ∎

## Dém. 7 — Rotation et translation simultanées

**Modèle.** Le pivot suit p(t) = p₀ + t·v et l'angle θ(t) = θ₀ + t·Δθ, avec v ≠ 0 et Δθ ≠ 0 ; un coin, d'offset u ≠ 0 dans le repère du corps, suit z(t) = p₀ + t·v + R(θ(t))·u, un arc de trochoïde.

**Énoncé démontré.** Pour aucun coin, la trajectoire n'est contenue dans une droite ni dans un cercle.

**Preuve.** z est analytique en t : une identité vraie sur [0, 1] l'est donc sur ℝ.
- *Droite* {n·z = c} : n·p₀ + t·(n·v) + n·R(θ(t))·u = c pour tout t. Le dernier terme vaut |u|·cos(θ(t) + φ) ; il est borné, et constant seulement si u = 0. Il faudrait donc n·v = 0 et u = 0 : contradiction.
- *Cercle* de centre C et de rayon r : |z(t) − C|² = |p₀ − C + t·v|² + |u|² + 2(p₀ − C + t·v)·R(θ(t))·u = r² pour tout t. Or le premier terme croît comme t²|v|², tandis que les autres croissent au plus linéairement : contradiction. ∎

**Conséquence.** D-5′ décide par contraintes affines en t, car les projections d'un polygone en translation sont affines en t. CE-1 et D-2′ décident sur des arcs de cercle autour d'un pivot fixe. Aucun des deux ne s'applique ici. Décider ce mouvement revient à trouver le signe, sur [0, 1], d'expressions de la forme α + β·t + γ·cos(θ₀ + t·Δθ) + δ·sin(θ₀ + t·Δθ). **Conjecturé :** il n'existe pas de décision exacte simple dans ℚ(√2), car les racines de telles équations sont en général transcendantes.

**Issues écartées.** Un paramétrage rationnel de la rotation lierait la loi du mouvement à une règle nouvelle et exigerait d'isoler des racines de degré élevé (suites de Sturm), absentes du noyau. Une enveloppe prudente remplacerait le volume réel (B3-04). L'échantillonnage n'est pas exact (M6-I04). **La décomposition, rotation sur place ou sur la tête puis translation(s), n'emploie que des prédicats exacts existants.**

## Dém. 8 — La diagonale droite et le coin commun

**Énoncé.** Pour un pas diagonal de c₀ à c₁ en ligne droite, et pour tout corps vérifiant HD, quelle que soit sa largeur, le pas est refusé :
- si l'une des deux cases latérales est infranchissable ;
- ou si l'un des quatre murs dont l'arête aboutit au coin commun q existe.

En particulier, un pincement diagonal refuse la diagonale droite pour tout corps.

**Preuve.** À t = 1/2, le pivot est en q, et un disque D(q, ε) est inclus dans int K(1/2) (HD). Toute case ayant q pour sommet a un intérieur qui rencontre D(q, ε). Tout pavé de mur posé sur une arête issue de q, de toute la longueur de l'arête et d'épaisseur positive, contient des points intérieurs arbitrairement proches de q, par exemple q + δ·(direction de l'arête) pour δ petit. ∎

Ces exigences sont nécessaires ; le corps en ajoute d'autres, qui croissent avec ses dimensions. Pour 600 × 600, les exigences calculées de la diagonale droite sont exactement les deux cases latérales, la case d'arrivée et les quatre murs du coin (éprouvé).

## Dém. 9 — Bornes de portée utilisées dans l'étude

(a) **Exhaustivité de la fenêtre des tableaux** (étude, §3.2). Partons de (0,0), pour un pas simple, un pas en L ou une rotation en (0,0). D'après la Dém. 3 (a), tout point balayé est à moins de R_max ≤ 1 677,05 mm d'un point du pavé [−1 500, 1 500]², donc dans [−3 177,05 ; 3 177,05]². Les cases d'indice ± 3 commencent à 3 750 mm, et une unité debout centrée sur une case d'indice ± 3 commence à 4 200 mm : aucune n'est atteinte. Un mur atteignable borde une case d'indices compris entre −2 et 2, donc dans la fenêtre de 7 × 7 cases. Les tableaux énumèrent donc **tous** les obstacles isolés de ces trois types qui peuvent intervenir. Le calcul de chaque cas est exact, et le programme est recoupé par le noyau réel : éprouvé, non démontré.

(b) **Rotation sur place d'un 600 × 600.** Tout point balayé est à au plus 300√2 ≈ 424,26 mm du centre. La face d'un mur standard est à 700 mm, et une case voisine commence à 750 mm. Aucune case voisine ne peut bloquer cette rotation, ni aucun mur d'épaisseur inférieure à 2(750 − 300√2) ≈ 651,47 mm, donc aucun mur standard : seule une unité, ou un mur plus épais, le peut. ∎
