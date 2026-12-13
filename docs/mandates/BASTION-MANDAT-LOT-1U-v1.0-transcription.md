# BASTION — MANDAT LOT-1U v1.0 — Déplacements tactiques dans les différentes postures

## 1. Configuration des modèles IA

Le coordinateur principal utilise **Opus, effort Max**.

Répartir les travaux selon leur difficulté :

| Mission | Modèle | Effort |
|---|---|---|
| Coordination | opus | max |
| Conception fonctionnelle | opus | xhigh |
| Étude géométrique | opus | max |
| Étude de l'intégration technique | opus | xhigh |
| Relecture indépendante | opus | max |
| Documentation | sonnet | medium |
| Opérations Git | sonnet | low |

Utiliser les paramètres natifs `model` et `effort` lorsqu'ils sont disponibles.

Vérifier leur disponibilité effective. Adapter la répartition à la difficulté rencontrée et consigner les éventuelles substitutions.

Ne pas modifier la configuration permanente du projet pour imposer cette répartition.

## 2. Situation initiale

Le LOT-1T est intégralement validé par le propriétaire.

Les cinq derniers essais manuels sont satisfaisants, sans observation :

- ancrage et sélection ;
- se coucher face à un obstacle ;
- rotation couchée ;
- orientation diagonale ;
- acquis et ergonomie.

La PR nº 42 est fusionnée.

Nouveau commit de référence de `main` :

`c032a58cb4d49c11a5bc52a39543662889fcaa0a`

Exécuter `git fetch origin main` et vérifier cette base avant de commencer.

Archiver la validation fonctionnelle finale du LOT-1T.

## 3. Objectif

Étudier l'introduction des déplacements accroupis et couchés dans Bastion, avant le premier incrément de combat MEC-0008.

Le joueur doit pouvoir progresser sous couvert, changer de position derrière un obstacle et exploiter les différentes postures sans redressement systématique.

Conserver une approche globale du gameplay, cohérente avec les futures mécaniques de combat et d'intelligence artificielle.

Le présent mandat autorise une étude, pas une implémentation.

## 4. Références existantes

Examiner les décisions et les implémentations pertinentes, notamment :

- Q4.18 ;
- B-8 ;
- MEC-0001 ;
- MEC-0003 ;
- MEC-0006, notamment M6-C09 ;
- MEC-0007 ;
- les décisions relatives à l'ancrage des personnages couchés ;
- les démonstrations du noyau géométrique ;
- la synthèse des arbitrages MEC-0008.

Réutiliser les études existantes sur Kowlting et OXCE.

Une consultation complémentaire ciblée est possible si une information nécessaire manque. Ne pas recommencer d'étude générale.

## 5. Locomotion et postures

Étudier les trois modes :

### Debout

Conserver le fonctionnement actuel et ses acquis.

### Accroupi

Étudier la progression dans une posture basse permettant de rester derrière les obstacles appropriés.

Examiner si la posture agenouillée existante peut également servir de posture tactique pour la marche accroupie, avec une animation adaptée.

Ne pas introduire une quatrième posture sans nécessité fonctionnelle démontrée.

### Couché

Étudier la reptation en conservant le gabarit et l'ancrage par la tête validés dans le LOT-1T.

Examiner :

- progression vers l'avant ;
- recul ;
- déplacement latéral ;
- diagonales ;
- changements de direction ;
- rotations nécessaires pendant la progression.

Ne pas appliquer automatiquement les règles de locomotion debout à un personnage couché.

Recommander les mouvements qui présentent un intérêt tactique réel, sans multiplier inutilement les commandes.

## 6. Orientation et recherche de chemin

Déterminer les relations entre direction de déplacement et orientation du personnage.

Examiner notamment :

- déplacement avec réorientation ;
- déplacement sans changement d'orientation ;
- recul en conservant son champ de vision ;
- coût des rotations nécessaires ;
- détermination de la zone atteignable ;
- recherche de chemin tenant compte de la posture et de l'orientation.

Conserver les changements de posture comme des actions explicites.

Ne pas introduire de redressement automatique ni de changement automatique de posture dans la recherche de chemin sans arbitrage du propriétaire.

## 7. Géométrie

Vérifier la faisabilité des déplacements des volumes correspondant aux trois postures.

Étudier particulièrement :

- translation du volume couché décentré ;
- combinaison des rotations et translations ;
- volumes balayés ;
- passages diagonaux ;
- obstacles fixes et limites de carte ;
- collisions entre unités ;
- contact avec les corps traversables ;
- passages étroits.

Conserver un mécanisme unique de collision fondé sur les volumes physiques réels.

Ne pas introduire de réservation exclusive des cases du personnage couché.

Identifier les opérations déjà couvertes par le noyau et celles nécessitant une extension.

Toute nouvelle affirmation d'exactitude doit être justifiée. Une expérimentation numérique seule ne suffit pas à démontrer une propriété géométrique générale.

## 8. Ressources et perception

Proposer des coûts expérimentaux configurables en TU et en énergie pour chaque mode de locomotion.

Examiner leurs conséquences sur :

- distance parcourue pendant un tour ;
- fatigue ;
- coût des changements de posture ;
- capacité à conserver suffisamment de TU pour tirer ;
- perception visuelle pendant les déplacements ;
- découverte d'unités cachées ;
- interruption de la progression ;
- refus atomiques et restitution des ressources.

La réduction de visibilité liée à la hauteur du personnage doit découler de la géométrie existante.

Ne pas introduire de bonus forfaitaire de furtivité, de bruit ou de camouflage.

Préserver les garanties actuelles de non-fuite d'informations.

## 9. Interface et expérience du joueur

Proposer une interaction simple permettant de déplacer un personnage dans sa posture actuelle.

Examiner la lisibilité :

- de la zone atteignable ;
- du trajet ;
- de l'orientation finale ;
- du coût prévisionnel ;
- du volume occupé par un personnage couché.

Conserver les acquis ergonomiques du LOT-1T.

Ne pas engager de refonte graphique générale.

## 10. Articulation avec le combat

Réexaminer les conséquences de cette évolution sur les recommandations MEC-0008.

Examiner particulièrement D8, D14, D17 et D19, ainsi que tout autre arbitrage directement affecté.

L'IA devra à terme pouvoir choisir entre :

- se relever pour progresser plus rapidement ;
- avancer accroupie sous couvert ;
- ramper pour conserver sa protection ;
- rester immobile et tirer.

Préparer cette articulation sans concevoir une IA tactique complète ni commencer son implémentation.

## 11. Livrable attendu

Produire une étude synthétique dans :

`docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md`

Présenter :

- la solution fonctionnelle recommandée ;
- sa faisabilité technique ;
- les éventuelles extensions géométriques nécessaires ;
- les règles existantes à modifier ;
- les coûts expérimentaux proposés ;
- les implications sur le combat ;
- les décisions réellement nécessaires du propriétaire ;
- un découpage d'implémentation permettant un incrément jouable ;
- un scénario de validation représentatif.

Privilégier quelques arbitrages structurants plutôt qu'un questionnaire exhaustif.

Distinguer clairement les décisions existantes, les recommandations nouvelles et les questions techniques non résolues.

Soumettre l'étude à une relecture indépendante, proportionnée aux risques.

## 12. Publication

Créer une branche dédiée :

`claude/lot-1u-deplacements-postures`

Autorisation de commit et de push sur cette seule branche pour :

- l'archivage de la validation finale du LOT-1T ;
- la transcription et l'indexation du présent mandat ;
- l'étude du LOT-1U ;
- ses éventuels schémas et éléments de démonstration nécessaires.

Ouvrir une nouvelle PR en brouillon.

Vérifier les contrôles applicables et transmettre leurs résultats réels.

## 13. Restrictions

- Aucune implémentation des nouveaux déplacements.
- Aucune inscription de nouvelle décision de gameplay avant validation.
- Aucune modification du moteur ou du client.
- Aucun changement des règles actuelles.
- Aucune modification de CLAUDE.md ou du harnais.
- Aucune implémentation du combat.
- Aucune fusion.
- Aucune modification directe de main.

S'arrêter après publication de l'étude et de sa relecture.

L'objectif est de préparer un incrément de locomotion utile au premier affrontement tactique, sans retarder celui-ci par des travaux non indispensables.
