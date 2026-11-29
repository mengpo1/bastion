# LOT-1L — Risques, limites et décisions différées

> **Note de publication LOT-1L (29 novembre 2026) :** copie du dossier préparatoire, proposée dans une **PR documentaire brouillon** par autorisation distincte du propriétaire. Les mentions « hors dépôt » et « publication non autorisée » décrivent l’état **au moment de la rédaction source**, non l’autorisation documentaire ultérieure. Les contrats, interfaces et modèles techniques ci-dessous **restent des propositions à vérifier**, non des décisions d’architecture ni un mandat d’implémentation. MEC-0005 demeure globalement `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.


**Analyse préparatoire, non normative.** Les risques sont déduits des règles et du code inspectés ; leur classement ci-dessous n'est pas un résultat de relecture indépendante.

| ID | Risque ou lacune | Enjeu | Réponse préparatoire, sans décision implicite |
|---|---|---|---|
| RL-01 | Des volumes orientés d'unités sont différents des pavés fixes MEC-0003 ; leur balayage continu pendant une rotation n'est pas démontré par le code existant | **Élevé** : collision fausse, contact interdit ou chevauchement autorisé | Étudier extension de prédicats exacts, produire démonstration/contre-exemples et tests aux limites avant de fixer une tolérance ou de coder |
| RL-02 | `MovementModel.PlanStep` met en cache des plans pour une **carte fixe** ; l'occupation par unités peut varier, et la connaissance autorisée être différente selon le camp | **Élevé** : fuite d'information / repli diagonal indu | Séparer cache statique et décisions dépendant de la vue et de la vérité physique ; fixer le passage choisi au plan |
| RL-03 | Les couches « observation de l'unité », « connaissance du camp » et « vérité physique » ne disposent pas d'un contrat de données complet | **Élevé** : omniscience ou révélation tardive / filtrée malgré S11 | Définir des fixtures de connaissances autorisées avec origine ; ne pas ajouter radio/LoS/mémoire générale |
| RL-04 | A-10.6 exige un état initial atomique, mais les formats et codes d'erreur ne sont pas validés | **Moyen** : erreurs silencieuses et état partiel | Préparer un schéma d'entrée et un catalogue d'erreurs, à revoir techniquement ; aucune réparation silencieuse |
| RL-05 | QO-10 permet des profils, mais ne fixe pas leur priorité par rapport aux valeurs par unité | **Moyen** : désaccords implicites d'équilibrage | Exiger un jeu de paramètres **effectifs** complet par unité lors du premier incrément ; ne pas décider de priorité cachée |
| RL-06 | Enchaînement des phases et suspension présentent des cas limites avec 0 TU, 0 unités aptes, récupération préalable | **Élevé** : cycle infini ou compteur inexact | Tests de séquence et preuves sur les deux motifs A-10.3/B-3, priorité logique et compteur B-6 |
| RL-07 | Le terme « événement pendant un pas engagé » demeure ouvert | **Élevé** si développé hors périmètre : coût/réaction inventés | Ne pas traiter ces événements dans le premier incrément ; pas sans événement physique engagé seulement (B-4) |
| RL-08 | Des documents LOT-1K fusionnés conservent des bandeaux qui disent « PR non fusionnée » et « hors dépôt » | **Faible** : ambiguïté de provenance, pas un problème de gameplay | Les qualifier d'historiques, corriger uniquement sous futur mandat documentaire distinct, sans altérer les décisions QO/A/B |
| RL-09 | Les 100 scénarios LOT-1K sont des critères, non des tests exécutés | **Moyen** : confusion entre validation documentaire et qualité du moteur | Matrice de couverture, tests ultérieurs sous mandat autorisé, sorties et CI réellement observées |
| RL-10 | Une « validation du premier incrément » pourrait être interprétée comme l'acceptation de MEC-0005 entière | **Élevé** : violation de gouvernance | Maintenir globalement `MODIFICATION-PROPOSEE`, `reportée`, `non commencé` et distinguer la sous-décision fonctionnelle |

## Points ouverts qui **ne bloquent pas** la simple acceptation fonctionnelle restreinte

- Tolérance géométrique, robustesse des prédicats, structures et interfaces C#.
- Format de scénario et provenance des connaissances de test ; protocoles exacts de refus.
- Paramètres et résolution des profils en données d'entrée.
- Documentation des tests complets MEC-0003/MEC-0004 et des cas aux limites.
- Détails d'architecture de `BattleState`, localisation de la sélection et mécanismes de contrôle reproductibles.

Ces points **devront** être vérifiés avant qu'un mandat d'implémentation puisse être proposé comme prêt. Ils ne sont pas acceptés automatiquement par le choix fonctionnel du propriétaire.

## Points fonctionnels volontairement **reportés**

- Événements pendant un pas déjà engagé, combats, IA active, dégâts, réactions, esquives, sauts/chutes, réveils, portes et verticalité.
- Ligne de vue, communications/radio et mémoire persistante en régime général ; reprise d'une suspension, issue de bataille.
- Ordre/effet du ciblage sur relations entre camps (`T1K-48`), et hypothèse selon laquelle deux graines différentes **devraient** donner des sorties différentes (`T1K-45`).

Aucun « refus » ou comportement positif n'est déduit de ces derniers points au titre du premier incrément. S'ils deviennent nécessaires, il faudra une **nouvelle décision de conception**.
