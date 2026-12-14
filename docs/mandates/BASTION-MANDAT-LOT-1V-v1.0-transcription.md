# BASTION — MANDAT LOT-1V v1.0 — Inscription de MEC-0008 et clôture de MEC-0009

## 1. Configuration IA

| Mission | model | effort |
|---|---|---|
| Coordination | opus | high |
| Rédaction de la fiche de gameplay | opus | high |
| Vérification de la cohérence des règles | opus | xhigh |
| Relecture indépendante | opus | high |
| Calculs expérimentaux | sonnet | high |
| Archivage documentaire | sonnet | medium |
| Git | sonnet | low |

Employer les paramètres natifs disponibles. Ne pas modifier les configurations permanentes pour imposer ces paramètres.

Signaler les modèles effectivement employés, les substitutions et les limitations d'observation des efforts uniquement dans le bilan de session.

Les attributions Git automatiques imposées par l'environnement restent tolérées conformément à l'arbitrage A2 de U1.

## 2. Situation de départ

Les PR nº 46 et nº 47 sont fusionnées.

Commit de référence de main :

`e0660e4ca72caaa4783190958ad89e9c597e57bc`

La CI post-fusion de ce commit est réussie.

Exécuter `git fetch origin main` et vérifier les références.

Branche autorisée :

`claude/lot-1v-inscription-mec-0008`

Le présent mandat est strictement documentaire.

## 3. Sources et décisions du propriétaire

Source principale :

`docs/reviews/LOT-1U-PREPARATION-COMBAT-MEC-0008.md`

Consulter également :

- `docs/gameplay/GAMEPLAY-DECISIONS.md` ;
- `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md` ;
- `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` ;
- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` ;
- les rapports U1 et U2 ;
- les décisions permanentes du projet.

Ne pas recommencer les études générales d'OXCE ou de Kowlting.

Le propriétaire a explicitement validé CB1 à CB8 le 14 décembre 2026, avec les amendements CB2, CB3 et CB6 de l'orchestrateur.

Il a ensuite explicitement accepté les huit modifications du §4.9, avec l'amendement CB6 et leur restriction aux scénarios de combat.

Les présentes décisions priment sur les recommandations initiales de la synthèse.

## 4. Clôture documentaire de MEC-0009

Effectuer dans un commit documentaire isolé l'annotation définitive de l'état d'implémentation de MEC-0009.

Autorisation explicite déjà accordée par le propriétaire.

### U1

Marche basse et aperçu des déplacements.

- PR nº 45.
- Commit de fusion : `b4e6b103c037e950018f6a165704bf1335790cc4`.
- Validation manuelle : cinq critères satisfaisants, aucune observation.

### U2

Reptation à orientation fixe.

- PR nº 47.
- Commit de fusion : `e0660e4ca72caaa4783190958ad89e9c597e57bc`.
- Validation manuelle : sept critères satisfaisants, aucune observation.
- Affichage actuel de l'emprise diagonale conservé.
- Message générique de refus lorsque les jambes sont bloquées conservé.

MEC-0009 est entièrement implémentée et validée dans son périmètre U1 et U2.

Conserver le texte historique et ajouter l'annotation appropriée.

U3 demeure hors périmètre et non autorisée.

## 5. Création de MEC-0008

Titre : **Premier affrontement tactique**.

Statut : `MODIFICATION-VALIDEE`.

Décision du propriétaire : acceptée, datée du 14 décembre 2026.

Périmètre strict :

- T1 : premier échange de tirs.
- T2 : adversaires capables de manœuvrer, premier affrontement tactique complet.

Chaque tranche exige un mandat d'implémentation distinct.

L'acceptation de MEC-0008 ne vaut pas autorisation immédiate de développement.

MEC-0001, MEC-0002 et MEC-0005 restent reportées. Aucune réactivation implicite de leurs fonctionnalités.

## 6. Inscription des huit arbitrages

### CB1 — Organisation du combat

Reprendre l'option A.

T1 et T2 constituent le seul périmètre accepté de MEC-0008.

T3, T4 et U3 seront décidées après l'essai du premier affrontement complet.

### CB2 — Caractéristiques

Retenir l'amendement validé par le propriétaire.

Caractéristiques utilisées dès T1 :

- Dextérité, de 1 à 6 : précision de base ;
- Perception, de 1 à 6 : influence sur la perte de précision avec la distance.

Chaque caractéristique est une valeur entière par unité.

Les conversions sont configurables.

Les Réactions seront introduites lors de T4, la Force ultérieurement avec le portage et la surcharge.

Les points de vie sont comptabilisés séparément, avec une valeur maximale par profil et une valeur courante par unité.

La caractéristique Perception n'influence pas les règles actuelles de vision : ni hauteur des yeux, ni portée visuelle, ni champ de vision, ni découverte des unités.

Ne pas introduire la caractéristique unique « Tir » de la proposition initiale.

### CB3 — Résolution du tir

Reprendre l'option A avec les amendements acceptés.

#### Précision

Structure de calcul :

Chance = (précision de base issue de la Dextérité + modificateur du mode − perte liée à la distance) × exposition.

La perte liée à la distance dépend de l'arme et de la Perception.

Arrondir une seule fois au plus proche, la moitié vers le haut, puis borner le résultat entre 0 et 100 %.

Aucune borne artificielle de 5 ou 95 %.

La chance affichée est exactement celle utilisée lors de la résolution.

Une chance faible ou nulle ne constitue pas à elle seule un motif de refus.

#### Exposition

Exposition géométrique sur 18 points :

- six tranches le long de la plus grande dimension du corps ;
- trois points répartis sur la largeur ;
- plan médian défini par le volume réel ;
- pour le personnage couché, plan relevé à la hauteur de son œil, conformément à la synthèse.

Réutiliser les règles géométriques de ligne de vue de M7-C05.

Les points d'exposition sont distincts des points employés pour la perception.

Aucun bonus forfaitaire de posture, ni pour le tireur ni pour la cible.

Exposition nulle : tir refusé sans coût.

Les exigences expérimentales de la synthèse demeurent :

- derrière le muret étudié, une cible agenouillée doit être moins exposée qu'une cible debout ;
- un tireur dont l'œil dépasse d'un abri doit exposer au moins une partie de sa tête.

La grille constitue le dispositif d'exposition accepté pour T1. Toute modification ultérieure relève d'un nouvel arbitrage.

#### Distance et ciblage

Distance horizontale entre les centres des cases de référence, y compris l'ancrage par la tête pour un personnage couché.

Respecter les portées efficace et maximale de l'arme.

La cible doit être une unité ennemie consciente connue du camp du tireur.

Un équipier peut fournir cette connaissance.

Le tireur doit disposer d'une ligne de tir dégagée vers au moins un point d'exposition.

Les alliés et les Neutres ne sont pas ciblables dans T1 et T2.

Aucun tir localisé.

#### Orientation

La rotation automatique n'est nécessaire que si aucun des points visés de la cible ne se trouve dans le champ angulaire du tireur.

Employer la rotation minimale permettant le tir, avec les coûts et contrôles physiques existants de M7-C04.

Reprendre le départage des rotations de la synthèse.

Une rotation nécessaire mais impossible entraîne le refus de l'action de tir sans coût, avec les règles de révélation par obstruction déjà acceptées.

Préserver le caractère distinct des rotations volontaires.

#### Résolution aléatoire

Tirage entier uniforme de 1 à 100.

Le tir touche lorsque le résultat du tirage ne dépasse pas la chance calculée.

Hasard déterministe à partir d'une graine de bataille, avec un flux et un ordre de résolution reproductibles.

Les unités et les corps ne bloquent pas les tirs dans le périmètre de T1 et T2. Cette limitation provisoire est explicitement déclarée.

### CB4 — Armement

Reprendre l'option A.

Dès T1 :

- un fusil de dotation ;
- un mode instantané ;
- un mode visé ;
- munitions limitées ;
- chargeur engagé ;
- réserve de chargeurs compatibles ;
- rechargement distinct et payant en TU ;
- aucune dépense d'énergie pour les actions de combat.

Un tir accepté consomme une cartouche, même lorsqu'il manque.

Un chargeur partiellement utilisé retourne dans la réserve lors du rechargement.

Un chargeur vide disparaît de la réserve opérationnelle.

Le rechargement sélectionne le chargeur le plus plein disponible.

Reprendre les motifs de refus de la synthèse.

Aucun inventaire complet, échange d'armes, ramassage, poids ou surcharge dans T1 et T2.

### CB5 — Dégâts et mort

Reprendre l'option A.

Les dégâts d'un coup au but correspondent à la puissance de l'arme multipliée par une intensité entière uniforme comprise entre 50 et 150 %, arrondie au plus proche, la moitié vers le haut.

À zéro point de vie ou moins, l'unité meurt.

Les blessures n'infligent aucun malus supplémentaire dans T1 et T2.

Chute du corps :

1. orientation initiale si le volume couché y tient ;
2. orientation opposée ;
3. première orientation libre dans le sens horaire ;
4. conservation de la posture si aucune orientation couchée n'est possible.

Reprendre les contraintes de chute de la synthèse.

Le corps reste traversable.

L'arme et les chargeurs restent associés au corps sans possibilité de récupération dans ce périmètre.

La mort déclenche une réévaluation immédiate de la perception.

Aucune armure, inconscience, blessure localisée ou blessure durable nouvelle.

### CB6 — Révélation temporaire du tireur

L'option A initiale de la synthèse n'est pas retenue.

Inscrire exclusivement l'amendement accepté :

Tout tir accepté, touché ou manqué, révèle son auteur au camp visé.

Cette source de connaissance expire au premier des deux événements suivants :

- premier déplacement accepté du tireur ;
- fin de la prochaine phase complète du camp visé.

Aucun suivi automatique d'un tireur invisible après son déplacement.

Les autres sources de connaissance restent indépendantes.

La révélation ne permet pas de tirer à travers un obstacle.

La clôture de la prochaine phase complète constitue une exception limitée à cette nouvelle source de connaissance : elle n'autorise pas une réévaluation générale de la perception à chaque fin de phase.

Préciser la définition et les tests attendus de cette échéance dans le cycle des camps Joueur, Hostile et Neutre.

Ne pas réintroduire le suivi du tireur jusqu'à un déplacement effectué lors d'une phase ultérieure de son propre camp.

Identifier les éventuelles ambiguïtés résiduelles relatives au renouvellement par un nouveau tir, à la neutralisation du tireur et au calendrier des phases. Ne pas inventer de règle supplémentaire si les décisions existantes ne suffisent pas à les résoudre.

### CB7 — Hostiles

Reprendre l'option A et ses règles rattachées, avec les amendements CB2, CB3 et CB6.

T1 :

- Hostiles postés ;
- activation dans l'ordre canonique ;
- rotation nécessaire au tir ;
- choix de cible ;
- tir et rechargement ;
- aucun déplacement ni changement de posture.

T2 :

- au plus un ordre de déplacement par activation ;
- déplacement possible dans les trois postures ;
- changement volontaire de posture selon les règles existantes ;
- recherche de couverture ;
- tir et rechargement.

Reprendre les critères de choix, de départage et d'interruption de la synthèse.

L'IA utilise exclusivement les informations autorisées de son camp.

Aucune connaissance omnisciente.

Aucune nouvelle planification après interruption d'un déplacement.

Les Neutres restent inactifs et non ciblables.

La préparation technique des déplacements de l'IA et les optimisations nécessaires relèvent du futur mandat T2.

### CB8 — Issue de la bataille

Reprendre l'option A.

Victoire lorsqu'aucun Hostile n'est apte.

Défaite lorsqu'aucune unité du Joueur n'est apte.

La défaite est prioritaire en cas d'élimination simultanée.

Les Neutres n'interviennent pas dans ces conditions.

Vérifier l'issue après chaque mort.

Commande d'abandon confirmée en T2.

Aucun objectif de scénario supplémentaire.

## 7. Modifications des règles précédemment acceptées

Les huit modifications du §4.9 sont explicitement autorisées.

Les inscrire par annotation des règles concernées, en conservant leur texte historique et leur provenance.

| Référence | Modification autorisée |
|---|---|
| Exclusions MEC-0006 §9 et MEC-0007 §7 | Lever les exclusions nécessaires à T1 et T2, dans le seul périmètre MEC-0008 |
| M7-C09 — moments de réévaluation | Ajouter la mort d'une unité |
| M7-C09 — sources de connaissance | Ajouter la révélation du tireur et son expiration propre selon CB6 amendé |
| M6-C09, M9-C01, M6-C12, M6-C13, M7-C08 | Ouvrir la locomotion et ses règles associées aux Hostiles en T2, selon la connaissance de leur camp |
| M7-C03 et M7-C04 | Ouvrir la rotation nécessaire au tir des Hostiles dès T1, puis leurs changements de posture en T2 |
| M6-C03 et QO-12 | Mettre fin à l'inactivité des Hostiles dès T1 ; conserver l'inactivité des Neutres |
| M6-C06, 1Q-A10.3, B-3 | Remplacer la suspension B-3 par l'issue de bataille dans les scénarios de combat |
| M6-C16 et M7-C10 | Accepter l'information sur l'existence d'Hostiles restants résultant de l'annonce ou de l'absence de victoire |

Les annotations des mécanismes provisoires associés doivent refléter les mêmes restrictions.

Toutes ces modifications sont limitées aux scénarios de combat relevant de MEC-0008 et aux tranches concernées.

Les anciens scénarios techniques conservent leurs comportements.

## 8. Paramètres expérimentaux

Distinguer soigneusement les décisions fonctionnelles acceptées des données numériques proposées pour les futurs essais.

Reprendre comme propositions de travail les valeurs suivantes de la synthèse :

| Paramètre | Valeur proposée |
|---|---:|
| Points de vie | 30 |
| Puissance du fusil | 12 |
| Tir instantané | 15 TU |
| Tir visé | 24 TU |
| Modificateur du tir visé | +15 points |
| Portée efficace | 10 cases |
| Portée maximale | 25 cases |
| Capacité du chargeur | 10 cartouches |
| Chargeurs de réserve | 2 |
| Rechargement | 12 TU |
| Énergie des actions de combat | 0 |

Les bornes de chance 0 et 100 %, l'échelle 1–6, les 18 points d'exposition et l'intervalle de dégâts 50–150 % relèvent, en revanche, des décisions explicitement acceptées.

L'ancienne formule fondée sur la seule caractéristique « Tir » est obsolète.

Préparer une table expérimentale simple de conversion de la Dextérité vers la précision de base et une table de conversion de la Perception vers la perte de précision à distance.

Chercher à conserver les ordres de grandeur de la synthèse pour des profils moyens, sans créer de nouvel effet sur la vision.

Présenter une seule proposition cohérente, accompagnée d'exemples chiffrés :

- profil faible ;
- profil moyen ;
- profil élevé ;
- courte et longue distance ;
- exposition complète et partielle ;
- tir instantané et visé.

Ne pas inscrire les coefficients nouveaux ni les profils expérimentaux comme des valeurs définitivement acceptées.

Ils seront soumis au propriétaire avant autorisation d'implémentation de T1.

## 9. Mécanismes provisoires et exclusions

Déclarer explicitement les limitations reprises de la synthèse et leurs échéances envisagées.

Notamment :

- arme de dotation sans inventaire ;
- deux modes de tir ;
- absence d'interception par les unités interposées ;
- Hostiles immobiles en T1 ;
- Neutres inactifs ;
- absence d'armure et de blessures complexes ;
- absence de tirs de réaction.

Ne pas transformer les échéances envisagées de T3, T4 ou des travaux après M1 en autorisations d'implémentation.

## 10. Préparation des futurs mandats

Décrire succinctement les critères d'acceptation de T1 et T2.

### T1

- échange de tirs complet ;
- affichage de la chance et de l'exposition ;
- consommation des munitions ;
- rechargement ;
- dégâts et mort ;
- chute du corps ;
- révélation temporaire du tireur ;
- riposte des Hostiles postés ;
- victoire et défaite ;
- non-régression des scénarios techniques.

### T2

- manœuvres adverses ;
- utilisation des trois modes de locomotion ;
- recherche de couverture ;
- posture et orientation ;
- connaissance limitée au camp ;
- abandon ;
- performances adaptées au premier affrontement complet.

Identifier les interactions critiques entre les règles, sans produire de nouvelle étude générale.

Ne pas rédiger un mandat d'implémentation exécutable ni commencer son développement.

## 11. Relecture indépendante

Confier la relecture à un agent distinct du rédacteur.

Vérifier particulièrement :

- fidélité aux décisions CB1 à CB8 ;
- prise en compte des trois amendements ;
- exactitude des huit annotations du §4.9 ;
- expiration CB6 ;
- absence de modification implicite de la perception ;
- distinction entre données acceptées et paramètres proposés ;
- cohérence avec MEC-0006, MEC-0007 et MEC-0009 ;
- traçabilité ;
- conservation du texte historique ;
- absence d'autorisation implicite de T3, T4 ou U3.

Corriger les écarts rédactionnels et de cohérence.

Toute ambiguïté fonctionnelle persistante doit être signalée au propriétaire, sans être tranchée par les agents.

## 12. Publication

Fichiers autorisés :

- `docs/gameplay/GAMEPLAY-DECISIONS.md` ;
- transcription du présent mandat dans `docs/mandates/` ;
- index des mandats ;
- rapport et relecture dans `docs/reviews/`.

Rapport principal :

`docs/reviews/LOT-1V-INSCRIPTION-MEC-0008.md`

Rapport de relecture :

`docs/reviews/LOT-1V-INSCRIPTION-MEC-0008-RELECTURE.md`

Vérifier le diff, la cohérence du registre, la traçabilité et les contrôles du harnais.

Autorisation de commit et de push sur la seule branche :

`claude/lot-1v-inscription-mec-0008`

Ouvrir une nouvelle PR en brouillon.

Vérifier la CI et communiquer son résultat effectif.

## 13. Exclusions et arrêt

- Aucune modification du moteur.
- Aucune modification du client Godot.
- Aucune modification des tests existants.
- Aucune implémentation du combat.
- Aucun nouvel équilibrage décidé par les agents.
- Aucune modification de CLAUDE.md ou du harnais.
- Aucune modification directe de main.
- Aucune fusion.

S'arrêter après publication, relecture et vérification de la CI.

Présenter au propriétaire uniquement les paramètres expérimentaux encore à valider et les éventuelles ambiguïtés fonctionnelles réellement restantes.
