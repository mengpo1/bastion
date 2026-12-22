# LOT-1W — Clôture : intégration des PR nº 49, 50 et 51 et état d'implémentation de T1

**Date :** 22 décembre 2026. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-CLOTURE-FUSION-transcription.md` (message du propriétaire du 22 décembre 2026, 20:57:36 UTC, option A), complété par son choix de 21:18:43 UTC sur une carte de décision, à la question « Fusionner aussi la PR de clôture (état de T1 dans MEC-0008, mandat archivé, rapport) dans main ? » : option « Fusionner après CI verte » (« La PR de clôture est fusionnée par merge commit après CI verte et contrôle du SHA ; l'état de T1 est alors à jour dans main. »). **Branche :** `claude/lot-1w-cloture`. **Base :** `main` = `fed1f6896b98f052a89e752319bb36d89adb65d4` (PR nº 51 fusionnée).

## Résumé

T1 du combat (`MEC-0008`), l'inscription de la prise d'angle (`MEC-0010`) et les 34 décisions RA, IC et LF des 21 et 22 décembre sont dans `main`. Les trois PR ont été fusionnées dans l'ordre prévu, par commit de fusion, chacune après vérification de son SHA validé et d'une CI verte. Un seul conflit, attendu, sur l'index des mandats, a été résolu en gardant toutes les lignes. La CI de `main` est verte après chaque fusion. L'état d'implémentation de T1 est actualisé dans `MEC-0008`. Aucune modification fonctionnelle, aucun changement du harnais, aucun rebase, force-push ni suppression de branche.

## Intégration

| Étape | PR | SHA validé vérifié | Tête fusionnée | Commit de fusion dans `main` |
|---|---|---|---|---|
| 1 | nº 49 (T1, `claude/lot-1w-t1-combat`) | `fda278421abf95bf62838d0566677c08203be734` | la même (aucune résolution nécessaire) | `3e8ebeda061517465aeeebc11796f50c0260e46e` |
| 2 | nº 50 (`MEC-0010`, `claude/project-thread-rgeg4t`) | `da8268c1e43761ce2fbcd04d770c12ba42ae0927` | `7fc60190d5128f11565fd21769fb7d10f0764c09` (fusion de `main` dans la branche, conflit d'index résolu) | `ced21e2f9a37f66ef88d4fc3b364961b5916ea66` |
| 3 | nº 51 (RA, IC, LF, `claude/lot-1w-inscription-arbitrages`) | `652323b6d8ee8b2e001fd6dec8920d1aad75083d` | `cbebb611ba43f1f7eeb13d86d312930c57e79073` (fusion de `main` dans la branche, sans conflit) | `fed1f6896b98f052a89e752319bb36d89adb65d4` |

La base de la PR nº 51 a été basculée de `claude/project-thread-rgeg4t` vers `main` après la fusion de la PR nº 50 (point 3). Chaque PR a été passée de brouillon à prête juste avant sa fusion, puis fusionnée par l'API avec contrôle du SHA de tête.

## Contrôle des SHA de résolution (point 4)

- **`7fc6019`** (parents `da8268c` et `3e8ebed`) : conflit dans `docs/mandates/README.md` seulement, les deux côtés ajoutant des lignes en fin de table. Les deux lignes du LOT-1W v1.0 (14 décembre, 15:17 et 15:18 UTC) sont placées avant les trois lignes de la prise d'angle (14 décembre 19:30 UTC au 15 décembre 06:43 UTC), dans l'ordre chronologique ; 56 + 2 + 3 = 61 lignes d'index avec SHA-256, aucune perdue. Tous les autres fichiers sont identiques, octet pour octet, à leur version dans la PR qui les modifie ; aucun fichier hors de l'union des deux PR.
- **`cbebb61`** (parents `652323b` et `ced21e2`) : fusion automatique sans conflit. Les cinq lignes d'index de la PR nº 51 suivent celles de `main` ; 61 + 5 = 66 lignes d'index avec SHA-256, aucune perdue. Le différentiel avec `main` est exactement celui de `652323b` : 9 fichiers, tous sous `docs/`, +949 / −60. Ce commit n'était pas imposé par un conflit : le commit de fusion de test de GitHub était resté calculé sur l'ancienne base `da8268c` après le basculement (exécution 51170259475, 896 tests, sans le code de T1) ; il fait tester par la CI l'arbre exact intégré à `main`.

## CI réelle

Toutes les exécutions sont réussies. Dans chacune : restauration, compilation (0 avertissement, 0 erreur), format, tests .NET, tests des hooks (75 tests, 0 échec), compilation, format et contrôle fumée du client Godot (code 0). L'étape de traçabilité propre à l'événement est réussie, l'autre ignorée : sur les PR nº 50 et 51, « Aucun fichier de src/Bastion.Simulation/ modifié : aucune déclaration requise » ; sur la PR nº 49, qui modifie la simulation, « Déclaration MEC-0008 reconnue (fiche présente, décision « acceptée ») » ; sur un push, contrôle non applicable.

| Commit | Exécution (événement) | Tests .NET |
|---|---|---|
| `fda2784` (PR nº 49, avant fusion, 21 décembre) | 50844889817 (PR), 50844818599, 50844805570, 50844801284 | 1 213 réussis, 0 échec (50844889817) |
| `3e8ebed` (`main` après la PR nº 49) | 51168308685 (push) | 1 213 réussis, 0 échec |
| `7fc6019` (PR nº 50) | 51168442653 (push), 51168458596 (PR) | 1 213 réussis, 0 échec |
| `ced21e2` (`main` après la PR nº 50) | 51170239838 (push) | 1 213 réussis, 0 échec |
| `cbebb61` (PR nº 51) | 51172694812 (push), 51172707699 et 51172732709 (PR, fusion de test `cbebb61` dans `ced21e2`) | 1 213 réussis, 0 échec |
| `fed1f68` (`main` après la PR nº 51) | 51174426642 (push) | 1 213 réussis, 0 échec |

## État d'implémentation de T1 (point 5)

Annotation de la ligne « État d'implémentation » du tableau de tête de `MEC-0008`, texte historique conservé : T1 implémentée, validée et intégrée (M8-C01 à M8-C10, M8-C12, partie T1 de M8-C13, et M8-C14, sans M8-C11), intégrée par la PR nº 49 (commit de fusion `3e8ebed`), réception manuelle du propriétaire favorable le 21 décembre 2026 (« 14/14 essais conformes », section 13), déclaration du propriétaire non reproduite de façon indépendante ; T1b, T4a et T2 non commencées. Aucune autre règle n'est touchée.

## Intégrité finale (point 6)

Sur l'arbre de la présente branche (script de contrôle exécuté localement, puis relecture indépendante, en lecture seule, par un agent distinct : « conforme avec réserves », aucun constat majeur ; les trois mineurs, sur le présent rapport, et deux remarques ont été traités) :
- **34 arbitrages** (19 RA, 11 IC, 4 LF) : chacun a exactement une ligne dans la section 14 de `MEC-0008`, chaque extrait entre guillemets s'y retrouve mot pour mot dans les transcriptions, et chacun figure dans le rapport `docs/reviews/LOT-1W-INSCRIPTION-ARBITRAGES-A-D.md` : 34/34.
- **Transcriptions** : 66 + 1 = 67 lignes d'index avec SHA-256, 0 écart ; tous les fichiers de `docs/mandates/` sont indexés.
- **Registre** : identique à `652323b` dans `main` avant la clôture ; la clôture change une seule ligne, sans perte du texte historique.
- `scripts/harness/check-simulation-trace.sh` sur les fiches `MEC-0006` à `MEC-0010` : fiches reconnues « acceptées », code 0 (base `6fd9e68`, qui fait entrer le code de T1 dans le contrôle) ; `bash scripts/harness/test-hooks.sh` : 75 tests, 0 échec ; `git diff --check` propre.

## Fichiers

- `docs/mandates/BASTION-MANDAT-LOT-1W-CLOTURE-FUSION-transcription.md` et sa ligne d'index dans `docs/mandates/README.md` ;
- `docs/gameplay/GAMEPLAY-DECISIONS.md` : annotation de l'état d'implémentation de `MEC-0008` ;
- le présent rapport.

## Limites

- La fusion de la présente PR et la CI de `main` qui la suit ne peuvent figurer ici : elles sont données dans le bilan de session.
- La réception de T1 (14/14) est une déclaration du propriétaire, non reproduite de façon indépendante.
- Aucune branche n'a été supprimée : `claude/lot-1w-t1-combat`, `claude/project-thread-rgeg4t` et `claude/lot-1w-inscription-arbitrages` restent sur le dépôt.

## Points non bloquants, inchangés

Renvoyés aux mandats concernés par la clôture documentaire, sans réouverture : conduite d'un Hostile qui entre dans sa phase avec moins de 15 TU (mandat de T4a) ; pas qui redresse implicitement une unité penchée et lui fait découvrir un ennemi, pas de découverte sans riposte par déduction (mandat de P-2) ; questions d'équilibrage (essais de T4a, de T2 et du lot concerné).

## Suite

Aucun lot n'est lancé. Selon l'ordonnancement IC-01-A, le prochain est T1b, sur mandat distinct du propriétaire.
