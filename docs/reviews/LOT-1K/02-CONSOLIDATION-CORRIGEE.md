# Bastion — LOT-1K v0.8 — Consolidation corrigée

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**Statut :** préparation hors dépôt, aucune validation globale de MEC-0005. La présente version remplace les conclusions devenues obsolètes du rapport initial du 27 novembre, qui reste conservé dans l'annexe historique.

## 1. Périmètre effectivement arbitré

- **Trois camps, trois phases :** Joueur → Hostile → Neutre, un tour par cycle complet, activation = sélection libre, fin Joueur explicite si unité apte, passage automatique sinon (QO-01 à QO-06, QO-09, A-10.3).
- **Quatre états :** consciente apte, consciente inapte, inconsciente, morte ; aptitude indépendante des TU/énergie. Les conscients bloquent et récupèrent en début de phase même inaptes ; inconscients/morts ne récupèrent pas (QO-07/08, A-2, A-10.1).
- **Récupération :** par unité, plafonnée MEC-0004, avec séquence initiale et répétée explicitement définie en A-9/A-10.2 ; jamais à la création de la bataille, jamais pour les autres camps par effet d'entrée dans la phase courante.
- **Marche :** MEC-0003 A1–A3, A5–A9 applicables, sans reprendre globalement A4 ; premier incrément au sol plat sur un niveau, trois catégories de terrain (**terrain et obstacles fixes entièrement connus**, B-7), murs pleins et obstacles fixes, marche active debout. Le comportement solo équivalent doit rester identique (A-3/A-4).
- **Volume et occupation :** type/posture configurables ; volume balayé sur orthogonales, diagonales en L et rotations préparatoires ; conscients bloquants, contacts permis, ARB-B pour corps morts/inconscients, G2 non abrogé (A-5/A-10.5).
- **Diagonales :** priorité N,E,S,W selon les connaissances ; si passage initial retenu puis réellement bloqué par un inconnu, interruption sans repli automatique ni coût pour le pas non commencé (A-6, Q4.21).
- **Connaissances :** B-2 option C distingue observations/mémoires propres aux unités, vue du joueur/contrôleur limitée aux connaissances légitimement accessibles au camp, et état physique réel. La vue du camp ne se recopie pas automatiquement dans la mémoire des unités. S9/S11/G4 restent applicables dans cette portée ; l’algorithme de partage, d’observation et de mémoire reste ouvert. Les vues de test déclarées ne valent pas spécification de la visibilité.
- **États initiaux :** validation stricte et atomique avant création, aucun correctif silencieux (A-10.6) ; démarrage tour 1 Joueur (A-9). Zéro unité apte dans les trois camps : validité de l'état, traversée du cycle courant puis suspension `aucun camp apte` sans résultat de bataille (A-10.3). Joueur sans unité apte mais au moins un autre camp apte et contrôleurs provisoirement inactifs : suspension distincte après cycle (B-3). Dans les deux cas, tour non incrémenté avant un éventuel retour effectif au Joueur (B-6).
- **Fonctionnement non joueur :** Hostile et Neutre sans action, contrôleur distinct et reproductible (QO-12/13) ; relations fixes par scénario, pas déterminées par les noms des camps (QO-14).
- **Compatibilité :** MEC-0003, MEC-0004, `TurnState`, scénario 4 inchangés (QO-15). MEC-0001/MEC-0002 restent reportées ; seuls renvois expressément applicables utilisés.

## 2. Transposition des propositions LOT-1J

| LOT-1J | Décision actuelle | Correction apportée |
|---|---|---|
| P-01 | QO-01/14 ; A-1 | Ordre fixe de phases, relations indépendantes et configurables. La validation de Q1-B ancienne reste non prouvée. |
| P-02 | QO-02 ; A-9/A-10.3 | Tour initial 1 confirmé ; compteur au retour Joueur, suspension après cycle sans nouvelle phase. |
| P-03 | QO-04/08/10 ; A-9/A-10.1/A-10.2 | Quand et qui récupère et dans quel ordre est désormais défini ; seule la détermination des valeurs par défaut reste ouverte. |
| P-04 | QO-03/05 ; A-2 | Sélection libre des aptes sans réinitialisation ; 0 ressource n'est pas inapte. |
| P-05 | QO-05/08 ; A-2 | Aucune action tactique active à inapte/inconscient/mort ni unité adverse. |
| P-06 | QO-06/09 | Fin Joueur explicite sauf absence complète d'aptes. |
| P-07 | QO-09 ; A-10.2/A-10.3 ; B-3/B-6 | Phases vides comptées ; suspension après cycle si trois camps sans aptes, ou Joueur sans aptes et autres contrôleurs provisoires inactifs ; motifs distincts et tour conservé. |
| P-08 | QO-12/13 | Contrôleurs non joueurs sans action, provisoires, à données filtrées. |
| P-09 | QO-07/11/16/17 ; A-5/A-6/A-10.4/A-10.5 | Volumes physiques, connaissances limitées, occupants cachés et interruption réellement inclus ; pas uniquement occupation des cases. |
| P-10 | QO-15 ; A-3 | Conserver parité exacte du comportement solo MEC-0003 ; ne pas modifier MEC-0004/scénario 4. |
| P-11 | QO-13/15 ; A-10.6 | État réel séparé des vues de camp ; structure API, immutabilité et source de vérité UI non validées comme règles de gameplay. |

## 3. Distinction entre arbitrages clos et spécifications ouvertes

| Ancienne rubrique du rapport v0.1 | Statut actuel |
|---|---|
| B-01 ordre début de phase | **Clos sur le principe** : A-10.2 ; transitions futures exclues du premier incrément |
| B-02 trois camps sans apte | **Clos pour le premier incrément** : A-10.3 + B-3 définissent les deux motifs de suspension ; B-6 conserve le numéro de cycle achevé. Reprise ouverte. |
| B-03 récupération / aptitude | **Clos sur le principe** : A-2 + A-10.1 ; valeurs par défaut et incapacités futures ouvertes |
| B-04 connaissances | **Principe clos par B-2 option C** : vue de camp sur données autorisées, sans transfert automatique dans toutes les mémoires ; visibilité/communication/mémoire détaillées ouvertes. |
| B-05 géométrie | **Clos sur les lois physiques** : A-3/A-5/A-6/A-10.5 ; tolérances chiffrées, prédicats de calcul et événements en cours de pas ouverts |
| B-06 validation initiale | **Clos sur le principe** : A-10.6, refus d’import d’une cohabitation consciente issue de G2 au premier incrément (B-5) ; schéma/erreurs à formaliser. |
| S-01 fin de bataille | **Ouvert** : suspension n'est pas issue de bataille |
| S-02 états/réveil | **Reporté** : A-7, règle G2 non modifiée |
| S-03 relations et ciblage | **Partiel** : QO-14 valide relations stables, effets de combat reportés |
| S-04 déterminisme | **Principe validé** : QO-13 ; protocole technique à concevoir |
| S-05 sélection et API | **Partiel** : règles tactiques validées ; position UI/simulation à choisir techniquement |
| S-06 calculs physiques | **Partiel** : A-10.5 ; tolérance chiffrée/arrondi/prédicats non fixés |
| S-07 preuve QO 01–07 | **Ratification A-1 acquise**, sans verbatim historique reconstitué |

## 4. Contrôles de compatibilité à exiger en revue indépendante

1. MEC-0003 A2 : pas diagonal en L, facturé une fois, contrôle du volume réel balayé et de la rotation. MEC-0003 A3 : priorité N/E/S/W ; A-6 ne crée pas de contournement implicite.
2. MEC-0003 A7 : priorité sens horaire au demi-tour, puis essai antihoraire si nécessaire ; un obstacle/unité doit être traité par la géométrie réelle, sans remplacer par disque circonscrit.
3. MEC-0003 A9 : aucun changement d'état pour un pas refusé ; pas antérieurs conservés. Ne pas confondre préflight d'un pas non engagé et événements physiques pendant un pas engagé.
4. MEC-0004 : `EndTurn` et `TurnState` conservent leur contrat mono-unité ; MEC-0005 applique seulement les formules de récupération au moment QO-04.
5. S10/ARB-B/G2 : conscience et corps inertes distingués ; réveil G2 non exécuté dans le premier incrément sans supprimer la règle existante.
6. G4, S8–S12 et A-10.4 : absence de connaissance omnisciente ; le niveau de mutualisation intra-camp est **résolu en principe par B-2**. L’exécuteur physique peut connaître le monde réel, pas la prévision.
7. Gouvernance : fichier du registre hors périmètre, MEC-0005 globalement reportée, aucune habilitation à coder ni à publier.

## 5. Périmètre complémentaire ratifié B-1 à B-8

- **B-1 :** ratification comme nouvelle base des formulations QO/A figurant **dans le dossier v0.4**, sans fausse reconstitution historique. Le repérage dans `01-` et `06-` est un outil de traçabilité, non une restriction décidée par le propriétaire.
- **B-2 :** **lorsqu’une unité du Joueur rencontre un obstacle inconnu ou une unité cachée pendant sa marche, S9/S11 imposent une mise à jour de la vue du Joueur sans condition supplémentaire**. Le partage des autres observations est limité aux mécanismes autorisés ; les mémoires des autres unités ne sont pas synchronisées automatiquement. Les mécanismes de communication et de mémoire hors de ce cas restent ouverts.
- **B-3 / B-6 :** deux motifs de suspension distincts, phase Joueur non ouverte à nouveau, numéro de cycle achevé conservé ; si les trois camps sont inaptes, priorité au motif A-10.3.
- **B-4 :** réemploi circonscrit A4(d,e,g) de MEC-0003 ; ne pas confondre mutation de la carte statique et présence physique changeante des autres unités.
- **B-5 :** aucun import de cohabitation consciente initiale même historiquement issue de G2 dans le premier incrément ; G2 futur inchangé.
- **B-7 :** sol, murs et obstacles fixes connus ; occupants éventuellement inconnus.
- **B-8 :** une unité non debout peut rester apte mais ne peut exécuter de marche active pendant le premier incrément.

## 6. Réserves de la relecture v0.2 (29 novembre)

- **A-2 supplante la définition de travail de LOT-1J** qui liait implicitement aptitude et capacité immédiate d'agir ; 0 TU ou 0 énergie ne rend pas inapte (RV-12).
- **Compatibilité du début de bataille :** MEC-0005 applique QO-04 dès la phase Joueur initiale ; MEC-0004 conserve sa propre récupération à `EndTurn`. Un exemple transposé du scénario 4 peut donc disposer de 60 TU en début de MEC-0005 au lieu de 12 TU dans le contexte MEC-0004 avant `EndTurn` (RV-15). **C'est une différence de contrat, pas une modification de MEC-0004.**
- **MEC-0001 inchangée :** A-5 et A-6 ne valent que pour le premier incrément de MEC-0005 (RV-14).
- **Arbitrages de conception B-1 à B-8 désormais validés (29 novembre 2026).** Détails de visibilité/communications/mémoire, tolérances numériques, contrat de reprise, erreurs d’API, cas d’événement après engagement restent ouverts ; aucun mandat d’implémentation ni permission GitHub.

## 7. Précisions issues des revues v0.5 et v0.6 (RW-02, RW-10, RX-01)

- **S9/S11 sans condition supplémentaire :** lors du déplacement d’une unité du Joueur, la rencontre d’un obstacle auparavant inconnu **met à jour la connaissance du joueur** (S9) et la rencontre d’une unité cachée **la révèle au joueur** (S11). Cette mise à jour de la vue Joueur n’attend pas un partage radio, une autorisation secondaire ni une synchronisation de mémoire. B-2 option C interdit seulement d’en déduire une copie automatique dans les **mémoires des autres unités**.
- Les deux causes de suspension sont distinctes (A-10.3/B-3). **Le libellé technique du second motif n’a pas été choisi par le propriétaire.** La condition « au moins un autre camp possède une unité apte » est la distinction logique avec le cas prioritaire A-10.3, pas une nouvelle décision autonome.
- La relecture indépendante v0.6 atteste une confirmation directe des arbitrages B-1 à B-8 dans la session Claude Code (message du propriétaire à 11:23:38 UTC). Elle ne certifie pas le lien littéral de ce message à une archive précise : cette réserve de rattachement est décrite en D-1, sans remettre en cause les décisions de conception.

## 8. Compléments éditoriaux issus de la revue ciblée v0.7 (RY / RK)

- **RY-01 :** S9 et S11 imposent l’information au joueur lors de la rencontre pendant la marche de son unité, **sans fixer dans ce dossier un instant technique « immédiat »**. Q4.21 et les règles de pas non commencé restent applicables ; aucune chronologie nouvelle n'est introduite.
- **RY-02 :** la confirmation B du propriétaire du **29 novembre 2026 à 11:23:38 UTC**, rapportée comme reçue par le relecteur, est identifiée dans la ligne « Décision du propriétaire » de la fiche `03-`, sans prétendre prouver le rattachement exact au ZIP.
- **RK-11, RK-13, RK-15 :** métadonnées de fiche adaptées au format `### MEC-0005 — ...` ; `TJ-08` restreint les récupérations au camp propre ; `T1K-32` devient `C` ; `TJ-16` est non normatif.
- **RK-19 :** les sept groupes de recouvrements sont répertoriés dans la matrice ; la duplication éventuelle des tests exécutables doit être évaluée à l’étape d’implémentation, sans effacement des identifiants historiques.
- **RK-21 :** les TU « pendant le tour adverse » d’ES-09 sont situées dans les phases Hostile/Neutre du cycle MEC-0005, sans activer les esquives dans le premier incrément et sans changer la récupération propre au camp.

Le rapport ciblé sur v0.7 ne soulève **aucune anomalie bloquante** ; ses corrections rédactionnelles sont intégrées ici comme **travail du rédacteur**, non comme nouvelle validation indépendante de v0.8.
