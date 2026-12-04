# Relecture indépendante — LOT-1R, addendum correctif nº 2 (présentation et ergonomie)

> **Note du coordinateur (hors relecture).** Les deux relectures ci-dessous sont reproduites sans modification de fond. Seuls changent : la ligne qui donnait le chemin du dossier de travail, la référence au rapport du producteur, et le niveau des titres de l'annexe.
> Deux totaux du texte ne correspondent pas aux tableaux, recomptés par le coordinateur :
> - première relecture, « 16 sabotages sur 22 détectés » : le tableau du § 5 et la liste qui le suit en donnent **15 détectés et 7 non détectés** (S04, S05, S12, S15, S20, S21, S22) ;
> - relecture ciblée, « 17 sabotages et un témoin » : le tableau du § 9 compte 17 lignes, témoin S30 compris, soit **16 sabotages et un témoin** ; 13 détectés.

- Dépôt : `/home/user/bastion`, branche `claude/lot-1r-i2-deplacements-multi-unites`, HEAD `7119afb`. Changements non commités : 7 fichiers modifiés et 9 non suivis.
- Mandat : `docs/mandates/BASTION-MANDAT-LOT-1R-v1.0-ADDENDUM-2-transcription.md`.
- Rapport du producteur relu : `RAPPORT-PRODUCTEUR.md` (dossier de travail, hors dépôt), y compris le § 10, retouche du coordinateur.
- Relecteur : agent distinct du producteur et du coordinateur. Je n'ai rien écrit dans le dépôt et je n'ai fait aucune commande git qui modifie son état. Kowlting n'a été que lu.
- Cette relecture est consultative. La validation finale appartient au propriétaire.
- Étiquettes : **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]**, **[NON VÉRIFIÉ]**.

Les chemins relatifs `relecture/…` désignent le dossier de travail de la session, conservé hors dépôt (rapport, § 15).

---

## 1. Avis

**FAVORABLE SOUS RÉSERVE.**

La simulation n'est pas touchée et le client ne recalcule aucune règle. Les 185 contrôles fumée antérieurs sont identiques mot pour mot et dans le même ordre. Toutes les vérifications exigées passent. 16 sabotages sur 22 sont détectés. La fenêtre se comporte comme annoncé sous Xvfb.

Deux réserves :

- **M1, à corriger avant l'acceptation.** Les contrôles qui garantissent qu'H2 n'est jamais dessinée vérifient une propriété, `DrawnUnits`, que le dessin n'utilise plus. Un sabotage qui fait dessiner H2 passe 213 sur 213.
- **M2, à arbitrer par le propriétaire.** Un clic sur le corps d'une unité Hostile vise la case du sol qu'elle masque. Avec un soldat sélectionné, ce clic ordonne une marche irréversible, là où I2 donnait un refus.

Les autres constats sont mineurs : quatre lacunes de couverture ou d'ergonomie, l'info-bulle du zoom arrière et l'écart F3 avec Kowlting.

---

## 2. Constats

### Bloquants

Aucun.

### Majeurs

**M1 — Perte de couverture : « H2 jamais dessinée » ne protège plus le dessin.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où :
  - `src/Bastion.Client.Godot/BattleSmokeTest.cs:110-116` et `:308` vérifient `battle.DrawnUnits` ;
  - `DrawnUnits` est calculée dans `BattleScene.cs:586-588` ;
  - le dessin passe par `BattleScene.cs:221`, `_board.Draw(this, Frame())`, puis `Frame()` en `BattleScene.cs:237-241`, qui transmet `View` ;
  - `BattleBoard.cs:258-260` et `:286` peignent `frame.View.Units`.
- Constat : `DrawnUnits` n'est plus lue que par le contrôle fumée. Sa documentation, « les corps en premier pour rester sous les autres » (`BattleScene.cs:77`), est périmée, puisque l'ordre vient désormais du tri du peintre.
- Preuve : sabotage S12, qui remplace dans `Frame()` la vue du Joueur par `State.ViewOf(Side.Hostile)`. H2 est alors dessinée et visable, et la vue du Joueur n'est plus celle du plateau. Le contrôle fumée donne code 0 et **213 SMOKE OK** (`relecture/sabotages/S12-smoke.txt`). Le contrôle I1 « unités dessinées = unités de la vue du Joueur… » et le contrôle I2 de la l.308 restent verts.
- Correction minimale :
  - faire enregistrer par `BattleBoard.Draw` la liste qu'il peint réellement, par exemple `LastPainted` ;
  - faire de `DrawnUnits` une lecture de cette liste, ou à défaut `=> Frame().View.Units` ;
  - mettre à jour la documentation de la l.77.
  - Les descriptions des contrôles ne changent pas.

**M2 — Un clic à travers une silhouette Hostile ou Neutre peut ordonner une marche vers une case cachée. Point à arbitrer par le propriétaire.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où :
  - `BattleBoard.cs:122-149`, `PickAt` ;
  - `BattleBoard.cs:344`, `HasClickPriority => unit.Side == Side.Player && !IsBody(unit)` ;
  - c'est le choix du coordinateur, décrit au § 10 du rapport du producteur et documenté dans `README.md:179`.
- Preuve, sonde E (`relecture/sorties/sonde-smoke.txt`, copie jetable `relecture/sonde`) :
  - P1 est sélectionnée et H1 se trouve en (6,4) ;
  - les points de H1 à 0,6 et 0,9 de sa hauteur visent (4,2) ; à 0,3, ils visent (5,3) ; ces deux cases sont dans la zone de P1 ;
  - un clic sur le torse de H1 donne « P1 : Destination (4,2) atteinte. Pas exécutés : 4 ; coût : 18 TU, 9 d'énergie. », et l'état change.
- Pour une case donnée, le résultat moteur est **inchangé** : le contrôle « clic sur H1 : refus du moteur » (`BattleSmokeTest.cs:136`) passe toujours, parce qu'il vise le sol de la case de H1.
- Ce qui change est l'interaction vue par le joueur. Viser l'unité dessinée, le geste naturel, ne donne plus le refus d'I2 mais une marche qui coûte des TU. Elle ne peut pas être annulée.
- Il existe une rétroaction : boîte de survol sur (4,2) et H1 atténuée au survol, vérifiée par le contrôle 210. Ce comportement est aussi celui de Kowlting, où le clic vise le sol seul (`pixel_vers_case`).
- Options à soumettre au propriétaire :
  - (a) statu quo, documenté ;
  - (b) donner la priorité à toutes les silhouettes conscientes, et atteindre les cases cachées par la rotation ;
  - (c) priorité aux silhouettes non-Joueur seulement quand une unité est sélectionnée.
- Sous (b), le sabotage S09 montre que le contrôle fumée actuel ne trouve plus de point qui vise (4,2) dans l'orientation initiale. Ses helpers `Aim` devraient alors tourner la vue.

### Mineurs

**m1 — Le bandeau n'est pas vérifié de façon discriminante.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où : `BattleSmokeTest.cs`, contrôle « bandeau de P2 », sortie 194, qui vérifie P2 à 60/60 TU et 100/100 d'énergie.
- Preuve :
  - S04, TU et énergie lues sur une autre unité du Joueur : 213 OK, non détecté ;
  - S05, maximum de la jauge TU égal à la valeur : 213 OK, non détecté.
  - Toutes les unités du Joueur sont pleines au moment du contrôle.
- Correction : vérifier le bandeau sur une unité entamée, par exemple P2 après sa marche ou P4, dont MaxTu vaut 24, en comparant valeur et maximum.

**m2 — Les boutons de vue et de plein écran ne sont jamais cliqués.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où : `BattleInterface.cs:407-424`. Le contrôle fumée ne clique que DEBUG (l.560 et 569) et la fin de tour (l.612).
- Preuve :
  - S20, rotation gauche branchée sur `RotateRight` : 213 OK ;
  - S21, zoom avant débranché : 213 OK ;
  - S22, plein écran sans effet : 213 OK.
  - Aucun des trois n'est détecté.
- Correction : cliquer chaque bouton au centre de son rectangle et vérifier `Projection.Rotation`, `Projection.CellPixels` et l'appel de bascule. Le plein écran est sans effet en headless : on peut au minimum compter les appels.

**m3 — Le survol n'est pas effacé quand le pointeur passe du plateau au bouton DEBUG, et l'effacement sur le bandeau n'est pas couvert.** [EXÉCUTÉ ET ÉCHOUÉ pour la sonde B, EXÉCUTÉ ET RÉUSSI pour la sonde C]

- Où : `BattleInterface.cs:84-94`. Le bouton DEBUG n'a pas de `MouseEntered += commands.PointerLeftBoard`, contrairement au panneau (l.272) et au bandeau (l.351).
- Preuve :
  - sonde B : « survol effacé (avant (6,0), après (6,0)) », ÉCHEC ;
  - sonde C, sur le bandeau : effacé ;
  - S15, abonnement du bandeau retiré : 213 OK, non détecté.
- Effet : la boîte de survol et l'étiquette restent affichées sur le plateau pendant que le pointeur est sur DEBUG. C'est un effet visuel seulement : aucun ordre n'est émis.
- Correction :
  - ajouter `DebugButton.MouseEntered += commands.PointerLeftBoard;` ;
  - ajouter un contrôle « pointeur du plateau vers le bandeau, puis vers DEBUG : survol effacé ».

**m4 — Un glissé gauche entre deux points hors de la carte compte comme un clic.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où : `BattleScene.cs:171-184`. `_pressedCell` et la case du relâchement valent toutes deux `null` hors de la carte, donc `cell == _pressedCell` est vrai et `LeftClick(null)` est appelé.
- Preuve, sonde D : un glissé de (20,68) à (216,68), deux points hors carte, donne « Clic hors de la carte : aucune sélection. » La trace passe de 3 à 0 et la sélection est perdue. Dans HEAD, la comparaison portait sur deux cases brutes différentes, et le même geste ne produisait rien.
- Gravité : c'est un écart au comportement I2 « clic glissé sans effet », hors de la carte seulement. Aucun état moteur ne change.
- Correction : comparer aussi les cases brutes `Projection.CellAt(...)`, ou exiger `_pressedCell is not null || cell is not null` en plus d'une distance de glissé, par exemple moins de 4 px.

**m5 — L'info-bulle du zoom arrière peut inviter à presser le « − » de la rangée des chiffres.** [INSPECTÉ SEULEMENT]

- Où : `BattleInterface.cs:412`, « Zoom arrière (molette, −) ».
- Risque : sur un clavier AZERTY, ce « − » est la touche 6. Elle charge la variante 6 et réinitialise la bataille. Le code fait le bon choix : seul `Key.KpSubtract` zoome (`BattleScene.cs:282`), et S11 est détecté.
- Correction : « Zoom arrière (molette, − du pavé numérique) ». De même pour le « + » de la l.411.

**m6 — F3 bascule le débogage, ce qui contredit une décision ratifiée de Kowlting.** [INSPECTÉ SEULEMENT]

- Où : `BattleScene.cs:288-290`, `case Key.F3: ToggleDebug();`, ainsi que `README.md:103, 177, 195, 219, 230` et le contrôle 193.
- Référence : dans `kowlting/main.lua:7315-7334` et `kowlting/docs/gouvernance/DECISIONS.md:1314, 1361, 1431`, DEC-CLAVIER, deuxième révision. F3 a été retirée par décision de l'auteur : « le debug doit etre active et desactive uniquement par clic sur DEBUG ». Le clavier n'y porte aucune action de jeu.
- Le mandat demande l'esprit de Kowlting, pas une copie de ses décisions. C'est donc un écart à signaler, pas une faute.
- Sous macOS, F3 est par défaut Mission Control et F11 « Afficher le bureau » : les deux touches peuvent ne jamais atteindre le jeu. [NON VÉRIFIÉ]
- Décision du propriétaire : garder F3 ou la retirer. Si elle est retirée, adapter le contrôle 193 et le README.

### Remarques

- R1. Commentaires inexacts :
  - `BattleInterface.cs:307` dit « seules ses deux lignes finales décrivent le nouveau dessin ». En réalité, trois lignes diffèrent de la légende du lot 1R : deux réécrites et une ajoutée ;
  - `BattleScene.cs:77` : voir M1.
- R2. README du client :
  - l.198 : « Le survol ne fait que dessiner la boîte de survol et l'étiquette » omet l'atténuation, que la l.175 décrit pourtant ;
  - l.168 : « Au premier lancement » prête à confusion. L'adaptation a lieu à chaque lancement, une fois par processus (`WindowSetup.AdaptOnce`) ;
  - le dimensionnement de la fenêtre racine en headless (`WindowSetup.cs:45-52`) n'est pas mentionné.
- R3. La branche headless de `WindowSetup` est nécessaire et son commentaire est juste. S19 la retire : code 2, 125 OK, 43 échecs, dont « Clic hors de la carte » dans le prototype. `--resolution 1280x900` n'y change rien (`relecture/sabotages/S19b-smoke-resolution.txt`).
- R4. Le tri du peintre se fait par la profondeur du centre (u+v), puis par rang et par séquence. Je n'ai vu aucune erreur d'ordre sur les captures regardées, et les limites sont documentées (`BattleBoard.cs:30-32`). Les étiquettes sont peintes au-dessus de tout : dans `bataille-25`, « H1 » s'affiche sur P1. C'est un choix de lisibilité acceptable.
- R5. La description du contrôle de la sortie 196, « clic milieu glissé : la vue suit le pointeur ; touche Origine… », ne vérifie elle-même que la partie Origine (`BattleSmokeTest.cs:603-605`). Le suivi du glissé est vérifié dans la condition `underBanner` du contrôle précédent (l.596-601). Si ce contrôle-là change, la description deviendra trompeuse.
- R6. Le panneau de débogage ouvert retient les clics sur la partie droite du plateau. C'est voulu (filtre Stop, contrôle 192) et acceptable pour un outil de débogage.
- R7. Il n'existe pas de bouton « Origine », seulement la touche Home, absente des claviers de portables Mac (Fn+←). Le zoom au clavier exige le pavé numérique, lui aussi absent de ces claviers. La molette et le pincement suffisent. [NON VÉRIFIÉ sur Mac]
- R8. Kowlting offre une vue du dessus (touche O) que Bastion n'a pas. Le mandat ne la demande pas : ce n'est pas un défaut.
- R9. Le § 1 du rapport du producteur annonce « 27 contrôles ajoutés ». L'état final en compte 28 (§ 10.3). Ce rapport n'est pas dans le dépôt, mais le rapport `docs/reviews/…` final devra donner 28.

---

## 3. Points vérifiés

### 3.1 Périmètre — [EXÉCUTÉ ET RÉUSSI]

- `git diff --stat -- src/Bastion.Simulation tests .github scripts .claude CLAUDE.md docs/gameplay docs/decisions docs/references` : sortie vide.
- Fichiers modifiés : `docs/mandates/README.md`, d'une ligne d'index dont l'empreinte 912a12cc… correspond au fichier du mandat. Dans le client : `Battle.tscn`, d'où les nœuds Hud et Journal sont retirés, `BattleScene.cs`, `BattleSmokeTest.cs`, `PrototypeScene.cs` (+1 ligne, `WindowSetup.AdaptOnce();`), `README.md` et `project.godot`.
- Fichiers ajoutés :
  - `ViewProjection.cs`, `BattleBoard.cs`, `BattleInterface.cs` et `WindowSetup.cs`, avec leurs `.uid`, qui sont du texte ;
  - le mandat transcrit.
- Aucune mention d'OXCE dans le nouveau code, aucun asset binaire, aucune nouvelle mécanique, ni perception, ni combat.

### 3.2 Le client ne recalcule aucune règle — [INSPECTÉ SEULEMENT, plus des sabotages]

- Les ordres passent toujours par `LeftClick`, `SelectAmong`, `Walk`, `Deselect` et `EndPlayerPhase`. Leur corps est identique à HEAD, comparé au diff. Seule la signature de `LeftClick` change : elle prend désormais un `GridPosition?`.
- Le bandeau lit `View` (`BattleScene.cs:613`, `:649`), c'est-à-dire la vue rendue par le moteur. Le bouton de fin de tour appelle la même commande que T (`BattleInterface.cs:392`), et le contrôle 197 compare le résultat à `BattleRules.EndPlayerPhase`.
- Le choix du clic (`PickAt`) et l'atténuation ne font que déterminer **quelle case** est transmise. Pour une case donnée, le résultat moteur est identique, comme le prouvent les contrôles I1 et I2 inchangés. M2 décrit la conséquence ergonomique.
- H2 :
  - le plateau ne peint et ne vise que `frame.View.Units`, la vue du Joueur, où H2 est absente : [INSPECTÉ SEULEMENT] ;
  - le contrôle « clic sur la case de H2 : réponse d'une case vide » passe ;
  - la garde automatique contre le dessin de H2 est inopérante : voir M1.

### 3.3 Comportements d'I1 et d'I2 conservés — [EXÉCUTÉ ET RÉUSSI], avec une réserve

- Les touches 5 à 8 en AZERTY par `PhysicalKeycode`, R, T et Échap sont couvertes par les contrôles antérieurs, inchangés et verts. Le contrôle de chargement par « _ » à la position de la touche 8 est lui aussi vert.
- Clic au relâchement : S16, qui déclenche le clic à l'enfoncement, est détecté par 3 échecs.
- Clic droit, refus, trace, journal et survol : contrôles antérieurs verts. S02 montre qu'ils dépendent bien du plateau : 16 échecs quand le panneau de débogage recouvre la scène.
- Le « − » de la rangée n'est pas capturé par le zoom : S11 est détecté par 6 échecs, dont « variante 6 (touche 6, AZERTY) ».
- Réserves : m4, glissé hors carte ; M2, clic sur une silhouette Hostile.

### 3.4 Fenêtre — [EXÉCUTÉ ET RÉUSSI sous Xvfb], [NON VÉRIFIÉ sur un écran réel, Retina ou macOS]

- `project.godot` : 1280 × 900, `stretch/mode="canvas_items"`, `aspect="expand"`. Une comparaison avec un projet régénéré par l'éditeur ne diffère que par `config/features`, une différence due à la copie sans csproj.
- `WindowSetup.cs` :
  - `Compute` est pure : échelle de l'écran, 90 % de la zone utilisable, centrage, taille minimale à 60 % ;
  - l'application passe par `Root.Size`, `MinSize` et `Position` ;
  - l'adaptation est sautée en headless et pendant le contrôle fumée ;
  - la branche headless est nécessaire (R3).
- Lancement ordinaire sous Xvfb, sans gestionnaire de fenêtres (`relecture/scripts/fenetre.sh`, captures dans `relecture/fenetre/`) :

| Écran virtuel | Fenêtre obtenue | Position |
|---|---|---|
| 1920 × 1080 | 1280 × 900 | (320, 90) |
| 1280 × 900 | 1152 × 810 | (64, 45) |
| 1024 × 768 | 922 × 648 | (51, 60) |

  La mise en page est correcte dans les trois cas. Après un redimensionnement externe à 700 × 500, la mise en page suit. La taille minimale n'est pas imposée sans gestionnaire de fenêtres. [NON VÉRIFIÉ avec gestionnaire]
- Retina : seul le calcul est vérifié, par le contrôle 188 : (2429, 1708) centrée à l'échelle 2. [NON VÉRIFIÉ sur un écran réel]
- F11 est sans effet observable sous Xvfb sans gestionnaire de fenêtres. [NON VÉRIFIÉ]
- Commandes de lancement sous macOS : présentes dans le README du client, l.53 et l.343-346. Le producteur les déclare non vérifiées. [NON VÉRIFIÉ]

### 3.5 Qualité et risques — [INSPECTÉ SEULEMENT]

- Simplicité :
  - quatre classes aux rôles nets : `ViewProjection` pour la projection pure, `BattleBoard` pour le dessin et la visée, `BattleInterface` pour l'interface en code, `WindowSetup` pour la fenêtre ;
  - aucune dépendance ajoutée ;
  - les mathématiques de la projection sont justes : vérifiées à la main et par S01, S08 et S13, tous détectés.
- Entrées : `_UnhandledInput` et les filtres Stop et Ignore sont cohérents (S06 et S07 détectés). Un relâchement du bouton du milieu sur le bandeau ne bloque pas le panoramique (sonde A réussie).
- Survol sur le bandeau : effacé (sonde C), mais la couverture manque (S15). Sur DEBUG, il n'est pas effacé (m3).
- Les valeurs reprises de Kowlting correspondent aux sources Lua (vérifié par grep, lecture seule).
- Robustesse en headless : bonne (R3).

---

## 4. Commandes exécutées

Toutes ont été lancées sur l'arbre de travail du dépôt, sans écriture de fichier suivi. Les sorties sont dans `relecture/sorties/`.

| # | Commande | Code | Durée | Sortie utile | État |
|---|---|---|---|---|---|
| 0 | `git status --short` avant, et empreinte sha256 du diff et des fichiers non suivis | 0 | — | 16 lignes ; empreinte `cda36cfd…` | EXÉCUTÉ ET RÉUSSI |
| 1 | `dotnet build` | 0 | 2,4 s | 0 erreur, 0 avertissement | EXÉCUTÉ ET RÉUSSI |
| 2 | `dotnet test` | 0 | 64,9 s | Passed! Failed: 0, Passed: 329, Total: 329 | EXÉCUTÉ ET RÉUSSI |
| 3 | `dotnet format --verify-no-changes` | 0 | 13,5 s | aucune sortie | EXÉCUTÉ ET RÉUSSI |
| 4 | `dotnet restore` du client | 0 | 1,2 s | à jour | EXÉCUTÉ ET RÉUSSI |
| 5 | `dotnet build` du client en Release, incrémental puis `--no-incremental` | 0 / 0 | 1,0 s / 6,3 s | 0 erreur, 0 avertissement | EXÉCUTÉ ET RÉUSSI |
| 6 | `dotnet build` du client en Debug, incrémental puis complet | 0 / 0 | 1,1 s / 2,1 s | 0 erreur, 0 avertissement | EXÉCUTÉ ET RÉUSSI |
| 7 | `dotnet format --verify-no-changes` du client | 0 | 8,1 s | aucune sortie | EXÉCUTÉ ET RÉUSSI |
| 8 | `timeout 300 $GODOT --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | 8,1 s | 213 SMOKE OK, 0 ÉCHEC/EXCEPTION/ERROR/WARNING, « SMOKE : RÉUSSITE » | EXÉCUTÉ ET RÉUSSI |
| 9 | `bash scripts/harness/test-hooks.sh` | 0 | 1,4 s | « 75 tests, 0 échec(s) » | EXÉCUTÉ ET RÉUSSI |
| 10 | `git status --short` après les vérifications | 0 | — | identique à #0 | EXÉCUTÉ ET RÉUSSI |
| 11 | contrôle fumée sous Xvfb 1280×900 avec captures, sur la copie `relecture/actuel` | 0 | 15,4 s | 332 SMOKE OK (213 + 119 captures). Les 119 captures sont **identiques au pixel près** à `producteur/captures-v5`. 6 lignes ERROR/WARNING d'environnement (Vulkan, audio factice) | EXÉCUTÉ ET RÉUSSI |
| 12 | contrôle fumée de la base (`git archive HEAD` dans `relecture/base`) | 0 | — | 185 SMOKE OK | EXÉCUTÉ ET RÉUSSI |
| 13 | 21 sabotages et S19 (§ 5), dans la copie `relecture/sab` | voir § 5 | 3,9 à 8,5 s chacun | — | EXÉCUTÉ |
| 14 | sonde A à E dans la copie `relecture/sonde` | 1, attendu | — | A, C, D et E réussies ; B en ÉCHEC (m3) | EXÉCUTÉ |
| 15 | lancement ordinaire sous Xvfb à 1920×1080, 1280×900 et 1024×768 | — | — | § 3.4 | EXÉCUTÉ ET RÉUSSI |
| 16 | final : `git status --short` (sha256 `63d95592…`, identique aux deux relevés précédents) et empreinte du contenu `cda36cfd…`, identique ; `git -C /home/user/kowlting status --short` donne 0 ligne ; `git worktree list` donne le seul arbre principal | 0 | — | rien n'a changé | EXÉCUTÉ ET RÉUSSI |

`$GODOT` = `…/scratchpad/lot1c/godot/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`, Godot 4.7.2 stable mono officiel.

---

## 5. Sabotages

Les sabotages sont faits un à la fois dans la copie jetable `relecture/sab`, par `relecture/scripts/sabotages.py`. Chaque fichier est restauré depuis `relecture/actuel` après son essai, et j'ai constaté un diff vide après la série. Chaque essai est suivi d'une compilation Debug, puis du contrôle fumée headless. Toutes les compilations ont réussi.

| Nº | Sabotage | Code | OK | Échecs / exceptions | Détecté | Première ligne d'échec |
|---|---|---|---|---|---|---|
| S01 | inverse de la projection faux après rotation (GroundAt, quarts 1 et 3 permutés) | 2 | 199 | 0 / 1 | oui | EXCEPTION « Aucun point de l'écran ne vise la case (0,0) » |
| S02 | panneau de débogage visible par défaut | 1 | 197 | 16 / 0 | oui | « clic sur H1 : refus du moteur… », « panneau de débogage masqué au chargement » |
| S03 | bouton de fin de tour débranché | 1 | 212 | 1 / 0 | oui | « bouton de fin de tour : même effet que la touche T » |
| S04 | bandeau : TU et énergie d'une autre unité | 0 | 213 | 0 / 0 | **non** | — (m1) |
| S05 | bandeau : maximum de la jauge TU égal à la valeur | 0 | 213 | 0 / 0 | **non** | — (m1) |
| S06 | `_Input` au lieu de `_UnhandledInput` | 1 | 212 | 1 / 0 | oui | « clic sur le bandeau… il n'atteint pas le plateau » |
| S07 | bandeau en `MouseFilter.Pass` | 1 | 211 | 2 / 0 | oui | « filtres de souris… », « clic sur le bandeau… » |
| S08 | zoom qui ne garde pas le point sous le pointeur | 1 | 211 | 2 / 0 | oui | « molette : zoom vers le pointeur… », « pincement… » |
| S09 | silhouettes non-Joueur prioritaires au clic | 2 | 167 | 0 / 1 | oui | EXCEPTION « Aucun point… ne vise la case (4,2) » |
| S10 | silhouettes du Joueur sans priorité (sol seul) | 2 | 198 | 1 / 1 | oui | « après Q : clic au point projeté de P1… », puis NullReferenceException |
| S11 | « − » de la rangée des chiffres lié au zoom | 1 | 207 | 6 / 0 | oui | « variante 6 (touche 6, AZERTY)… » |
| S12 | plateau dessiné depuis la vue Hostile (H2 dessinée) | 0 | 213 | 0 / 0 | **non** | — (**M1**) |
| S13 | rotation Q dans le mauvais sens | 1 | 211 | 2 / 0 | oui | « touche Q : quart de tour vers la gauche… » |
| S14 | atténuation : test de profondeur inversé | 1 | 211 | 2 / 0 | oui | « atténuation sans survol… », « survol du centre de (4,2)… » |
| S15 | survol non effacé à l'entrée du bandeau | 0 | 213 | 0 / 0 | **non** | — (m3) |
| S16 | clic gauche à l'enfoncement | 1 | 210 | 3 / 0 | oui | « clic gauche enfoncé en (2,0) et relâché en (3,0) : aucun effet » |
| S17 | F3 sans effet | 1 | 212 | 1 / 0 | oui | « bouton DEBUG et touche F3… » |
| S18 | indicateur de tour figé au tour 1 | 1 | 212 | 1 / 0 | oui | « bouton de fin de tour… (tour 2…) » |
| S19 | retrait de `Root.Size = BaseSize` en headless (WindowSetup) | 2 | 125 | 43 / 1 | oui | « Clic hors de la carte » dès le prototype ; `--resolution 1280x900` : même résultat |
| S20 | boutons de rotation du bandeau inversés | 0 | 213 | 0 / 0 | **non** | — (m2) |
| S21 | bouton de zoom avant débranché | 0 | 213 | 0 / 0 | **non** | — (m2) |
| S22 | bouton plein écran sans effet | 0 | 213 | 0 / 0 | **non** | — (m2) |

**Bilan : 22 sabotages, 16 détectés et 6 non détectés.** Les six trous :

- S12, dessin de H2 : M1 ;
- S04 et S05, bandeau : m1 ;
- S20, S21 et S22, boutons de vue : m2 ;
- S15, survol sur le bandeau : m3.

Aucun ne touche la simulation. S12 est le seul qui concerne une garantie exigée par le mandat.

---

## 6. Comparaison des contrôles fumée — [EXÉCUTÉ ET RÉUSSI]

- Base, HEAD `7119afb` par `git archive` : code 0, **185** SMOKE OK (`relecture/sorties/ok-base.txt`).
- État actuel, dans le dépôt et dans la copie : code 0, **213** SMOKE OK (`ok-actuel-depot.txt`, `ok-actuel-copie.txt`).
- `diff <(head -185 ok-actuel-depot.txt) ok-base.txt` est **vide** : les 185 lignes antérieures sont identiques mot pour mot et dans le même ordre. Elles sont suivies de **28 lignes ajoutées** (186 à 213).
- Code des contrôles :
  - `BattleSmokeTest.cs` ne retire que 16 lignes, toutes des positions de clic (`BattleScene.CellCenter(...)` remplacé par `Aim(...)`) ;
  - aucune condition ni description antérieure n'est modifiée ;
  - `Aim` et `TryAim` consultent `PickAt` pour trouver un point qui vise réellement la case : un contournement de la visée n'est donc pas possible sans échec, comme l'ont montré S01, S09 et S10.
- Jugement des 28 lignes ajoutées :
  - pertinentes et discriminantes : 186-190, 192, 193, 195-213. Les sabotages correspondants sont détectés ;
  - faibles :
    - 194, le bandeau, sur des valeurs pleines (m1) ;
    - 196, dont la description repose en partie sur la condition de 195 (R5) ;
    - 191, invite sans sélection : correcte mais peu exigeante ;
  - absents :
    - clics sur les boutons de vue et de plein écran (m2) ;
    - effacement du survol sur le bandeau et sur DEBUG (m3) ;
    - glissé hors carte (m4).
  - Les contrôles I1 et I2 sur `DrawnUnits` sont devenus inopérants (M1).

---

## 7. Avis sur la présentation (consultatif)

Captures regardées [INSPECTÉ SEULEMENT] :

- Kowlting : `k-01`, `k-04` et `k-05` ;
- ancien client : `bataille-25` ;
- `captures-v5` : 01, 07, 18, 19, 20, 25, 32, 36, 42, 48, 55, 62 et 74 ;
- les fenêtres du lancement ordinaire (`relecture/fenetre/`) ;
- des recadrages des icônes et des têtes (`relecture/images/`).

Constats :

- **Perspective** : isométrique 2:1, fidèle à Kowlting. Le plateau est lisible, la grille nette et les quatre rotations cohérentes. La rose des vents aide à s'orienter.
- **Personnages** : prismes empilés (jambes, torse, tête), plus massifs que les panneaux plats de Kowlting. Les camps se lisent bien par la couleur. Trois détails :
  - le nez noir sur la tête crème donne une lecture de « Pac-Man » de près ;
  - H1, « Big », ressemble à une brique sur pattes ;
  - les corps couchés en diagonale se lisent comme des panneaux verticaux (P5 dans la bataille principale).
- **Volumes** : cubes et murs ombrés à la manière de Kowlting. L'atténuation remplit sa fonction. Le cube (3,4) et le mur est de (2,5) sont **translucides dès l'ouverture**, parce qu'ils sont placés devant des unités connues, comportement vérifié par le contrôle 209. Le propriétaire pourrait y voir des volumes « fantômes » permanents.
- **Interface** : proche de Kowlting. Le message est en haut à gauche, DEBUG et le tour en haut à droite, et le bandeau inférieur porte des blocs et des icônes. Le bloc d'identité remplace la ligne d'état de Kowlting. Les icônes de rotation peuvent se lire à l'envers : la flèche courbe du bouton gauche évoque un sens horaire selon le point de vue.
- **Lisibilité** : bonne à 1280 × 900. Le texte devient petit à 922 × 648. Les étiquettes peintes au-dessus de tout peuvent se superposer à une autre unité (R4).
- **Identité** : l'ensemble garde une identité propre, sans copie, et reste dans l'esprit minimaliste demandé.
- **Ce qui pourrait gêner le propriétaire** :
  - les volumes translucides en permanence ;
  - la forme des têtes ;
  - le clic à travers une unité Hostile (M2) ;
  - F3 contre DEC-CLAVIER (m6) ;
  - l'absence de vue du dessus (R8).

La validation artistique appartient au propriétaire.

---

## 8. Limites de cette relecture

- [NON VÉRIFIÉ] Je n'ai rien essayé sous macOS, sur un écran réel ou Retina, ni avec une souris, un pavé tactile ou un clavier physiques. Le plein écran (F11), la taille minimale imposée par un gestionnaire de fenêtres et le sens du défilement à deux doigts restent à essayer.
- [NON VÉRIFIÉ] Les commandes de lancement sous macOS du README n'ont pas été vérifiées.
- [NON VÉRIFIÉ] Je n'ai pas vérifié le sens de Q comparé à Kowlting exécuté. Le contrôle et le commentaire disent « sens de Kowlting », mais je n'ai lu que les sources.
- [NON VÉRIFIÉ] L'heure et la fidélité de la transcription du mandat par rapport à l'original : je n'ai vérifié que l'empreinte de l'index.
- [NON VÉRIFIÉ] Le rapport de fin de mandat `docs/reviews/…` n'existe pas encore et n'a donc pas été relu.
- [NON VÉRIFIÉ] Kowlting n'a pas été exécuté par moi. J'ai regardé les captures fournies et lu les sources Lua.
- Les sabotages couvrent le client seulement. La simulation n'est pas modifiée et ses 329 tests passent.
- L'avis sur la présentation repose sur environ 20 captures, pas sur une partie jouée.

---

## Annexe — Relecture ciblée des corrections

*Relecture ciblée — corrections après la relecture de l'addendum 2 (LOT-1R)*

- Dépôt : `/home/user/bastion`, branche `claude/lot-1r-i2-deplacements-multi-unites`, HEAD `7119afb`. Les changements ne sont pas commités.
- Objet : les corrections décrites au § 11 du rapport du producteur, § 11.7 compris, comparées à l'état que j'avais relu (`relecture/actuel/`).
- Relecteur : agent distinct du producteur et du coordinateur.
  - Je n'ai rien écrit dans le dépôt et je n'ai fait aucune commande git qui modifie son état.
  - Kowlting n'a été que lu.
  - Les sabotages et la sonde ont tourné dans des copies jetables sous `relecture/ciblee/` : `sab/`, `sonde/` et `actuel/`.
- Cette relecture est consultative : la validation finale appartient au propriétaire.
- Étiquettes : **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]**, **[NON VÉRIFIÉ]**.

Les chemins relatifs `relecture/…` désignent le dossier de travail de la session, conservé hors dépôt (rapport, § 15).

---

### 1. Avis

**FAVORABLE.**

Toutes les corrections demandées sont faites et prouvées :
- M1 et m1 à m6 ;
- les légendes « Vue » ;
- les icônes de rotation ;
- R1, R2 et R5.

J'ai rejoué moi-même les sabotages qui passaient inaperçus. **S12, S04, S05, S15, S20, S21 et S22 sont maintenant tous détectés.** Les sabotages ajoutés pour le retrait de l'abonnement DEBUG, la réintroduction de m4, F3, les légendes et le glissé du clic milieu sont aussi détectés.

Les 185 premières lignes « SMOKE OK » sont identiques à la base HEAD, mot pour mot et dans l'ordre. Les totaux sont ceux annoncés : 218 en headless et 352 sous Xvfb. Toutes les vérifications passent. Je n'ai trouvé aucune régression dans le diff de cette passe.

Il reste un constat mineur, F11 non couverte au clavier, et des remarques. Aucun ne bloque. M2 est inchangé et reste soumis au propriétaire.

---

### 2. Relevés d'état du dépôt

Ces relevés ont été pris avant et après la relecture. **[EXÉCUTÉ ET RÉUSSI]**

| Relevé | Avant | Après |
|---|---|---|
| `git status --short` | 16 lignes, sha256 `63d95592…` | identique (`diff` vide), même sha256 |
| empreinte du contenu, sha256 de `git diff` et des fichiers non suivis | `69e8106a…` | `69e8106a…`, identique |
| HEAD, worktrees | `7119afb`, arbre principal seul | inchangé |
| `git -C /home/user/kowlting status --short` | — | 0 ligne |

L'empreinte n'est plus celle de ma première relecture (`cda36cfd…`), parce que le producteur a modifié les fichiers entre-temps. En revanche, `git status --short` est identique à celui de la première relecture : aucun fichier n'a été ajouté ni retiré.

`diff -rq` entre `src/` du dépôt et `relecture/ciblee/actuel/src`, à la fin de la relecture, est vide. Les copies relues sont donc bien l'état du dépôt.

---

### 3. Diff de cette passe

Cinq fichiers ont changé depuis `relecture/actuel/`, tous sous `src/Bastion.Client.Godot/` : `BattleBoard.cs`, `BattleScene.cs`, `BattleInterface.cs`, `BattleSmokeTest.cs` et `README.md`. [EXÉCUTÉ ET RÉUSSI, `diff -rq`]

Je les ai relus ligne à ligne. [INSPECTÉ SEULEMENT]

#### `BattleBoard.cs`

- `LastPainted` est rempli **dans** la fermeture qui peint chaque unité (`painted.Add(unit)` après `PaintUnit`), puis publié en fin de passe.
- Une unité n'y figure donc que si elle a réellement été peinte. C'est la bonne conception.
- Aucun autre changement. `PickAt` et `HasClickPriority` sont intacts.

#### `BattleScene.cs`

- **M1** : `DrawnUnits => _board?.LastPainted ?? []`. Le calcul fait dans `Refresh` est retiré. Les contrôles qui lisent `DrawnUnits` comparent des ensembles (`Order()`, `Count`). L'ordre du peintre ne les affecte donc pas.
- **m4** : `ClickedCell(screen) => PickAt(screen) ?? Projection.CellAt(screen)`.
- **m6** : le `case Key.F3` est retiré.
- **m2** : `FullscreenToggles` est incrémenté dans `ToggleFullscreen`, qui n'est plus statique.
- Aucun effet de bord. `PointerLeftBoard` ne fait que remettre le pointeur à `null` et recalculer le survol.

#### `BattleInterface.cs`

- **m3** : ajout de `DebugButton.MouseEntered += commands.PointerLeftBoard`.
- **m5** : légendes courtes (`Caption`) séparées des infobulles natives (`TooltipText`).
- **m6** : la ligne de commande du panneau devient « Bouton DEBUG : … ».
- **R1** : documentation de la légende corrigée.
- Deux propriétés de lecture sont ajoutées pour le contrôle : `EndTurnCaption` et `ResourcesBlock`.
- Icône de rotation : l'arc finit en haut (angle −π/2) et la pointe est tangente à l'arc.
  - Le calcul est juste : la tangente vaut (±1, 0), vers la droite pour le sens horaire et vers la gauche pour le sens antihoraire.
  - Q fait passer la case (0,0) du haut à la gauche, donc tourne le plateau dans le sens antihoraire. ↺ est cohérent avec Q.

#### `BattleSmokeTest.cs`

- Une ligne remplacée : le contrôle DEBUG/F3.
- Une condition durcie, sans changement de texte : R5.
- Cinq contrôles ajoutés : m4, m1, m2, légendes et m3.
- Une aide ajoutée : `TextSpan`.
- Aucun des 185 contrôles antérieurs n'est modifié.

#### `README.md`

- F3 n'y figure plus que comme « sans effet ».
- R2 : survol et atténuation, « à chaque lancement, une fois par processus », headless.
- Note Mac, déclarée « non vérifié sur Mac ».
- Description du contrôle fumée mise à jour.

#### Bilan

Aucune régression vue. Ce que j'ai vérifié :
- simulation, tests, harnais et registres : `git diff --stat` vide ;
- `SmokeTest.cs` : `git diff --stat` vide ;
- les 185 lignes antérieures sont identiques ;
- la sonde (§ 6) confirme que le comportement hors de la carte est celui de HEAD et que M2 est inchangé.

---

### 4. Jugement point par point

| Point | Ce qui est demandé | Constat | Preuve | État |
|---|---|---|---|---|
| **M1** | `LastPainted` ; `DrawnUnits` le lit ; documentation corrigée ; S12 détecté | Fait. **S12 détecté** : code 1, 3 échecs, dont « unités dessinées = unités de la vue du Joueur… (5 et 12, 12 attendues) » et « H2… ni dans le dessin ». Mon sabotage témoin S30, où `DrawnUnits` relit la vue en même temps que S12, passe 218/218 : la garde repose bien sur ce que le plateau peint | `ciblee/sabotages/S12-smoke.txt`, `S30-smoke.txt` | EXÉCUTÉ ET RÉUSSI |
| **m1** | bandeau vérifié sur P1 entamée, valeur et maximum | Fait : « TU 52 / 60, Énergie 96 / 100 ». **S04** (une autre unité, 56/60 et 98/100) et **S05** (maximum = valeur) sont détectés | S04 et S05 | EXÉCUTÉ ET RÉUSSI |
| **m2** | clics sur les cinq boutons de vue | Fait. **S20** est détecté (3 échecs : le contrôle des boutons, plus deux en cascade), ainsi que **S21** et **S22** | S20, S21, S22 | EXÉCUTÉ ET RÉUSSI |
| **m2**, compteur de plein écran | juger s'il est acceptable et minimal | **Acceptable et minimal** : une propriété interne et une incrémentation, sans effet sur le comportement. En headless, c'est la seule trace observable. Limite : il prouve la demande, pas l'effet. Mon S22b, compteur gardé mais `WindowSetMode` neutralisé, passe 218/218. Le producteur le déclare au § 11.6 | S22b | EXÉCUTÉ ET RÉUSSI (limite constatée) |
| **m3** | survol effacé sur DEBUG et sur le bandeau, avec un contrôle | Fait. **S15** (bandeau) et **S23** (DEBUG) sont détectés. Ma sonde B/H donne « (6,0) → vide → (6,0) », alors qu'avant la correction la sonde B échouait | S15, S23, sonde B/H | EXÉCUTÉ ET RÉUSSI |
| **m4** | case brute non bornée, comme à HEAD ; contrôle du glissé hors carte | Fait. Sémantique identique à HEAD, voir § 6. **S24** (m4 réintroduit) est détecté. Ma sonde D, rejouée, donne « rien » (trace 3 → 3, sélection et message gardés) ; elle donnait 3 → 0 avant la correction | S24, sondes D, F et G | EXÉCUTÉ ET RÉUSSI |
| **m5** et légendes | légendes courtes ; infobulles complètes avec « du pavé numérique » ; mesure de largeur | Fait, voir § 5. **S26** (légendes longues) et **S27r** (mon sabotage : légendes courtes déplacées de 100 px, donc seule la mesure peut échouer) sont détectés | S26, S27r ; captures `producteur/legendes-v7/` | EXÉCUTÉ ET RÉUSSI ; captures INSPECTÉES |
| **m6** | F3 retirée ; contrôle « F3 sans effet » ; plus aucune mention de F3 comme commande | Fait. **S25** (F3 rebranchée) est détecté. `grep -rn F3` ne trouve rien dans `BattleScene.cs`, `BattleInterface.cs` ni la légende du panneau. Le README la mentionne 3 fois, toujours comme « sans effet » (l.195, 230, 241). Le contrôle fumée l'appuie pour vérifier qu'elle ne fait rien | S25 ; grep | EXÉCUTÉ ET RÉUSSI |
| Icônes de rotation | arc terminé en haut, pointe vers la gauche ou la droite | Conforme : ↺ et ↻ dans `producteur/icones-rotation-x4.png` et dans `legendes-v7/*`. Le calcul est vérifié au § 3 | images, code | INSPECTÉ SEULEMENT |
| **R1** | commentaires | `DrawnUnits` et `BuildLegend` sont corrigés. La légende décrit bien huit pastilles inchangées, deux lignes réécrites et une ajoutée | diff | INSPECTÉ SEULEMENT |
| **R2** | README | survol et atténuation, « à chaque lancement, une fois par processus », headless, note Mac non vérifiée : tous présents et exacts | diff | INSPECTÉ SEULEMENT |
| **R5** | le contrôle du clic milieu glissé vérifie lui-même le suivi | Fait (`dragFollowed`). Mon **S28** (panoramique désactivé) fait échouer **deux** contrôles, celui du bandeau et celui de Origine. Avant la correction, seul celui du bandeau échouait | S28 | EXÉCUTÉ ET RÉUSSI |
| **M2** | non modifié, seulement vérifier | Inchangé. `PickAt`, `HasClickPriority` et `README.md:179` sont identiques. Ma sonde E redonne exactement le même résultat qu'à la première relecture : P1 sélectionnée, clic sur le torse de H1, case visée (4,2), « P1 : Destination (4,2) atteinte. Pas exécutés : 4 ; coût : 18 TU, 9 d'énergie. » | sonde E, diff | EXÉCUTÉ ET RÉUSSI |

---

### 5. Contrôle de largeur des légendes

C'est la ligne 212 de la sortie, avec les sabotages S26 et S27 du producteur et mon S27r.

#### Ce que le contrôle vérifie

Pour chacun des cinq survols, il exige :
- la légende courte et l'infobulle complète attendues ;
- une largeur de texte non nulle ;
- un bord gauche du texte de la légende au-delà du bord droit du texte « Fin de tour » ;
- un bord droit en deçà du bloc Ressources.

La largeur vient de `Font.GetStringSize`, avec la police et la taille effectives, et elle est centrée dans le rectangle global du `Label`. Si l'étiquette n'est pas centrée, le contrôle rend NaN et échoue : c'est une sécurité par défaut.

#### Preuves

**[EXÉCUTÉ ET RÉUSSI]**

| Cas | Marge gauche | Marge droite | Résultat |
|---|---|---|---|
| État actuel | 49 px | 191 px | réussi |
| S26, légendes longues (`tip`) | −26 px | | échec |
| S27r, légendes courtes décalées de 100 px | −52 px | | échec, par la mesure seule |
| S27 du producteur, attendus textuels alignés | −26 px | | échec |

La valeur de −26 px correspond au débordement visible sur `legendes-v7/avant-v6-bataille-73-bouton-zoom-avant-x2.png`. S27r confirme de façon indépendante que la mesure détecte un chevauchement, sans aucun changement de texte.

#### Captures regardées

**[INSPECTÉ SEULEMENT]** `legendes-v7/bataille-73`, `77`, `78`, `80` et `81`, ainsi que `avant-v6-…-73` :
- les légendes sont courtes, centrées sous le groupe des boutons de vue et nettement séparées de « Fin de tour » ;
- le bouton survolé est éclairci ;
- le débordement d'avant est bien supprimé.

#### Jugement

Le contrôle est **bon, ciblé et proportionné**. Ses limites sont honnêtement déclarées :
- il mesure à 1280 × 900 ;
- il ne vérifie pas l'affichage de l'infobulle native.

Une nuance sur la limite « fenêtre plus étroite » du § 11.7 [INSPECTÉ SEULEMENT, non mesuré] : avec l'étirement `canvas_items` et `aspect = expand`, la zone logique ne descend jamais sous la taille de base, 1280 × 900. Le bandeau ne devrait donc pas rétrécir en pixels logiques ; il ne peut que s'élargir. Ce cas est probablement moins risqué que ne le dit le rapport.

---

### 6. Sémantique hors de la carte, comparée à HEAD

#### Code de HEAD

**[INSPECTÉ SEULEMENT]** `git show HEAD:src/Bastion.Client.Godot/BattleScene.cs`, l.120-130 et 323-331 :
- l'enfoncement et le relâchement comparent `CellAt` brut, non borné (`FloorToInt`) ;
- même case : `LeftClick(cell)` ;
- hors de la carte, `LeftClick` vide la trace, affiche « Clic hors de la carte : aucune sélection. » et appelle `Refresh()` ;
- il **ne désélectionne pas**.

#### Code actuel

`ClickedCell` revient à la même chose : `PickAt` n'est nul que hors de la carte, et la case brute de `Projection.CellAt` est alors hors des bornes. `LeftClick` traite une case nulle ou hors carte de la même façon (`BattleScene.cs:474-482`).

#### Sonde ciblée

Copie `relecture/ciblee/sonde`, code 0, 224 OK, soit les 218 et 6 lignes de sonde (`ciblee/sorties/sonde-smoke.txt`). **[EXÉCUTÉ ET RÉUSSI]**

- **D**, glissé entre deux cases brutes différentes, (−7,0) et (−6,−1) : **rien**. La trace reste à 3 et la sélection à P2, et le message « P2 : Destination (2,3) atteinte… » est conservé.
- **F**, clic sur place hors de la carte : « Clic hors de la carte : aucune sélection. ». La trace passe de 3 à 0, la sélection P2 est gardée et l'état ne change pas, comme à HEAD.
- **G**, glissé entre deux pixels de la même case brute (−7,0) : **un clic**. Le message passe de « Unité P2 sélectionnée. » à « Clic hors de la carte : aucune sélection. », comme à HEAD.

**Erratum de ma première relecture (m4)** : j'y écrivais « la trace passe de 3 à 0 et la sélection est perdue ». La sonde d'alors ne mesurait que la trace et le message. En fait, la sélection était gardée, et elle l'est encore. Le défaut portait sur la trace effacée et le message, pas sur la sélection.

---

### 7. Constats

#### Bloquants

Aucun.

#### Majeurs

Aucun. M2 n'est pas un constat de cette passe : il reste à arbitrer par le propriétaire, inchangé comme demandé.

#### Mineurs

**m-a. La touche F11 n'est couverte par aucun contrôle.** [EXÉCUTÉ ET RÉUSSI pour la preuve]

- Où : `BattleScene.cs`, le `case Key.F11`. Le contrôle des boutons de vue ne passe que par le bouton.
- Preuve :
  - **S29**, F11 sans effet : 218/218, non détecté ;
  - ma sonde I montre que le compteur suffit à la couvrir : deux F11 font passer `FullscreenToggles` de 2 à 4.
- Correction minimale : dans le contrôle « boutons de vue cliqués », ou juste après, ajouter deux `PressKey(root, Key.F11, Key.F11)` et exiger +2 sur `FullscreenToggles`.
- Ce manque existait depuis l'addendum et ne figurait pas dans ma première relecture.

#### Remarques

- **R-a. Le compteur de plein écran prouve la demande, pas l'effet** (S22b non détecté). C'est inhérent au mode headless, et le producteur le déclare au § 11.6. L'essai réel sous macOS reste à faire. [NON VÉRIFIÉ]
- **R-b. Le message du clic sur place hors de la carte n'est vérifié par aucun contrôle de la bataille** (S24b non détecté, 218/218).
  - Le manque est antérieur : les contrôles « hors de la carte » du prototype portent un autre message, « aucun ordre transmis ».
  - Ma sonde F en donne un modèle.
  - Ajouter ce contrôle est facultatif, mais peu coûteux.
- **R-c.** La limite « fenêtre plus étroite » du § 11.7 est probablement surestimée (§ 5).
- **R-d.** La légende « Vue » est centrée sous le groupe des cinq boutons, pas sous le bouton survolé. C'est lisible et cohérent avec la mesure. C'est un choix de présentation, pas un défaut.

---

### 8. Commandes exécutées

Sur l'arbre de travail du dépôt, sauf mention contraire. Les sorties sont dans `relecture/ciblee/sorties/`.

| # | Commande | Code | Durée | Sortie utile | État |
|---|---|---|---|---|---|
| 0 | `git status --short`, empreinte du contenu, HEAD, worktrees, Kowlting | 0 | — | § 2 | EXÉCUTÉ ET RÉUSSI |
| 1 | `dotnet build` | 0 | 1,9 s | 0 Warning(s), 0 Error(s) | EXÉCUTÉ ET RÉUSSI |
| 2 | `dotnet test` | 0 | 66,8 s | Passed! Failed: 0, Passed: 329, Total: 329 | EXÉCUTÉ ET RÉUSSI |
| 3 | `dotnet format --verify-no-changes` | 0 | 12,2 s | aucune sortie | EXÉCUTÉ ET RÉUSSI |
| 4 | `dotnet restore` du client | 0 | 1,3 s | à jour | EXÉCUTÉ ET RÉUSSI |
| 5 | `dotnet build` du client, Release, `--no-incremental` | 0 | 2,4 s | 0 W, 0 E | EXÉCUTÉ ET RÉUSSI |
| 6 | `dotnet build` du client, Debug, `--no-incremental` | 0 | 2,2 s | 0 W, 0 E | EXÉCUTÉ ET RÉUSSI |
| 7 | `dotnet format` du client, `--verify-no-changes` | 0 | 7,9 s | aucune sortie | EXÉCUTÉ ET RÉUSSI |
| 8 | `timeout 300 $GODOT --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | 9,0 s | **218** SMOKE OK ; 0 ligne ÉCHEC, EXCEPTION, ERROR ou WARNING ; « SMOKE : RÉUSSITE » | EXÉCUTÉ ET RÉUSSI |
| 9 | `bash scripts/harness/test-hooks.sh` | 0 | 1,6 s | « 75 tests, 0 échec(s) » | EXÉCUTÉ ET RÉUSSI |
| 10 | `git status --short` après les vérifications | 0 | — | identique au relevé 0 | EXÉCUTÉ ET RÉUSSI |
| 11 | `diff <(head -185 ok-actuel.txt) ok-base.txt`, base HEAD de la première relecture | 0 | — | **vide** : les 185 lignes sont identiques et dans l'ordre | EXÉCUTÉ ET RÉUSSI |
| 12 | `diff` entre ma relecture précédente (213 lignes) et l'état actuel (218) | 1, attendu | — | 1 ligne remplacée (193, DEBUG/F3) et 5 ajoutées : m4, m1, m2, légendes, m3 | EXÉCUTÉ ET RÉUSSI |
| 13 | Xvfb 1280×900 avec `--capture`, dans la copie `ciblee/actuel` | 0 | 18,1 s | **352** SMOKE OK (218 + 134 captures) ; 0 ÉCHEC ou EXCEPTION ; 6 lignes d'environnement (Vulkan, OpenGL 3, V-Sync, ERR_CANT_OPEN, audio) ; hors captures, identique au headless (`diff` vide) ; **134 captures identiques au pixel près à `producteur/captures-v7`** (`compare -metric AE` = 0 sur les 134) | EXÉCUTÉ ET RÉUSSI |
| 14 | `git diff --stat -- src/Bastion.Simulation tests .github scripts .claude CLAUDE.md docs/gameplay docs/decisions docs/references` | 0 | — | vide | EXÉCUTÉ ET RÉUSSI |
| 15 | `git diff --stat -- src/Bastion.Client.Godot/SmokeTest.cs` | 0 | — | vide | EXÉCUTÉ ET RÉUSSI |
| 16 | `grep -rn F3` dans le client (`*.cs`, `*.md`, `*.tscn`, `*.godot`) | 0 | — | 3 mentions dans le README, toutes « sans effet » ; uniquement dans le contrôle dans `BattleSmokeTest.cs` ; 0 dans `BattleScene.cs` et `BattleInterface.cs` | EXÉCUTÉ ET RÉUSSI |
| 17 | banc de 18 sabotages, `ciblee/scripts/sabotages_ciblee.py` | voir § 9 | 8 à 9 s chacun | — | EXÉCUTÉ |
| 18 | sonde ciblée, `ciblee/scripts/sonde-ciblee.cs.txt`, dans la copie `ciblee/sonde` | 0 | — | 224 OK ; sondes D, F, G, E, B/H et I | EXÉCUTÉ ET RÉUSSI |
| 19 | relevés finaux | 0 | — | § 2 : identiques | EXÉCUTÉ ET RÉUSSI |

`$GODOT` = `…/scratchpad/lot1c/godot/Godot_v4.7.2-stable_mono_linux_x86_64/Godot_v4.7.2-stable_mono_linux.x86_64`.

---

### 9. Sabotages

Un sabotage à la fois, dans la copie jetable `relecture/ciblee/sab`. Pour chacun : compilation Debug, puis contrôle fumée headless, puis restauration depuis `ciblee/actuel`.

- Restauration vérifiée : `cmp` sur les fichiers touchés, et `diff -rq` entre `sab/src` et le `src` du dépôt, vide.
- Toutes les compilations ont réussi.
- Témoin non saboté **S00** : code 0, 218 OK.

| Nº | Sabotage | Point | Code | OK | Échecs | Détecté | Contrôle en échec |
|---|---|---|---|---|---|---|---|
| S12 | plateau dessiné depuis la vue Hostile (H2 dessinée) | M1 | 1 | 215 | 3 | **oui** | « unités dessinées = unités de la vue du Joueur… (5 et 12…) », « H2, cachée… ni dans le dessin », « bataille de marche : les 10 unités… dessinées » |
| S30 | `DrawnUnits => View.Units`, plus S12 (témoin de dépendance) | M1 | 0 | 218 | 0 | non, attendu | montre que la garde repose sur `LastPainted` |
| S04 | bandeau : TU et énergie d'une autre unité | m1 | 1 | 217 | 1 | **oui** | « bandeau de P1 entamée… TU 56 / 60 Énergie 98 / 100… » |
| S05 | maximum de la jauge TU égal à la valeur | m1 | 1 | 217 | 1 | **oui** | « bandeau de P1 entamée… » |
| S20 | bouton « tourner à gauche » branché sur `RotateRight` | m2 | 1 | 215 | 3 | **oui** | « boutons de vue cliqués… », puis deux échecs d'atténuation en cascade |
| S21 | bouton de zoom avant débranché | m2 | 1 | 217 | 1 | **oui** | « boutons de vue cliqués… » |
| S22 | bouton plein écran : commande vide | m2 | 1 | 217 | 1 | **oui** | « boutons de vue cliqués… » |
| S22b | compteur gardé, `WindowSetMode` neutralisé | m2, limite | 0 | 218 | 0 | non | R-a, limite déclarée |
| S29 | touche F11 sans effet | hors liste | 0 | 218 | 0 | **non** | m-a |
| S15 | abonnement `banner.MouseEntered` retiré | m3 | 1 | 217 | 1 | **oui** | « survol effacé quand le pointeur passe… au bandeau, puis… au bouton DEBUG » |
| S23 | abonnement `DebugButton.MouseEntered` retiré | m3 | 1 | 217 | 1 | **oui** | même ligne |
| S24 | m4 réintroduit : hors de la carte, toute case vaut (−1,−1) | m4 | 1 | 217 | 1 | **oui** | « glissé gauche entre deux points hors de la carte… aucun effet » |
| S24b | message « Clic hors de la carte » supprimé | m4 | 0 | 218 | 0 | non | R-b, manque antérieur à HEAD |
| S25 | F3 rebranchée sur `ToggleDebug` | m6 | 1 | 217 | 1 | **oui** | « bouton DEBUG : ouvre et ferme… ; touche F3 sans effet… » |
| S26 | légende « Vue » longue (texte de l'infobulle) | m5 | 1 | 217 | 1 | **oui** | « légende « Vue »… (marges minimales : -26 px à gauche, 79 px à droite) » |
| S27r | légendes courtes déplacées de 100 px vers la gauche : seule la mesure peut échouer | m5 | 1 | 217 | 1 | **oui** | même ligne, « -52 px à gauche, 291 px à droite » |
| S28 | clic milieu glissé sans panoramique | R5 | 1 | 216 | 2 | **oui** | « clic sur le bandeau… » **et** « clic milieu glissé : la vue suit le pointeur… » |

**Bilan : 17 sabotages et un témoin.**
- 13 détectés.
- 4 non détectés :
  - S30, non détecté comme attendu : c'est un témoin de dépendance ;
  - S22b, une limite déclarée ;
  - S24b, un manque antérieur ;
  - S29, le constat m-a.
- Les sept sabotages qui passaient inaperçus à la première relecture (S04, S05, S12, S15, S20, S21, S22) sont tous détectés.

---

### 10. Limites de cette relecture

- [NON VÉRIFIÉ] Aucun essai sous macOS, sur un écran réel ou Retina, ni avec des périphériques physiques. Restent non vérifiés :
  - l'effet réel du plein écran ;
  - l'affichage de l'infobulle native ;
  - Fn+← pour Origine ;
  - le sens du défilement à deux doigts.
- [NON VÉRIFIÉ] Je n'ai pas rejoué le lancement ordinaire hors contrôle fumée dans cette passe. `WindowSetup.cs`, `project.godot` et `PrototypeScene.cs` n'ont pas changé, comme le confirme `diff -rq` contre `relecture/actuel`.
- [INSPECTÉ SEULEMENT] Ma remarque sur `aspect = expand` (§ 5) repose sur le fonctionnement documenté de Godot, pas sur une mesure des marges dans une fenêtre réduite.
- [INSPECTÉ SEULEMENT] Les icônes et les légendes ont été jugées sur les captures agrandies du producteur. Mes propres captures Xvfb leur sont identiques au pixel près.
- Le rapport de fin de mandat `docs/reviews/…` n'existe pas encore et n'a pas été relu.

---

### 11. Complément : contrôle F11

Cette vérification fait suite au constat m-a et correspond au § 11.8 du rapport du producteur. Les règles restent les mêmes : rien n'est écrit dans le dépôt, et le sabotage tourne dans la copie jetable `relecture/ciblee/f11/`.

#### Ce qui a changé

**[EXÉCUTÉ ET RÉUSSI]** J'ai comparé le dépôt à ma copie relue `ciblee/actuel` avec `diff -rq` et `diff -u`. Deux fichiers seulement diffèrent :

- **`BattleSmokeTest.cs`, +14/−3**, ligne vide comprise :
  - un contrôle ajouté après celui des légendes : deux `PressKey(root, Key.F11, Key.F11)`, avec `FullscreenToggles` à +1 puis à +2, l'état inchangé et P2 toujours sélectionnée ;
  - trois lignes de documentation de `PresentationAsync` réécrites pour citer « touche F11 ».
- **`README.md`, une ligne** : la description du contrôle fumée de la présentation cite désormais la touche F11.

Aucun autre changement. Le code du jeu n'est pas touché.

#### Vérifications

| # | Commande | Code | Durée | Sortie utile | État |
|---|---|---|---|---|---|
| 20 | `git status --short` et empreinte du contenu, avant | 0 | — | status identique aux relevés précédents (sha256 `63d95592…`) ; empreinte `28acd33f…`, changée par cette passe | EXÉCUTÉ ET RÉUSSI |
| 21 | `dotnet build` du client, Debug, `--no-incremental` | 0 | 2,4 s | 0 Warning(s), 0 Error(s) | EXÉCUTÉ ET RÉUSSI |
| 22 | `dotnet build` du client, Release, `--no-incremental` | 0 | 2,7 s | 0 Warning(s), 0 Error(s) | EXÉCUTÉ ET RÉUSSI |
| 23 | `dotnet format` du client, `--verify-no-changes --no-restore` | 0 | 8,7 s | aucune sortie | EXÉCUTÉ ET RÉUSSI |
| 24 | contrôle fumée headless | 0 | 8,9 s | **219** SMOKE OK, 0 ligne ÉCHEC, EXCEPTION, ERROR ou WARNING, « SMOKE : RÉUSSITE ». Les 185 premières lignes sont identiques à la base HEAD (`diff` vide). Par rapport aux 218 lignes de la relecture ciblée, une seule ligne est ajoutée, en **213** : « touche F11 appuyée deux fois : deux bascules du plein écran demandées, comme par le bouton ; sans effet de jeu » | EXÉCUTÉ ET RÉUSSI |
| 25 | S00 et S29 dans la copie jetable `ciblee/f11/sab`, restaurée ensuite (`diff -rq` contre le dépôt vide) | 0 / 1 | — | S00, témoin : 219 OK. **S29, F11 sans effet : code 1, 218 OK, 1 échec**, la ligne « touche F11 appuyée deux fois… ». **Détecté** | EXÉCUTÉ ET RÉUSSI |
| 26 | relevés finaux | 0 | — | `git status --short` identique (`63d95592…`) ; empreinte `28acd33f…` identique à celle du relevé 20 ; HEAD `7119afb` ; un seul worktree ; Kowlting à 0 ligne | EXÉCUTÉ ET RÉUSSI |

#### Avis

**Favorable. Le constat m-a est levé.**

Le contrôle est minimal et passe par le même chemin que les autres touches. Il vérifie que F11 demande la même bascule que le bouton, sans effet de jeu.

Sa limite est la même que celle du bouton (R-a) : il prouve la demande de bascule, pas le changement réel de mode de la fenêtre. Ce point reste [NON VÉRIFIÉ] sans affichage réel.

Les autres conclusions de cette relecture ciblée sont inchangées.
