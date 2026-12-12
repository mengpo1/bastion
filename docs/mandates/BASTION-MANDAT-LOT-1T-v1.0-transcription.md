BASTION — MANDAT LOT-1T v1.0 — Observation tactique
1. Référence et objectif
Base de développement :
`main` — `0b0fcb97a1e07affa2914e7237ab09ce0cd54298`
Les PR nº 40 et 41 sont fusionnées. I1, I2, I3 et leurs correctifs ergonomiques sont validés.
Le propriétaire valide les cinq paquets A à E présentés pour le LOT-1T.
L'objectif est de produire un incrément jouable réunissant les changements de posture, l'orientation, la perception visuelle tridimensionnelle, les obstacles et la perception physique existante.
La perception physique doit compléter la vision, et non la remplacer.
2. Références
Exploiter prioritairement :

* `docs/reviews/LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md`
* `docs/gameplay/GAMEPLAY-DECISIONS.md`
* les études existantes relatives à OXCE ;
* les acquis fonctionnels et ergonomiques de Kowlting ;
* les principes de développement inscrits dans `CLAUDE.md`.

Ne pas recommencer d'étude générale.
3. Formalisation des décisions
Créer une fiche MEC-0007 consacrée à l'observation tactique, dans le périmètre des décisions validées ci-dessous.
Identifier explicitement les règles provisoires de MEC-0006 remplacées par ce nouvel incrément.
Conserver l'historique des décisions et des validations précédentes.
Consigner également la clôture d'I3 :

* cinq essais fonctionnels satisfaisants ;
* validation du curseur et des deux modes de ciblage ;
* cinq essais du mode terrain satisfaisants, sans observation ;
* conservation de la ligne « Source » dans toutes les batailles ;
* acceptation exceptionnelle des écritures Python précédemment vérifiées, sans autorisation de renouveler cette méthode ;
* report des anomalies ergonomiques mineures restantes ;
* PR nº 41 fusionnée.

Ne pas engager de lot documentaire indépendant pour cette clôture.
4. Paquet A — Organisation
Développer conjointement :

* les changements de posture ;
* les hauteurs d'observation ;
* les lignes de vue 3D ;
* les obstacles de différentes hauteurs ;
* la perception visuelle ;
* la composition avec les sources de connaissance d'I3.

Appliquer les mêmes règles de perception à tous les camps.
Les informations observées sont immédiatement partagées au sein du camp concerné.
Ne pas introduire de communication radio.
Préserver les scénarios techniques d'I3 sans perception visuelle et créer un scénario jouable avec perception visuelle.
Les comportements explicitement remplacés par les nouvelles décisions, notamment le contact initial, doivent évoluer. Ne pas conserver artificiellement deux règles contradictoires pour maintenir d'anciennes assertions.
5. Paquet B — Champ de vision et orientation
Introduire un champ de vision orienté et configurable, dépendant de l'orientation du personnage.
Retenir 90° comme valeur initiale d'expérimentation, et non comme valeur d'équilibrage définitive.
Permettre la rotation volontaire sur place :

* huit orientations ;
* coût configurable en TU ;
* contrôle physique du volume balayé ;
* refus atomique en cas d'impossibilité.

Conserver provisoirement la disparition sans trace d'une unité qui ne bénéficie plus d'aucune source valide de connaissance.
Ne pas introduire de marqueur de dernière position connue dans ce lot.
6. Paquet C — Géométrie
Implémenter des lignes de vue tridimensionnelles, indépendantes du rendu Godot.
La vision prend en compte :

* la position de l'observateur ;
* son orientation ;
* sa hauteur d'observation ;
* sa portée visuelle ;
* la position et le volume de la cible ;
* les obstacles opaques.

Prévoir des hauteurs d'yeux configurables par type de personnage et posture.
Utiliser plusieurs points représentatifs du volume de la cible, selon la solution simple proposée dans le document de conception.
Introduire des obstacles de hauteur variable, notamment des murs pleins, des caisses et des murets.
Un obstacle bas peut masquer un personnage agenouillé sans masquer un personnage debout. La visibilité effective doit découler de la géométrie, et non d'une règle forfaitaire liée à la posture.
Pour ce premier incrément :

* les unités et les corps ne constituent pas des obstacles visuels ;
* le frôlement d'un obstacle ne bloque pas à lui seul la vision ;
* aucun passage visuel artificiel entre deux obstacles jointifs ;
* aucun bonus forfaitaire de couverture ou de précision.

Ces modalités ne constituent pas des choix définitifs pour les futures mécaniques de combat.
Autoriser l'extension ciblée du noyau géométrique nécessaire aux tests de segments 3D contre les obstacles.
Préserver les exigences d'exactitude et de déterminisme. Ne pas étendre sans nécessité le périmètre du noyau, ni introduire de tolérance dans la simulation.
7. Paquet D — Postures
Introduire trois postures :

* debout ;
* agenouillé ;
* couché.

Autoriser les six transitions directes.
Chaque changement de posture :

* constitue une action distincte ;
* consomme les ressources configurées ;
* vérifie l'espace nécessaire ;
* actualise le volume et la hauteur des yeux ;
* actualise la perception.

Un changement impossible est refusé sans coût.
En cas d'obstacle constitué par une unité cachée, appliquer les principes de détection par blocage d'I3, après vérification des ressources.
Conserver l'interdiction de redressement automatique lors d'un ordre de marche.
La marche agenouillée et la reptation restent hors périmètre.
Les coûts de posture et les hauteurs d'observation proposés dans le document de conception constituent des données expérimentales configurables. Ne pas les présenter comme un équilibrage définitif.
8. Paquet E — Composition de la perception
Ajouter la vision comme source de connaissance, en complément des sources existantes d'I3.
Une unité reste visible tant qu'au moins une source valide le justifie.
Réévaluer la perception à l'initialisation et lors des événements physiques pertinents, notamment :

* déplacement ;
* rotation ;
* changement de posture ;
* changement de situation physique affectant la connaissance.

Ne pas recalculer inutilement la perception lors d'une simple sélection.
Contact au repos
Une unité consciente peut détecter une autre unité avec laquelle elle est physiquement en contact, y compris au repos et dès l'initialisation.
Cette décision remplace le mécanisme provisoire relatif au contact initial.
États des observateurs
Les unités mortes ou inconscientes ne produisent ni ne maintiennent d'information par observation ou contact.
Elles restent elles-mêmes susceptibles d'être découvertes par des unités conscientes.
La disparition de leur contribution ne doit pas annuler les autres sources valides.
Découverte pendant la marche
Lorsqu'un nouvel ennemi est découvert visuellement pendant un ordre de marche :

* achever le pas accepté ;
* conserver le coût de ce pas ;
* interrompre les pas suivants ;
* restituer clairement la cause de l'interruption ;
* rendre la main au joueur.

Ne pas interrompre un déplacement pour la seule découverte d'un corps ou d'une unité neutre.
Conserver les règles de refus atomique et de détection physique d'I3.
Non-fuite
Les informations présentées à un camp doivent être limitées à ses connaissances autorisées.
Ne pas exposer les unités inconnues au travers du client, du ciblage, des messages, du journal ou des réponses du moteur.
9. Client Godot
Préserver la direction isométrique inspirée de Kowlting et l'ergonomie validée.
Ajouter les commandes nécessaires :

* changement de posture ;
* rotation volontaire du personnage ;
* représentation lisible des différentes postures ;
* représentation des obstacles de différentes hauteurs ;
* indication des découvertes et des interruptions ;
* source de connaissance « vue ».

Distinguer clairement la rotation de la caméra et celle du personnage.
Préserver les deux modes de ciblage, le curseur stabilisé et le raccourci Option.
Le client consomme les résultats du moteur. Il ne recalcule aucune règle de perception ou de collision.
10. Scénario jouable intégré
Construire une petite situation tactique crédible, et non une accumulation de démonstrateurs indépendants.
Le scénario doit permettre de jouer plusieurs soldats dans un environnement comportant des murs, des obstacles bas et des adversaires initialement inconnus.
Le joueur doit pouvoir :

* avancer vers une zone non observée ;
* découvrir un adversaire à distance ;
* longer un obstacle et découvrir une nouvelle zone ;
* interrompre une marche après le repérage d'un ennemi ;
* s'agenouiller derrière un obstacle ;
* se relever pour améliorer son observation ;
* orienter ses soldats pour surveiller différentes directions ;
* bénéficier des informations observées par les autres soldats ;
* découvrir un corps à distance lorsque les conditions de visibilité le permettent.

La configuration doit rendre l'intérêt tactique des nouvelles mécaniques immédiatement perceptible.
Les contrôleurs Hostile et Neutre restent sans action dans ce lot.
11. Organisation du développement
Appliquer la nouvelle méthode de développement inscrite dans CLAUDE.md.
Lorsque les dépendances le permettent, paralléliser :

* le développement du moteur ;
* le client Godot ;
* les tests d'acceptation ;
* la préparation du scénario.

Définir les contrats d'interface nécessaires avant les travaux concurrents.
Les agents disposent d'une autonomie technique dans le périmètre autorisé.
Éviter les études préparatoires, rapports et tests redondants.
Si nécessaire, organiser le développement en deux tranches techniques internes, sans imposer deux lots documentaires ni deux nouvelles validations fonctionnelles du propriétaire.
12. Exclusions
Ne pas implémenter :

* le combat et les tirs ;
* l'armement ou l'inventaire ;
* les blessures et dégâts ;
* le tir de réaction ;
* l'intelligence artificielle active ;
* les étages et déplacements verticaux ;
* la marche non debout ;
* les portes et fenêtres ;
* la destruction du décor ;
* l'éclairage, la fumée et le camouflage ;
* la radio ;
* la mémoire des dernières positions connues ;
* la découverte progressive du terrain.

Ne pas modifier la direction artistique.
Aucune reprise de code, données ou assets d'OXCE ou de X-COM.
13. Qualité et acceptation
Préserver les tests existants, sauf les assertions directement concernées par les modifications explicites des règles validées.
Justifier précisément ces adaptations, sans affaiblir leur couverture.
Vérifier notamment :

* la découverte à distance en terrain dégagé ;
* l'occultation par un mur ;
* l'effet de la hauteur et des postures ;
* la rotation et le champ de vision ;
* le partage entre unités ;
* le comportement des corps ;
* le contact initial ;
* l'absence de contribution des morts et inconscients ;
* l'interruption des déplacements ;
* la composition des sources de connaissance ;
* la non-fuite ;
* le maintien des acquis ergonomiques ;
* les performances dans des situations tactiques représentatives.

Effectuer une relecture indépendante et des tests proportionnés aux risques.
Exécuter les contrôles habituels du dépôt et du client Godot.
Préserver intégralement le harnais et la CI.
14. Publication
Branche dédiée :
`claude/lot-1t-observation-tactique`
Autorisation de commit et de push sur cette seule branche.
Archiver et indexer le présent mandat.
Publier une PR en brouillon avec la traçabilité de simulation correspondant à MEC-0007.
Fournir un rapport concis comprenant les fonctionnalités réalisées, les contrôles exécutés, les performances mesurées, les limites, les décisions techniques et une procédure de validation manuelle centrée sur le scénario jouable.
Relever les résultats effectifs de la CI.
Ne pas fusionner.
Ne pas modifier CLAUDE.md dans ce mandat.
Ne pas commencer le combat.
Arrêter les travaux après publication du lot.
