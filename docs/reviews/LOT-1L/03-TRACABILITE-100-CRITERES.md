# LOT-1L — Traçabilité des 100 critères prévisionnels du LOT-1K

> **Note de publication LOT-1L (29 novembre 2026) :** copie du dossier préparatoire, proposée dans une **PR documentaire brouillon** par autorisation distincte du propriétaire. Les mentions « hors dépôt » et « publication non autorisée » décrivent l’état **au moment de la rédaction source**, non l’autorisation documentaire ultérieure. Les contrats, interfaces et modèles techniques ci-dessous **restent des propositions à vérifier**, non des décisions d’architecture ni un mandat d’implémentation. MEC-0005 demeure globalement `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.


**Source exacte de la nomenclature :** `docs/reviews/LOT-1K/04-MATRICE-TESTS-PREVISIONNELS.md` dans `mengpo1/bastion` après fusion de la PR #30. Contrôle effectué sur la copie source locale de la v0.8 : **100 ID distincts**. Tous les statuts ci-dessous décrivent la maturité du **critère documentaire** et **aucun résultat de test exécuté**.

| Statut | Nombre | Sens |
|---|---:|---|
| `V` | 69 | Décision **déclarée ou inscrite**, notamment via la base documentaire B-1, **sans preuve primaire rétroactive**, sans test réussi ni assertion technique entièrement instanciée |
| `C` | 21 | Comportement de principe acquis, contrat de données/API/calcul ou condition de test à compléter |
| `O` | 2 | Comportement non décidé : ne pas l’imposer au premier incrément |
| `X` | 7 | Cas exclu du premier incrément : pas de test exécutable de cette fonctionnalité |
| `P` | 1 | Option d’architecture technique, non validée comme mécanique |

## Les 21 critères C : contrat et preuve encore attendus

**Limite RI-14 (état historique du LOT-1L au 29 novembre 2026) :** `T1K-40`, `T1K-41`, `T1K-79` et `T1K-90` ne constituent pas, dans ce dossier, une spécification de perception exécutable. La réception d’une révélation par le Joueur reste soumise à S9/S11 sans condition additionnelle dans le cas des rencontres ; l’événement déclenchant une rencontre **non bloquante** et la durée de connaissance S12 demeurent à arbitrer.

**Addendum fonctionnel du 30 novembre 2026 :** la décision PA-1 n'est plus en attente au plan **fonctionnel** : huit arbitrages publiés sous [PA-1](../PA-1/00-README.md), avec les cas prévisionnels PA1-12..49 et les correspondances T1K-40/41/79/90. La définition des contrats techniques, la constructibilité des cas et leur exécutabilité demeurent **non validées** ; les statuts des 100 critères ne changent pas.

| ID | Situation source | Contrat(s) à examiner | Reste à rendre vérifiable |
|---|---|---|---|
| `TJ-06` | Sélection d'une unité adverse ou inapte | CT-04 | Refus explicite et sans effet d’une commande visant unité étrangère ou inapte. |
| `TJ-15` | Deux unités avec un état de marche égal | CT-02 | Valider IDs et occupation séparément ; deux états de marche identiques ne suffisent pas à rejeter la bataille. |
| `TJ-20` | Régression existant .NET/Godot/harnais | CT-12 | Préciser jeux de non-régression .NET/Godot/harnais et preuve réellement exécutée plus tard. |
| `TJ-23` | Ordre de déplacement hors camp actif | CT-04 | Contrat de refus pour ordre adressé hors phase active. |
| `TJ-24` | Commande humaine de fin sur phase automatique | CT-04 | Contrat d’erreur de commande humaine envoyée à une phase automatique. |
| `TJ-26` | Diagonale proche d'un conscient | CT-08, CT-09, CT-10 | Préciser deux passages du L, visibilité de l’occupant, sélection A3 et refus physique sans repli. |
| `T1K-32` | Profil de type initial puis paramètres individuels d’une unité | CT-05 | Régler techniquement les paramètres effectifs et conflits profil/unité sans priorité inventée. |
| `T1K-40` | Unité cachée rencontrée pendant la marche du Joueur, révélée mais non bloquante | CT-07, CT-10 | **Situation historique du LOT-1L au 29 novembre 2026 — PA-1 en attente :** déclencheur physique d’une rencontre non bloquante et durée S12 non décidés ; aucun test positif avant arbitrage ou injection d’événement **autorisée expressément**. Exclure les réactions.  **Addendum du 30 novembre 2026 :** choix fonctionnels PA-1 tranchés ; cas PA1-12/13/20/23/24/32 à examiner, sans test exécutable ni résultat. |
| `T1K-41` | Unité Joueur rencontre un occupant caché pendant sa marche | CT-07 | Preuve de S11 sans partage additionnel ; mémoire des autres unités inchangée. |
| `T1K-47` | Tentative de changement des relations en cours de bataille | CT-01 | Contrat d’immutabilité/refus de la modification des relations pendant bataille. |
| `T1K-49` | Unité large et unité étroite, même grille | CT-08 | Couverture de deux types d’emprises et géométrie orientée sans approximation. |
| `T1K-53` | Unités de postures différentes | CT-08 | Emprises initiales propres aux postures non debout ; aucune marche active nouvelle. |
| `T1K-68` | Collision conscients au milieu du trajet orthogonal | CT-08, CT-10 | Chevauchement au milieu d’une translation orthogonale malgré cases extrêmes libres. |
| `T1K-69` | Collision conscients pendant rotation préparatoire | CT-08, CT-10 | Balayage continu d’une rotation préparatoire avec autre unité consciente. |
| `T1K-70` | Unités rectangulaires côte à côte en contact exact | CT-08 | Contact exact de deux volumes orientés admis. |
| `T1K-71` | Très faible chevauchement physique intérieur | CT-08 | Chevauchement intérieur même très faible refusé, sans epsilon de gameplay. |
| `T1K-79` | Deux observateurs Joueur ; un seul découvre Hostile | CT-07 | Vue camp vs observation/mémoire de deux unités Joueur ; autorisations explicites. |
| `T1K-81` | Connaissances initiales déclarées pour un observateur | CT-02, CT-07 | Provenance des connaissances initiales déclarées validée atomiquement. |
| `T1K-86` | MEC-0005 avec deux unités supposées sans interaction physique ni informationnelle, terrain entièrement connu | CT-09, CT-12 | Données de parité mono-unité comparables et raisons des non-interactions avec seconde unité. |
| `T1K-90` | Observation d’une unité, vue du camp et autre unité non observatrice | CT-07 | Vérifier que la vue du camp n’écrit pas automatiquement la mémoire de l’unité non observatrice. |
| `T1K-100` | Première initialisation : scénario A avec une case de terrain fixe ou un mur marqué inconnu pour le camp ; scénario B identique avec terrain et murs connus, mais occupant d’unité caché | CT-02, CT-06 | Deux scénarios B-7 : terrain fixe inconnu refusé / occupant caché autorisé, avec schéma concret. |

## Deux critères O — ne pas figer leur résultat par ce lot

- **`T1K-45`** : mêmes états et entrées mais **graines différentes**. QO-13 impose la reproductibilité à **graine identique**, pas une différence obligatoire entre deux graines. Ne pas en faire un test positif imposant la différence (CT-11).
- **`T1K-48`** : ciblage selon relation alliée/neutre/hostile ; renvoi aux SA-03/04, **combat et ciblage exclus** du premier incrément. Une règle de ciblage exigerait une décision distincte.

## Sept critères X — exclus du premier incrément

- **`T1K-30`** : Une unité devient apte lors d’un début de phase à la suite d’une transition d’état. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-37`** : Réveil sur case occupée sans repositionnement possible. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-58`** : Surcharge au renouvellement. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-67`** : Obstruction découverte pendant un pas déjà engagé. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-74`** : Moteur tente de réveiller une inconsciente au premier incrément. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-77`** : Toutes les unités aptes deviennent inaptes par transition au cours d’un tour. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.
- **`T1K-89`** : Test nécessitant tir, IA active, changement posture ou étage. Ne pas produire de test d’implémentation de cette fonctionnalité sous le premier incrément.

## Une proposition technique P

- **`TJ-16`** : choix d’immuabilité de l’état de bataille. QO-15 n’accepte qu’un état **distinct** de `TurnState`, non un modèle de mutation déterminé. Voir CT-01 ; architecture à étudier, sans validation implicite.

## Les 69 critères V — règles documentées, tests exécutables non écrits

`TJ-01`, `TJ-02`, `TJ-03`, `TJ-04`, `TJ-05`, `TJ-07`, `TJ-08`, `TJ-09`, `TJ-10`, `TJ-11`, `TJ-12`, `TJ-13`  
`TJ-14`, `TJ-17`, `TJ-18`, `TJ-19`, `TJ-21`, `TJ-22`, `TJ-25`, `TJ-27`, `TJ-28`, `T1K-29`, `T1K-31`, `T1K-33`  
`T1K-34`, `T1K-35`, `T1K-36`, `T1K-38`, `T1K-39`, `T1K-42`, `T1K-43`, `T1K-44`, `T1K-46`, `T1K-50`, `T1K-51`, `T1K-52`  
`T1K-54`, `T1K-55`, `T1K-56`, `T1K-57`, `T1K-59`, `T1K-60`, `T1K-61`, `T1K-62`, `T1K-63`, `T1K-64`, `T1K-65`, `T1K-66`  
`T1K-72`, `T1K-73`, `T1K-75`, `T1K-76`, `T1K-78`, `T1K-80`, `T1K-82`, `T1K-83`, `T1K-84`, `T1K-85`, `T1K-87`, `T1K-88`  
`T1K-91`, `T1K-92`, `T1K-93`, `T1K-94`, `T1K-95`, `T1K-96`, `T1K-97`, `T1K-98`, `T1K-99`  

**Règle de lecture :** ne pas transformer les 69 `V` — décisions déclarées ou inscrites, selon leur provenance — en « 69 tests passés ». Chaque test futur exige une configuration, des assertions et une exécution observée. Les recouvrements entre IDs (RK-19) peuvent être réunis dans des tests exécutables partagés, en conservant la traçabilité des identifiants et sans supprimer la règle visée.

**Révision des statuts :** le présent document **ne modifie aucun** statut historique `V/C/O/P/X`. Le choix fonctionnel restreint du 29 novembre confirme le périmètre, mais ne résout pas automatiquement les contrats de tests `C` ni les questions `O`.
