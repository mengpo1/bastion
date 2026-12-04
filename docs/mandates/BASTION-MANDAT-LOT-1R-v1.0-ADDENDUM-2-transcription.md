BASTION — LOT-1R — Addendum correctif nº 2 : présentation et ergonomie

Retour du propriétaire

Les six essais fonctionnels d'I2 sont satisfaisants. Les déplacements sont fluides.

En revanche, la présentation graphique, la lisibilité et l'ergonomie sont refusées.

La fenêtre est trop petite, les informations sont difficilement lisibles et le rendu ne correspond pas à Kowlting.

Objectif

Faire évoluer Bastion d'un démonstrateur technique vers une véritable interface de jeu tactique, dans la continuité graphique et ergonomique de Kowlting.

Ne pas commencer I3.

Référence visuelle

Utiliser directement le prototype Kowlting existant :

https://github.com/mengpo1/kowlting

Consulter notamment :

- "src/rendu/plateau.lua" ;
- "src/rendu/interface.lua" ;
- les décisions graphiques et ergonomiques déjà adoptées ;
- les captures existantes.

Exécuter Kowlting si l'environnement le permet et produire une capture de référence.

Ne pas se limiter à reprendre sa palette de couleurs. Reprendre son langage visuel, ses volumes, sa perspective et son organisation générale.

Travail demandé

- Introduire une représentation isométrique du plateau.
- Représenter les personnages, les murs, les obstacles et les corps par des volumes lisibles.
- Reprendre l'esprit minimaliste de Kowlting.
- Prévoir une fenêtre redimensionnable, avec une dimension initiale proposée de 1280 × 900 pixels, adaptée à l'écran disponible.
- Permettre le zoom, la rotation de la vue et le plein écran.
- Introduire un bandeau inférieur inspiré de Kowlting.
- Afficher clairement les ressources et l'état du personnage sélectionné.
- Introduire un bouton de fin de tour.
- Conserver les interactions de sélection et de déplacement validées.
- Masquer les informations de débogage par défaut.

Consulter les décisions graphiques historiques de Bastion avant de choisir la solution de rendu Godot. Ne pas imposer une architecture incompatible avec celles-ci.

Privilégier une solution simple, évolutive et compatible avec la future verticalité du jeu.

Architecture

Ne modifier aucune règle de simulation.

Conserver intégralement les comportements d'I1 et d'I2.

Le client graphique consomme les résultats du moteur et ne recalcule aucune règle de jeu.

Ne pas implémenter de nouvelles mécaniques, ni la perception visuelle, ni les combats.

Validation visuelle

Produire de véritables captures du client exécuté avec un affichage réel ou virtuel.

Présenter une comparaison avec Kowlting permettant de juger :

- la perspective ;
- les personnages ;
- les volumes ;
- l'organisation de l'interface ;
- la lisibilité ;
- l'identité visuelle générale.

Ne pas considérer la conformité graphique comme acquise uniquement parce que les tests automatisés réussissent.

La validation artistique et ergonomique appartient au propriétaire.

Contrôles et publication

Conserver les tests de simulation existants et leur réussite.

Adapter les contrôles du client aux changements d'interface sans supprimer leur couverture fonctionnelle.

J'autorise les modifications nécessaires du client Godot, de ses ressources graphiques originales, de sa configuration et de ses tests d'interface.

Travailler sur la branche existante :

"claude/lot-1r-i2-deplacements-multi-unites"

Publier les corrections dans la PR nº 39.

Autorisation de commit et de push sur cette seule branche.

Aucune modification du moteur de simulation, du harnais ou des règles de gameplay.

Aucune fusion.

Fournir les captures, les résultats des contrôles et les commandes de lancement sous macOS.

Arrêter les travaux après publication pour validation visuelle du propriétaire.
