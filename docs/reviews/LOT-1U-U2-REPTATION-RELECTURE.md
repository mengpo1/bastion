# LOT-1U U2 — Reptation : relecture indépendante (risque géométrique)

- **Date :** 13 décembre 2026.
- **Relecteur :** agent distinct du développeur du moteur, des producteurs des tests et de l'agent du client. Il ne s'accorde pas la validation finale : verdict et constats seulement.
- **Objet :** `git diff b4e6b10..a5d265e` (base `main` = `b4e6b10`, PR nº 45 fusionnée ; tête de `claude/lot-1u-u2-reptation` = `a5d265e`), 22 fichiers, +5 161 / −100 lignes, cinq commits : `75209ae` (annotation A4 de `MEC-0009`), `5986a76` (moteur), `fa9a7ce` (tests géométriques), `f17eb28` (tests fonctionnels), `a5d265e` (client Godot).
- **Copie de travail :** `/tmp/wt-review`, branche locale `u2-wt-review` = `a5d265e`. Rien n'y a été modifié hors de ce rapport (non commité). Oracle et sabotages : copies jetables hors dépôt, supprimées à la fin.

## 1. Périmètre et méthode

- Références : mandat LOT-1U v1.4 (U2) et v1.5 (autorisation de nuit), dans le résumé transmis par le coordinateur ; `CLAUDE.md` ; `MEC-0009` (M9-C01, M9-C03 à M9-C08, sections 4, 5, 8 et 9 « U2 ») ; étude LOT-1U (§3, §3.4, §4.1-4.2) ; rapport U1.
- Lecture complète du diff : moteur, deux tests existants adaptés, trois fichiers de tests nouveaux et l'oracle des tests, client, registre.
- Vérification géométrique par un oracle exact distinct de celui du moteur et de celui des tests (§2).
- Sept sabotages, dans sept copies jetables (§3).
- Contrôles du mandat, avec les sorties et les codes de sortie observés (§4).

## 2. Oracle indépendant et résultats

**Méthode (Python, hors dépôt) :**
- Nombres exacts de ℤ[√2] (paires d'entiers), coordonnées multipliées par 4 : aucune division, aucun flottant.
- Emprise reconstruite indépendamment : pivot au centre de la case, coins à (o ± D/2) le long de la face et ± largeur/2 sur la droite.
- Chevauchement pendant une translation : axes séparateurs **complets** entre l'enveloppe balayée, construite explicitement, et l'obstacle, sur toutes les arêtes des deux polygones. L'axe perpendiculaire au déplacement est donc compris.
- Contact fermé : même test, avec des inégalités larges.
- Contact après l'instant initial : différence de Minkowski D = conv{q − k} et cône tangent de D en 0.
- Règles du pas (ordre des contrôles de MEC-0003 et M9-C03, passage N, E, S, W, passage imposé) et barème de la section 4 réécrits ; zone par programmation dynamique exhaustive sur (case, TU, énergie), avec départage lexicographique.
- Ni le moteur (axes séparateurs sur une liste fixe, intervalles D-5′) ni l'oracle des tests (enveloppe + Sutherland–Hodgman + aire) ne sont repris. Le moteur est seulement interrogé, par un test xUnit jetable ajouté à une copie.

| Famille | Fonction du moteur | Échantillon | Comparaisons | Écarts |
|---|---|---|---:|---:|
| A — obstacles fixes isolés | `StepGeometry.RestIsFree`, `TranslationIsFree` | couché en (5,5), carte 11 × 11, 8 caps × 4 translations ; sans obstacle, case infranchissable ou mur E/S de 100, 1 200 et 2 600 mm sur chaque case d'une fenêtre 9 × 9 (568 configurations) | 22 720 | 0 |
| B — bords | idem | 7 tailles de carte (1 × 1 à 6 × 3), toutes cases, 8 caps, 4 translations (vers l'extérieur comprises) | 3 000 | 0 |
| C — unités | `UnitFootprints.TranslationOverlaps`, `TranslationMeets` (avec et sans l'instant 0), `UnitOccupants.TranslationIsFree` (préfiltre compris) | autre unité sur chaque case d'une fenêtre 9 × 9 : couché −750 (8 caps), debout, pilier 600 × 2 700, large 1 400 × 600, couché à décalage +750, latéral 2 400 × 600 ; rampant 8 caps × 4 translations ; 3 472 chevauchements, 128 contacts purs | 228 096 (4 × 57 024) | 0 |
| D — pas | `MovementModel` de reptation, `PlanStep` : motif, passage, coût, rotation | 60 cartes 8 × 8 aléatoires (cases infranchissables, murs de 100 à 1 200 mm, 4 terrains dont +25 %, 0 à 3 unités) ; chaque case libre × 8 caps × 8 pas ; admission et les cinq motifs de refus possibles présents, ainsi que les deux passages de chaque diagonale | 215 232 | 0 |
| E — zone et exécution | `ComputeReachability`, `ExecutePath` | 180 départs, budgets de 20 à 60 TU et de 9 à 100 d'énergie ; cases, (TU, énergie), suite de pas, état final (case, orientation conservée, ressources) | 2 336 | 0 |
| G — bataille | `BattleRules.OrderWalk` | 514 batailles 7 × 7, Hostile caché aléatoire (debout, couché, pilier, latéral), 8 ordres chacune : connaissance au départ, refus hors zone, pas exécuté, passage figé, obstruction et rencontre avec leur portion, état final, connaissance finale ; 192 obstructions, 7 rencontres | 8 738 | 0 |
| **Total** | | | **480 122** | **0** |

- **Pouvoir discriminant.** Le même oracle, confronté à un moteur saboté (signe du décalage inversé dans `StepGeometry` et `UnitFootprints`), relève 62 910 écarts sur 468 468 comparaisons (familles A, C, D, E).
- **Recoupement.** L'oracle retrouve le tableau du §3.2 de l'étude (couché de cap N, cases à dégager) : avant (0,−1) ; recul (0,2) ; latéral E (1,0), (1,1) ; NE par N (0,−1), (1,−1), (1,0) ; NE par E (1,−1), (1,0), (1,1).
- **Limites.** Ce sont des échantillons, non une preuve.
  - La fenêtre de ±4 cases couvre toute interaction d'un pas : 1 677 + 1 677 + 1 500 mm < 6 000 mm.
  - Les contacts purs sont rares sur le réseau (128, corps pilier et latéral), et il n'y a que 7 rencontres en bataille.
  - Largeur de case unique (1 500 mm), gabarit du rampant unique.
  - La rotation, inchangée, n'est pas couverte.

## 3. Sabotages

Exécutions « ciblées » : `--filter` sur `Crawl*`, `ObservationEye*`, `ProneTemplate1800*` et `LowWalk*`, soit 303 tests ; un seul échec suffit à établir la détection. La suite complète a été lancée là où aucune détection n'était attendue. Les quatre sabotages de l'étude (§3.4) ne sont pas rejoués : le commit `fa9a7ce` les déclare détectés par les producteurs. Les sept sabotages ci-dessous sont distincts.

| # | Sabotage (une ou trois lignes) | Exécution | Résultat |
|---|---|---|---|
| S1 | Coût sur la direction absolue : `CostOf(Direction.N, …)` dans `MovementModel.ComputeStepPlan` | ciblée | **détecté** : 71 échecs (barème, terrains, zones, scénario de la touche 0) |
| S2 | Passage non figé à l'exécution, pour la reptation seulement (`EvaluateStep` ignore le passage imposé) | ciblée | **détecté** : 7 échecs (dont `FrozenPassage_HiddenUnitOnThePlannedL_…`, `HiddenUnit_EveryPlacement…` ×3) |
| S3 | Orientation de l'état d'arrivée = direction du pas (`EvaluateStep`) | ciblée | **détecté** : 85 échecs |
| S4 | Garde « voisine orthogonale » supprimée (`StepGeometry.TranslationIsFree`) | **complète** | **non détecté** : 889 réussis sur 889 (attendu, voir m1) |
| S5 | Préfiltre des occupants sans le décalage du volume (`UnitOccupants.Reach`) | ciblée | **détecté** : 7 échecs (dont `BackingUpBehindALowWall_LegsMeetAHiddenProneFoe_FeetToFeet`) |
| S6 | Aperçu : orientation finale, centre et cases pris au dernier pas, comme en U1 (`WalkPreview`) | ciblée | **détecté** : 40 échecs (dont `ZoneCellPreviews_AreThoseOfPreviewWalk_AndMatchTheExecutedOrder`) |
| S7 | Classe relative asymétrique : k au lieu de min(k, 8 − k) (`CrawlRules.Relative`) | ciblée | **détecté** : 56 échecs (barème, parités, zones) |

## 4. Contrôles exécutés (sur `a5d265e`, machine partagée)

| Contrôle | Sortie observée | Code |
|---|---|---:|
| `dotnet build` | `Build succeeded.` `0 Warning(s)` `0 Error(s)` | 0 |
| `dotnet test` (complet, Debug) | `Passed! - Failed: 0, Passed: 889, Skipped: 0, Total: 889, Duration: 12 m 46 s` | 0 |
| `dotnet format --verify-no-changes` | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | `== 75 tests, 0 échec(s) ==` | 0 |
| client : `dotnet restore` | — | 0 |
| client : `dotnet build --configuration Release` | `Build succeeded.` `0 Warning(s)` `0 Error(s)` | 0 |
| client : `dotnet format --verify-no-changes --no-restore` | aucune sortie | 0 |
| client : `dotnet build` (Debug) | `Build succeeded.` `0 Warning(s)` `0 Error(s)` | 0 |
| fumée Godot 4.7.2 headless `--smoke-test` | `SMOKE : RÉUSSITE`, 443 lignes `SMOKE OK`, aucune ligne d'échec, 131 s | 0 |

- La fumée inclut les contrôles de la reptation : P1 couché ; P3 en avant ; recul par la case des jambes avec Alt et avec le bouton « Terrain » ; mode normal inchangé (M2).
- La CI de la PR, étape « Traçabilité simulation (PR) » comprise, n'a pas été observée : il n'existe pas encore de PR.

## 5. Constats

**Bloquant :** aucun. **Majeur :** aucun.

**Conformité vérifiée.**
- Un seul mode par posture (`BattleWalk.ModeOf`). Ordre des refus inchangé : `NoMovementRules`, puis la sélection, puis `NotStanding` sans barème.
- Cap fixe lu au même endroit (`MovementModel.HeadingOf`) par la recherche, les plans de pas, l'exécution, le pas communiqué, l'obstruction (`FirstBlockedPortion`), la rencontre (`FirstMeeting`, via l'orientation de l'état d'arrivée) et l'aperçu (`WalkPlan.FinalOrientation`). Aucune rotation de reptation. Passage figé.
- Coût selon la direction relative ; barème du profil ; facteur de terrain et arrondis de MEC-0003. Terminaison garantie par `MovementRules` (au moins 1 TU).
- Marches debout et basse : comportement identique. Pour elles, `HeadingOf` rend la direction du pas, et `FirstMeeting` lit cette même direction.
- Préfiltres exacts pour le volume décalé (portées avec |o|). Aucun recours au lemme du réseau. Perception, harnais et `CLAUDE.md` non modifiés.
- Registre : seule l'annotation A4, texte historique conservé.
- Client : aucun calcul de règle. Volume final placé au centre, à l'orientation et sur les cases du moteur ; M2 inchangé ; aucune commande nouvelle.
- Tests existants adaptés avec justification, sans affaiblissement :
  - `ObservationEyeAcceptanceTests.RotateToward_…` : le refus devient une reptation latérale de 10 TU et 5 d'énergie, toujours couché, face S ;
  - `ProneTemplate1800AcceptanceTests.ScenarioProfile_…` : profil attendu complété.
- Les attendus des tests nouveaux sont écrits à la main ou tirés d'un oracle propre, jamais d'une sortie du moteur.

**Mineur**
- **m1 — La garde orthogonale n'est couverte par aucun test** (`src/Bastion.Simulation/Movement/Geometry/StepGeometry.cs`, l. 93-97). Sa suppression (S4) laisse les 889 tests au vert. C'est conforme à son rôle (« sans effet sur les comportements valides »), mais rien ne montre qu'elle refuse un appel hors contrat. *Recommandation :* un test qui attend `ArgumentException` pour une case diagonale, la même case et une case à deux pas.

**Remarques**
- **r1 — Rapport de fin de mandat absent** : `docs/reviews/LOT-1U-U2-REPTATION.md`, cité par `src/Bastion.Client.Godot/ObservationScenario.cs` (l. 82) et `tests/Bastion.Simulation.Tests/Battle/ObservationScenario.cs` (l. 80), n'existe pas en `a5d265e`. Il est à produire avec la procédure de validation manuelle (`CLAUDE.md` §6 ; MEC-0009 §9, « Communs »).
- **r2 — Mandats non archivés** : les transcriptions des mandats v1.4 et v1.5 manquent dans `docs/mandates/`, contrairement à v1.0 à v1.3 (index et SHA-256). À archiver lors de la consolidation si la convention s'applique.
- **r3 — `MovementModel.Rules` d'un modèle de reptation** (`MovementModel.cs`, l. 36-50) ne rend que le barème avant. C'est documenté et sans consommateur aujourd'hui (constructeur interne). À garder en tête pour l'IA de T2.
- **r4 — Fumée, « couche-p3-{facing} »** (`BattleSmokeTest.cs`, l. 3958-3980). Quand le moteur accepterait la reptation, le point en travers n'est plus cliqué : `PickAt` est contrôlé à la place, pour ne pas déplacer l'unité. L'intention est conservée, et le clic d'un ordre de reptation est exercé par le contrôle dédié.
- **r5 — `WalkPreview.FinalCells` d'un couché au cap diagonal** (`WalkPreview.cs`, l. 83 et 143). Il rend la tête et la case diagonale arrière, comme `UnitCells` (LOT-1T), alors que le corps empiète aussi sur les deux voisines orthogonales. La valeur sert à l'affichage seulement ; sa lisibilité est à juger à l'essai manuel.
- **r6 — Ligne de traçabilité** : la PR devra porter « Traçabilité simulation : MEC-0009 — … » (MEC-0009 §10).

## 6. Verdict

**Conforme avec réserves.**
- Aucun écart géométrique ni fonctionnel n'a été trouvé : 480 122 comparaisons contre un oracle exact distinct, contrôles du mandat réussis.
- Les réserves ne touchent pas le comportement : le test de garde manquant (m1), puis, avant PR, le rapport de fin de mandat (r1), l'archivage des mandats (r2) et la ligne de traçabilité (r6).
- La validation finale revient au propriétaire.
