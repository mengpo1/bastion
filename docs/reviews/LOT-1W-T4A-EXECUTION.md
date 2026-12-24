# LOT-1W-T4a — Riposte des unités

**Date :** 23 décembre 2026. **Base :** `main` `9860c8d` (PR nº 55 et 54 fusionnées, CI verte). **Branche :** `claude/project-thread-rb2vjh`. **Fiche :** `MEC-0008`, M8-C18 à M8-C22, M8-I07, M8-I08, critères de la section 17.

*(Ajout du 24 décembre 2026 : l'affichage des échanges de tirs décrit ici a été revu par le LOT-1W-T4a-R1, `LOT-1W-T4A-R1.md`.)*

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-T4A-NOCTURNE-transcription.md`, avec ses quatre arbitrages complémentaires.

## Résumé

- **Riposte.** Après chaque pas (sauf le pas de découverte), posture, tir ou rechargement accepté, les ennemis qui voient l'unité et ont l'initiative répondent par un tir instantané, une fois chacun, aux coûts ordinaires. Une riposte n'en provoque pas d'autre. Elle arrête la marche.
- **Réserve Hostile.** Les Hostiles gardent 15 TU. Seule exception : recharger un chargeur vide. Avec 60 TU, un tir visé puis un instantané, au lieu de deux visés.
- **Restitution.** Tirs et ripostes sont donnés dans l'ordre de résolution. La chance figure sur les ripostes du Joueur, jamais sur celles des ennemis. Pendant une relecture, rien n'est annoncé avant son pas.

**Effet en jeu** (scénario de la touche A) : « se lever, tirer, se rabaisser » n'est plus gratuit. P4 essuie quatre ripostes pour un tir. P1 perd 21 points de vie s'il gagne le muret d'une traite.

## Fichiers

- **Moteur** (`src/Bastion.Simulation/Battle/`) : `Combat/Riposte.cs`, nouveau (105 lignes) ; `Combat/HostileController.cs`, `CombatCommands.cs`, `CombatResults.cs`, `CombatState.cs`, `CombatText.cs`, `ShotResolution.cs` ; `BattleActions.cs`, `BattleWalk.cs`, `BattleResults.cs`.
- **Client** : `BattleScene.cs`, `BattleBoard.cs`, `BattleSmokeTest.cs`, `README.md` ; `CombatScenario.cs`, commentaires seulement.
- **Tests** : quatre fichiers `Riposte*AcceptanceTests.cs` (132 cas), écrits par un agent distinct du développeur ; les cas issus de la relecture ont été ajoutés par le coordinateur.
- **Documents** : mandat et index, ce rapport, `LOT-1W-T4A-RELECTURE.md`, `LOT-1W-T4A-RECEPTION.md`, captures.

Harnais, CI, `CLAUDE.md` et registres (`docs/gameplay/`, `docs/decisions/`, `docs/references/`) inchangés.

## Choix techniques

- La riposte réutilise la planification et la résolution des tirs ordinaires ; aucun second calcul de chance.
- L'initiative compare les parts de TU par produits croisés entiers, sans flottant.
- Une seconde catégorie de cause d'interruption de marche (`Riposte`) complète la découverte.
- Les ripostes sont résolues dans la commande qui les provoque : l'état rendu est toujours complet.

## Tests existants adaptés

51 cas échouaient, tous parce que leurs attendus précédaient la réserve ou la riposte. Aucun n'est supprimé ni désactivé.

| Fichier | Adaptation | Raison |
|---|---|---|
| `CombatHostileAcceptanceTests` | TU des Hostiles relevées de 15 ; soldats sans TU ; attendus recalculés (mode, tir à 0 %, rechargement) | un tir visé exige 39 TU (24 + 15) ; isoler le tir Hostile des ripostes |
| `CombatPerceptionAcceptanceTests`, `CombatPhaseMemoryAcceptanceTests`, `CombatMemoryMessageAcceptanceTests`, `CombatShortRangeAcceptanceTests` | données seulement : TU, chargeur vide | mêmes raisons |
| `CombatScenarioTests` | suites exactes de tirs et ripostes ; tirages imposés aux marches et postures | les ripostes consomment des tirages |
| `CombatScenarioTests.Low_wall_…` | renommé : « …_back_down_out_of_every_line_of_fire » au lieu de « …_without_being_hit » | H1 riposte maintenant quand P1 se découvre |

Deux attendus changent de contenu : le tir à 0 % n'est plus suivi d'un rechargement (la réserve l'interdit), et la suite tir, rechargement, tir demande 75 TU au lieu de 60 ; un cas la couvre.

## Vérifications

Exécutées localement sous Linux ; la CI est donnée dans la PR.

| Commande | Sortie | Code |
|---|---|---|
| `dotnet build -c Release` | 0 avertissement, 0 erreur | 0 |
| `dotnet test -c Release` | 1 493 réussis, 0 échec (1 359 avant le lot) | 0 |
| `dotnet format --verify-no-changes` (solution et client) | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |
| `dotnet build` du client | 0 erreur | 0 |
| contrôle fumée du client, sans écran | réussite, 3 min 13 s | 0 |

- **Relecture indépendante** : conforme avec réserves, quatre constats mineurs, corrigés ; 21 mutations du moteur, 18 tuées, une couverte depuis, deux jugées équivalentes. **Contre-vérification** : corrections confirmées, trois inexactitudes du guide corrigées.
- **Guide** : chaque situation rejouée dans le moteur par le développeur, puis par le relecteur.
- **Performance** : 2,6 à 3,8 ms par action avec ripostes. Un pas isolé prend environ 0,25 s, dû au calcul de la marche et non aux ripostes.

## Limites

- Client contrôlé sous Linux, sans essai sous macOS.
- Le contrôle fumée approche de sa limite de 300 s en CI : 210 s sur `main`, et ce lot y ajoute environ 16 s. Un prochain lot devra le surveiller.
- Une riposte de soldat à un rechargement ennemi laisse deviner ce rechargement, qui n'est pas annoncé.
- Une touche de commande pendant une relecture efface aussitôt les marques des ripostes ; le journal les garde (M8-C23).
- Le panneau de débogage, pour la vue d'un autre camp, montre l'état final pendant une relecture : comportement antérieur.

## Points soumis au propriétaire

1. **Réception manuelle** : `LOT-1W-T4A-RECEPTION.md`.
2. **Équilibrage, à observer** : volume de feu ennemi, et coût de la traversée de P1 vers le muret. Aucun paramètre n'a été modifié.
3. **Annotation de l'état d'implémentation** de T4a dans `MEC-0008` : non faite, à autoriser après la réception.
4. **Fusion** : non autorisée par le mandat ; la PR reste en brouillon.
