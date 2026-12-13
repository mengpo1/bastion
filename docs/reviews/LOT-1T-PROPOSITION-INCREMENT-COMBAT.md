# Bastion — LOT-1T : proposition pour l'incrément de combat

**Date :** 12 décembre 2026. **Lot :** LOT-1T, autorisation de nuit du 11 décembre 2026, priorité 3 (`docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-AUTORISATION-NUIT-transcription.md`). **Rapport du lot :** `docs/reviews/LOT-1T-OBSERVATION-TACTIQUE.md`.

> **Proposition** (priorité 3, publiée parce que les priorités 1 et 2 sont satisfaites : rapport du lot, §1 et §10). Elle n'implémente rien, n'inscrit rien dans un registre et ne décide rien. Une « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire. Les valeurs chiffrées sont des **données de test à confirmer**, propres à Bastion : ni conversion des UT de Kowlting, ni reprise des valeurs d'OXCE (G3, GD L141 ; D4).
> Notation : **[A]** fiche acceptée ; **[R]** sous-décision validée d'une fiche reportée (décidée, sans gameplay autorisé avant une fiche acceptée) ; **[K]** expérience de Kowlting ; **[O]** comportement d'OXCE rapporté par une analyse du dépôt, sans fidélité revendiquée ; **[NV]** non vérifié. « GD Lnnn » : ligne de `docs/gameplay/GAMEPLAY-DECISIONS.md` sur la branche `claude/lot-1t-observation-tactique`, commit `59dd1b5`.

## En bref

- Quatre tranches. **T1 donne un échange de tirs jouable** sur la carte du scénario « observation tactique » (touche 0), contre des Hostiles postés qui ripostent, avec victoire ou défaite par élimination. **T2** fait manœuvrer l'adversaire : c'est le premier affrontement complet. **T3** apporte l'armement, les munitions et l'inventaire, **T4** la surveillance et le tir de réaction.
- Le tir réutilise la chaîne de perception de `MEC-0007` : même segment depuis les yeux, mêmes obstacles, même arithmétique exacte. La couverture devient la **part du volume de la cible exposée au tireur**, sans bonus forfaitaire (C5).
- Cadre proposé : une seule fiche restreinte, `MEC-0008` par exemple, avec un mandat par tranche, comme `MEC-0006`.
- Onze décisions sont à prendre avant T1 (§5). Chacune porte une recommandation.

## 1. Objet et sources

**Objet.** Répondre à la priorité 3 de l'autorisation du 11 décembre 2026 (`docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-AUTORISATION-NUIT-transcription.md`, « Priorité 3 — Préparation du combat ») : proposer, sans l'implémenter, l'incrément qui mène à un premier affrontement tactique complet et jouable (`CLAUDE.md` §10), en réutilisant les acquis de Kowlting et les études existantes d'OXCE (§9). Le texte archivé dit « caractéristiques des personnages », « élimination », « articulation avec les TU et l'énergie » et « préparation de l'IA tactique » ; la présente proposition le suit.

**Sources** (lu : en entier ou par sections entières ; inspecté : extraits et recherches ciblées).

| Source | Ce qui en est tiré | Lecture |
|---|---|---|
| `CLAUDE.md` §1-§4, §9, §10 | périmètre, gameplay soumis à une fiche acceptée, D4, méthode | lu |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` : en-tête, `MEC-0001` (L49-263), `MEC-0002` (L265-443), `MEC-0005` (L849-1001), `MEC-0006` §1-§13 (L1003-1221), `MEC-0007` (L1222-1329) | décisions [A] et [R] applicables au combat | lu (`MEC-0001` et `MEC-0002` par sections ciblées) |
| `docs/references/OXCE-BASELINE.md` ; `docs/decisions/TECHNICAL-DECISIONS.md` | D1-D6, D4 ; T-001 | lu |
| `docs/reviews/LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md` §1-§5 | chaîne de perception ; suite annoncée : Q-CBT-1, Q-CBT-8, Q-CBT-9 (l. 102) | lu |
| `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md` §1-§14 | exclusions de LOT-1T (§12), scénario jouable (§10) | lu |
| `docs/reviews/LOT-2A-MOUVEMENT-TACTIQUE.md` §2 (lignes 12 et 16), §6 ; `LOT-2E-VERTICALITE-OXCE.md` C6, C7 ; `LOT-1A-OXCE-REFERENCE.md` | seuls faits d'OXCE touchant au combat dans le dépôt | inspecté |
| `docs/reviews/LOT-1K/01-DECISIONS-PROVENANCE.md` (QO-12, QO-13, QO-16) ; `LOT-1J-CONCEPTION-UNITES-CAMPS.md` (LOT-2L) ; recherches dans `LOT-1K`, `LOT-1L`, `LOT-1P`, `PA-1` | contrôleurs, déterminisme, absence d'issue de bataille | inspecté |
| Code : `Battle/Perception.cs` (`Eye`, `AimPoints`, l. 97-128), `Movement/Geometry/SightGeometry.cs` (`IsBlocked`, `InField`, `InRange`), `Battle/UnitProfile.cs`, `Battle/BattleTypes.cs`, client `ObservationScenario.cs` | primitives réutilisables, données du scénario touche 0 | inspecté |
| Contrat de travail LOT-1T (pièce de travail hors dépôt ; son contenu normatif est repris par `MEC-0007` §3 et §6 et par `ObservationScenario.cs`) §2-§3 | données de test et scénario « observation tactique » | inspecté |
| Kowlting (lecture seule, commit `05eed1e`) : `src/regles/tir.lua`, `rechargement.lua`, `charge.lua`, `corps_a_corps.lua` ; `src/donnees/objets.lua`, `personnages.lua`, `cibles.lua` ; `src/etat/partie.lua` l. 931, 3552, 3846 | règles de tir, de rechargement, de charge, de frappe, IA adverse, fin de mission | inspecté (fonctions citées lues) |
| Kowlting : `docs/CHRONIQUE.md` §30 (l. 15838), §48 (l. 23409), §51 (l. 23808), §54 (l. 24222), l. 1185-1188 ; `docs/gouvernance/DECISIONS.md` `DEC-HASARD` (l. 148), révisions 21, 28 et 29 de `DEC-SOURIS` (l. 1429, 1839, 1940), `DEC-CARACTERISTIQUES` (l. 6101), `DEC-CORPS-A-CORPS-ENNEMI` (l. 6598) ; `ETAT_PROJET.md` l. 139-168 | cadrage du tir, adversaire qui riposte, fin de mission, hasard | inspecté |

**Non accessibles :** l'étude LOT-2L et la « proposition des prochaines étapes » du 5 décembre 2026, toutes deux hors dépôt ; le contenu des questions Q-CBT n'est connu que par leur mention dans LOT-1S. Le code d'OXCE n'a pas été relu (aucune copie locale ; consigne : analyses existantes seulement).

## 2. Point de départ

### 2.1 Bastion

| Domaine | État |
|---|---|
| Bataille, phases, sélection, marche multi-unités, unités cachées, détection physique | **[A]** `MEC-0006`, intégrée dans `main` (PR nº 38, 39, 41) |
| Postures, rotation sur place, yeux, six points visés, ligne de vue 3D exacte, champ de 90°, portée, obstacles de hauteur variable, interruption de marche à la découverte d'un Hostile | **[A]** `MEC-0007`, en cours (LOT-1T, branche non fusionnée) |
| Ressources par unité | TU et énergie séparées ; profil de test 60 TU et 60 récupérées, énergie 100 et 20 récupérée (Q4.6 [R], GD L214) ; pas orthogonal 4 TU et 2 d'énergie (Q3.7 [R], L210) ; postures 4 ou 8 TU ; rotation 1 TU par huitième (`MEC-0007` §6) |
| États d'unité | apte, inapte, inconsciente, morte (`UnitCondition`) ; morts et inconscients n'observent plus (`MEC-0007` §2) ; corps traversables (ARB-B [R]) et découvrables |
| Combat | **rien** : aucune santé, aucune précision, aucun objet. **Aucun hasard dans la simulation** : recherche de `seed`, `random`, `graine` dans `src/Bastion.Simulation`, sans résultat |
| Contrôleurs Hostile et Neutre | sans action (QO-12 [R], `MEC-0006` §10, maintenu par `MEC-0007` §5) ; la perception est déjà calculée pour tous les camps (A4 [A]) |
| Issue de bataille | aucune : suspensions seulement ; 1P-Q5 « ne définit aucune nouvelle condition de victoire ou de défaite » (GD L1060) |

**Déjà décidé pour plus tard, sans gameplay autorisé :**
- un tir de réaction effectivement tiré interrompt la marche, même s'il manque ; il est résolu à la frontière du pas, débité une seule fois (ARB-E, Q5.1, Q4.13 [R], GD L125, L227-228) ; restent ouverts « conditions, ordre et coûts » de la surveillance ;
- une incapacité interrompt l'action (Q4.14 [R], L229) ;
- surcharge : capacité de portage selon la Force, facteur `min(1, capacité / charge)` sur les TU récupérées (ARB-D, Q3.14, Q4.5, N14 [R]) ;
- dégâts d'impact (collisions) : santé et étourdissement séparés, tirage d'intensité de 50 à 150 % par événement, protections d'armure par zone et par direction (CO-05 à CO-09 [R], L361-365) ; une caractéristique « Réactions » sert aux esquives (ES-05 [R], L374) ; hasard à graine et traitements reproductibles (EN-10 [R], L406 ; QO-13 [R]) ;
- `MEC-0007`, C5 : aucun bonus forfaitaire de couverture ni de précision, « Ces modalités ne constituent pas des choix définitifs pour les futures mécaniques de combat » (L1266).

### 2.2 OXCE, selon les analyses du dépôt

Aucune étude du dépôt ne porte sur les armes, la précision, les dégâts, l'armure ni l'IA d'OXCE. Seuls existent :
- l'arrêt de la marche sur repérage d'un nouvel ennemi et sur tir de réaction [O] (`LOT-2A` §2, ligne 16) ;
- une réserve de TU pour un tir, sans réserve par défaut [O] (`LOT-2A` §6) ;
- une unité assommée quand son étourdissement atteint sa santé [O] (`LOT-2E` C7, inférence) ;
- par des lectures ciblées faites hors dépôt et non relues : un tracé en voxels 3D, un champ d'environ 90° et un bonus d'agenouillement [NV] (`LOT-1S` §2.2-§2.4, §4 C5) ;
- l'IA joue les camps hostile et neutre [O] (LOT-2L, hors dépôt, rapporté par `LOT-1J` l. 109-123).

### 2.3 Kowlting : ce qui a été joué et validé

| Sujet | Expérience [K] | Ce qui se transpose |
|---|---|---|
| Précision | `base + 5 × DEX − (9 − PER) × distance`, − 15 de main faible pour une arme à une main ; arrondie **une fois**, bornée, **affichée = résolue** ; tirage 1-100 (`tir.lua` l. 54-69, 587, 675). Bornes passées de 5-95 % à 0-100 % (CHRONIQUE §32 decies) | la forme : additive, lisible, une seule valeur affichée et résolue |
| Coûts | tir 2 UT et une cartouche, touché ou manqué ; rechargement 1 UT ; **tout refus ne consomme rien** ; 4 UT par tour (§30 A ; `tir.lua` l. 726-731) | le principe ; pas les valeurs (G3) |
| Ligne de tir | plane, sur cases entières, règle des coins R3 (`tir.lua` l. 230) ; refus « Line of fire blocked » sans rien consommer | remplacée par la ligne 3D de `MEC-0007`, qui reprend l'esprit de R3 (C4) |
| Mains | arme à une main utilisable l'autre main pleine ; arme à deux mains : l'autre main libre (`tir.lua` l. 807) | la règle, telle quelle |
| Munitions | chargeurs individuels ; toute arme porte toujours un chargeur ; retiré vide, il disparaît ; entamé, il est conservé (`rechargement.lua` l. 128 ; §30 B10) | le modèle, simplifié |
| Inventaire | sac en grille 6 × 4, deux mains, deux jambes, empreintes, poids ; une dizaine de lots d'interface (CHRONIQUE §23-§29) | **non** pour le premier affrontement : coût d'interface élevé |
| Dégâts, mort | dégâts fixes (pistolet 2, fusil 3), santé 10 (équipage) et 6 (adversaires) ; mort → corps et équipement au sol. **Leçon :** « cinq coups au but sur six tirs », mort d'un personnage « de l'ordre d'une partie sur six » (§48, estimation) | calibrer pour 2 à 4 coups au but |
| Interposition | après un refus initial, tir **intercepté** par les unités interposées : jets indépendants du plus proche au plus lointain, premier touché arrête (`DEC-SOURIS` 21e, 28e et 29e révisions) | plus tard (§3.7) |
| IA adverse | d'abord immobile, puis **un déplacement en début de phase, puis les tirs** ; cible : meilleure chance, puis distance, puis ordre ; destination : assez d'UT pour tirer, meilleure chance, moindre coût (§48, §51 ; `partie.lua` l. 3552, 3846) ; tir ou frappe selon les dégâts attendus (`DEC-CORPS-A-CORPS-ENNEMI`) ; **aucune recherche de couverture** ; **omnisciente** : aucun champ de vision (CHRONIQUE l. 1187) | la doctrine et les départages ; **pas** l'omniscience (QO-13) |
| Fin de mission | victoire à la mort de l'adversaire, cible passive exclue ; défaite prioritaire si les deux camps tombent ; objectif à trois états ; tours de fouille (§54, §55) | l'élimination et la priorité de la défaite |
| Hasard | générateur injecté, graines dérivées ; joueur et adversaire sur le même flux (`DEC-HASARD`) | le principe (EN-10, QO-13) |
| Surveillance | « lot suivant », **jamais commencé** (`ETAT_PROJET.md` l. 168) | aucune expérience à reprendre |

## 3. Propositions par thème

### 3.1 Caractéristiques des personnages
- **Existant.** Plafonds et récupérations de TU et d'énergie [A]. Force → capacité de portage (Q4.5 [R]) et Réactions (ES-05 [R]) sont nommées, sans valeurs. [K] : Force, Dextérité, Perception sur une échelle commune de 1 à 6 (`DEC-CARACTERISTIQUES`).
- **Options.** (a) Le strict nécessaire : Santé (points) et Précision (0-100), par profil ; Réactions avec la surveillance, Force avec la surcharge. (b) Le jeu de Kowlting, Dextérité et Perception sur 1-6, avec des coefficients ; la Perception pourrait aussi fixer la portée visuelle. (c) Une fiche complète dès le départ (moral, bravoure, lancer, etc.).
- **Reco.** (a), en valeurs de profil : une échelle de 0 à 100 se lit directement dans la chance affichée. (c) multiplie les règles sans essai.
- **Au propriétaire.** Liste et échelle des caractéristiques de T1.

### 3.2 Équipement et inventaire
- **Existant.** Rien dans Bastion. Le poids porté compte pour la surcharge (N10, N14, GE-07 [R]), exclue du premier incrément (`MEC-0005` §6). [K] : inventaire spatial complet, coûteux en interface.
- **Options.** (a) T1 : une arme de dotation, portée dans les données du profil, sans inventaire. (b) Inventaire minimal : deux mains et une réserve (liste sans grille) ; changer d'objet de main coûte des TU ; poids additionnés et affichés. (c) Inventaire spatial à la Kowlting.
- **Reco.** (a) en T1, (b) en T3. Pas de ramassage ni de récupération sur les corps avant le premier affrontement. Surcharge : afficher la charge, ne pas l'appliquer avant d'avoir des essais (les scénarios restent sous la capacité).
- **Au propriétaire.** Modèle d'inventaire de T3 ; application ou non de la surcharge (ARB-D, Q3.14) dans le premier affrontement.

### 3.3 Armes à une ou deux mains
- **Existant.** [K] : règle des mains (§2.3) et malus de main faible.
- **Options.** (a) Règle des mains de Kowlting, sans latéralité. (b) La même, avec la main dominante et son malus. (c) Une arme à deux mains tirée à une main, avec une pénalité.
- **Reco.** (a) en T3 : la règle s'apprend en jouant (deux armes portées, une seule utilisable : `CHRONIQUE` §30 B5), sans ajouter de caractéristique.
- **Au propriétaire.** Latéralité ; catalogue des armes du premier affrontement.

### 3.4 Munitions et rechargement
- **Existant.** [K] : chargeurs individuels, une cartouche par tir parti, rechargement payant, refus sans consommation.
- **Options.** (a) Chargeurs-objets avec capacité et cartouches restantes (modèle de Kowlting). (b) Simple compteur de cartouches et nombre de chargeurs, sans chargeur entamé. (c) Munitions illimitées.
- **Reco.** (c) en T1, déclarée comme mécanisme provisoire ; (a) en T3. Le rechargement est une action distincte, au coût en TU de l'arme, qui prend un chargeur compatible dans la réserve. Le chargeur retiré disparaît s'il est vide, sinon il retourne dans la réserve. Aucune condition de main libre au-delà de la règle des mains.
- **Au propriétaire.** Modèle de chargeur ; condition de main libre (Kowlting l'exige, sauf pour le chargeur tenu dans l'autre main : CHRONIQUE §36 bis).

### 3.5 Modes de tir
- **Existant.** Rien dans le dépôt. [NV] Les modes instantané, visé et rafale sont classiques dans la série X-COM ; aucune analyse du dépôt ne les couvre.
- **Options.** (a) Un mode par arme. (b) Instantané et visé. (c) Instantané, visé et rafale ; la rafale tire n coups indépendants, chacun avec son malus, et consomme n cartouches.
- **Reco.** (a) en T1 (« tir visé »), (c) en T3, chaque mode étant une donnée de l'arme : coût en TU et modificateur de précision.
- **Au propriétaire.** Modes retenus ; sort des coups restants d'une rafale quand la cible tombe (reco. : ils partent et sont perdus).

### 3.6 Précision
- **Existant.** [K] : forme additive, arrondie une fois, affichée = résolue, « une faible chance n'est pas un refus ». Q-CBT-1, option c (LOT-1S l. 102) : chance modulée par la part des points visés vus.
- **Options.** (a) Additive à la Kowlting, puis multipliée par l'exposition (§3.7) : `chance = borne(arrondi((Précision + mode − perte × max(0, d − d_eff)) × exposition))`. (b) Multiplicative : Précision × précision du mode. (c) Balistique : trajectoire déviée tirée au hasard, impact calculé sur les volumes.
- **Reco.** (a). (c) est la plus réaliste, mais elle exige des directions aléatoires en arithmétique exacte (M6-I04) et un tir raté qui touche autre chose. Distance `d` en cases, entre centres de cases (unités centrées au repos, 1P-Q2), calcul exact (choix technique). Bornes configurables, 5-95 % pour les essais. Pas de bonus forfaitaire de posture (cohérent avec C5) : la posture agit par la géométrie.
- **Au propriétaire.** Forme de la formule ; bornes ; bonus de posture ou non.

### 3.7 Distance et couverture
- **Existant.** Ligne de vue exacte, obstacles opaques jusqu'à leur hauteur, frôlement admis, jonction bloquée (M7-C05 [A]) ; unités et corps ne masquent pas la vue (C3 [A]) ; aucun niveau de couverture (C5 [A]).
- **Options.** (a) Tout ou rien : tir permis si un point est exposé, sans autre effet. (b) Exposition géométrique : part des points de la cible reliés aux yeux du tireur par une ligne dégagée. (c) Niveaux de couverture déclarés par obstacle (demi, pleine).
- **Reco.** (b). Elle rend le muret et la caisse utiles au tir sans nouvelle règle. **Mais il faut un autre jeu de points que celui de la vue :** cinq des six points de `AimPoints` sont au sommet du volume (`Perception.cs` l. 115-128). Exemple, calculé à la main : un soldat debout derrière un muret de 1 000 mm, visé de loin, montre ses cinq points hauts et cache seulement la mi-hauteur. Son exposition serait de 5/6, alors que plus de la moitié de son corps est couverte. Proposer N points répartis sur toute la hauteur, par exemple trois niveaux × trois points, dont la vue n'a pas besoin. Portée : efficace `d_eff` par arme, perte linéaire au-delà, portée maximale qui refuse le tir.
- **Interposition.** Reco. pour T1 : les unités et les corps ne bloquent pas le tir, comme la vue (C3). C'est une limite déclarée, à remplacer après M1 par l'interception de Kowlting. Un refus fondé sur une unité cachée trahirait celle-ci (M6-C16).
- **Au propriétaire.** Principe de l'exposition et du nouveau jeu de points ; traitement des unités interposées.

### 3.8 Dégâts, blessures et neutralisation
- **Existant.** États « morte » et « inconsciente » déjà gérés par le moteur. CO-06 à CO-08 [R] valent pour les impacts. [O] : étourdissement contre santé. [K] : dégâts fixes, mort à 0.
- **Options.** (a) Dégâts fixes par arme. (b) Puissance de l'arme × tirage uniforme de 50 à 150 %, une fois par coup au but (même forme que CO-08). (c) Localisation, armure par zone et par direction (CO-05).
- **Neutralisation.** (a) Santé ≤ 0 → morte. (b) Santé ≤ 0 → inconsciente, sous un second seuil → morte. (c) Santé et étourdissement séparés (CO-06).
- **Reco.** Dégâts (b) sans armure ; neutralisation (a). Une blessure n'est qu'une perte de santé, sans malus durable. Le corps reste sur sa case avec son équipement, non récupérable. Armure, étourdissement et blessures durables viendront après M1, avec la frappe et les grenades.
- **Au propriétaire.** Forme des dégâts ; règle de neutralisation ; place de l'armure.

### 3.9 Consommation des TU et de l'énergie
- **Existant.** Coûts fixes par terrain et par action (Q3.1, Q4.7 [R] ; M7-C03, M7-C04 [A]). Refus sans coût (M6-I06, M7-I04 [A]). Réserve de TU dans OXCE [O].
- **Options.** (a) TU fixes par arme et par mode, sans énergie. (b) Pourcentage des TU maximales. (c) Énergie aussi pour les armes lourdes ou la rafale.
- **Reco.** (a). Une unité qui a plus de TU tire plus, comme elle marche plus. La rotation automatique vers la cible est payée au coût de M7-C04, avant le tir. Rechargement et changement de main : TU seulement. Réserve de TU : seulement avec la surveillance (T4).
- **Au propriétaire.** Principe des coûts ; énergie nulle au tir.

### 3.10 IA tactique
- **Existant.** QO-12, QO-13, QO-16 [R] : contrôleurs distincts, informations autorisées du camp, reproductibilité, planification sur la connaissance. A4 [A] : la vue des autres camps est déjà calculée. [K] : doctrine en deux temps, omnisciente.
- **Options.** (a) « Posté » : pas de déplacement ; pivote et tire sur la meilleure cible connue tant que ses TU le permettent. (b) « Tirailleur », à la Kowlting : un déplacement en début de phase vers une case d'où un tir est possible avec les TU restantes, puis les tirs. (c) (b) avec la couverture : la destination minimise l'exposition aux ennemis connus du camp.
- **Reco.** (a) en T1, (c) en T2. Départage des destinations : tir possible avec les TU restantes, puis moindre exposition, puis meilleure chance, puis moindre coût, puis ordre canonique. Cible : meilleure chance, puis distance, puis ordre canonique. L'IA joue sur la seule vue de son camp. Sans ennemi connu, elle tient sa position et son orientation (S12 : pas de mémoire). Les Neutres restent inactifs.
- **Tireur caché.** Un Hostile caché qui tire sur un soldat doit-il être révélé ? Reco. : oui, par une source transitoire calquée sur l'obstruction (M6-C12 c) : il reste connu du camp visé jusqu'au premier ordre accepté de l'unité visée.
- **Au propriétaire.** Doctrine de T1 et de T2 ; règle du tireur caché ; comportement des Neutres.

### 3.11 Conditions de victoire
- **Existant.** Suspensions A-10.3 et B-3, message unique (1Q-A10.3 [A]). [K] : élimination et défaite prioritaire. Q-CBT-8 : élimination ou abandon.
- **Options.** (a) Élimination : victoire quand aucun Hostile n'est apte, défaite quand aucun soldat n'est apte, la défaite primant ; Neutres ignorés. (b) (a) avec abandon, par commande ou par une zone d'évacuation. (c) Objectifs de scénario : zone, protection du civil, nombre de tours.
- **Reco.** (a) en T1, abandon par commande en T2, (c) après M1. Dans un scénario de combat, l'issue remplace la suspension B-3 ; A-10.3 reste pour les scénarios techniques. Annoncer la victoire révèle qu'il ne reste aucun Hostile caché : c'est assumé.
- **Au propriétaire.** Conditions ; articulation avec les suspensions.

### 3.12 Données de test proposées (choix de Claude Code, à juger à l'essai)

| Donnée | Valeur de test | Tranche |
|---|---|---|
| Fantassin | santé 30 ; précision 60 (Joueur), 50 (Hostile) ; ressources inchangées | T1 |
| Fusil (deux mains) | puissance 12 ; tir visé 24 TU, + 15 ; portée efficace 10 cases, puis − 3 points par case ; maximum 25 cases | T1 |
| Fusil, autres modes | instantané 15 TU, + 0 ; rafale de trois coups 22 TU, − 10 par coup ; chargeur de 20 ; rechargement 12 TU | T3 |
| Pistolet (une main) | puissance 8 ; instantané 10 TU, + 5 ; visé 16 TU, + 10 ; efficace 5 cases, puis − 5 par case ; maximum 12 ; chargeur de 12 ; rechargement 8 TU | T3 |
| Changer un objet de main | 4 TU | T3 |
| Bornes de la chance | 5 % et 95 % | T1 |
| Énergie des actions de combat | 0 | T1 |

Ordres de grandeur, calculés à la main : 60 TU permettent neuf pas et un tir visé, ou deux tirs visés et trois pas. Un fusil (6 à 18) met un fantassin hors de combat en deux à cinq coups au but. Un tir visé à 8 cases sur une cible à moitié exposée a 38 % de chances (75 × 1/2, arrondi une fois).

## 4. Découpage proposé

| Tranche | Contenu | Ce que le joueur peut faire | Dépend de |
|---|---|---|---|
| **T1 — Échange de tirs** | Santé et précision ; fusil de dotation, un mode, munitions illimitées ; ordre « Tirer » avec rotation automatique payante, exposition, chance affichée, tirage à graine, dégâts, mort ; Hostiles postés qui ripostent ; tireur caché révélé ; issue par élimination ; journal des tirs | viser, lire chance et exposition, tirer, se mettre à couvert, perdre un soldat, gagner ou perdre | `MEC-0007` fusionnée ; fiche acceptée ; hasard à graine |
| **T2 — L'adversaire manœuvre** (premier affrontement complet) | IA tirailleur avec couverture ; abandon par commande ; bandeau de fin ; scénario étoffé | être pris de flanc, se replier, garder l'initiative, abandonner | T1 |
| **T3 — Armement** | pistolet et fusil, règle des mains ; modes instantané, visé et rafale ; chargeurs et rechargement ; inventaire minimal ; poids affichés ; l'IA recharge et choisit son mode selon les dégâts attendus par TU | choisir le mode selon les TU et la distance, gérer les munitions, recharger sous le feu, passer au pistolet | T1 ; T2 pour l'IA |
| **T4 — Surveillance** | ordre « Surveiller » qui réserve des TU ; tir de réaction ; l'IA s'en sert | couvrir une cour, traverser sous la menace | T1, T2 |

T2 et T3 sont permutables. Reco. : l'IA d'abord, car sans adversaire qui manœuvre il n'y a pas d'affrontement ; c'est aussi l'ordre suivi par Kowlting (adversaire immobile, puis mobile, §48 puis §51). Après M1 : armure, étourdissement, blessures durables, interception par les unités interposées, grenades, frappe, ramassage, objectifs de scénario, dernière position connue (modification de S12).

**Décisions préalables par tranche.**
- T1 : D1 à D11 (§5).
- T2 : doctrine de déplacement (un déplacement puis les attaques, ou alternance) ; usage des postures par l'IA ; abandon ; Neutres inactifs ou en fuite.
- T3 : catalogue d'armes, latéralité, modèle de chargeur, rafale, coûts, surcharge appliquée ou non.
- T4 : déclencheur (ordre explicite qui réserve des TU, reco., ou réaction automatique selon les TU restantes) ; caractéristique Réactions ; nombre de réactions par unité et par phase ; événements déclencheurs (pas, rotation, posture, tir) ; ordre avec M7-C08.

**Scénarios de démonstration** (carte de la touche 0 : ferme de 16 × 12 cases de 1 500 mm, caisses de 1 300 mm, muret de 1 000 mm, P1 à P4 à l'ouest, H1 à H4 à l'est, civil N1, corps C1 ; `ObservationScenario.cs`).
- **T1.** P4, agenouillé derrière la caisse (2,7), n'est exposé à aucun Hostile. Il se relève : H3 apparaît, avec une chance et une exposition affichées. Il tire. En phase Hostile, H3 riposte sur le soldat qu'il voit le mieux. H4, couché derrière le muret, reste inexposé de loin : il faut le contourner. Un Hostile caché qui tire se révèle. La mort du dernier Hostile donne la victoire.
- **T2.** H2 quitte sa case pour la caisse (10,6), d'où il prend P3 de flanc avec une faible exposition. Un soldat placé derrière un mur plein n'est jamais visé : l'IA n'utilise que la vue de son camp. L'abandon donne la défaite.
- **T3.** P1 vide son chargeur en rafales sur H1, recharge (12 TU) et n'a plus de quoi tirer visé ; P2 passe au pistolet. Un fusil tenu avec un objet dans l'autre main est refusé.
- **T4.** P2 surveille la cour : H3 la traverse, essuie un tir de réaction et s'arrête. P1 traverse la cour que surveille H1 : sa marche est interrompue même si le tir le manque (ARB-E).

### 4.1 Points de contact avec la perception existante

| Point | Proposition | Tranche |
|---|---|---|
| Ligne de vue réutilisée pour le tir | même segment exact depuis les yeux (`Perception.Eye`), mêmes obstacles et même règle de jonction (`SightGeometry.IsBlocked`) ; aucune nouvelle primitive géométrique, seulement un nouveau jeu de points | T1 |
| Couverture géométrique | exposition = points exposés / N (§3.7) ; aucun bonus forfaitaire (C5) | T1 |
| Champ et rotation | la cible peut être hors du champ : rotation automatique payante, volume balayé contrôlé, refus révélateur comme M7-C04 | T1 |
| Réévaluation de la perception | ajouter la mort aux événements de M7-C09 : un guetteur tué cesse d'observer, et ses cibles peuvent disparaître sans trace (S12) | T1 |
| Non-fuite | chance, exposition et refus ne dépendent que d'obstacles connus (B-7) et de la cible connue ; IA sur la vue de son camp ; vues adverses dans le seul panneau de débogage (M7-C10) | T1, T2 |
| Interruption de marche | M7-C08 rend la main au joueur pour tirer ; s'y ajoute en T4 l'interruption par tir de réaction. Reco. : au même pas, le tir de réaction est résolu d'abord, puis la découverte est restituée | T4 |
| Tir de réaction | déclenché à la réévaluation qui suit un pas, une rotation ou un changement de posture de l'unité adverse, sur la vue du camp du surveillant ; résolu à la frontière du pas (Q5.1) ; interrompt même s'il manque (ARB-E) ; le tireur caché est révélé (D9) | T4 |

## 5. Décisions à prendre par le propriétaire avant le premier mandat (T1)

| # | Question | Reco. |
|---|---|---|
| D1 | Cadre | une fiche restreinte (`MEC-0008`) « premier affrontement », tranches T1 à T4, un mandat par tranche. `MEC-0001`, `MEC-0002` et `MEC-0005` restent reportées ; leurs sous-décisions ne sont reprises que par renvoi |
| D2 | Caractéristiques de T1 | santé (points) et précision (0-100), par profil ; Réactions en T4 ; Force et surcharge hors M1 |
| D3 | Précision | formule additive (précision, mode, perte au-delà de la portée efficace), multipliée par l'exposition, arrondie une fois, bornée, affichée = résolue ; une faible chance n'est pas un refus ; aucun bonus de posture |
| D4 | Ligne de tir et couverture | ligne de vue de `MEC-0007` depuis les yeux ; exposition sur N points répartis sur la hauteur, distincts des six points de la vue ; unités et corps ne bloquent pas le tir en T1 (limite déclarée) |
| D5 | Ciblage | cible : une unité Hostile connue du camp ; rotation automatique payante ; refus sans coût si aucune exposition, au-delà de la portée maximale ou faute de TU ; Neutres et alliés non ciblables en T1 |
| D6 | Résolution | un tirage de 1 à 100, comparé à la chance ; un tir manqué est sans effet ; une graine par bataille et un flux unique (EN-10, QO-13 ; `DEC-HASARD` de Kowlting) |
| D7 | Dégâts et neutralisation | puissance × tirage de 50 à 150 % ; santé ≤ 0 → morte ; corps sur place ; ni inconscience, ni armure, ni blessure durable avant M1 |
| D8 | TU et énergie | coûts fixes en TU par arme et par mode ; aucune énergie ; refus sans coût |
| D9 | IA de T1 et tireur caché | Hostile posté (pivote et tire, ne se déplace pas) ; cible : meilleure chance, puis distance, puis ordre canonique ; vue du camp seulement ; un tir révèle le tireur au camp visé jusqu'au premier ordre accepté de l'unité visée ; Neutres inactifs |
| D10 | Fin de bataille | victoire : aucun Hostile apte ; défaite : aucun soldat apte, prioritaire ; Neutres ignorés ; remplace la suspension B-3 dans les scénarios de combat |
| D11 | Données | le tableau du §3.12 comme valeurs d'essai, configurables, sans valeur d'équilibrage |

## 6. Risques et points d'attention

- **Gouvernance.** Rien de ce qui précède n'est autorisé : il faut une fiche acceptée (`CLAUDE.md` §3). T1 suppose `MEC-0007` fusionnée ; une correction tardive de LOT-1T se répercuterait sur le tir.
- **Points d'exposition.** Réutiliser les six points de la vue fausserait la couverture : l'exemple du muret (5/6 exposé), calculé à la main et non exécuté, le montre. Le nouveau jeu de points doit être testé contre un oracle indépendant, comme la ligne de vue.
- **Exactitude.** La distance euclidienne et l'exposition doivent rester exactes (M6-I04, M7-I02) : coins en ℚ(√2) pour une cible orientée en diagonale, racine de la distance. Il faut le régler techniquement avant le mandat, sans virgule flottante.
- **Performance.** Une évaluation de tir coûte (points × obstacles) ; l'IA de T2 la multiplie par les destinations et les cibles. La zone de P1 prenait déjà de 0,22 à 0,30 s en Debug (`LOT-1S-I3-UNITES-CACHEES.md` §6.5, cité par LOT-1S). Parades : limiter les candidats aux cases de la zone atteignable, ne garder que les obstacles de la boîte englobante, s'appuyer sur le cache de `SightGeometry.Of`. À mesurer dès T1.
- **Hasard.** C'est le premier aléa de la simulation : un flux unique et un ordre canonique, sinon le rejeu se perd. Les tests devront imposer les tirages, comme les scénarios déterministes de Kowlting (§48).
- **Non-fuite.** L'IA ne doit lire que la vue de son camp ; le journal d'un tir ennemi ne doit pas nommer un tireur que la règle D9 ne révèle pas ; l'issue de la bataille révèle, par construction, l'absence d'Hostiles cachés.
- **Lisibilité avec S12.** Avec un cône de 90° et sans dernière position connue, tuer un guetteur ou lui faire tourner le dos fait disparaître des ennemis. C'est à juger à l'essai ; un repère de dernière position serait une modification de S12, à décider à part.
- **IA crédible.** Un Hostile posté, avec un champ de 90° et sans mémoire, peut sembler passif en T1. T2 et la révélation du tireur caché y remédient en partie. La doctrine de Kowlting ne se transpose pas telle quelle : elle était omnisciente.
- **Létalité.** Kowlting a montré qu'une létalité trop faible rend la mort rare (§48). Les valeurs du §3.12 visent deux à cinq coups au but : à calibrer à l'essai, sans les présenter comme un équilibrage.
- **Dérive de périmètre.** L'inventaire de Kowlting a coûté une dizaine de lots d'interface. Le premier affrontement doit s'en tenir à la réserve sans grille (T3).
- **Propriété intellectuelle.** Aucune valeur ni règle d'OXCE n'est reprise ; les mentions d'OXCE viennent des analyses du dépôt ou sont marquées [NV]. Aucune fidélité n'est revendiquée. Les noms d'armes restent génériques.
- **Limites de cette proposition.** Aucune exécution, aucun test. Les études LOT-2L et la proposition du 5 décembre sont hors dépôt. Le code d'OXCE n'a pas été relu. Les chances, les ordres de grandeur et l'exemple du muret sont calculés à la main.
