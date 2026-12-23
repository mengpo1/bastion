# LOT-1W-T1b — Guide de réception manuelle

Complète `LOT-1W-T1-RECEPTION.md` (installation, carte, commandes), dont les attendus restent valables sauf les écarts de la section 2. Les lignes citées sont celles du moteur, obtenues en rejouant chaque séquence depuis **R**.

## 1. Lancer

Dans un clone sans modification locale :

```bash
git fetch origin
git switch --detach origin/claude/project-thread-xssw3k
export GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj
"$GODOT" --path src/Bastion.Client.Godot
```

Puis **5**, puis **A** : scénario de combat.

## 2. Ce qui change dans les situations de T1

S1, S2, S3b, S4b et S6 sont inchangées. Les tirages et les tirs Hostiles de S3, S4, S5 et S5b le sont aussi.

| Situation | Attendu de T1 | Attendu de T1b |
|---|---|---|
| S3, étape 5 (G) | « … H4 n'est plus visible. » | « … H4 perdu de vue — mémorisé. » H4 reste dessiné, contour en tirets lilas, source « mémoire » |
| S4, étape 3 | « … Pas 1 : H2 n'est plus visible. » | « … Pas 1 : H2 perdu de vue — mémorisé. » |
| S5, étape 2 | « … Pas 3 : H1 n'est plus visible. » | « … Pas 3 : H1 perdu de vue — mémorisé. » |
| S5, étape 8 (P1 sur H1, 4 cases, 9/18) | 30 % / 38 % | **35 % / 46 %**, « (précision +10) » / « (précision +16,7) » |
| S5, étape 9 | manqué (84 et 72 pour 30 %) | manqué (84 et 72 pour **35 %**) |
| S5, étape 10 (C) | « … H1, H2, H4 ne sont plus visibles. » | « … H1, H2, H4 perdus de vue — mémorisés. » |
| S5c (P1 debout, 18/18) | 60 % / 75 % | **70 % / 92 %** |
| Guide de T1, §5.2 (P3 en (4,5) puis (5,5)) | « … H3 n'est plus visible. », puis plus rien | « … H3 perdu de vue — mémorisé. », puis plus rien ; H3 reste dessiné jusqu'à **T** |
| Guide de T1, §2.3 et S5, étape 3 | une touche pendant la relecture est absorbée | **caduc** : elle s'exécute après la relecture, sauf Échap (N1, N4) |

Après **T**, un ennemi connu par la seule mémoire n'est plus dessiné.

## 3. Nouvelles situations

### N1 — S5 avec une touche pendant la relecture

1. **R**, **P1**, clic sur (12,1) ; attendre la fin ; clic de nouveau sur (12,1).
2. **Pendant cette seconde relecture**, presser **C**. Attendu : la relecture se termine et P1 se couche, une seule fois : « P1 passe en posture couchée ; coût : 8 TU, 0 d'énergie. » ; P1 a 8 TU. H1 est mémorisé.
3. **T** : deux tirs de H3 sur P3 (11 puis 10 de dégâts), **aucun tir sur P1** ; H1 n'est plus dessiné.

### N2 — Tir sur un ennemi mémorisé (S4)

1. **R**, **P2**, clic sur (3,10) : « Pas 2 : H2 repérée (vue). » Attendre la fin.
2. Clic sur (2,10) : « Pas 1 : H2 perdu de vue — mémorisé. » P2 regarde à l'ouest, H2 est mémorisé (contour, source « mémoire »).
3. **S**, survol de H2 : 13,0 cases, 18/18, 51 % en instantané, 18 TU (15 + 3 de rotation), 30 TU restantes ; 66 % avec **V**. Le tir est possible.
4. **R**, puis S3 jusqu'à l'étape 5 : tir de P4 à genou sur H4 mémorisé refusé, « aucune ligne de tir dégagée (exposition nulle) », sans coût.

### N3 — Tir certain à 3 cases

1. **R**, **P3**, clic sur (5,6), attendre, puis **Z** une fois (P3 regarde à l'est) ; **T**. P3 survit avec 2 points de vie.
2. Clic sur (9,7) : marche interrompue au pas 3 (H2 repéré). Attendre, puis clic de nouveau sur (9,7).
3. **S**, survol de H3 : 3,0 cases, 18/18, **75 %** en instantané (précision +15), **100 %** en visé (précision +25).

### N4 — Clics pendant une relecture

Pendant une marche, dans le scénario de combat puis dans celui de la touche 0 :

| Entrée | Attendu |
|---|---|
| clic sur le plateau | relecture terminée, rien d'exécuté ; bandeau : « Relecture terminée : clic non exécuté. » |
| clic sur « Fin de tour » | « Relecture terminée : commande « Fin de tour » non exécutée. » ; la phase continue |
| clic sur l'interface hors d'un bouton | relecture terminée, aucun message |
| touche sans commande (B) | relecture terminée, sans autre effet |
| touche **T** ou **G** | relecture terminée, puis commande exécutée une fois |
| **Échap** | relecture terminée seulement ; la bataille reste ouverte. Un nouvel appui revient au prototype |
| **Échap** maintenue | comme un seul appui |
| Alt, molette, survol | la relecture continue |

Pendant la relecture, le bandeau rappelle : « Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande. » Quand le pas porte un événement, ce rappel passe sous la partie visible : le faire défiler à la molette.

### N5 — Message de perte de vue

1. **R**, **P1**, clic sur (12,1), attendre, puis clic de nouveau sur (12,1) et attendre la fin. Attendu : « Pas 3 : H1 perdu de vue — mémorisé. », au seul pas 3 ; rien au pas 4.
2. **C** : aucun nouveau message sur H1, déjà mémorisé.
3. **T** : H1 n'est plus dessiné, sans message.
4. Un ennemi encore connu par une autre source n'est pas annoncé : dans la suite de S5 (étape 10), H3, toujours vu et révélé par ses tirs, n'est pas cité.

## 4. À juger

- Contour des ennemis mémorisés : tirets lilas cernés d'encre, figure inchangée (`LOT-1W-T1B-CAPTURES/`, images 1 à 3).
- Lisibilité du message « perdu de vue — mémorisé ».
- Rappel « Clic ou Échap… » masqué quand le pas porte un événement (hauteur du bandeau, inchangée par ce lot).

## 5. Grille de retour

| Réf. | Conforme / écart | Observation |
|---|---|---|
| Section 2 (S3, S4, S5, S5c) | | |
| N1 | | |
| N2 | | |
| N3 | | |
| N4, combat et touche 0, Échap compris | | |
| N5 | | |
| Contour des mémorisés | | |
