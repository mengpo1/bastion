using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Contrôle fumée de la scène de bataille (MEC-0006, tranche I1 ; mandat LOT-1Q-I1, §9 ; complété pour la tranche I2
/// par le lot 1R, après les contrôles de la tranche I1, inchangés et dans le même ordre), enchaîné par
/// <see cref="SmokeTest"/> après les contrôles inchangés des scénarios 1 à 4. Il vérifie que les trois scénarios de la
/// scène sont créés sans erreur par le moteur, ouvre la scène par la touche 5 du prototype, sélectionne, termine une
/// phase, charge les variantes 6 et 7, puis revient au prototype par la touche Échap. Comme <see cref="SmokeTest"/>, il
/// envoie des clics et des touches à la fenêtre et compare l'état de la scène, son panneau et son journal aux
/// résultats du moteur et aux valeurs du mandat. La scène du prototype est remplacée puis rechargée : le contrôle ne
/// garde que l'arbre de scène. Le motif interne d'une suspension n'étant accessible qu'aux tests .NET, les variantes
/// sont contrôlées ici par les conditions de leur motif, lues dans les vues publiques des camps, et par le message
/// unique de suspension (1Q-A10.3).
/// </summary>
/// <remarks>
/// Depuis l'addendum correctif nº 2 du lot 1R, le plateau est isométrique : chaque clic vise un point rendu par la
/// projection de la scène (<see cref="Aim"/>), dont la scène confirme qu'il désigne bien la case voulue
/// (<see cref="BattleScene.PickAt"/>). Une dernière section contrôle la présentation : panneau de débogage, bandeau,
/// bouton de fin de tour, commandes de vue, clic sur le bandeau, atténuation, fenêtre et, depuis la décision M2 du
/// propriétaire (option B), priorité des silhouettes au clic et au survol, à trois niveaux. Depuis le lot 1S (tranche
/// I3), une dernière partie, après toutes les autres, inchangées et dans le même ordre, joue par l'interface les huit
/// essais de la bataille à unités cachées (touche 9) : relecture pas à pas, interruption, rencontres, révélations,
/// maintien, disparitions, persistance, et non-fuite des unités cachées. Depuis le lot 1T (MEC-0007), une dernière
/// partie contrôle l'observation tactique (touche 0) : commandes du soldat, découvertes, interruption, vue d'un autre camp.
/// Depuis la correction de l'emprise couchée (décision du propriétaire du 12 décembre 2026), une dernière partie compare
/// le client aux valeurs du propriétaire écrites en clair, et non à la vue : soldat couché dans les huit orientations, et
/// toute unité couchée peinte pendant tout le contrôle, corps compris (<see cref="LyingAsync"/>). Depuis le LOT-1T v1.1
/// (phase 1), une dernière partie contrôle les corps peints et ciblés à leur volume, les trois états couchés, et le bandeau
/// d'événements, hors du plateau à plusieurs tailles de fenêtre, avec son journal (<see cref="BodiesAndEventsAsync"/>).
/// Depuis le LOT-1T v1.1 (phase 2), une dernière partie contrôle l'œil et la tête du couché, et le mode « orienter vers une
/// case » (<see cref="OrientAndEyeAsync"/>). Depuis l'ancrage du couché par la tête (décision du propriétaire du 12 décembre
/// 2026), les contrôles du couché attendent le corps 750 mm derrière le centre de sa case et l'œil en son centre, et
/// contrôlent ses deux cases, au cadre de sélection et au survol ; une dernière partie contrôle la création et le chargement
/// des touches 0 et 5 à 9 avec des couchés ancrés (<see cref="AnchorAsync"/>). Depuis la consolidation de
/// l'ancrage, une dernière partie contrôle un soldat qui se couche face à un obstacle, l'arrière libre, et sa tête
/// au même point du sol à chaque posture (<see cref="LyingAtCrateAsync"/>) ; un contrôle final vérifie ensuite les
/// relevés des couchés pris depuis la dernière vérification du relevé (<see cref="CheckLyingSinceMark"/>).
/// </remarks>
internal static class BattleSmokeTest
{
    private static readonly UnitId P1 = new("P1");
    private static readonly UnitId H1 = new("H1");
    private static readonly GridPosition HiddenCell = new(6, 1);

    /// <summary>Libellés qui ne doivent jamais être montrés au Joueur : noms des motifs internes de suspension.</summary>
    private static readonly string[] InternalReasonLabels =
        ["aucun camp apte", "contrôleurs inactifs", "joueur sans unité apte", "NoSideFit", "PlayerWithoutFitUnit", "A-10.3", "B-3"];

    /// <summary>Exécute le contrôle et rend le nombre de contrôles en échec.</summary>
    internal static async Task<int> RunAsync(SceneTree tree)
    {
        int failures = 0;
        void Check(bool condition, string description)
        {
            GD.Print($"SMOKE {(condition ? "OK" : "ÉCHEC")} : {description}");
            if (!condition)
            {
                failures++;
            }
        }

        // Avec « --capture=<dossier> » et un affichage, une image par étape ; en mode headless, SmokeTest a déjà
        // compté la demande de capture comme un échec.
        string? captureDirectory = OS.GetCmdlineUserArgs()
            .FirstOrDefault(argument => argument.StartsWith("--capture=", StringComparison.Ordinal))?["--capture=".Length..];
        if (DisplayServer.GetName() == "headless")
        {
            captureDirectory = null;
        }

        int step = 0;

        // Correction de l'emprise couchée (LOT-1T, décision du propriétaire du 12 décembre 2026) : chaque unité couchée peinte,
        // corps compris, est relevée à chaque image du contrôle, dans toutes les parties, et comparée en fin de contrôle aux
        // valeurs du propriétaire (LyingAsync). Le relevé ne fait que lire le dernier dessin.
        var lying = new LyingSurvey();
        async Task Settle(string name)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            if (tree.CurrentScene is BattleScene sampled && GodotObject.IsInstanceValid(sampled))
            {
                lying.Sample(sampled, name);
            }

            if (captureDirectory is not null)
            {
                await tree.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                step++;
                string path = $"{captureDirectory}/bataille-{step:00}-{name}.png";
                Check(tree.Root.GetTexture().GetImage().SavePng(path) == Error.Ok, $"capture {path}");
            }
        }

        Viewport root = tree.Root;

        // Les trois scénarios de la scène sont des données : le moteur doit les créer sans erreur.
        foreach (int key in new[] { BattleScenarios.Main, BattleScenarios.PlayerUnitsUnfit, BattleScenarios.AllUnitsUnfit })
        {
            BattleScenario scenario = BattleScenarios.For(key);
            BattleCreation creation = BattleRules.Create(scenario);
            Check(creation.Succeeded && creation.Errors.Count == 0,
                $"scénario de bataille « {BattleScenarios.Title(key)} » créé sans erreur par le moteur ({scenario.Units.Count} unités"
                + $"{string.Concat(creation.Errors.Select(error => " ; " + error.Message))})");
        }

        // Touche 5 depuis le prototype, telle qu'un clavier AZERTY la donne : libellé « ( », position de la touche 5.
        PrototypeScene? prototype = tree.CurrentScene as PrototypeScene;
        Check(prototype is not null && prototype.Scenario == 1 && prototype.HudText.Contains("5 : scène de bataille", StringComparison.Ordinal),
            "prototype au scénario 1 avant la touche 5, touche 5 mentionnée dans la légende du panneau");
        PressKey(root, Key.Parenleft, Key.Key5);
        await Settle("touche-5");
        BattleScene? battle = tree.CurrentScene as BattleScene;
        Check(battle is not null, $"touche 5 (AZERTY) : scène de bataille chargée ({tree.CurrentScene?.Name ?? "aucune scène"})");
        if (battle is null)
        {
            return failures;
        }

        BattleProgress expectedBegin = BattleRules.Begin(BattleRules.Create(BattleScenarios.For(BattleScenarios.Main)).State!);
        void CheckMainStart(string when)
        {
            BattleState state = battle.State;
            Check(battle.Scenario == BattleScenarios.Main && state.Turn == 1 && state.ActiveSide == Side.Player
                && state.Status == BattleStatus.AwaitingPlayer
                && battle.HudText.Contains("Tour : 1\nPhase : Joueur\nStatut : en attente des ordres du Joueur\n", StringComparison.Ordinal)
                && battle.Journal.SequenceEqual(Messages(expectedBegin)),
                $"bataille principale {when} : tour 1, phase Joueur, en attente du Joueur, journal de l'entrée en phase ({battle.Journal.Count} lignes)");
        }

        CheckMainStart("au chargement");
        SideView view = battle.State.ViewOf(Side.Player);
        Check(battle.DrawnUnits.Count == view.Units.Count && view.Units.Count == 12
            && battle.DrawnUnits.Select(unit => unit.Id).Order().SequenceEqual(view.Units.Select(unit => unit.Id)),
            $"unités dessinées = unités de la vue du Joueur rendue par le moteur ({battle.DrawnUnits.Count} et {view.Units.Count}, 12 attendues)");
        Check(BattleScenarios.For(BattleScenarios.Main).Units.Any(unit => unit.Id == BattleScenarios.HiddenUnit)
            && view.Units.All(unit => unit.Id != BattleScenarios.HiddenUnit)
            && battle.DrawnUnits.All(unit => unit.Id != BattleScenarios.HiddenUnit),
            "H2, cachée, figure dans les données mais ni dans la vue du Joueur ni dans le dessin");
        Check(battle.Journal.Count == 5 && battle.JournalText.Contains("Tour 1 — P1 récupère : TU 30 → 60, énergie 50 → 70.", StringComparison.Ordinal),
            "journal : entrée en phase Joueur et récupérations de P1 à P4 (P1 : 30 → 60 TU, 50 → 70 d'énergie)");

        // Clic sur P1 : sélection acceptée par le moteur, sans changement d'état.
        BattleState beforeClicks = battle.State;
        Click(root, Aim(battle, new GridPosition(1, 4)));
        await Settle("clic-p1");
        Check(battle.Selected == P1 && ReferenceEquals(battle.State, beforeClicks)
            && battle.LastResult == BattleRules.CheckSelection(beforeClicks, P1).Message
            && battle.HudText.Contains("Unité sélectionnée : P1\n", StringComparison.Ordinal)
            && battle.HudText.Contains("TU : 60 / 60\n  énergie : 70 / 100\n", StringComparison.Ordinal),
            $"clic sur P1 : sélectionnée, état inchangé, 60 / 60 TU et 70 / 100 d'énergie affichées ({battle.LastResult})");

        // Clic sur H1, déclarée connue : refus typé, sélection et état inchangés.
        SelectionResult expectedH1 = BattleRules.CheckSelection(beforeClicks, H1);
        Click(root, Aim(battle, new GridPosition(5, 1)));
        await Settle("clic-h1");
        Check(expectedH1.Refusal == BattleCommandRefusal.NotOwnUnit && battle.Selected == P1
            && ReferenceEquals(battle.State, beforeClicks) && battle.LastResult == expectedH1.Message,
            $"clic sur H1 : refus du moteur, sélection et état inchangés ({battle.LastResult})");

        // Case de H2, cachée : même réponse qu'une case vide ; le moteur traite H2 comme une unité inexistante.
        Click(root, Aim(battle, HiddenCell));
        await Settle("clic-h2");
        Check(battle.LastResult == $"Aucune unité connue en {HiddenCell} : aucune sélection." && battle.Selected == P1
            && BattleRules.CheckSelection(beforeClicks, BattleScenarios.HiddenUnit).Refusal == BattleCommandRefusal.UnknownUnit
            && BattleRules.CheckSelection(beforeClicks, new UnitId("X9")).Refusal == BattleCommandRefusal.UnknownUnit,
            $"clic sur la case de H2 : réponse d'une case vide, H2 inconnue comme une unité inexistante ({battle.LastResult})");

        // Touche T : phases Hostile et Neutre, puis tour 2 ; le journal reçoit les seuls événements visibles du Joueur.
        BattleProgress expectedEnd = BattleRules.EndPlayerPhase(beforeClicks);
        int journalBefore = battle.Journal.Count;
        PressKey(root, Key.T, Key.T);
        await Settle("touche-t");
        Check(battle.State.Turn == 2 && battle.State.ActiveSide == Side.Player && battle.State.Status == BattleStatus.AwaitingPlayer
            && battle.LastResult == expectedEnd.Message && battle.HudText.Contains("Tour : 2\nPhase : Joueur\n", StringComparison.Ordinal),
            $"touche T : tour 2, phase Joueur ({battle.LastResult})");
        Check(battle.Journal.Skip(journalBefore).SequenceEqual(Messages(expectedEnd)) && battle.Journal.Count - journalBefore == 11,
            $"touche T : journal complété des {battle.Journal.Count - journalBefore} événements visibles du Joueur rendus par le moteur");
        Check(expectedEnd.EventsVisibleTo(Side.Player).All(phaseEvent => phaseEvent.Side == Side.Player
                || (phaseEvent.Kind is PhaseEventKind.PhaseEntered or PhaseEventKind.PhaseEnded && phaseEvent.Unit is null))
            && !battle.Journal.Any(line => new[] { "H1", "H2", "H3", "H4", "H5", "N1", "N2", "N3" }.Any(id => line.Contains(id, StringComparison.Ordinal))),
            "phases Hostile et Neutre : début et fin seulement, sans détail par unité ni motif");
        Check(battle.Selected == P1 && battle.HudText.Contains("TU : 60 / 60\n  énergie : 90 / 100\n", StringComparison.Ordinal),
            "P1 reste sélectionnée au tour 2 : 60 / 60 TU et 90 / 100 d'énergie affichées");

        // Touche R : la bataille principale revient à son début.
        PressKey(root, Key.R, Key.R);
        await Settle("touche-r-principale");
        CheckMainStart("après la touche R");
        Check(battle.Selected is null && battle.HudText.Contains("Unité sélectionnée : aucune\n", StringComparison.Ordinal),
            "touche R : sélection effacée");

        // Variantes : suspension à la clôture du premier cycle, avec le seul message de suspension (1Q-A10.3).
        void CheckSuspensionLabels(string when)
        {
            string shown = battle.HudText + "\n" + battle.JournalText;
            string[] lines = shown.Split('\n').Where(line => line.Contains("suspen", StringComparison.OrdinalIgnoreCase)).ToArray();
            Check(lines.Length > 0 && lines.All(line => line.Contains(BattleRules.SuspendedMessage, StringComparison.Ordinal))
                && !InternalReasonLabels.Any(label => shown.Contains(label, StringComparison.OrdinalIgnoreCase)),
                $"panneau et journal {when} : seul libellé de suspension « {BattleRules.SuspendedMessage} » ({lines.Length} lignes), aucun motif interne");
        }

        // Variante 6, par la touche 6 telle qu'un clavier AZERTY la donne : libellé « - », position de la touche 6.
        BattleProgress expectedSix = BattleRules.Begin(BattleRules.Create(BattleScenarios.For(BattleScenarios.PlayerUnitsUnfit)).State!);
        PressKey(root, Key.Minus, Key.Key6);
        await Settle("touche-6");
        CheckSuspended(BattleScenarios.PlayerUnitsUnfit, expectedSix, "variante 6 (touche 6, AZERTY)");
        Check(!HasFitUnit(battle.State, Side.Player) && (HasFitUnit(battle.State, Side.Hostile) || HasFitUnit(battle.State, Side.Neutral)),
            "variante 6 : conditions du motif interne B-3 dans les vues des camps (Joueur sans unité apte, Hostile ou Neutre avec au moins une)");
        CheckSuspensionLabels("de la variante 6");
        IReadOnlyList<string> journalSix = battle.Journal.ToList();
        string statusSix = StatusLine(battle.HudText);

        BattleState suspended = battle.State;
        PressKey(root, Key.T, Key.T);
        await Settle("variante-6-touche-t");
        Check(ReferenceEquals(battle.State, suspended) && battle.LastResult == BattleRules.RefusalMessage(BattleCommandRefusal.Suspended)
            && battle.Journal.SequenceEqual(journalSix),
            $"variante 6 : touche T refusée par le moteur, état et journal inchangés ({battle.LastResult})");
        CheckSuspensionLabels("après la touche T refusée");

        // Variante 7, par la touche 7 telle qu'un clavier AZERTY la donne : libellé « è », position de la touche 7.
        BattleProgress expectedSeven = BattleRules.Begin(BattleRules.Create(BattleScenarios.For(BattleScenarios.AllUnitsUnfit)).State!);
        PressKey(root, (Key)'è', Key.Key7);
        await Settle("touche-7");
        CheckSuspended(BattleScenarios.AllUnitsUnfit, expectedSeven, "variante 7 (touche 7, AZERTY)");
        Check(new[] { Side.Player, Side.Hostile, Side.Neutral }.All(side => !HasFitUnit(battle.State, side)),
            "variante 7 : conditions du motif interne A-10.3 dans les vues des camps (aucune unité apte dans aucun camp)");
        CheckSuspensionLabels("de la variante 7");
        Check(battle.Journal.SequenceEqual(journalSix) && StatusLine(battle.HudText) == statusSix,
            $"variantes 6 et 7 : même statut affiché et mêmes événements visibles du Joueur ({statusSix})");

        PressKey(root, Key.R, Key.R);
        await Settle("variante-7-touche-r");
        CheckSuspended(BattleScenarios.AllUnitsUnfit, expectedSeven, "variante 7 après la touche R");
        Check(battle.LastResult.StartsWith("Variante 7 réinitialisée (touche R).", StringComparison.Ordinal),
            $"touche R : variante 7 réinitialisée ({battle.LastResult})");

        // Touche 5, donnée par son seul libellé : retour à la bataille principale.
        PressKey(root, Key.Key5, Key.None);
        await Settle("touche-5-principale");
        CheckMainStart("après la touche 5");
        Check(battle.Selected is null, "touche 5 : aucune sélection");

        // Touche Échap : retour au prototype, au scénario 1 dans son état initial.
        PressKey(root, Key.Escape, Key.Escape);
        await Settle("touche-echap");
        PrototypeScene? back = tree.CurrentScene as PrototypeScene;
        bool initial = back is not null && back.Scenario == 1 && back.Turns is null && back.LastResult == "Scénario initialisé."
            && back.State.Position == new GridPosition(1, 4) && back.State.Orientation == Direction.N && back.State.Tu == 20 && back.State.Energy == 10
            && back.Reachability.Zone.ToHashSet().SetEquals(back.Model.ComputeReachability(back.State).Zone);
        Check(initial, $"touche Échap : retour au prototype, scénario 1 dans son état initial ({tree.CurrentScene?.Name ?? "aucune scène"})");

        // La scène du prototype, rechargée, ne relance pas le contrôle fumée : rien ne bouge pendant plusieurs images.
        UnitState? reloaded = back?.State;
        for (int frame = 0; frame < 4; frame++)
        {
            await Settle($"prototype-recharge-{frame}");
        }

        Check(back is not null && back.State == reloaded && back.LastResult == "Scénario initialisé.",
            "prototype rechargé : aucune seconde exécution du contrôle fumée (état inchangé après 8 images)");

        // Lot 1R (MEC-0006, tranche I2) : bataille de marche, après tous les contrôles de la tranche I1.
        await WalkAsync(tree, Check, Settle);

        // Addendum correctif nº 2 du lot 1R : présentation, commandes de vue, bandeau, débogage, fenêtre.
        await PresentationAsync(tree, Check, Settle);

        // Lot 1S (MEC-0006, tranche I3) : bataille à unités cachées, après tous les contrôles antérieurs.
        await HiddenAsync(tree, Check, Settle);

        // Lot 1S, correctif ergonomique : curseur tactique et stabilité du ciblage, après tous les contrôles antérieurs.
        await CursorAsync(tree, Check, Settle);

        // Lot 1S, accessibilité des cases masquées : modes de ciblage normal et terrain, après tous les contrôles antérieurs.
        await TerrainAsync(tree, Check, Settle);

        // Lot 1T (MEC-0007) : observation tactique, touche 0, après tous les contrôles antérieurs, inchangés.
        await ObservationAsync(tree, Check, Settle);

        // Lot 1T, correction de l'emprise couchée : concordance avec les valeurs du propriétaire, après tous les contrôles antérieurs.
        await LyingAsync(tree, Check, Settle, lying);

        // LOT-1T v1.1, phase 1 : corps à leur volume, trois états couchés, bandeau d'événements hors du plateau, après tous
        // les contrôles antérieurs, inchangés et dans le même ordre.
        await BodiesAndEventsAsync(tree, Check, Settle);

        // LOT-1T v1.1, phase 2 : œil et tête du couché, mode « orienter vers une case », après tous les contrôles
        // antérieurs, inchangés et dans le même ordre.
        await OrientAndEyeAsync(tree, Check, Settle, lying);

        // Mandat du LOT-1T, dernières observations : gabarit couché de 1 800 mm (débord sur les cases voisines), puis un
        // événement par ligne ; après tous les contrôles antérieurs, inchangés et dans le même ordre.
        await LyingOverhangAsync(tree, Check, Settle, lying);

        // Relevé des couchés vérifié pour la dernière fois à la fin de LyingOverhangAsync : marqué ici, pour que la fin
        // du contrôle vérifie les relevés pris depuis (consolidation de l'ancrage du couché).
        lying.Mark();
        await LinesAsync(tree, Check, Settle);

        // Ancrage du couché (décision du propriétaire du 12 décembre 2026) : touches 0 et 5 à 9 créées et chargées sans
        // erreur, unités couchées ancrées par la tête ; après tous les contrôles antérieurs, inchangés et dans le même ordre.
        await AnchorAsync(tree, Check, Settle);

        // Consolidation de l'ancrage du couché (demande du propriétaire) : se coucher face à un obstacle, l'arrière
        // libre, et tête au même point du sol à chaque posture ; après tous les contrôles antérieurs, inchangés et dans
        // le même ordre.
        await LyingAtCrateAsync(tree, Check, Settle);

        // Relevé des couchés pris depuis sa dernière vérification, vérifié à la toute fin, avant le bilan.
        CheckLyingSinceMark(lying, Check);

        // LOT-1W (MEC-0008) : scénario de combat, touche A, après tous les contrôles antérieurs, inchangés et dans le même ordre ;
        // placé après le dernier relevé des couchés, qu'il ne modifie donc pas.
        await CombatAsync(tree, Check, Settle);

        // LOT-1W-T1b (MEC-0008, M8-C15, M8-C16 et M8-C23) : commandes pendant une relecture, contour de la mémoire et terme de
        // profil de l'aperçu, après tous les contrôles antérieurs.
        await ReplayCommandsAsync(tree, Check, Settle);

        // LOT-1W-T4a (MEC-0008, M8-C18 à M8-C22) : restitution des ripostes, après tous les contrôles antérieurs.
        await RipostesAsync(tree, Check, Settle);
        return failures;

        void CheckSuspended(int key, BattleProgress expected, string when)
        {
            BattleState state = battle.State;
            Check(battle.Scenario == key && state.Turn == 1 && state.Status == BattleStatus.Suspended
                && battle.HudText.Contains($"Tour : 1\nPhase : aucune\nStatut : {BattleRules.SuspendedMessage}\n", StringComparison.Ordinal)
                && battle.Journal.SequenceEqual(Messages(expected)) && battle.Journal[^1] == BattleRules.SuspendedMessage
                && battle.Journal.Contains("Tour 1 — phase Joueur passée automatiquement : aucune unité apte."),
                $"{when} : trois phases passées, suspension au tour 1, message « {BattleRules.SuspendedMessage} » ({battle.Journal.Count} lignes de journal)");
        }
    }

    /// <summary>
    /// Contrôles de la bataille de marche (lot 1R, tranche I2), ouverte par la touche 8 depuis la scène de bataille :
    /// zone affichée égale à celle du moteur ; marche en un clic à travers un corps, autour des cases infranchissables
    /// et d'une unité consciente, en diagonale près d'une unité orientée en diagonale ; trace du chemin exécuté ;
    /// ressources débitées par le moteur ; refus visibles (hors de la zone, posture non debout) ; clic au relâchement ;
    /// survol ; clic droit ; épuisement des TU, fin de phase, récupération et nouvelle marche ; marche au contact exact
    /// d'une autre unité, admise sans refus, et zones restantes des deux unités ; touches R et Échap.
    /// Chaque attendu vient du moteur, appelé sur l'état d'avant l'action, ou des valeurs des mandats.
    /// </summary>
    private static async Task WalkAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var p1 = new UnitId("P1");
        var p2 = new UnitId("P2");
        var p3 = new UnitId("P3");
        var p4 = new UnitId("P4");
        var p5 = new UnitId("P5");
        var p6 = new UnitId("P6");

        // Données : la bataille de marche est créée par le moteur ; les scénarios de la tranche I1 restent sans marche.
        BattleScenario walkScenario = BattleScenarios.For(BattleScenarios.Walk);
        BattleCreation walkCreation = BattleRules.Create(walkScenario);
        check(walkCreation.Succeeded && walkScenario.MovementRules == MovementRules.Initial
            && walkScenario.Units.Where(unit => unit.Side != Side.Player).All(unit => walkScenario.DeclaredKnowledge.Contains(new DeclaredKnowledge(Side.Player, unit.Id))),
            $"bataille de marche créée sans erreur par le moteur ({walkScenario.Units.Count} unités, barème initial de MEC-0003, toutes les unités non-Joueur déclarées)"
            + string.Concat(walkCreation.Errors.Select(error => " ; " + error.Message)));
        check(new[] { BattleScenarios.Main, BattleScenarios.PlayerUnitsUnfit, BattleScenarios.AllUnitsUnfit }
                .All(key => BattleScenarios.For(key).MovementRules is null)
            && BattleRules.OrderWalk(BattleRules.Begin(BattleRules.Create(BattleScenarios.For(BattleScenarios.Main)).State!).State, p1, new GridPosition(1, 3)).Refusal
                == BattleCommandRefusal.NoMovementRules,
            "scénarios 5, 6 et 7 sans barème : tout ordre de marche y est refusé par le moteur, motif technique de l'absence de barème");

        // Touche 5 depuis le prototype, puis touche 8 telle qu'un clavier AZERTY la donne : libellé « _ », position de la touche 8.
        PressKey(root, Key.Key5, Key.Key5);
        await settle("i2-touche-5");
        PressKey(root, Key.Underscore, Key.Key8);
        await settle("i2-touche-8");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"touche 5 puis 8 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleProgress expectedBegin = BattleRules.Begin(walkCreation.State!);
        SideView view = scene.State.ViewOf(Side.Player);
        check(scene.Scenario == BattleScenarios.Walk && scene.State.Turn == 1 && scene.State.Status == BattleStatus.AwaitingPlayer
            && scene.HudText.Contains("Scénario : bataille de marche (touche 8)\nTour : 1\nPhase : Joueur\n", StringComparison.Ordinal)
            && scene.Journal.SequenceEqual(Messages(expectedBegin)),
            $"touche 8 (AZERTY) : bataille de marche, tour 1, phase Joueur, journal de l'entrée en phase ({scene.Journal.Count} lignes)");
        check(view.Units.Count == walkScenario.Units.Count && scene.DrawnUnits.Count == view.Units.Count && scene.Selected is null && scene.Zone is null,
            $"bataille de marche : les {view.Units.Count} unités sont connues du Joueur et dessinées ; aucune sélection, aucune zone");

        // Clic sur P2 : sélection ; la zone affichée est celle du moteur.
        BattleState state = scene.State;
        ReachableZone expectedZone = BattleRules.ComputeReachableZone(state, p2);
        Click(root, Aim(scene, new GridPosition(0, 3)));
        await settle("i2-clic-p2");
        ReachableZone? zone = scene.Zone;
        check(scene.Selected == p2 && ReferenceEquals(scene.State, state) && zone is { Accepted: true }
            && zone.Cells.SequenceEqual(expectedZone.Cells) && scene.HudText.Contains($"  {expectedZone.Message}\n", StringComparison.Ordinal)
            && scene.HudText.Contains("  case : (0,3), face : N\n", StringComparison.Ordinal),
            $"clic sur P2 : sélection, case et face affichées, zone du moteur dessinée ({expectedZone.Message})");
        check(zone is not null && zone.Contains(new GridPosition(1, 3)) && !zone.Contains(new GridPosition(1, 1)) && !zone.Contains(new GridPosition(0, 1))
            && !zone.Contains(new GridPosition(3, 3)) && !zone.Contains(new GridPosition(0, 3)),
            "zone de P2 : la case du corps H3 (1,3) en fait partie ; celles de N1, de P1, d'une case infranchissable et de P2 non");

        // Clic sur (2,3) : marche en un clic, à travers le corps H3.
        await Walk(scene, p2, new GridPosition(2, 3), "i2-marche-corps", "à travers le corps H3");
        check(scene.Trace.SequenceEqual([new GridPosition(0, 3), new GridPosition(1, 3), new GridPosition(2, 3)])
            && scene.HudText.Contains("TU : 52 / 60\n  énergie : 96 / 100\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : E → E\n", StringComparison.Ordinal),
            "P2 en (2,3) par (1,3), case du corps : deux pas orthogonaux, 8 TU et 4 d'énergie débités (52 / 60 TU, 96 / 100 d'énergie)");

        // Clic sur (4,3) : contournement des cases infranchissables (3,3) et (3,4).
        await Walk(scene, p2, new GridPosition(4, 3), "i2-marche-obstacle", "autour des cases infranchissables");
        check(scene.Trace.Count > 3 && !scene.Trace.Contains(new GridPosition(3, 3)) && !scene.Trace.Contains(new GridPosition(3, 4)),
            $"P2 contourne les cases infranchissables ({string.Join(" ", scene.Trace)})");

        // Clic droit : désélection, sans défaire le déplacement.
        state = scene.State;
        RightClick(root, Aim(scene, new GridPosition(6, 0)));
        await settle("i2-clic-droit");
        check(scene.Selected is null && scene.Zone is null && scene.Trace.Count == 0 && ReferenceEquals(scene.State, state)
            && scene.LastResult == "Aucune unité sélectionnée (clic droit)." && scene.HudText.Contains("Unité sélectionnée : aucune\n", StringComparison.Ordinal),
            "clic droit : désélection et trace effacée ; le déplacement de P2 n'est pas défait");

        // P1 contourne N1, puis passe en diagonale près de H2, orientée NE : passage retenu par le moteur. Depuis la
        // décision M2, (4,2), que H1 couvre dans l'orientation initiale, se vise dans la vue tournée (Walk).
        Click(root, Aim(scene, new GridPosition(0, 1)));
        await settle("i2-clic-p1");
        check(scene.Selected == p1 && scene.Zone is { Accepted: true }, $"clic sur P1 : sélection et zone ({scene.Zone?.Message})");
        await Walk(scene, p1, new GridPosition(3, 1), "i2-marche-n1", "autour de N1");
        check(!scene.Trace.Contains(new GridPosition(1, 1)), $"P1 contourne N1, en (1,1) ({string.Join(" ", scene.Trace)})");
        await Walk(scene, p1, new GridPosition(4, 2), "i2-marche-diagonale", "en diagonale près de H2");
        StepOutcome[] diagonal = scene.LastWalk!.Order!.Execution!.Steps.ToArray();
        var alone = new MovementModel(walkScenario.Map, MovementRules.Initial, new UnitBody(600m, 600m, 1800m));
        StepOutcome withoutUnits = alone.EvaluateStep(alone.CreateState(new GridPosition(3, 1), Direction.SE, 60, 100), Direction.SE);
        check(diagonal is [{ Direction: Direction.SE, Passage: Direction.S, Accepted: true }] && withoutUnits.Passage == Direction.E
            && scene.Trace.SequenceEqual([new GridPosition(3, 1), new GridPosition(3, 2), new GridPosition(4, 2)])
            && scene.HudText.Contains("Chemin exécuté : SE par S\n", StringComparison.Ordinal),
            "P1 : pas SE de (3,1) à (4,2) par le passage S retenu par le moteur, tracé par (3,2) ; sans les unités, MEC-0003 prendrait le passage E");

        // Refus visible : destination hors de la zone (voisine ouest de H1, que son volume touche).
        state = scene.State;
        var besideH1 = new GridPosition(5, 4);
        WalkResult expectedOutside = BattleRules.OrderWalk(state, p1, besideH1);
        Click(root, Aim(scene, besideH1));
        await settle("i2-hors-zone");
        check(expectedOutside.Refusal == BattleCommandRefusal.DestinationOutsideZone && !scene.Zone!.Contains(besideH1)
            && !scene.Zone.Contains(new GridPosition(7, 4)) && ReferenceEquals(scene.State, state)
            && scene.LastResult == expectedOutside.Message && scene.Trace.Count == 0,
            $"clic hors de la zone, en (5,4) près de H1 : refus du moteur affiché, état inchangé ({scene.LastResult})");

        // Clic au relâchement : enfoncement et relâchement sur deux cases différentes, aucun effet.
        string before = scene.LastResult;
        Press(root, Aim(scene, new GridPosition(2, 0)), true);
        Press(root, Aim(scene, new GridPosition(3, 0)), false);
        await settle("i2-glisser");
        check(ReferenceEquals(scene.State, state) && scene.Selected == p1 && scene.LastResult == before,
            "clic gauche enfoncé en (2,0) et relâché en (3,0) : aucun effet");

        // Survol : contour sur la case survolée, sans effet.
        Move(root, Aim(scene, new GridPosition(2, 0)));
        await settle("i2-survol");
        check(scene.Hovered == new GridPosition(2, 0) && ReferenceEquals(scene.State, state) && scene.LastResult == before,
            "survol de (2,0) : case survolée repérée, rien d'autre ne change");

        // P3, agenouillée : sélectionnable, mais tout ordre de marche est refusé, sans redressement.
        Click(root, Aim(scene, new GridPosition(0, 5)));
        await settle("i2-clic-p3");
        WalkResult expectedKneeling = BattleRules.OrderWalk(state, p3, new GridPosition(1, 4));
        check(scene.Selected == p3 && scene.Zone is { Refusal: BattleCommandRefusal.NotStanding }
            && scene.HudText.Contains($"  {BattleRules.ComputeReachableZone(state, p3).Message}\n", StringComparison.Ordinal),
            $"clic sur P3, agenouillée : sélection, zone refusée ({scene.Zone?.Message})");
        Click(root, Aim(scene, new GridPosition(1, 4)));
        await settle("i2-p3-refus");
        check(expectedKneeling.Refusal == BattleCommandRefusal.NotStanding && ReferenceEquals(scene.State, state)
            && scene.LastResult == expectedKneeling.Message
            && scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p3).Posture == Posture.Kneeling,
            $"P3 : ordre de marche refusé, posture non debout, état inchangé ({scene.LastResult})");

        // P4 : 24 TU par tour. Marches successives vers la case la plus coûteuse de la zone, jusqu'à l'épuisement.
        Click(root, Aim(scene, new GridPosition(1, 5)));
        await settle("i2-clic-p4");
        int walks = 0;
        while (scene.Zone is { Accepted: true, Cells.Count: > 0 } current && walks < 8)
        {
            GridPosition farthest = current.Cells.OrderByDescending(cell => current.PathTo(cell)!.Tu).First();
            await Walk(scene, p4, farthest, $"i2-p4-marche-{walks}", "pour épuiser ses TU");
            walks++;
        }

        UnitResources exhausted = scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p4).Resources!;
        check(walks > 0 && scene.Zone is { Accepted: true, Cells.Count: 0 } && exhausted.Tu < MovementRules.Initial.BaseTu
            && scene.HudText.Contains($"  TU : {exhausted.Tu} / 24\n", StringComparison.Ordinal),
            $"P4 : TU épuisées ({exhausted.Tu} / 24) après {walks} ordre(s) de marche, zone vide");

        // Touche T : phases Hostile et Neutre, tour 2 ; P4 récupère et peut remarcher.
        state = scene.State;
        BattleProgress expectedEnd = BattleRules.EndPlayerPhase(state);
        PressKey(root, Key.T, Key.T);
        await settle("i2-touche-t");
        UnitResources recovered = scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p4).Resources!;
        check(scene.State.Turn == 2 && scene.Selected == p4 && recovered == expectedEnd.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p4).Resources
            && recovered.Tu == 24 && scene.Zone is { Accepted: true, Cells.Count: > 0 },
            $"touche T : tour 2, P4 récupère ({exhausted.Tu} → {recovered.Tu} TU) et retrouve une zone ({scene.Zone?.Message})");
        GridPosition again = scene.Zone!.Cells[0];
        await Walk(scene, p4, again, "i2-p4-tour-2", "au tour 2");

        // Contact (étape 8 du livrable 4 du LOT-1P) : un pas N fait glisser P6 le long de P5, jusqu'au contact exact.
        state = scene.State;
        ReachableZone expectedSix = BattleRules.ComputeReachableZone(state, p6);
        Click(root, Aim(scene, new GridPosition(7, 3)));
        await settle("i2-clic-p6");
        check(scene.Selected == p6 && ReferenceEquals(scene.State, state) && scene.Zone is { Accepted: true } sixZone
            && sixZone.Cells.SequenceEqual(expectedSix.Cells) && scene.HudText.Contains("  case : (7,3), face : N\n", StringComparison.Ordinal),
            $"clic sur P6 : sélection, case et face affichées, zone du moteur dessinée ({expectedSix.Message})");
        await Walk(scene, p6, new GridPosition(7, 2), "i2-contact", "au contact de P5");

        // Contact vérifié sur les emprises publiques de la vue : même face N et même ligne, centres distants de la somme
        // des demi-largeurs.
        SideView after = scene.State.ViewOf(Side.Player);
        KnownUnit five = after.Units.Single(unit => unit.Id == p5);
        KnownUnit six = after.Units.Single(unit => unit.Id == p6);
        int centres = Math.Abs(six.Position.Column - five.Position.Column) * after.Map.CellWidthMm;
        check(scene.LastWalk is { Refusal: BattleCommandRefusal.None, Order.Execution: { Completed: true } contactPath }
            && contactPath.Steps is [{ Direction: Direction.N, Rotation: RotationSense.None, Accepted: true }]
            && scene.Trace.SequenceEqual([new GridPosition(7, 3), new GridPosition(7, 2)])
            && scene.HudText.Contains("Chemin exécuté : N\n", StringComparison.Ordinal)
            && six.Orientation == Direction.N && five.Orientation == Direction.N && six.Position.Row == five.Position.Row
            && six.DepthMm == five.DepthMm && 2 * centres == five.WidthMm + six.WidthMm,
            $"P6 : ordre admis sans refus, un pas N sans rotation ; P6 en {six.Position} et P5 en {five.Position}, face N toutes deux : "
            + $"côte à côte, alignées, au contact exact (centres à {centres} mm, demi-largeurs {five.WidthMm / 2} + {six.WidthMm / 2} mm)");

        // Après le contact : P6 ne fait plus que des pas N ; P5 garde une zone, dont chaque chemin commence par un pas N.
        state = scene.State;
        ReachableZone sixAfter = BattleRules.ComputeReachableZone(state, p6);
        check(scene.Zone is { Accepted: true } shownSix && shownSix.Cells.SequenceEqual(sixAfter.Cells) && sixAfter.Cells.Count > 0
            && sixAfter.Cells.All(cell => sixAfter.PathTo(cell)!.Steps.All(step => step == Direction.N)),
            $"après le contact : zone de P6 redessinée, celle du moteur, non vide, faite de seuls pas N ({sixAfter.Message})");
        ReachableZone fiveAfter = BattleRules.ComputeReachableZone(state, p5);
        Click(root, Aim(scene, five.Position));
        await settle("i2-clic-p5");
        check(scene.Selected == p5 && ReferenceEquals(scene.State, state) && scene.Zone is { Accepted: true } shownFive
            && shownFive.Cells.SequenceEqual(fiveAfter.Cells) && fiveAfter.Cells.Count > 0
            && fiveAfter.Cells.All(cell => fiveAfter.PathTo(cell)!.Steps[0] == Direction.N),
            $"clic sur P5 après le contact : sélection, zone du moteur dessinée, non vide, chaque chemin commençant par un pas N ({fiveAfter.Message})");

        // Touche R : la bataille de marche revient à son début.
        PressKey(root, Key.R, Key.R);
        await settle("i2-touche-r");
        check(scene.Scenario == BattleScenarios.Walk && scene.State.Turn == 1 && scene.Selected is null && scene.Trace.Count == 0
            && scene.LastResult.StartsWith("Bataille de marche réinitialisée (touche R).", StringComparison.Ordinal)
            && scene.State.ViewOf(Side.Player).Units.SequenceEqual(expectedBegin.State.ViewOf(Side.Player).Units),
            $"touche R : bataille de marche réinitialisée ({scene.LastResult})");

        // Touche Échap : retour au prototype, scénario 1.
        PressKey(root, Key.Escape, Key.Escape);
        await settle("i2-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 } prototype && prototype.LastResult == "Scénario initialisé.",
            $"touche Échap depuis la bataille de marche : retour au prototype, scénario 1 ({tree.CurrentScene?.Name ?? "aucune scène"})");

        // Ordre par un clic sur une case de la zone ; l'attendu est le résultat du moteur sur l'état d'avant le clic. Une
        // case que des silhouettes couvrent entièrement dans la vue courante (décision M2 : (4,2), derrière H1) se vise
        // comme le ferait le joueur : la vue tourne d'un quart de tour (Q) jusqu'à ce qu'un point la vise ; après le
        // clic, elle revient à son orientation d'avant (E), pour ne pas changer la suite.
        async Task Walk(BattleScene battle, UnitId walker, GridPosition destination, string capture, string what)
        {
            BattleState input = battle.State;
            WalkResult expected = BattleRules.OrderWalk(input, walker, destination);
            bool inZone = battle.Zone is { } shown && shown.Contains(destination);
            int journal = battle.Journal.Count;
            int rotation = battle.Projection.Rotation;
            int turns = 0;
            while (TryAim(battle, destination) is null && turns < ViewProjection.Orientations - 1)
            {
                PressKey(root, Key.Q, Key.Q);
                turns++;
                await settle($"{capture}-vue-q{turns}");
            }

            Vector2 point = Aim(battle, destination);
            Click(root, point);
            await settle(capture);
            if (turns > 0)
            {
                for (int turn = 0; turn < turns; turn++)
                {
                    PressKey(root, Key.E, Key.E);
                }

                await settle($"{capture}-vue-retour");
                if (battle.Projection.Rotation != rotation)
                {
                    throw new InvalidOperationException($"Orientation {battle.Projection.Rotation} après la marche vers {destination}, {rotation} attendue.");
                }
            }

            KnownUnit moved = battle.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == walker);
            UnitState final = expected.Order?.FinalState ?? throw new InvalidOperationException($"Ordre refusé par le moteur : {expected.Message}");
            check(inZone && expected.Accepted && expected.Order.Execution!.Completed && battle.LastResult == expected.Message
                && moved.Position == destination && moved.Position == final.Position && moved.Orientation == final.Orientation
                && moved.Resources!.Tu == final.Tu && moved.Resources.Energy == final.Energy
                && battle.Journal.Count == journal + 1 && battle.Journal[^1] == expected.Message
                && battle.Trace.Count > 1 && battle.Trace[0] == input.ViewOf(Side.Player).Units.Single(unit => unit.Id == walker).Position
                && battle.Trace[^1] == destination,
                $"{walker} {what} : clic sur {destination}, dans la zone, résultat du moteur appliqué, tracé et journalisé ({battle.LastResult})");
        }
    }

    /// <summary>
    /// Contrôles de la présentation (addendum correctif nº 2 du lot 1R), depuis le prototype : fenêtre et projet ;
    /// bataille de marche ; panneau de débogage masqué puis basculé par le seul bouton DEBUG (F3 sans effet), et
    /// toujours tenu à jour ; indicateur de tour ; bandeau (invite, identité, ressources, unité entamée) ; bouton de fin
    /// de tour équivalent à T ; rotations Q et E, zoom, pincement, panoramiques, recadrage, avec sélection et marche au
    /// point projeté ; glissé hors de la carte sans effet ; boutons de vue et leurs légendes ; touche F11 ; clic sur le
    /// bandeau sans effet sur le plateau ; survol effacé sur l'interface ; atténuation des volumes gênants ; décision M2
    /// (règle à trois niveaux : soldat du Joueur, puis toute autre unité, corps compris, puis le sol ; case cachée visée
    /// en tournant la vue) ; suspension ; retour au prototype.
    /// </summary>
    private static async Task PresentationAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var p1 = new UnitId("P1");
        var p2 = new UnitId("P2");

        // Fenêtre : taille de base 1280 × 900, étirement des éléments du canevas ; aucune adaptation en contrôle fumée.
        check((int)ProjectSettings.GetSetting("display/window/size/viewport_width") == 1280
            && (int)ProjectSettings.GetSetting("display/window/size/viewport_height") == 900
            && (string)ProjectSettings.GetSetting("display/window/stretch/mode") == "canvas_items"
            && (string)ProjectSettings.GetSetting("display/window/stretch/aspect") == "expand",
            "project.godot : fenêtre de base 1280 × 900, étirement canvas_items, aspect expand");
        check(tree.Root.ContentScaleSize == WindowSetup.BaseSize && root.GetVisibleRect().Size == new Vector2(1280f, 900f)
            && !WindowSetup.Applied,
            $"fenêtre de contrôle : toile de {root.GetVisibleRect().Size}, base {tree.Root.ContentScaleSize}, adaptation à l'écran non appliquée en contrôle fumée");
        (Vector2I one, Vector2I onePosition, Vector2I oneMinimum) = WindowSetup.Compute(WindowSetup.BaseSize, 1f, new Rect2I(0, 0, 1920, 1080));
        (Vector2I small, _, _) = WindowSetup.Compute(WindowSetup.BaseSize, 1f, new Rect2I(0, 0, 1280, 900));
        var retinaScreen = new Rect2I(0, 66, 3024, 1898);
        (Vector2I retina, Vector2I retinaPosition, Vector2I retinaMinimum) = WindowSetup.Compute(WindowSetup.BaseSize, 2f, retinaScreen);
        check(one == new Vector2I(1280, 900) && onePosition == new Vector2I(320, 90) && oneMinimum == new Vector2I(768, 540)
            && small == new Vector2I(1152, 810)
            && retina.X <= 0.9f * retinaScreen.Size.X && retina.Y <= 0.9f * retinaScreen.Size.Y && retina.X > 2 * 1152
            && Mathf.Abs((retina.X * 900f) - (retina.Y * 1280f)) <= 1280f
            && retinaPosition == retinaScreen.Position + ((retinaScreen.Size - retina) / 2) && retinaMinimum <= retina,
            $"adaptation de la fenêtre : 1280 × 900 sur un écran 1920 × 1080 d'échelle 1, 1152 × 810 sur 1280 × 900, {retina} centrée sur un écran Retina d'échelle 2");

        // Bataille de marche, ouverte depuis le prototype.
        PressKey(root, Key.Key5, Key.Key5);
        await settle("presentation-touche-5");
        PressKey(root, Key.Key8, Key.Key8);
        await settle("presentation-touche-8");
        if (tree.CurrentScene is not BattleScene scene || scene.Scenario != BattleScenarios.Walk)
        {
            check(false, $"touches 5 puis 8 : bataille de marche attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        check(!scene.DebugVisible && scene.HudText.Contains("Scénario : bataille de marche (touche 8)\n", StringComparison.Ordinal)
            && scene.JournalText.StartsWith("Journal du Joueur (événements visibles) :\n", StringComparison.Ordinal),
            "panneau de débogage masqué au chargement ; panneau et journal du lot 1R tenus à jour");
        check(scene.TurnText == "Tour 1 — Phase du Joueur" && scene.MessageText == scene.LastResult
            && ui.MessagePanel.MouseFilter == Control.MouseFilterEnum.Ignore && ui.Message.AutowrapMode != TextServer.AutowrapMode.Off,
            $"indicateur « {scene.TurnText} » ; message du dernier résultat affiché, replié, sans retenir les clics");
        check(ui.IdentityText.Contains("Aucune unité sélectionnée", StringComparison.Ordinal) && ui.ResourcesText.Length == 0,
            $"bandeau sans sélection : invite, sans ressources ({ui.IdentityText.Replace('\n', ' ')})");
        check(ui.Banner.MouseFilter == Control.MouseFilterEnum.Stop && ui.DebugPanel.MouseFilter == Control.MouseFilterEnum.Stop
            && ui.Root.MouseFilter == Control.MouseFilterEnum.Ignore && ui.TurnPanel.MouseFilter == Control.MouseFilterEnum.Ignore,
            "filtres de souris : le bandeau et le panneau de débogage retiennent les clics ; la racine, le message et l'indicateur les laissent au plateau");

        // Bouton DEBUG, seul à basculer le panneau ; la touche F3 n'a aucun effet, panneau ouvert ou fermé (décision
        // DEC-CLAVIER de Kowlting, deuxième révision).
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("debug-ouvert");
        bool byButton = scene.DebugVisible;
        PressKey(root, Key.F3, Key.F3);
        await settle("debug-f3-ouvert-sans-effet");
        bool keptOpen = scene.DebugVisible;
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("debug-ferme");
        bool closedByButton = !scene.DebugVisible;
        PressKey(root, Key.F3, Key.F3);
        await settle("debug-f3-ferme-sans-effet");
        check(byButton && keptOpen && closedByButton && !scene.DebugVisible,
            "bouton DEBUG : ouvre et ferme le panneau de débogage ; touche F3 sans effet, panneau ouvert ou fermé");

        // Sélection de P2 : identité et ressources dans le bandeau.
        BattleState state = scene.State;
        KnownUnit two = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == p2);
        Click(root, Aim(scene, two.Position));
        await settle("presentation-p2");
        check(scene.Selected == p2
            && ui.IdentityText == $"P2 — Joueur\nÉtat : {BattleRules.Label(two.Condition)}\nPosture : {BattleRules.Label(two.Posture)}"
            && ui.ResourcesText == $"TU {two.Resources!.Tu} / {two.Resources.MaxTu}\nÉnergie {two.Resources.Energy} / {two.Resources.MaxEnergy}"
            && (int)ui.TuGauge.Value == two.Resources.Tu && (int)ui.TuGauge.MaxValue == two.Resources.MaxTu
            && (int)ui.EnergyGauge.Value == two.Resources.Energy && (int)ui.EnergyGauge.MaxValue == two.Resources.MaxEnergy,
            $"bandeau de P2 : {ui.IdentityText.Replace('\n', ' ')} ; {ui.ResourcesText.Replace('\n', ' ')}, jauges assorties");

        // Clic sur le bandeau : le plateau est d'abord glissé dessous (clic milieu), puis le clic n'y produit rien.
        GridPosition under = scene.Zone!.Cells[^1];
        Vector2 before = scene.ScreenPointOf(under);
        Rect2 banner = ui.Banner.GetGlobalRect();
        var target = new Vector2(banner.GetCenter().X - 240f, banner.Position.Y + 60f);
        Vector2 dragFrom = scene.BoardArea.GetCenter() - ((target - before) / 2f);
        Drag(root, dragFrom, dragFrom + (target - before));
        await settle("bandeau-sous-plateau");
        int journal = scene.Journal.Count;
        string lastResult = scene.LastResult;
        bool dragFollowed = scene.ScreenPointOf(under).DistanceTo(target) < 0.5f && !scene.ViewFitted;
        bool underBanner = scene.PickAt(target) == under && dragFollowed;
        Click(root, target);
        await settle("clic-bandeau");
        check(underBanner && ReferenceEquals(scene.State, state) && scene.Selected == p2 && scene.LastResult == lastResult
            && scene.Journal.Count == journal && scene.Trace.Count == 0,
            $"clic sur le bandeau, au-dessus de la case {under} de la zone : il n'atteint pas le plateau (aucune marche, rien ne change)");
        PressKey(root, Key.Home, Key.Home);
        await settle("touche-origine");
        check(dragFollowed && scene.ViewFitted && scene.ScreenPointOf(under).DistanceTo(before) < 0.5f,
            "clic milieu glissé : la vue suit le pointeur ; touche Origine : vue recadrée comme au chargement");

        // Bouton de fin de tour : même méthode, même résultat que la touche T.
        PressKey(root, Key.R, Key.R);
        await settle("presentation-touche-r");
        BattleState start = scene.State;
        BattleProgress expectedEnd = BattleRules.EndPlayerPhase(start);
        Click(root, ui.EndTurnButton.GetGlobalRect().GetCenter());
        await settle("bouton-fin-de-tour");
        (int Turn, string Result, string[] Journal) byButtonEnd = (scene.State.Turn, scene.LastResult, scene.Journal.ToArray());
        PressKey(root, Key.R, Key.R);
        await settle("presentation-touche-r-2");
        PressKey(root, Key.T, Key.T);
        await settle("presentation-touche-t");
        (int Turn, string Result, string[] Journal) byKeyEnd = (scene.State.Turn, scene.LastResult, scene.Journal.ToArray());
        check(byButtonEnd.Turn == expectedEnd.State.Turn && byButtonEnd.Turn == 2 && byButtonEnd.Result == expectedEnd.Message
            && byKeyEnd.Turn == byButtonEnd.Turn && byKeyEnd.Result == byButtonEnd.Result && byKeyEnd.Journal.SequenceEqual(byButtonEnd.Journal)
            && scene.TurnText == "Tour 2 — Phase du Joueur",
            $"bouton de fin de tour : même effet que la touche T, celui du moteur (tour {byButtonEnd.Turn}, {byButtonEnd.Journal.Length} lignes de journal)");

        // Rotation Q : un quart de tour vers la gauche ; le coin haut du plateau passe à gauche (sens de Kowlting).
        PressKey(root, Key.R, Key.R);
        await settle("presentation-touche-r-3");
        var corner = new GridPosition(0, 0);
        Vector2 cornerBefore = scene.ScreenPointOf(corner);
        bool cornerOnTop = AllCells(scene).All(cell => scene.ScreenPointOf(cell).Y >= cornerBefore.Y);
        PressKey(root, Key.Q, Key.Q);
        await settle("vue-tournee");
        Vector2 cornerAfter = scene.ScreenPointOf(corner);
        check(scene.Projection.Rotation == 1 && cornerOnTop && AllCells(scene).All(cell => scene.ScreenPointOf(cell).X >= cornerAfter.X)
            && scene.Selected is null && scene.LastResult.StartsWith("Bataille de marche réinitialisée (touche R).", StringComparison.Ordinal),
            "touche Q : quart de tour vers la gauche, la case (0,0) passe du haut à la gauche ; rien d'autre ne change");
        await SelectAtProjectedPoint(scene, p1, "q-clic-p1", "après Q");
        await WalkTo(scene, p1, "q-marche-p1", "après Q");

        // Glissé gauche entre deux points hors de la carte, dans deux cases brutes différentes : aucun effet, comme au
        // lot 1R (la sélection, la trace et le message restent).
        Vector2 offStart = scene.BoardArea.Position + new Vector2(4f, 4f);
        Vector2 offEnd = scene.BoardArea.Position + new Vector2(200f, 4f);
        bool offMap = scene.PickAt(offStart) is null && scene.PickAt(offEnd) is null
            && scene.Projection.CellAt(offStart) != scene.Projection.CellAt(offEnd);
        BattleState offState = scene.State;
        GridPosition[] offTrace = [.. scene.Trace];
        string offResult = scene.LastResult;
        Press(root, offStart, true);
        Move(root, offEnd);
        Press(root, offEnd, false);
        await settle("glisse-hors-carte");
        check(offMap && offTrace.Length > 1 && ReferenceEquals(scene.State, offState) && scene.Selected == p1
            && scene.Trace.SequenceEqual(offTrace) && scene.LastResult == offResult,
            "glissé gauche entre deux points hors de la carte, dans deux cases brutes différentes : aucun effet (sélection, trace et message conservés)");

        // Rotation E : retour à l'orientation initiale, puis un quart de tour vers la droite ; (0,0) passe à droite.
        PressKey(root, Key.E, Key.E);
        await settle("vue-e-initiale");
        bool backToStart = scene.Projection.Rotation == 0;
        PressKey(root, Key.E, Key.E);
        await settle("vue-e-droite");
        Vector2 cornerRight = scene.ScreenPointOf(corner);
        check(backToStart && scene.Projection.Rotation == 3 && AllCells(scene).All(cell => scene.ScreenPointOf(cell).X <= cornerRight.X),
            "touche E : quart de tour vers la droite ; deux E après Q : la case (0,0), en haut au départ, passe à droite");
        await SelectAtProjectedPoint(scene, p2, "e-clic-p2", "après Q, E et E");
        await WalkTo(scene, p2, "e-marche-p2", "après Q, E et E");

        // Zoom à la molette, le pointeur sur P1 : vers le pointeur, dont le point du sol ne bouge pas.
        KnownUnit first = scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p1);
        Vector2 pointer = scene.Projection.Project(scene.Projection.CellCenterMm(first.Position), first.HeightMm * 0.6f);
        Vector2 ground = scene.Projection.GroundAt(pointer);
        float cellPixels = scene.Projection.CellPixels;
        Wheel(root, pointer, MouseButton.WheelUp);
        Wheel(root, pointer, MouseButton.WheelUp);
        await settle("vue-zoomee");
        check(Mathf.IsEqualApprox(scene.Projection.CellPixels, cellPixels * BattleScene.ZoomStep * BattleScene.ZoomStep)
            && scene.Projection.GroundAt(pointer).DistanceTo(ground) < 1f && !scene.ViewFitted,
            $"molette : zoom vers le pointeur ({cellPixels:0} → {scene.Projection.CellPixels:0} px par case), point du sol sous le pointeur fixe");
        await SelectAtProjectedPoint(scene, p1, "zoom-clic-p1", "après le zoom");
        await WalkTo(scene, p1, "zoom-marche-p1", "après le zoom");

        // Bandeau d'une unité entamée : P1, après deux marches ; nombres et jauges, valeur et maximum, ceux de la vue du
        // moteur pour l'unité sélectionnée.
        KnownUnit worn = scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p1);
        UnitResources spent = worn.Resources!;
        check(scene.Selected == p1 && spent.Tu < spent.MaxTu && spent.Energy < spent.MaxEnergy
            && ui.IdentityText == $"P1 — Joueur\nÉtat : {BattleRules.Label(worn.Condition)}\nPosture : {BattleRules.Label(worn.Posture)}"
            && ui.ResourcesText == $"TU {spent.Tu} / {spent.MaxTu}\nÉnergie {spent.Energy} / {spent.MaxEnergy}"
            && (int)ui.TuGauge.Value == spent.Tu && (int)ui.TuGauge.MaxValue == spent.MaxTu
            && (int)ui.EnergyGauge.Value == spent.Energy && (int)ui.EnergyGauge.MaxValue == spent.MaxEnergy,
            $"bandeau de P1 entamée, après deux marches : {ui.ResourcesText.Replace('\n', ' ')} ; nombres et jauges (valeur et maximum) de la vue du moteur");

        // Pincement, défilement à deux doigts, flèches, pavé numérique : la vue seule change.
        state = scene.State;
        cellPixels = scene.Projection.CellPixels;
        ground = scene.Projection.GroundAt(pointer);
        root.PushInput(new InputEventMagnifyGesture { Position = pointer, Factor = 0.8f });
        await settle("pincement");
        bool pinched = Mathf.IsEqualApprox(scene.Projection.CellPixels, cellPixels * 0.8f) && scene.Projection.GroundAt(pointer).DistanceTo(ground) < 1f;
        Vector2 origin = scene.Projection.Origin;
        root.PushInput(new InputEventPanGesture { Position = pointer, Delta = new Vector2(1f, 0f) });
        await settle("deux-doigts");
        bool swiped = scene.Projection.Origin.X < origin.X && Mathf.IsEqualApprox(scene.Projection.Origin.Y, origin.Y);
        origin = scene.Projection.Origin;
        PressKey(root, Key.Left, Key.Left);
        PressKey(root, Key.Up, Key.Up);
        await settle("fleches");
        bool arrows = scene.Projection.Origin == origin + new Vector2(BattleScene.ArrowPanPixels, BattleScene.ArrowPanPixels);
        cellPixels = scene.Projection.CellPixels;
        PressKey(root, Key.KpAdd, Key.KpAdd);
        await settle("pave-plus");
        bool keypad = Mathf.IsEqualApprox(scene.Projection.CellPixels, cellPixels * BattleScene.ZoomStep);
        check(pinched && swiped && arrows && keypad && ReferenceEquals(scene.State, state) && scene.Selected == p1,
            "pincement, défilement à deux doigts, flèches et + du pavé : zoom et panoramique, sans effet de jeu");
        await SelectAtProjectedPoint(scene, p2, "vue-libre-clic-p2", "après pincement et panoramiques");

        // Boutons de vue du bandeau, cliqués au centre de leur rectangle comme les autres boutons : tourner à gauche puis
        // à droite, zoom avant puis arrière, plein écran deux fois (sans affichage, seule la demande de bascule s'observe).
        state = scene.State;
        int rotation = scene.Projection.Rotation;
        Click(root, ui.RotateLeftButton.GetGlobalRect().GetCenter());
        await settle("bouton-tourner-gauche");
        bool turnedLeft = scene.Projection.Rotation == (rotation + 1) % ViewProjection.Orientations;
        Click(root, ui.RotateRightButton.GetGlobalRect().GetCenter());
        await settle("bouton-tourner-droite");
        bool turnedRight = scene.Projection.Rotation == rotation;
        cellPixels = scene.Projection.CellPixels;
        Click(root, ui.ZoomInButton.GetGlobalRect().GetCenter());
        await settle("bouton-zoom-avant");
        bool zoomedIn = Mathf.IsEqualApprox(scene.Projection.CellPixels, cellPixels * BattleScene.ZoomStep);
        Click(root, ui.ZoomOutButton.GetGlobalRect().GetCenter());
        await settle("bouton-zoom-arriere");
        bool zoomedOut = Mathf.IsEqualApprox(scene.Projection.CellPixels, cellPixels);
        int toggles = scene.FullscreenToggles;
        Click(root, ui.FullscreenButton.GetGlobalRect().GetCenter());
        await settle("bouton-plein-ecran");
        bool toggledOnce = scene.FullscreenToggles == toggles + 1;
        Click(root, ui.FullscreenButton.GetGlobalRect().GetCenter());
        await settle("bouton-plein-ecran-retour");
        check(turnedLeft && turnedRight && zoomedIn && zoomedOut && toggledOnce && scene.FullscreenToggles == toggles + 2
            && ReferenceEquals(scene.State, state) && scene.Selected == p2,
            $"boutons de vue cliqués : tourner à gauche puis à droite (orientation {rotation} → {(rotation + 1) % ViewProjection.Orientations} → {rotation}), zoom avant puis arrière, plein écran deux fois (deux bascules demandées) ; sans effet de jeu");

        // Légende « Vue » au survol de chaque bouton de vue : un texte court, distinct de l'infobulle native, qui garde
        // le texte complet. Son étendue réelle (largeur mesurée avec la police et la taille effectives de la légende,
        // centrée comme le Label la dessine) ne recoupe pas le texte « Fin de tour » et reste avant le bloc Ressources.
        (Button Button, string Capture, string Caption, string Tooltip)[] hoveredButtons =
        [
            (ui.RotateLeftButton, "legende-tourner-gauche", "Tourner à gauche (Q)", "Tourner la vue à gauche (Q)"),
            (ui.RotateRightButton, "legende-tourner-droite", "Tourner à droite (E)", "Tourner la vue à droite (E)"),
            (ui.ZoomInButton, "legende-zoom-avant", "Zoom avant", "Zoom avant (molette, + du pavé numérique)"),
            (ui.ZoomOutButton, "legende-zoom-arriere", "Zoom arrière", "Zoom arrière (molette, − du pavé numérique)"),
            (ui.FullscreenButton, "legende-plein-ecran", "Plein écran (F11)", "Plein écran (F11)"),
        ];
        (float Left, float Right) endTurnText = TextSpan(ui.EndTurnCaption);
        float resourcesLeft = ui.ResourcesBlock.GetGlobalRect().Position.X;
        bool captionsFit = endTurnText.Right > endTurnText.Left;
        float leftMargin = float.MaxValue;
        float rightMargin = float.MaxValue;
        foreach ((Button button, string capture, string caption, string tooltip) in hoveredButtons)
        {
            Move(root, button.GetGlobalRect().GetCenter());
            await settle(capture);
            (float textLeft, float textRight) = TextSpan(ui.ViewCaption);
            leftMargin = Math.Min(leftMargin, textLeft - endTurnText.Right);
            rightMargin = Math.Min(rightMargin, resourcesLeft - textRight);
            captionsFit &= ui.ViewCaption.Text == caption && button.TooltipText == tooltip
                && textRight > textLeft && textLeft > endTurnText.Right && textRight < resourcesLeft;
        }

        check(captionsFit && ReferenceEquals(scene.State, state) && scene.Selected == p2,
            $"légende « Vue » au survol des cinq boutons de vue : « Tourner à gauche (Q) », « Tourner à droite (E) », « Zoom avant », « Zoom arrière », « Plein écran (F11) », infobulles natives complètes ; texte mesuré entre « Fin de tour » et le bloc Ressources, sans chevauchement (marges minimales : {leftMargin:0} px à gauche, {rightMargin:0} px à droite)");

        // Touche F11, par le même chemin que les autres touches : même bascule que le bouton plein écran (sans
        // affichage, seule la demande de bascule s'observe), sans effet de jeu.
        int keyToggles = scene.FullscreenToggles;
        PressKey(root, Key.F11, Key.F11);
        await settle("touche-f11");
        bool keyToggledOnce = scene.FullscreenToggles == keyToggles + 1;
        PressKey(root, Key.F11, Key.F11);
        await settle("touche-f11-retour");
        check(keyToggledOnce && scene.FullscreenToggles == keyToggles + 2 && ReferenceEquals(scene.State, state) && scene.Selected == p2,
            "touche F11 appuyée deux fois : deux bascules du plein écran demandées, comme par le bouton ; sans effet de jeu");

        // Atténuation, en orientation initiale (R garde la vue ; Q revient à l'orientation 0). Sans survol ni sélection,
        // les volumes placés devant une unité connue, corps compris, sont atténués : la case (3,4) et le mur est de
        // (2,5). La case (2,3), survolée, atténue en plus (3,3) ; la case (6,0), que rien ne masque, rien de plus.
        PressKey(root, Key.R, Key.R);
        PressKey(root, Key.Home, Key.Home);
        PressKey(root, Key.Q, Key.Q);
        await settle("presentation-touche-r-4");
        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        await settle("attenuation-sans-survol");
        HashSet<(GridPosition Cell, Direction? Edge)> unhoveredMasking = scene.MaskingVolumes;
        bool unhovered = scene.Hovered is null && scene.MaskingUnits.Count == 0;
        var behind = new GridPosition(2, 3);
        Move(root, Aim(scene, behind));
        await settle("attenuation");
        HashSet<(GridPosition Cell, Direction? Edge)> masking = scene.MaskingVolumes;
        bool hoveredBehind = scene.Hovered == behind && scene.MaskingUnits.Count == 0;
        Move(root, Aim(scene, new GridPosition(6, 0)));
        await settle("sans-attenuation");
        (GridPosition, Direction?)[] ahead = [(new GridPosition(3, 4), null), (new GridPosition(2, 5), Direction.E)];
        check(scene.Projection.Rotation == 0 && scene.ViewFitted && unhovered && hoveredBehind
            && unhoveredMasking.SetEquals(ahead) && masking.SetEquals([.. ahead, (new GridPosition(3, 3), null)])
            && scene.Hovered == new GridPosition(6, 0) && scene.MaskingVolumes.SetEquals(ahead) && scene.MaskingUnits.Count == 0,
            $"atténuation sans survol : la case infranchissable (3,4) et le mur est de (2,5), placés devant des unités connues ; survol de {behind} : la case (3,3) aussi ; survol de (6,0) : rien de plus");

        // Case (4,2), derrière H1 : le centre de son losange est sur la silhouette de H1, qui retient le pointeur
        // (décision M2) : la case de H1 est survolée, et H1 n'est pas atténuée par son propre survol. La case (4,3), dont
        // H1 couvre le centre, se survole par sa partie dégagée : seule H1, placée devant, est alors atténuée.
        var hidden = new GridPosition(4, 2);
        KnownUnit h1 = scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == H1);
        Move(root, scene.ScreenPointOf(hidden));
        await settle("survol-derriere-h1");
        bool hoveredH1 = scene.Projection.CellAt(scene.ScreenPointOf(hidden)) == hidden && scene.Hovered == h1.Position && scene.MaskingUnits.Count == 0;
        var partly = new GridPosition(4, 3);
        Vector2 clear = Aim(scene, partly);
        Move(root, clear);
        await settle("survol-partie-degagee");
        check(hoveredH1 && scene.PickAt(scene.ScreenPointOf(partly)) == h1.Position && scene.Hovered == partly
            && scene.MaskingUnits.SetEquals([H1]) && scene.Selected is null,
            $"survol du centre de {hidden}, derrière H1 : la silhouette de H1 retient le pointeur, sa case {h1.Position} est survolée (boîte de survol sur H1), sans atténuation, H1 pas plus par son propre survol ; survol de la partie dégagée de {partly}, dont H1 couvre le centre : {partly} survolée, seule H1, placée devant, est atténuée");

        // Survol d'une unité, par un point de sa silhouette : sa case est survolée (étiquette détaillée), sans effet de jeu.
        state = scene.State;
        string result = scene.LastResult;
        KnownUnit hovered = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == p1);
        Vector2 torso = scene.Projection.Project(scene.Projection.CellCenterMm(hovered.Position), hovered.HeightMm * 0.6f);
        Move(root, torso);
        await settle("survol-unite");
        check(scene.Hovered == hovered.Position && ReferenceEquals(scene.State, state) && scene.LastResult == result && scene.Selected is null,
            $"survol du torse de P1 : sa case {hovered.Position} est survolée, rien d'autre ne change");

        // Le pointeur quitte le plateau pour le bandeau, puis, revenu sur le plateau, pour le bouton DEBUG : chaque fois,
        // plus aucune case n'est survolée.
        Rect2 bannerRect = ui.Banner.GetGlobalRect();
        Move(root, new Vector2(bannerRect.Position.X + 40f, bannerRect.GetCenter().Y));
        await settle("survol-vers-bandeau");
        bool clearedOnBanner = scene.Hovered is null;
        Move(root, torso);
        await settle("survol-retour-plateau");
        bool hoveredAgain = scene.Hovered == hovered.Position;
        Move(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("survol-vers-debug");
        check(clearedOnBanner && hoveredAgain && scene.Hovered is null && ReferenceEquals(scene.State, state) && !scene.DebugVisible,
            "survol effacé quand le pointeur passe du plateau au bandeau, puis du plateau au bouton DEBUG");

        // Décision M2 du propriétaire (option B), dans l'orientation initiale et l'état de départ de la bataille de
        // marche. (4,2), que H1 couvre entièrement, ne se vise pas ; un quart de tour (Q) la rend visable ; E rend
        // l'orientation initiale.
        bool hiddenAtStart = scene.Projection.Rotation == 0 && TryAim(scene, hidden) is null;
        PressKey(root, Key.Q, Key.Q);
        await settle("m2-vue-q");
        bool aimedAfterQuarter = false;
        if (scene.Projection.Rotation == 1 && TryAim(scene, hidden) is Vector2 turned)
        {
            Move(root, turned);
            await settle("m2-vue-q-survol");
            aimedAfterQuarter = scene.PickAt(turned) == hidden && scene.Hovered == hidden;
        }

        PressKey(root, Key.E, Key.E);
        await settle("m2-vue-e");
        check(hiddenAtStart && aimedAfterQuarter && scene.Projection.Rotation == 0 && ReferenceEquals(scene.State, state),
            $"{hidden}, derrière H1 : dans l'orientation initiale, aucun point essayé de son losange ne la vise ; après un quart de tour (Q), un point la vise et la survole ; E rend l'orientation initiale");

        // Niveaux de la règle M2, sans sélection. Après un quart de tour (Q), P6 est dessinée derrière H1 : un point du
        // volume de H1 vise P6, soldat du Joueur, au survol comme au clic, et le moteur sélectionne P6. Après un second
        // quart de tour (Q), H2, qui suit H1 dans l'ordre de la vue, est dessinée devant elle : un point du volume de H1
        // vise et survole H2 (à niveau égal, l'unité dessinée le plus devant l'emporte). Deux E rendent l'orientation
        // initiale.
        KnownUnit six = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("P6"));
        KnownUnit h2 = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("H2"));
        PressKey(root, Key.Q, Key.Q);
        await settle("m2-niveaux-q");
        bool sixBehind = scene.Projection.Rotation == 1 && DepthOf(scene, h1) > DepthOf(scene, six) && scene.Selected is null;
        Vector2? onSix = PointOnVolume(scene, h1, h1.HeightMm, point => scene.PickAt(point) == six.Position);
        bool sixChosen = false;
        if (onSix is Vector2 throughToSix)
        {
            Move(root, throughToSix);
            await settle("m2-survol-p6-derriere-h1");
            GridPosition? hoveredSix = scene.Hovered;
            Click(root, throughToSix);
            await settle("m2-clic-p6-derriere-h1");
            sixChosen = hoveredSix == six.Position && scene.Selected == six.Id && scene.LastResult == BattleRules.CheckSelection(state, six.Id).Message;
        }

        PressKey(root, Key.Q, Key.Q);
        await settle("m2-niveaux-q-q");
        int h1Index = state.ViewOf(Side.Player).Units.ToList().FindIndex(unit => unit.Id == H1);
        bool h2Ahead = scene.Projection.Rotation == 2 && DepthOf(scene, h2) > DepthOf(scene, h1)
            && state.ViewOf(Side.Player).Units.ToList().FindIndex(unit => unit.Id == h2.Id) > h1Index;
        Vector2? onH2 = PointOnVolume(scene, h1, h1.HeightMm, point => scene.PickAt(point) == h2.Position);
        if (onH2 is Vector2 throughToH2)
        {
            Move(root, throughToH2);
            await settle("m2-survol-h2-devant-h1");
        }

        bool h2Hovered = onH2 is not null && scene.Hovered == h2.Position;
        PressKey(root, Key.E, Key.E);
        PressKey(root, Key.E, Key.E);
        await settle("m2-niveaux-retour");
        check(sixBehind && sixChosen && h2Ahead && h2Hovered && scene.Projection.Rotation == 0 && ReferenceEquals(scene.State, state),
            $"sans sélection, après Q : un point du volume de H1, dessinée devant P6, vise la case {six.Position} de P6, soldat du Joueur, au survol comme au clic ; le moteur sélectionne P6 ; après un second Q : un point du volume de H1 vise la case {h2.Position} de H2, dessinée devant elle et qui la suit dans l'ordre de la vue ; deux E rendent l'orientation initiale");

        // P1 sélectionnée, un clic sur la silhouette d'une unité Hostile, puis Neutre, en un point situé au-dessus d'une
        // case verte du sol cachée derrière elle, vise la case de l'unité, comme le survol au même point : aucun ordre de
        // marche, le moteur refuse la sélection de l'unité. Le point de H1 est pris dans le volume de H2, dessinée
        // derrière H1 : l'unité dessinée le plus devant l'emporte.
        KnownUnit selectedP1 = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == p1);
        Click(root, Aim(scene, selectedP1.Position));
        await settle("m2-clic-p1");
        bool h1AheadOfH2 = DepthOf(scene, h1) > DepthOf(scene, h2);
        Vector2? throughH1 = h1AheadOfH2 ? PointOnVolume(scene, h2, h2.HeightMm, point => scene.Projection.CellAt(point) == hidden) : null;
        await ClickThrough(scene, H1, throughH1, hidden, ", dessinée devant H2,", "m2-clic-h1");
        KnownUnit n1 = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("N1"));
        var behindN1 = new GridPosition(0, 0);
        Vector2? legsN1 = PointOnVolume(scene, n1, n1.HeightMm, point => scene.Projection.CellAt(point) == behindN1, below: 0.5f);
        await ClickThrough(scene, n1.Id, legsN1, behindN1, ", par un point de la moitié basse de son volume,", "m2-clic-n1");

        // Corps : le volume de H3 retient le pointeur comme toute silhouette (règle M2, deuxième niveau) ; un point de ce
        // volume situé au-dessus d'une autre case que celle du corps vise et survole la case du corps. Contrôle adapté au
        // LOT-1T v1.1 (§3) : le corps n'est plus une dalle de 0,08 case, il est peint et ciblé à la hauteur de son volume
        // dans la vue ; le point est donc pris dans ce volume (même intention, même attendu). Adapté à l'ancrage du couché
        // (décision du propriétaire du 12 décembre 2026), même intention : le corps s'étend désormais sur sa case arrière,
        // (0,3), où se tient P2, dont la silhouette de soldat du Joueur prime à juste titre ; le point est donc pris hors de
        // la silhouette de toute autre unité dessinée, de plus de 3 px.
        BattleState beforeSlab = scene.State;
        KnownUnit corpse = beforeSlab.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("H3"));
        Vector2[][] besideCorpse = [.. scene.DrawnUnits.Where(unit => unit.Id != corpse.Id).Select(unit => StandingHull(scene, unit))];
        Vector2? slabPoint = PointOnVolume(scene, corpse, corpse.HeightMm,
            point => scene.Projection.CellAt(point) != corpse.Position && scene.View.Map.Contains(scene.Projection.CellAt(point))
                && besideCorpse.All(hull => InsideBy(hull, point) < -3f));
        GridPosition? slabCell = slabPoint is Vector2 onSlab ? scene.Projection.CellAt(onSlab) : null;
        if (slabPoint is Vector2 hoveredSlab)
        {
            Move(root, hoveredSlab);
            await settle("m2-survol-corps-h3");
        }

        check(corpse.Condition == UnitCondition.Dead && slabPoint is Vector2 slab && slabCell is GridPosition beneath
            && beneath != corpse.Position && scene.PickAt(slab) == corpse.Position && scene.Hovered == corpse.Position && ReferenceEquals(scene.State, beforeSlab),
            $"point du volume du corps H3 ({corpse.HeightMm} mm de haut) au-dessus de la case {slabCell} : la case du corps {corpse.Position} est visée et survolée, pas celle du sol (corps compris dans la priorité des silhouettes)");

        // Suspension : l'indicateur de tour le dit.
        PressKey(root, Key.Key6, Key.Key6);
        await settle("presentation-touche-6");
        check(scene.TurnText == $"Tour 1 — {BattleRules.SuspendedMessage}" && scene.Interface.IdentityText.Contains("Aucune unité sélectionnée", StringComparison.Ordinal),
            $"variante 6 : l'indicateur dit la suspension (« {scene.TurnText} »)");

        // Touche Échap : retour au prototype.
        PressKey(root, Key.Escape, Key.Escape);
        await settle("presentation-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 }, $"touche Échap : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");

        // Sélection par un clic au point projeté du torse de l'unité, dans la vue courante ; si une unité dessinée devant
        // couvre ce point, un autre point projeté de sa silhouette (plus haut, plus bas, sur un côté) que la scène lui
        // attribue.
        async Task SelectAtProjectedPoint(BattleScene battle, UnitId id, string capture, string when)
        {
            KnownUnit unit = battle.State.ViewOf(Side.Player).Units.Single(known => known.Id == id);
            Vector2 ground = battle.Projection.CellCenterMm(unit.Position);
            float side = Mathf.Min(unit.WidthMm, unit.DepthMm) * 0.3f;
            Vector2[] offsets = [Vector2.Zero, new(side, 0f), new(-side, 0f), new(0f, side), new(0f, -side)];
            (float Share, Vector2 Point)[] candidates =
                (from height in new[] { 0.6f, 0.75f, 0.45f, 0.9f, 0.3f }
                 from offset in offsets
                 select (height, battle.Projection.Project(ground + offset, unit.HeightMm * height))).ToArray();
            (float share, Vector2 point) = candidates.FirstOrDefault(candidate => battle.PickAt(candidate.Point) == unit.Position, candidates[0]);
            BattleState input = battle.State;
            Click(root, point);
            await settle(capture);
            check(battle.PickAt(point) == unit.Position && battle.Selected == id && ReferenceEquals(battle.State, input)
                && battle.LastResult == BattleRules.CheckSelection(input, id).Message,
                $"{when} : clic au point projeté de {id} à {share:0.00} de sa hauteur ({point.Round()}) : sa case {unit.Position} est visée, {id} sélectionnée");
        }

        // Décision M2 : P1 sélectionnée, survol puis clic en un point de la silhouette de l'unité non-Joueur « id », situé
        // au-dessus de la case verte « behind », cachée derrière elle. L'attendu est le résultat du moteur pour la case de
        // l'unité.
        async Task ClickThrough(BattleScene battle, UnitId id, Vector2? aimed, GridPosition behind, string ahead, string capture)
        {
            BattleState input = battle.State;
            KnownUnit unit = input.ViewOf(Side.Player).Units.Single(known => known.Id == id);
            string description = $"P1 sélectionnée, clic sur la silhouette de {id} ({BattleRules.Label(unit.Side)}){ahead} au-dessus de {behind}, case verte du sol cachée derrière elle : survol et clic visent la case {unit.Position} de {id} ; refus du moteur pour cette case, P1 immobile, TU, énergie, journal et trace inchangés";
            if (aimed is not Vector2 point)
            {
                check(false, $"{description} (aucun point trouvé)");
                return;
            }

            bool greenBehind = battle.Selected == p1 && battle.Zone is { Accepted: true } zone && zone.Contains(behind)
                && battle.Projection.CellAt(point) == behind
                && battle.Projection.Depth(battle.Projection.CellCenterMm(behind)) < battle.Projection.Depth(battle.Projection.CellCenterMm(unit.Position));
            Move(root, point);
            await settle($"{capture}-survol");
            GridPosition? hovered = battle.Hovered;
            SelectionResult expected = BattleRules.CheckSelection(input, id);
            WalkResult? walk = battle.LastWalk;
            int journal = battle.Journal.Count;
            Click(root, point);
            await settle(capture);
            check(unit.Side != Side.Player && greenBehind && hovered == unit.Position && battle.PickAt(point) == unit.Position
                && expected.Refusal == BattleCommandRefusal.NotOwnUnit && battle.LastResult == expected.Message && battle.Selected == p1
                && ReferenceEquals(battle.State, input) && ReferenceEquals(battle.LastWalk, walk) && battle.Journal.Count == journal
                && battle.Trace.Count == 0,
                $"{description} ({battle.LastResult})");
        }

        // Marche vers la case la plus proche de la zone, visée dans la vue courante ; l'attendu est celui du moteur.
        async Task WalkTo(BattleScene battle, UnitId walker, string capture, string when)
        {
            BattleState input = battle.State;
            GridPosition destination = battle.Zone!.Cells.OrderBy(cell => battle.Zone.PathTo(cell)!.Tu).ThenBy(cell => cell.Row).ThenBy(cell => cell.Column).First();
            WalkResult expected = BattleRules.OrderWalk(input, walker, destination);
            Vector2 point = Aim(battle, destination);
            Click(root, point);
            await settle(capture);
            KnownUnit moved = battle.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == walker);
            check(expected.Accepted && battle.LastResult == expected.Message && moved.Position == destination
                && battle.Trace.Count > 1 && battle.Trace[^1] == destination,
                $"{when} : clic sur la case {destination} de la zone, visée au point {point.Round()} : marche de {walker} rendue par le moteur ({battle.LastResult})");
        }
    }

    /// <summary>
    /// Contrôles de la bataille à unités cachées (lot 1S, tranche I3), ouverte par la touche 9 depuis la scène de
    /// bataille : les essais 1 à 8 du rapport du producteur de la simulation (§5.2), joués par des clics projetés et des
    /// touches. Chaque attendu vient du moteur, appelé sur l'état d'avant l'action ; les messages sont aussi comparés aux
    /// textes du rapport. La relecture est menée pas à pas (horloge arrêtée), sauf une fois, à horloge réelle, pour en
    /// mesurer la durée. Après chaque essai, aucun texte de l'interface ne nomme une unité cachée pas encore révélée.
    /// Depuis le lot 1T (M7-C07, contact au repos dès la création), H2, que P3 touche, est connue par contact dès le
    /// départ : les essais sont adaptés comme les tests de la simulation (<c>BattleHiddenDevelopmentTests</c>), sans
    /// rien perdre de ce qu'ils couvraient ; la rencontre longée de l'essai 4 et le contact frontal de l'essai 5 se
    /// jouent une fois P3 écartée.
    /// </summary>
    private static async Task HiddenAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var p1 = new UnitId("P1");
        var p2 = new UnitId("P2");
        var p3 = new UnitId("P3");
        var p4 = new UnitId("P4");
        var p5 = new UnitId("P5");
        var h1 = new UnitId("H1");
        var h2 = new UnitId("H2");
        var n2 = new UnitId("N2");

        // Données : copie de HiddenBattle(), créée sans erreur par le moteur.
        BattleScenario scenario = BattleScenarios.For(BattleScenarios.Hidden);
        BattleCreation creation = BattleRules.Create(scenario);
        string[] hiddenIds = scenario.Units
            .Where(unit => unit.Side != Side.Player && !scenario.DeclaredKnowledge.Contains(new DeclaredKnowledge(Side.Player, unit.Id)))
            .Select(unit => unit.Id.Value)
            .ToArray();
        GridPosition[] blocked = [.. from row in Enumerable.Range(0, scenario.Map.Rows)
                                     from column in Enumerable.Range(0, scenario.Map.Columns)
                                     where scenario.Map.IsBlocked(new GridPosition(column, row))
                                     select new GridPosition(column, row)];
        check(creation.Succeeded && creation.Errors.Count == 0 && scenario.Units.Count == 11 && scenario.MovementRules == MovementRules.Initial
            && scenario.Map.Columns == 10 && scenario.Map.Rows == 8 && scenario.Map.CellWidthMm == 1500
            && blocked.ToHashSet().SetEquals(Enumerable.Range(2, 4).SelectMany(column => new[] { new GridPosition(column, 0), new GridPosition(column, 2) })) && blocked.Length == 8
            && scenario.DeclaredKnowledge.SequenceEqual([new DeclaredKnowledge(Side.Player, new UnitId("H4"))])
            && hiddenIds.SequenceEqual(["H1", "H2", "H3", "N1", "N2"]),
            "bataille à unités cachées créée sans erreur par le moteur : 11 unités, carte de 10 × 8 cases de 1 500 mm, couloir sur la ligne 1 entre les cases infranchissables (2,0) à (5,0) et (2,2) à (5,2), barème initial de MEC-0003 ; H4 seule déclarée au Joueur ; H1, H2, H3, N1 et N2 non déclarées"
            + string.Concat(creation.Errors.Select(error => " ; " + error.Message)));

        // Touche 5 depuis le prototype, puis touche 9 telle qu'un clavier AZERTY la donne : libellé « ç », position de la touche 9.
        PressKey(root, Key.Key5, Key.Key5);
        await settle("i3-touche-5");
        PressKey(root, (Key)'ç', Key.Key9);
        await settle("i3-touche-9");
        if (tree.CurrentScene is not BattleScene scene || scene.Scenario != BattleScenarios.Hidden)
        {
            check(false, $"touche 5 puis 9 : bataille à unités cachées attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        // La relecture est menée pas à pas, horloge arrêtée, sauf mention contraire.
        scene.ReplayClockRunning = false;
        BattleProgress expectedBegin = BattleRules.Begin(creation.State!);

        // Unités non déclarées que le Joueur connaît dès le départ, d'après le moteur : H2, au contact au repos de P3
        // (M7-C07).
        string[] knownAtStart = expectedBegin.State.ViewOf(Side.Player).Units
            .Select(unit => unit.Id.Value).Where(hiddenIds.Contains).Order().ToArray();
        check(scene.State.Turn == 1 && scene.State.Status == BattleStatus.AwaitingPlayer
            && scene.HudText.Contains("Scénario : bataille à unités cachées (touche 9)\nTour : 1\nPhase : Joueur\n", StringComparison.Ordinal)
            && scene.HudText.Contains("9 : bataille à unités cachées\n", StringComparison.Ordinal)
            && scene.LastResult.StartsWith("Bataille à unités cachées chargée (touche 9).", StringComparison.Ordinal)
            && scene.Journal.SequenceEqual(Messages(expectedBegin)) && !scene.Replaying && scene.EventsText.Length == 0
            && knownAtStart.SequenceEqual(["H2"]) && Ids(scene.View.Units) == "H2 H4 P1 P2 P3 P4 P5" && Ids(scene.DrawnUnits) == Ids(scene.View.Units)
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && Known(scene.View.Units) == Known(expectedBegin.State.ViewOf(Side.Player).Units),
            $"touche 9 (AZERTY « ç ») : bataille à unités cachées, tour 1, phase Joueur ; vue du Joueur et dessin : {Ids(scene.View.Units)} ; H2 connue par contact dès la création (P3 la touche au repos, M7-C07), H4 de source déclarée ; aucune relecture, bandeau d'événements masqué");

        // Non-fuite : aucun texte de l'interface ne nomme une unité cachée avant sa révélation ; R efface le journal, et
        // la liste des unités déjà révélées repart des unités connues au départ (H2, au contact au repos de P3).
        var revealed = new HashSet<string>(knownAtStart);
        int viewTurns = 0;
        void CheckNoLeak(string when)
        {
            string[] secret = hiddenIds.Where(id => !revealed.Contains(id)).ToArray();
            string[] leaked = secret.Where(id => UiTexts(scene).Any(text => Names(text, id))).ToArray();
            check(leaked.Length == 0,
                $"non-fuite {when} : aucun texte de l'interface (message, indicateur, bandeau, bandeau d'événements, panneau et journal de débogage, légendes, infobulles, étiquette de survol, étiquettes des unités dessinées) ne nomme {string.Join(", ", secret)}"
                + (leaked.Length > 0 ? $" (nommées : {string.Join(", ", leaked)})" : string.Empty));
        }

        // Après R : seules les unités connues au départ comptent comme révélées.
        void ResetRevealed()
        {
            revealed.Clear();
            revealed.UnionWith(knownAtStart);
        }

        CheckNoLeak("au chargement");

        // Panneau de débogage ouvert : il ne montre aucune unité cachée ; la vue normale reste la vue du Joueur.
        Click(root, scene.Interface.DebugButton.GetGlobalRect().GetCenter());
        await settle("i3-debug-ouvert");
        check(scene.DebugVisible && Ids(scene.DrawnUnits) == "H2 H4 P1 P2 P3 P4 P5"
            && scene.JournalText.StartsWith("Journal du Joueur (événements visibles) :\n", StringComparison.Ordinal),
            "bouton DEBUG : panneau de débogage ouvert ; le plateau dessine toujours les seules unités de la vue du Joueur");
        CheckNoLeak("panneau de débogage ouvert");
        Click(root, scene.Interface.DebugButton.GetGlobalRect().GetCenter());
        await settle("i3-debug-ferme");

        // Emplacement d'une unité cachée : rien n'y est dessiné, rien n'y est pointable. Le point où se dessinerait le torse
        // de H1 vise la case du sol sous lui ; la case de H1 reçoit, sans sélection, la réponse d'une case vide ; le moteur
        // répond pour H1 comme pour une unité inexistante.
        BattleState initial = scene.State;
        var h1Cell = new GridPosition(4, 1);
        Vector2 h1Torso = scene.Projection.Project(scene.Projection.CellCenterMm(h1Cell), 1800f * 0.6f);
        GridPosition torsoFloor = scene.Projection.CellAt(h1Torso);
        Move(root, h1Torso);
        await settle("i3-survol-emplacement-h1");
        bool hoverFloor = torsoFloor != h1Cell && scene.View.Map.Contains(torsoFloor) && scene.PickAt(h1Torso) == torsoFloor
            && scene.Hovered == torsoFloor && scene.HoverDetailText.Length == 0;
        Click(root, h1Torso);
        await settle("i3-clic-emplacement-h1-torse");
        bool torsoClick = scene.LastResult == $"Aucune unité connue en {torsoFloor} : aucune sélection." && scene.Selected is null;
        Click(root, Aim(scene, h1Cell));
        await settle("i3-clic-case-h1");
        bool cellClick = scene.LastResult == $"Aucune unité connue en {h1Cell} : aucune sélection." && scene.Selected is null;
        Click(root, Aim(scene, new GridPosition(6, 1)));
        await settle("i3-clic-case-vide");
        bool emptyClick = scene.LastResult == "Aucune unité connue en (6,1) : aucune sélection." && ReferenceEquals(scene.State, initial);
        var ghost = new UnitId("X9");
        check(hoverFloor && torsoClick && cellClick && emptyClick
            && BattleRules.CheckSelection(initial, h1).Refusal == BattleCommandRefusal.UnknownUnit
            && BattleRules.CheckSelection(initial, h1).Message == BattleRules.CheckSelection(initial, ghost).Message.Replace("X9", "H1", StringComparison.Ordinal)
            && BattleRules.OrderWalk(initial, h1, new GridPosition(1, 2)).Message == BattleRules.OrderWalk(initial, ghost, new GridPosition(1, 2)).Message.Replace("X9", "H1", StringComparison.Ordinal),
            $"emplacement de H1, cachée : survol et clic au point où se dessinerait son torse visent la case du sol {torsoFloor}, sans étiquette ; clic sur sa case {h1Cell} : réponse d'une case vide, comme en (6,1) ; sélection et ordre visant H1 : réponse du moteur pour une unité inexistante");
        CheckNoLeak("après le survol et les clics sur l'emplacement de H1");

        // Essai 1 : garde dans le couloir. La zone de P1 ne dépend pas de H1 ; l'ordre vers (6,1) est interrompu au pas 3,
        // H1 est révélée par blocage. Depuis le lot 1T, la case de H2, connue par contact, est un obstacle connu de la
        // zone (65 cases au lieu de 66).
        var h2Cell = new GridPosition(7, 4);
        await Select(scene, p1, "i3-essai1-p1");
        ReachableZone zone1 = BattleRules.ComputeReachableZone(scene.State, p1);
        check(scene.Zone is { Accepted: true } shown1 && shown1.Cells.SequenceEqual(zone1.Cells) && zone1.Contains(h1Cell) && !zone1.Contains(h2Cell)
            && zone1.Cells.Count == 65,
            $"essai 1 : P1 sélectionnée, zone du moteur dessinée ({zone1.Cells.Count} cases), la case {h1Cell} de H1, cachée, en fait partie, pas la case {h2Cell} de H2, connue par contact");

        // Panneau de débogage ouvert pendant la relecture (relecture indépendante, R-3) : il s'ouvre par le bouton DEBUG,
        // avant l'ordre, puisqu'un clic pendant la relecture la termine ; la vue est décalée vers la gauche (flèche droite)
        // jusqu'à ce que (6,1) ne soit plus sous le panneau, puis recadrée par Origine après l'essai.
        var corridorEnd = new GridPosition(6, 1);
        Vector2 cornerBefore = scene.ScreenPointOf(new GridPosition(0, 0));
        Click(root, scene.Interface.DebugButton.GetGlobalRect().GetCenter());
        await settle("i3-essai1-debug-ouvert");
        int pans = 0;
        while (scene.Interface.DebugPanel.GetGlobalRect().Grow(4f).HasPoint(Aim(scene, corridorEnd)) && pans < 8)
        {
            PressKey(root, Key.Right, Key.Right);
            pans++;
            await settle($"i3-essai1-vue-decalee-{pans}");
        }

        const string BlockedMessage = "P1 : Pas E refusé : le volume de l'unité chevaucherait un obstacle pendant le pas. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 3 : H1 révélée par blocage (translation).";
        WalkResult blockedWalk = await Order(scene, p1, corridorEnd, "i3-essai1-pas-1");
        CheckFrame(scene, blockedWalk, 0, "essai 1", []);
        string panelAtStep1 = scene.HudText + "\n" + scene.JournalText;
        check(scene.DebugVisible && scene.Selected == p1
            && scene.HudText.Contains("Dernier résultat : Ordre de marche de P1 vers (6,1) : relecture pas à pas.\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : E (relecture en cours)\n", StringComparison.Ordinal)
            && scene.HudText.Contains("  TU : 56 / 60\n", StringComparison.Ordinal) && scene.HudText.Contains("  case : (2,1), face : E\n", StringComparison.Ordinal)
            && scene.HudText.Contains("  zone atteignable : affichée après la relecture\n", StringComparison.Ordinal)
            && !Names(panelAtStep1, "H1") && !panelAtStep1.Contains("Pas 3", StringComparison.Ordinal)
            && !panelAtStep1.Contains("refusé", StringComparison.Ordinal) && !panelAtStep1.Contains("E → E", StringComparison.Ordinal)
            && !panelAtStep1.Contains(BlockedMessage, StringComparison.Ordinal),
            $"essai 1, relecture du pas 1, panneau de débogage ouvert (vue décalée de {pans} × {BattleScene.ArrowPanPixels:0} px pour viser (6,1) hors du panneau) : dernier résultat = annonce de la relecture ; chemin exécuté « E (relecture en cours) » ; P1 en (2,1), 56 TU ; zone annoncée après la relecture ; ni « H1 », ni « Pas 3 », ni « refusé », ni pas suivant, ni compte rendu final, dans le panneau ni dans son journal");
        scene.AdvanceReplay();
        await settle("i3-essai1-pas-2");
        CheckFrame(scene, blockedWalk, 1, "essai 1", []);
        scene.AdvanceReplay();
        await settle("i3-essai1-pas-3-blocage");
        CheckFrame(scene, blockedWalk, 2, "essai 1", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(3, 1), h1Cell)]);
        check(scene.HudText.Contains("Dernier résultat : Ordre de marche de P1 vers (6,1) : relecture pas à pas.\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : E → E (relecture en cours)\n", StringComparison.Ordinal)
            && !scene.JournalText.Contains(BlockedMessage, StringComparison.Ordinal),
            "essai 1, relecture du pas 3 (refusé), panneau de débogage : chemin exécuté « E → E (relecture en cours) », les deux pas acceptés déjà rejoués ; dernier résultat = annonce ; compte rendu final absent du journal");
        scene.AdvanceReplay();
        await settle("i3-essai1-blocage-h1");
        check(!scene.Replaying && scene.DebugVisible && scene.HudText.Contains($"Dernier résultat : {BlockedMessage}\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : E → E\n", StringComparison.Ordinal)
            && scene.HudText.Contains("  TU : 52 / 60\n", StringComparison.Ordinal) && scene.HudText.Contains("  case : (3,1), face : E\n", StringComparison.Ordinal)
            && scene.HudText.Contains($"  {BattleRules.ComputeReachableZone(scene.State, p1).Message}\n", StringComparison.Ordinal)
            && scene.JournalText.EndsWith(string.Join("\n", blockedWalk.Lines), StringComparison.Ordinal),
            "essai 1, fin naturelle de la relecture, panneau de débogage : valeurs finales rétablies (dernier résultat et journal : compte rendu du moteur ; chemin exécuté « E → E » ; P1 en (3,1), 52 TU ; message de zone du moteur)");
        ReachableZone zone1After = BattleRules.ComputeReachableZone(scene.State, p1);
        check(!scene.Replaying && blockedWalk.Message == BlockedMessage && scene.LastResult == BlockedMessage && scene.MessageText == BlockedMessage
            && scene.Journal[^1] == BlockedMessage && Known(scene.View.Units) == "H1[Obstruction] H2[Contact] H4[Declared]" && Ids(scene.DrawnUnits) == Ids(scene.View.Units)
            && IsAt(scene, p1, new GridPosition(3, 1), Direction.E, 52, 96)
            && scene.Interface.ResourcesText == "TU 52 / 60\nÉnergie 96 / 100"
            && scene.EventsText == "Déplacement interrompu au pas 3 : Pas E refusé : le volume de l'unité chevaucherait un obstacle pendant le pas.\n"
                + "Ressources restantes de P1 : 52 / 60 TU, 96 / 100 d'énergie.\nPas 3 : H1 révélée par blocage (translation)."
            && scene.Trace.SequenceEqual([new GridPosition(1, 1), new GridPosition(2, 1), new GridPosition(3, 1)])
            && scene.Zone is { Accepted: true } shown1After && shown1After.Cells.SequenceEqual(zone1After.Cells) && !zone1After.Contains(h1Cell) && zone1After.Cells.Count == 63,
            $"essai 1, fin de la relecture : état final affiché ; P1 en (3,1), face E, 52 / 60 TU et 96 / 100 d'énergie (bandeau) ; H1 dessinée, de source blocage ; bandeau d'événements « Déplacement interrompu au pas 3 : … », ressources restantes et révélation ; message et journal du moteur ({BlockedMessage}) ; trace (1,1) (2,1) (3,1) ; zone de P1 recalculée, {zone1After.Cells.Count} cases, sans {h1Cell}");
        Move(root, Aim(scene, h1Cell));
        await settle("i3-essai1-survol-h1");
        check(scene.Hovered == h1Cell && scene.HoverDetailText == "H1 — Hostile\nconsciente apte, debout\nSource : blocage",
            $"essai 1 : survol de H1 révélée : étiquette « {scene.HoverDetailText.Replace('\n', ' ')} », dessinée comme une unité Hostile connue, source indiquée");
        Click(root, Aim(scene, h1Cell));
        await settle("i3-essai1-clic-h1");
        SelectionResult h1Refusal = BattleRules.CheckSelection(scene.State, h1);
        check(h1Refusal.Refusal == BattleCommandRefusal.NotOwnUnit && scene.LastResult == h1Refusal.Message && scene.Selected == p1,
            $"essai 1 : H1 révélée, un clic sur elle reçoit le refus du moteur pour une unité d'un autre camp ({scene.LastResult})");
        revealed.Add("H1");
        CheckNoLeak("après l'essai 1");
        Click(root, scene.Interface.DebugButton.GetGlobalRect().GetCenter());
        await settle("i3-essai1-debug-ferme");
        PressKey(root, Key.Home, Key.Home);
        await settle("i3-essai1-vue-recadree");
        check(!scene.DebugVisible && scene.ScreenPointOf(new GridPosition(0, 0)).DistanceTo(cornerBefore) < 0.5f,
            "essai 1 : bouton DEBUG, puis Origine : panneau de débogage refermé, vue recadrée comme au chargement");

        // Essai 2 : persistance à travers la sélection et la fin de tour, puis disparition au premier pas accepté de P1.
        await Select(scene, p4, "i3-essai2-p4");
        BattleProgress expectedEnd = BattleRules.EndPlayerPhase(scene.State);
        PressKey(root, Key.T, Key.T);
        await settle("i3-essai2-fin-de-tour");
        check(scene.State.Turn == 2 && scene.LastResult == expectedEnd.Message
            && scene.LastResult.Contains("Tour 2 — phase Joueur : en attente des ordres.", StringComparison.Ordinal)
            && Known(scene.View.Units) == "H1[Obstruction] H2[Contact] H4[Declared]" && scene.DrawnUnits.Any(unit => unit.Id == h1) && scene.Selected == p4,
            $"essai 2 : sélection de P4, puis touche T : tour 2 ({scene.LastResult}) ; H1 reste dessinée, de source blocage");
        await Select(scene, p1, "i3-essai2-p1");
        WalkResult backWalk = await Order(scene, p1, new GridPosition(2, 1), "i3-essai2-pas-1");
        CheckFrame(scene, backWalk, 0, "essai 2", []);
        int journalDuring = scene.Journal.Count;
        string resultDuring = scene.LastResult;
        BattleState stateDuring = scene.State;

        // Adapté au LOT-1W-T1b (M8-C23, IC-04-B) : une touche de commande pendant la relecture est désormais exécutée après elle.
        // T, qui terminerait la phase, est remplacée ici par une touche sans commande (B), pour garder tous les attendus de l'essai ;
        // T et les autres commandes pendant une relecture sont contrôlées par ReplayCommandsAsync.
        PressKey(root, Key.B, Key.B);
        await settle("i3-essai2-touche-b-pendant-relecture");
        check(!scene.Replaying && ReferenceEquals(scene.State, stateDuring) && scene.State.Turn == 2 && scene.Journal.Count == journalDuring + 1
            && scene.Journal[^1] == resultDuring && scene.LastResult == resultDuring && scene.MessageText == resultDuring,
            "essai 2 : touche B, sans commande, pendant la relecture : la relecture se termine, l'état final s'affiche, le compte rendu du moteur entre alors au journal et au message ; aucune fin de phase n'est envoyée au moteur (tour 2, aucune autre ligne au journal)");
        check(scene.HudText.Contains($"Dernier résultat : {resultDuring}\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : W\n", StringComparison.Ordinal) && scene.JournalText.EndsWith(string.Join("\n", backWalk.Lines), StringComparison.Ordinal),
            "essai 2, fin forcée de la relecture : le panneau de débogage reprend ses valeurs finales (dernier résultat et journal : compte rendu du moteur ; chemin exécuté « W »)");
        const string BackMessage = "P1 : Destination (2,1) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H1 n'est plus visible.";
        Move(root, Aim(scene, h1Cell));
        await settle("i3-essai2-disparition");
        check(backWalk.Message == BackMessage && scene.LastResult == BackMessage && backWalk.Steps[0].Outcome.Rotation == RotationSense.Clockwise
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != h1)
            && IsAt(scene, p1, new GridPosition(2, 1), Direction.W, 56, 98)
            && scene.EventsText == "Événements de l'ordre de P1 :\nPas 1 : H1 n'est plus visible."
            && scene.Hovered == h1Cell && scene.HoverDetailText.Length == 0
            && BattleRules.CheckSelection(scene.State, h1).Refusal == BattleCommandRefusal.UnknownUnit,
            $"essai 2 : P1 → (2,1), demi-tour horaire puis pas W : {BackMessage} P1 en (2,1), face W, 56 TU et 98 d'énergie ; H1 n'est plus dessinée ; survol de son ancienne case {h1Cell} : sol, sans étiquette ni marque ; le moteur la traite de nouveau comme inconnue");

        // Essai 3 : corps caché traversé, en un ordre, rejoué pas à pas : N2 montrée pendant le pas 2, puis retirée.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai3-touche-r");
        ResetRevealed();
        check(scene.Scenario == BattleScenarios.Hidden && scene.State.Turn == 1 && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.Selected is null
            && scene.EventsText.Length == 0 && scene.LastResult.StartsWith("Bataille à unités cachées réinitialisée (touche R).", StringComparison.Ordinal),
            "touche R : bataille à unités cachées réinitialisée ; H2 (contact au repos de P3) et H4 (déclarée) seules connues, bandeau d'événements masqué");
        CheckNoLeak("après la touche R");
        await Select(scene, p2, "i3-essai3-p2");
        WalkResult corpseWalk = await Order(scene, p2, new GridPosition(4, 4), "i3-essai3-pas-1");
        CheckFrame(scene, corpseWalk, 0, "essai 3", []);
        bool n2Before = scene.DisplayedUnits.All(unit => unit.Id != n2);
        scene.AdvanceReplay();
        await settle("i3-essai3-pas-2-n2-rencontree");
        CheckFrame(scene, corpseWalk, 1, "essai 3", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(1, 4), new GridPosition(2, 4))]);
        KnownUnit? n2Met = scene.DisplayedUnits.FirstOrDefault(unit => unit.Id == n2);
        Move(root, Aim(scene, new GridPosition(2, 4)));
        await settle("i3-essai3-pas-2-survol");
        string metDetail = scene.HoverDetailText;
        scene.AdvanceReplay();
        await settle("i3-essai3-pas-3");
        CheckFrame(scene, corpseWalk, 2, "essai 3", []);
        bool n2Gone = scene.DisplayedUnits.All(unit => unit.Id != n2) && scene.DrawnUnits.All(unit => unit.Id != n2)
            && Known(scene.DisplayedUnits) == "H2[Contact] H4[Declared,Contact]";
        scene.AdvanceReplay();
        await settle("i3-essai3-pas-4");
        CheckFrame(scene, corpseWalk, 3, "essai 3", []);
        scene.AdvanceReplay();
        await settle("i3-essai3-fin");
        const string CorpseMessage = "P2 : Destination (4,4) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. Pas 2 : N2 rencontrée (translation). Pas 3 : N2 n'est plus visible.";
        check(n2Before && n2Met is { Condition: UnitCondition.Dead, Posture: Posture.Prone } && n2Met.Position == new GridPosition(2, 4)
            && n2Met.Bases.SequenceEqual([KnowledgeBasis.Contact, KnowledgeBasis.Encounter])
            && metDetail.Contains("N2 — Neutre\nmorte, couchée\nSource : contact, rencontre", StringComparison.Ordinal) && n2Gone,
            $"essai 3, relecture : N2, corps caché, absente au pas 1, montrée au pas 2 (rencontre en translation, contact ; étiquette « {metDetail.Replace('\n', ' ')} »), retirée au pas 3, où H4 reçoit la source contact");
        check(!scene.Replaying && corpseWalk.Message == CorpseMessage && scene.LastResult == CorpseMessage && scene.Journal[^1] == CorpseMessage
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != n2)
            && IsAt(scene, p2, new GridPosition(4, 4), Direction.E, 8, 92) && scene.Interface.ResourcesText == "TU 8 / 24\nÉnergie 92 / 100"
            && scene.EventsText == "Événements de l'ordre de P2 :\nPas 2 : N2 rencontrée (translation).\nPas 3 : N2 n'est plus visible.",
            $"essai 3, état final : P2 en (4,4), 8 / 24 TU, 92 / 100 d'énergie ; N2 n'est plus dessinée ; bandeau d'événements et journal : messages du moteur ({CorpseMessage})");
        revealed.Add("N2");
        CheckNoLeak("après l'essai 3");

        // Essai 3, variante en deux ordres : arrêt sur le corps, visible au contact, à travers la fin de tour ; départ.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai3-variante-touche-r");
        ResetRevealed();
        await Select(scene, p2, "i3-essai3-variante-p2");
        WalkResult stopWalk = await Order(scene, p2, new GridPosition(2, 4), "i3-essai3-variante-pas-1");
        scene.AdvanceReplay();
        await settle("i3-essai3-variante-pas-2-n2-rencontree");
        CheckFrame(scene, stopWalk, 1, "essai 3 (variante)", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(1, 4), new GridPosition(2, 4))]);
        BattleState stopState = scene.State;
        int stopJournal = scene.Journal.Count;
        Click(root, scene.Interface.EndTurnButton.GetGlobalRect().GetCenter());
        await settle("i3-essai3-variante-bouton-fin-de-tour-pendant-relecture");
        check(!scene.Replaying && ReferenceEquals(scene.State, stopState) && scene.State.Turn == 1 && scene.Journal.Count == stopJournal + 1
            && scene.Journal[^1] == stopWalk.Message
            && scene.EventsText == "Relecture terminée : commande « Fin de tour » non exécutée.\nÉvénements de l'ordre de P2 :\nPas 2 : N2 rencontrée (translation).",
            "essai 3 (variante) : clic sur le bouton Fin de tour pendant la relecture : la relecture se termine ; aucune fin de phase n'est envoyée au moteur (tour 1, seul le compte rendu de l'ordre entre au journal)");
        Move(root, Aim(scene, new GridPosition(2, 4)));
        await settle("i3-essai3-variante-n2-contact");
        check(Known(scene.View.Units) == "H2[Contact] H4[Declared] N2[Contact]" && scene.DrawnUnits.Any(unit => unit.Id == n2)
            && scene.LastResult == stopWalk.Message && stopWalk.Message.EndsWith(" Pas 2 : N2 rencontrée (translation).", StringComparison.Ordinal)
            && scene.HoverDetailText.Contains("N2 — Neutre\nmorte, couchée\nSource : contact", StringComparison.Ordinal)
            && !scene.HoverDetailText.Contains("rencontre", StringComparison.Ordinal),
            $"essai 3 (variante) : P2 → (2,4), arrêt sur le corps : N2 reste dessinée après la relecture, de source contact ({stopWalk.Message})");
        revealed.Add("N2");
        PressKey(root, Key.T, Key.T);
        await settle("i3-essai3-variante-fin-de-tour");
        check(scene.State.Turn == 2 && Known(scene.View.Units) == "H2[Contact] H4[Declared] N2[Contact]" && scene.DrawnUnits.Any(unit => unit.Id == n2) && scene.Selected == p2,
            "essai 3 (variante) : touche T : tour 2 ; N2 reste dessinée, de source contact, P2 toujours sélectionnée");
        WalkResult leaveWalk = await Order(scene, p2, new GridPosition(4, 4), "i3-essai3-variante-depart-pas-1");
        CheckFrame(scene, leaveWalk, 0, "essai 3 (variante, départ)", []);
        scene.FinishReplay();
        await settle("i3-essai3-variante-depart");
        const string LeaveMessage = "P2 : Destination (4,4) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 1 : N2 n'est plus visible.";
        check(!scene.Replaying && scene.LastResult == LeaveMessage && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != n2),
            $"essai 3 (variante) : P2 → (4,4) : N2 disparaît au pas 1, sans marque ; fin forcée de la relecture : état final ({LeaveMessage})");
        await Unturn(scene, "i3-essai3-variante-vue-retour");
        CheckNoLeak("après la variante de l'essai 3");

        // Essai 4, adapté au lot 1T (M7-C07) : P4 longe H2, déjà connue par le contact au repos de P3, qui la maintient à
        // chaque pas : ni rencontre ni disparition ; puis départ de P3, H2 disparaît. La rencontre longée de l'ancien
        // essai 4 se joue après l'essai 8, P3 écartée, à horloge réelle.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai4-touche-r");
        ResetRevealed();
        await Select(scene, p4, "i3-essai4-p4");
        WalkResult skirtWalk = await Order(scene, p4, new GridPosition(9, 3), "i3-essai4-pas-1");
        for (int index = 0; index < skirtWalk.Steps.Count; index++)
        {
            if (index > 0)
            {
                scene.AdvanceReplay();
                await settle($"i3-essai4-pas-{index + 1}");
            }

            CheckFrame(scene, skirtWalk, index, "essai 4 (H2 maintenue par P3)", []);
        }

        scene.AdvanceReplay();
        await settle("i3-essai4-h2-maintenue");
        const string SkirtMessage = "P4 : Destination (9,3) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie.";
        check(!scene.Replaying && skirtWalk.Message == SkirtMessage && scene.LastResult == SkirtMessage && scene.Journal[^1] == SkirtMessage
            && skirtWalk.Order!.Path!.Steps.SequenceEqual([Direction.E, Direction.E, Direction.E, Direction.E])
            && skirtWalk.Steps.All(step => step.Encountered.Count == 0 && step.Disappeared.Count == 0 && Known(step.View.Units) == "H2[Contact] H4[Declared]")
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.Any(unit => unit.Id == h2)
            && IsAt(scene, p4, new GridPosition(9, 3), Direction.E, 44, 92) && scene.EventsText.Length == 0,
            $"essai 4 : P4 → (9,3) par E, E, E, E, le long de H2, connue par contact et maintenue par P3 à chaque pas : ni rencontre ni disparition, H2 dessinée à chaque pas et après la relecture, de source contact ; P4 : 44 TU, 92 d'énergie ; bandeau d'événements masqué ({SkirtMessage})");
        await Select(scene, p3, "i3-essai4-p3");
        WalkResult awayWalk = await Order(scene, p3, new GridPosition(7, 6), "i3-essai4-p3-pas-1");
        CheckFrame(scene, awayWalk, 0, "essai 4 (départ de P3)", []);
        WalkResult? walkDuring = scene.LastWalk;
        int journalAway = scene.Journal.Count;
        BattleState stateAway = scene.State;
        GridPosition green = scene.Zone!.Cells[0];
        Click(root, Aim(scene, green));
        await settle("i3-essai4-clic-pendant-relecture");
        check(!scene.Replaying && ReferenceEquals(scene.LastWalk, walkDuring) && ReferenceEquals(scene.State, stateAway) && scene.Journal.Count == journalAway + 1
            && scene.Journal[^1] == awayWalk.Message && scene.Selected == p3,
            $"essai 4 : clic gauche sur une case de la zone ({green}) pendant la relecture : la relecture se termine ; aucun ordre n'est envoyé au moteur (seul le compte rendu de l'ordre rejoué entre au journal)");
        const string AwayMessage = "P3 : Destination (7,6) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 n'est plus visible.";
        check(scene.LastResult == AwayMessage && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != h2)
            && scene.EventsText == "Relecture terminée : clic non exécuté.\nÉvénements de l'ordre de P3 :\nPas 1 : H2 n'est plus visible.",
            $"essai 4 : P3 → (7,6) : H2, qu'aucune unité du Joueur ne touche plus, disparaît, sans marque ({AwayMessage})");
        CheckNoLeak("après l'essai 4");

        // Essai 5 : approche sans rencontre, en diagonale, puis contact frontal à l'arrivée. Adapté au lot 1T (M7-C07) :
        // P3 s'écarte d'abord vers (7,6), sans quoi H2, au contact au repos de P3, serait connue et ne pourrait plus être
        // rencontrée (fin forcée de la relecture ; l'ordre de P3 est vérifié contre le moteur, comme chaque ordre).
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai5-touche-r");
        ResetRevealed();
        await Select(scene, p3, "i3-essai5-p3");
        await Order(scene, p3, new GridPosition(7, 6), "i3-essai5-p3-ecartee-pas-1");
        scene.FinishReplay();
        await settle("i3-essai5-p3-ecartee");
        await Select(scene, p4, "i3-essai5-p4");
        WalkResult approachWalk = await Order(scene, p4, new GridPosition(7, 2), "i3-essai5-approche-pas-1");
        CheckFrame(scene, approachWalk, 0, "essai 5 (approche)", []);
        bool diagonalTrace = scene.ReplayTrace.SequenceEqual([new GridPosition(5, 3), new GridPosition(6, 3), new GridPosition(6, 2)]);
        scene.AdvanceReplay();
        await settle("i3-essai5-approche-pas-2");
        CheckFrame(scene, approachWalk, 1, "essai 5 (approche)", []);
        scene.AdvanceReplay();
        await settle("i3-essai5-approche");
        check(diagonalTrace && scene.Trace.SequenceEqual([new GridPosition(5, 3), new GridPosition(6, 3), new GridPosition(6, 2), new GridPosition(7, 2)])
            && approachWalk.Message == "P4 : Destination (7,2) atteinte. Pas exécutés : 2 ; coût : 10 TU, 5 d'énergie."
            && scene.LastResult == approachWalk.Message && scene.EventsText.Length == 0 && Known(scene.View.Units) == "H4[Declared]"
            && IsAt(scene, p4, new GridPosition(7, 2), Direction.E, 50, 95),
            $"essai 5 : P3 écartée vers (7,6) (H2 n'est plus connue) ; P4 → (7,2) par NE (passage E : trace de la relecture au pas 1 par (6,3) jusqu'à (6,2)) puis E, sans rencontre ; trace finale (5,3) (6,3) (6,2) (7,2) ; bandeau d'événements masqué ({approachWalk.Message})");
        WalkResult frontWalk = await Order(scene, p4, new GridPosition(7, 3), "i3-essai5-contact-frontal-pas-1");
        CheckFrame(scene, frontWalk, 0, "essai 5 (contact frontal)", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(7, 2), new GridPosition(7, 3))]);
        scene.AdvanceReplay();
        await settle("i3-essai5-contact-frontal");
        const string FrontMessage = "P4 : Destination (7,3) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 rencontrée (translation).";
        check(!scene.Replaying && scene.LastResult == FrontMessage && frontWalk.Steps[0].Outcome.Rotation == RotationSense.Clockwise
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.Any(unit => unit.Id == h2)
            && IsAt(scene, p4, new GridPosition(7, 3), Direction.S, 46, 93),
            $"essai 5 : P4 → (7,3), rotation horaire de E à S puis translation : H2 rencontrée à l'arrivée, maintenue au contact ({FrontMessage})");
        CheckNoLeak("après l'essai 5");

        // Essai 6 : pas diagonal aux deux branches bloquées ; seule la première portion bloquée révèle.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai6-touche-r");
        ResetRevealed();
        await Select(scene, p2, "i3-essai6-p2");
        BattleState beforeDiagonal = scene.State;
        int journalDiagonal = scene.Journal.Count;
        WalkResult firstBranch = await Order(scene, p2, new GridPosition(1, 3), "i3-essai6-premiere-branche-pas-1");
        CheckFrame(scene, firstBranch, 0, "essai 6", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(0, 4), new GridPosition(0, 3))]);
        scene.AdvanceReplay();
        await settle("i3-essai6-premiere-branche");
        check(!scene.Replaying && firstBranch.Steps[0].Passage == Direction.N && firstBranch.Steps[0].Outcome.Refusal == StepRefusal.NoPracticablePassage
            && firstBranch.Message.EndsWith(" Pas 1 : H3 révélée par blocage (première branche).", StringComparison.Ordinal)
            && scene.LastResult == firstBranch.Message && !ReferenceEquals(scene.State, beforeDiagonal) && scene.Journal.Count == journalDiagonal + 1
            && Known(scene.View.Units) == "H2[Contact] H3[Obstruction] H4[Declared]" && IsAt(scene, p2, new GridPosition(0, 4), Direction.E, 24, 100)
            && scene.Trace.Count == 0
            && scene.EventsText == "Déplacement interrompu au pas 1 : Pas NE refusé : aucun des deux passages orthogonaux n'est praticable.\n"
                + "Ressources restantes de P2 : 24 / 24 TU, 100 / 100 d'énergie.\nPas 1 : H3 révélée par blocage (première branche).",
            $"essai 6 : P2 → (1,3), pas NE par le passage N retenu, refusé : H3, qui bloque la première branche, est révélée, N1 non ; P2 immobile, 24 TU, 100 d'énergie ; bandeau « Déplacement interrompu au pas 1 : … » ({firstBranch.Message})");
        revealed.Add("H3");
        CheckNoLeak("après le premier ordre de l'essai 6");
        WalkResult secondBranch = await Order(scene, p2, new GridPosition(1, 3), "i3-essai6-seconde-branche-pas-1");
        CheckFrame(scene, secondBranch, 0, "essai 6 (nouvel ordre)", [new PortionMark(StepPortion.SecondTranslation, new GridPosition(1, 4), new GridPosition(1, 3))]);
        scene.AdvanceReplay();
        await settle("i3-essai6-seconde-branche");
        check(!scene.Replaying && secondBranch.Steps[0].Passage == Direction.E
            && scene.LastResult == secondBranch.Message && secondBranch.Message.EndsWith(" Pas 1 : N1 révélée par blocage (seconde branche).", StringComparison.Ordinal)
            && Known(scene.View.Units) == "H2[Contact] H3[Obstruction] H4[Declared] N1[Obstruction]",
            $"essai 6 : même ordre, replanifié avec H3 connue : passage E retenu ; N1, qui bloque la seconde branche, est révélée à son tour ({secondBranch.Message})");
        revealed.Add("N1");
        await Unturn(scene, "i3-essai6-vue-retour");
        CheckNoLeak("après l'essai 6");

        // Essai 7 : ordres refusés sans pas ; rien n'est révélé, rien n'est rejoué.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai7-touche-r");
        ResetRevealed();
        await Select(scene, p2, "i3-essai7-p2");
        BattleState beforeRefusals = scene.State;
        WalkResult farWalk = await Order(scene, p2, new GridPosition(9, 4), "i3-essai7-refus-hors-zone");
        check(farWalk.Refusal == BattleCommandRefusal.DestinationOutsideZone
            && scene.LastResult == "Ordre de marche de P2 vers (9,4) refusé : destination hors de la zone atteignable."
            && !scene.Replaying && ReferenceEquals(scene.State, beforeRefusals) && scene.EventsText.Length == 0 && Ids(scene.DrawnUnits) == "H2 H4 P1 P2 P3 P4 P5",
            $"essai 7 : P2 → (9,4), trop loin pour ses 24 TU : refusé, rien n'est rejoué ni révélé ({scene.LastResult})");
        await Select(scene, p5, "i3-essai7-p5");
        WalkResult kneelingWalk = await Order(scene, p5, new GridPosition(0, 1), "i3-essai7-refus-posture");
        check(kneelingWalk.Refusal == BattleCommandRefusal.NotStanding
            && scene.LastResult == "Ordre de marche de P5 vers (0,1) refusé : posture non debout."
            && !scene.Replaying && ReferenceEquals(scene.State, beforeRefusals) && scene.EventsText.Length == 0 && Ids(scene.DrawnUnits) == "H2 H4 P1 P2 P3 P4 P5"
            && scene.Preview is null && scene.PreviewText.Length == 0,
            $"essai 7 : P5, agenouillé, sans barème de marche basse dans son profil (touche 7), voisin de H3 cachée : ordre refusé NotStanding, pas d'aperçu, rien n'est rejoué ni révélé ({scene.LastResult})");
        CheckNoLeak("après l'essai 7");

        // Essai 8, adapté au lot 1T (M7-C07) : P3 touche H2 au repos dès la création ; H2 est connue par contact dès le
        // départ, dessinée, de source contact (avant : cachée). Le pas S de P3 vers (7,6) ne révèle rien, et fait
        // disparaître H2, que plus aucune unité du Joueur ne touche (avant : ce pas ne changeait rien).
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai8-touche-r");
        ResetRevealed();
        KnownUnit h2Known = scene.View.Units.Single(unit => unit.Id == h2);
        Vector2? onH2 = PointOnVolume(scene, h2Known, h2Known.HeightMm, point => scene.PickedUnitAt(point)?.Id == h2);
        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        if (onH2 is Vector2 h2Point)
        {
            Move(root, h2Point);
        }

        await settle("i3-essai8-h2-connue-par-contact");
        string h2AtStart = scene.HoverDetailText;
        bool contactAtStart = onH2 is not null && scene.Hovered == h2Cell && scene.DrawnUnits.Any(unit => unit.Id == h2)
            && h2Known.Bases.SequenceEqual([KnowledgeBasis.Contact]);
        await Select(scene, p3, "i3-essai8-p3");
        WalkResult stillWalk = await Order(scene, p3, new GridPosition(7, 6), "i3-essai8-pas-1");
        CheckFrame(scene, stillWalk, 0, "essai 8", []);
        scene.AdvanceReplay();
        await settle("i3-essai8-depart-de-p3");
        const string StillMessage = "P3 : Destination (7,6) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 n'est plus visible.";
        Move(root, Aim(scene, h2Cell));
        await settle("i3-essai8-ancienne-case-h2");
        check(contactAtStart && h2AtStart == "H2 — Hostile\nconsciente apte, debout\nSource : contact"
            && !scene.Replaying && scene.LastResult == StillMessage && stillWalk.Steps[0].Encountered.Count == 0 && stillWalk.Steps[0].Disappeared.SequenceEqual([h2])
            && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != h2)
            && scene.EventsText == "Événements de l'ordre de P3 :\nPas 1 : H2 n'est plus visible."
            && scene.Hovered == h2Cell && scene.HoverDetailText.Length == 0
            && BattleRules.CheckSelection(scene.State, h2).Refusal == BattleCommandRefusal.UnknownUnit,
            $"essai 8 : P3 touche H2 au repos dès la création : H2 dessinée au départ, de source contact (survol « {h2AtStart.Replace('\n', ' ')} ») ; pas S de P3 vers (7,6) : aucune rencontre ; H2, que plus aucune unité du Joueur ne touche, disparaît, sans marque ; survol de sa case {h2Cell} : sol, sans étiquette ; le moteur la traite de nouveau comme inconnue ({StillMessage})");
        CheckNoLeak("après l'essai 8");

        // Essai 4, rencontre longée (couverture de l'ancien essai 4, conservée comme dans les tests de la simulation) :
        // depuis l'état de l'essai 8, P3 écartée, P4 → (9,3) à horloge réelle (mesure de la durée). H2, de nouveau
        // inconnue, est rencontrée au pas 2 pendant la translation, puis disparaît au pas 3, faute de second soldat.
        await Select(scene, p4, "i3-essai4-rencontre-p4");
        BattleState skirtInput = scene.State;
        var engineWatch = Stopwatch.StartNew();
        WalkResult aloneWalk = BattleRules.OrderWalk(skirtInput, p4, new GridPosition(9, 3));
        double engineMs = engineWatch.Elapsed.TotalMilliseconds;
        Vector2 skirtPoint = Aim(scene, new GridPosition(9, 3));
        scene.ReplayClockRunning = true;
        var watch = Stopwatch.StartNew();
        Click(root, skirtPoint);
        double clickMs = watch.Elapsed.TotalMilliseconds;
        var samples = new List<(int Step, bool H2Shown)>();
        while (scene.Replaying && watch.Elapsed.TotalSeconds < 10)
        {
            samples.Add((scene.ReplayStep!.Value, scene.DisplayedUnits.Any(unit => unit.Id == h2)));
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        double totalMs = watch.Elapsed.TotalMilliseconds;
        scene.ReplayClockRunning = false;
        int skirtSteps = aloneWalk.Steps.Count;
        double replayMs = totalMs - clickMs;
        GD.Print($"SMOKE INFO : ordre de P4 vers (9,3) avec rencontre, disparition et relecture ({skirtSteps} pas de {BattleScene.ReplayStepSeconds * 1000:0} ms) : ordre seul au moteur (hors interface, appel de contrôle) {engineMs:0} ms ; clic traité par l'interface (ordre du moteur, zone, affichage) en {clickMs:0} ms ; relecture achevée seule {replayMs:0} ms plus tard ; total {totalMs:0} ms ; {samples.Count} images échantillonnées");
        check(!scene.Replaying && skirtSteps == 4 && samples.Count > 0
            && samples.Select(sample => sample.Step).Distinct().Order().SequenceEqual(Enumerable.Range(0, skirtSteps))
            && samples.Zip(samples.Skip(1)).All(pair => pair.Second.Step >= pair.First.Step)
            && samples.All(sample => sample.H2Shown == (sample.Step == 1))
            && replayMs >= (skirtSteps * BattleScene.ReplayStepSeconds * 1000) - 50 && replayMs < (skirtSteps * BattleScene.ReplayStepSeconds * 1000) + 3000,
            $"essai 4 (rencontre longée, P3 écartée), relecture à horloge réelle : les {skirtSteps} pas de P4 vers (9,3) montrés dans l'ordre, chacun pendant au moins une image ; H2 montrée au seul pas 2 ; relecture achevée d'elle-même, en au moins {skirtSteps} × {BattleScene.ReplayStepSeconds * 1000:0} ms et sans retard de plus de 3 s");
        await settle("i3-essai4-rencontre-longee");
        const string AloneMessage = "P4 : Destination (9,3) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. Pas 2 : H2 rencontrée (translation). Pas 3 : H2 n'est plus visible.";
        check(aloneWalk.Message == AloneMessage && scene.LastResult == AloneMessage && Known(scene.View.Units) == "H4[Declared]"
            && scene.DrawnUnits.All(unit => unit.Id != h2) && IsAt(scene, p4, new GridPosition(9, 3), Direction.E, 44, 92)
            && aloneWalk.Order!.Path!.Steps.SequenceEqual([Direction.E, Direction.E, Direction.E, Direction.E])
            && aloneWalk.Steps[1].Encountered is [{ Portion: StepPortion.FirstTranslation }] && aloneWalk.Steps[2].Disappeared.SequenceEqual([h2])
            && aloneWalk.Steps.Select(step => Known(step.View.Units)).SequenceEqual(["H4[Declared]", "H2[Contact] H4[Declared]", "H4[Declared]", "H4[Declared]"])
            && scene.EventsText == "Événements de l'ordre de P4 :\nPas 2 : H2 rencontrée (translation).\nPas 3 : H2 n'est plus visible.",
            $"essai 4 (rencontre longée, P3 écartée) : P4 → (9,3), H2 rencontrée au pas 2 (translation), connue par contact en (7,3), puis disparue au pas 3, faute de second soldat ; P4 : 44 TU, 92 d'énergie ; bandeau d'événements : rencontre et disparition ({AloneMessage})");
        CheckNoLeak("après la rencontre longée de l'essai 4");

        await Unturn(scene, "i3-vue-retour-final");

        // Touche Échap : retour au prototype.
        PressKey(root, Key.Escape, Key.Escape);
        await settle("i3-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 }, $"touche Échap depuis la bataille à unités cachées : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");

        // Retour de la vue à son orientation d'origine (touche E, autant de fois que Q a été pressée par Order), hors relecture.
        async Task Unturn(BattleScene battle, string capture)
        {
            if (viewTurns == 0)
            {
                return;
            }

            if (battle.Replaying)
            {
                throw new InvalidOperationException("Retour de la vue demandé pendant une relecture.");
            }

            for (; viewTurns > 0; viewTurns--)
            {
                PressKey(root, Key.E, Key.E);
            }

            await settle(capture);
            if (battle.Projection.Rotation != 0)
            {
                throw new InvalidOperationException($"Orientation {battle.Projection.Rotation} après le retour de la vue, 0 attendue.");
            }
        }

        // Sélection d'une unité du Joueur par un clic sur sa case, visée dans la vue courante.
        async Task Select(BattleScene battle, UnitId id, string capture)
        {
            BattleState input = battle.State;
            KnownUnit unit = battle.View.Units.Single(known => known.Id == id);
            Click(root, Aim(battle, unit.Position));
            await settle(capture);
            if (battle.Selected != id || !ReferenceEquals(battle.State, input))
            {
                throw new InvalidOperationException($"Sélection de {id} attendue : {battle.LastResult}");
            }
        }

        // Ordre de marche par un clic sur la case visée ; rend le résultat attendu du moteur sur l'état d'avant le clic et
        // vérifie qu'il est appliqué : état, message, et relecture commencée au premier pas s'il en exécute au moins un.
        async Task<WalkResult> Order(BattleScene battle, UnitId walker, GridPosition destination, string capture)
        {
            // Une case que des silhouettes couvrent entièrement se vise en tournant la vue (Q), hors relecture ; la vue est
            // ramenée à son orientation d'origine par Unturn, une fois la relecture terminée.
            int turns = 0;
            while (!battle.Replaying && TryAim(battle, destination) is null && turns < ViewProjection.Orientations - 1)
            {
                PressKey(root, Key.Q, Key.Q);
                turns++;
                viewTurns++;
                await settle($"{capture}-vue-q{turns}");
            }

            WalkResult expected = BattleRules.OrderWalk(battle.State, walker, destination);
            Click(root, Aim(battle, destination));
            await settle(capture);
            bool replayed = expected.Steps.Count > 0;
            if (battle.LastResult != expected.Message || battle.Replaying != replayed || (replayed && battle.ReplayStep != 0)
                || !battle.State.ViewOf(Side.Player).Units.SequenceEqual(expected.State.ViewOf(Side.Player).Units, KnownUnitComparer.Instance))
            {
                throw new InvalidOperationException($"Ordre de {walker} vers {destination} : résultat du moteur non appliqué ({battle.LastResult}).");
            }

            return expected;
        }

        // Image de relecture du pas « index » : unités montrées (vue du Joueur après le pas, plus les rencontrées du pas,
        // de source « rencontre »), unités dessinées, position et face du marcheur, ressources du bandeau, bandeau
        // d'événements (titre et message du moteur pour ce pas), portions marquées au sol.
        void CheckFrame(BattleScene battle, WalkResult expected, int index, string label, PortionMark[] portions)
        {
            WalkStepReport step = expected.Steps[index];
            string ids = Ids(step.View.Units.Concat(step.Encountered.Select(met => met.Unit)).DistinctBy(unit => unit.Id));
            KnownUnit walker = step.View.Units.Single(unit => unit.Id == expected.Unit);
            UnitResources left = walker.Resources!;
            KnownUnit? shown = battle.DisplayedUnits.FirstOrDefault(unit => unit.Id == expected.Unit);
            int planned = expected.Order!.Path!.Steps.Count;
            check(battle.Replaying && battle.ReplayStep == index && Ids(battle.DisplayedUnits) == ids && Ids(battle.DrawnUnits) == ids
                && shown is not null && shown.Position == walker.Position && shown.Orientation == walker.Orientation
                && (battle.ReplayTrace.Count == 0 ? expected.Steps.Take(index + 1).All(done => !done.Outcome.Accepted) : battle.ReplayTrace[^1] == walker.Position)
                && battle.Interface.ResourcesText == $"TU {left.Tu} / {left.MaxTu}\nÉnergie {left.Energy} / {left.MaxEnergy}"
                && battle.EventsText == $"Relecture de l'ordre de {expected.Unit} : pas {index + 1} sur {planned}\n{string.Join("\n", [step.Outcome.Message, .. step.Events])}\nClic ou Échap : fin de la relecture. Autre touche : fin, puis commande."
                && battle.MessageText == $"Ordre de marche de {expected.Unit} vers {expected.Destination} : relecture pas à pas."
                && (battle.Journal.Count == 0 || battle.Journal[^1] != expected.Message) && !battle.JournalText.Contains(expected.Message, StringComparison.Ordinal)
                && battle.ReplayPortions.SequenceEqual(portions)
                && step.Encountered.All(met => battle.DisplayedUnits.Single(unit => unit.Id == met.Unit.Id).Bases.Contains(KnowledgeBasis.Encounter)),
                $"{label}, relecture du pas {index + 1} sur {planned} : {walker.Id} en {walker.Position}, face {walker.Orientation} (trace de la relecture jusqu'à cette case, s'il a déjà bougé), {left.Tu} TU et {left.Energy} d'énergie au bandeau ; unités montrées et dessinées : {ids} ; portions marquées : {(portions.Length == 0 ? "aucune" : string.Join(", ", portions.Select(mark => $"{mark.Portion} {mark.From} → {mark.To}")))} ; bandeau d'événements : « {step.Message} » ; message : annonce de la relecture, compte rendu du moteur ni affiché ni au journal avant la fin");
        }
    }

    /// <summary>
    /// Curseur tactique et stabilité du ciblage (correctif ergonomique du lot 1S), après tous les contrôles antérieurs,
    /// inchangés et dans le même ordre. Une sonde balaie le pointeur pixel par pixel dans les batailles des touches 5, 8
    /// et 9, aux quatre orientations : la règle à trois niveaux point par point (balayage géométrique, zoom de départ),
    /// puis la case survolée par la scène sous un pointeur hésitant (avance de 3 px, recul de 2 px) autour de chaque unité,
    /// avec quelques clics au même point. Chaque point du pointeur hésitant est jugé contre la règle au point même : sur
    /// une silhouette, la case survolée doit être exactement celle de la règle (niveau, puis l'unité dessinée le plus
    /// devant) ; au-dessus du sol nu, celle de la règle au point même ou à 3 px, sans rupture de la tolérance (case montrée
    /// lâchée alors que la règle la donne encore à 3 px) ; nulle part d'inversion de niveau. La sonde compte les
    /// allers-retours A → B → A, en séparant ceux que la règle impose (bascules sur une silhouette : d'une silhouette à
    /// l'autre, ou entrée dans une silhouette) de ceux qui restent interdits (deux bascules au-dessus du sol nu, ou une
    /// rupture de la tolérance), et liste les cibles des premiers. Suivent des contrôles ciblés : projection inverse ;
    /// survol relu sous un pointeur immobile (vue, glissé, relecture) ; frontières (deux cases du sol, sol et silhouette,
    /// bord de la carte) aux quatre orientations et à deux zooms, avec un clic dans la bande de tolérance ; règle à trois
    /// niveaux contre la tolérance (cas H1/sol et P6/H1 du relecteur ; deux soldats qui se recouvrent, P2/P3 et P5/P6) ;
    /// relecture ; coordonnées et curseur réellement peint ; sélection et ciblage, par les couleurs réellement peintes ;
    /// non-fuite du curseur à l'emplacement d'une unité cachée ; mention du scénario technique.
    /// </summary>
    private static async Task CursorAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var cursorWatch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("curseur-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        // Mention du scénario technique : touche 9 seulement, à l'annonce du chargement et de R, et sur le plateau.
        string note = BattleScenarios.Note(BattleScenarios.Hidden);
        bool mainQuiet = scene.NoteText.Length == 0 && !scene.LastResult.Contains("Scénario technique", StringComparison.Ordinal);
        PressKey(root, Key.Key8, Key.Key8);
        await settle("curseur-note-touche-8");
        bool walkQuiet = scene.NoteText.Length == 0 && !scene.LastResult.Contains("Scénario technique", StringComparison.Ordinal);
        PressKey(root, Key.Key9, Key.Key9);
        await settle("curseur-note-touche-9");
        bool announced = scene.LastResult.StartsWith($"Bataille à unités cachées chargée (touche 9). {note}. ", StringComparison.Ordinal);
        bool painted = scene.NoteText == note;
        PressKey(root, Key.R, Key.R);
        await settle("curseur-note-touche-r");
        check(mainQuiet && walkQuiet && announced && painted && note.Contains("perception physique seule, sans vision", StringComparison.Ordinal)
            && scene.LastResult.StartsWith($"Bataille à unités cachées réinitialisée (touche R). {note}. ", StringComparison.Ordinal) && scene.NoteText == note,
            $"touche 9 : « {note} », à l'annonce du chargement et de R, et en haut à droite du plateau ; rien de tel aux touches 5 et 8");

        // Projection inverse : chaque point de l'écran revient sur lui-même, et sa case contient son point du sol.
        var inverseWatch = Stopwatch.StartNew();
        float worstReturn = 0f;
        int outside = 0;
        int sampled = 0;
        for (int rotation = 0; rotation < ViewProjection.Orientations; rotation++)
        {
            foreach (int notches in new[] { 0, 3 })
            {
                PressKey(root, Key.Home, Key.Home);
                for (int notch = 0; notch < notches; notch++)
                {
                    Wheel(root, scene.BoardArea.GetCenter(), MouseButton.WheelUp);
                }

                Rect2 bounds = MapScreenBounds(scene).Intersection(scene.BoardArea);
                for (float y = bounds.Position.Y; y < bounds.End.Y; y += 7.3f)
                {
                    for (float x = bounds.Position.X; x < bounds.End.X; x += 7.3f)
                    {
                        var point = new Vector2(x, y);
                        Vector2 ground = scene.Projection.GroundAt(point);
                        worstReturn = Mathf.Max(worstReturn, scene.Projection.Project(ground).DistanceTo(point));
                        GridPosition cell = scene.Projection.CellAt(point);
                        float width = scene.Projection.CellWidthMm;
                        if (ground.X < (cell.Column * width) - 0.01f || ground.X > ((cell.Column + 1) * width) + 0.01f
                            || ground.Y < (cell.Row * width) - 0.01f || ground.Y > ((cell.Row + 1) * width) + 0.01f)
                        {
                            outside++;
                        }

                        sampled++;
                    }
                }
            }

            PressKey(root, Key.Q, Key.Q);
        }

        PressKey(root, Key.Home, Key.Home);
        inverseWatch.Stop();
        check(sampled > 10000 && worstReturn < 0.01f && outside == 0,
            $"projection inverse exacte : {sampled} points de l'écran, 4 orientations, 2 zooms ; chacun revient sur lui-même à {worstReturn:0.0000} px près, et sa case contient son point du sol ({outside} exception)");

        // Sonde : règle à trois niveaux point par point, puis survol de la scène sous un pointeur hésitant, jugé point par
        // point contre la règle au point même.
        var geometryWatch = new Stopwatch();
        var hesitantWatch = new Stopwatch();
        var geometry = new CursorTally();
        var hesitant = new CursorTally();
        var clicks = new CursorTally();
        foreach (int key in new[] { BattleScenarios.Main, BattleScenarios.Walk, BattleScenarios.Hidden })
        {
            PressKey(root, Key.Key0 + key, Key.Key0 + key);
            await settle($"curseur-sonde-{key}");
            scene.ReplayClockRunning = false;
            for (int rotation = 0; rotation < ViewProjection.Orientations; rotation++)
            {
                foreach (int notches in rotation == 0 ? ProbeZoomsAtStart : ProbeZooms)
                {
                    PressKey(root, Key.Home, Key.Home);
                    for (int notch = 0; notch < notches; notch++)
                    {
                        Wheel(root, scene.BoardArea.GetCenter(), MouseButton.WheelUp);
                    }

                    if (notches == 0)
                    {
                        geometryWatch.Start();
                        GeometrySweep(scene, geometry);
                        geometryWatch.Stop();
                    }

                    hesitantWatch.Start();
                    HesitantSweep(root, scene, hesitant, notches == 0 && rotation < 2 ? clicks : null);
                    hesitantWatch.Stop();
                }

                PressKey(root, Key.Q, Key.Q);
            }

            PressKey(root, Key.Home, Key.Home);
        }

        string zooms = $"zoom de départ aux 4 orientations, et {string.Join(" et ", ProbeZoomsAtStart.Where(notches => notches > 0).Select(notches => $"{notches} crans de molette"))} à l'orientation de départ";
        GD.Print($"SMOKE INFO : sonde du curseur, balayage géométrique de la règle à trois niveaux (TargetAt), lignes tous les {GeometrySpacing:0} px, pas de 1 px, touches 5, 8 et 9, 4 orientations, zoom de départ : {geometry.Describe()} ; durée {geometryWatch.Elapsed.TotalSeconds:0.0} s");
        GD.Print($"SMOKE INFO : sonde du curseur, pointeur hésitant (avance de 3 px, recul de 2 px) autour de chaque unité, survol de la scène, touches 5, 8 et 9, {zooms} : {hesitant.Describe()} ; durée {hesitantWatch.Elapsed.TotalSeconds:0.0} s");
        GD.Print($"SMOKE INFO : sonde du curseur, clics : {clicks.Clicks} clics, dont {clicks.RetainedClicks} dans une bande de tolérance, {clicks.ClickMismatches} dont la cible diffère du survol ; projection inverse {inverseWatch.Elapsed.TotalSeconds:0.0} s");
        GD.Print($"SMOKE INFO : sonde du curseur, pointeur hésitant, allers-retours A → B → A imposés par la règle, par scénario et par cibles (cumul des orientations et des zooms) : {hesitant.Pairs()}");
        check(hesitant.Points > 50000 && hesitant.ForbiddenReturns == 0 && hesitant.Breaks == 0 && hesitant.Deviations == 0
            && hesitant.FloorTransitions <= hesitant.MonotoneFloorChanges,
            $"pointeur hésitant (avance de 3 px, recul de 2 px) autour de chaque unité des touches 5, 8 et 9, {zooms}, {hesitant.Points} mouvements : au-dessus du sol nu (aucune silhouette sous le pointeur), la case montrée n'est jamais lâchée tant que la règle la donne à {BattleBoard.RetentionPixels:0} px ({hesitant.Breaks} rupture) ; aucun aller-retour A → B → A interdit (les deux bascules au-dessus du sol nu, ou une rupture) ({hesitant.ForbiddenReturns}) ; {hesitant.FloorTransitions} changements de la case survolée au-dessus du sol nu, pas plus que la règle sur le même trajet sans hésitation ({hesitant.MonotoneFloorChanges}) ; chaque case survolée est celle de la règle à {BattleBoard.RetentionPixels:0} px du pointeur au plus ({hesitant.Deviations} exception) ; restent {hesitant.Imposed} allers-retours imposés par la règle, sur une silhouette ({hesitant.ImposedSameLevel} entre deux silhouettes de même niveau, {hesitant.ImposedOtherLevel} de niveaux différents, {hesitant.ImposedEntry} à l'entrée dans une silhouette), et {hesitant.Transitions.Sum()} changements en tout, contre {hesitant.MonotoneChanges} pour la règle sans hésitation");
        check(hesitant.Judged == hesitant.Points && hesitant.Inversions == 0,
            $"règle à trois niveaux et tolérance, sur les {hesitant.Judged} points du pointeur hésitant : aucun point où le survol, donc le clic, montre une cible d'un niveau inférieur à celui de la cible de la règle au point même (soldat du Joueur ni mort ni inconscient, puis autre unité dessinée, puis sol) ({hesitant.Inversions} inversion)");
        check(hesitant.SilhouettePoints > 10000 && hesitant.SilhouetteMismatches == 0,
            $"règle à trois niveaux au point même sur toute silhouette : sur les {hesitant.SilhouettePoints} points du pointeur hésitant où une silhouette contient le pointeur, la case survolée, donc celle du clic, est exactement celle de la règle au point même (niveau, puis, à niveau égal, l'unité dessinée le plus devant) ; la tolérance ne s'y applique pas ({hesitant.SilhouetteMismatches} écart, exemple : {hesitant.MismatchExample})");
        check(clicks.Clicks >= 20 && clicks.RetainedClicks >= 5 && clicks.ClickMismatches == 0,
            $"survol = cible du clic : {clicks.Clicks} clics au point du survol, dont {clicks.RetainedClicks} dans une bande de tolérance (case survolée gardée, autre que celle de la règle au point même) ; la case visée par le clic est chaque fois la case survolée ({clicks.ClickMismatches} écart)");
        check(geometry.CapturedFitting > 2000 && geometry.CapturedFittingOutsideBox == 0,
            $"boîte du curseur : sur les {geometry.CapturedFitting} points du balayage retenus par la silhouette d'une unité contenue dans sa case, le pointeur est chaque fois dans la boîte filaire du curseur, qui entoure l'unité ({geometry.CapturedFittingOutsideBox} exception) ; unités plus larges que leur case : {geometry.CapturedOutsideBox - geometry.CapturedFittingOutsideBox} points hors de la boîte sur {geometry.Captured - geometry.CapturedFitting}");

        // Pointeur immobile, vue ou unités montrées qui changent : la case survolée est relue sous le pointeur.
        var staleChecks = new List<(string What, bool Fresh)>();
        void Fresh(string what) => staleChecks.Add((what, scene.Pointer is Vector2 pointer && Judge(scene, pointer, scene.Hovered).Faithful));
        PressKey(root, Key.Key8, Key.Key8);
        await settle("curseur-fraicheur-touche-8");
        KnownUnit walker = scene.View.Units.Single(unit => unit.Id == new UnitId("P1"));
        Vector2 head = scene.Projection.Project(scene.Projection.CellCenterMm(walker.Position), walker.HeightMm * 0.95f) + new Vector2(3f, 0f);
        Move(root, head);
        Fresh("survol de la tête de P1");
        Wheel(root, head, MouseButton.WheelUp);
        Fresh("molette");
        PressKey(root, Key.Q, Key.Q);
        Fresh("Q");
        PressKey(root, Key.E, Key.E);
        Fresh("E");
        PressKey(root, Key.Right, Key.Right);
        Fresh("flèche");
        PressKey(root, Key.KpAdd, Key.KpAdd);
        Fresh("+ du pavé");
        Vector2 dragStart = scene.Pointer ?? head;
        GridPosition? beforeDrag = scene.Hovered;
        Drag(root, dragStart, dragStart + new Vector2(37f, 23f));
        Fresh($"glissé du bouton du milieu ({(scene.Hovered == beforeDrag ? "même case" : "autre case")})");
        PressKey(root, Key.Home, Key.Home);
        Fresh("Origine");
        PressKey(root, Key.Key9, Key.Key9);
        await settle("curseur-fraicheur-touche-9");
        scene.ReplayClockRunning = false;
        Click(root, Aim(scene, new GridPosition(1, 1)));
        Click(root, Aim(scene, new GridPosition(6, 1)));
        bool replaying = scene.Replaying;
        Vector2 onPath = scene.Projection.Project(scene.Projection.CellCenterMm(new GridPosition(2, 1)), 1100f);
        Move(root, onPath);
        Fresh("relecture, pas 1");
        scene.AdvanceReplay();
        Fresh("relecture, pas 2");
        scene.AdvanceReplay();
        Fresh("relecture, pas 3");
        scene.AdvanceReplay();
        Fresh("fin de la relecture");
        await settle("curseur-fraicheur-fin");
        check(replaying && !scene.Replaying && staleChecks.All(item => item.Fresh),
            $"pointeur immobile : après chaque changement de vue ou des unités montrées, la case survolée est relue sous le pointeur, fidèle à la règle (exactement la règle au point même sur une silhouette ; ailleurs, à {BattleBoard.RetentionPixels:0} px au plus, sans inversion de niveau) ({string.Join(", ", staleChecks.Select(item => $"{item.What} {(item.Fresh ? "oui" : "NON")}"))})");

        // Frontières, aux quatre orientations et à deux zooms (touche 9, état de départ) : entre deux cases du sol, et entre
        // le sol et la silhouette de P4. Entre deux cases du sol, de même niveau, le survol ne change qu'une fois à l'aller,
        // un peu au-delà de la frontière, et une fois au retour, un peu en deçà. Vers la silhouette de P4, de niveau
        // supérieur au sol, il change dès le premier point dans la silhouette, et au retour un peu en deçà de son bord. Un
        // clic dans la bande de tolérance vise la case survolée.
        PressKey(root, Key.R, Key.R);
        await settle("curseur-frontieres");
        KnownUnit four = scene.View.Units.Single(unit => unit.Id == new UnitId("P4"));
        var floorReport = new List<string>();
        var silhouetteReport = new List<string>();
        bool floorOk = true;
        bool silhouetteOk = true;
        for (int rotation = 0; rotation < ViewProjection.Orientations; rotation++)
        {
            foreach (int notches in new[] { 0, 3 })
            {
                PressKey(root, Key.Home, Key.Home);
                for (int notch = 0; notch < notches; notch++)
                {
                    Wheel(root, scene.BoardArea.GetCenter(), MouseButton.WheelUp);
                }

                Crossing? floor = FloorCrossing(root, scene);
                floorOk &= floor is { Clean: true };
                floorReport.Add(floor?.Text ?? $"orientation {rotation} : aucune frontière dégagée");
                Crossing? body = SilhouetteCrossing(root, scene, four);
                silhouetteOk &= body is { Clean: true };
                silhouetteReport.Add(body?.Text ?? $"orientation {rotation} : aucune frontière dégagée");
            }

            PressKey(root, Key.Q, Key.Q);
        }

        PressKey(root, Key.Home, Key.Home);
        check(floorOk, $"frontière entre deux cases du sol, aux 4 orientations et à 2 zooms : un seul changement à l'aller, du 2e au 6e point au-delà de la frontière, un seul au retour, du 2e au 6e point en deçà ; à chaque pas, règle à {BattleBoard.RetentionPixels:0} px au plus, sans inversion de niveau ({string.Join(" ; ", floorReport)})");
        check(silhouetteOk, $"frontière entre le sol et la silhouette de P4, soldat du Joueur, de niveau supérieur au sol (règle à trois niveaux), aux 4 orientations et à 2 zooms : à l'aller, un seul changement, dès le premier point dans la silhouette (+0 px) ; au retour, un seul, du 2e au 6e point en deçà de son bord ; à chaque pas, la règle au point même dans la silhouette, à {BattleBoard.RetentionPixels:0} px au plus au-dessus du sol nu, sans inversion de niveau ({string.Join(" ; ", silhouetteReport)})");

        // Clic dans la bande de tolérance, au retour de la silhouette de P4 : le survol garde P4, de niveau supérieur au
        // sol que la règle donne au point même ; le clic vise la case survolée et sélectionne P4. Puis, sur une frontière du
        // sol, le clic vise la case survolée, qui reçoit la réponse d'une case vide.
        Crossing? retainedBody = SilhouetteCrossing(root, scene, four, stopBack: true);
        GridPosition? shownBody = scene.Hovered;
        GridPosition? ruleBody = scene.Pointer is Vector2 bodyPoint ? scene.PickAt(bodyPoint) : null;
        Click(root, scene.Pointer ?? Vector2.Zero);
        await settle("curseur-clic-tolerance-p4");
        GridPosition? bodyClickCell = scene.LastClickCell;
        UnitId? bodySelected = scene.Selected;
        bool bodyClick = retainedBody is { Clean: true } && shownBody == four.Position && ruleBody != four.Position
            && bodyClickCell == four.Position && bodySelected == four.Id;
        RightClick(root, scene.Pointer ?? Vector2.Zero);
        Crossing? retainedFloor = FloorCrossing(root, scene, stopForward: true);
        GridPosition? shownFloor = scene.Hovered;
        GridPosition? ruleFloor = scene.Pointer is Vector2 floorPoint ? scene.PickAt(floorPoint) : null;
        Click(root, scene.Pointer ?? Vector2.Zero);
        await settle("curseur-clic-tolerance-sol");
        check(bodyClick && retainedFloor is { Clean: true } && shownFloor is GridPosition kept && ruleFloor != kept
            && scene.LastClickCell == kept && scene.LastResult == $"Aucune unité connue en {kept} : aucune sélection.",
            $"clic dans la bande de tolérance : au retour de la silhouette de P4, survol {shownBody}, règle au point même {ruleBody} (sol), clic sur {bodyClickCell}, sélection {bodySelected?.ToString() ?? "aucune"} ; à l'aller sur une frontière du sol, survol {shownFloor}, règle au point même {ruleFloor}, le clic vise {scene.LastClickCell} ({scene.LastResult})");

        // Règle à trois niveaux contre la tolérance, cas du relecteur (touche 8, orientation de départ). A : P1 sélectionnée,
        // pointeur venu d'une case du sol de sa zone par pas de 2 px, puis 1 px dans la silhouette de H1 : le survol passe
        // sur H1 dès ce pixel, et le clic vise H1, dont la sélection est refusée, sans ordre de marche vers la case du sol.
        // B : sans sélection, pointeur venu de la silhouette de H1, puis 1 px dans celle de P6, soldat du Joueur : le survol
        // passe sur P6, et le clic sélectionne P6.
        PressKey(root, Key.Key8, Key.Key8);
        await settle("curseur-niveaux-touche-8");
        PressKey(root, Key.Home, Key.Home);
        KnownUnit firstSoldier = scene.View.Units.Single(unit => unit.Id == new UnitId("P1"));
        KnownUnit guard = scene.View.Units.Single(unit => unit.Id == H1);
        KnownUnit sixth = scene.View.Units.Single(unit => unit.Id == new UnitId("P6"));
        Click(root, Aim(scene, firstSoldier.Position));
        ReachableZone? reach = scene.Selected == firstSoldier.Id && scene.Zone is { Accepted: true } accepted ? accepted : null;
        Rim? fromFloor = reach is ReachableZone reachable
            ? RimOf(scene, guard, (cell, holder) => holder is null && cell is GridPosition floorCell && floorCell != guard.Position && reachable.Contains(floorCell))
            : null;
        bool floorToGuard = false;
        string floorToGuardText = "aucun bord de la silhouette de H1 bordé par une case du sol de la zone de P1";
        if (fromFloor is Rim a)
        {
            GridPosition? approached = Approach(root, scene, a);
            Move(root, a.Inside);
            GridPosition? entered = scene.Hovered;
            WalkResult? walkBefore = scene.LastWalk;
            Click(root, a.Inside);
            await settle("curseur-niveaux-h1-depuis-le-sol");
            GridPosition stayed = scene.View.Units.Single(unit => unit.Id == firstSoldier.Id).Position;
            bool walked = !ReferenceEquals(walkBefore, scene.LastWalk);
            floorToGuard = approached == a.Cell && entered == guard.Position && scene.PickAt(a.Inside) == guard.Position
                && scene.LastClickCell == guard.Position && !walked && stayed == firstSoldier.Position && scene.Selected == firstSoldier.Id
                && scene.LastResult == "Sélection de H1 refusée : unité d'un autre camp que le Joueur.";
            floorToGuardText = $"P1 sélectionnée en {firstSoldier.Position}, pointeur venu de la case du sol {a.Cell} de sa zone par pas de 2 px (survol {approached?.ToString() ?? "aucun"}), puis 1 px dans la silhouette de H1 en {guard.Position} : survol {entered?.ToString() ?? "aucun"}, clic sur {scene.LastClickCell?.ToString() ?? "aucune case"}, {(walked ? "ORDRE DE MARCHE" : "aucun ordre de marche")}, P1 en {stayed}, sélection {scene.Selected?.ToString() ?? "aucune"}, « {scene.LastResult} »";
        }

        RightClick(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        Rim? fromGuard = RimOf(scene, sixth, (cell, holder) => holder?.Id == guard.Id && cell == guard.Position);
        bool guardToSixth = false;
        string guardToSixthText = "aucun bord de la silhouette de P6 bordé par celle de H1";
        if (fromGuard is Rim b)
        {
            GridPosition? approached = Approach(root, scene, b);
            Move(root, b.Inside);
            GridPosition? entered = scene.Hovered;
            Click(root, b.Inside);
            await settle("curseur-niveaux-p6-depuis-h1");
            guardToSixth = approached == guard.Position && entered == sixth.Position && scene.PickAt(b.Inside) == sixth.Position
                && scene.LastClickCell == sixth.Position && scene.Selected == sixth.Id;
            guardToSixthText = $"sans sélection, pointeur venu de la silhouette de H1 par pas de 2 px (survol {approached?.ToString() ?? "aucun"}), puis 1 px dans celle de P6 en {sixth.Position} : survol {entered?.ToString() ?? "aucun"}, clic sur {scene.LastClickCell?.ToString() ?? "aucune case"}, sélection {scene.Selected?.ToString() ?? "aucune"}, « {scene.LastResult} »";
        }

        RightClick(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        check(floorToGuard && guardToSixth,
            $"règle à trois niveaux et tolérance, cas du relecteur (touche 8, orientation {scene.Projection.Rotation}) : dès que le pointeur est sur une silhouette, le survol est la cible de la règle au point même, jamais une cible de niveau inférieur gardée par la tolérance ; A, sol puis H1 : {floorToGuardText} ; B, H1 puis P6 : {guardToSixthText}");

        // Deux soldats du Joueur qui se recouvrent, de même niveau (contre-relecture, décision M2 §2.2 : à priorité égale,
        // l'unité dessinée le plus devant l'emporte) : touche 5, P2 derrière P3 ; touche 8, P5 derrière P6. Pointeur venu
        // d'ailleurs sur un point où la règle donne l'unité de derrière, puis porté de 3 px sur un pixel commun aux deux
        // silhouettes, où la règle donne l'unité dessinée devant : le survol passe sur celle-ci, et le clic la sélectionne.
        // La tolérance, qui donnerait encore l'unité de derrière à 3 px, ne s'applique pas sur une silhouette.
        var frontReport = new List<string>();
        bool frontOk = true;
        foreach ((int key, string backId, string frontId) in new[] { (BattleScenarios.Main, "P2", "P3"), (BattleScenarios.Walk, "P5", "P6") })
        {
            PressKey(root, Key.Key0 + key, Key.Key0 + key);
            await settle($"curseur-devant-touche-{key}");
            PressKey(root, Key.Home, Key.Home);
            KnownUnit back = scene.View.Units.Single(unit => unit.Id == new UnitId(backId));
            KnownUnit front = scene.View.Units.Single(unit => unit.Id == new UnitId(frontId));
            (Vector2 Q, Vector2 P)? overlap = null;
            int turns = 0;
            for (; turns < ViewProjection.Orientations; turns++)
            {
                overlap = FrontOverlap(scene, back, front);
                if (overlap is not null)
                {
                    break;
                }

                PressKey(root, Key.Q, Key.Q);
            }

            if (overlap is not (Vector2 q, Vector2 p))
            {
                frontOk = false;
                frontReport.Add($"touche {key} : aucun pixel commun aux silhouettes de {backId} et {frontId} où la règle donne {frontId}, à 3 px d'un point où elle donne {backId}");
                continue;
            }

            int rotation = scene.Projection.Rotation;
            bool inFront = DepthOf(scene, front) > DepthOf(scene, back);
            RightClick(root, scene.BoardArea.Position + new Vector2(4f, 4f));
            Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
            Move(root, q);
            GridPosition? atQ = scene.Hovered;
            Move(root, p);
            GridPosition? atP = scene.Hovered;
            (GridPosition? ruleCell, KnownUnit? ruleUnit) = scene.TargetAt(p);
            Click(root, p);
            await settle($"curseur-devant-clic-{key}");
            bool ok = inFront && atQ == back.Position && atP == front.Position && ruleCell == front.Position && ruleUnit?.Id == front.Id
                && scene.LastClickCell == front.Position && scene.Selected == front.Id;
            frontOk &= ok;
            frontReport.Add($"touche {key}, orientation {rotation} : pointeur venu d'ailleurs en {q.Round()} (règle {backId}, survol {atQ?.ToString() ?? "aucun"}), puis porté de 3 px en {p.Round()}, pixel commun aux silhouettes de {backId} et {frontId}, {frontId} dessinée devant ({(inFront ? "oui" : "NON")}) : règle {ruleCell?.ToString() ?? "aucune"} ({ruleUnit?.Id.ToString() ?? "sol"}), survol {atP?.ToString() ?? "aucun"}, clic sur {scene.LastClickCell?.ToString() ?? "aucune case"}, sélection {scene.Selected?.ToString() ?? "aucune"}");
            RightClick(root, scene.BoardArea.Position + new Vector2(4f, 4f));
            for (int turn = turns; turn > 0 && turn < ViewProjection.Orientations; turn++)
            {
                PressKey(root, Key.Q, Key.Q);
            }

            PressKey(root, Key.Home, Key.Home);
        }

        check(frontOk,
            $"règle à trois niveaux au point même, à niveau égal (décision M2 : l'unité dessinée le plus devant l'emporte), deux soldats du Joueur qui se recouvrent ; la case gardée par la tolérance n'est pas montrée sur une silhouette : {string.Join(" ; ", frontReport)}");

        // Bord de la carte (touche 9) : la dernière case reste survolée jusqu'à 3 px au-delà ; au-delà, plus rien, et un
        // clic reçoit « Clic hors de la carte ».
        PressKey(root, Key.Key9, Key.Key9);
        await settle("curseur-bord-touche-9");
        var corner = new GridPosition(scene.View.Map.Columns - 1, 0);
        Vector2 inside = scene.ScreenPointOf(corner);
        Vector2 outward = (inside - scene.ScreenPointOf(new GridPosition(corner.Column - 1, 0))).Normalized();
        int edge = Enumerable.Range(0, 200).First(step => scene.PickAt(inside + (outward * step)) is null);
        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        var edgeSequence = new List<GridPosition?>();
        for (int step = edge - 6; step <= edge + 6; step++)
        {
            Move(root, inside + (outward * step));
            edgeSequence.Add(scene.Hovered);
        }

        bool keptBeyond = edgeSequence[6] == corner && edgeSequence[7] == corner && edgeSequence[12] is null && edgeSequence.Take(6).All(cell => cell == corner);

        // Revenu de l'extérieur à 1 px au-delà du bord : rien n'est gardé, la règle au point même ne donne rien.
        Move(root, inside + (outward * (edge + 1)));
        bool nothingFromOutside = scene.Hovered is null;

        // Parti de l'intérieur, par pas de 1 px, jusqu'à 1 px au-delà du bord : la case reste survolée, et le clic la vise.
        Move(root, inside);
        for (int step = 1; step <= edge + 1; step++)
        {
            Move(root, inside + (outward * step));
        }

        Click(root, inside + (outward * (edge + 1)));
        await settle("curseur-bord-tolerance");
        bool edgeClick = scene.LastClickCell == corner && scene.LastResult == $"Aucune unité connue en {corner} : aucune sélection.";
        string edgeResult = scene.LastResult;
        Vector2 far = inside + (outward * (edge + 12));
        Move(root, far);
        Click(root, far);
        await settle("curseur-bord-hors-carte");
        check(keptBeyond && nothingFromOutside && edgeClick && scene.Hovered is null && scene.LastResult == "Clic hors de la carte : aucune sélection.",
            $"bord de la carte, case {corner} : en sortant, survolée jusqu'à 1 px au-delà du bord au moins, plus rien 6 px au-delà (de 6 px en deçà à 6 px au-delà, pas de 1 px : {string.Join(" ", edgeSequence.Select(cell => cell?.ToString() ?? "rien"))}) ; en revenant de l'extérieur à 1 px au-delà, rien ; un clic 1 px au-delà, en sortant, vise {corner} ({edgeResult}) ; 12 px au-delà, aucun survol et « {scene.LastResult} »");

        // Pendant la relecture (touche 9, essai 1) : hésitation sur le bord de la silhouette de P1 en marche, du côté du
        // sol nu, sans basculement ; à chaque pas rejoué et à la fin, la case survolée est relue ; les coordonnées suivent.
        PressKey(root, Key.R, Key.R);
        await settle("curseur-relecture-touche-r");
        Click(root, Aim(scene, new GridPosition(1, 1)));
        await settle("curseur-relecture-p1");
        Click(root, Aim(scene, new GridPosition(6, 1)));
        await settle("curseur-relecture-pas-1");
        KnownUnit moving = scene.DisplayedUnits.Single(unit => unit.Id == new UnitId("P1"));
        Vector2 torsoAt = scene.Projection.Project(scene.Projection.CellCenterMm(moving.Position), moving.HeightMm * 0.6f);
        int rim = Enumerable.Range(0, 120).First(step => scene.PickAt(torsoAt + new Vector2(step, 0f)) != moving.Position);
        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        for (int step = 0; step <= rim - 2; step++)
        {
            Move(root, torsoAt + new Vector2(step, 0f));
        }

        var replayHover = new List<GridPosition?>();
        for (int wobble = 0; wobble < 12; wobble++)
        {
            Move(root, torsoAt + new Vector2(rim + (wobble % 2 == 0 ? 1f : -2f), 0f));
            replayHover.Add(scene.Hovered);
        }

        bool steady = scene.Replaying && replayHover.All(cell => cell == moving.Position) && scene.PickAt(torsoAt + new Vector2(rim + 1f, 0f)) != moving.Position
            && scene.TargetAt(torsoAt + new Vector2(rim + 1f, 0f)).Unit is null;
        await settle("curseur-relecture-hesitation");
        bool tagDuring = scene.CursorText == moving.Position.ToString();
        var replayFresh = new List<bool>();
        for (int turn = 0; scene.Replaying && turn < 50; turn++)
        {
            scene.AdvanceReplay();
            replayFresh.Add(scene.Pointer is Vector2 replayPointer && Judge(scene, replayPointer, scene.Hovered).Faithful);
        }

        await settle("curseur-relecture-fin");
        check(steady && tagDuring && replayFresh.Count >= 2 && replayFresh.All(fresh => fresh)
            && scene.CursorText == (scene.Hovered?.ToString() ?? string.Empty),
            $"pendant la relecture : hésitation de 1 px au-delà (sol nu) et 2 px en deçà du bord de la silhouette de P1, en marche : le survol reste sur sa case {moving.Position}, coordonnées affichées ; à chaque pas suivant et à la fin, la case survolée est relue sous le pointeur, fidèle à la règle ({replayFresh.Count} pas), coordonnées de la case survolée ({(scene.CursorText.Length == 0 ? "aucune case survolée, aucune coordonnée" : scene.CursorText)})");

        // Coordonnées et curseur réellement peint : pointeur sur la tête de P1 (touche 8), au-dessus d'une autre case du
        // sol ; puis sur une case vide ; puis hors du plateau. Les marques du curseur sont relevées dans la routine qui les
        // peint, et comparées au losange de la case calculé ici.
        PressKey(root, Key.Key8, Key.Key8);
        await settle("curseur-coordonnees-touche-8");
        KnownUnit one = scene.View.Units.Single(unit => unit.Id == new UnitId("P1"));
        Vector2 onHead = scene.Projection.Project(scene.Projection.CellCenterMm(one.Position), one.HeightMm * 0.95f);
        Move(root, onHead);
        await settle("curseur-coordonnees-tete-p1");
        bool headTag = scene.Hovered == one.Position && scene.Projection.CellAt(onHead) != one.Position
            && scene.CursorText == one.Position.ToString() && CursorPainted(scene, one.Position) && scene.CursorBoxColor == CursorYellow
            && scene.CursorHeightMm >= one.HeightMm * 1.05f;
        var empty = new GridPosition(6, 0);
        Move(root, Aim(scene, empty));
        await settle("curseur-coordonnees-case-vide");
        bool floorTag = scene.Hovered == empty && scene.CursorText == "(6,0)" && CursorPainted(scene, empty) && scene.CursorBoxColor == CursorYellow
            && Mathf.IsEqualApprox(scene.CursorHeightMm, scene.Projection.CellWidthMm);
        Move(root, scene.Interface.Banner.GetGlobalRect().GetCenter());
        await settle("curseur-coordonnees-bandeau");
        check(headTag && floorTag && scene.Hovered is null && scene.CursorText.Length == 0 && scene.CursorMarks.Count == 0 && scene.CursorBoxColor is null,
            $"coordonnées et curseur réellement peint : pointeur sur la tête de P1, au-dessus de la case du sol {scene.Projection.CellAt(onHead)} : « {one.Position} » affiché ; peints au sol sur le losange de {one.Position}, et sur lui seul : voile de la teinte du curseur (opacité {CursorVeilOpacity:0.00}), contour d'encre ({CursorInkPixels:0} px), contour de la teinte du curseur ({CursorOutlinePixels:0} px) ; boîte du curseur peinte dans la teinte du curseur, haute de la boîte de sélection de P1 ; sur la case vide (6,0) : « (6,0) », mêmes marques sur son losange, boîte d'une case ; pointeur sur le bandeau : ni coordonnées, ni marque, ni boîte");

        // Distinction entre sélection et ciblage, par les couleurs réellement peintes : P1 sélectionnée, une autre case
        // survolée ; puis P1 survolée ; puis désélectionnée.
        Click(root, Aim(scene, one.Position));
        Move(root, Aim(scene, empty));
        await settle("curseur-selection-et-ciblage");
        KnownUnit bystander = scene.DisplayedUnits.First(unit => unit.Id != one.Id);
        bool apart = scene.Selected == one.Id && scene.SelectionBoxed == one.Id && scene.SelectionBoxColor == SelectionYellow
            && CursorPainted(scene, empty) && scene.CursorBoxColor == CursorYellow && scene.CursorText == "(6,0)"
            && scene.LabelColorOf(one.Id) == SelectionYellow && scene.LabelColorOf(bystander.Id) == LabelWhite;
        Move(root, onHead);
        await settle("curseur-selection-survolee");
        bool together = scene.SelectionBoxed == one.Id && scene.SelectionBoxColor == SelectionYellow
            && CursorPainted(scene, one.Position) && scene.CursorBoxColor == CursorYellow && scene.CursorText == one.Position.ToString();
        RightClick(root, onHead);
        await settle("curseur-deselection");
        check(apart && together && scene.SelectionBoxed is null && scene.SelectionBoxColor is null && CursorPainted(scene, one.Position)
            && scene.LabelColorOf(one.Id) == LabelWhite,
            $"sélection et ciblage distincts, couleurs relevées au dessin : P1 sélectionnée, boîte de sélection peinte en jaune pur {SelectionYellow} et étiquette de P1 dans ce jaune, sans marque du curseur sur sa case, pendant que (6,0) survolée reçoit les marques du curseur, sa boîte peinte en {CursorYellow} et « (6,0) » ; étiquette de {bystander.Id}, non sélectionnée, en blanc ; P1 survolée : marques et coordonnées sur sa case, boîte de sélection maintenue ; clic droit : plus de boîte de sélection, étiquette de P1 en blanc, le ciblage reste");

        // Non-fuite : à l'emplacement de H1, cachée (touche 9, état de départ, orientation de départ), le curseur répond
        // comme sur une case vide. Aucun point de sa silhouette ne la retient. Sa case reçoit les marques du curseur, une
        // boîte d'une case et ses coordonnées, sans étiquette ni atténuation d'unité, comme le témoin (2,1). Ce témoin est
        // géométriquement équivalent à (4,1) pour tout ce qui est devant lui : case du couloir de la rangée 1, avec deux
        // cubes devant elle, (2,2) et (3,2), comme (4,2) et (5,2) devant (4,1), rendus transparents tant qu'elle est
        // désignée ; aucune unité connue sur la diagonale de l'écran sous elle ((4,3), (5,4), (6,5), (7,6)). Écartés :
        // (6,1), sans cube devant elle ; (5,1), sans cube en (6,2) ; (3,1), avec P4 et P3 sur sa diagonale. Sans
        // désignation, les cubes devant (4,1) restent opaques : une fuite de H1 dans le calcul des volumes gênants les
        // rendrait transparents. Une fois H1 révélée, sa case répond autrement : la comparaison distingue bien une unité
        // dessinée. Depuis le lot 1T (M7-C07), H2, que P3 touche au repos, est connue dès le départ, en (7,4), sur la
        // diagonale de l'écran sous (4,1) : P3 s'écarte d'abord vers (8,6), sur sa propre diagonale, hors de celles de
        // (4,1) et du témoin ; H2 redevient inconnue et (4,1) retrouve la disposition du témoin. Un clic droit retire
        // ensuite la sélection de P3.
        PressKey(root, Key.Key9, Key.Key9);
        await settle("curseur-non-fuite-touche-9");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id.Value == "P3").Position));
        Click(root, Aim(scene, new GridPosition(8, 6)));
        scene.FinishReplay();
        RightClick(root, Aim(scene, new GridPosition(9, 7)));
        await settle("curseur-non-fuite-p3-ecartee");
        bool h2Unknown = scene.View.Units.Any(unit => unit.Id.Value == "P3" && unit.Position == new GridPosition(8, 6))
            && Known(scene.View.Units) == "H4[Declared]" && scene.Selected is null;
        var h1Cell = new GridPosition(4, 1);
        var witness = new GridPosition(2, 1);
        Vector2 h1Ground = scene.Projection.CellCenterMm(h1Cell);
        Vector2[] wouldBe = [.. from share in new[] { 0.1f, 0.3f, 0.5f, 0.7f, 0.9f }
                                from offset in new[] { -150f, 0f, 150f }
                                select scene.Projection.Project(h1Ground + new Vector2(offset, 0f), 1800f * share)];
        bool neverCaptured = true;
        foreach (Vector2 point in wouldBe)
        {
            Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
            Move(root, point);
            neverCaptured &= scene.PickedUnitAt(point) is null && scene.Hovered == scene.PickAt(point)
                && (scene.Hovered is null || scene.Hovered == scene.Projection.CellAt(point));
        }

        (GridPosition? Hovered, string Tag, float Height, string Detail, int Fading, bool Painted) Cursor(GridPosition cell) =>
            (scene.Hovered, scene.CursorText, scene.CursorHeightMm, scene.HoverDetailText, scene.MaskingUnits.Count, CursorPainted(scene, cell));
        HashSet<GridPosition> TransparentCells() => [.. scene.MaskingVolumes.Select(volume => volume.Cell)];
        static GridPosition[] Front(GridPosition cell) => [new(cell.Column, cell.Row + 1), new(cell.Column + 1, cell.Row + 1)];
        Move(root, scene.Interface.Banner.GetGlobalRect().GetCenter());
        await settle("curseur-non-fuite-sans-survol");
        bool opaqueWithoutCursor = !Front(h1Cell).Any(TransparentCells().Contains);
        Move(root, Aim(scene, h1Cell));
        await settle("curseur-non-fuite-case-h1");
        var atHidden = Cursor(h1Cell);
        bool hiddenFront = Front(h1Cell).All(TransparentCells().Contains);
        Move(root, Aim(scene, witness));
        await settle("curseur-non-fuite-temoin");
        var atWitness = Cursor(witness);
        bool witnessFront = Front(witness).All(TransparentCells().Contains);
        float oneCell = scene.Projection.CellWidthMm;
        int orientation = scene.Projection.Rotation;
        bool likeEmpty = h2Unknown && neverCaptured && orientation == 0 && atHidden == (h1Cell, "(4,1)", oneCell, string.Empty, 0, true)
            && atWitness == (witness, "(2,1)", oneCell, string.Empty, 0, true) && hiddenFront && witnessFront && opaqueWithoutCursor;
        Click(root, Aim(scene, new GridPosition(1, 1)));
        Click(root, Aim(scene, new GridPosition(6, 1)));
        scene.FinishReplay();
        Move(root, Aim(scene, h1Cell));
        await settle("curseur-non-fuite-h1-revelee");
        var atRevealed = Cursor(h1Cell);
        check(likeEmpty && scene.View.Units.Any(unit => unit.Id == H1) && atRevealed.Hovered == h1Cell && atRevealed.Height > oneCell
            && atRevealed.Detail.StartsWith("H1 — Hostile", StringComparison.Ordinal),
            $"non-fuite du curseur (orientation {orientation}) : P3 d'abord écartée vers (8,6), H2, connue par contact au départ, redevient inconnue ({(h2Unknown ? "oui" : "NON")}) ; à l'emplacement de H1 cachée, aucun des {wouldBe.Length} points de sa silhouette ne la retient (case du sol sous le point visée, ou rien hors de la carte) ; sa case (4,1) reçoit les marques du curseur, une boîte d'une case ({atHidden.Height:0} mm) et « (4,1) », sans étiquette ni atténuation d'unité, comme le témoin (2,1), géométriquement équivalent devant lui (couloir de la rangée 1, deux cubes devant, aucune unité connue sur sa diagonale de l'écran) ; cubes devant la case désignée, rendus transparents : (4,2) et (5,2) pour (4,1) ({(hiddenFront ? "oui" : "NON")}), (2,2) et (3,2) pour (2,1) ({(witnessFront ? "oui" : "NON")}) ; sans désignation, (4,2) et (5,2) restent opaques ({(opaqueWithoutCursor ? "oui" : "NON")}) ; H1 révélée, sa case reçoit une boîte haute de {atRevealed.Height:0} mm et l'étiquette de H1");

        PressKey(root, Key.Escape, Key.Escape);
        await settle("curseur-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 }, $"touche Échap après les contrôles du curseur : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du curseur, durée totale {cursorWatch.Elapsed.TotalSeconds:0.0} s, dont sonde {geometryWatch.Elapsed.TotalSeconds + hesitantWatch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Contrôles des deux modes de ciblage (lot 1S, accessibilité des cases masquées), après tous les autres, inchangés et
    /// dans le même ordre. D'abord la situation signalée par le propriétaire (touche 8, orientation et zoom de départ) : P2
    /// sélectionnée, cases de sa zone que les silhouettes de H1 et de H2 masquent, mesurées en mode normal, puis visées,
    /// dégagées et atteintes en mode terrain, et un refus du moteur en mode terrain. Puis : passage entre les modes (bouton,
    /// Alt, perte du focus) sous un pointeur immobile ; survol = clic en mode terrain, bande de tolérance comprise, et sur
    /// la silhouette d'un soldat dressé au-dessus d'une autre case ; atténuation d'un soldat du Joueur ; Alt et les
    /// commandes existantes ; Alt pendant une relecture ; non-fuite (touche 9). Les mentions et les opacités attendues
    /// sont écrites ici en clair.
    /// </summary>
    private static async Task TerrainAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var terrainWatch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("terrain-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        string altNote = $"Ciblage : terrain ({(OS.GetName() == "macOS" ? "Option" : "Alt")} maintenue)";
        string ModeState() =>
            $"{(scene.Targeting == TargetingMode.Terrain ? "terrain" : "normal")}, bouton {(ui.TerrainPressed ? "enfoncé" : "relâché")} ({TerrainButtonLook(ui.TerrainButton)}), Alt {(scene.AltHeld ? "tenue" : "relâchée")}, mention « {scene.TargetingNoteText} », survol {scene.Hovered?.ToString() ?? "aucun"}";

        // Aspect du bouton attendu, relevé dans le cadre qu'il dessine dans son état courant : fond bleu seulement enfoncé ;
        // bord jaune clair dès que le mode effectif est terrain, Alt comprise, blanc sinon.
        bool LooksLike(bool pressed, bool terrain) =>
            TerrainButtonFrame(ui.TerrainButton) is (Color fill, Color border)
            && fill == (pressed ? TerrainPressedFill : TerrainReleasedFill) && border == (terrain ? CursorYellow : TerrainIdleBorder);
        async Task PressTerrainButton(string capture)
        {
            Vector2 center = ui.TerrainButton.GetGlobalRect().GetCenter();
            Move(root, center);
            Click(root, center);
            await settle(capture);
        }

        // Mode normal par défaut ; bouton à droite des commandes de vue, sa légende entre la plus longue légende « Vue » et
        // le bloc Ressources (étendues mesurées avec la police et la taille effectives).
        PressKey(root, Key.Key8, Key.Key8);
        await settle("terrain-touche-8");
        Rect2 terrainRect = ui.TerrainButton.GetGlobalRect();
        (float captionLeft, float captionRight) = TextSpan(ui.TerrainCaption);
        float viewCaptionRight = new[] { "Vue", "Tourner à gauche (Q)", "Tourner à droite (E)", "Zoom avant", "Zoom arrière", "Plein écran (F11)" }
            .Max(text => TextSpanOf(ui.ViewCaption, text).Right);
        float resourcesLeft = ui.ResourcesBlock.GetGlobalRect().Position.X;
        bool laidOut = ui.Banner.GetGlobalRect().Encloses(terrainRect) && terrainRect.Position.X > ui.FullscreenButton.GetGlobalRect().End.X
            && terrainRect.End.X < resourcesLeft && captionLeft > viewCaptionRight && captionRight < resourcesLeft;
        check(scene.Targeting == TargetingMode.Normal && !ui.TerrainPressed && !scene.AltHeld && scene.TargetingNoteText.Length == 0
            && LooksLike(pressed: false, terrain: false) && ui.TerrainButton.ToggleMode && ui.TerrainCaption.Text == "Terrain" && laidOut,
            $"mode de ciblage normal par défaut (touche 8) : {ModeState()} ; bouton bascule « Terrain » dans le bandeau, à droite du bouton plein écran, avant le bloc Ressources ; sa légende entre la plus longue légende des commandes de vue et le bloc Ressources (marges {captionLeft - viewCaptionRight:0} px et {resourcesLeft - captionRight:0} px)");

        // Situation du propriétaire : P2 sélectionnée ; pour chaque case de sa zone, pixels de son losange au sol (ceux où
        // le mode terrain la vise) et pixels où la règle M2 du mode normal la vise.
        var p2 = new UnitId("P2");
        var h1Cell = new GridPosition(6, 4);
        KnownUnit two = scene.View.Units.Single(unit => unit.Id == p2);
        Click(root, Aim(scene, two.Position));
        await settle("terrain-proprietaire-p2");
        if (scene.Selected != p2 || scene.Zone is not { Accepted: true } zone)
        {
            check(false, $"situation du propriétaire : P2 sélectionnée avec sa zone attendue ({scene.LastResult})");
            return;
        }

        bool startView = scene.Projection.Rotation == 0 && scene.ViewFitted;
        var measureWatch = Stopwatch.StartNew();
        var measured = new List<(GridPosition Cell, int Ground, int Normal, string[] Covering, KnownUnit? AtCenter)>();
        foreach (GridPosition cell in zone.Cells)
        {
            Vector2[] diamond = GroundDiamond(scene, cell);
            int ground = 0;
            int normal = 0;
            var covering = new SortedSet<string>(StringComparer.Ordinal);
            for (int y = (int)Mathf.Floor(diamond.Min(point => point.Y)); y <= (int)Mathf.Ceil(diamond.Max(point => point.Y)); y++)
            {
                for (int x = (int)Mathf.Floor(diamond.Min(point => point.X)); x <= (int)Mathf.Ceil(diamond.Max(point => point.X)); x++)
                {
                    var point = new Vector2(x, y);
                    if (scene.PickAt(point, TargetingMode.Terrain) != cell)
                    {
                        continue;
                    }

                    ground++;
                    (GridPosition? target, KnownUnit? unit) = scene.TargetAt(point, TargetingMode.Normal);
                    if (target == cell)
                    {
                        normal++;
                    }
                    else if (unit is not null)
                    {
                        covering.Add(unit.Id.Value);
                    }
                }
            }

            measured.Add((cell, ground, normal, [.. covering], scene.TargetAt(scene.ScreenPointOf(cell), TargetingMode.Normal).Unit));
        }

        measureWatch.Stop();
        static string Share((GridPosition Cell, int Ground, int Normal, string[] Covering, KnownUnit? AtCenter) m) =>
            $"{m.Cell} {m.Normal} px sur {m.Ground} ({100.0 * m.Normal / Math.Max(1, m.Ground):0.0} %{(m.Covering.Length > 0 ? ", " + string.Join(" ", m.Covering) : string.Empty)})";
        GD.Print($"SMOKE INFO : situation du propriétaire, mode normal, pixels du losange de chaque case de la zone de P2 où la règle M2 la vise (puis unités dont la silhouette couvre le reste) : {string.Join(" ; ", measured.Select(Share))} ; mesure {measureWatch.Elapsed.TotalSeconds:0.0} s");
        var masked = measured.Where(m => m.Ground > 0 && m.Normal * 20 <= m.Ground && (m.Covering.Contains("H1") || m.Covering.Contains("H2"))).ToList();
        GridPosition[] between = [new(4, 2), new(5, 3), new(6, 3)];
        check(startView && between.All(cell => masked.Any(m => m.Cell == cell && m.Normal == 0)) && masked.Count >= between.Length,
            $"situation du propriétaire (touche 8, orientation de départ, zoom de départ, P2 sélectionnée en {two.Position}, {zone.Cells.Count} cases dans sa zone) : en mode normal, la règle M2 vise au plus 5 % du losange de {masked.Count} cases de la zone, que les silhouettes de H1 ou de H2 couvrent : {string.Join(" ; ", masked.Select(Share))} ; (4,2), (5,3) et (6,3), entre H1 et H2, y sont inaccessibles (0 px)");

        // Mode normal, pointeur au centre de (5,3) : H1 est visée. Mode terrain (bouton), pointeur au centre de chaque case
        // masquée : la case est visée, l'unité qui la visait en mode normal est atténuée, la mention est affichée.
        var chosen = new GridPosition(5, 3);
        Vector2 chosenPoint = scene.ScreenPointOf(chosen);
        Move(root, away);
        Move(root, chosenPoint);
        await settle("terrain-proprietaire-normal");
        GridPosition? normalHover = scene.Hovered;
        string normalCursor = scene.CursorText;
        await PressTerrainButton("terrain-proprietaire-bouton");
        bool buttonOn = ui.TerrainPressed && scene.Targeting == TargetingMode.Terrain && scene.TargetingNoteText == "Ciblage : terrain";
        bool maskedOk = masked.Count > 0;
        var maskedReport = new List<string>();
        foreach ((GridPosition cell, _, _, _, KnownUnit? atCenter) in masked)
        {
            Move(root, away);
            Move(root, scene.ScreenPointOf(cell));
            await settle($"terrain-proprietaire-{cell.Column}-{cell.Row}");
            HashSet<UnitId> fading = scene.MaskingUnits;
            (float Face, float Line)? alpha = atCenter is null ? null : scene.UnitAlphaOf(atCenter.Id);
            maskedOk &= scene.Hovered == cell && scene.CursorText == cell.ToString() && CursorPainted(scene, cell) && atCenter is not null
                && atCenter.Position != cell && fading.Contains(atCenter.Id) && alpha == (MaskedFaceAlpha, MaskedLineAlpha)
                && scene.TargetingNoteText == "Ciblage : terrain";
            maskedReport.Add($"{cell} : survol {scene.Hovered?.ToString() ?? "aucun"}, « {scene.CursorText} », atténuées {Ids(scene.DisplayedUnits.Where(unit => fading.Contains(unit.Id)))}, dont {atCenter?.Id.ToString() ?? "aucune"} (visée au centre en mode normal) peinte à {alpha?.Face:0.00} / {alpha?.Line:0.00}");
        }

        Move(root, away);
        Move(root, chosenPoint);
        await settle("terrain-proprietaire-terrain");
        check(normalHover == h1Cell && normalCursor == h1Cell.ToString() && buttonOn && maskedOk,
            $"situation du propriétaire, même pointeur au centre de (5,3) : en mode normal, H1 visée ({normalHover?.ToString() ?? "aucune case"}, « {normalCursor} ») ; bouton enfoncé : mode terrain, « Ciblage : terrain » ; pointeur au centre de chaque case masquée, en mode terrain : case visée, curseur peint sur son losange, unité qui la visait en mode normal atténuée (opacités attendues {MaskedFaceAlpha:0.00} et {MaskedLineAlpha:0.00}) : {string.Join(" ; ", maskedReport)}");

        // Clic en mode terrain au centre de (5,3) : ordre de marche de P2, résultat du moteur sur l'état d'avant le clic.
        BattleState beforeWalk = scene.State;
        WalkResult expectedWalk = BattleRules.OrderWalk(beforeWalk, p2, chosen);
        KnownUnit? expectedTwo = expectedWalk.State.ViewOf(Side.Player).Units.FirstOrDefault(unit => unit.Id == p2);
        Click(root, chosenPoint);
        await settle("terrain-proprietaire-marche-p2");
        KnownUnit? walked = scene.View.Units.FirstOrDefault(unit => unit.Id == p2);
        check(expectedWalk.Accepted && scene.LastClickCell == chosen && scene.LastWalk?.Message == expectedWalk.Message
            && !ReferenceEquals(scene.State, beforeWalk) && walked is not null && expectedTwo is not null
            && walked.Position == chosen && expectedTwo.Position == chosen && walked.Orientation == expectedTwo.Orientation
            && walked.Resources?.Tu == expectedTwo.Resources?.Tu && walked.Resources?.Energy == expectedTwo.Resources?.Energy
            && scene.Trace.Count > 1 && scene.Trace[^1] == chosen && scene.Selected == p2,
            $"situation du propriétaire : clic en mode terrain au centre de (5,3), case visée {scene.LastClickCell?.ToString() ?? "aucune"} ; P2 y marche par le moteur (« {scene.LastWalk?.Message} ») ; vue du Joueur : P2 en {walked?.Position.ToString() ?? "absente"}, face {walked?.Orientation}, {walked?.Resources?.Tu} TU et {walked?.Resources?.Energy} d'énergie, comme le moteur l'a rendu ; trace jusqu'à (5,3)");

        // Clic de mode terrain sur une case hors de la zone, par Alt tenue (clavier et modificateurs de la souris) : (5,4),
        // que H1 couvre et qui n'est jamais dans la zone ; refus du moteur avec son motif, rien ne bouge.
        await PressTerrainButton("terrain-proprietaire-bouton-relache");
        var outside = new GridPosition(5, 4);
        Vector2 outsidePoint = scene.ScreenPointOf(outside);
        GridPosition? normalOutside = scene.PickAt(outsidePoint, TargetingMode.Normal);
        PushAlt(root, pressed: true);
        MoveAlt(root, away, alt: true);
        MoveAlt(root, outsidePoint, alt: true);
        await settle("terrain-proprietaire-alt-5-4");
        GridPosition? altHover = scene.Hovered;
        string altShown = scene.TargetingNoteText;
        BattleState beforeRefusal = scene.State;
        WalkResult expectedRefusal = BattleRules.OrderWalk(beforeRefusal, p2, outside);
        ClickAlt(root, outsidePoint);
        await settle("terrain-proprietaire-refus");
        bool refused = expectedRefusal.Refusal == BattleCommandRefusal.DestinationOutsideZone && scene.LastClickCell == outside
            && scene.LastResult == expectedRefusal.Message && scene.LastResult.Contains("destination hors de la zone atteignable", StringComparison.Ordinal)
            && ReferenceEquals(scene.State, beforeRefusal) && scene.View.Units.Single(unit => unit.Id == p2).Position == chosen;
        PushAlt(root, pressed: false);
        await settle("terrain-proprietaire-alt-relachee");
        check(refused && altHover == outside && altShown == altNote && normalOutside == h1Cell && scene.Targeting == TargetingMode.Normal,
            $"situation du propriétaire : Alt tenue, pointeur au centre de (5,4) (mode normal : {normalOutside?.ToString() ?? "aucune case"}, H1) : survol {altHover?.ToString() ?? "aucun"}, « {altShown} » ; clic : refus du moteur, « {scene.LastResult} », état inchangé, P2 reste en (5,3) ; Alt relâchée : {ModeState()}");

        // Passage entre les modes, pointeur immobile au centre de (4,2), que H1 couvre entièrement : mode normal, H1 ; mode
        // terrain, (4,2). À chaque étape : mode effectif, état du bouton et son aspect (fond, bord), Alt, mention, case
        // survolée relue.
        PressKey(root, Key.R, Key.R);
        await settle("terrain-modes-touche-r");
        var cell42 = new GridPosition(4, 2);
        Vector2 still = scene.ScreenPointOf(cell42);
        var modeSteps = new List<(string What, bool Ok, string Shown)>();
        void Step(string what, TargetingMode mode, bool pressed, bool alt, string note, GridPosition? hovered) =>
            modeSteps.Add((what, scene.Targeting == mode && ui.TerrainPressed == pressed && scene.AltHeld == alt && scene.TargetingNoteText == note
                && scene.Hovered == hovered && LooksLike(pressed, mode == TargetingMode.Terrain), ModeState()));
        Move(root, away);
        Move(root, still);
        await settle("terrain-modes-depart");
        Step("départ", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        await PressTerrainButton("terrain-modes-bouton-enfonce");
        Step("bouton enfoncé, pointeur sur le bouton", TargetingMode.Terrain, true, false, "Ciblage : terrain", null);
        Move(root, still);
        await settle("terrain-modes-bouton-retour");
        Step("pointeur revenu", TargetingMode.Terrain, true, false, "Ciblage : terrain", cell42);
        PushAlt(root, pressed: true);
        await settle("terrain-modes-bouton-et-alt");
        Step("Alt appuyée, bouton enfoncé", TargetingMode.Terrain, true, true, "Ciblage : terrain", cell42);
        PushAlt(root, pressed: false);
        await settle("terrain-modes-bouton-alt-relachee");
        Step("Alt relâchée, bouton enfoncé", TargetingMode.Terrain, true, false, "Ciblage : terrain", cell42);
        PushAlt(root, pressed: true);
        root.PropagateNotification((int)Node.NotificationWMWindowFocusOut);
        await settle("terrain-modes-bouton-perte-focus");
        Step("bouton enfoncé, Alt tenue, perte du focus", TargetingMode.Terrain, true, false, "Ciblage : terrain", cell42);
        await PressTerrainButton("terrain-modes-bouton-relache");
        Step("bouton relâché, pointeur sur le bouton", TargetingMode.Normal, false, false, string.Empty, null);
        Move(root, still);
        await settle("terrain-modes-bouton-relache-retour");
        Step("pointeur revenu", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        PushAlt(root, pressed: true);
        await settle("terrain-modes-alt");
        Step("Alt appuyée", TargetingMode.Terrain, false, true, altNote, cell42);
        PushAlt(root, pressed: true, echo: true);
        await settle("terrain-modes-alt-echo");
        Step("écho d'Alt tenue", TargetingMode.Terrain, false, true, altNote, cell42);
        PushAlt(root, pressed: false);
        await settle("terrain-modes-alt-relachee");
        Step("Alt relâchée", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        PushAlt(root, pressed: true, echo: true);
        await settle("terrain-modes-echo-seul");
        Step("écho d'appui seul, ignoré", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        MoveAlt(root, still + new Vector2(1f, 0f), alt: true);
        await settle("terrain-modes-souris-alt");
        Step("souris avec Alt (appui manqué)", TargetingMode.Terrain, false, true, altNote, cell42);
        MoveAlt(root, still, alt: false);
        await settle("terrain-modes-souris-sans-alt");
        Step("souris sans Alt (relâche manquée)", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        PushAlt(root, pressed: true);
        await settle("terrain-modes-alt-avant-focus");
        Step("Alt appuyée", TargetingMode.Terrain, false, true, altNote, cell42);
        root.PropagateNotification((int)Node.NotificationWMWindowFocusOut);
        await settle("terrain-modes-perte-focus");
        Step("perte du focus, Alt tenue (relâche jamais reçue)", TargetingMode.Normal, false, false, string.Empty, h1Cell);
        check(modeSteps.All(item => item.Ok),
            $"passage entre les modes, pointeur immobile au centre de (4,2), couverte par H1 (case survolée relue à chaque étape ; aspect du bouton attendu : fond bleu seulement enfoncé, bord jaune clair dès que le mode est terrain, Alt seule comprise, blanc sinon) : {string.Join(" ; ", modeSteps.Select(item => $"{item.What} → {item.Shown}{(item.Ok ? string.Empty : " (ÉCART)")}"))}");

        // Survol = clic en mode terrain. A : de (4,2) vers (4,3), par pas de 1 px, sous la silhouette de H1 : un seul
        // changement, du 2e au 6e pixel au-delà de la frontière (tolérance), et un clic dans la bande vise (4,2).
        await PressTerrainButton("terrain-clic-bouton");
        var cell43 = new GridPosition(4, 3);
        Vector2 from = scene.ScreenPointOf(cell42);
        Vector2 toward = scene.ScreenPointOf(cell43);
        Vector2 direction = (toward - from).Normalized();
        int span = (int)from.DistanceTo(toward);
        int boundary = Enumerable.Range(0, span).First(step => scene.PickAt(from + (direction * step), TargetingMode.Terrain) == cell43);
        Move(root, away);
        var crossing = new List<GridPosition?>();
        for (int step = 0; step <= span; step++)
        {
            Move(root, from + (direction * step));
            crossing.Add(scene.Hovered);
        }

        int change = crossing.FindIndex(cell => cell != cell42);
        bool underH1 = scene.TargetAt(from + (direction * boundary), TargetingMode.Normal).Unit?.Id == H1;
        bool oneChange = change > boundary && change - boundary <= 5 && crossing.Skip(change).All(cell => cell == cell43);
        Move(root, away);
        Vector2 band = from + (direction * (boundary + 1));
        for (int step = 0; step <= boundary + 1; step++)
        {
            Move(root, from + (direction * step));
        }

        GridPosition? bandShown = scene.Hovered;
        GridPosition? bandRule = scene.PickAt(band, TargetingMode.Terrain);
        Click(root, band);
        await settle("terrain-clic-tolerance");
        bool bandClick = bandShown == cell42 && bandRule == cell43 && scene.LastClickCell == cell42
            && scene.LastResult == "Aucune unité connue en (4,2) : aucune sélection." && scene.Selected is null;
        check(underH1 && oneChange && bandClick,
            $"survol = clic en mode terrain, tolérance sous une silhouette : de (4,2) vers (4,3), par pas de 1 px, sous la silhouette de H1 ({(underH1 ? "oui" : "NON")}) : frontière au {boundary}e pixel, un seul changement de case, au {change}e (+{change - boundary} px) ; dans la bande de tolérance, survol {bandShown?.ToString() ?? "aucun"}, règle du terrain au point même {bandRule?.ToString() ?? "aucune"}, clic sur {scene.LastClickCell?.ToString() ?? "aucune case"} (« {scene.LastResult} »)");

        // B : pointeur hésitant (avance de 3 px, recul de 2 px) au travers du torse de chaque unité dessinée, en mode
        // terrain : chaque case survolée est celle du sol à 3 px au plus, jamais celle d'une silhouette ; clics au point du survol.
        var probeWatch = Stopwatch.StartNew();
        int probePoints = 0;
        int probeOnSilhouette = 0;
        int probeDeviations = 0;
        int probeClicks = 0;
        int probeBandClicks = 0;
        int probeMismatches = 0;
        int probeSample = 0;
        float cellPixels = scene.Projection.CellPixels;
        foreach (KnownUnit unit in scene.DisplayedUnits.ToList())
        {
            Vector2 torso = scene.Projection.Project(scene.Projection.CellCenterMm(unit.Position), unit.HeightMm * 0.6f);
            Vector2 start = torso - new Vector2(cellPixels, 0f);
            int length = (int)(2f * cellPixels);
            var steps = new List<int> { 0 };
            for (int step = 0; step + 3 <= length; step++)
            {
                steps.Add(step + 3);
                steps.Add(step + 1);
            }

            Move(root, away);
            int bandClicks = 0;
            foreach (int step in steps)
            {
                Vector2 point = start + new Vector2(step, 0f);
                if (!scene.BoardArea.HasPoint(point))
                {
                    continue;
                }

                Move(root, point);
                GridPosition? shown = scene.Hovered;
                GridPosition? rule = scene.PickAt(point, TargetingMode.Terrain);
                bool near = shown == rule || (shown is not null && Enumerable.Range(0, 8).Any(index => scene.PickAt(point + RetentionOffset(index), TargetingMode.Terrain) == shown));
                probePoints++;
                probeOnSilhouette += scene.TargetAt(point, TargetingMode.Normal).Unit is not null ? 1 : 0;
                probeDeviations += near ? 0 : 1;
                bool inBand = shown is not null && shown != rule;
                if (shown is GridPosition target && ((inBand && bandClicks < 2) || ++probeSample % 41 == 0))
                {
                    bandClicks += inBand ? 1 : 0;
                    probeBandClicks += inBand ? 1 : 0;
                    probeClicks++;
                    Click(root, point);
                    probeMismatches += scene.LastClickCell == target ? 0 : 1;
                    if (scene.Selected is not null)
                    {
                        RightClick(root, point);
                    }
                }
            }
        }

        probeWatch.Stop();
        await settle("terrain-sonde");
        check(probePoints > 1000 && probeOnSilhouette > 500 && probeDeviations == 0 && probeClicks >= 20 && probeBandClicks >= 5 && probeMismatches == 0
            && ui.TerrainPressed,
            $"survol = clic en mode terrain, pointeur hésitant (avance de 3 px, recul de 2 px) au travers du torse des {scene.DisplayedUnits.Count} unités de la touche 8 : {probePoints} points, dont {probeOnSilhouette} sur une silhouette ; chaque case survolée est la case du sol sous le pointeur à {BattleBoard.RetentionPixels:0} px au plus, jamais celle d'une silhouette ({probeDeviations} exception) ; {probeClicks} clics au point du survol, dont {probeBandClicks} dans une bande de tolérance : la case visée par le clic est chaque fois la case survolée ({probeMismatches} écart) ; {probeWatch.Elapsed.TotalSeconds:0.0} s");

        // C : silhouette d'un soldat du Joueur dressé au-dessus d'une autre case du sol, vide : en mode terrain, survol et clic
        // visent cette case du sol ; en mode normal, le soldat, que le clic sélectionne.
        (KnownUnit Soldier, Vector2 Point, GridPosition Ground, float Share)? standing = null;
        foreach (KnownUnit soldier in scene.View.Units.Where(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit
            && unit.Posture == Posture.Standing))
        {
            foreach (float share in new[] { 0.95f, 0.8f, 0.6f })
            {
                Vector2 point = scene.Projection.Project(scene.Projection.CellCenterMm(soldier.Position), soldier.HeightMm * share);
                GridPosition ground = scene.Projection.CellAt(point);
                if (standing is null && scene.View.Map.Contains(ground) && ground != soldier.Position && scene.View.Units.All(unit => unit.Position != ground)
                    && scene.TargetAt(point, TargetingMode.Normal) is (GridPosition cell, KnownUnit holder) && cell == soldier.Position && holder.Id == soldier.Id)
                {
                    standing = (soldier, point, ground, share);
                }
            }
        }

        bool soldierOk = false;
        string soldierText = "aucun soldat du Joueur dressé au-dessus d'une case du sol vide";
        if (standing is (KnownUnit dressed, Vector2 onBody, GridPosition below, float bodyShare))
        {
            Move(root, away);
            Move(root, onBody);
            await settle("terrain-soldat-terrain");
            GridPosition? terrainShown = scene.Hovered;
            Click(root, onBody);
            await settle("terrain-soldat-terrain-clic");
            GridPosition? terrainClick = scene.LastClickCell;
            string terrainResult = scene.LastResult;
            UnitId? terrainSelected = scene.Selected;
            await PressTerrainButton("terrain-soldat-bouton-relache");
            Move(root, away);
            Move(root, onBody);
            await settle("terrain-soldat-normal");
            GridPosition? normalShown = scene.Hovered;
            Click(root, onBody);
            await settle("terrain-soldat-normal-clic");
            soldierOk = terrainShown == below && terrainClick == below && terrainResult == $"Aucune unité connue en {below} : aucune sélection."
                && terrainSelected is null && normalShown == dressed.Position && scene.LastClickCell == dressed.Position && scene.Selected == dressed.Id;
            soldierText = $"pointeur sur {dressed.Id} en {dressed.Position}, sur son axe à {bodyShare:0.00} de sa hauteur, au-dessus de la case du sol vide {below} : mode terrain, survol {terrainShown?.ToString() ?? "aucun"}, clic sur {terrainClick?.ToString() ?? "aucune case"} (« {terrainResult} », sélection {terrainSelected?.ToString() ?? "aucune"}) ; mode normal, survol {normalShown?.ToString() ?? "aucun"}, clic sur {scene.LastClickCell?.ToString() ?? "aucune case"}, sélection {scene.Selected?.ToString() ?? "aucune"}";
            RightClick(root, onBody);
        }

        check(soldierOk, $"silhouette d'un soldat du Joueur dressé au-dessus d'une autre case : {soldierText}");

        // Atténuation : un soldat du Joueur dont la silhouette couvre le centre d'une case vide placée derrière lui. Mode
        // terrain, pointeur au centre de la case : le soldat est peint atténué ; mode normal, la case visée par sa partie
        // dégagée : il reste opaque. En mode terrain, pointeur au centre de sa propre case : opaque (il n'est pas devant).
        // Sur la même case, (4,0) en touche 8, H2, devant elle, n'en couvre qu'un bord, hors des 5 points de la règle du
        // mode normal (centre et milieux des demi-diagonales) : opaque en mode normal, règle inchangée ; atténuée en mode
        // terrain, où les 4 sommets du losange comptent aussi.
        (KnownUnit Soldier, GridPosition Cell, Vector2 Clear)? screened = null;
        foreach (GridPosition cell in AllCells(scene).Where(cell => scene.View.Units.All(unit => unit.Position != cell)))
        {
            Vector2 center = scene.ScreenPointOf(cell);
            if (screened is null && scene.TargetAt(center, TargetingMode.Normal).Unit is { Side: Side.Player } soldier
                && DepthOf(scene, soldier) > scene.Projection.Depth(scene.Projection.CellCenterMm(cell)) && TryAim(scene, cell) is Vector2 clear)
            {
                screened = (soldier, cell, clear);
            }
        }

        bool fadingOk = false;
        string fadingText = "aucune case vide dont un soldat du Joueur couvre le centre";
        if (screened is (KnownUnit front, GridPosition behind, Vector2 clearPoint))
        {
            Move(root, away);
            Move(root, clearPoint);
            await settle("terrain-attenuation-normal");
            (GridPosition? Hovered, (float Face, float Line)? Alpha, bool Listed) normalCase = (scene.Hovered, scene.UnitAlphaOf(front.Id), scene.MaskingUnits.Contains(front.Id));
            (float Face, float Line)? edgeNormal = scene.UnitAlphaOf(new UnitId("H2"));
            await PressTerrainButton("terrain-attenuation-bouton");
            Move(root, away);
            Move(root, scene.ScreenPointOf(behind));
            await settle("terrain-attenuation-terrain");
            (GridPosition? Hovered, (float Face, float Line)? Alpha, bool Listed) terrainCase = (scene.Hovered, scene.UnitAlphaOf(front.Id), scene.MaskingUnits.Contains(front.Id));
            (float Face, float Line)? edgeTerrain = scene.UnitAlphaOf(new UnitId("H2"));
            Move(root, away);
            Move(root, scene.ScreenPointOf(front.Position));
            await settle("terrain-attenuation-sa-case");
            (GridPosition? Hovered, (float Face, float Line)? Alpha, bool Listed) ownCase = (scene.Hovered, scene.UnitAlphaOf(front.Id), scene.MaskingUnits.Contains(front.Id));
            fadingOk = normalCase == (behind, (OpaqueAlpha, OpaqueAlpha), false) && terrainCase == (behind, (MaskedFaceAlpha, MaskedLineAlpha), true)
                && ownCase == (front.Position, (OpaqueAlpha, OpaqueAlpha), false)
                && behind == new GridPosition(4, 0) && edgeNormal == (OpaqueAlpha, OpaqueAlpha) && edgeTerrain == (MaskedFaceAlpha, MaskedLineAlpha);
            fadingText = $"{front.Id} en {front.Position}, devant la case vide {behind} : mode normal, {behind} visée par sa partie dégagée (survol {normalCase.Hovered}), {front.Id} peint à {normalCase.Alpha?.Face:0.00} / {normalCase.Alpha?.Line:0.00} ; mode terrain, pointeur au centre de {behind} (survol {terrainCase.Hovered}), {front.Id} peint à {terrainCase.Alpha?.Face:0.00} / {terrainCase.Alpha?.Line:0.00} ; mode terrain, pointeur au centre de {front.Position} (survol {ownCase.Hovered}), {front.Id} peint à {ownCase.Alpha?.Face:0.00} / {ownCase.Alpha?.Line:0.00} ; H2, devant {behind} par un bord seulement : mode normal, peinte à {edgeNormal?.Face:0.00} / {edgeNormal?.Line:0.00} (attendu opaque) ; mode terrain, peinte à {edgeTerrain?.Face:0.00} / {edgeTerrain?.Line:0.00} (attendu atténué, sommets du losange)";
        }

        check(fadingOk,
            $"atténuation d'un soldat du Joueur (attendu en clair : atténué {MaskedFaceAlpha:0.00} / {MaskedLineAlpha:0.00} pour les faces et les traits, opaque {OpaqueAlpha:0.00} / {OpaqueAlpha:0.00}) : {fadingText}");

        // Alt et les commandes existantes, bouton relâché : Alt tenue (clavier, puis modificateurs de chaque événement),
        // molette, Q, E, flèche, + du pavé, glissé du bouton du milieu, Origine, F11, T agissent comme sans Alt ; la case
        // survolée est relue en mode terrain. Bouton enfoncé, Alt tenue, R recharge la bataille : bouton relâché, Alt
        // gardée, mode terrain par Alt.
        await PressTerrainButton("terrain-alt-commandes-bouton-relache");
        Move(root, away);
        PushAlt(root, pressed: true);
        MoveAlt(root, still, alt: true);
        var altChecks = new List<(string What, bool Ok)>();
        bool TerrainFresh() =>
            scene.Targeting == TargetingMode.Terrain && scene.Pointer is Vector2 pointer && (scene.Hovered == scene.PickAt(pointer, TargetingMode.Terrain)
                || Enumerable.Range(0, 8).Any(index => scene.PickAt(pointer + RetentionOffset(index), TargetingMode.Terrain) == scene.Hovered));
        float pixels = scene.Projection.CellPixels;
        WheelAlt(root, still, MouseButton.WheelUp);
        altChecks.Add(("molette", Mathf.IsEqualApprox(scene.Projection.CellPixels, pixels * BattleScene.ZoomStep) && TerrainFresh()));
        int rotation = scene.Projection.Rotation;
        PressKeyAlt(root, Key.Q);
        altChecks.Add(("Q", scene.Projection.Rotation == (rotation + 1) % ViewProjection.Orientations && TerrainFresh()));
        PressKeyAlt(root, Key.E);
        altChecks.Add(("E", scene.Projection.Rotation == rotation && TerrainFresh()));
        Vector2 before = scene.ScreenPointOf(cell42);
        PressKeyAlt(root, Key.Right);
        altChecks.Add(("flèche", scene.ScreenPointOf(cell42).DistanceTo(before + new Vector2(-BattleScene.ArrowPanPixels, 0f)) < 0.5f && TerrainFresh()));
        pixels = scene.Projection.CellPixels;
        PressKeyAlt(root, Key.KpAdd);
        altChecks.Add(("+ du pavé", Mathf.IsEqualApprox(scene.Projection.CellPixels, pixels * BattleScene.ZoomStep) && TerrainFresh()));
        before = scene.ScreenPointOf(cell42);
        root.PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Middle, Pressed = true, Position = still, GlobalPosition = still, AltPressed = true });
        root.PushInput(new InputEventMouseMotion
        {
            Position = still + new Vector2(30f, 20f),
            GlobalPosition = still + new Vector2(30f, 20f),
            Relative = new Vector2(30f, 20f),
            ButtonMask = MouseButtonMask.Middle,
            AltPressed = true,
        });
        root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Middle,
            Pressed = false,
            Position = still + new Vector2(30f, 20f),
            GlobalPosition = still + new Vector2(30f, 20f),
            AltPressed = true,
        });
        altChecks.Add(("glissé du milieu", scene.ScreenPointOf(cell42).DistanceTo(before + new Vector2(30f, 20f)) < 0.5f && TerrainFresh()));
        PressKeyAlt(root, Key.Home);
        altChecks.Add(("Origine", scene.ViewFitted && TerrainFresh()));
        int toggles = scene.FullscreenToggles;
        PressKeyAlt(root, Key.F11);
        PressKeyAlt(root, Key.F11);
        altChecks.Add(("F11 deux fois", scene.FullscreenToggles == toggles + 2 && TerrainFresh()));
        int turn = scene.State.Turn;
        PressKeyAlt(root, Key.T);
        altChecks.Add(("T", scene.State.Turn == turn + 1 && TerrainFresh()));
        await settle("terrain-alt-commandes");
        Vector2 buttonCenter = ui.TerrainButton.GetGlobalRect().GetCenter();
        MoveAlt(root, buttonCenter, alt: true);
        ClickAlt(root, buttonCenter);
        await settle("terrain-alt-bouton-enfonce");
        MoveAlt(root, still, alt: true);
        bool pressedBeforeReset = ui.TerrainPressed && scene.AltHeld;
        PressKeyAlt(root, Key.R);
        await settle("terrain-alt-touche-r");
        altChecks.Add(("R (bouton relâché, Alt gardée, mode terrain)", pressedBeforeReset && !ui.TerrainPressed && scene.AltHeld && scene.State.Turn == 1
            && scene.TargetingNoteText == altNote && TerrainFresh()));
        PushAlt(root, pressed: false);
        MoveAlt(root, still, alt: false);
        await settle("terrain-alt-relachee");
        check(altChecks.All(item => item.Ok) && scene.Targeting == TargetingMode.Normal,
            $"Alt tenue et commandes existantes, mêmes effets que sans Alt, case survolée relue en mode terrain : {string.Join(", ", altChecks.Select(item => $"{item.What} {(item.Ok ? "oui" : "NON")}"))} ; Alt relâchée : {ModeState()}");

        // Chargement d'une bataille (R, touches 5 à 9) : le bouton revient relâché, mode normal, et son aspect le montre
        // (fond sombre, bord blanc : plus de bord jaune clair).
        await PressTerrainButton("terrain-chargement-bouton");
        bool pressedThen = ui.TerrainPressed;
        PressKey(root, Key.Key9, Key.Key9);
        await settle("terrain-chargement-touche-9");
        check(pressedThen && scene.Scenario == BattleScenarios.Hidden && !ui.TerrainPressed && scene.Targeting == TargetingMode.Normal
            && scene.TargetingNoteText.Length == 0 && LooksLike(pressed: false, terrain: false),
            $"chargement d'une bataille (touche 9, bouton enfoncé avant) : bouton relâché, mode normal, aspect attendu fond sombre et bord blanc ({ModeState()}) ; de même par R (contrôle précédent)");

        // Alt pendant une relecture (touche 9, essai 1) : elle ne la termine pas, et le mode suit Alt.
        scene.ReplayClockRunning = false;
        Click(root, Aim(scene, new GridPosition(1, 1)));
        Click(root, Aim(scene, new GridPosition(6, 1)));
        bool replaying = scene.Replaying;
        int replayStep = scene.ReplayStep ?? -1;
        PushAlt(root, pressed: true);
        await settle("terrain-relecture-alt");
        bool duringAlt = scene.Replaying && scene.ReplayStep == replayStep && scene.Targeting == TargetingMode.Terrain && scene.TargetingNoteText == altNote;
        PushAlt(root, pressed: false);
        bool afterAlt = scene.Replaying && scene.ReplayStep == replayStep && scene.Targeting == TargetingMode.Normal;
        scene.FinishReplay();
        check(replaying && duringAlt && afterAlt,
            $"Alt pendant la relecture (touche 9, P1 vers (6,1)) : appuyée puis relâchée, la relecture continue au pas {replayStep + 1} ; mode terrain tant qu'Alt est tenue (« {altNote} »), normal ensuite");

        // Non-fuite en mode terrain (touche 9, état de départ, orientation de départ) : à l'emplacement de H1, cachée, en
        // (4,1), et sur le témoin (2,1) (choisi pour le contrôle du curseur : même disposition devant lui) : même curseur,
        // cubes devant chacune atténués, aucune étiquette, même mention. Les unités atténuées sont celles qu'expliquent les
        // seules unités dessinées, recalculées ici (ExpectedFading) : en (4,1), P4 en couvre un sommet. Aucun point de la
        // silhouette qu'aurait H1 ne vise autre chose que la case du sol. H1 révélée, sa case répond autrement. Depuis le
        // lot 1T (M7-C07), H2, que P3 touche au repos, est connue dès le départ et couvre un sommet de (4,1) : comme pour
        // le contrôle du curseur, P3 s'écarte d'abord vers (8,6), H2 redevient inconnue, puis un clic droit retire la
        // sélection de P3.
        PressKey(root, Key.R, Key.R);
        await settle("terrain-non-fuite-touche-r");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id.Value == "P3").Position));
        Click(root, Aim(scene, new GridPosition(8, 6)));
        scene.FinishReplay();
        RightClick(root, Aim(scene, new GridPosition(9, 7)));
        await settle("terrain-non-fuite-p3-ecartee");
        bool h2Unknown = scene.View.Units.Any(unit => unit.Id.Value == "P3" && unit.Position == new GridPosition(8, 6))
            && Known(scene.View.Units) == "H4[Declared]" && scene.Selected is null;
        await PressTerrainButton("terrain-non-fuite-bouton");
        var hidden = new GridPosition(4, 1);
        var witness = new GridPosition(2, 1);
        Vector2 hiddenGround = scene.Projection.CellCenterMm(hidden);
        bool groundOnly = true;
        foreach (Vector2 point in from share in new[] { 0.1f, 0.3f, 0.5f, 0.7f, 0.9f }
                                  from offset in new[] { -150f, 0f, 150f }
                                  select scene.Projection.Project(hiddenGround + new Vector2(offset, 0f), 1800f * share))
        {
            Move(root, away);
            Move(root, point);
            GridPosition ground = scene.Projection.CellAt(point);
            groundOnly &= scene.PickedUnitAt(point) is null && scene.Hovered == (scene.View.Map.Contains(ground) ? ground : null);
        }

        (GridPosition? Hovered, string Tag, float Height, string Detail, string Fading, string Alphas, bool Painted, string Note) Cursor(GridPosition cell) =>
            (scene.Hovered, scene.CursorText, scene.CursorHeightMm, scene.HoverDetailText, Ids(scene.DisplayedUnits.Where(unit => scene.MaskingUnits.Contains(unit.Id))),
                string.Join(" ", scene.DisplayedUnits.Select(unit => $"{unit.Id}={scene.UnitAlphaOf(unit.Id)?.Face:0.00}")), CursorPainted(scene, cell), scene.TargetingNoteText);
        static GridPosition[] Front(GridPosition cell) => [new(cell.Column, cell.Row + 1), new(cell.Column + 1, cell.Row + 1)];

        // Unités qu'atténue le mode terrain sur une case, recalculées ici à partir des seules unités dessinées, sans passer
        // par le plateau : devant la case, dont la silhouette (enveloppe de la boîte, StandingHull) contient l'un des
        // 9 points de son losange (centre, milieux des demi-diagonales, sommets). Un point à moins d'un demi-pixel d'un
        // bord est ambigu : l'unité peut alors être atténuée ou non.
        (HashSet<UnitId> Must, HashSet<UnitId> May) ExpectedFading(GridPosition cell)
        {
            Vector2[] diamond = GroundDiamond(scene, cell);
            Vector2 center = scene.ScreenPointOf(cell);
            Vector2[] points = [center, .. diamond.Select(corner => center.Lerp(corner, 0.5f)), .. diamond];
            float depth = scene.Projection.Depth(scene.Projection.CellCenterMm(cell));
            var must = new HashSet<UnitId>();
            var may = new HashSet<UnitId>();
            foreach (KnownUnit unit in scene.DisplayedUnits.Where(unit => DepthOf(scene, unit) > depth))
            {
                Vector2[] hull = StandingHull(scene, unit);
                float inside = points.Max(point => InsideBy(hull, point));
                if (inside > 0.5f)
                {
                    must.Add(unit.Id);
                }
                else if (inside >= -0.5f)
                {
                    may.Add(unit.Id);
                }
            }

            return (must, may);
        }

        bool Explained(GridPosition cell)
        {
            (HashSet<UnitId> must, HashSet<UnitId> may) = ExpectedFading(cell);
            HashSet<UnitId> fading = [.. scene.DisplayedUnits.Where(unit => scene.MaskingUnits.Contains(unit.Id)).Select(unit => unit.Id)];
            return must.IsSubsetOf(fading) && fading.IsSubsetOf([.. must, .. may]) && scene.UnitAlphaOf(H1) is null;
        }
        Move(root, away);
        Move(root, scene.ScreenPointOf(hidden));
        await settle("terrain-non-fuite-case-h1");
        var atHidden = Cursor(hidden);
        bool hiddenExplained = Explained(hidden);
        HashSet<GridPosition> transparent = [.. scene.MaskingVolumes.Select(volume => volume.Cell)];
        bool hiddenFront = Front(hidden).All(transparent.Contains);
        Move(root, away);
        Move(root, scene.ScreenPointOf(witness));
        await settle("terrain-non-fuite-temoin");
        var atWitness = Cursor(witness);
        bool witnessExplained = Explained(witness);
        transparent = [.. scene.MaskingVolumes.Select(volume => volume.Cell)];
        bool witnessFront = Front(witness).All(transparent.Contains);
        float oneCell = scene.Projection.CellWidthMm;
        bool same = h2Unknown && groundOnly && scene.Projection.Rotation == 0 && hiddenFront && witnessFront
            && atHidden.Hovered == hidden && atHidden.Tag == "(4,1)" && atWitness.Hovered == witness && atWitness.Tag == "(2,1)"
            && atHidden.Height == oneCell && atWitness.Height == oneCell && atHidden.Detail.Length == 0 && atWitness.Detail.Length == 0
            && hiddenExplained && witnessExplained && atHidden.Alphas == atWitness.Alphas && atHidden.Painted && atWitness.Painted
            && atHidden.Note == "Ciblage : terrain" && atWitness.Note == atHidden.Note;
        Click(root, Aim(scene, new GridPosition(1, 1)));
        Click(root, Aim(scene, new GridPosition(6, 1)));
        scene.FinishReplay();
        Move(root, away);
        Move(root, scene.ScreenPointOf(hidden));
        await settle("terrain-non-fuite-h1-revelee");
        var atRevealed = Cursor(hidden);
        check(same && scene.View.Units.Any(unit => unit.Id == H1) && atRevealed.Hovered == hidden && atRevealed.Height > oneCell
            && atRevealed.Detail.StartsWith("H1 — Hostile", StringComparison.Ordinal),
            $"non-fuite en mode terrain (touche 9, orientation {scene.Projection.Rotation}) : P3 d'abord écartée vers (8,6), H2, connue par contact au départ, redevient inconnue ({(h2Unknown ? "oui" : "NON")}) ; aux points de la silhouette qu'aurait H1, cachée, survol de la case du sol ({(groundOnly ? "oui" : "NON")}) ; (4,1) et le témoin (2,1) : même curseur (marques peintes, boîte d'une case de {atHidden.Height:0} et {atWitness.Height:0} mm, « {atHidden.Tag} » et « {atWitness.Tag} »), aucune étiquette ; unités atténuées en (4,1) : {(atHidden.Fading.Length > 0 ? atHidden.Fading : "aucune")} ({atHidden.Alphas}), en (2,1) : {(atWitness.Fading.Length > 0 ? atWitness.Fading : "aucune")} ({atWitness.Alphas}), celles qu'expliquent les seules unités dessinées, recalculées par le contrôle ({(hiddenExplained && witnessExplained ? "oui" : "NON")}), mêmes opacités des deux côtés ({(atHidden.Alphas == atWitness.Alphas ? "oui" : "NON")}) ; cubes devant chacune rendus transparents ({(hiddenFront && witnessFront ? "oui" : "NON")}), même mention « {atHidden.Note} » ; H1 révélée, sa case reçoit une boîte de {atRevealed.Height:0} mm et l'étiquette de H1");

        PressKey(root, Key.Escape, Key.Escape);
        await settle("terrain-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 }, $"touche Échap après les contrôles du ciblage du terrain : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du ciblage du terrain, durée totale {terrainWatch.Elapsed.TotalSeconds:0.0} s, dont mesure de la situation du propriétaire {measureWatch.Elapsed.TotalSeconds:0.0} s et pointeur hésitant {probeWatch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Contrôles de l'observation tactique (lot 1T, MEC-0007 ; touche 0), après tous les contrôles antérieurs : scénario
    /// exact (copie de <c>ObservationScenario</c> des tests de la simulation) créé par le moteur ; obstacles dessinés à
    /// leur hauteur ; rangée d'actions ; posture et pivot du soldat par les boutons et par les touches, comparés au
    /// résultat du moteur sur l'état d'avant ; champ de vision ; vue d'un autre camp au débogage ; modes de ciblage ;
    /// puis la procédure de validation manuelle du README, objectifs 1 à 8 du scénario (découvertes par la vue, marche
    /// interrompue et sa relecture, source « vue » au survol, partage de la vue) ; touches 5 à 9 inchangées.
    /// </summary>
    private static async Task ObservationAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        BattleScenario data = BattleScenarios.For(BattleScenarios.Observation);
        BattleCreation creation = BattleRules.Create(data);
        check(creation.Succeeded && creation.Errors.Count == 0,
            $"observation tactique (touche 0, scénario des tests d'acceptation) : scénario créé sans erreur par le moteur ({data.Units.Count} unités{string.Concat(creation.Errors.Select(error => " ; " + error.Message))})");

        PressKey(root, Key.Key5, Key.Key5);
        await settle("observation-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);

        // Touche 0 telle qu'un clavier AZERTY la donne : libellé « à », position de la touche 0.
        PressKey(root, (Key)'à', Key.Key0);
        await settle("observation-touche-0");
        TacticalMap map = scene.View.Map;
        check(scene.Scenario == BattleScenarios.Observation && map.Columns == 16 && map.Rows == 12 && map.CellWidthMm == 1500
            && scene.LastResult.StartsWith("Observation tactique chargée (touche 0).", StringComparison.Ordinal)
            && scene.HudText.Contains("Scénario : observation tactique (touche 0)\n", StringComparison.Ordinal)
            && scene.HudText.Contains("9 : bataille à unités cachées\n0 : observation tactique\n", StringComparison.Ordinal)
            && scene.HudText.Contains("\nD / G / C : ", StringComparison.Ordinal) && scene.HudText.Contains("\nZ / X : ", StringComparison.Ordinal),
            $"touche 0 (AZERTY « à ») : observation tactique chargée, carte {map.Columns} × {map.Rows} cases de {map.CellWidthMm} mm, message « {scene.LastResult} » ; touche 0 et commandes D / G / C, Z / X dans la légende du panneau");
        check(scene.View.Units.Count(unit => unit.Side == Side.Player) == 4 && scene.View.Units.All(unit => unit.Side != Side.Hostile)
            && scene.DrawnUnits.Select(unit => unit.Id).Order().SequenceEqual(scene.View.Units.Select(unit => unit.Id).Order()),
            $"observation tactique au départ : unités dessinées = vue du Joueur rendue par le moteur ({Ids(scene.DrawnUnits)}) ; quatre soldats, aucun Hostile connu (aucune déclaration)");

        // Obstacles à leur hauteur réelle : cases bloquées à BlockHeightMm, murs à la hauteur pleine ; obstacles bas en
        // brique claire, couleur écrite ici en clair.
        var lowColor = new Color(0.74f, 0.47f, 0.38f);
        List<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> blocks = scene.DrawnObstacles.Where(volume => volume.Edge is null).ToList();
        List<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> walls = scene.DrawnObstacles.Where(volume => volume.Edge is not null).ToList();
        int blocked = AllCells(scene).Count(map.IsBlocked);
        bool blocksTrue = blocks.Count == blocked && blocks.All(volume => volume.HeightMm == map.BlockHeightMm(volume.Cell)
            && (volume.Color == lowColor) == (map.BlockHeightMm(volume.Cell) < TacticalMap.FullHeightMm));
        bool wallsFull = walls.Count > 0 && walls.All(volume => volume.HeightMm == TacticalMap.FullHeightMm && volume.Color != lowColor);
        string heights = string.Join(", ", blocks.GroupBy(volume => volume.HeightMm).OrderBy(group => group.Key)
            .Select(group => $"{group.Count()} à {group.Key:0} mm{(group.First().Color == lowColor ? " (bas)" : string.Empty)}"));
        check(blocksTrue && wallsFull && blocks.Any(volume => volume.HeightMm < TacticalMap.FullHeightMm)
            && blocks.Any(volume => volume.HeightMm == TacticalMap.FullHeightMm),
            $"obstacles dessinés à leur hauteur (touche 0) : {blocks.Count} cases bloquées sur {blocked} ({heights}), obstacles bas reconnaissables à leur couleur ; {walls.Count} murs à {TacticalMap.FullHeightMm} mm");

        // Abris lisibles : un volume plus haut qui cache le dessus d'un obstacle bas est atténué, comme celui qui cache une
        // unité. Vue de départ, sans survol ni sélection : la caisse (2,7) et le mur (3,8), devant P4 ; les murs de clôture
        // (4,8) et (12,8), devant le dessus des caisses (2,7) et (10,6).
        Move(root, away);
        await settle("observation-touche-0-abris");
        var shelters = new HashSet<(GridPosition Cell, Direction? Edge)>
        {
            (new GridPosition(2, 7), null),
            (new GridPosition(3, 8), Direction.S),
            (new GridPosition(4, 8), Direction.S),
            (new GridPosition(12, 8), Direction.S),
        };
        string faded = string.Join(" ", scene.MaskingVolumes.Select(volume => $"{volume.Cell}{volume.Edge}"));
        check(scene.Hovered is null && scene.Selected is null && scene.MaskingVolumes.SetEquals(shelters),
            $"abris lisibles (touche 0, vue de départ) : volumes atténués {faded} ; attendus (2,7) et (3,8)S, qui cachent P4, (4,8)S et (12,8)S, murs de clôture qui cachent le dessus des caisses (2,7) et (10,6)");

        // Rangée d'actions : trois boutons de posture et deux de pivot, distincts de la rotation de la vue ; masquée sans sélection.
        var tips = new Dictionary<Posture, string>
        {
            [Posture.Standing] = "Se mettre debout (D)",
            [Posture.Kneeling] = "Se mettre à genou (G)",
            [Posture.Prone] = "Se coucher (C)",
        };
        bool buttons = ui.PostureButtons.Count == 3
            && tips.All(pair => ui.PostureButtons.TryGetValue(pair.Key, out Button? button) && button.TooltipText == pair.Value)
            && ui.PivotLeftButton.TooltipText == "Pivoter le soldat d'un huitième de tour à gauche (Z)"
            && ui.PivotRightButton.TooltipText == "Pivoter le soldat d'un huitième de tour à droite (X)"
            && ui.RotateLeftButton.TooltipText == "Tourner la vue à gauche (Q)" && ui.RotateRightButton.TooltipText == "Tourner la vue à droite (E)";
        check(buttons && !ui.ActionBar.Visible && ui.ActionsText.Length == 0,
            "rangée d'actions : boutons debout (D), à genou (G), couché (C), pivoter le soldat à gauche (Z) et à droite (X), infobulles distinctes de « Tourner la vue » (Q, E) ; masquée sans unité sélectionnée");

        // Sans sélection, une commande du soldat n'atteint pas le moteur.
        BattleState idle = scene.State;
        PressKey(root, Key.D, Key.D);
        await settle("observation-d-sans-selection");
        check(ReferenceEquals(scene.State, idle) && scene.LastAction is null
            && scene.LastResult.StartsWith("Aucune unité sélectionnée", StringComparison.Ordinal),
            $"touche D sans sélection : état inchangé, rien d'envoyé au moteur, message « {scene.LastResult} »");

        // Modes de ciblage sur le scénario 0 : un point de la silhouette d'un soldat, au-dessus d'une autre case du sol de la
        // carte (premier soldat, dans l'ordre des identifiants, qui en offre un).
        Vector2? SoldierPoint(KnownUnit unit) => PointOnVolume(scene, unit, unit.HeightMm,
            point => scene.Projection.CellAt(point) != unit.Position && map.Contains(scene.Projection.CellAt(point))
                && scene.PickedUnitAt(point, TargetingMode.Normal)?.Id == unit.Id);
        List<KnownUnit> soldiers = scene.View.Units.Where(unit => unit.Side == Side.Player).OrderBy(unit => unit.Id).ToList();
        KnownUnit first = soldiers.FirstOrDefault(unit => SoldierPoint(unit) is not null) ?? soldiers[0];
        if (SoldierPoint(first) is Vector2 point)
        {
            GridPosition ground = scene.Projection.CellAt(point);
            Move(root, away);
            Move(root, point);
            await settle("observation-ciblage-normal");
            GridPosition? normal = scene.Hovered;
            Click(root, ui.TerrainButton.GetGlobalRect().GetCenter());
            Move(root, away);
            Move(root, point);
            await settle("observation-ciblage-terrain");
            GridPosition? terrain = scene.Hovered;
            Click(root, ui.TerrainButton.GetGlobalRect().GetCenter());
            Move(root, away);
            PushAlt(root, pressed: true);
            MoveAlt(root, point, alt: true);
            await settle("observation-ciblage-alt");
            GridPosition? alt = scene.Hovered;
            PushAlt(root, pressed: false);
            MoveAlt(root, away, alt: false);
            MoveAlt(root, point, alt: false);
            await settle("observation-ciblage-retour");
            check(normal == first.Position && terrain == ground && alt == ground && scene.Hovered == first.Position
                && scene.Targeting == TargetingMode.Normal && !ui.TerrainPressed,
                $"modes de ciblage (touche 0) : sur la silhouette de {first.Id} au-dessus de {ground}, mode normal {normal?.ToString() ?? "aucune"} ({first.Position} attendue), bouton Terrain {terrain?.ToString() ?? "aucune"}, Alt {alt?.ToString() ?? "aucune"} ({ground} attendue), retour au mode normal {scene.Hovered?.ToString() ?? "aucune"}");
        }
        else
        {
            check(false, $"modes de ciblage (touche 0) : aucun point de la silhouette de {first.Id} au-dessus d'une autre case du sol");
        }

        // Vue d'un autre camp, au seul panneau de débogage ; le plateau garde la vue du Joueur.
        Move(root, away);
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("observation-debogage");
        foreach (Side side in new[] { Side.Hostile, Side.Neutral })
        {
            Click(root, ui.SideButtons[side].GetGlobalRect().GetCenter());
            await settle($"observation-vue-{side}");
            SideView other = scene.State.ViewOf(side);
            string text = scene.ConsultedViewText;
            check(scene.ConsultedSide == side && ui.SideButtons[side].ButtonPressed && ui.SideButtons.Count(pair => pair.Value.ButtonPressed) == 1
                && text.StartsWith($"Vue du camp {BattleRules.Label(side)} (débogage)", StringComparison.Ordinal)
                && other.Units.All(unit => Names(text, unit.Id.Value)) && text.Split('\n').Length == other.Units.Count + 1
                && scene.DrawnUnits.Select(unit => unit.Id).Order().SequenceEqual(scene.View.Units.Select(unit => unit.Id).Order()),
                $"débogage, vue consultée {BattleRules.Label(side)} (bouton enfoncé : {scene.ConsultedSide}) : {other.Units.Count} unités de State.ViewOf({side}) listées ({Ids(other.Units)}) en {text.Split('\n').Length - 1} lignes, plateau inchangé (vue du Joueur) ; texte « {text.Replace("\n", " / ", StringComparison.Ordinal)} »");
        }

        Click(root, ui.SideButtons[Side.Player].GetGlobalRect().GetCenter());
        await settle("observation-vue-joueur");
        string[] others = data.Units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id.Value).ToArray();
        check(scene.ConsultedSide == Side.Player && scene.ConsultedViewText == "Vue du Joueur : celle du plateau."
            && others.All(id => !Names(scene.ConsultedViewText, id)),
            $"débogage, retour à la vue du Joueur : « {scene.ConsultedViewText} », aucune unité d'un autre camp nommée");
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("observation-debogage-ferme");

        // Sélection d'un soldat : rangée d'actions et champ de vision, d'après le profil que la vue du Joueur donne.
        Click(root, Aim(scene, first.Position));
        await settle("observation-selection");
        KnownUnit chosen = scene.View.Units.Single(unit => unit.Id == first.Id);
        if (chosen.Profile is { } profile)
        {
            string expectedCosts = string.Join(" ; ", Enum.GetValues<Posture>()
                .Select(posture => posture == chosen.Posture ? "actuelle" : CostText(profile.PostureCosts.Of(chosen.Posture, posture)))
                .Concat(Enumerable.Repeat(CostText(new StepCost(profile.RotationTuPerEighth, 0)), 2)));
            check(scene.Selected == chosen.Id && ui.ActionBar.Visible && ui.ShownPosture == chosen.Posture && ui.ActionsText == expectedCosts
                && !ui.ActionBar.GetGlobalRect().Intersects(ui.Banner.GetGlobalRect())
                && !ui.ActionBar.GetGlobalRect().Intersects(ui.EventPanel.GetGlobalRect()),
                $"rangée d'actions de {chosen.Id} ({BattleRules.Label(chosen.Posture)}) : coûts « {ui.ActionsText} », lus dans le profil « {profile.TypeName} » (« {expectedCosts} » attendus), posture courante allumée, au-dessus du bandeau");
            check(scene.FieldOfViewDrawn is { } fov && fov.Unit == chosen.Id && Faces(fov.Axis, chosen.Orientation)
                && Mathf.Abs(fov.SpanDegrees - profile.FieldOfViewDegrees) < 0.5f && Mathf.Abs(fov.RadiusMm - profile.ViewRangeMm) < 1f && fov.Pieces > 0,
                $"champ de vision de {chosen.Id} peint au sol, mesuré sur son arc : {scene.FieldOfViewDrawn?.ToString() ?? "aucun"} ; attendus : axe {Heading(chosen.Orientation)} (face {chosen.Orientation}), ouverture {profile.FieldOfViewDegrees}°, rayon {profile.ViewRangeMm} mm (profil de la vue)");
        }
        else
        {
            check(false, $"rangée d'actions de {chosen.Id} : la vue du Joueur ne donne pas son profil (KnownUnit.Profile vide, moteur MEC-0007 attendu)");
            check(false, $"champ de vision de {chosen.Id} : profil absent de la vue du Joueur (moteur MEC-0007 attendu)");
        }

        await ActionsAsync(tree, scene, chosen.Id, check, settle);

        // Touches 5 à 9 inchangées : obstacles à la hauteur de présentation validée, aucune rangée d'actions.
        PressKey(root, Key.Key8, Key.Key8);
        await settle("observation-touche-8");
        KnownUnit walker = scene.View.Units.First(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit);
        Click(root, Aim(scene, walker.Position));
        await settle("observation-touche-8-selection");
        float presented = 0.95f * scene.Projection.CellWidthMm;
        check(scene.Selected == walker.Id && !ui.ActionBar.Visible && scene.FieldOfViewDrawn is null && scene.DrawnObstacles.Count > 0
            && scene.DrawnObstacles.All(volume => Mathf.Abs(volume.HeightMm - presented) < 0.01f && volume.Color != lowColor),
            $"touche 8 inchangée : {walker.Id} sélectionnée sans rangée d'actions ni champ de vision ; {scene.DrawnObstacles.Count} obstacles à {presented:0} mm (0,95 case), aucun obstacle bas");
        BattleState before = scene.State;
        UnitActionResult expected = BattleRules.ChangePosture(before, walker.Id, Posture.Kneeling);
        int lines = scene.Journal.Count;
        PressKey(root, Key.G, Key.G);
        await settle("observation-touche-8-g");
        check(expected.Refusal == BattleCommandRefusal.NoProfile && scene.LastAction?.Refusal == BattleCommandRefusal.NoProfile
            && ReferenceEquals(scene.State, before) && scene.LastResult == expected.Message && scene.Journal.Count == lines,
            $"touche G sur {walker.Id}, sans profil (touche 8) : refus du moteur « {scene.LastResult} », état et journal inchangés");

        PressKey(root, (Key)'à', Key.Key0);
        await settle("observation-retour-touche-0");
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("observation-retour-debogage");
        Click(root, ui.SideButtons[Side.Hostile].GetGlobalRect().GetCenter());
        PressKey(root, Key.R, Key.R);
        await settle("observation-touche-r");
        bool reset = scene.Scenario == BattleScenarios.Observation && scene.ConsultedSide == Side.Player && ui.SideButtons[Side.Player].ButtonPressed
            && scene.LastResult.StartsWith("Observation tactique réinitialisée (touche R).", StringComparison.Ordinal) && scene.Selected is null;
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        PressKey(root, Key.Escape, Key.Escape);
        await settle("observation-touche-echap");
        check(reset && tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche R (touche 0) : observation tactique réinitialisée, vue consultée revenue au Joueur ; touche Échap : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles de l'observation tactique, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Actions du soldat sélectionné et découvertes, contre le moteur MEC-0007 (lot 1T) : chaque action passe par
    /// l'interface (bouton ou touche) et son effet est comparé au résultat que le moteur rend pour l'état d'avant. Puis la
    /// procédure de validation manuelle du README (« Observation tactique »), jouée telle qu'écrite : objectifs 1 à 8 du
    /// scénario exact, chacun depuis l'état de départ (R) ; les faits écrits au README (pas, cases, TU, sources, textes)
    /// sont aussi comparés en clair.
    /// </summary>
    private static async Task ActionsAsync(SceneTree tree, BattleScene scene, UnitId soldier, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        BattleInterface ui = scene.Interface;

        // Non-fuite (touche 0) : à chaque point de contrôle (après chaque action, chaque pas rejoué, chaque survol, chaque
        // R), aucun texte de l'interface ne nomme une unité non-Joueur que le Joueur n'a pas connue depuis le dernier R
        // (vue rendue par le moteur, rencontres comprises). Seule la vue d'un autre camp consultée au débogage (M7-C10)
        // est exclue. Les fuites relevées sont rapportées ensemble, à la fin.
        string[] others = BattleScenarios.For(BattleScenarios.Observation).Units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id.Value).ToArray();
        var revealed = new HashSet<string>();
        var leaks = new List<string>();
        int watched = 0;
        void Reveal(IEnumerable<KnownUnit> units) => revealed.UnionWith(units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id.Value));
        void Watch(string when)
        {
            watched++;
            Reveal(scene.View.Units);
            List<string> texts = UiTexts(scene).Where(text => scene.ConsultedSide == Side.Player || text != scene.ConsultedViewText).ToList();
            string[] leaked = others.Where(id => !revealed.Contains(id) && texts.Any(text => Names(text, id))).ToArray();
            if (leaked.Length > 0)
            {
                leaks.Add($"{when} : {string.Join(", ", leaked)}");
            }
        }

        Watch("début des actions");

        // Action par l'interface ; attendu : résultat du moteur sur l'état d'avant. Rend ce résultat et un constat.
        async Task<(UnitActionResult Expected, bool Same)> Act(Func<BattleState, UnitActionResult> engine, Action input, string capture)
        {
            BattleState before = scene.State;
            UnitActionResult expected = engine(before);
            int lines = scene.Journal.Count;
            input();
            await settle(capture);
            Reveal(expected.View.Units);
            Reveal(expected.Encountered);
            Watch(capture);
            KnownUnit? known = scene.View.Units.FirstOrDefault(unit => unit.Id == expected.Unit);
            bool same = scene.LastAction is { } done && done.Unit == expected.Unit && done.Kind == expected.Kind
                && done.Refusal == expected.Refusal && done.ActionRefusal == expected.ActionRefusal && done.Cost == expected.Cost
                && scene.View.Units.SequenceEqual(expected.View.Units, KnownUnitComparer.Instance)
                && scene.LastResult == expected.Message && scene.MessageText == expected.Message
                && (expected.Refusal == BattleCommandRefusal.None
                    ? scene.Journal.Count == lines + 1 && scene.Journal[^1] == expected.Message
                    : scene.Journal.Count == lines)
                && (expected.Accepted || expected.RevealedByObstruction.Count > 0 || ReferenceEquals(scene.State, before))
                && scene.Spotted.SequenceEqual(expected.Sighted.Select(unit => unit.Id))
                && known is not null && scene.DrawnShapeOf(expected.Unit) is { } painted
                && Mathf.Abs(painted.WidthMm - known.WidthMm) < 0.5f && Mathf.Abs(painted.DepthMm - known.DepthMm) < 0.5f
                && Mathf.Abs(painted.HeightMm - known.HeightMm) < 0.5f && Faces(painted.Forward, known.Orientation) && ui.ShownPosture == known.Posture;
            return (expected, same);
        }

        // Coût affiché par la rangée d'actions avant une action (lu dans le profil de la vue), pour le comparer au coût que
        // le moteur débite : postures dans l'ordre de l'énumération, puis pivots à gauche et à droite.
        string ShownCost(int slot) => ui.ActionsText.Split(" ; ") is { Length: 5 } slots ? slots[slot] : "?";
        int Slot(Posture posture) => Array.IndexOf(Enum.GetValues<Posture>(), posture);
        string Debited(UnitActionResult result) => result.Cost is { } cost ? CostText(cost) : "aucun";

        string Shape(UnitId id) => scene.View.Units.SingleOrDefault(unit => unit.Id == id) is { } unit
            ? $"{BattleRules.Label(unit.Posture)}, {unit.WidthMm} × {unit.DepthMm} × {unit.HeightMm} mm, face {unit.Orientation}, {unit.Resources?.Tu} TU"
            : "absente de la vue";

        string kneelShown = ShownCost(Slot(Posture.Kneeling));
        (UnitActionResult kneel, bool kneelSame) = await Act(state => BattleRules.ChangePosture(state, soldier, Posture.Kneeling),
            () => Click(root, ui.PostureButtons[Posture.Kneeling].GetGlobalRect().GetCenter()), "observation-bouton-a-genou");
        check(kneelSame && kneel.Accepted && kneelShown == Debited(kneel),
            $"bouton « à genou » : {soldier} {Shape(soldier)} ; même résultat que le moteur (acceptée {kneel.Accepted}), coût affiché avant l'action « {kneelShown} », débité « {Debited(kneel)} » ; message « {scene.LastResult} » au journal ; forme peinte (emprise, hauteur, face) aux dimensions de la vue");

        string proneShown = ShownCost(Slot(Posture.Prone));
        (UnitActionResult prone, bool proneSame) = await Act(state => BattleRules.ChangePosture(state, soldier, Posture.Prone),
            () => PressKey(root, Key.C, Key.C), "observation-touche-c");
        string proneShape = Shape(soldier);
        string standShown = ShownCost(Slot(Posture.Standing));
        (UnitActionResult stand, bool standSame) = await Act(state => BattleRules.ChangePosture(state, soldier, Posture.Standing),
            () => PressKey(root, Key.D, Key.D), "observation-touche-d");
        check(proneSame && standSame && proneShown == Debited(prone) && standShown == Debited(stand),
            $"touches C puis D : {soldier} couché ({proneShape}, acceptée {prone.Accepted}, coût affiché « {proneShown} », débité « {Debited(prone)} »), puis debout ({Shape(soldier)}, acceptée {stand.Accepted}, affiché « {standShown} », débité « {Debited(stand)} ») ; mêmes résultats que le moteur, formes peintes aux dimensions de la vue");

        (UnitActionResult again, bool againSame) = await Act(state => BattleRules.ChangePosture(state, soldier, Posture.Standing),
            () => PressKey(root, Key.D, Key.D), "observation-touche-d-inchangee");
        check(againSame && again.ActionRefusal == ActionRefusal.Unchanged,
            $"touche D, déjà debout : refus du moteur ({again.ActionRefusal}), état inchangé, message « {scene.LastResult} »");

        Direction facing = scene.View.Units.Single(unit => unit.Id == soldier).Orientation;
        string rightShown = ShownCost(4);
        (UnitActionResult right, bool rightSame) = await Act(state => BattleRules.Rotate(state, soldier, (Direction)(((int)facing + 1) % 8)),
            () => Click(root, ui.PivotRightButton.GetGlobalRect().GetCenter()), "observation-bouton-pivot-droite");
        Direction turned = scene.View.Units.Single(unit => unit.Id == soldier).Orientation;
        bool fovFollows = FieldOfViewFaces(scene, turned);
        string leftShown = ShownCost(3);
        (UnitActionResult left, bool leftSame) = await Act(state => BattleRules.Rotate(state, soldier, (Direction)(((int)facing + 7 + (right.Accepted ? 1 : 0)) % 8)),
            () => PressKey(root, Key.Z, Key.Z), "observation-touche-z");
        check(rightSame && leftSame && right.Accepted && fovFollows && rightShown == Debited(right) && (!left.Accepted || leftShown == Debited(left)),
            $"bouton « pivoter à droite » puis touche Z : {soldier} de {facing} à {turned} (acceptée {right.Accepted}, coût affiché « {rightShown} », débité « {Debited(right)} »), champ de vision peint tourné avec lui ({(fovFollows ? "oui" : "NON")}), puis {scene.View.Units.Single(unit => unit.Id == soldier).Orientation} (acceptée {left.Accepted}, affiché « {leftShown} », débité « {Debited(left)} ») ; mêmes résultats que le moteur");

        // Ctrl+Z (annuler, par réflexe) : aucune action ne part, rien n'est envoyé au moteur.
        BattleState beforeShortcut = scene.State;
        UnitActionResult? lastBeforeShortcut = scene.LastAction;
        PressKey(root, Key.Z, Key.Z, ctrl: true);
        await settle("observation-ctrl-z");
        check(ReferenceEquals(scene.State, beforeShortcut) && ReferenceEquals(scene.LastAction, lastBeforeShortcut),
            "Ctrl+Z sur le soldat sélectionné : aucune action, état inchangé (les commandes D, G, C, Z et X ignorent Ctrl et Cmd)");

        // Procédure de validation manuelle du README, sur le scénario exact.
        var p1 = new UnitId("P1");
        var p2 = new UnitId("P2");
        var p3 = new UnitId("P3");
        var p4 = new UnitId("P4");
        var h1 = new UnitId("H1");
        var h2 = new UnitId("H2");
        var h3 = new UnitId("H3");
        var h3Cell = new GridPosition(12, 7);
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);

        // Touche R : état de départ.
        async Task Restart(string capture)
        {
            PressKey(root, Key.R, Key.R);
            await settle(capture);
            revealed.Clear();
            Watch(capture);
        }

        // Clic sur la case d'un soldat du Joueur : sélection.
        async Task<bool> Pick(UnitId id, string capture)
        {
            Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == id).Position));
            await settle(capture);
            return scene.Selected == id;
        }

        // Survol d'une unité dessinée, sur sa silhouette : étiquette de survol (vide si aucun point ne la vise).
        async Task<string> HoverOn(UnitId id, string capture)
        {
            KnownUnit target = scene.View.Units.Single(unit => unit.Id == id);
            Vector2? over = PointOnVolume(scene, target, target.HeightMm, point => scene.PickedUnitAt(point)?.Id == id);
            Move(root, away);
            if (over is Vector2 point)
            {
                Move(root, point);
            }

            await settle(capture);
            Watch(capture);
            return over is null ? string.Empty : scene.HoverDetailText;
        }

        // Ordre de marche par un clic sur la case visée, rejoué pas à pas (horloge arrêtée) : rend le résultat attendu du
        // moteur sur l'état d'avant le clic et, pour chaque pas montré, les unités non-Joueur montrées, celles marquées « ! »
        // au dessin, et le bandeau d'événements.
        bool previewClearedInReplay = true;
        async Task<(WalkResult Expected, List<(string Shown, string Marked, string Events)> Frames)> WalkTo(UnitId walker, GridPosition cell, string capture)
        {
            WalkResult expected = BattleRules.OrderWalk(scene.State, walker, cell);

            // L'ordre est exécuté d'un bloc : tout ce qu'il fait connaître au Joueur l'est dès le clic.
            foreach (WalkStepReport step in expected.Steps)
            {
                Reveal(step.View.Units);
                Reveal(step.Encountered.Select(met => met.Unit));
                Reveal(step.RevealedByObstruction.Select(met => met.Unit));
            }

            Reveal(expected.State.ViewOf(Side.Player).Units);
            scene.ReplayClockRunning = false;
            Click(root, Aim(scene, cell));
            await settle($"{capture}-pas-1");
            var frames = new List<(string Shown, string Marked, string Events)>();
            while (scene.Replaying && frames.Count <= expected.Steps.Count)
            {
                // Pendant la relecture, l'aperçu de marche est effacé (LOT-1U, M9-C07).
                previewClearedInReplay &= scene.Preview is null && scene.PreviewText.Length == 0 && scene.PreviewRoute.Count == 0;
                Watch($"{capture}-pas-{frames.Count + 1}");
                frames.Add((Ids(scene.DisplayedUnits.Where(unit => unit.Side != Side.Player)),
                    string.Join(" ", scene.SpottedDrawn.Select(id => id.Value).Order()), scene.EventsText));
                scene.AdvanceReplay();
                await settle(scene.Replaying ? $"{capture}-pas-{frames.Count + 1}" : capture);
            }

            scene.ReplayClockRunning = true;
            Watch(capture);
            return (expected, frames);
        }

        // Chaque pas montré : unités de la vue après le pas, repères des seules unités repérées pendant ce pas, titre et
        // message du pas, cause de l'interruption au seul pas où la marche s'arrête ; état final et journal du moteur.
        bool Replayed(WalkResult expected, List<(string Shown, string Marked, string Events)> frames) =>
            expected.Accepted && frames.Count == expected.Steps.Count && frames.Count > 0
            && frames.Zip(expected.Steps).All(pair =>
                pair.First.Shown == Ids(pair.Second.View.Units.Where(unit => unit.Side != Side.Player))
                && pair.First.Marked == string.Join(" ", pair.Second.Sighted.Select(unit => unit.Id.Value).Order())
                && pair.First.Events.StartsWith($"Relecture de l'ordre de {expected.Unit} : pas {pair.Second.Index + 1} sur {expected.Order!.Path!.Steps.Count}\n{string.Join("\n", [pair.Second.Outcome.Message, .. pair.Second.Events])}\n", StringComparison.Ordinal)
                && pair.First.Events.Contains("\nMarche interrompue", StringComparison.Ordinal) == (expected.Interruption?.StepIndex == pair.Second.Index))
            && !scene.Replaying && scene.LastResult == expected.Message && scene.Journal[^1] == expected.Message
            && scene.JournalEntries[^1].SequenceEqual(expected.Lines)
            && scene.View.Units.SequenceEqual(expected.State.ViewOf(Side.Player).Units, KnownUnitComparer.Instance);

        // Objectif 1 : P2 avance dans le chemin vers (3,10) ; H2 apparaît au dernier pas, sans interruption.
        await Restart("observation-objectif-1-r");
        bool p2Picked = await Pick(p2, "observation-objectif-1-p2");
        (WalkResult lane, List<(string Shown, string Marked, string Events)> laneFrames) = await WalkTo(p2, new GridPosition(3, 10), "observation-objectif-1-h2");
        string laneHeadline = ui.EventHeadline.Text;
        string laneDetails = ui.EventDetails.Text;
        bool h2Marked = scene.SpottedDrawn.Contains(h2);
        string h2Hover = await HoverOn(h2, "observation-objectif-1-survol-h2");
        check(p2Picked && Replayed(lane, laneFrames) && lane.Interruption is null && lane.Order!.Path!.Steps.SequenceEqual([Direction.E, Direction.E])
            && laneFrames.Select(frame => frame.Marked).SequenceEqual(["", "H2"]) && laneFrames[1].Events.Contains("\nPas 2 : H2 repérée (vue).\n", StringComparison.Ordinal)
            && Known(scene.View.Units) == "H2[Sight]" && IsAt(scene, p2, new GridPosition(3, 10), Direction.E, 52, 96)
            && laneHeadline == "Événements de l'ordre de P2 :" && laneDetails == "Pas 2 : H2 repérée (vue)." && h2Marked
            && h2Hover == "H2 — Hostile\nconsciente apte, debout\nSource : vue",
            $"objectif 1 : P2, puis (3,10) : relecture du pas 1 sans découverte, puis du pas 2, où H2 apparaît en (15,10), marquée « ! » (« Pas 2 : H2 repérée (vue). ») ; destination atteinte, sans interruption ; P2 en (3,10), 52 TU, 96 d'énergie ; bandeau « {laneHeadline} {laneDetails} » ; survol de H2 : « {h2Hover.Replace('\n', ' ')} » ({lane.Message})");

        // Objectifs 2, 3 et 8 : P1 longe la ferme vers (11,1) ; N1 et le corps C1 (tête en (15,1), corps sur (14,1) depuis
        // l'ancrage du couché), ensemble au pas 1, sans interrompre (gabarit couché de 1 800 mm) ; H1 au pas 7, en (8,1),
        // qui interrompt la marche ; H4, couché derrière le muret, jamais montré.
        await Restart("observation-objectif-2-r");
        bool p1Picked = await Pick(p1, "observation-objectif-2-p1");
        (WalkResult skirt, List<(string Shown, string Marked, string Events)> skirtFrames) = await WalkTo(p1, new GridPosition(11, 1), "observation-objectif-3-interruption");
        string skirtHeadline = ui.EventHeadline.Text;
        string skirtDetails = ui.EventDetails.Text;
        bool h1Marked = string.Join(" ", scene.SpottedDrawn.Select(id => id.Value).Order()) == "C1 H1 N1";
        string h1Hover = await HoverOn(h1, "observation-objectif-2-survol-h1");
        WalkInterruption? stop = skirt.Interruption;
        check(p1Picked && Replayed(skirt, skirtFrames) && skirt.Order!.Path!.Steps.Count == 10 && skirt.Steps.Count == 7 && skirt.Steps.All(step => step.Outcome.Accepted)
            && skirtFrames.Select(frame => frame.Marked).SequenceEqual(["C1 N1", "", "", "", "", "", "H1"])
            && skirtFrames.Take(6).All(frame => !Names(frame.Shown, "H1")) && skirtFrames.All(frame => !Names(frame.Shown, "H4"))
            && stop is { StepIndex: 6 } && stop.Enemies.SequenceEqual([h1]) && skirtFrames[6].Events.Contains($"\nPas 7 : H1 repérée (vue).\n{stop.Message}\n", StringComparison.Ordinal)
            && skirtHeadline == "Marche de P1 interrompue au pas 7 sur 10 : ennemi repéré." && skirtDetails == stop.Message + "\nRessources restantes de P1 : 32 / 60 TU, 86 / 100 d'énergie.\nPas 1 : C1, N1 repérées (vue).\nPas 7 : H1 repérée (vue)."
            && Known(scene.View.Units) == "C1[Sight] H1[Sight] N1[Sight]" && IsAt(scene, p1, new GridPosition(8, 1), Direction.E, 32, 86)
            && h1Marked && h1Hover == "H1 — Hostile\nconsciente apte, debout\nSource : vue",
            $"objectifs 2, 3 et 8 : P1, puis (11,1) (10 pas prévus) : N1 et le corps C1 repérées ensemble au pas 1 (« Pas 1 : C1, N1 repérées (vue). »), sans interruption ; au pas 7, en (8,1), H1 repérée, cause « {stop?.Message} » montrée à ce pas, la relecture s'arrête ; H4 jamais montrée ; 7 pas payés : P1 en (8,1), 32 TU, 86 d'énergie ; bandeau « {skirtHeadline} » puis « {skirtDetails.Replace('\n', ' ')} » ; N1, C1 et H1 marquées « ! » après la relecture ; survol de H1 : « {h1Hover.Replace('\n', ' ')} » ({skirt.Message})");

        // Aperçu de l'ordre de marche (LOT-1U, tranche U1, M9-C07, critères U1 de la fiche MEC-0009) : survoler une case de la
        // zone de l'unité sélectionnée montre le trajet, le coût, les ressources restantes, l'orientation finale et le mode ;
        // tout est égal à BattleRules.PreviewWalk, puis au résultat de l'ordre que le clic exécute ; le survol ne change rien.
        // Volume final prévu relevé au dessin du dernier survol : il n'existe que pour la reptation (U2).
        CrawlVolumeMark? shownVolume = null;
        async Task<(WalkPreview? Shown, string Text, IReadOnlyList<GridPosition> Route, (Direction Facing, Vector2 Arrow)? Arrow)> PreviewAt(
            GridPosition cell, string capture)
        {
            Move(root, away);
            Move(root, Aim(scene, cell));
            await settle(capture);
            Watch(capture);
            shownVolume = scene.PreviewVolume;
            return (scene.Preview, scene.PreviewText, scene.PreviewRoute, scene.PreviewArrow);
        }

        bool PreviewMatches(WalkPreview expected, (WalkPreview? Shown, string Text, IReadOnlyList<GridPosition> Route, (Direction Facing, Vector2 Arrow)? Arrow) shown) =>
            expected.Accepted && shown.Shown is { Accepted: true } preview
            && preview.Destination == expected.Destination && preview.Path!.Steps.SequenceEqual(expected.Path!.Steps)
            && preview.Path.Tu == expected.Path.Tu && preview.Path.Energy == expected.Path.Energy && preview.Mode == expected.Mode
            && preview.Posture == expected.Posture && preview.Route.SequenceEqual(expected.Route)
            && preview.TuRemaining == expected.TuRemaining && preview.EnergyRemaining == expected.EnergyRemaining
            && preview.FinalOrientation == expected.FinalOrientation
            && shown.Text == string.Join("\n", BattleBoard.PreviewLines(expected))
            && shown.Text.Contains($"{BattleRules.Label(expected.Mode!.Value)} ({BattleRules.Label(expected.Posture!.Value)}) : {expected.Path.Steps.Count} pas", StringComparison.Ordinal)
            && shown.Text.Contains($"Coût : {expected.Path.Tu} TU, {expected.Path.Energy} énergie", StringComparison.Ordinal)
            && shown.Text.Contains($"Restant : {expected.TuRemaining} TU, {expected.EnergyRemaining} énergie", StringComparison.Ordinal)
            && shown.Text.Contains($"Orientation finale : {expected.FinalOrientation}", StringComparison.Ordinal)
            && shown.Route.SequenceEqual(expected.Route)
            && shown.Arrow is { } arrow && arrow.Facing == expected.FinalOrientation && Mathf.Abs(arrow.Arrow.Length() - 1f) < 0.001f;

        // Aucune trace d'aperçu : ni sa valeur, ni son cartouche, ni son trait, ni sa flèche.
        bool NoPreview() => scene.Preview is null && scene.PreviewText.Length == 0 && scene.PreviewRoute.Count == 0 && scene.PreviewArrow is null
            && scene.PreviewVolume is null;

        // P3, debout : un trajet en L (deux pas diagonaux) vers (4,3), égal à l'aperçu du moteur ; le survol ne change rien.
        await Restart("observation-apercu-r");
        bool previewP3Picked = await Pick(p3, "observation-apercu-p3");
        BattleState beforePreview = scene.State;
        string beforePreviewMessage = scene.LastResult;
        int beforePreviewJournal = scene.Journal.Count;
        var previewCell = new GridPosition(4, 3);
        WalkPreview expectedP3 = BattleRules.PreviewWalk(beforePreview, p3, previewCell);
        var shownP3 = await PreviewAt(previewCell, "observation-apercu-p3-survol");
        bool p3Matches = PreviewMatches(expectedP3, shownP3) && shownVolume is null;
        bool p3Cached = ReferenceEquals(scene.Preview, shownP3.Shown);
        bool p3Quiet = ReferenceEquals(scene.State, beforePreview) && scene.LastWalk is null && scene.LastAction is null && scene.Trace.Count == 0
            && scene.LastResult == beforePreviewMessage && scene.Journal.Count == beforePreviewJournal && scene.Selected == p3 && !scene.Replaying;
        bool p3Walking = expectedP3.Mode == LocomotionMode.Walk && expectedP3.Posture == Posture.Standing && expectedP3.Route.Count > expectedP3.Path!.Steps.Count + 1
            && expectedP3.Path.Steps.All(step => (int)step % 2 == 1);
        previewClearedInReplay = true;
        (WalkResult p3Ordered, _) = await WalkTo(p3, previewCell, "observation-apercu-p3-ordre");
        bool p3Executed = p3Ordered.Accepted && p3Ordered.Interruption is null && p3Ordered.Order!.Path!.Steps.SequenceEqual(expectedP3.Path!.Steps)
            && p3Ordered.Order.Path.Tu == expectedP3.Path.Tu && p3Ordered.Order.Path.Energy == expectedP3.Path.Energy
            && IsAt(scene, p3, previewCell, expectedP3.FinalOrientation!.Value, expectedP3.TuRemaining, expectedP3.EnergyRemaining)
            && scene.Trace.SequenceEqual(expectedP3.Route) && scene.View.Units.Single(unit => unit.Id == p3).Posture == Posture.Standing;
        check(previewP3Picked && p3Matches && p3Cached && p3Quiet && p3Walking && p3Executed && previewClearedInReplay && NoPreview(),
            $"aperçu de P3, debout, vers {previewCell} : « {shownP3.Text.Replace("\n", " ; ", StringComparison.Ordinal)} », trait de {shownP3.Route.Count} cases (en L pour les diagonales), flèche vers {expectedP3.FinalOrientation}, égal à BattleRules.PreviewWalk (en cache, état et message inchangés par le survol) ; l'ordre exécuté ensuite a le même chemin, le même coût, la même position et la même orientation (trace = trajet prévu) ; aperçu effacé pendant la relecture et à l'arrivée ({p3Ordered.Message})");

        // P4, agenouillé : marche basse à 6 TU et 3 d'énergie par pas orthogonal, posture non modifiée ; aperçu égal au moteur.
        await Restart("observation-apercu-r2");
        bool previewP4Picked = await Pick(p4, "observation-apercu-p4");
        BattleState kneelingBefore = scene.State;
        var oneStep = new GridPosition(1, 8);
        var diagonalStep = new GridPosition(2, 8);
        WalkPreview expectedOne = BattleRules.PreviewWalk(kneelingBefore, p4, oneStep);
        WalkPreview expectedDiagonal = BattleRules.PreviewWalk(kneelingBefore, p4, diagonalStep);
        var shownDiagonal = await PreviewAt(diagonalStep, "observation-apercu-p4-diagonale");
        bool diagonalMatches = PreviewMatches(expectedDiagonal, shownDiagonal) && shownVolume is null && expectedDiagonal.Path!.Steps.Count == 1
            && expectedDiagonal.Path.Tu == 9 && expectedDiagonal.Path.Energy == 5 && expectedDiagonal.Route.Count == 3;
        var shownOne = await PreviewAt(oneStep, "observation-apercu-p4-un-pas");
        bool oneMatches = PreviewMatches(expectedOne, shownOne) && shownVolume is null && expectedOne.Mode == LocomotionMode.LowWalk && expectedOne.Posture == Posture.Kneeling
            && expectedOne.Path!.Steps.SequenceEqual([Direction.S]) && expectedOne.Path.Tu == 6 && expectedOne.Path.Energy == 3
            && expectedOne.FinalOrientation == Direction.S && shownOne.Text.StartsWith("marche basse (agenouillée) : 1 pas\n", StringComparison.Ordinal)
            && scene.HudText.Contains("  mode de déplacement : marche basse (agenouillée)\n", StringComparison.Ordinal);
        bool p4Quiet = ReferenceEquals(scene.State, kneelingBefore) && scene.LastWalk is null && scene.Trace.Count == 0 && !scene.Replaying;
        previewClearedInReplay = true;
        (WalkResult lowWalk, _) = await WalkTo(p4, oneStep, "observation-apercu-p4-ordre");

        // Adapté au barème de marche basse du profil de la touche 0 (LOT-1U, M9-C01, M9-C02) : l'ordre de P4, agenouillé, n'est
        // plus refusé NotStanding ; l'intention du contrôle reste, aucun redressement automatique : la posture est toujours
        // « à genou » après l'ordre, et le moteur débite 6 TU et 3 d'énergie pour le pas orthogonal.
        bool noAutoStand = lowWalk.Accepted && lowWalk.Order!.Path!.Steps.SequenceEqual(expectedOne.Path!.Steps) && lowWalk.Order.Path.Tu == 6 && lowWalk.Order.Path.Energy == 3
            && IsAt(scene, p4, oneStep, Direction.S, expectedOne.TuRemaining, expectedOne.EnergyRemaining) && expectedOne.TuRemaining == 54 && expectedOne.EnergyRemaining == 97
            && scene.View.Units.Single(unit => unit.Id == p4).Posture == Posture.Kneeling && scene.Trace.SequenceEqual(expectedOne.Route);
        check(previewP4Picked && diagonalMatches && oneMatches && p4Quiet && noAutoStand && previewClearedInReplay && NoPreview(),
            $"aperçu de P4, agenouillé : (2,8) « {shownDiagonal.Text.Replace("\n", " ; ", StringComparison.Ordinal)} » ; (1,8) « {shownOne.Text.Replace("\n", " ; ", StringComparison.Ordinal)} », égaux à BattleRules.PreviewWalk, panneau « mode de déplacement : marche basse (agenouillée) » ; l'ordre vers (1,8) a le même chemin, 6 TU et 3 d'énergie, P4 en (1,8) face S, 54 TU, 97 d'énergie, toujours agenouillé (aucun redressement automatique) ({lowWalk.Message})");

        // Pas d'aperçu hors de la zone, en mode « orienter vers une case », sans unité sélectionnée. Adapté au barème de
        // reptation du profil de la touche 0 (LOT-1U U2, M9-C03, M9-C06) : une unité couchée de ce profil (ici P1) n'est plus
        // refusée NotStanding ; l'intention du contrôle reste, aucun redressement automatique (la posture est toujours
        // « couchée » après l'ordre) et le message de l'ordre est celui du moteur ; l'aperçu, jadis absent, est désormais celui
        // de la reptation, égal au moteur (détail dans le contrôle de la reptation plus bas). Les refus NotStanding des profils
        // sans barème (touches 5 à 9) sont inchangés (contrôles de la bataille principale et de l'essai 7).
        await Restart("observation-apercu-r3");
        bool previewOutPicked = await Pick(p3, "observation-apercu-hors-zone-p3");
        var farCell = new GridPosition(15, 11);
        WalkPreview expectedFar = BattleRules.PreviewWalk(scene.State, p3, farCell);
        var shownFar = await PreviewAt(farCell, "observation-apercu-hors-zone");
        bool outsideNone = expectedFar.Refusal == BattleCommandRefusal.DestinationOutsideZone && !scene.Zone!.Contains(farCell) && scene.Hovered == farCell
            && shownFar.Shown is null && NoPreview();
        await PreviewAt(previewCell, "observation-apercu-avant-orientation");
        bool shownBeforeOrient = scene.Preview is not null && scene.PreviewText.Length > 0;
        PressKey(root, Key.F, Key.F);
        await settle("observation-apercu-orientation");
        bool orientNone = scene.Orienting && NoPreview();
        PressKey(root, Key.Escape, Key.Escape);
        await settle("observation-apercu-orientation-annulee");
        bool backAfterOrient = !scene.Orienting && scene.Preview is not null && scene.PreviewText.Length > 0;
        RightClick(root, Aim(scene, previewCell));
        await settle("observation-apercu-deselection");
        bool deselectedNone = scene.Selected is null && NoPreview();
        await Restart("observation-apercu-r4");
        bool previewProneSelected = await Pick(p1, "observation-apercu-p1");
        (UnitActionResult lyingDown, bool lyingDownSame) = await Act(state => BattleRules.ChangePosture(state, p1, Posture.Prone),
            () => PressKey(root, Key.C, Key.C), "observation-apercu-p1-couche");
        BattleState proneState = scene.State;
        var proneTarget = new GridPosition(2, 1);
        WalkPreview expectedProne = BattleRules.PreviewWalk(proneState, p1, proneTarget);
        var shownProne = await PreviewAt(proneTarget, "observation-apercu-couche");
        bool crawlShown = lyingDown.Accepted && lyingDownSame && scene.Zone is { Accepted: true, Mode: LocomotionMode.Crawl } && PreviewMatches(expectedProne, shownProne)
            && expectedProne.Mode == LocomotionMode.Crawl && expectedProne.Posture == Posture.Prone && shownVolume is not null;
        (WalkResult proneOrdered, _) = await WalkTo(p1, proneTarget, "observation-apercu-couche-ordre");
        KnownUnit crawled = scene.View.Units.Single(unit => unit.Id == p1);
        bool proneOrder = proneOrdered.Accepted && scene.LastResult == proneOrdered.Message && crawled.Posture == Posture.Prone && crawled.Position == proneTarget
            && crawled.Orientation == Direction.E && IsAt(scene, p1, proneTarget, Direction.E, expectedProne.TuRemaining, expectedProne.EnergyRemaining) && NoPreview();
        check(previewOutPicked && outsideNone && shownBeforeOrient && orientNone && backAfterOrient && deselectedNone && previewProneSelected && crawlShown && proneOrder,
            $"aucun aperçu hors de la zone ({farCell}), en mode « orienter vers une case » (il revient à Échap), sans unité sélectionnée ; P1, couché : zone en reptation, aperçu « {shownProne.Text.Replace("\n", " ; ", StringComparison.Ordinal)} » égal au moteur, ordre de reptation exécuté sans redressement ni rotation (« {scene.LastResult} »)");

        // Reptation (LOT-1U, tranche U2, M9-C03, M9-C06, critères U2 de la fiche MEC-0009) : P3, couchée en (2,5) face N (touche
        // 0), a une zone atteignable en mode « reptation » ; survoler une case en montre l'aperçu (trajet, coût, ressources
        // restantes, orientation conservée, flèche) et le volume final prévu (centre, orientation, cases, face), tout égal à
        // BattleRules.PreviewWalk, puis à l'ordre que le clic exécute ; le survol ne change rien. Le recul se vise par la case
        // des jambes, en mode terrain (bouton) ou avec Alt ; en mode normal, la silhouette garde la sélection (arbitrage M2).
        await Restart("reptation-r");
        bool crawlPicked = await Pick(p3, "reptation-p3");
        (UnitActionResult crawlLying, bool crawlLyingSame) = await Act(state => BattleRules.ChangePosture(state, p3, Posture.Prone),
            () => PressKey(root, Key.C, Key.C), "reptation-p3-couche");
        async Task PressTerrainButtonAt(string capture)
        {
            Vector2 buttonCenter = ui.TerrainButton.GetGlobalRect().GetCenter();
            Move(root, buttonCenter);
            Click(root, buttonCenter);
            await settle(capture);
        }

        KnownUnit CrawlerNow() => scene.View.Units.Single(unit => unit.Id == p3);
        int cellMm = scene.View.Map.CellWidthMm;
        BattleState crawlBefore = scene.State;
        var crawlHead = new GridPosition(2, 5);
        var crawlAhead = new GridPosition(2, 4);
        ReachableZone crawlZone = BattleRules.ComputeReachableZone(crawlBefore, p3);
        bool crawlStart = crawlPicked && crawlLyingSame && crawlLying.Accepted && CrawlerNow().Posture == Posture.Prone
            && IsAt(scene, p3, crawlHead, Direction.N, 52, 100);
        bool crawlZoneShown = scene.Zone is { Accepted: true, Mode: LocomotionMode.Crawl } shownZone && crawlZone.Mode == LocomotionMode.Crawl
            && crawlZone.Cells.Count > 0 && shownZone.Cells.SequenceEqual(crawlZone.Cells) && shownZone.Contains(crawlAhead)
            && scene.HudText.Contains("  mode de déplacement : reptation (couchée)\n", StringComparison.Ordinal);

        // Volume final prévu, comparé au moteur : centre (en clair : 750 mm derrière le centre de la case d'arrivée, le long de
        // la face), orientation, sommets de l'emprise de 1 800 × 600, cases et tête (à la case d'arrivée, bout avant du corps).
        (bool Ok, string Text) VolumeMatches(WalkPreview expected, Direction facing, GridPosition head, GridPosition legs)
        {
            Vector2 headCenter = scene.Projection.CellCenterMm(head);
            Vector2 center = LyingSurvey.AnchoredCenter(headCenter, facing);
            GroundPoint? engine = expected.FinalBodyCenter;
            bool engineSame = engine is { } point && new Vector2((float)point.XMm + (cellMm / 2f), (float)point.YMm + (cellMm / 2f)).DistanceTo(center) < 0.5f;
            bool ok = shownVolume is { } mark && engineSame && mark.Facing == facing && mark.Facing == expected.FinalOrientation
                && mark.CenterMm.DistanceTo(center) < 0.5f
                && LyingSurvey.SameCorners(mark.CornersMm, LyingSurvey.Corners(center, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f))
                && mark.Cells.SequenceEqual(expected.FinalCells) && mark.Cells.SequenceEqual([head, legs])
                && mark.HeadMm.DistanceTo(headCenter) < 0.5f;
            return (ok, shownVolume is { } shown
                ? $"volume prévu : centre {LyingSurvey.Offsets([shown.CenterMm], headCenter)} de la case d'arrivée (attendu {LyingSurvey.Offsets([center], headCenter)}), face {shown.Facing}, sommets relatifs au centre {LyingSurvey.Offsets(shown.CornersMm, shown.CenterMm)}, cases {CellsText(shown.Cells)} (attendues {head} puis {legs}), tête à {LyingSurvey.Offsets([shown.HeadMm], headCenter)} du centre de la case d'arrivée"
                : "aucun volume prévu");
        }

        // Aperçu en avant, vers (2,4) : un pas vers la face, 8 TU et 4 d'énergie (barème du profil), orientation conservée.
        WalkPreview expectedAhead = BattleRules.PreviewWalk(crawlBefore, p3, crawlAhead);
        var shownAhead = await PreviewAt(crawlAhead, "reptation-apercu-avant");
        (bool aheadVolumeOk, string aheadVolumeText) = VolumeMatches(expectedAhead, Direction.N, crawlAhead, crawlHead);
        bool aheadMatches = PreviewMatches(expectedAhead, shownAhead) && expectedAhead.Mode == LocomotionMode.Crawl && expectedAhead.Posture == Posture.Prone
            && expectedAhead.Path!.Steps.SequenceEqual([Direction.N]) && expectedAhead.Path.Tu == 8 && expectedAhead.Path.Energy == 4
            && expectedAhead.FinalOrientation == Direction.N && expectedAhead.TuRemaining == 44 && expectedAhead.EnergyRemaining == 96
            && shownAhead.Text.StartsWith("reptation (couchée) : 1 pas\n", StringComparison.Ordinal)
            && shownAhead.Text.Contains("Orientation finale : N (conservée)", StringComparison.Ordinal)
            && scene.HudText.Contains("  mode de déplacement : reptation (couchée)\n", StringComparison.Ordinal);
        bool aheadQuiet = ReferenceEquals(scene.State, crawlBefore) && scene.LastWalk is null && scene.Trace.Count == 0 && !scene.Replaying && scene.Selected == p3;
        previewClearedInReplay = true;
        (WalkResult aheadOrdered, _) = await WalkTo(p3, crawlAhead, "reptation-ordre-avant");
        KnownUnit crawlerAhead = CrawlerNow();
        bool aheadExecuted = aheadOrdered.Accepted && aheadOrdered.Order!.Path!.Steps.SequenceEqual(expectedAhead.Path!.Steps)
            && aheadOrdered.Order.Path.Tu == expectedAhead.Path.Tu && aheadOrdered.Order.Path.Energy == expectedAhead.Path.Energy
            && IsAt(scene, p3, crawlAhead, Direction.N, expectedAhead.TuRemaining, expectedAhead.EnergyRemaining) && crawlerAhead.Posture == Posture.Prone
            && scene.Trace.SequenceEqual(expectedAhead.Route) && BattleRules.BodyCenter(crawlerAhead, cellMm) == expectedAhead.FinalBodyCenter
            && BattleRules.UnitCells(crawlerAhead).SequenceEqual(expectedAhead.FinalCells) && previewClearedInReplay && NoPreview();
        check(crawlStart && crawlZoneShown && aheadMatches && aheadVolumeOk && aheadQuiet && aheadExecuted,
            $"reptation de P3 (touche 0), couchée en {crawlHead} face N (8 TU) : zone en mode « reptation » égale à celle du moteur ({crawlZone.Cells.Count} cases), panneau « mode de déplacement : reptation (couchée) » ; aperçu vers {crawlAhead} : « {shownAhead.Text.Replace("\n", " ; ", StringComparison.Ordinal)} », trait de {shownAhead.Route.Count} cases, flèche vers N (orientation conservée), égal à BattleRules.PreviewWalk (état inchangé par le survol) ; {aheadVolumeText} ; l'ordre exécuté ensuite a le même chemin, le même coût (attendu : 8 TU, 4 d'énergie, soit 44 TU et 96 d'énergie restants), la même position, la même orientation N, P3 toujours couchée, et le volume réel après l'ordre (centre du moteur, cases) est le volume prévu ({aheadOrdered.Message})");

        // Mode normal inchangé (arbitrage M2) : un point du volume de P3 au-dessus de la case des jambes (2,5) vise P3 ; survol
        // sur sa case (2,4), sans aperçu ; clic : sélection, sans ordre.
        var crawlLegs = BattleRules.UnitCells(crawlerAhead)[1];
        Vector2? overLegs = PointOnVolume(scene, crawlerAhead, crawlerAhead.HeightMm,
            point => scene.Projection.CellAt(point) == crawlLegs && scene.PickedUnitAt(point)?.Id == p3, below: 0.5f);
        bool normalOk = false;
        string normalText = "aucun point du volume au-dessus de la case des jambes";
        if (overLegs is Vector2 legsPoint)
        {
            BattleState beforeNormal = scene.State;
            Move(root, away);
            Move(root, legsPoint);
            await settle("reptation-jambes-normal-survol");
            Watch("reptation-jambes-normal-survol");
            bool hoverOwn = scene.Targeting == TargetingMode.Normal && scene.Hovered == crawlAhead && NoPreview();
            Click(root, legsPoint);
            await settle("reptation-jambes-normal-clic");
            normalOk = hoverOwn && scene.LastClickCell == crawlAhead && scene.Selected == p3 && ReferenceEquals(scene.State, beforeNormal)
                && scene.LastResult == BattleRules.CheckSelection(beforeNormal, p3).Message;
            normalText = $"point du volume de P3 au-dessus de {crawlLegs} : survol {scene.Hovered?.ToString() ?? "aucun"} sans aperçu, clic {scene.LastClickCell?.ToString() ?? "aucun"} « {scene.LastResult} »";
        }

        // Recul par la case des jambes : (2,5), sous les jambes de P3 (tête en (2,4)). Avec Alt tenue : aperçu égal au moteur.
        BattleState crawlMid = scene.State;
        WalkPreview expectedBack = BattleRules.PreviewWalk(crawlMid, p3, crawlLegs);
        Vector2 legsGround = scene.ScreenPointOf(crawlLegs);
        PushAlt(root, pressed: true);
        MoveAlt(root, away, alt: true);
        MoveAlt(root, legsGround, alt: true);
        await settle("reptation-recul-alt-survol");
        Watch("reptation-recul-alt-survol");
        var shownAlt = (scene.Preview, scene.PreviewText, scene.PreviewRoute, scene.PreviewArrow);
        shownVolume = scene.PreviewVolume;
        (bool altVolumeOk, string altVolumeText) = VolumeMatches(expectedBack, Direction.N, crawlLegs, new GridPosition(2, 6));
        bool altOk = scene.Targeting == TargetingMode.Terrain && scene.AltHeld && scene.Hovered == crawlLegs && PreviewMatches(expectedBack, shownAlt) && altVolumeOk
            && ReferenceEquals(scene.State, crawlMid);
        PushAlt(root, pressed: false);
        await settle("reptation-recul-alt-relachee");
        bool altReleased = scene.Targeting == TargetingMode.Normal && !scene.AltHeld;

        // Mode terrain (bouton) : survol de la case des jambes, aperçu du recul (un pas vers l'arrière, 10 TU et 5 d'énergie,
        // orientation N conservée), puis clic : ordre exécuté égal à l'aperçu.
        await PressTerrainButtonAt("reptation-recul-terrain-bouton");
        var shownBack = await PreviewAt(crawlLegs, "reptation-recul-terrain-survol");
        (bool backVolumeOk, string backVolumeText) = VolumeMatches(expectedBack, Direction.N, crawlLegs, new GridPosition(2, 6));
        bool backMatches = scene.Targeting == TargetingMode.Terrain && scene.Hovered == crawlLegs && PreviewMatches(expectedBack, shownBack) && backVolumeOk
            && expectedBack.Mode == LocomotionMode.Crawl && expectedBack.Path!.Steps.SequenceEqual([Direction.S]) && expectedBack.Path.Tu == 10 && expectedBack.Path.Energy == 5
            && expectedBack.FinalOrientation == Direction.N && expectedBack.TuRemaining == 34 && expectedBack.EnergyRemaining == 91
            && shownBack.Text.Contains("Orientation finale : N (conservée)", StringComparison.Ordinal) && ReferenceEquals(scene.State, crawlMid);
        previewClearedInReplay = true;
        (WalkResult backOrdered, _) = await WalkTo(p3, crawlLegs, "reptation-recul-ordre");
        KnownUnit crawlerBack = CrawlerNow();
        bool backExecuted = backOrdered.Accepted && backOrdered.Order!.Path!.Steps.SequenceEqual(expectedBack.Path!.Steps)
            && backOrdered.Order.Path.Tu == expectedBack.Path.Tu && backOrdered.Order.Path.Energy == expectedBack.Path.Energy
            && IsAt(scene, p3, crawlLegs, Direction.N, expectedBack.TuRemaining, expectedBack.EnergyRemaining) && crawlerBack.Posture == Posture.Prone
            && scene.Trace.SequenceEqual(expectedBack.Route) && BattleRules.BodyCenter(crawlerBack, cellMm) == expectedBack.FinalBodyCenter
            && BattleRules.UnitCells(crawlerBack).SequenceEqual(expectedBack.FinalCells) && previewClearedInReplay && NoPreview();
        await PressTerrainButtonAt("reptation-recul-terrain-relache");
        bool backNormalAgain = scene.Targeting == TargetingMode.Normal && !ui.TerrainPressed;
        check(normalOk && altOk && altReleased && backMatches && backExecuted && backNormalAgain,
            $"recul de P3 par la case des jambes ({crawlLegs}, tête en {crawlAhead}) : mode normal inchangé, {normalText} (sélection, aucun ordre) ; Alt tenue (mode terrain) : survol {crawlLegs}, aperçu égal au moteur, {altVolumeText} ; Alt relâchée, mode normal ({altReleased}) ; mode terrain par le bouton : aperçu « {shownBack.Text.Replace("\n", " ; ", StringComparison.Ordinal)} », {backVolumeText} ; clic : ordre de reptation vers l'arrière exécuté comme l'aperçu (attendu : 10 TU, 5 d'énergie, soit 34 TU et 91 d'énergie restants), P3 en {crawlLegs}, face N conservée, toujours couchée ({backOrdered.Message}) ; bouton relâché : mode normal ({backNormalAgain})");

        // Objectifs 5, 7 et 4 : zone de P3 avant ; P4, agenouillé, ne se relève pas tout seul ; debout, il voit H3 par-dessus
        // la caisse, et H3 le voit (vue Hostile, au débogage) ; la case de H3 sort de la zone de P3, qui ne le voit pas ;
        // P4 agenouillé de nouveau : H3 disparaît, ne voit plus P4, et sa case revient dans la zone de P3.
        await Restart("observation-objectif-5-r");
        bool p3First = await Pick(p3, "observation-objectif-7-p3-avant");
        bool zoneBefore = scene.Zone is { Accepted: true } zoneAtStart && zoneAtStart.Contains(h3Cell);

        // Ordre de P4, agenouillé, vers (1,8) : accepté en marche basse (contrôle adapté plus haut, avec l'aperçu) ; la scène
        // est recommencée pour la suite, qui part de P4 en (1,7), à genou, derrière la caisse.
        await Restart("observation-objectif-5-r2");
        bool p4Picked = await Pick(p4, "observation-objectif-5-p4");
        string refusal = lowWalk.Message;
        (UnitActionResult standUp, bool standUpSame) = await Act(state => BattleRules.ChangePosture(state, p4, Posture.Standing),
            () => PressKey(root, Key.D, Key.D), "observation-objectif-5-p4-debout");
        string standHeadline = ui.EventHeadline.Text;
        bool h3Marked = scene.SpottedDrawn.Contains(h3);
        string h3Hover = await HoverOn(h3, "observation-objectif-5-survol-h3");
        Move(root, away);
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        Click(root, ui.SideButtons[Side.Hostile].GetGlobalRect().GetCenter());
        await settle("observation-objectif-5-vue-hostile");
        string hostileStanding = scene.ConsultedViewText;
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("observation-objectif-5-debogage-ferme");
        check(p4Picked && standUpSame && standUp.Accepted && standUp.Cost == new StepCost(4, 0) && Ids(standUp.Sighted) == "H3"
            && standHeadline == "H3 repérée par la vue de P4." && h3Marked && h3Hover == "H3 — Hostile\nconsciente apte, debout\nSource : vue"
            && IsAt(scene, p4, new GridPosition(1, 7), Direction.E, 56, 100) && Known(scene.View.Units) == "H3[Sight]"
            && scene.State.ViewOf(Side.Hostile).Units.Any(unit => unit.Id == p4) && Names(hostileStanding, "P4") && Names(hostileStanding, "P3"),
            $"objectif 5 : P4, agenouillé, à (1,7) derrière la caisse, après la marche basse vers (1,8) : « {refusal} » (pas de redressement automatique, contrôlé avec l'aperçu) ; touche D : debout (4 TU, 56 TU restantes), H3 repérée en (12,7) par-dessus la caisse, marquée « ! », bandeau « {standHeadline} », survol « {h3Hover.Replace('\n', ' ')} » ; débogage, vue Hostile : P3 et P4 vus (« {hostileStanding.Replace("\n", " / ", StringComparison.Ordinal)} »)");
        bool p3Picked = await Pick(p3, "observation-objectif-7-zone-p3");
        ReachableZone shared = BattleRules.ComputeReachableZone(scene.State, p3);
        check(p3First && zoneBefore && p3Picked && scene.Zone is { Accepted: true } zoneShared && zoneShared.Cells.SequenceEqual(shared.Cells) && !shared.Contains(h3Cell)
            && FieldOfViewFaces(scene, Direction.N) && Known(scene.View.Units) == "H3[Sight]" && scene.DrawnUnits.Any(unit => unit.Id == h3),
            $"objectif 7 : au départ, la case {h3Cell} de H3 est dans la zone de P3 ; P4 debout voit H3 : P3, sélectionnée, champ de vision au nord, ne le voit pas, mais H3 reste dessinée (vue du camp) et sa case sort de la zone de P3 ({shared.Cells.Count} cases)");
        bool p4Again = await Pick(p4, "observation-objectif-4-p4");
        (UnitActionResult kneelAgain, bool kneelAgainSame) = await Act(state => BattleRules.ChangePosture(state, p4, Posture.Kneeling),
            () => PressKey(root, Key.G, Key.G), "observation-objectif-4-p4-a-genou");
        string kneelHeadline = ui.EventHeadline.Text;
        string kneelDetails = ui.EventDetails.Text;
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("observation-objectif-4-vue-hostile");
        string hostileKneeling = scene.ConsultedViewText;
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        bool p3Back = await Pick(p3, "observation-objectif-4-zone-p3");
        check(p4Again && kneelAgainSame && kneelAgain.Accepted && kneelAgain.Cost == new StepCost(4, 0) && kneelAgain.Sighted.Count == 0 && kneelAgain.Disappeared.SequenceEqual([h3])
            && kneelHeadline == "Événements de l'action de P4 :" && kneelDetails == "H3 n'est plus visible."
            && Known(scene.View.Units).Length == 0 && scene.DrawnUnits.All(unit => unit.Id != h3)
            && IsAt(scene, p4, new GridPosition(1, 7), Direction.E, 52, 100) && scene.View.Units.Single(unit => unit.Id == p4).Posture == Posture.Kneeling
            && scene.State.ViewOf(Side.Hostile).Units.All(unit => unit.Id != p4) && !Names(hostileKneeling, "P4") && Names(hostileKneeling, "P3")
            && p3Back && scene.Zone is { Accepted: true } zoneAfter && zoneAfter.Contains(h3Cell),
            $"objectif 4 : P4, touche G : à genou derrière la caisse (4 TU, 52 TU restantes) ; « {kneelHeadline} {kneelDetails} », H3 n'est plus dessinée ; débogage, vue Hostile : P3 seul, P4 n'est plus vu (« {hostileKneeling.Replace("\n", " / ", StringComparison.Ordinal)} ») ; P3 : la case {h3Cell} revient dans sa zone (aucune mémoire)");

        // Objectif 6 : P3, face au nord, ne voit rien ; X deux fois (nord-est, puis est) : H3 découvert ; Z : H3 perdu.
        await Restart("observation-objectif-6-r");
        bool p3North = await Pick(p3, "observation-objectif-6-p3-nord");
        bool northEmpty = FieldOfViewFaces(scene, Direction.N) && Known(scene.View.Units).Length == 0;
        (UnitActionResult northEast, bool northEastSame) = await Act(state => BattleRules.Rotate(state, p3, Direction.NE),
            () => PressKey(root, Key.X, Key.X), "observation-objectif-6-p3-nord-est");
        bool nothingNorthEast = northEast.Sighted.Count == 0 && Known(scene.View.Units).Length == 0;
        (UnitActionResult east, bool eastSame) = await Act(state => BattleRules.Rotate(state, p3, Direction.E),
            () => PressKey(root, Key.X, Key.X), "observation-objectif-6-p3-est");
        string eastHeadline = ui.EventHeadline.Text;
        bool eastFov = FieldOfViewFaces(scene, Direction.E);
        string h3East = await HoverOn(h3, "observation-objectif-6-survol-h3");
        check(p3North && northEmpty && northEastSame && eastSame && northEast.Accepted && east.Accepted && nothingNorthEast && Ids(east.Sighted) == "H3"
            && northEast.Cost == new StepCost(1, 0) && east.Cost == new StepCost(1, 0) && IsAt(scene, p3, new GridPosition(2, 5), Direction.E, 58, 100)
            && eastFov && eastHeadline == "H3 repérée par la vue de P3." && scene.SpottedDrawn.Contains(h3) && h3East == "H3 — Hostile\nconsciente apte, debout\nSource : vue",
            $"objectif 6 : P3, face au nord, champ de vision au nord, rien de connu ; touche X : nord-est (1 TU), rien ; touche X : est (1 TU, 58 TU restantes), champ de vision à l'est, H3 repérée dans la cour, bandeau « {eastHeadline} », survol « {h3East.Replace('\n', ' ')} »");
        (UnitActionResult back, bool backSame) = await Act(state => BattleRules.Rotate(state, p3, Direction.NE),
            () => PressKey(root, Key.Z, Key.Z), "observation-objectif-6-p3-retour");
        check(backSame && back.Accepted && back.Disappeared.SequenceEqual([h3]) && Known(scene.View.Units).Length == 0 && scene.DrawnUnits.All(unit => unit.Id != h3)
            && ui.EventDetails.Text == "H3 n'est plus visible.",
            $"objectif 6 : touche Z : P3 revient au nord-est (1 TU) ; H3, hors de son champ, n'est plus dessinée (« {ui.EventDetails.Text} »), sans trace");

        check(watched > 20 && leaks.Count == 0,
            $"non-fuite (touche 0) : à chacun des {watched} points de contrôle (actions, pas rejoués, survols, R), aucun texte de l'interface (message, bandeaux, panneau et journal de débogage, légendes, infobulles, survol, étiquettes) ne nomme une unité de {string.Join(", ", others)} que le Joueur n'a pas connue depuis le dernier R ; vue d'un autre camp consultée au débogage seule exclue (M7-C10)"
            + (leaks.Count > 0 ? $" (fuites : {string.Join(" ; ", leaks)})" : string.Empty));
    }

    /// <summary>
    /// Contrôles de l'emprise couchée (correction du LOT-1T ; décision du propriétaire du 12 décembre 2026 : couché, 600 mm de
    /// large, 1 200 mm de profondeur, 500 mm de haut, « la longueur du corps doit suivre l'orientation du personnage »),
    /// après tous les contrôles antérieurs, inchangés et dans le même ordre. Chaque attendu est écrit en clair d'après ces
    /// valeurs (<see cref="LyingSurvey"/>) et non relu dans la vue : un défaut des données, que la comparaison du dessin à
    /// la vue ne pouvait pas voir, est signalé. Touche 0 : P3 se couche, puis pivote d'un huitième à la fois, par
    /// l'interface (touche X et bouton « pivoter à droite », en alternance), dans les huit orientations, chaque effet
    /// comparé au moteur ; à chaque orientation, forme et emprise peintes, cadre de sélection, champ de vision (parti de
    /// l'aplomb de l'œil du moteur, M7-C02 : au centre de la case depuis l'ancrage du couché, après 450 mm devant ce centre
    /// au LOT-1T v1.1, §4, puis 750 mm aux dernières observations ; rien n'est recalculé ici), ciblage par un
    /// point du grand axe et par un point en travers, hors du corps, là où l'ancienne emprise l'aurait couvert. Puis C1,
    /// corps, et H4, Hostile couché au pied du muret, sont rendus visibles par deux marches de P1 choisies et jouées contre
    /// le moteur. Enfin, le relevé de toutes les unités couchées peintes à chaque image du contrôle, touches 0 et 5 à 9.
    /// Adapté à l'ancrage du couché (décision du propriétaire du 12 décembre 2026 ; gabarit de 1 800 mm), même intention :
    /// emprise, cadre et points de ciblage sont attendus autour du centre du volume, écrit en clair 750 mm derrière le
    /// centre de la case, et l'œil au centre de la case. S'y ajoute, à chaque orientation, un contrôle de l'ancrage : centre
    /// du volume du moteur (<see cref="BattleRules.BodyCenter"/>) égal à cet attendu et emprise peinte autour de lui, cases
    /// du couché (<see cref="BattleRules.UnitCells"/> : sa case, puis la case arrière), mises en évidence par le cadre de
    /// sélection, puis par le curseur quand P3 est survolé (étude de l'ancrage, §2.8).
    /// </summary>
    private static async Task LyingAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle, LyingSurvey survey)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("couche-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"emprise couchée, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        PressKey(root, (Key)'à', Key.Key0);
        await settle("couche-touche-0");
        TacticalMap map = scene.View.Map;
        var p3 = new UnitId("P3");
        KnownUnit start = scene.View.Units.Single(unit => unit.Id == p3);
        Click(root, Aim(scene, start.Position));
        await settle("couche-p3");
        bool picked = scene.Selected == p3;

        // Action par l'interface, comparée au résultat du moteur sur l'état d'avant (comme Act dans ActionsAsync).
        async Task<(UnitActionResult Expected, bool Same)> Act(Func<BattleState, UnitActionResult> engine, Action input, string capture)
        {
            BattleState before = scene.State;
            UnitActionResult expected = engine(before);
            int lines = scene.Journal.Count;
            input();
            await settle(capture);
            bool same = scene.LastAction is { } done && done.Unit == expected.Unit && done.Kind == expected.Kind
                && done.Refusal == expected.Refusal && done.ActionRefusal == expected.ActionRefusal && done.Cost == expected.Cost
                && scene.View.Units.SequenceEqual(expected.View.Units, KnownUnitComparer.Instance)
                && scene.LastResult == expected.Message && scene.MessageText == expected.Message
                && (expected.Refusal == BattleCommandRefusal.None
                    ? scene.Journal.Count == lines + 1 && scene.Journal[^1] == expected.Message
                    : scene.Journal.Count == lines)
                && scene.Spotted.SequenceEqual(expected.Sighted.Select(unit => unit.Id));
            return (expected, same);
        }

        string Data(UnitId id) => scene.View.Units.SingleOrDefault(unit => unit.Id == id) is { } unit
            ? $"{BattleRules.Label(unit.Posture)}, {unit.WidthMm} × {unit.DepthMm} × {unit.HeightMm} mm, face {unit.Orientation}, {unit.Resources?.Tu} TU"
            : "absente de la vue";

        // Pointeur écarté du plateau avant chaque commande : les captures montrent le soldat sans le curseur du survol.
        Move(root, away);
        (UnitActionResult prone, bool proneSame) = await Act(state => BattleRules.ChangePosture(state, p3, Posture.Prone),
            () => PressKey(root, Key.C, Key.C), "couche-p3-touche-c");
        check(picked && proneSame && prone.Accepted && prone.Cost == new StepCost(8, 0)
            && LyingSurvey.DataMatches(scene.View.Units.Single(unit => unit.Id == p3)),
            $"emprise couchée (touche 0) : P3 sélectionnée ({picked}), touche C : couchée (« {scene.LastResult} »), même résultat que le moteur ({proneSame}), 8 TU ; vue : {Data(p3)} ; attendu : couché {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} × {LyingSurvey.HeightMm:0} mm (largeur × profondeur × hauteur, décision du propriétaire du 12 décembre 2026)");

        // Huit orientations, un huitième à la fois vers la droite (sens horaire), de N à N : touche X aux pivots impairs,
        // bouton « pivoter à droite » aux pivots pairs. La mesure 0 est la position couchée de départ, face N.
        Direction first = scene.View.Units.Single(unit => unit.Id == p3).Orientation;
        for (int eighth = 0; eighth <= 8; eighth++)
        {
            var facing = (Direction)(((int)first + eighth) % 8);
            string turned = "position de départ, couchée";
            bool turnedSame = true;
            if (eighth > 0)
            {
                bool byKey = eighth % 2 == 1;
                Move(root, away);
                (UnitActionResult pivot, bool pivotSame) = await Act(state => BattleRules.Rotate(state, p3, facing),
                    byKey ? () => PressKey(root, Key.X, Key.X) : () => Click(root, ui.PivotRightButton.GetGlobalRect().GetCenter()),
                    $"couche-p3-pivot-{eighth}-{facing}");
                turnedSame = pivotSame && pivot.Accepted && pivot.Cost == new StepCost(1, 0);
                turned = $"{(byKey ? "touche X" : "bouton « pivoter à droite »")} : « {scene.LastResult} », même résultat que le moteur ({pivotSame}), coût {Debited(pivot)}";
            }

            KnownUnit lying = scene.View.Units.Single(unit => unit.Id == p3);
            Vector2 cellCenter = scene.Projection.CellCenterMm(lying.Position);

            // Adapté à l'ancrage du couché (même intention) : l'emprise, le cadre et les points de ciblage sont attendus
            // autour du centre du volume, écrit en clair 750 mm derrière le centre de la case, le long de la face.
            Vector2 center = LyingSurvey.AnchoredCenter(cellCenter, facing);
            Vector2 forward = Heading(facing);
            var right = new Vector2(-forward.Y, forward.X);

            // Forme, emprise et cadre de sélection peints, et champ de vision : relevés au dessin, avant tout survol.
            (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)? shape = scene.DrawnShapeOf(p3);
            bool shaped = shape is { } painted && LyingSurvey.Near(painted.WidthMm, LyingSurvey.WidthMm)
                && LyingSurvey.Near(painted.DepthMm, LyingSurvey.LengthMm) && LyingSurvey.Near(painted.HeightMm, LyingSurvey.HeightMm)
                && Faces(painted.Forward, facing);
            bool data = lying.Orientation == facing && LyingSurvey.DataMatches(lying);
            Vector2[]? foot = scene.DrawnFootprintOf(p3);
            bool footed = LyingSurvey.SameCorners(foot, LyingSurvey.Corners(center, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f));
            Vector2[]? box = scene.SelectionFootprint;
            bool boxed = scene.SelectionBoxed == p3 && LyingSurvey.SameCorners(box,
                LyingSurvey.Corners(center, facing, (LyingSurvey.LengthMm / 2f) + SelectionMarginMm, (LyingSurvey.WidthMm / 2f) + SelectionMarginMm));

            // Ancrage du couché (décision du propriétaire du 12 décembre 2026 ; étude de l'ancrage, §2.1, §2.2 et §2.8), au
            // même dessin, pointeur hors du plateau : pose du moteur (BodyCenter) égale au centre attendu en clair, emprise
            // peinte autour d'elle ; cases du couché (UnitCells) : sa case, puis la case arrière, voisine opposée à la face,
            // sur le plateau ; le cadre de sélection met en évidence ces deux cases, le curseur aucune.
            Vector2 engineCenter = BodyCenterOf(scene, lying);
            GridPosition rear = lying.Position.Step(Opposite(facing));
            GridPosition[] cells = [.. BattleRules.UnitCells(lying)];
            GridPosition[] selectionCells = [.. scene.SelectionCells];
            GridPosition[] idleCells = [.. scene.CursorCells];
            bool anchored = engineCenter.DistanceTo(center) < 0.5f
                && LyingSurvey.SameCorners(foot, LyingSurvey.Corners(engineCenter, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f))
                && cells.SequenceEqual([lying.Position, rear]) && map.Contains(rear) && SameCells(selectionCells, cells) && idleCells.Length == 0;

            // Adapté au LOT-1T v1.1 (§4) : l'œil couché n'est plus sur l'axe de la case mais à 450 mm devant son centre,
            // dans le sens de la face ; le sommet du secteur, attendu au centre de la case, est attendu à l'aplomb de cet
            // œil, écrit en clair (même intention : le secteur part des yeux du soldat, sans rien recalculer). Depuis
            // l'ancrage du couché, cet œil est de nouveau au centre de la case (750 mm devant le centre du volume).
            Vector2 eyeGround = cellCenter + (forward * LyingSurvey.EyeForwardMm);
            bool sector = scene.FieldOfViewDrawn is { } fov && fov.Unit == p3 && Faces(fov.Axis, facing)
                && scene.FieldOfViewApexMm is Vector2 apex && apex.DistanceTo(eyeGround) < 0.5f;

            // Silhouette attendue, d'après les valeurs du propriétaire et non le plateau : boîte de l'emprise couchée, du sol
            // à 500 mm, projetée par la vue courante.
            Vector2[] corners = LyingSurvey.Corners(center, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f);
            Vector2[] hull = ScreenHull([.. corners.Select(corner => scene.Projection.Project(corner)),
                .. corners.Select(corner => scene.Projection.Project(corner, LyingSurvey.HeightMm))]);

            // Ciblage le long du grand axe : 500 mm devant le centre du volume, à mi-hauteur ; il vise P3 au survol et au clic.
            Vector2 along = scene.Projection.Project(center + (forward * 500f), LyingSurvey.HeightMm / 2f);
            GridPosition alongGround = scene.Projection.CellAt(along);
            KnownUnit? alongUnit = scene.TargetAt(along, TargetingMode.Normal).Unit;
            Move(root, away);
            Move(root, along);
            await settle($"couche-p3-{facing}-survol-axe");
            GridPosition? alongHovered = scene.Hovered;
            GridPosition[] hoverCells = [.. scene.CursorCells];
            bool hoverPainted = CursorPaintedOn(scene, cells);
            int hoverMarks = scene.CursorMarks.Count;
            bool alongHover = alongHovered == lying.Position && scene.HoverDetailText.StartsWith("P3 — Joueur\n", StringComparison.Ordinal);
            BattleState beforeAlong = scene.State;
            string selected = BattleRules.CheckSelection(beforeAlong, p3).Message;
            Click(root, along);
            await settle($"couche-p3-{facing}-clic-axe");
            bool alongClick = scene.LastClickCell == lying.Position && scene.Selected == p3 && scene.LastResult == selected
                && ReferenceEquals(scene.State, beforeAlong);
            string alongText = $"point du grand axe à 500 mm devant le centre du volume, à 250 mm de haut (sol {alongGround}) : cible {alongUnit?.Id.Value ?? "sol"}, survol {alongHovered?.ToString() ?? "aucun"}, clic {scene.LastClickCell?.ToString() ?? "aucun"} « {scene.LastResult} »";
            bool alongOk = InsideBy(hull, along) > 1f && alongUnit?.Id == p3 && alongHover && alongClick;

            // Ciblage en travers : un point à plus de 300 mm du grand axe (de part et d'autre du centre du volume), dans
            // l'emprise qu'aurait l'ancienne donnée (1 200 de large), hors de la silhouette attendue de plus de 3 px ; de
            // préférence au-dessus d'une autre case du sol, pour que le survol et le clic le distinguent. Il ne désigne pas P3.
            var candidates = (from side in new[] { 1f, -1f }
                              from offset in new[] { 450f, 550f }
                              from height in new[] { 0f, 100f, 200f, 300f, 400f, 500f }
                              let point = scene.Projection.Project(center + (right * side * offset), height)
                              let ground = scene.Projection.CellAt(point)
                              where InsideBy(hull, point) < -3f && map.Contains(ground)
                              orderby ground == lying.Position ? 1 : 0
                              select (Point: point, Ground: ground, Offset: offset, Height: height)).ToList();
            bool acrossOk = false;
            string acrossText = "point en travers : aucun candidat hors de la silhouette attendue";
            if (candidates.Count > 0)
            {
                (Vector2 point, GridPosition ground, float offset, float height) = candidates[0];
                KnownUnit? acrossUnit = scene.TargetAt(point, TargetingMode.Normal).Unit;
                Move(root, away);
                Move(root, point);
                await settle($"couche-p3-{facing}-survol-travers");
                GridPosition? acrossHovered = scene.Hovered;
                bool acrossHover = acrossHovered == ground && !Names(scene.HoverDetailText, "P3");
                BattleState beforeAcross = scene.State;
                WalkResult refused = BattleRules.OrderWalk(beforeAcross, p3, ground);

                // Adapté au barème de reptation du profil (LOT-1U U2) : un clic sur le sol voisin d'un couché peut être un ordre
                // de reptation accepté, qui le déplacerait et fausserait les huit mesures suivantes ; l'intention du contrôle est
                // que le point en travers vise le sol et non l'unité. Il est donc cliqué seulement si le moteur le refuse (refus
                // inchangé, comme avant) ; sinon, la case que le clic recevrait est la case du sol, sans clic (l'ordre de reptation
                // accepté est exercé plus bas, par le contrôle de la reptation).
                bool acrossClick;
                if (ground == lying.Position)
                {
                    Click(root, point);
                    await settle($"couche-p3-{facing}-clic-travers");
                    acrossClick = true;
                }
                else if (refused.Accepted)
                {
                    acrossClick = scene.PickAt(point) == ground && scene.Selected == p3 && ReferenceEquals(scene.State, beforeAcross);
                }
                else
                {
                    Click(root, point);
                    await settle($"couche-p3-{facing}-clic-travers");
                    acrossClick = scene.LastClickCell == ground && scene.LastResult == refused.Message && ReferenceEquals(scene.State, beforeAcross)
                        && scene.Selected == p3;
                }

                acrossOk = acrossUnit is null && (ground == lying.Position || acrossHover) && acrossClick;
                acrossText = $"point en travers à {offset:0} mm du grand axe, à {height:0} mm de haut, hors de la silhouette attendue de {-InsideBy(hull, point):0.0} px (sol {ground}) : cible {acrossUnit?.Id.Value ?? "sol"}, survol {acrossHovered?.ToString() ?? "aucun"}, clic {scene.LastClickCell?.ToString() ?? "aucun"} « {scene.LastResult} »";
            }

            check(turnedSame && shaped && data && footed && boxed && sector && alongOk && acrossOk,
                $"emprise couchée, P3 face {facing} (mesure {eighth} sur 8) : {turned} ; vue {Data(p3)} ; forme peinte {Shape(shape)} ; emprise peinte, sommets relatifs au centre du volume attendu ({LyingSurvey.Offsets([center], cellCenter)} du centre de la case) {LyingSurvey.Offsets(foot, center)} ; cadre de sélection {LyingSurvey.Offsets(box, center)} ; attendus : {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} × {LyingSurvey.HeightMm:0}, face {Heading(facing)}, centre du volume {LyingSurvey.BackMm:0} mm derrière le centre de la case, sommets ± {LyingSurvey.LengthMm / 2f:0}·avant ± {LyingSurvey.WidthMm / 2f:0}·droite, cadre ± {(LyingSurvey.LengthMm / 2f) + SelectionMarginMm:0}·avant ± {(LyingSurvey.WidthMm / 2f) + SelectionMarginMm:0}·droite (marge de {SelectionMarginMm:0} mm) ; champ de vision : axe {scene.FieldOfViewDrawn?.Axis.ToString() ?? "aucun"}, sommet à {(scene.FieldOfViewApexMm is Vector2 top ? top.DistanceTo(cellCenter).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "—")} mm du centre de la case et à {(scene.FieldOfViewApexMm is Vector2 summit ? summit.DistanceTo(eyeGround).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "—")} mm de l'aplomb de l'œil attendu, au centre de la case ({sector}) ; ciblage : {alongText} ; {acrossText}");

            // Ajouté pour l'ancrage du couché : pose du moteur et deux cases, sélectionné puis survolé (étude, §2.8).
            check(anchored && alongHover && hoverCells.SequenceEqual(cells) && hoverPainted,
                $"ancrage du couché, P3 face {facing} (touche 0, mesure {eighth} sur 8) : décalage de la vue {lying.ForwardOffsetMm} mm (attendu {-LyingSurvey.BackMm:0}) ; centre du volume du moteur (BodyCenter) {LyingSurvey.Offsets([engineCenter], cellCenter)} du centre de la case, attendu {LyingSurvey.Offsets([center], cellCenter)} ; emprise peinte relative à ce centre {LyingSurvey.Offsets(foot, engineCenter)} ; cases du couché {CellsText(cells)} (attendues {lying.Position} puis la case arrière {rear}, sur le plateau : {map.Contains(rear)}) ; sélectionné, pointeur hors du plateau : cadre sur {CellsText(selectionCells)} (attendu : ces deux cases, dans l'ordre où elles sont peintes), curseur sur {CellsText(idleCells)} (attendu : aucune case) ; survolé au point du grand axe : survol {alongHovered?.ToString() ?? "aucun"}, cases mises en évidence {CellsText(hoverCells)}, voile, encre et contour sur chacune ({hoverPainted}, {hoverMarks} marques)");
        }

        check(IsAt(scene, p3, start.Position, first, 44, 100),
            $"emprise couchée : après huit huitièmes, P3 de nouveau face {first} en {start.Position}, 44 TU (8 pour se coucher, 1 par huitième) ; vue : {Data(p3)}");

        // C1, corps, et H4, couchée au pied du muret, peints en touche 0 : P1 longe la ferme vers (11,1) (objectif 2 : C1
        // repérée au pas 2, H1 au pas 7, qui interrompt la marche en (8,1)) ; puis P1 marche vers une case de sa zone, parmi
        // les plus proches de H4 (ses cases exclues : on ne vise pas l'emplacement d'une unité cachée), dont la marche la lui
        // fait voir selon le moteur ; case choisie et marche jouée contre le moteur (aucune règle ici). Adapté à l'ancrage du
        // couché : la case de H4 est lue dans l'état (elle n'est plus écrite ici), et sa case arrière est exclue aussi.
        var p1 = new UnitId("P1");
        var h4 = new UnitId("H4");
        var c1 = new UnitId("C1");
        KnownUnit h4Self = scene.State.ViewOf(Side.Hostile).Units.Single(unit => unit.Id == h4);
        GridPosition h4Cell = h4Self.Position;
        IReadOnlyList<GridPosition> h4Cells = BattleRules.UnitCells(h4Self);
        PressKey(root, Key.R, Key.R);
        await settle("couche-touche-r");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == p1).Position));
        await settle("couche-p1");

        async Task<(WalkResult Expected, bool Same)> Walk(GridPosition cell, string capture)
        {
            WalkResult expected = BattleRules.OrderWalk(scene.State, p1, cell);
            scene.ReplayClockRunning = false;
            Click(root, Aim(scene, cell));
            await settle($"{capture}-pas-1");
            int shown = 1;
            while (scene.Replaying && shown <= expected.Steps.Count)
            {
                scene.AdvanceReplay();
                shown++;
                await settle(scene.Replaying ? $"{capture}-pas-{shown}" : capture);
            }

            scene.ReplayClockRunning = true;
            bool same = expected.Accepted && !scene.Replaying && scene.LastResult == expected.Message
                && scene.View.Units.SequenceEqual(expected.State.ViewOf(Side.Player).Units, KnownUnitComparer.Instance);
            return (expected, same);
        }

        (WalkResult skirt, bool skirtSame) = await Walk(new GridPosition(11, 1), "couche-p1-ferme");
        bool c1Drawn = scene.DrawnUnits.Any(unit => unit.Id == c1);
        BattleState afterSkirt = scene.State;
        int Chebyshev(GridPosition cell) => Math.Max(Math.Abs(cell.Column - h4Cell.Column), Math.Abs(cell.Row - h4Cell.Row));
        GridPosition? reveal = scene.Selected == p1 && scene.Zone is { Accepted: true } zone
            ? zone.Cells.Where(cell => !h4Cells.Contains(cell)).OrderBy(Chebyshev).ThenBy(cell => cell.Row).ThenBy(cell => cell.Column).Take(16).Cast<GridPosition?>()
                .FirstOrDefault(cell => BattleRules.OrderWalk(afterSkirt, p1, cell!.Value).State.ViewOf(Side.Player).Units.Any(unit => unit.Id == h4))
            : null;
        bool h4Drawn = false;
        string revealText = "aucune case parmi les 16 plus proches de H4 dans la zone de P1, ses cases exclues";
        if (reveal is GridPosition target)
        {
            (WalkResult toward, bool towardSame) = await Walk(target, "couche-p1-h4");
            h4Drawn = towardSame && scene.DrawnUnits.Any(unit => unit.Id == h4);
            revealText = $"P1 vers {target} : « {toward.Message} » (même résultat que le moteur : {towardSame})";
        }

        check(skirtSame && c1Drawn && h4Drawn,
            $"emprise couchée (touche 0) : C1, corps, peinte après la marche de P1 vers (11,1) (« {skirt.Message} », même résultat que le moteur : {skirtSame}) ; H4, couchée, peinte après {revealText} ; unités dessinées : {Ids(scene.DrawnUnits)}");

        // Relevé de toutes les unités couchées peintes pendant tout le contrôle (chaque image, toutes les parties) : par
        // touche, les unités couchées des données, peintes dans la vue du Joueur (connues), corps compris.
        var expectedLying = new (int Key, string[] Ids)[]
        {
            (BattleScenarios.Main, ["H4", "N2", "P4", "P5"]),
            (BattleScenarios.PlayerUnitsUnfit, ["H4", "N2", "P4", "P5"]),
            (BattleScenarios.AllUnitsUnfit, ["H4", "N2", "P4", "P5"]),
            (BattleScenarios.Walk, ["H3"]),
            (BattleScenarios.Hidden, ["N2"]),
            (BattleScenarios.Observation, ["C1", "H4", "P1", "P3"]),
        };
        foreach ((int key, string[] ids) in expectedLying)
        {
            IReadOnlyDictionary<string, int> seen = survey.SeenAt(key);
            IReadOnlyList<string> faults = survey.FaultsAt(key);
            check(ids.All(seen.ContainsKey) && faults.Count == 0,
                $"unités couchées peintes, touche {key} ({BattleScenarios.Title(key)}), relevées à chaque image de tout le contrôle : {(seen.Count == 0 ? "aucune" : string.Join(", ", seen.Select(pair => $"{pair.Key} ×{pair.Value}")))} ; attendues au moins {string.Join(", ", ids)} ; chacune, corps compris, peinte {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} (largeur × profondeur, la longueur dans le sens de la face), face = son orientation, sommets de l'emprise peinte = centre du volume ± {LyingSurvey.LengthMm / 2f:0}·avant ± {LyingSurvey.WidthMm / 2f:0}·droite, ce centre {LyingSurvey.BackMm:0} mm derrière le centre de la case et égal à celui du moteur (ancrage du couché), hauteur peinte et de ciblage {LyingSurvey.HeightMm:0} mm (corps compris, LOT-1T v1.1 §3), figure selon l'état (couché volontaire : nez, sans marque ; inconscient : sans nez, « z » ; mort : sans nez, croix), vue {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} × {LyingSurvey.HeightMm:0} ; figures relevées : {string.Join(", ", survey.StylesAt(key))} ; écarts : {faults.Count}"
                + (faults.Count > 0 ? $" ({string.Join(" ; ", faults.Take(3))})" : string.Empty));
        }

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("couche-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles de l'emprise couchée : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles de l'emprise couchée, durée totale {watch.Elapsed.TotalSeconds:0.0} s");

        static string Shape((float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)? shape) =>
            shape is { } drawn ? $"{drawn.WidthMm:0.0} × {drawn.DepthMm:0.0} × {drawn.HeightMm:0.0}, face {drawn.Forward}" : "aucune";

        static string Debited(UnitActionResult result) => result.Cost is { } cost ? CostText(cost) : "aucun";
    }

    /// <summary>
    /// Contrôles du LOT-1T v1.1, phase 1, après tous les contrôles antérieurs, inchangés et dans le même ordre. Corps (§3),
    /// touche 5 : la figure peinte de P4 (couché volontaire, inapte), de H4 (inconsciente) et des corps P5 et N2 (morts)
    /// est relue au dessin et comparée à des attendus écrits en clair (style, nez, marque, couleurs de la palette, hauteurs
    /// peinte et de ciblage égales aux 500 mm du volume) ; chaque corps couché est visé, au survol comme par la règle, en
    /// un point de son volume pris au-dessus de l'ancienne dalle de 120 mm et d'une autre case du sol, et ne l'est plus
    /// juste au-dessus du sommet de son volume. Bandeau d'événements (§6), touche 0 : pendant et après la marche de
    /// l'objectif 3 (P1 vers (11,1), interrompue au pas 7), le bandeau, dans la bande de commandes, ne recoupe ni la zone du
    /// plateau, ni le plateau dessiné, ni la rangée d'actions, ni le bandeau d'unité, ni le bouton du journal, à plusieurs
    /// tailles de fenêtre (dont celle d'un plein écran 1 920 × 1 080, simulée par la taille de la fenêtre) ; replié, il ne
    /// dépasse pas la bande ; il se déplie et se replie ; son contenu reste celui du moteur, entier ; il retient la molette ;
    /// le journal est accessible par son bouton, avec ou sans événement, et une nouvelle commande ramène le bandeau aux
    /// événements.
    /// </summary>
    private static async Task BodiesAndEventsAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Window root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("v11-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"LOT-1T v1.1, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        Move(root, away);
        await settle("v11-corps-touche-5");

        // Trois états couchés, relus au dessin. Attendus en clair : couché volontaire, couleur du camp (ternie vers le sol,
        // inapte), tête crème, nez, aucune marque ; inconscient, couleur de corps du camp reprenant une part de la couleur du
        // camp (mélange strict des deux), tête crème éteinte (ni crème ni grise), sans nez, « z » ; mort, couleur de corps
        // du camp, tête grise, sans nez, croix. Hauteurs peinte et de ciblage : celle du volume, 500 mm.
        KnownUnit UnitOf(string id) => scene.View.Units.Single(unit => unit.Id == new UnitId(id));
        PaintedFigure? FigureOf(string id) => scene.DrawnFigureOf(new UnitId(id));
        string[] lying = ["P4", "H4", "P5", "N2"];
        bool volumes = lying.All(id => UnitOf(id).Posture == Posture.Prone && LyingSurvey.DataMatches(UnitOf(id))
            && FigureOf(id) is { } figure && LyingSurvey.Near(figure.TopMm, LyingSurvey.HeightMm) && LyingSurvey.Near(figure.TargetTopMm, LyingSurvey.HeightMm));
        PaintedFigure? p4 = FigureOf("P4");
        PaintedFigure? h4 = FigureOf("H4");
        PaintedFigure? p5 = FigureOf("P5");
        PaintedFigure? n2 = FigureOf("N2");
        bool prone = UnitOf("P4").Condition == UnitCondition.ConsciousUnfit
            && p4 is { Style: FigureStyle.Prone, Nose: true, Mark: FigureMark.None } proneFigure
            && Mix(proneFigure.Body, BattleBoard.PlayerColor, BattleBoard.FloorColor) && Same(proneFigure.Head, BattleBoard.HeadColor);
        bool unconscious = UnitOf("H4").Condition == UnitCondition.Unconscious
            && h4 is { Style: FigureStyle.Unconscious, Nose: false, Mark: FigureMark.Asleep } asleep
            && Mix(asleep.Body, BattleBoard.HostileBodyColor, BattleBoard.HostileColor) && !IsGrey(asleep.Head)
            && Luma(asleep.Head) < Luma(BattleBoard.HeadColor) - 0.05f;
        bool dead = UnitOf("P5").Condition == UnitCondition.Dead && UnitOf("N2").Condition == UnitCondition.Dead
            && p5 is { Style: FigureStyle.Dead, Nose: false, Mark: FigureMark.Struck } deadPlayer
            && Same(deadPlayer.Body, BattleBoard.PlayerBodyColor) && IsGrey(deadPlayer.Head)
            && n2 is { Style: FigureStyle.Dead, Nose: false, Mark: FigureMark.Struck } deadNeutral
            && Same(deadNeutral.Body, BattleBoard.NeutralBodyColor) && IsGrey(deadNeutral.Head);
        bool distinct = p4 is { } first && h4 is { } second && p5 is { } third
            && new[] { (first.Style, first.Mark, first.Nose), (second.Style, second.Mark, second.Nose), (third.Style, third.Mark, third.Nose) }.Distinct().Count() == 3
            && !Same(first.Head, second.Head) && !Same(second.Head, third.Head) && !Same(first.Head, third.Head)
            && !Same(first.Body, second.Body) && !Same(second.Body, third.Body) && !Same(first.Body, third.Body);
        check(volumes && prone && unconscious && dead && distinct,
            $"trois états couchés distincts, relus au dessin (touche 5) : {string.Join(" ; ", lying.Select(id => $"{id} ({BattleRules.Label(UnitOf(id).Condition)}) : {Describe(FigureOf(id))}"))} ; attendus : P4, couché volontaire inapte, Prone, couleur du camp ternie vers le sol, tête crème {BattleBoard.HeadColor.ToHtml(false)}, nez, sans marque ; H4, Unconscious, mélange strict de {BattleBoard.HostileBodyColor.ToHtml(false)} (corps) et {BattleBoard.HostileColor.ToHtml(false)} (camp), tête éteinte, ni crème ni grise, sans nez, « z » ; P5 et N2, Dead, couleur de corps {BattleBoard.PlayerBodyColor.ToHtml(false)} et {BattleBoard.NeutralBodyColor.ToHtml(false)}, tête grise, sans nez, croix ; sommet peint et silhouette de ciblage à {LyingSurvey.HeightMm:0} mm (volume de la vue), et non plus en dalle de 120 mm");

        // Ciblage à son volume : pour chaque corps, un point de la silhouette attendue (boîte de l'emprise peinte, du sol à
        // 500 mm), à plus de 3 px au-dessus de l'ancienne dalle de 120 mm, au-dessus d'une autre case du sol que celle du
        // corps et hors de la silhouette de toute autre unité dessinée, vise la case du corps (règle et survol) ; un point à
        // plus de 3 px au-dessus du sommet du volume, au droit du centre du volume (celui du moteur, 750 mm derrière le
        // centre de la case depuis l'ancrage du couché ; le centre de la case auparavant, même intention), ne la vise plus.
        var bodyTexts = new List<string>();
        bool bodiesTargeted = true;
        foreach (string id in new[] { "H4", "P5", "N2" })
        {
            KnownUnit body = UnitOf(id);
            Vector2[]? foot = scene.DrawnFootprintOf(body.Id);
            if (foot is null)
            {
                bodiesTargeted = false;
                bodyTexts.Add($"{id} : emprise non peinte");
                continue;
            }

            Vector2[] volume = BoxHull(scene, foot, LyingSurvey.HeightMm);
            Vector2[] slab = BoxHull(scene, foot, 120f);
            Vector2[][] others = scene.DrawnUnits.Where(unit => unit.Id != body.Id)
                .Select(unit => scene.DrawnFootprintOf(unit.Id) is { } other ? BoxHull(scene, other, unit.HeightMm) : [])
                .Where(hull => hull.Length > 0).ToArray();
            bool Clear(Vector2 point) => others.All(hull => InsideBy(hull, point) < -1f);
            Vector2? high = PointOnVolume(scene, body, LyingSurvey.HeightMm, point => InsideBy(volume, point) > 1f && InsideBy(slab, point) < -3f
                && scene.Projection.CellAt(point) != body.Position && Clear(point));
            Vector2 centerMm = BodyCenterOf(scene, body);
            Vector2? over = null;
            for (float z = LyingSurvey.HeightMm; z <= 4000f && over is null; z += 10f)
            {
                Vector2 point = scene.Projection.Project(centerMm, z);
                if (InsideBy(volume, point) < -3f && scene.Projection.CellAt(point) != body.Position && Clear(point))
                {
                    over = point;
                }
            }

            KnownUnit? highTarget = high is Vector2 onBody ? scene.TargetAt(onBody, TargetingMode.Normal).Unit : null;
            GridPosition? highHovered = null;
            if (high is Vector2 hoverBody)
            {
                Move(root, away);
                Move(root, hoverBody);
                await settle($"v11-corps-{id}-survol-volume");
                highHovered = scene.Hovered;
            }

            KnownUnit? overTarget = over is Vector2 aboveBody ? scene.TargetAt(aboveBody, TargetingMode.Normal).Unit : null;
            GridPosition? overHovered = null;
            if (over is Vector2 hoverAbove)
            {
                Move(root, away);
                Move(root, hoverAbove);
                await settle($"v11-corps-{id}-survol-dessus");
                overHovered = scene.Hovered;
            }

            bool targeted = high is Vector2 onVolume && highTarget?.Id == body.Id && scene.PickAt(onVolume) == body.Position && highHovered == body.Position
                && over is Vector2 aboveTop && overTarget?.Id != body.Id && scene.PickAt(aboveTop) != body.Position && overHovered != body.Position;
            bodiesTargeted &= targeted;
            bodyTexts.Add($"{id} ({BattleRules.Label(body.Condition)}, {body.Position}) : point du volume "
                + (high is Vector2 shownHigh ? $"à {-InsideBy(slab, shownHigh):0.0} px au-dessus de la dalle, sol {scene.Projection.CellAt(shownHigh)}, cible {highTarget?.Id.Value ?? "sol"}, survol {highHovered?.ToString() ?? "aucun"}" : "introuvable")
                + " ; point au-dessus du sommet "
                + (over is Vector2 shownOver ? $"à {-InsideBy(volume, shownOver):0.0} px du volume, sol {scene.Projection.CellAt(shownOver)}, cible {overTarget?.Id.Value ?? "sol"}, survol {overHovered?.ToString() ?? "aucun"}" : "introuvable")
                + (targeted ? string.Empty : " (ÉCART)"));
        }

        Move(root, away);
        check(bodiesTargeted,
            $"corps ciblés à leur volume (touche 5, 500 mm de haut) : {string.Join(" ; ", bodyTexts)} ; attendu : le point du volume, au-dessus de l'ancienne dalle de 120 mm, vise et survole la case du corps ; le point au-dessus du sommet ne la vise pas");

        // Bandeau d'événements, touche 0 : objectif 3, P1 vers (11,1), relue pas à pas.
        PressKey(root, (Key)'à', Key.Key0);
        await settle("v11-touche-0");
        var p1 = new UnitId("P1");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == p1).Position));
        await settle("v11-p1");
        bool p1Picked = scene.Selected == p1;
        var stripFaults = new List<string>();
        int stripChecks = 0;
        void Strip(string when)
        {
            stripChecks++;
            string faults = LayoutFaults(scene, ui);
            if (faults.Length > 0)
            {
                stripFaults.Add($"{when} : {faults}");
            }
        }

        WalkResult skirt = BattleRules.OrderWalk(scene.State, p1, new GridPosition(11, 1));
        scene.ReplayClockRunning = false;
        Click(root, Aim(scene, new GridPosition(11, 1)));

        // Sans attendre d'image : le bandeau vient de recevoir ses premiers événements, avant toute mise en page.
        Strip("ordre donné, sans image");
        await settle("v11-objectif-3-pas-1");
        Strip("pas 1");
        int shown = 1;
        while (scene.Replaying && shown <= skirt.Steps.Count)
        {
            scene.AdvanceReplay();
            Strip($"pas {shown + 1}, sans image");
            shown++;
            await settle(scene.Replaying ? $"v11-objectif-3-pas-{shown}" : "v11-objectif-3-interruption");
            Strip(scene.Replaying ? $"pas {shown}" : "fin de la relecture");
        }

        scene.ReplayClockRunning = true;
        string headline = "Marche de P1 interrompue au pas 7 sur 10 : ennemi repéré.";
        string details = $"{skirt.Interruption?.Message}\nRessources restantes de P1 : 32 / 60 TU, 86 / 100 d'énergie.\nPas 1 : C1, N1 repérées (vue).\nPas 7 : H1 repérée (vue).";
        string events = $"{headline}\n{details}";
        bool interrupted = p1Picked && skirt.Accepted && skirt.Interruption is { StepIndex: 6 } && !scene.Replaying && scene.LastResult == skirt.Message
            && scene.Journal[^1] == skirt.Message && ui.EventHeadline.Text == headline && ui.EventDetails.Text == details && scene.EventsText == events;
        check(interrupted && stripFaults.Count == 0 && stripChecks >= 8,
            $"bandeau d'événements (touche 0, objectif 3, 1 280 × 900) : P1 vers (11,1), {stripChecks} relevés pendant la relecture (dont {shown} sans image d'écart après l'ordre ou un pas) : bandeau dans la bande de commandes, hors de la zone du plateau, du plateau dessiné, de la rangée d'actions, du bandeau d'unité et du bouton du journal, replié au plus {BattleInterface.StripHeight:0} px ({stripFaults.Count} écart{(stripFaults.Count > 0 ? $" : {string.Join(" ; ", stripFaults.Take(3))}" : string.Empty)}) ; contenu après l'interruption, entier : « {scene.EventsText.Replace('\n', ' ')} » (attendu « {events.Replace('\n', ' ')} », {skirt.Message})");

        // Replié, le contenu dépasse la bande : bouton de dépliage montré ; le texte se lit à la molette (le plateau ne zoome
        // pas) ou déplié, par un clic sur ce bouton, qui ne change ni l'état ni la sélection ; un second clic le replie.
        BattleState beforePanel = scene.State;
        float zoom = scene.Projection.CellPixels;
        Rect2 collapsed = ui.EventPanel.GetGlobalRect();
        bool overflowShown = ui.EventsOverflow && ui.EventExpandButton.IsVisibleInTree() && !ui.EventsExpanded
            && collapsed.Size.Y <= BattleInterface.StripHeight + 0.5f && ui.EventDetails.GetGlobalRect().End.Y > collapsed.End.Y;
        float headlineTop = ui.EventHeadline.GetGlobalRect().Position.Y;
        Wheel(root, collapsed.GetCenter(), MouseButton.WheelDown);
        await settle("v11-bandeau-molette");
        bool wheeled = ui.EventHeadline.GetGlobalRect().Position.Y < headlineTop - 1f && Mathf.IsEqualApprox(scene.Projection.CellPixels, zoom);
        Click(root, ui.EventExpandButton.GetGlobalRect().GetCenter());
        await settle("v11-bandeau-deplie");
        Rect2 expanded = ui.EventPanel.GetGlobalRect();
        bool unfolded = ui.EventsExpanded && expanded.Size.Y > BattleInterface.StripHeight + 1f
            && expanded.Size.Y <= (root.GetVisibleRect().Size.Y * 0.6f) + 0.5f && Mathf.IsEqualApprox(expanded.End.Y, collapsed.End.Y)
            && ui.EventHeadline.GetGlobalRect().Position.Y >= expanded.Position.Y - 0.5f && ui.EventDetails.GetGlobalRect().End.Y <= expanded.End.Y + 0.5f
            && scene.EventsText == events;
        Click(root, ui.EventExpandButton.GetGlobalRect().GetCenter());
        await settle("v11-bandeau-replie");
        bool folded = !ui.EventsExpanded && LayoutFaults(scene, ui).Length == 0 && scene.EventsText == events;
        check(overflowShown && wheeled && unfolded && folded && ReferenceEquals(scene.State, beforePanel) && scene.Selected == p1,
            $"bandeau d'événements replié puis déplié (touche 0) : replié, {collapsed.Size.Y:0} px de haut, bouton de dépliage montré, détail coupé au bas ({overflowShown}) ; molette sur le bandeau : son texte défile, le plateau ne zoome pas ({wheeled}) ; clic sur le bouton : déplié, {expanded.Size.Y:0} px, au plus 60 % de la fenêtre, même bas, titre et détail entiers ({unfolded}) ; second clic : replié dans la bande ({folded}) ; état et sélection inchangés");

        // Plusieurs tailles de fenêtre, dont un plein écran 1 920 × 1 080 simulé par la taille de la fenêtre (le contrôle ne
        // change pas le mode de la fenêtre) : après l'Origine (cadrage), bandeau replié hors du plateau, contenu entier ;
        // déplié puis replié par son bouton (signal du bouton : les clics du contrôle sont donnés en pixels de la toile).
        Vector2I[] sizes = [new(1280, 900), new(1024, 768), new(1366, 768), new(1920, 1080), new(2560, 1440), new(2560, 1080), new(900, 1200)];
        var sizeTexts = new List<string>();
        bool sized = true;
        foreach (Vector2I size in sizes)
        {
            root.Size = size;
            await settle($"v11-fenetre-{size.X}x{size.Y}");
            PressKey(root, Key.Home, Key.Home);
            await settle($"v11-fenetre-{size.X}x{size.Y}-origine");
            Vector2 canvas = root.GetVisibleRect().Size;
            string folding = LayoutFaults(scene, ui);
            bool kept = scene.EventsText == events && ui.EventsOverflow && ui.EventExpandButton.IsVisibleInTree();
            ui.EventExpandButton.EmitSignal(BaseButton.SignalName.Pressed);
            await settle($"v11-fenetre-{size.X}x{size.Y}-deplie");
            Rect2 open = ui.EventPanel.GetGlobalRect();
            bool opened = ui.EventsExpanded && open.Size.Y > BattleInterface.StripHeight + 1f && open.Size.Y <= (canvas.Y * 0.6f) + 0.5f
                && open.End.Y <= ui.Banner.GetGlobalRect().Position.Y + 0.5f && ui.EventDetails.GetGlobalRect().End.Y <= open.End.Y + 0.5f;
            ui.EventExpandButton.EmitSignal(BaseButton.SignalName.Pressed);
            await settle($"v11-fenetre-{size.X}x{size.Y}-replie");
            string refolding = LayoutFaults(scene, ui);
            bool ok = root.Size == size && folding.Length == 0 && kept && opened && !ui.EventsExpanded && refolding.Length == 0;
            sized &= ok;
            sizeTexts.Add($"{size.X} × {size.Y} (toile {canvas.X:0} × {canvas.Y:0}, zone du plateau {scene.BoardArea.Size.X:0} × {scene.BoardArea.Size.Y:0}, bas du plateau dessiné {BoardBottom(scene):0}, bandeau de {ui.EventPanel.GetGlobalRect().Position.Y:0} à {ui.EventPanel.GetGlobalRect().End.Y:0})"
                + (ok ? string.Empty : $" ÉCART : replié « {folding} », contenu {kept}, déplié {opened} ({open.Size.Y:0} px), replié de nouveau « {refolding} »"));
        }

        root.Size = WindowSetup.BaseSize;
        await settle("v11-fenetre-base");
        PressKey(root, Key.Home, Key.Home);
        await settle("v11-fenetre-base-origine");
        check(sized && root.GetVisibleRect().Size == new Vector2(1280f, 900f),
            $"bandeau d'événements à plusieurs tailles de fenêtre (touche 0, après l'interruption) : {string.Join(" ; ", sizeTexts)} ; à chaque taille, replié hors de la zone du plateau et du plateau dessiné, sous la rangée d'actions et au-dessus du bandeau d'unité, contenu entier ; déplié, au plus 60 % de la toile, tout le détail lisible ; replié de nouveau dans la bande ; fenêtre rendue à {WindowSetup.BaseSize.X} × {WindowSetup.BaseSize.Y}");

        // Journal : le bouton le montre dans le bandeau (le plus récent en premier, mêmes lignes que le journal du Joueur) à la
        // place des événements, qu'un second clic rend ; une nouvelle commande (clic droit : désélection) ramène le bandeau
        // aux événements ; sans événement, le bouton montre encore le journal, puis le masque.
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("v11-journal");
        string journal = string.Join("\n", scene.JournalEntries.Reverse().SelectMany(lines => lines));
        bool historyShown = ui.HistoryShown && ui.HistoryButton.ButtonPressed && ui.HistoryText.IsVisibleInTree() && ui.HistoryTitle.IsVisibleInTree()
            && !ui.EventHeadline.IsVisibleInTree() && ui.HistoryText.Text == journal && journal.StartsWith(string.Join("\n", skirt.Lines), StringComparison.Ordinal)
            && scene.EventsText.Length == 0 && LayoutFaults(scene, ui).Length == 0 && scene.Selected == p1;
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("v11-journal-retour");
        bool eventsBack = !ui.HistoryShown && !ui.HistoryButton.ButtonPressed && !ui.HistoryText.IsVisibleInTree() && scene.EventsText == events;
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("v11-journal-avant-commande");
        RightClick(root, away);
        await settle("v11-journal-commande");
        bool resetByCommand = scene.Selected is null && !ui.HistoryShown && !ui.HistoryButton.ButtonPressed && !ui.EventPanel.Visible && scene.EventsText.Length == 0;
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("v11-journal-sans-evenement");
        bool historyAlone = ui.HistoryShown && ui.EventPanel.Visible && ui.HistoryText.Text == string.Join("\n", scene.JournalEntries.Reverse().SelectMany(lines => lines))
            && LayoutFaults(scene, ui).Length == 0;
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("v11-journal-ferme");
        bool historyClosed = !ui.HistoryShown && !ui.EventPanel.Visible;
        check(historyShown && eventsBack && resetByCommand && historyAlone && historyClosed,
            $"journal du Joueur accessible par le bouton « {ui.HistoryButton.Text} » (touche 0) : montré dans le bandeau à la place des événements, {scene.Journal.Count} lignes, l'entrée la plus récente en premier, une ligne par événement (« {string.Join(" / ", skirt.Lines)} ») ({historyShown}) ; second clic : événements rendus, entiers ({eventsBack}) ; journal montré puis clic droit (nouvelle commande) : bandeau vidé, journal relâché ({resetByCommand}) ; sans événement, le bouton montre le journal ({historyAlone}) puis le masque ({historyClosed})");

        PressKey(root, Key.Escape, Key.Escape);
        await settle("v11-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles du LOT-1T v1.1 : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du LOT-1T v1.1 (corps, bandeau d'événements), durée totale {watch.Elapsed.TotalSeconds:0.0} s");

        static bool Same(Color a, Color b) => Mathf.Abs(a.R - b.R) < 0.002f && Mathf.Abs(a.G - b.G) < 0.002f && Mathf.Abs(a.B - b.B) < 0.002f;

        static bool IsGrey(Color color) => Mathf.Abs(color.R - color.G) < 0.002f && Mathf.Abs(color.G - color.B) < 0.002f;

        static float Luma(Color color) => (0.299f * color.R) + (0.587f * color.G) + (0.114f * color.B);

        // Mélange strict de deux couleurs : c = a + t·(b − a) sur les trois composantes, avec 0,1 < t < 0,9.
        static bool Mix(Color color, Color a, Color b)
        {
            float t = (color.R - a.R) / (b.R - a.R);
            return t > 0.1f && t < 0.9f && Same(color, a.Lerp(b, t));
        }

        static string Describe(PaintedFigure? figure) => figure is { } drawn
            ? $"{drawn.Style}, corps {drawn.Body.ToHtml(false)}, tête {drawn.Head.ToHtml(false)}, nez {(drawn.Nose ? "oui" : "non")}, marque {drawn.Mark}, sommet {drawn.TopMm:0} mm, ciblage {drawn.TargetTopMm:0} mm"
            : "aucune figure";
    }

    /// <summary>
    /// Contrôles du LOT-1T v1.1, phase 2, après tous les contrôles antérieurs, inchangés et dans le même ordre. Attendus écrits
    /// en clair ou comparés au moteur, appelé sur l'état d'avant chaque commande. Œil (§4), touche 0 : P4 à genou et P3
    /// debout gardent leur rendu (œil du moteur et sommet du secteur au centre de la case ; tête de 180 mm de rayon, 180 mm
    /// sous le sommet du volume). Orienter vers une case (§5), touche 0, P3 debout : bouton de la rangée d'actions ; mode
    /// visible (bouton enfoncé, consigne au bandeau d'événements, case survolée, cartouche et flèche de l'orientation visée
    /// dans la teinte du mode) ; Échap l'annule sans quitter la scène, puis le survol, Q et E, Alt, Z et X fonctionnent
    /// comme avant ; un clic en mode sur une case de la zone atteignable tourne P3 sans le déplacer ; le clic suivant est de
    /// nouveau une marche ; le clic droit, F, le bouton et R annulent le mode, Ctrl+F ne l'ouvre pas, F sans sélection non
    /// plus. Puis P3 couché : huit cases désignées, une par orientation (touche F et bouton en alternance ; soldats du Joueur,
    /// qui ne sont pas sélectionnés, et case d'une unité cachée, qui ne montre rien, comprises), chacune comparée au moteur,
    /// orientation et coût (1 TU) écrits en clair, et, à chaque orientation, œil du moteur au centre de la case (ancrage
    /// du couché, décision du propriétaire du 12 décembre 2026 ; 450 puis 750 mm devant lui auparavant) et à 350 mm, sommet
    /// du secteur à son aplomb et tête peinte centrée sur lui (rayon 150 mm) ; un demi-tour (4 TU) et un quart de tour
    /// (2 TU) ; refus sans coût : sa propre case, TU insuffisantes. Aucune rotation bloquée n'est contrôlée ici : rien ne
    /// gêne P3 couché en (2,5) à la touche 0 (le moteur accepte chaque rotation essayée, bien que le couché ancré balaie
    /// désormais autour du centre de sa case un rayon de √(1 650² + 300²) ≈ 1 677 mm, au-delà de sa case) ; ce refus est
    /// couvert par les tests du moteur. Non-fuite à chaque point de contrôle de la touche 0. Touche 8 : le moteur refuse
    /// la commande (unité sans profil), comme pour Z et X. Enfin, la tête de toute unité couchée peinte pendant tout le
    /// contrôle, touches 0 et 5 à 9 (<see cref="LyingSurvey"/>).
    /// </summary>
    private static async Task OrientAndEyeAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle, LyingSurvey survey)
    {
        Window root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("v11b-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"LOT-1T v1.1 phase 2, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        PressKey(root, (Key)'à', Key.Key0);
        await settle("v11b-touche-0");
        int width = scene.View.Map.CellWidthMm;
        var p3 = new UnitId("P3");
        var p4 = new UnitId("P4");
        var h3Cell = new GridPosition(12, 7);

        // Teinte du mode « orienter vers une case », écrite en clair (cyan clair), distincte du jaune clair du curseur.
        var orientCyan = new Color(0.35f, 0.92f, 0.92f);

        // Non-fuite (touche 0), comme dans ActionsAsync : à chaque point de contrôle, aucun texte de l'interface ne nomme une
        // unité non-Joueur que le Joueur n'a pas connue depuis le dernier chargement (vue rendue par le moteur, rencontres
        // comprises) ; les fuites sont rapportées ensemble, à la fin.
        string[] others = BattleScenarios.For(BattleScenarios.Observation).Units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id.Value).ToArray();
        var revealed = new HashSet<string>();
        var leaks = new List<string>();
        int watched = 0;
        void Reveal(IEnumerable<KnownUnit> units) => revealed.UnionWith(units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id.Value));
        void Watch(string when)
        {
            watched++;
            Reveal(scene.View.Units);
            List<string> texts = UiTexts(scene).Where(text => scene.ConsultedSide == Side.Player || text != scene.ConsultedViewText).ToList();
            string[] leaked = others.Where(id => !revealed.Contains(id) && texts.Any(text => Names(text, id))).ToArray();
            if (leaked.Length > 0)
            {
                leaks.Add($"{when} : {string.Join(", ", leaked)}");
            }
        }

        async Task Look(string capture)
        {
            await settle(capture);
            Watch(capture);
        }

        KnownUnit UnitOf(UnitId id) => scene.View.Units.Single(unit => unit.Id == id);

        // Œil d'une unité tel que le moteur le donne, ramené au repère du plateau : le moteur place le centre de la case
        // (c, l) en (c·W, l·W), le plateau en ((c + ½)·W, (l + ½)·W).
        Vector3? EyeOf(UnitId id) => BattleRules.ObservationPoint(UnitOf(id), width) is { } point
            ? new Vector3((float)point.XMm + (width / 2f), (float)point.YMm + (width / 2f), (float)point.HeightMm)
            : null;
        string Relative(Vector3? point, Vector2 center) => point is Vector3 at ? $"({at.X - center.X:0},{at.Y - center.Y:0}) à {at.Z:0} mm" : "aucun";
        string Apex(Vector2 center) => scene.FieldOfViewApexMm is Vector2 top ? $"({top.X - center.X:0},{top.Y - center.Y:0})" : "aucun";

        // Action par l'interface, comparée au résultat du moteur sur l'état d'avant (comme Act dans ActionsAsync) ; en plus,
        // aucune marche (dernier ordre inchangé), et le mode « orienter vers une case » fermé, bouton relâché.
        async Task<(UnitActionResult Expected, bool Same)> Act(Func<BattleState, UnitActionResult> engine, Action input, string capture)
        {
            BattleState before = scene.State;
            WalkResult? lastWalk = scene.LastWalk;
            UnitActionResult expected = engine(before);
            int lines = scene.Journal.Count;
            input();
            await settle(capture);
            Reveal(expected.View.Units);
            Reveal(expected.Encountered);
            Watch(capture);
            bool same = scene.LastAction is { } done && done.Unit == expected.Unit && done.Kind == expected.Kind
                && done.Refusal == expected.Refusal && done.ActionRefusal == expected.ActionRefusal && done.Cost == expected.Cost
                && scene.View.Units.SequenceEqual(expected.View.Units, KnownUnitComparer.Instance)
                && scene.LastResult == expected.Message && scene.MessageText == expected.Message
                && (expected.Refusal == BattleCommandRefusal.None
                    ? scene.Journal.Count == lines + 1 && scene.Journal[^1] == expected.Message
                    : scene.Journal.Count == lines)
                && (expected.Accepted || expected.RevealedByObstruction.Count > 0 || ReferenceEquals(scene.State, before))
                && scene.Spotted.SequenceEqual(expected.Sighted.Select(unit => unit.Id))
                && ReferenceEquals(scene.LastWalk, lastWalk) && !scene.Orienting && !ui.OrientShown && !ui.OrientButton.ButtonPressed;
            return (expected, same);
        }

        Watch("v11b-touche-0");

        // A. À genou et debout : rendu inchangé. Œil du moteur et sommet du secteur au centre de la case, à 1 050 et 1 650 mm ;
        // tête de 180 mm de rayon sur l'axe de la case, 180 mm sous le sommet du volume (1 020 et 1 620 mm).
        var uprightTexts = new List<string>();
        bool uprightOk = true;
        foreach ((UnitId id, string name, float eyeHeight, float headHeight) in new[] { (p4, "a-genou", 1050f, 1020f), (p3, "debout", 1650f, 1620f) })
        {
            Click(root, Aim(scene, UnitOf(id).Position));
            Move(root, away);
            await Look($"v11b-{id}-{name}");
            Vector2 center = scene.Projection.CellCenterMm(UnitOf(id).Position);
            Vector3? eye = EyeOf(id);
            PaintedFigure? figure = scene.DrawnFigureOf(id);
            bool ok = scene.Selected == id && eye is Vector3 seen && new Vector2(seen.X, seen.Y).DistanceTo(center) < 0.5f && Mathf.Abs(seen.Z - eyeHeight) < 0.5f
                && scene.FieldOfViewApexMm is Vector2 apex && apex.DistanceTo(center) < 0.5f && FieldOfViewFaces(scene, UnitOf(id).Orientation)
                && figure is { } drawn && drawn.HeadMm.DistanceTo(new Vector3(center.X, center.Y, headHeight)) < 0.5f && Mathf.Abs(drawn.HeadRadiusMm - 180f) < 0.5f;
            uprightOk &= ok;
            uprightTexts.Add($"{id} ({BattleRules.Label(UnitOf(id).Posture)}) : œil du moteur {Relative(eye, center)}, sommet du secteur {Apex(center)}, tête "
                + (figure is { } painted ? $"{Relative(painted.HeadMm, center)}, rayon {painted.HeadRadiusMm:0}" : "absente"));
        }

        check(uprightOk,
            $"œil et tête debout et à genou inchangés (touche 0) : {string.Join(" ; ", uprightTexts)} ; attendus, relatifs au centre de la case : œil du moteur (0,0) à 1050 mm à genou et 1650 mm debout, sommet du secteur (0,0) ; tête (0,0) à 1020 et 1620 mm, rayon 180");

        // B. Mode « orienter vers une case », P3 debout, face au nord, sélectionné. Avant : bouton relâché dans la rangée
        // d'actions, après les pivots ; la case (5,3), dans la zone atteignable de P3, survolée en mode normal.
        var zoneCell = new GridPosition(5, 3);
        BattleState idle = scene.State;
        Rect2 orientRect = ui.OrientButton.GetGlobalRect();
        bool ready = scene.Selected == p3 && ui.ActionBar.Visible && ui.OrientButton.IsVisibleInTree() && !ui.OrientButton.ButtonPressed && !scene.Orienting
            && ui.OrientButton.TooltipText == "Orienter le soldat vers une case (F) : cliquer ensuite la case visée ; Échap, clic droit ou F : annuler"
            && ui.OrientCost.Text == "1 TU/8e" && ui.ActionsText.Split(" ; ").Length == 5
            && orientRect.Position.X > ui.PivotRightButton.GetGlobalRect().End.X && ui.ActionBar.GetGlobalRect().Encloses(orientRect)
            && !ui.ActionBar.GetGlobalRect().Intersects(ui.EventPanel.GetGlobalRect())
            && scene.Zone is { Accepted: true } zone && zone.Contains(zoneCell)
            && scene.HudText.Contains("\nF : orienter le soldat sélectionné vers une case", StringComparison.Ordinal);
        Vector2 zonePoint = Aim(scene, zoneCell);
        Move(root, away);
        Move(root, zonePoint);
        await Look("v11b-survol-normal");
        bool normalCursor = scene.Hovered == zoneCell && scene.CursorBoxColor == CursorYellow && scene.CursorText == "(5,3)" && scene.OrientPreview is null;
        PressKey(root, Key.F, Key.F);
        Move(root, away);
        Move(root, zonePoint);
        await Look("v11b-orienter-touche-f");
        bool shown = scene.Orienting && ui.OrientShown && ui.OrientButton.ButtonPressed && ui.EventPanel.Visible
            && ui.EventHeadline.Text == "Orienter P3 vers une case : clic gauche sur la case visée."
            && Tint(ui.EventHeadline.GetThemeColor("font_color"), orientCyan)
            && scene.Hovered == zoneCell && scene.CursorBoxColor is Color box && Tint(box, orientCyan)
            && scene.CursorMarks.Any(mark => mark.Width > 0f && Tint(mark.Color, orientCyan)) && !scene.CursorMarks.Any(mark => Tint(mark.Color with { A = 1f }, CursorYellow))
            && scene.CursorText == "(5,3) → NE"
            && scene.OrientPreview is { } preview && preview.Unit == p3 && preview.Facing == Direction.NE && Faces(preview.Arrow, Direction.NE)
            && BattleRules.DirectionToward(UnitOf(p3).Position, zoneCell) == Direction.NE
            && ReferenceEquals(scene.State, idle) && scene.LastAction is null;
        check(ready && normalCursor && shown,
            $"mode « orienter vers une case » (touche 0, P3 debout face au nord) : avant, bouton « Orienter (F) » relâché après les pivots, dans la rangée d'actions, coût « {ui.OrientCost.Text} », infobulle et ligne F du panneau ({ready}) ; survol normal de (5,3), dans la zone de P3 : boîte jaune clair, « (5,3) » ({normalCursor}) ; touche F : mode actif, bouton enfoncé, bandeau « {ui.EventHeadline.Text} » dans la teinte du mode, case survolée (voile, contour, boîte) en cyan clair, cartouche « {scene.CursorText} », flèche au sol vers {scene.OrientPreview?.Facing?.ToString() ?? "aucune"} (NE attendue, DirectionToward du moteur), rien d'envoyé au moteur ({shown})");

        // C. Échap annule le mode sans rien envoyer : la scène reste, P3 reste sélectionné. Puis tout fonctionne comme avant :
        // survol jaune clair, Q puis E (rotation de la vue), Alt (ciblage du terrain), Z puis X (pivots du moteur).
        PressKey(root, Key.Escape, Key.Escape);
        await Look("v11b-orienter-echap");
        string escapeText = scene.LastResult;
        bool escaped = tree.CurrentScene == scene && !scene.Orienting && !ui.OrientShown && !ui.OrientButton.ButtonPressed && scene.Selected == p3
            && ReferenceEquals(scene.State, idle) && scene.LastAction is null && scene.LastResult == "Orientation de P3 annulée (Échap)."
            && Tint(ui.EventHeadline.GetThemeColor("font_color"), CursorYellow);
        Move(root, away);
        Move(root, zonePoint);
        await Look("v11b-apres-echap-survol");
        bool hoverBack = scene.Hovered == zoneCell && scene.CursorBoxColor == CursorYellow && scene.CursorText == "(5,3)" && scene.OrientPreview is null;
        int rotation = scene.Projection.Rotation;
        PressKey(root, Key.Q, Key.Q);
        await Look("v11b-apres-echap-q");
        bool turnedLeft = scene.Projection.Rotation == (rotation + 1) % 4;
        PressKey(root, Key.E, Key.E);
        await Look("v11b-apres-echap-e");
        bool viewBack = turnedLeft && scene.Projection.Rotation == rotation && ReferenceEquals(scene.State, idle);
        zonePoint = Aim(scene, zoneCell);
        PushAlt(root, pressed: true);
        MoveAlt(root, away, alt: true);
        MoveAlt(root, zonePoint, alt: true);
        await Look("v11b-apres-echap-alt");
        bool altTerrain = scene.Targeting == TargetingMode.Terrain && scene.TargetingNoteText.StartsWith("Ciblage : terrain", StringComparison.Ordinal)
            && scene.Hovered == zoneCell && scene.CursorBoxColor == CursorYellow && !scene.Orienting;
        PushAlt(root, pressed: false);
        MoveAlt(root, away, alt: false);
        await Look("v11b-apres-echap-alt-relache");
        bool altBack = scene.Targeting == TargetingMode.Normal;
        (UnitActionResult left, bool leftSame) = await Act(state => BattleRules.Rotate(state, p3, Direction.NW), () => PressKey(root, Key.Z, Key.Z), "v11b-apres-echap-z");
        (UnitActionResult right, bool rightSame) = await Act(state => BattleRules.Rotate(state, p3, Direction.N), () => PressKey(root, Key.X, Key.X), "v11b-apres-echap-x");
        bool pivots = leftSame && rightSame && left.Accepted && right.Accepted && UnitOf(p3).Orientation == Direction.N;
        check(escaped && hoverBack && viewBack && altTerrain && altBack && pivots,
            $"Échap en mode « orienter » : mode annulé, scène de bataille gardée, P3 toujours sélectionné, état inchangé, message « {escapeText} » ({escaped}) ; ensuite, comme avant : survol jaune clair « (5,3) » ({hoverBack}), Q puis E : vue tournée puis revenue ({viewBack}), Alt : ciblage du terrain, curseur jaune clair ({altTerrain}), Alt relâchée : mode normal ({altBack}), Z puis X : pivots du moteur NW puis N ({pivots})");

        // Clic en mode sur (5,3), case de la zone atteignable : P3 se tourne vers elle (nord-est, un huitième), sans marcher ;
        // le clic suivant, sur (2,4), hors mode, est de nouveau un ordre de marche.
        Click(root, orientRect.GetCenter());
        zonePoint = Aim(scene, zoneCell);
        Move(root, away);
        Move(root, zonePoint);
        await Look("v11b-orienter-bouton");
        bool byButton = scene.Orienting && ui.OrientButton.ButtonPressed && scene.CursorText == "(5,3) → NE";
        GridPosition start = UnitOf(p3).Position;
        int tuBefore = UnitOf(p3).Resources?.Tu ?? -1;
        (UnitActionResult faced, bool facedSame) = await Act(state => BattleRules.RotateToward(state, p3, zoneCell), () => Click(root, zonePoint), "v11b-orienter-clic-zone");
        bool noWalk = facedSame && faced.Accepted && faced.Kind == UnitActionKind.Rotation && faced.Cost == new StepCost(1, 0)
            && UnitOf(p3).Orientation == Direction.NE && UnitOf(p3).Position == start && UnitOf(p3).Resources?.Tu == tuBefore - 1
            && scene.LastClickCell == zoneCell && scene.Selected == p3 && scene.LastWalk is null && scene.Trace.Count == 0;
        var north = new GridPosition(2, 4);
        WalkResult expectedWalk = BattleRules.OrderWalk(scene.State, p3, north);
        foreach (WalkStepReport step in expectedWalk.Steps)
        {
            Reveal(step.View.Units);
            Reveal(step.Encountered.Select(met => met.Unit));
            Reveal(step.RevealedByObstruction.Select(met => met.Unit));
        }

        Reveal(expectedWalk.State.ViewOf(Side.Player).Units);
        scene.ReplayClockRunning = false;
        Click(root, Aim(scene, north));
        await Look("v11b-marche-pas-1");
        for (int shownStep = 1; scene.Replaying && shownStep <= expectedWalk.Steps.Count; shownStep++)
        {
            scene.AdvanceReplay();
            await Look($"v11b-marche-pas-{shownStep + 1}");
        }

        scene.ReplayClockRunning = true;
        bool walked = expectedWalk.Accepted && !scene.Replaying && scene.LastWalk is { } lastWalk && lastWalk.Accepted && scene.LastResult == expectedWalk.Message
            && scene.View.Units.SequenceEqual(expectedWalk.State.ViewOf(Side.Player).Units, KnownUnitComparer.Instance) && UnitOf(p3).Position == north;
        check(byButton && noWalk && walked,
            $"clic en mode « orienter » sur (5,3), case de la zone atteignable de P3 (mode ouvert par le bouton : {byButton}) : « {faced.Message} », même résultat que le moteur ({facedSame}), P3 face NE, 1 TU, toujours en {start}, aucune marche, toujours sélectionné ({noWalk}) ; mode fermé ; clic suivant sur (2,4) : ordre de marche « {expectedWalk.Message} », même résultat que le moteur, P3 en {UnitOf(p3).Position} ({walked})");

        // Autres annulations, sans rien envoyer au moteur : clic droit (sélection gardée), F de nouveau, bouton de nouveau ;
        // Ctrl+F n'ouvre pas le mode ; R le ferme (sélection effacée) ; F sans sélection ne l'ouvre pas.
        BattleState still = scene.State;
        UnitActionResult? lastAction = scene.LastAction;
        PressKey(root, Key.F, Key.F);
        RightClick(root, zonePoint);
        await Look("v11b-orienter-clic-droit");
        bool rightCancel = !scene.Orienting && scene.Selected == p3 && scene.LastResult == "Orientation de P3 annulée (clic droit)." && !ui.OrientButton.ButtonPressed;
        PressKey(root, Key.F, Key.F);
        await Look("v11b-orienter-f-ouvert");
        bool reopened = scene.Orienting;
        PressKey(root, Key.F, Key.F);
        await Look("v11b-orienter-f-ferme");
        bool fCancel = reopened && !scene.Orienting && scene.LastResult == "Orientation de P3 annulée." && !ui.OrientButton.ButtonPressed;
        Click(root, ui.OrientButton.GetGlobalRect().GetCenter());
        await Look("v11b-orienter-bouton-ouvert");
        bool buttonOpened = scene.Orienting && ui.OrientButton.ButtonPressed;
        Click(root, ui.OrientButton.GetGlobalRect().GetCenter());
        await Look("v11b-orienter-bouton-ferme");
        bool buttonCancel = buttonOpened && !scene.Orienting && !ui.OrientButton.ButtonPressed;
        PressKey(root, Key.F, Key.F, ctrl: true);
        await Look("v11b-orienter-ctrl-f");
        bool ctrl = !scene.Orienting && !ui.OrientButton.ButtonPressed;
        bool untouched = ReferenceEquals(scene.State, still) && ReferenceEquals(scene.LastAction, lastAction);
        PressKey(root, Key.F, Key.F);
        PressKey(root, Key.R, Key.R);
        await Look("v11b-orienter-r");
        revealed.Clear();
        Watch("v11b-orienter-r");
        bool reset = !scene.Orienting && scene.Selected is null && !ui.OrientButton.ButtonPressed;
        PressKey(root, Key.F, Key.F);
        await Look("v11b-orienter-f-sans-selection");
        bool noSelection = !scene.Orienting && scene.LastAction is null && scene.LastResult.StartsWith("Aucune unité sélectionnée", StringComparison.Ordinal);
        check(rightCancel && fCancel && buttonCancel && ctrl && untouched && reset && noSelection,
            $"annulations du mode « orienter » sans rien envoyer : clic droit, sélection gardée ({rightCancel}) ; F de nouveau ({fCancel}) ; bouton de nouveau ({buttonCancel}) ; Ctrl+F n'ouvre pas le mode ({ctrl}) ; état et dernière action inchangés ({untouched}) ; R : mode fermé, sélection effacée ({reset}) ; F sans sélection : « {scene.LastResult} », mode fermé ({noSelection})");

        // D. P3 se couche (touche C), puis huit cases désignées, une par orientation, chacune à un huitième de la
        // précédente dans le sens horaire (1 TU), mode ouvert par la touche F et par le bouton en alternance. Attendus en
        // clair : l'orientation (secteur de 45° de la case vue depuis (2,5)) et le coût ; chaque effet comparé au moteur.
        Click(root, Aim(scene, UnitOf(p3).Position));
        Move(root, away);
        await Look("v11b-p3-selection");
        (UnitActionResult prone, bool proneSame) = await Act(state => BattleRules.ChangePosture(state, p3, Posture.Prone),
            () => PressKey(root, Key.C, Key.C), "v11b-p3-couche");
        bool lyingDown = scene.Selected == p3 && proneSame && prone.Accepted && UnitOf(p3).Posture == Posture.Prone && UnitOf(p3).Orientation == Direction.N;
        GridPosition home = UnitOf(p3).Position;
        var designations = new (GridPosition Cell, Direction Facing, string What)[]
        {
            (new GridPosition(5, 3), Direction.NE, "case vide, 3 colonnes à l'est et 2 lignes au nord : nord-est, et non est"),
            (h3Cell, Direction.E, "case de H3, cachée : rien n'en est montré au survol"),
            (new GridPosition(4, 6), Direction.SE, "case vide, 2 colonnes à l'est et 1 ligne au sud : sud-est"),
            (new GridPosition(1, 10), Direction.S, "case de P2, soldat du Joueur, qui n'est pas sélectionné"),
            (new GridPosition(1, 7), Direction.SW, "case de P4, soldat du Joueur derrière sa caisse, qui n'est pas sélectionné"),
            (new GridPosition(0, 5), Direction.W, "case vide du bord ouest"),
            (new GridPosition(0, 4), Direction.NW, "case vide, 2 colonnes à l'ouest et 1 ligne au nord : nord-ouest, et non ouest"),
            (new GridPosition(1, 1), Direction.N, "case de P1, soldat du Joueur, qui n'est pas sélectionné"),
        };
        for (int index = 0; index < designations.Length; index++)
        {
            (GridPosition cell, Direction facing, string what) = designations[index];
            bool byKey = index % 2 == 0;
            Move(root, away);
            if (byKey)
            {
                PressKey(root, Key.F, Key.F);
            }
            else
            {
                Click(root, ui.OrientButton.GetGlobalRect().GetCenter());
            }

            Vector2 point = Aim(scene, cell);
            Move(root, point);
            await Look($"v11b-couche-orienter-{index + 1}-{facing}-survol");
            bool hidden = cell != h3Cell
                || (scene.View.Units.All(unit => unit.Id.Value != "H3") && scene.HoverDetailText.Length == 0 && Mathf.Abs(scene.CursorHeightMm - width) < 0.5f);
            bool previewed = scene.Orienting && ui.OrientButton.ButtonPressed && scene.Hovered == cell && scene.CursorText == $"{cell} → {facing}"
                && scene.OrientPreview is { Facing: Direction aimed } arrow && aimed == facing && Faces(arrow.Arrow, facing)
                && BattleRules.DirectionToward(home, cell) == facing && hidden;
            string previewText = scene.CursorText;
            int tu = UnitOf(p3).Resources?.Tu ?? -1;
            (UnitActionResult turned, bool same) = await Act(state => BattleRules.RotateToward(state, p3, cell), () => Click(root, point),
                $"v11b-couche-orienter-{index + 1}-{facing}");
            KnownUnit lying = UnitOf(p3);
            // Adapté à l'ancrage du couché (même intention) : l'œil attendu en clair est au centre de la case (0 mm devant lui).
            Vector2 center = scene.Projection.CellCenterMm(lying.Position);
            Vector2 expectedEye = center + (Heading(facing) * LyingSurvey.EyeForwardMm);
            Vector3? eye = EyeOf(p3);
            PaintedFigure? figure = scene.DrawnFigureOf(p3);
            bool designated = scene.LastClickCell == cell && scene.Selected == p3 && lying.Position == home && lying.Posture == Posture.Prone;
            bool rotated = turned.Accepted && lying.Orientation == facing && turned.Cost == new StepCost(1, 0) && lying.Resources?.Tu == tu - 1;
            bool eyed = eye is Vector3 seen && new Vector2(seen.X, seen.Y).DistanceTo(expectedEye) < 0.5f && Mathf.Abs(seen.Z - LyingSurvey.EyeHeightMm) < 0.5f
                && scene.FieldOfViewApexMm is Vector2 apex && apex.DistanceTo(new Vector2(seen.X, seen.Y)) < 0.5f && FieldOfViewFaces(scene, facing)
                && figure is { } drawn && drawn.HeadMm.DistanceTo(seen) < 0.5f && Mathf.Abs(drawn.HeadRadiusMm - LyingSurvey.HeadRadiusMm) < 0.5f;
            check(lyingDown && previewed && same && designated && rotated && eyed,
                $"P3 couché, mode ouvert par {(byKey ? "la touche F" : "le bouton")}, case {cell} désignée ({what}) : aperçu « {previewText} » au survol, avant le clic, flèche {facing} ({previewed}) ; « {turned.Message} », même résultat que le moteur ({same}) ; P3 face {lying.Orientation}, coût {(turned.Cost is { } cost ? CostText(cost) : "aucun")}, {lying.Resources?.Tu} TU, toujours en {lying.Position} et sélectionné, aucune marche ({designated && rotated}) ; attendus en clair : face {facing}, 1 TU ; œil du moteur {Relative(eye, center)}, sommet du secteur {Apex(center)}, tête {(figure is { } painted ? $"{Relative(painted.HeadMm, center)}, rayon {painted.HeadRadiusMm:0}" : "absente")} ; attendus : œil au centre de la case (ancrage du couché), ({expectedEye.X - center.X:0},{expectedEye.Y - center.Y:0}) à {LyingSurvey.EyeHeightMm:0} mm, sommet du secteur à son aplomb, tête centrée sur lui, rayon {LyingSurvey.HeadRadiusMm:0} ({eyed})");
        }

        // Demi-tour (de N vers S, quatre huitièmes) et quart de tour (de S vers E, deux huitièmes) : coût proportionnel.
        var bigTurns = new (GridPosition Cell, Direction Facing, int Tu)[] { (new GridPosition(2, 9), Direction.S, 4), (new GridPosition(5, 5), Direction.E, 2) };
        var turnTexts = new List<string>();
        bool turnsOk = true;
        foreach ((GridPosition cell, Direction facing, int cost) in bigTurns)
        {
            PressKey(root, Key.F, Key.F);
            Vector2 point = Aim(scene, cell);
            Move(root, away);
            Move(root, point);
            await Look($"v11b-couche-orienter-{facing}-{cost}-survol");
            int tu = UnitOf(p3).Resources?.Tu ?? -1;
            (UnitActionResult turned, bool same) = await Act(state => BattleRules.RotateToward(state, p3, cell), () => Click(root, point),
                $"v11b-couche-orienter-{facing}-{cost}");
            bool ok = same && turned.Accepted && UnitOf(p3).Orientation == facing && turned.Cost == new StepCost(cost, 0) && UnitOf(p3).Resources?.Tu == tu - cost
                && UnitOf(p3).Position == home;
            turnsOk &= ok;
            turnTexts.Add($"{cell} : « {turned.Message} » ({ok})");
        }

        check(turnsOk,
            $"rotations directes de plusieurs huitièmes, P3 couché : {string.Join(" ; ", turnTexts)} ; attendus en clair : de N vers S, 4 TU ; de S vers E, 2 TU (1 TU par huitième) ; mêmes résultats que le moteur");

        // Refus sans coût : sa propre case (orientation inchangée) ; puis, après des changements de posture qui laissent 2 TU,
        // un demi-tour (4 TU) : TU insuffisantes.
        PressKey(root, Key.F, Key.F);
        Vector2 own = Aim(scene, home);
        Move(root, away);
        Move(root, own);
        await Look("v11b-couche-orienter-sa-case-survol");
        bool ownPreview = scene.Hovered == home && scene.CursorText == home.ToString() && scene.OrientPreview is { Facing: null } nothing && nothing.Arrow == Vector2.Zero;
        int ownTu = UnitOf(p3).Resources?.Tu ?? -1;
        (UnitActionResult ownCell, bool ownSame) = await Act(state => BattleRules.RotateToward(state, p3, home), () => Click(root, own), "v11b-couche-orienter-sa-case");
        bool ownRefused = ownPreview && ownSame && ownCell.ActionRefusal == ActionRefusal.Unchanged && UnitOf(p3).Resources?.Tu == ownTu
            && UnitOf(p3).Orientation == Direction.E && scene.Selected == p3;
        var drained = new List<string>();
        bool drainSame = true;
        for (int guard = 0; guard < 12 && (UnitOf(p3).Resources?.Tu ?? 0) >= 4; guard++)
        {
            bool lyingNow = UnitOf(p3).Posture == Posture.Prone;
            Posture next = lyingNow ? Posture.Kneeling : Posture.Prone;
            Move(root, away);
            (UnitActionResult changed, bool changedSame) = await Act(state => BattleRules.ChangePosture(state, p3, next),
                () => PressKey(root, lyingNow ? Key.G : Key.C, lyingNow ? Key.G : Key.C), $"v11b-p3-vidage-{guard + 1}");
            drainSame &= changedSame && changed.Accepted;
            drained.Add($"{(lyingNow ? "G" : "C")} {UnitOf(p3).Resources?.Tu}");
        }

        var westCell = new GridPosition(0, 5);
        PressKey(root, Key.F, Key.F);
        Vector2 west = Aim(scene, westCell);
        Move(root, away);
        Move(root, west);
        await Look("v11b-orienter-tu-insuffisantes-survol");
        int poorTu = UnitOf(p3).Resources?.Tu ?? -1;
        (UnitActionResult poor, bool poorSame) = await Act(state => BattleRules.RotateToward(state, p3, westCell), () => Click(root, west), "v11b-orienter-tu-insuffisantes");
        bool poorRefused = drainSame && poorTu == 2 && UnitOf(p3).Posture == Posture.Kneeling && poorSame && poor.ActionRefusal == ActionRefusal.InsufficientTu
            && UnitOf(p3).Resources?.Tu == 2 && UnitOf(p3).Orientation == Direction.E && scene.Selected == p3;
        check(ownRefused && poorRefused,
            $"refus sans coût, P3 : sa propre case {home} désignée (cartouche « {home} », aucune flèche : {ownPreview}) : « {ownCell.Message} », refus {ownCell.ActionRefusal}, même résultat que le moteur ({ownSame}), TU et face inchangées ; changements de posture ({string.Join(", ", drained)} ; mêmes résultats que le moteur : {drainSame}), puis (0,5) désignée, demi-tour de E vers W : « {poor.Message} », refus {poor.ActionRefusal}, même résultat que le moteur ({poorSame}) ; attendus en clair : Unchanged, puis InsufficientTu à 2 TU (4 TU demandés), à genou, face E, rien de débité");

        check(watched > 30 && leaks.Count == 0,
            $"non-fuite (touche 0, LOT-1T v1.1 phase 2) : à chacun des {watched} points de contrôle (survols et clics en mode « orienter », case de H3 cachée désignée comprise, annulations, marche, R), aucun texte de l'interface ne nomme une unité de {string.Join(", ", others)} que le Joueur n'a pas connue depuis le dernier chargement"
            + (leaks.Count > 0 ? $" (fuites : {string.Join(" ; ", leaks)})" : string.Empty));

        // E. Touche 8, unités sans profil : la touche F ouvre le mode (le client ne décide rien), et le clic sur une case
        // voisine, qui serait sinon un ordre de marche, est refusé par le moteur, comme Z et X ; rien d'autre ne change.
        PressKey(root, Key.Key8, Key.Key8);
        await settle("v11b-touche-8");
        KnownUnit walker = scene.View.Units.First(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit);
        Click(root, Aim(scene, walker.Position));
        await settle("v11b-touche-8-selection");
        GridPosition target = Enum.GetValues<Direction>().Select(direction => walker.Position.Step(direction))
            .First(cell => scene.View.Map.Contains(cell) && !scene.View.Map.IsBlocked(cell) && scene.View.Units.All(unit => unit.Position != cell));
        PressKey(root, Key.F, Key.F);
        Vector2 aim = Aim(scene, target);
        Move(root, away);
        Move(root, aim);
        await settle("v11b-touche-8-orienter");
        bool opened = scene.Orienting && !ui.ActionBar.Visible && scene.CursorBoxColor is Color cyan && Tint(cyan, orientCyan);
        BattleState before8 = scene.State;
        WalkResult? walk8 = scene.LastWalk;
        int lines8 = scene.Journal.Count;
        UnitActionResult expected8 = BattleRules.RotateToward(before8, walker.Id, target);
        Click(root, aim);
        await settle("v11b-touche-8-clic");
        check(opened && expected8.Refusal == BattleCommandRefusal.NoProfile && scene.LastAction?.Refusal == BattleCommandRefusal.NoProfile
            && ReferenceEquals(scene.State, before8) && scene.LastResult == expected8.Message && scene.Journal.Count == lines8 && !scene.Orienting
            && scene.Selected == walker.Id && ReferenceEquals(scene.LastWalk, walk8),
            $"touche 8, {walker.Id} sans profil : touche F, mode ouvert sans rangée d'actions ({opened}) ; clic sur {target}, voisine libre : refus du moteur « {scene.LastResult} » ({expected8.Refusal}), état, journal et sélection inchangés, aucune marche, mode fermé");

        // F. Tête de toute unité couchée peinte pendant tout le contrôle, à chaque image (relevé de LyingSurvey).
        int[] keys = [BattleScenarios.Main, BattleScenarios.PlayerUnitsUnfit, BattleScenarios.AllUnitsUnfit, BattleScenarios.Walk, BattleScenarios.Hidden, BattleScenarios.Observation];
        bool headsOk = keys.All(key => survey.HeadsAt(key).Heads > 0 && survey.HeadFaultsAt(key).Count == 0) && survey.HeadsAt(BattleScenarios.Observation).WithEye > 0;
        check(headsOk,
            $"tête des unités couchées peintes, à chaque image de tout le contrôle : {string.Join(", ", keys.Select(key => $"touche {key} : {survey.HeadsAt(key).Heads} relevés dont {survey.HeadsAt(key).WithEye} avec l'œil du moteur, {survey.HeadFaultsAt(key).Count} écarts"))} ; attendue en clair centrée au centre de la case (ancrage du couché), à {LyingSurvey.EyeHeightMm:0} mm, rayon {LyingSurvey.HeadRadiusMm:0}, et sur l'œil du moteur quand la vue le donne (soldats du Joueur de la touche 0)"
            + (headsOk ? string.Empty : $" ({string.Join(" ; ", keys.SelectMany(survey.HeadFaultsAt).Take(3))})"));

        // Forme, emprise, hauteur et figure de toute unité couchée peinte (relevé de LyingSurvey), réaffirmées ici : LyingAsync
        // ne les affirme que pour les images antérieures ; celles de BodiesAndEventsAsync et de cette partie (P3 couché dans
        // les huit orientations, corps de la touche 8) sont ainsi vérifiées aussi (relecture indépendante du LOT-1T v1.1, M1).
        bool lyingOk = keys.All(key => survey.SeenAt(key).Count > 0 && survey.FaultsAt(key).Count == 0);
        check(lyingOk,
            $"forme, emprise, hauteur et figure des unités couchées peintes, à chaque image jusqu'à la fin du contrôle (parties du LOT-1T v1.1 comprises) : {string.Join(", ", keys.Select(key => $"touche {key} : {survey.SeenAt(key).Values.Sum()} relevés, {survey.FaultsAt(key).Count} écarts"))} ; attendues comme dans LyingAsync (emprise {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} dans le sens de la face, autour du centre du volume du moteur, {LyingSurvey.BackMm:0} mm derrière le centre de la case, hauteur peinte et de ciblage {LyingSurvey.HeightMm:0} mm, figure selon l'état)"
            + (lyingOk ? string.Empty : $" ({string.Join(" ; ", keys.SelectMany(survey.FaultsAt).Take(3))})"));

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("v11b-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap hors du mode « orienter », après les contrôles du LOT-1T v1.1 phase 2 : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du LOT-1T v1.1 phase 2 (œil, orienter vers une case), durée totale {watch.Elapsed.TotalSeconds:0.0} s");

        static bool Tint(Color a, Color b) => Mathf.Abs(a.R - b.R) < 0.002f && Mathf.Abs(a.G - b.G) < 0.002f && Mathf.Abs(a.B - b.B) < 0.002f;
    }

    /// <summary>Enveloppe à l'écran de la boîte d'une emprise au sol (millimètres), du sol à <paramref name="topMm"/>.</summary>
    private static Vector2[] BoxHull(BattleScene scene, Vector2[] footMm, float topMm) =>
        ScreenHull([.. footMm.Select(corner => scene.Projection.Project(corner)), .. footMm.Select(corner => scene.Projection.Project(corner, topMm))]);

    /// <summary>
    /// Bas du plateau dessiné à l'écran : le plus bas des coins du sol de la carte et des emprises au sol des unités
    /// dessinées (les volumes montent vers le haut de l'écran).
    /// </summary>
    private static float BoardBottom(BattleScene scene)
    {
        float bottom = MapScreenBounds(scene).End.Y;
        foreach (KnownUnit unit in scene.DrawnUnits)
        {
            if (scene.DrawnFootprintOf(unit.Id) is { } foot)
            {
                bottom = Mathf.Max(bottom, foot.Max(corner => scene.Projection.Project(corner).Y));
            }
        }

        return bottom;
    }

    /// <summary>
    /// Écarts de la place du bandeau d'événements (LOT-1T v1.1, §6), vide s'il n'y en a aucun : il recoupe la zone du
    /// plateau, monte au-dessus du bas du plateau dessiné, recoupe la rangée d'actions montrée, le bouton du journal ou le
    /// bandeau d'unité, ou dépasse, replié, la hauteur de la bande de commandes.
    /// </summary>
    private static string LayoutFaults(BattleScene scene, BattleInterface ui)
    {
        if (!ui.EventPanel.Visible)
        {
            return string.Empty;
        }

        Rect2 panel = ui.EventPanel.GetGlobalRect();
        var faults = new List<string>();
        if (panel.Intersects(scene.BoardArea))
        {
            faults.Add($"recoupe la zone du plateau {scene.BoardArea}");
        }

        if (panel.Position.Y < BoardBottom(scene) - 0.5f)
        {
            faults.Add($"monte au-dessus du bas du plateau dessiné ({BoardBottom(scene):0})");
        }

        if (ui.ActionBar.Visible && panel.Intersects(ui.ActionBar.GetGlobalRect()))
        {
            faults.Add("recoupe la rangée d'actions");
        }

        if (panel.Intersects(ui.HistoryButton.GetGlobalRect()))
        {
            faults.Add("recoupe le bouton du journal");
        }

        if (panel.Intersects(ui.Banner.GetGlobalRect()))
        {
            faults.Add("recoupe le bandeau d'unité");
        }

        if (!ui.EventsExpanded && panel.Size.Y > BattleInterface.StripHeight + 0.5f)
        {
            faults.Add($"replié, {panel.Size.Y:0} px de haut");
        }

        return faults.Count == 0 ? string.Empty : $"bandeau {panel} : {string.Join(", ", faults)}";
    }

    /// <summary>
    /// Marge de la boîte de sélection autour de l'emprise, en millimètres, attendue en clair (présentation validée du
    /// lot 1R, reprise telle quelle par la correction de l'emprise couchée).
    /// </summary>
    private const float SelectionMarginMm = 90f;

    /// <summary>
    /// Relevé des unités couchées peintes (correction de l'emprise couchée, décision du propriétaire du 12 décembre 2026) :
    /// à chaque image du contrôle (après chaque attente d'images), dans la scène de bataille, chaque unité couchée peinte,
    /// corps compris, est comparée aux valeurs du propriétaire écrites ici en clair, et non à la vue : 600 mm de large,
    /// 1 200 mm de long dans le sens de la face (A8), 500 mm de haut. Sont comparés la forme peinte (largeur, profondeur,
    /// direction de la face), les sommets de l'emprise peinte au sol, la hauteur peinte (500 mm, corps compris) et les
    /// dimensions de la vue. Les unités relevées et les écarts sont rendus par touche de scénario. Adapté au LOT-1T v1.1
    /// (§3) : un corps était attendu en dalle de 0,08 case (HAUTEUR_CORPS de Kowlting) ; il est désormais peint, et
    /// ciblé, à la hauteur de son volume, comme toute unité couchée : l'attendu de hauteur devient 500 mm pour tous (même
    /// intention, comparer le dessin aux valeurs du propriétaire). S'y ajoute la figure peinte de chaque état, attendue en
    /// clair : couché volontaire (nez, aucune marque), inconscient (sans nez, « z »), mort (sans nez, croix), hauteurs
    /// peinte et de ciblage de 500 mm ; les styles relevés sont rendus par touche. Adapté à l'ancrage du couché (décision
    /// du propriétaire du 12 décembre 2026), même intention : l'emprise est attendue autour du centre du volume, écrit en
    /// clair 750 mm derrière le centre de la case, le long de la face, et égal à celui du moteur
    /// (<see cref="BattleRules.BodyCenter"/>) ; la vue doit donner ce décalage ; la tête est attendue au centre de la case.
    /// </summary>
    private sealed class LyingSurvey
    {
        internal const float WidthMm = 600f;
        internal const float LengthMm = 1800f;
        internal const float HeightMm = 500f;

        // Ancrage par la tête (décision du propriétaire du 12 décembre 2026), écrit en clair : la case de l'unité est celle
        // de sa tête ; le centre du volume est 750 mm derrière le centre de la case, le long de la face, et le corps s'étend
        // sur la case voisine opposée à la face (case arrière) ; conscient, inconscient ou mort.
        internal const float BackMm = 750f;

        // Œil et tête du couché (LOT-1T v1.1, §4, puis ancrage), écrits en clair : yeux à 350 mm, au centre de la case (0 mm
        // devant lui, soit 750 mm devant le centre du volume), sans décalage latéral (données du scénario de la touche 0) ;
        // tête peinte de 150 mm de rayon centrée sur eux, et au même endroit sans œil connu (autre camp, touches 5 à 9), ce
        // qui garde la tête dans le volume (750 + 150 = 900, le bout avant du corps ; 350 + 150 = 500, son sommet).
        internal const float EyeForwardMm = 0f;
        internal const float EyeHeightMm = 350f;
        internal const float HeadRadiusMm = 150f;

        private readonly Dictionary<int, SortedDictionary<string, int>> _seen = [];
        private readonly Dictionary<int, SortedSet<string>> _styles = [];
        private readonly Dictionary<int, List<string>> _faults = [];
        private readonly Dictionary<int, (int Heads, int WithEye)> _heads = [];
        private readonly Dictionary<int, List<string>> _headFaults = [];
        private readonly Dictionary<int, int> _frames = [];
        private readonly Dictionary<int, Tally> _marks = [];

        /// <summary>
        /// Relevé d'une touche (consolidation de l'ancrage du couché) : images relevées, couchés relevés par unité,
        /// écarts d'emprise et écarts de tête.
        /// </summary>
        internal readonly record struct Tally(int Frames, IReadOnlyDictionary<string, int> Seen,
            IReadOnlyList<string> Faults, IReadOnlyList<string> HeadFaults);

        /// <summary>
        /// Marque la dernière vérification du relevé : ce qui est relevé ensuite, à chaque touche, est rendu à part
        /// (<see cref="SinceMark"/>), pour être vérifié à la fin du contrôle avec les mêmes critères.
        /// </summary>
        internal void Mark()
        {
            _marks.Clear();
            foreach (int key in _frames.Keys)
            {
                _marks[key] = new Tally(_frames[key], SeenAt(key).ToDictionary(pair => pair.Key, pair => pair.Value),
                    [.. FaultsAt(key)], [.. HeadFaultsAt(key)]);
            }
        }

        /// <summary>Touches dont au moins une image a été relevée depuis la marque, dans l'ordre croissant.</summary>
        internal int[] KeysSinceMark() =>
            [.. _frames.Keys.Where(key => _frames[key] > (_marks.TryGetValue(key, out Tally mark) ? mark.Frames : 0))
                .Order()];

        /// <summary>
        /// Images, couchés et écarts relevés à une touche depuis la marque, ou depuis le début sans marque.
        /// </summary>
        internal Tally SinceMark(int key)
        {
            Tally mark = _marks.GetValueOrDefault(key, new Tally(0, new Dictionary<string, int>(), [], []));
            return new Tally(_frames.GetValueOrDefault(key) - mark.Frames,
                SeenAt(key).Select(pair => (pair.Key, Count: pair.Value - mark.Seen.GetValueOrDefault(pair.Key)))
                    .Where(pair => pair.Count > 0).ToDictionary(pair => pair.Key, pair => pair.Count),
                [.. FaultsAt(key).Skip(mark.Faults.Count)], [.. HeadFaultsAt(key).Skip(mark.HeadFaults.Count)]);
        }

        /// <summary>Têtes couchées relevées à une touche (LOT-1T v1.1, phase 2) : toutes, et celles dont le moteur donne l'œil.</summary>
        internal (int Heads, int WithEye) HeadsAt(int key) => _heads.GetValueOrDefault(key);

        /// <summary>Écarts de la tête peinte des unités couchées à une touche, relevés à part des écarts d'emprise.</summary>
        internal IReadOnlyList<string> HeadFaultsAt(int key) => _headFaults.TryGetValue(key, out List<string>? faults) ? faults : [];

        internal IReadOnlyDictionary<string, int> SeenAt(int key) => _seen.TryGetValue(key, out SortedDictionary<string, int>? seen) ? seen : new SortedDictionary<string, int>();

        /// <summary>Styles de figure relevés à une touche, « unité : style », par exemple « H4 : Unconscious ».</summary>
        internal IReadOnlyCollection<string> StylesAt(int key) => _styles.TryGetValue(key, out SortedSet<string>? styles) ? styles : [];

        /// <summary>Style, nez et marque attendus, en clair, d'une unité couchée selon son état.</summary>
        internal static (FigureStyle Style, bool Nose, FigureMark Mark) ExpectedFigure(UnitCondition condition) => condition switch
        {
            UnitCondition.Dead => (FigureStyle.Dead, false, FigureMark.Struck),
            UnitCondition.Unconscious => (FigureStyle.Unconscious, false, FigureMark.Asleep),
            _ => (FigureStyle.Prone, true, FigureMark.None),
        };

        internal IReadOnlyList<string> FaultsAt(int key) => _faults.TryGetValue(key, out List<string>? faults) ? faults : [];

        internal static bool Near(float measured, float expected) => Mathf.Abs(measured - expected) < 0.5f;

        /// <summary>
        /// Dimensions et décalage d'une unité couchée dans la vue : ceux du propriétaire, au millimètre (volume ancré par la
        /// tête, centre 750 mm en arrière, <see cref="KnownUnit.ForwardOffsetMm"/> = −750).
        /// </summary>
        internal static bool DataMatches(KnownUnit unit) =>
            unit.Posture == Posture.Prone && unit.WidthMm == (int)WidthMm && unit.DepthMm == (int)LengthMm && unit.HeightMm == (int)HeightMm
            && unit.ForwardOffsetMm == -(int)BackMm;

        /// <summary>Centre attendu du volume d'une unité couchée, écrit en clair : 750 mm derrière le centre de sa case, le long de la face.</summary>
        internal static Vector2 AnchoredCenter(Vector2 cellCenter, Direction facing) => cellCenter - (Heading(facing) * BackMm);

        /// <summary>Sommets attendus d'une emprise : centre ± <paramref name="along"/>·avant ± <paramref name="across"/>·droite.</summary>
        internal static Vector2[] Corners(Vector2 center, Direction facing, float along, float across)
        {
            Vector2 forward = Heading(facing);
            var right = new Vector2(-forward.Y, forward.X);
            return [center - (forward * along) - (right * across), center - (forward * along) + (right * across),
                center + (forward * along) + (right * across), center + (forward * along) - (right * across)];
        }

        /// <summary>Les quatre sommets peints sont les quatre sommets attendus, à 0,5 mm près, dans un ordre quelconque.</summary>
        internal static bool SameCorners(Vector2[]? painted, Vector2[] expected) =>
            painted is { Length: 4 } && expected.All(corner => painted.Any(point => point.DistanceTo(corner) < 0.5f))
            && painted.All(point => expected.Any(corner => point.DistanceTo(corner) < 0.5f));

        /// <summary>Sommets relatifs au centre, au millimètre, par exemple « (-300,-600) (300,-600) … ».</summary>
        internal static string Offsets(Vector2[]? points, Vector2 center) =>
            points is null ? "aucun" : string.Join(" ", points.Select(point => $"({point.X - center.X:0},{point.Y - center.Y:0})"));

        /// <summary>Relève les unités couchées peintes au dernier dessin de la scène et leurs écarts aux valeurs du propriétaire.</summary>
        internal void Sample(BattleScene scene, string when)
        {
            _frames[scene.Scenario] = _frames.GetValueOrDefault(scene.Scenario) + 1;
            foreach (KnownUnit unit in scene.DrawnUnits.Where(unit => unit.Posture == Posture.Prone))
            {
                if (!_seen.TryGetValue(scene.Scenario, out SortedDictionary<string, int>? seen))
                {
                    _seen[scene.Scenario] = seen = new SortedDictionary<string, int>(StringComparer.Ordinal);
                }

                seen[unit.Id.Value] = seen.GetValueOrDefault(unit.Id.Value) + 1;
                Vector2 cellCenter = scene.Projection.CellCenterMm(unit.Position);
                Vector2 center = AnchoredCenter(cellCenter, unit.Orientation);
                Vector2 engineCenter = BodyCenterOf(scene, unit);
                Vector2[]? foot = scene.DrawnFootprintOf(unit.Id);
                (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)? shape = scene.DrawnShapeOf(unit.Id);
                PaintedFigure? figure = scene.DrawnFigureOf(unit.Id);
                (FigureStyle style, bool nose, FigureMark mark) = ExpectedFigure(unit.Condition);
                if (figure is { } styled)
                {
                    if (!_styles.TryGetValue(scene.Scenario, out SortedSet<string>? styles))
                    {
                        _styles[scene.Scenario] = styles = new SortedSet<string>(StringComparer.Ordinal);
                    }

                    styles.Add($"{unit.Id} : {styled.Style}");
                }

                bool good = DataMatches(unit) && engineCenter.DistanceTo(center) < 0.5f && shape is { } painted && Near(painted.WidthMm, WidthMm)
                    && Near(painted.DepthMm, LengthMm) && Near(painted.HeightMm, HeightMm) && Faces(painted.Forward, unit.Orientation)
                    && SameCorners(foot, Corners(center, unit.Orientation, LengthMm / 2f, WidthMm / 2f))
                    && figure is { } drawnFigure && drawnFigure.Style == style && drawnFigure.Nose == nose && drawnFigure.Mark == mark
                    && Near(drawnFigure.TopMm, HeightMm) && Near(drawnFigure.TargetTopMm, HeightMm);
                if (!good)
                {
                    if (!_faults.TryGetValue(scene.Scenario, out List<string>? faults))
                    {
                        _faults[scene.Scenario] = faults = [];
                    }

                    faults.Add($"{when} : {unit.Id} ({BattleRules.Label(unit.Condition)}) face {unit.Orientation}, vue {unit.WidthMm} × {unit.DepthMm} × {unit.HeightMm}, décalage {unit.ForwardOffsetMm}, peinte "
                        + (shape is { } drawn ? $"{drawn.WidthMm:0} × {drawn.DepthMm:0} × {drawn.HeightMm:0}, face {drawn.Forward}" : "sans forme")
                        + $", centre du volume du moteur {Offsets([engineCenter], cellCenter)} du centre de la case (attendu {Offsets([center], cellCenter)})"
                        + $", sommets relatifs au centre attendu {Offsets(foot, center)}, figure "
                        + (figure is { } seenFigure ? $"{seenFigure.Style}, nez {seenFigure.Nose}, marque {seenFigure.Mark}, sommet {seenFigure.TopMm:0}, ciblage {seenFigure.TargetTopMm:0}" : "aucune")
                        + $" (attendue {style}, nez {nose}, marque {mark})");
                }

                SampleHead(scene, unit, cellCenter, figure, when);
            }
        }

        /// <summary>
        /// Tête peinte d'une unité couchée (LOT-1T v1.1, phase 2), relevée à part : centre attendu en clair au centre de la
        /// case (ancrage du couché ; 750 mm devant lui avant l'ancrage), à 350 mm de haut, rayon 150 mm ; quand le moteur
        /// donne l'œil de l'unité (<see cref="BattleRules.ObservationPoint"/>, unité du Joueur dotée d'un profil), centre
        /// égal aussi à cet œil, ramené au repère du plateau (centre de la case (c, l) en ((c + ½)·W, (l + ½)·W) au lieu de
        /// (c·W, l·W)).
        /// </summary>
        private void SampleHead(BattleScene scene, KnownUnit unit, Vector2 center, PaintedFigure? figure, string when)
        {
            int width = scene.View.Map.CellWidthMm;
            Vector2 ground = center + (Heading(unit.Orientation) * EyeForwardMm);
            var expected = new Vector3(ground.X, ground.Y, EyeHeightMm);
            Vector3? eye = BattleRules.ObservationPoint(unit, width) is { } point
                ? new Vector3((float)point.XMm + (width / 2f), (float)point.YMm + (width / 2f), (float)point.HeightMm)
                : null;
            (int heads, int withEye) = _heads.GetValueOrDefault(scene.Scenario);
            _heads[scene.Scenario] = (heads + 1, withEye + (eye is null ? 0 : 1));
            bool good = figure is { } drawn && drawn.HeadMm.DistanceTo(expected) < 0.5f && Near(drawn.HeadRadiusMm, HeadRadiusMm)
                && (eye is not Vector3 seen || drawn.HeadMm.DistanceTo(seen) < 0.5f);
            if (!good)
            {
                if (!_headFaults.TryGetValue(scene.Scenario, out List<string>? faults))
                {
                    _headFaults[scene.Scenario] = faults = [];
                }

                faults.Add($"{when} : {unit.Id} face {unit.Orientation}, tête peinte "
                    + (figure is { } painted ? $"({painted.HeadMm.X - center.X:0},{painted.HeadMm.Y - center.Y:0}) du centre de la case, à {painted.HeadMm.Z:0} mm, rayon {painted.HeadRadiusMm:0}" : "absente")
                    + $", attendue ({expected.X - center.X:0},{expected.Y - center.Y:0}) à {EyeHeightMm:0} mm, rayon {HeadRadiusMm:0}"
                    + (eye is Vector3 known ? $", œil du moteur ({known.X - center.X:0},{known.Y - center.Y:0}) à {known.Z:0} mm" : ", œil non donné par la vue"));
            }
        }
    }

    /// <summary>
    /// Concordance du dessin, du volume physique, du cadre de sélection et du ciblage pour le gabarit couché de 1 800 mm,
    /// partie qui déborde sur les cases voisines comprise (mandat du LOT-1T, dernières observations, §1), après tous les
    /// contrôles antérieurs, inchangés et dans le même ordre. Unités couchées réelles : touche 5, P4 (E), P5 (NE), H4 (N) et
    /// N2 (SE) ; touche 0, P3 couché puis tourné dans les huit orientations, comme <see cref="LyingAsync"/>. Adapté à
    /// l'ancrage du couché (décision du propriétaire du 12 décembre 2026 ; étude de l'ancrage, §2.8), même intention : le
    /// corps ne déborde plus que vers l'arrière, la tête restant dans la case. Pour chacune : (a) emprise peinte et cadre
    /// de sélection comparés aux sommets attendus en clair (centre du volume, 750 mm derrière le centre de la case, ± 900 mm
    /// devant ± 300 mm à droite, marge de 90 mm pour le cadre), les deux sommets arrière hors de la case, les deux avant
    /// dedans ; cases du couché (<see cref="BattleRules.UnitCells"/> : sa case, puis la case arrière), et, sélectionné, le
    /// cadre sur ces deux cases ; (b) pointeur sur les jambes, au-dessus de la case arrière : mode « unités », la règle et
    /// le survol désignent l'unité, le curseur met en évidence ses deux cases, et le clic vise sa case ; mode « terrain »
    /// (règle, puis survol, Alt tenue), la case arrière, seule ; (c) tête centrée sur l'œil du moteur, au centre de la case,
    /// à 350 mm, quand la vue le donne (P3), et au même endroit pour les autres, dont la vue ne donne pas l'œil ; (d) partie
    /// vide de la case arrière, au sol, hors de toute silhouette : la règle et le survol désignent la case arrière, que le
    /// curseur met seule en évidence. Rien n'est recalculé ici : les attendus sont écrits en clair d'après le gabarit du
    /// propriétaire.
    /// </summary>
    private static async Task LyingOverhangAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle, LyingSurvey survey)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("debord-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"débord de l'emprise couchée, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        const float HeadForwardMm = LyingSurvey.EyeForwardMm;

        // Sonde d'une unité couchée : (a), (b), (c) et (d) pour l'orientation courante de la vue ; rend aussi si les jambes
        // n'ont pas pu être visées, recouvertes par d'autres unités (non testé, dit tel).
        async Task<(bool Ok, bool Untested, string Text)> Probe(UnitId id, string capture, bool expectEye)
        {
            KnownUnit unit = scene.View.Units.Single(known => known.Id == id);
            float cellWidth = scene.Projection.CellWidthMm;
            Vector2 cellCenter = scene.Projection.CellCenterMm(unit.Position);
            Direction facing = unit.Orientation;
            Vector2 center = LyingSurvey.AnchoredCenter(cellCenter, facing);
            Vector2 forward = Heading(facing);
            var right = new Vector2(-forward.Y, forward.X);
            GridPosition rear = unit.Position.Step(Opposite(facing));
            GridPosition[] cells = [unit.Position, rear];
            Vector2[] expectedFoot = LyingSurvey.Corners(center, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f);
            bool OutsideCell(Vector2 point) => Mathf.Abs(point.X - cellCenter.X) > (cellWidth / 2f) + 0.5f || Mathf.Abs(point.Y - cellCenter.Y) > (cellWidth / 2f) + 0.5f;

            // (a) emprise peinte et cadre de sélection, avec la part qui sort de la case : les pieds (sommets 0 et 1 de
            // Corners) dehors, la tête (sommets 2 et 3) dedans ; cases du couché, et, sélectionné, le cadre sur les deux.
            Vector2[]? foot = scene.DrawnFootprintOf(id);
            int outside = expectedFoot.Count(OutsideCell);
            bool anchored = OutsideCell(expectedFoot[0]) && OutsideCell(expectedFoot[1]) && !OutsideCell(expectedFoot[2]) && !OutsideCell(expectedFoot[3]);
            bool footed = LyingSurvey.SameCorners(foot, expectedFoot) && anchored && foot is not null && foot.Count(OutsideCell) == outside
                && BattleRules.UnitCells(unit).SequenceEqual(cells) && scene.View.Map.Contains(rear);
            Vector2[]? box = scene.SelectionFootprint;
            bool selected = scene.SelectionBoxed == id;
            GridPosition[] selectionCells = [.. scene.SelectionCells];
            Vector2[] expectedBox = LyingSurvey.Corners(center, facing, (LyingSurvey.LengthMm / 2f) + SelectionMarginMm, (LyingSurvey.WidthMm / 2f) + SelectionMarginMm);
            bool boxed = !selected || (LyingSurvey.SameCorners(box, expectedBox) && box is not null && box.Count(OutsideCell) >= outside && SameCells(selectionCells, cells));

            // (c) tête sur l'œil du moteur (au centre de la case, 350 mm de haut), ou, sans œil donné, au même endroit.
            PaintedFigure? figure = scene.DrawnFigureOf(id);
            Vector2 headGround = cellCenter + (forward * HeadForwardMm);
            var expectedHead = new Vector3(headGround.X, headGround.Y, LyingSurvey.EyeHeightMm);
            Vector3? eye = BattleRules.ObservationPoint(unit, (int)cellWidth) is { } point
                ? new Vector3((float)point.XMm + (cellWidth / 2f), (float)point.YMm + (cellWidth / 2f), (float)point.HeightMm)
                : null;
            bool headed = figure is { } drawn && drawn.HeadMm.DistanceTo(expectedHead) < 0.5f && LyingSurvey.Near(drawn.HeadRadiusMm, LyingSurvey.HeadRadiusMm)
                && (eye is null ? !expectEye : expectEye && eye is Vector3 known && known.DistanceTo(expectedHead) < 0.5f && drawn.HeadMm.DistanceTo(known) < 0.5f)
                && (!selected || scene.FieldOfViewApexMm is not Vector2 apex || !expectEye || apex.DistanceTo(headGround) < 0.5f);

            // (b) jambes : un point du volume (800 à 1 640 mm derrière le centre de la case, jusqu'à 250 mm de côté, 0 à
            // 350 mm de haut) au-dessus de la case arrière, au sol comme à l'écran, dans la silhouette du couché et hors des
            // autres.
            Vector2[] ownHull = StandingHull(scene, unit);
            Vector2[][] otherHulls = [.. scene.DrawnUnits.Where(other => other.Id != id).Select(other => StandingHull(scene, other))];
            var parts = new List<string>();
            bool targeted = true;
            bool untested = false;
            var every = (from behind in Enumerable.Range(0, 43).Select(step => 800f + (step * 20f))
                         from across in new[] { 0f, 100f, -100f, 200f, -200f, 250f, -250f }
                         from height in new[] { 350f, 250f, 150f, 50f, 0f }
                         let world = cellCenter - (forward * behind) + (right * across)
                         let ground = new GridPosition((int)Mathf.Floor(world.X / cellWidth), (int)Mathf.Floor(world.Y / cellWidth))
                         let screen = scene.Projection.Project(world, height)
                         select (Screen: screen, Ground: ground, Behind: behind, Across: across, Height: height)).ToList();
            var legs = every.Where(c => c.Ground == rear && scene.BoardArea.HasPoint(c.Screen) && scene.Projection.CellAt(c.Screen) == rear
                && InsideBy(ownHull, c.Screen) > 0.75f).ToList();
            int covered = legs.Count;
            legs = [.. legs.Where(c => otherHulls.All(hull => InsideBy(hull, c.Screen) < -3f)).OrderByDescending(c => InsideBy(ownHull, c.Screen))];
            if (legs.Count == 0 && covered > 0)
            {
                // Seules d'autres silhouettes recouvrent les jambes : la règle y vise légitimement l'unité dessinée devant ;
                // elles ne sont pas testées ici (dit tel).
                untested = true;
                parts.Add("jambes : partie au-dessus de la case arrière recouverte par d'autres unités (non testé)");
            }
            else if (legs.Count == 0)
            {
                targeted = false;
                parts.Add($"jambes : aucun point du corps au-dessus de la case arrière {rear}, hors des autres unités (sur {every.Count} essayés : au-dessus de la case arrière au sol {every.Count(c => c.Ground == rear)}, dans la zone du plateau {every.Count(c => scene.BoardArea.HasPoint(c.Screen))}, même case à l'écran {every.Count(c => scene.Projection.CellAt(c.Screen) == rear)}, dans le volume {every.Count(c => InsideBy(ownHull, c.Screen) > 0.75f)})");
            }
            else
            {
                (Vector2 pointer, _, float behind, float side, float altitude) = legs[0];
                (GridPosition? ruleCell, KnownUnit? ruleUnit) = scene.TargetAt(pointer, TargetingMode.Normal);
                (GridPosition? terrainCell, KnownUnit? terrainUnit) = scene.TargetAt(pointer, TargetingMode.Terrain);
                bool byRule = ruleUnit?.Id == id && ruleCell == unit.Position && terrainUnit is null && terrainCell == rear;

                Move(root, away);
                Move(root, pointer);
                await settle($"{capture}-jambes-survol");
                GridPosition? hovered = scene.Hovered;
                bool unitHover = scene.Targeting == TargetingMode.Normal && hovered == unit.Position && Names(scene.HoverDetailText, id.Value);
                GridPosition[] hoverCells = [.. scene.CursorCells];
                bool bothLit = hoverCells.SequenceEqual(cells) && CursorPaintedOn(scene, cells);
                BattleState beforeClick = scene.State;
                Click(root, pointer);
                await settle($"{capture}-jambes-clic");
                bool unitClick = scene.LastClickCell == unit.Position && ReferenceEquals(scene.State, beforeClick);
                Move(root, away);
                PushAlt(root, pressed: true);
                MoveAlt(root, away, alt: true);
                MoveAlt(root, pointer, alt: true);
                await settle($"{capture}-jambes-terrain");
                bool terrainHover = scene.Targeting == TargetingMode.Terrain && scene.Hovered == rear && !Names(scene.HoverDetailText, id.Value);
                GridPosition[] terrainCells = [.. scene.CursorCells];
                bool rearLit = terrainCells.SequenceEqual([rear]) && CursorPaintedOn(scene, [rear]);
                PushAlt(root, pressed: false);
                MoveAlt(root, away, alt: false);
                await settle($"{capture}-jambes-alt-relachee");
                bool ok = byRule && unitHover && bothLit && unitClick && terrainHover && rearLit && scene.Targeting == TargetingMode.Normal;
                targeted &= ok;
                parts.Add($"jambes à {behind:0} mm derrière le centre de la case, {side:0} mm de côté, {altitude:0} mm de haut, au-dessus de la case arrière {rear} : unités, règle {ruleUnit?.Id.Value ?? "sol"}/{ruleCell?.ToString() ?? "aucune"} ({byRule}), survol {(unitHover ? "l'unité" : hovered?.ToString() ?? "aucun")}, cases mises en évidence {CellsText(hoverCells)} ({bothLit}), clic {scene.LastClickCell?.ToString() ?? "aucun"} ({unitClick}) ; terrain, survol {terrainHover}, cases mises en évidence {CellsText(terrainCells)} ({rearLit})");
            }

            // (d) partie vide de la case arrière : un point de son sol hors de toute silhouette, la sienne comprise, de plus
            // de 3 px (le plus dégagé) ; la règle et le survol y désignent la case arrière, que le curseur met seule en évidence.
            Vector2 rearCenter = scene.Projection.CellCenterMm(rear);
            Vector2[][] allHulls = [ownHull, .. otherHulls];
            var empty = (from dx in Enumerable.Range(-7, 15)
                         from dy in Enumerable.Range(-7, 15)
                         let world = rearCenter + new Vector2(dx * 100f, dy * 100f)
                         let screen = scene.Projection.Project(world)
                         where scene.BoardArea.HasPoint(screen) && scene.Projection.CellAt(screen) == rear
                         let clearance = -allHulls.Max(hull => InsideBy(hull, screen))
                         where clearance > 3f
                         orderby clearance descending
                         select (Screen: screen, World: world, Clearance: clearance)).ToList();
            bool emptyOk = false;
            if (empty.Count == 0)
            {
                parts.Add($"partie vide de la case arrière {rear} : aucun point de son sol hors de toute silhouette de plus de 3 px");
            }
            else
            {
                (Vector2 spot, Vector2 ground, float clearance) = empty[0];
                (GridPosition? emptyCell, KnownUnit? emptyUnit) = scene.TargetAt(spot, TargetingMode.Normal);
                Move(root, away);
                Move(root, spot);
                await settle($"{capture}-case-arriere-vide");
                GridPosition? emptyHovered = scene.Hovered;
                GridPosition[] emptyCells = [.. scene.CursorCells];
                emptyOk = emptyCell == rear && emptyUnit is null && emptyHovered == rear && emptyCells.SequenceEqual([rear]) && CursorPaintedOn(scene, [rear]);
                Move(root, away);
                parts.Add($"partie vide de la case arrière {rear}, au sol ({ground.X - rearCenter.X:0},{ground.Y - rearCenter.Y:0}) de son centre, à plus de {clearance:0.0} px de toute silhouette : règle {emptyUnit?.Id.Value ?? "sol"}/{emptyCell?.ToString() ?? "aucune"}, survol {emptyHovered?.ToString() ?? "aucun"}, cases mises en évidence {CellsText(emptyCells)} ({emptyOk})");
            }

            string text = $"{id} face {facing} : emprise peinte, relative au centre du volume attendu ({LyingSurvey.Offsets([center], cellCenter)} du centre de la case), {LyingSurvey.Offsets(foot, center)}, dont {outside} sommet(s) hors de la case, les pieds ({footed}) ; cases du couché {CellsText([.. BattleRules.UnitCells(unit)])} ; cadre {(selected ? $"{LyingSurvey.Offsets(box, center)}, sur les cases {CellsText(selectionCells)}" : "non sélectionnée")} ({boxed}) ; tête {(figure is { } head ? $"({head.HeadMm.X - cellCenter.X:0},{head.HeadMm.Y - cellCenter.Y:0}) du centre de la case à {head.HeadMm.Z:0} mm" : "absente")}, attendue ({headGround.X - cellCenter.X:0},{headGround.Y - cellCenter.Y:0}) à {LyingSurvey.EyeHeightMm:0} mm, œil du moteur {(eye is Vector3 seen ? $"({seen.X - cellCenter.X:0},{seen.Y - cellCenter.Y:0}) à {seen.Z:0}" : "non donné")} ({headed}) ; {string.Join(" ; ", parts)}";
            return (footed && boxed && headed && targeted && emptyOk, untested, text);
        }

        // Touche 5 : quatre unités couchées réelles. P4 est sélectionné d'abord, s'il peut l'être, pour comparer son cadre.
        var probes = new List<(bool Ok, bool Untested, string Text)>();
        foreach ((string unit, Direction face) in new[] { ("P4", Direction.E), ("P5", Direction.NE), ("H4", Direction.N), ("N2", Direction.SE) })
        {
            var id = new UnitId(unit);
            KnownUnit lying = scene.View.Units.Single(known => known.Id == id);
            Move(root, away);
            if (id.Value.StartsWith('P'))
            {
                Click(root, Aim(scene, lying.Position));
                await settle($"debord-{unit}-selection");
            }

            (bool ok, bool untested, string text) = await Probe(id, $"debord-{unit}", expectEye: false);
            probes.Add((ok && lying.Orientation == face && LyingSurvey.DataMatches(lying), untested, text));
        }

        check(probes.All(probe => probe.Ok) && probes.Count(probe => probe.Untested) <= 1,
            $"débord de l'emprise couchée (touche 5, P4 E, P5 NE, H4 N, N2 SE ; gabarit {LyingSurvey.WidthMm:0} × {LyingSurvey.LengthMm:0} × {LyingSurvey.HeightMm:0}, ancré par la tête) : emprise peinte et cadre de sélection d'après le moteur, pieds hors de la case et tête dedans ; jambes au-dessus de la case arrière : l'unité en mode unités (règle, survol, clic ; ses deux cases mises en évidence), la case arrière seule en mode terrain ; partie vide de la case arrière : la case ; tête au centre de la case ; jambes non testées, recouvertes par d'autres unités : {probes.Count(probe => probe.Untested)} (au plus 1) : {string.Join(" || ", probes.Select(probe => probe.Text))}");

        // Touche 0 : P3 se couche, puis pivote d'un huitième à la fois dans les huit orientations (touche X).
        PressKey(root, (Key)'à', Key.Key0);
        await settle("debord-touche-0");
        var p3 = new UnitId("P3");
        PressKey(root, Key.R, Key.R);
        await settle("debord-touche-0-r");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == p3).Position));
        await settle("debord-p3");
        Move(root, away);
        PressKey(root, Key.C, Key.C);
        await settle("debord-p3-couche");
        var eights = new List<(bool Ok, bool Untested, string Text)>();
        for (int eighth = 0; eighth < 8; eighth++)
        {
            KnownUnit lying = scene.View.Units.Single(unit => unit.Id == p3);
            (bool ok, bool untested, string text) = await Probe(p3, $"debord-p3-{eighth}", expectEye: true);
            eights.Add((ok && scene.Selected == p3 && lying.Posture == Posture.Prone && LyingSurvey.DataMatches(lying)
                && lying.Orientation == (Direction)eighth, untested, text));
            Move(root, away);
            PressKey(root, Key.X, Key.X);
            await settle($"debord-p3-pivot-{eighth + 1}");
        }

        check(eights.Count == 8 && eights.All(probe => probe.Ok && !probe.Untested),
            $"débord de l'emprise couchée (touche 0, P3 couché sélectionné, huit orientations de N à NW) : emprise et cadre de sélection d'après le moteur, pieds hors de la case et tête dedans, cadre sur les deux cases ; jambes au-dessus de la case arrière : P3 en mode unités (deux cases mises en évidence), la case arrière seule en mode terrain ; partie vide de la case arrière : la case ; tête et sommet du champ de vision sur l'œil du moteur, au centre de la case, à {LyingSurvey.EyeHeightMm:0} mm : {string.Join(" || ", eights.Select(probe => probe.Text))}");

        // Relevé de toutes les unités couchées peintes, à chaque image (LyingSurvey), réaffirmé après cette partie.
        int[] keys = [BattleScenarios.Main, BattleScenarios.Observation];
        bool lyingOk = keys.All(key => survey.SeenAt(key).Count > 0 && survey.FaultsAt(key).Count == 0 && survey.HeadFaultsAt(key).Count == 0);
        check(lyingOk,
            $"forme, emprise, hauteur, figure et tête des unités couchées peintes, à chaque image jusqu'à la fin de cette partie : {string.Join(", ", keys.Select(key => $"touche {key} : {survey.SeenAt(key).Values.Sum()} relevés, {survey.FaultsAt(key).Count + survey.HeadFaultsAt(key).Count} écarts"))}"
            + (lyingOk ? string.Empty : $" ({string.Join(" ; ", keys.SelectMany(survey.FaultsAt).Concat(keys.SelectMany(survey.HeadFaultsAt)).Take(3))})"));

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("debord-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles du débord de l'emprise couchée : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du débord de l'emprise couchée, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Un événement par ligne, au bandeau d'événements et au journal (mandat du LOT-1T, dernières observations, §3), après
    /// tous les contrôles antérieurs, inchangés et dans le même ordre. Sont comparés aux lignes du moteur
    /// (<see cref="WalkResult.Lines"/>, <see cref="UnitActionResult.Lines"/>, <see cref="WalkStepReport.Events"/>), écrites
    /// par lui et lues telles quelles : la marche de P1 vers (11,1) (touche 0) ; une relecture dont un pas a deux événements
    /// (touche 0, P1 vers (14,3) depuis (8,1) : pas 3 ; aucun ordre de la touche 9 relevé n’en a) ; une action (touche 0, P3 tourne vers l'est). Pour
    /// chacune : à chaque pas rejoué, le message de MEC-0003 du pas puis chaque événement du pas sur sa ligne ; après
    /// l'ordre, le bandeau (cause, ressources, un événement par ligne) ; le journal de débogage et l'historique du bandeau
    /// (l'entrée la plus récente en premier, ses lignes dans l'ordre du moteur) ; les lignes jointes par une espace sont
    /// le message du moteur, au caractère près.
    /// </summary>
    private static async Task LinesAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        PressKey(root, Key.Key5, Key.Key5);
        await settle("lignes-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"une ligne par événement, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);

        // Ordre de marche, relecture pas à pas arrêtée ; rend l'attendu du moteur, les fautes de ligne par pas et les lignes
        // montrées à chaque pas.
        async Task<(WalkResult Expected, List<string> Faults, int Frames)> Play(UnitId walker, GridPosition cell, string capture)
        {
            WalkResult expected = BattleRules.OrderWalk(scene.State, walker, cell);
            scene.ReplayClockRunning = false;
            Click(root, Aim(scene, cell));
            await settle($"{capture}-pas-1");
            var faults = new List<string>();
            int frames = 0;
            while (scene.Replaying && frames < expected.Steps.Count)
            {
                WalkStepReport step = expected.Steps[frames];
                List<string> lines = [step.Outcome.Message, .. step.Events];
                if (expected.Interruption is { } stop && stop.StepIndex == frames)
                {
                    lines.Add(stop.Message);
                }

                lines.Add("Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande.");
                string[] shown = ui.EventDetails.Text.Split('\n');
                if (!shown.SequenceEqual(lines))
                {
                    faults.Add($"pas {frames + 1} : lignes {string.Join(" | ", shown)} au lieu de {string.Join(" | ", lines)}");
                }

                frames++;
                scene.AdvanceReplay();
                await settle(scene.Replaying ? $"{capture}-pas-{frames + 1}" : capture);
            }

            scene.ReplayClockRunning = true;
            return (expected, faults, frames);
        }

        // Après l'ordre : bandeau (cause, ressources, un événement par ligne), journal de débogage, historique du bandeau.
        async Task<(bool Ok, string Text)> Aftermath(WalkResult expected, string capture)
        {
            string[] details = ui.EventDetails.Text.Split('\n');
            string[] events = [.. expected.Steps.SelectMany(step => step.Events)];
            int head = expected.Interruption is not null ? 2 : (expected.Steps.Any(step => !step.Outcome.Accepted) ? 1 : 0);
            bool bandeau = details.Length == head + events.Length && details.Skip(head).SequenceEqual(events)
                && (head < 1 || details[head - 1].StartsWith($"Ressources restantes de {expected.Unit} :", StringComparison.Ordinal))
                && (expected.Interruption is not { } cause || details[0] == cause.Message)
                && events.All(line => System.Text.RegularExpressions.Regex.Matches(line, @"Pas \d+ :").Count == 1);
            string[] debug = scene.JournalText.Split('\n');
            string[] lines = [.. expected.Lines];
            bool journal = lines.Length >= 2 && debug.Length >= lines.Length && debug[^lines.Length..].SequenceEqual(lines)
                && string.Join(" ", lines) == expected.Message && scene.Journal[^1] == expected.Message && scene.JournalEntries[^1].SequenceEqual(lines)
                && scene.Journal.Select((message, index) => message == string.Join(" ", scene.JournalEntries[index])).All(same => same)
                && scene.Journal.Count == scene.JournalEntries.Count;
            Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
            await settle($"{capture}-journal");
            string[] history = ui.HistoryText.Text.Split('\n');
            string[] flat = [.. scene.JournalEntries.Reverse().SelectMany(entry => entry)];
            bool historique = ui.HistoryShown && history.SequenceEqual(flat) && history.Length >= lines.Length && history[..lines.Length].SequenceEqual(lines);
            Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
            await settle($"{capture}-journal-ferme");
            return (bandeau && journal && historique,
                $"bandeau {details.Length} lignes ({bandeau}) ; journal de débogage, {lines.Length} dernières lignes = lignes du moteur, jointes = message ({journal}) ; historique du bandeau, {history.Length} lignes, la plus récente entrée en premier ({historique})");
        }

        // 1. Touche 0 : marche de P1 vers (11,1), interrompue au pas 7 ; N1 et C1 repérées ensemble au pas 1.
        PressKey(root, (Key)'à', Key.Key0);
        await settle("lignes-touche-0");
        PressKey(root, Key.R, Key.R);
        await settle("lignes-touche-0-r");
        var p1 = new UnitId("P1");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == p1).Position));
        await settle("lignes-p1");
        (WalkResult skirt, List<string> skirtFaults, int skirtFrames) = await Play(p1, new GridPosition(11, 1), "lignes-marche-p1");
        (bool skirtOk, string skirtText) = await Aftermath(skirt, "lignes-marche-p1");
        string[] skirtEvents = [.. skirt.Steps.SelectMany(step => step.Events)];
        check(skirt.Accepted && skirt.Interruption is { StepIndex: 6 } && skirtFrames == 7 && skirtFaults.Count == 0 && skirtOk
            && skirtEvents.SequenceEqual(["Pas 1 : C1, N1 repérées (vue).", "Pas 7 : H1 repérée (vue)."]),
            $"une ligne par événement, marche de P1 vers (11,1) (touche 0) : {skirtFrames} pas rejoués, chacun avec le message de MEC-0003 du pas puis ses événements, un par ligne, cause d'interruption et invite ensuite ({skirtFaults.Count} écart{(skirtFaults.Count > 0 ? " : " + string.Join(" ; ", skirtFaults.Take(2)) : string.Empty)}) ; événements du moteur : {string.Join(" / ", skirtEvents)} ; {skirtText}");

        // 2. Touche 0, P1 en (8,1) après la marche : vers (14,3), la marche s'interrompt au pas 3, où deux événements
        // se suivent (« Pas 3 : H1, H2, H3, H4 repérées (vue). », « Pas 3 : C1, N1 ne sont plus visibles. ») : chacun sur sa
        // ligne, après le message de MEC-0003 du pas (la touche 9 n'offre aucun pas à deux événements : cherché, non supposé).
        WalkResult probe = BattleRules.OrderWalk(scene.State, p1, new GridPosition(14, 3));
        if (!probe.Accepted || !probe.Steps.Any(step => step.Events.Count >= 2))
        {
            check(false, $"une ligne par événement, touche 0 : P1 vers (14,3) devait être un ordre accepté dont un pas a deux événements (« {probe.Message} »)");
        }
        else
        {
            (WalkResult twoEventsWalk, List<string> twoEventsFaults, int twoEventsFrames) = await Play(p1, new GridPosition(14, 3), "lignes-deux-evenements");
            (bool twoEventsOk, string twoEventsText) = await Aftermath(twoEventsWalk, "lignes-deux-evenements");
            WalkStepReport twoEvents = twoEventsWalk.Steps.First(step => step.Events.Count >= 2);
            check(twoEventsFrames == twoEventsWalk.Steps.Count && twoEventsFaults.Count == 0 && twoEventsOk,
                $"une ligne par événement, relecture d'un ordre dont un pas a deux événements (touche 0) : P1 vers (14,3), {twoEventsFrames} pas rejoués ; le pas {twoEvents.Index + 1} a deux événements (« {string.Join(" | ", twoEvents.Events)} »), chacun sur sa ligne après le message de MEC-0003 du pas ({twoEventsFaults.Count} écart{(twoEventsFaults.Count > 0 ? " : " + string.Join(" ; ", twoEventsFaults.Take(2)) : string.Empty)}) ; {twoEventsText}");
        }

        // 3. Touche 0 : action, P3 tourne vers l'est (touche X deux fois) : H3 repérée, un événement, sur sa ligne.
        PressKey(root, Key.R, Key.R);
        await settle("lignes-action-r");
        var p3 = new UnitId("P3");
        Click(root, Aim(scene, scene.View.Units.Single(unit => unit.Id == p3).Position));
        await settle("lignes-p3");
        Move(root, away);
        PressKey(root, Key.X, Key.X);
        await settle("lignes-p3-nord-est");
        UnitActionResult east = BattleRules.Rotate(scene.State, p3, Direction.E);
        PressKey(root, Key.X, Key.X);
        await settle("lignes-p3-est");
        string[] actionLines = [.. east.Lines];
        bool actionOk = east.Accepted && actionLines.Length == 2 && scene.LastAction is { } done && done.Lines.SequenceEqual(actionLines)
            && ui.EventDetails.Text.Split('\n').SequenceEqual(east.Events) && ui.EventHeadline.Text == "H3 repérée par la vue de P3."
            && scene.JournalText.Split('\n')[^2..].SequenceEqual(actionLines) && scene.JournalEntries[^1].SequenceEqual(actionLines)
            && scene.Journal[^1] == east.Message && string.Join(" ", actionLines) == east.Message && scene.LastResult == east.Message;
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("lignes-p3-journal");
        string[] actionHistory = ui.HistoryText.Text.Split('\n');
        bool actionHistoryOk = ui.HistoryShown && actionHistory[..2].SequenceEqual(actionLines)
            && actionHistory.SequenceEqual(scene.JournalEntries.Reverse().SelectMany(entry => entry));
        Click(root, ui.HistoryButton.GetGlobalRect().GetCenter());
        await settle("lignes-p3-journal-ferme");
        check(actionOk && actionHistoryOk,
            $"une ligne par événement, action de P3 (touche 0, X deux fois) : compte rendu « {actionLines.FirstOrDefault()} » puis l'événement « {actionLines.ElementAtOrDefault(1)} » chacun sur sa ligne, au bandeau (« {ui.EventDetails.Text.Replace('\n', '|')} »), au journal de débogage et à l'historique (l'entrée en premier) ; lignes jointes = message du moteur ({actionOk}, historique {actionHistoryOk})");

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("lignes-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles d'un événement par ligne : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
    }

    /// <summary>
    /// Ancrage du couché (décision du propriétaire du 12 décembre 2026 ; étude de l'ancrage, §2.1, §2.7 et §2.8), après tous
    /// les contrôles antérieurs, inchangés et dans le même ordre. Pour chaque touche, 0 et 5 à 9 : le scénario est créé par le
    /// moteur sans erreur ; chaque unité couchée des données, consciente ou non, corps compris, porte le décalage de
    /// −750 mm, et, dans la vue de son camp, ses cases (<see cref="BattleRules.UnitCells"/>) sont sa case puis la case
    /// voisine opposée à sa face, toutes deux sur la carte ; la touche est ensuite chargée par la scène, sans erreur, et
    /// chaque unité couchée que le Joueur connaît au chargement est peinte autour du centre du volume du moteur, égal à
    /// l'attendu écrit en clair (750 mm derrière le centre de la case, le long de la face). Les attendus (−750 mm, case
    /// arrière) sont écrits en clair ; rien n'est recalculé ici.
    /// </summary>
    private static async Task AnchorAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("ancrage-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"ancrage du couché, touche 5 : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        foreach ((int key, Key label, Key physical) in new[]
        {
            (BattleScenarios.Main, Key.Key5, Key.Key5), (BattleScenarios.PlayerUnitsUnfit, Key.Key6, Key.Key6),
            (BattleScenarios.AllUnitsUnfit, Key.Key7, Key.Key7), (BattleScenarios.Walk, Key.Key8, Key.Key8),
            (BattleScenarios.Hidden, Key.Key9, Key.Key9), (BattleScenarios.Observation, (Key)'à', Key.Key0),
        })
        {
            // Données et création, par le moteur.
            BattleScenario scenario = BattleScenarios.For(key);
            BattleCreation creation = BattleRules.Create(scenario);
            BattleUnitSetup[] proneData = [.. scenario.Units.Where(unit => unit.Posture == Posture.Prone)];
            bool dataOffsets = proneData.All(unit => unit.Body.ForwardOffsetMm == -(int)LyingSurvey.BackMm);
            var created = new List<string>();
            bool createdOk = true;
            foreach (SideView own in creation.State is BattleState state ? Enum.GetValues<Side>().Select(state.ViewOf) : [])
            {
                foreach (KnownUnit unit in own.Units.Where(unit => unit.Side == own.Observer && unit.Posture == Posture.Prone))
                {
                    GridPosition rear = unit.Position.Step(Opposite(unit.Orientation));
                    GridPosition[] cells = [.. BattleRules.UnitCells(unit)];
                    bool ok = unit.ForwardOffsetMm == -(int)LyingSurvey.BackMm && cells.SequenceEqual([unit.Position, rear]) && cells.All(own.Map.Contains);
                    createdOk &= ok;
                    created.Add($"{unit.Id} ({BattleRules.Label(unit.Condition)}) en {unit.Position} face {unit.Orientation}, décalage {unit.ForwardOffsetMm}, cases {CellsText(cells)}{(ok ? string.Empty : " (ÉCART)")}");
                }
            }

            // Chargement par la scène, puis unités couchées peintes au chargement, autour du centre du volume du moteur.
            Move(root, away);
            PressKey(root, label, physical);
            await settle($"ancrage-touche-{key}");
            bool loaded = tree.CurrentScene == scene && scene.Scenario == key;
            var painted = new List<string>();
            bool paintedOk = true;
            KnownUnit[] known = [.. scene.View.Units.Where(unit => unit.Posture == Posture.Prone)];
            foreach (KnownUnit unit in known)
            {
                Vector2 cellCenter = scene.Projection.CellCenterMm(unit.Position);
                Vector2 expected = LyingSurvey.AnchoredCenter(cellCenter, unit.Orientation);
                Vector2 engine = BodyCenterOf(scene, unit);
                Vector2[]? foot = scene.DrawnFootprintOf(unit.Id);
                bool ok = scene.DrawnUnits.Any(drawn => drawn.Id == unit.Id) && engine.DistanceTo(expected) < 0.5f
                    && LyingSurvey.SameCorners(foot, LyingSurvey.Corners(engine, unit.Orientation, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f));
                paintedOk &= ok;
                painted.Add($"{unit.Id} face {unit.Orientation}, centre du volume du moteur {LyingSurvey.Offsets([engine], cellCenter)} du centre de la case (attendu {LyingSurvey.Offsets([expected], cellCenter)}), emprise peinte relative à ce centre {LyingSurvey.Offsets(foot, engine)}{(ok ? string.Empty : " (ÉCART)")}");
            }

            check(creation.Succeeded && creation.Errors.Count == 0 && proneData.Length > 0 && dataOffsets && created.Count == proneData.Length && createdOk
                && loaded && paintedOk,
                $"ancrage du couché, touche {key} ({BattleScenarios.Title(key)}) : créée par le moteur sans erreur ({creation.Succeeded}{string.Concat(creation.Errors.Select(error => " ; " + error.Message))}) ; unités couchées des données : {proneData.Length}, décalage {string.Join(", ", proneData.Select(unit => $"{unit.Id} {unit.Body.ForwardOffsetMm}"))} (attendu {-LyingSurvey.BackMm:0} mm) ; dans la vue de leur camp : {(created.Count == 0 ? "aucune" : string.Join(" ; ", created))} (attendues : sa case, puis la case voisine opposée à sa face, sur la carte) ; chargée par la scène ({loaded}) ; unités couchées connues du Joueur au chargement : {(painted.Count == 0 ? "aucune" : string.Join(" ; ", painted))}");
        }

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("ancrage-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles de l'ancrage du couché : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles de l'ancrage du couché, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Se coucher face à un obstacle, l'arrière libre (demande du propriétaire ; consolidation de l'ancrage du
    /// couché, décision du 12 décembre 2026), après tous les contrôles antérieurs, inchangés et dans le même ordre.
    /// Touche 0, depuis l'état de départ (R) : P4, à genou en (1,7), face à l'est, derrière la caisse pleine de
    /// 1 300 mm en (2,7), est sélectionné et se couche (touche C) ; le résultat est comparé à celui du moteur sur
    /// l'état d'avant, la phrase au texte écrit en clair, le coût affiché au coût débité. Corps peint : tête en (1,7),
    /// corps étendu vers l'ouest sur (0,7), centre du volume égal à celui du moteur
    /// (<see cref="BattleRules.BodyCenter"/>) et à l'attendu écrit en clair ; emprise peinte hors de la caisse, son
    /// bord avant à 600 mm de la face ouest de la caisse ; tête peinte au centre de (1,7) ; cadre de sélection et
    /// survol sur (1,7) et (0,7). Puis P4 se met debout (touche D) et voit H3 par-dessus la caisse ; sa phrase est
    /// relevée et comparée. La tête peinte est restée au même point du sol à genou, couché et debout (orientation du
    /// propriétaire : « conservation de la position horizontale des yeux lors des changements de posture »).
    /// Depuis R, P4 se couche de nouveau et pivote deux fois (X : SE, puis S), corps peint autour du centre du volume
    /// du moteur, tête au centre de (1,7) ; au débogage, la vue Hostile montre P4, source « vue » (H3 le voit, d'après
    /// les tests du moteur), sans que le Joueur voie H3 ; un troisième pivot, vers SW, est refusé par le moteur, sans
    /// débit ni mouvement (relecture indépendante).
    /// Touche R. Puis P3 passe de debout à couché, à genou, puis debout, et sa tête reste au même point du sol :
    /// aucun contrôle antérieur ne suit ces transitions (P3 n'y repasse jamais debout, et sa tête à genou n'y est pas
    /// relevée). Les attendus sont écrits en clair, dans le repère du moteur ; rien n'est recalculé ici.
    /// </summary>
    private static async Task LyingAtCrateAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        PressKey(root, Key.Key5, Key.Key5);
        await settle("caisse-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, "couché face à la caisse, touche 5 : scène de bataille attendue "
                + $"({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        BattleInterface ui = scene.Interface;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        PressKey(root, (Key)'à', Key.Key0);
        await settle("caisse-touche-0");
        PressKey(root, Key.R, Key.R);
        await settle("caisse-touche-r");
        string restarted = scene.LastResult;
        TacticalMap map = scene.View.Map;
        int width = map.CellWidthMm;
        var p3 = new UnitId("P3");
        var p4 = new UnitId("P4");
        var h3 = new UnitId("H3");

        // Attendus écrits en clair, dans le repère du moteur : centre de la case (c, l) en (c·W, l·W), W = 1 500 mm
        // (le plateau y ajoute une demi-case). Caisse pleine de 1 300 mm en (2,7), face ouest à x = 2 250 mm. P4, tête
        // au centre de (1,7), en (1 500, 10 500) ; couché face à l'est, centre du volume 750 mm derrière, en
        // (750, 10 500) ; emprise de x = −150 à 1 650 mm, 900 mm dans (0,7), qui va de −750 à 750, et 900 mm dans
        // (1,7) : bord avant à 600 mm de la caisse. H3 en (12,7), sur la même ligne, au-delà de la caisse. P3, tête au
        // centre de (2,5), en (3 000, 7 500).
        var cell = new GridPosition(1, 7);
        var rear = new GridPosition(0, 7);
        var crate = new GridPosition(2, 7);
        var home = new GridPosition(2, 5);
        const int CrateHeightMm = 1300;
        const float CrateWestMm = 2250f;
        const float GapMm = 600f;
        const float RearEdgeMm = -150f;
        var p4Head = new Vector2(1500f, 10500f);
        var p4Body = new Vector2(750f, 10500f);
        var p3Head = new Vector2(3000f, 7500f);

        KnownUnit UnitOf(UnitId id) => scene.View.Units.Single(unit => unit.Id == id);

        // Point du plateau ramené au repère du moteur, et son écriture au millimètre.
        Vector2 Engine(Vector2 board) => board - new Vector2(width / 2f, width / 2f);
        static string Mm(Vector2 point) => $"({point.X:0}, {point.Y:0})";

        // Coût affiché sous le bouton d'une posture avant l'action (lu dans le profil de la vue), à comparer au coût
        // débité.
        string ShownCost(Posture posture) => ui.ActionsText.Split(" ; ") is { Length: 5 } slots
            ? slots[Array.IndexOf(Enum.GetValues<Posture>(), posture)]
            : "?";
        static string Debited(UnitActionResult result) => result.Cost is { } cost ? CostText(cost) : "aucun";

        // Action par l'interface, comparée au résultat du moteur sur l'état d'avant (comme Act dans LyingAsync),
        // posture allumée dans la rangée d'actions comprise.
        async Task<(UnitActionResult Expected, bool Same)> Act(
            Func<BattleState, UnitActionResult> engine, Action input, string capture)
        {
            BattleState before = scene.State;
            UnitActionResult expected = engine(before);
            int lines = scene.Journal.Count;
            input();
            await settle(capture);
            bool same = scene.LastAction is { } done && done.Unit == expected.Unit && done.Kind == expected.Kind
                && done.Refusal == expected.Refusal && done.ActionRefusal == expected.ActionRefusal
                && done.Cost == expected.Cost
                && scene.View.Units.SequenceEqual(expected.View.Units, KnownUnitComparer.Instance)
                && scene.LastResult == expected.Message && scene.MessageText == expected.Message
                && (expected.Refusal == BattleCommandRefusal.None
                    ? scene.Journal.Count == lines + 1 && scene.Journal[^1] == expected.Message
                    : scene.Journal.Count == lines)
                && scene.Spotted.SequenceEqual(expected.Sighted.Select(unit => unit.Id))
                && ui.ShownPosture == UnitOf(expected.Unit).Posture;
            return (expected, same);
        }

        // Tête peinte et œil du moteur, au sol, ramenés au repère du moteur, comparés au point attendu à 0,5 mm près
        // (la tolérance de LyingSurvey) ; hauteurs et rayon relevés pour le constat.
        (bool Ok, Vector2? Ground, string Text) Head(UnitId id, Vector2 expected, string posture)
        {
            PaintedFigure? figure = scene.DrawnFigureOf(id);
            Vector2? painted = figure is { } drawn ? Engine(new Vector2(drawn.HeadMm.X, drawn.HeadMm.Y)) : null;
            ObservationPoint? eye = BattleRules.ObservationPoint(UnitOf(id), width);
            Vector2? seen = eye is { } point ? new Vector2((float)point.XMm, (float)point.YMm) : null;
            bool ok = painted is Vector2 at && at.DistanceTo(expected) < 0.5f
                && seen is Vector2 sight && sight.DistanceTo(expected) < 0.5f;
            string headText = painted is Vector2 head
                ? $"{Mm(head)} à {figure?.HeadMm.Z:0} mm, rayon {figure?.HeadRadiusMm:0}"
                : "absente";
            string eyeText = seen is Vector2 spot ? $"{Mm(spot)} à {eye?.HeightMm:0} mm" : "non donné";
            return (ok, painted, $"{posture} : tête peinte {headText}, œil du moteur {eyeText}");
        }

        // P4, à genou derrière la caisse, puis sélectionné : sa tête est relevée avant tout changement de posture.
        bool start = scene.Scenario == BattleScenarios.Observation
            && restarted.StartsWith("Observation tactique réinitialisée (touche R).", StringComparison.Ordinal)
            && UnitOf(p4).Posture == Posture.Kneeling && IsAt(scene, p4, cell, Direction.E, 60, 100)
            && map.IsBlocked(crate) && map.BlockHeightMm(crate) == CrateHeightMm
            && map.Contains(rear) && !map.IsBlocked(rear) && scene.View.Units.All(unit => unit.Position != rear);
        Click(root, Aim(scene, cell));
        Move(root, away);
        await settle("caisse-p4-a-genou");
        bool picked = scene.Selected == p4;
        (bool Ok, Vector2? Ground, string Text) kneelHead = Head(p4, p4Head, "à genou");

        // Touche C : couché, comparé au moteur ; phrase et coût écrits en clair (profil « fantassin » : à genou ↔
        // couché, 4 TU).
        const string ProneText = "P4 passe en posture couchée ; coût : 4 TU, 0 d'énergie.";
        string proneShown = ShownCost(Posture.Prone);
        (UnitActionResult prone, bool proneSame) = await Act(
            state => BattleRules.ChangePosture(state, p4, Posture.Prone),
            () => PressKey(root, Key.C, Key.C),
            "caisse-p4-couche");
        check(start && picked && proneSame && prone.Accepted && prone.Cost == new StepCost(4, 0)
            && proneShown == Debited(prone) && prone.Message == ProneText
            && UnitOf(p4).Posture == Posture.Prone && IsAt(scene, p4, cell, Direction.E, 56, 100),
            $"couché face à un obstacle, l'arrière libre (touche 0, R : « {restarted} ») : P4 à genou en (1,7), "
            + $"face E, 60 TU, derrière la caisse pleine de {map.BlockHeightMm(crate)} mm en (2,7), et (0,7), à "
            + $"l'arrière, sur la carte et libre ({start}) ; P4 sélectionné ({picked}) ; "
            + $"touche C : « {prone.Message} », "
            + $"même résultat que le moteur sur l'état d'avant ({proneSame}), coût affiché avant l'action "
            + $"« {proneShown} », débité « {Debited(prone)} », {UnitOf(p4).Resources?.Tu} TU ; attendus en clair : "
            + $"« {ProneText} », 4 TU (à genou ↔ couché), 56 TU restantes");

        // Corps peint, relevé au même dessin, pointeur hors du plateau : centre du volume, emprise, cases et tête.
        KnownUnit lying = UnitOf(p4);
        GroundPoint pose = BattleRules.BodyCenter(lying, width);
        var center = new Vector2((float)pose.XMm, (float)pose.YMm);
        Vector2[] foot = scene.DrawnFootprintOf(p4) is { Length: 4 } drawnFoot ? [.. drawnFoot.Select(Engine)] : [];
        Vector2 footCenter = foot.Length == 4
            ? (foot[0] + foot[1] + foot[2] + foot[3]) / 4f
            : new Vector2(float.NaN, float.NaN);
        float front = foot.Length == 4 ? foot.Max(corner => corner.X) : float.NaN;
        float back = foot.Length == 4 ? foot.Min(corner => corner.X) : float.NaN;
        GridPosition[] cells = [.. BattleRules.UnitCells(lying)];
        (bool Ok, Vector2? Ground, string Text) proneHead = Head(p4, p4Head, "couché");
        bool body = foot.Length == 4 && center.DistanceTo(p4Body) < 0.5f && footCenter.DistanceTo(center) < 0.5f
            && LyingSurvey.SameCorners(foot,
                LyingSurvey.Corners(center, Direction.E, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f))
            && LyingSurvey.Near(back, RearEdgeMm) && LyingSurvey.Near(CrateWestMm - front, GapMm)
            && foot.All(corner => corner.X < CrateWestMm) && cells.SequenceEqual([cell, rear]) && proneHead.Ok;
        check(body,
            "corps peint de P4 couché face à la caisse (repère du moteur, pointeur hors du plateau) : centre du "
            + $"volume du moteur (BodyCenter) {Mm(center)}, attendu {Mm(p4Body)}, 750 mm derrière le centre de "
            + $"(1,7) ; emprise peinte de centre {Mm(footCenter)}, sommets relatifs à ce centre "
            + $"{LyingSurvey.Offsets(foot, center)} (attendus ± {LyingSurvey.LengthMm / 2f:0} mm le long de la face, "
            + $"± {LyingSurvey.WidthMm / 2f:0} mm en travers) ; de x = {back:0} à {front:0} mm : bord arrière dans "
            + $"(0,7) (attendu {RearEdgeMm:0}), bord avant à {CrateWestMm - front:0} mm de la face ouest de la caisse, "
            + $"x = {CrateWestMm:0} mm (attendus {GapMm:0} mm, aucun sommet sur la caisse) ; cases du couché "
            + $"{CellsText(cells)} (attendues (1,7), puis (0,7)) ; {proneHead.Text}, attendue au centre de (1,7), "
            + $"{Mm(p4Head)}");

        // Cadre de sélection, au même dessin : boîte autour du corps (marge de 90 mm) et une boîte sur chacune des
        // deux cases ; curseur sur aucune. Puis survol d'un point de la silhouette de P4 : ses deux cases mises en
        // évidence.
        Vector2[] box = scene.SelectionFootprint is { Length: 4 } drawnBox ? [.. drawnBox.Select(Engine)] : [];
        GridPosition[] selectionCells = [.. scene.SelectionCells];
        bool idle = scene.CursorCells.Count == 0;
        bool boxed = scene.SelectionBoxed == p4 && SameCells(selectionCells, [cell, rear]) && idle
            && LyingSurvey.SameCorners(box, LyingSurvey.Corners(center, Direction.E,
                (LyingSurvey.LengthMm / 2f) + SelectionMarginMm, (LyingSurvey.WidthMm / 2f) + SelectionMarginMm));
        Vector2? over = PointOnVolume(scene, lying, LyingSurvey.HeightMm, point => scene.PickedUnitAt(point)?.Id == p4);
        Move(root, away);
        if (over is Vector2 pointer)
        {
            Move(root, pointer);
        }

        await settle("caisse-p4-couche-survol");
        GridPosition[] hoverCells = [.. scene.CursorCells];
        bool lit = CursorPaintedOn(scene, [cell, rear]);
        string hoverLabel = scene.HoverDetailText.Split('\n')[0];
        string ground = over is Vector2 aim ? scene.Projection.CellAt(aim).ToString() : "aucun point trouvé";
        bool hovered = over is not null && scene.Hovered == cell && hoverCells.SequenceEqual([cell, rear]) && lit
            && hoverLabel == "P4 — Joueur";
        check(boxed && hovered,
            "cadre de sélection de P4 couché, pointeur hors du plateau : boîte autour du corps, sommets relatifs au "
            + $"centre du volume {LyingSurvey.Offsets(box, center)} (attendus "
            + $"± {(LyingSurvey.LengthMm / 2f) + SelectionMarginMm:0} mm le long de la face, "
            + $"± {(LyingSurvey.WidthMm / 2f) + SelectionMarginMm:0} mm en travers, "
            + $"marge de {SelectionMarginMm:0} mm), "
            + $"boîtes de case sur {CellsText(selectionCells)} (attendues (1,7) et (0,7)), curseur sur aucune case "
            + $"({idle}) ; survol d'un point de sa silhouette, au-dessus du sol de {ground} : case désignée "
            + $"{scene.Hovered?.ToString() ?? "aucune"}, étiquette « {hoverLabel} », cases mises en évidence "
            + $"{CellsText(hoverCells)} (attendues (1,7), puis (0,7)), voile, encre et contour sur chacune ({lit})");

        // Touche D : debout ; P4 voit H3 par-dessus la caisse (yeux à 1 650 mm, caisse de 1 300 mm). La phrase du
        // moteur est relevée et comparée au texte écrit en clair (profil « fantassin » : couché ↔ debout, 8 TU).
        const string StandText = "P4 passe en posture debout ; coût : 8 TU, 0 d'énergie. H3 repérée (vue).";
        Move(root, away);
        string standShown = ShownCost(Posture.Standing);
        (UnitActionResult stand, bool standSame) = await Act(
            state => BattleRules.ChangePosture(state, p4, Posture.Standing),
            () => PressKey(root, Key.D, Key.D),
            "caisse-p4-debout");
        string standHeadline = ui.EventHeadline.Text;
        (bool Ok, Vector2? Ground, string Text) standHead = Head(p4, p4Head, "debout");
        bool seesH3 = Ids(stand.Sighted) == "H3" && Known(scene.View.Units) == "H3[Sight]"
            && scene.SpottedDrawn.Contains(h3) && standHeadline == "H3 repérée par la vue de P4."
            && scene.DrawnUnits.Any(unit => unit.Id == h3 && unit.Position == new GridPosition(12, 7));
        check(standSame && stand.Accepted && stand.Cost == new StepCost(8, 0) && standShown == Debited(stand)
            && stand.Message == StandText && seesH3
            && UnitOf(p4).Posture == Posture.Standing && IsAt(scene, p4, cell, Direction.E, 48, 100),
            $"P4 couché face à la caisse, touche D : « {stand.Message} », même résultat que le moteur sur l'état "
            + $"d'avant ({standSame}), coût affiché avant l'action « {standShown} », débité « {Debited(stand)} », "
            + $"{UnitOf(p4).Resources?.Tu} TU ; H3 vue par-dessus la caisse, en (12,7), dessinée et marquée « ! », "
            + $"bandeau « {standHeadline} » ({seesH3}) ; attendus en clair : « {StandText} », 8 TU (couché ↔ debout), "
            + "48 TU restantes, P4 toujours en (1,7), face E");

        // Conservation de la position horizontale des yeux lors des changements de posture (orientation du
        // propriétaire) : tête peinte et œil du moteur au même point du sol, à genou, couché et debout.
        (bool Ok, Vector2? Ground, string Text)[] p4Heads = [kneelHead, proneHead, standHead];
        bool p4Kept = p4Heads.All(head => head.Ok && head.Ground is Vector2 at && kneelHead.Ground is Vector2 first
            && at.DistanceTo(first) < 0.5f);
        check(p4Kept,
            "conservation de la position horizontale des yeux lors des changements de posture (orientation du "
            + $"propriétaire), P4 en (1,7) : {string.Join(" ; ", p4Heads.Select(head => head.Text))} ; attendus : "
            + $"tête peinte et œil du moteur au même point du sol à chaque posture, le centre de (1,7), {Mm(p4Head)}, "
            + "à 0,5 mm près");

        // Rotation de P4 couché face à la caisse, acceptée puis refusée (relecture indépendante : aucun scénario du
        // client n'essayait un refus de rotation d'un couché). Touche R, P4, C ; X deux fois, vers SE puis S (profil
        // « fantassin » : 1 TU par huitième de tour) ; débogage, vue Hostile : P4 y figure, source « vue », sans que le
        // Joueur voie H3 (d'après la relecture, H3 voit ses pieds, sortis de l'abri de la caisse ; l'unité qui voit
        // n'est pas relevée ici) ; X : vers SW, refus du moteur, le volume balayé passant sur la caisse. Phrases
        // écrites en clair, comparées à celles du moteur ; la touche R de la fin de l'étape termine la suite.
        const string SouthEastText = "P4 tourne vers SE, sens horaire ; coût : 1 TU.";
        const string SouthText = "P4 tourne vers S, sens horaire ; coût : 1 TU.";
        const string BlockedText = "Rotation de P4 vers SW refusée : le volume balayé chevaucherait un obstacle.";
        const string HostileLine = "P4 — Joueur, consciente apte, couchée, (1,7), face S ; source : vue";
        Move(root, away);
        PressKey(root, Key.R, Key.R);
        await settle("caisse-rotation-touche-r");
        bool turnReset = scene.LastResult.StartsWith("Observation tactique réinitialisée (touche R).",
                StringComparison.Ordinal)
            && UnitOf(p4).Posture == Posture.Kneeling && IsAt(scene, p4, cell, Direction.E, 60, 100);
        Click(root, Aim(scene, cell));
        Move(root, away);
        await settle("caisse-rotation-p4");
        bool turnPicked = scene.Selected == p4;
        (UnitActionResult turnProne, bool turnProneSame) = await Act(
            state => BattleRules.ChangePosture(state, p4, Posture.Prone),
            () => PressKey(root, Key.C, Key.C),
            "caisse-rotation-p4-couche");

        // Après chaque huitième de tour : centre du volume du moteur égal à l'attendu écrit en clair (750 mm derrière
        // la tête, le long de la face), emprise peinte autour de lui, tête peinte et œil du moteur au centre de (1,7).
        (bool Ok, string Text) Turned(Direction facing)
        {
            GroundPoint anchor = BattleRules.BodyCenter(UnitOf(p4), width);
            var engineCenter = new Vector2((float)anchor.XMm, (float)anchor.YMm);
            Vector2 expectedCenter = LyingSurvey.AnchoredCenter(p4Head, facing);
            Vector2[] painted = scene.DrawnFootprintOf(p4) is { Length: 4 } corners ? [.. corners.Select(Engine)] : [];
            (bool Ok, Vector2? Ground, string Text) eye = Head(p4, p4Head, "tête");
            bool ok = UnitOf(p4).Orientation == facing && engineCenter.DistanceTo(expectedCenter) < 0.5f
                && LyingSurvey.SameCorners(painted,
                    LyingSurvey.Corners(engineCenter, facing, LyingSurvey.LengthMm / 2f, LyingSurvey.WidthMm / 2f))
                && eye.Ok;
            return (ok, $"face {UnitOf(p4).Orientation} : centre du volume du moteur {Mm(engineCenter)} (attendu "
                + $"{Mm(expectedCenter)}), sommets peints relatifs à ce centre "
                + $"{LyingSurvey.Offsets(painted, engineCenter)} (attendus ± {LyingSurvey.LengthMm / 2f:0} le long de "
                + $"la face, ± {LyingSurvey.WidthMm / 2f:0} en travers), {eye.Text}");
        }

        string southEastShown = ui.PivotRightCost.Text;
        (UnitActionResult toSouthEast, bool southEastSame) = await Act(
            state => BattleRules.Rotate(state, p4, Direction.SE),
            () => PressKey(root, Key.X, Key.X),
            "caisse-rotation-p4-SE");
        (bool Ok, string Text) southEastBody = Turned(Direction.SE);
        string southShown = ui.PivotRightCost.Text;
        (UnitActionResult toSouth, bool southSame) = await Act(
            state => BattleRules.Rotate(state, p4, Direction.S),
            () => PressKey(root, Key.X, Key.X),
            "caisse-rotation-p4-S");
        (bool Ok, string Text) southBody = Turned(Direction.S);
        check(turnReset && turnPicked && turnProneSame && turnProne.Accepted && turnProne.Message == ProneText
            && southEastSame && toSouthEast.Accepted && toSouthEast.Cost == new StepCost(1, 0)
            && toSouthEast.Message == SouthEastText && southEastShown == Debited(toSouthEast) && southEastBody.Ok
            && southSame && toSouth.Accepted && toSouth.Cost == new StepCost(1, 0) && toSouth.Message == SouthText
            && southShown == Debited(toSouth) && southBody.Ok && IsAt(scene, p4, cell, Direction.S, 54, 100),
            $"rotation de P4 couché face à la caisse, acceptée : touche R, P4 à genou en (1,7), face E, 60 TU "
            + $"({turnReset}) ; P4 sélectionné ({turnPicked}) ; touche C : « {turnProne.Message} » ({turnProneSame}) ; "
            + $"touche X : « {toSouthEast.Message} », même résultat que le moteur sur l'état d'avant "
            + $"({southEastSame}), coût affiché « {southEastShown} », débité « {Debited(toSouthEast)} » ; "
            + $"{southEastBody.Text} ; touche X : « {toSouth.Message} » ({southSame}), coût affiché « {southShown} », "
            + $"débité « {Debited(toSouth)} » ; {southBody.Text} ; {UnitOf(p4).Resources?.Tu} TU ; attendus en clair : "
            + $"« {SouthEastText} », puis « {SouthText} » (1 TU par huitième de tour), 54 TU restantes, centre du "
            + $"volume 750 mm derrière la tête, le long de la face, tête au centre de (1,7), {Mm(p4Head)}");

        // Débogage, vue Hostile : P4 y figure, source « vue », comme dans la vue que le moteur rend pour ce camp ; le
        // Joueur ne voit pas H3. Retour à la vue du Joueur : ni H3, ni ligne au journal, ni événement, état inchangé.
        BattleState turnedState = scene.State;
        int turnedLines = scene.Journal.Count;
        string turnedHeadline = ui.EventHeadline.Text;
        Move(root, away);
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("caisse-rotation-debogage");
        Click(root, ui.SideButtons[Side.Hostile].GetGlobalRect().GetCenter());
        await settle("caisse-rotation-vue-hostile");
        KnownUnit? seenByHostile = scene.State.ViewOf(Side.Hostile).Units.SingleOrDefault(unit => unit.Id == p4);
        string hostileText = scene.ConsultedViewText;
        string hostileP4 = hostileText.Split('\n')
            .FirstOrDefault(line => line.StartsWith("P4 — ", StringComparison.Ordinal)) ?? "absente";
        bool hostileSees = scene.ConsultedSide == Side.Hostile && seenByHostile is { } sighted
            && sighted.Bases.SequenceEqual([KnowledgeBasis.Sight]) && hostileP4 == HostileLine
            && scene.View.Units.All(unit => unit.Id != h3) && scene.DrawnUnits.All(unit => unit.Id != h3);
        Click(root, ui.SideButtons[Side.Player].GetGlobalRect().GetCenter());
        await settle("caisse-rotation-vue-joueur");
        string playerText = scene.ConsultedViewText;
        bool playerBack = scene.ConsultedSide == Side.Player && playerText == "Vue du Joueur : celle du plateau."
            && ReferenceEquals(scene.State, turnedState) && scene.Journal.Count == turnedLines
            && ui.EventHeadline.Text == turnedHeadline && scene.View.Units.All(unit => unit.Id != h3)
            && scene.DrawnUnits.All(unit => unit.Id != h3);
        Click(root, ui.DebugButton.GetGlobalRect().GetCenter());
        await settle("caisse-rotation-debogage-ferme");

        // X : vers SW, refusé par le moteur ; aucun débit, emprise peinte, centre du volume et tête inchangés.
        Vector2[] keptFoot = scene.DrawnFootprintOf(p4) is { Length: 4 } beforeRefusal ? [.. beforeRefusal] : [];
        (UnitActionResult blocked, bool blockedSame) = await Act(
            state => BattleRules.Rotate(state, p4, Direction.SW),
            () => PressKey(root, Key.X, Key.X),
            "caisse-rotation-p4-refus-SW");
        (bool Ok, string Text) blockedBody = Turned(Direction.S);
        bool unmoved = keptFoot.Length == 4 && LyingSurvey.SameCorners(scene.DrawnFootprintOf(p4), keptFoot)
            && blockedBody.Ok;
        string hostileSources = seenByHostile is { } known
            ? $"connu, sources {string.Join(",", known.Bases)}"
            : "absent";
        check(hostileSees && playerBack && blockedSame && !blocked.Accepted
            && blocked.ActionRefusal == ActionRefusal.Blocked && blocked.Message == BlockedText
            && IsAt(scene, p4, cell, Direction.S, 54, 100) && unmoved,
            $"P4 couché face au sud : débogage, vue Hostile, ligne de P4 « {hostileP4} » (vue du moteur pour ce camp : "
            + $"P4 {hostileSources}), attendue "
            + $"« {HostileLine} » ; le Joueur ne voit pas H3 ({hostileSees}) ; retour à la vue du Joueur : "
            + $"« {playerText} », ni H3, ni ligne au journal, ni événement, état inchangé ({playerBack}) ; touche X : "
            + $"« {blocked.Message} », même résultat que le moteur sur l'état d'avant ({blockedSame}), refus "
            + $"{blocked.ActionRefusal}, {UnitOf(p4).Resources?.Tu} TU (54 avant) ; corps peint inchangé ({unmoved}) : "
            + $"{blockedBody.Text} ; attendus en clair : « {BlockedText} », aucun débit");

        // Fin de l'étape : touche R, état de départ.
        Move(root, away);
        PressKey(root, Key.R, Key.R);
        await settle("caisse-touche-r-fin");
        string reset = scene.LastResult;
        bool restart = reset.StartsWith("Observation tactique réinitialisée (touche R).", StringComparison.Ordinal)
            && scene.Selected is null && Known(scene.View.Units).Length == 0
            && UnitOf(p4).Posture == Posture.Kneeling && IsAt(scene, p4, cell, Direction.E, 60, 100)
            && UnitOf(p3).Posture == Posture.Standing && IsAt(scene, p3, home, Direction.N, 60, 100);

        // P3, debout en (2,5), face au nord : touches C, G, puis D (profil « fantassin » : 8, 4 et 4 TU) ; tête
        // peinte et œil du moteur relevés à chaque posture.
        Click(root, Aim(scene, home));
        Move(root, away);
        await settle("caisse-p3-debout");
        bool p3Picked = scene.Selected == p3;
        var p3Heads = new List<(bool Ok, Vector2? Ground, string Text)> { Head(p3, p3Head, "debout") };
        var p3Messages = new List<string>();
        bool p3Same = true;
        foreach ((Posture posture, Key key, int tu, string what, string name) in new[]
        {
            (Posture.Prone, Key.C, 8, "couché", "couche"),
            (Posture.Kneeling, Key.G, 4, "à genou", "a-genou"),
            (Posture.Standing, Key.D, 4, "debout", "debout-de-nouveau"),
        })
        {
            Move(root, away);
            (UnitActionResult changed, bool same) = await Act(state => BattleRules.ChangePosture(state, p3, posture),
                () => PressKey(root, key, key), $"caisse-p3-{name}");
            p3Same &= same && changed.Accepted && changed.Cost == new StepCost(tu, 0) && UnitOf(p3).Posture == posture
                && UnitOf(p3).Position == home;
            p3Messages.Add($"{key} : « {changed.Message} »");
            p3Heads.Add(Head(p3, p3Head, what));
        }

        bool p3Kept = p3Heads.All(head => head.Ok && head.Ground is Vector2 at && p3Heads[0].Ground is Vector2 first
            && at.DistanceTo(first) < 0.5f);
        check(restart && p3Picked && p3Same && p3Kept && IsAt(scene, p3, home, Direction.N, 44, 100),
            $"touche R après P4 : « {reset} », état de départ, P4 de nouveau à genou en (1,7), 60 TU, H3 inconnu "
            + $"({restart}) ; P3, debout en (2,5), face N, sélectionné ({p3Picked}) : "
            + $"{string.Join(", ", p3Messages)} ; mêmes résultats que le moteur, 8, 4 et 4 TU attendus en clair "
            + $"({p3Same}), {UnitOf(p3).Resources?.Tu} TU "
            + $"restantes (44 attendues) ; {string.Join(" ; ", p3Heads.Select(head => head.Text))} ; attendus : tête "
            + $"peinte et œil du moteur au même point du sol à chaque posture, le centre de (2,5), {Mm(p3Head)}, à "
            + "0,5 mm près");

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("caisse-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            "touche Échap après les contrôles du couché face à la caisse : retour au prototype "
            + $"({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du couché face à la caisse, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>
    /// Contrôles du scénario de combat (<c>MEC-0008</c>, mandat LOT-1W, §16), chargé par la touche A depuis la scène de bataille,
    /// après tous les contrôles antérieurs, inchangés et dans le même ordre. Aucun contrôle ne dépend des placements précis du
    /// scénario : un tireur et une cible dont l'aperçu est valide sont cherchés dans la vue du Joueur (au besoin après quelques
    /// marches vers les Hostiles des données), et seules des propriétés générales sont vérifiées, chaque attendu venant du
    /// moteur appelé sur l'état d'avant l'ordre (aperçu, tir, rechargement, fin de phase) et jamais recalculé ici.
    /// Hors combat, les touches S, I, V et L n'ont aucun effet. Touche A : scénario chargé, panneau de combat, plateau cadré hors
    /// du panneau. Sélection : points de vie, caractéristiques, arme, chargeur et réserve lus dans la vue du Joueur. Mode tir
    /// (S), modes instantané et visé (I, V), priorité de la silhouette d'un ennemi connu, aperçu égal à celui du moteur. Tir par
    /// un clic : message, journal, journal des tirs, bandeau, marque du plateau, munition et TU égaux à ceux du moteur ; rien
    /// d'une unité adverse inconnue ni de ses points de vie. Rechargement (L), accepté puis éventuellement refusé comme le
    /// moteur. Fin de phase (T) : tirs Hostiles rendus par le moteur, au journal après l'entrée dans la phase Hostile. Enfin,
    /// deux petites batailles de test, choisies pour que le premier tir tue, mènent à la victoire et à la défaite : annonce de
    /// l'issue, corps, et commandes refusées par le moteur. Échap quitte le mode tir, puis revient au prototype.
    /// </summary>
    private static async Task CombatAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        BattleScenario data = BattleScenarios.For(BattleScenarios.Combat);
        BattleCreation creation = BattleRules.Create(data);
        check(creation.Succeeded && creation.Errors.Count == 0 && creation.State is { IsCombat: true },
            $"combat : scénario créé sans erreur par le moteur, bataille de combat ({data.Units.Count} unités{string.Concat(creation.Errors.Select(error => " ; " + error.Message))})");

        // Hors d'une bataille de combat, S, I, V et L n'ont aucun effet ; le panneau de combat est masqué.
        PressKey(root, Key.Parenleft, Key.Key5);
        await settle("combat-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"combat : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        scene.ReplayClockRunning = false;
        BattleState mainState = scene.State;
        string mainResult = scene.LastResult;
        foreach (Key key in new[] { Key.S, Key.I, Key.V, Key.L })
        {
            PressKey(root, key, key);
        }

        await settle("combat-hors-combat");
        check(!mainState.IsCombat && ReferenceEquals(scene.State, mainState) && !scene.Firing && scene.LastResult == mainResult
            && !scene.Interface.CombatPanel.Visible && scene.CombatPanelText.Length == 0 && scene.CombatLog.Count == 0,
            $"bataille principale : S, I, V et L sans effet (état, message, mode tir), panneau de combat masqué ({scene.LastResult})");

        // Touche A : scénario de combat.
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);
        Move(root, away);
        PressKey(root, Key.A, Key.A);
        await settle("combat-touche-a");
        BattleProgress expectedBegin = BattleRules.Begin(BattleRules.Create(data).State!);
        BattleState state = scene.State;
        Rect2 panel = scene.Interface.CombatPanel.GetGlobalRect();
        Check(scene.Scenario == BattleScenarios.Combat && state.IsCombat && state.Turn == 1 && state.ActiveSide == Side.Player
            && state.Status == BattleStatus.AwaitingPlayer && state.Outcome is null
            && scene.HudText.Contains("(touche A)", StringComparison.Ordinal) && scene.Journal.SequenceEqual(Messages(expectedBegin)),
            $"touche A : scénario de combat chargé (tour 1, phase Joueur, en attente du Joueur, journal de l'entrée en phase, {scene.Journal.Count} lignes)");
        Check(scene.Interface.CombatPanel.Visible && panel.Size.X >= BattleInterface.CombatPanelWidth - 1f
            && scene.BoardArea.End.X <= panel.Position.X && scene.BoardArea.Position.X >= 0f && scene.OutcomeText.Length == 0
            && panel.Position.Y >= scene.Interface.TurnPanel.GetGlobalRect().End.Y && panel.End.Y <= scene.GetViewportRect().Size.Y - BattleInterface.BottomReserve + 1f,
            $"touche A : panneau de combat visible à droite ({panel.Position.X:0} à {panel.End.X:0}), plateau cadré à gauche de lui (bord droit {scene.BoardArea.End.X:0}), aucune issue annoncée");
        KnownUnit[] soldiers = [.. scene.View.Units.Where(unit => unit.Side == Side.Player && unit.Combat is not null)];
        Check(soldiers.Length >= 2 && soldiers.All(unit => scene.CombatPanelText.Contains($"{unit.Id} : PV {unit.Combat!.HitPoints} / {unit.Profile!.Combat!.MaxHitPoints}", StringComparison.Ordinal)),
            $"touche A : l'escouade du panneau donne les points de vie de chacun des {soldiers.Length} soldats de la vue du Joueur ({string.Join(", ", soldiers.Select(unit => $"{unit.Id} {unit.Combat!.HitPoints}"))})");
        CheckNoLeak(scene, data, check, "au chargement");

        // Tireur, cible et mode dont l'aperçu est valide ; au besoin, quelques marches vers les Hostiles des données.
        (UnitId Shooter, UnitId Target, FireMode Mode)? found = FindShot(scene);
        string how = "au chargement";
        if (found is null)
        {
            found = await ExploreAsync();
            how = "après quelques marches vers les Hostiles";
        }

        if (found is { } shot)
        {
            GD.Print($"SMOKE INFO : combat, tir trouvé {how} : {shot.Shooter} sur {shot.Target}, {BattleRules.Label(shot.Mode)}");
            await PlayAsync(shot);
        }
        else
        {
            check(false, "combat : aucun tireur ni cible dont l'aperçu soit valide, même après quelques marches (contrôle du tir impossible)");
        }

        // Issue d'une bataille : victoire et défaite, sur de petites données de test (sans toucher au scénario de combat).
        await EndedAsync(true);
        await EndedAsync(false);

        Move(root, away);
        PressKey(root, Key.Escape, Key.Escape);
        await settle("combat-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"touche Échap après les contrôles du combat : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du combat, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
        return;

        void Check(bool condition, string description) => check(condition, description);

        // Sélection, mode tir, aperçu, tir, rechargement et fin de phase, pour un tireur, une cible et un mode dont l'aperçu est valide.
        async Task PlayAsync((UnitId Shooter, UnitId Target, FireMode Mode) shot)
        {
            BattleState beforeSelect = scene.State;
            KnownUnit shooterUnit = scene.View.Units.First(unit => unit.Id == shot.Shooter);
            Click(root, Aim(scene, shooterUnit.Position));
            await settle("combat-selection");
            shooterUnit = scene.View.Units.First(unit => unit.Id == shot.Shooter);
            Combatant combat = shooterUnit.Combat!;
            CombatProfile profile = shooterUnit.Profile!.Combat!;
            string text = scene.CombatPanelText;
            Check(scene.Selected == shot.Shooter && ReferenceEquals(scene.State, beforeSelect) && scene.Interface.SoldierShown
                && text.Contains($"Combat — {shot.Shooter}", StringComparison.Ordinal)
                && scene.Interface.HitPointsText.Text == $"{combat.HitPoints} / {profile.MaxHitPoints}"
                && text.Contains($"Dextérité {combat.Dexterity}   Perception {combat.Perception}", StringComparison.Ordinal)
                && text.Contains($"Arme : {profile.Weapon.Name}", StringComparison.Ordinal)
                && scene.Interface.MagazineText.Text == $"{combat.LoadedRounds} / {profile.Weapon.MagazineCapacity}"
                && scene.Interface.ReserveText.Text.Contains(combat.SpareMagazines.Count.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                && combat.SpareMagazines.All(rounds => scene.Interface.ReserveText.Text.Contains(rounds.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
                && scene.Interface.SnapButton.Text.Contains($"{profile.Weapon.Snap.TuCost} TU", StringComparison.Ordinal)
                && scene.Interface.AimedButton.Text.Contains($"{profile.Weapon.Aimed.TuCost} TU", StringComparison.Ordinal)
                && scene.Interface.ReloadButton.Text.Contains($"{profile.Weapon.ReloadTu} TU", StringComparison.Ordinal),
                $"sélection de {shot.Shooter} : points de vie {combat.HitPoints} / {profile.MaxHitPoints}, Dextérité {combat.Dexterity}, Perception {combat.Perception}, {profile.Weapon.Name}, chargeur {combat.LoadedRounds} / {profile.Weapon.MagazineCapacity}, réserve {string.Join(", ", combat.SpareMagazines)}, coûts {profile.Weapon.Snap.TuCost} / {profile.Weapon.Aimed.TuCost} / {profile.Weapon.ReloadTu} TU, tous lus dans la vue du Joueur");

            // Hors du mode tir, le ciblage est inchangé : un clic sur la silhouette d'un ennemi connu est un refus de sélection du moteur.
            KnownUnit targetUnit = scene.View.Units.First(unit => unit.Id == shot.Target);
            Vector2? plain = PointOnVolume(scene, targetUnit, targetUnit.HeightMm, point => scene.PickedUnitAt(point)?.Id == shot.Target && scene.BoardArea.HasPoint(point));
            SelectionResult expectedRefusal = BattleRules.CheckSelection(scene.State, shot.Target);
            if (plain is Vector2 plainPoint)
            {
                Click(root, plainPoint);
                await settle("combat-clic-hors-mode-tir");
                Check(!scene.Firing && scene.Selected == shot.Shooter && expectedRefusal.Refusal == BattleCommandRefusal.NotOwnUnit
                    && ReferenceEquals(scene.State, beforeSelect) && scene.LastResult == expectedRefusal.Message && scene.LastShot is null,
                    $"hors du mode tir : clic sur {shot.Target} = refus de sélection du moteur, aucun tir, sélection inchangée ({scene.LastResult})");
            }

            // Mode tir (S) : bouton enfoncé, panneau, modes I et V.
            PressKey(root, Key.S, Key.S);
            await settle("combat-mode-tir");
            Check(scene.Firing && scene.Interface.FireShown && scene.Interface.FireButton.ButtonPressed && ReferenceEquals(scene.State, beforeSelect)
                && scene.CombatPanelText.Contains("Mode tir : clic gauche", StringComparison.Ordinal),
                $"touche S : mode tir actif, bouton enfoncé, état inchangé ({scene.LastResult})");
            PressKey(root, Key.V, Key.V);
            await settle("combat-mode-vise");
            bool aimedOk = scene.FireModeChosen == FireMode.Aimed && scene.Interface.AimedButton.ButtonPressed && !scene.Interface.SnapButton.ButtonPressed && scene.Firing;
            PressKey(root, Key.I, Key.I);
            await settle("combat-mode-instantane");
            Check(aimedOk && scene.FireModeChosen == FireMode.Snap && scene.Interface.SnapButton.ButtonPressed && !scene.Interface.AimedButton.ButtonPressed && scene.Firing,
                "touches V puis I : tir visé puis tir instantané choisis, un seul des deux boutons enfoncé, mode tir conservé");
            PressKey(root, shot.Mode == FireMode.Aimed ? Key.V : Key.I, shot.Mode == FireMode.Aimed ? Key.V : Key.I);
            await settle("combat-mode-choisi");

            // Priorité M8-C03 : en mode tir, la silhouette de chaque ennemi connu et conscient est ciblée avant toute autre.
            KnownUnit[] enemies = [.. scene.View.Units.Where(unit => unit.Side == Side.Hostile && unit.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious))];
            var priorities = new List<string>();
            bool prioritised = enemies.Length > 0;
            foreach (KnownUnit enemy in enemies)
            {
                Vector2? onEnemy = PointOnVolume(scene, enemy, enemy.HeightMm, point => scene.BoardArea.HasPoint(point));
                bool ok = onEnemy is Vector2 point && scene.TargetAt(point).Unit?.Id == enemy.Id;
                prioritised &= ok;
                priorities.Add($"{enemy.Id}{(ok ? string.Empty : " (ÉCART)")}");
            }

            Check(prioritised, $"mode tir : la silhouette de chaque ennemi connu est ciblée en priorité ({string.Join(", ", priorities)})");

            // Survol : l'aperçu est celui du moteur, au panneau et au plateau.
            Vector2? aim = PointOnVolume(scene, scene.View.Units.First(unit => unit.Id == shot.Target), scene.View.Units.First(unit => unit.Id == shot.Target).HeightMm,
                point => scene.TargetAt(point).Unit?.Id == shot.Target && scene.BoardArea.HasPoint(point));
            if (aim is not Vector2 hover)
            {
                check(false, $"combat : aucun point visible sur la silhouette de {shot.Target}");
                return;
            }

            Move(root, hover);
            await settle("combat-apercu");
            ShotPreview expectedPreview = BattleRules.PreviewShot(scene.State, shot.Shooter, shot.Target, shot.Mode);
            ShotPreview? shown = scene.ShotPreviewNow;
            ShotPlan? plan = expectedPreview.Plan;
            string preview = scene.Interface.PreviewBody.Text;
            Check(shown is not null && shown.Valid && expectedPreview.Valid && plan is not null && shown.Message == expectedPreview.Message
                && shown.Plan == plan && shown.TuAfter == expectedPreview.TuAfter && scene.HoveredTarget?.Id == shot.Target
                && preview.Contains($"Chance : {plan.Chance} %", StringComparison.Ordinal)
                && preview.Contains($"Exposition : {plan.ExposedPoints} / 18", StringComparison.Ordinal)
                && preview.Contains($"Distance : {plan.DistanceCells.ToString("0.0", CultureInfo.GetCultureInfo("fr-FR"))} cases", StringComparison.Ordinal)
                && preview.Contains($"{plan.ModeTu} (mode) + {plan.RotationTu} (rotation) = {plan.TotalTu} TU", StringComparison.Ordinal)
                && preview.Contains(plan.RotationEighths == 0 ? "Rotation : aucune" : $"Rotation : {plan.RotationEighths}/8 de tour", StringComparison.Ordinal)
                && preview.Contains($"TU restantes : {expectedPreview.TuAfter}", StringComparison.Ordinal)
                && preview.Contains($"Chargeur : {expectedPreview.LoadedRounds} / {expectedPreview.MagazineCapacity}", StringComparison.Ordinal),
                $"survol de {shot.Target} : aperçu du moteur affiché au panneau, chance {plan?.Chance} %, exposition {plan?.ExposedPoints}/18, distance {plan?.DistanceCells:0.0}, coût {plan?.ModeTu} + {plan?.RotationTu} TU, rotation {plan?.RotationEighths}/8, TU restantes {expectedPreview.TuAfter}");
            Check(scene.AimDrawn is { Valid: true } aimed && aimed.Shooter == shot.Shooter && aimed.Target == shot.Target
                && aimed.Text.Contains($"{plan?.Chance} %", StringComparison.Ordinal) && scene.CursorBoxColor == BattleBoard.AimColor,
                $"survol de {shot.Target} : trait et cartouche de l'aperçu peints sur le plateau, curseur à la teinte du mode tir ({scene.AimDrawn?.Text.Replace('\n', '/')})");
            Check(scene.Interface.CombatPanel.GetGlobalRect() is { } full && full.End.Y <= scene.GetViewportRect().Size.Y - BattleInterface.BottomReserve + 1f
                && full.End.X <= scene.GetViewportRect().Size.X && full.Position.Y >= scene.Interface.TurnPanel.GetGlobalRect().End.Y,
                "panneau de combat avec l'aperçu : entre l'indicateur de tour et la bande de commandes, dans la fenêtre (il défile au-delà)");

            // Un tir refusé par le moteur : même cible, mode choisi, mais le tireur refuse un chargeur plein ? Non : c'est le tir qui
            // part. L'ordre est celui du clic, comparé au moteur sur l'état d'avant.
            BattleState beforeShot = scene.State;
            ShotResult expectedShot = BattleRules.OrderShot(beforeShot, shot.Shooter, shot.Target, shot.Mode);
            int journalBefore = scene.Journal.Count;
            int logBefore = scene.CombatLog.Count;
            Click(root, hover);
            await settle("combat-tir");
            KnownUnit? shooterAfter = scene.View.Units.FirstOrDefault(unit => unit.Id == shot.Shooter);
            KnownUnit? shooterExpected = expectedShot.View.Units.FirstOrDefault(unit => unit.Id == shot.Shooter);
            Check(expectedShot.Accepted && scene.LastShot is not null && scene.LastShot.Message == expectedShot.Message && scene.LastResult == expectedShot.Message
                && scene.LastShot.Roll == expectedShot.Roll && scene.LastShot.Damage == expectedShot.Damage && scene.LastShot.TargetKilled == expectedShot.TargetKilled
                && shooterAfter is not null && shooterExpected is not null && shooterAfter.Resources == shooterExpected.Resources
                && shooterAfter.Combat!.LoadedRounds == combat.LoadedRounds - 1 && shooterAfter.Combat == shooterExpected.Combat
                && shooterAfter.Orientation == expectedShot.Preview.Plan!.FinalOrientation,
                $"clic sur {shot.Target} en mode tir : tir accepté, message, tirage ({expectedShot.Roll}), dégâts ({expectedShot.Damage}), TU ({shooterAfter?.Resources?.Tu}) et chargeur ({shooterAfter?.Combat?.LoadedRounds}) égaux à ceux du moteur ; {expectedShot.Message}");
            Check(scene.Journal.Skip(journalBefore).SequenceEqual([string.Join(" ", expectedShot.Lines)]) && scene.CombatLog.Skip(logBefore).SequenceEqual(expectedShot.Lines)
                && scene.EventsText.Contains(expectedShot.Lines[0], StringComparison.Ordinal)
                && expectedShot.Lines.All(line => scene.CombatPanelText.Contains(line, StringComparison.Ordinal)),
                $"tir : lignes du moteur au journal, au journal des tirs du panneau et au bandeau d'événements ({expectedShot.Lines.Count} lignes)");
            ShotKind kind = !expectedShot.Hit ? ShotKind.Miss : expectedShot.TargetKilled ? ShotKind.Kill : ShotKind.Hit;
            Check(Drawn(scene).SequenceEqual([(shot.Shooter, shot.Target, kind, BattleBoard.PlayerColor), .. MarksOf(expectedShot.Ripostes.Shots)]),
                $"tir : trait du tireur à la cible et marque « {kind} » peints sur le plateau, puis {expectedShot.Ripostes.Shots.Count} riposte(s), dans l'ordre du moteur");
            KnownUnit? targetAfter = scene.View.Units.FirstOrDefault(unit => unit.Id == shot.Target);
            if (expectedShot.TargetKilled)
            {
                Check(targetAfter is { Condition: UnitCondition.Dead } && scene.DrawnFigureOf(shot.Target) is { Style: FigureStyle.Dead },
                    $"tir mortel : {shot.Target} est un corps dans la vue du Joueur et peint comme tel ({targetAfter?.Condition})");
            }
            else
            {
                Check(targetAfter is { Condition: UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit },
                    $"tir non mortel : {shot.Target} reste conscient dans la vue du Joueur ({targetAfter?.Condition})");
            }

            CheckNoLeak(scene, data, check, "après le tir");

            // Rechargement (L) : le moteur décide, sur l'état d'avant ; puis un second ordre, accepté ou refusé comme lui.
            if (scene.State.Status == BattleStatus.AwaitingPlayer && scene.Selected == shot.Shooter)
            {
                for (int attempt = 1; attempt <= 2; attempt++)
                {
                    BattleState beforeReload = scene.State;
                    ReloadResult expectedReload = BattleRules.OrderReload(beforeReload, shot.Shooter);
                    int reloadJournal = scene.Journal.Count;
                    int reloadLog = scene.CombatLog.Count;
                    PressKey(root, Key.L, Key.L);
                    await settle($"combat-recharge-{attempt}");
                    KnownUnit? afterReload = scene.View.Units.FirstOrDefault(unit => unit.Id == shot.Shooter);
                    KnownUnit? engineAfter = expectedReload.State.ViewOf(Side.Player).Units.FirstOrDefault(unit => unit.Id == shot.Shooter);
                    Check(scene.LastReload is not null && scene.LastReload.Message == expectedReload.Message && scene.LastResult == expectedReload.Message
                        && scene.LastReload.Accepted == expectedReload.Accepted && afterReload is not null && engineAfter is not null
                        && afterReload.Combat == engineAfter.Combat && afterReload.Resources == engineAfter.Resources
                        && (expectedReload.Accepted
                            ? scene.Journal.Skip(reloadJournal).SequenceEqual([expectedReload.Message]) && scene.CombatLog.Skip(reloadLog).SequenceEqual(expectedReload.Lines)
                                && Drawn(scene).SequenceEqual(MarksOf(expectedReload.Ripostes.Shots))
                            : ReferenceEquals(scene.State, beforeReload) && scene.Journal.Count == reloadJournal && scene.CombatLog.Count == reloadLog)
                        && scene.Firing,
                        $"touche L ({attempt}) : {expectedReload.Message} ; chargeur {afterReload?.Combat?.LoadedRounds}, TU {afterReload?.Resources?.Tu} comme le moteur ; refus sans changement d'état, mode tir conservé");
                }
            }

            // Fin de phase (T) : tirs de la phase Hostile rendus par le moteur, au journal après l'entrée dans cette phase.
            BattleState beforeEnd = scene.State;
            BattleProgress expectedEnd = BattleRules.EndPlayerPhase(beforeEnd);
            PressKey(root, Key.T, Key.T);
            await settle("combat-fin-de-phase");
            string[] shotMessages = [.. expectedEnd.Shots.Select(report => report.Message)];
            int hostileBegin = scene.Journal.ToList().FindIndex(line => line == "Tour 1 — phase Hostile : début.");
            int firstShot = shotMessages.Length == 0 ? -1 : scene.Journal.ToList().FindIndex(line => line == shotMessages[0]);
            Check(expectedEnd.Accepted && scene.State.Turn == expectedEnd.State.Turn && scene.State.Status == expectedEnd.State.Status
                && scene.LastHostileShots.SequenceEqual(expectedEnd.Shots) && !scene.Firing
                && shotMessages.All(message => scene.Journal.Contains(message) && scene.CombatLog.Contains(message))
                && (shotMessages.Length == 0 || (hostileBegin >= 0 && firstShot > hostileBegin))
                && scene.LastResult.StartsWith(expectedEnd.Message, StringComparison.Ordinal),
                $"touche T : phase Hostile rendue par le moteur, {shotMessages.Length} tir(s) et riposte(s) au journal après « phase Hostile : début. » ({string.Join(" | ", shotMessages)}) ; {expectedEnd.Message}");
            Check(shotMessages.Length == 0 || (scene.EventsText.Contains("Phase Hostile :", StringComparison.Ordinal)
                    && scene.ShotsDrawn.All(drawn => expectedEnd.Shots.Any(report => report.Shooter == drawn.Shooter && report.Target == drawn.Target))),
                "touche T : bandeau d'événements des tirs hostiles et des ripostes, marques du plateau seulement pour des tirs rendus par le moteur");
            KnownUnit[] shotRevealed = [.. scene.View.Units.Where(unit => unit.Bases.Contains(KnowledgeBasis.Shot))];
            Check(BattleBoard.BasisLabel(KnowledgeBasis.Shot) == "tir"
                && shotRevealed.All(unit => unit.Side == Side.Hostile && scene.CombatPanelText.Contains($"{unit.Id} (", StringComparison.Ordinal)
                    && scene.View.Units.First(known => known.Id == unit.Id).Combat is null),
                $"source de connaissance « tir » : libellé « tir », {shotRevealed.Length} tireur(s) Hostile(s) révélé(s) par un tir, sans donnée de combat adverse ({string.Join(", ", shotRevealed.Select(unit => unit.Id))})");
            CheckNoLeak(scene, data, check, "après la phase Hostile");
        }

        // Aperçu valide d'un soldat conscient sur un ennemi connu et conscient, dans l'ordre de la vue ; visé d'abord.
        static (UnitId, UnitId, FireMode)? FindShot(BattleScene current)
        {
            foreach (KnownUnit soldier in current.View.Units.Where(unit => unit.Side == Side.Player && unit.Combat is not null && unit.Condition == UnitCondition.ConsciousFit))
            {
                foreach (KnownUnit enemy in current.View.Units.Where(unit => unit.Side == Side.Hostile && unit.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious)))
                {
                    foreach (FireMode mode in new[] { FireMode.Aimed, FireMode.Snap })
                    {
                        if (BattleRules.PreviewShot(current.State, soldier.Id, enemy.Id, mode).Valid)
                        {
                            return (soldier.Id, enemy.Id, mode);
                        }
                    }
                }
            }

            return null;
        }

        // Recherche par la marche : chaque soldat apte avance, par un clic, vers la case atteignable la plus proche d'un Hostile
        // des données ; fin de phase entre deux tours. S'arrête dès qu'un tir valide existe.
        async Task<(UnitId Shooter, UnitId Target, FireMode Mode)?> ExploreAsync()
        {
            GridPosition[] hostiles = [.. data.Units.Where(unit => unit.Side == Side.Hostile).Select(unit => unit.Position)];
            for (int round = 0; round < 5; round++)
            {
                foreach (UnitId id in scene.View.Units.Where(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit).Select(unit => unit.Id).ToList())
                {
                    if (FindShot(scene) is { } early)
                    {
                        return early;
                    }

                    KnownUnit? soldier = scene.View.Units.FirstOrDefault(unit => unit.Id == id);
                    if (soldier is null || TryAim(scene, soldier.Position) is not Vector2 from)
                    {
                        continue;
                    }

                    Click(root, from);
                    await settle($"combat-exploration-selection-{round}");
                    if (scene.Selected != id || scene.Zone is not { Accepted: true } zone)
                    {
                        continue;
                    }

                    GridPosition[] goals = [.. zone.Cells.OrderBy(cell => hostiles.Min(hostile => (cell.Column - hostile.Column) * (cell.Column - hostile.Column) + (cell.Row - hostile.Row) * (cell.Row - hostile.Row)))];
                    Vector2? to = goals.Select(goal => TryAim(scene, goal)).FirstOrDefault(point => point is not null);
                    if (to is Vector2 destination)
                    {
                        Click(root, destination);
                        await settle($"combat-exploration-marche-{round}");
                        scene.FinishReplay();
                        await settle($"combat-exploration-fin-{round}");
                    }
                }

                if (FindShot(scene) is { } found)
                {
                    return found;
                }

                PressKey(root, Key.T, Key.T);
                await settle($"combat-exploration-phase-{round}");
                if (scene.State.Status != BattleStatus.AwaitingPlayer)
                {
                    return null;
                }
            }

            return FindShot(scene);
        }

        // Une petite bataille où le premier tir tue : Joueur (P1) contre un Hostile (H1) ; le tirage est choisi parmi quelques
        // graines, par le moteur lui-même. Victoire : P1 tire sur H1 (1 point de vie). Défaite : P1 (1 point de vie) est tué
        // par H1 à la fin de la phase du Joueur.
        async Task EndedAsync(bool victory)
        {
            string name = victory ? "victoire" : "défaite";
            BattleScenario? small = null;
            ulong chosen = 0;
            for (ulong seed = 1; seed <= 400 && small is null; seed++)
            {
                BattleScenario candidate = SmallBattle(victory, seed);
                BattleState? created = BattleRules.Create(candidate).State;
                if (created is null)
                {
                    continue;
                }

                BattleState begun = BattleRules.Begin(created).State;
                bool decided = victory
                    ? BattleRules.OrderShot(begun, new UnitId("P1"), new UnitId("H1"), FireMode.Aimed) is { Accepted: true, TargetKilled: true }
                    : BattleRules.EndPlayerPhase(begun).State.Status == BattleStatus.Ended;
                if (decided)
                {
                    small = candidate;
                    chosen = seed;
                }
            }

            if (small is null)
            {
                check(false, $"issue ({name}) : aucune graine de la petite bataille de test ne mène à l'issue en 400 essais");
                return;
            }

            Move(root, away);
            scene.LoadScenario(small, BattleScenarios.Combat, $"Petite bataille de test ({name}, graine {chosen}).");
            await settle($"combat-{name}-chargement");
            Check(scene.State.IsCombat && scene.State.Status == BattleStatus.AwaitingPlayer && scene.OutcomeText.Length == 0 && scene.Interface.CombatPanel.Visible,
                $"issue ({name}) : petite bataille de test chargée, graine {chosen}, aucune issue annoncée");
            BattleState preEnd = scene.State;
            UnitId p1 = new("P1");
            if (victory)
            {
                Click(root, Aim(scene, scene.View.Units.First(unit => unit.Id == p1).Position));
                await settle($"combat-{name}-selection");
                PressKey(root, Key.V, Key.V);
                await settle($"combat-{name}-mode");
                KnownUnit h1 = scene.View.Units.First(unit => unit.Id == new UnitId("H1"));
                Vector2? onH1 = PointOnVolume(scene, h1, h1.HeightMm, point => scene.TargetAt(point).Unit?.Id == h1.Id && scene.BoardArea.HasPoint(point));
                ShotResult expected = BattleRules.OrderShot(preEnd, p1, h1.Id, FireMode.Aimed);
                if (onH1 is Vector2 click)
                {
                    Click(root, click);
                    await settle($"combat-{name}-tir");
                }

                Check(onH1 is not null && expected.TargetKilled && scene.LastShot?.Message == expected.Message && scene.State.Status == BattleStatus.Ended
                    && scene.State.Outcome == BattleOutcome.Victory && expected.Lines[^1] == BattleRules.OutcomeMessage(BattleOutcome.Victory)
                    && scene.Journal[^1] == string.Join(" ", expected.Lines),
                    $"issue (victoire) : le tir tue H1, la bataille est terminée, l'issue du moteur est au journal ({expected.Lines[^1]})");
            }
            else
            {
                BattleProgress expected = BattleRules.EndPlayerPhase(preEnd);
                PressKey(root, Key.T, Key.T);
                await settle($"combat-{name}-fin-de-phase");
                Check(expected.Shots.Count >= 1 && expected.Shots.Any(report => report.Killed) && scene.State.Status == BattleStatus.Ended
                    && scene.State.Outcome == BattleOutcome.Defeat && scene.LastHostileShots.SequenceEqual(expected.Shots)
                    && expected.Shots.All(report => scene.Journal.Contains(report.Message))
                    && scene.Journal[^1] == BattleRules.OutcomeMessage(BattleOutcome.Defeat),
                    $"issue (défaite) : le tir Hostile tue P1, la bataille est terminée, tir et issue du moteur au journal ({string.Join(" | ", expected.Shots.Select(report => report.Message))})");
            }

            BattleOutcome outcome = victory ? BattleOutcome.Victory : BattleOutcome.Defeat;
            string title = victory ? "VICTOIRE" : "DÉFAITE";
            Check(scene.OutcomeText == $"{title}\n{BattleRules.OutcomeMessage(outcome)}" && scene.Interface.OutcomePanel.Visible
                && scene.Interface.TurnPanel.Visible && scene.TurnText.Contains("Bataille terminée", StringComparison.Ordinal)
                && scene.HudText.Contains($"Statut : terminée. {BattleRules.OutcomeMessage(outcome)}", StringComparison.Ordinal)
                && scene.HudText.Contains("Phase : aucune", StringComparison.Ordinal)
                && scene.CombatPanelText.Contains("Bataille terminée", StringComparison.Ordinal) && !scene.Firing
                && scene.Interface.FireButton.Disabled,
                $"issue ({name}) : annonce « {title} » et texte du moteur, indicateur de tour, statut du panneau de débogage, commandes de tir désactivées");
            Check(scene.DrawnUnits.Any(unit => unit.Condition == UnitCondition.Dead) && scene.State.ViewOf(Side.Player).Units.Any(unit => unit.Condition == UnitCondition.Dead
                    && scene.DrawnFigureOf(unit.Id) is { Style: FigureStyle.Dead }),
                $"issue ({name}) : le corps de l'unité tuée est dans la vue du Joueur et peint comme un corps");

            // Toute commande est refusée par le moteur : sélection, fin de phase, rechargement et tir ne changent plus l'état.
            BattleState ended = scene.State;
            Click(root, Aim(scene, scene.View.Units.First(unit => unit.Side == Side.Player).Position));
            await settle($"combat-{name}-refus-selection");
            Check(ReferenceEquals(scene.State, ended) && scene.Selected is null && scene.LastResult.Contains("la bataille est terminée", StringComparison.Ordinal),
                $"issue ({name}) : sélection refusée par le moteur ({scene.LastResult})");
            PressKey(root, Key.T, Key.T);
            await settle($"combat-{name}-refus-phase");
            Check(ReferenceEquals(scene.State, ended) && scene.LastResult == BattleRules.RefusalMessage(BattleCommandRefusal.Ended),
                $"issue ({name}) : fin de phase refusée par le moteur, état inchangé ({scene.LastResult})");
            BattleCommandRefusal reloadRefusal = BattleRules.OrderReload(ended, p1).Refusal;
            BattleCommandRefusal shotRefusal = BattleRules.OrderShot(ended, p1, new UnitId("H1"), FireMode.Snap).Refusal;
            Check(reloadRefusal == BattleCommandRefusal.Ended && shotRefusal == BattleCommandRefusal.Ended,
                $"issue ({name}) : rechargement et tir refusés par le moteur, refus « Ended » ({BattleRules.RefusalMessage(reloadRefusal)})");
        }
    }

    /// <summary>
    /// Contrôles du LOT-1W-T1b, après tous les contrôles antérieurs. Commandes pendant une relecture (M8-C23), hors combat
    /// (touche 0) puis en combat : une touche de commande termine la relecture et s'exécute une seule fois, comme le moteur
    /// appelé sur l'état d'après l'ordre ; répétition ignorée ; touche sans commande ; clic sur le plateau, sur un bouton actif
    /// ou désactivé (commande nommée) et ailleurs dans l'interface. Mémoire de phase (M8-C16) : H1, vu puis perdu de vue par la
    /// marche de P1, garde un contour distinct et l'étiquette « mémoire », reste ciblable, puis disparaît à la clôture de la
    /// phase. Aperçu : terme du profil de distance (M8-C15), lu dans la planification du moteur.
    /// </summary>
    private static async Task ReplayCommandsAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        UnitId p1 = new("P1");
        UnitId h1 = new("H1");
        PressKey(root, Key.Parenleft, Key.Key5);
        await settle("t1b-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"T1b : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        scene.ReplayClockRunning = false;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);

        BaseButton[] unnamed = [.. scene.Interface.Root.FindChildren("*", nameof(BaseButton), recursive: true, owned: false).OfType<BaseButton>()
            .Where(button => !scene.Interface.CommandNames.ContainsKey(button))];
        check(unnamed.Length == 0 && scene.Interface.CommandNames.Values.Distinct().Count() == scene.Interface.CommandNames.Count,
            $"M8-C23 : chacun des {scene.Interface.CommandNames.Count} boutons de l'interface a un nom de commande, distinct des autres ({unnamed.Length} sans nom{string.Concat(unnamed.Select(button => $" : {button.Name}"))})");

        // Hors combat : bataille de la touche 0, dont les unités ont un profil, P1 vers (11,1).
        await CommandsAsync("hors combat", new GridPosition(11, 1), () => PressKey(root, Key.Key0, Key.Key0));

        // En combat : petite bataille de test, H1 tourné vers l'est (il ne voit pas P1), vu par P1 au départ.
        await CommandsAsync("combat", new GridPosition(1, 2), () => scene.LoadScenario(MemoryBattle(), BattleScenarios.Combat, "Petite bataille de test (mémoire)."));

        // Mémoire de phase : H1 n'est jamais déclaré ; vu au départ, perdu de vue dès le premier pas vers l'ouest.
        await LoadAsync("memoire", () => scene.LoadScenario(MemoryBattle(), BattleScenarios.Combat, "Petite bataille de test (mémoire)."));
        bool seen = Known(scene.View.Units) == "H1[Sight]" && scene.MemoryContours.Count == 0;
        PressKey(root, Key.V, Key.V);
        await PreviewAsync("vu");
        PressKey(root, Key.Escape, Key.Escape);
        await settle("t1b-memoire-hors-mode-tir");
        Click(root, Aim(scene, new GridPosition(1, 2)));
        await settle("t1b-memoire-relecture");
        bool duringReplay = scene.Replaying && Known(scene.DisplayedUnits) == "H1[Memory]" && scene.MemoryContours.SequenceEqual([h1])
            && scene.EventsText.Contains("Pas 1 : H1 perdu de vue — mémorisé.", StringComparison.Ordinal);
        PressKey(root, Key.G, Key.G);
        await settle("t1b-memoire-touche-g-pendant-relecture");
        KnownUnit kneeling = scene.View.Units.First(unit => unit.Id == p1);
        Move(root, Aim(scene, new GridPosition(6, 2)));
        await settle("t1b-memoire-survol");
        check(seen && duringReplay && !scene.Replaying && kneeling.Posture == Posture.Kneeling && kneeling.Position == new GridPosition(1, 2)
            && Known(scene.View.Units) == "H1[Memory]" && scene.MemoryContours.SequenceEqual([h1]) && scene.DrawnUnits.Any(unit => unit.Id == h1)
            && scene.HoverDetailText.Contains("Source : mémoire", StringComparison.Ordinal)
            && scene.Journal.Count(line => line.Contains("H1 perdu de vue — mémorisé.", StringComparison.Ordinal)) == 1,
            $"M8-C16 : H1, vu puis perdu de vue par la marche de P1, reste dessiné à sa case avec le contour de la mémoire, pendant et après la relecture, « H1 perdu de vue — mémorisé » dit une seule fois ; étiquette « {scene.HoverDetailText.Replace('\n', ' ')} » ; touche G pendant la relecture : P1 à genou en (1,2)");
        PressKey(root, Key.V, Key.V);
        await PreviewAsync("memorise");
        PressKey(root, Key.T, Key.T);
        await settle("t1b-memoire-expiree");
        check(scene.State.Turn == 2 && Known(scene.View.Units).Length == 0 && scene.MemoryContours.Count == 0 && scene.DrawnUnits.All(unit => unit.Id != h1),
            $"M8-C16 : phase close, H1 n'est plus connu ni dessiné, sans marque (tour {scene.State.Turn}, connus : « {Known(scene.View.Units)} »)");

        // Échap pendant une relecture, puis un nouvel appui : la première la termine, le second revient au prototype.
        await LoadAsync("echap-deux-fois", () => scene.LoadScenario(MemoryBattle(), BattleScenarios.Combat, "Petite bataille de test (mémoire)."));
        Click(root, Aim(scene, new GridPosition(1, 2)));
        await settle("t1b-echap-relecture");
        bool replayed = scene.Replaying;
        PressEscape();
        await settle("t1b-echap-premier-appui");
        check(replayed && !scene.Replaying && ReferenceEquals(tree.CurrentScene, scene), "M8-C23 : premier appui sur Échap : fin de la relecture seulement");
        PressKey(root, Key.Escape, Key.Escape);
        await settle("t1b-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 },
            $"second appui sur Échap, après la relecture : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du LOT-1W-T1b, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
        return;

        // Bataille chargée, P1 sélectionné.
        async Task LoadAsync(string name, Action load)
        {
            Move(root, away);
            load();
            await settle($"t1b-{name}-chargement");
            Click(root, Aim(scene, scene.View.Units.First(unit => unit.Id == p1).Position));
            await settle($"t1b-{name}-selection");
        }

        // Aperçu du tir visé de P1 sur H1 : celui du moteur, avec le terme du profil.
        async Task PreviewAsync(string name)
        {
            KnownUnit target = scene.View.Units.First(unit => unit.Id == h1);
            Vector2? point = PointOnVolume(scene, target, target.HeightMm, at => scene.TargetAt(at).Unit?.Id == h1 && scene.BoardArea.HasPoint(at));
            Move(root, point ?? away);
            await settle($"t1b-apercu-{name}");
            ShotPreview expected = BattleRules.PreviewShot(scene.State, p1, h1, FireMode.Aimed);
            check(point is not null && expected is { Valid: true, Plan: not null } && scene.ShotPreviewNow?.Plan == expected.Plan
                && scene.Interface.PreviewBody.Text.Contains($" cases (précision {expected.Plan.ProfileModifierText})\n", StringComparison.Ordinal),
                $"M8-C15, H1 {name} : aperçu du moteur avec le terme du profil ({scene.Interface.PreviewBody.Text.Replace('\n', '/')})");
        }

        async Task CommandsAsync(string name, GridPosition destination, Action load)
        {
            // Une touche de commande : relecture terminée, commande exécutée une seule fois sur l'état d'après l'ordre.
            WalkResult walk = await ReplayAsync("touche-g");
            UnitActionResult kneel = BattleRules.ChangePosture(scene.State, p1, Posture.Kneeling);
            int journal = scene.Journal.Count;
            PressKey(root, Key.G, Key.G);
            await settle($"t1b-{name}-touche-g");
            check(!scene.Replaying && kneel.Accepted && scene.LastResult == kneel.Message && SameView(kneel.State)
                && scene.Journal.Skip(journal).SequenceEqual([walk.Message, kneel.Message]),
                $"M8-C23, {name} : touche G pendant la relecture : compte rendu de l'ordre, puis une seule mise à genou, comme le moteur ({scene.LastResult})");

            await ReplayAsync("touche-t");
            BattleProgress end = BattleRules.EndPlayerPhase(scene.State);
            PressKey(root, Key.T, Key.T);
            await settle($"t1b-{name}-touche-t");
            check(!scene.Replaying && end.Accepted && scene.State.Turn == 2 && scene.State.Turn == end.State.Turn && SameView(end.State),
                $"M8-C23, {name} : touche T pendant la relecture : une seule fin de phase après elle (tour {scene.State.Turn})");

            // Répétition d'une touche maintenue : sans effet, la relecture continue.
            await ReplayAsync("repetition");
            BattleState ordered = scene.State;
            root.PushInput(new InputEventKey { Keycode = Key.G, PhysicalKeycode = Key.G, Pressed = true, Echo = true });
            await settle($"t1b-{name}-repetition");
            check(scene.Replaying && ReferenceEquals(scene.State, ordered), $"M8-C23, {name} : répétition automatique d'une touche pendant la relecture : ignorée, la relecture continue");
            PressKey(root, Key.B, Key.B);
            await settle($"t1b-{name}-touche-sans-commande");
            check(!scene.Replaying && ReferenceEquals(scene.State, ordered) && !scene.EventsText.Contains("non exécuté", StringComparison.Ordinal),
                $"M8-C23, {name} : touche sans commande pendant la relecture : elle la termine, sans autre effet ni message de non-exécution");

            // Échap (T1B-01-B) : elle termine seulement la relecture, y compris maintenue ; un nouvel appui revient au prototype,
            // contrôlé à la fin de ReplayCommandsAsync par sa propre relecture.
            await ReplayAsync("echap");
            ordered = scene.State;
            PressEscape();
            await settle($"t1b-{name}-echap");
            check(!scene.Replaying && ReferenceEquals(tree.CurrentScene, scene) && ReferenceEquals(scene.State, ordered) && scene.Selected == p1
                && !scene.EventsText.Contains("non exécuté", StringComparison.Ordinal),
                $"M8-C23, {name} : Échap, maintenue, pendant la relecture : elle la termine, la bataille reste ouverte, sélection et état inchangés");

            // Clics : jamais exécutés, signalés sur le plateau et sur les boutons, nommés, même désactivés.
            await RefusedAsync("plateau", () => Aim(scene, scene.Zone!.Cells[0]), "Relecture terminée : clic non exécuté.");
            await RefusedAsync("bouton-genou", () => scene.Interface.PostureButtons[Posture.Kneeling].GetGlobalRect().GetCenter(),
                "Relecture terminée : commande « Se mettre à genou » non exécutée.");
            await RefusedAsync("bouton-fin", () => scene.Interface.EndTurnButton.GetGlobalRect().GetCenter(), "Relecture terminée : commande « Fin de tour » non exécutée.");
            await RefusedAsync("interface-hors-bouton", OffButton, null);

            async Task RefusedAsync(string where, Func<Vector2> at, string? notice)
            {
                WalkResult order = await ReplayAsync(where);
                BattleState during = scene.State;
                int lines = scene.Journal.Count;
                Click(root, at());
                await settle($"t1b-{name}-clic-{where}");
                check(!scene.Replaying && ReferenceEquals(scene.State, during) && scene.Selected == p1 && scene.Journal.Skip(lines).SequenceEqual([order.Message])
                    && (notice is null ? !scene.EventsText.Contains("non exécuté", StringComparison.Ordinal) : scene.EventsText.Split('\n')[0] == notice),
                    $"M8-C23, {name} : clic ({where}) pendant la relecture : elle se termine, rien n'est exécuté ; bandeau : « {scene.EventsText.Split('\n')[0]} »");
            }

            // Ordre de marche de P1, relecture arrêtée sur son premier pas.
            async Task<WalkResult> ReplayAsync(string step)
            {
                await LoadAsync($"{name}-{step}", load);
                WalkResult expected = BattleRules.OrderWalk(scene.State, p1, destination);
                Click(root, Aim(scene, destination));
                await settle($"t1b-{name}-{step}-relecture");
                if (!scene.Replaying || expected.Steps.Count < 2)
                {
                    throw new InvalidOperationException($"Relecture attendue ({name}, {step}) : {scene.LastResult}");
                }

                return expected;
            }
        }

        // Échap pressée, répétée par le clavier, puis relâchée.
        void PressEscape()
        {
            foreach ((bool pressed, bool echo) in new[] { (true, false), (true, true), (true, true), (false, false) })
            {
                root.PushInput(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = pressed, Echo = echo });
            }
        }

        // Point de l'interface qui n'est ni un bouton ni le plateau.
        Vector2 OffButton()
        {
            Vector2 size = scene.GetViewportRect().Size;
            for (float y = size.Y - 4f; y > 0f; y -= 6f)
            {
                for (float x = 4f; x < size.X; x += 6f)
                {
                    if (scene.Interface.CommandAt(new Vector2(x, y)) is (true, null))
                    {
                        return new Vector2(x, y);
                    }
                }
            }

            throw new InvalidOperationException("Aucun point de l'interface hors d'un bouton.");
        }

        bool SameView(BattleState expected) =>
            scene.State.ViewOf(Side.Player).Units.SequenceEqual(expected.ViewOf(Side.Player).Units, KnownUnitComparer.Instance);
    }

    /// <summary>Tirs peints au dernier dessin : tireur, cible, issue et couleur du trait, dans l'ordre du dessin.</summary>
    private static IEnumerable<(UnitId Shooter, UnitId Target, ShotKind Kind, Color Line)> Drawn(BattleScene scene) =>
        scene.ShotsDrawn.Select(drawn => (drawn.Shooter, drawn.Target, drawn.Kind, drawn.Line));

    /// <summary>
    /// Marques attendues des tirs du moteur, dans son ordre ; la couleur est celle du camp du tireur, lu dans l'identifiant des
    /// données de test (P : Joueur ; H : Hostile), et non dans <see cref="ShotReport.IsRiposte"/>, comme le fait la scène.
    /// </summary>
    private static IEnumerable<(UnitId Shooter, UnitId Target, ShotKind Kind, Color Line)> MarksOf(IEnumerable<ShotReport> shots) =>
        shots.Select(shot => (shot.Shooter, shot.Target, !shot.Hit ? ShotKind.Miss : shot.Killed ? ShotKind.Kill : ShotKind.Hit,
            shot.Shooter.Value[0] == 'P' ? BattleBoard.PlayerColor : BattleBoard.HostileColor));

    /// <summary>Lignes attendues au cartouche de chaque cible : numéro d'ordre du tir, tir ou riposte, tireur, cible et issue du moteur.</summary>
    private static IEnumerable<string> CardLines(IEnumerable<ShotReport> shots, int first) =>
        shots.Select((shot, index) => $"{first + index}. {(shot.IsRiposte ? "Riposte" : "Tir")} {shot.Shooter} → {shot.Target}, "
            + (shot.Hit ? $"touché : {shot.Damage}{(shot.Killed ? " — mort" : string.Empty)}" : "manqué"));

    /// <summary>
    /// Contrôles du LOT-1W-T4a, dans le scénario de combat (touche A, graine 20261214) puis dans deux petites batailles de test,
    /// chaque attendu venant du moteur appelé sur l'état d'avant l'ordre. Marche interrompue par une riposte : relecture, marque,
    /// bandeau, journaux, et entrées pendant la relecture (M8-C23) ; posture suivie d'une riposte ; P4 se lève, tire et se rabaisse ;
    /// ripostes d'un soldat pendant la phase Hostile ; marcheur tué au deuxième pas, dont rien n'est annoncé au premier ; victoire
    /// par la riposte d'un soldat. R1 : tirs numérotés dans l'ordre du moteur, ripostes en tirets et nommées au cartouche de leur
    /// cible, titres du bandeau. Après chaque commande, aucun texte de l'interface ne donne la chance d'un tir adverse.
    /// </summary>
    private static async Task RipostesAsync(SceneTree tree, Action<bool, string> check, Func<string, Task> settle)
    {
        Viewport root = tree.Root;
        var watch = Stopwatch.StartNew();
        UnitId p1 = new("P1");
        UnitId p3 = new("P3");
        UnitId p4 = new("P4");
        UnitId h1 = new("H1");
        UnitId h3 = new("H3");
        PressKey(root, Key.Parenleft, Key.Key5);
        await settle("t4a-touche-5");
        if (tree.CurrentScene is not BattleScene scene)
        {
            check(false, $"T4a : scène de bataille attendue ({tree.CurrentScene?.Name ?? "aucune scène"})");
            return;
        }

        scene.ReplayClockRunning = false;
        Vector2 away = scene.BoardArea.Position + new Vector2(4f, 4f);

        // Marche de P3 vers (4,5) : le premier pas provoque une riposte, la marche s'arrête là.
        await CombatWithAsync("marche", p3);
        WalkResult walk = await WalkAsync("marche", p3, new GridPosition(4, 5));
        RiposteOutcome answered = walk.Steps[^1].Ripostes;
        check(walk.Interruption is { Cause: WalkInterruptionCause.Riposte, StepIndex: 0 } && answered.Shots.Count == 1 && scene.Replaying && scene.ReplayStep == 0
            && Drawn(scene).SequenceEqual(MarksOf(answered.Shots)) && answered.Lines.All(line => EventLines().Contains($"Pas 1 — {line}"))
            && scene.CombatLog.Count == 0 && !scene.Journal.Any(line => line.Contains("Riposte", StringComparison.Ordinal))
            && scene.MessageText.EndsWith("relecture pas à pas.", StringComparison.Ordinal),
            $"T4a, marche : au pas rejoué, trait cramoisi et marque de la riposte, lignes au bandeau ({string.Join(" | ", answered.Lines)}) ; journaux et message encore muets");
        check(EventLines()[0] == "Relecture de l'ordre de P3 : pas 1 sur 2 ; riposte de H3", $"T4a-R1, marche : riposte annoncée au titre pendant la relecture ({EventLines()[0]})");
        CheckExchange("pendant la relecture", [], answered.Shots);
        scene.AdvanceReplay();
        await settle("t4a-marche-fin");
        check(!scene.Replaying && Drawn(scene).SequenceEqual(MarksOf(answered.Shots)) && EventLines()[0] == "Marche de P3 interrompue au pas 1 sur 2 : riposte de H3."
            && EventLines()[1] == walk.Interruption!.Message && scene.CombatLog.SequenceEqual(answered.Lines)
            && scene.JournalEntries[^1].SequenceEqual(walk.Lines) && scene.Selected == p3 && SameView(walk.State),
            $"T4a, marche : relecture achevée, « {EventLines()[0]} », marque conservée, riposte au journal et au journal des tirs");
        CheckNoAdverseChance("après la marche");
        Move(root, away);
        PressKey(root, Key.S, Key.S);
        PressKey(root, Key.Escape, Key.Escape);
        RightClick(root, away);
        await settle("t4a-marche-commande-suivante");
        check(scene.ShotsDrawn.Count == 0 && scene.CombatLog.SequenceEqual(answered.Lines), "T4a, marche : la marque disparaît à la commande suivante, le journal des tirs reste");

        // M8-C23, pas rejoué porteur de deux ripostes : clic non exécuté et signalé, puis touche exécutée une seule fois.
        await CombatWithAsync("clic", p3);
        walk = await WalkAsync("clic", p3, new GridPosition(0, 5));
        answered = walk.Steps[^1].Ripostes;
        int journal = scene.Journal.Count;
        Click(root, Aim(scene, scene.Zone?.Cells.FirstOrDefault() ?? new GridPosition(4, 5)));
        await settle("t4a-clic-pendant-relecture");
        check(answered.Shots.Count == 2 && !scene.Replaying && SameView(walk.State) && EventLines()[0] == "Relecture terminée : clic non exécuté."
            && EventLines()[1] == $"Marche de P3 interrompue au pas 1 sur 2 : ripostes de {string.Join(", ", answered.Shots.Select(shot => shot.Shooter))}."
            && Drawn(scene).SequenceEqual(MarksOf(answered.Shots)) && scene.CombatLog.SequenceEqual(answered.Lines)
            && scene.Journal.Skip(journal).SequenceEqual([walk.Message]),
            $"M8-C23, pas à deux ripostes : clic non exécuté et signalé, « {EventLines()[1]} », marques dans l'ordre du moteur, une seule entrée aux journaux");
        CheckExchange("après un pas à deux ripostes", [], answered.Shots);
        for (int zoom = 0; zoom < 4; zoom++)
        {
            Wheel(root, scene.BoardArea.GetCenter(), MouseButton.WheelUp);
        }

        await settle("t4a-clic-zoom");
        CheckExchange("même échange, vue agrandie", [], answered.Shots);
        for (int zoom = 0; zoom < 4; zoom++)
        {
            Wheel(root, scene.BoardArea.GetCenter(), MouseButton.WheelDown);
        }

        await CombatWithAsync("touche", p3);
        walk = await WalkAsync("touche", p3, new GridPosition(0, 5));
        answered = walk.Steps[^1].Ripostes;
        UnitActionResult kneel = BattleRules.ChangePosture(walk.State, p3, Posture.Kneeling);
        journal = scene.Journal.Count;
        PressKey(root, Key.G, Key.G);
        await settle("t4a-touche-pendant-relecture");
        check(kneel.Accepted && !scene.Replaying && scene.LastResult == kneel.Message && SameView(kneel.State)
            && scene.Journal.Skip(journal).SequenceEqual([walk.Message, kneel.Message]) && Drawn(scene).SequenceEqual(MarksOf(kneel.Ripostes.Shots))
            && scene.CombatLog.SequenceEqual([.. answered.Lines, .. kneel.Ripostes.Lines]),
            $"M8-C23, pas à deux ripostes : touche G exécutée une seule fois après la relecture ({scene.LastResult})");

        // Changement de posture suivi d'une riposte.
        await CombatWithAsync("posture", p3);
        UnitActionResult posture = BattleRules.ChangePosture(scene.State, p3, Posture.Kneeling);
        PressKey(root, Key.G, Key.G);
        await settle("t4a-posture");
        CheckAction("posture de P3", posture, 1);

        // P4 se lève, tire et se rabaisse derrière sa caisse : ripostes aux deux premières actions, aucune à la dernière.
        await CombatWithAsync("p4", p4);
        UnitActionResult stand = BattleRules.ChangePosture(scene.State, p4, Posture.Standing);
        PressKey(root, Key.D, Key.D);
        await settle("t4a-p4-debout");
        CheckAction("P4 se lève", stand, 2);
        ShotResult fired = BattleRules.OrderShot(scene.State, p4, h3, FireMode.Snap);
        int log = scene.CombatLog.Count;
        PressKey(root, Key.I, Key.I);
        await settle("t4a-p4-mode-tir");
        KnownUnit aimed = scene.View.Units.First(unit => unit.Id == h3);
        Click(root, PointOnVolume(scene, aimed, aimed.HeightMm, point => scene.TargetAt(point).Unit?.Id == h3 && scene.BoardArea.HasPoint(point)) ?? away);
        await settle("t4a-p4-tir");
        check(fired is { Accepted: true, Ripostes.Shots.Count: 2 } && scene.LastShot?.Message == fired.Message && SameView(fired.State)
            && Drawn(scene).SequenceEqual([(p4, h3, fired.Hit ? ShotKind.Hit : ShotKind.Miss, BattleBoard.PlayerColor), .. MarksOf(fired.Ripostes.Shots)])
            && scene.CombatLog.Skip(log).SequenceEqual(fired.Lines) && scene.JournalEntries[^1].SequenceEqual(fired.Lines)
            && EventLines()[0] == $"Tir de P4 sur H3, {(fired.Hit ? $"touché : {fired.Damage}" : "manqué")} ; ripostes de H3, H4."
            && EventLines().Skip(1).Take(fired.Lines.Count).SequenceEqual(fired.Lines),
            $"T4a, P4 tire : marque du tir puis des ripostes, titre « {EventLines()[0]} », lignes du moteur au bandeau et aux journaux ({string.Join(" | ", fired.Lines)})");
        CheckExchange("après le tir de P4", [$"1. Tir P4 → H3, {(fired.Hit ? $"touché : {fired.Damage}" : "manqué")}"], fired.Ripostes.Shots);
        var crossed = scene.ShotsDrawn.Where(drawn => drawn.Shooter == h3 || drawn.Target == h3).ToList();
        check(crossed.Count == 2 && crossed[0].From.DistanceTo(crossed[1].To) > 3f && crossed[0].To.DistanceTo(crossed[1].From) > 3f,
            "T4a, P4 tire : le trait du tir et celui de sa riposte sont peints côte à côte, aucun ne couvre l'autre");
        CheckNoAdverseChance("après le tir de P4");
        UnitActionResult crouch = BattleRules.ChangePosture(scene.State, p4, Posture.Kneeling);
        PressKey(root, Key.G, Key.G);
        await settle("t4a-p4-a-genou");
        CheckAction("P4 se rabaisse", crouch, 0);

        // Phase Hostile : tirs Hostiles et ripostes de P3 entrelacés.
        BattleProgress end = BattleRules.EndPlayerPhase(scene.State);
        log = scene.CombatLog.Count;
        PressKey(root, Key.T, Key.T);
        await settle("t4a-phase-hostile");
        string[] messages = [.. end.Shots.Select(shot => shot.Message)];
        int hostile = end.Shots.Count(shot => shot.Shooter.Value[0] == 'H');
        int soldiers = end.Shots.Count - hostile;
        int begin = scene.Journal.ToList().IndexOf("Tour 1 — phase Hostile : début.");
        check(hostile == 2 && soldiers == 2 && EventLines()[0] == "Phase Hostile : 2 tirs sur vos soldats, 2 ripostes de vos soldats."
            && scene.LastResult == $"{end.Message} {EventLines()[0]}" && EventLines().Skip(1).Take(messages.Length).SequenceEqual(messages)
            && begin >= 0 && scene.Journal.Skip(begin + 1).Take(messages.Length).SequenceEqual(messages) && scene.CombatLog.Skip(log).SequenceEqual(messages)
            && Drawn(scene).SequenceEqual(MarksOf(end.Shots)),
            $"T4a, phase Hostile : « {EventLines()[0]} », ordre de résolution au bandeau, aux journaux et sur le plateau, couleur du camp de chaque tireur ({string.Join(" | ", messages)})");
        check(end.Shots.All(shot => shot.Chance.HasValue == (shot.Shooter.Value[0] == 'P'))
            && end.Shots.Where(shot => shot.Chance.HasValue).All(shot => scene.CombatPanelText.Contains($"{shot.Shooter} tire sur {shot.Target} (chance {shot.Chance} %)", StringComparison.Ordinal)),
            "T4a, phase Hostile : le journal des tirs donne la chance des ripostes du Joueur");
        CheckExchange("après la phase Hostile", [], end.Shots);
        CheckNoAdverseChance("après la phase Hostile");

        // Marcheur tué par une riposte au deuxième pas : rien n'en est annoncé pendant le premier.
        await SmallAsync("mort", Seeded(seed => RiposteBattle(seed), begun =>
            BattleRules.OrderWalk(begun, p1, new GridPosition(2, 3)) is { Steps.Count: 2, State.Status: BattleStatus.Ended }));
        walk = await WalkAsync("mort", p1, new GridPosition(2, 3));
        answered = walk.Steps[^1].Ripostes;
        await settle("t4a-mort-pas-1");
        string[] announced = [.. UiTexts(scene).Where(text => text != scene.LastResult && Regex.IsMatch(text, "riposte|est mort|défaite|terminée|: mort", RegexOptions.IgnoreCase))];
        check(answered.Outcome == BattleOutcome.Defeat && walk.Steps[0].Ripostes.Shots.Count == 0 && scene.Replaying && scene.ReplayStep == 0
            && announced.Length == 0 && scene.MessageText.EndsWith("relecture pas à pas.", StringComparison.Ordinal) && scene.OutcomeText.Length == 0 && scene.TurnText == "Tour 1 — Phase du Joueur" && scene.ShotsDrawn.Count == 0
            && scene.CombatLog.Count == 0 && scene.CombatPanelText.Contains("P1 : PV 1 / 30", StringComparison.Ordinal)
            && scene.HudText.Contains("Statut : en attente des ordres du Joueur", StringComparison.Ordinal),
            $"T4a, marcheur tué au pas 2 : au pas 1, ni riposte, ni mort, ni issue annoncées, panneau de débogage compris ({string.Join(" | ", announced)})");
        scene.AdvanceReplay();
        await settle("t4a-mort-pas-2");
        check(scene.Replaying && scene.ReplayStep == 1 && Drawn(scene).SequenceEqual(MarksOf(answered.Shots)) && answered.Shots[^1].Killed
            && EventLines().Contains($"Pas 2 — {answered.Lines[0]}") && scene.CombatPanelText.Contains("P1 : mort", StringComparison.Ordinal)
            && scene.CombatLog.Count == 0 && scene.OutcomeText.Length == 0,
            $"T4a, marcheur tué au pas 2 : à ce pas, marque mortelle, corps et ligne au bandeau ({answered.Lines[0]})");
        scene.AdvanceReplay();
        await settle("t4a-mort-fin");
        check(!scene.Replaying && scene.Selected is null && Drawn(scene).SequenceEqual(MarksOf(answered.Shots)) && scene.CombatLog.SequenceEqual(answered.Lines)
            && scene.OutcomeText == $"DÉFAITE\n{BattleRules.OutcomeMessage(BattleOutcome.Defeat)}" && scene.TurnText.Contains("défaite", StringComparison.Ordinal)
            && EventLines()[0] == "Marche de P1 interrompue au pas 2 sur 3 : riposte de H1." && !EventLines().Any(line => line.StartsWith("Ressources restantes", StringComparison.Ordinal)),
            $"T4a, marcheur tué au pas 2 : après la relecture, défaite annoncée, marcheur désélectionné, « {EventLines()[0]} »");

        // Victoire par la riposte d'un soldat pendant la phase Hostile.
        await SmallAsync("victoire", Seeded(seed => SmallBattle(true, seed), begun => BattleRules.EndPlayerPhase(begun).State.Outcome == BattleOutcome.Victory));
        end = BattleRules.EndPlayerPhase(scene.State);
        PressKey(root, Key.T, Key.T);
        await settle("t4a-victoire");
        check(end.Shots[^1] is { IsRiposte: true, Killed: true } && end.Shots[^1].Target == h1 && Drawn(scene).SequenceEqual(MarksOf(end.Shots)) && scene.Selected is null
            && scene.OutcomeText == $"VICTOIRE\n{BattleRules.OutcomeMessage(BattleOutcome.Victory)}" && scene.CombatLog[^2] == end.Shots[^1].Message
            && scene.CombatLog[^1] == BattleRules.OutcomeMessage(BattleOutcome.Victory),
            $"T4a, victoire par la riposte de P1 pendant la phase Hostile : riposte puis issue au journal des tirs ({end.Shots[^1].Message})");
        CheckNoAdverseChance("après la victoire");

        PressKey(root, Key.Escape, Key.Escape);
        await settle("t4a-touche-echap");
        check(tree.CurrentScene is PrototypeScene { Scenario: 1 }, $"touche Échap après les contrôles des ripostes : retour au prototype ({tree.CurrentScene?.Name ?? "aucune scène"})");
        GD.Print($"SMOKE INFO : contrôles du LOT-1W-T4a, durée totale {watch.Elapsed.TotalSeconds:0.0} s");
        return;

        // Scénario de combat rechargé par la touche A, soldat sélectionné par un clic.
        async Task CombatWithAsync(string name, UnitId soldier)
        {
            Move(root, away);
            PressKey(root, Key.A, Key.Q);
            await settle($"t4a-{name}-touche-a");
            Click(root, Aim(scene, scene.View.Units.First(unit => unit.Id == soldier).Position));
            await settle($"t4a-{name}-selection");
        }

        async Task SmallAsync(string name, BattleScenario data)
        {
            Move(root, away);
            scene.LoadScenario(data, BattleScenarios.Combat, $"Petite bataille de test ({name}).");
            await settle($"t4a-{name}-chargement");
            Click(root, Aim(scene, scene.View.Units.First(unit => unit.Id == p1).Position));
            await settle($"t4a-{name}-selection");
        }

        // Ordre de marche par un clic, relecture arrêtée sur son premier pas ; rend le résultat du moteur sur l'état d'avant.
        async Task<WalkResult> WalkAsync(string name, UnitId walker, GridPosition destination)
        {
            WalkResult expected = BattleRules.OrderWalk(scene.State, walker, destination);
            Click(root, Aim(scene, destination));
            await settle($"t4a-{name}-relecture");
            return expected;
        }

        // Première graine dont la bataille commencée satisfait la condition, jugée par le moteur.
        static BattleScenario Seeded(Func<ulong, BattleScenario> build, Func<BattleState, bool> wanted)
        {
            for (ulong seed = 1; seed <= 400; seed++)
            {
                BattleScenario candidate = build(seed);
                if (wanted(BattleRules.Begin(BattleRules.Create(candidate).State!).State))
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException("Aucune graine de la petite bataille de test ne convient en 400 essais.");
        }

        void CheckAction(string name, UnitActionResult expected, int ripostes)
        {
            check(expected.Accepted && expected.Ripostes.Shots.Count == ripostes && scene.LastResult == expected.Message && SameView(expected.State)
                && Drawn(scene).SequenceEqual(MarksOf(expected.Ripostes.Shots)) && scene.JournalEntries[^1].SequenceEqual(expected.Lines)
                && scene.CombatLog.TakeLast(expected.Ripostes.Lines.Count).SequenceEqual(expected.Ripostes.Lines)
                && expected.Ripostes.Lines.All(line => EventLines().Contains(line))
                && EventLines()[0].EndsWith(RiposteTitle(expected.Ripostes), StringComparison.Ordinal),
                $"T4a, {name} : {ripostes} riposte(s), marques, bandeau et journaux comme le moteur ({string.Join(" | ", expected.Lines)})");
            CheckExchange($"après « {name} »", [], expected.Ripostes.Shots);
            CheckNoAdverseChance($"après « {name} »");
        }

        static string RiposteTitle(RiposteOutcome ripostes) => ripostes.Shots.Count == 0
            ? string.Empty
            : $" ; {(ripostes.Shots.Count > 1 ? "ripostes" : "riposte")} de {string.Join(", ", ripostes.Shots.Select(shot => shot.Shooter))}.";

        // Échange restitué sur le plateau : numéros dans l'ordre, tirets pour les seules ripostes, pastilles distinctes, un cartouche
        // par cible, dans la surface du plateau, sans recouvrement, dont les lignes sont celles des tirs reçus.
        void CheckExchange(string when, string[] order, IReadOnlyList<ShotReport> shots)
        {
            string[] expected = [.. order, .. CardLines(shots, order.Length + 1)];
            var drawn = scene.ShotsDrawn;
            var cards = scene.ShotCardsDrawn;
            string[] painted = [.. cards.SelectMany(card => card.Text.Split('\n')).OrderBy(line => int.Parse(line[..line.IndexOf('.')], CultureInfo.InvariantCulture))];
            bool apart = drawn.All(shot => drawn.All(other => other.Rank == shot.Rank || other.Badge.DistanceTo(shot.Badge) >= 24f))
                && cards.All(card => cards.All(other => other.Target == card.Target || !other.Box.Intersects(card.Box)))
                && cards.All(card => card.Box.Position.Y >= scene.MessageRect.End.Y);
            check(painted.SequenceEqual(expected) && drawn.Select(shot => shot.Rank).SequenceEqual(Enumerable.Range(1, expected.Length))
                && drawn.All(shot => shot.Dashed == expected[shot.Rank - 1].Contains("Riposte", StringComparison.Ordinal))
                && cards.All(card => scene.BoardArea.Encloses(card.Box) && card.Text.Split('\n').All(line => line.Contains($" → {card.Target},", StringComparison.Ordinal)))
                && apart && !painted.Any(line => line.Contains('%')),
                $"T4a-R1, {when} : tirs numérotés dans l'ordre, tir et ripostes distingués, tireur et cible nommés, sans pourcentage ({string.Join(" | ", painted)})");
        }

        // Aucune phrase de l'interface ni des journaux où un Hostile tire ne contient de pourcentage.
        void CheckNoAdverseChance(string when)
        {
            string[] texts = [.. UiTexts(scene), .. scene.Journal, .. scene.CombatLog];
            string[] leaks = [.. texts.SelectMany(text => Regex.Matches(text, @"H\d+ tire sur [^.\n]*%").Select(match => match.Value))];
            check(leaks.Length == 0 && texts.Any(text => Regex.IsMatch(text, @"[HP]\d+ tire sur ")), $"T4a, {when} : aucune chance d'un tir adverse affichée ({string.Join(" | ", leaks)})");
        }

        string[] EventLines() => scene.EventsText.Split('\n');

        bool SameView(BattleState expected) =>
            scene.State.ViewOf(Side.Player).Units.SequenceEqual(expected.ViewOf(Side.Player).Units, KnownUnitComparer.Instance);
    }

    /// <summary>
    /// Petite bataille de test d'un marcheur tué (données, au sens d'A-10.4) : P1, un point de vie, en (2,0), caché de H1 par deux
    /// cases bloquées ; sa marche vers (2,3) l'expose à H1, en (6,2) face à l'ouest et connu par déclaration, au deuxième pas.
    /// </summary>
    private static BattleScenario RiposteBattle(ulong seed)
    {
        BattleScenario small = SmallBattle(false, seed);
        return small with
        {
            Map = new TacticalMapBuilder(8, 5, 1500m).Block(new GridPosition(3, 0)).Block(new GridPosition(3, 1)).Build(),
            Units =
            [
                small.Units[0] with { Position = new GridPosition(2, 0) },
                small.Units[1] with { Position = new GridPosition(6, 2) },
            ],
        };
    }

    /// <summary>
    /// Petite bataille de test de la mémoire (données, au sens d'A-10.4) : carte nue de 8 × 5 cases ; P1 en (4,2) voit H1 en (6,2),
    /// qui lui tourne le dos ; aucune connaissance déclarée. La marche de P1 vers l'ouest lui fait perdre H1 de vue.
    /// </summary>
    private static BattleScenario MemoryBattle()
    {
        BattleScenario small = SmallBattle(true, 1);
        return small with
        {
            Units =
            [
                small.Units[0] with { Position = new GridPosition(4, 2) },
                small.Units[1] with { Position = new GridPosition(6, 2), Orientation = Direction.E },
            ],
            DeclaredKnowledge = [],
        };
    }

    /// <summary>
    /// Petite bataille de test du contrôle de l'issue (données, au sens d'A-10.4) : une carte de 8 × 5 cases, P1 (Joueur) et H1
    /// (Hostile) face à face à trois cases d'écart, chacun connaissant l'autre. Victoire : H1 n'a qu'un point de vie ; défaite :
    /// c'est P1, et H1 a une Dextérité de 6. Graine <paramref name="seed"/> de la bataille.
    /// </summary>
    private static BattleScenario SmallBattle(bool victory, ulong seed)
    {
        TacticalMap map = new TacticalMapBuilder(8, 5, 1500m).Build();
        UnitProfile profile = CombatScenario.Infantry;
        BattleUnitSetup Unit(string id, Side side, int column, Direction face, int dexterity, int hitPoints) =>
            new(new UnitId(id), side, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(column, 2), face, profile.ShapeOf(Posture.Standing).Body,
                new UnitResources(60, 60, 100, 20, 60, 100), profile,
                new Combatant(dexterity, 3, hitPoints, Weapon.ServiceRifle.MagazineCapacity, [Weapon.ServiceRifle.MagazineCapacity]));
        return new BattleScenario(
            map,
            [
                Unit("P1", Side.Player, 2, Direction.E, 6, victory ? 30 : 1),
                Unit("H1", Side.Hostile, 5, Direction.W, victory ? 2 : 6, victory ? 1 : 30),
            ],
            new SideRelations("non décidée", "non décidée", "non décidée"),
            [new DeclaredKnowledge(Side.Player, new UnitId("H1")), new DeclaredKnowledge(Side.Hostile, new UnitId("P1"))],
            [],
            MovementRules.Initial,
            new CombatSettings(CombatTables.Experimental, seed));
    }

    /// <summary>
    /// Non-fuite (M6-C16) : aucune unité adverse que le Joueur ne connaît pas n'est nommée dans l'interface, et aucun texte du panneau
    /// de combat qui nomme un Hostile ne donne de points de vie : le moteur ne donne ni santé ni munitions d'un autre camp.
    /// </summary>
    private static void CheckNoLeak(BattleScene scene, BattleScenario data, Action<bool, string> check, string when)
    {
        HashSet<UnitId> known = [.. scene.State.ViewOf(Side.Player).Units.Select(unit => unit.Id)];
        UnitId[] unknown = [.. data.Units.Where(unit => unit.Side != Side.Player && !known.Contains(unit.Id)).Select(unit => unit.Id)];
        string[] texts = [.. UiTexts(scene)];
        string[] named = [.. unknown.Where(id => texts.Any(text => Names(text, id.Value))).Select(id => id.Value)];
        // Seules des lignes qui parlent de soldats du Joueur donnent des points de vie : « PV » en tête d'une ligne d'un soldat ou
        // du soldat sélectionné, « points de vie » dans un tir dont la cible est un soldat du Joueur.
        HashSet<string> own = [.. scene.View.Units.Where(unit => unit.Side == Side.Player).Select(unit => unit.Id.Value)];
        bool OwnTarget(string line) => Regex.Match(line, @"tire sur (\w+)") is { Success: true } match && own.Contains(match.Groups[1].Value);
        string[] health =
        [
            .. scene.CombatPanelText.Split('\n').Where(line =>
                (line.Contains("PV", StringComparison.Ordinal) && !line.StartsWith("PV ", StringComparison.Ordinal)
                    && !own.Any(id => Regex.IsMatch(line, $@"^[> ]*{id} : PV ")))
                || (line.Contains("points de vie", StringComparison.Ordinal) && !OwnTarget(line))),
        ];
        check(named.Length == 0 && health.Length == 0 && scene.View.Units.Where(unit => unit.Side != Side.Player).All(unit => unit.Combat is null),
            $"non-fuite {when} : {unknown.Length} unité(s) adverse(s) inconnue(s) du Joueur, aucune nommée dans l'interface ({string.Join(", ", named)}) ; aucune santé ni donnée de combat d'une unité adverse ({health.Length} ligne(s) en cause{string.Concat(health.Select(line => " : " + line))})");
    }

    /// <summary>
    /// Relevé des unités couchées peintes (<see cref="LyingSurvey"/>) pris depuis sa dernière vérification, à la fin de
    /// <see cref="LyingOverhangAsync"/> : les images de <see cref="LinesAsync"/>, <see cref="AnchorAsync"/> et
    /// <see cref="LyingAtCrateAsync"/>, qu'aucun contrôle ne vérifiait (consolidation de l'ancrage du couché). Mêmes
    /// critères que les vérifications existantes, jugés par le relevé lui-même à chaque image : vue, forme, emprise
    /// autour du centre du volume du moteur, figure, hauteurs peinte et de ciblage, tête. Attendus : des couchés
    /// relevés, aucun écart.
    /// </summary>
    private static void CheckLyingSinceMark(LyingSurvey survey, Action<bool, string> check)
    {
        int[] keys = survey.KeysSinceMark();
        (int Key, LyingSurvey.Tally Taken)[] since = [.. keys.Select(key => (key, survey.SinceMark(key)))];
        int frames = since.Sum(entry => entry.Taken.Frames);
        int lying = since.Sum(entry => entry.Taken.Seen.Values.Sum());
        string[] faults = [.. since.SelectMany(entry => entry.Taken.Faults.Concat(entry.Taken.HeadFaults))];
        static string Of(int count, string word) => $"{count} {word}{(count > 1 ? "s" : string.Empty)}";
        string Detail((int Key, LyingSurvey.Tally Taken) entry) =>
            $"touche {entry.Key} : {Of(entry.Taken.Frames, "image")}, "
            + (entry.Taken.Seen.Count == 0
                ? "aucun couché"
                : string.Join(", ", entry.Taken.Seen.Select(pair => $"{pair.Key} ×{pair.Value}")))
            + $", {Of(entry.Taken.Faults.Count + entry.Taken.HeadFaults.Count, "écart")}";
        check(lying > 0 && faults.Length == 0,
            "unités couchées peintes relevées depuis la dernière vérification du relevé (fin de LyingOverhangAsync ; "
            + $"images de LinesAsync, AnchorAsync et LyingAtCrateAsync) : {Of(frames, "image")}, "
            + $"{Of(lying, "relevé")} de couchés, touches {string.Join(", ", keys)} ; "
            + $"{string.Join(" ; ", since.Select(Detail))} ; au total {Of(faults.Length, "écart")} ; "
            + "attendus : des couchés relevés et aucun écart, aux critères du relevé (vue, forme, emprise autour du "
            + "centre du volume du moteur, figure, hauteurs peinte et de ciblage, tête)"
            + (faults.Length == 0 ? string.Empty : $" ({string.Join(" ; ", faults.Take(5))})"));
    }

    /// <summary>Coût d'une action tel que la rangée d'actions l'écrit, attendu en clair : « 4 TU », l'énergie si elle n'est pas nulle.</summary>
    private static string CostText(StepCost cost) => cost.Energy == 0 ? $"{cost.Tu} TU" : $"{cost.Tu} TU, {cost.Energy} én.";

    /// <summary>
    /// Direction au sol d'une orientation, attendue en clair (x vers l'est, y vers le sud, vecteur unité) : nord (0, −1),
    /// nord-est (√½, −√½), est (1, 0), et ainsi de suite.
    /// </summary>
    private static Vector2 Heading(Direction orientation)
    {
        const float d = 0.70710678f;
        return orientation switch
        {
            Direction.N => new Vector2(0f, -1f),
            Direction.NE => new Vector2(d, -d),
            Direction.E => new Vector2(1f, 0f),
            Direction.SE => new Vector2(d, d),
            Direction.S => new Vector2(0f, 1f),
            Direction.SW => new Vector2(-d, d),
            Direction.W => new Vector2(-1f, 0f),
            _ => new Vector2(-d, -d),
        };
    }

    /// <summary>Une direction mesurée au dessin (vecteur unité) est celle de l'orientation attendue, à 0,001 près.</summary>
    private static bool Faces(Vector2 measured, Direction orientation) => measured.DistanceTo(Heading(orientation)) < 0.001f;

    /// <summary>Le champ de vision peint a pour axe la direction de l'orientation attendue.</summary>
    private static bool FieldOfViewFaces(BattleScene scene, Direction orientation) =>
        scene.FieldOfViewDrawn is { } fov && Faces(fov.Axis, orientation);

    // Opacités de peinture d'une unité, attendues telles que le plateau les fixe (POLITIQUE_TRANSPARENT de Kowlting :
    // ALPHA_MUR_ATTENUE et ALPHA_TRAIT_MUR_ATTENUE, pour les faces et les traits), écrites ici en clair, sans relire le
    // code testé.
    private const float MaskedFaceAlpha = 0.32f;
    private const float MaskedLineAlpha = 0.55f;
    private const float OpaqueAlpha = 1f;

    /// <summary>Losange au sol d'une case, à l'écran : projection de ses quatre coins.</summary>
    private static Vector2[] GroundDiamond(BattleScene scene, GridPosition cell)
    {
        float width = scene.Projection.CellWidthMm;
        return
        [
            .. new Vector2[]
            {
                new(cell.Column * width, cell.Row * width), new((cell.Column + 1) * width, cell.Row * width),
                new((cell.Column + 1) * width, (cell.Row + 1) * width), new(cell.Column * width, (cell.Row + 1) * width),
            }.Select(corner => scene.Projection.Project(corner)),
        ];
    }

    /// <summary>Étendue horizontale qu'aurait le texte <paramref name="text"/> dans une étiquette centrée (comme <see cref="TextSpan"/>).</summary>
    private static (float Left, float Right) TextSpanOf(Label label, string text)
    {
        Font font = label.GetThemeFont("font");
        int size = label.GetThemeFontSize("font_size");
        float width = font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X;
        float center = label.GetGlobalRect().GetCenter().X;
        return (center - (width / 2f), center + (width / 2f));
    }

    /// <summary>Appui ou relâche de la touche Alt (gauche), éventuellement en écho de la répétition automatique.</summary>
    private static void PushAlt(Viewport root, bool pressed, bool echo = false) =>
        root.PushInput(new InputEventKey { Keycode = Key.Alt, PhysicalKeycode = Key.Alt, Pressed = pressed, Echo = echo, AltPressed = pressed });

    /// <summary>Mouvement de la souris, Alt dans ses modificateurs ou non.</summary>
    private static void MoveAlt(Viewport root, Vector2 position, bool alt) =>
        root.PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position, AltPressed = alt });

    /// <summary>Clic gauche, Alt tenue.</summary>
    private static void ClickAlt(Viewport root, Vector2 position)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Left,
                Pressed = pressed,
                Position = position,
                GlobalPosition = position,
                AltPressed = true,
            });
        }
    }

    /// <summary>Cran de molette, Alt tenue.</summary>
    private static void WheelAlt(Viewport root, Vector2 position, MouseButton button)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventMouseButton
            {
                ButtonIndex = button,
                Pressed = pressed,
                Factor = 1f,
                Position = position,
                GlobalPosition = position,
                AltPressed = true,
            });
        }
    }

    /// <summary>Touche donnée par son libellé et sa position, Alt tenue.</summary>
    private static void PressKeyAlt(Viewport root, Key key)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed, AltPressed = true });
        }
    }

    /// <summary>Zooms de la sonde du pointeur hésitant, en crans de molette : à l'orientation de départ, puis aux trois autres.</summary>
    private static readonly int[] ProbeZoomsAtStart = [0, 3];

    private static readonly int[] ProbeZooms = [0];

    /// <summary>Écart, en pixels, entre deux lignes du balayage géométrique.</summary>
    private const float GeometrySpacing = 48f;

    /// <summary>Teinte du curseur de Kowlting (COULEUR_CURSEUR), attendue au dessin du curseur.</summary>
    private static readonly Color CursorYellow = new(0.95f, 0.95f, 0.35f);

    /// <summary>Jaune pur du marqueur de sélection de Kowlting (COULEUR_MARQUEUR_DE_SELECTION), attendu au dessin de la sélection.</summary>
    private static readonly Color SelectionYellow = new(1f, 1f, 0f);

    /// <summary>Blanc des étiquettes d'unité non sélectionnée.</summary>
    private static readonly Color LabelWhite = new(1f, 1f, 1f);

    /// <summary>Fond du bouton du ciblage du terrain enfoncé : bleu des boutons de Kowlting (COULEUR_BOUTON).</summary>
    private static readonly Color TerrainPressedFill = new(0.30f, 0.45f, 0.60f);

    /// <summary>Fond du bouton du ciblage du terrain relâché : voile sombre de Kowlting (COULEUR_VOILE).</summary>
    private static readonly Color TerrainReleasedFill = new(0f, 0f, 0f, 0.55f);

    /// <summary>Bord du bouton du ciblage du terrain en mode normal : blanc.</summary>
    private static readonly Color TerrainIdleBorder = new(1f, 1f, 1f);

    /// <summary>
    /// Fond et bord du cadre que le bouton dessine dans son état courant (normal, survolé, enfoncé, enfoncé et survolé),
    /// relevés dans son thème, ou <c>null</c> si ce cadre n'est pas un aplat.
    /// </summary>
    private static (Color Fill, Color Border)? TerrainButtonFrame(Button button)
    {
        string state = button.GetDrawMode() switch
        {
            BaseButton.DrawMode.Pressed => "pressed",
            BaseButton.DrawMode.Hover => "hover",
            BaseButton.DrawMode.HoverPressed => "hover_pressed",
            BaseButton.DrawMode.Disabled => "disabled",
            _ => "normal",
        };
        return button.GetThemeStylebox(state) is StyleBoxFlat frame ? (frame.BgColor, frame.BorderColor) : null;
    }

    /// <summary>Aspect du bouton du ciblage du terrain, en mots : fond, bord.</summary>
    private static string TerrainButtonLook(Button button)
    {
        if (TerrainButtonFrame(button) is not (Color fill, Color border))
        {
            return "cadre inattendu";
        }

        string fillText = fill == TerrainPressedFill ? "fond bleu" : fill == TerrainReleasedFill ? "fond sombre" : $"fond {fill}";
        string borderText = border == CursorYellow ? "bord jaune clair" : border == TerrainIdleBorder ? "bord blanc" : $"bord {border}";
        return $"{fillText}, {borderText}";
    }

    // Marques du curseur au sol, attendues telles que le correctif ergonomique les fixe, écrites ici en clair comme les
    // teintes ci-dessus, sans relire les constantes du plateau : un voile rendu invisible (opacité nulle), un trait
    // aminci ou une encre changée font échouer le contrôle au lieu de le suivre.
    private const float CursorVeilOpacity = 0.42f;
    private const float CursorInkPixels = 7f;
    private const float CursorOutlinePixels = 3f;

    /// <summary>Encre du contour du curseur, la même que celle des cartouches et des traits du plateau.</summary>
    private static readonly Color CursorInk = new(0.03f, 0.03f, 0.04f);

    /// <summary>
    /// Le curseur réellement peint au sol est-il celui de la case ? Trois marques, relevées dans la routine de dessin qui
    /// les peint : le voile, polygone rempli de la teinte du curseur à l'opacité <see cref="CursorVeilOpacity"/>, puis le
    /// contour d'encre (<see cref="CursorInkPixels"/> px) et le contour de la teinte du curseur
    /// (<see cref="CursorOutlinePixels"/> px) ; chacune sur le losange au sol de la case, calculé ici par la projection de
    /// ses quatre coins, à 0,5 px près.
    /// </summary>
    private static bool CursorPainted(BattleScene scene, GridPosition cell) => CursorPaintedOn(scene, [cell]);

    /// <summary>
    /// Le curseur réellement peint au sol met-il en évidence exactement ces cases, dans cet ordre (ancrage du couché : la
    /// case ciblée, puis la case arrière du couché qu'elle désigne) ? Trois marques par case, comme
    /// <see cref="CursorPainted"/> pour une seule : les voiles de toutes les cases d'abord, puis leurs contours d'encre,
    /// puis leurs contours de la teinte du curseur, chacune sur le losange au sol de sa case, à 0,5 px près.
    /// </summary>
    private static bool CursorPaintedOn(BattleScene scene, IReadOnlyList<GridPosition> cells)
    {
        float width = scene.Projection.CellWidthMm;
        Vector2[] Diamond(GridPosition cell) =>
        [
            .. new Vector2[]
            {
                new(cell.Column * width, cell.Row * width), new((cell.Column + 1) * width, cell.Row * width),
                new((cell.Column + 1) * width, (cell.Row + 1) * width), new(cell.Column * width, (cell.Row + 1) * width),
            }.Select(corner => scene.Projection.Project(corner)),
        ];
        bool OnDiamond((Vector2[] Polygon, Color Color, float Width) mark, GridPosition cell)
        {
            Vector2[] diamond = Diamond(cell);
            return mark.Polygon.Length == diamond.Length && diamond.All(corner => mark.Polygon.Any(point => point.DistanceTo(corner) <= 0.5f));
        }

        IReadOnlyList<(Vector2[] Polygon, Color Color, float Width)> marks = scene.CursorMarks;
        int count = cells.Count;
        return count > 0 && marks.Count == 3 * count && Enumerable.Range(0, count).All(index =>
            marks[index].Width == 0f && marks[index].Color == (CursorYellow with { A = CursorVeilOpacity }) && OnDiamond(marks[index], cells[index])
            && marks[count + index].Width == CursorInkPixels && marks[count + index].Color == CursorInk && OnDiamond(marks[count + index], cells[index])
            && marks[(2 * count) + index].Width == CursorOutlinePixels && marks[(2 * count) + index].Color == CursorYellow
            && OnDiamond(marks[(2 * count) + index], cells[index]));
    }

    /// <summary>
    /// Mêmes cases, dans un ordre quelconque : les boîtes du cadre de sélection sont relevées dans l'ordre où elles sont
    /// peintes, de l'arrière vers l'avant, qui dépend de l'orientation et de la rotation de la vue.
    /// </summary>
    private static bool SameCells(IReadOnlyCollection<GridPosition> painted, IReadOnlyCollection<GridPosition> expected) =>
        painted.Count == expected.Count && expected.All(painted.Contains);

    /// <summary>Cases, dans l'ordre, par exemple « (2,5) (2,6) », ou « aucune ».</summary>
    private static string CellsText(IReadOnlyCollection<GridPosition> cells) => cells.Count == 0 ? "aucune" : string.Join(" ", cells);

    /// <summary>
    /// Niveau d'une cible dans la règle à trois niveaux (décision M2, option B), recalculé ici à partir de la règle écrite,
    /// sans passer par le plateau : 2 pour un soldat du Joueur ni mort ni inconscient, 1 pour toute autre unité dessinée,
    /// corps compris, 0 pour le sol (<paramref name="unit"/> nulle).
    /// </summary>
    private static int RuleLevel(KnownUnit? unit) =>
        unit is null ? 0 : unit.Side == Side.Player && unit.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious) ? 2 : 1;

    /// <summary>
    /// Survol en un point, jugé contre la règle à trois niveaux au point même. <c>Shown</c> : case montrée. <c>Rule</c> et
    /// <c>RuleUnit</c> : case de la règle au point même, et unité dont la silhouette la retient (<c>null</c> sur le sol nu
    /// ou hors de la carte). <c>Near</c> : la case montrée est celle de la règle au point même, ou à
    /// <see cref="BattleBoard.RetentionPixels"/> px au plus, dans huit directions, comme la tolérance. <c>Inverted</c> : la
    /// case montrée n'est pas celle de la règle au point même, et tous les points à <see cref="BattleBoard.RetentionPixels"/>
    /// px qui la donnent la donnent avec un niveau inférieur à celui de la cible au point même. <c>Holder</c> : unité qui
    /// retient la case montrée, au point même ou au point de plus haut niveau parmi ceux de la tolérance (<c>null</c> pour
    /// le sol).
    /// </summary>
    private readonly record struct HoverVerdict(GridPosition? Shown, GridPosition? Rule, KnownUnit? RuleUnit, bool Near, bool Inverted, KnownUnit? Holder)
    {
        /// <summary>La case montrée est celle de la règle au point même.</summary>
        internal bool Exact => Shown == Rule;

        /// <summary>Une silhouette contient le point : la tolérance ne s'y applique pas.</summary>
        internal bool OnSilhouette => RuleUnit is not null;

        /// <summary>
        /// Survol fidèle à la règle : sur une silhouette, exactement la règle au point même ; ailleurs (sol nu, hors de la
        /// carte), la règle au point même ou à <see cref="BattleBoard.RetentionPixels"/> px au plus, sans inversion de niveau.
        /// </summary>
        internal bool Faithful => Exact || (!OnSilhouette && Near && !Inverted);
    }

    /// <summary>Juge le survol <paramref name="shown"/> au point <paramref name="point"/> (voir <see cref="HoverVerdict"/>).</summary>
    private static HoverVerdict Judge(BattleScene scene, Vector2 point, GridPosition? shown)
    {
        (GridPosition? rule, KnownUnit? ruleUnit) = scene.TargetAt(point);
        if (shown == rule)
        {
            return new HoverVerdict(shown, rule, ruleUnit, true, false, ruleUnit);
        }

        int best = -1;
        KnownUnit? holder = null;
        for (int index = 0; shown is not null && index < 8; index++)
        {
            (GridPosition? cell, KnownUnit? unit) = scene.TargetAt(point + RetentionOffset(index));
            if (cell == shown && RuleLevel(unit) > best)
            {
                best = RuleLevel(unit);
                holder = unit;
            }
        }

        return new HoverVerdict(shown, rule, ruleUnit, best >= 0, best >= 0 && best < RuleLevel(ruleUnit), holder);
    }

    /// <summary>Un des huit points essayés par la tolérance : direction <paramref name="index"/>, à <see cref="BattleBoard.RetentionPixels"/> px.</summary>
    private static Vector2 RetentionOffset(int index) => Vector2.FromAngle(index * Mathf.Tau / 8f) * BattleBoard.RetentionPixels;

    /// <summary>
    /// Rupture de la tolérance : au-dessus du sol nu, la case montrée change alors que la règle donne encore la case
    /// montrée juste avant (<paramref name="previous"/>) en l'un des huit points à <see cref="BattleBoard.RetentionPixels"/>
    /// px du pointeur. Le pointeur ne s'est déplacé que de quelques pixels depuis la lecture précédente.
    /// </summary>
    private static bool ToleranceBroken(BattleScene scene, Vector2 point, GridPosition? previous, HoverVerdict verdict) =>
        previous is GridPosition before && verdict.Shown != before && !verdict.OnSilhouette
        && Enumerable.Range(0, 8).Any(index => scene.TargetAt(point + RetentionOffset(index)).Cell == before);

    /// <summary>
    /// Bord horizontal d'une silhouette : <c>Outside</c>, premier point hors d'elle, et <c>Inside</c>, 1 px en deçà, dans
    /// la silhouette ; <c>Sign</c>, côté du bord (-1 à gauche, 1 à droite) ; <c>Cell</c> et <c>Holder</c>, cible de la règle
    /// en <c>Outside</c> et sur les 8 px au-delà.
    /// </summary>
    private sealed record Rim(Vector2 Outside, Vector2 Inside, float Sign, GridPosition? Cell, KnownUnit? Holder);

    /// <summary>
    /// Bord de la silhouette de <paramref name="unit"/>, cherché horizontalement depuis son axe (au centre de son volume,
    /// <see cref="BodyCenterOf"/>), de 0,2 à 0,8 de sa hauteur, des deux côtés : le premier dont la cible de la règle, la
    /// même du bord à 8 px au-delà, satisfait <paramref name="accepts"/> (case, unité qui la retient).
    /// </summary>
    private static Rim? RimOf(BattleScene scene, KnownUnit unit, Func<GridPosition?, KnownUnit?, bool> accepts)
    {
        Vector2 ground = BodyCenterOf(scene, unit);
        foreach (float share in new[] { 0.2f, 0.35f, 0.5f, 0.65f, 0.8f })
        {
            Vector2 torso = scene.Projection.Project(ground, unit.HeightMm * share);
            if (scene.PickAt(torso) != unit.Position)
            {
                continue;
            }

            foreach (float side in new[] { -1f, 1f })
            {
                int rim = Enumerable.Range(1, 600).FirstOrDefault(step => scene.PickAt(torso + new Vector2(side * step, 0f)) != unit.Position);
                if (rim == 0)
                {
                    continue;
                }

                Vector2 outside = torso + new Vector2(side * rim, 0f);
                (GridPosition? cell, KnownUnit? holder) = scene.TargetAt(outside);
                bool steady = Enumerable.Range(1, 8).All(beyond =>
                    scene.TargetAt(outside + new Vector2(side * beyond, 0f)) is var target && target.Cell == cell && target.Unit?.Id == holder?.Id);
                if (steady && accepts(cell, holder))
                {
                    return new Rim(outside, outside - new Vector2(side, 0f), side, cell, holder);
                }
            }
        }

        return null;
    }

    /// <summary>Pointeur venu d'ailleurs, puis porté vers le bord <paramref name="rim"/>, de 8 px au-delà jusqu'à lui, par pas de 2 px ; rend la case survolée.</summary>
    private static GridPosition? Approach(Viewport root, BattleScene scene, Rim rim)
    {
        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        for (int beyond = 8; beyond >= 0; beyond -= 2)
        {
            Move(root, rim.Outside + new Vector2(rim.Sign * beyond, 0f));
        }

        return scene.Hovered;
    }

    /// <summary>
    /// Silhouette d'une unité à l'écran (d'abord écrite pour un soldat debout), recalculée ici à partir de sa fiche
    /// (emprise orientée, largeur et profondeur, autour du centre de son volume que le moteur donne, du sol à sa hauteur),
    /// sans passer par le plateau : enveloppe convexe des huit coins de sa boîte.
    /// </summary>
    private static Vector2[] StandingHull(BattleScene scene, KnownUnit unit)
    {
        float angle = (int)unit.Orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 center = BodyCenterOf(scene, unit);
        Vector2 lateral = right * unit.WidthMm / 2f;
        Vector2 longitudinal = forward * unit.DepthMm / 2f;
        Vector2[] foot = [center - lateral - longitudinal, center + lateral - longitudinal, center + lateral + longitudinal, center - lateral + longitudinal];
        return ScreenHull([.. foot.Select(corner => scene.Projection.Project(corner)), .. foot.Select(corner => scene.Projection.Project(corner, unit.HeightMm))]);
    }

    /// <summary>
    /// Centre du volume d'une unité au sol, tel que le moteur le donne (<see cref="BattleRules.BodyCenter"/>), ramené au
    /// repère du plateau (centre de la case (c, l) en ((c + ½)·W, (l + ½)·W) au lieu de (c·W, l·W)), sans passer par le
    /// plateau : le centre de sa case debout et à genou, 750 mm derrière lui couchée (ancrage du couché).
    /// </summary>
    private static Vector2 BodyCenterOf(BattleScene scene, KnownUnit unit)
    {
        int width = scene.View.Map.CellWidthMm;
        GroundPoint center = BattleRules.BodyCenter(unit, width);
        return new Vector2((float)center.XMm + (width / 2f), (float)center.YMm + (width / 2f));
    }

    /// <summary>Orientation opposée, écrite en clair : quatre huitièmes plus loin (la case arrière d'un couché est dans ce sens).</summary>
    private static Direction Opposite(Direction facing) => (Direction)(((int)facing + 4) % 8);

    /// <summary>Distance du point au bord de l'enveloppe convexe <paramref name="hull"/>, positive à l'intérieur.</summary>
    private static float InsideBy(Vector2[] hull, Vector2 point)
    {
        float inside = float.MaxValue;
        for (int index = 0; index < hull.Length; index++)
        {
            Vector2 a = hull[index];
            Vector2 b = hull[(index + 1) % hull.Length];
            inside = Mathf.Min(inside, (((b.X - a.X) * (point.Y - a.Y)) - ((b.Y - a.Y) * (point.X - a.X))) / a.DistanceTo(b));
        }

        return inside;
    }

    /// <summary>
    /// Deux soldats debout qui se recouvrent, <paramref name="front"/> dessiné devant <paramref name="back"/> : premier point
    /// P, en balayant la silhouette de <paramref name="back"/> ligne par ligne, qui est dans cette silhouette à 1 px au
    /// moins de son bord, où la règle donne <paramref name="front"/>, et à <see cref="BattleBoard.RetentionPixels"/> px
    /// d'un point Q où la règle donne <paramref name="back"/> ; <c>null</c> s'il n'y en a aucun dans la zone du plateau.
    /// </summary>
    private static (Vector2 Q, Vector2 P)? FrontOverlap(BattleScene scene, KnownUnit back, KnownUnit front)
    {
        Vector2[] hull = StandingHull(scene, back);
        var bounds = new Rect2(hull[0], Vector2.Zero);
        foreach (Vector2 corner in hull)
        {
            bounds = bounds.Expand(corner);
        }

        bounds = bounds.Intersection(scene.BoardArea.Grow(-8f));
        for (float y = Mathf.Floor(bounds.Position.Y); y < bounds.End.Y; y++)
        {
            for (float x = Mathf.Floor(bounds.Position.X); x < bounds.End.X; x++)
            {
                var p = new Vector2(x, y);
                if (InsideBy(hull, p) < 1f || scene.TargetAt(p).Unit?.Id != front.Id)
                {
                    continue;
                }

                for (int index = 0; index < 8; index++)
                {
                    Vector2 q = p - RetentionOffset(index);
                    if (scene.BoardArea.HasPoint(q) && scene.TargetAt(q).Unit?.Id == back.Id)
                    {
                        return (q, p);
                    }
                }
            }
        }

        return null;
    }

    /// <summary>Résultat du franchissement d'une frontière, à l'aller puis au retour.</summary>
    private sealed record Crossing(bool Clean, string Text);

    /// <summary>
    /// Frontière entre deux cases voisines du sol, dégagée de toute silhouette, franchie pixel par pixel le long du segment
    /// qui joint leurs centres : la paire de cases la plus proche du centre du plateau dont le segment est dans la zone utile.
    /// </summary>
    private static Crossing? FloorCrossing(Viewport root, BattleScene scene, bool stopForward = false)
    {
        Rect2 safe = scene.BoardArea.Grow(-24f);
        Vector2 middle = scene.BoardArea.GetCenter();
        TacticalMap map = scene.View.Map;
        IEnumerable<(GridPosition A, GridPosition B)> pairs =
            from column in Enumerable.Range(0, map.Columns)
            from row in Enumerable.Range(0, map.Rows)
            from next in new[] { new GridPosition(column + 1, row), new GridPosition(column, row + 1) }
            where map.Contains(next)
            let cell = new GridPosition(column, row)
            orderby scene.ScreenPointOf(cell).Lerp(scene.ScreenPointOf(next), 0.5f).DistanceSquaredTo(middle)
            select (cell, next);
        foreach ((GridPosition a, GridPosition b) in pairs)
        {
            Vector2 from = scene.ScreenPointOf(a);
            Vector2 to = scene.ScreenPointOf(b);
            if (!safe.HasPoint(from) || !safe.HasPoint(to)
                || Enumerable.Range(0, (int)from.DistanceTo(to)).Any(step => scene.PickedUnitAt(from + ((to - from).Normalized() * step)) is not null))
            {
                continue;
            }

            return Cross(root, scene, from, to, $"orientation {scene.Projection.Rotation}, {scene.Projection.CellPixels:0} px par case, {a} | {b}", false, stopForward, false);
        }

        return null;
    }

    /// <summary>
    /// Frontière entre le sol et la silhouette de <paramref name="unit"/>, franchie horizontalement, de l'extérieur vers
    /// son torse, à une hauteur où le sol extérieur et l'unité restent seuls de part et d'autre sur 8 px. L'unité est
    /// d'un niveau supérieur au sol : le survol doit passer sur elle dès le premier point dans sa silhouette.
    /// </summary>
    private static Crossing? SilhouetteCrossing(Viewport root, BattleScene scene, KnownUnit unit, bool stopBack = false)
    {
        Vector2 ground = scene.Projection.CellCenterMm(unit.Position);
        foreach (float share in new[] { 0.6f, 0.5f, 0.7f, 0.4f, 0.8f })
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 torso = scene.Projection.Project(ground, unit.HeightMm * share);
                int rim = Enumerable.Range(0, 400).FirstOrDefault(step => scene.PickAt(torso + new Vector2(side * step, 0f)) != unit.Position);
                if (rim == 0)
                {
                    continue;
                }

                Vector2 from = torso + new Vector2(side * (rim + 10), 0f);
                if (!scene.BoardArea.Grow(-8f).HasPoint(from) || scene.PickAt(from) is null
                    || Enumerable.Range(rim, 11).Any(step => scene.PickedUnitAt(torso + new Vector2(side * step, 0f)) is not null))
                {
                    continue;
                }

                Crossing crossing = Cross(root, scene, from, torso, $"orientation {scene.Projection.Rotation}, {scene.Projection.CellPixels:0} px par case, sol | {unit.Id} à {share:0.0} de sa hauteur", true, false, stopBack);
                if (crossing.Clean || crossing.Text.Contains("frontière encombrée", StringComparison.Ordinal) is false)
                {
                    return crossing;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Franchit pixel par pixel la première frontière de la règle sur le segment, de 8 px avant à 8 px après, puis revient.
    /// Propre si, de part et d'autre, la règle ne donne qu'une case sur ces 8 px ; si le survol ne change qu'une fois à
    /// l'aller : avec <paramref name="immediate"/> (cible de niveau supérieur au-delà de la frontière), au premier point
    /// au-delà ; sinon, du 2e au 6e point au-delà ; s'il ne change qu'une fois au retour, du 2e au 6e point en deçà ; et si,
    /// à chaque pas, le survol est fidèle à la règle (<see cref="HoverVerdict.Faithful"/> : la règle au point même sur une
    /// silhouette ; ailleurs, tolérance, sans inversion de niveau). Avec
    /// <paramref name="stopForward"/>, s'arrête à l'aller 1 px après la frontière ; avec <paramref name="stopBack"/>, au
    /// retour, 2 px avant elle : le survol y garde la case d'où il vient.
    /// </summary>
    private static Crossing Cross(Viewport root, BattleScene scene, Vector2 from, Vector2 to, string label, bool immediate, bool stopForward, bool stopBack)
    {
        Vector2 direction = (to - from).Normalized();
        GridPosition? start = scene.PickAt(from);
        int boundary = Enumerable.Range(1, Math.Max(1, (int)from.DistanceTo(to))).FirstOrDefault(step => scene.PickAt(from + (direction * step)) != start);
        GridPosition? next = scene.PickAt(from + (direction * boundary));
        bool clear = boundary >= 8
            && Enumerable.Range(boundary - 8, 8).All(step => scene.PickAt(from + (direction * step)) == start)
            && Enumerable.Range(boundary, 9).All(step => scene.PickAt(from + (direction * step)) == next);
        if (!clear)
        {
            return new Crossing(false, $"{label} : frontière encombrée");
        }

        Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
        var forward = new List<int>();
        var backward = new List<int>();
        bool bounded = true;
        GridPosition? previous = null;
        for (int step = boundary - 8; step <= boundary + 8; step++)
        {
            Move(root, from + (direction * step));
            bounded &= Judge(scene, from + (direction * step), scene.Hovered).Faithful;
            if (step > boundary - 8 && scene.Hovered != previous)
            {
                forward.Add(step - boundary);
            }

            previous = scene.Hovered;
            if (stopForward && step == boundary + 1)
            {
                return new Crossing(forward.Count == 0 && scene.Hovered == start && bounded, $"{label} : arrêt 1 px après la frontière, survol {scene.Hovered}");
            }
        }

        for (int step = boundary + 7; step >= boundary - 8; step--)
        {
            Move(root, from + (direction * step));
            bounded &= Judge(scene, from + (direction * step), scene.Hovered).Faithful;
            if (scene.Hovered != previous)
            {
                backward.Add(step - boundary);
            }

            previous = scene.Hovered;
            if (stopBack && step == boundary - 2)
            {
                return new Crossing(backward.Count == 0 && scene.Hovered == next && bounded, $"{label} : arrêt 2 px avant la frontière au retour, survol {scene.Hovered}");
            }
        }

        bool clean = bounded && (immediate ? forward is [0] : forward is [>= 1 and <= 5]) && backward is [<= -2 and >= -6];
        return new Crossing(clean, $"{label} : aller {string.Join(",", forward.Select(offset => $"{offset:+0;-0;+0} px"))}, retour {string.Join(",", backward.Select(offset => $"{offset:+0;-0;0} px"))}{(bounded ? string.Empty : ", SURVOL INFIDÈLE À LA RÈGLE")}");
    }

    /// <summary>Balayage géométrique : lignes horizontales et verticales de l'emprise de la carte, point par point, par <see cref="BattleScene.TargetAt"/>.</summary>
    private static void GeometrySweep(BattleScene scene, CursorTally tally)
    {
        Rect2 bounds = MapScreenBounds(scene).Intersection(scene.BoardArea);
        for (float y = bounds.Position.Y + 3f; y < bounds.End.Y; y += GeometrySpacing)
        {
            tally.Add(scene, Enumerable.Range(0, (int)bounds.Size.X).Select(x => new Vector2(bounds.Position.X + x, y)).ToList());
        }

        for (float x = bounds.Position.X + 3f; x < bounds.End.X; x += GeometrySpacing)
        {
            tally.Add(scene, Enumerable.Range(0, (int)bounds.Size.Y).Select(y => new Vector2(x, bounds.Position.Y + y)).ToList());
        }
    }

    /// <summary>
    /// Pointeur hésitant autour de chaque unité montrée : un trajet horizontal à hauteur du torse, un trajet vertical par
    /// l'axe de l'unité, parcourus par des mouvements réels de la souris (avance de 3 px, recul de 2 px) ; la case survolée
    /// est lue et jugée contre la règle au point même (<see cref="Judge"/>, <see cref="ToleranceBroken"/>) après chaque
    /// mouvement. Quelques clics, au même point, comparent la cible du clic au survol, d'abord là où le survol garde une
    /// case que la règle ne donne plus au point même.
    /// </summary>
    private static void HesitantSweep(Viewport root, BattleScene scene, CursorTally tally, CursorTally? clicks)
    {
        float cell = scene.Projection.CellPixels;
        int sample = 0;
        int retained = 0;
        foreach (KnownUnit unit in scene.DisplayedUnits.ToList())
        {
            Vector2 ground = scene.Projection.CellCenterMm(unit.Position);
            Vector2 torso = scene.Projection.Project(ground, unit.HeightMm * 0.6f);
            Vector2 foot = scene.Projection.Project(ground);
            (Vector2 From, Vector2 To)[] paths =
            [
                (torso - new Vector2(cell, 0f), torso + new Vector2(cell, 0f)),
                (foot + new Vector2(0f, cell * 0.3f), scene.Projection.Project(ground, unit.HeightMm) - new Vector2(0f, cell * 0.6f)),
            ];
            foreach ((Vector2 from, Vector2 to) in paths)
            {
                int length = (int)from.DistanceTo(to);
                Vector2 direction = (to - from).Normalized();
                var steps = new List<int> { 0 };
                for (int step = 0; step + 3 <= length; step++)
                {
                    steps.Add(step + 3);
                    steps.Add(step + 1);
                }

                steps.RemoveAll(step => !scene.BoardArea.HasPoint(from + (direction * step)));

                // Le pointeur arrive d'ailleurs : la première lecture applique la règle au point même.
                Move(root, scene.BoardArea.Position + new Vector2(4f, 4f));
                var hovered = new List<Target>();
                var rule = new SortedDictionary<int, (GridPosition? Cell, bool OnSilhouette)>();
                GridPosition? previous = null;
                foreach (int step in steps)
                {
                    Vector2 position = from + (direction * step);
                    Move(root, position);
                    GridPosition? shown = scene.Hovered;
                    HoverVerdict verdict = Judge(scene, position, shown);
                    bool broken = ToleranceBroken(scene, position, previous, verdict);
                    rule[step] = (verdict.Rule, verdict.OnSilhouette);
                    hovered.Add(new Target(shown, verdict.Holder, position, verdict.OnSilhouette, broken));
                    tally.Note(scene, position, verdict, broken);
                    previous = shown;
                    bool inBand = shown is not null && shown != verdict.Rule;
                    if (clicks is not null && shown is GridPosition target && ((inBand && retained < 3) || ++sample % 997 == 0))
                    {
                        retained += inBand ? 1 : 0;
                        Click(root, position);
                        clicks.Clicks++;
                        clicks.RetainedClicks += inBand ? 1 : 0;
                        if (scene.LastClickCell != target)
                        {
                            clicks.ClickMismatches++;
                        }

                        if (scene.Selected is not null)
                        {
                            RightClick(root, position);
                        }
                    }
                }

                tally.AddHovered(scene, hovered, [.. rule.Values]);
            }
        }
    }

    /// <summary>Rectangle de l'écran qui contient la carte au sol et les volumes jusqu'à 2 400 mm.</summary>
    private static Rect2 MapScreenBounds(BattleScene scene)
    {
        ViewProjection projection = scene.Projection;
        float width = projection.CellWidthMm;
        Vector2[] corners =
        [
            new(0f, 0f), new(projection.Columns * width, 0f), new(projection.Columns * width, projection.Rows * width), new(0f, projection.Rows * width),
        ];
        Vector2[] points = [.. corners.Select(corner => projection.Project(corner)), .. corners.Select(corner => projection.Project(corner, 2400f))];
        var bounds = new Rect2(points[0], Vector2.Zero);
        foreach (Vector2 point in points)
        {
            bounds = bounds.Expand(point);
        }

        return bounds;
    }

    /// <summary>Le point est-il dans la boîte du curseur posée sur la case, haute de <paramref name="heightMm"/> ?</summary>
    private static bool InCursorBox(BattleScene scene, GridPosition cell, float heightMm, Vector2 point)
    {
        float width = scene.Projection.CellWidthMm;
        Vector2[] square =
        [
            new(cell.Column * width, cell.Row * width), new((cell.Column + 1) * width, cell.Row * width),
            new((cell.Column + 1) * width, (cell.Row + 1) * width), new(cell.Column * width, (cell.Row + 1) * width),
        ];
        Vector2[] hull = ScreenHull([.. square.Select(corner => scene.Projection.Project(corner)), .. square.Select(corner => scene.Projection.Project(corner, heightMm))]);
        for (int index = 0; index < hull.Length; index++)
        {
            Vector2 a = hull[index];
            Vector2 b = hull[(index + 1) % hull.Length];
            if (((b.X - a.X) * (point.Y - a.Y)) - ((b.Y - a.Y) * (point.X - a.X)) < -0.01f)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Enveloppe convexe (chaîne monotone), sens trigonométrique du repère de l'écran (y vers le bas).</summary>
    private static Vector2[] ScreenHull(Vector2[] points)
    {
        Vector2[] sorted = points.OrderBy(point => point.X).ThenBy(point => point.Y).ToArray();
        var hull = new List<Vector2>();
        foreach (IEnumerable<Vector2> pass in new[] { sorted, sorted.Reverse() })
        {
            int start = hull.Count;
            foreach (Vector2 point in pass)
            {
                while (hull.Count >= start + 2
                    && (((hull[^1].X - hull[^2].X) * (point.Y - hull[^2].Y)) - ((hull[^1].Y - hull[^2].Y) * (point.X - hull[^2].X))) <= 0f)
                {
                    hull.RemoveAt(hull.Count - 1);
                }

                hull.Add(point);
            }

            hull.RemoveAt(hull.Count - 1);
        }

        return hull.ToArray();
    }

    /// <summary>
    /// Cible lue en un point d'un trajet : case (<c>null</c> hors de la carte), unité qui la retient (<c>null</c> pour le
    /// sol), point de l'écran, silhouette sous le point (la règle au point même y retient une unité), et rupture de la
    /// tolérance en ce point (<see cref="ToleranceBroken"/>).
    /// </summary>
    private readonly record struct Target(GridPosition? Cell, KnownUnit? Unit, Vector2 Point, bool OnSilhouette, bool Broken);

    /// <summary>Décompte de la sonde du curseur.</summary>
    private sealed class CursorTally
    {
        private static readonly string[] ClassNames = ["sol/sol", "sol/silhouette", "silhouette/silhouette"];

        internal int Paths { get; private set; }

        internal int Points { get; private set; }

        internal int[] Transitions { get; } = new int[3];

        /// <summary>Changements de cible en un point sans silhouette (sol nu, ou hors de la carte) : là où la tolérance s'applique.</summary>
        internal int FloorTransitions { get; private set; }

        /// <summary>Allers-retours A → B → A de 6 points au plus, par classe de la frontière A → B.</summary>
        internal int[] Returns { get; } = new int[3];

        /// <summary>Allers-retours imposés par la règle : les deux bascules sur une silhouette, de même niveau.</summary>
        internal int ImposedSameLevel { get; private set; }

        /// <summary>Allers-retours imposés par la règle : les deux bascules sur une silhouette, de niveaux différents.</summary>
        internal int ImposedOtherLevel { get; private set; }

        /// <summary>
        /// Allers-retours imposés par la règle : une bascule à l'entrée dans une silhouette, l'autre au-dessus du sol nu, hors
        /// de la bande de tolérance.
        /// </summary>
        internal int ImposedEntry { get; private set; }

        internal int Imposed => ImposedSameLevel + ImposedOtherLevel + ImposedEntry;

        /// <summary>Allers-retours interdits : les deux bascules au-dessus du sol nu, ou l'une d'elles est une rupture de la tolérance.</summary>
        internal int ForbiddenReturns { get; private set; }

        /// <summary>Allers-retours imposés, par scénario et par cibles.</summary>
        internal SortedDictionary<string, int> ImposedPairs { get; } = new(StringComparer.Ordinal);

        /// <summary>Somme, par classe, de l'écart à l'écran entre les centres des deux cases d'un changement, en largeurs de case.</summary>
        internal float[] Jumps { get; } = new float[3];

        internal int[] JumpCounts { get; } = new int[3];

        internal int MonotoneChanges { get; private set; }

        /// <summary>Changements de la règle sur le même trajet sans hésitation, en un point sans silhouette.</summary>
        internal int MonotoneFloorChanges { get; private set; }

        internal int Captured { get; private set; }

        internal int CapturedOutsideBox { get; private set; }

        /// <summary>Points retenus par la silhouette d'une unité contenue dans sa case, quelle que soit son orientation.</summary>
        internal int CapturedFitting { get; private set; }

        internal int CapturedFittingOutsideBox { get; private set; }

        /// <summary>Points du pointeur hésitant jugés contre la règle au point même.</summary>
        internal int Judged { get; private set; }

        /// <summary>Points où la case survolée n'est pas celle de la règle à <see cref="BattleBoard.RetentionPixels"/> px au plus.</summary>
        internal int Deviations { get; private set; }

        /// <summary>Points jugés sur une silhouette.</summary>
        internal int SilhouettePoints { get; private set; }

        /// <summary>Points sur une silhouette où la case survolée n'est pas exactement celle de la règle au point même.</summary>
        internal int SilhouetteMismatches { get; private set; }

        /// <summary>Points où la case survolée est d'un niveau inférieur à celui de la cible de la règle au point même.</summary>
        internal int Inversions { get; private set; }

        /// <summary>Points où la tolérance est rompue (<see cref="ToleranceBroken"/>).</summary>
        internal int Breaks { get; private set; }

        internal int Clicks { get; set; }

        /// <summary>Clics donnés là où le survol garde une case que la règle ne donne plus au point même.</summary>
        internal int RetainedClicks { get; set; }

        internal int ClickMismatches { get; set; }

        internal string Example { get; private set; } = "aucun";

        internal string ImposedExample { get; private set; } = "aucun";

        internal string ForbiddenExample { get; private set; } = "aucun";

        internal string InversionExample { get; private set; } = "aucun";

        internal string MismatchExample { get; private set; } = "aucun";

        internal string BreakExample { get; private set; } = "aucun";

        /// <summary>Trajet monotone : cible de la règle (<see cref="BattleScene.TargetAt"/>) en chaque point, et boîte du curseur.</summary>
        internal void Add(BattleScene scene, List<Vector2> points)
        {
            var targets = new List<Target>(points.Count);
            foreach (Vector2 point in points)
            {
                (GridPosition? cell, KnownUnit? unit) = scene.TargetAt(point);
                targets.Add(new Target(cell, unit, point, unit is not null, false));
            }

            Count(scene, targets, boxes: true);
        }

        /// <summary>Jugement d'un point du pointeur hésitant (<see cref="Judge"/>, <see cref="ToleranceBroken"/>).</summary>
        internal void Note(BattleScene scene, Vector2 point, HoverVerdict verdict, bool broken)
        {
            Judged++;
            Deviations += verdict.Near ? 0 : 1;
            string where = $"en {point.Round()}, orientation {scene.Projection.Rotation}, {scene.Projection.CellPixels:0} px par case, scénario {scene.Scenario}";
            if (verdict.OnSilhouette)
            {
                SilhouettePoints++;
                if (!verdict.Exact)
                {
                    SilhouetteMismatches++;
                    MismatchExample = MismatchExample == "aucun"
                        ? $"règle {verdict.Rule} ({verdict.RuleUnit?.Id}), survol {verdict.Shown?.ToString() ?? "aucun"} {where}"
                        : MismatchExample;
                }
            }

            if (broken)
            {
                Breaks++;
                BreakExample = BreakExample == "aucun" ? $"survol {verdict.Shown?.ToString() ?? "aucun"}, règle {verdict.Rule?.ToString() ?? "hors carte"} {where}" : BreakExample;
            }

            if (verdict.Inverted)
            {
                Inversions++;
                if (InversionExample == "aucun")
                {
                    InversionExample = $"règle {verdict.Rule?.ToString() ?? "hors carte"}, survol gardé par {verdict.Holder?.Id.ToString() ?? "le sol"} {where}";
                }
            }
        }

        /// <summary>
        /// Trajet hésitant : case survolée après chaque mouvement, avec l'unité qui la retient ; et changements de la règle
        /// sur le même trajet sans hésitation, d'après <paramref name="monotone"/>, cible de la règle en chaque point, dans
        /// l'ordre du trajet, avec la présence d'une silhouette sous le point.
        /// </summary>
        internal void AddHovered(BattleScene scene, List<Target> hovered, List<(GridPosition? Cell, bool OnSilhouette)> monotone)
        {
            Count(scene, hovered, boxes: false);
            for (int index = 1; index < monotone.Count; index++)
            {
                if (monotone[index].Cell != monotone[index - 1].Cell)
                {
                    MonotoneChanges++;
                    MonotoneFloorChanges += monotone[index].OnSilhouette ? 0 : 1;
                }
            }
        }

        /// <summary>Allers-retours imposés, du plus fréquent au moins fréquent.</summary>
        internal string Pairs() =>
            ImposedPairs.Count == 0
                ? "aucun"
                : string.Join(" ; ", ImposedPairs.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key} : {pair.Value}"));

        private static string Label(Target target) =>
            target.Unit is KnownUnit unit ? $"{unit.Id} {unit.Position}" : target.Cell is GridPosition cell ? $"sol {cell}" : "hors carte";

        private void Count(BattleScene scene, List<Target> targets, bool boxes)
        {
            Paths++;
            Points += targets.Count;
            foreach (Target target in targets)
            {
                if (boxes && target.Unit is KnownUnit unit && target.Cell is GridPosition captured)
                {
                    bool fits = Math.Sqrt(((double)unit.WidthMm * unit.WidthMm) + ((double)unit.DepthMm * unit.DepthMm)) <= scene.Projection.CellWidthMm;
                    bool outside = !InCursorBox(scene, captured, scene.CursorHeightMmAt(captured), target.Point);
                    Captured++;
                    CapturedOutsideBox += outside ? 1 : 0;
                    CapturedFitting += fits ? 1 : 0;
                    CapturedFittingOutsideBox += fits && outside ? 1 : 0;
                }
            }

            // Suites de points de même cible ; classe d'une frontière : sol ou silhouette de chaque côté.
            var runs = new List<(GridPosition? Cell, int Start, int Length)>();
            for (int index = 0; index < targets.Count; index++)
            {
                if (runs.Count > 0 && runs[^1].Cell == targets[index].Cell)
                {
                    runs[^1] = (runs[^1].Cell, runs[^1].Start, runs[^1].Length + 1);
                }
                else
                {
                    runs.Add((targets[index].Cell, index, 1));
                }
            }

            for (int index = 1; index < runs.Count; index++)
            {
                int boundary = runs[index].Start;
                Target at = targets[boundary];
                int kind = (targets[boundary - 1].Unit is not null ? 1 : 0) + (at.Unit is not null ? 1 : 0);
                Transitions[kind]++;
                FloorTransitions += at.OnSilhouette ? 0 : 1;
                if (runs[index - 1].Cell is GridPosition before && runs[index].Cell is GridPosition after)
                {
                    Jumps[kind] += scene.ScreenPointOf(before).DistanceTo(scene.ScreenPointOf(after)) / scene.Projection.CellPixels;
                    JumpCounts[kind]++;
                }

                if (index + 1 < runs.Count && runs[index + 1].Cell == runs[index - 1].Cell && runs[index].Length <= 6)
                {
                    // Aller-retour A → B → A : bascule vers B en « at », retour vers A en « back ». La case montrée ne change
                    // que pour prendre la cible de la règle au point même : l'unité lue à chaque bascule est celle de la règle.
                    Target back = targets[runs[index + 1].Start];
                    string cycle = $"{Label(back)} → {Label(at)} → {Label(back)}";
                    string text = $"{cycle} en {at.Point.Round()}, orientation {scene.Projection.Rotation}, {scene.Projection.CellPixels:0} px par case, scénario {scene.Scenario}";
                    Returns[kind]++;
                    Example = Example == "aucun" ? text : Example;
                    if (at.Broken || back.Broken || (!at.OnSilhouette && !back.OnSilhouette))
                    {
                        ForbiddenReturns++;
                        ForbiddenExample = ForbiddenExample == "aucun" ? text : ForbiddenExample;
                        continue;
                    }

                    if (at.OnSilhouette && back.OnSilhouette && RuleLevel(at.Unit) == RuleLevel(back.Unit))
                    {
                        ImposedSameLevel++;
                    }
                    else if (at.OnSilhouette && back.OnSilhouette)
                    {
                        ImposedOtherLevel++;
                    }
                    else
                    {
                        ImposedEntry++;
                    }

                    string pair = $"touche {scene.Scenario}, {cycle}";
                    ImposedPairs[pair] = ImposedPairs.GetValueOrDefault(pair) + 1;
                    ImposedExample = ImposedExample == "aucun" ? text : ImposedExample;
                }
            }
        }

        internal string Describe() =>
            $"{Paths} trajets, {Points} points ; changements de cible : {Transitions.Sum()} ({string.Join(", ", ClassNames.Select((name, index) => $"{name} {Transitions[index]}"))})"
            + (MonotoneChanges > 0
                ? $", contre {MonotoneChanges} pour la règle sur le même trajet sans hésitation ; en un point sans silhouette (sol nu ou hors de la carte, là où la tolérance s'applique) : {FloorTransitions}, contre {MonotoneFloorChanges} pour la règle"
                : string.Empty)
            + (Judged > 0
                ? $" ; allers-retours A → B → A de 6 points au plus : {Returns.Sum()}, dont imposés par la règle {Imposed} (les deux bascules sur une silhouette : à niveau égal {ImposedSameLevel}, de niveaux différents {ImposedOtherLevel} ; entrée dans une silhouette, l'autre bascule au-dessus du sol nu hors de la bande de tolérance : {ImposedEntry}), exemple : {ImposedExample} ; interdits (les deux bascules au-dessus du sol nu, ou une rupture de la tolérance) {ForbiddenReturns}, exemple : {ForbiddenExample}"
                : $" ; allers-retours A → B → A de 6 points au plus, dans la règle elle-même : {Returns.Sum()} ({string.Join(", ", ClassNames.Select((name, index) => $"{name} {Returns[index]}"))}), exemple : {Example}")
            + $" ; écart moyen entre les deux cases d'un changement : {string.Join(", ", ClassNames.Select((name, index) => $"{name} {(JumpCounts[index] == 0 ? 0 : Jumps[index] / JumpCounts[index]):0.00}"))} largeur de case (changements vers ou depuis « hors carte » exclus)"
            + (Judged > 0
                ? $" ; points jugés contre la règle au point même : {Judged}, dont {SilhouettePoints} sur une silhouette, où la case survolée diffère de la règle au point même en {SilhouetteMismatches} (exemple : {MismatchExample}) ; hors de la tolérance {Deviations} ; ruptures de la tolérance {Breaks} (exemple : {BreakExample}) ; inversions de niveau {Inversions}, exemple : {InversionExample}"
                : string.Empty)
            + (Captured > 0 ? $" ; points retenus par une silhouette : {Captured}, dont {CapturedOutsideBox} ({100.0 * CapturedOutsideBox / Captured:0.0} %) hors de la boîte du curseur dessinée" : string.Empty);
    }

    /// <summary>Égalité des fiches de deux unités connues, sources comprises (les listes de sources sont comparées élément par élément).</summary>
    private sealed class KnownUnitComparer : IEqualityComparer<KnownUnit>
    {
        internal static readonly KnownUnitComparer Instance = new();

        public bool Equals(KnownUnit? left, KnownUnit? right) =>
            left is not null && right is not null && left with { Bases = [] } == right with { Bases = [] } && left.Bases.SequenceEqual(right.Bases);

        public int GetHashCode(KnownUnit unit) => unit.Id.GetHashCode();
    }

    /// <summary>Identifiants d'unités, triés, séparés par une espace.</summary>
    private static string Ids(IEnumerable<KnownUnit> units) => string.Join(" ", units.Select(unit => unit.Id).Order());

    /// <summary>Unités non-Joueur et leurs sources, par exemple « H1[Obstruction] H4[Declared] », comme les tests de la simulation.</summary>
    private static string Known(IEnumerable<KnownUnit> units) =>
        string.Join(" ", units.Where(unit => unit.Side != Side.Player).OrderBy(unit => unit.Id).Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]"));

    /// <summary>L'unité du Joueur est-elle, dans la vue courante, sur cette case, avec cette face, ces TU et cette énergie ?</summary>
    private static bool IsAt(BattleScene scene, UnitId id, GridPosition cell, Direction face, int tu, int energy) =>
        scene.View.Units.SingleOrDefault(unit => unit.Id == id) is { Resources: { } resources } unit
        && unit.Position == cell && unit.Orientation == face && resources.Tu == tu && resources.Energy == energy;

    /// <summary>Le texte nomme-t-il cet identifiant, isolé (ni précédé d'une lettre ou d'un chiffre, ni suivi d'un chiffre) ?</summary>
    private static bool Names(string text, string id) => Regex.IsMatch(text, $"(?<![A-Za-z0-9]){Regex.Escape(id)}(?![0-9])");

    /// <summary>
    /// Tous les textes que l'interface de la scène montre ou peut montrer : chaque étiquette, texte de bouton et infobulle de
    /// l'interface (message, indicateur de tour, bandeau, bandeau d'événements, panneau et journal de débogage, même
    /// masqués, légendes), l'étiquette de survol du plateau, le dernier résultat, le journal, et les identifiants des
    /// unités dessinées et montrées (étiquettes du plateau).
    /// </summary>
    private static IEnumerable<string> UiTexts(BattleScene scene)
    {
        var pending = new Stack<Node>();
        pending.Push(scene.Interface.Root);
        while (pending.Count > 0)
        {
            Node node = pending.Pop();
            if (node is Label label)
            {
                yield return label.Text;
            }

            if (node is Button button)
            {
                yield return button.Text;
            }

            if (node is Control { TooltipText.Length: > 0 } control)
            {
                yield return control.TooltipText;
            }

            foreach (Node child in node.GetChildren())
            {
                pending.Push(child);
            }
        }

        yield return scene.HoverDetailText;
        yield return scene.LastResult;
        foreach (string line in scene.Journal)
        {
            yield return line;
        }

        foreach (KnownUnit unit in scene.DrawnUnits.Concat(scene.DisplayedUnits))
        {
            yield return unit.Id.Value;
        }
    }

    /// <summary>
    /// Étendue horizontale, à l'écran, du texte d'une étiquette centrée sur une ligne : largeur mesurée avec la police et
    /// la taille effectives de l'étiquette, centrée dans son rectangle courant comme le Label la dessine.
    /// </summary>
    private static (float Left, float Right) TextSpan(Label label)
    {
        Font font = label.GetThemeFont("font");
        int size = label.GetThemeFontSize("font_size");
        float width = font.GetStringSize(label.Text, HorizontalAlignment.Left, -1, size).X;
        float center = label.GetGlobalRect().GetCenter().X;
        return label.HorizontalAlignment == HorizontalAlignment.Center
            ? (center - (width / 2f), center + (width / 2f))
            : (float.NaN, float.NaN);
    }

    /// <summary>
    /// Point de l'écran qui vise la case <paramref name="cell"/> dans la vue courante de la scène : le centre de son
    /// losange au sol si la scène le confirme, sinon le point du losange le plus proche de ce centre que la scène
    /// attribue à la case (une silhouette placée devant peut en couvrir une partie). Aucun point : exception.
    /// </summary>
    private static Vector2 Aim(BattleScene scene, GridPosition cell) =>
        TryAim(scene, cell) ?? throw new InvalidOperationException($"Aucun point de l'écran ne vise la case {cell} dans la vue courante.");

    private static Vector2? TryAim(BattleScene scene, GridPosition cell)
    {
        Vector2 center = scene.ScreenPointOf(cell);
        if (scene.PickAt(center) == cell)
        {
            return center;
        }

        const int Samples = 19;
        float width = scene.Projection.CellWidthMm;
        Vector2 groundCenter = scene.Projection.CellCenterMm(cell);
        IEnumerable<Vector2> candidates =
            from i in Enumerable.Range(0, Samples)
            from j in Enumerable.Range(0, Samples)
            let offset = new Vector2(((i + 0.5f) / Samples) - 0.5f, ((j + 0.5f) / Samples) - 0.5f) * width * 0.96f
            let screen = scene.Projection.Project(groundCenter + offset)
            orderby screen.DistanceSquaredTo(center)
            select screen;
        foreach (Vector2 candidate in candidates)
        {
            if (scene.PickAt(candidate) == cell)
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Point de l'écran pris dans le volume dessiné d'une unité, donc sur sa silhouette : emprise orientée du moteur, autour
    /// du centre de son volume (<see cref="BodyCenterOf"/>), comme le plateau la dessine, du sol à <paramref name="topMm"/>,
    /// à moins de <paramref name="below"/> de cette hauteur.
    /// Parmi les points essayés qui satisfont <paramref name="keep"/>, celui qui est le plus près du centre de la case du
    /// sol sous lui (à z = 0) ; <c>null</c> s'il n'y en a aucun.
    /// </summary>
    private static Vector2? PointOnVolume(BattleScene scene, KnownUnit unit, float topMm, Func<Vector2, bool> keep, float below = 1f)
    {
        float angle = (int)unit.Orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 center = BodyCenterOf(scene, unit);
        float[] shares = [-0.49f, -0.4f, -0.3f, -0.2f, -0.1f, 0f, 0.1f, 0.2f, 0.3f, 0.4f, 0.49f];
        float[] heights = [0.1f, 0.3f, 0.5f, 0.7f, 0.9f];
        Vector2[] points =
            (from height in heights.Where(height => height < below)
             from across in shares
             from along in shares
             select scene.Projection.Project(center + (right * across * unit.WidthMm) + (forward * along * unit.DepthMm), topMm * height))
            .Where(keep)
            .OrderBy(point => point.DistanceSquaredTo(scene.ScreenPointOf(scene.Projection.CellAt(point))))
            .ToArray();
        return points.Length > 0 ? points[0] : null;
    }

    /// <summary>
    /// Profondeur, dans la vue courante, du centre au sol du volume d'une unité (plus grande devant), par laquelle le
    /// plateau la trie : le centre de sa case, sauf pour un couché ancré (<see cref="BodyCenterOf"/>).
    /// </summary>
    private static float DepthOf(BattleScene scene, KnownUnit unit) => scene.Projection.Depth(BodyCenterOf(scene, unit));

    private static IEnumerable<GridPosition> AllCells(BattleScene scene) =>
        from row in Enumerable.Range(0, scene.View.Map.Rows)
        from column in Enumerable.Range(0, scene.View.Map.Columns)
        select new GridPosition(column, row);

    /// <summary>Glissé au bouton du milieu, de <paramref name="from"/> à <paramref name="to"/>.</summary>
    private static void Drag(Viewport root, Vector2 from, Vector2 to)
    {
        root.PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Middle, Pressed = true, Position = from, GlobalPosition = from });
        root.PushInput(new InputEventMouseMotion
        {
            Position = to,
            GlobalPosition = to,
            Relative = to - from,
            ButtonMask = MouseButtonMask.Middle,
        });
        root.PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Middle, Pressed = false, Position = to, GlobalPosition = to });
    }

    private static void Wheel(Viewport root, Vector2 position, MouseButton button)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventMouseButton
            {
                ButtonIndex = button,
                Pressed = pressed,
                Factor = 1f,
                Position = position,
                GlobalPosition = position,
            });
        }
    }

    private static IEnumerable<string> Messages(BattleProgress progress) =>
        progress.EventsVisibleTo(Side.Player).Select(phaseEvent => phaseEvent.Message);

    private static bool HasFitUnit(BattleState state, Side side) =>
        state.ViewOf(side).Units.Any(unit => unit.Side == side && unit.Condition == UnitCondition.ConsciousFit);

    private static string StatusLine(string hud) =>
        hud.Split('\n').FirstOrDefault(line => line.StartsWith("Statut : ", StringComparison.Ordinal)) ?? "(ligne absente)";

    private static void Press(Viewport root, Vector2 position, bool pressed) =>
        root.PushInput(new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left,
            Pressed = pressed,
            Position = position,
            GlobalPosition = position,
        });

    private static void RightClick(Viewport root, Vector2 position)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Right,
                Pressed = pressed,
                Position = position,
                GlobalPosition = position,
            });
        }
    }

    private static void Move(Viewport root, Vector2 position) =>
        root.PushInput(new InputEventMouseMotion { Position = position, GlobalPosition = position });

    private static void Click(Viewport root, Vector2 position)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventMouseButton
            {
                ButtonIndex = MouseButton.Left,
                Pressed = pressed,
                Position = position,
                GlobalPosition = position,
            });
        }
    }

    /// <summary>Touche donnée par son libellé et par sa position, comme le fait un clavier réel.</summary>
    private static void PressKey(Viewport root, Key keycode, Key physicalKeycode, bool ctrl = false)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventKey { Keycode = keycode, PhysicalKeycode = physicalKeycode, Pressed = pressed, CtrlPressed = ctrl });
        }
    }
}
