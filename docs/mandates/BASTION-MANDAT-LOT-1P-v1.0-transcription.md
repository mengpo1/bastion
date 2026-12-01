BASTION — LOT-1P — Adoption du premier périmètre fonctionnel multi-unités
1. Autorisation et objectif
J'autorise le LOT-1P, consacré à la consolidation normative des arbitrages du LOT-1O, à l'adoption d'une fiche MEC restreinte couvrant I1 à I3 et à la préparation du premier mandat d'implémentation.
Base Git attendue :
`97143eeac514ea0a7e575c35fd8cbc1d9c30938e`
Les LOT-1M, LOT-1N et LOT-1O sont clos.
Ne pas refaire les études de faisabilité, les contre-expertises géométriques ni la préparation des arbitrages déjà réalisées.
2. Décisions explicites du propriétaire
Q0 — Option A
Créer une seule nouvelle fiche MEC restreinte couvrant les tranches I1 à I3, avec un mandat distinct pour chaque tranche.
Vérifier la disponibilité de l'identifiant MEC avant de l'attribuer.
Ne pas adopter globalement MEC-0005.
Q1 C-1 — Option A
Conserver l'arithmétique exacte et la tolérance numérique nulle.
Q1 C-2 b1 — Option B
Un ordre de déplacement refusé faute de TU ne révèle aucun ennemi caché.
Vérifier la compatibilité avec les règles précédemment adoptées. Si une modification normative est nécessaire, identifier précisément la disposition concernée et consigner ce changement.
Ne pas étendre implicitement cette décision à d'autres causes de refus.
Q1 C-2 b2 — Option A
Un occupant situé au-delà de la première portion physiquement bloquée d'un déplacement ne doit pas être révélé.
Q1 C-3 — Option A
Un ordre de marche refusé en raison de la posture ne provoque aucune révélation.
Q2 — Option A
Toutes les unités, y compris les corps morts ou inconscients, sont centrées sur une case lorsqu'elles sont au repos.
Le centrage n'interdit pas à une emprise de dépasser les limites de sa case.
Q3 — Option A
Les huit orientations sont autorisées pour toutes les postures, indépendamment de l'état de conscience.
Q4 — Option B
Intégrer progressivement le noyau géométrique exact dans la simulation.
Lever la restriction D5 dans le seul périmètre de la future intégration autorisée par des mandats spécifiques.
Ne pas introduire la restriction temporaire des dimensions proposée par la voie A.
Conserver Q1.2 et QO-11.
Aucune modification de code n'est autorisée par le présent mandat.
Q4-bis
Classer la question comme sans objet dans sa formulation initiale, compte tenu du choix Q4-B.
Ce classement est une conséquence technique proposée, non un nouvel arbitrage fonctionnel explicite.
Conserver les oracles indépendants pour tester le noyau et ses futures intégrations.
Q5 — Option B
Afficher le message suivant :
« Bataille suspendue : aucune unité jouable. »
Cette décision porte uniquement sur le libellé et ne définit aucune nouvelle condition de victoire ou de défaite.
Q6 a — Option A
Conserver les connaissances initiales déclarées par le scénario tant que la situation de l'unité concernée reste inchangée.
Les autres unités du camp utilisent cette connaissance dans leurs calculs autorisés.
Q6 b — Option A
Autoriser un scénario à déclarer tout ou partie des ennemis connus dès son initialisation.
Q6 c — Option A
Considérer la scène Godot du prototype comme un scénario de test au sens d'A-10.4.
Q7 — Option A
Un corps caché est révélé lorsqu'un soldat le rencontre.
Il reste visible pendant le chevauchement, puis redevient caché lorsque cette relation cesse, en l'absence d'une autre source de visibilité.
Ne pas introduire de mémorisation persistante des corps découverts.
Q8 — Option C
Révéler tous les bloqueurs de la première portion physiquement bloquée.
Ne révéler aucun bloqueur situé exclusivement dans les portions ultérieures.
Ne pas imposer un classement chronologique des bloqueurs au sein d'une même portion.
Q9 — Option A
Un ennemi révélé par blocage reste visible jusqu'au premier pas accepté du soldat à l'origine de cette révélation, sauf si une autre source de visibilité le maintient visible.
Les changements de sélection, de phase et de tour n'interrompent pas cette révélation.
Q10 — Option A
Tout nouveau contact physique pendant un déplacement accepté constitue une rencontre, même s'il n'existe qu'à un instant unique.
Le contact peut intervenir en rotation, en translation ou à l'arrivée.
Un contact au seul instant initial ne déclenche pas de révélation.
Ne pas assimiler les contacts hypothétiques d'un pas refusé à des rencontres effectives.
Q11 — Option B
Une unité ennemie déjà révélée reste visible tant qu'au moins une unité du joueur maintient un contact physique avec elle.
Consigner explicitement cette extension de PA-α.
Distinguer le déclenchement d'une révélation de son maintien.
Q12 — Option A
Reformuler CT-08 L88 pour couvrir les contacts géométriquement constructibles.
Documenter les configurations impossibles et leurs conditions d'exclusion.
Respecter les domaines de validité du lemme de réseau, de C3 et des démonstrations consolidées.
Ne modifier aucune règle de placement, d'orientation ou de collision à l'occasion de cette correction.
3. Phase 1 — Consolidation normative
Examiner les livrables v2.1 du LOT-1O et leur relecture indépendante, ainsi que l'ensemble des décisions adoptées applicables.
Établir une matrice de correspondance comprenant, pour chaque arbitrage :

* la décision exacte du propriétaire ;
* les règles et documents concernés ;
* les dispositions confirmées ;
* les dispositions modifiées ;
* les contrats CT concernés ;
* les conséquences sur les tests ;
* les dépendances d'implémentation.

Distinguer clairement les confirmations des nouvelles décisions et des modifications de règles précédemment adoptées.
Ne pas réinterpréter silencieusement les décisions du propriétaire.
En cas d'incompatibilité non résolue par un arbitrage explicite, arrêter la consolidation concernée et présenter précisément le conflit.
Ne pas redemander les décisions déjà validées.
4. Phase 2 — Nouvelle fiche MEC
Créer une fiche restreinte couvrant I1 à I3 conformément à Q0-A.
Cette fiche doit :

* reprendre les décisions applicables déjà adoptées ;
* intégrer les arbitrages du LOT-1O ;
* définir les comportements observables ;
* identifier les contrats CT-01 à CT-12 applicables ;
* définir les invariants et les critères d'acceptation ;
* préciser les exclusions ;
* établir une traçabilité compatible avec le harnais existant.

Le périmètre complet de MEC-0005 ne doit pas être adopté par anticipation.
Conserver MEC-0005 à `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`, en identifiant explicitement le sous-périmètre repris par la nouvelle fiche.
Éviter toute ambiguïté normative entre MEC-0003, MEC-0004, MEC-0005 et la nouvelle fiche.
Ne pas modifier le harnais pour contourner les règles de traçabilité.
La nouvelle fiche pourra être enregistrée comme acceptée dans le strict périmètre des décisions validées par le propriétaire.
Toute règle supplémentaire exige un arbitrage explicite.
5. Phase 3 — Révision du découpage I1 à I3
Réviser le découpage du LOT-1O à la lumière du choix Q4-B.
Privilégier un premier incrément de taille raisonnable, suivi rapidement d'un prototype multi-unités jouable.
Prévoir l'intégration progressive du noyau géométrique exact au moment où elle devient nécessaire.
Pour chaque tranche, définir :

* les fonctionnalités ;
* les dépendances ;
* les fichiers potentiellement concernés ;
* les contrats applicables ;
* les critères d'acceptation ;
* les tests de non-régression ;
* les scénarios de validation manuelle ;
* les exclusions.

Ne pas introduire de solution temporaire suspendant Q1.2 ou limitant QO-11.
La dérogation G-2 du LOT-1M ne s'applique pas aux futurs lots d'intégration.
6. Phase 4 — Préparation du mandat I1
Produire un projet de mandat d'implémentation pour I1.
Ce mandat doit être suffisamment précis pour permettre une exécution autonome par les agents, avec :

* un périmètre de fichiers autorisés ;
* les comportements attendus ;
* les invariants ;
* les critères d'acceptation ;
* les tests unitaires et d'intégration ;
* la stratégie de non-régression ;
* les responsabilités distinctes de production, de tests, de relecture et de validation ;
* les conditions d'arrêt ;
* les autorisations de publication nécessaires.

Le mandat I1 reste non autorisé à l'implémentation tant que le propriétaire ne l'a pas explicitement validé.
7. Relecture indépendante
Faire examiner la consolidation, la nouvelle fiche MEC et le projet de mandat I1 par un agent distinct de leurs auteurs.
Vérifier en particulier :

* la fidélité aux 18 décisions explicites ;
* l'absence de réouverture des décisions précédemment adoptées ;
* le traitement de Q4-bis ;
* la compatibilité de C-2 b1 avec l'ordre des contrôles ;
* la levée circonscrite de D5 ;
* la définition de la première portion bloquée ;
* l'extension de PA-α ;
* la composition des sources de révélation ;
* la cohérence des statuts ;
* la compatibilité avec le harnais ;
* la faisabilité du premier incrément.

Corriger les anomalies dans le périmètre autorisé.
Ne pas engager de nouvelle boucle générale de contre-expertise mathématique.
8. Périmètre et restrictions
Le LOT-1P est exclusivement documentaire et normatif.
Autoriser uniquement les modifications documentaires nécessaires à la consignation des décisions, à la nouvelle fiche MEC, au découpage des incréments et aux mandats associés.
Aucune modification du code source, des tests existants, des workflows CI ou du harnais.
Aucune intégration effective du noyau.
Aucune implémentation d'I1, I2 ou I3.
Aucune extension de G-2.
Aucune suppression de branche.
Préserver les documents historiques ; versionner les décisions nouvelles et leurs effets sans réécrire l'historique.
9. Publication
J'autorise :

* l'archivage du présent mandat ;
* la création d'une branche dédiée ;
* les commits documentaires nécessaires ;
* le push ;
* l'ouverture d'une PR en brouillon.

Appliquer les contrôles du harnais et constater les résultats effectifs de la CI.
Aucune fusion n'est autorisée.
10. Livrables attendus
Fournir :

1. Le registre consolidé des arbitrages du LOT-1O.
2. La matrice de correspondance normative.
3. La nouvelle fiche MEC restreinte.
4. Le découpage révisé des tranches I1 à I3.
5. Le projet de mandat d'implémentation I1.
6. Le rapport de relecture indépendante.
7. Le rapport de fin de lot.
8. Le diff exhaustif et l'URL de la PR brouillon.

Terminer par un verdict explicite sur la possibilité de commencer I1.
Arrêter les travaux après publication.
Ne pas engager l'implémentation sans autorisation distincte.
