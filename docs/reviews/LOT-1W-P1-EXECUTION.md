# LOT-1W-P-1 — État et géométrie commune du penché

**Date :** 24 décembre 2026. **Base :** `main` `d1c1548` (PR nº 57 fusionnée, CI verte, exécution 51589634858). **Branche :** `claude/project-thread-2besq3`, PR nº 58 en brouillon. **Fiche :** `MEC-0010`, M10-C01 à M10-C04, M10-I03.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-P-1-v1.0-AUTORISATION-transcription.md`.

**Traçabilité simulation :** MEC-0010 — P-1, état et géométrie commune du penché (M10-C01 à M10-C04), sans commande ni changement de gameplay des scénarios existants.

## Résumé

- Une unité porte un état de penché : neutre, à gauche ou à droite. Neutre par défaut. Rien, dans le jeu livré, ne permet d'en changer : c'est l'objet de P-2.
- Le corps penché a une seule géométrie dans le moteur, `BodyGeometry`. La vue, l'exposition, le tir, les collisions, les rencontres, les aperçus et la mémoire la lisent tous.
- Les valeurs de l'étude sont retrouvées exactement : 10/18 au coin de la ferme, seuils 548, 562, 577 et 593 mm, muret 9/18 contre 3/18, 24 conflits sur 960.
- **Limite connue, acceptée par le propriétaire** : en penché, la seconde exigence de M8-C04 (« un tireur dont l'œil dépasse expose au moins une partie de sa tête ») n'est pas satisfaite partout. Voir « Décisions et points ouverts ».

## Fichiers

- **Nouveaux** (`src/Bastion.Simulation/Battle/`) : `Lean.cs` (état et paramètres), `BodyGeometry.cs` (géométrie commune).
- **Modifiés, même dossier** : `UnitProfile.cs`, `BattleScenario.cs`, `BattleState.cs`, `BattleValidation.cs`, `BattleResults.cs`, `BattleRules.cs`, `BattleActions.cs`, `BattleWalk.cs`, `Perception.cs`, `SideView.cs`, `UnitFootprints.cs` ; `Combat/CombatState.cs`, `Combat/Casualties.cs`, `Combat/Exposure.cs`, `Combat/ShotPlanning.cs`. Et `Movement/Geometry/StepGeometry.cs` (contrôle au repos d'une emprise décalée).
- **Tests** : neuf fichiers `Lean*.cs`, 278 cas. Aucun test antérieur modifié.
- **Documents** : mandat et index, ce rapport.

Harnais, CI, `CLAUDE.md`, client Godot et registres inchangés.

## Contrat géométrique

Millimètres entiers, calcul exact dans ℚ(√2). La droite de l'orientation est positive.

- **Paramètres** (`LeanShape`, par posture, facultatifs) : amplitude de l'œil, largeur, profondeur et bas de la partie haute, décalage latéral. Valeurs de MEC-0010, section 5 : debout 600, 600 × 600, bas à 1 200, décalage 450 ; à genou, bas à 800. Elles existent dans `LeanShape.ExperimentalStanding` et `ExperimentalKneeling`, mais **aucun profil livré ne les porte**.
- **Volume** : partie basse à la place du volume de la posture, du sol au bas de la partie haute ; partie haute décalée, jusqu'au sommet. En plan, l'emprise est l'union exacte des deux, jamais une boîte englobante.
- **Œil** : décalé de l'amplitude, même hauteur. L'origine du tir est une donnée distincte de même valeur.
- **Points visés** : centre du dessus et quatre coins de la partie haute ; centre à mi-hauteur inchangé.
- **Dix-huit points d'exposition** : une tranche dont le milieu est à la hauteur du bas de la partie haute ou plus haut suit la partie haute ; les autres restent en place.

### Pour P-2 (commandes)

- État : `BattleUnit.Lean`. Création de fixtures : `BattleUnitSetup.Lean`, interne, visible des seuls tests.
- Le profil du fantassin est à équiper de `LeanShape`.
- Marche, zone de déplacement, rotation et posture d'une unité penchée lèvent aujourd'hui `InvalidOperationException` ; un tir qui exige une rotation est refusé (`ShotRefusal.Blocked`), sans coût ni effet. P-2 remplace ces deux garde-fous.
- `BodyGeometry.Overlaps`, `Meets` et `UpperRestIsFree` donnent les contrôles de place d'une prise de penché.
- Une marche contre une unité mémorisée neutre mais réellement penchée atteindrait le contrôle interne « contradiction » de `BattleWalk`, qui lève une exception. Impossible aujourd'hui, à traiter dès qu'un penché peut changer hors de vue.

### Pour P-3 (client)

- `KnownUnit.Lean` et `KnownUnit.UpperBody` (partie haute, décalage signé ; `null` au neutre).
- `BattleRules.BodyVolumes(unité, largeur de case)` : une ou deux parties, coins, bas et haut, pour le dessin et la désignation. `BattleRules.ObservationPoint` tient compte du penché.
- `KnownUnit.WidthMm`, `DepthMm`, `HeightMm`, `BodyCenter` et `UnitCells` restent ceux du volume de la posture.
- Le rendu du penché n'est ni fait ni vérifié ici.

## Choix techniques

- **Œil d'un ennemi connu non publié.** La partie haute est un volume observable, donc publiée ; l'amplitude de l'œil ne l'est pas, sa publicité relevant de T2.
- **Parties haute et basse en recouvrement en plan**, exigé à la validation du profil : sans lui, l'œil pourrait se trouver au-delà d'un mur. Ce contrôle n'est écrit ni dans la fiche ni dans le mandat. Il ne refuse pas un débord hors de la case.
- **« Axe de l'unité »** de M10-C02 lu comme l'axe du centre du volume. Sans effet sur le fantassin, dont l'ancrage est centré.
- **Penché refusé** à la création pour une unité couchée, non consciente, Neutre, sans paramètres ou hors scénario de combat.
- **Mort : retour au neutre**, parce qu'un corps est couché et qu'un couché est toujours neutre.

## Critères

| Critère | Règles | Preuve | Résultat |
|---|---|---|---|
| P1-A01 | M10-C01, C02, C03 | `LeanStateAcceptanceTests` | Satisfait |
| P1-A02 | M10-C02 à C04 | `LeanGeometryAcceptanceTests` : huit orientations, deux côtés, deux postures, réflexion gauche/droite | Satisfait |
| P1-A03 | M10-C02 | `LeanCollisionAcceptanceTests` : union contre boîte et enveloppe, contacts, murs, angles, voisin couché ; 24 conflits sur 960 | Satisfait |
| P1-A04 | M10-C03, C04 | `LeanStudyCasesAcceptanceTests` : 10/18 ; non vu à 547, vu à 548 ; 0 → 6 → 8 → 10 à 562, 577 et 593 ; à genou 8/18 | Satisfait |
| P1-A05 | idem | même fichier : cas B 0/18, cas C 2/18 debout et à genou | Satisfait |
| P1-A06 | idem | même fichier : 9/18, 3/18 en sens inverse, 9/18 pour le tireur debout | Satisfait |
| P1-A07 | M10-C04, M8-C04 | `LeanGeneralisationAcceptanceTests` : égalité moteur/oracle sur sept cartes | Égalité satisfaite ; exigences de M8-C04 mesurées, **contre-exemples rapportés** |
| P1-A08 | M10-I03 | `LeanSharedGeometryAcceptanceTests` et mutations | Satisfait |
| P1-A09 | M8-C16 | `LeanKnowledgeAcceptanceTests` : batailles jumelles, mémoire de phase | Satisfait |
| P1-A10 | — | suite complète, client, fumée, performances | Satisfait en local ; état de la CI sur la PR nº 58 |

Les 24 conflits de P1-A03 sont des chevauchements statiques, constatés à la création. Ils ne préjugent pas des refus de commande de P-2. Tous opposent l'unité penchée à un voisin couché en diagonale et tourné à l'opposé : deux par côté pour chaque orientation orthogonale, un par côté pour chaque diagonale, debout comme à genou.

## Vérifications

Commandes exécutées sur le commit `15b7321`, dernier commit de code :

| Contrôle | Code | Résultat |
|---|---|---|
| `dotnet build -c Release Bastion.slnx` | 0 | 0 avertissement, 0 erreur |
| `dotnet test --no-build -c Release Bastion.slnx` | 0 | 1 771 réussis, 0 échec, 0 ignoré, 2 min 30 |
| `dotnet format --verify-no-changes` (solution, puis client) | 0, 0 | aucun écart |
| `bash scripts/harness/test-hooks.sh` | 0 | 75 tests, 0 échec |
| Client Godot, Release puis Debug | 0, 0 | 0 avertissement, 0 erreur |
| Contrôle fumée Godot sans écran | 0 | « SMOKE : RÉUSSITE », 204 s pendant la suite de tests (limite de la CI : 300 s) |

Base `d1c1548`, même machine : 1 493 tests réussis. Les 1 493 sont tous repris et verts ; 278 s'y ajoutent.

### Performances

Trois passages alternés, base contre lot, machine au repos. Durées des tests de mesure, sans écart qui se distingue de la dispersion :

| Test | Base | P-1 |
|---|---|---|
| Phase Hostile représentative | 59, 43, 57 ms | 55, 54, 58 ms |
| Observation, scénario | 672, 289, 616 ms | 421, 400, 294 ms |
| Observation, bataille dense | 805, 680, 813 ms | 785, 676, 779 ms |
| Aperçu de tir ; grande bataille | 1 à 2 s | 1 s |

Aucune conformité de performance n'est affirmée au-delà des bornes de ces tests.

### Mutations

Vingt-cinq mutations du vrai moteur, hors commit, toutes détectées par les tests du lot :

- **Géométrie** : côté inversé ; point haut non décalé ; mi-hauteur décalée ; seuil strict du bas de la partie haute ; emprise englobante ; partie haute publiée sans signe.
- **Consommateurs** : tir depuis l'œil neutre ; préfiltre de vue sans penché ; occupants de marche, rotation, changement de posture, rencontres de marche, rencontres de rotation, bloqueurs révélés et contact au repos limités au volume neutre ; obstacles fixes ignorés ; préfiltre de carte non élargi.
- **État** : mémoire sans penché ; mort encore penchée.
- **Ajoutées après la relecture** : volume étranger au profil ; deux bornes de hauteur de l'œil ; ancrage oublié contre les obstacles fixes, puis dans la portée ; dernière portion de rencontre au lieu de la première.

Trois de ces dernières survivaient aux premiers tests du lot. Les cas manquants ont été ajoutés.

## Relecture indépendante

Agent distinct du développeur et des auteurs des tests, lecture seule, diff `d1c1548..e1a999c`. Verdict : **conforme avec réserves**. Contre-vérification par un autre agent, diff `e1a999c..15b7321` : **tous les constats contre-vérifiés sont levés**. Aucune des deux ne vaut validation finale.

| Constat | Gravité | Suite |
|---|---|---|
| RP-01 — exception au lieu d'un refus quand le volume d'une unité penchée n'est pas celui de son profil | Majeur | Corrigé, testé, levé |
| RP-02 — seconde exigence de M8-C04 non satisfaite en penché | À décider | Limite connue, acceptée le 24 décembre 2026 (ci-dessous) |
| RP-03 — recouvrement des deux parties exigé sans texte | Mineur | Signalé dans « Choix techniques » |
| RP-04 — trois mutants survivants (ancrage, première portion) | Mineur | Tests ajoutés, levé |
| RP-05 — borne de hauteur de l'œil non testée | Mineur | Tests ajoutés, levé |
| RP-06 — `KnownUnit` incohérente fabriquée à la main | Mineur | Exception documentée, levé |
| RP-07 — ancien constructeur d'`UnitOccupants` gardé pour des tests antérieurs | Note | Conservé : ces tests ne sont pas modifiables |
| RP-08 — deux oracles en partie redondants | Note | Conservé : deux auteurs, deux calculs |
| RP-09 — énumération des contre-exemples hors de la suite | Note | Voir « Limites » |
| RP-10 — `UnitCells` et ordres d'une unité penchée | Note | Reporté dans le contrat P-2/P-3 |

Le relecteur a aussi recalculé, par un programme écrit sans code du dépôt, le cas A avec ses seuils, le cas C et six contre-exemples : aucun écart. Une campagne de 6 000 couples aléatoires contre les oracles n'a rien relevé.

## Décisions et points ouverts

**1. Seconde exigence de M8-C04 en penché** : « un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête ». Les valeurs n'ont pas été ajustées. Deux lectures ont été mesurées :

| Lecture de « l'œil dépasse » | Penché | Neutre |
|---|---|---|
| Étroite : les deux yeux se voient | 125 contre-exemples sur 685 890 | 0 sur 424 011 |
| Large : le tireur voit une partie de la cible | 48 033 sur 751 972 (6,4 %) | 30 749 sur 472 879 (6,5 %) |

- Dans les 125 cas étroits, l'œil à 600 mm passe par une fente entre deux obstacles, alors que les points voisins, à 450 et 650 mm, sont masqués. Le tireur penché voit et tire en restant à 0/18, donc sans riposte possible de cette cible. Dans 44 cas, la cible est neutre : ils seraient possibles en jeu dès P-2.
- La lecture large est déjà en défaut dans la même proportion au neutre, depuis T1.
- L'étude E-07 concluait « tête toujours exposée » sur ses propres cas. Cela ne se généralise pas.

**Décision du propriétaire, 24 décembre 2026, 17:23 UTC** (carte de décision du fil) : limite connue. La règle et les valeurs restent telles quelles ; les 125 cas restent consignés dans les tests. Cela représente 0,02 % des situations de la lecture étroite, toutes entre deux obstacles. L'annotation de `MEC-0010` ou de `MEC-0008` n'est pas faite : elle demande un accord explicite.

**2. Première exigence** (derrière le muret, à genou moins exposé que debout). Dix-huit égalités sur 2 128 situations, aucune inversion, toutes avec un tireur couché et une cible penchée au bout ouest du muret. Aucune avec un tireur debout ou à genou. Proposé : même traitement. La décision ci-dessus ne portait pas sur ce point, qui reste ouvert.

**3. Publication** : push de la branche et PR en brouillon autorisés par le propriétaire le 24 décembre 2026, 17:23 UTC. Fusion non autorisée.

## Limites

- L'état de la CI se lit sur la PR nº 58 ; les résultats ci-dessus sont locaux.
- Branche nommée par la session, et non `claude/lot-1w-p-1-geometrie` comme le proposait le mandat.
- L'énumération des 685 890 situations a été faite par un programme temporaire, non conservé au dépôt. Les 125 contre-exemples sont dans la suite, vérifiés un à un par l'oracle et le moteur ; l'exhaustivité de la liste ne peut pas être rejouée depuis le dépôt.
- Les tests d'ancrage décentré emploient des gabarits d'essai : aucun profil dressé livré n'est décentré.
- Pas de réception graphique : le penché s'essaiera après P-2 et P-3.

P-2 à P-5, T2 et l'overwatch ne sont pas commencés.
