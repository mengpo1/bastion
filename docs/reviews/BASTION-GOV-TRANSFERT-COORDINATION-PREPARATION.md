# Bastion — Vérification préparatoire du transfert de coordination

Date : 1er janvier 2027 (Europe/Paris). Statut : préparation seulement, sans modification du dépôt ni lancement de mission.

## Constats directs

- `main` observée : `d14638ce310f3b5376f74113b1515ce6b6714868`, fusion de la PR nº 61. Le contenu de `CLAUDE.md` au SHA demandé est celui de cette base.
- [CI 52594302510](https://github.com/mengpo1/bastion/actions/runs/52594302510), job [build-test 162743543552](https://github.com/mengpo1/bastion/actions/runs/52594302510/job/162743543552) : completed/success sur ce SHA. Compilation, format, tests .NET, hooks et contrôle fumée Godot sont réussis. L’étape de traçabilité PR est ignorée sur cet événement push ; l’étape hors PR est réussie. Ce succès ne couvre pas le diff préparé.
- [Règles Main 26799539](https://github.com/mengpo1/bastion/rules/26799539) : actives sur `refs/heads/main`, suppression et mise à jour non fast-forward interdites, PR requise, contrôle `build-test` requis, aucun acteur de contournement déclaré, utilisateur courant sans droit de contournement. Nombre d’approbations GitHub exigées : zéro ; l’obligation documentaire d’avis indépendant demeure et ne doit pas être confondue avec ce réglage.
- L’API de protection classique renvoie 403 ; ses paramètres ne sont donc pas vérifiés. Cela ne remet pas en cause la lecture directe du ruleset ci-dessus.
- Les tickets [62](https://github.com/mengpo1/bastion/issues/62), [63](https://github.com/mengpo1/bastion/issues/63) et [64](https://github.com/mengpo1/bastion/issues/64) sont ouverts, sans commentaire, avec autorisation PROD-01 A et attribution Hermes default. Une seule PR ouverte a été renvoyée, nº 33, noyau géométrique exploratoire ; aucune PR P-2/P-3/P-4 ni de transfert dans cette collection.
- MEC-0010 conserve la réception technique avec réserves de P-1 et R2–R4 de BASTION-002. L’annotation R4 du 29 décembre et les archives PROD-01 A/P2-01 A ne sont pas présentes dans l’arbre examiné. Le ticket nº 62 impose leur archivage et l’annotation avant implémentation.
- [Studio nº 27](https://github.com/mengpo1/studio/issues/27), version mise à jour à 07 h 34 (Paris), rapporte la demande de relais du 30 décembre et l’absence de mission P-2 lancée. Ce tableau n’est ni le message original du 30 décembre ni une inspection des processus Hermes/Claude Code.

## Réponse aux six réserves de GOV-01 A

| Réserve | Traitement proposé |
|---|---|
| Coordinateur non nommé | ChatGPT nommé dans les rôles, le titre de délégation et les attributions courantes ; Hermes default cesse la coordination à l’entrée en vigueur |
| Changement de base | Arrêt de toute la chaîne et décision explicite avant reprise ; changement de tête traité séparément par nouvelle revue et contrôles sur SHA exact |
| Autorisations distinctes | Renvoi explicite aux §5 et §6, limites du mandat et exclusion de l’ouverture du lot suivant |
| Avis avant commit | Rappel explicite dans la délégation ; avis final sur SHA exact avant fusion |
| Réception humaine | Exigence fixée par mandat, doute soumis au propriétaire ; réception de cette gouvernance requise ; P-4 explicitement arrêté pour réception |
| Traçabilité | Mandat versionné, ligne d’index avec SHA-256 et présent rapport de préparation ; aucun statut d’exécution inventé |

## Conditions de reprise

La fusion de nº 61 et sa CI verte sont établies. La formalisation du relais, la preuve de sortie des intervenants, la confirmation fraîche de la base, l’archivage des décisions et l’annotation R4 restent à traiter avant P-2. P-3 exige P-2 intégré et CI verte ; P-4 exige P-3 intégré et CI verte, puis réception manuelle. Les contrôles et critères détaillés figurent au §5 du mandat proposé. La préparation ne lève aucun de ces prérequis.

Le plan d’implémentation est non normatif et contient des formulations historiques antérieures à T4a et aux décisions P2-01 A. Les annotations normatives et le mandat nº 62 priment : conserver la riposte de T4a, l’exemption du pas de découverte avec redressement implicite et les décisions de connaissance ; ne pas appliquer littéralement l’ancienne absence de réaction du plan. Aucune réécriture du plan n’est incluse dans cette gouvernance.

## Vérifications et limites

Accès aux dépôts limité aux lectures GitHub. Le diff est construit à partir des deux fichiers sources figés ; les nouveaux documents ne prétendent pas avoir été intégrés. Dans une copie documentaire isolée sans dépôt Git : `git apply --check --verbose` et `git apply --check --whitespace=error-all` réussis, codes 0 ; les quatre chemins sont effectivement examinés. Une application à cette copie, distincte du dépôt, est ensuite comparée octet pour octet aux quatre fichiers attendus. L’index historique est conservé comme préfixe exact ; l’empreinte SHA-256 du mandat correspond à la ligne ajoutée. Ces contrôles locaux ne constituent pas une CI ni un avis indépendant.

Aucun clone ou checkout du dépôt, aucun commit, push, PR, commentaire, publication GitHub, changement de règle, fusion, mission ou message externe. Aucun test applicatif réexécuté et aucun avis indépendant nouveau obtenu. L’indépendance du présent auteur n’est pas revendiquée. Le SHA d’une future tête n’existe pas encore ; il devra être inscrit dans les preuves de sa revue, sans réutiliser l’avis historique du 29 décembre.
