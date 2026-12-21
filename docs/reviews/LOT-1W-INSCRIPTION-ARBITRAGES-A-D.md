# LOT-1W — Inscription des arbitrages du retour de réception de T1 (P1 à P6, RA-A1 à RA-D2)

## Résumé

Inscription documentaire préparée **localement**, sans push, à la demande du propriétaire du 21 décembre 2026 à 18:29:12 UTC : « Préparer localement l'inscription documentaire exhaustive de ces décisions, leurs conséquences sur les règles existantes, les critères d'acceptation et les mandats des futurs lots. »

- Trois messages du propriétaire du 21 décembre 2026 sont archivés et indexés.
- La fiche `MEC-0008` reçoit cinq sections nouvelles (13 à 17) :
  - la réception de T1 et les points P1 à P6 ;
  - les décisions RA-A1 à RA-D2 et leurs trois divergences avec l'étude ;
  - neuf règles nouvelles, M8-C15 à M8-C23, et trois invariants, M8-I06 à M8-I08 ;
  - les règles modifiées, les mécanismes provisoires, les exclusions et une évolution future ;
  - les tranches T1b et T4a, l'ordonnancement et les critères d'acceptation.
- 50 annotations conservent le texte historique : 33 dans `MEC-0008`, 5 dans `MEC-0007`, 3 dans `MEC-0006`, 8 dans `MEC-0010` et une dans l'en-tête du registre.
- Des projets de mandats non normatifs accompagnent l'inscription (`docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md`).

Rien n'est implémenté : ni moteur, ni client, ni tests, ni harnais. Les PR nº 49 et nº 50 restent en brouillon.

## Base, branche et publication

- **Branche locale** : `claude/lot-1w-inscription-arbitrages`. Elle n'est pas poussée.
- **Base** : tête de la PR nº 50, `da8268c1e43761ce2fbcd04d770c12ba42ae0927`, qui contient `MEC-0010` ; `origin/main` est à `6fd9e68`.
- **Pourquoi cette base** : l'inscription annote `MEC-0010`, absente de `main`, alors que la PR nº 49 ne touche pas le registre.
- **Publication** : elle demande une autorisation de push, et en pratique la fusion préalable de la PR nº 50. Il faudra aussi résoudre un conflit trivial sur `docs/mandates/README.md` avec la PR nº 49, en gardant toutes les lignes, comme entre les PR nº 49 et nº 50.

## Fichiers

| Fichier | Nature |
|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1W-RETOUR-RECEPTION-transcription.md` | nouveau : message du 21 décembre 2026, 15:09:21 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-PUBLICATION-RETOUR-RECEPTION-transcription.md` | nouveau : message de 16:20:14 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-VALIDATION-ARBITRAGES-A-D-transcription.md` | nouveau : message de 18:29:12 UTC |
| `docs/mandates/README.md` | trois lignes d'index, avec leur SHA-256 |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | `MEC-0008`, sections 13 à 17 ; annotations |
| `docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md` | nouveau, non normatif |
| `docs/reviews/LOT-1W-INSCRIPTION-ARBITRAGES-A-D.md` | le présent rapport |

L'étude `docs/reviews/LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md` (PR nº 49) n'est pas modifiée : les décisions prévalent sur ses recommandations.

## Ce qui est inscrit

| Décisions | Inscription dans `MEC-0008` |
|---|---|
| Réception 14/14, P1 à P6 | section 13 ; P6 lu comme une reconduction des paramètres pour les essais (section 7 annotée) |
| RA-A1 à RA-A4 (précision) | M8-C15, paramètres et table des chances (section 15) ; portées par mode en T3 (sections 16 et 17) |
| RA-B1 à RA-B9 (riposte) | tranche T4a : M8-C18 à M8-C22, M8-I07, M8-I08 ; dérogation à CB1 annotée |
| RA-C1 à RA-C4 et principes de la mémoire | M8-C16 (T1b), M8-C17 (T2), M8-I06 |
| RA-D1, RA-D2 | évolution future (section 16) ; M8-C23 (règle du client) |

## Divergences avec l'étude

Elles sont traitées dans la section 14, sous « Divergences avec les recommandations initiales de l'étude ». Trois écarts mineurs y sont aussi consignés : RA-B2 (le lot qui intégrera les déclencheurs du penché n'est pas fixé), RA-B9 (renouvellement déduit) et la lecture de P6.

- **RA-A3 (b)** : la précision est bornée à 100 avant le facteur d'exposition.
  - Une chance de 100 % exige donc une exposition de 18/18.
  - Les profils du scénario (Dextérité 2 et 3) gardent les chances de l'étude.
  - Exemple : Dextérité 6, tir visé à 3 cases et 15/18 donne 83 % au lieu de 100 %.
- **RA-B5 (b)** : les ripostes à 0 % sont exclues. L'option (b) de l'étude était un « seuil minimal pour l'IA » ; le message ne limite pas l'exclusion à l'IA, et le registre l'applique aux deux camps (déduit, soumis au propriétaire). Les tirs Hostiles à 0 % dans leur phase restent permis en T1 (P2).
- **Complément de RA-B7** : il réserve l'exception à une future surveillance active explicite. Une réserve de TU n'est pas une surveillance.

## Conséquences sur les règles existantes (annotations)

- **`MEC-0008`** :
  - en-tête, cellules Changement demandé, Décision du propriétaire, Périmètre autorisé, Éléments exclus et Tests de modification ;
  - section 1 ;
  - CB1, CB2, CB3, CB6 et CB7 ;
  - M8-C01, M8-C02, M8-C03, M8-C05, M8-C06, M8-C09, M8-C10, M8-C11 et M8-C12 ;
  - section 4, M8-I05, section 6 (introduction et première ligne du tableau) ;
  - section 7 (deux annotations), section 8 (dernière ligne), section 9 (trois puces), section 11 et section 12.
- **`MEC-0007`** : B3, M7-C08, M7-C09, section 5 (Maintenus) et section 7.
- **`MEC-0006`** : M6-C14, section 9 et section 10 (Disparition sans trace).
- **`MEC-0010`** : PA-17, M10-C06, M10-C09, M10-C11, M10-C12, section 7, section 8 et critère « Événements » de P-2.
- **En-tête du registre** : extension du périmètre de `MEC-0008`.

La cellule « Décision du propriétaire » de `MEC-0008` ne contient aucun des deux mots que refuse le contrôle de traçabilité, et la fiche reste reconnue « acceptée » (voir Vérifications). `État d'implémentation` n'est pas modifié : il le sera après la fusion de T1 (section 12).

## Déductions à valider

Elles sont marquées « (déduit) » dans le registre. Ce sont des lectures, non des décisions. Celles qui touchent le périmètre ou le jeu sont reprises dans les points soumis.

1. Toutes les règles nouvelles, M8-C23 comprise, valent dans les seuls scénarios de combat (section 16). RA-D2 ne restreint pas M8-C23 : son extension à la relecture des autres scénarios est soumise.
2. P6 vaut décision de reconduction des paramètres pour les essais de T2, et couvre aussi T1b et T4a (section 13 ; l'étude lisait « à confirmer dans son mandat »).
3. Exclusion des ripostes à 0 % pour les deux camps (RA-B5 ; l'option (b) de l'étude visait l'IA).
4. Pas de découverte : il couvre le dernier pas d'une marche. Il ne couvre ni un changement de posture, ni un tir, ni un rechargement qui font découvrir un ennemi (M8-C18).
5. Les ripostes sont automatiques pour les deux camps, sans commande pour les ordonner ni les empêcher en T4a (M8-C19).
6. Un réacteur ne pivote pas et ne change pas de posture (M8-C19) ; un réacteur penché tire depuis son œil penché (`MEC-0010` annotée).
7. Une nouvelle vérification précède chaque riposte ; les ripostes restantes n'ont pas lieu si l'acteur meurt (M8-C20).
8. Réserve des Hostiles : elle ne s'impose pas quand leurs TU, au début de l'activation, n'y suffisent pas ; un rechargement sans lequel aucune riposte n'est possible ne lui est pas contraire (M8-C22).
9. La mémoire de phase ne concerne que les ennemis conscients ; celle des Neutres n'est pas décidée (M8-C16).
10. L'état mémorisé est l'état réel tant qu'aucune règle ne permet à un ennemi de changer d'état pendant la phase de l'observateur. Une future règle qui le permettrait exigerait de réexaminer M8-C16.
11. La mémoire de phase n'est pas une « mémoire d'unité » au sens de B-2 et de M6-C15, qui restent vraies (M8-C16).
12. Forme du profil de distance : valeur avant le premier point, profil sans point nul (M8-C15, à confirmer par le mandat de T1b).

## Points d'attention du propriétaire (16:20:14 UTC)

| Point | Traitement |
|---|---|
| Valeurs de précision et conditions de 100 % | M8-C15 ; tables et conditions de la section 15 (distances limites par Dextérité) |
| Caractéristique Réactions et calcul de l'initiative | M8-C20 (part de TU, provisoire) ; CB2 et M8-C01 annotées ; suite de T4 |
| Compatibilité de T4a avec la prise d'angle | M8-C18 (penché sans déclencheur), `MEC-0010` annotée (M10-C06, M10-C11, sections 7 et 8) |
| Mémoire, visibilité et ciblage | M8-C16 (source, ciblage, ce qu'elle ne permet pas), M8-C17 |
| Absence de suivi omniscient | M8-C16, M8-C17, M8-I06 ; critères à tests jumeaux (section 17) |
| Commandes pendant les animations | M8-C23 ; évolution future RA-D1 |

## Points soumis au propriétaire

1. **Ordonnancement** : place de T1b, et place de T4a par rapport aux lots P-1 à P-4.
   - Recommandation de l'étude : T1b, T4a, P-1 à P-4, puis T2.
   - Variante : P-1 à P-4, T4a, puis T2.
2. **Déclencheurs du penché** : leur liste définitive (orientation de PA-17) et le lot qui les intégrera (P-2 si T4a le précède, ou plus tard).
3. **Portée de l'exclusion des ripostes à 0 %** : les deux camps (lecture inscrite) ou les seuls Hostiles (lettre de l'option (b) de l'étude).
4. **Portée de M8-C23** : scénarios de combat (inscrit) ou toute relecture du client.
5. **Déductions de jeu 4, 5, 8 et 9** : pas de découverte limité au pas ; ripostes automatiques ; exception de la réserve ; mémoire limitée aux ennemis.
6. **Lecture de P6** et **place du réexamen de P2** (« ultérieurement » ; l'étude le propose avec l'IA de T2).
7. **Noms de travail** T1b et T4a : regroupement de T1b proposé par l'étude (§9).
8. **Ordre de publication** : fusion de la PR nº 49, puis de la PR nº 50, puis push et PR de la présente branche.

## Vérifications

- **Contrôle de traçabilité** : `bash scripts/harness/check-simulation-trace.sh origin/claude/lot-1w-t1-combat <description>`, avec une description d'essai par fiche. La base choisie fait voir des fichiers de simulation modifiés, ce qui force la lecture de la fiche. Résultat pour `MEC-0006` à `MEC-0010`, après corrections : « Déclaration MEC-00NN reconnue (fiche présente, décision « acceptée ») », code de sortie 0.
- **Harnais** : `bash scripts/harness/test-hooks.sh` : « 75 tests, 0 échec(s) ».
- **Transcriptions** : SHA-256 recalculés, identiques à l'index. L'horodatage du nouvel essai cité par l'index (15:31:30 UTC) a été vérifié sur le message du propriétaire.
- **Diff** : limité à `docs/` ; le registre ne reçoit que des insertions.
- **Relecture indépendante** : agent distinct du rédacteur, en lecture seule. Verdict : « conforme avec réserves ».
  - Vérifié exact par le relecteur : chiffres (table des chances, seuils de 100 %), citations mot pour mot, texte historique intact, comptes d'annotations, contrôle de traçabilité, avec un sabotage détecté.
  - Deux constats majeurs, corrigés : M8-C23 contredisait M8-I01 (portée ramenée aux scénarios de combat, extension soumise) ; la divergence RA-B5 était exposée sans le contenu de l'option (b) (complétée, portée soumise).
  - Douze constats mineurs, corrigés : lecture de P6 et réexamen de P2 ; sources des déductions ; tension interne de M8-C22 ; annotations manquantes (section 6, critère de P-2 de `MEC-0010`) ; portée de la notation « riposte » ; ajouts non marqués ; projets de mandats ; présentation de T1b comme proposition ; phrases ambiguës.
- **Non exécuté** : compilation, tests, formatage et contrôle fumée, sans objet faute de code modifié ; CI, faute de push.

## Limites

- Les transcriptions recopient les messages tels qu'affichés dans la conversation. Leur identité avec un fichier original n'est pas vérifiée.
- Les noms T1b et T4a, l'ordonnancement et les déductions listées restent soumis au propriétaire.
- Les projets de mandats ne sont pas des mandats.
