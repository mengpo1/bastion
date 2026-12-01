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
        async Task Settle(string name)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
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
        Click(root, BattleScene.CellCenter(new GridPosition(1, 4)));
        await Settle("clic-p1");
        Check(battle.Selected == P1 && ReferenceEquals(battle.State, beforeClicks)
            && battle.LastResult == BattleRules.CheckSelection(beforeClicks, P1).Message
            && battle.HudText.Contains("Unité sélectionnée : P1\n", StringComparison.Ordinal)
            && battle.HudText.Contains("TU : 60 / 60\n  énergie : 70 / 100\n", StringComparison.Ordinal),
            $"clic sur P1 : sélectionnée, état inchangé, 60 / 60 TU et 70 / 100 d'énergie affichées ({battle.LastResult})");

        // Clic sur H1, déclarée connue : refus typé, sélection et état inchangés.
        SelectionResult expectedH1 = BattleRules.CheckSelection(beforeClicks, H1);
        Click(root, BattleScene.CellCenter(new GridPosition(5, 1)));
        await Settle("clic-h1");
        Check(expectedH1.Refusal == BattleCommandRefusal.NotOwnUnit && battle.Selected == P1
            && ReferenceEquals(battle.State, beforeClicks) && battle.LastResult == expectedH1.Message,
            $"clic sur H1 : refus du moteur, sélection et état inchangés ({battle.LastResult})");

        // Case de H2, cachée : même réponse qu'une case vide ; le moteur traite H2 comme une unité inexistante.
        Click(root, BattleScene.CellCenter(HiddenCell));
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
        Click(root, BattleScene.CellCenter(new GridPosition(0, 3)));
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
        RightClick(root, BattleScene.CellCenter(new GridPosition(6, 0)));
        await settle("i2-clic-droit");
        check(scene.Selected is null && scene.Zone is null && scene.Trace.Count == 0 && ReferenceEquals(scene.State, state)
            && scene.LastResult == "Aucune unité sélectionnée (clic droit)." && scene.HudText.Contains("Unité sélectionnée : aucune\n", StringComparison.Ordinal),
            "clic droit : désélection et trace effacée ; le déplacement de P2 n'est pas défait");

        // P1 contourne N1, puis passe en diagonale près de H2, orientée NE : passage retenu par le moteur.
        Click(root, BattleScene.CellCenter(new GridPosition(0, 1)));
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
        Click(root, BattleScene.CellCenter(besideH1));
        await settle("i2-hors-zone");
        check(expectedOutside.Refusal == BattleCommandRefusal.DestinationOutsideZone && !scene.Zone!.Contains(besideH1)
            && !scene.Zone.Contains(new GridPosition(7, 4)) && ReferenceEquals(scene.State, state)
            && scene.LastResult == expectedOutside.Message && scene.Trace.Count == 0,
            $"clic hors de la zone, en (5,4) près de H1 : refus du moteur affiché, état inchangé ({scene.LastResult})");

        // Clic au relâchement : enfoncement et relâchement sur deux cases différentes, aucun effet.
        string before = scene.LastResult;
        Press(root, BattleScene.CellCenter(new GridPosition(2, 0)), true);
        Press(root, BattleScene.CellCenter(new GridPosition(3, 0)), false);
        await settle("i2-glisser");
        check(ReferenceEquals(scene.State, state) && scene.Selected == p1 && scene.LastResult == before,
            "clic gauche enfoncé en (2,0) et relâché en (3,0) : aucun effet");

        // Survol : contour sur la case survolée, sans effet.
        Move(root, BattleScene.CellCenter(new GridPosition(2, 0)));
        await settle("i2-survol");
        check(scene.Hovered == new GridPosition(2, 0) && ReferenceEquals(scene.State, state) && scene.LastResult == before,
            "survol de (2,0) : case survolée repérée, rien d'autre ne change");

        // P3, agenouillée : sélectionnable, mais tout ordre de marche est refusé, sans redressement.
        Click(root, BattleScene.CellCenter(new GridPosition(0, 5)));
        await settle("i2-clic-p3");
        WalkResult expectedKneeling = BattleRules.OrderWalk(state, p3, new GridPosition(1, 4));
        check(scene.Selected == p3 && scene.Zone is { Refusal: BattleCommandRefusal.NotStanding }
            && scene.HudText.Contains($"  {BattleRules.ComputeReachableZone(state, p3).Message}\n", StringComparison.Ordinal),
            $"clic sur P3, agenouillée : sélection, zone refusée ({scene.Zone?.Message})");
        Click(root, BattleScene.CellCenter(new GridPosition(1, 4)));
        await settle("i2-p3-refus");
        check(expectedKneeling.Refusal == BattleCommandRefusal.NotStanding && ReferenceEquals(scene.State, state)
            && scene.LastResult == expectedKneeling.Message
            && scene.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == p3).Posture == Posture.Kneeling,
            $"P3 : ordre de marche refusé, posture non debout, état inchangé ({scene.LastResult})");

        // P4 : 24 TU par tour. Marches successives vers la case la plus coûteuse de la zone, jusqu'à l'épuisement.
        Click(root, BattleScene.CellCenter(new GridPosition(1, 5)));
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
        Click(root, BattleScene.CellCenter(new GridPosition(7, 3)));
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
        Click(root, BattleScene.CellCenter(five.Position));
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

        // Ordre par un clic sur une case de la zone ; l'attendu est le résultat du moteur sur l'état d'avant le clic.
        async Task Walk(BattleScene battle, UnitId walker, GridPosition destination, string capture, string what)
        {
            BattleState input = battle.State;
            WalkResult expected = BattleRules.OrderWalk(input, walker, destination);
            bool inZone = battle.Zone is { } shown && shown.Contains(destination);
            int journal = battle.Journal.Count;
            Click(root, BattleScene.CellCenter(destination));
            await settle(capture);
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
    private static void PressKey(Viewport root, Key keycode, Key physicalKeycode)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventKey { Keycode = keycode, PhysicalKeycode = physicalKeycode, Pressed = pressed });
        }
    }
}
