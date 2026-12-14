# BASTION — MANDAT LOT-1U v1.4 — U2 : reptation tactique

## 1. Configuration IA

| Mission | model | effort |
|---|---|---|
| Coordination | opus | xhigh |
| Simulation et intégration géométrique | opus | xhigh |
| Tests géométriques indépendants | opus | max |
| Client Godot | sonnet | high |
| Tests fonctionnels | sonnet | high |
| Relecture indépendante | opus | max |
| Documentation | sonnet | medium |
| Git | sonnet | low |

Employer les paramètres natifs disponibles et consigner les substitutions éventuelles uniquement dans le bilan de session.

## 2. Prérequis

Ne commencer qu'après fusion de la PR nº 45 et réussite de la CI post-fusion.

Exécuter `git fetch origin main` et vérifier la présence de U1 et de MEC-0009.

Créer la branche dédiée :

`claude/lot-1u-u2-reptation`

Respecter CLAUDE.md et les instructions permanentes.

## 3. Annotation documentaire de clôture U1

Au titre de l'autorisation distincte A4 du propriétaire, annoter dans MEC-0009 l'état d'implémentation de U1 :

- U1 implémenté et validé ;
- référence de la PR nº 45 et de son commit de fusion ;
- validation manuelle satisfaisante sur les cinq critères ;
- U2 non encore validé.

Conserver le texte historique.

Effectuer cette annotation dans un commit documentaire isolé, avant les modifications de simulation.

Aucune autre évolution du registre n'est autorisée.

## 4. Objectif fonctionnel

Implémenter exclusivement la tranche U2 de MEC-0009.

Un personnage couché se déplace dans les huit directions sans modifier son orientation ni sa posture.

Conserver un seul ordre de déplacement.

La reptation doit permettre de progresser, de reculer et de se décaler derrière un obstacle sans tourner le dos à une menace.

## 5. Règles de locomotion

Appliquer M9-C01, M9-C03 et M9-C04 à M9-C08.

- Orientation fixe pendant tout l'ordre.
- Rotations volontaires distinctes et payantes.
- Ancrage par la tête inchangé.
- Emprise réelle de 600 × 1 800 × 500 mm pour le fantassin expérimental.
- Centre du corps décalé de 750 mm derrière la tête.
- Diagonales en L.
- Passage diagonal choisi et figé selon les règles existantes.
- Aucun changement automatique de posture.
- Aucune réservation exclusive de cases.
- Corps morts et inconscients traversables.

Préserver intégralement les comportements debout et agenouillé.

## 6. Barèmes

Reprendre les valeurs acceptées de MEC-0009.

| Direction relative | TU orth. | E orth. | TU diag. | E diag. |
|---|---:|---:|---:|---:|
| Avant et avant-oblique | 8 | 4 | 12 | 6 |
| Latéral, arrière-oblique et arrière | 10 | 5 | 15 | 8 |

Barèmes configurables par profil.

Conserver les facteurs de terrain et les règles d'arrondi.

Déterminer les coûts à partir de la direction du déplacement relativement au cap du personnage, et non de la seule direction du pas dans la grille.

Appliquer les refus validés en U1, notamment NoMovementRules et l'absence de barème pour la posture.

## 7. Géométrie

Réutiliser les conclusions et démonstrations du LOT-1U ainsi que le noyau exact existant.

Ne pas refaire l'étude générale.

Distinguer explicitement orientation du corps et direction de translation dans :

- la recherche de chemin ;
- les plans de pas ;
- l'exécution ;
- les pas communiqués ;
- les contacts et obstructions ;
- l'aperçu du trajet.

Contrôler le volume réel décentré, y compris les jambes, contre les obstacles, les murs, les unités et les bords de carte.

Conserver les calculs exacts et les règles de contact existantes.

Ne jamais employer le lemme réservé aux volumes centrés pour raccourcir les contrôles du corps couché.

Respecter le contrat orthogonal des primitives de translation. Une garde interne de ce contrat est autorisée si elle est justifiée et ne modifie aucun comportement valide existant.

Aucune diagonale directe ni rotation simultanée à la translation.

## 8. Perception et connaissances

Aucune modification des règles de perception.

Le champ de vision conserve le cap du personnage pendant toute la reptation.

Appliquer les règles existantes de :

- recalcul de la perception ;
- révélation par contact et obstruction ;
- levée de révélation par obstruction ;
- interruption à la découverte d'un nouvel ennemi ;
- refus atomiques ;
- non-fuite.

Un pas accepté lève les révélations par obstruction de l'observateur selon les mêmes règles que debout et à genou.

Les autres sources de connaissance restent indépendantes.

## 9. Client Godot

Étendre les acquis U1 à la reptation :

- zone atteignable ;
- aperçu du trajet ;
- coût en TU et énergie ;
- ressources restantes ;
- orientation finale conservée ;
- indication du mode reptation.

Afficher lisiblement le volume final prévu et l'orientation du personnage couché.

Toutes les informations de simulation viennent du moteur.

Préserver le mode Terrain, Option/Alt, la sélection par silhouette, le curseur, la caméra et le journal.

Permettre de cibler la case située sous les jambes pour reculer grâce au mode Terrain existant.

Aucune nouvelle commande ni refonte graphique.

## 10. Scénario jouable

Adapter les barèmes de la touche 0 à U2.

Démontrer :

- déplacement avant ;
- recul ;
- déplacement latéral ;
- déplacement oblique ;
- progression à couvert ;
- orientation conservée ;
- refus lorsque les jambes rencontrent un obstacle ;
- découverte d'une unité inconnue selon les règles existantes.

Utiliser les scénarios existants autant que possible.

L'agrandissement de l'abri de P4 reste reporté. Ne pas modifier ce couvert.

Les agents peuvent compléter les scénarios d'acceptation nécessaires aux cas géométriques, sans introduire de nouvelles règles.

## 11. Tests et relecture

Appliquer les critères U2 de la section 9 de MEC-0009 et les tests du §3.4 de l'étude LOT-1U.

En particulier :

- huit orientations et huit directions de déplacement ;
- translations exactes du corps décentré ;
- passages orthogonaux des diagonales en L ;
- couloirs, murs, limites de carte et unités voisines ;
- contacts exacts ;
- collisions et révélations par les jambes ;
- coûts directionnels ;
- interruption et non-fuite ;
- concordance entre aperçu et plan exécuté ;
- non-régression complète de U1 et des anciens scénarios.

Utiliser un oracle géométrique indépendant.

Vérifier que les tests détectent les sabotages prévus : signe du décalage inversé, décalage supprimé, cap remplacé par la direction et rayon de préfiltre insuffisant.

Ne pas affaiblir les tests existants.

Confier la relecture à un agent indépendant du développeur et du producteur des tests.

Corriger les constats bloquants ou majeurs dans le périmètre autorisé.

## 12. Publication

Exécuter les contrôles applicables de compilation, tests, formatage, harnais, traçabilité et fumée Godot.

Archiver et indexer le mandat.

Produire un rapport concis et une relecture indépendante séparée dans `docs/reviews/`, avec une procédure de validation manuelle.

Ouvrir une nouvelle PR en brouillon.

Déclaration obligatoire :

Traçabilité simulation : MEC-0009 — U2, reptation à orientation fixe et aperçu des déplacements

Autorisation de commit et de push sur la seule branche U2.

Vérifier les résultats réels de la CI.

## 13. Exclusions et arrêt

- Aucun développement du combat.
- Aucun changement des valeurs expérimentales acceptées.
- Aucun déplacement à orientation fixe debout ou agenouillé.
- Aucune modification du système de perception.
- Aucune optimisation anticipée de l'IA.
- Aucune extension du noyau à des mouvements non autorisés.
- Aucun changement de CLAUDE.md ou du harnais.
- Aucune fusion.

S'arrêter après publication de la PR, de sa relecture et des résultats de la CI.

La validation manuelle et la clôture de U2 seront distinctes.
