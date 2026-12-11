BASTION — LOT-1S — Implémentation I3 : unités cachées, rencontres et connaissance tactique

1. Autorisation et état de référence

J'autorise l'implémentation de la tranche I3 de MEC-0006.

La tranche I2 est validée et clôturée.

La PR nº 39 a été fusionnée dans main :

"9226cf893a3cafd4b31527c0af85b09d374151b7"

Le propriétaire valide :

- les six essais fonctionnels d'I2 ;
- les huit essais graphiques et ergonomiques du correctif ;
- la présentation inspirée de Kowlting comme base de développement ;
- l'arbitrage M2, option B ;
- la règle de sélection et de survol à trois niveaux.

Consigner cette dernière validation dans les documents de suivi du projet.

Cette règle d'interaction concerne les modes actuels de sélection et de déplacement. Elle ne préjuge pas des futures modalités de ciblage, de combat ou d'interaction.

Vérifier origin/main et créer une branche dédiée :

"claude/lot-1s-i3-unites-cachees-perception-physique"

2. Objectif

Permettre au moteur de gérer des unités dont le joueur ignore la présence.

Introduire la séparation effective entre :

- l'état réel du champ de bataille ;
- les informations accessibles au joueur ;
- les informations nouvellement acquises.

Produire un incrément jouable dans le client isométrique existant.

Ne pas ouvrir de nouveau lot d'étude préalable.

3. Références normatives

Appliquer :

- MEC-0003 ;
- MEC-0004 ;
- MEC-0006, comportements M6-C12 à M6-C16 ;
- les invariants de MEC-0006 ;
- les décisions complémentaires du LOT-1Q, section 12 de MEC-0006 ;
- le découpage I3 du LOT-1P, livrable 4, §4 ;
- les principes directeurs de CLAUDE.md, §9.

La section 12 de MEC-0006 prévaut sur les formulations historiques incompatibles.

Utiliser les travaux existants sur OXCE et Kowlting.

Aucune nouvelle étude générale de ces jeux.

Aucune reprise de code, données ou assets d'OXCE.

4. Architecture

Conserver le moteur de marche partagé introduit par I2.

Ne pas créer un deuxième moteur de déplacement.

La planification continue à utiliser exclusivement la vue autorisée du joueur.

L'exécution contrôle les déplacements sur l'état réel.

Supprimer la garde provisoire d'I2 imposant la déclaration de toutes les unités non-Joueur dans les scénarios autorisant la marche.

Conserver les autres validations des scénarios.

Identifier clairement les sources de connaissance, sans introduire prématurément de système général de perception complexe.

Les futures sources d'observation devront pouvoir compléter les sources existantes.

Aucune dépendance de Bastion.Simulation envers Godot.

5. Blocage par une unité cachée — M6-C12

Appliquer les décisions déjà adoptées :

- Un pas impayable en TU ou en énergie ne provoque aucune révélation par blocage, conformément à 1Q-QF1.
- Examiner les portions physiques du déplacement dans leur ordre adopté : rotation préparatoire, translation orthogonale ou branches du passage diagonal retenu.
- Révéler toutes les unités cachées qui bloquent la première portion physiquement bloquée.
- Ne révéler aucune unité qui ne bloque que des portions ultérieures.
- Respecter les règles applicables aux demi-tours.
- Ne pas choisir un autre passage diagonal après le blocage.
- Ne pas recalculer silencieusement le chemin.
- Le pas refusé ne consomme aucune ressource et ne déplace pas l'unité.
- Les pas précédemment acceptés restent acquis.

La modification de connaissance autorisée par M6-C12 constitue un effet distinct de la modification physique et des ressources.

La révélation par obstruction subsiste jusqu'au premier pas accepté de l'unité à l'origine de cette révélation, sauf maintien par une autre source.

Conserver les motifs et l'ordre des contrôles de MEC-0003.

6. Rencontres physiques — M6-C13

Implémenter les rencontres physiques pendant un pas accepté conformément aux décisions existantes.

Prendre en compte :

- les contacts pendant la rotation ;
- les contacts pendant la translation ;
- les contacts à l'arrivée ;
- les contacts d'un instant unique ;
- le contact ou le recouvrement d'un corps traversable.

Un contact limité à l'instant initial ne déclenche aucune révélation, conformément à la décision provisoire 1Q-T2.

Un contact seulement prévu pendant un pas refusé ne déclenche aucune révélation par rencontre.

La révélation seule n'interrompt pas un déplacement accepté.

Restituer les rencontres au moment et au lieu de la portion concernée, conformément à R2.

La présentation peut utiliser une restitution pas à pas des résultats du moteur. Ne pas inventer une durée de visibilité supplémentaire.

7. Composition des connaissances — M6-C14 et M6-C15

Distinguer les quatre sources ou mécanismes adoptés :

1. Déclaration du scénario.
2. Obstruction.
3. Rencontre transitoire.
4. Maintien par contact.

Respecter leur durée et leurs conditions propres.

Une connaissance déclarée persiste tant que la situation de l'unité reste inchangée.

Une unité déjà révélée peut rester visible par le contact d'une autre unité du Joueur.

Le contact maintenu ne révèle pas à lui seul une unité encore cachée.

Lorsque toutes les sources cessent, l'unité disparaît de la vue du joueur sans marqueur de dernière position.

Ne pas introduire de mémoire individuelle ou collective supplémentaire.

Les informations révélées sont accessibles au camp Joueur selon les règles provisoires de MEC-0006.

Une unité consciente nouvellement connue doit être prise en compte dans les planifications ultérieures.

Ne pas modifier un chemin déjà engagé en dehors des règles d'arrêt adoptées.

8. Confidentialité de l'état tactique — M6-C16

Vérifier qu'une unité inconnue ne peut pas être détectée indirectement par :

- la zone atteignable ;
- le chemin proposé ;
- le passage diagonal choisi ;
- les réponses aux commandes ;
- les motifs de refus non autorisés ;
- les événements publics ;
- le journal ;
- le rendu ;
- le survol et la sélection.

Une commande visant une unité cachée doit recevoir la même réponse qu'une commande visant une unité inexistante, sauf révélation expressément autorisée.

Le client ne doit jamais disposer des données cachées pour effectuer ses propres décisions de présentation.

Conserver les distinctions internes nécessaires sans les exposer au joueur.

9. Géométrie

Autoriser l'intégration limitée des fonctions suivantes :

- "ContactGeometry.Classify" pour les contacts au repos ;
- "ContactGeometry.Translate" pour les chevauchements et les contacts en translation, notamment T_o, T_∩ et T_c ;
- "ContactGeometry.RotationOverlaps" pour les blocages en rotation ;
- "ContactGeometry.RotationContacts" pour les contacts en rotation sans chevauchement, dans son domaine validé.

Lever D5 uniquement pour les usages prévus par I3.

Conserver l'arithmétique exacte, les domaines de validité documentés et l'absence de tolérance dans les décisions du moteur.

La classe 5 reste exclue.

Vérifier que les préfiltres géométriques distinguent correctement chevauchement et contact. Un préfiltre conçu pour exclure les chevauchements ne doit pas éliminer les contacts tangents pertinents.

Ne pas modifier les règles géométriques adoptées.

10. Articulation avec le futur système de perception

La détection physique d'I3 n'est pas le système définitif de perception de Bastion.

Un ennemi ou un corps doit ultérieurement pouvoir être découvert à distance par observation visuelle.

La perception visuelle dépendra notamment des postures, des hauteurs d'observation, des obstacles et de l'environnement, selon les décisions qui seront adoptées.

Ne pas implémenter ces fonctionnalités dans I3.

Ne pas transformer les limitations provisoires actuelles en règles permanentes.

Préserver la possibilité de composer les futures sources de perception avec les connaissances déjà acquises.

Ne pas multiplier les abstractions uniquement pour anticiper ces fonctionnalités.

11. Client Godot

Conserver la représentation isométrique et l'ergonomie inspirées de Kowlting, validées par le propriétaire.

Préserver :

- la fenêtre redimensionnable ;
- le plein écran ;
- le zoom ;
- la rotation et le déplacement de la vue ;
- le bandeau inférieur ;
- le bouton de fin de tour ;
- les interactions validées ;
- la règle à trois niveaux.

Afficher les unités révélées selon les résultats de la simulation.

Restituer clairement les rencontres, les interruptions et les disparitions.

Ne pas afficher les positions inconnues ou leurs identifiants dans l'interface ordinaire.

Le débogage ne doit pas compromettre la vue normale du joueur.

Fournir un scénario de test I3 accessible depuis le client existant.

Ne pas engager de nouvelle refonte graphique.

12. Tests et acceptation

Appliquer les critères I3 du LOT-1P, livrable 4, §4, ainsi que les décisions complémentaires du LOT-1Q.

Conserver notamment :

- CT-01, CT-04, CT-07 à CT-13 ;
- TJ-25 et TJ-26 pour les occupants cachés ;
- les critères T1K affectés à I3 ;
- les cas PA1 constructibles ;
- les oracles O3, O4 et O6 ;
- la parité avec MEC-0003 ;
- les contrôles de non-régression d'I1 et I2.

Respecter les exclusions et les restrictions de constructibilité documentées. Ne pas fabriquer artificiellement un cas géométriquement impossible.

Adapter les attendus historiques concernant l'insuffisance d'énergie à 1Q-QF1.

Les principaux comportements à démontrer sont :

1. Une unité cachée ne modifie pas la zone atteignable avant sa révélation.
2. Un bloqueur caché est révélé lors d'un déplacement interrompu selon les règles adoptées.
3. Le pas refusé ne coûte aucune ressource.
4. Un pas impayable ne révèle aucune unité par blocage.
5. Les révélations concernent uniquement la première portion bloquée.
6. La sélection et le changement de tour ne suppriment pas prématurément une connaissance.
7. Une rencontre physique pendant un pas accepté est restituée correctement.
8. Un corps caché peut être révélé sans interrompre une marche autorisée.
9. Une seconde unité peut maintenir une connaissance par contact.
10. Une connaissance disparaît lorsqu'aucune source ne subsiste.
11. Les connaissances déclarées restent indépendantes des autres sources.
12. Le client ne divulgue aucune unité cachée.

Relever les résultats de référence avant modification : le dernier état livré rapporte 329 tests .NET, 75 tests du harnais et 224 contrôles fumée.

Les revérifier sur origin/main.

Ne pas multiplier les tests redondants. Conserver une couverture suffisante des critères adoptés.

Mesurer les durées des contrôles et les performances utiles au joueur.

13. Périmètre technique

Autoriser les modifications nécessaires dans :

- "src/Bastion.Simulation/Battle/" ;
- "Movement/MovementModel.cs", dans la mesure nécessaire à la restitution des contrôles réels d'un pas ;
- les tests de bataille ;
- le client Godot, pour la consommation et la présentation des résultats d'I3 ;
- le README du client ;
- les mandats et leur index ;
- les rapports de fin de lot et de relecture.

Préserver les contrats publics et les comportements existants de MEC-0003 et MEC-0004.

Ne modifier aucun test de simulation existant.

Les anciens contrôles du client peuvent être adaptés uniquement si une évolution de l'interface l'exige, sans perte de couverture.

Ne pas modifier le noyau géométrique existant, le harnais, CLAUDE.md, les workflows ou les règles adoptées sans autorisation distincte.

Toute extension indispensable du périmètre doit être justifiée avant exécution.

14. Exclusions

Ne pas implémenter :

- la perception visuelle ;
- la détection sonore ;
- les communications et la radio ;
- les changements de posture ;
- les déplacements entre étages ;
- les combats et réactions ;
- l'intelligence artificielle active ;
- les mémoires de positions adverses ;
- les événements pendant un pas déjà engagé ;
- les nouvelles conditions de victoire ou de défaite ;
- les comportements hors du périmètre accepté de MEC-0006.

MEC-0005 reste reportée dans son ensemble.

15. Organisation

Appliquer les principes de CLAUDE.md.

Conserver la séparation entre producteur, auteur des tests d'acceptation et relecteur indépendant.

Concentrer les efforts sur les interactions significatives pour le jeu.

Résoudre les détails techniques dans le périmètre autorisé.

Ne solliciter le propriétaire que lorsqu'une contradiction normative, une décision structurante de gameplay ou une extension indispensable du périmètre l'exige.

Ne pas engager de nouveau lot préparatoire.

16. Publication

J'autorise :

- l'archivage du mandat ;
- la création de la branche dédiée ;
- les modifications prévues ;
- les commits et le push sur cette seule branche ;
- l'ouverture d'une PR en brouillon.

Ligne de traçabilité :

Traçabilité simulation : MEC-0006 — tranche I3 : unités cachées, blocages, rencontres physiques, composition des connaissances, non-fuite et intégration du noyau exact jusqu'à la classe 4

Aucune fusion.

Aucune écriture directe sur main.

Aucune suppression de branche.

Exécuter les contrôles habituels et relever les résultats effectifs de la CI.

Fournir le lien de la PR, le SHA, les rapports et les captures du scénario.

17. Validation manuelle

Fournir une procédure courte permettant au propriétaire :

- de déplacer ses soldats dans une zone contenant des unités inconnues ;
- de découvrir un bloqueur ;
- de constater l'interruption du déplacement ;
- de vérifier les ressources restantes ;
- de découvrir un corps traversable ;
- d'observer le maintien et la disparition des unités révélées ;
- de vérifier que l'ergonomie isométrique reste satisfaisante.

Distinguer les commandes réellement exécutées sous Linux et macOS des commandes proposées.

Arrêter les travaux après publication.

Ne pas commencer le lot suivant.
