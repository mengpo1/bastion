# BASTION — MANDAT LOT-1U v1.2 — U1 : marche accroupie et aperçu des déplacements

**Statut : validé par le propriétaire le 13 décembre 2026.**

## 1. Configuration IA

Coordinateur : Sonnet, effort High.

| Mission | model | effort |
|---|---|---|
| Coordination | sonnet | high |
| Simulation | sonnet | high |
| Client Godot | sonnet | high |
| Tests indépendants | sonnet | high |
| Relecture indépendante | opus | high |
| Documentation | sonnet | medium |
| Git | sonnet | low |

Employer les paramètres natifs disponibles. Adapter les modèles à la difficulté réelle des tâches.

Communiquer les modèles effectivement utilisés et les substitutions éventuelles uniquement dans le bilan de session, sans ajouter de métadonnées d'exécution relatives aux modèles aux livrables publiés.

## 2. Prérequis

La PR nº 44 est fusionnée avec l'autorisation explicite du propriétaire.

Commit de référence de main :

`cf9b34c6557beb20939ff0cc666ccef9e2f98482`

La CI post-fusion a réussi.

Exécuter `git fetch origin main`.

Vérifier la référence, la fusion de la PR nº 44 et la présence de MEC-0009 dans main avec la décision « acceptée ».

Vérifier les contrôles post-fusion.

Créer une branche dédiée :

`claude/lot-1u-u1-marche-basse`

Le présent mandat autorise exclusivement l'implémentation de U1 de MEC-0009.

## 3. Objectif fonctionnel

Permettre au joueur de déplacer un personnage agenouillé sans le relever.

Conserver un seul ordre de déplacement, exécuté dans la posture courante.

Introduire également l'aperçu du trajet et du coût avant validation du déplacement, pour la marche debout et la marche basse.

## 4. Simulation

Appliquer MEC-0009, notamment M9-C01, M9-C02 et M9-C04 à M9-C08, dans le seul périmètre U1.

- Marche debout inchangée.
- Marche basse dans les huit directions.
- Orientation automatique vers le pas, sans supplément de TU ni d'énergie.
- Emprise agenouillée existante.
- Diagonales en L.
- Changements de posture toujours explicites.
- Collisions, contacts et traversée des corps selon les règles existantes.
- Planification sur la connaissance autorisée du camp.

Utiliser les barèmes expérimentaux validés :

| Déplacement | Orthogonal | Diagonal |
|---|---|---|
| Debout | 4 TU / 2 E | 6 TU / 3 E |
| Marche basse | 6 TU / 3 E | 9 TU / 5 E |

Conserver les facteurs de terrain et les règles d'arrondi.

Les coûts sont configurables par profil.

Préserver les constructeurs publics et les comportements existants de MEC-0003.

Les agents choisissent les structures internes les plus simples permettant une future extension à U2, sans implémenter cette dernière.

## 5. Confirmation des choix techniques

Ces choix sont validés par le propriétaire.

Conserver le refus actuel pour une unité non debout dont le profil ne définit pas de barème de déplacement pour sa posture.

Ce refus reste sans coût, sans déplacement et sans révélation.

Conserver les anciens profils et scénarios techniques.

Appliquer à la marche basse les règles existantes de levée de révélation par obstruction lors du premier pas accepté de l'observateur concerné.

Les autres sources de connaissance restent indépendantes.

La même règle sera reprise lors de U2.

## 6. Perception

Aucune modification des règles de perception.

Conserver les hauteurs des yeux, la portée, le champ de vision, les volumes, la géométrie des obstacles et le partage des connaissances.

Appliquer les recalculs existants après chaque pas.

Conserver les interruptions de déplacement lors de la découverte d'un nouvel ennemi selon M7-C08.

Aucun bonus artificiel de discrétion ni malus de perception.

## 7. Aperçu des déplacements

Pour toute destination atteignable survolée, présenter :

- le trajet prévu ;
- son coût en TU et en énergie ;
- les ressources restantes prévues ;
- l'orientation finale du personnage ;
- une indication lisible du mode de locomotion.

Le moteur fournit les informations nécessaires.

Le client ne recalcule aucune règle de simulation.

L'aperçu doit correspondre au plan qui serait exécuté sur la connaissance actuelle, sans anticiper une découverte, une obstruction cachée ou une interruption ultérieure.

Aucun aperçu ne doit révéler une unité inconnue.

Préserver la sélection, la priorité des silhouettes, le mode Terrain, Option/Alt, la caméra, le curseur et le bandeau d'événements.

Aucune refonte graphique générale.

## 8. Scénario jouable

Adapter le scénario de la touche 0 pour permettre :

- la progression accroupie derrière un obstacle ;
- la découverte progressive d'un ennemi ;
- l'interruption d'un déplacement dans cette posture ;
- la comparaison des coûts debout et agenouillé ;
- la vérification de l'aperçu avant le clic.

Les visibilités estimées au §10 de l'étude LOT-1U ne constituent pas des résultats acquis : les vérifier avec le moteur et l'oracle indépendant.

Adapter les situations d'essai si nécessaire, sans modifier les règles pour obtenir artificiellement les résultats attendus.

## 9. Organisation et tests

Paralléliser la simulation, le client, les tests d'acceptation et la préparation du scénario lorsque leurs contrats le permettent.

Vérifier notamment :

- l'identité des zones debout et agenouillée sous un barème équivalent ;
- les coûts, diagonales, terrains et limites de ressources ;
- l'absence de redressement automatique ;
- la conservation de la perception ;
- les refus atomiques ;
- les obstructions et découvertes ;
- la levée de révélation par obstruction ;
- la non-fuite dans les aperçus et déplacements ;
- la concordance entre aperçu et plan exécuté ;
- la non-régression des scénarios existants.

Adapter les anciens tests qui exigeaient un refus de déplacement agenouillé uniquement lorsque leur profil reçoit le nouveau barème.

Préserver leur intention initiale, notamment l'absence de redressement automatique.

Confier les tests d'acceptation sensibles et la relecture à des agents indépendants du développeur.

## 10. Vérifications et publication

Exécuter les contrôles applicables :

- `dotnet build` ;
- `dotnet test` ;
- `dotnet format --verify-no-changes` ;
- `bash scripts/harness/test-hooks.sh` ;
- compilation et contrôles fumée du client Godot.

Signaler les contrôles impossibles localement et distinguer leurs résultats de ceux de la CI.

Archiver et indexer le mandat.

Produire un rapport concis dans :

`docs/reviews/LOT-1U-U1-MARCHE-BASSE.md`

Inclure une procédure courte de validation manuelle.

Autorisation de commit et de push sur la seule branche `claude/lot-1u-u1-marche-basse`.

Ouvrir une nouvelle PR en brouillon comportant la déclaration :

Traçabilité simulation : MEC-0009 — U1, marche basse et aperçu des déplacements

Vérifier les résultats réels de la CI.

## 11. Exclusions

- Aucune implémentation de la reptation U2.
- Aucune diagonale en ligne droite.
- Aucun déplacement à orientation fixe debout ou agenouillé.
- Aucune modification du noyau géométrique non nécessaire à U1.
- Aucune optimisation anticipée de l'IA.
- Aucune implémentation du combat.
- Aucun changement des valeurs expérimentales validées.
- Aucune modification du registre sans autorisation distincte.
- Aucune modification du harnais ou de CLAUDE.md.
- Aucune fusion.

S'arrêter après publication, relecture et vérification de la CI.

Le résultat attendu est un incrément jouable permettant au personnage de progresser accroupi et au joueur d'anticiper le coût de ses déplacements.
