using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation de MEC-0007 (LOT-1T, contrat M7-C01 à M7-C10, §3 et §5 ; mandat §13), écrits depuis le contrat seul,
/// sans lecture du moteur, contre l'API publique de <see cref="BattleRules"/>. Les attendus sont écrits à la main ; chaque
/// vue attendue est d'abord confrontée à l'oracle indépendant (<see cref="ObservationOracle"/>, message « Prémisse du test
/// contredite par l'oracle » : erreur du test), puis au moteur.
/// </summary>
/// <remarks>
/// <para>
/// Partie A : les huit objectifs du scénario jouable (<see cref="ObservationScenario"/>, contrat §3). Partie B : la liste du
/// mandat §13 et du contrat §5, sur de petites batailles construites pour isoler chaque règle. La comparaison systématique
/// moteur/oracle est dans <see cref="ObservationParityTests"/>, les performances dans <see cref="ObservationPerformanceTests"/>.
/// </para>
/// <para>
/// <b>Lectures retenues</b> (les plus littérales) : un ordre interrompu n'est pas mené à terme : on vérifie le nombre de pas
/// exécutés, la position et les coûts, et <c>PathOutcome.Completed</c> faux, <c>PathOutcome.Interrupted</c> vrai (décision
/// d'intégration). Le message d'une marche interrompue cite l'ennemi repéré (« le message le dit clairement », M7-C08).
/// <see cref="UnitActionResult.Disappeared"/> suit la règle de <see cref="WalkStepReport.Disappeared"/> (I3) : unités
/// connues avant l'action ou rencontrées pendant la rotation, et plus connues après elle. Le coût rendu d'un refus
/// <see cref="ActionRefusal.Blocked"/> n'est pas contrôlé (non précisé).
/// </para>
/// </remarks>
public class ObservationAcceptanceTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SE = Direction.SE;
    private const Direction S = Direction.S;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;

    private static readonly UnitProfile Infantry = ObservationScenario.Infantry;

    private static readonly UnitBody LongBody = new(1500m, 600m, 1800m);

    private static TacticalMap Open(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    private static BattleState Scenario() => Start(ObservationScenario.Build());

    private static ObservationOracle ScenarioOracle() => new(ObservationScenario.Map());

    private static void AssertOwn(BattleState state, string id, GridPosition cell, Direction orientation, Posture posture, int tu, int energy)
    {
        KnownUnit unit = Own(state, id);
        Assert.Equal((cell, orientation, posture, tu, energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    // ================================================================================================
    // A. Scénario jouable « observation tactique » (contrat §3)
    // ================================================================================================

    /// <summary>
    /// Contrat §3 (aucun Hostile visible du Joueur à la création, aucune déclaration) ; M7-C06 pour les trois camps dès la
    /// création ; M7-C10 (les vues des autres camps ne donnent ni ressources ni profil d'une unité d'autrui). H3 voit déjà
    /// P3 ; N1, face au sud, voit le corps C1 et trois Hostiles. Le début de bataille ne change aucune vue.
    /// </summary>
    [Fact]
    public void Scenario_AtCreation_ThePlayerKnowsNoEnemy_EverySideAlreadySees()
    {
        BattleCreation creation = BattleRules.Create(ObservationScenario.Build());
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        ObservationOracle oracle = ScenarioOracle();
        AssertSides(oracle, creation.State!, "", "P3[Sight]", "C1[Sight] H1[Sight] H2[Sight] H3[Sight]");
        Assert.Equal("", Known(creation.State!));

        KnownUnit p3 = creation.State!.ViewOf(Side.Hostile).Units.Single(unit => unit.Id.Value == "P3");
        Assert.Equal((Side.Player, (UnitResources?)null, (UnitProfile?)null), (p3.Side, p3.Resources, p3.Profile));
        Assert.Equal(Infantry, Own(creation.State!, "P1").Profile);

        BattleState begun = BattleRules.Begin(creation.State!).State;
        AssertSides(oracle, begun, "", "P3[Sight]", "C1[Sight] H1[Sight] H2[Sight] H3[Sight]");
    }

    /// <summary>
    /// Objectif 1 (découvrir un adversaire à distance) et M7-C08 (dernier pas : pas d'interruption, découverte restituée).
    /// P2 avance de deux pas dans le chemin : en (3,10), le coin le plus proche de H2 est à 17 703 mm de ses yeux (oracle :
    /// à portée de 18 000 ; 19 200 mm et plus depuis (2,10)). H2 apparaît au dernier pas, la destination est atteinte.
    /// </summary>
    [Fact]
    public void Objective1_P2AdvancesAlongTheLane_DiscoversH2AtDistance_OnTheLastStepWithoutInterruption()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        WalkResult walk = Walk(state, "P2", At(3, 10));

        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal([E, E], walk.Order!.Path!.Steps);
        Assert.Null(walk.Interruption);
        Assert.Equal((false, true), (walk.Order.Execution!.Interrupted, walk.Order.Execution.Completed));
        Assert.Equal(2, walk.Steps.Count);
        Assert.Empty(walk.Steps[0].Sighted);
        KnownUnit h2 = Assert.Single(walk.Steps[1].Sighted);
        Assert.Equal(("H2", Side.Hostile, At(15, 10), W, Posture.Standing), (h2.Id.Value, h2.Side, h2.Position, h2.Orientation, h2.Posture));
        Assert.Equal([KnowledgeBasis.Sight], h2.Bases);
        Assert.Null(h2.Resources);
        Assert.Null(h2.Profile);
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P2")));
        AssertSides(oracle, walk.State, "H2[Sight]");
        Assert.Equal("H2[Sight]", Known(walk.State));
        AssertOwn(walk.State, "P2", At(3, 10), E, Posture.Standing, 52, 96);
    }

    /// <summary>
    /// Objectifs 2, 3 et 8. P1 longe le flanc nord de la ferme vers (11,1) (dix pas vers l'est, 40 TU). Pas 0 : N1, Neutre,
    /// et le corps C1, en (15,1) (gabarit couché de 1 800 mm ancré par la tête, face à l'est : de x = 20 850 à 22 650, dans
    /// la carte), apparaissent ensemble ; ni l'un ni l'autre n'interrompt (M7-C08). Pas 6, en (8,1), à l'angle
    /// nord-est de la ferme : H1, caché jusque-là derrière le bâtiment, apparaît (objectif 2) ; la marche s'arrête après ce
    /// pas, acquis et payé ; les trois pas suivants ne sont pas tentés (objectif 3). H4, couché derrière le muret, reste
    /// caché pendant toute la marche (objectif 8 : le corps se découvre quand la vue le permet, pas l'ennemi couché).
    /// </summary>
    [Fact]
    public void Objectives2_3_8_P1SkirtsTheFarm_NeutralAndCorpseDoNotInterrupt_H1BehindTheCornerInterrupts()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        WalkResult walk = Walk(state, "P1", At(11, 1));

        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal(Enumerable.Repeat(E, 10), walk.Order!.Path!.Steps);
        Assert.Equal(7, walk.Steps.Count);
        Assert.Equal(7, walk.Order.Execution!.Steps.Count);
        Assert.All(walk.Steps, step => Assert.True(step.Outcome.Accepted));
        Assert.Equal((true, false), (walk.Order.Execution.Interrupted, walk.Order.Execution.Completed));
        Assert.DoesNotContain("atteinte", walk.Order.Message);
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(6, interruption.StepIndex);
        Assert.Equal(["H1"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal(["C1 N1", "", "", "", "", "", "H1"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.All(walk.Steps.Take(6), step => Assert.DoesNotContain(step.View.Units, unit => unit.Id.Value == "H1"));
        Assert.All(walk.Steps, step => Assert.DoesNotContain(step.View.Units, unit => unit.Id.Value == "H4"));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P1")));

        AssertSides(oracle, walk.State, "C1[Sight] H1[Sight] N1[Sight]");
        Assert.Equal("C1[Sight] H1[Sight] N1[Sight]", Known(walk.State));
        KnownUnit corpse = walk.State.ViewOf(Side.Player).Units.Single(unit => unit.Id.Value == "C1");
        Assert.Equal((UnitCondition.Dead, Posture.Prone, At(15, 1)), (corpse.Condition, corpse.Posture, corpse.Position));
        AssertOwn(walk.State, "P1", At(8, 1), E, Posture.Standing, 32, 86);
        Assert.Contains("H1", interruption.Message);
        Assert.Contains("H1", walk.Message);
    }

    /// <summary>
    /// Objectif 5 (se relever pour mieux observer) puis objectif 4 (s'agenouiller derrière une caisse). P4 commence
    /// agenouillé derrière la caisse de 1 300 mm : pas de redressement automatique (ordre de marche refusé « posture non
    /// debout », B-8). Debout (4 TU), ses yeux à 1 650 mm passent au-dessus de la caisse : H3 apparaît, et H3 le voit
    /// (vue Hostile). Agenouillé de nouveau (4 TU), il ne voit plus H3 et H3 ne le voit plus.
    /// </summary>
    [Fact]
    public void Objectives5_4_P4StandsUpBehindTheCrate_ThenKneelsAgain_SeeingAndSeenThenNeither()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        WalkResult lowWalk = Walk(state, "P4", At(1, 8));
        Assert.True(lowWalk.Accepted);
        AssertOwn(lowWalk.State, "P4", At(1, 8), Direction.S, Posture.Kneeling, 54, 97);
        AssertOwn(state, "P4", At(1, 7), E, Posture.Kneeling, 60, 100);

        UnitActionResult stand = Adopt(state, "P4", Posture.Standing);

        Assert.True(stand.Accepted);
        Assert.Equal((UnitActionKind.Posture, (Posture?)Posture.Standing, RotationSense.None), (stand.Kind, stand.RequestedPosture, stand.Rotation));
        Assert.Equal(new StepCost(4, 0), stand.Cost);
        Assert.Equal("H3", Ids(stand.Sighted));
        Assert.Equal(["H3 repérée (vue)."], stand.Events);
        AssertSides(oracle, stand.State, "H3[Sight]", "P3[Sight] P4[Sight]");
        AssertOwn(stand.State, "P4", At(1, 7), E, Posture.Standing, 56, 100);
        KnownUnit standing = Own(stand.State, "P4");
        Assert.Equal((600, 600, 1800), (standing.WidthMm, standing.DepthMm, standing.HeightMm));

        UnitActionResult kneel = Adopt(stand.State, "P4", Posture.Kneeling);

        Assert.True(kneel.Accepted);
        Assert.Equal(new StepCost(4, 0), kneel.Cost);
        Assert.Empty(kneel.Sighted);
        Assert.Equal("H3", Ids(kneel.Disappeared));
        Assert.Equal(["H3 n'est plus visible."], kneel.Events);
        AssertSides(oracle, kneel.State, "", "P3[Sight]");
        AssertOwn(kneel.State, "P4", At(1, 7), E, Posture.Kneeling, 52, 100);
        Assert.Equal(1200, Own(kneel.State, "P4").HeightMm);
    }

    /// <summary>
    /// Objectif 6 (orienter ses soldats). P3, face au nord, ne voit rien ; tourné vers l'est (2 huitièmes dans le sens
    /// horaire, 2 TU, aucune énergie), il découvre H3 dans la cour, à 15,3 m. Vers le sud-est (1 huitième), H3 reste vu ;
    /// revenu au nord (3 huitièmes, sens antihoraire, le plus court), H3 disparaît sans trace (S12).
    /// </summary>
    [Fact]
    public void Objective6_P3TurnsEast_DiscoversH3_TurningBackLosesIt()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();

        UnitActionResult east = Turn(state, "P3", E);

        Assert.True(east.Accepted);
        Assert.Equal((UnitActionKind.Rotation, (Direction?)E, RotationSense.Clockwise), (east.Kind, east.RequestedOrientation, east.Rotation));
        Assert.Equal(new StepCost(2, 0), east.Cost);
        Assert.Equal("H3", Ids(east.Sighted));
        AssertSides(oracle, east.State, "H3[Sight]", "P3[Sight]");
        AssertOwn(east.State, "P3", At(2, 5), E, Posture.Standing, 58, 100);

        UnitActionResult southEast = Turn(east.State, "P3", SE);
        Assert.Equal((RotationSense.Clockwise, (StepCost?)new StepCost(1, 0)), (southEast.Rotation, southEast.Cost));
        Assert.Empty(southEast.Sighted);
        Assert.Empty(southEast.Disappeared);
        AssertSides(oracle, southEast.State, "H3[Sight]");

        UnitActionResult north = Turn(southEast.State, "P3", N);
        Assert.Equal((RotationSense.CounterClockwise, (StepCost?)new StepCost(3, 0)), (north.Rotation, north.Cost));
        Assert.Equal("H3", Ids(north.Disappeared));
        AssertSides(oracle, north.State, "");
        Assert.Equal("", Known(north.State));
        AssertOwn(north.State, "P3", At(2, 5), N, Posture.Standing, 54, 100);
    }

    /// <summary>
    /// Objectif 7 (bénéficier des informations des autres soldats) ; M7-C06 (partage immédiat dans le camp) ; M7-C10 (la
    /// zone utilise la vue du Joueur, unités vues comprises) ; M7-C09 (aucune mémoire). À la création, la case de H3 est
    /// dans la zone de P3. P4 se relève et voit H3 ; P3, face au nord, ne le voit pas (oracle) : la case de H3 sort
    /// aussitôt de sa zone. P4 s'agenouille : H3 redevient caché et sa case revient dans la zone.
    /// </summary>
    [Fact]
    public void Objective7_H3SeenByP4_LeavesTheZoneOfP3WhoDoesNotSeeIt_WithoutMemory()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        ReachableZone before = BattleRules.ComputeReachableZone(state, Id("P3"));
        Assert.True(before.Contains(At(12, 7)));
        Assert.NotNull(before.PathTo(At(12, 7)));

        UnitActionResult stand = Adopt(state, "P4", Posture.Standing);
        Assert.Equal("H3[Sight]", Known(stand.State));
        ObservedUnit[] physical = Physical(stand.State);
        Assert.Empty(oracle.SeenBy(physical.Single(unit => unit.Id.Value == "P3"), physical));
        Assert.Equal(["H3"], oracle.SeenBy(physical.Single(unit => unit.Id.Value == "P4"), physical));

        ReachableZone shared = BattleRules.ComputeReachableZone(stand.State, Id("P3"));
        Assert.False(shared.Contains(At(12, 7)));
        Assert.Null(shared.PathTo(At(12, 7)));
        Assert.Equal("H3[Sight]", Known(stand.State));

        UnitActionResult kneel = Adopt(stand.State, "P4", Posture.Kneeling);
        Assert.Equal("", Known(kneel.State));
        Assert.True(BattleRules.ComputeReachableZone(kneel.State, Id("P3")).Contains(At(12, 7)));
    }

    /// <summary>
    /// M7-C08 et S12 (aucune mémoire) : un ennemi perdu de vue redevient inconnu ; revu pendant une marche, il l'interrompt
    /// de nouveau. Après l'interruption en (8,1), P1 se tourne vers le nord (2 huitièmes antihoraires, 2 TU) : C1, H1 et
    /// N1 disparaissent. Repartant vers (11,1), il revoit H1 dès le premier pas, en (9,1) : interruption au pas 0.
    /// </summary>
    [Fact]
    public void S12_AnEnemyLostThenSeenAgain_InterruptsTheNextWalkAgain()
    {
        BattleState state = Scenario();
        ObservationOracle oracle = ScenarioOracle();
        WalkResult first = Walk(state, "P1", At(11, 1));
        Assert.Equal(6, Assert.IsType<WalkInterruption>(first.Interruption).StepIndex);

        UnitActionResult north = Turn(first.State, "P1", N);
        Assert.Equal((RotationSense.CounterClockwise, (StepCost?)new StepCost(2, 0)), (north.Rotation, north.Cost));
        Assert.Equal("C1 H1 N1", Ids(north.Disappeared));
        AssertSides(oracle, north.State, "");
        Assert.Equal("", Known(north.State));

        WalkResult again = Walk(north.State, "P1", At(11, 1));
        Assert.Equal([E, E, E], again.Order!.Path!.Steps);
        Assert.Single(again.Steps);
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(again.Interruption);
        Assert.Equal(0, interruption.StepIndex);
        Assert.Equal(["H1"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal("C1 H1 N1", Ids(again.Steps[0].Sighted));
        AssertSides(oracle, again.State, "C1[Sight] H1[Sight] N1[Sight]");
        AssertOwn(again.State, "P1", At(9, 1), E, Posture.Standing, 26, 84);
    }

    // ================================================================================================
    // B. Liste du mandat §13 et du contrat §5
    // ================================================================================================

    /// <summary>
    /// Découverte à distance en terrain dégagé ; interruption (M7-C08). P, face à l'est, avance vers (3,1) ; H est à 13
    /// cases. Depuis (0,1), le point le plus proche de H est à 19 200 mm et plus : hors de portée ; depuis (1,1), son coin
    /// le plus proche est à 17 703 mm : vu. La marche s'arrête après le pas 0, payé (4 TU, 2 d'énergie) ; le pas suivant
    /// n'est pas tenté. H, face à l'ouest, voit P au même moment. Un ordre d'un seul pas vers (1,1) découvre H sans
    /// interruption (dernier pas).
    /// </summary>
    [Fact]
    public void OpenGround_DistantDiscovery_StopsTheWalkAfterThePaidStep_ButNotOnTheLastStep()
    {
        TacticalMap map = Open(16, 3);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map, [Member("P", Side.Player, 0, 1, E, Infantry), Member("H", Side.Hostile, 13, 1, W, Infantry)]);
        AssertSides(oracle, state, "", "");

        WalkResult walk = Walk(state, "P", At(3, 1));

        Assert.Equal([E, E, E], walk.Order!.Path!.Steps);
        Assert.Single(walk.Steps);
        Assert.Single(walk.Order.Execution!.Steps);
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(0, interruption.StepIndex);
        Assert.Equal(["H"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal("H", Ids(walk.Steps[0].Sighted));
        AssertSides(oracle, walk.State, "H[Sight]", "P[Sight]");
        AssertOwn(walk.State, "P", At(1, 1), E, Posture.Standing, 56, 98);
        Assert.Contains("H", interruption.Message);

        WalkResult last = Walk(state, "P", At(1, 1));
        Assert.Null(last.Interruption);
        Assert.Equal("H", Ids(Assert.Single(last.Steps).Sighted));
        AssertSides(oracle, last.State, "H[Sight]", "P[Sight]");
    }

    /// <summary>
    /// Occultation par un mur (M7-C05 : murs de hauteur pleine, épaisseur centrée sur l'arête). Sans les deux murs, P et H
    /// se voient ; avec eux, aucun ne voit l'autre. P descend de deux cases, face au sud : rien ne l'interrompt (H hors de
    /// son champ), mais H le voit déjà par-delà le bout du mur. Tourné vers l'est (2 huitièmes antihoraires), P voit H.
    /// </summary>
    [Fact]
    public void Wall_HidesBothWays_UntilTheObserverClearsItsEnd()
    {
        BattleUnitSetup[] units = [Member("P", Side.Player, 1, 1, E, Infantry), Member("H", Side.Hostile, 8, 1, W, Infantry)];
        TacticalMap open = Open(10, 5);
        AssertSides(new ObservationOracle(open), Start(open, units), "H[Sight]", "P[Sight]");
        TacticalMap walled = new TacticalMapBuilder(10, 5, 1500m)
            .AddWall(At(4, 0), E, WallType.Standard)
            .AddWall(At(4, 1), E, WallType.Standard)
            .Build();
        var oracle = new ObservationOracle(walled);
        BattleState state = Start(walled, units);
        AssertSides(oracle, state, "", "");

        WalkResult walk = Walk(state, "P", At(1, 3));
        Assert.Equal([S, S], walk.Order!.Path!.Steps);
        Assert.Null(walk.Interruption);
        Assert.All(walk.Steps, step => Assert.Empty(step.Sighted));
        AssertSides(oracle, walk.State, "", "P[Sight]");

        UnitActionResult turn = Turn(walk.State, "P", E);
        Assert.Equal((RotationSense.CounterClockwise, (StepCost?)new StepCost(2, 0)), (turn.Rotation, turn.Cost));
        Assert.Equal("H", Ids(turn.Sighted));
        AssertSides(oracle, turn.State, "H[Sight]", "P[Sight]");
    }

    /// <summary>
    /// Hauteur et postures, caisse de 1 300 mm (contrat §2) : observateur et cible. La caisse est en (3,1), à deux cases de P ;
    /// couché face à l'est (gabarit de 1 800 mm ancré par la tête), P ne dépasse que de 150 mm devant le centre de sa case et
    /// s'étend vers l'ouest jusqu'à x = −150, dans la case (0,1). P, agenouillé
    /// derrière la caisse (yeux 1 050), ne voit pas H debout à 16,5 m et H ne le voit pas ; debout (yeux 1 650, dessus 1 800), ils se voient ;
    /// agenouillé puis couché, de nouveau aucun ne voit l'autre.
    /// </summary>
    [Fact]
    public void Crate_KneelingHidesBothWays_StandingSeesOver()
    {
        TacticalMap map = new TacticalMapBuilder(14, 3, 1500m).Block(At(3, 1), ObservationScenario.CrateHeightMm).Build();
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map, [Member("P", Side.Player, 1, 1, E, Infantry, Posture.Kneeling), Member("H", Side.Hostile, 12, 1, W, Infantry)]);
        AssertSides(oracle, state, "", "");

        UnitActionResult stand = Adopt(state, "P", Posture.Standing);
        Assert.Equal("H", Ids(stand.Sighted));
        AssertSides(oracle, stand.State, "H[Sight]", "P[Sight]");

        UnitActionResult kneel = Adopt(stand.State, "P", Posture.Kneeling);
        Assert.Equal("H", Ids(kneel.Disappeared));
        AssertSides(oracle, kneel.State, "", "");

        UnitActionResult prone = Adopt(kneel.State, "P", Posture.Prone);
        Assert.Equal(new StepCost(4, 0), prone.Cost);
        AssertSides(oracle, prone.State, "", "");
        AssertOwn(prone.State, "P", At(1, 1), E, Posture.Prone, 48, 100);
        // Couché : 600 mm de large, 1 800 mm de long dans le sens de son orientation, ancré par la tête (centre du volume
        // décalé de −750 mm le long de la face) (décisions du 12 décembre 2026).
        KnownUnit lying = Own(prone.State, "P");
        Assert.Equal((600, 1800, 500, -750), (lying.WidthMm, lying.DepthMm, lying.HeightMm, lying.ForwardOffsetMm));
    }

    /// <summary>
    /// Hauteur et postures, muret de 1 000 mm (contrat §2). Muret à deux cases de P, en (3,1) ; couché face à l'est, le
    /// gabarit de 1 800 mm ancré par la tête ne dépasse que de 150 mm devant le centre de la case de P, l'œil au-dessus de ce
    /// centre. Debout ou agenouillé (yeux 1 050, « tout juste
    /// par-dessus »), P voit H debout à 16,5 m et H le voit ; couché (yeux 350, dessus 500), aucun ne voit l'autre. Cible
    /// couchée : derrière le même muret, H couché est caché à P agenouillé, qui reste vu de H.
    /// </summary>
    [Fact]
    public void LowWall_HidesTheProne_KneelingStillSeesOverIt()
    {
        TacticalMap map = new TacticalMapBuilder(14, 3, 1500m).Block(At(3, 1), ObservationScenario.LowWallHeightMm).Build();
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map, [Member("P", Side.Player, 1, 1, E, Infantry), Member("H", Side.Hostile, 12, 1, W, Infantry)]);
        AssertSides(oracle, state, "H[Sight]", "P[Sight]");

        UnitActionResult kneel = Adopt(state, "P", Posture.Kneeling);
        Assert.Empty(kneel.Sighted);
        Assert.Empty(kneel.Disappeared);
        AssertSides(oracle, kneel.State, "H[Sight]", "P[Sight]");

        UnitActionResult prone = Adopt(kneel.State, "P", Posture.Prone);
        Assert.Equal("H", Ids(prone.Disappeared));
        AssertSides(oracle, prone.State, "", "");

        BattleState lowTarget = Start(map, [Member("P", Side.Player, 1, 1, E, Infantry, Posture.Kneeling), Member("H", Side.Hostile, 12, 1, W, Infantry, Posture.Prone)]);
        AssertSides(oracle, lowTarget, "", "P[Sight]");
    }

    /// <summary>
    /// Rotation et champ, limites comprises, pour les huit orientations (M7-C06 (1)). O, yeux à 900 mm, regarde dans
    /// l'orientation h ; T est dans la case voisine suivante dans le sens horaire. Portée choisie pour que seuls des points
    /// exactement sur la limite du champ soient à portée (2 122 mm pour h orthogonale, cible diagonale ; 1 500 mm pour h
    /// diagonale, cible orthogonale, où le point vu est aussi exactement à la portée) : T n'est vu que grâce aux limites
    /// comprises (prémisse vérifiée point par point par l'oracle). Un huitième de tour en sens antihoraire, 1 TU : T
    /// disparaît ; retour : T réapparaît.
    /// </summary>
    [Theory]
    [InlineData(Direction.N)]
    [InlineData(Direction.NE)]
    [InlineData(Direction.E)]
    [InlineData(Direction.SE)]
    [InlineData(Direction.S)]
    [InlineData(Direction.SW)]
    [InlineData(Direction.W)]
    [InlineData(Direction.NW)]
    public void FieldOfView_LimitsIncluded_InTheEightOrientations_RotationShowsAndHides(Direction heading)
    {
        bool diagonal = (int)heading % 2 == 1;
        UnitProfile profile = Custom(standingEye: 900, rangeMm: diagonal ? 1500 : 2122);
        Direction side = (Direction)(((int)heading + 1) % 8);
        Direction away = (Direction)(((int)heading + 7) % 8);
        GridPosition target = At(2, 2).Step(side);
        TacticalMap map = Open(5, 5);
        var oracle = new ObservationOracle(map);
        BattleUnitSetup[] units = [Member("O", Side.Player, 2, 2, heading, profile), Member("T", Side.Hostile, target.Column, target.Row, N)];
        AimCheck[] checks = oracle.Check(ObservedUnit.From(units[0]), ObservedUnit.From(units[1]));
        Assert.Contains(checks, check => check.Seen);
        Assert.All(checks.Where(check => check.Seen), check => Assert.True(check.OnFieldLimit, check.Point));
        BattleState state = Start(map, units);
        AssertSides(oracle, state, "T[Sight]");

        UnitActionResult turned = Turn(state, "O", away);
        Assert.Equal((RotationSense.CounterClockwise, (StepCost?)new StepCost(1, 0)), (turned.Rotation, turned.Cost));
        Assert.Equal("T", Ids(turned.Disappeared));
        AssertSides(oracle, turned.State, "");

        UnitActionResult back = Turn(turned.State, "O", heading);
        Assert.Equal((RotationSense.Clockwise, (StepCost?)new StepCost(1, 0)), (back.Rotation, back.Cost));
        Assert.Equal("T", Ids(back.Sighted));
        AssertSides(oracle, back.State, "T[Sight]");
    }

    /// <summary>
    /// Portée 3D, borne comprise (M7-C06 (2)). O, yeux à 900 mm, face à T voisin : le centre à mi-hauteur de T est à
    /// exactement 1 500 mm, ses autres points à 1 529 mm et plus. Portée 1 500 : vu ; portée 1 499 : caché.
    /// </summary>
    [Fact]
    public void Range_IsThreeDimensional_AndInclusive()
    {
        TacticalMap map = Open(4, 3);
        var oracle = new ObservationOracle(map);
        BattleUnitSetup target = Member("T", Side.Hostile, 2, 1, N);
        BattleUnitSetup exact = Member("O", Side.Player, 1, 1, E, Custom(standingEye: 900, rangeMm: 1500));
        AimCheck[] checks = oracle.Check(ObservedUnit.From(exact), ObservedUnit.From(target));
        Assert.Equal(["mi-hauteur"], checks.Where(check => check.InRange).Select(check => check.Point));

        AssertSides(oracle, Start(map, [exact, target]), "T[Sight]");
        AssertSides(oracle, Start(map, [exact with { Profile = Custom(standingEye: 900, rangeMm: 1499) }, target]), "");
        AssertSides(oracle, Start(map, [exact with { Profile = Custom(standingEye: 900, rangeMm: 0) }, target]), "");
    }

    /// <summary>
    /// Portée qui n'est pas un multiple de la case (M7-C06 (2) ; ajouté après la relecture indépendante, qui a montré qu'un
    /// préfiltre de portée réduit au centre de la cible passait toute la suite) : portée de 17 800 mm, cible à douze cases
    /// (18 000 mm entre les axes) ; seuls des coins du dessus de la cible sont à portée (environ 17 703 mm) : elle est vue.
    /// </summary>
    [Fact]
    public void Range_ReachedByCornersOnly_TheTargetIsSeen()
    {
        TacticalMap map = new TacticalMapBuilder(16, 3, 1500m).Build();
        var oracle = new ObservationOracle(map);
        BattleUnitSetup observer = Member("P", Side.Player, 0, 1, E, Custom(rangeMm: 17800));
        BattleUnitSetup target = Member("H", Side.Hostile, 12, 1, W, Infantry);
        AimCheck[] checks = oracle.Check(ObservedUnit.From(observer), ObservedUnit.From(target));
        Assert.All(checks.Where(check => check.InRange), check => Assert.StartsWith("coin", check.Point));
        Assert.Contains(checks, check => check.InRange && check.InField && check.Clear);

        AssertSides(oracle, Start(map, [observer, target]), "H[Sight]");
        AssertSides(oracle, Start(map, [observer with { Profile = Custom(rangeMm: 17600) }, target]), "");
    }

    /// <summary>
    /// Corps (M7-C06, M7-C08, M7-C09) : un mort et un inconscient Hostiles sont découverts à distance, quand la portée de P
    /// (5 000 mm) les atteint, au pas 1 ; un Neutre conscient au pas 3. Aucun n'interrompt la marche, qui va à son terme.
    /// Couchés face à l'est en (6,0) et (6,2), ancrés par la tête, les corps s'étendent de x = 7 350 à 9 150 : leurs points
    /// les plus proches de P sont les coins des pieds, (7 350 ; 300 ou 2 700 ; 500). Au pas 1, l'œil de P est en
    /// (3 000 ; 1 500 ; 1 650) : √(4 350² + 1 200² + 1 150²) ≈ 4 657 mm ≤ 5 000 ; au pas 0, en x = 1 500 : ≈ 6 082 mm, hors
    /// de portée. N, debout en (7,1), a son coin le plus proche en (10 200 ; 1 200 ou 1 800 ; 1 800) : au pas 3, en
    /// x = 6 000, √(4 200² + 300² + 150²) ≈ 4 213 mm ; au pas 2, en x = 4 500, ≈ 5 710 mm.
    /// </summary>
    [Fact]
    public void Corpses_UnconsciousAndNeutral_AreDiscoveredAtDistance_WithoutInterruptingTheWalk()
    {
        TacticalMap map = Open(9, 3);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map,
        [
            Member("P", Side.Player, 0, 1, E, Custom(rangeMm: 5000)),
            Member("CM", Side.Hostile, 6, 0, E, Infantry, Posture.Prone, UnitCondition.Dead, Resources(0, 0)),
            Member("CI", Side.Hostile, 6, 2, E, Infantry, Posture.Prone, UnitCondition.Unconscious, Resources(0, 0)),
            Member("N", Side.Neutral, 7, 1, W, Infantry),
        ]);
        AssertSides(oracle, state, "", "", "CI[Sight] CM[Sight] P[Sight]");

        WalkResult walk = Walk(state, "P", At(5, 1));

        Assert.Equal(Enumerable.Repeat(E, 5), walk.Order!.Path!.Steps);
        Assert.Null(walk.Interruption);
        Assert.Equal(5, walk.Steps.Count);
        Assert.Equal(["", "CI CM", "", "N", ""], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P")));
        AssertSides(oracle, walk.State, "CI[Sight] CM[Sight] N[Sight]");
        SideView view = walk.State.ViewOf(Side.Player);
        Assert.Equal(UnitCondition.Dead, view.Units.Single(unit => unit.Id.Value == "CM").Condition);
        Assert.Equal(UnitCondition.Unconscious, view.Units.Single(unit => unit.Id.Value == "CI").Condition);
        AssertOwn(walk.State, "P", At(5, 1), E, Posture.Standing, 40, 90);
    }

    /// <summary>
    /// Morts et inconscients sans contribution, mais découvrables (M7-C09). PM, mort, en (1,2) (gabarit couché de 1 800 mm
    /// ancré par la tête : en colonne 0, face à l'est, ses pieds sortiraient de la carte), a un profil et H dans son champ ;
    /// PI, inconsciente, touche H : le Joueur ne connaît pas H. H, conscient, touche PI : le camp Hostile la connaît par
    /// contact. Jumeau où PM et PI sont conscients : le Joueur connaît H par vue et par contact.
    /// </summary>
    [Fact]
    public void DeadAndUnconscious_ContributeNothing_ButRemainDiscoverable()
    {
        TacticalMap map = Open(6, 3);
        var oracle = new ObservationOracle(map);
        BattleUnitSetup[] units =
        [
            Member("P", Side.Player, 0, 0, N, Infantry),
            Member("PM", Side.Player, 1, 2, E, Infantry, Posture.Prone, UnitCondition.Dead, Resources(0, 0)),
            Member("PI", Side.Player, 3, 2, N, null, Posture.Standing, UnitCondition.Unconscious, Resources(0, 0), LongBody),
            Member("H", Side.Hostile, 4, 2, N, body: LongBody),
        ];
        BattleState state = Start(map, units);
        AssertSides(oracle, state, "", "PI[Contact]", "");
        Assert.Equal("", Known(state));
        AssertSides(oracle, BattleRules.EndPlayerPhase(state).State, "", "PI[Contact]", "");

        BattleUnitSetup[] awake = units.Select(unit => unit.Id.Value is "PM" or "PI" ? unit with { Condition = UnitCondition.ConsciousFit } : unit).ToArray();
        AssertSides(oracle, Start(map, awake), "H[Contact,Sight]", "PI[Contact]", "");
    }

    /// <summary>
    /// Contact au repos dès la création, pour les trois camps (M7-C07 ; remplace l'exception de l'instant initial). Unités
    /// sans profil, donc sans vue : P touche H bord à bord, H touche N ; P2 recouvre le corps neutre C. Le corps ne donne
    /// rien à son camp (M7-C09). Le contact au repos persiste à travers les phases.
    /// </summary>
    [Fact]
    public void InitialContact_AtCreation_ForTheThreeSides()
    {
        TacticalMap map = Open(8, 3);
        var oracle = new ObservationOracle(map);
        BattleScenario scenario = NewScenario(map,
        [
            Member("P", Side.Player, 1, 1, N, body: LongBody),
            Member("H", Side.Hostile, 2, 1, N, body: LongBody),
            Member("N", Side.Neutral, 3, 1, N, body: LongBody),
            Member("C", Side.Neutral, 6, 1, N, null, Posture.Prone, UnitCondition.Dead, Resources(0, 0), new UnitBody(600m, 1800m, 500m, -750m)),
            Member("P2", Side.Player, 6, 1, N),
        ]);
        BattleCreation creation = BattleRules.Create(scenario);
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        AssertSides(oracle, creation.State!, "C[Contact] H[Contact]", "N[Contact] P[Contact]", "H[Contact]");

        BattleState begun = BattleRules.Begin(creation.State!).State;
        BattleState later = BattleRules.EndPlayerPhase(begun).State;
        AssertSides(oracle, later, "C[Contact] H[Contact]", "N[Contact] P[Contact]", "H[Contact]");
    }

    /// <summary>
    /// M7-C07, M7-C08 : une découverte par rencontre n'interrompt pas la marche. G, Hostile conscient de 500 × 2 400 mm,
    /// est au sud de la ligne de P (portée 1 000 mm : G est hors de portée au départ, hors du champ ensuite). Pendant le pas
    /// 0, P le touche à partir de t = 19/30 : rencontre, puis contact au repos (G[Contact]) ; la marche continue ; au pas 1,
    /// le contact cesse et G disparaît.
    /// </summary>
    [Fact]
    public void Encounter_OfAConsciousHostile_DoesNotInterruptTheWalk()
    {
        TacticalMap map = Open(6, 4);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map,
        [
            Member("P", Side.Player, 1, 1, E, Custom(rangeMm: 1000)),
            Member("G", Side.Hostile, 2, 2, N, body: new UnitBody(500m, 2400m, 1800m)),
        ]);
        AssertSides(oracle, state, "", "");

        WalkResult walk = Walk(state, "P", At(4, 1));

        Assert.Null(walk.Interruption);
        Assert.Equal(3, walk.Steps.Count);
        Assert.Equal(["G@FirstTranslation"], HiddenKit.Met(walk.Steps[0]));
        Assert.Empty(walk.Steps[0].Sighted);
        Assert.Equal("G[Contact]", Known(walk.Steps[0].View));
        Assert.Equal(["G"], HiddenKit.Gone(walk.Steps[1]));
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, "P")));
        Assert.Equal("", Known(walk.State));
        AssertOwn(walk.State, "P", At(4, 1), E, Posture.Standing, 48, 94);
    }

    /// <summary>
    /// Composition des sources (M7-C09) et obstruction par un changement de posture refusé (M7-C03, point 4). D est déclaré ;
    /// K touche P par un coin (contact au repos) ; G, caché, n'est pas touché par P debout mais occupe la place de P couché :
    /// P, orientée W, s'étendrait couchée de sa tête, 150 mm devant le centre de sa case (x = 1 350), à ses pieds, 1 650 mm
    /// derrière (corps ancré par la tête), donc jusqu'à x = 3 150 mm (G : x ≥ 2 000 mm) ; G, D et K sont derrière elle.
    /// Couché : refusé faute de place, sans coût, G
    /// révélé par obstruction. Tourné vers l'est (demi-tour horaire) : D, G et K sont vus en plus de leurs autres sources,
    /// aucun n'est « repéré » (tous déjà connus). Tourné au nord : chaque source perdue laisse les autres. Un pas de marche
    /// vers le nord met fin à l'obstruction (premier pas accepté du révélateur) et au contact : G et K disparaissent sans
    /// trace ; la déclaration reste.
    /// </summary>
    [Fact]
    public void Composition_SightContactObstructionAndDeclaration_OneSourceLostLeavesTheOthers()
    {
        TacticalMap map = Open(7, 4);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(
            map,
            [
                Member("P", Side.Player, 1, 1, W, Infantry),
                Member("G", Side.Hostile, 2, 1, N, body: new UnitBody(2000m, 600m, 1800m)),
                Member("K", Side.Hostile, 2, 2, N, body: new UnitBody(2400m, 2400m, 1800m)),
                Member("D", Side.Hostile, 5, 1, W),
            ],
            new DeclaredKnowledge(Side.Player, Id("D")));
        Assert.Equal("D[Declared] K[Contact]", Known(state));
        AssertSides(oracle, state, "K[Contact]", "P[Contact]");

        UnitActionResult prone = Adopt(state, "P", Posture.Prone);
        Assert.Equal((BattleCommandRefusal.None, ActionRefusal.Blocked), (prone.Refusal, prone.ActionRefusal));
        Assert.Equal("G", Ids(prone.RevealedByObstruction));
        Assert.Equal([KnowledgeBasis.Obstruction], prone.RevealedByObstruction[0].Bases);
        Assert.Equal("D[Declared] G[Obstruction] K[Contact]", Known(prone.State));
        AssertOwn(prone.State, "P", At(1, 1), W, Posture.Standing, 60, 100);

        UnitActionResult east = Turn(prone.State, "P", E);
        Assert.Equal((RotationSense.Clockwise, (StepCost?)new StepCost(4, 0)), (east.Rotation, east.Cost));
        Assert.Empty(east.Sighted);
        Assert.Empty(east.Encountered);
        Assert.Equal("D[Declared,Sight] G[Obstruction,Sight] K[Contact,Sight]", Known(east.State));
        AssertSides(oracle, east.State, "D[Sight] G[Sight] K[Contact,Sight]", "P[Contact]");

        UnitActionResult north = Turn(east.State, "P", N);
        Assert.Equal(RotationSense.CounterClockwise, north.Rotation);
        Assert.Empty(north.Disappeared);
        Assert.Equal("D[Declared] G[Obstruction] K[Contact]", Known(north.State));

        WalkResult step = Walk(north.State, "P", At(1, 0));
        Assert.True(Assert.Single(step.Steps).Outcome.Accepted);
        Assert.Equal(["G", "K"], HiddenKit.Gone(step.Steps[0]));
        Assert.Equal("D[Declared]", Known(step.State));
        AssertSides(oracle, step.State, "", "");
    }

    /// <summary>
    /// Refus de commande d'un changement de posture et d'une rotation (M7-C03, point 1 ; M7-C04 ; M7-C10) : bataille non
    /// commencée ; unité cachée et unité inexistante (même réponse, au nom près) ; unité d'un autre camp ; unité inapte (avant
    /// l'absence de profil) ; unité sans profil (avant « sans effet »). Tout refus rend l'état d'entrée, sans coût.
    /// </summary>
    [Fact]
    public void CommandRefusals_InTheirOrder_ReturnTheInputState()
    {
        TacticalMap map = Open(7, 4);
        BattleScenario scenario = NewScenario(
            map,
            [
                Member("A", Side.Player, 1, 1, N, Infantry),
                Member("U", Side.Player, 4, 3, N, null, condition: UnitCondition.ConsciousUnfit),
                Member("Z", Side.Player, 0, 3, N),
                Member("D", Side.Hostile, 5, 0, S),
                Member("Zq1", Side.Hostile, 6, 3, N, Infantry),
            ],
            new DeclaredKnowledge(Side.Player, Id("D")));
        BattleState created = BattleRules.Create(scenario).State!;
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.ChangePosture(created, Id("A"), Posture.Kneeling).Refusal);
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.Rotate(created, Id("A"), E).Refusal);
        BattleState state = Start(scenario);
        Assert.DoesNotContain("Zq1", Known(state));

        (string Id, BattleCommandRefusal Refusal)[] expected =
        [
            ("Zq1", BattleCommandRefusal.UnknownUnit),
            ("Zq2", BattleCommandRefusal.UnknownUnit),
            ("D", BattleCommandRefusal.NotOwnUnit),
            ("U", BattleCommandRefusal.UnitNotFit),
            ("Z", BattleCommandRefusal.NoProfile),
        ];
        foreach ((string id, BattleCommandRefusal refusal) in expected)
        {
            foreach (UnitActionResult result in new[]
            {
                Adopt(state, id, Posture.Kneeling),
                Adopt(state, id, Posture.Standing),
                Turn(state, id, E),
                Turn(state, id, N),
            })
            {
                Assert.Equal((refusal, ActionRefusal.None, (StepCost?)null), (result.Refusal, result.ActionRefusal, result.Cost));
                Assert.False(result.Accepted);
            }
        }

        Assert.Equal(
            Adopt(state, "Zq2", Posture.Prone).Message.Replace("Zq2", "#", StringComparison.Ordinal),
            Adopt(state, "Zq1", Posture.Prone).Message.Replace("Zq1", "#", StringComparison.Ordinal));
        Assert.Equal(
            Turn(state, "Zq2", S).Message.Replace("Zq2", "#", StringComparison.Ordinal),
            Turn(state, "Zq1", S).Message.Replace("Zq1", "#", StringComparison.Ordinal));
    }

    /// <summary>
    /// Refus d'action dans leur ordre (M7-C03 points 2 et 3 ; M7-C04) : « sans effet » avant tout coût ; TU avant énergie ;
    /// aucun refus faute de ressources ne révèle l'unité cachée qui bloquerait la place (contrôle des ressources avant
    /// l'espace). Coût d'une rotation : plus court nombre de huitièmes × coût par huitième ; énergie nulle.
    /// </summary>
    [Fact]
    public void ActionRefusals_UnchangedThenTuThenEnergy_BeforeSpace_NothingRevealed()
    {
        TacticalMap map = Open(7, 4);
        UnitProfile costly = Custom(postureCost: new StepCost(1, 5), rotationTuPerEighth: 2);
        BattleState state = Start(map,
        [
            Member("A", Side.Player, 1, 1, N, Infantry, resources: Resources(3, 100)),
            Member("G", Side.Hostile, 2, 1, N, body: new UnitBody(2000m, 600m, 1800m)),
            Member("F", Side.Player, 5, 3, S, costly, resources: Resources(60, 2)),
            Member("F0", Side.Player, 3, 3, S, costly, resources: Resources(0, 2)),
        ]);
        Assert.Equal("", Known(state));

        UnitActionResult same = Adopt(state, "A", Posture.Standing);
        Assert.Equal((ActionRefusal.Unchanged, (StepCost?)null), (same.ActionRefusal, same.Cost));
        Assert.Equal(ActionRefusal.Unchanged, Turn(state, "A", N).ActionRefusal);

        UnitActionResult prone = Adopt(state, "A", Posture.Prone);
        Assert.Equal((ActionRefusal.InsufficientTu, (StepCost?)new StepCost(8, 0)), (prone.ActionRefusal, prone.Cost));
        Assert.Equal("", Known(prone.State));
        Assert.Equal(ActionRefusal.InsufficientTu, Adopt(state, "A", Posture.Kneeling).ActionRefusal);
        UnitActionResult halfTurn = Turn(state, "A", S);
        Assert.Equal((ActionRefusal.InsufficientTu, (StepCost?)new StepCost(4, 0)), (halfTurn.ActionRefusal, halfTurn.Cost));

        UnitActionResult energy = Adopt(state, "F", Posture.Kneeling);
        Assert.Equal((ActionRefusal.InsufficientEnergy, (StepCost?)new StepCost(1, 5)), (energy.ActionRefusal, energy.Cost));
        Assert.Equal(ActionRefusal.InsufficientTu, Adopt(state, "F0", Posture.Kneeling).ActionRefusal);

        UnitActionResult shortest = Turn(state, "F", NE);
        Assert.True(shortest.Accepted);
        Assert.Equal((RotationSense.CounterClockwise, (StepCost?)new StepCost(6, 0)), (shortest.Rotation, shortest.Cost));
        AssertOwn(shortest.State, "F", At(5, 3), NE, Posture.Standing, 54, 2);

        UnitActionResult oneEighth = Turn(state, "A", NE);
        Assert.True(oneEighth.Accepted);
        AssertOwn(oneEighth.State, "A", At(1, 1), NE, Posture.Standing, 2, 100);

        // Ajouté après la relecture indépendante : l'ordre « ressources avant la place » n'était gardé ni pour les TU d'une
        // rotation ni pour l'énergie d'une posture. R (profil long, demi-diagonale 761 mm) pivoterait de N vers E à travers
        // H, cachée (x ≥ 2 200 mm) ; S, orientée W et couchée (1 800 mm de long dans le sens de son orientation, ancrée par
        // la tête, pieds en x = 3 150 mm), chevaucherait G, cachée (x ≥ 2 000 mm), qu'elle ne voit pas (G est derrière elle). Faute de TU ou
        // d'énergie : refus sans révélation ; témoins avec les ressources : Blocked, unité révélée par obstruction.
        UnitProfile deep = Custom(standing: new UnitBody(600m, 1400m, 1800m));
        BattleUnitSetup hiddenH = Member("H", Side.Hostile, 2, 1, N, body: new UnitBody(1600m, 600m, 1800m));
        BattleUnitSetup pivot = Member("R", Side.Player, 1, 1, N, deep, resources: Resources(1, 100));
        BattleState rotation = Start(Open(5, 3), [pivot, hiddenH]);
        Assert.Equal("", Known(rotation));
        UnitActionResult poorTurn = Turn(rotation, "R", E);
        Assert.Equal((ActionRefusal.InsufficientTu, (StepCost?)new StepCost(2, 0)), (poorTurn.ActionRefusal, poorTurn.Cost));
        Assert.Empty(poorTurn.RevealedByObstruction);
        Assert.Equal("", Known(poorTurn.State));
        UnitActionResult richTurn = Turn(Start(Open(5, 3), [pivot with { Resources = Resources(60, 100) }, hiddenH]), "R", E);
        Assert.Equal(ActionRefusal.Blocked, richTurn.ActionRefusal);
        Assert.Equal("H[Obstruction]", Known(richTurn.State));

        UnitProfile tiring = Custom(postureCost: new StepCost(1, 5));
        BattleUnitSetup hiddenG = Member("G", Side.Hostile, 2, 1, N, body: new UnitBody(2000m, 600m, 1800m));
        BattleUnitSetup lying = Member("S", Side.Player, 1, 1, W, tiring, resources: Resources(60, 2));
        BattleState posture = Start(Open(5, 3), [lying, hiddenG]);
        Assert.Equal("", Known(posture));
        UnitActionResult tired = Adopt(posture, "S", Posture.Prone);
        Assert.Equal((ActionRefusal.InsufficientEnergy, (StepCost?)new StepCost(1, 5)), (tired.ActionRefusal, tired.Cost));
        Assert.Empty(tired.RevealedByObstruction);
        Assert.Equal("", Known(tired.State));
        UnitActionResult rested = Adopt(Start(Open(5, 3), [lying with { Resources = Resources(60, 100) }, hiddenG]), "S", Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, rested.ActionRefusal);
        Assert.Equal("G[Obstruction]", Known(rested.State));
    }

    /// <summary>
    /// Place d'un changement de posture (M7-C03, point 4) : bloqué par une case infranchissable (profil dont le volume couché
    /// fait 1 600 mm de long ; sans le bloc, accepté) ou par une unité consciente connue (rien à révéler) ; ni un mort ni un
    /// inconscient ne bloquent, et le corps recouvert est alors connu par contact. P est orientée W : couchée, elle s'étend
    /// le long de son orientation, donc aussi vers l'est, où sont le bloc et les unités (de part et d'autre de son centre pour
    /// le volume d'essai centré de 1 600 mm, vers l'arrière depuis la tête, jusqu'à x = 3 150, pour le gabarit ancré du
    /// fantassin).
    /// </summary>
    [Fact]
    public void PostureSpace_BlockedByFixedObstacleOrKnownUnit_NotByCorpses()
    {
        UnitProfile longProne = Custom(prone: new UnitBody(600m, 1600m, 500m));
        BattleUnitSetup soldier = Member("P", Side.Player, 1, 1, W, longProne);
        TacticalMap blocked = new TacticalMapBuilder(5, 3, 1500m).Block(At(2, 1)).Build();
        UnitActionResult byBlock = Adopt(Start(blocked, [soldier]), "P", Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, byBlock.ActionRefusal);
        Assert.Empty(byBlock.RevealedByObstruction);
        AssertOwn(byBlock.State, "P", At(1, 1), W, Posture.Standing, 60, 100);
        Assert.True(Adopt(Start(Open(5, 3), [soldier]), "P", Posture.Prone).Accepted);

        BattleUnitSetup wide = Member("D", Side.Hostile, 2, 1, N, body: new UnitBody(2000m, 600m, 1800m));
        BattleState declared = Start(Open(5, 3), [Member("P", Side.Player, 1, 1, W, Infantry), wide], new DeclaredKnowledge(Side.Player, Id("D")));
        UnitActionResult byUnit = Adopt(declared, "P", Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, byUnit.ActionRefusal);
        Assert.Empty(byUnit.RevealedByObstruction);
        Assert.Equal("D[Declared]", Known(byUnit.State));

        // Le corps couvre la même emprise que D (x de 2 000 à 4 000 mm), couché dans le sens de son orientation (E).
        BattleUnitSetup body = wide with { Orientation = E, Body = new UnitBody(600m, 2000m, 500m), Posture = Posture.Prone, Resources = Resources(0, 0) };
        foreach (UnitCondition condition in new[] { UnitCondition.Dead, UnitCondition.Unconscious })
        {
            TacticalMap map = Open(5, 3);
            BattleState state = Start(map, [Member("P", Side.Player, 1, 1, W, Infantry), body with { Condition = condition }]);
            Assert.Equal("", Known(state));
            UnitActionResult lie = Adopt(state, "P", Posture.Prone);
            Assert.True(lie.Accepted, condition.ToString());
            Assert.Empty(lie.Sighted);
            AssertSides(new ObservationOracle(map), lie.State, "D[Contact]");
        }
    }

    /// <summary>
    /// Rotation volontaire (M7-C04) d'un profil long (600 × 1 400 mm, demi-diagonale 761 mm) à côté de la case
    /// infranchissable (2,1) : le volume, centré sur sa case, s'étend en cours de quart de tour jusqu'à 761 mm de part et
    /// d'autre du centre (x = 2 261 mm > 2 250 mm), vers l'est comme vers l'ouest. Les deux quarts de tour et le demi-tour
    /// (bloqué dans les deux sens sur la vue, le bloc étant connu de tous) sont refusés, sans coût ni révélation ; un
    /// huitième de tour (707 mm) passe. Sur une carte dégagée, le demi-tour prend le sens horaire (A7). Un rectangle centré
    /// balaie la même région dans les deux sens d'un demi-tour : le choix du sens n'a pas d'effet observable sur un refus
    /// (constat de l'intégration LOT-1T, qui remplace la prémisse « vers l'ouest, libre » de la première rédaction).
    /// </summary>
    [Fact]
    public void Rotation_BlockedByTheSweptVolume_InBothSenses()
    {
        UnitProfile deep = Custom(standing: new UnitBody(600m, 1400m, 1800m));
        TacticalMap map = new TacticalMapBuilder(5, 3, 1500m).Block(At(2, 1)).Build();
        BattleState state = Start(map, [Member("P", Side.Player, 1, 1, N, deep)]);

        foreach (Direction target in new[] { E, W, S })
        {
            UnitActionResult turn = Turn(state, "P", target);
            Assert.Equal(ActionRefusal.Blocked, turn.ActionRefusal);
            Assert.Empty(turn.RevealedByObstruction);
            AssertOwn(turn.State, "P", At(1, 1), N, Posture.Standing, 60, 100);
        }

        Assert.True(Turn(state, "P", NE).Accepted);

        UnitActionResult half = Turn(Start(Open(5, 3), [Member("P", Side.Player, 1, 1, N, deep)]), "P", S);
        Assert.True(half.Accepted);
        Assert.Equal((RotationSense.Clockwise, (StepCost?)new StepCost(4, 0)), (half.Rotation, half.Cost));
        AssertOwn(half.State, "P", At(1, 1), S, Posture.Standing, 56, 100);
    }

    /// <summary>
    /// Demi-tour et unité cachée (M7-C04 ; analogue d'A-6) : le sens est choisi sur la vue du Joueur, où le sens horaire est
    /// libre ; contrôlé sur l'état réel, il est bloqué par G, caché : refus sans coût, G révélé par obstruction, sans repli
    /// sur l'autre sens. Le même ordre, G désormais connu, est refusé sur la vue (les deux sens d'un demi-tour balaient la
    /// même région), sans nouvelle révélation. Jumeau sans G : sens horaire.
    /// </summary>
    [Fact]
    public void HalfTurn_SenseChosenOnTheView_HiddenBlockerRevealedWithoutFallback()
    {
        UnitProfile deep = Custom(standing: new UnitBody(600m, 1400m, 1800m));
        BattleUnitSetup soldier = Member("P", Side.Player, 2, 1, N, deep);
        BattleUnitSetup hidden = Member("G", Side.Hostile, 3, 1, N, body: new UnitBody(1600m, 600m, 1800m));
        TacticalMap map = Open(6, 3);

        UnitActionResult free = Turn(Start(map, [soldier]), "P", S);
        Assert.Equal((true, RotationSense.Clockwise), (free.Accepted, free.Rotation));

        BattleState state = Start(map, [soldier, hidden]);
        Assert.Equal("", Known(state));
        UnitActionResult blocked = Turn(state, "P", S);
        Assert.Equal(ActionRefusal.Blocked, blocked.ActionRefusal);
        Assert.Equal("G", Ids(blocked.RevealedByObstruction));
        Assert.Equal("G[Obstruction]", Known(blocked.State));
        AssertOwn(blocked.State, "P", At(2, 1), N, Posture.Standing, 60, 100);

        UnitActionResult retried = Turn(blocked.State, "P", S);
        Assert.Equal(ActionRefusal.Blocked, retried.ActionRefusal);
        Assert.Empty(retried.RevealedByObstruction);
        Assert.Equal("G[Obstruction]", Known(retried.State));
        AssertOwn(retried.State, "P", At(2, 1), N, Posture.Standing, 60, 100);
    }

    /// <summary>
    /// Rencontre pendant une rotation acceptée (M7-C04, M6-C13) : P tourne de N vers W (2 huitièmes antihoraires) ; à
    /// mi-course, son coin atteint x = 1 924 mm et recouvre le corps C (x ≥ 1 850), caché ; ni au départ ni à l'arrivée il
    /// ne le touche, et il ne le voit pas. C est restitué comme rencontré ; aucune vue ne le garde.
    /// </summary>
    [Fact]
    public void Rotation_EncounterOfAHiddenCorpse_IsReported_NotKept()
    {
        TacticalMap map = Open(5, 3);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map,
        [
            Member("P", Side.Player, 1, 1, N, Infantry),
            Member("C", Side.Hostile, 2, 1, E, null, Posture.Prone, UnitCondition.Dead, Resources(0, 0), new UnitBody(600m, 2300m, 500m)),
        ]);
        AssertSides(oracle, state, "");

        UnitActionResult turn = Turn(state, "P", W);
        Assert.Equal((true, RotationSense.CounterClockwise, (StepCost?)new StepCost(2, 0)), (turn.Accepted, turn.Rotation, turn.Cost));
        Assert.Equal("C", Ids(turn.Encountered));
        Assert.Equal("C", Ids(turn.Disappeared));
        Assert.Empty(turn.Sighted);
        AssertSides(oracle, turn.State, "");
        Assert.Equal("", Known(turn.State));
    }

    /// <summary>
    /// Moments de réévaluation (M7-C09) : ni une sélection, ni une demande de zone, ni une fin de phase, ni un changement de
    /// tour ne changent une vue ; la vue d'un camp persiste tant que l'état physique ne change pas.
    /// </summary>
    [Fact]
    public void Reevaluation_NeverBySelectionZoneOrPhase()
    {
        BattleState state = Adopt(Scenario(), "P4", Posture.Standing).State;
        string[] views = Enum.GetValues<Side>().Select(side => Known(state, side)).ToArray();
        Assert.True(BattleRules.CheckSelection(state, Id("P3")).Accepted);
        Assert.True(BattleRules.ComputeReachableZone(state, Id("P1")).Accepted);
        BattleProgress next = BattleRules.EndPlayerPhase(state);
        Assert.Equal(2, next.State.Turn);
        Assert.Equal(views, Enum.GetValues<Side>().Select(side => Known(next.State, side)));
    }

    /// <summary>
    /// Non-fuite (M7-C10 ; technique du jumeau de <see cref="BattleHiddenNonLeakTests"/>). Deux batailles identiques sur le
    /// scénario, sauf X, Hostile conscient à profil caché en (9,5), que l'oracle aminci de 1 mm ne montre à aucun soldat
    /// dans aucun état de la séquence. Tout ce que le Joueur reçoit est identique : début, sélections, zones et chemins,
    /// changements de posture et rotations (y compris refusés), marches (dont l'interruption), fin de phase ; une commande
    /// sur X reçoit la réponse d'une unité inexistante.
    /// </summary>
    [Fact]
    public void NonLeak_TwinScenarios_DifferingOnlyByAHiddenHostile_GiveThePlayerTheSameAnswers()
    {
        BattleScenario withoutX = ObservationScenario.Build();
        BattleScenario withX = withoutX with { Units = [.. withoutX.Units, Member("X", Side.Hostile, 9, 5, W, Infantry, resources: new UnitResources(60, 60, 100, 20, 60, 100))] };
        BattleProgress beginA = BattleRules.Begin(BattleRules.Create(withX).State!);
        BattleProgress beginB = BattleRules.Begin(BattleRules.Create(withoutX).State!);
        Assert.Equal(BattleTestData.Observe(beginB), BattleTestData.Observe(beginA));
        BattleState a = beginA.State;
        BattleState b = beginB.State;
        var thin = new ObservationOracle(withX.Map, -1);

        void Same(Func<BattleState, object> command, Func<object, BattleState?> next, string label)
        {
            object resultA = command(a);
            object resultB = command(b);
            Assert.True(BattleTestData.Observe(resultB) == BattleTestData.Observe(resultA), label);
            if (next(resultA) is BattleState stateA)
            {
                ObservedUnit[] units = Physical(stateA);
                ObservedUnit x = units.Single(unit => unit.Id.Value == "X");
                Assert.DoesNotContain(units.Where(unit => unit.Side == Side.Player), soldier => thin.Sees(soldier, x));
                a = stateA;
                b = next(resultB)!;
            }
        }

        string[] ids = ["P1", "P2", "P3", "P4", "H1", "X", "Inexistante"];
        foreach (string id in ids)
        {
            Same(state => BattleRules.CheckSelection(state, Id(id)), _ => null, "sélection " + id);
            Same(state => Zone(state, id), _ => null, "zone " + id);
            Same(state => BattleRules.ChangePosture(state, Id(id), Posture.Prone), _ => null, "posture " + id);
            Same(state => BattleRules.Rotate(state, Id(id), SW), _ => null, "rotation " + id);
        }

        Same(state => BattleRules.Rotate(state, Id("P3"), E), result => ((UnitActionResult)result).State, "P3 vers l'est");
        Same(state => BattleRules.ChangePosture(state, Id("P4"), Posture.Standing), result => ((UnitActionResult)result).State, "P4 debout");
        Same(state => BattleRules.OrderWalk(state, Id("P2"), At(3, 10)), result => ((WalkResult)result).State, "marche de P2");
        Same(state => BattleRules.OrderWalk(state, Id("P1"), At(11, 1)), result => ((WalkResult)result).State, "marche de P1");
        Same(state => BattleRules.Rotate(state, Id("P1"), N), result => ((UnitActionResult)result).State, "P1 vers le nord");
        Same(state => BattleRules.OrderWalk(state, Id("P1"), At(11, 1)), result => ((WalkResult)result).State, "reprise de P1");
        Same(state => BattleRules.OrderWalk(state, Id("P1"), At(11, 1)), result => ((WalkResult)result).State, "fin de la marche de P1");
        Same(state => BattleRules.ChangePosture(state, Id("P4"), Posture.Kneeling), result => ((UnitActionResult)result).State, "P4 agenouillé");
        foreach (string id in ids)
        {
            Same(state => Zone(state, id), _ => null, "zone finale " + id);
        }

        Same(state => BattleRules.EndPlayerPhase(state), result => ((BattleProgress)result).State, "fin de phase");
    }

    private static string Zone(BattleState state, string id)
    {
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
        return BattleTestData.Observe(zone) + string.Concat(zone.Cells.Select(cell => $" {cell}:{BattleTestData.Observe(zone.PathTo(cell))}"));
    }
}
