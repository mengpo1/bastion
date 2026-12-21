# LOT-1W — Inscription des arbitrages du retour de réception de T1 (P1 à P6, RA-A1 à RA-D2, IC-01 à IC-11)

## Résumé

Inscription documentaire préparée **localement**, sans push ni PR, en deux temps, à la demande du propriétaire du 21 décembre 2026 :
- **18:29:12 UTC** : « Préparer localement l'inscription documentaire exhaustive de ces décisions, leurs conséquences sur les règles existantes, les critères d'acceptation et les mandats des futurs lots. » Commit local `d0d4d061b92597d350e18d7783c1475a439bd30e`.
- **20:13:03 UTC** : « Inscrire les arbitrages complémentaires dans les documents normatifs. » (IC-01 à IC-11). Commit local final : voir le bilan de fin de lot (un rapport ne peut pas citer le SHA du commit qui le contient).

Contenu :
- Quatre messages du propriétaire du 21 décembre 2026 sont archivés et indexés.
- La fiche `MEC-0008` reçoit cinq sections nouvelles (13 à 17) :
  - la réception de T1 et les points P1 à P6 ;
  - les décisions RA-A1 à RA-D2, leurs divergences avec l'étude et les décisions complémentaires IC-01 à IC-11 ;
  - neuf règles nouvelles, M8-C15 à M8-C23, et trois invariants, M8-I06 à M8-I08 ;
  - les règles modifiées, les mécanismes provisoires, les exclusions et une évolution future ;
  - les tranches T1b et T4a, l'ordonnancement décidé et les critères d'acceptation.
- 60 annotations conservent le texte historique : 36 dans `MEC-0008`, 12 dans `MEC-0010`, 6 dans `MEC-0007`, 4 dans `MEC-0006`, une dans `MEC-0009` et une dans l'en-tête du registre.
- Des projets de mandats non normatifs accompagnent l'inscription (`docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md`).

Rien n'est implémenté : ni moteur, ni client, ni tests, ni harnais. Les PR nº 49 et nº 50 restent en brouillon. T1b, T4a, P-1 et T2 ne sont pas lancés.

## Base, branche et publication

- **Branche locale** : `claude/lot-1w-inscription-arbitrages`. Elle n'est pas poussée.
- **Base** : tête de la PR nº 50, `da8268c1e43761ce2fbcd04d770c12ba42ae0927`, qui contient `MEC-0010` ; `origin/main` est à `6fd9e68`.
- **Pourquoi cette base** : l'inscription annote `MEC-0010`, absente de `main`, alors que la PR nº 49 ne touche pas le registre.
- **Publication** : elle demande une autorisation de push et de PR, et en pratique la fusion préalable des PR nº 49 et nº 50. Il faudra aussi résoudre un conflit trivial sur `docs/mandates/README.md` avec la PR nº 49, en gardant toutes les lignes.
- **Mise à jour du 20:13** : les sections 13 à 17 et leurs annotations, non publiées, sont mises à jour en place, comme l'avait été `MEC-0008` par le mandat LOT-1V v1.1 ; leur version antérieure reste dans le commit `d0d4d06`. Le texte historique antérieur à cette inscription n'est jamais modifié.

## Fichiers

| Fichier | Nature |
|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1W-RETOUR-RECEPTION-transcription.md` | message du 21 décembre 2026, 15:09:21 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-PUBLICATION-RETOUR-RECEPTION-transcription.md` | message de 16:20:14 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-VALIDATION-ARBITRAGES-A-D-transcription.md` | message de 18:29:12 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-ARBITRAGES-COMPLEMENTAIRES-transcription.md` | message de 20:13:03 UTC |
| `docs/mandates/README.md` | quatre lignes d'index, avec leur SHA-256 |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | `MEC-0008`, sections 13 à 17 ; annotations |
| `docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md` | projets de mandats, non normatifs |
| `docs/reviews/LOT-1W-INSCRIPTION-ARBITRAGES-A-D.md` | le présent rapport |

L'étude `docs/reviews/LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md` (PR nº 49) n'est pas modifiée : les décisions prévalent sur ses recommandations.

## Ce qui est inscrit

| Décisions | Inscription dans `MEC-0008` |
|---|---|
| Réception 14/14, P1 à P6 | section 13 |
| RA-A1 à RA-A4 (précision) | M8-C15, paramètres et table des chances (section 15) ; portées par mode en T3 |
| RA-B1 à RA-B9 (riposte) | tranche T4a : M8-C18 à M8-C22, M8-I07, M8-I08 ; dérogation à CB1 |
| RA-C1 à RA-C4 et principes de la mémoire | M8-C16 (T1b), M8-C17 (T2), M8-I06 |
| RA-D1, RA-D2 | évolution future (section 16) ; M8-C23 (règle du client) |
| IC-01 à IC-11 | tableau de la section 14 ; voir ci-dessous |

## Arbitrages complémentaires IC-01 à IC-11 (20:13:03 UTC)

| Décision | Inscription |
|---|---|
| IC-01-A — ordonnancement T1b, T4a, P-1 à P-4, puis T2 avec P-5 et C2 | section 17 ; annotations de CB1, de la section 12 et de `MEC-0010` (section 8, ligne P-2) |
| IC-02-A — déclencheurs du penché en P-2, rotation simple exclue, sans double déclenchement | M8-C18, paragraphe « Penché » ; critères de P-2 (section 17 et `MEC-0010`) ; PA-16, PA-17, M10-C06, M10-C11, section 7 de `MEC-0010` annotés |
| IC-03-A — ripostes automatiques à 0 % exclues pour les deux camps | M8-C19 (condition 6) ; divergence RA-B5 |
| IC-04-B — M8-C23 dans toutes les relectures du client, avec non-régression | M8-C23 ; annotations de M8-I01, de la section 9, de M10-I01 et des tests de référence de `MEC-0006` à `MEC-0010` ; critères de T1b, dont l'adaptation des attendus existants sur les entrées pendant une relecture |
| IC-05-A — absence de riposte limitée au pas de découverte | M8-C18 (pas de découverte) : seul le pas est exempté ; un changement de posture, un tir, un rechargement et, à partir de P-2, une action de penché qui font découvrir un ennemi déclenchent le contrôle |
| IC-06-A — ripostes automatiques pour les deux camps | M8-C19 |
| IC-07-A — réserve des Hostiles lorsque possible, aucune exception volontaire sans définition et validation préalables | M8-C22 (voir la section suivante) |
| IC-08-A — mémoire des ennemis observés conscients, sans divulgation d'une mort ou d'une inconscience non observée | M8-C16 (source et fin), M8-C17 |
| IC-09-A — paramètres conservés hors précision, reconduction en T2 à confirmer dans son mandat | section 13 (P6), annotation de la section 7, section 17 |
| IC-10-A — réexamen des tirs à faible probabilité lors de T2 | section 13 (P2), annotation de M8-C10, section 17 |
| IC-11-A — appellations T1b et T4a conservées | notation de la section 14 ; en-têtes |

**Correspondance avec l'inscription précédente.** Les libellés IC-01 à IC-11 n'apparaissent pas dans le commit `d0d4d06`. Ils désignent, par leur contenu, les points soumis et les déductions de son rapport, que reprenait aussi le bilan de fin de lot du même soir (« Points à trancher » 1 à 8). Correspondance établie par le contenu (déduit) ; les options non retenues ne figurent pas dans le dépôt.

| Décision | Point du rapport de `d0d4d06` |
|---|---|
| IC-01 | point soumis 1 : « Ordonnancement : place de T1b, et place de T4a par rapport aux lots P-1 à P-4 » |
| IC-02 | point soumis 2 : « Déclencheurs du penché : leur liste définitive (orientation de PA-17) et le lot qui les intégrera » |
| IC-03 | point soumis 3 : « Portée de l'exclusion des ripostes à 0 % : les deux camps (lecture inscrite) ou les seuls Hostiles » |
| IC-04 | point soumis 4 : « Portée de M8-C23 : scénarios de combat (inscrit) ou toute relecture du client » ; l'option B est la seconde |
| IC-05 | déduction 4 : « Pas de découverte : il couvre le dernier pas d'une marche. Il ne couvre ni un changement de posture, ni un tir, ni un rechargement qui font découvrir un ennemi » |
| IC-06 | déduction 5 : « Les ripostes sont automatiques pour les deux camps » |
| IC-07 | déduction 8 : réserve des Hostiles et son exception (voir la section suivante) |
| IC-08 | déductions 9 et 10 : mémoire limitée aux ennemis conscients ; état mémorisé |
| IC-09 | point soumis 6, première partie : « Lecture de P6 » |
| IC-10 | point soumis 6, seconde partie : « place du réexamen de P2 » |
| IC-11 | point soumis 7 : « Noms de travail T1b et T4a » |

Le point soumis 8 (ordre de publication) n'a pas reçu de décision ; il reste soumis.

## Exception à la réserve de TU : texte inscrit en `d0d4d06`, et texte actuel

**Texte exact inscrit dans `d0d4d06`** (M8-C22, `docs/gameplay/GAMEPLAY-DECISIONS.md`, ligne 1719 de ce commit) :

> Le contrôleur Hostile (M8-C10, et M8-C11 en T2) garde, lorsque c'est possible, les TU d'un tir instantané de son arme pour la riposte : il ne dépense pas ces TU quand une autre conduite le permet. Déduit de « lorsque possible » : la réserve ne s'impose pas à un Hostile dont les TU, au début de son activation, n'y suffisent pas ; un rechargement sans lequel aucune riposte n'est possible (chargeur vide) n'est pas contraire à la réserve. Les modalités, dont le choix entre tir visé et tir instantané sous cette contrainte et la place d'un rechargement, sont fixées par le mandat de T4a sous ce principe.

Le rapport de `d0d4d06` la résumait ainsi (déduction 8) : « Réserve des Hostiles : elle ne s'impose pas quand leurs TU, au début de l'activation, n'y suffisent pas ; un rechargement sans lequel aucune riposte n'est possible ne lui est pas contraire (M8-C22). »

Ce texte contenait donc deux cas :
- **Hostile dont les TU n'atteignent pas le coût d'un tir instantané** (15 TU). Ce n'est pas une exception : la réserve n'y est pas possible. Le texte actuel le garde comme lecture de « lorsque possible », marquée « (déduit) ».
- **Rechargement d'un chargeur vide qui entame la réserve.** C'est une exception volontaire. Exemple : un Hostile à 20 TU, chargeur vide, recharge pour 12 TU et descend à 8 TU. Conformément à IC-07-A, elle est **retirée** du texte normatif. Le mandat de T4a pourra la proposer, définie explicitement, à la validation du propriétaire.

**Texte actuel** (M8-C22) :

> Le contrôleur Hostile (M8-C10, et M8-C11 en T2) garde, lorsque c'est possible, les TU d'un tir instantané de son arme pour la riposte (RA-B6 ; IC-07-A : « maintien de la réserve de TU des Hostiles lorsque possible ») : il ne commence aucune action dont le coût le laisserait au-dessous de ce coût. La réserve est possible quand les TU de l'Hostile atteignent ce coût ; sinon elle ne peut être gardée (lecture de « lorsque possible », déduit). **Aucune exception volontaire** : « Toute exception volontaire nécessite une définition explicite et une validation préalable. » (IC-07-A). Le mandat de T4a fixe, sous cette règle, le choix entre tir visé et tir instantané ; toute dérogation qu'il proposerait, par exemple un rechargement d'un chargeur vide qui entamerait la réserve, est soumise au propriétaire avant implémentation.

**Clause principale reformulée, à confirmer.** Le texte de `d0d4d06` disait « il ne dépense pas ces TU quand une autre conduite le permet » ; le texte actuel dit « il ne commence aucune action dont le coût le laisserait au-dessous de ce coût ». La nouvelle formulation est une lecture stricte de « maintien de la réserve […] lorsque possible » : l'ancienne laissait indéterminé ce qu'est « une autre conduite ». Effet, avec les paramètres de la section 7 (tir instantané 15 TU, tir visé 24 TU) : pendant sa propre phase, un Hostile ne tire en tir instantané que s'il a au moins 30 TU, et en tir visé qu'à partir de 39 TU. Avec 15 à 29 TU, il garde sa réserve et ne tire plus pendant sa phase. C'est le prix voulu de la réserve, mais cela réduit le feu des Hostiles pendant leur phase par rapport à T1. Le point est soumis ci-dessous.

## Mention « sabotage du contrôle CI détecté » : clarification

**Où figurait la mention.**
- Rapport de `d0d4d06`, section « Vérifications » : « contrôle de traçabilité, avec un sabotage détecté ».
- Bilan de fin de lot transmis le même soir : « sabotage du contrôle CI détecté ».

**Ce qu'elle désigne.** Il s'agit bien d'un **test volontaire du harnais**, plus exactement d'un test de mutation de l'**entrée** du contrôle `scripts/harness/check-simulation-trace.sh` : c'est une copie du registre qui a été modifiée, pas le script. Le mot « sabotage » était impropre.

- **Qui et où** : le relecteur indépendant, sur une copie jetable du registre, hors du dépôt (`/tmp/rev-scripts/`).
- **Ce qu'il a fait** : il a ajouté « RA-A4 reportée » en fin de cellule « Décision du propriétaire » de `MEC-0008`, puis lancé le script sur cette copie.
- **Résultat** : échec (code 1), puis réussite après restauration (code 0).
- **Ce que cela prouve** : le contrôle détecte bien une décision qui n'est pas « acceptée ».
- **Ce que le test n'a pas fait** : il n'a ni modifié, ni neutralisé, ni contourné le harnais ; il n'a touché ni la CI ni GitHub.

**Refait deux fois pour la présente inscription**, chaque fois sur une copie jetable, supprimée ensuite :
- par le coordinateur, sur un worktree au commit `d0d4d06` : avant mutation, code 0 ; après mutation, code 1, avec « Traçabilité simulation : MEC-0008 : la décision du propriétaire n'est pas « acceptée ». » ; après restauration, code 0 ;
- par le contre-relecteur, sur un dépôt jetable portant l'état final : codes 0, puis 1, puis 0.

`scripts/`, `.github/`, `.claude/` et `CLAUDE.md` sont identiques à la base, de même que `src/` et `tests/`.

## Divergences avec l'étude

Elles sont traitées dans la section 14, sous « Divergences avec les recommandations initiales de l'étude ».
- **RA-A3 (b)** : la précision est bornée à 100 avant le facteur d'exposition.
  - Une chance de 100 % exige donc une exposition de 18/18.
  - Les profils du scénario (Dextérité 2 et 3) gardent les chances de l'étude.
  - Exemple : Dextérité 6, tir visé à 3 cases et 15/18 donne 83 % au lieu de 100 %.
- **RA-B5 (b)** : les ripostes à 0 % sont exclues pour les deux camps (IC-03-A), et non pour la seule IA comme le prévoyait l'option (b) de l'étude.
- **Complément de RA-B7** : l'exception est réservée à une future surveillance active explicite ; une réserve de TU n'est pas une surveillance. L'absence de riposte ne vaut que pour le pas de découverte (IC-05-A).
- **Écarts mineurs** :
  - RA-B2 : le lot d'intégration n'était pas fixé, puis IC-02-A le fixe en P-2 ;
  - RA-B9 : le renouvellement de la révélation est déduit ;
  - P6 : IC-09-A retient la lecture de l'étude.

## Conséquences sur les règles existantes (annotations)

- **`MEC-0008`** (36) :
  - en-tête ;
  - cellules Changement demandé, Décision du propriétaire, Périmètre autorisé, Éléments exclus, Tests de référence et Tests de modification ;
  - section 1 ;
  - CB1, CB2, CB3, CB6 et CB7 ;
  - M8-C01, M8-C02, M8-C03, M8-C05, M8-C06, M8-C09, M8-C10, M8-C11 et M8-C12 ;
  - section 4, M8-I01, M8-I05, section 6 (introduction et première ligne) ;
  - section 7 (deux annotations), section 8 (dernière ligne), section 9 (quatre puces), section 11 et section 12.
- **`MEC-0010`** (12) :
  - tests de référence ; PA-16 et PA-17 ;
  - M10-C06, M10-C09, M10-C11, M10-C12 et M10-I01 ;
  - section 7 ; section 8 (ligne P-2 et ordonnancement) ; critère « Événements » de P-2.
- **`MEC-0007`** (6) : tests de référence, B3, M7-C08, M7-C09, section 5 (Maintenus) et section 7.
- **`MEC-0006`** (4) : tests de référence, M6-C14, section 9 et section 10 (Disparition sans trace).
- **`MEC-0009`** (1) : tests de référence.
- **En-tête du registre** (1).

Les annotations des tests de référence de `MEC-0006`, `MEC-0007`, `MEC-0009` et `MEC-0010` sont nouvelles : ces fiches citent les scénarios Godot comme références de non-régression, et M8-C23 change, dans tous ces scénarios, l'effet d'une entrée pendant une relecture (IC-04-B).

La cellule « Décision du propriétaire » de `MEC-0008` ne contient aucun des deux mots que refuse le contrôle de traçabilité ; la fiche reste reconnue « acceptée ». `État d'implémentation` n'est pas modifié : il le sera après la fusion de T1 (section 12).

## Déductions restantes

Elles sont marquées « (déduit) » dans le registre. Ce sont des lectures, non des décisions ; IC-03, IC-04, IC-05, IC-06, IC-08, IC-09 et IC-11 ont tranché les autres.
1. Un contrôle par événement, appliqué aux cas suivants (IC-02-A) :
   - le redressement implicite d'un pas ou d'un changement de posture fait partie de cette action ;
   - la rotation de tir composée fait partie du tir.
2. Une action de penché qui fait découvrir un ennemi déclenche le contrôle, l'exemption ne valant que pour le pas (IC-05-A).
3. Réserve : elle n'est pas possible quand les TU de l'Hostile n'atteignent pas le coût d'un tir instantané (M8-C22).
4. Mémoire : les Neutres n'en relèvent pas. Une mort non observée ne peut pas se produire dans T1b, T4a et T2 ; une règle future qui la rendrait possible devra fixer la réponse à un tir visant l'unité concernée (M8-C16).
5. Un réacteur ne pivote pas et ne change pas de posture (M8-C19) ; un réacteur penché tire depuis son œil penché.
6. Une nouvelle vérification précède chaque riposte ; les ripostes restantes n'ont pas lieu si l'acteur meurt (M8-C20).
7. L'état mémorisé est l'état réel tant qu'aucune règle ne permet à un ennemi de changer d'état pendant la phase de l'observateur.
8. La mémoire de phase n'est pas une « mémoire d'unité » au sens de B-2 et de M6-C15.
9. Forme du profil de distance : valeur avant le premier point, profil sans point nul (à confirmer par le mandat de T1b).
10. Relecture (M8-C23) : RA-D2 ne vise que les touches de commande et les clics sur le plateau. La touche Alt, la molette, les gestes et le survol restent sans effet sur la relecture ; un clic sur un bouton de l'interface la termine sans autre effet ni message, comme aujourd'hui.

## Points d'attention du propriétaire (16:20:14 UTC)

| Point | Traitement |
|---|---|
| Valeurs de précision et conditions de 100 % | M8-C15 ; tables et conditions de la section 15 |
| Caractéristique Réactions et calcul de l'initiative | M8-C20 (part de TU, provisoire) ; CB2 et M8-C01 annotées ; suite de T4 |
| Compatibilité de T4a avec la prise d'angle | M8-C18 (« Penché », IC-02-A) ; `MEC-0010` annotée |
| Mémoire, visibilité et ciblage | M8-C16, M8-C17 |
| Absence de suivi omniscient | M8-C16, M8-C17, M8-I06 ; tests jumeaux (section 17) |
| Commandes pendant les animations | M8-C23 (toutes les relectures, IC-04-B) ; évolution future RA-D1 |

## Points soumis au propriétaire

1. **Déductions 1 à 4** ci-dessus, qui touchent le jeu.
2. **Clause principale de M8-C22** : la lecture stricte de la réserve (aucune action qui laisserait l'Hostile sous le coût d'un tir instantané, donc plus de tir pendant sa phase entre 15 et 29 TU) est à confirmer.
3. **Exception éventuelle à la réserve** (rechargement d'un chargeur vide) : à définir par le mandat de T4a, puis à valider avant implémentation.
4. **Clic sur un bouton de l'interface pendant une relecture** (déduction 10) : le garder tel qu'aujourd'hui, ou lui étendre le signalement du clic sur le plateau.
5. **Ordre de publication** : fusion de la PR nº 49, puis de la PR nº 50, puis push et PR de la présente branche, chacun sur autorisation distincte.

## Vérifications

- **Contrôle de traçabilité** : `bash scripts/harness/check-simulation-trace.sh origin/claude/lot-1w-t1-combat <description>`, avec une description d'essai par fiche. La base choisie fait voir des fichiers de simulation modifiés, ce qui force la lecture de la fiche. Résultat pour `MEC-0006` à `MEC-0010` : « Déclaration MEC-00NN reconnue (fiche présente, décision « acceptée ») », code de sortie 0.
- **Test de mutation de ce contrôle** : voir la clarification ci-dessus.
- **Harnais** : `bash scripts/harness/test-hooks.sh` : « 75 tests, 0 échec(s) ».
- **Transcriptions** : SHA-256 recalculés, identiques à l'index. L'horodatage du nouvel essai cité par l'index (15:31:30 UTC) a été vérifié sur le message du propriétaire.
- **Préservation** : par rapport à la base `da8268c`, le registre ne reçoit que des insertions (comparaison caractère par caractère, 0 écart). Les seuls textes réécrits sont ceux de la présente inscription, non publiés.
- **Absence de modification fonctionnelle** : le diff est limité à `docs/`. `src/`, `tests/`, `scripts/`, `.github/`, `.claude/` et `CLAUDE.md` sont inchangés.
- **Relectures indépendantes** (agents distincts du rédacteur, en lecture seule) :
  - première relecture, avant `d0d4d06` : « conforme avec réserves » ; deux constats majeurs et douze mineurs, tous corrigés ;
  - contre-relecture des arbitrages complémentaires : « non conforme en l'état », pour un constat majeur ; cinq mineurs et quatre remarques. Le majeur : le critère de non-régression de T1b interdisait d'adapter les attendus existants que M8-C23 change, alors que le contrôle fumée en contient (touche T pendant une relecture). Les mineurs : clics d'interface et touche Alt dans M8-C23 ; ligne de la section 16 contraire à IC-09-A ; « mort » au lieu de « mort observée » dans deux annotations ; deux déductions non marquées ; correspondance des libellés IC non archivée. Les remarques : formulation sur le pas de découverte, clause principale de M8-C22, clarification du « sabotage », tests de référence non annotés et renvoi à un commit local. Tous les constats sont traités et les contrôles ci-dessus ont été refaits après les corrections ; les corrections elles-mêmes n'ont pas été relues par un second agent.
- **Non exécuté** : compilation, tests, formatage et contrôle fumée, sans objet faute de code modifié ; CI, faute de push.

## Limites

- Les transcriptions recopient les messages tels qu'affichés dans la conversation. Leur identité avec un fichier original n'est pas vérifiée.
- Les projets de mandats ne sont pas des mandats.
