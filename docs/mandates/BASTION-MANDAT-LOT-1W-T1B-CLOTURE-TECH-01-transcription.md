BASTION — MANDAT DE CLÔTURE T1b-R1 ET LOT-1W-TECH-01

Autorisation du propriétaire : option A. Réception manuelle de c736e0f : 12/12 conformes, aucune observation.

1. Fusionner la PR 53 par merge commit, après contrôle du SHA c736e0febbe97f329d20860cdd01b1d54c9654c7 et CI verte. Vérifier la CI de main.
2. Archiver la réception et actualiser l'état d'implémentation de MEC-0008 : T1b validée et intégrée. Conserver intégralement le texte historique. Publier cette actualisation documentaire sur une branche dédiée, sans fusion supplémentaire non autorisée.
3. Réaliser un lot technique distinct LOT-1W-TECH-01, depuis main après intégration de T1b. Reproduire le risque de mutation des listes BaseAccuracy et DistanceLossHalfPoints de CombatTables. Corriger par copie immuable suivant le modèle ValueList déjà adopté pour WeaponMode.DistanceProfile. Tester la mutation des collections initiales après création, l'impossibilité de modifier les listes exposées et la stabilité des probabilités. Ne changer aucune valeur, règle ou comportement de jeu.
4. Effectuer les contrôles du harnais, les tests complets, la CI et une relecture indépendante ciblée. Publier le rapport et la PR technique en brouillon.
5. S'arrêter à la livraison. Aucun changement du harnais, aucune fusion supplémentaire sans autorisation explicite. T4a et tous les lots suivants restent suspendus.
