using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Contrôle fumée de la scène de bataille (MEC-0006, tranche I1 ; mandat LOT-1Q-I1, §9), enchaîné par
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

    private static IEnumerable<string> Messages(BattleProgress progress) =>
        progress.EventsVisibleTo(Side.Player).Select(phaseEvent => phaseEvent.Message);

    private static bool HasFitUnit(BattleState state, Side side) =>
        state.ViewOf(side).Units.Any(unit => unit.Side == side && unit.Condition == UnitCondition.ConsciousFit);

    private static string StatusLine(string hud) =>
        hud.Split('\n').FirstOrDefault(line => line.StartsWith("Statut : ", StringComparison.Ordinal)) ?? "(ligne absente)";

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
