# Étude — Prise d'angle et exposition tactique

> **Étude de faisabilité, sans implémentation.** Elle ne modifie ni le moteur, ni le client, ni les tests, ni les registres (`docs/gameplay/`, `docs/decisions/`, `docs/references/`), et ne décide rien. Chaque « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire. Les valeurs chiffrées sont des données d'essai, sans valeur d'équilibrage. Rien n'est repris d'OXCE (décision D4 de `docs/references/OXCE-BASELINE.md`) : son code a été lu pour en décrire le comportement, rien n'en est recopié.
>
> Mandat : message du propriétaire du 14 décembre 2026, 19:30 UTC, archivé dans `docs/mandates/BASTION-MANDAT-ETUDE-PRISE-ANGLE-EXPOSITION-transcription.md`.
>
> Notation : **[M]** mesure exacte faite sur le noyau de Bastion (annexe `ETUDE-PRISE-ANGLE-EXPOSITION-MESURES.md`) ; **[O]** comportement d'OXCE lu dans son code au commit figé ; **[O-inf]** inférence tirée de cette lecture, sans exécution d'OXCE ; **[K]** Kowlting, d'après les analyses déjà publiées dans le dépôt.

## 1. Conclusions

1. **Cas A (P3 en (5,5)) : ce n'est pas une erreur de calcul, c'est l'absence de penché.** L'œil est fixé au centre de la case, à 750 mm de la façade de la ferme et dans l'alignement de sa face sud. Plus P3 s'approche de l'angle en restant sur la ligne 5, moins il voit derrière : H3 est exposé à 14/18 depuis (2,5), 10/18 depuis (3,5), et plus du tout dès (4,5) [M]. C'est la géométrie réelle d'un homme debout, immobile, au centre de sa case. Pour voir H3 depuis (5,5), l'œil doit sortir d'au moins **592 mm** vers le sud ; à 600 mm, P3 voit H3 et peut le viser à 10/18 [M].
2. **Cas B (P4 à genou derrière sa caisse) : l'impossibilité est géométriquement justifiée.** L'œil à genou est à 1 050 mm, la caisse adjacente mesure 1 300 mm : aucune ligne ne passe [M]. Aucun décalage latéral n'y change rien, car H3 est sur la même ligne et la caisse fait toute la largeur de la case [M]. Il faut un œil à 1 300 mm pour exposer 6 points, et à 1 500 mm pour les 18 : c'est se lever, ce que le scénario prévoit déjà (4 TU). La limite vient de la donnée du scénario (caisse « qui masque un agenouillé »), pas du modèle. Derrière un muret de 1 000 mm, le tir à genou passe (12/18) [M].
3. **Cas C (réciprocité) : elle tient aujourd'hui, et elle peut être garantie avec un penché**, à condition que le haut du corps exposé suive la tête. Mesure : P3 penché de 600 mm voit H3 à 10/18, et H3 voit P3 à 4/18 [M]. L'asymétrie est réelle : celui qui prend l'angle s'expose moins que sa cible. Elle n'est jamais totale.
4. **OXCE** [O] voit depuis le centre de la case et tire depuis le bord de la case, décalé vers la cible selon l'une de huit directions. Il ne connaît ni penché, ni exposition contrôlée. Le tir décentré à gauche ou à droite existe, mais il est désactivé par défaut. Dans le cas A, OXCE ne ferait pas mieux : l'origine du tir serait plaquée contre la façade [O-inf].
5. **Reco. : un état d'« exposition latérale » contrôlé (le penché)**, à gauche ou à droite, debout ou à genou. Il décale l'œil, et avec lui l'origine du tir, d'au plus 600 mm, sans quitter la case. Le haut du corps se décale avec la tête, ce qui garde la riposte possible. Le penché coûte des TU et persiste jusqu'au prochain pas ou au prochain changement de posture. Le moteur porte déjà un décalage latéral de l'œil (`PostureShape.EyeLateralMm`, M7-C02) : aucune extension du noyau géométrique n'est nécessaire. Onze arbitrages sont proposés au §11.

## 2. Sources et méthode

| Source | Contenu | Statut |
|---|---|---|
| Bastion, `main` en `6fd9e68` | `Perception.cs` (œil, points visés), `SightGeometry.cs` (ligne de vue exacte), `UnitProfile.cs`, `ObservationScenario.cs` (carte, profil du fantassin) | lu |
| Bastion, PR nº 49 (T1, brouillon), commit `35b60ac` | `Combat/Exposure.cs`, `ShotPlanning.cs`, `HitChance.cs`, `HostileController.cs`, `CombatScenario.cs` | lu ; la position de départ des cas A, B et C est celle de ce scénario |
| Registre, `main` | `MEC-0007` (M7-C02, M7-C05, M7-C06), `MEC-0008` (M8-C03 à M8-C06, M8-C09 à M8-C12) | lu |
| OXCE, commit figé `441cae1b071d249d40a223858cb6bd07fd5d791b` | `src/Battlescape/TileEngine.cpp`, `ProjectileFlyBState.cpp`, `AIModule.cpp`, `src/Engine/Options.cpp`, `src/Savegame/BattleUnit.cpp` | lecture ciblée (§6) ; OXCE n'a pas été exécuté |
| Kowlting | `LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md`, `LOT-1T-PROPOSITION-INCREMENT-COMBAT.md`, `LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` | analyses existantes seulement : le dépôt n'est pas rattaché à cette session |
| Mesures | test jetable sur le noyau exact de la PR nº 49, hors dépôt ; code et sortie brute en annexe | `dotnet test --filter CornerProbe` : 1 test réussi, code 0 |

Les mesures emploient les fonctions du moteur (`Perception.Eye`, `Exposure.Points`, `SightGeometry.IsBlocked`) sur la carte de la touche 0, sans approximation. Le penché y est simulé en décalant l'œil, puis les points d'exposition dont la hauteur dépasse un seuil, le long de la droite de l'orientation.

## 3. Implémentation actuelle de Bastion

- **Une seule origine.** L'œil (M7-C02) sert à la vue : six points visés, champ de 90°, portée de 18 m (M7-C06). Il sert aussi au tir : l'exposition compte les 18 points de la cible reliés à cet œil par une ligne dégagée (M8-C04, `ShotPlanning.Plan`). L'origine du tir est donc confondue avec l'origine de l'observation.
- **Un œil sur l'axe de la case.** Debout à 1 650 mm, à genou à 1 050 mm, couché à 350 mm, toujours au centre de la case de référence. Les décalages `EyeForwardMm` et `EyeLateralMm` existent dans `PostureShape`, mais seul le couché en utilise un, et il ramène l'œil au centre.
- **Un corps rigide.** Le volume réel est un pavé centré, de 600 × 600 mm debout et à genou ; les 18 points d'exposition sont dans son plan médian (`Exposure.Points`).
- **Une ligne de vue exacte** dans ℚ(√2) : frôlement admis, passage entre obstacles jointifs bloqué, unités et corps transparents (M7-C05).
- **Une chance proportionnelle à l'exposition** : chance × k/18 (M8-C05), sans bonus ni malus de posture (CB3).

Ce modèle est cohérent et déterministe. Il lui manque un seul degré de liberté : sortir une partie du corps hors de l'axe de la case sans changer de case.

## 4. Cas d'acceptation

### 4.1 Cas A — P3 près de l'angle de la ferme

```
        col 4      col 5      col 6 (ferme, 3 000 mm)
      +----------+----------+##########
      |          |   P3 ●   |##########        ● œil au centre, y = 7 500
 l.5  |          |       ○  |##########        ○ œil penché de 600 mm, y = 8 100
      +----------+----------+##########  <- angle sud-ouest de la ferme, y = 8 250
 l.6  |          |          |   .  .  .  .  .  .  .  .  H3 (12,7), y = 10 500
```

| Position de P3 (debout, face à l'est) | P3 → H3 | H3 → P3 |
|---|---|---|
| (2,5) | 14/18 | 17/18 |
| (3,5) | 10/18 | 10/18 |
| (4,5) | 0 | 0 |
| (5,5) | 0 | 0 |
| (5,6), un pas au sud | 18/18 | 18/18 |

**Cause.** La droite de l'œil (7 500 ; 7 500) au centre de H3 (18 000 ; 10 500) descend de 3 000 mm sur 10 500 mm. À l'abscisse de la façade (8 250), elle n'est descendue que de 214 mm, alors que l'angle est 750 mm plus au sud : elle entre dans la ferme. Plus l'œil s'approche de la façade sur la même ligne, plus l'écart se creuse. C'est la règle réelle du « découpage de l'angle » : on ne voit derrière un angle qu'en écartant la tête de l'alignement du mur. La vue de H3 sur P3 est symétrique : les deux se perdent ensemble.

**Conditions pour voir H3 depuis (5,5)** (œil décalé vers le sud de L, à droite de l'orientation est) [M] :

| L | Debout : P3 → H3 | Tir avec origine abaissée de 150 mm | P3 → H4 | À genou : P3 → H3 |
|---|---|---|---|---|
| 0 à 550 mm | 0 | 0 | 0 | 0 (jusqu'à 450) |
| 600 mm | 10/18 | 10/18 | 0 | 8/18 |
| 700 et 750 mm | 10/18 | 10/18 | 6/18 | 8/18 |

- Le seuil théorique est de 561 mm pour la bande la plus au sud de H3 et de 592 mm pour la plus au nord ; avancer l'œil vers la façade l'aggrave (680 mm pour un œil avancé de 450 mm, à 300 mm de la façade).
- Les 8 points manquants sont les tranches basses de H3, cachées par la caisse de la cour (10,6) : c'est une couverture réelle de H3.
- H4, plus proche de l'alignement de la façade, demande 700 mm : hors de la case avec une tête de 300 mm de large. C'est attendu : plus la cible est près de l'alignement du mur, plus il faut sortir.
- La tête reste dans la case jusqu'à L = 600 mm : 600 + 150 (demi-tête) = 750 mm, le bord de la case.

**Ensuite, tirer.** Dès qu'un point est exposé, le tir est possible avec la chance × k/18 actuelle : aucune règle de tir n'est à changer. Il faut seulement que l'origine du tir suive l'œil penché.

### 4.2 Cas B — P4 à genou derrière sa caisse

| Configuration de P4 en (1,7), face à l'est | P4 → H3 | H3 → P4 |
|---|---|---|
| à genou (œil à 1 050 mm), caisse de 1 300 mm | 0 | 0 |
| à genou, œil décalé de ± 450, ± 600 ou ± 750 mm | 0 | — |
| œil à 1 200 / 1 300 / 1 400 / 1 500 mm | 0 / 6 / 12 / 18 | — |
| debout (œil à 1 650 mm) | 18/18 | 6/18 |
| variante : muret de 1 000 mm à la place de la caisse, à genou | 12/18 | 3/18 |
| même variante, origine du tir abaissée à 900 mm | 0 | — |

- **L'impossibilité est justifiée.** La caisse commence à 750 mm de l'œil et le dépasse de 250 mm : un homme à genou, l'œil à 1,05 m, ne voit pas par-dessus un obstacle de 1,30 m posé devant lui.
- **Le penché n'y peut rien.** H3 est sur la même ligne et la caisse occupe toute la largeur de la case : en sortant de 750 mm, l'œil reste dans l'ombre de la caisse.
- **La réponse existe déjà** : se lever (4 TU), tirer, se rabaisser (4 TU). C'est la situation « sortie d'un couvert » voulue par le scénario de T1.
- **Si le propriétaire veut un tir à genou par-dessus cet abri**, c'est une donnée de scénario (une caisse de 1 000 mm), pas une règle.
- **Leçon pour la dissociation.** Abaisser l'origine du tir sous l'œil, comme le fait OXCE, supprime le tir à genou par-dessus le muret : 12/18 deviennent 0. Une arme épaulée vise dans l'axe de l'œil : l'origine du tir doit rester à sa hauteur.

### 4.3 Cas C — réciprocité

- **Aujourd'hui**, la réciprocité est presque garantie. Debout, le point central de la tranche haute est à 11/12 de 1 800, soit 1 650 mm : c'est l'œil. Si deux yeux se voient, chacun expose au moins ce point à l'autre. À genou, ce point est à 1 100 mm pour un œil à 1 050 : l'écart est minime. Les asymétries mesurées (P4 debout : 18 contre 6) viennent d'abris placés d'un seul côté : elles sont voulues.
- **Avec un penché**, tout dépend de ce qui se décale avec la tête :

| Partie du corps décalée avec l'œil (L = 600 mm) | H3 → P3 penché en (5,5) | P3 → H3 |
|---|---|---|
| rien (seule l'origine bouge) | 0 | 10/18 |
| la tête (tranche au-dessus de 1 500 mm) | 2/18 | 10/18 |
| tête et épaules (tranches au-dessus de 1 200 mm) | 4/18 | 10/18 |
| à genou, tranches au-dessus de 800 mm | 4/18 | 8/18 |

- **Décaler l'origine sans le corps crée un tireur invulnérable** : il voit et touche sans pouvoir être touché. C'est l'exploitation à exclure.
- **Garantie proposée** : la tranche haute décalée contient l'œil penché, donc toute ligne œil-œil dégagée rend chacun des deux tireurs visible et ciblable par l'autre. La riposte devient une question de chance, jamais d'impossibilité.

## 5. Limitations actuelles et causes

| # | Limitation | Cause | Portée |
|---|---|---|---|
| L1 | Pas de vue autour d'un angle sans changer de case | œil fixe au centre de la case (M7-C02) | cas A, tous les angles de bâtiment et de mur |
| L2 | Pas de tir depuis un couvert latéral | origine du tir = œil fixe (M8-C04) | cas A |
| L3 | Le corps ne peut pas s'exposer partiellement de côté | volume rigide centré ; points d'exposition dans son plan médian | cas C |
| L4 | Pas de position intermédiaire dans la case | déplacement libre dans la case reporté par le mandat | hors périmètre |
| — | Cas B | hauteur de la caisse du scénario | ni limite du modèle, ni défaut |

Le noyau exact de ligne de vue n'est pas en cause : il calcule correctement ce que voit un œil placé là où le modèle le met.

## 6. OXCE

Lecture ciblée au commit figé (D1). Numéros de lignes de ce commit.

| # | Comportement | Référence |
|---|---|---|
| O1 | La **vue** part du centre de la case, à la hauteur de l'unité moins un voxel. | `TileEngine.cpp` l. 1683-1708 (`getSightOriginVoxel`) |
| O2 | Le **tir** part d'une autre origine : hauteur de l'unité moins 4 voxels, décalée horizontalement vers la cible. Le décalage suit l'une des huit directions de la case vers la cible : bord de la case sur l'axe principal (15/16 ou 1/16 de la case), centre sur l'autre ; près du coin pour une diagonale. | `TileEngine.cpp` l. 5827-5895 (`getOriginVoxel`, tables `dirXshift` et `dirYshift`), l. 5765-5800 (`getDirectionTo`) |
| O3 | **Tir décentré** : si l'origine normale n'a pas de ligne de tir, essai à gauche puis à droite (moyenne pondérée 2:1 avec la direction voisine). Option `oxceEnableOffCentreShooting`, **désactivée par défaut**, donc hors de la référence (D3). | `ProjectileFlyBState.cpp` l. 326-346 ; `Options.cpp` l. 498 |
| O4 | **Ciblage d'une unité** : balayage du cylindre de la cible (centre, deux points latéraux perpendiculaires à la ligne, hauteurs étagées depuis le centre) ; le premier voxel dégagé suffit. L'exposition en pourcentage existe, mais seule l'IA l'emploie. | `TileEngine.cpp` l. 2179-2250 (`canTargetUnit`), l. 2100-2165 (`checkVoxelExposure`) |
| O5 | **Tir de réaction** : il faut à la fois le secteur de vue, une ligne de tir depuis l'origine du tir et la vue depuis l'origine de la vue. | `TileEngine.cpp` l. 2596-2606 |
| O6 | **Estimation de l'IA** : le nombre d'ennemis qui « voient » une case se calcule depuis leur origine de vue abaissée de 2 voxels, pas depuis leur origine de tir. | `AIModule.cpp` l. 1347-1380 (`getSpottingUnits`) |
| O7 | **Posture** : se mettre à genou ne fait que réduire la hauteur. Il n'y a ni penché, ni état d'exposition. | `BattleUnit.cpp` l. 4023-4026 |

**Ce qu'on en retient.**

- OXCE dissocie déjà la vue et le tir, mais la dissociation est implicite : le joueur ne la choisit pas, et elle ne déplace pas le corps de la cible.
- Le tir autour d'un angle d'OXCE vient du bord de case : il aide vers les diagonales (origine près du coin) et à travers les embrasures de murs fins posés sur les bords de case.
- Il en résulte des asymétries connues : on tire d'un point où le corps n'est pas, et l'IA estime le danger depuis un point qui n'est pas celui du tir (O6).
- **Cas A transposé** [O-inf] : de (5,5) vers (12,7), la direction est l'est (angle de 16°, sous le seuil de 22,5°). L'origine du tir serait au bord est de la case, contre la façade : pas de ligne de tir. OXCE ne résout pas ce cas.
- **Cas B transposé** [O-inf] : l'origine du tir étant plus basse que l'œil, OXCE refuserait aussi.

## 7. Kowlting

D'après les analyses publiées [K] :

- ligne de tir plane, exacte en entiers, sur cases entières ;
- règle des coins R3 : un frôlement passe, un passage entre deux obstacles jointifs est bloqué ;
- un mur occupe une case entière ;
- aucune couverture partielle, aucun champ de vision, aucune posture ;
- refus du tir sans rien consommer, et principe : « toute nature de case qui bloque une ligne de tir se decide explicitement ».

Bastion a déjà repris l'esprit de R3 dans M7-C05 (frôlement, jonctions) et le refus sans coût dans M8-C03. Kowlting n'apporte rien sur la prise d'angle : il n'en avait pas. Il confirme deux acquis à préserver : une règle explicite de ce qui bloque et un refus sans coût.

## 8. Modèles étudiés

### M0 — Statu quo : on sort de l'angle

On prend l'angle en sortant d'une case : (5,5) → (5,6), soit 4 TU, puis on tire à 18/18, puis on revient (4 TU). Aucune règle nouvelle. Mais l'exposition est totale dans les deux sens (18/18), le pas efface la révélation du tireur (M8-C09) et la manœuvre coûte 8 TU. On ne joue pas l'angle, on le contourne.

### M1 — Origine du tir décalée vers la cible (façon OXCE)

L'origine du tir est poussée vers le bord de la case, dans la direction de la cible, et la vue reste au centre.

- Le cas A n'est pas résolu (§6).
- Le tireur tire d'un point où son corps n'est pas : réciprocité rompue.
- Déterministe et peu coûteux, mais ni contrôlé ni lisible pour le joueur.

### M2 — Origines multiples automatiques

Sans changer d'état, le moteur essaie plusieurs origines, centre, gauche et droite, pour le tir et éventuellement la vue.

- Le cas A est résolu, sans action du joueur.
- La réciprocité exige que la cible soit toujours exposée sur ses trois positions possibles. Une unité serait alors vue autour d'un angle sans s'y être penchée, ce qui pénalise toute unité près d'un mur.
- Perception et IA multipliées par trois en permanence.
- L'exposition n'est pas « contrôlée » : rien ne la décide.

### M3 — Exposition latérale contrôlée (penché) — Reco.

Un état explicite de l'unité : neutre, penché à gauche, penché à droite.

- **Géométrie.** Penché, l'œil se décale de L le long de la droite de l'orientation (M7-C02, `EyeLateralMm`), et l'origine du tir le suit. Les tranches hautes du corps (tête et épaules) se décalent aussi : points d'exposition et points visés. Le reste du corps et la case de référence ne bougent pas.
- **Valeur d'essai.** L = 600 mm debout et à genou : la plus grande valeur qui garde une tête de 300 mm dans la case, et la plus petite qui résout le cas A.
- **Contrôle physique.** La tête doit pouvoir s'y rendre : le segment horizontal de l'œil neutre à l'œil penché est dégagé, et la tête penchée ne chevauche ni obstacle, ni mur, ni volume d'unité. Sinon, refus sans coût. Une unité cachée qui bloque est révélée par obstruction, comme pour une rotation (M7-C04).
- **Effet.** Le changement d'état est un changement physique : la perception de l'unité est réévaluée (M7-C09), et son camp découvre ce que l'œil penché voit.
- **Tir.** Formule de M8-C05 inchangée : la géométrie seule réduit l'exposition, sans malus forfaitaire (CB3). La révélation du tireur suit M8-C09 sans changement : se pencher ou se redresser n'est pas un pas.
- **Durée.** L'état persiste jusqu'au prochain pas (retour au neutre automatique, sans coût), au prochain changement de posture ou à une commande de retour. Il reste actif pendant la phase adverse.

### M4 — Position libre dans la case

Le corps se place n'importe où dans sa case. Reporté par le mandat. M3 en est un cas discret, compatible : trois positions de tête au lieu d'un continuum.

### Comparaison

| Critère | M0 | M1 | M2 | M3 |
|---|---|---|---|---|
| Cas A : voir et viser H3 depuis (5,5) | non (il faut changer de case) | non | oui | oui, 10/18 |
| Cas B | se lever (justifié) | idem | idem | idem |
| Cas C : riposte possible | oui, 18/18 | **non** | oui si la cible s'expose en permanence | oui, 4/18 |
| Contrôle par le joueur | oui | non | non | oui |
| Règles à modifier | aucune | M8-C04 | M7-C02, M7-C06, M8-C04 | M7-C02 (décalage selon l'état), M8-C04 (grille), nouvelle commande |
| Noyau géométrique | inchangé | inchangé | inchangé | inchangé (décalage latéral déjà supporté) |
| Coût algorithmique | nul | nul | × 3 en permanence | une réévaluation à chaque changement d'état ; × 3 candidats pour l'IA de T2 |
| Risque d'abus | faible | élevé (tireur intouchable) | moyen | maîtrisé (§9) |
| Simplicité | maximale | grande | faible | bonne |

## 9. M3 dans le contexte des autres mécaniques

- **Postures.** Debout et à genou. Couché : non. Le décalage latéral existe déjà en reptation (10 TU), et un couché qui « se penche » n'a pas de sens physique distinct.
- **Déplacement.** Un pas remet l'unité au neutre avant de partir, sans coût : la marche, la marche basse et la reptation ne changent pas.
- **Perception.** Un changement d'état réévalue les seules paires de l'unité (`Perception.Update`, M7-C09). Le champ de 90° reste centré sur l'orientation.
- **Murs et obstacles.** Le contrôle de la tête empêche de se pencher à travers un mur posé sur une arête (épaisseur 100 mm) ou dans un bloc. Le long d'un mur, on se penche du côté libre.
- **Unités adjacentes.** Avec L ≤ 600 mm, la tête reste dans la case : un voisin debout ou à genou, centré dans sa case, n'est jamais touché. Seul un corps couché ancré qui déborde dans la case peut bloquer le penché.
- **Interposition.** Les unités ne bloquent toujours pas les tirs en T1 et T2 (M8-C07) : rien ne change.
- **Ressources.** Proposition d'essai : 2 TU pour se pencher, 2 TU pour se redresser sur commande, aucune énergie (ni les actions de combat ni les postures n'en consomment). Exemple avec le fusil de T1 (tir visé à 24 TU) : se pencher, deux tirs visés, se redresser, soit 52 TU sur 60.
- **Révélation.** Le tireur penché reste révélé jusqu'à son premier pas (M8-C09) : un camp qui le connaît peut le viser dès qu'une ligne existe.
- **IA.** En T1, les Hostiles postés ne se penchent pas (M8-C10 inchangée). En T2, les candidats deviennent des triplets (case, posture, état) ; le départage par « moindre exposition » favorisera naturellement les angles. L'IA estime l'exposition avec l'œil nominal des ennemis (M8-C12) ; elle devra lire l'état de penché, observable, des ennemis qu'elle connaît. Le coût est multiplié par trois dans la boucle de choix de destination de T2, à vérifier avec le test de performance existant.
- **Déterminisme et coût.** Décalages entiers en millimètres dans le repère de l'orientation : même arithmétique exacte dans ℚ(√2) que pour le couché. Aucun tirage nouveau. Chaque changement d'état réévalue la perception de l'unité ; chaque tir, 18 lignes comme aujourd'hui.

### Risques d'exploitation

| Risque | Analyse | Parade |
|---|---|---|
| Se pencher, tirer, se redresser sans riposte | Déjà possible aujourd'hui en sortant d'une case puis en y revenant, et c'est le point soumis par le rapport de T1. Le penché le rend moins cher : 4 TU contre 8. | Coût de retour sur commande (proposé), persistance jusqu'au pas ; la vraie parade est le tir de réaction (T4) |
| Voir sans être vu | Exclu si le haut du corps suit la tête (§4.3) | Garantie de la tranche haute |
| Se pencher à travers un mur, un bloc ou un voisin | Exclu par le contrôle physique de la tête | Refus sans coût, révélation par obstruction |
| Escalade de la valeur de L | Au-delà de 600 mm, la tête sort de la case et touche les voisins | L borné par la case |
| L'IA ne se penche pas, le Joueur si | Avantage au Joueur en T1, comme pour la sortie de case | IA de T2 avec penché (arbitrage PA-9) |
| Information | Le penché d'une unité cachée ne se voit pas ; une fois l'unité vue, son état fait partie de ce qu'on voit | Aucune fuite nouvelle (M6-C16) |

## 10. Recommandation

**Adopter M3, sous sa forme la plus simple, dans un incrément court et jouable, avant T2.** Un seul paramètre géométrique par posture (L), une commande, deux coûts, une règle de persistance. Les cas A et C sont résolus par la géométrie existante, et le cas B reste ce qu'il est, parce qu'il est juste.

L'incrément touche :

- le moteur : un état dans l'unité, un œil décalé, des points d'exposition et des points visés décalés pour les tranches hautes, un contrôle de la tête et une commande ;
- le client : une commande et le dessin de la tête penchée ;
- les tests : oracle indépendant pour les trois cas d'acceptation, la réciprocité et les refus.

Le noyau géométrique ne change pas. Le placer avant T2 permet de concevoir l'IA manœuvrante avec lui, plutôt que de la reprendre ensuite.

## 11. Arbitrages soumis au propriétaire

| # | Question | Options | Reco. |
|---|---|---|---|
| PA-1 | Modèle de prise d'angle | M0 statu quo ; M1 origine du tir décalée (OXCE) ; M2 origines automatiques ; M3 penché contrôlé | **M3** |
| PA-2 | Amplitude du penché | (a) 600 mm debout et à genou, bornée par la case ; (b) 450 mm (ne résout pas le cas A) ; (c) par profil, sans valeur commune | **(a)**, comme paramètre d'essai par profil |
| PA-3 | Origine du tir et origine de l'observation | (a) deux points distincts dans le profil, de même valeur initiale : le tir part de l'œil, penché ou non ; (b) tir à hauteur d'épaule (−150 mm) ; (c) tir avancé vers la cible | **(a)** : la dissociation est dans le modèle, mais (b) supprime le tir à genou par-dessus un muret (12/18 → 0, §4.2) |
| PA-4 | Partie du corps exposée en penché | (a) tête seule ; (b) tête et épaules (tranches au-dessus des deux tiers de la hauteur) ; (c) tout le corps décalé | **(b)** : 4/18 dans le cas A, riposte possible sans être fatale |
| PA-5 | Coûts | (a) 2 TU pour se pencher, 2 TU pour se redresser sur commande, gratuit au pas, aucune énergie ; (b) se redresser gratuit ; (c) penché inclus dans le tir | **(a)** |
| PA-6 | Persistance | (a) jusqu'au pas, au changement de posture ou à la commande de retour, y compris pendant la phase adverse ; (b) fin automatique en fin de phase | **(a)** : celui qui s'expose le reste |
| PA-7 | Rotation en penché | (a) le côté est conservé, relatif à l'orientation, si la tête reste libre, sinon retour au neutre ; (b) toute rotation remet au neutre | **(a)** : une rotation nécessaire au tir ne doit pas annuler le penché qui l'a permis |
| PA-8 | Couché | (a) exclu ; (b) autorisé avec un petit décalage | **(a)** |
| PA-9 | IA | (a) aucune en T1 ; penché pour les Hostiles en T2, avec la lecture de l'état des ennemis connus ; (b) jamais pour l'IA ; (c) dès T1 | **(a)** |
| PA-10 | Grille d'exposition de CB3 | Le décalage des tranches hautes modifie le dispositif accepté pour T1 (« toute modification relève d'un nouvel arbitrage ») | à autoriser explicitement |
| PA-11 | Calendrier | (a) incrément dédié avant T2 ; (b) intégré à T2 ; (c) après T2 | **(a)** |

**Hors arbitrage** : la hauteur de la caisse de P4 (1 300 mm) est une donnée du scénario. Pour un tir à genou par-dessus cet abri, il suffit d'une caisse de 1 000 mm, sans toucher aux règles.

**Registres concernés après décision** (non modifiés ici) : M7-C02 (œil selon l'état), M7-C03 ou une nouvelle commande (penché), M7-C09 (réévaluation), M8-C04 (grille, PA-10), M8-C06 (rotation en penché), M8-C11 (IA de T2). Le support peut être une nouvelle fiche ou une modification de `MEC-0007` et `MEC-0008`, au choix du mandat d'inscription.

## 12. Limites de l'étude

- Les mesures portent sur la carte et le profil de T1 (PR nº 49, non fusionnée) ; elles seront à refaire si le scénario change avant la décision.
- Le penché a été simulé par un décalage des points, sans contrôle de la tête : la faisabilité du contrôle est argumentée, pas mesurée.
- OXCE n'a pas été exécuté ; les cas A et B transposés sont des inférences tirées de sa lecture.
- Kowlting n'a pas été relu : ses apports viennent des analyses du dépôt.
- Pas de relecture indépendante : étude sans modification du moteur ni des règles, et profondeur de contrôle proportionnée au risque (`CLAUDE.md` §10). Elle reste possible si le propriétaire la demande avant décision.
