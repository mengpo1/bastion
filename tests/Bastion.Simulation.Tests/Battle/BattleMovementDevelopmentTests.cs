using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du producteur (LOT-1R, tranche I2). Ils fixent des choix propres au producteur, que le mandat
/// ne tranche pas : textes des messages, ordre des refus d'un ordre de marche (l'absence de barème d'abord), ordre
/// canonique des cases de la zone, forme de l'erreur de la garde d'incrément, et équivalence du préfiltre de proximité
/// et des mémorisations de <c>UnitOccupants</c> avec un appel direct du noyau. Les critères d'acceptation du mandat
/// relèvent des tests d'acceptation.
/// </summary>
public class BattleMovementDevelopmentTests
{
    private static readonly UnitBody Big = new(2700m, 1200m, 2000m);

    private static readonly UnitBody LongDiagonal = new(2700m, 600m, 1800m);

    /// <summary>
    /// Carte du scénario de marche de la scène Godot (touche 8), reprise ici comme donnée de test : 8 × 6 cases de
    /// 1 500 mm, cases infranchissables (3,3) et (3,4), mur standard sur l'arête est de (2,5).
    /// </summary>
    private static BattleScenario WalkScenario(MovementRules? rules = null, params string[] undeclared)
    {
        TacticalMap map = new TacticalMapBuilder(8, 6, 1500m)
            .Block(At(3, 3))
            .Block(At(3, 4))
            .AddWall(At(2, 5), Direction.E, WallType.Standard)
            .Build();
        BattleUnitSetup[] units =
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 0, 3),
            Unit("P3", Side.Player, UnitCondition.ConsciousFit, 0, 5, Direction.E, Posture.Kneeling, Kneeling),
            Unit("P4", Side.Player, UnitCondition.ConsciousFit, 1, 5, resources: new UnitResources(24, 24, 100, 20, 24, 100)),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 6, 4, Direction.N, Posture.Standing, Big),
            Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 5, 2, Direction.NE, Posture.Standing, LongDiagonal),
            Unit("H3", Side.Hostile, UnitCondition.Dead, 1, 3, Direction.E, Posture.Prone, Prone, Profile(0, 0)),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, 1, 1, Direction.S),
        ];
        string[] declared = new[] { "H1", "H2", "H3", "N1" }.Except(undeclared).ToArray();
        return Scenario(map, units, declared.Select(id => Declare(Side.Player, id))) with { MovementRules = rules ?? MovementRules.Initial };
    }

    [Fact]
    public void Messages_OfZoneAndWalk()
    {
        BattleState state = Begun(WalkScenario()).State;

        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id("P4"));
        Assert.Equal("Zone atteignable de P4 : 18 cases.", zone.Message);
        Assert.Equal(
            "Zone atteignable de P3 indisponible : posture non debout.",
            BattleRules.ComputeReachableZone(state, Id("P3")).Message);

        WalkResult walk = BattleRules.OrderWalk(state, Id("P2"), At(2, 3));
        Assert.Equal("P2 : Destination (2,3) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie.", walk.Message);
        Assert.Equal(
            "Ordre de marche de P3 vers (1,4) refusé : posture non debout.",
            BattleRules.OrderWalk(state, Id("P3"), At(1, 4)).Message);
        Assert.Equal(
            "Ordre de marche de P2 vers (6,4) refusé : destination hors de la zone atteignable.",
            BattleRules.OrderWalk(state, Id("P2"), At(6, 4)).Message);
        Assert.Equal(
            "Commande refusée : marche indisponible, le scénario ne fournit aucun barème de marche.",
            BattleRules.RefusalMessage(BattleCommandRefusal.NoMovementRules));

        BattleState suspended = Begun(MainBattle(Variant6Unfit)).State;
        Assert.Equal(
            $"Ordre de marche de P1 vers (1,3) refusé : {BattleRules.RefusalReason(BattleCommandRefusal.NoMovementRules)}.",
            BattleRules.OrderWalk(suspended, Id("P1"), At(1, 3)).Message);
    }

    /// <summary>
    /// Ordre des refus, choix du producteur : sans barème, le motif technique est rendu avant tout autre contrôle, donc
    /// pour toute unité, connue, cachée ou inexistante, et à tout statut ; avec barème, les refus de la sélection
    /// précèdent la posture.
    /// </summary>
    [Fact]
    public void RefusalOrder_NoRulesFirst_ThenSelection_ThenPosture()
    {
        BattleState created = Created(MainBattle());
        BattleState begun = BattleRules.Begin(created).State;
        foreach (BattleState state in new[] { created, begun })
        {
            foreach (string id in new[] { "P1", "P3", "H1", "H2", "X9" })
            {
                Assert.Equal(BattleCommandRefusal.NoMovementRules, BattleRules.ComputeReachableZone(state, Id(id)).Refusal);
                WalkResult walk = BattleRules.OrderWalk(state, Id(id), At(1, 3));
                Assert.Equal(BattleCommandRefusal.NoMovementRules, walk.Refusal);
                Assert.Same(state, walk.State);
                Assert.Null(walk.Order);
            }
        }

        BattleState walkCreated = Created(WalkScenario());
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.OrderWalk(walkCreated, Id("P3"), At(1, 4)).Refusal);
        BattleState walkBegun = BattleRules.Begin(walkCreated).State;
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.OrderWalk(walkBegun, Id("H1"), At(1, 4)).Refusal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.OrderWalk(walkBegun, Id("X9"), At(1, 4)).Refusal);
        Assert.Equal(BattleCommandRefusal.NotStanding, BattleRules.OrderWalk(walkBegun, Id("P3"), At(9, 9)).Refusal);
    }

    /// <summary>La zone est rendue par ligne, puis par colonne ; une case de la zone a un chemin, une autre n'en a pas.</summary>
    [Fact]
    public void ZoneCells_AreInCanonicalOrder()
    {
        ReachableZone zone = BattleRules.ComputeReachableZone(Begun(WalkScenario()).State, Id("P4"));
        GridPosition[] expected = zone.Cells.OrderBy(cell => cell.Row).ThenBy(cell => cell.Column).ToArray();
        Assert.Equal(expected, zone.Cells);
        Assert.All(zone.Cells, cell => Assert.True(zone.Contains(cell) && zone.PathTo(cell) is not null));
        Assert.Null(zone.PathTo(At(1, 5)));
        Assert.False(zone.Contains(At(1, 5)));
    }

    /// <summary>
    /// Garde d'incrément : avec un barème, une erreur par unité non-Joueur non déclarée, au code
    /// <c>HiddenUnitsDeferredToI3</c>, rangée après les codes de la tranche I1, dont le message cite « unités cachées
    /// prises en charge à la tranche I3 » ; sans barème, la même définition est admise.
    /// </summary>
    [Fact]
    public void IncrementGuard_OneErrorPerUndeclaredNonPlayerUnit_CorpsesIncluded()
    {
        BattleCreation refused = BattleRules.Create(WalkScenario(MovementRules.Initial, "H3", "H2"));
        Assert.Null(refused.State);
        Assert.Equal(
            [(BattleSetupErrorCode.HiddenUnitsDeferredToI3, "H2"), (BattleSetupErrorCode.HiddenUnitsDeferredToI3, "H3")],
            Signature(refused.Errors));
        Assert.All(refused.Errors, error => Assert.Contains("unités cachées prises en charge à la tranche I3", error.Message, StringComparison.Ordinal));
        Assert.Equal(BattleSetupErrorCode.InvalidRelations + 1, BattleSetupErrorCode.HiddenUnitsDeferredToI3);

        Assert.True(BattleRules.Create(WalkScenario(MovementRules.Initial, "H3", "H2") with { MovementRules = null }).Succeeded);
        Assert.Equal(
            [(BattleSetupErrorCode.HiddenUnitsDeferredToI3, "H2")],
            Signature(BattleRules.Create(MainBattle() with { MovementRules = MovementRules.Initial }).Errors));
    }

    /// <summary>
    /// Choix technique du producteur : <c>UnitOccupants</c> ne soumet au noyau que les occupants que son préfiltre
    /// entier juge atteignables, mémorise ses réponses et découpe une rotation en huitièmes de tour. Sur la carte du
    /// scénario de marche, pour chaque case, deux orientations de départ et les huit pas, le plan d'un pas (refus,
    /// rotation, passage) est identique à celui qu'obtient une référence qui appelle le noyau directement, sans
    /// préfiltre, sans mémorisation et sur l'amplitude entière de la rotation.
    /// </summary>
    [Fact]
    public void UnitOccupants_PrefilterAndMemoization_MatchADirectKernelReference()
    {
        BattleScenario scenario = WalkScenario();
        TacticalMap map = scenario.Map;
        var others = scenario.Units
            .Where(unit => unit.Id != Id("P1") && unit.Condition is UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit)
            .Select(unit => (unit.Position, unit.Orientation, unit.Body))
            .ToList();
        var optimized = new MovementModel(map, MovementRules.Initial, Standing, new UnitOccupants(others, Standing, map.CellWidthMm));
        var reference = new MovementModel(map, MovementRules.Initial, Standing, new DirectKernel(others, Standing, map.CellWidthMm));

        int blocked = 0;
        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                foreach (Direction orientation in new[] { Direction.N, Direction.NE })
                {
                    foreach (Direction direction in Enum.GetValues<Direction>())
                    {
                        StepPlan expected = reference.PlanStep(At(column, row), orientation, direction);
                        Assert.Equal(expected, optimized.PlanStep(At(column, row), orientation, direction));
                        if (expected.Refusal is StepRefusal.RotationBlocked or StepRefusal.VolumeCollision or StepRefusal.NoPracticablePassage)
                        {
                            blocked++;
                        }
                    }
                }
            }
        }

        Assert.True(blocked > 0, "La comparaison doit porter aussi sur des pas bloqués.");
    }

    /// <summary>Référence : appel direct du noyau, sans préfiltre ni mémorisation, sur l'amplitude entière de la rotation.</summary>
    private sealed class DirectKernel(IEnumerable<(GridPosition Cell, Direction Orientation, UnitBody Body)> occupants, UnitBody body, int cellWidthMm)
        : IStepOccupants
    {
        private readonly List<ConvexPolygon> _shapes = occupants.Select(o => UnitFootprints.Polygon(o.Cell, o.Orientation, o.Body, cellWidthMm)).ToList();

        public bool RotationIsFree(GridPosition cell, Direction from, Direction to, RotationSense sense) =>
            _shapes.All(shape => !ContactGeometry.RotationOverlaps(UnitFootprints.Pose(cell, from, body, cellWidthMm), to, sense, shape));

        public bool TranslationIsFree(GridPosition from, GridPosition to, Direction heading) =>
            _shapes.All(shape => !ContactGeometry.Translate(
                UnitFootprints.Polygon(from, heading, body, cellWidthMm),
                UnitFootprints.Center(to, cellWidthMm) - UnitFootprints.Center(from, cellWidthMm),
                shape).Overlaps);
    }
}
