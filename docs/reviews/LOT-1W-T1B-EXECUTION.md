# LOT-1W-T1b — Précision de courte portée, mémoire de phase et commandes pendant la relecture

**Date :** 23 décembre 2026. **Base :** `main` `43f1a4b`. **Branche :** `claude/project-thread-xssw3k`. **Fiche :** `MEC-0008`, M8-C15, M8-C16, M8-C23, sections 15 et 17.

**Mandats.** v1.0 : `docs/mandates/BASTION-MANDAT-LOT-1W-T1B-v1.0-transcription.md`, texte reçu après la première livraison (commit `6ca25c9`), réalisée d'après la fiche et la section 3 du projet non normatif `LOT-1W-PROJETS-MANDATS-T1B-T4A.md`. Correctif R1 : `docs/mandates/BASTION-MANDAT-LOT-1W-T1B-R1-transcription.md`, qui prévaut sur la v1.0 là où ils diffèrent.

## Résumé

- **Précision (M8-C15).** Chaque mode de tir porte un profil de distance. Fusil de dotation : instantané +15 jusqu'à 3 cases, visé +25 jusqu'à 3 cases, nul à partir de 6. La précision brute est bornée à 100 avant l'exposition ; un tir visé à découvert peut atteindre 100 %. Calcul exact en entiers, un seul arrondi.
- **Mémoire (M8-C16).** Un ennemi conscient vu pendant la phase d'un camp reste connu de ce camp jusqu'à la fin de cette phase, dans l'état où il a été vu. Il peut être visé ; la chance se calcule sur cet état. Aucune lecture de son état réel ultérieur.
- **Relecture (M8-C23).** Dans tous les scénarios, une touche de commande termine la relecture puis s'exécute une fois ; Échap ne fait que la terminer (R1). Un clic n'est pas exécuté et le bandeau le dit, en nommant la commande du bouton.
- **Présentation.** Contour en tirets lilas pour les ennemis mémorisés, source « mémoire » au survol, terme du profil dans l'aperçu, « H1 perdu de vue — mémorisé » à la perte de vue (R1).

## Correctif R1

1. **Échap (T1B-01-B).** Elle termine la relecture et rien d'autre, même maintenue ; un nouvel appui agit comme d'habitude. Invite du bandeau : « Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande. »
2. **Perte de vue (T1B-02-B).** Le moteur restitue `Remembered` pour un pas, une action ou un tir du Joueur : unités vues avant, connues ensuite par la seule mémoire. Le message est dit une fois par transition. Il ne l'est pas si une autre source maintient l'ennemi, même quand elle cesse ensuite.
3. **Profil de distance.** Risque confirmé sur `6ca25c9` : après modification du tableau fourni, l'aperçu d'une bataille déjà créée passait de 75 % à 60 % à 3 cases, et le code de hachage du mode changeait. `WeaponMode.DistanceProfile` copie maintenant la liste dans une `ValueList`. Trois tests, en échec avant la correction, réussissent après elle (`WeaponProfileImmutabilityTests.cs`).
4. **Mandat v1.0** archivé, et comparé ci-dessous.

## Comparaison avec le mandat v1.0

| Point de la v1.0 | Livré |
|---|---|
| 1 à 4 : périmètre, précision, mémoire, relecture | conforme ; Échap suit le correctif R1 |
| Branche proposée `claude/lot-1w-t1b` | **écart** : `claude/project-thread-xssw3k`, imposée par l'environnement de travail ; le correctif R1 désigne la branche de la PR nº 53 |
| 5 : tests d'acceptation et relecture par des agents distincts | conforme |
| 5 : parallélisation simulation, client et tests | partielle : simulation puis client par le même développeur, tests d'acceptation en parallèle |
| 6 : rapport de relecture indépendante | **manquait** à la première livraison, seulement résumé ici ; ajouté : `LOT-1W-T1B-RELECTURE.md` |
| 6 : autres livrables | conforme : guide, situations N1 à N5, rapport, PR en brouillon |
| 7 : interdictions | respectées |

## Fichiers

- **Moteur** (`src/Bastion.Simulation/Battle/`) : `Combat/HitChance.cs`, `CombatData.cs`, `CombatState.cs`, `ShotPlanning.cs`, `ShotResolution.cs`, `CombatResults.cs`, `CombatText.cs` ; `BattleState.cs`, `BattleValidation.cs`, `BattleActions.cs`, `BattleWalk.cs`, `SideView.cs`.
- **Client** : `BattleScene.cs`, `BattleInterface.cs`, `BattleBoard.cs`, `BattleSmokeTest.cs`.
- **Tests** : `CombatShortRangeAcceptanceTests.cs` et `CombatPhaseMemoryAcceptanceTests.cs`, puis `CombatMemoryMessageAcceptanceTests.cs` pour R1, nouveaux, et l'oracle de `CombatAcceptanceKit.cs`, écrits par un agent distinct du développeur.
- **Documents** : mandat et index, ce rapport, guide `LOT-1W-T1B-RECEPTION.md`, captures.

## Choix techniques

- Noms des boutons : ceux de l'interface (« Fin de tour », et non « Fin de phase » comme dans le projet de mandat). Un bouton désactivé est nommé aussi ; un clic droit ou du milieu sur un bouton termine la relecture sans message.
- Touches concernées par M8-C23 : toutes celles qui ont un effet hors relecture, touches de vue comprises, Échap exceptée (R1).
- Validation : distances strictement croissantes, dernier modificateur nul, dernière distance au plus égale à la portée efficace. Une borne technique de ±1 000 points évite les débordements ; ce n'est pas une règle d'équilibrage.
- Source « mémoire » : citée seulement quand l'ennemi n'est pas vu.
- Forme laissée au mandat par M8-C15, retenue ainsi : modificateur du premier point en deçà de celui-ci ; profil vide nul.

## Tests existants adaptés

Aucune assertion retirée. Tous relèvent des changements prévus (6 cases au plus, ou entrée pendant une relecture).

| Test | Adaptation |
|---|---|
| `CombatOrderAcceptanceTests`, `CombatDevelopmentTests` | chance de 60 à 65 % à 5 cases, tirages scénarisés ajustés |
| `CombatHostileAcceptanceTests.ARefusedShot_…` | Dextérité de H1 abaissée : au contact, la chance atteindrait 100 % et le tir manqué voulu serait impossible |
| `CombatHostileAcceptanceTests.TargetChoice_…` | cas c : 11 à 14 % ; cas a : P2 replacé à 6 cases pour garder l'égalité des chances que le test vérifie |
| `CombatPhaseMemoryAcceptanceTests.AnEnemyLostFromSight_…` (R1) | attendait l'absence de H1 dans le message ; attend maintenant « H1 perdu de vue — mémorisé », une seule fois |
| Contrôle fumée, essai 2 de la touche 9 | T pendant la relecture terminerait la phase : remplacé par B, sans commande ; T est contrôlé à part |
| Contrôle fumée, essais 3 et 4 de la touche 9 | le bandeau porte désormais le message de non-exécution |

## Vérifications

Exécutées localement sous Linux ; la CI est donnée dans la PR.

| Commande | Sortie | Code |
|---|---|---|
| `dotnet build -c Release` | 0 avertissement, 0 erreur | 0 |
| `dotnet test -c Release` | 1 350 réussis, 0 échec (1 213 avant le lot, 1 316 avant R1) | 0 |
| `dotnet format --verify-no-changes` (solution et client) | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |
| `dotnet build` du client | 0 erreur | 0 |
| contrôle fumée du client, rendu réel (`xvfb`, `opengl3`) | 1 377 contrôles réussis, 0 échec | 0 |

**Relectures indépendantes** : `LOT-1W-T1B-RELECTURE.md` pour T1b. La contre-relecture de R1 porte sur le SHA final ; son résultat est donc publié dans le bilan de la PR nº 53, et non ici.

## Limites

- Les règles actuelles ne permettent pas à un ennemi de changer d'état pendant la phase de l'observateur : l'état mémorisé est toujours l'état réel. Seuls les tests jumeaux, qui forcent la différence, prouvent l'absence de suivi.
- De même, une unité mémorisée qui se trouverait ailleurs ne serait pas révélée en bloquant un pas ou une rotation. Cas inatteignable en T1b, à reprendre si une règle permet ce changement (M8-C16 l'exige déjà).
- La réponse à un tir sur un ennemi mémorisé, mort à l'insu du camp, reste ouverte dans la fiche ; le cas est impossible en T1b.
- Client contrôlé sous Linux, sans essai sous macOS.
- `CombatTables` accepte aussi des listes fournies sans les copier (code de T1). Même risque de principe, non corrigé : hors du mandat R1.
- L'état d'implémentation de `MEC-0008` n'est pas annoté : R1 n'autorise que les compléments de M8-C16 et M8-C23.

## Points soumis au propriétaire

1. **Réception manuelle** du contour en tirets lilas et du message de perte de vue (`LOT-1W-T1B-RECEPTION.md`).
2. **Annotation de l'état d'implémentation** dans `MEC-0008` : à autoriser après la réception.
3. **Copie des listes de `CombatTables`** : à traiter ou non dans un prochain lot technique.
