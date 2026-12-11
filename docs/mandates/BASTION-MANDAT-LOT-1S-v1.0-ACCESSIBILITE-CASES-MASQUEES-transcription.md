BASTION — LOT-1S — Accessibilité des cases masquées
1. Validation du propriétaire
Les essais du correctif ergonomique sont satisfaisants concernant :

* la stabilité du curseur ;
* le ciblage des personnages ;
* la précision des déplacements ;
* le confort général.

Un problème subsiste : la difficulté de cibler les cases situées entre H1 et H2 pour déplacer P2.
Le propriétaire valide l'introduction de deux modes de ciblage complémentaires.
2. Mode normal
Conserver intégralement l'arbitrage M2 :

* priorité aux silhouettes des personnages ;
* règles de sélection existantes ;
* stabilité du curseur ;
* cohérence entre survol et clic.

Ce mode reste actif par défaut.
3. Mode terrain
Introduire un mode donnant la priorité aux cases du terrain plutôt qu'aux silhouettes des personnages.

* Rendre translucides les volumes gênant la lecture de la case ciblée.
* Conserver le contour et les coordonnées de la case.
* Permettre de cibler une case masquée sans tourner la caméra.
* Appliquer normalement les restrictions de déplacement et les résultats du moteur.
* Afficher clairement le mode actif.

Prévoir un bouton dans l'interface et un raccourci temporaire par maintien de la touche Alt/Option, sous réserve de compatibilité avec les commandes existantes.
4. Architecture et restrictions
Le mode terrain constitue un mécanisme générique de ciblage, réutilisable ultérieurement pour les grenades et les interactions avec l'environnement.
Ne pas implémenter ces futures mécaniques.

* Aucune modification de la simulation.
* Aucune fuite d'information concernant les unités cachées.
* Préserver la direction graphique Kowlting.
* Préserver les acquis ergonomiques déjà validés.
* Ne pas modifier le harnais.

5. Validation
Reproduire en priorité la situation signalée par le propriétaire : déplacement de P2 entre H1 et H2.
Vérifier le ciblage des cases masquées, le passage entre les deux modes, la cohérence du survol et du clic ainsi que l'absence de régression.
Limiter les contrôles et la documentation supplémentaires aux besoins réels de cette modification.
6. Publication
Travailler sur la branche existante de la PR nº 41 :
`claude/lot-1s-i3-unites-cachees-perception-physique`
Autorisation de commit et de push sur cette seule branche.
Mettre à jour le rapport existant et la procédure d'essai manuel.
Vérifier la CI.
Ne pas fusionner et ne pas commencer les prochaines mécaniques.
Arrêter les travaux après publication.
