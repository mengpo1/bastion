# Bastion.Client.Godot — prototype technique (lots 1D à 1G)

Ce prototype est une scène Godot 2D, vue du dessus, reliée au moteur `Bastion.Simulation`. On y clique sur une case de la zone atteignable, et l'unité s'y déplace selon le résultat du moteur. Depuis le lot 1F, c'est aussi un banc d'essai de MEC-0003 : trois scénarios fixes permettent d'observer un mur et des terrains. Ce n'est ni le design final de l'interface, ni une mécanique de gameplay. Depuis le lot 1G, un quatrième scénario permet d'essayer la gestion élémentaire des tours de MEC-0004 : fin de tour et récupération des TU et de l'énergie.

## Ce que fait la scène

**Quatre scénarios fixes**, choisis par les touches 1 à 4. Ce sont des données de démonstration, et non des règles de jeu. Partout, la carte MEC-0003 compte 5 × 5 cases de 1 500 mm, et l'unité `UnitBody.StandardHuman` part de (1,4), orientée N. Elle dispose de 20 TU et de 10 d'énergie dans les scénarios 1 à 3, et de 12 TU et de 35 d'énergie dans le scénario 4.

| Touche | Scénario | Carte |
|---|---|---|
| 1 | référence (lot 1D), chargé au lancement | terrain normal partout ; case infranchissable en (3,2) |
| 2 | mur et recherche de chemin | terrain normal partout ; mur standard sur l'arête est de (1,4) |
| 3 | coûts des terrains | terrain difficile en (2,4), très difficile en (3,4), normal ailleurs |
| 4 | gestion des tours (MEC-0004), au tour 1 | celle du scénario 1 |

**Affichage :**
- en vert, la zone atteignable rendue par `ComputeReachability` ;
- en gris foncé barré, une case infranchissable ;
- en trait noir, un mur, à l'épaisseur donnée par le moteur ;
- un cadre orange pour le terrain difficile et un cadre brun pour le terrain très difficile ; sans cadre, le terrain est normal ;
- l'unité est un disque, avec un trait jaune qui indique son orientation ;
- sous la carte, la légende de ces couleurs ;
- à droite :
  - le numéro et le titre du scénario ;
  - dans le seul scénario 4, le numéro du tour ;
  - la position, l'orientation, les TU, l'énergie et le nombre de cases atteignables ;
  - les directions du chemin choisi par le moteur pour le dernier ordre exécuté, par exemple « N → SE » ;
  - le dernier résultat et les commandes. Dans le scénario 4, la commande T s'y ajoute.

Les murs, les terrains et la case infranchissable sont lus dans la carte du moteur (`WallBetween`, `TerrainAt`, `IsBlocked`), et non recopiés par la scène.

**Commandes :**
- **clic gauche** sur une case : ordre transmis au moteur par `ExecuteOrder`. L'affichage reprend l'état rendu par le moteur, puis la zone est recalculée. Un ordre refusé ne change rien et affiche le message du moteur.
- **touches 1 à 4** de la rangée des chiffres : chargent le scénario correspondant, dans son état initial ; dans le scénario 4 déjà actif, la touche 4 le réinitialise. Sur un clavier AZERTY, ce sont les touches « & », « é », « " » et « ' », sans la touche Maj : la scène reconnaît la position de la touche. Le pavé numérique n'est pas pris en charge.
- **touche T**, dans le seul scénario 4 : termine le tour. Le moteur de tours (`TurnRules.EndTurn`) récupère les TU et l'énergie, plafonnées (60 TU récupérées pour 60 au plus, 20 d'énergie pour 100 au plus), et passe au tour suivant. La position, l'orientation et le chemin du dernier déplacement sont conservés ; le dernier résultat devient le compte rendu du moteur. La touche T est sans effet dans les scénarios 1 à 3.
- **touche R** : recrée l'état initial du scénario courant. C'est une commande de débogage, pas une règle de gameplay. Dans le scénario 4, elle restaure aussi le tour 1 et le message initial du scénario.

La scène ne contient aucune règle : elle convertit les pixels en cases, transmet les ordres et affiche les résultats. Le déplacement est instantané. Dans le scénario 2, c'est le moteur qui décide si la case située derrière le mur reste atteignable par un autre chemin, et par lequel. Dans le scénario 4, les récupérations et le numéro de tour viennent du moteur de tours ; la scène ne les calcule pas.

## Scène de bataille (MEC-0006, tranche I1 — lot 1Q)

Depuis le lot 1Q, la **touche 5** du prototype ouvre une scène de bataille à trois camps : Joueur, Hostile et Neutre. Elle montre la tranche I1 de MEC-0006 : création de la bataille validée par le moteur, phases et tours, récupérations, suspensions, sélection et vue du Joueur. **Aucune marche n'existe dans cette tranche** : un clic sélectionne une unité, il ne la déplace pas. Depuis le lot 1R, la touche 8 de cette scène ouvre la bataille de marche de la tranche I2 (section suivante) ; les scénarios 5, 6 et 7 restent sans marche. Les scénarios sont des données de test au sens d'A-10.4, dans `BattleScenarios.cs` ; toutes les règles viennent de `Bastion.Simulation.Battle`. La scène (`Battle.tscn`, script `BattleScene.cs`) convertit les clics en cases, appelle le moteur et dessine ce que contient la vue du Joueur.

### Lancer et essayer la scène

Depuis la racine du dépôt, avec `GODOT` défini comme à la section « Ouverture et lancement » :

```bash
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
"$GODOT" --path src/Bastion.Client.Godot
```

Le prototype s'ouvre sur son scénario 1 ; appuyer sur **5** ouvre la scène de bataille. Sous macOS, `GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot` (chemin non vérifié de façon indépendante), ou ouverture de `src/Bastion.Client.Godot/project.godot` dans l'éditeur, puis lancement du projet.

### Commandes

| Commande | Effet |
|---|---|
| **5** (dans le prototype) | ouvre la scène de bataille, sur la bataille principale |
| **5**, **6**, **7** (dans la scène de bataille) | chargent la bataille principale, la variante 6, la variante 7, dans leur état de départ |
| **8** (dans la scène de bataille, depuis le lot 1R) | charge la bataille de marche (section suivante) |
| **clic gauche** sur une unité du Joueur | la sélectionne, si le moteur l'accepte ; sinon, le refus du moteur s'affiche et la sélection ne change pas |
| **clic gauche** sur une case verte (depuis le lot 1R) | ordre de marche de l'unité sélectionnée, dans la bataille de marche (section suivante) |
| **clic droit** (depuis le lot 1R) | désélectionne ; ne défait jamais un déplacement |
| **T** | termine la phase du Joueur : le moteur traite les phases Hostile et Neutre, puis ouvre le tour suivant ou suspend la bataille |
| **R** | recrée le scénario courant (commande de débogage, pas une règle de gameplay) |
| **Échap** | revient au prototype, sur son scénario 1 dans son état initial |

Comme pour les touches 1 à 4, les touches 5 à 8 sont reconnues par leur position sur un clavier AZERTY (« ( », « - », « è » et « _ » sans la touche Maj). Depuis le lot 1R, le clic gauche agit **au relâchement** du bouton, et seulement si le bouton a été enfoncé sur la même case (convention de Kowlting) ; un glisser d'une case à une autre ne fait rien.

Dans les scénarios 5, 6 et 7, qui n'ont pas de barème de marche, un clic sur une case vide garde son effet de la tranche I1 (« aucune sélection ») ; le panneau indique, pour l'unité sélectionnée, que la marche est indisponible dans ce scénario.

### Données

Carte de 8 × 6 cases de 1 500 mm : case infranchissable en (3,1), mur standard sur l'arête est de (2,0). Emprises en largeur × profondeur × hauteur (Q1.6). Toutes les unités ont 60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées (profil de test Q4.6). Relations entre camps : libellé « non décidée » pour chaque paire, sans effet (QO-14).

| Unité | Camp | État | Posture | Case | Orientation | Emprise (mm) | TU, énergie | Connue du Joueur |
|---|---|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (1,4) | N | 600 × 600 × 1 800 | 30, 50 | propre |
| P2 | Joueur | apte | debout | (2,4) | NE | 600 × 600 × 1 800 | 60, 100 | propre |
| P3 | Joueur | apte | agenouillée | (3,5) | E | 600 × 600 × 1 200 | 0, 0 | propre |
| P4 | Joueur | inapte | couchée | (1,2) | E | 1 200 × 600 × 500 | 10, 10 | propre |
| P5 | Joueur | morte | couchée | (2,3) | NE | 1 200 × 600 × 500 | 0, 0 | propre |
| H1 | Hostile | apte | debout | (5,1) | S | 600 × 600 × 1 800 | 60, 100 | déclarée |
| H2 | Hostile | apte | debout | (6,1) | S | 600 × 600 × 1 800 | 60, 100 | **cachée** |
| H3 | Hostile | apte | debout | (5,4) | N | 2 400 × 600 × 1 800, dépasse sa case | 60, 100 | déclarée |
| H4 | Hostile | inconsciente | couchée | (6,3) | N | 1 200 × 600 × 500 | 0, 0 | déclarée |
| H5 | Hostile | apte | debout | (4,0) | N | 1 500 × 600 × 1 800 | 60, 100 | déclarée |
| N1 | Neutre | apte | debout | (7,5) | W | 600 × 600 × 1 800 | 60, 100 | déclarée |
| N2 | Neutre | morte | couchée | (0,0) | SE | 1 200 × 600 × 500 | 0, 0 | déclarée |
| N3 | Neutre | apte | debout | (5,0) | N | 1 500 × 600 × 1 800 | 60, 100 | déclarée ; au contact exact de H5 |

**Emplacement de l'unité cachée H2 :** case **(6,1)**, à l'est de H1. Elle figure dans les données, mais pas dans la vue du Joueur : rien ne s'affiche en (6,1), et un clic sur cette case reçoit la même réponse qu'un clic sur une case vide.

**Variantes**, mêmes unités :
- **variante 6** : P1, P2 et P3 sont conscientes inaptes. Le Joueur n'a plus aucune unité apte ; H1, H2, H3, H5, N1 et N3 restent aptes ;
- **variante 7** : celles de la variante 6, plus H1, H2, H3, H5, N1 et N3 conscientes inaptes. Aucun camp n'a d'unité apte.

Dans les deux variantes, les trois phases passent seules et la bataille est suspendue au tour 1, avec le **même** message : « Bataille suspendue : aucune unité jouable. » La touche T y est refusée. Le moteur conserve en interne deux motifs distincts (B-3 pour la variante 6, A-10.3 pour la variante 7), mais aucun affichage ne les distingue, pour ne rien révéler des unités que le Joueur ne connaît pas (décision 1Q-A10.3 du propriétaire). Le panneau et le journal des deux variantes sont identiques, au nom du scénario près.

### Affichage

Depuis l'addendum correctif nº 2 du lot 1R, cet affichage est remplacé par la présentation isométrique décrite à la section « Bataille de marche », sous-section « Présentation », commune aux touches 5 à 8 ; le panneau, le journal et la légende ci-dessous sont dans le panneau de débogage (bouton **DEBUG**). La description qui suit est celle des lots 1Q et 1R.

- **Carte** : grille ; case infranchissable en rouge brique, barrée d'une croix sombre, de la couleur du fond ; mur en trait rouge brique, à l'épaisseur donnée par le moteur.
- **Unités** de la vue du Joueur, dessinées selon leur emprise réelle orientée (largeur perpendiculaire à la face, profondeur selon la face). Une unité apte est en couleur pleine, une inapte en couleur atténuée ; un corps inconscient ou mort est une dalle sombre barrée, de la teinte de son camp. Sous l'identifiant, deux lettres indiquent l'état (A apte, I inapte, Z inconscient, M mort) et la posture (D debout, G agenouillé, C couché). Un trait blanc indique la face.
- **Palette** (depuis le lot 1R, dans la continuité de Kowlting) : fond sombre, sol gris bleuté, cases infranchissables et murs rouge brique, Joueur jaune, Hostile cramoisi, Neutre bleu azur ; corps gris (Joueur), sarcelle sombre (Hostile) ou bleu sombre (Neutre). L'unité sélectionnée est repérée par un carré jaune pur sur sa case ; la case survolée, par un contour jaune clair. Au lot 1Q, le Joueur était bleu, Hostile rouge, Neutre jaune, la sélection encadrée en vert.
- **Sous la carte** : la légende, puis le journal du Joueur : les dix derniers événements qui lui sont visibles. Pour ses propres phases, il montre les récupérations de ses unités ; pour les phases Hostile et Neutre, seulement leur début et leur fin, sans détail par unité ni motif.
- **À droite** : le scénario, le tour, la phase, le statut ou le message de suspension, l'unité sélectionnée (état, posture, TU et énergie avec leurs plafonds), le dernier résultat et les commandes.

### Validation manuelle proposée

1. Lancer le prototype : scénario 1 comme avant. Appuyer sur **5** : la scène de bataille s'ouvre.
2. Vérifier la carte et les unités des trois camps avec leur emprise réelle : H3 dépasse sa case, P2 est orienté en diagonale, P5 est un corps couché orienté NE, H5 et N3 sont au contact. Le panneau affiche « Tour : 1 » et « Phase : Joueur » ; le journal montre les récupérations de l'entrée en phase : P1 de 30 à 60 TU et de 50 à 70 d'énergie, P2 inchangé, P3 de 0 à 60 TU et de 0 à 20 d'énergie, P4 de 10 à 60 TU et de 10 à 30 d'énergie. P5, mort, ne récupère pas.
3. Cliquer sur P1 : il est sélectionné ; le panneau montre « consciente apte », « debout », 60 / 60 TU et 70 / 100 d'énergie. Cliquer sur P2 : la sélection change, rien d'autre.
4. Cliquer sur P3, agenouillé et apte : sélectionnable. Cliquer sur P4 (inapte), sur P5 (mort), sur H4 (inconsciente, Hostile), sur H1 ou sur N1 : refus, avec son motif ; la sélection ne change pas.
5. Appuyer sur **T** : le moteur produit onze événements visibles du Joueur (« Tour 1 — phase Joueur : fin. », début et fin des phases Hostile et Neutre, « Début du tour 2. », début de la phase Joueur du tour 2, puis les quatre récupérations de P1 à P4). Le journal ne garde que les dix derniers événements visibles : la ligne de fin de la phase Joueur en sort, et il commence à « Tour 1 — phase Hostile : début. ». Il montre, dans cet ordre :
   - « Tour 1 — phase Hostile : début. » ;
   - « Tour 1 — phase Hostile : fin. » ;
   - « Tour 1 — phase Neutre : début. » ;
   - « Tour 1 — phase Neutre : fin. » ;
   - « Début du tour 2. » ;
   - « Tour 2 — phase Joueur : début. » ;
   - « Tour 2 — P1 récupère : TU 60 → 60, énergie 70 → 90. » ;
   - « Tour 2 — P2 récupère : TU 60 → 60, énergie 100 → 100. » ;
   - « Tour 2 — P3 récupère : TU 60 → 60, énergie 20 → 40. » ;
   - « Tour 2 — P4 récupère : TU 60 → 60, énergie 30 → 50. »

   P1 passe donc à 90 d'énergie. Le panneau affiche « Tour : 2 » et « Phase : Joueur ». Recommencer.
6. Appuyer sur **6** : les phases passent seules ; message « Bataille suspendue : aucune unité jouable. », tour 1 ; T est refusée.
7. Appuyer sur **7** : même message, « Bataille suspendue : aucune unité jouable. », tour 1 ; aucun autre libellé de suspension n'apparaît.
8. **R** réinitialise la variante courante ; **5** revient à la bataille principale.
9. H2, Hostile cachée, est en (6,1) : rien ne s'y affiche.
10. **Échap** : retour au prototype, au scénario 1 ; les touches 1 à 4 se comportent comme avant.

### Contrôle fumée de la scène de bataille

Après les contrôles des scénarios 1 à 4, inchangés et dans le même ordre, le contrôle fumée enchaîne celui de la scène de bataille (`BattleSmokeTest.cs`) :
1. les trois scénarios de la scène sont créés sans erreur par le moteur ;
2. la touche 5, telle qu'un clavier AZERTY la transmet (« ( » à la position de la touche 5), ouvre la scène : tour 1, phase Joueur, journal de l'entrée en phase ; les unités dessinées sont celles de la vue du Joueur rendue par le moteur, au nombre de 12 ; H2 figure dans les données mais n'est ni dans la vue ni dans le dessin ;
3. clic sur P1 : sélection ; clic sur H1 : refus du moteur ; clic sur la case de H2 : même réponse qu'une case vide ;
4. touche T : tour 2, et le journal reçoit exactement les événements visibles du Joueur rendus par le moteur, sans détail des phases Hostile et Neutre ; touche R ;
5. touche 6 (« - ») : trois phases passées, suspension au tour 1 avec le message unique ; les vues des camps remplissent les conditions du motif interne B-3 ; T est refusée ;
6. touche 7 (« è ») : même message, tour 1 ; les vues remplissent les conditions du motif interne A-10.3 ; le statut et le journal sont identiques à ceux de la variante 6 ; le panneau et le journal n'affichent aucun autre libellé de suspension ; touche R ;
7. touche 5, par son seul libellé : retour à la bataille principale ;
8. touche Échap : retour au prototype, scénario 1 dans son état initial ; la scène du prototype, rechargée, ne relance pas le contrôle fumée.

Le motif interne d'une suspension n'est accessible qu'aux tests .NET : le contrôle fumée vérifie les conditions de chaque motif dans les vues publiques des camps, et le message unique. Avec `--capture=<dossier>`, les images de cette partie sont nommées `bataille-NN-<étape>.png`.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb (rendu OpenGL 3 logiciel de Mesa), en local, lors de la production du lot 1Q. Les touches 5, 6 et 7 sont vérifiées par des événements simulés seulement ; aucun essai sur écran réel, avec un clavier ou une souris physiques, sous macOS ou sous Windows, n'a été fait par Claude Code. Sur un clavier AZERTY de Mac, la touche 6 donne « § » : la reconnaissance par position devrait la prendre en charge, sans vérification.

**Essais manuels déclarés par le propriétaire.** Dans le mandat du lot 1R (1er décembre 2026, `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-transcription.md`, §1), le propriétaire déclare la tranche I1 validée et ses six essais manuels satisfaisants :
1. affichage ;
2. sélection ;
3. fin de tour ;
4. suspensions ;
5. réinitialisation ;
6. ergonomie générale.

Ce sont des déclarations du propriétaire, distinctes des contrôles automatisés et non reproduites de façon indépendante. Ni le système, ni le commit essayé, ni les périphériques ne sont précisés.

## Bataille de marche (MEC-0006, tranche I2 — lot 1R)

Depuis le lot 1R, la **touche 8** de la scène de bataille charge une bataille où le Joueur fait marcher plusieurs soldats : tranche I2 de MEC-0006, occupants connus. La zone atteignable, les chemins, les rotations, les passages diagonaux, les coûts et les refus viennent du moteur (`BattleRules.ComputeReachableZone`, `BattleRules.OrderWalk`), qui reprend la marche de MEC-0003 en y ajoutant les volumes réels des autres unités conscientes ; les corps sont traversables. La scène n'en calcule rien.

### Ouvrir la bataille de marche

Lancer le prototype (section « Ouverture et lancement »), appuyer sur **5** pour ouvrir la scène de bataille, puis sur **8**. La fenêtre s'ouvre à 1 280 × 900 pixels, redimensionnable (`project.godot` : étirement `canvas_items`, aspect `expand`). À chaque lancement, une fois par processus, elle est adaptée à l'écran : taille multipliée par l'échelle de l'écran (2 sur un écran Retina, où Godot compte en pixels physiques), réduite en gardant ses proportions si elle dépasse 90 % de la zone utilisable, centrée, avec une taille minimale. Cette adaptation n'a pas lieu pendant le contrôle fumée ; en mode headless, la fenêtre racine, virtuelle, reçoit seulement la taille de base, sans lecture de l'écran.

### Présentation (addendum correctif nº 2 du lot 1R)

Depuis l'addendum correctif nº 2 du lot 1R, la scène de bataille (touches 5 à 8) a une présentation de jeu tactique, dans la continuité de Kowlting (couleurs, volumes, ombrage, boîtes de sélection et de survol, bandeau) :
- **plateau isométrique** 2:1, dessiné en 2D, du fond vers l'avant (algorithme du peintre) ; sol gris bleuté, zone atteignable en vert, cases du dernier chemin exécuté en rose avec un trait fin au sol ;
- **volumes** tirés des millimètres du moteur : cases infranchissables en cubes de brique, murs en prismes minces le long de l'arête, à l'épaisseur du moteur ; unités en prismes de leur emprise réelle orientée et de leur hauteur réelle (jambes, torse, tête crème ; un nez sombre indique la face) ; une agenouillée est plus basse, une couchée est une dalle ; une inapte a une couleur ternie ; un corps est une dalle basse dans la couleur de corps de son camp. Joueur jaune, Hostile cramoisi, Neutre bleu azur ;
- **repères** : boîte filaire jaune pur autour de l'unité sélectionnée, boîte filaire jaune clair d'une case de haut sur la case survolée ; identifiant court (P1, H2…) au-dessus de chaque unité ; au survol d'une unité, une étiquette donne son identifiant, son camp, son état et sa posture ; les cubes et murs placés devant la case survolée ou devant une unité connue, corps compris, deviennent transparents, comme les unités Hostiles ou Neutres placées devant la case survolée ou l'unité sélectionnée ; les soldats du Joueur restent opaques ; une rose des vents, en bas à gauche, montre le Nord ;
- **interface** : dernier résultat en haut à gauche ; « Tour N — Phase du Joueur » en haut à droite (en cramoisi, avec le message de suspension, quand la bataille est suspendue) et le bouton **DEBUG** ; en bas, un bandeau : identité de l'unité sélectionnée à gauche (identifiant et camp, état, posture), bouton de fin de tour et commandes de vue au centre, ressources à droite (TU et énergie, jauges et nombres). Sans sélection, une invite remplace ces informations ;
- **débogage** : masqué par défaut, le panneau de débogage (bouton **DEBUG**, seul à l'ouvrir et à le fermer) montre sans changement le panneau et le journal du lot 1R, la légende des couleurs et des marques, et les commandes ; les étiquettes des unités y ajoutent les marques d'état et de posture (A, I, Z, M ; D, G, C).

**Clic sur le plateau** (décision M2 du propriétaire, option B, règle à trois niveaux) : si le pointeur est sur la silhouette d'un soldat du Joueur ni mort ni inconscient, comme avant la décision, le clic vise la case de celui qui est dessiné le plus devant, même à travers une autre unité dessinée devant lui (d'un autre camp, ou un corps) ; sinon, s'il est sur la silhouette de toute autre unité, quels que soient son camp et son état, corps compris, la case de celle qui est dessinée le plus devant ; sinon, la case du sol sous le pointeur. Sur la dalle d'un corps, le clic vise donc la case du corps. Un clic sur une unité Hostile ou Neutre qui n'est pas un corps reçoit la réponse du moteur pour sa case (un refus), jamais une marche vers une case cachée derrière elle ; le survol désigne la même case que le clic. Une case que des silhouettes couvrent entièrement se vise en tournant la vue (Q / E) : ainsi (4,2), derrière H1 dans l'orientation initiale.

### Commandes

| Commande | Effet |
|---|---|
| **clic gauche** sur un soldat du Joueur | le sélectionne ; sa zone atteignable s'affiche en vert |
| **clic gauche** sur une case verte | l'unité sélectionnée y marche, en un seul clic : le moteur exécute le chemin pas à pas ; les cases parcourues s'affichent en rose, jusqu'à l'action suivante |
| **clic gauche** sur une autre case vide | ordre de marche refusé par le moteur ; le motif s'affiche (« destination hors de la zone atteignable », « posture non debout ») |
| **clic droit** | désélectionne ; ne défait jamais un déplacement |
| **T**, ou le bouton **Fin de tour** du bandeau | termine la phase du Joueur (même méthode) ; au tour suivant, chaque unité a récupéré ses TU et son énergie, plafonnées |
| **Q** / **E**, ou les boutons de rotation | tourne la vue d'un quart de tour vers la gauche (sens antihoraire) / vers la droite (sens horaire) ; touches lues par leur libellé |
| **molette**, **pincement** (pavé tactile), **+** / **−** du pavé numérique, ou les boutons loupe | zoom ; la molette et le pincement zooment vers le pointeur |
| **clic milieu glissé**, **défilement à deux doigts** (pavé tactile), **flèches** | déplace la vue |
| **Origine** (Home) | recadre le plateau ; tant que la vue n'est ni zoomée ni déplacée, elle suit la taille de la fenêtre |
| **F11**, ou le bouton plein écran | plein écran, ou retour en fenêtre |
| bouton **DEBUG** | montre ou masque le panneau de débogage ; aucune touche ne le fait (F3 est sans effet, comme dans Kowlting) |
| **R**, **5**, **6**, **7**, **Échap** | comme dans la scène de bataille |

Le « - » de la rangée des chiffres reste la touche 6 d'un clavier AZERTY : il ne zoome pas. Le survol ne fait que dessiner la boîte de survol et l'étiquette, et rendre transparents les volumes et les unités Hostiles ou Neutres placés devant la case survolée. Sur un portable Mac sans touche Origine ni pavé numérique : Origine s'obtient par Fn+← ; le zoom au clavier demande un pavé numérique, sinon le pincement, la molette ou les boutons loupe (non vérifié sur Mac). Une case verte qui porte un corps reçoit un ordre de marche : le soldat peut s'arrêter sur un corps. Un clic sur le bandeau n'atteint jamais le plateau.

### Données

Carte de 8 × 6 cases de 1 500 mm : cases infranchissables en (3,3) et (3,4), mur standard sur l'arête est de (2,5). Barème initial de MEC-0003 : 4 TU et 2 d'énergie par pas orthogonal sur terrain normal, 6 TU et 3 d'énergie par pas diagonal. Toutes les unités non-Joueur sont déclarées connues du Joueur : la garde d'incrément de la tranche I2 refuse un scénario de marche qui garderait une unité cachée. Profil de test Q4.6 (60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées), sauf P4. Relations : « non décidée ».

| Unité | Camp | État | Posture | Case | Face | Emprise (mm) | Rôle dans l'essai |
|---|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (0,1) | N | 600 × 600 × 1 800 | contourner N1 ; passer en diagonale près de H2 |
| P2 | Joueur | apte | debout | (0,3) | N | 600 × 600 × 1 800 | traverser le corps H3 ; contourner les cases infranchissables |
| P3 | Joueur | apte | agenouillée | (0,5) | E | 600 × 600 × 1 200 | ordre de marche refusé : posture non debout |
| P4 | Joueur | apte | debout | (1,5) | N | 600 × 600 × 1 800 | 24 TU au plus, 24 récupérées : épuiser ses TU, finir la phase, remarcher |
| P5 | Joueur | apte | debout | (6,2) | N | 1 500 × 600 × 1 800 | partenaire de l'essai du contact : P6 vient se placer contre elle |
| P6 | Joueur | apte | debout | (7,3) | N | 1 500 × 600 × 1 800 | glisser vers le N le long de P5 et finir au contact exact ; en colonne 7, le bord de la carte l'empêche de tourner |
| H1 | Hostile | apte | debout | (6,4) | N | 2 700 × 1 200 × 2 000, dépasse sa case de 600 mm à l'est et à l'ouest | ses cases voisines (5,4) et (7,4) sont hors de la zone |
| H2 | Hostile | apte | debout | (5,2) | NE | 2 700 × 600 × 1 800, orientée en diagonale, dépasse vers le NO et le SE | un pas diagonal voisin change de passage ou devient impossible |
| H3 | Hostile | morte | couchée | (1,3) | E | 1 200 × 600 × 500 | corps traversable |
| N1 | Neutre | apte | debout | (1,1) | S | 600 × 600 × 1 800 | unité consciente à contourner |

### Validation manuelle proposée

Les attendus chiffrés viennent du moteur ; le contrôle fumée les vérifie. Les ressources se lisent dans le bandeau (à droite) ; le texte du panneau du lot 1R, dans le panneau de débogage (bouton DEBUG). Quand une unité couvre le centre d'une case, viser sa partie dégagée (la boîte de survol montre la case visée) ou tourner la vue : c'est le cas, dans l'orientation initiale, de (4,3), (3,1) et (5,4) aux étapes 4 à 6, que H1 couvre en partie.
1. Lancer le prototype : la fenêtre fait 1 280 × 900 (ou moins, adaptée à l'écran). Appuyer sur **5**, puis **8** : la bataille de marche s'ouvre au tour 1, phase Joueur, en vue isométrique ; le panneau de débogage est masqué ; l'indicateur affiche « Tour 1 — Phase du Joueur ».
2. Cliquer sur **P2** : sa zone verte s'affiche ; le bandeau montre « P2 — Joueur », « consciente apte », « debout », TU 60 / 60 et Énergie 100 / 100. La case du corps H3, (1,3), est verte ; celles de N1, de P1 et des cases infranchissables ne le sont pas, ni (5,4) et (7,4), que le volume de H1 touche.
3. Cliquer sur **(2,3)** : P2 traverse le corps ; trace rose (0,3), (1,3), (2,3) ; le bandeau affiche TU 52 / 60 et Énergie 96 / 100 ; les cubes de (3,3) et (3,4), devant P2, deviennent transparents.
4. Cliquer sur **(4,3)** : P2 contourne les cases infranchissables par le nord.
5. Cliquer sur **P1**, puis sur **(3,1)** : P1 contourne N1. La case **(4,2)** est cachée derrière H1 : un clic sur H1 donne le refus du moteur, sans marche. Tourner la vue d'un quart de tour (**Q**), puis cliquer sur **(4,2)** : P1 fait un pas SE par le passage S (trace par (3,2)). **E** rend l'orientation initiale.
6. Cliquer sur **(5,4)** : refus « destination hors de la zone atteignable » ; rien ne bouge.
7. Cliquer sur **P3**, agenouillée : sélectionnée, mais un clic sur une case vide est refusé, « posture non debout ».
8. Cliquer sur **P4**, puis sur des cases vertes lointaines jusqu'à ce que la zone disparaisse ; cliquer sur le bouton **Fin de tour** (ou **T**) : « Tour 2 — Phase du Joueur », P4 a récupéré 24 TU et peut remarcher.
9. Contact : cliquer sur **P6**, puis sur **(7,2)** : P6 vient se placer contre P5, sans refus. Cliquer sur **P5** : sa zone compte six cases, toutes plus au nord.
10. Vue : **Q** et **E** tournent la vue ; la rose des vents suit ; la molette zoome vers le pointeur ; le clic milieu glissé et les flèches déplacent la vue ; **Origine** recadre ; **F11** passe en plein écran. Après chaque changement, un clic sur une unité la sélectionne encore et un clic sur une case verte y fait marcher l'unité.
11. Bouton **DEBUG** : le panneau de débogage s'ouvre à droite, avec le panneau, le journal, la légende et les commandes ; il se referme de même. **F3** n'a aucun effet.
12. **Clic droit** : la sélection disparaît, les déplacements restent. **R** recrée la bataille de marche ; **6** montre l'indicateur de suspension ; **5**, **7** et **Échap** se comportent comme avant.

### Contrôle fumée de la bataille de marche

Après les 153 contrôles antérieurs, inchangés et dans le même ordre, le contrôle fumée rouvre la scène de bataille par la touche 5 du prototype, charge la bataille de marche par la touche 8 telle qu'un clavier AZERTY la transmet (« _ » à la position de la touche 8), puis vérifie, en comparant chaque fois la scène au résultat du moteur : la création du scénario, l'absence de barème dans les scénarios 5 à 7 ; la sélection et la zone de P2 ; les marches de P2 et de P1 décrites ci-dessus, leur trace, leurs coûts et le journal ; le clic droit ; le refus hors de la zone ; un clic glissé sans effet ; le survol ; le refus de P3 ; l'épuisement des TU de P4, la fin de phase, la récupération et une nouvelle marche ; la sélection de P6, sa marche au contact de P5 (ordre admis sans refus, position et face finales du moteur, contact exact calculé sur les emprises de la vue du Joueur), puis les zones de P6 et de P5 après le contact ; les touches R et Échap. Captures : `bataille-17-i2-…` et suivantes.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local, lors de la production du lot 1R. Clics, survol et touches simulés seulement ; aucun essai sur écran réel, ni avec une souris ou un clavier physiques, ni sous macOS ou Windows, par Claude Code. Le calcul d'une zone prend quelques centaines de millisecondes sur cette carte (mesuré en tests .NET) : un léger délai peut se voir après un clic.

### Contrôle fumée de la présentation

Depuis l'addendum correctif nº 2 du lot 1R, chaque clic du contrôle fumée de la scène de bataille vise un point rendu par la projection de la scène, dont la scène confirme qu'il désigne la case voulue ; si la silhouette d'une unité placée devant en couvre le centre, un autre point du losange ; si elle couvre tout le losange, comme H1 couvre (4,2) dans l'orientation initiale, la vue tourne d'abord d'un quart de tour, puis revient. Les descriptions et l'ordre des contrôles antérieurs sont inchangés. Après la bataille de marche, une dernière partie vérifie : la taille de base et l'étirement de la fenêtre, et le calcul de l'adaptation à l'écran sur trois écrans types ; le panneau de débogage masqué au chargement, ouvert et fermé par le bouton DEBUG, F3 restant sans effet, et le panneau et le journal tenus à jour ; l'indicateur de tour ; le bandeau (invite, identité, ressources et jauges, aussi pour une unité entamée) ; les filtres de souris ; un clic sur le bandeau, au-dessus d'une case de la zone, sans effet sur le plateau ; le recadrage par Origine ; le bouton de fin de tour, au même effet que T et que le moteur ; Q puis E et E, avec à chaque fois une sélection au point projeté d'une unité et une marche ; un glissé gauche hors de la carte, sans effet ; le zoom à la molette vers le pointeur, le pincement, le défilement à deux doigts, les flèches et le + du pavé ; les cinq boutons de vue du bandeau (rotations, zooms, plein écran), et leurs légendes courtes au survol, qui tiennent entre « Fin de tour » et le bloc Ressources ; la touche F11, qui demande la même bascule du plein écran que le bouton ; l'atténuation des volumes placés devant les unités connues et devant la case survolée ; le survol du centre de (4,2), qui vise la case de H1 sans l'atténuer, puis de la partie dégagée de (4,3), qui atténue H1 seule ; le survol d'une unité, effacé quand le pointeur passe sur le bandeau ou sur le bouton DEBUG ; la décision M2 : (4,2) visée seulement après un quart de tour ; sans sélection, après Q, un point de H1 qui vise P6, dessinée derrière elle, au survol comme au clic, qui la sélectionne, puis, après un second Q, un point de H1 qui vise H2, dessinée devant elle ; un clic sur H1 puis sur N1, par la moitié basse de son volume, au-dessus d'une case verte cachée derrière elles, P1 sélectionnée (survol et clic sur la case de l'unité, refus du moteur, aucune marche) ; un point de la dalle du corps H3 qui vise la case du corps ; l'indicateur de suspension de la variante 6 ; le retour au prototype. Captures : `bataille-42-presentation-…` et suivantes.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb (écran virtuel 1 280 × 900, rendu OpenGL 3 logiciel de Mesa), en local, lors de la production de l'addendum. Le lancement ordinaire, hors contrôle fumée, a aussi été essayé sous Xvfb, sans gestionnaire de fenêtres : sur un écran virtuel de 1 280 × 900 d'échelle 1, la fenêtre s'ouvre à 1 152 × 810, centrée, toile étirée. Clics, molette, gestes et touches simulés seulement. Ni écran réel, ni écran Retina, ni souris, pavé tactile ou clavier physiques, ni macOS, ni Windows n'ont été essayés par Claude Code : l'adaptation de la fenêtre à un écran réel, le sens du défilement à deux doigts et le plein écran restent à essayer. La conformité graphique à Kowlting relève du jugement du propriétaire.

## Prérequis

- **SDK .NET 10** (`global.json` du dépôt).
- **Godot 4.7.2 stable .NET**, la version épinglée par `Sdk="Godot.NET.Sdk/4.7.2"` dans `Bastion.Client.Godot.csproj` (T-002, version de référence provisoire). Il faut l'édition « .NET » de Godot, téléchargeable sur la page officielle de la version `4.7.2-stable`. Le contrôle fumée vérifie cette version au lancement. `project.godot` garde le format qu'écrit l'éditeur Godot, pour qu'une ouverture dans l'éditeur ne le modifie pas.
- **Accès à NuGet** (nuget.org) lors de la première compilation, pour les paquets Godot 4.7.2.

## Compilation

Le client **ne fait pas partie de `Bastion.slnx`** : `dotnet build` et `dotnet format` à la racine du dépôt ne le voient pas.

La CI le contrôle par des étapes dédiées, depuis le lot 1E :
- restauration ;
- compilation Release ;
- format ;
- installation de Godot 4.7.2 stable .NET, depuis la distribution officielle, vérifiée par son empreinte SHA-512 ;
- compilation Debug ;
- contrôle fumée en mode headless, limité à 300 s.

Tout code de sortie non nul fait échouer la CI. La CI n'exécute pas le client avec un affichage et ne l'exporte pas.

**Avant tout lancement**, depuis la racine du dépôt, compiler le client en **Debug**. C'est la compilation que Godot charge quand il lance le projet depuis son dossier ; une compilation Release seule ne suffit pas.

```bash
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
```

Compilation Release, demandée par le mandat comme contrôle :

```bash
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --configuration Release
```

## Ouverture et lancement

### Linux (vérifié en mode headless, en local et dans la CI GitHub Actions sous ubuntu-24.04, et sous affichage virtuel Xvfb en local ; pas sur un écran réel)

Dans les commandes ci-dessous, `GODOT` désigne le binaire `Godot_v4.7.2-stable_mono_linux.x86_64` de l'archive officielle, qui doit rester à côté de son dossier `GodotSharp/`.

Importer le projet (facultatif : le lancement fonctionne aussi sans import préalable) :

```bash
"$GODOT" --headless --path src/Bastion.Client.Godot --import
```

Lancer la scène dans une fenêtre :

```bash
"$GODOT" --path src/Bastion.Client.Godot
```

Ouvrir le projet dans l'éditeur Godot :

```bash
"$GODOT" --editor --path src/Bastion.Client.Godot
```

### macOS (essais manuels déclarés par le propriétaire : six le 23 novembre 2026, sept le 25 novembre 2026 ; non reproduits de façon indépendante)

#### Essais déclarés le 23 novembre 2026, sur le prototype du lot 1D

Le 23 novembre 2026, le propriétaire a déclaré conformes six essais manuels du prototype sous macOS. C'est un retour d'utilisateur, et non une reproduction indépendante : ni la version de macOS, ni les commandes exactes employées ne sont connues ici. Les essais déclarés conformes sont les suivants :

1. grille 5 × 5 ;
2. case (3,2) barrée ;
3. état initial ;
4. déplacement vers (2,4) ;
5. refus d'une destination inaccessible ;
6. touche R.

Ces essais portent sur le prototype du lot 1D, avant l'ajout des scénarios 2 et 3 par le lot 1F et du scénario 4 par le lot 1G. Ils ne couvrent ni ces trois scénarios, ni les touches 1 à 4 et T.

#### Essais déclarés le 25 novembre 2026, sur le prototype du lot 1G

Le 25 novembre 2026, après les essais du lot 1G sous macOS, le propriétaire a transmis directement dans la conversation Bastion le compte rendu suivant. Il est reproduit à l'annexe A de `docs/reviews/LOT-1H-CLOTURE-MEC-0004.md`.

| Essai | Résultat déclaré |
|---|---|
| Charger le scénario 4 | Satisfaisant |
| Terminer le premier tour | Satisfaisant |
| Terminer le deuxième tour | Satisfaisant |
| Déplacer puis terminer le tour | Satisfaisant |
| Réinitialiser | Satisfaisant |
| Vérifier les anciens scénarios | Satisfaisant |
| Vérifier la fenêtre | Satisfaisant |

D'après ce compte rendu, les essais portaient notamment sur :
- l'état initial du scénario 4 : tour 1, 12 TU, 35 d'énergie ;
- la première fin de tour : tour 2, 60 TU, 55 d'énergie ;
- la deuxième fin de tour : tour 3, 60 TU, 75 d'énergie ;
- la conservation de la position, de l'orientation et du chemin après un déplacement et une fin de tour ;
- la réinitialisation avec R et 4 ;
- l'absence d'effet de T dans les scénarios 1 à 3 ;
- la lisibilité de la fenêtre de 800 × 720 pixels.

Ces sept résultats sont des déclarations du propriétaire, sans reproduction indépendante. Ils sont distincts des six essais du 23 novembre 2026. Le compte rendu n'établit ni la version de macOS, ni le commit essayé, ni les modalités d'affichage, ni les périphériques utilisés.

#### Chemin et commandes

Le chemin et les commandes ci-dessous n'ont pas été vérifiés de façon indépendante sous macOS. Avec l'application officielle `Godot_mono.app` 4.7.2 placée dans `/Applications` :

```bash
GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
```

Les commandes de compilation et de lancement sont ensuite les mêmes que sous Linux. On peut aussi ouvrir l'application Godot et importer le fichier `src/Bastion.Client.Godot/project.godot`.

## Contrôle fumée

Le contrôle fumée envoie des clics et des touches à la scène, par le même code que les entrées du joueur. Il compare ensuite l'état de la scène et le texte de son panneau aux résultats du moteur et aux valeurs des mandats. Le dessin de la grille n'est pas contrôlé automatiquement : seules les captures le montrent.

Il parcourt dans l'ordre :
1. le scénario 1 :
   - les contrôles du lot 1D, inchangés ;
   - puis un ordre dont le panneau affiche le chemin ;
2. le scénario 2, chargé par la touche 2 donnée par son seul libellé :
   - le chemin affiché est effacé au chargement ;
   - le moteur refuse le pas direct vers l'est, à cause du mur ;
   - (2,4) reste atteignable par un autre chemin ;
   - le clic sur (2,4) donne le résultat d'`ExecuteOrder`, et le panneau affiche le chemin choisi ;
   - un clic refusé ne modifie pas ce chemin ;
   - un second ordre, au chemin différent, le remplace ;
   - la touche R restaure l'état initial et efface le chemin ;
3. le scénario 3, chargé par la touche 3 telle qu'un clavier AZERTY la transmet (« " » à la position de la touche 3) :
   - un clic sur (2,4) donne 14 TU et 7 d'énergie ;
   - un clic suivant sur (3,4) donne 6 TU et 3 d'énergie ;
   - ces valeurs sont comparées à celles du mandat et au résultat d'`ExecuteOrder`, et le chemin affiché à celui du moteur ;
   - la touche R est vérifiée aussi ;
   - la touche 1 du pavé numérique et la barre d'espace restent sans effet ;
4. le retour au scénario 1 par la touche 1, transmise comme par un clavier AZERTY (« & »), depuis un état déplacé et un chemin affiché ;
5. la touche T dans les scénarios 1 à 3, après un déplacement : aucun effet (lot 1G, T10) ;
6. le scénario 4 (lot 1G), chargé par la touche 4 telle qu'un clavier AZERTY la transmet (« ' » à la position de la touche 4) :
   - état initial : (1,4), N, 12 TU, 35 d'énergie, tour 1 (T12) ;
   - deux fins de tour : tour 2 avec 60 TU et 55 d'énergie, puis tour 3 avec 60 TU et 75 d'énergie (T01, T02) ;
   - un déplacement, puis une fin de tour : position, orientation et chemin conservés, dernier résultat actualisé (T05, T16) ;
   - les touches R et 4 : réinitialisation complète (T11) ;
   - chaque fin de tour est comparée au résultat du moteur de tours, et les valeurs de MEC-0004 sont vérifiées en constantes ;
7. le retour au scénario 1, où aucun tour n'est affiché.

Les chemins attendus viennent du moteur, ou valent « aucun ». Le contrôle ne les relit jamais dans la scène.

Sans affichage, après la compilation Debug :

```bash
timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test
echo $?
```

Codes de sortie :
- **0** : tous les contrôles réussissent ;
- **1** : au moins un contrôle échoue ;
- **2** : une exception est survenue ;
- **124** (code de `timeout`) : Godot n'a pas quitté dans le délai. Ce n'est pas un contrôle en échec. Soit la scène n'a pas démarré le contrôle (par exemple parce que le projet n'est pas compilé en Debug), soit le contrôle s'est bloqué, soit il s'est terminé sans que Godot quitte. Godot ne quitterait alors jamais de lui-même ; d'où la limite de temps.

Sous macOS, `timeout` n'existe pas par défaut ; `gtimeout`, du paquet `coreutils` de Homebrew, joue le même rôle (non vérifié).

Avec un affichage, l'option `--capture=<dossier existant>` enregistre une image de la fenêtre après chaque étape. En mode headless, elle est comptée comme un échec, faute de rendu. Sous Linux sans écran, on peut passer par Xvfb :

```bash
timeout 300 xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" --path src/Bastion.Client.Godot -- --smoke-test --capture=/tmp/captures
```

L'écran virtuel doit mesurer au moins 1 280 × 900 pixels, la taille de base de la fenêtre depuis l'addendum correctif nº 2 du lot 1R.

## Limites

**Essais non effectués pour les lots 1F et 1G**, au moment de leur réalisation :
- **macOS :** à la réalisation des lots, aucun essai des scénarios 2 à 4 ni des touches 1 à 4 et T ; les six essais déclarés par le propriétaire le 23 novembre 2026 portent sur le prototype du lot 1D. Depuis, le 25 novembre 2026, le propriétaire a déclaré satisfaisants sept essais du prototype du lot 1G sous macOS (section macOS ci-dessus), sans reproduction indépendante.
- **Écran réel :** aucun essai par Claude Code ni par la CI, sous aucun système (Linux, macOS ou Windows). Trois sources distinctes, à ne pas confondre :
  - **CI GitHub Actions :** tests automatisés, dont le contrôle fumée en mode headless, sans affichage ni capture d'écran ;
  - **vérifications locales sous Xvfb :** captures automatiques sous affichage virtuel, qui permettent d'examiner le rendu ;
  - **macOS :** sept essais manuels déclarés satisfaisants par le propriétaire le 25 novembre 2026, sans reproduction indépendante ni précision sur les modalités matérielles.
- **Clavier et souris physiques :** aucun essai par Claude Code ni par la CI. Les entrées sont simulées par le contrôle fumée et, lors de la relecture, par des événements X11 sous Xvfb. Les essais manuels déclarés par le propriétaire sous macOS ne précisent pas les périphériques utilisés.

**Ce qui est vérifié, et ses limites :**

- **Linux x86_64 :**
  - vérifié en mode headless, en local et dans la CI ;
  - vérifié sous Xvfb en local, avec le rendu logiciel OpenGL 3 de Mesa ;
  - jamais essayé sur un écran réel ni avec une souris physique.
- **Scénarios 2 et 3 (lot 1F) :**
  - vérifiés en local, par le contrôle fumée en mode headless et par des captures sous Xvfb ;
  - pas encore dans la CI au moment du lot 1F ;
  - validation manuelle : aucune au moment du lot 1F. Le 25 novembre 2026, l'essai « Vérifier les anciens scénarios » du propriétaire sous macOS est déclaré satisfaisant, sans reproduction indépendante ; le compte rendu cite l'absence d'effet de la touche T dans les scénarios 1 à 3, sans détailler les autres points vérifiés. Aucune sur un autre système.
- **Scénario 4 (lot 1G) :**
  - vérifié en local, par le contrôle fumée en mode headless et par des captures sous Xvfb ;
  - pas encore dans la CI au moment du lot 1G ;
  - validation manuelle : cinq des sept essais déclarés satisfaisants par le propriétaire sous macOS le 25 novembre 2026 portent sur ce scénario (chargement, deux fins de tour, déplacement puis fin de tour, réinitialisation ; section macOS), sans reproduction indépendante. Aucune sur un autre système.
- **Touches 1 à 4 et T :**
  - vérifiées par des événements simulés : la touche 2 par son seul libellé ; les touches 3, 1 et 4 comme un clavier AZERTY les transmet (libellé « " », « & » ou « ' », position de la touche) ;
  - aussi par de vrais événements X11 sous Xvfb, avec une disposition AZERTY imitée : les touches 1 à 3 et R lors de la relecture du lot 1F, les touches 4, T, R et 1 lors de celle du lot 1G (résultat inspecté sur des captures) ;
  - jamais avec un clavier physique par Claude Code ni par la CI. Les essais déclarés par le propriétaire sous macOS le 25 novembre 2026 citent les touches R, 4 et T, sans préciser le clavier ni sa disposition.
- **macOS :** six essais manuels déclarés conformes par le propriétaire le 23 novembre 2026, sur le prototype du lot 1D, et sept essais déclarés satisfaisants le 25 novembre 2026, sur le prototype du lot 1G (scénario 4, anciens scénarios et fenêtre). Ce sont des retours d'utilisateur, non reproduits de façon indépendante ; le compte rendu du 25 novembre n'établit ni le commit essayé, ni les modalités d'affichage, ni les périphériques. Le contrôle fumée en ligne de commande et `gtimeout` n'y sont pas vérifiés.
- **Windows :** aucun essai.
- **CI :** compilation, format et contrôle fumée en mode headless seulement ; ni affichage, ni export.
- **Export :** aucun export de jeu n'est testé.
