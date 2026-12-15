Bastion — Étude de la prise d'angle et de l'exposition tactique
1. Objectif
Étudier une mécanique permettant aux unités d'observer et de tirer autour des angles de murs, sans abandonner le système actuel de déplacement par cases.
Cette étude doit précéder T2.
2. Orientations validées

* Dissocier l'origine de l'observation de l'origine du tir.
* Autoriser des origines de tir latérales contrôlées.
* Permettre l'observation autour d'un angle.
* Prendre en compte la posture debout ou accroupie et la hauteur des obstacles.
* Introduire une exposition contrôlée de l'unité sans modifier sa case de référence.
* S'inspirer des comportements d'OXCE sans reprendre son code, ses données ou ses ressources.
* Conserver les acquis de Kowlting et les contrats géométriques de Bastion.

3. Périmètre de l'étude
Examiner notamment :

* La visibilité autour des angles.
* Les possibilités de tir depuis un couvert.
* La visibilité réciproque et la possibilité de riposte.
* L'exposition partielle du corps.
* Les différences entre observation et possibilité effective de toucher une cible.
* L'influence de la posture.
* Les interactions avec les murs, obstacles et unités adjacentes.
* Les conséquences sur l'intelligence artificielle.
* La cohérence avec les coûts en TU et en énergie.
* Les risques d'exploitation abusive de la mécanique.
* Le déterminisme des calculs et leur coût algorithmique.

4. Cas d'acceptation prioritaires
Cas A — P3 en position (5,5)
Étudier pourquoi P3 perd actuellement la visibilité de H3 lorsqu'il se positionne près de l'angle du mur.
Déterminer dans quelles conditions P3 pourrait observer H3, puis éventuellement lui tirer dessus en s'exposant.
Cas B — P4 accroupi face à H3
Étudier pourquoi P4 ne peut pas tirer sur H3.
Déterminer si cette impossibilité est géométriquement justifiée ou si elle résulte des limitations du modèle actuel.
Cas C — Réciprocité
Vérifier qu'une unité qui s'expose pour tirer peut elle-même devenir une cible selon la géométrie effective de la situation.
5. Éléments reportés

* Déplacement libre à l'intérieur d'une case.
* Modélisation complète des trajectoires des projectiles.
* Refonte générale du système de déplacement.

6. Méthode de travail

1. Examiner l'implémentation actuelle de Bastion.
2. Examiner précisément les comportements et mécanismes d'OXCE.
3. Comparer les solutions avec les acquis de Kowlting.
4. Identifier les limitations actuelles et leurs causes.
5. Étudier plusieurs modèles de prise d'angle.
6. Comparer leurs avantages, inconvénients et conséquences sur les autres mécaniques.
7. Formuler une recommandation argumentée.
8. Présenter les arbitrages fonctionnels nécessaires à la validation du modèle.

Adopter une approche globale : ne pas se limiter à corriger les situations particulières de P3 et P4.
7. Restrictions
Ce mandat autorise uniquement l'étude de faisabilité.
Aucune modification du moteur, aucune nouvelle règle définitive, aucune fusion et aucun lancement de T2 avant validation des conclusions de l'étude.
