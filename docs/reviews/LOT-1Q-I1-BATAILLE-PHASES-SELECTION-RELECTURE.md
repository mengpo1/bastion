# LOT-1Q — Tranche I1 de MEC-0006 — Rapport de relecture indépendante

**Relecteur :** agent distinct du producteur, de l'auteur des tests d'acceptation et du coordinateur. Je n'ai rien modifié dans le dépôt et je n'ai rien commité. Les sabotages ont été faits dans un clone jetable, hors dépôt. Ce rapport ne vaut pas validation finale : elle appartient au propriétaire.

**Objet relu.** Arbre de travail de la branche `claude/lot-1q-i1-bataille-phases-selection` comparé à `origin/main` = `7ddab28d25702a8de69292b2a68ce2117177f2ac` (HEAD = base, rien n'est commité). Le périmètre comprend 5 fichiers suivis modifiés et 11 entrées non suivies, soit 34 fichiers au total. J'ai tout relu directement : le diff de `GAMEPLAY-DECISIONS.md`, de `docs/mandates/README.md`, de `PrototypeScene.cs`, de `SmokeTest.cs` et du `README.md` du client, puis chaque fichier nouveau de `src/Bastion.Simulation/Battle/`, de `tests/Bastion.Simulation.Tests/Battle/` et du client.

**Textes de référence.**
- Mandat v1.2, §0 à §17.
- Transcription LOT-1Q.
- Fiche MEC-0006, de `### MEC-0006` à la fin.
- Projet v1.1, `docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md`.
- Livrable 4 du LOT-1P, §2.

Les rapports du producteur et de l'auteur des tests, hors dépôt, ont été lus comme des déclarations. Chaque chiffre repris ci-dessous a été remesuré.

Quatre états sont distingués : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

---

## 1. Commandes ré-exécutées

Toutes ont été lancées depuis la racine du dépôt, une à la fois. Les sorties brutes sont conservées hors dépôt.

| # | Commande | État | Code | Relevé |
|---|---|---|---:|---|
| 1 | `dotnet build` | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| 2 | `dotnet test` | exécuté et réussi | 0 | **237 réussis sur 237** ; « Duration: 1 m 17 s » (81 s mesurées de bout en bout, compilation incrémentale comprise) ; 93 tests dans `…Tests.Battle` (85 d'acceptation et 8 de développement) |
| 3 | `dotnet format --verify-no-changes` | exécuté et réussi | 0 | aucune sortie |
| 4 | `bash scripts/harness/test-hooks.sh` | exécuté et réussi | 0 | « == 75 tests, 0 échec(s) == » |
| 5 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --configuration Release` | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| 6 | `dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes` | exécuté et réussi | 0 | aucune sortie |
| 7 | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj` (Debug) | exécuté et réussi | 0 | 0 avertissement, 0 erreur |
| 8 | `timeout 300 "$G" --headless --path src/Bastion.Client.Godot -- --smoke-test 2>&1 \| tee …` | exécuté et réussi | 0 | 153 « SMOKE OK », 0 « ÉCHEC », 0 « EXCEPTION », « SMOKE : RÉUSSITE » ; aucune ligne `ERROR` ni `WARNING` de Godot |
| 9 | `diff` des 120 premières lignes « SMOKE OK » avec le relevé de base du coordinateur | exécuté et réussi | 0 | identiques |

**Relevés de base remesurés par moi**, dans un clone jetable de `7ddab28`, hors dépôt :

| Commande | État | Code | Relevé |
|---|---|---:|---|
| `dotnet test --no-build` (base) | exécuté et réussi | 0 | 144 réussis sur 144 ; « Duration: 1 m 16 s » |
| contrôle fumée headless (base, client compilé en Debug) | exécuté et réussi | 0 | 120 « SMOKE OK », identiques ligne à ligne à ceux du relevé du coordinateur et aux 120 premières lignes de la branche |

- **Durée ajoutée**, à mesure égale sur cette machine : 1 min 16 s sur la base, 1 min 17 s sur la branche, soit environ 1 s. La cible du §9 est de moins de 15 s ; le seuil d'arrêt du §13 est de 20 s. Le chiffre de 1 min 12 s annoncé pour la base n'est pas celui que j'obtiens aujourd'hui sur cette machine. L'écart n'a pas d'incidence sur la conclusion.
- **Lignes « SMOKE OK » nouvelles** : 33. Elles portent toutes sur la bataille : création des trois scénarios, touche 5, vue et dessin, H2 absente, clics sur P1, H1 et la case de H2, touche T, touche R, variantes 6 et 7 avec le message unique, touche 5, Échap, garde contre une seconde exécution.

**Autres vérifications exécutées :**

| Vérification | État | Résultat |
|---|---|---|
| Oracle de classe 1 lancé seul (`--filter BattleGeometryOracleTests`) | exécuté et réussi | « 14400 paires (40 × 360) ; chevauchements 3456, contacts 208, séparations 10736 ; O1 applicable à 7200 paires ; durée 2.60 s » |
| Présence des 56 identifiants du §8 dans les tests d'acceptation (tests de développement exclus) | exécuté et réussi | 56 sur 56 |
| `scripts/harness/check-simulation-trace.sh 7ddab28… <description>` dans un clone jetable portant tout l'arbre de travail, registre modifié compris, avec la ligne du §14 seule sur sa ligne | exécuté et réussi | code 0, « Déclaration MEC-0006 reconnue (fiche présente, décision « acceptée ») » ; la ligne essayée est identique octet pour octet à la ligne 394 du mandat v1.2 |
| Même script, témoin négatif `MEC-0005` | exécuté, échec attendu | code 1, « la décision du propriétaire n'est pas « acceptée » » |
| `git diff --name-status 7ddab28 HEAD` dans le clone | exécuté et réussi | 34 fichiers, tous dans le §4 ; rien sous `Movement/`, `Turns/`, les tests existants, `.claude/`, `scripts/harness/`, `.github/`, `CLAUDE.md`, `docs/decisions/`, `docs/references/`, `InternalsVisibleToTests.cs`, `Main.tscn`, `project.godot` ni le `.csproj` du client |
| SHA-256 des deux nouveaux fichiers de `docs/mandates/` comparés à l'index | exécuté et réussi | `1e809faf…c338` et `b694ad80…8366` : conformes ; les 32 fichiers indexés concordent tous |
| `diff` du mandat v1.2 contre le projet v1.1 | exécuté et réussi | seules les sections annoncées changent (statut, §0, §2, §3.2, §3.4, §4, §5, INV-8, §7, §9, §16, §17) |
| Recherche de `float`, `double`, `decimal`, `Math.Sqrt`, `Math.Round`, `MathF` dans `src/Bastion.Simulation/Battle/` | exécuté et réussi | aucune occurrence |
| Types du noyau cités dans `Battle/` | exécuté et réussi | seulement dans `UnitFootprints.cs` : `Footprint`, `ConvexPolygon`, `ContactGeometry.Classify`, `StaticRelation`, `Vec`, `Rational` ; `StepGeometry` dans `BattleValidation.cs` ; aucune fonction des classes 2 à 5 |
| Contrôle fumée sous Xvfb avec `--capture`, dans le clone | exécuté et réussi | code 0, 211 « SMOKE OK » (le décompte comprend les lignes de capture) ; captures examinées (§3, MI-1) |
| Intégrité du dépôt après relecture | exécuté et réussi | les 16 entrées de `git status` sont celles du départ ; tous les fichiers suivis ou non suivis sont identiques octet pour octet à l'instantané pris au début |

---

## 2. Sabotages : les tests détectent-ils ce qu'ils prétendent garder ?

Chaque défaut a été injecté seul dans le clone jetable, hors dépôt. Après chaque essai, le code a été recompilé, les tests ont été relancés, puis le fichier a été restauré et `git diff` contrôlé vide. Pour la simulation, ce sont les 93 tests `…Tests.Battle` qui ont été relancés. Pour le client, c'est le contrôle fumée headless ; le client a été recompilé proprement après chaque essai.

| # | Défaut injecté | Détecté ? | Tests ou contrôles en échec |
|---|---|---|---|
| S1 | `public static string SuspensionText(BattleState)` qui rend le motif interne | **non** (93 sur 93 réussis) | aucun (voir N-2) |
| S2 | `BattleState.ToString()` qui rend le motif interne | **non** (93 sur 93 réussis) | aucun (voir N-2) |
| S3 | Contact refusé comme un chevauchement (`!= Separated`) | oui | 19, dont l'oracle et T1K70/T1K71 |
| S4 | Inconscientes qui récupèrent | oui | 5 |
| S5 | Priorité A-10.3 / B-3 inversée | oui | 5, dont A103_B3 |
| S6 | Projection des autres camps non masquée | oui | 6, dont A103_B3 et EventsVisibleTo |
| S7 | Unité cachée cherchée dans l'état réel lors de la sélection | oui | 2, dont M6C16_HiddenUnit |
| S8 | Corps non contrôlés contre la carte | oui | 1, parité `CreateState` |
| S9 | Ordre canonique des unités supprimé | oui | 4, dont INV6 |
| S10 | Tour augmenté à la suspension | oui | 5 |
| S11 | `ActiveSide` différent selon le motif | oui | 1, test différentiel A103_B3 |
| S15 | Addition plafonnée sur 32 bits | oui | 1, parité `TurnRules.EndTurn` (`int.MaxValue`) |
| S16 | Inaptes qui ne récupèrent pas | oui | 11 |
| S20 | Doublons d'identifiant comparés sans tenir compte de la casse | oui | 1, TJ15_TJ27_T1K82 |
| C1 | Client : journal alimenté par `EventsVisibleTo(Side.Hostile)` | oui | contrôle fumée en échec, code 1, 10 contrôles en échec |
| C2 | Client : titre de la variante 7 = « aucun camp apte » | oui | contrôle fumée en échec, code 1, 2 contrôles (libellés de suspension) |
| C3 | Client : garde `_smokeTestStarted` neutralisée | oui | contrôle fumée en échec, code 1 : « prototype rechargé : aucune seconde exécution… » |

L'essai de 1 mm ne peut pas passer pour une mauvaise raison : il exige une erreur unique `ConsciousUnitsOverlap [A,B]`, avec des cases intérieures, ce qui exclut un refus par le bord de la carte (`BattleCreationTests.cs:262-284`).

---

## 3. Constats

### MAJEUR

Aucun.

### MINEUR (à corriger dans le lot)

**MI-1 — L'étape 5 de la validation manuelle du README est inexacte.**
- **Emplacement :** `src/Bastion.Client.Godot/README.md:109` ; cause dans `src/Bastion.Client.Godot/BattleScene.cs:26` (`JournalLines = 10`) et `:289`.
- **Clause :** mandat LOT-1Q, §7 (« instructions de lancement permettant au propriétaire de tester la scène ») ; mandat v1.2, §15.
- **Ce que dit le README :** après T, « le journal montre la fin de la phase Joueur, le début et la fin des phases Hostile et Neutre… ».
- **Preuve :**
  - la touche T ajoute 11 événements visibles (contrôle fumée : « journal complété des 11 événements visibles ») ;
  - le panneau n'en montre que les 10 derniers ;
  - la capture `bataille-05-touche-t.png`, produite sous Xvfb dans le clone, commence à « Tour 1 — phase Hostile : début. » ; la ligne « Tour 1 — phase Joueur : fin. » n'apparaît pas.
- **Conséquence :** à l'étape 5, le propriétaire ne verra pas ce que le README lui annonce.

**MI-2 — Le §15 du mandat v1.2 renvoie à des étapes de validation manuelle contraires à 1Q-A10.3.**
- **Emplacement :** `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md:405`, qui renvoie au livrable 4, §2.
- **Clause :** 1Q-A10.3 s'applique expressément « aux scénarios de validation manuelle » ; mandat LOT-1Q, §4 : « Intégrer les décisions complémentaires ci-dessus dans le mandat ».
- **Preuve :**
  - `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md:76`, étape 7, attend « Bataille suspendue : aucun camp apte. », message que 1Q-A10.3 écarte ;
  - l'étape 5 (`:74`) attend les « récupérations » de la phase Hostile, contraire au §3.4 ;
  - la liste « Changements par rapport à la version 1.1 » (`v1.2:28`) ne mentionne pas le §15.
- **Atténuation :** la clause de préséance (`v1.2:3`) règle le conflit en droit, et le README du client (`README.md:103-114`) donne des étapes corrigées (sous réserve de MI-1).
- **Conséquence :** lu à la lettre, le mandat fait attendre au propriétaire un message que sa propre décision interdit.

**MI-3 — Tests de développement redondants.**
- **Emplacement :** `tests/Bastion.Simulation.Tests/Battle/BattleDevelopmentTests.cs:62, 94, 122, 143, 163, 184, 231, 247`.
- **Clause :** mandat v1.2, §9 « Proportionnalité » (`v1.2:313`, « pas de tests redondants ») ; mandat LOT-1Q, §6.
- **Preuve :** chacun des 8 tests double un test d'acceptation :

| Test de développement | Test d'acceptation qu'il double |
|---|---|
| `MainBattleIsCreatedThenBegunWithPlayerRecovery` | `MainBattleOfTheScene_…` (`BattlePhaseTests.cs:525`) |
| `EndingThePlayerPhase…` | `TJ01_…_ThreeCycles…` et `MainBattleOfTheScene_…` |
| `VariantsSuspendWithDistinctInternalReasons…` | `MainBattleOfTheScene_…` et `A103_B3_…` (`:471`) |
| `SelectionFollowsTheTypedRefusals…` | `TJ06_…` (`BattleSelectionTests.cs:71`) et `M6C16_HiddenUnit…` (`:99`) |
| `ExactContact…OneMillimetre…` | `T1K70_…_T1K71_…` (`BattleCreationTests.cs:277`) |
| `ErrorsAreCompleteSorted…` | `A106_AllErrors…` (`:178`) et `INV6_CT11_…` (`BattleDeterminismTests.cs:91`) |
| `PermutedUnits…` | `INV6_CT11_…` |
| `ProneBodyFacingNorthEast…` | `ProneFacingNorthEast_…` (`BattleCreationTests.cs:333`) |

  Dans les 14 sabotages de simulation du §2, aucun n'a été détecté par un test de développement seul. Les données de la scène existent en trois copies : `BattleScenarios.cs`, `BattleTestData.cs:131-151` et `BattleDevelopmentTests.cs:30` et suivantes.
- **Conséquence :** maintenance doublée, sans gain de détection constaté ; l'effet sur la durée est négligeable.

### NOTE (sans correction requise)

**N-1 — Vues des autres camps publiques, et non-fuite côté client.**
- **Emplacement :** `BattleState.ViewOf` (`BattleState.cs:122`) et `BattleProgress.EventsVisibleTo` (`BattleResults.cs:196`).
- **Ce qui est constaté :**
  - ces deux membres sont publics pour tout camp, comme l'exigent le §3.4 et le §5 ;
  - `ViewOf(Hostile)` et `ViewOf(Neutral)` permettent à qui les appelle de déduire le motif ;
  - la lettre d'INV-8 (« ni un membre public ») est donc en tension avec le §3.4 ;
  - le code suit le §3.4, ce qui est la seule lecture compatible avec la signature imposée.
- **Où repose la garantie :** sur le client.
  - Exécuté et inspecté : la scène n'appelle que `ViewOf(Side.Player)` (`BattleScene.cs:255`) et `EventsVisibleTo(Side.Player)` (`:250`).
  - Le contrôle fumée lit les vues Hostile et Neutre (`BattleSmokeTest.cs:178, 197, 250`) dans des conditions booléennes seulement. Ses libellés sont des constantes, sans donnée issue de ces vues, et rien ne s'affiche dans la scène.
  - Le sabotage C1 est détecté.
- **Écart de dessin entre les variantes 6 et 7 :** les unités **déclarées** y diffèrent par leur marque A ou I (captures 07 et 09). C'est de l'information connue du Joueur, pas une fuite du motif. Le statut, le panneau et le journal sont identiques, au nom du scénario près.

**N-2 — Portée réelle du contrôle INV-8 par réflexion.**
- **Emplacement :** `BattleTestData.Observe` (`BattleTestData.cs:162-199`) ; `A103_B3_…NoPublicMemberDistinguishesThem` (`BattlePhaseTests.cs:471`).
- **Ce qui est couvert :** les propriétés publiques d'instance, et les méthodes d'instance qui prennent un seul `Side`.
- **Ce qui ne l'est pas :** les sabotages S1 (méthode publique statique) et S2 (surcharge de `ToString()`) exposent le motif et passent tous les tests. Le nom du test promet donc plus que ce qu'il vérifie.
- **Inspecté seulement :** j'ai relu tous les membres publics des types de `Battle`. Aucun n'expose aujourd'hui le motif : pas de `ToString` sur `BattleState`, et aucune méthode statique publique qui le lise.
- **Ce qui reste à faire :** le rapport de fin de mandat doit consigner cette limite.

**N-3 — Écarts E1 à E7 au §5 : justifiés, sans effet de bord constaté.**
- **E1** (`Events` interne, `BattleProgress` en classe) : corrige une incohérence du mandat v1.2 lui-même. Le §5 garde `Events` public (`v1.2:250`), ce qui contredirait INV-8 (`v1.2:280`).
- **E2** (`PhaseEnded`) : nécessaire à « l'entrée et la fin de phase » du §3.4, sans motif.
- **E3** (`SideView.Map`) : exigé par le §3.4.
- **E4** (membres de commodité) : aucun texte ne nomme un motif (A103_B3 et lecture du code).
- **E5** (exceptions) : correspond à des arguments invalides, non à des données de scénario.
- **E6** (`ActiveSide` vaut Neutre après une suspension) : identique pour les deux motifs ; S11 montre qu'un écart serait détecté.
- **E7** (`ValueList`) : type interne ; aucun transtypage n'est possible hors de l'assembly.

**N-4 — Titres des variantes.**
- **Emplacement :** `BattleScenarios.cs:61-67`.
- **Ce qui est constaté :** le client affiche « variante 6 » et « variante 7 », et non les titres du §3.6 (`v1.2:134`), « Joueur sans unité apte » et « aucun camp apte ».
- **Appréciation :** l'écart est justifié par 1Q-A10.3, qui prévaut. Le sabotage C2 montre que le contrôle fumée signale le libellé interne.
- **Ce qui reste à faire :** consigner l'écart au rapport final.

**N-5 — Registre : fidèle, sans ajout de règle.**
- **Citations :** les citations de la section 12 (`GAMEPLAY-DECISIONS.md:1205-1208`) reprennent mot pour mot la transcription (L17-19, L22-24, L27-32, L34-36). Leurs dernières phrases sont omises sans « […] », alors que le §0 du mandat le marque pour 1Q-QF1.
- **Effet attribué à 1Q-T1 :** le texte « aucune des tranches I1 à I3 » s'appuie sur l'exclusion existante de la section 9 (`:1172`), et non sur la parole du propriétaire (« en I1 »). Il est cohérent et ne crée aucune règle.
- **Notation :** « R5 et Q10 » (`:999`) est écrit sans le préfixe « 1P- » que la règle de notation exige (`:1009`).
- **Constaté (lecture) :**
  - la décision de MEC-0006 commence toujours par « acceptée » (`:1018`) ;
  - MEC-0005 reste `MODIFICATION-PROPOSEE` (`:857`), décision `reportée` (`:860`), état `non commencé` (`:865`) ;
  - le diff du registre se limite aux quatre emplacements autorisés par le §4 : section 10 de MEC-0005, M6-C06, M6-C12 et section 12.

**N-6 — Noyau.**
- **Emplacement :** `UnitFootprints.cs:21-27`.
- **Ce qui est constaté :** le fichier emploie, outre `Footprint`, `ConvexPolygon` et `Classify`, les types arithmétiques `Vec` et `Rational`, la conversion implicite vers `Surd`, et `StaticRelation`, type de résultat de `Classify`.
- **Appréciation :** `Vec`, `Rational` et `Surd` datent de MEC-0003 (commit `01de0cb`, d'après `git log`). Ils sont indispensables à la formule du §3.1. Aucune fonction des classes 2 à 5 n'est employée. Pas d'objection au regard d'AN-2.

**N-7 — Le motif interne nommé dans des textes destinés aux développeurs.**
- **Emplacement :** le journal du contrôle fumée (`BattleSmokeTest.cs:179, 198`) et le README du client (`README.md:94`, « B-3 pour la variante 6, A-10.3 pour la variante 7 »).
- **Appréciation :** ces textes, destinés aux développeurs et au propriétaire, nomment les motifs internes, comme le libellé même du §9 du mandat. Rien n'est affiché au Joueur dans la scène.

**N-8 — Contrôle des motifs sur une copie des données.**
- **Ce qui est constaté :** le motif interne des variantes 6 et 7 est vérifié en .NET sur la copie des données de la scène (`BattleTestData.cs`), et non sur `BattleScenarios.cs`. Le projet de tests ne référence pas le client, ce que le §9 admet.
- **Couverture d'une dérive :** une dérive des données du client serait en partie détectée par les contrôles des conditions de motif du contrôle fumée.

---

## 4. Points de la demande, réponses directes

- **Comportements du §3, signatures du §5, invariants du §6, exclusions du §7 :** conformes, sous les écarts E1 à E7 (N-3).
  - Aucune marche, aucun changement de posture, aucune révélation, perception, combat ni IA (lecture du code).
  - Aucune reprise de suspension : `EndPlayerPhase` est refusé (S10 et tests T1K78).
- **1Q-A10.3 :**
  - un seul message, constante `BattleRules.SuspendedMessage`, avec des espaces U+0020 avant le deux-points (testé) ;
  - aucun moyen public de distinguer les motifs dans la scène, son journal ni les événements visibles du Joueur (contrôle fumée, captures 07 et 09, sabotages C1 et C2) ;
  - réserves : N-1 (vues des autres camps, imposées par le §3.4) et N-2 (portée du contrôle par réflexion).
- **Données de la scène :** identiques au tableau du §3.6 (lecture croisée de `BattleScenarios.cs`, `BattleTestData.cs` et `README.md`) ; aucune correction n'a été faite.
- **Client :**
  - non-régression du prototype établie : 120 lignes identiques, remesurées sur la base ;
  - le diff de `PrototypeScene.cs` se limite aux trois changements autorisés : garde, touche 5, ligne de légende ;
  - le diff de `SmokeTest.cs` se limite à la fin de `RunAsync` ; codes de sortie 0, 1 ou 2 ;
  - la chaîne du contrôle fumée sort bien avec le code 1 en cas d'échec (C1 à C3).
- **Mandat v1.2 :** fidèle à la v1.1 et aux décisions, sauf le §15 (MI-2) ; SHA-256 de l'index conformes.
- **Traçabilité :** la ligne du §14 est acceptée par le script de traçabilité sur le registre modifié (code 0).

---

## 5. Non vérifié

- **Hors de portée de cette relecture :** la CI GitHub, la description de la PR et son unicité de ligne de traçabilité (C10, C11), ainsi que le rapport de fin de mandat `docs/reviews/LOT-1Q-I1-BATAILLE-PHASES-SELECTION.md`, qui n'existe pas encore.
- **Transcription LOT-1Q :** je l'ai comparée seulement au message extrait par le coordinateur, hors dépôt ; elle lui est identique au saut de ligne final près. Son identité avec le message du propriétaire n'est pas vérifiée.
- **Fichiers `.cs.uid` :** leur génération par Godot 4.7.2 n'est pas vérifiable a posteriori. Leur format est valide, et Godot charge la scène sans avertissement.
- **Essais physiques :** aucun écran réel, aucun clavier AZERTY ni souris physiques, ni macOS ni Windows, ni ouverture dans l'éditeur. Seuls ont été faits le mode headless et Xvfb, avec des événements simulés.
- **Lancement interactif sans `--smoke-test` :** non essayé. Le lancement fenêtré a été exercé sous Xvfb, avec le contrôle fumée.
- **Inspecté seulement :** l'absence de règle dans le client (C9, lecture de `BattleScene.cs`) ; la réévaluation de l'aptitude à chaque entrée de phase et à chaque clôture (lecture de `PhaseEngine.Run`, inobservable en I1).

---

## 6. Avis

**Favorable sous réserve des corrections MI-1 à MI-3.**

Aucun constat ne bloque la publication. Le code de simulation est conforme au mandat v1.2 et aux décisions 1Q, et je n'ai trouvé aucune fuite publique du motif de suspension, sous les limites décrites en N-1 et N-2. Les tests détectent 12 des 14 sabotages de simulation ; les deux qui passent sont les angles morts déjà signalés en N-2. Ils détectent aussi les 3 sabotages du client. La non-régression du prototype est établie par une mesure indépendante de la base.

Les notes N-2 et N-4 sont à reprendre dans le rapport de fin de mandat. La validation finale appartient au propriétaire.

---

## Annexe — LOT-1Q — Tranche I1 de MEC-0006 — Relecture ciblée des corrections MI-1 à MI-3 et N-5

*Annexe ajoutée par le coordinateur : relecture ciblée des corrections, faite par un agent relecteur distinct après le traitement des constats MI-1 à MI-3 et N-5 ci-dessus. Les empreintes et décomptes cités dans le corps du rapport sont ceux de l'état relu en premier ; l'annexe porte ceux de l'état corrigé.*

**Relecteur :** agent distinct du producteur, de l'auteur des tests d'acceptation, du coordinateur et du premier relecteur. Je n'ai rien modifié dans le dépôt et je n'ai rien commité. Les essais et les sabotages ont été faits dans un clone jetable, hors dépôt. Ce rapport ne vaut pas validation finale : elle appartient au propriétaire.

**Objet relu.** Arbre de travail de la branche `claude/lot-1q-i1-bataille-phases-selection`, HEAD = base = `origin/main` = `7ddab28d25702a8de69292b2a68ce2117177f2ac`, rien n'est commité. Les corrections annoncées par le producteur et le coordinateur ont été lues comme des déclarations. Chaque affirmation reprise ci-dessous a été vérifiée par une commande, sauf mention « inspecté seulement » ou « non vérifié ».

**Référence « avant correction ».** Le clone jetable de traçabilité du premier relecteur porte un commit de l'arbre de travail daté de 17:58:49, hors dépôt. Je l'ai comparé à un clone de l'arbre actuel (`git diff --name-status`). Seuls 5 fichiers diffèrent :
- `docs/gameplay/GAMEPLAY-DECISIONS.md` ;
- `docs/mandates/BASTION-MANDAT-LOT-1Q-I1-v1.2.md` ;
- `docs/mandates/README.md` ;
- `src/Bastion.Client.Godot/README.md` ;
- `tests/Bastion.Simulation.Tests/Battle/BattleDevelopmentTests.cs`.

Aucun fichier n'est ajouté ni supprimé. Indépendamment, `find -newer` sur le rapport du premier relecteur liste exactement ces 5 fichiers.

Quatre états sont distingués : **exécuté et réussi**, **exécuté et échoué**, **inspecté seulement**, **non vérifié**.

---

### 1. Commandes demandées, dans le dépôt, une à la fois

| # | Commande | État | Code | Relevé |
|---|---|---|---:|---|
| 1 | `dotnet build` | exécuté et réussi | 0 | « 0 Warning(s) », « 0 Error(s) » ; la DLL de tests est postérieure à la dernière modification de `BattleDevelopmentTests.cs` |
| 2 | `dotnet test --filter "FullyQualifiedName~Bastion.Simulation.Tests.Battle"` | exécuté et réussi | 0 | « Passed! - Failed: 0, Passed: 87, Skipped: 0, Total: 87, Duration: 3 s » ; **87 attendus** = 93 − 6 (85 d'acceptation et 2 de développement, ce que confirme le sabotage D1 ci-dessous : 2 en échec, 85 réussis) |
| 3 | `dotnet format --verify-no-changes` | exécuté et réussi | 0 | aucune sortie |

### 2. Autres vérifications exécutées (clone jetable, hors dépôt, sauf mention)

| Vérification | État | Résultat |
|---|---|---|
| Clone de l'arbre actuel : les 34 fichiers sont identiques octet pour octet à ceux du dépôt (`cmp`) | exécuté et réussi | 0 différence |
| Sonde temporaire compilant `src/Bastion.Client.Godot/BattleScenarios.cs` dans le projet de tests du clone : journal de la scène reproduit (chargement, puis T, puis `TakeLast(10)`) | exécuté et réussi | 5 lignes après chargement ; **11** ajoutées par T ; 10 lignes affichées, de « Tour 1 — phase Hostile : début. » à « Tour 2 — P4 récupère : TU 60 → 60, énergie 30 → 50. » ; tour 2, phase Joueur, `AwaitingPlayer` |
| Même sonde : `BattleScenarios.For(5, 6, 7)` comparé à `BattleTestData.MainBattle()` et à ses variantes | exécuté et réussi | unités, déclarations et terrain inconnu égaux (égalité de records) ; carte identique case par case (dimensions, terrain, blocage, murs : 1 case bloquée, 1 mur vu de ses deux côtés) ; **seules les relations diffèrent** ; messages visibles identiques au chargement et après T ; même motif interne pour 6 et 7 ; relevé `Observe` de l'état après T identique à relations égales |
| `scripts/harness/check-simulation-trace.sh 7ddab28… <description>` ; la ligne du §14 (ligne 394 du mandat, identique octet pour octet) est seule sur sa ligne | exécuté et réussi | **code 0** : « Déclaration MEC-0006 reconnue (fiche présente, décision « acceptée ») » |
| Même script, témoin négatif `MEC-0005` | exécuté, échec attendu | code 1 : « la décision du propriétaire n'est pas « acceptée » » |
| Même script, témoin négatif : ligne précédée d'une puce | exécuté, échec attendu | code 1 : « déclaration mal formée… » |
| `sha256sum` des documents de `docs/mandates/` comparé à l'index | exécuté et réussi | 31 lignes indexées, 31 concordantes. `BASTION-MANDAT-LOT-1Q-I1-v1.2.md` = `6f1040643d453172c99aa810b901deb36d875390b9b34fc1175f448b58e53316`, valeur de l'index (ligne 43). L'index porte 32 empreintes : la 32ᵉ (ligne 37, `85ead84a…`) désigne un document hors du dépôt, ligne inchangée depuis `origin/main` |
| Citations de 1Q-T1, 1Q-T2, 1Q-A10.3 et 1Q-QF1 (registre et §0 du mandat) comparées par script à la transcription, lignes 17-20, 22-25, 27-32 et 34-38 | exécuté et réussi | chaque fragment est verbatim et dans l'ordre ; chaque texte omis est marqué « […] » (détail au §3, N-5) |
| Recherche d'un identifiant `Qn` sans préfixe hors citation dans les lignes ajoutées au registre | exécuté et réussi | aucun ; témoin : la même recherche sur le registre d'avant correction trouve « R5 et Q10 » |
| `git diff origin/main -- docs/gameplay/GAMEPLAY-DECISIONS.md` | exécuté et réussi | 4 emplacements seulement : section 10 de MEC-0005 (l. 999), M6-C06 (l. 1083), M6-C12 (l. 1099), section 12 (l. 1198 et suivantes) |
| `diff` du projet v1.1 (`docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md`) contre le mandat v1.2 | exécuté et réussi | 23 blocs, tous dans des sections annoncées par la liste du §0 (détail au §3, MI-2) |
| Périmètre : `git status --short`, `git diff --name-status 7ddab28 HEAD` (clone) | exécuté et réussi | 29 ajouts et 5 modifications, soit les 34 fichiers de la première relecture. Aucun sous `Movement/`, `Turns/`, `.claude/`, `scripts/`, `.github/`, `CLAUDE.md`, `docs/decisions/` ni `docs/references/`. Aucun sur `InternalsVisibleToTests.cs`, `Main.tscn`, `project.godot`, le `.csproj` du client ni un test existant |
| Dates de modification hors `bin/`, `obj/` et `.godot/` | exécuté et réussi | sous `src/Bastion.Simulation/`, la plus récente est à 17:02:15. Sous `src/Bastion.Client.Godot/`, seul `README.md` est postérieur à 17:09 (18:20). Tests d'acceptation : le plus récent est à 17:50:14 |
| Rendu Markdown de la section « Validation manuelle proposée » (`pandoc -f gfm`) | exécuté et réussi | l'étape 5 garde sa sous-liste et son paragraphe ; la liste numérotée continue à l'étape 6 |
| Intégrité du dépôt en fin de relecture | exécuté et réussi | `git status --short` inchangé ; mêmes 34 fichiers ; 0 différence octet pour octet avec l'instantané pris au début de cette relecture |

#### Sabotages

Chaque défaut a été injecté seul dans le clone jetable. Les 87 tests `…Tests.Battle` ont ensuite été relancés. Le fichier a été restauré par `git checkout`, puis le clone contrôlé propre. Pour D4 et D6, le même défaut a aussi été essayé avec l'ancien `BattleDevelopmentTests.cs` (8 tests), puis le clone a été restauré et contrôlé propre.

| # | Défaut injecté | Tests en échec (arbre actuel, 87) | Avec les 8 anciens tests (93) |
|---|---|---|---|
| D1 | Texte de l'entrée de phase : « début. » devient « ouverture. » (`BattleResults.cs:144`) | **2** : les deux tests de développement conservés ; les 85 tests d'acceptation passent | — |
| D2 | Fins de phase projetées insérées en tête de la liste visible (`BattleResults.cs:214`) : l'ordre change, pas le contenu | **1** : `EndingThePlayerPhaseRunsHostileAndNeutralThenOpensTurnTwo` seul | — |
| D3 | Événement « Tour 1 — phase Joueur : fin. » supprimé (`PhaseEngine.cs:33`) | **1** : `EndingThePlayerPhase…` seul | — |
| D4 | Unité **inconsciente d'un autre camp** refusée `UnitNotFit` au lieu de `NotOwnUnit` (branche ajoutée avant `BattleRules.cs:61`) | **0** (87 sur 87 réussis) | 1 : `SelectionFollowsTheTypedRefusalsWithoutLeakingHiddenUnits` (supprimé) |
| D5 | Événement de suspension placé avant le dernier passage de phase (`PhaseEngine.cs:84`) | 1 : `TJ28_T1K75_…` (acceptation) | — |
| D6 | Libellé de relation **blanc** (`" "`) admis : `IsNullOrWhiteSpace` devient `IsNullOrEmpty` (`BattleValidation.cs:334`) | **0** (87 sur 87 réussis) | 1 : `ErrorsAreCompleteSortedAndIndependentOfUnitOrder` (supprimé) |

---

### 3. Constats de la première relecture

#### MI-1 — Étape 5 de la validation manuelle du README : **levé**

**Ce que dit le code :**
- `PhaseEngine.EndPlayerPhase` (`PhaseEngine.cs:33-34`) émet la fin de la phase Joueur, puis les phases Hostile et Neutre, puis la clôture du cycle.
- `BattleProgress.EventsVisibleTo` (`BattleResults.cs:196-219`) garde, pour les autres camps, l'entrée et une fin `PhaseEnded`. Elle masque leurs récupérations.
- `BattleScene.cs` vide le journal au seul chargement (`:196`) et l'accumule (`:250`). Il n'affiche que les 10 dernières lignes : `JournalLines = 10` (`:26`), `TakeLast` (`:289`). Inspecté seulement pour le client.

**Preuve exécutée :**
- La sonde rejoue cette logique sur les données mêmes du client : T ajoute **11** événements visibles. Le journal affiché commence à « Tour 1 — phase Hostile : début. ». « Tour 1 — phase Joueur : fin. » en sort.
- Les 10 puces de l'étape 5 (`README.md:110-119`) ont été comparées par script aux 11 textes du test conservé `EndingThePlayerPhase…`. Ce test passe dans le dépôt (commande 2). Les puces sont **identiques, caractère pour caractère, aux 10 derniers** textes ; le premier évincé est « Tour 1 — phase Joueur : fin. ».
- L'annonce de « onze événements » et l'affichage « Tour : 2 », « Phase : Joueur » (`README.md:109, 121` ; `BattleScene.cs:263-264`) concordent avec la sonde : tour 2, phase Joueur, `AwaitingPlayer`.

**Corroboration :** la capture `bataille-05-touche-t.png` du premier relecteur (hors dépôt) montre ces 10 lignes, dans cet ordre. Elle a été produite sous Xvfb sur le même code client : `BattleScene.cs` est inchangé depuis. Je n'ai pas relancé Godot moi-même.

**Autres étapes du README (inspecté, et recoupé par la sonde pour les valeurs) :**
- **Étape 2** (`:106`) : exacte. Le journal du chargement compte 5 lignes : l'entrée en phase, puis P1 30→60 TU et 50→70 d'énergie, P2 60→60 et 100→100 (« inchangé »), P3 0→60 et 0→20, P4 10→60 et 10→30. Aucune ligne pour P5. Le panneau affiche « Tour : 1 » et « Phase : Joueur ».
- **Étapes 3 et 4** : cohérentes avec `CheckSelection` (`BattleRules.cs:58-64`) et les données.
- **Étapes 6 à 10** : inchangées depuis la première relecture. Leur contrôle fumée n'a pas été relancé par moi.

**Motif interne :** la nouvelle étape 5 ne nomme aucun motif de suspension. Les libellés internes de `BattlePhaseTests.cs:22` n'apparaissent, dans le README, qu'aux lignes 94, 135 et 136. Ces textes sont destinés aux développeurs et au propriétaire, et ils sont inchangés (N-7 de la première relecture).

#### MI-2 — §15 du mandat v1.2 : **levé**

**Le §15 (`v1.2:405`) :**
- Il renvoie aux dix étapes de « Validation manuelle proposée » du README. Cette section existe et compte dix étapes.
- Il précise l'étape 5 : « début et fin, sans récupération ni autre détail ». C'est conforme au §3.4 (`v1.2:125`) et au README.
- Il précise l'étape 7 : « Bataille suspendue : aucune unité jouable. ». C'est conforme à 1Q-A10.3 (§0, `v1.2:23`) et au README (`:123`).

**Liste des changements du §0 (`v1.2:28`) :**
- Elle mentionne désormais le §15.
- Les 23 blocs du `diff` v1.1 → v1.2 tombent tous dans des sections annoncées : titre, statut, emplacement et version ; §0 ; §2 ; §3.2 ; §3.4 ; §4 ; §5 ; INV-8 ; §7 ; §9 ; §15 ; §16 ; §17.

**Historique et citation :**
- La ligne 1.2 du §17 (`v1.2:421`) mentionne « y compris dans la validation manuelle (§15) ».
- « […] » est ajouté à 1Q-T2 du §0 (`v1.2:22`) : le texte omis est exactement « Aucun nouvel arbitrage sur ce sujet n'est nécessaire pour I1. »

**Empreintes :**
- `sha256sum` du mandat v1.2 = `6f1040643d453172c99aa810b901deb36d875390b9b34fc1175f448b58e53316`, valeur de l'index (`docs/mandates/README.md:43`).
- Les 31 documents indexés concordent tous.
- L'ancienne empreinte `b694ad80…` n'apparaît plus nulle part dans le dépôt.

**Ce qui reste :** voir NC-2.

#### MI-3 — Tests de développement redondants : **levé quant à la redondance** ; un nouveau constat en découle (NC-1)

**Fichier modifié (`git diff`) :**
- `BattleDevelopmentTests.cs` passe de 263 à 71 lignes et de 8 à 2 tests.
- Les deux corps conservés sont identiques aux anciens, au remplacement près de `new UnitId("P1")` par `Id("P1")`.
- Aucun autre fichier de tests n'a changé depuis 17:58, et le plus récent test d'acceptation date de 17:50:14.

**Équivalence de `BattleTestData.MainBattle()` :** établie par exécution, pas seulement par lecture (sonde, §2). Seuls les libellés de relation diffèrent, et ils sont sans effet sur les messages ni sur l'état observé.

**Valeur propre des 2 tests conservés :** établie par sabotage.
- D1 : seuls ces 2 tests détectent un changement de texte.
- D2 et D3 : seul `EndingThePlayerPhase…` détecte un changement d'**ordre** des événements visibles, ou la disparition de « Tour 1 — phase Joueur : fin. ».
- Les 85 tests d'acceptation passent dans ces trois cas. La déclaration du producteur est donc exacte sur ce point.

**Couverture des 6 tests supprimés :**
- Quatre le sont entièrement : 1 mm, couché NE, permutations, variantes. J'ai comparé chaque assertion au test d'acceptation correspondant ; pour l'ordre de la suspension, le sabotage D5 est détecté par `TJ28_…`.
- Deux portaient chacun **une assertion qu'aucun test restant ne vérifie** : voir NC-1.

#### N-5 — Registre : **levé**

**Citations :** les citations de 1Q-T1, 1Q-T2 et 1Q-QF1 de la section 12 de MEC-0006 (`GAMEPLAY-DECISIONS.md:1205, 1206, 1208`) sont verbatim. Chacune finit par « […] », qui marque exactement le texte omis :
- 1Q-T1 : « Cette décision ne nécessite aucune implémentation du changement de posture en I1. » ;
- 1Q-T2 : « Aucun nouvel arbitrage sur ce sujet n'est nécessaire pour I1. » ;
- 1Q-QF1 : « Consigner cette modification dans les documents normatifs applicables. Son implémentation relève de la tranche I3, et non de I1. ».

1Q-A10.3 (`:1207`) est complète, sans marque.

**Notation :** la section 10 de MEC-0005 (`:999`) porte « R5 et 1P-Q10 ». C'est conforme à la règle de notation de MEC-0006 et à l'usage de la ligne 993 (« 1P-Q7, 1P-Q10 »). 1P-Q10 est bien la décision « Un contact au seul instant initial ne déclenche pas de révélation » (`:1067`).

**Statuts :**
- La décision de MEC-0006 commence toujours par « acceptée — » (`:1018`). Le script de traçabilité l'accepte (code 0).
- MEC-0005 reste `MODIFICATION-PROPOSEE` (`:857`), décision **reportée** (`:860`), état `non commencé` (`:865`).

---

### 4. Nouveaux constats

#### MAJEUR

Aucun.

#### MINEUR

**NC-1 — Deux assertions supprimées avec MI-3 n'étaient couvertes par aucun test restant.**
- **Emplacement :**
  - ancien `BattleDevelopmentTests.cs:154` : H4, inconsciente et Hostile, refusée `NotOwnUnit` ;
  - ancien `BattleDevelopmentTests.cs:200` : libellé de relation `" "`, refusé `InvalidRelations` ;
  - code gardé : `BattleRules.cs:61` et `BattleValidation.cs:334`.
- **Preuve :** sabotages D4 et D6 (§2). Sur l'arbre actuel, **87 sur 87 réussis**. Avec l'ancien fichier, 1 échec chacun, porté par un test supprimé. Les tests d'acceptation ne couvrent :
  - le refus `NotOwnUnit` que pour une unité adverse **morte** ou **inapte** (`BattleSelectionTests.cs:71`, H3 et N1) ;
  - `InvalidRelations` que pour un libellé **vide** (`BattleCreationTests.cs:91-93, 204`).
- **Portée :**
  - **D4** touche un refus typé exigé (§3.3 ; `NotOwnUnit` : « Unité connue d'un autre camp »). L'unité reste refusée, seul le type change. Le défaut injecté est artificiel : il faut ajouter une branche.
  - **D6** touche un choix du producteur, au-delà de la lettre du mandat (`v1.2:89`, « libellé de relation vide » ; §3.5, « non vide »).
  - Aucun comportement actuel n'est faux.
- **Conséquence :**
  - L'affirmation « six tests entièrement couverts », reprise dans le brouillon du rapport de fin de mandat (hors dépôt, tableau des constats, ligne MI-3), est **inexacte** pour deux assertions.
  - Telle quelle, elle entrerait dans un rapport versionné comme un fait vérifié.
  - Le choix entre accepter ces deux trous et le dire, ou les couvrir, appartient au coordinateur.

#### NOTE

**NC-2 — Le §15 ne cite que les étapes 5 et 7, alors que les étapes du README diffèrent aussi ailleurs du livrable 4.**
- **Où :**
  - livrable 4, étape 6 (`docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md:75`) : variante titrée « Joueur sans unité apte », libellé interne de B-3 ;
  - livrable 4, étape 2 (`:71`) : panneau « Tour 1 — phase Joueur ».
- **Ce que fait le README :** à l'étape 6, il dit « Appuyer sur 6 », sans titre ; à l'étape 2, il dit « Tour : 1 » et « Phase : Joueur ».
- **Effet :** le §15 désigne le README comme la référence à suivre, donc sans effet pratique. Le §3.6 (`v1.2:134`) garde lui aussi les titres « Joueur sans unité apte » et « aucun camp apte ». C'est le N-4 de la première relecture, inchangé et hors des corrections relues.

**NC-3 — Documents de travail hors dépôt à mettre à jour avant versionnement.**
- Le brouillon du rapport de fin de mandat (hors dépôt) donne encore, dans son tableau des fichiers, l'empreinte **`b694ad80…8366`** pour le mandat v1.2. L'empreinte réelle est `6f104064…3316`. Son tableau des constats donne pourtant la bonne valeur.
- Le rapport du premier relecteur cite `b694ad80…8366` comme conforme. C'était exact à 17:58 ; le mandat a changé depuis. Il parle aussi de « 32 fichiers indexés » ; je compte 31 documents indexés et 32 empreintes, la 32ᵉ désignant un document hors du dépôt.

**NC-4 — Le mandat v1.2 a été modifié après la première relecture, sous le même numéro de version.**
- **Règle :** `docs/mandates/README.md:3` dispose que les documents du dossier sont conservés tels que reçus.
- **Constat :** le fichier n'a jamais été commité (non suivi). Aucune version archivée n'est donc altérée. La modification est tracée au §17 et l'empreinte de l'index est recalculée.
- **À relever :** la version relue par la première relecture (`b694ad80…`) n'est plus celle qui sera archivée (`6f104064…`).

**NC-5 — Versionnement du présent rapport.**
- Le §4 du mandat n'autorise, sous `docs/reviews/`, que `LOT-1Q-I1-BATAILLE-PHASES-SELECTION.md` et `…-RELECTURE.md`.
- Versionné comme annexe **à l'intérieur** de `…-RELECTURE.md`, ce rapport reste dans le périmètre. Versionné comme fichier distinct, il en sortirait.

---

### 5. Non vérifié

- **Rendu dans Godot :** je n'ai pas relancé le client. Ni le contrôle fumée headless, ni la capture sous Xvfb, ni l'essai interactif n'ont été refaits. L'affichage réel du journal après T repose sur trois éléments :
  - la lecture de `BattleScene.cs` ;
  - la sonde .NET, qui rejoue sa logique sur `BattleScenarios.cs` ;
  - la capture du premier relecteur, produite sur un code client inchangé depuis.
- **Suite complète :** `dotnet test` complet, `test-hooks.sh`, et la compilation et le format du client n'ont pas été relancés. C'était hors de la demande ; le coordinateur les relancera.
- **Hors de portée :** la description réelle de la PR, la CI GitHub et le rapport de fin de mandat versionné.
- **Transcription LOT-1Q :** son identité avec le message du propriétaire n'est pas vérifiée. Elle a servi de référence aux citations.

---

### 6. Avis

**Favorable, sous réserve du traitement de NC-1.**

- MI-1, MI-2, MI-3 (quant à la redondance) et N-5 sont **levés**, preuves à l'appui.
- Aucun code de production n'a changé depuis la première relecture.
- Aucun fichier de tests d'acceptation n'a été modifié.
- Le périmètre reste celui du §4.
- La ligne de traçabilité du §14 est acceptée par le script (code 0).
- Les deux tests conservés ont une valeur de détection propre, démontrée (D1 à D3).

NC-1 ne demande pas forcément du code : il faut au minimum que le rapport ne présente pas les six tests supprimés comme « entièrement couverts ». NC-2 à NC-5 sont des notes. La validation finale appartient au propriétaire.
