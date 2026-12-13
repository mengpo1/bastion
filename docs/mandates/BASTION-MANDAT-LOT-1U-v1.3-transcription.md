# BASTION — MANDAT LOT-1U v1.3 — Clôture de U1

## 1. Configuration IA

* Coordinateur : Sonnet, Medium.
* Correction et vérification du test : Sonnet, Medium.
* Documentation : Sonnet, Medium.
* Git : Sonnet, Low.

Utiliser les paramètres natifs disponibles. Signaler les substitutions dans le bilan de session.

## 2. Références

PR nº 45.

Branche autorisée : `claude/lot-1u-u1-marche-basse`.

Commit de départ :

`91617b955019d4ab42e8d1fad835fdd7d19ff8f7`

Base main :

`cf9b34c6557beb20939ff0cc666ccef9e2f98482`

Vérifier ces références avant intervention.

## 3. Validation du propriétaire

Validation manuelle U1 :

* Marche accroupie : Satisfaisant.
* Lisibilité du trajet : Satisfaisant.
* Affichage des coûts et ressources : Satisfaisant.
* Interruption et perception : Satisfaisant.
* Ergonomie générale et fluidité : Satisfaisant.
* Observations : Aucune.

Les cinq critères sont validés.

## 4. Arbitrages définitifs

A1 — Conserver le refus NoMovementRules lorsqu'un scénario ne définit aucun barème général de marche, même si le profil possède un barème de marche basse.

A2 — Tolérer les attributions Git automatiques imposées par l'environnement. Aucun identifiant de modèle ajouté volontairement aux livrables techniques. Ne pas réécrire l'historique.

A3 — Reporter l'agrandissement de l'abri de P4.

A4 — Le propriétaire autorise l'annotation de l'état d'implémentation de MEC-0009 après fusion de U1.

A5 — Le propriétaire autorise ChatGPT à fusionner la PR nº 45 après correction du test, archivage de la validation manuelle et réussite de la CI.

## 5. Correction

Dans `tests/Bastion.Simulation.Tests/Battle/LowWalkAcceptanceTests.cs`, renforcer le test :

`WithoutAScenarioScale_StandingIsRefusedNoMovementRules_AndKneelingIsConsistent`

Exiger explicitement NoMovementRules pour les trois commandes concernant l'unité agenouillée :

* calcul de zone ;
* ordre de marche ;
* aperçu.

Vérifier l'absence de modification d'état et de débit.

Supprimer l'alternative du test qui admet actuellement une exécution réussie.

Adapter son nom et son commentaire à l'arbitrage A1.

Aucune modification de la simulation.

## 6. Documentation

Archiver la validation manuelle et les arbitrages du propriétaire dans le rapport U1.

Distinguer l'essai graphique réalisé par le propriétaire des contrôles headless réalisés par les agents.

Archiver et indexer le présent mandat.

Ne pas modifier MEC-0009 avant la fusion.

## 7. Publication et arrêt

Autorisation de commit et de push sur la seule branche de la PR nº 45.

Exécuter les contrôles applicables et vérifier la CI.

Ne pas modifier le client, le moteur, le scénario, le registre, CLAUDE.md ou le harnais.

Ne pas ouvrir de nouvelle PR.

Ne pas fusionner : ChatGPT réalisera cette opération conformément à A5.

S'arrêter après publication du correctif et confirmation de la CI.

Communiquer le SHA final et les résultats des contrôles.
