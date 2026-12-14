# Registre des mécaniques de gameplay

Registre protégé (spécification v0.2, §3.1). Une fiche n'autorise un changement de comportement qu'avec une **décision du propriétaire « acceptée »**, explicite, datée et prouvée. Claude Code n'y écrit qu'avec cet accord.

**Quatre fiches sont enregistrées. `MEC-0001` et `MEC-0002`, proposées et incomplètes, sont sans décision globale « acceptée » et n'autorisent aucune implémentation. `MEC-0003` et `MEC-0004` sont acceptées, chacune pour un périmètre restreint : le premier incrément de la marche pour `MEC-0003`, la gestion élémentaire des tours d'une seule unité pour `MEC-0004`. Seuls ces périmètres peuvent être implémentés.** *(Annotation ajoutée le 1er décembre 2026 par le LOT-1P : texte historique conservé, antérieur à l'inscription de `MEC-0005` et de `MEC-0006`. Six fiches sont enregistrées. `MEC-0005`, proposée, est sans décision globale « acceptée » et n'autorise aucune implémentation. `MEC-0006` est acceptée pour un périmètre restreint : le premier incrément de la bataille multi-unités, en trois tranches I1 à I3, chacune sous mandat distinct du propriétaire. Seuls les périmètres de `MEC-0003`, `MEC-0004` et `MEC-0006` peuvent être implémentés.)* *(Annotation ajoutée le 11 décembre 2026 par le LOT-1T : texte et annotation antérieurs conservés. Sept fiches sont enregistrées. `MEC-0007`, observation tactique, est acceptée pour un périmètre restreint (mandat LOT-1T du propriétaire) ; elle remplace les mécanismes provisoires de `MEC-0006` listés à sa section 5. Seuls les périmètres de `MEC-0003`, `MEC-0004`, `MEC-0006` et `MEC-0007` peuvent être implémentés.)* *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Huit fiches sont enregistrées. `MEC-0009`, locomotion tactique dans les différentes postures, est acceptée pour un périmètre restreint, les tranches U1 et U2 (mandat LOT-1U v1.1 du propriétaire) ; elle n'autorise aucune implémentation sans mandat distinct par tranche, et `MEC-0008`, réservée au futur combat, n'est pas créée. Le périmètre de `MEC-0009` s'ajoute à ceux de `MEC-0003`, `MEC-0004`, `MEC-0006` et `MEC-0007`.)*

## Règles

- **Classe** (nature de la mécanique) et **état d'implémentation** (avancement) sont deux champs distincts : ne pas les confondre.
- `MODIFICATION-PROPOSEE` ou `A-VERIFIER` : n'autorise **aucun** changement de comportement.
- `MODIFICATION-VALIDEE` : n'autorise **que** le périmètre décrit et approuvé.
- Une idée évoquée dans une conversation n'est pas une décision validée.

| Classe | Signification |
|---|---|
| `OXCE-REFERENCE` | Comportement de référence d'OXCE à reproduire |
| `MODIFICATION-PROPOSEE` | Modification soumise au propriétaire, non validée |
| `MODIFICATION-VALIDEE` | Modification approuvée par le propriétaire, dans le périmètre décrit |
| `A-VERIFIER` | Comportement de référence non encore établi |

| État d'implémentation |
|---|
| non commencé · en cours · testé · intégré |

## Gabarit d'une fiche

```markdown
### MEC-NNNN — <titre court>

| Champ | Valeur |
|---|---|
| Système | |
| Description | |
| Classe | OXCE-REFERENCE / MODIFICATION-PROPOSEE / MODIFICATION-VALIDEE / A-VERIFIER |
| Fonctionnement de référence et preuves | commit OXCE, fichiers, documentation, reproduction expérimentale |
| Changement demandé | contenu, raisons, impacts prévus |
| Décision du propriétaire | acceptée / refusée / reportée — preuve de validation explicite — date |
| Périmètre autorisé | |
| Éléments exclus | |
| Tests de référence | |
| Tests de modification | |
| État d'implémentation | non commencé / en cours / testé / intégré |
```

L'identifiant `MEC-NNNN` est permanent : il n'est jamais réattribué.

## Mécaniques

### MEC-0001 — Déplacement élémentaire à pied

**Fiche de conception incomplète. Des sous-décisions sont acceptées (S1 à S12, Z1, N1 à N14, N12 et N13 étant fusionnées dans N14, puis ARB-A à ARB-E et G1 à G4 le 17 novembre 2026, puis Q1 à Q5, B3, M-04, M-05 et R-5 à R-8 les 19 et 20 novembre 2026), mais la mécanique n'est pas acceptée dans son ensemble et aucun gameplay n'est autorisé. Les sauts, les chutes, les collisions, les esquives et les repoussements relèvent de `MEC-0002`.**

| Champ | Valeur |
|---|---|
| Système | Combat tactique : déplacement d'une unité à pied. |
| Description | Une unité se déplace de case en case vers une destination choisie, en payant des unités de temps (TU). Règles partielles ci-dessous. |
| Classe | `MODIFICATION-PROPOSEE`, tant que la mécanique globale n'est pas acceptée. |
| Fonctionnement de référence et preuves | OXCE 8.7.1, `MeridianOXC/OpenXcom`, commit `441cae1b071d249d40a223858cb6bd07fd5d791b` : **lecture du code, sans exécution d'OXCE** (`docs/reviews/LOT-2A-MOUVEMENT-TACTIQUE.md`). Proposition : `docs/reviews/LOT-2B-PROPOSITION-MEC-0001.md`. Inscription : `docs/reviews/LOT-2C-INSCRIPTION-MEC-0001.md`. Actualisation : `docs/reviews/LOT-2D-ACTUALISATION-MEC-0001.md`. Inscription des sous-décisions du 17 novembre 2026 : `docs/reviews/MEC-0001-INSCRIPTION-ARB-G-2026-11-17.md`. Surcharge, même commit, lecture du code : `src/Savegame/BattleUnit.cpp:2709-2726` et `:4852-4861`, `src/Battlescape/UnitWalkBState.cpp:295-323`. Sous-décisions des 19 et 20 novembre 2026 : dossier `docs/reviews/MEC-0001-Q1-Q5-B3/` (notice `README.md`). |
| Changement demandé | Fixer le déplacement élémentaire de Bastion à partir des sous-décisions S1 à S12, Z1, N1 à N14, ARB-A à ARB-E, G1 à G4, Q1 à Q5, B3, M-04, M-05 et R-5 à R-8 ci-dessous. Raisons et impacts : voir `docs/reviews/LOT-2B-PROPOSITION-MEC-0001.md` §2 et §3. Les points encore ouverts sont listés plus bas. |
| Décision du propriétaire | reportée — arbitrages complémentaires requis. Sous-décisions de conception acceptées le 8 novembre 2026 : S1 à S12 (LOT-2C), puis Z1 et N1 à N14 (LOT-2D ; N12 et N13 fusionnées dans N14). Preuve : transcriptions des messages du propriétaire du 8 novembre 2026 portées par les mandats `docs/mandates/BASTION-MANDAT-LOT-2C-v1.0.md` (commit `d8c5335c4e19c374726f06430c31f7db77cbcc77`) et `docs/mandates/BASTION-MANDAT-LOT-2D-v1.0.md` (commit `d71fbcc98d1e073ce09a436624f59339b7835c0b`), branche `orchestration/mandats`, confirmées par les autorisations d'exécution de ces lots données par le propriétaire le 8 novembre 2026. Sous-décisions de conception acceptées explicitement par le propriétaire, en conversation, le 17 novembre 2026 : ARB-A à ARB-E et G1 à G4 ; preuve et provenance : bloc « Sous-décisions de conception acceptées le 17 novembre 2026 » ci-dessous. Sous-décisions de conception validées par le propriétaire les 19 et 20 novembre 2026 : Q1 à Q5 et B3, puis les arbitrages M-04, M-05 et R-5 à R-8 ; preuve et provenance : bloc « Sous-décisions de conception acceptées les 19 et 20 novembre 2026 » ci-dessous. |
| Périmètre autorisé | **Aucun changement de gameplay.** La fiche documente des arbitrages ; elle n'autorise aucune implémentation. |
| Éléments exclus | Tous les points listés sous « Encore ouvert », et tout ce que S1 à S12, Z1, N1 à N14, ARB-A à ARB-E, G1 à G4, Q1 à Q5, B3, M-04, M-05 et R-5 à R-8 ne couvrent pas ; les formulations proposées et non validées PNV-1 à PNV-9 du dossier `docs/reviews/MEC-0001-Q1-Q5-B3/` ; les sauts, chutes, collisions, esquives et repoussements, traités par `MEC-0002`. |
| Tests de référence | Critères futurs seulement (`docs/reviews/LOT-2B-PROPOSITION-MEC-0001.md` §4, à adapter). Aucun test écrit ni exécuté ; aucune fidélité à OXCE démontrée. |
| Tests de modification | Critères futurs seulement, un par écart retenu. Aucun test écrit ni exécuté. |
| État d'implémentation | non commencé |

#### Sous-décisions de conception acceptées le 8 novembre 2026 (LOT-2C)

Elles n'autorisent, seules, aucun gameplay. Chaque sous-décision S*n* transcrit la déclaration A.*n* du mandat LOT-2C ; ces numéros sont distincts des scénarios S1 à S7 du LOT-2A.

- **S1** — Huit directions, diagonales incluses.
- **S2** — Coût d'un pas en diagonale : coût de la case d'arrivée × 1,5, arrondi à l'entier inférieur (comme OXCE, selon la lecture du code : LOT-2A §2 ligne 4). *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Le coût d'entrée vient du barème de chaque terrain, en TU et en énergie (Q3.1). Le facteur de terrain s'applique d'abord, avec un arrondi supérieur, puis la diagonale : TU × 1,5, arrondi inférieur, selon S2 ; énergie : facteur propre et configurable (Q3.2), de 1,5 initialement, arrondi supérieur (Q3.9, Q3.13). Le facteur des TU de S2 est inchangé (Q3.2). Aucun surcoût universel n'est lié au mur (Q3.12). Voir le bloc des 19 et 20 novembre 2026.)*
- **S3** — Diagonale interdite uniquement lorsque les deux cases orthogonales voisines sont bloquées.
- **S4** — Une unité voisine ne compte pas comme obstacle pour la règle des diagonales. *(Annotation ajoutée le 17 novembre 2026 : texte historique conservé ; restreinte postérieurement par ARB-A et G1. Une unité voisine ne compte toujours pas comme un mur pour le contrôle topologique, mais une unité consciente peut rendre physiquement impraticable le passage emprunté par la diagonale ; voir le bloc du 17 novembre 2026.)*
- **S5** — TU insuffisantes : déplacement partiel, comme dans OXCE (selon la lecture du code : LOT-2A §2 ligne 9). Décision initiale, conservée comme historique : **supplantée par Z1 pour la sélection normale d'une destination**. Une interruption imprévue reste possible (S8, S11), selon la portée de Z1 donnée par le mandat LOT-2D. *(Annotation ajoutée au LOT-2D.)*
- **S6** — Destinations autorisées : cases actuellement visibles ou déjà explorées.
- **S7** — Le trajet reste entièrement dans des cases actuellement visibles ou déjà explorées.
- **S8** — Le trajet est calculé selon le dernier état connu du terrain ; le déplacement est interrompu lorsqu'un obstacle inconnu est rencontré. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Chaque pas est vérifié avant d'être fait ; un pas non commencé n'est pas débité, et les pas accomplis gardent leur coût (Q3.4) ; l'arrêt se fait sans recalcul ni reprise automatique (Q4.21) ; un pas dont le coût augmente mais reste payable, sur un passage admissible, est exécuté (M-05). Voir le bloc des 19 et 20 novembre 2026.)*
- **S9** — Un obstacle inconnu rencontré pendant un déplacement devient connu du joueur et met à jour sa connaissance du terrain.
- **S10** — Une case occupée par une autre unité est infranchissable, pour la traversée comme pour la destination. *(Annotation ajoutée le 17 novembre 2026 : texte historique conservé ; deux exceptions postérieures. Pour la marche ordinaire, un corps mort ou inconscient ne bloque ni la traversée ni la destination (ARB-B). Lors d'un réveil sans case voisine disponible, deux unités conscientes occupent transitoirement la même case (G2). Voir le bloc du 17 novembre 2026.)* *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : Q5.2 et Q4.15 ne créent aucune exception supplémentaire : la capacité d'une connexion ne supprime pas S10, et chaque unité consciente en position stable occupe un emplacement tactique stable distinct. Voir le bloc des 19 et 20 novembre 2026.)* *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte inchangé. Par la décision du propriétaire du 12 décembre 2026, message de 19:13:14 UTC (`MEC-0007`, en tête de fiche) : « Conservation des collisions selon les volumes physiques réels, y compris en diagonale. Aucune réservation exclusive des deux cases. » La case d'une unité couchée est sa case de référence, celle de sa tête (A1 annotée, `MEC-0003`) ; S10 reste appliquée par les volumes réels (QO-17), sans réservation de la case arrière. Avec le gabarit de 600 × 1 800 × 500 mm, en orientation cardinale, le seul volume d'un couché conscient rend sa case arrière impropre à toute autre unité consciente, comme destination et comme passage ; en diagonale, la case arrière peut accueillir une autre unité quand les volumes le permettent.)*
- **S11** — Une unité cachée rencontrée pendant un déplacement est révélée au joueur. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée par Q4.20 : la seule révélation, sans obstacle au trajet ni tir de réaction effectivement déclenché, n'interrompt pas la marche. Voir le bloc des 19 et 20 novembre 2026.)*
- **S12** — Une unité révélée redevient cachée lorsqu'elle n'est plus observable, sans indication persistante de sa position.

#### Décisions acceptées le 8 novembre 2026, après le LOT-2C (LOT-2D)

Elles n'autorisent, seules, aucun gameplay. Les références Z1 et N*n* reprennent celles du mandat LOT-2D.

Entre crochets, le rapport à OXCE, établi par lecture du code (sans exécution) ; le détail figure dans le rapport LOT-2D. « Vérifié » : comportement d'OXCE lu dans le code, concordant dans son principe avec la décision ; aucune fidélité n'est démontrée. « Écart établi » : la décision s'écarte de ce comportement lu. « À vérifier » : point seulement signalé au LOT-2A (§6), sans étude.

- **Z1** — Afficher la zone atteignable selon les TU et les informations connues ; interdire la sélection d'une destination hors de cette zone. Proposée au LOT-2C, acceptée ensuite. Z1 supplante S5 pour la sélection normale ; une interruption imprévue reste possible (S8, S11), selon la portée de Z1 donnée par le mandat LOT-2D. [Écart établi : OXCE calcule le chemin sans regarder les TU, puis déplace partiellement l'unité (LOT-2A §2 ligne 9).] *(Annotation ajoutée le 17 novembre 2026 : texte historique conservé ; G3 ajoute postérieurement l'énergie. La zone atteignable est calculée avec les TU, l'énergie et les informations connues ; une destination qui ne peut être atteinte avec les deux ressources n'est pas sélectionnable. Voir le bloc du 17 novembre 2026.)*
- **N1** — Terrain en « modèle B » : des cases et des murs séparant les cases ; huit directions maintenues (S1). [Vérifié : dans OXCE, une case a un sol, un mur ouest, un mur nord et un objet (LOT-2A §2 ligne 11).]
- **N2** — Règle permissive dans le modèle B : diagonale permise si au moins un des deux passages orthogonaux autour du coin est ouvert ; interdite si les deux sont bloqués. N2 étend aux murs du modèle B le principe permissif de S3 ; S4 inchangée. [Écart établi : OXCE refuse la diagonale dès qu'un des murs concernés bloque, sur l'un ou l'autre passage (LOT-2A §2 ligne 3 ; `src/Battlescape/Pathfinding.cpp:959-966` pour le nord-est).] *(Annotation ajoutée le 17 novembre 2026 : texte historique conservé. N2 reste le premier contrôle, topologique ; ARB-A et G1 y ajoutent postérieurement un contrôle physique : une diagonale permise par N2 est refusée si aucun passage orthogonal n'est physiquement praticable. La mention « S4 inchangée » se lit avec l'annotation de S4.)*
- **N3** — Plusieurs niveaux dès `MEC-0001`, avec des positions de principe (x, y, z). [Vérifié : positions en x, y, z dans OXCE (LOT-2A §2 ligne 1).]
- **N4** — Changements de niveau prévus dès la conception : escaliers, échelles et ascenseurs. [À vérifier.] *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée par Q2.1 à Q2.4 : escaliers, rampes, échelles et ascenseurs sont des connexions définies, et les ascenseurs des plateformes à états explicites ; voir aussi ARB-C. Voir le bloc des 19 et 20 novembre 2026.)*
- **N5** — Chutes volontaires et involontaires autorisées. [À vérifier.]
- **N6** — Dégâts de chute croissants avec la hauteur. [À vérifier.]
- **N7** — Pas de dégâts pour les petites chutes ; seuil exact à décider. [À vérifier.] Précisée par `MEC-0002`, qui fait autorité pour les sauts et les chutes : pas de dégâts de chute ordinaires jusqu'à 3 m inclus de hauteur équivalente (CH-09) ; voir aussi CH-01 (saut volontaire) et CH-03 (chute involontaire). *(Annotation ajoutée lors de l'inscription de `MEC-0002`.)*
- **N8** — Les caractéristiques individuelles et les équipements peuvent modifier les conséquences d'une chute. [À vérifier.]
- **N9** — L'armure peut protéger, mais son poids peut aussi aggraver les conséquences d'une chute. [À vérifier.]
- **N10** — Le poids de l'inventaire (armes, munitions, matériel) contribue aussi à l'effet de la charge lors d'une chute. [Effet sur les chutes : à vérifier. Vérifié : dans OXCE, le poids porté est le poids de l'armure plus celui des objets de l'inventaire (`src/Savegame/BattleUnit.cpp:4852-4861`).]
  *(Annotation ajoutée lors de l'inscription de `MEC-0002` : pour les sauts, les chutes et leurs conséquences, N5 à N10 sont précisées par `MEC-0002`, qui fait autorité ; leur texte est conservé ici comme historique.)*
- **N11** — Le poids total porté affecte aussi le déplacement normal. [Vérifié : dans OXCE, l'effet est indirect, par la réduction des TU, qui touche toutes les actions ; voir N12 à N14.]
- **N12 à N14** — Surcharge, décision finale N14 (la plus récente) :
  - principe d'OXCE, sans seuil d'immobilisation supplémentaire ;
  - l'unité est empêchée d'avancer seulement lorsque ses TU restantes ne permettent pas de payer le pas suivant : aucune immobilisation liée à la charge ; *(annotation ajoutée le 17 novembre 2026 : texte historique conservé ; G3 ajoute postérieurement un second motif de non-exécution du pas, l'énergie insuffisante : le pas n'est payable que si les TU et l'énergie suffisent. Aucune immobilisation liée à la charge n'est ajoutée. Pour l'ordre de la récupération et de la réduction due à la surcharge, voir ARB-D, bloc du 17 novembre 2026.)*
  - « encombré » peut rester un simple indicateur informatif, sans nouveau modificateur ni statut technique décidé ;
  - la Force détermine l'effet de la surcharge (N13).

  Étapes : N12 souhaitait une pénalité progressive et un état encombré immobilisant ; N13 a fait dépendre l'effet de la Force. N14 a remplacé la pénalité et l'immobilisation de N12 par le principe d'OXCE, où la Force détermine l'effet. Aucun surcoût des pas lié au poids n'est décidé. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Le facteur de surcharge est `min(1, capacité / charge)`, appliqué au total de TU récupérées et plafonnées, avec un arrondi inférieur (Q3.14) ; la conversion de la Force en capacité en kg est configurable par type, commune aux deux fiches (Q4.5). La surcharge peut aussi réduire l'énergie, selon des modalités à définir (M-04) ; l'articulation de ces modalités avec le principe d'OXCE retenu par N14 reste ouverte. Voir le bloc des 19 et 20 novembre 2026.)*

  [Vérifié : dans OXCE, à la récupération des TU, si le rapport Force / poids porté est inférieur à 1, les TU sont multipliées par ce rapport et tronquées, avant d'autres pénalités ; ce n'est pas un surcoût des pas (`src/Savegame/BattleUnit.cpp:2709-2726`). L'unité s'arrête quand le pas suivant dépasse ses TU restantes (`src/Battlescape/UnitWalkBState.cpp:295-323`).]

#### Sous-décisions de conception acceptées le 17 novembre 2026 (ARB-A à ARB-E, G1 à G4)

Elles n'autorisent, seules, aucun gameplay : `MEC-0001` reste reportée dans son ensemble. Validées explicitement par le propriétaire, en conversation, le 17 novembre 2026, elles sont inscrites par le mandat d'inscription documentaire `MEC-0001` v1.0, validé par le propriétaire le même jour, et transcrites depuis la consolidation documentaire `MEC-0001` v1.4.1 du 17 novembre 2026. Ces deux documents, transmis par le propriétaire, ne sont pas archivés dans le dépôt : consolidation, SHA-256 `b7874c48169c8c4a8af38fb5b52d56516d90114fb1dae23cd1a621694ae1b3cc` ; mandat, SHA-256 `90e049c751aa797c79cf8202439f723f1278449af0d3abe58467f07b3a5885e0`. Détail de l'inscription : `docs/reviews/MEC-0001-INSCRIPTION-ARB-G-2026-11-17.md`. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; ces deux documents ont été archivés depuis, aux mêmes empreintes, au commit `1ecc608df92be1578817c5554cba1476948874c5` : `docs/reviews/BASTION-MEC-0001-CONSOLIDATION-v1.4.1-CORRECTIFS-MINEURS.md` et `docs/mandates/BASTION-MANDAT-INSCRIPTION-DOCUMENTAIRE-MEC-0001-v1.0-VALIDE.md` ; voir `docs/reviews/MEC-0001-ARCHIVAGE-SOURCES-2026-11-17.md`.)*

Preuve de validation : transcription des échanges du 17 novembre 2026, reprise au §1.2 de la consolidation v1.4.1 ; les messages d'origine ne sont pas dans le dépôt. « parfait. je valide les deux » valide ARB-B et ARB-E ; « Je valide tout le reste », après le récapitulatif des cinq arbitrages, valide ARB-A, ARB-C et ARB-D. Pour G1 à G4, le propriétaire a répondu « B » (G1 : trajet par un passage ouvert), « B » puis « A » (G2 : repositionnement automatique, puis réveil sur place faute de case voisine libre), « B » (G3 : TU et énergie) et « A » (G4 : priorité aux TU), puis « Je valide » après le récapitulatif de G1 à G4. Le même §1.2 reprend les formulations qui précisent G2 et G4 : soumises avant ces choix, ou présentées après eux et dans le récapitulatif approuvé par « Je valide ».

Les valeurs numériques des scénarios de test de la consolidation sont fictives : aucune n'est inscrite ici. Entre crochets, le rapport à OXCE que la consolidation signale, selon les conventions du bloc précédent ; les lectures du code qui le fondent sont détaillées dans le rapport d'inscription.

- **ARB-A** — Une diagonale admise par le contrôle topologique (S4, N2) peut néanmoins être inexécutable si le volume de l'unité ne peut pas passer sans collision. Restriction postérieure explicite de S4 et N2 (voir leurs annotations), précisée par G1. Ouvert : géométrie détaillée. [Écart établi : dans OXCE, une unité voisine n'empêche pas la diagonale (LOT-2A §2 ligne 3).]
- **ARB-B** — Pendant la marche ordinaire, les corps morts ou inconscients ne bloquent ni la traversée ni la destination. Exception postérieure à la formulation historique de S10 (voir son annotation). Le simple chevauchement lié à la marche n'est pas un impact de `MEC-0002` ; le corps garde sa masse et son volume pour `MEC-0002` (RP-04, EN-08). Précisée par G2 pour le réveil. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. **Étendue** aux trois modes de locomotion (marche, marche basse, reptation) par `MEC-0009` (M9-C04), pour ses tranches U1 et U2 après mandat d'implémentation.)*
- **ARB-C** — Une porte demande une ouverture explicite : la marche ne l'ouvre pas automatiquement. Les escaliers et les échelles s'empruntent par des connexions définies ; les ascenseurs ont des états et des connexions définis. La marche ordinaire ne change pas de niveau de façon implicite ; les sauts et les chutes relèvent de `MEC-0002`. Ouvert : coûts, états et détails d'interaction. [Écart établi : dans OXCE, la marche ouvre les portes au passage (`src/Battlescape/UnitWalkBState.cpp:337-354`, emplacement signalé au LOT-2A §6 ; lecture du code, sans exécution, rapportée dans le rapport d'inscription).] *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Connexions : Q2.1 à Q2.4 ; coûts définis par connexion, sans barème universel pour l'instant ni double débit des segments (Q3.3, Q3.10) ; aucun surcoût universel lié au mur, l'ouverture d'une porte restant une action distincte (Q3.12) ; porte ordinaire : 4 TU et 0 d'énergie, valeurs initiales de test (Q4.7) ; occupation, capacité, transferts, suspension, reprise et retour (Q4.8 à Q4.12, Q4.15) ; capacité d'une plateforme (Q5.2). Restent ouverts les profils de chaque connexion, leurs coûts et les détails d'interaction. Voir le bloc des 19 et 20 novembre 2026.)*
- **ARB-D** — Après récupération, les TU disponibles valent min(solde restant + TU récupérées, TU maximales) ; la réduction due à la surcharge s'applique ensuite à ce total plafonné, et non au seul incrément récupéré. L'énergie est récupérée séparément. La surcharge ne majore pas le prix des pas. Ouvert : formule exacte du facteur, conversion de la Force en capacité en kg, arrondis, valeurs. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Formule du facteur et arrondi : Q3.14 ; conversion de la Force en capacité en kg configurable par type, valeurs ouvertes (Q4.5) ; profil initial de test de 60 TU maximales et de 60 TU récupérées par tour (Q4.6). La surcharge peut aussi réduire l'énergie, selon des modalités à définir (M-04) ; la récupération séparée de l'énergie et la clause « La surcharge ne majore pas le prix des pas » sont inchangées. Voir le bloc des 19 et 20 novembre 2026.)*
- **ARB-E** — Un tir de réaction effectivement tiré contre une unité qui marche interrompt son ordre de marche, même s'il manque, ne blesse pas ou ne met pas hors de combat. Le pas déjà effectué reste débité une seule fois, sans remboursement. Un surveillant qui pivote sans tirer n'interrompt pas la marche au titre d'ARB-E. Ouvert : conditions, ordre et coûts du système de surveillance (Overwatch), hors de cette fiche. Aucune conversion des UT de kowlting en TU de Bastion. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé ; précisée. Pendant la marche, le tir est résolu à la frontière du pas tactique engagé, une fois ce pas achevé ; l'unité atteint la destination tactique admissible du pas avant la résolution ; les événements physiques prioritaires restent immédiats (Q5.1). Pendant un transfert, le tir effectivement tiré interrompt aussi l'action (Q4.13). Les conditions, l'ordre et les coûts de la surveillance restent hors de cette fiche. Voir le bloc des 19 et 20 novembre 2026.)*
- **G1** — Le pas diagonal ne suit pas obligatoirement la droite entre les centres des cases : il passe par l'un des passages orthogonaux praticables autour du coin.
  - N2 reste le premier contrôle : au moins un des deux passages orthogonaux doit être ouvert.
  - Le volume de l'unité doit pouvoir emprunter un passage sans traverser celui d'une autre unité consciente ou d'un obstacle ; pendant la marche ordinaire, un corps mort ou inconscient reste traversable (ARB-B).
  - Une unité voisine n'interdit pas automatiquement la diagonale au titre de S4, mais peut rendre le passage physiquement impraticable.
  - Le trajet physique respecte S7 : il n'exploite pas de terrain jamais exploré.
  - Le déplacement reste un seul pas diagonal : le coût en TU de S2 est facturé une fois, et il ne devient pas deux pas orthogonaux.
  - Sans passage physiquement praticable, la diagonale est refusée.

  Ouvert : dimensions des volumes, largeur des cases, épaisseur des murs, tolérance géométrique, trajectoire et sous-segments (dont l'application de S7 et les contacts avec les murs), événements détectés pendant la traversée, coût éventuel des murs, coût en énergie du pas diagonal (G3). *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : en partie précisé. Dimensions des volumes : Q1.2, Q1.6 ; largeur des cases : Q1.1, Q1.5 ; épaisseur des murs : Q1.3, Q1.7, Q2.5 ; les valeurs de Q1.1, Q1.5, Q1.6 et Q1.7 sont de provenance non vérifiée ; coût éventuel des murs : aucun surcoût universel (Q3.12) ; énergie du pas diagonal : Q3.9, Q3.13. Restent ouverts les dimensions des autres types d'unités et les dimensions minimales, la tolérance géométrique, la trajectoire et les sous-segments, et les événements détectés pendant la traversée ; la priorité entre les deux passages n'est pas décidée (formulation non validée PNV-7). Voir le bloc des 19 et 20 novembre 2026.)*
- **G2** — Réveil d'une unité inconsciente dont la case est occupée par une autre unité :
  - si une case voisine libre et accessible existe, l'unité réveillée y est automatiquement repositionnée ; ce repositionnement n'est ni un déplacement volontaire ni un pas de marche ordinaire, et ne coûte pas de TU de marche ; aucun autre coût n'est fixé ;
  - si aucune case voisine n'est disponible, l'unité reprend conscience sur place et reste au sol ; elle ne peut pas se relever tant que sa case reste occupée. Ce chevauchement de deux unités conscientes est une exception transitoire à S10 ; la reprise de conscience n'est pas différée faute de place ;
  - ARB-B demeure : pendant la marche ordinaire, un corps inconscient reste traversable jusqu'au réveil, un corps mort reste traversable.

  Ouvert : choix entre plusieurs cases voisines libres ; sens précis d'« accessible » (terrain, niveau, visibilité, support, volumes) ; statut d'une case portant déjà un corps (compte-t-elle comme « libre » ?) ; correspondance technique de l'état « au sol » avec les postures de GE-03, sans relèvement implicite ; contacts et interactions pendant la coexistence ; événements consécutifs ; coûts des autres actions de posture. Hors de G2 : admissibilité des cases portant un corps pour les esquives (ES-08, ES-11, ES-12), les repoussements (RP-03, RP-05) et les sauts, qui relève de `MEC-0002`. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : en partie tranché par Q4.19 : le choix entre plusieurs voisines suit l'ordre N, NE, E, SE, S, SW, W, NW ; une case portant un corps inerte n'empêche pas le repositionnement ; faute de case, l'unité se réveille couchée, sans relèvement implicite ni nouvelle recherche. Les changements de posture sont des actions distinctes, à coûts configurables (Q4.18). Restent ouverts les autres critères d'accessibilité (terrain, mur ou porte entre les cases, voisine en diagonale au regard de N2 et de G1, état connu, orientation, dénivelé), les contacts pendant la coexistence, les événements consécutifs, l'ordre de réveils simultanés et les coûts de posture. Voir le bloc des 19 et 20 novembre 2026.)*
- **G3** — Chaque pas de marche ordinaire coûte des TU et de l'énergie ; il n'est réalisable que si les deux ressources suffisent pour ce pas. La zone atteignable (Z1) se calcule avec les TU disponibles, l'énergie disponible et les informations connues ; une destination qui ne peut pas être atteinte avec les deux ressources n'est pas sélectionnable. Les coûts sont propres à Bastion : ni conversion des UT de kowlting, ni reprise automatique des valeurs d'OXCE. G3 n'ajoute aucun coût d'énergie aux esquives de `MEC-0002` : ES-09 et ES-10 ne prévoient que le débit de TU ; une telle extension exigerait une décision distincte. G3 modifie la portée de Z1 et de N14 (voir leurs annotations), sans ajouter d'immobilisation liée à la surcharge. Ouvert : barèmes de terrain, coûts en énergie des diagonales et des passages, arrondis, coûts des murs, récupération et plafond d'énergie, hausse imprévue d'un coût pendant un ordre. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : en partie tranché. Barèmes de terrain : Q3.1, valeurs initiales Q3.7 et Q3.8 ; énergie des diagonales : Q3.2, Q3.9 ; passages : coûts définis par connexion (Q3.3, Q3.10) ; arrondis : Q3.13 ; murs : aucun surcoût universel (Q3.12) ; récupération et plafond d'énergie : Q3.6, valeurs à calibrer (Q3.11), profil initial de test (Q4.6) ; hausse imprévue d'un coût pendant un ordre : M-05. Restent ouverts les coûts de chaque connexion, les autres terrains, les valeurs définitives et les modalités d'un effet de la surcharge sur l'énergie (M-04). Les esquives restent sans coût d'énergie. Voir le bloc des 19 et 20 novembre 2026.)*
- **G4** — Parmi les chemins admissibles avec les ressources disponibles et les informations connues du camp (S6 à S9, et non la vérité cachée) :
  - choisir celui qui dépense le moins de TU ;
  - à égalité de TU, celui qui dépense le moins d'énergie ;
  - s'il reste une égalité, appliquer un départage déterministe, identique pour un même état et une même destination.

  Un chemin moins cher en TU mais irréalisable en énergie n'est pas admissible ; la priorité est lexicographique, sans mélange pondéré des deux ressources. Ouvert : clé exacte du départage final, algorithme de recherche. [Écart établi : OXCE retient une ligne droite à coût homogène sans la comparer à un détour ; le chemin le moins coûteux n'est donc pas garanti (inférence, LOT-2A §2 ligne 14).] *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : clé du départage final précisée par Q4.16 ; restent ouverts le sens du départage par identifiant de connexion, les cycles gratuits et l'algorithme. Voir le bloc des 19 et 20 novembre 2026.)*

#### Sous-décisions de conception acceptées les 19 et 20 novembre 2026 (Q1 à Q5, B3, M-04, M-05, R-5 à R-8)

Elles n'autorisent, seules, aucun gameplay : `MEC-0001` et `MEC-0002` restent reportées dans leur ensemble. Elles précisent les sous-décisions précédentes sans les effacer ; les règles qu'elles précisent ou modifient portent une annotation qui renvoie à ce bloc. Les valeurs chiffrées de Q1.5 à Q1.9, de Q3.7 à Q3.9, de Q4.6 et de Q4.7 sont des valeurs initiales configurables, ou des valeurs de test, et non des constantes universelles, sauf la hauteur d'étage, qui est fixe.

Provenance : dossier `docs/reviews/MEC-0001-Q1-Q5-B3/`, dont la notice (`README.md`) décrit les pièces et leurs réserves. Les formulations ci-dessous suivent la consolidation v0.4.3 avec erratum (`revue-v03/BASTION-MEC-0001-CONSOLIDATION-Q1-Q5-B3-v0.4.3-erratum-AR01-AR02-EXPURGE-D4.md`, §2 bis à §8 et §12) et les pièces qu'elle cite, toutes dans le sous-dossier `revue-v03/` sauf la v0.2. Les pièces `PIECES-*` et `PIECE-*` citées ci-dessous sont des transcriptions de messages du propriétaire reçus dans la session de travail : leur identité avec la conversation de conception d'origine n'est pas vérifiée. La v0.2 est un fichier joint par le propriétaire, reconstruction documentaire de l'orchestrateur ; la v0.4.3 est rédigée par Claude Code. Aucune pièce n'est authentifiée de façon indépendante. Entre crochets, le niveau de preuve :
- [TR] : proposition, options et validation transmises ensemble par le propriétaire le 19 novembre 2026 (Q1.5 à Q3.14 : `PIECES-Q1-Q3-TRANSMISES.md`, message 1). [TR-M] : le même contenu, transmis en deux messages (Q1.1 à Q1.4 : options A et validation d'origine citée, même pièce, message 2, le 19 novembre 2026 ; options B, `PIECE-Q1.1-Q1.4-OPTIONS-B.md`, le 20 novembre 2026). La présence des options B dans la conversation d'origine, et l'existence de deux options seulement, reposent sur la déclaration du propriétaire. Selon une déclaration du propriétaire, qui n'en constitue pas la preuve, les validations d'origine de Q1 à Q3 ont eu lieu le 19 novembre 2026, vers 14 h 26 à 14 h 47 UTC (`PIECES-Q4-Q5-B3-DECLARATIONS.md`, message A) ;
- [CIT] : validation citée, avec son identifiant et son option, au §12 de la consolidation v0.2 du 19 novembre 2026 (`pieces-jointes/4f625a0d-BASTION-MEC-0001-CONSOLIDATION-Q1-Q4-REVUE.md`). La formulation de la décision est un **résumé** de l'orchestrateur, que les pièces ne permettent pas de vérifier mot pour mot. C'est le cas de toutes les décisions Q4, sauf pour les valeurs de Q4.6 et de Q4.7 et le contenu de Q4.1, confirmés par ailleurs ;
- [DÉC] : déclaration du propriétaire du 19 novembre 2026, sans le texte des options (valeurs de Q4.6 et de Q4.7, Q5.1, Q5.2, B3 : `PIECES-Q4-Q5-B3-DECLARATIONS.md`) ;
- [CONF] : confirmation expresse du propriétaire du 20 novembre 2026 (hauteur d'étage ; validation du rectificatif de B3 : `PIECES-MANDATS-ET-CONFIRMATIONS.md`, message H) ;
- [VAL] : arbitrage validé expressément par le propriétaire le 20 novembre 2026, avec le texte de la décision et son statut ; les textes des options ne sont pas transmis (M-04, M-05, R-5 à R-8 : `PIECE-MANDAT-v0.4.2-ARBITRAGES.md`).

Les guillemets signalent une citation des pièces ou du registre ; dans les options citées, la mention « (recommandé) » des propositions est omise. Le reste est un résumé. Ne sont pas inscrits : les neuf formulations proposées et non validées du dossier (PNV-1 à PNV-9), les conséquences qu'il présente comme déduites, ses scénarios de vérification, qui ne sont ni des règles ni des tests exécutés, et ses comparaisons avec OXCE.

**Provenance de Q1 à Q3 et des valeurs initiales de Q1.** Le 19 novembre 2026, le propriétaire a demandé de maintenir la réserve de traçabilité de Q1 à Q3 « jusqu'à disponibilité des messages sources », puis « la réserve bloquante tant que les messages originaux ne sont pas disponibles » (`PIECES-Q4-Q5-B3-DECLARATIONS.md`, messages A et B). En transmettant ensuite Q1.1 à Q1.4, il a demandé de « Réévaluer la réserve bloquante de provenance Q1–Q3 : les 29 propositions et validations sont maintenant fournies » (partie « Mission » du même message, absente de `PIECES-Q1-Q3-TRANSMISES.md` et archivée dans `verif-v043/messages-extraction-3.md`) ; ayant pris connaissance de cette réévaluation, il a validé « la poursuite de la préparation documentaire uniquement » et demandé, pour la consolidation v0.3 : « Intègre les 29 décisions Q1–Q3 dont les propositions et validations sont désormais fournies. » (`PIECES-MANDATS-ET-CONFIRMATIONS.md`, message F). La réévaluation elle-même, rapport de Claude Code du 19 novembre 2026, n'est pas archivée (notice, §6). Aucune pièce ne déclare expressément la réserve levée. Pour les valeurs de Q1, B3-03 demande qu'elles conservent « une mention de provenance non vérifiée jusqu'à l'archivage de leur validation originale » ; le rectificatif de B3, validé (§3), maintient ce statut « jusqu'à l'obtention des messages d'origine » ; le 20 novembre 2026, après la réévaluation, le propriétaire a demandé de « Rétablir les mentions de provenance exigées par B3-03 jusqu'à l'archivage des validations » (`PIECES-MANDATS-ET-CONFIRMATIONS.md`, message H, W-02). Les transcriptions des validations sont archivées dans le dossier, mais les messages d'origine n'ont pas été obtenus : la mention « provenance non vérifiée » est conservée pour Q1.1, Q1.5, Q1.6, Q1.7 et Q1.9. Elle ne vise pas la hauteur d'étage, fixée par la confirmation [CONF] et par R-6.

**Géométrie et référentiel physique**
- **Q1.1** [TR-M] — « Largeur uniforme par carte, configurable et paire en millimètres. » Provenance non vérifiée (B3-03).
- **Q1.2** [TR-M] — « Dimensions configurables par type d'unité et posture. Le volume peut dépasser sa case ; les collisions restent obligatoires. » Q1.2 précise explicitement GE-03 de `MEC-0002` (R-8).
- **Q1.3** [TR-M] — « Épaisseur configurable par type de mur ; les murs possèdent un volume physique défini. »
- **Q1.4** [TR-M] — « Altitude configurable pour chaque niveau ; les étages pouvaient initialement être séparés par des hauteurs différentes. » Historique : « Q1.4 reste historique pour l'altitude des niveaux de référence ; seules les variations locales de support demeurent. » (R-7.)
- **Q1.5 à Q1.9** [TR] — valeurs initiales de référence, de provenance non vérifiée (B3-03), sauf Q1.8 :
  - Q1.5 : largeur de case de 1 500 mm ;
  - Q1.6 : profil d'une unité humaine standard, largeur × profondeur × hauteur en millimètres : « debout 600 × 600 × 1 800 ; agenouillé 600 × 600 × 1 200 ; couché 1 200 × 600 × 500, orienté selon le corps ». « Ce sont des volumes de collision proposés, pas des dimensions anatomiques exactes. » *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T : texte historique conservé. Pour le profil expérimental de `MEC-0007`, le propriétaire a retenu une emprise couchée de 600 mm de largeur, 1 200 mm de profondeur et 500 mm de hauteur : « La longueur du corps doit suivre l'orientation du personnage. » (convention A8 de `MEC-0003` ; `MEC-0007`, section 6 ; transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-CORRECTION-EMPRISE-COUCHEE-transcription.md`).)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : annotations antérieures conservées. Le propriétaire confirme cette emprise et l'étend à « toutes les unités humaines couchées utilisant ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes » ; d'autres dimensions restent possibles pour de futures morphologies (`MEC-0007`, section 6 ; transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-transcription.md`).)* *(Annotation ajoutée le 12 décembre 2026 par les dernières observations de validation du LOT-1T : annotations antérieures conservées. Le propriétaire retient, par la transmission de son mandat, « un gabarit humain couché de 600 × 1 800 × 500 mm » comme nouvelle proposition expérimentale, sans « raccourcir artificiellement le personnage pour le faire tenir dans sa case » (`MEC-0007`, section 6 ; transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-OBSERVATIONS-VALIDATION-transcription.md`).)* ;
  - Q1.7 : épaisseur d'un mur standard de 100 mm ;
  - Q1.8 : 3 000 mm entre les références de deux niveaux. La valeur est en vigueur ; son cadre configurable est historique (hauteur d'étage, ci-dessous) ;
  - Q1.9 : seuils de ressaut d'un humain debout : « Montée 200 mm, descente 300 mm ».

  Portée : « Ces choix fixent uniquement les valeurs initiales de référence. Les autres types d'unités, postures, murs et cartes pourront utiliser des paramètres différents. »
- **Hauteur d'étage** — 3 000 mm fixes entre les sols de référence de deux étages tactiques consécutifs, sans réglage global ni par carte. Ce n'est pas une valeur initiale ajustable. Les dénivelés locaux des supports restent possibles. Sources : Q4.1 [CIT] ; confirmation [CONF] : « La hauteur entre les sols de référence de deux étages tactiques consécutifs est fixée à 3 000 mm, non configurable par carte. Les dénivelés locaux restent possibles. » ; **R-6** [VAL] : « 3 000 mm fixes, sans réglage global ni par carte. » (« règle validée »). Chronologie conservée : GE-02, Q1.4, Q1.8, Q4.1, confirmation, R-6. R-7 (« clarification validée ») ne crée aucune autre exception à cette hauteur. Ouvert : bornes des dénivelés locaux ; rattachement d'une case à un étage.
- **Q2.5** [TR] — « Mur centré sur la frontière commune. Son épaisseur se répartit de part et d'autre ; un mur de 100 mm occupe 50 mm dans chaque case. »
- **Q2.6** [TR] — arrondi des volumes AABB orientés : « L'enveloppe calculée est agrandie au plus petit nombre pair de millimètres qui la contient intégralement. » Une enveloppe de calcul ne remplace pas, sans justification, les volumes réels qu'exige CO-01 (B3-04).
- **B3** [DÉC], et son rectificatif [CONF] — `MEC-0001` et `MEC-0002` utilisent le même référentiel physique : coordonnées spatiales, dimensions des cases, niveaux, surfaces, volumes de collision, postures et orientations. « Il ne doit pas exister de dimensions concurrentes d'une même unité selon qu'elle marche, saute ou tombe. » B3 modifie la formulation de GE-02 et précise GE-03 (voir leurs annotations). GE-04, GE-05, CO-01, les règles de dégâts et les responsabilités des deux fiches sont inchangées ; B3 n'autorise aucune nouvelle mécanique. Le rectificatif ajoute que les hauteurs en mètres de CH-08 restent compatibles par conversion (« 3 m correspondent à 3 000 mm ») et que « La contrainte Q1 des millimètres entiers ne doit pas être étendue implicitement aux grandeurs physiques intermédiaires calculées par MEC-0002. » Il ne crée aucune contrainte de validité des configurations.
- **R-5** [VAL] — « Dimensions physiques configurées en millimètres entiers ; calculs physiques non limités systématiquement aux entiers. » Statut : « règle validée ; modalités techniques restantes ouvertes ». Elle est commune aux deux fiches, dans le référentiel de B3. Les arrondis déjà validés (Q2.6, Q3.13, Q3.14) sont conservés, sans extension à d'autres calculs sans source. Ouvert : modalités de conversion ; précision numérique et arrondis des autres grandeurs calculées.
- **R-8** [VAL] — « Q1.2 précise explicitement GE-03, avec géométrie commune aux deux mécaniques. » Statut : « articulation validée ». Le même volume physique sert aux deux fiches.
- **Q4.2** [CIT] — un contact de surfaces est détectable ; le seul contact ne bloque pas la marche, à la différence d'un chevauchement intérieur, qui est interdit ; les impacts et les dégâts relèvent de `MEC-0002`.

  Ouvert : dimensions des autres types d'unités et dimensions minimales ; tolérances géométriques, dont celle des contacts (GE-05) ; inclusion des bornes des seuils de ressaut ; conventions d'arrondi géométriques autres que celle de Q2.6.

**Connexions, portes et transferts**
- **Q2.1 à Q2.4** [TR] :
  - escaliers (Q2.1) : « Connexions explicites entre positions stables. Chaque escalier relie des positions et niveaux définis ; le trajet physique doit rester praticable, sans modifier implicitement le niveau tactique. » ;
  - rampes et sols inclinés (Q2.2) : « Passages spéciaux entre supports horizontaux. Une rampe est un trajet de connexion défini ; ses extrémités sont des positions stables horizontales. Les collisions du trajet sont contrôlées. » ;
  - échelles (Q2.3) : « Action spécifique avec connexion définie. Accès réservé aux unités compatibles, points d'entrée et de sortie explicites et volume de passage contrôlé. Aucun déplacement vertical ordinaire implicite. » ;
  - ascenseurs (Q2.4) : « Plateforme à états explicites. L'ascenseur possède un niveau courant et des connexions d'accès disponibles seulement lorsque les conditions de son état le permettent. »
- **Q3.3 et Q3.10** [TR] — « Coût défini par connexion. Escaliers, rampes, échelles et ascenseurs possèdent des coûts TU/énergie configurables. Aucun double débit automatique des segments géométriques. » (Q3.3) ; « Coûts obligatoirement définis par connexion. Aucun barème universel pour l'instant ; des valeurs de test seront définies pour chaque scénario. » (Q3.10, option B ; les chiffres de l'option A, écartée, ne sont pas retenus).
- **Q3.12** [TR] — « Aucun surcoût universel lié au mur. Un mur infranchissable bloque ; un passage ouvert est traité selon les coûts du terrain ou de sa connexion. L'ouverture d'une porte est une action distincte. »
- **Q4.7** [CIT] ; valeurs [DÉC] — porte ordinaire : ouverture manuelle, par une action explicite, sans pas automatique ensuite ; coût initial de 4 TU et 0 d'énergie, « des valeurs initiales configurables de test, et non des constantes universelles » ; les portes particulières ont leurs propres règles.
- **Q4.8 à Q4.12 et Q4.15** [CIT] :
  - une connexion a une occupation physique et une capacité ; l'admission, la collision et la sortie sont vérifiées ; ses coûts en TU et en énergie lui sont propres, sans double débit des segments ; son rythme ne nécessite pas d'animation universelle ; aucun transfert ne se fait par téléportation (Q4.8) ;
  - un transfert interrompu conserve la position et l'état physique atteints, sans arrivée complétée automatiquement ; la perte de support relève de Q4.3 et de `MEC-0002` (Q4.9) ;
  - un transit interrompu mais soutenu devient un état suspendu, qui conserve la position, l'orientation et le lien avec la connexion ; la reprise est possible ; sans support, `MEC-0002` s'applique ; cet état n'est pas une station tactique ordinaire (Q4.10) ;
  - le coût intégral d'un transfert est payé à l'engagement, après vérification ; il n'est pas remboursé en cas d'interruption ; les segments d'un même transfert ne sont pas refacturés ; une action nouvelle a un coût nouveau ; le coût d'un pas de marche est inchangé (Q4.11) ;
  - la reprise du même transfert, dans le même sens, se fait sans nouveau paiement, après vérification des conditions ; le retour vers l'entrée est une nouvelle action, à son propre coût, sans remboursement de l'action initiale (Q4.12) ;
  - chaque connexion définit sa capacité ; plusieurs utilisateurs sont possibles si la capacité et les volumes le permettent, sans chevauchement intérieur interdit, avec un accès et une sortie physiquement valides (Q4.15).
- **Q5.2** [DÉC] — « Une connexion peut avoir une capacité supérieure à une unité. Cette capacité ne supprime pas les règles d'occupation de S10. » « Chaque unité consciente occupe un emplacement tactique stable distinct lorsqu'elle est en position stable. » « Aucune superposition volontaire de deux unités conscientes sur un même emplacement stable n'est autorisée. » Une plateforme à plusieurs emplacements peut accueillir plusieurs unités si la capacité et les volumes physiques le permettent ; une plateforme à un seul emplacement tactique stable ne peut pas y accueillir deux unités conscientes ; le transit reste soumis aux contrôles de Q4.8 et de Q4.15 ; l'exception transitoire de G2 est inchangée. « Q5.2 ne crée donc aucune exception supplémentaire à S10. » Q4.15 n'en constitue pas une non plus (rectification demandée par le propriétaire, addendum Q5, §B). *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte inchangé. L'emplacement tactique stable d'une unité couchée consciente est sa case de référence ; l'occupation reste jugée par les volumes réels, sans réservation exclusive de la case arrière (S10 annotée).)*

  Ouvert : profils de chaque connexion (géométrie, support pendant le transit, accès, sortie, capacité, états d'ascenseur, coûts) ; déclenchement de la reprise d'un transfert suspendu ; réveil dans une connexion ; chemin et coût d'un retour partiel ; correspondance entre emplacement tactique stable et case ; occupation pendant un transit partagé, au regard de S10.

**Coûts et ressources**
- **Q3.1** [TR] — barème par type de terrain : « Chaque terrain définit un coût d'entrée en TU et en énergie. Les règles existantes déterminent ensuite les coûts des pas diagonaux. »
- **Q3.2** [TR] — multiplicateur d'énergie configurable et indépendant : « L'énergie d'une diagonale possède son propre facteur. Le multiplicateur TU de S2 reste inchangé. »
- **Q3.7 à Q3.9** [TR] — valeurs initiales : pas orthogonal sur terrain normal, « 4 TU et 2 énergie » (« Une diagonale coûte alors 6 TU, selon S2 ») ; « normal = coût de base ; difficile = +50 % de TU et d'énergie ; très difficile = +100 % », l'arrondi étant fixé par Q3.13 ; énergie d'une diagonale : « Facteur initial 1,5 avec arrondi supérieur ». *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Inchangée pour la marche ; `MEC-0009` (section 4) donne à la marche basse et à la reptation des barèmes propres, avec le même facteur de terrain et les mêmes arrondis. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*
- **Q3.13** [TR] — « Le coût de base est multiplié par le facteur de terrain, puis arrondi à l'entier supérieur pour chaque ressource. Ensuite, la diagonale applique ses propres règles : TU ×1,5 arrondi inférieur (S2) ; énergie ×1,5 arrondi supérieur (Q3.9). Chaque coût final est entier et calculé une seule fois avant le pas. »
- **Portée de Q3.1 à Q3.6** [TR] — « Ces six décisions ne fixeront pas encore les barèmes chiffrés de TU et d'énergie. Elles ne modifieront pas S2, G4, ARB-E ni les règles de MEC-0002 concernant les esquives, sauts et chutes. Les coûts des portes et des interactions distinctes resteront à distinguer des coûts de marche afin d'éviter toute facturation implicite. »
- **Q3.6 et Q3.11** [TR] — « L'énergie possède un maximum et une règle de récupération distincts de ceux des TU. Les valeurs seront fixées séparément. » (Q3.6) ; « La réserve et sa récupération restent configurables, sans valeurs définitives avant les essais de rythme de jeu. » (Q3.11, option B).
- **Q4.6** [CIT] ; valeurs [DÉC] — profil initial de test : 60 TU maximales, 60 TU récupérées par tour, 100 d'énergie maximale, 20 d'énergie récupérée par tour ; ce sont « des valeurs initiales configurables de test, et non des constantes universelles ». La réduction due à la surcharge s'applique aux TU après la récupération plafonnée (ARB-D, Q3.14).
- **Surcharge** :
  - **Q3.14** [TR] — « La capacité de portage est une donnée exprimée en kg, déterminée par la Force selon une conversion configurable. Le facteur de surcharge est `min(1, capacité / charge)`, avec facteur 1 lorsque la charge est nulle. Ce facteur s'applique au total de TU déjà récupérées et plafonnées, conformément à ARB-D. Le résultat est arrondi à l'entier inférieur. »
  - **Q4.5** [CIT] — la conversion de la Force en capacité de portage en kg est configurable par type d'unité, unique pour `MEC-0001` et `MEC-0002`, avec des capacités positives ; aucune formule universelle Force × 10 n'est acceptée ; les valeurs restent ouvertes.
  - **M-04** [VAL] — « La surcharge peut également réduire l'énergie ; modalités à définir. » Statut : « principe validé ; modalités ouvertes ». La réduction des TU (ARB-D, Q3.14) et la récupération séparée de l'énergie (ARB-D) sont conservées ; la formule de surcharge des TU ne s'applique pas automatiquement à l'énergie ; aucun multiplicateur, arrondi ni pénalité d'énergie n'est fixé. Ouvert : existence d'un effet sur l'énergie dans chaque situation, déclenchement, calcul et valeurs ; articulation de ces modalités avec N14 et avec ARB-D, dont la clause « La surcharge ne majore pas le prix des pas » n'est pas modifiée.

**Exécution d'un pas et événements**
- **Q3.4** [TR] — « Vérifier avant chaque pas et interrompre si nécessaire. Le pas non commencé n'est pas débité. Les pas déjà accomplis conservent leurs coûts. Les découvertes actualisent la connaissance conformément à S8–S11. »
- **M-05** [VAL] — « Si le coût augmente mais reste payable et que le passage est admissible, le pas est exécuté. » Statut : « règle validée ». Avant chaque pas, son coût réel en TU et en énergie est vérifié ; si les deux ressources suffisent et que le passage reste admissible, le pas est exécuté à son coût réel ; s'il n'est plus payable, ou s'il devient physiquement inadmissible, l'ordre est interrompu selon Q3.4 et Q4.21. Aucun pas non commencé n'est débité, le coût des pas effectués est conservé, et aucun recalcul automatique du trajet n'est créé.
- **Q4.21** [CIT] — si le prochain pas n'est plus exécutable (coût réel supérieur, occupation ou obstacle inattendu), l'unité s'arrête sans débiter ce pas non commencé ; la connaissance et la zone atteignable sont actualisées ; il n'y a ni recalcul ni reprise automatique vers l'ancienne destination : le joueur donne un nouvel ordre. Pour le coût, M-05 s'applique : un coût accru mais encore payable, sur un passage admissible, n'empêche pas le pas.
- **Q3.5** [TR] — événements simultanés sur le trajet : « Les règles déjà décidées ont priorité. En cas d'égalité restante, les événements sont départagés par leur identifiant unique croissant. Leur applicabilité est réévaluée après chaque résolution. »
- **Q4.3** [CIT] — la destruction du support pendant un déplacement engagé a un effet immédiat : interruption à la position physique courante et relais à `MEC-0002` ; le pas engagé reste débité, le pas non commencé n'est pas facturé ; ni retour ni téléportation de convenance.
- **Q4.4** [CIT] — les chutes issues d'un même événement sont ordonnées de façon stable, en file FIFO par identifiant croissant ; les chutes secondaires s'ajoutent en fin de file, avec revalidation selon EN-07 ; Q3.5 ne renverse pas ces priorités ; l'ordre de la file ne se confond pas avec la chronologie physique d'événements réellement distincts (voir EN-06).
- **Q5.1** [DÉC] — « Un tir de réaction qui interrompt une marche ordinaire est résolu à la frontière du pas tactique engagé, une fois ce pas achevé. » « Le pas engagé est débité une seule fois. » « L'unité atteint la destination tactique admissible du pas avant la résolution du tir. » « Le tir effectivement effectué interrompt l'ordre, même s'il manque. » « Un simple pivot sans tir n'entraîne pas l'interruption prévue par ARB-E. » « La perte de support et les autres événements physiques prioritaires restent immédiatement applicables conformément à Q4.3 et MEC-0002. » « Les conditions de détection, de déclenchement et les coûts d'Overwatch demeurent hors de cet arbitrage. »
- **Q4.13** [CIT] — un tir de réaction effectivement tiré contre une unité en transfert interrompt aussi l'action, même sans toucher ; le coût et la position sont conservés ; les conséquences d'une éventuelle touche sont distinctes ; seule la portée de l'interruption prévue par ARB-E est étendue, sans fixer les conditions générales de la surveillance.
- **Q4.14** [CIT] — une incapacité interrompt l'action, puis le support physique est contrôlé : l'unité reste en place si elle est soutenue, sinon elle chute selon `MEC-0002` ; aucune chute automatique indépendante du support.
- **Q4.20** [CIT] — la seule révélation d'une unité cachée, sans obstacle au trajet ni tir de réaction effectivement déclenché, n'interrompt pas la marche ; si elle bloque réellement le trajet, S8 à S11 déterminent l'interruption ; aucune révélation anticipée sans cause.

  Ouvert : instant exact de l'engagement d'un pas, donc de son débit ; support pendant les phases du pas ; repli d'un pas diagonal sur l'autre passage orthogonal ; conditions et coûts de la surveillance (Overwatch) et des réactions.

**Chemin, orientation, posture et réveil**
- **Q4.16** [CIT] — après les TU puis l'énergie (G4), départage lexicographique déterministe des suites de directions, dans l'ordre N, NE, E, SE, S, SW, W, NW ; les connexions spéciales sont départagées par un identifiant stable ; le calcul n'exploite pas d'information cachée. La priorité de passage « X d'abord » que mentionne le résumé n'est pas inscrite : aucune règle de ce nom ne figure dans les pièces de Q1 (formulation non validée PNV-7). Ouvert : sens du départage par identifiant de connexion ; cycles gratuits, terminaison et algorithme de la recherche.
- **Q4.17** [CIT] — l'unité s'oriente vers le pas engagé, sans supplément de TU ni d'énergie ; le volume balayé par la rotation est contrôlé ; les rotations autonomes sont un autre sujet. Ouvert : définition du volume balayé ; orientations admises. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Maintenue pour la marche et la marche basse ; `MEC-0009` y fait une exception pour la reptation, qui conserve son orientation pendant l'ordre (M9-C03). (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*
- **Q4.18** [CIT] — se coucher, s'agenouiller et se relever sont des actions distinctes, à coûts configurables, soumises à la validité physique ; la recherche et l'exécution d'une marche ne changent pas automatiquement la posture. Ouvert : coûts ; seuils de ressaut et marche des autres postures. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Principe maintenu ; le point ouvert « marche des autres postures » est tranché, pour le seul périmètre de `MEC-0009` (U1 et U2 ; marche basse et reptation, sans changement automatique de posture) ; les coûts de posture sont ceux de `MEC-0007` (D2).)*
- **Q4.19** [CIT] — au réveil sur une case occupée (G2), l'unité est repositionnée sur la première case voisine admissible, dans l'ordre N, NE, E, SE, S, SW, W, NW, au même niveau, avec un support, un volume admissible et sans chevauchement intérieur interdit avec une unité consciente ; un corps inerte n'empêche pas ce repositionnement ordinaire ; à défaut, l'unité se réveille sur place, couchée, sans relèvement implicite ni nouvelle recherche automatique ; les collisions des esquives et des repoussements restent régies par `MEC-0002`. Ouvert : terrain ; mur ou porte entre les deux cases ; voisine en diagonale, au regard de N2 et de G1 ; état connu et vérité cachée ; orientation ; dénivelé ; ordre de traitement de réveils simultanés. *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte inchangé ; règle non mise en œuvre. Le volume d'une unité couchée s'étendant désormais de sa case de référence vers sa case arrière (A1 annotée, `MEC-0003`), la case occupée et l'admissibilité d'une case voisine seront à relire à la mise en œuvre du réveil.)*

#### Encore ouvert

- Géométrie : le référentiel physique commun aux deux fiches (B3), la largeur de case, l'épaisseur des murs et les dimensions des unités, configurables, avec leurs valeurs initiales (Q1.1 à Q1.3, Q1.5 à Q1.7, Q2.5, Q2.6 ; provenance des valeurs non vérifiée), les millimètres entiers des dimensions configurées (R-5) et la hauteur d'étage fixe (R-6) sont décidés. Restent ouverts : géométrie précise des murs, au-delà de leur épaisseur et de leur position, et des angles, dont ce qu'est un passage orthogonal « bloqué » pour N2 ; priorité entre les deux passages d'un pas diagonal (formulation non validée PNV-7) ; trajectoire physique du pas diagonal et sous-segments (G1) ; tolérance géométrique ; dimensions des autres types d'unités et dimensions minimales ; orientations admises et volume balayé par une rotation ; bornes des dénivelés locaux et rattachement d'une case à un étage ; inclusion des bornes des seuils de ressaut (Q1.9) ; modalités de conversion, précision et arrondis des grandeurs calculées (R-5). Portes : l'ouverture explicite (ARB-C) et le coût initial de test de la porte ordinaire (Q4.7) sont décidés ; restent ouverts les valeurs définitives de ce coût, les règles des portes particulières et les détails d'interaction.
- Coûts en TU et en énergie (G3) : le modèle est décidé (coût d'entrée par terrain, Q3.1 ; facteur propre et configurable de l'énergie en diagonale, Q3.2 et Q3.9 ; coûts définis par connexion, sans barème universel pour l'instant, Q3.3 et Q3.10 ; aucun surcoût universel lié au mur, Q3.12 ; ordre des arrondis, Q3.13), avec des valeurs initiales configurables (Q3.7 à Q3.9). S2 est maintenue (Q3.2, Q3.13). Restent ouverts les coûts de chaque connexion, les autres terrains, les cas limites des coûts et les valeurs définitives.
- Règles précises des escaliers, rampes, échelles et ascenseurs : le principe des connexions définies et des états d'ascenseur est décidé (ARB-C), puis précisé (Q2.1 à Q2.4, Q4.8 à Q4.12, Q4.15, Q5.2). Restent ouverts les profils de chaque connexion (géométrie, support pendant le transit, accès, sortie, capacité, états, coûts), la reprise d'un transfert suspendu, le réveil dans une connexion, le chemin et le coût d'un retour partiel, la correspondance entre emplacement tactique stable et case, et l'occupation pendant un transit partagé au regard de S10.
- Chutes :
  - règles des chutes volontaires et involontaires ;
  - formule et valeurs des dégâts ;
  - hauteur de chute sans dégâts ;
  - effet précis des caractéristiques, équipements, armure et charge ;
  - ces points sont précisés ou tranchés en partie par `MEC-0002`, qui fait autorité (seuil sans dégâts : 3 m inclus, CH-09) ; les points qui restent ouverts y sont listés.
- Surcharge : l'ordre de la récupération est décidé (ARB-D : solde plus récupération, plafond aux TU maximales, puis réduction sur le total plafonné), ainsi que la formule du facteur et son arrondi (Q3.14) et le principe d'une conversion de la Force en capacité en kg, configurable par type et commune aux deux fiches (Q4.5) ; le principe d'un effet possible de la surcharge sur l'énergie est validé (M-04). Restent ouverts les valeurs de la conversion, les modalités de l'effet sur l'énergie (existence selon la situation, déclenchement, calcul, valeurs) et leur articulation avec N14 et ARB-D, l'ordre avec les autres pénalités et la présentation de l'indicateur « encombré ».
- Capital initial et quantités de TU récupérées, TU maximales : le principe du renouvellement est décidé (ARB-D) et un profil initial de test est fixé (Q4.6 : 60 TU maximales, 60 TU récupérées par tour) ; restent ouvertes les valeurs définitives et celles des autres types d'unités.
- Calcul de chemin : le critère est décidé (G4 : TU minimales, puis énergie minimale, puis départage déterministe), et la clé du départage final est précisée (Q4.16 : suites de directions dans l'ordre N, NE, E, SE, S, SW, W, NW ; connexions départagées par un identifiant stable) ; restent ouverts le sens du départage par identifiant de connexion, le traitement des cycles gratuits, la terminaison et l'algorithme de recherche.
- Orientation et rotation : l'orientation automatique vers le pas engagé, sans supplément, avec contrôle du volume balayé, est décidée (Q4.17) ; restent ouverts les rotations autonomes, la définition du volume balayé et les orientations admises. Énergie : le double coût en TU et en énergie (G3), une réserve plafonnée et une récupération distinctes de celles des TU (Q3.6), les barèmes initiaux (Q3.7 à Q3.9) et un profil initial de test (Q4.6 : 100 d'énergie maximale, 20 récupérées par tour) sont décidés ; les valeurs définitives sont à calibrer (Q3.11). Interruptions : le tir de réaction pendant un pas (Q5.1) et pendant un transfert (Q4.13), l'incapacité (Q4.14) et la simple révélation d'une unité cachée, qui n'interrompt pas la marche (Q4.20), sont décidés ; restent ouvertes les autres interruptions, ainsi que les conditions et les coûts du système de surveillance (Overwatch) et des réactions.
- Postures et réveil : les changements de posture sont des actions distinctes, à coûts configurables (Q4.18) ; le réveil sur une case occupée suit Q4.19. Restent ouverts les coûts de posture, les seuils de ressaut et la marche des autres postures, les autres critères du réveil (terrain, mur ou porte entre les cases, voisine en diagonale au regard de N2 et de G1, état connu, orientation, dénivelé) et l'ordre de traitement de réveils simultanés.
- Conditions détaillées de visibilité ; règles de brouillard de guerre hors du déplacement.
- Interface de la zone atteignable : présentation et sélection.
- Trajet devenu non payable ou non réalisable en cours de route, à cause d'un coût réel, d'une occupation ou d'un obstacle jusque-là inconnus : la vérification avant chaque pas, sans débit du pas non commencé (Q3.4), l'arrêt sans recalcul ni reprise automatique (Q4.21) et l'exécution d'un pas dont le coût augmente mais reste payable, sur un passage admissible (M-05), sont décidés ; reste ouvert le repli d'un pas diagonal sur l'autre passage orthogonal.
- Autres propositions du LOT-2B non arbitrées, notamment : ordre impossible sans TU dépensée (P14), paiement de chaque pas avant de le faire, marche seule ; classe définitive de la fiche. Le paiement de chaque pas est en partie précisé (Q3.4 : vérification avant chaque pas, pas non commencé non débité ; Q3.13 : coût calculé une seule fois avant le pas ; Q5.1 : pas engagé débité une seule fois) ; reste ouvert l'instant exact de l'engagement, donc du débit.

Cette liste n'est pas exhaustive : tout ce que S1 à S12, Z1, N1 à N14, ARB-A à ARB-E, G1 à G4 et les sous-décisions des 19 et 20 novembre 2026 ne couvrent pas reste non décidé, comme tout paramètre non explicitement accepté. Les points laissés ouverts par ARB-A à ARB-E, G1 à G4 et les sous-décisions des 19 et 20 novembre 2026 sont aussi indiqués dans chacune de ces sous-décisions.

L'hypothèse provisoire du LOT-2B « toutes les unités sont connues » n'est pas retenue : S6 à S9 introduisent les cases explorées et le terrain mémorisé, S11 et S12 les unités cachées.

### MEC-0002 — Sauts, chutes et collisions

**Fiche de conception incomplète. Des principes de conception sont acceptés (PE-01 à EN-10, du 14 novembre 2026, sauf GE-09 et RP-09, du 13 novembre 2026, dont le maintien a été confirmé le 14 novembre 2026 ; la formulation de GE-02 est ensuite modifiée, et GE-03 précisée, par la géométrie commune B3 et les arbitrages R-5 à R-8, des 19 et 20 novembre 2026, inscrits dans `MEC-0001` ; d'autres décisions de `MEC-0001` annotent aussi GE-07, CH-14, EN-06, ES-09 et ES-10), mais la mécanique n'est pas acceptée dans son ensemble et aucun gameplay n'est autorisé.**

| Champ | Valeur |
|---|---|
| Système | Combat tactique : sauts simples et attaques sautées, chutes volontaires et involontaires, trajectoire balistique, collisions, réception, esquives réactives, repoussements, destruction sous impact et chaîne d'événements associée. |
| Description | Une unité peut sauter vers une case admissible, tomber, heurter des unités ou le décor, esquiver une unité qui tombe ou être repoussée. Règles partielles ci-dessous. |
| Classe | `MODIFICATION-PROPOSEE`, tant que la mécanique globale n'est pas acceptée. |
| Fonctionnement de référence et preuves | OXCE 8.7.1, `MeridianOXC/OpenXcom`, commit `441cae1b071d249d40a223858cb6bd07fd5d791b` : **lecture du code, sans exécution d'OXCE** ; aucun calcul de dégâts de chute n'y a été identifié (`docs/reviews/LOT-2E-VERTICALITE-OXCE.md`, C8). Les règles ci-dessous sont des adaptations de Bastion, sans reprise de code, de données ni d'assets (D4). Spécification : `docs/reviews/LOT-2F-SPECIFICATION-MEC-0001.md`. Arbitrage : `docs/reviews/LOT-2G-ARBITRAGES-MEC-0001.md`. Principes DS1 à DS5 : `docs/mandates/BASTION-DECISIONS-LOT-2G-DS1-DS5-v1.0.md`. Consolidation : `docs/reviews/LOT-2I-CONSOLIDATION-MEC-0002.md` et `docs/reviews/LOT-2I-MATRICE-TRACABILITE-MEC-0002.md`. Géométrie commune et décisions des 19 et 20 novembre 2026 : dossier `docs/reviews/MEC-0001-Q1-Q5-B3/` (notice `README.md`). |
| Changement demandé | Fixer les sauts, chutes et collisions de Bastion à partir des principes PE-01 à EN-10 ci-dessous. Les points encore ouverts sont listés plus bas. |
| Décision du propriétaire | reportée — inscription partielle des principes de conception. Principes acceptés le 14 novembre 2026 : 29 propositions et arbitrages complémentaires 1A à 6A, consolidés dans `docs/reviews/BASTION-MEC-0002-CONSOLIDATION-PROVISOIRE-2026-11-14.md` (branche `orchestration/mandats`, commit `d028c52f500ed8daeca917adbcb9a9e1eb3ff8bd`, SHA-256 `8e7c652b5c5b5a72508699e3361a887f8992b99f63bb155b8c5496da1ff0dd83`). Preuve : déclaration du propriétaire du 14 novembre 2026 (preuve déclarative), qui précise que les esquives sont des tentatives automatiques dont la réussite dépend d'un tirage et des Réactions. Le même jour, arbitrages complémentaires du propriétaire sur la hauteur d'étage (3 m), le seuil de chute sans dégâts (3 m inclus), la surcharge, la gravité et la vitesse héritée, et confirmation des huit points laissés à confirmer par le LOT-2I ; ils sont transcrits par l'orchestrateur dans `docs/mandates/BASTION-MANDAT-LOT-2I-v1.2-CORRECTIF-MEC-0002.md` (branche `orchestration/mandats`, commit `f8cf26e38783499a23244f823da4e221d4a95992`, SHA-256 `e4c5345a324ed4e5eb9cab294c7af900b34c389cb0ea8e25e943da400ace5ba0`), preuve déclarative, et prévalent sur la consolidation là où ils la modifient. GE-09 et RP-09 reprennent DS5.5 et DS5.3 (13 novembre 2026), que la consolidation ne modifie pas ; leur maintien a été confirmé le 14 novembre 2026. Ces principes reprennent ou modifient les décisions du 9 novembre 2026 et le correctif du propriétaire (identifiants du LOT-2F), ainsi que les principes DS1 à DS5 du 13 novembre 2026. Le 19 novembre 2026, le propriétaire a validé B3, géométrie physique commune à `MEC-0001` et `MEC-0002`, qui modifie la formulation de GE-02 et précise GE-03 ; le 20 novembre 2026, il a validé le rectificatif de B3 et les arbitrages R-5 à R-8, dont R-5 est commun aux deux fiches. D'autres décisions de `MEC-0001` précisent GE-07 et CH-14 (Q4.5), EN-06 (Q4.4) et l'articulation d'ES-09 et d'ES-10 avec les coûts de marche (Q3, G3). Preuve et provenance : bloc « Sous-décisions de conception acceptées les 19 et 20 novembre 2026 » de `MEC-0001` ; les règles concernées portent une annotation. |
| Périmètre autorisé | **Aucun changement de gameplay.** La fiche documente des arbitrages ; elle n'autorise aucune implémentation. |
| Éléments exclus | Tous les points listés sous « Encore ouvert » ; escaliers, échelles et ascenseurs ; règles générales du brouillard ; renouvellement des TU ; stabilité structurelle des bâtiments ; toute autre mécanique (tir, explosion, destruction de cadavre, vol, apesanteur). |
| Tests de référence | Critères futurs seulement (`docs/reviews/LOT-2I-MATRICE-TRACABILITE-MEC-0002.md` §3). Aucun test écrit ni exécuté ; aucune fidélité à OXCE démontrée. |
| Tests de modification | Critères futurs seulement. Aucun test écrit ni exécuté. |
| État d'implémentation | non commencé |

#### Principes de conception acceptés le 14 novembre 2026

Ils n'autorisent, seuls, aucun gameplay. Les identifiants PE, GE, SA, CH, CO, ES, RP et EN ont été proposés par le LOT-2I. Entre crochets, la décision antérieure reprise, précisée ou modifiée. S, Z et N renvoient à `MEC-0001` (R : registre). Les autres identifiants (J, K, D, I, P, E) renvoient à `docs/reviews/LOT-2F-SPECIFICATION-MEC-0001.md` (M : décision du 9 novembre 2026 ; P : correctif du propriétaire). DS*n*.*m* renvoie à la consolidation DS1 à DS5 du 13 novembre 2026. A3A, A4.1D, A4.2A, A4.3A, A8A, D1C, D2A, D3A, D4A et « exception de surcharge » désignent les arbitrages complémentaires du 14 novembre 2026, et A12, A18, A24, A25, A27 les points du LOT-2I confirmés le même jour (mandat LOT-2I v1.2, §2). Un renvoi A*n* seul (A5, A6, A7, A15, A17, A19, A26, A29, A30, etc.) désigne l'ambiguïté du même numéro, au §12 de `docs/reviews/LOT-2I-CONSOLIDATION-MEC-0002.md` : A12, A18, A24, A25 et A27 y sont réglées, les autres restent ouvertes ; D1C à D4A n'ont aucun lien avec les décisions D01 à D13. « Ouvert » nomme le paramètre qui reste à fixer. Q*n*.*m*, B3 et les arbitrages M-04, M-05 et R-5 à R-8 renvoient au bloc « Sous-décisions de conception acceptées les 19 et 20 novembre 2026 » de `MEC-0001` : « arbitrage R-5 » ne renvoie pas au registre (R).

- **Périmètre**
  - **PE-01** — `MEC-0001` garde la marche ordinaire : cheminement, coûts de terrain, diagonales, visibilité du trajet, TU du déplacement ordinaire. Elle conserve S1 à S12, Z1 et N1 à N14, avec une annotation historique de N7, sous réserve d'autorisation d'inscription. Pour les sauts, les chutes et les collisions, `MEC-0002` fait autorité ; N5 à N10 restent dans `MEC-0001` comme historique. [Rattachement de la fiche (LOT-2H, §5 ligne 12) ; primauté confirmée : A24.]
  - **PE-02** — `MEC-0002` couvre le saut simple, l'attaque sautée, les chutes volontaires et involontaires, la trajectoire, les contacts et collisions, la réception, l'esquive réactive, le repoussement, l'impact des corps, la destruction sous impact et la chaîne d'événements associée.
  - **PE-03** — Hors de `MEC-0002` : escaliers, échelles, ascenseurs, règles générales du brouillard, renouvellement global des TU, stabilité structurelle des bâtiments.
  - **PE-04** — Décrire une règle physique utilisable ailleurs n'autorise pas d'autres mécaniques (tir, explosion, destruction de cadavre, vol, apesanteur, etc.).

- **Géométrie, masse et posture**
  - **GE-01** — Positions `(x, y, z)`, plusieurs niveaux. [N3 (R).]
  - **GE-02** — Largeur de case et volumes des unités en proportions, sans mètres fixés. Hauteur d'étage : **3 m** fixes entre deux sols d'étages consécutifs, à distinguer de la montée d'un saut. [DS1.1 ; **précisée** par A3A, qui fixe en mètres la seule hauteur d'étage.] Ouvert : largeur de case, volumes, rapport case/étage. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé. La clause « largeur de case et volumes des unités en proportions, sans mètres fixés » est **modifiée** par B3, validé par le propriétaire le 19 novembre 2026, et par son rectificatif, validé le 20 novembre 2026 : la largeur de case et les volumes ont des valeurs métriques configurables, communes à `MEC-0001` et `MEC-0002`. Les dimensions physiques configurées sont exprimées en millimètres entiers ; les calculs physiques ne sont pas limités systématiquement aux entiers (arbitrage R-5). La largeur de case est uniforme par carte, configurable et paire en millimètres (Q1.1, provenance non vérifiée). Valeurs initiales configurables, de provenance non vérifiée (B3-03) : largeur de case de 1 500 mm (Q1.5), épaisseur d'un mur standard de 100 mm (Q1.7). La hauteur de 3 000 mm entre les sols de référence de deux étages tactiques consécutifs est fixe, sans réglage global ni par carte ; les dénivelés locaux des supports restent possibles (Q4.1 ; confirmation du propriétaire et arbitrage R-6, du 20 novembre 2026) ; Q1.4 reste historique pour l'altitude des niveaux de référence (arbitrage R-7). Avec ces valeurs initiales, et sous réserve de leur confirmation, le rapport case/étage vaut 0,5 (rectificatif de B3, §3). Ouvert : rapport case/étage hors des valeurs initiales ; dimensions minimales ; tolérances géométriques ; modalités de conversion des dimensions configurées ; conventions d'arrondi autres que celle des enveloppes (Q2.6) ; précision numérique et arrondis des calculs physiques non spécifiés ; bornes des dénivelés locaux. Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)*
  - **GE-03** — Chaque type d'unité a un volume de collision rectangulaire configurable en 3D. Les postures debout, agenouillé et couché modifient ce volume. [DS1.2 ; postures : nouveau.] Ouvert : dimensions par type et posture. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : texte historique conservé. **Précisée** par B3 (B3-03) : chaque type d'unité possède des dimensions physiques configurables, dépendant de sa posture ; les dimensions et orientations pertinentes sont communes aux deux mécaniques ; GE-04 reste applicable. **Précisée explicitement** par Q1.2 (arbitrage R-8 du 20 novembre 2026 : « Q1.2 précise explicitement GE-03, avec géométrie commune aux deux mécaniques ») : dimensions configurables par type d'unité et posture ; le volume peut dépasser sa case ; les collisions restent obligatoires ; le même volume physique sert à `MEC-0001` et à `MEC-0002`. Les dimensions configurées sont en millimètres entiers (arbitrage R-5). Profil humain initial (Q1.6), largeur × profondeur × hauteur, de provenance non vérifiée (B3-03) : debout 600 × 600 × 1 800 mm, agenouillé 600 × 600 × 1 200 mm, couché 1 200 × 600 × 500 mm. Pour la marche, se coucher, s'agenouiller et se relever sont des actions distinctes (Q4.18, `MEC-0001`). Ouvert : dimensions des autres types d'unités ; dimensions minimales ; orientations admises. Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T : pour le profil expérimental de `MEC-0007`, le propriétaire a retenu une emprise couchée de 600 × 1 200 × 500 mm, la longueur du corps dans le sens de l'orientation ; voir Q1.6 et `MEC-0007`, section 6.)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : emprise confirmée et étendue à toutes les unités humaines couchées de ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes ; la hauteur des yeux devient une position d'observation configurable par type et posture (hauteur, décalages longitudinal et latéral) ; voir Q1.6 et `MEC-0007`, M7-C02 et section 6.)* *(Annotation ajoutée le 12 décembre 2026 par les dernières observations de validation du LOT-1T : emprise couchée expérimentale portée à 600 × 1 800 × 500 mm, le corps dépassant de sa case, et yeux couchés à 750 mm devant le centre ; voir Q1.6 et `MEC-0007`, section 6.)*
  - **GE-04** — Pendant le vol, posture et orientation du volume sont conservées : pas de rotation des pavés, pas de changement de posture. [nouveau.]
  - **GE-05** — Un contact de surfaces suffit à détecter la rencontre. Sans composante de vitesse dirigée vers la surface, pas de dégât d'impact normal. Les contacts simultanés sont agrégés, sans créer d'énergie ni dédoubler un impact. [D11 ; contacts : nouveau.] Ouvert : tolérance numérique.
  - **GE-06** — La masse physique totale `M` comprend le corps, l'armure, l'équipement et l'inventaire, en kg. [E23 (P).] Ouvert : masses par type et par objet.
  - **GE-07** — La charge portée, pour la surcharge, comprend l'armure, l'équipement et l'inventaire, en kg ; elle est distincte de `M`. La Force se traduit en capacité de portage en kg, selon un modèle à définir. [N10, N14 (R) ; E20 (LOT-2F).] Ouvert : modèle Force → capacité. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : précisée par Q4.5, validation citée dont la formulation est un résumé : la conversion de la Force en capacité de portage en kg est configurable par type d'unité, unique pour `MEC-0001` et `MEC-0002`, avec des capacités positives. Q3.14 (`MEC-0001`) emploie cette capacité pour la réduction des TU. Ouvert : valeurs de la conversion par type. Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)*
  - **GE-08** — Les unités de plusieurs cases peuvent subir des chutes involontaires et des collisions. Leurs sauts volontaires sont provisoirement indisponibles (« proposition 8/29 »). [étend DS5.5, qui excluait l'attaque sautée faite par ces unités et contre elles.]
  - **GE-09** — Une unité de plusieurs cases n'est pas choisie comme cible d'une attaque sautée. **Maintenue de DS5.5** : la consolidation du 14 novembre ne la redit pas, mais ne la modifie pas ; maintien confirmé par le propriétaire. [DS5.5 ; maintien confirmé : A12.]

- **Sauts**
  - **SA-01** — Saut simple vers une destination admissible au même niveau ou plus bas ; il permet de franchir une ouverture ou un obstacle. Un saut vers une zone sans support immédiat est permis : l'unité continue de tomber jusqu'à un support ou un contact. [nouveau ; N5 (R).]
  - **SA-02** — L'attaque sautée n'est possible que si la cible est au moins un étage plus bas. [J01 (M).]
  - **SA-03** — Un allié ou un neutre déjà identifié ne peut pas être ciblé intentionnellement. [J06 (M).]
  - **SA-04** — Un ennemi actuellement visible peut être ciblé malgré S10. [J13, E14 (P) ; DS1.4.]
  - **SA-05** — Destination visible ou déjà explorée ; jamais explorée : interdite. [J03, J04 (M) ; S6 (R).]
  - **SA-06** — Les cases survolées peuvent n'avoir jamais été explorées. [tranche E15 (LOT-2F).]
  - **SA-07** — Obstacles et unités cachés ne sont révélés qu'à leur rencontre. [P08, I01 (M) ; DS5.2.]
  - **SA-08** — Un ennemi caché, ou un allié ou neutre caché, sur la case attaquée peut être percuté, avec le bonus d'attaque sautée même s'il était allié ou neutre. [J05, J07, J08 (M).]
  - **SA-09** — Un saut simple qui percute par accident une unité cachée : collision et dégâts possibles, **sans** bonus × 1,25. [nouveau ; D08 (M).]
  - **SA-10** — Arc balistique continu, sans contournement des obstacles. Seule une destination à portée de Manhattan est permise ; la trajectoire réelle est ensuite vérifiée avec les volumes. [P07 (M) ; DS1.2.]
  - **SA-11** — Le sol de la case de départ est ignoré au décollage, sans étendre cette exception aux autres surfaces. [DS1.3.]
  - **SA-12** — Obstacle connu sur la trajectoire : engagement interdit, sauf pour les cibles offensives permises. Obstacle inconnu : saut engagé, puis collision, arrêt et révélation à l'impact. [P08 (M).]
  - **SA-13** — En vol : aucune modification volontaire de destination ni d'impulsion ; vitesse horizontale constante tant qu'aucun contact ne la modifie ; fin de l'action à une réception stable, sans glissement automatique. [nouveau.]
  - **SA-14** — Le saut s'arrête au premier choc ; la collision et les chutes qui suivent sont des événements distincts, résolus dans l'ordre chronologique. [DS5.2 ; D13 (M).]
  - **SA-15** — Chaque type d'unité a une impulsion verticale et une capacité d'impulsion horizontale distinctes et configurables. [P02, P03 (M).] Ouvert : valeurs par type.
  - **SA-16** — Loi : impulsion constante à effort égal. Pour une unité donnée et des conditions comparables, la vitesse initiale varie en raison inverse de sa masse totale, `v = v_ref × (M_ref/M)`. À gravité constante, la hauteur varie comme le carré du rapport des masses ; la portée diminue aussi quand la masse augmente. [DS2.1 ; tranche E11 (quantité de mouvement) ; écarte la recommandation E11 du LOT-2G.] Ouvert : `M_ref`, `v_ref` par type.
  - **SA-17** — La gravité influe sur la durée de vol, la hauteur et la portée. Chaque type d'unité a sa plage de gravité où il peut sauter. [P01 (M) ; DS2.4 (plage par type au lieu d'une plage unique).] Ouvert : bornes.
  - **SA-18** — Aucun saut balistique à 0 g ; l'apesanteur est hors périmètre. Une chute involontaire reste possible en gravité positive, même quand les sauts sont interdits. Une gravité négative est invalide. [DS2.4 ; E3 (LOT-2F).]
  - **SA-19** — Référence à 1 g, pour l'unité de référence : sommet à un quart d'étage, soit **0,75 m** avec 3 m par étage ; portée de 2 cases de Manhattan **au même niveau**, pour franchir un trou d'une case ; portée pour un étage de descente **supérieure à 2 cases**, valeur à calculer. Ce sommet de saut n'est pas un seuil de blessure (CH-09). [P04 (M) inchangée ; **remplace** P05 (M) et la portée de DS2.3 ; 0,75 m selon A3A.] Ouvert : valeur de la portée en descente.
  - **SA-20** — À capacités égales, un saut au même niveau a une durée de vol et une portée inférieures à un saut avec un étage de descente. [conséquence de SA-16 à SA-19.]
  - **SA-21** — Portée horizontale `|Δx| + |Δy|`, plafond entier arrondi vers le bas. Aucune portée minimale garantie quand le calcul donne moins d'une case. [P05 (M) ; DS2.2 ; tranche la conversion de E2.]
  - **SA-22** — Distance pour les TU : `d_3D = |Δx| + |Δy| + |Δz|`, distincte de la portée horizontale. [précise DS5.6 (« distance de Manhattan »).]
  - **SA-23** — `TU_simple = d_3D × C_saut`. [nouveau.] Ouvert : `C_saut` ; coût non entier.
  - **SA-24** — `TU_attaque = d_3D × C_saut + max(1, ⌊0,20 × TU_max⌋)`. [J09 (M) ; DS5.6.] Ouvert : `C_saut` ; coût non entier.
  - **SA-25** — `C_saut` est propre aux sauts, indépendant de la marche ; sa valeur est explicitement reportée à l'équilibrage. [E13 (LOT-2F).] Ouvert : valeur.
  - **SA-26** — Coût payé en entier à l'engagement, même si le saut est interrompu ou si la cible esquive ; aucun remboursement. Une chute passive qui suit la destination choisie ne coûte pas de TU en plus. [J09 (M) ; DS5.6.]
  - **SA-27** — Une action sans TU suffisantes est interdite. Destination, coût et trajectoire sont prévisualisés dans les limites des informations connues. [J10, I02 (M).]

- **Chutes et réception**
  - **CH-01** — Un saut volontaire (simple ou offensif), sans surcharge, n'inflige pas de dégâts de réception au sol : au **même niveau**, même si la trajectoire monte puis redescend ; d'**un étage** vers le bas. Pour un saut d'un étage vers le bas, avec ou sans surcharge, la hauteur comptée est l'écart entre le sol de départ et le sol d'arrivée (3 m), sans ajouter la montée au sommet ; en surcharge, cette hauteur est majorée, et des dégâts sont possibles (CH-02, CH-18). Un choc contre une unité est une collision, calculée à part (CH-04). [précise DS3.1 (« volontaire ») ; N7 (R) ; A3A, A4.2A, A4.3A, exception de surcharge : « un étage » défini, saut au même niveau ajouté ; collision calculée à part : A25.]
  - **CH-02** — En surcharge, un saut volontaire d'un étage peut produire des dégâts. [DS3.1, DS3.2 ; confirmé par l'exception de surcharge : dégâts possibles même à 3 m.]
  - **CH-03** — Une chute **involontaire**, prévue ou subie par surprise, suit le seuil de CH-09 : sans surcharge, sans vitesse descendante héritée et sans collision, une chute de 3 m au plus, soit un étage, n'inflige pas de dégâts de chute ; au-delà, des dégâts sont possibles. [**remplace** D01 (M), repris par la consolidation du 14 novembre 2026 (blessure possible dès un étage, même sans surcharge) : A4.1D, D3A ; rejoint DS3.1 pour une chute ordinaire d'un étage.]
  - **CH-04** — Une réception sur une unité est une collision, distincte d'une réception au sol : ses dégâts sont calculés à part, et les deux unités peuvent être blessées, même si la réception de l'unité qui tombe est exemptée (CH-01). Le bonus offensif ne vaut que pour l'attaque sautée. [DS3.4 ; K01, K02, D08 (M) ; **restreint** DS3.1 : l'exemption ne protège pas des dégâts de collision ; confirmé : A25.]
  - **CH-05** — Si la cible esquive, l'attaquant finit son saut au sol : ce saut reste **volontaire**, sa réception est comptée entre le sol de départ et le sol d'arrivée, et l'exemption d'un étage sans surcharge s'applique (CH-01). L'esquive ne transforme pas cette réception en chute involontaire. [E18 (P) ; DS3.1 ; mesure entre les sols : A4.3A.]
  - **CH-06** — Si un obstacle interrompt la trajectoire puis provoque une nouvelle chute, cette chute est **involontaire** ; collision et chute sont comptées séparément. [D13 (M).]
  - **CH-07** — Au-delà du seuil de 3 m, la puissance d'une chute au sol dépend de la hauteur équivalente et de la gravité (CH-10), selon une courbe **à recalibrer lors des tests** ; aucune valeur n'est fixée. [**remplace**, comme barème, la courbe `B(n)` de D03 et D04 (M), reprise par la consolidation du 14 novembre 2026 : D1C ; cette courbe reste historique, sans décalage d'un étage.] Ouvert : courbe et valeurs (A29).
  - **CH-08** — Hauteurs en mètres, fractions comprises, avec 3 m entre deux sols d'étages consécutifs. Trois grandeurs sont distinctes : l'écart entre le sol de départ et le sol d'arrivée ; la trajectoire, avec la montée et le sommet d'un saut ; la hauteur équivalente utilisée pour les dégâts (CH-09 à CH-11, CH-16). Pour une chute, la hauteur parcourue est la hauteur réelle ; pour un saut volontaire, la hauteur comptée suit CH-01 et CH-11. [nouveau ; tranche le comptage de E12 pour les dégâts ; A3A, A4.3A ; l'interpolation linéaire entre les points `B(n)` de la consolidation du 14 novembre 2026 devient historique avec eux.] Ouvert : sauts non couverts par CH-01 (A30).
  - **CH-09** — Seuil des dégâts de chute ordinaires : **3 m inclus** de hauteur équivalente, quelle que soit la gravité positive. Une chute ordinaire de 3 m au plus, sans surcharge ni vitesse descendante héritée, n'inflige aucun dégât de chute ; une collision distincte reste possible (CH-04). Au-delà de 3 m, des dégâts sont possibles, sans être garantis (CH-07). [**remplace** le seuil de 0,25 étage de la consolidation du 14 novembre 2026 et son interpolation : A4.1D, D1C, D3A ; précise N7 (R) ; tranche « moins d'un étage » (DS3).]
  - **CH-10** — En gravité positive, la gravité module les dégâts **au-delà** du seuil de 3 m, sans modifier ce seuil. Le facteur `g/g0`, avec `g0 = 1 g`, reste la référence ; son point d'application et l'absence de double comptage avec la hauteur équivalente (CH-11) sont à vérifier. La précision décimale est gardée jusqu'aux arrondis prévus. [**modifie** D03, qui ne dépendait pas de la gravité ; la gravité ne déplace pas le seuil : D3A.] Ouvert : point d'application, double comptage (A5).
  - **CH-11** — Une vitesse verticale descendante **héritée**, par exemple après la traversée d'un support, accroît la hauteur équivalente, donc les dégâts possibles : `H_eq = H_parcourue + v0²/(2g)`, pour `g > 0`. Le seuil de 3 m porte sur `H_eq`. Pour un saut volontaire d'un étage vers le bas, avec ou sans surcharge, et pour un saut au même niveau sans surcharge, la montée et le sommet ne sont pas ajoutés (CH-01). Pour une autre vitesse initiale montante, la montée, le sommet et la descente sont résolus physiquement, avec la vitesse réelle à l'impact ; l'application de cette règle aux sauts volontaires que CH-01 ne couvre pas (plus d'un étage, même niveau en surcharge), et à un saut exempté qui se poursuit en chute, reste ouverte (A30). [nouveau ; vitesse héritée confirmée : D4A ; le seuil de 0,25 de la consolidation du 14 novembre 2026 est remplacé par celui de 3 m ; montée non comptée : A4.2A, A4.3A.] Ouvert : combinaison avec la surcharge et la gravité (A5) ; tolérance de la comparaison au seuil (A29) ; sauts non couverts par CH-01, saut exempté suivi d'une chute, réception de l'attaquant après un choc (A30).
  - **CH-12** — Sur un sol horizontal, les dégâts de réception n'utilisent que la vitesse verticale ; la vitesse horizontale compte contre les surfaces qui lui sont normales. [D11 (M).]
  - **CH-13** — Plafond de puissance de base 70 pour une chute au sol, limite précédemment validée. La surcharge n'agit plus sur la puissance après ce plafond : elle majore la hauteur équivalente (CH-16, CH-17). Les plafonds 60 (unité qui tombe), 80 (cible percutée) et 70 (obstacle) restent pour leurs domaines. Leur interaction avec la courbe à recalibrer, la hauteur majorée et les arrondis reste à vérifier. [D05 (M) ; déroge à D09 (M), qui plaçait les facteurs de poids après le tirage ; la surcharge passe sur la hauteur équivalente : D2A.] Ouvert : interaction avec la courbe, la hauteur majorée et les arrondis ; portée de D1C sur les plafonds (A6, A29).
  - **CH-14** — Capacité de portage en kg selon la Force ; seuil de surcharge commun à N14. [DS3.2 ; N14 (R).] Ouvert : modèle Force → kg. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : précisée par Q4.5, comme GE-07 : conversion configurable par type, commune aux deux fiches, capacités positives ; le seuil de surcharge reste commun à N14. Ouvert : valeurs de la conversion par type. Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)*
  - **CH-15** — Dépassement relatif `S = max(0, charge / capacité − 1)`, avec une capacité strictement positive. [nouveau.]
  - **CH-16** — Coefficient `F_surcharge = min(2, 1 + 0,5 × S)`, inchangé. Il majore la hauteur équivalente de chute. [nouveau ; tranche E24 pour le poids au sol ; appliqué à la hauteur équivalente, et non plus à la puissance : D2A.] Ouvert : combinaison avec la vitesse héritée et la gravité (A5) ; portée de D1C sur le plafond 2 (A29).
  - **CH-17** — Pour une chute, ce coefficient n'est appliqué qu'une fois, à la hauteur équivalente : il n'est pas réappliqué à la puissance. La puissance obtenue sert aux blessures et à l'étourdissement ; l'armure applique ensuite ses protections. [N9, N10 (R) ; **remplace**, pour une chute, l'aggravation de la puissance par la surcharge (la consolidation du 14 novembre 2026) : D2A ; collisions : CO-09, A6.]
  - **CH-18** — La surcharge ne supprime pas le seuil de 3 m : elle majore la hauteur équivalente qui lui est comparée. En surcharge, une chute ou un saut d'un étage peut donc blesser, même à 3 m. [nouveau ; le seuil de 0,25 de la consolidation du 14 novembre 2026 est remplacé par celui de 3 m ; exception de surcharge.]
  - **CH-19** — La nature du sol ne modifie pas directement les dégâts de chute reçus : pas de coefficient d'amortissement par type de sol. [D02 (M).]
  - **CH-20** — L'impact peut endommager ou détruire le support ; s'il cède, la chute continue. Chaque impact successif est résolu à part, et les dommages corporels peuvent s'additionner. [D12, D13 (M).]
  - **CH-21** — Traverser une surface destructible absorbe de l'énergie et ralentit le corps ; la gravité peut ensuite le réaccélérer. [nouveau.] Ouvert : formule de perte d'énergie.

- **Collisions et dégâts**
  - **CO-01** — Détection des contacts sur les volumes réels au moment du contact, y compris après un déplacement d'esquive ou une perte de support. [DS1.2.]
  - **CO-02** — Puissance de base `P = K × v_n²`, où `v_n` est la composante normale de la vitesse relative au contact (entre deux unités, ou contre une surface fixe). Deux coefficients distincts et configurables : `K_unités` et `K_obstacles`. [étend DS4.2 aux collisions entre unités ; D10 (M).] Ouvert : `K_unités`, `K_obstacles`.
  - **CO-03** — Entre unités, facteur appliqué aux dégâts reçus par chacune : `F_i = clamp(√(M_autre/M_i), 0,75 ; 1,5)`, masses strictement positives. [DS4.1 ; K08 (M) ; formule E6 du LOT-2G non reprise ; interaction avec le tirage commun réglée : A8A.]
  - **CO-04** — Contre le décor : référence du LOT-2F `min(M/80, 3)` pour le facteur de masse, et plafond de 70. Le point d'insertion de ce facteur dans la nouvelle chaîne reste à revoir. [D10, D05 (M).] Ouvert : point d'insertion (A7).
  - **CO-05** — Type de dégâts « impact » propre à Bastion : zones corporelles exposées et protections d'armure liées à la direction du choc, sans recopier de code ni de données d'OXCE. [DS4.4 ; D07 (LOT-2F, ouverte : E7).] Ouvert : protections par zone.
  - **CO-06** — Blessures et étourdissement sont des effets séparés ; une armure peut protéger plus la santé que l'étourdissement ; on peut être étourdi sans perdre de santé. [K02 (M).] Ouvert : coefficients santé / étourdissement.
  - **CO-07** — Chaque type d'unité a une sensibilité à l'étourdissement ; 0 vaut immunité aux étourdissements d'impact. Une unité consciente mais étourdie peut encore tenter une esquive, avec des Réactions réduites. [nouveau.] Ouvert : pénalité sur les Réactions.
  - **CO-08** — Tirage d'intensité de 50 à 150 %, **une fois par événement de collision**, partagé par les deux unités d'une collision entre unités, ou par l'unité et l'obstacle. Résistances et effets s'appliquent ensuite à chacun. Des collisions réellement distinctes, même rapprochées, ont des tirages distincts. Conséquence assumée : entre deux unités, ce tirage commun ne peut pas, à lui seul, inverser le rapport de leurs puissances avant protections ; leurs protections individuelles s'appliquent ensuite. [D06 (M) ; **étend** DS4.5 aux collisions entre unités ; confirmé, avec son écart à DS4.1 : A8A.] Ouvert : nature et normalisation du tirage (A26).
  - **CO-09** — Ordre : puissance initiale (pour une chute, calculée sur la hauteur équivalente déjà majorée par la surcharge, CH-16) ; facteur de gravité s'il s'applique, au-delà du seuil (CH-10) ; plafond de base ; bonus d'attaque applicable ; arrondi au plus proche, moitié vers le haut ; tirage ; facteur de masse s'il s'applique ; second arrondi ; puis effets et protections séparés pour la santé et l'étourdissement. Pour une chute, la surcharge n'est plus un bonus appliqué à la puissance (CH-17) ; son application éventuelle aux collisions reste ouverte (A6). Surcharge, gravité et masse ne sont comptées qu'une fois chacune ; les termes D09 et D10, et la combinaison de la vitesse héritée, de la surcharge et de la gravité, restent à réconcilier. [DS3.5 ; D10 (M) ; déroge à D09 (M) : la surcharge, facteur lié au poids, précède le tirage ; surcharge sur la hauteur équivalente et gravité au-delà du seuil : D2A, D3A.] Ouvert : réconciliation (A5 à A7) ; détail des deux arrondis et du tirage (A26).
  - **CO-10** — Bonus × 1,25 uniquement sur les dégâts infligés à la cible d'une attaque sautée, après le plafond et avant le tirage ; jamais pour l'attaquant. Une cible alliée ou neutre cachée le reçoit aussi. [J08, J11, J12, D08 (M).]
  - **CO-11** — Contacts simultanés d'un même choc : les surfaces peuvent être endommagées, sans dupliquer la puissance corporelle. Contre plusieurs unités distinctes : un calcul par cible, regroupé au besoin dans un même événement. [nouveau.] Ouvert : détails d'implémentation.

- **Esquives réactives**
  - **ES-01** — Le moteur déclenche la tentative tout seul, sans le joueur ; la réussite n'est pas automatique : elle dépend d'un tirage et des Réactions. [K03, K05 (M) ; DS5.7 ; précision du propriétaire du 14 novembre 2026.]
  - **ES-02** — Conditions : menace vue **juste avant l'impact**, TU suffisantes, case admissible. Une unité qui découvre la menace pendant la chute peut tenter l'esquive. [K03 (M) ; DS5.7.] Ouvert : instant exact (A15).
  - **ES-03** — Bonus de + 10 points si l'unité menacée voyait la menace **dès le départ** du saut ou dès le début d'une chute involontaire ; sinon 0. Même logique pour les corps qui tombent, selon ce que perçoit la cible. [nouveau.]
  - **ES-04** — Bonus de + 5 points par étage, `n = |z_départ − z_arrivée|`, pour une menace qui descend. [K05 (M).] Ouvert : `n` pour un impact à hauteur intermédiaire.
  - **ES-05** — `P = clamp(R_effectif + B_visibilité + 5n, 0, 100)` %, où `R_effectif` est la valeur des Réactions après une éventuelle pénalité d'étourdissement. [K05 (M) ; DS5.7.] Ouvert : pénalité d'étourdissement.
  - **ES-06** — Tirage entier uniforme `t` dans {1, …, 100} ; réussite si `t ≤ P`. [nouveau ; LOT-2G (E12 e) non repris.] Ouvert : `P` non entier.
  - **ES-07** — Une unité inconsciente ou morte n'esquive pas ; les corps qui tombent peuvent, eux, être esquivés. [nouveau.]
  - **ES-08** — Déplacement vers l'une des 8 cases voisines du même niveau, diagonales comprises, avec un support valide ; pas de saut dans le vide en esquivant. [DS5.7.]
  - **ES-09** — Coût habituel de la marche vers la case choisie (terrain, facteur diagonal), payé avec les TU restantes, même pendant le tour adverse. [DS5.7 ; S2 (R).] Ouvert : coûts de terrain (`MEC-0001`). *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : le coût de marche auquel renvoie ES-09 est celui de `MEC-0001` : coût d'entrée du terrain (Q3.1), valeurs initiales (Q3.7, Q3.8), arrondi du facteur de terrain, puis facteur diagonal des TU de S2 (Q3.13). Seule la part en TU est débitée : G3 n'ajoute aucun coût d'énergie aux esquives, et Q3.1 à Q3.6 ne modifient pas les règles des esquives. Ouvert : valeurs définitives des coûts de terrain (`MEC-0001`). Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)*
  - **ES-10** — Esquive réussie et effectivement faite : TU débitées. Échec du tirage ou déplacement impossible : aucun débit. [K06, K07 (M).] *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : le débit porte sur les TU seulement ; aucun coût d'énergie n'est ajouté à l'esquive (G3, `MEC-0001`). Voir l'annotation d'ES-09.)*
  - **ES-11** — Choix aléatoire uniforme parmi les destinations admissibles. Une information cachée ne permet pas de choisir une case. La découverte d'un obstacle bloque et révèle la tentative, sans débit de TU. [K04 (M) ; tranche E22 (loi uniforme).]
  - **ES-12** — Pas d'échange simultané de cases ni de volumes qui se traversent ; destination libre au début de la résolution. Esquives en conflit : tirer d'abord les réussites individuelles, chercher la combinaison de déplacements compatibles qui maximise leur nombre, départager au hasard les combinaisons équivalentes. [nouveau.] Ouvert : algorithme (A17).
  - **ES-13** — Plusieurs menaces visibles et simultanées sur une même unité dans un même événement : une seule tentative ; la case doit éviter toutes les menaces **connues** ; `n` vient de la menace visible qui tombe du plus d'étages. Les menaces cachées ne comptent pas dans le choix ; une esquive peut malgré tout éviter ou rencontrer une menace cachée. [nouveau.]
  - **ES-14** — Dangers successifs : nouvelle tentative permise tant que TU et destination restent disponibles ; une menace distincte suit le moteur séquentiel. [nouveau.]

- **Repoussement et retombées**
  - **RP-01** — Esquive réussie : déplacement volontaire, pas de repoussement. Esquive échouée : aucun déplacement d'esquive, mais la collision peut provoquer un repoussement **après** l'impact. [**tranche** le point « à vérifier » K07 (M) / DS5.3 ; confirmé : A27.]
  - **RP-02** — Cible touchée : repoussement en priorité dans la direction de l'impact, sinon vers les directions voisines les plus proches, égalités tirées au hasard. Une case au-dessus du vide est admissible pour un repoussement forcé et entraîne une chute involontaire. [précise DS5.3.]
  - **RP-03** — Une case occupée par une autre unité n'est pas admissible : pas de repoussement en chaîne. [S10 (R).]
  - **RP-04** — Une cible mise hors de combat par le choc peut encore être repoussée ; un corps inconscient ou mort garde sa masse et son volume. [tranche « cible hors de combat » (DS5).]
  - **RP-05** — Si la cible ne peut pas être repoussée, l'attaquant cherche une case adjacente (8 voisines) pour retomber, en priorité du côté d'où il vient, puis par proximité de direction ; pas de recherche au-delà. [précise DS5.4 (rayon : cases adjacentes).]
  - **RP-06** — Impossibilité entièrement connue avant l'engagement : l'attaque sautée est refusée, sans révéler de données cachées. Impossibilité révélée en vol : l'attaquant s'arrête au contact, puis retombe verticalement depuis sa dernière position libre, sans pénétrer la cible. [nouveau.] Ouvert : issue de la retombée (A19).
  - **RP-07** — Une collision accidentelle, un cadavre ou un corps inconscient peut repousser ; aucune intention n'est requise, et aucun bonus offensif n'est créé. [nouveau.]
  - **RP-08** — Plusieurs impacts vraiment simultanés : la direction du repoussement combine intensités et directions ; cela n'introduit pas d'attaques volontaires simultanées. [nouveau.]
  - **RP-09** — Après le repoussement de la cible, l'attaquant prend la case initiale de la cible. **Maintenue de DS5.3** : la consolidation du 14 novembre ne la redit pas, mais la suppose (RP-05) ; maintien confirmé par le propriétaire. [DS5.3 ; maintien confirmé : A18.]

- **Environnement destructible et événements**
  - **EN-01** — Murs, portes, planchers et autres décors destructibles ont des points de résistance **cumulatifs** : les dégâts successifs les réduisent. Les éléments indestructibles restent intacts. [**modifie** D12 (M), qui suivait le seuil sans cumul d'OXCE.] Ouvert : résistances, unité des dégâts du terrain.
  - **EN-02** — Tant que leur résistance reste strictement positive, les éléments gardent leur blocage et leurs collisions ; l'apparence peut changer, sans fissure fonctionnelle automatique. [nouveau.]
  - **EN-03** — À zéro : destruction immédiate ; perte de support et chutes immédiates. Pas d'effondrement automatique des éléments voisins. [D12 (M) ; PE-03.]
  - **EN-04** — Un même événement qui produit plusieurs impacts simultanés sur un même plancher additionne leurs dégâts avant de décider de la destruction ; à distinguer de chutes successives. [nouveau.]
  - **EN-05** — Tour par tour : une action offensive volontaire est résolue jusqu'au bout avant l'action de combat suivante. [DS5.1.]
  - **EN-06** — Si plusieurs unités perdent leur support à cause d'un même événement, leurs chutes sont traitées **l'une après l'autre**, dans un ordre stable (par exemple les identifiants internes), en file FIFO ; les nouvelles chutes passent après celles qui attendent. [précise DS5.1 et DS5.2 ; I03 (M).] Ouvert : clé d'ordre ; articulation avec la chronologie. *(Annotation ajoutée lors de l'inscription des décisions des 19 et 20 novembre 2026 : précisée par Q4.4, validation citée dont la formulation est un résumé : la file est ordonnée par identifiant croissant ; les chutes secondaires s'ajoutent en fin de file, avec revalidation selon EN-07 ; Q3.5 (événements simultanés du trajet, `MEC-0001`) ne renverse pas ces priorités ; l'ordre de la file ne se confond pas avec la chronologie physique d'événements réellement distincts. La clé d'ordre est donc tranchée ; reste ouverte l'articulation avec la chronologie physique. Voir `MEC-0001`, bloc des 19 et 20 novembre 2026.)*
  - **EN-07** — À chaque traitement : réévaluer positions, vitesses, santé et supports ; annuler un événement devenu caduc ; un seul événement de chute en attente par unité. [nouveau.]
  - **EN-08** — Les corps morts ou inconscients peuvent tomber, heurter d'autres unités et provoquer dégâts, étourdissement ou repoussement. Un cadavre ne subit plus de pertes de santé ni d'étourdissement ; la destruction des corps est hors périmètre. [nouveau.]
  - **EN-09** — Les collisions d'un même événement peuvent toucher plusieurs surfaces ou cibles, sans réintroduire plusieurs actions offensives simultanées. [nouveau.]
  - **EN-10** — Hasard contrôlable par une graine ; ordre de traitement déterministe en dehors du hasard choisi ; tests reproductibles. [nouveau.]

#### Décisions antérieures remplacées ou modifiées

Ces décisions restent dans leurs sources d'origine, comme historique ; elles ne sont pas effacées.

- P05 et la portée de DS2.3 (deux cases pour une descente d'un étage) : remplacées par SA-19 (deux cases au même niveau).
- D01 (chute blessante possible dès un étage) : remplacée ; une chute ordinaire de 3 m au plus ne blesse pas (CH-03, CH-09).
- D03 et D04 (courbe `B(n)` selon le nombre d'étages, sans gravité) : la courbe n'est plus un barème ; elle reste historique, sans décalage d'un étage ; au-delà de 3 m, la puissance est à recalibrer lors des tests (CH-07) et modulée par la gravité (CH-10).
- D09 (facteurs de poids après le tirage) : pour une chute, la surcharge, facteur lié au poids, majore la hauteur équivalente, donc avant le tirage (CH-13, CH-16, CO-09) ; son effet dans les collisions reste ouvert.
- D12 (résistance du terrain d'OXCE, sans cumul) : modifiée par EN-01 (résistance cumulative).
- DS1.1 (proportions, sans échelle en mètres) : la hauteur d'étage est fixée à 3 m (GE-02) ; la clause des proportions est ensuite modifiée par B3 : dimensions métriques configurables, en millimètres entiers (arbitrage R-5 ; voir l'annotation de GE-02).
- DS3.1 (exemption d'un étage sans surcharge) : précisée ; une chute ordinaire de 3 m au plus ne blesse pas (CH-03, CH-09) ; un saut volontaire sans surcharge ne blesse pas à la réception, au même niveau ou d'un étage vers le bas (CH-01) ; l'exemption ne protège pas des dégâts d'une collision avec une unité, calculés à part (CH-04).
- DS4.5 (tirage commun entre l'unité et l'obstacle) : étendu aux collisions entre unités (CO-08) ; l'écart avec DS4.1 est assumé.
- Seuil de 0,25 étage, interpolation jusqu'à la base 8 et multiplicateur de surcharge appliqué à la puissance d'une chute, proposés par la consolidation du 14 novembre 2026 : remplacés le même jour par le seuil de 3 m (CH-09) et par la majoration de la hauteur équivalente (CH-16, CH-17).
- DS5.5 (grandes unités exclues de l'attaque sautée, comme sauteurs et comme cibles) : étendu à tout saut volontaire (GE-08) ; l'exclusion comme cible est maintenue (GE-09).
- DS5.3 (l'attaquant prend la case de la cible repoussée) : maintenue (RP-09).
- DS5.6 (coût proportionnel à la distance de Manhattan) : distance 3D pour les TU, et saut simple sans supplément (SA-22 à SA-24).
- Recommandation E11 du LOT-2G (même vitesse pour toutes les masses) : écartée par SA-16.

#### Encore ouvert

- Géométrie : le principe de dimensions métriques configurables, communes à `MEC-0001` et `MEC-0002`, est décidé (B3), avec des dimensions configurées en millimètres entiers et des calculs physiques non limités systématiquement aux entiers (arbitrage R-5) ; la hauteur d'étage est fixée à 3 000 mm entre sols de référence, sans réglage global ni par carte (GE-02, Q4.1, arbitrage R-6) ; avec les valeurs initiales, le rapport case/étage vaut 0,5, sous réserve de leur confirmation (rectificatif de B3, §3) ; les valeurs initiales de la largeur de case, de l'épaisseur des murs et du profil humain viennent de Q1, de provenance non vérifiée. Restent ouverts : rapport case/étage hors des valeurs initiales ; dimensions des autres types d'unités ; dimensions minimales ; épaisseur des surfaces ; tolérance des contacts ; modalités de conversion ; conventions d'arrondi ; précision et arrondis des trajectoires, vitesses, hauteurs équivalentes et autres calculs physiques ; bornes des dénivelés locaux.
- Sauts : masses et capacités de référence par type ; calibrage horizontal et portée en descente ; plage de gravité par type et très faible gravité ; valeur de `C_saut` ; coût en TU non entier.
- Force et charge : la conversion de la Force en capacité de portage en kg est configurable par type, commune aux deux fiches (Q4.5) ; restent ouverts ses valeurs, la cohérence avec N14 et les masses des corps et des objets.
- Chutes : courbe de puissance au-delà de 3 m, à recalibrer lors des tests, et portée de ce recalibrage sur les plafonds de puissance et sur le plafond 2 de `F_surcharge` ; tolérance numérique de la comparaison au seuil quand la hauteur équivalente est calculée ; combinaison de la vitesse héritée, de la surcharge et de la gravité (ordre, point d'application de `g/g0`, absence de double comptage) ; hauteur comptée pour un saut volontaire de plus d'un étage et pour un saut au même niveau en surcharge ; suite d'un saut exempté qui se poursuit en chute, si le support de réception cède ou si la destination est sans support ; réception de l'attaquant après un choc contre sa cible : réception exemptée, ou chute consécutive distincte avec vitesse résiduelle.
- Dégâts : `K_unités`, `K_obstacles` ; absorption d'énergie des planchers ; conversion de la résistance en énergie ; protections par zone et direction ; coefficients de santé et d'étourdissement ; pénalité d'étourdissement sur les Réactions.
- Chaîne de calcul : place de `min(M/80, 3)` contre le décor ; surcharge dans les collisions ; interaction des plafonds 60, 70 et 80 avec les bonus, la gravité et la hauteur majorée par la surcharge ; nature et normalisation du tirage de 50 à 150 % ; détail des deux arrondis ; limites numériques éventuelles ; double comptage de la gravité, de la vitesse et de la masse.
- Vitesse après un choc qui interrompt le saut, et vitesse résiduelle après la traversée d'une surface.
- Esquive : instant où la menace est « vue » ; `n` pour un impact à hauteur intermédiaire ; probabilité non entière ; algorithme des esquives en conflit.
- Repoussement : retombée verticale de l'attaquant au-dessus de la cible (RP-06).
- Événements : articulation de l'ordre FIFO des chutes avec la chronologie physique (clé d'ordre : identifiant croissant, Q4.4 ; voir EN-06) ; emplacement des cadavres ; collisions imbriquées et multi-cibles ; nombre maximal d'événements en chaîne.
- Décor : propriétés destructible ou indestructible, résistances initiales, unité des dégâts du terrain.
- Marche et TU : coûts des cases, capital et renouvellement des TU, visibilité, sous la responsabilité de `MEC-0001`.
- Décisions du 9 novembre 2026 et correctif du propriétaire (LOT-2F) : reprises ici par leurs identifiants, sans inscription propre.

Cette liste n'est pas exhaustive : tout ce que PE-01 à EN-10, avec leurs annotations, ne couvrent pas reste non décidé, comme tout paramètre non explicitement accepté.

### MEC-0003 — Marche sur terrain plat

**Fiche de périmètre restreint : premier incrément de la marche ordinaire. Après validation de la fiche complète par le propriétaire, elle n'autorise que l'implémentation et les tests du périmètre décrit ci-dessous. `MEC-0001` et `MEC-0002` restent reportées : cette fiche ne les accepte pas, ne les modifie pas et ne remplace aucune de leurs règles.**

| Champ | Valeur |
|---|---|
| Système | Combat tactique : marche ordinaire d'une seule unité, sur une carte à un seul niveau, au terrain plat. |
| Description | L'unité se déplace de case en case dans les huit directions, vers une destination choisie dans sa zone atteignable, en payant des TU et de l'énergie à chaque pas. C'est le premier incrément de la marche de `MEC-0001`, dont il applique les règles par renvoi. |
| Classe | `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ci-dessous. |
| Fonctionnement de référence et preuves | Règles de Bastion : sous-décisions inscrites de `MEC-0001`, citées par renvoi ; arbitrages du propriétaire du 21 novembre 2026, propres à cette fiche (A1 à A9), avec leur provenance au bloc « Arbitrages ». Aucun comportement d'OXCE n'est revendiqué, et rien n'est repris d'OXCE : ni code, ni données, ni assets (D4). |
| Changement demandé | Implémenter et tester dans `Bastion.Simulation` la marche décrite ci-dessous, et aucun autre comportement. |
| Décision du propriétaire | acceptée — pour le seul périmètre de cette fiche. Arbitrages du propriétaire du 21 novembre 2026 : A1 à A4 (message de 17:40:18 UTC) ; A5, A6 et A7, nommés B1, B2 et B4 dans le message de 17:52:05 UTC ; A8, nommé C1 dans le message de 18:51:09 UTC ; A9 (message de 20:06:43 UTC). Validation de la fiche complète : acceptée le 21 novembre 2026, sur réponse explicite « oui » du propriétaire à la question de l’orchestrateur « Valides-tu la fiche MEC-0003 v4 dans son ensemble, sous réserve de cette correction de provenance ? » (conversation Bastion du 21 novembre 2026). Cette décision ne s'étend ni à `MEC-0001` ni à `MEC-0002`, dont le statut est inchangé. |
| Périmètre autorisé | Le bloc « Périmètre » ci-dessous, et lui seul. |
| Éléments exclus | Le bloc « Hors périmètre » ci-dessous, et tout ce que cette fiche ne décrit pas. |
| Tests de référence | Aucun : la fiche ne revendique aucune fidélité à OXCE. |
| Tests de modification | T01 à T29 et T03b, ci-dessous. Aucun n'est écrit ni exécuté à la date de l'inscription. *(Annotation ajoutée le 22 novembre 2026 : texte historique conservé. Les 30 scénarios sont couverts par des tests écrits et réussis, dans `tests/Bastion.Simulation.Tests/Movement/`, exécutés avec succès par la CI de la PR #19 et par celle du commit de fusion. La dernière phrase de T13 a été corrigée le 21 novembre 2026 par l'avenant n° 1 au mandat d'implémentation. Détail : `docs/reviews/MEC-0003-IMPLEMENTATION-LOT1-2026-11-21.md`.)* |
| État d'implémentation | intégré — dans `main` par la PR #19, commit de fusion `eeebc57001cd73a1ff1b45375960dc9b99ae3281` (22 novembre 2026). État à la date de l'inscription : non commencé. Réserves ouvertes, au §8 du rapport d'exécution : RL-11, RL-13 et la limite de couverture de RL-01. |

#### Périmètre

- **Carte :**
  - un seul niveau, au terrain plat, avec un sol stable partout ;
  - des cases de largeur uniforme, paire, en millimètres (Q1.1) ;
  - toutes les cases et tous les obstacles sont connus. S6 et S7 restent applicables ; comme tout est connu, elles sont toujours satisfaites.
- **Obstacles :**
  - murs pleins, infranchissables et de pleine hauteur, placés sur les arêtes entre les cases. Leur épaisseur est configurable par type (Q1.3 ; 100 mm initialement, Q1.7) ; chaque mur est centré sur son arête (Q2.5) et s'étend d'un coin à l'autre ;
  - cases entièrement infranchissables ;
  - bords de la carte, traités comme des obstacles.
- **Unité :**
  - une seule unité, debout ;
  - son emprise est un rectangle configurable par type (Q1.2 ; profil initial : Q1.6), défini selon A8 : la **largeur** est perpendiculaire à la direction de face, la **profondeur** lui est parallèle et la **hauteur** est verticale. Dans ce périmètre, le contrôle se fait en plan (A2) ;
  - au repos, elle est orientée dans l'une des huit directions de pas ;
  - sa position initiale doit être admissible : aucun chevauchement avec un obstacle.
- **Ressources :**
  - l'unité dispose de TU et d'énergie courantes, données ;
  - il n'y a ni tour, ni récupération, ni surcharge.
- **Calculs :**
  - les dimensions configurées sont exprimées en millimètres entiers (R-5) ;
  - les calculs physiques ne sont pas limités systématiquement aux entiers (R-5). Leur méthode et leur précision numériques ne sont pas fixées par cette fiche : R-5 les laisse ouvertes ;
  - aucun hasard n'intervient.

#### Règles applicables, par renvoi à `MEC-0001`

Ces règles s'appliquent telles qu'elles sont inscrites dans `MEC-0001`, sans recopie. Aucune règle de cette fiche n'y déroge ; en cas de divergence apparente, la règle de `MEC-0001` s'applique et la divergence est signalée.

- **Directions et terrain :** S1 (huit directions) ; N1 (cases et murs entre les cases).
- **Coûts :** S2, Q3.1, Q3.2, Q3.7 à Q3.9, Q3.12 et Q3.13 ; facteur de terrain : A6.
  - Les coûts en TU et en énergie restent distincts : bases différentes (4 TU et 2 d'énergie initialement, Q3.7), chacune arrondie séparément (Q3.13).
  - Le multiplicateur d'énergie des diagonales reste propre, configurable et indépendant de celui des TU (Q3.2 ; 1,5 avec arrondi supérieur initialement, Q3.9). Le multiplicateur des TU de S2 est inchangé.
- **Diagonales :** S3, N2, ARB-A et G1. Le pas diagonal est admis si l'un des deux passages orthogonaux est praticable, et refusé sinon. Il reste un seul pas, facturé une fois.
- **Ressources et zone :** G3 et Z1. Un pas n'est réalisable que si les TU et l'énergie suffisent. La zone atteignable se calcule avec les deux ressources et les informations connues ; une destination hors zone n'est pas sélectionnable.
- **Chemin :** G4 et Q4.16 (résumé, niveau [CIT]) : TU minimales, puis énergie minimale, puis départage par l'ordre des suites de directions N, NE, E, SE, S, SW, W, NW.
- **Exécution :** Q3.4, M-05 et Q4.21 (résumé, niveau [CIT]).
- **Orientation :** Q4.17 (résumé, niveau [CIT]). L'unité s'oriente vers le pas engagé, sans supplément de TU ni d'énergie, et le volume balayé par la rotation est contrôlé (A5, A7).
- **Collisions :** Q4.2 (résumé, niveau [CIT]) ; Q1.2, R-8 et B3. Le contact ne bloque pas ; le chevauchement intérieur est interdit. Le même volume physique vaut pour les deux mécaniques.

#### Arbitrages propres à `MEC-0003`

Ils valent pour le seul périmètre de cette fiche. Ils ne modifient pas `MEC-0001`, où les points correspondants restent ouverts ou non validés.

**Provenance :** les arbitrages A1 à A9 reprennent les formulations proposées par l’orchestrateur et expressément validées par le propriétaire le 21 novembre 2026. Les citations reproduisent les instructions transmises à Claude Code. Leur approbation résulte des réponses explicites du propriétaire dans la conversation. Les horodatages ci-dessous sont ceux rapportés par Claude Code dans son journal de session ; ils n’établissent pas que le propriétaire a rédigé les formulations citées. Le reste est la formulation détaillée de la préparation, confirmée par la validation de la fiche complète.
- Message de 17:40:18 UTC : « unité centrée dans sa case » (A1) ; « diagonale en L, avec contrôle du volume physique réel » (A2) ; « priorité N, E, S, W entre deux passages praticables » (A3) ; « restrictions de périmètre acceptées par le propriétaire » (A4).
- Message de 17:52:05 UTC, où ces arbitrages sont nommés B1, B2 et B4 : « contrôle du volume rectangulaire réel balayé par les rotations » (B1, ici A5) ; « facteur de terrain commun aux TU et à l'énergie pour la configuration initiale, sans supprimer leurs coûts distincts ni le multiplicateur énergétique indépendant des diagonales » (B2, ici A6) ; règle du demi-tour (B4, ici A7), citée ci-dessous. Le même message demande, sous le nom B3, de conserver une provenance fidèle : c'est l'objet du présent bloc.
- Message de 18:51:09 UTC, où cet arbitrage est nommé C1 : « Largeur perpendiculaire à la direction de face. » ; « Profondeur parallèle à la direction de face. » ; « Hauteur verticale. » (C1, ici A8).
- Message de 20:06:43 UTC : règle A9, citée ci-dessous.
- Les numéros A5 à A8 évitent la confusion avec la décision B3 de `MEC-0001` (géométrie commune), citée ailleurs dans cette fiche.

- **A1 — Unité centrée.** Au repos, l'emprise de l'unité est centrée sur le centre de sa case et orientée selon son orientation. *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte historique conservé. **Modifiée** pour les unités couchées par la décision du propriétaire du 12 décembre 2026, message de 19:13:14 UTC (`MEC-0007`, en tête de fiche et section 6) : « Ancrage du personnage couché par la tête, avec extension du corps vers l'arrière, pour les personnages conscients, inconscients et morts. » Toute unité est ancrée sur sa case de référence, dont le centre est le pivot de ses rotations. Debout et agenouillée, son emprise reste centrée sur ce centre. Couchée, consciente, inconsciente ou morte, sa tête est sur la case de référence et son corps s'étend vers l'arrière : le centre de l'emprise est décalé du centre de la case, le long de la face, d'une valeur propre au volume (−750 mm pour le gabarit de 600 × 1 800 × 500 mm), strictement inférieure en valeur absolue à la demi-profondeur. Les cases du personnage sont la case de référence et, couché, la case arrière, voisine opposée à sa face ; elles servent à la lecture et à la désignation, et les règles jugent le volume réel. La marche de cette fiche, réservée aux unités debout, n'est pas concernée ; les constats géométriques ci-dessous supposent une emprise centrée.)*
- **A2 — Diagonale en L, avec contrôle du volume physique réel.**
  - Un pas diagonal suit un trajet en L : du centre de la case de départ au centre de la case intermédiaire de l'un des deux passages orthogonaux, puis au centre de la case d'arrivée. Il reste un seul pas diagonal, facturé une fois (S2, G1).
  - Un pas orthogonal est une translation rectiligne de centre à centre.
  - Pendant le pas, l'unité est orientée vers le pas engagé (Q4.17). Le contrôle porte sur le volume physique réel balayé, c'est-à-dire l'emprise rectangulaire orientée de l'unité le long du trajet. Aucune enveloppe ne lui est substituée (B3-04). *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Vaut pour la marche, que `MEC-0003` gouverne toujours ; la reptation de `MEC-0009` suit les trajets de A2 et A3 en conservant son orientation (M9-C03). (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*
  - Un passage est praticable si ce volume ne chevauche ni un mur, ni une case infranchissable, ni un bord de la carte.
  - Le contrôle se fait en plan : dans ce périmètre, les obstacles sont de pleine hauteur et le terrain est plat.
- **A3 — Priorité entre deux passages praticables : N, puis E, puis S, puis W.** Quand les deux passages d'un pas diagonal sont praticables, l'unité emprunte celui dont la direction vient en premier dans cet ordre :
  - NE et NW : passage N ;
  - SE : passage E ;
  - SW : passage S.

  Quand un seul passage est praticable, l'unité l'emprunte. A3 ne reprend pas la formulation non validée PNV-7 (« X puis Y »).
- **A4 — Restrictions de périmètre acceptées.**
  - (a) Obstacles limités à ceux du bloc « Périmètre ».
  - (b) Une seule unité, debout.
  - (c) Facteur de terrain commun aux deux ressources : voir A6.
  - (d) **Dans cette tranche seulement**, une configuration où un pas pourrait coûter 0 TU est refusée. Les règles générales de `MEC-0001` ne sont pas modifiées : les cycles gratuits et la terminaison de la recherche y restent ouverts.
  - (e) **Exécution atomique d'un pas, seulement dans les scénarios sans événement physique pendant ce pas.** Le pas est alors vérifié, débité et achevé d'un bloc. Cela ne fixe ni l'instant de l'engagement ni les phases d'un pas, qui restent ouverts dans `MEC-0001`, et cela ne s'applique à aucun scénario comportant un événement physique.
  - (f) Ni tour, ni récupération, ni surcharge.
  - (g) Une modification de la carte entre le calcul du chemin et son exécution n'est admise que dans les tests, pour vérifier Q3.4, M-05 et Q4.21.
- **A5 — Rotation : contrôle du volume rectangulaire réel balayé** (B1).
  - Avant un pas qui change l'orientation, la rotation se fait au centre de la case de départ.
  - Le contrôle porte sur toute la surface balayée par l'emprise rectangulaire réelle pendant la rotation, et non sur une enveloppe.
  - Pour une rotation de 45°, 90° ou 135°, l'unité tourne du côté le plus court.
- **A6 — Facteur de terrain** (B2).
  - Chaque type de terrain a un facteur unique, commun aux TU et à l'énergie. Il multiplie la base de chaque ressource, et chaque résultat est arrondi séparément (Q3.13). Les coûts en TU et en énergie restent donc distincts.
  - Le multiplicateur d'énergie des diagonales reste indépendant (Q3.2).
  - Les trois catégories initiales sont celles de Q3.8.
- **A7 — Demi-tour de 180°** (B4). Règle validée par le propriétaire, citée telle quelle :
  - « Priorité au sens horaire. »
  - « Si ce sens est physiquement bloqué, essayer le sens antihoraire. »
  - « Refuser le pas uniquement lorsque les deux sens sont impraticables. »
  - « Contrôler le volume rectangulaire réel pendant toute la rotation. »
- **A8 — Orientation de l'emprise** (C1). Règle validée par le propriétaire, citée telle quelle :
  - « Largeur perpendiculaire à la direction de face. »
  - « Profondeur parallèle à la direction de face. »
  - « Hauteur verticale. »
- **A9 — Échec d'un pas.** Règle validée par le propriétaire, citée telle quelle :
  - « tous les contrôles de rotation, de passage et de ressources sont effectués avant de modifier l'état de l'unité. »
  - « Si le pas est refusé, sa position, son orientation, ses TU et son énergie restent inchangées. »
  - « Les pas précédemment exécutés conservent leurs effets et leurs coûts. »

**Constats géométriques, sans valeur de règle.** Ce ne sont que des conséquences d'A1, A5 et A7, pour une emprise rectangulaire, donc symétrique par rapport à son centre, et centrée :
- tourner du côté le plus long balaie toujours au moins la surface du côté le plus court. Pour une rotation de moins de 180°, l'autre côté ne peut donc jamais réussir là où le plus court échoue ;
- les deux sens d'un demi-tour balaient exactement la même surface : celle du disque de rayon égal à la demi-diagonale de l'emprise. Le repli antihoraire de A7 ne change donc jamais le résultat dans ce périmètre. Il est conservé tel quel, et testé par T29.

#### Exécution d'un ordre

L'ordre porte sur une destination de la zone atteignable ; le chemin est choisi selon G4 et Q4.16. Chaque pas se déroule ainsi (A9) :
1. **Contrôles, sans aucune modification de l'état de l'unité :**
   - rotation vers le pas, si l'orientation change : volume rectangulaire réel balayé (Q4.17, A5, A7) ;
   - passage et volume le long du trajet (G1, A2, A3) ;
   - coût réel du pas, et ressources : les TU et l'énergie doivent suffire (Q3.13, A6, M-05, G3).
2. **Si tous les contrôles réussissent :** rotation, débit des deux ressources et déplacement, d'un seul bloc (A4 e).
3. **Si un contrôle échoue :** le pas est refusé.
   - La position, l'orientation, les TU et l'énergie de l'unité restent inchangées (A9).
   - L'ordre s'arrête avant ce pas, sans nouveau calcul de chemin (Q3.4, Q4.21).
   - Les pas déjà exécutés conservent leurs effets et leurs coûts (A9, Q3.4).

Le résultat d'un pas indique le sens de la rotation, le passage emprunté et, en cas d'arrêt, le motif.

#### Hors périmètre

Ces sujets restent régis par `MEC-0001` et `MEC-0002`. Ils ne sont ni abandonnés ni modifiés :
- plusieurs niveaux, ressauts, escaliers, rampes, échelles et ascenseurs ;
- portes ;
- autres unités et corps, et donc S10, ARB-B et G2 ;
- terrain inconnu et découvertes ;
- tours, récupération et surcharge ;
- postures autres que debout ;
- réactions et surveillance ;
- événements physiques, sauts, chutes et collisions de `MEC-0002` ;
- interface.

#### Tests de comportement

**Notation des tests :**
- repère : (colonne, ligne) ; N = ligne − 1 ; E = colonne + 1. C'est une notation de test, non une règle ;
- emprise : « largeur × profondeur », selon A8 : largeur perpendiculaire à la direction de face, profondeur parallèle à celle-ci ;
- sauf mention contraire : case de 1 500 mm, mur de 100 mm, unité de 600 × 600 mm, unité placée au centre (0, 0) de sa case ;
- « vérifié » signifie : calculé par un script de préparation, hors du dépôt ;
- les cas de contact (T12, T28) sont alignés sur les axes : le contact y tombe exactement sur des millimètres entiers.

| N° | Situation | Résultat attendu | Fondement | État |
|---|---|---|---|---|
| T01 | Pas orthogonal, terrain normal | 4 TU, 2 d'énergie | Q3.7 | vérifié |
| T02 | Pas diagonal, terrain normal | 6 TU, 3 d'énergie | S2, Q3.9, Q3.13 | vérifié |
| T03 | Arrivée en terrain difficile, puis très difficile | orthogonal 6/3, diagonal 9/5 ; puis 8/4 et 12/6 | Q3.8, Q3.13 | vérifié |
| T03b | Terrain configuré avec un facteur commun de 125 % ; puis multiplicateur d'énergie des diagonales configuré à 2 | orthogonal 5 TU / 3 d'énergie, diagonal 7 / 5 ; puis diagonal 7 / 6, les TU étant inchangées | A6, Q3.2, Q3.13, S2 | calcul direct |
| T04 | Pas d'un terrain difficile vers un terrain normal | 4/2 : seul compte le terrain d'arrivée | S2 | vérifié |
| T05 | Unité en (2,2), sans obstacle ; 8 TU et 100 d'énergie, puis 8 TU et 3 d'énergie | 12 cases atteignables (les 8 voisines et les 4 cases à deux pas en ligne droite) ; puis les 8 voisines | Z1, G3 | vérifié |
| T06 | Ordre vers une case hors zone | refus ; ni débit ni déplacement | Z1 | règle inscrite |
| T07 | Départ (0,1), arrivée (2,0) ; cases (1,0) et (1,1) en terrain configuré à +25 % | [E, NE] (11 TU, 6 d'énergie), et non [NE, E] (11, 7) | G4, A6 | vérifié |
| T08 | Départ (0,1), arrivée (1,0) ; multiplicateur d'énergie des diagonales configuré à 3 | avec 5 d'énergie : [N, E] (8, 4) ; avec 6 d'énergie : [NE] (6, 6) | G3, G4, Q3.2 | vérifié |
| T09 | Départ (0,1), arrivée (2,0), terrain normal | [NE, E] (10, 5), préféré à [E, NE], de même coût | Q4.16 | vérifié |
| T10 | Diagonale NE : murs sur les arêtes nord et est de la case de départ ; puis sur l'arête nord seulement | refusée ; puis admise par le passage E, au coût d'un seul pas diagonal | S3, N2, G1, A2 | découle des règles |
| T11 | Diagonale NE : case N infranchissable, et mur entre la case E et la case d'arrivée | refusée : aucun passage n'est praticable | ARB-A, G1, A2 | découle des règles |
| T12 | Couloir nord-sud (murs à l'ouest et à l'est de la case, faces à ± 700 mm) ; unité de 1 400 × 600 mm (largeur 1 400, profondeur 600) orientée N | repos et pas N admis : la largeur de 1 400 mm touche les deux murs, sans chevauchement | Q4.2, A1, A2, A8 | vérifié |
| T13 | Carte de 5 colonnes × 6 lignes, dont seule la case (3,1) est infranchissable ; unité de 1 600 × 1 600 mm orientée N en (2,4), position initiale admissible ; deux pas N exécutés un par un | 1er pas vers (2,3) admis, bien que le volume dépasse la case. 2e pas vers (2,2) refusé : l'emprise y chevaucherait la case (3,1), voisine en diagonale. L'unité reste en (2,3), orientée N, ses ressources n'étant diminuées que du 1er pas, 4 TU et 2 d'énergie (A9). La case (2,2) reste toutefois dans la zone atteignable : le chemin retenu est [NE, NW], pour 12 TU et 6 d'énergie ; l'unité y arrive orientée NW, et son emprise ne chevauche alors pas la case (3,1). | Q1.2, Z1, A1, A2, A9 | vérifié |
| T14 | Couloir nord-sud ; unité de 1 300 × 1 300 mm orientée N | pas N admis ; un pas qui exige une rotation, de 45° ou plus, est refusé | Q4.17, A5 | vérifié pour 45° |
| T15 | Exécution d'un chemin de trois pas | ressources diminuées du coût de chaque pas ; position finale correcte ; orientation finale = direction du dernier pas | G3, Q3.4, Q4.17 | règles inscrites |
| T16 | Chemin calculé, puis terrain du 2e pas rendu difficile, coût encore payable | pas exécuté et débité au coût réel | M-05, A4 (g) | découle des règles |
| T17 | Carte de 3 × 2 ; unité de 600 × 600 mm orientée N en (0,1), avec 10 TU et 100 d'énergie ; chemin [E, E] calculé vers (2,1), terrain normal ; puis la case (2,1) devient très difficile | 1er pas exécuté : unité en (1,1), orientée E, 6 TU et 98 d'énergie. 2e pas refusé, car son coût réel est de 8 TU pour 6 disponibles : l'unité reste en (1,1), orientée E, avec 6 TU et 98 d'énergie ; aucun nouveau calcul de chemin | Q3.4, M-05, Q4.21, A4 (g), A9 | vérifié |
| T18 | Même carte et même état, deux calculs | même zone, même chemin, même passage, même sens de rotation | G4, A3, A7 | découle des règles |
| T19 | Configurations invalides : largeur de case impaire ; dimension non entière ; pas à 0 TU ; position initiale en chevauchement | refusées, avec un message explicite | Q1.1, R-5, Q1.2, A4 (d) | découle des règles |
| T20 | NE, les deux passages praticables | passage N | A3 | découle de A3 |
| T21 | SE, les deux passages praticables | passage E | A3 | découle de A3 |
| T22 | SW, puis NW, les deux passages praticables | passage S, puis passage N | A3 | découle de A3 |
| T23 | NE, passage N traversé par un mur | passage E | G1, A3 | découle de A3 |
| T24 | Carte de 3 × 3 ; unité de 600 × 600 mm orientée N en (1,1), un mur sur l'arête est de (1,1) ; pas E | refusé : la rotation N → E serait libre, mais la translation traverse le mur. L'unité reste en (1,1), orientée N, car la rotation n'est pas appliquée ; TU et énergie inchangées | N1, Q3.12, A2, A9 | vérifié |
| T25 | Unité de 1 400 × 200 mm (largeur 1 400, profondeur 200) orientée N ; un seul mur, sur l'arête nord de sa case ; pas NE | rotation N → NE admise : le rectangle atteint au plus 800/√2 ≈ 565,69 mm vers le nord, pour une face du mur à 700 mm. Pas admis par le passage E, le passage N traversant le mur. Le disque circonscrit (rayon √(700² + 100²) ≈ 707,11 mm) l'aurait refusé : le cas départage le rectangle et le disque | A5, A2, A3, A8 | vérifié |
| T26 | Unité de 200 × 1 400 mm (largeur 200, profondeur 1 400) orientée N ; un seul mur, sur l'arête est de sa case ; pas NE | rotation admise : le rectangle atteint au plus ≈ 565,69 mm vers l'est, pour une face du mur à 700 mm, mais ≈ 707,11 mm vers le nord, où il n'y a pas de mur. Pas admis par le passage N (priorité A3 ; le passage E traverse le mur). Le disque l'aurait refusé | A5, A2, A3, A8 | vérifié |
| T27 | Unité de 600 × 600 mm orientée N, terrain libre ; pas S | demi-tour dans le sens horaire, puis pas exécuté au coût d'un pas orthogonal ; le résultat indique « horaire » | A7, Q4.17 | vérifié |
| T28 | Couloir nord-sud ; unité de 1 400 × 200 mm (largeur 1 400, profondeur 200) orientée N ; pas S | au repos, la largeur de 1 400 mm touche les deux murs sans chevauchement. Sens horaire bloqué : le rectangle atteint ≈ 707,11 mm vers l'est, pour une face du mur à 700 mm. Sens antihoraire bloqué aussi. Pas refusé : position, orientation, TU et énergie inchangées | A7, A8, A9 | vérifié |
| T29 | Choix du sens d'un demi-tour, procédure testée seule, avec les quatre combinaisons « horaire libre ou bloqué » × « antihoraire libre ou bloqué » | horaire s'il est libre ; sinon antihoraire s'il est libre ; sinon refus | A7 | règle validée ; le cas « horaire bloqué, antihoraire libre » n'est pas constructible sur une carte de ce périmètre |

### MEC-0004 — Gestion élémentaire des tours et récupération des ressources

**Fiche de périmètre restreint : `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche. MEC-0001 et MEC-0002 conservent leur statut reporté. MEC-0003 reste inchangée. La validation fonctionnelle de MEC-0004 ne vaut pas autorisation générale de modification du dépôt.**

**Provenance :** MEC-0004 v1.1, complétée par les trois précisions proposées par l'orchestrateur dans MEC-0004 v1.2, puis validée intégralement par le propriétaire le 23 novembre 2026, en réponse à la question « Validez-vous MEC-0004 v1.2 dans son ensemble ? » par « oui ».

Le texte consolidé de la v1.2 précise : « Ce document consolide les règles acceptées. Il n'est pas une nouvelle proposition de gameplay. »

Adaptations à l'inscription, sans changement de fond : les sections numérotées 2 à 7 reprennent mot pour mot celles du texte consolidé de la v1.2, aux niveaux de titres près ; l'en-tête en gras assemble des phrases de ce texte (ligne « Classe » du tableau, fin de la section 2, dernière phrase de la section 8) ; dans la ligne « Décision du propriétaire », le premier mot est écrit « acceptée », à la forme du gabarit du registre, et la preuve de validation est ajoutée. La section 8 de ce texte, qui décrit les étapes d'autorisation, n'est pas reprise ici ; son étape 4 prévoit une « Autorisation distincte d'implémentation. »

| Champ | Valeur |
|---|---|
| Système | Combat tactique : gestion élémentaire des tours d'une seule unité. |
| Description | Une commande explicite termine le tour, récupère les TU et l'énergie et incrémente le compteur de tours. |
| Classe | `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche. |
| Fonctionnement de référence et preuves | Règles propres à Bastion. Renvoi à ARB-D, Q3.6, Q4.6 et Q3.14 de MEC-0001. Aucun comportement ni fidélité à OXCE revendiqué. |
| Changement demandé | Introduire la mécanique restreinte décrite ci-dessous, sans modifier MEC-0003. |
| Décision du propriétaire | acceptée le 23 novembre 2026 : validation explicite de MEC-0004 v1.2 dans son ensemble, comprenant la fiche v1.1 et ses trois précisions finales. Preuve : réponse « oui » du propriétaire à la question « Validez-vous MEC-0004 v1.2 dans son ensemble ? », déclarée au §1 du mandat d'inscription (`docs/mandates/BASTION-MANDAT-LOT-1G-A-INSCRIPTION-MEC-0004-transcription.md`) et dans le texte consolidé de la v1.2, transmis par le propriétaire le 24 novembre 2026 et reproduit à l'annexe A de `docs/reviews/LOT-1G-A-INSCRIPTION-MEC-0004.md`. L'échange d'origine n'est pas dans le dépôt. |
| Périmètre autorisé | Uniquement le fonctionnement décrit dans les sections 2 à 4. |
| Éléments exclus | Section 5 et tout comportement non décrit dans cette fiche. |
| Tests de référence | Aucun : aucune fidélité à OXCE revendiquée. |
| Tests de modification | T01 à T16, définis à la section 6, non encore implémentés. *(Annotation ajoutée le 25 novembre 2026 : texte historique conservé, qui décrit l'état à la date de l'inscription. Les seize scénarios T01 à T16 sont désormais couverts : T01 à T09, T14 et T15 par les 19 tests xUnit du moteur, dans `tests/Bastion.Simulation.Tests/Turns/` ; T05, T10 à T12 et T16 par 54 nouveaux contrôles du contrôle fumée Godot, dans `src/Bastion.Client.Godot/SmokeTest.cs` ; T13, l'absence de régression, par les 46 tests .NET et les 66 contrôles fumée antérieurs, inchangés. La CI de la PR #26 a exécuté avec succès 65 tests .NET et 120 contrôles fumée. Détail : `docs/reviews/LOT-1G-IMPLEMENTATION-MEC-0004.md`.)* |
| État d'implémentation | intégré — dans main par la PR #26, commit de fusion b4e2a4793dd1101ff4b81e6ad404613ec7671838 (25 novembre 2026). État à la date de l'inscription : non commencé. Vérifications automatisées : la CI de la PR #26 (ligne « Tests de modification »). Essais manuels sous macOS, distincts de ces vérifications : sept contrôles du prototype du lot 1G (scénario 4, anciens scénarios et fenêtre), déclarés satisfaisants par le propriétaire le 25 novembre 2026. C'est une déclaration du propriétaire, non reproduite de façon indépendante. Détail : `docs/reviews/LOT-1H-CLOTURE-MEC-0004.md`. |

#### 2. Portée des décisions existantes

MEC-0004 applique par renvoi certaines sous-décisions de MEC-0001, sans valider MEC-0001 dans son ensemble.

Les décisions existantes sont :

- **ARB-D :** récupération des TU par addition du solde et du montant récupéré, avec plafonnement.
- **Q3.6 :** énergie disposant d'une réserve maximale et d'une récupération distinctes de celles des TU.
- **Q4.6 :** profil initial de test configurable de 60 TU maximales, 60 TU récupérées par tour, 100 points d'énergie maximale et 20 récupérés par tour.
- **Q3.14 :** facteur de surcharge égal à 1 lorsque la charge est nulle.

La formule de récupération de l'énergie par addition plafonnée est une **nouvelle décision de MEC-0004**, et non une formule précédemment fixée par MEC-0001.

##### Surcharge

MEC-0004 ne modélise aucune charge portée. Le facteur de surcharge est donc neutre (1), conformément au cas sans charge prévu par Q3.14.

La récupération des TU utilise ainsi la formule d'ARB-D sans réduction supplémentaire.

Aucune règle de surcharge n'est implémentée.

MEC-0001 et MEC-0002 conservent leur statut reporté. MEC-0003 reste inchangée.

#### 3. Fonctionnement

##### 3.1. Ressources

Profil initial de test :

| Paramètre | Valeur |
|---|---:|
| TU maximales | 60 |
| Récupération de TU par tour | 60 |
| Énergie maximale | 100 |
| Récupération d'énergie par tour | 20 |

Les quatre paramètres sont configurables. Ces valeurs ne constituent pas l'équilibrage définitif du jeu.

**TU après récupération :**

`TU suivantes = min(TU courantes + récupération TU, TU maximales)`

**Énergie après récupération :**

`Énergie suivante = min(énergie courante + récupération énergie, énergie maximale)`

La récupération est indépendante pour les deux ressources.

##### 3.2. Validation des paramètres

- Les plafonds sont strictement positifs.
- Les récupérations sont positives ou nulles.
- Une récupération supérieure au plafond est autorisée.
- Les ressources courantes doivent être comprises entre zéro et leur plafond respectif, bornes incluses.
- Les valeurs négatives sont refusées.
- Un état initial dépassant un plafond est refusé, sans réduction silencieuse.
- Un état initial exactement égal aux plafonds est accepté.

Ces contrôles appartiennent au nouveau système de tours.

Ils ne modifient pas les règles existantes de création des états de MEC-0003, notamment `MovementModel.CreateState`.

##### 3.3. Déroulement d'un tour

1. L'unité commence au tour numéro 1.
2. Le joueur peut déplacer l'unité selon MEC-0003.
3. Le joueur déclenche explicitement « Fin de tour ».
4. Le moteur applique les deux récupérations.
5. Le numéro de tour augmente de 1.
6. La position et l'orientation de l'unité restent inchangées.
7. Le joueur peut de nouveau déplacer l'unité.

La fin de tour est autorisée même si aucune action n'a été effectuée ou si les deux ressources sont déjà à leur maximum.

Aucune fin de tour automatique n'est introduite.

##### 3.4. Conservation des informations affichées

Après une fin de tour :

- Le chemin du dernier ordre de déplacement est conservé.
- Le dernier résultat est remplacé par un message indiquant la fin du tour et la récupération effectuée.
- Le compteur de tours est actualisé.
- Les ressources affichées correspondent au nouvel état.

La fin de tour n'est pas un nouvel ordre de déplacement.

La touche R efface le chemin et restaure le message initial du scénario.

#### 4. Prototype Godot — Scénario 4

Les scénarios 1, 2 et 3 restent inchangés.

##### Configuration

- Carte identique à celle du scénario 1.
- Une seule unité.
- Position initiale : (1,4).
- Orientation initiale : nord.
- TU initiales : 12.
- Énergie initiale : 35.
- Tour initial : 1.

##### Commandes

**Touche 4 :**

Charge le scénario 4 dans son état initial.

Appuyer sur 4 lorsque le scénario 4 est déjà actif provoque également une réinitialisation complète.

Sur clavier AZERTY, la position physique de la touche 4 est reconnue, notamment lorsque son libellé est une apostrophe.

**Touche T :**

Termine le tour dans le scénario 4.

Elle est sans effet dans les scénarios 1, 2 et 3.

**Touche R :**

Réinitialise le scénario courant.

Dans le scénario 4, elle restaure :
- le tour 1 ;
- les 12 TU ;
- les 35 points d'énergie ;
- la position initiale ;
- l'orientation initiale ;
- le chemin initial effacé ;
- le message initial.

##### Affichage

Le panneau du scénario 4 présente le numéro de tour, les ressources, les commandes et le dernier résultat.

Le compteur de tours ne s'affiche que dans le scénario 4.

Le chemin affiché est celui du dernier déplacement exécuté par le moteur, conservé conformément à la section 3.4.

Les règles de récupération appartiennent exclusivement à `Bastion.Simulation`. Le client Godot transmet les commandes et affiche les résultats.

#### 5. Hors périmètre

Ne pas introduire :

- plusieurs unités ;
- adversaires ou intelligence artificielle ;
- alternance entre camps ou phases ennemies ;
- combats, réactions ou surveillance ;
- gestion de l'initiative ;
- inventaire, équipements et surcharge ;
- récupération conditionnelle au repos ;
- limite temporelle des tours ;
- animation ou interface définitive ;
- modification des règles de marche de MEC-0003 ;
- implémentation générale de MEC-0001 ou MEC-0002.

Tout comportement non explicitement décrit dans la présente fiche est hors périmètre.

#### 6. Tests de comportement

Les tests suivants sont définis et acceptés, mais ne sont pas encore implémentés.

| ID | Situation | Résultat attendu |
|---|---|---|
| T01 | Tour 1, 12 TU, 35 énergie ; fin de tour | Tour 2, 60 TU, 55 énergie |
| T02 | Tour 2, 60 TU, 55 énergie ; fin de tour sans déplacement | Tour 3, 60 TU, 75 énergie |
| T03 | 58 TU, 95 énergie ; fin de tour | 60 TU, 100 énergie |
| T04 | Fin de tour sans déplacement | Compteur augmenté de 1 |
| T05 | Fin de tour après déplacement | Position et orientation conservées |
| T06 | Maximum TU 40, récupération TU 25 ; maximum énergie 30, récupération énergie 10 ; ressources courantes 12 TU, 15 énergie | 37 TU, 25 énergie |
| T07 | Récupération supérieure au plafond | Résultat plafonné |
| T08 | Récupération égale à zéro | Ressource inchangée |
| T09 | Paramètre négatif, plafond nul ou état initial hors plafond | Rejet explicite, sans modification d'état |
| T10 | Touche T dans les scénarios 1 à 3 | Aucun effet |
| T11 | Touche R ou 4 dans le scénario 4 | Réinitialisation complète |
| T12 | Touche 4 simulée avec un clavier AZERTY | Scénario 4 chargé |
| T13 | Scénarios 1 à 3 et contrôles existants | Aucune régression |
| T14 | 60 TU, 100 énergie ; fin de tour | Ressources inchangées, compteur +1 |
| T15 | État initial exactement aux plafonds | Accepté |
| T16 | Fin de tour après déplacement | Chemin conservé, message du dernier résultat actualisé |

#### 7. Architecture et qualité

Prescriptions destinées au futur mandat d'implémentation :

- La logique des tours appartient à `Bastion.Simulation`.
- Le moteur ne dépend pas de Godot.
- Les états restent immuables.
- Le client Godot ne recalcule pas les ressources.
- Les fonctionnalités existantes sont réutilisées.
- Aucune dépendance, abstraction ou framework supplémentaire sans justification.
- Les tests unitaires, les contrôles fumée et une relecture indépendante accompagnent l'implémentation.

La présente fiche ne demande pas encore d'écrire ce code.

### MEC-0005 — Plusieurs unités et alternance des camps

**Fiche de proposition documentaire — `MODIFICATION-PROPOSEE`, décision globale `reportée` ; aucun gameplay autorisé.**

| Champ | Valeur |
|---|---|
| Système | Combat tactique : état de bataille multi-unités, camps et phases, ressources, occupation et connaissance. |
| Description | Trois camps Joueur/Hostile/Neutre possèdent chacun une phase ; unités à états et ressources individuels, sélection libre, occupation contrôlée sur état réel lors des pas. |
| Classe | `MODIFICATION-PROPOSEE` |
| Fonctionnement de référence et preuves | Conception Bastion : formulations QO-01..17 et A-1..A-10.6 **du dossier v0.4 ratifiées comme nouvelle base documentaire par B-1 le 29 novembre 2026, selon une transcription attribuée au propriétaire**, sans preuve rétroactive des messages historiques ; compléments B-2..B-8 validés le même jour (`docs/reviews/LOT-1K/01-DECISIONS-PROVENANCE.md`, `docs/reviews/LOT-1K/06-ARBITRAGES-COMPLEMENTAIRES.md`, `docs/reviews/LOT-1K/11-ARBITRAGES-B1-B8-VALIDES.md` et transcription attribuée au propriétaire de B-1..B-8 (confirmation reçue directement par Claude Code à 11:23:38 UTC selon la relecture v0.6 ; lien précis avec l’archive encore contextuel)). Historique Q1-B non vérifiable ; aucune fidélité à OXCE revendiquée. MEC-0001 à MEC-0004 citées par renvoi et sans modifier leurs statuts. |
| Changement demandé | Préparer le modèle distinct MEC-0005, ses règles de phase, sélection et ressources, occupation multi-unités, découvertes et contrôle physique, avec équivalence mono-unité applicable MEC-0003. |
| Décision du propriétaire | **reportée** — les sous-décisions QO/A ont été ratifiées comme base documentaire par B-1 ; les arbitrages B-1 à B-8 ont reçu une confirmation expresse du propriétaire le **29 novembre 2026 à 11:23:38 UTC**, selon le rapport de relecture indépendant v0.6 et la relecture ciblée v0.7. Pièces historiques **hors dépôt et non publiées** : `sources/VALIDATION-B1-B8-2026-11-29.md` (transcription de l’orchestrateur) et `sources/PROVENANCE-CONFIRMATION-B-V06.md` (limites du rattachement). Le texte adopté de B-1 à B-8 est également consigné dans `docs/reviews/LOT-1K/11-ARBITRAGES-B1-B8-VALIDES.md`. **La fiche globale MEC-0005 n’est pas acceptée. Son inscription documentaire en statut reporté a été expressément autorisée le 29 novembre 2026 par le propriétaire (mandat de publication documentaire LOT-1K v1.0), sans autorisation d’implémentation.** |
| Périmètre autorisé | **Aucun changement de gameplay.** La présente inscription documentaire n'autorise aucune implémentation, modification de code ou de tests exécutables. |
| Éléments exclus | Voir §6 ; exclusions limitées au premier incrément, sans abrogation des règles existantes. |
| Tests de référence | Aucun test de fidélité à OXCE ; MEC-0003/MEC-0004 sont références de non-régression de leurs périmètres. |
| Tests de modification | `docs/reviews/LOT-1K/04-MATRICE-TESTS-PREVISIONNELS.md` : critères documentaires seulement, non écrits dans le moteur, non exécutés. |
| État d'implémentation | `non commencé` |

#### 1. Domaine et états

- Camps **Joueur → Hostile → Neutre**, ordre fixe de phases ; tour = cycle complet, incrément du numéro au retour Joueur (QO-01/02).
- Unité : identifiant unique, camp, position/orientation, ressources individuelles `MaxTu`, `TuRecovery`, `MaxEnergy`, `EnergyRecovery` et soldes, état parmi **consciente apte**, **consciente inapte**, **inconsciente**, **morte**, dimensions physiques par type/posture (QO-08/10/11, A-10.6).
- **Aptitude indépendante de l'épuisement :** 0 TU/énergie ne signifie pas inapte ; seule une incapacité explicite empêche un ordre tactique actif (A-2).
- Relations entre camps définies par scénario, indépendamment des phases et fixes durant le premier incrément (QO-14). Le nom « Neutre » ne fixe pas à lui seul chaque relation.
- Etat de bataille distinct de MEC-0004 `TurnState` et scénario 4 ; architecture API, immutabilité, sérialisation et stockage de la sélection restent **propositions techniques** et non décisions acceptées (QO-15).

#### 2. Validation et initialisation

1. **Avant création** : vérifier atomiquement unicité des identifiants, trois camps, appartenance, paramètres/soldes de ressources dans leurs bornes, états tactiques, positions/emprises/occupations admissibles, et provenance autorisée des connaissances initiales. Toute incohérence refuse la création entière avec explication, sans correction silencieuse ni état partiel (A-10.6).
2. Contact de surfaces admissible, chevauchement intérieur interdit entre unités conscientes ; ARB-B pour marche ordinaire et exception transitoire G2 conservés dans leur portée. **Un état initial comportant une cohabitation consciente exceptionnellement issue de G2 est également refusé au premier incrément**, même si son origine antérieure était légitime (B-5). Cela n’abroge ni G2 pour les futurs réveils ni ARB-B pour les corps morts/inconscients.
3. L'absence d'unités aptes ne rend **pas** l'état initial invalide, même si les trois camps sont concernés (A-10.3).
4. Après création, bataille au **tour 1, phase Joueur**. Aucune récupération ne s'effectue à la création ; la première entrée dans chaque phase déclenche la récupération normale (A-9).
5. La visibilité perceptive complète ne peut pas être certifiée sans algorithme validé. Les scénarios de test peuvent fournir des connaissances initiales autorisées explicites, sans simuler une omniscience (A-10.4).

#### 3. Boucle de phases et ressources

Pour **chaque entrée en phase** (y compris la première) :

1. Le camp devient actif.
2. Récupérer **une fois** les TU et l'énergie des unités de ce camp **conscientes aptes ou conscientes inaptes**, selon les plafonds/formules MEC-0004 et leurs paramètres propres. Inconscientes et mortes : aucune récupération (QO-04/10, A-10.1/10.2).
3. Évaluer l'aptitude tactique selon A-2. La récupération seule ne change jamais l'état tactique.
4. Si aucune unité apte : passage automatique de la phase, comptée (QO-09). Sinon, contrôleur du camp ; pour le Joueur, fin explicitement demandée même à 0 TU/énergie ; pour Hostile/Neutre, contrôleurs provisoires sans ordre actif (QO-06/12).

Après Neutre, si la bataille continue effectivement par une **nouvelle phase Joueur**, incrémenter le compteur de tour (QO-02). Sinon, si une suspension intervient en clôture du cycle, **conserver le numéro du cycle achevé**, sans nouvelle entrée en phase ni récupération Joueur (B-6).

Deux cas distincts sont reconnus : **(i)** si les trois camps n'ont aucune unité apte, traiter les phases restantes, puis suspendre avec le motif `aucun camp apte` (A-10.3) ; **(ii)** si le Joueur n'a aucune unité apte mais au moins un autre camp en possède et que les contrôleurs Hostile/Neutre restent provisoirement sans action, traiter les phases restantes, puis suspendre avec un **motif distinct du motif A-10.3** (libellé technique à fixer ; désignation descriptive : « joueur sans unité apte / contrôleurs inactifs ») (B-3). Pas d'issue de mission automatique ; modalités de reprise ouvertes. Une unité du Joueur encore **apte** à 0 TU/énergie n'entre pas dans ces conditions de suspension : sa phase attend sa commande de fin (A-2, QO-06).

Pendant sa phase, le Joueur peut sélectionner et resélectionner librement ses unités aptes, sans coût et sans restauration des ressources ; aucune commande d'activation indépendante n'existe (QO-03/05). Une unité inapte, inconsciente, morte ou adverse ne reçoit aucun ordre actif du Joueur.

#### 4. Marche multi-unités — premier incrément

**Environnement autorisé en conception** (A-4) : une seule carte de terrain plat et stable, un seul niveau, terrains normal/difficile/très difficile, **terrain, murs et obstacles fixes entièrement connus** (B-7), murs fixes pleins, cases infranchissables et limites de carte. Marcher activement uniquement debout. Les autres postures peuvent exister initialement avec volumes conformes ; une unité **apte mais non debout** conserve son aptitude mais tout ordre de marche active lui est refusé **sans débit ni modification de l’état**, conformément à B-8. Aucun changement de posture ou réveil dans cet incrément (A-7).

- Appliquer les règles **MEC-0003 A1–A3 et A5–A9** pertinentes, sans transposer en bloc la restriction de périmètre de **A4** ; marche mono-unité dans conditions comparables : résultats et coûts identiques (A-3). **B-4 reprend expressément A4(d), A4(e), A4(g)** : configurations où un pas pourrait coûter 0 TU refusées ; exécution atomique des pas seulement en l’absence d’événement physique pendant leur engagement ; modifications de carte entre calcul et exécution uniquement dans les tests. Les autres exclusions A4 ne sont pas transférées. Un changement d’occupation d’unité ou la découverte d’un occupant caché ne constitue pas une mutation des obstacles fixes de la carte.
- Pas orthogonal : centre à centre ; diagonal : trajet **en L** via l'une des deux cases orthogonales intermédiaires, un seul pas/un seul débit. Passage sélectionné par la priorité **N → E → S → W** lorsque les deux sont praticables selon la connaissance autorisée ; passage unique connu praticable retenu (MEC-0003 A2/A3, A-6).
- Rotations préparatoires : vérifier le **volume rectangulaire orienté réellement balayé**, avec règle de demi-tour MEC-0003 A7 ; translations et positions stables : volumes réels également. Contact admissible ; chevauchement intérieur des conscients interdit. Les conscients inaptes restent bloquants ; morts/inconscients sont traversables pendant la marche ordinaire et ses rotations préparatoires (A-5/A-10.5, ARB-B).
- Planification et zone : **observations et partages autorisés**, pas de vérité cachée. Vérification physique réelle à chaque pas. Une rencontre imprévue qui empêche un **pas non commencé** entraîne refus sans coût ni modification de l'état du pas, interruption et révélation selon S9/S11 pour le Joueur et selon les règles applicables pour les autres camps ; pas antérieurs conservés, **aucun repli automatique sur l'autre passage diagonal et aucun recalcul** (QO-16, A-6, MEC-0003 A9, Q4.21).
- Une révélation qui ne bloque rien n'interrompt pas à elle seule le déplacement (Q4.20). Les événements physiques **après engagement du pas** restent hors arbitrage A-6 : ne pas leur attribuer automatiquement les coûts d'un pas non commencé.
- Tolérance géométrique **exclusivement numérique** admise contre erreurs d'arrondi ; valeur, unité, algorithme et tests doivent être arrêtés avant implémentation. Aucune marge physique de gameplay (A-10.5, R-5).

##### Règles applicables et réserves, par renvoi au registre (RV-04 / RK-10)

La table ci-dessous **n'étend pas le premier incrément** aux sous-mécaniques encore exclues. Les décisions de MEC-0001 et MEC-0002 demeurent globalement reportées ; seules les règles pertinentes au périmètre restreint sont reprises par renvoi.

| Référence du registre | Portée pertinente pour MEC-0005 | Réserve |
|---|---|---|
| S2, Q3.1/Q3.2/Q3.7–Q3.9/Q3.12/Q3.13 ; MEC-0003 A6 | Coûts TU et énergie par terrain et direction ; coût d’une diagonale, arrondis séparés et facteurs. Réemploi dans la marche MEC-0005 conformément à A-3. | Pas de modification des barèmes déjà validés ; valeurs de configuration propres aux cas de tests à préciser. |
| Q4.2, Q4.16, Q4.17 | Contact sans chevauchement, choix du chemin à TU cumulées minimales, puis énergie cumulée minimale, puis départage lexicographique des suites de directions N, NE, E, SE, S, SW, W, NW (Q4.16 [CIT] ; ses dispositions relatives aux connexions spéciales restent applicables dans MEC-0001 mais ces connexions sont **hors premier incrément MEC-0005 par A-4**), orientation/rotation préparatoire. | Cas multi-unités étendus par A-5 et A-6 ; pas de dérogation aux règles mono-unité. |
| ARB-D, Q3.6 ; MEC-0004 §3.1 et §3.2 | Récupération plafonnée et indépendante TU/énergie ; validation des maxima, récupérations et soldes. | MEC-0005 réutilise les formules/contraintes par unité ; **déclenchement au début de phase QO-04/A-9**, pas au `EndTurn` de MEC-0004. |
| S1–S4, N1–N2, G1, ARB-A | Huit directions, admissibilité d’une diagonale et contrôle du passage physique réel entre unités conscientes ; QO-17, A-5/A-6. | A-5/A-6 ne modifient pas la fiche globale MEC-0001. |
| S10, Q5.2, ARB-B, G2 | Occupation consciente, corps traversables lors de la marche ordinaire et exception transitoire de réveil ; QO-07/08/17, A-5/A-7. | Import initial de cohabitation consciente même issue de G2 refusé par B-5 ; réveil reporté. ARB-B inchangé. |
| Z1, G3, G4, S6–S9 | Zone atteignable avec **TU et énergie**, choix des chemins sur connaissance autorisée, terrain visible/exploré dans la règle générale ; A-3/A-6/QO-16. | Vue du camp B-2 option C ; terrain et obstacles fixes connus selon B-7 ; aucune découverte de terrain fixe pendant le premier incrément ; partage/visibilité détaillés ouverts. |
| S11, S12, Q4.20 | Révélation à la rencontre, retour au statut caché hors observation, révélation seule non interruptive ; QO-16/A-10.4. | Vue camp / mémoires d’unités distinguées par B-2 ; algorithme de visibilité et modalités de partage à spécifier, sans mémoire persistante inventée. |
| Q3.4, M-05, Q4.21, MEC-0003 A9 | Contrôle du pas courant, refus avant engagement, interruption sans recalcul, coûts des pas achevés ; QO-16/A-6. | Événement physique après engagement non arbitré. |
| MEC-0003 A1–A3, A5–A8 ; Q4.17 ; Q1.2 ; R-5 / R-8 / B3 | Emprise orientée et centrée, trajet en L, priorités A3, volumes balayés ; A-3/A-5/A-10.5. | A4(d/e/g) explicitement reprises par B-4 ; tolérance numérique à spécifier. |
| Q4.14 | Interruption à l’incapacité, contrôle du support ; rappelle QO-08/A-2. | Transition d’incapacité et chute non implémentées au premier incrément. |
| ARB-E | Un tir de réaction effectivement exécuté interrompt la marche, pas déjà effectué non remboursé. | Réactions / surveillance exclues du premier incrément. |
| EN-10 (MEC-0002), QO-13 | Graine contrôlable et reproductibilité des traitements ; exigence de déterminisme. | Physique événementielle MEC-0002 exclue ; aucune différence de résultat imposée entre graines différentes. |
| ES-09 (MEC-0002) | L’expression historique « tour adverse » se lit, pour l’architecture MEC-0005, comme les phases des autres camps au sein du **cycle Joueur → Hostile → Neutre** (QO-01/02). Les TU résiduelles d’une unité ne sont pas renouvelées par l’entrée dans une phase adverse : la récupération n’intervient qu’au début de la phase de **son propre camp** (QO-04, A-10.2). | L’esquive, sa possibilité pendant ces phases et ses coûts restent **hors premier incrément**. Ce renvoi ne décide aucun comportement de réaction et ne modifie pas ES-09. |

#### 5. Connaissances et contrôleurs

La décision A-10.4, **précisée par B-2 option C**, distingue les observations/mémoires des unités de la **vue du joueur/contrôleur**, qui ne rassemble que les informations légitimement connues de son camp. **S9 et S11 imposent sans condition supplémentaire que, pendant le déplacement d’une unité du Joueur, un obstacle inconnu rencontré devienne connu du joueur et qu’une unité cachée rencontrée lui soit révélée.** B-2 n’empêche pas cette mise à jour de la vue Joueur : il empêche d’en inférer une copie automatique dans la mémoire de chaque autre unité. Les chemins reposent sur la connaissance autorisée du camp ; le contrôleur n’accède pas à la vérité physique cachée réservée à l’exécution (QO-13/16). La transmission entre unités, les autres cas d’observation et leurs algorithmes restent à spécifier.

Les contrôleurs Hostile/Neutre du premier incrément terminent simplement leur phase, sans action tactique ; ils ne constituent pas une IA définitive. Leur comportement doit rester reproductible à état, entrées et graine égaux (QO-12/13).

#### 6. Exclusions et réserves

- **Reportés du premier incrément :** sauts, chutes, esquives, repoussements et collisions d’impact de MEC-0002 ; réveils et repositionnements G2/Q4.19 (règles conservées), autres transitions d'état, changement de posture, portes, niveaux/altitude/ressauts, connexions verticales, surcharge/encombrement, combats/tirs/réactions/dégâts/blessures, IA active, diplomatie dynamique, conditions d'issue de bataille.
- **À spécifier avant tout mandat d’implémentation :** précision et tolérance numériques ; détails d'API et de validation, connaissances initiales et mise à jour par observations/partages autorisés ; événement en cours de pas ; choix de valeurs initiales par défaut si nécessaire ; déterminisme technique ; gestion future de la suspension.
- MEC-0001 et MEC-0002 demeurent reportées ; leur corpus de principes est employé par renvoi **seulement lorsque pertinent**, sans prétendre que l'ensemble des mécaniques ou les cas non arbitrés sont acceptés.

#### 7. Gouvernance

Toutes les règles ci-dessus sont **sous-décisions de conception**. La décision **globale** de MEC-0005 reste `reportée` (A-8). L’inscription documentaire sur une branche dédiée et une PR brouillon a été **autorisée distinctement le 29 novembre 2026** par le propriétaire (mandat LOT-1K v1.0). Cette autorisation n’accepte ni la mécanique globale ni une implémentation, et n’autorise aucune fusion dans `main`. Aucun test de code n’a été exécuté au titre de cette inscription.

##### Précisions de provenance et de portée (relecture v0.5)

- La transcription B-1..B-8 est **attribuée au propriétaire à partir de la conversation de l’orchestrateur**. La relecture v0.6 signale une **confirmation directe dans la session Claude Code à 11:23:38 UTC**, qui établit l’acceptation des huit arbitrages pour cette session, sans certifier l’identité du texte ratifié avec un fichier de l’archive. Ne pas la présenter comme une preuve rétroactive des décisions QO/A ni comme une attestation D-1 de l’archive. La formulation ratifiée est celle du **dossier v0.4 entier** ; `01-` et `06-` en sont des repères rédactionnels, pas une limite imposée par B-1.
- A-10.4 **précisée par B-2** ne rend pas S9/S11 conditionnels pour le Joueur.
- Les deux causes de suspension sont établies, mais le **nom technique** du motif B-3 demeure à définir. Lorsque tous les camps sont sans unité apte, A-10.3 a priorité par construction logique.

##### Références documentaires (RY-02 / RK-11)

- La fiche constitue une **entrée documentaire de proposition**, inscrite au registre sur une branche dédiée et non fusionnée dans `main`.
- Sont archivés sous `docs/reviews/LOT-1K/` : `00-`, `01-`, `02-`, `04-`, `05-`, `06-`, `11-`, `17-`, `18-` et le manifeste SHA-256. La préparation `03-` est reprise sous la présente fiche ; les fichiers `07-` à `16-` non listés, les répertoires `sources/`, `historique-*` et les ZIP restent **hors dépôt, non publiés**.
- La confirmation B du **29 novembre 2026 à 11:23:38 UTC** est rapportée comme reçue dans la session du relecteur ; le lien exact entre son message et les octets de l'archive v0.6 n'est **pas** attesté cryptographiquement. Aucune preuve rétroactive des anciens messages QO/A n'est revendiquée.


#### 8. LOT-1L — Sous-décision de **validation fonctionnelle du premier incrément seulement** (29 novembre 2026)

Le propriétaire a **validé fonctionnellement le seul périmètre restreint du premier incrément MEC-0005** défini par les **§2 (périmètre) et §3 (exclusions) de la [fiche LOT-1L publiée](../reviews/LOT-1L/01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md)**, conformément aux arbitrages QO/A/B publiés au LOT-1K. Le cadrage préparatoire hors dépôt (SHA-256 `fb190ffc317a4ececcadd6cd7065a174fd497e10cdfb4b26de2aab9dc3d611f7`) reste une pièce de provenance et non la référence normative publiée. Cette sous-décision **n'accepte pas** les fonctionnalités exclues et **ne vaut ni validation des contrats techniques, ni mandat de développement**.

**Périmètre de cette validation partielle :** bataille avec les trois camps et phases `Joueur → Hostile → Neutre`, unités et ressources individuelles, initialisation atomique, sélection libre des unités aptes du Joueur, récupération et passages de phase, suspensions A-10.3/B-3/B-6 sans résultat de mission, marche debout sur terrain plat statique connu, collisions de volumes réels entre conscients, corps inertes traversables, planification selon la connaissance autorisée du camp et vérification physique réelle avec les règles de refus et révélation déjà arbitrées. Voir [fiche de portée du LOT-1L](../reviews/LOT-1L/01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md).

**Exclusions maintenues pour ce premier incrément :** l’ensemble des exclusions du **§6 de MEC-0005**, auquel s’ajoutent explicitement les **événements physiques pendant un pas déjà engagé** (`T1K-67`, `X`) ; notamment : combats et ciblage, IA active, tirs et réactions, blessures et dégâts, esquives, sauts/chutes/collisions d’impact/repoussements, réveils et repositionnements G2, transitions d’état ou de posture, marche non debout, verticalité, portes et connexions, surcharge et encombrement, diplomatie dynamique, perception/radio/mémoire complète, issue de mission et reprise d’une suspension. Cette énumération est explicative et **non exhaustive** ; les règles générales existantes ne sont pas abrogées.

**Contrats non encore acceptés :** les [CT-01 à CT-13](../reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md) sont des hypothèses et vérifications techniques à instruire ; la [traçabilité des 100 critères](../reviews/LOT-1L/03-TRACABILITE-100-CRITERES.md) reste documentaire (`69 V`, `21 C`, `2 O`, `7 X`, `1 P`). Aucun résultat de test MEC-0005 n'est revendiqué. La [relecture indépendante](../reviews/LOT-1L/05-MANDAT-REVUE-INDEPENDANTE-PROPOSE.md) relève d’un **mandat distinct**, que cet addendum n’autorise pas ; une revue en lecture seule a été réalisée le 29 novembre 2026 sur la PR #31 initiale (rapport original conservé hors dépôt, SHA-256 `ee22b6eea9d973bf92f11d74823b60e6b7a95a4daf96207633cf370d67ca6e42`). Les présentes corrections n’ont pas été relues indépendamment.

**Statut global inchangé :** la présente sous-décision **ne constitue pas** la décision « acceptée » exigée par le gabarit du registre et `CLAUDE.md` §3 pour modifier le gameplay. MEC-0005 demeure **`MODIFICATION-PROPOSEE`**, décision du propriétaire **`reportée`**, état d'implémentation **`non commencé`**, périmètre autorisé **aucun changement de gameplay**. MEC-0003, MEC-0004, scénario 4, code et tests exécutables restent inchangés.

**Provenance des autorisations :** (1) validation **fonctionnelle restreinte** du propriétaire le 29 novembre 2026 dans la conversation ; (2) autorisation distincte, ultérieure, de **publication documentaire seulement** par branche dédiée et PR brouillon ; cette autorisation **ne vaut pas permission de fusion**, qui relève d’une décision ultérieure et distincte du propriétaire. Aucune de ces décisions ne constitue une permission d'implémentation ni une acceptation globale de la mécanique.

#### 9. PA-1 — Rencontres d'unités cachées et observation physique minimale (30 novembre 2026)

**Sous-décision fonctionnelle limitée au premier incrément de MEC-0005.** Le propriétaire a validé huit arbitrages PA-1, documentés dans [PA-1](../reviews/PA-1/00-README.md) : **PA-1a=A** (contact effectif non bloquant pendant déplacement exécuté), **PA-1b=A** (condition physique minimale d'observation), **R1=A** (blocage réel révélateur et maintenant l'observation tant qu'il subsiste), **R3=A** (contacts pendant rotation préparatoire exécutée), **R5=A** (contact préexistant effectivement maintenu pendant mouvement exécuté), **R2=A** (restitution visuelle transitoire sans dernière position persistante), **R4=réévaluation événementielle** (sans surveillance permanente ni omniscience) et **PA-α=A** (contact non bloquant maintenu après arrêt avec l'unité du Joueur concernée, pour une unité déjà révélée ; aucune révélation passive nouvelle).

**Application des règles existantes :** S9 (rencontre d'un obstacle inconnu) et S11 (rencontre d'une unité cachée) restent applicables chacun dans son domaine, sans ajout de filtre de radio ou de partage à la révélation S11 du Joueur ; S12 fait redevenir cachée l'unité qui n'a plus de condition d'observation légitime, sans indication persistante de sa position. Q4.20 interdit l'interruption par la seule révélation. Q3.4/Q4.21 conservent le refus du pas bloqué sans coût du pas non commencé ni recalcul automatique. MEC-0003 A5/A9, MEC-0005 §4 et les exclusions du §6 restent inchangés.

Un contact seulement hypothétique d'un pas finalement refusé ne révèle rien ; un **vrai bloqueur** est révélé même sans contact. Le contact limité à l'instant initial n'est pas une rencontre R5. La restitution R2-A n'est pas une nouvelle durée de visibilité. La portée de PA-α **ne tranche pas** le contact purement statique d'une seconde unité du Joueur jamais impliquée dans une rencontre pendant son mouvement.

**Réserves techniques non ratifiées :** qualification du contact comme donnée de résultat d'un pas atomique vis-à-vis de A4(e)/B-4/T1K-67, géométrie exacte, ordre des bloqueurs, sources d'événements R4, restitution R2 et contrats CT-07/08/10. Les **38 scénarios PA1-12..49 sont prévisionnels**, sans test implémenté ou exécuté. Les règles S9/S11/S12/Q4.20 ne sont pas réécrites.

**Statut global inchangé : MEC-0005 = `MODIFICATION-PROPOSEE` ; décision `reportée` ; implémentation `non commencé`.** Cette sous-décision **n'est pas une acceptation globale**, ni un mandat de développement, ni une validation d'architecture ; toute fusion de la PR documentaire exige un accord distinct.

#### 10. LOT-1P — Sous-périmètre repris par `MEC-0006` (1er décembre 2026)

*(Annotation ajoutée le 1er décembre 2026 par le LOT-1P : texte historique des sections 1 à 9 conservé.)*

**Sous-périmètre repris.** Le premier incrément de la présente fiche, validé fonctionnellement le 29 novembre 2026 (section 8, LOT-1L) et précisé le 30 novembre 2026 (section 9, PA-1), est repris par la fiche restreinte **`MEC-0006`**, qui le réalise en trois tranches I1 à I3, chacune sous mandat distinct. `MEC-0006` est enregistrée comme acceptée dans le strict périmètre des décisions validées par le propriétaire dans le mandat LOT-1P du 1er décembre 2026 (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`) et son addendum. Pour ce sous-périmètre, `MEC-0006` fait foi.

**Dispositions précisées ou modifiées par `MEC-0006`, pour ce seul sous-périmètre, sans réécriture des sections ci-dessus :**
- section 9, R1, y compris la phrase « un **vrai bloqueur** est révélé même sans contact », et section 4, clause « révélation selon S9/S11 » d'une rencontre qui empêche un pas non commencé : un pas refusé alors que les TU manquent ne révèle aucune unité cachée ; plusieurs bloqueurs : tous ceux de la première portion physiquement bloquée, aucun au-delà ; fin de l'obstruction au premier pas accepté de l'unité du Joueur à l'origine de la révélation (1P-C-2 b1, 1P-C-2 b2, 1P-Q8, 1P-Q9) ;
- section 9, PA-α : étendue au contact de toute unité du Joueur avec une unité déjà révélée (1P-Q11) ; la réserve « ne tranche pas » de la section 9 est levée pour ce sous-périmètre ;
- section 9, PA-1a, R3, R5 et R2 : contact d'un instant unique, en rotation, en translation ou à l'arrivée ; corps inertes (1P-Q7, 1P-Q10) ;
- section 2, point 5 : un scénario de test peut déclarer connues tout ou partie des unités non-Joueur ; la scène Godot du prototype est un scénario de test au sens d'A-10.4 ; une connaissance déclarée dure tant que la situation de l'unité reste inchangée (1P-Q6 a à c) ;
- section 3, cas (ii), et section 7, « nom technique du motif B-3 » laissé « à définir » : nom technique `joueur sans unité apte, contrôleurs inactifs` (option B) et texte affiché « Bataille suspendue : aucune unité jouable. » (1P-Q5) ;
- section 4, tolérance, et section 6, « À spécifier » : arithmétique exacte et tolérance numérique nulle (1P-C-1) ; centrage et huit orientations pour toutes les unités (1P-Q2, 1P-Q3) ; intégration progressive du noyau géométrique exact (1P-Q4) ;
- CT-08, attendu de la ligne 88 de `docs/reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md` : reformulé dans `MEC-0006` (1P-Q12) ; le fichier du LOT-1L n'est pas modifié.

- *(Ajout du 1er décembre 2026, LOT-1Q)* section 9, R1, et section 4 : la restriction de R1 vaut aussi quand l'énergie manque (1Q-QF1) ; section 3 : un seul message, « Bataille suspendue : aucune unité jouable. », pour les motifs A-10.3 et B-3 (1Q-A10.3) ; R5 et 1P-Q10 sont conservés à titre provisoire jusqu'à l'intégration de la perception visuelle (1Q-T2) ; Q4.18 est confirmée pour le périmètre multi-unités (1Q-T1). Détail : section 12 de `MEC-0006`.

**Statut global inchangé.** La présente section n'accepte pas `MEC-0005` dans son ensemble : `MEC-0005` demeure `MODIFICATION-PROPOSEE`, décision `reportée`, état d'implémentation `non commencé`, périmètre autorisé « aucun changement de gameplay ». Les parties de `MEC-0005` extérieures au premier incrément ne sont reprises par aucune fiche acceptée. Détail : `docs/reviews/LOT-1P/`.

### MEC-0006 — Bataille multi-unités : premier incrément, tranches I1 à I3

**Fiche de périmètre restreint : `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche. Elle reprend le premier incrément de `MEC-0005`, validé fonctionnellement le 29 novembre 2026 (LOT-1L) et précisé le 30 novembre 2026 (PA-1), avec les arbitrages du propriétaire du 1er décembre 2026 (LOT-1P). Elle n'accepte pas `MEC-0005` dans son ensemble, qui conserve ses statuts. `MEC-0001` et `MEC-0002` conservent leur statut ; `MEC-0003` et `MEC-0004` sont inchangées. Chaque tranche exige un mandat distinct du propriétaire : l'acceptation de la fiche n'autorise à elle seule aucune implémentation.**

**Provenance :** mandat du propriétaire « BASTION — LOT-1P — Adoption du premier périmètre fonctionnel multi-unités », message du 1er décembre 2026 à 14:52:56 UTC (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`), complété par son addendum, message du même jour à 14:49:06 UTC (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-ADDENDUM-1-transcription.md`), qui prévaut sur toute formulation incompatible du mandat. Le §2 du mandat porte dix-huit décisions explicites ; son §4 dispose : « La nouvelle fiche pourra être enregistrée comme acceptée dans le strict périmètre des décisions validées par le propriétaire. » Le texte de la fiche a été rédigé par les agents du LOT-1P et soumis à sa relecture indépendante ; il consigne ces décisions, et les sous-décisions antérieures, par renvoi, sans règle supplémentaire. Préparation et justification : `docs/reviews/LOT-1P/`.

**Notation :** les décisions du LOT-1P sont citées 1P-Q0 à 1P-Q12, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2 et 1P-C-3 ; le préfixe les distingue des sous-décisions Q1 à Q5 de `MEC-0001` (par exemple Q1.2) et des confirmations C-1 à C-4 du LOT-1K. Les identifiants M6-… sont propres à cette fiche.

| Champ | Valeur |
|---|---|
| Système | Combat tactique : bataille à plusieurs unités et trois camps, sur une carte plate à un seul niveau dont le terrain fixe est entièrement connu ; phases, ressources individuelles, sélection, marche debout multi-unités, occupants connus ou cachés, rencontres et observation physique minimale. |
| Description | Les camps Joueur, Hostile et Neutre jouent chacun leur phase. Le Joueur sélectionne librement ses unités aptes et les fait marcher selon les règles de `MEC-0003`. Les collisions entre unités portent sur leurs volumes réels, calculés par le noyau géométrique exact. Une unité cachée n'est révélée que par un blocage ou une rencontre physique. Réalisation en trois tranches : I1 (bataille, phases et sélection, sans marche), I2 (marche multi-unités, occupants connus), I3 (unités cachées, rencontres et observation). |
| Classe | `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ci-dessous. |
| Fonctionnement de référence et preuves | Règles de Bastion : sous-décisions de `MEC-0005` (QO-01 à QO-17, A-1 à A-10.6, B-1 à B-8, LOT-1L, PA-1), de `MEC-0001`, de `MEC-0002` et de `MEC-0003`, citées par renvoi au bloc 2 ; arbitrages du LOT-1P au bloc 3. Aucune fidélité à OXCE n'est revendiquée, et rien n'est repris d'OXCE ni des jeux X-COM : ni code, ni données, ni assets (D4). |
| Changement demandé | Implémenter et tester, dans `Bastion.Simulation` et dans le client Godot, le comportement des blocs 4 à 6, tranche par tranche, et aucun autre. |
| Décision du propriétaire | acceptée — pour le seul périmètre de cette fiche, le 1er décembre 2026 : mandat LOT-1P du propriétaire, message de 14:52:56 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`), dont le §2 porte les dix-huit décisions reprises au bloc 3 et dont le §4 autorise l'enregistrement de cette fiche comme acceptée dans le strict périmètre des décisions validées ; addendum du même jour, message de 14:49:06 UTC. Sous-décisions antérieures reprises : validation fonctionnelle restreinte du premier incrément du 29 novembre 2026 (LOT-1L), arbitrages B-1 à B-8 du 29 novembre 2026, arbitrages PA-1 du 30 novembre 2026. Cette décision n'accepte pas `MEC-0005` dans son ensemble et ne s'étend ni à `MEC-0001` ni à `MEC-0002`. |
| Périmètre autorisé | Les blocs 4 (comportements), 5 (invariants) et 6 (tranches) ci-dessous, et eux seuls, chaque tranche sous mandat distinct du propriétaire. |
| Éléments exclus | Le bloc 9, tout ce que la fiche ne décrit pas, et les parties de `MEC-0005` qu'elle ne reprend pas. |
| Tests de référence | Aucun : aucune fidélité à OXCE n'est revendiquée. `MEC-0003`, `MEC-0004`, leurs tests et les scénarios Godot 1 à 4 servent de références de non-régression. |
| Tests de modification | Critères du bloc 8, instanciés par chaque mandat de tranche à partir de `docs/reviews/LOT-1K/04-MATRICE-TESTS-PREVISIONNELS.md` et de `docs/reviews/PA-1/02-CAS-PREVISIONNELS.md`. Aucun n'est écrit ni exécuté à la date de l'inscription. |
| État d'implémentation | non commencé *(annotation du 11 décembre 2026, LOT-1T : texte historique conservé ; tranches I1 à I3 intégrées dans `main` par les PR nº 38, 39 et 41, voir la section 13)* |

#### 1. Articulation avec les autres fiches

- **`MEC-0003`** gouverne la marche d'une seule unité et le contrat public de `MovementModel`, inchangés. `MEC-0006` applique ses règles A1 à A3 et A5 à A9 par A-3, et l'ordre des contrôles d'un pas de sa section « Exécution d'un ordre ». Dans des conditions mono-unité comparables, `MEC-0006` doit retrouver ses résultats, ses coûts et ses motifs de refus.
- **`MEC-0004`** gouverne `TurnRules`, `TurnState` et le scénario Godot 4, inchangés. `MEC-0006` reprend ses formules de récupération et ses contrôles de paramètres pour chaque unité, mais les déclenche à l'entrée de la phase du camp (QO-04, A-9), jamais par sa fin de tour.
- **`MEC-0005`** reste la fiche de proposition globale. Ses sous-décisions forment la base de `MEC-0006`. Pour le premier incrément, qu'elle reprend, `MEC-0006` fait foi ; les dispositions qu'elle précise ou modifie sont listées au bloc 3 et dans la section 10 de `MEC-0005`. Hors de ce périmètre, rien n'est autorisé.
- **`MEC-0001` et `MEC-0002`** ne s'appliquent que par les renvois du bloc 2.
- **Client Godot :** les scénarios 1 à 4 relèvent de `MEC-0003` et `MEC-0004`. La scène de bataille du prototype relève de `MEC-0006` ; c'est un scénario de test au sens d'A-10.4 (1P-Q6 c).

#### 2. Décisions adoptées applicables, par renvoi

| Référence | Portée dans `MEC-0006` |
|---|---|
| LOT-1L, §2 points 1 à 9 et §3 (`docs/reviews/LOT-1L/01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md` ; section 8 de `MEC-0005`) | périmètre fonctionnel du premier incrément et ses exclusions |
| QO-01 à QO-17 (`docs/reviews/LOT-1K/01-DECISIONS-PROVENANCE.md`) | camps et phases, tour, sélection, récupération, aptitude, états, ressources individuelles, volumes par type et posture (QO-11), contrôleurs provisoires, déterminisme, relations fixes, état distinct de `TurnState` (QO-15), planification sur connaissance autorisée (QO-16), volumes des conscients (QO-17) |
| A-2 à A-10.6 (`docs/reviews/LOT-1K/06-ARBITRAGES-COMPLEMENTAIRES.md`) | aptitude, réemploi de `MEC-0003` (A-3), environnement (A-4), collisions (A-5), passage diagonal (A-6), corps inconscients (A-7), départ (A-9), récupération (A-10.1, A-10.2), suspension (A-10.3), connaissances (A-10.4), volumes et tolérance (A-10.5), validation atomique (A-10.6) |
| B-2 à B-8 (`docs/reviews/LOT-1K/11-ARBITRAGES-B1-B8-VALIDES.md`) | vue du camp et mémoires (B-2), motif distinct de suspension (B-3), A4 (d), (e) et (g) de `MEC-0003` (B-4), import G2 refusé (B-5), numéro du cycle conservé (B-6), terrain fixe connu (B-7), ordre de marche refusé à une unité non debout (B-8) *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Le refus de B-8 est limité par `MEC-0009` aux unités dont le profil ne définit pas de mode pour leur posture, section 6 de cette fiche. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))* |
| `MEC-0005`, sections 1 à 5 et table des renvois | texte de base du premier incrément |
| PA-1 : PA-1a, PA-1b, R1 à R5, PA-α (section 9 de `MEC-0005` ; `docs/reviews/PA-1/01-DECISIONS-FONCTIONNELLES.md`) | rencontres et observation physique minimale, telles que précisées au bloc 3 |
| `MEC-0001` : S1 à S4, N1, N2, S6 à S12, Z1, ARB-A, ARB-B, ARB-D, G1, G3, G4, Q1.2, Q3.1, Q3.2, Q3.4, Q3.6, Q3.7 à Q3.9, Q3.12, Q3.13, Q4.2, Q4.16, Q4.17, Q4.20, Q4.21, Q5.2, M-05, R-5, R-8, B3 ; et, pour la géométrie, Q1.1, Q1.6 et Q2.6 (1P-Q2, 1P-Q3, 1P-C-1) | règles de marche, d'occupation, de récupération et de connaissance, dans la portée de la table des renvois de `MEC-0005`, où elles figurent ; Q1.1, Q1.6 et Q2.6, qui n'y figurent pas, pour la seule géométrie : largeur de case, emprise de référence et volume réel sans enveloppe substituée |
| `MEC-0003` : A1 à A3, A5 à A9, ordre des contrôles d'un pas, A4 (d), (e) et (g) par B-4 | géométrie et exécution d'un pas |
| `MEC-0004`, §3.1 et §3.2 | formules de récupération et contrôles des paramètres et des soldes, par unité |

#### 3. Arbitrages du propriétaire du 1er décembre 2026 (LOT-1P)

| Décision | Texte du propriétaire (extraits exacts) | Effet dans `MEC-0006` |
|---|---|---|
| 1P-Q0 | « Créer une seule nouvelle fiche MEC restreinte couvrant les tranches I1 à I3, avec un mandat distinct pour chaque tranche. » « Ne pas adopter globalement MEC-0005. » | la présente fiche |
| 1P-C-1 | « Conserver l'arithmétique exacte et la tolérance numérique nulle. » | M6-I04 ; arrête la précision laissée ouverte par la section 4 de `MEC-0005` (tolérance) et sa section 6 |
| 1P-C-2 b1 | « Un ordre de déplacement refusé faute de TU ne révèle aucun ennemi caché. » « Ne pas étendre implicitement cette décision à d'autres causes de refus. » | M6-C12 (a) ; restreint R1, y compris la phrase « un vrai bloqueur est révélé même sans contact » de la section 9 de `MEC-0005`, et la clause de révélation de sa section 4, pour l'insuffisance de TU seulement |
| 1P-C-2 b2 | « Un occupant situé au-delà de la première portion physiquement bloquée d'un déplacement ne doit pas être révélé. » | M6-C12 (b) |
| 1P-C-3 | « Un ordre de marche refusé en raison de la posture ne provoque aucune révélation. » | M6-C09 |
| 1P-Q2 | « Toutes les unités, y compris les corps morts ou inconscients, sont centrées sur une case lorsqu'elles sont au repos. » « Le centrage n'interdit pas à une emprise de dépasser les limites de sa case. » *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : **modifiée** pour les unités couchées par la décision du propriétaire du 12 décembre 2026, message de 19:13:14 UTC : ancrage par la tête sur la case de référence, corps étendu vers l'arrière ; A1 annotée (`MEC-0003`) et `MEC-0007`, section 6.)* | M6-C01, M6-I05 |
| 1P-Q3 | « Les huit orientations sont autorisées pour toutes les postures, indépendamment de l'état de conscience. » | M6-C01, M6-I05 ; convention A8 |
| 1P-Q4 | « Intégrer progressivement le noyau géométrique exact dans la simulation. » « Lever la restriction D5 dans le seul périmètre de la future intégration autorisée par des mandats spécifiques. » « Ne pas introduire la restriction temporaire des dimensions proposée par la voie A. » « Conserver Q1.2 et QO-11. » *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : le noyau étendu aux rotations autour d'un pivot décentré (CT-08 annoté) est intégré à la simulation par l'autorisation du propriétaire du 12 décembre 2026, 20:45:55 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md`), après sa démonstration, ses tests indépendants et sa relecture.)* | blocs 4 et 6 ; chaque mandat de tranche nomme les fonctions du noyau qu'il intègre |
| 1P-Q4-bis | « Classer la question comme sans objet dans sa formulation initiale, compte tenu du choix Q4-B. » « Ce classement est une conséquence technique proposée, non un nouvel arbitrage fonctionnel explicite. » « Conserver les oracles indépendants pour tester le noyau et ses futures intégrations. » | bloc 8 |
| 1P-Q5 | « Q5 — Option B » ; « Afficher le message suivant : « Bataille suspendue : aucune unité jouable. » » « Cette décision porte uniquement sur le libellé et ne définit aucune nouvelle condition de victoire ou de défaite. » | M6-C06 ; l'option B fixe le nom technique du motif B-3, `joueur sans unité apte, contrôleurs inactifs`, que `MEC-0005` laissait « à définir » ; le message cité est le texte affiché |
| 1P-Q6 a | « Conserver les connaissances initiales déclarées par le scénario tant que la situation de l'unité concernée reste inchangée. » « Les autres unités du camp utilisent cette connaissance dans leurs calculs autorisés. » | M6-C08, M6-C14 |
| 1P-Q6 b | « Autoriser un scénario à déclarer tout ou partie des ennemis connus dès son initialisation. » | M6-C01, M6-C08 ; précise la section 2, point 5, de `MEC-0005` |
| 1P-Q6 c | « Considérer la scène Godot du prototype comme un scénario de test au sens d'A-10.4. » | bloc 1 |
| 1P-Q7 | « Un corps caché est révélé lorsqu'un soldat le rencontre. » « Il reste visible pendant le chevauchement, puis redevient caché lorsque cette relation cesse, en l'absence d'une autre source de visibilité. » « Ne pas introduire de mémorisation persistante des corps découverts. » | M6-C13, M6-C14 |
| 1P-Q8 | « Révéler tous les bloqueurs de la première portion physiquement bloquée. » « Ne révéler aucun bloqueur situé exclusivement dans les portions ultérieures. » « Ne pas imposer un classement chronologique des bloqueurs au sein d'une même portion. » | M6-C12 (b) |
| 1P-Q9 | « Un ennemi révélé par blocage reste visible jusqu'au premier pas accepté du soldat à l'origine de cette révélation, sauf si une autre source de visibilité le maintient visible. » « Les changements de sélection, de phase et de tour n'interrompent pas cette révélation. » | M6-C12 (c) |
| 1P-Q10 | « Tout nouveau contact physique pendant un déplacement accepté constitue une rencontre, même s'il n'existe qu'à un instant unique. » « Le contact peut intervenir en rotation, en translation ou à l'arrivée. » « Un contact au seul instant initial ne déclenche pas de révélation. » « Ne pas assimiler les contacts hypothétiques d'un pas refusé à des rencontres effectives. » | M6-C13 |
| 1P-Q11 | « Une unité ennemie déjà révélée reste visible tant qu'au moins une unité du joueur maintient un contact physique avec elle. » « Consigner explicitement cette extension de PA-α. » « Distinguer le déclenchement d'une révélation de son maintien. » | M6-C14 ; **extension de PA-α** |
| 1P-Q12 | « Reformuler CT-08 L88 pour couvrir les contacts géométriquement constructibles. » « Documenter les configurations impossibles et leurs conditions d'exclusion. » « Ne modifier aucune règle de placement, d'orientation ou de collision à l'occasion de cette correction. » | bloc 7, CT-08 |
| Addendum, §1 à §8 | principes de posture, de sources de perception, de corps, de composition des sources, de contact initial et de périmètre du prototype | M6-C14 ; blocs 9 et 10 ; aucune règle de perception visuelle n'est créée |

Dans ces décisions, « ennemi » désigne une unité non-Joueur cachée au Joueur, Hostile ou Neutre, corps compris, comme dans les questions du LOT-1O auxquelles elles répondent ; S11 et PA-1 ne distinguent pas les camps.

#### 4. Comportements observables

**Bataille (tranche I1)**

- **M6-C01 — Création atomique** (A-10.6, B-5, B-7, 1P-Q2, 1P-Q3, 1P-Q6 b, 1P-C-1). Le scénario donne la carte, les relations entre camps (QO-14) et, pour chaque unité : identifiant unique, camp, état tactique (consciente apte, consciente inapte, inconsciente, morte), posture (debout, agenouillée, couchée), case, orientation, emprise effective en millimètres entiers pour son type et sa posture (QO-11, Q1.2, R-5), plafonds, récupérations et soldes de TU et d'énergie. Il déclare aussi les connaissances initiales de chaque camp (A-10.4). Toute incohérence refuse la création entière, avec explication, sans correction silencieuse ni état partiel. Sont refusés : un identifiant dupliqué ; un camp, un état ou une posture inconnus ; un paramètre ou un solde hors des bornes de `MEC-0004` §3.2 ; une case hors de la carte ou infranchissable ; une emprise au repos qui chevauche un obstacle fixe ; un chevauchement intérieur entre deux unités conscientes, même issu de G2 (B-5) ; un terrain fixe déclaré inconnu (B-7) ; une déclaration qui vise une unité inexistante. Sont admis : le contact sans chevauchement ; le chevauchement d'un corps mort ou inconscient avec une autre unité, faute de règle qui le refuse (section 2 de `MEC-0005`, point 2 ; B-5) ; l'absence d'unité apte (A-10.3) ; une emprise qui dépasse sa case (Q1.2) ; toute orientation parmi les huit, pour toute posture et tout état (1P-Q3) ; la déclaration de tout ou partie des unités non-Joueur (1P-Q6 b) ; des unités cachées (B-7). *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte historique conservé. La case d'une unité est sa case de référence ; son emprise y est placée selon l'ancrage d'A1 annotée (`MEC-0003`) : centrée debout et agenouillée ; couchée, tête sur la case et corps vers l'arrière. Les contrôles d'emprise (obstacle fixe, bord de la carte, chevauchement de deux unités conscientes) portent sur ce volume réel.)*
- **M6-C02 — Départ.** Tour 1, phase Joueur ; aucune récupération à la création ; la première entrée en phase déclenche la récupération (A-9).
- **M6-C03 — Entrée de phase** (A-10.2). Le camp devient actif ; ses unités conscientes, aptes ou inaptes, récupèrent une seule fois TU et énergie selon les formules plafonnées de `MEC-0004` §3.1 et leurs paramètres propres ; les inconscientes et les mortes ne récupèrent pas (A-10.1). L'aptitude est évaluée selon A-2, indépendamment des soldes. Sans unité apte, la phase est passée automatiquement et comptée (QO-09). Sinon, la phase Hostile ou Neutre est terminée par son contrôleur provisoire, sans action (QO-12), et la phase Joueur attend la commande du Joueur.
- **M6-C04 — Fin de la phase Joueur.** Elle n'a lieu que sur commande explicite, même si toutes ses unités aptes sont à 0 TU ou non debout (QO-06, A-2, B-8). *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. À lire avec `MEC-0009` : une unité non debout dont le profil définit un mode de déplacement peut se déplacer dans sa posture ; la fin de phase reste une commande explicite. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*
- **M6-C05 — Cycle et tour.** Ordre fixe Joueur, Hostile, Neutre ; le numéro de tour augmente au retour effectif en phase Joueur (QO-01, QO-02).
- **M6-C06 — Suspensions** (A-10.3, B-3, B-6, 1P-Q5). À la clôture du cycle, si aucun camp n'a d'unité apte, la bataille est suspendue avec le motif `aucun camp apte`, prioritaire. Si le Joueur n'en a aucune et qu'un autre camp en a au moins une, ses contrôleurs restant sans action, elle est suspendue avec le motif distinct de B-3, de nom technique `joueur sans unité apte, contrôleurs inactifs` (1P-Q5, option B), affiché exactement : « Bataille suspendue : aucune unité jouable. » Dans les deux cas, le numéro du cycle achevé est conservé, sans nouvelle phase ni récupération ; il n'y a ni issue de bataille ni reprise. Le message ne définit aucune condition de victoire ou de défaite. *(Annotation ajoutée le 1er décembre 2026 par le LOT-1Q : texte conservé ; complété par 1Q-A10.3, section 12 : le même message « Bataille suspendue : aucune unité jouable. » vaut pour le motif A-10.3, et aucun motif interne n'est communiqué au Joueur.)*
- **M6-C07 — Sélection** (QO-03, QO-05, QO-08, A-2). Pendant la phase Joueur, le Joueur sélectionne et resélectionne librement ses unités aptes, sans coût ni restauration. Une unité adverse, inapte, inconsciente ou morte n'est pas sélectionnable ; le refus est typé et sans effet.
- **M6-C08 — Vue du Joueur** (A-10.4, B-2, QO-13, 1P-Q6 a et b). Elle contient le terrain fixe entier, les unités du Joueur, les unités non-Joueur déclarées connues et, à partir de la tranche I3, les unités révélées. Une unité déclarée connue le reste tant que sa situation reste inchangée, donc pendant toute la bataille dans `MEC-0006`, où les unités non-Joueur n'agissent pas (QO-12, A-7). Toutes les unités du Joueur utilisent cette vue dans leurs calculs autorisés. La vue d'un autre camp contient ses unités et ses propres déclarations.

**Marche multi-unités (tranche I2)**

- **M6-C09 — Ordre de marche** (QO-05, QO-16, Z1, G3, G4, Q4.16, B-8, 1P-C-3). Il vise une unité du Joueur, apte et debout, pendant la phase Joueur, et une destination de sa zone atteignable, calculée avec ses TU et son énergie sur la vue du Joueur : les unités conscientes connues y bloquent selon leurs volumes réels, les corps y sont traversables (S10, ARB-B). Un ordre adressé à une unité apte non debout est refusé sans débit ni modification de l'état (B-8) et ne provoque aucune révélation (1P-C-3). Une destination hors de la zone est refusée sans aucun pas (Z1) ; cet ordre ne révèle rien, aucun pas n'étant tenté. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. **Précisée** par `MEC-0009` (M9-C01, section 6) : l'ordre vise une unité apte dans sa posture courante, dans le mode de cette posture ; le refus de B-8 ne vise plus que l'unité dont le profil ne définit pas de mode. Applicable avec l'implémentation de la tranche concernée.)*
- **M6-C10 — Exécution des pas** (A2, A3, A5, A7, A9, A-5, A-6, Q3.4, M-05, Q4.21, B-4). Chaque pas est contrôlé sur l'état réel, dans l'ordre des contrôles de `MEC-0003` : rotation préparatoire, passage, puis coût réel et ressources. Le passage diagonal est celui que la planification a retenu, sans repli ni recalcul (A-6). Les volumes réels de toutes les unités conscientes, aptes ou inaptes, sont pris en compte, quelle que soit leur taille (Q1.2) ; le contact est admis et le chevauchement intérieur interdit ; les corps morts ou inconscients sont traversables, rotations comprises (ARB-B, A-5). Un pas refusé ne modifie rien et arrête l'ordre ; les pas précédents gardent leurs effets et leurs coûts.
- **M6-C11 — Parité mono-unité** (A-3, CT-12). Une bataille où une seule unité marche, sans interaction physique ni informationnelle, reproduit les zones, chemins, passages, sens de rotation, coûts et motifs de refus de `MEC-0003`, grandes emprises comprises.

**Unités cachées, rencontres et observation (tranche I3)**

- **M6-C12 — Blocage par une unité cachée** (R1, précisée par 1P-C-2 b1, 1P-C-2 b2, 1P-Q8 et 1P-Q9). Quand un pas d'une unité A du Joueur est refusé lors du contrôle sur l'état réel :
  - (a) si son coût réel en TU dépasse les TU de A, aucune unité cachée n'est révélée, même si l'une d'elles bloquerait aussi le pas ; le motif communiqué au Joueur ne désigne alors aucune unité qu'il ne connaît pas ;
  - (b) sinon, le mouvement prévu est découpé en portions, dans l'ordre physique : rotation préparatoire s'il y en a une, puis translation d'un pas orthogonal, ou première puis seconde branche du passage diagonal retenu. Une portion est physiquement bloquée si le volume réel qu'elle balaie chevauche un obstacle fixe ou le volume d'une unité consciente ; un demi-tour ne l'est que si ses deux sens le sont (A7). Toutes les unités cachées qui bloquent la **première** portion bloquée sont révélées au Joueur, sans ordre entre elles ; aucune unité cachée qui ne bloque que des portions ultérieures ne l'est, même quand la première portion bloquée l'est par la carte ;
  - (c) une unité ainsi révélée reste visible jusqu'au premier pas accepté de A, sauf si une autre source la maintient visible ; ni la sélection, ni la fin d'une phase, ni le changement de tour n'interrompent cette révélation ;
  - si les TU suffisent mais que l'énergie manque, (a) ne s'applique pas : 1P-C-2 b1 ne vise que les TU, et R1 s'applique selon (b) ; ce cas ne survient qu'en essai (B-7, B-4 (g)) ; le propriétaire peut aligner l'énergie sur les TU par une décision distincte ; *(Annotation ajoutée le 1er décembre 2026 par le LOT-1Q : texte conservé, **remplacé** par 1Q-QF1, section 12 : (a) s'applique aussi quand l'énergie manque.)*
  - l'ordre des contrôles et les motifs de refus de `MEC-0003` sont inchangés ; le refus suit Q3.4, Q4.21 et A9.
- **M6-C13 — Rencontre pendant un pas accepté** (S11, PA-1a, R3, R5, R2, Q4.20, 1P-Q7, 1P-Q10). Une unité cachée est révélée au Joueur si, pendant un pas accepté d'une unité du Joueur, le volume de cette unité la touche, ou, s'il s'agit d'un corps mort ou inconscient, la touche ou la recouvre, à un instant du pas autre que son instant initial : en rotation, en translation ou à l'arrivée, même à un instant unique. Un contact qui n'existe qu'à l'instant initial du pas ne révèle rien. Les contacts seulement prévus d'un pas refusé ne révèlent rien. La révélation seule n'interrompt pas la marche. Elle est restituée au moment et au lieu de la portion du pas où elle survient, pour un corps à la première portion où il est touché ; aucune position n'est conservée ensuite (S12).
- **M6-C14 — Composition des sources, maintien et disparition** (PA-1b, R4, S12, PA-α étendue par 1P-Q11, 1P-Q6 a, 1P-Q7, 1P-Q9). Le Joueur connaît une unité non-Joueur U par l'une des sources suivantes, chacune avec son apparition et sa disparition :
  - **déclaration du scénario** (connaissance, et non perception) : dès la création ; elle dure tant que la situation de U reste inchangée ;
  - **obstruction** (M6-C12) : au refus du pas de A ; elle cesse au premier pas accepté de A ;
  - **rencontre** (M6-C13) : déclencheur transitoire, limité au pas où elle survient ;
  - **contact maintenu** : tant qu'au moins une unité du Joueur touche U, ou, pour un corps, le touche ou le recouvre ; cette source **maintient** la visibilité d'une unité déjà révélée et n'en révèle jamais une encore cachée.

  U est visible si une déclaration ou une obstruction est active, ou si U, visible avant l'événement ou rencontrée pendant celui-ci, reste au contact d'une unité du Joueur. La disparition d'une source n'annule pas les autres. Quand aucune source ne subsiste, U redevient cachée, sans marqueur ni dernière position (S12) ; aucune mémoire des unités ou des corps perçus n'est conservée (1P-Q7). La fin d'une perception n'efface pas une connaissance déclarée. Les sources sont réévaluées à chaque pas, accepté ou refusé, d'une unité du Joueur (R4), et jamais par la seule sélection, une fin de phase ou un changement de tour.
- **M6-C15 — Vue du camp et mémoires** (S11, B-2, QO-13, PA-1). Une révélation met à jour la vue du Joueur sans condition de radio ni de partage. Elle n'est copiée dans aucune mémoire d'unité ; aucune mémoire d'unité n'existe dans `MEC-0006`. Une unité révélée devient un obstacle connu pour la planification de toutes les unités du Joueur, tant qu'elle reste visible.
- **M6-C16 — Non-fuite** (QO-13, QO-16, section 5 de `MEC-0005`). Ni la zone, ni le chemin, ni le passage retenu, ni un motif de refus, ni la réponse à une commande ne dépendent d'une unité que le Joueur ne connaît pas, sauf au moment et dans la mesure où une règle de `MEC-0006` la lui révèle. Une commande qui vise une unité cachée reçoit la même réponse qu'une commande qui vise une unité inexistante.

#### 5. Invariants

- **M6-I01** — `Bastion.Simulation` ne dépend pas de Godot ; le client ne contient aucune règle (`CLAUDE.md` §7).
- **M6-I02** — L'état de bataille est distinct de `TurnState` (QO-15).
- **M6-I03** — `MEC-0003`, `MEC-0004`, leurs contrats publics, leurs comportements, leurs tests et les scénarios Godot 1 à 4 restent inchangés (A-3, QO-15).
- **M6-I04** — Arithmétique exacte et tolérance numérique nulle (1P-C-1) : aucune décision de jeu ne dépend d'une virgule flottante ; aucune enveloppe ne remplace le volume réel (Q2.6, B3-04) ; le noyau géométrique reste interne à `Bastion.Simulation`.
- **M6-I05** — Au repos, toute unité occupe une case, y est centrée et est orientée selon l'une des huit directions (1P-Q2, 1P-Q3). Deux unités conscientes ne se chevauchent jamais intérieurement. *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte historique conservé. « Y est centrée » vaut debout et agenouillée ; une unité couchée est ancrée par la tête sur sa case de référence, son volume s'étendant vers l'arrière (1P-Q2 et A1 annotées). L'invariant de non-chevauchement des unités conscientes est inchangé et porte sur les volumes réels.)*
- **M6-I06** — Un refus, à la création, sur une commande ou sur un pas, ne modifie rien (A-10.6, A9, B-8).
- **M6-I07** — Mêmes état, entrées et graine donnent les mêmes résultats ; l'ordre des unités est canonique (QO-13).
- **M6-I08** — Pour chaque unité : 0 ≤ solde ≤ plafond ; une seule récupération par entrée de phase de son camp ; le numéro de tour ne change qu'au retour effectif en phase Joueur.
- **M6-I09** — La planification n'utilise que la vue autorisée du camp ; l'état réel caché ne sert qu'au contrôle des pas (QO-16, M6-C16).

#### 6. Tranches

| Tranche | Contenu | Noyau intégré | Comportements |
|---|---|---|---|
| I1 | état de bataille, validation initiale, phases, récupérations, suspensions, sélection, vues des camps, scène de bataille du prototype | relation statique exacte de deux emprises (classe 1) | M6-C01 à M6-C08 |
| I2 | marche multi-unités, occupants connus : zone, chemin, exécution, parité | chevauchement en translation et en rotation (classes 2 et 3) | + M6-C09 à M6-C11 |
| I3 | unités cachées, blocages, rencontres, maintien et disparition | contacts en rotation et instants de contact en translation (classes 2 à 4) | + M6-C12 à M6-C16 |

Chaque mandat de tranche nomme les fonctions du noyau qu'il intègre (1P-Q4) ; D5 n'est levée que pour elles. Une tranche n'implémente que ses comportements ; un comportement d'une tranche ultérieure qu'elle ne réalise pas encore est refusé par une garde explicite, jamais remplacé par un comportement différent ; une telle garde porte sur la définition du scénario, jamais sur une unité que le Joueur ne connaît pas (M6-C16, M6-I09). Aucune tranche ne restreint les dimensions des emprises (1P-Q4).

#### 7. Contrats techniques applicables

Les contrats CT-01 à CT-13 de `docs/reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md` s'appliquent comme contrats de vérification : leur « acquis fonctionnel » est repris par la présente fiche ; leurs « preuves attendues » deviennent des exigences de test de la tranche concernée ; leurs « contrats proposés » restent des propositions techniques, que chaque mandat de tranche arrête. Le mandat LOT-1P cite « CT-01 à CT-12 » ; CT-13 (exclusions et matrice de vérification) s'applique aussi, comme contrat de traçabilité des cent critères.

| CT | Objet | I1 | I2 | I3 |
|---|---|---|---|---|
| CT-01 | frontière de simulation et état de bataille | × | × | × |
| CT-02 | prévalidation atomique | × | | |
| CT-03 | phases, récupérations, suspensions | × | | |
| CT-04 | ordres, sélection, refus | × | × | × |
| CT-05 | paramètres de ressources | × | | |
| CT-06 | carte statique et connaissance du terrain | × | × | |
| CT-07 | niveaux d'information et vues | × | | × |
| CT-08 | prédicats géométriques exacts | × | × | × |
| CT-09 | planification et passage figé | | × | × |
| CT-10 | contrôle d'un pas et résultat atomique | | × | × |
| CT-11 | déterminisme | × | × | × |
| CT-12 | parité `MEC-0003`, non-régression `MEC-0004` et Godot | × | × | × |
| CT-13 | exclusions et traçabilité des critères | × | × | × |

**CT-08, attendu reformulé (1P-Q12).** Pour `MEC-0006`, la phrase « Preuve attendue : contact bord/bord et coin/bord (y compris à 45°) … » de la ligne 88 de ce fichier est remplacée par le texte suivant ; le reste de la ligne est conservé, et le fichier du LOT-1L n'est pas modifié :

> Preuve attendue : contacts bord/bord et coin/bord géométriquement constructibles : au repos et pendant une translation sans chevauchement, entre emprises toutes deux orientées N, E, S ou W (lemme L, C2 ; en translation, C1 : contact glissant sur un intervalle qui contient 0 ou 1, ou contact frontal au seul instant 0 ou 1) ; pour une emprise au cap diagonal, comme contact pur d'une translation qui chevauche par ailleurs, donc refusée (R-1, C3 (c)) ; en rotation, à des angles isolés, y compris intermédiaires (D-8 a, angle de cosinus 3/5 et de sinus 4/5 ; P-CE1). Configurations impossibles, dont l'impossibilité est vérifiée et qui ne sont pas construites : le contact sans chevauchement d'une emprise au cap diagonal avec une autre emprise ou avec un obstacle fixe, au repos ou pendant une translation sans chevauchement (lemme L, C3 (a) et (b)) ; un contact limité au milieu d'une translation entre deux emprises en position de réseau (C1). Ces impossibilités ne valent que sous leurs conditions : centres au centre des cases (1P-Q2), demi-dimensions rationnelles strictement positives, huit orientations (1P-Q3), translations d'un vecteur (±W, 0) ou (0, ±W), un seul mobile, obstacles fixes en pavés alignés à sommets rationnels ; hors de ces conditions, elles ne sont pas affirmées. Secteur tangent à un bord (distance² égale au rayon²), secteur colinéaire à une arête, rotation 45°/90°/135°/180°, orientations différentes, corps inerte traversable, conscient inapte bloquant, rectangle étroit devant large, passage diagonal en L avec autre unité orientée en diagonale et vérification de toutes les normales de séparation, ordre de passage diagonal, tests de symétrie et de proximité arbitrairement faible. TJ-26, T1K-49/53/68..71 ; MEC-0003 T24..29 en non-régression. Aucun disque circonscrit ne doit remplacer le volume réel.

Les règles de placement, d'orientation et de collision ne sont pas modifiées par cette reformulation.

*(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte ci-dessus conservé. Par la décision du propriétaire du 12 décembre 2026, message de 19:13:14 UTC : « Extension du noyau géométrique pour les rotations autour d'un pivot décentré, avec démonstration mathématique, tests indépendants et relecture. » Le domaine des prédicats exacts de rotation est étendu à un pivot strictement intérieur à l'emprise, décalé de son centre le long de la face, avec un rayon propre à chaque coin ; sans décalage, les résultats sont ceux d'avant (démonstration : `docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md` ; rapport : `docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE.md`). Les configurations impossibles énumérées ci-dessus ne sont établies que sous leurs conditions, dont des centres au centre des cases : aucune n'est revendiquée pour une emprise ancrée décalée, et le noyau n'en suppose aucune.)*

#### 8. Critères d'acceptation

Communs à toutes les tranches :
- les critères prévisionnels attribués à la tranche par `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md`, instanciés en tests exécutables avec des données et des assertions concrètes ; les sept critères `X` restent sans test positif et les deux critères `O` ne deviennent pas des assertions positives (CT-13) ;
- l'intégration du noyau est testée contre des oracles indépendants du noyau, dans les tests seulement (1P-Q4-bis) ;
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` et `bash scripts/harness/test-hooks.sh` réussis, sorties et codes de sortie consignés ; tests existants inchangés et réussis ; contrôle fumée Godot réussi, contrôles des scénarios 1 à 4 inchangés (TJ-20) ;
- CI de la PR réussie, étape « Traçabilité simulation (PR) » comprise, avec la ligne du bloc 11 ;
- relecture indépendante, par un agent distinct du producteur, sans validation finale qu'il s'accorde ;
- rapport de fin de mandat dans `docs/reviews/`.

#### 9. Exclusions

- Toutes les exclusions de la section 6 de `MEC-0005` et de la section 8 (LOT-1L), dont les événements physiques pendant un pas déjà engagé (T1K-67) : combats, ciblage, tirs, réactions, IA active, blessures, dégâts, esquives, sauts, chutes, collisions d'impact, repoussements, réveils et repositionnements G2, transitions d'état, **changements de posture**, marche non debout, verticalité, portes et connexions, surcharge, diplomatie dynamique, issue de mission, reprise d'une suspension. 1P-C-3 n'interdit pas les changements de posture : ils restent hors du premier incrément par A-4, A-7 et la section 6 de `MEC-0005`. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. L'exclusion de la « marche non debout » est **levée** pour la marche basse et la reptation par `MEC-0009`, dans son seul périmètre (tranches U1 et U2, effet à l'implémentation) ; les autres exclusions demeurent. `MEC-0005`, non acceptée, est inchangée.)*
- La perception visuelle et tout ce qui en dépend : champ de vision, ligne de vue, hauteur d'observation, distances, obscurité, fumée, camouflage ; la communication et le partage radio ; les mémoires d'unités ; la découverte de terrain fixe.
- Les calculs hors de ℚ(√2), dont l'ordre des premiers chevauchements dans une rotation (classe 5) ; aucune tolérance.
- Tout effet des relations entre camps ; toute information reçue par les camps Hostile et Neutre du fait des déplacements du Joueur.
- Tout ce que la fiche ne décrit pas.

#### 10. Mécanismes provisoires du prototype

Ces mécanismes valent pour les tranches I1 à I3. **Aucun ne devient une règle définitive du jeu** ; chacun cesse quand la mécanique correspondante est décidée par le propriétaire.

*(Annotation ajoutée le 11 décembre 2026 par le LOT-1T : tableau historique conservé. La perception visuelle, le changement de posture et le contact au repos, y compris dès la création, sont désormais décidés par `MEC-0007` (section 5 de cette fiche), qui remplace les lignes correspondantes : la perception visuelle et le changement de posture pour les unités dotées d'un profil, le contact au repos pour toutes les unités conscientes, avec ou sans profil. Les scénarios techniques d'I3, sans profil, restent donc sans perception visuelle, mais le contact au repos s'y applique. Les autres lignes restent en vigueur.)*

| Mécanisme provisoire | Limite |
|---|---|
| Aucune perception visuelle : le Joueur ne connaît une unité non-Joueur que par déclaration du scénario, blocage ou contact physique | un ennemi ou un corps proche mais non touché reste invisible ; en particulier, une unité au contact d'une unité du Joueur dès la création n'est pas révélée avant un mouvement (R5, 1P-Q10) |
| Connaissances initiales déclarées par le scénario de test | elles tiennent lieu de reconnaissance préalable ; elles ne sont pas une règle de perception |
| Aucune communication ni radio ; aucune mémoire d'unité | la vue du Joueur est la seule connaissance du camp |
| Contrôleurs Hostile et Neutre sans action | les déclarations ne s'usent jamais ; aucun camp non-Joueur n'apprend rien |
| Pas de changement de posture | une unité non debout le reste ; son ordre de marche est refusé (B-8) *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Les changements de posture ont été remplacés par `MEC-0007` (M7-C03) ; le refus de l'ordre de marche d'une unité non debout est précisé par `MEC-0009`, section 6. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))* |
| Disparition sans trace (S12) | aucune dernière position connue n'est affichée |
| Suspension sans reprise ni issue | la bataille s'arrête sur le message de suspension |

#### 11. Traçabilité et gouvernance

- **Ligne de traçabilité** d'une PR de tranche qui touche `src/Bastion.Simulation/`, seule sur sa ligne, sans puce, gras, citation ni backticks, hors de tout bloc de code : « Traçabilité simulation : MEC-0006 — tranche I1 : … » (ou I2, I3), suivie d'un résumé concret. Aucune autre ligne de traçabilité ; la qualification `TECHNIQUE` et la dérogation G-2 du LOT-1M ne s'appliquent pas.
- Chaque tranche : mandat distinct du propriétaire, branche dédiée, PR brouillon, relecture indépendante, rapport dans `docs/reviews/` ; la fusion est une autorisation distincte.
- L'état d'implémentation de la présente fiche est mis à jour, après fusion, par un lot documentaire, sous la forme d'une annotation qui conserve le texte historique, comme pour `MEC-0003` et `MEC-0004`.
- L'identifiant `MEC-0006` est permanent.

#### 12. LOT-1Q — Décisions complémentaires du propriétaire (1er décembre 2026)

*(Section ajoutée le 1er décembre 2026 par le LOT-1Q : le texte des sections 1 à 11 est conservé ; en cas d'écart, la présente section prévaut.)* Source : mandat LOT-1Q du propriétaire, §2 (`docs/mandates/BASTION-MANDAT-LOT-1Q-v1.0-transcription.md`), qui valide aussi le mandat de la tranche I1 (`docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md`).

| ID | Décision du propriétaire (citation) | Effet normatif |
|---|---|---|
| 1Q-T1 | « Confirmer Q4.18 pour le périmètre multi-unités de Bastion. Un ordre de marche ne provoque aucun changement automatique de posture. Le redressement constitue une action distincte, soumise aux conditions physiques et aux ressources nécessaires. […] » | Q4.18 (L237) s'applique à la présente fiche. Le changement de posture reste exclu du premier incrément (section 9) ; il n'est implémenté dans aucune des tranches I1 à I3. |
| 1Q-T2 | « Conserver provisoirement le comportement prévu par R5 et Q10. Reporter son réexamen à l'intégration de la perception visuelle. Ne pas considérer cette exception comme une règle définitive du système général de perception. […] » | M6-C13 inchangé : un contact limité à l'instant initial ne révèle rien. Cette règle est un **mécanisme provisoire** (section 10), à réexaminer quand la perception visuelle sera intégrée. |
| 1Q-A10.3 | « Conserver les deux motifs techniques de suspension A-10.3 et B-3. Utiliser pour les deux le même message destiné au joueur : « Bataille suspendue : aucune unité jouable. » Ne pas communiquer le motif interne de manière à révéler l'état ou l'existence d'unités adverses inconnues. Appliquer cette décision aux vues publiques, aux événements visibles, au journal du joueur, aux tests et aux scénarios de validation manuelle. Le moteur peut conserver les deux motifs distincts dans son état interne. » | M6-C06 complété : les motifs A-10.3 et B-3 restent distincts dans l'état interne ; le Joueur ne reçoit que ce message, par aucune vue, aucun événement visible ni aucun journal qui permette de distinguer les motifs (M6-C16). |
| 1Q-QF1 | « Aligner l'énergie sur les TU. Un pas refusé faute de TU ou d'énergie ne provoque aucune révélation par blocage. Cette décision modifie explicitement le comportement correspondant de R1. […] » | **Modification de R1** (section 9 de `MEC-0005`, y compris la phrase « un vrai bloqueur est révélé même sans contact », L978) : M6-C12 (a) s'applique quand le coût réel du pas dépasse les TU **ou** l'énergie de l'unité ; la puce de M6-C12 qui réservait (a) aux TU est remplacée. L'ordre des contrôles et les motifs de refus de `MEC-0003` restent inchangés. Implémentation : tranche I3. |

#### 13. Clôture de la tranche I3 (11 décembre 2026)

*(Section ajoutée le 11 décembre 2026 par le LOT-1T : le texte des sections 1 à 12 est conservé ; elle consigne la clôture de la tranche I3 sans lot documentaire indépendant, comme le demande le mandat LOT-1T, §3.)* Source : mandat LOT-1T du propriétaire, message du 11 décembre 2026 à 21:15:33 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md`), §1 et §3.

- **État d'implémentation** : tranches I1, I2 et I3 **intégrées** dans `main` : I1 par la PR nº 38 (commit de fusion `9d02c8ae674991df98867412ac48ec4660fb17d4`, 1er décembre 2026), I2 par la PR nº 39 (`9226cf893a3cafd4b31527c0af85b09d374151b7`, 5 décembre 2026), I3 et ses correctifs ergonomiques par la PR nº 41 (`0b0fcb97a1e07affa2914e7237ab09ce0cd54298`, 11 décembre 2026). Le champ « État d'implémentation » du tableau de tête, « non commencé », est historique.
- **Validations du propriétaire consignées** (mandat LOT-1T, §1 et §3) : « I1, I2, I3 et leurs correctifs ergonomiques sont validés » ; cinq essais fonctionnels d'I3 satisfaisants ; curseur tactique et deux modes de ciblage (normal et terrain) validés ; cinq essais du mode terrain satisfaisants, sans observation ; ligne « Source » conservée dans toutes les batailles.
- **Méthode** : acceptation exceptionnelle des écritures par Python précédemment vérifiées, « sans autorisation de renouveler cette méthode ».
- **Reporté** : les anomalies ergonomiques mineures restantes.
- **Suite** : les mécanismes provisoires de la section 10 remplacés par l'observation tactique sont identifiés dans `MEC-0007`, section 5 ; les autres restent en vigueur.

### MEC-0007 — Observation tactique : postures, orientation, perception visuelle tridimensionnelle

**Fiche de périmètre restreint : `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche. Elle s'ajoute à `MEC-0006`, dont elle reprend le cadre (bataille multi-unités à trois camps, carte à un seul niveau entièrement connue) et dont elle remplace explicitement certains mécanismes provisoires (section 5). `MEC-0001` à `MEC-0006` conservent leurs statuts ; `MEC-0003` et `MEC-0004` restent inchangées.**

**Provenance :** mandat du propriétaire « BASTION — MANDAT LOT-1T v1.0 — Observation tactique », message du 11 décembre 2026 à 21:15:33 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md`), qui valide les cinq paquets de décisions A à E du document de présentation `docs/reviews/LOT-1S-PRESENTATION-PERCEPTION-TACTIQUE.md` (§4, recommandations « Reco. CC ») et demande, à son §3, de « Créer une fiche MEC-0007 consacrée à l'observation tactique, dans le périmètre des décisions validées ». Complété par l'autorisation de travail autonome du même jour, message de 21:18:58 UTC (`docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-AUTORISATION-NUIT-transcription.md`). Le texte de la fiche a été rédigé par le coordinateur du LOT-1T et soumis à la relecture indépendante du lot ; il consigne ces décisions sans règle supplémentaire, à l'exception des précisions techniques marquées « (technique) », choisies dans le périmètre autorisé (`CLAUDE.md` §2 et §9).

| Champ | Valeur |
|---|---|
| Système | Combat tactique : observation. Changements de posture, rotation volontaire sur place, hauteurs d'observation, lignes de vue tridimensionnelles, obstacles de hauteur variable, perception visuelle orientée, composition avec la détection physique de `MEC-0006`. |
| Description | Chaque unité dotée d'un profil voit, dans un champ orienté et à une portée configurables, les unités dont l'un des points visés est relié à ses yeux par une ligne de vue tridimensionnelle dégagée. Les obstacles masquent selon leur hauteur ; les unités et les corps ne masquent pas. La vue s'ajoute aux sources de connaissance d'I3 et se partage aussitôt dans le camp. Les unités changent de posture et pivotent sur place par des actions distinctes et payantes, soumises à l'espace disponible. Une marche s'interrompt à la découverte visuelle d'un nouvel ennemi. |
| Classe | `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ci-dessous. |
| Fonctionnement de référence et preuves | Règles de Bastion : `MEC-0006` et ses renvois ; paquets A à E du document de présentation. OXCE et Kowlting ne sont cités que par les analyses existantes ; aucune fidélité à OXCE n'est revendiquée, et rien n'est repris d'OXCE ni des jeux X-COM : ni code, ni données, ni assets (D4). |
| Changement demandé | Implémenter et tester, dans `Bastion.Simulation` et dans le client Godot, les comportements de la section 3, et eux seuls, avec un scénario jouable intégré (mandat §10). |
| Décision du propriétaire | acceptée — pour le seul périmètre de cette fiche, le 11 décembre 2026 : mandat LOT-1T v1.0 du propriétaire, message de 21:15:33 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-transcription.md`) : « Le propriétaire valide les cinq paquets A à E présentés pour le LOT-1T. » ; « Créer une fiche MEC-0007 consacrée à l'observation tactique, dans le périmètre des décisions validées ci-dessous. » Cette décision n'accepte ni `MEC-0001`, ni `MEC-0002`, ni `MEC-0005` dans leur ensemble. Décision complémentaire du 12 décembre 2026, message de 09:26:25 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-CORRECTION-EMPRISE-COUCHEE-transcription.md`), après une anomalie confirmée à la validation manuelle : « Retenir une emprise de 600 mm de largeur, 1 200 mm de profondeur et 500 mm de hauteur pour le profil expérimental. » ; « La longueur du corps doit suivre l'orientation du personnage. » ; « Appliquer également cette cohérence aux corps morts ou inconscients en posture couchée. » (section 6). Décision complémentaire du 12 décembre 2026, message de 12:15:01 UTC (mandat LOT-1T v1.1, transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-transcription.md`) : « Le propriétaire valide les derniers arbitrages relatifs à MEC-0007 et autorise leur implémentation dans le cadre du présent mandat. » ; « Modifier explicitement M7-C02. » ; « Ajouter une commande permettant d'orienter directement le personnage sélectionné vers une case désignée. » (section 2, décisions du 12 décembre 2026 ; M7-C01, M7-C02, M7-C04, M7-C06 ; section 6). Décision complémentaire du 12 décembre 2026, message de 15:10:42 UTC (dernières observations de validation du LOT-1T, transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-OBSERVATIONS-VALIDATION-transcription.md`) : « Retenir comme nouvelle proposition expérimentale un gabarit humain couché de 600 × 1 800 × 500 mm, sous réserve de confirmation du propriétaire par transmission du présent mandat. » ; « Adapter le décalage longitudinal des yeux au nouveau gabarit afin que leur position reste cohérente avec celle de la tête. » ; « La position des yeux est validée » (section 6). Décision complémentaire du 12 décembre 2026, message de 19:13:14 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md`), après l'étude `docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md` : « Ancrage du personnage couché par la tête, avec extension du corps vers l'arrière, pour les personnages conscients, inconscients et morts. » ; « Conservation des collisions selon les volumes physiques réels, y compris en diagonale. Aucune réservation exclusive des deux cases. » ; « Extension du noyau géométrique pour les rotations autour d'un pivot décentré, avec démonstration mathématique, tests indépendants et relecture. » ; « Actualisation des décisions concernées dans le registre. » Intégration autorisée le 12 décembre 2026, message de 20:45:55 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md`), « Si et seulement si l'extension du noyau est démontrée, vérifiée et jugée conforme par la relecture indépendante » (M7-C01 à M7-C04 ; section 6). |
| Périmètre autorisé | Les sections 3 (comportements), 4 (invariants) et 6 (données expérimentales) ci-dessous, et elles seules. |
| Éléments exclus | La section 7, tout ce que la fiche ne décrit pas. |
| Tests de référence | Aucun : aucune fidélité à OXCE n'est revendiquée. `MEC-0003`, `MEC-0004`, `MEC-0006`, leurs tests et les scénarios Godot 1 à 9 servent de références de non-régression, sauf les assertions directement concernées par la section 5. |
| Tests de modification | Critères de la section 8. |
| État d'implémentation | en cours — LOT-1T, branche `claude/lot-1t-observation-tactique`. |

#### 1. Articulation avec les autres fiches

- **`MEC-0006`** reste en vigueur pour tout ce que la présente fiche ne modifie pas : phases, sélection, marche multi-unités, blocages et rencontres (M6-C12, M6-C13), non-fuite, invariants. Les mécanismes provisoires de sa section 10 que la présente fiche remplace sont listés en section 5 ; les autres sont maintenus.
- **`MEC-0003`** gouverne toujours la marche, ses coûts et l'ordre des contrôles d'un pas, inchangés. La carte reçoit une hauteur par case infranchissable, qui ne sert qu'à la ligne de vue : une case infranchissable reste infranchissable quelle que soit sa hauteur (contrôle en plan inchangé).
- **`MEC-0004`** est inchangée.
- **Client Godot :** il consomme les résultats du moteur et ne recalcule aucune règle de perception, de collision ni de coût (`CLAUDE.md` §7, M6-I01).

#### 2. Décisions du propriétaire (11 décembre 2026)

Les paquets A à E sont ceux du §4 du document de présentation ; le mandat les valide en bloc et les précise. En cas d'écart, le texte du mandat prévaut.

| Décision | Contenu validé (document de présentation, « Reco. CC ») | Précision du mandat LOT-1T (extraits exacts) |
|---|---|---|
| A1 | incrément conjoint : postures, yeux, ligne de vue 3D, blocs bas et vision ensemble | §4 : « Développer conjointement […] » ; §11 : deux tranches techniques internes possibles, sans nouvelle validation |
| A2 | les scénarios d'I3 restent sans perception visuelle ; un scénario avec vision est ajouté | §4 : « Préserver les scénarios techniques d'I3 sans perception visuelle et créer un scénario jouable avec perception visuelle. » « Les comportements explicitement remplacés par les nouvelles décisions, notamment le contact initial, doivent évoluer. Ne pas conserver artificiellement deux règles contradictoires pour maintenir d'anciennes assertions. » |
| A3 | ce que voit une unité entre aussitôt dans la vue du camp, sans radio | §4 : « Les informations observées sont immédiatement partagées au sein du camp concerné. Ne pas introduire de communication radio. » |
| A4 | la même règle pour tous les camps | §4 : « Appliquer les mêmes règles de perception à tous les camps. » |
| B1 | cône orienté, angle configurable, 90° pour les essais, limite comprise | §5 : « Retenir 90° comme valeur initiale d'expérimentation, et non comme valeur d'équilibrage définitive. » |
| B2 | rotation sur place payante par huitième de tour, contrôle du volume balayé, refus révélateur comme M6-C12 | §5 : « huit orientations ; coût configurable en TU ; contrôle physique du volume balayé ; refus atomique en cas d'impossibilité. » |
| B3 | disparition sans trace (S12) conservée | §5 : « Conserver provisoirement la disparition sans trace […] Ne pas introduire de marqueur de dernière position connue dans ce lot. » |
| C1 | hauteur des yeux par type et par posture ; valeurs de test 1 650, 1 050 et 350 mm pour le profil Q1.6 | §6 : « Prévoir des hauteurs d'yeux configurables par type de personnage et posture. » |
| C2 | points visés : sommet et mi-hauteur sur l'axe, quatre coins du dessus | §6 : « Utiliser plusieurs points représentatifs du volume de la cible, selon la solution simple proposée dans le document de conception. » |
| C3 | murs opaques sur toute leur hauteur ; hauteur par bloc, 3 000 mm par défaut ; blocs bas infranchissables, transparents au-dessus de leur hauteur ; unités et corps ne masquent pas | §6 : murs pleins, caisses et murets ; « Un obstacle bas peut masquer un personnage agenouillé sans masquer un personnage debout. La visibilité effective doit découler de la géométrie, et non d'une règle forfaitaire liée à la posture. » « les unités et les corps ne constituent pas des obstacles visuels » |
| C4 | le frôlement laisse passer la vue ; passer entre deux obstacles joints est bloqué | §6 : « le frôlement d'un obstacle ne bloque pas à lui seul la vision ; aucun passage visuel artificiel entre deux obstacles jointifs » |
| C5 | seule la géométrie joue, sans niveau de couverture ni bonus de posture | §6 : « aucun bonus forfaitaire de couverture ou de précision. » « Ces modalités ne constituent pas des choix définitifs pour les futures mécaniques de combat. » |
| D1 | six transitions directes | §7 : « Autoriser les six transitions directes. » |
| D2 | coûts fixes de test par type et par transition : 4 TU par transition simple, 8 TU de couché à debout, 0 d'énergie | §7 : « Les coûts de posture et les hauteurs d'observation proposés dans le document de conception constituent des données expérimentales configurables. » |
| D3 | changement sans place refusé sans coût ; bloqueurs cachés révélés après le contrôle des ressources | §7 : « Un changement impossible est refusé sans coût. En cas d'obstacle constitué par une unité cachée, appliquer les principes de détection par blocage d'I3, après vérification des ressources. » |
| D4 | marche non debout maintenue exclue (B-8) | §7 : « Conserver l'interdiction de redressement automatique lors d'un ordre de marche. La marche agenouillée et la reptation restent hors périmètre. » *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. Exclusion **levée** pour la marche basse et la reptation par `MEC-0009`, dans son seul périmètre. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))* |
| E1 | le contact au repos révèle, à la création et à chaque réévaluation | §8 : « Une unité consciente peut détecter une autre unité avec laquelle elle est physiquement en contact, y compris au repos et dès l'initialisation. Cette décision remplace le mécanisme provisoire relatif au contact initial. » |
| E2 | voir un Hostile jusque-là inconnu arrête l'ordre à la fin du pas ; corps et Neutres n'arrêtent rien | §8 : « achever le pas accepté ; conserver le coût de ce pas ; interrompre les pas suivants ; restituer clairement la cause de l'interruption ; rendre la main au joueur. Ne pas interrompre un déplacement pour la seule découverte d'un corps ou d'une unité neutre. » |
| E3 | réévaluation à la création et après chaque pas, rotation ou changement de posture ; jamais sur une sélection, une fin de phase ou un changement de tour | §8 : « Ne pas recalculer inutilement la perception lors d'une simple sélection. » |
| E4 | portée configurable par type, sans éclairage ; terrain fixe connu (B-7) | §12 : éclairage et découverte progressive du terrain exclus |
| États des observateurs | — | §8 : « Les unités mortes ou inconscientes ne produisent ni ne maintiennent d'information par observation ou contact. Elles restent elles-mêmes susceptibles d'être découvertes par des unités conscientes. La disparition de leur contribution ne doit pas annuler les autres sources valides. » |

**Décisions du 12 décembre 2026** (mandat LOT-1T v1.1, message de 12:15:01 UTC, transcription `docs/mandates/BASTION-MANDAT-LOT-1T-v1.1-transcription.md`). Elles s'ajoutent au tableau ci-dessus sans en effacer le texte ; en cas d'écart, elles prévalent.

| Sujet | Extraits exacts du mandat LOT-1T v1.1 | Inscription |
|---|---|---|
| Emprise couchée (§2) | « Confirmer la correction déjà réalisée » ; « La longueur du corps suit l'orientation du personnage. » « Cette décision s'applique à toutes les unités humaines couchées utilisant ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes. » « La correction de P4 dans le scénario de la touche 5 est explicitement validée. » « Conserver la possibilité de définir d'autres dimensions pour de futures morphologies. » | section 6 |
| Représentation des corps (§3) | « Faire correspondre la représentation graphique et le ciblage des corps à leur volume physique. » « Distinguer clairement les trois situations » : couché volontairement, inconscient, mort. « Ne modifier aucune règle de franchissement, de collision ou de perception des corps du seul fait de cette évolution graphique. » | client seulement ; aucune règle modifiée |
| Position des yeux (§4) | « Modifier explicitement M7-C02. » « L'origine de la vision d'un personnage couché doit se situer au niveau de sa tête, et non au centre de son corps. » « Prévoir une position d'observation configurable par type de personnage et posture » (hauteur, décalage longitudinal, décalage latéral). « Pour les personnages debout et agenouillés, conserver les positions actuelles. » « Ne pas utiliser les 420 mm relevés précédemment comme constante universelle. » « La position des yeux doit suivre les huit orientations du personnage. » « Le client doit représenter le secteur de vision à partir de la position d'observation fournie par le moteur. » « Cette évolution prépare la future origine des lignes de tir, sans introduire de mécanique de combat. » | M7-C01, M7-C02, M7-C06, section 6 |
| Rotation vers une case (§5) | « Ajouter une commande permettant d'orienter directement le personnage sélectionné vers une case désignée. » « Réutiliser les mécanismes de rotation existants de MEC-0007 » ; « Conserver les commandes Z et X. » « Ne pas modifier la règle actuelle du demi-tour. » | M7-C04 |
| Bandeau d'événements (§6) | « Revoir la présentation du bandeau d'événements afin qu'il ne masque pas la zone tactique utile. » | client seulement ; aucune règle modifiée |
| Paramètres (§7) | portée 18 m, champ 90°, 1 TU par huitième, caisses 1 300 mm, murets 1 000 mm, yeux à 1 650, 1 050 et 350 mm, 4 TU par transition simple, 8 TU entre debout et couché, énergie nulle : « Ces valeurs restent configurables et expérimentales. Elles ne constituent pas un équilibrage définitif. » | section 6 |

#### 3. Comportements observables

- **M7-C01 — Profils** (C1, D2, B1, B2, E4). Un scénario peut donner à chaque unité le profil de son type : volume et hauteur des yeux pour chacune des trois postures, angle du champ de vision, portée visuelle, coût en TU d'un huitième de tour de rotation volontaire et coûts en TU et en énergie des six transitions de posture. La création (M6-C01) refuse en entier, avec explication, un profil invalide (nom de type vide, hauteur des yeux hors de 1 mm à la hauteur du volume, angle autre que 90, 180, 270 ou 360°, portée ou coût négatifs) et une unité dont le volume n'est pas celui de son profil pour sa posture. Une unité sans profil ne voit rien et ne peut ni changer de posture ni pivoter sur place (refus technique de la commande) ; elle peut être vue et détecte par contact. *(Technique : le refus des actions d'une unité sans profil, faute de coût et de volume définis ; les angles de 90, 180, 270 et 360° sont les seuls qui gardent un test exact par comparaisons linéaires avec huit orientations, M6-I04.)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : texte historique conservé. **Complétée** par la décision du propriétaire du 12 décembre 2026 (section 2) : pour chaque posture, le profil donne la position d'observation de M7-C02 modifiée, soit la hauteur des yeux et deux décalages, longitudinal et latéral, nuls par défaut. La création refuse aussi un profil dont l'œil d'une posture n'est pas strictement à l'intérieur de l'emprise de cette posture. (Technique : intérieur strict, deux fois la valeur absolue du décalage longitudinal inférieure à la profondeur et deux fois celle du décalage latéral inférieure à la largeur, pour que l'œil reste dans le volume de l'unité.))* *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : textes conservés. **Complétée** : le volume de chaque posture porte aussi son ancrage, décalage du centre du volume depuis le centre de la case le long de la face (A1 annotée, `MEC-0003`), nul par défaut ; un décalage dont la valeur absolue atteint la demi-profondeur du volume est invalide, comme une dimension nulle, pour que le centre de la case, pivot des rotations, reste à l'intérieur du volume. La position d'observation reste donnée depuis le centre du volume, et l'intérieur strict de l'œil s'apprécie, comme avant, par rapport à ce centre. (Technique : domaine démontré du noyau à pivot décentré, CT-08 annoté dans `MEC-0006`.))*
- **M7-C02 — Yeux et points visés** (C1, C2). L'œil d'une unité est sur l'axe vertical du centre de sa case, à la hauteur des yeux de sa posture courante. Les points visés d'une unité sont le centre du dessus et le centre à mi-hauteur, sur l'axe, et les quatre coins du dessus de son volume réel orienté. *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : texte historique conservé. **Modifiée** par la décision du propriétaire du 12 décembre 2026 (section 2 : « Modifier explicitement M7-C02. »). Règle en vigueur pour l'œil : l'œil d'une unité est à la position d'observation de sa posture courante (M7-C01) : à la hauteur des yeux au-dessus du sol, et décalé, depuis le centre de sa case, du décalage longitudinal vers sa face et du décalage latéral vers sa droite, dans le repère de son orientation (A8) ; il suit donc les huit orientations. Pour un personnage couché, l'origine de la vision est au niveau de sa tête, et non au centre de son corps (section 6). Les points visés sont inchangés. (Technique : coordonnées exactes, dans ℚ(√2) pour une orientation diagonale, sans tolérance, M7-I02 ; avec les données expérimentales de la section 6, une unité debout ou agenouillée garde l'œil sur l'axe du centre de sa case, ses décalages y étant nuls.))* *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : textes conservés. Les décalages de la position d'observation se comptent depuis le centre du volume de la posture courante, qui est le centre de la case décalé selon l'ancrage (A1 annotée, `MEC-0003`) ; sans ancrage décalé, c'est le centre de la case, comme ci-dessus. Les points visés « sur l'axe » sont sur l'axe vertical du centre du volume réel, et les quatre coins sont ceux du volume réel ancré. Avec les données de la section 6, l'œil du couché est au centre de sa case de référence, à 350 mm du sol : sa position horizontale ne change pas avec la posture.)*
- **M7-C03 — Changement de posture** (D1 à D4, Q4.18, 1Q-T1, B-8). Pendant la phase Joueur, une unité du Joueur apte passe directement de l'une à l'autre des trois postures par une action distincte. Contrôles, dans cet ordre : refus de la commande comme pour la sélection (M6-C07, M6-C16), unité sans profil ; posture demandée égale à la posture courante (rien n'est fait) ; coût de la transition supérieur aux TU, puis à l'énergie de l'unité, sans révélation ; place : le volume de la nouvelle posture, centré sur la case et orienté comme l'unité, ne doit chevaucher intérieurement ni un obstacle fixe ni le volume d'une unité consciente, le contact étant admis et les corps traversables. Faute de place, le changement est refusé sans coût et les unités cachées en cause sont révélées par obstruction (M6-C12 (b) et (c) : la révélation dure jusqu'au premier pas de marche accepté de l'unité). Accepté, il débite le coût, actualise le volume et la hauteur des yeux et réévalue la perception (M7-C09). Un ordre de marche d'une unité non debout reste refusé, sans redressement automatique (B-8, 1Q-T1). *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : texte historique conservé. « Centré sur la case » se lit désormais « placé sur la case selon l'ancrage » (A1 annotée, `MEC-0003`) : en se couchant, le corps s'étend de la case de référence vers l'arrière ; en se relevant ou en s'agenouillant, le volume revient centré. Seul le volume final est contrôlé, comme avant : une unité peut se coucher face à un obstacle quand l'espace arrière est libre, et se coucher dos à un obstacle proche est refusé.)* *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. La dernière phrase (« Un ordre de marche d'une unité non debout reste refusé, sans redressement automatique ») est **précisée** par `MEC-0009` (M9-C01, section 6) : l'ordre s'exécute dans la posture, sans changement automatique de posture, pour une unité dont le profil définit un mode ; le refus subsiste sinon. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*
- **M7-C04 — Rotation volontaire sur place** (B2). Une unité du Joueur apte pivote sur place vers l'une des huit orientations, par le plus court chemin, au coût de son profil par huitième de tour (sans énergie). Pour un demi-tour, le sens horaire est retenu s'il est libre sur la vue du Joueur, sinon le sens antihoraire ; si aucun ne l'est, la rotation est refusée. Contrôles, dans cet ordre : refus de la commande comme pour M7-C03 ; orientation inchangée ; TU insuffisantes, sans révélation ; volume balayé dans le sens retenu, contrôlé sur l'état réel sans repli sur l'autre sens (comme le passage figé d'A-6). Bloquée, la rotation est refusée sans coût et les unités cachées qui bloquent sont révélées par obstruction, comme en M7-C03. Acceptée, elle débite le coût, restitue les rencontres de la rotation (M6-C13 appliquée à cette rotation) et réévalue la perception. *(Technique : la restitution des rencontres d'une rotation volontaire, par analogie avec la rotation préparatoire d'un pas ; le choix du sens sur la vue du Joueur évite qu'une unité cachée l'influence, M6-C16. Le volume d'une unité étant un rectangle centré sur sa case, les deux sens d'un demi-tour balaient la même région : un demi-tour accepté est toujours restitué dans le sens horaire, et la branche antihoraire de la règle n'a pas d'effet observable.)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : texte historique conservé. **Complétée** par la décision du propriétaire du 12 décembre 2026 (section 2) : l'orientation visée peut aussi être désignée par une case. L'unité pivote alors vers celle des huit orientations qui pointe vers la case désignée, puis la présente règle s'applique sans changement : chemin, coût par huitième, demi-tour, ordre des contrôles, volume balayé, refus sans coût, révélation par obstruction, rencontres et réévaluation de la perception. Désigner sa propre case laisse l'orientation inchangée (refus « orientation inchangée »). (Technique : l'orientation retenue est celle dont le secteur de 45°, centré sur elle, contient la direction du centre de la case de l'unité vers le centre de la case désignée ; aucune direction entre deux centres de cases ne tombe sur une limite de secteur, la tangente de 22,5° étant irrationnelle, d'où un rattachement exact et sans ambiguïté. La case désignée n'est soumise à aucun contrôle de carte ni de connaissance, et sa désignation ne révèle rien.))* *(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : textes conservés. Le pivot reste le centre de la case de référence ; pour une unité couchée, c'est sa tête, et le corps tourne autour d'elle. La note technique sur le demi-tour ne vaut que pour un volume centré sur sa case : pour un volume ancré décalé, chaque sens d'un demi-tour balaie son propre côté, et le repli antihoraire de la règle a un effet observable. (Technique : noyau étendu à un pivot strictement intérieur au volume, CT-08 annoté dans `MEC-0006`.))*
- **M7-C05 — Ligne de vue tridimensionnelle** (C3, C4, C5). Elle relie l'œil de l'observateur à un point visé de la cible, en millimètres, sans tolérance. Les obstacles visuels sont les cases infranchissables, prismes de leur hauteur (3 000 mm par défaut), et les murs, prismes de leur pavé de collision et de hauteur pleine ; les unités et les corps ne masquent pas. La ligne est bloquée si et seulement si, hors de ses deux extrémités, elle passe à l'intérieur d'un obstacle au-dessous de sa hauteur, ou dans la jonction de deux obstacles dont les bases se touchent sans se chevaucher, au-dessous de la plus basse de leurs hauteurs. Frôler une face, une arête, un coin ou le dessus d'un obstacle laisse donc passer la vue ; passer entre deux obstacles jointifs ne la laisse pas passer. Aucun niveau de couverture ni aucun bonus de posture : la visibilité découle de la géométrie. *(Technique : définition exacte de C4.)*
- **M7-C06 — Perception visuelle** (B1, E4, A3, A4). Une unité consciente voit une autre unité si au moins un point visé de celle-ci est dans son champ (secteur horizontal de l'angle du profil, centré sur son orientation, limites comprises), à une distance de ses yeux au plus égale à sa portée, et relié à ses yeux par une ligne de vue dégagée. Ce qu'une unité voit entre aussitôt dans la vue de son camp, sans radio. La règle est la même pour les trois camps. *(Technique : la distance est la distance en trois dimensions entre l'œil et le point visé.)* *(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : texte historique conservé. Le sommet du champ et l'origine de la distance et de la ligne de vue sont l'œil de M7-C02 modifiée, décalé pour un personnage couché. Le client représente le secteur de vision à partir de cette position d'observation, fournie par le moteur pour les seules unités de son camp (M7-C10).)*
- **M7-C07 — Contact au repos** (E1). Un camp connaît une unité d'un autre camp qu'au moins une de ses unités conscientes touche, ou, pour un corps, touche ou recouvre, y compris au repos et dès la création ; le contact est réévalué à chaque événement de la section M7-C09. La rencontre de M6-C13 reste un déclencheur transitoire du pas (ou de la rotation) où elle survient.
- **M7-C08 — Découverte pendant la marche** (E2). Après un pas accepté d'un ordre de marche, si le Joueur voit une unité Hostile consciente qu'il ne connaissait par aucune source avant ce pas et qu'il reste des pas à exécuter, l'ordre s'interrompt : le pas reste acquis et payé, les pas suivants ne sont pas tentés, la cause est restituée et la main revient au Joueur. Ni un corps, ni une unité Neutre, ni une révélation par rencontre ou par obstruction n'interrompent la marche (Q4.20 maintenue pour elles). *(Technique : « ennemi » désigne, pour le Joueur, le camp Hostile ; les relations restent des libellés non interprétés, QO-14.)*
- **M7-C09 — Composition des sources, états des observateurs et moments** (E1, E3, M6-C14). Un camp connaît une unité d'un autre camp par déclaration, obstruction, contact (M7-C07) ou vue (M7-C06) ; la rencontre reste transitoire. L'unité figure dans la vue du camp tant qu'au moins une source est active ; la disparition d'une source n'annule pas les autres ; sans source, elle redevient cachée sans trace ni dernière position (S12) ; aucune mémoire d'unité n'existe. Les unités mortes ou inconscientes ne produisent ni ne maintiennent aucune information par vue ou contact ; elles restent découvrables. La vue et le contact sont réévalués à la création, après chaque pas, accepté ou refusé, et après chaque changement de posture ou rotation, acceptés ou refusés ; jamais par une sélection, une demande de zone, une fin de phase ou un changement de tour.
- **M7-C10 — Planification et non-fuite** (M6-C15, M6-C16, M6-I09). La zone, le chemin et le passage d'une unité du Joueur tiennent compte de toutes les unités qu'il connaît, vues ou au contact comprises. Rien de ce que reçoit le Joueur (vues, zone, chemin, passage, sens d'une rotation, motif de refus, message, restitution, interruption) ne dépend d'une unité qu'il ne connaît pas, sauf au moment et dans la mesure où une règle la lui révèle. Les vues des autres camps ne lui sont pas présentées ; le client peut les montrer dans son seul panneau de débogage.

#### 4. Invariants

- **M7-I01** — Les invariants M6-I01 à M6-I09 restent applicables, M6-I03 étant étendu à `MEC-0006` : ses comportements non remplacés par la section 5 restent inchangés.
- **M7-I02** — Arithmétique exacte et tolérance nulle pour la ligne de vue, le champ, la portée et la place d'une posture (1P-C-1) ; aucune décision de jeu ne dépend d'une virgule flottante. Le noyau géométrique n'est étendu qu'aux tests de la ligne de vue (segments en trois dimensions contre les obstacles, mandat §6), auxquels s'ajoutent, dans le même module, les comparaisons linéaires exactes du champ et de la portée.
- **M7-I03** — La perception ne dépend que de l'état physique (positions, orientations, postures, états, carte) et des profils ; elle n'est pas recalculée par une commande sans effet physique.
- **M7-I04** — Un refus d'action ne modifie ni l'unité, ni ses ressources ; seule la connaissance acquise par obstruction peut changer (M6-I06).

#### 5. Mécanismes provisoires et règles de `MEC-0006` remplacés

| Règle ou mécanisme de `MEC-0006` | Remplacement par `MEC-0007` |
|---|---|
| Section 10 : « Aucune perception visuelle » ; section 9 : perception visuelle, champ, ligne de vue, hauteur d'observation, distances | M7-C02, M7-C05, M7-C06 pour les unités dotées d'un profil. Les scénarios techniques d'I3, sans profil, restent sans perception visuelle (A2). |
| Section 10 : « Pas de changement de posture » ; section 9 : changements de posture | M7-C03. |
| R5, 1P-Q10 (« Un contact au seul instant initial ne déclenche pas de révélation »), 1Q-T2 et la limite de la section 10 (« une unité au contact d'une unité du Joueur dès la création n'est pas révélée avant un mouvement ») | M7-C07 : le contact au repos révèle, dès la création. M6-C13 garde sa définition de la rencontre, désormais redondante pour un contact déjà établi au repos. |
| M6-C14, source « contact maintenu » : « cette source maintient la visibilité d'une unité déjà révélée et n'en révèle jamais une encore cachée » ; « au moins une unité du Joueur » | M7-C07 et M7-C09 : le contact est une source à part entière ; seules les unités conscientes y contribuent. |
| M6-C08, section 9 et section 10 : les autres camps ne connaissent que leurs déclarations ; « toute information reçue par les camps Hostile et Neutre » | A4 : vue et contact s'appliquent à tous les camps (sans effet sur les contrôleurs, toujours sans action). |
| Q4.20 telle que reprise par M6-C13 (une révélation n'interrompt pas la marche) | M7-C08 pour la seule découverte visuelle d'un ennemi ; Q4.20 reste applicable aux autres révélations. |
| Maintenus | S12 (disparition sans trace, B3), absence de radio et de mémoire d'unité, contrôleurs Hostile et Neutre sans action, connaissances déclarées, suspension sans reprise, marche debout seulement (B-8). *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. « Marche debout seulement » est levée pour la marche basse et la reptation par `MEC-0009`. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))* |

#### 6. Données expérimentales du scénario jouable

Données de scénario, configurables, **non définitives** (mandat §5 et §7) : profil de test « fantassin », en largeur × profondeur × hauteur selon A8 : debout 600 × 600 × 1 800 mm et agenouillé 600 × 600 × 1 200, volumes de Q1.6 ; couché 600 × 1 200 × 500, la longueur du corps dans le sens de son orientation (décision du propriétaire du 12 décembre 2026) ; yeux à 1 650, 1 050 et 350 mm (C1) ; champ de 90° (B1) ; transitions debout ↔ agenouillé et agenouillé ↔ couché à 4 TU, debout ↔ couché à 8 TU, sans énergie (D2). Les valeurs suivantes, que le document de présentation ne chiffrait pas, sont des choix de test du coordinateur à juger à l'essai : portée de 18 000 mm, rotation à 1 TU par huitième de tour, caisses de 1 300 mm et murets de 1 000 mm. Elles ne constituent pas un équilibrage.

Emprise couchée (décision du propriétaire du 12 décembre 2026, en tête de fiche) : la première rédaction de cette section donnait « couché 1 200 × 600 × 500 », lecture littérale de Q1.6 selon A8, qui mettait la longueur du corps en travers de son orientation ; à la validation manuelle, le propriétaire a constaté que la représentation graphique du personnage couché était perpendiculaire à son emprise physique. La correction porte sur la donnée du profil, sans rotation graphique et sans modification de règle. Par la même décision, les corps morts ou inconscients en posture couchée des scénarios d'essai ont la même emprise de 600 × 1 200 × 500 mm, longue dans le sens de leur orientation.

*(Annotation ajoutée le 12 décembre 2026 par le LOT-1T v1.1 : textes historiques ci-dessus conservés. Décision du propriétaire du 12 décembre 2026, section 2.)*
- **Valeurs confirmées.** Portée de 18 000 mm, rotation à 1 TU par huitième de tour, caisses de 1 300 mm et murets de 1 000 mm, données plus haut comme choix de test du coordinateur, sont confirmées par le propriétaire avec le champ de 90°, les hauteurs des yeux et les coûts de posture : « Ces valeurs restent configurables et expérimentales. Elles ne constituent pas un équilibrage définitif. »
- **Emprise couchée.** L'emprise de 600 × 1 200 × 500 mm, longue dans le sens de l'orientation, vaut pour toutes les unités humaines couchées utilisant ce gabarit, avec ou sans profil, conscientes, inconscientes ou mortes ; la correction de P4 dans le scénario de la touche 5 est validée. Les dimensions restent une donnée de chaque profil ou de chaque unité : d'autres morphologies pourront en définir d'autres.
- **Positions d'observation** (M7-C02 modifiée), hauteur au-dessus du sol, décalage longitudinal vers la face, décalage latéral vers la droite : debout 1 650, 0, 0 et agenouillé 1 050, 0, 0 (positions antérieures conservées) ; couché 350, 450, 0. Le décalage de 450 mm du couché est une valeur expérimentale du développeur : l'œil est à 150 mm en retrait de l'extrémité avant du corps de 1 200 mm, au niveau de la tête, que le client dessine centrée sur l'œil. Ce n'est pas une constante : chaque profil donne la position d'observation de chacune de ses postures.

*(Annotation ajoutée le 12 décembre 2026 par les dernières observations de validation du LOT-1T : textes ci-dessus conservés. Décision du propriétaire du 12 décembre 2026, message de 15:10:42 UTC, en tête de fiche.)*
- **Gabarit couché.** « Retenir comme nouvelle proposition expérimentale un gabarit humain couché de 600 × 1 800 × 500 mm, sous réserve de confirmation du propriétaire par transmission du présent mandat. » ; « Ne pas raccourcir artificiellement le personnage pour le faire tenir dans sa case. » ; « Appliquer le même gabarit aux unités humaines couchées concernées, conscientes, inconscientes ou mortes. » Le mandat ayant été transmis, l'emprise de 600 × 1 800 × 500 mm, longue dans le sens de l'orientation, remplace celle de 600 × 1 200 × 500 mm pour le profil expérimental et pour toutes les unités humaines couchées de ce gabarit, avec ou sans profil. Le corps dépasse de sa case de 150 mm devant et derrière ; les règles de collision existantes, inchangées, s'appliquent à ce volume : il ne se pose ni ne se couche là où il chevaucherait un obstacle fixe, le bord de la carte ou une unité consciente, et sa rotation balaie un volume plus grand. Valeurs expérimentales, configurables, non définitives.
- **Position d'observation couchée.** « Adapter le décalage longitudinal des yeux au nouveau gabarit afin que leur position reste cohérente avec celle de la tête. » Couché : 350, 750, 0 ; l'œil reste à 150 mm en retrait de l'extrémité avant du corps, au niveau de la tête. Debout et agenouillé inchangés. Le message du propriétaire se termine par « La position des yeux est validée ».

*(Annotation ajoutée le 12 décembre 2026 par l'intégration de l'ancrage du couché (LOT-1T) : textes ci-dessus conservés. Décision du propriétaire du 12 décembre 2026, message de 19:13:14 UTC, et autorisation du même jour, 20:45:55 UTC, en tête de fiche.)*
- **Ancrage couché.** Le volume couché de 600 × 1 800 × 500 mm, du profil comme des unités sans profil, conscientes, inconscientes ou mortes, est ancré par la tête : son centre est 750 mm derrière le centre de la case de référence, le long de la face (décalage −750 mm, donnée du volume). En orientation cardinale, il couvre 900 mm de la case de référence et 900 mm de la case arrière, sans déborder ni devant ni sur les côtés ; en diagonale, il passe au-dessus du coin commun et déborde un peu sur les deux cases latérales. Les deux cases servent à la lecture et à la désignation ; aucune n'est réservée : collisions, contacts, vue et occupation restent jugés sur le volume réel.
- **Position d'observation couchée.** Inchangée dans le corps : 350, 750, 0 depuis le centre du volume (M7-C02 annotée), donc au centre de la case de référence. L'œil ne se déplace plus horizontalement quand l'unité se couche, s'agenouille ou se relève.
- **Scénarios.** Touche 0 (« observation tactique », les deux copies de `ObservationScenario.cs`) : C1 revient de (14,1) à (15,1), face à l'est, la colonne qu'il occupait avant les dernières observations ; ancré, son corps s'étend sur (14,1) et reste dans la carte, alors qu'ancré en (14,1) il aurait les pieds à 17,85 m de P1, qui le verrait dès la création. H4 reste en (14,3), face à l'ouest, le corps sur (15,3). Touches 5 à 9 : aucune position modifiée. Les objectifs du scénario, dont la découverte conjointe de N1 et C1 au pas 1 et l'interruption au pas 7 (32 / 60 TU), sont conservés ; des données de test sont déplacées au minimum (rapport LOT-1T, §20).
- **Consolidation** (puce ajoutée le 13 décembre 2026 par la consolidation du LOT-1T ; autorisation du 12 décembre 2026, 20:45:55 UTC, priorité 3 ; rapport LOT-1T, §21) : constats, aucune règle nouvelle. Touche 0 : P4, à genou en (1,7) face à sa caisse, se couche (4 TU) : tête en (1,7), corps sur (0,7), extrémité avant à 600 mm de la caisse, ce que le corps centré refusait ; debout (8 TU), il voit H3 par-dessus la caisse ; l'œil reste au centre de la case à chaque posture. Couché face à la caisse, P4 n'est vu de personne ; tourné de côté, ses pieds dépassent l'abri de la caisse et H3 le voit, sans que le Joueur voie H3.


#### 7. Exclusions

Mandat LOT-1T, §12 : combat et tirs, armement et inventaire, blessures et dégâts, tir de réaction, intelligence artificielle active, étages et déplacements verticaux, marche non debout, portes et fenêtres, destruction du décor, éclairage, fumée et camouflage, radio, mémoire des dernières positions connues, découverte progressive du terrain ; toute modification de la direction artistique. Les exclusions de `MEC-0006` qui ne sont pas levées par la section 5 restent applicables. Tout ce que la fiche ne décrit pas. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.1 : texte historique conservé. L'exclusion de la « marche non debout » est **levée** pour la marche basse et la reptation par `MEC-0009`, dans son seul périmètre ; les autres exclusions demeurent. (Effet à l'implémentation de la tranche concernée, `MEC-0009` section 6.))*

#### 8. Critères d'acceptation

- Tests exécutables des comportements M7-C01 à M7-C10, dont : découverte à distance en terrain dégagé, occultation par un mur, effet de la hauteur et des postures, rotation et champ, partage entre unités, corps, contact initial, absence de contribution des morts et inconscients, interruption des déplacements, composition des sources, non-fuite, performances dans des situations représentatives (mandat §13) ; ligne de vue testée contre un oracle indépendant du moteur, dans les tests seulement.
- Tests existants inchangés et réussis, sauf les assertions directement concernées par la section 5, adaptées avec justification, sans affaiblissement de leur couverture.
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`, `bash scripts/harness/test-hooks.sh`, constructions et contrôles de fumée du client réussis ; CI de la PR réussie, étape « Traçabilité simulation (PR) » comprise.
- Relecture indépendante, par un agent distinct du producteur ; rapport de fin de mandat dans `docs/reviews/`, avec une procédure de validation manuelle centrée sur le scénario jouable.

#### 9. Traçabilité et gouvernance

- **Ligne de traçabilité** d'une PR qui touche `src/Bastion.Simulation/` au titre de la présente fiche, seule sur sa ligne, sans puce, gras, citation ni backticks : « Traçabilité simulation : MEC-0007 — … », suivie d'un résumé concret.
- Toute évolution des valeurs de la section 6 au-delà des essais, et toute modification de règle, exigent une décision du propriétaire.
- L'état d'implémentation est mis à jour après fusion, par une annotation qui conserve le texte historique.
- L'identifiant `MEC-0007` est permanent.

### MEC-0009 — Locomotion tactique dans les différentes postures

**Fiche de périmètre restreint : `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche, soit les tranches U1 (marche basse et aperçu du trajet et du coût) et U2 (reptation) de l'étude LOT-1U, et elles seules. Elle s'ajoute à `MEC-0006` et à `MEC-0007`, dont elle reprend le cadre (bataille multi-unités à trois camps, carte à un seul niveau entièrement connue, volumes et postures de `MEC-0007`). `MEC-0001` à `MEC-0007` conservent leurs statuts ; `MEC-0003` et `MEC-0004` restent inchangées. `MEC-0008` n'est pas créée : son identifiant est conservé pour le futur combat, dont les arbitrages D1 à D21 restent ouverts. L'acceptation de cette fiche n'autorise aucune implémentation : chaque tranche exige un mandat d'implémentation distinct du propriétaire.**

**Provenance :** mandat du propriétaire « BASTION — MANDAT LOT-1U v1.1 — Inscription des décisions de locomotion tactique », message du 13 décembre 2026 à 15:04:01 UTC (`docs/mandates/BASTION-MANDAT-LOT-1U-v1.1-transcription.md`), qui consigne la validation, sans observation, des décisions L1 à L4 de l'étude `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` (§8), l'option A étant retenue pour chacune, et demande, à son §4 (L4), de créer la présente fiche. Sources : l'étude, ses démonstrations (`…-DEMONSTRATIONS.md`) et sa relecture indépendante (`…-RELECTURE.md`), toutes dans `docs/reviews/`, intégrées à `main` par la PR nº 43 (commit de fusion `2cfc403c6aa456ce2d1fc8f4527ce6cee9fbd54c`). Le texte de la fiche a été rédigé par le coordinateur du LOT-1U v1.1 et soumis à une relecture indépendante (`docs/reviews/LOT-1U-INSCRIPTION-MEC-0009-RELECTURE.md`) ; il consigne les décisions du propriétaire sans règle supplémentaire, hors leurs conséquences directes, marquées « (déduit) » avec leur source. Les passages qui relèvent d'un choix technique de l'étude, non d'une décision du propriétaire, sont réunis à la section 5 ; les paramètres expérimentaux, à la section 4 ; les fonctionnalités reportées, à la section 7.

| Champ | Valeur |
|---|---|
| Système | Combat tactique : locomotion. Ordre de déplacement unique, exécuté dans la posture courante (debout, à genou, couché), avec un mode de marche propre à chaque posture ; aperçu du trajet et de son coût. |
| Description | Une unité du Joueur apte se déplace dans sa posture courante, sans changement automatique de posture. Debout, la marche de `MEC-0003` est inchangée. À genou, une marche basse suit les règles de la marche avec l'emprise agenouillée déjà validée et un barème propre. Couchée, une reptation translate le volume couché, ancré par la tête, sans le tourner, dans les huit directions, avec un barème selon la direction relative au corps. Le joueur voit le trajet prévu et son coût avant de donner l'ordre. |
| Classe | `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ci-dessous. |
| Fonctionnement de référence et preuves | Règles de Bastion : `MEC-0003`, `MEC-0006`, `MEC-0007` et leurs renvois ; étude LOT-1U et ses annexes. OXCE et Kowlting ne sont cités que par l'étude (§1.2) ; aucune fidélité à OXCE n'est revendiquée, et rien n'est repris d'OXCE ni des jeux X-COM : ni code, ni données, ni assets (D4 de `docs/references/OXCE-BASELINE.md`). |
| Changement demandé | Après mandats distincts : implémenter et tester, dans `Bastion.Simulation` et dans le client Godot, les comportements de la section 3, et eux seuls, tranche par tranche (U1 puis U2). La présente inscription ne modifie ni le moteur ni le client. |
| Décision du propriétaire | acceptée — pour le seul périmètre de cette fiche, le 13 décembre 2026 : mandat LOT-1U v1.1 du propriétaire, message de 15:04:01 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1U-v1.1-transcription.md`) : « Le propriétaire a validé sans observation les décisions L1 à L4 le 13 décembre 2026. » ; « Le présent mandat autorise leur inscription dans le registre, sans implémentation. » ; L1 : « Option A acceptée. Un seul ordre de déplacement, exécuté dans la posture courante. » ; L2 : « Option A acceptée. Reprendre intégralement le tableau du §5.1 de l'étude. » ; L3 : « Option A acceptée. » ; L4 : « Option A acceptée. Créer une fiche distincte : `MEC-0009 — Locomotion tactique dans les différentes postures` » ; « La nouvelle fiche couvre les tranches U1 et U2 uniquement. » ; « L'acceptation de cette fiche n'autorise pas leur implémentation sans mandat correspondant. » ; §5 : « Le propriétaire a explicitement décidé de ne rien modifier à la perception visuelle selon la posture. » Cette décision n'accepte ni `MEC-0001`, ni `MEC-0002`, ni `MEC-0005` dans leur ensemble, ne crée pas `MEC-0008` et ne tranche aucune des lignes D1 à D21 de la synthèse `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md`. |
| Périmètre autorisé | Les sections 3 (comportements), 4 (paramètres expérimentaux) et 6 (règles remplacées ou précisées) ci-dessous, et elles seules, pour les tranches U1 et U2, chacune sous mandat d'implémentation distinct. Les choix techniques de la section 5 sont à confirmer par le mandat de la tranche concernée. |
| Éléments exclus | La section 7, les limites de la section 8 (consignées, non corrigées), tout ce que la fiche ne décrit pas. |
| Tests de référence | Aucun : aucune fidélité à OXCE n'est revendiquée. `MEC-0003`, `MEC-0004`, `MEC-0006`, `MEC-0007`, leurs tests et les scénarios Godot 0 à 9 servent de références de non-régression, sauf les assertions directement concernées par la section 6. |
| Tests de modification | Critères de la section 9, séparés pour U1 et pour U2. |
| État d'implémentation | non commencé — aucun mandat d'implémentation n'est délivré ; le mandat de U1 sera distinct. *(Annotation ajoutée le 13 décembre 2026 par le LOT-1U v1.4, au titre de l'autorisation A4 du propriétaire (mandat LOT-1U v1.3) : texte historique conservé. **U1 implémentée et validée** : marche basse et aperçu du trajet et du coût, intégrés dans `main` par la PR nº 45 (commit de fusion `b4e6b103c037e950018f6a165704bf1335790cc4`, 13 décembre 2026) ; validation manuelle du propriétaire satisfaisante sur les cinq critères (marche accroupie, lisibilité du trajet, affichage des coûts et ressources, interruption et perception, ergonomie générale et fluidité ; `docs/mandates/BASTION-MANDAT-LOT-1U-v1.3-transcription.md`). **U2 (reptation) non encore validée.**)* *(Annotation ajoutée le 14 décembre 2026 par le LOT-1V v1.0, au titre de l'autorisation du propriétaire (mandat LOT-1U v1.5, clôture de U2 ; mandat LOT-1V v1.0, §4) : textes antérieurs conservés. **Intégrée** : U1 et U2 implémentées, validées et intégrées dans `main` ; `MEC-0009` est entièrement implémentée et validée dans son périmètre U1 et U2. Détail à la section 11.)* |

#### 1. Articulation avec les autres fiches

- **`MEC-0003`** reste en vigueur : A1 à A9, coûts, facteur de terrain, trajets diagonaux en L, rotation au centre de la case de départ, refus atomiques. Elle reste celle de la marche debout ; les nouveaux modes la réutilisent sans la réécrire (M6-I03, M7-I01).
- **`MEC-0006`** reste en vigueur pour tout ce que la présente fiche ne modifie pas : zone atteignable, obstruction et rencontres (M6-C12, M6-C13), non-fuite (M6-C16), invariants. M6-C09 est précisée à la section 6.
- **`MEC-0007`** reste en vigueur pour les postures, les volumes, l'ancrage du couché, les yeux, la rotation volontaire (M7-C04), la perception et l'interruption (M7-C08). Son exclusion de la marche non debout (D4) est levée pour le périmètre de la présente fiche (section 6) ; rien d'autre n'est modifié.
- **`MEC-0004`** est inchangée.
- **Client Godot :** il consomme les résultats du moteur et ne recalcule aucune règle de collision, de coût ni de perception (`CLAUDE.md` §7, M6-I01).

#### 2. Décisions du propriétaire (13 décembre 2026)

Mandat LOT-1U v1.1, message de 15:04:01 UTC. Les décisions portent l'option A de chaque question de l'étude (§8). En cas d'écart entre ce tableau et le texte du mandat, celui-ci prévaut.

| Décision | Contenu validé (extraits exacts du mandat) | Inscription |
|---|---|---|
| L1 — Modèle de locomotion | « Un seul ordre de déplacement, exécuté dans la posture courante. » Debout : « marche actuelle inchangée » ; « orientation automatique vers la direction du pas ». Agenouillé : « marche basse correspondant à une locomotion accroupie » ; « même emprise physique que celle déjà validée » ; « orientation automatique vers le pas » ; « aucune quatrième posture ». Couché : « reptation dans les huit directions » ; « conservation de l'orientation pendant tout l'ordre » ; « rotations explicites et payantes selon les règles actuelles » ; « ancrage par la tête inchangé » ; « diagonales en L ». Dans les trois modes : « aucun changement automatique de posture » ; « collisions fondées sur les volumes physiques réels » ; « corps morts et inconscients traversables » ; « aucune réservation exclusive de cases » ; « application des règles existantes de perception, de contact, d'obstruction, d'interruption et de non-fuite ». « Les déplacements à orientation fixe debout et à genou restent reportés après l'essai de T2. » « Les diagonales en ligne droite ne sont pas autorisées. » | section 3 (M9-C01 à M9-C05), section 6, section 7 |
| L2 — Coûts expérimentaux | « Reprendre intégralement le tableau du §5.1 de l'étude. » « Coûts configurables par profil. » « Conserver les facteurs de terrain et les règles existantes de calcul et d'arrondi des diagonales. » « Ces valeurs ne constituent pas un équilibrage définitif. » | M9-C06, section 4 |
| L3 — Calendrier | « U1 : marche basse et aperçu du trajet et du coût avant T1. » « U2 : reptation, coordonnée avec T1 et achevée avant T2. » « Préparation des adaptations nécessaires à l'IA lors de T2. » « U3 : éventuels déplacements à orientation fixe debout et agenouillé, reportés après l'essai de T2. » « Ne pas engager les optimisations de l'IA avant qu'elles soient nécessaires. » « Les arbitrages du combat MEC-0008 restent ouverts. » | M9-C07, sections 7 et 9 ; la préparation de T2 et U3 ne sont pas couvertes (section 7) |
| L4 — Inscription | « Créer une fiche distincte » ; « Conserver MEC-0008 pour le futur combat. » ; « La nouvelle fiche couvre les tranches U1 et U2 uniquement. » ; « L'acceptation de cette fiche n'autorise pas leur implémentation sans mandat correspondant. » | la présente fiche ; identifiant `MEC-0009` vérifié libre (section 10) |
| Vision (mandat §5) | « Le propriétaire a explicitement décidé de ne rien modifier à la perception visuelle selon la posture. » Conserver notamment : « les hauteurs d'observation existantes ; la portée nominale ; le champ de vision ; la géométrie des obstacles ; le recalcul après chaque pas accepté ; le partage des connaissances au sein du camp ; l'absence de bonus artificiel de furtivité ou de malus forfaitaire de vision. » « Ne pas ajouter de nouvelle règle de perception. » | M9-C08 |

#### 3. Comportements observables (règles acceptées)

Chaque règle ne vaut que pour la tranche indiquée, après mandat d'implémentation de celle-ci.

- **M9-C01 — Un ordre, exécuté dans la posture courante** (L1 ; U1 pour l'agenouillé, U2 pour le couché). L'ordre de marche de M6-C09 vise une unité du Joueur apte dans sa posture courante, une destination de sa zone atteignable et le mode de cette posture : marche debout, marche basse à genou, reptation couchée. Le mode suit la posture prise par les actions de M7-C03 ; aucune touche ni commande nouvelle (déduit de L1, étude §2.1). Aucun changement automatique de posture : ni la recherche, ni l'exécution, ni un refus ne modifient la posture (Q4.18, 1Q-T1) ; se relever, s'agenouiller ou se coucher reste une action distincte, au coût de `MEC-0007` (D2) inchangé. Un ordre refusé ne débite rien et ne modifie pas l'unité (M7-I04).
- **M9-C02 — Marche basse** (L1 ; U1). À genou, l'unité marche avec le volume agenouillé de `MEC-0007` (emprise inchangée) : zone, chemins, passages, contrôles physiques et rotations sont ceux de la marche, `MEC-0003` s'appliquant sans réécriture. L'unité s'oriente automatiquement vers le pas engagé, sans supplément de TU ni d'énergie (Q4.17), le volume balayé par la rotation étant contrôlé. Seul le barème diffère (M9-C06). Aucune quatrième posture, aucune posture « accroupie » distincte.
- **M9-C03 — Reptation** (L1 ; U2). Couchée, l'unité translate son volume couché, ancré par la tête (`MEC-0007`, section 6 annotée), dans les huit directions : avant, arrière, côtés et obliques. Son orientation est conservée pendant tout l'ordre : la reptation n'effectue ni rotation préparatoire, ni rotation en cours de trajet. Les rotations restent des actions explicites et payantes, soumises à M7-C04 (coût du huitième de tour, volume balayé sur la tête, refus sans coût) et inchangées. Les trajets suivent A2 et A3 de `MEC-0003` et l'arbitrage A-6 du LOT-1K (M6-C10) : un pas diagonal de la grille se fait en L par le centre d'une case intermédiaire, le passage étant choisi par la priorité N, E, S, W et figé dès la planification ; **les diagonales en ligne droite ne sont pas autorisées**. La case désignée est la case de référence, celle de la tête ; la destination n'est admise que si tout le volume couché y tient (déduit de « collisions fondées sur les volumes physiques réels », étude §2.3). Pour le corps long, le passage retenu en L suit A3 ; son effet est à observer à l'essai (section 8). Chaque pas est un contrôle exact du volume réel translaté ; un pas refusé n'est pas débité et les pas déjà faits conservent leurs effets (A9, Q4.21).
- **M9-C04 — Règles communes aux trois modes** (L1). Dans les trois modes : les collisions se jugent sur les volumes physiques réels (obstacles fixes, murs, cases infranchissables, bords de carte, unités conscientes connues ou inconnues) ; aucune réservation exclusive de cases ; les corps morts ou inconscients sont traversables et ne bloquent ni le trajet ni la destination (ARB-B étendue à la marche basse et à la reptation) ; la vue du Joueur gouverne la planification, la zone, le chemin et le passage (M7-C10).
- **M9-C05 — Perception, contact, obstruction, interruption, non-fuite** (L1, mandat §5). Sans réécriture : M6-C12 et M6-C13 (obstruction et rencontres, y compris pour le volume long du couché, qui touche et révèle selon sa géométrie), M6-C16 et M7-C10 (non-fuite : l'orientation conservée n'ajoute aucune information), M7-C07 (contact), M7-C08 et M7-C09 (interruption à la découverte visuelle d'un nouvel ennemi, réévaluation après chaque pas accepté ou refusé), M6-I06 et M7-I04 (refus sans modification). La rotation préparatoire d'un pas (M6-C10, M6-C12 (b)) est simplement absente de la reptation, l'orientation étant conservée.
- **M9-C06 — Coûts d'un pas** (L2 ; paramètres de la section 4). Le coût d'un pas se calcule une seule fois avant le pas (Q3.13), selon l'ordre des contrôles de `MEC-0003` et de M6-C10 inchangé, à partir du barème du mode et, pour la reptation, de la direction du pas relative à l'orientation de l'unité (section 4). Le facteur de terrain (A6) et les règles existantes de calcul et d'arrondi des diagonales (Q3.7 à Q3.9, Q3.13) de `MEC-0003` sont conservés. Les coûts sont configurables par profil.
- **M9-C07 — Aperçu du trajet et du coût** (L3 ; U1, étendu au couché par U2). Avant de donner l'ordre, le joueur voit, pour une destination de sa zone atteignable, le trajet prévu, son coût en TU et en énergie et les ressources qui resteraient à l'unité (déduit de L3, étude §2.4). Le moteur fournit toutes ces valeurs ; le client n'en calcule aucune (M6-I01). L'aperçu ne révèle rien que la vue du Joueur ne contienne (M6-C16, M7-C10) et n'a aucun effet sur la simulation. Le bandeau et les messages nomment la posture et le mode ; leur formulation, le dessin du trajet et celui du volume final sont des choix d'interface, à valider à l'essai (section 5).
- **M9-C08 — Perception inchangée** (mandat §5). Aucune règle de perception n'est ajoutée ni modifiée selon la posture : les hauteurs d'observation existantes (1 650, 1 050 et 350 mm dans le profil expérimental), la portée nominale, le champ de vision, la géométrie des obstacles visuels, le recalcul après chaque pas, accepté ou refusé (M7-C09), le partage des connaissances au sein du camp (M7-C06 et M7-C09 inchangées). Aucun bonus de furtivité, aucun malus forfaitaire de vision, aucun niveau de couverture (C3 et C5 de `MEC-0007`). Une moindre visibilité d'une unité basse ne peut résulter que de la géométrie ; elle n'est pas une règle de la présente fiche.

#### 4. Paramètres expérimentaux

Données de scénario configurables par profil, **non définitives** et sans valeur d'équilibrage (mandat, L2). Valeurs sur terrain normal, avant le facteur de terrain ; les valeurs en diagonale sont celles qu'ont données les règles de `MEC-0003` (TU × 1,5 arrondi inférieur, énergie × 1,5 arrondi supérieur) appliquées aux valeurs orthogonales.

| Mode | Direction relative | TU orth. | E orth. | TU diag. | E diag. |
|---|---|---:|---:|---:|---:|
| Marche (inchangée) | avant | 4 | 2 | 6 | 3 |
| Marche basse | avant | 6 | 3 | 9 | 5 |
| Reptation | avant et avant-oblique | 8 | 4 | 12 | 6 |
| Reptation | latéral, arrière-oblique et arrière | 10 | 5 | 15 | 8 |

- **Direction relative.** Les marches orientent l'unité vers son pas : leur direction relative est toujours « avant ». Pour la reptation, soit k l'écart, en huitièmes de tour, entre l'orientation de l'unité et la direction du pas, et r = min(k, 8 − k) : r = 0 avant, r = 1 avant-oblique, r = 2 latéral, r = 3 arrière-oblique, r = 4 arrière. Un pas est orthogonal ou diagonal selon sa direction dans la grille, non selon r : pour un couché orienté selon un axe, les obliques sont des pas diagonaux ; orienté en diagonale, ce sont l'avant, les côtés et l'arrière.
- **Rotation volontaire et transitions de posture.** Inchangées : 1 TU par huitième de tour, 4 TU par transition simple et 8 TU entre debout et couché, sans énergie (`MEC-0007`, section 6).
- Les autres données du profil expérimental de `MEC-0007` (volumes, yeux, champ de 90°, portée de 18 m) sont inchangées.

#### 5. Choix techniques de l'étude (non décisions du propriétaire)

Recommandations techniques de l'étude LOT-1U, retenues à titre d'orientation pour les mandats d'implémentation, qui les confirmeront ou les corrigeront dans le périmètre de la fiche (`CLAUDE.md` §2 et §9). Elles ne créent aucune règle de jeu.

- **Mode déduit de la posture** : une fonction de coût et une politique d'orientation (orientée ou fixe), passées par un constructeur interne de `MovementModel` ; les constructeurs publics, donc la parité de `MEC-0003`, restent intacts (étude §4.2).
- **Reptation** : la recherche reste sur (case, orientation) mais n'explore que l'orientation initiale ; les endroits du moteur qui supposent que l'orientation après un pas est sa direction lisent la politique du mode (étude §4.1) ; le pas exécuté et le pas communiqué passent par le même calcul.
- **Données** : deux tables facultatives du profil, pour l'agenouillé et pour le couché ; la validation exige au moins 1 TU par classe de direction, ce qui garantit la terminaison de la recherche ; **sans table pour sa posture, une unité non debout garde le refus actuel** (« non debout », sans débit), si bien que les scénarios et profils existants sont inchangés. Ce choix technique, issu de l'étude (§4.2, §6), n'est pas une décision du propriétaire : il est à confirmer par le mandat de U1, qui tranche aussi, question ouverte (étude §11), s'il faut conserver ce motif de refus ou en créer un nouveau. Autre question ouverte de l'étude (§11), non tranchée : un pas accepté de marche basse ou de reptation lève-t-il l'obstruction (1P-Q9, M7-C08) comme un pas de marche (recommandation : oui, sans code nouveau) ?
- **Aperçu** : `ReachableZone.PathTo(cell)` donne déjà trajet, TU et énergie ; l'orientation finale viendrait d'une fonction nouvelle plutôt que d'un élargissement du type public de `MEC-0003` ; le fantôme du couché se place avec les fonctions existantes de volume et de cases (étude §4.4).
- **Interface** : formulation des messages, trait du trajet, volume final en filaire, animation du rampant, flèche d'orientation. Une animation propre de la marche basse relève de la direction artistique et est hors fiche.
- **Tests existants à adapter, sur décision et non en silence** : ceux qui attendent le refus d'un ordre de marche d'une unité agenouillée (U1) ou couchée (U2) dont le profil recevra un barème, notamment `tests/Bastion.Simulation.Tests/Battle/ObservationAcceptanceTests.cs`, `tests/Bastion.Simulation.Tests/Battle/ObservationEyeAcceptanceTests.cs` et le contrôle fumée « noAutoStand » du client ; ils gardent « aucun redressement », l'ordre devenant accepté dans la posture ; les autres attentes de refus « non debout », portant sur des profils sans table, restent inchangées (étude §4.2). Les lignes de ces fichiers sont à relever au moment de l'implémentation.
- **Barème** rangé dans le profil (recommandation) ; ses valeurs sont celles de la section 4.

#### 6. Règles existantes remplacées ou précisées

Les formulations historiques sont conservées dans leur fiche et annotées à cet endroit (annotations du 13 décembre 2026, LOT-1U v1.1). Les modifications ne prennent effet qu'avec l'implémentation de la tranche indiquée.

| Règle | Texte historique (extrait) | Modification inscrite |
|---|---|---|
| M6-C09 (`MEC-0006`) ; B-8 | « Il vise une unité du Joueur, apte et debout » ; « Un ordre adressé à une unité apte non debout est refusé sans débit ni modification de l'état (B-8) » | « une unité du Joueur apte, dans sa posture courante », dans le mode de cette posture (U1 : à genou ; U2 : couchée). Le refus de B-8 est maintenu tant que le profil ne fournit pas de barème pour la posture : **choix technique de la section 5, à confirmer par le mandat de U1, non règle acceptée** ; il reste sans débit, sans modification d'état ni révélation. Touches 5 à 9 et profils sans barème inchangés |
| M7-C03, dernière phrase (`MEC-0007`) ; Q4.18 ; 1Q-T1 | « Un ordre de marche d'une unité non debout reste refusé, sans redressement automatique (B-8, 1Q-T1). » | « Un ordre de marche d'une unité non debout s'exécute dans sa posture, sans changement automatique de posture (1Q-T1) », dans la limite de M9-C01. Le principe de Q4.18 est maintenu ; son point ouvert « marche des autres postures » est tranché par la présente fiche ; les coûts de posture restent ceux de D2 |
| D4 (`MEC-0007`, section 2 ; « Maintenus » de la section 5 ; section 7) | « La marche agenouillée et la reptation restent hors périmètre » ; « marche debout seulement (B-8) » ; exclusion de la « marche non debout » | exclusions levées pour la marche basse (U1) et la reptation (U2) dans le périmètre de la présente fiche ; toutes les autres exclusions de `MEC-0007` demeurent |
| Q4.17 ; A2, 3e puce (`MEC-0003`) | « l'unité s'oriente vers le pas engagé, sans supplément de TU ni d'énergie » ; « Pendant le pas, l'unité est orientée vers le pas engagé » | maintenues pour la marche et la marche basse ; exception pour la reptation, qui suit les trajets de A2 et A3 en conservant son orientation. `MEC-0003` reste celle de la marche, texte inchangé |
| ARB-B | « Pendant la marche ordinaire, les corps morts ou inconscients ne bloquent ni la traversée ni la destination » | étendue aux trois modes (M9-C04) |
| Q3.7 à Q3.9 | « 4 TU et 2 énergie » par pas orthogonal sur terrain normal | inchangées pour la marche ; barèmes propres à la marche basse et à la reptation (section 4), facteur de terrain et diagonales conservés |
| M6-C04, section 10 de `MEC-0006` (« une unité non debout le reste ; son ordre de marche est refusé »), section 9 de `MEC-0006` (exclusion de la « marche non debout ») | mentions d'unités « non debout » dont l'ordre de marche est refusé ou exclu | lues avec la présente fiche : une unité non debout dont le profil définit un mode peut se déplacer dans sa posture ; la fin de phase reste inchangée ; `MEC-0005`, non acceptée, est inchangée |

Le texte de `MEC-0003`, dont A1 à A9, M6-C11 à M6-C16 et M7-C05 à M7-C10, reste inchangé.

#### 7. Fonctionnalités reportées et exclusions

Rien de ce qui suit n'est autorisé par la présente fiche.

- **Reportées par le propriétaire (L1, L3)** : les déplacements à orientation fixe debout et à genou (tranche U3), après l'essai de T2 ; la préparation des adaptations nécessaires à l'IA lors de T2, qui exige un mandat propre ; les optimisations de l'IA, à ne pas engager avant qu'elles soient nécessaires. Le cache de la géométrie de la carte, la fonction d'options de déplacement par posture pour l'IA, la planification sur la vue de chaque camp et l'ouverture de la marche aux autres camps, évoqués par l'étude (§4.3, §4.4, §9 « U-T »), relèvent de cette préparation et ne sont pas inscrits.
- **Combat** : tirs, tir de réaction, surveillance (T4), coûts de tir, doctrine et postures des Hostiles. Les amendements de D17 et de D19 proposés par l'étude (§7) ne sont pas repris ni décidés : les arbitrages D1 à D21 de `MEC-0008` restent ouverts, et la synthèse du LOT-1T garde sa valeur de recommandation.
- **Écartés par l'étude et non retenus par L1** : une quatrième posture « accroupie » ; la reptation orientée (pivot sur la tête avant chaque pas) ; la reptation limitée à l'axe avant-arrière ; les diagonales en ligne droite ; la rotation simultanée à la translation.
- **Perception** : toute règle nouvelle ou modifiée (section 3, M9-C08).
- **Interface** : toute exception à l'arbitrage M2 (priorité du clic aux silhouettes) ; aucune refonte graphique ni direction artistique.
- Les exclusions de `MEC-0006` et de `MEC-0007` non levées par la section 6 ; `MEC-0001`, `MEC-0002` et `MEC-0005` restent reportées ou proposées, leurs sous-décisions n'étant reprises que par renvoi ; tout ce que la fiche ne décrit pas.

#### 8. Limites géométriques consignées (non corrigées)

Constats de l'étude et de sa relecture, enregistrés sans correction ni autorisation de correction.

- **Diagonale en ligne droite : refus à tort.** Contre les obstacles fixes, `StepGeometry` omet l'axe perpendiculaire au déplacement quand l'orientation est cardinale ; son test ne peut alors errer que par excès, en refusant à tort. L'étude a éprouvé (énumération hors dépôt) 96 refus à tort pour un gabarit d'essai de 1 600 × 1 600 mm, et aucun pour le debout et le couché sur des obstacles de grille, sans preuve générale. Le défaut est sans effet aujourd'hui : le moteur ne translate que le long d'un côté de case, et les diagonales en ligne droite sont exclues (L1). Si cette règle était un jour retenue, il faudrait ajouter l'axe manquant et ses tests ; la présente fiche ne l'autorise pas.
- **Garde « case voisine orthogonale »** : `StepGeometry.TranslationIsFree` l'annonce sans la vérifier (Dém. 2). Faut-il l'ajouter avec U2 : question ouverte, à trancher par le mandat de U2.
- **Rotation et translation simultanées** : hors des outils exacts du noyau (Dém. 7) ; d'où la décomposition rotation puis translation.
- **Lemme du réseau** (hypothèse H3 du lemme, unités centrées) : il ne doit pas servir à raccourcir un contrôle de reptation.
- **A3 pour un corps long** : les deux passages en L diffèrent beaucoup (étude §3.2) ; la règle est maintenue, son effet est à observer à l'essai.
- **Conséquences du volume réel**, constats de jeu et non règles : un couché ne tourne pas dans un couloir d'une case, ne prend pas un angle de couloir, franchit une porte d'une case dans l'axe de son corps seulement ; deux couchés alignés exigent deux cases d'intervalle ; une rotation dont les pieds balaient un mur ou un voisin échoue (étude §3.3). L'essai dira si elles gênent.
- **Visibilités du scénario de validation** (étude §10) : approchées par un échantillonnage hors dépôt, non conservé, **non vérifiées** ; elles ne sont pas des résultats. L'oracle d'observation les certifiera dans U1 et U2. Les mesures de performance (une seule machine) et les efforts estimés sont des ordres de grandeur non vérifiés.
- **Marche basse** : son identité de zone avec la marche vaut tant qu'aucun obstacle de hauteur partielle ne bloque le déplacement (étude §3.1) ; aujourd'hui, la hauteur d'un bloc ne sert qu'à la ligne de vue. **Ligne droite entre unités** : plus permissive que le L entre deux unités voisines, pour tout corps (relecture de l'étude, MA-2) ; exclue par L1.
- **Étude** : aucune ligne du moteur ni du client n'a été modifiée ; le client n'a été ni compilé ni lancé et `dotnet test` n'a pas été exécuté pour elle ; le banc géométrique n'essaie qu'un obstacle à la fois, sur terrain plat à un seul niveau.

#### 9. Critères d'acceptation

Chaque tranche a ses critères propres et un mandat d'implémentation distinct. Les mêmes règles de traçabilité et de relecture s'appliquent à toutes.

**U1 — marche basse et aperçu du trajet et du coût** (avant T1, L3).
- Un ordre de marche d'une unité agenouillée, dont le profil définit le barème, est exécuté à genou, sans redressement ni changement de posture ; l'unité s'oriente vers son pas sans coût.
- La zone atteignable agenouillée est égale à celle de la marche sous un barème équivalent (même géométrie) ; les coûts sont ceux de la section 4, facteur de terrain et diagonales conservés.
- Choix technique à confirmer par le mandat de U1 (section 5) : une unité sans barème pour sa posture reste refusée, sans débit ; touches 5 à 9, marche debout et parité de `MEC-0003` inchangées.
- Progression derrière une caisse sans être vue, vérifiée par l'oracle d'observation du dépôt, et interruption M7-C08 à genou ; aucune règle de perception ajoutée (test jumeau de non-fuite).
- L'aperçu (M9-C07) restitue trajet, coût et ressources restantes fournis par le moteur, sans calcul de règle par le client ; il est identique à l'exécution qui suit (déduit de L3).
- Les tests existants concernés (section 5) sont adaptés avec justification, sans affaiblissement de leur couverture.

**U2 — reptation** (coordonnée avec T1, achevée avant T2).
- Translation du volume couché ancré, orientation conservée, dans les huit directions, trajets en L (A2, A3, A-6), aucune diagonale en ligne droite ; coûts selon la direction relative (section 4).
- Tests géométriques contre un oracle exact distinct, avec emprises décalées : parité de collision étendue au gabarit couché (huit orientations, quatre déplacements) ; cas limites (contact exact admis, couloirs de 400 et 450 mm de jeu, couchés voisins à 300 et 1 200 mm, bords de carte en latéral et en recul, orientation diagonale) ; les sabotages de l'étude (§3.4) font échouer au moins un test chacun.
- Recul derrière un muret, jambes qui touchent ou bloquent une unité cachée (révélation par obstruction), refus atomiques, rotations explicites inchangées.
- Aperçu étendu au couché ; aucune règle de perception modifiée.
- Relecture indépendante, à risque géométrique, par un agent distinct du producteur et avec un oracle distinct de celui des tests.
- Les tests existants concernés (section 5) sont adaptés avec justification.

**Communs** :
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes`, `bash scripts/harness/test-hooks.sh`, constructions et contrôles de fumée du client réussis ; CI de la PR réussie, étape « Traçabilité simulation (PR) » comprise ; tests existants inchangés et réussis, sauf les assertions de la section 6 adaptées avec justification.
- Rapport de fin de mandat dans `docs/reviews/`, avec une procédure de validation manuelle centrée sur un scénario jouable.

#### 10. Traçabilité et gouvernance

- **Ligne de traçabilité** d'une PR qui touche `src/Bastion.Simulation/` au titre de la présente fiche, seule sur sa ligne, sans puce, gras, citation ni backticks : « Traçabilité simulation : MEC-0009 — … », suivie d'un résumé concret.
- **Identifiant** : `MEC-0009` n'était attribué dans aucun fichier du dépôt avant cette inscription ; il n'apparaissait que comme exemple de fiche inexistante dans les tests du harnais (qui s'exécutent sur un registre d'essai temporaire, non sur ce registre) et dans un rapport historique (`docs/reviews/LOT-1H-CLOTURE-MEC-0004.md`, C25). L'identifiant est permanent et n'est jamais réattribué.
- **Limite du contrôle CI** : la CI ne vérifie que la syntaxe de la ligne de traçabilité et le statut de la fiche, non l'existence d'un mandat d'implémentation ; la revue le vérifie.
- **Tranches** : U1 puis U2, chacune après un mandat d'implémentation distinct du propriétaire ; U3 et la préparation de T2 exigent un mandat, voire une décision, propres.
- Toute évolution des valeurs de la section 4 au-delà des essais, et toute modification de règle, exigent une décision du propriétaire.
- L'état d'implémentation est mis à jour après fusion de chaque tranche, par une annotation qui conserve le texte historique.

#### 11. Clôture des tranches U1 et U2 (14 décembre 2026)

*(Section ajoutée le 14 décembre 2026 par le LOT-1V v1.0 : le texte des sections 1 à 10 est conservé.)* Source : mandat LOT-1V v1.0 du propriétaire, message du 14 décembre 2026 à 14:01:03 UTC (`docs/mandates/BASTION-MANDAT-LOT-1V-v1.0-transcription.md`), §4 : « Autorisation explicite déjà accordée par le propriétaire. » ; « MEC-0009 est entièrement implémentée et validée dans son périmètre U1 et U2. »

- **U1 — marche basse et aperçu des déplacements** : PR nº 45, commit de fusion `b4e6b103c037e950018f6a165704bf1335790cc4` (13 décembre 2026) ; validation manuelle du propriétaire : cinq critères satisfaisants, aucune observation (mandat LOT-1U v1.3 ; rapport `docs/reviews/LOT-1U-U1-MARCHE-BASSE.md`).
- **U2 — reptation à orientation fixe** : PR nº 47, commit de fusion `e0660e4ca72caaa4783190958ad89e9c597e57bc` (14 décembre 2026) ; validation manuelle du propriétaire : sept critères satisfaisants, aucune observation (reptation dans les différentes directions, conservation de l'orientation, collisions et refus liés aux jambes, interruption et perception, lisibilité du volume final prévu, affichage de l'emprise diagonale, ergonomie générale et fluidité ; rapport `docs/reviews/LOT-1U-U2-REPTATION.md`). Décisions de clôture du propriétaire : l'affichage actuel de l'emprise diagonale est conservé ; le message générique de refus lorsque les jambes sont bloquées est conservé.
- **Choix techniques de la section 5** : ceux que les mandats d'implémentation (LOT-1U v1.2 à v1.4) ont confirmés sont consignés dans ces mandats et dans les rapports de U1 et de U2 ; la présente section n'ajoute aucune règle.
- **Hors périmètre** : U3 (déplacements à orientation fixe debout et à genou) demeure hors périmètre et non autorisée ; la préparation de l'IA reste réservée au mandat de T2 (L3, section 7).
