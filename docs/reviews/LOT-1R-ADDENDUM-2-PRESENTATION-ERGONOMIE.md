# Bastion — LOT-1R, addendum correctif nº 2 : présentation et ergonomie

**Date :** 4 décembre 2026.

**Mandat :**
- mandat LOT-1R, `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-transcription.md`, et son addendum nº 1 (direction visuelle Kowlting) ;
- **addendum correctif nº 2**, `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-ADDENDUM-2-transcription.md` : message du propriétaire du 4 décembre 2026 à 19:40:25 UTC, transcrit mécaniquement et indexé dans `docs/mandates/README.md` avec son empreinte SHA-256.

**Branche :** `claude/lot-1r-i2-deplacements-multi-unites`, existante, publiée dans la PR [mengpo1/bastion#39](https://github.com/mengpo1/bastion/pull/39). État de départ : `7119afb328cefebc8a075beab463ceccbc2ad376` (commit du LOT-1R). `git fetch origin main` fait au démarrage : `origin/main` = `9d02c8ae674991df98867412ac48ec4660fb17d4`, inchangé depuis la création de la branche.

**Relecture indépendante :** `docs/reviews/LOT-1R-ADDENDUM-2-PRESENTATION-ERGONOMIE-RELECTURE.md`.

**Captures :** `docs/reviews/LOT-1R-ADDENDUM-2-CAPTURES/` (§ 11).

**Suite (5 décembre 2026) :** le propriétaire a validé les essais d'I2 et du correctif graphique, et tranché M2 (option B). Voir `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md`. Le présent rapport est conservé tel qu'il a été publié ; la règle de clic de son § 6.3 et le point 2 de son § 13 sont remplacés par la décision M2.

Quatre états sont distingués et jamais mélangés : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Résumé

Le propriétaire a accepté les six essais fonctionnels d'I2 et refusé la présentation : fenêtre trop petite, informations peu lisibles, rendu éloigné de Kowlting. Cet addendum ne touche que le client Godot.

Ce qui change :
- **plateau isométrique 2:1**, dessiné en 2D par `_Draw`, du fond vers l'avant (algorithme du peintre), dans la perspective et le langage visuel de Kowlting ;
- **volumes** tirés des millimètres du moteur :
  - cases infranchissables en cubes de brique, murs de bord en prismes minces à leur épaisseur réelle ;
  - unités en prismes de leur emprise et de leur hauteur réelles (jambes, torse, tête crème, nez sombre pour la face) ;
  - corps en dalle basse ;
  - ombrage des faces et palette de Kowlting ;
- **repères** de Kowlting :
  - boîte filaire jaune de sélection, boîte filaire crème de survol ;
  - zone verte, trace rose ;
  - atténuation des volumes gênants (ses deux valeurs alpha) ;
  - étiquettes courtes au-dessus des unités ;
- **interface organisée comme celle de Kowlting** :
  - dernier résultat en haut à gauche ;
  - « Tour N — Phase du Joueur » et bouton **DEBUG** en haut à droite ;
  - bandeau de 120 px en bas : identité, état et posture de l'unité sélectionnée à gauche ; bouton **Fin de tour** ▶| et commandes de vue au centre ; **TU** et **Énergie** avec jauges à droite ;
- **débogage masqué par défaut** : l'ancien panneau, le journal et la légende passent dans un panneau ouvert et fermé par le seul bouton DEBUG, comme le veut la décision DEC-CLAVIER de Kowlting (§ 6.5) ;
- **vue** : rotation par quarts de tour (Q/E, comme Kowlting), zoom vers le pointeur (molette, pincement, pavé numérique, boutons), panoramique (clic milieu glissé, deux doigts, flèches), recadrage (Origine), plein écran (F11, bouton) ;
- **fenêtre** de base **1 280 × 900**, redimensionnable, étirement `canvas_items` / `expand`. À chaque lancement, une fois, elle est adaptée à l'écran : taille × échelle de l'écran, réduite à 90 % au plus de la zone utilisable, centrée. Sur un Mac Retina, Godot 4 compte en pixels physiques : sans cette multiplication, la fenêtre paraît deux fois trop petite. C'est la cause la plus probable du constat « fenêtre trop petite » **[NON VÉRIFIÉ sur un Mac]**.

Ce qui ne change pas :
- aucune ligne de `src/Bastion.Simulation`, des tests .NET, du harnais ni des registres n'est modifiée ;
- la sélection, la zone, la marche, les coûts, les refus et les tours viennent toujours du moteur, appelé par les mêmes méthodes ;
- les **185 contrôles fumée antérieurs** gardent mot pour mot leur description et leur ordre, et réussissent ; **34 contrôles de présentation** s'y ajoutent ;
- le prototype (scénarios 1 à 4, `SmokeTest.cs`) est inchangé ; il garde sa vue du dessus.

**La conformité graphique n'est pas acquise par les contrôles.** Les captures et la comparaison du § 4 sont fournies pour le jugement du propriétaire, à qui appartient la validation artistique et ergonomique.

## 2. Gouvernance

### 2.1 Autorisation et périmètre

Extraits du mandat : « J'autorise les modifications nécessaires du client Godot, de ses ressources graphiques originales, de sa configuration et de ses tests d'interface. » ; « Autorisation de commit et de push sur cette seule branche. » ; « Aucune modification du moteur de simulation, du harnais ou des règles de gameplay. Aucune fusion. » ; « Ne pas commencer I3. »

Fichiers modifiés hors du client : `docs/mandates/` (archive et index de l'addendum) et `docs/reviews/` (ce rapport, la relecture et les captures), comme pour chaque lot (CLAUDE.md, § 6).

Aucune ressource binaire n'est ajoutée au client : tout est dessiné par code. Aucun asset, code ou donnée d'OXCE ni de Kowlting n'est repris ; les valeurs de couleur et de proportion de Kowlting sont réécrites en C#, nommées, avec le nom Kowlting en commentaire (§ 6). Kowlting est un projet du propriétaire ; aucune ligne de Lua n'est copiée.

### 2.2 Séparation des responsabilités

| Rôle | Agent | Travail |
|---|---|---|
| Coordinateur | session principale | cadrage, choix du rendu, référence Kowlting, deux demandes de retouche, contrôles finaux, captures, rapport, publication |
| Producteur | agent distinct | code du client, contrôle fumée, notice, captures, lancement ordinaire sous Xvfb |
| Relecteur indépendant | agent distinct, sans écriture dans le dépôt | relecture du diff, des risques, des contrôles et des captures, sabotages dans une copie jetable |

## 3. Décisions graphiques historiques et choix du rendu

### 3.1 Décisions consultées

| Source | Ce qu'elle impose ou prépare |
|---|---|
| `docs/decisions/TECHNICAL-DECISIONS.md`, T-001 | la simulation est indépendante de Godot ; l'interface est un projet distinct |
| idem, T-002 | Godot .NET, C#, version de référence provisoire 4.7.2 stable .NET |
| `docs/reviews/LOT-1D-PROTOTYPE-GODOT.md` | client en `Node2D` dessiné par `_Draw`, sans ressource binaire |
| mandat LOT-1R, § 8 | la représentation tactique isométrique d'OXCE est la cible ; garder la distinction entre coordonnées tactiques, volumes physiques et projection ; ne pas coupler la recherche de chemin au rendu ; éviter une sophistication du rendu 2D qui compliquerait son évolution |
| rapport LOT-1R, § 7.3 | `CellRect`, `CellCenter`, `CellAt` sont les seuls points de passage cases ↔ pixels, à remplacer par une projection 2:1 et son inverse ; volumes à projeter depuis les millimètres ; murs de bord à concevoir ; repères à trier à la profondeur de leur unité |
| addendum nº 1 du LOT-1R | continuité visuelle et ergonomique avec Kowlting, en préparant l'isométrie |
| Kowlting, `src/rendu/plateau.lua` | isométrie 2:1 en 2D, losanges de 64 × 32, hauteurs en fraction de case, tri du peintre, quatre orientations |

### 3.2 Choix

**Isométrie 2:1 dessinée en 2D par `_Draw`**, avec tri du peintre et quatre orientations par quarts de tour. Ni scène 3D, ni `TileMap`, ni sprite, ni ressource binaire.

Raisons :
- c'est la continuité directe de T-001, T-002 et du LOT-1D (`Node2D` + `_Draw`) ;
- c'est la forme de Kowlting et d'OXCE, les deux références ;
- la projection est un seul type pur, `ViewProjection` : millimètres (x est, y sud, **z haut**) → pixels, et son inverse au sol. La hauteur z y est déjà un paramètre : un étage futur (3 000 mm) se projette par le même calcul ;
- elle remplace exactement les trois points de passage identifiés au § 7.3 du LOT-1R ; le moteur ne voit toujours ni pixel ni vue.

Non retenu : une scène 3D Godot. Elle changerait d'architecture de rendu sans besoin démontré au stade I2 (CLAUDE.md, § 2) ; la décision reste ouverte au propriétaire pour la suite.

## 4. Référence Kowlting et comparaison

### 4.1 Exécution de Kowlting **[EXÉCUTÉ ET RÉUSSI]**

- Dépôt `mengpo1/kowlting`, clone local en lecture seule, `HEAD` = `05eed1ebb4bd532c79fb324e47ee85848e7f4ca4` ; `git status --short` y rend 0 ligne avant et après.
- Lancé avec LÖVE 11.5 sous Xvfb (`love .`), sans son ; entrées par `xdotool`, captures par `import -window`. Fenêtre de Kowlting : 680 × 608 (plateau + bandeau de 120 px, `conf.lua`).
- Captures de référence : départ, sélection d'un personnage (clic sur sa case au sol), rotation de la vue par E.
- Le dépôt Kowlting ne contient aucune capture versionnée ; ces trois captures sont donc produites pour ce lot.

### 4.2 Comparaison **[INSPECTÉ SEULEMENT : jugement du coordinateur, pas une validation]**

Montages : `comparaison-1-selection.png` (Kowlting à gauche, Bastion à droite, sélection et zone verte), `comparaison-2-rotation.png` (vue tournée), `comparaison-3-avant-apres.png` (présentation refusée du LOT-1R à gauche, nouvelle présentation à droite, même action : P1 vers (4,2)).

| Critère | Kowlting | Bastion après l'addendum | Écart |
|---|---|---|---|
| Perspective | isométrie 2:1, losanges, observateur au sud-est, quatre orientations | identique : 2:1, même convention de hauteur (une case de haut = la largeur du losange), mêmes quarts de tour Q/E | aucun de principe |
| Volumes du décor | cases pleines, cubes de brique ombrés (dessus 1,00, faces 0,74 et 0,52), contour sombre | cubes et ombrage identiques ; murs de **bord** de case en prismes minces (les murs de Bastion sont des bords, ceux de Kowlting des cases) | murs minces, imposés par le moteur de Bastion |
| Personnages | silhouettes plates : jambes, torse, tête crème | prismes de l'emprise réelle du moteur : jambes, torse, tête crème, nez sombre pour la face ; hauteurs réelles (1 800 mm = 1,2 case) | volumes pleins et non plats ; nez ajouté ; gabarits larges (H1, P5, P6) visibles |
| Corps | dalle basse (0,08 case) | idem, dans la couleur de corps du camp | aucun |
| Repères | boîte filaire jaune de sélection, boîte crème de survol, zone verte, murs qui masquent la case survolée atténués | idem, mêmes couleurs et mêmes alphas | atténuation étendue : volumes placés devant une unité connue, même sans survol ; unités Hostiles et Neutres placées devant la case survolée ou la sélection |
| Organisation de l'interface | message en haut à gauche, DEBUG en haut, bandeau bas de 120 px : blocs latéraux bleus, icônes centrales, ▶| de fin de tour | même plan ; à gauche identité, état, posture ; au centre ▶| « Fin de tour » et cinq boutons de vue ; à droite TU et Énergie avec jauges | blocs de 320 px au lieu de 224 ; jauges ajoutées ; boutons de vue au lieu des icônes d'inventaire |
| Lisibilité | police 18, peu de texte | police 18 ; texte de débogage masqué ; invite quand rien n'est sélectionné | fenêtre 1 280 × 900 au lieu de 680 × 608 |
| Identité visuelle | fond noir, sol gris bleuté, rouge brique, jaune, cramoisi | même palette, valeur par valeur (§ 6.1) ; neutre bleu hérité du LOT-1R (Kowlting n'a pas de camp neutre) | teintes inventées listées au § 13 |

## 5. Fichiers

Tous sous `src/Bastion.Client.Godot/`, sauf mention.

| Fichier | État | Rôle |
|---|---|---|
| `ViewProjection.cs` | nouveau, 167 l. | projection pure mm → pixels et inverse au sol : quatre orientations, zoom borné [32, 480] px par case, panoramique, cadrage ; seul type Godot employé : `Vector2` |
| `BattleBoard.cs` | nouveau, 724 l. | dessin du plateau : tri du peintre, palette, prismes à faces visibles, unités, repères, atténuation, étiquettes, boussole ; `PickAt` (case visée par un point) ; `LastPainted` (unités réellement peintes, lues par le contrôle fumée) |
| `BattleInterface.cs` | nouveau, 630 l. | `CanvasLayer` : message, indicateur de tour, DEBUG, panneau de débogage, bandeau, pictogrammes dessinés par code ; ne décide rien |
| `WindowSetup.cs` | nouveau, 91 l. | adaptation de la fenêtre à l'écran, une fois ; calcul pur `Compute` |
| `*.cs.uid` (4) | nouveaux | identifiants générés par Godot pour les quatre scripts (texte) |
| `BattleScene.cs` | réécrit, 692 l. | orchestration : scénarios, entrées, appels au moteur, rafraîchissement ; l'ancien texte du panneau reste produit à l'identique |
| `BattleSmokeTest.cs` | modifié, 1 038 l. | clics visés par la projection ; partie « présentation » (34 contrôles) |
| `Battle.tscn` | modifié | nœuds `Hud` et `Journal` retirés : ils sont construits dans le panneau de débogage |
| `PrototypeScene.cs` | +1 ligne | `WindowSetup.AdaptOnce();` |
| `project.godot` | modifié | fenêtre 1 280 × 900, `canvas_items`, `expand` |
| `README.md` | modifié | présentation, commandes, validation manuelle, contrôle fumée de la présentation |
| `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-ADDENDUM-2-transcription.md` | nouveau | archive de l'addendum |
| `docs/mandates/README.md` | +1 ligne | index de l'addendum, SHA-256 |
| `docs/reviews/LOT-1R-ADDENDUM-2-*` | nouveaux | ce rapport, la relecture, les captures |

`SmokeTest.cs` n'est pas modifié. `git diff --stat` sur `src/Bastion.Simulation`, `tests`, `.github`, `scripts`, `.claude`, `CLAUDE.md`, `docs/gameplay`, `docs/decisions`, `docs/references` : vide (§ 8).

## 6. Conception

### 6.1 Valeurs reprises de Kowlting

Réécrites en C#, chacune nommée avec la constante Kowlting d'origine en commentaire (`plateau.lua`, `interface.lua`) :
- couleurs : sol, zone, brique et son contour, filets, Joueur, adversaire, tête, curseur, sélection, chemin, corps ;
- ombrage des faces : 0,74 et 0,52 ;
- hauteurs : mur 0,95 case, curseur 1,00, corps 0,08 ;
- atténuation : alpha 0,32, contour 0,55 ;
- proportions : haut des jambes 0,42 de la hauteur ;
- interface : police 18, bandeau 120 px et marge 8, icônes 48 et écart 16, couleur des boutons, voile, texte éteint, bouton DEBUG 80 × 36, pictogramme ▶|.

Les écarts sont justifiés dans le rapport du producteur et résumés au § 4.2 et au § 13.

### 6.2 Plateau

- **Tri du peintre :** le sol d'abord (losanges, filets, trace), puis les volumes par profondeur projetée du centre de leur empreinte, puis par rang (obstacle, mur, corps, unité, sélection, survol).
- **Prismes :** seules les faces visibles sont peintes, ombrées comme Kowlting, avec un contour sombre.
- **Unités :** emprise orientée du moteur ; une agenouillée est plus basse, une couchée est une dalle, une inapte est ternie.
- **H2**, cachée au Joueur, n'est jamais dessinée : le plateau ne lit que la vue du camp Joueur, comme avant.

### 6.3 Clic et survol

- Seules les silhouettes des **soldats du Joueur**, ni morts ni inconscients, retiennent le clic : ce sont les seules unités sélectionnables. Le soldat dessiné le plus devant l'emporte.
- Partout ailleurs, le clic vise la **case du sol** sous le pointeur, comme dans Kowlting, même à travers une unité Hostile ou Neutre ou sur un corps.
- **Atténuation**, avec les deux alphas de Kowlting :
  - cubes et murs placés devant la case survolée ou devant une unité connue, corps compris ;
  - unités non-Joueur placées devant la case survolée ou l'unité sélectionnée.
- Le relâchement du clic sur la même case, le clic droit et le message « Clic hors de la carte » sont inchangés. Hors de la carte, l'enfoncement et le relâchement sont comparés sur la case brute, non bornée, comme en I2 : un glissé entre deux cases brutes différentes ne fait rien.
- Le survol s'efface quand le pointeur passe sur le bandeau, le panneau de débogage ou le bouton DEBUG.
- Le bandeau, le panneau de débogage et DEBUG retiennent la souris ; le message et l'indicateur la laissent passer au plateau.

Cette règle de clic et cette atténuation viennent d'une retouche demandée par le coordinateur au vu des premières captures. Deux défauts de lisibilité y étaient visibles : le corps H3 était caché à l'ouverture, et H1 masquait entièrement la case (4,2), qu'on ne pouvait viser qu'en tournant la vue.

### 6.4 Fenêtre

- `project.godot` : 1 280 × 900, `canvas_items`, `expand`. L'interface et le plateau suivent la fenêtre ; le plateau se recadre à chaque redimensionnement tant que la vue n'a été ni zoomée ni déplacée.
- `WindowSetup.AdaptOnce()`, appelée une fois par le prototype :
  - taille = base × `ScreenGetScale` ;
  - réduite en gardant les proportions au-delà de 90 % de la zone utilisable ;
  - centrée ; taille minimale 60 % de la base × échelle ;
  - appliquée par la fenêtre racine (`Root.Size`, `MinSize`, `Position`).
- Rien n'est lu de l'écran en mode headless, ni pendant le contrôle fumée. En headless, la fenêtre racine virtuelle reçoit seulement la taille de base. Sans cela, elle mesure 64 × 64, l'étirement réduit la toile au vingtième, et les clics du prototype tombent hors de la carte.

### 6.5 Commandes

| Entrée | Effet |
|---|---|
| clic gauche, clic droit, **T**, **R**, **5** à **8**, **Échap** | comme avant |
| bouton **Fin de tour** | même méthode que T |
| **Q** / **E**, boutons ↺ ↻ | quart de tour à gauche / à droite |
| molette, pincement, + / − du pavé numérique, boutons loupe | zoom (vers le pointeur pour la molette et le pincement) |
| clic milieu glissé, défilement à deux doigts, flèches | panoramique |
| **Origine** | recadrage |
| **F11**, bouton plein écran | plein écran |
| bouton **DEBUG** (seul) | panneau de débogage ; **F3** ne fait rien |

Le « - » de la rangée des chiffres est la touche 6 d'un clavier AZERTY : il ne zoome pas. Au survol, une légende courte nomme le bouton de vue (« Zoom avant », « Tourner à gauche (Q) »…) ; l'infobulle native donne le texte complet, avec les touches du pavé numérique.

**F3 n'est pas liée.** Kowlting l'a retirée par la deuxième révision de sa décision DEC-CLAVIER, sur le mot de son auteur : « Le debug doit être activé et désactivé uniquement par clic sur DEBUG. F3 ne produit plus aucun effet. » La première version de ce lot liait F3 ; le relecteur a signalé l'écart (m6) et la touche est retirée. Sous macOS, F3 et F11 sont de plus réservées par défaut au système (Mission Control, Afficher le bureau) **[NON VÉRIFIÉ]** : le bouton plein écran du bandeau ne dépend pas de F11.

**Portables Mac** : Origine s'obtient par Fn+← ; le zoom au clavier demande le pavé numérique ; à défaut, le pincement, la molette ou les boutons du bandeau.

## 7. Contrôle fumée : bilan

| | Avant (LOT-1R) | Après |
|---|---|---|
| Lignes `SMOKE OK` en headless | 185 | **219** |
| dont antérieures, identiques mot pour mot et dans le même ordre | 185 | **185** |
| Contrôles de présentation ajoutés | — | **34** |
| Antérieurs retirés, antérieurs modifiés | — | **0**, **0** |

- **Méthode des clics changée, sans changement de description :** chaque clic de la scène de bataille vise désormais un point rendu par la projection, dont `PickAt` confirme qu'il désigne la case voulue. Les contrôles qui cliquent H1, H2, (4,2) et les autres cases rendent donc les mêmes résultats du moteur, avec les mêmes descriptions.
- **Les 34 contrôles de présentation couvrent :**
  - la fenêtre de base et l'étirement ; le calcul de l'adaptation sur trois écrans types, dont un Retina d'échelle 2 ;
  - le débogage masqué au chargement, ouvert et fermé par le bouton DEBUG, F3 sans effet, avec le panneau et le journal tenus à jour ;
  - l'indicateur de tour ; le bandeau sans sélection (invite), puis avec P2 à pleines ressources, puis avec P1 entamée (TU 52 / 60, Énergie 96 / 100, valeur et maximum des jauges comparés à la vue du moteur) ;
  - les filtres de souris ; un clic sur le bandeau sans effet sur le plateau ;
  - le clic milieu glissé, qui doit déplacer la vue ; Origine ; le bouton Fin de tour, au même effet que T et que le moteur ;
  - Q, puis E et E, chacun suivi d'une sélection et d'une marche visées par la projection ;
  - un glissé gauche entre deux points hors de la carte, sans effet, comme en I2 ;
  - le zoom à la molette vers le pointeur, suivi d'une sélection et d'une marche ; pincement, deux doigts, flèches et + du pavé, suivis d'une sélection ;
  - les cinq boutons de vue cliqués (orientation, taille des cases, bascules du plein écran demandées) ; la touche F11 ;
  - les légendes courtes au survol des boutons de vue, dont la largeur mesurée doit tenir entre « Fin de tour » et le bloc Ressources ;
  - l'atténuation sans survol, au survol de (2,3) et de (6,0), avec trois ensembles attendus explicites ; le survol de (4,2) derrière H1 : la case du sol est visée, H1 seule est atténuée ;
  - le survol d'une unité ; l'effacement du survol quand le pointeur passe sur le bandeau ou sur DEBUG ;
  - l'indicateur de suspension de la variante 6 ; Échap.
- **Garde « H2 jamais dessinée »** (bataille principale) : les contrôles antérieurs lisent désormais `BattleBoard.LastPainted`, la liste des unités réellement peintes. Avant la correction M1 (§ 9), ils lisaient une liste que le nouveau dessin n'utilisait plus.
- Sous Xvfb : 355 lignes `SMOKE OK` (219 + 136 captures). Hors captures, les lignes sont identiques à celles de l'exécution headless.

## 8. Commandes et relevés

### 8.1 Validation finale du coordinateur (état livré) **[EXÉCUTÉ ET RÉUSSI]**

Depuis la racine du dépôt, une commande à la fois, sur l'arbre de travail livré, après la dernière modification du code. `GODOT` : Godot 4.7.2 stable mono officiel (`4.7.2.stable.mono.official.ed1daf0bf`).

| # | Commande | Code | Relevé |
|---|---|---:|---|
| 0 | `git fetch origin main claude/lot-1r-i2-deplacements-multi-unites` | 0 | `origin/main` = `9d02c8a…`, inchangé ; branche distante = HEAD = `7119afb…` |
| 1 | `dotnet build` | 0 | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | 0 | **329 réussis sur 329**, 0 échec ; 1 min 3 s |
| 3 | `dotnet format --verify-no-changes` | 0 | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | 0 | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet restore src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | 0 | restauration faite |
| 6 | `dotnet build <client> --configuration Release --no-restore` | 0 | 0 avertissement, 0 erreur |
| 7 | `dotnet build <client> --no-restore` (Debug) | 0 | 0 avertissement, 0 erreur |
| 8 | `dotnet format <client> --verify-no-changes --no-restore` | 0 | aucune sortie |
| 9 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | **219 « SMOKE OK »**, 0 « ÉCHEC », 0 « EXCEPTION », aucune ligne `ERROR` ni `WARNING`, « SMOKE : RÉUSSITE » ; 8 s |
| 10 | `diff` des 185 premières lignes « SMOKE OK » avec celles de la base (HEAD `7119afb`) | 0 | vide |
| 11 | lancement ordinaire sous Xvfb, écrans virtuels 1 920 × 1 080 et 1 280 × 900 (§ 8.2) | 0 | fenêtres 1 280 × 900 en (320, 90) et 1 152 × 810 en (64, 45) |
| 12 | `git diff --stat -- src/Bastion.Simulation tests .github scripts .claude CLAUDE.md docs/gameplay docs/decisions docs/references` | 0 | vide |

Le producteur et le relecteur ont aussi exécuté le contrôle fumée sous Xvfb avec captures (355 « SMOKE OK », code 0) ; le relecteur a constaté ses captures identiques au pixel près à celles du producteur.

### 8.2 Lancement ordinaire, hors contrôle fumée, sous Xvfb

Le contrôle fumée n'exerce pas l'adaptation de la fenêtre. Godot est donc lancé sans `--smoke-test` sous Xvfb, sans gestionnaire de fenêtres, avec les touches 5 puis 8 envoyées par `xdotool`.
- **[EXÉCUTÉ ET ÉCHOUÉ]** Première version du producteur : la fenêtre du système passait à 1 152 × 810, mais la toile de Godot restait à 1 280 × 900. Le haut de l'interface et la droite des ressources étaient coupés. Cause : `DisplayServer.WindowSetSize` ne prévient pas la fenêtre racine.
- **Correction :** passage par `Root.Size`, `Root.MinSize`, `Root.Position`.
- **[EXÉCUTÉ ET RÉUSSI]** Après correction, par le producteur, le relecteur et le coordinateur :
  - écran virtuel 1 920 × 1 080 : fenêtre 1 280 × 900 en (320, 90) ;
  - écran virtuel 1 280 × 900 : fenêtre 1 152 × 810 en (64, 45), interface entière à l'échelle 0,9 ;
  - écran virtuel 1 024 × 768 (relecteur) : fenêtre 922 × 648 en (51, 60) ;
  - redimensionnements externes (600 × 400, 700 × 500, 1 240 × 560) : la mise en page suit.
- **[NON VÉRIFIÉ]** La taille minimale : sans gestionnaire de fenêtres, X ne l'impose pas. Le passage réel en plein écran n'est pas observé non plus.

## 9. Relecture indépendante

Rapport complet : `docs/reviews/LOT-1R-ADDENDUM-2-PRESENTATION-ERGONOMIE-RELECTURE.md`. Le relecteur est un agent distinct du producteur et du coordinateur. Il n'a rien écrit dans le dépôt ; ses sabotages ont été faits dans des copies jetables.

**Première relecture : favorable sous réserve.** 22 sabotages : 15 détectés, 7 non détectés (S04, S05, S12, S15, S20, S21, S22). Le texte de la relecture annonce « 16 détectés et 6 non détectés », mais son tableau et sa propre liste en comptent 15 et 7 : erreur de total, recomptée par le coordinateur.
- **M1, majeur, corrigé.** La garde « H2 jamais dessinée » vérifiait une liste que le nouveau dessin n'utilisait plus : un plateau peint depuis la vue Hostile passait 213 sur 213. Désormais le plateau enregistre les unités qu'il peint réellement, et ce sabotage est détecté.
- **M2, majeur, soumis au propriétaire (§ 13, point 2).** Un clic sur la silhouette d'une unité Hostile ou Neutre vise la case du sol qu'elle masque. Inchangé : c'est le comportement de Kowlting.
- **Mineurs, tous corrigés :**
  - m1 : bandeau vérifié sur une unité entamée ;
  - m2 : boutons de vue cliqués par le contrôle fumée ;
  - m3 : survol effacé à l'entrée du bouton DEBUG, et contrôlé ;
  - m4 : écart à I2 hors de la carte, un glissé entre deux points hors carte comptait comme un clic ; sémantique de HEAD rétablie ;
  - m5 : infobulles du zoom, « − du pavé numérique » ;
  - m6 : F3 retirée (§ 6.5).
- **Remarques traitées** : icônes de rotation redessinées (pointe en haut, vers la gauche ou la droite) ; deux commentaires et trois phrases du README corrigés ; le contrôle du clic milieu glissé vérifie lui-même le déplacement de la vue.
- **Défaut introduit par la correction m5, puis corrigé** : la légende « Vue » reprenait le texte, devenu long, de l'infobulle et chevauchait « Fin de tour ». Les légendes sont maintenant courtes, et un contrôle mesure leur largeur.

**Relecture ciblée : favorable.**
- 16 sabotages et un témoin, 13 détectés. Le texte dit « 17 sabotages et un témoin » : son tableau compte 17 lignes, témoin compris.
- Les sept sabotages qui passaient inaperçus à la première relecture sont détectés. Aucune régression dans le diff des corrections.
- Non détectés : S22b et S24b (ci-dessous), et S29.
- Constat mineur m-a : la touche F11 n'était couverte par aucun contrôle (S29). Le contrôle a été ajouté ; le relecteur a vérifié que S29 est désormais détecté. **Avis favorable.**

**Restent, sans correction :**
- S22b : le compteur de plein écran prouve la demande de bascule, pas le changement de mode : c'est inhérent au mode headless, et le relecteur le juge acceptable ;
- S24b : le message du clic sur place hors de la carte n'a pas de contrôle dans la bataille ; ce manque est antérieur à HEAD.

## 10. CI

Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot adressé au propriétaire. La CI exécute le contrôle fumée headless ; elle ne juge pas les captures.

## 11. Captures

Dossier `docs/reviews/LOT-1R-ADDENDUM-2-CAPTURES/`.
- Les captures de Bastion viennent du contrôle fumée sous Xvfb : écran virtuel de 1 280 × 900, rendu OpenGL 3 logiciel de Mesa, état livré.
- Les deux captures de fenêtre viennent du lancement ordinaire du coordinateur (§ 8.2).
- Les captures de Kowlting viennent du § 4.1.
- Les PNG de Bastion et les montages sont recompressés pour le dépôt, en palette de 256 couleurs sans tramage. Les originaux sont conservés hors dépôt (§ 15).

| Fichier | Montre |
|---|---|
| `kowlting-01-depart.png` | Kowlting au départ |
| `kowlting-04-selection.png` | Kowlting, personnage sélectionné, zone verte |
| `kowlting-05-rotation-e.png` | Kowlting, vue tournée par E |
| `comparaison-1-selection.png` | Kowlting et Bastion côte à côte, sélection |
| `comparaison-2-rotation.png` | Kowlting et Bastion côte à côte, vue tournée |
| `comparaison-3-avant-apres.png` | présentation refusée du LOT-1R et nouvelle présentation, P1 vers (4,2) |
| `bastion-fenetre-ecran-1920x1080.png` | lancement ordinaire, écran de 1 920 × 1 080 : fenêtre de 1 280 × 900 centrée |
| `bastion-fenetre-ecran-1280x900.png` | lancement ordinaire, écran de 1 280 × 900 : fenêtre réduite à 1 152 × 810 |
| `bastion-18-i2-touche-8.png` | ouverture de la bataille de marche, rien de sélectionné |
| `bastion-19-i2-clic-p2.png` | P2 sélectionnée, zone verte, bandeau rempli |
| `bastion-20-i2-marche-corps.png` | P2 traverse le corps H3, trace rose, TU 52 / 60 |
| `bastion-25-i2-marche-diagonale.png` | P1 en (4,2), pas diagonal par le passage S ; H1, devant, atténuée |
| `bastion-26-i2-hors-zone.png` | refus « destination hors de la zone atteignable » |
| `bastion-42-debug-ouvert.png` | panneau de débogage ouvert |
| `bastion-55-vue-tournee.png` | vue tournée d'un quart de tour |
| `bastion-63-vue-zoomee.png` | vue zoomée vers le pointeur |
| `bastion-79-legende-zoom-avant.png` | survol du bouton de zoom avant : légende courte « Zoom avant » |
| `bastion-88-survol-derriere-h1.png` | survol de (4,2) derrière H1, atténuée |
| `bastion-08-variante-6-touche-t.png` | bataille suspendue (variante 6), indicateur cramoisi |
| `bastion-94-presentation-touche-echap.png` | retour au prototype par Échap |

## 12. Limites et non vérifié

- **[NON VÉRIFIÉ]** macOS, écran Retina, Windows, écran réel : aucun essai par Claude Code. L'échelle Retina n'est vérifiée que par le calcul pur (`Compute`, échelle 2). L'unité de `ScreenGetUsableRect` sous macOS (points ou pixels) n'est pas constatée.
- **[NON VÉRIFIÉ]** Souris, pavé tactile et clavier physiques. Clics, molette, pincement et défilement à deux doigts sont simulés. Le sens et l'amplitude du défilement à deux doigts restent à essayer.
- **[NON VÉRIFIÉ]** Le passage réel en plein écran : seules les bascules demandées par F11 et par le bouton sont comptées.
- **[NON VÉRIFIÉ]** La taille minimale de la fenêtre (§ 8.2) et l'affichage des infobulles natives (seul leur texte est contrôlé).
- **[INSPECTÉ SEULEMENT]** Tri du peintre : correct sur toutes les captures regardées, non démontré pour toutes les dispositions de grandes empreintes voisines.
- **[INSPECTÉ SEULEMENT]** Le test de masquage ne regarde que l'axe de la case d'une unité. Une longue emprise peut rester partiellement cachée par un volume qui n'en couvre pas l'axe.
- **[INSPECTÉ SEULEMENT]** Dans l'orientation initiale de la bataille de marche, la case infranchissable (3,4) et le mur est de (2,5) sont atténués en permanence, parce qu'ils sont placés devant des unités connues.
- Le prototype (scénarios 1 à 4) garde sa vue du dessus : dans la fenêtre de 1 280 × 900, son contenu occupe le coin supérieur gauche. Le mandat vise la présentation de la bataille ; le prototype n'est pas retouché.
- La CI n'exécute que le contrôle fumée headless : elle ne regarde pas les captures.

## 13. Points à décider par le propriétaire

1. **Jugement visuel et ergonomique** : captures du § 11, en priorité les trois montages de comparaison, `bastion-19`, `bastion-20`, `bastion-25` et la capture de fenêtre 1 920 × 1 080.
2. **Clic à travers une unité Hostile ou Neutre** (constat M2 du relecteur). Un clic sur la silhouette d'une unité non-Joueur vise la case du sol sous le pointeur, souvent une case cachée derrière elle. Avec un soldat sélectionné et une case verte, c'est une marche, qui coûte des TU et ne s'annule pas. Au LOT-1R, en vue du dessus, le même geste visait la case de l'unité et donnait un refus. La boîte de survol et l'atténuation de l'unité montrent la case visée avant le clic. C'est le comportement de Kowlting, où le clic vise toujours le sol. Options :
   - (a) **garder ce comportement** (état livré) ;
   - (b) donner la priorité du clic à toutes les silhouettes : un clic sur une unité vise sa case ; les cases cachées s'atteignent en tournant la vue ;
   - (c) une règle intermédiaire, par exemple la priorité aux silhouettes non-Joueur seulement quand un soldat est sélectionné.
3. **Volumes translucides en permanence** : pour que le corps H3 se voie dès l'ouverture, les cubes et murs placés devant une unité connue sont atténués, même sans survol. Dans l'orientation initiale, la case (3,4) et le mur est de (2,5) restent donc translucides. Kowlting n'atténue que les murs qui masquent la case survolée ; sans survol, aucun (`rendu.murs_genants`, `plateau.lua`). À garder ?
4. **Couleur de la trace** : rose, la seule couleur de chemin de Kowlting (chemin ennemi), reprise pour le chemin du Joueur comme au LOT-1R. À garder ?
5. **Teintes sans équivalent Kowlting** : inventées ici, jauges TU verte et énergie ambre, fond du bandeau, contours du Neutre, nez ; héritées du LOT-1R, Neutre bleu, teintes d'inaptitude et d'inconscience.
6. **Formes** : le nez sombre des têtes rappelle un « Pac-Man » ; H1, grand gabarit, ressemble à une brique sur pattes ; les corps couchés en diagonale se lisent parfois comme des panneaux debout.
7. **Bandeau** : blocs de 320 px au lieu des 224 de Kowlting, pour loger l'identité, l'état, la posture et deux jauges. Le texte devient petit dans une fenêtre réduite (922 × 648 sur un écran de 1 024 × 768).
8. **Étiquettes** peintes au-dessus de tout : l'identifiant d'une unité peut se superposer à une autre (« H1 » sur P1 dans `bastion-25`).
9. **Vue** : Origine et R gardent la rotation ; Origine doit-elle aussi remettre l'orientation initiale ? Il n'existe pas de bouton de recadrage, seulement la touche Origine. Kowlting a aussi une vue du dessus (touche O), non demandée ici.
10. **Clavier** : F3 retirée pour suivre DEC-CLAVIER de Kowlting (§ 6.5), réversible ; la touche T est gardée à côté du bouton Fin de tour, alors que DEC-CLAVIER exclut toute action de jeu au clavier : T, R et 5 à 8 viennent des tranches I1 et I2 validées et ne sont pas touchées.
11. **Rose des vents** : « W » plutôt que « O », par cohérence avec le texte du panneau (N, E, S, W).
12. **Prototype** (scénarios 1 à 4) : laissé en vue du dessus, dans le coin supérieur gauche de la fenêtre agrandie.
13. **Rendu 3D Godot** : non retenu à ce stade (§ 3.2) ; à reconsidérer, le cas échéant, avec les étages.
14. **Légende des boutons de vue** : la légende courte s'affiche centrée sous le groupe des cinq boutons, pas sous le bouton survolé (remarque R-d du relecteur, qui y voit un choix de présentation et non un défaut).

## 14. Essai manuel : lancement et procédure

### 14.1 Lancement

Prérequis : SDK .NET 10 et Godot 4.7.2 stable **.NET** (README du client, « Prérequis »).

**macOS.** Rien n'a été exécuté par Claude Code sous macOS. Avec l'application officielle `Godot_mono.app` 4.7.2 dans `/Applications` (chemin non vérifié) :

1. Récupérer la branche, depuis la racine du dépôt :

   ```bash
   git fetch origin claude/lot-1r-i2-deplacements-multi-unites
   ```

   ```bash
   git checkout claude/lot-1r-i2-deplacements-multi-unites
   ```

   ```bash
   git pull --ff-only origin claude/lot-1r-i2-deplacements-multi-unites
   ```

2. Compiler le client :

   ```bash
   dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
   ```

3. Désigner Godot :

   ```bash
   GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
   ```

4. Lancer le prototype dans une fenêtre :

   ```bash
   "$GODOT" --path src/Bastion.Client.Godot
   ```

On peut aussi ouvrir `src/Bastion.Client.Godot/project.godot` dans l'éditeur Godot et lancer le projet.

**Linux.** Exécuté par Claude Code : compilation, contrôle fumée headless, contrôle fumée sous Xvfb avec captures, lancement ordinaire sous Xvfb. Non essayé : une fenêtre sur un écran réel. Mêmes étapes 1 et 2, puis, `GODOT` désignant `Godot_v4.7.2-stable_mono_linux.x86_64` :

```bash
"$GODOT" --path src/Bastion.Client.Godot
```

Contrôle fumée sans affichage (exécuté, code 0) :

```bash
timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test
```

### 14.2 Procédure courte

Dans le prototype, appuyer sur **5**, puis sur **8** : la bataille de marche s'ouvre en vue isométrique, au tour 1, phase Joueur.

1. **Fenêtre** : elle doit occuper une part confortable de l'écran, sans déborder, et rester nette. La redimensionner : le plateau et le bandeau suivent. **F11** : plein écran.
2. **Lecture** : sans sélection, le bandeau invite à cliquer un soldat jaune. Le débogage est masqué.
3. Cliquer sur **P2** : boîte jaune, zone verte ; le bandeau montre « P2 — Joueur », « État : consciente apte », « Posture : debout », TU 60 / 60, Énergie 100 / 100.
4. Cliquer sur **(2,3)** : P2 traverse le corps H3 ; trace rose ; TU 52 / 60.
5. Cliquer sur **P1**, puis sur **(3,1)**, puis sur **(4,2)**, derrière H1 : H1 devient transparente au survol ; P1 fait un pas diagonal.
6. Cliquer sur **(5,4)** : refus, rien ne bouge.
7. **Vue** : **Q** / **E** tournent la vue ; molette ou pincement zooment ; clic milieu glissé, deux doigts ou flèches déplacent ; **Origine** recadre. Après chaque changement, sélectionner et faire marcher un soldat.
8. Bouton **Fin de tour** : « Tour 2 — Phase du Joueur ».
9. Bouton **DEBUG** : l'ancien panneau, le journal et la légende apparaissent à droite ; un second clic les masque.
10. **R**, **5**, **6**, **7**, **Échap** : comme avant.

Les essais fonctionnels d'I2 (P3 refusée, P4 à court de TU, contact P5-P6) se refont comme au § 13.2 du rapport du LOT-1R ; la procédure complète, en 12 étapes, est dans la section « Bataille de marche » du README du client.

**À juger en priorité :** taille et netteté de la fenêtre sur le Mac, lisibilité du bandeau, perspective et volumes, confort du zoom, de la rotation et du défilement au pavé tactile.

## 15. Pièces conservées hors dépôt

Dans le dossier de travail de la session, non versionné :
- rapport du producteur, avec le relevé ligne à ligne des valeurs de Kowlting et les écarts ;
- sorties brutes des commandes du producteur, du relecteur et du coordinateur ;
- série complète des 136 captures du contrôle fumée, captures de fenêtre, captures de Kowlting ;
- copies jetables du dépôt employées par le producteur et le relecteur pour leurs sabotages, avec leurs scripts et leurs sorties.
