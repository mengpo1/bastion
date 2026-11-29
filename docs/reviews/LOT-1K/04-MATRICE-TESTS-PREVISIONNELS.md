# Bastion — LOT-1K v0.8 — Matrice de tests prévisionnels

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**DOCUMENTAIRE SEULEMENT : aucun test exécutable écrit, aucun résultat de test revendiqué.** 58 cas repris de la matrice initiale + 31 cas T1K-59 à T1K-89 + 7 cas T1K-90 à T1K-96 + 3 cas T1K-97 à T1K-99 + 1 cas T1K-100 = **100** critères.

**Légende** : `V` = critère découlant d’une **décision déclarée / déjà inscrite** et non verdict d’exécution ; vérifier son niveau de preuve en `01-DECISIONS-PROVENANCE.md`, scénario exécutable à détailler ; `C` = principe validé, paramètres/contrat numérique ou technique encore incomplet ; `O` = comportement effectivement non arbitré ; `P` = proposition technique non décidée ; `X` = scénario expressément exclu du premier incrément (ne pas écrire de test d'implémentation pour ce scénario à ce stade). Ces statuts qualifient les critères, **jamais une exécution**.

| ID | Précondition / situation | Résultat attendu / limite | Fondement | Statut |
|---|---|---|---|---|
| TJ-01 | Alternance Joueur → Hostile → Neutre → Joueur | Ordre des phases et compteur cohérents ; tour 1 au lancement | QO-01/02; A-9 | V |
| TJ-02 | Plusieurs cycles complets | Incrément une fois par cycle et non à chaque phase | QO-02 | V |
| TJ-03 | Camp sans unité apte | Traitement de début de phase, puis passage automatique comptabilisé | QO-09; A-10.2 | V |
| TJ-04 | Hostile ou Neutre sans IA | Contrôleur sans action, mais récupération des unités conscientes éligibles avant passage | QO-12; A-10.1/10.2 | V |
| TJ-05 | Sélection d'une unité apte du Joueur | Sélection permise sans coût, sans restauration | QO-03/05 | V |
| TJ-06 | Sélection d'une unité adverse ou inapte | Aucun ordre tactique actif autorisé ; protocole de refus à spécifier | QO-05/08 | C |
| TJ-07 | Jouer A, puis B, puis A | Restes de TU/énergie de A conservés ; nouvelle action dans ses limites | QO-05 | V |
| TJ-08 | Récupération au début de la phase de **son camp** | Récupération des seules unités conscientes **de ce camp**, plafonnée, une fois à chaque entrée dans cette phase, y compris la première, sans récupération des unités des autres camps | A-9; A-10.1/10.2; MEC-0004 | V |
| TJ-09 | Début de phase d'un camp | Pas de récupération du seul fait de ce début pour les unités des autres camps | QO-04 | V |
| TJ-10 | Unité consciente inapte, inconsciente, morte | Consciente inapte : récupère ; inconsciente/morte : ne récupère pas | A-10.1 | V |
| TJ-11 | Destination occupée par conscient connu | Impossible comme destination ordinaire ; pas de chevauchement volontaire | S10/QO-07 | V |
| TJ-12 | Trajet traversant un conscient connu | Passage refusé ; un autre chemin n'est pris que s'il est valide selon G4 et les ressources | S10/G4/QO-07 | V |
| TJ-13 | Marche ordinaire sur mort ou inconscient | Traversable et atteignable ; MEC-0002 n'en déduit pas absence de masse | ARB-B/QO-07 | V |
| TJ-14 | Carte avec une seule unité | Équivalence du calcul de marche, chemins, coûts et exécution sur scénario mono-unité comparable | A-3; QO-15 | V |
| TJ-15 | Deux unités avec un état de marche égal | Identifiants distincts obligatoires même si position/orientation/ressources identiques ; occupation vérifiée séparément | QO-10/15; A-10.6 | C |
| TJ-16 | Transitions d'état de bataille | Immutabilité de l’état de bataille : **proposition technique non arbitrée**, à soumettre séparément ; QO-15 valide l’état distinct, non son modèle de mutation | Proposition technique ; QO-15 ne la valide pas | P |
| TJ-17 | Camp invalide, unités sans camp | Bataille invalide : refus atomique et explicite, sans état partiel | A-10.6 | V |
| TJ-18 | Deux répétitions mêmes état, entrées, graine | Décisions et résultats reproductibles | QO-13 | V |
| TJ-19 | Joueur avec unité apte, mais zéro TU | La phase ne s’achève pas sans commande explicite | QO-06; A-2 | V |
| TJ-20 | Régression existant .NET/Godot/harnais | Conserver les suites historiques ; exécution future, non réalisée ici | QO-15 | C |
| TJ-21 | Ressources restantes pendant **Hostile puis Neutre** dans le cycle Joueur → Hostile → Neutre | Soldes TU/énergie du Joueur conservés hors dépenses explicitement validées ; **aucune récupération** au début des phases des deux autres camps. Le « tour adverse » d’ES-09 se comprend dans ce cycle à trois phases, mais **l’esquive elle-même est exclue du premier incrément** | QO-01/02/04 ; A-10.2 ; ES-09 (renvoi seulement) | V |
| TJ-22 | État initial physiquement invalide | Refus des chevauchements conscients interdits ; contact autorisé ; import initial de cohabitation consciente issue de G2 refusé (B-5) | A-5; A-7; A-10.6; B-5 | V |
| TJ-23 | Ordre de déplacement hors camp actif | Non autorisé par le contrôle des camps ; erreur technique à spécifier | QO-05/13 | C |
| TJ-24 | Commande humaine de fin sur phase automatique | Pas d’ordre tactique actif à un contrôleur d’autre camp ; contrat d’erreur API à définir | QO-05/12/13 | C |
| TJ-25 | Marche rencontrant une unité cachée bloquante | Pas non commencé refusé sans débit, aucune reprise/replan ; actualisation de la connaissance autorisée | QO-16; A-6; A-10.4 | V |
| TJ-26 | Diagonale proche d'un conscient | Deux passages d’une diagonale vérifiés selon connaissance et priorité A3 ; contrôle physique réel, pas de repli après obstruction inconnue | A-3/5/6; MEC-0003 A2/A3 | C |
| TJ-27 | Identifiants d'unité dupliqués | Rejet d’identifiants dupliqués avant création, sans dédoublonnage silencieux | A-10.6 | V |
| TJ-28 | Joueur avec zéro unité apte | Phase passée automatiquement malgré QO-06 et comptée | QO-09 | V |
| T1K-29 | Tous les camps ont zéro unité apte | Phases du cycle terminées, état « aucun camp apte » et suspension sans nouvelle phase ni issue de mission | A-10.3 | V |
| T1K-30 | Une unité devient apte lors d’un début de phase à la suite d’une transition d’état | **Hors premier incrément** : aucune transition d’aptitude n’est exécutée ; le seul renouvellement de ressources ne modifie pas l’aptitude | A-2; A-10.2; A-7 | X |
| T1K-31 | Unités du même type avec profils de TU distincts | Récupérations et maxima calculés individuellement | QO-10 | V |
| T1K-32 | Profil de type initial puis paramètres individuels d’une unité | Ressources finales validées **par unité** (QO-10). La possibilité d’employer un profil est acquise ; **ordre de priorité et résolution des champs absents ou conflictuels entre profil et valeurs individuelles à spécifier** avant assertion exécutable | QO-10 ; A-10.6 | C |
| T1K-33 | Récupération supérieure au maximum de la même unité | Application de la borne `min(...)` par ressource, suivant MEC-0004 | QO-10/MEC-0004 | V |
| T1K-34 | Paramètres négatifs ou état > maximum | Paramètres/soldes hors bornes : refus initial atomique sans écrêtage automatique | A-10.6; MEC-0004 | V |
| T1K-35 | Conscient inapte sur trajet | Bloque comme un conscient apte | QO-08/S10 | V |
| T1K-36 | Tentative d'ordre actif à inconscient/mort | Aucun ordre tactique actif autorisé | QO-08 | V |
| T1K-37 | Réveil sur case occupée sans repositionnement possible | Transition de réveil G2/Q4.19 explicitement **exclue** du premier incrément ; aucun test exécutable du réveil initial | A-7; G2/Q4.19 | X |
| T1K-38 | Corps mort ou inconscient traversé pendant la marche ordinaire | Traversable lors de la marche et de ses rotations préparatoires ; **aucune assertion d’interaction physique MEC-0002** dans ce test | ARB-B; A-5 | V |
| T1K-39 | Occupant caché sur trajectoire prévisionnelle, terrain/murs connus | Les obstacles fixes sont entièrement connus ; l’occupant inconnu ne modifie pas la prévision tant qu’il n’est pas légitimement connu du camp | QO-16/G4; B-7 | V |
| T1K-40 | Unité cachée rencontrée pendant la marche du Joueur, révélée mais non bloquante | Révélation au Joueur selon S11 et mise à jour de sa vue ; la seule révélation ne stoppe pas le pas ; préciser contexte des éventuelles réactions (exclues du premier incrément) | S11; A-10.4/B-2; QO-16/Q4.20 | C |
| T1K-41 | Unité Joueur rencontre un occupant caché pendant sa marche | La rencontre révèle l’occupant **au Joueur sans condition de partage** (S11) ; aucune copie automatique dans la mémoire d’autres unités ; algorithme de perception/partage encore ouvert | S11; A-10.4; B-2; QO-16 | C |
| T1K-42 | Pas arrêté par occupant inconnu | Pas non commencé non débité, pas de nouvelle route automatique | QO-16/Q4.21 | V |
| T1K-43 | Connaissances distinctes Joueur/Hostile/Neutre | Un contrôleur ne reçoit que ses informations autorisées | QO-13 | V |
| T1K-44 | Contrôleur Hostile reçoit une position secrète d'un autre camp | La donnée secrète ne doit pas être accessible dans ses entrées autorisées | QO-13/G4 | V |
| T1K-45 | Deux simulations identiques sauf la graine | La reproduction des résultats avec des **graines différentes** n’est pas imposée ; aucun verdict positif ne peut être fixé par QO-13 pour ce cas | QO-13 | O |
| T1K-46 | Relations Hostile/Neutre différentes sur deux scénarios | La matrice est un paramètre du scénario, indépendante de l'ordre des phases | QO-14 | V |
| T1K-47 | Tentative de changement des relations en cours de bataille | Stabilité dans le premier incrément ; protocole de refus/non-mutabilité à spécifier | QO-14 | C |
| T1K-48 | Ciblage d'une unité identifiée neutre ou alliée | Comportement à confronter aux règles SA-03/04 ; relation/identification détaillées ouvertes | QO-14/MEC-0002 | O |
| T1K-49 | Unité large et unité étroite, même grille | Contrôle du volume rectangulaire orienté réel, différence de type/posture, tolérance numérique à préciser | A-5; A-10.5 | C |
| T1K-50 | Diagonale avec voisin conscient mais passage réellement libre | Pas non refusé par la seule présence du voisin | QO-17/S4/G1 | V |
| T1K-51 | Diagonale avec deux passages physiquement obstrués | Pas refusé même si admissible topologiquement | QO-17/ARB-A/G1 | V |
| T1K-52 | Diagonale et corps inconscient voisin | Le corps n'est pas obstacle de marche ordinaire, sous réserve des autres contraintes | ARB-B/G1 | V |
| T1K-53 | Unités de postures différentes | Volumes de types/postures présents contrôlés ; seule marche active debout dans le premier incrément | A-4/5/10.5 | C |
| T1K-54 | Fin de phase par joueur ayant au moins une unité apte | Seule la commande explicite termine sa phase, même si aucun ordre réalisable | QO-06; A-2 | V |
| T1K-55 | Contrôleur sans action et récupération appliquée | Récupération consciente dans phase sans action, avant passage automatique | A-10.1/10.2; QO-12 | V |
| T1K-56 | Etat de MEC-0004 dans scénario 4 inchangé | Comportement du scénario 4 et `TurnState` conservé | QO-15 | V |
| T1K-57 | MEC-0005 utilise début de phase pour récupérations | Ne modifie pas le déclenchement de fin de tour propre à MEC-0004 | QO-04/15 | V |
| T1K-58 | Surcharge au renouvellement | Surcharge/encombrement exclus du premier incrément ; renvoi aux règles existantes pour incréments futurs | A-4; ARB-D | X |
| T1K-59 | Unité à 0 TU/0 énergie, consciente apte | Reste apte ; sélection permise ; seules actions payables sont exécutables | A-2 | V |
| T1K-60 | Unité consciente inapte avec TU/énergie | Aucun ordre actif ; reste physiquement bloquante ; récupère à sa phase | A-2; A-5; A-10.1 | V |
| T1K-61 | Début de bataille : unité Joueur initialisée sous le plafond | Validation des soldes puis récupération dès première phase, sans bonus de création | A-9; A-10.6 | V |
| T1K-62 | Première phase Hostile, puis Neutre | Récupération au début de leur propre première phase, aucune restauration au lancement global | A-9; QO-04 | V |
| T1K-63 | Deux passages diagonaux connus praticables | Priorité MEC-0003 A3 N→E→S→W ; pas unique coût unique | A-3; A-6 | V |
| T1K-64 | Un passage diagonal connu bloqué, un connu libre | Emprunt du seul connu libre, sans repli d’exécution | A-6 | V |
| T1K-65 | Passage diagonal sélectionné bloqué par occupant inconnu | Pas non commencé refusé, ordre interrompu ; passage alternatif non essayé automatiquement | A-6 | V |
| T1K-66 | Pas refusé avant engagement après un ou plusieurs pas réussis | Position/orientation/soldes du pas refusé inchangés ; pas précédents conservés | MEC-0003 A9; A-6 | V |
| T1K-67 | Obstruction découverte pendant un pas déjà engagé | **Hors premier incrément** : événements après engagement non définis ; ne pas créer de test de coût ni de résultat imaginaire | A-6; MEC-0003 A4(e); B-4 | X |
| T1K-68 | Collision conscients au milieu du trajet orthogonal | Refus même si cases départ/arrivée libres ; volume réel balayé | A-5 | C |
| T1K-69 | Collision conscients pendant rotation préparatoire | Pas refusé avant débit ; orientation initiale conservée pour pas non commencé | A-5; MEC-0003 A9 | C |
| T1K-70 | Unités rectangulaires côte à côte en contact exact | Contact admis, aucune marge de gameplay appliquée | A-5; A-10.5 | C |
| T1K-71 | Très faible chevauchement physique intérieur | Interdit ; robustesse/tolérance à préciser sans donner marge de gameplay | A-10.5 | C |
| T1K-72 | Corps inconscient sur rotation préparatoire | Traversable durant la marche ordinaire, sous réserve des autres obstacles | A-5; ARB-B | V |
| T1K-73 | Unité inconsciente présente au lancement | Représentée ; inapte, traversable ; aucun réveil en premier incrément | A-7 | V |
| T1K-74 | Moteur tente de réveiller une inconsciente au premier incrément | Transition non prévue ; aucun test du repositionnement G2 comme fonction implémentée | A-7 | X |
| T1K-75 | Joueur sans unité apte, Hostile au moins une apte, contrôleurs Hostile/Neutre provisoirement sans action | Récupération puis phases comptées et passées ; suspension **distincte** après cycle, sans issue de mission ; cycle achevé non incrémenté | QO-09/12; A-10.1/10.2; B-3/B-6 | V |
| T1K-76 | Trois camps 0 aptes dès l’état initial | Initialisation admise ; phases restantes récupérées/passées ; suspension après cycle | A-10.3; A-10.6 | V |
| T1K-77 | Toutes les unités aptes deviennent inaptes par transition au cours d’un tour | **Hors premier incrément** : les transitions déclenchantes sont exclues ; le traitement de suspension A-10.3 est testable à partir d’un état initial sans apte | A-10.3; A-7 | X |
| T1K-78 | Suspendue dans état « aucun camp apte » | Aucune ouverture de nouvelle phase automatique, aucune victoire/défaite/nul ; conserver le numéro du cycle achevé | A-10.3; B-6 | V |
| T1K-79 | Deux observateurs Joueur ; un seul découvre Hostile | Observation individuelle permise ; la vue du camp n’agrège que les informations légitimement disponibles et ne les copie pas dans la mémoire de l’autre unité ; protocole de partage exact encore à préciser | A-10.4; B-2; S9/S11/G4 | C |
| T1K-80 | Découverte par Joueur, contrôleurs Hostile et Neutre | Aucune transmission automatique inter-camps | A-10.4 | V |
| T1K-81 | Connaissances initiales déclarées pour un observateur | Accès limité aux données autorisées ; provenance vérifiée dans les limites du modèle disponible | A-10.4; A-10.6 | C |
| T1K-82 | Identifiants dupliqués à l’initialisation | Refus atomique et explicite, sans renumérotation silencieuse | A-10.6 | V |
| T1K-83 | TU > MaxTu ou énergie négative à l’initialisation | Refus atomique, sans clamp silencieux | A-10.6 | V |
| T1K-84 | Deux unités conscientes initialement en chevauchement intérieur | Refus atomique, même en cas d’import invoquant une situation G2 antérieure ; simple contact admissible | A-5; A-10.6; B-5 | V |
| T1K-85 | Tentative de création avec camp inconnu ou unité sans camp | Refus atomique explicite ; aucun état partiellement créé | A-10.6 | V |
| T1K-86 | MEC-0005 avec deux unités supposées sans interaction physique ni informationnelle, terrain entièrement connu | **Complément distinct de TJ-14** : vérifier avec des données concrètes que les volumes, la sélection et l’occupation de la seconde unité n’altèrent pas le comportement de marche comparable de MEC-0003 ; assertions détaillées encore nécessaires | A-3; QO-15; B-4/B-7 | C |
| T1K-87 | MEC-0004 scénario 4 et TurnState | Aucune modification de contrat ou de comportement | QO-15 | V |
| T1K-88 | Passage diagonal avec voisin conscient sans collision de volumes | Pas autorisé si au moins un passage admissible, même si unité adjacente | QO-17; A-5 | V |
| T1K-89 | Test nécessitant tir, IA active, changement posture ou étage | Hors premier incrément ; ne pas attribuer de verdict exécutable MEC-0005 | A-4; A-7 | X |

| T1K-90 | Observation d’une unité, vue du camp et autre unité non observatrice | Seules les observations légitimement connues sont agrégées dans la vue du contrôleur ; aucun transfert automatique dans la mémoire de l’autre unité ; protocole exact à détailler | B-2; QO-13/16; A-10.4 | C |
| T1K-91 | Joueur conserve une unité consciente apte avec zéro TU et zéro énergie ; contrôleurs automatiques sans action | **Pas** de suspension B-3 : la phase Joueur attend sa commande explicite de fin, selon QO-06 ; épuisement ≠ inaptitude | B-3; A-2; QO-06 | V |
| T1K-92 | Configuration de règles permettant un pas à 0 TU | Configuration refusée dans le premier incrément ; aucune boucle de chemin gratuit | B-4; MEC-0003 A4(d) | V |
| T1K-93 | Pas sans événement physique survenant pendant son engagement | Contrôle/débit/translation atomiques et état inchangé en cas de refus du pas avant exécution | B-4; MEC-0003 A4(e)/A9 | V |
| T1K-94 | Obstacles fixes modifiés entre calcul de chemin et exécution | Mutation de carte admissible uniquement dans le banc de tests ; aucune permission implicite de modifier la carte en production ; occupant caché ≠ mutation de la carte | B-4; MEC-0003 A4(g); QO-16 | V |
| T1K-95 | Import d’un état initial avec deux unités conscientes se chevauchant en invoquant une cohabitation G2 antérieure | Refus atomique explicite au premier incrément ; pas de dispense par preuve historique de réveil | B-5; A-10.6; G2 | V |
| T1K-96 | Unité apte couchée ou agenouillée, ordre de marche active | Refus sans débit ni modification d’état ; aptitude et règles de phase conservées | B-8; A-4; A-2 | V |

| T1K-97 | Aucun camp ne possède d’unité apte et les contrôleurs non-joueurs sont sans action | Après traitement des phases, la suspension relève du **cas A-10.3** (« aucun camp apte »), et non du motif distinct B-3 | A-10.3; B-3; B-6 | V |
| T1K-98 | Suspension A-10.3 ou B-3 à la fin du cycle 1 | Le numéro affiché/d’état demeure **1** (cycle achevé) ; aucune phase Joueur du tour 2 n’est ouverte ni récupérée avant une éventuelle reprise | B-6; QO-02; A-10.2 | V |
| T1K-99 | Toutes les unités aptes du Joueur sont couchées ou agenouillées | Marche active refusée pour chacune sans débit ni changement d’état ; Joueur reste **apte** et conserve la commande explicite de fin de phase, sans suspension B-3 pour seul motif de posture | B-8; A-2; QO-06; B-3 | V |
| T1K-100 | Première initialisation : scénario A avec une case de terrain fixe ou un mur marqué inconnu pour le camp ; scénario B identique avec terrain et murs connus, mais occupant d’unité caché | **A hors du premier incrément B-7** : la configuration ne satisfait pas les préconditions initiales et doit être refusée par la validation A-10.6 (sans auto-révélation ni correction silencieuse) ; **B admissible en principe**, l’occupant caché ne devant pas influencer le calcul prévisionnel avant découverte. Le format concret de l’état de connaissance reste à préciser. | **Conséquence déduite de** B-7 et A-10.6 ; QO-16 ; G4 — pas un refus énoncé séparément dans B-7 | C |

## Points encore insuffisamment spécifiés pour des tests exécutables

- Contrôles de tolérance numérique et calculs aux frontières (`TJ-26`, `T1K-49/53/68–71`) : valeur/unité/méthode non arbitrées malgré principe A-10.5 validé.
- Connaissances initiales et révélation (`T1K-40/41`, `T1K-79`, `T1K-81`, `T1K-90`) : contrôle des permissions au niveau du test, sans algorithme de visibilité inventé.
- Événements pendant un pas **engagé** (`T1K-67`) : l'arbitrage A-6 ne fournit aucune règle de coût pour ce cas.
- État exceptionnel G2 issu d’un réveil antérieur (`TJ-22`, `T1K-84`, `T1K-95`) : **l’import initial de cohabitation consciente est refusé au premier incrément** (B-5), sans abolir G2 dans la mécanique future.
- Le comportement de réveil et de surcharge (`T1K-37/58/74`) est explicitement **hors premier incrément** ; les règles anciennes ne sont pas supprimées.
- Le cas d'immutabilité `TJ-16` est une **proposition architecturale**, non une sous-décision gameplay acceptée.
- Les critères validés restent à transformer en cas de tests avec données et assertions concrètes dans un mandat ultérieur distinct, après autorisation de la fiche et d'implémentation.

## Réserves de revue v0.2 — mises à jour après arbitrages B

- `T1K-75` est désormais **V** (B-3 et B-6), `T1K-79` est **C** (principe B-2 acquis, protocole de communication détaillé ouvert).
- `TJ-14` vérifie le **solo** ; `T1K-86` vérifie l’**unité isolée en présence d'une seconde**. L'équivalence ne vaut que pour un contexte physiquement et informationnellement comparable.
- `TJ-22`, `T1K-84`, `T1K-95` refuseront explicitement un import de cohabitation consciente historique G2 (B-5).
- Le terrain et les obstacles fixes sont connus (B-7) ; la marche active d’une unité apte non debout est refusée sans changer l’aptitude ni les ressources (B-8).

## Révision v0.6 (RW-08/RW-09)

- `T1K-67` : **X** (événement sur pas déjà engagé, hors premier incrément).
- `T1K-40` et `T1K-86` : **C** (assertions techniques à préciser, sans transformer les règles validées).
- `T1K-97..99` : trois critères ajoutés pour vérifier la priorité A-10.3, la conservation du compteur B-6 et une phase Joueur dont les seules unités aptes ne sont pas debout.
- `T1K-41` : S11 met à jour la vue du Joueur sans condition supplémentaire ; B-2 régit séparément la mémoire des autres unités.

## Révision v0.7 — traçabilité et chevauchements de couverture (RX-07)

- `T1K-100` teste **directement B-7**, avec refus d’un état de terrain fixe inconnu et autorisation d’un occupant caché ; il est `C` car la représentation et la validation technique des connaissances initiales ne sont pas encore spécifiées.
- `T1K-97` complète `T1K-29` : le premier critère teste le **départage/priorité des motifs** A-10.3 devant B-3 lorsque les trois camps sont sans unité apte, pas une seconde vérification générique de suspension.
- `T1K-98` complète les cas de suspension (`T1K-75`) avec une **assertion particulière sur le numéro de tour B-6** et sur l’absence d’ouverture de phase Joueur suivante.
- `T1K-99` complète `T1K-96` : le premier vérifie le **maintien d’une phase Joueur explicite** lorsque ses seules unités aptes sont non debout, et le second vérifie le **refus isolé de l’ordre de marche**.
- Aucune ligne existante n’est supprimée ni renumérotée ; la liste ci-dessus documente les couvertures communes, sans prétendre à quatre implémentations indépendantes.

## Recouvrements de couverture hérités du LOT-1K (RK-19 ; sans changement de règle)

Ces **sept groupes** partagent une situation ou une assertion. Ils sont conservés pour préserver les identifiants et la traçabilité historique ; cela **ne signifie pas** qu’ils devront produire autant de tests exécutables distincts. Lors de la transformation en cas exécutables, le responsable des tests devra fusionner les cas réellement identiques ou préciser leurs assertions distinctes, sans renommer rétroactivement la matrice.

| Critères se recoupant | Observation de couverture (non normative) |
|---|---|
| TJ-22 / T1K-84 / T1K-95 | Refus d’un chevauchement initial conscient ; la variante G2 doit rester explicitement contrôlée. |
| TJ-27 / T1K-82 | Refus atomique d’identifiants d’unité dupliqués. |
| TJ-17 / T1K-85 | Refus d’un camp invalide ou manquant à la création. |
| T1K-34 / T1K-83 | Refus des paramètres ou soldes de ressources invalides. |
| T1K-50 / T1K-88 | Diagonale avec voisin conscient sans collision physique : le voisinage seul n’interdit pas le pas. |
| T1K-56 / T1K-87 | Préservation du contrat mono-unité MEC-0004 / scénario 4. |
| T1K-37 / T1K-74 | Réveil exclu du premier incrément ; ne pas transformer ces lignes `X` en tests exécutables. |

**RK-13 :** `T1K-32` reste `C` tant que l’ordre de priorité profil/paramètres individuels n’est pas spécifié ; `TJ-08` précise explicitement « de son camp ». **RK-15 :** `TJ-16` reste une proposition technique `P`, sans renvoi normatif à P-11/LOT-1J.

**RK-21 :** `TJ-21` couvre seulement la conservation des ressources pendant les phases des camps adverses ; cela ne constitue ni la définition ni l’implémentation de l’esquive ES-09. Le libellé historique « tour adverse » doit être interprété dans le cycle à trois phases de MEC-0005, sans modifier MEC-0002.
