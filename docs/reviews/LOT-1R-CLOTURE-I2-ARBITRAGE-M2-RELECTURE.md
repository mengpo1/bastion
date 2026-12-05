# LOT-1R, décision M2 (option B) : relecture indépendante

> **Note du coordinateur (hors relecture).** La relecture est reproduite sans modification. `relecture/` désigne le dossier de travail de la session, conservé hors dépôt. Après la relecture ciblée (annexe), le coordinateur a remplacé l'expression « seule unité sélectionnable » (remarque r-B) dans deux commentaires et dans le README ; c'est un changement de texte seul, suivi de tous les contrôles (rapport, § 5).

**Date :** 5 décembre 2026. **Relecteur :** agent distinct du producteur et du coordinateur ; avis consultatif, la validation finale appartient au propriétaire.

**Objet :** correctif non commité de `claude/lot-1r-i2-deplacements-multi-unites`, HEAD `e55eb9a13fba53ea96a87ee07aec7a3533c53f16` : `src/Bastion.Client.Godot/BattleBoard.cs`, `BattleScene.cs`, `BattleSmokeTest.cs`, `README.md` ; archive du mandat et ligne d'index de `docs/mandates/README.md` (coordinateur).

**Pièces** (relatives à `relecture/`) : `releves/` (sorties brutes), `sabotages/` et `sabotages-base/` (banc, sorties, `resultats.json`), `scripts/` (banc et sondes), `captures-xvfb/` (147 captures), copies jetables `base/` (git archive `e55eb9a`), `actuel/` (arbre de travail), `sab/`, `sab-base/`, `sonde-*`.

Étiquettes : **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]**, **[NON VÉRIFIÉ]**.

## 1. Avis

**Favorable sous réserve.**

Le code applique l'option B de façon simple : une ligne de règle, `HasClickPriority => !IsBody(unit)`. Le clic et le survol passent toujours par le même `PickAt`. Le client ne recalcule aucune règle. La simulation, le harnais et les registres sont intacts. Les 185 premières lignes du contrôle fumée sont identiques à la base. Les quatre sabotages demandés sont détectés.

Réserves :
- **M-1 (majeur).** Le changement retire la seule vérification positive de l'atténuation des unités Hostiles ou Neutres, une règle validée et toujours active. Ce n'est pas signalé.
- **M-2 (majeur, à soumettre).** La règle « l'unité dessinée le plus devant l'emporte » rend un soldat du Joueur placé derrière une unité non-Joueur en partie insélectionnable, même quand cette unité est atténuée. C'est une interprétation que la décision ne tranche pas : elle parle du terrain, pas des autres unités.
- **Corps exclus de la priorité (mineur, à signaler).** Ce choix s'écarte de la lettre de la décision. Son effet mesuré est infime.
- **Mineurs.** Couverture des tests et procédure manuelle.

## 2. Constats

### Bloquants

Aucun.

### Majeurs

**M-1 — Garde perdue : plus aucun contrôle n'affirme qu'une unité Hostile ou Neutre est atténuée.** [EXÉCUTÉ ET RÉUSSI pour la preuve]
- **Emplacement.** `BattleSmokeTest.cs:843-851`. Avant, dans la base : `BattleSmokeTest.cs:819`, `scene.MaskingUnits.SetEquals([H1])`.
- **Ce qui a changé.** Le contrôle modifié est passé de « seule H1 est atténuée » à `MaskingUnits.Count == 0`. Désormais, tous les usages de `MaskingUnits` dans le contrôle fumée (lignes 829, 834, 840 et 850) affirment un ensemble vide. Le README retire du même geste, à la ligne 241, « et celle de H1 au survol de (4,2) ».
- **La règle reste en vigueur.** Le README la décrit toujours : ligne 175, « les unités Hostiles ou Neutres placées devant la case survolée ou l'unité sélectionnée » deviennent transparentes ; voir aussi la ligne 198. Elle s'applique encore sous M2. Ma sonde (`releves/24-sonde3.txt`) le montre : au survol d'un point visible de (4,3), l'ensemble des unités atténuées vaut `[H1]`, quelle que soit l'unité sélectionnée, et `[H1,N1]` quand P4 est sélectionnée en (0,0). La capture `captures-xvfb/bataille-27-…` montre H1 translucide devant P1.
- **Preuve par sabotage S11** : `MaskingUnits` toujours vide (`.Where(unit => false && …)`).
  - Sur l'état actuel : code 0, 223 OK. **Non détecté.**
  - Sur la base `e55eb9a` : code 1, 218 OK. Échec de la ligne 215, « … seule H1, placée devant, est atténuée ». **Détecté.**
- **Conséquence.** On pourrait supprimer l'atténuation des unités, validée par le propriétaire parmi les huit essais graphiques, sans qu'aucun contrôle ne le signale. Le changement a affaibli la non-régression, alors que le mandat demande d'en ajouter.

**M-2 — Priorité entre unités : « la plus devant l'emporte » ôte au soldat du Joueur une partie de sa surface cliquable.** [EXÉCUTÉ ET RÉUSSI pour la mesure]
- **Emplacement.** `BattleBoard.cs:138-148` (clé de profondeur appliquée à toutes les unités non-corps) et `BattleBoard.cs:364`.
- **Avant M2.** Un clic sur la silhouette d'un soldat du Joueur le sélectionnait, même à travers une unité Hostile ou Neutre dessinée devant.
- **Maintenant.** L'unité non-Joueur dessinée devant prend le clic, et le moteur refuse sa sélection.
- **Ce que dit le mandat.** La décision fixe la priorité « sur le terrain situé derrière elle » et demande de « conserver les règles de sélection ». Elle ne dit pas ce qui se passe quand deux unités se recouvrent.
- **Mesures** (`releves/25-sonde4.txt`, `releves/23-sonde2-actuel.txt` ; comptes au pixel près sur toute la zone du plateau) :
  - P1 sélectionnée en (4,2), dans l'orientation initiale, derrière H1 **atténuée** (capture 27) : 10 685 pixels visaient P1 avec l'ancienne règle, 4 140 avec la nouvelle. Les 6 545 autres (61 %) visent désormais la H1 translucide. Le joueur voit P1 à travers H1, mais un clic sur la partie visible de P1 donne « Sélection de H1 refusée ».
  - Bataille de marche au départ, orientation 1 : la surface cliquable de P6 passe de 20 406 à 3 411 pixels (−83 %), celle de P5 de 20 406 à 8 374 (−59 %).
  - Les lignes 204 et 210 du contrôle fumée en sont la trace. N1 couvre désormais le centre de (0,2) et le torse de P2 à 0,60 de sa hauteur, dans l'orientation 3. Ma sonde de visée (`releves/21-sonde-actuel.txt`) le confirme : `SONDE AIM (0,2) rot=3 REPLI (centre vise (1,1))`.
- **Conséquence.** Le choix se défend : on clique ce qui est peint par-dessus. Mais il modifie une ergonomie de sélection validée, sans que le propriétaire l'ait tranché. Le rapport du producteur présente les lignes 204 et 210 comme de simples valeurs interpolées à arbitrer, non comme un choix de comportement. **À soumettre au propriétaire**, avec l'alternative : priorité du Joueur sur les autres unités, puis des autres unités sur le terrain.

### Mineurs

**m-1 — Corps exclus de la priorité : écart à la lettre de la décision, effet mesuré infime ; à signaler au propriétaire.** [EXÉCUTÉ ET RÉUSSI pour la mesure]
- **Ce que disent les textes.**
  - Mandat, ligne 18 : « La silhouette d'une unité visible, quel que soit son camp ».
  - Option (b) soumise au propriétaire (`docs/reviews/LOT-1R-ADDENDUM-2-PRESENTATION-ERGONOMIE.md`, § 13, point 2) : « donner la priorité du clic à toutes les silhouettes ».
  - Aucune exception n'est faite pour les corps, que le § 6.3 de ce même rapport traitait pourtant à part.
- **Origine.** L'exclusion (`BattleBoard.cs:364`, via `IsBody`, morts **et** inconscients) est un choix du coordinateur, transmis au producteur.
- **Mesure** (`releves/21-sonde-actuel.txt`) : donner la priorité aux corps ne changerait que **134 à 138 pixels par orientation**, à 140,7 px par case, soit environ 2,7 % d'un losange. Ce sont tous des pixels de la dalle de H3 au-dessus de la case juste derrière elle : (1,2) ou (1,4). La proportion ne dépend pas du zoom (projection linéaire).
- **Le sabotage S2 (corps prioritaires)** ne fait échouer que le contrôle ajouté (e) : 222 OK, ligne 221. Aucun des 185 contrôles antérieurs, essais d'I2 compris (P2 traverse H3 vers (2,3)), ne dépend de ce choix.
- **Dans les deux variantes, un clic sur une dalle donne une marche, jamais un refus :** vers la case du sol derrière, ou vers la case du corps, traversable et verte. Le but protecteur de M2, éviter une marche involontaire vers une case cachée derrière une unité, n'est donc ni servi ni desservi de façon notable.
- **Conclusion.** Choix acceptable, mais c'est une interprétation d'une décision du propriétaire. À signaler explicitement dans le rapport (CLAUDE.md § 9 : soumettre au propriétaire les modifications de règles adoptées). Le commentaire de `BattleBoard.cs:359-363`, « sa dalle basse ne masque pas le terrain », est inexact : elle en masque environ 136 pixels.

**m-2 — Propriétés annoncées et non gardées par les contrôles.** [EXÉCUTÉ ET RÉUSSI]

Sabotages non détectés, 223 OK et code 0 pour chacun ; tableau au § 4.
- **S5, inconscients prioritaires.** Le contrôle (e) n'essaie qu'un mort, H3. L'exclusion des inconscients, annoncée au README (ligne 179) et dans le commentaire, n'est gardée par rien.
- **S6, unités non-Joueur inaptes exclues.** « Quel que soit son état » (`BattleBoard.cs:360-361`) n'est pas gardé. Le producteur le reconnaît (« sans contrôle dédié »).
- **S8, priorité réduite à la moitié haute de la silhouette.** Les points essayés sur H1 et N1, ainsi que le contrôle (d), tombent tous dans la moitié haute. Une mise en œuvre partielle, où un clic sur les jambes de H1 viserait une case derrière, passerait donc inaperçue.
- **S9, première unité de la vue retenue au lieu de la plus devant.** H1 précède H2 dans l'ordre de la vue, et N1 précède P2. Le contrôle (a) ne garde donc la règle « la plus devant l'emporte » que contre une comparaison inversée (S10 du producteur), pas contre un choix par ordre d'identifiant. L'affirmation du rapport du producteur (§ 4.4, « ce qui vérifie aussi “l'unité dessinée le plus devant l'emporte” ») est trop forte.
- **Mise en œuvre actuelle.** Elle est correcte sur ces quatre points, par lecture et par mes sondes. Seule la détection d'une régression manque.

**m-3 — Procédure manuelle : étapes 4, 5 et 6 non adaptées pour des cases dont H1 couvre le centre.** [EXÉCUTÉ ET RÉUSSI pour la mesure]
- **Emplacement.** `README.md:223-225`.
- **Seule (4,2) a été traitée.** Dans l'orientation initiale de la bataille de marche, ma sonde (`releves/21-sonde-actuel.txt`, `releves/23-sonde2-actuel.txt`) montre que le centre de trois autres cases de la procédure tombe sur la silhouette de H1 :
  - **(4,3)**, étape 4 : 1 200 pixels visables sur environ 4 900, soit 24 %, contre 4 900 avant ;
  - **(3,1)**, étape 5 : 1 951 pixels, soit 39 % ;
  - **(5,4)**, étape 6 : 1 396 pixels, soit 28 %.
- **Effet pour le testeur.** Un clic au milieu de ces cases donne « Sélection de H1 refusée » au lieu de la marche ou du refus « hors de la zone » attendus.
- **Ce qui reste juste.** Ces cases restent visables sur leur partie dégagée, et la boîte de survol guide le testeur : la procédure reste exécutable. Le texte de l'étape 5 sur (4,2) est juste : refus sur H1, puis Q, marche par (3,2), puis E. Il est vérifié par les lignes 166 à 169 et par la sonde (`SONDE WALK (4,2) tours=1`).
- **Conséquence.** Faux négatif possible lors d'un nouvel essai du propriétaire.

### Remarques

- **r-1 — Rapport du producteur incomplet sur les visées décalées.** [EXÉCUTÉ ET RÉUSSI] Le producteur ne cite que (5,4). Ma sonde de visée montre que cinq des 185 contrôles visent désormais hors du centre :
  - ligne 162, (4,3) ;
  - ligne 166, (3,1) ;
  - ligne 170, (5,4) ;
  - ligne 171, (3,0), sous H2 ;
  - ligne 178, (0,0), sous N1.

  Le contrôle de la ligne 168, (4,2), passe en plus par un quart de tour. L'affirmation « toutes les autres visées trouvent un point » reste exacte. Mais « 185 lignes identiques » masque que six de ces contrôles cliquent désormais en un autre point.
- **r-2 — Une unité atténuée retient toujours le clic.** [EXÉCUTÉ ET RÉUSSI, sonde 3] Au survol de la partie visible de (4,3), H1 devient translucide. Si le pointeur passe ensuite sur H1, le survol saute sur H1, qui redevient opaque. C'est cohérent avec « silhouette visible », mais peut surprendre. Ce point est lié à M-2.
- **r-3 — La silhouette de visée est l'enveloppe de la boîte d'emprise, plus large que la figure peinte.** [INSPECTÉ SEULEMENT] Voir `BattleBoard.cs:393` ; jambes à 0,62 de l'emprise, tête ronde. C'était déjà le cas pour les soldats du Joueur ; cela vaut désormais pour toutes les unités. Effet pratique faible : le surplus tombe surtout sur la case de l'unité et ses voisines immédiates.
- **r-4 — Cases cachées.** [EXÉCUTÉ ET RÉUSSI pour ce scénario ; NON VÉRIFIÉ en général]
  - Au départ de la bataille de marche, 12 cases sans unité, dont une infranchissable, (3,4), sont entièrement couvertes (0 pixel) dans au moins une orientation ; dans l'orientation 0 : (4,2), (5,3) et (6,3).
  - **Aucune** des 38 cases sans unité n'est cachée dans les quatre orientations. Le mandat (« accessibles en changeant l'orientation ») est donc tenu ici.
  - Le zoom ne change rien : les proportions ne dépendent pas de l'échelle. En général, une case entourée d'unités hautes pourrait rester cachée dans les quatre vues ; rien ne le garantit.
- **r-5 — Expression dupliquée.** [INSPECTÉ SEULEMENT] `CorpseHeightCells * Projection.CellWidthMm` figure en `BattleBoard.cs:120` (nouvel accesseur) et en `BattleBoard.cs:369` (`TopMm`). Si l'un change, le contrôle (e) peut viser hors de la dalle. S2 garde l'état actuel.
- **r-6 — `git fetch origin main` du producteur.** [EXÉCUTÉ ET RÉUSSI pour le constat] `.git/FETCH_HEAD` est daté de 16:33:45. `origin/main` vaut `9d02c8a`, sans nouvelle entrée de reflog. L'opération est sans effet sur la branche, l'index et l'arbre de travail. CLAUDE.md § 5 prescrit d'ailleurs cette commande au démarrage de chaque lot.
- **r-7 — Travail du coordinateur restant.** [EXÉCUTÉ ET RÉUSSI] La ligne d'index renvoie à `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md`, qui n'existe pas encore (`ls` : « No such file or directory »). « Consigner les résultats de validation du propriétaire » (mandat, ligne 30) n'est pas encore fait dans l'arbre.

## 3. Points vérifiés

1. **Option B, clic et survol.** [EXÉCUTÉ ET RÉUSSI]
   - `HasClickPriority => !IsBody(unit)` (`BattleBoard.cs:364`) ; `UpdateHover` (`BattleScene.cs:585`) et `ClickedCell` (`BattleScene.cs:252`) passent tous deux par `PickAt`.
   - Les sabotages S1, S3 et S4 sont détectés. S7, où le clic passe par le sol et le survol est inchangé, est détecté (code 2).
   - Par construction, un point situé sur une silhouette non-corps rend la case d'une unité. Une case occupée par une unité consciente n'est jamais dans la zone. Un tel clic ne peut donc donner qu'une demande de sélection (`LeftClick`, inchangé, `BattleScene.cs:478-509`), jamais une marche.
2. **Rien d'anticipé.** [INSPECTÉ SEULEMENT] Aucune action nouvelle. Un clic sur une unité Hostile ou Neutre suit `SelectAmong`, avec le refus `NotOwnUnit` du moteur (captures 100 et 102 regardées).
3. **Le client ne recalcule aucune règle ; intégrité.** [EXÉCUTÉ ET RÉUSSI]
   - `git diff --stat HEAD` est vide sur `src/Bastion.Simulation`, `tests`, `.github`, `scripts`, `.claude`, `CLAUDE.md`, `docs/gameplay`, `docs/decisions` et `docs/references`, ainsi que sur `SmokeTest.cs`, `PrototypeScene.cs`, `ViewProjection.cs`, `BattleInterface.cs`, `BattleScenarios.cs`, `WindowSetup.cs` et `project.godot`.
   - Seuls cinq fichiers suivis sont modifiés, plus un fichier non suivi, l'archive du mandat.
4. **Empreintes.** [EXÉCUTÉ ET RÉUSSI]
   - Archive du mandat : `ce17ff21a1d77257b59814011fb53033fe9287dc5c1fe657389bd0cb06a23993`, égale à la ligne d'index. 2 148 octets, UTF-8, saut de ligne final.
   - `.cs` et README : empreintes égales à celles du rapport du producteur (`fa8b38ab…c25e`, `7c855ee6…cd26`, `d256e42a…bf48`, `7089f595…ed25`).
5. **185 premières lignes.** [EXÉCUTÉ ET RÉUSSI] `diff` vide entre la base `e55eb9a` (git archive, compilée et exécutée : 219 OK) et l'état actuel (223 OK). SHA-256 des deux extraits : `e208b034f41153e464abe8e1eb223de4a3b470ab4ddeb82853341912ed59dc3d`, celle qu'annonce le producteur. La ligne 186 est la même des deux côtés.
6. **Contrôles de présentation : de 34 à 38.** [EXÉCUTÉ ET RÉUSSI] Le `diff` complet de la base à l'état actuel ne montre que :
   - la ligne 215 modifiée (voir M-1) ;
   - les lignes 218 à 221 ajoutées : (d) (4,2) après un quart de tour, (a) H1 devant H2, (b) N1, (e) dalle de H3 ;
   - les lignes 204 et 210, changées par leurs seules valeurs interpolées : point (921, 420) → (893, 420) ; part 0.60 → 0.75 et point (973, 355) → (973, 324). Le code de `WalkTo` et de `SelectAtProjectedPoint` est inchangé (hunks du diff). La cause est N1, désormais prioritaire (voir M-2).
7. **Tour de vue de `Walk`.** [EXÉCUTÉ ET RÉUSSI]
   - Il ne s'active que pour (4,2) (sonde : `tours=1`, tous les autres `tours=0`).
   - La visée passe par `Aim` → `TryAim` → `scene.PickAt`, puis le clic par `PushInput` → `ClickedCell` → `PickAt` : aucun contournement.
   - L'orientation est rétablie, sinon une exception est levée (`BattleSmokeTest.cs:510-515`) : le sabotage S10, touche E sans effet, donne le code 2 et « Orientation 1 après la marche vers (4,2), 0 attendue. ».
   - Un quart de tour suffit : (4,2) a 4 740 pixels visables dans l'orientation 1.
8. **(4,2) entièrement cachée dans l'orientation 0.** [EXÉCUTÉ ET RÉUSSI] 0 pixel visable sur tout le plateau, au pixel près. Le producteur ne l'avait établi que par échantillonnage (361 points).
9. **Les nouveaux contrôles échouent pour la bonne raison.** [EXÉCUTÉ ET RÉUSSI] Chaque contrôle nouveau ou modifié échoue sous au moins un sabotage :
   - 215 : S1, S3 ;
   - 218 et 219 : S1, S3 ;
   - 220 : S1, S4 ;
   - 221 : S2.

   Les prémisses de `ClickThrough` (case derrière verte, sol sous le point, profondeur) font échouer le contrôle si elles manquent ; il ne peut pas passer à vide.
10. **Captures.** [EXÉCUTÉ ET RÉUSSI ; contenu INSPECTÉ]
    - Mes 147 captures Xvfb : les 13 de la sélection du producteur sont identiques octet pour octet aux siennes (`cmp`). Le producteur note par ailleurs que 90 = 97 et 98 = 99 ; c'est confirmé.
    - Regardées : 90 (boîte de survol et étiquette sur H1, H1 opaque) ; 100 (refus pour H1, P1 en 60 / 60) ; 102 (refus pour N1) ; 103 (boîte sur (1,2), derrière la dalle de H3) ; 96 (orientation 1, boîte sur (4,2)) ; 26 (P1 en (4,2), trace) ; 27 (retour à l'orientation 0, H1 atténuée devant P1).
    - La numérotation `bataille-42-presentation-touche-5` annoncée par le README est confirmée.
11. **Notice.** [INSPECTÉ SEULEMENT, avec mesures]
    - `README.md:179` : la règle est juste et conforme au code. « Jamais une marche vers une case cachée derrière elle » vaut pour les unités non-corps, la phrase sur les corps la précède.
    - L'étape 5 est juste pour (4,2), incomplète pour (3,1) (m-3).
    - `README.md:241` : la description est juste, mais elle documente la perte de M-1.
    - Les commentaires de `PickAt` (plateau et scène) et de `HasClickPriority` sont justes, sauf « ne masque pas le terrain » (m-1).
12. **Dépôt intact après ma relecture.** [EXÉCUTÉ ET RÉUSSI] HEAD, `git status`, empreintes, `git diff | sha256sum`, liste de stash et `origin/*` sont identiques avant et après (`releves/00-etat-initial.txt`, `releves/99-etat-final.txt`). Les compilations et Godot n'ont écrit que dans des dossiers ignorés (`bin/`, `obj/`, `.godot/`).

## 4. Tableau des sabotages

Copie jetable `sab/`, issue de l'arbre de travail sans `.git`, `bin`, `obj` ni `.godot`. Chaque sabotage remplace un texte exact (une seule occurrence exigée), puis enchaîne `dotnet build <client> --no-restore` (0 avertissement, 0 erreur à chaque fois) et le contrôle fumée headless. Le fichier est restauré depuis `actuel/` et vérifié par `cmp` après chaque essai, puis l'ensemble de nouveau en fin de banc. Le dépôt n'a jamais été touché. Les numéros de ligne sont ceux des lignes « SMOKE » de la sortie.

| N° | Sabotage | Fichier | Code | OK | Échecs | Détecté |
|---|---|---|---:|---:|---|---|
| T0 | témoin, sans sabotage | — | 0 | 223 | — | — |
| S1 | ancienne règle « Joueur seul » : `unit.Side == Side.Player && !IsBody(unit)` | BattleBoard.cs | 1 | 219 | 215, 218, 219, 220 | **oui** |
| S2 | corps prioritaires : `=> true` | BattleBoard.cs | 1 | 222 | 221 | **oui** |
| S3 | Hostiles exclus : `unit.Side != Side.Hostile && !IsBody(unit)` | BattleBoard.cs | 1 | 220 | 215, 218, 219 | **oui** |
| S4 | Neutres exclus : `unit.Side != Side.Neutral && !IsBody(unit)` | BattleBoard.cs | 1 | 222 | 220 | **oui** |
| S5 (mien) | inconscients prioritaires : `unit.Condition != UnitCondition.Dead` | BattleBoard.cs | 0 | 223 | — | **non** |
| S6 (mien) | unités non-Joueur inaptes exclues | BattleBoard.cs | 0 | 223 | — | **non** |
| S7 (mien) | clic par la case du sol, survol inchangé (`ClickedCell => Projection.CellAt`) | BattleScene.cs | 2 | 198 | 199 + exception `NullReferenceException` | **oui** |
| S8 (mien) | priorité limitée à la moitié haute de la silhouette | BattleBoard.cs | 0 | 223 | — | **non** |
| S9 (mien) | première unité de la vue retenue au lieu de la plus devant (`if (best is null)`) | BattleBoard.cs | 0 | 223 | — | **non** |
| S10 | touche E sans effet (rejoue le S09 du producteur) | BattleScene.cs | 2 | 167 | exception « Orientation 1 après la marche vers (4,2), 0 attendue. » | **oui** |
| S11 (mien) | aucune unité atténuée (`MaskingUnits` toujours vide) | BattleBoard.cs | 0 | 223 | — | **non** |
| T0-base | témoin sur la base `e55eb9a` | — | 0 | 219 | — | — |
| S11-base | S11 sur la base `e55eb9a` | BattleBoard.cs | 1 | 218 | 215 | **oui** (garde perdue depuis : M-1) |

**Totaux sur l'état actuel :** 11 sabotages, plus un témoin.
- **Détectés : 6.** S1, S2, S3, S4, S7, S10.
- **Non détectés : 5.** S5, S6, S8, S9, S11.
- **Les quatre demandés** (S1 à S4) sont détectés, avec les mêmes chiffres que le producteur (ses S01 à S04 et S09).
- **Témoins sur la base :** S11 y est détecté.

Les autres sabotages du producteur (S05 à S08, S10) n'ont pas été rejoués : **[NON VÉRIFIÉ]**.

## 5. Commandes exécutées

Dans le dépôt (`/home/user/bastion`), sans écriture suivie :

| # | Commande | Code | Durée | Relevé |
|---|---|---:|---:|---|
| 1 | `dotnet build` | 0 | 2,0 s | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | 0 | 63,7 s | « Passed! - Failed: 0, Passed: 329, Skipped: 0, Total: 329 » |
| 3 | `dotnet format --verify-no-changes` | 0 | 11,5 s | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | 0 | 1,4 s | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet restore <client>` | 0 | 1,0 s | « All projects are up-to-date for restore. » |
| 6 | `dotnet build <client> --configuration Release --no-restore` | 0 | 0,9 s | 0 / 0 |
| 7 | `dotnet build <client> --no-restore` (Debug ; DLL du 16:31:30, postérieure à `BattleSmokeTest.cs`, du 16:31:28) | 0 | 1,1 s | 0 / 0 |
| 8 | `dotnet format <client> --verify-no-changes --no-restore` | 0 | 7,8 s | aucune sortie |
| 9 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | 8,6 s | 223 « SMOKE OK », 0 « ÉCHEC », 0 « EXCEPTION », 0 `ERROR`, 0 `WARNING`, « SMOKE : RÉUSSITE » |
| 10 | `timeout 400 xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" --path src/Bastion.Client.Godot -- --smoke-test --capture=<relecture/captures-xvfb>` | 0 | 17,6 s | 370 OK, dont 147 captures ; 0 échec ; 6 lignes `ERROR`/`WARNING` d'environnement (Vulkan, V-Sync, `ERR_CANT_OPEN`, audio) ; hors captures, sortie identique au headless |
| 11 | `git status`, `git diff`, `sha256sum`, `git rev-parse`, `git reflog show origin/main`, `git archive e55eb9a` (lecture) | 0 | — | état initial égal à l'état final |

Dans les copies jetables :

| # | Commande | Code | Durée | Relevé |
|---|---|---:|---:|---|
| 12 | `base/` : compilation Debug, puis contrôle fumée headless | 0 / 0 | 6,0 s / 8,0 s | 219 OK |
| 13 | `actuel/` : compilation Debug, puis contrôle fumée headless | 0 / 0 | 2,4 s / 8,3 s | 223 OK, sortie identique à celle du dépôt |
| 14 | `diff` des 185 premières lignes OK, puis du tout | 0 | — | 185 identiques ; différences aux lignes 204, 210, 215 et 218 à 221 seulement |
| 15 | banc `scripts/banc.py` (T0, S1 à S11) | voir § 4 | 6 à 11 s par essai | `sabotages/console.txt`, `sabotages/resultats.json` |
| 16 | banc sur `sab-base/` (T0, S11) | voir § 4 | environ 10 s | `sabotages-base/` |
| 17 | sonde 1 (visées et tours de `Walk`, base et actuel) et sonde 2 (comptes au pixel près, 4 orientations, ancienne règle, règle actuelle, corps prioritaires) | 0 / 0 | 8 s / 134 s | `releves/21-*`, `releves/23-*` ; 219 et 223 OK malgré la sonde |
| 18 | sonde 3 (atténuation sous M2) et sonde 4 (surface de P1 derrière H1 atténuée) | 0 / 0 | environ 10 s et 40 s | `releves/24-sonde3.txt`, `releves/25-sonde4.txt` ; 223 OK |

`$GODOT` désigne Godot 4.7.2 stable mono officiel (`ed1daf0bf`), le binaire indiqué par le coordinateur.

## 6. Limites

- **[NON VÉRIFIÉ]** Souris, pavé tactile, clavier et écran réels ; macOS ; Windows. Clics, survol et touches sont simulés (`PushInput`).
- **[NON VÉRIFIÉ]** La CI GitHub : rien n'est poussé.
- **[NON VÉRIFIÉ]** Les sabotages S05 à S08 et S10 du producteur ne sont pas rejoués.
- **Portée des mesures au pixel près.** Elles portent sur l'état de départ de la bataille de marche (sondes 1 et 2) et sur P1 en (4,2) (sonde 4), au zoom initial (140,7 px par case). Les proportions ne dépendent pas du zoom (projection linéaire) ; les pixels en limite de silhouette peuvent varier de quelques unités.
- **[NON VÉRIFIÉ]** L'accessibilité de toute case par rotation, dans une configuration quelconque (r-4).
- **Jugements de lecture.** L'appréciation de M-2 et de m-1 au regard de l'intention du propriétaire est un jugement de relecteur ; la décision appartient au propriétaire.

---

# Annexe — Relecture ciblée des corrections

**Date :** 5 décembre 2026. Mêmes règles que la première relecture : lecture seule du dépôt, essais dans des copies jetables, étiquettes **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]**, **[NON VÉRIFIÉ]**.

**Objet :** arbre de travail sur HEAD `e55eb9a`, comparé par `git diff` à `e55eb9a` ; § 9 du rapport du producteur.

Empreintes relevées au début de cette passe :
- `BattleBoard.cs` : `07329fb2…3cda` ;
- `BattleScene.cs` : `1dfe0e37…0dda` ;
- `BattleSmokeTest.cs` : `5511c2fb…3ce2` ;
- `README.md` : `ba483ae2…9f0c`.

Ce sont celles du § 9.2 du producteur.

**Pièces**, relatives à `relecture/` :
- `v2/releves/` : sorties brutes, sondes, états initial et final ;
- `v2/sabotages/` et `v2/sabotages-base/` : banc ;
- `scripts/sabotages-v2.json` et `scripts/banc-v2.py` ;
- `v2/captures-xvfb/` : 154 captures ;
- `v2/cmp/` : essai d'équivalence des comparaisons ;
- copies jetables `v2/actuel/`, `v2/sab/` et `v2/sonde/`.

## A.1 Avis

**Favorable.** Aucun constat bloquant, aucun majeur.
- M-1, M-2, m-1 et m-3 sont traités.
- La règle mise en œuvre est exactement celle que décrit le coordinateur.
- Les six sabotages demandés sont tous détectés.

Une condition reste, à laquelle le coordinateur s'est déjà engagé : **soumettre la règle à trois niveaux au propriétaire.** Elle tranche deux points que la décision M2 ne fixait pas :
- la priorité entre unités ;
- l'inclusion des corps.

Restent trois mineurs de couverture, non nouveaux, et des remarques.

## A.2 Règle mise en œuvre (question 1) **[EXÉCUTÉ ET RÉUSSI]**

**Code.**
- `BattleBoard.cs:367` : `ClickPriority(unit) => unit.Side == Side.Player && !IsBody(unit) ? 2 : 1`.
- `BattleBoard.cs:138-151` (`PickAt`) :
  - toutes les unités de la vue dont la silhouette contient le point sont candidates (`BattleBoard.cs:140`, plus aucun filtre) ;
  - la clé est `(priorité, profondeur, rang, index)` ;
  - la plus grande l'emporte (`BattleBoard.cs:146`, `key.CompareTo(bestKey) > 0`) ;
  - sinon, c'est la case du sol.

**Correspondance avec les trois niveaux du coordinateur.**
- La valeur 2 est son niveau 1 : soldat du Joueur ni mort ni inconscient, le plus devant parmi eux, même à travers une autre unité.
- La valeur 1 est son niveau 2 : toute autre unité, corps compris, la plus devant.
- Le sol est le niveau 3.
- La numérotation est inversée, ce que le producteur signale (§ 9.1). Le comportement est exactement celui décrit.

**Preuves par sabotage.**

| Sabotage | Effet | Ligne qui échoue |
|---|---|---|
| V3, sans niveaux | soldat du Joueur à travers une autre unité | 219 |
| V8, niveaux inversés | idem | 219 |
| V2, corps exclus | corps compris | 222 |
| V5 et V7, profondeur ignorée à niveau égal | la plus devant l'emporte | 219 |

**Mesures** (`v2/releves/20-sonde.txt`, au pixel près, état de départ de la bataille de marche, 4 orientations).
- **Silhouettes des soldats du Joueur intactes.** Leur surface est rétablie à travers les unités non-Joueur :
  - P6, orientation 1 : 3 411 px dans la première version, 18 705 px maintenant ;
  - P5, orientation 1 : 8 374 → 19 336 px ;
  - P1 en (4,2) derrière H1 atténuée : 4 140 → 7 560 px.

  La petite différence qui reste avec l'ancienne règle (20 406 px pour P6) ne vient pas de leur silhouette. C'est le sol de leur propre case, hors de leur silhouette, que couvre une unité non-Joueur : il vise désormais cette unité, ce qui est l'option B.
- **Corps.** La case (1,3) de H3 gagne 134 à 138 px par orientation, pris sur (1,2) ou (1,4). Ce sont les deux seules cases sans unité qui changent par rapport à la première version de M2.
- **Cases cachées.** Comme avant, aucune des 38 cases sans unité n'est cachée dans les quatre orientations. Les 12 cases nulles dans au moins une orientation sont inchangées.

**Le client ne recalcule aucune règle.** [EXÉCUTÉ ET RÉUSSI pour l'intégrité ; INSPECTÉ SEULEMENT pour le chemin]
- `LeftClick`, `SelectAmong` et `Walk` de la scène sont inchangés. La priorité ne choisit que la case transmise ; la réponse vient toujours de `BattleRules`.
- `git diff --stat HEAD` est vide sur :
  - `src/Bastion.Simulation`, `tests`, `.github`, `scripts`, `.claude`, `CLAUDE.md` ;
  - `docs/gameplay`, `docs/decisions`, `docs/references`, `docs/reviews` ;
  - `SmokeTest.cs`, `PrototypeScene.cs`, `ViewProjection.cs`, `BattleInterface.cs`, `BattleScenarios.cs`, `WindowSetup.cs`, `project.godot`.
- Sous `docs/mandates/`, il n'y a qu'une ligne d'index ajoutée, plus l'archive non suivie. Aucun chemin du dossier de travail dans le client (`grep` : 0).

**Conformité au mandat.** [INSPECTÉ SEULEMENT, avec les mesures ci-dessus]
- **Silhouette prioritaire sur le terrain, quel que soit le camp, corps compris.** Tenu.
- **Aucune marche vers une case cachée derrière une unité Hostile ou Neutre.**
  - Un point sur sa silhouette vise soit sa case (refus), soit celle d'un soldat du Joueur derrière elle (sélection).
  - Sur un corps, la case visée est celle du corps : une marche y est possible, mais sur la case du corps, pas derrière.
- **Survol et clic cohérents.** Tous deux passent par `PickAt`.
- **Cases masquées accessibles en tournant la vue.** Tenu dans ce scénario.
- **Règles de sélection conservées.** Le soldat du Joueur garde sa priorité d'avant M2.
- **Rien d'anticipé.**

## A.3 Contrôle fumée (question 2) **[EXÉCUTÉ ET RÉUSSI]**

**Totaux.** Dépôt, headless : 224 « SMOKE OK », code 0, 0 « ÉCHEC » / « EXCEPTION » / `ERROR` / `WARNING`. La sortie de la copie `v2/actuel/` est identique.

**185 premières lignes.** `diff` vide avec la base `e55eb9a` ; SHA-256 `e208b034f41153e464abe8e1eb223de4a3b470ab4ddeb82853341912ed59dc3d` des deux côtés.

**Présentation : 34 lignes dans la base, 39 maintenant.** Le `diff` complet avec la base ne montre que les lignes suivantes :

| Ligne | Nature | Contenu |
|---|---|---|
| 204 | valeur interpolée seulement | point (921, 420) → (893, 420) |
| 215 | modifiée | centre de (4,2) : H1 survolée, sans atténuation ; puis partie dégagée de (4,3) : (4,3) survolée, `MaskingUnits == {H1}` |
| 218 | ajoutée, (d) | (4,2) visée seulement après un quart de tour |
| 219 | ajoutée, niveaux | P6 visée et sélectionnée à travers H1, orientation 1 ; H2 devant H1, orientation 2 |
| 220 | ajoutée, (a) | H1 devant H2 au-dessus de (4,2) |
| 221 | ajoutée, (b) | N1 par la moitié basse de son volume |
| 222 | ajoutée, (e) | dalle de H3 : case du corps visée |

**Ligne 210 : revenue mot pour mot à la base.** « … P2 à 0.60 de sa hauteur ((973, 355)) … ». P2, au niveau du Joueur, l'emporte de nouveau sur N1.

**Ligne 204 : différence légitime.** Dans l'orientation 3, N1 couvre le centre de (0,2) et aucun soldat du Joueur n'y est ; le centre vise donc N1. Sonde : `SONDE AIM (0,2) rot=3 REPLI (centre vise (1,1))`.

**Visées décalées** (`v2/releves/repli-v2.txt`). Ce sont les mêmes que dans la première version, plus le nouveau point dégagé de (4,3) du contrôle 215 :
- (4,3), (3,1), (4,2) et (5,4) sous H1 ;
- (3,0) sous H2 ;
- (0,0) sous N1 ;
- (0,2) dans l'orientation 3.

La phrase ajoutée à la procédure manuelle (`README.md:219`) cite exactement (4,3), (3,1) et (5,4) : **m-3 est traité.**

**Garde M-1 rétablie.** La ligne 215 affirme de nouveau une atténuation positive. Le sabotage V6 (S11) la fait échouer (voir A.4). Capture 91 regardée : boîte de survol sur (4,3), H1 translucide.

## A.4 Sabotages (question 3) **[EXÉCUTÉ ET RÉUSSI]**

**Banc.** Copie jetable `v2/sab/`, issue de l'arbre de travail sans `.git`, `bin`, `obj` ni `.godot`.
- Chaque sabotage remplace un texte exact (une occurrence exigée), puis enchaîne `dotnet build <client> --no-restore` (0 avertissement, 0 erreur à chaque fois) et le contrôle fumée headless.
- Le fichier est restauré depuis `v2/actuel/` et vérifié par `cmp` après chaque essai, puis l'ensemble est vérifié de nouveau en fin de banc. Le dépôt n'a jamais été touché.

**Incident.** Le premier lancement a échoué à la compilation du témoin : la copie n'avait pas été restaurée (`NETSDK1004`), d'où un code 124 au bout de 300 s.
- Je l'ai arrêté. Le `BattleBoard.cs` de la copie, resté saboté (V1), a été restauré et vérifié par `diff -rq`.
- Après une compilation complète de la copie, j'ai tout relancé. Les sorties du premier passage ont été supprimées.

| N° | Sabotage | Fichier | Code | OK | Échecs | Détecté |
|---|---|---|---:|---:|---|---|
| T0 | témoin | — | 0 | 224 | — | — |
| V1 | ancienne règle « Joueur seul » : `if (ClickPriority(unit) < 2 \|\| !Contains(…))` | BattleBoard.cs | 1 | 218 | 215, 218, 219, 220, 221, 222 | **oui** |
| V2 | corps exclus : `if (IsBody(unit) \|\| !Contains(…))` | BattleBoard.cs | 1 | 223 | 222 | **oui** |
| V3 | la plus devant l'emporte, sans niveaux : `ClickPriority => 1` | BattleBoard.cs | 1 | 223 | 219 | **oui** |
| V4 | S8 : priorité limitée à la moitié haute de la silhouette | BattleBoard.cs | 1 | 223 | 221 | **oui** |
| V5 | S9 : première unité de la vue (`if (best is null)`) | BattleBoard.cs | 1 | 223 | 219 | **oui** |
| V6 | S11 : aucune unité atténuée (`MaskingUnits` toujours vide) | BattleBoard.cs | 1 | 223 | 215 | **oui** |
| V7 (mien) | niveaux respectés, mais à niveau égal la première de la vue (`key.Item1 > bestKey.Item1`) | BattleBoard.cs | 1 | 223 | 219 | **oui** |
| V8 (mien) | niveaux inversés (autres unités avant le Joueur) | BattleBoard.cs | 1 | 223 | 219 | **oui** |
| V9 (mien) | inconscients exclus, morts gardés | BattleBoard.cs | 0 | 224 | — | **non** |
| V10 (mien) | unités non-Joueur inaptes exclues | BattleBoard.cs | 0 | 224 | — | **non** |
| V11 | corps du Joueur au niveau du Joueur (rejoue le X1 du producteur) | BattleBoard.cs | 0 | 224 | — | **non** |
| V12 (mien) | atténuation devant l'unité sélectionnée supprimée (`targets.Add(UnitTarget(chosen))` retiré) | BattleBoard.cs | 0 | 224 | — | **non** |
| V12-base | V12 sur la base `e55eb9a` | BattleBoard.cs | 0 | 219 | — | **non** (trou antérieur) |

**Totaux sur l'état actuel :** 12 sabotages, plus un témoin.
- **Détectés : 8.** V1 à V8.
- **Non détectés : 4.** V9, V10, V11, V12.
- **Les six demandés** sont tous détectés : V1 ancienne règle, V2 corps exclus, V3 sans niveaux, V4 (S8), V5 (S9), V6 (S11). Les chiffres sont identiques à ceux du producteur pour ses S01, S02, S11, R8, R9, R11 et X1.

## A.5 Contrôles habituels (question 4)

Dans le dépôt, sur l'état actuel :

| # | Commande | Code | Durée | Relevé |
|---|---|---:|---:|---|
| 1 | `dotnet build` | 0 | 2,3 s | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | 0 | 62,4 s | « Passed! - Failed: 0, Passed: 329, Skipped: 0, Total: 329 » |
| 3 | `dotnet format --verify-no-changes` | 0 | 11,7 s | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | 0 | 1,4 s | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet restore <client>` | 0 | 1,2 s | à jour |
| 6 | `dotnet build <client> --configuration Release --no-restore` | 0 | 1,0 s | 0 / 0 |
| 7 | `dotnet build <client> --no-restore` (Debug ; DLL du 17:24:12, postérieure aux sources, la plus récente du 17:21:58) | 0 | 1,0 s | 0 / 0 |
| 8 | `dotnet format <client> --verify-no-changes --no-restore` | 0 | 7,6 s | aucune sortie |
| 9 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | 0 | 8,5 s | 224 OK ; 0 échec, exception, `ERROR` ou `WARNING` ; « SMOKE : RÉUSSITE » |
| 10 | `timeout 400 xvfb-run -a -s "-screen 0 1280x900x24" "$GODOT" … --capture=<relecture/v2/captures-xvfb>` | 0 | 21,0 s | 378 OK, dont 154 captures ; 0 échec ; 6 lignes `ERROR`/`WARNING` d'environnement ; hors captures, identique au headless |
| 11 | `diff` des 185 premières lignes, puis du tout, avec la base | 0 | — | 185 identiques ; différences : A.3 |

**Captures.**
- Les 17 de la sélection du producteur sont identiques octet pour octet aux miennes (`cmp`).
- La numérotation `bataille-42-presentation-touche-5` est confirmée.
- Regardées :
  - 91 : survol de la partie dégagée de (4,3), H1 translucide ;
  - 100 : boîte et étiquette « P6 — Joueur » à travers H1 translucide, orientation 1 ;
  - 103 : orientation 2, P6 sélectionnée, boîte et étiquette « H2 — Hostile » devant H1 ;
  - 110 : boîte sur (1,3) et étiquette « H3 — Hostile, morte, couchée ».

## A.6 Régressions et nouveaux trous (question 5)

**Comparaison des clés.** [EXÉCUTÉ ET RÉUSSI]
- `key.CompareTo(bestKey)` sur `ValueTuple<int, float, int, int>` équivaut à « priorité, puis l'ancien `Compare` ».
- Programme jetable (`v2/cmp/`) : 2 000 000 comparaisons aléatoires, dont NaN, ±0, ±∞, epsilon et profondeurs égales. **0 écart.**
- L'auxiliaire `Compare` (`BattleBoard.cs:647`) n'est pas devenu inutile : le tri du peintre l'emploie encore (`BattleBoard.cs:294`).
- Le choix de `PickAt` et l'ordre de dessin restent donc fondés sur la même relation, (profondeur, rang, index), pour les unités d'un même niveau.

**r-5 traité.** [INSPECTÉ SEULEMENT] `TopMm` emploie `CorpseHeightMm` (`BattleBoard.cs:372`) : l'expression n'existe plus qu'à un endroit.

**Aucune régression constatée.** [EXÉCUTÉ ET RÉUSSI] Les 185 lignes sont identiques, la ligne 210 est revenue à la base, et les visées n'ont pas changé.

### Mineurs

- **m-A — « Sans objet » est inexact pour R5 et R6** (§ 9.5 du producteur).
  - La propriété annoncée, « quels que soient son camp et son état, corps compris » (`BattleBoard.cs:362-365`, `README.md:179`), n'est gardée ni pour les inconscients (V9) ni pour les unités non-Joueur inaptes (V10). Les deux sabotages donnent 224 OK.
  - Le seul corps essayé est un mort, H3. La bataille de marche n'a ni inconscient ni unité non-Joueur inapte.
  - Ce trou existait déjà dans la première version (m-2) ; il n'est pas nouveau.
- **m-B — Corps du Joueur.** Leur rang (niveau des autres unités) n'est pas gardé (V11, le X1 du producteur, qui le signale lui-même).

### Remarques

- **r-A — Trou antérieur, non introduit.** L'atténuation des unités non-Joueur placées devant l'**unité sélectionnée** n'est gardée par aucun contrôle (V12). Elle est pourtant décrite au `README.md:175`. V12 passe aussi sur la base : 219 OK.
- **r-B — Commentaire et README imprécis, hérité de la base.** « Ni mort ni inconscient, seule unité sélectionnable » (`BattleBoard.cs:362-363`, `README.md:179`) n'est qu'une condition nécessaire. Le moteur refuse aussi un soldat du Joueur inapte (`src/Bastion.Simulation/Battle/BattleRules.cs:65`, `UnitNotFit` ; `README.md:116`, P4 inapte refusée). Un tel soldat est pourtant au niveau du Joueur. Conséquence : un refus pour lui au lieu d'un refus pour l'unité devant lui, jamais une marche. C'était déjà la formulation d'avant M2 (« les seules unités qu'un clic peut sélectionner »).
- **r-C — Nuance de rédaction** (`README.md:179`). « Un clic sur une unité Hostile ou Neutre qui n'est pas un corps reçoit la réponse du moteur pour sa case (un refus) » ne vaut que là où aucun soldat du Joueur ne se trouve derrière. La phrase précédente le dit (« même à travers une autre unité dessinée devant lui »), donc le texte reste juste pris dans son ensemble.
- **r-D — Rectificatif de ma première relecture (M-2).** Les chiffres « 10 685 → 4 140 (61 %) » pour P1, « −83 % » pour P6 et « −59 % » pour P5 comptaient les pixels qui visaient la **case** de l'unité, sol de sa case compris, et non sa seule silhouette. Les pixels de silhouette effectivement perdus dans la première version de M2 étaient :
  - P1 : 3 420 px (7 560 − 4 140) ; les 3 125 autres étaient le sol de (4,2) sous H1 ;
  - P6, orientation 1 : 15 294 px ;
  - P5, orientation 1 : 10 962 px.

  La conclusion qualitative de M-2 tenait : la silhouette d'un soldat devenait en partie insélectionnable à travers une unité non-Joueur. Elle est désormais sans objet.

## A.7 Points vérifiés et limites

**Points vérifiés.**
- **Dépôt intact pendant cette passe.** [EXÉCUTÉ ET RÉUSSI] HEAD, `git status`, empreintes, `git diff | sha256sum`, stash et `origin/*` sont identiques avant et après (`v2/releves/00-etat-initial.txt`, `v2/releves/99-etat-final.txt`). Seuls des dossiers ignorés (`bin/`, `obj/`, `.godot/`) ont été écrits par les compilations et Godot.
- **Rapport du producteur, § 9.** [EXÉCUTÉ ET RÉUSSI pour ce que j'ai rejoué] Sont exacts : les totaux (224 headless, 378 sous Xvfb, 154 captures), le diff à 9 lignes, la ligne 210 revenue à la base, les résultats de ses S01, S02, S11, R8, R9, R11 et X1, ainsi que les empreintes. Sauf « R5 et R6 sans objet » (m-A).

**Non rejoué.** [NON VÉRIFIÉ] Ses S03 à S10 et R7, R10.

**Limites.**
- **[NON VÉRIFIÉ]** Souris, clavier et écran réels ; macOS ; Windows ; CI GitHub.
- **[NON VÉRIFIÉ]** En général, rien ne garantit qu'une case cachée soit visable dans une autre orientation (r-4) ; c'est seulement mesuré pour ce scénario.
- **Jugement.** L'adéquation de la règle à trois niveaux à l'intention du propriétaire relève du propriétaire.
