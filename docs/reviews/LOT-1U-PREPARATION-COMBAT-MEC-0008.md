# Bastion — Préparation du combat (`MEC-0008`) : arbitrages actualisés après la marche basse et la reptation

**Date :** 13 décembre 2026. **Lot :** LOT-1U, autorisation de nuit v1.5 du propriétaire (message du 13 décembre 2026, 20:52:30 UTC), priorité 3 (§5) ; elle complète le mandat LOT-1U v1.4 (U2). L'archivage de ces deux textes dans `docs/mandates/` relève du fil de U2 (branche `claude/lot-1u-u2-reptation`), pas de la présente PR. **Base :** `main` à `b4e6b10`, PR nº 45 fusionnée. **Branche :** `claude/lot-1u-preparation-combat`, strictement documentaire.

> **Synthèse, sans implémentation.** Elle ne crée pas la fiche `MEC-0008`, n'écrit dans aucun registre et ne décide rien. Chaque « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire.
>
> Elle actualise, sans refaire d'étude générale, trois documents : la proposition `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md` (« la proposition ») ; la synthèse `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` (« la synthèse ») ; l'étude `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` (« l'étude »). Elle tient compte de `MEC-0009` telle qu'acceptée.
>
> Les valeurs chiffrées sont des données d'essai, sans valeur d'équilibrage. Rien n'est repris d'OXCE ni des jeux X-COM (décision D4 de `docs/references/OXCE-BASELINE.md`). Le dépôt Kowlting n'étant plus rattaché au projet, ses apports sont ceux que la proposition a relevés (§2.3, commit `05eed1e`).
>
> Marques :
> - **[A]** : fiche acceptée ;
> - **[R]** : sous-décision validée d'une fiche reportée, décidée mais sans gameplay autorisé ;
> - **[K]** : Kowlting ;
> - **[O]** : OXCE selon une analyse du dépôt, sans fidélité revendiquée ;
> - **[NV]** : non vérifié ;
> - **CB1 à CB8** : décisions structurantes soumises au propriétaire (§4).

## En bref

- **Depuis la synthèse :**
  - D0 est réglée : la PR nº 42 (`MEC-0007`) est fusionnée (`c032a58`) ;
  - `MEC-0009` est acceptée [A] : U1 (marche basse et aperçu) est implémentée et validée par le propriétaire (PR nº 45), U2 (reptation) est en cours ;
  - le calendrier est décidé [A] : U2 est coordonnée avec T1 et achevée avant T2, et la préparation de l'IA se fait lors de T2 (L3).
- **Huit décisions structurantes, CB1 à CB8,** remplacent les vingt-deux lignes D0 à D21 (correspondance au §7). Chacune porte une reco. Accepter la reco d'une décision accepte aussi les règles qui y sont rattachées, sauf objection.
- **Des règles acceptées seraient modifiées ou étendues** par ces recos (§4.9) : exclusions du combat levées ; la mort et le tir ajoutés à M7-C09 ; la marche, la posture et la rotation ouvertes aux Hostiles ; la fin de leur inactivité ; la suspension B-3 remplacée par l'issue de la bataille ; une exception de non-fuite. Ces modifications demandent une acceptation explicite.
- **Recos nouvelles ou modifiées :**
  - caractéristiques sur une échelle de 1 à 6, dont une seule sert en T1 (Tir), et points de vie comptés à part (CB2) ;
  - **munitions limitées et rechargement simple dès T1**, avec deux modes, instantané et visé : les munitions pèsent surtout dans les duels à couvert, qu'elles poussent à rompre par la manœuvre (§3, CB4) ;
  - exposition calculée sur six tranches au lieu de trois : avec trois, un soldat à genou derrière le muret de 1 000 mm serait aussi exposé que debout (§2.2, CB3) ;
  - rotation de tir seulement si la cible est hors du champ du tireur (CB3) ;
  - un tireur reste révélé au camp visé jusqu'à son premier pas dans une phase ultérieure de son camp : il ne peut pas s'effacer d'un pas après son tir (CB6) ;
  - les Hostiles tirent dès T1, puis se déplacent en T2 dans leur posture, selon les règles du Joueur (CB7, avec les amendements de l'étude).
- **Découpage :**
  - T1, un échange de tirs plus riche ;
  - T2, l'adversaire manœuvre : c'est le premier affrontement complet ;
  - après l'essai de T2, T4 (réactions) avant T3 (armement étendu), reco à confirmer à ce moment-là.
- **Réponse attendue :** pour CB1 à CB8, « reco. acceptée », une autre option, ou « à reporter » ; pour les modifications du §4.9, une acceptation explicite. Un mandat d'inscription rédigerait ensuite `MEC-0008` pour T1 et T2.

## 1. Point de départ

### 1.1 Décisions déjà acceptées, à ne pas redemander

| Domaine | Décisions | Statut |
|---|---|---|
| Bataille à trois camps, phases, marche multi-unités, unités cachées, obstruction (M6-C12), non-fuite (M6-C16), planification sur la seule vue du camp (M6-I09) | `MEC-0006` | [A] |
| Postures (4 ou 8 TU), rotation volontaire (1 TU par huitième, volume balayé, M7-C04), yeux à 1 650, 1 050 et 350 mm au centre de la case de référence, ligne de vue 3D exacte (M7-C05), champ de 90°, portée de 18 m, interruption à la découverte d'un ennemi (M7-C08), sources et moments de réévaluation (M7-C09), non-fuite (M7-C10). Pour la vue, aucun bonus forfaitaire de couverture ni de précision (C5) : « Ces modalités ne constituent pas des choix définitifs pour les futures mécaniques de combat » | `MEC-0007` | [A] |
| Un seul ordre de déplacement, dans la posture courante : marche ; marche basse à 6 TU par pas ; reptation à orientation fixe dans huit directions, à 8 ou 10 TU. Diagonales en L ; aucun changement automatique de posture ; corps traversables dans les trois modes (M9-C04) ; aperçu du trajet et du coût ; perception inchangée (M9-C08) | `MEC-0009` | [A] ; U1 dans `main`, U2 en cours |
| Calendrier L3 : U2 « coordonnée avec T1 et achevée avant T2 » ; « Préparation des adaptations nécessaires à l'IA lors de T2 » ; U3 après l'essai de T2 ; pas d'optimisation de l'IA avant qu'elle soit nécessaire | `MEC-0009` | [A] |
| Profil d'essai : 60 TU (60 récupérées par tour), énergie 100 (20 récupérées) | Q4.6 | [R] |
| Tir de réaction effectivement tiré : il interrompt la marche même s'il manque, il est résolu à la frontière du pas, et ce pas n'est débité qu'une fois | ARB-E, Q5.1, Q4.13 | [R] |
| Une incapacité interrompt l'action | Q4.14 | [R] |
| Dégâts des collisions : tirage de 50 à 150 %, arrondis, santé et étourdissement séparés, armure par zone et direction | CO-05 à CO-09 | [R], par analogie seulement |
| Réactions utilisées pour les esquives : `P = clamp(R_effectif + B_visibilité + 5n, 0, 100)` | ES-05 | [R] |
| Hasard contrôlable par une graine, ordre de traitement déterministe, tests reproductibles | EN-10 | [R] |
| Contrôleurs distincts, limités à l'information autorisée de leur camp (QO-13) ; planification sur la connaissance autorisée, découverte et interruption sans nouvelle planification (QO-16) | QO-13, QO-16, appliquées par `MEC-0006` (section 2) | [A], par renvoi |
| Force convertie en capacité de portage par une table propre à chaque type ; surcharge appliquée aux TU | Q4.5, ARB-D, Q3.14 | [R] |
| Disparition sans trace, sans dernière position connue | S12 ; B3 de `MEC-0007` | [R] ; [A] |

Rien du combat n'existe dans le moteur : ni santé, ni précision, ni arme, ni hasard.

**Reste ouvert :** D1 à D21 de la synthèse, qui ne sont que des recommandations. `MEC-0009` (section 7) n'a ni repris ni décidé les amendements de D17 et de D19 proposés au §7 de l'étude. Le présent document les reprend dans CB1 à CB8, sans rien décider.

## 2. Ce que la marche basse et la reptation changent pour le combat

### 2.1 Constats

| Constat | Conséquence pour le combat | Où |
|---|---|---|
| Reptation à orientation fixe (M9-C03) : le couché se décale ou recule sans quitter la menace des yeux | Un tireur couché garde sa face : sa cible est souvent déjà dans son champ, sans rotation (CB3). Un pas latéral, un tir, puis le retour à couvert : le tireur reste repéré (CB6), mais à couvert | CB3, CB6 |
| Coûts de déplacement (M9-C06) : marche basse 6 TU, reptation 8 ou 10 TU | Le tir se paie sur le même budget que le déplacement : quatre cases de reptation et un tir visé (56 TU), ou un pas latéral, un tir visé et le retour (44 TU sur 60, §5.2). L'aperçu de U1 dit déjà ce qui reste | CB4 |
| Perception inchangée (M9-C08), géométrie seule | Une posture basse n'est moins exposée que par la géométrie. Le jeu de points d'exposition décide donc si se baisser protège (§2.2) | CB3 |
| Yeux à 1 650, 1 050 et 350 mm | Derrière le muret de 1 000 mm, un soldat à genou tire par-dessus, alors qu'un couché est à l'abri mais ne tire pas. Derrière la caisse de 1 300 mm, seul un soldat debout tire (§2.2) | CB3 |
| Pas de tir de réaction en T1 et T2 (reco. de la synthèse) ; pas de mémoire des positions (S12 [R], B3 [A]) | Être vu pendant le trajet est sans conséquence (étude, §5.5). Les modes bas valent par l'économie, la posture et l'orientation conservées, et la position d'arrivée. Leur discrétion comptera avec les réactions (§8) | §6 |
| L'ordre de marche ne vise que les unités du Joueur (M6-C09, précisée par M9-C01) | En T2, les Hostiles se déplaceraient dans leur posture, selon les mêmes règles : ce serait une extension de règles acceptées (§4.9). « Seul un Hostile debout marche » (D17) deviendrait caduc ; D19 s'étendrait aux trois modes | CB7 |
| Corps traversables dans les trois modes ; volume couché ancré par la tête | La chute du corps d'un tué (D15) est inchangée ; un rampant tué est déjà couché | CB5 |
| Calendrier L3 [A] | T1 peut avancer pendant la fin de U2 ; T2 attend U2, et la préparation de l'IA s'y fait | §6 |

### 2.2 Exposition derrière le muret : pourquoi la grille compte

Calcul fait hors moteur, en fractions exactes, par un script jetable non versé ; l'oracle du dépôt devra le certifier.
- **Coupe :** verticale, perpendiculaire au muret de la touche 0, un bloc d'une case de 1 500 mm de profondeur et de 1 000 mm de haut.
- **Positions :** la cible, face au muret, est au centre de la case voisine ; le tireur, debout, à 4, 8 ou 12 cases (6 à 18 m) de l'autre côté. De côté, la cible expose un peu plus à courte distance : à genou, 2/9 à 4 cases avec six tranches.
- **Points :** dans le plan médian du corps, au milieu de tranches égales de la hauteur ; le frôlement laisse passer la ligne (M7-C05).

Résultat identique aux trois distances :

| Cible derrière le muret | Trois tranches (synthèse, D13) | Six tranches (reco.) | Part du corps au-dessus du muret |
|---|---|---|---|
| debout (1 800 mm) | 1/3 | 1/2 | 44 % |
| à genou (1 200 mm) | 1/3 : la ligne vers le point haut, à 1 000 mm, passe au-dessus du muret | 1/6 | 17 % |
| couché (500 mm) | 0 | 0 | 0 |

- **Trois tranches ne suffisent pas.** Avec trois tranches, un soldat à genou derrière le muret serait aussi exposé que debout : un tiers, soit 25 % de chance en tir visé à Tir 3, contre 13 % avec six tranches. La part réelle de son corps au-dessus du muret n'est pourtant que de 17 %, contre 44 % debout. Six tranches suivent la géométrie, comme le propriétaire l'a voulu pour la vue (C3 : « La visibilité effective doit découler de la géométrie »). Derrière la caisse de 1 300 mm, les deux grilles s'accordent : debout, un tiers ; à genou, rien.
- **Hauteur de l'œil du tireur.** Dans la même coupe, vers une cible debout à 4, 8 ou 12 cases, un tireur couché collé au muret n'a de ligne dégagée vers aucun point ; à genou, vers trois points sur six à 4 et 8 cases, quatre à 12. Un tireur couché éloigné n'atteint qu'un sixième (à 4 cases) ou un tiers (à 8 ou 12 cases) d'une cible debout derrière ce muret. Plus l'œil du tireur est bas, moins la cible est exposée. Il s'agit de lignes dégagées, non de perception : à 12 cases, la plupart des points sont au-delà des 18 m de la vue.

## 3. Munitions limitées et rechargement dès T1 (étude demandée au §5)

**Intérêt.**
- **Les munitions pèsent surtout dans les duels à couvert.** Contre un soldat à genou derrière le muret, qui n'offre qu'un sixième de son corps (§2.2), il faut en moyenne 23 tirs visés ou 30 tirs instantanés à Tir 3 pour l'abattre (chances et létalité au §5.2) : les trois quarts, ou la totalité, de la dotation de 30 cartouches. Le duel statique s'épuise ; les munitions poussent à manœuvrer, ce que T2 rend possible des deux côtés.
- **Elles donnent sa place au tir visé.** Le tir instantané rapporte plus de coups au but par TU, le tir visé plus par cartouche :

  | Mode | Chance (Tir 3, à découvert) | Coût | Coups au but par TU | Coups au but par cartouche |
  |---|---|---|---|---|
  | instantané | 60 % | 15 TU | 0,040 | 0,60 |
  | visé | 75 % | 24 TU | 0,031 | 0,75 |

  Sans limite de munitions, le tir visé ne servirait qu'à employer un reliquat de TU qu'un tir instantané de plus ne couvre pas, ou au-delà de 35 points de perte de précision due à la distance (plus de 21 cases à Tir 3 ; 25 points, soit plus de 18 cases, à Tir 2), où il devient meilleur par TU. Avec la limite, il devient le choix économe.
- **Deux leviers distincts.** La capacité du chargeur règle la fréquence des rechargements ; le total des cartouches, l'endurance au combat. Avec un chargeur de 20 et le seul tir visé (proposition), la limite ne jouerait presque pas : au plus deux tirs visés par tour, donc un rechargement en dix tours. D'où, à l'essai, un chargeur de 10 et deux chargeurs de réserve, soit 30 cartouches : un rechargement tous les deux ou trois tours en tir instantané soutenu, tous les cinq en tir visé.
- **Une décision de plus pour le joueur.** Le rechargement coûte 12 TU, soit un tir instantané de moins dans un tour de 60 TU. Sans tir de réaction en T1 et T2, ce n'est qu'un coût en TU ; il deviendra un moment de vulnérabilité avec T4. Ramené à la cartouche (1,2 TU), il ne change pas le classement des modes : 0,037 coup au but par TU en tir instantané, 0,030 en tir visé.
- **Peu de travail pour l'IA de T1.** Une règle de plus : recharger quand l'arme est vide, ou en fin d'activation si la réserve contient un chargeur plus plein (CB7).
- **Un mécanisme provisoire de moins.** Les munitions illimitées disparaissent ; sinon, l'IA changerait de comportement en T3.

**Modèle proposé, sans inventaire.** C'est la forme de Kowlting [K], réduite à l'arme de dotation :
- l'arme porte un chargeur engagé (capacité, cartouches restantes) ; l'unité porte une réserve de chargeurs compatibles, simple liste de remplissages, sans grille et sans poids appliqué ;
- un tir consomme une cartouche, touché ou manqué ; si l'arme est vide, le tir est refusé sans coût ;
- recharger est une action distincte, au coût en TU de l'arme et sans énergie. Elle engage le chargeur le plus plein de la réserve ; le chargeur retiré y retourne s'il n'est pas vide, sinon il disparaît. Elle est refusée sans coût si l'arme est pleine, si la réserve est vide ou si les TU manquent ;
- ni ramassage, ni échange entre unités, ni récupération sur les corps : tout cela vient avec l'inventaire (T3).

**Coût et risques** [NV]. Côté moteur : un compteur, une liste et une action ; côté client : une ligne au panneau et une commande. Le modèle reste celui des chargeurs de T3, sans migration. Le risque principal est une dérive vers l'inventaire ; l'exclusion explicite ci-dessus la borne. La capacité des chargeurs se juge à l'essai.

**Reco. : oui**, avec les deux modes (CB4). L'option de la synthèse reste possible : un seul mode et des munitions illimitées, provisoires jusqu'à T3.

## 4. Décisions structurantes

| Thème du §5 de l'autorisation | Où |
|---|---|
| caractéristiques sur l'échelle de 1 à 6 ; points de vie | CB2, §5 |
| précision et distance ; exposition physique ; orientation des tireurs | CB3, §2.2 |
| modes de tir ; armes, munitions et rechargement ; coûts des actions | CB4, §3, §5 |
| dégâts et conséquences de la mort | CB5 |
| révélation d'un tireur | CB6 |
| comportement des Hostiles | CB7 |
| victoire et défaite | CB8 |
| articulation avec les réactions | §8 |
| découpage de T1 à T4 | CB1, §6 |
| règles acceptées que ces choix modifient | §4.9 |

### 4.1 CB1 — Cadre de la fiche et tranches

| Option | Contenu |
|---|---|
| **(a) Reco.** | Une fiche restreinte `MEC-0008`, « Premier affrontement », couvrant T1 (échange de tirs) et T2 (l'adversaire manœuvre ; jalon M1), un mandat d'implémentation par tranche. T3 et T4 se décident après l'essai de T2, dans la même fiche ou dans une suivante. `MEC-0001`, `MEC-0002` et `MEC-0005` restent reportées ; leurs sous-décisions ne sont reprises que par renvoi |
| (b) | Une fiche qui couvre d'emblée T1 à T4 |
| (c) | Une fiche par tranche |

**Rattaché :** L3 de `MEC-0009` [A] situe U2 et U3 par rapport à T1 et T2 : ces noms gardent leur sens. Les mécanismes provisoires sont déclarés dans la fiche avec leur fin (§6.2), puisqu'une simplification non décidée est interdite (`CLAUDE.md` §3).

### 4.2 CB2 — Caractéristiques et points de vie

| Option | Contenu |
|---|---|
| **(a) Reco.** | Des caractéristiques sur une échelle commune de 1 à 6, en valeurs entières par unité. Chaque règle convertit la caractéristique qu'elle emploie par une table configurable. T1 n'en emploie qu'une, **Tir** (nom provisoire), qui donne la précision de base (§5). Réactions viendra avec T4, Force avec la surcharge. Points de vie : un maximum par profil, une valeur courante par unité, sans lien avec les caractéristiques |
| (b) | Précision de 0 à 100 et santé en points, par profil : la reco. de la synthèse (D2) |
| (c) | Dès T1, le trio de Kowlting [K] sur 1 à 6 : Force, Dextérité et Perception. La Perception y règle la perte de précision avec la distance : `base + 5 × DEX − (9 − PER) × distance` |

- **Pourquoi (a) :**
  - cette échelle a été jouée dans Kowlting [K] ;
  - la chance affichée est celle qui est résolue (CB3) : le joueur n'a pas à lire un pourcentage dans la caractéristique, ce qui lève l'objection de la synthèse ;
  - une seule échelle servira aux caractéristiques futures, et Q4.5 [R] prévoit déjà une table de conversion de la Force par type.
- **Pas de Perception en T1 :** dans Kowlting, elle règle la perte de précision avec la distance, confiée ici à l'arme ; son nom suggérerait en outre un effet sur la vue, alors que les règles de perception ne changent pas (M9-C08 ; autorisation v1.5, §8).
- **À savoir :** ES-05 [R] additionne les Réactions à des points de pourcentage. Avec (a), il faudra convertir les Réactions quand les esquives ou les réactions seront reprises ; ce sera une décision du propriétaire à ce moment-là.

### 4.3 CB3 — Résolution du tir : précision, distance, exposition, orientation

| Option | Contenu |
|---|---|
| **(a) Reco.** | Chance = (précision de base + modificateur du mode − perte par case au-delà de la portée efficace) × exposition, arrondie une seule fois au plus proche, la moitié vers le haut, puis bornée. La chance affichée est celle qui est résolue ; une faible chance n'est pas un refus. Aucun modificateur lié à la posture, ni du tireur ni de la cible : la posture agit par la géométrie (yeux, volume) |
| (b) | (a), plus des modificateurs de posture inscrits dans les données de l'arme : stabilité d'un tireur à genou ou couché, silhouette réduite d'une cible basse. C'est classique et cela rend la posture utile à découvert, mais cela s'écarte de la géométrie seule |
| (c) | Des niveaux de couverture déclarés par obstacle (demi, pleine) à la place de l'exposition géométrique |

Règles rattachées à (a) :
- **Exposition.** C'est la part des points d'exposition de la cible reliés à l'œil du tireur par une ligne dégagée. On utilise la ligne de vue de M7-C05, avec les mêmes obstacles et le frôlement admis, sur le volume réel et dans les huit orientations. Une exposition nulle refuse le tir, sans coût.
- **Grille d'exposition, donnée d'essai.** Distincte des six points de la vue : six tranches égales le long de la plus grande dimension du volume (la hauteur debout ou à genou, la longueur couché) × trois points répartis sur la largeur, dans le plan médian qui contient ces deux dimensions. Pour le couché, ce plan est relevé à la hauteur de son œil (350 mm) : au milieu de son épaisseur (250 mm), il pourrait tirer par-dessus un obstacle de 250 à 350 mm sans être exposé. Un oracle indépendant vérifie deux exigences : derrière le muret, une cible à genou est moins exposée que debout (§2.2 : six tranches y suffisent, trois non) ; un tireur dont l'œil dépasse d'un abri expose au moins sa tête.
- **Distance.** Elle est horizontale, entre les centres des cases de référence : pour un couché, celle de la tête, que la reptation déplace. Au-delà de la portée maximale, le tir est refusé sans coût.
- **Cible.** Une unité Hostile consciente, connue du camp, même si le tireur ne la voit pas lui-même : un équipier peut la faire connaître. Au-delà des 18 m de la vue (12 cases), le tir jusqu'aux 25 cases de la portée maximale suppose donc une autre source, le plus souvent un équipier plus proche.
  - On la désigne en cliquant n'importe où sur son corps dessiné ; en mode tir, elle a la priorité (l'arbitrage M2 vaut pour la sélection).
  - Ni les Neutres ni les alliés ne sont ciblables, et il n'y a pas de tir localisé.
- **Orientation.** La cible est dans le champ du tireur si au moins un de ses points visés est dans le secteur de M7-C06 (90°, limites comprises), quelle que soit la distance. Sinon, le tireur pivote d'abord du nombre minimal de huitièmes qui l'y place, avec le coût et les contrôles de M7-C04, lus pour son camp ; un couché pivote sur sa tête. À égalité entre deux sens, le sens horaire est retenu s'il est libre sur la vue du camp, sinon l'antihoraire, comme pour le demi-tour de M7-C04. Si la rotation est refusée, le tir l'est aussi, sans coût, avec la révélation par obstruction de M7-C04. Le champ ne décide que de la rotation : l'exposition compte tous les points reliés à l'œil. Un couché qui rampe à orientation fixe garde ainsi le plus souvent sa face.
- **Résolution.** Un tirage entier de 1 à 100 ; le tir touche si le tirage ne dépasse pas la chance. Une graine par bataille, un flux unique, un ordre canonique (EN-10 [R], QO-13).
- **Unités et corps** ne bloquent pas le tir avant M1. C'est une limite déclarée : un refus fondé sur une unité cachée la trahirait (M6-C16).

### 4.4 CB4 — Armement de T1 : modes, munitions, rechargement, coûts

| Option | Contenu |
|---|---|
| **(a) Reco.** | Un fusil de dotation porté par le profil, sans inventaire. Deux modes, instantané et visé. Munitions limitées et rechargement simple (§3). Des coûts fixes en TU par arme et par mode, sans énergie, la rotation éventuelle étant payée en plus. Tout refus est sans coût |
| (b) | Un seul mode (visé) et des munitions illimitées, provisoires jusqu'à T3 : la reco. de la synthèse (D16) |
| (c) | Des munitions limitées sans rechargement : une dotation fixe de cartouches |

**Rattaché :** la rafale, le pistolet, la règle des mains [K], l'inventaire, le ramassage et l'affichage des poids viennent en T3 ; la surcharge (ARB-D, Q3.14 [R]), après M1 (D2). Restent provisoires l'arme portée par le profil et l'absence d'inventaire (§6.2).

### 4.5 CB5 — Dégâts, mort et corps

| Option | Contenu |
|---|---|
| **(a) Reco.** | Dégâts = puissance de l'arme × une intensité entière uniforme de 50 à 150 %, tirée à chaque coup au but et arrondie au plus proche, la moitié vers le haut. À 0 point de vie ou moins, l'unité meurt. Une blessure n'est qu'une perte de points de vie, sans malus. Ni inconscience, ni étourdissement, ni armure, ni blessure durable avant M1 |
| (b) | Dégâts fixes par arme [K] |
| (c) | Dès T1, inconscience à un premier seuil puis mort à un second, ou un étourdissement séparé (CO-06 [R]) |

Règles rattachées à (a) :
- **Corps.** Le tué tombe couché, la tête sur sa case, dans son orientation si le corps y tient. Sinon, il tombe dans l'orientation opposée, puis dans la première orientation libre dans le sens horaire. Seuls les obstacles fixes et le bord de la carte gênent la chute ; sans orientation libre, il garde sa posture (D15 (a)). Le corps reste traversable dans les trois modes (M9-C04) et découvrable (M7-C09).
- **Équipement.** L'arme et les chargeurs restent sur le corps, sans récupération possible avant T3.
- **Perception.** La mort s'ajoute aux moments de réévaluation de M7-C09 : un guetteur tué cesse aussitôt d'informer son camp (§4.9).
- **Issue de la bataille.** Elle est vérifiée après chaque mort (CB8).

### 4.6 CB6 — Révélation du tireur

| Option | Contenu |
|---|---|
| **(a) Reco.** | Tout tir, touché ou manqué, révèle le tireur au camp de sa cible. La révélation dure jusqu'au premier pas accepté du tireur lors d'une phase ultérieure de son camp, ou jusqu'à sa neutralisation, sauf si une autre source le maintient connu ; un nouveau tir la renouvelle. Tant qu'elle dure, le camp visé connaît l'état courant du tireur : case, posture et orientation. Ni la sélection, ni la fin d'une phase, ni le changement de tour ne l'interrompent, comme pour l'obstruction (M6-C12 (c)) |
| (b) | Jusqu'au premier ordre accepté de l'unité visée, ou d'une autre unité de son camp si elle est neutralisée : la reco. de la synthèse (D9) |
| (c) | Jusqu'au premier pas accepté du tireur, même dans la phase de son tir |
| (d) | Aucune révélation : le camp visé apprend seulement qu'une de ses unités a été prise pour cible |

- **Pourquoi (a) :**
  - le camp visé garde toute sa phase suivante pour riposter, quel que soit l'ordre de ses actions ; avec (b), le premier ordre de l'unité visée effacerait le tireur pour ses équipiers ;
  - le tireur ne peut pas s'effacer d'un pas après son tir. Avec (c), un pas suffirait : les Hostiles, sans mémoire (S12), ne riposteraient jamais à un soldat qui tire puis se déplace, alors qu'en T1, postés, ils restent révélés jusqu'à leur mort. L'avantage irait tout entier au Joueur ;
  - aucun nouveau moment de réévaluation : la fin de la révélation tient à un pas, qui en est déjà un (M7-C09). Une fin liée à la clôture d'une phase en créerait un, contraire à M7-C09, qui exclut toute réévaluation « par une [...] fin de phase » ;
  - la révélation par le tir est une nouvelle source de connaissance, ajoutée à M7-C09 (§4.9).
- **Contrepartie :** un tireur qui se déplace après son tir reste suivi par le camp visé jusqu'à son premier pas de la phase suivante de son camp. C'est à juger à l'essai (§9).

### 4.7 CB7 — Comportement des Hostiles

| Option | Contenu |
|---|---|
| **(a) Reco.** | Doctrine en deux tranches, détaillée sous ce tableau : en T1, un Hostile posté pivote si besoin, tire et recharge, sans se déplacer ; en T2, il fait au plus un déplacement, selon les règles du Joueur et en cherchant la couverture, puis il tire. Les Neutres restent inactifs |
| (b) | En T2, déplacement dans la posture courante vers la case de meilleure chance, sans recherche de couverture ni changement de posture : le « tirailleur » de Kowlting [K], qui ne cherchait pas la couverture |
| (c) | En T2, choix conjoint de la posture et de la destination, y compris une posture prise à l'arrivée avant de tirer (option (b) de D19). Plus fin, mais plus coûteux à calculer |

**T1, Hostile posté.**
- Chaque Hostile apte joue à son tour, dans l'ordre canonique. Il ne se déplace pas et ne change pas de posture.
- Cible : une unité consciente du Joueur, connue de son camp, qu'il peut viser (exposée à son œil et à portée). Il retient la meilleure chance, puis la plus proche, puis l'ordre canonique.
- Tir : il pivote si la cible est hors de son champ (CB3), puis tire, en tir visé tant que ses TU le permettent, sinon en tir instantané ; il continue tant qu'il a une cible et les TU d'un tir.
- Sans cible, il ne fait que recharger si besoin.
- Rechargement : quand l'arme est vide ; en fin d'activation, s'il lui reste les TU et que sa réserve contient un chargeur plus plein que celui engagé.

**T2, Hostile qui manœuvre.**
- Au plus un déplacement, puis les tirs comme en T1. S'il lui reste des TU, il prend ensuite la posture qui l'expose le moins aux ennemis connus de son camp, par les commandes de posture et avec leurs refus, puis recharge comme en T1 ; sans ennemi connu, il garde sa posture.
- Le déplacement suit les règles du Joueur (`MEC-0003`, `MEC-0006`, `MEC-0007`, `MEC-0009`), lues pour son camp. Il se fait dans la posture courante, ou dans une autre prise d'abord par la commande de posture, à son coût.
- Destination : une case de la zone du mode, sa case comprise, d'où un tir reste possible avec les ressources restantes. Départage : moindre exposition aux ennemis connus, puis meilleure chance, puis moindre coût, puis ordre canonique.
- Sans telle case, il reste sur place (D17) ; sans ennemi connu, il garde position et orientation (S12).

Règles rattachées à (a) :
- **Information.** L'IA ne lit que la vue de son camp (M6-I09, QO-13). L'œil d'un ennemi y est l'œil nominal de sa posture, donnée publique du gabarit (D18), puisque la vue ne donne le profil que des unités du camp.
- **Arrêt de la marche.** Elle s'arrête comme celle du Joueur : au pas où son camp découvre un nouvel ennemi (M7-C08 lue pour son camp), ou sur une unité inconnue, alors révélée par obstruction (M6-C12). Il n'y a pas de nouvelle planification (QO-16).
- **Préparation de l'IA.** L3 [A] la place lors de T2. Son contenu (cache de la géométrie de la carte, options de déplacement par posture, ouverture de la marche aux autres camps) est une reco. de l'étude, non inscrite (`MEC-0009`, section 7) : le mandat de T2 le fixera.

### 4.8 CB8 — Fin de bataille

| Option | Contenu |
|---|---|
| **(a) Reco.** | Victoire quand aucun Hostile n'est apte ; défaite quand aucun soldat n'est apte, la défaite primant ; les Neutres sont ignorés. L'issue est vérifiée après chaque mort. Dans un scénario de combat, elle remplace la suspension B-3 (§4.9). En T2, une commande d'abandon, confirmée, donne une défaite immédiate, avec un bandeau de fin |
| (b) | (a), sans abandon |
| (c) | Dès T2, des objectifs de scénario : zone, protection du civil, nombre de tours |

**Conséquence à assumer (inchangée, D10) :** annoncer la victoire révèle qu'il ne reste aucun Hostile caché ; à l'inverse, l'absence de victoire après la mort du dernier Hostile connu révèle qu'il en reste. C'est une exception à M6-C16 et à M7-C10 (§4.9).

### 4.9 Règles acceptées modifiées ou étendues

La mention « reco. acceptée » ne suffit pas pour ces modifications : chacune demande une acceptation explicite. Un mandat d'inscription les porterait au registre par annotation, le texte historique étant conservé, comme `MEC-0009` l'a fait pour M6-C09.

| Règle acceptée | Modification ou extension | Où |
|---|---|---|
| Exclusions de `MEC-0006` (section 9) et de `MEC-0007` (section 7) | Levées dans le seul périmètre de `MEC-0008` : combat, ciblage et tirs ; armement, sans inventaire ; blessures réduites à la perte de points de vie ; dégâts ; mort ; IA active des Hostiles ; issue de la bataille. Les autres exclusions demeurent, dont les réactions et l'inventaire | CB1 à CB8 |
| M7-C09, moments de réévaluation (E3) | La mort d'une unité devient un moment de réévaluation : un guetteur tué cesse aussitôt d'informer son camp | CB5 |
| M7-C09, sources de connaissance | Le tir devient une source : il révèle le tireur au camp visé, pour la durée de CB6 | CB6 |
| M6-C09, précisée par M9-C01 : l'ordre de marche vise une unité du Joueur ; avec lui, M6-C12, M6-C13 et M7-C08 | Ouverts aux Hostiles en T2, lus pour leur camp | CB7 |
| M7-C03 et M7-C04 : posture et rotation d'une unité du Joueur | Ouvertes aux Hostiles : rotation avant le tir dès T1, changement de posture en T2 | CB3, CB7 |
| M6-C03 (« la phase Hostile ou Neutre est terminée par son contrôleur provisoire, sans action ») et QO-12 ; mécanisme provisoire « Contrôleurs Hostile et Neutre sans action » (`MEC-0006`, section 10, maintenu par `MEC-0007`, section 5) | Fin pour les Hostiles dès T1 : leur contrôleur agit selon CB7 ; les Neutres restent inactifs | CB7 |
| M6-C06 et 1Q-A10.3 : suspensions A-10.3 et B-3, message unique ; mécanisme provisoire « Suspension sans reprise ni issue » (`MEC-0006`, section 10, maintenu par `MEC-0007`, section 5) | Dans un scénario de combat, l'issue de CB8 remplace la suspension B-3 ; les suspensions restent pour les autres scénarios | CB8 |
| M6-C16 et M7-C10 : non-fuite | Exception : l'issue de la bataille révèle s'il reste des Hostiles cachés | CB8 |

## 5. Données d'essai, sans valeur d'équilibrage

### 5.1 Valeurs proposées

| Donnée | Valeur d'essai | Tranche |
|---|---|---|
| Tir (1 à 6) | Joueur 3, Hostile 2 | T1 |
| Précision de base | 30 + 10 × Tir : 60 et 50, les valeurs de la proposition | T1 |
| Points de vie | 30 | T1 |
| Fusil | puissance 12, soit des dégâts de 6 à 18. Tir instantané : 15 TU, + 0. Tir visé : 24 TU, + 15. Portée efficace de 10 cases, puis − 3 par case ; portée maximale de 25 cases | T1 |
| Munitions | chargeur de 10 cartouches (20 dans la proposition) ; deux chargeurs de réserve ; rechargement en 12 TU | T1 |
| Bornes de la chance | 5 et 95 % | T1 |
| Énergie des actions de combat | 0 | T1 |
| Grille d'exposition | six tranches le long de la plus grande dimension × trois points sur la largeur, dans le plan médian, relevé à 350 mm pour le couché (CB3) | T1 |
| Pistolet, rafale, changement de main | valeurs de la proposition (§3.12) | T3 |

### 5.2 Ordres de grandeur, recalculés hors moteur

Coûts acceptés [A] : marche 4 TU, marche basse 6, reptation 8 vers l'avant et l'avant-oblique, 10 sinon ; posture 4 ou 8 ; rotation 1 par huitième. Coûts proposés : tir instantané 15, tir visé 24, rechargement 12. Pas orthogonaux sur terrain normal, sans rotation de tir.

| En 60 TU | Exemples |
|---|---|
| immobile | deux tirs visés et un rechargement (60) ; ou quatre tirs instantanés (60) |
| debout | 9 cases et un tir visé (60) ; 11 cases et un tir instantané (59) |
| à genou, marche basse | 6 cases et un tir visé (60) ; 7 cases et un tir instantané (57) |
| couché, reptation vers l'avant | 4 cases et un tir visé (56) ; 5 cases et un tir instantané (55) |
| couché derrière un abri | pas latéral, tir visé, retour : 10 + 24 + 10 = 44 |

- **Létalité.** Avec 30 points de vie et des dégâts de 6 à 18, il faut de deux à cinq coups au but : deux dans 15 % des cas, trois dans 70 %, quatre dans 15 %, cinq très rarement ; trois en moyenne.
- **Chances**, à portée efficace, en tir visé puis instantané :

  | Cible | Joueur (Tir 3) | Hostile (Tir 2) |
  |---|---|---|
  | à découvert | 75 % et 60 % | 65 % et 50 % |
  | debout derrière le muret (§2.2) | 38 % et 30 % | 33 % et 25 % |
  | à genou derrière le muret | 13 % et 10 % | 11 % et 8 % |

## 6. Découpage actualisé

### 6.1 Tranches

| Tranche | Contenu | Le joueur peut | Préalables |
|---|---|---|---|
| **T1 — Échange de tirs** | Tir et points de vie ; fusil de dotation, deux modes, chargeurs et rechargement ; ordre « Tirer », avec rotation si la cible est hors du champ, exposition et chance affichées, tirage à graine ; dégâts, mort et chute du corps ; révélation du tireur ; Hostiles postés qui ripostent et rechargent ; victoire ou défaite par élimination ; journal des tirs. Reco. technique : un scénario de combat sur la carte de la touche 0, sous une touche distincte, la touche 0 et ses tests restant inchangés | viser ; lire la chance et l'exposition ; choisir son mode selon ses TU et ses munitions ; recharger ; tirer à genou par-dessus le muret ; tirer d'un angle puis revenir à couvert (couché, avec U2) ; perdre un soldat ; gagner ou perdre | CB1 à CB8, dont la doctrine de T1 de CB7, et les modifications du §4.9 ; `MEC-0008` acceptée ; U2 coordonnée (L3 [A]) |
| **T2 — L'adversaire manœuvre** (premier affrontement complet, jalon M1) | marche des Hostiles dans leur posture ; doctrine de T2 de CB7 ; préparation de l'IA (L3 [A]) ; abandon ; bandeau de fin ; scénario étoffé | être pris de flanc ; se replier ; garder l'initiative ; abandonner | T1 ; U2 fusionnée (L3 [A]) |
| Après l'essai de T2 | **T4 — Surveillance et réactions** (§8). **T3 — Armement étendu** : pistolet, règle des mains [K], rafale, inventaire minimal (deux mains et une réserve, sans grille), ramassage et échange, poids affichés. Reco. : T4 avant T3 | couvrir une cour, ramper sous la menace ; choisir son arme | décisions prises après l'essai |
| Après l'essai de T2 | U3 : pas à orientation fixe, debout et à genou (L1, L3 [A]) | reculer sans se retourner | décision après l'essai |
| Après M1 | Force et surcharge (D2), armure, étourdissement, inconscience, blessures durables, tirs localisés, interception par les unités interposées [K], grenades, corps à corps, objectifs de scénario, fuite des Neutres, dernière position connue (modification de S12) | — | — |

- **Ramassage.** Il passe en T3, avec l'inventaire ; la proposition le plaçait après M1.
- **T4 avant T3 ?** Les munitions étant avancées en T1, T3 n'apporte plus que du contenu. T4 apporte un système qui donne leur pleine valeur aux postures basses de `MEC-0009`. C'est à confirmer après l'essai de T2 ; aucune décision n'est demandée maintenant.

### 6.2 Mécanismes provisoires à déclarer dans la fiche

| Mécanisme | Fin prévue |
|---|---|
| Arme portée par le profil, sans inventaire ; ni ramassage ni échange | T3 |
| Poids ni affichés ni appliqués ; pas de surcharge (ARB-D, Q3.14 [R]) | poids affichés en T3 ; surcharge après M1 (D2) |
| Deux modes seulement | T3 (rafale) |
| Unités et corps sans effet sur le tir | après M1 (interception) |
| Hostiles postés | T2 |
| Neutres inactifs et non ciblables | après M1 |
| Ni inconscience, ni étourdissement, ni armure | après M1 |

## 7. Correspondance avec D0 à D21

Seules les lignes modifiées figurent ici. Sont reprises sans changement : D1 (CB1, son cadre ; T1 s'enrichit par CB4), D4, D6 et D12 (CB3), D7 et D15 (CB5), D18 et D21 (CB7), D20 (CB8).

| Ligne de la synthèse | Devient | Reco. |
|---|---|---|
| D0 | — | sans objet : PR nº 42 fusionnée (`c032a58`) |
| D2 | CB2 | **modifiée** : échelle de 1 à 6 (Tir), points de vie à part |
| D3 | CB3 | précision de base tirée de Tir ; option (b) ajoutée |
| D5 | CB3 | précisée : cible connue du camp, pas forcément vue du tireur ; tir au-delà de la vue grâce à une autre source |
| D8 | CB4 | étendue au rechargement et aux deux modes |
| D9 | CB6, CB7 | révélation **modifiée** (premier pas du tireur dans une phase ultérieure de son camp, suivi du tireur) ; IA de T1 complétée (rotation hors du champ, mode, rechargement, conduite sans cible) |
| D10 | CB8 | précisée : issue vérifiée après chaque mort ; remplacement de B-3 et exception de non-fuite portés au §4.9 |
| D11 | §5 | **modifiée** : Tir, deux modes, chargeur de 10 au lieu de 20, deux chargeurs de réserve, rechargement dès T1 |
| D13 | CB3 | **modifiée** : six tranches au lieu de trois, donnée d'essai sous deux exigences |
| D14 | CB3 | **modifiée** : rotation seulement si la cible est hors du champ, du nombre minimal de huitièmes |
| D16 | CB4 | **modifiée** : munitions limitées et deux modes dès T1 |
| D17 | CB7 | **amendée** : marche dans la posture courante (étude, §7) ; « sans case utile » conservé |
| D19 | CB7 | **étendue** aux trois modes (étude, §7) |

## 8. Articulation ultérieure avec les réactions (T4)

- **Déjà décidé [R], sans gameplay autorisé :** ARB-E, Q5.1, Q4.13, Q4.14 et ES-05 (§1.1). OXCE réserve des TU pour un tir, sans réserve par défaut [O] (`docs/reviews/LOT-2A-MOUVEMENT-TACTIQUE.md`, §6).
- **Ce que T1 et T2 préparent.**
  - Le calcul de la chance et de l'exposition sert tel quel au tir de réaction.
  - La révélation de CB6 vaudrait aussi pour un tir de réaction : le tireur resterait révélé jusqu'à son premier pas dans une phase ultérieure de son camp.
  - Le coût d'un mode donne le montant d'une réserve.
  - La réévaluation après chaque pas (M7-C09) est le moment naturel du déclenchement.
  - Évaluer à la frontière du pas (Q5.1) évite une quatrième posture (étude, §2.1).
  - Les postures basses et la reptation y trouvent leur valeur de discrétion (étude, §5.5) ; le rechargement y devient un moment de vulnérabilité.
- **À décider après l'essai de T2 :**
  - le déclencheur : un ordre de surveillance qui réserve des TU (reco. de la proposition), ou une réaction automatique sur les TU restantes ;
  - le rôle des Réactions sur l'échelle de 1 à 6, et leur conversion pour ES-05 ;
  - le nombre de réactions par phase ;
  - les événements déclencheurs : pas, rotation, changement de posture, tir ;
  - l'ordre avec M7-C08 (reco. de la proposition : la réaction d'abord, puis la découverte).

## 9. À juger à l'essai ; points techniques des mandats

**À juger à l'essai, sans décision préalable :**
- la létalité et le rythme des munitions (capacité du chargeur) ;
- la lisibilité de l'exposition ; un indicateur de l'exposition d'un soldat aux ennemis connus, fondé sur les yeux nominaux (D18), ne trahirait rien, mais c'est un ajout d'interface ;
- le suivi d'un tireur révélé qui se déplace après son tir (CB6) ;
- les refus de rotation d'un tireur près d'un abri, désormais limités aux cibles hors du champ ;
- les disparitions sans trace (S12) quand un guetteur meurt ou qu'un corps tombe derrière un abri bas ;
- la passivité des Hostiles postés de T1, atténuée par la révélation des tireurs, corrigée par T2 ;
- la doctrine de tir des Hostiles, levier de difficulté : à découvert et à Tir 2, le tir visé d'abord (CB7) donne 1,3 coup au but par tour, quatre tirs instantanés en donneraient 2,0 ;
- à découvert, avec CB3 (a), la posture ne protège pas : seul ce qui masque protège ;
- l'abri de P4 sur la touche 0, dont l'agrandissement est reporté (arbitrage A3 du mandat v1.3) : le scénario de combat de T1 en tiendra compte, sans l'agrandir.

**Points techniques, réglés par les mandats sans décision du propriétaire** (`CLAUDE.md` §2 et §9) :
- **Exactitude.** Distance et exposition se calculent sans virgule flottante. L'arrondi unique d'une chance qui contient une racine s'obtient par un encadrement entier exact. Les coins diagonaux restent dans ℚ(√2) (M6-I04, M7-I02).
- **Hasard.** C'est le premier aléa de la simulation. Les tests imposent les tirages ; une bataille rejouée avec la même graine donne la même issue.
- **Performance.** Une évaluation de tir coûte (points × obstacles) ; l'IA de T2 la multiplie par les destinations, les postures et les ennemis. À mesurer dès T1. Le cache de la géométrie relève de la préparation de T2 (L3).
- **Non-fuite.** Chance, exposition et refus de tir ne lisent que la vue du camp. Seule exception : le refus d'une rotation, jugé sur l'état réel avec révélation (M7-C04). Le journal ne nomme un tireur ennemi que si CB6 le révèle.

## 10. Suite proposée, méthode et limites

**Suite proposée.**
1. Le propriétaire répond à CB1 à CB8 et aux modifications du §4.9.
2. Un mandat d'inscription rédige `MEC-0008` (T1 et T2) pour acceptation, avec les annotations du §4.9. Ce mandat documentaire peut avancer pendant la fin de U2.
3. Mandat T1 : simulation, client, tests d'acceptation et scénario en parallèle, une fois les contrats fixés (`CLAUDE.md` §10), avec une relecture indépendante. Les risques principaux sont le premier hasard et la géométrie de l'exposition. Côté client, T1 et U2 touchent tous deux `BattleBoard` et `BattleScene` et devront se séquencer (étude, §9).
4. Mandat T2 après la fusion de U2 (L3 [A]), préparation de l'IA comprise ; puis l'essai du propriétaire, qui décidera de l'ordre de T3 et de T4 et de U3.

**Méthode.**
- Base vérifiée après `git fetch origin main` : `origin/main` = `b4e6b103c037e950018f6a165704bf1335790cc4`, CI de ce commit réussie.
- Sources relues : la proposition, la synthèse, l'étude, `MEC-0006`, `MEC-0007` et `MEC-0009`, les sous-décisions [R] citées, le rapport de U1 (`docs/reviews/LOT-1U-U1-MARCHE-BASSE.md`) et le mandat v1.3.
- Expositions calculées en fractions exactes ; chances, létalité et budgets recalculés par script ; le tout hors du dépôt.
- Aucun fichier hors de `docs/reviews/` n'est modifié.

**Limites.**
- Aucune exécution du moteur. Les exemples d'exposition sont faits sur une coupe plane, hors moteur.
- Kowlting n'a pas été relu : ses apports viennent de la proposition. Pour OXCE, seules les analyses du dépôt sont utilisées.
- U2 n'est pas fusionnée : les mesures de sa consolidation (performance, contrôles visuels) ne sont pas reprises ici.
- Les questions Q-CBT ne sont connues que par leur mention dans LOT-1S. L'étude LOT-2L et la proposition du 5 décembre 2026 restent hors dépôt.
- Les valeurs sont des données d'essai, sans valeur d'équilibrage.

## 11. Relectures indépendantes

Deux agents distincts du rédacteur ont relu le document, en lecture seule, contre le registre, les trois documents de départ et `MEC-0009`, en refaisant les calculs d'exposition, de chance, de budget et de létalité.

- **Première relecture :** conforme avec réserves ; aucun point bloquant, un point majeur, treize mineurs, six suggestions, tous intégrés.
  - Point majeur : la révélation qui cessait au premier pas du tireur permettait de tirer puis de s'effacer d'un pas dans la même phase, et un Hostile, sans mémoire, n'aurait jamais riposté. CB6 la fait désormais durer jusqu'au premier pas du tireur dans une phase ultérieure de son camp.
  - Autres apports : la liste des règles acceptées que les recos modifient (§4.9) ; les corrections du §2.2 ; la grille d'exposition devenue donnée d'essai sous deux exigences ; la rotation limitée aux cibles hors du champ ; la conduite d'un Hostile sans cible ; le contenu de la préparation de l'IA rattaché à l'étude, non à L3 ; l'argumentaire des munitions (§3) ; le ramassage placé en T3 ; le coût de la reptation avant-oblique ; la correspondance réduite aux lignes modifiées.
- **Contre-relecture de cette intégration :** conforme avec réserves ; aucun point bloquant ni majeur, cinq mineurs et cinq suggestions, tous intégrés : exclusions levées et mécanismes provisoires ajoutés au §4.9 ; QO-12 et QO-13 distinguées ; mode d'arrondi de la chance ; grille du couché relevée à la hauteur de son œil, pour tenir la seconde exigence ; sens de la rotation de tir à égalité, inscrit dans CB3 ; champ défini comme dans M7-C06 ; formulations au conditionnel.
- **Calculs confirmés par les deux relectures :** expositions, chances, budgets et létalité (deux coups au but dans 15,0 % des cas, trois dans 69,9 %, quatre dans 14,9 %, cinq dans 0,24 %).
- **Gouvernance vérifiée :** un seul fichier ajouté, dans `docs/reviews/` ; aucun registre modifié ; aucune reprise d'OXCE ni des jeux X-COM.
