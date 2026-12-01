# Bastion — LOT-1N : relecture indépendante de la clôture documentaire du LOT-1M

> **Complément :** la relecture ciblée des corrections figure au §9, avec l'avis actualisé : **favorable**.

| Champ | Valeur |
|---|---|
| **Date** | 1er décembre 2026 |
| **Relecteur** | agent relecteur indépendant, distinct du coordinateur ; il n'a écrit aucun des fichiers relus |
| **Objet** | diff documentaire non commité du LOT-1N : `docs/mandates/README.md` (M), `docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` (A), `docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md` (A), `docs/reviews/LOT-1M-CLOTURE.md` (A), `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M.md` (A, brouillon, §1 à §8) |
| **Mandat** | `docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md`, lu intégralement, avec `CLAUDE.md` |
| **Base** | branche `claude/lot-1n-cloture-documentaire-lot-1m` ; HEAD = `origin/main` = `ecd382dddc35401a31517fa7c9a18b5686be1f96` ; rien n'est commité |
| **Portée** | **Cette relecture ne valide ni le commit ni la publication.** Le relecteur ne s'accorde pas la validation finale, qui revient au propriétaire. |

## 0. Conventions

**États :**
- **vérifié** : contrôlé par une commande réellement exécutée, dont la sortie et le code de sortie sont relevés ;
- **inspecté seulement** : lu et confronté à une source, sans exécution qui le prouve ;
- **non vérifié** : non contrôlé, ou incontrôlable avec mes accès.

**Gravité des constats :**
- **bloquant** : empêche la publication en l'état (restriction du mandat violée, document historique altéré, fait faux sur lequel repose une décision) ;
- **majeur** : écart au mandat ou à `CLAUDE.md`, ou lacune de fond ; à corriger avant publication ;
- **mineur** : imprécision sans effet sur le fond ; correction recommandée ;
- **observation** : remarque, sans correction exigée.

**Lecture seule.** Toutes les commandes Git sur le dépôt ont été lancées avec `GIT_OPTIONAL_LOCKS=0`. Aucun fichier, index ni branche du dépôt n'a été modifié. Ce qui devait être exécuté (`patch`, `dotnet`, hooks) l'a été dans ma copie de travail hors dépôt. Sur GitHub, seuls des `gh api` REST en lecture ont été utilisés.

## 1. Avis en bref

**Avis : favorable sous réserves.**

- Aucun constat bloquant.
- Trois constats majeurs, tous localisés dans les rapports, jamais dans le mandat v1.1 : MA-1 et MA-2 dans le brouillon du rapport du LOT-1N, MA-3 dans le compte rendu de clôture.
- Le mandat v1.1 traite les onze incohérences, et elles seules. Le reste du texte est identique octet pour octet à la v1.0. Aucune correction n'introduit de règle de jeu, d'exigence rétroactive ni de changement du périmètre historique.
- La version 1.0 est intacte. L'index est exact. Les faits Git et CI de la clôture sont exacts. Les restrictions du mandat sont respectées.

## 2. Vérifications

### 2.1 État du dépôt et intégrité de la lecture seule

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| V1 | État de travail | `git status --porcelain -uall` | 0 | 5 entrées : ` M docs/mandates/README.md` et 4 fichiers `??` sous `docs/mandates/` et `docs/reviews/` | vérifié |
| V2 | Références | `git rev-parse HEAD origin/main` ; `git branch --show-current` ; `git diff --cached --stat` | 0 | `ecd382dd…` deux fois ; branche du lot ; index vide | vérifié |
| V3 | Empreintes de départ | `sha256sum` des 5 fichiers | 0 | relevées avant toute lecture approfondie (§7) | vérifié |
| V4 | Empreintes de fin | `sha256sum -c` sur le relevé de départ | 0 | voir §7 | vérifié |

### 2.2 Mandat v1.1 contre v1.0

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| V5 | v1.0 intacte | `sha256sum docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md` ; `git diff --exit-code HEAD -- docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md` | 0 ; 0 | `8ce8a21bf11b6f4889537a4bf6334879e851bf12edd2862172f9cb167d73d686` ; diff vide | vérifié |
| V6 | Diff v1.0 → v1.1 | `diff -u` v1.0 v1.1 | 1 (différences) | 8 blocs ; 12 lignes retirées, 46 ajoutées ; 440 → 474 lignes. Chaque bloc correspond à l'une des onze corrections (§3) ; aucun autre changement, blancs compris | vérifié |
| V7 | Reconstruction | dans ma copie : `patch` du diff sur la v1.0, puis `cmp` avec la v1.1 | 0 ; 0 | identique | vérifié |
| V8 | Origine de la v1.0 | `sed -n 551,990p` de la consolidation v2, puis `cmp` avec la v1.0 | 0 | identique. La copie hors dépôt de la consolidation a le SHA-256 `85ead84a…7107` déclaré dans l'index | vérifié |
| V9 | Numéros de ligne du §16 | `cat -n` de la v1.0 | 0 | C9 L388, §12 L402–L410, O7 L266, C3 L337, §12 L406, §2 L46 et L50, L1, L5, L8, §7 L213, M-18 L313, §14 L426, §15 L439–L440 : tous exacts. Nuances au constat MI-3 et au point 10 du §3 | vérifié |
| V10 | M-18 contre le test | lecture de `RotationContactTests.M18Case_InitialCornerOnVertexContact_ExactList` et de `ExactAssert.SameAngles` ; `git diff --exit-code origin/main -- …/RotationContactTests.cs` ; dans ma copie, `dotnet test --filter "FullyQualifiedName~RotationContactTests.M18Case_InitialCornerOnVertexContact_ExactList"` | 0 ; 0 | le test attend exactement `[Start() ; Vertex(7/25, 24/25, coin 3, (300, −400))]` pour N → E horaire et Q = Box(300, −2000, 2000, −400). `SameAngles` compare le nombre d'entrées, cos, sin, `Kind`, le coin et le point. 1 test réussi | vérifié |
| V11 | Sources des points 5 à 8 | recherche dans la consolidation v2 et dans la validation B, hors dépôt ; `grep` de `operator ==` et de `record struct` dans `src/Bastion.Simulation` | 0 | étiquettes « [NOUVELLE — à relire] » et « non relue » présentes au livrable 1 ; en-têtes du §1.18 : « NOUVELLES, à relire », « non relues par un tiers », « non relues par RA » ; E-a et E-f au §1.17 ; E-a « À confirmer par le validateur », confirmé par la validation B. `==` n'existe que par les `record struct` `Vec` et `Box` ; ni `Surd` ni `Rational` ne définissent `operator ==` | vérifié |
| V12 | Point 8 | empreintes des sections « Synthèse », « Verdict » et « Non vérifié » des consolidations v1 et v2 | 0 | verdict et « Non vérifié » identiques ; synthèse différente d'une ligne (formulation TECHNIQUE) : voir OB-3 | vérifié |
| V13 | Point 10 | `gh api repos/mengpo1/bastion/pulls/34 --jq .body` filtré sur « Traçabilité simulation » ; `grep` de « autre ligne » dans la v1.0, l'annexe A du rapport du LOT-1M et la consolidation v2 | 0 | une seule ligne de traçabilité dans la PR nº 34. La phrase « aucune autre ligne « Traçabilité simulation : » » ne figure que dans la ligne G-2 du livrable 5 de la consolidation (L1005) ; elle est absente de la v1.0 et du texte G-2 du propriétaire | vérifié |
| V14 | Absence de terme de jeu dans les ajouts | motif de C13 sur les lignes ajoutées | 0 | une seule occurrence, « Visibilité », titre de C3 déjà présent en v1.0 : faux positif | vérifié |
| V15 | Non-rétroactivité de C9 (O7) | lecture du rapport du LOT-1M, §7.1 et §10 | — | C9 y est déjà « O1 à O7 », exécuté et réussi ; aucune absence de témoin O7 | inspecté seulement |

### 2.3 Index des mandats

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| V16 | Diff de l'index | `git diff --stat` puis `git diff` sur `docs/mandates/README.md` | 0 | 3 insertions, 1 suppression : ligne v1.0 complétée, lignes v1.1 et LOT-1N ajoutées | vérifié |
| V17 | Empreintes | script Python : SHA-256 de chaque mandat indexé, et comparaison du dossier avec l'index | 0 | 27 lignes, 27 empreintes conformes ; aucun fichier non indexé ; aucune entrée sans fichier | vérifié |
| V18 | Pratique d'archivage | lecture des transcriptions antérieures et du rapport du LOT-1J | — | les LOT-1E, 1F et 1G demandent l'archivage « selon le protocole du dépôt » ; le LOT-1J l'a fait sur l'option choisie par le propriétaire | inspecté seulement |

### 2.4 Clôture du LOT-1M et faits GitHub

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| V19 | PR nº 34 | `gh api repos/mengpo1/bastion/pulls/34` | 0 | `merged: true`, `merged_at` 2026-12-01T08:48:26Z, `merge_commit_sha` `ecd382dd…`, tête `1949f137…`, base `6b5fb1a2…`, 20 fichiers, 1 commit, `draft: false` | vérifié |
| V20 | Revues, commentaires, fichiers | `gh api …/pulls/34/reviews`, `…/issues/34/comments`, `…/pulls/34/comments`, `…/pulls/34/files` | 0 | 0 revue, 0 commentaire, 0 commentaire de revue ; 19 `added` et 1 `modified` (`docs/mandates/README.md`) | vérifié |
| V21 | Chronologie | `gh api …/issues/34/events` | 0 | `ready_for_review` à 08:48:18Z, `merged` à 08:48:26Z | vérifié |
| V22 | Commit de fusion | `git cat-file -p ecd382dd…` ; `git rev-parse 1949f13^{tree} ecd382dd^{tree}` ; `git diff --exit-code 1949f13 ecd382dd` ; `git diff --name-status 6b5fb1a ecd382dd` | 0 | parents `6b5fb1a` et `1949f13` ; même arbre `92bd20ac56e5dfffb8f297f6ca52dc1be91902cd` ; aucune différence avec la tête ; 19 A et 1 M, sans suppression ni renommage ; horodatage du commit 08:48:25Z | vérifié |
| V23 | Méthode de fusion | `git log --merges` | 0 | les PR nº 28 à 32 sont fusionnées par commit de fusion | vérifié |
| V24 | CI de la tête | `gh api "…/actions/runs?head_sha=1949f137…"` ; `…/runs/46507307140` ; `…/runs/46507334248` ; `…/runs/<id>/jobs` ; `…/jobs/142161008529` | 0 | 2 exécutions « CI », `success` : 46507307140 (push, nº 171) et 46507334248 (pull_request, nº 172) ; tâche « build-test » `success` ; « Traçabilité simulation (PR) » `success` | vérifié |
| V25 | CI post-fusion | `gh api "…/actions/runs?head_sha=ecd382dd…"` ; `…/runs/46610339499` ; `…/jobs/142513645423` ; `…/commits/ecd382dd…/check-runs` | 0 | 1 exécution, 46610339499 (push, `main`, nº 173), `success` ; check-run « build-test » `success`. Étapes : « Traçabilité simulation (PR) » `skipped`, « Traçabilité simulation (hors PR) » `success`, étapes Godot `success` | vérifié |
| V26 | Journal post-fusion | `gh api …/actions/jobs/142513645423/logs` | 0 | `Passed: 144` ; `== 75 tests, 0 échec(s) ==` ; `Contrôle fumée réussi (code 0).` | vérifié |
| V27 | Empreinte du rapport d'exécution | `git show ecd382dd:…CT08.md \| sha256sum`, idem sur `1949f13` | 0 | `67611487…6b1e` dans les deux cas | vérifié |
| V28 | Branches distantes | `gh api …/branches/claude/lot-1m-noyau-geometrique-ct08` ; `gh api repos/mengpo1/bastion` ; `gh api …/branches/main` | 0 | branche du LOT-1M présente, à `1949f137…` ; `delete_branch_on_merge: false` ; `main` distant = `ecd382dd…` ; la branche du LOT-1N n'existe pas encore sur le dépôt distant | vérifié |
| V29 | Annexe A de la clôture | extraction des lignes 94 à 134 et `cmp` avec la copie du message plus un saut de ligne final ; `sha256sum` de la copie du message | 0 ; 0 | identique ; `2d809c2a…bdf37`, l'empreinte annoncée, porte sur le texte sans saut de ligne final ; 1 689 caractères, 1 759 octets | vérifié, contre la copie du coordinateur |
| V30 | Contenu de la clôture | lecture confrontée à D1 à D5, au §12 et au §13 du rapport d'exécution | — | D1 à D5 présentes et fidèles ; arbitrages ouverts identiques au §13, point 5 ; non-extension de G-2 et statuts de MEC-0005 présents ; incertitudes incomplètes : voir MA-3 | inspecté seulement |

### 2.5 Transcription, restrictions, encodage et commandes

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| V31 | Transcription du LOT-1N | `cmp <(cat <copie du message>; printf '\n') docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md` | 0 | identique au saut de ligne final près ; sans ce saut, `cmp` rend 1 (fin de fichier atteinte) | vérifié, contre la copie du coordinateur |
| V32 | Chemins interdits | `git diff --stat origin/main -- src tests .claude scripts .github CLAUDE.md docs/gameplay docs/decisions docs/references Bastion.slnx Directory.Build.props global.json` ; `git status --porcelain -uall -- <mêmes chemins>` | 0 ; 0 | sortie vide ; 0 ligne | vérifié |
| V33 | Diff complet | `git diff --name-status origin/main` ; `git ls-files --others --exclude-standard` | 0 | `M docs/mandates/README.md` et 4 fichiers non suivis, rien d'autre | vérifié |
| V34 | MEC-0005 | lecture de `docs/gameplay/GAMEPLAY-DECISIONS.md` (diff vide, V32) | 0 | `MODIFICATION-PROPOSEE`, décision `reportée` ; registre inchangé | vérifié |
| V35 | Commandes du rapport, §8 | dans ma copie : `dotnet build` ; `dotnet test` ; `dotnet format --verify-no-changes` ; `bash scripts/harness/test-hooks.sh` | 0 ; 0 ; 0 ; 0 | `0 Warning(s)`, `0 Error(s)` ; `Passed: 144` ; aucune sortie ; `== 75 tests, 0 échec(s) ==` | vérifié |
| V36 | Encodage des 5 fichiers | `head -c3`, `grep -c $'\r'`, `grep -c -E '[[:space:]]$'`, `tail -c2`, `iconv -f UTF-8`, recherche des espaces insécables et des tabulations | 0 | aucun BOM, 0 CR, 0 espace final, un seul saut de ligne final, UTF-8 valide, aucun espace insécable ni tabulation | vérifié |
| V37 | Tableaux Markdown | script : nombre de cellules par ligne de chaque tableau | 0 | aucun écart dans les 4 fichiers à tableaux | vérifié |
| V38 | Chemins cités | script : existence des chemins entre backticks | 0 | v1.1 : seuls manquent des noms hérités de la v1.0 (noms nus, motif `…v1.0[-transcription].md`, globs). Clôture : tout existe. Index (lignes 1M et 1N) : seule manque la consolidation, déclarée hors dépôt. Rapport du LOT-1N : manquent le motif et `…-RELECTURE.md`, à venir | vérifié |
| V39 | Récupération de la base | lecture de `.git/FETCH_HEAD` et des journaux de références | 0 | récupération complète à 09:22:53Z ; branche du lot créée à 09:22:58Z depuis `ecd382d` ; dernière mise à jour d'`origin/main` à 08:48:34 par `fetch origin main` | inspecté seulement |

## 3. Avis point par point sur les onze corrections

| N° | Correction en v1.1 | Avis |
|---|---|---|
| 1 | C9 cite « O1 à O7 » ; ajout au §12 : « Absence de témoin O7 à la profondeur fixée : arrêt et analyse (règle déjà posée au §10.1, O7, reprise ici) » | **Conforme.** La phrase du §12 reproduit celle du §10.1 (v1.0 L266). C9 suit la lecture retenue pour l'exécution (rapport du LOT-1M, §3) et la matrice de ce rapport (C9, « O1 à O7 », exécuté et réussi). Aucune exigence rétroactive. Réserve de formulation : MI-1. |
| 2 | C3 et §12 : exception de la ligne d'index du README (AN-1) | **Conforme.** L'exception figure déjà au §2 (AN-1), au §4 (L78), à C2 et au §13. Aucun fichier existant de code n'est concerné. |
| 3 | §2 : « sans objet depuis G-3, conservées pour mémoire » ; condition d'arrêt mise au conditionnel passé | **Conforme.** Le texte d'origine reste lisible ; la condition n'est neutralisée que parce que G-3 accorde l'option A. |
| 4 | Titre, ligne « BASTION — Mandat », bandeau et en-tête de version 1.1 ; bandeau v1.0 cité | **Conforme.** Le bandeau v1.0 est cité mot pour mot, sans le gras. Le §16 omet toutefois L3 et le retrait de « (numéro indicatif) » : MI-3. |
| 5 | Note de lecture : étiquettes du livrable 1 et en-têtes du §1.18 antérieurs à la validation B ; la matrice des preuves fait foi | **Légitime.** Le mandat cite les livrables 1 et 3 comme « sources de preuve » ; la note reprend la lecture retenue (rapport du LOT-1M, §3) et elle est exacte d'après la consolidation (V11). La mention des en-têtes du §1.18 est une précision qui ne figure pas au tableau du §3 du rapport du LOT-1M, mais elle est fondée : OB-4. Aucune règle nouvelle. |
| 6 | Note : E-a confirmé par la validation B | **Légitime et exacte** : livrable 1, §1.17, « À confirmer par le validateur » ; validation B, « L'erratum E-a est confirmé ». |
| 7 | Note : renvoi au §7 pour E-f | **Légitime et exacte.** Le §7 est inchangé ; `==` n'existe que pour `Vec` et `Box` (V11). |
| 8 | Note : synthèse, verdict et « Non vérifié » de la consolidation v2 hors du mandat | **Légitime.** Exacte pour le verdict et « Non vérifié », exacte à une ligne près pour la synthèse : OB-3. |
| 9 | M-18 : liste attendue exacte, `StartPose` (1, 0) puis `CornerOnVertex` (7/25, 24/25), coin 3, en (300, −400) | **Conforme**, identique au test sur `main`, qui réussit (V10). Le signe moins est U+2212, comme en v1.0. |
| 10 | §14 : « Aucune autre ligne de traçabilité ne figure dans la description (G-2). » | **Conforme sur le fond** : la PR nº 34 n'en a qu'une (V13), donc pas d'effet rétroactif. La source de la règle est la ligne G-2 du livrable 5, ni la v1.0 ni le texte G-2 du propriétaire : MI-2. Au §16, « §14 (L426) » vise la ligne en backticks ; la puce commence en L425. |
| 11 | §15 : « Autorisations nommées » ; AN-1 à AN-4 accordées, AN-5 non demandée | **Conforme** au tableau du §2, inchangé. |

**Notes de lecture des points 5 à 8.** Je les juge légitimes : elles portent sur des sources que le mandat cite lui-même, elles reprennent les lectures retenues pour l'exécution, et aucune n'ajoute d'exigence. Une solution plus minimale aurait été de les laisser au seul §16 ; la place choisie, dans l'en-tête sous « Lecture des sources », reste acceptable.

**Périmètre historique.** Les §3 à §9, le reste du §10, les critères C1, C2, C4 à C8 et C10 à C14, le §13 et le tableau des autorisations du §2 sont inchangés octet pour octet (V6). Les signatures, les fichiers autorisés, les invariants et les exclusions sont intacts.

## 4. Constats

### 4.1 Bloquants

Aucun.

### 4.2 Majeurs

**MA-1 — Le rapport du LOT-1N n'a pas de section « limites » ni « points à décider ».**
- Localisation : `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M.md`, en entier (§1 à §9).
- Constat : `CLAUDE.md` §6 exige un rapport de fin de mandat avec « résumé, fichiers, vérifications, limites, points à décider ». Le brouillon contient le résumé (§1), les fichiers (§7) et les vérifications (§2, §6, §8). Les limites et le non-vérifié n'ont pas de section. Le seul point soumis au propriétaire, l'archivage du mandat, est enfoui au §4.
- Correction minimale : ajouter deux sections.
  - **Limites et non-vérifié**, par exemple :
    - identité des transcriptions avec le journal, vérifiée par le coordinateur seul ;
    - état `mergeable_state` d'avant la fusion, invérifiable après coup ;
    - méthode de remplacement ;
    - client Godot non relancé en local.
  - **Points à décider** :
    - ratification de l'archivage du mandat du LOT-1N (OB-1) ;
    - motif `…v1.0[-transcription].md` laissé tel quel (OB-2) ;
    - fusion de la PR, non autorisée ;
    - suites données à cette relecture.

**MA-2 — Le rapport du LOT-1N annonce une annexe A absente.**
- Localisation : rapport du LOT-1N, L42 (« le diff complet en annexe A ») et L111 (« 8 blocs, annexe A »).
- Constat : le brouillon s'arrête au §9 ; aucune annexe. C'est un renvoi brisé dans un document dont le travail nº 6 est précisément la cohérence des références.
- Correction minimale : ajouter l'annexe A, c'est-à-dire la sortie de `diff -u` v1.0 → v1.1 dans un bloc délimité, ou retirer les deux renvois. Pour respecter la règle « aucun espace en fin de ligne », les lignes de contexte vides du diff perdent leur espace initial. L'annexe n'est alors plus identique octet pour octet à la sortie de `diff -u`, et elle doit le dire.

**MA-3 — Le compte rendu de clôture ne reprend qu'une partie des incertitudes résiduelles.**
- Localisation : `docs/reviews/LOT-1M-CLOTURE.md`, §5, L62–L68.
- Constat : le travail nº 5 du mandat exige un compte rendu « comprenant […] les incertitudes résiduelles », et le message de clôture demande de les « conserver ». La liste annoncée comme « détaillées au §12 du rapport d'exécution » omet trois incertitudes de ce §12 :
  - **énoncés mathématiques** : D-2, CE-1, P-CE1, D-5′, le lemme L et C3 sont confrontés à des cas finis, sans redémonstration ; le relecteur du LOT-1M n'a pas lu la validation B ;
  - **polygones non symétriques au repos** : seuls les contacts statiques sommet/sommet sont énumérés ;
  - **outil de mutation** : la mutation manuelle ne couvre que les 41 mutants listés.

  Il omet aussi la durée de la suite, désormais close par D3. Rien n'est perdu, puisque le §12 reste sur `main`, mais la clôture, document définitif, se lit comme exhaustive.
- Correction minimale : ajouter ces trois puces, avec la durée « acceptée par D3 ». À défaut, écrire que la liste est une sélection, nommer les points omis et désigner le §12 comme la liste complète.

### 4.3 Mineurs

**MI-1 — « ne modifie ni […] les critères d'acceptation, ni les conditions d'arrêt, ni les autorisations » est inexact à la lettre.**
- Localisation : v1.1 L3 (bandeau) ; index, ligne v1.1.
- Constat : les textes de C3, de C9, du §12 (deux ajouts), de la condition d'arrêt du §2 et du §15 changent. Leur **portée** ne change pas : chaque reformulation reprend une règle déjà posée (§10.1, AN-1, G-2) ou constate une autorisation accordée.
- Correction minimale : « Elle n'en modifie pas la portée : les reformulations de C3, de C9 et des §2, §12 et §15 reprennent des règles déjà posées ou constatent des autorisations accordées, selon les lectures retenues pour l'exécution (rapport du LOT-1M, §3). »

**MI-2 — La source du point 10 est mal qualifiée.**
- Localisation : rapport du LOT-1N, L56 ; v1.1 L435.
- Constat : le rapport range le point 10 parmi les « rappel[s] d'une règle déjà présente dans la v1.0 ». Or la phrase est absente de la v1.0 et du texte G-2 du propriétaire (annexe A du rapport du LOT-1M). Elle vient de la ligne G-2 du livrable 5 de la consolidation v2, hors dépôt. Le « (G-2) » de la v1.1 ne permet pas de la retrouver.
- Correction minimale :
  - dans le rapport, écrire « rappel d'une condition de l'acte G-2 tel que formulé au livrable 5 de la consolidation v2, respectée par le LOT-1M (une seule ligne dans la PR nº 34) » ;
  - dans la v1.1, écrire « (G-2, livrable 5 de la consolidation) ».

**MI-3 — Le point 4 du §16 est incomplet.**
- Localisation : v1.1 L465.
- Constat : la colonne « Emplacement en v1.0 » omet L3, le bandeau v1.0 remplacé puis cité. Le retrait de « (numéro indicatif) » en L5 n'est pas mentionné.
- Correction minimale : « L1, L3, L5 ; en-tête (L8) », et la mention « “(numéro indicatif)” retiré ».

**MI-4 — Le compte rendu de clôture attribue à D5 plus qu'elle ne dit.**
- Localisation : clôture, L80.
- Constat : « Une intégration future du noyau relèvera d'une fiche et d'une décision propres (D5). » D5 dit seulement : « Aucune intégration du noyau dans le moteur n'est autorisée à ce stade. » L'exigence d'une fiche et d'une décision propres vient du rapport d'exécution (§2.1 et §13, point 5). L'attribution à D5 frôle l'arbitrage implicite sur la forme d'une intégration future.
- Correction minimale : « (rapport d'exécution, §2.1 ; D5 n'autorise aucune intégration à ce stade) ».

**MI-5 — Une inférence est présentée comme un constat.**
- Localisation : clôture, L66.
- Constat : « trois gardes défensives sont inatteignables par l'API ». Le §12 du rapport d'exécution précise « d'après le code et les campagnes ».
- Correction minimale : rétablir cette précision.

### 4.4 Observations

- **OB-1 — Archivage du mandat du LOT-1N (rapport, §4).** Avis favorable.
  - Le mandat demande d'appliquer les règles de gouvernance existantes.
  - `CLAUDE.md` §1 situe le mandat dans `docs/mandates/`.
  - La pratique est constante (LOT-1E, 1F, 1G, 1J), et l'index exige l'empreinte de chaque document.
  - La clôture et l'index renvoient à ce fichier : sans archivage, ces renvois seraient brisés.
  - Mais ce n'est pas un travail listé, et `CLAUDE.md` §1 demande de s'arrêter et de demander en cas de doute sur le périmètre. Je recommande de le soumettre explicitement au propriétaire parmi les points à décider (MA-1), avec l'option de retrait déjà décrite.
  - Je ne peux pas vérifier si les écritures dans `docs/mandates/`, chemin protégé, ont été approuvées par le système de permissions.
- **OB-2 — Motif de nommage.** Le motif `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0[-transcription].md` figure au §4 (v1.1 L85) comme au §14 (v1.1 L446). L'observation du rapport (L79) ne cite que le §14.
- **OB-3 — Note 8 (v1.1 L19).** Dans la consolidation v2, la synthèse diffère de la v1 d'une ligne, la formulation TECHNIQUE. « Restés pour l'essentiel dans leur état de la v1 » serait plus exact. La formulation actuelle reprend celle du rapport du LOT-1M ; c'est acceptable.
- **OB-4 — Note 5 (v1.1 L16).** C10 renvoie au §1.18 pour les énoncés corrigés de NV-5. La note ne vise que les en-têtes de ce paragraphe, ce qui est juste. Une incise éviterait une lecture trop large : « les énoncés corrigés auxquels renvoie C10 restent la référence ».
- **OB-5 — Heure de fusion (clôture, L44).** 08:48:26Z est le `merged_at` de l'API ; l'horodatage du commit de fusion est 08:48:25Z. Il serait utile de nommer la source.
- **OB-6 — CI post-fusion (clôture, L54–L58).** L'étape « Traçabilité simulation (hors PR) », réussie, n'est pas mentionnée.
- **OB-7 — Récupération de la base (rapport, L7).** Le rapport cite `git fetch origin` ; `CLAUDE.md` §5 prescrit `git fetch origin main`. La première commande englobe la seconde, et `.git/FETCH_HEAD` atteste une récupération à 09:22:53Z (V39).
- **OB-8 — Chemins manquants (rapport, L108).** « Sauf deux : […] ce rapport » : le rapport existe dans l'arbre de travail. Le chemin réellement absent est `…-RELECTURE.md` (L125), à ajouter.
- **OB-9 — Énoncés anticipés.** Deux énoncés ne seront vrais qu'à la publication :
  - rapport, L9 : « publié par commit, push et PR brouillon » ;
  - clôture, L87 : « La version 1.1 a ensuite été publiée par le LOT-1N ».

  Si la publication échoue, il faut les corriger (`CLAUDE.md` §6). Par ailleurs, le bandeau de la v1.1 et la ligne v1.1 de l'index citent D4, mais pas le mandat du LOT-1N : le citer renforcerait la traçabilité.

## 5. Restrictions du mandat

| Restriction | Constat | État |
|---|---|---|
| Aucun changement dans `src/` ni `tests/` | diff et état de travail vides (V32) | vérifié |
| Harnais, workflows, `CLAUDE.md`, registres | inchangés (V32) | vérifié |
| Aucune nouvelle étude mathématique | aucun énoncé nouveau dans les ajouts ; les notes renvoient à des sources existantes | inspecté seulement |
| Aucune intégration du noyau | aucun fichier de code touché | vérifié |
| Aucun arbitrage fonctionnel implicite | aucune décision nouvelle dans les 5 fichiers ; réserve d'attribution MI-4 | inspecté seulement |
| Aucune extension de G-2 | la clôture et la v1.1 la limitent au LOT-1M | inspecté seulement |
| Aucune suppression de branche | branche du LOT-1M présente sur le dépôt distant (V28) | vérifié |
| MEC-0005 inchangée | registre inchangé ; statuts rappelés à l'identique dans les 5 fichiers | vérifié |
| Version 1.0 intacte | SHA-256 et diff vide (V5) | vérifié |

## 6. Ce qui n'a pas été vérifié

- L'identité des deux messages du propriétaire avec le journal de session, ainsi que leurs horodatages (2026-12-01T08:47:41.649Z et 09:22:11.540Z). L'accès au journal m'a été refusé ; je n'ai comparé qu'aux copies fournies par le coordinateur.
- L'état d'avant la fusion :
  - `mergeable_state: clean` (l'API rend aujourd'hui `unknown`) ;
  - l'imposition du SHA de tête lors de la fusion ;
  - le contenu du compte rendu remis dans la conversation.
- L'arrêt du suivi de la PR nº 34 et l'absence de vérification programmée.
- La méthode de production de la v1.1 (« remplacements textuels exacts, chacun contrôlé comme unique ») ; seul le résultat est vérifié.
- Le §9 du rapport du LOT-1N, à remplir, et son annexe A, absente.
- La publication : commit, `git diff --name-status origin/main...HEAD`, push, PR brouillon, contrôle de traçabilité, CI.
- Les approbations du système de permissions pour les écritures dans `docs/mandates/`.
- Le client Godot en local : seules les quatre commandes du §8 ont été relancées ; le client n'est couvert que par la CI post-fusion.
- La consolidation v2 et la validation B, hors dépôt, n'ont été lues qu'aux passages cités ; leur empreinte égale celle de l'index.

## 7. Contrôle des empreintes du dépôt

Relevé au début de la relecture, puis contrôlé par `sha256sum -c` à la fin (code 0, 5 fichiers « OK ») :

| Fichier | SHA-256 |
|---|---|
| `docs/mandates/README.md` | `01a7ae489b0799666afc68b40f7a20c3f0948d76da0c381ef7fa64413b09e722` |
| `docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` | `fbbe59e129f9703a0bdf586c8cdaa0156b33141b898823c6bbeebff7e8a36518` |
| `docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md` | `fccf0abaac484426a08cab8898985e88063ddaf36b90df960b8feee60ae3d83e` |
| `docs/reviews/LOT-1M-CLOTURE.md` | `40f8a92e6fe06a440b024f9821d8d152ffc1f6a998778bf81229ee6ea5aae81f` |
| `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M.md` | `c2b9f69f91ae5662254aa1c5df83cbcd0f696099296875e76b40dd9e3e317953` |

En fin de relecture, `git status --porcelain -uall` et `git rev-parse HEAD` rendent le même état qu'au début.

## 8. Avis final

**Favorable sous réserves.**

Réserves à lever avant publication :
- MA-1 : ajouter les sections « limites » et « points à décider » au rapport du LOT-1N ;
- MA-2 : ajouter l'annexe A annoncée, ou retirer ses renvois ;
- MA-3 : compléter les incertitudes résiduelles de la clôture, ou les déclarer non exhaustives en nommant les points omis.

Corrections recommandées : MI-1 à MI-5.

Le mandat v1.1, la conservation de la v1.0, l'index, la transcription du mandat du LOT-1N et les faits Git et CI de la clôture n'appellent aucune correction de fond. Cette relecture ne valide ni le commit ni la publication.

## 9. Relecture ciblée des corrections

| Champ | Valeur |
|---|---|
| **Date** | 1er décembre 2026 |
| **Objet** | corrections apportées par le coordinateur à la suite des constats MA-1 à MA-3 et MI-1 à MI-5 des §1 à §8 |
| **Base** | inchangée : branche `claude/lot-1n-cloture-documentaire-lot-1m`, HEAD = `origin/main` = `ecd382dddc35401a31517fa7c9a18b5686be1f96` ; rien n'est commité |
| **Règles** | les mêmes que pour la première relecture : lecture seule du dépôt et de GitHub, exécutions dans ma copie de travail hors dépôt, empreintes relevées au début et contrôlées à la fin |
| **Portée** | **Ce complément ne valide ni le commit ni la publication.** |

**Référence de comparaison.** Les versions relues aux §1 à §8 sont celles de ma copie de travail hors dépôt, faite avant les corrections. Leurs empreintes ont été contrôlées contre le relevé de départ de la première relecture : `sha256sum -c`, code 0, 5 fichiers « OK ».

### 9.1 Vérifications

| # | Contrôle | Commande | Code | Résultat | État |
|---|---|---|---|---|---|
| C1 | État du dépôt au début | `git status --porcelain -uall` ; `git rev-parse HEAD origin/main` ; `git branch --show-current` ; `git diff --cached --stat` | 0 | les mêmes 5 entrées qu'au §2 ; `ecd382dd…` deux fois ; branche du lot ; index vide | vérifié |
| C2 | Empreintes de départ | `sha256sum` des 5 fichiers du lot et de la v1.0 | 0 | v1.1 : `33f0df16…e62d` et clôture : `628ee0b2…3075`, comme annoncé ; index : `14671312…8eb3` ; rapport du LOT-1N : `c266d475…d91c` ; transcription du LOT-1N (`fccf0aba…e83e`) et v1.0 (`8ce8a21b…d686`) inchangées | vérifié |
| C3 | Changements depuis la première relecture | `diff -u` entre l'ancienne et la nouvelle version de chaque fichier | 1 ; 0 pour la transcription | v1.1 : 3 blocs (bandeau L3 ; §14 L435 ; points 4 et 10 du §16). Clôture : 2 blocs (incertitudes du §5 ; gouvernance du §5). Index : la seule ligne v1.1. Rapport du LOT-1N : 3 blocs (tableau et classification du §3 ; paragraphe après « Passages touchés » ; §9 rempli, §10 à §12 et annexe A ajoutés). Transcription : aucun changement. Rien d'autre | vérifié |
| C4 | Diff v1.0 → v1.1 | `diff -u` ; comparaison des lignes `@@` avec celles de la première relecture | 1 ; 0 | 8 blocs, aux mêmes positions ; 474 lignes ; tous rattachés aux onze points. Le reste est identique à la v1.0 octet pour octet | vérifié |
| C5 | Annexe A | extraction du bloc `diff` de l'annexe ; `patch` sur une copie de la v1.0 ; `cmp` avec la v1.1 | 0 ; 0 ; 0 | 122 lignes, 8 blocs ; reconstruction exacte de la v1.1 | vérifié |
| C6 | Annexe A contre `diff -u` | corps de la sortie brute de `diff -u` (après les deux lignes d'en-tête), espace retiré des lignes de contexte vides, puis `cmp` avec le corps de l'annexe | 0 | identique ; 15 lignes de contexte vides concernées. Les lignes `---` et `+++` de l'annexe portent les noms nus, sans horodatage | vérifié |
| C7 | Index | script de recalcul des empreintes | 0 | 27 lignes, 27 empreintes conformes, dont la nouvelle empreinte de la v1.1 ; aucun fichier non indexé ni absent | vérifié |
| C8 | Sources des ajouts de la clôture | lecture du §12 et du §2.1 du rapport d'exécution ; `grep -n -i campagne` sur les deux rapports du LOT-1M | 0 | les quatre puces reprennent le §12, et la liste en couvre désormais les dix entrées ; « fiche et décision propres » figure au §2.1 (L68) ; ces rapports n'emploient « campagne » que pour la mutation | vérifié |
| C9 | Point 10 | relecture de V13 | — | inchangé : la phrase vient de la ligne G-2 du livrable 5 ; la PR nº 34 n'a qu'une ligne de traçabilité | vérifié en première relecture |
| C10 | Chemins interdits | `git diff --stat origin/main -- src tests .claude scripts .github CLAUDE.md docs/gameplay docs/decisions docs/references Bastion.slnx Directory.Build.props global.json` ; `git status --porcelain -uall -- <mêmes chemins>` | 0 ; 0 | sortie vide ; 0 ligne | vérifié |
| C11 | Encodage | mêmes contrôles qu'en V36 | 0 | 5 fichiers : aucun BOM, 0 CR, 0 espace final, un seul saut de ligne final, UTF-8 valide, aucun espace insécable ni tabulation | vérifié |
| C12 | Tableaux et blocs délimités | script : cellules par ligne hors blocs délimités ; équilibre des clôtures | 0 | aucun écart ; blocs équilibrés dans les 4 fichiers concernés | vérifié |
| C13 | Empreintes de fin | `sha256sum -c` du relevé de départ de C2 | 0 | 6 fichiers « OK » | vérifié |

### 9.2 Avis sur chaque correction

| Constat | Correction constatée | Avis |
|---|---|---|
| MA-1 | rapport du LOT-1N : §11 « Limites et non vérifié » et §12 « Points à décider par le propriétaire » ajoutés. Le §12 soumet l'archivage du mandat du LOT-1N, le motif de nommage et la fusion de la PR | **levé.** `CLAUDE.md` §6 est satisfait. Le §11 n'énumère pas tout mon non-vérifié (état d'avant la fusion, client Godot en local), mais il n'a pas à le reproduire : mon rapport est versionné à côté |
| MA-2 | annexe A ajoutée ; sa particularité est déclarée en tête d'annexe et au §11 | **levé.** Reconstruction exacte (C5) ; corps identique à `diff -u` à l'espace près (C6). Nuance d'en-tête : NO-4 |
| MA-3 | clôture, §5 : énoncés mathématiques, polygones non symétriques au repos, durée de la suite (D3), outil de mutation ; « détaillées au » devient « reprises du » | **levé.** Les dix entrées du §12 sont présentes. Les chiffres de durée (30 à 80 s) concordent avec le §12 et le §13, point 3, du rapport d'exécution. Nuances de citation : NO-1 et NO-2 |
| MI-1 | bandeau de la v1.1, ligne d'index de la v1.1 et §3 du rapport : le texte de certaines sections change, pas leur portée | **levé.** La formulation est désormais exacte. La liste des retouches (en-tête, §2, C3, C9, §12, §14, §15, tableau des mutants) couvre tous les blocs du diff hormis le §16, ajouté et non retouché |
| MI-2 | v1.1, §14 : « (formulation de G-2 au livrable 5 de la consolidation) » ; §16, point 10 : « alignement […] ; la PR nº 34 la respectait déjà » ; rapport, §3 : classification propre au point 10 | **levé.** Exact (C9) ; aucune exigence rétroactive |
| MI-3 | §16, point 4 : « L1, L3 (bandeau), L5 (dont le retrait de « (numéro indicatif) ») ; en-tête (L8) » ; rapport, §3, point 4 complété | **levé.** Emplacements exacts |
| MI-4 | clôture : puce « Dérogation G-2 » scindée ; nouvelle puce « Intégration » qui cite D5 tel quel et rattache l'exigence de fiche et de décision au rapport d'exécution (§2.1) | **levé.** Plus aucune attribution excessive à D5 |
| MI-5 | clôture, L67 : « d'après le code et les campagnes de mutation » | **levé**, avec la nuance NO-2 |

**Aucune règle nouvelle.** Aucune correction n'introduit de règle de jeu, d'exigence rétroactive ni de changement du périmètre historique du LOT-1M. Les changements de la v1.1 portent sur son bandeau, qui la décrit, sur l'attribution de source d'une phrase déjà présente (§14) et sur le tableau d'historique (§16). Ceux de la clôture, de l'index et du rapport sont descriptifs.

### 9.3 Fidélité du §9 du rapport du LOT-1N

Le §9 est **fidèle sur le fond** :
- il reprend l'avis de la première relecture, « favorable sous réserves », et l'absence de constat bloquant ;
- il liste exactement les vérifications principales des §2.1 à §2.5 ;
- il reprend les huit constats MA et MI, avec leur gravité ;
- il renvoie au présent complément.

Il comporte deux écarts sans portée :
- il ne mentionne ni les neuf observations ni la section « non vérifié » de la première relecture : NO-3 ;
- sa ligne MI-5 cite la réserve « d'après le code et les campagnes », alors que la clôture écrit « les campagnes de mutation » : NO-2.

### 9.4 Nouveaux constats

**Bloquants, majeurs, mineurs :** aucun.

**Observations :**
- **NO-1 — « sans les redémontrer » (clôture, L63).** Le §12 du rapport d'exécution écrit que ces énoncés « n'ont pas été redémontrés intégralement ». La clôture perd « intégralement » et devient un peu plus forte que sa source, dans le sens prudent. Proposition : « sans les redémontrer intégralement ».
- **NO-2 — « campagnes de mutation » (clôture, L67).** La source dit « les campagnes ». La précision est cohérente avec le vocabulaire des rapports du LOT-1M (C8), mais c'est une interprétation. Deux options : citer la source telle quelle, ou aligner la ligne MI-5 du §9 du rapport (L177) sur le texte retenu.
- **NO-3 — Observations absentes du §9 (rapport du LOT-1N).** Une phrase suffirait : « Le rapport du relecteur contient aussi neuf observations, sans correction exigée ; OB-1 est reprise au §12, point 1. »
- **NO-4 — Annexe A « différente sur un seul point » (rapport, L198).** Les en-têtes `---` et `+++` de l'annexe n'ont pas d'horodatage, contrairement à une sortie brute de `diff -u` sur deux fichiers, sauf emploi de `--label`. Proposition : « au contenu près des deux lignes d'en-tête ». Sans effet sur `patch` (C5).

**Observations de la première relecture toujours ouvertes**, sans correction exigée :
- **OB-2 :** le rapport cite encore le motif de nommage au seul §14 (L82, L199, L206), alors qu'il figure aussi au §4 de la v1.1 (L85) ;
- **OB-3 à OB-7 :** inchangées ;
- **OB-8 :** le §6 du rapport (L111) dit toujours « sauf deux : […] ce rapport » ;
- **OB-9 :** énoncés anticipés. S'y ajoute la ligne « Aucune fusion | oui | PR en brouillon » du §10 (L193), vraie seulement une fois la PR ouverte en brouillon.

### 9.5 Non vérifié (complément)

- Tout ce qui figure au §6 reste valable.
- Le versionnement de ce rapport « tel que remis », le commit, le push, la PR brouillon, le contrôle de traçabilité, la CI de la PR et le compte rendu de fin de lot.

### 9.6 Avis final actualisé

**Favorable.**
- Les réserves MA-1 à MA-3 sont levées, et les constats MI-1 à MI-5 sont corrigés.
- La relecture ciblée ne trouve ni constat bloquant, ni majeur, ni mineur.
- Restent des observations sans correction exigée : NO-1 à NO-4, OB-2 à OB-9.

Cet avis ne valide ni le commit ni la publication. La validation finale revient au propriétaire.
