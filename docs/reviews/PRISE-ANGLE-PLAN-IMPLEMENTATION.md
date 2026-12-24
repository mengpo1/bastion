# Plan d'implémentation de la prise d'angle (`MEC-0010`) et réception de T1

> **Document de travail, non normatif.** Les règles sont celles de `MEC-0010` (`docs/gameplay/GAMEPLAY-DECISIONS.md`) ; en cas d'écart, la fiche prévaut. Ce plan détaille les contrats techniques, les critères d'acceptation et la stratégie de tests des lots P-1 à P-5. Il prépare aussi la réception de T1 (PR nº 49). Il ne vaut ni mandat ni autorisation d'implémentation.
>
> **Source :** message du propriétaire du 15 décembre 2026, §3 et §4 (`docs/mandates/BASTION-MANDAT-PRISE-ANGLE-VALIDATION-INSCRIPTION-transcription.md`).

## 1. Prérequis au lancement de P-1

| # | Prérequis | État au 15 décembre 2026 |
|---|---|---|
| 1 | T1 réceptionné : validation manuelle du propriétaire, puis fusion autorisée de la PR nº 49 | à faire (§6) |
| 2 | `MEC-0010` inscrite dans `main` : fusion autorisée de la PR nº 50 | à faire ; PR en brouillon |
| 3 | Annotation de l'état d'implémentation de `MEC-0008` pour T1, après la fusion de la PR nº 49 | à faire, sur autorisation |
| 4 | Mandat d'implémentation de P-1, avec le modèle et l'effort du coordinateur | à émettre par l'orchestrateur |
| 5 | Choix de la base de P-1 : `main` après la fusion des PR nº 49 et nº 50 | — |

**Pourquoi T1 d'abord.** P-1 modifie l'exposition (`Combat/Exposure.cs`) et l'œil (`Perception.cs`). Le premier n'existe que dans la PR nº 49, et les deux sont croisés par ses oracles (`ExposureOracle`, `ObservationOracle`). Démarrer P-1 avant la fusion de T1 imposerait une branche empilée et une reprise en cas de correction de T1.

## 2. Contrats techniques par lot

Ces contrats sont des choix techniques proposés (`CLAUDE.md` §2), à confirmer par chaque mandat. Les noms d'API sont indicatifs.

### P-1 — Simulation : état et géométrie

- **Données.**
  - État de penché de l'unité : `Lean` (`None`, `Left`, `Right`), dans l'état d'unité et dans `KnownUnit` (vue du camp, M10-C09). L'autre camp n'ayant pas le profil (`KnownUnit.Profile` réservé au camp de l'unité), la géométrie composite d'une unité connue (partie haute, œil penché) doit y être publiée comme ses dimensions et son ancrage, sinon l'aperçu et l'exposition ne peuvent pas la reconstruire.
  - Création d'une unité déjà penchée par un scénario : utile aux tests de P-1 et au scénario de P-4 ; à trancher par le mandat de P-1 (la fiche ne le dit pas).
  - Paramètres de penché par posture dans `PostureShape` : amplitude de l'œil, largeur, profondeur et bas de la partie haute, décalage de la partie haute. Le couché n'en a pas.
  - Origine du tir distincte de l'œil, de même valeur par défaut.
  - Validation de profil étendue à l'intériorité de l'œil penché dans le volume composite (M10-C03). Que la partie haute tienne dans la case est un critère de test des paramètres de la §5 (M10-I06), pas un nouveau motif de refus de profil : en faire un exigerait une décision.
- **Représentation commune (C1).** Un seul objet géométrique, par exemple `BodyGeometry` ou `UnitVolume`, construit depuis (case, orientation, posture, penché, profil). Il fournit :
  - l'emprise en plan, union de deux rectangles convexes ;
  - les prismes de la partie basse et de la partie haute ;
  - l'œil et l'origine du tir ;
  - les points visés ;
  - les 18 points d'exposition.

  Les collisions (`UnitFootprints`, `ContactGeometry`), la perception (`Perception`), l'exposition (`Exposure`), la sélection côté moteur et le rendu, via les données publiées, le consomment tous ; aucun ne recalcule la géométrie.
- **Collisions en plan.** L'emprise d'une unité penchée est l'union de deux polygones convexes. Les tests de chevauchement et de balayage s'appliquent à chaque polygone, sans nouveau noyau. Aucune rotation rigide en penché : le noyau de rotation est inchangé (étude §6.1).
- **Arithmétique exacte** dans ℚ(√2), décalages entiers dans le repère de l'orientation (M10-I02).
- **Hors P-1.** Aucune commande ; aucun changement de comportement observable tant que l'état reste neutre. Les tests existants restent verts sans modification.

### P-2 — Simulation : commandes

- **Commandes** : `Lean(side)`, `Straighten()`, `SwitchSide()`. Elles suivent les contrôles et l'ordre de M10-C05, sur le modèle de `ChangePosture`.
- **Ordre de déplacement** : redressement implicite et gratuit juste avant le premier contrôle physique du premier pas. Il n'est appliqué que si ce pas est accepté ; sinon, aucune mutation (M10-C06).
- **Changement de posture** : le penché tombe sans coût, et la nouvelle posture est contrôlée sur le volume neutre. Refusé, l'unité reste penchée.
- **Rotation composée**, volontaire ou de tir (M10-C07, M10-C08). Contrôles dans l'ordre : rotation du volume neutre (noyau existant), puis place de la partie haute dans l'orientation d'arrivée. Tous les contrôles sont faits avant toute mutation. Le premier refus annule l'ordre entier, avec révélation par obstruction.
- **Connaissance** :
  - le penché fait expirer une déclaration (M8-C14) ;
  - la révélation du tireur se maintient (M8-C09) ;
  - l'état de penché d'une unité connue est publié dans la vue de son camp.
- **Événements (C4)** : un résultat public, par exemple `LeanChanged`, avec unité, camp, case, orientation, posture, état avant et après, cause, coût et phase (M10-C11). Aucun abonné de réaction.
- **Exploitation de l'asymétrie des coûts (C3)** — analyse préalable, à vérifier par test :
  - **Changer de côté sans changer d'orientation :** 4 TU par la commande directe, ou 2 + 2 TU en se redressant puis en se penchant de l'autre côté. Une rotation composée conserve le côté relatif, donc aucune suite de rotations ne ramène à la même orientation avec l'autre côté pour moins cher. Une rotation de 180° inverse le côté dans le repère du monde, mais aussi l'orientation.
  - **Se redresser sans payer :** passer par un changement de posture (4 TU par transition dans le profil expérimental, donc 8 TU pour un aller-retour), ou par un pas, qui change de case. Aucun des deux n'est moins cher que 2 TU sans contrepartie.
  - **Conclusion provisoire :** aucun chemin plus économique que la commande directe n'a été identifié. Le test exhaustif de la §3.3 le vérifie avec les coûts réels du profil. Avec les coûts expérimentaux (1 TU par huitième), un demi-tour composé (4 TU) place la tête du côté opposé dans le repère du monde pour le prix d'un changement de côté, en inversant l'orientation : l'égalité dépend des paramètres, d'où la revérification à chaque modification de coûts (`MEC-0010`, §9).

- **Marche face à une unité mémorisée ayant changé de penché** *(ajout du 24 décembre 2026, mandat complémentaire de P-1 ; critère obligatoire de `MEC-0010`, section 9)*. Dans `BattleWalk.Communicated`, un pas refusé par l'état réel mais admis sur l'état mémorisé lève aujourd'hui `InvalidOperationException`, que l'unité soit mémorisée neutre ou penchée de l'autre côté. Un pas accepté dans les deux états, mais par un demi-tour de sens différent, en lève une seconde ; cela n'a été observé qu'avec un gabarit dressé décentré, qu'aucun profil livré n'emploie. P-2 remplace ces contrôles internes par un résultat défini, dont le contenu est à fixer par son mandat. Un marcheur debout ou à genou au gabarit du fantassin, centré dans sa case, ne touche pas la seule partie haute d'un voisin : les tests emploient un marcheur couché ou un gabarit plus large. Exemple reproduit : H1 en (5,5), face à l'est, mémorisée neutre et réellement penchée à droite ; fantassin couché en (7,7), face au sud-est, ordre vers (6,6).

### P-3 — Client

- Deux boutons et deux touches, choisis par le mandat parmi les touches libres, avec leur mode de lecture (les lettres du client sont lues par leur libellé, pas par leur position, contrairement à ce que disait l'étude §9) ; Q, E, Z, X, F, S, I, V, L, A, D, G, C, R et T sont déjà prises (`BattleScene.cs`).
- Dessin du haut du corps décalé, établi depuis la géométrie publiée par le moteur. Le cadre de sélection et la zone cliquable suivent le même volume (C1).
- Bandeau : état, coût, motif de refus. Aperçu de tir depuis l'œil penché, avec la rotation composée. Message « vu, aucune ligne de tir ».
- Aucun aperçu de ce que l'unité verrait. L'aperçu géométrique reste optionnel, sur décision du mandat.

### P-4 — Scénario

Situations de la touche A, sans modifier les situations existantes :

- P3 prend l'angle de la ferme (cas A) ;
- riposte de H3 (cas C) ;
- penché refusé par un mur d'arête ;
- angle en diagonale.

Chaque situation est certifiée par un test de scénario. Une procédure de validation manuelle accompagne le lot.

Limites géométriques à contrôler *(ajout du 24 décembre 2026, mandat complémentaire de P-1)*. La touche A utilise la carte de la touche 0, « ferme » dans les tests de P-1 :

- **Fente entre deux obstacles.** Deux des 125 cas relevés sont sur cette carte : tireur en (2,6) ou en (6,6), debout, face à l'est, penché à gauche ; cible en (15,5) ou en (12,5), à genou, face à l'ouest, penchée à gauche. Tireur et cible y sont tous deux penchés : ces cas ne peuvent pas se produire avant que les Hostiles se penchent (T2). Contrôler les positions réellement proposées par P-4.
- **Bout ouest du muret.** Cible penchée en (12,1), tireur couché, notamment en (10,3), (9,4), (9,5) ou (8,7), et en (7,8), hors de l'échantillon de P-1. Les Hostiles de la touche A sont debout et ne changent pas de posture en T1 : le cas ne se présente que si P-4 place un Hostile couché.

### P-5 — IA, avec T2

Les candidats de l'Hostile deviennent (case, posture, état de penché). L'exposition aux ennemis connus est calculée avec leur penché visible (M8-C12 annotée). Les critères relèvent du mandat de T2, qui devra aussi dire si l'amplitude du penché d'un ennemi est une donnée publique du gabarit, comme l'œil nominal (M8-C12). Coût de calcul attendu : environ trois fois celui de T2 sans penché (étude §13).

## 3. Stratégie de tests indépendants et de non-régression

### 3.1 Organisation

- **Tests d'acceptation.** Écrits par un agent distinct du développeur, à partir de la fiche et du mandat seulement, contre l'API réelle (`CLAUDE.md` §10). Les expériences de l'étude (`ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/`) leur servent de point de départ, pas de code à copier.
- **Oracles.** `ObservationOracle` et `ExposureOracle` de T1, étendus au penché dans leur propre repère (rotations de `ExactOracles`). Ils ne réutilisent ni `Footprint.Frame` ni la nouvelle géométrie du moteur.
- **Sabotages.** Le relecteur modifie volontairement une règle et vérifie qu'au moins un test échoue. Par exemple :
  - inverser le côté ;
  - oublier de décaler un point ;
  - redresser avant de contrôler le pas ;
  - muter l'unité avant le dernier contrôle d'une rotation composée ;
  - publier le penché d'une unité inconnue.

  Chaque sabotage survivant est expliqué dans le rapport.

### 3.2 Généralisation géométrique (C6)

Les assertions portent sur des propriétés, pas seulement sur des valeurs :

- **Situations couvertes :**
  - orientations : les 8, pour chacun des deux côtés ;
  - postures du tireur : debout et à genou ;
  - postures de la cible : debout, à genou et couchée ;
  - obstacles :
    - angles de bâtiments, toutes orientations ;
    - caisses, murets ;
    - murs d'arête sur les quatre côtés ;
    - obstacles jointifs ;
  - cartes : plusieurs cartes générées de façon déterministe.
- **Propriétés vérifiées :**
  - la partie haute reste dans la case ;
  - l'emprise est l'union exacte des deux polygones ;
  - égalité moteur et oracle pour chaque compte d'exposition et chaque vue ;
  - les deux exigences de M8-C04 sur toutes les situations où l'œil dépasse d'un abri ;
  - symétrie gauche et droite par réflexion de la carte.
- **Non-régression des valeurs de l'étude :**
  - cas A : 10/18, et seuils 548, 562, 577 et 593 mm en faisant varier l'amplitude ;
  - cas B : 0/18 ;
  - cas C : 2/18 ;
  - muret : 9/18 et 3/18.

### 3.3 Atomicité, coûts et cloisonnement

- **Atomicité (C2).** Pour chaque refus possible de chaque commande, l'état complet de la bataille est identique avant et après, hormis la connaissance acquise par obstruction. Un test par étape de la rotation composée, volontaire et de tir.
- **Asymétrie des coûts (C3).** Recherche exhaustive en largeur des suites de commandes, sur une unité seule en terrain libre et à côté d'un mur d'arête. Commandes : se pencher, se redresser, changer de côté, rotations volontaires, changements de posture. Pour chaque paire d'états (orientation, posture, côté), le coût minimal trouvé est comparé au coût de la commande directe. Tout écart est rapporté au propriétaire.
- **Cloisonnement (C5).** Tests jumeaux : deux batailles qui ne diffèrent que par l'état de penché d'une unité inconnue d'un camp donnent, pour ce camp, des vues, aperçus, journaux, restitutions d'événements (M10-C11), refus et décisions de l'IA identiques.
- **Événements (C4).** Contenu exact pour chaque cause ; aucun événement pour une action refusée.

### 3.4 Non-régression

Restent intégralement verts, sans modification des tests existants :

- les suites de tests de `MEC-0003` à `MEC-0009` ;
- les tests de T1 ;
- les scénarios Godot 0 à 9 et le scénario de combat existant ;
- le contrôle fumée ;
- les mesures de `CombatPerformanceTests`.

Chaque lot exécute aussi :

- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` ;
- `bash scripts/harness/test-hooks.sh` ;
- la CI de la PR, étape de traçabilité comprise (« Traçabilité simulation : MEC-0010 — … »).

## 4. Traçabilité des arbitrages

| Arbitrage | Décision du 15/12/2026 | Règle de `MEC-0010` | Règles annotées | Lot | Vérification prévue |
|---|---|---|---|---|---|
| PA-1 | M3 | fiche entière | — | P-1 à P-5 | — |
| PA-2 | A, 600 mm | M10-C03, §5 | M7-C01, M7-C02 | P-1 | points et œil contre l'oracle |
| PA-3 | A | M10-C03 | M7-C01 | P-1 | origine du tir égale à l'œil |
| PA-4 | B, tête et épaules | M10-C02, §5 | M7-C01 | P-1 | volume, débord ≤ 750 mm |
| PA-5 | 2 / 2 / 4 TU, rotation au coût normal | M10-C05, M10-C07, §5 | M7-C04 | P-2 | coûts ; C3 |
| PA-6 | A | M10-C06 | M7-C03, M8-C08, M9-C01 | P-2 | fins du penché |
| PA-7 | A | M10-C07 | M7-C04 | P-2 | atomicité (C2) |
| PA-8 | A | M10-C01 | — | P-2 | refus couché |
| PA-9 | A | M10-C10 | M8-C11, M8-C12 | P-5 | mandat de T2 |
| PA-10 | A | M10-C04 | M8-C04 | P-1 | exigences de M8-C04 |
| PA-11 | A | §8 | `MEC-0008` §12 | — | ordonnancement |
| PA-12 | A, en plan | M10-C02 | M7-C01 | P-1 | 24 cas sur 960 avec un couché |
| PA-13 | A | M10-C08 | M8-C06 | P-2 | atomicité du tir |
| PA-14 | A | M10-C09 | M8-C14 | P-2 | expiration d'une déclaration |
| PA-15 | A | M10-C09 | M8-C09 | P-2 | révélation maintenue |
| PA-16 | A | M10-C06 | — | P-2 | redressement après tir permis |
| PA-17 | décision définitive au mandat de T4 | M10-C11 (événements), §7 | `MEC-0008` §12 | P-2 (événements) | C4 |
| PA-18 | recommandation v2 | M10-C12 | — | P-3 | contrôle fumée |
| PA-19 | A, sous réserve du cloisonnement | M10-C09, M10-I05 | M8-C03 | P-2 | C5, tests jumeaux |
| C1 à C6 | validées | M10-I03 à M10-I05, §9 | — | P-1, P-2 | §3 |

## 5. Interactions vérifiées avec les autres mécaniques

| Mécanique | Interaction | Où c'est réglé |
|---|---|---|
| Marche, marche basse (`MEC-0003`, M9-C02) | redressement implicite au premier pas | M10-C06, M9-C01 annotée |
| Reptation (M9-C03) | sans objet : le penché est exclu couché | M10-C01 |
| U3 (non autorisée) | complémentaire, sans dépendance | `MEC-0010` §1 |
| Collisions communes (M9-C04) | volume réel composite, en plan | M10-C02, M7-C01 annotée |
| Postures (M7-C03) | le penché tombe sans coût | M10-C06, M7-C03 annotée |
| Rotation volontaire (M7-C04) | composée | M10-C07, M7-C04 annotée |
| Perception (M7-C02, M7-C06, M7-C09) | œil et points visés penchés ; moments de réévaluation | M10-C03, M10-C04, M10-C05 |
| Perception inchangée selon la posture (M9-C08) | non contredite : le penché est un état distinct de la posture, et sa visibilité découle de la géométrie | — |
| Tir (M8-C03, M8-C04, M8-C06) | vue du camp, grille, rotation de tir composée | M10-C04, M10-C08, M10-C09 |
| Révélation, déclarations (M8-C09, M8-C14) | révélation maintenue, déclaration expirée | M10-C09 |
| IA (M8-C10 à M8-C12) | aucun penché en T1 ; en T2, P-5 | M10-C10, M8-C11 et M8-C12 annotées |
| Mort (M8-C08) | chute depuis le volume neutre | M10-C06, M8-C08 annotée |
| Interposition (`MEC-0008` §8) | inchangée ; la partie haute en fera partie si les unités bloquent un jour les tirs | `MEC-0010` §7 |

## 6. Réception de T1 (PR nº 49)

**État constaté le 15 décembre 2026** (`gh api`) :

| Élément | Constat |
|---|---|
| PR nº 49 | ouverte, brouillon, non fusionnée |
| Branche et tête | `claude/lot-1w-t1-combat`, `35b60accbdf9f2d00c3cb10e879a6a19bf85e325` |
| Base | `main` à `6fd9e68`, encore la tête de `main` : aucune mise à jour nécessaire |
| CI sur la tête | 2 exécutions « build-test » réussies (14 décembre 2026, 17 h 29 et 17 h 30 UTC) |
| Fusionnabilité | « clean » |
| Commentaires et revues GitHub | aucun |
| Relecture indépendante | conforme avec réserves ; M-1 et m-1 à m-3 traités (`docs/reviews/LOT-1W-T1-COMBAT-RELECTURE.md`, sur la branche) |
| Recouvrement avec la PR nº 50 | un conflit textuel trivial dans `docs/mandates/README.md` : les deux PR ajoutent leurs lignes d'index à la fin du même tableau (mesuré par `git merge-tree`, relecture RI-02). La PR nº 49 ne touche pas `docs/gameplay/`. Si la PR nº 49 est fusionnée la première, la PR nº 50 devra intégrer `main` (fusion de `main` dans sa branche, sur autorisation), en conservant toutes les lignes d'index dans l'ordre chronologique, avant sa propre fusion |

**La validation de l'étude du penché ne vaut ni acceptation ni fusion de T1.**

**Contrôles restant nécessaires à la réception définitive :**

1. **Validation manuelle par le propriétaire.** Procédure de six étapes du rapport `docs/reviews/LOT-1W-T1-COMBAT.md`, sur un vrai écran avec clavier et souris. Ce contrôle n'a jamais été fait : le client n'a été vérifié qu'en mode headless et en rendu logiciel.
2. **Décisions sur les six points soumis par ce rapport :**
   - persistance des révélations par obstruction ;
   - tirs Hostiles à 0 % ;
   - plafond de 99 % ;
   - « se montrer, tirer, se cacher » sans riposte en T1 ;
   - présentation artistique ;
   - reconduction des paramètres expérimentaux en T2.

   PA-16 n'en tranche aucun : il accepte l'exploitation X1 avec le penché, et non la tactique de posture et de marche de T1 visée par le point 4, qui reste à juger. Le point 6 relève du mandat de T2.
3. **Autorisation distincte de fusion** de la PR nº 49, puis passage de brouillon à prête par le propriétaire. L'agent ne peut pas faire ce passage.
4. **Après la fusion :**
   - CI post-fusion sur `main` ;
   - annotation de l'état d'implémentation de `MEC-0008` pour T1 (texte historique conservé), sur autorisation, comme pour `MEC-0009`.
5. **Recommandé avant la fusion, si le propriétaire le souhaite :** réexécuter la suite complète et le contrôle fumée sur la tête `35b60ac`. Aucun commit n'a eu lieu depuis la CI verte, donc ce contrôle n'est pas obligatoire.
