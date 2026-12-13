# BASTION — MANDAT LOT-1T v1.1 — Correctif final et clôture de l'observation tactique

## 1. Références et autorisation

PR nº 42 : `mengpo1/bastion#42`

Branche : `claude/lot-1t-observation-tactique`

Commit de référence : `5a478cf783cad359db6c53fe7680388b7af18f77`

Le propriétaire valide les derniers arbitrages relatifs à MEC-0007 et autorise leur implémentation dans le cadre du présent mandat.

L'objectif est de terminer le LOT-1T sans engager de refonte générale ni commencer les mécaniques de combat.

## 2. Emprise des personnages couchés

Confirmer la correction déjà réalisée :

- largeur : 600 mm ;
- profondeur : 1 200 mm ;
- hauteur : 500 mm.

La longueur du corps suit l'orientation du personnage.

Cette décision s'applique à toutes les unités humaines couchées utilisant ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes.

La correction de P4 dans le scénario de la touche 5 est explicitement validée.

Conserver la possibilité de définir d'autres dimensions pour de futures morphologies.

## 3. Représentation graphique des corps

Faire correspondre la représentation graphique et le ciblage des corps à leur volume physique.

Abandonner la représentation systématique des corps sous forme de dalle de 120 mm lorsque celle-ci ne correspond pas à leur volume réel.

Distinguer clairement les trois situations :

- personnage volontairement couché ;
- personnage inconscient ;
- personnage mort.

Les choix graphiques précis sont laissés au développeur, dans le respect de la direction artistique inspirée de Kowlting.

Ne modifier aucune règle de franchissement, de collision ou de perception des corps du seul fait de cette évolution graphique.

## 4. Position des yeux

Modifier explicitement M7-C02.

L'origine de la vision d'un personnage couché doit se situer au niveau de sa tête, et non au centre de son corps.

Prévoir une position d'observation configurable par type de personnage et posture, permettant de définir :

- la hauteur par rapport au sol ;
- le décalage longitudinal ;
- le décalage latéral si nécessaire.

Pour les personnages debout et agenouillés, conserver les positions actuelles.

Pour les personnages couchés, déterminer une valeur expérimentale cohérente avec leur morphologie et leur représentation graphique.

Ne pas utiliser les 420 mm relevés précédemment comme constante universelle.

La position des yeux doit suivre les huit orientations du personnage.

Préserver l'arithmétique exacte, l'indépendance du moteur vis-à-vis de Godot et les règles de non-fuite.

Le client doit représenter le secteur de vision à partir de la position d'observation fournie par le moteur.

Cette évolution prépare la future origine des lignes de tir, sans introduire de mécanique de combat.

## 5. Rotation directe vers une case

Ajouter une commande permettant d'orienter directement le personnage sélectionné vers une case désignée.

Réutiliser les mécanismes de rotation existants de MEC-0007 :

- huit orientations ;
- rotation par le chemin prévu par le moteur ;
- coût proportionnel au nombre de huitièmes de tour ;
- contrôle du volume balayé ;
- refus sans coût en cas d'impossibilité ;
- réévaluation de la perception ;
- révélation des obstacles cachés conformément aux règles adoptées.

Conserver les commandes Z et X.

Distinguer clairement le mode de rotation directe du déplacement, du ciblage terrain et de la rotation de la caméra.

Le choix du raccourci et de la présentation de cette commande est laissé au développeur.

Ne pas modifier la règle actuelle du demi-tour.

## 6. Bandeau d'événements

Revoir la présentation du bandeau d'événements afin qu'il ne masque pas la zone tactique utile.

Conserver :

- les messages du moteur ;
- les événements de découverte ;
- les causes d'interruption ;
- les informations relatives aux ressources ;
- l'accès à l'historique des événements.

Privilégier une intégration compacte dans l'interface existante, éventuellement extensible ou repliable.

Éviter une refonte générale de l'interface.

Vérifier le comportement avec différentes tailles de fenêtre et en plein écran.

## 7. Paramètres expérimentaux confirmés

| Paramètre | Valeur |
|---|---:|
| Portée visuelle | 18 m |
| Champ de vision | 90° |
| Rotation | 1 TU par huitième |
| Hauteur des caisses | 1 300 mm |
| Hauteur des murets | 1 000 mm |
| Hauteur des yeux debout | 1 650 mm |
| Hauteur des yeux agenouillé | 1 050 mm |
| Hauteur des yeux couché | 350 mm |
| Transition de posture simple | 4 TU |
| Transition directe debout/couché | 8 TU |
| Énergie des changements de posture | 0 |

Ces valeurs restent configurables et expérimentales. Elles ne constituent pas un équilibrage définitif.

## 8. Préservation des acquis

Conserver la présentation validée des anciens scénarios, sauf les corrections explicitement autorisées par le présent mandat.

Préserver notamment :

- le mode normal de ciblage ;
- le mode terrain ;
- le raccourci Option ;
- la stabilité du curseur ;
- la sélection des personnages ;
- la direction isométrique ;
- la perception physique ;
- les règles de déplacement ;
- les connaissances propres à chaque camp ;
- l'interruption des déplacements au repérage hostile ;
- la disparition sans trace.

## 9. Vérifications

Concentrer les nouveaux contrôles sur les comportements effectivement modifiés.

Vérifier notamment :

1. La concordance entre représentation, emprise et orientation des personnages couchés.
2. La distinction graphique entre les états couché, inconscient et mort.
3. La position des yeux dans les huit orientations.
4. La perception d'un personnage couché derrière un obstacle.
5. Les différences de perception résultant du déplacement de l'origine de la vision.
6. La rotation directe, son coût et ses refus.
7. L'absence de conflit entre les commandes de rotation, de déplacement et de ciblage.
8. La lisibilité du bandeau d'événements.
9. L'absence de régression et de fuite d'informations.

Adapter uniquement les assertions rendues obsolètes par les nouvelles décisions.

Préserver les intentions des tests existants.

Effectuer une relecture indépendante ciblée et les contrôles habituels du dépôt.

Ne pas multiplier les démonstrateurs, rapports intermédiaires ou campagnes de tests redondantes.

## 10. Documentation

Archiver et indexer le présent mandat.

Mettre à jour MEC-0007 et les décisions concernées, en conservant leur historique.

Compléter le rapport existant :

`docs/reviews/LOT-1T-OBSERVATION-TACTIQUE.md`

Consigner les arbitrages du propriétaire, les choix techniques, les corrections réalisées et les résultats des contrôles.

Actualiser la procédure de validation manuelle du client.

Fournir une procédure courte permettant au propriétaire de valider l'ensemble du LOT-1T avant fusion.

## 11. Publication et restrictions

Autorisation de commit et de push sur la seule branche :

`claude/lot-1t-observation-tactique`

Conserver la PR nº 42 existante.

- Ne pas fusionner.
- Ne pas modifier directement main.
- Ne pas modifier CLAUDE.md.
- Ne pas modifier ni contourner le harnais.
- Ne pas commencer MEC-0008.
- Ne pas implémenter les mécaniques de combat.
- Ne pas engager de refactorisation générale.

Publier les corrections et vérifier l'état effectif de la CI.

Présenter un rapport de clôture concis, puis arrêter les travaux.

L'objectif est que le prochain essai du propriétaire permette de clôturer définitivement le LOT-1T et d'engager le développement du combat.
