using System.Diagnostics;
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
/// maintien, disparitions, persistance, et non-fuite des unités cachées.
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

        // Lot 1S (MEC-0006, tranche I3) : bataille à unités cachées, après tous les contrôles antérieurs.
        await HiddenAsync(tree, Check, Settle);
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

        // Corps : la dalle de H3 retient le pointeur comme toute silhouette (règle M2, deuxième niveau) ; un point de la
        // dalle situé au-dessus d'une autre case que celle du corps vise et survole la case du corps.
        BattleState beforeSlab = scene.State;
        KnownUnit corpse = beforeSlab.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("H3"));
        Vector2? slabPoint = PointOnVolume(scene, corpse, scene.CorpseHeightMm,
            point => scene.Projection.CellAt(point) != corpse.Position && scene.View.Map.Contains(scene.Projection.CellAt(point)));
        GridPosition? slabCell = slabPoint is Vector2 onSlab ? scene.Projection.CellAt(onSlab) : null;
        if (slabPoint is Vector2 hoveredSlab)
        {
            Move(root, hoveredSlab);
            await settle("m2-survol-dalle-h3");
        }

        check(corpse.Condition == UnitCondition.Dead && slabPoint is Vector2 slab && slabCell is GridPosition beneath
            && beneath != corpse.Position && scene.PickAt(slab) == corpse.Position && scene.Hovered == corpse.Position && ReferenceEquals(scene.State, beforeSlab),
            $"point de la dalle du corps H3 au-dessus de la case {slabCell} : la case du corps {corpse.Position} est visée et survolée, pas celle du sol (corps compris dans la priorité des silhouettes)");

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
            "bataille à unités cachées créée sans erreur par le moteur : 11 unités, carte de 10 × 8 cases de 1 500 mm, couloir sur la ligne 1 entre les cases infranchissables (2,0) à (5,0) et (2,2) à (5,2), barème initial de MEC-0003 ; H4 seule déclarée au Joueur ; H1, H2, H3, N1 et N2 cachées"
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
        check(scene.State.Turn == 1 && scene.State.Status == BattleStatus.AwaitingPlayer
            && scene.HudText.Contains("Scénario : bataille à unités cachées (touche 9)\nTour : 1\nPhase : Joueur\n", StringComparison.Ordinal)
            && scene.HudText.Contains("9 : bataille à unités cachées\n", StringComparison.Ordinal)
            && scene.LastResult.StartsWith("Bataille à unités cachées chargée (touche 9).", StringComparison.Ordinal)
            && scene.Journal.SequenceEqual(Messages(expectedBegin)) && !scene.Replaying && scene.EventsText.Length == 0
            && Ids(scene.View.Units) == "H4 P1 P2 P3 P4 P5" && Ids(scene.DrawnUnits) == Ids(scene.View.Units) && Known(scene.View.Units) == "H4[Declared]",
            $"touche 9 (AZERTY « ç ») : bataille à unités cachées, tour 1, phase Joueur ; vue du Joueur et dessin : {Ids(scene.View.Units)}, H4 de source déclarée ; aucune relecture, bandeau d'événements masqué");

        // Non-fuite : aucun texte de l'interface ne nomme une unité cachée avant sa révélation ; R efface le journal, et
        // la liste des unités déjà révélées repart de zéro.
        var revealed = new HashSet<string>();
        int viewTurns = 0;
        void CheckNoLeak(string when)
        {
            string[] secret = hiddenIds.Where(id => !revealed.Contains(id)).ToArray();
            string[] leaked = secret.Where(id => UiTexts(scene).Any(text => Names(text, id))).ToArray();
            check(leaked.Length == 0,
                $"non-fuite {when} : aucun texte de l'interface (message, indicateur, bandeau, bandeau d'événements, panneau et journal de débogage, légendes, infobulles, étiquette de survol, étiquettes des unités dessinées) ne nomme {string.Join(", ", secret)}"
                + (leaked.Length > 0 ? $" (nommées : {string.Join(", ", leaked)})" : string.Empty));
        }

        CheckNoLeak("au chargement");

        // Panneau de débogage ouvert : il ne montre aucune unité cachée ; la vue normale reste la vue du Joueur.
        Click(root, scene.Interface.DebugButton.GetGlobalRect().GetCenter());
        await settle("i3-debug-ouvert");
        check(scene.DebugVisible && Ids(scene.DrawnUnits) == "H4 P1 P2 P3 P4 P5"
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
        // H1 est révélée par blocage.
        await Select(scene, p1, "i3-essai1-p1");
        ReachableZone zone1 = BattleRules.ComputeReachableZone(scene.State, p1);
        check(scene.Zone is { Accepted: true } shown1 && shown1.Cells.SequenceEqual(zone1.Cells) && zone1.Contains(h1Cell) && zone1.Cells.Count == 66,
            $"essai 1 : P1 sélectionnée, zone du moteur dessinée ({zone1.Cells.Count} cases), la case {h1Cell} de H1, cachée, en fait partie");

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
            && scene.JournalText.EndsWith(BlockedMessage, StringComparison.Ordinal),
            "essai 1, fin naturelle de la relecture, panneau de débogage : valeurs finales rétablies (dernier résultat et journal : compte rendu du moteur ; chemin exécuté « E → E » ; P1 en (3,1), 52 TU ; message de zone du moteur)");
        ReachableZone zone1After = BattleRules.ComputeReachableZone(scene.State, p1);
        check(!scene.Replaying && blockedWalk.Message == BlockedMessage && scene.LastResult == BlockedMessage && scene.MessageText == BlockedMessage
            && scene.Journal[^1] == BlockedMessage && Known(scene.View.Units) == "H1[Obstruction] H4[Declared]" && Ids(scene.DrawnUnits) == Ids(scene.View.Units)
            && IsAt(scene, p1, new GridPosition(3, 1), Direction.E, 52, 96)
            && scene.Interface.ResourcesText == "TU 52 / 60\nÉnergie 96 / 100"
            && scene.EventsText == "Déplacement interrompu au pas 3 : Pas E refusé : le volume de l'unité chevaucherait un obstacle pendant le pas.\n"
                + "Ressources restantes de P1 : 52 / 60 TU, 96 / 100 d'énergie.\nPas 3 : H1 révélée par blocage (translation)."
            && scene.Trace.SequenceEqual([new GridPosition(1, 1), new GridPosition(2, 1), new GridPosition(3, 1)])
            && scene.Zone is { Accepted: true } shown1After && shown1After.Cells.SequenceEqual(zone1After.Cells) && !zone1After.Contains(h1Cell) && zone1After.Cells.Count == 64,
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
            && Known(scene.View.Units) == "H1[Obstruction] H4[Declared]" && scene.DrawnUnits.Any(unit => unit.Id == h1) && scene.Selected == p4,
            $"essai 2 : sélection de P4, puis touche T : tour 2 ({scene.LastResult}) ; H1 reste dessinée, de source blocage");
        await Select(scene, p1, "i3-essai2-p1");
        WalkResult backWalk = await Order(scene, p1, new GridPosition(2, 1), "i3-essai2-pas-1");
        CheckFrame(scene, backWalk, 0, "essai 2", []);
        int journalDuring = scene.Journal.Count;
        string resultDuring = scene.LastResult;
        BattleState stateDuring = scene.State;
        PressKey(root, Key.T, Key.T);
        await settle("i3-essai2-touche-t-pendant-relecture");
        check(!scene.Replaying && ReferenceEquals(scene.State, stateDuring) && scene.State.Turn == 2 && scene.Journal.Count == journalDuring + 1
            && scene.Journal[^1] == resultDuring && scene.LastResult == resultDuring && scene.MessageText == resultDuring,
            "essai 2 : touche T pendant la relecture : la relecture se termine, l'état final s'affiche, le compte rendu du moteur entre alors au journal et au message ; aucune fin de phase n'est envoyée au moteur (tour 2, aucune autre ligne au journal)");
        check(scene.HudText.Contains($"Dernier résultat : {resultDuring}\n", StringComparison.Ordinal)
            && scene.HudText.Contains("Chemin exécuté : W\n", StringComparison.Ordinal) && scene.JournalText.EndsWith(resultDuring, StringComparison.Ordinal),
            "essai 2, fin forcée de la relecture : le panneau de débogage reprend ses valeurs finales (dernier résultat et journal : compte rendu du moteur ; chemin exécuté « W »)");
        const string BackMessage = "P1 : Destination (2,1) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H1 n'est plus visible.";
        Move(root, Aim(scene, h1Cell));
        await settle("i3-essai2-disparition");
        check(backWalk.Message == BackMessage && scene.LastResult == BackMessage && backWalk.Steps[0].Outcome.Rotation == RotationSense.Clockwise
            && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != h1)
            && IsAt(scene, p1, new GridPosition(2, 1), Direction.W, 56, 98)
            && scene.EventsText == "Événements de l'ordre de P1 :\nPas 1 : H1 n'est plus visible."
            && scene.Hovered == h1Cell && scene.HoverDetailText.Length == 0
            && BattleRules.CheckSelection(scene.State, h1).Refusal == BattleCommandRefusal.UnknownUnit,
            $"essai 2 : P1 → (2,1), demi-tour horaire puis pas W : {BackMessage} P1 en (2,1), face W, 56 TU et 98 d'énergie ; H1 n'est plus dessinée ; survol de son ancienne case {h1Cell} : sol, sans étiquette ni marque ; le moteur la traite de nouveau comme inconnue");

        // Essai 3 : corps caché traversé, en un ordre, rejoué pas à pas : N2 montrée pendant le pas 2, puis retirée.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai3-touche-r");
        revealed.Clear();
        check(scene.Scenario == BattleScenarios.Hidden && scene.State.Turn == 1 && Known(scene.View.Units) == "H4[Declared]" && scene.Selected is null
            && scene.EventsText.Length == 0 && scene.LastResult.StartsWith("Bataille à unités cachées réinitialisée (touche R).", StringComparison.Ordinal),
            "touche R : bataille à unités cachées réinitialisée ; H4 seule connue, bandeau d'événements masqué");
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
            && Known(scene.DisplayedUnits) == "H4[Declared,Contact]";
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
            && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != n2)
            && IsAt(scene, p2, new GridPosition(4, 4), Direction.E, 8, 92) && scene.Interface.ResourcesText == "TU 8 / 24\nÉnergie 92 / 100"
            && scene.EventsText == "Événements de l'ordre de P2 :\nPas 2 : N2 rencontrée (translation).\nPas 3 : N2 n'est plus visible.",
            $"essai 3, état final : P2 en (4,4), 8 / 24 TU, 92 / 100 d'énergie ; N2 n'est plus dessinée ; bandeau d'événements et journal : messages du moteur ({CorpseMessage})");
        revealed.Add("N2");
        CheckNoLeak("après l'essai 3");

        // Essai 3, variante en deux ordres : arrêt sur le corps, visible au contact, à travers la fin de tour ; départ.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai3-variante-touche-r");
        revealed.Clear();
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
            && scene.Journal[^1] == stopWalk.Message,
            "essai 3 (variante) : clic sur le bouton Fin de tour pendant la relecture : la relecture se termine ; aucune fin de phase n'est envoyée au moteur (tour 1, seul le compte rendu de l'ordre entre au journal)");
        Move(root, Aim(scene, new GridPosition(2, 4)));
        await settle("i3-essai3-variante-n2-contact");
        check(Known(scene.View.Units) == "H4[Declared] N2[Contact]" && scene.DrawnUnits.Any(unit => unit.Id == n2)
            && scene.LastResult == stopWalk.Message && stopWalk.Message.EndsWith(" Pas 2 : N2 rencontrée (translation).", StringComparison.Ordinal)
            && scene.HoverDetailText.Contains("N2 — Neutre\nmorte, couchée\nSource : contact", StringComparison.Ordinal)
            && !scene.HoverDetailText.Contains("rencontre", StringComparison.Ordinal),
            $"essai 3 (variante) : P2 → (2,4), arrêt sur le corps : N2 reste dessinée après la relecture, de source contact ({stopWalk.Message})");
        revealed.Add("N2");
        PressKey(root, Key.T, Key.T);
        await settle("i3-essai3-variante-fin-de-tour");
        check(scene.State.Turn == 2 && Known(scene.View.Units) == "H4[Declared] N2[Contact]" && scene.DrawnUnits.Any(unit => unit.Id == n2) && scene.Selected == p2,
            "essai 3 (variante) : touche T : tour 2 ; N2 reste dessinée, de source contact, P2 toujours sélectionnée");
        WalkResult leaveWalk = await Order(scene, p2, new GridPosition(4, 4), "i3-essai3-variante-depart-pas-1");
        CheckFrame(scene, leaveWalk, 0, "essai 3 (variante, départ)", []);
        scene.FinishReplay();
        await settle("i3-essai3-variante-depart");
        const string LeaveMessage = "P2 : Destination (4,4) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 1 : N2 n'est plus visible.";
        check(!scene.Replaying && scene.LastResult == LeaveMessage && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != n2),
            $"essai 3 (variante) : P2 → (4,4) : N2 disparaît au pas 1, sans marque ; fin forcée de la relecture : état final ({LeaveMessage})");
        await Unturn(scene, "i3-essai3-variante-vue-retour");
        CheckNoLeak("après la variante de l'essai 3");

        // Essai 4 : unité longée, à horloge réelle (mesure de la durée), puis maintenue par P3 ; départ de P3.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai4-touche-r");
        revealed.Clear();
        await Select(scene, p4, "i3-essai4-p4");
        BattleState skirtInput = scene.State;
        var engineWatch = Stopwatch.StartNew();
        WalkResult skirtWalk = BattleRules.OrderWalk(skirtInput, p4, new GridPosition(9, 3));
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
        int skirtSteps = skirtWalk.Steps.Count;
        double replayMs = totalMs - clickMs;
        GD.Print($"SMOKE INFO : ordre de P4 vers (9,3) avec relecture ({skirtSteps} pas de {BattleScene.ReplayStepSeconds * 1000:0} ms) : ordre seul au moteur (hors interface, appel de contrôle) {engineMs:0} ms ; clic traité par l'interface (ordre du moteur, zone, affichage) en {clickMs:0} ms ; relecture achevée seule {replayMs:0} ms plus tard ; total {totalMs:0} ms ; {samples.Count} images échantillonnées");
        check(!scene.Replaying && skirtSteps == 4 && samples.Count > 0
            && samples.Select(sample => sample.Step).Distinct().Order().SequenceEqual(Enumerable.Range(0, skirtSteps))
            && samples.Zip(samples.Skip(1)).All(pair => pair.Second.Step >= pair.First.Step)
            && samples.All(sample => sample.H2Shown == (sample.Step >= 1))
            && replayMs >= (skirtSteps * BattleScene.ReplayStepSeconds * 1000) - 50 && replayMs < (skirtSteps * BattleScene.ReplayStepSeconds * 1000) + 3000,
            $"essai 4, relecture à horloge réelle : les {skirtSteps} pas de P4 vers (9,3) montrés dans l'ordre, chacun pendant au moins une image ; H2 montrée à partir du pas 2 ; relecture achevée d'elle-même, en au moins {skirtSteps} × {BattleScene.ReplayStepSeconds * 1000:0} ms et sans retard de plus de 3 s");
        await settle("i3-essai4-h2-longee");
        const string SkirtMessage = "P4 : Destination (9,3) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. Pas 2 : H2 rencontrée (translation).";
        check(skirtWalk.Message == SkirtMessage && scene.LastResult == SkirtMessage && Known(scene.View.Units) == "H2[Contact] H4[Declared]"
            && scene.DrawnUnits.Any(unit => unit.Id == h2) && IsAt(scene, p4, new GridPosition(9, 3), Direction.E, 44, 92)
            && skirtWalk.Steps[1].Encountered is [{ Portion: StepPortion.FirstTranslation }]
            && scene.EventsText == "Événements de l'ordre de P4 :\nPas 2 : H2 rencontrée (translation).",
            $"essai 4 : P4 → (9,3), H2 rencontrée au pas 2 (translation), maintenue par P4 et P3, puis par P3 seul : dessinée après la relecture, de source contact ; P4 : 44 TU, 92 d'énergie ({SkirtMessage})");
        revealed.Add("H2");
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
            && scene.EventsText == "Événements de l'ordre de P3 :\nPas 1 : H2 n'est plus visible.",
            $"essai 4 : P3 → (7,6) : H2, qu'aucune unité du Joueur ne touche plus, disparaît, sans marque ({AwayMessage})");
        CheckNoLeak("après l'essai 4");

        // Essai 5 : approche sans rencontre, en diagonale, puis contact frontal à l'arrivée.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai5-touche-r");
        revealed.Clear();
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
            $"essai 5 : P4 → (7,2) par NE (passage E : trace de la relecture au pas 1 par (6,3) jusqu'à (6,2)) puis E, sans rencontre ; trace finale (5,3) (6,3) (6,2) (7,2) ; bandeau d'événements masqué ({approachWalk.Message})");
        WalkResult frontWalk = await Order(scene, p4, new GridPosition(7, 3), "i3-essai5-contact-frontal-pas-1");
        CheckFrame(scene, frontWalk, 0, "essai 5 (contact frontal)", [new PortionMark(StepPortion.FirstTranslation, new GridPosition(7, 2), new GridPosition(7, 3))]);
        scene.AdvanceReplay();
        await settle("i3-essai5-contact-frontal");
        const string FrontMessage = "P4 : Destination (7,3) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 rencontrée (translation).";
        check(!scene.Replaying && scene.LastResult == FrontMessage && frontWalk.Steps[0].Outcome.Rotation == RotationSense.Clockwise
            && Known(scene.View.Units) == "H2[Contact] H4[Declared]" && scene.DrawnUnits.Any(unit => unit.Id == h2)
            && IsAt(scene, p4, new GridPosition(7, 3), Direction.S, 46, 93),
            $"essai 5 : P4 → (7,3), rotation horaire de E à S puis translation : H2 rencontrée à l'arrivée, maintenue au contact ({FrontMessage})");
        revealed.Add("H2");
        CheckNoLeak("après l'essai 5");

        // Essai 6 : pas diagonal aux deux branches bloquées ; seule la première portion bloquée révèle.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai6-touche-r");
        revealed.Clear();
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
            && Known(scene.View.Units) == "H3[Obstruction] H4[Declared]" && IsAt(scene, p2, new GridPosition(0, 4), Direction.E, 24, 100)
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
            && Known(scene.View.Units) == "H3[Obstruction] H4[Declared] N1[Obstruction]",
            $"essai 6 : même ordre, replanifié avec H3 connue : passage E retenu ; N1, qui bloque la seconde branche, est révélée à son tour ({secondBranch.Message})");
        revealed.Add("N1");
        await Unturn(scene, "i3-essai6-vue-retour");
        CheckNoLeak("après l'essai 6");

        // Essai 7 : ordres refusés sans pas ; rien n'est révélé, rien n'est rejoué.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai7-touche-r");
        revealed.Clear();
        await Select(scene, p2, "i3-essai7-p2");
        BattleState beforeRefusals = scene.State;
        WalkResult farWalk = await Order(scene, p2, new GridPosition(9, 4), "i3-essai7-refus-hors-zone");
        check(farWalk.Refusal == BattleCommandRefusal.DestinationOutsideZone
            && scene.LastResult == "Ordre de marche de P2 vers (9,4) refusé : destination hors de la zone atteignable."
            && !scene.Replaying && ReferenceEquals(scene.State, beforeRefusals) && scene.EventsText.Length == 0 && Ids(scene.DrawnUnits) == "H4 P1 P2 P3 P4 P5",
            $"essai 7 : P2 → (9,4), trop loin pour ses 24 TU : refusé, rien n'est rejoué ni révélé ({scene.LastResult})");
        await Select(scene, p5, "i3-essai7-p5");
        WalkResult kneelingWalk = await Order(scene, p5, new GridPosition(0, 1), "i3-essai7-refus-posture");
        check(kneelingWalk.Refusal == BattleCommandRefusal.NotStanding
            && scene.LastResult == "Ordre de marche de P5 vers (0,1) refusé : posture non debout."
            && !scene.Replaying && ReferenceEquals(scene.State, beforeRefusals) && scene.EventsText.Length == 0 && Ids(scene.DrawnUnits) == "H4 P1 P2 P3 P4 P5",
            $"essai 7 : P5, agenouillé, voisin de H3 cachée : ordre refusé, rien n'est rejoué ni révélé ({scene.LastResult})");
        CheckNoLeak("après l'essai 7");

        // Essai 8 : contact dès le départ ; rien n'est révélé tant que P3 ne bouge pas, ni par son pas S.
        PressKey(root, Key.R, Key.R);
        await settle("i3-essai8-touche-r");
        revealed.Clear();
        bool hiddenAtStart = scene.DrawnUnits.All(unit => unit.Id != h2);
        await Select(scene, p3, "i3-essai8-p3");
        WalkResult stillWalk = await Order(scene, p3, new GridPosition(7, 6), "i3-essai8-pas-1");
        CheckFrame(scene, stillWalk, 0, "essai 8", []);
        scene.AdvanceReplay();
        await settle("i3-essai8-contact-initial");
        const string StillMessage = "P3 : Destination (7,6) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie.";
        check(hiddenAtStart && !scene.Replaying && scene.LastResult == StillMessage && stillWalk.Steps[0].Encountered.Count == 0
            && Known(scene.View.Units) == "H4[Declared]" && scene.DrawnUnits.All(unit => unit.Id != h2) && scene.EventsText.Length == 0,
            $"essai 8 : P3, au contact de H2 cachée dès le départ : H2 n'est pas dessinée ; pas S vers (7,6), au contact seulement à l'instant initial : rien n'est révélé ({StillMessage})");
        CheckNoLeak("après l'essai 8");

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
                && battle.EventsText == $"Relecture de l'ordre de {expected.Unit} : pas {index + 1} sur {planned}\n{step.Message}\nClic ou touche : fin de la relecture."
                && battle.MessageText == $"Ordre de marche de {expected.Unit} vers {expected.Destination} : relecture pas à pas."
                && (battle.Journal.Count == 0 || battle.Journal[^1] != expected.Message) && !battle.JournalText.Contains(expected.Message, StringComparison.Ordinal)
                && battle.ReplayPortions.SequenceEqual(portions)
                && step.Encountered.All(met => battle.DisplayedUnits.Single(unit => unit.Id == met.Unit.Id).Bases.Contains(KnowledgeBasis.Encounter)),
                $"{label}, relecture du pas {index + 1} sur {planned} : {walker.Id} en {walker.Position}, face {walker.Orientation} (trace de la relecture jusqu'à cette case, s'il a déjà bougé), {left.Tu} TU et {left.Energy} d'énergie au bandeau ; unités montrées et dessinées : {ids} ; portions marquées : {(portions.Length == 0 ? "aucune" : string.Join(", ", portions.Select(mark => $"{mark.Portion} {mark.From} → {mark.To}")))} ; bandeau d'événements : « {step.Message} » ; message : annonce de la relecture, compte rendu du moteur ni affiché ni au journal avant la fin");
        }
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
    /// Point de l'écran pris dans le volume dessiné d'une unité, donc sur sa silhouette : emprise orientée du moteur, comme
    /// le plateau la dessine, du sol à <paramref name="topMm"/>, à moins de <paramref name="below"/> de cette hauteur.
    /// Parmi les points essayés qui satisfont <paramref name="keep"/>, celui qui est le plus près du centre de la case du
    /// sol sous lui (à z = 0) ; <c>null</c> s'il n'y en a aucun.
    /// </summary>
    private static Vector2? PointOnVolume(BattleScene scene, KnownUnit unit, float topMm, Func<Vector2, bool> keep, float below = 1f)
    {
        float angle = (int)unit.Orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 center = scene.Projection.CellCenterMm(unit.Position);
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

    /// <summary>Profondeur, dans la vue courante, du centre au sol de la case d'une unité (plus grande devant).</summary>
    private static float DepthOf(BattleScene scene, KnownUnit unit) => scene.Projection.Depth(scene.Projection.CellCenterMm(unit.Position));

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
