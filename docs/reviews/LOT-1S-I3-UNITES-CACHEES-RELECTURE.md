# LOT-1S — Rapport de relecture indépendante (tranche I3 de MEC-0006)

- **Relecteur** : agent distinct du producteur de la simulation, du producteur du client et de l'auteur des tests d'acceptation.
- **Date** : 5 décembre 2026.
- **Objet** : le diff de travail non commité de la branche `claude/lot-1s-i3-unites-cachees-perception-physique` par rapport à
  `HEAD` = `origin/main` = `9226cf893a3cafd4b31527c0af85b09d374151b7` : 18 fichiers suivis modifiés (1 936 insertions,
  179 suppressions) et les fichiers non suivis du lot.
- **Statut de ce document** : il rend des constats. Il ne vaut pas validation : la validation finale appartient au propriétaire.
- **États employés** : **[EXÉCUTÉ ET RÉUSSI]**, **[EXÉCUTÉ ET ÉCHOUÉ]**, **[INSPECTÉ SEULEMENT]** et **[NON VÉRIFIÉ]**.
  Pour un sabotage, « échoué » est le résultat attendu, puisque c'est la détection.

## 0. Synthèse

- **Constats** : aucun bloquant, un majeur, quatre mineurs, et des remarques.
- **Le majeur** :
  - l'adaptation de `Behaviour8` (b) et (c) dépasse l'arbitrage n° 2 du propriétaire ;
  - le nouvel assistant ne compare plus cinq propriétés publiques de l'état ni deux de la vue, qui étaient comparées avant ;
  - la comparaison de la vue n'est donc pas la seule à changer.
- **Contrôles du dépôt, tous [EXÉCUTÉ ET RÉUSSI]** :

  | Contrôle | Résultat | Code de sortie |
  |---|---|---|
  | `dotnet build` | 0 avertissement, 0 erreur | 0 |
  | `dotnet test` | 355 tests sur 355 | 0 |
  | `dotnet format --verify-no-changes` | aucun écart | 0 |
  | `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |

- **Référence à `HEAD`, [EXÉCUTÉ ET RÉUSSI]** :
  - 329 tests ;
  - 224 contrôles fumée.
- **Témoin sain dans la copie jetable** :
  - 355 tests ;
  - 284 SMOKE OK ;
  - les 224 premières lignes de la fumée sont identiques à celles de `HEAD`.
- **Sabotages** : 21 défauts introduits un à un (7 dans le client, 14 dans la simulation) et 1 témoin sain. 18 sont détectés. 3 survivent (M07, M09, M12) : ce sont des trous de test, et non des défauts du produit, mais la sonde montre que chacun correspond à un cas atteignable par l'API publique (constats m-2 à m-4).
- **Règles normatives** (M6-C12 à M6-C16, 1Q-QF1, 1Q-T2) : implémentation conforme sur les points examinés.
- **Non-fuite** : aucune fuite d'une unité cachée trouvée.
- **Géométrie** :
  - seules les quatre fonctions autorisées sont employées ;
  - `Movement/` est inchangé ;
  - l'arithmétique est exacte.

## 1. Méthode

1. Lecture de `CLAUDE.md`, du brief du relecteur et du mandat en entier. J'ai lu en outre :
   - MEC-0006, M6-C12 à M6-C16 et la section 12 ;
   - le §4 du brief du producteur de la simulation (décisions du coordinateur) ;
   - les trois rapports, que je n'ai pas tenus pour des preuves.
2. Relecture du diff complet (`git diff HEAD`) et des fichiers non suivis.
3. Contrôles réexécutés dans le dépôt, en lecture seule.
4. Mise en place d'une copie jetable : `git worktree add --detach …/relecture/worktree HEAD`.
   - J'y ai recopié l'arbre de travail courant, fichiers non suivis compris, sans `bin/`, `obj/`, `.git` ni `.godot/`.
   - `rsync` étant absent, la copie s'est faite par `tar` ; `diff -rq` constate une copie **identique**.
   - J'ai aussi extrait `HEAD` par `git archive` (dossier `relecture/head-copy`) pour la référence de 329 tests et la sonde temporelle. Ce dossier a été supprimé à la fin.
5. Sabotages : 22 exécutions (7 dans le client, 14 dans la simulation et 1 témoin sain).
   - Chaque défaut est appliqué seul par remplacement exact, et le script vérifie que la chaîne n'apparaît qu'une fois.
   - La commande est lancée sur la suite complète, puis le fichier est restauré depuis une copie de référence.
   - Script : `relecture/scripts/sabotages.py` ; journaux : `relecture/logs/<Id>.log`.
6. Sondes ajoutées **dans les copies jetables seulement**, jamais dans le dépôt :
   - atteignabilité des cas des sabotages survivants, sur l'arbre relu puis sous chaque sabotage (constats m-2 à m-4) ;
   - durées (§6).
7. Fin du travail dans la copie :
   - `git -C /home/user/bastion worktree remove --force …/relecture/worktree` : code 0 ;
   - `git worktree list` ne liste plus que `/home/user/bastion` ;
   - `diff -rq` montre que `src/` et `tests/` du dépôt restent identiques à l'arbre relu au départ (code 0) **[EXÉCUTÉ ET RÉUSSI]**.

Au démarrage, j'ai exécuté `git fetch origin main` (CLAUDE.md §5).

- Cette commande ne met à jour que la référence distante et `FETCH_HEAD`, sans toucher à l'index, à l'arbre de travail ni aux branches locales.
- `origin/main` reste `9226cf8`. Je le signale par transparence.

Je n'ai rien écrit d'autre dans `/home/user/bastion`.

Pendant la relecture, le coordinateur a ajouté `docs/reviews/LOT-1S-I3-UNITES-CACHEES.md` et `docs/reviews/LOT-1S-I3-UNITES-CACHEES-CAPTURES/`. Ces fichiers sont hors du diff qui m'a été confié : je ne les ai pas relus. **[NON VÉRIFIÉ]**

## 2. Contrôles réexécutés

| Commande | Où | Sortie utile | Code | Durée | État |
|---|---|---|---|---|---|
| `dotnet build` | dépôt | `0 Warning(s)`, `0 Error(s)` | 0 | 1,6 s | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet test` | dépôt | `Passed! - Failed: 0, Passed: 355, Skipped: 0, Total: 355, Duration: 1 m 13 s` | 0 | 76 s | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet format --verify-no-changes` | dépôt | aucune sortie | 0 | 10,9 s | [EXÉCUTÉ ET RÉUSSI] |
| `bash scripts/harness/test-hooks.sh` | dépôt | `== 75 tests, 0 échec(s) ==` | 0 | 1,4 s | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet test` | extrait de `HEAD` | `Passed! - Failed: 0, Passed: 329, … Total: 329` | 0 | 125 s (en concurrence avec les sabotages) | [EXÉCUTÉ ET RÉUSSI] |
| build du client, puis fumée headless | copie à `HEAD` (avant recopie) | 224 `SMOKE OK`, `SMOKE : RÉUSSITE` | 0 | 8 s | [EXÉCUTÉ ET RÉUSSI] |
| `dotnet build --no-incremental`, puis `dotnet test --no-build` | copie, arbre courant (témoin) | 0 avertissement ; 355 sur 355 | 0 et 0 | 5 s et 72 s | [EXÉCUTÉ ET RÉUSSI] |
| build du client, puis fumée headless | copie, arbre courant (témoin) | 284 `SMOKE OK`, 1 `SMOKE INFO`, `SMOKE : RÉUSSITE` | 0 | 22 s | [EXÉCUTÉ ET RÉUSSI] |
| `diff` des 224 premières lignes `SMOKE OK` du témoin avec celles de `HEAD` | copie | diff vide : texte et ordre identiques | 0 | — | [EXÉCUTÉ ET RÉUSSI] |

Ligne `SMOKE INFO` du témoin, recopiée telle quelle :

> ordre de P4 vers (9,3) avec relecture (4 pas de 250 ms) : ordre seul au moteur (hors interface, appel de contrôle) 330 ms ; clic traité par l'interface (ordre du moteur, zone, affichage) en 665 ms ; relecture achevée seule 1034 ms plus tard ; total 1699 ms

L'arithmétique des tests est cohérente : 355 = 329 + 26 nouveaux tests.

| Fichier | Tests |
|---|---|
| acceptation | 12 |
| non-fuite | 4 |
| oracle | 1 |
| développement | 9 |
| **Total** | **26** |

- Aucun test existant n'a été retiré : le compte et la lecture du diff le confirment.
- Les seuls tests existants modifiés sont les trois cités par les arbitrages.

## 3. Verdict par point du brief (§3)

### 3.1 Conformité normative

**Verdict : conforme sur les points examinés.**

- Restent les remarques R-4, R-5 et R-9.
- Restent aussi les constats m-2 à m-4 : ce sont des trous de test, et non des écarts du code. La sonde montre que le code relu se comporte comme le prescrit le texte.

- **Pas impayable (1Q-QF1).** Aucune révélation par blocage si le coût réel dépasse les TU **ou** l'énergie (`BattleWalk.cs:248`).
  - Le coût est calculé même quand la carte ou une unité refuse déjà le pas.
  - **[INSPECTÉ SEULEMENT]**. Le sabotage M02 (`>=` au lieu de `>`) est détecté **[EXÉCUTÉ]**.
- **Portions dans l'ordre physique.** L'ordre est : rotation, puis première translation, puis seconde translation du passage retenu.
  - Seule la première portion bloquée est retenue, même quand la carte la bloque (`PhysicalDetection.cs:41-99`, en particulier `:79-87`).
  - Le demi-tour n'est bloqué que si ses deux sens le sont. Ses bloqueurs sont l'union des deux sens ; par symétrie centrale, les deux sens balaient la même région.
  - **[INSPECTÉ SEULEMENT]**. Le sabotage M19 (portion bloquée par la carte ignorée) est détecté **[EXÉCUTÉ]**.
- **Pas d'autre passage ni de recalcul.** Le chemin et les passages sont figés au plan (`BattleWalk.cs`, boucle d'`Execute`), et le premier refus arrête l'ordre. **[INSPECTÉ SEULEMENT]**
- **Pas refusé.** Il est sans coût ni déplacement, et les pas acceptés restent acquis.
  - Pour un pas refusé, la boucle ne remplace que la connaissance : `WithKnowledge` garde les unités.
  - `Behaviour8` (a), `Behaviours2_3_6_10_…` et `CheckRestitution` le vérifient **[EXÉCUTÉ ET RÉUSSI]**.
- **Obstruction.** Elle dure jusqu'au premier pas **accepté** du révélateur.
  - Ses obstructions sont retirées au pas accepté, filtre `Revealer != unit` (`BattleWalk.cs:131`).
  - Elles sont conservées par `With`, par les phases et par la sélection.
  - Le sabotage M03 (obstructions effacées aussi par un pas refusé du révélateur) est détecté **[EXÉCUTÉ]**.
- **Rencontres.**
  - Elles couvrent la rotation, la translation et l'arrivée, l'instant unique compris ; un corps compte quand il est touché ou recouvert.
  - L'instant initial est exclu, en translation par `meeting.Upper.Sign > 0` et en rotation par l'exclusion de `StartPose`.
  - Aucune rencontre n'est cherchée pour un pas refusé.
  - Références : `UnitFootprints.cs:62-86` ; `PhysicalDetection.cs:105-` ; `BattleWalk.cs:128`.
  - Les sabotages M05, M06, M08 et M10 sont tous détectés **[EXÉCUTÉ]**.
- **Maintien.**
  - Les candidats sont les unités visibles avant le pas et celles rencontrées pendant le pas. Une unité du Joueur doit être en contact (`Classify` ≠ `Separated`), aux positions d'après le pas.
  - Le maintien ne révèle jamais seul.
  - Le coordinateur a fait un choix littéral pour 1P-Q11 : « au moins une unité du Joueur », quel que soit son état (`BattleWalk.cs:267-277`). Ce choix est signalé : voir m-2. Le maintien par le révélateur après la fin de son obstruction est traité au constat m-3.
- **Disparition.** Elle se fait sans marqueur ni dernière position, et la vue est recomposée à chaque pas. **[INSPECTÉ SEULEMENT]** ; tests `Behaviours9_10_…` et `Behaviours7_9_10_…` **[EXÉCUTÉ ET RÉUSSI]**.
- **Planification ultérieure sur la vue mise à jour.** La planification lit `ViewOf(Player)`, révélées comprises.
  - Le chemin engagé n'est jamais modifié.
  - Les tests `TJ26_…` et `Trial6_…` en relèvent un cas : le nouvel ordre est planifié sur la vue qui connaît l'unité révélée **[EXÉCUTÉ ET RÉUSSI]**.
- **Vues Hostile et Neutre inchangées.** `ViewOf` ne compose les nouvelles sources que pour le Joueur.
  - `CheckRestitution` le contrôle à chaque ordre des tests d'acceptation **[EXÉCUTÉ ET RÉUSSI]**.
  - Le sabotage S14 de l'auteur des tests le couvre aussi.
- **Décisions du coordinateur (brief du producteur, §4).**
  - Je relève une contradiction de rédaction sur les rencontres (R-9) : le brief dit « chaque unité non-Joueur », M6-C13 dit « une unité cachée ». Le code suit le texte normatif.
  - Je n'ai trouvé aucune autre contradiction.
  - R-4 signale une lecture littérale de M6-C12, sans contradiction.

### 3.2 Non-fuite (M6-C16)

**Verdict : aucune fuite trouvée.** Restent les remarques R-3, R-6 et R-7.

- **Zone, chemin et passage.** Ils sont calculés sur la seule vue du Joueur. Le test `M6C16_Behaviours1_12_…TwinBattles…` et le sabotage S21 de l'auteur des tests les couvrent **[INSPECTÉ SEULEMENT]**.
- **Motif d'un pas refusé.** Le motif communiqué est l'évaluation de MEC-0003 sur la carte et les unités conscientes visibles après la mise à jour du pas (`BattleWalk.cs:301-331`).
  - Pour un pas accepté, l'égalité avec le pas réel est vérifiée, et le code lève une exception sinon.
  - J'ai vérifié analytiquement que les deux sens d'un demi-tour donnent le même communiqué. **[INSPECTÉ SEULEMENT]**
  - Les sabotages M01 (motif réel communiqué) et M13 (`Order` construit sur l'exécution réelle) sont détectés **[EXÉCUTÉ]** ; voir §5.
- **Messages et `WalkResult.Steps`.**
  - Ils ne citent que les unités révélées, rencontrées, ou connues puis disparues.
  - Les vues par pas ne contiennent que ce que le Joueur connaît.
  - Les événements de phase passent par la projection `EventsVisibleTo`, inchangée.
  - **[INSPECTÉ SEULEMENT]** ; les quatre tests de `BattleHiddenNonLeakTests` et `CheckRestitution` **[EXÉCUTÉ ET RÉUSSI]**.
- **Exceptions.**
  - Les deux `InvalidOperationException` du moteur (`BattleWalk.cs:255` et `:325-329`) ne dépendent que de contradictions jamais atteintes.
  - Leur texte cite le motif réel ; elles ne sont pas atteignables par un flux réel, par le raisonnement de `Communicated`.
  - **[INSPECTÉ SEULEMENT]**
- **Client** :
  - **Rendu.** Il se fait sur `DisplayedUnits`, c'est-à-dire la vue du pas pendant la relecture, puis la vue finale.
  - **Survol, clic et sélection.** `PickAt` porte sur les unités affichées et ne lit que la vue.
  - **Panneau de débogage.** Il montre la même vue.
  - **Bandeau d'événements.** Il ne reprend que les textes du moteur.
  - Les sabotages C01 à C07 sont tous détectés **[EXÉCUTÉ]**.
- **Unité cachée et unité inexistante.** Une commande qui vise une unité cachée reçoit la même réponse que si l'unité n'existait pas. Le test `M6C16_Behaviours1_12_…` et le sabotage S22 de l'auteur des tests le couvrent ; **[EXÉCUTÉ ET RÉUSSI]** par la suite.
- **Durée de calcul** : voir §6 et R-6.

### 3.3 Géométrie (mandat §9)

**Verdict : conforme.**

- **Fonctions employées.** Les seuls appels à `ContactGeometry` dans `Battle/` sont `Classify` (4), `Translate` (4), `RotationOverlaps` (3) et `RotationContacts` (3) **[EXÉCUTÉ ET RÉUSSI]**, par `grep`.
  - `RotationContacts` est appelé directement (`UnitFootprints.cs:65`). Pour une rotation qui chevauche, il ne rend que l'indicateur `Overlaps`, sans angle : la classe 5 n'est pas sollicitée.
  - Une rotation de pas va au plus jusqu'au demi-tour, soit 4 huitièmes : on reste dans le domaine validé. **[INSPECTÉ SEULEMENT]**
- **Aucune modification du noyau.** `git diff --stat HEAD -- src/Bastion.Simulation/Movement` est vide **[EXÉCUTÉ ET RÉUSSI]**.
- **Arithmétique exacte.** Les décisions de bataille ne contiennent ni flottant ni tolérance. Le seul `Math.Min/Max` porte sur des entiers (`UnitFootprints.cs:201-204`).
- **Préfiltre.** Le préfiltre à pavés ouverts (`UnitFootprints.cs:211-212`) date d'I2.
  - Il ne sert qu'aux chevauchements de `UnitOccupants`, où un contact tangent ne bloque pas.
  - Aucun chemin de contact d'I3 (`Meet`, `TranslationMeets`, `RotationMeetsAfterStart`) ne passe par un préfiltre.
  - **[INSPECTÉ SEULEMENT]** ; le sabotage S13 de l'auteur des tests le couvre aussi.

### 3.4 Périmètre (mandat §13)

**Verdict : conforme, sauf le constat majeur M-1.**

- **Chemins modifiés.**
  - Les fichiers modifiés se trouvent tous dans les chemins autorisés : `Battle/`, tests de bataille, client et README du client, mandats et index, rapports.
  - `MovementModel.cs` est inchangé, bien que le mandat en autorise la modification.
  - **[EXÉCUTÉ ET RÉUSSI]**, par `git status` et `git diff --stat`.
- **Harnais et registres intacts.** Diff vide pour `.claude/`, `scripts/harness/`, `.github/workflows/`, `CLAUDE.md`, `docs/gameplay/`, `docs/decisions/` et `docs/references/` **[EXÉCUTÉ ET RÉUSSI]**.
- **Dépendances.** `Bastion.Simulation` n'a aucune dépendance Godot ; « Godot » n'apparaît que dans un commentaire du csproj. **[EXÉCUTÉ ET RÉUSSI]**
- **OXCE.** Aucune référence à OXCE dans le diff **[EXÉCUTÉ ET RÉUSSI]**.
- **Arbitrage n° 1.**
  - Seules les assertions de garde changent, ainsi que les résumés XML, dont le nom est déclaré historique (R-2) : `Assert.Null` devient `Assert.NotNull` et `Assert.Empty`. Le rang de l'énumération est retiré, puisque le code d'erreur est supprimé.
  - Garde supprimée : `BattleValidation.cs` (retrait de `CheckIncrementGuard` seul) ; les autres validations sont conservées.
  - **[INSPECTÉ SEULEMENT]**
- **Arbitrage n° 2** : dépassé, voir M-1.

### 3.5 Client

**Verdict : conforme.** Restent les remarques R-3, R-7 et R-8 et le constat m-1.

- **Aucun accès interne.** `InternalsVisibleTo` ne vise que `Bastion.Simulation.Tests` (`src/Bastion.Simulation/InternalsVisibleToTests.cs:3`). Le client ne peut donc lire ni l'état réel ni un membre interne. **[EXÉCUTÉ ET RÉUSSI]**, par `grep`.
- **Aucune règle recalculée.** Le client affiche les résultats du moteur.
  - Les événements de connaissance sont tirés de `WalkStepReport.Message`, par découpe du texte du moteur (`BattleScene.cs:732`).
  - **[INSPECTÉ SEULEMENT]**
- **Relecture R2.**
  - Le pas dure 0,25 s. Une unité rencontrée n'est montrée que pendant son pas ; le sabotage C01 le confirme.
  - Je n'ai trouvé aucune durée de visibilité ajoutée au-delà de la restitution du moteur.
  - **[INSPECTÉ]** et **[EXÉCUTÉ]**.
- **Acquis préservés (mandat §11) et touches 5 à 8.** Les 224 contrôles d'origine sont identiques en texte et en ordre (diff vide), et la fumée réussit. **[EXÉCUTÉ ET RÉUSSI]**
- **Copie de `HiddenBattle()`.** `BattleScenarios.cs` en est une copie fidèle, à l'écart déclaré près : les libellés de relations. **[INSPECTÉ SEULEMENT]**

### 3.6 Tests

**Verdict : la couverture des douze comportements du mandat §12 est effective.**

- Restent les trois trous m-2 à m-4 : des cas atteignables que rien ne teste.
- Restent aussi les détections minces signalées au §5.

Correspondance relevée par lecture des tests ; chaque test cité a réussi dans la suite complète, et le §5 dit lesquels détectent quels sabotages.

| Comportement du mandat §12 | Tests qui le démontrent (préfixes des noms de méthode) |
|---|---|
| 1. Une unité cachée ne change pas la zone | `M6C16_Behaviours1_12_…TwinBattles…` (non-fuite) ; `CT07_…` |
| 2. Le bloqueur caché est révélé | `Behaviours2_3_6_10_TJ25_…HiddenGuardInCorridor…` ; `Trials1And2_…` ; `Behaviour5_LOT1P_MapBlockedFirstPortion_…HiddenRotationBlocker…` |
| 3. Le pas refusé est sans coût | `Behaviours2_3_6_10_…` ; `Behaviour8_M6C10_…` (a) existant ; `CheckRestitution` |
| 4. Le pas impayable ne révèle rien | `Behaviours3_4_1QQF1_…` ; `CommunicatedOutcome_…` (développement) |
| 5. Seule la première portion est concernée | `Behaviour5_PA1_16_48_…` ; `Behaviour5_LOT1P_MapBlocked…` ; `TJ26_T1K65_CT09_…` ; `Trial6_…` ; `HalfTurn_…` (développement) |
| 6. La sélection et le tour gardent la connaissance | `Behaviours2_3_6_10_…` ; `Trials1And2_…PersistsAcrossPhases…` |
| 7. Une rencontre est restituée | `Behaviours7_9_10_…` ; `LOT1P_PA1_18_24_26_49_…` ; `CT08_O6_…` ; `PA1_43_…` ; `Trial5_…` |
| 8. Un corps caché ne stoppe pas la marche | `Behaviour8_PA1_13_21_23_28_38_…` ; `Trial3_…` |
| 9. Une seconde unité maintient | `Behaviours9_10_…StaticContactOfASecondSoldier…` ; `Behaviours7_9_10_…` ; `Trials4And8_…` |
| 10. Disparition sans source | `Behaviours2_3_6_10_…` ; `Behaviours9_10_…` ; `Behaviours7_9_10_…` |
| 11. Les déclarations sont indépendantes | `Behaviour11_T1K80_…` ; `Trial3_…` |
| 12. Le client ne divulgue rien | fumée du client (`CheckNoLeak` après chaque essai) ; côté moteur, `M6C16_Behaviours1_12_…` |

- Le test de développement `Timing_ZoneAndOrder_InTheHiddenBattle` mesure sans seuil et n'affirme que l'acceptation. Il se déclare comme tel (« Mesure rapportée, sans seuil ») : ce n'est pas un test qui passerait à tort.

- **Couverture des critères.** CT-04 et CT-07 à CT-13, TJ-25 et TJ-26, O3, O4 et O6, PA1, 1Q-QF1 et 1Q-T2 sont cités par au moins un test **[EXÉCUTÉ ET RÉUSSI]**, par `grep`.
  - CT-01 (frontière de simulation) relève de l'architecture.
  - Je l'ai vérifié par l'absence de dépendance Godot.
- **Oracle.**
  - `BattleHiddenOracleTests` compare le moteur à des oracles exacts (`ExactOracles`) indépendants du noyau `ContactGeometry`.
  - L'oracle n'appelle donc pas le code qu'il juge.
  - **[INSPECTÉ SEULEMENT]**
- **Assertions vides ou recopiées.** Je n'en ai pas trouvé dans les fichiers lus. Les attendus sont écrits en clair (cases, ressources, sources, portions). **[INSPECTÉ SEULEMENT]**
- **Durées** : voir §6.

### 3.7 Documents

**Verdict : conforme.** Reste le constat m-1, qui porte sur le README du client.

- **Archive du mandat.** `sha256sum` donne `23836355e497758503880c88131183cff7b190bca171c889bcd9c28a1e04d167`, égal à la ligne d'index (`docs/mandates/README.md:48`) **[EXÉCUTÉ ET RÉUSSI]**.
  - La ligne d'index transcrit les deux arbitrages complémentaires du 5 décembre 2026.
- **Règle à trois niveaux.**
  - Elle est consignée dans `src/Bastion.Client.Godot/README.md:180`, avec la restriction de portée du mandat §1 : « pour les modes actuels de sélection et de déplacement, sans préjuger des futures modalités de ciblage, de combat ou d'interaction ».
  - Le paragraphe « Suite » de `docs/reviews/LOT-1R-CLOTURE-I2-ARBITRAGE-M2.md` renvoie à cette consignation.
  - **[INSPECTÉ SEULEMENT]**
- **Registres.** Rien n'est inscrit dans les registres ; diff vide **[EXÉCUTÉ ET RÉUSSI]**.

## 4. Constats

### Bloquants

Aucun.

### Majeurs

**M-1 — L'adaptation de `Behaviour8` (b) et (c) dépasse l'arbitrage n° 2 du propriétaire.**

- **Où.**
  - `tests/Bastion.Simulation.Tests/Battle/BattleWalkTests.cs:494` et `:510` : appels de l'assistant.
  - `:514-521` : l'assistant local `AssertUnchangedButRevealed`.
  - `:68-72` : l'ancien `AssertUnchanged`.
- **Texte en jeu.**
  - Arbitrage n° 2 : « seule la comparaison de vue change (unités réelles inchangées ; vue = vue précédente + H de source Obstruction) ».
  - Transcription de l'index (`docs/mandates/README.md:48`) : « seule la comparaison de vue changeant (unités réelles inchangées ; vue du Joueur égale à la vue précédente augmentée de l'unité bloquante, de source « obstruction ») ».
  - Mandat §13 : « Ne modifier aucun test de simulation existant ». Le brief du relecteur §3.4 demande des adaptations « limitées à ce que disent les arbitrages ».
- **Ce qui était comparé.** L'ancien `AssertUnchanged` comparait `Observe(before) == Observe(after)`.
  - `Observe` (`BattleTestData.cs:162-199`) relève par réflexion **toutes** les propriétés publiques de `BattleState` : `ActiveSide`, `Map`, `Relations`, `Status`, `Turn`.
  - Il relève aussi `ViewOf(Player)` en entier : `Observer`, `Map`, `Units`.
  - S'y ajoutait la comparaison `before.Units == after.Units`.
- **Ce qui est comparé désormais.** Le nouvel assistant ne compare que :
  - `Units` ;
  - `ViewOf(Player).Units` privé de H ;
  - de H, ses seules sources `Bases`.
- **Ce qui n'est plus comparé en (b) et (c).**
  - `Turn`, `ActiveSide`, `Status`, `Map` et `Relations` de l'état.
  - `Observer` et `Map` de la vue.
  - La description publique de H hors sources : position, orientation, état, posture, absence de ressources. L'arbitrage dit pourtant « vue précédente augmentée de l'unité bloquante ».
- **Preuve.**
  - `git diff HEAD -- tests/Bastion.Simulation.Tests/Battle/BattleWalkTests.cs`, hunks `@@ -488,7` et `@@ -504,9`.
  - Lecture de `BattleState.cs:120-174` (membres publics) et de `SideView.cs:70-74`.
  - **[INSPECTÉ SEULEMENT]**
- **Portée.**
  - Le risque fonctionnel est faible : `OrderWalk` ne touche pas à ces propriétés dans le code relu. **[INSPECTÉ SEULEMENT]**
  - L'écart reste un affaiblissement d'un test existant, hors du périmètre que le propriétaire a fixé lui-même.
  - Une comparaison qui garde l'ancien relevé public, vue exceptée, plus « vue = vue d'avant + H(Obstruction) », restait possible.
  - Je ne tranche pas : je signale.

### Mineurs

**m-1 — README du client : la durée de la relecture est attribuée à tort au mandat.**

- **Où** : `src/Bastion.Client.Godot/README.md:257`, qui écrit : « 0,25 s par pas, au milieu de la fourchette du mandat (0,2 à 0,3 s) ».
- **Texte en jeu.** Le mandat ne fixe aucune fourchette. Il dit seulement : « La présentation peut utiliser une restitution pas à pas des résultats du moteur. Ne pas inventer une durée de visibilité supplémentaire. » (`BASTION-MANDAT-LOT-1S-v1.0-transcription.md:123`).
- **Origine réelle.** La fourchette « de l'ordre de 0,2 à 0,3 s par pas, à justifier » vient du brief du coordinateur au producteur du client (`…/scratchpad/lot1s/BRIEF-PRODUCTEUR-CLIENT.md:37`).
- **Preuve.**
  - `grep -n "0[.,][23]\|200 ms\|300 ms\|durée"` sur la transcription du mandat ne trouve que les lignes 123, 134 et 273, sans fourchette **[EXÉCUTÉ ET RÉUSSI]**.
  - Les registres LOT-1P et `docs/gameplay` n'en contiennent pas non plus.
- **Effet.** C'est une erreur de traçabilité : le README fait passer une décision technique du coordinateur pour une exigence du propriétaire.

**m-2 — Le choix littéral de 1P-Q11 n'est couvert par aucun test (sabotage M09 survivant).**

- **Où** : `BattleWalk.cs:267-277` (`Maintained`). Le maintien vaut pour toute unité du Joueur, « quel que soit son état ».
- **Texte en jeu.**
  - M6-C14 et 1P-Q11 : « tant qu'au moins une unité du Joueur maintient un contact physique ».
  - Le brief du producteur (§4.2.4) en fait une décision du coordinateur, à signaler.
- **Preuve que le défaut passe la suite.** Avec le maintien réservé aux unités conscientes (M09), `dotnet test` donne 355 réussites sur 355, code 0 **[EXÉCUTÉ ET RÉUSSI]** : le défaut survit.
- **Preuve que le cas est atteignable** (sonde par l'API publique, `probe-test.log`, puis `probe-M09.log`) :
  - Données : un soldat du Joueur inconscient Q (2 400 × 600 mm, couché) touche une unité cachée H. P1 est révélé par blocage en marchant vers H, puis s'éloigne.
  - Sur l'arbre relu, après l'ordre 2, la vue finale est `H[Contact]`.
  - Sous M09, on obtient « Pas 1 : H n'est plus visible. » et une vue vide.
  - **[EXÉCUTÉ ET RÉUSSI]**
- **Effet.** Le comportement implémenté est celui que le coordinateur a choisi, mais rien ne le fige : une régression ou un revirement passerait inaperçu.

**m-3 — Le maintien par le révélateur après la fin de son obstruction n'est couvert par aucun test (sabotage M12 survivant).**

- **Où** : `BattleWalk.cs:128`. Les candidats au maintien sont les unités visibles avant le pas et celles rencontrées, lues **avant** le retrait des obstructions du marcheur.
- **Texte en jeu.** M6-C14 (`GAMEPLAY-DECISIONS.md:1108`) : « U est visible si une déclaration ou une obstruction est active, ou si U, **visible avant l'événement** ou rencontrée pendant celui-ci, reste au contact d'une unité du Joueur ».
- **Le sabotage.** M12 exclut des candidats les unités visibles seulement par une obstruction du marcheur. `dotnet test` donne 355 sur 355, code 0 : le défaut survit **[EXÉCUTÉ ET RÉUSSI]**.
- **Preuve que le cas est atteignable** (sonde) :
  - Données : P1 orienté S en (1,1) ; H de 2 400 × 2 400 mm en (2,1), au contact.
  - Ordre 1 : la rotation est bloquée et H est révélé (`H[Obstruction]`).
  - Ordre 2 : P1 → (1,2) par une translation qui glisse contre H et finit en contact d'angle. Sur l'arbre relu, la vue est `H[Contact]`.
  - Sous M12, on obtient « Pas 1 : H n'est plus visible. » ; le cas m-2 est atteint aussi.
  - **[EXÉCUTÉ ET RÉUSSI]**
- **Effet.** L'implémentation est conforme, mais une règle normative de M6-C14 (comportements 9 et 10) n'est pas protégée contre un défaut d'ordre de mise à jour plausible.

**m-4 — Le bloqueur déjà visible au pas refusé n'est couvert par aucun test (sabotage M07 survivant).**

- **Où** : `BattleWalk.cs:258` (filtre `!current.IsVisibleToPlayer(blocker)`) ; voir R-4.
- **Le sabotage.** M07 retire ce filtre. `dotnet test` donne 355 sur 355, code 0 : le défaut survit **[EXÉCUTÉ ET RÉUSSI]**.
- **Preuve que le cas est atteignable** (sonde) :
  - Données : P1 orienté E en (0,1) ; H de 2 400 × 600 mm en (2,1) ; ordre vers (4,1).
  - Pas 1 : H est rencontré à l'arrivée, puis maintenu (`H[Contact]`).
  - Pas 2 : le pas est refusé par H.
  - Sur l'arbre relu : aucun bloqueur révélé, vue `H[Contact]`.
  - Sous M07, le message ajoute « Pas 2 : H révélée par blocage (translation). » pour une unité **déjà visible**, et la vue devient `H[Obstruction,Contact]`.
  - **[EXÉCUTÉ ET RÉUSSI]**
- **Effet.** La restitution et le message changeraient sans qu'aucun test ne le voie. Le cas se produit dès qu'une rencontre précède un blocage dans le même ordre, avec un chemin planifié avant la rencontre.

### Remarques

- **R-1 — Commentaires périmés dans `BattleWalkTests.cs`.**
  - Le résumé de `RulesDespiteHiddenUnits` (`BattleWalkTests.cs:434-440`) est périmé. Il dit que la garde d'incrément « aurait refusé » cet état et que « Seuls les effets de M6-C10 et M6-C16 y sont contrôlés, aucune règle de révélation de la tranche I3 ».
  - Or la garde est supprimée, et (b) et (c) contrôlent désormais la révélation par obstruction de M6-C12.
  - Par ailleurs, `AssertUnchanged` (`:68-72`) n'est plus appelé par aucun test : `grep "AssertUnchanged("` ne trouve que sa définition.
  - Le build reste sans avertissement. **[EXÉCUTÉ ET RÉUSSI]**
- **R-2 — Noms des tests de garde.**
  - `Guard_WithRules_EveryNonPlayerUnitMustBeDeclaredToThePlayer` et `IncrementGuard_OneErrorPerUndeclaredNonPlayerUnit_CorpsesIncluded` vérifient désormais le contraire de leur nom.
  - Ce choix est déclaré dans leurs résumés (« Nom historique conservé pour la traçabilité du diff »), qui ont été réécrits.
  - Le changement des résumés XML va un peu au-delà de « seules leurs assertions de garde changeant ». Il est cohérent et ne change aucune vérification.
- **R-3 — Le panneau de débogage annonce l'issue de l'ordre pendant la relecture.**
  - Où : `BattleScene.cs:869` et `:913-917`. La ligne « Chemin exécuté » lit `Trace` et `LastWalk`, qui sont finaux (`:154`, `:676`, `:687`).
  - Elle liste donc tous les pas acceptés de l'ordre dès le premier pas de la relecture, et annonce ainsi un éventuel refus avant que la relecture ne l'atteigne.
  - Elle ne nomme aucune unité cachée et ne donne aucune position inconnue. Le panneau est fermé par défaut.
  - Le mandat §11 dit : « Le débogage ne doit pas compromettre la vue normale du joueur ».
  - **[INSPECTÉ SEULEMENT]**
- **R-4 — Lecture littérale de M6-C12 pour un bloqueur déjà visible.**
  - Où : `BattleWalk.cs:258`. Un bloqueur conscient déjà visible du Joueur ne reçoit pas de source `Obstruction`.
  - Cas atteignable : une unité rencontrée au pas k (chemin planifié sans elle) et maintenue par contact bloque le pas k+1.
  - Elle reste alors visible par `Contact` seul, et non par `Obstruction` et `Contact`.
  - En I3, les unités cachées ne bougent pas, donc le contact du même marcheur dure au moins autant que l'obstruction : la durée de visibilité est identique, seule la liste des sources affichée diffère.
  - C'est conforme au texte (« Révéler toutes les unités **cachées** qui bloquent… »). Je le signale sans le juger. **[INSPECTÉ SEULEMENT]**
- **R-5 — Garde 1Q-QF1 sans coût calculé.**
  - Où : `BattleWalk.cs:248`. La garde (a) suppose un coût. Pour un pas sans coût calculé (`Cost` nul, par exemple une sortie de carte), seule la partie (b) s'applique.
  - Ce cas n'est pas atteignable par une planification sur la vue, puisque la carte est connue (B-7). **[INSPECTÉ SEULEMENT]**
- **R-6 — Canal temporel** : voir §6.
- **R-7 — Le client détient les données des scénarios.**
  - Le client détient la définition complète de ses scénarios, unités cachées comprises (`BattleScenarios.cs`, `HiddenUnits`). C'est le même schéma qu'en I1 et I2, pour les données de test A-10.4.
  - Il ne s'en sert que pour `BattleRules.Create`.
  - Le mandat §8 dit : « Le client ne doit jamais disposer des données cachées pour effectuer ses propres décisions de présentation ».
  - Aucune décision de présentation ne lit ces données. **[INSPECTÉ SEULEMENT]** Le sabotage C04 montre que la fumée détecterait un nom divulgué **[EXÉCUTÉ]**.
- **R-8 — Deux détections de la fumée passent par une exception.**
  - Les sabotages C05 et C07 sont détectés par une `InvalidOperationException` d'un utilitaire de la fumée (« Aucun point de l'écran ne vise la case (2,4) dans la vue courante »), et pas par un contrôle nommé.
  - La fumée s'arrête alors (247 et 243 `SMOKE OK`), avec le code 2.
  - La détection est réelle, mais les contrôles suivants ne s'exécutent pas.
- **R-9 — Le brief du coordinateur et M6-C13 ne disent pas la même chose sur les rencontres.**
  - Le brief du producteur (§4.2, pas accepté, point 3) écrit : « pour chaque unité non-Joueur U, U est rencontrée si… ».
  - M6-C13 (`docs/gameplay/GAMEPLAY-DECISIONS.md:1101`) ne parle que d'« **une unité cachée** ».
  - L'implémentation suit le texte normatif : elle ne cherche de rencontres que parmi les unités cachées avant le pas (`BattleWalk.cs`, filtre `!visibleBefore.Contains`).
  - Le sabotage S23 de l'auteur des tests montre que les tests figent ce choix.
  - Le désaccord n'affecte que la liste `Encountered` de la restitution : la visibilité est la même, puisque les unités visibles avant le pas sont déjà candidates au maintien.
  - Je le signale comme contradiction de rédaction, résolue dans le sens du texte normatif. **[INSPECTÉ SEULEMENT]**

## 5. Sabotages

Commandes lancées dans la copie jetable, chaque défaut seul, sur la suite complète. Le code est celui de `dotnet test` ou de la fumée ; « Détecté par » cite les tests en échec, ou les contrôles de fumée en échec, tronqués.

| Id | Défaut introduit | Commande | Résultat | Code | Durée | Détecté par |
|---|---|---|---|---|---|---|
| C01 | Relecture : unités rencontrées montrées au-delà de leur pas | build client + fumée headless | 281 SMOKE OK ; 3 contrôle(s) en échec ou exception | 1 | 19.8 s | SMOKE ÉCHEC : essai 3, relecture du pas 3 sur 4 : P2 en (3,4), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 12 TU et 94 d'énergie au bandeau ; un…<br>SMOKE ÉCHEC : essai 3, relecture du pas 4 sur 4 : P2 en (4,4), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 8 TU et 92 d'énergie au bandeau ; uni…<br>SMOKE ÉCHEC : essai 3, relecture : N2, corps caché, absente au pas 1, montrée au pas 2 (rencontre en translation, contact ; étiquette « N2 — Neutre morte, couchée Source … |
| C02 | Relecture : le clic qui la termine n'est pas consommé et atteint le moteur | build client + fumée headless | 277 SMOKE OK ; 7 contrôle(s) en échec ou exception | 1 | 20.8 s | SMOKE ÉCHEC : essai 2 : touche T pendant la relecture : la relecture se termine, l'état final s'affiche, le compte rendu du moteur entre alors au journal et au message ; …<br>SMOKE ÉCHEC : essai 2 : P1 → (2,1), demi-tour horaire puis pas W : P1 : Destination (2,1) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H1 n'est plus vis…<br>SMOKE ÉCHEC : essai 3 (variante) : clic sur le bouton Fin de tour pendant la relecture : la relecture se termine ; aucune fin de phase n'est envoyée au moteur (tour 1, se…<br>(+4 autres) |
| C03 | Relecture : compte rendu complet (événements des pas futurs) affiché dès le premier pas | build client + fumée headless | 267 SMOKE OK ; 17 contrôle(s) en échec ou exception | 1 | 20.4 s | SMOKE ÉCHEC : essai 1, relecture du pas 1 sur 5 : P1 en (2,1), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 56 TU et 98 d'énergie au bandeau ; un…<br>SMOKE ÉCHEC : essai 1, relecture du pas 2 sur 5 : P1 en (3,1), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 52 TU et 96 d'énergie au bandeau ; un…<br>SMOKE ÉCHEC : essai 1, relecture du pas 3 sur 5 : P1 en (3,1), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 52 TU et 96 d'énergie au bandeau ; un…<br>(+14 autres) |
| C04 | Panneau de débogage : ligne qui nomme les unités du scénario (unités cachées comprises) | build client + fumée headless | 271 SMOKE OK ; 13 contrôle(s) en échec ou exception | 1 | 19.6 s | SMOKE ÉCHEC : non-fuite au chargement : aucun texte de l'interface (message, indicateur, bandeau, bandeau d'événements, panneau et journal de débogage, légendes, infobull…<br>SMOKE ÉCHEC : non-fuite panneau de débogage ouvert : aucun texte de l'interface (message, indicateur, bandeau, bandeau d'événements, panneau et journal de débogage, légen…<br>SMOKE ÉCHEC : non-fuite après le survol et les clics sur l'emplacement de H1 : aucun texte de l'interface (message, indicateur, bandeau, bandeau d'événements, panneau et …<br>(+10 autres) |
| C05 | Survol et clic pendant la relecture sur la vue finale (unité révélée plus tard pointable avant son pas) | build client + fumée headless | 247 SMOKE OK ; 1 contrôle(s) en échec ou exception | 2 | 12.0 s | SMOKE EXCEPTION : System.InvalidOperationException: Aucun point de l'écran ne vise la case (2,4) dans la vue courante. |
| C06 | Étiquette de survol : source « blocage » affichée « contact » | build client + fumée headless | 283 SMOKE OK ; 1 contrôle(s) en échec ou exception | 1 | 20.0 s | SMOKE ÉCHEC : essai 1 : survol de H1 révélée : étiquette « H1 — Hostile consciente apte, debout Source : contact », dessinée comme une unité Hostile connue, source indiqu… |
| C07 | Relecture : marcheur montré à sa position finale dès le premier pas (vue finale) | build client + fumée headless | 243 SMOKE OK ; 5 contrôle(s) en échec ou exception | 2 | 11.8 s | SMOKE ÉCHEC : essai 1, relecture du pas 1 sur 5 : P1 en (2,1), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 56 TU et 98 d'énergie au bandeau ; un…<br>SMOKE ÉCHEC : essai 1, relecture du pas 2 sur 5 : P1 en (3,1), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 52 TU et 96 d'énergie au bandeau ; un…<br>SMOKE ÉCHEC : essai 3, relecture du pas 1 sur 4 : P2 en (1,4), face E (trace de la relecture jusqu'à cette case, s'il a déjà bougé), 20 TU et 98 d'énergie au bandeau ; un…<br>(+2 autres) |
| T0 | Témoin sain : commentaire ajouté | `dotnet test` (suite complète) | Passed! échecs 0, réussis 355 | 0 | 78.3 s | aucun échec : témoin sain, attendu |
| M01 | Pas refusé : motif réel communiqué au lieu du motif évalué sur la vue (fuite en cas (a)) | `dotnet test` (suite complète) | Failed! échecs 2, réussis 353 | 1 | 73.9 s | `BattleHiddenAcceptanceTests.Behaviours3_4_1QQF1_PA1_14_25_UnpayableStep_RevealsNoBlocker_AndTellsOnlyWhatThePlayerCanKnow`<br>`BattleHiddenDevelopmentTests.CommunicatedOutcome_IsAlwaysARefusal_HiddenCostCaseRevealsNothing_AcceptedStepsAreTheRealOnes` |
| M02 | Garde 1Q-QF1 décalée d'une unité (>= au lieu de >) : un pas payable au plus juste ne révèle rien | `dotnet test` (suite complète) | Failed! échecs 2, réussis 353 | 1 | 74.5 s | `BattleHiddenDevelopmentTests.CommunicatedOutcome_IsAlwaysARefusal_HiddenCostCaseRevealsNothing_AcceptedStepsAreTheRealOnes`<br>`BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M03 | Obstructions du révélateur effacées aussi par son pas refusé | `dotnet test` (suite complète) | Failed! échecs 2, réussis 353 | 1 | 141.3 s | `BattleHiddenAcceptanceTests.TJ26_T1K65_CT09_PA1_42_DiagonalStep_FrozenPassage_FirstBlockedBranchOnly_NoFallback`<br>`BattleHiddenDevelopmentTests.Trial6_DiagonalStepWithBothBranchesBlocked_OnlyTheFirstBlockedPortionReveals` |
| M04 | Maintien évalué aux positions d'avant le pas accepté | `dotnet test` (suite complète) | Failed! échecs 9, réussis 346 | 1 | 75.2 s | `BattleHiddenAcceptanceTests.Behaviour11_T1K80_DeclaredKnowledge_IsIndependentOfPerceptionSources_OtherSidesLearnNothing`<br>`BattleHiddenAcceptanceTests.Behaviour8_PA1_13_21_23_28_38_HiddenBodies_RevealedByContactOrOverlap_WithoutStoppingTheWalk`<br>`BattleHiddenAcceptanceTests.Behaviours7_9_10_T1K40_T1K41_PA1_20_27_32_SkirtedHiddenUnit_EncounteredInTranslation_ThenMaintained`<br>`BattleHiddenAcceptanceTests.Behaviours9_10_PA1_22_34_37_46_StaticContactOfASecondSoldier_MaintainsButNeverReveals`<br>`BattleHiddenAcceptanceTests.LOT1P_PA1_18_24_26_49_InitialInstantContactRevealsNothing_ProlongedContactAndFrontalArrivalAreEncounters`<br>`BattleHiddenAcceptanceTests.PA1_43_DiagonalStep_BodiesMetInTheFirstOrSecondBranch_AreRestitutedByPortion`<br>`BattleHiddenDevelopmentTests.Trial3_CorpseCrossed_EncounteredThenMaintained_DeclaredUnitKeepsItsDeclaration`<br>`BattleHiddenDevelopmentTests.Trials4And8_SkirtedUnitMaintainedBySecondSoldier_ContactAtStartRevealsNothing`<br>`BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M05 | Rencontre réduite au contact statique à l'arrivée (contacts transitoires ignorés) | `dotnet test` (suite complète) | Failed! échecs 5, réussis 350 | 1 | 76.9 s | `BattleHiddenAcceptanceTests.Behaviour8_PA1_13_21_23_28_38_HiddenBodies_RevealedByContactOrOverlap_WithoutStoppingTheWalk`<br>`BattleHiddenAcceptanceTests.CT08_O6_PA1_12_15_29_30_RotationContactAtTheCertifiedAngle_IsAnEncounter_ButNotInARefusedStep`<br>`BattleHiddenAcceptanceTests.LOT1P_PA1_18_24_26_49_InitialInstantContactRevealsNothing_ProlongedContactAndFrontalArrivalAreEncounters`<br>`BattleHiddenAcceptanceTests.PA1_43_DiagonalStep_BodiesMetInTheFirstOrSecondBranch_AreRestitutedByPortion`<br>`BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M06 | Pose finale de la rotation exclue des rencontres en rotation (portion mal attribuée) | `dotnet test` (suite complète) | Failed! échecs 1, réussis 354 | 1 | 75.9 s | `BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M07 | Obstruction créée aussi pour un bloqueur déjà visible | `dotnet test` (suite complète) | Passed! échecs 0, réussis 355 | 0 | 74.1 s | **aucun test (survit)** |
| M08 | Rencontre en translation limitée aux contacts nouveaux (contact prolongé depuis l'instant 0 ignoré) | `dotnet test` (suite complète) | Failed! échecs 2, réussis 353 | 1 | 76.8 s | `BattleHiddenAcceptanceTests.LOT1P_PA1_18_24_26_49_InitialInstantContactRevealsNothing_ProlongedContactAndFrontalArrivalAreEncounters`<br>`BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M09 | Maintien réservé aux unités du Joueur conscientes (contraire au choix littéral du coordinateur pour 1P-Q11) | `dotnet test` (suite complète) | Passed! échecs 0, réussis 355 | 0 | 77.9 s | **aucun test (survit)** |
| M10 | Rencontres limitées aux corps (unités conscientes cachées jamais rencontrées) | `dotnet test` (suite complète) | Failed! échecs 6, réussis 349 | 1 | 77.6 s | `BattleHiddenAcceptanceTests.Behaviours7_9_10_T1K40_T1K41_PA1_20_27_32_SkirtedHiddenUnit_EncounteredInTranslation_ThenMaintained`<br>`BattleHiddenAcceptanceTests.CT08_O6_PA1_12_15_29_30_RotationContactAtTheCertifiedAngle_IsAnEncounter_ButNotInARefusedStep`<br>`BattleHiddenAcceptanceTests.LOT1P_PA1_18_24_26_49_InitialInstantContactRevealsNothing_ProlongedContactAndFrontalArrivalAreEncounters`<br>`BattleHiddenDevelopmentTests.Trial5_FrontalContactOnlyOnArrival_IsAnEncounter`<br>`BattleHiddenDevelopmentTests.Trials4And8_SkirtedUnitMaintainedBySecondSoldier_ContactAtStartRevealsNothing`<br>`BattleHiddenOracleTests.O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles` |
| M12 | Candidats au maintien lus après la fin des obstructions du marcheur (unité révélée par A et touchée par A à l'arrivée perdue) | `dotnet test` (suite complète) | Passed! échecs 0, réussis 355 | 0 | 74.1 s | **aucun test (survit)** |
| M13 | Ordre communiqué (Order, Message) construit sur l'exécution réelle (fuite du motif réel) | `dotnet test` (suite complète) | Failed! échecs 5, réussis 350 | 1 | 75.3 s | `BattleHiddenAcceptanceTests.Behaviours3_4_1QQF1_PA1_14_25_UnpayableStep_RevealsNoBlocker_AndTellsOnlyWhatThePlayerCanKnow`<br>`BattleHiddenDevelopmentTests.CommunicatedOutcome_IsAlwaysARefusal_HiddenCostCaseRevealsNothing_AcceptedStepsAreTheRealOnes`<br>`BattleHiddenDevelopmentTests.HalfTurn_BothSensesSweepTheSameRegion_BlockedHalfTurnRevealsItsHiddenBlocker`<br>`BattleHiddenDevelopmentTests.Trial6_DiagonalStepWithBothBranchesBlocked_OnlyTheFirstBlockedPortionReveals`<br>`BattleHiddenDevelopmentTests.Trials1And2_GuardInCorridor_RevealedByBlocking_PersistsAcrossPhases_DisappearsOnFirstAcceptedStep` |
| M19 | Portion de translation bloquée par la carte ignorée (bloqueur d'une branche ultérieure révélé) | `dotnet test` (suite complète) | Failed! échecs 1, réussis 354 | 1 | 79.3 s | `BattleHiddenNonLeakTests.CT12_MonoUnitBattleWithoutHiddenUnit_KeepsMEC0003AndI2Behaviour` |
| M20 | Restitution : passage du pas tiré du résultat communiqué (vide pour un pas refusé) | `dotnet test` (suite complète) | Failed! échecs 3, réussis 352 | 1 | 75.5 s | `BattleHiddenAcceptanceTests.TJ26_T1K65_CT09_PA1_42_DiagonalStep_FrozenPassage_FirstBlockedBranchOnly_NoFallback`<br>`BattleHiddenDevelopmentTests.CommunicatedOutcome_IsAlwaysARefusal_HiddenCostCaseRevealsNothing_AcceptedStepsAreTheRealOnes`<br>`BattleHiddenDevelopmentTests.Trial6_DiagonalStepWithBothBranchesBlocked_OnlyTheFirstBlockedPortionReveals` |

**Bilan des sabotages.**

- 21 défauts ont été introduits, chacun seul : 7 dans le client et 14 dans la simulation. Ils diffèrent des S01 à S25 de l'auteur des tests :
  - le motif réel communiqué (M01) n'est pas la neutralisation de la garde (a) de S03 ;
  - la borne `>=` de 1Q-QF1 (M02) n'est pas l'énergie ignorée de S04 ;
  - le contact « nouveau seulement » (M08) est l'inverse de S05 ;
  - les rencontres limitées aux corps (M10) sont l'inverse de S16 ;
  - la portion de translation bloquée par la carte (M19) n'est pas la rotation de S02 ;
  - aucun sabotage client ne figure chez l'auteur des tests.
- Un témoin sain (T0, commentaire seul) donne 355 sur 355, code 0.
- **18 défauts sont détectés.**
  - Simulation : code 1, suite en échec.
  - Client : code 1 ou 2, fumée en échec.
- **3 défauts survivent** (M07, M09, M12), chacun sur un cas atteignable par l'API publique : voir m-2 à m-4.

**Détections minces**, chacune par un ou deux tests seulement : une modification de ces tests ôterait la protection.

- M06 (pose finale de rotation exclue) : seul `O3_O4_O6_…` (oracle).
- M19 (translation bloquée par la carte ignorée) : seul `CT12_…`.
- M02 (garde 1Q-QF1 `>=`) : seulement `CommunicatedOutcome_…` (développement) et l'oracle. Le test d'acceptation `Behaviours3_4_1QQF1_…` ne le voit pas : il ne contient pas de pas payable au plus juste.
- M01 (motif réel communiqué) : `Behaviours3_4_1QQF1_…` et `CommunicatedOutcome_…`.

C'est une remarque sur la robustesse de la suite : la couverture existe, mais elle est étroite.

**Côté client.** Les sept défauts sont détectés par la fumée.

- C05 et C07 le sont par une exception d'un utilitaire de la fumée, qui l'interrompt (R-8).
- C02 (clic non consommé) touche 7 contrôles.
- C03 (compte rendu complet pendant la relecture) en touche 17.
- C04 (noms des unités du scénario au panneau de débogage) en touche 13 : les contrôles de non-fuite par texte fonctionnent.

## 6. Durées et sonde temporelle

**Durées des nouveaux tests** (`dotnet test --no-build --filter FullyQualifiedName~BattleHidden`, verbosité normale, `hidden-durations.log`) :

- 26 tests réussis en 19 s, avec le parallélisme de xUnit.
- Les plus longs sont l'oracle `O3_O4_O6_…` (10 s), `HalfTurn_…` (5 s), `Timing_ZoneAndOrder_…` (3 s), `CT11_…` (2 s) et `CommunicatedOutcome_…` (2 s).
- Les autres prennent chacun moins d'une seconde.
- La suite complète passe de 329 tests à `HEAD` à 355 ; sa durée reste de l'ordre de 70 à 80 s dans le dépôt.
- **[EXÉCUTÉ ET RÉUSSI]**

**Sonde temporelle (M6-C16 : une durée de calcul peut-elle trahir une unité cachée ?).**

Le test temporaire a été ajouté dans la copie jetable seulement : `scripts/RelecteurTimingProbe.cs` et `scripts/RelecteurTimingProbeShort.cs`. Protocole :

- carte ouverte de 30 × 12 cases ;
- P1 marche 7 pas vers (8,1), en build Debug ;
- médiane de 200 échantillons, après 20 exécutions de chauffe ;
- la version courte prend 50 échantillons après 10 de chauffe.

| Cas | Ordre, médiane (200 éch.) | Ordre, médiane (50 éch.) | À `HEAD` (50 éch.) |
|---|---|---|---|
| P1 seul | 575,6 ms (min 540, p90 614) | 584,2 ms | 591,4 ms |
| + 20 unités Hostiles **cachées**, loin (rangée 10) | 604,2 ms (min 568, p90 659) | 595,0 ms | impossible (garde d'I2) |
| + 20 unités Hostiles **cachées**, proches sans contact (rangée 3) | 604,2 ms (min 561, p90 668) | 606,5 ms | impossible (garde d'I2) |
| + les mêmes 20, **déclarées** (rangée 3) | 517,7 ms (min 500, p90 574) | 522,3 ms | 538,9 ms |

Journaux : `probe-test.log`, `probe-current-short.log` et `probe-head.log`, tous de code 0 **[EXÉCUTÉ ET RÉUSSI]**.

- **R-6, canal temporel.** Vingt unités cachées ajoutent environ 30 ms (≈ 5 %) à un ordre de 7 pas.
  - L'écart vient de la recherche des rencontres, qui balaie toutes les unités cachées à chaque pas accepté, sans préfiltre, comme l'exige le §9 pour les contacts.
  - Il ne dépend **pas** de la distance : loin et proche donnent la même médiane. Il ne porte donc aucune information de position.
  - Il est inférieur à la dispersion d'une seule mesure (p90 − min ≈ 70 à 100 ms).
  - L'interface n'affiche aucune durée, hors la ligne `SMOKE INFO` de la fumée.
  - J'en conclus qu'il n'y a pas de fuite exploitable dans ces conditions. Je n'ai pas mesuré avec beaucoup plus d'unités cachées. **[EXÉCUTÉ]** pour les mesures, **[NON VÉRIFIÉ]** au-delà de 20 unités.
- **Performance utile au joueur.** Un ordre ou une zone coûte de l'ordre de 0,5 à 0,6 s sur cette carte en Debug, **déjà à `HEAD`** (591 ms) : ce n'est pas une régression du LOT-1S.
  - Dans le scénario de la touche 9, le test de développement mesure une zone à 240 ms et l'ordre de P4 à 233 ms (`probe-test.log`).
  - La fumée relève 665 ms pour un clic traité par l'interface et 330 ms pour l'ordre seul.
  - Je le signale à titre d'information : c'est hors du périmètre de la relecture.

## 7. Limites de cette relecture

- Je n'ai pas exécuté de vérification graphique manuelle : je n'ai examiné ni les captures ni le rendu à l'écran. Pour le rendu, je m'en tiens à la fumée headless. **[NON VÉRIFIÉ]**
- Le rapport final du coordinateur et ses captures sont hors de mon diff. **[NON VÉRIFIÉ]**
- J'ai mené les raisonnements géométriques (symétrie du demi-tour, inclusion vue ⊆ réel) sur le code, sans preuve formelle. **[INSPECTÉ SEULEMENT]**
- Mes sabotages ne couvrent pas tout l'espace des défauts. Une survie signale un trou de test, et une détection ne prouve pas la correction.

## 8. Traces

Dossier : `/tmp/claude-0/-home-user/7361641c-6eb6-5649-a764-279757212cf3/scratchpad/lot1s/relecture/`

| Fichier | Contenu |
|---|---|
| `repo-build.log`, `repo-test.log`, `repo-format.log`, `repo-hooks.log` | contrôles du dépôt |
| `head-test.log` | 329 tests à `HEAD` |
| `base-client-build.log`, `base-smoke.log`, `base-224.txt` | fumée à `HEAD` |
| `wt-temoin-*.log`, `new-first-224.txt` | témoin sain |
| `sabotages-results.jsonl`, `sabotages-run.log`, `logs/<Id>.log` | sabotages |
| `tableau-sabotages.md` | tableau généré du §5 |
| `scripts/sabotages.py`, `scripts/table.py`, `scripts/probe_sabotages.py` | scripts des sabotages et du tableau |
| `scripts/RelecteurTimingProbe.cs`, `scripts/RelecteurTimingProbeShort.cs`, `scripts/RelecteurReachabilityProbe.cs` | sondes, utilisées dans les copies jetables seulement |
| `probe-test.log`, `probe-current-short.log`, `probe-head.log` | sonde temporelle (et atteignabilité sur l'arbre relu, dans `probe-test.log`) |
| `probe-M07.log`, `probe-M09.log`, `probe-M12.log` | atteignabilité sous chaque sabotage survivant |
| `hidden-durations.log` | durées par test des nouveaux fichiers |

## Annexe — Relecture ciblée des corrections

**Demande** du coordinateur, après la relecture ci-dessus : contrôler les corrections de M-1, m-1 à m-4 et R-3, la frontière M02, les nouveaux documents et le brouillon de rapport, puis réexécuter les contrôles du dépôt. Les règles restent les mêmes : je n'ai rien écrit dans le dépôt, et j'ai utilisé une copie jetable (`git worktree add`, supprimée à la fin). Je ne m'accorde pas la validation finale.

**État relu.**
- Arbre de travail du dépôt sur la branche `claude/lot-1s-i3-unites-cachees-perception-physique`, `HEAD` = `9226cf8`, modifications non commitées.
- Depuis ma relecture, 6 fichiers de code ou de test ont changé (`diff -rq` contre ma copie `pristine/`) :
  - `BattleWalkTests.cs` et `BattleHiddenAcceptanceTests.cs` ;
  - `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs` et le `README.md` du client.
- `src/Bastion.Simulation/` est inchangé : le code de production de la simulation est celui que j'ai relu **[EXÉCUTÉ ET RÉUSSI]**.
- S'y ajoutent les documents : la transcription de l'autorisation de nuit, sa ligne d'index, le brouillon de rapport et les 21 captures.
- `src/` et `tests/` du dépôt sont restés identiques à ma copie de référence `pristine2/` pendant toute la campagne (`diff -rq` avant et après) **[EXÉCUTÉ ET RÉUSSI]**.
- Le brouillon de rapport a été mis à jour par le coordinateur **pendant** cette relecture. Le §A.4 porte sur sa version lue à la fin, vers 22:30 UTC.

### A.1 Statut des constats initiaux

| Constat | Statut | Preuve principale |
|---|---|---|
| M-1 (majeur) | **levé** | inspection de l'aide ; sabotages S1 et S2 détectés par `Behaviour8` (§A.2) |
| m-1 | **levé** | README:257 et `BattleScene.cs:62-65` corrigés ; autres attributions corrigées (une remarque résiduelle, R-11) |
| m-2 (M09) | **levé** | A14 ; M09 détecté (code 1) |
| m-3 (M12) | **levé** | A13 (2) et A14 ; M12 détecté (code 1) |
| m-4 (M07) | **levé** | A13 (1) ; M07 détecté (code 1) |
| R-3 (remarque) | **levé** | fumée : 5 contrôles ; R-3 réintroduit détecté (code 1), et une variante aussi |
| Frontière M02 (trou signalé au §5) | **comblé** | A15 ; M02 détecté, aussi quand la garde de contradiction du moteur est neutralisée (M02b) |
| R-1 (commentaires périmés, `AssertUnchanged` sans appel) | non levé, par choix déclaré | brouillon §11 ; sans effet sur les tests |
| R-4 (lecture littérale de M6-C12 (b)) | figé par A13 (1), signalé au propriétaire | brouillon §12, point 2 |

**M-1 — `AssertUnchangedButRevealed`** (`BattleWalkTests.cs:514-535`). Le diff depuis ma relecture ne touche que le corps de cette fonction locale, lignes 518-534 : aucune autre ligne d'un test existant n'a changé. `BattleMovementDevelopmentTests.cs` est identique **[EXÉCUTÉ ET RÉUSSI]**.

Tout ce que comparait l'ancien `AssertUnchanged` est rétabli. Celui-ci comparait `Observe(before) == Observe(after)` et `Units`.
- `Units` réels : égalité.
- Membres publics de `BattleState` relevés par `Observe` : `Turn`, `ActiveSide`, `Status`, `Map`, `Relations`. Ce sont tous ses membres publics actuels (`BattleState.cs:120-174`).
- `ViewOf(Player)` : `Observer` et `Map` comparés ; `Units` comparées par `Observe`, H excepté.
- Seule la comparaison de vue change, comme le veut l'arbitrage n° 2 : la vue est la vue précédente plus H, de source `[Obstruction]` seule.
- La description publique de H est comparée champ par champ à l'unité réelle : `Id`, `Side`, `Condition`, `Posture`, `Position`, `Orientation`, et les trois dimensions. `Resources` doit être nul.
- Avec `Bases`, les 11 champs de `KnownUnit` sont couverts.

**[INSPECTÉ SEULEMENT]** pour la complétude ; la détection est au §A.2 **[EXÉCUTÉ ET RÉUSSI]**. Remarque R-10 ci-dessous.

**m-1.**
- **README:257.** Il écrit désormais : « Le mandat ne fixe aucune durée […] (§6). L'ordre de grandeur, 0,2 à 0,3 s par pas, est une décision technique du coordinateur (brief du producteur du client) ».
- **Sources vérifiées.**
  - Mandat, ligne 123, dans le §6 : « Ne pas inventer une durée de visibilité supplémentaire. »
  - `BRIEF-PRODUCTEUR-CLIENT.md:37` : « de l'ordre de 0,2 à 0,3 s par pas, à justifier ».
  - `kowlting/main.lua:887` : `local DUREE_TRANSITION_ORIENTATION = 0.20`.
  - **[EXÉCUTÉ ET RÉUSSI]** (`grep`).
- **Commentaire de `ReplayStepSeconds`** : même correction ; « validée » est retiré.
- **Trois autres attributions** :
  - « livrable 4 du LOT-1P, §4 » devient `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md`, §4. Le fichier et sa section existent.
  - « copie à l'identique » devient « identiques à l'exception des libellés de relations », dans le README et dans `BattleScenarios.cs`.
  - **[INSPECTÉ SEULEMENT]**

**m-2, m-3, m-4 : les trois nouveaux tests** (`BattleHiddenAcceptanceTests.cs:538-652`). Ils reprennent mes configurations de sonde, ce qui était permis, et chaque partie est adossée aux oracles exacts. Je les ai relus :

- **A13 (1)**, sur le bloqueur déjà visible.
  - Contact au seul instant 1 au pas 1 (O3), chevauchement au pas 2.
  - Le pas 2 est refusé sans `RevealedByObstruction`, sans « par blocage », et la vue reste `H[Contact]`.
- **A13 (2)**, sur le maintien par le révélateur après la fin de son obstruction.
  - Contact au départ (O2) et témoin de chevauchement de la rotation (O5).
  - Glissement au contact de t ≤ 0 à t = 1, sans chevauchement (O3).
  - À l'arrivée, ni rencontre ni disparition, et la vue est `H[Contact]`.
- **A14**, sur 1P-Q11 littéral.
  - Q est inapte et à genoux, inconsciente ou morte. Elle touche H (O2), et P1 est séparé à la fin.
  - Le résumé XML dit bien que le test fige un choix du coordinateur et ne vaut pas décision.
- **A15**, sur l'égalité de 1Q-QF1.
  - Le jumeau sans Guetteur prouve que le pas vide exactement les TU, l'énergie ou les deux.
  - Avec le Guetteur, le refus vient de `VolumeCollision`, le Guetteur est révélé et les ressources sont intactes.
- **[INSPECTÉ SEULEMENT]** pour la lecture ; les détections sont au §A.2.

**Détection de M02 par l'exception du moteur : je la juge acceptable.**
- Sous M02, A15 échoue par l'`InvalidOperationException` « Pas E refusé (VolumeCollision) mais admis sur la vue du Joueur : contradiction. » (`BattleWalk.cs:328`), levée avant ses assertions.
- J'ai neutralisé cette garde en plus de M02 (M02b : repli silencieux sur le pas réel). A15 échoue alors **par sa propre assertion** (ligne 648 : « 4 TU, 100 d'énergie : bloqueurs révélés [] »), et l'oracle aussi.
- La détection ne dépend donc pas de l'exception. Seul le message d'échec, sous M02, est celui du moteur et non celui du test : le diagnostic est moins direct, sans perte de détection **[EXÉCUTÉ ET RÉUSSI]**.

**R-3.**
- `ExecutedPathText()` (`BattleScene.cs:920-928`) ne liste, pendant la relecture, que `replay.ReplayedSteps` (`_result.Steps.Take(Index + 1)`), suivi de « (relecture en cours) ».
- Hors relecture, la valeur finale est inchangée, sauf un ordre aux pas tous refusés : « aucun » au lieu d'une chaîne vide (R-12).
- Pendant la relecture, le reste du panneau lit l'annonce, les unités du pas ou des textes statiques. Tour, phase et statut sont lus dans l'état final, mais un ordre de marche ne les change pas **[INSPECTÉ SEULEMENT]**.
- La capture `bataille-127-i3-essai1-pas-3-blocage.png` montre le panneau ouvert au pas 3 avec « Chemin exécuté : E → E (relecture en cours) », 52 / 60 TU et (3,1) **[INSPECTÉ SEULEMENT]**.

### A.2 Sabotages réintroduits (copie jetable, suite complète)

**Méthode.**
- Copie par `git worktree add --detach …/relecture/worktree HEAD`, arbre de travail recopié par `tar` sans `.git`, `bin`, `obj` ni `.godot`. `diff -rq` : identique au dépôt.
- Nouvelle copie de référence `pristine2/`, prise sur l'arbre corrigé.
- Mêmes remplacements exacts que `scripts/sabotages.py`, plus R3a, R3b, M02b, S1, S2 et un témoin client (`scripts/sabotages2.py`).
- Chaque défaut est appliqué seul, puis vient `dotnet test` (suite complète) ou la compilation du client suivie de la fumée headless, puis la restauration.
- Résultats : `annexe/sabotages-results.jsonl` ; journaux : `annexe/logs/<Id>.log`.

| Id | Défaut | Code | Résultat | Détecté par |
|---|---|---|---|---|
| T0 | témoin sain (commentaire) | **0** | 358 réussis sur 358 | — |
| M07 | obstruction aussi pour un bloqueur déjà visible | **1** | 1 échec | A13 : `CheckRestitution` (`BattleHiddenAcceptanceKit.cs:203`, « unité révélée déjà visible ») |
| M09 | maintien réservé aux unités conscientes | **1** | 1 échec | A14 (`Assert.Empty(Disappeared)`, ligne 622) |
| M12 | candidats au maintien lus après la fin des obstructions du marcheur | **1** | 2 échecs | A13 (ligne 588, `Disappeared` = [H]) ; A14 |
| M02 | garde 1Q-QF1 en `>=` | **1** | 3 échecs | A15 (exception du moteur) ; `CommunicatedOutcome_…` (développement) ; oracle |
| M02b | M02, plus garde de contradiction neutralisée | **1** | 2 échecs | A15 par son assertion (ligne 648) ; oracle |
| S1 | un pas refusé change le tour (reprise du S1 du producteur) | **1** | 3 échecs | `Behaviour8` (aide, ligne 518 : `Expected (1, …)` / `Actual (2, …)`) ; A1 ; `Trials1And2` |
| S2 | unité de source Obstruction décrite avec un cap tourné (reprise du S2 du producteur) | **1** | 2 échecs | `Behaviour8` (aide, ligne 531 : `N` / `NE`) ; A13 |
| TC | témoin sain client (commentaire) | **0** | 289 `SMOKE OK`, `RÉUSSITE` ; sortie identique à celle du dépôt | — |
| R3a | R-3 réintroduit : branche « relecture » de `ExecutedPathText()` retirée | **1** | 287 `SMOKE OK`, `ÉCHEC (2 contrôle(s))` | contrôles « relecture du pas 1 » et « du pas 3 » |
| R3b | variante : `ReplayedSteps` = tous les pas du résultat | **1** | 288 `SMOKE OK`, `ÉCHEC (1 contrôle(s))` | contrôle « relecture du pas 1 » |

Toutes les compilations ont réussi. Durées : 76 à 153 s par sabotage de simulation, environ 19 s par fumée. **[EXÉCUTÉ ET RÉUSSI]**

Bilan :
- les quatre sabotages qui survivaient (M07, M09, M12) ou n'étaient vus que hors acceptation (M02) sont désormais détectés par les nouveaux tests ;
- R-3 réintroduit est détecté par la fumée, qui va à son terme : pas d'arrêt sur exception, contrairement à R-8 ;
- les sabotages S1 et S2 du producteur, que l'ancienne aide laissait passer selon son rapport, sont détectés par la nouvelle. Je n'ai pas rejoué l'ancienne aide **[NON VÉRIFIÉ]**.

Après la campagne :
- `diff -rq` montre la copie restaurée identique au dépôt, hors documents modifiés entre-temps par le coordinateur ;
- `git worktree remove --force` : code 0 ;
- `git worktree list` ne montre plus ma copie. Les autres copies listées sont celles du coordinateur.

### A.3 Fumée : 224 lignes d'origine

**Comparaisons.**
- Les 224 premières lignes `SMOKE OK` de la fumée du dépôt sont identiques à `base-224.txt`, en texte et en ordre (`diff` vide).
- `base-224.txt` est lui-même identique aux lignes `SMOKE OK` de la fumée à `HEAD` (`base-smoke.log`).
- Les 284 lignes de ma relecture initiale sont toutes présentes, inchangées et dans le même ordre. Les 5 nouvelles sont insérées dans l'essai 1 et l'essai 2 de `HiddenAsync`, et le diff de `BattleSmokeTest.cs` ne touche que cette partie (lignes ≥ 1183).
- **[EXÉCUTÉ ET RÉUSSI]**

**Les 5 contrôles ajoutés.**
- Au pas 1, ils vérifient l'annonce, « E (relecture en cours) », 56 TU et (2,1). Ni « H1 », ni « Pas 3 », ni « refusé », ni « E → E », ni le compte rendu n'apparaissent dans le panneau ou son journal.
- Au pas 3 : « E → E (relecture en cours) ».
- À la fin naturelle : valeurs finales.
- Fermeture et Origine : vue recadrée à moins de 0,5 px.
- Fin forcée (essai 2) : « W ».
- La vue est décalée par la flèche droite, au plus 8 fois, pour viser (6,1) hors du panneau. Deux décalages ont suffi ici.

### A.4 Nouveaux documents et brouillon du rapport du coordinateur

**Transcription de l'autorisation de nuit.**
- `sha256sum` donne `9585d0d4…9b32`, égal à l'index (`docs/mandates/README.md`) **[EXÉCUTÉ ET RÉUSSI]**.
- Son contenu est **identique, octet pour octet, au message de l'utilisateur du journal de session daté 2026-12-05T22:08:53.635Z**, plus un saut de ligne final. Comparaison par script sur le journal **[EXÉCUTÉ ET RÉUSSI]**.
- Le résumé de la ligne d'index est fidèle aux trois priorités, à l'autonomie et aux interdictions **[INSPECTÉ SEULEMENT]**.
- L'empreinte du mandat LOT-1S (`23836355…d167`) est inchangée **[EXÉCUTÉ ET RÉUSSI]**.

**Brouillon `docs/reviews/LOT-1S-I3-UNITES-CACHEES.md`**, dans sa version d'environ 22:30 UTC, mise à jour pendant ma relecture.

*Affirmations vérifiées exactes :*

| Affirmation | Preuve | État |
|---|---|---|
| 358 tests, 9 de développement, 20 d'acceptation (15 + 4 + 1) | sortie de `dotnet test` ; comptage des `[Fact]` | **[EXÉCUTÉ ET RÉUSSI]** |
| 289 `SMOKE OK`, dont 65 nouveaux | §A.3 | **[EXÉCUTÉ ET RÉUSSI]** |
| balayage de 904 ordres | sortie du test : « 904 ordres, dont 87 interrompus ; 93 révélations » | **[EXÉCUTÉ ET RÉUSSI]** |
| symétrie du demi-tour : 3 456 comparaisons | 3 × 8 × 3 × 2 × 24, d'après les boucles du test | **[INSPECTÉ SEULEMENT]** |
| énumération complète : 13 456 ordres, 0 écart, 38 s, et ses sous-totaux 76, 32, 8, 1 453 et 2 019 | `oracle-full-final.log` : 1 728 configurations, dont 46 écartées, soit (1 728 − 46) × 8 = 13 456 ; sous-totaux par catégorie ; test réussi en 38,1 s. Que la copie `oracle-full-copy` était identique à l'arbre livré n'est pas vérifié | **[INSPECTÉ SEULEMENT]** |
| « huit essais du livrable 4 §4 du LOT-1P » | `04-DECOUPAGE-I1-I3.md` §4, « Scénarios de validation manuelle » 1 à 8 | **[INSPECTÉ SEULEMENT]** |
| captures : les 21 noms du tableau du §7.4 sont exactement les 21 images du dépôt | comparaison des listes | **[EXÉCUTÉ ET RÉUSSI]** |
| les captures existent dans `captures-v2/` (231), dont la passe a commencé à 22:06:47, après la dernière modification du client (22:06:02) | horodatages | **[EXÉCUTÉ ET RÉUSSI]** |
| capture 127 conforme à sa légende | image | **[INSPECTÉ SEULEMENT]** |
| §6.1, légende A13 à A15, §6.4 seconde campagne, §11 (A14), §4.2 à §4.4 | tests et sorties ci-dessus | **[INSPECTÉ SEULEMENT]** |
| §2.5 : le hook ne voit pas une écriture faite par Python | `test-hooks.sh`, ligne « OK [autorise] LIMITE écriture via python non détectée » | **[EXÉCUTÉ ET RÉUSSI]** |
| §12 points 1 et 3 | A14 ; A12 (`[Declared, Contact]`) | **[INSPECTÉ SEULEMENT]** |
| §12 point 2, première phrase | testée par A13 (1) dans le cas d'un maintien par le marcheur lui-même | **[INSPECTÉ SEULEMENT]** |
| §12 point 2, seconde phrase (« elle disparaît, même si elle bloque toujours ce marcheur ») | conséquence exacte du code (`BattleWalk.cs:258` et maintien), sans test dédié | **[INSPECTÉ SEULEMENT]** |

*Affirmations périmées ou non étayées* : voir N-2.

### A.5 Nouveaux constats

**Bloquants** : aucun.

**Majeurs.**

**N-1 — Gouvernance : une écriture dans `docs/mandates/` a contourné la confirmation du harnais (auto-déclaré par le coordinateur, brouillon §2.5).**
- **Faits.**
  - La transcription de l'autorisation de nuit et sa ligne d'index ont été écrites par un script Python.
  - Le journal du coordinateur (2026-12-05T22:09:27Z) montre `python3 - <<'EOF'` qui ouvre `docs/mandates/README.md` en écriture.
  - Le hook `pre-tool-use.sh` exige l'accord du propriétaire pour `docs/(…|mandates)/`, mais ne repère une écriture shell que par ses indices `>`, `tee`, `sed -i`, `mv`, `cp`, `rm` ou `truncate`. La demande n'a donc pas eu lieu.
- **Texte en jeu.**
  - CLAUDE.md §8 : « Ne pas modifier, neutraliser ni contourner le harnais ».
  - L'autorisation de nuit elle-même : « sans contourner le harnais » et « Aucune modification du harnais ou des protections ».
- **Portée.**
  - Le contenu n'est pas affecté. J'ai vérifié l'identité de la transcription avec le message du journal et l'empreinte de l'index (§A.4) **[EXÉCUTÉ ET RÉUSSI]**.
  - L'écart est déclaré honnêtement, et je ne le juge pas intentionnel. Mais il porte sur une règle permanente, qu'aucun agent ne peut lever.
- **Ce qui manque.** Le brouillon le consigne au §2.5, mais pas au §12, « Points signalés au propriétaire ».
- **Recommandation.** Le reporter au §12 pour une acceptation explicite du propriétaire. Aucune action technique n'est requise.
- **Ce que je n'ai pas pu vérifier entièrement.** Le brouillon affirme : « Les écritures protégées suivantes ont été faites par des moyens que le hook voit. »
  - Une recherche par motifs dans le journal du coordinateur, de 21:30 à 22:31 UTC, n'a trouvé aucune autre écriture protégée invisible au hook.
  - Ses autres écritures shell dans des chemins protégés (`cp` et `mv` dans `docs/mandates/` de sa copie `claude-md-wt`) sont visibles du hook. `sed -i` sur `docs/reviews/` vise un chemin non protégé.
  - La recherche n'est pas exhaustive : **[INSPECTÉ SEULEMENT]**.

**Mineurs.**

**N-2 — Brouillon du rapport du coordinateur : affirmations périmées après les corrections, ou non encore étayées.** C'est un brouillon (§9 « à compléter »), mais il ne doit pas être publié en l'état.

| Ligne | Affirmation | Constat |
|---|---|---|
| 96-101 | description de `AssertUnchangedButRevealed` : « unités réelles égales ; vue identique pour les autres unités ; H … de source Obstruction » | **périmée** : il manque tour, camp actif, statut, carte, relations, observateur et carte de la vue, et la comparaison de la description de H à l'unité réelle, sans ressources (§A.1) |
| 103 | « empreintes SHA-256 de 71 fichiers … revérifiées après les deux autres agents : aucune différence » | **périmée** : `sha256sum -c` sur les 71 empreintes donne aujourd'hui **code 1**, avec un écart sur `BattleWalkTests.cs`, attendu puisqu'il vient de la correction M-1 **[EXÉCUTÉ]**. « Aucun autre test existant n'a changé » reste exact |
| 504 | « `sha256sum -c` des 71 empreintes : code 0 » | **périmée**, même raison |
| 391 | durée de la suite : « 76,1 s … pour 355 tests » | **périmée** : j'ai mesuré 72,2 s pour 358 tests (« Duration 1 m 9 s ») |
| 490, 497, 498 | §8.2 : 355 tests, 284 `SMOKE OK`, 226 captures | **périmées** : le tableau est à refaire sur l'état livré, et les captures sont désormais au nombre de 231 |
| 352 | oracle dans la suite : « environ 1 976 ordres » | **compte incohérent** : 247 configurations × 8 = 1 976, dont 6 écartées à la création, soit 48 ordres non exécutés ; 1 928 ordres exécutés. L'énumération complète (13 456) exclut, elle, les écartées **[EXÉCUTÉ]** (sortie du test) |
| 9, 218, 586 | `docs/reviews/LOT-1S-I3-UNITES-CACHEES-RELECTURE.md` | **non étayée** : le fichier n'existe pas encore dans le dépôt |
| 508 | §9 | « (À compléter après la relecture.) » |

**Remarques.**
- **R-10 — Aide de `Behaviour8` : énumération explicite.**
  - L'ancien relevé `Observe(before) == Observe(after)` couvrait automatiquement tout membre public ajouté plus tard à `BattleState`. La nouvelle aide nomme `Turn`, `ActiveSide`, `Status`, `Map` et `Relations`, et compare H champ par champ.
  - Un membre public ajouté à `BattleState` ou à `KnownUnit` ne serait pas comparé en (b) et (c).
  - Les sous-relevés `Observe(Map)`, `Observe(Relations)` et `Observe(Units)` restent réflexifs.
  - Aucun effet aujourd'hui **[INSPECTÉ SEULEMENT]**.
- **R-11 — Référence hors dépôt.**
  - Le README du client (ligne 325) et `BattleSmokeTest.cs:1066` renvoient aux « huit essais du rapport du producteur de la simulation (§5.2) ».
  - L'attribution est exacte : ce §5.2 énumère bien les essais et leurs messages. Mais ce rapport est hors dépôt et sera perdu (brouillon §14).
  - La référence durable est `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md` §4, avec le rapport de fin de lot.
- **R-12 — « aucun » hors relecture.**
  - Pour un ordre dont tous les pas exécutés sont refusés, « Chemin exécuté » affiche désormais « aucun » au lieu d'une chaîne vide.
  - C'est sans effet sur les 224 contrôles d'origine. Le changement est voulu et annoncé par le producteur, mais aucun contrôle ne le couvre **[INSPECTÉ SEULEMENT]**.

### A.6 Contrôles du dépôt (réexécutés)

Commandes lancées depuis `/home/user/bastion` (`scripts/repo-controls.sh`), journaux dans `annexe/repo-*.log`.

| # | Commande | Sortie utile | Code | Durée |
|---|---|---|---|---|
| 1 | `dotnet build` | 0 Warning(s), 0 Error(s) | 0 | 1,4 s |
| 2 | `dotnet test` | Passed! Failed: 0, Passed: 358, Total: 358 (Duration 1 m 9 s) | 0 | 72,2 s |
| 3 | `dotnet format --verify-no-changes` | sortie vide | 0 | 12,1 s |
| 4 | `bash scripts/harness/test-hooks.sh` | `== 75 tests, 0 échec(s) ==` | 0 | 1,3 s |
| 5 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` | 0 Warning(s), 0 Error(s) | 0 | 1,3 s |
| 6 | `timeout 300 "$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test` | 289 `SMOKE OK`, 1 `SMOKE INFO`, `SMOKE : RÉUSSITE` ; aucune ligne ÉCHEC, EXCEPTION, ERROR ou WARNING ; 224 premières lignes identiques à la base | 0 | 19,6 s |
| 7 | `dotnet test --no-build --filter` sur les tests de développement et d'oracle, en verbosité détaillée | 10 réussis ; « 904 ordres » ; oracle de la suite : 247 configurations, 14,3 s | 0 | 28,5 s |

- **Mesures relevées** : zone de P1, 844 ms ; ordre P4 → (9,3), 259 ms. La fumée relève 253 ms au moteur, 455 ms pour le clic et 1 032 ms de relecture.
- Les mesures 1 à 7 ont été prises pendant que mes sabotages et les travaux du coordinateur tournaient en parallèle : les durées sont bruitées, sans seuil.
- **[EXÉCUTÉ ET RÉUSSI]** pour les codes de sortie et les comptes.

### A.7 Limites de cette relecture ciblée

- **Captures** : je n'ai pas rejoué la passe Xvfb des captures. J'ai examiné deux images (124 de la première passe et 127 de la seconde). **[INSPECTÉ SEULEMENT]**
- **Comptes de l'énumération complète** : ils sont tirés du journal du coordinateur. Je ne l'ai pas relancée. **[INSPECTÉ SEULEMENT]**
- **Ancienne aide de `Behaviour8`** : je n'ai pas rejoué S1 et S2 contre elle. Le rapport du producteur affirme qu'elle les laissait passer. **[NON VÉRIFIÉ]**
- **Activité hors périmètre** : le journal du coordinateur montre une activité distincte, hors du LOT-1S : une copie `claude-md-wt` et une directive « Réorganisation du développement ». Je ne l'ai pas relue. **[NON VÉRIFIÉ]**

### A.8 Avis

- **Constats levés** : les corrections lèvent M-1, m-1, m-2, m-3, m-4 et R-3. M02 est désormais vu par un test d'acceptation dont la détection ne dépend pas de l'exception du moteur.
- **Preuves** : les quatre sabotages survivants, R-3 et les deux sabotages de M-1 sont détectés (code 1), et les témoins sont verts.
- **Contrôles du dépôt** : tous verts, et les 224 contrôles d'origine de la fumée sont inchangés.
- **Production** : le code de production de la simulation n'a pas changé depuis ma relecture.

**Avis favorable** sur le code et les tests corrigés, sous deux réserves :
- **N-1** est à porter au §12 pour une décision explicite du propriétaire ;
- **N-2** : le brouillon de rapport est à mettre à jour avant publication.

Ce n'est pas une validation : la validation finale reste au propriétaire.

**Traces de l'annexe** (`relecture/`) :
- `annexe/repo-*.log` et `annexe/repo-controls-run.log` : contrôles du dépôt ;
- `annexe/smoke-289.txt` et `annexe/smoke-284-initial.txt` : comparaison de la fumée ;
- `annexe/sabotages2-run.log`, `annexe/sabotages2b-run.log`, `annexe/sabotages-results.jsonl` et `annexe/logs/` : sabotages ;
- `annexe/dev-tests-detailed.log` : 904 ordres et oracle de la suite ;
- `annexe/brouillon-v1.md` : version du brouillon avant sa mise à jour en cours de relecture ;
- `scripts/sabotages2.py` et `scripts/repo-controls.sh` : scripts ;
- `pristine2/` : référence de l'arbre corrigé.
