> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.

> **Lecture chronologique :** §1 à §5 : préparations anciennes, 89 critères ; §6 : v0.5, 96 critères ; §7 : v0.6, 99 critères et rapport v0.5 ; **§8 : nouvelle relecture indépendante v0.6 et état préparatoire v0.7, 100 critères**. Les anciennes descriptions sont historiques et ne doivent pas être appliquées comme statut actuel.

# Bastion — LOT-1K v0.8 — Historique des contrôles et revues

## 1. Vérifications effectuées dans cette préparation

- Archive initiale du LOT-1K du 27 novembre retrouvée, six fichiers contrôlés par liste ZIP puis copiés **sans changement** sous `historique-v0.1-2026-11-27/`.
- Lecture **en direct, sans écriture**, du dossier `docs/reviews/LOT-1J-CONCEPTION-UNITES-CAMPS.md`, du registre `docs/gameplay/GAMEPLAY-DECISIONS.md` (passage MEC-0003 et MEC-0004) et des règles `CLAUDE.md` de Bastion.
- Les arbitrages A-1 à A-10.6 sont intégrés aux textes courants de conception. Les anciennes rubriques B-01 à B-06 de la v0.1 sont requalifiées selon leur état désormais décidé, en distinguant les **détails non tranchés**.
- Matrice de 58 anciens critères relue et mise à jour ; **31 nouvelles lignes**, total **89**. Nombre de lignes vérifié par script ; aucune assertion de réussite des tests n'est faite.
- Aucun changement GitHub, aucune branche, aucun commit, push, PR, code, suite xUnit, Godot ou harnais.

## 2. Rapport d'anomalies RK-01 à RK-24 — limitation de preuve

Le dossier historique signale une relecture indépendante de Claude Code : **24 observations** dénommées RK-01 à RK-24 (3 bloquantes, 8 majeures, 10 mineures, 3 observations). **La synthèse de la relecture v0.2 datée du 29 novembre est maintenant jointe** sous `sources/` ; elle indique 7 RK corrigés, 13 partiels et 4 ouverts. **La pièce primaire des 24 RK et les 317 lignes annoncées de la revue v0.2 ne sont pas physiquement présentes ici**, donc leur clôture ne peut pas être certifiée indépendamment. Les corrections sont conçues pour les points connus, sans annoncer leur clôture individuelle.

| Points connus par résumé | Traitement de préparation |
|---|---|
| RK-01, RK-05 — validation et options d'origine QO | Ratification A-1 nouvelle ; synthèses QO-01..07 restent non verbatim ; traces disponibles des QO-08..17 conservées |
| RK-02 — aptitude vs épuisement | A-2 appliquée : 0 TU/énergie ≠ inaptitude |
| RK-03 — réutilisation MEC-0003 | A-3 : A1–A3/A5–A9 applicables, A4 non reprise en bloc ; tests de parité à prévoir |
| RK-04 — preuve de mandat | Autorisation documentaire antérieure signalée ; sa pièce d'origine hors archive reste à joindre si exigée par la revue |
| RK-06 — collision seulement diagonale | A-5 inclut orthogonales, diagonales, rotations préparatoires et positions stables |
| RK-07 — repli diagonal | A-6 exclut essai automatique après blocage imprévu du passage retenu |
| RK-08 — périmètre du premier incrément | A-4, A-7, exclusions claires et datées |
| RK-09 — tests de fonctionnalités exclues | `X` dans matrice pour réveil, surcharge, autres scénarios exclus |
| RK-10 — références manquantes | **Non clos dans v0.2** (RV-04) ; table de renvois détaillée ajoutée à la fiche v0.4, à faire vérifier par le relecteur |
| RK-11 — métadonnées MEC-0005 | A-8 : `MODIFICATION-PROPOSEE`, `reportée`, périmètre aucun gameplay, non commencé |
| RK-12 à RK-24 | Classement partiel ou ouvert selon la revue transmise, **sans les constats intégraux** ; impossible de certifier leur traitement sans rapport original |

## 3. Points à remettre au relecteur indépendant

1. Lire **les deux versions** et le rapport RK original, pour identifier les éventuelles contradictions résiduelles, sans confondre historique et spécification courante.
2. Contrôler chacune des 24 anomalies RK-01..24 : reproduire la preuve, localiser dans v0.2 la correction ou déclarer le point non clos.
3. Auditer la compatibilité du modèle plat/mono-unité de MEC-0003, notamment A2/A3/A5/A7/A9 et les exclusions spécifiques A4.
4. Comparer le déclenchement nouveau de récupération avec le contrat inchangé de MEC-0004.
5. Tester conceptuellement la séparation des connaissances par **observateur** et les vues de **camp**, sans ajouter de partage automatique.
6. Vérifier que les tests de réveil, combats, surcharge, transitions de posture et événements pendant un pas engagé ne figurent pas parmi les résultats exécutables obligatoires du premier incrément.
7. Signaler toute règle technique non décidée présentée à tort comme une validation du propriétaire.

## 4. Verdict honnête

**Préparation documentaire v0.4 disponible hors dépôt.** Une revue indépendante **de la v0.2** a été transmise et constate trois blocages ; **la v0.4 n’a pas été revue indépendamment**. Les 24 anomalies historiques ne sont pas déclarées closes. MEC-0005 n'est pas globalement acceptée, inscrite ou implémentable. Toute action dans GitHub est soumise à un mandat distinct.

## 5. Relecture v0.2 effectivement reçue le 29 novembre 2026

- Trois **bloquantes** RV-01, RV-02, RV-03 et trois **majeures** RV-04, RV-05, RV-06, selon le rapport transmis.
- RV-07 à RV-17 : mineures et observations, avec le suivi détaillé `09-SUIVI-ANOMALIES-RV-RK.md`.
- Huit décisions propriétaire restent ouvertes : B-1 à B-8.
- **La revue ne vise pas la v0.4**. Toute conclusion de conformité de la v0.4 exige une nouvelle revue indépendante.

## 6. Ratification B et contrôles v0.5

- **29 novembre 2026** : B-1 à B-8 validés expressément par le propriétaire, texte reproduit dans `sources/VALIDATION-B1-B8-2026-11-29.md`. Les formulations anciennes ne sont pas reconstruites ; le témoin v0.4 doit être conservé.
- Les contradictions de portée signalées en RV-01 (connaissances) et RV-02 (boucle sans joueur apte) ont désormais des **décisions documentaires** B-2/B-3 ; leur implémentation concrète et leur conformité demeurent à auditer indépendamment.
- La preuve primaire des RK-01 à RK-24 et le rapport complet de 317 lignes revendiqué restent absents ; les statuts historiques des RK ne sont pas requalifiés sans vérification.
- La matrice prévisionnelle contient désormais 96 critères, **sans réalisation ni exécution de tests**. Les vérifications syntaxiques/structurelles seules sont décrites dans `12-AUTOCONTROLE-v0.5.md`.
- **Aucun contrôle indépendant de la v0.5 n'a eu lieu** et aucune autorisation d'implémentation ou de publication n'est donnée.

## 7. Relecture indépendante v0.5 reçue le 29 novembre 2026 — état de v0.6

Le relecteur a conclu **v0.5 non conforme pour inscription**, avec un blocage de provenance (RW-01), une majeure (RW-02) et RW-03 à RW-12 (mineures/observations). Il a rapporté : RK 13 corrigés / 9 partiels / 2 ouverts (RK-19, RK-21), RV 13 corrigés / 4 partiels / aucun ouvert. Il s'agit de **ses constats à la date de la v0.5**, non d'un verdict v0.6. La restitution fournie par le propriétaire revendique 357 lignes et SHA-256 `9fe0c9d8…a52e`, mais **le fichier primaire intégral à 357 lignes n'est pas dans ce paquet**. Une synthèse fidèle des constats partagés est archivée dans `sources/RELECTURE-LOT-1K-v0.5-CONSTATS-TRANSMIS.md` ; elle n'est pas présentée comme l'original.

- **RW-01 :** le message B existe dans la conversation de l'orchestrateur ; la transcription reste non vérifiable par le journal Claude Code. Seule une attestation du propriétaire directement vérifiable par ce relecteur lèvera ce blocage selon ses exigences.
- **RW-02 :** S9 et S11 restitués sans condition pour une marche du camp Joueur ; B-2 porte sur les mémoires des autres unités.
- **RW-03/RW-05 :** texte A-1 v0.4 rétabli ; portée B-1 documentée sans restriction artificielle à deux fichiers.
- **RW-04 :** archives originales v0.2, v0.3 et v0.4 fournies avec SHA-256 ; égalité des 17 QO v0.2/v0.4 et des 14 A hors A-1 contrôlée.
- **RW-06 à RW-12 :** renvois, suivis, classements de tests, motifs non décidés, sources absentes et autocontrôles historiques qualifiés.

**Aucun verdict indépendant sur v0.6**, aucun test exécutable produit/lancé, aucun fichier GitHub modifié. MEC-0005 reste globalement reportée.

## 8. Relecture indépendante de v0.6 reçue le 29 novembre 2026 — préparation v0.7

Le relecteur conclut : **aucune anomalie bloquante**, une anomalie **majeure rédactionnelle RX-01** (condition indue sur S9/S11 dans `11:25`, `11:28`, `02:65`), et RX-02 à RX-07, mineures/observations. Il n’autorise ni inscription ni implémentation.

Dernier état rapporté **pour v0.6**, pas un résultat de revue v0.7 :

| Série | Corrigées | Partielles | Ouvertes |
|---|---:|---:|---:|
| RW-01..RW-12 | 9 | 3 (RW-02, RW-09, RW-11) | 0 |
| RV-01..RV-17 | 15 | 2 (RV-01, RV-16) | 0 |
| RK-01..RK-24 | 16 | 6 (RK-01, RK-04, RK-05, RK-11, RK-13, RK-15) | 2 (RK-19, RK-21) |

Le relecteur confirme avoir reçu directement dans sa session le message de validation B-1..B-8 du propriétaire à **11:23:38 UTC**. **RW-01 est levée sur ce point**. Il ne certifie pas pour autant le rattachement exact de cette confirmation à un exemplaire déterminé du ZIP v0.6, dont l’empreinte est `218e1c332125683de4784b5876fde7654aa406ef4990cf3b402ff80d93653ca1` : cette précision facultative demeure non attestée (D-1).

**Rectification de preuve RX-04 :** le rapport initial de 24 anomalies avait bien été **remis au propriétaire le 27 novembre 2026 à 17:36:41 UTC**, selon le relecteur. Ce n’est pas la même chose que sa disponibilité dans les fichiers accessibles à l’orchestrateur lors de la création de la v0.5/v0.6. Les affirmations historiques disant que le propriétaire ne l’avait pas reçu sont corrigées par cette note et ne doivent plus être répétées.

L’extrait de conclusions de relecture v0.6 disponible à l’orchestrateur est conservé dans `sources/RELECTURE-LOT-1K-v0.6-COMPTE-RENDU-TRANSMIS.md` ; **ce n’est pas le rapport primaire complet annoncé de 362 lignes**. Les corrections proposées dans v0.7 sont suivies sous `15-SUIVI-RX01-RX07-v0.7.md`. Aucun verdict de revue indépendante sur v0.7 et aucun résultat de tests exécutables ne sont revendiqués.

## 9. Relecture indépendante ciblée de v0.7 (rapport communiqué le 29 novembre 2026)

Le rapport attribué au même relecteur, annoncé à **224 lignes**, empreinte SHA-256 abrégée `304b175e…b57c`, conclut à **aucune anomalie bloquante** et **aucune nouvelle décision de conception**. Il juge v0.7 conforme comme base de travail **hors dépôt**, sous réserve de corrections de rédaction. Le présent dossier ne contient qu’une **restitution des constats transmis dans la conversation**, sous `sources/RELECTURE-LOT-1K-v0.7-CONSTATS-TRANSMIS.md`, et non un fichier primaire auquel appliquer son empreinte complète.

| Série | Corrigées à la relecture v0.7 | Partielles | Ouvertes |
|---|---:|---:|---:|
| RX-01 à RX-07 | 6 | 1 (RX-02) | 0 |
| RW-01 à RW-12 | 11 | 1 (RW-11) | 0 |
| RV-01 à RV-17 | 16 | 1 (RV-16) | 0 |
| RK-01 à RK-24 | 17 | 6 (RK-01, RK-04, RK-05, RK-11, RK-13, RK-15) | 1 (RK-21) |

Les observations **RY-01 à RY-06** et les détails résiduels RK-11/13/15/19/21 sont pris en charge par la préparation v0.8 ; leur clôture n’est **pas** déclarée indépendamment par le rédacteur. La validation B-1..B-8 est reconnue ; les réserves facultatives E-1 (rattachement à l’archive) et E-2 (mandat LOT-1K v1.0) restent non validées. Aucun code ni registre n’a changé.
