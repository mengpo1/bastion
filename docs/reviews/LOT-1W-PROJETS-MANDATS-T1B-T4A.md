# Projets de mandats des tranches T1b et T4a, et notes pour les lots suivants

**Nature :** document de travail **non normatif**, préparé avec l'inscription des décisions du 21 décembre 2026 (`MEC-0008`, sections 13 à 17). Il n'autorise rien : chaque tranche exige un mandat d'implémentation distinct du propriétaire, rédigé par l'orchestrateur. Les règles font foi dans `docs/gameplay/GAMEPLAY-DECISIONS.md` ; en cas d'écart, le registre prévaut. Les noms de lots, de branches, la configuration des agents et le calendrier relèvent des mandats.

**Sources :** registre, `MEC-0008` sections 13 à 17 ; étude `docs/reviews/LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md` (« l'étude », sections 3 à 6 et 9) ; rapport de T1 `docs/reviews/LOT-1W-T1-COMBAT.md` et guide `docs/reviews/LOT-1W-T1-RECEPTION.md` (PR nº 49) ; `MEC-0010` et `docs/reviews/PRISE-ANGLE-PLAN-IMPLEMENTATION.md` (PR nº 50).

## 1. Prérequis communs

- T1 intégrée dans `main` (PR nº 49, sur autorisation distincte de fusion), puis annotation de l'état d'implémentation de `MEC-0008` (section 12).
- `MEC-0010` intégrée dans `main` (PR nº 50) et la présente inscription publiée, sur autorisations distinctes : la branche de l'inscription part de la tête de la PR nº 50.
- `git fetch origin main` au démarrage ; une branche dédiée par tranche ; PR en brouillon ; aucune fusion sans autorisation distincte.

## 2. Ordonnancement à décider

RA-B1 fixe seulement T4a avant T2. Deux ordres restent possibles (`MEC-0008`, section 17) :

| Ordre | Avantages | Inconvénients |
|---|---|---|
| **Recommandé par l'étude** (§9) : T1b, T4a, P-1 à P-4, T2 (avec P-5 et M8-C17) | T1b est petite et fixe les chances qu'utilise T4a ; T4a corrige P4 au plus tôt ; le penché arrive sous la menace des ripostes ; P-2 peut brancher les déclencheurs du penché sur une riposte existante | retarde le penché, dont l'ordre accepté (PA-11) prévoyait les lots juste après T1 |
| **Variante** : P-1 à P-4, T4a, T2, T1b se plaçant avant T4a | respecte l'ordre de PA-11 tel quel | « se pencher, tirer, se redresser » (X1) reste sans risque jusqu'à T4a ; T4a doit traiter d'emblée le réacteur penché. Dans les deux ordres, se pencher pour observer puis se redresser ne déclenche aucune riposte tant que les déclencheurs du penché ne sont pas intégrés (RA-B2) |

T1b et T4a ne dépendent pas l'une de l'autre ; elles peuvent être confiées en parallèle si les mandats figent leurs contrats (chance de M8-C15, sources de la vue du camp, résultats de commande). T4a et le penché ne se combinent que par le réacteur penché, que le lot réalisé en second intègre.

## 3. Projet de mandat T1b — Précision de courte portée, mémoire de phase et relecture

**Objet.** Implémenter M8-C15, M8-C16 et M8-C23 et les paramètres complémentaires de la section 15 de `MEC-0008`, dans les seuls scénarios de combat (M8-C23 aussi, sauf extension décidée par le propriétaire). Traçabilité : « Traçabilité simulation : MEC-0008 — … ».

**Périmètre.**
- **Simulation.**
  - Profil de distance par mode de tir dans les données de l'arme (suite de points, validation à la construction) et terme de profil dans la chance : borne à 100 avant le facteur d'exposition, arrondi unique (M8-C15).
  - Arithmétique exacte : la distance est une racine carrée ; l'interpolation et l'arrondi se décident sans virgule flottante (M8-I02), par exemple en comparant des carrés d'entiers.
  - Mémoire de phase (M8-C16) : source « mémoire » de la vue du camp, instantané de l'état vu en dernier (case, orientation, posture), mise à jour par chaque nouvelle vue, échéance à la clôture de la phase du camp détenteur et à la mort ; aucune réévaluation générale de la perception à la clôture.
  - Ciblage d'une unité mémorisée sur son état mémorisé ; refus sans coût sans ligne de tir.
  - M7-C08 : une unité connue par la mémoire n'est pas une découverte.
  - Hostiles : la mémoire de leur camp est une information autorisée (M8-C12), sans autre changement de leur doctrine.
- **Client.**
  - Terme de profil dans l'aperçu de tir.
  - Dessin distinct d'une unité mémorisée (RA-C3) et source « mémoire » au survol. La forme (contour, transparence) est proposée par le mandat et soumise à la validation manuelle : c'est de la direction artistique.
  - Relecture (M8-C23) : touche de commande valide exécutée une seule fois après la relecture ; clic sur le plateau non exécuté et signalé dans le bandeau ; message proposé : « Relecture terminée : clic non exécuté » ; répétition automatique ignorée.
- **Scénario et guide.** Attendus de la touche A recalculés pour les distances de 6 cases au plus ; guide de réception complété (S5 rejoué avec une touche pendant la relecture, unité mémorisée en S5 et en S4).

**Exclus.** Riposte ; marque de dernière position connue ; portées efficaces par mode (T3) ; réglage des vitesses d'animation (RA-D1) ; tout changement des scénarios qui ne sont pas de combat, relecture comprise, sauf décision contraire du propriétaire ; toute valeur autre que celles des sections 7 et 15.

**Points techniques laissés au mandat.** Représentation du profil ; nom et forme de la source « mémoire » dans le contrat de la vue ; ordre d'expiration à la clôture de phase, avec la révélation de M8-C09 ; liste exacte des touches concernées par M8-C23 ; forme du dessin mémorisé.

**Critères d'acceptation.** Ceux de la section 17 de `MEC-0008` (T1b), avec tests jumeaux de non-fuite et d'absence de suivi omniscient, relecture indépendante et tests d'acceptation par des agents distincts du développeur.

**Taille estimée.** Petite à moyenne : moteur, quelques centaines de lignes avec leurs tests ; client, une à deux centaines de lignes.

**Conditions d'arrêt.** Un attendu existant qui change hors des distances de 6 cases au plus ou hors des cas de mémoire ; un besoin de modifier une règle non citée ; un conflit avec la vue du camp de `MEC-0010` (M10-C09) si P-2 est déjà intégré.

## 4. Projet de mandat T4a — Riposte

**Objet.** Implémenter M8-C18 à M8-C22 et l'interruption de marche de M8-C20 dans les scénarios de combat, avec les invariants M8-I07 et M8-I08. Problème P4 corrigé. Traçabilité : « Traçabilité simulation : MEC-0008 — … ».

**Périmètre.**
- **Simulation.**
  - Contrôle de riposte, étape interne et atomique de chaque commande acceptée qui déclenche (pas, posture, tir, rechargement), évalué sur l'état résultant.
  - Pas de découverte sans contrôle (RA-B7).
  - Candidates selon les six conditions de M8-C19, sur la vue du camp du réacteur pour la chance.
  - Initiative par part de TU, comparée exactement par produits croisés ; une riposte par réacteur et par déclencheur ; nouvelle vérification avant chaque riposte ; arrêt à la mort de l'acteur.
  - Tir instantané ordinaire dans le flux commun de tirages ; issue vérifiée après chaque mort.
  - Interruption de la marche après un pas suivi d'au moins une riposte.
  - Révélation du réacteur jusqu'à la fin de la phase en cours (M8-C21).
  - Réserve du contrôleur Hostile (M8-C22).
  - Les résultats de commande s'enrichissent de la liste des ripostes et d'une cause d'interruption (étude, §4.5).
- **Client.**
  - Restitution de chaque riposte : journal « Riposte : … », effet de tir, arrêt de la relecture au pas concerné.
  - Bandeau d'interruption.
  - Aucune chance d'un tir adverse affichée ; journal limité à ce que le camp connaît.
  - Ripostes des soldats pendant la phase Hostile restituées avec la séquence Hostile.
- **Scénario et guide.** Attendus de la touche A recalculés, puisque les ripostes consomment des tirages ; situation P4 « se lever, tirer, se rabaisser » ajoutée au guide.

**Exclus.** Caractéristique Réactions ; surveillance active ; boutons de réserve du Joueur ; plusieurs ripostes par réacteur et par déclencheur ; corps à corps ; déclencheurs du penché ; seuil autre que 0 % ; rotation ou changement de posture du réacteur ; T2.

**Points que le mandat doit fixer** (sous les règles inscrites) :
- **Réserve des Hostiles** (M8-C22) : choix entre tir visé et tir instantané sous la contrainte ; priorité d'un rechargement nécessaire ; cas d'un Hostile sans cible.
- **Chance des ripostes du Joueur** : l'afficher dans le journal ou non. Le Joueur connaît ses unités, aucune fuite n'est en cause ; c'est un choix de présentation (P5).
- **Ordre de restitution** quand plusieurs ripostes suivent un même déclencheur.
- **Penché** : si P-2 est déjà intégré, un réacteur penché riposte depuis son œil penché (déduit, `MEC-0010` annotée) ; les actions de penché ne déclenchent rien (RA-B2).

**Critères d'acceptation.** Ceux de la section 17 de `MEC-0008` (T4a), dont P4 corrigé sur le scénario de combat, déterminisme et rejeu, performances mesurées, relecture indépendante et tests d'acceptation par des agents distincts.

**Taille estimée** (étude, §4.5). Moyenne : moteur, 400 à 700 lignes avec leurs tests ; client, 200 à 300 lignes. Modification sensible (combat, perception, déterminisme).

**Conditions d'arrêt.** Un comportement que les règles ne fixent pas et qui change l'équilibrage (par exemple, une ambiguïté sur la part de TU de l'acteur) ; un besoin de modifier une règle de `MEC-0009` ou de `MEC-0010` ; un test existant qui ne peut rester valide qu'en l'affaiblissant.

## 5. Notes pour les lots suivants

- **Déclencheurs du penché** (RA-B2, PA-17). À intégrer par le mandat qui les intègre : P-2 si T4a le précède, sinon un lot ultérieur. Orientation de PA-17 : se pencher, se redresser, changer de côté et la rotation composée, évalués après le mouvement ; la rotation simple exclue. Le moment de cette intégration n'est pas décidé.
- **Compléments de T2.**
  - Marques de dernière position connue (M8-C17). Le mandat de T2 tranche : le sens de « voir la case vide », l'usage par l'IA, la conversion éventuelle d'une mémoire de phase échue en marque.
  - Ripostes des soldats aux marches Hostiles, sans replanification.
  - Réserve de M8-C22 dans les manœuvres.
  - Réexamen des tirs Hostiles à faible chance (P2), si le propriétaire le place avec T2, comme le propose l'étude ; la décision dit « ultérieurement ».
  - P-5 de `MEC-0010`.
  - Paramètres des sections 7 et 15 reconduits pour les essais (P6, lecture de la section 13), sauf décision contraire.
- **T3.** Portées efficaces par mode (RA-A4), avec les autres armes.
- **Suite de T4** (après l'essai de T2, CB1).
  - Caractéristique Réactions (RA-B4) : elle remplace ou complète la part de TU.
  - Surveillance active explicite (complément de RA-B7) : riposte possible dès le pas de découverte ; commande, coût, durée et conditions à décider.
  - Réserve choisie par le Joueur.
- **Évolution future** (RA-D1). Vitesses d'animation indépendantes pour les unités du Joueur et les unités adverses. Aucun mandat ni échéance ; à reprendre quand T2 ou T4a animeront des actions adverses.
