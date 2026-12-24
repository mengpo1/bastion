# LOT-1W-T4a — Clôture : réception manuelle, intégration et état d'implémentation

**Date :** 24 décembre 2026. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-T4A-R1-CLOTURE-v1.0.md`. **Base :** `main` `b9febba`. **Branche :** `claude/project-thread-rb2vjh`, imposée par la session, au lieu de `claude/lot-1w-t4a-cloture` ; avancée sur `main` sans réécriture.

## Résumé

T4a et son correctif R1 sont dans `main` par la PR nº 56. La réception manuelle est favorable. `MEC-0008` indique le nouvel état et le caractère debug des visualisations. **Documentation seule, aucun changement fonctionnel** : ni moteur, ni client, ni tests, ni CI, ni harnais, ni `CLAUDE.md`.

## Réception manuelle

Ce sont des **déclarations du propriétaire**, distinctes des contrôles automatiques et non reproduites de façon indépendante.

**Réception ciblée de `4e8a704`** (`docs/mandates/BASTION-RECEPTION-LOT-1W-T4A-R1-transcription.md`), 7/7 :

| Réf. | Contrôle | Résultat |
|---|---|---|
| R1 | Identification du tir initial et des deux ripostes de H3 et H4 | Conforme |
| VIS-1 | Distinction visuelle entre un tir normal et une riposte | Conforme |
| VIS-2 | Identification du tireur, de la cible et de l'ordre des tirs | Conforme |
| VIS-3 | Lisibilité lors d'une marche interrompue (R2 ou R3) | Conforme |
| VIS-4 | Lisibilité des ripostes alliées pendant la phase ennemie | Conforme |
| VIS-5 | Absence d'affichage des probabilités ennemies | Conforme |
| VIS-6 | Absence de chevauchements réellement gênants | Conforme |

Observation générale : « Pour information : Ces systèmes de visualisation sont là pour le debug seulement ».

**Rapprochement avec la réception initiale.** Sur `6f5b9b4`, 11 essais sur 13 étaient conformes ; les écarts R1 et VIS sont levés par ces 7 contrôles. Les 11 autres essais n'ont pas été déclarés rejoués sur `4e8a704`. Entre les deux commits, la simulation et les tests sont inchangés ; seul l'affichage du client a changé, avec la documentation.

## Intégration

| Contrôle | Résultat vérifié |
|---|---|
| Tête de la PR nº 56 | `4e8a704a7af49ee2c03170163fa5a9eb61dd65b5`, SHA autorisé |
| CI de cette tête | verte : exécutions 51561041000 (push), 51561046800 et 51561050804 (PR) |
| Fusion | commit de fusion `b9febba9cda56e3d1624fdb63f073fe8fa836559`, parents `9860c8d` et `4e8a704`, par l'orchestrateur selon le mandat |
| Contenu de `main` | identique à `4e8a704` (différentiel vide) |
| CI de `main` | verte : exécution 51564183634 (push), 1 493 tests réussis, 0 échec ; 75 tests de hooks ; contrôle fumée réussi |

## Registre

`MEC-0008`, texte historique conservé :

- « État d'implémentation » : T4a et R1 implémentés, validés et intégrés ; ripostes sans overwatch provisoires (T4A-R1-01 à T4A-R1-05) ; P-1 à P-5, T2 et l'overwatch non commencés.
- Section 14 et M8-C20 : T4A-CLO-01. Les traits, numéros, cartouches et indications du bandeau servent au debug et à la validation du gameplay ; ils ne valent pas validation de l'interface définitive.

## Fichiers et vérifications

- Fichiers : mandat, décision et réception archivés, index des mandats, registre, présent rapport.
- Registre et index : ajouts seuls ; retirer l'ajout redonne le texte de `main`.
- Index des mandats : 76 lignes avec SHA-256, 0 écart. Décision et réception identiques à leur citation dans le mandat (extraction mécanique).
- `bash scripts/harness/test-hooks.sh` : 75 tests, 0 échec, code 0 ; `git diff --check` : code 0.
- Compilation et tests non relancés : aucun fichier de code n'est modifié.
- Relecture indépendante, en lecture seule : « conforme », aucun constat ; seule la présente ligne a été ajoutée ensuite.

## Limites résiduelles

- La décision et la réception sont reprises du mandat ; les messages d'origine n'ont pas été reçus dans cette session.
- Affichage : avec des unités très proches ou des tirs nombreux, un cartouche peut encore couvrir un nom ou un numéro.
- Contrôle fumée du client : moins de 200 s dans la dernière CI de `main`, pour une limite de 300 s.
- La CI du présent commit est donnée dans sa PR, si sa publication est autorisée.

## Suites

- **P-1** : mandat distinct. P-2 à P-5 et T2 : non commencés.
- **Overwatch** : mandat distinct. Questions ouvertes, non tranchées ici : équivalence avec la « surveillance active » de RA-B7, sort de la réserve des Hostiles et du pas de découverte, date par rapport à T2.
- **Équilibrage à observer** : volume de feu ennemi, traversée de P1 vers le muret.
- **Fusion de la clôture** : autorisation distincte.
