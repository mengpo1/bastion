# LOT-1W-T4a — Guide de réception manuelle

Complète `LOT-1W-T1-RECEPTION.md` (installation, carte, commandes) et `LOT-1W-T1B-RECEPTION.md`. Les lignes citées sont celles du moteur, obtenues en rejouant chaque séquence depuis **R**. Elles ne valent que si la séquence est exacte : chaque tir, riposte comprise, consomme des tirages communs aux deux camps.

## 1. Lancer

Dans un clone sans modification locale :

```bash
git fetch origin
git switch --detach origin/claude/project-thread-rb2vjh
export GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
"$GODOT" --path src/Bastion.Client.Godot
```

Puis **5**, puis **A** : scénario de combat.

## 2. Ce qui change

- Un ennemi qui voit un soldat agir peut lui répondre aussitôt par un tir instantané (15 TU), **après chaque pas, posture, tir ou rechargement**. Vos soldats font de même pendant la phase Hostile, avec les TU qu'il leur reste.
- Pas de riposte : à une rotation, à un ordre refusé, à une riposte, ni sur le pas qui découvre un nouvel ennemi.
- Une riposte arrête la marche. Il faut redonner l'ordre pour continuer.
- Une unité ne riposte que si sa part de TU restante est au moins égale à celle de l'unité qui agit, une fois l'action payée. Agir beaucoup expose donc davantage, mais vider les TU de l'ennemi en ripostes le fait taire.
- Les Hostiles gardent 15 TU en réserve : avec 60 TU, un tir visé puis un instantané, et non plus deux visés.
- **Attendus de T1 et de T1b.** Aperçus, coûts et chances restent valables ; la connaissance aussi, mais une riposte révèle son auteur (source « tir »), si bien qu'un « perdu de vue — mémorisé » attendu peut ne plus apparaître. Les suites de tirages et les dégâts ne le sont plus dès qu'une riposte a lieu : utiliser les séquences ci-dessous. En particulier, S5 et N1 (P1 vers le muret) ne sont plus sans risque.

## 3. Situations

Attendre la fin de chaque relecture avant l'ordre suivant, sauf en R8.

### R1 — Sortir du couvert, tirer, se rabaisser (P4)

1. **R**, **P4**, **D** : « P4 passe en posture debout ; coût : 4 TU, 0 d'énergie. » H4 est repéré. Deux ripostes : « Riposte : H3 tire sur P4 : manqué. » puis « Riposte : H4 tire sur P4 : manqué. »
2. **S**, **I**, clic sur **H3** (57 %) : « touché (tirage 1 pour 57 %), 10 de dégâts (intensité 83 %) », puis deux ripostes, H3 et H4, manquées. P4 : 41 TU.
3. **G** : P4 s'agenouille, **aucune riposte**, car plus personne ne le voit. P4 : 37 TU.
4. **T**, quatre lignes dans cet ordre :
   - H3 tire sur P3 : touché, 7 ; il lui reste 23 points de vie ;
   - Riposte : P3 tire sur H3 **(chance 46 %)** : manqué ;
   - H3 tire sur P3 : manqué ;
   - Riposte : P3 tire sur H3 **(chance 46 %)** : touché, 15.

   Titre : « Phase Hostile : 2 tirs sur vos soldats, 2 ripostes de vos soldats. » Aucun tir sur P4.

### R2 — Marche interrompue (P3)

1. **R**, **P3**, clic sur (4,5) : la marche s'arrête en (3,5). « Marche interrompue après le pas 1 : riposte de H3. […] Pas 1 — Riposte : H3 tire sur P3 : manqué. » P3 : 56 TU.
2. Clic de nouveau sur (4,5) : arrivée, sans riposte : H3 le voit encore, mais la ferme lui ôte toute ligne de tir (exposition nulle). P3 : 52 TU.
3. **T** : aucun tir.

### R3 — Deux réacteurs, puis initiative perdue (P3)

1. **R**, **P3**, clic sur (0,5) : arrêt en (1,5), « ripostes de H3, H4 ». H3 touche (11), H4 touche (10). P3 : 9 points de vie, 56 TU. H3 est « perdu de vue — mémorisé » au même pas.
2. Clic sur (0,5) : arrivée **sans riposte**. H3 et H4 ont 45 TU sur 60, P3 en a 52 : il a l'initiative.
3. **T** : deux tirs de H3 manqués ; H4 touche (7), puis manque. P3 : 2 points de vie. Il tourne le dos, ne voit personne et ne riposte pas.

### R4 — Changement de posture (P3)

1. **R**, **P3**, **G** : « Riposte : H3 tire sur P3 : touché, 11 de dégâts ; il lui reste 19 points de vie. »
2. **C** : seul H4, qui a encore tous ses TU, riposte : touché, 10 ; il reste 9 points de vie.

### R5 — Ce qui ne provoque rien (P3)

1. **R**, **P3**, **Z** puis **X** : deux rotations (1 TU chacune), aucune riposte.
2. **L** : « Rechargement de P3 refusé : chargeur engagé plein ; aucun coût. », aucune riposte.

### R6 — Échange de tirs et rechargement (P3)

1. **R**, **P3**, **S**, **I**, clic sur **H3** : touché (tirage 38 pour 46 %), 11 ; riposte de H3 : touché, 10, il reste 20 points de vie.
2. Clic sur **H3** : manqué (tirage 84) ; riposte de H3 : manqué.
3. **L** : « P3 recharge : 8 → 10 cartouches ; coût : 12 TU. » ; riposte de H3 : touché, 7, il reste 13 points de vie. P3 : 18 TU.
4. **T** : deux tirs de H3, manqués. **Pas de riposte de P3** : 18 TU sur 60, moins que la part de H3 (36 puis 21 sur 60).

### R7 — Ripostes de vos soldats, sans rien faire

**R**, **T** : H3 touche P3 (11) ; riposte de P3 (chance 46 %) : touché, 10 ; H3 manque ; riposte de P3 (chance 46 %) : manqué. P3 : 19 points de vie, 60 TU au tour 2, chargeur 8/10.

### R8 — Vers le muret, et touche pendant la relecture (P1)

1. **R**, **P1**, clic sur (12,1) : arrêt au pas 7, « ennemi repéré (H1) », **sans riposte** (pas de découverte).
2. Clic sur (12,1) et, **pendant la relecture**, presser **C**. La relecture se termine, les lignes de riposte sont au journal (« Pas 2 — Riposte : H1 tire sur P1 : touché, 11 de dégâts »), puis P1 se couche **une seule fois**, en (10,1), sans riposte. P1 : 19 points de vie, 16 TU.
3. Même départ (**R**, étape 1), puis clic sur (12,1) et, pendant la relecture, **Échap** : elle se termine, rien d'autre. P1 est debout en (10,1), 19 points de vie, 24 TU.
4. Clic sur (12,1) : arrêt au pas suivant, touché, 10, il reste 9 points de vie. Encore une fois : P1 arrive, riposte manquée.

### R9 — Découverte, puis pas suivant (P2)

**R**, **P2**, clic sur (3,10) : H2 repéré au pas 2, sans riposte. Clic sur (4,10) : « Riposte : H2 tire sur P2 : touché, 11 de dégâts ; il lui reste 19 points de vie. »

### À vérifier partout

La chance n'apparaît **que** pour les ripostes de vos soldats, jamais pour un ennemi, ni au bandeau, ni au journal, ni au panneau.

## 4. À juger

- Lisibilité : trait par tir, tir et riposte côte à côte, textes empilés près de la cible (`LOT-1W-T4A-CAPTURES/`).
- Rythme d'une marche interrompue à chaque riposte.
- Intensité du feu ennemi : gagner le muret avec P1 coûte ici 21 points de vie.
- Marcheur tué en cours de marche, et victoire par une riposte : contrôlés automatiquement sur deux petites batailles (capture 4), non reproductibles simplement ici.

## 5. Grille de retour

| Réf. | Conforme / écart | Observation |
|---|---|---|
| R1 | | |
| R2 | | |
| R3 | | |
| R4 | | |
| R5 | | |
| R6 | | |
| R7 | | |
| R8, C puis Échap | | |
| R9 | | |
| Chance ennemie jamais affichée | | |
| Présentation et rythme | | |
