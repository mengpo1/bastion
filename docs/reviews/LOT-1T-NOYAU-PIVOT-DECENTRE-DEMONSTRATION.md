# Bastion — LOT-1T : rotation à pivot décentré, démonstration

**Date :** 12 décembre 2026.
**Décision :** message du propriétaire du 12 décembre 2026, 19:13:14 UTC, point 3 : « Extension du noyau géométrique pour les rotations autour d'un pivot décentré, avec démonstration mathématique, tests indépendants et relecture » ([transcription](../mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md)).
**Objet :** étendre au pivot décentré les énoncés D-2, CE-1 et P-CE1 du noyau CT-08 (LOT-1M). Ils supposaient une rotation autour du centre de l'emprise, avec un rayon unique R² = a² + b².
**Statut :** démonstration écrite à la main par le développeur, relue par un agent indépendant (rapport [`LOT-1T-NOYAU-PIVOT-DECENTRE.md`](LOT-1T-NOYAU-PIVOT-DECENTRE.md), §5). Ce n'est pas une preuve vérifiée par machine.

## 1. Énoncés

**Notations.**
- Repère du moteur : x vers l'est, y vers le sud. R_θ est la rotation usuelle de ce repère ; θ > 0 tourne dans le sens horaire à l'écran. On note u × v = u_x v_y − u_y v_x.
- K₀ est un polygone convexe compact. Pour le noyau, c'est le rectangle de l'emprise, de demi-largeur a et de demi-profondeur b.
- c est le pivot ; v_j sont les sommets de K₀, o_j = v_j − c et R_j = |o_j|.
- I = σ·[0, θ_f], avec σ = ±1 et 0 < θ_f ≤ π. Le noyau utilise θ_f = k × 45°, k = 1 à 4.
- K(θ) = c + R_θ(K₀ − c), et K_f = K(σθ_f). La surface balayée est B = ⋃_{θ∈I} K(θ).
- S_j = {c + ρ·R_t(o_j)/R_j : 0 ≤ ρ ≤ R_j, t ∈ I} est le secteur fermé parcouru par le coin j, **de rayon propre R_j**.
- Q est un convexe compact d'intérieur non vide ; pour le noyau, un polygone convexe.
- **Hypothèse de domaine (HD) :** c ∈ int K₀. Pour l'emprise, c = centre + d·face, et HD équivaut à |d| < b.

**Énoncés démontrés au §3.**
- **D-2′, version fermée.** Sous HD, B = K₀ ∪ K_f ∪ S_1 ∪ … ∪ S_n.
- **D-2′, version ouverte.** Sous HD, il existe θ ∈ I avec int K(θ) ∩ int Q ≠ ∅ si et seulement si int K₀ ∩ int Q ≠ ∅, ou int K_f ∩ int Q ≠ ∅, ou int S_j ∩ int Q ≠ ∅ pour un j.
- **CE-1, inchangé, appliqué à chaque secteur de rayon R_j.** Soit W_j le coin angulaire fermé de sommet c entre les deux rayons du secteur, d'ouverture inférieure à π. Alors int S_j ∩ int Q ≠ ∅ si et seulement si P = W_j ∩ Q est d'aire non nulle et dist²(c, P) < R_j².
- **P-CE1′.** On suppose HD et l'hypothèse H : aucun chevauchement sur I. Soit θ* un angle intérieur à I.
  - (a) Si K(θ*) ∩ Q ≠ ∅, alors K(θ*) ∩ Q = {w}, où w est le point de Q le plus proche de c. Un seul coin j touche, et R_j = |w − c|.
  - (b) w est un sommet de Q (type i), ou le pied de la perpendiculaire abaissée de c sur une arête de Q, situé dans l'arête (type ii).
  - (c) cos θ* = o_j·(w − c)/R_j² et sin θ* = (o_j × (w − c))/R_j².
  - Réciproque : pour tout couple (j, w) tel que w ∈ Q et |w − c| = R_j, si l'angle donné par (c) est intérieur à I, c'est un contact.
- **NV-4.** Sous HD, T_∩(I) = {θ ∈ I : K(θ) ∩ Q ≠ ∅} est non vide si et seulement si la rotation chevauche ou si la liste des contacts est non vide.

**Seul changement par rapport au LOT-1M :** le rayon des secteurs et des candidats de contact est propre à chaque coin. Avec c au centre, tous les R_j valent R, et l'on retrouve les énoncés d'origine.

## 2. Trois lemmes

**Lemme 1 (description radiale).** On suppose c ∈ int K₀.
- Chaque demi-droite issue de c coupe le bord de K₀ en un seul point, situé à une distance h(ψ) > 0 dans la direction ψ.
- K₀ = {c + ρ·u(ψ) : 0 ≤ ρ ≤ h(ψ)}.
- int K₀ = {c} ∪ {c + ρ·u(ψ) : 0 < ρ < h(ψ)}.
- h est continue.

*Preuve.* Soit y ∈ K₀. Tout point de [c, y[ est intérieur : l'homothétie de centre y et de rapport inférieur à 1 envoie dans K₀ un disque centré en c et contenu dans K₀. Sur chaque demi-droite, K₀ est donc un segment [c, y_ψ] qui est intérieur sauf en y_ψ, et y_ψ appartient au bord puisque K₀ est compact. Pour un polygone, h(ψ) = min d_e/(u(ψ)·n_e), sur les arêtes e telles que u(ψ)·n_e > 0, où n_e est la normale extérieure unitaire de e et d_e la distance de c à sa droite. Ce minimum est continu. ∎

**Lemme 2 (maxima de h).** On suppose K₀ polygone convexe et c ∈ int K₀. Alors tout maximum local de h est atteint dans la direction d'un sommet.

*Preuve.* Soit e une arête, ν_e la direction de sa normale extérieure et d_e la distance de c à sa droite. On a d_e > 0, puisque c est intérieur. Pour les directions ψ qui visent l'intérieur relatif de e :
- h(ψ) = d_e / cos(ψ − ν_e), avec |ψ − ν_e| < π/2 ;
- cette fonction est strictement convexe, car sa dérivée seconde vaut d_e·(1 + sin²(ψ − ν_e))/cos³(ψ − ν_e) > 0 ;
- elle n'a donc aucun maximum local sur un intervalle ouvert.

Les directions qui ne visent l'intérieur relatif d'aucune arête visent un sommet. ∎

**Lemme 3 (recouvrement fermé).** Un ouvert non vide W, contenu dans une réunion finie de fermés C_1, …, C_m, rencontre l'intérieur de l'un d'eux.

*Preuve.* Par récurrence sur m.
- Si m = 1, alors W ⊆ C_1 donne W ⊆ int C_1.
- Sinon, si W ⊄ C_2 ∪ … ∪ C_m, alors W′ = W ∖ (C_2 ∪ … ∪ C_m) est un ouvert non vide inclus dans C_1, donc dans int C_1.
- Si au contraire W ⊆ C_2 ∪ … ∪ C_m, on conclut par l'hypothèse de récurrence. ∎

**Fait (F).** Un convexe Q d'intérieur non vide est l'adhérence de son intérieur. Donc tout ouvert qui rencontre Q rencontre int Q.

## 3. Démonstrations

On se ramène à c = 0 par translation. On se ramène aussi à σ = +1 par la symétrie (x, y) ↦ (x, −y), qui inverse le sens des rotations et conserve convexité, distances et intérieurs. On note X = ρ·u(φ) en coordonnées polaires, et ψ_j la direction de o_j.

### 3.1 D-2′, version fermée

Pour ρ > 0, le lemme 1 donne : X ∈ K(t) ⟺ R_{−t}X ∈ K₀ ⟺ ρ ≤ h(φ − t). Le pivot appartient à toutes les poses.

**(⊆)** Soit X ∈ B : il existe t ∈ [0, θ_f] tel que ρ ≤ h(φ − t).
- Soit ψ* un point où h atteint son maximum M sur l'arc [φ − θ_f, φ]. Il existe, car h est continue, et ρ ≤ M.
- Si ψ* = φ, alors X ∈ K₀. Si ψ* = φ − θ_f, alors X ∈ K_f.
- Sinon, ψ* est intérieur à l'arc, qui mesure au plus π < 2π. C'est donc un maximum local de h, et le lemme 2 en fait la direction ψ_j d'un sommet. Alors M = R_j, et X = ρ·u(ψ_j + t′) avec t′ = φ − ψ_j ∈ ]0, θ_f[ et ρ ≤ R_j. Donc X ∈ S_j.

**(⊇)** K₀ et K_f sont dans B. Si X = ρ·R_t(o_j)/R_j ∈ S_j, alors R_{−t}X = (ρ/R_j)·o_j appartient au segment [c, v_j], contenu dans K₀ par convexité. Donc X ∈ K(t) ⊆ B. ∎

L'inclusion (⊇) n'utilise que c ∈ K₀. L'inclusion (⊆) utilise HD, à travers les lemmes 1 et 2.

### 3.2 D-2′, version ouverte

Soit U = ⋃_{θ∈I} int K(θ). Le membre de gauche de l'énoncé s'écrit U ∩ int Q ≠ ∅. L'intérieur du secteur vaut int S_j = {ρ·u(ψ_j + t) : 0 < ρ < R_j, 0 < t < θ_f}.

**(⇐)** int K₀ et int K_f sont contenus dans U. Soit X = ρ·u(ψ_j + t) ∈ int S_j : alors R_{−t}X = ρ·u(ψ_j), avec 0 < ρ < R_j = h(ψ_j), est intérieur à K₀ par le lemme 1. Donc X ∈ int K(t) ⊆ U. Ainsi **int S_j ⊆ U**.

**(⇒)** Soit X ∈ int K(t) ∩ int Q. L'ouvert non vide W = int K(t) ∩ int Q est contenu dans K(t), donc dans B = K₀ ∪ K_f ∪ ⋃ S_j (§3.1). Par le lemme 3, W rencontre int C pour l'un de ces fermés C. Alors int C ∩ int Q contient int C ∩ W, qui est non vide. ∎

**Usage dans le noyau.**
- Le noyau décide le chevauchement en testant int K₀ ∩ int Q et int K_f ∩ int Q par la relation statique (D-4), et chaque int S_j ∩ int Q par CE-1.
- Il procède huitième par huitième. Comme I est la réunion de ses huitièmes, U et B sont les réunions des U et des B de chaque huitième.

### 3.3 CE-1, pour un secteur de rayon quelconque

Soit S un secteur fermé de sommet c, de rayon R > 0 et d'ouverture α ∈ ]0, π[ (45° dans le noyau), et W son coin angulaire fermé. Alors int S = int W ∩ {X : |X − c| < R}, le sommet c étant exclu.

**(⇒)** Soit X ∈ int S ∩ int Q. Un disque centré en X est contenu dans int W ∩ int Q, qui est inclus dans P. Donc P est d'aire non nulle. Et |X − c| < R donne dist(c, P) < R.

**(⇐)** P est convexe et d'aire non nulle. Donc int P ≠ ∅, et P est l'adhérence de int P.
- dist(c, P) < R donne un point Y ∈ P avec |Y − c| < R, puis un point Z ∈ int P assez proche de Y pour que |Z − c| < R.
- On a int P ⊆ int W ∩ int Q. Le sommet c n'est pas dans int W, donc 0 < |Z − c| < R.
- Ainsi Z ∈ int S ∩ int Q. ∎

L'énoncé ne fait pas intervenir K : il vaut pour chaque secteur, avec son propre rayon. La fonction du noyau `SectorOverlaps` prenait déjà R² en paramètre ; elle est inchangée.

### 3.4 P-CE1′

On suppose H : int K(θ) ∩ int Q = ∅ pour tout θ ∈ I. Soit θ* ∈ ]0, θ_f[ tel que K(θ*) ∩ Q ≠ ∅. Comme θ* est intérieur, toute rotation θ* + δ avec |δ| assez petit reste dans I.

**Étape 1 : aucun point intérieur.** Soit y ∈ K(θ*) ∩ Q. Si y ∈ int K(θ*), l'ouvert int K(θ*) rencontre Q, donc int Q par (F), ce qui contredit H. Donc y est sur le bord de K(θ*).

**Étape 2 : aucun point intérieur à une arête.**
- Supposons y à l'intérieur relatif d'une arête e de K(θ*). Soit n sa normale extérieure unitaire. Alors (z − c)·n ≤ d_e pour tout z ∈ K(θ*), avec égalité sur e, et d_e > 0 par HD.
- Après une rotation supplémentaire δ, cette arête a pour normale R_δ n, avec le même d_e. On pose f(δ) = (y − c)·R_δ n = |y − c|·cos(β − δ), où β est l'angle de n à y − c, si bien que f(0) = d_e.
  - Si β ≠ 0, alors f′(0) ≠ 0, et f(δ) < d_e pour les petits δ d'un signe.
  - Si β = 0, alors f(δ) = d_e·cos δ < d_e pour tout petit δ ≠ 0.
- y satisfait strictement les inégalités des autres arêtes. En effet, la droite d'une autre arête ne rencontre le polygone convexe que le long de cette arête, et y n'y est pas. Par continuité, c'est encore vrai après une petite rotation.
- Donc y ∈ int K(θ* + δ) pour un petit δ, et (F) contredit H.
- Ainsi y est un coin : y = c + R_θ*(o_j).

**Étape 3 : le coin touche au point le plus proche.**
- Soit y = c + R_θ*(o_j) ∈ Q, avec |y − c| = R_j. Supposons qu'un point q ∈ Q vérifie |q − c| < R_j.
- Sur le segment [y, q], contenu dans Q, on pose z_s = y + s(q − y). Alors |z_s − c|² = R_j² + 2s·(y − c)·(q − y) + s²·|q − y|². Or 2(y − c)·(q − y) = |q − c|² − R_j² − |q − y|² < 0. Donc |z_s − c| < R_j pour s > 0 petit. De plus, la direction de z_s − c est aussi proche que voulu de celle de y − c.
- Soit J = [θ* − ε, θ* + ε] ⊆ I. Le secteur ouvert du coin j sur J, {ρ·u(ψ_j + t) : 0 < ρ < R_j, θ* − ε < t < θ* + ε}, est contenu dans U (§3.2, (⇐), appliqué à J). Il contient z_s pour s petit.
- C'est un ouvert qui rencontre Q, donc int Q par (F), ce qui contredit H, puisque U ∩ int Q = ∅.
- Donc dist(c, Q) = R_j = |y − c|, et y est un point de Q le plus proche de c. Comme c ∉ Q (sa distance à Q vaut R_j > 0), ce point est unique par stricte convexité de la norme euclidienne : c'est w.

**Conclusion (a).** Tout point de K(θ*) ∩ Q est un coin situé en w. Deux coins distincts sont deux points distincts de K(θ*). Donc K(θ*) ∩ Q = {w}, un seul coin j touche, et R_j = dist(c, Q).

**(b)** Le point w de Q le plus proche du point extérieur c est un sommet, ou un point de l'intérieur relatif d'une arête. Dans le second cas, la minimalité le long de l'arête impose (w − c) ⊥ arête : w est le pied de la perpendiculaire abaissée de c, et il est dans l'arête. Ce sont les types (i) et (ii).

**(c)** On a w − c = R_θ*(o_j) et |o_j| = R_j. Donc o_j·(w − c) = R_j²·cos θ* et o_j × (w − c) = R_j²·sin θ*.

**Réciproque.** Soit w ∈ Q avec |w − c| = R_j. Si l'angle θ* donné par (c) est intérieur à I, le coin j est en w à l'angle θ*. Alors w ∈ K(θ*) ∩ Q, et c'est un contact sans chevauchement sous H. ∎

**Conséquences pour le noyau.**
- Les candidats sont engendrés coin par coin, chacun avec son R_j². Un point à la distance R_avant du pivot n'est candidat que pour les coins avant.
- Le test « intérieur à I », le tri par cos décroissant (NV-3) et l'assertion d'unicité de (a) (exception « P-CE1 (a) ») sont inchangés.
- Le point le plus proche étant unique, tous les contacts intérieurs ont lieu en ce point w, pour les coins dont le R_j vaut dist(c, Q). Pour le gabarit couché, ce sont soit les deux coins avant (R² = 112 500), soit les deux coins arrière (R² = 2 812 500).

### 3.5 NV-4

- Si la rotation chevauche, T_∩(I) est non vide.
- Sinon, H est vraie : la réponse du noyau est exacte par les §3.2 et §3.3. Un θ ∈ T_∩(I) est alors :
  - une borne, et c'est un contact de la pose initiale ou finale, détecté par la relation statique ;
  - ou un angle intérieur, et c'est un contact de la liste (§3.4).
- Réciproquement, tout angle de la liste appartient à T_∩(I).

Sous forme fermée (§3.1), T_∩(I) ≠ ∅ si et seulement si K₀, K_f ou l'un des S_j fermés rencontre Q. C'est ce que contrôlent les oracles indépendants de réunion fermée : O7 (LOT-1M) et, pour un pivot décentré, P2. ∎

## 4. Domaine et contre-exemples

**Domaine.** Pour le rectangle et c = centre + d·face, c ∈ int K₀ équivaut à |d| < b, le décalage latéral étant nul. Le constructeur de `Footprint` refuse |d| ≥ b. Le pivot sur le bord (|d| = b) n'est pas étudié, faute d'usage.

**Hors du domaine, l'identité est fausse dans les deux sens.** Les exemples ci-dessous ont d'abord été calculés en flottants avec la bibliothèque shapely, hors du noyau et des tests, en échantillonnant 4 000 poses ; ce script n'est pas conservé. Le relecteur indépendant les a recalculés en arithmétique exacte (rapport, §5). Repère du moteur : pivot c = (0, 0), cap N, centre (0, d), rotation de N vers NE dans le sens horaire.
- **Pivot extérieur, refus à tort.** a = 300, b = 900, d = 1 200 : le pivot est à 300 mm devant l'avant.
  - Un carré de 20 mm centré en (0, 50) rencontre l'intérieur de secteurs de la réunion : au moins S_0 (coin avant droit), S_1 (coin arrière droit) et S_2 (coin arrière gauche), d'après des points témoins calculés exactement par le relecteur, par exemple (0,5 ; 40,5), strictement intérieur au carré et à S_0, et (−9,5 ; 40,5), strictement intérieur au carré, à S_1 et à S_2 ; un seul suffit au contre-exemple.
  - Aucune pose K(θ) n'approche pourtant le pivot à moins de 300 mm.
  - La réunion annoncerait un chevauchement qui n'a jamais lieu : l'inclusion (⊇) tombe, car les segments [c, v_j] sortent de K₀.
- **Proportions extrêmes, collision manquée.** a = 1 000, b = 100, d = 110 : le pivot est à 10 mm devant l'avant.
  - Le point du bord avant le plus proche du pivot décrit un arc de 10 mm de rayon.
  - Aucun secteur ne couvre cet arc : les coins sont à ±89,4° et ±78,1° de l'axe.
  - Un carré de 1 mm centré en (−3,83 ; 9,24) est chevauché par K(22,5°), mais ne rencontre ni K₀, ni K_f, ni aucun secteur.
  - L'inclusion (⊆) tombe : la description radiale du lemme 1 n'existe plus.

## 5. Correspondance avec le code

| Énoncé | Code (`src/Bastion.Simulation/Movement/Geometry/`) |
|---|---|
| HD : \|d\| < b | constructeur de `Footprint`, qui lève `ArgumentOutOfRangeException` |
| pivot ; R_j² = a² + (b − d)² pour les coins avant (rangs 0 et 3), a² + (b + d)² pour les coins arrière (rangs 1 et 2) | `Footprint.Pivot`, `PivotOffset`, `PivotCornerOffsets`, `PivotRadiiSquared`, `AroundPivot` |
| D-2′, versions fermée et ouverte, par huitième | `ContactGeometry.SweepOverlaps` : poses de même pivot (`Pose`), secteurs de rayon `PivotRadiiSquared[j]` |
| CE-1 | `ContactGeometry.SectorOverlaps`, inchangé |
| P-CE1′ (a), (b), (c) et réciproque | `InteriorContacts` et `AddCornerCandidates`, qui filtrent coin par coin \|w − c\|² = R_j² ; `Merge`, inchangé |
| NV-3 et NV-4 | inchangés |

**Décalage nul.** On a alors R_j² = a² + b² = R² pour tous les coins, `PivotCornerOffsets` = `CornerOffsets`, et la même pose. Le noyau calcule exactement les mêmes valeurs qu'avant : les 563 tests existants passent sans modification.

## 6. Limites

- C'est une démonstration humaine, relue par un agent indépendant ; elle n'est pas vérifiée par machine.
- Les tests de l'agent indépendant confrontent le noyau à des oracles exacts sur des ensembles finis de cas. Ils ne remplacent pas la démonstration.
- `StepGeometry` (murs, cases infranchissables, bord de la carte) tourne encore autour du centre, avec un seul rayon, et n'utilise pas l'extension. L'intégration tactique, non autorisée à ce stade, devra :
  - soit faire passer les obstacles de la carte par le noyau étendu, soit étendre `StepGeometry` de la même façon ;
  - porter les préfiltres au plus grand rayon.
