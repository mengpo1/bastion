# Bastion — LOT-1M : compte rendu de clôture

**Date de clôture :** 1er décembre 2026.

**Objet :** clôture du LOT-1M, « noyau géométrique exact interne (CT-08) », après la fusion de la PR nº 34. Ce compte rendu a d'abord été remis au propriétaire dans la conversation le 1er décembre 2026. Il est versionné ici par le lot documentaire LOT-1N (`docs/mandates/BASTION-MANDAT-LOT-1N-v1.0-transcription.md`).

**Décisions du propriétaire :** message « BASTION — Clôture du LOT-1M » du 2026-12-01T08:47:41.649Z (horodatage du journal de session), reproduit mot pour mot en annexe A.

**Documents du lot :**

| Rôle | Document |
|---|---|
| Mandat, référence historique de l'autorisation | `docs/mandates/BASTION-MANDAT-LOT-1M-v1.0.md` |
| Mandat, version rédactionnelle 1.1 (LOT-1N) | `docs/mandates/BASTION-MANDAT-LOT-1M-v1.1.md` |
| Rapport d'exécution | `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md` |
| Relecture indépendante | `docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08-RELECTURE.md` |

## 1. Décisions du propriétaire

| N° | Décision | Suite donnée |
|---|---|---|
| D1 | Fusion de la PR nº 34 autorisée | fusion faite le 1er décembre 2026 (§3) |
| D2 | Conservation de la couverture actuelle de C1, sans énumération supplémentaire des quatre directions | aucune modification des tests |
| D3 | Durée actuelle de la suite de tests acceptée | aucune modification des tests |
| D4 | Principe d'une version 1.1 du mandat accepté, dans un futur lot exclusivement documentaire ; la version 1.0 demeure la référence historique | version 1.1 publiée par le LOT-1N |
| D5 | Aucune intégration du noyau dans le moteur autorisée à ce stade | aucune intégration |

## 2. Contrôles préalables à la fusion

Les cinq contrôles demandés étaient conformes, sans aucun écart.

| Contrôle | Constat |
|---|---|
| Tête de la PR nº 34 | `1949f1374dfd7c8e369b35b5ac65f04e425a4c25`, inchangée |
| `main` | `6b5fb1a25e242908c29406fe6675d5631d9bc00f`, la référence attendue |
| CI de la tête | exécutions « build-test » réussies : [46507307140](https://github.com/mengpo1/bastion/actions/runs/46507307140) (push) et [46507334248](https://github.com/mengpo1/bastion/actions/runs/46507334248) (PR) |
| Commentaires et conflits | 0 revue et 0 commentaire ; PR fusionnable sans conflit (`mergeable_state` : `clean`) |
| Périmètre | les 20 fichiers de la PR sont identiques au diff livré : 19 ajouts et 1 modification |

## 3. Fusion

- **Préparation :** la PR a été passée en « prête pour revue ».
- **Méthode :** elle a été fusionnée par un commit de fusion, comme les PR précédentes du dépôt (nº 28 à 32). Le SHA attendu de la tête a été imposé lors de la fusion.
- **Commit de fusion :** `ecd382dddc35401a31517fa7c9a18b5686be1f96`, « Merge pull request #34 from mengpo1/claude/lot-1m-noyau-geometrique-ct08 ». Il a deux parents, `6b5fb1a` et `1949f13`, et a été fusionné le 2026-12-01T08:48:26Z, selon le champ `merged_at` de l'API. L'horodatage du commit de fusion lui-même est 08:48:25Z.
- **Nouvel état de `main` :** `ecd382dd…`. Son contenu est identique à la tête de la PR : même arbre, `92bd20ac56e5dfffb8f297f6ca52dc1be91902cd`.
- **PR :** [mengpo1/bastion#34](https://github.com/mengpo1/bastion/pull/34), fermée et fusionnée.

## 4. Vérifications après fusion

- **Fichiers :** les 20 fichiers attendus sont présents sur `main` et identiques octet pour octet à ceux de la PR. Le rapport d'exécution garde son empreinte SHA-256 : `67611487d35fbb01a61028df34ca9e61c3a628537ac5ebbf64b71549b6b66b1e`.
- **Aucune modification non autorisée :**
  - le diff `6b5fb1a..ecd382dd` ne contient que les 20 fichiers du lot, sans suppression ni renommage ;
  - aucun chemin protégé n'est touché : harnais, workflows, `CLAUDE.md`, `docs/gameplay`, `docs/decisions`, `docs/references`, projets et client Godot.
- **CI post-fusion :** l'exécution [46610339499](https://github.com/mengpo1/bastion/actions/runs/46610339499), sur le push vers `main`, est réussie :
  - 144 tests .NET réussis ;
  - 75 tests des hooks, 0 échec ;
  - client Godot : compilations Release et Debug, format, contrôle fumée headless (code 0) ;
  - l'étape « Traçabilité simulation (PR) » est sautée, comme prévu pour un push ;
  - l'étape « Traçabilité simulation (hors PR) » est réussie.

## 5. Ce qui reste ouvert

**Incertitudes résiduelles**, reprises du §12 du rapport d'exécution :
- **Énoncés mathématiques :** D-2, CE-1, P-CE1, D-5′, le lemme L et C3 ont été démontrés et relus pendant la consolidation. Le LOT-1M les confronte à des cas finis, ce qui ne constitue pas une preuve, sans les redémontrer intégralement. Le relecteur du LOT-1M n'a pas lu la validation B ; il s'est fié à la consolidation v2 et au mandat.
- **C1** n'est vérifié directement que dans la direction v = (W, 0) ; les trois autres ne sont couvertes que par un argument de symétrie. La décision D2 accepte cette limite.
- **Contacts en rotation :** la liste attendue de l'oracle O6 et le noyau reposent sur la même théorie P-CE1. Une erreur de cette théorie elle-même serait mal détectée.
- **Démonstrations d'équivalence :** celles de M-14, R-01 et R-02 ont chacune été écrites par un agent et relues par un second, mais par personne d'autre.
- **Gardes internes :** trois gardes défensives sont inatteignables par l'API, d'après le code et les campagnes de mutation ; aucune exécution ne les a déclenchées.
- **Polygones non symétriques au repos :** leurs seuls contacts statiques énumérés sont de type sommet/sommet ; les contacts sommet/arête et arête/arête sont contrôlés aux bornes des translations.
- **Durée de la suite :** 144 tests, de 30 à 80 s selon la configuration, contre moins d'une seconde avant le lot. La décision D3 l'accepte.
- **`InternalsVisibleTo` :** son effet sur l'assembly de référence n'a pas été mesuré.
- **Outil de mutation :** Stryker.NET n'a pas été utilisé, faute de l'autorisation AN-5, non demandée. La mutation manuelle ne couvre que les 41 mutants listés.
- **Mandat 1.0 :** il conserve ses onze incohérences rédactionnelles. La version 1.1 les corrige (D4), et la version 1.0 reste inchangée.

**Arbitrages fonctionnels ouverts.** Recensés par la consolidation PA-1 / CT-08, ils ne bloquent pas le noyau et ne concernent que l'intégration :
- PA1-21 / O-4 ;
- PA1-48 / RI-10 ;
- persistance de R1 ;
- contact à un instant unique ;
- S12 et connaissances initiales ;
- CT-08 L88 ;
- H3 et H4.

**Gouvernance :**
- **Dérogation G-2 :** elle n'est pas étendue et ne vaut que pour le LOT-1M.
- **Intégration :** D5 n'autorise aucune intégration du noyau dans le moteur à ce stade. Le rapport d'exécution (§2.1) précise qu'une intégration future relèvera d'une fiche et d'une décision propres.
- **MEC-0005** conserve ses statuts : `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.

## 6. Fin du lot

- La branche `claude/lot-1m-noyau-geometrique-ct08` reste sur le dépôt distant. Le dépôt ne supprime pas les branches à la fusion, et aucune suppression n'a été autorisée.
- Le suivi de l'activité de la PR nº 34 est arrêté. Aucune vérification automatique n'est programmée.
- Ni le lot documentaire de la version 1.1 ni un lot d'intégration n'ont été engagés sans mandat distinct. La version 1.1 a ensuite été publiée par le LOT-1N, sur son mandat propre.

## Annexe A — Décisions de clôture du propriétaire, mot pour mot

Message du 2026-12-01T08:47:41.649Z, extrait mécaniquement du journal de session et reproduit sans modification (SHA-256 du texte : `2d809c2ae0e53dc9ee450e9de52327c4eda0379422c3ec02aea9c773116bdf37`).

```text
BASTION — Clôture du LOT-1M
Je valide les décisions suivantes :

* D1 — Fusion de la PR nº 34 autorisée.
* D2 — Conservation de la couverture actuelle de C1, sans énumération supplémentaire des quatre directions.
* D3 — Durée actuelle de la suite de tests acceptée.
* D4 — Principe de publication d'une version 1.1 du mandat accepté, dans un futur lot exclusivement documentaire. La version 1.0 demeure la référence historique.
* D5 — Aucune intégration du noyau dans le moteur n'est autorisée à ce stade.

Contrôles préalables à la fusion
Vérifier :

* que la PR nº 34 pointe toujours sur `1949f1374dfd7c8e369b35b5ac65f04e425a4c25` ;
* que `main` correspond toujours à la référence attendue ;
* que les deux exécutions de CI sont réussies ;
* qu'aucun nouveau commentaire bloquant ni conflit n'est apparu ;
* que le périmètre des modifications reste inchangé.

En cas d'écart, arrêter et rendre compte.
Fusion
Passer la PR en état prêt pour revue, puis procéder à sa fusion selon la politique Git du dépôt.
Vérifier ensuite :

* le SHA du commit de fusion ;
* le nouvel état de `main` ;
* la présence de tous les fichiers attendus ;
* l'état de la CI post-fusion, si elle est déclenchée ;
* l'absence de modification non autorisée.

Clôture
Consigner les décisions D1 à D5 dans le compte rendu de clôture.
Conserver les incertitudes résiduelles et les arbitrages fonctionnels ouverts.
Ne pas étendre la dérogation G-2 aux lots ultérieurs.
MEC-0005 conserve ses statuts :

* `MODIFICATION-PROPOSEE` ;
* décision `reportée` ;
* état `non commencé`.

Ne pas commencer le lot documentaire v1.1 ni le lot d'intégration sans mandat distinct.
Arrêter les travaux après le compte rendu de fusion.
```
