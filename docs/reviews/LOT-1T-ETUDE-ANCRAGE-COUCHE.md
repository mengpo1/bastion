# Bastion — LOT-1T : étude de l'ancrage des personnages couchés

**Date :** 12 décembre 2026.
**Mandat :** [`BASTION-MANDAT-LOT-1T-ETUDE-ANCRAGE-COUCHE-transcription.md`](../mandates/BASTION-MANDAT-LOT-1T-ETUDE-ANCRAGE-COUCHE-transcription.md), message du propriétaire du 12 décembre 2026, 17:06:50 UTC.
**Nature :** étude ciblée. Rien n'est implémenté : ni le moteur, ni le client, ni les tests, ni les registres ne sont modifiés. La solution recommandée est soumise au propriétaire avant toute implémentation (mandat, §5).
**Schémas :** `LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/`, calculés depuis la géométrie (méthode : §8).

## Résumé : la recommandation

1. **Ancrage.** La position d'une unité reste une seule case, sa **case de référence**. C'est la case de la tête et de l'œil, la même debout, à genou et couché. Debout et à genou, le volume reste centré sur cette case, sans changement.
2. **Couché.** Le volume de 600 × 1 800 × 500 mm s'allonge **vers l'arrière** : son centre est à **750 mm derrière le centre de la case de référence**, dans le sens de l'orientation, et ce dans les huit orientations.
   - L'œil couché est alors à l'aplomb de l'œil debout et de l'œil à genou : au centre de la case, à 350 mm de haut.
   - Dans le corps, l'œil reste au même endroit : 750 mm devant le centre du corps, 150 mm derrière l'avant. La position des yeux validée le 12 décembre 2026 est donc conservée par rapport au corps.
   - Pour une même case, en revanche, l'œil couché recule de 750 mm. Les données des scénarios devront être réajustées (§3).
3. **Deux cases.** Un couché couvre sa case de référence et sa **case arrière**, la voisine opposée à sa face. C'est ce qui sert à la lecture et à la désignation.
   - Les collisions restent jugées par le volume exact.
   - L'occupation au sens de S10 (« une case occupée par une autre unité est infranchissable ») reste appliquée par les volumes réels, comme aujourd'hui (QO-17).
   - En cardinal, la case arrière est donc infranchissable. En diagonale, elle ne l'est que là où le corps passe (§2.2).
4. **Postures.** Se coucher allonge le corps vers l'arrière, et le contrôle du seul volume final suffit (§2.3). Se relever ou s'agenouiller ramène le volume centré.
5. **Rotation.** Toute unité pivote autour du centre de sa case de référence, comme aujourd'hui ; pour un couché, c'est donc autour de la tête. Les jambes balaient jusqu'à 1 677 mm.
   - Le volume balayé peut rester calculé exactement, sous réserve d'une preuve à établir.
   - C'est la **seule vraie difficulté du noyau géométrique** : il faut un pivot distinct du centre du rectangle (§4).
6. **Corps.** Recommandation : les corps morts ou inconscients suivent le même gabarit (décision du 12 décembre 2026) et le même ancrage. Ils restent traversables (ARB-B).

**Gains :**
- on se couche contre un obstacle **sans s'en éloigner** :
  - face à un mur d'arête : 550 mm de dégagement en cardinal, 381,8 mm en diagonale ;
  - face à un muret ou une caisse dans la case voisine : 600 mm, et 431,8 mm en diagonale ;
  - tous ces cas sont refusés aujourd'hui ;
- deux couchés tête contre tête tiennent sur deux cases voisines cardinales (1 200 mm d'écart), ce qui est refusé aujourd'hui ;
- un couché pivote le long des murs placés devant lui ou du côté opposé au balayage.

**Prix :**
- la case arrière doit être sans obstacle fixe, et sans unité consciente en cardinal ;
- en diagonale, les quatre arêtes issues du coin commun doivent être sans mur ;
- pieds contre pieds, deux couchés cardinaux doivent être à trois cases l'un de l'autre, au lieu de deux ;
- pivoter couché demande de la place derrière et du côté balayé.

**Inchangé : deux couchés de même orientation.** Le même décalage s'applique aux deux, donc leurs écarts ne dépendent pas de l'ancrage (§2.5).
- Alignés sur deux cases voisines cardinales, ils se chevauchent **toujours de 300 mm** (1 800 − 1 500).
- Une file cardinale de couchés demande donc une case de référence sur deux (1 200 mm d'écart).
- Sur deux cases voisines diagonales, ils restent à 321 mm.

## 1. Point de départ

**État actuel** (PR nº 42, `a7c47a3`) : le couché de 600 × 1 800 × 500 mm est centré sur sa case, comme toute unité au repos (1P-Q2, M6-I05, A1). Mesures, voir les schémas 1 et 2 :
- en cardinal, il dépasse de 150 mm devant et derrière, et chevauche tout mur placé sur son arête avant ou arrière ;
- en diagonale, ses coins vont à 848,5 mm du centre sur chaque axe, au-delà de la face de tout mur d'arête (700 mm) ;
- il ne peut donc pas se coucher contre un mur sans s'en éloigner d'une case ;
- deux couchés alignés sur deux cases voisines cardinales se chevauchent de 300 mm (1 800 − 1 500), qu'ils soient de même sens, tête contre tête ou pieds contre pieds ;
- sa rotation balaie un disque de 949 mm : un mur sur n'importe quelle arête de sa case bloque déjà un huitième de tour.

**Références**, réutilisées sans nouvelle étude générale :
- **Kowlting** (lecture seule, `05eed1e`) n'a pas de posture couchée pour les vivants (vérifié par recherche dans le texte). Ses corps sont une représentation, ni cible ni obstacle : d'abord trois boîtes en file, la tête à une extrémité, sur un axe du monde (`DECISIONS.md`, trente-neuvième révision). L'auteur du projet les a ensuite simplifiés en une boîte basse (quarantième révision). Aucun ancrage sur deux cases n'y a été joué.
- **OXCE** : `LOT-2A-MOUVEMENT-TACTIQUE.md` y cite le traitement des grandes unités 2 × 2 (`Pathfinding.cpp:400-409`, `:629-647`). C'est un précédent d'unité qui s'étend sur plusieurs cases, sans fidélité revendiquée.
- **Bastion** (décisions en vigueur) :
  - collisions exactes en plan, sans tolérance (M6-I04, M7-I02) ;
  - S10 et Q5.2 appliquées par les volumes réels des unités conscientes (QO-17) ;
  - corps traversables (ARB-B) ;
  - rotation par huitièmes, au centre de la case, avec volume balayé (A5, A7, M7-C04) ;
  - œil du couché au niveau de la tête (M7-C02 modifiée, section 6 de `MEC-0007`) ;
  - clic sur le plateau par silhouette (décision M2, LOT-1S).

## 2. Solution recommandée

### 2.1 Ancrage et centre physique

| Posture | Cases du personnage | Centre du volume | Œil |
|---|---|---|---|
| debout | référence | centre de la case | centre de la case, 1 650 mm |
| à genou | référence | centre de la case | centre de la case, 1 050 mm |
| couché, conscient ou non, ou mort | référence et case arrière | 750 mm derrière le centre de la case, dans l'axe de l'orientation | centre de la case, 350 mm |

- **Rotation rigide.** Le décalage de 750 mm suit l'orientation (repère A8 du moteur, exact). La pose couchée d'une orientation est donc la pose d'une autre orientation, tournée autour du centre de la case. C'est ce qui rend le pivot cohérent (§2.4).
- **Données.** Le décalage devient une donnée du gabarit couché, comme l'œil aujourd'hui : décalage longitudinal du volume de −750 mm couché, 0 debout et à genou. L'œil couché passe de « 750 mm devant le centre du volume » à « au centre de la case ». C'est le même point du corps.
  - Validation à prévoir, comme pour l'œil (M7-C01) : décalage strictement inférieur, en valeur absolue, à la demi-longueur du corps. Le pivot reste ainsi à l'intérieur du corps (§4).
- **Cases du personnage et volume.**
  - Les **cases du personnage** sont la case de référence, plus la case arrière s'il est couché. On les calcule depuis la case, l'orientation et la posture, sans les enregistrer.
  - Le **volume** est le rectangle réel. Il est seul juge des collisions, des contacts, de la vue et, par QO-17, de l'occupation au sens de S10.
  - Les deux ne coïncident pas : en diagonale, le volume déborde un peu sur deux autres cases, et laisse libre une partie de la case arrière (§2.2).

### 2.2 Les huit orientations

![Couché actuel et couché proposé, orientation N](LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/01-cardinal-actuel-propose.svg)

**Cardinal (N, E, S, W).**
- Le centre du volume est sur l'arête commune aux deux cases, avec 900 mm de corps dans chacune (54 dm² par case).
- Il reste 600 mm libres devant la tête et 600 mm au fond de la case arrière ; de chaque côté du corps, 450 mm.
- Seule l'arête commune doit être sans mur. Un mur sur l'arête avant est à 550 mm de l'avant du corps, les murs latéraux à 400 mm. Un muret ou une caisse dans la case avant est à 600 mm.

![Couché actuel et couché proposé, orientation NE](LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/02-diagonale-actuel-propose.svg)

**Diagonale (NE, SE, SW, NW).** Le même décalage de 750 mm, le long de la diagonale, répartit le corps ainsi :

| Case | Surface du corps |
|---|---|
| référence | 63,6 dm² |
| arrière (diagonale) | 26,4 dm² |
| chacune des deux cases latérales | 9,0 dm² |

- Le volume passe au-dessus du coin commun. Il touche donc tout mur posé sur l'une des **quatre arêtes issues de ce coin**, et il est refusé si la case arrière ou l'une des deux cases latérales est infranchissable.
- Les murs des arêtes avant de la case de référence sont à 381,8 mm ; un muret ou une caisse dans une case avant est à 431,8 mm.
- Les pieds s'arrêtent 471 mm avant le centre de la case arrière. Une unité debout peut s'y tenir sans chevauchement (47 mm d'écart). En diagonale, la case arrière n'est donc pas infranchissable au sens de S10 tel que l'applique QO-17.
- **Variante écartée : centrer le corps sur le coin commun.** La diagonale serait symétrique, mais la pose diagonale ne serait plus la rotation de la pose cardinale. Le pivot deviendrait incohérent, et l'œil quitterait le centre de la case (311 mm en arrière).

![Les huit orientations proposées](LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/03-huit-orientations-propose.svg)

### 2.3 Transitions de posture

- **Se coucher**, debout ou à genou : le corps s'étend de la case de référence vers la case arrière. On garde la règle actuelle (M7-C03) : seul le volume final est contrôlé, contre les obstacles fixes et les unités conscientes ; contact admis, corps traversables ; refus sans coût, avec révélation par obstruction.
  - Ce contrôle suffit pour une extension continue. Les volumes debout et couché ont la même largeur et le même axe, et leur réunion est un rectangle qui contient tous les états intermédiaires.
  - Aucune nouvelle classe géométrique n'est nécessaire pour les transitions.
- **Se relever ou s'agenouiller** : le volume revient centré. Il dépasse l'avant du couché de 150 mm, contrôlés comme volume final.
- **Mode d'emploi.** On fait face à l'obstacle derrière lequel on se couche, et les jambes partent à l'opposé. Aucune nouvelle commande n'est nécessaire : on oriente d'abord l'unité (Z, X ou F), puis on la couche.

### 2.4 Rotations et volumes balayés

![Surfaces balayées](LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/04-rotation-balayage.svg)

**Pivot.** Le pivot est le centre de la case de référence, comme aujourd'hui (M7-C04) ; pour un couché, c'est sa tête. La case de référence ne change pas pendant la rotation, et la case arrière suit l'orientation. Un pivot au centre du corps déplacerait la tête dans une autre case et romprait l'ancrage.

| Rotation du couché | Actuel (disque de 949 mm) | Proposé : murs qui bloquent | Proposé : unités debout chevauchées |
|---|---|---|---|
| 1/8 ou 2/8 depuis une orientation cardinale (N → NE, N → E) | un mur sur l'une des 4 arêtes de la case ; aucun voisin debout | les 4 arêtes issues du coin balayé | la case arrière d'arrivée si elle est cardinale (N → E), pas la diagonale arrière (N → NE) |
| 1/8 depuis une diagonale (NE → E) | idem | les 4 arêtes issues du coin balayé | la case arrière d'arrivée (W) |
| 2/8 ou 3/8 depuis une diagonale, ou 3/8 depuis une cardinale (NE → SE, N → SE, NE → S) | idem | 7 arêtes | 1 ou 2 cases voisines, selon le cas |
| 4/8 (demi-tour) depuis une cardinale (N → S) | même région dans les deux sens | 7 arêtes, bloc 2 × 3 du côté balayé | la case latérale balayée et la case avant, qui devient la case arrière |
| 4/8 depuis une diagonale (NE → SW) | idem | 10 arêtes | les 2 cases orthogonales du côté balayé, pas la nouvelle case arrière diagonale |

**Conséquences.**
- Un couché pivote le long d'un mur placé devant lui ou du côté non balayé.
- Il lui faut de la place derrière et du côté balayé. Dans un couloir d'une case, il ne pivote pas, comme aujourd'hui : il se relève, tourne, puis se recouche.
- Le choix du sens d'un demi-tour (A7, M7-C04 : horaire s'il est libre, sinon antihoraire) devient observable pour un couché, puisque les deux sens balaient des côtés opposés. La règle convient telle quelle. En revanche, la note technique de M7-C04 (« les deux sens d'un demi-tour balaient la même région ») ne vaudra plus que debout et à genou.

### 2.5 Collisions et contacts

- **Obstacles fixes** (murs, cases infranchissables, bord de la carte), par le volume exact :
  - en cardinal : l'arête commune sans mur, et la case arrière franchissable et dans la carte ;
  - en diagonale : les quatre arêtes issues du coin commun sans mur, et les cases arrière et latérales franchissables.
  - Exemple : dos à un mur, un couché est refusé ; face au mur, il est accepté.
- **Unités conscientes** (S10 et Q5.2 appliquées par les volumes, QO-17) :
  - en cardinal, la case arrière est prise : une unité debout ne peut ni s'y tenir ni la traverser ;
  - en cardinal, le volume réel équivaut exactement à une occupation exclusive des deux cases : un couché et une autre unité, debout, à genou ou couchée en cardinal, se chevauchent si et seulement s'ils partagent une case (vérifié sur 1 616 placements relatifs) ;
  - en diagonale, ce n'est plus vrai : la tête d'un couché peut se trouver dans la case arrière d'un autre de même sens (321 mm d'écart).
- **Deux couchés alignés.** Quand ils ont la même orientation, le même décalage s'applique aux deux : leurs écarts sont ceux d'aujourd'hui, quel que soit l'ancrage.
  - Sur deux cases voisines cardinales, (0,0) et (0,1) face N, ils se chevauchent toujours de 300 mm, puisque 1 800 > 1 500. Le second couché serait dans la case arrière du premier.
  - Une file cardinale demande donc une case de référence sur deux : (0,0) et (0,2), à 1 200 mm. Leurs blocs de deux cases se touchent, sans case libre entre eux.
  - Seules les paires de sens opposés changent avec l'ancrage :

| Deux couchés alignés | Actuel (centré) | Proposé (ancré) |
|---|---|---|
| même sens, cases voisines cardinales | chevauchement de 300 mm | chevauchement de 300 mm |
| même sens, à deux cases cardinales | 1 200 mm | 1 200 mm |
| même sens, cases voisines diagonales | 321 mm | 321 mm |
| côte à côte, cardinal, même sens ou sens opposés | 900 mm | 900 mm |
| tête contre tête, cases voisines cardinales | chevauchement de 300 mm | 1 200 mm |
| tête contre tête, cases voisines diagonales | 321 mm | 1 821 mm |
| pieds contre pieds, cases voisines cardinales | chevauchement de 300 mm | chevauchement complet (mêmes deux cases) |
| pieds contre pieds, à deux cases cardinales | 1 200 mm | chevauchement de 300 mm |
| pieds contre pieds, à trois cases cardinales | 2 700 mm | 1 200 mm |
| pieds contre pieds, cases voisines diagonales | 321 mm | chevauchement de 1 179 mm |
| pieds contre pieds, à deux cases diagonales | 2 443 mm | 943 mm |

- **Contact au repos et obstruction** (M7-C07, M6-C12) : les règles sont inchangées, mais elles portent sur le corps entier. Une unité cachée couchée est donc révélée par obstruction quand on tente d'entrer dans sa case arrière (en cardinal).

### 2.6 Perception visuelle et physique

![Coupe : couché derrière un muret](LOT-1T-ETUDE-ANCRAGE-COUCHE-SCHEMAS/05-coupe-muret.svg)

- **L'œil ne se déplace plus horizontalement en changeant de posture :** il descend seulement (1 650, 1 050, 350 mm), et le champ de vision part du même point. C'est plus simple à lire.
- **Derrière un muret**, c'est-à-dire une case infranchissable basse de 1 000 mm devant la case de référence, comme ceux des scénarios (les murs d'arête sont à pleine hauteur pour la vue, M7-C05), le couché est **masqué et aveugle**. Chiffres sur l'axe, hors champ et portée :
  - il ne voit personne au-delà du muret ;
  - un soldat debout ne voit que le haut de ses pieds, jusqu'à 3,87 m, donc depuis la case +2 et pas au-delà ;
  - un soldat à genou ne le voit pas ;
  - à genou derrière le même muret, il voit par-dessus (œil à 1 050 mm) ;
  - hors de l'axe, un muret d'une seule case peut se contourner du regard par son extrémité.
  - C'est la situation que l'état actuel ne permet pas : le corps devrait s'éloigner d'une case.
- **Points visés** : ils suivent le volume. Les centres du dessus et de mi-hauteur sont au centre du corps : sur l'arête commune en cardinal, dans la case de référence en diagonale. Les coins arrière sont dans la case arrière. Les jambes sont exposées sur les flancs et à l'arrière.
- **Perception physique** : contact et obstruction portent sur le corps entier (§2.5).

### 2.7 Corps morts ou inconscients

- **Gabarit et ancrage.** Le mandat du 12 décembre 2026 (15:10:42 UTC) a fixé le même gabarit pour les corps. Je recommande aussi le même ancrage : la tête dans la case de référence, le corps vers l'arrière. Les corps restent traversables.
- **Création** : comme aujourd'hui, le volume du corps doit tenir dans la carte, hors obstacle fixe (M6-C01). C'est désormais la case arrière qui doit être libre, et non plus les bords de la case de référence.
- **Futur combat** :
  - la direction de chute est à décider ; proposition : vers l'arrière, sinon dans l'ordre canonique des autres orientations ;
  - le réveil sur une case occupée (Q4.19 : case voisine admissible avec un volume admissible, sinon réveil sur place, couché) sera à relire avec les deux cases du couché quand il sera mis en œuvre.

### 2.8 Sélection et ciblage

- **La règle du clic validée (silhouette) reste inchangée.**
  - Le pointeur sur les jambes, au-dessus de la case arrière, désigne le couché, comme les pieds qui débordent aujourd'hui (capture 17).
  - Les parties vides de la case arrière désignent la case.
  - Aucune nouvelle règle de désignation n'est nécessaire.
- **Lecture** : le cadre de sélection et le survol mettent en évidence les deux cases du couché.
- **Orientation vers une case** (touche F) : elle reste calculée depuis le centre de la case de référence, comme aujourd'hui.

### 2.9 Déplacements des autres unités

- La planification et l'exécution restent fondées sur les volumes exacts (M6-C09, M6-C10, M7-C10, QO-17) :
  - en cardinal, la case arrière d'un couché conscient n'est ni une destination ni un passage ;
  - en diagonale, elle peut l'être si le volume le permet ;
  - les corps restent traversables (ARB-B).
- Un couché ne marche pas (M7-C03 : ordre de marche refusé hors posture debout) : il n'y a aucune translation de couché à traiter.

### 2.10 Futures mécaniques de combat

Aucune n'est décidée ni commencée. Pour le futur incrément (`LOT-1T-PROPOSITION-INCREMENT-COMBAT.md`) :
- **exposition géométrique** (point D4 de cette proposition) : le couché derrière un couvert avant expose peu ; de flanc ou de dos, il expose le corps entier ;
- **effets de zone** : recommandation, le volume réel plutôt que les cases, par cohérence avec les collisions ;
- **corps-à-corps** : il reste à décider si l'on peut frapper depuis la voisine de l'une ou l'autre des deux cases ;
- **direction de chute** : voir §2.7 ;
- **objets lâchés** : dans la case de référence.

## 3. Décisions et données à modifier

Aucune n'est modifiée par cette étude (mandat, §5). Si la recommandation est adoptée :

| Décision ou donnée | Aujourd'hui | Modification proposée |
|---|---|---|
| A1 (`MEC-0003`, reprise pour `MEC-0005` et `MEC-0006`), 1P-Q2, M6-I05, M6-C01 | au repos, l'emprise est centrée sur sa case | toute unité est ancrée sur sa case de référence ; debout et à genou centrées ; couché : volume décalé de 750 mm vers l'arrière ; case arrière |
| S10, Q5.2 (avec QO-17) | case occupée infranchissable ; un emplacement stable distinct par unité consciente ; application par les volumes réels | texte inchangé ; préciser que l'emplacement d'un couché est sa case de référence, et que S10 reste appliquée par son volume. Conséquence : en diagonale, la case arrière peut accueillir une autre unité (§7, point 2) |
| M7-C01 et section 6 de `MEC-0007` (données) | œil couché à 350 mm, 750 mm devant le centre du volume centré | volume couché décalé de −750 mm (validation : décalage inférieur à la demi-longueur) ; œil couché au centre de la case, même point du corps |
| M7-C02 (points visés) | centres du dessus et de mi-hauteur « sur l'axe » de la case | centres pris au centre du volume réel ; règle de l'œil inchangée |
| M7-C03 | volume de la nouvelle posture « centré sur la case » | volume de la nouvelle posture placé selon l'ancrage |
| M7-C04 | pivot au centre de la case ; note : les deux sens d'un demi-tour balaient la même région | pivot inchangé ; note restreinte aux volumes centrés |
| noyau CT-08 (LOT-1M : D-2, CE-1, P-CE1) et 1P-Q4 | rotation autour du centre du rectangle, rayon unique | domaine étendu à un pivot strictement intérieur, avec un rayon par coin (§4) |
| Q4.19 (réveil) | case voisine admissible, sinon réveil sur place | à relire avec les deux cases du couché à sa mise en œuvre |
| scénarios (`ObservationScenario.cs`, données de test, client) | C1 en (14,1), corps centré, invisible à la création | à réajuster : avec l'ancrage, P1 verrait le corps C1 dès la création (17 890 mm < 18 000 mm) ; C1 en (15,1), par exemple, tient dans la carte ; prémisses de l'oracle à revérifier |

Le gabarit de 600 × 1 800 × 500 mm, la position des yeux dans le corps, la règle du clic, le bandeau et le journal restent inchangés. Les comportements validés par les huit essais devront être retrouvés après le réajustement des scénarios ; c'est à l'implémentation de le démontrer.

## 4. Noyau géométrique : la difficulté

**Ce que le noyau suppose aujourd'hui.** Le centre de rotation est le centre du rectangle, avec un seul rayon R² = a² + b² :
- `Footprint.Center` est le « centre de toute rotation », et `RadiusSquared` est unique ;
- c'est le cas dans `StepGeometry` (carte : `RestIsFree`, `RotationIsFree`, `Near`) et dans `ContactGeometry` (unités : `SweepOverlaps`, `SectorOverlaps`, `InteriorContacts`, `AddCornerCandidates`).

**Préfiltres** fondés sur une portée autour du centre de la case :
- `Near` (carte) ;
- `UnitOccupants.Bounds` (marche) ;
- le contact au repos (`Perception.cs`, `Touches`), qui borne chaque unité à sa demi-portée autour du centre de sa case : avec le décalage, les jambes vont jusqu'à 1 650 mm, et des contacts seraient manqués ;
- la portée de la vue.

**Ce qu'il faut.**
1. **Une pose décalée** : centre du rectangle = pivot − 750 × face, exact dans ℚ(√2) comme l'œil aujourd'hui, coins repérés depuis le pivot.
   - À faire passer partout où un volume est construit depuis une case : `UnitFootprints.Pose`, `BattleActions`, `BattleWalk`, `BattleValidation`, `Perception`, et les occupants de la planification construits depuis les unités connues.
2. **Un rayon par coin** dans les secteurs de rotation : 335 mm pour les coins avant, 1 677 mm pour les coins arrière.
   - Les fonctions de secteur prennent déjà le rayon en paramètre (`Collision.SectorOverlapsBox`, `ContactGeometry.SectorOverlaps`).
   - Pour P-CE1 (contacts d'une rotation sans chevauchement), les candidats se filtrent coin par coin, chacun avec son R_j².
3. **Des préfiltres** portés au plus grand rayon (1 677 mm) au lieu de la demi-diagonale.
4. **Une preuve à rédiger et à faire relire indépendamment.**
   - **Énoncé (D-2 à rayons inégaux).** La surface balayée par une rotation est la réunion des deux poses extrêmes et des secteurs des coins, chacun à son rayon. Les deux inclusions sont à démontrer.
   - **Balayage ⊂ réunion.** Le long d'une arête, la distance au pivot n'a qu'un minimum : chaque point d'arête balayé tombe donc dans une pose extrême ou dans le secteur du coin le plus éloigné de son côté.
   - **Réunion ⊂ balayage.** Cette inclusion exige que le pivot soit dans le rectangle.
   - **Hors du domaine, l'identité est fausse** (contre-exemples de la relecture) : avec un pivot extérieur, la réunion couvre des zones non balayées, d'où des refus à tort ; avec des proportions extrêmes, des zones balayées lui échappent, d'où des collisions manquées. Il faut donc valider le décalage (§2.1).
   - **P-CE1** se généralise : à un angle intérieur, un contact sans chevauchement ne peut être qu'un coin à son rayon.
   - **Contrôle numérique, qui n'est pas une preuve.** La différence entre la réunion et le balayage échantillonné tend vers zéro avec le pas : 102, 46 puis 23 mm² pour des pas de 0,02°, 0,01° et 0,005°, sur 2,2 m² balayés. La relecture n'a trouvé aucun contre-exemple avec le pivot intérieur, y compris pour des rotations d'un seul tenant de 90° à 180°.
   - C'est le principal risque de la solution.
5. **Transitions de posture** : aucune nouvelle classe (§2.3). **Translations** : aucune, le couché ne marche pas.

**Estimation du périmètre**, sans engagement :
- noyau : pose décalée, rayons par coin, préfiltres, avec ses tests ;
- moteur : donnée de décalage et sa validation, création, posture, rotation, points visés, contact au repos ;
- client : dessin, tête et cadre depuis la pose du moteur ;
- scénarios réajustés ;
- oracle, parité et acceptation indépendants à refaire sur les couchés.

## 5. Conséquences de jeu

| Situation | Actuel (centré) | Proposé (ancré) |
|---|---|---|
| se coucher face à un mur d'arête | refusé | accepté (550 mm ; 381,8 mm en diagonale) |
| se coucher face à un muret ou une caisse dans la case voisine | refusé (le corps entre dans la case) | accepté (600 mm ; 431,8 mm en diagonale) |
| se coucher dos à un mur | refusé | refusé (la case arrière doit être libre) |
| couché derrière un muret de 1 m | impossible sans s'éloigner d'une case | masqué et aveugle ; à genou, il voit par-dessus |
| deux couchés côte à côte | possible (900 mm d'écart) | inchangé |
| deux couchés de même sens en file, cases voisines | chevauchement de 300 mm en cardinal ; 321 mm d'écart en diagonale | inchangé : en cardinal, une case de référence sur deux (1 200 mm) |
| deux couchés tête contre tête, cases voisines cardinales | chevauchement de 300 mm | possible (1 200 mm) |
| deux couchés pieds contre pieds, cardinal | à deux cases (1 200 mm) | à trois cases (1 200 mm) ; à deux cases, chevauchement de 300 mm |
| un huitième de tour couché, mur sur une arête de la case | refusé | accepté si le mur n'est pas sur une arête balayée |
| pivoter couché vers une orientation cardinale, allié debout dans la case arrière d'arrivée | accepté | refusé |
| demi-tour couché | même région dans les deux sens | le sens compte |
| case arrière d'un couché conscient | — | infranchissable en cardinal ; en diagonale, seulement là où passe le corps |
| lecture | corps centré, débord de 150 mm | tête dans sa case, corps sur deux cases, sans débord en cardinal |

**Profondeur tactique.** Le couché devient la posture du couvert bas : l'avant est protégé, les flancs et l'arrière sont exposés et encombrants. Changer d'orientation coûte cher en place, ce qui donne du poids au choix de la posture.

## 6. Variantes écartées

- **Garder le centrage.** C'est le refus contre tout obstacle constaté par le propriétaire, avec des jambes qui dépassent devant comme derrière.
- **Centrer le corps entre les deux cases dans toutes les orientations.** La rotation ne serait plus rigide autour de la tête, et l'œil ne serait plus au centre de la case en diagonale (§2.2).
- **Pivoter couché en passant par la posture à genou**, sans toucher au noyau.
  - Cela modifie les coûts (équilibrage, `CLAUDE.md` §3).
  - Cela laisse pivoter là où le corps ne passe pas, contrairement aux collisions exactes.
  - C'est un repli possible seulement si la preuve du §4 échouait.
- **Appliquer S10 aux deux cases par une table d'occupation**, en plus des volumes.
  - En cardinal, cela ne change rien (§2.5). En diagonale, la case arrière deviendrait infranchissable, et deux couchés de même sens en file sur des cases diagonales voisines, possibles aujourd'hui à 321 mm, seraient interdits.
  - Mais cela ajoute un second mécanisme de blocage à la marche, à la planification, à l'obstruction (M6-C12), aux postures, aux rotations et à la création, à côté de QO-17.
  - C'est écarté pour la simplicité, mais c'est le choix à faire si le propriétaire veut deux cases strictement exclusives (§7, point 2).

## 7. Points soumis au propriétaire

1. Adopter l'ancrage proposé : tête et œil dans la case de référence, corps couché décalé de 750 mm vers l'arrière, dans les huit orientations ; même ancrage pour les corps.
2. Garder S10 et Q5.2 appliquées par les volumes (QO-17).
   - Les deux cases du couché servent à la lecture et à la désignation.
   - Conséquence assumée : en diagonale, la case arrière peut accueillir une autre unité si le volume le permet.
   - Sinon, choisir la table d'occupation du §6.
3. Rotation couchée à pivot sur la tête, avec un volume balayé calculé exactement. Il faut pour cela accepter l'extension du noyau et sa preuve (§4) comme première étape.
4. Les modifications de décisions et de données listées au §3, à inscrire au registre après validation.
5. À trancher avec le combat, pas maintenant : direction de chute, effets de zone, corps-à-corps.

**Ordre de mise en œuvre suggéré**, après validation :
1. preuve et extension du noyau, relues indépendamment ;
2. moteur ;
3. scénarios réajustés ;
4. client ;
5. tests d'acceptation indépendants ;
6. essai du propriétaire.

## 8. Méthode, vérifications et limites

- **Lectures** :
  - code : `UnitFootprints.cs`, `Footprint.cs`, `StepGeometry.cs`, `ContactGeometry.cs`, `Collision.cs`, `BattleActions.cs`, `Perception.cs`, `BattleWalk.cs` ;
  - `GAMEPLAY-DECISIONS.md` : A1, S10, Q5.2, QO-17, 1P-Q2, M6-C01, M6-I05, M7-C01 à M7-C05, Q4.18 et Q4.19 ;
  - `LOT-2A-MOUVEMENT-TACTIQUE.md`, `LOT-1T-PROPOSITION-INCREMENT-COMBAT.md` ;
  - Kowlting, `DECISIONS.md` : trente-neuvième et quarantième révisions.
- **Mesures** :
  - outil : script Python, avec la bibliothèque shapely, en flottants, hors dépôt et non versionné ;
  - repère du moteur ; mur standard de 100 mm sur une arête et sur toute sa longueur ; muret = case infranchissable de 1 000 mm ;
  - rotations calculées par réunion de poses échantillonnées tous les 0,25° à 0,5° ;
  - chiffres concernés : surfaces par case, dégagements, arêtes et voisins chevauchés, rayons, coupe ;
  - **calculé, non exécuté dans le moteur** : le moteur ne sait pas encore décaler un volume. Les tests exacts de l'implémentation devront confirmer ces chiffres, en particulier les cas serrés (47 mm, 321 mm).
- **Schémas** : SVG générés par le même script, contrôlés visuellement après rendu.
- **Relecture indépendante** (agent distinct, sans modification du dépôt).
  - **Verdict** : « CONFORME AVEC RÉSERVES ».
  - **Chiffres** : il a recalculé avec son propre code tous les chiffres géométriques, qui concordent : surfaces, dégagements, écarts, rayons, arêtes et voisins des rotations, enveloppe des transitions, contrôle numérique de D-2.
  - **Code** : il a vérifié les affirmations sur le code et le noyau.
  - **Constats importants, tous corrigés :**
    - S10, Q5.2 et A1 étaient touchées mais absentes du §3 ;
    - les scénarios devaient être réajustés : C1, vu dès la création avec l'ancrage, contredisait l'affirmation « huit essais inchangés » ;
    - le premier « muret » était un mur d'arête bas, qui n'existe pas dans les règles ; §2.6, schéma 05 et dégagements sont refaits avec une case basse.
  - **Constats mineurs, corrigés :**
    - tableau des rotations complété depuis les diagonales ;
    - préfiltre du contact au repos et acheminement du décalage ajoutés ;
    - citation de Q4.19 alignée sur la décision ;
    - affirmations surévaluées tempérées : volume balayé « exact », position de l'œil, côtés de rotation, case arrière, 381,8 mm ;
    - preuve : les deux inclusions, P-CE1 coin par coin, validation du décalage ;
    - schémas 02 et 05 corrigés.
  - **Remarques prises en compte** : citation d'OXCE restreinte à ce que dit LOT-2A ; « point D4 » de la proposition de combat ; ancrage des corps présenté comme une recommandation ; jargon réduit ; points visés précisés en diagonale ; muret contourné hors de l'axe.
- **Correction après remise** (12 décembre 2026). Le propriétaire a relevé que deux couchés de 1 800 mm, de même orientation, alignés sur deux cases voisines de 1 500 mm, se chevauchent toujours de 300 mm.
  - L'étude affirmait à tort, au résumé et au §5, qu'avec l'ancrage ils tenaient en file sur des cases voisines.
  - Corrigé au résumé et aux §1, §2.5, §5 et §6.
  - Les écarts entre couchés alignés ont été recalculés avec le même outil, et l'équivalence cardinale a été vérifiée par énumération.
- **Non vérifié** :
  - le ressenti en jeu et la lisibilité d'un corps sur deux cases ;
  - la preuve D-2 étendue ;
  - le coût en performances du rayon de 1 677 mm dans les préfiltres.
- **Dépôt** : seuls ce rapport, ses schémas et la transcription du mandat (avec son index) sont ajoutés. Moteur, client, tests, registres et harnais ne sont pas modifiés.
