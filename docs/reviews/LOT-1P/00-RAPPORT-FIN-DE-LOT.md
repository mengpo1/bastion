# Bastion — LOT-1P : adoption du premier périmètre fonctionnel multi-unités

## En-tête

| Champ | Valeur |
|---|---|
| **Date** | 1er décembre 2026 |
| **Mandat** | `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`, transcription du message du propriétaire du 2026-12-01T14:52:56 UTC, SHA-256 `b227b9e8…c798` |
| **Addendum** | `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-ADDENDUM-1-transcription.md`, message du 2026-12-01T14:49:06 UTC, SHA-256 `cec16e68…9692`. Il prévaut sur toute formulation incompatible du mandat. |
| **Principes directeurs permanents** | Message du propriétaire du 2026-12-01T14:53:46 UTC, appliqués à la conduite du lot : proportionnalité, réutilisation des analyses OXCE et Kowlting existantes, pas de multiplication des arbitrages, détails techniques résolus par les agents avec justification. Ils ne sont pas inscrits dans le dépôt : leur inscription dans `CLAUDE.md` demanderait un mandat distinct (`CLAUDE.md` §8). |
| **Base** | `origin/main` = `97143eeac514ea0a7e575c35fd8cbc1d9c30938e`, vérifiée par `git fetch origin main` au démarrage et avant la publication |
| **Branche** | `claude/lot-1p-adoption-perimetre-multi-unites` |
| **État** | Lot exécuté, relu par un agent indépendant, validé localement par le coordinateur, puis publié par commit et PR en brouillon. **Aucune fusion.** Ce rapport ne peut citer ni le SHA ni la CI du commit qui le contient ; ils figurent dans le compte rendu de fin de lot. |
| **Nature** | Exclusivement documentaire et normatif. Aucune modification du code, des tests, des workflows ni du harnais. Aucune intégration effective du noyau. Aucune implémentation de I1, I2 ou I3. |

## 1. Résumé

Le lot consolide les arbitrages du LOT-1O selon les **18 décisions explicites du propriétaire** (Q0 à Q12, C-1, C-2 b1 et b2, C-3, Q6 a à c) et intègre l'addendum. Il :
- inscrit au registre une **fiche restreinte `MEC-0006`**, « acceptée » pour le seul premier incrément multi-unités (tranches I1 à I3) ;
- ajoute à `MEC-0005` une section qui identifie le sous-périmètre repris par `MEC-0006`. **MEC-0005 reste `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`** ;
- révise le découpage I1 à I3 selon Q4 = B : intégration progressive du noyau exact, sans restriction de dimensions ;
- prépare un **projet de mandat I1, non autorisé**.

Aucun conflit n'est resté sans arbitrage. **Aucun arbitrage de gameplay indispensable ne reste ouvert.**

## 2. Livrables

| N° | Livrable | Fichier |
|---|---|---|
| 1 | Registre consolidé des arbitrages du LOT-1O (19 entrées : les 18 décisions et Q4-bis, sans objet) | `docs/reviews/LOT-1P/01-REGISTRE-ARBITRAGES-LOT-1O.md` |
| 2 | Matrice de correspondance normative, intégration de l'addendum, traitement de la relecture | `docs/reviews/LOT-1P/02-MATRICE-NORMATIVE.md` |
| 3 | Fiche restreinte MEC-0006 et annotations du registre (textes insérés tels quels) | `docs/reviews/LOT-1P/03-FICHE-MEC-0006.md` ; registre `docs/gameplay/GAMEPLAY-DECISIONS.md` |
| 4 | Découpage révisé des tranches I1 à I3 | `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md` |
| 5 | Projet de mandat d'implémentation I1 (**projet, non autorisé**) | `docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md` |
| 6 | Rapport de relecture indépendante | `docs/reviews/LOT-1P/06-RELECTURE-INDEPENDANTE.md` |
| 7 | Rapport de fin de lot | ce fichier |
| 8 | Diff exhaustif et URL de la PR brouillon | §8 ci-dessous ; l'URL figure dans le compte rendu de fin de lot |

## 3. Écritures au registre

Le registre `docs/gameplay/GAMEPLAY-DECISIONS.md` passe de 982 à 1 195 lignes : une ligne modifiée et 213 lignes ajoutées, rien d'autre.

- **L5, annotation.** La phrase historique « Quatre fiches sont enregistrées… » est conservée telle quelle. Une annotation datée la complète, puisque six fiches sont désormais enregistrées.
- **MEC-0005, nouvelle section 10 (L984).** Elle identifie le sous-périmètre repris par `MEC-0006`. Le tableau de la fiche est inchangé, et sa cellule de décision commence toujours par « **reportée** ».
- **MEC-0006 (L1001)** :
  - classe `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ;
  - décision « acceptée — pour le seul périmètre de cette fiche, le 1er décembre 2026 », par renvoi au mandat LOT-1P ;
  - état d'implémentation `non commencé`.

  Elle contient :
  - l'articulation avec MEC-0001, MEC-0003, MEC-0004 et MEC-0005 ;
  - les décisions adoptées applicables, par renvoi ;
  - les 18 arbitrages du propriétaire ;
  - les comportements observables M6-C01 à M6-C16 et les invariants M6-I01 à M6-I09 ;
  - les tranches ;
  - les contrats CT-01 à CT-13 ;
  - les critères d'acceptation et les exclusions ;
  - les mécanismes provisoires du prototype ;
  - la traçabilité.
- **Contrats.** Le mandat cite « CT-01 à CT-12 », mais LOT-1L/02 en compte treize. CT-13 (traçabilité) est donc traité aussi.

**Modifications de règles précédemment adoptées**, chacune portée par une décision explicite et consignée sans réécrire l'historique :
- **R1, par 1P-C-2 b1.** Un pas refusé faute de TU ne révèle aucune unité cachée, y compris en dérogation à la phrase de L978 « un vrai bloqueur est révélé même sans contact ». L'ordre des contrôles (L561–L564), A9, les motifs de refus de MEC-0003 et la parité A-3 sont conservés. La décision n'est pas étendue à l'énergie.
- **D5, par 1P-Q4.** D5 n'est levée que pour les fonctions du noyau nommées par chaque mandat de tranche : `Classify` en I1, classes 2 et 3 en I2, classe 4 et instants de contact en I3. La classe 5 reste exclue de toutes les tranches.
- **PA-α, par 1P-Q11.** Extension consignée : le maintien de l'observation vaut pour tout contact d'une unité du Joueur, et le déclenchement d'une révélation est distingué de son maintien.

**Contrat technique proposé modifié :** CT-08 L88, reformulé par 1P-Q12 pour ne couvrir que les contacts géométriquement constructibles, configurations impossibles documentées.

**Formulations d'agents contenues dans la fiche** (constat o-8 de la relecture). Le relecteur n'y trouve aucune règle de jeu nouvelle. Elles sont énumérées pour que vous les validiez en connaissance de cause lors de l'autorisation de fusion :
- la formule de composition des sources (M6-C14) ;
- le filtrage du motif affiché en cas de refus (M6-C12 (a)), pour qu'il ne désigne jamais une unité inconnue ;
- le découpage d'un pas en portions (rotation, première branche, seconde branche) ;
- la lecture de « ennemi » comme « toute unité non-Joueur cachée, corps compris » (T-4) ;
- les comportements M6-C15 et M6-C16, dont la non-fuite de l'état caché.

## 4. Intégration de l'addendum

- **Sources de perception (§2 à §4).** La matrice distingue cinq sources :
  - perception visuelle ;
  - détection physique (contact, blocage, chevauchement) ;
  - renseignements déclarés ;
  - communication ;
  - connaissances disponibles.

  Chaque source a son apparition et sa disparition, et la disparition de l'une n'annule pas les autres. La perte de perception actuelle est distinguée de la perte de connaissance. Ce principe est appliqué à 1P-Q7, 1P-Q9, 1P-Q10 et 1P-Q11.
- **Corps (§3).** Un corps est découvert visuellement à distance dès que la perception visuelle existe ; contact et chevauchement sont des sources complémentaires.
- **Visibilité (§6).** Une table distingue les décisions adoptées des simples propositions et analyses (OXCE, Kowlting) sur les sujets suivants :
  - champ de vision et ligne de vue ;
  - postures et hauteur d'observation ;
  - obstacles et distances ;
  - obscurité, fumée et camouflage ;
  - communication et radio.

  Aucune n'a été redemandée ni adoptée implicitement.
- **Prototype (§7).** Les mécanismes provisoires de I1 à I3 sont listés dans la matrice et dans la fiche : pas de perception visuelle, seulement des connaissances déclarées et la détection physique. Ils ne deviennent pas des règles définitives.
- **Changement de posture (§1).** Il reste exclu de I1 à I3, conformément au §6 de MEC-0005 et au §7 de l'addendum. C-3 n'interdit pas les changements de posture.

## 5. Points portés à votre connaissance (sans décision)

- **T-1 — Redressement automatique.** L'addendum demande de ne pas décider implicitement si un ordre de marche entraîne un redressement automatique. Or **Q4.18** (registre L237), sous-décision acceptée de MEC-0001, dit déjà que « la recherche et l'exécution d'une marche ne changent pas automatiquement la posture ».
  - Sa provenance est [CIT], c'est-à-dire un résumé de l'orchestrateur, et MEC-0001 reste globalement reportée.
  - MEC-0006 n'y renvoie pas : B-8 suffit au premier incrément.
  - C'est à vous de dire si Q4.18 vaut pour MEC-0005.
- **T-2 — Contact initial (§5 de l'addendum).** Une lecture extensive de la « détection physique » ferait détecter une unité cachée au contact d'une unité du Joueur dès la création. R5 (PA-1) et 1P-Q10 l'excluent. Aucune règle nouvelle n'est adoptée ; le scénario peut toujours déclarer l'unité connue (1P-Q6 b).
- **Message affiché pour A-10.3** (constat o-3). « Bataille suspendue : aucun camp apte. » n'est fixé par aucune décision. Le distinguer à l'écran du message de B-3 apprendrait au Joueur que toutes les unités non-Joueur sont inaptes. Ce point est à trancher lors de la validation du mandat I1 (P-2), sans en faire un arbitrage du LOT-1P.
- **QF-1 — Énergie, question facultative, mandat I3 seulement.** Un pas refusé parce que l'énergie manque, les TU suffisant, révèle selon R1 une unité cachée qui le bloque aussi, puisque 1P-C-2 b1 ne vise que les TU. Ce cas n'existe qu'en essai, sous B-7. Vous pouvez aligner l'énergie sur les TU par une décision distincte.
- **Q5.** Ce n'est pas un conflit. L'option B fixe le nom technique du motif B-3, `joueur sans unité apte, contrôleurs inactifs`, et le message cité est le texte affiché.

## 6. Découpage et mandat I1

- **I1 — Bataille, phases et sélection, sans marche.**
  - État de bataille distinct de `TurnState` (QO-15) ;
  - validation initiale atomique, qui utilise `Classify` du noyau pour les chevauchements entre emprises orientées ;
  - phases Joueur → Hostile → Neutre, récupérations et suspensions ;
  - sélection et vue du Joueur ;
  - scène Godot nouvelle, sans modifier les scénarios 1 à 4.
- **I2 — Prototype jouable.** Marche multi-unités avec occupants connus, classes 2 et 3 du noyau. La garde d'incrément est portée par la définition du scénario, sans fuite de l'état caché.
- **I3 — Unités cachées.** Rencontres et observation selon PA-1 et les décisions du LOT-1P, classe 4 du noyau.
- **Projet de mandat I1.** Il comprend :
  - les préalables P-1 à P-4 et les autorisations nommées ;
  - une liste fermée de fichiers et l'API publique, le noyau restant interne ;
  - les comportements, les invariants et les critères ;
  - les tests, dont un oracle indépendant ;
  - la non-régression et les rôles distincts ;
  - les conditions d'arrêt et la publication ;
  - la ligne de traçabilité `MEC-0006`, puisque G-2 ne s'applique pas.

  Son statut est **projet, non autorisé**.

## 7. Relecture indépendante

- **Relecteur :** agent distinct du producteur et du coordinateur.
- **Avis : favorable sous réserves.** Aucun constat bloquant ni majeur ; sept mineurs, m-1 à m-7. Rapport complet : `06-RELECTURE-INDEPENDANTE.md`.
- **Vérifications du relecteur :**
  - 65 citations du mandat reprises mot pour mot ;
  - disponibilité de MEC-0006 ;
  - le contrôle de traçabilité de la CI, rejoué avec le script du dépôt non modifié sur le registre modifié. Résultats :
    - une ligne MEC-0006 est acceptée (code 0), y compris sous la forme de la CI ;
    - MEC-0005 reste refusée (code 1) ;
    - MEC-0003 et MEC-0004 restent acceptées ;
    - la même ligne est refusée sur le registre de base, ce qui confirme que la fusion du LOT-1P est un préalable de I1.
- **Traitement des réserves.** Le producteur a corrigé m-1 à m-7, ainsi que les observations o-1, o-2, o-3 et o-5. Le détail figure en tête du livrable 2. Ces corrections n'ont **pas été relues par le relecteur**, par proportionnalité. Le coordinateur les a vérifiées par le diff entre les versions 1.0 et 1.1 : chaque bloc modifié correspond à un constat traité, sans autre changement. Le producteur a rejoué le contrôle de traçabilité sur les blocs corrigés, avec les mêmes codes.
- **Observations o-4, o-6, o-7 et o-8 :**
  - o-4, homonymies : suggestion de renommage pour le mandat I1, à reprendre lors de sa validation ;
  - o-6 : les transcriptions sont commitées avec le registre, comme demandé ;
  - o-7 et o-8 : signalées aux §3 et §5 de ce rapport.

## 8. Vérifications exécutées

| Commande | Code | Résultat |
|---|---|---|
| `git fetch origin main` ; `git rev-parse origin/main` | 0 | `97143eeac514ea0a7e575c35fd8cbc1d9c30938e`, au démarrage et avant la publication |
| `dotnet build` | 0 | `0 Warning(s)`, `0 Error(s)` |
| `dotnet test` | 0 | `Passed!  - Failed: 0, Passed: 144, Skipped: 0, Total: 144` |
| `dotnet format --verify-no-changes` | 0 | aucune sortie |
| `bash scripts/harness/test-hooks.sh` | 0 | `== 75 tests, 0 échec(s) ==` |
| `git diff --stat origin/main -- src tests .claude scripts .github CLAUDE.md docs/decisions docs/references Bastion.slnx Directory.Build.props global.json` | 0 | sortie vide : aucun code, test, harnais ou workflow touché |
| Encodage des fichiers ajoutés ou modifiés | — | UTF-8 sans BOM, LF, saut de ligne final, aucune espace en fin de ligne |

**Fichiers du lot** (par rapport à `origin/main`) :

| État | Fichier |
|---|---|
| M | `docs/gameplay/GAMEPLAY-DECISIONS.md` |
| M | `docs/mandates/README.md` (deux lignes d'index ajoutées) |
| A | `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md` |
| A | `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-ADDENDUM-1-transcription.md` |
| A | `docs/reviews/LOT-1P/00-RAPPORT-FIN-DE-LOT.md` à `06-RELECTURE-INDEPENDANTE.md` (sept fichiers) |

Le diff du commit, le contrôle de traçabilité sur la description réelle de la PR et la CI figurent dans le compte rendu de fin de lot.

## 9. Limites et non vérifié

- **Mandat I1.** Il n'est exécutable qu'après P-1 (fusion de cette PR), P-2 (votre validation) et P-3 (base consignée).
- **Taille de I1** : elle est estimée, pas mesurée.
- **Scène Godot du prototype.** Son passage par le contrôle fumée sans modifier `.github/workflows/` reste à vérifier au mandat I1.
- **Analyses OXCE et Kowlting.** Elles ont été réutilisées. Le producteur a fait une consultation ciblée de la chronique Kowlting ; aucune nouvelle étude générale n'a été faite.
- **Démonstrations mathématiques antérieures.** Elles ne sont pas rouvertes.
- **Numéros de ligne.** Ceux des livrables sont contrôlés par échantillon.

## 10. Verdict sur la possibilité de commencer I1

**I1 peut commencer sans aucun arbitrage de gameplay préalable**, une fois réunies trois conditions :
1. **P-1 :** la fusion de la PR du LOT-1P, qui inscrit MEC-0006 dans `main`. Elle relève d'une autorisation distincte de votre part ; la CI lit le registre de la fusion.
2. **P-2 :** votre validation explicite du projet de mandat I1. C'est le moment de trancher le message affiché pour A-10.3 (§5) et, si vous le souhaitez, les renommages suggérés (o-4).
3. **P-4 :** relecture favorable : elle l'est sous réserves, et ces réserves sont traitées.

Les points T-1, T-2 et QF-1 ne bloquent pas I1.
