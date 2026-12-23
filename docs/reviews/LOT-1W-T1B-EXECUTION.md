# LOT-1W-T1b — Précision de courte portée, mémoire de phase et commandes pendant la relecture

**Date :** 23 décembre 2026. **Base :** `main` `43f1a4b`. **Branche :** `claude/project-thread-xssw3k`. **Fiche :** `MEC-0008`, M8-C15, M8-C16, M8-C23, sections 15 et 17.

**Mandat.** Validation du propriétaire : `docs/mandates/BASTION-MANDAT-LOT-1W-T1B-v1.0-VALIDATION-transcription.md`. Le texte de la v1.0 n'a pas été retrouvé dans la conversation. Le lot suit la fiche, qui fait foi, et la section 3 du projet non normatif `LOT-1W-PROJETS-MANDATS-T1B-T4A.md`. **Si la v1.0 en diffère, l'écart est à signaler.**

## Résumé

- **Précision (M8-C15).** Chaque mode de tir porte un profil de distance. Fusil de dotation : instantané +15 jusqu'à 3 cases, visé +25 jusqu'à 3 cases, nul à partir de 6. La précision brute est bornée à 100 avant l'exposition ; un tir visé à découvert peut atteindre 100 %. Calcul exact en entiers, un seul arrondi.
- **Mémoire (M8-C16).** Un ennemi conscient vu pendant la phase d'un camp reste connu de ce camp jusqu'à la fin de cette phase, dans l'état où il a été vu. Il peut être visé ; la chance se calcule sur cet état. Aucune lecture de son état réel ultérieur.
- **Relecture (M8-C23).** Dans tous les scénarios, une touche de commande termine la relecture puis s'exécute une fois. Un clic n'est pas exécuté et le bandeau le dit, en nommant la commande du bouton.
- **Présentation.** Contour en tirets lilas pour les ennemis mémorisés, source « mémoire » au survol, terme du profil dans l'aperçu.

## Fichiers

- **Moteur** (`src/Bastion.Simulation/Battle/`) : `Combat/HitChance.cs`, `CombatData.cs`, `CombatState.cs`, `ShotPlanning.cs`, `ShotResolution.cs`, `CombatResults.cs`, `CombatText.cs` ; `BattleState.cs`, `BattleValidation.cs`, `BattleActions.cs`, `BattleWalk.cs`, `SideView.cs`.
- **Client** : `BattleScene.cs`, `BattleInterface.cs`, `BattleBoard.cs`, `BattleSmokeTest.cs`.
- **Tests** : `CombatShortRangeAcceptanceTests.cs` et `CombatPhaseMemoryAcceptanceTests.cs`, nouveaux, et l'oracle de `CombatAcceptanceKit.cs`, écrits par un agent distinct du développeur.
- **Documents** : mandat et index, ce rapport, guide `LOT-1W-T1B-RECEPTION.md`, captures.

## Choix techniques

- Noms des boutons : ceux de l'interface (« Fin de tour », et non « Fin de phase » comme dans le projet de mandat). Un bouton désactivé est nommé aussi ; un clic droit ou du milieu sur un bouton termine la relecture sans message.
- Touches concernées par M8-C23 : toutes celles qui ont un effet hors relecture, vue et Échap comprises.
- Validation : distances strictement croissantes, dernier modificateur nul, dernière distance au plus égale à la portée efficace. Une borne technique de ±1 000 points évite les débordements ; ce n'est pas une règle d'équilibrage.
- Invite de la relecture : « Clic : fin de la relecture. Touche : fin, puis commande. », l'ancienne étant devenue trompeuse.
- Source « mémoire » : citée seulement quand l'ennemi n'est pas vu.
- Forme laissée au mandat par M8-C15, retenue ainsi : modificateur du premier point en deçà de celui-ci ; profil vide nul.

## Tests existants adaptés

Aucune assertion retirée. Tous relèvent des changements prévus (6 cases au plus, ou entrée pendant une relecture).

| Test | Adaptation |
|---|---|
| `CombatOrderAcceptanceTests`, `CombatDevelopmentTests` | chance de 60 à 65 % à 5 cases, tirages scénarisés ajustés |
| `CombatHostileAcceptanceTests.ARefusedShot_…` | Dextérité de H1 abaissée : au contact, la chance atteindrait 100 % et le tir manqué voulu serait impossible |
| `CombatHostileAcceptanceTests.TargetChoice_…` | cas c : 11 à 14 % ; cas a : P2 replacé à 6 cases pour garder l'égalité des chances que le test vérifie |
| Contrôle fumée, essai 2 de la touche 9 | T pendant la relecture terminerait la phase : remplacé par B, sans commande ; T est contrôlé à part |
| Contrôle fumée, essais 3 et 4 de la touche 9 | le bandeau porte désormais le message de non-exécution |

## Vérifications

Exécutées localement sous Linux ; la CI est donnée dans la PR.

| Commande | Sortie | Code |
|---|---|---|
| `dotnet build -c Release` | 0 avertissement, 0 erreur | 0 |
| `dotnet test -c Release` | 1 316 réussis, 0 échec (1 213 avant le lot) | 0 |
| `dotnet format --verify-no-changes` (solution et client) | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |
| `dotnet build` du client | 0 erreur | 0 |
| contrôle fumée du client, rendu réel (`xvfb`, `opengl3`) | 1 362 contrôles réussis, 0 échec | 0 |

**Relecture indépendante** (agent distinct) : conforme avec réserves, aucun défaut trouvé dans les règles, l'arithmétique ou la non-fuite. Les réserves portaient sur des textes périmés (documentation du client, invite de relecture, guide), sur le bandeau qui pouvait rester défilé au-dessus du message de non-exécution, et sur ce rapport encore incomplet. Toutes sont corrigées. Une comparaison de la chance avec un calcul flottant sur 3 millions de cas n'a montré aucun écart.

## Limites

- Les règles actuelles ne permettent pas à un ennemi de changer d'état pendant la phase de l'observateur : l'état mémorisé est toujours l'état réel. Seuls les tests jumeaux, qui forcent la différence, prouvent l'absence de suivi.
- De même, une unité mémorisée qui se trouverait ailleurs ne serait pas révélée en bloquant un pas ou une rotation. Cas inatteignable en T1b, à reprendre si une règle permet ce changement (M8-C16 l'exige déjà).
- La réponse à un tir sur un ennemi mémorisé, mort à l'insu du camp, reste ouverte dans la fiche ; le cas est impossible en T1b.
- Client contrôlé sous Linux, sans essai sous macOS.
- L'état d'implémentation de `MEC-0008` n'est pas annoté : le registre ne change qu'avec l'accord du propriétaire.

## Points soumis au propriétaire

1. **Contour des ennemis mémorisés** : réception manuelle.
2. **Échap pendant une relecture** : elle s'exécute comme les autres commandes, donc ramène au prototype. À garder, ou limiter à la fin de la relecture ?
3. **Mention « n'est plus visible »** : absente tant que l'ennemi reste mémorisé, puisqu'il reste connu. Le contour le signale. Convient-il ?
4. **Texte du mandat v1.0** : confirmer que la source utilisée lui correspond.
5. **Annotation de `MEC-0008`** (état d'implémentation) : à autoriser après la réception.
