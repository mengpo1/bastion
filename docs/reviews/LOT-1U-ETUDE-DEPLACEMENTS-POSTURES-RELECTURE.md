# LOT-1U — Relecture indépendante de l'étude des déplacements dans les postures

> **Publication.** Rapport publié avec l'étude (mandat LOT-1U, §11 et §13), à deux retouches près : la première ligne (« Modèle déclaré »), réservée au compte rendu de session, est retirée, ici comme dans le complément final ; les chemins absolus des deux répertoires de travail hors dépôt (`$R`, `$G`) sont remplacés par leur description. Les numéros de ligne renvoient aux versions relues de l'étude (395 lignes) et de l'annexe (105 lignes), avant corrections. Le traitement de chaque constat figure au §12 de l'étude. **Erratum :** la correction proposée pour MA-2, « elle passe entre deux unités posées sur les cases latérales », ne vaut que pour le debout, l'agenouillé et le couché orienté dans l'axe du pas ; pour le couché de cap N, les deux unités sont en (0,−1) et (1,1). Le complément final, contrôle ciblé de l'intégration par le même relecteur, l'a relevé ; l'étude est corrigée (§3.2).

**Date :** 13 décembre 2026. **Relecteur :** agent indépendant, sans part à l'étude. Lecture seule sur le dépôt : aucun fichier créé, modifié ou supprimé sous `/home/user/bastion`, aucune opération Git d'écriture.

**Objet relu :**
- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` (395 l.), ci-après « étude » ;
- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-DEMONSTRATIONS.md` (105 l.), ci-après « annexe » ;
- les trois SVG de `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-SCHEMAS/` ;
- le commit `16a7b12` : archivage du §23 de `LOT-1T-OBSERVATION-TACTIQUE.md`, transcription du mandat, ligne d'index.

**Base.** Branche `claude/lot-1u-deplacements-postures`, `HEAD` = `16a7b12`, `origin/main` = `c032a58cb4d49c11a5bc52a39543662889fcaa0a`.

**Renvois.**
- « registre l. N » : `docs/gameplay/GAMEPLAY-DECISIONS.md`.
- `$R` : répertoire des scripts de cette relecture, hors dépôt.
- `$G` : répertoire du banc de l'étude, hors dépôt ; relu et recompté, mais non tenu pour preuve.

**Outil de contrôle.** `$R/q2geo.py` recalcule la géométrie sans reprendre de code du dépôt ni de l'étude :
- nombres a + b√2 à coefficients rationnels, avec signe exact ;
- enveloppe convexe exacte ;
- séparation testée sur toutes les normales des deux polygones, ensemble complet selon la Dém. 2.

Les translations sont décidées exactement. Les rotations le sont par échantillonnage avec une marge de Lipschitz, qui signale tout cas non tranché comme « indécis » : aucun ne l'a été.

## Verdict : CONFORME AVEC RÉSERVES

**La géométrie centrale est juste :**
- les Dém. 1 à 4, 7 et 8 sont correctes ;
- le tableau du §3.2 est reproduit exactement pour les cases et les murs ;
- les situations du §3.3 sont confirmées ;
- les trois schémas concordent avec le tableau.

**Le mandat est respecté :**
- les neuf contenus du §11 sont présents et les §5 à §10 couverts ;
- le §13 est respecté : seuls `docs/mandates/` et `docs/reviews/` changent ;
- les quatre arbitrages L1 à L4 sont peu nombreux et structurants ;
- le scénario du §10 est plausible, et ses visibilités non calculées sont marquées [NV] ;
- l'archivage `16a7b12` est conforme au §2 du mandat.

**Deux affirmations doivent être corrigées avant publication :**
- MA-1 : une vérification est annoncée sans écart, alors que le banc en a compté 96 ;
- MA-2 : la comparaison entre ligne droite et pas en L est fausse face aux unités, et c'est elle qui sous-tend l'option (e) de L1.

Aucune ne change les recommandations.

**Constats :** 0 bloquant, 2 majeurs, 12 mineurs, 5 suggestions.

## 1. Bloquants

Aucun.

## 2. Majeurs

### MA-1 — « Aucun écart » annoncé, 96 écarts observés

- **Emplacement :** étude l. 133.
- **Texte :** « Éprouvé : sur 77 772 contrôles du noyau réel, dont 3 588 translations de couché à cap différent de la direction, aucun écart avec un oracle exact indépendant. »
- **Preuve (exécutée)**, dans `$G` :
  - `wc -l kernel.txt python-exact.txt python-moteur.txt` → 77 772 lignes chacun ;
  - `diff kernel.txt python-exact.txt | grep -c '^<'` → **96** ;
  - `diff kernel.txt python-moteur.txt | grep -c '^<'` → 0.

  Les 96 écarts se répartissent en 32 cases, 32 murs E et 32 murs S. Tous concernent le gabarit d'essai 1 600 × 1 600 ; première ligne : `T|case -2 -1|T13|0|5|False`.
- **Origine.** Le rapport de l'étude géométrique (hors dépôt) portait la réserve, que la synthèse a perdue :
  - `B-geometrie.md` l. 11 : « aucun écart avec un oracle exact indépendant hors des 96 cas P3 du point 3 » ;
  - même fichier, l. 27 : « 0 écart avec l'oracle aux axes du noyau ; 96 avec l'oracle exact ».
- **Portée.** Les 96 cas sont les refus à tort de la diagonale droite, que l'étude rapporte quatre lignes plus bas (l. 137). La conclusion sur la reptation n'est pas atteinte. Mais la phrase, placée sous « Éprouvé », annonce un résultat contraire à la sortie observée (`CLAUDE.md` §6 ; mandat §7, dernier alinéa).
- **Correction :**
  - l. 133 : « … aucun écart avec un oracle exact indépendant sur les translations orthogonales ; les seuls écarts sont les 96 refus à tort de la diagonale droite du gabarit d'essai 1 600 × 1 600 (ci-dessous). »
  - En bref, l. 24, au besoin : « éprouvé sur 3 588 translations de couché à cap différent de la direction, parmi 77 772 contrôles ».

### MA-2 — « Seul cas où la ligne droite serait plus permissive que le L » : faux face aux unités

- **Emplacements :**
  - étude l. 161 : « C'est le seul cas où la ligne droite serait plus permissive que le L » ;
  - étude l. 82 : « plus permissive que le L dans le seul axe d'un couché orienté en diagonale ».
- **Preuve (exécutée) :** `cd /tmp && python3 -I $R/check_straight_vs_L_units.py $R` →
  ```
  couché cap N, pas NE; unités debout en [(0, -1), (1, 1)]: L par N libre=False, L par E libre=False, ligne droite libre=True
  debout cap N (600x600), pas NE; unités debout en [(0, -1), (1, 0)]: L par N libre=False, L par E libre=False, ligne droite libre=True
  debout cap NE (600x600), pas NE; unités debout en [(0, -1), (1, 0)]: L par N libre=False, L par E libre=False, ligne droite libre=True
  ```
  Deux unités debout bloquent chacune l'un des deux L, et la ligne droite passe entre elles. C'est vrai pour le couché de cap N comme pour le debout.
- **Avec une seule unité,** l'écart existe déjà (`$R/check_table_32.py`, MI-2). Une unité debout en (0,−1) bloque le L par N du couché de cap N, mais pas sa ligne droite : seules des unités en (1,−1) et (1,0) bloquent celle-ci.
- **Contre les seuls obstacles fixes,** l'affirmation est juste, à une précision près. `python3 -I $R/check_straight_permissive.py $R` ne trouve la ligne droite plus permissive que pour un couché de cap diagonal dont le pas suit l'axe du corps, **en avant comme en arrière**. Par exemple :
  - `cap SE pas SE` et `cap SE pas NW` : `True` ;
  - `cap SW pas NE` et `cap SW pas SW` : `True`.

  La l. 161 ne dit que « qui avance ».
- **Conséquence.** L'option (e) de L1 (l. 332) repose sur cette comparaison. Celle-ci sous-estime l'avantage de la ligne droite dans une situation courante : passer en diagonale entre deux unités, quelle que soit la posture.
  - La recommandation (a) reste défendable, puisque A2 et G1 sont des règles acceptées, mais elle doit s'appuyer sur une comparaison exacte.
  - Le rapport géométrique hors dépôt prévoyait ce cas parmi les tests (`B-geometrie.md` l. 131 : « le passage entre deux unités sur les cases latérales »).
- **Correction :**
  - l. 161 : « Contre les obstacles fixes, c'est le seul cas où la ligne droite serait plus permissive que le L : un couché orienté en diagonale qui avance ou recule dans l'axe de son corps. Contre les unités, elle l'est pour tout corps : elle passe entre deux unités posées sur les cases latérales, quand chaque L en heurte une (éprouvé). »
  - l. 82 : « … plus permissive que le L dans l'axe d'un couché orienté en diagonale, et entre deux unités voisines pour toutes les postures (§3.2) ».

## 3. Mineurs

### MI-1 — Statut de B-8 et renvoi de A-6

**B-8 est marqué [A] au lieu de [R]** (étude l. 38 et l. 301 : « B-8 [A] (l. 1040) ») :
- B-8 est un arbitrage de `MEC-0005`, fiche reportée (registre l. 860 : « reportée — … les arbitrages B-1 à B-8 ont reçu une confirmation expresse ») ;
- `MEC-0006` l'applique « par renvoi » (registre l. 1016 et l. 1040) ;
- les marques de l'étude, l. 8, le classent donc [R] (« [R] : sous-décision validée d'une fiche reportée »), comme le fait `LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md` l. 44 (« B-8 [R] ») ;
- les reprises de même nature sont marquées [R] : dans l'étude, Q4.18 (l. 37) et ARB-B (l. 306) ; dans la synthèse `MEC-0008`, QO-13 et QO-16.

**A-6 est mal localisé et sans marque** (étude l. 41) :
- la l. 903 citée pour « figé dès la planification » est un texte de `MEC-0005` qui ne le dit pas ;
- M6-C10 le dit (registre l. 1090) : « Le passage diagonal est celui que la planification a retenu, sans repli ni recalcul (A-6) ».

**Correction :**
- l. 38 et l. 301 : « B-8 [R] (l. 1040, appliquée par renvoi dans `MEC-0006`) » ;
- l. 41 : « A-6 [R] (l. 1039 ; M6-C10, l. 1090) ».

### MI-2 — Le tableau du §3.2 omet les unités, pourtant essayées

- **Constat.** L'étude, l. 146, annonce : « Tous les obstacles isolés … ont été essayés : case infranchissable, mur de 100 mm sur une arête, unité debout ». Le tableau (l. 148-156) ne donne que les cases et les murs, alors qu'une unité debout ne bloque pas toujours comme une case.
- **Preuve (exécutée) :** `python3 -I $R/check_table_32.py $R`.
  - Les cases et les murs sont conformes sur les sept lignes, sans cas indécis.
  - Les unités debout diffèrent des cases sur trois mouvements :

| Mouvement | Unités debout bloquantes | Cases bloquantes |
|---|---|---|
| ligne droite | `['debout(1,-1)', 'debout(1,0)']` | quatre |
| rotation N→E | `['debout(-1,0)']` | deux |
| rotation N→NE | `[]` | deux |

- **Correction :** ajouter au tableau une colonne « Unités debout bloquantes » :
  - avant : (0,−1) ;
  - recul : (0,2) ;
  - latéral : (1,0), (1,1) ;
  - L par N : (0,−1), (1,−1), (1,0) ;
  - L par E : (1,−1), (1,0), (1,1) ;
  - ligne droite : (1,−1), (1,0) ;
  - rotation N→E : (−1,0).

### MI-3 — Énergie et seuils : deux généralisations inexactes

**Énergie.** L'étude affirme, l. 25 : « L'énergie vaut la moitié des TU ». Elle précise, l. 274 : « L'énergie vaut la moitié des TU dans tous les modes. Un tour entier de déplacement en consomme de 28 à 30 … qu'au neuvième tour continu … de 10 à 18 : le bilan reste positif ».

Or le tableau du §5.1 donne lui-même 9 TU pour 5 E et 15 TU pour 8 E : en diagonale, l'arrondi supérieur de Q3.13 dépasse la moitié. Calcul à la main :
- marche basse, 6 pas diagonaux et 1 orthogonal : 60 TU, 33 E ;
- reptation à 15 TU par pas : 4 pas, 60 TU, 32 E ;
- à 33 E par tour avec 20 E récupérées, l'énergie en début de tour vaut 100, 87, 74, 61, 48, 35, puis 22 : elle limite le déplacement **dès le septième tour** ;
- avec un tir, 4 pas diagonaux de marche basse (36 TU) coûtent 20 E : le bilan est nul, pas positif.

**Seuil.** L'étude affirme, l. 25 : « Sur trois cases au plus, les modes bas coûtent moins ». Le §5.3 (l. 268) donne pourtant l'égalité à trois cases en latéral : 10 × 3 = 4 × 3 + 18.

**Correction :**
- l. 274 : « En pas orthogonaux, l'énergie vaut la moitié des TU. En diagonale, l'arrondi supérieur de Q3.13 porte un tour à 33 E au plus, et l'énergie limite alors dès le septième tour continu. Un tour « déplacement et tir » consomme de 10 à 20 E : bilan positif ou nul. »
- l. 25 : « l'énergie vaut à peu près la moitié des TU » et « … coûtent moins jusqu'à deux ou trois cases selon la direction ».

### MI-4 — Dém. 9 (b) : « aucun mur » ne vaut que pour le mur standard

- **Constat.** L'annexe, l. 105, affirme : « La face d'un mur standard est à 700 mm … Aucune case voisine ni aucun mur ne peut bloquer cette rotation ». Or :
  - `WallType` accepte toute épaisseur entière positive (`src/Bastion.Simulation/Movement/WallType.cs` l. 13 ; le standard fait 100 mm, l. 17) ;
  - l'étude elle-même prévoit des murs de 1 200 à 2 600 mm (l. 188).
- **Preuve (exécutée) :** `python3 -I $R/check_dem2.py $R` → `épaisseur seuil = 2*(750-300*sqrt2) = 651.4718625761429`. Un mur d'arête plus épais bloque la rotation sur place d'un 600 × 600.
- **Correction :** « aucun mur d'épaisseur inférieure à 2(750 − 300√2) ≈ 651,47 mm, donc aucun mur standard ».

### MI-5 — Dém. 6 (iii) : hypothèse de la Dém. 3 (c) non satisfaite

- **Constat.** L'annexe, l. 71, raisonne ainsi : « Le pivot d'arrivée est hors de M ; d'après la Dém. 3 (c), l'emprise chevauche un pavé de bord. » Or la Dém. 3 (c) suppose au contraire que « Les pivots restent dans la carte M » (annexe l. 49).
- La conclusion reste vraie, mais par un autre argument.
- **Correction :** « Le pivot d'arrivée est le centre d'une case voisine hors de M, à 750 mm du bord. Il est donc intérieur au pavé de bord, dont la marge m = W + D + case dépasse 750 mm. Comme il est aussi intérieur à l'emprise (HD), il y a chevauchement. »

### MI-6 — §3.3 : deux précisions

**Jeu en couloir.** L'étude annonce « 400 mm de jeu » (l. 171 et l. 183). C'est vrai entre murs de 100 mm ; entre cases infranchissables, le jeu est de 450 mm.
- Preuve (exécutée) : `python3 -I $R/check_33.py $R` → `jeu latéral (mm) : 400 400`, puis `(couloir de cases infranchissables : jeu par côté = 450 mm)`.

**Couchés côte à côte.** L'étude dit, l. 174 : « Côte à côte, 900 mm les séparent, et c'est la rotation qui échoue ». Seule échoue la rotation dont les pieds balaient le voisin.
- Preuve (même script, voisin à l'est) : `rotation N->E horaire : True ; N->W antihoraire : False ; N->NW : False`.

**Correction :**
- « 400 mm de jeu par côté entre murs de 100 mm (450 mm entre cases infranchissables) » ;
- « … et la rotation dont les pieds balaient le voisin échoue ; l'autre reste libre ».

### MI-7 — §4.2 : tests à modifier mal décrits

**Constat.** Selon l'étude, l. 209, les trois tests cités « attendent le refus de P4 agenouillé ». Seul `ObservationAcceptanceTests.cs` l. 161 le fait.
- `tests/Bastion.Simulation.Tests/Battle/ObservationEyeAcceptanceTests.cs` l. 712 attend le refus d'une unité **couchée** « P » (`Member("P", …, Posture.Prone)`, l. 708), avec `ObservationScenario.Infantry` (l. 58). Il ne change qu'avec la table du couché, donc en U2, non en U1.
- Le contrôle fumée est dans le client : `src/Bastion.Client.Godot/BattleSmokeTest.cs` l. 3435-3439.

**Autres attentes de `NotStanding`, que l'étude ne mentionne pas.** Elles portent sur d'autres profils ou sur des unités sans profil. Elles restent donc valables tant que seul `ObservationScenario.Infantry` reçoit des tables :
- `ObservationEngineTests.cs` l. 384 et l. 402 (profil local défini l. 23) ;
- `BattleWalkTests.cs` l. 413-426 ;
- `BattleMovementDevelopmentTests.cs` l. 55-103 ;
- `BattleHiddenDevelopmentTests.cs` l. 333 ;
- `BattleHiddenNonLeakTests.cs` l. 98 ;
- contrôles fumée l. 464-472 et l. 1591-1592.

**Correction :** « `ObservationAcceptanceTests.cs` (l. 161) et le contrôle fumée « noAutoStand » (`src/Bastion.Client.Godot/BattleSmokeTest.cs`, l. 3435-3439) attendent le refus de P4 agenouillé (U1) ; `ObservationEyeAcceptanceTests.cs` (l. 712) celui d'un couché (U2). Les autres attentes de `NotStanding` portent sur des profils sans table et restent inchangées. »

### MI-8 — §4.2 : « un oubli échouerait bruyamment dans `Communicated` »

**Constat.** L'étude, l. 206, compte sur `Communicated` pour révéler un oubli. Or le pas réel et le pas communiqué partagent leur code :
- le pas réel (`Battle/BattleWalk.cs` l. 109, `real.EvaluateStep`) et le pas communiqué (l. 322, `model.EvaluateStep`) passent par le même `EvaluateStep` ;
- leurs modèles sortent de la même fonction `Model` (l. 318 et l. 357-374).

**Conséquences :**
- un oubli dans ce code commun ne crée aucune divergence et resterait muet : `Orientation = direction` (`Movement/MovementModel.cs` l. 109), `PathSearch` (l. 79) ou `Plan` (`BattleWalk.cs` l. 71) ;
- à l'inverse, un oubli dans `PhysicalDetection` peut lever l'exception « contradiction » de `Obstructed` (`BattleWalk.cs` l. 271-273).

La conclusion de l'étude tient, et même plus fort : le sabotage « cap remplacé par la direction » est indispensable.

**Correction :** « Un oubli dans le code commun à l'exécution et au pas communiqué resterait silencieux : d'où le sabotage … (§3.4). »

### MI-9 — Chemins de fichiers

- Étude l. 182 : `tests/Bastion.Simulation.Tests/ExactOracles.cs` n'existe pas. Le fichier est `tests/Bastion.Simulation.Tests/Movement/Geometry/ExactOracles.cs` ; `MinkowskiTimes` y est bien à la l. 485.
- L'en-tête (l. 14) déclare les chemins « relatifs à `src/Bastion.Simulation/`, sauf mention ». Or plusieurs fichiers de test ou du client sont cités par leur seul nom :
  - `BattleHiddenAcceptanceKit.cs` (l. 182) ;
  - les trois fichiers de la l. 209 ;
  - `ObservationScenario.cs` (l. 281), qui existe en deux copies.
- **Correction :** donner les chemins complets depuis la racine du dépôt.

### MI-10 — §4.3 : deux chiffres non conformes à la mesure

**Rapport de 2,5.** L'étude écrit, l. 71 : « sa recherche coûte 2,5 fois celle de la marche (§4.3) ». Le tableau cité (l. 217-219) donne un rapport de 1,75 à 2,4 :
- 505-544 ms contre 229-289 ms ;
- 1 192-1 340 ms contre 560-644 ms.

**Surcoût de 50 à 70 %.** L'étude écrit, l. 224 : « pour 50 à 70 % de temps en plus ». Ce chiffre n'est pas dans le tableau. La mesure source (`C-integration.md` l. 91, hors dépôt, une seule exécution) donne :
- 388 ms contre 229-289 ms, soit +34 à +69 % ;
- 911 ms contre 560-644 ms, soit +41 à +63 %.

La ligne source se termine par « [NV] ».

**Correction :**
- l. 71 : « environ deux fois (1,7 à 2,4) » ;
- l. 224 : « de 35 à 70 % environ (une exécution) », ou ajouter la ligne au tableau.

### MI-11 — §7, D4 et D13 : « un rampant derrière un muret n'expose rien »

**Constat.** La formule de l'étude (l. 321) est trop générale. Le muret de la touche 0 est un bloc d'une case, haut de 1 000 mm (`tests/Bastion.Simulation.Tests/Battle/ObservationScenario.cs` l. 73-74 et 140-144). Contre-exemple :
- un observateur debout dans la case voisine du muret, l'œil à 1 650 mm ;
- de l'autre côté, un couché, tête contre le muret et face à lui : ses pieds s'étendent jusqu'à 2 400 mm de la face arrière du muret ;
- la ligne de l'œil aux coins du dessus côté pieds (hauteur 500 mm, points visés de M7-C02) passe à 1 093,5 mm au droit de la face arrière : elle franchit le muret ;
- le centre du dessus, lui, reste masqué : 960 mm.

**Preuve.** Calcul exact par fractions, en plan vertical, hors moteur, non confronté à `LineOfSight`.

**Portée.** Pour la vue, le couché est visible. Pour l'exposition, tout dépend de la hauteur des points de D13 (trois tranches le long du corps), qui n'est pas fixée.

**Correction :** « … : un rampant derrière un muret est masqué aux tireurs éloignés (H4 dans la touche 0), mais un tireur proche peut voir ses jambes ; la géométrie seule en décide ».

### MI-12 — §12 : relecture « à compléter »

- **Constat.** Étude l. 395 : « À compléter après la relecture ». Or le mandat (§13) demande de « S'arrêter après publication de l'étude et de sa relecture ».
- **Correction :** consigner le verdict, le nombre de constats et leur traitement, puis publier la relecture avec l'étude, sans la ligne « Modèle déclaré ».

## 4. Suggestions

### S-1 — D19

L'extension proposée (étude l. 320) évalue, pour chaque posture, le coût de la transition puis la zone de son mode. Elle juge donc ensemble posture et destination, comme l'option (b) de D19 dans la synthèse (« posture et destination évaluées ensemble … plus coûteux pour l'IA »), sauf pour la posture prise à l'arrivée.

Le dire, avec le coût annoncé au §4.4 (7 à 20 s pour 12 Hostiles [NV]). Le propriétaire choisira ainsi entre (a) étendue et (b), sans troisième variante implicite.

### S-2 — Identifiants

Les soldats P1 à P4 et les règles A1 à A9 ne prêtent pas à confusion. Restent quatre homonymies, dont il faut qualifier chaque occurrence :
- trois « D4 » : la décision sur la propriété intellectuelle (l. 5), D4 de `MEC-0007` (l. 39 et l. 303), D4 de la synthèse (l. 321) ;
- « A6 » de `MEC-0003` et « A-6 » de LOT-1K, dans la même cellule (l. 41) ;
- « domaine H3 » de LOT-1P (l. 142) et l'Hostile H3 ;
- « règle M2 » (l. 106), sans source : il s'agit de l'arbitrage M2, `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md`.

### S-3 — §3.4, sabotage du rayon

Prenons un mur posé sur une arête à 1,5 case du pivot. Le sabotage (l. 188) n'est détecté que pour une épaisseur comprise entre deux bornes :
- borne haute : 2(2 250 − 948,68) ≈ 2 602 mm ;
- borne basse : environ 1 200 mm en translation, et 2(2 250 − 1 677,05) ≈ 1 146 mm en rotation.

La fourchette « de 1 200 à 2 600 » est prudente, mais inexacte pour la rotation. Écrire plutôt « d'environ 1 150 à 2 600 mm selon le mouvement ».

### S-4 — SVG 01

Le libellé « Arrière (S) » (l. 149 du SVG) désigne ce que le tableau et le texte appellent « recul » : harmoniser.

### S-5 — Renvoi de la l. 235

L'étude parle des « quatre choix du mandat (§7) ». Or le §7 du mandat porte sur la géométrie, et les quatre choix figurent à son §10 ; le §7 visé est celui de l'étude. Écrire « (mandat §10 ; voir §7) ».

## 5. Ce qui a été vérifié

### Exécuté (commande et sortie observées)

**Périmètre (§13 du mandat) :**
- `git status --porcelain=v1 -b` : branche à jour avec `origin/claude/lot-1u-deplacements-postures` ; non suivis : l'étude, l'annexe et le dossier des schémas ;
- `git diff --stat origin/main` : trois fichiers, tous sous `docs/`, +266 lignes ;
- `git rev-parse origin/main HEAD` → `c032a58…`, `16a7b12…` ;
- filtrage des chemins modifiés ou non suivis hors de `docs/(reviews|mandates)/` : aucun.

**Commit `16a7b12` (`git show`) :**
- le §23 reprend exactement le §2 du mandat : lot « intégralement validé », cinq essais nommés à l'identique, PR nº 42 fusionnée, `c032a58` ;
- les renvois au §22 (« Restent à faire ») et à D0 sont exacts ;
- `sha256sum` de la transcription → `dd2e3450…bc580a`, identique à la ligne d'index et au message de commit ;
- `git log -1 --format=%cI c032a58` → `2026-12-13T08:47:13+01:00`, soit 07:47:13 UTC, comme au §23 ;
- la ligne d'index ne nomme aucun modèle.

**Géométrie indépendante (`$R/q2geo.py`).** Scripts lancés : `check_table_32.py`, `check_straight_vs_L_units.py`, `check_straight_permissive.py`, `detail_capNE.py`, `check_33.py`, `check_dem2.py` ; leurs sorties sont citées aux constats. Résultats :
- tableau du §3.2 conforme pour les cases et les murs ;
- §3.3 confirmé : écarts de 600 et 900 mm ; rotation bloquée par l'allié, libre sans lui ; mur à l'ouest ; couloir ; angle de couloir ; porte ; couchés alignés à 300 et 1 200 mm ;
- contre-exemple de la Dém. 2 confirmé : sur l'axe (1, 1), S couvre [−1 600, 1 600] et B [−6 000, −3 000] ;
- exigences de la Dém. 8 confirmées pour le 600 × 600 ;
- cap NE : chaque L exige une case et deux murs de plus que la ligne droite.

**Schémas :**
- `grep` des éléments : `circle, defs, g, line, marker, path, polygon, rect, svg, text` seulement ; aucun script, lien, `href`, image, `foreignObject` ni attribut `on*` ;
- `$R/svg_cells.py` extrait les cases et arêtes surlignées de chaque panneau. Une fois retirée la ligne de légende, comptée à tort dans le dernier panneau, elles concordent avec le tableau du §3.2 et avec la l. 161 : cap NE, 3 cases et 4 murs en ligne droite, 4 cases et 6 murs par L.

**Banc de l'étude (`$G`, recompté) :** 96 écarts entre noyau et oracle exact ; 0 entre noyau et oracle restreint aux axes du moteur.

**Noms et données personnelles.** Recherche insensible à la casse des noms de modèles et de fournisseurs d'IA dans l'étude, l'annexe et les SVG (motif non reproduit ici). Seules occurrences :
- le nom du rôle d'exécution défini par `CLAUDE.md` (l. 5) ;
- le préfixe de branche fixé par le mandat (l. 3) ;
- `CLAUDE.md` cité comme fichier (l. 339 et l. 349).

Aucun nom ni identifiant de modèle, aucune adresse, aucun chemin personnel.

**Kowlting [K] :**
- `git show 05eed1e:src/rendu/plateau.lua`, l. 142 : « … a terre » ;
- `git grep -i -E "posture|agenouill|accroupi|reptation" 05eed1e -- src/` → code de sortie 1, aucune occurrence.

**D4 et D13 :** calcul exact par fractions (MI-11).

### Inspecté (lecture, sans exécution)

**Mandat (§1 à §13, en entier) :**
- les neuf contenus du §11 sont présents, aux §2 à §10 de l'étude ;
- les §5 à §10 sont couverts point par point ;
- les marques [A], [R], [O], [K], [NOUV], [OUV] et [NV] sont définies (l. 7-12) et employées.

**Annexe (preuve par preuve) :**
- Dém. 1, 2, 3 (a) et (b), 4, 7 et 8 : correctes ;
- Dém. 3 (c) : correcte sous son hypothèse ;
- Dém. 5 : inspection confirmée (`HeightMm` absent des sept fichiers ; `BattleWalk` l. 361) ;
- Dém. 6 (i) et (ii) : correctes ; pour (iii), voir MI-5 ;
- Dém. 9 (a) : correcte ; pour (b), voir MI-4.

**Code (lignes citées, contrôlées à la base `c032a58`) :**
- `StepGeometry.cs` l. 26-37, 78-80, 126-133, 160-164 et 217-228 ;
- `Collision.cs` l. 12-20 ; `Footprint.cs` l. 58-62 ; `UnitFootprints.cs` l. 219-242 ;
- `MovementModel.cs` l. 109, 215-249 et 286 ; `PathSearch.cs` l. 79 ;
- `BattleWalk.cs` l. 71, 109, 177-185, 208-224, 271-273, 303-333 et 357-374 ;
- `PhysicalDetection.cs` l. 53, 82, 84 et 107-117 ; `Perception.cs` l. 116-142 ;
- `BattleResults.cs` l. 533 ; `BattleRules.cs` l. 62 ;
- `BattleHiddenAcceptanceKit.cs` l. 301-322 ; `ExactOracles.cs` l. 485.

**Registre.** Une trentaine de renvois « l. N » ont été contrôlés :
- S12, Z1, ARB-B, ARB-E ;
- Q3.7 à Q3.13, Q4.16 à Q4.18, Q5.1 ;
- A1 à A9, B-8 ;
- M6-C09 à M6-C16, M6-I06, 1Q-T1, 1Q-QF1 ;
- pour `MEC-0007` : B3, C3, C5, D2, D4, E3, M7-C02 à M7-C09, M7-I04, §5, §7 et l'ancrage (l. 1334-1341).

Tous sont exacts, sauf A-6 (MI-1).

**Synthèse `MEC-0008` :** D3, D4, D8, D12 à D15, D17, D18 et D19 sont rapportés fidèlement. Les amendements de D17 et D19 sont cohérents avec L1 et L3 (voir S-1).

**Arithmétique (à la main) :**
- barèmes du §5.1 selon Q3.13 ;
- les six lignes du §5.2 ;
- les quatre seuils du §5.3, exacts ;
- ressources du §10 : 46 TU et 95 E ; 36 TU et 90 E ; 54 TU pour 56 disponibles ; 14 TU et 79 E ; 32 TU ; 8 + 16 TU ; 56 TU.

**Scénario du §10 (en plan, à la main).** Les visibilités sont plausibles et marquées [NV] :
- zone de P4 couché : (1,6) et (1,8) à 10 TU, (2,6) et (2,8) à 12 TU, par la case libre ;
- colonne 0 exclue : les pieds sortiraient de 900 mm ;
- H3 vu depuis (1,6) : la ligne passe au nord de la caisse (2,7) et au sud de la caisse (10,6), sur 16,6 m ;
- masques de la ferme et du muret ;
- N1 et C1 vus au pas 1 à hauteur d'agenouillé (moins de 18 000 mm) ; H2 à 17 762 mm ;
- Alt nécessaire pour viser (0,7), case sous les jambes ;
- touche 8 : P3 sans profil ;
- formats de messages de `BattleResults`.

**Rapports intermédiaires hors dépôt :** `B-geometrie.md` et `C-integration.md`, sources de MA-1 et MI-10.

## 6. Ce qui n'a pas été vérifié

- **Compilation et tests :** aucun `dotnet build` ni `dotnet test`, puisque l'étude ne modifie pas de code.
- **Banc et performances :** le banc C# du noyau (`kernelcheck`) et les mesures n'ont pas été relancés. Les chiffres du §4.3 ont été relus et recomptés depuis les fichiers, non remesurés. Le « ≈ 99 % » et le gain du cache ne sont pas contrôlés.
- **Scénario :** il n'a été exécuté ni dans le moteur ni dans le client. Ses visibilités restent approchées, et le contre-exemple de MI-11 n'a pas été confronté à `LineOfSight`.
- **Schémas :** ils n'ont pas été rendus visuellement. Seuls leur structure et leurs cases et arêtes surlignées ont été contrôlées.
- **Reprises :** D-5′ (consolidation du LOT-1M) et la relecture de `MEC-0003` §4.2 sont reprises sans nouvelle vérification.
- **Rotations :** elles sont décidées par échantillonnage à marge de Lipschitz, non par un prédicat exact (aucun cas indécis).
- **Horodatage de fusion :** la mention « relevé par l'API GitHub » a seulement été comparée à la date Git du commit `c032a58`.
- **CI et PR :** non consultées.

## Résumé

**CONFORME AVEC RÉSERVES** : 0 bloquant, 2 majeurs, 12 mineurs, 5 suggestions.
- MA-1 : une vérification est annoncée sans écart, alors que le banc en a compté 96.
- MA-2 : la comparaison entre ligne droite et pas en L est fausse face aux unités.

Les recommandations de l'étude ne changent pas ; toutes les corrections sont textuelles.

## Complément — contrôle ciblé de l'intégration des corrections

*Rapport du même relecteur, reproduit sans sa ligne « Modèle déclaré ». Ses renvois à la copie publiée de la relecture visent les 399 lignes qui précèdent ce complément.*

**Verdict : deux écarts.** §3.2 l. 161 (MA-2) : « posées sur les cases latérales » est faux pour six caps du couché sur huit ; l'erreur vient de ma propre correction proposée. §7 l. 320 (S-1) : la relative peut se lire comme si l'option (b) excluait la posture prise à l'arrivée. Tout le reste est conforme.

Les lignes citées sont celles des fichiers actuels, non suivis : étude (402 l.), annexe (105 l.), copie publiée de la relecture (399 l.), schémas.

### 1. Constat par constat
| Constat | Statut | Emplacement actuel | Base |
|---|---|---|---|
| MA-1 | fidèle | En bref l. 24 ; §3.1 l. 133 (les 96 refus à tort sont nommés) | lu |
| MA-2 | intégré, **écart 1** | §2.2 l. 82 ; §3.2 l. 161 ; §8 L1 (e) l. 332 | lu + scripts |
| MI-1 | fidèle | §1.1 l. 38 et 41 ; §6 l. 301 (« (A-6) » seul en §2.3 l. 93 : clair après l. 41) | lu |
| MI-2 | fidèle | §3.2 l. 148-156, colonne « Unités debout bloquantes » | lu, comparé à la sortie de `check_table_32` |
| MI-3 | fidèle | En bref l. 25 ; §5.3 l. 274 | lu + calcul à la main |
| MI-4 | fidèle | annexe, Dém. 9 (b), l. 105 (651,47 mm, murs standard exclus) | lu |
| MI-5 | fidèle | annexe, Dém. 6 (iii), l. 71 | lu |
| MI-6 | fidèle | §3.3 l. 171 et 174 ; §3.4 l. 183 | lu |
| MI-7 | fidèle | §4.2 l. 209 | lu |
| MI-8 | fidèle | §4.2 l. 206 | lu |
| MI-9 | fidèle | §3.4 l. 182 ; §4.2 l. 209 ; §5.4 l. 281 | lu |
| MI-10 | fidèle | §2.1 l. 71 ; §4.3 l. 224 | lu |
| MI-11 | fidèle | §7 l. 321 ; En bref l. 26 | lu + calcul à la main |
| MI-12 | fidèle | en-tête l. 3 ; §12 l. 393 et 395-402 ; annexe l. 5 ; copie publiée | lu + diff |
| S-1 | intégré, **écart 2** | §7 l. 320 | lu |
| S-2 | fidèle | en-tête l. 5 (D4) ; En bref l. 27 (D8, D14) ; §1.1 l. 41 (A6, A-6) ; §2.4 l. 106 (M2) ; §3.1 l. 142 (H3) | lu |
| S-3 | fidèle | §3.4 l. 188 | lu |
| S-4 | fidèle | schéma 01, l. 149 du SVG : « Recul (S) » | diff |
| S-5 | fidèle | §4.4 l. 235 | lu |

### 2. Écarts et points regardés de près
- **Écart 1 — §3.2 l. 161 (MA-2).**
  - Justes : la phrase sur les obstacles fixes, « en avant comme à reculons » compris, et « pour tout corps ». Pour chacun des huit caps du couché comme pour le debout, une paire d'unités bloque les deux L et laisse passer la ligne droite.
  - Faux : « elle passe entre deux unités posées sur les cases latérales ». Pour un pas NE, la paire (0,−1), (1,0) ne convient qu'au debout, à l'agenouillé (même emprise) et au couché de cap NE ou SW. Le tableau juste au-dessus le montre : l. 155, l'unité en (1,0) bloque la ligne droite du couché de cap N. Pour ce couché, la seule paire est (0,−1), (1,1).
  - L'erreur est de mon fait. La phrase sur les unités reprend mot pour mot ma correction proposée, que la copie publiée garde en l. 96. Pourtant ma propre preuve, l. 81 du même rapport, plaçait déjà les unités en (0,−1) et (1,1).
  - « (éprouvé) » laisse croire à un essai du banc de l'étude. Or celui-ci n'essaie qu'« un obstacle à la fois » (§11 l. 385).
  - Formulation proposée : « Contre les unités, elle l'est pour tout corps : elle passe entre deux unités dont chacune bloque l'un des L, sur les cases latérales pour le debout, l'agenouillé et ce couché, ailleurs pour les autres caps (couché de cap N du tableau : (0,−1) et (1,1)) (éprouvé par la relecture). »
  - Restent justes : §2.2 l. 82, L1 (e) l. 332 et §12 l. 397. Suggestion : ajouter une ligne d'erratum à la note de publication de la relecture, qui n'annonce que deux retouches.
- **Écart 2 — §7 l. 320 (S-1).**
  - Le texte dit « … de l'option (b), qui juge ensemble posture et destination, sans la posture prise à l'arrivée ». La lecture naturelle rattache cette exclusion à (b), ce qui contredit la synthèse (`LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` l. 84 : « y compris une posture prise à l'arrivée avant de tirer »).
  - Formulation proposée : « … de l'option (b), qui juge ensemble posture et destination ; elle s'en distingue en ignorant la posture prise à l'arrivée avant de tirer, que (b) inclut ; coût estimé : 7 à 20 s pour 12 Hostiles sur 30 × 30, sans cache (§4.4) [NV] ». La mention « sur 30 × 30 » figure en §4.4 l. 236 mais manque en l. 320.
- **MI-3, §5.3 l. 274 : juste.**
  - Un tour sans tir coûte de 28 E (reptation avant, 7 pas de 8 TU) à 33 E (marche basse, 6 pas diagonaux et 1 orthogonal). La reptation plafonne à 32 E.
  - Au pire cas, l'énergie en début de tour vaut 100, 87, 74, 61, 48, 35, puis 22 : la limite tombe au 7e tour.
  - Avec un tir visé de 24 TU : 20 E au plus (marche basse, 4 pas diagonaux) et 10 E au moins (décalage, tir, retour, §5.2) ; le bilan est positif ou nul.
- **MI-11, §7 l. 321 et En bref l. 26 :** fidèles à ma correction, qui est attribuée à la relecture. « Aux tireurs éloignés » est exact : de loin, la visée sur un corps haut de 500 mm passe sous l'arête du muret de 1 000 mm.
- **§12 l. 395-402 :** exact (verdict, nombres de constats, outils propres, résumé par constat). Si l'écart 1 est corrigé, il faudra le dire en une ligne, car « tous intégrés » couvre aujourd'hui la formulation fautive.

### 3. Copie publiée, schémas, noms
- **Copie publiée de la relecture :** rien d'autre que ce qu'annonce la note. Le diff montre trois zones : l. 1-2 de l'original retirées ; note de publication insérée en l. 3-4 ; l. 17-18, chemins remplacés par une description. Les deux phrases ajoutées à la note (numérotation de la version relue, renvoi au §12) sont exactes.
- **Schémas :** seul le 01 change, en l. 149 (« Arrière (S) » devient « Recul (S) ») ; 02 et 03 sont identiques.
- **Noms :** aucun nom ni identifiant de modèle ou de fournisseur d'IA dans les six fichiers. Occurrences admises : `CLAUDE.md`, le nom de la branche, et, en l. 5 de l'étude (définition de « Reco. »), le nom du rôle d'exécution défini par `CLAUDE.md`. Ce dernier est un nom de rôle et non un identifiant ; à garder ou non selon votre règle de publication.

### 4. Exécuté, inspecté, limite
- **Exécuté (codes de retour observés) :** `diff` de la relecture (rc=1, trois zones) et des schémas (01 : rc=1 ; 02 et 03 : rc=0) ; `check_lateral_units.py` et `search_units_pairs.py` (rc=0 ; scripts propres, qui n'importent que la bibliothèque standard et `q2geo.py`) ; recherche des noms par `grep` (0 sur les six fichiers) ; `git status` (quatre éléments non suivis) et `wc -l`.
- **Inspecté :** lecture intégrale de l'étude, de l'annexe (en-tête, Dém. 6 (iii), Dém. 9 (b)) et de la synthèse l. 84 ; calculs à la main pour la fatigue et le muret.
- **Limite :** aucune copie de l'étude relue (395 l.) n'était disponible. Je ne peux donc pas exclure une modification non annoncée hors des passages contrôlés.
