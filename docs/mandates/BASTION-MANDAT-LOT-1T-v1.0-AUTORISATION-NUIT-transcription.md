BASTION — LOT-1T — Autorisation de travail autonome en mode nuit
Je serai indisponible pendant plusieurs heures.
Priorité 1 — Réalisation du LOT-1T
Exécuter intégralement le mandat LOT-1T v1.0, dont les orientations A à E sont validées.

* Formaliser MEC-0007.
* Développer les postures et la perception tactique.
* Intégrer les nouvelles mécaniques au client Godot.
* Construire le scénario tactique jouable.
* Effectuer les tests, les relectures et les corrections nécessaires.
* Publier la PR en brouillon et vérifier la CI.

Appliquer pleinement la nouvelle organisation du développement : autonomie technique, parallélisation des agents, simplicité et qualité proportionnée aux risques.
Ne pas interrompre les travaux pour des décisions purement techniques.
Priorité 2 — Consolidation
Une fois le LOT-1T terminé :

* vérifier la cohérence globale des nouvelles mécaniques ;
* contrôler les performances sur des cartes et des effectifs représentatifs d'une bataille tactique ;
* rechercher les régressions et les fuites d'informations ;
* vérifier l'ergonomie et la lisibilité du scénario jouable ;
* corriger les anomalies confirmées dans le périmètre autorisé.

Privilégier les situations de jeu réalistes plutôt que les démonstrateurs techniques isolés.
Ne pas engager de refactorisation générale ni multiplier les contrôles redondants.
Priorité 3 — Préparation du combat
Si les travaux précédents sont terminés et satisfaisants, préparer une proposition synthétique pour le prochain incrément, réunissant :

* caractéristiques des personnages ;
* équipement et inventaire ;
* armes à une et deux mains ;
* munitions et rechargement ;
* modes de tir ;
* précision ;
* distance et couverture ;
* dégâts, blessures et élimination ;
* articulation avec les TU et l'énergie ;
* préparation de l'IA tactique et des conditions de victoire.

Réutiliser les acquis de Kowlting et les études existantes d'OXCE.
Proposer un découpage permettant d'atteindre rapidement un premier affrontement tactique complet et jouable.
Ne pas rechercher immédiatement l'exhaustivité.
Ne pas implémenter ces nouvelles mécaniques sans validation du propriétaire.
Autonomie et restrictions
En cas de blocage fonctionnel, consigner la question, les options, leurs conséquences et la recommandation retenue. Poursuivre les travaux indépendants.
Les autorisations Git du LOT-1T restent applicables.

* Aucune fusion.
* Aucune modification directe de main.
* Aucun contournement du harnais.
* Aucune modification non autorisée des règles adoptées.
* Aucun changement de direction graphique.
* Aucune reprise de code, données ou assets d'OXCE.

Rapport de retour
Présenter un rapport consolidé et concis comprenant :

* les fonctionnalités réalisées ;
* les résultats des contrôles et de la CI ;
* les performances mesurées ;
* les anomalies corrigées et les limites restantes ;
* les liens GitHub ;
* la procédure de validation manuelle ;
* les décisions indispensables du propriétaire ;
* la proposition du prochain incrément.

Je souhaite retrouver un prototype stable, jouable et cohérent, plutôt qu'une accumulation de travaux préparatoires.
