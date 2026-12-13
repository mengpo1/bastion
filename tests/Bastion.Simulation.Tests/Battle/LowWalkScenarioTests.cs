using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation du scénario jouable de la touche 0 pour la marche basse (MEC-0009, tranche U1 ; mandat §8) : les
/// situations d'essai qu'un humain rejouera sur le client, certifiées avec les valeurs exactes. Chaque visibilité
/// attendue est d'abord confrontée à l'oracle indépendant (<see cref="ObservationOracle"/>, message « Prémisse du test
/// contredite par l'oracle » : erreur du test), puis au moteur par l'API publique de <see cref="BattleRules"/>. Aucune
/// valeur n'est reprise de l'étude LOT-1U (§10) : toutes ont été relevées avec le moteur et l'oracle sur le scénario
/// <see cref="ObservationScenario"/>, sans modification de celui-ci.
/// </summary>
/// <remarks>
/// <para>
/// Barème du fantassin (profil du scénario) : marche debout 4 TU et 2 d'énergie par pas orthogonal, 6 TU et 3 d'énergie par
/// pas diagonal ; marche basse (agenouillé) 6 TU et 3 d'énergie, 9 TU et 5 d'énergie. Le changement de posture coûte 4 TU,
/// sans énergie. Le Joueur commence avec 60 TU et 100 d'énergie par unité.
/// </para>
/// <para>
/// <b>Constat sur la caisse</b> (objectif a). À genou, P4 n'est couvert par la caisse (2,7) que sur (1,7) et (0,7) : dès
/// qu'il en sort, vers la ligne 6 ou la ligne 8, H3 le voit (16,5 m, dans son champ, face à l'ouest), tandis que P4, tourné
/// par son pas, ne voit pas H3. La progression à couvert se démontre donc par le flanc nord de P1 (jamais vu d'un Hostile,
/// aucun ennemi vu avant H1), par l'aller-retour (0,7) de P4 et par le retour à l'abri après un coup d'œil.
/// </para>
/// </remarks>
public class LowWalkScenarioTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;

    /// <summary>Vues de départ des camps : le Joueur ne voit personne, H3 voit déjà P3, N1 voit le corps C1 et trois Hostiles.</summary>
    private const string NeutralAtStart = "C1[Sight] H1[Sight] H2[Sight] H3[Sight]";

    private static BattleState Scenario() => Start(ObservationScenario.Build());

    private static ObservationOracle ScenarioOracle() => new(ObservationScenario.Map());

    private static BattleState Posed(BattleState state, string id, Posture posture, int cost)
    {
        UnitActionResult result = Adopt(state, id, posture);
        Assert.True(result.Accepted, result.Message);
        Assert.Equal(new StepCost(cost, 0), result.Cost);
        return result.State;
    }

    private static void AssertOwn(BattleState state, string id, GridPosition cell, Direction orientation, Posture posture, int tu, int energy)
    {
        KnownUnit unit = Own(state, id);
        Assert.Equal((cell, orientation, posture, tu, energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    private static void AssertPreview(WalkPreview preview, IEnumerable<Direction> steps, int tu, int energy, int tuRemaining, int energyRemaining, Direction orientation)
    {
        Assert.Equal(steps, preview.Path!.Steps);
        Assert.Equal((tu, energy, tuRemaining, energyRemaining, orientation), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation));
    }

    private static string Costs(WalkResult walk) =>
        string.Join(" ", walk.Steps.Select(step => $"{step.Outcome.Cost!.Value.Tu}/{step.Outcome.Cost.Value.Energy}"));

    /// <summary>Selon l'oracle, le camp Hostile voit-il <paramref name="id"/> après chacun des pas de la marche ?</summary>
    private static bool[] HostileSees(ObservationOracle oracle, BattleState before, WalkResult walk, string id) =>
        [.. walk.Steps.Select(step => oracle.Expect(Physical(before, step.View))[Side.Hostile].ContainsKey(id))];

    private static bool IsDiagonal(Direction direction) => direction is Direction.NE or Direction.SE or Direction.SW or Direction.NW;

    /// <summary>Barème du fantassin (profil du scénario) pour un pas dans la posture donnée.</summary>
    private static (int Tu, int Energy) StepCostOf(Posture posture, Direction direction) => (posture, IsDiagonal(direction)) switch
    {
        (Posture.Standing, false) => (4, 2),
        (Posture.Standing, true) => (6, 3),
        (Posture.Kneeling, false) => (6, 3),
        (Posture.Kneeling, true) => (9, 5),
        _ => throw new InvalidOperationException("Posture sans marche."),
    };

    /// <summary>
    /// Ordre de marche précédé de son aperçu (M9-C07), et concordance de l'un avec l'autre : l'aperçu ne modifie rien et se
    /// répète ; les cases et les pas exécutés sont le début de ceux de l'aperçu ; la marche menée à terme laisse exactement
    /// les ressources et l'orientation annoncées ; une marche interrompue a payé les seuls pas exécutés, au barème de la
    /// posture, sans que l'aperçu ait anticipé l'interruption.
    /// </summary>
    private static (WalkPreview Preview, WalkResult Walk) PreviewThenWalk(BattleState state, string id, GridPosition destination)
    {
        WalkPreview preview = BattleRules.PreviewWalk(state, Id(id), destination);
        Assert.True(preview.Accepted, preview.Message);
        Assert.Equal(preview.Message, BattleRules.PreviewWalk(state, Id(id), destination).Message);
        KnownUnit before = Own(state, id);
        Assert.Equal(before.Posture == Posture.Kneeling ? LocomotionMode.LowWalk : LocomotionMode.Walk, preview.Mode);
        Assert.Equal(before.Posture, preview.Posture);
        Assert.Equal(destination, preview.Cells[^1]);
        Assert.Equal(before.Position, preview.Route[0]);

        WalkResult walk = Walk(state, id, destination);
        Assert.True(walk.Accepted, walk.Message);
        GridPosition[] executed = [.. walk.Order!.Execution!.Steps.Select(step => step.State.Position)];
        Assert.Equal(preview.Cells.Take(executed.Length), executed);
        Assert.Equal(preview.Path!.Steps.Take(executed.Length), walk.Steps.Select(step => step.Outcome.Direction));
        Assert.Equal(preview.Passages.Take(executed.Length), walk.Steps.Select(step => step.Passage));

        KnownUnit after = Own(walk.State, id);
        int paidTu = 0;
        int paidEnergy = 0;
        foreach (Direction direction in preview.Path.Steps.Take(executed.Length))
        {
            (int tu, int energy) = StepCostOf(before.Posture, direction);
            paidTu += tu;
            paidEnergy += energy;
        }

        Assert.Equal((before.Resources!.Tu - paidTu, before.Resources.Energy - paidEnergy), (after.Resources!.Tu, after.Resources.Energy));
        if (walk.Interruption is null)
        {
            Assert.Equal(preview.Cells, executed);
            Assert.Equal((preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation), (after.Resources.Tu, after.Resources.Energy, after.Orientation));
            Assert.Equal(preview.Path.Tu, paidTu);
            Assert.Equal(preview.Path.Energy, paidEnergy);
        }
        else
        {
            Assert.True(executed.Length < preview.Cells.Count, "L'aperçu n'anticipe pas l'interruption : il décrit la marche entière.");
            Assert.True(after.Resources.Tu > preview.TuRemaining, "Une marche interrompue laisse plus de TU que l'aperçu.");
        }

        return (preview, walk);
    }

    // ================================================================================================
    // (a) Progression agenouillée à couvert, sans redressement
    // ================================================================================================

    /// <summary>
    /// Objectif (a), P4 derrière la caisse (2,7). À genou en (1,7), P4 ne voit rien et n'est vu de personne (H3 voit P3 seul) ;
    /// un pas ouest vers (0,7), dans l'ombre de la caisse, ne change aucune vue (6 TU, 3 d'énergie), le pas retour vers (1,7)
    /// non plus. La caisse ne couvre que l'agenouillé : debout en (1,7), P4 voit H3 et en est vu. Aucun redressement : la
    /// posture reste agenouillée, sans coût de posture.
    /// </summary>
    [Fact]
    public void ObjectiveA_P4StepsWestAndBackBehindTheCrate_KneelingStaysHiddenAndBlind_StandingWouldNot()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        AssertSides(oracle, state, "", "P3[Sight]", NeutralAtStart);

        (WalkPreview preview, WalkResult west) = PreviewThenWalk(state, "P4", At(0, 7));

        Assert.Equal(LocomotionMode.LowWalk, preview.Mode);
        AssertPreview(preview, [W], 6, 3, 54, 97, W);
        Assert.Equal([At(1, 7), At(0, 7)], preview.Route);
        Assert.Equal([false], HostileSees(oracle, state, west, "P4"));
        Assert.Empty(west.Steps[0].Sighted);
        Assert.Null(west.Interruption);
        AssertOwn(west.State, "P4", At(0, 7), W, Posture.Kneeling, 54, 97);
        AssertSides(oracle, west.State, "", "P3[Sight]", NeutralAtStart);
        Assert.Equal("", Known(west.State));

        (WalkPreview back, WalkResult east) = PreviewThenWalk(west.State, "P4", At(1, 7));

        AssertPreview(back, [E], 6, 3, 48, 94, E);
        Assert.Equal([false], HostileSees(oracle, west.State, east, "P4"));
        AssertOwn(east.State, "P4", At(1, 7), E, Posture.Kneeling, 48, 94);
        AssertSides(oracle, east.State, "", "P3[Sight]", NeutralAtStart);

        // Debout (4 TU), la caisse ne couvre plus P4 : il voit H3 par-dessus, et H3 le voit.
        BattleState standing = Posed(state, "P4", Posture.Standing, 4);
        AssertSides(oracle, standing, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);
    }

    /// <summary>
    /// Objectif (a), limite de l'abri : en sortant de l'ombre de la caisse, P4 est vu de H3. Un pas nord vers (1,6) (6 TU, 3
    /// d'énergie, orienté nord) et un pas diagonal vers (2,6) (9 TU, 5 d'énergie, orienté nord-est) laissent P4 aveugle : tourné
    /// vers le nord ou le nord-est, il n'a pas H3 dans son champ de 90 degrés. H3, face à l'ouest, voit P4 à 15 et 16,5 m.
    /// </summary>
    [Fact]
    public void ObjectiveA_P4LeavingTheCrateShadow_IsSeenByH3_WhileSeeingNothing()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        (WalkPreview north, WalkResult toNorth) = PreviewThenWalk(state, "P4", At(1, 6));

        AssertPreview(north, [N], 6, 3, 54, 97, N);
        Assert.Equal([true], HostileSees(oracle, state, toNorth, "P4"));
        AssertSides(oracle, toNorth.State, "", "P3[Sight] P4[Sight]", NeutralAtStart);
        AssertOwn(toNorth.State, "P4", At(1, 6), N, Posture.Kneeling, 54, 97);

        (WalkPreview diagonal, WalkResult toDiagonal) = PreviewThenWalk(state, "P4", At(2, 6));

        AssertPreview(diagonal, [NE], 9, 5, 51, 95, NE);
        Assert.Equal([At(1, 7), At(1, 6), At(2, 6)], diagonal.Route);
        Assert.Equal([true], HostileSees(oracle, state, toDiagonal, "P4"));
        AssertSides(oracle, toDiagonal.State, "", "P3[Sight] P4[Sight]", NeutralAtStart);
        AssertOwn(toDiagonal.State, "P4", At(2, 6), NE, Posture.Kneeling, 51, 95);
    }

    /// <summary>
    /// Objectif (a), flanc nord : P1 s'agenouille (4 TU, il reste 56 TU) puis longe la ferme à genou jusqu'en (7,1), six pas
    /// orthogonaux de 6 TU et 3 d'énergie (36 TU, 18 d'énergie ; restent 20 TU et 82 d'énergie). Selon l'oracle, aucun Hostile ne
    /// voit P1 à aucun pas ; P1 voit C1 et N1 (le corps et le civil, non Hostiles) au premier pas seulement, et aucun ennemi.
    /// Le moteur le confirme case par case, par six ordres d'un pas (vue du camp Hostile après chacun).
    /// </summary>
    [Fact]
    public void ObjectiveA_P1KneelsAndSkirtsTheFarm_NeverSeenByAHostile_SeesNoEnemy()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState kneeling = Posed(state, "P1", Posture.Kneeling, 4);
        AssertOwn(kneeling, "P1", At(1, 1), E, Posture.Kneeling, 56, 100);
        AssertSides(oracle, kneeling, "", "P3[Sight]", NeutralAtStart);

        (WalkPreview preview, WalkResult walk) = PreviewThenWalk(kneeling, "P1", At(7, 1));

        Assert.Equal(LocomotionMode.LowWalk, preview.Mode);
        Assert.Equal(Enumerable.Repeat(E, 6), preview.Path!.Steps);
        Assert.Equal((36, 18, 20, 82, E), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));
        Assert.Equal([At(2, 1), At(3, 1), At(4, 1), At(5, 1), At(6, 1), At(7, 1)], preview.Cells);
        Assert.Equal("6/3 6/3 6/3 6/3 6/3 6/3", Costs(walk));
        Assert.Null(walk.Interruption);
        Assert.Equal(["C1 N1", "", "", "", "", ""], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.All(walk.Steps, step => Assert.DoesNotContain(step.View.Units, unit => unit.Side == Side.Hostile && unit.Condition == UnitCondition.ConsciousFit));
        Assert.Equal(Enumerable.Repeat(false, 6), HostileSees(oracle, kneeling, walk, "P1"));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, kneeling, step, "P1")));
        AssertOwn(walk.State, "P1", At(7, 1), E, Posture.Kneeling, 20, 82);
        AssertSides(oracle, walk.State, "C1[Sight] N1[Sight]", "P3[Sight]", NeutralAtStart);

        // Moteur seul, un pas à la fois : le camp Hostile ne voit jamais P1.
        BattleState stepwise = kneeling;
        for (int column = 2; column <= 7; column++)
        {
            stepwise = BattleRules.OrderWalk(stepwise, Id("P1"), At(column, 1)).State;
            Assert.Equal("P3[Sight]", Perceived(stepwise.ViewOf(Side.Hostile)));
        }

        AssertOwn(stepwise, "P1", At(7, 1), E, Posture.Kneeling, 20, 82);
    }

    /// <summary>
    /// Objectif (a), coup d'œil et retour à l'abri : P4 (agenouillé) sort en (3,6) et découvre H3 (15 TU, 8 d'énergie ; restent
    /// 45 TU et 92 d'énergie), puis revient en (1,7) par (2,6) : deux pas, 6 TU et 3 d'énergie, puis 9 TU et 5 d'énergie
    /// (restent 30 TU et 84 d'énergie), orienté sud-ouest. Au premier pas, tourné vers l'ouest, il perd H3 de vue (« H3 n'est
    /// plus visible ») ; au dernier pas, il rentre dans l'ombre de la caisse et H3 ne le voit plus. P4 n'est jamais debout.
    /// </summary>
    [Fact]
    public void ObjectiveA_P4PeeksAtH3ThenReturnsBehindTheCrate_HiddenAgain_WithoutStandingUp()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        (_, WalkResult peek) = PreviewThenWalk(state, "P4", At(3, 6));
        AssertOwn(peek.State, "P4", At(3, 6), E, Posture.Kneeling, 45, 92);
        AssertSides(oracle, peek.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview preview, WalkResult back) = PreviewThenWalk(peek.State, "P4", At(1, 7));

        AssertPreview(preview, [W, SW], 15, 8, 30, 84, SW);
        Assert.Equal([At(3, 6), At(2, 6), At(1, 6), At(1, 7)], preview.Route);
        Assert.Equal("6/3 9/5", Costs(back));
        Assert.Null(back.Interruption);
        Assert.Equal([true, false], HostileSees(oracle, peek.State, back, "P4"));
        Assert.Equal(["Pas 1 : H3 n'est plus visible."], back.Steps[0].Events);
        Assert.Empty(back.Steps[1].Events);
        Assert.All(back.Steps, step => Assert.Empty(StepDifferences(oracle, peek.State, step, "P4")));
        AssertOwn(back.State, "P4", At(1, 7), SW, Posture.Kneeling, 30, 84);
        AssertSides(oracle, back.State, "", "P3[Sight]", NeutralAtStart);
        Assert.Equal("", Known(back.State));
    }

    // ================================================================================================
    // (b) Découverte progressive d'un ennemi
    // ================================================================================================

    /// <summary>
    /// Objectif (b), P4 à genou, trois ordres. (1) Vers (2,6) : un pas diagonal (9 TU, 5 d'énergie), orienté nord-est, aucun
    /// ennemi vu. (2) Vers (3,6) : un pas est (6 TU, 3 d'énergie), orienté est, H3 repérée au dernier pas. (3) Vers (8,6) : cinq
    /// pas est (30 TU, 15 d'énergie) ; au dernier pas, H1, H2, H4 et N1 (le civil) apparaissent ensemble, sans interruption
    /// puisque la destination est atteinte. La suite des ressources est 60/100, 51/95, 45/92, 15/77. Cumulé, le Joueur voit
    /// H3 d'abord, puis tout le reste d'un coup : les ennemis se découvrent par la vue, pas à pas, dans la posture.
    /// </summary>
    [Fact]
    public void ObjectiveB_P4KneelingDiscoversH3ThenTheEasternEnemies_InThreeOrders()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        (_, WalkResult first) = PreviewThenWalk(state, "P4", At(2, 6));

        Assert.Empty(first.Steps[0].Sighted);
        AssertOwn(first.State, "P4", At(2, 6), NE, Posture.Kneeling, 51, 95);
        AssertSides(oracle, first.State, "", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview secondPreview, WalkResult second) = PreviewThenWalk(first.State, "P4", At(3, 6));

        AssertPreview(secondPreview, [E], 6, 3, 45, 92, E);
        KnownUnit h3 = Assert.Single(second.Steps[0].Sighted);
        Assert.Equal(("H3", Side.Hostile, At(12, 7), W, Posture.Standing), (h3.Id.Value, h3.Side, h3.Position, h3.Orientation, h3.Posture));
        Assert.Null(second.Interruption);
        Assert.Equal("P4 : Destination (3,6) atteinte. Pas exécutés : 1 ; coût : 6 TU, 3 d'énergie. Pas 1 : H3 repérée (vue).", second.Message);
        AssertOwn(second.State, "P4", At(3, 6), E, Posture.Kneeling, 45, 92);
        AssertSides(oracle, second.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview thirdPreview, WalkResult third) = PreviewThenWalk(second.State, "P4", At(8, 6));

        AssertPreview(thirdPreview, Enumerable.Repeat(E, 5), 30, 15, 15, 77, E);
        Assert.Equal(["", "", "", "", "H1 H2 H4 N1"], third.Steps.Select(step => Ids(step.Sighted)));
        Assert.Null(third.Interruption);
        Assert.Equal((true, false), (third.Order!.Execution!.Completed, third.Order.Execution.Interrupted));
        Assert.Equal(Enumerable.Repeat(true, 5), HostileSees(oracle, second.State, third, "P4"));
        Assert.All(third.Steps, step => Assert.Empty(StepDifferences(oracle, second.State, step, "P4")));
        AssertOwn(third.State, "P4", At(8, 6), E, Posture.Kneeling, 15, 77);
        AssertSides(
            oracle,
            third.State,
            "H1[Sight] H2[Sight] H3[Sight] H4[Sight] N1[Sight]",
            "P3[Sight] P4[Sight]",
            "C1[Sight] H1[Sight] H2[Sight] H3[Sight] P4[Sight]");
    }

    /// <summary>
    /// Objectif (b), un seul ordre : P4 vers (3,6) par un pas diagonal puis un pas est (15 TU, 8 d'énergie ; restent 45 TU et
    /// 92 d'énergie, orienté est). Au premier pas, en (2,6) tourné vers le nord-est, H3 n'est pas vue ; au second, en (3,6) tourné vers l'est, H3
    /// est repérée, au dernier pas : pas d'interruption. L'aperçu au survol de (3,6) annonce exactement ce coût.
    /// </summary>
    [Fact]
    public void ObjectiveB_P4OneOrderToTheCourtyardEdge_DiscoversH3OnTheLastStep_PreviewMessageIsExact()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        (WalkPreview preview, WalkResult walk) = PreviewThenWalk(state, "P4", At(3, 6));

        Assert.Equal(
            "Aperçu de P4 vers (3,6) : marche basse (agenouillée), 2 pas, 15 TU et 8 d'énergie ; restant : 45 TU, 92 d'énergie ; orientation finale E.",
            preview.Message);
        AssertPreview(preview, [NE, E], 15, 8, 45, 92, E);
        Assert.Equal([At(1, 7), At(1, 6), At(2, 6), At(3, 6)], preview.Route);
        Assert.Equal([At(2, 6), At(3, 6)], preview.Cells);
        Assert.Equal("9/5 6/3", Costs(walk));
        Assert.Equal(["", "H3"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.Null(walk.Interruption);
        Assert.Equal((true, false), (walk.Order!.Execution!.Completed, walk.Order.Execution.Interrupted));
        Assert.Equal("P4 : Destination (3,6) atteinte. Pas exécutés : 2 ; coût : 15 TU, 8 d'énergie. Pas 2 : H3 repérée (vue).", walk.Message);
        Assert.Equal([true, true], HostileSees(oracle, state, walk, "P4"));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P4")));
        AssertOwn(walk.State, "P4", At(3, 6), E, Posture.Kneeling, 45, 92);
        AssertSides(oracle, walk.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);
    }

    // ================================================================================================
    // (c) Interruption d'une marche basse à la découverte d'un ennemi (M7-C08)
    // ================================================================================================

    /// <summary>
    /// Objectif (c), P4 : l'ordre vers (6,6) prévoit cinq pas (33 TU, 17 d'énergie ; restent 27 TU et 83 d'énergie, orienté est),
    /// sans anticiper la découverte. Il s'arrête après le pas d'indice 1, qui repère H3 : deux pas payés, le diagonal (9 TU, 5
    /// d'énergie) puis l'orthogonal (6 TU, 3 d'énergie), soit 15 TU et 8 d'énergie ; P4 reste agenouillé en (3,6), avec 45 TU et 92
    /// d'énergie, les trois pas suivants non tentés. L'aperçu ne nomme pas H3, que le Joueur ne connaît pas encore. La
    /// marche suivante vers (9,6) s'interrompt de même en (8,6), cinq pas de 6 TU et 3 d'énergie, sur H1, H2 et H4 (N1, civil, ne
    /// compte pas parmi les ennemis).
    /// </summary>
    [Fact]
    public void ObjectiveC_P4LowWalkIsInterruptedWhenAnEnemyIsSighted_PaidStepsAreExact()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        (WalkPreview preview, WalkResult walk) = PreviewThenWalk(state, "P4", At(6, 6));

        AssertPreview(preview, [NE, E, E, E, E], 33, 17, 27, 83, E);
        Assert.DoesNotContain("H3", preview.Message);
        Assert.Equal(2, walk.Steps.Count);
        Assert.Equal("9/5 6/3", Costs(walk));
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(1, interruption.StepIndex);
        Assert.Equal(["H3"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal((true, false), (walk.Order!.Execution!.Interrupted, walk.Order.Execution.Completed));
        Assert.Equal(
            "P4 : Marche interrompue après le pas 2 : ennemi repéré (H3). Pas exécutés : 2 ; coût : 15 TU, 8 d'énergie. Pas 2 : H3 repérée (vue).",
            walk.Message);
        Assert.Equal(["", "H3"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P4")));
        AssertOwn(walk.State, "P4", At(3, 6), E, Posture.Kneeling, 45, 92);
        AssertSides(oracle, walk.State, "H3[Sight]", "P3[Sight] P4[Sight]", NeutralAtStart);

        (WalkPreview nextPreview, WalkResult next) = PreviewThenWalk(walk.State, "P4", At(9, 6));

        AssertPreview(nextPreview, Enumerable.Repeat(E, 6), 36, 18, 9, 74, E);
        Assert.Equal(5, next.Steps.Count);
        Assert.Equal("6/3 6/3 6/3 6/3 6/3", Costs(next));
        WalkInterruption nextInterruption = Assert.IsType<WalkInterruption>(next.Interruption);
        Assert.Equal(4, nextInterruption.StepIndex);
        Assert.Equal(["H1", "H2", "H4"], nextInterruption.Enemies.Select(unit => unit.Value));
        Assert.Equal("H1 H2 H4 N1", Ids(next.Steps[4].Sighted));
        Assert.Equal(
            "P4 : Marche interrompue après le pas 5 : ennemis repérés (H1, H2, H4). Pas exécutés : 5 ; coût : 30 TU, 15 d'énergie. Pas 5 : H1, H2, H4, N1 repérées (vue).",
            next.Message);
        AssertOwn(next.State, "P4", At(8, 6), E, Posture.Kneeling, 15, 77);
        AssertSides(
            oracle,
            next.State,
            "H1[Sight] H2[Sight] H3[Sight] H4[Sight] N1[Sight]",
            "P3[Sight] P4[Sight]",
            "C1[Sight] H1[Sight] H2[Sight] H3[Sight] P4[Sight]");
    }

    /// <summary>
    /// Objectif (c), P1 sur le flanc nord : après s'être agenouillé (4 TU), l'ordre vers (10,1) prévoit neuf pas orthogonaux de
    /// 6 TU et 3 d'énergie (54 TU, 27 d'énergie ; restent 2 TU et 73 d'énergie). Au pas d'indice 6, en (8,1), à l'angle nord-est
    /// de la ferme, H1 est repérée : la marche s'arrête, sept pas payés (42 TU, 21 d'énergie), P1 reste agenouillé en (8,1) avec
    /// 14 TU et 79 d'énergie, les deux derniers pas non tentés. C1 et N1, vus au premier pas, n'interrompent pas.
    /// </summary>
    [Fact]
    public void ObjectiveC_P1LowWalkAlongTheFarm_IsInterruptedAtTheCornerByH1_SevenStepsPaid()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        BattleState kneeling = Posed(state, "P1", Posture.Kneeling, 4);

        (WalkPreview preview, WalkResult walk) = PreviewThenWalk(kneeling, "P1", At(10, 1));

        AssertPreview(preview, Enumerable.Repeat(E, 9), 54, 27, 2, 73, E);
        Assert.Equal(7, walk.Steps.Count);
        Assert.Equal(string.Join(" ", Enumerable.Repeat("6/3", 7)), Costs(walk));
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(6, interruption.StepIndex);
        Assert.Equal(["H1"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal(["C1 N1", "", "", "", "", "", "H1"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.Equal(
            "P1 : Marche interrompue après le pas 7 : ennemi repéré (H1). Pas exécutés : 7 ; coût : 42 TU, 21 d'énergie. Pas 1 : C1, N1 repérées (vue). Pas 7 : H1 repérée (vue).",
            walk.Message);
        Assert.Equal(Enumerable.Repeat(false, 7), HostileSees(oracle, kneeling, walk, "P1"));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, kneeling, step, "P1")));
        AssertOwn(walk.State, "P1", At(8, 1), E, Posture.Kneeling, 14, 79);
        AssertSides(oracle, walk.State, "C1[Sight] H1[Sight] N1[Sight]", "P3[Sight]", NeutralAtStart);
    }

    // ================================================================================================
    // (d) Comparaison des coûts debout et agenouillé
    // ================================================================================================

    /// <summary>
    /// Objectif (d), P1, même trajet vers (10,1) debout puis à genou. Le chemin, les cases et l'endroit de l'interruption
    /// (en (8,1), H1 repérée au pas d'indice 6) sont identiques ; seul le coût change : debout 4 TU et 2 d'énergie par pas,
    /// donc sept pas payés 28 TU et 14 d'énergie (restent 32 TU et 86 d'énergie) ; à genou 6 TU et 3 d'énergie, soit 42 TU et
    /// 21 d'énergie, plus les 4 TU de la posture, ce qui laisse 14 TU et 79 d'énergie. Un trajet diagonal coûte debout 6 TU
    /// et 3 d'énergie, à genou 9 TU et 5 d'énergie.
    /// </summary>
    [Fact]
    public void ObjectiveD_P1SameTripStandingAndKneeling_SamePathAndInterruption_KneelingCostsMore()
    {
        BattleState state = Scenario();
        BattleState kneeling = Posed(state, "P1", Posture.Kneeling, 4);

        (WalkPreview standingPreview, WalkResult standingWalk) = PreviewThenWalk(state, "P1", At(10, 1));
        (WalkPreview kneelingPreview, WalkResult kneelingWalk) = PreviewThenWalk(kneeling, "P1", At(10, 1));

        Assert.Equal((LocomotionMode.Walk, LocomotionMode.LowWalk), (standingPreview.Mode!.Value, kneelingPreview.Mode!.Value));
        Assert.Equal(standingPreview.Path!.Steps, kneelingPreview.Path!.Steps);
        Assert.Equal(standingPreview.Route, kneelingPreview.Route);
        Assert.Equal((36, 18, 24, 82), (standingPreview.Path.Tu, standingPreview.Path.Energy, standingPreview.TuRemaining, standingPreview.EnergyRemaining));
        Assert.Equal((54, 27, 2, 73), (kneelingPreview.Path.Tu, kneelingPreview.Path.Energy, kneelingPreview.TuRemaining, kneelingPreview.EnergyRemaining));

        Assert.Equal(string.Join(" ", Enumerable.Repeat("4/2", 7)), Costs(standingWalk));
        Assert.Equal(string.Join(" ", Enumerable.Repeat("6/3", 7)), Costs(kneelingWalk));
        Assert.Equal(6, standingWalk.Interruption!.StepIndex);
        Assert.Equal(6, kneelingWalk.Interruption!.StepIndex);
        Assert.Equal(["H1"], standingWalk.Interruption.Enemies.Select(unit => unit.Value));
        AssertOwn(standingWalk.State, "P1", At(8, 1), E, Posture.Standing, 32, 86);
        AssertOwn(kneelingWalk.State, "P1", At(8, 1), E, Posture.Kneeling, 14, 79);

        // Sur le même trajet : 28 TU debout contre 4 + 42 = 46 TU à genou, et 14 contre 21 d'énergie.
        Assert.Equal(46 - 28, Own(standingWalk.State, "P1").Resources!.Tu - Own(kneelingWalk.State, "P1").Resources!.Tu);
        Assert.Equal(21 - 14, Own(standingWalk.State, "P1").Resources!.Energy - Own(kneelingWalk.State, "P1").Resources!.Energy);
    }

    /// <summary>
    /// Objectif (d), P4, même trajet vers (3,6) (un pas diagonal puis un pas est, mêmes cases) : à genou 15 TU et 8 d'énergie,
    /// sans changement de posture (restent 45 TU et 92 d'énergie). Relevé d'abord (4 TU, H3 repérée par-dessus la caisse), il
    /// paie 10 TU et 5 d'énergie (6 TU et 3 d'énergie, puis 4 TU et 2 d'énergie), soit 14 TU au total (restent 46 TU et 95
    /// d'énergie). Le pas diagonal seul vers (2,6) : 9 TU et 5 d'énergie à genou, 6 TU et 3 d'énergie debout.
    /// </summary>
    [Fact]
    public void ObjectiveD_P4SameTripKneelingAndStandingUpFirst_CountsThePostureChange()
    {
        BattleState state = Scenario();
        BattleState standing = Posed(state, "P4", Posture.Standing, 4);
        AssertOwn(standing, "P4", At(1, 7), E, Posture.Standing, 56, 100);

        (WalkPreview kneelingPreview, WalkResult kneelingWalk) = PreviewThenWalk(state, "P4", At(3, 6));
        (WalkPreview standingPreview, WalkResult standingWalk) = PreviewThenWalk(standing, "P4", At(3, 6));

        Assert.Equal((LocomotionMode.LowWalk, LocomotionMode.Walk), (kneelingPreview.Mode!.Value, standingPreview.Mode!.Value));
        Assert.Equal([NE, E], kneelingPreview.Path!.Steps);
        Assert.Equal(kneelingPreview.Path.Steps, standingPreview.Path!.Steps);
        Assert.Equal(kneelingPreview.Route, standingPreview.Route);
        Assert.Equal((15, 8, 45, 92), (kneelingPreview.Path.Tu, kneelingPreview.Path.Energy, kneelingPreview.TuRemaining, kneelingPreview.EnergyRemaining));
        Assert.Equal((10, 5, 46, 95), (standingPreview.Path.Tu, standingPreview.Path.Energy, standingPreview.TuRemaining, standingPreview.EnergyRemaining));
        Assert.Equal("9/5 6/3", Costs(kneelingWalk));
        Assert.Equal("6/3 4/2", Costs(standingWalk));
        AssertOwn(kneelingWalk.State, "P4", At(3, 6), E, Posture.Kneeling, 45, 92);
        AssertOwn(standingWalk.State, "P4", At(3, 6), E, Posture.Standing, 46, 95);

        // Le pas diagonal seul, vers (2,6) : 9/5 à genou, 6/3 debout.
        Assert.Equal((9, 5, 51, 95), PreviewTotals(BattleRules.PreviewWalk(state, Id("P4"), At(2, 6))));
        Assert.Equal((6, 3, 50, 97), PreviewTotals(BattleRules.PreviewWalk(standing, Id("P4"), At(2, 6))));
    }

    private static (int Tu, int Energy, int TuRemaining, int EnergyRemaining) PreviewTotals(WalkPreview preview) =>
        (preview.Path!.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining);

    // ================================================================================================
    // (e) Concordance de l'aperçu et de l'exécution, refus et discrétion
    // ================================================================================================

    /// <summary>
    /// Objectif (e) : toutes les marches ci-dessus passent par <see cref="PreviewThenWalk"/> (aperçu répété sans effet,
    /// cases et pas exécutés égaux au début de ceux de l'aperçu, ressources et orientation annoncées pour une marche menée à
    /// terme). Ici, le refus et la discrétion : une destination hors de la zone atteignable (15,11) est refusée sans rien
    /// débiter ; l'aperçu de P4 vers (9,6) décrit la marche entière, sans nommer H3, H1, H2 ni H4, que le Joueur ne connaît
    /// pas ; il ne change aucune connaissance ni aucune ressource.
    /// </summary>
    [Fact]
    public void ObjectiveE_Preview_RefusesOutsideTheZone_AndRevealsNothingHidden()
    {
        BattleState state = Scenario();
        string knownBefore = Known(state);

        WalkPreview outside = BattleRules.PreviewWalk(state, Id("P4"), At(15, 11));
        WalkResult refused = BattleRules.OrderWalk(state, Id("P4"), At(15, 11));

        Assert.False(outside.Accepted);
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, outside.Refusal);
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, refused.Refusal);
        Assert.Null(outside.Path);
        Assert.Empty(outside.Cells);
        Assert.Empty(outside.Route);
        Assert.Same(state, refused.State);

        WalkPreview far = BattleRules.PreviewWalk(state, Id("P4"), At(9, 6));

        Assert.True(far.Accepted, far.Message);
        Assert.Equal(Enumerable.Repeat(E, 7).Prepend(NE), far.Path!.Steps);
        Assert.Equal((51, 26, 9, 74), PreviewTotals(far));
        foreach (string hidden in new[] { "H1", "H2", "H3", "H4" })
        {
            Assert.DoesNotContain(hidden, far.Message);
        }

        Assert.Equal(knownBefore, Known(state));
        AssertOwn(state, "P4", At(1, 7), E, Posture.Kneeling, 60, 100);
    }

    /// <summary>
    /// La zone rendue par le moteur porte le mode de déplacement de la posture courante et l'aperçu de chacune de ses cases
    /// (<see cref="ReachableZone.PreviewTo"/>), égal en tout à <see cref="BattleRules.PreviewWalk"/> : le client s'en sert sans
    /// refaire la recherche de la zone. Une zone refusée n'a pas de mode et ses aperçus portent le même refus.
    /// </summary>
    [Fact]
    public void ZonePreviews_AreThoseOfPreviewWalk_AndCarryTheLocomotionMode()
    {
        BattleState state = Scenario();
        foreach ((string id, LocomotionMode mode) in new[] { ("P3", LocomotionMode.Walk), ("P4", LocomotionMode.LowWalk) })
        {
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
            Assert.Equal(mode, zone.Mode);
            foreach (GridPosition cell in zone.Cells.Take(40))
            {
                WalkPreview fromZone = zone.PreviewTo(cell);
                WalkPreview direct = BattleRules.PreviewWalk(state, Id(id), cell);
                Assert.True(fromZone.Accepted, fromZone.Message);
                Assert.Equal(direct.Message, fromZone.Message);
                Assert.Equal(direct.Path!.Steps, fromZone.Path!.Steps);
                Assert.Equal(direct.Passages, fromZone.Passages);
                Assert.Equal(direct.Route, fromZone.Route);
                Assert.Equal(zone.PathTo(cell)!.Steps, fromZone.Path.Steps);
                Assert.Equal((mode, direct.TuRemaining, direct.EnergyRemaining), (fromZone.Mode!.Value, fromZone.TuRemaining, fromZone.EnergyRemaining));
            }

            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, zone.PreviewTo(At(1000, 1000)).Refusal);
        }

        ReachableZone refused = BattleRules.ComputeReachableZone(state, Id("H1"));
        Assert.Null(refused.Mode);
        Assert.Equal(BattleRules.ComputeReachableZone(state, Id("H1")).Refusal, refused.PreviewTo(At(1, 1)).Refusal);
        Assert.False(refused.PreviewTo(At(1, 1)).Accepted);
    }
}
