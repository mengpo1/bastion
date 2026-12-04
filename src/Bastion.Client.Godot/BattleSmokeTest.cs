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
/// bouton de fin de tour, commandes de vue, clic sur le bandeau, atténuation et fenêtre.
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

        // P1 contourne N1, puis passe en diagonale près de H2, orientée NE : passage retenu par le moteur.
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

        // Ordre par un clic sur une case de la zone ; l'attendu est le résultat du moteur sur l'état d'avant le clic.
        async Task Walk(BattleScene battle, UnitId walker, GridPosition destination, string capture, string what)
        {
            BattleState input = battle.State;
            WalkResult expected = BattleRules.OrderWalk(input, walker, destination);
            bool inZone = battle.Zone is { } shown && shown.Contains(destination);
            int journal = battle.Journal.Count;
            Vector2 point = Aim(battle, destination);
            Click(root, point);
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

    /// <summary>
    /// Contrôles de la présentation (addendum correctif nº 2 du lot 1R), depuis le prototype : fenêtre et projet ;
    /// bataille de marche ; panneau de débogage masqué puis basculé par le seul bouton DEBUG (F3 sans effet), et
    /// toujours tenu à jour ; indicateur de tour ; bandeau (invite, identité, ressources, unité entamée) ; bouton de fin
    /// de tour équivalent à T ; rotations Q et E, zoom, pincement, panoramiques, recadrage, avec sélection et marche au
    /// point projeté ; glissé hors de la carte sans effet ; boutons de vue et leurs légendes ; touche F11 ; clic sur le
    /// bandeau sans effet sur le plateau ; survol effacé sur l'interface ; atténuation des volumes gênants ; suspension ;
    /// retour au prototype.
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

        // Case (4,2), derrière H1 : le centre de son losange, sous la silhouette de H1, vise la case du sol ; H1, qui la
        // masque, est seule atténuée.
        var hidden = new GridPosition(4, 2);
        Move(root, scene.ScreenPointOf(hidden));
        await settle("survol-derriere-h1");
        check(scene.Hovered == hidden && scene.MaskingUnits.SetEquals([H1]) && scene.Selected is null,
            $"survol du centre de {hidden}, derrière H1 : la case du sol est visée ; seule H1, placée devant, est atténuée");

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
    private static void PressKey(Viewport root, Key keycode, Key physicalKeycode)
    {
        foreach (bool pressed in new[] { true, false })
        {
            root.PushInput(new InputEventKey { Keycode = keycode, PhysicalKeycode = physicalKeycode, Pressed = pressed });
        }
    }
}
