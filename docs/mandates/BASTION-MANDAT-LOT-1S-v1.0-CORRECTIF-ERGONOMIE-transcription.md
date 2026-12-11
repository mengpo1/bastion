BASTION — LOT-1S — Correctif ergonomique et contextualisation d'I3
Retour du propriétaire
Les cinq validations fonctionnelles d'I3 sont satisfaisantes.
L'ergonomie et la présentation des situations tactiques ne sont pas satisfaisantes.
Le propriétaire constate :

* des situations artificielles dans lesquelles un personnage ne voit pas un adversaire placé devant lui ;
* l'absence d'un indicateur suffisamment explicite de la position ciblée par le curseur ;
* une instabilité du curseur, qui bascule fréquemment entre deux cases.

1. Curseur tactique
Ajouter un indicateur explicite de la case effectivement ciblée :

* surbrillance lisible de la case au sol ;
* contour clairement identifiable ;
* coordonnées de la case ciblée ;
* distinction claire entre sélection d'une unité et ciblage d'une case.

Respecter la direction graphique inspirée de Kowlting.
2. Stabilité du ciblage
Reproduire et identifier la cause des basculements du curseur.
Examiner notamment :

* la projection inverse ;
* les frontières des cases ;
* la priorité des silhouettes ;
* les transitions entre unités et terrain ;
* les transformations liées au zoom et à la rotation.

Retenir la solution la plus simple et ergonomique. Une légère hystérésis constitue une piste, non une solution imposée.
Le survol doit correspondre à la cible effective du clic.
Conserver l'arbitrage M2 et l'absence de fuite concernant les unités cachées.
Ne modifier aucune règle de simulation.
3. Contextualisation de la perception physique
Les scénarios actuels d'I3 constituent des scénarios techniques de validation. Ils ne représentent pas le comportement définitif de la perception tactique.
La détection physique doit compléter la perception visuelle, et non la remplacer.
Préserver les acquis d'I3.
Ne pas implémenter de règle provisoire de vision dans ce correctif.
Préparer la présentation des prochaines mécaniques en tenant compte conjointement des postures, des lignes de vue, des hauteurs d'observation et des obstacles.
Réutiliser les études existantes d'OXCE et les acquis de Kowlting.
Ne pas recommencer une étude générale.
4. Validation et publication
Consigner les résultats des essais du propriétaire.
Ajouter les contrôles ciblés nécessaires à la stabilité du curseur.
Préserver les fonctionnalités précédemment validées.
Appliquer une démarche de qualité proportionnée au risque, sans multiplier les rapports redondants.
Travailler sur la branche existante de la PR nº 41 :
`claude/lot-1s-i3-unites-cachees-perception-physique`
Autorisation de commit et de push sur cette seule branche.
Aucune modification du harnais.
Aucune fusion.
Ne pas commencer l'implémentation des prochaines mécaniques.
Arrêter les travaux après publication pour validation ergonomique.
