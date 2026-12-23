# LOT-1W-TECH-01 — Tables de combat immuables

**Date :** 23 décembre 2026. **Base :** `main` `7ecf541` (T1b intégrée). **Branche :** `claude/project-thread-ofrj8y`. **Mandat :** « Mandat de clôture T1b-R1 et LOT-1W-TECH-01 », message du propriétaire du 23 décembre 2026 à 20:46:49 UTC, points 3 à 5. Son archivage relève de la branche documentaire du point 2.

## Résumé

- **Risque confirmé.** `CombatTables` gardait les listes fournies par l'appelant. Modifier l'une d'elles après la création changeait les probabilités d'une bataille en cours.
- **Correction.** `BaseAccuracy` et `DistanceLossHalfPoints` sont copiées dans une `ValueList`, à la construction comme par `with`, sur le modèle de `WeaponMode.DistanceProfile`.
- **Jeu inchangé.** Aucune valeur, règle ni comportement modifié. Le jeu n'utilise que `CombatTables.Experimental`, déjà immuable : le défaut ne pouvait pas s'y produire.

## Reproduction

Tireur de Dextérité 3 et de Perception 3, cible debout à découvert à 14 cases. L'entrée n° 3 d'une table fournie est remplacée par 20 après la création de la bataille.

| Table modifiée | Tir | Avant | Après, sans correction | Après, avec correction |
|---|---|---|---|---|
| précision de base (60 → 20) | instantané | 48 % | 8 % | 48 % |
| précision de base (60 → 20) | visé | 63 % | 23 % | 63 % |
| perte à distance (6 → 20) | instantané | 48 % | 20 % | 48 % |
| perte à distance (6 → 20) | visé | 63 % | 35 % | 63 % |

## Fichiers

- `src/Bastion.Simulation/Battle/Combat/CombatData.cs` : `CombatTables` seulement.
- `tests/Bastion.Simulation.Tests/Battle/CombatTablesImmutabilityTests.cs` : 9 cas nouveaux. Sans la correction, 7 échouent ; les 2 autres vérifient qu'une liste nulle reste refusée à la création de la bataille.
- Ce rapport.

## Vérifications

Exécutées localement sous Linux ; la CI est donnée dans la PR.

| Commande | Sortie | Code |
|---|---|---|
| `dotnet build -c Release` | 0 avertissement, 0 erreur | 0 |
| `dotnet test --no-build -c Release` | 1 359 réussis, 0 échec (1 350 avant le lot) | 0 |
| `dotnet format --verify-no-changes` (solution et client) | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |
| `dotnet build` du client | 0 avertissement, 0 erreur | 0 |

La suite complète a tourné avant le renforcement d'un test demandé par la relecture ; les tests d'immuabilité (12) et le format de la solution ont été relancés ensuite, avec succès. Le contrôle fumée du client est laissé à la CI.

## Relecture indépendante

Agent distinct du développeur, sur `c47c24e` : **conforme avec une réserve mineure**, portant sur un test et non sur la correction. Le test de `with` fournissait les valeurs d'origine et n'aurait pas vu un `with` sans effet. **Corrigé** : il fournit des valeurs différentes, et échoue bien si `with` est neutralisé. Cette retouche du test n'a pas été relue à nouveau.

## Limites

- Deux tables construites séparément avec les mêmes valeurs sont maintenant égales, et leur affichage texte montre les valeurs. C'est l'effet attendu de `ValueList` ; aucun code du jeu n'en dépend.
- La branche demandée par les conventions serait `claude/lot-1w-tech-01` ; l'environnement de travail impose `claude/project-thread-ofrj8y`.

## Point à décider

Fusion de la PR, après CI verte. T4a et les lots suivants restent suspendus.
