# Bastion — Premier affrontement tactique : synthèse des arbitrages (MEC-0008)

**Date :** 13 décembre 2026. **Lot :** LOT-1T, autorisation de nuit du 12 décembre 2026, 20:45:55 UTC, priorité 4 (`docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md`). **Base :** `docs/reviews/LOT-1T-PROPOSITION-INCREMENT-COMBAT.md` (12 décembre 2026), dite ci-dessous « la proposition ».

> **Synthèse, sans implémentation.** Elle n'inscrit rien dans un registre, ne crée pas la fiche `MEC-0008` et ne décide rien. Chaque « Reco. » est une recommandation de Claude Code ; la décision appartient au propriétaire. Aucune étude générale n'est refaite : les apports de Kowlting et d'OXCE sont ceux que la proposition a relevés (§2.2 et §2.3). Les valeurs chiffrées sont des données d'essai, sans valeur d'équilibrage, et rien n'est repris d'OXCE (`docs/references/OXCE-BASELINE.md`, décision D4).
>
> Marques, reprises de la proposition :
> - **[A]** : fiche acceptée ;
> - **[R]** : sous-décision validée d'une fiche reportée, décidée mais sans gameplay autorisé avant une fiche acceptée ;
> - **[K]** : expérience de Kowlting ;
> - **[O]** : comportement d'OXCE rapporté par une analyse du dépôt, sans fidélité revendiquée ;
> - **[NV]** : non vérifié.
>
> **Jalon M1** : première mission complète (`docs/reviews/LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md`, l. 102), soit un tir direct, une fin par élimination ou abandon, et une IA Hostile minimale qui s'appuie sur la vue de son camp. Selon les présentes recos, T1 et T2 l'atteignent.

## En bref

- **But :** un premier affrontement complet, jouable sur la carte de la touche 0 : on tire et l'on essuie des tirs, l'adversaire manœuvre, et la bataille se termine par une victoire ou une défaite.
- **Deux incréments jouables, arbitrés ensemble :**
  - **T1, échange de tirs** contre des Hostiles postés qui ripostent, avec une issue par élimination ;
  - **T2, l'adversaire manœuvre**, avec l'abandon.

  Si les décisions des deux tranches étaient prises en une fois (§2), les deux mandats s'enchaîneraient sans nouvelle étude. L'armement complet (T3) et la surveillance (T4) attendraient l'essai de T2 (§3) : pas de sous-système avant un affrontement.
- **Depuis la proposition**, l'ancrage du couché par la tête a été intégré et consolidé cette nuit (rapport LOT-1T, §20 et §21). Il précise D3, D4 et D5 et appelle quatre lignes nouvelles pour T1 (D12 à D15). Les relectures de cette synthèse ont fait ressortir d'autres manques :
  - les mécanismes provisoires de T1 (D16) ;
  - la marche des Hostiles (D17) ;
  - la source de l'œil ennemi pour l'IA (D18) ;
  - la posture d'un Hostile avant de marcher, puisque seule une unité debout marche (D19).

  Les autres recommandations de la proposition sont reprises ; chaque écart est déclaré (§2.4).
- **Préalable (D0) :** fusionner la PR nº 42 (`MEC-0007`) après la validation manuelle courte (rapport LOT-1T, §21.7). Le tir réutilise la perception de `MEC-0007`.
- **Réponse attendue :** pour chaque ligne du §2, « reco. acceptée », une autre option ou « à reporter ». `MEC-0008` s'écrirait ensuite à partir de ces réponses, par un mandat d'inscription.

## 1. Ce que l'ancrage du couché change pour le tir

| Fait établi | Conséquence possible pour le combat | Ligne |
|---|---|---|
| Avec les données de `MEC-0007` §6, l'œil est au centre de la case de référence dans toutes les postures. Un couché a la tête sur cette case et le centre de son volume 750 mm en arrière (M7-C02 annotée ; bloc d'ancrage de `MEC-0007` ; rapport LOT-1T, §20.1) | La proposition mesurait la distance « entre centres de cases (unités centrées au repos, 1P-Q2) ». Pour un couché, centre de case et centre du volume ne coïncident plus : il faut choisir le point de mesure | D3, D12 |
| Le volume couché, 600 × 1 800 × 500 mm, couvre deux cases, et déborde en diagonale sur les cases latérales. Ses six points visés sont ceux du volume réel (M7-C02) | Le jeu de points d'exposition de la proposition (trois niveaux × trois points, §3.7) a été pensé pour un volume debout. Couché, le corps est long et bas : la tête, le tronc et les jambes se répartissent le long du corps | D4, D13 |
| Tourné de côté derrière la caisse de la touche 0, P4 couché a les pieds hors de l'abri : H3 le voit par les deux coins des pieds, sans que le Joueur voie H3 (rapport LOT-1T, §21.2) | **Pieds** : avec l'exposition géométrique recommandée (D4), ces pieds pourraient devenir une cible partielle, selon le placement des points de D13. **Vu sans être exposé** : une cible peut être vue par les coins de son volume sans qu'aucun point d'exposition ne soit dégagé ; le tir serait alors refusé. **Révélation** : le soldat n'apprendrait son exposition qu'au premier tir, et le tireur caché serait alors révélé (D9). C'est cohérent avec C5 pour la vue ; pour le tir, ce n'est qu'une conséquence de la reco D4, puisque C5 réserve expressément les choix de combat | D4, D9, D13 ; §4 |
| Un couché se désigne à la sélection en cliquant n'importe quelle partie de son corps dessiné, jambes comprises, au-dessus de la case arrière (rapport LOT-1T, §20.4) | La cible d'un tir pourrait se désigner de même. La règle du clic M2 « ne préjuge pas des futures modalités de ciblage » et donne la priorité aux soldats du Joueur : il faut une règle pour le mode tir | D5 |
| Un couché pivote autour de sa tête : ses coins de pieds balaient un rayon de 1 677 mm, contre 335 mm côté tête (rapport LOT-1T, §20.1 et §20.11) | La rotation automatique avant un tir (proposition, §4.1) peut être refusée plus souvent pour un tireur couché près d'un abri ; c'est à juger à l'essai | D14 |
| Un corps couché s'étend jusqu'à 1 650 mm derrière le centre de sa case, et un couché « ne se pose ni ne se couche là où il chevaucherait un obstacle fixe, le bord de la carte ou une unité consciente » (puce « Gabarit couché » des dernières observations de `MEC-0007`). Un corps mort ou inconscient peut en revanche chevaucher une autre unité (M6-C01) ; M6-I05 n'interdit le chevauchement qu'entre unités conscientes | T1 crée pour la première fois des corps en cours de bataille. Il faut dire dans quelle posture tombe un tué, et ce qui arrive s'il meurt dos à un mur ou au bord de la carte ; pour un corps, seuls l'obstacle fixe et le bord de la carte peuvent gêner la chute. La posture du corps décide aussi de sa découverte : points visés à 1 800 ou à 500 mm | D15 |

## 2. Arbitrages pour le premier affrontement

D0 est un préalable. D1 à D11 suivent la numérotation de la proposition. D12 à D15 et D17 à D19 sont nouvelles ; D17 précise la doctrine de la proposition. D16, D20 et D21 reprennent des recos de la proposition en lignes propres.

### 2.1 Préalable

| # | Question | Reco. |
|---|---|---|
| D0 | Fusion de la PR nº 42 (`MEC-0007`, LOT-1T) avant le premier mandat de combat | après la validation manuelle courte (rapport LOT-1T, §21.7), sur autorisation distincte du propriétaire ; T1 part de `main` |

### 2.2 Tranche T1 : échange de tirs

| # | Question | Reco. | Appui |
|---|---|---|---|
| D1 | Cadre | Une fiche restreinte `MEC-0008`, « premier affrontement », tranches T1 et T2, un mandat par tranche ; T3 et T4 viennent après l'essai de T2, dans la même fiche ou dans une suivante. `MEC-0001`, `MEC-0002` et `MEC-0005` restent reportées ; leurs sous-décisions ne sont reprises que par renvoi | `MEC-0006`, fiche par tranches ; priorité 4 de l'autorisation (« un affrontement complet plutôt qu'une accumulation de sous-systèmes isolés ») |
| D2 | Caractéristiques | Santé (points) et précision (0 à 100), par profil. Réactions en T4 ; Force et surcharge hors M1 | [K] trois caractéristiques sur 1 à 6, dont l'échelle ne se lit pas dans une chance |
| D3 | Précision | Formule additive : précision, plus le modificateur du mode, moins une perte linéaire au-delà de la portée efficace. Le résultat est multiplié par l'exposition, arrondi **une fois** et borné ; la chance **affichée est celle qui est résolue**. Une faible chance n'est pas un refus, et il n'y a aucun bonus de posture. Distance : euclidienne en cases, mesurée selon D12 | [K] forme additive, affichée = résolue ; C5 |
| D4 | Ligne de tir et couverture | Ligne de vue de `MEC-0007`, depuis l'œil du tireur. L'exposition est la part des points d'exposition (D13) reliés à cet œil par une ligne dégagée, sur le volume réel de la cible, dans les huit orientations. Unités et corps ne bloquent pas le tir en T1 et T2, jusqu'après M1 : c'est une limite déclarée ; un refus fondé sur une unité cachée la trahirait (M6-C16) | C3, C4, C5 ; [K] interception, reportée ; [NV] tracé en voxels, non repris |
| D5 | Ciblage | Cible : une unité Hostile consciente, connue du camp, désignée en cliquant n'importe quelle partie de son corps dessiné. En mode tir, l'Hostile connu sous le pointeur a la priorité sur les soldats du Joueur (M2 vaut pour la sélection). Aucun tir localisé sur une partie du corps avant M1. Rotation automatique payante (D14). Refus sans coût si aucun point n'est exposé, au-delà de la portée maximale ou faute de TU. Neutres et alliés non ciblables en T1 ; de même en T2 | M6-I06, M7-I04 (refus sans coût) ; règle du clic M2 (mandat LOT-1S) |
| D6 | Résolution | Un tirage de 1 à 100, comparé à la chance ; un tir manqué ne fait pas de dégâts, mais coûte ses TU et peut révéler le tireur (D9). Une graine par bataille et un flux unique : c'est le premier hasard de la simulation | EN-10, QO-13 [R] ; [K] `DEC-HASARD` |
| D7 | Dégâts et neutralisation | Puissance de l'arme × intensité de 50 à 150 %, tirée une fois par coup au but. Reco. pour le tirage : un entier uniforme de 50 à 150. Reco. pour l'arrondi : au plus proche, moitié vers le haut. Santé à 0 ou moins : unité morte, corps sur place (posture : D15). Ni inconscience, ni armure, ni blessure durable avant M1. La mort d'une unité s'ajoute aux moments de réévaluation de la perception : c'est une modification de la liste de M7-C09, à accepter | par analogie avec CO-08 et CO-09 [R], qui portent sur les collisions : CO-08 fixe la plage de 50 à 150 % et laisse ouverte la nature du tirage ; CO-09 arrondit au plus proche, moitié vers le haut, avant le tirage, prévoit un second arrondi après lui et laisse ouvert le détail des deux (A26). [K] une létalité trop faible rend la mort rare (§48) |
| D8 | TU et énergie | Coûts fixes en TU par arme et par mode, sans énergie ; refus sans coût | M7-C03, M7-C04 ; [K] tout refus ne consomme rien |
| D9 | IA de T1 et tireur caché | Hostile posté : il pivote et tire, sans se déplacer. Cible : une unité du Joueur consciente, connue de son camp ; meilleure chance, puis distance, puis ordre canonique ; vue de son camp seulement. Un tir révèle le tireur au camp visé jusqu'au premier ordre accepté de l'unité visée ; si celle-ci est neutralisée, jusqu'au premier ordre accepté d'une autre unité de ce camp. Neutres inactifs | QO-12, QO-13, QO-16 [R] ; perception de tous les camps (MEC-0007, A4) ; [K] adversaire d'abord immobile, omniscience non transposée |
| D10 | Fin de bataille | Victoire quand aucun Hostile n'est apte ; défaite quand aucun soldat n'est apte, la défaite primant ; Neutres ignorés ; l'issue remplace la suspension B-3 dans les scénarios de combat. **Conséquence à accepter** : annoncer la victoire révèle qu'il ne reste aucun Hostile caché ; à l'inverse, l'absence de victoire après la mort du dernier Hostile connu révèle qu'il en reste. C'est une exception à assumer à M6-C16 et M7-C10 | [K] défaite prioritaire (§54) ; Q-CBT-8 |
| D11 | Données | Tableau du §3.12 de la proposition comme valeurs d'essai, configurables, sans valeur d'équilibrage | G3 |
| D12 | Point de mesure de la distance de tir | (a) **Reco.** : distance horizontale entre les centres des cases de référence du tireur et de la cible, en cases. C'est la case de l'œil du tireur, et la case de la tête pour une cible couchée ; une cible qui se couche ne change pas de distance. (b) De l'œil du tireur au centre du volume de la cible, en trois dimensions : pour un couché, le point de mesure se rapproche ou s'éloigne de 750 mm selon son orientation. (c) De l'œil au point exposé le plus proche, en trois dimensions : plus juste, mais variable. La portée de la vue est, elle, mesurée en trois dimensions (M7-C06) | proposition, §3.6 (« entre centres de cases ») |
| D13 | Jeu de points d'exposition | (a) **Reco.** : neuf points par volume, dans le repère du corps, soit trois tranches selon sa plus grande dimension × trois points répartis sur la largeur. Debout ou agenouillé, les tranches se répartissent sur la hauteur ; couché, le long du corps (tête, tronc, jambes) : une seule tranche découverte compte pour un tiers. Ce jeu est distinct des six points de la vue, qui restent inchangés ; il est vérifié contre un oracle indépendant, exact en diagonale. (b) Un maillage plus fin, de 3 × 3 × 3 points, plus coûteux pour l'IA de T2. (c) Des points pondérés par partie du corps, à réserver aux tirs localisés après M1 | proposition, §3.7 et §6 (exemple du muret) |
| D14 | Rotation d'un tireur | (a) **Reco.** : même règle que la rotation volontaire (M7-C04), payée avant le tir. Un couché pivote sur sa tête, avec un volume balayé exact ; si la rotation est refusée, le tir l'est aussi, sans coût. Pour un Hostile, le sens d'un demi-tour se choisit sur la vue de son camp (M6-I09). (b) Un couché ne tire que sur les cibles de son champ, sans rotation automatique | M7-C04 ; rapport LOT-1T, §20.11 |
| D15 | Posture du corps d'un tué | (a) **Reco.** : il tombe couché, la tête sur sa case, dans son orientation si elle est libre ; sinon dans l'orientation opposée si elle est libre ; sinon dans la première orientation libre en tournant dans le sens horaire depuis la sienne. Une orientation est libre si le corps n'y chevauche ni un obstacle fixe ni le bord de la carte. Les autres unités ne gênent pas la chute, puisqu'un corps peut chevaucher une autre unité (M6-C01, M6-I05). S'il n'existe aucune orientation libre, il garde sa posture. (b) Il garde la posture qu'il avait au moment de sa mort. (c) Il tombe couché dans son orientation si son corps y tient ; sinon il garde sa posture, sans chercher d'autre orientation | puce « Gabarit couché » de `MEC-0007` ; M6-C01, M6-I05 ; corps découvrables (M7-C09) |
| D16 | Mécanismes provisoires de T1 et T2 | **Reco.** : arme de dotation portée par le profil, sans inventaire ; un seul mode de tir (« tir visé ») ; munitions illimitées. Ce seraient des mécanismes provisoires, déclarés comme tels dans la fiche avec leur fin (T3), comme au §10 de `MEC-0006` ; une simplification temporaire non décidée est interdite (`CLAUDE.md` §3) | proposition, §3.2, §3.4, §3.5 et §4 |

### 2.3 Tranche T2 : l'adversaire manœuvre, abandon et Neutres

Ces lignes forment le premier affrontement complet.

| # | Question | Reco. | Appui |
|---|---|---|---|
| D17 | Doctrine et marche des Hostiles | **(a) Reco. : activation par unité.** Chaque Hostile apte joue à son tour, dans l'ordre canonique, pendant la phase Hostile.<br>- **Déplacement :** au plus un, vers une case de sa zone atteignable, sa case actuelle comprise, d'où un tir est possible avec les TU restantes. Départage : tir possible, puis moindre exposition aux ennemis connus du camp (D18), puis meilleure chance, puis moindre coût, puis ordre canonique. Puis il tire.<br>- **Sans case utile :** il reste immobile ; sans ennemi connu, il garde position et orientation (S12).<br>- **Règles de marche :** celles du Joueur, lues pour son camp (M6-C09, M6-C12, M7-C08, M6-I09). Seul un Hostile debout marche ; D19 dit quand il se lève. Sa marche s'arrête au pas où son camp voit un nouvel ennemi ; un pas refusé par une unité qu'il ne connaît pas l'arrête, et cette unité lui est révélée par obstruction.<br>**Autres options :** (b) tous les Hostiles se déplacent, puis tous tirent ; (c) déplacements et tirs alternés (proposition, §4) | [K] « s'il peut deja tirer depuis sa case, il reste immobile et tire » ; un seul déplacement en début de phase, puis les tirs ; « sans destination utile accessible ce tour, il reste immobile » (§51). La recherche de couverture s'en écarte : Kowlting n'en avait pas |
| D18 | Œil des ennemis dans les calculs de l'IA | (a) **Reco.** : un œil nominal par posture, donnée publique du gabarit humain : celui du profil de T1 et T2, au centre de la case, à 1 650, 1 050 ou 350 mm. La vue d'un camp ne donne la position d'observation et le profil que pour les unités de ce camp. (b) L'œil réel des ennemis : l'IA lirait l'état caché, ce que M6-I09 interdit. (c) Pas de couverture dans la doctrine : le départage « moindre exposition » de D17 et le choix de posture après les tirs de D19 (a) disparaissent | M6-I09 ; annotation de M7-C06 ; `KnownUnit` porte le volume de toute unité connue, mais le profil des seules unités du camp observateur (`src/Bastion.Simulation/Battle/SideView.cs`, l. 50) |
| D19 | Postures de l'IA, avant et après ses actions | (a) **Reco. nouvelle** ; la proposition posait la question sans recommander.<br>- **Avant de marcher :** seule une unité debout marche, sans redressement automatique (B-8, M6-C09). Un Hostile qui n'est pas debout évalue donc sa case dans sa posture, sans coût, et chaque case de sa zone atteignable, sa case comprise, debout, avec les TU et l'énergie qui lui resteraient après s'être levé par la commande de posture, à son coût de profil. Le départage de D17 choisit entre toutes ; si la case retenue a été évaluée debout, il se lève, puis marche.<br>- **Après ses tirs :** s'il lui reste des TU, il prend la posture qui réduit le plus son exposition aux ennemis connus de son camp (D18). Il passe par les commandes de posture, avec leurs refus : se coucher exige notamment l'arrière libre. Sans ennemi connu, il garde sa posture.<br>**Autres options :** (b) posture et destination évaluées ensemble, y compris une posture prise à l'arrivée avant de tirer : plus fin, plus coûteux pour l'IA ; (c) l'IA ne change jamais de posture en T2 : un Hostile qui n'est pas debout reste sur sa case | M7-C03 ; B-8, M6-C09 ; ancrage du couché |
| D20 | Abandon | Commande « abandonner », confirmée ; défaite immédiate, bandeau de fin | Q-CBT-8 ; proposition, §3.11 |
| D21 | Neutres | Inactifs en T1 et T2 | proposition, §3.10 |

### 2.4 Écarts déclarés à la proposition

| Ligne | Écart |
|---|---|
| D1 | restreinte aux tranches T1 et T2 ; la proposition couvrait d'emblée T1 à T4 |
| D3 | distance mesurée selon D12 ; la proposition la prenait « entre centres de cases » |
| D4 | pour un couché, points d'exposition répartis le long du corps (D13) ; la proposition les répartissait « sur la hauteur ». Limite des unités interposées étendue à T2, jusqu'après M1 |
| D5 | cible consciente ; désignation par n'importe quelle partie du corps, priorité de l'Hostile en mode tir, aucun tir localisé ; « de même en T2 » ajouté |
| D6 | « un tir manqué est sans effet » devient « ne fait pas de dégâts » |
| D7 | tirage entier et arrondi des dégâts, recos nouvelles par analogie avec CO-08 et CO-09 ; posture du corps renvoyée à D15 ; mort ajoutée à M7-C09 (la proposition, §4.1, le présentait comme un point de contact) |
| D9 | cible : une unité du Joueur consciente ; fin de la révélation quand l'unité visée est neutralisée |
| D10 | conséquence de non-fuite formulée dans les deux sens ; « c'est assumé » devient « à assumer », la décision revenant au propriétaire |
| D12 à D15, D17 à D19 | lignes nouvelles, avec des recos nouvelles. D17 précise la doctrine de la proposition (§3.10, option c) : activation par unité plutôt qu'« en début de phase », et règles de marche des Hostiles. D19 répond à une question que la proposition posait sans recommander (§4) |
| D16 | la proposition ne déclarait provisoires que les munitions illimitées (§3.4) ; la déclaration s'étend à l'arme de dotation et au mode unique |
| D20 | abandon « confirmé » : la confirmation est ajoutée |
| §3 | fuite des Neutres reportée après l'essai ; la proposition la posait comme option de T2 (§4, « Neutres inactifs ou en fuite ») et recommandait l'inactivité (§3.10) |

## 3. Ce qui attend l'essai du premier affrontement

Décisions reportées par recommandation ; aucune n'est nécessaire pour jouer T1 et T2.
- **T3, armement** :
  - catalogue d'armes, règle des mains [K], latéralité ;
  - modes instantané, visé et rafale ;
  - chargeurs [K] et rechargement ;
  - inventaire minimal sans grille, poids affichés ;
  - surcharge (ARB-D, Q3.14) : reco. de la proposition, afficher la charge sans l'appliquer avant des essais.
- **T4, surveillance** :
  - réserve de TU [O] ;
  - tir de réaction qui interrompt la marche même s'il manque (ARB-E, Q5.1 [R] ; [O]) ;
  - caractéristique Réactions (ES-05 [R]), événements déclencheurs, ordre avec M7-C08.
- **Plus tard** :
  - armure par zone et direction (CO-05 [R]), étourdissement (CO-06 [R] ; [O]), blessures durables ;
  - tirs localisés, interception par les unités interposées [K] ;
  - grenades, frappe, ramassage ;
  - objectifs de scénario, fuite des Neutres, dernière position connue (modification de S12).

## 4. À juger à l'essai, sans décision préalable

- **Létalité** : les valeurs d'essai visent deux à cinq coups au but pour neutraliser un fantassin ; Kowlting a montré qu'une létalité faible rend la mort rare [K].
- **Pieds exposés et cible vue sans être exposée** : un couché tourné de côté derrière un abri bas, avec les points de D13, peut être exposé partiellement ou ne pas l'être du tout, alors qu'il est vu. Le soldat ne l'apprend qu'au premier tir. Un indicateur de l'exposition d'un soldat aux ennemis connus de son camp s'appuierait sur l'œil nominal de D18. Il ne trahirait donc rien ; ce serait un ajout d'interface, à décider après l'essai.
- **Tireur couché près d'un abri** : fréquence des refus de rotation (D14).
- **Disparitions sans trace** (S12) quand un guetteur meurt ou se détourne, avec un champ de 90° ; passivité apparente des Hostiles postés de T1, corrigée par T2.
- **Corps qui disparaissent** : avec D15 (a), un Hostile tué qui tombe couché derrière un abri bas peut sortir aussitôt de la vue du Joueur, sans trace (S12).

## 5. Points techniques, réglés dans les mandats

Ce sont des choix d'implémentation, sans effet sur les règles (`CLAUDE.md` §2 et §9).
- **Exactitude** : distance et exposition sans virgule flottante.
  - Avec D12 (a), la portée se compare sur les carrés, en entiers. Avec (b) ou (c), ces carrés sont dans ℚ(√2) pour une cible en diagonale ; le calcul reste exact.
  - L'arrondi unique de la chance, qui contient une racine, s'obtient par encadrement entier exact.
  - Les coins diagonaux restent dans ℚ(√2) (M6-I04, M7-I02).
- **Hasard** (D6) : les tests imposent les tirages [K], et une bataille rejouée avec la même graine donne la même issue.
- **Performance** : une évaluation de tir coûte (points × obstacles), et l'IA de T2 la multiplie par les destinations et les cibles. Bornes à mesurer dès T1, par des tests de performance comme ceux de `MEC-0007`.
- **Non-fuite** : chance, exposition et refus de tir ne lisent que la vue du camp. Exception : le refus d'une rotation automatique, jugé sur l'état réel avec révélation, comme M7-C04 l'admet (M7-C10). Le journal d'un tir ennemi ne nomme un tireur que si D9 le révèle ; la vue adverse reste au seul panneau de débogage.

## 6. Suite proposée

1. Le propriétaire répond aux lignes D0 à D21.
2. Un mandat d'inscription rédige `MEC-0008` (tranches T1 et T2) à partir de ces réponses, pour acceptation par le propriétaire (`CLAUDE.md` §3).
3. Mandat T1 : simulation, client, tests d'acceptation et scénario en parallèle (`CLAUDE.md` §10), avec relecture indépendante. Il donne un échange de tirs jouable.
4. Mandat T2 : le premier affrontement complet, puis l'essai du propriétaire ; T3 et T4 se décideront d'après cet essai.

**Limites de cette synthèse :**
- Aucune exécution ni aucun test.
- Les conséquences de l'ancrage sont tirées des constats du rapport LOT-1T (§20 et §21) et du registre.
- Les apports de Kowlting et d'OXCE viennent de la proposition. Seule exception : une lecture ciblée de la chronique de Kowlting, §51, pour citer D17.
- Les questions Q-CBT ne sont connues que par leur mention dans `LOT-1S`. Les études LOT-2L et la proposition du 5 décembre 2026 restent hors dépôt.
- Relecture indépendante : « conforme avec réserves », constats intégrés (rapport LOT-1T, §22).
