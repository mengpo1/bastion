# BASTION — Mandat LOT-1W-T4a-R1 — clôture v1.0

## 1. Références et autorisation

- Dépôt : `mengpo1/bastion`.
- PR 56 : fusionnée par l'orchestrateur, par commit de fusion, après contrôle de la tête autorisée `4e8a704a7af49ee2c03170163fa5a9eb61dd65b5` et de la CI verte.
- Commit de fusion : `b9febba9cda56e3d1624fdb63f073fe8fa836559`.
- CI de la tête : runs 51561041000, 51561046800, 51561050804, réussis.
- CI de main après fusion : run 51564183634, en cours au moment de la rédaction. En vérifier la conclusion réelle avant d'entamer la clôture ; en cas d'échec, arrêter et rendre compte.
- Autorisation du propriétaire du 24 décembre 2026 :

> BASTION — Clôture T4a-R1 — Option A. J'autorise la fusion de la PR 56 au commit 4e8a704, l'actualisation de MEC-0008, l'archivage de la réception et l'inscription du caractère exclusivement debug des visualisations. P-1 reste soumis à un mandat distinct.

La fusion est déjà effectuée. Ne pas la répéter.

## 2. Réception à archiver

Archiver cette réception du propriétaire, sans modifier ses termes, en distinguant les déclarations de réception des preuves automatiques. Si elle est archivée comme transcription de conversation, l'indiquer conformément au protocole du dépôt, avec provenance et SHA-256. Ne pas prétendre posséder un original fichier inexistant.

```text
BASTION — Réception T4a-R1 — PR 56 — 4e8a704

R1 — Identification du tir initial et des deux ripostes de H3 et H4 : Conforme

VIS-1 — Distinction visuelle entre un tir normal et une riposte : Conforme

VIS-2 — Identification du tireur, de la cible et de l'ordre des tirs : Conforme

VIS-3 — Lisibilité lors d'une marche interrompue (R2 ou R3) : Conforme

VIS-4 — Lisibilité des ripostes alliées pendant la phase ennemie : Conforme

VIS-5 — Absence d'affichage des probabilités ennemies : Conforme

VIS-6 — Absence de chevauchements réellement gênants : Conforme

Observations générales : Pour information : Ces systèmes de visualisation sont là pour le debug seulement
Fusion : à décider après examen.
```

La décision de fusion a été donnée ensuite (§1). Rapprocher ces 7/7 contrôles ciblés des 11/13 essais conformes de la réception initiale sur `6f5b9b4` (écarts R1 et VIS, levés par R1). Ne pas présenter les 13 essais comme tous rejoués sur la tête corrigée.

## 3. Travail exclusivement documentaire

Après confirmation de la CI de main, partir de main à jour sur la branche dédiée `claude/lot-1w-t4a-cloture` (ou branche imposée par la session, à signaler).

1. Archiver ce mandat et la décision du propriétaire, indexer les pièces et vérifier leurs empreintes SHA-256.
2. Actualiser l'état de MEC-0008 : T4a et R1 implémentés, réception favorable et intégrés ; conserver le texte historique et la traçabilité. Mentionner les ripostes sans overwatch comme mécanisme provisoire d'essai, conformément à T4A-R1-01 à T4A-R1-05. Ne pas redéfinir les règles de gameplay ni trancher les questions ouvertes de l'overwatch.
3. Inscrire explicitement que les visualisations détaillées des tirs et des ripostes (traits, numéros, cartouches, indications du bandeau) sont destinées au debug et à la validation du gameplay, et ne valent pas validation de l'interface définitive. Ne pas retirer ou modifier ces visualisations.
4. Rédiger `docs/reviews/LOT-1W-T4A-CLOTURE.md` : références, réception, résultats CI effectivement vérifiés, limites résiduelles et suites. Inclure l'absence de changement fonctionnel.
5. Conserver P-1, P-2 à P-5, T2 et le mandat overwatch non commencés. P-1 sera soumis à un mandat distinct.

## 4. Contrôles et livraison

- Vérifier que le diff de clôture est limité à la documentation et que les textes historiques sont conservés.
- Vérifier les transcriptions, l'index, leurs empreintes et la traçabilité ; exécuter les contrôles documentaires et du harnais applicables.
- Relecture indépendante du diff final, lecture seule ; corriger les écarts et contre-vérifier si nécessaire.
- Commettre sur la branche dédiée, sans toucher directement à main.
- Présenter le SHA, les résultats des contrôles, le rapport et les éventuelles réserves. La publication de la branche et l'ouverture d'une PR en brouillon nécessitent l'autorisation de push explicite du propriétaire si elle n'a pas encore été donnée. La fusion de cette nouvelle PR nécessitera une autorisation distincte.

## 5. Exclusions et arrêt

Aucun changement du moteur, du client, des tests, de la CI, du harnais ou de CLAUDE.md. Aucun équilibrage. Aucun rebase, force-push ni suppression de branche. Aucun développement d'overwatch, de penché ou d'IA. Aucun enchaînement automatique.

S'arrêter après livraison de la clôture documentaire.
