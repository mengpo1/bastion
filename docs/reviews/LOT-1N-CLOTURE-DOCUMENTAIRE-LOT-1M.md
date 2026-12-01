# Bastion — LOT-1N : clôture documentaire du LOT-1M

| Champ | Valeur |
|---|---|
| **Date** | 1er décembre 2026 |
| **Mandat** | `docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md`, transcription du message du propriétaire du 2026-12-01T09:22:11.540Z, extraite mécaniquement du journal de session, avec un saut de ligne final ajouté |
| **Base** | `origin/main` = `ecd382dddc35401a31517fa7c9a18b5686be1f96`, la base attendue, établie par `git fetch origin` au démarrage, puis confirmée par `git fetch origin main` (`CLAUDE.md` §5) avant la publication |
| **Branche** | `claude/lot-1n-cloture-documentaire-lot-1m`, créée depuis cette base |
| **État** | lot exécuté, relu par un agent indépendant et vérifié localement, puis publié par commit, push et PR brouillon. **Aucune fusion.** Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient : ils figurent dans le compte rendu de fin de lot. |
| **MEC-0005** | `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé` ; aucun registre n'est modifié |

## 1. Résumé

Le lot est **exclusivement documentaire**. Il :
- clôt définitivement le LOT-1M ;
- publie la version 1.1 de son mandat, qui corrige les onze incohérences rédactionnelles recensées au §3 du rapport du LOT-1M ;
- conserve la version 1.0, intacte, comme référence historique de l'autorisation initiale ;
- met à jour l'index des mandats ;
- versionne le compte rendu de clôture du LOT-1M, avec les décisions D1 à D5, les références Git, les résultats de CI et les incertitudes résiduelles.

**Aucun fichier de `src/` ni de `tests/` n'est modifié**, pas plus que le harnais, les workflows ou un contrat public. Le lot ne contient :
- aucune étude mathématique nouvelle ;
- aucune intégration du noyau ;
- aucun arbitrage fonctionnel ;
- aucune extension de la dérogation G-2 ;
- aucune suppression de branche.

## 2. Vérifications préalables (travail autorisé nº 1)

| Vérification | Commande | Code | Résultat |
|---|---|---|---|
| Référence Git | `git fetch origin`, puis `git fetch origin main` ; `git rev-parse origin/main` | 0 | `ecd382dddc35401a31517fa7c9a18b5686be1f96`, conforme |
| Fusion de la PR nº 34 | `gh api repos/mengpo1/bastion/pulls/34` | 0 | `merged: true`, fusionnée le 2026-12-01T08:48:26Z par le commit `ecd382dd…` ; tête `1949f13…` |
| CI post-fusion | `gh api …/actions/runs?head_sha=ecd382dd…` ; `…/commits/ecd382dd…/check-runs` | 0 | exécution [46610339499](https://github.com/mengpo1/bastion/actions/runs/46610339499) (push, `main`) : `completed`, `success` ; tâche « build-test » `success` |

## 3. Mandat du LOT-1M, version 1.1 (travaux nº 2 et 3)

**Fichier :** `docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md`, 474 lignes. Il est produit à partir de la version 1.0 par des remplacements textuels exacts, chacun contrôlé comme unique. Le reste du texte est identique octet pour octet à la version 1.0.

**Version 1.0 conservée intégralement :** `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md` est inchangé. Son SHA-256 reste `8ce8a21bf11b6f4889537a4bf6334879e851bf12edd2862172f9cb167d73d686`, et `git diff origin/main` est vide sur ce fichier.

**Corrections.** La numérotation est celle du §3 du rapport du LOT-1M. La correspondance détaillée figure au §16 de la version 1.1, et le diff complet en annexe A.

| N° | Incohérence | Correction en v1.1 |
|---|---|---|
| 1 | C9 cite « O1 à O6 » ; la règle d'arrêt de O7 manque au §12 | C9 cite « O1 à O7 » ; la règle d'arrêt de O7, déjà posée au §10.1, est reprise au §12 |
| 2 | C3 et le §12 ignorent l'exception de la ligne d'index du README (AN-1) | l'exception, déjà énoncée au §2, à C2 et au §13, est rappelée dans C3 et au §12 |
| 3 | « Variantes déconseillées » et « si aucune option n'est autorisée … arrêt » n'ont plus d'objet | marqués « sans objet depuis G-3 », conservés pour mémoire |
| 4 | Titres « Projet de mandat » et « Mandat proposé » | titre, bandeau et en-tête de version 1.1, avec le retrait de « (numéro indicatif) » ; bandeau de la v1.0 conservé en citation |
| 5 à 8 | Étiquettes du livrable 1, écart E-a, formulation de E-f, sections de la consolidation restées dans l'état de la v1 | ces passages sont **hors du texte du mandat** : ils se trouvent dans la consolidation, conservée hors dépôt. La v1.1 ajoute une note de lecture des sources dans son en-tête, sans modifier le §7, déjà exact pour E-f. |
| 9 | M-18 : la liste attendue contient aussi (7/25, 24/25) au coin 3 | la liste attendue exacte est écrite, avec une comparaison exacte `Kind` compris |
| 10 | « aucune autre ligne de traçabilité » ne figure qu'en G-2 (livrable 5 de la consolidation) | alignement du §14 sur cette formulation |
| 11 | Le §15 parle d'autorisations « requises » | titre et texte : AN-1 à AN-4 accordées, AN-5 non demandée |

**Absence de règle nouvelle, d'exigence rétroactive et de changement de périmètre.** Chaque correction est de l'un des types suivants :
- **rappel d'une règle déjà présente dans la v1.0 :** points 1 et 2 ;
- **alignement sur la formulation de G-2 du livrable 5 de la consolidation :** point 10. Cette règle ne figurait pas dans la v1.0, ni dans le texte G-2 du propriétaire. Elle porte sur la description de la PR du LOT-1M, qui la respectait déjà avec une ligne de traçabilité unique : elle n'impose donc rien après coup ;
- **constat d'une autorisation accordée :** points 3, 4 et 11 ;
- **explicitation d'un attendu déjà vérifié par les tests du LOT-1M :** point 9. Le test `RotationContactTests.M18Case_InitialCornerOnVertexContact_ExactList` compare déjà cette liste exacte ;
- **note de lecture des sources :** points 5 à 8.

Passages touchés :
- l'en-tête et le §2 (points 3 et 4, puis 5 à 8) ;
- le tableau des mutants du §10.6 (point 9) ;
- les critères C3 et C9 (points 2 et 1) ;
- le §12 (points 1 et 2) ;
- le §14 (point 10) et le §15 (point 11) ;
- le §16, ajouté.

Les retouches de C3, C9, §2, §12 et §15 changent leur texte, mais pas leur portée. Une première rédaction du bandeau de la v1.1 et de sa ligne d'index affirmait qu'elle « ne modifie ni les critères, ni les conditions d'arrêt, ni les autorisations ». Elle a été corrigée en ce sens après la relecture (constat MI-1).

Ne changent pas :
- les §3 « Périmètre exact » et §4 « Fichiers » ;
- les §5 à §9 : signatures, préconditions, invariants, cas pris en charge, exclusions ;
- le reste du §10 ;
- les critères C1, C2, C4 à C8 et C10 à C14 ;
- le §13 ;
- les autorisations G-1 à G-4.

Aucune exigence n'est imposée au LOT-1M exécuté. Le relecteur indépendant l'a vérifié (§9).

**Observation non corrigée.** Le §4 (L85) et le §14 (L446) de la v1.1, inchangés par rapport à la v1.0, citent le motif `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0[-transcription].md`. Ce n'est pas un chemin : c'est une alternative de nommage, écrite avant l'archivage du mandat. Elle ne fait pas partie des onze points et reste telle quelle.

## 4. Index des mandats (travail nº 4)

`docs/mandates/README.md` reçoit trois changements :
- **Ligne de la v1.0 :** le statut est complété. Le mandat est exécuté, la PR nº 34 a été fusionnée (D1, commit de fusion `ecd382dd…`), et la clôture est versionnée. La v1.0 est désignée comme référence historique, avec un renvoi vers la v1.1. L'empreinte de la v1.0 est inchangée.
- **Nouvelle ligne pour la v1.1 :** provenance, statut (version rédactionnelle, D4) et empreinte.
- **Nouvelle ligne pour le mandat du LOT-1N :** transcription, autorisation et empreinte.

**Interprétation retenue.** L'archivage du mandat du LOT-1N n'est pas listé parmi les travaux autorisés. Il est fait en application des règles de gouvernance existantes, que le mandat demande d'appliquer : `CLAUDE.md` §1 situe le mandat en cours dans `docs/mandates/`, et la pratique constante des lots est de l'y archiver. Il reste dans le périmètre « Mettre à jour l'index des mandats ». Si vous préférez ne pas l'archiver, retirer ce fichier et sa ligne d'index suffit.

## 5. Compte rendu de clôture du LOT-1M (travail nº 5)

**Fichier :** `docs/reviews/LOT-1M-CLOTURE.md`. Il reprend le compte rendu remis dans la conversation le 1er décembre 2026 :
- les décisions D1 à D5 et la suite donnée à chacune ;
- les contrôles préalables à la fusion ;
- les références Git : base `6b5fb1a…`, tête `1949f13…`, commit de fusion `ecd382dd…`, arbre `92bd20ac…` ;
- les résultats de CI : les deux exécutions de la tête et l'exécution post-fusion ;
- les vérifications après fusion ;
- les incertitudes résiduelles ;
- les arbitrages fonctionnels ouverts ;
- la non-extension de la dérogation G-2 et les statuts de MEC-0005.

Le message de clôture du propriétaire est reproduit mot pour mot en annexe. L'identité de ce texte avec le message du journal a été vérifiée par programme : 1 689 caractères, identiques.

## 6. Cohérence des références et traçabilité entre versions (travail nº 6)

| Contrôle | Méthode | Résultat |
|---|---|---|
| Chemins cités dans la v1.1, la clôture et l'index | recherche des chemins entre backticks et test d'existence | tous existent, sauf le motif de nommage des §4 et §14 (voir le §3 de ce rapport), qui n'est pas un chemin. Ce rapport, absent au moment du contrôle, a été ajouté ensuite. |
| Empreintes de l'index | recalcul du SHA-256 de chaque mandat indexé présent dans le dossier | 0 écart |
| Version 1.0 intacte | `sha256sum` ; `git diff origin/main -- …v1.0.md` | `8ce8a21b…d686` ; diff vide |
| v1.1 dérivée de la v1.0 | `diff -u` v1.0 → v1.1 (8 blocs, annexe A), puis reconstruction de la v1.1 par `patch` appliqué à la v1.0 | reconstruction identique à la v1.1 (`cmp` : 0) |
| Renvois croisés | lecture | la v1.1 renvoie à la v1.0 (bandeau, en-tête, §16) et au rapport du LOT-1M ; l'index lie la v1.0, la v1.1, la clôture et ce rapport ; la clôture renvoie aux deux versions du mandat |

## 7. Fichiers

Voici la liste exhaustive des changements par rapport à `origin/main` (`ecd382dd`). A = ajouté, M = modifié ; il n'y a ni suppression ni renommage.

| État | Fichier | Rôle |
|---|---|---|
| A | `docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` | mandat du LOT-1M, version 1.1 rédactionnelle |
| A | `docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md` | mandat du LOT-1N |
| M | `docs/mandates/README.md` | index : 1 ligne modifiée, 2 lignes ajoutées |
| A | `docs/reviews/LOT-1M-CLOTURE.md` | compte rendu de clôture du LOT-1M |
| A | `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M.md` | ce rapport |
| A | `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M-RELECTURE.md` | rapport du relecteur indépendant |

## 8. Vérifications exécutées

Commandes lancées à la racine du dépôt, sur la branche du lot. Le lot est documentaire, mais le harnais exige ces contrôles.

| Commande | Code | Résultat |
|---|---|---|
| `dotnet build` | 0 | `0 Warning(s)`, `0 Error(s)` |
| `dotnet test` | 0 | `Passed!  - Failed: 0, Passed: 144, Skipped: 0, Total: 144` |
| `dotnet format --verify-no-changes` | 0 | aucune sortie |
| `bash scripts/harness/test-hooks.sh` | 0 | `== 75 tests, 0 échec(s) ==` |
| `git diff --stat origin/main -- src tests .claude scripts .github CLAUDE.md docs/gameplay docs/decisions docs/references Bastion.slnx Directory.Build.props global.json` | 0 | sortie vide : aucun chemin interdit n'est touché |

Les vérifications faites après l'écriture de ce rapport sont données dans le compte rendu de fin de lot, puisqu'elles portent sur le commit qui le contient :
- le diff du commit (`git diff --name-status origin/main...HEAD`) ;
- le contrôle de traçabilité sur la description de la PR ;
- la CI de la PR.

## 9. Relecture indépendante

**Rapport :** `docs/reviews/LOT-1N-CLOTURE-DOCUMENTAIRE-LOT-1M-RELECTURE.md`, versionné tel que remis par le relecteur.

**Relecteur :** agent distinct du coordinateur, qui n'a écrit aucun fichier du lot. Il a travaillé en lecture seule sur le dépôt et sur GitHub, et a vérifié les empreintes du dépôt au début puis à la fin de sa relecture. Il ne s'accorde pas la validation finale.

**Première relecture : favorable sous réserves**, sans constat bloquant ni correction de fond du mandat v1.1. Le relecteur a vérifié les points suivants :
- les 8 blocs du diff se rattachent tous aux onze points ;
- le reste du texte est identique à la v1.0, ce que confirme la reconstruction par `patch` ;
- les numéros de ligne du §16 sont exacts ;
- la liste M-18 est identique au test sur `main` ;
- les notes de lecture 5 à 8 sont légitimes et exactes ;
- la v1.0 est intacte ;
- l'index compte 27 empreintes sur 27 conformes ;
- la transcription et l'annexe de la clôture sont identiques aux messages ;
- les faits de la PR nº 34 et des trois exécutions de CI sont confirmés par `gh api` ;
- les restrictions sont respectées ;
- les quatre commandes rendent le code 0 dans sa copie.

**Traitement des constats**

| Constat | Gravité | Correction |
|---|---|---|
| MA-1 : sections « limites » et « points à décider » absentes du rapport du LOT-1N | majeur | §11 et §12 ajoutés ; l'archivage du mandat du LOT-1N y est soumis explicitement |
| MA-2 : annexe A annoncée mais absente | majeur | annexe A ajoutée, avec la mention de ses lignes de contexte vides |
| MA-3 : incertitudes résiduelles incomplètes dans la clôture du LOT-1M | majeur | quatre points ajoutés : énoncés mathématiques, polygones non symétriques au repos, durée de la suite (close par D3), outil de mutation |
| MI-1 : la v1.1 « ne modifie ni les critères, ni les conditions d'arrêt, ni les autorisations » est inexact à la lettre | mineur | bandeau de la v1.1, ligne d'index et §3 reformulés : le texte de C3, C9, §2, §12 et §15 change, pas leur portée |
| MI-2 : la règle du point 10 ne figurait pas dans la v1.0 | mineur | elle est désormais présentée comme un alignement sur la formulation de G-2 du livrable 5, dans la v1.1 (§14 et §16) et au §3 |
| MI-3 : le §16 omettait L3 et le retrait de « (numéro indicatif) » au point 4 | mineur | ligne du point 4 complétée |
| MI-4 : la clôture attribuait à D5 l'exigence d'une fiche et d'une décision propres | mineur | l'exigence est rattachée au rapport d'exécution (§2.1) ; D5 n'interdit que l'intégration à ce stade |
| MI-5 : réserve « d'après le code et les campagnes » absente pour les gardes inatteignables | mineur | réserve ajoutée, sous la forme « d'après le code et les campagnes de mutation » |

Les neuf observations de la première relecture (OB-1 à OB-9) n'exigeaient aucune correction ; elles sont consignées au §4.4 du rapport du relecteur.

**Relecture ciblée des corrections : favorable.** Les constats MA-1 à MA-3 et MI-1 à MI-5 sont levés, sans nouveau constat bloquant, majeur ni mineur. Quatre observations de forme (NO-1 à NO-4) ont été relevées, et plusieurs observations de la première relecture restaient ouvertes. Le coordinateur les a traitées après cette relecture, **sans nouvelle relecture**, par les retouches de forme suivantes :
- NO-1 : dans la clôture, « sans les redémontrer intégralement » ;
- NO-2 : ligne MI-5 ci-dessus précisée ;
- NO-3 : phrase sur les observations OB-1 à OB-9 ajoutée ci-dessus ;
- NO-4 : §11 précisé ;
- OB-2 : le motif de nommage est situé aux §4 et §14 de la v1.1 ;
- OB-5 : heure du commit de fusion ajoutée à la clôture ;
- OB-6 : étape « Traçabilité simulation (hors PR) » ajoutée à la clôture ;
- OB-7 : `git fetch origin main` rejoué ;
- OB-8 : ligne « chemins cités » du §6 corrigée.

Aucune de ces retouches ne touche le mandat v1.1, l'index ni la transcription. OB-9 (énoncés anticipés) est levée par la publication, dont les preuves figurent dans le compte rendu de fin de lot.

## 10. Restrictions du mandat

| Restriction | Respect | Preuve |
|---|---|---|
| Aucun changement dans `src/` ou `tests/` | oui | `git diff --stat origin/main -- src tests …` vide (§8) |
| Aucune modification du harnais, des workflows ou des contrats publics | oui | même commande sur `.claude`, `scripts`, `.github`, `CLAUDE.md` : vide ; aucun code touché |
| Aucune nouvelle étude mathématique | oui | la v1.1 ne contient que des corrections rédactionnelles (§3, annexe A) |
| Aucune intégration du noyau | oui | aucun code touché (D5) |
| Aucun arbitrage fonctionnel implicite | oui | les arbitrages ouverts sont seulement recensés dans la clôture |
| Aucune extension de la dérogation G-2 | oui | la clôture le rappelle ; le rappel du point 10 ne porte que sur le LOT-1M |
| Aucune suppression de branche | oui | `claude/lot-1m-noyau-geometrique-ct08` est toujours présente sur le dépôt distant |
| Statut de MEC-0005 inchangé | oui | aucun registre modifié (`docs/gameplay` : diff vide) |
| Aucune fusion | oui | PR en brouillon |

## 11. Limites et non vérifié

- **Notes de lecture 5 à 8.** Les points 5 à 8 visent des passages de la consolidation PA-1 / CT-08, qui reste hors dépôt. La v1.1 ne les corrige donc pas dans leur source : elle ajoute des notes de lecture. La consolidation elle-même n'est pas modifiée.
- **Annexe A.** Le diff de l'annexe A diffère de la sortie brute de `diff -u` sur deux points de forme : ses lignes de contexte vides n'ont pas d'espace initial, et ses en-têtes `---` et `+++` n'ont pas d'horodatage. Il reconstruit néanmoins exactement la v1.1 par `patch` (§6).
- **Motif de nommage des §4 et §14.** Le motif `…v1.0[-transcription].md` est conservé tel quel, puisqu'il ne fait pas partie des onze points.
- **Identité des messages.** Les deux messages du propriétaire ont été comparés au journal de session par le coordinateur. Le relecteur n'a pas eu accès au journal : il les a comparés aux copies extraites.
- **Vérifications portant sur le commit.** La CI de la PR, le diff du commit et le contrôle de traçabilité sur la description réelle de la PR figurent dans le compte rendu de fin de lot.

## 12. Points à décider par le propriétaire

1. **Archivage du mandat du LOT-1N** (`docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md` et sa ligne d'index). Il n'est pas listé parmi les travaux autorisés, mais il suit la gouvernance existante et la pratique des lots précédents (§4). Le relecteur y est favorable. Le ratifiez-vous ? Sinon, ce fichier et sa ligne d'index sont à retirer.
2. **Motif de nommage des §4 et §14** (`…v1.0[-transcription].md`), laissé tel quel dans la v1.1. Faut-il le corriger dans une version ultérieure ? C'est facultatif.
3. **Fusion de la PR du LOT-1N** : elle n'est pas autorisée et reste votre décision.

Conformément au mandat, **le lot suivant n'est pas engagé.**

## Annexe A — Diff de la version 1.0 à la version 1.1 du mandat du LOT-1M

Ce diff est produit par `diff -u`, sans espace initial sur les lignes de contexte vides. Appliqué par `patch` à `BASTION-MANDAT-LOT-1M-v1.0.md`, il reconstruit exactement `BASTION-MANDAT-LOT-1M-v1.1.md` (vérifié par `cmp`).

```diff
--- BASTION-MANDAT-LOT-1M-v1.0.md
+++ BASTION-MANDAT-LOT-1M-v1.1.md
@@ -1,15 +1,22 @@
-# LIVRABLE 4 — Projet de mandat d'implémentation du lot 1
+# Mandat d'implémentation du lot 1 (LOT-1M) — version 1.1

-> **Mandat v1.0 — autorisé par le propriétaire le 30 novembre 2026 (G-1 à G-4), sous réserve de la vérification des corrections par le coordinateur ; aucune fusion autorisée.**
+> **Mandat v1.1 — version rédactionnelle du 1er décembre 2026, publiée par le lot documentaire LOT-1N (décision D4 du propriétaire). Elle corrige les onze incohérences rédactionnelles recensées au §3 du rapport du LOT-1M (`docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`). Elle ne change pas le périmètre du LOT-1M. Ses retouches de l'en-tête, du §2, de C3, de C9, des §12, §14 et §15 et du tableau des mutants sont des rappels de règles existantes, des constats d'autorisations accordées ou des explicitations : elles ne changent la portée ni des critères d'acceptation, ni des conditions d'arrêt, ni des autorisations. Elle n'impose aucune exigence rétroactive. La version 1.0 (`BASTION-MANDAT-LOT-1M-v1.0.md`) reste la référence historique de l'autorisation initiale : le LOT-1M a été exécuté sur sa base. Le détail des corrections figure au §16.**
+>
+> Bandeau de la version 1.0, conservé pour mémoire : « Mandat v1.0 — autorisé par le propriétaire le 30 novembre 2026 (G-1 à G-4), sous réserve de la vérification des corrections par le coordinateur ; aucune fusion autorisée. »

-**BASTION — Mandat proposé : LOT-1M (numéro indicatif) — Noyau géométrique exact CT-08, premier lot**
+**BASTION — Mandat : LOT-1M — Noyau géométrique exact CT-08, premier lot**

 **En-tête**
-- Version 1.0 du 30 novembre 2026.
+- Version 1.1 du 1er décembre 2026, rédactionnelle. La version 1.0 du 30 novembre 2026 reste la référence historique de l'autorisation (G-1 à G-4).
 - Dépôt : `mengpo1/bastion`.
 - Référence : `main` = `6b5fb1a25e242908c29406fe6675d5631d9bc00f`, à revérifier au démarrage.
 - Nature : implémentation d'un **noyau géométrique interne, sans gameplay**. Ce n'est pas une implémentation de MEC-0005, qui reste `MODIFICATION-PROPOSEE`, `reportée`, `non commencé`.
 - Sources de preuve : livrables 1 et 3 de la consolidation, relecture A et sa validation B.
+- Lecture des sources (v1.1, points 5 à 8 du §16) :
+  - les étiquettes « non relue » et « [NOUVELLE — à relire] » du livrable 1, ainsi que les en-têtes de son §1.18, sont antérieures à la validation B : la matrice des preuves (livrable 3), actualisée après cette validation, fait foi ;
+  - l'écart E-a, noté « à confirmer par le validateur » au livrable 1, est confirmé par la validation B ;
+  - pour l'écart E-f, la formulation exacte est celle du §7 : `==` n'est défini que pour `Vec` et `Box`, et pour `Surd` et `Rational` c'est l'`Equals` hérité qui est en cause ;
+  - la synthèse, le verdict et la section « Non vérifié » de la consolidation v2, restés dans leur état de la v1, ne font pas partie du mandat.

 ## 1. Objet
 Ajouter des fonctions internes, pures et exactes dans ℚ(√2), qui calculent pour une paire (mobile K, occupant immobile Q) :
@@ -43,11 +50,11 @@
 - Effet : tous les types `internal` deviennent visibles des tests. Le client Godot n'est pas ami de l'assembly.
 - Les constats historiques du type « aucun `InternalsVisibleTo` dans `src/` » figurent, à `4b3c627`, dans `LOT-1D-PROTOTYPE-GODOT-RELECTURE.md` L53, `LOT-1F-SCENARIOS-MOUVEMENT-RELECTURE.md` L53 et L257, et `LOT-1F-SCENARIOS-MOUVEMENT.md` L405. Le rapport du lot signale que ces constats historiques ne valent plus sur ce point (seul ami : `Bastion.Simulation.Tests`) ; les rapports antérieurs ne sont pas modifiés (C2).

-*Variantes déconseillées*
+*Variantes déconseillées* (sans objet depuis G-3, qui accorde l'option A ; conservées pour mémoire)
 - Tests par réflexion, sans modifier aucun fichier : fragiles, puisqu'ils se lient à des noms en chaînes.
 - Rendre le noyau public : c'est une nouvelle surface publique, hors mandat.

-Si aucune option n'est autorisée, le noyau ne peut pas être testé : **arrêt**.
+Condition sans objet depuis G-3, conservée pour mémoire : si aucune option n'avait été autorisée, le noyau n'aurait pas pu être testé, et le lot se serait arrêté.

 ## 3. Périmètre exact

@@ -310,7 +317,7 @@
 | M-15 | Pose finale non contrôlée | K 600×800 au cap N, rotation horaire N → NE, Q = [340, 370] × [50, 70] : départ séparé, quatre secteurs vides, seule K(NE) chevauche |
 | M-16 | Égalité `= R²` remplacée par `≤ R²` | Construction A, certificats |
 | M-17 | Test « pied ∈ arête » supprimé | Q = [500, 2500] × [100, 300] |
-| M-18 | sin ≥ 0 accepté comme intérieur | Contact initial coin/sommet : K 600×800 au cap N, rotation horaire de 90°, Q = [300, 2000] × [−2000, −400] ; le mutant ajoute une entrée (1, 0, coin 0) |
+| M-18 | sin ≥ 0 accepté comme intérieur | Contact initial coin/sommet : K 600×800 au cap N, rotation horaire de 90°, Q = [300, 2000] × [−2000, −400]. Liste attendue exacte : [`StartPose` (1, 0) ; `CornerOnVertex` (7/25, 24/25), coin 3, en (300, −400)]. Le mutant y ajoute une entrée (1, 0, coin 0), de même couple (cos, sin) que `StartPose` : le test compare la liste exacte, `Kind` compris |
 | M-19 | cos ≥ cos θ_f accepté | D-8 d |
 | M-20 | Ordre du produit vectoriel inversé | D-8 a, cas antihoraire |
 | M-21 | Tri par cos croissant | D-8 a |
@@ -334,7 +341,7 @@

 **C2 — Diff.** `git diff --name-status origin/main...HEAD` ne montre que des ajouts (A) de fichiers autorisés. Aucune ligne M, D ou R, sauf `docs/mandates/README.md` (AN-1).

-**C3 — Visibilité.** Tout type ajouté est `internal` (ou imbriqué `private`). La surface publique est inchangée par construction : aucun fichier existant n'est modifié.
+**C3 — Visibilité.** Tout type ajouté est `internal` (ou imbriqué `private`). La surface publique est inchangée par construction : aucun fichier existant n'est modifié, hors la ligne d'index de `docs/mandates/README.md` (AN-1), sans effet sur le code.

 **C4 (corrigé) — Exactitude.**
 - `LC_ALL=C.UTF-8 git grep -n -i -E "\b(double|float|decimal)\b|Math\.|MathF\.|epsilon|toleran|toléran"` sur les nouveaux fichiers de `src/` ne renvoie rien. Les commentaires comptent (« tolérance », « racine double » seraient trouvés) : un faux positif se corrige en reformulant le commentaire.
@@ -385,7 +392,7 @@
 - L'ancienne fonction (f) est supprimée.
 - Tests : E-19 donne `Overlaps` vrai et aucun angle ; Q segment, rotation de 225°, vecteur nul et `RotationSense.None` lèvent chacun une exception.

-**C9 — Oracles indépendants.** Les oracles O1 à O6 concordent sur tous les cas du critère C6 et sur les énumérations.
+**C9 — Oracles indépendants.** Les oracles O1 à O7 concordent sur tous les cas du critère C6 et sur les énumérations.

 **C10 — Métamorphisme.** NV-5 (a) à (e), dans ses énoncés corrigés après validation B (§1.18), est vérifié sur les énumérations.

@@ -402,8 +409,9 @@
 ## 12. Conditions d'arrêt
 - Échec d'un test du lemme L, de C1 ou de C3 (a)(b) : arrêt et analyse contradictoire.
 - Désaccord entre le noyau et un oracle sur un cas exact : arrêt. Aucune correction par tolérance.
+- Absence de témoin O7 à la profondeur fixée : arrêt et analyse (règle déjà posée au §10.1, O7, reprise ici).
 - Besoin d'une quantité hors de ℚ(√2), ou d'une extension de `Surd`.
-- Besoin de modifier un fichier existant, de créer un type public ou d'utiliser une notion de gameplay.
+- Besoin de modifier un fichier existant (hors la ligne d'index de `docs/mandates/README.md` autorisée par AN-1), de créer un type public ou d'utiliser une notion de gameplay.
 - Contradiction avec un énoncé consolidé (contre-exemple à P-CE1 ou à D-5′) : arrêt et rapport, sans modification silencieuse.
 - Avertissement d'analyse imposé par `TreatWarningsAsErrors` sur des types internes non utilisés en production (par exemple CA1812, [Non vérifié]) : ne pas le neutraliser par `#pragma` sans le signaler ; arrêt et décision.
 - Échec de la CI Godot ou du harnais sans explication.
@@ -424,6 +432,7 @@
 - **Commits** sur cette branche seulement. Push et PR **brouillon** seulement avec AN-4. Aucune fusion.
 - **Traçabilité.** La description de la PR contient, seule sur sa ligne, sans puce, gras ni backticks :
   `Traçabilité simulation : TECHNIQUE — noyau géométrique exact interne (CT-08), sans gameplay ni appel depuis le moteur existant`
+  - Aucune autre ligne de traçabilité ne figure dans la description (formulation de G-2 au livrable 5 de la consolidation).
 - **Rapport** : `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md`. Il contient :
   - le résumé et la liste des fichiers ;
   - les commandes, sorties et codes de sortie ;
@@ -436,5 +445,30 @@
 - **Registre** inchangé ; MEC-0005 inchangée.
 - Le mandat autorisé est versionné sur la branche du lot sous `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0[-transcription].md` (A), avec une ligne d'index dans `docs/mandates/README.md` (M) (`CLAUDE.md` §1 ; chemins protégés ; écriture accordée par le propriétaire : G-1).

-## 15. Autorisations nommées requises
-AN-1 à AN-4, auxquelles s'ajoute AN-5 seulement si l'on souhaite un outil de mutation (§2).
+## 15. Autorisations nommées
+AN-1 à AN-4 sont accordées (G-1 à G-4, 30 novembre 2026). AN-5 n'a pas été demandée (§2).
+
+## 16. Historique des versions
+
+| Version | Date | Nature | Statut |
+|---|---|---|---|
+| 1.0 | 30 novembre 2026 | Extrait mécanique du livrable 4 de la consolidation v2 (lignes 551 à 990) | Autorisée (G-1 à G-4). Référence historique de l'autorisation ; le LOT-1M a été exécuté sur sa base et fusionné par la PR nº 34. |
+| 1.1 | 1er décembre 2026 | Version rédactionnelle (LOT-1N, décision D4) | Corrige les onze incohérences ci-dessous. Elle ne crée aucune règle de jeu, aucune exigence rétroactive ni aucun changement du périmètre historique du LOT-1M. |
+
+**Correspondance des corrections.** La numérotation est celle du tableau du §3 du rapport du LOT-1M. Les lignes de la v1.0 sont celles de `BASTION-MANDAT-LOT-1M-v1.0.md`.
+
+| N° | Incohérence | Emplacement en v1.0 | Correction en v1.1 |
+|---|---|---|---|
+| 1 | C9 cite « O1 à O6 » alors que O7 existe ; la règle d'arrêt de O7 manque au §12 | C9 (L388) ; §12 (L402–L410) ; O7 au §10.1 (L266) | C9 cite « O1 à O7 » ; la règle d'arrêt de O7, déjà posée au §10.1, est reprise au §12 |
+| 2 | C3 et le §12 ignorent l'exception de la ligne d'index du README, autorisée par AN-1 | C3 (L337) ; §12 (L406) | l'exception AN-1, déjà énoncée au §2, à C2 et au §13, est rappelée dans C3 et au §12 |
+| 3 | « Variantes déconseillées » et « si aucune option n'est autorisée … arrêt » n'ont plus d'objet | §2 (L46, L50) | marqués « sans objet depuis G-3 », conservés pour mémoire |
+| 4 | Les titres « Projet de mandat » et « Mandat proposé » ne correspondent pas au bandeau | L1, L3 (bandeau), L5 (dont le retrait de « (numéro indicatif) ») ; en-tête (L8) | titres et en-tête de version 1.1 ; bandeau de la v1.0 conservé en citation |
+| 5 | Étiquettes « non relue » et « [NOUVELLE — à relire] » du livrable 1 non actualisées | hors du texte du mandat (livrable 1 de la consolidation) | note de lecture dans l'en-tête : la matrice validée fait foi |
+| 6 | Écart E-a « à confirmer par le validateur » | hors du texte du mandat (livrable 1, §1.17) | note de lecture : confirmé par la validation B |
+| 7 | E-f laisse entendre que `==` existe pour `Surd` | hors du texte du mandat (livrable 1, §1.17) ; le §7 du mandat (L213) est déjà exact | note de lecture qui renvoie au §7, inchangé |
+| 8 | Synthèse, verdict et « Non vérifié » de la consolidation v2 restés dans l'état de la v1 | hors du texte du mandat | note de lecture : ces sections ne font pas partie du mandat |
+| 9 | M-18 : la liste attendue contient aussi (7/25, 24/25) au coin 3 | tableau des mutants, §10.6 (L313) | liste attendue exacte écrite, et comparaison exacte `Kind` compris |
+| 10 | « aucune autre ligne de traçabilité » ne figure qu'en G-2 (livrable 5 de la consolidation) | §14 (L426) | alignement du §14 sur cette formulation de G-2, ajouté sous la ligne de traçabilité ; la PR nº 34 la respectait déjà |
+| 11 | Le §15 parle d'autorisations « requises » | §15 (L439–L440) | titre et texte : AN-1 à AN-4 accordées, AN-5 non demandée |
+
+Le reste du texte est identique, octet pour octet, à la version 1.0.
```
