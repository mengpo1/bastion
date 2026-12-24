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
| **9** (dans la scène de bataille, depuis le lot 1S) | charge la bataille à unités cachées (section « Bataille à unités cachées ») |
| **A** (dans la scène de bataille, depuis le LOT-1W) | charge le scénario de combat de T1 (section « Scénario de combat ») ; les chiffres étant tous pris, c'est une lettre, reconnue par son libellé |
| **clic gauche** sur une unité du Joueur | la sélectionne, si le moteur l'accepte ; sinon, le refus du moteur s'affiche et la sélection ne change pas |
| **clic gauche** sur une case verte (depuis le lot 1R) | ordre de marche de l'unité sélectionnée, dans la bataille de marche (section suivante) |
| **clic droit** (depuis le lot 1R) | désélectionne ; ne défait jamais un déplacement |
| bouton **Terrain** du bandeau (bascule), ou **Alt** maintenue (**Option** sur Mac) (depuis l'accessibilité des cases masquées, lot 1S) | ciblage du terrain : le survol et le clic visent la case du sol sous le pointeur, devant les silhouettes (section « Ciblage du terrain ») |
| **T** | termine la phase du Joueur : le moteur traite les phases Hostile et Neutre, puis ouvre le tour suivant ou suspend la bataille |
| **R** | recrée le scénario courant (commande de débogage, pas une règle de gameplay) |
| **Échap** | revient au prototype, sur son scénario 1 dans son état initial |

Comme pour les touches 1 à 4, les touches 5 à 9 sont reconnues par leur position sur un clavier AZERTY (« ( », « - », « è », « _ » et « ç » sans la touche Maj). Depuis le lot 1R, le clic gauche agit **au relâchement** du bouton, et seulement si le bouton a été enfoncé sur la même case (convention de Kowlting) ; un glisser d'une case à une autre ne fait rien.

Dans les scénarios 5, 6 et 7, qui n'ont pas de barème de marche, un clic sur une case vide garde son effet de la tranche I1 (« aucune sélection ») ; le panneau indique, pour l'unité sélectionnée, que la marche est indisponible dans ce scénario.

### Données

Carte de 8 × 6 cases de 1 500 mm : case infranchissable en (3,1), mur standard sur l'arête est de (2,0). Emprises en largeur × profondeur × hauteur (Q1.6). Toutes les unités ont 60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées (profil de test Q4.6). Relations entre camps : libellé « non décidée » pour chaque paire, sans effet (QO-14).

| Unité | Camp | État | Posture | Case | Orientation | Emprise (mm) | TU, énergie | Connue du Joueur |
|---|---|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (1,4) | N | 600 × 600 × 1 800 | 30, 50 | propre |
| P2 | Joueur | apte | debout | (2,4) | NE | 600 × 600 × 1 800 | 60, 100 | propre |
| P3 | Joueur | apte | agenouillée | (3,5) | E | 600 × 600 × 1 200 | 0, 0 | propre |
| P4 | Joueur | inapte | couchée | (1,2) | E | 600 × 1 800 × 500 | 10, 10 | propre |
| P5 | Joueur | morte | couchée | (2,3) | NE | 600 × 1 800 × 500 | 0, 0 | propre |
| H1 | Hostile | apte | debout | (5,1) | S | 600 × 600 × 1 800 | 60, 100 | déclarée |
| H2 | Hostile | apte | debout | (6,1) | S | 600 × 600 × 1 800 | 60, 100 | **cachée** |
| H3 | Hostile | apte | debout | (5,4) | N | 2 400 × 600 × 1 800, dépasse sa case | 60, 100 | déclarée |
| H4 | Hostile | inconsciente | couchée | (6,3) | N | 600 × 1 800 × 500 | 0, 0 | déclarée |
| H5 | Hostile | apte | debout | (4,0) | N | 1 500 × 600 × 1 800 | 60, 100 | déclarée |
| N1 | Neutre | apte | debout | (7,5) | W | 600 × 600 × 1 800 | 60, 100 | déclarée |
| N2 | Neutre | morte | couchée | (1,1) | SE | 600 × 1 800 × 500 | 0, 0 | déclarée |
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
- **Palette** (depuis le lot 1R, dans la continuité de Kowlting) : fond sombre, sol gris bleuté, cases infranchissables et murs rouge brique, Joueur jaune, Hostile cramoisi, Neutre bleu azur ; corps gris (Joueur), sarcelle sombre (Hostile) ou bleu sombre (Neutre). L'unité sélectionnée est repérée par un carré jaune pur sur sa case ; la case survolée, par un contour jaune clair (depuis le correctif ergonomique du lot 1S, voir « Curseur tactique et stabilité du ciblage »). Au lot 1Q, le Joueur était bleu, Hostile rouge, Neutre jaune, la sélection encadrée en vert.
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
- **volumes** tirés des millimètres du moteur : cases infranchissables en cubes de brique, murs en prismes minces le long de l'arête, à l'épaisseur du moteur ; unités en prismes de leur emprise réelle orientée et de leur hauteur réelle (jambes, torse, tête crème ; un nez sombre indique la face) ; une agenouillée est plus basse, une couchée est une dalle ; une inapte a une couleur ternie ; un corps est une dalle basse dans la couleur de corps de son camp (depuis le LOT-1T v1.1, un corps est peint et ciblé à son volume, et ses trois états se distinguent : section « Corps et bandeau d'événements (LOT-1T v1.1) »). Joueur jaune, Hostile cramoisi, Neutre bleu azur ;
- **repères** : boîte filaire jaune pur autour de l'unité sélectionnée, boîte filaire jaune clair d'une case de haut sur la case survolée (depuis le correctif ergonomique du lot 1S : voile, contour, coordonnées, et boîte qui entoure l'unité visée ; voir « Curseur tactique et stabilité du ciblage ») ; identifiant court (P1, H2…) au-dessus de chaque unité ; au survol d'une unité, une étiquette donne son identifiant, son camp, son état et sa posture ; les cubes et murs placés devant la case survolée ou devant une unité connue, corps compris, deviennent transparents, comme les unités Hostiles ou Neutres placées devant la case survolée ou l'unité sélectionnée ; les soldats du Joueur restent opaques ; une rose des vents, en bas à gauche, montre le Nord ;
- **interface** : dernier résultat en haut à gauche ; « Tour N — Phase du Joueur » en haut à droite (en cramoisi, avec le message de suspension, quand la bataille est suspendue) et le bouton **DEBUG** ; en bas, un bandeau : identité de l'unité sélectionnée à gauche (identifiant et camp, état, posture), bouton de fin de tour et commandes de vue au centre, ressources à droite (TU et énergie, jauges et nombres). Sans sélection, une invite remplace ces informations ;
- **débogage** : masqué par défaut, le panneau de débogage (bouton **DEBUG**, seul à l'ouvrir et à le fermer) montre sans changement le panneau et le journal du lot 1R, la légende des couleurs et des marques, et les commandes ; les étiquettes des unités y ajoutent les marques d'état et de posture (A, I, Z, M ; D, G, C).

**Clic sur le plateau** (décision M2 du propriétaire, option B, règle à trois niveaux, validée par le propriétaire le 5 décembre 2026, mandat LOT-1S §1, pour les modes actuels de sélection et de déplacement, sans préjuger des futures modalités de ciblage, de combat ou d'interaction) : si le pointeur est sur la silhouette d'un soldat du Joueur ni mort ni inconscient, comme avant la décision, le clic vise la case de celui qui est dessiné le plus devant, même à travers une autre unité dessinée devant lui (d'un autre camp, ou un corps) ; sinon, s'il est sur la silhouette de toute autre unité, quels que soient son camp et son état, corps compris, la case de celle qui est dessinée le plus devant ; sinon, la case du sol sous le pointeur. Sur la silhouette d'un corps, le clic vise donc la case du corps (depuis le LOT-1T v1.1, cette silhouette est le volume entier du corps, et non plus une dalle de 120 mm). Un clic sur une unité Hostile ou Neutre qui n'est pas un corps reçoit la réponse du moteur pour sa case (un refus), jamais une marche vers une case cachée derrière elle ; le survol désigne la même case que le clic. Une case que des silhouettes couvrent entièrement se vise en tournant la vue (Q / E), ou en mode terrain (bouton **Terrain** ou Alt maintenue, section « Ciblage du terrain ») : ainsi (4,2), derrière H1 dans l'orientation initiale.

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
| bouton **Terrain**, ou **Alt** maintenue (**Option** sur Mac) | ciblage du terrain : vise la case du sol sous le pointeur, même masquée par une unité (section « Ciblage du terrain ») |
| **R**, **5**, **6**, **7**, **9**, **Échap** | comme dans la scène de bataille |

Le « - » de la rangée des chiffres reste la touche 6 d'un clavier AZERTY : il ne zoome pas. Le survol ne fait que dessiner le curseur (voile, contour, boîte, coordonnées) et l'étiquette, et rendre transparents les volumes et les unités Hostiles ou Neutres placés devant la case survolée ; en mode terrain, les soldats du Joueur placés devant elle le deviennent aussi (section « Ciblage du terrain »). Sur un portable Mac sans touche Origine ni pavé numérique : Origine s'obtient par Fn+← ; le zoom au clavier demande un pavé numérique, sinon le pincement, la molette ou les boutons loupe (non vérifié sur Mac). Une case verte qui porte un corps reçoit un ordre de marche : le soldat peut s'arrêter sur un corps. Un clic sur le bandeau n'atteint jamais le plateau.

### Données

Carte de 8 × 6 cases de 1 500 mm : cases infranchissables en (3,3) et (3,4), mur standard sur l'arête est de (2,5). Barème initial de MEC-0003 : 4 TU et 2 d'énergie par pas orthogonal sur terrain normal, 6 TU et 3 d'énergie par pas diagonal. Toutes les unités non-Joueur sont déclarées connues du Joueur : la garde d'incrément de la tranche I2 refusait un scénario de marche qui garderait une unité cachée. Depuis le lot 1S (tranche I3), cette garde est supprimée par le moteur ; les données de la bataille de marche sont inchangées. Profil de test Q4.6 (60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées), sauf P4. Relations : « non décidée ».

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
| H3 | Hostile | morte | couchée | (1,3) | E | 600 × 1 800 × 500 | corps traversable |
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

## Bataille à unités cachées (MEC-0006, tranche I3 — lot 1S)

**Scénario technique de validation : perception physique seule, sans vision** (annoncé au chargement et par R, et rappelé en haut à droite du plateau ; correctif ergonomique du lot 1S). Un soldat n'y voit pas : les unités de ce scénario n'ont pas de profil, et les scénarios techniques d'I3 restent sans perception visuelle (MEC-0007, M7-C01). Un adversaire placé devant lui reste caché tant qu'un blocage, une rencontre ou un contact ne le fait pas connaître. Depuis le lot 1T, le contact est une source à part entière (MEC-0007, M7-C07) : une unité qu'un soldat conscient touche est connue, au repos comme après un pas, dès la création, et cesse de l'être quand plus aucun soldat ne la touche. Le client ne simule aucune de ces règles.

Depuis le lot 1S, la **touche 9** de la scène de bataille charge une bataille où le Joueur fait marcher ses soldats parmi des unités qu'il ne connaît pas : tranche I3 de MEC-0006, perception physique (M6-C12 à M6-C16), et, depuis le lot 1T, contact au repos (M7-C07, M7-C09). Le moteur révèle une unité cachée qui bloque un pas (obstruction, première portion bloquée) ou qu'un soldat touche pendant un pas (rencontre) ; il fait connaître par contact toute unité qu'un soldat conscient touche, au repos comme en marche, dès la création : **H2, que P3 touche, est connue par contact dès le chargement** (M7-C07 remplace le mécanisme provisoire de R5 / 1P-Q10, selon lequel un contact au seul instant initial ne révélait rien) ; le moteur retire une unité de la vue du Joueur quand plus rien ne la justifie (S12). La scène n'en calcule rien : elle ne lit que `ViewOf(Side.Player)` et le compte rendu public de chaque ordre (`WalkResult.Steps`).

### Ouvrir la bataille à unités cachées

Lancer le prototype (section « Ouverture et lancement »), appuyer sur **5** pour ouvrir la scène de bataille, puis sur **9** (« ç » d'un clavier AZERTY, reconnu par sa position). **R** recrée la bataille dans son état de départ. Les scénarios des touches 5 à 8 sont inchangés ; seule leur étiquette de survol change : une unité non-Joueur y gagne la ligne « Source » décrite ci-dessous (dans la touche 8, H3 affiche « Source : déclarée, contact » quand une unité du Joueur la touche). La relecture décrite ci-dessous n'existe que dans la touche 9.

### Présentation

- **Relecture pas à pas** (R2) : après un ordre qui exécute au moins un pas, accepté ou refusé, le plateau rejoue les pas l'un après l'autre, **0,25 s par pas** : position et face du marcheur après le pas, vue du Joueur après le pas, trace rose jusqu'au pas, ressources du bandeau après le pas. Une unité rencontrée pendant un pas est dessinée pendant ce pas, avec la source « rencontre » ; si rien ne la maintient ensuite, elle disparaît au pas suivant. Une unité révélée par blocage apparaît au pas refusé. La portion où l'unité est rencontrée ou révélée est marquée au sol en blanc : un anneau sur la case du marcheur pour une rotation ; un trait du départ vers la case du passage pour la première translation d'un pas diagonal, de la case du passage vers l'arrivée pour la seconde, du départ vers l'arrivée pour un pas orthogonal. La zone atteignable n'est pas dessinée pendant la relecture. Aucune durée de visibilité n'est ajoutée au-delà du pas rejoué ; aucune marque ne reste à l'emplacement d'une unité disparue (S12).
- **Durée** : 0,25 s par pas. Le mandat ne fixe aucune durée : il permet une restitution pas à pas et interdit d'inventer une durée de visibilité supplémentaire (§6). L'ordre de grandeur, 0,2 à 0,3 s par pas, est une décision technique du coordinateur (brief du producteur du client) ; 0,25 s en est le milieu. Kowlting tourne une unité en 0,20 s (`DUREE_TRANSITION_ORIENTATION`) ; un pas de Bastion peut joindre une rotation et une translation, d'où un peu plus. Un ordre de cinq pas se rejoue en 1,25 s environ, et chaque pas reste assez longtemps à l'écran (une quinzaine d'images à 60 images par seconde) pour qu'on voie l'unité rencontrée. La durée se mesure à l'horloge, à partir de la première image du pas ; une image lente ne fait jamais sauter un pas.
- **Fin de la relecture** : un clic (gauche, droit ou du milieu, sur le plateau comme sur un bouton) ou une touche, touches de vue comprises, la termine aussitôt (sauf Alt, ou Option, qui ne fait que tenir le ciblage du terrain) ; l'état final s'affiche. Depuis le LOT-1W-T1b (`MEC-0008`, M8-C23), la commande de la touche s'exécute ensuite, une seule fois ; **Échap** fait exception : elle termine seulement la relecture, et un nouvel appui agit comme d'habitude ; le clic n'est pas exécuté, et le bandeau d'événements le dit en nommant la commande du bouton visé ; la répétition d'une touche maintenue est ignorée. Aucune commande n'atteint donc le moteur pendant la relecture. La molette, les gestes et le survol, qui ne changent que la vue, restent actifs.
- **Message et journal** : pendant la relecture, le message du haut annonce « Ordre de marche de P1 vers (6,1) : relecture pas à pas. » ; le compte rendu du moteur, qui nomme les événements de tous les pas, ne s'affiche et n'entre au journal qu'à la fin de la relecture, pour ne rien annoncer d'un pas avant qu'il soit montré. Il en va de même du panneau de débogage : « Dernier résultat » y reprend l'annonce, « Chemin exécuté » ne liste que les pas déjà rejoués, suivis de « (relecture en cours) », l'unité sélectionnée y est décrite après le pas montré, et la zone y est annoncée pour la fin de la relecture ; les valeurs finales reviennent à la fin de la relecture, naturelle ou forcée.
- **Bandeau d'événements**, au-dessus du bandeau d'unité (depuis le LOT-1T v1.1, dans une bande de commandes réservée, hors du plateau, repliable et dépliable, avec le journal du Joueur : section « Corps et bandeau d'événements (LOT-1T v1.1) ») : pendant la relecture, « Relecture de l'ordre de P1 : pas 3 sur 5 », le message du moteur pour ce pas et « Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande. » ; après la relecture, si un pas est refusé, « Déplacement interrompu au pas n : motif », les ressources restantes de l'unité et les événements de connaissance de chaque pas ; sinon « Événements de l'ordre de P1 : » et ces événements ; rien si l'ordre s'achève sans événement. Les phrases sont celles du moteur. Le bandeau reste jusqu'à l'action suivante (clic, clic droit, fin de tour, R, changement de scénario).
- **Sources** : une unité révélée se dessine comme une unité connue de son camp ; l'étiquette de survol ajoute une ligne « Source : déclarée », « blocage », « contact » ou « rencontre » (plusieurs sont jointes par une virgule), dans toutes les batailles, touches 5 à 8 comprises. Rien pour une unité du Joueur.
- **Non-fuite** : une unité cachée n'est ni dessinée, ni pointable, ni nommée nulle part (message, bandeaux, étiquettes, infobulles, panneau et journal de débogage). Le survol et le clic à son emplacement visent la case du sol, qui répond comme une case vide, curseur compris (voile, contour, boîte d'une case, coordonnées, sans étiquette ni atténuation) ; le moteur répond pour elle comme pour une unité inexistante. Le panneau de débogage montre la même vue du Joueur, sauf si l'on y consulte la vue d'un autre camp (sélecteur ajouté au lot 1T, M7-C10) : cet outil de débogage nomme alors les unités que ce camp connaît, cachées au Joueur comprises. La règle à trois niveaux du clic et du survol est celle de la tranche I2 ; une unité révélée non-Joueur y est au niveau 1, comme toute unité non-Joueur.

### Données

Copie de `HiddenBattle()` (`tests/Bastion.Simulation.Tests/Battle/BattleHiddenDevelopmentTests.cs`), donnée de test au sens d'A-10.4, dans `BattleScenarios.cs` : carte, unités, ressources, déclaration et barème identiques ; seuls les libellés de relations diffèrent (« non décidée » ici, comme pour les touches 5 à 8, au lieu des libellés des tests ; sans effet ni affichage). Carte de 10 × 8 cases de 1 500 mm ; cases infranchissables de (2,0) à (5,0) et de (2,2) à (5,2), qui forment un couloir sur la ligne 1 ; aucun mur. Barème initial de MEC-0003. Profil de test Q4.6 (60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées), sauf P2 (24 TU maximales, 24 récupérées). Seule H4 est déclarée au Joueur.

**Emplacement des unités cachées** — le jeu ne l'affiche pas ; il est donné ici pour la validation manuelle :

| Unité | Camp | État | Posture | Case | Face | Emprise (mm) | Rôle dans l'essai |
|---|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (1,1) | E | 600 × 600 × 1 800 | traverser le couloir, où H1 attend |
| P2 | Joueur | apte | debout | (0,4) | E | 600 × 600 × 1 800 | 24 TU ; traverser le corps N2 ; pas diagonal vers (1,3) |
| P3 | Joueur | apte | debout | (7,5) | S | 600 × 600 × 1 800 | au contact de H2 dès le départ : la fait connaître par contact |
| P4 | Joueur | apte | debout | (5,3) | E | 600 × 600 × 1 800 | longer H2 ; contact frontal |
| P5 | Joueur | apte | agenouillé | (0,2) | N | 600 × 600 × 1 200 | ordre refusé (posture non debout), voisin de H3 |
| H1 | Hostile | apte | debout | **(4,1)**, cachée | W | 600 × 600 × 1 800 | garde du couloir : révélée par blocage |
| H2 | Hostile | apte | debout | **(7,4)**, connue par contact au départ | E | 2 400 × 600 × 1 800 | contre P3, qui la fait connaître ; longée par P4 ; rencontrée par P4 une fois P3 écartée |
| H3 | Hostile | apte | debout | **(0,3)**, cachée | S | 600 × 600 × 1 800 | bloque la première branche du pas NE de P2 |
| H4 | Hostile | apte | debout | (3,5), déclarée | E | 2 400 × 600 × 1 800 | seule unité non-Joueur connue au départ |
| N1 | Neutre | inapte | debout | **(1,3)**, cachée | S | 600 × 600 × 1 800 | bloque la seconde branche du pas NE de P2 |
| N2 | Neutre | morte | couchée | **(2,4)**, cachée | N | 600 × 1 800 × 500 | corps traversable, rencontré par P2 |

### Validation manuelle proposée (mandat LOT-1S, §17)

Chaque essai part de l'état initial (**R**). Les attendus viennent du moteur ; le contrôle fumée les vérifie. Les ressources se lisent dans le bandeau, à droite. Pour suivre une relecture à loisir, le panneau de débogage n'est pas nécessaire : le bandeau d'événements nomme le pas montré. **Avant chaque clic, attendre la fin de la relecture** : le bandeau d'événements n'affiche plus « Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande. ». Un clic pendant la relecture ne fait que la terminer ; à l'essai 6, un clic trop rapide sur P3 ne la sélectionnerait pas, et le clic suivant donnerait un ordre à P4. Après **Q**, revenir par **E** : **R** garde l'orientation de la vue.
1. **Unités inconnues** : lancer le prototype, appuyer sur **5**, puis **9**. Seules P1 à P5, H4 (déclarée) et H2 (en (7,4), au contact de P3) sont dessinées ; survoler H2 : « H2 — Hostile », « consciente apte, debout », « Source : contact ». Survoler et cliquer en (4,1), où se tient H1 : la case du sol est visée, « Aucune unité connue en (4,1) : aucune sélection. ».
2. **Bloqueur et interruption** : cliquer sur **P1**, puis sur **(6,1)**, au bout du couloir. La relecture montre P1 en (2,1), puis (3,1) ; au pas 3, H1 apparaît en (4,1), un trait blanc entre (3,1) et (4,1). Le bandeau affiche « Déplacement interrompu au pas 3 : Pas E refusé : le volume de l'unité chevaucherait un obstacle pendant le pas. »
3. **Ressources** : le bandeau d'événements et le bandeau d'unité donnent 52 / 60 TU et 96 / 100 d'énergie ; le pas refusé n'a rien coûté. Survoler H1 : « Source : blocage ». La case (4,1) n'est plus verte.
4. **Maintien, puis disparition** : cliquer sur **P4**, puis **T** : tour 2, H1 reste dessinée. Cliquer sur **P1**, puis sur **(2,1)** : demi-tour et pas W ; H1 disparaît, sans marque à sa place (« Pas 1 : H1 n'est plus visible. »).
5. **Corps traversable** (**R**) : cliquer sur **P2**, puis sur **(4,4)** : N2, un corps neutre, apparaît pendant le pas 2 (P2 passe sur lui), puis disparaît au pas 3. Variante (**R**) : **P2**, puis **Q** (la case (2,4) est entièrement cachée par H4 dans l'orientation initiale), puis **(2,4)** : P2 s'arrête sur le corps, qui reste dessiné, de source contact, y compris après **T** ; un clic sur **(4,4)** le fait disparaître. **E** rend l'orientation initiale.
6. **Unité longée et maintenue** (**R**) : **P4**, puis **(9,3)** : P4 longe H2, qui reste dessinée à chaque pas, maintenue par le contact de P3, sans rencontre ni événement (« P4 : Destination (9,3) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. ») ; **P3**, puis **(7,6)** : H2 disparaît (« Pas 1 : H2 n'est plus visible. »). **Rencontre longée** (**R**) : **P3**, puis **(7,6)** (H2 disparaît) ; **P4**, puis **(9,3)** : H2 apparaît au pas 2 (« Pas 2 : H2 rencontrée (translation). »), puis disparaît au pas 3, faute de soldat à son contact (« Pas 3 : H2 n'est plus visible. »). **Contact frontal** (**R**) : **P3**, puis **(7,6)** ; **P4**, **(7,2)**, puis **(7,3)** : H2 apparaît à l'arrivée et reste dessinée, au contact de P4.
7. **Diagonale** (**R**) : **P2**, puis **Q** (la case (1,3) est entièrement couverte dans l'orientation initiale), puis **(1,3)** : pas refusé, H3 révélée par la première branche, N1 non ; le même ordre révèle ensuite N1 par la seconde branche. **E** rend l'orientation initiale.
8. **Ordres refusés** (**R**) : **P2**, puis **(9,4)** : « destination hors de la zone atteignable » ; **P5**, puis **(0,1)** : « posture non debout ». Rien n'est rejoué ni révélé. **Contact au départ** (**R**) : H2 est dessinée, « Source : contact » ; **P3**, puis **(7,6)** : aucune rencontre ; H2, que plus aucun soldat ne touche, disparaît, sans marque (« P3 : Destination (7,6) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 n'est plus visible. ») ; survoler (7,4) : la case du sol, sans étiquette.
9. **Ergonomie isométrique** : hors relecture, **Q** / **E**, la molette, le clic milieu glissé, **Origine** et **F11** ; pendant une relecture, la molette et le survol restent actifs, un clic la termine sans être exécuté, et une touche la termine puis exécute sa commande, Q, E et F11 compris, sauf **Échap**, qui la termine seulement ; le bouton **DEBUG** montre le panneau, qui ne nomme aucune unité cachée.

### Commandes de lancement

**Exécutées sous Linux par Claude Code** (lot 1S, depuis la racine du dépôt ; `GODOT` comme à la section « Ouverture et lancement ») :

```bash
dotnet restore src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --no-restore --configuration Release
dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes --no-restore
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --no-restore
timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test
timeout 400 xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" --path src/Bastion.Client.Godot -- --smoke-test --capture=<dossier existant>
xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" --path src/Bastion.Client.Godot
```

La dernière, le lancement ordinaire, a été menée sous Xvfb avec de vrais événements X11 (`xdotool`) : touches 5 et 9, clic sur P1, clic sur (6,1), relecture observée par captures successives, puis T. Pas sur un écran réel.

**Proposées pour macOS, non exécutées** (application officielle `Godot_mono.app` 4.7.2 dans `/Applications`, chemin non vérifié de façon indépendante) :

```bash
GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
"$GODOT" --path src/Bastion.Client.Godot
```

puis **5** et **9** (sur un clavier AZERTY de Mac, la touche 9 donne « ç » ; la reconnaissance par position devrait la prendre en charge, sans vérification).

### Contrôle fumée de la bataille à unités cachées

Après les 224 contrôles antérieurs, inchangés et dans le même ordre, une dernière partie (`HiddenAsync` dans `BattleSmokeTest.cs`) rouvre la scène de bataille par la touche 5, charge la touche 9 telle qu'un clavier AZERTY la transmet (« ç »), puis joue par des clics projetés et des touches les huit scénarios de validation manuelle de `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md` §4, instanciés sur cette bataille, variante en deux ordres de l'essai 3 et suite de l'essai 6 comprises. Depuis le lot 1T, ces essais suivent le contact au repos (M7-C07), adaptés comme les tests de la simulation (`BattleHiddenDevelopmentTests`) : H2, connue par contact dès le chargement, est maintenue par P3 le long de la marche de P4 (essai 4), puis disparaît au départ de P3 ; la rencontre longée de l'ancien essai 4 (à horloge réelle, après l'essai 8) et le contact frontal de l'essai 5 se jouent une fois P3 écartée vers (7,6) ; l'essai 8 vérifie la source « contact » au départ, puis la disparition de H2 au pas de P3 ; la zone de P1 exclut la case de H2 (65 cases, puis 63) ; la non-fuite compte H2 parmi les unités connues au départ. Chaque attendu vient du moteur, appelé sur l'état d'avant l'action ; les messages sont aussi comparés aux textes attendus de ces essais, écrits dans `BattleSmokeTest.cs`. La relecture est menée pas à pas, horloge arrêtée (`ReplayClockRunning`, `AdvanceReplay`), ou par fin forcée (`FinishReplay`), sauf une fois, à horloge réelle, pour en mesurer la durée (ligne `SMOKE INFO`). À chaque pas rejoué sont vérifiés : unités montrées et dessinées, position et face du marcheur, trace, ressources du bandeau, bandeau d'événements, portion marquée, source « rencontre », message d'annonce et journal. Sont aussi vérifiés : l'état final, les messages, le journal et les ressources ; la zone de P1 avant et après la révélation de H1 ; la persistance à travers une sélection et une fin de tour ; les disparitions ; T, le bouton Fin de tour et un clic sur une case verte pendant la relecture, sans commande envoyée au moteur ; le panneau de débogage, ouvert pendant la relecture de l'essai 1 (vue décalée par les flèches pour viser (6,1) hors du panneau, puis recadrée par Origine), qui ne contient ni « H1 », ni le pas refusé, ni le compte rendu final avant qu'ils soient montrés, puis ses valeurs finales après une fin naturelle (essai 1) ou forcée (essai 2) ; le survol et le clic à l'emplacement de H1 cachée (case du sol) ; et, après chaque essai, la non-fuite : aucun identifiant d'unité cachée non encore révélée dans aucun texte de l'interface (étiquettes et boutons de toute l'interface, panneau et journal de débogage compris, infobulles, étiquette de survol, journal, unités dessinées). Captures : `bataille-113-i3-…` et suivantes.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb (rendu OpenGL 3 logiciel de Mesa), en local, lors de la production du lot 1S ; lancement ordinaire sous Xvfb avec événements X11. Ni écran réel, ni souris ou clavier physiques, ni macOS, ni Windows n'ont été essayés par Claude Code. Dans la compilation Debug, sous Xvfb, l'ordre de P4 vers (9,3) prend environ 0,45 s avant la première image de la relecture (moteur, environ 0,22 s, puis calcul de la zone et dessin), puis la relecture dure 4 × 0,25 s. La lisibilité de la marque de portion, parfois cachée derrière le marcheur et l'unité révélée, et le confort de la durée relèvent du jugement du propriétaire.

## Curseur tactique et stabilité du ciblage (correctif ergonomique du lot 1S)

**Curseur.** La case ciblée, celle que vise un clic, se lit au sol, dans le jaune clair du curseur de Kowlting :

- un voile translucide sur son losange et un contour jaune clair cerné de noir, lisibles sur le sol, la zone verte et la trace rose ; peints au sol, sous les volumes placés devant (comme la case visée de Kowlting, « un voile sur le losange du sol ») ;
- une boîte filaire jaune clair : une case de haut sur une case vide ; sur une unité visée, la hauteur de sa boîte de sélection, pour l'entourer ;
- ses coordonnées « (colonne,ligne) », dans un cartouche noir cerné de jaune clair, sous la pointe basse du losange.

Pointeur sur la tête d'une unité, au-dessus d'une autre case du sol : voile, contour et coordonnées désignent la case de l'unité.

**Sélection et ciblage.** La sélection, état retenu, garde sa boîte jaune pur autour de l'unité, et l'identifiant de l'unité sélectionnée s'écrit en jaune pur ; elle n'a ni voile ni coordonnées. Le ciblage, geste en cours, a seul le voile, le contour et les coordonnées. Survolée, l'unité sélectionnée porte les deux.

**Stabilité.** La règle de ciblage à trois niveaux (arbitrage M2, option B) donne la cible en chaque point : un soldat du Joueur ni mort ni inconscient, puis toute autre unité dessinée, corps compris, puis le sol ; à niveau égal, l'unité dessinée le plus devant. Dès que le pointeur est sur une silhouette, le survol montre exactement la cible de la règle au point même : le curseur passe sur une unité dès le premier pixel de sa silhouette, et, d'une silhouette à l'autre, il suit la règle sans délai (niveau, puis unité dessinée devant), dans les deux sens. Au-dessus du sol nu (aucune silhouette sous le pointeur, ou hors de la carte), le survol garde une tolérance de 3 pixels : la case montrée est gardée si la règle la donne encore en l'un des 8 points situés à 3 pixels du pointeur, case du sol ou case d'une silhouette que le pointeur vient de quitter, et si le pointeur n'a bougé que de 12 pixels au plus depuis la lecture précédente ; sinon, la règle s'applique au point même. Une hésitation d'un ou deux pixels ne fait donc plus basculer le curseur entre deux cases du sol, ni en sortant d'une silhouette vers le sol ; à la frontière entre deux silhouettes qui se touchent ou se recouvrent, le curseur suit la règle et peut aller et venir sous une main qui hésite (voir les limites). Après un saut de plus de 12 pixels (pointeur rentré sur le plateau, geste rapide), la règle s'applique au point même. Sous un pointeur immobile, un changement de vue ou des unités montrées (rotation, zoom, glissé, pas rejoué) relit la case de la même façon. Le clic passe par la même lecture, au même point : il vise toujours la case que le survol montre, au bord de la carte compris. Cause des basculements constatés : la frontière entre deux cibles n'avait pas d'épaisseur, et une main qui hésite d'un ou deux pixels faisait aller et venir le curseur. Les sauts entre le sol et une silhouette (0,8 case en moyenne) sont ceux que prévoit la règle M2 ; le voile et la boîte qui entoure l'unité les rendent lisibles.

**Validation manuelle proposée** (touche 5, puis 8 ou 9) :

1. Survoler lentement la frontière entre deux cases du sol, en hésitant d'un ou deux pixels : le curseur ne bascule plus. Mesuré par le contrôle fumée (pointeur simulé, pas de 1 pixel, 4 orientations, 2 zooms) : à l'aller, il change au 4e ou au 5e pixel dans la case suivante (+3 ou +4 px après la frontière) ; au retour, au 4e ou au 5e pixel dans la case de départ (−4 ou −5 px).
2. Approcher lentement un soldat depuis le sol : le curseur passe sur lui dès le premier pixel de sa silhouette ; en s'en éloignant vers le sol nu, il le garde sur 3 pixels hors d'elle et passe au sol au 4e (−4 px, mesuré de même). Cliquer tant que le curseur est sur lui : il est sélectionné. Au bord de la carte, un clic tant que le curseur montre la dernière case vise cette case.
3. Pointer la tête d'un soldat : voile et coordonnées sur sa case, boîte autour de lui.
4. Sélectionner P1, puis survoler une autre case : boîte jaune pur sur P1 seule ; voile, contour et coordonnées sur la case survolée.
5. Touche 9 : lire la mention du scénario technique ; cliquer sur **P3**, puis sur **(8,6)** (H2, connue par le contact de P3 depuis le lot 1T et placée sur la diagonale de l'écran sous (4,1), disparaît), puis clic droit ; survoler (4,1), où se tient H1 cachée, puis (2,1) : même curseur, et, devant chacune, deux cubes rendus transparents ((4,2) et (5,2), puis (2,2) et (3,2)). (2,1) est choisie parce qu'elle a devant elle la même disposition de cubes que (4,1), et aucune unité connue devant elle ; (6,1) n'a aucun cube devant elle.
6. Reprendre l'essai 1 après **Q** / **E** et quelques crans de molette, puis pendant une relecture (touche 9, P1 vers (6,1)).
7. Touche 8 : sélectionner P1, approcher H1 par le sol en venant d'une case verte, puis cliquer dès que le curseur passe sur H1, au bord de sa silhouette : la sélection de H1 est refusée, aucune marche n'est ordonnée. Clic droit, puis approcher P6 en venant de H1 : le curseur passe sur P6 dès le bord de sa silhouette, et un clic la sélectionne. Revenir sur H1 : le curseur repasse sur H1 dès que le pointeur quitte la silhouette de P6 pour celle de H1.
8. Touche 5 : partir de la partie visible de P2 et aller vers P3, dessinée devant elle, là où P3 la recouvre : le curseur passe sur P3 dès le premier pixel de sa silhouette, et un clic sélectionne P3 ; de même, touche 8, de P5 vers P6. En hésitant d'un ou deux pixels sur ce bord, le curseur va et vient entre les deux soldats : c'est la règle au point même, sans tolérance entre deux silhouettes.

**Contrôle fumée.** Après les 295 contrôles antérieurs, dans le même ordre (ceux de la touche 9 adaptés au contact au repos depuis le lot 1T), `CursorAsync` (`BattleSmokeTest.cs`) ajoute 19 contrôles : la mention du scénario technique (touche 9 seulement, chargement et R) ; la projection inverse ; une sonde qui balaie le pointeur pixel par pixel dans les touches 5, 8 et 9, en hésitant (avance de 3 px, recul de 2 px) autour de chaque unité, au zoom de départ aux 4 orientations et à 3 crans de molette à l'orientation de départ : au-dessus du sol nu, la case montrée n'est jamais lâchée tant que la règle la donne à 3 px (aucune rupture de la tolérance), aucun aller-retour A → B → A interdit (les deux bascules au-dessus du sol nu, ou une rupture), pas plus de changements au-dessus du sol nu que la règle sur le même trajet sans hésitation, chaque case montrée donnée par la règle à 3 px au plus, les allers-retours que la règle impose sur une silhouette comptés à part et listés par cibles ; sur les mêmes points, aucune inversion de niveau (case montrée d'un niveau inférieur à celui de la cible de la règle au point même), le niveau étant recalculé par le contrôle à partir de la règle écrite ; sur une silhouette, la case montrée est exactement celle de la règle au point même ; des clics au point du survol, dont certains dans la bande de tolérance, qui visent la case montrée ; la boîte du curseur, qui contient le pointeur posé sur une unité contenue dans sa case (balayage géométrique, lignes tous les 48 px, zoom de départ) ; la relecture de la case sous un pointeur immobile (molette, Q, E, flèche, +, glissé, Origine, pas rejoués), fidèle à la règle ; les frontières entre deux cases du sol (changement de 1 à 5 px au-delà à l'aller) et entre le sol et la silhouette de P4 (changement au premier pixel de la silhouette), aux 4 orientations et à 2 zooms, à l'aller et au retour, et un clic dans la bande de tolérance ; les cas du relecteur (touche 8 : sol puis H1, P1 sélectionnée, et H1 puis P6) ; deux soldats qui se recouvrent, à niveau égal (touche 5, P2 puis P3 ; touche 8, P5 puis P6 : pointeur venu de l'unité de derrière, porté de 3 px sur un pixel commun aux deux silhouettes, où le survol et le clic vont à l'unité dessinée devant) ; le bord de la carte ; l'hésitation pendant une relecture ; les coordonnées et le curseur réellement peint (voile et contours relevés dans la routine de dessin, comparés au losange de la case et aux valeurs attendues écrites en clair dans le contrôle : voile d'opacité 0,42, traits de 7 et 3 px) ; la distinction entre sélection et ciblage, par les couleurs relevées au dessin (boîtes et étiquettes) ; la non-fuite du curseur à l'emplacement de H1 cachée (P3 d'abord écartée vers (8,6) depuis le lot 1T, pour que H2 redevienne inconnue), comparée au témoin (2,1) puis à H1 révélée, et les cubes devant (4,1) restés opaques sans désignation ; le retour au prototype. Cinq lignes `SMOKE INFO` donnent les mesures et les durées de la sonde ; mesurées en local, compilation Debug : environ 18 s pour la sonde, 22 s pour ces contrôles, 41 s pour tout le contrôle fumée.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local ; pointeur simulé seulement, ni souris ni écran réels. Entre deux silhouettes, aucune tolérance : sur la sonde du pointeur hésitant (161 641 mouvements), le curseur fait encore 494 allers-retours A → B → A, tous sur des silhouettes (318 entre deux silhouettes de même niveau, par exemple P2 et P3 en touche 5, H1 et H5, H1 et N3 ; 176 entre silhouettes de niveaux différents, par exemple P6 et H1 en touche 8), aucun au-dessus du sol nu ; 1 426 changements de la case survolée, contre 936 pour la règle sur le même trajet sans hésitation. La tolérance est en pixels de la toile (étirement `canvas_items`) : sur un écran à mise à l'échelle, elle couvre davantage de pixels physiques. La silhouette qui sert à viser une unité est l'enveloppe convexe de sa boîte : un point proche de l'unité, hors de ses volumes dessinés (près de la tête, par exemple), peut la viser. Pour une unité plus large que sa case (2 400 mm), la boîte du curseur, posée sur une case, ne l'entoure pas toute.

### Ciblage du terrain (accessibilité des cases masquées, lot 1S)

**Deux modes.** Le mode **normal**, actif par défaut, est la règle à trois niveaux ci-dessus, inchangée. Le mode **terrain** donne la priorité au sol : le survol et le clic visent la case du sol sous le pointeur, quelles que soient les silhouettes dessinées devant elle ; hors de la carte, aucune case. Aucune silhouette ne comptant, la tolérance de 3 pixels (et le saut de 12 pixels) s'applique partout. Le clic vise toujours la case que le survol montre, puis suit la même logique par case qu'en mode normal, jusqu'au moteur : sur une case verte, ordre de marche ; sur une autre case vide, ordre refusé par le moteur, avec son motif ; sur la case d'un soldat du Joueur, sa sélection ; sur celle d'une autre unité, le refus de la sélection. Le mode terrain désigne une case, sans rien ajouter aux règles du jeu ; il est générique, et pourra servir à d'autres désignations de case.

**Activation.** Le bouton bascule **Terrain** du bandeau, à droite du bouton plein écran (losange du sol et flèche vers lui), ou la touche **Alt** (**Option** sur Mac), qui ne vaut que tant qu'elle est tenue : le mode est terrain si le bouton est enfoncé ou si Alt est tenue. Alt est lue à l'appui et au relâchement (répétitions ignorées), relue à chaque événement de la souris, qui rattrape un appui ou un relâchement manqués, et tenue pour relâchée quand la fenêtre perd le focus (Alt+Tab, par exemple). Elle n'a pas d'autre effet : avec Alt tenue, les commandes existantes gardent le leur, et une relecture n'est pas terminée. Quand le mode change sous un pointeur immobile, la case survolée est relue aussitôt. Chaque chargement d'une bataille (touches 5 à 9, R) relâche le bouton : la bataille repart dans le mode par défaut, et un bouton oublié n'empêche pas, sans qu'on sache pourquoi, de sélectionner un soldat par sa silhouette ; Alt, tenue au clavier, est gardée.

**Affichage.** Le bouton montre le mode effectif : dès que le mode est terrain, bouton ou Alt, son bord passe au jaune clair du curseur et son pictogramme s'allume ; son fond devient bleu seulement s'il est enfoncé (Alt seule : fond sombre, bord jaune clair). Le bandeau restant visible quand le panneau de débogage est ouvert, le mode s'y lit encore. Une mention s'affiche aussi en haut à droite du plateau, en jaune clair, sous la mention du scénario technique de la touche 9 : « Ciblage : terrain » (bouton), ou « Ciblage : terrain (Alt maintenue) » (« Option maintenue » sous macOS). Rien en mode normal. Le curseur est celui du mode normal : voile, contour, coordonnées, et boîte à la hauteur de l'unité qui se tient sur la case visée. Toute unité dessinée devant la case visée qui la masque devient translucide (faces à 0,32, traits à 0,55, comme une unité non-Joueur masquante en mode normal), soldats du Joueur compris ; l'unité qui se tient sur la case visée ne l'est pas. Une unité la masque si sa silhouette couvre l'un des 9 points de son losange : son centre, le milieu de chaque demi-diagonale et, en mode terrain seulement, ses 4 sommets, pour dégager le contour (le mode normal garde ses 5 points). Une unité cachée n'est ni pointable, ni atténuée.

**Validation manuelle proposée** (touche 5, puis 8 ; **R** relâche le bouton) :

1. Situation signalée par le propriétaire : cliquer sur **P2**, en (0,3). Survoler (4,2), (5,3) et (6,3), entre H1 et H2 : en mode normal, aucun point de leur losange ne les vise, le curseur montre H1 (ou P6, sur une partie de (6,3)). Enfoncer le bouton **Terrain** : « Ciblage : terrain » s'affiche ; chacune de ces cases est montrée, H1 translucide. Cliquer sur **(5,3)** : « P2 : Destination (5,3) atteinte. Pas exécutés : 5 ; coût : 24 TU, 12 d'énergie. ». **R**, **P2**, puis, de même, **(4,2)**, puis **(6,3)**.
2. Relâcher le bouton ; Alt tenue, pointer (5,4), à gauche de H1 : la case est montrée, « Ciblage : terrain (Alt maintenue) », et le bouton, relâché, prend un bord jaune clair ; clic : « Ordre de marche de P2 vers (5,4) refusé : destination hors de la zone atteignable. ». Relâcher Alt : la mention disparaît, le curseur revient sur H1.
3. Mode terrain, à l'orientation et au zoom de départ, pointer le torse ou le bassin de P4, en (1,5) (du quart aux six dixièmes de sa hauteur) : la case du sol (0,4), sous le pointeur, est visée, P4 translucide ; plus haut, tête et poitrine, le sol sous le pointeur est hors de la carte : aucune case ; plus bas, sa propre case (1,5). En mode normal, P4.
4. Touche 9 : **P3**, puis **(8,6)**, puis clic droit (H2, connue par le contact de P3 depuis le lot 1T, disparaît ; sinon, elle couvre un sommet de (4,1) et y est translucide) ; mode terrain : survoler (4,1), où se tient H1 cachée, puis (2,1) : même curseur ; dans les deux cas, P4, dont la silhouette couvre un sommet du losange, est translucide, et aucune autre unité.
5. Alt tenue, Alt+Tab vers une autre fenêtre, relâcher Alt, revenir : mode normal.

**Contrôle fumée.** Après les 314 contrôles antérieurs, dans le même ordre, `TerrainAsync` (`BattleSmokeTest.cs`) ajoute 15 contrôles : mode par défaut et place du bouton ; la situation du propriétaire (touche 8 : part du losange de chaque case de la zone de P2 où la règle M2 la vise, mesurée en mode normal, 6 cases à 5 % au plus, couvertes par H1 ou H2 ; en mode terrain, chacune visée en son centre, curseur peint sur son losange, unité masquante atténuée, mention ; marche de P2 vers (5,3), vérifiée dans la vue du Joueur ; clic sur (5,4), Alt tenue, refusé avec son motif) ; le passage entre les modes (bouton, Alt, bouton et Alt, répétitions, souris avec ou sans Alt, perte du focus), case relue et aspect du bouton (fond, bord) relevé à chaque étape ; survol = clic en mode terrain (frontière sous la silhouette de H1 au pixel près, tolérance de 3 px, clic dans la bande ; pointeur hésitant au travers des 10 unités de la touche 8) ; le torse de P4 au-dessus de (0,4) ; l'atténuation de P5, et celle de H2, qui ne couvre qu'un bord de (4,0) : opaque en mode normal, atténuée en mode terrain, valeurs attendues écrites en clair ; Alt tenue avec les commandes existantes (molette, Q, E, flèche, +, glissé du milieu, Origine, F11, T, R) ; le bouton relâché au chargement ; Alt pendant une relecture ; la non-fuite à l'emplacement de H1 cachée (touche 9 ; P3 d'abord écartée vers (8,6) depuis le lot 1T, pour que H2 redevienne inconnue), comparée au témoin (2,1), les unités atténuées recalculées par le contrôle à partir des seules unités dessinées ; le retour au prototype. Deux lignes `SMOKE INFO` donnent la mesure et les durées : environ 11 s pour ces contrôles, 65 s pour tout le contrôle fumée (compilation Debug, en local). Captures : `bataille-243-terrain-…` à `bataille-303-terrain-…`.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local ; Alt, souris et focus simulés par des événements injectés, ni clavier, ni souris, ni écran réels. Non essayés : les gestionnaires de fenêtres Linux qui prennent Alt+clic pour déplacer la fenêtre (le clic n'atteint alors pas le jeu ; le bouton reste disponible) ; Alt seule sous Windows, qui peut y ouvrir le menu de la fenêtre ; Option sous macOS ; AltGr ; les modificateurs de la souris sous Wayland. Une unité translucide est celle qui couvre l'un des 9 points de la case visée : entre ces points, une unité peut encore cacher une part du contour. Mesuré par une sonde ponctuelle, hors du contrôle fumée, en mode terrain (touches 5, 8 et 9, 4 orientations, zoom de départ, contour échantillonné en 40 points), la part du contour cachée par une unité restée opaque devant la case est nulle pour 684 cases visées sur 704, de 13 % au plus pour les 20 autres (H4 en touche 5, le corps H3 en touche 8) ; avec les 5 points du mode normal, elle l'était pour 450 cases seulement, et allait jusqu'à 50 %. Le panneau de débogage, ouvert, couvre la mention ; le bouton du bandeau montre encore le mode.

## Observation tactique (MEC-0007, touche 0 — lot 1T)

**Ouvrir.** Appuyer sur **5** pour ouvrir la scène de bataille, puis sur **0** (« à » d'un clavier AZERTY, reconnu par sa position). **R** recrée la bataille. Les scénarios des touches 5 à 8 sont inchangés ; la touche 9 suit le contact au repos (section « Bataille à unités cachées »). Dans les touches 5 à 9, dont les unités n'ont pas de profil, D, G, C, Z et X atteignent le moteur, qui les refuse (« action indisponible » : unité sans profil) ; le sélecteur de vue du panneau de débogage y existe aussi.

**Données : le scénario exact des tests.** `ObservationScenario.cs` (espace de noms `Bastion.Client`), que charge la touche 0 (`BattleScenarios.For(0)`), est la copie identique de `ObservationScenario` des tests de la simulation (`tests/Bastion.Simulation.Tests/Battle/ObservationScenario.cs`), où chaque objectif est certifié par un oracle indépendant (`ObservationOracleTests`) puis démontré par l'API (`ObservationAcceptanceTests`) ; seuls l'espace de noms et le commentaire d'en-tête diffèrent. Le moteur valide le scénario et décide de tout ; le client n'en tire aucune règle. Une ferme isolée, abordée par l'ouest par une escouade de quatre soldats ; aucun adversaire n'est connu au départ, aucune déclaration : tout se découvre.

Plan : 16 × 12 cases de 1 500 mm (24 × 18 m) ; colonne vers l'est, ligne vers le sud.

```text
       0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
   0   .  .  .  .  .  .  .  .  .  .  .  .  .  . N1  .     potager (lignes 0-1, colonnes 12-15)
   1   . P1  .  .  .  .  .  .  .  .  .  .  .  .  . C1
   2   .  .  .  .  .  .  #  #  #  .  .  .  m  m  m  m     m : muret du potager, 1 000 mm
   3   .  .  .  .  .  .  #  #  #  .  .  .  .  .  . H4     # : ferme, blocs pleins de 3 000 mm
   4   .  .  .  .  .  .  #  #  #  .  .  . H1  .  .  .
   5   .  . P3  .  .  .  #  #  #  .  .  .  .  .  .  .
   6   .  .  .  .  .  .  .  .  .  .  c  .  .  .  .  .     c : caisse, 1 300 mm
   7   . P4  c  .  .  .  .  .  .  .  .  . H3  .  .  .     cour de la ferme
   8   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
                =  =  =  =  =  =  =  =  =  =              = : mur de clôture (mur standard, arêtes sud de (3..12, 8))
   9   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .     chemin (lignes 9-11)
  10   . P2  .  .  .  .  .  .  .  .  .  .  .  .  . H2
  11   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
```

| Unité | Camp | État | Posture | Case | Face | Rôle |
|---|---|---|---|---|---|---|
| P1 | Joueur | apte | debout | (1,1) | E | longe le flanc nord de la ferme |
| P2 | Joueur | apte | debout | (1,10) | E | dans le chemin |
| P3 | Joueur | apte | debout | (2,5) | N | couvre le flanc nord |
| P4 | Joueur | apte | à genou | (1,7) | E | derrière la caisse (2,7) |
| H1 | Hostile | apte | debout | (12,4) | S | sentinelle derrière la ferme |
| H2 | Hostile | apte | debout | (15,10) | W | au bout du chemin |
| H3 | Hostile | apte | debout | (12,7) | W | dans la cour ; voit déjà P3 |
| H4 | Hostile | apte | couché | (14,3) | W | au pied du muret ; corps sur (15,3) |
| N1 | Neutre | apte | debout | (14,0) | S | civil (profil « civil », mêmes valeurs) dans le potager |
| C1 | Hostile | mort | couché | (15,1) | E | corps dans le potager, sur (14,1) |

Profil « fantassin » (contrat §2 ; données expérimentales, configurables, non définitives) : 60 TU (60 récupérées), 100 d'énergie (20 récupérées) ; debout 600 × 600 × 1 800 mm, yeux à 1 650 ; à genou 600 × 600 × 1 200, yeux à 1 050 ; couché 600 × 1 800 × 500, le corps dans le sens de la face (proposition expérimentale confirmée par le propriétaire le 12 décembre 2026, dernières observations du LOT-1T), ancré par la tête (centre du volume 750 mm derrière le centre de la case, décision du propriétaire du 12 décembre 2026), yeux à 350, au centre de la case ; champ de 90°, portée 18 000 mm ; 1 TU par huitième de tour ; debout ↔ à genou 4 TU, à genou ↔ couché 4 TU, debout ↔ couché 8 TU, sans énergie. Barème de marche initial de MEC-0003 (4 TU et 2 d'énergie par pas orthogonal).

À la création, le Joueur ne voit personne : H1 est derrière la ferme, H2 hors de portée (14 cases, 21 m), H3 hors du champ de P3 et masqué à P4 par sa caisse, H4 couché derrière le muret, N1 et C1 hors de portée. H3 voit déjà P3 (vue Hostile, montrée au seul panneau de débogage). Objectifs du contrat §3, que la procédure ci-dessous fait jouer :

1. P2 avance de deux pas dans le chemin, vers (3,10) : au dernier pas, H2 entre à portée et apparaît, à 17,7 m (coin le plus proche), sans interruption puisque la destination est atteinte.
2. P1 longe le flanc nord de la ferme vers (11,1) : en (8,1), à l'angle nord-est, la zone derrière la ferme s'ouvre et H1 apparaît.
3. Cette même marche s'interrompt après ce pas d'indice 6 (le 7e) : sept pas payés (28 TU, 14 d'énergie), les trois suivants ne sont pas tentés.
4. P4, après s'être relevé, s'agenouille de nouveau derrière sa caisse : il ne voit plus H3 et H3 ne le voit plus.
5. P4 commence agenouillé derrière la caisse ; debout (4 TU), il voit H3 par-dessus la caisse.
6. P3, face au nord, ne voit rien ; tourné vers l'est (2 huitièmes, 2 TU), il découvre H3 dans la cour.
7. H3, vu par P4 debout, sort de la zone atteignable de P3, qui ne le voit pas (face au nord).
8. Pendant la marche de P1, N1 et le corps C1 apparaissent ensemble au pas d'indice 0, à près de 18 m, sans interrompre la marche ; H4, couché derrière le muret, reste caché pendant toute la marche.

**Commandes du soldat sélectionné** (rangée d'actions au-dessus du bandeau, à droite de la rose des vents ; depuis le LOT-1T v1.1, à gauche de la bande de commandes, sous le plateau ; montrée seulement pour un soldat du Joueur dont la vue donne le profil, donc jamais dans les touches 5 à 9) :

- **D**, **G**, **C** ou les boutons « Posture » : debout, à genou, couché. Sous chaque bouton, le coût lu dans le profil de l'unité (« actuelle » pour la posture courante, allumée).
- **Z**, **X** ou les boutons « Pivoter » : pivoter le soldat d'un huitième de tour à gauche (sens antihoraire) ou à droite ; coût dessous. **Q** / **E** et les boutons du groupe « Vue » tournent toujours la vue, pas le soldat (infobulles « Tourner la vue… » contre « Pivoter le soldat… »).
- Touches choisies hors de toute commande existante (D, G, C, Z, X étaient libres ; reconnues par leur libellé, donc les lettres gravées en AZERTY comme en QWERTY). Sans sélection, un message l'indique et rien n'est envoyé au moteur. Avec Ctrl ou Cmd (Ctrl+Z, Ctrl+C par réflexe), elles ne font rien.
- Une commande pivote d'un seul huitième : pour un quart ou un demi-tour, appuyer plusieurs fois (même coût total, vue réévaluée à chaque huitième). Le moteur accepte aussi une rotation directe de 2 à 4 huitièmes (M7-C04), que l'interface offre depuis le LOT-1T v1.1, phase 2 : **F** ou le bouton « Orienter », puis un clic sur la case visée (section « Œil et orienter vers une case »).

Chaque commande appelle `BattleRules.ChangePosture` ou `BattleRules.Rotate` ; la scène ne calcule ni coût ni effet. Le coût affiché sous un bouton est une donnée du profil de la vue (`PostureCosts.Of`, `RotationTuPerEighth`), lue et non calculée ; le contrôle fumée le compare au coût que le moteur débite ensuite. Le message du moteur s'affiche en haut et entre au journal (commande acceptée, action refusée comprise) ; un refus ne change que ce que le moteur rend.

**Présentation.**

- Obstacles à leur hauteur réelle (touche 0 seulement) : cases bloquées à `BlockHeightMm`, murs à `FullHeightMm`. Un obstacle bas (caisse, muret) est en brique claire, avec un carré inscrit sur son dessus. Un volume plus haut qui en cache le dessus est atténué, comme un volume qui cache une unité : dans la vue de départ, les murs de clôture devant la caisse de P4. Les touches 5 à 9 gardent la hauteur de présentation validée (0,95 case).
- Postures : le volume dessiné est celui de la vue (`WidthMm`, `DepthMm`, `HeightMm`, orientation) ; couché, un volume bas et allongé dans le sens de la face, la tête du côté de la face, ancré par la tête : tête sur la case de l'unité, corps sur la case arrière (section « Ancrage du couché (LOT-1T) »). Le même volume orienté sert au dessin, au cadre de sélection et au ciblage ; le moteur l'emploie pour les collisions, le contact, la rotation et les points visés. Aucune rotation n'est ajoutée au dessin.
- Champ de vision du soldat sélectionné, au sol : secteur ambre très léger, bords et arc dans l'ambre du contour de portée de Kowlting, d'après `Profile.FieldOfViewDegrees` et `Profile.ViewRangeMm`. Simple présentation du profil : aucune ligne de vue n'est calculée. Depuis le LOT-1T v1.1, phase 2, le secteur part de l'œil que donne le moteur (`BattleRules.ObservationPoint`) : au centre de la case, dans les trois postures depuis l'ancrage du couché (couché, 450 puis 750 mm devant lui auparavant).
- Découvertes : une unité repérée par la vue (`Sighted` d'une action ou d'un pas) reçoit un « ! » dans la couleur de son camp, jusqu'à la commande suivante (pendant la relecture d'un ordre, seules celles du pas montré) ; après une action, le bandeau d'événements titre « H3 repérée par la vue de P4. » (sinon « Événements de l'action de P4 : »), puis reprend les phrases du moteur (`UnitActionResult.Events` : « H3 repérée (vue). », « H3 n'est plus visible. », contacts compris) ; pendant et après un ordre de marche, il reprend aussi les phrases du moteur, « Pas 2 : H2 repérée (vue). ». Survol : « Source : vue ».
- Marche interrompue (`WalkResult.Interruption`) : la relecture pas à pas (comme en touche 9) s'arrête au pas où l'ennemi est repéré, avec la cause écrite par le moteur, « Marche interrompue après le pas 7 : ennemi repéré (H1). » ; puis le bandeau titre « Marche de P1 interrompue au pas n sur m : ennemi repéré. » (« ennemis repérés » s'ils sont plusieurs), suivi de cette cause, des ressources restantes et des découvertes de chaque pas.
- Débogage : en tête du panneau, « Vue consultée : Joueur / Hostile / Neutre » liste les unités de `State.ViewOf(camp)` ; le plateau garde toujours la vue du Joueur. Chaque chargement revient au Joueur.

### Validation manuelle (touche 0)

Chaque essai part de l'état de départ (**R**). Avant chaque clic, attendre la fin de la relecture : le bandeau d'événements n'affiche plus « Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande. » (un clic pendant la relecture ne fait que la terminer). Pendant la relecture, le titre du bandeau d'événements nomme le pas montré (« Relecture de l'ordre de P1 : pas 7 sur 10 »). Les ressources se lisent dans le bandeau d'unité, à droite ; les messages du moteur, en haut et au journal. Chaque attendu ci-dessous a été constaté en jouant la procédure par le contrôle fumée (clics et touches injectés, comparés au moteur) et, pour les messages, par l'API.

1. **Départ** : lancer le prototype (section « Ouverture et lancement »), appuyer sur **5**, puis sur **0** (« à » d'un clavier AZERTY). Message « Observation tactique chargée (touche 0). Tour 1 — phase Joueur : en attente des ordres. ». Seuls P1 à P4 sont dessinés : aucun Hostile, aucun Neutre. La ferme (blocs de 3 m) et le mur de clôture sont à pleine hauteur ; les caisses et le muret, plus bas, en brique claire. Dans la vue de départ, la caisse de P4, en (2,7), se lit au travers des murs de clôture atténués devant elle ; **Q** ou **E** la montre de face.
2. **Découvrir un adversaire à distance** (objectif 1) : cliquer sur **P2**, en (1,10), puis sur **(3,10)**. Pas 1 : rien. Pas 2 : H2 apparaît au bout du chemin, en (15,10), marquée « ! » ; le bandeau donne « Pas E exécuté vers (3,10). Pas 2 : H2 repérée (vue). ». La destination est atteinte, sans interruption : « P2 : Destination (3,10) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 2 : H2 repérée (vue). » ; P2 : 52 / 60 TU, 96 / 100 d'énergie. Survoler H2 : « H2 — Hostile », « consciente apte, debout », « Source : vue ».
3. **Longer la ferme, être interrompu** (objectifs 2, 3 et 8 ; **R**) : **P1**, en (1,1), puis **(11,1)**, dix pas vers l'est. Pas 1 : N1, le civil, apparaît dans le potager, en (14,0), et le corps C1, tête en (15,1), corps sur (14,1), en même temps (« Pas 1 : C1, N1 repérées (vue). », dans l'ordre canonique du moteur : avec le gabarit couché de 1 800 mm, le corps de C1 s'étend sur (14,1) et entre dans le champ dès le premier pas) ; cela n'arrête pas la marche ; pas 2 à 6 : rien. Pas 7, en (8,1), à l'angle nord-est de la ferme : H1 apparaît derrière le bâtiment, en (12,4), marquée « ! », et le bandeau ajoute « Marche interrompue après le pas 7 : ennemi repéré (H1). ». La relecture s'arrête là ; les pas 8 à 10 ne sont pas tentés. Le bandeau titre alors « Marche de P1 interrompue au pas 7 sur 10 : ennemi repéré. », suivi de la cause, de « Ressources restantes de P1 : 32 / 60 TU, 86 / 100 d'énergie. » (sept pas payés : 28 TU, 14 d'énergie) et des deux phrases de découverte, chacune sur sa ligne (« Pas 1 : C1, N1 repérées (vue). », « Pas 7 : H1 repérée (vue). ») ; N1, C1 et H1 portent un « ! ». H4, couché derrière le muret en (14,3), n'apparaît à aucun pas. Survoler H1 : « Source : vue ».
4. **Se relever, partager la vue, s'agenouiller** (objectifs 5, 7 et 4 ; **R**) :
   1. **P3**, en (2,5) : la case (12,7), où se tient H3, encore inconnu, est dans sa zone verte.
   2. **P4**, en (1,7), à genou derrière la caisse, puis **(1,8)** : « Ordre de marche de P4 vers (1,8) refusé : posture non debout. » ; il ne se relève pas de lui-même.
   3. **D** (ou le bouton « debout » de la rangée d'actions) : « P4 passe en posture debout ; coût : 4 TU, 0 d'énergie. H3 repérée (vue). » ; H3 apparaît dans la cour, en (12,7), par-dessus la caisse, marqué « ! » ; bandeau « H3 repérée par la vue de P4. » ; P4 : 56 TU. Survoler H3 : « Source : vue ».
   4. Bouton **DEBUG**, puis **Hostile** en tête du panneau : la vue Hostile liste P3 et P4, « source : vue » : H3 voit P4. **DEBUG** referme le panneau.
   5. **P3** : son champ de vision, au sol, regarde au nord ; P3 ne voit pas H3, qui reste dessiné (vue partagée du camp), et la case (12,7) n'est plus dans sa zone verte.
   6. **P4**, puis **G** : « P4 passe en posture agenouillée ; coût : 4 TU, 0 d'énergie. H3 n'est plus visible. » ; H3 disparaît, sans trace ; bandeau « Événements de l'action de P4 : », « H3 n'est plus visible. » ; P4 : 52 TU. **DEBUG** (la vue Hostile reste consultée) : P3 seul, P4 n'est plus vu ; **DEBUG**.
   7. **P3** : la case (12,7) est de nouveau dans sa zone (aucune mémoire).
5. **Orienter un soldat** (objectif 6 ; **R**) : **P3** : champ de vision au nord, aucune unité d'un autre camp connue. **X** (ou le bouton « pivoter à droite ») : « P3 tourne vers NE, sens horaire ; coût : 1 TU. », rien de nouveau. **X** : « P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue). » ; le champ de vision regarde à l'est, H3 apparaît dans la cour, marqué « ! », bandeau « H3 repérée par la vue de P3. » ; P3 : 58 TU (deux huitièmes, 2 TU). **Z** : « P3 tourne vers NE, sens antihoraire ; coût : 1 TU. H3 n'est plus visible. » ; H3 disparaît. **Q** et **E** tournent la vue, pas le soldat.
6. **Bandeau d'événements** (LOT-1T v1.1, §6 ; **R**) : refaire l'étape 3 (**P1**, puis **(11,1)**). Pendant toute la relecture et après l'interruption, le bandeau reste dans la bande de commandes, sous le plateau, entre la rangée d'actions (à gauche) et le bouton **Journal** (à droite), au-dessus du bandeau d'unité : il ne couvre ni le sol ni les unités, même au bord avant du plateau. Replié, il montre le titre « Marche de P1 interrompue au pas 7 sur 10 : ennemi repéré. » et les premières lignes ; la molette sur le bandeau fait défiler le reste, sans zoomer le plateau ; le bouton à chevron, en haut à droite du bandeau, le déplie vers le haut (cause, ressources restantes, deux phrases de découverte, une par ligne, lisibles en entier), puis le replie. **Journal** montre, dans le bandeau, le journal du Joueur, une ligne par événement, l'entrée la plus récente en premier (« P1 : Marche interrompue… », puis « Pas 1 : C1, N1 repérées (vue). », puis « Pas 7 : H1 repérée (vue). » en tête, dans l'ordre du moteur) ; un second clic rend les événements. Clic droit (désélection) : le bandeau se vide, le journal est relâché ; **Journal** le montre encore, sans événement. Redimensionner la fenêtre (plus petite, plus large, portrait), puis **F11** (plein écran) et **Origine** : le bandeau reste sous le plateau, jamais sur lui.
7. **Corps** (LOT-1T v1.1, §3 ; **R**, puis l'étape 3) : C1, le corps, tête en (15,1), est peint à son volume, 600 × 1 800 × 500 mm le long de sa face (est), étendu vers l'ouest sur (14,1), et non plus en dalle : sans couleur de camp, en sarcelle sombre (couleur de corps Hostile), tête grise, sans nez, le buste barré d'une croix d'encre. Survoler le haut de son volume, au-dessus d'une case voisine : la case de C1 est visée (étiquette « C1 — Hostile », état mort, couchée). Puis **P1** et **(14,3)** : la marche s'interrompt au pas 3 (« ennemis repérés (H1, H2, H3, H4) ») ; C1 n'est plus visible ; H4, couché vivant, tête en (14,3), la case visée, que la marche interrompue n'atteint pas, corps sur (15,3), a le même volume, dans le cramoisi de son camp, tête crème et nez vers l'ouest. Dans la touche **5**, comparer les trois états couchés : P4 (couché volontaire, inapte : jaune terni, tête crème, nez), H4 (inconsciente : couleur à demi perdue, tête éteinte, « z », sans nez), P5 et N2 (morts : gris et bleu sombre, tête grise, croix, sans nez).

**Contrôle fumée.** Après les 329 contrôles antérieurs, dans le même ordre, `ObservationAsync` et `ActionsAsync` (`BattleSmokeTest.cs`) ajoutent 29 contrôles : création du scénario exact ; touche 0 en AZERTY ; unités dessinées = vue ; obstacles à leur hauteur, bas reconnaissables ; abris lisibles (volumes atténués de la vue de départ, ensemble exact) ; boutons et infobulles ; commande sans sélection ; modes de ciblage normal, Terrain et Alt ; vue Hostile et Neutre en débogage, retour au Joueur ; rangée d'actions et coûts du profil ; champ de vision, mesuré sur l'arc peint (axe, ouverture, rayon) ; posture (bouton, C, D, refus « inchangée ») et pivot (bouton, Z) comparés au moteur, chaque forme peinte (emprise, hauteur, face) mesurée au dessin et comparée à la vue, chaque coût affiché comparé au coût débité ; Ctrl+Z sans effet ; puis la procédure ci-dessus, étape par étape, par des clics et des touches : chaque ordre et chaque action comparés au résultat du moteur sur l'état d'avant, chaque pas rejoué vérifié (unités montrées, repères « ! » du seul pas, titre et message du pas, cause de l'interruption au seul pas d'arrêt), les textes, cases, TU et sources écrits ci-dessus comparés en clair, la vue Hostile et la zone de P3 relues ; la non-fuite à chaque point de contrôle (après chaque action, pas rejoué, survol et R : aucun texte de l'interface ne nomme une unité que le Joueur n'a pas connue depuis le dernier R, la vue d'un autre camp consultée au débogage seule exclue) ; touche 8 inchangée et refus « sans profil » ; R et Échap. Captures : `bataille-304-observation-…` à `bataille-367-observation-…` (départ : `bataille-305-observation-touche-0` et `bataille-306-observation-touche-0-abris` ; objectifs : `observation-objectif-…`, de 325 à 360).

**Emprise couchée** (décision du propriétaire du 12 décembre 2026). Une dernière partie, `LyingAsync`, ajoute 19 contrôles (28 depuis l'ancrage du couché) qui comparent le client aux valeurs du propriétaire, écrites en clair dans le contrôle (600 mm de large, 1 800 mm de long dans le sens de la face, 500 mm de haut ; 1 200 mm avant les dernières observations du LOT-1T), et non plus aux seules dimensions de la vue. P3 se couche (touche C, comparée au moteur), puis pivote d'un huitième à la fois dans les huit orientations, par X et par le bouton « pivoter à droite » en alternance, chaque pivot comparé au moteur. À chaque orientation, le contrôle vérifie : la forme peinte et la face ; les sommets de l'emprise peinte, centre du volume ± 900 mm devant ± 300 mm à droite (ce centre 750 mm derrière le centre de la case depuis l'ancrage du couché) ; le cadre de sélection orienté de même, marge comprise ; le secteur du champ de vision, issu du centre de la case et tourné vers la face (depuis le LOT-1T v1.1, phase 2 : issu de l'œil, 450 mm devant le centre, puis 750 mm depuis les dernières observations du LOT-1T, puis de nouveau au centre de la case depuis l'ancrage ; contrôle adapté, même intention) ; un point du grand axe, à 500 mm devant le centre du volume, qui désigne P3 au survol et au clic ; un point en travers, hors du corps, qui ne la désigne pas. Puis C1 (corps) et H4 (couché) sont peints après deux marches de P1 comparées au moteur. Enfin, toute unité couchée peinte, corps compris, relevée à chaque image de tout le contrôle, est vérifiée touche par touche (5, 6, 7, 8, 9 et 0) : forme, face, sommets et hauteur. Captures : `bataille-368-couche-…` à `bataille-430-couche-…`. Depuis le LOT-1T v1.1, ce relevé attend 500 mm de haut pour un corps aussi (et non plus la dalle de 0,08 case), et la figure de son état (section suivante).

## Corps et bandeau d'événements (LOT-1T v1.1, phase 1)

Présentation seulement : aucune règle de franchissement, de collision, de perception ni de ciblage du moteur n'est changée ; la règle à trois niveaux du clic (M2) est inchangée, appliquée à la nouvelle silhouette des corps.

**Corps à leur volume (§3).** La dalle de 120 mm (0,08 case, HAUTEUR_CORPS de Kowlting) est abandonnée : toute unité couchée, corps compris, est peinte au volume de la vue (`WidthMm`, `DepthMm`, `HeightMm`, orientation ; 600 × 1 800 × 500 mm pour un humain couché depuis les dernières observations du LOT-1T), et sa silhouette de ciblage est la boîte de ce volume, du sol à 500 mm. Même morphologie pour les trois états couchés : buste bas sur toute l'emprise (0,62 de la hauteur), tête au bout de la face, qui atteint le sommet du volume. L'état se lit à la peinture, dans les palettes existantes (lot 1R, d'après Kowlting : « c'est la perte de couleur qui dit la mort ») :

| État | Corps | Tête | Nez | Marque |
|---|---|---|---|---|
| couché volontaire (conscient) | couleur du camp ; ternie vers le sol si inapte (inchangé) | crème | oui, du côté de la face | aucune |
| inconscient | couleur de corps du camp reprenant 35 % de la couleur du camp : couleur à demi perdue | crème éteinte (45 % vers le corps) | non | « z » cerné d'encre, en haut à droite de la tête, 12 à 22 px selon le zoom |
| mort | couleur de corps du camp seule : gris (Joueur), sarcelle sombre (Hostile), bleu sombre (Neutre) | grise (luminance du corps, sans teinte, éclaircie de 25 %) | non | croix d'encre sur le dessus du buste, de l'arrière jusqu'à la tête |

Les contours restent ceux de la palette (contour de corps pour un inconscient ou un mort). La légende du panneau de débogage le résume. Le plateau relève, pour chaque unité peinte, la figure dessinée (`BattleBoard.LastUnitFigures`, `BattleScene.DrawnFigureOf` : style, couleurs du corps et de la tête, nez, marque, hauteur du sommet peint et de la silhouette de ciblage), sur le modèle de `LastUnitShapes`.

**Bandeau d'événements (§6).** Une bande de commandes de 88 px est réservée entre la zone du plateau et le bandeau d'unité ; la zone du plateau (`BoardArea`) s'arrête au-dessus d'elle, et le cadrage (**Origine**, redimensionnement) y fait tenir le plateau, qui ne passe donc plus sous le bandeau (à 1 280 × 900, la zone du plateau passe de 708 à 620 px de haut ; le plateau cadré est plus petit d'autant dans tous les scénarios). Dans la bande : la rangée d'actions à gauche (inchangée, après la rose des vents) ; le bandeau d'événements, à droite de la place de cette rangée (il ne bouge pas quand elle apparaît) ; le bouton **Journal** au bout droit. Replié (par défaut), le bandeau ne dépasse pas la bande : titre, puis les lignes qui y tiennent ; la molette sur le bandeau fait défiler le reste (le plateau ne zoome pas). Si le contenu dépasse, un bouton à chevron, en haut à droite du bandeau, le déplie vers le haut, jusqu'à 60 % de la fenêtre (au-delà, il défile), puis le replie. **Journal** (bascule) montre dans le bandeau le journal du Joueur, le plus récent en premier, à la place des événements ; il reste accessible sans événement. Chaque nouvelle commande ramène le bandeau, replié, aux événements. Le contenu est inchangé : messages du moteur, découvertes, cause d'une interruption, ressources restantes ; pendant une relecture, le titre du pas. Le bandeau retient les clics et la molette, comme le bandeau d'unité. Déplié à la demande, il couvre le bas du plateau jusqu'à la commande suivante ou jusqu'au clic qui le replie.

**Contrôle fumée.** `LyingSurvey` attend désormais 500 mm de haut pour un corps (contrôle adapté, même intention), et la figure de chaque état ; le contrôle de la priorité M2 sur un corps (H3, touche 8) prend son point dans le volume du corps au lieu de la dalle (adapté, même attendu). Une dernière partie, `BodiesAndEventsAsync`, ajoute 7 contrôles : trois états couchés distincts relus au dessin (touche 5 : P4, H4, P5, N2 ; style, nez, marque, couleurs de la palette, hauteurs peinte et de ciblage de 500 mm) ; corps visés en un point de leur volume au-dessus de l'ancienne dalle et d'une autre case, au survol et par la règle, et non au-dessus de leur sommet ; bandeau d'événements pendant et après la marche de l'objectif 3 (touche 0), relevé à chaque pas, y compris sans image d'écart après l'ordre : hors de la zone du plateau, du plateau dessiné, de la rangée d'actions, du bouton du journal et du bandeau d'unité, replié au plus 88 px, contenu entier ; repli, molette, dépliage et repli par le bouton ; sept tailles de fenêtre (1 280 × 900, 1 024 × 768, 1 366 × 768, 1 920 × 1 080 comme un plein écran, 2 560 × 1 440, 2 560 × 1 080, 900 × 1 200) ; journal par le bouton, retour aux événements, remise à zéro par une nouvelle commande, journal sans événement ; Échap. Captures : `bataille-430-v11-touche-5` à `bataille-487-v11-touche-echap` (corps : `bataille-431-v11-corps-touche-5` ; bandeau replié après l'interruption : `bataille-447-v11-objectif-3-interruption` ; déplié : `bataille-449-v11-bandeau-deplie` ; tailles : `v11-fenetre-…` ; journal : `bataille-481-v11-journal`). Effet du plateau cadré plus petit sur un relevé antérieur : dans la situation du propriétaire (touche 8, mode terrain), la case (4,0) passe de 4,8 % à 5,0 % de son losange visé en mode normal et sort de la liste mesurée des cases masquées (une capture `terrain-proprietaire-4-0` de moins) ; le contrôle, qui exige (4,2), (5,3) et (6,3) à 0 px, est inchangé et réussi.

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local. Le plein écran réel (F11) n'est pas essayé : sous Xvfb, il donnerait la taille de l'écran virtuel ; le contrôle simule un écran 1 920 × 1 080 par la taille de la fenêtre. La lisibilité des trois états et de la bande de commandes, et la place prise au plateau, relèvent du jugement du propriétaire.

## Œil et orienter vers une case (LOT-1T v1.1, phase 2)

Présentation et commande seulement : le client ne calcule ni l'œil, ni l'orientation visée, ni le coût, ni les refus. Il appelle `BattleRules.ObservationPoint` (œil), `BattleRules.DirectionToward` (aperçu, sans coût) et `BattleRules.RotateToward` (commande), et montre ce qu'ils rendent.

**Œil (§4).** Le secteur du champ de vision du soldat sélectionné part de son œil, `BattleRules.ObservationPoint(unité, largeur de case)`, donné dans le repère de la carte (centre de la case (c, l) en (c·W, l·W) ; le plateau, qui place ce centre en ((c + ½)·W, (l + ½)·W), y ajoute une demi-case).

- Debout et à genou : l'œil est à l'aplomb du centre de la case (1 650 et 1 050 mm). Le rendu est inchangé : secteur issu du centre, tête de 180 mm de rayon sous le sommet du volume.
- Couché (profil « fantassin » : yeux à 350 mm, au centre de la case depuis l'ancrage du couché par la tête ; 450 mm devant ce centre au LOT-1T v1.1, puis 750 mm aux dernières observations du LOT-1T) : le sommet du secteur est au centre de la case, comme debout. La tête peinte, plus petite (150 mm de rayon), est centrée sur l'œil, à 350 mm de haut ; elle affleure le sommet du volume de 500 mm et le bout avant du corps, dont le centre est 750 mm derrière celui de la case (750 + 150 = 900, la moitié de 1 800 mm).
- Une unité couchée dont la vue ne donne pas l'œil (autre camp, unité sans profil des touches 5 à 9, corps) garde sa tête au bout avant du corps, du même rayon : pour un volume de 1 800 × 500 mm, au même endroit (900 − 150 = 750 mm devant le centre du volume, soit le centre de la case).
- Aucun secteur pour un corps (mort ou inconscient), comme avant.

**Orienter vers une case (§5).** Un mode distinct du déplacement, du ciblage du terrain (Alt / Option) et de la rotation de la vue (Q / E) ; Z et X sont inchangés.

| Commande | Effet |
|---|---|
| **F**, ou le bouton « Orienter » de la rangée d'actions (après les pivots ; sous lui, le coût d'un huitième, « 1 TU/8e », lu dans le profil) | ouvre le mode pour le soldat sélectionné ; de nouveau : le ferme sans rien envoyer |
| **clic gauche** sur une case, mode ouvert | `BattleRules.RotateToward` : le soldat se tourne vers la case, d'un à quatre huitièmes, dans le sens que choisit le moteur ; jamais de marche ni de sélection, même sur une case occupée (soldat du Joueur compris) ; le message du moteur s'affiche et entre au journal, comme pour Z et X ; le mode se ferme |
| **Échap**, **clic droit** | ferme le mode sans rien envoyer ; Échap ne quitte pas la scène, le clic droit garde la sélection |

- **Touche F** (« faire face ») : libre (les touches prises sont Échap, R, T, Q, E, D, G, C, Z, X, les chiffres, les flèches, + / − du pavé, Origine, F11 et Alt), sous l'index gauche en AZERTY comme en QWERTY, à côté de D et G : la main gauche reste sur le clavier pendant que la droite vise. Reconnue par son libellé, comme D, G, C, Z, X. Ctrl+F et Cmd+F ne font rien. Sans sélection, un message l'indique et le mode ne s'ouvre pas.
- **Mode visible, sans ambiguïté** : bouton enfoncé (bordure cyan) ; titre du bandeau d'événements en cyan clair, « Orienter P3 vers une case : clic gauche sur la case visée. », puis « La flèche montre la face visée ; le moteur décide du coût et des refus. Échap, clic droit ou F : annuler. » ; case survolée (voile, contour, boîte) en cyan clair au lieu du jaune clair ; cartouche « (5,3) → NE » ; flèche cyan, depuis le soldat, vers la face visée (aperçu de `DirectionToward`, sans coût), tracée au sol mais peinte par-dessus les volumes, comme le cartouche, pour rester visible derrière un mur. Sur sa propre case : cartouche « (2,5) », aucune flèche. La zone atteignable est masquée tant que le mode est ouvert : le clic n'y est pas une marche. Le panneau ajoute la ligne de F.
- **Mode à un coup** : il se ferme dès qu'une commande part au moteur, acceptée ou refusée. Un clic, une rotation ; le clic suivant retrouve son sens habituel (sélection, marche), et un clic d'habitude ne déclenche jamais une rotation payante. Pour réorienter, F de nouveau. Il se ferme aussi par Échap, clic droit, F, le bouton, toute autre commande (D, G, C, Z, X, T), R, un changement de scénario ou une désélection. Un clic hors de la carte n'envoie rien et le laisse ouvert (« Clic hors de la carte : aucune orientation. »).
- **Non-fuite** : la case visée ne montre que le sol. Le cartouche, la flèche et le message ne disent rien d'une unité cachée qui s'y trouverait ; le moteur seul dit ce que la rotation fait découvrir.
- **Refus du moteur**, sans coût : sa propre case (« P3 est déjà orientée E : aucune rotation, aucun coût. ») ; TU insuffisantes (« Rotation de P3 vers W refusée : TU insuffisantes (4 requises, 2 disponibles). ») ; unité sans profil, touches 5 à 9 (« Rotation de P1 refusée : action indisponible, le scénario ne fournit aucun profil pour cette unité. »). Le refus faute de place (balayage bloqué) existe au moteur, qui le teste. Le couché ancré pivote autour du centre de sa case, sa tête, et balaie désormais un rayon de √(1 650² + 300²) ≈ 1 677 mm, au-delà de sa case ; à la touche 0, rien ne gêne P3 couché en (2,5), et le moteur accepte chaque rotation de la procédure ci-dessous.

### Validation manuelle (touche 0)

Chaque essai part de l'état de départ (**R**). Les messages sont ceux que le contrôle fumée a constatés, comparés au moteur.

1. **Mode orienter** : cliquer sur **P3**, en (2,5) : face au nord, la zone verte s'affiche. Appuyer sur **F** : le bouton « Orienter » s'enfonce, le titre du bandeau d'événements passe en cyan clair (« Orienter P3 vers une case : clic gauche sur la case visée. »), la zone verte disparaît. Survoler **(5,3)** : case en cyan clair, cartouche « (5,3) → NE », flèche cyan au sol vers le nord-est. **Échap** : « Orientation de P3 annulée (Échap). », la scène reste, P3 reste sélectionné, la zone revient ; Q / E, Alt, Z / X et la marche fonctionnent comme avant.
2. **Orienter, sans marcher** : **F**, puis clic sur **(5,3)** : « P3 tourne vers NE, sens horaire ; coût : 1 TU. » ; P3 reste en (2,5), sélectionné, 59 / 60 TU ; le mode se ferme, le bouton se relâche, la zone revient. Un clic sur une case verte est de nouveau une marche. **F**, puis clic droit : « Orientation de P3 annulée (clic droit). », P3 reste sélectionné.
3. **Œil du couché** (**R**) : **P3**, puis **C** : « P3 passe en posture couchée ; coût : 8 TU, 0 d'énergie. ». Le secteur part du centre de la case, vers le nord, et la tête, plus petite, est sur ce point ; le corps s'étend vers le sud, sur (2,6) (ancrage du couché ; 450 mm devant le centre au LOT-1T v1.1). Puis **F** (ou le bouton) et un clic, pour chaque case, dans l'ordre : **(5,3)** « P3 tourne vers NE, sens horaire ; coût : 1 TU. » ; **(12,7)**, case de H3, caché (au survol, cartouche « (12,7) → E », aucune étiquette, rien sur H3) : « P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue). » ; **(4,6)** : SE ; **(1,10)**, case de P2, qui n'est pas sélectionné : « P3 tourne vers S, sens horaire ; coût : 1 TU. H3 n'est plus visible. » ; **(1,7)**, case de P4 : SW ; **(0,5)** : W ; **(0,4)** : NW ; **(1,1)**, case de P1 : N (« P3 tourne vers N, sens horaire ; coût : 1 TU. »). À chaque orientation, sommet du secteur et tête restent ensemble, au centre de la case, et le corps tourne autour d'eux, sur la case opposée à la face ; P3 reste en (2,5), sélectionné, et perd 1 TU (44 TU à la fin).
4. **Plusieurs huitièmes et refus** (suite de l'étape 3) : **F**, **(2,9)** : « P3 tourne vers S, sens horaire ; coût : 4 TU. » ; **F**, **(5,5)** : « P3 tourne vers E, sens antihoraire ; coût : 2 TU. H3 repérée (vue). » ; **F**, **(2,5)**, sa propre case (aucune flèche) : « P3 est déjà orientée E : aucune rotation, aucun coût. », TU inchangées.
5. **Touche 8** : sélectionner **P1**, **F**, puis clic sur une case voisine libre : « Rotation de P1 refusée : action indisponible, le scénario ne fournit aucun profil pour cette unité. » ; ni marche, ni débit ; le mode se ferme.

**Contrôle fumée.** Le contrôle du secteur de `LyingAsync` attend désormais le sommet à l'œil, 450 mm devant le centre de la case dans le sens de la face (9 contrôles adaptés, même intention : un secteur tourné vers la face, issu du point d'où le soldat voit ; au centre de la case depuis l'ancrage du couché) ; `LyingSurvey` relève aussi, à chaque image, la tête de toute unité couchée peinte (centre 450 mm devant le centre de la case, au centre de la case depuis l'ancrage, à 350 mm, rayon 150 ; sur l'œil du moteur quand la vue le donne). Une dernière partie, `OrientAndEyeAsync`, ajoute 20 contrôles : œil, secteur et tête debout et à genou inchangés ; mode orienter (bouton, coût, infobulle, ligne du panneau, survol normal en jaune clair, puis F : bouton enfoncé, consigne en cyan, case, cartouche et flèche dans la teinte du mode, aperçu comparé à `DirectionToward`) ; Échap, puis survol, Q / E, Alt, Z / X comme avant ; clic en mode sur une case de la zone atteignable (rotation comparée au moteur, ni marche ni sélection), puis marche normale ; annulations (clic droit, F, bouton, R ; Ctrl+F et F sans sélection n'ouvrent rien) ; P3 couché, huit cases désignées (touche F et bouton en alternance ; cases de P1, P2, P4 et de H3 caché comprises), chacune comparée au moteur, orientation et coût écrits en clair, œil du moteur, sommet du secteur et tête mesurés au dessin ; rotations de 4 et 2 huitièmes ; refus « inchangée » et « TU insuffisantes » sans coût ; non-fuite à 61 points de contrôle ; touche 8 : refus « sans profil » ; relevé des têtes couchées, touches 5 à 9 et 0 ; relevé des formes et figures couchées (`LyingSurvey`) réaffirmé à la fin, pour que les images des parties du LOT-1T v1.1 soient vérifiées comme les précédentes (relecture indépendante) ; Échap. Captures : `bataille-488-v11b-touche-5` à `bataille-553-v11b-touche-echap` (mode orienter : `bataille-493-v11b-orienter-touche-f` ; couché, huit orientations : `bataille-516-v11b-couche-orienter-1-NE-survol` à `bataille-531-v11b-couche-orienter-8-N` ; rotations directes : `bataille-533-v11b-couche-orienter-S-4` et `bataille-535-v11b-couche-orienter-E-2`).

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local ; pointeur et touches simulés, ni souris ni clavier réels. La lisibilité du cyan du mode et de la tête du couché relève du jugement du propriétaire.

## Dernières observations du LOT-1T : emprise couchée de 1 800 mm, une ligne par événement

**Gabarit couché (§1 et §2).** Tout humain couché, conscient, inconscient ou mort, a pour gabarit expérimental 600 × 1 800 × 500 mm (largeur × profondeur dans le sens de la face × hauteur), proposition confirmée par le propriétaire par la transmission du mandat ; le personnage n'est pas raccourci pour tenir dans sa case. Centré sur sa case à ces observations, il en dépassait de 150 mm devant et derrière en orientation cardinale, et ses coins empiétaient sur les cases voisines en diagonale ; depuis l'ancrage par la tête, sa tête est sur sa case et son corps sur la case arrière (section « Ancrage du couché (LOT-1T) »). Yeux couchés : 350 mm de haut, latéral 0, 150 mm en arrière de l'avant du volume (750 mm devant le centre du volume : le centre de la case depuis l'ancrage) ; la tête, de 150 mm de rayon, est centrée sur l'œil, et son bord avant est au bout du volume. Debout et à genou, rien ne change. Le client ne recalcule aucune règle : emprise, œil et collisions viennent du moteur ; le dessin, le cadre de sélection (marge de 90 mm) et le ciblage suivent le volume de la vue.

Positions modifiées pour que les corps tiennent dans la carte : bataille principale (touches 5, 6, 7), N2 (mort) en **(1,1)**, face SE (au lieu de (0,0), où le corps sortait de la carte) ; observation tactique (touche 0), C1 en **(14,1)**, face E, et H4 en **(14,3)**, face W (au lieu de (15,1) et (15,3)). Conséquence, lue au moteur : à la marche de P1 vers (11,1), N1 et C1 sont repérés **ensemble au pas 1** (« Pas 1 : C1, N1 repérées (vue). »), H1 au pas 7, H4 couché jamais. Depuis l'ancrage du couché (données du scénario), C1 est de nouveau en **(15,1)**, face E, son corps sur (14,1) ; H4 reste en (14,3), face W, son corps sur (15,3) ; N2 (touches 5 à 7), en (1,1), face SE, a son corps sur (0,0). La conséquence ci-dessus, lue au moteur, est inchangée.

**Une ligne par événement (§3).** Chaque événement du moteur occupe sa ligne, au bandeau d'événements et au journal ; les messages du moteur, leur contenu et leur chronologie ne changent pas, et rien d'autre dans la présentation. Le bandeau d'une marche écrit, après le titre, la cause d'interruption, les ressources restantes, puis chaque événement de chaque pas sur sa ligne (`WalkStepReport.Events`). Pendant la relecture, le détail écrit le message de MEC-0003 du pas sur une ligne, chaque événement du pas sur la sienne, puis la cause d'interruption et l'invite. Les actions (posture, rotation) gardent une phrase par ligne. Le journal du Joueur garde, pour chaque entrée, le message du moteur (propriété interne `Journal` : les lignes d'une entrée jointes par une espace), et l'affiche ligne par ligne (`WalkResult.Lines`, `UnitActionResult.Lines`), dans le journal de débogage comme dans l'historique du bandeau : l'entrée la plus récente en premier, les lignes d'une entrée dans l'ordre du moteur. Les événements de phase restent une entrée d'une ligne. Le message du haut de l'écran n'est pas modifié.

**Procédure manuelle** (touche **0**, **R**) : **P1**, puis **(11,1)** : le bandeau, replié, montre le titre ; le déplier (chevron) ou le défiler montre la cause, les ressources, puis « Pas 1 : C1, N1 repérées (vue). » et « Pas 7 : H1 repérée (vue). » chacun sur sa ligne ; **Journal** montre l'entrée « P1 : Marche interrompue… » suivie de ces deux lignes. Touche **5** : le corps couché de P4 (inapte, non sélectionnable), tête en (1,2), s'étend sur (0,2), sa case arrière (centré avant l'ancrage, il dépassait sur (0,2) et (2,2)) ; poser le pointeur sur ses jambes, au-dessus de (0,2), désigne P4 (étiquette « P4 ») et met en évidence ses deux cases ; avec **Alt** tenue (ou le bouton Terrain), il désigne (0,2) seule ; une partie vide de (0,2), au sol, désigne (0,2). Même chose pour les autres corps (P5 NE, corps sur (1,4) ; H4 N, sur (6,4) ; N2 SE, sur (0,0)).

**Contrôle fumée.** Corrigés, même intention : `LyingSurvey` attend 1 800 mm de profondeur et l'œil à 750 mm ; les contrôles de la marche de P1 vers (11,1) attendent « C1, N1 » au pas 1 ; les contrôles du bandeau de relecture et du journal attendent une ligne par événement (les lignes du moteur, l'entrée la plus récente en premier). Deux parties s'ajoutent à la fin :
- `LyingOverhangAsync` (touche 5 : P4 E, P5 NE, H4 N, N2 SE ; touche 0 : P3 couché, huit orientations), adapté à l'ancrage du couché (même intention ; le corps ne déborde plus que vers l'arrière) : l'emprise peinte et le cadre de sélection ont pour sommets, écrits en clair, centre du volume (750 mm derrière le centre de la case) ± 900 mm devant ± 300 mm à droite (cadre : ± 990 et ± 390), les deux sommets arrière hors de la case, les deux avant dedans, et le cadre met en évidence les deux cases ; en un point des jambes, au-dessus de la case arrière et hors des silhouettes des autres unités, le mode « unités » désigne l'unité (règle, survol, clic ; curseur sur ses deux cases) et le mode « terrain » (règle, puis survol Alt tenue) la case arrière seule ; une partie vide de la case arrière, au sol, désigne cette case seule ; la tête est centrée au centre de la case, à 350 mm, sur l'œil du moteur pour P3 (et le sommet du champ de vision) ; des jambes recouvertes par d'autres unités ne sont pas testées (dit tel ; au plus une unité à la touche 5, aucune à la touche 0) ; relevé de l'ensemble des unités couchées peintes réaffirmé ;
- `LinesAsync` : un événement par ligne, comparé aux lignes du moteur, sur la marche de P1 vers (11,1) (touche 0), sur un ordre où un pas a deux événements (P1 vers (14,3) depuis (8,1), pas 3 ; aucun ordre accepté des zones de départ de la touche 9 n'en a) et sur une action (P3 tourne vers l'est) ; à chaque pas rejoué, au bandeau après l'ordre, au journal de débogage et à l'historique du bandeau.

## Ancrage du couché (LOT-1T)

Décision du propriétaire du 12 décembre 2026 (étude `docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md`, §2.1, §2.2, §2.7 et §2.8). Un couché, conscient, inconscient ou mort, est ancré par la tête : sa case (case de référence) est celle de sa tête, et son corps s'étend vers l'arrière, sur la case voisine opposée à sa face (case arrière). Gabarit inchangé, 600 × 1 800 × 500 mm ; centre du volume 750 mm derrière le centre de la case, le long de la face. Debout et à genou, rien ne change. Le client ne recalcule ni la place du volume ni les cases : il lit le centre du volume (`BattleRules.BodyCenter`, gardé par pose, car le calcul exact du moteur est trop lent pour être refait à chaque mouvement du pointeur), les cases (`BattleRules.UnitCells`) et l'œil (`BattleRules.ObservationPoint`), et peint autour de ce centre l'emprise de la vue, dans le sens de la face. Collisions, contacts, vue et occupation restent jugés par le moteur sur le volume réel ; les deux cases ne servent qu'à la lecture et à la désignation.

**Ce qui change à l'écran.**
- **Corps** : peint autour du centre de son volume, et non plus de sa case. En orientation cardinale, 900 mm de corps dans chaque case, l'avant du corps 150 mm devant le centre de la case ; en diagonale, le corps passe au-dessus du coin commun et déborde un peu sur les deux cases latérales. L'emprise peinte, la silhouette de ciblage, le cadre de sélection, l'étiquette et l'ordre de dessin suivent ce volume.
- **Œil et tête** : au centre de la case, à 350 mm ; le champ de vision en part. Sans œil donné par la vue (autre camp, touches 5 à 9), la tête est au même endroit, au bout avant du corps.
- **Sélection** : la boîte jaune pur entoure le corps, comme avant ; chacune des deux cases reçoit en plus une boîte jaune pur posée sur la case, à la même hauteur. Ni voile, ni contour, ni coordonnées : ils restent au ciblage.
- **Survol** : quand la case désignée est celle du couché (pointeur sur sa silhouette, ou sur sa case), le curseur met en évidence ses deux cases, voile, contour et boîte sur chacune ; les coordonnées restent celles de sa case. En mode « orienter vers une case » (F), seule la case désignée est mise en évidence, comme avant.
- **Désignation inchangée** (règle de la silhouette) : le pointeur sur les jambes, au-dessus de la case arrière, désigne le couché ; une partie vide de la case arrière désigne cette case, seule ; en mode terrain (Alt ou bouton **Terrain**), le pointeur au-dessus de la case arrière désigne cette case, seule.
- **Orienter vers une case** (F) : toujours calculé depuis le centre de la case du couché, d'où part la flèche.
- **Atténuation** : une unité ou un obstacle dessiné devant un couché est atténué s'il masque l'axe du centre de son volume ou celui du centre de sa case, où est sa tête.

**Scénarios.** Chaque couché a été relu avec le corps ancré, contre l'intention de son essai : aucun couché des touches 5 à 9 n'a été déplacé ; à la touche 0, C1 revient en (15,1), son corps sur (14,1) (section précédente). Le moteur les crée tous sans erreur.

| Touches | Couché | Case (tête), face | Case arrière |
|---|---|---|---|
| 5, 6, 7 | P4, inapte | (1,2), E | (0,2) |
| 5, 6, 7 | P5, morte | (2,3), NE | (1,4), où se tient P1, debout, sans chevauchement (étude, §2.2) |
| 5, 6, 7 | H4, inconsciente | (6,3), N | (6,4) |
| 5, 6, 7 | N2, morte | (1,1), SE | (0,0) |
| 8 | H3, morte | (1,3), E | (0,3), où se tient P2 : un corps se traverse, et la marche de P2 au travers du corps est inchangée |
| 9 | N2, morte, cachée | (2,4), N | (2,5) |
| 0 | C1, mort | (15,1), E | (14,1) |
| 0 | H4, apte | (14,3), W | (15,3) |
| 0 | P3, une fois couché | (2,5) | la voisine opposée à sa face : (2,6) face au nord, (1,6) face au nord-est |

**Essayer en quelques gestes** (touche **0**, puis **R**) :
1. Cliquer sur **P3**, en (2,5), puis **C** : P3 se couche, tête en (2,5), face au nord ; le corps s'étend vers le sud, sur (2,6). La boîte jaune entoure le corps, et (2,5) et (2,6) reçoivent chacune la leur ; le champ de vision part de la tête.
2. **X** : P3 pivote vers le nord-est autour de sa tête ; le corps passe au-dessus du coin commun, vers (1,6).
3. Poser le pointeur sur le corps : (2,5) et (1,6) s'allument (voile, contour, boîte), les coordonnées sont celles de (2,5) et le détail nomme P3. Sur les jambes, au-dessus de (1,6) : toujours P3. Avec **Alt** tenue : (1,6) seule. Sur une partie vide de (1,6) : (1,6) seule.
4. Touche **5** : P4 en (1,2), corps sur (0,2) ; P5 en (2,3), corps vers (1,4), où se tient P1 ; H4 en (6,3), corps sur (6,4) ; N2 en (1,1), corps vers (0,0). Pointeur sur les jambes de P4, au-dessus de (0,2) : P4 est désigné, ses deux cases s'allument.
5. Touche **0**, puis **R** : cliquer sur **P4**, à genou en (1,7), face à l'est, derrière la caisse de 1 300 mm en
   (2,7), puis **C** : « P4 passe en posture couchée ; coût : 4 TU, 0 d'énergie. » Tête en (1,7), corps vers l'ouest,
   sur (0,7), son bord avant à 600 mm de la caisse ; (1,7) et (0,7) reçoivent chacune leur boîte jaune, et
   s'allument au survol. Puis **D** : « P4 passe en posture debout ; coût : 8 TU, 0 d'énergie. H3 repérée (vue). » :
   P4 voit H3, en (12,7), par-dessus la caisse. À genou, couché et debout, la tête reste au centre de (1,7).
6. Toujours touche **0** : **R**, cliquer sur **P4**, puis **C**. **X** : « P4 tourne vers SE, sens horaire ; coût :
   1 TU. » ; **X** : « P4 tourne vers S, sens horaire ; coût : 1 TU. » ; le corps pivote autour de la tête, qui reste en
   (1,7). Bouton **DEBUG**, puis **Hostile** : « P4 — Joueur, consciente apte, couchée, (1,7), face S ; source : vue »,
   alors que le Joueur ne voit pas H3 ; revenir à **Joueur**, refermer **DEBUG**. **X** : « Rotation de P4 vers SW
   refusée : le volume balayé chevaucherait un obstacle. » ; rien ne bouge, 54 TU avant et après.

**Contrôle fumée.** 438 contrôles, tous réussis (428 à l'intégration de l'ancrage, puis 10 de sa consolidation, paragraphe suivant). Adaptés, même intention : emprise, cadre et points de ciblage attendus autour du centre du volume, écrit en clair 750 mm derrière le centre de la case et comparé au moteur (`LyingSurvey`, à chaque image ; `LyingAsync`, huit orientations) ; œil et tête au centre de la case (`LyingSurvey`, `OrientAndEyeAsync`) ; `LyingOverhangAsync`, réécrit pour le débord vers l'arrière (section précédente) ; silhouettes recalculées par le contrôle (`StandingHull`, `PointOnVolume`) autour du centre du volume du moteur ; corps H3 (touche 8) visé en un point pris aussi hors des silhouettes des autres unités dessinées (P2 se tient sur sa case arrière) ; corps de la touche 5 non visés au-dessus de leur sommet, au droit du centre de leur volume ; cases de H4 (touche 0) lues dans l'état. Ajoutés, 16 contrôles : 9 dans `LyingAsync`, à chaque mesure de P3 couché (huit orientations, puis le retour face au nord) : centre du volume du moteur égal à l'attendu, emprise autour de lui, cases (sa case, puis la case arrière, sur le plateau), cadre de sélection sur les deux cases, aucune case au curseur pointeur écarté, les deux au survol (voile, encre et contour relevés au dessin) ; 7 dans `AnchorAsync`, dernière partie : touches 5 à 9 et 0 créées par le moteur sans erreur, couchés des données à −750 mm et, dans la vue de leur camp, leurs deux cases sur la carte, touche chargée par la scène, couchés connus du Joueur peints au chargement autour du centre du moteur ; Échap. Captures : P3 couché, huit orientations, `bataille-369-couche-p3` à `bataille-414-couche-p3-N-clic-travers` (cardinale : `bataille-371-couche-p3-N-survol-axe`, survol et cadre de sélection ; diagonale : `bataille-375-couche-p3-pivot-1-NE`, cadre seul, et `bataille-376-couche-p3-NE-survol-axe`, survol) ; débord, `bataille-554-debord-touche-5` à `bataille-629-debord-touche-echap` (P4 : `bataille-556-debord-P4-jambes-survol`, jambes au-dessus de (0,2) et deux cases ; `bataille-558-debord-P4-jambes-terrain`, (0,2) seule ; `bataille-560-debord-P4-case-arriere-vide`, (0,2) seule) ; ancrage, `bataille-657-ancrage-touche-5` à `bataille-664-ancrage-touche-echap`. Durées mesurées en local (compilation Debug, headless) : environ 0,2 s pour `AnchorAsync`, de 110 à 120 s pour tout le contrôle fumée.

**Consolidation : se coucher face à un obstacle, l'arrière libre** (demande du propriétaire). `LyingAtCrateAsync`,
dernière partie, après toutes les autres, inchangées et dans le même ordre, ajoute 9 contrôles, attendus écrits en
clair dans le repère du moteur : le geste 5, comparé au moteur sur l'état d'avant (phrase, coût affiché égal au coût
débité) ; corps peint autour du centre du volume du moteur, (750, 10 500) mm, emprise de x = −150 à 1 650 mm, bord
avant à 600 mm de la face ouest de la caisse (x = 2 250 mm), cases (1,7) puis (0,7) ; cadre de sélection et survol
sur les deux cases ; H3 vue par-dessus la caisse ; tête peinte et œil du moteur au centre de (1,7) à genou, couché
et debout ; puis le geste 6 (relecture indépendante) : pivots vers SE puis S comparés au moteur, corps peint autour
du centre du volume du moteur après chacun, tête au centre de (1,7) ; vue Hostile au débogage, P4 « source : vue »
comme dans le moteur, le Joueur ne voyant pas H3 ; retour à la vue du Joueur sans H3 ni événement ; pivot vers SW
refusé par le moteur, sans débit, corps peint inchangé ; puis, après **R**, P3 de debout à couché, à genou et debout
(8, 4 et 4 TU), tête au centre de (2,5) à chaque posture (aucun contrôle antérieur ne suivait ces transitions) ;
Échap. Captures : `bataille-665-caisse-touche-5` à `bataille-687-caisse-touche-echap` (P4 couché, sélectionné :
`bataille-669-caisse-p4-couche` ; survolé : `bataille-670-caisse-p4-couche-survol` ; face au sud :
`bataille-676-caisse-rotation-p4-S` ; refus vers SW : `bataille-681-caisse-rotation-p4-refus-SW`). Environ 2 s
(compilation Debug, headless). Un dernier contrôle, à la toute fin, vérifie aux mêmes critères les relevés de
`LyingSurvey` pris depuis sa dernière vérification, à la fin de `LyingOverhangAsync` : les images de `LinesAsync`,
`AnchorAsync` et `LyingAtCrateAsync`, qu'aucun contrôle ne vérifiait (55 images, 52 relevés de couchés, touches 0 et
5 à 9 ; aucun écart).

**Vérifié, et limites :** contrôle fumée en mode headless et captures sous Xvfb, en local ; pointeur et touches simulés, ni écran, ni clavier, ni souris réels. L'ordre de dessin d'un couché suit la profondeur du centre de son volume : à cheval sur deux cases, il peut être imparfait près d'une unité ou d'un obstacle voisin, comme pour les autres grands volumes. Une rotation refusée d'un couché (balayage de rayon √(1 650² + 300²) ≈ 1 677 mm autour du centre de sa case) est désormais essayée par le contrôle fumée (touche 0, P4 couché face à sa caisse, vers SW) et par les tests du moteur (`ProneAnchoringScenarioTests`, vers NW, SW et W). Les cases du cadre de sélection sont relevées dans l'ordre du dessin, et comparées comme un ensemble. La lisibilité des boîtes de sélection et du curseur sur deux cases relève du jugement du propriétaire.

## Aperçu des déplacements et reptation (LOT-1U, tranches U1 et U2 — touche 0)

Le survol d'une case de la zone atteignable de l'unité sélectionnée affiche l'**aperçu** de l'ordre de marche, tel que `BattleRules.PreviewWalk` le rend (le même plan que le clic exécute) : trait du trajet (cases de `WalkPreview.Route`), flèche de l'orientation finale, et cartouche de quatre lignes (mode et posture, coût, ressources restantes, orientation finale). Le panneau nomme le mode de déplacement de la posture courante (« marche », « marche basse », « reptation »). Le client ne calcule ni coût, ni chemin, ni collision : il montre ce que le moteur rend.

**Reptation (U2).** Un soldat couché dont le profil porte le barème de reptation (tous ceux de la touche 0) a une zone atteignable, dessinée comme celle des autres modes, et se déplace sans se relever ni tourner (M9-C03) : la même touche, le même clic. L'aperçu d'une case de sa zone ajoute, seulement en reptation (la marche et la marche basse sont inchangées) :

- le **volume final prévu** : contour filaire du rectangle de 600 × 1 800 mm (dimensions de la vue connue de l'unité), placé au `FinalBodyCenter` du moteur et orienté selon sa `FinalOrientation`, dans le blanc bleuté de l'aperçu cerné d'encre ; la **face** est le bord avant épaissi, avec le cercle de la tête (même rayon et même côté que la tête d'un couché) ; les `FinalCells` (case de la tête, puis case des jambes) sont soulignées par le contour de leur losange ;
- l'**orientation conservée** : la flèche et la ligne « Orientation finale : N (conservée) » montrent l'orientation de départ (`FinalOrientation` du moteur) ;
- le coût selon la direction du pas relative au corps (barème du moteur : plus cher vers l'arrière et de côté), les ressources restantes, et le mode « reptation (couchée) » au cartouche et au panneau.

**Reculer.** La case située sous les jambes de l'unité sélectionnée est une destination de reptation comme une autre, mais, en mode normal, la silhouette du couché la couvre : le pointeur sur elle vise l'unité (règle M2, inchangée : le clic sélectionne). Pour la viser, passer en **mode terrain** (bouton « Terrain », ou **Alt** / **Option** tenue) : le pointeur désigne alors la case du sol, l'aperçu du recul s'affiche (volume final décalé d'une case vers l'arrière, face conservée) et le clic exécute l'ordre.

**Contrôle fumée.** Les contrôles de la touche 0 qui attendaient le refus « posture non debout » d'un couché dont le profil porte désormais le barème (P1 couché, aperçu ; point en travers de P3 couché, huit orientations) sont adaptés, même intention (aucun redressement automatique, la posture reste « couchée ») ; les refus des profils sans barème (touches 5 à 9) sont inchangés. Un contrôle de la reptation ajoute, pour P3 couchée : zone et panneau en mode « reptation », aperçu en avant (cartouche, trait, flèche, volume final : centre, orientation, sommets, cases, tête) égal à `PreviewWalk`, ordre exécuté concordant (coût, position, orientation, posture, volume réel = volume prévu), mode normal inchangé sur la case des jambes (sélection), puis recul par cette case avec Alt tenue et avec le bouton « Terrain » (aperçu, clic, exécution). Limite : mesuré en headless, aucun rendu observé à l'écran ; la lisibilité du volume prévu (teinte, épaisseur de la face, cercle de la tête) est à juger à l'écran.

## Scénario de combat (MEC-0008, touche A — LOT-1W)

La **touche A** (« affrontement »), dans la scène de bataille, charge le scénario de combat de T1 : la ferme de la touche 0, quatre soldats du Joueur et des Hostiles postés, un moteur de combat (`MEC-0008`) qui décide de tout. Depuis le prototype, appuyer sur **5** ouvre la scène de bataille, puis sur **A**. Les chiffres 0 à 9 étant tous pris, la touche est une lettre ; elle n'entre en conflit avec aucun raccourci existant (R, T, Q, E, D, G, C, Z, X, F, Home, F11, pavé numérique, flèches, Échap, chiffres, Alt). Avec Ctrl ou Cmd, elle ne fait rien, comme D, G, C, Z, X et F. Les données du scénario sont dans `CombatScenario.cs` (copie de la donnée des tests) ; le client n'en tire aucune règle. Aucun autre scénario n'est modifié : hors d'une bataille de combat, les touches de combat sont sans effet, et le panneau de combat n'existe pas.

### Commandes de combat

| Commande | Effet |
|---|---|
| **A** | charge le scénario de combat |
| clic gauche sur un soldat | le sélectionne (comme avant) ; le panneau de combat montre ses données |
| **S**, ou bouton **Mode tir** | ouvre ou ferme le mode tir du soldat sélectionné |
| **I** / **V**, ou boutons **Instantané** / **Visé** | choisit le tir instantané / visé (et ouvre le mode tir s'il ne l'est pas) |
| clic gauche sur un ennemi connu, **en mode tir** | ordonne le tir du mode choisi : `BattleRules.OrderShot` ; le mode reste actif, pour tirer de nouveau |
| survol d'un ennemi connu, en mode tir | aperçu du tir : `BattleRules.PreviewShot` |
| **L**, ou bouton **Recharger** | rechargement du soldat sélectionné : `BattleRules.OrderReload` |
| **S**, **Échap**, clic droit | quittent le mode tir (la sélection est gardée) ; Échap hors du mode tir revient au prototype |
| **T**, **R**, **Q** / **E**, zoom, déplacement de la vue, **D G C Z X F**, marche | inchangés ; la marche, les postures, les pivots et la fin de phase ferment le mode tir |

**R** reste la réinitialisation du scénario (commande de débogage), et non le rechargement : celui-ci est sur **L**.

### Disposition

Sur le bord droit de la fenêtre, sous l'indicateur de tour, un **panneau de combat** (il défile si la fenêtre est basse) ; le plateau cadré se place à sa gauche, sans passer dessous. Il contient, de haut en bas :
- le soldat sélectionné : points de vie (jauge et « actuels / maximum »), Dextérité, Perception, arme (`Weapon.Name`), chargeur engagé (jauge et « cartouches / capacité »), chargeurs de réserve et leurs remplissages ;
- les boutons **Mode tir (S)**, **Recharger (L)** (coût en TU), **Instantané (I)** et **Visé (V)** (coûts en TU) ;
- en mode tir, l'**aperçu** du tir sur l'ennemi survolé, tel que le moteur le rend : chance, exposition « n / 18 », distance, coût (mode + rotation), rotation éventuelle (huitièmes de tour, sens, orientation finale), TU restantes, état du chargeur ; si le moteur refuse le tir, son motif (`ShotPreview.Message`) ; sur le plateau, un trait pointillé du tireur à la cible et un cartouche (chance, exposition, coût) sous la cible, orange si le tir serait exécuté, gris sinon ;
- l'**escouade** (points de vie, TU, chargeur de chacun, états) et les **ennemis connus** avec la source de leur connaissance (« vue », « déclarée », « tir »…) ;
- le **journal des tirs, dégâts et morts** (les lignes du moteur : `ShotResult.Lines` pour les tirs du Joueur, `ShotReport.Message` pour ceux de la phase Hostile, `RiposteOutcome.Lines` pour les ripostes aux actions du Joueur).

Le message en haut à gauche, le bandeau d'événements (détail du dernier tir, TU et chargeur restants) et le journal du Joueur reçoivent les mêmes lignes. **Phase Hostile :** les tirs rendus par le moteur (`BattleProgress.Shots`) sont inscrits au journal juste après « phase Hostile : début. ». **Bataille terminée** (`BattleStatus.Ended`) : une annonce « VICTOIRE » ou « DÉFAITE » avec le texte de `BattleRules.OutcomeMessage`, l'indicateur de tour, le panneau de débogage et le panneau de combat la disent ; le moteur refuse toute commande (`BattleCommandRefusal.Ended`), et le client affiche ses refus.

### Ciblage et effets visuels

- **En mode tir**, la silhouette d'un ennemi connu et conscient est **prioritaire** au survol et au clic (M8-C03), devant toute autre silhouette ; la zone atteignable n'est pas dessinée, car un clic n'est pas un ordre de marche. Un clic sur un soldat du Joueur le sélectionne (le mode reste actif) ; sur le sol, il ne fait rien et rappelle la consigne ; sur une autre unité (Neutre, corps), il envoie l'ordre, que le moteur refuse avec son motif.
- **Hors du mode tir**, le ciblage est celui de M2 et du mode Terrain, inchangé : un clic sur un ennemi est un refus de sélection du moteur.
- Les effets sont **provisoires, sobres, sans asset** et disparaissent à la commande suivante : un trait du tireur à la cible (jaune pour le Joueur, cramoisi pour un Hostile) ; sur la cible, une étoile rouge-orangé pour un coup au but, un anneau gris barré pour un tir manqué, avec le texte du moteur (« touché : 11 », « manqué », « touché : 10 — mort »), dans un cartouche numéroté qui nomme le tireur et la cible (section suivante) ; un mort est le corps couché que la vue du Joueur dessine déjà. La restitution suit l'état et la vue rendus par le moteur ; un tireur ou une cible hors de la vue du Joueur n'est pas dessiné. Le client ne calcule ni chance, ni tirage, ni dégâts, ni mort, ni issue, et n'affiche jamais de donnée de combat d'une unité adverse (le moteur n'en donne pas) ni d'unité qu'il ne connaît pas.
- La source de connaissance `KnowledgeBasis.Shot` s'affiche « tir » (étiquette de survol, liste des ennemis connus).
- La présentation artistique reste à valider par le propriétaire ; aucune refonte graphique n'est faite.

### Ripostes (LOT-1W-T4a)

Le moteur décide seul des ripostes (M8-C18 à M8-C22) ; aucune commande ne les ordonne. Le client les restitue dans l'ordre de leur résolution :
- **après un tir, un changement de posture ou un rechargement** : une ligne « Riposte : … » chacune, au bandeau, au journal et au journal des tirs, et une marque de tir, après celle du tir éventuel ;
- **pendant une marche** : la relecture montre les ripostes au pas qui les provoque (marque et lignes au bandeau). Avant ce pas, rien ne les annonce, ni la mort du marcheur, ni l'issue de la bataille ; les journaux et l'annonce de l'issue attendent la fin de la relecture. Le titre devient « Marche de P1 interrompue au pas 2 sur 5 : riposte de H3. », et les marques restent jusqu'à la commande suivante ;
- **pendant la phase Hostile** : tirs Hostiles et ripostes de vos soldats sont entrelacés ; le titre les compte à part (« Phase Hostile : 2 tirs sur vos soldats, 2 ripostes de vos soldats. »).

**Lecture d'un échange sur le plateau** (LOT-1W-T4a-R1), sans ouvrir le journal :
- un tir a un trait **plein**, une riposte un trait **en tirets**, à la couleur du camp du tireur ; les traits entre deux mêmes unités sont tracés côte à côte ;
- chaque trait porte un **numéro**, son rang dans l'ordre réel de résolution ;
- près de chaque cible, un cartouche donne une ligne par tir reçu : « 1. Tir P4 → H3, touché : 10 », « 2. Riposte H3 → P4, manqué » ;
- le titre du bandeau nomme les auteurs des ripostes : « Tir de P4 sur H3, touché : 10 ; ripostes de H3, H4. », « Relecture de l'ordre de P3 : pas 1 sur 2 ; riposte de H3 » ;
- le trait d'aperçu, lui aussi en tirets, n'est pas dessiné entre deux unités dont le dernier échange est affiché ; son cartouche reste ;
- les cartouches restent sous le message en haut à gauche, quel que soit le zoom ; un tir dont la cible n'est plus dans la vue du Joueur garde son numéro mais n'est pas dessiné : la numérotation peut alors sauter un rang, et le journal reste complet.

L'affichage est fixe : il n'ajoute ni animation, ni attente, et reste jusqu'à la commande suivante. La chance d'une riposte est donnée pour vos soldats, jamais pour un ennemi. Un soldat tué par une riposte est désélectionné. Les entrées pendant une relecture suivent M8-C23, sans changement. Exception inchangée : dans le panneau de débogage, la vue consultée d'un autre camp donne l'état final de l'ordre rejoué, et le dit.

### Contrôle fumée du combat

Une dernière partie du contrôle fumée (`CombatAsync`), après toutes les autres, inchangées et dans le même ordre, ne dépend pas des placements précis du scénario : elle cherche dans la vue du Joueur un tireur, une cible et un mode dont l'aperçu du moteur est valide (au besoin après quelques marches vers les Hostiles des données) et ne vérifie que des propriétés générales, chaque attendu venant du moteur appelé sur l'état d'avant l'ordre. Elle contrôle : S, I, V et L sans effet hors combat ; la touche A (tour 1, journal, panneau, plateau hors du panneau) ; la sélection et les données du soldat ; le clic hors mode tir (refus de sélection) ; le mode tir, les modes I et V ; la priorité des silhouettes ennemies ; l'aperçu (panneau et plateau) égal à celui du moteur ; le tir par un clic (message, tirage, dégâts, TU, chargeur, journal, journal des tirs, bandeau, marque, corps) ; le rechargement accepté puis refusé ; la fin de phase (tirs Hostiles du moteur au journal après l'entrée dans la phase Hostile) ; la source « tir » ; la non-fuite (aucune unité inconnue nommée, aucune santé adverse) ; puis, sur deux petites batailles de test choisies pour que le premier tir tue, la victoire et la défaite (annonce, corps, refus du moteur pour la sélection, la fin de phase, le tir et le rechargement) ; enfin Échap vers le prototype. Avec `--capture=<dossier>`, ses images sont nommées `bataille-NN-combat-<étape>.png`.

Puis `RipostesAsync` (LOT-1W-T4a ; images `bataille-NN-t4a-<étape>.png`) contrôle la restitution des ripostes dans le scénario de combat (graine 20261214) et deux petites batailles de test : marche interrompue et entrées pendant sa relecture ; posture ; P4 qui se lève, tire et se rabaisse ; ripostes de P3 pendant la phase Hostile ; marcheur tué au deuxième pas, sans annonce au premier ; victoire par une riposte ; aucune chance adverse affichée ; pour chaque échange, numéros, traits pleins ou en tirets et cartouches (tireur, cible, ordre) comparés aux tirs rendus par le moteur.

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
