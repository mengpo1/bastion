using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation du scénario jouable de la touche 0 pour la reptation (MEC-0009, tranche U2 ; M9-C01, M9-C03 à
/// M9-C08, sections 4 et 9) : les situations d'essai qu'un humain rejouera sur le client, certifiées avec les valeurs
/// exactes, sur le scénario <see cref="ObservationScenario"/> inchangé (carte, unités, abri de P4). Écrits par l'agent des
/// tests fonctionnels, distinct du développeur du moteur, depuis la fiche et le mandat ; aucun attendu n'est recopié d'une
/// sortie du moteur sans avoir été confronté à la fiche, à l'oracle d'observation ou à un calcul à la main.
/// </summary>
/// <remarks>
/// <para>
/// <b>Barème du fantassin</b> (profil du scénario ; section 4 de la fiche) : debout 4 TU et 2 d'énergie par pas orthogonal,
/// 6 et 3 en diagonale ; reptation vers l'avant et l'avant-oblique 8 TU et 4 d'énergie (orthogonal), 12 et 6 (diagonal) ;
/// latéral, arrière-oblique et arrière 10 et 5, 15 et 8. Coucher un soldat debout coûte 8 TU, un soldat agenouillé 4 TU ;
/// pivoter coûte 1 TU par huitième ; chaque soldat commence avec 60 TU et 100 d'énergie. La direction du pas est jugée par
/// rapport à l'orientation du corps, qui ne change jamais pendant la reptation.
/// </para>
/// <para>
/// <b>Méthode.</b> Chaque visibilité attendue est d'abord confrontée à l'oracle indépendant (<see cref="ObservationOracle"/>,
/// message « Prémisse du test contredite par l'oracle » : erreur du test), puis au moteur par l'API publique de
/// <see cref="BattleRules"/>. Les états de départ sont obtenus par les commandes du joueur (coucher, pivoter), comme au
/// clavier du client (C, X). Un couché est ancré par la tête : sa case est celle de la tête, et son corps s'étend sur la
/// case arrière (« sous les jambes »), sans la réserver. Repère : colonne vers l'est, ligne vers le sud, cases de 1 500 mm ;
/// un couché orienté E dont la tête est en (c, l) a son corps centré 750 mm à l'ouest du centre de la case, donc en
/// (1 500·c − 750, 1 500·l).
/// </para>
/// </remarks>
public class CrawlScenarioTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SE = Direction.SE;
    private const Direction S = Direction.S;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;
    private const Direction NW = Direction.NW;

    /// <summary>Vues de départ des camps : le Joueur ne voit personne, H3 voit déjà P3, N1 voit le corps C1 et trois Hostiles.</summary>
    private const string NeutralAtStart = "C1[Sight] H1[Sight] H2[Sight] H3[Sight]";

    private static BattleState Scenario() => Start(ObservationScenario.Build());

    private static ObservationOracle ScenarioOracle() => new(ObservationScenario.Map());

    /// <summary>Le soldat se couche (touche C) : action acceptée, posture couchée, coût donné en TU, sans énergie.</summary>
    private static BattleState LieDown(BattleState state, string id, int cost)
    {
        UnitActionResult result = Adopt(state, id, Posture.Prone);
        Assert.True(result.Accepted, result.Message);
        Assert.Equal(new StepCost(cost, 0), result.Cost);
        Assert.StartsWith($"{id} passe en posture couchée ; coût : {cost} TU, 0 d'énergie.", result.Message, StringComparison.Ordinal);
        return result.State;
    }

    private static void AssertOwn(BattleState state, string id, GridPosition cell, Direction orientation, Posture posture, int tu, int energy)
    {
        KnownUnit unit = Own(state, id);
        Assert.Equal((cell, orientation, posture, tu, energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    private static string Costs(WalkResult walk) =>
        string.Join(" ", walk.Steps.Select(step => $"{step.Outcome.Cost!.Value.Tu}/{step.Outcome.Cost.Value.Energy}"));

    /// <summary>Selon l'oracle, le camp Hostile voit-il <paramref name="id"/> après chacun des pas de la marche ?</summary>
    private static bool[] HostileSees(ObservationOracle oracle, BattleState before, WalkResult walk, string id) =>
        [.. walk.Steps.Select(step => oracle.Expect(Physical(before, step.View))[Side.Hostile].ContainsKey(id))];

    /// <summary>
    /// Centre du volume couché ancré par la tête, calculé à la main : centre de la case de la tête, reculé de 750 mm le long
    /// de la face (orientation orthogonale). Valeurs en millimètres.
    /// </summary>
    private static (double X, double Y) BodyCenter(GridPosition head, Direction orientation)
    {
        (int dx, int dy) = orientation switch
        {
            N => (0, -1),
            E => (1, 0),
            S => (0, 1),
            W => (-1, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(orientation)),
        };
        return ((1500.0 * head.Column) - (750.0 * dx), (1500.0 * head.Row) - (750.0 * dy));
    }

    /// <summary>
    /// Aperçu précédant un ordre de reptation, et concordance de l'un avec l'autre : l'aperçu ne modifie rien et se répète ;
    /// mode « reptation », posture couchée, orientation finale égale à celle de départ ; centre et cases du volume final
    /// calculés à la main ; si l'ordre va à son terme (sans interruption ni refus), les ressources, la position, l'orientation
    /// et le volume finals de l'unité sont ceux de l'aperçu, et les cases, pas et passages exécutés sont ceux de l'aperçu.
    /// Chaque pas exécuté est accepté sans rotation, orientation et posture inchangées.
    /// </summary>
    private static (WalkPreview Preview, WalkResult Walk) PreviewThenCrawl(BattleState state, string id, GridPosition destination)
    {
        string known = Known(state);
        KnownUnit before = Own(state, id);
        Assert.Equal(Posture.Prone, before.Posture);
        WalkPreview preview = BattleRules.PreviewWalk(state, Id(id), destination);
        Assert.True(preview.Accepted, preview.Message);
        Assert.Equal(preview.Message, BattleRules.PreviewWalk(state, Id(id), destination).Message);
        Assert.Equal((LocomotionMode.Crawl, Posture.Prone, before.Orientation), (preview.Mode, preview.Posture, preview.FinalOrientation));
        Assert.Equal(destination, preview.Cells[^1]);
        Assert.Equal(before.Position, preview.Route[0]);
        Assert.Equal(destination, preview.Route[^1]);
        Assert.Equal(known, Known(state));

        (double x, double y) = BodyCenter(destination, before.Orientation);
        Assert.Equal(x, preview.FinalBodyCenter!.Value.XMm, 6);
        Assert.Equal(y, preview.FinalBodyCenter.Value.YMm, 6);
        (int columns, int rows) = before.Orientation.Offset();
        Assert.Equal([destination, At(destination.Column - columns, destination.Row - rows)], preview.FinalCells);

        WalkResult walk = Walk(state, id, destination);
        Assert.True(walk.Accepted, walk.Message);
        GridPosition[] executed = [.. walk.Order!.Execution!.Steps.Select(step => step.State.Position)];
        Assert.Equal(preview.Cells.Take(executed.Length), executed);
        Assert.Equal(preview.Path!.Steps.Take(executed.Length), walk.Steps.Select(step => step.Outcome.Direction));
        Assert.Equal(preview.Passages.Take(executed.Length), walk.Steps.Select(step => step.Passage));
        Assert.All(walk.Order.Execution.Steps, step =>
        {
            Assert.Equal(RotationSense.None, step.Rotation);
            Assert.Equal(before.Orientation, step.State.Orientation);
        });
        KnownUnit after = Own(walk.State, id);
        Assert.Equal((Posture.Prone, before.Orientation), (after.Posture, after.Orientation));
        if (walk.Interruption is null && walk.Order.Execution.Completed)
        {
            Assert.Equal(preview.Cells, executed);
            Assert.Equal((destination, preview.TuRemaining, preview.EnergyRemaining), (after.Position, after.Resources!.Tu, after.Resources.Energy));
            Assert.Equal(preview.Path.Tu, before.Resources!.Tu - after.Resources.Tu);
            Assert.Equal(preview.Path.Energy, before.Resources.Energy - after.Resources.Energy);
            Assert.Equal(preview.FinalCells, BattleRules.UnitCells(after));
            GroundPoint center = BattleRules.BodyCenter(after, 1500);
            Assert.Equal(preview.FinalBodyCenter!.Value.XMm, center.XMm, 6);
            Assert.Equal(preview.FinalBodyCenter.Value.YMm, center.YMm, 6);
        }

        return (preview, walk);
    }

    // ================================================================================================
    // (a) Progression vers l'avant, à couvert, orientation conservée à chaque pas
    // ================================================================================================

    /// <summary>
    /// Progression vers l'avant à couvert, par le flanc nord de la ferme. P1 se couche (8 TU ; restent 52 TU et 100
    /// d'énergie), face à l'est, tête en (1,1), corps sur (0,1). L'aperçu au survol de (7,1) annonce six pas vers l'est, 48
    /// TU et 24 d'énergie (restent 4 TU et 76 d'énergie), orientation finale E, volume final tête (7,1), jambes (6,1),
    /// centre en (9 750, 1 500). L'ordre débite six fois 8 TU et 4 d'énergie ; l'orientation est E avant, pendant et après,
    /// la posture reste couchée ; selon l'oracle, aucun Hostile ne voit P1 à aucun pas ; C1 et N1 sont repérés au premier pas
    /// seulement, sans interruption (non Hostiles pour C1 mort, N1 civil) ; H1, qui n'apparaît qu'en (8,1), n'est pas
    /// atteignable (56 TU requises). Le moteur le confirme case par case, par six ordres d'un pas.
    /// </summary>
    [Fact]
    public void P1CrawlsForwardAlongTheNorthFlank_NeverSeenByAHostile_OrientationKeptAtEveryStep()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P1", 8);
        AssertOwn(prone, "P1", At(1, 1), E, Posture.Prone, 52, 100);
        Assert.Equal([At(1, 1), At(0, 1)], BattleRules.UnitCells(Own(prone, "P1")));
        AssertSides(oracle, prone, "", "P3[Sight]", NeutralAtStart);

        (WalkPreview preview, WalkResult walk) = PreviewThenCrawl(prone, "P1", At(7, 1));

        Assert.Equal(
            "Aperçu de P1 vers (7,1) : reptation (couchée), 6 pas, 48 TU et 24 d'énergie ; restant : 4 TU, 76 d'énergie ; orientation finale E.",
            preview.Message);
        Assert.Equal(Enumerable.Repeat(E, 6), preview.Path!.Steps);
        Assert.Equal((48, 24, 4, 76, E), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));
        Assert.Equal([At(1, 1), At(2, 1), At(3, 1), At(4, 1), At(5, 1), At(6, 1), At(7, 1)], preview.Route);
        Assert.Equal([At(2, 1), At(3, 1), At(4, 1), At(5, 1), At(6, 1), At(7, 1)], preview.Cells);
        Assert.Equal([At(7, 1), At(6, 1)], preview.FinalCells);
        Assert.Equal((9750.0, 1500.0), (preview.FinalBodyCenter!.Value.XMm, preview.FinalBodyCenter.Value.YMm));

        Assert.Equal("8/4 8/4 8/4 8/4 8/4 8/4", Costs(walk));
        Assert.Null(walk.Interruption);
        Assert.Equal(["C1 N1", "", "", "", "", ""], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.Equal(
            "P1 : Destination (7,1) atteinte. Pas exécutés : 6 ; coût : 48 TU, 24 d'énergie. Pas 1 : C1, N1 repérées (vue).",
            walk.Message);
        Assert.Equal(Enumerable.Repeat(E, 6), walk.Order!.Execution!.Steps.Select(step => step.State.Orientation));
        Assert.Equal(Enumerable.Repeat(false, 6), HostileSees(oracle, prone, walk, "P1"));
        Assert.All(walk.Steps, step => Assert.DoesNotContain(step.View.Units, unit => unit.Side == Side.Hostile && unit.Condition == UnitCondition.ConsciousFit));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, prone, step, "P1")));
        AssertOwn(walk.State, "P1", At(7, 1), E, Posture.Prone, 4, 76);
        Assert.Equal([At(7, 1), At(6, 1)], BattleRules.UnitCells(Own(walk.State, "P1")));
        AssertSides(oracle, walk.State, "C1[Sight] N1[Sight]", "P3[Sight]", NeutralAtStart);

        // Un pas de plus (8,1) coûterait 56 TU : refusé hors zone, sans débit, sans révélation.
        WalkPreview beyond = BattleRules.PreviewWalk(prone, Id("P1"), At(8, 1));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, beyond.Refusal);
        Assert.Equal("Aperçu de P1 vers (8,1) indisponible : destination hors de la zone atteignable.", beyond.Message);
        Assert.Same(prone, BattleRules.OrderWalk(prone, Id("P1"), At(8, 1)).State);

        // Moteur seul, un pas à la fois : le camp Hostile ne voit jamais P1, qui garde sa face.
        BattleState stepwise = prone;
        for (int column = 2; column <= 7; column++)
        {
            stepwise = BattleRules.OrderWalk(stepwise, Id("P1"), At(column, 1)).State;
            Assert.Equal("P3[Sight]", Perceived(stepwise.ViewOf(Side.Hostile)));
            Assert.Equal((At(column, 1), E, Posture.Prone), (Own(stepwise, "P1").Position, Own(stepwise, "P1").Orientation, Own(stepwise, "P1").Posture));
        }

        AssertOwn(stepwise, "P1", At(7, 1), E, Posture.Prone, 4, 76);
    }

    // ================================================================================================
    // (b) Recul sous les jambes, sans tourner le dos à la menace
    // ================================================================================================

    /// <summary>
    /// Recul. P3 se couche (8 TU, 52 restants), pivote à droite de deux huitièmes (« P3 tourne vers E, sens horaire ; coût :
    /// 2 TU. H3 repérée (vue). » ; 50 TU) : face à l'est, tête en (2,5), corps sur (1,5), il voit H3. La case sous les jambes
    /// (1,5) est dans sa zone : un recul d'un pas vers l'ouest coûte 10 TU et 5 d'énergie (restent 40 TU et 95 d'énergie), P3
    /// garde sa face est, reste couché, et voit toujours H3 (aucun événement) ; tête en (1,5), jambes en (0,5). Un second recul
    /// vers (0,5) est hors de la zone : les jambes sortiraient de la carte. L'aperçu au survol de (1,5) annonce le centre du
    /// volume final en (750, 7 500) et les cases (1,5) puis (0,5).
    /// </summary>
    [Fact]
    public void P3BacksUpUnderItsLegs_KeepsFacingTheThreat_AndStaysProne()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P3", 8);
        AssertOwn(prone, "P3", At(2, 5), N, Posture.Prone, 52, 100);

        // Deux fois la touche X (pivoter à droite d'un huitième) : NE sans rien découvrir, puis E, où H3 est repérée ; même état que la rotation directe.
        UnitActionResult toNorthEast = Turn(prone, "P3", NE);
        Assert.Equal("P3 tourne vers NE, sens horaire ; coût : 1 TU.", toNorthEast.Message);
        UnitActionResult byKey = Turn(toNorthEast.State, "P3", E);
        Assert.Equal("P3 tourne vers E, sens horaire ; coût : 1 TU. H3 repérée (vue).", byKey.Message);
        AssertOwn(byKey.State, "P3", At(2, 5), E, Posture.Prone, 50, 100);

        UnitActionResult turn = Turn(prone, "P3", E);
        Assert.Equal("P3 tourne vers E, sens horaire ; coût : 2 TU. H3 repérée (vue).", turn.Message);
        Assert.Equal(new StepCost(2, 0), turn.Cost);
        BattleState facing = turn.State;
        AssertOwn(facing, "P3", At(2, 5), E, Posture.Prone, 50, 100);
        Assert.Equal([At(2, 5), At(1, 5)], BattleRules.UnitCells(Own(facing, "P3")));
        string hostileBefore = Perceived(facing.ViewOf(Side.Hostile));
        AssertSides(oracle, facing, "H3[Sight]", hostileBefore, NeutralAtStart);

        ReachableZone zone = BattleRules.ComputeReachableZone(facing, Id("P3"));
        Assert.Equal(LocomotionMode.Crawl, zone.Mode);
        Assert.Contains(At(1, 5), zone.Cells);
        Assert.DoesNotContain(At(0, 5), zone.Cells);

        (WalkPreview preview, WalkResult back) = PreviewThenCrawl(facing, "P3", At(1, 5));

        Assert.Equal(
            "Aperçu de P3 vers (1,5) : reptation (couchée), 1 pas, 10 TU et 5 d'énergie ; restant : 40 TU, 95 d'énergie ; orientation finale E.",
            preview.Message);
        Assert.Equal([W], preview.Path!.Steps);
        Assert.Equal([At(2, 5), At(1, 5)], preview.Route);
        Assert.Equal([At(1, 5), At(0, 5)], preview.FinalCells);
        Assert.Equal((750.0, 7500.0), (preview.FinalBodyCenter!.Value.XMm, preview.FinalBodyCenter.Value.YMm));
        Assert.Equal("10/5", Costs(back));
        Assert.Null(back.Interruption);
        Assert.Empty(back.Steps[0].Events);
        Assert.Empty(back.Steps[0].Sighted);
        Assert.Empty(back.Steps[0].Disappeared);
        Assert.Equal("P3 : Destination (1,5) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie.", back.Message);
        Assert.Empty(StepDifferences(oracle, facing, back.Steps[0], "P3"));
        AssertOwn(back.State, "P3", At(1, 5), E, Posture.Prone, 40, 95);
        AssertSides(oracle, back.State, "H3[Sight]", null, NeutralAtStart);
        Assert.Equal("H3[Sight]", Known(back.State));

        // Une fois la tête en (1,5), les jambes sont au bord de la carte : plus de recul possible, et l'ordre est refusé sans débit.
        WalkResult beyond = BattleRules.OrderWalk(back.State, Id("P3"), At(0, 5));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, beyond.Refusal);
        Assert.Same(back.State, beyond.State);
        AssertOwn(beyond.State, "P3", At(1, 5), E, Posture.Prone, 40, 95);
    }

    /// <summary>
    /// Recul de P1 après une avance, vers la case sous les jambes. P1 couché (52 TU), tête en (1,1) face à l'est, rampe jusqu'en
    /// (4,1) (trois pas de 8 TU et 4 d'énergie : 28 TU et 88 d'énergie restants ; corps sur (3,1)), puis recule d'un pas vers (3,1),
    /// la case sous ses jambes : 10 TU et 5 d'énergie (18 TU et 83 d'énergie), tête en (3,1), jambes en (2,1), face à l'est. Un
    /// recul de deux pas vers (2,1), depuis (4,1), coûte 20 TU et 10 d'énergie (restent 8 TU et 78 d'énergie).
    /// </summary>
    [Fact]
    public void P1CrawlsForwardThenBacksUp_BackwardStepsCostTenAndFive_FacingNeverChanges()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P1", 8);

        (_, WalkResult forward) = PreviewThenCrawl(prone, "P1", At(4, 1));

        Assert.Equal("8/4 8/4 8/4", Costs(forward));
        Assert.Equal("P1 : Destination (4,1) atteinte. Pas exécutés : 3 ; coût : 24 TU, 12 d'énergie. Pas 1 : C1, N1 repérées (vue).", forward.Message);
        AssertOwn(forward.State, "P1", At(4, 1), E, Posture.Prone, 28, 88);
        Assert.Equal([At(4, 1), At(3, 1)], BattleRules.UnitCells(Own(forward.State, "P1")));

        (WalkPreview oneBack, WalkResult back) = PreviewThenCrawl(forward.State, "P1", At(3, 1));

        Assert.Equal([W], oneBack.Path!.Steps);
        Assert.Equal((10, 5, 18, 83, E), (oneBack.Path.Tu, oneBack.Path.Energy, oneBack.TuRemaining, oneBack.EnergyRemaining, oneBack.FinalOrientation!.Value));
        Assert.Equal([At(3, 1), At(2, 1)], oneBack.FinalCells);
        Assert.Equal("10/5", Costs(back));
        Assert.Equal("P1 : Destination (3,1) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie.", back.Message);
        Assert.Empty(StepDifferences(oracle, forward.State, back.Steps[0], "P1"));
        AssertOwn(back.State, "P1", At(3, 1), E, Posture.Prone, 18, 83);
        Assert.Equal(new[] { false }, HostileSees(oracle, forward.State, back, "P1"));

        (WalkPreview twoBack, WalkResult backTwice) = PreviewThenCrawl(forward.State, "P1", At(2, 1));

        Assert.Equal([W, W], twoBack.Path!.Steps);
        Assert.Equal((20, 10, 8, 78, E), (twoBack.Path.Tu, twoBack.Path.Energy, twoBack.TuRemaining, twoBack.EnergyRemaining, twoBack.FinalOrientation!.Value));
        Assert.Equal("10/5 10/5", Costs(backTwice));
        Assert.Equal(Enumerable.Repeat(E, 2), backTwice.Order!.Execution!.Steps.Select(step => step.State.Orientation));
        AssertOwn(backTwice.State, "P1", At(2, 1), E, Posture.Prone, 8, 78);

        // À l'arrivée de départ, reculer d'une case sortirait les jambes de la carte : hors zone.
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, BattleRules.PreviewWalk(prone, Id("P1"), At(0, 1)).Refusal);
    }

    // ================================================================================================
    // (c) Déplacement latéral
    // ================================================================================================

    /// <summary>
    /// Déplacement latéral, face au nord. P3 couché (52 TU) rampe de trois cases vers l'est, jusqu'en (5,5) : trois pas latéraux
    /// de 10 TU et 5 d'énergie (30 TU et 15 d'énergie ; restent 22 TU et 85 d'énergie), orientation N à chaque pas, tête en
    /// (5,5), jambes en (5,6) ; P3 ne découvre rien, sa vue restant tournée vers le nord. Un pas vers l'ouest, vers (1,5), coûte aussi
    /// 10 TU et 5 d'énergie : le latéral est symétrique.
    /// </summary>
    [Fact]
    public void P3CrawlsSideways_LateralStepsCostTenAndFive_ViewStaysNorth()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P3", 8);

        (WalkPreview preview, WalkResult east) = PreviewThenCrawl(prone, "P3", At(5, 5));

        Assert.Equal(
            "Aperçu de P3 vers (5,5) : reptation (couchée), 3 pas, 30 TU et 15 d'énergie ; restant : 22 TU, 85 d'énergie ; orientation finale N.",
            preview.Message);
        Assert.Equal([E, E, E], preview.Path!.Steps);
        Assert.Equal([At(5, 5), At(5, 6)], preview.FinalCells);
        Assert.Equal((7500.0, 8250.0), (preview.FinalBodyCenter!.Value.XMm, preview.FinalBodyCenter.Value.YMm));
        Assert.Equal("10/5 10/5 10/5", Costs(east));
        Assert.Null(east.Interruption);
        Assert.Equal(["", "", ""], walkSighted(east));
        Assert.Equal(Enumerable.Repeat(N, 3), east.Order!.Execution!.Steps.Select(step => step.State.Orientation));
        Assert.All(east.Steps, step => Assert.Empty(StepDifferences(oracle, prone, step, "P3")));
        Assert.Equal("P3 : Destination (5,5) atteinte. Pas exécutés : 3 ; coût : 30 TU, 15 d'énergie.", east.Message);
        AssertOwn(east.State, "P3", At(5, 5), N, Posture.Prone, 22, 85);
        Assert.Equal("", Known(east.State));

        (WalkPreview west, WalkResult toWest) = PreviewThenCrawl(prone, "P3", At(1, 5));

        Assert.Equal([W], west.Path!.Steps);
        Assert.Equal((10, 5, 42, 95, N), (west.Path.Tu, west.Path.Energy, west.TuRemaining, west.EnergyRemaining, west.FinalOrientation!.Value));
        AssertOwn(toWest.State, "P3", At(1, 5), N, Posture.Prone, 42, 95);

        static string[] walkSighted(WalkResult walk) => [.. walk.Steps.Select(step => Ids(step.Sighted))];
    }

    /// <summary>
    /// Se décaler derrière la caisse, face à la menace. P4, à genou derrière la caisse (2,7), se couche (4 TU, 56 restants) ;
    /// couché, tête en (1,7), corps sur (0,7), il reste caché de H3 et ne voit rien. Un pas latéral vers le nord, en (1,6), coûte
    /// 10 TU et 5 d'énergie : P4 sort de l'ombre de la caisse, H3 est repérée (vue), et H3 voit P4 (oracle). Le pas latéral
    /// de retour vers le sud, en (1,7), coûte encore 10 TU et 5 d'énergie (restent 36 TU et 90 d'énergie) : « Pas 1 : H3 n'est plus
    /// visible. », P4 est de nouveau invisible pour H3 et ne connaît plus personne. Face à l'est tout du long.
    /// </summary>
    [Fact]
    public void P4ProneStepsOutOfTheCrateShadowAndBack_IsSeenOnlyWhileExposed_FacingEastThroughout()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P4", 4);
        AssertOwn(prone, "P4", At(1, 7), E, Posture.Prone, 56, 100);
        AssertSides(oracle, prone, "", "P3[Sight]", NeutralAtStart);

        (WalkPreview out1, WalkResult peek) = PreviewThenCrawl(prone, "P4", At(1, 6));

        Assert.Equal([N], out1.Path!.Steps);
        Assert.Equal((10, 5, 46, 95, E), (out1.Path.Tu, out1.Path.Energy, out1.TuRemaining, out1.EnergyRemaining, out1.FinalOrientation!.Value));
        Assert.Equal([At(1, 6), At(0, 6)], out1.FinalCells);
        Assert.Equal("P4 : Destination (1,6) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie. Pas 1 : H3 repérée (vue).", peek.Message);
        Assert.Equal(new[] { true }, HostileSees(oracle, prone, peek, "P4"));
        Assert.Empty(StepDifferences(oracle, prone, peek.Steps[0], "P4"));
        AssertOwn(peek.State, "P4", At(1, 6), E, Posture.Prone, 46, 95);
        AssertSides(oracle, peek.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview back1, WalkResult hidden) = PreviewThenCrawl(peek.State, "P4", At(1, 7));

        Assert.Equal([S], back1.Path!.Steps);
        Assert.Equal((10, 5, 36, 90, E), (back1.Path.Tu, back1.Path.Energy, back1.TuRemaining, back1.EnergyRemaining, back1.FinalOrientation!.Value));
        Assert.Equal([At(1, 7), At(0, 7)], back1.FinalCells);
        Assert.Equal("P4 : Destination (1,7) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie. Pas 1 : H3 n'est plus visible.", hidden.Message);
        Assert.Equal(["Pas 1 : H3 n'est plus visible."], hidden.Steps[0].Events);
        Assert.Equal(new[] { false }, HostileSees(oracle, peek.State, hidden, "P4"));
        AssertOwn(hidden.State, "P4", At(1, 7), E, Posture.Prone, 36, 90);
        AssertSides(oracle, hidden.State, "", "P3[Sight]", NeutralAtStart);
        Assert.Equal("", Known(hidden.State));
    }

    // ================================================================================================
    // (d) Oblique : pas en L, passage retenu
    // ================================================================================================

    /// <summary>
    /// Oblique en L, passage retenu. P4 couché (56 TU), face à l'est, tête en (1,7) : vers le sud-est, (2,8), le passage par l'est
    /// serait la caisse (2,7) ; le moteur retient le passage par le sud, (1,8), puis va à l'est. Pas SE, avant-oblique (r = 1) : 12
    /// TU et 6 d'énergie en diagonale, restent 44 TU et 94 d'énergie ; tête en (2,8), jambes en (1,8), orientation E ; H1 et H3 sont
    /// repérés (vue) à ce pas. Vers le nord-est, (2,6), le passage est le nord (priorité N, E, S, W), (1,6) : 12 TU et 6
    /// d'énergie, H3 seule repérée.
    /// </summary>
    [Fact]
    public void P4CrawlsObliquelyInAnL_TheCrateForcesThePassageSouth_AndTheFacingIsKept()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P4", 4);

        (WalkPreview south, WalkResult toSouthEast) = PreviewThenCrawl(prone, "P4", At(2, 8));

        Assert.Equal(
            "Aperçu de P4 vers (2,8) : reptation (couchée), 1 pas, 12 TU et 6 d'énergie ; restant : 44 TU, 94 d'énergie ; orientation finale E.",
            south.Message);
        Assert.Equal([SE], south.Path!.Steps);
        Assert.Equal([S], south.Passages.Select(passage => passage!.Value));
        Assert.Equal([At(1, 7), At(1, 8), At(2, 8)], south.Route);
        Assert.Equal([At(2, 8), At(1, 8)], south.FinalCells);
        Assert.Equal((2250.0, 12000.0), (south.FinalBodyCenter!.Value.XMm, south.FinalBodyCenter.Value.YMm));
        Assert.Equal("12/6", Costs(toSouthEast));
        Assert.Equal([S], toSouthEast.Steps.Select(step => step.Passage!.Value));
        Assert.Equal("H1 H3", Ids(toSouthEast.Steps[0].Sighted));
        Assert.Null(toSouthEast.Interruption);
        Assert.Equal("P4 : Destination (2,8) atteinte. Pas exécutés : 1 ; coût : 12 TU, 6 d'énergie. Pas 1 : H1, H3 repérées (vue).", toSouthEast.Message);
        Assert.Empty(StepDifferences(oracle, prone, toSouthEast.Steps[0], "P4"));
        Assert.Equal(new[] { true }, HostileSees(oracle, prone, toSouthEast, "P4"));
        AssertOwn(toSouthEast.State, "P4", At(2, 8), E, Posture.Prone, 44, 94);

        (WalkPreview north, WalkResult toNorthEast) = PreviewThenCrawl(prone, "P4", At(2, 6));

        Assert.Equal([NE], north.Path!.Steps);
        Assert.Equal([N], north.Passages.Select(passage => passage!.Value));
        Assert.Equal([At(1, 7), At(1, 6), At(2, 6)], north.Route);
        Assert.Equal("12/6", Costs(toNorthEast));
        Assert.Equal("H3", Ids(toNorthEast.Steps[0].Sighted));
        AssertOwn(toNorthEast.State, "P4", At(2, 6), E, Posture.Prone, 44, 94);
    }

    /// <summary>
    /// Avant-oblique et arrière-oblique d'un corps orienté au nord. P3 couché (52 TU), face au nord, tête en (2,5), jambes en
    /// (2,6) : vers le nord-est, (3,4), le pas est avant-oblique (r = 1), 12 TU et 6 d'énergie, par le passage nord ; vers le
    /// sud-est, (3,6), le pas est arrière-oblique (r = 3), 15 TU et 8 d'énergie, par le passage est (priorité N, E, S, W). La
    /// face reste N dans les deux cas.
    /// </summary>
    [Fact]
    public void P3ForwardObliqueCostsTwelveAndSix_BackwardObliqueFifteenAndEight_FacingNorthKept()
    {
        BattleState state = Scenario();
        BattleState prone = LieDown(state, "P3", 8);

        (WalkPreview forward, WalkResult toNorthEast) = PreviewThenCrawl(prone, "P3", At(3, 4));

        Assert.Equal([NE], forward.Path!.Steps);
        Assert.Equal([N], forward.Passages.Select(passage => passage!.Value));
        Assert.Equal((12, 6, 40, 94, N), (forward.Path.Tu, forward.Path.Energy, forward.TuRemaining, forward.EnergyRemaining, forward.FinalOrientation!.Value));
        Assert.Equal([At(3, 4), At(3, 5)], forward.FinalCells);
        AssertOwn(toNorthEast.State, "P3", At(3, 4), N, Posture.Prone, 40, 94);

        (WalkPreview backward, WalkResult toSouthEast) = PreviewThenCrawl(prone, "P3", At(3, 6));

        Assert.Equal([SE], backward.Path!.Steps);
        Assert.Equal([E], backward.Passages.Select(passage => passage!.Value));
        Assert.Equal((15, 8, 37, 92, N), (backward.Path.Tu, backward.Path.Energy, backward.TuRemaining, backward.EnergyRemaining, backward.FinalOrientation!.Value));
        Assert.Equal([At(2, 5), At(3, 5), At(3, 6)], backward.Route);
        Assert.Equal([At(3, 6), At(3, 7)], backward.FinalCells);
        AssertOwn(toSouthEast.State, "P3", At(3, 6), N, Posture.Prone, 37, 92);
    }

    /// <summary>
    /// Tableau des huit directions pour P3 couché face à l'est (50 TU et 100 d'énergie après deux huitièmes de tour) : avant
    /// 8 et 4 ; avant-obliques NE et SE 12 et 6 ; latéraux N et S 10 et 5 ; arrière W 10 et 5 ; arrière-obliques NW et SW 15 et
    /// 8. Chaque pas conserve la face est ; les pas sont exécutés l'un après l'autre depuis le même état.
    /// </summary>
    [Fact]
    public void P3FacingEast_EightDirectionsCostByRelativeDirection_FacingEastKept()
    {
        BattleState state = Scenario();
        BattleState facing = Turn(LieDown(state, "P3", 8), "P3", E).State;
        AssertOwn(facing, "P3", At(2, 5), E, Posture.Prone, 50, 100);

        var table = new (Direction Step, GridPosition Cell, int Tu, int Energy)[]
        {
            (E, At(3, 5), 8, 4),
            (NE, At(3, 4), 12, 6),
            (SE, At(3, 6), 12, 6),
            (N, At(2, 4), 10, 5),
            (S, At(2, 6), 10, 5),
            (W, At(1, 5), 10, 5),
            (NW, At(1, 4), 15, 8),
            (SW, At(1, 6), 15, 8),
        };
        foreach ((Direction step, GridPosition cell, int tu, int energy) in table)
        {
            (WalkPreview preview, WalkResult walk) = PreviewThenCrawl(facing, "P3", cell);
            Assert.Equal([step], preview.Path!.Steps);
            Assert.Equal((tu, energy), (preview.Path.Tu, preview.Path.Energy));
            AssertOwn(walk.State, "P3", cell, E, Posture.Prone, 50 - tu, 100 - energy);
        }
    }

    // ================================================================================================
    // (e) Refus : les jambes rencontrent un obstacle
    // ================================================================================================

    /// <summary>
    /// Jambes bloquées. P3 couché (52 TU), face au nord, tête en (2,5), jambes en (2,6) : reculer vers le sud, en (2,6), mettrait
    /// ses jambes en (2,7), sur la caisse de 1 300 mm : la case est hors de la zone atteignable. L'ordre et l'aperçu sont refusés
    /// pour ce motif, sans débit (52 TU, 100 d'énergie), sans déplacement, sans rien révéler (Joueur inchangé) ; la même
    /// destination est admise sur une carte identique sans la caisse (prémisse : c'est bien la caisse qui bloque). De même
    /// P4 couché, face à l'est, ne peut pas aller en (3,7), où ses jambes seraient sur la caisse, ni en (0,7), où elles sortiraient
    /// de la carte.
    /// </summary>
    [Fact]
    public void LegsMeetingAnObstacle_RefuseTheDestination_WithoutCostMoveOrReveal()
    {
        BattleState state = Scenario();
        BattleState p3 = LieDown(state, "P3", 8);
        BattleState p4 = LieDown(state, "P4", 4);

        foreach ((BattleState subject, string id, GridPosition cell, int tu) in new[]
        {
            (p3, "P3", At(2, 6), 52),
            (p4, "P4", At(3, 7), 56),
            (p4, "P4", At(0, 7), 56),
        })
        {
            ReachableZone zone = BattleRules.ComputeReachableZone(subject, Id(id));
            Assert.Equal(LocomotionMode.Crawl, zone.Mode);
            Assert.DoesNotContain(cell, zone.Cells);
            WalkResult order = BattleRules.OrderWalk(subject, Id(id), cell);
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, order.Refusal);
            Assert.Equal($"Ordre de marche de {id} vers {cell} refusé : destination hors de la zone atteignable.", order.Message);
            Assert.Same(subject, order.State);
            Assert.Empty(order.Steps);
            WalkPreview preview = BattleRules.PreviewWalk(subject, Id(id), cell);
            Assert.Equal($"Aperçu de {id} vers {cell} indisponible : destination hors de la zone atteignable.", preview.Message);
            Assert.False(preview.Accepted);
            Assert.Null(preview.Path);
            Assert.Empty(preview.FinalCells);
            Assert.Null(preview.FinalBodyCenter);
            Assert.Null(preview.FinalOrientation);
            AssertOwn(order.State, id, Own(subject, id).Position, Own(subject, id).Orientation, Posture.Prone, tu, 100);
            Assert.Equal("", Known(order.State));
        }

        // Prémisse : sans la caisse (2,7), la même destination est admise (mêmes coûts, mêmes unités).
        TacticalMapBuilder builder = new(16, 12, 1500m);
        for (int column = 6; column <= 8; column++)
        {
            for (int row = 2; row <= 5; row++)
            {
                builder.Block(At(column, row));
            }
        }

        for (int column = 3; column <= 12; column++)
        {
            builder.AddWall(At(column, 8), Direction.S, WallType.Standard);
        }

        builder.Block(At(10, 6), ObservationScenario.CrateHeightMm);
        for (int column = 12; column <= 15; column++)
        {
            builder.Block(At(column, 2), ObservationScenario.LowWallHeightMm);
        }

        BattleState withoutCrate = Start(ObservationScenario.Build() with { Map = builder.Build() });
        BattleState p3WithoutCrate = LieDown(withoutCrate, "P3", 8);
        WalkPreview admitted = BattleRules.PreviewWalk(p3WithoutCrate, Id("P3"), At(2, 6));
        Assert.True(admitted.Accepted, admitted.Message);
        Assert.Equal([S], admitted.Path!.Steps);
        Assert.Equal((10, 5), (admitted.Path.Tu, admitted.Path.Energy));
        Assert.Equal([At(2, 6), At(2, 7)], admitted.FinalCells);
    }

    // ================================================================================================
    // (f) Découverte d'une unité inconnue : vue, interruption M7-C08
    // ================================================================================================

    /// <summary>
    /// Découverte et interruption (M7-C08). P4 couché (56 TU), face à l'est, ordre vers (3,6) : l'aperçu prévoit deux pas (NE,
    /// puis E), 20 TU et 10 d'énergie (restent 36 TU et 90 d'énergie), sans nommer H3 que le Joueur ne connaît pas. Au pas
    /// d'indice 0, en (2,6), tête et vue tournées vers l'est, H3 est repérée (vue) : la marche s'interrompt, un pas payé (12 TU et 6
    /// d'énergie ; restent 44 TU et 94 d'énergie), le pas E suivant n'est pas tenté. P4 reste couché, face à l'est, en (2,6).
    /// L'ordre repris vers (6,6) : quatre pas de 8 TU et 4 d'énergie (32 TU et 16 d'énergie ; restent 12 TU et 78 d'énergie),
    /// sans nouvelle interruption puisque H3 est connue, face à l'est ; H3 voit P4 pendant toute la reptation.
    /// </summary>
    [Fact]
    public void P4CrawlIsInterruptedWhenH3IsSighted_OnePaidStep_ThenTheRestOfTheRouteIsCrawled()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P4", 4);

        (WalkPreview preview, WalkResult walk) = PreviewThenCrawl(prone, "P4", At(3, 6));

        Assert.Equal([NE, E], preview.Path!.Steps);
        Assert.Equal([At(2, 6), At(3, 6)], preview.Cells);
        Assert.Equal((20, 10, 36, 90, E), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));
        Assert.DoesNotContain("H3", preview.Message);
        Assert.Equal("12/6", Costs(walk));
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(0, interruption.StepIndex);
        Assert.Equal(["H3"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal((true, false), (walk.Order!.Execution!.Interrupted, walk.Order.Execution.Completed));
        Assert.Equal(
            "P4 : Marche interrompue après le pas 1 : ennemi repéré (H3). Pas exécutés : 1 ; coût : 12 TU, 6 d'énergie. Pas 1 : H3 repérée (vue).",
            walk.Message);
        KnownUnit h3 = Assert.Single(walk.Steps[0].Sighted);
        Assert.Equal(("H3", Side.Hostile, At(12, 7), W, Posture.Standing), (h3.Id.Value, h3.Side, h3.Position, h3.Orientation, h3.Posture));
        Assert.Empty(StepDifferences(oracle, prone, walk.Steps[0], "P4"));
        AssertOwn(walk.State, "P4", At(2, 6), E, Posture.Prone, 44, 94);
        AssertSides(oracle, walk.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview next, WalkResult continued) = PreviewThenCrawl(walk.State, "P4", At(6, 6));

        Assert.Equal(Enumerable.Repeat(E, 4), next.Path!.Steps);
        Assert.Equal((32, 16, 12, 78, E), (next.Path.Tu, next.Path.Energy, next.TuRemaining, next.EnergyRemaining, next.FinalOrientation!.Value));
        Assert.Equal("8/4 8/4 8/4 8/4", Costs(continued));
        Assert.Null(continued.Interruption);
        Assert.Equal("P4 : Destination (6,6) atteinte. Pas exécutés : 4 ; coût : 32 TU, 16 d'énergie.", continued.Message);
        Assert.Equal(Enumerable.Repeat(true, 4), HostileSees(oracle, walk.State, continued, "P4"));
        Assert.All(continued.Steps, step => Assert.Empty(StepDifferences(oracle, walk.State, step, "P4")));
        AssertOwn(continued.State, "P4", At(6, 6), E, Posture.Prone, 12, 78);
        Assert.Equal([At(6, 6), At(5, 6)], BattleRules.UnitCells(Own(continued.State, "P4")));
    }

    /// <summary>
    /// Découverte sans interruption, au dernier pas. P2 couché (52 TU), face à l'est, tête en (1,10), corps sur (0,10), ordre vers
    /// (3,10) : deux pas de 8 TU et 4 d'énergie (16 TU et 8 d'énergie ; restent 36 TU et 92 d'énergie). Au dernier pas, H2 apparaît
    /// au bout du chemin (« Pas 2 : H2 repérée (vue). »), sans interruption puisque la destination est atteinte ; selon l'oracle,
    /// H2 voit P2 couché dès ce pas seulement. L'ordre reste couché et face à l'est.
    /// </summary>
    [Fact]
    public void P2CrawlsDownTheRoad_SightsH2OnTheLastStep_WithoutInterruption()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState prone = LieDown(state, "P2", 8);
        AssertOwn(prone, "P2", At(1, 10), E, Posture.Prone, 52, 100);

        (WalkPreview preview, WalkResult walk) = PreviewThenCrawl(prone, "P2", At(3, 10));

        Assert.Equal([E, E], preview.Path!.Steps);
        Assert.Equal((16, 8, 36, 92, E), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));
        Assert.Equal("8/4 8/4", Costs(walk));
        Assert.Equal(["", "H2"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.Null(walk.Interruption);
        Assert.Equal((true, false), (walk.Order!.Execution!.Completed, walk.Order.Execution.Interrupted));
        Assert.Equal("P2 : Destination (3,10) atteinte. Pas exécutés : 2 ; coût : 16 TU, 8 d'énergie. Pas 2 : H2 repérée (vue).", walk.Message);
        Assert.Equal([false, true], HostileSees(oracle, prone, walk, "P2"));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, prone, step, "P2")));
        AssertOwn(walk.State, "P2", At(3, 10), E, Posture.Prone, 36, 92);
    }

    // ================================================================================================
    // (g) Rotation et posture : actions distinctes, coûts séparés
    // ================================================================================================

    /// <summary>
    /// La rotation est une action à part. P3 couché face au nord (52 TU) : un pas vers l'est est latéral, 10 TU et 5 d'énergie
    /// (restent 42 TU et 95 d'énergie, face N). Pivoter d'abord vers l'est (2 TU) puis ramper vers (3,5) est un pas avant, 8 TU
    /// et 4 d'énergie (restent 42 TU et 96 d'énergie, face E) : même TU totaux, énergie différente, orientation différente. La
    /// reptation ne tourne jamais le corps : pour regarder dans le sens de la marche, il faut pivoter (payant) avant. Se
    /// relever coûte 8 TU et le pas debout 4 TU et 2 d'énergie, orientation du pas : le comportement debout est inchangé.
    /// </summary>
    [Fact]
    public void RotationIsSeparateAndPaid_CrawlNeverTurnsTheBody_StandingWalkStillTurns()
    {
        BattleState state = Scenario();
        BattleState prone = LieDown(state, "P3", 8);

        WalkResult lateral = Walk(prone, "P3", At(3, 5));
        Assert.Equal("P3 : Destination (3,5) atteinte. Pas exécutés : 1 ; coût : 10 TU, 5 d'énergie.", lateral.Message);
        AssertOwn(lateral.State, "P3", At(3, 5), N, Posture.Prone, 42, 95);

        UnitActionResult turn = Turn(prone, "P3", E);
        Assert.Equal(new StepCost(2, 0), turn.Cost);
        AssertOwn(turn.State, "P3", At(2, 5), E, Posture.Prone, 50, 100);
        WalkResult forward = Walk(turn.State, "P3", At(3, 5));
        AssertOwn(forward.State, "P3", At(3, 5), E, Posture.Prone, 42, 96);
        Assert.Equal("8/4", Costs(forward));
        Assert.Equal("P3 : Destination (3,5) atteinte. Pas exécutés : 1 ; coût : 8 TU, 4 d'énergie.", forward.Message);

        UnitActionResult standUp = Adopt(prone, "P3", Posture.Standing);
        Assert.Equal(new StepCost(8, 0), standUp.Cost);
        AssertOwn(standUp.State, "P3", At(2, 5), N, Posture.Standing, 44, 100);
        WalkResult stands = Walk(standUp.State, "P3", At(3, 5));
        Assert.Equal("4/2", Costs(stands));
        AssertOwn(stands.State, "P3", At(3, 5), E, Posture.Standing, 40, 98);
    }

    // ================================================================================================
    // (h) Aperçu et zone : identité avec l'exécution sur toute la zone
    // ================================================================================================

    /// <summary>
    /// Pour chaque case de la zone de reptation de P3 (face au nord), de P4 (face à l'est) et de P1 (face à l'est), l'aperçu de la
    /// zone (<see cref="ReachableZone.PreviewTo"/>) est celui de <see cref="BattleRules.PreviewWalk"/> ; l'ordre, quand il
    /// va à son terme, laisse l'unité couchée, face à son orientation de départ, avec les ressources, la position et le volume
    /// final annoncés (centre du volume et cases des jambes). Le mode de la zone est la reptation.
    /// </summary>
    [Fact]
    public void ZoneCellPreviews_AreThoseOfPreviewWalk_AndMatchTheExecutedOrder()
    {
        BattleState state = Scenario();
        foreach (string id in new[] { "P1", "P3", "P4" })
        {
            BattleState prone = LieDown(state, id, id == "P4" ? 4 : 8);
            ReachableZone zone = BattleRules.ComputeReachableZone(prone, Id(id));
            Assert.Equal(LocomotionMode.Crawl, zone.Mode);
            Assert.NotEmpty(zone.Cells);
            foreach (GridPosition cell in zone.Cells)
            {
                WalkPreview fromZone = zone.PreviewTo(cell);
                WalkPreview direct = BattleRules.PreviewWalk(prone, Id(id), cell);
                Assert.True(fromZone.Accepted, fromZone.Message);
                Assert.Equal(direct.Message, fromZone.Message);
                Assert.Equal(direct.Path!.Steps, fromZone.Path!.Steps);
                Assert.Equal(direct.Passages, fromZone.Passages);
                Assert.Equal(direct.Route, fromZone.Route);
                Assert.Equal(direct.FinalCells, fromZone.FinalCells);
                Assert.Equal(direct.FinalBodyCenter, fromZone.FinalBodyCenter);
                Assert.Equal((LocomotionMode.Crawl, Posture.Prone), (fromZone.Mode, fromZone.Posture));
                PreviewThenCrawl(prone, id, cell);
            }
        }
    }
}
