# BASTION — LOT-1L — Mandat initial de relecture indépendante (archive historique)

> **Historique actualisé :** ce document avait initialement été rédigé comme **projet non autorisé et non exécuté**. Une relecture indépendante distinctement mandatée a ensuite été **réalisée en lecture seule le 29 novembre 2026** sur la PR #31, commit `7bd7faae08173fd5be3b0eec70d56ec59e3e99c4`. Rapport original de 705 lignes, SHA-256 `ee22b6eea9d973bf92f11d74823b60e6b7a95a4daf96207633cf370d67ca6e42`, conservé hors dépôt et non publié. Les instructions ci-dessous conservent leur rôle de **mandat proposé à la date initiale**, pas un nouveau mandat à exécuter.

> **Note de publication LOT-1L (29 novembre 2026) :** copie du dossier préparatoire, proposée dans une **PR documentaire brouillon** par autorisation distincte du propriétaire. Les mentions « hors dépôt » et « publication non autorisée » décrivent l’état **au moment de la rédaction source**, non l’autorisation documentaire ultérieure. Les contrats, interfaces et modèles techniques ci-dessous **restent des propositions à vérifier**, non des décisions d’architecture ni un mandat d’implémentation. MEC-0005 demeure globalement `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.


## Objectif

Examiner les documents du présent dossier LOT-1L publiés pour relecture dans une PR brouillon, la validation **fonctionnelle et restreinte** du propriétaire du 29 novembre 2026, et le registre de Bastion à `main` au commit `c18cba805208ba66ac1a80009d1fd01c3fa4451c` (ou indiquer toute différence si le dépôt a changé).

## Vérifications demandées

1. **Exactitude de la décision.** La fiche doit décrire exactement le premier incrément du cadrage LOT-1L et les QO/A/B ratifiés, sans faire passer MEC-0005 globalement de `reportée` à `acceptée` et sans attribuer au propriétaire les hypothèses techniques du rédacteur.
2. **Périmètre.** Comparer point par point les exclusions de la fiche avec MEC-0005 §6 et la matrice de 100 critères du LOT-1K : 69 `V`, 21 `C`, 2 `O`, 7 `X`, 1 `P` ; s'assurer que `X` et `O` ne deviennent pas exigences exécutables.
3. **Contrats CT-01 à CT-13.** Identifier les interfaces et invariants réellement déductibles du dépôt, les architectures proposées, et toute règle de gameplay nouvelle non annoncée. Vérifier en particulier les CT-03/07/08/09/10/12 et la séparation connaissance/état réel.
4. **Géométrie.** Relire `Rational`, `Surd`, `Collision`, `StepGeometry`, `MovementModel`, `PathSearch` : établir si l'approche exacte peut être généralisée aux **rectangles orientés d'unités** et à leurs balayages, sans prétendre l'avoir démontré par simple lecture. Fournir les cas limites non couverts ; aucun chiffre de tolérance inventé.
5. **Ressources et états.** Examiner MEC-0004 §3.1/3.2, `TurnRules`, les déclenchements de phases et les deux suspensions A-10.3/B-3/B-6, pour détecter les contradictions.
6. **Parité.** Exiger une méthode de preuve pour les scénarios mono-unité MEC-0003 comparables, sans simuler ni revendiquer des tests non exécutés.
7. **Gouvernance.** Identifier toute phrase qui pourrait être prise à tort pour un mandat d'implémentation, une permission GitHub ou une preuve de fidélité OXCE.

## Livrable attendu

Rapport indépendant avec identifiant par anomalie, gravité, référence exacte (fichier/ligne), impact, correction rédactionnelle ou **nouvel arbitrage** explicitement requis ; verdict séparé sur (i) la **fiche d'acceptation fonctionnelle**, (ii) la **complétude des contrats techniques**, (iii) la **préparation d'un mandat exécutable**.

## Restrictions

**Lecture seule**, aucun changement dans `mengpo1/bastion`, `CLAUDE.md`, `docs/gameplay/`, code, tests, branches, commits ou PR. Aucune approbation globale de MEC-0005 ni mandat d'implémentation n'est implicite. La revue ne peut pas s'auto-déclarer acceptation du propriétaire. Ne pas publier les archives historiques de travail ou les transcriptions privées.

**Ce texte était un projet de mandat de revue à la date de sa rédaction.** La revue du 29 novembre 2026 a ensuite été réalisée sous une autorisation distincte. Sa conclusion ne constitue pas une acceptation du propriétaire ni un mandat d’implémentation.
