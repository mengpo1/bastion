# Bastion — Se déplacer dans sa posture : marche basse et reptation (étude LOT-1U)

**Date :** 13 décembre 2026. **Mandat :** LOT-1U v1.0 du propriétaire, 13 décembre 2026 (`docs/mandates/BASTION-MANDAT-LOT-1U-v1.0-transcription.md`). **Base :** `main` à `c032a58` (PR nº 42 fusionnée). **Branche :** `claude/lot-1u-deplacements-postures`. **Annexes :** démonstrations géométriques (`LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-DEMONSTRATIONS.md`) ; schémas (`LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-SCHEMAS/`), tracés depuis la géométrie exacte. **Relecture indépendante :** `LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-RELECTURE.md` (§12).

> **Étude, sans implémentation.** Elle ne modifie ni le moteur, ni le client, ni les registres, et ne décide rien. Une « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire (§8). Les coûts sont des valeurs d'essai, sans valeur d'équilibrage. Aucune étude générale n'est refaite, et rien n'est repris d'OXCE (décision D4 de `docs/references/OXCE-BASELINE.md`).
>
> Marques, reprises de la synthèse MEC-0008 (`docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md`) et complétées :
> - **[A]** : fiche acceptée ; **[R]** : sous-décision validée d'une fiche reportée ;
> - **[O]** : comportement d'OXCE rapporté par `docs/reviews/LOT-2A-MOUVEMENT-TACTIQUE.md`, sans fidélité revendiquée ; **[K]** : Kowlting ;
> - **[NOUV]** : recommandation nouvelle de la présente étude ;
> - **[OUV]** : question technique non résolue ;
> - **[NV]** : non vérifié.
>
> « l. » renvoie aux lignes de `docs/gameplay/GAMEPLAY-DECISIONS.md` ; les chemins de code sont relatifs à `src/Bastion.Simulation/`, sauf mention.

## En bref

- **Un seul ordre, « se déplacer », exécuté dans la posture courante** [NOUV] :
  - debout, la marche actuelle, inchangée ;
  - à genou, une **marche basse**, orientée comme la marche, avec le volume agenouillé : pas de quatrième posture ;
  - couché, une **reptation** à orientation fixe, dans les huit directions : avant, recul, côtés et obliques. Les rotations restent des actions explicites.

  Aucun changement automatique de posture : se relever reste une action distincte (Q4.18, 1Q-T1).
- **Faisabilité.** La marche basse a exactement la géométrie de la marche : seuls ses coûts changent. La reptation translate le volume couché décentré sans le tourner : le noyau la calcule déjà exactement, sans extension géométrique (démontré ; éprouvé sur 3 588 translations de couché à cap différent de la direction, parmi 77 772 contrôles). Il manque des tests, et la séparation du cap et de la direction dans le moteur.
- **Coûts d'essai.** Marche basse : 6 TU par pas. Reptation : 8 TU vers l'avant, 10 TU dans les autres directions. L'énergie vaut à peu près la moitié des TU. Jusqu'à deux ou trois cases selon la direction, les modes bas coûtent moins que « se relever, marcher, reprendre sa posture » : c'est le repositionnement derrière un obstacle. Au-delà, la marche debout redevient la plus économique.
- **Couvert.** La moindre visibilité découle de la seule géométrie. Dans la touche 0, la caisse de 1 300 mm masque un soldat à genou ; le muret de 1 000 mm masque un couché aux tireurs éloignés, pas un soldat à genou.
- **Combat.** En T1 et T2, sans tir de réaction ni mémoire des positions, être vu pendant le trajet reste sans conséquence : les modes bas y valent par l'économie de TU, la posture conservée et la position finale. Leur furtivité comptera avec la surveillance (T4). D8 et D14 de la synthèse MEC-0008 restent valables ; D17 et D19 sont à amender.
- **Quatre décisions** (§8) : le modèle de locomotion, les coûts d'essai, le calendrier, l'inscription.
- **Incrément jouable** (§9) : U1, la marche basse avec un aperçu du trajet et du coût, petit et utile dès T1 ; U2, la reptation, en parallèle de T1 et avant T2.

## 1. Point de départ

### 1.1 Décisions existantes

| Règle | Contenu | Pour ce lot |
|---|---|---|
| Q4.18 [R] (l. 237) ; 1Q-T1 [A] (l. 1209) | se coucher, s'agenouiller et se relever sont des actions distinctes ; la recherche et l'exécution d'une marche ne changent pas la posture. « Ouvert : coûts ; seuils de ressaut et marche des autres postures » | principe maintenu ; point ouvert à trancher |
| B-8 [R] (l. 1040, appliquée par renvoi dans `MEC-0006`) ; M6-C09 [A] (l. 1089) ; M7-C03 [A] (l. 1294) | l'ordre de marche vise une unité « apte et debout » ; une unité non debout est refusée, sans débit ni redressement | à restreindre (§6) |
| D4 de `MEC-0007` [A] (l. 1272 ; §5, l. 1320 ; §7, l. 1346) | « La marche agenouillée et la reptation restent hors périmètre » | exclusion à lever |
| Q4.17 [R] (l. 236) | « l'unité s'oriente vers le pas engagé, sans supplément de TU ni d'énergie » ; le volume balayé par la rotation est contrôlé | maintenue pour la marche et la marche basse ; exception pour la reptation |
| A1 à A9 de `MEC-0003` [A] (l. 511-552) ; arbitrage A-6 du LOT-1K [R] (l. 1039 ; M6-C10, l. 1090) | trajet diagonal en L par le centre d'une case intermédiaire (A2), passage choisi par priorité N, E, S, W (A3) et figé dès la planification (arbitrage A-6), rotation au centre de la case de départ (A5, A7), facteur de terrain (A6 de `MEC-0003`), refus atomiques (A9) | inchangés ; trajets réutilisés à cap fixe |
| Q3.7 à Q3.9, Q3.13 [R] (l. 210-211) | pas orthogonal : 4 TU et 2 d'énergie ; diagonale : TU × 1,5 arrondi inférieur, énergie × 1,5 arrondi supérieur | inchangées ; barèmes propres aux nouveaux modes |
| D2 de `MEC-0007` [A] (l. 1270) | 4 TU par transition simple, 8 TU entre couché et debout, sans énergie | inchangée |
| C3, C5 [A] (l. 1266, 1268) | seule la géométrie joue : « Un obstacle bas peut masquer un personnage agenouillé sans masquer un personnage debout » ; aucun bonus de posture | fondement de la moindre visibilité |
| Gabarit et ancrage couchés [A] (l. 1334-1339) | 600 × 1 800 × 500 mm, ancré par la tête : centre 750 mm derrière le centre de la case de référence, corps de + 150 à − 1 650 mm le long de la face ; œil à 350 mm, au centre de cette case ; aucune case réservée | conservés tels quels |
| M7-C04 [A] (l. 1295) | rotation volontaire, au coût du profil par huitième (1 TU pour le profil de test) ; un couché pivote sur sa tête (rapport LOT-1T, §20) | inchangée |
| M6-C12, M6-C13, M6-C16, M7-C08, M7-C10 [A] | obstruction, rencontres, non-fuite, interruption par découverte, planification sur la vue du camp | valables dans tous les modes, sans réécriture |

### 1.2 Références

- **OXCE** [O] : quatre modes de marche, dont le pas de côté, désactivé par défaut (`LOT-2A`, §2, ligne 7) ; rotation gratuite pendant la marche (ligne 8) ; un agenouillé se relève avant de marcher (`LOT-2A`, §6 ; `UnitWalkBState.cpp:101-117`). Bastion s'en écarte volontairement : le mandat demande de progresser sans redressement systématique.
- **Kowlting** [K] : aucune posture jouable, aucune reptation. Recherche ciblée au commit `05eed1e` : ni « posture », ni « agenouill », ni « accroupi », ni « reptation » dans `src/` ; seules les unités tombées sont dessinées « à terre » (`src/rendu/plateau.lua`, l. 142).
- **LOT-1T** : ancrage du couché par la tête ; noyau exact de rotation sur un pivot décentré (`docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE.md`) ; synthèse des arbitrages MEC-0008, dont D1 à D21 restent ouverts.

## 2. Solution recommandée [NOUV]

### 2.1 Un ordre, trois modes

| Posture | Mode | Volume ; œil | Orientation pendant l'ordre | Un pas |
|---|---|---|---|---|
| debout | marche, inchangée | 600 × 600 × 1 800 ; 1 650 mm | orientée : rotation gratuite vers le pas (Q4.17) | rotation au centre de la case, puis translation droite ou en L (A2, A3, A5, A7) |
| à genou | marche basse | 600 × 600 × 1 200 ; 1 050 mm | orientée, de même | identique, avec le volume agenouillé |
| couché | reptation | 600 × 1 800 × 500, décentré ; 350 mm | fixe : aucune rotation | translation droite ou en L du volume décentré, sans rotation |

- **Commande.** Un clic dans la zone, comme aujourd'hui ; le mode suit la posture prise par D, G ou C. Aucune touche nouvelle.
- **Marche basse à genou, sans quatrième posture.** L'emprise au sol est celle du debout, et les contacts se jugent en plan (A2 ; `MEC-0007` §1, l. 1247) : zone, chemins, passages et rotations sont ceux de la marche. Une posture « accroupie » distincte serait aujourd'hui sans effet observable, puisque la vue n'est réévaluée qu'après chaque pas (E3, l. 1275 ; M7-C09, l. 1300) ; elle doublerait les transitions et ajouterait une touche. Elle deviendrait nécessaire si :
  - le propriétaire voulait un soldat courbé plus haut qu'à genou, par exemple 1 400 mm, donc visible au-dessus d'une caisse ;
  - le tir de réaction (T4) évaluait l'unité pendant le pas ;
  - des modificateurs de combat distinguaient la posture, ce que C5 exclut.
- **Reptation à orientation fixe.** Le couché garde sa face pendant tout l'ordre : il recule ou se décale le long d'un muret sans quitter la menace des yeux. Deux variantes sont écartées :
  - la reptation orientée, qui pivoterait sur la tête avant chaque pas : ses pieds balaient un rayon de 1 677 mm, d'où des refus fréquents près des couverts (§3.3) ; elle tournerait le dos à la menace en reculant ; sa recherche coûte environ deux fois celle de la marche (1,7 à 2,4 fois, §4.3) ;
  - la reptation limitée à l'axe avant-arrière : la zone deviendrait une ligne, et se décaler le long d'un muret demanderait deux rotations gourmandes en place.

### 2.2 Mouvements retenus en reptation

| Mouvement | Situation tactique | Retenu |
|---|---|---|
| avant | longer un muret, gagner un couvert | oui |
| recul | quitter une crête en gardant la menace dans son champ | oui ; les pieds ouvrent la voie : il faut de la place derrière |
| latéral (± 90°) | se décaler derrière un muret ou une caisse, face à la menace, pour regarder ou tirer | oui : c'est « changer de position derrière un obstacle » |
| obliques (± 45°, ± 135°) | contourner l'angle d'une caisse | oui, en L comme la marche (A2) : sans eux, un couché orienté en diagonale n'atteindrait qu'une case sur deux |
| diagonale en ligne droite | — | non : A2 maintenue ; ce serait une extension du noyau, plus permissive que le L dans l'axe d'un couché orienté en diagonale, et entre deux unités voisines pour toutes les postures (§3.1, §3.2) |
| pivot pendant le trajet | contourner un angle | non : les rotations restent explicites (Z, X, F), et une rotation simultanée échappe aux outils exacts (§3.1) |

### 2.3 Orientation, zone et chemin

- **Changer de direction sans changer d'orientation.** Un rampant enchaîne avant, côté et obliques sans tourner. Ses rotations restent celles de M7-C04 : Z, X ou F, au coût du huitième, sur la tête.
- **Reculer en gardant son champ de vision.** C'est naturel en reptation. Debout ou à genou, l'unité recule en marchant, donc en se retournant, puis refait face par F : le demi-tour coûte 4 TU. Un pas « à cap fixe » debout ou à genou, par une touche modificatrice, est reporté (§8, L1) ; [O] le pas de côté d'OXCE est désactivé par défaut.
- **Zone atteignable** (Z1, l. 90 ; M7-C10). Elle se calcule sur la vue du camp, dans le mode de la posture courante, avec les TU et l'énergie. En reptation, l'orientation est constante :
  - l'état de recherche est la case ; le coût d'un pas dépend de sa direction relative (§5.1) ;
  - la destination est la case de la tête, admise si tout le volume y tient ;
  - la zone devient donc asymétrique.
- **Chemin.** G4 et Q4.16 (l. 235) sont inchangées : les TU, puis l'énergie, puis le départage lexicographique. Le passage diagonal suit A3 et il est figé dès la planification (A-6).
- **Aucune posture automatique.** La zone ne montre que la posture courante. Pour aller loin et vite, le joueur se relève (D), puis clique.

### 2.4 Interface

- **Bandeau et message.** Ils nomment la posture et le mode, par exemple « couché — reptation » ou « Zone atteignable de P4 (marche basse) : n cases ».
- **Aperçu au survol** [NOUV], utile aussi debout. Aujourd'hui, rien ne montre le trajet ni le coût avant le clic, même debout (`src/Bastion.Client.Godot/BattleBoard.cs`). En survolant une case de la zone, le joueur verrait :
  - le trajet prévu, en trait clair ;
  - le coût et les ressources restantes, par exemple « 3 pas, 24 TU, 12 E ; restent 36 TU » ;
  - le volume final en filaire avec sa face et, pour un couché, ses deux cases, comme au survol du LOT-1T.

  Le moteur fournit tout l'aperçu ; le client ne calcule aucune règle (M6-I01).
- **Animation.** La relecture pas à pas existante (0,25 s par pas) déplace la silhouette de la posture ; le rampant glisse sans tourner. Une animation propre de la marche basse relève de la direction artistique, hors incrément.
- **Reculer d'une case, couché.** La case visée est sous les jambes, où le clic désigne le soldat lui-même (arbitrage M2, `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md`). On passe par Alt ou par « Terrain », déjà acquis. Une exception à M2 ne serait proposée que si l'essai la réclame.
- **Conservés :** D, G, C, Z, X, F, Alt, le bandeau d'événements et le débogage. Aucune refonte graphique.

## 3. Faisabilité géométrique

Statuts :
- **démontré** : preuve écrite, dans le dépôt ou dans l'annexe des démonstrations (Dém. 1 à 9) ;
- **éprouvé** : calcul exact dans ℚ(√2), ou banc du noyau réel, exécutés hors du dépôt ; ce n'est pas une preuve ;
- **conjecturé** : non vérifié.

### 3.1 Ce que le noyau couvre

| Mouvement | Debout, marche | À genou, marche basse | Couché, reptation |
|---|---|---|---|
| translation orthogonale | couverte, testée | couverte : même géométrie plane que debout (Dém. 5) | couverte, démontré (Dém. 1 à 3) ; **aucun test du dépôt** |
| pas en L (A2) | couvert, testé | couvert | couvert, cap diagonal compris ; aucun test du dépôt |
| rotation sur place, ou sur la tête | couverte, testée | couverte | couverte, testée (noyau du LOT-1T) |
| suite de mouvements | couverte : conjonction exacte (Dém. 4) | couverte | couverte, sans portion de rotation |
| diagonale en ligne droite | extension, contraire à A2 et G1 | de même | de même |
| rotation et translation simultanées | hors des outils exacts (Dém. 7) | de même | de même |

- **La reptation à cap fixe ne demande aucune extension géométrique.** `StepGeometry.TranslationIsFree(from, to, heading)` et `UnitOccupants.TranslationIsFree` prennent déjà un cap distinct de la direction et un corps décalé.
  - Le volume balayé par une translation est l'enveloppe convexe des deux poses (Dém. 1).
  - Pour un déplacement orthogonal, les axes testés sont complets quels que soient le cap et le décalage (Dém. 2).
  - Les préfiltres et les bords de carte restent exacts pour un corps décalé (Dém. 3).
  - Contre les unités, D-5′ vaut pour tout polygone convexe et tout déplacement (démontré et relu lors de la consolidation du noyau : `docs/reviews/LOT-1M-CLOTURE.md`, §5).

  Éprouvé : sur 77 772 contrôles du noyau réel, dont 3 588 translations de couché à cap différent de la direction, aucun écart avec un oracle exact indépendant sur les translations orthogonales ; les seuls écarts sont les 96 refus à tort de la diagonale droite du gabarit d'essai 1 600 × 1 600 (ci-dessous).
- **Ce qui manque :** des tests (§3.4), la séparation du cap et de la direction dans le moteur (§4.1) et la levée du refus de B-8.
- **Marche basse.** La hauteur du corps n'entre dans aucun prédicat de déplacement, et l'agenouillé a l'emprise du debout (600 × 600, sans décalage) : les résultats sont les mêmes partout (Dém. 5). Cela cesserait si un obstacle de hauteur partielle bloquait le déplacement ; aujourd'hui, la hauteur d'un bloc ne sert qu'à la ligne de vue (l. 1247).
- **Diagonale en ligne droite.** Contre les obstacles fixes, `StepGeometry` omet l'axe perpendiculaire au déplacement quand le cap est cardinal. Le test ne peut alors errer que par excès, en refusant à tort (Dém. 2).
  - Éprouvé : 96 refus à tort pour un gabarit d'essai de 1 600 × 1 600 ; aucun pour le debout et le couché sur des obstacles de grille, sans preuve générale.
  - Le défaut est sans effet aujourd'hui : le moteur ne translate que le long d'un côté de case.
  - Si cette règle était un jour retenue, il faudrait ajouter cet axe, un vecteur entier sans arithmétique nouvelle, et ses tests. Un mur du coin commun, ou une case latérale infranchissable, la bloque quelle que soit la largeur du corps (Dém. 8).
- **Rotation pendant la translation.** Les coins décriraient des trochoïdes, ni droites ni cercles (Dém. 7). Aucun prédicat exact ne s'y applique, et aucune décision exacte simple n'est connue (conjecturé). On décompose donc, comme aujourd'hui : rotation, puis translations.
- **Un seul mécanisme de collision.** Obstacles fixes, murs d'arête, cases infranchissables, bords, unités connues et inconnues : tout se juge sur le volume réel, et aucune case n'est réservée. Les contrôles topologiques (case d'arrivée, mur sur l'arête) sont impliqués par les contrôles physiques : ils ne changent que le motif du refus (Dém. 6). Les corps morts ou inconscients ne sont jamais des occupants : ramper dessus ne demande aucune géométrie, mais étendre ARB-B relève de la décision (§6).
- **Précaution.** Le lemme du réseau (L, C1, C3) suppose des unités centrées (hypothèse H3 du lemme, `docs/reviews/LOT-1P/02-MATRICE-NORMATIVE.md`, sans rapport avec l'Hostile H3). Il ne doit pas servir à raccourcir un contrôle de reptation ; aucun code de `src/` n'en dépend.

### 3.2 Ce que le terrain exige d'un couché

Couché de cap N, tête sur (0,0), corps sur (0,1). Tous les obstacles isolés d'une fenêtre de 7 × 7 cases ont été essayés : case infranchissable, mur de 100 mm sur une arête, unité debout. La fenêtre est exhaustive pour un pas (Dém. 9) ; chaque cas est calculé exactement et recoupé par le noyau réel (éprouvé).

| Mouvement | Cases à dégager en plus de la pose de départ | Murs bloquants | Unités debout bloquantes |
|---|---|---|---|
| avant | (0,−1) | 1 | (0,−1) |
| recul | (0,2) | 1 | (0,2) |
| latéral, vers l'est | (1,0), (1,1) | 3 | (1,0), (1,1) |
| oblique NE, en L par N | (0,−1), (1,−1), (1,0) | 4 | (0,−1), (1,−1), (1,0) |
| oblique NE, en L par E | (1,−1), (1,0), (1,1) | 4 | (1,−1), (1,0), (1,1) |
| oblique NE, en ligne droite | (0,−1), (1,−1), (1,0), (1,1) | 6 | (1,−1), (1,0) |
| rotation N → E, sur la tête | (−1,0), (−1,1) | 3 | (−1,0) |

![Couché de cap N : ce que chaque mouvement exige du terrain](LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-SCHEMAS/01-couche-cap-N-reptation-ou-rotation.svg)

- Pour se décaler vers l'est, la reptation latérale ne demande que l'est. La rotation vers l'est fait balayer l'ouest par les pieds (rayon de 1 677,05 mm), c'est-à-dire le côté que l'unité quitte.
- Orienté en diagonale, un couché qui avance dans l'axe de son corps ne demanderait, en ligne droite, que sa pose d'arrivée ; chaque L demande une case et deux murs de plus. Contre les obstacles fixes, c'est le seul cas où la ligne droite serait plus permissive que le L, en avant comme à reculons. Contre les unités, elle l'est pour tout corps : elle passe entre deux unités dont chacune bloque l'un des L (éprouvé par la relecture). Pour le debout, l'agenouillé et le couché orienté dans l'axe du pas, ces unités occupent les deux cases latérales du pas ; pour le couché de cap N du tableau, (0,−1) et (1,1).
- Debout et à genou, les exigences ne dépendent pas du cap.

![Pas NE du couché, en L ou en ligne droite, selon le cap](LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-SCHEMAS/02-couche-pas-obliques-L-ou-droit.svg)

### 3.3 Conséquences de jeu (éprouvé)

- **Derrière une rangée de caisses, à côté d'un allié couché.** Le décalage latéral passe : 600 mm le séparent des caisses, et l'allié reste à 900 mm. La rotation vers l'est est bloquée par l'allié, que la pose finale chevaucherait déjà.
- **Le long d'un mur.** Couché de cap N, mur à l'ouest, il ne peut pas tourner vers l'est, même d'un huitième, car ses pieds heurtent le mur ; il peut tourner vers le mur. Un pas latéral vers l'est rend ensuite la rotation libre.
- **Passages étroits.**
  - Dans un couloir d'une case, un couché avance ou recule, avec 400 mm de jeu par côté entre murs de 100 mm (450 mm entre cases infranchissables), mais ne tourne pas et ne s'y tient pas en cap diagonal.
  - Il ne prend pas un angle de couloir : il s'agenouille, tourne, avance, puis se recouche, chaque étape étant libre.
  - Il franchit une porte d'une case dans l'axe de son corps seulement ; de côté, il faut deux cases d'ouverture ; en diagonale, le passage est bloqué, comme à un pincement.
- **Couchés voisins.** Alignés dans l'axe sur des cases voisines, deux couchés se chevaucheraient de 300 mm. Une file de couchés exige donc deux cases d'intervalle, et un recul vers un couché placé deux cases derrière est bloqué. Côte à côte, 900 mm les séparent ; la rotation dont les pieds balaient le voisin échoue, l'autre reste libre.

Ces contraintes découlent du volume réel décidé par le propriétaire ; aucune ne demande de règle nouvelle. L'essai dira si elles gênent.

![Derrière une rangée de caisses : reptation latérale ou rotation](LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-SCHEMAS/03-derriere-les-caisses-reptation-laterale.svg)

### 3.4 Tests à prévoir pour la reptation

- **Oracles.** L'oracle exact du dépôt (`ExactOracles.MinkowskiTimes`, `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactOracles.cs`, l. 485) appliqué à des emprises décalées : les tests actuels n'en construisent que de centrées (`tests/Bastion.Simulation.Tests/Battle/BattleHiddenAcceptanceKit.cs`, l. 322). La parité de `CollisionParityTests` (`tests/Bastion.Simulation.Tests/Movement/Geometry/CollisionParityTests.cs`) étendue au gabarit couché : 8 caps, 4 déplacements.
- **Cas limites.** Contact exact admis (couloir de 600 mm pour un corps de 600 mm) ; 400 et 450 mm de jeu en couloir ; couchés voisins à 300 et à 1 200 mm ; bords de carte en latéral et en recul ; cap diagonal.
- **Sabotages qui doivent faire échouer un test.**
  - Décalage de signe inversé (+ 750 mm).
  - Décalage retiré des coins.
  - Cap remplacé par la direction.
  - Rayon du pivot centré (948,7 mm) au lieu de 1 677,05 mm dans le préfiltre : seul un mur épais, d'environ 1 150 à 2 600 mm selon le mouvement, le détecte.

## 4. Faisabilité technique

### 4.1 Le moteur actuel (inspecté)

- `BattleWalk.Check` (`Battle/BattleWalk.cs`, l. 208-224) refuse toute unité non debout (`NotStanding`, B-8).
- Plusieurs endroits supposent que l'orientation après un pas est sa direction :
  - la recherche (`Movement/PathSearch.cs`, l. 79), qui explore les états (case, orientation) ;
  - `BattleWalk.Plan` (l. 71) ;
  - `MovementModel.ComputeStepPlan` (`Movement/MovementModel.cs`, l. 215-249 et 286) et `EvaluateStep` (l. 109) ;
  - `Battle/PhysicalDetection.cs` (l. 53, 82, 84 et 107-117).
- Les primitives de translation prennent déjà le cap séparément de la direction du pas (§3.1).
- L'exécution conserve posture et volume, réévalue la perception après chaque pas et applique M7-C08 (`BattleWalk.cs`, l. 177-185). La perception lit l'œil de la posture courante (`Battle/Perception.cs`, l. 116-142) : rien n'est à ajouter pour que la marche basse voie depuis 1 050 mm et la reptation depuis 350 mm.

### 4.2 Évolutions [NOUV]

- **Un mode déduit de la posture**, passé par un constructeur interne de `MovementModel` : une fonction de coût et une politique d'orientation, orientée (comme aujourd'hui) ou fixe. Les constructeurs publics, et donc la parité de `MEC-0003`, restent intacts (M6-I03, M7-I01).
- **Reptation.** La recherche reste sur (case, orientation), mais n'explore que le cap initial. Les endroits listés au §4.1 lisent la politique du mode. Le pas exécuté et le pas communiqué passent par le même `EvaluateStep` (`Battle/BattleWalk.cs`, l. 109 et 322) : un oubli dans ce code commun resterait silencieux, et un oubli propre à `PhysicalDetection` pourrait lever l'exception de contradiction (l. 271-273). D'où le sabotage « cap remplacé par la direction » (§3.4), indispensable.
- **Coût par direction relative.** Classe r = min(k, 8 − k), où k est l'écart en huitièmes entre l'orientation et le pas : 0 avant, 1 avant-oblique, 2 latéral, 3 arrière-oblique, 4 arrière. Base par classe et par mode, puis facteur de terrain et règle des diagonales, dans l'ordre de `MovementRules.CostOf`. Le coût reste calculé avant tout contrôle physique (A9).
- **Données.** `UnitProfile` reçoit deux tables facultatives, pour l'agenouillé et pour le couché. `BattleValidation.CheckProfile` exige au moins 1 TU par classe, ce qui garantit la terminaison de la recherche. Sans table, le refus `NotStanding` demeure : les touches 5 à 9 ne changent pas.
- **Tests existants à modifier, sur décision et non en silence.** `tests/Bastion.Simulation.Tests/Battle/ObservationAcceptanceTests.cs` (l. 161) et le contrôle fumée « noAutoStand » (`src/Bastion.Client.Godot/BattleSmokeTest.cs`, l. 3435-3439) attendent le refus de P4 agenouillé (U1) ; `tests/Bastion.Simulation.Tests/Battle/ObservationEyeAcceptanceTests.cs` (l. 712), celui d'un couché (U2). Ils garderaient « aucun redressement » ; l'ordre deviendrait accepté dans la posture. Les autres attentes de `NotStanding` portent sur des profils sans table et restent inchangées.

### 4.3 Performance (mesurée)

Banc jetable sur une copie hors dépôt ; médianes de 10 calculs après 2 chauffes, en Release ; fourchettes sur trois exécutions (« Passed: 1 », code de sortie 0). Même barème que la marche dans toutes les lignes, pour comparer les tailles de zone.

| Zone, 60 TU, 100 d'énergie | Touche 0 (16 × 12), P1 | 30 × 30, 24 unités |
|---|---|---|
| debout, actuelle | 229-289 ms ; 138 cases | 560-644 ms ; 304 cases |
| agenouillé, orienté | 192-256 ms ; 138 | 537-606 ms ; 304 |
| couché, orienté (écarté) | 505-544 ms ; 116 | 1 192-1 340 ms ; 277 |
| couché, cap fixe | 42-45 ms ; 144 | 89-120 ms ; 305 |

- Presque tout le temps (≈ 99 %) passe dans la géométrie exacte des plans de pas, surtout celle de la carte. La marche basse ne coûte rien de plus ; la reptation à cap fixe, avec 8 plans par case au lieu de 64, coûte cinq fois moins.
- [NOUV, technique] Un cache de la géométrie de la carte, partagé entre les appels puisque la carte est fixe (B-7), deviendra nécessaire avant l'IA de T2, qui multiplie les calculs de zone (gain de l'ordre de 90 % [NV]). L'incrément n'en a pas besoin.
- Mêler des pas à cap fixe à la marche debout rendrait sa zone dépendante de leurs coûts, pour environ 35 à 70 % de temps en plus (une seule exécution [NV]) : raison supplémentaire de reporter ce mode.

### 4.4 Client et IA

- **Aperçu.** `ReachableZone.PathTo(cell)` (`Battle/BattleResults.cs`, l. 533) donne déjà le trajet, les TU et l'énergie. L'orientation finale viendrait d'un nouveau `ReachableZone.FinalOrientationAt(cell)`, plutôt que d'un élargissement de `PlannedPath`, type public de `MEC-0003`. Le fantôme du couché se place avec les fonctions existantes `BattleRules.BodyCenter` et `UnitCells`.
- **Préparer l'IA sans la concevoir.** Une fonction pure de la vue, `BattleRules.MovementOptions(SideView view, UnitId unit)` [NOUV], donnerait pour chaque posture :
  - le coût de la transition, nul pour la posture courante, et sa faisabilité sur la vue ;
  - les ressources restantes ;
  - la zone du mode de cette posture, avec, pour chaque case, le chemin, le coût et l'orientation finale ;
  - l'option « rester », sans coût.

  Elle couvre les quatre choix énumérés au §10 du mandat (voir §7). Sa signature n'ouvre que la vue : aucune unité cachée n'y est lisible (M6-I09), ce qu'un test jumeau vérifierait. Le joueur, l'aperçu et l'IA la partageraient.
- **Hors de ce lot.** La marche reste propre au Joueur (`BattleWalk.cs`, l. 178, 313, 335-336 et 359 ; `BattleRules.cs`, l. 62) ; l'ouvrir aux autres camps relève de T2. Trois zones par Hostile, sans cache, prendraient de 7 à 20 s pour 12 Hostiles sur 30 × 30 [NV, extrapolation].

## 5. Ressources et perception

### 5.1 Coûts d'essai [NOUV]

Valeurs par profil, sur terrain normal, configurables. Le facteur de terrain (A6) s'applique ensuite, puis la règle des diagonales (S2, Q3.9), avec les arrondis de Q3.13.

| Mode | Direction relative | Pas orthogonal | Pas diagonal |
|---|---|---|---|
| marche, inchangée | avant | 4 TU, 2 E | 6 TU, 3 E |
| marche basse | avant | 6 TU, 3 E | 9 TU, 5 E |
| reptation | avant, avant-oblique | 8 TU, 4 E | 12 TU, 6 E |
| reptation | latérale, arrière-oblique, arrière | 10 TU, 5 E | 15 TU, 8 E |

Pour un couché orienté selon un axe, les obliques sont des pas diagonaux ; orienté en diagonale, ce sont l'avant, les côtés et l'arrière.

### 5.2 Un tour de 60 TU

| Départ et mode | Sans tir | Avec un tir visé (24 TU, proposition de combat, §3.12) |
|---|---|---|
| debout, marche | 15 cases (22,5 m), 30 E | 9 cases (13,5 m), 18 E |
| à genou, marche basse | 10 cases (15 m), 30 E | 6 cases (9 m), 18 E |
| debout, s'agenouiller (4 TU), marche basse | 9 cases, 58 TU | 5 cases, 58 TU |
| couché, reptation vers l'avant | 7 cases (10,5 m), 56 TU, 28 E | 4 cases (6 m), 56 TU, 16 E |
| debout, se coucher (8 TU), reptation vers l'avant | 6 cases, 56 TU | 3 cases, 56 TU |
| couché : décalage latéral, tir, retour | — | 10 + 24 + 10 = 44 TU, 10 E |

### 5.3 Seuils et fatigue

Comparaison avec « se relever, marcher, reprendre sa posture », la rotation pour refaire face comprise, pour n cases :
- couché, vers l'avant : 8n contre 4n + 16 ; la reptation est moins chère jusqu'à 3 cases ;
- couché, de côté : 10n contre 4n + 18 ; jusqu'à 2 cases, égalité à 3 ;
- couché, à reculons : 10n contre 4n + 20 ; jusqu'à 3 cases ;
- à genou : 6n contre 4n + 8 ; jusqu'à 3 cases.

Les modes bas servent donc aux déplacements courts, la marche debout aux longs : aucun mode ne domine. Ces seuils reposent sur les coûts de posture de D2, qu'il ne faudrait pas baisser.

**Fatigue.** En pas orthogonaux, l'énergie vaut la moitié des TU ; en diagonale, l'arrondi supérieur de Q3.13 la porte un peu au-delà. Un tour entier de déplacement consomme ainsi de 28 à 33 E, pour 20 récupérées par tour : partie de 100, l'énergie limite le déplacement dès le septième tour continu dans le pire cas (33 E par tour). Un tour « déplacement et tir » consomme de 10 à 20 E : le bilan reste positif ou nul. Pour une reptation plus fatigante, relever son énergie (6 E) plutôt que ses TU.

### 5.4 Perception

- **Yeux.** Ils restent au centre de la case de référence, à 1 650, 1 050 ou 350 mm (M7-C02, l. 1293 ; l. 1339). En reptation, la tête mène : l'œil dépasse l'angle d'un couvert dès le premier pas vers l'avant, et ne le quitte qu'au dernier pas d'un recul. En recul ou en latéral, le rampant ne regarde pas où il va : son champ de 90° reste devant lui. Une unité inconnue sur son chemin l'arrête par obstruction et lui est révélée (M6-C12).
- **Moindre visibilité : la géométrie seule** (C3, C5 ; M7-C05, l. 1296). Aucun bonus de furtivité, de bruit ou de camouflage. Dans la touche 0 :
  - la caisse de 1 300 mm masque P4 à genou, pas debout (l. 1341) ;
  - le muret de 1 000 mm masque H4 couché, qui « serait vu agenouillé dès la colonne 7 » (`tests/Bastion.Simulation.Tests/Battle/ObservationScenario.cs`, et sa copie `src/Bastion.Client.Godot/ObservationScenario.cs`) ;
  - couché face à la caisse, P4 n'est vu de personne ; tourné de côté, ses pieds dépassent l'abri et H3 le voit (l. 1341). Ramper sans tourner garde aussi le corps derrière l'abri.

  La marche basse abrite donc derrière une caisse ou un mur, pas derrière un muret : là, il faut ramper.
- **Interruption.** La vue est réévaluée après chaque pas (E3). M7-C08 (l. 1299) s'applique telle quelle, dans tous les modes. Un œil bas découvre moins, donc la marche s'interrompt moins souvent : c'est une conséquence de la géométrie, pas une règle.
- **Rencontres et obstruction.** M6-C12 et M6-C13 (l. 1095-1101) s'appliquent sans changement ; la « rotation préparatoire » est simplement absente en reptation. Le volume long balaie davantage : il touche donc, et révèle, plus souvent.
- **Refus atomiques et ressources.** A9, M6-I06 (l. 1119), M7-I04 (l. 1308) et 1Q-QF1 (l. 1212) s'appliquent. Un pas refusé n'est pas débité, il n'y a donc rien à restituer ; les pas déjà faits gardent leurs effets et leurs coûts (Q4.21) ; un manque de TU ou d'énergie ne révèle rien.
- **Non-fuite** (M6-C16, l. 1110 ; M7-C10). La zone, le chemin, l'aperçu et le passage se calculent sur la vue du camp. L'orientation fixe n'ajoute aucune information.

### 5.5 Ce que cela change en T1 et T2

Sans tir de réaction ni mémoire des positions (S12 [R], l. 82 ; B3, l. 1263), l'adversaire ne connaît que ce que son camp voit pendant sa phase : être vu pendant le trajet est sans effet, seule compte la position finale. Les modes bas y valent par l'économie (§5.3), la posture et l'orientation conservées, et l'arrivée à couvert. Leur furtivité comptera avec la surveillance (T4 ; ARB-E [R], l. 125 ; Q5.1 [R], l. 227). L'incrément ne doit donc pas retarder T1.

## 6. Règles existantes à modifier

Principe [NOUV] : une fiche nouvelle étend l'ordre de marche aux trois postures. M6-C10 à M6-C16, M7-C08 et M7-C09 s'appliquent alors sans réécriture.

| Règle | Texte actuel (extrait) | Modification proposée [NOUV] |
|---|---|---|
| M6-C09 [A] (l. 1089) | « une unité du Joueur, apte et debout » ; une unité apte non debout est refusée (B-8) | « une unité apte, dans sa posture courante », dans le mode de cette posture ; le refus de B-8 ne vise plus que l'unité dont le profil ne définit pas ce mode |
| B-8 [R] (l. 1040, appliquée par renvoi dans `MEC-0006`) | « Ordre de marche active donné à une unité apte non debout : refus sans débit ni modification d'état » | limitée aux unités sans mode défini pour leur posture, donc sans table : touches 5 à 9 inchangées |
| M7-C03 [A] (l. 1294) | « Un ordre de marche d'une unité non debout reste refusé, sans redressement automatique » | « … s'exécute dans sa posture, sans changement automatique de posture (1Q-T1) » |
| D4 de `MEC-0007` [A] (l. 1272 ; l. 1320 ; l. 1346) | « La marche agenouillée et la reptation restent hors périmètre » | exclusions levées par la nouvelle fiche |
| Q4.17 [R] (l. 236) ; A2 [A], 3e puce (l. 515) | « l'unité s'oriente vers le pas engagé » ; « Pendant le pas, l'unité est orientée vers le pas engagé » | exception : la reptation suit les trajets de A2 et A3 en gardant son orientation ; `MEC-0003` reste celle de la marche |
| Q4.18 [R] (l. 237) | « Ouvert : […] marche des autres postures » | point tranché ; principe maintenu |
| ARB-B [R] (l. 122) | « Pendant la marche ordinaire, les corps morts ou inconscients ne bloquent ni la traversée ni la destination » | étendue aux trois modes |
| Q3.7 [R] (l. 210) | 4 TU et 2 d'énergie par pas | inchangée pour la marche ; barèmes propres à la marche basse et à la reptation (§5.1) |

Le texte de `MEC-0003`, dont A1 à A9, et M6-C11 restent inchangés (M6-I03).

## 7. Articulation avec le combat

Les lignes D1 à D21 de la synthèse MEC-0008 restent des recommandations, non des décisions : les amendements ci-dessous portent sur ces recommandations.

| Ligne | Effet du LOT-1U | Reco. [NOUV] |
|---|---|---|
| D8, coûts des tirs | le coût du mode s'ajoute au budget du tir (§5.2) | inchangée ; l'aperçu du coût (§2.4) dit au joueur s'il pourra encore tirer |
| D14, rotation d'un tireur | la reptation conserve l'orientation : un tireur couché orienté d'avance n'a pas à pivoter, rotation souvent refusée près d'un abri (§3.3) | garder (a) |
| D17, doctrine et marche des Hostiles | « Seul un Hostile debout marche ; D19 dit quand il se lève » devient faux | « Un Hostile se déplace dans sa posture, selon les règles du Joueur » |
| D19, postures de l'IA | (a) n'évalue que la case de l'Hostile et sa zone debout | étendre (a) : pour chaque posture, le coût de la transition, puis la zone de son mode avec les ressources restantes ; départage de D17 inchangé, le « moindre coût » favorisant la posture actuelle ; « après les tirs » inchangé. Ainsi étendue, (a) se rapproche de l'option (b), qui juge ensemble posture et destination ; elle s'en distingue en ignorant la posture prise à l'arrivée avant de tirer, que (b) inclut ; coût estimé : 7 à 20 s pour 12 Hostiles sur 30 × 30, sans cache (§4.4) [NV]. Le choix entre (a) étendue et (b) reste celui de la synthèse |
| D4 et D13 de la synthèse, exposition | elle se juge sur le volume réel : un rampant derrière un muret est masqué aux tireurs éloignés (H4 dans la touche 0), mais un tireur proche peut voir ses jambes (calcul de la relecture, hors moteur) ; la géométrie seule en décide | inchangées |
| D12, distance de tir | mesurée depuis la case de référence : la reptation déplace la tête | inchangée |
| D3, C5, D18 | aucun bonus de posture ; l'œil nominal par posture reste valable | inchangées |
| D15, corps d'un tué | un rampant tué est déjà couché | inchangée |

**Les quatre choix de l'IA** (mandat §10) sont couverts par `MovementOptions` (§4.4) et par D19 étendue : se relever pour aller plus vite (posture debout) ; avancer à genou sous couvert (marche basse) ; ramper pour garder sa protection (reptation) ; rester et tirer (option « rester », chance de tir selon D3, D13 et D18). Rien de l'IA n'est conçu ici.

## 8. Décisions du propriétaire

| # | Question | Options | Reco. |
|---|---|---|---|
| L1 | Modèle de locomotion | (a) un ordre, mode fixé par la posture. Marche basse à genou, orientée, rotation gratuite vers le pas (Q4.17), sans quatrième posture. Reptation à orientation fixe dans les huit directions, obliques en L (A2), rotations explicites. Corps traversables dans les trois modes (ARB-B). Pas à cap fixe debout et à genou reportés après l'essai de T2. (b) Une quatrième posture « accroupie ». (c) Reptation orientée, pivot sur la tête avant chaque pas. (d) Reptation limitée à l'axe avant-arrière. (e) Obliques en ligne droite : extension du noyau, contraire à A2 et G1, plus permissive dans l'axe d'un couché orienté en diagonale et entre deux unités voisines (§3.2) | (a) |
| L2 | Coûts d'essai | (a) le tableau du §5.1, configurable par profil ; (b) un coût unique par mode, sans direction relative ; (c) (a), avec plus d'énergie pour la reptation | (a) |
| L3 | Calendrier | (a) U1 avant T1 ou avec lui, U2 en parallèle de T1 et avant T2, D17 et D19 amendées pour T2 (§7) ; (b) après T2, qui garde D19 (a) ; (c) tout avant T1 | (a), sans retarder T1 |
| L4 | Inscription | (a) une fiche restreinte nouvelle, numéro à attribuer, distincte de `MEC-0008`, portant les modifications du §6 ; (b) une tranche de `MEC-0008` | (a) |

## 9. Découpage d'implémentation

**Prérequis.** L1 à L4, puis un mandat d'inscription de la fiche : une PR qui touche le moteur exige une fiche « acceptée » (`scripts/harness/check-simulation-trace.sh` ; `CLAUDE.md` §3).

| | U1 — marche basse et aperçu | U2 — reptation | U-T — préparation de T2 | U3 — pas à cap fixe debout et à genou (option) |
|---|---|---|---|---|
| Quand | avant T1 ou avec lui | en parallèle de T1, avant T2 | avant l'IA de T2 | après l'essai de T2 |
| Moteur | tables du profil, validation, mode interne de `MovementModel`, `BattleWalk.Check`, mode et orientation finale de la zone | politique fixe dans la recherche, `Plan`, `Communicated` et `PhysicalDetection` | cache de géométrie, planification sur `SideView`, `MovementOptions`, marche de chaque camp | mode explicite et sa zone |
| Client | données de la touche 0 (deux copies), bandeau, aperçu au survol | fantôme du couché, flèche d'orientation | — | touche modificatrice |
| Tests d'acceptation indépendants | zone agenouillée égale à celle de la marche sous un barème équivalent ; progression derrière la caisse sans être vu (oracle d'observation) ; aucun redressement ; jumeau ; M7-C08 en marche basse ; unité sans table refusée | ceux du §3.4 ; recul derrière le muret ; jambes qui touchent ou bloquent une unité cachée | jumeau sur `MovementOptions` ; mesures de temps | debout inchangé par défaut |
| Risque ; effort [NV] | faible : géométrie identique ; moteur ~200 lignes, client ~250, tests ~600 | moyen : cinq endroits supposent cap = direction ; ~1,5 fois U1 | moyen : pureté et déterminisme du cache | identité du debout si l'on mêle les pas |

- **Parallélisation** (`CLAUDE.md` §10) : simulation, client et acceptation en parallèle, une fois le contrat fixé (forme des tables, mode de la zone, `FinalOrientationAt`, libellés). Côté client, U2 et T1 se séquencent sur `BattleBoard` et `BattleScene`.
- **Relecture** : indépendante pour U2, à risque géométrique, avec un oracle distinct.
- **Résultat jouable, touche 0** : se coucher derrière la caisse, jeter un coup d'œil de côté, revenir à couvert, progresser à genou ; dès T1, tirer avec les TU restants.

## 10. Scénario de validation

Touche 0, positions inchangées ; le profil « fantassin » reçoit les barèmes du §5.1. Les phrases sont celles du moteur actuel, au libellé près. Les visibilités marquées [NV] sont approchées par un échantillonnage hors dépôt, non conservé : l'oracle d'observation les certifiera dans U1 et U2.

1. **Coup d'œil couché.** R, P4 (à genou en (1,7), face à l'est), puis C : « P4 passe en posture couchée ; coût : 4 TU, 0 d'énergie. »
   - La zone contient (1,6) et (1,8) pour 10 TU, (2,6) et (2,8) pour 12 TU. Elle exclut la caisse (2,7) et la colonne 0 : tête en colonne 0, face à l'est, les pieds sortiraient de 900 mm de la carte.
   - Survol de (1,6) : « 1 pas, 10 TU, 5 E », fantôme de la tête en (1,6) et du corps sur (0,6), face à l'est.
   - Clic : P4 glisse sans tourner. « Pas 1 : H3 repérée (vue). » [NV]. Restent 46 TU et 95 E.
   - Clic sur (1,7) : « Pas 1 : H3 n'est plus visible. » [NV]. Restent 36 TU et 90 E : de quoi tirer en T1.
2. **Marche basse orientée.** R, P4, clic sur (1,6) : P4 se tourne vers le nord sans coût et avance pour 6 TU ; il ne voit pas H3, qui le voit (débogage, vue Hostile) [NV]. F vers (12,7) : 2 TU, « H3 repérée (vue). » [NV]. D'où l'intérêt de l'orientation fixe en reptation.
3. **Marche basse et interruption.** R, P1, G (4 TU), clic sur (10,1), dans la zone : 9 pas prévus, 54 TU.
   - « Pas 1 : C1, N1 repérées (vue). », puis « Pas 7 : H1 repérée (vue). », puis « Marche interrompue après le pas 7 : ennemi repéré (H1). » [NV pour la posture à genou].
   - P1 reste à genou en (8,1), avec 14 TU et 79 E ; debout, il lui restait 32 TU.
4. **Aucun bonus de discrétion.** R, P2, C (8 TU), clic sur (3,10) : 16 TU. « Pas 2 : H2 repérée (vue). », comme debout [NV].
5. **Refus et acquis.**
   - R, P4, C, puis Alt et clic sur (0,7) : « destination hors de la zone atteignable » ; rien ne change, 56 TU.
   - Touche 8 : P3, à genou et sans barème, reçoit toujours « posture non debout ».
   - Touche 0 : P1 debout vers (11,1) donne toujours « Pas 7 : H1 repérée (vue). », avec 32 TU sur 60.

## 11. Questions techniques non résolues [OUV] et limites

- Rangement des barèmes : dans le profil (Reco.) ou dans le barème de scénario ; facteur de terrain et diagonales appliqués aux nouveaux modes selon Q3.13 (Reco. : oui).
- Unité non debout sans barème : `NotStanding` (Reco.) ou motif nouveau.
- 1P-Q9 et M7-C08 dans tous les modes : un pas accepté de marche basse ou de reptation lève-t-il l'obstruction (Reco. : oui, sans code nouveau) ?
- A3 pour un corps long, dont les deux passages diffèrent beaucoup (§3.2) : maintenue, effet à observer à l'essai.
- Garde explicite « case voisine orthogonale » dans `StepGeometry.TranslationIsFree`, qui l'annonce sans la vérifier (Dém. 2) : à ajouter avec U2 ?
- Barème exposé dans `SideView` pour l'IA ; emplacement, pureté et déterminisme du cache de géométrie.
- Mode nommé dans les messages (`WalkResult.Lines`, `StepOutcome.Message`) : texte visible, à valider à l'essai.

**Limites.**
- Aucune ligne du moteur ni du client n'est modifiée ; le client n'a été ni compilé ni lancé pour cette étude, et `dotnet test` n'a pas été exécuté.
- Les mesures viennent d'une seule machine, sans contrôle de charge, avec des prototypes jetables non relus ; les zones sont comparées par leur nombre de cases, non case par case.
- Le banc géométrique essaie un obstacle à la fois, sur terrain plat, à un seul niveau. L'absence de refus à tort de la diagonale droite pour le debout et le couché n'est qu'éprouvée, sur une énumération.
- D-5′ est repris de la consolidation du noyau, sans nouvelle démonstration.
- Les visibilités du scénario sont approchées [NV] ; les efforts estimés sont des ordres de grandeur [NV].

## 12. Méthode

- **Base.** `git fetch origin main`, puis vérification : `origin/main` = `c032a58cb4d49c11a5bc52a39543662889fcaa0a`. Branche créée depuis cette base.
- **Répartition** (mandat §1). Trois études parallèles et indépendantes : conception fonctionnelle, étude géométrique, intégration technique. Puis la présente synthèse par le coordinateur, une relecture indépendante, la documentation (archivage de la validation du LOT-1T, transcription et indexation du mandat) et les opérations Git, par des agents distincts. Les paramètres natifs de modèle et d'effort ont été acceptés pour chaque agent, et chacun a déclaré un modèle conforme au tableau du §1 du mandat ; l'effort effectif n'est pas observable de l'intérieur [NV]. Substitutions consignées : la vérification de la base, la création de la branche et une copie de travail du mandat ont été faites par le coordinateur ; la transcription officielle de l'agent de documentation est identique à cette copie (`cmp`, code de sortie 0).
- **Apports versés au dépôt.** La synthèse, les démonstrations de l'étude géométrique et ses trois schémas, réétiquetés pour éviter toute confusion avec les soldats P1 à P4, et le rapport de relecture. Les rapports intermédiaires, les bancs et les prototypes sont restés hors du dépôt.
- **Dépôt.** Aucun fichier hors de `docs/mandates/` et `docs/reviews/` n'est modifié.
- **Relecture indépendante** (`LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-RELECTURE.md`). Un agent distinct, sans part à l'étude, a relu l'étude, les démonstrations, les schémas et le commit d'archivage. Il a recalculé la géométrie avec ses propres outils, sans reprendre de code du dépôt ni de l'étude. Verdict : **conforme avec réserves** ; 0 bloquant, 2 majeurs, 12 mineurs, 5 suggestions, tous intégrés, sans changement des recommandations. Les numéros de ligne du rapport renvoient à la version relue. Un contrôle ciblé de l'intégration, par le même relecteur, a ensuite relevé deux écarts, corrigés depuis : la correction proposée pour MA-2 plaçait, pour tout corps, les deux unités sur les cases latérales du pas (§3.2) ; la ligne D19 pouvait se lire comme si l'option (b) excluait la posture prise à l'arrivée (§7). Ce contrôle est joint au rapport de relecture.
  - MA-1 : la vérification du noyau mentionne les 96 écarts de la diagonale droite (En bref, §3.1).
  - MA-2 : face aux unités, la ligne droite est plus permissive que le L pour tout corps (§2.2, §3.2, L1).
  - MI-1 à MI-3 : B-8 et l'arbitrage A-6 marqués [R] et localisés ; colonne des unités debout bloquantes (§3.2) ; énergie en diagonale et seuils selon la direction (En bref, §5.3).
  - MI-4 et MI-5 : Dém. 9 (b) limitée aux murs de moins de 651,47 mm ; Dém. 6 (iii) reformulée.
  - MI-6 à MI-8 : jeu en couloir et rotation des couchés côte à côte (§3.3, §3.4) ; tests existants à modifier et rôle du sabotage (§4.2).
  - MI-9 à MI-12 : chemins complets ; rapports de temps conformes aux mesures (§2.1, §4.3) ; exposition d'un rampant derrière un muret (En bref, §7) ; le présent paragraphe et la publication du rapport.
  - S-1 à S-5 : D19 étendue rapprochée de l'option (b) (§7) ; homonymes qualifiés (D4, A6 et A-6, H3, M2) ; bornes du sabotage du rayon (§3.4) ; « recul » dans le schéma 01 ; renvoi au §10 du mandat (§4.4).
