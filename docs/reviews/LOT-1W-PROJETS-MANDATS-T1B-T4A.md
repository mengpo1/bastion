# Projets de mandats des tranches T1b et T4a, et notes pour les lots suivants

**Nature :** document de travail **non normatif**, préparé avec l'inscription des décisions des 21 et 22 décembre 2026 (`MEC-0008`, sections 13 à 17), arbitrages complémentaires IC-01 à IC-11 et de clôture LF-1 à LF-4 compris. Il n'autorise rien : chaque tranche exige un mandat d'implémentation distinct du propriétaire, rédigé par l'orchestrateur. Les règles font foi dans `docs/gameplay/GAMEPLAY-DECISIONS.md` ; en cas d'écart, le registre prévaut. Les noms de lots, de branches, la configuration des agents et le calendrier relèvent des mandats.

**Sources :**
- registre, `MEC-0008` sections 13 à 17 ;
- étude `docs/reviews/LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md` (« l'étude », sections 3 à 6 et 9) ;
- rapport de T1 `docs/reviews/LOT-1W-T1-COMBAT.md` et guide `docs/reviews/LOT-1W-T1-RECEPTION.md` (PR nº 49) ;
- `MEC-0010` et `docs/reviews/PRISE-ANGLE-PLAN-IMPLEMENTATION.md` (PR nº 50).

## 1. Prérequis communs

- T1 intégrée dans `main` (PR nº 49, sur autorisation distincte de fusion), puis annotation de l'état d'implémentation de `MEC-0008` (section 12).
- `MEC-0010` intégrée dans `main` (PR nº 50), puis la présente inscription publiée, chacune sur autorisation distincte : la branche de l'inscription part de la tête de la PR nº 50.
- `git fetch origin main` au démarrage ; une branche dédiée par tranche ; PR en brouillon ; aucune fusion sans autorisation distincte.

## 2. Ordonnancement décidé

IC-01-A : « ordonnancement T1b, T4a, P-1 à P-4, puis T2 avec P-5 et C2. »

| Rang | Lot | Contenu principal | Prérequis |
|---|---|---|---|
| 1 | T1b | M8-C15, M8-C16, M8-C23 | prérequis communs ; mandat de T1b |
| 2 | T4a | M8-C18 à M8-C22, hors penché | T1b intégrée ; mandat de T4a |
| 3 | P-1 à P-4 | `MEC-0010` ; en P-2, déclencheurs de riposte du penché (IC-02-A) | T4a intégrée ; mandats des lots |
| 4 | T2 | M8-C11, P-5, M8-C17 (C2), réexamen des tirs à faible probabilité (IC-10-A) | P-1 à P-4 intégrés et validés ; mandat de T2 |

T4a suit T1b, qui fixe les chances qu'elle emploie. Le penché arrive après la riposte : il n'existe jamais sans elle, et P-2 branche ses déclencheurs sur la riposte existante.

## 3. Projet de mandat T1b — Précision de courte portée, mémoire de phase et relecture

**Objet.** Implémenter M8-C15, M8-C16 et M8-C23 et les paramètres complémentaires de la section 15 de `MEC-0008` :
- M8-C15 et M8-C16 dans les seuls scénarios de combat ;
- M8-C23 dans toutes les relectures du client, avec contrôles de non-régression (IC-04-B).

Traçabilité : « Traçabilité simulation : MEC-0008 — … ».

**Périmètre.**
- **Simulation.**
  - Profil de distance par mode de tir dans les données de l'arme (suite de points, validation à la construction) et terme de profil dans la chance : borne à 100 avant le facteur d'exposition, arrondi unique (M8-C15).
  - Arithmétique exacte : la distance est une racine carrée ; l'interpolation et l'arrondi se décident sans virgule flottante (M8-I02), par exemple en comparant des carrés d'entiers.
  - Mémoire de phase (M8-C16) :
    - source « mémoire » de la vue du camp, limitée aux ennemis observés conscients ;
    - instantané de l'état vu en dernier (case, orientation, posture), mis à jour par chaque nouvelle vue ;
    - échéance à la clôture de la phase du camp détenteur, et à la mort observée par ce camp ;
    - aucune divulgation d'une mort ou d'une inconscience non observée (IC-08-A) ;
    - aucune réévaluation générale de la perception à la clôture.
  - Ciblage d'une unité mémorisée sur son état mémorisé ; refus sans coût sans ligne de tir.
  - M7-C08 : une unité connue par la mémoire n'est pas une découverte.
  - Hostiles : la mémoire de leur camp est une information autorisée (M8-C12), sans autre changement de leur doctrine.
- **Client.**
  - Terme de profil dans l'aperçu de tir.
  - Dessin distinct d'une unité mémorisée (RA-C3) et source « mémoire » au survol. La forme (contour, transparence) est proposée par le mandat et soumise à la validation manuelle : c'est de la direction artistique.
  - Relecture (M8-C23), dans tous les scénarios :
    - touche de commande valide exécutée une seule fois après la relecture ;
    - clic sur le plateau non exécuté et signalé dans le bandeau (bandeau : déduit ; message proposé : « Relecture terminée : clic non exécuté ») ;
    - répétition automatique ignorée ;
    - clic sur un bouton de l'interface non exécuté, avec indication explicite de la commande non exécutée, nommée dans le bandeau (LF-4-B ; bandeau : déduit ; message proposé : « Relecture terminée : « Fin de phase » non exécutée ») ;
    - inchangés : Alt (modificateur du ciblage), molette, gestes, survol, et clic ailleurs dans l'interface, hors du plateau et de tout bouton, qui termine la relecture sans autre effet.
- **Non-régression de la relecture** (IC-04-B), dans les scénarios 0 à 9 et les scénarios techniques :
  - résultats de simulation inchangés ;
  - relecture sans entrée inchangée (durée, pas affichés, état final) ;
  - attendus existants des entrées pendant une relecture adaptés avec justification, et eux seuls (par exemple, le contrôle fumée attend aujourd'hui qu'une touche T pressée pendant une relecture n'envoie aucune fin de phase ; M8-C23 l'exécute une fois après la relecture) ;
  - contrôle fumée et captures.
- **Scénario et guide.**
  - Attendus de la touche A recalculés pour les distances de 6 cases au plus.
  - Guide de réception complété : S5 rejoué avec une touche pendant la relecture ; unité mémorisée en S5 et en S4 ; relecture d'un scénario qui n'est pas de combat.

**Exclus.**
- Riposte ; marque de dernière position connue ; portées efficaces par mode (T3) ; réglage des vitesses d'animation (RA-D1).
- Mémoire des Neutres.
- Tout changement des scénarios qui ne sont pas de combat, hors M8-C23 dans le client.
- Toute valeur autre que celles des sections 7 et 15 (IC-09-A).

**Points techniques laissés au mandat.** Représentation du profil ; nom et forme de la source « mémoire » dans le contrat de la vue ; ordre d'expiration à la clôture de phase, avec la révélation de M8-C09 ; liste exacte des touches concernées par M8-C23 ; libellé de la commande nommée pour chaque bouton (LF-4-B) et cas d'un bouton désactivé ou d'un clic droit ou du milieu sur un bouton ; forme du dessin mémorisé.

**Critères d'acceptation.** Ceux de la section 17 de `MEC-0008` (T1b) :
- tests jumeaux de non-fuite et d'absence de suivi omniscient ;
- non-régression de la relecture ;
- relecture indépendante et tests d'acceptation par des agents distincts du développeur.

**Taille estimée.** Petite à moyenne : moteur, quelques centaines de lignes avec leurs tests ; client, une à deux centaines de lignes.

**Conditions d'arrêt.**
- Un attendu existant qui change hors des distances de 6 cases au plus, hors des cas de mémoire ou hors des entrées pendant une relecture (M8-C23).
- Un écart de comportement dans un scénario qui n'est pas de combat, autre que M8-C23.
- Un besoin de modifier une règle non citée.

## 4. Projet de mandat T4a — Riposte

**Objet.** Implémenter M8-C18 à M8-C22 et l'interruption de marche de M8-C20 dans les scénarios de combat, avec les invariants M8-I07 et M8-I08, hors les déclencheurs du penché (P-2). Problème P4 corrigé. Traçabilité : « Traçabilité simulation : MEC-0008 — … ».

**Périmètre.**
- **Simulation.**
  - Contrôle de riposte, étape interne et atomique de chaque commande acceptée qui déclenche (pas, posture, tir, rechargement), évalué sur l'état résultant. Un seul contrôle par action.
  - Pas de découverte sans contrôle, et lui seul (RA-B7, IC-05-A).
  - Candidates selon les six conditions de M8-C19, sur la vue du camp du réacteur pour la chance. Aucune riposte automatique à 0 %, pour les deux camps (IC-03-A).
  - Ripostes automatiques pour les deux camps (IC-06-A).
  - Initiative par part de TU, comparée exactement par produits croisés ; une riposte par réacteur et par déclencheur ; nouvelle vérification avant chaque riposte ; arrêt à la mort de l'acteur.
  - Tir instantané ordinaire dans le flux commun de tirages ; issue vérifiée après chaque mort.
  - Interruption de la marche après un pas suivi d'au moins une riposte.
  - Révélation du réacteur jusqu'à la fin de la phase en cours (M8-C21).
  - Réserve stricte de 15 TU du contrôleur Hostile (M8-C22, LF-2-A) ; seule exception, le rechargement d'un chargeur vide, permis même si les TU passent ainsi sous 15, s'il dispose des 12 TU du rechargement, sans TU supplémentaire (LF-3-A) ; après ce rechargement, sous 15 TU, aucune autre action qui dépense des TU dans la phase. Un Hostile qui entre dans sa phase avec moins de 15 TU n'a pas de conduite fixée : le cas ne se présente pas en jeu dans le scénario de combat, mais des tests peuvent le construire.
  - Les résultats de commande s'enrichissent de la liste des ripostes et d'une cause d'interruption (étude, §4.5).
- **Client.**
  - Restitution de chaque riposte : journal « Riposte : … », effet de tir, arrêt de la relecture au pas concerné.
  - Bandeau d'interruption.
  - Aucune chance d'un tir adverse affichée ; journal limité à ce que le camp connaît.
  - Ripostes des soldats pendant la phase Hostile restituées avec la séquence Hostile.
  - M8-C23 vaut aussi pour ces restitutions.
- **Scénario et guide.** Attendus de la touche A recalculés, puisque les ripostes consomment des tirages ; situation P4 « se lever, tirer, se rabaisser » ajoutée au guide.

**Exclus.**
- Caractéristique Réactions ; surveillance active ; boutons de réserve du Joueur.
- Plusieurs ripostes par réacteur et par déclencheur ; corps à corps ; seuil autre que 0 %.
- Rotation ou changement de posture du réacteur.
- Déclencheurs du penché (P-2) ; T2.
- Toute exception à la réserve autre que le rechargement d'un chargeur vide (LF-3-A).

**Points que le mandat doit fixer** (sous les règles inscrites) :
- **Réserve des Hostiles** (M8-C22) : choix entre tir visé et tir instantané sous la contrainte stricte de 15 TU (LF-2-A) ; place du rechargement d'un chargeur vide dans la conduite (LF-3-A) ; conduite d'un Hostile qui entre dans sa phase avec moins de 15 TU, à soumettre au propriétaire (dispense de la réserve, ou aucune action qui dépense des TU sauf le rechargement d'un chargeur vide, LF-3-A) ; à défaut de décision, tests limités à ce que les deux lectures partagent (aucun tir sous 15 TU ; rechargement d'un chargeur vide permis à partir de 12 TU, jamais en dessous). Toute autre exception doit être définie explicitement et validée par le propriétaire avant implémentation (IC-07-A). Les effets de la réserve sur le volume de feu des Hostiles sont des questions d'équilibrage à observer aux essais de T4a.
- **Chance des ripostes du Joueur** : l'afficher dans le journal ou non. Le Joueur connaît ses unités, aucune fuite n'est en cause ; c'est un choix de présentation (P5).
- **Ordre de restitution** quand plusieurs ripostes suivent un même déclencheur.

**Critères d'acceptation.** Ceux de la section 17 de `MEC-0008` (T4a), dont :
- P4 corrigé sur le scénario de combat ;
- déterminisme et rejeu ;
- performances mesurées ;
- relecture indépendante et tests d'acceptation par des agents distincts.

**Taille estimée** (étude, §4.5). Moyenne : moteur, 400 à 700 lignes avec leurs tests ; client, 200 à 300 lignes. Modification sensible (combat, perception, déterminisme).

**Conditions d'arrêt.**
- Un comportement que les règles ne fixent pas et qui change l'équilibrage (par exemple, une ambiguïté sur la part de TU de l'acteur).
- Un besoin d'exception à la réserve autre que celle de LF-3-A.
- Un besoin de modifier une règle de `MEC-0009` ou de `MEC-0010`.
- Un test existant qui ne peut rester valide qu'en l'affaiblissant.

## 5. Notes pour le lot P-2 (déclencheurs du penché)

Le mandat de P-2 reprend celui que prévoit `MEC-0010` et y ajoute les déclencheurs de riposte du penché (IC-02-A ; `MEC-0008`, M8-C18, paragraphe « Penché ») :
- **Déclenchent un contrôle, évalué après le mouvement :**
  - se pencher, se redresser et changer de côté ;
  - la rotation volontaire composée.
- **N'en déclenche pas :** la rotation simple.
- **Un contrôle par événement :**
  - un pas ou un changement de posture qui redresse implicitement : un seul contrôle, celui du pas ou de la posture ;
  - un tir avec rotation composée : un seul contrôle, après le tir.
- **Pas de découverte :** une action de penché qui fait découvrir un ennemi déclenche le contrôle (LF-1-A : « L'exemption du pas de découverte ne s'applique pas au penché. »).
- **Point à fixer par le mandat :** un pas qui redresse implicitement une unité penchée et lui fait découvrir un ennemi. Le registre l'exempte par déduction (« un contrôle par événement » : c'est un pas de découverte) ; on peut aussi y voir un redressement, que LF-1-A n'exempte pas. Lecture à confirmer par le mandat.
- **Réacteur penché :** il riposte depuis son œil penché, sans rotation.
- **Critères :** ceux de P-2 dans `MEC-0010` (critère « Événements » annoté) et dans `MEC-0008`, section 17.

## 6. Notes pour les lots suivants

- **T2** (après P-1 à P-4) :
  - marques de dernière position connue (M8-C17). Le mandat tranche : le sens de « voir la case vide », l'usage par l'IA, la conversion éventuelle d'une mémoire de phase échue en marque. Aucune divulgation d'une mort ou d'une inconscience non observée (IC-08-A) ;
  - ripostes des soldats aux marches Hostiles, sans replanification ;
  - réserve de M8-C22 dans les manœuvres ;
  - réexamen de l'intérêt tactique des tirs à faible probabilité (IC-10-A) ;
  - confirmation, ou non, de la reconduction des paramètres expérimentaux (IC-09-A) ;
  - P-5 de `MEC-0010`.
- **T3.** Portées efficaces par mode (RA-A4), avec les autres armes.
- **Suite de T4** (après l'essai de T2, CB1) :
  - caractéristique Réactions (RA-B4) : elle remplace ou complète la part de TU ;
  - surveillance active explicite (complément de RA-B7, IC-05-A) : riposte possible dès le pas de découverte ; commande, coût, durée et conditions à décider ;
  - réserve choisie par le Joueur.
- **Évolution future** (RA-D1). Vitesses d'animation indépendantes pour les unités du Joueur et les unités adverses. Aucun mandat ni échéance ; à reprendre quand T2 ou T4a animeront des actions adverses.
