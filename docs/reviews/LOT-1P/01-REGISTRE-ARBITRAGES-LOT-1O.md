# BASTION — LOT-1P — Livrable 1 : registre consolidé des arbitrages du LOT-1O

**Statut :** production de l'agent producteur du LOT-1P, version 1.1 du 1er décembre 2026, corrigée après la relecture indépendante (constats m-2, m-4 et m-5 ; voir le livrable 2, « Traitement de la relecture »). Ce registre ne décide rien : il range les décisions du propriétaire, les rattache aux options préparées par le LOT-1O et qualifie leur nature.

**Destination :** `docs/reviews/LOT-1P/01-REGISTRE-ARBITRAGES-LOT-1O.md`.

**Sources.**
- Décisions : mandat LOT-1P, §2, message du propriétaire du 1er décembre 2026 à 14:52:56 UTC ; transcription `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`, SHA-256 `b227b9e8f10bafb8a8bd8455ca59882998e705aeef6bd264ea64f0069ba4c798`. Le texte des décisions est cité **mot pour mot**.
- Options : livrables v2.1 du LOT-1O, hors dépôt, `lot1o/LIVRABLES-LOT-1O.md`, SHA-256 `ac7f31948ccdb1f1bea9cbf614700f91ee312afaf153df932dbab32e1d79a4a2`, cités « 1O Lnnn » ; questions au §5 (1O L881–L980), fiches au §2 (1O L215–L646), confirmations au §1.5 (1O L184–L196).
- Relecture du LOT-1O : `lot1o/relecture/RELECTURE-LOT-1O.md`, avis final « favorable » (§7.8).

**Notation.** Les décisions sont préfixées « 1P- » : 1P-Q0 à 1P-Q12, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2, 1P-C-3. Le préfixe évite trois homonymies : les sous-décisions Q1 à Q5 de MEC-0001 (Q1.2, Q4.17…), les confirmations C-1 à C-4 du LOT-1K (`LOT-1K/01` L49–L50) et les questions Q0 à Q12 du LOT-1O elles-mêmes.

**Nature.**
- **Confirmation :** la décision reprend une règle adoptée, ou la seule lecture qu'elle admet.
- **Nouvelle décision :** elle tranche un point ouvert sans contredire le texte d'une règle adoptée.
- **Modification d'une règle adoptée :** elle change la portée ou le texte d'une décision adoptée.
- **Sans objet :** classement d'une question devenue sans objet, conséquence technique d'une autre décision.

**Compte.** Les décisions explicites sont **dix-huit** : 1P-Q0, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2, 1P-C-3, 1P-Q2, 1P-Q3, 1P-Q4, 1P-Q5, 1P-Q6 a, 1P-Q6 b, 1P-Q6 c, 1P-Q7, 1P-Q8, 1P-Q9, 1P-Q10, 1P-Q11 et 1P-Q12. **1P-Q4-bis** forme une dix-neuvième entrée, classée sans objet comme conséquence technique de 1P-Q4 : c'est le mandat qui le dit.

---

## 1. Tableau récapitulatif

| N° | Décision | Option | Question et fiche du LOT-1O | Nature | Tranche concernée |
|---|---|---|---|---|---|
| 1 | 1P-Q0 | A | Q0 (1O L890–L897) ; G-A (§1.6, 1O L198–L211) | nouvelle décision (gouvernance) | toutes |
| 2 | 1P-C-1 | A | Q1 (a) (1O L900) ; C-1 (§1.5, 1O L190) | confirmation | toutes |
| 3 | 1P-C-2 b1 | B | Q1 (b1) (1O L901) ; C-2 (i) et (iii) (§1.5, 1O L191) | **modification d'une règle adoptée** (R1, à l'exécution) ; confirmation (à la planification) | I3 |
| 4 | 1P-C-2 b2 | A | Q1 (b2) (1O L902–L905) ; C-2 (ii) (1O L191) | nouvelle décision | I3 |
| 5 | 1P-C-3 | A | Q1 (c) (1O L906) ; C-3 (1O L192) | confirmation | I2, I3 |
| 6 | 1P-Q2 | A | Q2 (1O L908–L910) ; AF-07 (§2.7, 1O L443–L464) | confirmation | I1 |
| 7 | 1P-Q3 | A | Q3 (1O L912–L917) ; AF-08 (§2.8, 1O L466–L503) | confirmation (unités debout) ; nouvelle décision (autres postures) | I1 |
| 8 | 1P-Q4 | B | Q4 (1O L919–L928) ; AF-09 (§2.9, 1O L505–L594) | nouvelle décision ; **modification d'une décision adoptée** (D5) | I1 à I3 |
| 9 | 1P-Q4-bis | — | Q4-bis (1O L929) | sans objet (conséquence technique de 1P-Q4) | I1 à I3 |
| 10 | 1P-Q5 | B | Q5 (1O L931–L936) ; AF-10 (§2.10, 1O L596–L615) | nouvelle décision | I1 |
| 11 | 1P-Q6 a | A | Q6 (a) (1O L939) ; AF-05 (a) (§2.5, 1O L374–L417) | nouvelle décision | I1, I2, I3 |
| 12 | 1P-Q6 b | A | Q6 (b) (1O L940) ; AF-05 (b) | nouvelle décision (précise L881) | I1 |
| 13 | 1P-Q6 c | A | Q6 (c) (1O L941) ; AF-05 (c) | nouvelle décision | I1 |
| 14 | 1P-Q7 | A | Q7 (1O L944–L949) ; AF-01 (§2.1, 1O L219–L264) | nouvelle décision | I3 |
| 15 | 1P-Q8 | C | Q8 (1O L951–L957) ; AF-02 (§2.2, 1O L266–L303) | nouvelle décision | I3 |
| 16 | 1P-Q9 | A | Q9 (1O L959–L962) ; AF-03 (§2.3, 1O L305–L335) | nouvelle décision (seule lecture compatible avec R1 et R4) | I3 |
| 17 | 1P-Q10 | A | Q10 (1O L964–L969) ; AF-04 (§2.4, 1O L337–L372) | nouvelle décision ; confirmation de R5 et de L978 pour ses deux dernières phrases | I3 |
| 18 | 1P-Q11 | B | Q11 (1O L971–L976) ; AF-11 (§2.11, 1O L617–L646) | **modification d'une règle adoptée** (extension de PA-α) | I3 |
| 19 | 1P-Q12 | A | Q12 (1O L978–L980) ; AF-06 (§2.6, 1O L419–L441) | **modification d'un contrat technique proposé**, non d'une règle adoptée | I1 à I3 |

Répartition : quatre confirmations au moins partielles (1P-C-1, 1P-C-3, 1P-Q2, 1P-Q3 pour les unités debout) ; treize décisions nouvelles au moins partielles ; trois modifications de décisions adoptées (R1 par 1P-C-2 b1, D5 par 1P-Q4, PA-α par 1P-Q11) ; une modification d'un contrat proposé (CT-08 par 1P-Q12) ; une entrée sans objet (1P-Q4-bis).

---

## 2. Fiches des décisions

### 2.1 1P-Q0 — Mode d'adoption — Option A

**Texte exact du propriétaire.**
> Q0 — Option A
> Créer une seule nouvelle fiche MEC restreinte couvrant les tranches I1 à I3, avec un mandat distinct pour chaque tranche.
> Vérifier la disponibilité de l'identifiant MEC avant de l'attribuer.
> Ne pas adopter globalement MEC-0005.

**Option du LOT-1O.** 1O L894 : « A : **une seule fiche restreinte** « acceptée » pour I1 à I3, sous un nouvel identifiant, avec un mandat par tranche ; elle suppose que Q1 à Q9 soient tranchées, et Q10 si Q7 = B ». Préalable G-A, 1O L200–L204. Recommandation du LOT-1O : A.

**Nature : nouvelle décision (gouvernance).** Le contrôle de traçabilité (`check-simulation-trace.sh` L51–L59) impose un nouvel identifiant tant que MEC-0005 reste `reportée`. La condition de l'option A (Q1 à Q9, et Q10 si Q7 = B) est satisfaite : le propriétaire a tranché Q1 à Q12.

**Suite.** Identifiant `MEC-0006`, vérifié libre (livrable 3, §1). Fiche : livrable 3, §3.3.

### 2.2 1P-C-1 — Précision numérique — Option A

**Texte exact.**
> Q1 C-1 — Option A
> Conserver l'arithmétique exacte et la tolérance numérique nulle.

**Option du LOT-1O.** 1O L900 : « (a) **C-1 :** reconduisez-vous pour MEC-0005 l'arithmétique exacte et la tolérance nulle (AN-1) ? Options : oui ; non, et alors une tolérance chiffrée est à proposer. » Option A = oui. Confirmation C-1, 1O L190.

**Nature : confirmation.** Elle reconduit pour le premier incrément la prise d'acte AN-1 du LOT-1M (`docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` L33) et donne leur valeur aux points que L907 et L938 laissaient « à spécifier » : tolérance nulle, arithmétique exacte.

**Conséquence.** Les calculs hors de ℚ(√2) (classe 5) sont exclus du premier incrément (1O L190).

### 2.3 1P-C-2 b1 — Ordre refusé faute de TU — Option B

**Texte exact.**
> Q1 C-2 b1 — Option B
> Un ordre de déplacement refusé faute de TU ne révèle aucun ennemi caché.
> Vérifier la compatibilité avec les règles précédemment adoptées. Si une modification normative est nécessaire, identifier précisément la disposition concernée et consigner ce changement.
> Ne pas étendre implicitement cette décision à d'autres causes de refus.

**Option du LOT-1O.** 1O L901 : « (b1) **C-2 (i) et (iii)**, confirmation [DOC] : confirmez-vous qu'un manque de TU ou d'énergie n'empêche jamais de révéler un bloqueur réel, et que l'ordre interne du code de MEC-0003 ne fixe pas cette règle pour MEC-0005 ? Options : oui ; non. » Option B = **non** : la confirmation proposée n'est pas donnée. Le propriétaire décide à sa place, pour les seules TU, qu'aucune unité cachée n'est révélée. Recommandation du LOT-1O : oui (non suivie).

**Nature : modification d'une règle adoptée, à l'exécution ; confirmation, à la planification.**
- À l'exécution, la lecture littérale de R1 (PA-1/01 L9), de sa reprise dans le registre en L978 (« un **vrai bloqueur** est révélé même sans contact »), de la clause de révélation de L905 et de l'ordre des contrôles (L561–L564) révélerait le bloqueur caché d'un pas impayable en TU. 1P-C-2 b1 restreint R1, la phrase de L978 et L905 pour ce cas, sans les réécrire. L'ordre des contrôles et les motifs de refus de MEC-0003 sont inchangés.
- À la planification, un ordre vers une destination hors zone est refusé sans aucun pas : il ne révélait déjà rien.
- Énergie : la décision ne porte que sur les TU et n'est pas étendue. Quand l'énergie manque, les TU suffisant, les règles adoptées s'appliquent telles quelles (R1, L905, L978) : le vrai bloqueur est révélé. Ce cas ne survient qu'en essai B-4 (g), sans effet sur I1 ni I2 ; le propriétaire peut, s'il le souhaite, aligner l'énergie sur les TU au mandat de I3 (question facultative QF-1).
- La clause (iii) de C-2, formellement couverte par la lettre « Option B », est réglée en substance par 1P-C-2 b1, b2 et 1P-Q8, qui définissent la révélation par les portions physiques, indépendamment de l'ordre interne du code.

**Analyse complète :** livrable 2, §2.3 et §3.1.

### 2.4 1P-C-2 b2 — Occupant au-delà de la première portion bloquée — Option A

**Texte exact.**
> Q1 C-2 b2 — Option A
> Un occupant situé au-delà de la première portion physiquement bloquée d'un déplacement ne doit pas être révélé.

**Option du LOT-1O.** 1O L903 : « A, « portion non franchie » : non, elles ne sont pas réellement constatées » (question 1O L902 : « quand une portion du pas est bloquée par la carte, les unités cachées des portions suivantes sont-elles révélées ? »). Recommandation du LOT-1O : A.

**Nature : nouvelle décision.** Elle choisit entre deux lectures de R1 et d'A9 dont aucune n'était ratifiée (1O L186). Elle précise R1 ; A9 reste une règle sur la modification de l'état, non sur la révélation. La décision du propriétaire est formulée de façon générale (« première portion physiquement bloquée », par la carte ou par une unité), ce qui couvre la question posée et l'articule avec 1P-Q8.

### 2.5 1P-C-3 — Ordre refusé pour la posture — Option A

**Texte exact.**
> Q1 C-3 — Option A
> Un ordre de marche refusé en raison de la posture ne provoque aucune révélation.

**Option du LOT-1O.** 1O L906 : « (c) **C-3 :** confirmez-vous qu'un ordre refusé parce que l'unité n'est pas debout (B-8) ne tente aucun pas et ne révèle rien ? Options : oui ; non. » Option A = oui. Confirmation C-3, 1O L192. Recommandation : oui.

**Nature : confirmation** de B-8 (LOT-1K/11 L17) et de la portée de R1 ; l'inférence PA1-45 (PA-1/02 L42) devient une conséquence confirmée. L'addendum, point 1, précise que 1P-C-3 n'interdit pas les changements de posture.

### 2.6 1P-Q2 — Centrage — Option A

**Texte exact.**
> Q2 — Option A
> Toutes les unités, y compris les corps morts ou inconscients, sont centrées sur une case lorsqu'elles sont au repos.
> Le centrage n'interdit pas à une emprise de dépasser les limites de sa case.

**Option du LOT-1O.** 1O L456 : « **A — Confirmer.** Toute unité, quels que soient son état et sa posture, occupe une case et y est centrée (A1). Une position hors du centre est refusée à la création, ou simplement non représentable. » Question 1O L908. Recommandation : A.

**Nature : confirmation** d'A1 (L511), étendue par A-3 à toute unité de l'état initial, et de Q1.2 (L166) pour la seconde phrase. Le LOT-1O la classait [DOC] (1O L445).

### 2.7 1P-Q3 — Orientations — Option A

**Texte exact.**
> Q3 — Option A
> Les huit orientations sont autorisées pour toutes les postures, indépendamment de l'état de conscience.

**Option du LOT-1O.** 1O L914 : « A : huit directions pour toutes les postures, avec la convention A8 » ; fiche 1O L487 : « Un couché « orienté selon le corps » reçoit l'une des huit directions. » Recommandation : A.

**Nature : confirmation pour les unités debout** (huit directions de fait, MEC-0003 L475) ; **nouvelle décision pour les postures non debout**, qui précise Q1.6 (« orienté selon le corps », L171) et Q4.17 (« Ouvert : … orientations admises », L236). Classement du LOT-1O : [GP] et [DOC] (1O L468).

### 2.8 1P-Q4 — Voie technique des collisions — Option B

**Texte exact.**
> Q4 — Option B
> Intégrer progressivement le noyau géométrique exact dans la simulation.
> Lever la restriction D5 dans le seul périmètre de la future intégration autorisée par des mandats spécifiques.
> Ne pas introduire la restriction temporaire des dimensions proposée par la voie A.
> Conserver Q1.2 et QO-11.
> Aucune modification de code n'est autorisée par le présent mandat.

**Option du LOT-1O.** 1O L926 : « B : **voie B**, lever D5 dès maintenant pour intégrer le noyau, avec une fiche propre » ; fiche 1O L531. Recommandation du LOT-1O : A, puis B en I4 (non suivie).

**Nature : nouvelle décision** (voie technique et périmètre) et **modification d'une décision adoptée** : D5 (`LOT-1M-CLOTURE.md` L26 : « Aucune intégration du noyau dans le moteur autorisée à ce stade ») est levée pour les seules intégrations nommées par un mandat de tranche. Q1.2, QO-11 et la parité A-3 sont confirmées en entier.

**Conséquence.** La tranche I4 du LOT-1O disparaît ; son contenu est réparti dans I1 à I3 (livrable 4). Dès I1, la validation initiale intègre la relation statique exacte (classe 1).

### 2.9 1P-Q4-bis — Oracle de test — sans objet

**Texte exact.**
> Q4-bis
> Classer la question comme sans objet dans sa formulation initiale, compte tenu du choix Q4-B.
> Ce classement est une conséquence technique proposée, non un nouvel arbitrage fonctionnel explicite.
> Conserver les oracles indépendants pour tester le noyau et ses futures intégrations.

**Option du LOT-1O.** 1O L929 : « acceptez-vous que le noyau serve d'**oracle dans les seuls tests** de I1 à I3, sans aucun appel depuis le moteur ? »

**Nature : sans objet**, conséquence technique de 1P-Q4, comme le mandat le dit. Les oracles O1 à O7 (`tests/Bastion.Simulation.Tests/Movement/Geometry/ExactOracles.cs`) restent l'outil de test des intégrations.

### 2.10 1P-Q5 — Libellé du motif B-3 — Option B

**Texte exact.**
> Q5 — Option B
> Afficher le message suivant :
> « Bataille suspendue : aucune unité jouable. »
> Cette décision porte uniquement sur le libellé et ne définit aucune nouvelle condition de victoire ou de défaite.

**Option du LOT-1O.** 1O L934 : « B : `joueur sans unité apte, contrôleurs inactifs` ». Recommandation : B.

**Nature : nouvelle décision**, à deux éléments qui se cumulent, sur le modèle d'A-10.3 (motif `aucun camp apte`) :
- l'**option B** fixe le **nom technique** du motif B-3, `joueur sans unité apte, contrôleurs inactifs`, que L894 et L949 laissaient « à définir » (LOT-1K/02 L85) ;
- le **message cité** est le **texte affiché** : « Bataille suspendue : aucune unité jouable. »

Ce n'est pas un conflit : c'est une lecture compatible (livrable 2, T-3). L'identifiant de code reste libre.

### 2.11 1P-Q6 a — Durée des connaissances déclarées — Option A

**Texte exact.**
> Q6 a — Option A
> Conserver les connaissances initiales déclarées par le scénario tant que la situation de l'unité concernée reste inchangée.
> Les autres unités du camp utilisent cette connaissance dans leurs calculs autorisés.

**Option du LOT-1O.** 1O L397 : « **A — Connaissance déclarée durable.** S12 et PA-1b ne visent que les unités **révélées** par une rencontre ou une obstruction ; une unité déclarée connue par le scénario n'en fait pas partie. Elle reste connue tant que rien ne change physiquement pour elle ». Question 1O L939. Recommandation : A.

**Nature : nouvelle décision**, qui précise la portée de S12 et d'A-10.4 sans modifier PA-1b (1O L397).

**Lecture retenue.** « L'unité concernée » est l'unité déclarée, conformément à l'option A ; la connaissance appartient au camp, et « les autres unités du camp » sont les unités du Joueur qui l'utilisent pour planifier. La lecture d'une connaissance attachée à une unité observatrice correspondrait à l'option B, non retenue.

### 2.12 1P-Q6 b — Déclaration totale — Option A

**Texte exact.**
> Q6 b — Option A
> Autoriser un scénario à déclarer tout ou partie des ennemis connus dès son initialisation.

**Option du LOT-1O.** 1O L940 : « (b) Peut-on déclarer connues toutes les unités, si c'est explicite, unité par unité ? **Recommandation : oui.** » ; fiche 1O L388–L389. Option A = oui.

**Nature : nouvelle décision**, qui lève l'ambiguïté de L881 (« sans simuler une omniscience ») : l'interdit vise une connaissance déduite par le moteur de l'état réel, non une déclaration explicite, même totale.

### 2.13 1P-Q6 c — Scène Godot — Option A

**Texte exact.**
> Q6 c — Option A
> Considérer la scène Godot du prototype comme un scénario de test au sens d'A-10.4.

**Option du LOT-1O.** 1O L941 : « (c) La scène 5 est-elle un « scénario de test » au sens d'A-10.4 ? **Recommandation : oui.** » Option A = oui.

**Nature : nouvelle décision** (qualification de la scène, qui permet ses déclarations).

### 2.14 1P-Q7 — Corps caché — Option A

**Texte exact.**
> Q7 — Option A
> Un corps caché est révélé lorsqu'un soldat le rencontre.
> Il reste visible pendant le chevauchement, puis redevient caché lorsque cette relation cesse, en l'absence d'une autre source de visibilité.
> Ne pas introduire de mémorisation persistante des corps découverts.

**Option du LOT-1O.** 1O L946 : « A : oui, toute intersection compte, et rester dessus le garde visible ; la restitution est rattachée à la portion du pas où le corps est touché » ; fiche 1O L242 (lecture α). Recommandation : A.

**Nature : nouvelle décision**, qui précise PA-1a, R5, PA-α et R2 pour un volume traversable. ARB-B est inchangée. La relecture du LOT-1O (O-6) demande de lire « la première portion où il est touché » : repris dans MEC-0006, M6-C13.

### 2.15 1P-Q8 — Plusieurs bloqueurs — Option C

**Texte exact.**
> Q8 — Option C
> Révéler tous les bloqueurs de la première portion physiquement bloquée.
> Ne révéler aucun bloqueur situé exclusivement dans les portions ultérieures.
> Ne pas imposer un classement chronologique des bloqueurs au sein d'une même portion.

**Option du LOT-1O.** 1O L955 : « C : tous ceux de la première portion bloquée » ; fiche 1O L288. Recommandation : C, cohérente avec 1P-C-2 b2 = A (1O L956–L957).

**Nature : nouvelle décision**, qui précise R1 pour plusieurs bloqueurs (PA-1/02 L45 : « ne pas annoncer la politique comme arbitrée »). Elle n'exige aucun calcul de classe 5.

### 2.16 1P-Q9 — Fin de l'obstruction — Option A

**Texte exact.**
> Q9 — Option A
> Un ennemi révélé par blocage reste visible jusqu'au premier pas accepté du soldat à l'origine de cette révélation, sauf si une autre source de visibilité le maintient visible.
> Les changements de sélection, de phase et de tour n'interrompent pas cette révélation.

**Option du LOT-1O.** 1O L959–L960 : « confirmez-vous qu'un ennemi révélé par blocage reste visible tant que le soldat qui l'a heurté ne bouge pas, et disparaît à son prochain pas accepté ? Options : A, oui ; les deux autres lectures contredisent R1 ou R4. » Recommandation : A.

**Nature : nouvelle décision**, seule lecture compatible avec R1 (« tant qu'elle subsiste ») et R4 (1O L307). Le texte du propriétaire ajoute la composition des sources (« sauf si une autre source… ») et l'indifférence à la sélection, à la phase et au tour (cohérente avec PA1-44).

### 2.17 1P-Q10 — Contact d'un instant — Option A

**Texte exact.**
> Q10 — Option A
> Tout nouveau contact physique pendant un déplacement accepté constitue une rencontre, même s'il n'existe qu'à un instant unique.
> Le contact peut intervenir en rotation, en translation ou à l'arrivée.
> Un contact au seul instant initial ne déclenche pas de révélation.
> Ne pas assimiler les contacts hypothétiques d'un pas refusé à des rencontres effectives.

**Option du LOT-1O.** 1O L966 : « A : oui, y compris à l'arrivée » ; fiche 1O L359 : « Tout contact effectif survenu à un instant quelconque du pas exécuté, **sauf le seul état initial**, est une rencontre, qu'il soit isolé ou à l'arrivée. » Recommandation : A.

**Nature : nouvelle décision**, qui précise PA-1a, R3 et R5 ; ses deux dernières phrases **confirment** R5 (PA-1/01 L11) et L978.

### 2.18 1P-Q11 — Seconde unité au contact — Option B

**Texte exact.**
> Q11 — Option B
> Une unité ennemie déjà révélée reste visible tant qu'au moins une unité du joueur maintient un contact physique avec elle.
> Consigner explicitement cette extension de PA-α.
> Distinguer le déclenchement d'une révélation de son maintien.

**Option du LOT-1O.** 1O L974 : « B : oui, extension de PA-α » ; fiche 1O L634 : « tout contact physique entre une unité du Joueur et une unité **déjà révélée** maintient l'observation. Ce n'est pas une révélation nouvelle, mais c'est une **extension** de PA-α. » Recommandation : B.

**Nature : modification d'une règle adoptée** : extension de PA-α, dont la formulation du propriétaire (PA-1/01 L14) et le registre (L974 : « avec l'unité du Joueur concernée ») limitaient le maintien à l'unité concernée, la réserve de L978 laissant le cas « non tranché ». Consignation : livrable 2, §2.18.

### 2.19 1P-Q12 — CT-08, ligne 88 — Option A

**Texte exact.**
> Q12 — Option A
> Reformuler CT-08 L88 pour couvrir les contacts géométriquement constructibles.
> Documenter les configurations impossibles et leurs conditions d'exclusion.
> Respecter les domaines de validité du lemme de réseau, de C3 et des démonstrations consolidées.
> Ne modifier aucune règle de placement, d'orientation ou de collision à l'occasion de cette correction.

**Option du LOT-1O.** 1O L432 : « **A — Reformuler** : « contacts bord/bord et coin/bord : au repos et en translation sans chevauchement, entre emprises alignées N, E, S ou W ; pour une emprise au cap diagonal, comme contact pur d'une translation refusée (R-1) ; en rotation, à un angle intermédiaire (D-8 a) ; vérifier l'impossibilité dans les autres cas (lemme L, C3) ». La phrase sur le disque circonscrit est conservée. » Recommandation : A.

**Nature : modification d'un contrat technique proposé**, CT-08 n'étant pas accepté (LOT-1L/02 L6 ; L966). Ce n'est pas une règle adoptée. Le texte reformulé, qui ajoute les conditions de validité demandées, figure au bloc 7 de MEC-0006 ; `LOT-1L/02` n'est pas modifié.

---

## 3. Écarts entre décisions et options

| Décision | Écart | Traitement |
|---|---|---|
| 1P-C-2 b1 | l'option B répondait « non » à une confirmation (TU **ou** énergie) ; la décision ne porte que sur les TU | aucune extension à l'énergie : R1 s'y applique (révélation) ; question facultative QF-1 au mandat I3 |
| 1P-C-2 b2 | la question visait le blocage par la carte ; la décision est générale | elle couvre la question et s'accorde avec 1P-Q8 |
| 1P-Q5 | l'option B fixe un nom technique ; le texte cité est un message affiché | lecture compatible : les deux sont consignés (nom technique du motif B-3 et texte affiché) |
| 1P-Q6 a | « unité concernée », « autres unités du camp » | lecture conforme à l'option A (§2.11) |
| 1P-Q9, 1P-Q11 | ajouts du propriétaire (composition, sélection, phase, tour ; distinction déclenchement et maintien) | consignés tels quels dans MEC-0006 |
| plusieurs | vocabulaire « ennemi » | unité non-Joueur cachée, Hostile ou Neutre, corps compris (livrable 2, T-4) |

Aucun écart n'est une incompatibilité qui arrête la consolidation.
