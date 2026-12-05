BASTION — LOT-1R — Implémentation I2 : déplacements multi-unités
1. Autorisation et état de référence
J'autorise l'implémentation de la tranche I2 de MEC-0006.
La tranche I1 est validée.
Les six essais manuels du propriétaire sont satisfaisants :

* affichage ;
* sélection ;
* fin de tour ;
* suspensions ;
* réinitialisation ;
* ergonomie générale.

Consigner ces résultats comme déclarations du propriétaire, distinctes des contrôles automatisés.
Les PR suivantes ont été fusionnées par l'orchestrateur :

* PR nº 37 : principes directeurs de Bastion ;
* PR nº 38 : implémentation I1.

Commit de fusion de la PR nº 37 :
`9016b888f7da7c8410d5839888835fa5a8107d5f`
Commit de fusion de la PR nº 38 :
`9d02c8ae674991df98867412ac48ec4660fb17d4`
Vérifier origin/main avant toute modification.
Créer la branche dédiée :
`claude/lot-1r-i2-deplacements-multi-unites`
2. Objectif fonctionnel
Produire un prototype multi-unités jouable permettant au propriétaire de sélectionner et déplacer librement plusieurs soldats, gérer leurs ressources et enchaîner les tours.
Ce lot doit produire un résultat directement testable dans Godot.
Ne pas créer de nouveau lot documentaire préalable.
Appliquer le §9 de CLAUDE.md et les principes directeurs désormais présents dans main.
3. Références et règles applicables
Consulter les documents déjà présents :

* MEC-0003 : marche ;
* MEC-0004 : ressources et tours ;
* MEC-0006 : premier incrément multi-unités ;
* LOT-1P, livrable 4, §3 : découpage I2 ;
* LOT-1Q : implémentation I1 ;
* études existantes d'OXCE et de Kowlting ;
* décisions complémentaires 1Q-T1, 1Q-T2, 1Q-A10.3 et 1Q-QF1.

Référence OXCE figée :
`441cae1b071d249d40a223858cb6bd07fd5d791b`
Réutiliser les études existantes.
Ne pas recommencer une analyse générale d'OXCE ou de Kowlting.
Ne reprendre aucun code, aucune donnée ni aucun asset d'OXCE.
Aucune modification de gameplay non autorisée.
4. Architecture et réutilisation
Je privilégie la voie (b) du découpage I2 : refactorisation interne minimale permettant de partager les mécanismes de marche existants entre le prototype mono-unité et la bataille multi-unités.
J'autorise explicitement, si nécessaire, les modifications internes de :

* `src/Bastion.Simulation/Movement/PathSearch.cs` ;
* `src/Bastion.Simulation/Movement/MovementModel.cs`.

Préserver leurs contrats publics et leurs comportements existants.
Éviter de dupliquer durablement la recherche de chemin, le calcul des coûts et la sélection des passages.
La voie (a), sans modification du moteur existant, reste acceptable si l'agent démontre qu'elle est plus simple et n'introduit pas de duplication significative.
Justifier brièvement le choix retenu dans le rapport. Ne pas ouvrir une étude d'architecture distincte.
Maintenir l'indépendance de Bastion.Simulation vis-à-vis de Godot.
Préserver l'état de bataille distinct de TurnState.
5. Fonctionnalités I2
Implémenter les comportements M6-C09 à M6-C11 de MEC-0006 et le périmètre I2 défini dans le LOT-1P.
5.1 Sélection et déplacement
Permettre au joueur :

* de sélectionner librement une unité apte de son camp ;
* de consulter sa zone atteignable ;
* de choisir une destination valide ;
* d'exécuter le déplacement ;
* de changer d'unité ;
* de terminer sa phase et de reprendre les déplacements au tour suivant.

La sélection ne consomme aucune ressource.
Les déplacements respectent les restrictions de posture déjà adoptées.
Aucun redressement automatique.
5.2 Zone et recherche de chemin
Réutiliser les règles adoptées de MEC-0003 concernant :

* les huit directions ;
* les rotations ;
* les passages diagonaux ;
* les obstacles ;
* les coûts ;
* les critères de choix des chemins G4 et Q4.16.

Prendre en compte les emprises réelles des unités conscientes connues.
Conserver la traversabilité des corps morts ou inconscients conformément à ARB-B.
Ne pas introduire de restriction artificielle des dimensions des unités.
5.3 Exécution et ressources
Exécuter les déplacements pas à pas.
Respecter les passages retenus lors de la planification.
Ne pas recalculer silencieusement le chemin en cours d'exécution.
Vérifier les conditions physiques et les ressources conformément aux règles adoptées.
Un pas refusé ne modifie pas l'état et ne consomme aucune ressource.
Les pas précédemment acceptés conservent leurs effets et leurs coûts.
Les coûts sont calculés par le moteur, jamais par le client.
5.4 Garde provisoire d'I2
Conserver la garde d'incrément définie dans le LOT-1P.
Un scénario autorisant la marche doit déclarer connues du Joueur toutes les unités non-Joueur.
Les scénarios I1 sans barème de marche peuvent conserver leurs unités cachées.
Cette restriction est provisoire et disparaîtra en I3.
Ne pas l'introduire dans les règles définitives de perception.
Ne pas implémenter les révélations physiques dans I2.
6. Intégration du noyau géométrique
Autoriser la levée de D5 uniquement pour les fonctions nécessaires à I2 :

* fonctions de classe 1 déjà intégrées en I1 ;
* `ContactGeometry.Translate`, pour les contrôles de chevauchement de classe 2 ;
* `ContactGeometry.RotationOverlaps`, classe 3.

Conserver le noyau interne.
Maintenir l'arithmétique exacte et l'absence de tolérance dans les décisions de simulation.
Ne pas intégrer les mécanismes de révélation par contact de classe 4.
La classe 5 reste exclue.
7. Client Godot et expérience du joueur
Faire évoluer la scène de bataille existante.
Le joueur doit pouvoir observer directement :

* l'unité sélectionnée ;
* sa position et son orientation ;
* sa zone atteignable ;
* le déplacement exécuté ;
* ses TU et son énergie restantes ;
* les éventuels refus ;
* le tour et la phase.

Réutiliser les conventions d'interaction déjà validées et les enseignements de Kowlting.
Privilégier la lisibilité et la simplicité.
Ne pas développer une interface graphique définitive à ce stade.
Conserver les scénarios précédents et les commandes de réinitialisation.
8. Préparation de la transition isométrique
Le propriétaire confirme que l'évolution de Bastion doit prendre en compte la représentation tactique isométrique d'OXCE.
La vue du dessus actuelle reste un instrument de validation temporaire.
Consulter les décisions et études existantes concernant :

* la représentation isométrique ou 2.5D ;
* les dimensions physiques ;
* les niveaux et les hauteurs ;
* les emprises ;
* les obstacles ;
* la perception tridimensionnelle.

Ne pas recommencer ces études.
Dans I2 :

* ne pas introduire de dépendance du moteur envers les coordonnées écran ;
* ne pas coupler la recherche de chemin au rendu graphique ;
* conserver la distinction entre coordonnées tactiques, volumes physiques et projection visuelle ;
* éviter toute sophistication du rendu 2D qui compliquerait sa future évolution.

Ne pas implémenter les étages, la caméra isométrique, la perception visuelle tridimensionnelle ou une nouvelle architecture graphique complète dans ce lot.
Ne pas inventer de nouvelles abstractions uniquement pour anticiper ces fonctionnalités.
Consigner brièvement les éventuels points d'adaptation identifiés pour le futur client isométrique.
9. Périmètre des modifications
Autoriser :

* `src/Bastion.Simulation/Battle/` ;
* les deux fichiers de Movement explicitement autorisés au §4 ;
* `tests/Bastion.Simulation.Tests/Battle/` ;
* `BattleScene.cs`, `BattleScenarios.cs`, `BattleSmokeTest.cs` ;
* `Battle.tscn` si nécessaire à l'interaction ;
* les fichiers UID nécessaires générés par Godot ;
* le README du client ;
* l'archivage du mandat et son index ;
* les rapports de fin de lot et de relecture.

Les tests existants restent inchangés.
Aucune modification du harnais, des workflows, de CLAUDE.md ou des règles de gameplay adoptées.
Toute extension réellement nécessaire du périmètre doit être justifiée et autorisée.
10. Tests et critères d'acceptation
Appliquer les critères I2 du LOT-1P, livrable 4, §3.
Conserver notamment :

* CT-01, CT-04, CT-06, CT-08, CT-09, CT-10, CT-11, CT-12 et CT-13 ;
* la parité complète A-3 avec MEC-0003 ;
* les essais T01 à T29 et RL01/RL02 applicables ;
* les oracles O3, O5 et O7 ;
* les critères TJ et T1K associés à I2 ;
* les contrôles de non-régression d'I1 ;
* le contrôle fumée Godot.

Relever la base réelle avant modification : le dernier état validé comprend 232 tests .NET, 75 tests du harnais et 153 lignes SMOKE OK.
Ces chiffres doivent être revérifiés sur origin/main.
Les tests doivent notamment vérifier les comportements suivants :

1. Déplacement et alternance entre plusieurs soldats.
2. Respect des ressources individuelles.
3. Contournement des obstacles et unités conscientes.
4. Traversée des corps.
5. Gestion des grandes emprises.
6. Rotations et déplacements diagonaux.
7. Refus de déplacement incompatible avec la posture.
8. Absence de consommation pour un pas refusé.
9. Récupération des ressources et reprise du déplacement.
10. Conservation des comportements des anciens scénarios.

Mutualiser les scénarios de test lorsque plusieurs critères peuvent être couverts sans perte de couverture.
Ne pas multiplier artificiellement les tests.
Mesurer et consigner les durées des contrôles.
11. Organisation
Conserver la séparation des responsabilités entre :

* coordinateur ;
* producteur ;
* auteur des tests d'acceptation ;
* relecteur indépendant.

Appliquer une relecture proportionnée aux risques.
Les agents résolvent les détails techniques dans le périmètre autorisé.
Ne solliciter le propriétaire que pour une décision fonctionnelle significative, une contradiction normative ou un dépassement nécessaire du périmètre.
Ne pas ouvrir de nouvelle succession de lots préparatoires.
12. Exclusions
Ne pas implémenter :

* I3 ;
* la révélation des unités cachées ;
* les changements de posture ;
* les combats ;
* l'IA tactique ;
* la communication radio ;
* la perception visuelle ;
* les déplacements entre étages ;
* la transition graphique isométrique complète.

Ces fonctionnalités doivent rester compatibles avec l'architecture retenue, sans être développées prématurément.
13. Publication
J'autorise :

* l'archivage et l'indexation du mandat ;
* la création de la branche dédiée ;
* les modifications prévues ;
* les commits sur cette branche ;
* le push sur cette branche ;
* l'ouverture d'une PR en brouillon.

Appliquer la traçabilité MEC-0006 conformément au harnais.
Aucune fusion.
Aucune modification directe de main.
Aucune suppression de branche.
Relever les résultats effectifs de la CI.
Fournir le lien de la PR, le SHA, le rapport de fin de lot et les résultats des contrôles.
14. Validation manuelle
Fournir les commandes de lancement sous Linux et macOS, en distinguant les commandes réellement testées.
Préparer un scénario permettant au propriétaire de déplacer plusieurs soldats, contourner un obstacle, traverser un corps, gérer ses ressources et enchaîner les tours.
Fournir une procédure courte, centrée sur les comportements visibles et l'ergonomie.
Le but est de permettre un véritable essai tactique du prototype, et pas uniquement une vérification des composants internes.
Arrêter les travaux après publication.
Ne pas commencer I3 sans mandat distinct.
