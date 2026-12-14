# BASTION — AUTORISATION DE NUIT — LOT-1U v1.5

## 1. Configuration IA

Coordinateur principal : Opus, effort XHigh.

| Mission | model | effort |
|---|---|---|
| Coordination | opus | xhigh |
| Simulation U2 | opus | xhigh |
| Tests géométriques indépendants | opus | max |
| Relecture géométrique | opus | max |
| Client Godot | sonnet | high |
| Tests fonctionnels | sonnet | high |
| Consolidation technique | opus | high |
| Préparation du combat | opus | max |
| Documentation | sonnet | medium |
| Git | sonnet | low |

Employer les paramètres natifs disponibles. Adapter le modèle et l'effort à la complexité réelle des travaux.

Consigner les substitutions et les limitations d'observation dans le bilan de session.

## 2. Situation de départ

La PR nº 45 est fusionnée.

Nouveau commit de référence de main :

`b4e6b103c037e950018f6a165704bf1335790cc4`

U1 est validé fonctionnellement, techniquement et graphiquement par le propriétaire.

Exécuter `git fetch origin main`.

Vérifier la CI post-fusion avant d'engager les modifications du moteur.

Le présent mandat complète le mandat LOT-1U v1.4 relatif à U2. Il ne modifie aucune décision de gameplay.

## 3. Priorité 1 — Implémentation complète de U2

Exécuter intégralement le mandat LOT-1U v1.4 et les exigences U2 de MEC-0009.

Branche autorisée :

`claude/lot-1u-u2-reptation`

Annoter préalablement l'état d'implémentation de U1 dans MEC-0009, conformément à l'autorisation A4 du propriétaire, dans un commit documentaire isolé.

### Comportement attendu

- Reptation dans les huit directions.
- Orientation conservée pendant tout déplacement.
- Ancrage par la tête et volumes physiques existants.
- Diagonales en L.
- Rotations volontaires distinctes et payantes.
- Coûts directionnels configurables par profil.
- Aucune modification automatique de posture.
- Aucune modification de la perception.

| Direction relative | TU orth. | E orth. | TU diag. | E diag. |
|---|---:|---:|---:|---:|
| Avant et avant-oblique | 8 | 4 | 12 | 6 |
| Latéral et arrière | 10 | 5 | 15 | 8 |

Conserver les règles de terrain, les arrondis, les collisions exactes, la traversée des corps, les interruptions, les révélations et les refus atomiques.

### Géométrie

Réutiliser les études et démonstrations déjà disponibles.

Distinguer le cap du corps de la direction de translation dans toute la chaîne de déplacement.

Contrôler le volume réel décentré, notamment les jambes.

Ne pas introduire de diagonale directe, de rotation simultanée à la translation ni de réservation exclusive de cases.

Appliquer les tests et sabotages prévus au §3.4 de l'étude LOT-1U et dans MEC-0009.

### Client

Étendre les acquis U1 à U2 :

- zone atteignable ;
- aperçu du trajet ;
- coût et ressources restantes ;
- représentation du volume final ;
- orientation conservée ;
- indication du mode reptation.

Préserver les acquis ergonomiques, notamment le ciblage Terrain et Option/Alt.

Aucune refonte graphique.

## 4. Priorité 2 — Consolidation de la locomotion tactique

Après implémentation de U2, vérifier conjointement les trois modes de locomotion.

Contrôler :

- transitions de posture ;
- sélection et ciblage ;
- zones atteignables ;
- exactitude des aperçus ;
- orientation des personnages ;
- collisions et contacts ;
- interruptions ;
- ressources ;
- perception ;
- absence de fuite d'informations.

Mesurer les performances dans des situations représentatives, notamment avec plusieurs unités et une carte de dimensions supérieures au scénario courant.

Examiner particulièrement la fluidité de l'aperçu lors du déplacement du curseur.

Corriger les anomalies techniques directement liées aux changements U2 et les régressions introduites par ce lot.

Ne pas engager de refonte architecturale ou d'optimisation générale anticipée pour l'IA.

Si un environnement graphique est disponible, effectuer des contrôles visuels et produire quelques captures représentatives. À défaut, déclarer explicitement l'absence de validation graphique.

La validation manuelle définitive reste réservée au propriétaire.

## 5. Priorité 3 — Préparation de MEC-0008

Cette mission peut être menée en parallèle par un agent distinct, sans modification de la simulation ni du client.

Réutiliser impérativement :

- les études antérieures sur Kowlting et OXCE ;
- `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md` ;
- `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` ;
- les décisions validées de MEC-0009.

Ne pas recommencer une étude générale du combat.

Actualiser les arbitrages déjà proposés en tenant compte de la marche basse et de la reptation.

Examiner notamment :

- caractéristiques des personnages sur l'échelle 1–6 ;
- points de vie ;
- précision et distance ;
- exposition physique au tir ;
- orientation des tireurs ;
- modes de tir ;
- armes, munitions et rechargement ;
- coûts des actions ;
- dégâts et conséquences de la mort ;
- révélation d'un tireur ;
- comportement des Hostiles ;
- victoire et défaite ;
- articulation ultérieure avec les réactions.

Étudier particulièrement l'intérêt d'introduire dès T1 des munitions limitées et un rechargement simple, sans inventaire complet.

Conserver une distinction nette entre recommandations et décisions déjà acceptées.

Réduire les arbitrages soumis au propriétaire aux véritables choix structurants, sans multiplier les questions techniques.

Actualiser le découpage T1 à T4 en privilégiant le premier affrontement tactique jouable.

Produire une synthèse concise dans :

`docs/reviews/LOT-1U-PREPARATION-COMBAT-MEC-0008.md`

Aucune création de fiche MEC-0008 acceptée et aucune implémentation du combat.

## 6. Organisation du travail

Paralléliser les tâches indépendantes.

La simulation, le client et les tests peuvent avancer simultanément après définition de leurs contrats.

La préparation du combat est indépendante de l'implémentation U2 et peut avancer pendant les contrôles de CI.

Si U2 rencontre un blocage nécessitant un arbitrage fonctionnel, documenter celui-ci et poursuivre les autres travaux autorisés.

Ne pas prendre de décision fonctionnelle à la place du propriétaire.

## 7. Publication

Pour U2 :

- archiver et indexer les mandats v1.4 et v1.5 ;
- rapport d'implémentation ;
- relecture indépendante séparée ;
- procédure de validation manuelle ;
- résultats réels des tests et de la CI ;
- PR en brouillon.

Déclaration obligatoire :

Traçabilité simulation : MEC-0009 — U2, reptation à orientation fixe et aperçu des déplacements

Les travaux de préparation du combat peuvent être publiés séparément sur la branche :

`claude/lot-1u-preparation-combat`

Cette branche reste strictement documentaire et fait l'objet d'une PR distincte en brouillon.

Autorisation de commit et de push sur ces deux seules branches, dans leurs périmètres respectifs.

## 8. Restrictions impératives

- Aucune fusion.
- Aucune modification directe de main.
- Aucun rebase non autorisé.
- Aucune modification du harnais ou de CLAUDE.md.
- Aucun changement des règles de perception.
- Aucun nouvel équilibrage décidé sans le propriétaire.
- Aucun agrandissement de l'abri de P4.
- Aucune implémentation de U3.
- Aucune implémentation du combat.
- Aucune reprise de code, données ou assets OXCE/X-COM.

## 9. Bilan de fin de nuit

Présenter :

- état réel de chaque priorité ;
- liens vers les PR ;
- commits publiés ;
- résultats effectifs des contrôles ;
- verdicts des relectures ;
- anomalies restantes ;
- procédure de validation manuelle U2 ;
- arbitrages structurants du combat.

Ne pas présenter une tâche inachevée comme terminée.

S'arrêter lorsque les travaux autorisés sont achevés ou que les seuls travaux restants nécessitent une décision du propriétaire.
