# BASTION — MANDAT LOT-1W v1.0 — MEC-0008 / T1 : premier échange de tirs

## 1. Configuration IA

| Mission | model | effort |
|---|---|---|
| Coordination | opus | xhigh |
| Architecture et simulation | opus | xhigh |
| Géométrie de l'exposition | opus | xhigh |
| Client Godot | sonnet | high |
| Scénario jouable | sonnet | high |
| Tests d'acceptation indépendants | opus | high |
| Relecture indépendante | opus | max |
| Documentation | sonnet | medium |
| Git | sonnet | low |

Utiliser les paramètres natifs effectivement disponibles.

Adapter les ressources IA à la complexité des travaux. Signaler les substitutions et les limitations d'observation uniquement dans le bilan de session.

Paralléliser les tâches indépendantes après définition de leurs contrats.

## 2. Prérequis

Ne commencer qu'après :

- fusion de la PR nº 48 ;
- réussite de la CI post-fusion ;
- présence de MEC-0008 acceptée dans main ;
- inscription des arbitrages M8-Q1 à M8-Q3 ;
- inscription des paramètres expérimentaux validés.

Exécuter `git fetch origin main`.

Relever et vérifier le SHA de référence.

Créer la branche dédiée :

`claude/lot-1w-t1-combat`

Le présent mandat autorise exclusivement T1 de MEC-0008.

Respecter CLAUDE.md et les instructions permanentes.

## 3. Objectif

Livrer un premier affrontement tactique jouable dans lequel :

- le Joueur commande plusieurs soldats ;
- les trois modes de locomotion restent disponibles ;
- les soldats peuvent viser, tirer et recharger ;
- les obstacles et les postures influencent l'exposition ;
- les Hostiles ripostent depuis leurs positions ;
- les unités peuvent mourir ;
- la bataille possède une issue.

Ne pas rechercher immédiatement l'exhaustivité du système de combat.

Réutiliser les études et décisions existantes sur Kowlting et OXCE, sans nouvelle étude générale et sans reprise de code, données ou assets.

## 4. Périmètre réglementaire

Appliquer MEC-0008 :

- M8-C01 à M8-C10 ;
- M8-C12 ;
- partie T1 de M8-C13 ;
- sections 4 à 8 et critères d'acceptation T1 de la section 11 ;
- décisions complémentaires du LOT-1V v1.1.

Ne pas implémenter M8-C11, relatif aux déplacements des Hostiles en T2.

Les modifications des règles précédemment acceptées ne prennent effet que dans les scénarios de combat concernés.

Les scénarios techniques 0 à 9 conservent leurs comportements.

## 5. Architecture de simulation

Préserver l'indépendance de Bastion.Simulation envers Godot.

Introduire uniquement les données, états et commandes nécessaires à T1.

Séparer :

- définition de l'arme et de ses modes ;
- caractéristiques et santé ;
- état courant des munitions ;
- planification et aperçu du tir ;
- résolution du tir ;
- dégâts et mort ;
- révélation du tireur ;
- contrôleur Hostile ;
- issue de bataille.

Les agents choisissent les structures internes et les algorithmes les plus simples.

Préparer une extension ultérieure vers T2, T3 et T4 sans implémenter leurs fonctionnalités par anticipation.

Conserver les API et comportements existants autant que possible.

## 6. Caractéristiques et paramètres

Introduire Dextérité et Perception, entières de 1 à 6.

Précision de base = 36 + 8 × Dextérité.

Pente de perte = (9 − Perception) / 2.

Perte = pente × max(0, distance − portée efficace).

Les tables de conversion restent configurables.

| Donnée | Joueur | Hostile |
|---|---:|---:|
| Dextérité | 3 | 2 |
| Perception | 3 | 3 |
| Points de vie | 30 | 30 |

Conserver les paramètres de locomotion, de posture, d'orientation, de perception visuelle et de récupération déjà acceptés.

La Perception n'a aucun effet sur la vision.

Ne pas introduire Réactions, Force ou une caractéristique unique Tir.

## 7. Armement et ressources

Fusil de dotation :

| Paramètre | Valeur |
|---|---:|
| Puissance | 12 |
| Tir instantané | 15 TU |
| Modificateur instantané | 0 |
| Tir visé | 24 TU |
| Modificateur visé | +15 |
| Portée efficace | 10 cases |
| Portée maximale | 25 cases |
| Capacité du chargeur | 10 |
| Chargeurs de réserve initiaux | 2 pleins |
| Rechargement | 12 TU |
| Énergie | 0 |

Un tir accepté consomme une cartouche, même s'il manque.

Le rechargement engage le chargeur le plus plein de la réserve.

Le chargeur retiré retourne dans la réserve s'il contient encore des cartouches ; sinon, il disparaît.

Conserver les motifs de refus acceptés, notamment :

- arme pleine pour le rechargement ;
- absence de chargeur de réserve ;
- absence de cartouche pour le tir ;
- ressources insuffisantes.

Les refus ne consomment ni TU, ni énergie, ni munitions.

Aucun inventaire, poids, échange d'armes ou ramassage.

## 8. Géométrie de l'exposition

Réutiliser le noyau exact de M7-C05.

Calculer dix-huit points d'exposition sur le volume réel de la cible :

- six tranches égales sur la dimension longitudinale pertinente ;
- point au milieu de chaque tranche dans cette dimension ;
- trois points répartis symétriquement sur la largeur ;
- plan médian du volume ;
- pour un personnage couché, plan relevé à la hauteur de son œil.

Le placement transversal exact relève du choix technique autorisé dans M8-C04.

Le justifier et le vérifier contre un oracle indépendant, sans modifier la grille de dix-huit points.

Préserver les huit orientations, les volumes décentrés et l'ancrage par la tête.

Vérifier notamment les deux exigences de M8-C04 :

- derrière le muret étudié, une unité agenouillée est moins exposée qu'une unité debout ;
- un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête.

Ne pas introduire de bonus forfaitaire de posture.

Les unités et les corps ne bloquent pas les tirs en T1.

Les obstacles, les murs, le frôlement et les jointures suivent les règles exactes existantes.

## 9. Planification et aperçu du tir

Introduire une opération d'aperçu sans effet sur l'état.

L'aperçu doit fournir au minimum :

- validité du tir ;
- motif de refus autorisé ;
- mode choisi ;
- distance ;
- exposition ;
- chance de toucher ;
- coût du tir ;
- rotation nécessaire et son coût ;
- ressources restantes ;
- état du chargeur.

La cible doit être une unité ennemie consciente connue du camp du tireur.

Une unité inconnue reçoit la même réponse qu'une unité inexistante.

La connaissance partagée du camp est suffisante pour désigner une cible, mais une ligne de tir dégagée reste indispensable.

Le client ne recalcule aucune règle.

L'aperçu et le tir utilisent la même planification sur la connaissance autorisée.

Aucune consultation de l'état réel ne doit permettre à l'aperçu de révéler un bloqueur inconnu.

La vérification réelle d'une rotation nécessaire intervient lors de l'exécution, selon les règles de révélation par obstruction.

## 10. Précision et distance

Distance horizontale entre les centres des cases de référence.

Pour un personnage couché, employer la case de la tête.

Chance = (précision de base + modificateur du mode − perte à distance) × exposition.

Effectuer un seul arrondi final, au plus proche, la moitié vers le haut.

Borner ensuite entre 0 et 100 %.

Aucune borne de 5 ou 95 %.

Une exposition nulle entraîne un refus.

Une chance nulle n'entraîne pas à elle seule un refus.

Respecter la portée maximale.

Effectuer les calculs décisionnels sans virgule flottante ni epsilon.

Vérifier les distances diagonales et les frontières d'arrondi par arithmétique exacte.

La chance affichée est identique à la chance utilisée pour résoudre un tir accepté dans les mêmes conditions.

## 11. Orientation et atomicité du tir

Appliquer M8-C06.

La rotation automatique n'est nécessaire que si aucun des points visés définis par M7-C02 n'est dans le champ angulaire du tireur.

Ne pas confondre ces points avec les dix-huit points d'exposition.

Employer la rotation minimale, avec le départage accepté et les contrôles physiques de M7-C04.

Le coût du tir inclut le coût de cette rotation.

Préserver les rotations volontaires.

Organisation des contrôles :

1. Vérifier les conditions publiques et la connaissance autorisée.
2. Préparer la rotation éventuelle et le tir, sans mutation.
3. Vérifier les ressources nécessaires, rotation comprise.
4. Contrôler le volume réel balayé par la rotation si elle est nécessaire.
5. Exécuter uniquement une action dont les conditions sont réunies.

Les modalités internes restent déléguées sous réserve des invariants suivants :

- manque de ressources sans révélation ;
- refus sans débit ni consommation ;
- rotation refusée physiquement : révélation par obstruction conformément aux règles existantes ;
- aucun tir partiellement exécuté après une rotation refusée ;
- aucune fuite d'informations ;
- recalcul de la perception après une rotation acceptée.

Une découverte lors de cette rotation n'interrompt pas le tir.

## 12. Hasard, dégâts et mort

Utiliser une graine de bataille et un flux déterministe de tirages.

Pour chaque tir accepté :

- tirage entier uniforme de 1 à 100 ;
- comparaison avec la chance calculée ;
- en cas de coup au but, tirage entier uniforme de l'intensité de 50 à 150 % ;
- dégâts = puissance × intensité, arrondis au plus proche, la moitié vers le haut.

Les refus et les aperçus ne consomment aucun tirage.

À zéro point de vie ou moins, l'unité meurt.

Appliquer exactement les quatre cas de chute du corps de M8-C08 :

1. orientation initiale ;
2. orientation opposée ;
3. première orientation libre dans le sens horaire ;
4. posture conservée si aucune chute n'est possible.

Conserver l'ancrage de la tête et les contraintes physiques acceptées.

Le corps reste traversable.

L'équipement reste associé au corps.

La mort retire immédiatement à l'unité sa capacité à agir et à fournir des informations par vue ou contact.

Réévaluer les connaissances, puis vérifier l'issue de la bataille.

Aucun étourdissement, armure, blessure localisée ou incapacité supplémentaire.

## 13. Révélation temporaire du tireur

Appliquer CB6 et M8-Q1 à M8-Q3 définitivement acceptés.

Chaque tir accepté, touché ou manqué, révèle son auteur au camp visé.

La révélation prend fin au premier événement applicable :

- premier pas accepté du tireur ;
- mort du tireur ;
- fin de la prochaine phase complète du camp visé.

Un nouveau tir accepté renouvelle la révélation.

Les rotations, changements de posture, rechargements et déplacements refusés ne l'interrompent pas.

Les autres sources restent indépendantes.

La clôture d'une phase ne réévalue pas généralement la perception.

Appliquer la nouvelle définition des connaissances déclarées :

- expiration lors d'un changement effectif de position, d'orientation ou de posture, ou lors de la mort ;
- maintien lors d'un tir sans rotation effective, d'un rechargement ou d'une action refusée.

Aucun suivi automatique après disparition de la source.

Préserver S12 et les règles de découverte des corps.

## 14. Contrôleur Hostile T1

Appliquer la doctrine M8-C10 et M8-C12.

Chaque Hostile apte agit pendant la phase de son camp, dans l'ordre canonique.

Il peut :

- choisir une cible consciente connue de son camp ;
- pivoter si nécessaire ;
- tirer ;
- recharger.

Il ne peut ni se déplacer ni changer volontairement de posture.

Le choix de cible suit les critères acceptés :

- meilleure chance ;
- plus faible distance ;
- ordre canonique.

Employer le tir visé lorsque les ressources le permettent, sinon le tir instantané, conformément à la doctrine.

Recharger lorsque l'arme est vide et que les conditions le permettent.

En fin d'activation, recharger si la réserve contient un chargeur plus plein et que les ressources suffisent.

Sans cible, appliquer la conduite acceptée.

L'IA ne lit que les informations autorisées de son camp pour ses décisions.

Les contrôles réels des actions restent effectués par le moteur.

Éviter techniquement toute boucle sur une action refusée.

Ne pas modifier la doctrine pour interdire les tirs à 0 % sans nouvel arbitrage.

Les Neutres restent inactifs et non ciblables.

Aucune préparation anticipée de la recherche de couverture ou des déplacements de T2.

## 15. Issue de bataille

Dans le scénario de combat :

- victoire si aucun Hostile n'est apte ;
- défaite si aucune unité du Joueur n'est apte ;
- priorité à la défaite en cas d'élimination simultanée.

Les Neutres n'interviennent pas.

Vérifier l'issue après chaque mort.

Une bataille terminée ne permet plus d'exécuter d'actions de combat.

Respecter l'exception de non-fuite explicitement acceptée concernant l'existence d'Hostiles restants.

Préserver les suspensions et comportements des autres scénarios.

Valider à la création qu'un scénario T1 comporte des combattants aptes dans les deux camps.

Aucune commande d'abandon avant T2.

## 16. Client Godot

Conserver la direction graphique actuelle inspirée du prototype Kowlting et tous les acquis ergonomiques.

Introduire une interface de combat simple et lisible :

- points de vie du soldat sélectionné ;
- Dextérité et Perception ;
- arme de dotation ;
- munitions du chargeur engagé ;
- chargeurs disponibles et leurs remplissages ;
- sélection du tir instantané ou visé ;
- commande de rechargement ;
- mode de ciblage du tir ;
- aperçu de la chance, de l'exposition et du coût ;
- journal des tirs, dégâts et morts ;
- état de victoire ou de défaite.

En mode tir, la silhouette d'un ennemi connu est prioritaire pour le ciblage, conformément à M8-C03.

En dehors du mode tir, conserver M2 et le ciblage Terrain/Option.

Préserver les commandes de déplacement, posture, orientation, caméra, zoom, sélection et fin de phase.

Les agents choisissent les commandes et la disposition de l'interface en évitant les conflits avec les raccourcis existants.

Le client ne calcule aucun résultat de combat.

Restituer les tirs par des effets visuels provisoires, sobres et lisibles, sans engager une refonte graphique ni produire des assets définitifs.

La présentation artistique reste à valider par le propriétaire.

## 17. Scénario jouable T1

Créer un scénario de combat distinct, accessible par une commande disponible et documentée.

Réutiliser en priorité la carte de la ferme et les acquis de la touche 0, sans modifier les scénarios existants.

Le scénario doit permettre de jouer plusieurs tours avec plusieurs soldats et plusieurs Hostiles postés.

Il doit proposer des situations tactiquement significatives :

- échange à découvert ;
- utilisation d'un muret en posture agenouillée ;
- progression couchée ;
- sortie d'un couvert pour tirer ;
- repli après un tir ;
- choix entre tir instantané et visé ;
- rechargement ;
- perte d'un soldat ;
- élimination des Hostiles.

Les placements et configurations expérimentales sont délégués dans le cadre des paramètres acceptés.

Ne pas modifier la carte existante de la touche 0 ni l'abri de P4.

Les agents doivent vérifier que les situations proposées sont effectivement jouables avec le moteur, sans modifier les règles pour obtenir artificiellement les résultats souhaités.

## 18. Tests d'acceptation indépendants

Conserver tous les tests existants.

Ajouter une couverture proportionnée au risque de ce premier système de combat.

### Précision et géométrie

- six valeurs de chaque caractéristique ;
- deux modes ;
- trois postures ;
- huit orientations ;
- distance et portée maximales ;
- exposition complète, partielle et nulle ;
- frontières exactes des arrondis ;
- chances de 0 et 100 % ;
- obstacles et jointures ;
- distinction entre points de vision et d'exposition.

### Ordres et ressources

- rotation nécessaire ou inutile ;
- coûts cumulés ;
- refus atomiques ;
- blocage caché ;
- non-consommation du hasard lors d'un refus ;
- consommation des cartouches ;
- chargeur vide ;
- rechargement ;
- conservation des chargeurs partiels.

### Dégâts et perception

- bornes d'intensité ;
- mort ;
- quatre cas de chute ;
- arrêt des informations produites par un observateur mort ;
- révélation par tir touché ou manqué ;
- tests R1 à R9 applicables à T1 ;
- M8-Q1 à M8-Q3 ;
- indépendance des sources ;
- absence de suivi après expiration.

### IA et issue

- ordre canonique ;
- choix de cible ;
- contrôles jumeaux de non-fuite ;
- respect de l'immobilité des Hostiles ;
- rechargement ;
- absence d'action après la mort ;
- victoire ;
- défaite ;
- neutralité des Neutres.

### Déterminisme

Rejouer les mêmes états, graines et ordres et comparer les résultats.

Vérifier l'ordre des tirages.

Employer des tests déterministes et des oracles indépendants ; ne pas calculer les attendus avec la fonction testée.

Effectuer des sabotages ciblés sur les risques principaux :

- chance affichée différente de la chance résolue ;
- exposition calculée depuis des points incorrects ;
- tirage consommé sur refus ;
- munition non consommée sur un tir manqué ;
- connaissance omnisciente de l'IA ;
- maintien abusif d'une révélation ;
- mort non prise en compte.

Les sabotages doivent rester dans des copies jetables.

## 19. Consolidation et relecture

Mesurer le coût des aperçus de tir, du calcul d'exposition et d'une phase Hostile représentative.

Ne pas introduire d'optimisation générale anticipée pour T2.

Confier la relecture à un agent distinct du développeur et du producteur des tests sensibles.

Examiner en priorité :

- conformité à MEC-0008 ;
- cohérence globale locomotion/postures/perception/combat ;
- exactitude géométrique ;
- atomicité ;
- hasard reproductible ;
- non-fuite ;
- comportement de l'IA ;
- jouabilité ;
- simplicité et maintenabilité.

Corriger les constats bloquants ou majeurs dans le périmètre autorisé.

Signaler les comportements déjà identifiés à observer : tirs Hostiles à 0 % et persistance éventuelle de révélations par obstruction.

Ne pas modifier ces règles sans décision du propriétaire.

## 20. Publication

Exécuter les contrôles applicables :

- compilation de la solution et du client ;
- tests .NET ;
- contrôle du formatage ;
- tests du harnais ;
- traçabilité simulation ;
- contrôles fumée Godot.

Effectuer des essais graphiques si l'environnement le permet. Déclarer explicitement les limitations du rendu et distinguer headless, affichage logiciel et essai réel.

Archiver et indexer le mandat.

Rapport principal :

`docs/reviews/LOT-1W-T1-COMBAT.md`

Rapport de relecture :

`docs/reviews/LOT-1W-T1-COMBAT-RELECTURE.md`

Fournir une procédure de validation manuelle concise permettant de jouer une bataille complète.

Autorisation de commit et de push sur la seule branche :

`claude/lot-1w-t1-combat`

Ouvrir une nouvelle PR en brouillon.

Déclaration obligatoire :

Traçabilité simulation : MEC-0008 — T1, premier échange de tirs

Vérifier les résultats réels de la CI.

## 21. Exclusions et arrêt

- Aucun déplacement des Hostiles.
- Aucune implémentation de T2, T3, T4 ou U3.
- Aucun inventaire complet.
- Aucun tir de réaction.
- Aucune rafale.
- Aucun ramassage.
- Aucune modification des paramètres expérimentaux.
- Aucune modification du registre.
- Aucune modification de CLAUDE.md ou du harnais.
- Aucune refonte graphique générale.
- Aucune fusion.

S'arrêter après publication, relecture et vérification de la CI.

La validation manuelle appartient au propriétaire.

En cas d'ambiguïté fonctionnelle réelle, poursuivre les travaux indépendants autorisés et ne soumettre que les décisions indispensables.

Le résultat attendu est un premier affrontement tactique réellement jouable, et non une simple démonstration isolée du calcul des tirs.
