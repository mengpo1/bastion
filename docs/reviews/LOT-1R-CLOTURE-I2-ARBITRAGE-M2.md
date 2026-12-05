# Bastion — LOT-1R : clôture d'I2 et arbitrage M2

**Suite (5 décembre 2026) :** la PR nº 39 a été fusionnée dans `main` (commit `9226cf893a3cafd4b31527c0af85b09d374151b7`). Le mandat LOT-1S (`docs/mandates/BASTION-MANDAT-LOT-1S-v1.0-transcription.md`, §1) consigne la validation par le propriétaire des six essais fonctionnels d'I2, des huit essais graphiques et ergonomiques, de la présentation inspirée de Kowlting comme base de développement, de l'arbitrage M2 (option B) et de la **règle de sélection et de survol à trois niveaux** : le point 1 du § 10 est donc accepté tel que décrit au § 2.3. Le mandat précise que cette règle concerne les modes actuels de sélection et de déplacement et ne préjuge pas des futures modalités de ciblage, de combat ou d'interaction. Le contenu ci-dessous n'est pas modifié.

**Date :** 5 décembre 2026.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-CLOTURE-I2-M2-transcription.md`. C'est le message du propriétaire du 5 décembre 2026 à 16:12:28 UTC, transcrit mécaniquement et indexé dans `docs/mandates/README.md` avec son empreinte SHA-256 (`ce17ff21…`).

**Branche :** `claude/lot-1r-i2-deplacements-multi-unites`, existante, publiée dans la PR [mengpo1/bastion#39](https://github.com/mengpo1/bastion/pull/39).
- État de départ : `e55eb9a13fba53ea96a87ee07aec7a3533c53f16`, commit de l'addendum nº 2.
- `git fetch origin main` au démarrage : `origin/main` = `9d02c8ae674991df98867412ac48ec4660fb17d4`, inchangé.

**Rapports précédents :**
- `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES.md`, la tranche I2 ;
- `docs/reviews/LOT-1R-ADDENDUM-2-PRESENTATION-ERGONOMIE.md`, la présentation.

Chacun reçoit en tête un renvoi vers le présent rapport ; leur contenu n'est pas modifié.

**Relecture indépendante :** `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2-RELECTURE.md`.

**Captures :** `docs/reviews/LOT-1R-CLOTURE-I2-M2-CAPTURES/` (§ 8).

Quatre états sont distingués et jamais mélangés : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

## 1. Validation du propriétaire (consignée)

D'après le mandat :
- **Huit essais manuels du correctif graphique, satisfaisants :**
  - taille et netteté de la fenêtre ;
  - direction graphique Kowlting ;
  - lisibilité des personnages et du terrain ;
  - interface et bandeau inférieur ;
  - zoom, rotation et déplacement de la caméra ;
  - plein écran (F11) ;
  - sélection et déplacements des soldats ;
  - ergonomie générale.
- Aucune observation complémentaire.
- **Les six essais fonctionnels d'I2 restent validés** : ceux du § 13.2 du rapport du LOT-1R, acceptés dans le message de l'addendum nº 2.
- **Direction graphique :** la présentation inspirée de Kowlting est validée comme **base de développement**. Ce n'est pas une direction artistique définitive.
- **Autres observations** du § 13 du rapport de l'addendum nº 2 : aucune correction dans ce lot.
- **M2 : option B.**

Ces validations sont consignées ici, dans le rapport du lot. Rien n'est inscrit dans les registres (`docs/gameplay/`, `docs/decisions/`, `docs/references/`) : le mandat ne le demande pas, et M2 est une règle de l'interface, pas une mécanique de jeu.

## 2. Décision M2 (option B) et mise en œuvre

### 2.1 Ce que dit le mandat

- La silhouette d'une unité visible, quel que soit son camp, est prioritaire sur le terrain situé derrière elle lors d'un clic.
- Un clic sur une unité Hostile ou Neutre ne déclenche pas involontairement un déplacement vers une case située derrière elle.
- Le survol et le clic désignent une cible cohérente.
- Les cases masquées restent accessibles en changeant l'orientation de la vue.
- Rien n'est anticipé (combat, interaction) ; les règles de sélection et de déplacement adoptées sont conservées.

### 2.2 Règle appliquée : trois niveaux de priorité

`BattleBoard.PickAt` donne la case visée par un point de l'écran, au clic comme au survol. Il considère toutes les unités peintes dont la silhouette contient le point et retient la plus prioritaire :

1. **un soldat du Joueur ni mort ni inconscient**, seul sélectionnable : comme avant M2, il l'emporte sur toute autre unité, même dessinée devant lui ;
2. **toute autre unité peinte**, quel que soit son camp, son état ou sa posture, **corps compris** : elle l'emporte sur le terrain situé derrière elle ;
3. **le sol** sous le pointeur, quand aucune silhouette ne contient le point.

À priorité égale, l'unité dessinée le plus devant l'emporte. La case visée est celle de l'unité retenue.

Conséquences :
- **Survol et clic** passent tous deux par `PickAt`, chemin inchangé : ils désignent la même case.
- **Clic sur une unité Hostile ou Neutre :**
  - le clic suit le chemin existant de la sélection ; le moteur refuse (« Sélection de H1 refusée : unité d'un autre camp que le Joueur. ») ;
  - aucun ordre de marche n'est soumis, et le client ne recalcule aucune règle ;
  - c'était le comportement du LOT-1R en vue du dessus, où le même geste visait la case de l'unité.
- **Clic sur la dalle d'un corps** : il vise la case du corps. Cette case est traversable ; elle peut donc donner une marche vers elle, et non vers la case cachée derrière le corps.
- **Cases masquées** : dans l'orientation initiale de la bataille de marche, H1 couvre entièrement (4,2). Cette case se vise après un quart de tour (Q ou E). Plusieurs autres cases ont leur centre couvert par une unité : (4,3), (3,1) et (5,4) par H1, (3,0) par H2 et (0,0) par N1. Elles se visent par leur partie dégagée, que la boîte de survol montre, ou en tournant la vue.

### 2.3 Deux points que la décision ne fixait pas, tranchés ici et soumis au propriétaire

La décision fixe la priorité d'une silhouette sur le **terrain** situé derrière elle. Elle ne dit rien de deux cas : le recouvrement de deux unités, et les corps.

**Recouvrement de deux unités : les soldats du Joueur gardent leur priorité.**
- Une première version appliquait « l'unité dessinée le plus devant l'emporte », quel que soit le camp.
- Le relecteur a mesuré l'effet de cette version (constat M-2) : un soldat du Joueur placé derrière une unité d'un autre camp perdait une grande partie de sa surface cliquable, même quand cette unité était translucide.
  - P1 derrière H1 perdait 61 % de sa surface cliquable.
  - Dans l'orientation 1, P6 en perdait 83 % et P5 59 %.
- Le joueur voyait le soldat à travers l'unité, mais son clic donnait « Sélection de H1 refusée ».
- C'était une modification de la sélection que vous avez validée (essai 7, « Sélection et déplacements des soldats »). Or le mandat demande de conserver les règles de sélection adoptées et de n'implémenter que M2.
- La règle retenue garde donc la priorité des soldats du Joueur (niveau 1), telle qu'avant M2. Elle n'ajoute que ce que M2 décide : toute autre silhouette avant le terrain (niveau 2).
- Exemple : au survol, P6 derrière H1 est désignée, et H1 devient translucide.

**Corps : inclus dans la priorité.**
- Une première version les excluait, au motif que leur dalle basse ne masque presque rien.
- Le relecteur y a vu un écart à la lettre du mandat (« une unité visible, quel que soit son camp »), d'effet mesuré infime : environ 2,7 % d'une case (constat m-1).
- La règle retenue suit la lettre, ce qui la rend aussi plus simple : aucun filtre d'état.
- La marche d'I2 à travers le corps H3 est inchangée.

Ces deux choix se renversent en une ligne, `ClickPriority`. Ils sont soumis au propriétaire (§ 10).

### 2.4 Ce qui ne change pas

- Aucune ligne de `src/Bastion.Simulation`, des tests .NET, du harnais ni des registres n'est modifiée.
- La sélection, la zone, la marche, les refus et les tours viennent toujours du moteur, appelé par les mêmes méthodes. Le chemin du clic (`LeftClick`, `SelectAmong`) est inchangé.
- La présentation (atténuation, couleurs, bandeau, vue) est inchangée. Aucune étude graphique n'est engagée.
- Rien n'est anticipé : ni combat, ni ciblage, ni interaction. I3 n'est pas commencée.

## 3. Fichiers

| Fichier | Changement |
|---|---|
| `src/Bastion.Client.Godot/BattleBoard.cs` | `PickAt` : toutes les unités de la vue, clé (priorité, profondeur, rang, index) ; `ClickPriority` remplace `HasClickPriority` ; accesseur `CorpseHeightMm`, que `TopMm` réutilise ; commentaires |
| `src/Bastion.Client.Godot/BattleScene.cs` | commentaire de `PickAt` ; accesseur `CorpseHeightMm` pour le contrôle fumée |
| `src/Bastion.Client.Godot/BattleSmokeTest.cs` | `Walk` tourne la vue quand la destination n'est visable par aucun point, puis la rétablit ; un contrôle de présentation modifié, cinq ajoutés ; auxiliaires `PointOnVolume`, `ClickThrough`, `DepthOf` |
| `src/Bastion.Client.Godot/README.md` | règle de clic, étape 5 de la procédure manuelle, phrase sur les cases au centre couvert, description du contrôle fumée |
| `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-CLOTURE-I2-M2-transcription.md` | archive du mandat (nouveau) |
| `docs/mandates/README.md` | une ligne d'index, avec l'empreinte SHA-256 |
| `docs/reviews/LOT-1R-CLOTURE-I2-*` | ce rapport, la relecture et les captures (nouveaux) |
| `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES.md`, `docs/reviews/LOT-1R-ADDENDUM-2-PRESENTATION-ERGONOMIE.md` | renvoi vers ce rapport en tête ; contenu inchangé |

`SmokeTest.cs` (prototype), `ViewProjection.cs`, `BattleInterface.cs`, `WindowSetup.cs` et `project.godot` ne changent pas.

## 4. Contrôle fumée : bilan

| | Base `e55eb9a` | Après |
|---|---:|---:|
| Lignes « SMOKE OK » en headless | 219 | **224** |
| dont les 185 antérieures à l'addendum nº 2, identiques mot pour mot et dans le même ordre | 185 | **185** |
| Contrôles de présentation | 34 | **39** |

**Les 185 premières lignes** sont identiques : `diff` vide ; SHA-256 `e208b034…dc3d` des deux côtés.
- Leur texte et leurs conditions ne changent pas.
- Cinq d'entre elles visent désormais leur case hors de son centre, parce qu'une unité en couvre le centre : (4,3), (3,1) et (5,4) sous H1, (3,0) sous H2, et (0,0) sous N1. La visée passe toujours par `PickAt`.
- La marche de P1 vers (4,2), que H1 couvre entièrement, se fait dans la vue tournée d'un quart de tour, comme le ferait le joueur. Le contrôle fumée appuie sur Q, vise par `PickAt` et clique, puis appuie sur E. Il lève une exception si l'orientation n'est pas rétablie.

**Contrôles de présentation :**
- **Ligne 204, texte seul.** Sa condition ne change pas. Seul le point de visée qu'elle affiche change : (893, 420) au lieu de (921, 420). Dans l'orientation 3, N1 couvre le centre de (0,2), et aucun soldat du Joueur ne le couvre.
- **Ligne 215, modifiée.** Survol du centre de (4,2) :
  - avant M2 : « la case du sol est visée ; seule H1, placée devant, est atténuée » ;
  - désormais : la silhouette de H1 retient le pointeur, la case de H1 est survolée et H1 n'est pas atténuée par son propre survol ;
  - la même ligne vérifie aussi le survol de la partie dégagée de (4,3) : la case (4,3) est survolée et seule H1, placée devant, est atténuée. C'est la garde de l'atténuation des unités non-Joueur, rétablie après la relecture.
- **Lignes 218 à 222, ajoutées :**

| Ligne | Vérifie |
|---|---|
| 218 | (4,2) n'est visée par aucun point dans l'orientation initiale ; elle l'est après un quart de tour ; E rend l'orientation |
| 219 | sans sélection, dans l'orientation 1, un point de H1 dessinée devant P6 vise P6 au survol comme au clic, et le moteur sélectionne P6 (niveau 1). Dans l'orientation 2, un point de H1 vise H2, dessinée devant elle et placée après elle dans l'ordre de la vue (la plus devant l'emporte à niveau égal) |
| 220 | P1 sélectionnée, clic sur H1 (Hostile) au-dessus de (4,2), case verte cachée derrière : survol et clic visent la case de H1 ; refus du moteur ; P1 immobile, TU, énergie, journal et trace inchangés |
| 221 | même vérification pour N1 (Neutre), par un point de la moitié basse de sa silhouette, au-dessus de (0,0) |
| 222 | un point de la dalle du corps H3 au-dessus de (1,2) vise et survole la case du corps, (1,3) |

**Sous Xvfb** (producteur et relecteur) : 378 « SMOKE OK », soit 224 contrôles et 154 captures. Hors captures, les lignes sont identiques à celles de l'exécution headless.

## 5. Commandes et relevés du coordinateur **[EXÉCUTÉ ET RÉUSSI]**

Exécutées depuis la racine du dépôt, une commande à la fois, sur l'arbre de travail livré, après la dernière modification. `GODOT` désigne Godot 4.7.2 stable mono officiel.

| # | Commande | Code | Relevé |
|---|---|---:|---|
| 0 | `git fetch origin main claude/lot-1r-i2-deplacements-multi-unites` | 0 | `origin/main` = `9d02c8a…`, inchangé ; branche distante = HEAD = `e55eb9a…` |
| 1 | `dotnet build` | 0 | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | 0 | **329 réussis sur 329**, 0 échec ; 61 s |
| 3 | `dotnet format --verify-no-changes` | 0 | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | 0 | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet restore src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | 0 | « All projects are up-to-date for restore. » |
| 6 | `dotnet build <client> --configuration Release --no-restore` | 0 | 0 avertissement, 0 erreur |
| 7 | `dotnet build <client> --no-restore` (Debug) | 0 | 0 avertissement, 0 erreur |
| 8 | `dotnet format <client> --verify-no-changes --no-restore` | 0 | aucune sortie |
| 9 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | **224 « SMOKE OK »**, 0 « ÉCHEC », 0 « EXCEPTION », aucune ligne `ERROR` ni `WARNING`, « SMOKE : RÉUSSITE » ; 9 s |
| 10 | `diff` des 185 premières lignes « SMOKE OK » avec celles de `e55eb9a` | 0 | vide |
| 11 | `diff` complet avec `e55eb9a` | 1 | attendu : ligne 204 (point), ligne 215, lignes 218 à 222 (§ 4) |
| 12 | `git diff --stat` sur `src/Bastion.Simulation`, `tests`, `.github`, `scripts`, `.claude`, `CLAUDE.md`, `docs/gameplay`, `docs/decisions`, `docs/references`, `docs/reviews`, `SmokeTest.cs` | 0 | vide |

La base de comparaison de la ligne 10 est le relevé du contrôle fumée de l'addendum nº 2, exécuté sur l'état publié en `e55eb9a` (219 lignes). Le producteur et le relecteur ont aussi reconstruit cette base par `git archive e55eb9a` et obtenu la même empreinte.

## 6. Relecture indépendante

Rapport complet : `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2-RELECTURE.md`. Le relecteur est un agent distinct du producteur et du coordinateur. Il n'a rien écrit dans le dépôt et a fait ses sabotages dans des copies jetables.

**Première relecture : favorable sous réserve.** 11 sabotages et un témoin ; 6 détectés, 5 non détectés.
- **M-1, majeur, corrigé.** La première version avait remplacé « seule H1 est atténuée » par « aucune unité n'est atténuée ». Plus aucun contrôle n'affirmait l'atténuation des unités Hostiles ou Neutres : un sabotage qui la supprimait passait inaperçu. La garde est rétablie (ligne 215).
- **M-2, majeur, corrigé par la règle à trois niveaux (§ 2.3).** Les soldats du Joueur perdaient une grande partie de leur surface cliquable derrière une unité d'un autre camp. Le relecteur a rectifié ses chiffres dans sa relecture ciblée : la perte de silhouette réelle était de 3 420 pixels pour P1 et de 15 294 pour P6.
- **m-1, mineur, corrigé :** les corps sont inclus dans la priorité.
- **m-2, mineur, en partie corrigé.** Quatre propriétés n'étaient pas gardées. « La plus devant l'emporte » et « toute la silhouette » le sont désormais (lignes 219 et 221).
- **m-3, mineur, corrigé :** la procédure manuelle dit comment viser une case dont le centre est couvert.
- **Remarques traitées :** expression dupliquée de la hauteur des dalles supprimée ; visées décalées des 185 contrôles relevées au § 4.

**Relecture ciblée des corrections : favorable.** 12 sabotages et un témoin ; 8 détectés, 4 non détectés.
- Détectés :
  - l'ancienne règle « Joueur seul » ;
  - les corps exclus ;
  - « la plus devant l'emporte, sans niveaux » ;
  - les niveaux inversés ;
  - la priorité limitée à la moitié haute ;
  - la première unité de la vue au lieu de la plus devant, de deux façons ;
  - l'atténuation des unités supprimée.
- Non détectés, et non corrigés :
  - inconscients exclus (V9), unités non-Joueur inaptes exclues (V10). La bataille de marche n'a aucune unité dans ces états : rien ne peut les garder sans nouveau scénario ;
  - corps du Joueur au niveau des soldats (V11) : elle n'a non plus aucun corps du Joueur ;
  - atténuation des unités placées devant l'unité sélectionnée supprimée (V12) : trou antérieur, déjà présent dans `e55eb9a`.
- La comparaison des clés par `CompareTo` sur le tuple donne les mêmes résultats que l'ancienne comparaison, sur 2 millions de cas, NaN et infinis compris.
- Mesure au pixel : les silhouettes des soldats du Joueur sont de nouveau entièrement cliquables à travers une unité d'un autre camp ; P6 retrouve 18 705 pixels.
- **Remarque r-B :** l'expression « seule unité sélectionnable », pour un soldat ni mort ni inconscient, était imprécise : le moteur refuse aussi un soldat inapte. Le coordinateur l'a remplacée, après la relecture, dans deux commentaires et dans le README. C'est un changement de texte seul, suivi de tous les contrôles du § 5.

Le producteur avait lancé `git fetch origin main` sans qu'on le lui demande : sans effet, `origin/main` est inchangé. Le relecteur a fait un premier lancement de son banc sur une copie non restaurée ; il l'a arrêté, restauré et relancé, sans que le dépôt soit touché.

## 7. CI

Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot adressé au propriétaire et dans la PR nº 39. La CI exécute le contrôle fumée headless ; elle ne juge pas les captures.

## 8. Captures

Dossier `docs/reviews/LOT-1R-CLOTURE-I2-M2-CAPTURES/`.
- Les captures viennent du contrôle fumée sous Xvfb (écran virtuel de 1 280 × 900, rendu OpenGL 3 logiciel de Mesa, état livré).
- Elles sont recompressées pour le dépôt, en palette de 256 couleurs sans tramage. Les originaux sont conservés hors dépôt.

| Fichier | Montre |
|---|---|
| `bataille-25-i2-marche-diagonale-vue-q1.png` | I2 : P1 en (3,1), vue tournée d'un quart de tour, (4,2) dégagée |
| `bataille-26-i2-marche-diagonale.png` | P1 atteint (4,2) par (3,2), trace rose, TU 38 / 60 |
| `bataille-27-i2-marche-diagonale-vue-retour.png` | retour à l'orientation initiale ; H1 translucide devant P1 |
| `bataille-90-survol-derriere-h1.png` | pointeur au centre de (4,2) : boîte de survol et étiquette sur H1, opaque |
| `bataille-91-survol-partie-degagee.png` | survol de (4,3) par sa partie dégagée : H1 translucide devant |
| `bataille-96-m2-vue-q.png`, `bataille-97-m2-vue-q-survol.png`, `bataille-98-m2-vue-e.png` | (4,2) visée après un quart de tour, puis retour à l'orientation initiale |
| `bataille-100-m2-survol-p6-derriere-h1.png` | P6 désignée à travers H1, qui devient translucide |
| `bataille-101-m2-clic-p6-derriere-h1.png` | clic au même point : « Unité P6 sélectionnée. » |
| `bataille-103-m2-survol-h2-devant-h1.png` | orientation 2 : H2, dessinée devant H1, retient le pointeur |
| `bataille-105-m2-clic-p1.png` | P1 sélectionnée, zone verte |
| `bataille-106-m2-clic-h1-survol.png`, `bataille-107-m2-clic-h1.png` | survol de H1 au-dessus de (4,2), puis « Sélection de H1 refusée : unité d'un autre camp que le Joueur. » ; P1 immobile |
| `bataille-108-m2-clic-n1-survol.png`, `bataille-109-m2-clic-n1.png` | même chose pour la Neutre N1 |
| `bataille-110-m2-survol-dalle-h3.png` | dalle du corps H3 : la case du corps (1,3) est survolée |

## 9. Limites et non vérifié

- **[NON VÉRIFIÉ]** macOS, écran réel, souris, pavé tactile et clavier physiques : clics, survol et touches sont simulés.
- **[NON VÉRIFIÉ]** Les inconscients, les unités non-Joueur inaptes et les corps du Joueur suivent la règle par construction. La bataille de marche n'en contient aucun : aucun contrôle ne les garde (§ 6).
- **[NON VÉRIFIÉ]** L'atténuation des unités placées devant l'unité sélectionnée n'est gardée par aucun contrôle. Ce trou est antérieur à ce lot.
- **[INSPECTÉ SEULEMENT]** « Aucun point ne vise (4,2) » repose sur un échantillon de 362 points du losange, et non sur une preuve géométrique.
- **[EXÉCUTÉ ET RÉUSSI dans ce scénario ; NON VÉRIFIÉ en général]** Le relecteur a vérifié qu'aucune case sans unité de la bataille de marche n'est cachée dans les quatre orientations. Ailleurs, une case entourée d'unités hautes pourrait l'être.
- **[INSPECTÉ SEULEMENT]** La silhouette qui retient le clic est l'enveloppe de la boîte d'emprise de l'unité, un peu plus large que la figure peinte. Ce n'est pas nouveau, mais cela vaut désormais pour toutes les unités.
- Une unité atténuée retient toujours le pointeur à son niveau : passer de la partie dégagée de (4,3) à H1 fait sauter le survol sur H1, qui redevient opaque.

## 10. Points à décider par le propriétaire

1. **Règle à trois niveaux (§ 2.3)** : est-elle acceptée ? Elle règle deux cas que la décision M2 ne fixait pas.
   - **Les soldats du Joueur gardent leur priorité à travers une autre unité.** L'alternative est que l'unité dessinée devant l'emporte toujours : elle a été mesurée par le relecteur et écartée ici.
   - **Les corps sont inclus dans la priorité des silhouettes.** L'alternative est de les exclure, avec un effet d'environ 2,7 % d'une case.
2. Rien d'autre : les autres observations du rapport de l'addendum nº 2 ne demandent pas de correction dans ce lot (mandat).

## 11. Essai manuel

Lancement : comme au § 14.1 du rapport de l'addendum nº 2. Commandes macOS, non essayées par Claude Code :

```bash
git fetch origin claude/lot-1r-i2-deplacements-multi-unites
```

```bash
git checkout claude/lot-1r-i2-deplacements-multi-unites
```

```bash
git pull --ff-only origin claude/lot-1r-i2-deplacements-multi-unites
```

```bash
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
```

```bash
/Applications/Godot_mono.app/Contents/MacOS/Godot --path src/Bastion.Client.Godot
```

Dans le prototype, appuyer sur **5**, puis sur **8** (bataille de marche).

1. Cliquer sur **P1**, puis sur **H1** : refus « Sélection de H1 refusée… » ; P1 ne bouge pas ; la boîte de survol était sur H1.
2. Même geste sur **N1** : refus, P1 ne bouge pas.
3. **Q**, puis cliquer sur **(4,2)**, à côté de H2 : P1 y marche. **E** rend l'orientation initiale.
4. **R**, puis **Q** : survoler le haut de **P6** à travers **H1**. La boîte de survol passe sur P6 et H1 devient translucide. Un clic sélectionne P6.
5. Survoler la **dalle du corps H3** : la boîte de survol est sur la case du corps, (1,3).

## 12. Pièces conservées hors dépôt

Dans le dossier de travail de la session, non versionné :
- rapport du producteur ;
- sorties brutes des commandes du producteur, du relecteur et du coordinateur ;
- 154 captures du contrôle fumée sous Xvfb, en couleurs d'origine ;
- copies jetables et bancs de sabotages.
