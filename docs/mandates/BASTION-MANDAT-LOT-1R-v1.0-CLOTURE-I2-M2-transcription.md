BASTION — LOT-1R — Clôture d'I2 et arbitrage M2
Validation du propriétaire
Les huit essais manuels du correctif graphique sont satisfaisants :

* Taille et netteté de la fenêtre.
* Direction graphique Kowlting.
* Lisibilité des personnages et du terrain.
* Interface et bandeau inférieur.
* Zoom, rotation et déplacement de la caméra.
* Plein écran (F11).
* Sélection et déplacements des soldats.
* Ergonomie générale.

Aucune observation complémentaire.
Les six essais fonctionnels précédents d'I2 restent validés.
Décision M2
Le propriétaire valide l'option B.
La silhouette d'une unité visible, quel que soit son camp, doit être prioritaire sur le terrain situé derrière elle lors d'un clic.
Un clic sur une unité hostile ou neutre ne doit pas déclencher involontairement un déplacement vers une case située derrière cette unité.
Le survol et le clic doivent désigner une cible cohérente.
Les cases masquées restent accessibles en changeant l'orientation de la vue.
Ne pas anticiper les futures actions de combat ou d'interaction. Conserver les règles de sélection et de déplacement actuellement adoptées.
Direction graphique
La nouvelle présentation inspirée de Kowlting est validée comme base de développement, sans constituer une direction artistique définitive.
Les autres observations du rapport ne nécessitent pas de correction dans ce lot.
Préserver la modularité du client Godot et son indépendance vis-à-vis de la simulation.
Périmètre

* Implémenter uniquement la décision M2.
* Consigner les résultats de validation du propriétaire.
* Ajouter les contrôles de non-régression nécessaires.
* Effectuer une relecture indépendante ciblée.
* Exécuter les contrôles habituels.

Ne modifier aucune règle de simulation, ni le harnais.
Publication
J'autorise les commits et le push sur la branche existante :
`claude/lot-1r-i2-deplacements-multi-unites`
Mettre à jour la PR nº 39 et son rapport.
Relever les résultats effectifs de la CI.
Ne pas engager de nouvelle étude graphique.
Ne pas fusionner.
Ne pas commencer I3.
Arrêter les travaux après publication du correctif.
