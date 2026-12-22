Bastion — LOT-1W — Retour de réception manuelle T1
Réception
13 essais conformes sur 14.
Écart S5 : les deux tirs de P1 sur H1 ont touché, contrairement aux résultats attendus.
Reproduire précisément S5 sur le commit livré, contrôler la séquence des actions, les tirages, la graine, les chances affichées et consommées par le moteur, puis déterminer l'origine de l'écart. Ne pas modifier le résultat attendu sans justification.
Arbitrages du propriétaire

* P1 : validé.
* P2 : validé pour T1. Réexaminer ultérieurement l'intérêt tactique des tirs à 0 % pour l'IA.
* P3 : à revoir. Le propriétaire souhaite que les tirs puissent atteindre 100 % selon la distance et les caractéristiques de l'arme, notamment ses éventuels malus de distance minimale et sa plage de fonctionnement.
* P4 : comportement actuel non satisfaisant. Le propriétaire souhaite que les ennemis puissent riposter avant que le tireur se remette à couvert.
* P5 : validé. Conserver la présentation actuelle pendant les tests de gameplay.
* P6 : validé pour les tests.

Études complémentaires demandées
A — Précision
Étudier une évolution des profils de précision des armes permettant notamment d'atteindre 100 %. Vérifier la distinction entre la borne normative de M8-C05 et le maximum résultant des paramètres expérimentaux.
B — Réactions
Étudier le fonctionnement des réactions dans OXCE, sans reprendre son code.
Examiner les déclencheurs, les scores de réaction, la consommation de TU et de munitions, les interruptions d'actions, la réciprocité et les interactions avec MEC-0010.
Évaluer la possibilité d'avancer une première tranche de T4 avant T2, sans compromettre l'architecture ni les contrats existants.
C — Mémoire visuelle temporaire
Le propriétaire souhaite qu'un ennemi aperçu pendant le tour reste visible jusqu'à la fin du tour, même après la perte du contact visuel direct.
Étudier la modification de M7-C09 et ses conséquences sur la connaissance des camps, le ciblage, les interruptions de déplacement, l'IA et MEC-0010.
Examiner une distinction visuelle entre contact observé et dernière position connue, ainsi que l'expiration à la fin de la phase du camp observateur.
D — Vitesse d'animation
Inscrire comme évolution future le réglage indépendant de la vitesse de déplacement affichée des alliés et des ennemis, sans incidence sur la simulation.
Livrables
Diagnostic S5, étude des évolutions fonctionnelles, règles concernées, propositions argumentées, arbitrages nécessaires et recommandation de séquencement.
Tenir compte des études et acquis de Kowlting et d'OXCE.
Aucune modification fonctionnelle du moteur, aucun push, aucune fusion et aucun lancement de P-1 ou de T2 sans autorisation distincte.
