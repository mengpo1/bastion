using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Marche multi-unités, occupants connus (tranche I2 de MEC-0006 ; mandat LOT-1R §5 et §10 ; M6-C09, M6-C10 ;
/// LOT-1P livrable 4 §3) : ordres, refus, ressources individuelles, tours, exécution pas à pas, garde d'incrément,
/// déterminisme et surface. Les attendus se déduisent du mandat, de MEC-0006, de MEC-0003 (A1 à A9, G3, G4, Q4.16) et
/// de MEC-0004, jamais du code produit. Cases de 1 500 mm, barème initial (pas orthogonal : 4 TU et 2 d'énergie ;
/// diagonal : 6 TU et 3 d'énergie), unités de 600 × 600 mm sauf mention contraire ; repère : colonne vers l'est,
/// ligne vers le sud.
/// </summary>
public class BattleWalkTests
{
    private static UnitResources Resources(int maxTu, int tuRecovery, int maxEnergy, int energyRecovery, int tu, int energy) =>
        new(maxTu, tuRecovery, maxEnergy, energyRecovery, tu, energy);

    /// <summary>Six TU et 100 d'énergie, sans récupération : un seul pas, la zone est l'ensemble des pas admis.</summary>
    private static UnitResources OneStep => Resources(6, 0, 100, 0, 6, 100);

    /// <summary>
    /// Scénario de marche : barème initial de MEC-0003 et, garde d'incrément de la tranche I2, toutes les unités
    /// non-Joueur déclarées connues du Joueur.
    /// </summary>
    private static BattleScenario Walking(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleScenario scenario = Scenario(map, units, units.Where(unit => unit.Side != Side.Player).Select(unit => Declare(Side.Player, unit.Id.Value)));
        return scenario with { MovementRules = MovementRules.Initial };
    }

    /// <summary>Une unité telle que le Joueur la voit (surface publique).</summary>
    private static KnownUnit Seen(BattleState state, string id) => state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id(id));

    private static void AssertUnit(BattleState state, string id, GridPosition position, Direction orientation, int tu, int energy)
    {
        KnownUnit unit = Seen(state, id);
        Assert.Equal((position, orientation, tu, energy), (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy));
    }

    /// <summary>Ordre accepté et exécuté en entier ; rend le nouvel état.</summary>
    private static BattleState Walk(BattleState state, string id, GridPosition destination, Direction[] path, int tu, int energy)
    {
        WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
        Assert.True(walk.Accepted, walk.Message);
        Assert.NotNull(walk.Order);
        Assert.Equal(path, walk.Order!.Path!.Steps);
        Assert.Equal((tu, energy), (walk.Order.Path.Tu, walk.Order.Path.Energy));
        Assert.True(walk.Order.Execution!.Completed, walk.Message);
        Assert.Equal(destination, walk.Order.FinalState.Position);
        return walk.State;
    }

    /// <summary>Ordre refusé sans aucun effet (M6-I06) : état d'entrée rendu tel quel, aucun ordre exécuté.</summary>
    private static void AssertRefused(BattleState state, string id, GridPosition destination, BattleCommandRefusal expected)
    {
        string before = Observe(state);
        WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
        Assert.Equal(expected, walk.Refusal);
        Assert.False(walk.Accepted);
        Assert.Same(state, walk.State);
        Assert.Null(walk.Order);
        Assert.Equal(before, Observe(state));
    }

    /// <summary>Aucun pas exécuté : relevé public et état réel identiques à ceux de l'état d'entrée.</summary>
    private static void AssertUnchanged(BattleState before, BattleState after)
    {
        Assert.Equal(Observe(before), Observe(after));
        Assert.Equal(before.Units, after.Units);
    }

    private static HashSet<GridPosition> ZoneOf(BattleState state, string id)
    {
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
        Assert.True(zone.Accepted, zone.Message);
        return zone.Cells.ToHashSet();
    }

    // ------------------------------------------------------------------------------------------------
    // Comportements 1, 2 et 9 du §10 : plusieurs soldats, ressources individuelles, récupération
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportements 1, 2 et 9 du §10 ; M6-C09 ; TJ-07 ; T1K-59. P1 (24 TU, 100 d'énergie, récupérations 24 et 20) et P2
    /// (60 TU, 3 d'énergie sur 10, sans récupération d'énergie) marchent tour à tour : chaque zone est calculée avec
    /// les ressources propres de l'unité (G3, Z1) ; P1, puis P2, puis P1 encore (TJ-07) : les restes de chacun sont
    /// conservés. P2 à 0 d'énergie, puis P1 à 0 TU restent sélectionnables, sans zone, et leurs ordres sont refusés
    /// sans effet (T1K-59). La fin de phase ouvre le tour 2 : P1 récupère 24 TU et son énergie jusqu'au plafond
    /// (MEC-0004 §3.1), puis remarche.
    /// </summary>
    [Fact]
    public void Behaviours1_2_9_TJ07_T1K59_SoldiersAlternate_WithIndividualResources_ThenRecoverAndWalkAgain()
    {
        BattleState state = Begun(Walking(
            OpenMap(6, 6),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 5, resources: Resources(24, 24, 100, 20, 24, 100)),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 5, 5, resources: Resources(60, 60, 10, 0, 60, 3)))).State;

        // Zones individuelles : P2 n'a d'énergie que pour un pas ; P1 va jusqu'à 24 TU (G3, Z1).
        Assert.Equal(new HashSet<GridPosition> { At(4, 4), At(5, 4), At(4, 5) }, ZoneOf(state, "P2"));
        ReachableZone p1Zone = BattleRules.ComputeReachableZone(state, Id("P1"));
        Assert.Equal([Direction.N, Direction.N, Direction.N, Direction.N, Direction.N], p1Zone.PathTo(At(0, 0))!.Steps);
        Assert.Equal([Direction.NE, Direction.NE, Direction.NE, Direction.NE], p1Zone.PathTo(At(4, 1))!.Steps);
        Assert.False(p1Zone.Contains(At(5, 0)));

        state = Walk(state, "P1", At(0, 4), [Direction.N], 4, 2);
        AssertUnit(state, "P1", At(0, 4), Direction.N, 20, 98);
        AssertUnit(state, "P2", At(5, 5), Direction.N, 60, 3);

        Assert.True(BattleRules.CheckSelection(state, Id("P2")).Accepted);
        WalkResult p2Walk = BattleRules.OrderWalk(state, Id("P2"), At(4, 4));
        state = Walk(state, "P2", At(4, 4), [Direction.NW], 6, 3);
        Assert.Equal(RotationSense.CounterClockwise, p2Walk.Order!.Execution!.Steps[0].Rotation);
        Assert.Equal(Direction.N, p2Walk.Order.Execution.Steps[0].Passage);
        AssertUnit(state, "P2", At(4, 4), Direction.NW, 54, 0);
        AssertUnit(state, "P1", At(0, 4), Direction.N, 20, 98);

        // TJ-07 : retour à P1, avec ses restes.
        state = Walk(state, "P1", At(0, 3), [Direction.N], 4, 2);
        AssertUnit(state, "P1", At(0, 3), Direction.N, 16, 96);
        AssertUnit(state, "P2", At(4, 4), Direction.NW, 54, 0);

        // T1K-59 : P2 à 0 d'énergie reste apte et sélectionnable, mais rien n'est payable.
        Assert.True(BattleRules.CheckSelection(state, Id("P2")).Accepted);
        Assert.Empty(ZoneOf(state, "P2"));
        AssertRefused(state, "P2", At(4, 3), BattleCommandRefusal.DestinationOutsideZone);

        // P1 épuise ses TU, puis reste sélectionnable, sans zone.
        state = Walk(state, "P1", At(4, 3), [Direction.E, Direction.E, Direction.E, Direction.E], 16, 8);
        AssertUnit(state, "P1", At(4, 3), Direction.E, 0, 88);
        Assert.True(BattleRules.CheckSelection(state, Id("P1")).Accepted);
        Assert.Empty(ZoneOf(state, "P1"));
        AssertRefused(state, "P1", At(4, 2), BattleCommandRefusal.DestinationOutsideZone);

        // Comportement 9 : récupération à l'entrée de la phase Joueur du tour 2, puis reprise de la marche.
        BattleProgress next = BattleRules.EndPlayerPhase(state);
        Assert.True(next.Accepted);
        state = next.State;
        Assert.Equal((2, Side.Player, BattleStatus.AwaitingPlayer), (state.Turn, state.ActiveSide, state.Status));
        AssertUnit(state, "P1", At(4, 3), Direction.E, 24, 100);
        AssertUnit(state, "P2", At(4, 4), Direction.NW, 60, 0);
        WalkResult again = BattleRules.OrderWalk(state, Id("P1"), At(4, 2));
        state = Walk(state, "P1", At(4, 2), [Direction.N], 4, 2);
        Assert.Equal(RotationSense.CounterClockwise, again.Order!.Execution!.Steps[0].Rotation);
        AssertUnit(state, "P1", At(4, 2), Direction.N, 20, 98);
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 3 : unités conscientes connues
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 3 du §10 ; M6-C09 ; TJ-11, TJ-12, T1K-35, T1K-60. Carte de 5 × 3 ; P1 en (0,1), orientée E ; une
    /// unité consciente connue B en (2,1) : Hostile apte, Neutre inapte (T1K-35) ou du Joueur inapte (T1K-60). Sa case
    /// n'est pas une destination (TJ-11). Le chemin vers (4,1) la contourne (TJ-12) : sans B, [E, E, E, E] coûte 16 TU ;
    /// avec B, le meilleur chemin coûte 20 TU et 10 d'énergie, deux diagonales et deux pas E, et parmi eux la plus petite
    /// suite de directions (Q4.16) est [NE, E, E, SE]. Avec 16 TU seulement, (4,1) n'est plus atteignable : un autre
    /// chemin n'est pris que s'il est payable (G4, G3). Une unité du Joueur inapte bloque et ne reçoit aucun ordre.
    /// </summary>
    [Theory]
    [InlineData(Side.Hostile, UnitCondition.ConsciousFit)]
    [InlineData(Side.Neutral, UnitCondition.ConsciousUnfit)]
    [InlineData(Side.Player, UnitCondition.ConsciousUnfit)]
    public void Behaviour3_TJ11_TJ12_T1K35_T1K60_KnownConsciousUnits_AreNeitherADestinationNorCrossed(Side side, UnitCondition condition)
    {
        BattleUnitSetup blocker = Unit("B", side, condition, 2, 1);
        BattleState state = Begun(Walking(OpenMap(5, 3), Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E), blocker)).State;

        Assert.DoesNotContain(At(2, 1), ZoneOf(state, "P1"));
        AssertRefused(state, "P1", At(2, 1), BattleCommandRefusal.DestinationOutsideZone);

        BattleState walked = Walk(state, "P1", At(4, 1), [Direction.NE, Direction.E, Direction.E, Direction.SE], 20, 10);
        AssertUnit(walked, "P1", At(4, 1), Direction.SE, 40, 90);
        Assert.Equal(At(2, 1), Seen(walked, "B").Position);

        UnitResources sixteen = Resources(16, 0, 100, 0, 16, 100);
        BattleState short16 = Begun(Walking(OpenMap(5, 3), Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E, resources: sixteen), blocker)).State;
        Assert.DoesNotContain(At(4, 1), ZoneOf(short16, "P1"));
        BattleState alone = Begun(Walking(OpenMap(5, 3), Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E, resources: sixteen))).State;
        Walk(alone, "P1", At(4, 1), [Direction.E, Direction.E, Direction.E, Direction.E], 16, 8);

        if (side == Side.Player)
        {
            Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.ComputeReachableZone(state, Id("B")).Refusal);
            AssertRefused(state, "B", At(2, 2), BattleCommandRefusal.UnitNotFit);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 4 : corps
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 4 du §10 ; M6-C09, M6-C10 ; TJ-13, T1K-36 (ordre), T1K-38. Carte de 5 × 3 ; P1 en (0,1), orientée E ;
    /// un mort Hostile couché de 600 × 1 800 mm (long dans le sens de son orientation, E) en (2,1) et un inconscient du
    /// Joueur en (3,1) ; un mort du Joueur en (3,0), orienté E (gabarit couché de 1 800 mm ancré par la tête : de ses pieds,
    /// x = 2 850, à sa tête, x = 4 650). Les corps sont
    /// traversables et atteignables (S10, ARB-B) : le chemin vers (4,1) est [E, E, E, E], 16 TU, comme sans eux ; P1
    /// s'arrête sur le mort, puis repart à travers l'inconscient. Un inconscient ou un mort du Joueur ne reçoit aucun
    /// ordre (T1K-36), sans effet.
    /// </summary>
    [Fact]
    public void Behaviour4_TJ13_T1K36_T1K38_BodiesAreCrossedAndReached_AndReceiveNoOrder()
    {
        BattleState state = Begun(Walking(
            OpenMap(5, 3),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E),
            Unit("H1", Side.Hostile, UnitCondition.Dead, 2, 1, Direction.E, Posture.Prone, Prone),
            Unit("P8", Side.Player, UnitCondition.Unconscious, 3, 1, Direction.N, Posture.Prone, Prone),
            Unit("P9", Side.Player, UnitCondition.Dead, 3, 0, Direction.E, Posture.Prone, Prone))).State;

        HashSet<GridPosition> zone = ZoneOf(state, "P1");
        Assert.Contains(At(2, 1), zone);
        Assert.Contains(At(3, 1), zone);
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E], BattleRules.ComputeReachableZone(state, Id("P1")).PathTo(At(4, 1))!.Steps);

        state = Walk(state, "P1", At(2, 1), [Direction.E, Direction.E], 8, 4);
        state = Walk(state, "P1", At(4, 1), [Direction.E, Direction.E], 8, 4);
        AssertUnit(state, "P1", At(4, 1), Direction.E, 44, 92);

        foreach (string body in new[] { "P8", "P9" })
        {
            Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.ComputeReachableZone(state, Id(body)).Refusal);
            AssertRefused(state, body, At(1, 1), BattleCommandRefusal.UnitNotFit);
        }

        AssertRefused(state, "H1", At(1, 1), BattleCommandRefusal.NotOwnUnit);
    }

    /// <summary>
    /// Comportements 4, 5 et 6 du §10 ; T1K-72, T1K-69, T1K-70 en mouvement ; T1K-52, T1K-64. Carte de 5 × 5 ; W, de
    /// 2 400 × 600 mm, orientée N en (2,2), un seul pas payable. À l'est, en (3,2), une unité de 600 × 600 mm la touche
    /// au repos (faces à x = 4 200 mm). Toute rotation fait passer un coin de rayon √(1 200² + 300²) ≈ 1 236,9 mm par la
    /// direction de l'est, donc dans cette unité. Inconsciente, elle est traversée, rotations comprises (T1K-72, ARB-B,
    /// A-5) : la zone est celle de MEC-0003 sur la même carte sans unité, les huit cases voisines. Consciente, toute
    /// rotation est refusée (T1K-69) et seul le pas N, sans rotation, reste admis, l'emprise glissant au contact
    /// (T1K-70 en mouvement). Au nord, en (2,1) : un inconscient laisse le pas NE prendre le passage N, prioritaire
    /// (T1K-52) ; une unité consciente le bloque, et le pas prend le passage E (T1K-64).
    /// </summary>
    [Fact]
    public void Behaviours4_5_6_T1K72_T1K69_T1K70_T1K52_T1K64_BodiesAreSweptFreely_ConsciousUnitsBlockRotationsAndPassages()
    {
        var wide = new UnitBody(2400m, 600m, 1800m);
        BattleState WithNeighbour(UnitCondition condition, int column, int row) => Begun(Walking(
            OpenMap(5, 5),
            Unit("W", Side.Player, UnitCondition.ConsciousFit, 2, 2, Direction.N, body: wide, resources: OneStep),
            Unit("U", Side.Neutral, condition, column, row, Direction.N, condition.IsConscious() ? Posture.Standing : Posture.Prone, Standing))).State;

        var reference = new MovementModel(OpenMap(5, 5), MovementRules.Initial, wide);
        HashSet<GridPosition> mec0003 = reference.ComputeReachability(reference.CreateState(At(2, 2), Direction.N, 6, 100)).Zone.ToHashSet();
        Assert.Equal(8, mec0003.Count);

        BattleState body = WithNeighbour(UnitCondition.Unconscious, 3, 2);
        Assert.Equal(mec0003, ZoneOf(body, "W"));
        WalkResult throughBody = BattleRules.OrderWalk(body, Id("W"), At(3, 1));
        Assert.Equal((RotationSense.Clockwise, (Direction?)Direction.N), (throughBody.Order!.Execution!.Steps[0].Rotation, throughBody.Order.Execution.Steps[0].Passage));

        BattleState conscious = WithNeighbour(UnitCondition.ConsciousFit, 3, 2);
        Assert.Equal(new HashSet<GridPosition> { At(2, 1) }, ZoneOf(conscious, "W"));
        BattleState slid = Walk(conscious, "W", At(2, 1), [Direction.N], 4, 2);
        AssertUnit(slid, "W", At(2, 1), Direction.N, 2, 98);

        WalkResult northBody = BattleRules.OrderWalk(WithNeighbour(UnitCondition.Unconscious, 2, 1), Id("W"), At(3, 1));
        Assert.Equal(Direction.N, northBody.Order!.Execution!.Steps[0].Passage);
        WalkResult northConscious = BattleRules.OrderWalk(WithNeighbour(UnitCondition.ConsciousUnfit, 2, 1), Id("W"), At(3, 1));
        Assert.True(northConscious.Order!.Execution!.Completed, northConscious.Message);
        Assert.Equal(Direction.E, northConscious.Order.Execution.Steps[0].Passage);
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 5 : grandes emprises
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 5 du §10 ; M6-C09 ; T1K-49. Carte de 5 × 5 ; H, de 2 700 × 1 200 mm, orientée N en (2,2) : son
    /// emprise couvre x de 1 650 à 4 350 mm et dépasse sa case de 600 mm à l'ouest et à l'est. Une unité de 600 mm ne
    /// peut se tenir ni en (1,2) ni en (3,2) ; P1, en (0,2) orientée E, contourne H par le nord : [NE, E, E, SE],
    /// 20 TU. Avec une unité de 600 mm à la place de H, (1,2) et (3,2) sont atteignables : seul le volume réel compte
    /// (Q1.2, sans restriction de dimension, 1P-Q4).
    /// </summary>
    [Fact]
    public void Behaviour5_T1K49_ALargeUnitExcludesTheNeighbourCellsItsVolumeReaches_AndIsGoneAround()
    {
        BattleState large = Begun(Walking(
            OpenMap(5, 5),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 2, Direction.E),
            Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 2, 2, body: new UnitBody(2700m, 1200m, 2000m)))).State;
        HashSet<GridPosition> zone = ZoneOf(large, "P1");
        Assert.DoesNotContain(At(1, 2), zone);
        Assert.DoesNotContain(At(2, 2), zone);
        Assert.DoesNotContain(At(3, 2), zone);
        Assert.Superset(new HashSet<GridPosition> { At(1, 1), At(2, 1), At(3, 1), At(1, 3), At(2, 3), At(3, 3), At(4, 2) }, zone);
        Walk(large, "P1", At(4, 2), [Direction.NE, Direction.E, Direction.E, Direction.SE], 20, 10);

        BattleState small = Begun(Walking(
            OpenMap(5, 5),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 2, Direction.E),
            Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 2, 2))).State;
        Assert.Superset(new HashSet<GridPosition> { At(1, 2), At(3, 2) }, ZoneOf(small, "P1"));
    }

    /// <summary>
    /// Comportement 5 du §10 ; M6-C11 ; T1K-49 ; MEC-0003 T13 en 1 600 × 1 600 mm. Une unité consciente de
    /// 1 500 × 1 500 mm, orientée N et centrée sur sa case, occupe exactement le carré de cette case. Dans les données de
    /// T13, elle remplace la case infranchissable (3,1) : une grande unité mobile de 1 600 × 1 600 mm, en (2,4)
    /// orientée N, puis en (2,3), retrouve la zone, les chemins et leurs coûts de MEC-0003 avec la case infranchissable,
    /// dont le chemin [NE, NW] de 12 TU et 6 d'énergie vers (2,2), par les passages N puis W, et l'arrivée orientée NW.
    /// </summary>
    [Fact]
    public void Behaviour5_T13_AConsciousUnitFillingACell_ReplacesTheImpassableCell_ForALargeWalker()
    {
        var square = new UnitBody(1600m, 1600m, 1800m);
        var reference = new MovementModel(new TacticalMapBuilder(5, 6, 1500m).Block(At(3, 1)).Build(), MovementRules.Initial, square);
        BattleState state = Begun(Walking(
            OpenMap(5, 6),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 2, 4, body: square, resources: Resources(60, 0, 100, 0, 60, 100)),
            Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 3, 1, body: new UnitBody(1500m, 1500m, 1800m)))).State;

        void SameZoneAsMec0003(BattleState battle, UnitState start)
        {
            Reachability expected = reference.ComputeReachability(start);
            ReachableZone actual = BattleRules.ComputeReachableZone(battle, Id("P1"));
            Assert.Equal(expected.Zone.ToHashSet(), actual.Cells.ToHashSet());
            foreach (GridPosition cell in expected.Zone)
            {
                Assert.True(expected.TryGetPath(cell, out PlannedPath? path));
                PlannedPath battlePath = actual.PathTo(cell)!;
                Assert.Equal(path.Steps, battlePath.Steps);
                Assert.Equal((path.Tu, path.Energy), (battlePath.Tu, battlePath.Energy));
            }
        }

        SameZoneAsMec0003(state, reference.CreateState(At(2, 4), Direction.N, 60, 100));
        WalkResult toTarget = BattleRules.OrderWalk(state, Id("P1"), At(2, 2));
        Assert.Equal([Direction.NE, Direction.NW], toTarget.Order!.Path!.Steps);
        Assert.Equal((12, 6), (toTarget.Order.Path.Tu, toTarget.Order.Path.Energy));
        Assert.Equal([Direction.N, Direction.W], toTarget.Order.Execution!.Steps.Select(step => step.Passage!.Value));
        AssertUnit(toTarget.State, "P1", At(2, 2), Direction.NW, 48, 94);

        BattleState firstStep = Walk(state, "P1", At(2, 3), [Direction.N], 4, 2);
        SameZoneAsMec0003(firstStep, reference.CreateState(At(2, 3), Direction.N, 56, 98));
        Assert.NotEqual([Direction.N], BattleRules.ComputeReachableZone(firstStep, Id("P1")).PathTo(At(2, 2))?.Steps ?? []);
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 6 : passages diagonaux près d'unités connues
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 6 du §10 ; M6-C09, M6-C10 (A-6) ; T1K-50, T1K-51, T1K-63, T1K-64, T1K-88 ; TJ-26 (occupant connu).
    /// Carte de 4 × 4 ; P1 en (1,2), orientée N, un seul pas payable ; pas NE vers (2,1), passages N par (1,1) et E par
    /// (2,2). Sans voisin, ou avec un voisin conscient qui ne touche aucun passage, en (0,2) ou en (2,2), le pas prend le
    /// passage N, prioritaire (A3 ; T1K-63, T1K-50, T1K-88). Une unité en (1,1) bloque le passage N : le passage E est
    /// pris (T1K-64). Avec (1,1) et (2,2) occupées, le pas est refusé, bien que la topologie l'admette (T1K-51) : (2,1)
    /// n'est pas dans la zone. Rotation N → NE horaire, coût d'un seul pas diagonal (6 TU, 3 d'énergie).
    /// </summary>
    [Theory]
    [InlineData("", Direction.N)]
    [InlineData("0,2", Direction.N)]
    [InlineData("2,2", Direction.N)]
    [InlineData("1,1", Direction.E)]
    [InlineData("1,1;2,2", null)]
    public void Behaviour6_T1K50_T1K51_T1K63_T1K64_T1K88_DiagonalPassageNextToKnownUnits(string neighbours, Direction? expectedPassage)
    {
        var units = new List<BattleUnitSetup> { Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 2, resources: OneStep) };
        foreach (string cell in neighbours.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int[] xy = cell.Split(',').Select(int.Parse).ToArray();
            units.Add(Unit($"N{units.Count}", Side.Neutral, UnitCondition.ConsciousFit, xy[0], xy[1]));
        }

        BattleState state = Begun(Walking(OpenMap(4, 4), [.. units])).State;
        if (expectedPassage is null)
        {
            Assert.DoesNotContain(At(2, 1), ZoneOf(state, "P1"));
            AssertRefused(state, "P1", At(2, 1), BattleCommandRefusal.DestinationOutsideZone);
            return;
        }

        WalkResult walk = BattleRules.OrderWalk(state, Id("P1"), At(2, 1));
        Walk(state, "P1", At(2, 1), [Direction.NE], 6, 3);
        StepOutcome step = Assert.Single(walk.Order!.Execution!.Steps);
        Assert.Equal((RotationSense.Clockwise, expectedPassage, new StepCost(6, 3)), (step.Rotation, step.Passage, step.Cost!.Value));
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 7 : posture
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 7 du §10 ; M6-C09 (B-8, 1P-C-3, 1Q-T1) ; T1K-96, T1K-99 (ordre), T1K-53 (ordre refusé). Les unités
    /// aptes agenouillée (P1) et couchée (P2) restent sélectionnables, mais zone et ordre sont refusés « posture non
    /// debout », sans redressement ni débit, l'état rendu étant celui d'entrée. Leurs volumes, de types et postures
    /// différents, sont contrôlés : P3, debout, ne peut s'arrêter ni sur l'une ni sur l'autre (T1K-53). Sans P3, toutes
    /// les unités aptes du Joueur sont non debout : le Joueur reste apte, garde la fin de phase explicite, et la bataille
    /// passe au tour 2 sans suspension B-3 (T1K-99).
    /// </summary>
    [Fact]
    public void Behaviour7_T1K53_T1K96_T1K99_NonStandingUnitsAreRefused_WithoutRaisingOrDebit_AndTheirVolumesBlock()
    {
        BattleUnitSetup kneeling = Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, Direction.E, Posture.Kneeling, Kneeling);
        BattleUnitSetup prone = Unit("P2", Side.Player, UnitCondition.ConsciousFit, 2, 2, Direction.E, Posture.Prone, Prone);
        BattleUnitSetup standing = Unit("P3", Side.Player, UnitCondition.ConsciousFit, 0, 2, Direction.E);
        BattleState state = Begun(Walking(OpenMap(5, 5), kneeling, prone, standing)).State;

        foreach (string id in new[] { "P1", "P2" })
        {
            Assert.True(BattleRules.CheckSelection(state, Id(id)).Accepted);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
            Assert.Equal(BattleCommandRefusal.NotStanding, zone.Refusal);
            Assert.Empty(zone.Cells);
            AssertRefused(state, id, At(1, 1), BattleCommandRefusal.NotStanding);
            Assert.Equal(id == "P1" ? Posture.Kneeling : Posture.Prone, Seen(state, id).Posture);
            Assert.Equal((60, 100), (Seen(state, id).Resources!.Tu, Seen(state, id).Resources!.Energy));
        }

        HashSet<GridPosition> zone3 = ZoneOf(state, "P3");
        Assert.DoesNotContain(At(0, 0), zone3);
        Assert.DoesNotContain(At(2, 2), zone3);
        Assert.Contains(At(1, 0), zone3);

        BattleState onlyNonStanding = Begun(Walking(OpenMap(5, 5), kneeling, prone)).State;
        AssertRefused(onlyNonStanding, "P2", At(3, 2), BattleCommandRefusal.NotStanding);
        BattleProgress end = BattleRules.EndPlayerPhase(onlyNonStanding);
        Assert.True(end.Accepted);
        Assert.Equal((2, BattleStatus.AwaitingPlayer), (end.State.Turn, end.State.Status));
    }

    // ------------------------------------------------------------------------------------------------
    // Comportement 8 et M6-C10 : exécution sur un état réel différent du plan (voie interne)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// État que l'API publique ne permet pas de construire en I2 : la bataille est créée sans barème, ce qui admet des
    /// unités cachées comme en I1, puis commencée ; le constructeur interne de <see cref="BattleState"/> lui ajoute le
    /// barème initial, que la garde d'incrément aurait refusé à la création. La planification lit la vue du Joueur,
    /// l'exécution l'état réel : c'est la seule voie qui exerce un refus à l'exécution. Seuls les effets de M6-C10 et
    /// M6-C16 y sont contrôlés, aucune règle de révélation de la tranche I3.
    /// </summary>
    private static BattleState RulesDespiteHiddenUnits(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleState begun = Begun(Scenario(map, units, units.Where(unit => unit.Side != Side.Player && unit.Id.Value != "H").Select(unit => Declare(Side.Player, unit.Id.Value)))).State;
        Assert.DoesNotContain(begun.ViewOf(Side.Player).Units, unit => unit.Id == Id("H"));
        return new BattleState(begun.Map, begun.Relations, begun.Units, begun.Declarations, MovementRules.Initial, begun.Turn, begun.ActiveSide, begun.Status, begun.Suspension);
    }

    /// <summary>
    /// Comportement 8 du §10 ; M6-C10 (A9, Q3.4, Q4.21, A-6) ; T1K-66, T1K-93 ; TJ-26 (pas de repli). Voie interne
    /// (<see cref="RulesDespiteHiddenUnits"/>), H étant une unité consciente que la vue du Joueur ignore.
    /// (a) Carte de 6 × 3, P1 en (0,1) orientée E, H en (3,1) : le chemin planifié vers (5,1) est [E, E, E, E, E] ; deux
    /// pas sont exécutés et débités, le troisième est refusé (volume) sans rien modifier, et l'ordre s'arrête, sans
    /// nouveau calcul : P1 reste en (2,1), orientée E, avec 52 TU et 96 d'énergie.
    /// (b) Carte de 4 × 3, P1 en (1,1) orientée N, H en (1,0) : le pas NE planifié par le passage N est refusé, sans
    /// essai du passage E, pourtant libre : avec H déclarée, la planification le prend. L'état est inchangé.
    /// (c) Ordre des contrôles : P1 en (1,1) orientée N, H de 2 300 × 600 mm en (2,1), à 50 mm. Le pas E exige une
    /// rotation que H bloque ; sa translation serait aussi refusée, comme le montre le même pas depuis l'orientation E.
    /// Adapté au LOT-1T (M7-C07) : H mesurait 2 400 × 600 mm, au contact de P1 ; ce contact au repos la ferait connaître
    /// dès la création, alors que (c) exige une unité cachée ; à 50 mm, le balayage de rotation (rayon de 424 mm) et la
    /// translation la rencontrent toujours.
    /// Le motif est celui de la rotation, contrôlée la première ; l'orientation N est conservée.
    /// Adapté en I3 : en (b) et (c), les unités réelles restent identiques et la vue du Joueur ne gagne que H, de source
    /// Obstruction, la révélation par obstruction de M6-C12 étant un effet distinct de la modification physique et des
    /// ressources (mandat LOT-1S §5 ; arbitrage du propriétaire du 5 décembre 2026).
    /// </summary>
    [Fact]
    public void Behaviour8_M6C10_T1K66_T1K93_ARefusedStepChangesNothing_EarlierStepsKeepTheirEffects_NoFallback()
    {
        // (a)
        BattleState a = RulesDespiteHiddenUnits(
            OpenMap(6, 3),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E),
            Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 3, 1));
        WalkResult walk = BattleRules.OrderWalk(a, Id("P1"), At(5, 1));
        Assert.True(walk.Accepted);
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E, Direction.E], walk.Order!.Path!.Steps);
        IReadOnlyList<StepOutcome> steps = walk.Order.Execution!.Steps;
        Assert.Equal(3, steps.Count);
        Assert.True(steps[0].Accepted && steps[1].Accepted);
        Assert.Equal(StepRefusal.VolumeCollision, steps[2].Refusal);
        Assert.Same(steps[1].State, steps[2].State);
        Assert.Equal((At(2, 1), Direction.E, 52, 96), (walk.Order.FinalState.Position, walk.Order.FinalState.Orientation, walk.Order.FinalState.Tu, walk.Order.FinalState.Energy));
        AssertUnit(walk.State, "P1", At(2, 1), Direction.E, 52, 96);
        BattleUnit hidden = walk.State.Units.Single(unit => unit.Id == Id("H"));
        Assert.Equal((At(3, 1), Direction.N), (hidden.Position, hidden.Orientation));
        Assert.Same(a.Map, walk.State.Map);

        // (b)
        BattleUnitSetup p1 = Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1);
        BattleUnitSetup h = Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 1, 0);
        BattleState b = RulesDespiteHiddenUnits(OpenMap(4, 3), p1, h);
        WalkResult blocked = BattleRules.OrderWalk(b, Id("P1"), At(2, 0));
        Assert.True(blocked.Accepted);
        Assert.Equal([Direction.NE], blocked.Order!.Path!.Steps);
        StepOutcome refused = Assert.Single(blocked.Order.Execution!.Steps);
        Assert.Equal(StepRefusal.NoPracticablePassage, refused.Refusal);
        AssertUnchangedButRevealed(b, blocked.State);
        AssertUnit(blocked.State, "P1", At(1, 1), Direction.N, 60, 100);
        WalkResult declared = BattleRules.OrderWalk(Begun(Walking(OpenMap(4, 3), p1, h)).State, Id("P1"), At(2, 0));
        Assert.Equal(Direction.E, Assert.Single(declared.Order!.Execution!.Steps).Passage);

        // (c) Adapté au LOT-1T (M7-C07) : 2 300 mm au lieu de 2 400 mm, pour que H, à 50 mm de P1, reste cachée.
        var wide = new UnitBody(2300m, 600m, 1800m);
        foreach ((Direction facing, StepRefusal expected) in new[] { (Direction.N, StepRefusal.RotationBlocked), (Direction.E, StepRefusal.VolumeCollision) })
        {
            BattleState c = RulesDespiteHiddenUnits(
                OpenMap(5, 3),
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1, facing),
                Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 2, 1, body: wide));
            WalkResult east = BattleRules.OrderWalk(c, Id("P1"), At(2, 1));
            Assert.Equal([Direction.E], east.Order!.Path!.Steps);
            Assert.Equal(expected, Assert.Single(east.Order.Execution!.Steps).Refusal);
            AssertUnchangedButRevealed(c, east.State);
            AssertUnit(east.State, "P1", At(1, 1), facing, 60, 100);
        }

        // Unités réelles identiques ; vue du Joueur : celle d'avant, plus H de source Obstruction seule.
        static void AssertUnchangedButRevealed(BattleState before, BattleState after)
        {
            Assert.Equal(before.Units, after.Units);
            Assert.Equal(
                (before.Turn, before.ActiveSide, before.Status, Observe(before.Map), Observe(before.Relations)),
                (after.Turn, after.ActiveSide, after.Status, Observe(after.Map), Observe(after.Relations)));
            SideView previous = before.ViewOf(Side.Player);
            SideView seen = after.ViewOf(Side.Player);
            Assert.Equal((previous.Observer, Observe(previous.Map)), (seen.Observer, Observe(seen.Map)));
            Assert.Equal(Observe(previous.Units), Observe(seen.Units.Where(unit => unit.Id != Id("H"))));
            KnownUnit revealed = Assert.Single(seen.Units, unit => unit.Id == Id("H"));
            Assert.Equal([KnowledgeBasis.Obstruction], revealed.Bases);

            // Description publique de H comparée champ par champ à l'unité réelle, plutôt qu'à une vue où H serait
            // déclarée : cette référence ne passe pas par le code de projection de la vue qu'on contrôle.
            BattleUnit real = after.Units.Single(unit => unit.Id == Id("H"));
            Assert.Equal(
                (real.Id, real.Side, real.Condition, real.Posture, real.Position, real.Orientation, real.Body.WidthMm, real.Body.DepthMm, real.Body.HeightMm),
                (revealed.Id, revealed.Side, revealed.Condition, revealed.Posture, revealed.Position, revealed.Orientation, revealed.WidthMm, revealed.DepthMm, revealed.HeightMm));
            Assert.Null(revealed.Resources);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Garde d'incrément, non-fuite et vue du Joueur
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Nom historique conservé pour la traçabilité du diff : la garde d'incrément de la tranche I2 est supprimée en I3
    /// (LOT-1S, arbitrage du propriétaire du 5 décembre 2026). Un scénario doté d'un barème qui ne déclare pas connues du
    /// Joueur toutes ses unités non-Joueur, corps compris, ou qui ne les déclare qu'à un autre camp, est désormais créé,
    /// sans erreur. Sans barème, la même définition est admise (scénarios d'I1).
    /// </summary>
    [Fact]
    public void Guard_WithRules_EveryNonPlayerUnitMustBeDeclaredToThePlayer()
    {
        BattleUnitSetup[] units =
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 2),
            Unit("N1", Side.Neutral, UnitCondition.Dead, 3, 3, posture: Posture.Prone, body: Prone), // (3,3) : gabarit couché de 1 800 mm, en (4,4) le corps sortirait de la carte
        ];
        DeclaredKnowledge[] toOthers = [Declare(Side.Hostile, "N1"), Declare(Side.Neutral, "H1")];
        foreach (DeclaredKnowledge[] declarations in new DeclaredKnowledge[][] { [], toOthers, [Declare(Side.Player, "N1")] })
        {
            BattleCreation refused = BattleRules.Create(Scenario(OpenMap(5, 5), units, declarations) with { MovementRules = MovementRules.Initial });
            Assert.NotNull(refused.State);
            Assert.Empty(refused.Errors);
            Assert.True(BattleRules.Create(Scenario(OpenMap(5, 5), units, declarations)).Succeeded);
        }

        Assert.True(BattleRules.Create(Walking(OpenMap(5, 5), units)).Succeeded);
    }

    /// <summary>
    /// Garde d'incrément, sans barème (mandat §5.4) : les unités cachées sont admises, comme en I1, et toute demande de
    /// zone et tout ordre de marche sont refusés par le motif <c>NoMovementRules</c>, quels que soient l'unité visée
    /// (apte debout, agenouillée, inapte, d'un autre camp, cachée ou inexistante) et le statut (créée, en attente du
    /// Joueur, suspendue) : le motif ne dépend que de l'absence de barème. Le message est le même pour toutes les
    /// unités, à leur identifiant près ; en particulier, une unité cachée reçoit la même réponse qu'une unité inexistante
    /// (M6-C16).
    /// </summary>
    [Fact]
    public void Guard_WithoutRules_HiddenUnitsAreAdmitted_AndEveryWalkIsRefusedForTheAbsenceOfRulesAlone()
    {
        BattleScenario scenario = Scenario(
            OpenMap(5, 3),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0),
                Unit("P2", Side.Player, UnitCondition.ConsciousFit, 1, 0, posture: Posture.Kneeling, body: Kneeling),
                Unit("P3", Side.Player, UnitCondition.ConsciousUnfit, 2, 0),
                Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 3, 2),
                Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 4, 2),
            ],
            [Declare(Side.Player, "H1")]);
        BattleState created = Created(scenario);
        BattleState[] states = [created, BattleRules.Begin(created).State, Begun(MainBattle(Variant6Unfit)).State];
        Assert.Equal([BattleStatus.Created, BattleStatus.AwaitingPlayer, BattleStatus.Suspended], states.Select(state => state.Status));

        foreach (BattleState state in states)
        {
            var zoneMessages = new HashSet<string>();
            var walkMessages = new HashSet<string>();
            foreach (string id in new[] { "P1", "P2", "P3", "H1", "H2", "X9" })
            {
                ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
                Assert.Equal(BattleCommandRefusal.NoMovementRules, zone.Refusal);
                Assert.Empty(zone.Cells);
                AssertRefused(state, id, At(1, 1), BattleCommandRefusal.NoMovementRules);
                zoneMessages.Add(zone.Message.Replace(id, "?", StringComparison.Ordinal));
                walkMessages.Add(BattleRules.OrderWalk(state, Id(id), At(1, 1)).Message.Replace(id, "?", StringComparison.Ordinal));
            }

            Assert.Single(zoneMessages);
            Assert.Single(walkMessages);
        }
    }

    /// <summary>
    /// M6-C16 et M6-I09, par la voie interne (<see cref="RulesDespiteHiddenUnits"/>) : avec un barème, une unité cachée
    /// reçoit, pour la zone comme pour l'ordre, la même réponse qu'une unité inexistante, à l'identifiant près. La
    /// planification n'utilise que la vue du Joueur : la zone de P1, chemins et coûts compris, est celle de la même
    /// bataille sans l'unité cachée, et diffère de celle où cette unité est déclarée connue.
    /// </summary>
    [Fact]
    public void M6C16_M6I09_HiddenUnitIsAnsweredLikeANonexistentOne_AndPlanningUsesOnlyThePlayerView()
    {
        BattleUnitSetup p1 = Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E);
        BattleUnitSetup h = Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 2, 1);
        BattleState internalState = RulesDespiteHiddenUnits(OpenMap(5, 3), p1, h);

        ReachableZone hiddenZone = BattleRules.ComputeReachableZone(internalState, Id("H"));
        ReachableZone missingZone = BattleRules.ComputeReachableZone(internalState, Id("X"));
        Assert.Equal((BattleCommandRefusal.UnknownUnit, BattleCommandRefusal.UnknownUnit), (hiddenZone.Refusal, missingZone.Refusal));
        Assert.Equal(missingZone.Message.Replace("X", "?", StringComparison.Ordinal), hiddenZone.Message.Replace("H", "?", StringComparison.Ordinal));
        WalkResult hiddenWalk = BattleRules.OrderWalk(internalState, Id("H"), At(1, 1));
        WalkResult missingWalk = BattleRules.OrderWalk(internalState, Id("X"), At(1, 1));
        Assert.Equal((BattleCommandRefusal.UnknownUnit, BattleCommandRefusal.UnknownUnit), (hiddenWalk.Refusal, missingWalk.Refusal));
        Assert.Equal(missingWalk.Message.Replace("X", "?", StringComparison.Ordinal), hiddenWalk.Message.Replace("H", "?", StringComparison.Ordinal));
        Assert.Same(internalState, hiddenWalk.State);

        ReachableZone planned = BattleRules.ComputeReachableZone(internalState, Id("P1"));
        ReachableZone withoutH = BattleRules.ComputeReachableZone(Begun(Walking(OpenMap(5, 3), p1)).State, Id("P1"));
        ReachableZone withDeclaredH = BattleRules.ComputeReachableZone(Begun(Walking(OpenMap(5, 3), p1, h)).State, Id("P1"));
        Assert.Equal(withoutH.Cells, planned.Cells);
        Assert.All(withoutH.Cells, cell => Assert.Equal(withoutH.PathTo(cell), planned.PathTo(cell), PathComparer.Instance));
        Assert.Contains(At(2, 1), planned.Cells);
        Assert.DoesNotContain(At(2, 1), withDeclaredH.Cells);
    }

    private sealed class PathComparer : IEqualityComparer<PlannedPath?>
    {
        public static PathComparer Instance { get; } = new();

        public bool Equals(PlannedPath? x, PlannedPath? y) =>
            x is not null && y is not null && x.Steps.SequenceEqual(y.Steps) && x.Tu == y.Tu && x.Energy == y.Energy;

        public int GetHashCode(PlannedPath? path) => path?.Tu ?? 0;
    }

    // ------------------------------------------------------------------------------------------------
    // Barème, carte, déterminisme, immutabilité et surface
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// TJ-23 (QO-05, QO-13) : un ordre de marche n'est accepté que pour une unité du camp actif, pendant l'attente du
    /// Joueur : avant la première entrée de phase, « bataille non commencée » ; pour une unité Hostile ou Neutre connue,
    /// « unité d'un autre camp » ; pendant une suspension, le seul message de suspension (1Q-A10.3). Les mêmes refus
    /// valent pour la zone. Aucun refus ne modifie l'état.
    /// </summary>
    [Fact]
    public void TJ23_WalkOrdersAreOnlyForUnitsOfTheActiveSide_DuringThePlayerWait()
    {
        BattleScenario scenario = Walking(
            OpenMap(5, 3),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 4, 2),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, 2, 2));
        BattleState created = Created(scenario);
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.ComputeReachableZone(created, Id("P1")).Refusal);
        AssertRefused(created, "P1", At(1, 0), BattleCommandRefusal.NotStarted);

        BattleState begun = BattleRules.Begin(created).State;
        foreach (string other in new[] { "H1", "N1" })
        {
            Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.ComputeReachableZone(begun, Id(other)).Refusal);
            AssertRefused(begun, other, At(3, 2), BattleCommandRefusal.NotOwnUnit);
        }
    }

    /// <summary>
    /// Suspension et marche (M6-C06, 1Q-A10.3, INV-8) : deux batailles dotées d'un barème, identiques pour le Joueur sauf
    /// l'aptitude d'une unité Hostile déclarée, sont suspendues l'une pour le motif B-3, l'autre pour A-10.3. Zone et
    /// ordre y sont refusés avec le même refus et le même message, qui porte le seul texte « Bataille suspendue :
    /// aucune unité jouable. » ; le relevé public de la zone est identique.
    /// </summary>
    [Fact]
    public void Suspension_WalkAnswersDoNotRevealTheInternalReason()
    {
        BattleState Suspended(UnitCondition hostile) => Begun(Walking(
            OpenMap(4, 1),
            Unit("P1", Side.Player, UnitCondition.ConsciousUnfit, 0, 0),
            Unit("H1", Side.Hostile, hostile, 2, 0))).State;

        BattleState b3 = Suspended(UnitCondition.ConsciousFit);
        BattleState a103 = Suspended(UnitCondition.ConsciousUnfit);
        Assert.Equal(SuspensionReason.PlayerWithoutFitUnit, b3.Suspension);
        Assert.Equal(SuspensionReason.NoSideFit, a103.Suspension);
        Assert.Equal(Observe(BattleRules.ComputeReachableZone(b3, Id("P1"))), Observe(BattleRules.ComputeReachableZone(a103, Id("P1"))));
        WalkResult first = BattleRules.OrderWalk(b3, Id("P1"), At(1, 0));
        WalkResult second = BattleRules.OrderWalk(a103, Id("P1"), At(1, 0));
        Assert.Equal((BattleCommandRefusal.Suspended, BattleCommandRefusal.Suspended), (first.Refusal, second.Refusal));
        Assert.Equal(first.Message, second.Message);
        Assert.Contains(BattleRules.SuspendedMessage, first.Message, StringComparison.Ordinal);
        Assert.Contains(BattleRules.SuspendedMessage, BattleRules.ComputeReachableZone(b3, Id("P1")).Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// T1K-92 (B-4 ; MEC-0003 A4 d) : un barème permettant un pas à 0 TU ne peut pas être construit, donc ne peut pas
    /// être donné à une bataille ; avec le plus petit coût permis, un TU par pas, chaque pas reste débité et la zone
    /// reste bornée par les TU. T1K-94 (B-4 ; MEC-0003 A4 g) : aucune commande de la bataille ne modifie la carte, qui
    /// est la même avant et après une marche, et la carte n'offre publiquement aucun moyen de se modifier.
    /// </summary>
    [Fact]
    public void T1K92_NoFreeStep_T1K94_TheMapIsNeverModifiedByTheBattle()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MovementRules(0, 2, 1.5m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TerrainType("nul", 0m));

        var cheap = new TerrainType("presque nul", 0.01m);
        TacticalMapBuilder builder = new(6, 1, 1500m);
        for (int column = 0; column < 6; column++)
        {
            builder.SetTerrain(At(column, 0), cheap);
        }

        TacticalMap map = builder.Build();
        BattleScenario scenario = Scenario(map, [Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, Direction.E, resources: Resources(3, 0, 100, 0, 3, 100))]);
        BattleState state = Begun(scenario with { MovementRules = new MovementRules(1, 0, 0m) }).State;
        Assert.Equal(new HashSet<GridPosition> { At(1, 0), At(2, 0), At(3, 0) }, ZoneOf(state, "P1"));
        WalkResult walk = BattleRules.OrderWalk(state, Id("P1"), At(3, 0));
        Assert.All(walk.Order!.Execution!.Steps, step => Assert.Equal(new StepCost(1, 0), step.Cost));
        AssertUnit(walk.State, "P1", At(3, 0), Direction.E, 0, 100);
        Assert.Same(map, walk.State.Map);

        Assert.All(typeof(TacticalMap).GetProperties(), property => Assert.False(property.SetMethod?.IsPublic ?? false, property.Name));
        string[] queries = typeof(TacticalMap).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName).Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal).ToArray();
        // MEC-0007 ajoute la requête en lecture seule BlockHeightMm (hauteur des obstacles, paquet C) ; la carte n'offre
        // toujours aucun moyen public de se modifier.
        Assert.Equal(["BlockHeightMm", "Contains", "IsBlocked", "TerrainAt", "WallBetween"], queries);
    }

    /// <summary>
    /// M6-I07 (QO-13, CT-11), M6-I06 et immutabilité : un même déroulement (zones, ordres acceptés et refusés, fin de
    /// phase, nouvel ordre) donne deux fois le même relevé public et le même état réel ; deux permutations des unités
    /// et des déclarations du scénario ne changent rien, ordre des cases de la zone compris. Un ordre refusé rend l'état
    /// d'entrée lui-même ; un ordre accepté ne modifie pas l'état d'entrée.
    /// </summary>
    [Fact]
    public void M6I07_M6I06_SameInputsSameResults_PermutationsChangeNothing_AndInputStatesAreNeverModified()
    {
        BattleScenario scenario = Walking(
            OpenMap(6, 5),
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 2, Direction.E, resources: Resources(16, 12, 100, 20, 16, 100)),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 5, 4, Direction.W, resources: Resources(14, 14, 40, 20, 14, 30)),
            Unit("P3", Side.Player, UnitCondition.ConsciousFit, 0, 4, Direction.N, Posture.Kneeling, Kneeling),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 2, body: new UnitBody(2400m, 600m, 1800m)),
            Unit("H2", Side.Hostile, UnitCondition.Dead, 3, 3, Direction.NE, Posture.Prone, Prone),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousUnfit, 4, 1, Direction.NE));

        static string Run(BattleScenario scenario)
        {
            BattleState state = Begun(scenario).State;
            var trace = new List<string>();
            foreach ((string id, GridPosition destination, bool endPhase) in new[]
            {
                ("P1", At(3, 0), false), ("P2", At(2, 4), false), ("P3", At(1, 4), false), ("P1", At(2, 2), false),
                ("P2", At(5, 0), true), ("P1", At(0, 2), false), ("X9", At(1, 1), false),
            })
            {
                trace.Add(Observe(BattleRules.ComputeReachableZone(state, Id(id))));
                string before = Observe(state);
                WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
                Assert.Equal(before, Observe(state));
                if (!walk.Accepted)
                {
                    Assert.Same(state, walk.State);
                }

                trace.Add(Observe(walk));
                trace.Add(Observe(walk.State.Units));
                state = endPhase ? BattleRules.EndPlayerPhase(walk.State).State : walk.State;
            }

            return string.Join("\n", trace);
        }

        string reference = Run(scenario);
        Assert.Equal(reference, Run(scenario));
        Assert.Contains("DestinationOutsideZone", reference, StringComparison.Ordinal);
        Assert.Contains("NotStanding", reference, StringComparison.Ordinal);
        Assert.Contains("UnknownUnit", reference, StringComparison.Ordinal);

        BattleUnitSetup[] units = [.. scenario.Units];
        DeclaredKnowledge[] declarations = [.. scenario.DeclaredKnowledge];
        foreach (int shift in new[] { 1, 4 })
        {
            BattleUnitSetup[] permutedUnits = units.Skip(shift).Concat(units.Take(shift)).Reverse().ToArray();
            DeclaredKnowledge[] permutedDeclarations = declarations.Skip(shift % declarations.Length).Concat(declarations.Take(shift % declarations.Length)).ToArray();
            Assert.Equal(reference, Run(scenario with { Units = permutedUnits, DeclaredKnowledge = permutedDeclarations }));
        }
    }

    /// <summary>
    /// INV-3 et M6-I04 pour les ajouts d'I2 (le relevé réflexif d'I1, <c>BattleSurfaceTests</c>, couvre déjà tous les
    /// types publics) : le passage au noyau (<c>UnitOccupants</c>), la marche de la bataille (<c>BattleWalk</c>) et
    /// l'interface des occupants restent internes ; le constructeur de <see cref="MovementModel"/> qui reçoit des
    /// occupants, les surcharges à passage imposé et le barème de l'état ne sont pas publics : le contrat public de
    /// MEC-0003 est inchangé (M6-I03).
    /// </summary>
    [Fact]
    public void INV3_M6I03_WalkInternalsStayInternal_AndTheMec0003PublicContractIsUnchanged()
    {
        Assert.False(typeof(UnitOccupants).IsVisible);
        Assert.False(typeof(BattleWalk).IsVisible);
        Assert.False(typeof(IStepOccupants).IsVisible);
        Assert.False(typeof(BattleState).GetProperty("MovementRules", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.GetMethod!.IsPublic);

        ConstructorInfo[] constructors = typeof(MovementModel).GetConstructors();
        ConstructorInfo publicConstructor = Assert.Single(constructors);
        Assert.Equal([typeof(TacticalMap), typeof(MovementRules), typeof(UnitBody)], publicConstructor.GetParameters().Select(p => p.ParameterType));
        Assert.Equal(
            ["ComputeReachability(UnitState)", "CreateState(GridPosition,Direction,Int32,Int32)", "EvaluateStep(UnitState,Direction)", "ExecuteOrder(UnitState,GridPosition)", "ExecutePath(UnitState,IReadOnlyList`1)"],
            typeof(MovementModel).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(method => !method.IsSpecialName)
                .Select(method => $"{method.Name}({string.Join(",", method.GetParameters().Select(p => p.ParameterType.Name))})")
                .OrderBy(name => name, StringComparer.Ordinal));
    }
}
