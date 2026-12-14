# LOT-1U — Consolidation technique des trois modes de locomotion (après U2)

> Agent de consolidation (priorité 2 de l'autorisation de nuit v1.5), distinct des développeurs de U2. Copie de travail
> `/tmp/wt-consol`, commit `a5d265e` (tête de `claude/lot-1u-u2-reptation`) ; diff du lot `b4e6b10..a5d265e`. Aucun code
> du dépôt n'est modifié par cette consolidation : bancs et tests jetables hors dépôt (`/tmp/consol-*`), supprimés à la fin.

## 1. Résumé

- Les trois modes (marche debout, marche basse à genou, reptation couchée) sont cohérents entre eux. Aucune anomalie
  technique liée à U2 ni régression du lot n'a été trouvée ; aucune correction n'a donc été faite.
- Aperçu = ordre exécuté dans les trois modes : chemin, coût, ressources restantes, orientation finale, et, en
  reptation, volume final.
- Performance : aucune régression mesurable de la marche ni de la marche basse par rapport à `b4e6b10`. La zone de
  reptation coûte de 10 à 29 ms. Côté moteur, l'aperçu d'une case survolée coûte de 2 à 3 µs. Le client ne recalcule
  pas la zone au survol.
- Rendu réel obtenu sous Xvfb (OpenGL 4.5, Mesa llvmpipe, rendu logiciel). Le contrôle fumée complet passe :
  1 206 contrôles OK, 0 échec. Six captures sont versées.

## 2. Vérification conjointe des trois modes

**Tests jetables** (`ConsolJointLocomotionTests`, dans une copie hors dépôt, Release) : 8 réussis sur 8, code de sortie 0.

| Essai | Résultat observé |
|---|---|
| Chaîne P1 (touche 0) : marche → genou → marche basse → couché → reptation avant puis latérale → genou → marche basse → debout → marche | Chaque ordre : mode de la zone = mode attendu ; `PreviewTo` = `PreviewWalk` (chemin, orientation finale, `FinalBodyCenter`, `FinalCells`). Chemin exécuté = chemin prévu. La position, l'orientation (vers le pas en marche, conservée en reptation : S, S), la posture et les ressources finales sont celles de l'aperçu. Le centre du volume et les cases réelles sont ceux de l'aperçu. Le volume connu est celui du profil pour la posture. Coûts 4/2, 6/3, 8/4, 10/5 ; postures 4 TU ; ressources 60/100 → 6/81. |
| Chaîne P1 : debout → couché direct (8 TU) → reptation latérale → pivot vers N (2 TU) → recul (10/5) → avant-oblique en L (12/6) → debout direct (8 TU) → marche | Mêmes contrôles, tous concordants ; orientation E puis N conservée pendant les ordres ; marche finale orientée E. |
| P3 dans chaque posture : chaque case de la zone (165 / 92 / 45 cases) | `zone.PreviewTo` = `PreviewWalk` = `zone.PathTo` (chemin, passages, trajet, centre final). Orientation finale : le dernier pas pour les marches, l'orientation de départ pour la reptation. Ordres sur un échantillon (28 / 16 / 8) : chemin = aperçu, posture inchangée. Les ordres complets arrivent dans l'état prévu ; 19, 9 et 0 ordres sont interrompus par une découverte, comme le prévoient les règles. |
| Hostile cachée derrière l'unité (hors champ), dans chaque mode | Zone et aperçus (chemins, messages) identiques avec ou sans elle : aucune fuite. |

**Contrôle fumée du client** (Godot 4.7.2, Xvfb, rendu réel) : « SMOKE : RÉUSSITE », code de sortie 0. Il couvre
notamment les points suivants :

- zone et panneau en mode « reptation (couchée) » ;
- aperçu de reptation égal au moteur : cartouche, trait, flèche « N (conservée) », volume final (centre, sommets, cases,
  tête) ;
- ordre exécuté conforme à l'aperçu ;
- en mode normal, la case des jambes vise l'unité (sélection, sans ordre, arbitrage M2) ;
- recul par la case des jambes, avec Alt tenue puis avec le bouton « Terrain » : aperçu de 10 TU et 5 d'énergie, puis
  ordre exécuté ;
- marche et marche basse sans volume dessiné.

**Lecture du code** (diff `b4e6b10..a5d265e`) :

- Un seul point de politique, `MovementModel.HeadingOf`, donne le cap : la direction du pas pour les marches,
  l'orientation conservée pour la reptation. La recherche, le plan de chaque pas, l'exécution, les états d'arrivée et la
  détection physique (`PhysicalDetection`) le lisent tous.
- Pour les marches, ce cap vaut la direction du pas : le comportement antérieur est inchangé.
- Aucun fichier de perception visuelle n'est modifié. `PhysicalDetection` (obstruction et rencontres) ne reçoit que le
  cap.
- Les refus suivent le même ordre dans les trois modes : `NoMovementRules`, puis sélection, puis `NotStanding` pour une
  posture sans barème.
- Les barèmes du profil sont conformes à la section 4 de MEC-0009 : 8/4 et 12/6 ; 10/5 et 15/8.
- Le scénario de la touche 0 est identique côté client et côté tests (code hors commentaires comparé : seul l'espace de
  noms diffère).

**Incohérences entre modes** : aucune. Différences voulues : l'orientation, conservée en reptation, et le volume final,
dessiné seulement en reptation. Pour reculer d'une case sous ses propres jambes, il faut le mode Terrain ou Alt (M2,
documenté).

## 3. Performances

**Méthode.**

- Banc jetable en Release (`/tmp/consol-bench`) sur une copie des sources.
- Pour chaque mesure : 2 chauffes puis 10 répétitions ; on retient la médiane.
- Chaque configuration est exécutée trois fois ; le tableau donne la fourchette des médianes.
- Comparaison A/B entrelacée avec `b4e6b10` (même banc ; reptation refusée à la base).
- 60 TU et 100 d'énergie partout.
- `PreviewTo` : chaque case de la zone, sur une zone déjà calculée (comme le client) ; temps moyen par case.

**Machine.** 4 cœurs logiques, Intel Xeon à 2,10 GHz, 15 Go, .NET 10.0.16. La machine est partagée avec d'autres agents
(charge moyenne de 3 à 38 pendant les mesures), d'où une dispersion de ±20 %.

**Scénarios.**

- (a) Touche 0 : P1 dans les trois postures sur la même case, P4 à genou (scénario), P3 couché (variante de mise en
  place).
- (b) Carte 30 × 30 de cases de 1 500 mm, 24 unités : 8 Joueur, 12 Hostiles et 4 Neutres, dont 6 couchés et
  3 agenouillés. Obstacles : un bâtiment, un mur, 6 caisses, un muret et du terrain difficile. Q0 est mesurée en (15,15)
  face E, entourée, puis en terrain ouvert en (6,18).

| Cas | Zone (cases) | `ComputeReachableZone` | `PreviewTo` par case | `OrderWalk` | Base `b4e6b10` (zone) |
|---|---|---|---|---|---|
| (a) P1 debout, marche | 138 | 186-251 ms | 2,5-3,3 µs | 169-266 ms (4 pas) | 186-236 ms |
| (a) P1 à genou, marche basse | 78 | 85-146 ms | 2,4-3,3 µs | 104-136 ms (4 pas) | 98-136 ms |
| (a) P1 couché, reptation | 39 | 10-17 ms | 1,9-3,1 µs | 12-20 ms (4 pas) | refusée |
| (a) P4 à genou (scénario) | 101 | 126-184 ms | 2,4-3,2 µs | 125-203 ms (4 pas) | 128-170 ms |
| (a) P3 couché, reptation | 50 | 14-23 ms | 1,8-2,9 µs | 16-28 ms (4 pas) | refusée |
| (b) Q0 entourée, debout | 506 | 898-1 165 ms | 2,5-3,3 µs | 919-1 051 ms (2 pas) | 979-1 041 ms |
| (b) Q0 entourée, à genou | 209 | 326-468 ms | 2,3-3,1 µs | 316-444 ms (2 pas) | 326-460 ms |
| (b) Q0 entourée, couchée | 41 | 14-21 ms | 1,8-2,8 µs | 18-27 ms (2 pas) | refusée |
| (b) Q0 en terrain ouvert, debout | 406 | 698-778 ms | 2,4-3,3 µs | 697-781 ms (3 pas) | — |
| (b) Q0 en terrain ouvert, à genou | 232 | 381-420 ms | 2,1-2,5 µs | 394-411 ms (3 pas) | — |
| (b) Q0 en terrain ouvert, couchée | 114 | 24-26 ms | 1,8-1,9 µs | 28-29 ms (3 pas) | — |

**Lecture.**

- **Pas de régression.** Pour la marche et la marche basse, les zones et les ordres du lot restent dans les fourchettes
  de la base.
- **Coût de l'aperçu.** `PreviewTo` passe d'environ 1,5 µs à 2,5 µs par case : c'est le calcul de `FinalBodyCenter` et de
  `FinalCells`, sans effet perceptible. Avant la correction de U1, l'aperçu coûtait de 110 à 180 ms par case.
- **`OrderWalk`.** Son coût est celui d'une zone, car il refait la recherche, plus l'exécution.
- **Comparaison avec l'étude (§4.3).** Pour P1 debout sur la touche 0, on retrouve la même zone de 138 cases, en
  186-251 ms contre 229-289 ms dans l'étude. L'étude mesurait la marche à genou et la reptation à cap fixe avec le barème
  de la marche (138 et 144 cases). Avec leurs barèmes propres, les zones sont plus petites, donc plus rapides :
  - marche basse : 78 cases, en 85-146 ms ;
  - reptation : 39 à 50 cases, en 10 à 23 ms, contre 42-45 ms dans l'étude.
- **Rapport entre modes.** La reptation, avec 8 plans par case au lieu de 64, reste la plus rapide, comme l'étude
  l'annonçait.
- **Carte 30 × 30.** La carte de l'étude n'a pas été conservée ; la mienne diffère : 506 cases debout, en environ 1 s,
  contre 304 cases en 560-644 ms dans l'étude. Le coût par case est du même ordre.

## 4. Fluidité de l'aperçu (client)

**Lecture du code.**

- Un mouvement du pointeur appelle `UpdateHover`, qui relit la case puis appelle `QueueRedraw` seulement si la case
  change.
- `_Draw` lit `Frame()`, puis `Preview`. En cas d'absence du cache, `Preview` appelle `zone.PreviewTo(cell)`, puis met en
  cache selon (état, unité, case).
- La zone n'est recalculée que dans `Refresh`, quand l'unité ou l'état change (sélection, ordre, posture, rotation),
  jamais au survol.

**Mesure.** Le client a été instrumenté (copie jetable, Debug, chargé par Godot, headless, contrôle fumée complet, sous
forte charge) :

| Mesure client | n | Médiane | p90 |
|---|---|---|---|
| `PreviewTo` en cas d'absence du cache (reptation / marche basse / marche) | 21 / 2 / 30 | 0,032 / 0,029 / 0,037 ms | 0,04 / 0,04 / 0,08 ms |
| Lecture de la case au survol (`StablePickAt`) | 154 348 | 0,021 ms | 0,031 ms |
| `_Draw` avec aperçu de reptation (volume compris) / de marche / sans aperçu | 29 / 37 / 585 | 1,35 / 1,03 / 0,95 ms | 1,8 / 2,1 / 1,9 ms |
| Recalcul de zone à la sélection ou après une action (reptation / marche basse / marche) | 44 / 14 / 145 | 58 / 492 / 324 ms | 71 / 684 / 1 021 ms |

L'aperçu tient donc sans difficulté au rythme du pointeur, et le volume de reptation n'ajoute qu'environ 0,3 ms au dessin
(enregistrement côté processeur ; le coût du rendu par le GPU n'est pas mesuré en headless). Le seul coût perceptible est
le calcul de la zone à la sélection et après chaque action, pour la marche et la marche basse. Il est antérieur à U2 : il
était prévu par l'étude, et le cache de géométrie de la carte est reporté à T2, hors périmètre. La reptation est la moins
chère.

## 5. Contrôles visuels

Rendu réel sous `xvfb-run -a -s "-screen 0 1600x1000x24"`, avec `--rendering-driver opengl3` et le client compilé en
Debug.

- Pilote : « OpenGL API 4.5 (Core Profile) Mesa 25.2.8 — llvmpipe ». C'est un rendu logiciel, sans écran ni GPU réels.
- 763 captures de 1 280 × 900, contrôle fumée réussi. Les erreurs ALSA du journal (pas de carte son) sont sans effet.

Six captures, quantifiées à 256 couleurs (40 à 44 Ko chacune), sont versées dans
`docs/reviews/LOT-1U-U2-REPTATION-CAPTURES/` :

1. `1-marche-debout-apercu-p3.png` : P3 debout vers (4,3). Trait en L de deux diagonales, flèche finale NE, cartouche
   « marche (debout) : 2 pas ; 12 TU, 6 énergie ; restant 48/94 ; NE ». Grande zone verte, sans volume prévu.
2. `2-marche-basse-apercu-p4.png` : P4 à genou vers (1,8). Flèche vers S, cartouche « marche basse (agenouillée) : 1 pas ;
   6 TU, 3 énergie ; restant 54/97 ; S ». Pas de volume prévu.
3. `3-zone-couche-p3.png` : P3 vient de se coucher (8 TU). Sa zone de reptation, verte, est petite et se trouve surtout
   au nord-ouest ; la ferme en masque une partie. Le cadre jaune de sélection couvre la tête et les jambes.
4. `4-reptation-apercu-avant-volume-p3.png` : aperçu vers (2,4). Le volume final apparaît en filaire blanc bleuté cerné
   d'encre, avec le cercle de la tête et le bord avant épaissi, une case devant le corps actuel. Cartouche « reptation
   (couchée) : 1 pas ; 8 TU, 4 énergie ; restant 44/96 ; N (conservée) ».
5. `5-reptation-recul-jambes-mode-terrain.png` : mode Terrain actif (bouton allumé, mention « Ciblage : terrain »). La case
   des jambes (2,5) est visée ; le volume prévu est décalé d'une case vers l'arrière et garde la face N. Cartouche « 10 TU,
   5 énergie ; restant 34/91 ; N (conservée) ».
6. `6-reptation-apercu-p1-face-e.png` : P1 couché face E vers (2,1), volume prévu une case à l'est, « E (conservée) ».

À ce zoom par défaut, le volume prévu est petit et recouvre en partie le corps actuel pour un pas en avant ; il reste
lisible (tête et face distinctes). La lisibilité relève du jugement du propriétaire à l'écran.

## 6. Anomalies

Aucune anomalie technique liée à U2 et aucune régression n'ont été trouvées ; aucun fichier du moteur, du client ou des
tests n'a été modifié. Les constats suivants n'appellent pas de correction dans ce lot :

- latence du calcul de zone à la sélection pour la marche et la marche basse (§4) : antérieure à U2 ; l'optimisation
  générale (cache de géométrie) est exclue de ce lot ;
- `PreviewTo` passe de 1,5 à 2,5 µs par case : négligeable.

## 7. Commandes exécutées et résultats observés

| Commande (copie `/tmp/wt-consol` sauf mention) | Résultat |
|---|---|
| `dotnet build Bastion.slnx` | 0 avertissement, 0 erreur |
| `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` (Debug) | 0 avertissement, 0 erreur |
| `dotnet format Bastion.slnx --verify-no-changes` | code de sortie 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec, code de sortie 0 |
| `dotnet test Bastion.slnx --no-build` (Debug) | 889 réussis, 0 échec, 0 ignoré ; 7 min ; code de sortie 0 |
| `xvfb-run … --smoke-test --capture=/tmp/consol-captures` | « SMOKE : RÉUSSITE », 1 206 OK, 0 échec, code de sortie 0 ; 4 min 40 s |
| Tests jetables `ConsolJointLocomotionTests` (copie `/tmp/consol-tests`, Release) | 8 réussis sur 8, code de sortie 0 |
| Banc A/B `b4e6b10` / `a5d265e` (Release), trois exécutions chacun, plus un banc en terrain ouvert | valeurs du §3 ; « aperçu = ordre » sur chaque ligne |
| Client instrumenté (copie jetable, headless, `--smoke-test`) | « SMOKE : RÉUSSITE », code de sortie 0 ; mesures du §4 |

## 8. Limites

- Mesures sur une machine partagée et chargée : les fourchettes valent ordre de grandeur (±20 %). Le client a été mesuré
  en Debug, sous forte charge, en headless, sans le coût du rendu par le GPU.
- La carte 30 × 30 n'est pas celle de l'étude, qui n'a pas été conservée.
- Le rendu Xvfb est logiciel (llvmpipe), avec un pointeur et des touches simulés : aucun écran, clavier ni souris réels.
- Les tests jetables ne sont pas versés : ils recoupent des tests existants (`CrawlAcceptanceTests`,
  `CrawlScenarioTests`, `LowWalkScenarioTests`), et une vérification conjointe n'exigeait pas de test permanent.
- Un premier lancement de la suite complète a été arrêté par la limite de temps de l'outil, sous forte charge ; la
  seconde exécution, complète, est celle du §7.
