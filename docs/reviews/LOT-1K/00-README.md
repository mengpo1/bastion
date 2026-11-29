# Bastion — LOT-1K — Révision documentaire v0.8 après relecture ciblée de v0.7

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**Date de préparation : 29 novembre 2026.** **Version d’origine hors dépôt ; copie d’archivage sur branche documentaire.** MEC-0005 : `MODIFICATION-PROPOSEE` ; décision globale `reportée` ; état d'implémentation `non commencé`. Les validations QO, A et B sont des **sous-décisions de conception** ; elles ne valident pas globalement la mécanique.

## Verdict de la relecture indépendante v0.7

Le relecteur conclut à **aucune anomalie bloquante**, **aucune décision nouvelle de conception**, et considère la v0.7 **conforme comme base documentaire hors dépôt**, sous réserve de corrections rédactionnelles. Les points RY-01 à RY-06, RK-11/13/15/19/21 et les réserves de preuve sont consignés dans `sources/RELECTURE-LOT-1K-v0.7-CONSTATS-TRANSMIS.md`.

## Corrections apportées dans la présente v0.8

- **RY-01 :** aucune promesse temporelle « immédiatement » pour S9/S11 ; communication au Joueur lors des rencontres couvertes maintenue sans condition supplémentaire.
- **RY-02/03 :** confirmation B du 29 novembre à 11:23:38 UTC correctement distinguée d’une preuve de rattachement cryptographique au ZIP ; note `13-` marquée historique ; suivi `15-` rectifié.
- **RY-04/05/06 :** Q4.16 ne supprime pas les connexions spéciales, exclues du premier incrément par A-4 ; commentaires d'origine correctement attribués ; T1K-100 identifié comme conséquence de B-7/A-10.6.
- **RK-11/13/15/19/21 :** fiche au format de registre **projeté**, statuts de TJ-08/T1K-32/TJ-16 adaptés, **sept groupes de recouvrements de tests identifiés**, et ES-09 (« tour adverse ») situé dans la structure de trois phases, sans implémentation d’esquive.
- Les **100 critères de tests prévisionnels** et les identifiants historiques sont conservés. Aucun résultat d’exécution n’est revendiqué.

## Principaux fichiers de lecture

- `01-DECISIONS-PROVENANCE.md`, `06-ARBITRAGES-COMPLEMENTAIRES.md`, `11-ARBITRAGES-B1-B8-VALIDES.md` : contenu des décisions, limites de provenance.
- `02-CONSOLIDATION-CORRIGEE.md`, `03-MEC-0005-FICHE-PROPOSEE.md` : spécification préparatoire.
- `04-MATRICE-TESTS-PREVISIONNELS.md` : 100 scénarios documentaires, leurs statuts et les recouvrements de couverture.
- `05-ETAT-DES-REVUES.md`, `09-SUIVI-ANOMALIES-RV-RK.md`, `17-SUIVI-RY01-RY06-v0.8.md` : chronologie, état rapporté par les relectures, corrections v0.8.
- `07-MANDAT-REVUE-INDEPENDANTE-PROPOSE.md` : proposition de revue ciblée v0.8, **non exécutée** ; les mandats précédents sont conservés sous `historique-mandats/`.
- `18-AUTOCONTROLE-v0.8.md` : contrôles effectivement réalisés sur cette archive.
- `sources/` : transcription B conservée, archives v0.2/v0.3/v0.4 et pièces de suivi. Le document de revue v0.7 inclus est une **restitution des constats transmis**, pas le fichier primaire revendiqué de 224 lignes ou une vérification de son SHA entier.
- `historique-v0.1-2026-11-27/`, `temoin-v0.4/` : pièces historiques conservées.

## Conditions et réserves

La relecture indépendante de v0.7 **n'est pas une relecture de la v0.8**. Les éléments E-1 (rattachement explicite confirmation/ZIP) et E-2 (autorisation du mandat LOT-1K v1.0) sont **facultatifs et non validés**. Une autorisation spécifique serait requise pour **toute inscription documentaire au registre, écriture dans le dépôt ou implémentation**.

**Aucun fichier GitHub, registre, branche, code, test exécutable, commit, push, PR ou fusion n'a été modifié ou créé dans ce travail.**

## Pièces publiées par le mandat documentaire LOT-1K

Les liens ci-dessous désignent uniquement les fichiers inclus dans la branche documentaire. Aucun dossier source brut ni ancienne archive ZIP n'est publié.

- [00-README.md](00-README.md)
- [01-DECISIONS-PROVENANCE.md](01-DECISIONS-PROVENANCE.md)
- [02-CONSOLIDATION-CORRIGEE.md](02-CONSOLIDATION-CORRIGEE.md)
- [04-MATRICE-TESTS-PREVISIONNELS.md](04-MATRICE-TESTS-PREVISIONNELS.md)
- [05-ETAT-DES-REVUES.md](05-ETAT-DES-REVUES.md)
- [06-ARBITRAGES-COMPLEMENTAIRES.md](06-ARBITRAGES-COMPLEMENTAIRES.md)
- [11-ARBITRAGES-B1-B8-VALIDES.md](11-ARBITRAGES-B1-B8-VALIDES.md)
- [17-SUIVI-RY01-RY06-v0.8.md](17-SUIVI-RY01-RY06-v0.8.md)
- [18-AUTOCONTROLE-v0.8.md](18-AUTOCONTROLE-v0.8.md)

- [Manifeste SHA-256](SHA256SUMS-LOT-1K.txt)
- [Fiche MEC-0005 proposée au registre](../../gameplay/GAMEPLAY-DECISIONS.md) — décision globale **reportée**.
