# Bastion — Perception tactique : présentation conjointe au propriétaire

> **Document de présentation** du mandat LOT-1S, correctif ergonomique, §3 (`docs/mandates/BASTION-MANDAT-LOT-1S-v1.0-CORRECTIF-ERGONOMIE-transcription.md`, l. 34-41). **Il n'implémente rien et n'inscrit aucune décision.** Une « Reco. CC » est une recommandation de Claude Code. La décision appartient au propriétaire.
> - Base : branche `claude/lot-1s-i3-unites-cachees-perception-physique`, commit `d5fb2b3`. Le registre `GAMEPLAY-DECISIONS.md` y est identique au commit. Date : 6 décembre 2026.
> - Point de départ : la proposition des prochaines étapes du 5 décembre 2026 (rapport de travail remis au propriétaire, hors dépôt ; le présent document la remplace). Elle traitait postures, vision, hauteurs et obstacles séparément ; ce document les présente comme une seule chaîne et reprend ses identifiants de questions (Q-POS, Q-VIS, Q-LDV, Q-HAU, Q-COU).
> - Aucune nouvelle étude générale (CLAUDE.md §9). OXCE n'est cité que par les analyses existantes ; aucune valeur d'OXCE n'est proposée comme valeur de Bastion (D4).
> - Notation : **[A]** fiche acceptée ; **[R]** sous-décision validée d'une fiche reportée (décidée, sans gameplay autorisé avant une fiche acceptée) ; **[M]** principe validé dans un mandat ; **GD Lnnn** : ligne de `docs/gameplay/GAMEPLAY-DECISIONS.md`.

## En bref

- Les situations artificielles de la touche 9 viennent d'un mécanisme provisoire déclaré : l'absence de perception visuelle (MEC-0006 §10, GD L1184). Les règles d'I3 ne sont pas en cause.
- Posture, hauteur des yeux, ligne de vue et obstacles forment une seule chaîne. Sans obstacle bas, la posture ne change rien à la vue. Sans posture, un obstacle bas n'est qu'un mur, ou rien.
- Reco. CC : un premier incrément conjoint, « voir et se baisser », avec une ligne de vue en 3D dès le départ. La détection physique d'I3 reste une source complémentaire.
- Cinq paquets de décisions (§4). Les paquets A et B débloquent la rédaction de la fiche.

## 1. Pourquoi les situations d'I3 paraissent artificielles

La touche 9 est un **scénario technique de validation** (mandat correctif §3, l. 35). Elle a été construite pour déclencher les quatre sources d'I3 : déclaration, obstruction, rencontre et contact maintenu (M6-C14, GD L1102-1108). Sans vision, « un ennemi ou un corps proche mais non touché reste invisible » (GD L1184). Positions : README du client, section « Bataille à unités cachées », tableau « Données ». Les étapes citées sont celles de sa « Validation manuelle proposée ».

La colonne de droite applique le modèle recommandé au §2 : cône de 90° orienté, portée suffisante, blocs opaques, unités qui ne masquent pas. **Ce sont des prévisions, pas des résultats exécutés.**

| Situation (touche 9) | Aujourd'hui (I3) | Avec la vision recommandée |
|---|---|---|
| P1 en (1,1), face à l'est. H1 en (4,1), face à l'ouest, au bout d'un couloir libre de 4,5 m | P1 avance et bute sur H1 au pas 3. H1 est révélée par blocage (étape 2) | P1 et H1 se voient dès la création. H1 entre dans la vue du Joueur ; la zone et le chemin de P1 en tiennent compte (prolongement de M6-C15). Plus de « bute » |
| P4 en (5,3), face à l'est. H2, large de 2 400 mm, en (7,4), à 3,4 m devant elle, un peu à droite | H2 n'apparaît qu'au pas 2, quand P4 la frôle. P3 la maintient ensuite par contact (étape 6) | P4 voit H2 dès la création. Le frôlement n'est plus un événement : H2 est déjà connue |
| P2 en (0,4), face à l'est. Le corps N2 en (2,4), à 3 m devant | N2 apparaît quand P2 marche dessus, puis disparaît au pas suivant (étape 5) | N2 est vu à distance (addendum LOT-1P §3). Il reste visible tant qu'il est dans le champ d'un soldat |
| P3 en (7,5), face au sud, touche H2 dès la création | Rien n'est révélé (étape 8 ; R5 et 1P-Q10, provisoires : 1Q-T2, GD L1206) | H2 est connue par la vue de P4, partagée dans le camp. Sans P4, P3 ne voit pas derrière lui : la décision E1 règle ce cas |
| P2 fait un pas en diagonale vers le nord-est. H3 en (0,3) et N1 en (1,3) bloquent les deux branches | H3, puis N1, sont révélées par obstruction (étape 7) | H3 est à côté de P2, hors du champ de tous les soldats : l'obstruction la révèle encore. **La détection physique garde un rôle.** N1 est exactement à la limite du cône de P2 : la règle des points visés (C2) décide |

**Ce que la vision ne change pas.** Les règles d'I3 restent justes dans leur domaine. Elles deviennent des sources complémentaires : « La révélation par contact ou blocage constitue une source complémentaire de détection. Elle ne constitue pas le système général de visibilité » (addendum LOT-1P §2). OXCE a le même principe : un ennemi non vu sur le trajet arrête la marche avant sa case (`LOT-2A-MOUVEMENT-TACTIQUE.md`, tableau, ligne 12).

**Un effet nouveau, à juger à l'essai.** Avec un cône et S12 [R] (GD L82 : « sans indication persistante de sa position »), un ennemi vu disparaît dès qu'on lui tourne le dos. Dans la touche 9, H1 disparaît quand P1 fait demi-tour (étape 4) : même résultat qu'aujourd'hui, mais pour une raison visuelle.

## 2. Le modèle conjoint : une chaîne

> posture → volume et hauteur des yeux → ligne de vue (des yeux vers des points de la cible) → obstacles (pleins, bas, unités) → perception visuelle (champ, portée, moments, partage) → composition avec les sources d'I3 → conséquences (planification, interruption, disparition)

**Pourquoi traiter la chaîne d'un bloc.**
- Une ligne de vue plane serait refaite en 3D à l'arrivée des obstacles bas. En 3D d'emblée, un seul test sert à tous les obstacles : un mur plein est un obstacle de pleine hauteur.
- La posture existe déjà comme état initial (P5 agenouillé, B-8). La hauteur des yeux sert donc dès le premier jour, avant même les ordres de changement de posture.
- Le tir, la couverture et l'IA réutiliseront les mêmes points visés et la même ligne de vue.

### 2.1 Posture → volume et yeux
- **Décidé.** GE-03 [R] (GD L296) : volume par type, modifié par la posture. Q1.2 [R] (L166) : dimensions par type et par posture. Q1.6 [R] (L171) : profil de test debout 600 × 600 × 1 800 mm, agenouillé 600 × 600 × 1 200, couché 1 200 × 600 × 500 (provenance non vérifiée, B3-03). Q4.18 [R] (L237) : actions distinctes, à coûts configurables, soumises à la validité physique. 1Q-T1 [A] (L1205) : aucun redressement automatique. B-8 [R] (`LOT-1K/11` l. 17) : marche non debout refusée. 1P-Q3 [A] (L1057) : huit orientations pour toutes les postures. Addendum LOT-1P §1 [M] : un changement de posture actualise le volume, la position des yeux et la visibilité ; se relever peut découvrir un ennemi.
- **Ouvert.** Transitions et coûts (D1, D2) ; refus d'un changement bloqué (D3) ; hauteur des yeux (C1) : Q1.6 ne donne que des hauteurs de volume (`LOT-1P/02` §4.5).
- **Reco. CC.** Une hauteur des yeux explicite par type et par posture. L'œil est sur l'axe vertical du centre de l'unité : les unités au repos sont centrées (1P-Q2, M6-I05), donc ses coordonnées sont des millimètres entiers. Sur un seul niveau sans plafond, seul le passage à couché agrandit l'emprise au sol : c'est en principe le seul changement de posture qui puisse manquer de place (déduction, non vérifiée par un test).
- **OXCE / Kowlting.** OXCE : une unité agenouillée se relève avant de marcher (`LOT-2A-MOUVEMENT-TACTIQUE.md` l. 133), contrairement à Q4.18 et 1Q-T1. Kowlting : aucune posture.

### 2.2 Ligne de vue
- **Décidé.** Aucune règle : « conditions détaillées de visibilité » ouvertes (GD L256 ; `LOT-1P/02` §4.5). S'appliquent : arithmétique exacte et tolérance nulle (1P-C-1, M6-I04) ; millimètres entiers (R-5) ; Q4.2 [R] (L183) : le contact seul ne bloque pas la marche.
- **Ouvert.** Plane ou 3D (Q-LDV-1, tranchée avec A1) ; points visés (C2) ; frôlement (C4).
- **Reco. CC.** Un segment en 3D, des yeux de l'observateur vers un petit ensemble fixe de points de la cible. La cible est vue si l'un de ces points l'est. Frôler un obstacle laisse passer la vue ; passer entre deux obstacles qui se touchent ne la laisse pas passer. Il faut une nouvelle primitive exacte du noyau (segment contre boîte alignée), que le mandat devra nommer (1P-Q4).
- **OXCE / Kowlting.** Les deux tracent une ligne explicite. OXCE : tracé en voxels, en 3D (lecture ciblée faite par la proposition). Kowlting : ligne plane, exacte en entiers, règle de coins R3 (`src/regles/tir.lua` l. 161-215), et principe de méthode : « toute nature de case qui bloque une ligne de tir se decide explicitement » (`docs/gouvernance/DECISIONS.md` l. 1293-1294). Bastion garde ses volumes réels : ni voxels, ni cases entières.

### 2.3 Obstacles et couverture
- **Décidé.** Murs pleins, de pleine hauteur, de 100 mm, centrés sur l'arête (MEC-0003, GD L469 ; Q1.3, Q1.7, Q2.5). Contrôle de la marche en plan, obstacles de pleine hauteur (L517). Cases infranchissables, terrain fixe connu (A-4, B-7, L900). Ressaut de 200 mm à la montée (Q1.9, L174). Rien sur l'opacité, la hauteur des obstacles ou la couverture (`LOT-1P/02` §4.5).
- **Ouvert.** Ce qui masque la vue (C3) ; obstacles bas (C3) ; nature de la couverture (C5).
- **Reco. CC.** Les murs restent de pleine hauteur et opaques. Chaque bloc infranchissable reçoit une hauteur ; par défaut, la hauteur d'étage de 3 000 mm (GD L177). Un **bloc bas** (muret, caisse) est un bloc plus bas que les yeux : infranchissable à la marche, car le contrôle en plan ne change pas (L517), mais transparent au-dessus de sa hauteur. Les unités et les corps ne masquent pas la vue. La couverture n'est pas une règle à part : elle découle de la géométrie.
- **OXCE / Kowlting.** OXCE : couverture issue du tracé en voxels (inférence, `LOT-2E` G4). Kowlting : un mur occupe une case entière (`LOT-2L` R-2) et refuse le tir sans rien consommer (`DECISIONS.md` l. 1875-1876) ; les corps ne bloquent rien (20e révision, l. 1400-1411) ; aucune couverture partielle.

### 2.4 Perception visuelle
- **Décidé.** S6, S7 [R] (L76-77) : destinations dans des cases visibles ou explorées, satisfaites par B-7. S11, S12 [R] (L81-82) : révélation, puis retour au statut caché sans trace. M6-C15 [A] (L1109) : une révélation met à jour la vue du Joueur, sans radio. B-2 option C [R] (`LOT-1K/11` l. 11) : vue du camp distincte des mémoires d'unités. QO-13 [R] (`LOT-1K/01` l. 30) : chaque camp n'a que ses informations autorisées. SA-04 [R] (L308) : on cible un ennemi « actuellement visible ». Mandat LOT-1S l. 195-197 [M] : un ennemi ou un corps devra être découvert à distance ; la vision dépendra des postures, des hauteurs, des obstacles et de l'environnement.
- **Ouvert.** Champ (B1), rotation sur place (B2), portée (E4), moments de réévaluation (E3), partage (A3), camps concernés (A4).
- **Reco. CC.** Un cône orienté, d'angle de test 90°, centré sur l'orientation. Cet angle coïncide avec l'ordre de grandeur relevé dans OXCE : c'est une valeur de test choisie pour sa simplicité avec huit orientations, à valider à l'essai, pas une reprise. Avec huit orientations, ce cône se teste par des comparaisons linéaires exactes, sans trigonométrie. Une portée configurable par type, sans éclairage. La vision est réévaluée après chaque changement physique, et partagée aussitôt dans le camp.
- **OXCE / Kowlting.** OXCE : balayage d'environ 90° autour de l'orientation et réévaluation après chaque pas (lecture ciblée de la proposition ; `LOT-2A` l. 138). Kowlting : « AUCUNE REGLE DE CHAMP DE VISION » (`docs/CHRONIQUE.md` l. 1187) ; son IA voit tout, ce qui est contraire à QO-13.

### 2.5 Composition avec I3
- **Décidé.** M6-C14 [A] (L1102-1108) : chaque source a son apparition et sa disparition ; la disparition d'une source n'annule pas les autres ; réévaluation à chaque pas, jamais sur une sélection, une fin de phase ou un changement de tour. M6-C16 [A] (L1110) : non-fuite. Mandat LOT-1S l. 79 et l. 203 [M] : les futures sources complètent les sources existantes. Dans le code, `KnowledgeBasis` (`src/Bastion.Simulation/Battle/SideView.cs` l. 5-36) annonce déjà que de futures sources compléteront la détection physique.
- **Ouvert.** Contact au repos (E1, réexamen prévu par 1Q-T2) ; interruption au repérage (E2).
- **Reco. CC.** La vue devient une cinquième source, « vue » : elle apparaît quand la ligne de vue est satisfaite et disparaît à la réévaluation suivante qui ne la satisfait plus. La règle de M6-C14 devient : U est visible si une déclaration, une obstruction **ou une vue** est active, ou si U, visible avant l'événement ou rencontrée pendant celui-ci, reste au contact d'une unité du Joueur. La détection physique reste utile : unité hors du champ (H3 dans la touche 9) ; contact par derrière ; unité masquée au début d'un pas et touchée pendant ce pas, puisque la vue n'est réévaluée qu'à la fin du pas ; plus tard, obscurité, fumée et camouflage.

## 3. Premier incrément jouable recommandé : « voir et se baisser »

Reco. CC : une fiche restreinte, comme MEC-0006, et un mandat. Taille estimée : L, soit les INC-1 à INC-3 de la proposition réunis. Si le propriétaire préfère des relectures plus courtes, le mandat peut la découper en deux tranches sous la même fiche : (a) la vue 3D, avec les murs et les blocs existants ; (b) les changements de posture et les blocs bas. La géométrie étant en 3D dès (a), rien n'est refait en (b).

**Contenu.**
- Postures : s'agenouiller, se coucher, se relever, par des ordres distincts et payants ; refus sans coût faute de place.
- Hauteur des yeux par type et par posture ; petit ensemble fixe de points visés.
- Ligne de vue exacte en 3D contre les murs, les blocs pleins et les blocs bas.
- Vision : cône orienté, portée, rotation sur place payante, réévaluation événementielle, partage immédiat dans le camp ; calculée pour chaque camp par la même règle.
- Composition avec les quatre sources d'I3 et non-fuite étendue.
- Client : source « vue » dans l'étiquette de survol ; blocs bas dessinés comme des briques plus basses (direction graphique de Kowlting) ; commandes de posture et de rotation dans le bandeau.

**Exclu.** Tir et exposition au tir ; étages, vue d'un étage à l'autre et positions surélevées (A-4) ; marche non debout (B-8 maintenu) ; murets sur les arêtes ; portes, fenêtres, destruction ; éclairage, fumée, camouflage ; radio et mémoires d'unités ; découverte du terrain (B-7 maintenu) ; dernière position connue (S12 maintenu) ; actions des camps Hostile et Neutre.

**Préserver I3 (Reco. CC).** Les scénarios d'I3 et leurs tests gardent leur comportement par une donnée : leurs unités ont une portée de vue nulle. Ce n'est pas une règle provisoire, seulement une donnée de scénario. Une **variante de la touche 9 avec vision** reprend la même carte et les mêmes unités, pour comparer les deux sur place.

**Essai manuel du propriétaire.**
1. Touche 9 avec vision, au chargement : H1, H2 et le corps N2 sont dessinés, avec la source « vue ». H3 ne l'est pas. N1 l'est ou non, selon C2.
2. P1 vers le bout du couloir : la zone et le chemin tiennent compte de H1 ; aucun blocage surprise. Puis demi-tour : H1 disparaît sans trace (S12, à juger).
3. P2, pas en diagonale vers (1,3) : H3 est révélée par obstruction, comme dans I3.
4. Scénario « muret » (nouveau) : un soldat et un Hostile de part et d'autre d'un bloc bas, dans les combinaisons debout, agenouillé et couché. Agenouillé derrière le muret, le soldat ne voit pas et n'est pas vu ; il se relève et découvre l'ennemi (addendum §1). La vue du camp Hostile se lit dans le panneau de débogage, auquel il faut l'ajouter : il ne montre aujourd'hui que la vue du Joueur.
5. Rotation sur place : un soldat tourne et voit apparaître une unité jusque-là hors du champ.
6. Si E2 retient l'arrêt : marcher autour d'un angle ; la marche s'arrête à la fin du pas où l'Hostile apparaît.

**Risques.**
- *Performance.* La zone de P1 prend déjà 0,22 à 0,30 s en Debug dans la touche 9 (`LOT-1S-I3-UNITES-CACHEES.md` §6.5). La vision ajoute des tests exacts (observateurs × cibles × points × obstacles) à chaque changement physique. Coût non mesuré. Parades : ne réévaluer qu'aux événements ; ne tester que les obstacles dans la boîte englobante du segment ; coordonnées entières, sauf les coins d'une unité orientée en diagonale (ℚ(√2)).
- *Non-fuite.* La vue est calculée sur l'état réel ; elle ne doit révéler que ce qu'elle voit. Des unités qui ne masquent pas évitent qu'une unité cachée explique une absence de vue. La planification reste sur la vue (M6-I09). Si la vue Hostile est affichée, ce n'est que dans le panneau de débogage.
- *Composition avec I3.* Il faut tester les combinaisons : vue et contact, vue perdue pendant une obstruction, vue gagnée pendant une rencontre. Les essais d'I3 restent verts grâce à la portée nulle.
- *Noyau et lisibilité.* Nouvelle primitive à nommer par le mandat (D5 levée fonction par fonction, 1P-Q4). Lisibilité des blocs bas et des unités couchées en isométrie, à juger à l'écran.

**La suite, vers une première mission complète** (proposition, §4) : tir direct, dont la probabilité peut être modulée par la part des points visés vus (Q-CBT-1, option c) ; fin de mission par élimination ou abandon (Q-CBT-8) ; IA Hostile minimale et déterministe, qui s'appuie sur la vue de son camp déjà calculée (Q-CBT-9). Ces trois incréments mènent au jalon M1. Viennent après : surveillance et tir de réaction, étourdissement, portes, découverte du terrain, éclairage, fumée et radio.

## 4. Décisions à prendre par le propriétaire

Chaque paquet peut être tranché d'un bloc. Les valeurs chiffrées sont des valeurs de test à valider, configurables (précédent : Q4.6 et Q4.7, GD L214 et L195).

**Paquet A — Cadre (priorité 1)**
- **A1. Incrément conjoint.** (a) Postures, yeux, ligne de vue 3D, blocs bas et vision ensemble, en une ou deux tranches ; (b) la séquence de la proposition : postures, puis vision plane, puis hauteurs. (a) évite de refaire la ligne de vue et donne tout de suite un sens tactique à la posture ; l'incrément est plus gros. *Reco. CC : (a).*
- **A2. Préserver I3.** (a) Les scénarios d'I3 gardent une portée de vue nulle, et une variante de la touche 9 avec vision est ajoutée ; (b) les scénarios d'I3 sont réécrits avec la vision. (b) change des tests validés. *Reco. CC : (a).*
- **A3. Partage (Q-VIS-1).** (a) Ce que voit une unité entre aussitôt dans la vue du camp, comme le fait déjà M6-C15 pour les révélations ; (b) un partage par radio, qu'il faudrait d'abord définir. *Reco. CC : (a) ; la radio viendra comme une source de plus.*
- **A4. Camps concernés.** (a) La même règle pour tous les camps, sans effet tant que les contrôleurs n'agissent pas ; (b) le Joueur seul. (a) prépare l'IA et lève l'exclusion de MEC-0006 §9 sur l'information reçue par les autres camps (GD L1175). *Reco. CC : (a).*

**Paquet B — Champ de vision (priorité 1)**
- **B1. Forme du champ (Q-VIS-2).** (a) Un cône orienté, d'angle configurable, 90° pour les essais (valeur de test, voir §2.4), limite comprise ; (b) une vue sur 360°. Avec (a), l'orientation devient tactique, la détection physique garde un rôle et un ennemi disparaît quand on lui tourne le dos. Avec (b), c'est plus simple, mais l'orientation ne sert plus à la vue, la détection physique ne sert presque plus, et passer plus tard au cône changerait l'équilibrage. *Reco. CC : (a).*
- **B2. Rotation sur place (Q-POS-5, Q4.17).** (a) Un ordre payant par huitième de tour, avec contrôle du volume balayé et le même refus révélateur que M6-C12 ; (b) gratuite ; (c) aucune. *Reco. CC : (a) si B1 retient le cône.*
- **B3. Disparition sans trace (S12).** S12 est décidée [R] ; MEC-0006 §10 la range parmi les mécanismes provisoires du prototype (GD L1189). *Reco. CC : la garder telle quelle pour cet incrément et juger l'effet « dos tourné » à l'essai.* Un repère de dernière position connue serait une modification de S12, à décider à part.

**Paquet C — Géométrie de la vue (priorité 2)**
- **C1. Hauteur des yeux (Q-HAU-1).** (a) Un paramètre par type et par posture ; (b) une valeur dérivée de la hauteur du volume. *Reco. CC : (a), avec pour le profil Q1.6 les valeurs de test 1 650, 1 050 et 350 mm.*
- **C2. Points visés (Q-HAU-2).** (a) Un seul point, le sommet ; (b) un petit ensemble fixe : sommet et mi-hauteur sur l'axe, et les quatre coins du dessus ; (c) tout le volume, exact mais coûteux. Avec (a), une unité large comme H2 n'est vue que par son centre. *Reco. CC : (b).*
- **C3. Ce qui masque (Q-LDV-2, Q-COU-1, Q-COU-3).** *Reco. CC :* murs opaques sur toute leur hauteur ; une hauteur par bloc, 3 000 mm par défaut ; des blocs bas, infranchissables, transparents au-dessus de leur hauteur ; unités et corps qui ne masquent pas. Variante : les unités masquent par leur volume réel ; c'est plus réaliste, mais plus coûteux, et il faut alors qu'une unité cachée qui masque ne trahisse rien (M6-C16).
- **C4. Frôlement (Q-LDV-3).** (a) Toucher passe ; passer entre deux obstacles joints est bloqué (esprit de R3 de Kowlting et de Q4.2) ; (b) tout contact bloque. *Reco. CC : (a).*
- **C5. Couverture et posture (Q-COU-2, Q-HAU-3).** (a) Seule la géométrie joue, sans niveau de couverture ni bonus forfaitaire de posture ; (b) des niveaux ou bonus explicites, comme le bonus d'agenouillement d'OXCE. *Reco. CC : (a).*

**Paquet D — Postures (priorité 2)**
- **D1. Transitions (Q-POS-1).** (a) Six transitions directes ; (b) une chaîne debout ↔ agenouillé ↔ couché. *Reco. CC : (a) : pas de clic inutile.*
- **D2. Coûts (Q-POS-2).** Des coûts fixes de test en TU et en énergie, par type et par transition. *Reco. CC : de l'ordre d'un pas (4 TU) par transition simple, deux pas de couché à debout, 0 d'énergie ; à valider.*
- **D3. Changement sans place (Q-POS-3).** (a) Refusé sans coût, et les bloqueurs cachés sont révélés, après le contrôle des ressources (analogue de M6-C12 et de 1Q-QF1) ; (b) refusé sans révélation : le refus trahirait l'unité (M6-C16). *Reco. CC : (a).*
- **D4. Marche non debout (Q-POS-4).** Maintenir B-8 jusqu'à la première mission. *Reco. CC : oui.*

**Paquet E — Composition et conséquences (priorité 3)**
- **E1. Contact au repos (1Q-T2).** (a) Garder R5 : un contact au seul instant initial ne révèle rien ; (b) un contact au repos révèle aussi, à la création et à chaque réévaluation. (b) modifie la règle provisoire de M6-C13 et M6-C14, comme 1Q-T2 le prévoit. Elle supprime le cas de l'étape 8 (P3 qui touche H2 sans le savoir). *Reco. CC : (b).*
- **E2. Repérage et marche (Q-VIS-5, portée de Q4.20).** (a) Q4.20 telle quelle : la marche continue ; (b) voir un Hostile jusque-là inconnu arrête l'ordre à la fin du pas, sans coût ; les corps et les Neutres n'arrêtent rien. (b) modifie explicitement la portée de Q4.20. *Reco. CC : (b) : le joueur garde la main au contact. OXCE arrête aussi la marche (`LOT-2A-MOUVEMENT-TACTIQUE.md`, tableau, ligne 16).*
- **E3. Moments (Q-VIS-4, Q-VIS-6).** À la création, puis après chaque pas accepté ou refusé, rotation ou changement de posture, de toute unité ; jamais sur une sélection, une fin de phase ou un changement de tour, comme M6-C14. *Reco. CC : oui.*
- **E4. Portée et terrain (Q-VIS-3, Q-VIS-7).** Une portée configurable par type, sans éclairage ; le terrain fixe reste connu (B-7) jusqu'à la première mission. *Reco. CC : oui.*

## 5. Sources consultées et limites

**Lu** (en entier ou par sections entières) : `CLAUDE.md` ; mandat correctif ergonomique ; addendum du LOT-1P ; mandat LOT-1S l. 70-90 et 195-210 ; `GAMEPLAY-DECISIONS.md` L76-82, L162-183, L230-237, L255-256, L296, L1095-1110, L1170-1191, L1205-1206 ; `LOT-1S-I3-UNITES-CACHEES.md` §6.5, §7, §11-§13 ; README du client, section « Bataille à unités cachées » ; `BattleScenarios.cs` (touche 9) ; `SideView.cs` l. 1-45 ; `LOT-1P/02` §4.5 ; proposition des prochaines étapes (hors dépôt), en entier.

**Inspecté seulement** (extraits, recherches ciblées) : `GAMEPLAY-DECISIONS.md` L469, L517, L900, L1056-1057, L1118, L1122 ; `LOT-1K/01` l. 29-30 et `LOT-1K/11` l. 11-17 ; `LOT-2A` (tableau, lignes 12 et 16 ; l. 16, 133 et 138) ; `LOT-2E` (lignes G2, G4, C6) ; relecture d'I3 l. 500-508 ; `LOT-2L-FONDATIONS-TACTIQUES.md` (étude hors dépôt) : titres et §7 ; Kowlting au commit `05eed1e`, lecture seule : `CHRONIQUE.md` l. 1185-1188, `tir.lua` l. 160-220, `donnees/lancer.lua` l. 95-110, `DECISIONS.md` l. 1290-1295, 1400-1412 et 1873-1877.

**Non consulté** : le code d'OXCE (consigne : seulement les analyses existantes) ; `LOT-1K/00`, `/02` et `/04` ; `LOT-1P/03` et `/04` ; les autres rapports de `docs/reviews/`.

**Non vérifié.**
- Les lectures ciblées d'OXCE (cône d'environ 90°, œil dérivé de la hauteur, tracé en voxels, bonus d'agenouillement) : reprises de la proposition, non relues ici.
- Le tableau du §1 : prévisions géométriques faites à la main, sans exécution.
- L'idée que seul le passage à couché peut manquer de place : déduction à partir de Q1.6 et du centrage.
- La performance d'une ligne de vue exacte en 3D : estimée, non mesurée. La taille L : ordre de grandeur.
- La provenance de Q1.6 (B3-03) ; le comportement de Kowlting au-delà des extraits.

**Limites.** Les valeurs proposées (90°, hauteurs des yeux, coûts) sont des valeurs de test à valider. Aucun registre n'est modifié et aucune décision n'est inscrite. Le mandat du correctif interdit toute modification des règles de simulation (§2, l. 33) ; ce document n'en propose aucune pour ce correctif.
