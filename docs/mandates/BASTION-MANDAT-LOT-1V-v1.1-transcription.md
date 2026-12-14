# BASTION — MANDAT LOT-1V v1.1 — Clôture de MEC-0008

## 1. Configuration IA

| Mission | model | effort |
|---|---|---|
| Coordination | sonnet | medium |
| Inscription des arbitrages | sonnet | medium |
| Relecture indépendante | opus | high |
| Git | sonnet | low |

Employer les paramètres natifs disponibles. Indiquer les substitutions éventuelles uniquement dans le bilan de session.

## 2. Références

PR nº 48.

Branche autorisée :

`claude/lot-1v-inscription-mec-0008`

Commit de départ :

`54fcb6cab2a2fccd4b50cc947815d2ca73edaf0a`

Base main :

`e0660e4ca72caaa4783190958ad89e9c597e57bc`

Vérifier ces références et l'état de la CI.

## 3. Paramètres expérimentaux validés

Le propriétaire accepte les tables proposées dans le rapport LOT-1V ainsi que les profils et les paramètres expérimentaux du fusil.

### Caractéristiques

| Valeur | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Précision de base selon DEX | 44 | 52 | 60 | 68 | 76 | 84 |
| Perte par case selon PER | 4 | 3,5 | 3 | 2,5 | 2 | 1,5 |

Formules :

- Précision de base = 36 + 8 × Dextérité.
- Pente de perte = (9 − Perception) / 2.
- Perte = pente × max(0, distance − portée efficace).

La portée efficace reste une propriété de l'arme.

Profils expérimentaux :

- Joueur : DEX 3, PER 3.
- Hostile : DEX 2, PER 3.

### Fusil et santé

| Paramètre | Valeur validée pour les essais |
|---|---:|
| Points de vie | 30 |
| Puissance | 12 |
| Tir instantané | 15 TU |
| Modificateur instantané | 0 |
| Tir visé | 24 TU |
| Modificateur visé | +15 |
| Portée efficace | 10 cases |
| Portée maximale | 25 cases |
| Chargeur engagé | 10 cartouches |
| Chargeurs de réserve | 2, pleins au départ |
| Rechargement | 12 TU |
| Énergie des actions de combat | 0 |

Inscrire ces valeurs comme paramètres expérimentaux acceptés pour T1, et non comme équilibrage définitif.

Toute modification ultérieure nécessite l'accord du propriétaire.

## 4. M8-Q1 — Premier déplacement accepté

Décision validée :

La révélation par le tir expire au premier pas physiquement exécuté et accepté, quel que soit le mode de locomotion.

- Un ordre refusé ne l'interrompt pas.
- Un ordre accepté dont le premier pas est bloqué ne l'interrompt pas.
- Une rotation sur place ne l'interrompt pas.
- Un changement de posture ne l'interrompt pas.
- Un rechargement ne l'interrompt pas.
- Chaque nouveau tir accepté renouvelle la révélation.

La fin de la prochaine phase complète du camp visé reste une échéance.

Adapter M8-C09, la section 4, les tests R2, R3a, R3b et R7, ainsi que l'annotation de M7-C09.

## 5. M8-Q2 — Mort du tireur

Décision validée :

La mort met immédiatement fin à la révélation par le tir.

Le corps peut rester connu par une autre source de connaissance.

Aucune visibilité artificielle du corps n'est conservée.

Ajouter explicitement la mort aux événements d'expiration de CB6.

Adapter les critères d'acceptation et les annotations concernées.

## 6. M8-Q3 — Connaissances déclarées

Le propriétaire autorise explicitement la précision suivante dans les seuls scénarios de combat.

Une connaissance initialement déclarée par le scénario expire lors :

- d'un changement effectif de position ;
- d'un changement effectif d'orientation ;
- d'un changement effectif de posture ;
- de la mort de l'unité concernée.

Un tir sans rotation effective, un rechargement ou une action refusée ne font pas expirer cette déclaration.

Cette disparition n'annule aucune autre source de connaissance.

Annoter M6-C08, M6-C14 et les renvois concernés de M7-C09.

Préserver le texte historique et les comportements des scénarios techniques.

## 7. Clôture documentaire

Consigner les décisions du propriétaire du 14 décembre 2026.

Mettre à jour la section des questions ouvertes de MEC-0008 pour indiquer que M8-Q1 à M8-Q3 sont résolues.

Mettre en cohérence :

- les comportements observables ;
- les valeurs expérimentales ;
- les événements d'expiration ;
- les annotations ;
- les critères d'acceptation ;
- le rapport LOT-1V.

Ne pas modifier les autres arbitrages du combat.

## 8. Relecture et publication

Faire vérifier par un agent indépendant :

- les tables et exemples numériques ;
- la fidélité aux trois arbitrages ;
- la composition indépendante des sources de connaissance ;
- l'absence de fuite d'informations ;
- la restriction aux scénarios de combat ;
- la cohérence du registre et de la traçabilité.

Archiver et indexer le mandat.

Autorisation de commit et de push sur la seule branche de la PR nº 48.

Exécuter les contrôles applicables et vérifier la CI.

Aucun changement du moteur, du client, des tests, de CLAUDE.md ou du harnais.

Le propriétaire autorise ChatGPT à fusionner la PR nº 48 après inscription des arbitrages, relecture et réussite de la CI.

Claude Code ne fusionne pas.

S'arrêter après publication et communiquer le SHA final ainsi que les résultats effectifs des contrôles.
