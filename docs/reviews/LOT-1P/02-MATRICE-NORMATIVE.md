# BASTION — LOT-1P — Livrable 2 : matrice de correspondance normative

**Statut :** production de l'agent producteur du LOT-1P, version 1.1 du 1er décembre 2026, corrigée après la relecture indépendante (voir « Traitement de la relecture »). La version 1.0 est conservée hors dépôt. Phase 1 du mandat et point 8 de l'addendum. Aucune décision n'est prise ici : le document rattache les dix-huit décisions du propriétaire aux règles adoptées, signale ce qu'elles confirment, complètent ou modifient, et dit comment le consigner sans réécrire l'historique.

**Destination :** `docs/reviews/LOT-1P/02-MATRICE-NORMATIVE.md`.

## Traitement de la relecture

Relecture indépendante du LOT-1P (rapport hors dépôt `lot1p/relecture/RELECTURE-LOT-1P.md`, SHA-256 `6120565c44d887eaeb742513678d856ec6cd2b254c0989e59f137a8d43df3457`) : avis « favorable sous réserves », sans constat bloquant ni majeur. Les sept constats mineurs sont traités dans la version 1.1 des livrables ; les versions 1.0 sont conservées hors dépôt (`production/v1/`).

| Constat | Correction | Où |
|---|---|---|
| **m-1** — variante 6 du mandat I1 : P3, apte, empêchait la suspension B-3 | variante 6 : P1, P2 et P3 inaptes ; variante 7 explicitée ; attendus de chaque variante ; contrôle fumée des touches 6 et 7 précisé | livrable 5, §3.6 (texte sous le tableau) et §9 (contrôle fumée) |
| **m-2** — la phrase de L978 « un vrai bloqueur est révélé même sans contact » n'était pas citée parmi les dispositions restreintes par 1P-C-2 b1 | phrase ajoutée, sans réécriture de L978 | livrable 1, §2.3 ; livrable 2, §1 (synthèse), §2.3 (règles, modifiées, consignation), §3.1 a), b), c), §4.7 (décisions modifiées) ; livrable 3, section 10 de MEC-0005 (premier tiret) et bloc 3 de MEC-0006 (ligne 1P-C-2 b1) |
| **m-3** — renvoi à Q4.18 dans le bloc 2 de MEC-0006 ; Q1.1, Q1.6 et Q2.6 présentés à tort comme figurant dans la table des renvois de MEC-0005 | Q4.18 retirée du bloc 2 ; liste de MEC-0001 alignée sur la table des renvois ; Q1.1, Q1.6 et Q2.6 cités à part, pour la géométrie (1P-Q2, 1P-Q3, 1P-C-1) ; T-1 complétée (provenance [CIT], MEC-0001 `reportée`) et maintenue comme tension non tranchée ; « (Q4.18) » remplacé par « (B-8) » dans les dépendances | livrable 3, bloc 2 ; livrable 2, §4.1, §4.5, §4.6, §4.7 (listes et dépendances), §5 (T-1) |
| **m-4** — 1P-Q5 présentée comme un écart, le nom du motif laissé « technique » | deux éléments consignés : l'option B fixe le nom technique du motif B-3, `joueur sans unité apte, contrôleurs inactifs` ; le message cité est le texte affiché ; T-3 requalifiée en lecture compatible | livrable 1, §1, §2.10, §3 ; livrable 2, §1, §2.10, §5 (T-3) ; livrable 3, section 10 de MEC-0005, bloc 3 (ligne 1P-Q5) et M6-C06 ; livrable 5, §3.2 et §5 |
| **m-5** — OA-1 (énergie) présenté comme arbitrage ouvert nécessaire | requalifié : comportement déjà défini par R1, L905 et L978 (révélation selon M6-C12 (b)) ; cas limité aux essais B-4 (g), sans effet sur I1 et I2 ; question facultative QF-1 au mandat I3 | livrable 1, §2.3, §3 ; livrable 2, §1, §2.3, §3.1 f), §4.7 ; livrable 3, M6-C12 et bloc 9 (exclusion retirée) ; livrable 4, §4 |
| **m-6** — garde de I2 fondée sur les unités cachées réelles, contraire à M6-I09 et M6-C16 | garde portée par la définition du scénario : un scénario qui fournit un barème de marche doit déclarer toutes les unités non-Joueur, sinon sa création est refusée ; sans barème, la marche est refusée pour tous ; aucune réponse à une commande ne dépend d'une unité cachée ; principe ajouté au bloc 6 de MEC-0006 | livrable 4, §3 ; livrable 3, bloc 6 |
| **m-7** — deux chemins absolus | remplacés par des chemins relatifs au dépôt | livrable 2, §4.5 ; livrable 3, §5 |

**Observations traitées en plus, sans décision :** o-1 (le mandat I3 évaluera les TU même quand la carte refuse le pas ; livrable 4, §4) ; o-2 (clause (iii) de C-2 « réglée en substance » ; livrable 1, §2.3 ; livrable 2, §3.1 f) ; o-3 (le message distinct d'A-10.3 est un choix d'affichage, soumis au propriétaire à la validation P-2 ; livrable 5, §3.2, §3.4, INV-8) ; o-5 (essai du chevauchement de 1 mm précisé ; livrable 5, §9). Les observations o-4, o-6, o-7 et o-8 relèvent du rapport de fin de lot.

## En-tête

**Textes qui font autorité.**
- Mandat LOT-1P, message du propriétaire du 1er décembre 2026 à 14:52:56 UTC ; transcription non suivie `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`, SHA-256 `b227b9e8f10bafb8a8bd8455ca59882998e705aeef6bd264ea64f0069ba4c798`.
- Addendum, message de 14:49:06 UTC ; transcription `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-ADDENDUM-1-transcription.md`, SHA-256 `cec16e6873d473d16bb1f8a067b220c972a4c286156f8fcacfce623afd129692`. **Il prévaut** sur toute formulation incompatible du mandat.
- Principes directeurs permanents du propriétaire (proportionnalité, pas de multiplication des arbitrages, détails techniques résolus par les agents, réutilisation des analyses, incréments jouables).

**Matériaux consolidés, sans refaire l'étude.**
- Livrables v2.1 du LOT-1O, hors dépôt : `lot1o/LIVRABLES-LOT-1O.md`, SHA-256 `ac7f31948ccdb1f1bea9cbf614700f91ee312afaf153df932dbab32e1d79a4a2` (cité « 1O Lnnn »).
- Leur relecture indépendante : `lot1o/relecture/RELECTURE-LOT-1O.md` (avis final « favorable », §7.8).
- Dépôt à `97143eeac514ea0a7e575c35fd8cbc1d9c30938e`. « Lnnn » seul renvoie au registre `docs/gameplay/GAMEPLAY-DECISIONS.md` ; les autres fichiers sont cités par leur chemin, abrégé quand il est sans ambiguïté (`LOT-1K/06`, `LOT-1L/02`, `PA-1/01`…).

**Notation.** Décisions du LOT-1P : 1P-Q0 à 1P-Q12, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2, 1P-C-3 (préfixe distinctif ; voir le livrable 1). Règles de la fiche MEC-0006 proposée : M6-C… (comportements), M6-I… (invariants), blocs 1 à 11 (livrable 3).

**Nature d'une décision.**
- **Confirmation :** elle reprend une règle adoptée, ou la seule lecture qu'elle admet.
- **Nouvelle décision :** elle tranche un point que les règles adoptées laissaient ouvert, sans en contredire le texte.
- **Modification :** elle change la portée ou le texte d'une décision adoptée.

**Consignation, règle commune.** Aucun fichier historique n'est réécrit : ni `PA-1/*`, ni `LOT-1L/*` (dont les manifestes `SHA256SUMS-LOT-1L.txt` et `SHA256SUMS-CURRENT-PA1.txt`), ni `LOT-1K/*`, ni `LOT-1M-CLOTURE.md`, ni les sections 1 à 9 de MEC-0005. Les changements sont consignés par trois écritures dans le registre (livrable 3, §3) et par les documents du LOT-1P :
1. annotation datée à la fin de L5 ;
2. section 10 ajoutée à la fin de MEC-0005, qui nomme le sous-périmètre repris et chaque disposition précisée ou modifiée ;
3. fiche MEC-0006, où le texte normatif nouveau est écrit en clair.

---

## 1. Synthèse

| Décision | Option | Nature | Disposition confirmée, précisée ou modifiée | Consignation | Tranche |
|---|---|---|---|---|---|
| 1P-Q0 | A | nouvelle décision (gouvernance) | mode d'adoption ; MEC-0005 inchangée | MEC-0006 ; MEC-0005 §10 ; L5 | toutes |
| 1P-C-1 | A | confirmation | AN-1 reconduite ; L907 et L938 arrêtées | MEC-0006 M6-I04 ; MEC-0005 §10 | toutes |
| 1P-C-2 b1 | B | **modification** (exécution) ; confirmation (planification) | R1 (PA-1/01 L9 ; L974), phrase de L978 « un vrai bloqueur est révélé même sans contact » et clause « révélation » de L905, restreintes pour les TU | MEC-0006 M6-C12 (a) ; MEC-0005 §10 | I3 |
| 1P-C-2 b2 | A | nouvelle décision | R1 précisée (portions) ; A9 inchangée | MEC-0006 M6-C12 (b) | I3 |
| 1P-C-3 | A | confirmation | B-8, R1 ; PA1-45 | MEC-0006 M6-C09 | I2 (I3) |
| 1P-Q2 | A | confirmation | A1, A-3, L923 ; Q1.2 | MEC-0006 M6-C01, M6-I05 | I1 |
| 1P-Q3 | A | confirmation (debout) ; nouvelle décision (autres postures) | Q1.6 « orienté selon le corps », Q4.17 « orientations admises » | MEC-0006 M6-C01, M6-I05 | I1 |
| 1P-Q4 | B | nouvelle décision ; **modification** de D5 | D5 levée dans un périmètre circonscrit ; Q1.2, QO-11, A-3 conservées | MEC-0006 blocs 6 et 11 ; mandats de tranche | I1 à I3 |
| 1P-Q4-bis | — | sans objet (conséquence technique) | oracles O1 à O7 conservés | MEC-0006 bloc 8 | I1 à I3 |
| 1P-Q5 | B | nouvelle décision | nom technique du motif B-3, laissé « à définir » (L894, L949), et texte affiché | MEC-0006 M6-C06 ; MEC-0005 §10 | I1 |
| 1P-Q6 a | A | nouvelle décision | portée de S12 et d'A-10.4 | MEC-0006 M6-C08, M6-C14 | I1 (I2, I3) |
| 1P-Q6 b | A | nouvelle décision | L881 précisée | MEC-0006 M6-C01 ; MEC-0005 §10 | I1 |
| 1P-Q6 c | A | nouvelle décision | A-10.4 (portée des scénarios de test) | MEC-0006 bloc 1 | I1 |
| 1P-Q7 | A | nouvelle décision | PA-1a, R5, PA-α, R2 pour un corps | MEC-0006 M6-C13, M6-C14 | I3 |
| 1P-Q8 | C | nouvelle décision | R1 (plusieurs bloqueurs) | MEC-0006 M6-C12 (b) | I3 |
| 1P-Q9 | A | nouvelle décision (seule lecture compatible) | R1 « tant qu'elle subsiste » | MEC-0006 M6-C12 (c) | I3 |
| 1P-Q10 | A | nouvelle décision ; confirmations de R5 et L978 | PA-1a, R3, R5 | MEC-0006 M6-C13 | I3 |
| 1P-Q11 | B | **modification** : extension de PA-α | PA-α (PA-1/01 L14 ; L974) ; réserve L978 | MEC-0006 M6-C14 ; MEC-0005 §10 | I3 |
| 1P-Q12 | A | **modification** d'un contrat proposé, non d'une règle | CT-08, `LOT-1L/02` L88 | MEC-0006 bloc 7 ; MEC-0005 §10 | I1 à I3 |

**Conflit qui arrête un point : aucun** (§5). **Arbitrage strictement indispensable resté ouvert : aucun.** Une question facultative, l'énergie insuffisante avec un bloqueur caché, peut être posée au mandat de I3 ; faute de décision, R1 s'applique (§3.1 f, §4.7).

---

## 2. Matrice par arbitrage

Chaque fiche suit les sept rubriques du mandat (§3) : décision, règles et documents, dispositions confirmées, dispositions modifiées et consignation, contrats CT, tests, dépendances.

### 2.1 1P-Q0 — Mode d'adoption

| Rubrique | Contenu |
|---|---|
| Décision | « Créer une seule nouvelle fiche MEC restreinte couvrant les tranches I1 à I3, avec un mandat distinct pour chaque tranche. Vérifier la disponibilité de l'identifiant MEC avant de l'attribuer. Ne pas adopter globalement MEC-0005. » |
| Règles et documents | `CLAUDE.md` §3 (fiche « acceptée ») ; registre L3, L10–L11, L37, L45 ; MEC-0005 L851, L860, L968, L982 ; `check-simulation-trace.sh` L51–L59 ; LOT-1L/02 L135 ; 1O L198–L211 (G-A), L890–L897 |
| Confirmées | MEC-0005 : `MODIFICATION-PROPOSEE`, `reportée`, `non commencé` ; précédent des fiches restreintes MEC-0003 (L452, L455) et MEC-0004 (L642, L645) |
| Modifiées | aucune règle. L5 est une phrase d'état, périmée depuis MEC-0005 (« Quatre fiches ») : annotation datée (livrable 3, §3.1) |
| CT | CT-13 (traçabilité) |
| Tests | contrôle de traçabilité exécuté hors dépôt (livrable 3, §5) |
| Dépendances | identifiant libre (livrable 3, §1) ; fusion de la PR du LOT-1P avant la première PR de tranche |

### 2.2 1P-C-1 — Précision numérique

| Rubrique | Contenu |
|---|---|
| Décision | « Conserver l'arithmétique exacte et la tolérance numérique nulle. » |
| Règles et documents | A-10.5 (LOT-1K/06 L23) ; L907 (« valeur, unité, algorithme et tests doivent être arrêtés avant implémentation ») ; L938 (« précision et tolérance numériques » à spécifier) ; R-5 (L181) ; AN-1 du mandat LOT-1M (`docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` L33) ; noyau `Rational`, `Surd` ; 1O L190 |
| Confirmées | AN-1, prise d'acte limitée au LOT-1M, est reconduite pour le premier incrément ; A-10.5 : aucune marge physique |
| Modifiées | aucune. **Précisées :** L907 et L938 reçoivent leur valeur : tolérance nulle, arithmétique exacte dans ℚ(√2), aucune virgule flottante pour une décision de jeu |
| CT | CT-08 |
| Tests | les tests du noyau (`tests/…/Movement/Geometry/`) et les tests d'intégration de chaque tranche comparent des valeurs exactes ; aucune assertion à tolérance |
| Dépendances | **classe 5 exclue** du premier incrément (ordre des premiers chevauchements en rotation, instant d'un recouvrement en rotation) : 1P-Q8 (sans classement) et 1P-Q7 (restitution par portion) n'en ont pas besoin |

### 2.3 1P-C-2 b1 — Ordre refusé faute de TU

Traitement détaillé au §3.1.

| Rubrique | Contenu |
|---|---|
| Décision | « Un ordre de déplacement refusé faute de TU ne révèle aucun ennemi caché. » « Ne pas étendre implicitement cette décision à d'autres causes de refus. » |
| Règles et documents | MEC-0003 « Exécution d'un ordre » L560–L571, dont l'ordre des contrôles L561–L564 et le motif L571 ; A9 L549–L552 ; R1 (PA-1/01 L9 ; L974 ; L978) ; L905 ; A-3 (LOT-1K/06 L12) ; CT-12 (LOT-1L/02 L118 : motifs de refus) ; Z1 (L90), G3 (L141), L494 ; PA1-14 et PA1-25 (PA-1/02 L11, L22) ; 1O L191 (C-2 (i)), L194, L901 ; code `MovementModel.EvaluateStep` L65–L93 et `ExecuteOrder` L132–L142 |
| Confirmées | à la planification : un ordre vers une destination hors zone est refusé sans aucun pas (Z1, G3) et ne révèle rien ; l'ordre des contrôles L561–L564 ; les motifs de refus de MEC-0003 ; A9 |
| Modifiées | **R1**, texte exact (PA-1/01 L9) : « un blocage physique réellement constaté par une unité cachée révèle celle-ci même si le pas est refusé avant contact » ; sa reprise dans le registre, **L978, phrase « un **vrai bloqueur** est révélé même sans contact »** ; **L905**, extrait : « Une rencontre imprévue qui empêche un pas non commencé entraîne refus sans coût ni modification de l'état du pas, interruption et révélation selon S9/S11 pour le Joueur ». Changement : à l'exécution, un pas dont le coût réel en TU dépasse les TU de l'unité ne révèle aucune unité cachée, même si elle bloquerait aussi le pas. Consignation : MEC-0006 M6-C12 (a) et bloc 3 ; MEC-0005 §10, premier tiret ; textes de PA-1, de L905 et de L978 non réécrits |
| CT | CT-07, CT-10 (et CT-12 pour la parité des motifs) |
| Tests | I3 : essai B-4 (g) où le coût d'un pas augmente au-delà des TU et où une unité cachée bloque aussi ce pas : refus sans débit, aucune révélation, motif « TU insuffisantes », vue du Joueur inchangée ; essai témoin, TU suffisantes : révélation selon M6-C12 (b) |
| Dépendances | réservé à I3 ; énergie : 1P-C-2 b1 n'est pas étendue, R1 s'applique (§3.1 f) |

### 2.4 1P-C-2 b2 — Occupant au-delà de la première portion bloquée

| Rubrique | Contenu |
|---|---|
| Décision | « Un occupant situé au-delà de la première portion physiquement bloquée d'un déplacement ne doit pas être révélé. » |
| Règles et documents | R1 (PA-1/01 L9) ; A9 L550 ; A2 (L512–L517), A5 (L532–L535) ; PA1-48 (PA-1/02 L45) ; PA-1/03 L24 ; 1O L191 (C-2 (ii)), L902–L905 |
| Confirmées | A9 : elle régit la modification de l'état (« effectués avant de modifier l'état »), non la révélation ; l'ordre physique rotation, puis branches (A2, A5) |
| Modifiées | aucune. **Précisée :** R1 (« réellement constaté » = constaté sur une portion atteinte). La lecture « lettre d'A9 » (1O, lecture B) est écartée |
| CT | CT-07, CT-09, CT-10 |
| Tests | I3 : rotation bloquée par la carte et unité cachée sur la case d'arrivée : aucune révélation ; première branche bloquée par une unité cachée H1 et seconde par H2 : H1 seule révélée |
| Dépendances | définition de la « première portion » (§3.5) ; cohérence avec 1P-Q8 |

### 2.5 1P-C-3 — Ordre refusé pour la posture

| Rubrique | Contenu |
|---|---|
| Décision | « Un ordre de marche refusé en raison de la posture ne provoque aucune révélation. » |
| Règles et documents | B-8 (LOT-1K/11 L17 ; L900) ; R1 ; PA1-45 (PA-1/02 L42, « [Inférence à confirmer] ») ; 1O L192 ; addendum §1 |
| Confirmées | B-8 (refus sans débit ni modification d'état) ; R1, qui suppose un pas tenté ; PA1-45 devient une conséquence confirmée |
| Modifiées | aucune. L'addendum §1 précise que 1P-C-3 « n'interdit pas les changements de posture » (§4.1) |
| CT | CT-04 |
| Tests | I2 : refus B-8 sans débit ni changement ; I3 : unité agenouillée voisine d'une unité cachée, ordre refusé, aucune révélation |
| Dépendances | aucune |

### 2.6 1P-Q2 — Centrage

Traitement au §3.3.

| Rubrique | Contenu |
|---|---|
| Décision | « Toutes les unités, y compris les corps morts ou inconscients, sont centrées sur une case lorsqu'elles sont au repos. Le centrage n'interdit pas à une emprise de dépasser les limites de sa case. » |
| Règles et documents | A1 (L511) ; A-3 (LOT-1K/06 L12) ; L923 ; Q1.2 (L166) ; MEC-0003 T13 (L610) ; consolidation hors dépôt, H3 (L391) ; 1O L443–L464 |
| Confirmées | A1, étendue par A-3 à toute unité de l'état initial ; Q1.2 |
| Modifiées | aucune |
| CT | CT-01, CT-02, CT-08 |
| Tests | I1 : une position est une case (`GridPosition`) : un placement hors centre n'est pas représentable ; emprise de 1 600 × 1 600 mm admise si elle ne chevauche rien |
| Dépendances | domaine du lemme L et de C3 (H3) ; validation de I1 |

### 2.7 1P-Q3 — Orientations

| Rubrique | Contenu |
|---|---|
| Décision | « Les huit orientations sont autorisées pour toutes les postures, indépendamment de l'état de conscience. » |
| Règles et documents | A8 (L545–L548) ; A5 (L535) ; MEC-0003 L475 (périmètre MEC-0003) ; Q1.6 (L171 : « orienté selon le corps ») ; Q4.17 (L236 : « Ouvert : … orientations admises ») ; QO-11 ; consolidation H4 (L392) ; 1O L466–L503, L912–L917 |
| Confirmées | huit directions pour une unité debout (L475, repris de fait) ; convention A8 (option A du 1O) |
| Modifiées | aucune. **Précisées :** Q1.6 (« orienté selon le corps » = l'une des huit directions, largeur perpendiculaire à la face) et Q4.17 (orientations admises dans l'état initial) |
| CT | CT-01, CT-02, CT-08 |
| Tests | I1 : couché de 1 200 × 600 mm orienté NE admis quand il ne chevauche rien, refusé contre un mur ; énumération des huit orientations pour chaque posture et chaque état |
| Dépendances | domaine du lemme L et de C3 (H4) |

### 2.8 1P-Q4 — Intégration progressive du noyau

Traitement au §3.2.

| Rubrique | Contenu |
|---|---|
| Décision | « Intégrer progressivement le noyau géométrique exact dans la simulation. Lever la restriction D5 dans le seul périmètre de la future intégration autorisée par des mandats spécifiques. Ne pas introduire la restriction temporaire des dimensions proposée par la voie A. Conserver Q1.2 et QO-11. Aucune modification de code n'est autorisée par le présent mandat. » |
| Règles et documents | D5 (`LOT-1M-CLOTURE.md` L26) ; rapport LOT-1M L68 et LOT-1N L176 (fiche et décision propres) ; LOT-1L/02 L135 ; Q1.2 (L166) ; QO-11 (LOT-1K/01 L28) ; A-3 ; `CLAUDE.md` L30 ; 1O L505–L594, L919–L929 |
| Confirmées | Q1.2, QO-11, parité A-3 complète ; noyau interne (mandat LOT-1M C3) |
| Modifiées | **D5**, texte exact : « Aucune intégration du noyau dans le moteur autorisée à ce stade ». Changement : levée pour les seules intégrations nommées par un mandat de tranche ; ailleurs, D5 demeure. Consignation : MEC-0006 blocs 6 et 11, MEC-0005 §10 ; `LOT-1M-CLOTURE.md` non modifié |
| CT | CT-08 (attendu reformulé par 1P-Q12), CT-12 |
| Tests | chaque intégration est testée contre les oracles indépendants O1 à O7 (`tests/…/Geometry/ExactOracles.cs`) ; parité A-3 avec les grandes emprises en I2 (T12, T13, T14, T19 en 1 600 × 1 600, RL01, RL02) |
| Dépendances | I1 intègre la classe 1 (§3.2) ; I2 les classes 2 et 3 ; I3 la classe 4 et les instants de contact |

### 2.9 1P-Q4-bis — Oracle de test

| Rubrique | Contenu |
|---|---|
| Décision | « Classer la question comme sans objet dans sa formulation initiale, compte tenu du choix Q4-B. Ce classement est une conséquence technique proposée, non un nouvel arbitrage fonctionnel explicite. Conserver les oracles indépendants pour tester le noyau et ses futures intégrations. » |
| Règles et documents | 1O L929 ; mandat LOT-1M v1.1 §10.1 (O1 à O7) ; `ExactOracles.cs` L164–L899 |
| Confirmées | les oracles O1 à O7 restent dans les tests ; ils ne sont pas appelés par le moteur |
| Modifiées | aucune |
| CT | CT-08 |
| Tests | voir 1P-Q4 |
| Dépendances | aucune |

### 2.10 1P-Q5 — Libellé du motif B-3

| Rubrique | Contenu |
|---|---|
| Décision | « Afficher le message suivant : « Bataille suspendue : aucune unité jouable. » Cette décision porte uniquement sur le libellé et ne définit aucune nouvelle condition de victoire ou de défaite. » |
| Règles et documents | B-3 (LOT-1K/11 L12) ; L894 (« libellé technique à fixer ») ; L949 ; LOT-1K/02 L85 ; A-10.3 (`aucun camp apte`, prioritaire ; LOT-1K/11 L19–L21) ; CT-03 (LOT-1L/02 L34) ; 1O L596–L615, L931–L936 |
| Confirmées | B-3, A-10.3 et sa priorité, B-6 ; aucune issue de bataille |
| Modifiées | aucune. **Précisés :** le nom technique du motif B-3 laissé « à définir » (L894, L949), fixé par l'option B, et le texte affiché |
| CT | CT-03 |
| Tests | I1 : chaîne exacte « Bataille suspendue : aucune unité jouable. » (espaces ordinaires avant le deux-points, vérifiés dans la transcription) ; nom technique du motif documenté ; message A-10.3 distinct, choix d'affichage soumis au propriétaire |
| Dépendances | **lecture compatible, pas un conflit** : la décision a deux éléments, qui se cumulent sur le modèle d'A-10.3 (motif `aucun camp apte`) ; l'**option B** fixe le **nom technique** du motif B-3, `joueur sans unité apte, contrôleurs inactifs` (1O L609, L934), que L894 et L949 laissaient « à définir » ; le **message cité** est le **texte affiché**. L'identifiant de code reste libre. Le message affiché pour A-10.3 n'est pas décidé : le mandat I1 propose « Bataille suspendue : aucun camp apte. », tiré du nom adopté du motif, et soumet ce choix d'affichage au propriétaire (livrable 5, §3.2) |

### 2.11 1P-Q6 a — Durée des connaissances déclarées

| Rubrique | Contenu |
|---|---|
| Décision | « Conserver les connaissances initiales déclarées par le scénario tant que la situation de l'unité concernée reste inchangée. Les autres unités du camp utilisent cette connaissance dans leurs calculs autorisés. » |
| Règles et documents | S12 (L82 : « Une unité **révélée** redevient cachée… ») ; PA-1b (PA-1/01 L8) ; R4 ; A-10.4 (LOT-1K/06 L22) ; L881 ; B-2 (LOT-1K/11 L11) ; G4 (L142) ; QO-12 ; 1O L374–L417 (option A, L397) |
| Confirmées | B-2 (vue du camp, aucune copie dans les mémoires) ; G4 (chemins sur la connaissance du camp) |
| Modifiées | aucune. **Précisée :** S12 vise les unités révélées, non les unités déclarées ; une déclaration dure tant que la situation de l'unité déclarée reste inchangée, donc toute la bataille au premier incrément (QO-12, A-7) |
| CT | CT-06, CT-07 |
| Tests | I1 : unité déclarée toujours dans la vue du Joueur après plusieurs cycles ; I2 : contournée par la zone de toutes les unités du Joueur ; I3 : toujours visible après des pas acceptés loin d'elle |
| Dépendances | **lecture à connaître :** « l'unité concernée » est l'unité déclarée (option A du 1O : « tant que rien ne change physiquement pour elle »), et « les autres unités du camp » sont les unités du Joueur, la déclaration étant connue au niveau du camp. L'autre lecture, une connaissance attachée à une unité observatrice et perdue quand elle bouge, correspondrait à l'option B, non retenue |

### 2.12 1P-Q6 b — Déclaration totale

| Rubrique | Contenu |
|---|---|
| Décision | « Autoriser un scénario à déclarer tout ou partie des ennemis connus dès son initialisation. » |
| Règles et documents | L881, texte exact : « La visibilité perceptive complète ne peut pas être certifiée sans algorithme validé. Les scénarios de test peuvent fournir des connaissances initiales autorisées explicites, sans simuler une omniscience (A-10.4). » ; A-10.6 (provenance) ; T1K-81 ; 1O L388–L389 |
| Confirmées | A-10.4 ; A-10.6 (la provenance d'une déclaration est le scénario) |
| Modifiées | **L881 précisée** : « sans simuler une omniscience » interdit au moteur de déduire une connaissance de l'état réel ; il n'interdit pas une déclaration explicite, unité par unité, même totale. Si l'on avait lu L881 comme interdisant une déclaration totale, 1P-Q6 b la modifierait ; la consignation est la même : MEC-0006 M6-C01 et M6-C08, MEC-0005 §10 |
| CT | CT-02, CT-06, CT-07 |
| Tests | I1 : scénario où toutes les unités non-Joueur sont déclarées : création acceptée ; déclaration d'une unité inexistante : refus atomique |
| Dépendances | I2 déclare toutes les unités non-Joueur (§4 du livrable 4) |

### 2.13 1P-Q6 c — Scène Godot

| Rubrique | Contenu |
|---|---|
| Décision | « Considérer la scène Godot du prototype comme un scénario de test au sens d'A-10.4. » |
| Règles et documents | A-10.4 ; `PrototypeScene.cs` L9 (« scénarios fixes de démonstration […] des données, et non des règles de jeu ») ; 1O L390 |
| Confirmées | les scénarios du client sont des données |
| Modifiées | aucune |
| CT | CT-07 |
| Tests | I1 : la scène de bataille déclare ses connaissances ; contrôle fumée |
| Dépendances | aucune |

### 2.14 1P-Q7 — Corps caché

| Rubrique | Contenu |
|---|---|
| Décision | « Un corps caché est révélé lorsqu'un soldat le rencontre. Il reste visible pendant le chevauchement, puis redevient caché lorsque cette relation cesse, en l'absence d'une autre source de visibilité. Ne pas introduire de mémorisation persistante des corps découverts. » |
| Règles et documents | ARB-B (L122) ; S11 (L81), S12 (L82) ; PA-1a, R5, PA-α, R2 (PA-1/01 L7, L11, L14, L12) ; L978 ; PA1-21 (PA-1/02 L18) ; option A du 1O (L242, L946 : « toute intersection compte, et rester dessus le garde visible ; la restitution est rattachée à la portion du pas où le corps est touché ») ; relecture 1O, O-6 |
| Confirmées | ARB-B (le corps reste traversable) ; S12 sans marqueur ; aucune mémoire |
| Modifiées | aucune. **Précisées :** PA-1a et R5 pour un volume traversable (rencontre = intersection, contact ou recouvrement : lecture α) ; PA-α (rester sur le corps le garde visible) ; R2 (restitution rattachée à la première portion où le corps est touché, précision O-6 de la relecture) |
| CT | CT-07, CT-08, CT-10 |
| Tests | I3 : PA1-21 ; corps caché sur la case d'arrivée : visible tant que le soldat y reste, caché après son départ ; corps déclaré : toujours visible |
| Dépendances | composition des sources (§3.4) ; classes 2 à 4 (§3.2) |

### 2.15 1P-Q8 — Plusieurs bloqueurs

| Rubrique | Contenu |
|---|---|
| Décision | « Révéler tous les bloqueurs de la première portion physiquement bloquée. Ne révéler aucun bloqueur situé exclusivement dans les portions ultérieures. Ne pas imposer un classement chronologique des bloqueurs au sein d'une même portion. » |
| Règles et documents | R1 ; PA1-15, PA1-48 (PA-1/02 L12, L45) ; PA-1/03 L24 ; L980 (« ordre des bloqueurs » non ratifié) ; Q3.5 (L224) ; 1O L266–L303, L951–L957 |
| Confirmées | refus sans débit ni recalcul (Q3.4, Q4.21) ; pas de repli (A-6) |
| Modifiées | aucune. **Précisée :** R1 pour plusieurs bloqueurs. Pour une liste à présenter, l'ordre canonique des identifiants suffit (Q3.5, CT-11) ; ce n'est pas un ordre chronologique |
| CT | CT-07, CT-09, CT-10, CT-11 |
| Tests | I3 : deux unités cachées bloquant la même branche : toutes deux révélées ; une dans la rotation, une dans la branche : seule la première ; PA1-48 |
| Dépendances | §3.5 ; aucune classe 5 |

### 2.16 1P-Q9 — Fin de l'obstruction

| Rubrique | Contenu |
|---|---|
| Décision | « Un ennemi révélé par blocage reste visible jusqu'au premier pas accepté du soldat à l'origine de cette révélation, sauf si une autre source de visibilité le maintient visible. Les changements de sélection, de phase et de tour n'interrompent pas cette révélation. » |
| Règles et documents | R1 (« tant qu'elle subsiste ») ; R4 (PA-1/01 L13) ; PA-1b ; S12 ; PA1-19, PA1-44 (PA-1/02 L16, L41) ; 1O L305–L335, L959–L962 |
| Confirmées | R4 (aucune expiration par phase ou tour) ; PA1-44 |
| Modifiées | aucune. **Précisée :** le critère de fin de R1 |
| CT | CT-07, CT-10 |
| Tests | I3 : PA1-19, PA1-44 ; changement de sélection, fin de phase, tour suivant : toujours visible ; premier pas accepté du soldat : caché, sauf contact ou déclaration |
| Dépendances | §3.4 |

### 2.17 1P-Q10 — Contact d'un instant

| Rubrique | Contenu |
|---|---|
| Décision | « Tout nouveau contact physique pendant un déplacement accepté constitue une rencontre, même s'il n'existe qu'à un instant unique. Le contact peut intervenir en rotation, en translation ou à l'arrivée. Un contact au seul instant initial ne déclenche pas de révélation. Ne pas assimiler les contacts hypothétiques d'un pas refusé à des rencontres effectives. » |
| Règles et documents | PA-1a, R3, R5 (PA-1/01 L7, L10, L11) ; L978 ; D-6, D-8, C1 (consolidation hors dépôt L236–L265) ; PA1-12, PA1-49 ; 1O L337–L372, L964–L969 |
| Confirmées | R5 (« contact limité au seul instant initial » : aucune rencontre) ; L978 (contact hypothétique d'un pas refusé : rien) |
| Modifiées | aucune. **Précisées :** PA-1a, R3, R5 pour un contact d'un instant unique, à tout instant du pas autre que l'instant initial |
| CT | CT-07, CT-08, CT-10 |
| Tests | I3 : PA1-12 (tangence en rotation), contact frontal à l'arrivée (T_c = {1}), PA1-49 (contact à t = 0 seulement : rien), PA1-30 (pas refusé : rien) |
| Dépendances | classes 2 et 4 ; « instant initial » (§3.4) ; addendum §5 (§4.4) |

### 2.18 1P-Q11 — Seconde unité au contact

| Rubrique | Contenu |
|---|---|
| Décision | « Une unité ennemie déjà révélée reste visible tant qu'au moins une unité du joueur maintient un contact physique avec elle. Consigner explicitement cette extension de PA-α. Distinguer le déclenchement d'une révélation de son maintien. » |
| Règles et documents | PA-α, formulation du propriétaire (PA-1/01 L14) : « Une unité déjà révélée reste observable après l'arrêt du mouvement tant qu'un contact physique non bloquant avec l'unité du Joueur persiste. Cela ne déclenche aucune révélation passive d'une unité encore cachée. » ; L974 (« avec l'unité du Joueur concernée ») ; L978 (« ne tranche pas le contact purement statique d'une seconde unité du Joueur ») ; PA1-34, PA1-46 ; CT-07 L76 ; 1O L617–L646, L971–L976 |
| Confirmées | « aucune révélation passive d'une unité encore cachée » (le contact ne déclenche jamais) |
| Modifiées | **PA-α étendue :** le maintien vaut pour le contact de **toute** unité du Joueur, et non plus de la seule « unité du Joueur concernée » ; la réserve de L978 est levée pour le premier incrément. Consignation : MEC-0006 M6-C14 (« contact maintenu ») ; MEC-0005 §10, deuxième tiret ; PA-1/01 et L974, L978 non réécrits |
| CT | CT-07, CT-08 |
| Tests | I3 : exemple de 1O L627–L631 (B au contact statique de H, A s'éloigne : H reste visible) ; PA1-34, PA1-46 (désormais réglés) ; contact cessant pour toutes : S12 |
| Dépendances | classe 1 (contact au repos) ; §3.4 |

### 2.19 1P-Q12 — CT-08, ligne 88

| Rubrique | Contenu |
|---|---|
| Décision | « Reformuler CT-08 L88 pour couvrir les contacts géométriquement constructibles. Documenter les configurations impossibles et leurs conditions d'exclusion. Respecter les domaines de validité du lemme de réseau, de C3 et des démonstrations consolidées. Ne modifier aucune règle de placement, d'orientation ou de collision à l'occasion de cette correction. » |
| Règles et documents | LOT-1L/02 L88, texte exact de l'attendu : « **Preuve attendue :** contact bord/bord et coin/bord (y compris à 45°), secteur tangent à un bord (…) Aucun disque circonscrit ne doit remplacer le volume réel. » ; lemme L, C1, C2, C3, R-1, D-8, H2 à H8 (consolidation v2 hors dépôt, SHA-256 `85ead84a…7107`, §1.7, §1.8, §1.15) ; contre-expertise §9 (SHA-256 `18439f19…6c23`) ; rapport LOT-1M L296–L305 (essais C7) ; 1O L419–L441 |
| Confirmées | lemme L, C1, C3 et leurs domaines ; aucune règle de placement, d'orientation ou de collision touchée |
| Modifiées | **CT-08, proposition technique non acceptée**, et non règle adoptée : l'attendu de L88 est remplacé, pour MEC-0006, par le texte du bloc 7 (livrable 3, §3.3). Consignation : MEC-0006 bloc 7 ; MEC-0005 §10 ; `LOT-1L/02` et ses manifestes non modifiés |
| CT | CT-08 |
| Tests | I1 à I3 : contacts constructibles construits ; impossibilités vérifiées comme telles (pas de scénario fabriqué) |
| Dépendances | domaine : 1P-Q2 (H3), 1P-Q3 (H4) |

---

## 3. Points traités avec soin

### 3.1 1P-C-2 b1 — « faute de TU »

**a) Textes en présence.**
- **Ordre des contrôles d'un pas** (MEC-0003, « Exécution d'un ordre », L561–L564) : rotation, puis passage et volume, puis « coût réel du pas, et ressources : les TU et l'énergie doivent suffire ». « Si un contrôle échoue : le pas est refusé » (L566) ; le résultat indique « en cas d'arrêt, le motif » (L571). A-3 reprend ces règles pour MEC-0005 (LOT-1K/06 L12) ; CT-12 exige la parité des « motifs de refus » (LOT-1L/02 L118).
- **A9** (L550) : « tous les contrôles de rotation, de passage et de ressources sont effectués avant de modifier l'état de l'unité ».
- **R1** (PA-1/01 L9) : « un blocage physique réellement constaté par une unité cachée révèle celle-ci même si le pas est refusé avant contact ».
- **MEC-0005, section 9**, reprise de R1 dans le registre (L978) : « un **vrai bloqueur** est révélé même sans contact ».
- **MEC-0005, section 4** (L905) : « Une rencontre imprévue qui empêche un pas non commencé entraîne refus sans coût ni modification de l'état du pas, interruption et révélation selon S9/S11 pour le Joueur ».
- **Code de MEC-0003** [lecture du code] : `EvaluateStep` (L65–L93) applique d'abord les contrôles de carte (`PlanStep` : case d'arrivée L166, rotation L171–L195, passage L197–L219), puis les TU (L75), puis l'énergie (L80). Le motif `InsufficientTu` n'apparaît que si la carte ne refuse pas le pas.
- **Cas prévisionnels**, non validés : PA1-14 (PA-1/02 L11) et PA1-25 (L22), dont l'inférence « Si ce même occupant constituait aussi un véritable bloqueur, S11/R1-A resterait applicable » est contraire à 1P-C-2 b1 pour les TU.
- **Confirmation proposée par le LOT-1O**, C-2 (i) (1O L191, L901) : « un manque de TU ou d'énergie n'empêche jamais de révéler un bloqueur réel ». Le propriétaire a répondu B : la confirmation n'est pas donnée, et la décision porte sur les seules TU.

**b) Confrontation.**
- Lus ensemble et à la lettre, l'ordre L561–L564 et A9 font examiner le passage, donc un bloqueur caché, avant les ressources ; R1 révèle ce bloqueur « même si le pas est refusé avant contact » ; L905 attache la révélation à la rencontre qui empêche le pas. Il en résulte qu'un bloqueur caché d'un pas impayable en TU serait révélé. 1P-C-2 b1 écarte ce résultat : **une modification normative est nécessaire**.
- Elle ne peut pas porter sur l'ordre des contrôles. Placer les ressources en tête changerait les motifs de refus : un pas à la fois bloqué par la carte et impayable rendrait « TU insuffisantes » au lieu du motif de carte de MEC-0003 (`ArrivalBlocked`, `RotationBlocked`, `WallOnEdge`, `VolumeCollision`, `NoPracticablePassage`). La parité A-3 et CT-12 seraient rompues, et MEC-0003 modifiée.
- Elle porte donc sur **la révélation** : R1, sa reprise en L978 et la clause « révélation » de L905.

**c) Consignation retenue, la plus simple.** L'ordre des contrôles et les motifs de refus de MEC-0003 sont conservés ; un pas refusé dont les TU manquent ne révèle rien. Texte de MEC-0006, M6-C12 (a) : « si son coût réel en TU dépasse les TU de A, aucune unité cachée n'est révélée, même si l'une d'elles bloquerait aussi le pas ; le motif communiqué au Joueur ne désigne alors aucune unité qu'il ne connaît pas » ; et, à la fin de M6-C12 : « l'ordre des contrôles et les motifs de refus de `MEC-0003` sont inchangés ».
- **Disposition modifiée, identifiée précisément :** R1, telle que formulée en PA-1/01 L9, résumée en L974 et redite en L978 (« un vrai bloqueur est révélé même sans contact ») ; et l'extrait cité de L905. Aucun de ces textes n'est réécrit : la section 10 de MEC-0005 nomme la restriction, y compris la phrase de L978.
- **Motif communiqué au Joueur.** Quand le moteur évalue les contrôles dans l'ordre L561–L564 sur l'état réel et qu'un bloqueur caché non révélé échoue avant les TU, le motif rendu au Joueur ne peut pas le désigner : ce serait une fuite, contraire à la section 5 de MEC-0005 (L931 : « le contrôleur n'accède pas à la vérité physique cachée réservée à l'exécution ») et à M6-C16. Le motif rendu est le premier contrôle en échec parmi ceux que le Joueur peut connaître : carte, unités connues, puis TU. C'est un motif réel du refus. MEC-0003 ne connaît pas d'unité cachée ; ses motifs ne sont donc pas touchés, et la parité mono-unité non plus. Il s'agit d'une conséquence technique de la non-fuite, et non d'une règle nouvelle.

**d) Planification et exécution.**

| Situation | Ce qui se passe | Effet de 1P-C-2 b1 | Nature |
|---|---|---|---|
| **Ordre refusé à la planification** : destination hors de la zone, faute de TU | aucun pas n'est tenté (Z1, G3 ; `ExecuteOrder` L135–L138) ; la zone est calculée sur la vue du Joueur (QO-16, G4) et ne dépend d'aucune unité cachée | aucune révélation | **confirmation** : R1 suppose un pas refusé, et la vue ne contient pas les unités cachées |
| **Pas refusé à l'exécution**, coût réel en TU supérieur aux TU | contrôle sur l'état réel ; un bloqueur caché pourrait aussi échouer | aucune révélation ; motif « TU insuffisantes » si la carte et les unités connues ne refusent pas le pas | **modification** de R1 et de L905 |

Pour la planification, le même raisonnement vaut quand c'est l'énergie qui manque : aucun pas n'étant tenté, rien n'est révélé. Ce n'est pas une extension de 1P-C-2 b1, mais la portée même de R1.

**e) Quand le cas d'exécution survient-il ?** [Inférence, reprise de 1O L194] Sous B-7, le terrain est connu, la carte immuable hors essais (B-4 (g)), les unités connues immobiles (QO-12), et le chemin planifié est payable. Un pas impayable à l'exécution n'existe donc **qu'en essai B-4 (g)** (hausse de coût, type T16 et T17 de MEC-0003), ou dans une mécanique future (ordre pas à pas, coûts variables). En jeu, 1P-C-2 b1 n'a d'effet visible qu'à la planification, où il confirme l'existant.

**f) Les autres causes de refus.**
- **Énergie insuffisante, TU suffisantes, bloqueur caché**, à l'exécution. 1P-C-2 b1 ne vise que les TU, et le propriétaire demande de ne pas l'étendre. Le comportement est donc **déjà défini** par les règles adoptées, appliquées telles quelles : R1, L905, L978 et l'ordre L561–L564 révèlent le vrai bloqueur, selon M6-C12 (b). Le LOT-1O classait cette lecture comme reprise de règles existantes (1O L191 : les ressources « ne sont pas un obstacle physique »).
  - Ce cas ne survient qu'en essai B-4 (g) ; il est sans effet sur I1 et I2, qui ne révèlent rien. Ce n'est pas un arbitrage nécessaire.
  - Question facultative QF-1, au mandat de I3 seulement : le propriétaire peut, par une décision distincte, aligner l'énergie sur les TU ; à défaut, le comportement ci-dessus s'applique. MEC-0006 le consigne dans M6-C12.
- **TU et énergie toutes deux insuffisantes** : le pas est refusé faute de TU ; 1P-C-2 b1 s'applique. Couvert.
- **Autres causes de refus**, couvertes par d'autres décisions et non par 1P-C-2 b1 : carte (1P-C-2 b2, 1P-Q8), posture (1P-C-3), destination hors zone (portée de R1), commande hors phase ou unité inapte (aucun pas tenté), bataille suspendue (aucun pas tenté).
- **Clause (iii) de C-2** (1O L191 : l'ordre interne du code de MEC-0003 ne fixe pas la règle de MEC-0005) : formellement couverte par la lettre « Option B », elle est **réglée en substance** par 1P-C-2 b1, b2 et 1P-Q8 ; la lire comme « l'ordre du code fixe la règle » contredirait le texte de b1 et le mot « physiquement » de b2 et de Q8. 1P-C-2 b2 et 1P-Q8 définissent la révélation par les portions physiques, indépendamment de l'ordre interne du code. Cet ordre ne fixe que les motifs de carte de MEC-0003, conservés.

### 3.2 1P-Q4 — D5, Q4-bis et noyau par tranche

**D5 levée de façon circonscrite.**
- D5 (`LOT-1M-CLOTURE.md` L26) : « Aucune intégration du noyau dans le moteur autorisée à ce stade ». Le rapport du LOT-1M (L68) exige pour toute intégration « une fiche et une décision propres » ; LOT-1L/02 L135 exige une fiche et un mandat exécutable.
- Après 1P-Q4 : la **fiche propre** est MEC-0006 ; la **décision propre** est chaque mandat de tranche, qui **nomme les fonctions intégrées**. Toute autre intégration reste couverte par D5, par exemple un remplacement de la géométrie de `MovementModel` par le noyau, qui modifierait MEC-0003.
- Le noyau reste `internal` (mandat LOT-1M, critère C3) ; le moteur de bataille, dans le même assembly, l'appelle ; le client ne le voit pas.

**Q4-bis.** La question portait sur l'usage du noyau comme oracle des seuls tests, dans la voie A. La voie B l'intègre au moteur : la question perd son objet. Les oracles O1 à O7, écrits dans les tests et indépendants du noyau, restent l'outil de vérification des intégrations.

**Aucune restriction de domaine.** Q1.2, QO-11 et la parité A-3 valent en entier dès I1 : la voie A n'est pas introduite.

**Partie du noyau intégrée par chaque tranche, au moment où elle devient nécessaire :**

| Fonction (`Movement/Geometry/`) | Classe (D-1′) | Tranche | Usage | Oracle de test |
|---|---|---|---|---|
| `Footprint`, `ConvexPolygon` | construction | **I1** | emprise d'une unité centrée sur sa case, orientée selon l'une des huit directions | `ExactOracles.FootprintVertices` |
| `ContactGeometry.Classify` | 1 (relation statique) | **I1** | validation de l'état initial : chevauchement entre conscients refusé, contact admis | O1 `AlignedFrameRelation`, O2 `ClipRelation` |
| idem | 1 | I3 | maintien par contact au repos (PA-α étendue, 1P-Q11) ; chevauchement d'un corps à l'arrêt (1P-Q7) | O1, O2 |
| `ContactGeometry.Translate` (T_o) | 2 | **I2** | blocage d'une translation ou d'une branche par une unité consciente, en planification et en exécution | O3 `MinkowskiTimes`, O1 |
| `ContactGeometry.RotationOverlaps` | 3 | **I2** | blocage d'une rotation préparatoire par une unité consciente | O5, O7 `SweepMeetsClosed` |
| `ContactGeometry.Translate` (T_∩, T_c) | 2 | **I3** | rencontre en translation ou à l'arrivée, hors instant initial (1P-Q10) ; corps traversé (1P-Q7) | O3, O4 |
| `ContactGeometry.RotationContacts` | 4 | **I3** | rencontre par contact en rotation (1P-Q10, R3) | O6 `ExpectedContacts` |
| `RotationOverlaps` sur un corps | 3 | I3 | corps recouvert pendant une rotation (1P-Q7) | O5, O7 |
| ordre des premiers chevauchements, instant d'un recouvrement en rotation | 5 | **aucune** | exclu par 1P-C-1 ; inutile grâce à 1P-Q8 (sans classement) et à 1P-Q7 (restitution par portion) | — |

**La validation de l'état initial de I1 exige-t-elle déjà `ContactGeometry.Classify` ? Oui.** [Lecture du code et inférence]
- Le code existant ne teste une emprise orientée que contre des pavés alignés : murs, cases infranchissables, bords (`StepGeometry.cs` L175–L214 ; 1O L162).
- Or deux unités conscientes de l'état initial peuvent se chevaucher sans partager une case : une emprise peut dépasser sa case (Q1.2, 1P-Q2), et une unité orientée en diagonale n'est pas un pavé aligné (1P-Q3).
- Distinguer le contact admis du chevauchement refusé (L878, T1K-70, T1K-71, TJ-22) exige une relation statique exacte entre deux emprises orientées : c'est la classe 1.
- Sans `Classify`, I1 devrait restreindre les dimensions, ce que 1P-Q4 interdit.
- Les obstacles de carte restent contrôlés par `StepGeometry.RestIsFree` (code de MEC-0003, appelé sans modification). La parité du noyau avec `Collision` pour les pavés alignés est établie par le LOT-1M (rapport L306, C5).

**CT-08.** Le 1O notait qu'en voie B, CT-08 devait être accepté avant I1 (1O L441). 1P-Q12 reformule son attendu ; MEC-0006 l'applique comme contrat de vérification (bloc 7). Aucune décision supplémentaire n'est requise.

### 3.3 1P-Q2 et Q1.2

- A1 (L511) : « Au repos, l'emprise de l'unité est centrée sur le centre de sa case ». Q1.2 (L166) : « Le volume peut dépasser sa case ; les collisions restent obligatoires ». MEC-0003 en donne un exemple accepté et intégré : T13 (L610), unité de 1 600 × 1 600 mm dont « le volume dépasse la case ».
- 1P-Q2 confirme les deux : le **centre** est fixé, l'**étendue** ne l'est pas. Aucune incompatibilité.
- Le centrage au centre de la case garantit l'hypothèse H3 du lemme L et de C3 (consolidation §1.15). Le dépassement de la case sort l'emprise du domaine de la voie A, que 1P-Q4 n'introduit pas.

### 3.4 Composition des sources : 1P-Q7, 1P-Q9, 1P-Q10 et 1P-Q11 relus selon l'addendum, point 4

**Sources par lesquelles le Joueur connaît une unité non-Joueur U, dans le premier incrément :**

| Source | Nature | Apparition | Disparition | Déclenche ou maintient | Décisions |
|---|---|---|---|---|---|
| Déclaration du scénario | **connaissance** (non perception) | création | quand la situation de U change : jamais au premier incrément | ni l'un ni l'autre : connaissance initiale | A-10.4, 1P-Q6 a et b |
| Obstruction | perception (détection physique) | refus d'un pas de A où U bloque la première portion bloquée, TU suffisantes | premier pas accepté de A | déclenche et maintient | R1, 1P-C-2 b1 et b2, 1P-Q8, 1P-Q9 |
| Rencontre | perception (détection physique) | pendant un pas accepté d'une unité du Joueur : intersection avec U à un instant autre que l'instant initial | fin du pas | **déclenche seulement**, transitoire (restitution R2) | PA-1a, R3, R5, R2, 1P-Q7, 1P-Q10 |
| Contact maintenu | perception (détection physique) | dès qu'une unité du Joueur touche U, ou, pour un corps, le touche ou le recouvre | quand plus aucune ne le fait | **maintient seulement** une unité déjà révélée | PA-α étendue par 1P-Q11 ; 1P-Q7 |
| Perception visuelle, communication | — | **absentes** du premier incrément (mécanisme provisoire, §4.6) | — | — | addendum §2 |

**Règle de composition** (MEC-0006, M6-C14) : U est visible si une déclaration ou une obstruction est active, ou si U, visible avant l'événement ou rencontrée pendant celui-ci, reste au contact d'une unité du Joueur. Sinon, S12. La disparition d'une source n'annule pas les autres ; chaque source est réévaluée à chaque pas d'une unité du Joueur (R4).

**Relecture de chaque décision :**
- **1P-Q7.** « Révélé lorsqu'un soldat le rencontre » : source « rencontre », avec la lecture α du 1O (intersection). « Reste visible pendant le chevauchement » : source « contact maintenu », pour un corps. « Redevient caché lorsque cette relation cesse, en l'absence d'une autre source » : le texte même applique la composition. Un corps déclaré reste connu. Un corps touché sur son bord sans recouvrement, à l'arrêt, reste visible par 1P-Q11 (lecture : un corps est une unité ; voir la tension T-4 au §5). **Aucune mémoire** : la fin de la perception efface ce que la perception avait donné, et seulement cela.
- **1P-Q9.** Source « obstruction », dont la disparition est fixée ; « sauf si une autre source de visibilité le maintient visible » applique la composition.
- **1P-Q10.** Source « rencontre » : un déclencheur. Elle ne maintient rien par elle-même : à la fin du pas, la visibilité ne subsiste que par une source de maintien.
- **1P-Q11.** Source « contact maintenu » : un maintien, jamais un déclencheur (« Distinguer le déclenchement d'une révélation de son maintien »). L'extension de PA-α est consignée (§2.18).

**Perte de perception et perte de connaissance.** La déclaration est une connaissance sans perception : la fin des perceptions ne l'efface pas. Une unité seulement perçue redevient cachée sans laisser de connaissance (S12, 1P-Q7) : au premier incrément, il n'existe ni mémoire d'unité ni dernière position connue. **Dépendance future :** une mémoire de la dernière position connue d'une unité modifierait S12 (« sans indication persistante de sa position »), sous-décision adoptée de MEC-0001 ; elle exigerait une décision du propriétaire.

**« Instant initial » de 1P-Q10.** C'est l'instant initial du **pas** exécuté. Cette lecture et une lecture « instant initial de l'ordre » donnent le même résultat : un contact apparu à l'arrivée du pas précédent est déjà une rencontre de ce pas-là (« à l'arrivée »). Seul un contact antérieur à l'ordre et limité au premier instant reste sans effet, comme le veulent R5 et PA1-49.

### 3.5 Définition de la « première portion physiquement bloquée »

Définition consignée dans MEC-0006, M6-C12 (b), pour la relecture :
- **Portions d'un pas**, dans l'ordre physique (A2, A5) : (1) la rotation préparatoire, s'il y en a une, au centre de la case de départ ; (2) la translation d'un pas orthogonal, ou la première branche d'un pas diagonal, du centre de départ au centre de la case intermédiaire du passage **retenu à la planification** (A-6, CT-09) ; (3) la seconde branche d'un pas diagonal.
- **Portion physiquement bloquée :** le volume réel qu'elle balaie chevauche (intérieurs) un obstacle fixe (mur, case infranchissable, bord) ou le volume d'une unité consciente, apte ou inapte, sur l'état réel. Le contact sans chevauchement ne bloque pas (Q4.2). Un corps ne bloque jamais (ARB-B). Un demi-tour n'est bloqué que si ses deux sens le sont (A7) ; ses deux sens balaient le même disque (L556), ils sont donc bloqués ensemble.
- **Première :** dans l'ordre physique (1), (2), (3), indépendamment de l'ordre interne des contrôles du code de MEC-0003, qui teste la case d'arrivée avant la rotation (`MovementModel` L166 contre L171–L195).
- **Exemples :** une case d'arrivée infranchissable bloque la dernière portion ; si une unité cachée bloque la rotation du même pas, c'est elle qui est révélée. Si la rotation est bloquée par un mur et qu'une unité cachée occupe la case d'arrivée, rien n'est révélé.

---

## 4. L'addendum

Les huit points de l'addendum sont traités ici, sauf le point 4 (composition des sources), traité au §3.4 avec les décisions auxquelles il s'applique. Le point 8 correspond au §4.7.

### 4.1 Point 1 — Posture

| Principe de l'addendum | Texte adopté en regard | Constat |
|---|---|---|
| Un personnage agenouillé ou couché peut changer de posture s'il en a les ressources, si son état le permet et si l'environnement autorise le changement de volume | GE-03 (L296) ; Q4.18 (L237), sous-décision de MEC-0001, qui reste `reportée` dans son ensemble (L51), de provenance [CIT] (résumé de l'orchestrateur, L155), absente de la table des renvois de MEC-0005 : « se coucher, s'agenouiller et se relever sont des actions distinctes, à coûts configurables, soumises à la validité physique » | cohérent ; l'addendum précise les conditions (ressources, état). MEC-0006 ne renvoie pas à Q4.18 |
| Le changement de posture actualise le volume, la position des yeux et les conditions de visibilité | GE-03 et Q1.2 : volume par posture ; aucune règle sur les yeux ni sur la visibilité | volume : confirmé ; yeux et visibilité : **principe nouveau**, sans mécanique adoptée |
| Se relever peut découvrir un ennemi, un corps ou un objet masqué | aucune règle ; suppose la perception visuelle | principe pour la perception future |
| 1P-C-3 ne concerne que le refus d'un ordre de marche ; il n'interdit pas les changements de posture | B-8 (LOT-1K/11 L17) ; 1P-C-3 | cohérent |
| Ne pas décider implicitement si un ordre de marche entraîne un redressement automatique | **Q4.18 (L237) : « la recherche et l'exécution d'une marche ne changent pas automatiquement la posture »**, sous-décision acceptée les 19 et 20 novembre 2026, de provenance [CIT], d'une fiche MEC-0001 qui reste `reportée` ; au premier incrément, B-8 suffit : l'ordre d'une unité non debout est refusé. OXCE fait relever l'unité avant de marcher (`docs/reviews/LOT-2A-MOUVEMENT-TACTIQUE.md` L133) | le LOT-1P ne décide rien. **Tension T-1** (§5) : Q4.18 répond déjà, hors du premier incrément ; MEC-0006 ne s'appuie pas sur elle |

**Exclusion de MEC-0005 et validation du LOT-1L.** Le changement de posture est exclu du premier incrément par A-4 (LOT-1K/06 L13 : « Hors périmètre : […] changements de posture »), A-7 (L16), la section 6 de MEC-0005 (L937 : « changement de posture ») et le LOT-1L (§3 de `LOT-1L/01` ; L964 : « transitions d'état ou de posture »). 1P-C-3 n'y ajoute rien.

**Le changement de posture entre-t-il dans I1 à I3 ? Non, par défaut.** Il est hors du périmètre validé par le LOT-1L ; l'addendum (point 7) interdit d'élargir automatiquement l'incrément ; l'y faire entrer exigerait un arbitrage d'extension du périmètre (coûts de posture, ouverts en L255 ; effets sur le volume pendant la bataille ; interaction avec B-8 et Q4.18). Conséquence au premier incrément : aucune découverte par redressement (mécanisme provisoire, §4.6).

### 4.2 Point 2 — Sources de perception

| Source | Règles adoptées | Dans I1 à I3 |
|---|---|---|
| **Perception visuelle** | aucune mécanique : L881 (« La visibilité perceptive complète ne peut pas être certifiée sans algorithme validé ») ; L256 (« Conditions détaillées de visibilité » : encore ouvert) ; LOT-1L §3 (« visibilité complètes » exclues) ; PA-1/01 L19 (aucune règle de perception ni de ligne de vue créée) | **absente** (provisoire) |
| **Détection physique** | S9 (L79, obstacles), S11 (L81) ; PA-1 (L974) ; 1P-Q7 à 1P-Q11 ; R1 précisée | présente, **source complémentaire** limitée au blocage et au contact ; elle ne constitue pas le système de visibilité. S9 sans objet (terrain connu, B-7) |
| **Renseignements déclarés** | A-10.4 (LOT-1K/06 L22), L881, 1P-Q6 a à c | présents |
| **Communication** | B-2 (LOT-1K/11 L11 : aucune copie automatique) ; A-10.4 (« pas de transfert automatique ») ; S11 sans filtre de radio pour le Joueur (L976 ; LOT-1K/11 L31) ; « Les droits de transmission hors de ce cas explicite restent à définir » (LOT-1K/01 L40) | **absente**, sauf la mise à jour inconditionnelle de la vue du Joueur par S11 |
| **Connaissances disponibles** | vue autorisée du camp (B-2, QO-13, QO-16, G4) ; trois couches (LOT-1K/11 L25–L31) | terrain fixe, unités du camp, déclarations, révélations en cours |

### 4.3 Point 3 — Corps

- La découverte visuelle d'un corps à distance suppose la perception visuelle : elle n'existe pas au premier incrément. Un corps n'y est connu que par déclaration (1P-Q6) ou par rencontre (1P-Q7).
- Contact et chevauchement sont des sources complémentaires (M6-C13, M6-C14), conformément à l'addendum.
- « Ne pas rendre un corps invisible uniquement parce que le chevauchement prend fin, si une autre source de perception demeure active » : satisfait par 1P-Q7 (« en l'absence d'une autre source de visibilité ») et par la règle de composition.
- Aucune contradiction. Limite provisoire : un corps voisin non touché reste invisible (§4.6).

### 4.4 Point 5 — Contact initial

**Textes réexaminés.**
- R5 (PA-1/01 L11) : « Aucun déclenchement par la seule initialisation, l'immobilité ou un contact limité au seul instant initial. » PA-1 est « limitée au premier incrément de MEC-0005 » (L974).
- 1P-Q10 : « Un contact au seul instant initial ne déclenche pas de révélation. »
- 1P-Q6 b : un scénario peut déclarer connues tout ou partie des unités non-Joueur dès l'initialisation.
- Addendum, points 2 et 4 : la détection physique est une source distincte ; chaque source a son apparition et sa disparition.
- Constructibilité : un contact statique sans chevauchement n'existe qu'entre deux unités orientées N, E, S ou W (lemme L ; contre-expertise §9 : T1K-70, PA1-22, PA1-37).

**Contradictions possibles, présentées sans adopter de règle :**
- **C-α — Lecture extensive de la « détection physique ».** Si l'addendum entendait que tout contact statique est une source de détection, une unité au contact d'une unité du Joueur dès la création serait détectée ; R5 et 1P-Q10 l'excluent. Le texte de l'addendum parle de « la révélation par contact ou blocage », c'est-à-dire d'un événement : il est compatible avec R5. **Pas de contradiction avec le texte ; tension avec une lecture extensive** (T-2 au §5).
- **C-β — Initialisation des scénarios.** La seule source initiale est la déclaration (1P-Q6 b). Un auteur de scénario qui veut qu'une unité au contact soit connue la déclare. Pas de contradiction.
- **C-γ — Maintien.** Un contact initial devient utile après une révélation : si A révèle H, B, au contact statique de H depuis la création, la maintient visible (1P-Q11). C'est la distinction voulue entre déclenchement et maintien. Pas de contradiction.
- **C-δ — Perception visuelle future.** Au déploiement, un soldat verrait un ennemi qui le touche. R5 ne vaut que pour le premier incrément ; un futur système de perception devra dire si l'initialisation déclenche une évaluation de la perception. Pas de contradiction actuelle ; c'est une **limite provisoire** (§4.6).
- **C-ε — « Instant initial ».** Instant initial du pas, équivalent à celui de l'ordre (§3.4). Pas de contradiction.

**Conclusion.** Aucune contradiction avec les règles adoptées ; une tension avec une lecture extensive de l'addendum. R5 et 1P-Q10 s'appliquent tels quels dans I1 à I3. Aucune règle de détection initiale n'est adoptée ; en adopter une modifierait R5 et 1P-Q10.

### 4.5 Point 6 — Travaux antérieurs sur la visibilité

| Thème | Adopté (référence) | Proposé ou analysé, non adopté (référence) | Dans I1 à I3 |
|---|---|---|---|
| Champ de vision | rien | rien dans Bastion ; Kowlting : aucune règle (dépôt Kowlting, `docs/CHRONIQUE.md` L1187–L1188) ; OXCE : étude non faite (`lot2l/LOT-2L-FONDATIONS-TACTIQUES.md` §7, hors dépôt : « L'étude d'OXCE est à faire : ligne de vue, portée, éclairage ») | absent |
| Ligne de vue | rien ; ouvert (L256) ; aucune règle créée (PA-1/01 L19) | LOT-2G E17, option B : « visibilité vérifiée pendant tout le vol (ligne de vue le long de l'arc) » (`LOT-2G-ARBITRAGES-MEC-0001.md` L349, non arbitrée) | absente |
| Postures | GE-03 (L296) ; Q1.2 (L166), Q1.6 (L171) ; Q4.18 (L237, [CIT], MEC-0001 reportée) ; B-8 ; 1P-Q3 ; 1P-C-3 ; principes de l'addendum, point 1 | effets de la posture sur la vue et coûts de posture (L255, ouverts) | états initiaux seulement ; aucun changement |
| Hauteur d'observation | rien, sauf le principe de l'addendum, point 1 (position des yeux) ; Q1.6 donne des hauteurs de volume (1 800, 1 200, 500 mm), non des hauteurs d'observation | — | absente |
| Obstacles | pour la marche : S8, S9 (L78–L79), B-7 ; « cases visibles ou explorées » : S6, S7 (L76–L77), SA-05 (L309), sans algorithme | rien pour la vue | terrain fixe entièrement connu |
| Distances de perception | rien | PA1-17 (PA-1/02 L14, prévisionnel) : le contact « ne crée aucun rayon de détection » | absentes |
| Obscurité, éclairage | rien | OXCE : étude non faite (LOT-2L §7) | absents |
| Fumée | rien | lecture d'OXCE : pénalité de chemin pour les unités non joueuses (`LOT-2A-MOUVEMENT-TACTIQUE.md` L137), non adoptée | absente |
| Camouflage | rien | rien | absent |
| Communication et radio | B-2 option C (LOT-1K/11 L11) ; A-10.4 (LOT-1K/06 L22) ; S11 sans filtre de radio pour le Joueur (L976 ; LOT-1K/11 L31) ; QO-13 (LOT-1K/01 L30) | modalités de transmission « à définir » (LOT-1K/01 L40 ; L931) ; critères T1K-79, T1K-80, T1K-90 | aucune transmission ; S11 met à jour la vue du Joueur |
| Visibilité dans `MEC-0002` (principes d'une fiche reportée) | SA-04 (L308), SA-07 (L311 : « ne sont révélés qu'à leur rencontre »), ES-02 (L371), ES-05 (L374), ES-13 (L382), RP-06 (L391 : « sans révéler de données cachées ») | LOT-2G E17 | hors périmètre |

### 4.6 Point 7 — Prototype : mécanismes provisoires

Consignés au bloc 10 de MEC-0006. Aucun ne devient une règle définitive.

| Mécanisme provisoire de I1 à I3 | Limite | Ce qui le remplacera |
|---|---|---|
| Aucune perception visuelle : seuls la déclaration, le blocage et le contact font connaître une unité | un ennemi ou un corps proche mais non touché reste invisible ; une unité au contact dès la création reste cachée jusqu'à un mouvement | système de perception, à décider (addendum points 1 à 4) |
| Connaissances déclarées par le scénario de test | tiennent lieu de reconnaissance ; ne sont pas une règle de perception | perception, communication, renseignement |
| Aucune communication ni radio ; aucune mémoire d'unité | la vue du Joueur est la seule connaissance du camp | règles de transmission (B-2, A-10.4) |
| Contrôleurs Hostile et Neutre sans action | les déclarations ne s'usent jamais ; aucun camp non-Joueur n'apprend rien des déplacements du Joueur | IA, et règles de révélation pour les autres camps (L905 : « selon les règles applicables pour les autres camps », non définies) |
| Pas de changement de posture | une unité non debout le reste ; aucune découverte par redressement | mécanique de posture, à décider (addendum point 1) |
| Disparition sans trace (S12) | aucune dernière position connue | mémoire éventuelle, qui modifierait S12 |
| Suspension sans reprise ni issue | la bataille s'arrête sur le message | reprise et conditions d'issue, à décider |

**Révision du découpage pour respecter l'addendum** (point 7 : « uniquement lorsque cela est nécessaire ») : une seule adaptation, dès I1, le **modèle de connaissance distingue les sources** (déclaration, puis, en I3, obstruction, rencontre, contact), au lieu d'un simple indicateur « connu ». Le premier incrément n'est pas élargi à la visibilité.

### 4.7 Point 8 — Listes demandées

**Décisions antérieures confirmées.** A1 et A-3 (1P-Q2) ; Q1.2 et QO-11 (1P-Q2, 1P-Q4) ; parité A-3 (1P-Q4) ; huit directions debout (1P-Q3) ; B-8 et la portée de R1 (1P-C-3) ; R5 et L978 (1P-Q10) ; A-10.4 (1P-Q6 c) ; AN-1 et A-10.5 (1P-C-1) ; l'ordre des contrôles L561–L564, A9 et les motifs de MEC-0003 (1P-C-2 b1, b2) ; ARB-B, S11, S12, Q4.20, B-2, B-7, QO-12, QO-16, A-6, inchangés. Q4.18 n'est ni confirmée ni modifiée : elle est seulement signalée (T-1).

**Décisions complétées ou précisées.** R1 (1P-C-2 b2, 1P-Q8, 1P-Q9) ; PA-1a, R3, R5 et R2 (1P-Q7, 1P-Q10) ; PA-α pour un corps (1P-Q7) ; S12 (portée : 1P-Q6 a) ; L881 (1P-Q6 b) ; Q1.6 et Q4.17 (1P-Q3) ; B-3, L894 et L949 (1P-Q5) ; L907 et L938 (1P-C-1) ; GE-03 (addendum point 1 : ressources, état, yeux, visibilité, en principe).

**Décisions modifiées.** R1, sa reprise en L978 et la clause de révélation de L905, restreintes pour les TU (1P-C-2 b1) ; PA-α, étendue (1P-Q11) ; D5, levée de façon circonscrite (1P-Q4) ; CT-08 L88, proposition technique reformulée (1P-Q12).

**Contradictions.** Aucune incompatibilité non résolue (§5). Tensions et écarts : T-1 à T-6 (§5).

**Arbitrages strictement indispensables restant ouverts : aucun.** Une question facultative est signalée pour le mandat de I3 :

| ID | Question facultative | Comportement par défaut | Effet sur I1 et I2 | Où la poser |
|---|---|---|---|---|
| **QF-1** | À l'exécution, un pas refusé parce que l'**énergie** manque, les TU suffisant, doit-il, comme pour les TU, ne révéler aucune unité cachée qui le bloque aussi ? | sans décision : révélation selon R1, L905 et L978 (M6-C12 (b)), puisque 1P-C-2 b1 ne vise que les TU ; le cas ne survient qu'en essai B-4 (g) | **aucun** | au mandat de I3, à titre facultatif |

Aucun arbitrage n'est indispensable à I1, I2 ou I3. Les autres points relevés sont des lectures consignées (T-3, T-4) ou des détails techniques résolus dans les livrables 4 et 5.

**Dépendances entre déplacement, posture, géométrie, perception et connaissance.**

| De | Vers | Nature de la dépendance | Premier incrément |
|---|---|---|---|
| Géométrie (1P-Q2, 1P-Q3, Q1.2, 1P-C-1, noyau) | Déplacement | collisions et passages par les volumes réels | I1 (validation), I2 (marche) |
| Géométrie | Détection physique | blocage par portion, contact, recouvrement d'un corps | I3 |
| Posture | Géométrie | volume par posture (GE-03, Q1.2, QO-11) | états initiaux, I1 |
| Posture | Déplacement | seule la marche debout (A-4, B-8) ; refus de l'ordre d'une unité non debout (B-8) | I2 |
| Posture | Perception visuelle | hauteur des yeux, découverte en se relevant (addendum point 1) | absente |
| Déplacement | Détection physique | rencontre, obstruction et maintien réévalués à chaque pas (R4) | I3 |
| Ressources | Détection physique | un pas impayable en TU ne révèle rien (1P-C-2 b1) ; énergie : R1 (M6-C12 (b)) | I3 |
| Détection physique | Connaissance | vue du Joueur (S11), sans mémoire (S12, 1P-Q7) | I3 |
| Déclaration | Connaissance | connaissance durable (1P-Q6 a) | I1 |
| Connaissance | Déplacement | planification sur la vue du camp (QO-16, G4, 1P-Q6 a) | I2, I3 |
| Perception visuelle, communication | Connaissance | sources futures, composées avec les autres (addendum point 4) | absentes |

---

## 5. Conflits, tensions et écarts

**Conflit qui arrête la consolidation d'un point : aucun.** Toutes les incompatibilités relevées sont résolues par une décision explicite du propriétaire, consignée au §2 : R1 contre 1P-C-2 b1 ; PA-α contre 1P-Q11 ; D5 contre 1P-Q4 ; L881 contre 1P-Q6 b.

| ID | Tension ou écart | Textes | Traitement proposé, sans nouvelle règle |
|---|---|---|---|
| T-1 | L'addendum demande de ne pas décider si un ordre de marche entraîne un redressement automatique ; Q4.18, sous-décision acceptée les 19 et 20 novembre 2026, dit déjà que la marche ne change pas automatiquement la posture. Sa provenance est [CIT] : un résumé de l'orchestrateur, que les pièces ne permettent pas de vérifier mot pour mot (L155) ; et MEC-0001 reste `reportée` dans son ensemble (L51) | addendum point 1 ; L51, L155, L237 | le LOT-1P ne décide rien ; MEC-0006 ne renvoie pas à Q4.18, B-8 suffisant au premier incrément. Rouvrir la question reviendrait à modifier Q4.18, hors du premier incrément, où la posture ne change pas. **Non bloquant** ; à porter à la connaissance du propriétaire |
| T-2 | Lecture extensive de la « détection physique » contre l'absence de révélation par un contact initial | addendum points 2 et 5 ; R5 ; 1P-Q10 | R5 et 1P-Q10 s'appliquent ; limite provisoire (§4.4). **Non bloquant** |
| T-3 | **Lecture compatible, non un conflit.** 1P-Q5 a deux éléments : « Option B », qui fixe le nom technique du motif B-3, `joueur sans unité apte, contrôleurs inactifs`, et un message cité, qui est le texte affiché | 1O L609, L934 ; L894, L949 ; mandat §2 | les deux sont consignés (MEC-0006 M6-C06 et bloc 3 ; MEC-0005 §10) ; l'identifiant de code reste libre. **Sans effet bloquant** |
| T-4 | Vocabulaire : « ennemi » (1P-C-2 b1, 1P-Q6 b, 1P-Q9, 1P-Q11) ; S11 et PA-1 parlent d'« unité cachée », de tout camp non-Joueur ; un corps est une unité | S11 (L81) ; PA-1/01 ; questions du 1O, rédigées avec « ennemi » | « ennemi » se lit « unité non-Joueur cachée au Joueur, Hostile ou Neutre, corps compris » (MEC-0006, fin du bloc 3). La lecture plus étroite créerait une différence entre camps qu'aucune règle ne fonde. **Non bloquant** ; à vérifier par la relecture |
| T-5 | Cas prévisionnels de PA-1 dont la « conséquence proposée » est désormais tranchée autrement | PA1-25 (inférence contraire à 1P-C-2 b1 pour les TU) ; PA1-34 et PA1-46 (réserve « ne tranche pas » levée par 1P-Q11) ; PA1-48 (candidat « premier blocage » remplacé par 1P-Q8) | ces cas ne sont pas validés (PA-1/02 L3) ; le mandat de I3 les instancie selon MEC-0006, sans modifier `PA-1/02` |
| T-6 | Le registre décrit en L5 « quatre fiches » et dit que seuls MEC-0003 et MEC-0004 sont implémentables | L5 | annotation datée (livrable 3, §3.1) |

**Écarts de corpus repris du LOT-1O, sans effet sur les décisions :** le mandat cite « CT-01 à CT-12 » alors que le LOT-1L en compte treize ; CT-13 est traité (MEC-0006, bloc 7) ; mention périmée en L953 (« non fusionnée dans `main` ») ; homonymies d'identifiants (1O L996–L1003), auxquelles s'ajoutent C-1 à C-4 du LOT-1K, distincts de 1P-C-1 à 1P-C-3.

---

## 6. Consignation : écritures proposées et fichiers non modifiés

**Écritures dans le registre** (livrable 3, §3), appliquées telles quelles par le coordinateur :
1. L5 : annotation ajoutée à la fin de la ligne ;
2. après L982 : section 10 de MEC-0005 ;
3. ensuite : fiche MEC-0006.

**Documents du lot**, sous `docs/reviews/LOT-1P/` : `01-REGISTRE-ARBITRAGES-LOT-1O.md`, `02-MATRICE-NORMATIVE.md`, `03-FICHE-MEC-0006.md`, `04-DECOUPAGE-I1-I3.md`, `05-PROJET-MANDAT-I1.md`, rapport de relecture, rapport de fin de lot.

**Non modifiés :** `docs/reviews/PA-1/*`, `docs/reviews/LOT-1L/*` (CT-08 compris) et leurs manifestes, `docs/reviews/LOT-1K/*`, `docs/reviews/LOT-1M-*`, `docs/reviews/LOT-1N-*`, `docs/decisions/`, `docs/references/`, les sections 1 à 9 et le tableau de MEC-0005, les fiches MEC-0001 à MEC-0004, le code, les tests, les workflows, le harnais et `CLAUDE.md`.

---

## 7. Contrôles exécutés par le producteur

| N° | Commande | Résultat |
|---|---|---|
| 1 | `git status --short` ; `git rev-parse HEAD` ; `git branch --show-current` | HEAD `97143ee…` ; branche `claude/lot-1p-adoption-perimetre-multi-unites` ; deux transcriptions non suivies |
| 2 | `git ls-files -z \| xargs -0 sha256sum`, comparé au témoin `lot1p/sha-depot-base.txt` (247 lignes), au début | `diff` : code 0, 247 fichiers identiques |
| 3 | `sha256sum` des deux transcriptions et des livrables du LOT-1O | empreintes de l'en-tête ; `LIVRABLES-LOT-1O.md` = `ac7f3194…a4a2` |
| 4 | Lectures (`sed -n`, `cat -n`, `grep -n`, outil Read) du registre, de LOT-1K, LOT-1L, PA-1, LOT-1M, LOT-1N, LOT-2A, LOT-2E, LOT-2G, du harnais, de la CI, du code et du client ; lecture ciblée de la consolidation et de la contre-expertise (hors dépôt), des notes LOT-2L et de Kowlting (`grep`) | code 0 |
| 5 | Vérification de l'identifiant MEC-0006 (livrable 3, §1) | libre |
| 6 | Essai du contrôle de traçabilité sur une copie hors dépôt (livrable 3, §5) | six codes conformes aux attendus |
| 7 | Comparaison finale des empreintes du dépôt | voir le compte rendu de remise |

Aucune compilation ni aucun test du dépôt n'a été lancé : le LOT-1P ne modifie pas le code.
