# Rapport — Inscription documentaire de la prise d'angle (`MEC-0010`)

**Mandat :** message du propriétaire du 15 décembre 2026 à 06:43:24 UTC, « BASTION — Validation de l'étude et mandat d'inscription documentaire » (`docs/mandates/BASTION-MANDAT-PRISE-ANGLE-VALIDATION-INSCRIPTION-transcription.md`).

**Branche et PR :** `claude/project-thread-rgeg4t`, PR nº 50 en brouillon.

**Nature du lot :** purement documentaire. Aucune modification du moteur, du client, des tests, du harnais ni de `CLAUDE.md`. Aucune fusion, ni T2 ni T4.

## 1. Résumé

L'étude « Prise d'angle et exposition tactique », version 2, est acceptée, et ses décisions sont inscrites au registre :

- **Fiche dédiée.** `MEC-0010`, « Prise d'angle et exposition tactique », `MODIFICATION-VALIDEE`, avec la décision « acceptée » du 15 décembre 2026. Elle comprend :
  - 12 règles, M10-C01 à M10-C12 ;
  - 6 invariants ;
  - les paramètres initiaux de l'incrément ;
  - le tableau des règles modifiées ;
  - les exclusions, les lots P-1 à P-5 et leurs critères d'acceptation.
- **Annotations de renvoi** sur les règles touchées de `MEC-0007` à `MEC-0009`. Elles ne recopient aucune règle, pour éviter toute duplication normative.
- **Plan d'implémentation non normatif.** Il couvre les contrats, la stratégie de tests indépendants et de non-régression, la matrice de traçabilité et la réception de T1.

## 2. Documents et contrats modifiés

| Fichier | Modification |
|---|---|
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | nouvelle fiche `MEC-0010` ; annotations datées du 15 décembre 2026, voir le détail ci-dessous |
| `docs/reviews/PRISE-ANGLE-PLAN-IMPLEMENTATION.md` | nouveau : prérequis de P-1, contrats P-1 à P-5, stratégie de tests, matrice de traçabilité, interactions, réception de T1 |
| `docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION.md` | statut « acceptée » ajouté en tête ; le contenu est inchangé |
| `docs/mandates/BASTION-MANDAT-PRISE-ANGLE-VALIDATION-INSCRIPTION-transcription.md` et `docs/mandates/README.md` | archivage et index, avec SHA-256 |
| `docs/reviews/PRISE-ANGLE-INSCRIPTION-MEC-0010.md` | le présent rapport |

**Annotations portées dans `GAMEPLAY-DECISIONS.md` :**

- `MEC-0007` : M7-C01, M7-C02, M7-C03, M7-C04, M7-C09 ;
- `MEC-0008` : M8-C03, M8-C04, M8-C06, M8-C08, M8-C09, M8-C11, M8-C12, M8-C14 ;
- `MEC-0009` : M9-C01 ;
- la puce « Tranches » de `MEC-0008` §12 ;
- l'en-tête du registre.

**Feuille de route.** Le dépôt n'a pas de fichier de feuille de route : elle vit dans les fiches. L'ordonnancement est donné par `MEC-0010` §8 :

1. réception de T1 ;
2. lots P-1 à P-4 ;
3. validation manuelle du penché ;
4. T2 avec le lot P-5 ;
5. T3, T4 et U3, après l'essai du premier affrontement complet.

Cet ordre est rappelé en annotation à `MEC-0008` §12. Le registre technique `docs/decisions/` n'est pas modifié : les six conditions validées sont des critères de la fiche.

## 3. Traçabilité des arbitrages

La matrice complète est au §4 du plan. En résumé :

- **Inscrits dans `MEC-0010`, section 2** : PA-1 à PA-16, PA-18 et PA-19, ainsi que C1 à C6.
- **PA-17** : sa décision définitive est renvoyée au mandat de T4. Seuls les événements de M10-C11 (C4) sont exigés.
- **PA-19** : il est inscrit avec la réserve du propriétaire sur le cloisonnement (M10-C09, M10-I05).
- **Valeurs** : elles sont inscrites comme paramètres initiaux, conformément au §2 du message.

## 4. Vérifications

| Contrôle | Résultat |
|---|---|
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec, code 0 |
| `bash scripts/harness/check-simulation-trace.sh origin/main` | « Aucun fichier de src/Bastion.Simulation/ modifié : aucune déclaration requise », code 0 |
| Logique CI de la cellule « Décision du propriétaire », rejouée sur `MEC-0007` à `MEC-0010` | commence par « acceptée », ne contient ni « reportée » ni « refusée » |
| Texte historique du registre | aucun mot supprimé (`git diff --word-diff`, constat du relecteur) |
| Périmètre | aucun fichier modifié dans `src/`, `tests/`, le harnais, `CLAUDE.md`, `docs/decisions/` ni `docs/references/` |

Les résultats de la CI de la PR nº 50 sont donnés dans le bilan de publication, après exécution.

## 5. Relecture indépendante

Un agent distinct du rédacteur a relu l'ensemble. Verdict : **conforme avec réserves**, 13 constats dont 2 majeurs et aucun bloquant. Le relecteur juge fidèles la transcription de PA-1 à PA-19 et de C1 à C6 et les valeurs de la section 5 ; il n'a trouvé aucune valeur inventée.

| # | Gravité | Constat | Traitement |
|---|---|---|---|
| RI-01 | majeur | M8-C11 (candidats et départage de l'IA de T2) modifiée par M10-C10 sans annotation | corrigé : M8-C11 ajoutée aux §1 et §6, et annotée |
| RI-02 | majeur | le plan affirmait qu'il n'y avait aucun recouvrement avec la PR nº 49 ; un conflit existe dans `docs/mandates/README.md` | corrigé : conflit trivial décrit, avec l'ordre de résolution (§6 du plan) |
| RI-03 | mineur | « deux tiers » écrit comme règle alors que c'est un paramètre de profil ; « tranches qui atteignent » ambigu | corrigé : le bas de la partie haute et le décalage sont fixés par le profil ; les points se comptent par leur hauteur |
| RI-04 | mineur | « touches lues par leur position » : contraire à la convention du client (les lettres y sont lues par leur libellé) | corrigé : le mode de lecture est renvoyé au mandat de P-3 |
| RI-05 | mineur | « événement public » ambigu face au cloisonnement | corrigé : l'événement est interne, et n'est exposé qu'à travers la connaissance du camp ; il est ajouté aux tests jumeaux |
| RI-06 | mineur | renvois incomplets (M8-C03, M9-C01, M8-C08) | corrigé ; M8-C08 est annotée |
| RI-07 | mineur | le nouveau penché de la rotation composée pouvait sembler payant | corrigé : seule la place est contrôlée, sans TU propre |
| RI-08 | mineur | plan : refus de profil non décidé ; géométrie des unités connues ; amplitude d'un ennemi pour l'IA | corrigé : critère de test, sans refus ; géométrie à publier dans `KnownUnit` ; question renvoyée au mandat de T2 |
| RI-09 | mineur | C3 : paires ou triplets d'états ; dépendance aux paramètres | corrigé : triplets ; vérification refaite à chaque modification de coûts |
| RI-10 | remarque | « exigence satisfaite » non démontrée en général | corrigé : exigence vérifiée par l'oracle |
| RI-11 | remarque | conséquences non marquées « (déduit) » ; inconscience absente du combat ; lecture de PA-16 | corrigé |
| RI-12 | remarque | création d'une unité déjà penchée non traitée | renvoyé au mandat de P-1 (plan, P-1) |
| RI-13 | remarque | formule de CB1 | corrigée |

**Non vérifié par le relecteur :**

- l'identité de la transcription avec le message original ;
- un calcul géométrique indépendant de la seconde exigence de M8-C04 pour le penché. Il relève des tests de P-1.

## 6. Anomalies restantes et points d'attention

- **Aucune anomalie documentaire ouverte.**
- **Conflit d'index avec la PR nº 49** (`docs/mandates/README.md`) : il est à résoudre au moment de la seconde fusion, sur autorisation.
- **Portée.** `MEC-0010` limite le penché aux scénarios de combat, par déduction de M8-I01 et de la restriction de `MEC-0008`. Étendre le penché aux autres scénarios demanderait une décision.
- **Questions laissées aux mandats.** Elles sont techniques ou relèvent de tranches ultérieures :
  - création d'une unité déjà penchée (P-1) ;
  - touches et mode de lecture (P-3) ;
  - amplitude du penché d'un ennemi comme donnée publique (T2) ;
  - qualification des événements comme déclencheurs (T4).

## 7. État des PR et prérequis de P-1

- **PR nº 49 (T1)** :
  - état : ouverte, en brouillon, tête `35b60ac`, base égale à `main` (`6fd9e68`), CI « build-test » réussie deux fois, « clean » ;
  - la validation de l'étude ne vaut pas réception de T1 ;
  - contrôles restants : validation manuelle du propriétaire, décisions sur les six points du rapport LOT-1W, autorisation de fusion, puis CI post-fusion et annotation de `MEC-0008` (plan, §6).
- **PR nº 50 (prise d'angle)** : en brouillon, mise à jour par le présent lot ; sa fusion exige une autorisation distincte.
- **Prérequis de P-1** :
  1. T1 réceptionné et fusionné ;
  2. `MEC-0010` dans `main` ;
  3. annotation de `MEC-0008` pour T1 ;
  4. mandat de P-1 ;
  5. base `main` à jour (plan, §1).
