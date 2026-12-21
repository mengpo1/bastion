# LOT-1W — Retour de réception de T1 : diagnostic de S5 et études A à D

Demande du propriétaire du 21 décembre 2026 (15:09 UTC), à la suite de la réception manuelle de T1 (13 essais conformes sur 14). Livrables demandés : diagnostic de S5, étude des évolutions fonctionnelles, règles concernées, propositions argumentées, arbitrages nécessaires et recommandation de séquencement, en tenant compte des acquis de Kowlting et d'OXCE.

- **Contraintes respectées** : aucune modification du moteur ni du client, aucun push, aucune fusion, ni P-1 ni T2.
- **Base** : branche `claude/lot-1w-t1-combat`, commit `2f018fe`, dont le code est celui de `35b60ac` (PR nº 49).
- **Références consultées en lecture seule** :
  - OXCE 8.7.1, commit figé `441cae1b071d249d40a223858cb6bd07fd5d791b` (`docs/references/OXCE-BASELINE.md`), règles `xcom1` et options par défaut. Les comportements sont décrits, rien n'est repris (D4).
  - Kowlting, commit `05eed1e`.
  - Fiches `MEC-0007`, `MEC-0008` (main), `MEC-0010` (PR nº 50), études LOT-1T, LOT-1U et prise d'angle.
- **Mesures** : sondes jetables, jamais versionnées, sur le scénario de combat de la touche A et sa graine. Elles portent sur le moteur, et sur le client Godot réel en mode headless, piloté par des événements simulés avec l'horloge de relecture réelle. Elles ne font que lire et rejouer.

## 0. Résumé

| Sujet | Conclusion | Recommandation |
|---|---|---|
| **S5** | Aucune anomalie trouvée dans le moteur ni dans le client. Les deux coups au but de P1 s'obtiennent exactement quand P1 est resté debout (ou à genou) en (12,1) à la fin du tour 1. C'est ce qui arrive quand **C est pressé pendant la relecture de la marche** : la touche ne fait que terminer la relecture, sans message. Au nouvel essai du propriétaire, les deux tirs manquent : **S5 est conforme, 14 essais sur 14**. | Résultat attendu inchangé. Guide corrigé. Proposer de ne plus perdre une touche pendant une relecture (RA-D2). |
| **A — Précision** | La borne de 100 % est normative et déjà admise par M8-C05 et M8-C07. Le maximum de 99 % ne vient que des paramètres d'essai : 84 pour la Dextérité 6, plus 15 en visé. Un soldat du scénario plafonne à 75 %. | Ajouter à chaque arme, et pour chaque mode, un **profil de courte portée** : modificateur selon la distance, négatif sous une portée minimale, positif dans une bande de fonctionnement. Le reste de M8-C05 est conservé. |
| **B — Réactions** | Dans OXCE, se relever, tirer et se rabaisser déclenchent chacun un contrôle de réaction. Le tireur ne peut donc pas se remettre à couvert avant que les ennemis qui le voient aient pu tirer. Une première tranche de T4 ne dépend pas techniquement de T2, mais la décision CB1 place T4 après l'essai de T2. | Avancer une tranche **T4a « Riposte »** avant T2, par une décision du propriétaire qui modifie ce séquencement : tir instantané de réaction après un pas, un changement de posture, un tir ou un rechargement, par un ennemi qui voit l'acteur et a les TU. Pas de réaction à une réaction. Marche interrompue. |
| **C — Mémoire visuelle** | Dans OXCE, un ennemi aperçu pendant le tour du joueur reste affiché jusqu'au début du tour suivant. Dans la phase de son camp, l'observateur voit des ennemis qui ne bougent pas : sa mémoire y est donc exacte. | **C1** maintenant : mémoire jusqu'à la fin de la phase du camp observateur, avec une présentation distincte. **C2** avec T2 : dernière position connue, possiblement périmée. |
| **D — Animation** | Proposée à l'inscription comme évolution future, présentation seule. | Texte proposé en section 6 (RA-D1), avec RA-D2 (relecture). |

Séquencement recommandé, détaillé en section 9 :
1. clôture de T1 et décisions sur A, B et C ;
2. lot A + C1 ;
3. T4a ;
4. P-1 à P-4 (penché), avec les déclencheurs de PA-17 ;
5. T2 avec P-5 et C2.

## 1. Diagnostic de S5

### 1.1 Reproduction sur le commit livré

- **Moteur.** La séquence du guide, rejouée depuis l'état initial, donne au tour 2 les mêmes lignes que le guide :
  - « P1 tire sur H1 (tir instantané, distance 4,0 cases, exposition 9/18, chance 30 %, coût 15 TU, sans rotation) : manqué (tirage 84 pour 30 %). »
  - puis le même tir, « manqué (tirage 72 pour 30 %) ».
  - Ces tirs utilisent les rangs 5 et 6 du flux de la graine. Le tour 1 en consomme 4 : les deux tirs au but de H3 sur P3, chacun avec son intensité.
- **Client réel** (Godot 4.7.2, scène pilotée par clics et touches simulés, horloge de relecture réelle) : mêmes ordres, mêmes lignes, même journal.
  - Panneau de combat : « Chance : 30 % », « Exposition : 9 / 18 », « Distance : 4,0 cases », « Coût : 15 (mode) + 0 (rotation) = 15 TU », « TU restantes : 23 ».
  - La chance affichée est celle que le moteur applique au tirage.
- **Graine et R** : graine 20261214. R recrée l'état initial, flux compris. Le flux est immuable et n'avance qu'avec un tir accepté : aucun aperçu, aucune marche, aucune posture, aucune rotation ni aucun refus ne tire (`RandomStream`, M8-C07).

### 1.2 Flux de la graine

Chaque rang du flux donne un jet (1 à 100) s'il sert à un tir, ou une intensité (50 à 150 %) s'il suit un coup au but.

| Rang | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Jet | 38 | 77 | 1 | 32 | 84 | 72 | 34 | 2 | 83 | 81 | 17 | 24 | 21 | 38 | 4 |
| Intensité | 53 | 90 | 134 | 83 | 127 | 92 | 51 | 55 | 104 | 63 | 112 | 128 | 97 | 91 | 84 |

À 30 %, deux coups au but consécutifs exigent un premier jet de rang k au plus égal à 30, puis l'intensité au rang k + 1, puis un second jet au plus égal à 30 au rang k + 2. Parmi les 40 premiers rangs, seuls k = 11, 13, 19 et 29 conviennent. Il faut donc que 10, 12, 18 ou 28 tirages aient été consommés avant le premier tir de P1, au lieu de 4.

### 1.3 Origine

- **Variante qui l'explique** : P1 reste debout (ou à genou) en (12,1) à la fin du tour 1.
  - Les Hostiles le voient, et huit tirs partent au lieu de deux, soit 10 tirages :
    - H1 sur P1 : manqué, manqué ;
    - H2 sur P1 : « touché, 10 de dégâts ; il lui reste 20 points de vie. », puis manqué ;
    - H3 sur P3 : manqué, puis « touché, 7 de dégâts ; il lui reste 23 points de vie. » ;
    - H4 sur P1 : manqué, manqué.
  - Au tour 2, les deux tirs de P1 touchent : « touché (tirage 17 pour 30 %), 15 de dégâts (intensité 128 %) » et « touché (tirage 21 pour 30 %), 11 de dégâts (intensité 91 %) ».
- **Mécanisme dans le client.** Après la seconde marche vers (12,1), la relecture dure 4 pas de 0,25 s. Pendant la relecture, une touche ou un clic la termine et n'a pas d'autre effet : l'entrée est consommée, aucune commande n'atteint le moteur (`BattleScene`, relecture du lot 1S, R2). La posture n'est donc pas changée, et rien ne le signale : le bandeau garde le message de la marche.
- **Reproduit dans le client** : C pressé une image après le clic, pendant la relecture, donne exactement ce tour 1 et ces deux coups au but. C pressé après la relecture donne les deux tirs manqués attendus.
- **Signes visibles** de cette variante dans le jeu :
  - l'aperçu du tir de P1 donne « TU restantes 31 » au lieu de 23, que P1 soit resté debout ou à genou : c'est le signe le plus sûr ;
  - huit tirs Hostiles au tour 1 ;
  - P1 à 20 PV au tour 2 ;
  - la marche vers (14,1) coûte 8 TU debout, ou 12 TU à genou, au lieu de 16 (reptation).
- **Autre cause équivalente** : T pressé avant C.
- **Portée de la conclusion.** Le retour ne donnait que le fait « deux coups au but ». D'autres consommations préalables (10, 12, 18 ou 28 tirages) le produiraient aussi. La cause retenue est la plus simple, et la seule reproduite dans le client. Aucune cause n'a été trouvée du côté du moteur : la chance affichée est la chance appliquée, et le flux ne dépend que des tirs acceptés.
- **Confirmation.** Au nouvel essai du propriétaire (21 décembre 2026, 15:31 UTC), les deux tirs de P1 manquent, et il attribue l'écart à sa manipulation.

### 1.4 Conséquences

- **Le résultat attendu ne change pas. S5 est conforme : la réception compte 14 essais conformes sur 14.**
- Le guide aurait dû demander d'attendre la fin de la relecture. C'est corrigé dans `LOT-1W-T1-RECEPTION.md` (règle de reproductibilité, étapes 2, 3 et 6 de S5), en local, à publier sur autorisation de push. Le signal retenu est le titre du bandeau d'événements, « Relecture de l'ordre de P1 : pas k sur N », présent tant que la relecture dure.
- Le comportement de la relecture est conforme à sa conception. Mais il a trompé un essai réel : une commande perdue sans message est un défaut d'ergonomie. Proposition RA-D2, section 6.

## 2. Arbitrages du propriétaire du 21 décembre 2026 (rappel)

| Point du rapport | Décision | Suite |
|---|---|---|
| P1. Persistance des révélations par obstruction | validé | aucune |
| P2. Tirs Hostiles à 0 % | validé pour T1 | réexaminer leur intérêt tactique pour l'IA, avec T2 ou T4a (seuil de réaction, section 4.3) |
| P3. Plafond de 99 % | à revoir | étude A |
| P4. « Se montrer, tirer, se cacher » sans riposte | comportement non satisfaisant | étude B |
| P5. Présentation | validée | conserver pendant les tests de gameplay |
| P6. Paramètres | validés pour les tests | reconduction en T2 à confirmer dans son mandat |

L'inscription de ces décisions dans `MEC-0008` (sections 7 et 8) relève d'un lot documentaire autorisé.

## 3. Étude A — Précision

### 3.1 Règle et paramètres actuels

**Formule (M8-C05).**

chance = arrondi[(précision(Dextérité) + modificateur du mode − pente(Perception) × max(0, d − portée efficace)) × exposition / 18], bornée entre 0 et 100.

- Arrondi unique, la moitié vers le haut.
- **Borne normative** : « bornée entre 0 et 100 % », « Aucune borne de 5 ou 95 % » (M8-C05). La section 7 la range parmi les « valeurs fixées par les décisions ». M8-C07 précise : « une chance de 100 toujours » touche. **100 % est donc déjà permis par les règles.**
- **Maximum résultant des paramètres d'essai** :
  - précision 36 + 8 × Dextérité, soit 84 à la Dextérité 6, plus 15 en visé : **99** ;
  - soldat du scénario (Dextérité 3) : 75 ;
  - Hostile (Dextérité 2) : 67.
- L'exposition multiplie le tout : tant que la précision avant exposition ne dépasse pas 100, une chance de 100 % exige 18/18.

| Distance (cases) | 1 à 10 | 12 | 15 | 20 | 25 |
|---|---|---|---|---|---|
| Soldat, instantané | 60 | 54 | 45 | 30 | 15 |
| Soldat, visé | 75 | 69 | 60 | 45 | 30 |
| Hostile, visé | 67 | 61 | 52 | 37 | 22 |

Exposition 18/18, Perception 3, portée efficace 10, portée maximale 25.

La distance ne joue qu'au-delà de 10 cases : à bout portant, un tir n'est pas plus sûr qu'à 10 cases.

### 3.2 Références

**OXCE.** Sources : `BattleUnit::getFiringAccuracy`, `RuleItem`, `Projectile::applyAccuracy`.
- **Précision** : statistique de tir × précision du mode de l'arme. Pour le fusil d'`xcom1`, de l'ordre de 110 % en visé, 60 % en instantané et 35 % en rafale. S'y ajoutent +15 % à genou et −20 % pour une arme à deux mains tenue d'une main, puis un facteur de santé et de blessures.
- **Distance** : une perte de `dropoff` points par case (2 par défaut).
  - Elle s'applique au-delà d'une portée haute et en deçà d'une portée minimale (`minRange`, 0 par défaut).
  - La portée haute est `aimRange` (200 par défaut), sauf avec l'option `battleUFOExtenderAccuracy`, désactivée par défaut : elle devient alors `snapRange` (15) pour l'instantané et `autoRange` (7) pour la rafale.
  - `maxRange` refuse le tir.
- **Résultat** : ce n'est pas un tirage « touché si tirage ≤ chance ». La précision règle l'écart d'une trajectoire autour du point visé : une précision supérieure à 100 % est possible et affichée telle quelle, mais elle ne rend pas le tir certain.

**Kowlting** (`src/regles/tir.lua`).
- Précision = précision de base de l'arme + gain × Dextérité − perte par case (selon la Perception) × distance, bornée par des valeurs de contenu.
- La perte commence dès la première case.
- La portée de l'arme est un refus.

### 3.3 Options

| Option | Contenu | Effet | Coût et règles touchées |
|---|---|---|---|
| A1 — Paramètres seuls | relever les tables, par exemple +25 en visé | 100 % possible, mais à toute distance jusqu'à la portée efficace : la distance reste sans effet en deçà | section 7 seulement ; aucune règle modifiée |
| **A2 — Profil de courte portée par arme et par mode (reco.)** | un modificateur M(arme, mode, d) défini par quelques points (distance → modificateur), linéaire entre eux, nul à partir d'une distance au plus égale à la portée efficace ; négatif sous une portée minimale, positif dans une bande de fonctionnement ; ajouté avant la multiplication par l'exposition | 100 % à courte portée, à découvert, avec l'arme et le mode qui le permettent ; malus de distance minimale possible pour de futures armes | M8-C05 (un terme de plus), M8-C02 (l'arme porte son profil), section 7 (valeurs), aperçu du client (ligne du modificateur) |
| A3 — Portée efficace propre à chaque mode | l'instantané perd plus tôt que le visé, comme l'option UFO Extender d'OXCE | différencie les modes à longue distance | M8-C05, M8-C02 ; utile surtout avec la rafale (T3) |
| A4 — Déviation de trajectoire (OXCE) | la précision règle un écart, la géométrie décide | rompt « la chance affichée est exactement celle de la résolution » (M8-C05) | refonte : écartée |

### 3.4 Exemple chiffré pour A2 (valeurs d'essai à décider)

Fusil de dotation :
- visé : +25 jusqu'à 3 cases, décroissant jusqu'à 0 à 6 cases ;
- instantané : +15 sur les mêmes distances ;
- portée minimale : aucune.

Ces valeurs sont illustratives : l'équilibrage relève du propriétaire.

| Distance (cases) | 1 à 3 | 4 | 5 | 6 à 10 | 12 | 15 | 20 | 25 |
|---|---|---|---|---|---|---|---|---|
| Soldat, instantané | 75 | 70 | 65 | 60 | 54 | 45 | 30 | 15 |
| Soldat, visé | **100** | 92 | 83 | 75 | 69 | 60 | 45 | 30 |
| Hostile, visé | 92 | 84 | 75 | 67 | 61 | 52 | 37 | 22 |
| Soldat, visé, exposition 9/18 | 50 | 46 | 42 | 38 | 35 | 30 | 23 | 15 |

**Arme illustrative à portée minimale** (type précision, non proposée en T1) : −10 par case sous 4 cases, 0 à 4 cases, +10 de 6 à 15 cases, retour à 0 à 20 cases, portée efficace 20. Soldat, visé (précision 75 avant profil) : 45 à 1 case, 75 à 4 cases, 85 de 6 à 15, 75 à 20, 60 à 25.

**Précision supérieure à 100 avant exposition.** Avec le profil du fusil, un tireur de Dextérité 4 à 6 dépasse 100 en visé à courte portée : 124 à la Dextérité 6 (84 + 15 + 25). La règle actuelle ne borne qu'à la fin (CB3). Ce tireur atteint donc 100 % dès 15/18 (124 × 15/18 = 103), et 96 % à 14/18. Les soldats du scénario (Dextérité 3) plafonnent à 100 exactement : pour eux, 100 % exige 18/18. Voir RA-A3.

### 3.5 Recommandation et arbitrages

A2 seule, en T1 et avec le fusil : la perte selon la Perception, l'exposition multiplicative, les bornes et l'arrondi unique restent inchangés. A3 serait à voir avec T3.

| Arbitrage | Question | Reco. |
|---|---|---|
| RA-A1 | Principe : profil de courte portée par arme et par mode (A2), plutôt que paramètres seuls (A1) | A2 |
| RA-A2 | Valeurs d'essai du fusil (bande, bonus par mode, portée minimale) | celles du 3.4, ou celles du propriétaire |
| RA-A3 | Une précision supérieure à 100 avant exposition peut-elle compenser une exposition partielle ? (a) oui, règle actuelle : borne finale seulement (CB3) ; (b) non : borne intermédiaire à 100 avant l'exposition, 100 % seulement à exposition complète (CB3 et M8-C05 modifiées) | (a) : aucune règle modifiée ; l'effet ne concerne que les meilleurs tireurs, à courte portée et presque à découvert ; à revoir avec l'équilibrage |
| RA-A4 | Portées efficaces par mode (A3) maintenant, ou avec T3 | avec T3 |

## 4. Étude B — Réactions

### 4.1 Fonctionnement dans OXCE

Références : `TileEngine::checkReactionFire`, `getSpottingUnits`, `getReactor`, `determineReactionType`, `tryReaction` (TileEngine.cpp, l. 2492 à 2890) ; `BattleUnit::getReactionScore` (l. 2698) ; `UnitWalkBState.cpp` (l. 225 à 245) ; `BattlescapeGame::kneel` (l. 480 à 497) ; `ProjectileFlyBState.cpp` (l. 97 à 130 et 640).

**Déclencheurs.**
- Les actions de l'unité du camp actif, et d'elle seule, déclenchent les réactions :
  - fin de chaque pas, une fois la case atteinte ;
  - changement de posture (s'agenouiller, se relever), une fois fait ;
  - fin d'un tir ou d'un lancer, après la dernière balle et l'impact ;
  - fin d'une attaque de corps à corps : le contrôle a lieu, mais il reste sans effet avec les options par défaut (`extendedMeleeReactions` à 0, `TileEngine.cpp`, l. 2858 et 2859) ;
  - chute.
- Ne déclenchent pas : une rotation seule, un rechargement.

**Qui réagit.**
- **Conditions** :
  - le réacteur est une unité d'un autre camp, ni hors de combat ni en passe de l'être ;
  - il est à la portée de vue ;
  - il a l'acteur dans son secteur de vue, ou a été touché par lui ;
  - il le voit et peut le viser ;
  - il a une arme prête et les TU de son mode de réaction.
- Un réacteur du joueur rend l'acteur visible au joueur.
- Une option de seuil de précision existe (`oxceReactionFireThreshold`, `reactionFireThreshold` pour l'IA), à 0 par défaut.

**Score et départage.**
- Score = Réactions × TU restantes / TU maximales.
- Un candidat doit avoir un score au moins égal à celui de l'acteur, lu en direct. L'acteur devient donc plus vulnérable à mesure qu'il dépense ses TU, et l'égalité profite au réacteur.
- Le meilleur candidat tire, puis son score baisse du coût du tir ramené à l'échelle (coût × Réactions / TU maximales). La boucle recommence jusqu'à ce qu'aucun candidat ne batte l'acteur.
- Au plus 10 réactions par réacteur pour un même déclencheur (compteur parti de 1, refus au-delà de 10).

**Mode, coût et précision.**
- Le tir instantané seulement (ou le corps à corps s'il est possible), au coût en TU et en munitions ordinaires, avec la précision ordinaire du mode.
- Le réacteur se tourne vers sa cible sans coût.

**Interruption.**
- Une réaction tirée interrompt la marche : le pas est acquis, le reste du chemin abandonné.
- Une posture ou un tir déjà faits ne sont pas annulés ; la réaction vient après.
- Le tir de réaction est annulé si sa cible est déjà hors de combat, ou si elle n'est plus l'unité active.
- **Découverte au même pas** : si le marcheur découvre un nouvel ennemi à ce pas, la marche s'arrête avant le contrôle de réaction, et il n'y a pas de réaction à ce pas.

**Réciprocité.** Un tir de réaction ne déclenche pas de réaction (seul le camp actif déclenche). La chaîne a une profondeur de 1.

**Réserve de TU.**
- Les boutons de réserve du joueur ne font qu'empêcher un déplacement qui entamerait la réserve. La réaction utilise simplement les TU restantes.
- En patrouille, l'IA réserve les TU d'un tir visé, d'une rafale ou d'un instantané selon son agressivité (`AIModule.cpp`, l. 630 à 645).

**Conséquence pour « se montrer, tirer, se cacher ».** Le tireur subit un contrôle après s'être levé, après chaque tir et après s'être rabaissé. Il ne peut pas se remettre à couvert avant que les ennemis qui le voient et le battent en score aient tiré.

**Kowlting.** Aucun tir de réaction (recherche négative dans son code).

### 4.2 Ce que donnerait une riposte dans le scénario de T1 (mesures)

Pour chaque moment déclencheur : Hostiles qui voient l'acteur, et aperçu de leur tir instantané (exposition, chance). Les autres Hostiles du camp qui ont une ligne de tir sont notés « sans vue ».

| Situation, moment | Hostiles qui voient l'acteur | Autres lignes de tir (sans vue) |
|---|---|---|
| S3, P4 se lève | H3 6/18 16 %, H4 6/18 17 % | H1 6/18 14 % (rotation de 2 huitièmes) |
| S3, après chacun des trois tirs de P4 | H3 16 %, H4 17 % | H1 14 % |
| S3, P4 se rabaisse | aucun | aucune |
| S4, P2 en (3,10), avant et après ses tirs | H2 18/18 46 % | aucune |
| S4, P2 reculé d'un pas | aucun | aucune |
| S5, P1 en (10,1), (11,1) et (12,1) | H1 46 %, puis 26 %, puis 26 % | H2, H3, H4 (26 à 52 %, rotation) |
| S5, P1 couché | aucun | aucune |
| S5, P1 à genou en (14,1), puis tourné et tirant | H1 4/18 12 %, puis 3/18 9 % | H2, H4 9 % |
| Angle de la ferme, P3 en (5,6) | H3 18/18 52 %, H4 15/18 43 % | H1 43 % |

- **TU des Hostiles pendant la phase du Joueur** :
  - au tour 1, tous ont 60 TU ;
  - après leur première phase, un Hostile qui a tiré n'en a plus (H3 : deux tirs visés et un rechargement, soit 60 TU) ;
  - ceux qui n'avaient pas de cible gardent 60 TU.
- **Exemple, départage OXCE avec des Réactions égales** : P4 se lève (56/60 TU), puis tire trois fois. H3 et H4, à 60 TU, réagissent après le lever et après chaque tir.
  - Chacun a assez de TU pour quatre instantanés (60 TU), ce qui fait 8 tirs à 16 ou 17 %.
  - L'espérance est d'environ 1,3 coup au but.
  - Rabaissé, P4 n'est plus vu.
  - Aujourd'hui : aucun tir.

### 4.3 Options par dimension

| Dimension | Options | Reco. pour T4a, et raison |
|---|---|---|
| Déclencheurs | (a) pas, posture, tir (OXCE) ; (b) (a) + rechargement ; (c) (b) + rotation volontaire | **(b)** : le rechargement à découvert doit être un risque (synthèse LOT-1U, §3) ; la rotation simple reste exclue, comme dans OXCE et dans l'orientation de PA-17, alors que la proposition LOT-1T l'incluait |
| Qui réagit | (a) un ennemi qui voit lui-même l'acteur après l'action (son champ, M7-C06) et a une ligne de tir (exposition non nulle) ; (b) tout ennemi dont le camp connaît l'acteur et qui a une ligne de tir, en pivotant | **(a)** : lisible (« il me voyait ») ; aucune rotation à payer, puisqu'un ennemi qui voit l'acteur l'a dans son champ (M8-C06) ; proche d'OXCE |
| Départage | (a) score OXCE avec une caractéristique Réactions (échelle 1 à 6, table) ; (b) même mécanisme avec des Réactions égales pour tous, c'est-à-dire la part des TU restantes ; (c) tout réacteur éligible tire une fois, sans départage ; (d) ordre « Surveiller » qui réserve des TU (proposition LOT-1T) | **(b)** pour T4a : la logique d'initiative d'OXCE (plus l'acteur a agi, plus il est exposé) sans nouvelle caractéristique ; la caractéristique Réactions (a) et l'ordre (d) pour la suite de T4 |
| Réactions par déclencheur | (a) au plus une par réacteur ; (b) plusieurs (OXCE, jusqu'à 10) | **(a)** : borne simple, assez dissuasive ; un réacteur peut tirer à chaque déclencheur |
| Mode et coût | tir instantané, coût et munitions ordinaires, chance ordinaire (M8-C05 du réacteur) ; option : malus de réaction | instantané, sans malus |
| Seuil de chance | (a) aucun (OXCE par défaut) ; (b) seuil minimal pour l'IA (lien avec P2) | **(a)** pour T4a ; (b) à revoir avec l'IA de T2 |
| Budget de TU | (a) TU restantes de la phase du réacteur (OXCE) ; (b) réserve gardée par le contrôleur Hostile | **(a) + (b)** : le contrôleur de T1 dépense tout ce qu'il peut, ce qui supprimerait la riposte des Hostiles engagés ; il garde la réserve d'un instantané (15 TU) quand il en a le choix (règle de M8-C10 à amender) |
| Interruption de la marche | arrêt après le pas où une réaction a été tirée, touchée ou manquée (sous-décision ARB-E, Q5.1, déjà dans cette direction) | oui |
| Même pas qu'une découverte (M7-C08) | (a) découverte d'abord, sans réaction à ce pas (OXCE) ; (b) réaction d'abord, puis découverte (reco. LOT-1T) | **(a)** : la main revient au joueur au premier contact, la réaction vient à son action suivante ; c'est de l'équilibrage, la décision revient au propriétaire |
| Réciprocité | pas de réaction à une réaction (profondeur 1) ; les deux camps réagissent (A4 : mêmes règles pour tous les camps) | oui aux deux ; en T1, les soldats réagissent aux tirs et rechargements des Hostiles avec les TU qu'ils ont gardées |
| Révélation du réacteur | M8-C09 : un tir révèle son auteur ; la section 4 suppose qu'aucun tir n'a lieu pendant une phase du camp visé | une réaction pendant la phase du camp visé révèle le réacteur jusqu'à la fin de cette phase (le camp visé peut répliquer) ; la révélation se termine plus tôt à la mort du réacteur, et un nouveau tir la renouvelle (M8-C09) ; le réacteur ne fait aucun pas pendant cette phase ; amender la section 4 |
| Interface | journal (« Réaction : H4 tire sur P4 : … »), effet de tir, arrêt de la relecture au pas concerné | oui ; aucune chance Hostile affichée (non-fuite) |

### 4.4 Tranche proposée : T4a « Riposte »

**Contenu :**
- Dans un scénario de combat, après chaque action acceptée d'une unité du camp actif (pas exécuté, changement de posture, tir, rechargement), chaque unité ennemie apte qui voit l'acteur, a une ligne de tir et les TU d'un tir instantané est candidate à la réaction.
- Les candidats dont la part de TU restantes est au moins égale à celle de l'acteur réagissent, par ordre décroissant de cette part, puis dans l'ordre canonique, une fois chacun.
- La réaction est un tir instantané ordinaire.
- Une marche s'arrête après le pas qui a provoqué une réaction.
- Pas de réaction à une réaction.
- Les Hostiles gardent si possible la réserve d'un instantané.

**Exclus :**
- la caractéristique Réactions ;
- l'ordre « Surveiller » et les boutons de réserve ;
- les réactions multiples par déclencheur ;
- le corps à corps ;
- les déclencheurs du penché, qui viennent avec P-2 et PA-17.

### 4.5 Faisabilité avant T2

- **Décisions en vigueur.** La décision CB1 dit : « T1 et T2 constituent le seul périmètre accepté de MEC-0008 » et « T3, T4 et U3 seront décidées après l'essai du premier affrontement complet ». La ligne « Tranches » de `MEC-0008` et la section 8 (« T4, après l'essai de T2 ») le reprennent. Avancer T4a est donc une **dérogation à une décision acceptée** : elle demande une décision du propriétaire, puis l'inscription de T4a dans `MEC-0008` par un lot documentaire. CB2 (« Les Réactions seront introduites lors de T4 ») reste compatible, puisque T4a n'introduit pas cette caractéristique.
- **Indépendance technique.** Une réaction ne demande pas que les Hostiles se déplacent : elle s'applique dès le scénario de T1. T2 en profitera ensuite (les marches Hostiles déclencheront les réactions des soldats).
- **Architecture.** Le contrat reste celui du moteur : le client ne calcule rien.
  - Les commandes du moteur sont des fonctions pures qui rendent un nouvel état. La réaction s'y ajoute comme une étape interne de la commande, atomique et déterministe : elle utilise le flux de tirages commun.
  - La marche a déjà un point d'arrêt après un pas (interruption de M7-C08), qui servira à l'interruption par réaction.
  - Le choix et l'aperçu du tir existent déjà (`ShotPlanning`), comme la résolution (`ShotResolution`) et les rapports de tir (`ShotReport`).
- **Contrats.**
  - Les résultats de commande s'enrichissent d'une liste de tirs de réaction et d'une cause d'interruption. L'ajout est compatible avec l'existant.
  - Les règles qui supposent qu'un tir n'a lieu que dans la phase du tireur changent : M8-C03 (« pendant la phase de son camp ») et section 4 de `MEC-0008`.
  - Les attendus chiffrés des scénarios (guide de réception) changent, puisque les réactions consomment des tirages.
- **Risques.**
  - Marche interrompue et restitution pas à pas dans le client.
  - Ordre des événements au même pas.
  - Équilibrage : les Hostiles de T1 ont 60 TU au tour 1.
  - Non-fuite du journal.
- **Taille estimée.** Moyenne :
  - moteur : 400 à 700 lignes et leurs tests ;
  - client : 200 à 300 lignes (journal, effets, arrêt de relecture).
  - Relecture indépendante requise : la modification est sensible (combat, perception, déterminisme).

### 4.6 Interactions avec `MEC-0010` (penché)

- **PA-15** : le penché n'est pas un pas, la révélation dure. Inchangé.
- **PA-16** : l'exploitation X1 (se pencher, tirer, se redresser) est acceptée avant T4 avec les coûts de PA-5. Avec T4a, se redresser après un tir déclenche une réaction : l'exploitation se referme.
- **PA-17** : la décision sur les déclencheurs est reportée à T4. Orientation : se pencher, se redresser, changer de côté et la rotation composée déclenchent, évalués après le mouvement ; la rotation simple non. T4a doit la trancher : la reco. est de suivre cette orientation.
- **M10-C11** (P-2 produit les événements nécessaires) : si T4a précède P-2, P-2 branche directement ces événements sur les réactions ; si P-2 précède, T4a les consomme.
- **Exposition d'un tireur penché** (M10-C04 : tête et épaules) : un réacteur l'atteint faiblement (étude de la prise d'angle, cas C : 2/18, 7 %). Le penché reste donc le bon moyen de prendre un angle sous la menace de réactions.

### 4.7 Recommandation et arbitrages

| Arbitrage | Question | Reco. |
|---|---|---|
| RA-B1 | Avancer une tranche T4a avant T2, par dérogation à CB1 (T4 après l'essai du premier affrontement complet) | oui |
| RA-B2 | Déclencheurs | pas, posture, tir, rechargement ; pas la rotation simple ; penché selon PA-17 |
| RA-B3 | Réacteur | ennemi qui voit l'acteur et a une ligne de tir |
| RA-B4 | Départage | part des TU restantes (Réactions égales), au plus une réaction par réacteur et par déclencheur |
| RA-B5 | Mode et seuil | tir instantané ordinaire, sans seuil |
| RA-B6 | Réserve des Hostiles | garder les TU d'un instantané quand c'est possible |
| RA-B7 | Même pas qu'une découverte : découverte d'abord, sans réaction à ce pas (OXCE), ou réaction d'abord (LOT-1T) | découverte d'abord |
| RA-B8 | Réciprocité | les deux camps, profondeur 1 |
| RA-B9 | Révélation du réacteur | jusqu'à la fin de la phase en cours du camp visé, ou jusqu'à sa mort ; un nouveau tir la renouvelle |

## 5. Étude C — Mémoire visuelle temporaire

### 5.1 Règles actuelles

- **M7-C09** : sans source active, une unité « redevient cachée sans trace ni dernière position (S12) ; aucune mémoire d'unité n'existe ».
- **B3** (`MEC-0007`) : disparition sans trace conservée « provisoirement », sans marqueur de dernière position connue.
- **`MEC-0008`**, section 9 : la dernière position connue est rangée « après M1 (S12 maintenue) ».
- **Sources existantes** : déclaration, obstruction, contact, vue, révélation par le tir (M8-C09).

### 5.2 Références

**OXCE, côté joueur.**
- Un ennemi vu reçoit un drapeau d'affichage. Ce drapeau n'est remis à zéro qu'au changement de camp actif, pour toutes les unités autres que celles du joueur (`SavedBattleGame::endTurn`, l. 1596 à 1610). Le calcul de vue qui suit le changement de camp le rétablit pour les unités vues.
- **Pendant le tour du joueur, un ennemi aperçu reste donc affiché jusqu'à la fin du tour**, à sa position réelle. Pendant ce tour, il ne se déplace pas.
- **Mémoire par soldat et par tour.** Chaque unité tient la liste des ennemis qu'elle a repérés pendant le tour. Cette liste n'est vidée qu'au début de son tour suivant (`BattleUnit::addToVisibleUnits` et `prepareNewTurn`, l. 2387 à 2401 et 2845). Une marche ne s'interrompt que si cette liste s'allonge (`UnitWalkBState.cpp`, l. 226 et 424). Un ennemi déjà repéré ce tour par ce soldat, perdu de vue puis revu, n'interrompt donc plus sa marche.
- **Tir.** Le tir ordinaire vise une case, et non une unité : il ne vérifie ni le drapeau d'affichage ni la vue (`BattlescapeGame.cpp`, l. 1920 à 1930). Seules la sonde mentale et les actions psi exigent que la cible soit affichée (l. 1815 à 1858).
- Aucun marqueur distinct de dernière position.

**OXCE, côté IA.**
- La mémoire se compte en tours : une cible reste connue tant que le nombre de tours depuis le dernier repérage ne dépasse pas l'`intelligence` de l'alien (2 à 8 dans `xcom1`).
- L'IA lit alors la position réelle. Ce n'est pas un modèle de dernière position ; c'est une connaissance qui s'apparente à de la triche.
- La mécanique « spotter / sniper » est inactive par défaut.

**Kowlting.** Aucune mémoire d'unité trouvée.

### 5.3 Observation décisive

Les ennemis ne se déplacent que pendant la phase de leur camp : postés en T1, manœuvrant dans leur phase en T2. Une réaction (T4a) est un tir, sans pas.

- **Une mémoire acquise pendant la phase du camp observateur reste exacte** jusqu'à la fin de cette phase : l'ennemi ne bouge pas.
- Seule une mémoire acquise pendant la phase adverse (T2 : un Hostile traverse la cour, puis sort de la vue) peut être périmée. C'est le vrai sujet de la « dernière position connue ».

### 5.4 Options

| Option | Contenu | Effets |
|---|---|---|
| C0 | statu quo (S12) | un ennemi perdu de vue disparaît aussitôt ; c'est le comportement jugé insatisfaisant |
| **C1 — Mémoire de phase (reco. maintenant)** | nouvelle source « mémoire » : une unité vue pendant la phase du camp observateur reste connue jusqu'à la fin de cette phase, même sans vue ; fin anticipée à sa mort constatée ; elle est dessinée à sa position, qui est exacte, avec une présentation distincte (contour ou transparence, étiquette « Source : mémoire ») | aucune information inexacte ; elle reste ciblable si l'exposition n'est pas nulle (M8-C03 : « l'une quelconque de ses sources ») ; la revoir n'interrompt plus la marche (M7-C08 : elle n'était pas inconnue), comme avec la mémoire par soldat et par tour d'OXCE, mais ici pour tout le camp et pour la phase ; symétrique pour l'IA |
| C2 — Dernière position connue (avec T2) | une unité vue pendant la phase adverse et perdue de vue reste marquée jusqu'à la fin de la prochaine phase du camp observateur, à la position, à la posture et à l'orientation observées (fantôme) ; ni ciblable, ni comptée pour les interruptions ; effacée si l'observateur voit la case vide ou l'unité ailleurs | information possiblement périmée, signalée comme telle ; lève en partie S12 et l'exclusion « après M1 » ; à concevoir avec les déplacements Hostiles de T2 |

**Expiration.**
- C1 : à la fin de la phase en cours du camp observateur, qui est la sienne.
- C2 : à la fin de la prochaine phase complète du camp observateur, comme l'échéance de M8-C09.

**Distinction visuelle :**
- **contact observé** : vu maintenant, rendu actuel ;
- **mémorisé** (C1) : position exacte, non vue ;
- **dernière position connue** (C2) : fantôme, peut-être périmé.

Le bandeau et l'étiquette donnent la source. Aucune chance ni aucun PV adverse ne sont affichés.

### 5.5 Effets mesurés dans le scénario

- **S5** : au second ordre vers (12,1), « Pas 3 : H1 n'est plus visible ». Avec C1, H1 reste dessiné, mémorisé, jusqu'à la fin de la phase du Joueur. En (14,1), P1 à genou face à l'est peut viser H1 sans se tourner d'abord : la rotation de tir (M8-C06) est payée dans l'ordre de tir.
- **S4** : après le repli de P2, H2 reste mémorisé jusqu'à T. Le comportement des Hostiles ne change pas, car leur mémoire de phase ne commence que dans leur phase.
- **Angle de la ferme** (cas A) : en (4,5), H3 disparaît aujourd'hui. Avec C1, il reste dessiné, mais l'exposition est nulle et le tir reste refusé. Le cas reste couvert par `MEC-0010`.

### 5.6 Interactions

- **M7-C08** : une unité mémorisée revue n'interrompt pas la marche. Moins d'interruptions répétées en zigzag. En T2, même règle pour l'IA.
- **M7-C10** (non-fuite) : C1 ne révèle rien qui n'ait été vu dans la phase. C2 ne montre que ce qui a été observé.
- **M8-C09** : la révélation par le tir reste une source distincte, qui ne demande pas la vue.
- **M8-C12** (IA) : une mémoire de phase est une information autorisée de son camp. La mémoire périmée (C2) de l'IA est à concevoir avec T2.
- **T4a** : une réaction exige la vue courante, pas la mémoire.
- **`MEC-0010`** : PA-19 décrit une unité connue non vue dans son état réel courant. Avec C1, l'état ne change pas dans la phase de l'observateur, sauf la rotation d'un réacteur pour tirer : PA-19 s'applique tel quel. Avec C2, un fantôme garde l'état observé : il faut préciser PA-19 pour cette source.

### 5.7 Recommandation et arbitrages

| Arbitrage | Question | Reco. |
|---|---|---|
| RA-C1 | Introduire la mémoire de phase C1 (modifie M7-C09, M6-C14 et B3 pour les scénarios de combat) | oui |
| RA-C2 | Une unité mémorisée est-elle ciblable (exposition non nulle exigée) ? | oui : M8-C03 admet déjà « l'une quelconque de ses sources » ; dans OXCE, le tir ordinaire vise une case, sans condition de vue |
| RA-C3 | Présentation distincte du mémorisé (contour ou transparence, source « mémoire ») | oui ; détails au mandat |
| RA-C4 | Dernière position connue C2 : avec T2, ou plus tard (exclusion « après M1 » à lever) | avec T2 |

## 6. D — Vitesse d'animation et relecture

**Inscription proposée (évolution future, présentation seule) :**

> Réglages indépendants de la vitesse d'affichage des déplacements des unités du Joueur et des unités adverses, dans le client seulement, sans incidence sur la simulation, les tirages ni les résultats.
>
> Aujourd'hui, la relecture d'une marche du Joueur dure 0,25 s par pas, et aucun déplacement adverse n'est animé, puisque les Hostiles sont postés en T1. Les déplacements Hostiles de T2 et les réactions de T4a en auront besoin.

Elle est proposée ici (RA-D1). Une fois décidée, elle sera ajoutée à une section « Évolutions futures » du README du client, au prochain lot qui touche le client.

**RA-D2 — Entrée pendant une relecture** (proposition liée à S5). Aujourd'hui, une touche ou un clic termine la relecture sans autre effet ni message. Options :
- (a) statu quo ;
- (b) terminer la relecture, puis exécuter la commande ;
- (c) terminer la relecture et afficher « Relecture terminée : commande non envoyée ».

Reco. : (b) pour les touches de commande (postures, rechargement, mode tir, fin de phase), et (c) pour un clic sur le plateau, dont la cible a pu changer. Ce n'est qu'un comportement du client, mais il touche une décision d'interface du lot 1S : l'arbitrage revient au propriétaire.

## 7. Règles concernées

| Règle | A | B (T4a) | C1 | C2 | Nature |
|---|---|---|---|---|---|
| M8-C02 Armement | profil de l'arme | | | | précisée |
| M8-C03 Ordre de tir | | tir hors de la phase du tireur (réaction) | cible mémorisée ciblable | | modifiée |
| CB1, ligne « Tranches » et section 8 de `MEC-0008` (séquencement) | | T4a avant l'essai de T2 | | | dérogation à décider |
| M8-C05 Chance (et CB3 si RA-A3 b) | terme de courte portée ; borne intermédiaire éventuelle | | | | modifiée |
| M8-C06 Rotation de tir | | réacteur qui voit : aucune rotation | rotation vers une cible mémorisée | | inchangée, appliquée |
| M8-C09 et section 4 Révélation | | tir pendant la phase du camp visé | | | modifiée |
| M8-C10 Hostiles postés | | réserve d'un instantané | | | modifiée |
| M8-C12 Information de l'IA | | | mémoire du camp | mémoire périmée | précisée |
| Section 7 Paramètres | valeurs du profil | coût de réserve | | | paramètres |
| Sections 8 et 9 Provisoires et exclusions | | levée partielle « aucun tir de réaction » (T4a) | | levée partielle « dernière position connue » | modifiées |
| M7-C08 Découverte pendant la marche | | ordre avec la réaction | revue d'une unité mémorisée | | précisée |
| M7-C09 et M6-C14 Sources, S12, B3 | | | source « mémoire » | fantôme | modifiées |
| M10-C09 et PA-19 ; M10-C11 et PA-17 | | déclencheurs du penché | | état observé du fantôme | à trancher |
| ARB-E, Q5.1 (`MEC-0001`, reportée) | | interruption même si manqué | | | reprise par renvoi |

## 8. Arbitrages nécessaires (liste consolidée)

| Arbitrage | Reco. |
|---|---|
| RA-S5 | S5 conforme après le nouvel essai du propriétaire ; le résultat attendu est maintenu ; le guide est corrigé (fait localement). |
| RA-A1 à RA-A4 | A2 ; valeurs du 3.4 ou du propriétaire ; borne finale seulement, règle actuelle (RA-A3 a) ; A3 avec T3 |
| RA-B1 à RA-B9 | T4a avant T2, par dérogation à CB1, contenu du 4.4 ; découverte d'abord au même pas (RA-B7) |
| RA-C1 à RA-C4 | C1 maintenant ; mémoire ciblable ; présentation distincte ; C2 avec T2 |
| RA-D1 | inscrire D comme évolution future (texte du 6) |
| RA-D2 | relecture : (b) pour les touches, (c) pour les clics |
| RA-P2 | réexamen des tirs Hostiles à faible chance : avec l'IA de T2 (seuil possible) |

## 9. Séquencement recommandé

1. **Clôture de T1.**
   - Publier la correction du guide (sur autorisation de push).
   - Réception de T1 : 14 essais conformes sur 14 après le nouvel essai de S5. Fusion de la PR nº 49 sur autorisation distincte.
   - Fusion de la PR nº 50 (`MEC-0010`) et annotation de `MEC-0008` pour T1.
2. **Décisions sur A, B et C** (cette étude), puis **un lot documentaire** :
   - modifications de `MEC-0008` (A, T4a et séquencement de CB1) et de `MEC-0007` (C1) ;
   - décision de PA-17 ;
   - inscription de D.
3. **Lot A + C1**, petit et peu risqué : profil de courte portée du fusil, mémoire de phase et sa présentation, RA-D2.
4. **T4a « Riposte »** : il corrige P4. C'est le changement de gameplay le plus important ; il précède le penché, pour que le penché trouve d'emblée sa raison d'être sous la menace des réactions.
5. **P-1 à P-4** (penché), avec les déclencheurs de PA-17 branchés sur T4a.
6. **T2** avec P-5 et C2 (dernière position connue, IA qui tient compte des réactions).
7. **Suite de T4** (Réactions, ordre « Surveiller », réserve), T3 et U3, après l'essai de T2.

**Variante.** Si le propriétaire préfère tenir le séquencement déjà validé pour `MEC-0010` (P-1 à P-4 avant T2), T4a peut se placer après P-4 et avant T2. Le penché reste alors exploitable sans risque (X1) jusqu'à T4a.

## 10. Vérifications et limites

**Vérifications.**
- S5 a été rejoué dans le moteur et dans le client réel, avec et sans C pendant la relecture. Les lignes, tirages, chances et TU cités sont ceux de ces exécutions.
- Les mesures des sections 4.2 et 5.5 viennent d'une sonde du moteur qui ne fait que lire l'état. Les sondes sont restées hors du dépôt.
- Les références OXCE ont été lues au commit figé ; les points décisifs ont été vérifiés directement dans le code :
  - score de réaction ;
  - garde du camp actif ;
  - contrôle en fin de pas et arrêt préalable sur découverte ;
  - contrôle après une posture ;
  - tir instantané seulement ;
  - rotation sans coût du réacteur ;
  - remise à zéro de l'affichage au changement de camp ;
  - tir ordinaire visant une case, sans condition de vue ;
  - mémoire par soldat des ennemis repérés dans le tour, qui commande l'interruption de marche ;
  - portées par défaut et option UFO Extender désactivée.
- Relecture indépendante de l'étude par un agent distinct du rédacteur : « conforme avec réserves ». Ses quatre constats majeurs et dix constats mineurs ont été traités : appuis OXCE de la section 5.2, chiffres de l'arme à portée minimale, dérogation à CB1, plafond de réactions, signes visibles de S5, précision supérieure à 100, rédaction des arbitrages.

**Limites.**
- Les journaux du premier essai du propriétaire ne sont pas connus. Le diagnostic retient la cause la plus simple, la seule reproduite dans le client ; le nouvel essai du propriétaire, conforme, la corrobore sans la prouver.
- Les valeurs chiffrées des propositions sont illustratives : l'équilibrage revient au propriétaire.
- L'estimation de taille de T4a est un ordre de grandeur.
- Aucune règle, aucun registre ni aucun code n'est modifié par cette étude.
