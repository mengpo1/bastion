BASTION — MANDAT DE CLÔTURE LOT-1W

Autorisation explicite du propriétaire : option A.

1. Fusionner successivement les PR 49, 50 et 51 dans main, par merge commit, après vérification des SHA validés (fda2784, da8268c et 652323b).
2. Résoudre les conflits documentaires en conservant toutes les inscriptions historiques et les entrées de l'index des mandats.
3. Basculer la base de la PR 51 vers main après la fusion de la PR 50.
4. Vérifier la CI après chaque intégration, y compris sur main. Contrôler chaque nouveau SHA résultant des résolutions de conflits avant fusion.
5. Actualiser l'état d'implémentation de T1 dans MEC-0008, conformément aux essais manuels validés (14/14).
6. Vérifier l'intégrité finale du registre, des 34 arbitrages et des transcriptions.
7. Publier le rapport de clôture avec les SHA, commits de fusion et résultats réels de CI.

Les opérations Git et publications documentaires nécessaires à ce mandat sont autorisées.

Restrictions : aucun rebase, aucun force-push, aucune suppression de branche, aucune modification fonctionnelle, aucune modification du harnais. Arrêt en cas de conflit inattendu ou de CI en échec.

Ne pas rouvrir les arbitrages validés. Ne pas lancer T1b, T4a, P-1 ou T2.
