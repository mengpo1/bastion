# Bastion — Mandat de transfert de coordination — v1.0

Date de préparation : 1er janvier 2027, Europe/Paris.
Identifiant proposé : BASTION-GOV-TRANSFERT-COORDINATION-v1.0.
Statut : PRÉPARÉ POUR EXAMEN ; non appliqué, non autorisé à l’exécution par ce document.

## 1. Objet et provenance

Formaliser le transfert de coordination de Hermes `default` vers ChatGPT demandé par le propriétaire, sans modifier le développement, les audits ni les décisions de conception.

La demande présente désigne le 30 décembre 2026 comme date du relais. Le tableau Studio nº 27, consulté dans sa version mise à jour le 1er janvier 2027 à 07 h 34 (Paris), consigne aussi cette date. Ce mandat est une proposition nouvelle ; il n’est pas une transcription du message du 30 décembre.

Références :

- [CLAUDE.md — base examinée](https://github.com/mengpo1/bastion/blob/d14638ce310f3b5376f74113b1515ce6b6714868/CLAUDE.md).
- [P-2 nº 62](https://github.com/mengpo1/bastion/issues/62), [P-3 nº 63](https://github.com/mengpo1/bastion/issues/63), [P-4 nº 64](https://github.com/mengpo1/bastion/issues/64).
- [Contre-expertise GOV-01 A](https://github.com/mengpo1/studio/issues/31#issuecomment-8196902770) et corps du [ticket nº 31](https://github.com/mengpo1/studio/issues/31), qui rapporte l’autorisation distincte de coordination séquentielle P-2 à P-4.
- [Suivi Studio nº 27](https://github.com/mengpo1/studio/issues/27), état déclaratif de coordination, sans valeur de preuve d’arrêt des processus.
- MEC-0010, notamment §8–10, plan `docs/reviews/PRISE-ANGLE-PLAN-IMPLEMENTATION.md` et réception avec réserves de BASTION-002.

Base de préparation : `d14638ce310f3b5376f74113b1515ce6b6714868`, tête de `main` observée. La branche éventuelle et son nom doivent être expressément autorisés avant toute publication.

## 2. Périmètre documentaire minimal

Quatre chemins seulement sont proposés :

| Chemin | Modification |
|---|---|
| `CLAUDE.md` | Nommer ChatGPT coordinateur, remplacer les attributions courantes de `default`, préciser l’entrée en vigueur et les réserves de GOV-01 A |
| `docs/mandates/BASTION-GOV-TRANSFERT-COORDINATION-v1.0.md` | Archiver le présent projet sans le présenter comme accepté |
| `docs/mandates/README.md` | Ajouter une ligne de provenance, portée, rapport et empreinte SHA-256, sans changer l’historique |
| `docs/reviews/BASTION-GOV-TRANSFERT-COORDINATION-PREPARATION.md` | Rapport de préparation et de vérification des conditions, distinct d’un rapport d’exécution |

Aucun changement de code, test, paramètre, registre de gameplay, référence de conception, hook, workflow ou protection Git. Les annotations R4 et l’archivage des décisions de production restent des prérequis du futur lot P-2, hors de ce diff de gouvernance. Aucune réécriture des anciens mandats ni des tickets nº 62–64 : une clause ciblée de `CLAUDE.md` remplace seulement leur attribution de coordination.

## 3. Répartition préservée

Le propriétaire conserve les arbitrages, la direction, le gameplay, l’équilibrage, la direction artistique, les réceptions et les autorisations réservées. ChatGPT vérifie périmètre, autorisations, preuves, base, tête, sortie des intervenants et résultats, puis restitue au propriétaire. Il ne prononce aucune réception à sa place.

Claude Code conserve le développement, les vérifications techniques et le rapport d’un seul mandat à la fois. Il ne réalise aucun commit et ne fusionne pas son travail. Hermes `direction` conserve son rôle de préparation des mandats pour validation. Hermes `audit` conserve sa contre-expertise en lecture seule, distincte du développeur et du rédacteur ; ChatGPT, auteur du présent projet, ne peut en produire l’avis indépendant. Un accès effectif à l’auditeur doit être établi avant de lui attribuer une intervention ; une indisponibilité n’autorise pas son remplacement silencieux ni une auto-revue.

Les tests d’acceptation sensibles restent confiés à un intervenant distinct du développeur ; l’audit reste distinct du développeur et du rédacteur. Ces passages sont séquentiels : un seul travail et un seul intervenant actif à la fois. Le coordinateur constate la fin effective de chaque intervention et de ses processus avant la suivante.

## 4. Entrée en vigueur et opérations Git

Le transfert ne prend effet qu’après validation explicite du présent changement, intégration autorisée et CI verte sur le commit intégré de `main`. Il ne rétroagit pas au 30 décembre. Avant cette entrée en vigueur, les règles actuelles restent applicables : le seul coordinateur autorisé au commit est Hermes `default`. L’application et le commit de cette gouvernance doivent donc être réalisés par un acteur expressément autorisé sous les règles en vigueur ; ce projet ne confère pas d’avance ces pouvoirs à ChatGPT.

Ce changement de gouvernance est exclu de la délégation de fusion de production. Il exige les autorisations distinctes du propriétaire pour l’application, le commit, le push vers la branche nommée, la PR et la fusion selon les règles actuelles. La préparation demandée ici n’accorde aucune de ces autorisations. Réception humaine : requise pour le présent mandat de gouvernance ; le propriétaire seul la prononce.

Après prise d’effet, ChatGPT exerce la délégation existante pour les seuls travaux expressément approuvés et confiés, avec les restrictions du mandat. Contrôles et avis indépendant favorable précèdent le commit ; la revue finale porte sur le SHA exact de la tête à fusionner. Une modification de tête exige nouvelle revue et nouveaux contrôles applicables. Une divergence de base suspend toute la chaîne et exige une nouvelle décision explicite avant reprise ; aucune mise à jour de branche ou relance autonome n’est autorisée par la formule « reprendre la revue ». Échec de contrôle : arrêt.

Ni écriture directe sur `main`, ni passage en force, ni affaiblissement des protections, ni déploiement. La délégation vise explicitement les §5 et §6 et ne dispense pas de l’arrêt en fin de lot des §1 et §10. Chaque mandat doit préciser les exigences de réception humaine ; en cas de doute, le propriétaire décide avant fusion.

## 5. Conditions vérifiées pour P-2 → P-3 → P-4

L’autorisation PROD-01 A du 29 décembre existe dans chacun des trois tickets. Elle n’est pas recréée par ce mandat. Le transfert seul n’autorise ni départ ni passage automatique au lot suivant. Chaque passage exige un constat de fin du lot précédent et un contrôle de ses propres conditions, consigné par le coordinateur sous les autorisations existantes ; une ambiguïté d’autorisation ou une condition d’arrêt impose une décision explicite du propriétaire.

| Étape | Conditions avant départ | État observé au 1er janvier 2027 |
|---|---|---|
| Gouvernance | Validation, intégration autorisée, CI de `main` verte sur le nouveau commit | Projet seulement ; non appliqué |
| P-2 | Gouvernance effective ; base fraîche confirmée ; sortie des anciens intervenants et processus ; archive/index des décisions PROD-01 A et P2-01 A ; annotation datée de R4 avant implémentation ; critères et rôles indépendants assignés | Autorisation nº 62 présente ; PR nº 61 intégrée ; CI de cette base réussie. R4 conserve les questions historiques sans annotation du 29 décembre ; les archives de ces décisions sont absentes de l’arbre examiné. Arrêt des processus non établi par les lectures GitHub |
| P-3 | P-2 intégré, CI verte sur `main`, avis indépendant sur sa tête finale, réception humaine si requise ; nouveau constat de base et de fin d’intervention ; mandat nº 63 archivé et critères précisés | Dépendance non satisfaite : aucune intégration P-2 sur la base examinée |
| P-4 | P-3 intégré et CI verte ; mêmes contrôles et passage supervisé ; mandat nº 64 archivé | Dépendance non satisfaite : aucune intégration P-3 sur la base examinée ; arrêt obligatoire pour réception manuelle du propriétaire |

P-2 conserve MEC-0010 M10-C05 à C09/C11 et MEC-0008 M8-C18 à C22 : coûts 2/2/4 TU, posture et premier pas atomiques, rotations composées volontaires et de tir, vue et tir depuis l’œil penché, un contrôle de riposte par action admissible sans doublon. P2-01 A fixe la planification sur mémoire autorisée ; un pas bloqué en réel est refusé sans coût de ce pas ni exception, avec révélation par obstruction M6-C12 à la première portion physiquement bloquée, sous ressources suffisantes et durée existante. Aucune mémoire omnisciente ni vue artificielle. Tester les deux divergences de `BattleWalk.Communicated`, dont le demi-tour, avec batailles jumelles. Le pas de découverte avec redressement implicite reste exempté ; un penché volontaire découvrant un ennemi déclenche le contrôle normal. Conserver C2–C5, coûts minimaux, non-fuite, déterminisme et performances. Aucun changement Godot, IA, overwatch ou équilibrage.

P-3 conserve deux boutons et deux touches libres, retour au neutre au second appui sur le côté actif, état/coût/refus, aperçu de tir avec rotation et message de ligne de tir absente. Aucun aperçu de perception ; dessin, sélection et clic consomment le volume commun du moteur, mémoire distinguée et sans fuite. Contrôles de fumée, captures et non-régression ; visualisations T4a exclusivement debug.

P-4 certifie par tests les situations de la touche A, angle de ferme, riposte, refus contre mur d’arête et diagonale. Qualifier les 125 cas de fentes comme limites géométriques, sans les déclarer tous jouables ; distinguer 18 égalités acceptées et quatre provisoirement tolérées en (7,8) vers (12,1). Vérifier légalité, orientation, atteignabilité, pertinence tactique et, pour les fentes, portée, vue, connaissance et aperçu disponible. Documenter les impossibilités. Guide macOS reproductible et grille manuelle ; aucun essai manuel présumé. Aucun rééquilibrage.

Pour chaque lot : mandat distinct et archivé, branche dédiée, tests historiques inchangés, tests d’acceptation indépendants, rapport, avis indépendant sur le SHA final, PR dédiée en brouillon. Contrôles communs de MEC-0010 §9–10 : build, tests, format, hooks, fumée client, CI et traçabilité simulation quand applicable. Après chaque intégration, vérifier la CI du commit exact de `main` avant le passage suivant. P-4 s’arrête pour réception du propriétaire. Ni P-5, ni T2, ni overwatch ne sont ouverts. La mention historique de parallélisation P-3/P-4 ne s’applique pas à cette séquence supervisée.

## 6. Réception du changement de gouvernance

Critères : diff limité aux quatre chemins ; ancien titulaire remplacé dans toutes les attributions courantes, sans altération des archives ; audit indépendant et rôle de Claude Code inchangés ; aucun abaissement du harnais, de la CI ou des protections ; réserves GOV-01 A traitées ; base et tête exactes tracées ; SHA-256 du mandat conforme à l’index ; rapport honnête sur les opérations effectivement exécutées.

Une nouvelle contre-expertise indépendante doit examiner le diff complet avant tout commit autorisé, puis la tête finale avant fusion. L’avis du 29 décembre concerne uniquement `e103c42bcd0552499f9103d9f7dbd8a9f244e8bd` et ne valide pas cette proposition. CI de la future PR et CI post-fusion restent à obtenir. Ne pas modifier le présent rapport de préparation pour lui faire annoncer une exécution : ajouter les preuves d’exécution et de réception dans un document distinct sous autorisation.

Fin du mandat proposé. Aucune modification du dépôt ni mission de développement, de test ou d’audit n’est exécutée par cette préparation.
