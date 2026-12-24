BASTION — Autorisation LOT-1W-P-1 v1.0

Je valide intégralement le mandat proposé, y compris le §2.2 relatif à l'initialisation des unités penchées dans les situations synthétiques de test.

J'autorise le lancement de P-1 dès confirmation de la CI verte de main.

Respecter strictement le périmètre, les dix critères d'acceptation et la relecture indépendante.

Arrêt à la livraison. Aucun push, aucune fusion, aucun lancement de P-2 sans autorisation distincte.

BASTION — Projet de mandat LOT-1W-P-1 v1.0
Fondations de la prise d'angle : état et géométrie de simulation
Statut : PROPOSÉ — non autorisé à l'implémentation. Ce document ne constitue pas un ordre de lancement. Il deviendra exécutable uniquement si le propriétaire valide son contenu, notamment le §2.2, et autorise explicitement le lancement. Le push et l'ouverture d'une PR demanderont également une autorisation explicite, si elle n'est pas donnée dans le message de lancement. Aucune fusion n'est autorisée.
1. Références, objectif et prérequis
- Dépôt : mengpo1/bastion.
- Base de référence : main après fusion de la PR 57, commit d1c1548a6f81469fb6711e7c7cfb2cea1a72504c. La CI post-fusion (run 51589634858) était en cours lors de la préparation du projet ; confirmer son succès et l'absence de changement de base affectant le lot avant tout démarrage.
- Règles permanentes : CLAUDE.md.
- Source normative : docs/gameplay/GAMEPLAY-DECISIONS.md, MEC-0010, en particulier M10-C01 à M10-C04, M10-I01 à M10-I03 et M10-I05 à M10-I06, sections 5, 6, 8 et 9 ; annotations de MEC-0007 et MEC-0008. Respecter les règles plus récentes de T1b (M8-C15, M8-C16, M8-C23) et T4a (M8-C18 à M8-C22, T4A-R1 et T4A-CLO-01).
- Sources non normatives : docs/reviews/PRISE-ANGLE-PLAN-IMPLEMENTATION.md (§2 P-1, §3 et §4) et docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION.md v2, expériences E-01 à E-08 et relectures. La fiche et ses annotations prévalent, notamment sur les coûts ou l'ordre devenus historiques dans l'étude.
T1, T1b, T4a et R1 sont déjà intégrés. L'objectif de P-1 est de disposer d'un état de penché et d'une représentation exacte et commune du corps penché, réellement consommée par le moteur, sans rendre le penché commandable en jeu. Le retour jouable sera préparé par P-2, P-3 et P-4 sous mandats distincts.
2. Périmètre
2.1 État et profils (M10-C01 à C03)
- État neutre, penché à gauche, penché à droite, relativement à l'orientation de l'unité. Par défaut : neutre, y compris toutes les unités des scénarios existants.
- États penchés uniquement debout et à genou et avec paramètres de profil adaptés. Couché et profil sans paramètres de penché restent neutres ; ne pas accepter de données incohérentes en silence.
- Paramètres de profil de la partie haute et amplitude latérale de l'œil, par posture ; origine du tir distincte comme donnée géométrique de l'observation, mais de même valeur conformément à PA-3, en état neutre comme penché. Pas de nouvelle règle permettant leur divergence.
- Conserver les anciens profils valides et les comportements neutres ; aucune obligation générale de prise en charge du penché pour tous les profils. Respecter les contrôles d'intériorité de l'œil existants, étendus au volume composite. Pas d'ajout d'un motif de refus de profil fondé sur le débord de la partie haute : M10-I06 fixe un critère des paramètres expérimentaux, non une nouvelle règle de validité générale.
- Conserver les invariants d'immuabilité des données de bataille et de profils.
2.2 Proposition soumise au propriétaire : initialisation destinée aux essais
Pour pouvoir tester P-1 sans anticiper les commandes de P-2, autoriser la construction contrôlée d'états déjà penchés uniquement dans des fixtures et batailles synthétiques d'acceptation. Utiliser les API réelles de production de l'état et de la géométrie ; ne pas faire une géométrie de test parallèle ni contourner les validations du moteur.

Ne pas ajouter d'unité initialement penchée à un scénario livré/accessible au joueur, même alliée, dans P-1 ; aucun scénario client supplémentaire ni commande cachée. Des états préconstruits des deux camps peuvent être utilisés dans les tests pour vérifier la géométrie et le cloisonnement, sans autoriser le penché des Hostiles en jeu avant T2. Si une initialisation publiquement accessible à des scénarios jouables est jugée indispensable, arrêter ce point et soumettre le besoin au propriétaire. La règle des scénarios jouables pourra être traitée dans P-4 si nécessaire.
2.3 Représentation géométrique commune (M10-C02 à C04, I02, I03, C1)
Conserver un seul modèle géométrique autoritatif du corps, établi depuis case, orientation, posture, état du penché et paramètres du profil. Les noms et les structures concrètes relèvent du développeur. Réutiliser les noyaux exacts existants ; éviter les duplications, refontes générales ou abstractions non justifiées.
- Partie basse : volume de posture inchangé jusqu'au bas de la partie haute ; partie haute : prisme de dimensions du profil décalé latéralement du côté demandé. Les deux parties déterminent le volume réel.
- Collisions en plan : union exacte des emprises des deux parties, non boîte englobante ni enveloppe convexe. Appliquer les règles existantes de contact admis, de chevauchement intérieur, d'obstruction, de rencontre et de traversabilité des corps. Les unités couchées conscientes peuvent bloquer en plan même si leurs volumes n'intersecteraient pas la partie haute en 3D.
- La perception lit l'œil et les points visés de ce modèle. Centre à mi-hauteur inchangé ; centre et quatre coins du dessus sur la partie haute décalée.
- L'exposition lit l'œil du tireur et les 18 points de la cible. Les tranches hautes suivent la partie haute ; les autres restent inchangées. Respecter le plan médian et l'ancrage des trois postures, y compris le couché neutre.
- La désignation/sélection côté moteur, là où elle existe, consomme les mêmes données. Préparer les données géométriques accessibles au futur rendu, sans développer le rendu ni la sélection du client en P-1.
- Les mouvements, collisions et observations d'unités neutres face à un corps penché dans les fixtures doivent lire son véritable volume composite. Ne pas anticiper les comportements de déplacement, de rotation, de tir avec rotation ou de changement de posture d'une unité penchée, qui relèvent de P-2.
- Toute décision géométrique reste exacte dans ℚ(√2), sans dépendance d'une approximation flottante ni tolérance nouvelle. Ne pas changer le flux des tirages.
2.4 Paramètres initiaux approuvés (MEC-0010 §5)
Ne pas ajuster ces valeurs à l'initiative du développeur. Dimensions en mm.
Paramètre	Debout	À genou
Décalage latéral de l'œil	600	600
Hauteur de l'œil (inchangée)	1 650	1 050
Bas de la partie haute	1 200	800
Largeur et profondeur du haut du corps	600 × 600	600 × 600
Décalage latéral du haut du corps	450	450
Hauteurs des points d'exposition décalés	1 350 et 1 650	900 et 1 100
Positions des trois points hauts depuis l'axe, côté penché	250, 450, 650	250, 450, 650
La hauteur de l'œil ne change pas avec le penché. Aucune modification du reste du profil de fantassin, des armes, de la précision ou des coûts de TU. Les coûts de penché validés (2/2/4 TU) restent hors implémentation P-1.
2.5 Données publiées et cloisonnement
Le modèle doit permettre une représentation géométrique cohérente des unités connues par le camp, sans révéler leur profil privé. Fournir l'état et les données de volume/œil nécessaires à la reconstruction de la géométrie connue, via le contrat de vue existant, non l'état global autoritaire.

Dans la mémoire de phase de T1b, utiliser les données géométriques observées et mémorisées, jamais l'état réel ultérieur d'une unité seulement mémorisée (M8-C16, annotation de M10-C09). Aucune information supplémentaire sur une unité inconnue ; ne pas introduire la dernière position connue de T2. Préparer et tester le stockage/la projection de l'état penché dans ces structures ; les changements de connaissance provoqués par les commandes, les événements et les déclencheurs sont réservés à P-2. Ne prendre aucune décision nouvelle sur le caractère public de l'amplitude ennemie en T2.
3. Critères d'acceptation de P-1
Les tests s'exécutent contre l'API du moteur réelle. Oracles d'observation et d'exposition indépendants étendus à partir des oracles existants ; pas de réutilisation de la nouvelle construction géométrique, de son repère ni de ses résultats pour calculer l'attendu. L'étude fournit des références, pas du code à copier. Les tests sont écrits par un agent distinct du développeur à partir des règles. Exécuter également les tests existants sans modifier ni désactiver leurs assertions.
ID	Contrôle obligatoire
P1-A01	État neutre par défaut et invariants d'état/profil ; construction de fixtures penchées valides et refus des états incohérents ; compatibilité des profils et scénarios anciens.
P1-A02	Dans les huit orientations, des deux côtés et pour les deux postures autorisées : prismes, emprises, œil, origine de tir, points visés et chacun des 18 points d'exposition comparés exactement aux attendus indépendants ; partie haute dans la case pour le profil expérimental. Vérifier la réflexion gauche/droite.
P1-A03	Collisions et sélection : union exacte, cas qui distinguent l'union d'une boîte englobante ; contacts admissibles et chevauchements bloquants, notamment murs d'arête, angles diagonaux et voisin couché conscient ; conserver les règles concernant les corps. Reproduire les 24 conflits en plan sur 960 configurations valides du protocole E-04, en distinguant les conflits statiques des futurs refus de commande.
P1-A04	Cas A : P3 en (5,5) au coin de la ferme vers H3, reproduire 10/18 debout à 600 mm ; contrôles aux limites 548 mm (vue par un coin), 561/562, 576/577 et 592/593 mm (0→6→8→10/18). Paramètres de variation confinés aux tests, pas à l'équilibrage. Distinction vue/exposition ; à genou, 8/18 à 600 mm selon E-03.
P1-A05	Cas B : P4 à genou derrière sa caisse, 0/18 penché ou non. Cas C : exposition réciproque H3 vers P3 penché, 2/18 debout et à genou avec le volume validé. Il s'agit d'une mesure d'exposition, pas d'un test d'action de riposte exécutée.
P1-A06	Muret original de 1 000 mm (E-02) : soldat en (13,1) à genou vers Hostile debout en (14,5), 9/18 et 3/18 dans le sens inverse ; vérifier que le tireur debout est exposé à 9/18 au lieu de 3/18 à genou. Conserver les références couchées.
P1-A07	Généralisation C6 : bâtiments, caisses, murets, murs d'arêtes, obstacles jointifs, orientations orthogonales et diagonales ; cibles debout, à genou, couchées ; plusieurs cartes déterministes. Égalité moteur/oracle pour vues et expositions. Vérifier les deux exigences de M8-C04, dont l'exposition d'au moins une partie de la tête quand l'œil dépasse d'un abri, sur les situations pertinentes. Rapporter tous les contre-exemples au lieu d'ajuster les valeurs ou de sélectionner seulement les cas favorables.
P1-A08	C1 : démontrer que les consommateurs du moteur partagent la géométrie autoritative. Des tests discriminants doivent échouer si un consommateur réutilise le volume/œil/grille neutre là où l'état penché s'impose. Documenter les données destinées au futur client, sans affirmer que le rendu P-3 est déjà vérifié.
P1-A09	C5 et M8-C16 : tests jumeaux sur état penché inconnu, non-divulgation en vue et aperçu, conservation de l'état mémorisé autorisé dans les fixtures, distinction entre volume réel et géométrie connue. Aucun suivi omniscient.
P1-A10	Non-régression : scénarios existants neutres inchangés, tests de T1, T1b, T4a-R1 et mécaniques antérieures tous verts ; contrôle des performances existant (CombatPerformanceTests), déterminisme, compilation client et contrôle fumée. Aucun nouveau tirage lié au penché neutre.
Comparer les comptes géométriques de l'étude, plutôt que réutiliser ses pourcentages de tir anciens (T1b a depuis changé la précision). Les critères ne sont pas une preuve mathématique universelle de la réciprocité : détailler la couverture observée, ses limites et toute divergence avec l'étude et avec MEC-0010.

Qualité : mutations ciblées et temporaires hors commit, par exemple inversion du côté, oubli du décalage d'un point haut, emprise englobante ou lecture de l'état réel d'un ennemi seulement mémorisé. Expliquer tout mutant survivant. Ne pas neutraliser les contrôles.
4. Organisation, vérifications et rapports
- Coordinateur et développeur : Claude Code Opus 5.6 si disponible dans la session ; effort élevé recommandé si réglable. Consigner le modèle réellement utilisé et le niveau d'effort si observable, sinon le signaler. Ne pas inventer une attribution de modèle.
- Mettre en parallèle, quand les dépendances le permettent et les contrats sont définis, la simulation et les tests d'acceptation indépendants ; relecture indépendante du diff final, lecture seule. Contre-vérifier les corrections éventuelles. Simple organisation selon CLAUDE.md §10, sans nouveau harnais ni outillage permanent.
- Au lancement autorisé : git fetch origin main, vérifier les prérequis, partir de main à jour sur une branche dédiée proposée claude/lot-1w-p-1-geometrie, ou branche imposée par la session (le signaler). Archiver l'original du présent mandat et l'autorisation de lancement selon le protocole documentaire du dépôt, avec empreintes SHA-256 et index.
- Vérifications : commandes réelles de compilation, tests .NET, format, tests de hooks, contrôle fumée Godot, performances, et CI réelle sur la tête publiée. Relever les écarts éventuels de temps par rapport à la base sans affirmer une conformité de performance non mesurée.
- Rapport docs/reviews/LOT-1W-P1-EXECUTION.md : fichiers, contrat géométrique, correspondance P1-A01 à A10 et règles, résultat des tests/mesures et mutations, non-régression, relecture et contre-vérification, limites, questions ouvertes. Joindre les preuves utiles et le contrat d'interface de P-2/P-3. Pas de réception graphique de la prise d'angle annoncée sur P-1 ; le moteur est réceptionné sur ses preuves, les commandes et l'affichage seront essayés après les lots dédiés.
- Ligne de traçabilité dans la description de la PR, seule sur sa ligne :
Traçabilité simulation : MEC-0010 — P-1, état et géométrie commune du penché (M10-C01 à M10-C04), sans commande ni changement de gameplay des scénarios existants.
5. Exclusions et conditions d'arrêt
Aucune commande de penché, redressement ou changement de côté ; aucun changement d'ordre de marche, de posture, de rotation ou de tir composé pour une unité penchée ; aucun événement de penché ou déclencheur de riposte ajouté (P-2). Aucun développement du client Godot, des touches, de l'interface, de l'aperçu géométrique ni du scénario jouable (P-3/P-4). Aucun penché Hostile en jeu, IA, T2/P-5, overwatch, caractéristiques Réactions, réserve du joueur, nouvelles règles, équilibrage, armement, collisions en volume ou changement de harnais. Aucune reprise de code, données ou assets d'OXCE/X-COM.

Ne pas modifier les règles du registre ni annoter P-1 comme intégré avant réception et fusion. Ne pas travailler directement sur main. Ne pas rebaser, forcer un push ou supprimer une branche. Si les critères nécessitent une nouvelle décision fonctionnelle, la soumettre au propriétaire ; ne pas modifier la règle pour faire réussir les tests. Poursuivre les travaux indépendants autorisés seulement.

Une fois le lot autorisé et achevé, commettre et remettre le rapport pour examen ; publier la branche et ouvrir une PR en brouillon seulement si le propriétaire a autorisé le push. Arrêt à la livraison, sans fusion, sans lancement automatique de P-2 ou des autres lots.
