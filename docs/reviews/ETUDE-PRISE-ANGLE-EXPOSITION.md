# Étude — Prise d'angle et exposition tactique (version 2, consolidée)

> **Statut (15 décembre 2026) : acceptée par le propriétaire**, version 2, commit `e459263`. Arbitrages PA-1 à PA-19 validés (décision définitive de PA-17 renvoyée au mandat de T4), avec six conditions techniques (`docs/mandates/BASTION-MANDAT-PRISE-ANGLE-VALIDATION-INSCRIPTION-transcription.md`). Les règles qui en résultent sont inscrites dans `MEC-0010` (`docs/gameplay/GAMEPLAY-DECISIONS.md`), qui seule fait foi ; la présente étude reste le document de justification et n'est plus modifiée, hormis ce statut. Les « Reco. » ci-dessous sont l'état de l'étude avant décision.

> **Étude de faisabilité, sans implémentation.** Elle ne modifie ni le moteur, ni le client, ni les tests du dépôt, ni les registres (`docs/gameplay/`, `docs/decisions/`, `docs/references/`), et ne décide rien. Chaque « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire. Les valeurs chiffrées sont des données d'essai, sans valeur d'équilibrage. Rien n'est repris d'OXCE (décision D4 de `docs/references/OXCE-BASELINE.md`) ni de Kowlting : leur code a été lu pour en décrire le comportement.
>
> **Mandats :**
> - étude initiale, message du propriétaire du 14 décembre 2026 à 19:30 UTC (`docs/mandates/BASTION-MANDAT-ETUDE-PRISE-ANGLE-EXPOSITION-transcription.md`) ;
> - réserves R1 à R6 et mandat de nuit, message du 14 décembre 2026 à 21:37 UTC (`docs/mandates/BASTION-MANDAT-ETUDE-PRISE-ANGLE-RESERVES-NUIT-transcription.md`).
>
> L'avis de principe favorable sur M3 n'est pas une validation fonctionnelle.
>
> **Historique :**
> - version 1 : commit `b950f49`, PR nº 50 ;
> - version 2 : traite les réserves R1 à R6 et les 19 constats de la relecture indépendante (§18), et corrige cinq points de la version 1 (§14.1).
>
> **Numérotation des arbitrages.** PA-1 à PA-11 gardent le sens et le numéro de la version 1, sur lesquels porte l'avis de principe ; les arbitrages nouveaux sont numérotés PA-12 à PA-19 (§15).
>
> L'annexe de mesures de la version 1 est conservée et marquée comme remplacée.
>
> **Notation :**
> - **[E-xx]** : expérience reproductible du dossier `ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/` (§2.2), croisée entre le noyau du moteur et les oracles indépendants des tests de T1 (ce qui est croisé exactement : §2.2) ;
> - **[O]** : comportement d'OXCE lu au commit figé ; **[O-inf]** : inférence tirée de cette lecture, sans exécution ;
> - **[K]** : Kowlting, lu en lecture seule au commit `05eed1e`.

## 1. Conclusions

1. **Cas A (P3 en (5,5)) : ce n'est pas une erreur de calcul, c'est l'absence de penché.** L'œil est au centre de la case, à 750 mm au nord du plan de la façade sud de la ferme. H3 est exposé à 14/18 depuis (2,5), 10/18 depuis (3,5), et plus du tout dès (4,5) [E-01]. Pour le voir, l'œil doit s'écarter vers le sud. Seuils entiers exacts [E-01] :
   - **548 mm** pour voir H3 par un coin du dessus ;
   - **562, 577 et 593 mm** pour en exposer successivement 6, 8 et 10 points.

   Les 8 autres points de H3 sont cachés par la caisse de la cour, quel que soit le décalage.
2. **Cas B (P4 à genou) : l'impossibilité est géométriquement justifiée.** L'œil est à 1 050 mm et la caisse à 1 300 mm. Aucun penché n'y change rien ; il faut se lever (4 TU) [E-08]. Derrière le muret de 1 000 mm de la carte originale, le tir à genou passe : 9/18 sur un Hostile debout, qui ne voit que 3/18 du tireur [E-02].
3. **Cas C (réciprocité) : la riposte reste possible, mais faible.** Le haut du corps penché reste dans la case [E-03, E-06] :
   - P3 voit H3 à 10/18, soit 42 % au tir visé ;
   - H3 voit P3 à 2/18, soit 7 %.

   À l'angle d'un bâtiment, le penché fait gagner 51 cibles sur 100 [E-07] :
   - sur les 51, aucune ne perd la possibilité de riposter, et la tête du tireur est toujours exposée, comme l'exige M8-C04. Exposition moyenne : 17,8/18 pour la cible, 5,1/18 pour le tireur ;
   - 36 sont vues par le tireur et tirables telles quelles ;
   - les 15 autres sont dans le champ, mais au-delà des 18 m de la vue : elles ne sont tirables que sur la connaissance d'un tiers, sans rotation.

   L'avantage de celui qui prend l'angle est réel, jamais total.
4. **Le volume penché tient dans la case, dans les huit orientations.** C'est le haut du corps, sur 600 mm, au-dessus des deux tiers de la hauteur, décalé de 450 mm, avec l'œil à 600 mm [E-04] :
   - un mur d'arête du côté du penché le bloque (deux murs en diagonale) ;
   - il ne touche jamais un voisin debout ou à genou ;
   - en plan, il rencontre un voisin couché dans 24 configurations valides sur 960.
5. **Nouvelle contrainte (R2) : une rotation rigide en penché sort du domaine du noyau géométrique.** Le pivot est hors du volume penché, et le balayage atteint la zone des murs d'arête [E-05]. Reco. : une rotation en penché se fait en trois temps atomiques (redressement, rotation, nouveau penché), avec les noyaux existants.
6. **R3 : visibilité, exposition, connaissance, autorisation du tir et riposte sont cinq notions distinctes**, vérifiées dans une bataille réelle du moteur [E-06]. Un Hostile peut être **vu sans être ciblable** : un coin du dessus est visible, mais aucun point d'exposition. Un tireur peut être **connu sans être exposé**, et ne peut alors pas être visé.
7. **R4 : le penché ne crée pas d'exploitation nouvelle.** « Se montrer, tirer, se cacher » est déjà possible en sortant d'une case ; le penché le rend moins cher et moins risqué. La parade durable est le tir de réaction (T4), à condition que se pencher et se redresser en soient des déclencheurs, comme le sont les changements de posture dans OXCE [O].
8. **Reco. maintenue : M3, le penché contrôlé**, sous la forme précisée au §15. Dix-neuf arbitrages sont consolidés : PA-1 à PA-11 gardent leur numéro de la version 1, PA-12 à PA-19 sont nouveaux. Ils sont suivis d'un découpage de l'implémentation et de ses conséquences sur T2, T3, T4 et U3.

## 2. Sources et méthode

### 2.1 Sources

| Source | Contenu | Statut |
|---|---|---|
| Bastion, `main` en `6fd9e68` | `Perception.cs`, `SightGeometry.cs`, `UnitProfile.cs`, `UnitFootprints.cs`, `Footprint.cs`, `ContactGeometry.cs`, `ObservationScenario.cs` | lu |
| Bastion, PR nº 49 (T1, brouillon), commit `35b60ac` | `Combat/Exposure.cs`, `ShotPlanning.cs`, `ShotResolution.cs`, `HitChance.cs`, `HostileController.cs`, `CombatScenario.cs`, `BattleScene.cs` (touches) ; oracles des tests (`ObservationOracle`, `ExposureOracle`, `ChanceOracle`) | lu ; base des expériences (les trois oracles y sont appelés) |
| Registre, `main` | `MEC-0007` (M7-C01 à M7-C09), `MEC-0008` (M8-C03 à M8-C14, CB1, CB3), `MEC-0009` (U3) | lu |
| OXCE, commit figé `441cae1b071d249d40a223858cb6bd07fd5d791b` | `TileEngine.cpp`, `ProjectileFlyBState.cpp`, `AIModule.cpp`, `BattlescapeGame.cpp`, `UnitTurnBState.cpp`, `UnitWalkBState.cpp`, `Options.cpp`, `BattleUnit.cpp` | lecture ciblée (§12) ; pas d'exécution |
| Kowlting, commit `05eed1e` | `src/regles/tir.lua` (l. 100-290), `docs/gouvernance/DECISIONS.md` (recherches ciblées) | lu en lecture seule ; dépôt rattaché à la seule session de cette nuit |

### 2.2 Expériences reproductibles

**Contenu** de `docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/` :

- `LeanExperiments.cs` : 8 expériences, 59 assertions écrites ;
- `run.sh` : le lanceur ;
- `resultats.txt` : la sortie brute de la dernière exécution.

**Exécution.** `bash docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/run.sh` crée un arbre de travail jetable au commit `35b60ac` (T1), y copie le fichier d'expériences le temps du test, puis le supprime. Le dépôt et sa suite de tests ne sont pas modifiés. Dernière exécution : `Passed! - Failed: 0, Passed: 8, Skipped: 0, Total: 8`, code de sortie 0. La première ligne de `resultats.txt` donne le commit de T1 et la version du SDK (10.0.116) ; la dernière reprend la ligne de synthèse de `dotnet test`. L'ordre des sections suit celui de xUnit et peut varier d'une exécution à l'autre.

**Double calcul : ce qui est croisé exactement.**

- **Expositions.** Chaque compte est fait deux fois, et une assertion vérifie l'égalité :
  - avec l'œil et les 18 points du moteur (`Perception.Eye`, `Exposure.Points`, `SightGeometry.IsBlocked`) ;
  - avec ceux des oracles indépendants de T1 (`ObservationOracle.Eye`, `ExposureOracle.Points`, couché compris, et `LineIsClear`).

  Le décalage du penché est ajouté de part et d'autre, chacun dans son propre repère (`Footprint.Frame` côté moteur, `ExactOracles.Rotate` côté oracle).
- **Vues.** Les points visés penchés sont construits une seule fois, dans les expériences. Seuls l'œil, le champ, la portée et la ligne sont croisés. Les points visés sans penché ne sont pas comparés à `Perception.AimPoints`.
- **Seuils d'E-01.** Ils viennent du balayage du moteur et sont contrôlés par un calcul analytique indépendant.
- **Cas réels d'E-06.** Ils passent par le moteur de T1 lui-même (`ShotPlanning.Plan`) ; la chance est comparée à `ChanceOracle`.

**Modèle d'essai.** Le penché n'existe pas dans le moteur. Les expériences le modélisent par des points et des volumes décalés (`LeanModel`).

**Artifice de E-06.** Dans la bataille réelle, l'œil décalé de P3 est obtenu par un profil d'essai dont l'emprise debout est élargie, car le moteur exige un œil intérieur à l'emprise. Cet artifice ne sert qu'aux vues et aux tirs de P3 ; l'exposition de P3 penché est mesurée à part, sur le volume modélisé.

| Réf. | Expérience | Assertions principales |
|---|---|---|
| E-01 | Cas A : sans penché, de (2,5) à (5,5) et en (5,6) ; seuils point par point, pour L de 0 à 750 mm | expositions sans penché ; monotonie ; égalité avec le seuil analytique ; points jamais visibles masqués par la caisse (10,6) selon l'oracle ; seuils {562, 577, 593} ; 0/18 à 561 mm et 10/18 à 593 mm |
| E-02 | Muret du potager de la carte originale, 3 × 3 postures | les 9 couples de valeurs ; exigence de M8-C04 (cible à genou moins exposée que debout) |
| E-03 | Réciprocité selon le volume penché : 4 modèles, debout et à genou | les 8 mesures (10 ou 8/18 vers H3 ; 2, 3 ou 4/18 vers P3 ; vues réciproques) ; tête de P3 exposée (seconde exigence de M8-C04) |
| E-04 | Volume penché : débord, murs d'arête, balayages, voisins | débord ≤ 750 mm, sauf la version 1 (900 mm) ; balayage égal au chevauchement final ; un mur d'arête bloquant en orthogonal, deux en diagonale ; changement direct de côté ; voisins debout et à genou jamais touchés ; 24 conflits sur 960 avec un couché |
| E-05 | Rotation en penché | rayon² de 652 500 > 750² ; pivot hors du volume (constat arithmétique : `Footprint.AroundPivot` n'accepte qu'un décalage le long de la face, le refus n'est donc pas exercé) |
| E-06 | Perception effective, bataille réelle | six cas, (a) à (f), dont les refus `NoLineOfFire` et `UnknownTarget` et une chance égale à celle de `ChanceOracle` |
| E-07 | Généralité : angle d'un bâtiment, 100 cibles, tireur debout et à genou, deux volumes | pour chaque modèle : 36 visables, 51 gagnées, dont 36 vues ; les 15 non vues toutes dans le champ, au-delà de 18 m ; sur les 51, riposte toujours possible et tête du tireur toujours exposée (M8-C04) |
| E-08 | Cas B : P4 à genou derrière sa caisse | 0/0 à genou, penché ou non ; 18/6 debout ; exposition de H3 selon la hauteur de l'œil (0, 6, 9, 12, 18) |

## 3. Implémentation actuelle (rappel)

- **Une seule origine.** L'œil (M7-C02) sert à la vue (M7-C06 : six points visés, champ de 90°, portée de 18 m) et au tir (M8-C04 : 18 points d'exposition, ligne de M7-C05). Il est au centre de la case : 1 650 mm debout, 1 050 mm à genou, 350 mm couché.
- **Décalage latéral de l'œil.** `PostureShape.EyeLateralMm` existe (M7-C02 modifiée), mais l'œil doit rester strictement à l'intérieur de l'emprise : c'est un contrôle de création du profil, annoté sous M7-C01. Le penché devra l'étendre au volume penché (§16).
- **Corps rigide.** Emprise de 600 × 600 mm debout et à genou. Collisions en plan, exactes, contact admis (A-5).
- **Rotations.** Elles pivotent autour du centre de la case. Le noyau n'admet qu'un pivot strictement intérieur au volume, décalé le long de la face (`Footprint.AroundPivot`, CT-08 annoté).
- **Chance proportionnelle à l'exposition** (M8-C05), sans bonus ni malus de posture (CB3).

## 4. Les trois cas d'acceptation

### 4.1 Cas A — P3 près de l'angle de la ferme

```
        col 4      col 5      col 6 (ferme, 3 000 mm)
      +----------+----------+##########
      |          |   P3 ●   |##########        ● œil au centre, y = 7 500
 l.5  |          |      ◐ ○ |##########        ◐ haut du corps penché, centre à y = 7 950 ; ○ œil penché, y = 8 100
      +----------+----------+##########  <- angle sud-ouest de la ferme (8 250 ; 8 250)
 l.6  |          |          |   .  . [c] .  .  .  .  .  H3 (12,7), y = 10 500   [c] caisse (10,6), 1 300 mm
```

**Sans penché** [E-01] :

| P3 debout, face à l'est | P3 → H3 | H3 → P3 |
|---|---|---|
| (2,5) | 14/18 | 17/18 |
| (3,5) | 10/18 | 10/18 |
| (4,5) et (5,5) | 0 | 0 |
| (5,6), un pas au sud | 18/18 | 18/18 |

**Seuils exacts (R6)** [E-01]. Un point (x_t ; y_t) de H3 devient visible quand la droite issue de l'œil passe au sud de l'angle (8 250 ; 8 250), ou le frôle, ce qui est admis (M7-C05). La condition est :

7 500 + L ≥ (8 250 (x_t − 7 500) − 750 y_t) / (x_t − 8 250)

Pour les trois bandes de H3 (x_t = 18 000) :

| Bande de H3 (y) | Seuil exact | Premier L entier | Exposition atteinte |
|---|---|---|---|
| sud, 10 700 | 561,54 mm | **562** | 6/18 : les six tranches de la bande |
| centrale, 10 500 | 576,92 mm | **577** | 8/18 : deux tranches de plus, les quatre basses restant derrière la caisse |
| nord, 10 300 | 592,31 mm | **593** | 10/18 : idem |

- Les valeurs « 561 » et « 592 » de la version 1 étaient des seuils exacts tronqués ; les seuils entiers sont 562 et 593.
- La vue (M7-C02) ne se calcule pas sur les points d'exposition. Dès 548 mm, P3 **voit** H3 par son coin sud-ouest du dessus (17 700 ; 10 800 ; 1 800), sans aucun point exposé jusqu'à 561 mm. C'est le cas (b) de R3 (§7).
- À genou, avec le même décalage, H3 est exposé à 8/18 [E-03].

**Puis tirer.** À 600 mm, P3 tire sur H3 à 10/18, avec 42 % au tir visé, chance égale à celle de l'oracle indépendant (Dextérité 3, Perception 3, √53 cases) [E-06 a].

### 4.2 Cas B — P4 à genou derrière sa caisse

**Mesures** [E-08], désormais assertées (elles reposaient en version 1 sur la seule annexe de mesures) :

- à genou, P4 ne voit rien de H3, et H3 ne voit rien de lui ;
- aucun décalage latéral n'y change rien ;
- en relevant le seul œil : 0/18 à 1 200 mm, 6 à 1 300, 9 à 1 350, 12 à 1 400 et 18 à 1 500 mm ;
- debout : 18/18 contre 6/18.

**Justification.** Un œil à 1,05 m ne voit pas par-dessus un obstacle de 1,30 m posé à 75 cm devant lui. La caisse du scénario a été choisie pour masquer un agenouillé (`ObservationScenario.CrateHeightMm`).

**Muret de la carte originale (R6)** [E-02]. Soldat en (13,1), face au sud, derrière le muret du potager (12..15, 2), de 1 000 mm. Hostile en (14,5), face au nord, à la position de H1 dans le scénario de T1 :

| Soldat \ Hostile | debout | à genou | couché |
|---|---|---|---|
| debout | 18 / 9 | 18 / 9 | 18 / 3 |
| à genou | **9 / 3** | 3 / 3 | 0 / 0 |
| couché | 0 / 0 | 0 / 0 | 0 / 0 |

*(soldat → Hostile / Hostile → soldat, sur 18)*

- **Tir à genou.** Derrière un muret, il fonctionne : l'œil dépasse de 50 mm, le haut de la tête de 200 mm.
- **Première exigence de M8-C04.** Elle est vérifiée : 3/18 à genou contre 9/18 debout.
- **Couché.** Le muret coupe tout, dans les deux sens.
- **Variante de la version 1.** Elle remplaçait la caisse de P4 par un muret (12/18 contre 3/18) ; elle reste juste, mais la mesure de référence est désormais celle de la carte originale.
- **Leçon maintenue.** Une origine de tir abaissée de 150 mm sous l'œil supprime le tir à genou par-dessus un muret. L'origine du tir doit rester à la hauteur de l'œil (PA-3).

### 4.3 Cas C — réciprocité

Voir le volume au §5 et la perception effective au §7. Mesures [E-03, E-06, E-07] :

| Volume penché (L = 600 mm) | H3 → P3 debout | H3 → P3 à genou | H3 voit P3 |
|---|---|---|---|
| tête seule (300 mm de large, au-dessus de 5/6 H) | 2/18 | 2/18 | oui |
| **tête et épaules (600 mm, au-dessus de 2/3 H)** | **2/18** | **2/18** | oui |
| buste (600 mm, au-dessus de H/2) | 3/18 | 3/18 | oui |
| version 1 (600 mm décalé de 600, hors de la case) | 4/18 | 4/18 | oui |

**Asymétrie.** La riposte de H3 a 7 % de chance, contre 42 % pour P3.

**Généralité** [E-07]. Angle sud-ouest d'un bâtiment, tireur en (7,9) face à l'est, 100 cibles debout au sud-est. Pour « tête et épaules », les chiffres sont les mêmes debout et à genou ; le buste n'a été mesuré que debout :

| | Tête et épaules | Buste |
|---|---|---|
| cibles visables sans penché | 36 | 36 |
| cibles gagnées par le seul penché | 51 | 51 |
| sur les 51 : exposition moyenne de la cible | 17,76/18 | 17,76/18 |
| sur les 51 : exposition moyenne du tireur penché | 5,10/18 | 6,88/18 |
| sur les 51 : sans riposte possible | 0 | 0 |
| sur les 51 : tête du tireur non exposée | 0 | 0 |
| vues par le tireur, tirables telles quelles | 36 | 36 |
| sur ces 36 : exposition moyenne de la cible / du tireur | 17,67 / 4,67 | 17,67 / 6,42 |
| non vues : dans le champ, au-delà de 18 m | 15 | 15 |
| non vues : hors du champ | 0 | 0 |

**Les 15 cibles non vues.** Elles sont toutes dans le champ de 90°, mais au-delà de la portée visuelle de 18 m : le tireur les tire sans rotation, face à l'est, sur la connaissance d'un tiers (vue d'un équipier, déclaration, révélation). Leur riposte et la tête du tireur sont mesurées comme pour les 36 autres. La version 2 provisoire les croyait hors du champ et ajoutait une rotation vers le sud-est ; les deux cycles de relecture l'ont corrigé (RL-03, SC-01).

**Seconde exigence de M8-C04.** Elle est acceptée et doit être vérifiée par un oracle indépendant : « un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête ». Elle est vérifiée sur toutes les mesures de l'étude : cas A et C, debout et à genou, quatre volumes [E-03], et les 51 cibles gagnées d'E-07, debout et à genou [E-07]. Elle tient parce que la bande extérieure du haut du corps penché (650 mm) est plus dehors que l'œil (600 mm). Un volume ou une amplitude qui la violerait serait contraire à une règle acceptée, pas seulement moins équilibré : c'est un critère d'acceptation de P-1 (§16). Aucune preuve générale n'est faite, seulement des mesures (§19).

## 5. R1 — Volume physique penché

### 5.1 Définition proposée (modèle « tête et épaules »)

| Élément | Debout | À genou |
|---|---|---|
| Partie basse, inchangée | emprise 600 × 600, de 0 à 1 200 mm | emprise 600 × 600, de 0 à 800 mm |
| Partie haute penchée | boîte de 600 mm de large et 600 mm de profondeur, de 1 200 à 1 800 mm, décalée de 450 mm à droite ou à gauche de l'orientation | même boîte, de 800 à 1 200 mm |
| Œil | 1 650 mm, décalé de 600 mm ; bord extérieur de la tête à 750 mm, bord de la case | 1 050 mm, décalé de 600 mm |
| Origine du tir | l'œil (PA-3) | l'œil |
| Points d'exposition (M8-C04) | les deux tranches du haut (1 350 et 1 650 mm) aux décalages 250, 450 et 650 mm ; les quatre autres inchangées | tranches à 900 et 1 100 mm, décalées de même |
| Points visés (M7-C02) | centre et quatre coins du dessus, sur la boîte décalée ; centre à mi-hauteur inchangé | idem |

**Pourquoi 450 et 600 mm.** 450 + 300 = 750 : la boîte touche le bord de la case sans le dépasser. L'œil à 600 mm est au milieu de la tête (300 mm, du côté extérieur), et franchit le seuil du cas A (593 mm).

**Contrainte de M8-C04.** La bande extérieure des points d'exposition (650 mm) doit rester plus dehors que l'œil (600 mm), pour que la tête d'un tireur dont l'œil dépasse reste exposée (seconde exigence de M8-C04, §4.3). Le volume et l'amplitude (PA-2, PA-4) ne peuvent être choisis qu'à l'intérieur de cette contrainte.

Variantes : tête seule, buste, version 1 (§4.3 ; PA-4).

### 5.2 Débord et diagonales [E-04]

- **Débord maximal.** Mesuré debout ; à genou, le résultat est le même par déduction, l'emprise étant identique. Dans les huit orientations et des deux côtés, la partie haute ne s'écarte jamais de plus de **750 mm** du centre de la case, en x comme en y (distance mesurée selon les axes de la grille, pas en rayon) : 750 dans l'axe, environ 742 mm en diagonale (318 + 424). Le volume reste dans la case. Le rayon euclidien des coins, utile pour les rotations, est traité au §6.1 (808 mm).
- **Version 1.** Son volume sortait de la case (900 mm) : ses mesures de réciprocité (4/18) reposaient sur un corps impossible.
- **Diagonale.** Le penché pointe vers un coin de la case et chevauche les deux murs d'arête qui y aboutissent. Exemple : à droite, face au nord-est, ce sont les murs est et sud.

### 5.3 Collisions

| Obstacle | Effet sur le penché | Source |
|---|---|---|
| Mur d'arête du côté du penché (épaisseur 100 mm, de 700 à 800 mm) | bloque : refus | E-04 |
| Bloc voisin (case infranchissable, caisse, muret) | contact seulement, admis (A-5) : n'empêche pas le penché | géométrie (débord ≤ 750) |
| Voisin debout ou à genou, centré dans sa case | jamais touché, dans 8 × 8 × 2 configurations | E-04 |
| Voisin couché conscient dont le corps, ancré par la tête, entre dans la case | 24 configurations sur 960 valides chevauchent la partie haute **en plan** ; aucune en volume, le couché mesurant 500 mm de haut | E-04 |
| Corps (mort, inconscient) | traversables (M9-C04) : sans effet | règle existante |
| Bord de la carte | sans effet : le penché reste dans la case | géométrie |

**Choix des collisions (PA-12).** Toutes les collisions actuelles de Bastion sont planes. Rester en plan coûte 24 cas rares où un voisin couché empêche le penché. Passer en volume ajouterait la hauteur aux collisions des seules parties hautes, ce qui serait un principe nouveau. Reco. : rester en plan, par cohérence.

### 5.4 Transitions

| Transition | Contrôle physique | Coût proposé (PA-5) | Effet |
|---|---|---|---|
| neutre → penché | translation de la partie haute vers la pose décalée (`ContactGeometry.Translate`, existant) ; le balayage ne rencontre rien de plus que la pose finale [E-04] | 2 TU, sans énergie | perception réévaluée |
| penché → neutre, sur commande | translation inverse, toujours libre : le neutre est le volume actuel | 2 TU | perception réévaluée |
| penché gauche → penché droit | balayage de −450 à +450 mm, égal à l'union des deux poses [E-04] | 4 TU (redressement puis penché), ou 2 TU en une seule action (PA-5 c) | une seule réévaluation |
| pas (marche, marche basse) | retour au neutre automatique et gratuit, avant le premier contrôle du pas | 0 | le pas se contrôle sur le volume neutre |
| changement de posture | PA-6 | — | — |
| rotation composée (§6.2) | redressement, rotation, penché du même côté relatif | coût de la rotation seule, ou rotation + 2 TU (PA-5 d) | une seule réévaluation |
| mort, inconscience | le corps tombe selon M8-C08, depuis le volume neutre | — | état perdu |

## 6. R2 — Rotations, atomicité et refus

### 6.1 La rotation rigide sort du noyau [E-05]

- **Balayage.** Les coins de la partie haute penchée sont à √652 500 ≈ 808 mm du pivot : une rotation rigide balaierait la zone des murs d'arête et des corps couchés voisins.
- **Pivot hors du volume.** La face intérieure de la boîte est à 150 mm du centre de la case : le pivot est donc hors du volume penché.
- **Conséquence.** Le noyau ne traite qu'un pivot strictement intérieur, décalé le long de la face. Une rotation rigide en penché exigerait d'étendre le noyau, ce qui sort du « noyau inchangé » de M3.

### 6.2 Options pour une rotation volontaire en penché (PA-7)

| Option | Principe | Avantages | Inconvénients |
|---|---|---|---|
| (a) **Composée** | redressement, rotation du volume neutre (noyau existant), puis penché du même côté dans la nouvelle orientation ; contrôles dans cet ordre, sur l'état réel | noyaux existants ; volume toujours dans la case ; côté relatif conservé | trois contrôles ; le nouveau penché peut être bloqué |
| (b) Annulation | rotation du volume neutre, l'unité reste neutre | simple | il faut repayer le penché ; une rotation de tir défait le penché qui permettait de viser |
| (c) Refus | aucune rotation en penché | le plus simple | lourd en jeu : trois commandes (redresser, tourner, pencher) |
| (d) Rigide | extension du noyau à un pivot extérieur | fidélité physique | extension du noyau, démonstration, risques ; contraire au §2 de `CLAUDE.md` |

**Reco. : (a)**, au coût de la seule rotation (1 TU par huitième), le penché étant conservé.

**Pourquoi pas le coût d'un changement de côté.** Le changement de côté (PA-5 c) déplace ce que l'unité expose et observe d'un côté à l'autre de son axe : c'est un nouveau choix tactique, d'où le coût de 4 TU recommandé contre l'alternance des couloirs (X4). Dans la rotation composée, l'unité garde son état relatif : le redressement et le nouveau penché ne sont que la façon de tourner sans sortir du noyau. Faire payer 4 TU de plus pénaliserait la rotation de tir en penché, qui est l'usage normal. L'écart est assumé ; l'autre choix (rotation + 2 TU) est laissé ouvert en PA-5 d.

**Atomicité.** Les trois contrôles sont faits avant toute mutation, et le premier qui échoue refuse l'ordre entier, sans coût. Les unités cachées en cause sont révélées par obstruction (M7-C04). Une rencontre pendant la rotation est restituée comme aujourd'hui.

### 6.3 Rotation nécessaire au tir (M8-C06) en penché (PA-13)

**Aujourd'hui** (`ShotResolution.Execute`), l'ordre de tir est atomique :

1. planification sur la vue du camp ;
2. contrôle réel du seul sens retenu ;
3. en cas de refus : aucun débit, aucune cartouche, aucun tirage, et révélation par obstruction ;
4. sinon : rotation, réévaluation, puis tir.

**Proposition :**

- **Planification.** Le champ (M8-C06) se teste depuis l'œil penché, dans chaque orientation essayée. L'exposition se calcule depuis l'œil penché dans l'orientation finale, et l'aperçu l'affiche.
- **Contrôle réel.** Les trois contrôles de la rotation composée (§6.2 a), dans l'ordre, avant toute mutation.
- **Refus.** Si l'un échoue, le tir est refusé sans coût, avec révélation par obstruction. Il n'y a aucun repli automatique vers un tir depuis le neutre, qui changerait l'exposition et la chance affichées.
- **Exécution.** Rotation composée, réévaluation, débit du mode et de la rotation, cartouche, tirage.

**Options (PA-13) :**

- (a) composée, comme ci-dessus — **Reco.** ;
- (b) la rotation de tir remet au neutre et le tir part du neutre, l'aperçu calculant alors depuis le neutre ;
- (c) refus de tout tir qui exige une rotation en penché.

### 6.4 Autres ordres et atomicité

| Ordre en penché | Proposition |
|---|---|
| Pas | redressement implicite et gratuit, puis le pas ; si le pas est refusé, l'unité reste penchée (aucune mutation). Option : refuser le pas tant que l'unité est penchée (lourd) |
| Changement de posture | PA-6 : (a) le penché tombe, sans coût ; (b) il est conservé si la nouvelle partie haute est libre, sinon l'ordre entier est refusé ; (c) refus en penché |
| Rechargement | sans effet sur le penché |
| Penché refusé | aucun coût ; révélation par obstruction d'une unité cachée en cause (un couché ancré inconnu, par exemple) |
| Fin de phase, fin de tour | le penché persiste (PA-6) |

## 7. R3 — Cinq notions distinctes, vérifiées dans une bataille réelle

| Notion | Règle actuelle | Origine | Points |
|---|---|---|---|
| **Visibilité** | M7-C06 : un des 6 points visés dans le champ de 90°, à 18 m, par une ligne dégagée | œil | points visés (M7-C02) |
| **Exposition** | M8-C04 : nombre des 18 points d'exposition reliés à l'œil, sans champ ni portée visuelle | œil, qui est aussi l'origine du tir | points d'exposition |
| **Connaissance** | M7-C09 et M8-C09 : vue d'un équipier, contact, déclaration (M8-C14), révélation par obstruction ou par le tir | camp | unité |
| **Autorisation du tir** | M8-C03 : cible ennemie consciente connue du camp, à portée de l'arme, exposition non nulle, cartouche, TU, rotation acceptée | tireur | — |
| **Riposte** | autorisation du tir de la cible vers le tireur, pendant sa phase : connaissance (révélation M8-C09), exposition du tireur, portée, TU | cible | volume du tireur |

**Cas vérifiés dans une bataille réelle du moteur de T1** [E-06] :

| Cas | Situation | Résultat |
|---|---|---|
| (a) | P3 en (5,5), œil à 600 mm | H3 connu du Joueur par la vue ; tir visé accepté, 10/18, 42 % (égal à l'oracle) |
| (b) | œil à 555 mm | H3 **connu par la vue**, mais tir **refusé** (`NoLineOfFire`) : vu par un coin du dessus, sans aucun point d'exposition |
| (c) | sans penché | H3 inconnu ; tir refusé comme pour une cible inexistante (`UnknownTarget`, M6-C16) |
| (d) | H3 connaît P3 (déclaration, comme après une révélation par le tir) ; P3 redressé | tir de H3 refusé (`NoLineOfFire`) : **connu sans être exposé** |
| (e) | riposte de H3 sur P3 penché (tête et épaules) | 2/18, 7 % |
| (f) | cible connue du camp par une déclaration du scénario (M8-C14), à 19,5 m, au-delà des 18 m de la vue du tireur | tir accepté, 18/18, 66 % : **tirer sans voir**, selon la règle existante (CB3 : « un équipier peut fournir cette connaissance ») ; la déclaration tient lieu ici de la vue d'un équipier |

**Conséquences pour le penché :**

- **Changer d'état** modifie la visibilité et l'exposition du seul penché (§5.1). Le moteur réévalue les paires de l'unité (`Perception.Update`).
- **Se redresser** fait perdre la vue. La connaissance disparaît alors, sauf autre source (S12, pas de mémoire), mais la révélation par le tir subsiste (M8-C09).
- **Le cas (b) existe déjà en T1**, sans penché, chaque fois qu'un coin du dessus dépasse seul d'un obstacle. Ce n'est pas une anomalie de règle : M7-C02 et M8-C04 ont des points distincts par décision (CB3). C'est un point de lisibilité : l'aperçu doit dire « vu, mais aucune ligne de tir » (R5).
- **Repérage par penché.** Un soldat penché fait connaître ce qu'il voit à tout son camp, et un équipier qui a une ligne de tir peut alors tirer. C'est voulu (CB3), et c'est l'usage tactique principal du penché.

**Cible connue sans être vue : quel état de penché lire ? (PA-19).** M8-C03 veut que la chance, l'exposition et les refus de tir ne lisent que la vue du camp du tireur. Le cas se présente quand la cible est connue par une révélation (M8-C09), une déclaration (M8-C14) ou la vue d'un équipier qui ne la voit pas sous le même angle. Constat au code de T1 (`BattleState.ViewOf`) : la vue d'un camp décrit chaque unité connue dans son état réel courant (posture, orientation, volume), quelle que soit la source de la connaissance ; il n'y a pas de mémoire (S12). Trois options :

- **(a) État réel**, comme la posture aujourd'hui. L'aperçu et le tir concordent. Ce n'est pas une fuite nouvelle : la connaissance donne déjà le volume réel courant. Si l'arbitrage PA-14 fait du penché un changement effectif, une déclaration expire au penché, ce qui borne l'effet.
- **(b) Dernier état vu.** Il faut une mémoire de l'état, qui n'existe pas (S12). L'aperçu peut alors diverger du tir réel, contraire à « la chance affichée est exactement celle utilisée » (CB3).
- **(c) Neutre nominal**, comme l'œil nominal de l'IA (M8-C12). Pas de mémoire, mais même divergence entre l'aperçu et le tir réel.

Reco. : **(a)**, cohérent avec la posture en T1 et avec CB3. Pour l'IA (M8-C12), voir PA-9.

## 8. R4 — Exploitations avant T4 et tirs de réaction

### 8.1 Exploitations possibles avant T4

| # | Exploitation | Déjà possible sans penché ? | Effet du penché | Parade avant T4 | Parade en T4 |
|---|---|---|---|---|---|
| X1 | Se montrer, tirer et se cacher dans la même phase : la cible ne riposte pas | oui : un pas dehors, tir, un pas dedans (8 TU, exposé 18/18, révélation effacée au pas) | moins cher (4 TU), moins exposé, révélation conservée (aucun pas) | coût du redressement (PA-5) ; ou obligation de rester penché jusqu'à la fin de la phase (PA-16 b) | réaction déclenchée par le penché, le tir ou le redressement (PA-17) |
| X2 | Repérer en penché pour un équipier, puis se redresser | oui, en sortant d'une case | moins cher | aucune nécessaire : c'est de la coordination | réaction au penché |
| X3 | Rester penché pendant la phase adverse pour voir sans être beaucoup vu | non | nouveau : l'adversaire voit au mieux la tête et les épaules | aucune : l'adversaire peut viser (2 à 5/18) | surveillance depuis un angle : position forte, voulue |
| X4 | Alterner gauche et droite pour couvrir deux couloirs | non | nouveau | coût de 4 TU (PA-5 c) | réaction à chaque changement |
| X5 | Se pencher derrière une caisse pour voir par-dessus | non : le penché est latéral et ne change pas la hauteur | sans effet | — | — |
| X6 | Se pencher à travers un mur fin ou dans la case voisine | non | exclu par le contrôle physique (§5.3) et par le débord borné | — | — |
| X7 | IA qui ne se penche pas | — | avantage au Joueur | IA de T2 avec penché (PA-9) | — |
| X8 | Révélation qui dure : se redresser ne l'efface pas | — | défavorable au Joueur : la cible connaît le tireur jusqu'à son premier pas | aucune nécessaire | — |
| X9 | Sonder gratuitement : un penché refusé ne coûte rien et révèle par obstruction un couché caché qui le bloque | oui, par la posture et la rotation (M7-C03, M7-C04) | deux sondes de plus par case (gauche, droite) ; rare (24 cas sur 960, §5.3) | aucune nécessaire : même règle que la posture | — |

### 8.2 Conséquences pour les tirs de réaction (T4)

**OXCE [O]** vérifie le tir de réaction :

- après chaque pas (`UnitWalkBState.cpp` l. 240) ;
- après un changement de posture, à genou ou debout (`BattlescapeGame.cpp` l. 482-497 ; `UnitTurnBState.cpp` l. 122-134) ;
- après un tir (`ProjectileFlyBState.cpp` l. 640) ;
- après un corps à corps (`MeleeAttackBState.cpp` l. 171) et une chute (`UnitFallBState.cpp` l. 158), sans incidence ici ;
- mais pas après une simple rotation.

**Transposition proposée** (orientation pour T4, PA-17). Se pencher, se redresser, changer de côté et la rotation composée en penché (qui déplace le haut du corps) sont des déclencheurs, comme un changement de posture ; une rotation simple, au neutre, ne l'est pas, comme dans OXCE. Le déclencheur est évalué après le mouvement : un soldat qui se penche s'expose donc à la réaction dans la pose penchée.

**Effets :**

- l'exploitation X1 coûte alors un risque à chacune de ses trois étapes ;
- l'angle tenu en surveillance (X3) devient la position défensive qu'il est dans les jeux du genre.

**Préparation sans T4.** Le moteur du penché doit produire un événement explicite (« l'unité s'est penchée ou redressée »), comme il le fait pour un pas. T4 pourra s'y brancher sans reprise.

## 9. R5 — Ergonomie et représentation

**Commandes :**

- deux boutons du bandeau, « Pencher à gauche » et « Pencher à droite » ; un second appui sur le côté actif redresse ;
- deux touches, à choisir au mandat d'implémentation, lues par leur position comme les autres (claviers AZERTY) ;
- Q et E sont déjà prises par la rotation de la vue, contrairement à l'usage de nombreux jeux ; Z, X, F, S, I, V, L, A, D, G, C, R et T le sont aussi (`BattleScene.cs`).

**Dessin :**

- la partie haute du personnage est dessinée décalée, sur son volume réel : concordance du dessin, de l'emprise et du ciblage, comme pour le couché du LOT-1T ;
- un repère discret marque le côté du penché ;
- le cadre de sélection et la zone cliquable suivent le volume.

**Bandeau.** L'état est affiché comme la posture (« debout, penché à droite »), avec le coût en TU de la commande. Un refus donne un motif lisible (mur, unité, TU).

**Aperçu de tir.** Il part de l'œil penché, dans l'orientation finale : exposition et chance, puis rotation composée et son coût si elle est nécessaire. Le cas (b) du §7 s'annonce comme « vu, aucune ligne de tir ».

**Aperçu du penché, sans fuite :**

- pas d'aperçu de « ce que l'on verrait », qui révélerait des unités cachées (M6-C16) ;
- en revanche, on peut montrer la ligne de vue géométrique depuis l'œil penché, sur la seule carte (rayons, angle dégagé), sans aucune information sur les unités ;
- Reco. : à essayer en option, après l'essai de base.

**Unités adverses.** Un Hostile vu en penché est dessiné penché, et son étiquette de survol le dit. Un Hostile inconnu n'est pas dessiné, penché ou non.

**Validation manuelle.** Cas A et C, penché refusé par un mur, rotation composée, tir en penché avec rotation.

## 10. Interactions avec les autres mécaniques

| Mécanique | Effet du penché | Règle concernée |
|---|---|---|
| Marche, marche basse | retour au neutre automatique et gratuit au premier pas | M6, M9-C06 |
| Reptation | penché exclu en position couchée (PA-8) ; le décalage latéral couché existe déjà (10 TU) | M9-C03 |
| U3 (pas latéraux debout et à genou, reportés) | complémentaires : U3 change de case sans tourner, le penché expose sans changer de case | CB1, L3 |
| Postures | PA-6 | M7-C03 |
| Perception | réévaluation des paires de l'unité à chaque changement d'état | M7-C09 |
| Connaissance déclarée (combat) | le penché est-il un « changement effectif » qui fait expirer une déclaration ? (PA-14) | M8-C14 |
| Révélation du tireur | conservée : se pencher ou se redresser n'est pas un pas (PA-15) | M8-C09 |
| Exposition et chance | grille modifiée pour les tranches hautes (PA-10) ; formule inchangée | M8-C04, M8-C05, CB3 |
| Interposition | les unités ne bloquent toujours pas les tirs en T1 et T2 ; à rouvrir après le jalon M1 de `MEC-0008` (section 8), comme Kowlting l'a fait (§12.2) | M8-C07 |
| Mort | le corps tombe depuis le volume neutre ; la chute est inchangée | M8-C08 |
| IA de T1 | Hostiles postés : ni penché, ni changement | M8-C10 |
| IA de T2 | PA-9 | M8-C11, M8-C12 |
| Cible connue sans être vue | état de penché lu dans la vue du camp (PA-19) | M8-C03, M8-C09, M8-C14 |
| Déterminisme | décalages entiers dans le repère de l'orientation, exacts dans ℚ(√2) ; aucun tirage nouveau | M6-I07, M8-I02 |
| Coût de calcul | §13 | `CombatPerformanceTests` de T1 |

## 11. Modèles comparés (version 1 complétée)

| Critère | M0 : sortir de l'angle | M1 : origine du tir décalée (OXCE) | M2 : origines automatiques | **M3 : penché contrôlé** |
|---|---|---|---|---|
| Cas A | non : il faut changer de case | non | oui | oui : 10/18 |
| Cas C : riposte | 18/18 | **impossible** | possible seulement si la cible s'expose en permanence | 2/18 dans le cas A ; jamais nulle sur les 51 cibles d'E-07 |
| Contrôle par le joueur | oui | non | non | oui |
| Noyau géométrique | inchangé | inchangé | inchangé | inchangé, grâce à la rotation composée (§6) |
| Règles touchées | aucune | M8-C04 | M7-C02, M7-C06, M8-C04 | liste unique du §16 |
| Coût algorithmique | nul | nul | × 3 en permanence | une réévaluation par changement d'état ; × 3 pour l'IA de T2 |
| Simplicité | maximale | grande | faible | bonne |

M4, le déplacement libre dans la case, reste reporté ; M3 en est un cas discret, compatible.

Dans ce tableau, M0 à M4 désignent des modèles de l'étude ; « M1 » n'y a aucun rapport avec le jalon M1 de `MEC-0008`.

## 12. OXCE et Kowlting (approfondis)

### 12.1 OXCE [O]

**Comportements de la version 1, toujours valables :**

- la vue part du centre de la case (`TileEngine.cpp` l. 1683-1708) ;
- le tir part du bord de la case, vers la cible, selon huit directions (l. 5827-5895 ; `getDirectionTo`, l. 5765-5800) ;
- le tir décentré est désactivé par défaut (`ProjectileFlyBState.cpp` l. 326-346 ; `Options.cpp` l. 498) ;
- le ciblage balaie le cylindre de la cible (l. 2179-2250) ;
- la réaction exige le secteur de vue, une ligne de tir et la vue (l. 2596-2606) ;
- l'IA estime le danger depuis l'origine de vue des ennemis (`AIModule.cpp` l. 1347-1380).

**Ajouts de la version 2 :**

- **Déclencheurs de réaction** : pas, changement de posture, tir ; pas la rotation seule (§8.2).
- **Changement de posture** : se mettre à genou coûte des TU et réévalue la vue des unités qui regardent la case (`BattlescapeGame.cpp` l. 484-495). C'est l'analogue direct du penché.
- **Cas A transposé** [O-inf] : de (5,5) vers (12,7), l'angle vaut 105,9° dans la convention d'OXCE, entre 67,5° et 112,5° : direction est. L'origine du tir serait au bord est de la case, contre la façade, donc sans ligne de tir. Calcul refait à la main sur `getDirectionTo`.

**Leçons :**

- dissocier vue et tir sans déplacer le corps crée une asymétrie (M1 écarté) ;
- les changements de posture déclenchent la réaction (PA-17).

### 12.2 Kowlting [K]

**Ce que fait Kowlting :**

- **Ligne de tir** plane, de centre à centre, exacte en entiers sur des coordonnées doublées, avec la règle des coins R3 (`tir.lua` l. 160-230).
- **Symétrie** : « ELLE EST SYMETRIQUE : R3 ne depend pas du sens du segment » (l. 229). La réciprocité y est exacte, parce que tireur et cible tirent de leur centre.
- **Interposition** : les personnages, tireur et cible exceptés, bloquent la ligne depuis la vingt-et-unième révision de `DEC-SOURIS` (l. 181-185).

**Ce qu'il n'a pas :**

- ni surveillance, ni tir de réaction (« L'overwatch reste le lot suivant », `DECISIONS.md` l. 6761) ;
- ni recherche de couverture par l'IA (l. 6714) ;
- ni posture, ni champ de vision, ni penché.

**Acquis à conserver :**

- exactitude et symétrie ;
- refus sans coût ;
- décision explicite de ce qui bloque ;
- validation croisée par un second calcul exact : Kowlting l'a fait sur 98 541 tirs, et les expériences de cette étude croisent de même moteur et oracle.

**Ce que M3 change.** Il renonce à la symétrie exacte de Kowlting, puisque le tireur penché est moins exposé que sa cible. Il garantit en revanche, sur les cas mesurés, que la riposte n'est jamais impossible.

## 13. Coût algorithmique et déterminisme

- **Se pencher, se redresser, changer de côté** : une translation de polygone contre les murs d'arête de la case et les emprises voisines, puis `Perception.Update` sur les seules paires de l'unité. C'est de l'ordre d'un pas de marche.
- **Rotation composée** : deux translations et une rotation existante.
- **Tir** : 18 lignes, comme aujourd'hui ; seuls les points d'origine et d'arrivée changent.
- **IA de T2** : pour chaque case candidate, trois états (neutre, gauche, droite) dans chaque posture. L'exposition aux ennemis connus en est l'étape dominante : son coût est multiplié par environ trois. Le test de performance de T1 sert de référence.
- **Déterminisme** : décalages entiers (450, 600 mm) dans le repère exact de l'orientation ; aucun tirage ni flottant. Les expériences le montrent : moteur et oracles de T1 donnent les mêmes comptes d'exposition, au point près, sur toutes les mesures, couché compris (§2.2 pour ce qui est croisé).

## 14. Anomalies et corrections

### 14.1 Points de la version 1 corrigés

| # | Version 1 | Correction |
|---|---|---|
| A1 | Seuils « 561 et 592 mm » | seuils exacts 561,54, 576,92 et 592,31 mm ; premiers entiers 562, 577 et 593 [E-01] |
| A2 | Réciprocité « H3 → P3 : 4/18 » | mesurée sur un haut du corps de 600 mm décalé de 600 mm, qui sortait de la case (débord de 900 mm) ; avec un volume qui tient dans la case : 2/18, soit 7 % [E-03, E-04] |
| A3 | « Avec L ≤ 600 mm, la tête reste dans la case » | vrai pour une tête de 300 mm, faux pour le volume que la version 1 mesurait ; la version 2 définit le volume (§5.1) |
| A4 | PA-7 de la version 1 : « le côté est conservé si la tête reste libre » | une rotation rigide en penché sort du noyau (§6.1) ; reformulé en rotation composée |
| A5 | Muret mesuré sur une carte modifiée | refait sur la carte originale [E-02] |

### 14.2 Observations nouvelles (aucun défaut du moteur)

| # | Observation | Portée |
|---|---|---|
| B1 | **Vu sans être ciblable** : entre 548 et 561 mm dans le cas A, et plus généralement dès qu'un coin du dessus dépasse seul | existe en T1 ; à annoncer dans l'aperçu (R5) |
| B2 | Le moteur exige un œil intérieur à l'emprise (`EyeLateralMm`) : un œil penché à 600 mm sort de l'emprise de 600 mm | le contrôle devra porter sur le volume penché complet (§16) |
| B3 | Asymétrie forte entre celui qui prend l'angle et sa cible (42 % contre 7 % dans le cas A) | à arbitrer (PA-4) : c'est la géométrie, pas un défaut |
| B4 | Une rotation rigide en penché n'est pas traitable par le noyau actuel | §6 ; PA-7 |

Aucune anomalie du moteur de T1 n'a été trouvée : tous les comptes d'exposition concordent avec les oracles indépendants de T1, couché compris (§2.2).

### 14.3 Défauts de la version 2 provisoire relevés par la relecture

| # | Défaut | Correction |
|---|---|---|
| C1 | Le second calcul des points d'exposition ignorait le couché : les égalités moteur = oracle des lignes « couché » d'E-02 ne prouvaient rien (RL-02) | second calcul rebâti sur `ExposureOracle.Points` et `ObservationOracle.Eye` de T1 ; toutes les égalités tiennent, couché compris |
| C2 | E-07 mêlait sans les distinguer les 36 cibles vues et 15 cibles non vues (RL-03) ; le premier correctif les croyait hors du champ (SC-01) | les 15 sont dans le champ, au-delà de 18 m ; statistiques données sur les 51 et sur les 36 ; riposte et tête assertées sur les 51 |
| C3 | Cas B non asserté (RL-04) | E-08 |
| C4 | Seconde exigence de M8-C04 non citée (RL-05) | §4.3, §5.1, §16, assertions d'E-03 et E-07 |

## 15. Arbitrages consolidés

**Numérotation.** PA-1 à PA-11 gardent le numéro et l'objet de la version 1, sur lesquels porte l'avis de principe du propriétaire. Leurs options sont reformulées et relettrées. Les arbitrages nouveaux sont PA-12 à PA-19. Chaque ligne se tranche indépendamment, sauf mention.

**Options de la version 1 abandonnées ou modifiées :**

- PA-2 (c) « par profil, sans valeur commune » : absorbée dans (a), qui fait de l'amplitude un paramètre de profil.
- PA-4 (c) « tout le corps décalé » : remplacée par le buste, car le corps entier décalé sort de la case ou heurte les voisins (§5).
- PA-5 (c) « penché inclus dans le tir » : retirée, car un tir en penché exige un état observable avant le tir (aperçu, révélation). Elle reste possible si le propriétaire la demande.
- PA-6 (b) « fin automatique en fin de phase » : retirée, au profit de la persistance, qui fait de l'angle tenu une position (X3).
- PA-7 (a) : le fond change. « Côté conservé si la tête reste libre » devient la rotation composée, car la rotation rigide sort du noyau (A4, §6.1).

| # | Question | Options et conséquences | Reco. |
|---|---|---|---|
| PA-1 | Modèle | M0, M1, M2, M3 (§11) | **M3** |
| PA-2 | Amplitude de l'œil | (a) 600 mm debout et à genou, paramètre de profil ; (b) 450 mm : ne résout pas le cas A (seuil de 593 mm) ; (c) au-delà de 600 mm : la tête sort de la case. Contrainte : bande extérieure des points plus dehors que l'œil (M8-C04, §5.1) | **(a)** |
| PA-3 | Origine du tir et de l'observation | (a) deux points distincts du profil, de même valeur : le tir part de l'œil, penché ou non ; (b) épaule à −150 mm : perte du tir à genou par-dessus un muret ; (c) origine avancée vers la cible (OXCE) : asymétrie | **(a)** |
| PA-4 | Partie du corps exposée en penché | (a) tête seule : 2/18 en riposte dans le cas A ; (b) tête et épaules : 2/18 dans le cas A, 5,1/18 en moyenne sur 51 cibles ; (c) buste : 3/18 et 6,9/18 ; (d) volume de la version 1 : exclu, sort de la case. Toutes respectent la seconde exigence de M8-C04 sur les mesures faites | **(b)** ; (c) si le propriétaire veut une riposte plus forte |
| PA-5 | Coûts (quatre sous-choix) | (a) se pencher : 2 TU, sans énergie ; (b) se redresser sur commande : 2 TU, ou 0 ; au pas : toujours 0 ; (c) changer de côté : 4 TU (redressement et penché) ou 2 TU en une action ; (d) rotation composée en penché : coût de la rotation seule, ou rotation + 2 TU (§6.2) | **(a) 2 TU ; (b) 2 TU ; (c) 4 TU ; (d) rotation seule** |
| PA-6 | Persistance et fins du penché | Le penché persiste, y compris pendant la phase adverse, jusqu'à : un pas, la commande de retour, un changement de posture, la mort ou l'inconscience. Au changement de posture : (a) le penché tombe, sans coût ; (b) il est conservé si la nouvelle partie haute est libre, sinon l'ordre entier est refusé ; (c) changement de posture refusé en penché | **persistance ; (a)** |
| PA-7 | Rotation volontaire en penché | (a) composée (redressement, rotation, penché du même côté relatif), au coût de PA-5 d ; (b) la rotation annule le penché ; (c) refusée ; (d) rigide, avec extension du noyau | **(a)** |
| PA-8 | Couché | (a) penché exclu ; (b) penché couché | **(a)** |
| PA-9 | IA | (a) T1 inchangé ; en T2, penché parmi les choix de l'Hostile, et calcul d'exposition avec le penché visible des ennemis connus, ce qui modifie M8-C12 (œil nominal) ; (b) jamais pour l'IA ; (c) dès T1 | **(a)** |
| PA-10 | Grille d'exposition (CB3, M8-C04) | (a) les tranches hautes suivent la partie haute penchée (positions du §5.1) : modification du dispositif accepté pour T1, qui exige un nouvel arbitrage ; (b) grille fixe : le haut du corps penché n'a pas de points, la riposte sur un tireur penché devient presque impossible (cas A : 0/18) ; incompatible avec la seconde exigence acceptée de M8-C04, cette option suppose que le propriétaire modifie M8-C04 | **(a)** |
| PA-11 | Calendrier | (a) incrément dédié avant T2 ; (b) intégré à T2 ; (c) après T2 | **(a)** |
| PA-12 | Collisions du penché | (a) en plan, comme toutes les collisions : 24 cas sur 960 où un couché voisin bloque ; (b) en volume pour la seule partie haute : principe nouveau | **(a)** |
| PA-13 | Rotation de tir en penché (M8-C06) | (a) composée, dans l'ordre de tir atomique, sans repli vers le neutre ; (b) la rotation de tir remet au neutre et le tir part du neutre ; (c) refus de tout tir qui exige une rotation en penché | **(a)** |
| PA-14 | Connaissance déclarée (M8-C14) | (a) le penché est un changement effectif, comme une posture : une déclaration expire au penché ; (b) non | **(a)** |
| PA-15 | Révélation du tireur (M8-C09) | (a) le penché n'est pas un pas : la révélation dure ; (b) le redressement l'efface | **(a)**, texte actuel |
| PA-16 | Exploitation X1 avant T4 | (a) l'accepter, avec les coûts de PA-5 ; (b) pas de redressement volontaire dans la phase où l'unité a tiré | **(a)** ; (b) si l'essai montre un abus |
| PA-17 | Tir de réaction (T4) | **orientation, sans décision avant T4** : se pencher, se redresser, changer de côté et la rotation composée sont des déclencheurs, évalués après le mouvement ; la rotation simple n'en est pas un | à confirmer avec le mandat de T4 |
| PA-18 | Interface | boutons du bandeau et deux touches à choisir (Q et E sont prises) ; aperçu de tir depuis l'œil penché ; aperçu géométrique de la vue penchée en option | **boutons et touches ; aperçu géométrique en option** |
| PA-19 | État de penché d'une cible connue sans être vue (M8-C03) | (a) état réel, comme la posture en T1 ; (b) dernier état vu (mémoire nouvelle, aperçu ≠ tir) ; (c) neutre nominal (aperçu ≠ tir) | **(a)** (§7) |

**Correspondance avec la version 2 provisoire**, qui renumérotait : ses PA-5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17 et 18 sont devenus PA-10, 12, 5, 6, 7, 13, 8, 14, 15, 9, 16, 17, 18 et 11. PA-19 est nouveau (relecture, RL-07).

**Hors arbitrage :** la hauteur de la caisse de P4 est une donnée de scénario.

## 16. Découpage de l'implémentation (proposition)

**Dépendances :**

- PR nº 49 (T1) fusionnée ;
- PA-1 à PA-19 tranchés ;
- mandat d'inscription au registre : nouvelle fiche, ou annotations de `MEC-0007` et `MEC-0008`.

**Règles touchées (liste unique, reprise au §11) :**

| Règle | Ce que le penché y change |
|---|---|
| M7-C01 | contrôle d'intériorité de l'œil étendu au volume penché ; paramètres de penché dans le profil |
| M7-C02 | œil et points visés selon l'état de penché |
| M7-C03 | nouvelle commande, sur le modèle du changement de posture ; sort du penché au changement de posture (PA-6) |
| M7-C04 | rotation volontaire composée en penché (PA-7) |
| M7-C09 | réévaluation de la perception à chaque changement d'état |
| M8-C03 | rotation acceptée et exposition lues dans la vue du camp, état de penché compris (PA-19) |
| M8-C04 | grille des tranches hautes (PA-10) ; les deux exigences restent des critères |
| M8-C06 | rotation de tir composée (PA-13) |
| M8-C09 | révélation conservée par le penché (PA-15) |
| M8-C12 | œil des ennemis lu avec leur penché visible, et non plus l'œil nominal (PA-9) |
| M8-C14 | penché comme changement effectif (PA-14) |

| Partie | Contenu | Critères d'acceptation |
|---|---|---|
| P-1 Simulation : état et géométrie | état de penché dans l'unité ; paramètres de profil par posture (décalage de l'œil, boîte haute) ; contrôle d'intériorité étendu au volume penché ; points d'exposition et points visés penchés ; emprise composite (partie basse et partie haute) dans toutes les collisions | oracle indépendant étendu, point par point ; cas A : 10/18, seuils 562, 577 et 593 ; cas C : 2/18 ; huit orientations ; débord ≤ 750 mm ; seconde exigence de M8-C04 (tête exposée dès que l'œil dépasse) vérifiée par l'oracle, debout et à genou, dans les huit orientations et sur plusieurs angles |
| P-2 Simulation : commandes | se pencher, se redresser, changer de côté ; refus sans coût ; révélation par obstruction ; réévaluation de la perception ; redressement implicite au pas ; posture (PA-6) ; rotation composée (PA-7) ; tir (PA-13) ; M8-C14 (PA-14) ; état lu dans la vue (PA-19) ; événements publics (pour T4) | atomicité : aucune mutation après un refus, à chaque étape de la rotation composée ; non-fuite (M6-C16) : un refus causé par une unité inconnue ne la révèle que par obstruction ; déterminisme et rejeu ; performances dans les bornes de T1 |
| P-3 Client | boutons, touches, dessin penché concordant avec le volume, bandeau, aperçu de tir, étiquettes | contrôle fumée (penché, refus, rotation composée, tir) ; captures |
| P-4 Scénario | situations de la touche A : P3 à l'angle (cas A), riposte (cas C), mur d'arête qui bloque, angle en diagonale | tests de scénario certifiant chaque situation |
| P-5 IA (avec T2) | candidats (case, posture, état) ; lecture du penché visible des ennemis connus | relève du mandat de T2 |

**Tests indépendants.** Les expériences E-01 à E-08 peuvent servir de point de départ aux tests d'acceptation. Elles doivent être réécrites contre l'API réelle du penché, par un agent indépendant du développeur (`CLAUDE.md` §10).

## 17. Conséquences sur la feuille de route

- **T2 (Hostiles qui manœuvrent).** L'IA doit connaître le penché dès sa conception (PA-9) : choix de l'état parmi les candidats, et exposition aux ennemis connus calculée avec leur penché visible. Le coût de l'exposition est environ triplé. Placer le penché avant T2 évite de reprendre l'IA (PA-11).
- **T3 (armement étendu).** Une arme à une main, comme un pistolet, pourrait exposer moins que le fusil ; la latéralité n'existe pas (règle des mains de Kowlting, sans main dominante). Reco. : l'arme n'a aucun effet sur le penché tant que T3 n'en décide pas.
- **T4 (surveillance et réaction).** Déclencheurs (PA-17). L'angle tenu en surveillance devient une position défensive forte, à équilibrer par la portée et le champ de 90°.
- **U3 (pas latéraux debout et à genou).** Complémentaire du penché, sans dépendance.
- **Interposition (après le jalon M1 de `MEC-0008`).** Le penché n'y change rien. Si les unités bloquent un jour les tirs, comme dans Kowlting, la partie haute penchée devra en faire partie.

## 18. Relecture indépendante

Un agent distinct du rédacteur a relu la version 2 provisoire (verdict : conforme avec réserves, 19 constats dont 7 majeurs, aucun bloquant) et a réexécuté les expériences (sortie identique). Constats et traitement : annexe `ETUDE-PRISE-ANGLE-EXPOSITION-RELECTURE.md`. Les 19 constats sont traités dans la présente version, dont RL-11 en partie (voir l'annexe). Un second cycle de relecture, par un autre agent distinct, a relevé 8 constats (1 majeur) ; ils sont traités, et les expériences ont été réexécutées après chaque correction.

## 19. Limites et incertitudes

- **Modélisation.** Les volumes, points et contrôles du penché sont modélisés dans les expériences, pas implémentés. Leur intégration au moteur reste à faire et à vérifier (P-1, P-2).
- **Artifice de E-06.** La bataille réelle utilise une emprise élargie : seuls les vues et les tirs de P3 y sont représentatifs.
- **Généralité.** E-07 couvre un seul angle et des cibles debout. Le tireur est debout ou à genou, face à l'est ; aucune cible gagnée n'y est hors du champ, si bien que la rotation de tir en penché n'est pas mesurée sur un cas général. Aucune preuve générale de la réciprocité ni de la seconde exigence de M8-C04 n'est faite, seulement des mesures.
- **Vues penchées.** Les points visés penchés ne sont construits qu'une fois (§2.2).
- **Références.** OXCE n'a pas été exécuté ; Kowlting a été lu sur des points ciblés.
- **Coûts en TU.** Ce sont des valeurs d'essai, à vérifier en jeu.
- **Interface.** Aucune maquette ni capture n'a été faite pour le penché.
