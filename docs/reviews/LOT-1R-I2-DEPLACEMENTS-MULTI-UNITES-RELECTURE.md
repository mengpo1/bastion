# LOT-1R — Tranche I2 de MEC-0006 — Rapport de relecture indépendante

**Relecteur :** agent distinct du producteur, de l'auteur des tests d'acceptation et du coordinateur. Je n'ai rien modifié dans le dépôt et je n'ai rien commité. Les sabotages et les essais ont été faits dans un clone jetable, hors dépôt. Ce rapport ne vaut pas validation finale : elle appartient au propriétaire.

**Objet relu.** Arbre de travail de la branche `claude/lot-1r-i2-deplacements-multi-unites`. HEAD = base = `origin/main` = `9d02c8ae674991df98867412ac48ec4660fb17d4` ; rien n'est commité. Le périmètre comprend 12 fichiers suivis modifiés et 7 fichiers non suivis :
- simulation : `Battle/BattleResults.cs`, `BattleRules.cs`, `BattleScenario.cs`, `BattleState.cs`, `BattleValidation.cs`, `UnitFootprints.cs`, `BattleWalk.cs` (nouveau), `Movement/MovementModel.cs` ;
- tests (nouveaux) : `BattleWalkTests.cs`, `BattleWalkParityTests.cs`, `BattleWalkOracleTests.cs`, `BattleMovementDevelopmentTests.cs` ;
- client : `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs`, `README.md` ;
- archivage : les deux transcriptions du mandat et `docs/mandates/README.md`.

J'ai relu directement le diff entier (`git diff`, plus les fichiers non suivis).

**Textes de référence.**
- Mandat LOT-1R et son addendum 1 (transcriptions).
- Fiche `MEC-0006`, de `### MEC-0006` à la fin : M6-C09 à M6-C11, M6-C12 (b), M6-C16, M6-I07, M6-I09, blocs 6 à 10, section 12.
- Livrable 4 du LOT-1P, §3.
- Relecture LOT-1Q, pour le format.

Les rapports du producteur et de l'auteur des tests, le relevé des conventions de Kowlting et les mesures du coordinateur ont été lus comme des **déclarations**. Chaque chiffre repris ci-dessous a été remesuré, sauf mention contraire.

Quatre états sont distingués : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

---

## 1. Commandes ré-exécutées

Commandes 1 à 7 : depuis la racine du dépôt, une à la fois. Commande 8 : dans le clone jetable, car Godot écrit sous `.godot/`. Le clone est identique au dépôt, empreintes SHA-256 des 19 fichiers du diff vérifiées. Les assemblages chargés par Godot sont postérieurs à toutes les sources modifiées. Les sorties brutes sont conservées hors dépôt.

| # | Commande | État | Code | Durée | Relevé |
|---|---|---|---:|---:|---|
| 1 | `dotnet build` | exécuté et réussi | 0 | 2,4 s | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | exécuté et réussi | 0 | 83,9 s (mur) | **329 réussis sur 329** ; « Duration: 1 m 20 s » |
| 3 | `dotnet format --verify-no-changes` | exécuté et réussi | 0 | 14,5 s | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | exécuté et réussi | 0 | 1,5 s | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --configuration Release` | exécuté et réussi | 0 | 7,6 s | 0 avertissement, 0 erreur |
| 6 | `dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes` | exécuté et réussi | 0 | 9,8 s | aucune sortie |
| 7 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` (Debug) | exécuté et réussi | 0 | 1,9 s | 0 avertissement, 0 erreur |
| 8 | `timeout 300 "$G" --headless --path src/Bastion.Client.Godot -- --smoke-test` (clone) | exécuté et réussi | 0 | 6,3 s | **180 « SMOKE OK »**, 0 « ÉCHEC », 0 « EXCEPTION », aucune ligne `ERROR` ni `WARNING` de Godot, « SMOKE : RÉUSSITE » |
| 9 | `diff` des 153 premières lignes « SMOKE OK » avec `base/smoke-ok-base.txt` | exécuté et réussi | 0 | — | identiques ; les 27 lignes nouvelles (154 à 180) sont celles qu'annonce le producteur |

**Base remesurée par moi.** `origin/main` a été extrait par `git archive 9d02c8a` dans un répertoire jetable, sans toucher au dépôt.

| Commande (base) | État | Code | Relevé |
|---|---|---:|---|
| `dotnet test --no-build` | exécuté et réussi | 0 | **232 réussis sur 232** ; « Duration: 1 m 9 s » ; 71,9 s au mur |
| `--import`, puis `--smoke-test` | exécuté et réussi | 0 | **153 « SMOKE OK »**, 0 échec ; identiques, par `diff`, au relevé du coordinateur et aux 153 premières lignes de l'arbre relu |

**Écart de durée :** +11 s pour `dotnet test`, soit 1 m 20 s contre 1 m 9 s, et +12 s au mur. Le coordinateur annonce aussi +11 s (1 min 23 s contre 1 min 12 s). L'auteur des tests annonce +8 à +9 s, mesurés contre les 237 tests du producteur. Une seule exécution de chaque côté : à ± quelques secondes près, les trois mesures concordent. Les 97 cas nouveaux se répartissent ainsi : 92 d'acceptation et 5 de développement, pour 185 tests dans `…Tests.Battle` (clone, filtre `FullyQualifiedName~Bastion.Simulation.Tests.Battle`).

**Autres vérifications exécutées :**

| Vérification | État | Relevé |
|---|---|---|
| Transcriptions du mandat et de l'addendum contre les messages reçus | exécuté et réussi | `cmp` des transcriptions privées de leur dernier octet : code 0 ; le dernier octet est `\n`. Seul le saut de ligne final a été ajouté. |
| SHA-256 des transcriptions contre l'index | exécuté et réussi | `ac882ad6…54a26` et `91a819ea…ebd89` : égaux aux valeurs des deux lignes ajoutées à `docs/mandates/README.md` |
| Fichiers protégés | exécuté et réussi | `git diff --stat` sur `.claude/`, `scripts/harness/`, `.github/`, `CLAUDE.md`, `docs/gameplay/`, `docs/decisions/`, `docs/references/` et `tests/` : vide. Seul `Movement/MovementModel.cs` change sous `Movement/`. `PathSearch.cs`, `Geometry/`, `BattleTestData.cs`, `Battle.tscn` : inchangés. Aucun fichier non suivi hors du §9. |
| Noyau appelé hors de `Geometry/` | exécuté et réussi | `grep` : seuls `ContactGeometry.Classify`, `ContactGeometry.Translate` et `ContactGeometry.RotationOverlaps`, tous dans `Battle/UnitFootprints.cs`. Aucun `RotationContacts`. De `Translate`, seul `.Overlaps` est lu, soit T_o ∩ [0, 1] ≠ ∅ (`ContactResults.cs` l. 60-61). |
| Virgule flottante dans la simulation | exécuté et réussi | `grep` de `float`, `double`, `decimal`, `Math.Sqrt`, `Pow`, `Round`, `MathF` dans `Battle/` et `MovementModel.cs` : aucune occurrence. Les dimensions de `UnitBody` sont des `int` validés entiers. Le préfiltre calcule en `long`. |
| Références à OXCE, mécaniques hors I2 | exécuté et réussi | `grep` du diff complet : aucune mention d'OXCE hors de l'index des mandats ; aucun changement de posture, de révélation, de combat, d'IA ni de perception |
| Symétrie des deux sens d'un demi-tour face aux occupants (test jetable dans le clone, supprimé ensuite) | exécuté et réussi | 46 080 demi-tours : 6 gabarits mobiles × 5 gabarits d'occupants × 24 positions × 8 caps d'occupant × 8 caps de départ. 5 440 sont bloqués. **0 désaccord** entre horaire et antihoraire. |
| Durée d'un calcul de zone sur la carte de la touche 8 (test jetable, supprimé) | exécuté et réussi | 228 à 303 ms par zone ; MEC-0003 seul, même carte et sans occupant : 143 ms. Corrobore « environ 300 ms » du producteur. |
| Conventions de Kowlting reprises, dans le dépôt Kowlting en lecture seule (`05eed1e`) | exécuté et réussi | `src/rendu/plateau.lua` : sol {0,25 0,28 0,32} l. 111 ; zone {0,30 0,55 0,35} l. 112 ; brique {0,55 0,20 0,18} l. 113 ; corps sarcelle l. 155 ; cramoisi l. 182 ; corps gris l. 183 ; chemin rose l. 202 ; pion jaune l. 221 ; survol {0,95 0,95 0,35} l. 285 ; jaune pur l. 584. `docs/gouvernance/DECISIONS.md` l. 307-308 : clic gauche au relâchement, clic droit à l'enfoncement qui annule sans défaire. **Fidèles au relevé.** |
| Intégrité finale | exécuté et réussi | `git status --short` identique à celui du départ ; SHA-256 des 19 fichiers modifiés ou non suivis identiques ; dépôt Kowlting sans modification (`git status` vide) |

---

## 2. Sabotages : les tests détectent-ils ce qu'ils prétendent garder ?

Méthode, appliquée à chaque sabotage dans le clone jetable :
1. remplacement d'un texte exact, présent une seule fois ;
2. `dotnet build` ;
3. `dotnet test --no-build --filter FullyQualifiedName~Bastion.Simulation.Tests.Battle` ;
4. restauration du fichier depuis le dépôt, vérifiée par SHA-256.

**Témoin :** le clone non saboté donne 185 réussis sur 185.

J'ai visé les points que les 26 sabotages de l'auteur des tests couvrent peu ou pas : le passage figé et la garde, détectés chacun par un seul test selon lui, le sens de rotation et la non-fuite.

| Id | Sabotage | Résultat | Tests en échec |
|---|---|---|---|
| S1 | Passage figé : le **second** passage est imposé à tout pas diagonal (`BattleWalk.cs` l. 49) | **détecté** | 52 cas, 10 méthodes : les trois tests de parité concernés, le test bout en bout des oracles, `Behaviour5` (×2), `Behaviour6`, `Behaviour8`, `Behaviours1_2_9`, `Behaviours4_5_6` |
| S3 | Sens du demi-tour rapporté **antihoraire** à l'exécution, pour un modèle doté d'occupants (`MovementModel.EvaluateStep` interne) | **détecté** | 37 cas, 4 méthodes : `M6C11_TJ14_…`, `TJ13_…BodiesEverywhere…`, `M6C11_StepRefusalReasons_…`, `EndToEnd_…` |
| S5 | Non-fuite : posture contrôlée **avant** la sélection, sur l'état réel (une unité cachée non debout recevrait « posture non debout ») | **détecté** | `RefusalOrder_…` (développement), `Behaviour4_…` (corps couchés) |
| S8 | Garde : une déclaration faite à **n'importe quel** camp satisfait la garde | **détecté** | `Guard_WithRules_…` seul |
| S10 | Pas refusé : 1 TU débitée quand l'ordre s'arrête sur un refus | **détecté** | `Behaviour8_…` seul |
| S12 | Mémorisation des huitièmes de rotation **sans le cap** | **détecté** | les trois tests d'oracles `ClassesTwoAndThree_…`, `Prefilter_…`, `EndToEnd_…` |

**Bilan :** 6 sabotages sur 6 sont détectés. S8 et S10, comme M14, M16 et M23 à M25 de l'auteur, ne le sont que par un test chacun (N-4). S5 n'est pas vu par `M6C16_…` : l'unité cachée y est debout. Il est vu par deux autres tests.

---

## 3. Constats

### BLOQUANT

Aucun.

### MAJEUR

Aucun.

### MINEUR (à corriger dans le lot)

**MI-1 — Le README du client décrit encore l'ancienne palette de la carte.** Dans le périmètre du mandat : oui (README du client, §9).
- **Emplacement :** `src/Bastion.Client.Godot/README.md` l. 103, inchangée par le lot : « **Carte** : grille ; case infranchissable en gris foncé barré ; mur en trait noir ».
- **Constat :** la nouvelle palette peint les cases infranchissables et les murs en rouge brique (`BattleScene.cs`, `ObstacleColor`, et légende « obstacle, mur »). La puce suivante du README, « Palette (depuis le lot 1R) », le dit aussi. Les deux puces se contredisent.
- **Preuve :** `grep -n "Carte\*\* : grille" src/Bastion.Client.Godot/README.md` rend la ligne 103 ; lecture du `git diff` du README : cette ligne n'y figure ni en ajout ni en retrait.
- **Scénario :** le propriétaire suit le README pendant l'essai manuel. Il cherche une case « gris foncé » et un mur « noir » ; l'écran les montre rouge brique.
- **Correction proposée :** aligner la l. 103 sur la palette du lot 1R, ou la fusionner avec la puce « Palette ».

**MI-2 — L'essai « deux soldats côte à côte, alignés : contact admis, aucun refus » n'est pas jouable dans la bataille de marche.** Dans le périmètre du mandat : oui (données de test et README du client).
- **Emplacements :**
  - `src/Bastion.Client.Godot/BattleScenarios.cs` l. 58-69 (`WalkUnits`) ;
  - `src/Bastion.Client.Godot/README.md` l. 186-198 (validation manuelle proposée) ;
  - référence : `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md` l. 118 (étape 8). Le mandat §10 rend applicables les critères du livrable 4 §3.
- **Constat :** les unités de la touche 8 mesurent 600 mm de large, ou bien leur grande emprise exclut les cases voisines. Aucun déplacement ne peut finir au contact d'une autre unité, donc l'essai visible de l'étape 8 manque.
- **Preuve :** inspecté (données de `WalkUnits`). Corroboré par le producteur, qui le signale lui-même (§5.2, point ouvert 3).
- **Ce qui est couvert :** les tests automatiques couvrent le contact en mouvement : `T1K68_…` (cas T1K-70, glissement et arrivée au contact) et `Behaviours4_5_6_…` (pas N glissant au contact admis), exécutés et réussis dans la commande 2. Seul l'essai manuel du propriétaire manque.
- **Scénario :** le propriétaire déroule les étapes du livrable 4 ; l'étape 8 n'a aucun support dans la scène.
- **Correction proposée :** ajouter à la touche 8 une configuration où le contact est constructible, par exemple une unité de 2 400 mm de large voisine d'une unité de 600 mm, comme H5 et N3 dans la bataille principale. Ajouter aussi l'étape correspondante à la procédure. À défaut, consigner l'écart dans le rapport de fin de lot comme choix soumis au propriétaire.

### NOTE (sans correction requise)

**N-1 — Le sens d'un demi-tour est re-choisi à l'exécution : conforme et sans effet possible, en I2 comme en I3.**
- **Emplacements :** `MovementModel.cs` l. 218-230 ; `BattleWalk.cs` l. 54.
- **Ce qui est figé :** M6-C10 ne fige que « le passage diagonal », par A-6. Il impose que « chaque pas [soit] contrôlé sur l'état réel, dans l'ordre des contrôles de MEC-0003 ». Le choix A7 fait partie du contrôle de la rotation. M6-C12 (b) le confirme : « un demi-tour ne l'est [bloqué] que si ses deux sens le sont (A7) ». Re-choisir le sens sur l'état réel n'est donc pas un « recalcul silencieux » au sens de M6-C10 : aucun chemin et aucun passage ne sont recalculés.
- **Sans effet :** une emprise rectangulaire centrée est invariante par un demi-tour, donc les deux sens balaient le même domaine. Le test jetable le confirme sur 46 080 demi-tours face à des occupants, sans un seul désaccord. Pour la carte, le registre déclare T29 non constructible. Puisque `ChooseHalfTurn` préfère le sens horaire, un demi-tour admis l'est toujours en sens horaire, en planification comme en exécution.
- **Garde :** le sens rapporté est gardé par les tests ; S3 est détecté par 4 méthodes.
- **Qualification :** conforme, sans effet observable, sans décision requise.

**N-2 — La teinte du chemin exécuté est celle du chemin adverse de Kowlting.**
- **Emplacement :** `BattleScene.cs` l. 42 (`TraceColor` {0,92 0,62 0,72}).
- **Constat :** dans Kowlting, ce rose est choisi comme « de la FAMILLE de l'adversaire (elle dit qui a bouge) » (`src/rendu/plateau.lua` l. 196-202). Bastion l'emploie pour le chemin du Joueur, à côté du cramoisi Hostile (l. 45), qui appartient à la même famille. C'est une valeur de présentation, réversible, et Kowlting n'a aucun précédent pour le chemin du Joueur. Le bleu azur du Neutre, absent de Kowlting, est du même ordre.
- **Suite proposée :** jugement à l'écran par le propriétaire, avant qu'I3 n'ajoute des déplacements adverses.

**N-3 — Délai perceptible par clic.**
- **Emplacements :** `BattleWalk.cs` l. 37 (planification dans `OrderWalk`) ; `BattleScene.cs` l. 388 et l. 454 (zone recalculée au rafraîchissement).
- **Constat :** un clic de marche déclenche deux calculs de zone d'environ 0,25 s chacun, soit environ 0,5 s mesurés sur la carte de 8 × 6 cases. La moitié du coût vient de MEC-0003 lui-même (143 ms). Le README le signale.
- **Suite proposée :** sans correction en I2 ; à surveiller pendant l'essai réel et avant toute carte plus grande.

**N-4 — Points de détection unique, concentrés sur la voie interne.**
- **Constat :** le passage figé (M14, M16 de l'auteur) n'est détecté que par `BattleWalkTests.cs` l. 461 (`Behaviour8_…`). Le refus atomique sans débit (S10) l'est aussi. La garde (M23 à M25 et S8) n'est détectée que par l. 523 (`Guard_WithRules_…`) ou l. 556.
- **Explication :** en I2, un pas refusé à l'exécution est inatteignable par l'API publique : la garde impose que planification et exécution voient les mêmes occupants. La voie interne, constructeur interne de `BattleState`, est donc la seule possible ; elle est documentée.
- **Suite proposée :** acceptable et proportionné en I2 ; à renforcer en I3, quand le refus à l'exécution deviendra atteignable.

**N-5 — Recouvrement partiel des tests de développement et d'acceptation.**
- **Paires concernées :**
  - `BattleMovementDevelopmentTests.cs` l. 124 (`IncrementGuard_…`) et `BattleWalkTests.cs` l. 523 (`Guard_WithRules_…`) : une erreur par unité non déclarée, corps compris ;
  - l. 82 (`RefusalOrder_…`) et l. 556 (`Guard_WithoutRules_…`) : absence de barème contrôlée d'abord.
- **Apport propre de chaque test de développement :** texte du message, rang de l'énumération, sélection avant posture.
- **Suite proposée :** coût négligeable ; regroupement facultatif. Le mandat §10 demande de « ne pas multiplier artificiellement les tests ».

**N-6 — Limites des tests, déclarées par leur auteur et confirmées par lecture.**
- **Banc B-4 (g) reconstruit :** `BattleWalkParityTests.cs` l. 262 (`ExecutionEngine`) et l. 347 reconstruisent le modèle d'exécution comme `BattleWalk` le construit. Si cette construction changeait, ces deux tests ne le verraient pas.
- **Rotations au seul contact :** les admissions de la bataille ne sont confirmées qu'à la profondeur 3 dans l'énumération calibrée (`BattleWalkOracleTests.cs` l. 29). Les sondes serrées vont jusqu'à 12.
- **Suite proposée :** aucune correction ; à garder en tête pour I3.

**N-7 — Le rapport de fin de lot reste à produire.**
- **Emplacement :** `docs/mandates/README.md` l. 44-45 renvoie à `docs/reviews/LOT-1R-I2-DEPLACEMENTS-MULTI-UNITES.md`, inexistant à ce jour (`ls docs/reviews/ | grep 1R` : code 1).
- **Contenu attendu :** le mandat demande d'y consigner :
  - les six essais d'I1 comme déclarations du propriétaire (§1) ;
  - la justification de la voie (b) (§4) ;
  - les points d'adaptation isométrique (§8), aujourd'hui seulement dans le rapport du producteur, hors dépôt ;
  - les durées (§10) ;
  - les résultats de la CI et la ligne de traçabilité MEC-0006 (§13).
- **Suite proposée :** à vérifier au commit.

**N-8 — `DEC-CLAVIER` : la question soumise au propriétaire est plus étroite qu'annoncée.** Le mandat §7 impose de « conserver les scénarios précédents et les commandes de réinitialisation » : R et les touches 5 à 7, donc aussi 8, ne peuvent pas être retirées en I2. Seule la touche T est en question, et elle a été validée avec I1 par le propriétaire.

**N-9 — Ordre des refus et suspension.**
- **Constat :** l'absence de barème est contrôlée avant tout autre refus. Dans une bataille sans barème suspendue, l'ordre de marche reçoit donc « marche indisponible… », et non le message de suspension.
- **Pas de fuite :** la réponse est la même pour les deux motifs internes ; 1Q-A10.3 interdit de distinguer les motifs, ce qui est respecté. L'ordre retenu (barème absent, sélection, posture, hors zone) est fixé par `RefusalOrder_…`.
- **Pas de redressement automatique :** `Behaviour7_…` vérifie que la posture et les ressources restent inchangées.

---

## 4. Points de la demande, réponses directes

1. **Voie (b), `MovementModel.cs`** — conforme. Inspecté, puis exécuté.
   - **Chemin `null` :** sans occupant, `RotationIsFree` et `TranslationIsFree` (l. 293-300) se réduisent à `_geometry.…` ; l'expression `_occupants is null || …` vaut vrai. Sans passage imposé, `EvaluateStep` passe par `PlanStep`, comme avant, et `ComputeStepPlan` essaie `[first, second]`. La boucle indexée d'`ExecutePath` équivaut au `foreach`, et le contrôle de longueur ne s'applique qu'avec des passages. Les signatures publiques sont inchangées, ce que vérifie le test `INV3_…`.
   - **Équivalence stricte avec l'ancien code :** établie par lecture.
   - **Fichiers et tests existants :** `PathSearch.cs` est inchangé. Les 232 tests de base, dont MEC-0003 et MEC-0004, sont inchangés et réussis dans les 329.
   - **Duplication :** aucune. La recherche de chemin, les coûts et le choix des passages restent dans `MovementModel` et `PathSearch`. `UnitOccupants` n'a en commun avec `StepGeometry` que l'idée du préfiltre ; leurs prédicats sont différents.
2. **`UnitOccupants`** — conforme.
   - **Préfiltre :** un point intérieur est à une distance du centre strictement inférieure à R = √(a² + b²) ≤ a + b, donc dans le pavé ouvert de demi-côté a + b. `Meets` exige des inégalités strictes, ce qui revient à demander que les pavés ouverts se rencontrent. Le calcul est entier, en demi-millimètres : centres 2·c·w, portée W + D. Aucun pas en conflit n'est écarté. M01 à M04 et M11 de l'auteur l'éprouvent.
   - **Clés de mémorisation :** (case, cap, sens) pour un huitième de tour, (départ, arrivée, cap) pour une translation. Elles sont complètes, parce que le corps et les occupants sont fixés par instance et qu'une instance est créée par calcul. S12, M07, M08 et M09 sont détectés.
   - **Découpage en huitièmes :** `RotationOverlaps` est défini comme « il existe θ ∈ I avec int K(θ) ∩ int Q ≠ ∅ » (`ContactGeometry.cs` l. 137-141). Un quantificateur existentiel se distribue sur une réunion d'intervalles : I = I₁ ∪ … ∪ I_k, donc le découpage est exactement équivalent à l'appel sur l'amplitude entière. Le test de développement le compare à cet appel entier, sans préfiltre.
   - **Noyau interne, arithmétique exacte, classes 1 à 3 :** voir le § 1.
3. **M6-C10** — conforme.
   - **Passages figés :** lus dans le cache de planification, `PlanStep`, celui-là même que `PathSearch` a rempli ; imposés à l'exécution sans repli ; un passage imposé invalide lève une exception. S1 et M16 sont détectés.
   - **Aucun recalcul :** `ExecutePath` s'arrête au premier refus.
   - **Pas refusé :** atomique et sans débit ; les pas antérieurs sont conservés, ce que vérifient `Behaviour8_…` (a) et le sabotage S10.
   - **Sens de rotation :** voir N-1.
4. **Garde et non-fuite** — conformes.
   - **Garde :** avec barème, une erreur `HiddenUnitsDeferredToI3` par unité non-Joueur non déclarée au Joueur, corps compris. Sans barème, les unités cachées sont admises ; les scénarios 5 à 7 sont inchangés, avec H2 cachée.
   - **Planification :** elle lit `ViewOf(Side.Player)` (`BattleWalk.cs` l. 102) ; l'exécution lit l'état réel.
   - **Réponses :** une unité cachée reçoit la réponse d'une unité inexistante. Les messages ne citent que l'unité visée.
   - **Ordre des refus et redressement :** voir N-9.
5. **Surface publique** — minimale et cohérente.
   - **Ajouts :** `ComputeReachableZone`, `OrderWalk`, `ReachableZone` et `WalkResult` (constructeurs internes), trois valeurs de refus en fin d'énumération, un code d'erreur et le dernier paramètre facultatif de `BattleScenario`.
   - **Interne :** `BattleState.MovementRules`, `UnitOccupants`, `BattleWalk` et `IStepOccupants` le restent. Aucun type du noyau n'est exposé.
6. **Tests** — couvrent les critères du mandat §10.
   - **Critères :** CT-01, 04, 06, 08 à 13 ; parité A-3 sur T01 à T28, RL01, RL02a/b, T29 étant non constructible ; oracles O3, O5 et O7 ; TJ et T1K d'I2 ; les dix comportements.
   - **Raccordement :** la table de l'auteur a été recoupée avec les noms des méthodes. T02 et T21 sont couverts par les pas isolés des jeux T01 et T20-T22-T27 ; T06 par les destinations hors zone ; T16 et T17 par le banc B-4 (g) ; T18 par `M6I07_…`.
   - **Fondement :** les tests reposent sur le mandat et MEC-0003, la référence de parité étant le modèle public inchangé. Aucun test tautologique relevé ; limites en N-6.
   - **Mutualisation et durée :** mutualisation raisonnable, réserve en N-5. Durée : +11 s.
7. **Client Godot** — conforme, sous réserve de MI-1 et MI-2.
   - **Affichage :** l'unité sélectionnée, sa case et sa face, sa zone, le chemin exécuté (trace et « Chemin exécuté : … »), les TU et l'énergie, les refus, le tour et la phase sont affichés. Les lignes 158 à 176 du contrôle fumée les vérifient.
   - **Anciens scénarios :** touches 5 à 7 et R préservées (153 lignes identiques) ; touche 8 ajoutée.
   - **Conventions de Kowlting :** fidèles (voir le § 1). Écarts justifiés par le mandat : refus visibles, panneau et touches d'I1 conservés.
   - **Projection :** centralisée dans `CellRect`, `CellCenter`, `CellAt` et `PixelsPerMillimetre` ; `GridOrigin` ne sert ailleurs qu'à placer la légende. Aucune coordonnée écran dans le moteur, aucune implémentation isométrique.
   - **Gameplay :** aucune valeur de gameplay côté client. La trace est dérivée des passages rendus par le moteur, et le clic hors barème est décidé sur le refus `NoMovementRules` rendu par le moteur.
8. **Périmètre (mandat §9)** — conforme (voir le § 1, fichiers protégés et `grep`). L'écart avec le livrable 4, qui prévoyait de doter la bataille principale d'un barème, est couvert par le mandat §5.4 et §7.
9. **Archivage du mandat** — conforme : octet pour octet, plus un saut de ligne final, et empreintes égales à l'index. Les heures UTC citées dans l'index ne sont pas vérifiées (voir le § 5).

---

## 5. Non vérifié

- Essai sur écran réel, à la souris et au clavier physiques, sous Linux, macOS ou Windows. Les événements sont simulés par le contrôle fumée.
- Captures sous Xvfb : je n'ai pas relancé le rendu ; le jugement de lisibilité du producteur n'est pas reproduit.
- Commandes macOS du README.
- CI : rien n'est poussé.
- Heures UTC des messages du propriétaire citées dans l'index. Je n'ai que les fichiers du coordinateur, modifiés à 19:40:57 et 19:42:45.
- Comportement de l'exécution quand l'état réel diffère de la vue, au-delà de la voie interne testée : relève d'I3.

---

## 6. Points relevant d'une décision du propriétaire

1. **Essai « contact admis » (MI-2) :** l'ajouter à la bataille de marche, ou accepter son absence en I2.
2. **Teintes (N-2) :** le rose du chemin exécuté, emprunté au chemin adverse de Kowlting, et le bleu azur du Neutre, à juger à l'écran.
3. **Touche T contre `DEC-CLAVIER` de Kowlting (N-8) :** question limitée à T.
4. **Aperçu du chemin avant l'ordre :** question ouverte du producteur, sans précédent dans Kowlting ; hors I2.

---

## 7. Avis

**Favorable sous réserve de MI-1 et MI-2.** MI-2 peut être levé par une consignation explicite, si le propriétaire accepte l'absence de l'essai.

- **Moteur :** la voie (b) ne change pas le comportement mono-unité ; l'intégration des classes 2 et 3 est exacte, interne et limitée aux fonctions autorisées ; M6-C09 à M6-C11, la garde et la non-fuite sont correctement réalisées et effectivement gardées par les tests (6 sabotages détectés sur 6).
- **Contrôles :** tous réussis ; base de 232 tests et de 153 lignes « SMOKE OK » confirmée indépendamment.
- **Constats restants :** de nature documentaire et ergonomique.

La validation finale appartient au propriétaire.

---

## Annexe — Relecture ciblée des corrections MI-1 et MI-2, et de l'ajout du coordinateur au README du client

**Relecteur :** le même agent que pour la relecture ci-dessus, distinct du producteur des corrections, du producteur initial, de l'auteur des tests et du coordinateur. Je n'ai rien modifié dans le dépôt et je n'ai rien commité. Les essais, la sonde et le sabotage ont été faits dans un second clone jetable de l'arbre actuel, hors dépôt. Le rapport du producteur des corrections a été lu comme une déclaration.

**Objet relu.** Même branche, HEAD = base = `9d02c8a`, rien n'est commité.

**Périmètre des changements.** J'ai comparé les empreintes SHA-256 des 19 fichiers du lot à celles prises au début de la première relecture :
- 3 fichiers diffèrent, ceux qui étaient annoncés : `src/Bastion.Client.Godot/BattleScenarios.cs`, `BattleSmokeTest.cs` et `README.md` du client ;
- les 16 autres sont inchangés, dont `BattleScene.cs`, toute la simulation, tous les tests et les deux transcriptions ;
- `git status --short` garde les mêmes entrées.

J'ai relu les trois diffs contre les versions de ma première relecture, conservées dans le premier clone.

### A.1 Commandes

| # | Commande | Lieu | État | Code | Durée | Relevé |
|---|---|---|---|---:|---:|---|
| 5 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --configuration Release` | dépôt | exécuté et réussi | 0 | 2,5 s | 0 avertissement, 0 erreur |
| 6 | `dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes` | dépôt | exécuté et réussi | 0 | 9,5 s | aucune sortie |
| 7 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` (Debug) | dépôt | exécuté et réussi | 0 | 1,9 s | 0 avertissement, 0 erreur |
| 8 | `timeout 300 "$G" --headless --path src/Bastion.Client.Godot -- --smoke-test` | clone 2, client recompilé juste avant | exécuté et réussi | 0 | 6,1 s | **185 « SMOKE OK »**, 0 « ÉCHEC », 0 « EXCEPTION », aucune ligne `ERROR` ni `WARNING`, « SMOKE : RÉUSSITE » |
| 9 | `diff` des 153 premières lignes « SMOKE OK » avec `base/smoke-ok-base.txt` | clone 2 | exécuté et réussi | 0 | — | identiques |
| 10 | `diff` des lignes 154 et suivantes avec celles de ma première relecture | clone 2 | exécuté et réussi | — | — | Seules diffèrent les lignes annoncées. Lignes 154, 156, 157 : 10 unités, 7 lignes de journal. Lignes 158, 165, 177 : zones de 35, 27 et 25 cases. Cinq lignes nouvelles pour P6 et P5. Les lignes des traces de P2 et de P1, du passage S, des coûts, des refus hors zone et de posture, et de P4 aux tours 1 et 2 gardent un texte identique. |

**`dotnet test` non relancé.** Il n'a pas lieu de l'être : les empreintes de toute la simulation et de tous les tests sont inchangées ; `tests/Bastion.Simulation.Tests` ne référence que `Bastion.Simulation` (seule `ProjectReference`) ; `Bastion.slnx` ne contient pas le client. Le résultat de la première relecture, 329 réussis sur 329, vaut donc pour cet arbre (inspecté par empreinte).

**Sonde jetable** (clone 2, test ajouté puis supprimé), exécutée et réussie. Elle rejoue par l'API publique la séquence du contrôle fumée, interroge les plans de pas du modèle de la bataille, puis le modèle MEC-0003 public sans aucune unité. Relevés :
- **Avant le contact** : zone de P5 de 7 cases, zone de P6 de 3 cases, {(7,0) (7,1) (7,2)}.
- **P5 en (6,2), face N** : N, NE et E sont admis ; les cinq autres directions donnent `RotationBlocked`. Sans unité, MEC-0003 admet les huit directions : le blocage vient donc de H2.
- **Le contact** : l'ordre P6 → (7,2) est admis, un pas N, sans rotation, de 4 TU et 2 d'énergie. Le noyau classe P5 contre P6 en `Contact`.
- **Après le contact** :
  - P5 garde une zone de 6 cases, {(5,0) (6,0) (7,0) (5,1) (6,1) (7,1)} ;
  - P6 garde une zone de 2 cases ;
  - les sept rotations de P5 sont bloquées (`RotationBlocked`), seul le pas N passe ;
  - P6 n'a plus que le pas N.
- **P5 → (6,1)** : aucun `RotationBlocked`. Seuls SE et SW sont refusés, par `NoPracticablePassage`. La zone compte 6 cases.
- **P6 → (7,0)** : zone de 0 case.
- **P5 → (5,1)**, par N puis W : P5 arrive face W, avec une zone de 0 case. Toutes ses rotations sont bloquées ; W et S donnent `VolumeCollision`, SW `NoPracticablePassage`.
- **MEC-0003 seul, unité de 1 500 × 600 mm face N** : en (7,0), (7,1), (7,2) et (7,3), NE, E et SE donnent `OutsideMap`, et S, SW, W et NW donnent `RotationBlocked`, ainsi que NW en (7,1) à (7,3). En (6,1) et (6,2), les huit directions sont admises.

**Sabotage** (clone 2), exécuté. P6 est ramenée à 1 400 mm de large, soit un jeu de 50 mm au lieu du contact.
- Résultat : contrôle fumée en code 1, 184 « SMOKE OK », **un seul échec**, la ligne du contact (« … demi-largeurs 750 + 700 mm »), puis « SMOKE : ÉCHEC (1 contrôle(s)) ».
- Restauration vérifiée par `cmp`, code 0.

### A.2 Constats de la première relecture

**MI-1 — levé.**
- **Correction :** `README.md` l. 103 dit désormais : « case infranchissable en rouge brique, barrée d'une croix sombre, de la couleur du fond ; mur en trait rouge brique ».
- **Conformité au dessin :** c'est ce que dessine `BattleScene._Draw`, inchangé : remplissage `ObstacleColor`, deux diagonales `BackgroundColor` de 2 px, murs en `ObstacleColor` à l'épaisseur du moteur (inspecté).
- **Cohérence :** la puce ne contredit plus la puce « Palette ».
- **Lignes 18-19 du README :** gris et noir, elles décrivent la scène du prototype et sont exactes (`PrototypeScene.cs` l. 41 et 45, `BlockedColor` et `WallColor`).

**MI-2 — levé.** L'essai de l'étape 8 du livrable 4 est jouable et conforme : deux soldats du Joueur, côte à côte, alignés, contact admis, aucun refus.
- **Données :** P5 et P6, unités du Joueur aptes et debout, de 1 500 × 600 × 1 800 mm, face N, en (6,2) et (7,3). C'est l'emprise `Long` de H5 et N3 dans la bataille principale (`BattleScenarios.cs` l. 89 et 92).
- **Ce qui se passe :** un pas N amène P6 en (7,2). Les deux emprises partagent alors l'arête x = 9 750 mm sur toute leur profondeur, sans chevauchement : contact exact, confirmé par `ContactGeometry.Classify` dans la sonde. Pendant la translation, le contact est glissant ; il est admis (A-5, M6-C10).
- **Contrôle fumée :** les lignes 179 à 183 tirent chaque attendu du moteur, appelé sur l'état d'avant l'action :
  - l'admission est lue dans `LastWalk` : `Refusal None`, ordre complet, un pas N sans rotation ;
  - la position, la face, les ressources, le journal et la trace passent par l'aide `Walk` existante.
- **Vérification géométrique :** la propriété « côte à côte, alignées, au contact exact » est contrôlée **dans le test**, sur les champs publics de la vue (même face N, même ligne, même profondeur, deux fois la distance des centres égale à la somme des largeurs). C'est un oracle de test, pas une règle de la scène : `BattleScene.cs` est inchangé. Le sabotage montre que cet oracle détecte un écart de 50 mm.
- **Procédure :** exacte sur la séquence du contrôle fumée (sonde ci-dessus). C'est l'étape 10, et l'ancienne étape 10 devient 11.

### A.3 Points demandés

1. **MI-1 et MI-2** : levés (voir A.2).
2. **Cohérence des données et essais existants : intacts.**
   - **Ce qui reste identique :** chemins, passages, sens de rotation, coûts et refus. Sonde : P2 E→E puis NE/N→SE/E ; P1 NE/N→E→SE/E puis SE/S ; hors zone en (5,4) ; posture non debout pour P3 ; P4 en 5 pas pour 24 TU, puis W pour 4 TU au tour 2. Les textes du contrôle fumée sont identiques.
   - **Ce qui change :** seuls les comptes des zones de P2, P1 et P4. Aucune case citée par le README ni contrôlée nommément n'est retirée.
   - **README :** la table, la procédure et la phrase du contrôle fumée sont exactes.
   - **Commentaire de `WalkUnits` :** exact.
   - **Création :** la bataille de 10 unités est créée sans erreur. La garde est respectée, puisque P5 et P6 sont du Joueur.
3. **Constats du producteur après le contact : exacts, et conséquences de règles adoptées, non d'un défaut.**
   - **Bord de la carte :** MEC-0003 traite les bords comme des obstacles (registre, l. 471 et 516). Une emprise de 1 500 mm de large touche le bord en colonne 7. Toute rotation au centre de la case l'en ferait sortir, puisque le rayon balayé vaut √(750² + 300²) ≈ 808 mm > 750 mm. Le modèle MEC-0003 public, **sans aucune unité**, refuse ces rotations.
   - **Contact :** de même, deux emprises au contact ne peuvent pas tourner : une rotation chevaucherait aussitôt l'autre (A5, A7, A-5, M6-C10).
   - **Impasses :** celles de (7,0) et de (5,1) découlent du même ordre des contrôles (rotation au départ, A5) et de H2.
   - **Saisine du propriétaire :** aucune décision n'est requise pour clore I2. Le choix des cases (6,2) et (7,3) est un détail technique de données de test, que le mandat §11 laisse aux agents. Je recommande en revanche de **porter ces constats à la connaissance du propriétaire** dans le rapport de fin de lot, comme retour du prototype et non comme point à trancher : une grande unité au contact d'un bord ou d'une autre unité ne peut plus tourner sur place, et l'orientation d'arrivée peut produire une impasse. C'est le genre d'observation que le §9 de `CLAUDE.md` demande d'évaluer « dans [son] contexte global ».
4. **Contrôles** : voir A.1.
5. **Périmètre** : rien d'autre n'a changé (voir l'objet relu).

**Ajout du coordinateur au README (« Essais manuels déclarés par le propriétaire »)** : fidèle au mandat, sans affirmation supplémentaire.
- **Texte comparé :** mandat LOT-1R §1, l. 3-14 : « La tranche I1 est validée. Les six essais manuels du propriétaire sont satisfaisants : affichage ; sélection ; fin de tour ; suspensions ; réinitialisation ; ergonomie générale. Consigner ces résultats comme déclarations du propriétaire, distinctes des contrôles automatisés. »
- **Concordance :** les six intitulés sont identiques, dans le même ordre. La date est exacte, celle du message indexé. Le renvoi au §1 est exact. « Distinctes des contrôles automatisés » reprend le mandat. « Ses six essais » se rapporte au propriétaire.
- **Restrictions ajoutées :** « non reproduites de façon indépendante » et « ni le système, ni le commit essayé, ni les périphériques ne sont précisés » décrivent ce que le mandat ne dit pas ; elles n'ajoutent aucun fait.
- **Emplacement :** fin de la section I1, juste avant `## Bataille de marche`. Il est cohérent.

### A.4 Nouveaux constats

**NC-1 (note) — L'essai du contact repose sur des « soldats » de 1 500 mm de large.** Dans le périmètre du mandat : oui.
- **Pourquoi :** avec l'emprise de référence de 600 mm, deux soldats posés dans des cases voisines de 1 500 mm ne peuvent jamais se toucher (300 + 300 < 1 500). L'essai est donc démonstratif.
- **Conformité :** c'est permis (données de test au sens d'A-10.4 ; aucune restriction des dimensions, 1P-Q4). Le commentaire de `WalkUnits` et la table du README donnent l'emprise, mais la procédure ne dit pas pourquoi.
- **Correction proposée, facultative :** une demi-phrase à l'étape 10, ou dans le rapport de fin de lot, pour que le propriétaire ne lise pas ces gabarits comme des soldats ordinaires.

**NC-2 (note) — Les chiffres de l'étape 10 supposent les étapes 1 à 9 suivies comme écrites.** Les zones de 3, 2 et 6 cases sont vérifiées sur la séquence du contrôle fumée seulement. Une autre suite de destinations, aux étapes 3 à 9, n'a pas été explorée (non vérifié). R recrée la bataille. Aucune correction requise.

### A.5 Non vérifié

- Essai sur écran réel, à la souris et au clavier physiques : les clics sont simulés.
- Lisibilité à l'œil des deux barres jaunes accolées : je n'ai pas relancé les captures sous Xvfb.
- Effet sur les zones d'autres suites d'actions que celle du contrôle fumée (NC-2).
- CI : rien n'est poussé.

### A.6 Avis

**Favorable.**
- **Constats :** MI-1 et MI-2 sont levés. Aucun nouveau constat bloquant, majeur ni mineur : NC-1 et NC-2 sont des notes.
- **Contrôles :** le client compile en Release et en Debug, sans avertissement, et son format est conforme. Le contrôle fumée donne 185 « SMOKE OK », dont les 153 de la base, à l'identique, et sans aucun échec.
- **Hors des 3 fichiers du client :** rien n'a changé.
- **Ajout du coordinateur :** fidèle au mandat.

Les constats N-1 à N-9 de la première relecture sont inchangés. La validation finale appartient au propriétaire.
