using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Parité A-3 complète avec MEC-0003 (M6-C11 ; CT-12 ; mandat LOT-1R §10 ; LOT-1P livrable 4 §3) : une bataille où une
/// seule unité marche, sans interaction physique ni informationnelle, reproduit les zones, chemins, passages, sens de
/// rotation, coûts et motifs de refus de <see cref="MovementModel"/>, sur les données des essais T01 à T28, RL01 et
/// RL02 de MEC-0003 (registre et <c>tests/Bastion.Simulation.Tests/Movement/</c>), grandes emprises comprises (T12 :
/// 1 400 × 600 mm ; T13 et T19 : 1 600 × 1 600 mm ; T14 : 1 300 × 1 300 mm ; RL01 : 1 700 × 600 mm ; RL02 :
/// 1 200 × 1 200 mm). La référence est le modèle public de MEC-0003, inchangé (M6-I03) ; aucun attendu n'est tiré du
/// code de la bataille.
/// </summary>
/// <remarks>
/// T29 (choix du sens d'un demi-tour) est une procédure pure, <c>RotationRules.ChooseHalfTurn</c>, que la bataille
/// emprunte à MEC-0003 ; son cas « horaire bloqué, antihoraire libre » n'est pas constructible sur une carte (registre,
/// T29), et ne l'est pas davantage face à une unité : les deux sens balaient le même disque. T27 (horaire) et T28
/// (deux sens bloqués) sont repris ici. T18 (mêmes entrées, mêmes résultats) est couvert, pour la bataille, par
/// <c>BattleWalkTests.M6I07_…</c> ; T19 (configurations invalides) l'est par la tranche I1 (<c>BattleMapParityTests</c>)
/// pour la création, et ici pour la marche du gabarit de 1 600 × 1 600 mm sur sa carte.
/// </remarks>
public class BattleWalkParityTests
{
    private sealed record Dataset(Func<TacticalMapBuilder> Map, UnitBody Body, MovementRules Rules, GridPosition Start, Direction Orientation, int Tu, int Energy);

    private static TacticalMapBuilder Map(int columns, int rows) => new(columns, rows, 1500m);

    private static TacticalMapBuilder Corridor()
    {
        TacticalMapBuilder map = Map(3, 3);
        for (int row = 0; row < 3; row++)
        {
            map.AddWall(At(1, row), Direction.W, WallType.Standard).AddWall(At(1, row), Direction.E, WallType.Standard);
        }

        return map;
    }

    private static readonly TerrainType PlusQuarter = new("configuré +25 %", 1.25m);

    private static UnitBody Body(int width, int depth) => new(width, depth, 1800m);

    /// <summary>Données des essais de MEC-0003, reprises de ses tests (TestWorld : cases de 1 500 mm, mur de 100 mm).</summary>
    private static readonly Dictionary<string, Dataset> Datasets = new()
    {
        ["T01"] = new(() => Map(3, 3), Standing, MovementRules.Initial, At(1, 1), Direction.E, 60, 100),
        ["T03"] = new(() => Map(3, 3).SetTerrain(At(2, 1), TerrainType.Difficult).SetTerrain(At(2, 0), TerrainType.VeryDifficult).SetTerrain(At(1, 0), PlusQuarter).SetTerrain(At(0, 0), TerrainType.Difficult), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T03b"] = new(() => Map(3, 3).SetTerrain(At(2, 1), PlusQuarter).SetTerrain(At(2, 0), PlusQuarter), Standing, new MovementRules(4, 2, 2m), At(1, 1), Direction.N, 60, 100),
        ["T04"] = new(() => Map(3, 3).SetTerrain(At(1, 1), TerrainType.Difficult), Standing, MovementRules.Initial, At(1, 1), Direction.E, 60, 100),
        ["T05a"] = new(() => Map(5, 5), Standing, MovementRules.Initial, At(2, 2), Direction.N, 8, 100),
        ["T05b"] = new(() => Map(5, 5), Standing, MovementRules.Initial, At(2, 2), Direction.N, 8, 3),
        ["T07"] = new(() => Map(3, 2).SetTerrain(At(1, 0), PlusQuarter).SetTerrain(At(1, 1), PlusQuarter), Standing, MovementRules.Initial, At(0, 1), Direction.N, 60, 100),
        ["T08a"] = new(() => Map(2, 2), Standing, new MovementRules(4, 2, 3m), At(0, 1), Direction.N, 60, 5),
        ["T08b"] = new(() => Map(2, 2), Standing, new MovementRules(4, 2, 3m), At(0, 1), Direction.N, 60, 6),
        ["T09"] = new(() => Map(3, 2), Standing, MovementRules.Initial, At(0, 1), Direction.N, 60, 100),
        ["T10a"] = new(() => Map(3, 3).AddWall(At(1, 1), Direction.N, WallType.Standard).AddWall(At(1, 1), Direction.E, WallType.Standard), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T10b"] = new(() => Map(3, 3).AddWall(At(1, 1), Direction.N, WallType.Standard), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T11"] = new(() => Map(3, 3).Block(At(1, 0)).AddWall(At(2, 1), Direction.N, WallType.Standard), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T12"] = new(Corridor, Body(1400, 600), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T13a"] = new(() => Map(5, 6).Block(At(3, 1)), Body(1600, 1600), MovementRules.Initial, At(2, 4), Direction.N, 60, 100),
        ["T13b"] = new(() => Map(5, 6).Block(At(3, 1)), Body(1600, 1600), MovementRules.Initial, At(2, 3), Direction.N, 56, 98),
        ["T14"] = new(Corridor, Body(1300, 1300), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T15"] = new(() => Map(5, 5), Standing, MovementRules.Initial, At(0, 4), Direction.N, 60, 100),
        ["T19"] = new(() => Map(5, 5).Block(At(3, 2)), Body(1600, 1600), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T20-T22-T27"] = new(() => Map(3, 3), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T23"] = new(() => Map(3, 3).AddWall(At(1, 0), Direction.E, WallType.Standard), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T24"] = new(() => Map(3, 3).AddWall(At(1, 1), Direction.E, WallType.Standard), Standing, MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T25"] = new(() => Map(3, 3).AddWall(At(1, 1), Direction.N, WallType.Standard), Body(1400, 200), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T26"] = new(() => Map(3, 3).AddWall(At(1, 1), Direction.E, WallType.Standard), Body(200, 1400), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["T28"] = new(Corridor, Body(1400, 200), MovementRules.Initial, At(1, 1), Direction.N, 60, 100),
        ["RL01"] = new(() => Map(3, 3).AddWall(At(1, 0), Direction.E, WallType.Standard), Body(1700, 600), MovementRules.Initial, At(1, 1), Direction.E, 60, 100),
        ["RL02a"] = new(() => Map(4, 4).AddWall(At(0, 2), Direction.N, WallType.Standard), Body(1200, 1200), MovementRules.Initial, At(1, 2), Direction.N, 60, 100),
        ["RL02b"] = new(() => Map(4, 4).AddWall(At(1, 0), Direction.E, WallType.Standard), Body(1200, 1200), MovementRules.Initial, At(1, 2), Direction.N, 60, 100),
    };

    public static TheoryData<string> Names => new(Datasets.Keys);

    /// <summary>Ressources sans récupération, pour que la première entrée de phase laisse les soldes de l'essai.</summary>
    private static UnitResources Fixed(int tu, int energy) => new(Math.Max(tu, 1), 0, Math.Max(energy, 1), 0, tu, energy);

    private static BattleUnitSetup Walker(Dataset data, int tu, int energy) =>
        new(Id("P"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, data.Start, data.Orientation, data.Body, Fixed(tu, energy));

    private static BattleState Battle(TacticalMap map, Dataset data, IEnumerable<BattleUnitSetup> others, int tu, int energy)
    {
        BattleUnitSetup[] units = [Walker(data, tu, energy), .. others];
        BattleScenario scenario = Scenario(map, units, units.Where(u => u.Side != Side.Player).Select(u => Declare(Side.Player, u.Id.Value)));
        return Begun(scenario with { MovementRules = data.Rules }).State;
    }

    /// <summary>
    /// Zone et chemins (G4, Q4.16, Z1) ; puis, pour chaque destination donnée, l'ordre de la bataille comparé à l'ordre de
    /// MEC-0003 (<see cref="MovementModel.ExecuteOrder"/> : refus Z1 hors de la zone, sinon exécution du chemin choisi,
    /// obtenue ici par <see cref="MovementModel.ExecutePath(UnitState, IReadOnlyList{Direction})"/> sur ce chemin) :
    /// refus Z1 sans effet, ou même chemin, mêmes pas exécutés (direction, refus, coût, sens de rotation, passage, état
    /// après le pas), même état final, reporté sur l'unité de la bataille.
    /// </summary>
    private static void AssertSameWalking(MovementModel model, UnitState start, BattleState battle, IEnumerable<GridPosition> destinations, string what)
    {
        Reachability expected = model.ComputeReachability(start);
        ReachableZone zone = BattleRules.ComputeReachableZone(battle, Id("P"));
        Assert.True(zone.Accepted, $"{what} : {zone.Message}");
        Assert.True(expected.Zone.ToHashSet().SetEquals(zone.Cells), $"{what} : zones différentes.");
        foreach (GridPosition cell in expected.Zone)
        {
            Assert.True(expected.TryGetPath(cell, out PlannedPath? path));
            PlannedPath actual = zone.PathTo(cell)!;
            Assert.True(path.Steps.SequenceEqual(actual.Steps) && path.Tu == actual.Tu && path.Energy == actual.Energy, $"{what} : chemin vers {cell}.");
        }

        foreach (GridPosition destination in destinations)
        {
            WalkResult walk = BattleRules.OrderWalk(battle, Id("P"), destination);
            if (!expected.TryGetPath(destination, out PlannedPath? path))
            {
                Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
                Assert.Same(battle, walk.State);
                Assert.Null(walk.Order);
                continue;
            }

            PathOutcome reference = model.ExecutePath(start, path.Steps);
            Assert.True(walk.Accepted, $"{what} : ordre vers {destination} : {walk.Message}");
            Assert.Equal(path.Steps, walk.Order!.Path!.Steps);
            Assert.Equal(reference.Steps, walk.Order.Execution!.Steps);
            Assert.Equal(reference.FinalState, walk.Order.FinalState);
            KnownUnit unit = walk.State.ViewOf(Side.Player).Units.Single(u => u.Id == Id("P"));
            Assert.Equal(
                (reference.FinalState.Position, reference.FinalState.Orientation, reference.FinalState.Tu, reference.FinalState.Energy),
                (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy));
        }
    }

    /// <summary>
    /// Pas isolés, avec 6 TU (un seul pas payable : la zone est l'ensemble des pas admis) : chaque pas admis par
    /// <see cref="MovementModel.EvaluateStep"/> est dans la zone de la bataille et s'y exécute à l'identique (sens de
    /// rotation, passage, coût) ; chaque pas refusé n'y est pas.
    /// </summary>
    private static void AssertSameSingleSteps(TacticalMap map, Dataset data, IEnumerable<BattleUnitSetup> others, string what)
    {
        var model = new MovementModel(map, data.Rules, data.Body);
        UnitState start = model.CreateState(data.Start, data.Orientation, 6, 100);
        BattleState battle = Battle(map, data, others, 6, 100);
        HashSet<GridPosition> zone = BattleRules.ComputeReachableZone(battle, Id("P")).Cells.ToHashSet();
        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            StepOutcome reference = model.EvaluateStep(start, direction);
            GridPosition target = data.Start.Step(direction);
            Assert.True(reference.Accepted == zone.Contains(target), $"{what} : pas {direction} ({reference.Refusal}).");
            if (reference.Accepted)
            {
                Assert.Equal(reference, Assert.Single(BattleRules.OrderWalk(battle, Id("P"), target).Order!.Execution!.Steps));
            }
        }
    }

    /// <summary>
    /// Destinations des ordres, pour la durée (chaque ordre recalcule une zone) : les deux cases de la zone de MEC-0003
    /// aux chemins les plus longs, puis deux refus Z1, la case de départ et une case hors de la carte. Les chemins de
    /// toutes les autres cases de la zone sont comparés sans exécution.
    /// </summary>
    private static IEnumerable<GridPosition> Destinations(UnitState start, Reachability reference)
    {
        int Length(GridPosition cell) => reference.TryGetPath(cell, out PlannedPath? path) ? path.Steps.Count * 1000 + path.Tu : 0;
        return reference.Zone.OrderByDescending(Length).ThenBy(cell => cell.Row).ThenBy(cell => cell.Column).Take(2)
            .Concat([start.Position, At(-1, -1)]);
    }

    /// <summary>
    /// M6-C11, A-3, TJ-14 ; essais de MEC-0003 nommés. Une seule unité, debout, avec les ressources de l'essai : même zone
    /// et mêmes chemins, mêmes ordres (<see cref="Destinations"/>, refus Z1 de T06 compris), mêmes pas isolés.
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void M6C11_TJ14_ASingleWalkerReproducesMec0003(string name)
    {
        Dataset data = Datasets[name];
        TacticalMap map = data.Map().Build();
        var model = new MovementModel(map, data.Rules, data.Body);
        UnitState start = model.CreateState(data.Start, data.Orientation, data.Tu, data.Energy);
        AssertSameWalking(model, start, Battle(map, data, [], data.Tu, data.Energy), Destinations(start, model.ComputeReachability(start)), name);
        AssertSameSingleSteps(map, data, [], name);
    }

    /// <summary>
    /// TJ-13, T1K-38, T1K-52, T1K-72 ; comportement 4 du §10. Les mêmes essais, avec un corps sur chaque case où il peut
    /// reposer, y compris sous l'unité qui marche (M6-C01 l'admet) : mort ou inconscient, du Joueur, Hostile ou Neutre,
    /// de l'emprise et de l'orientation de l'unité qui marche. Les corps sont traversables en translation, en rotation
    /// et dans les passages diagonaux (S10, ARB-B, A-5) : zone, chemins et pas isolés sont ceux de MEC-0003 sans corps
    /// (l'exécution d'ordres à travers des corps est contrôlée par <c>BattleWalkTests.Behaviour4_…</c>).
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void TJ13_T1K38_T1K52_T1K72_BodiesEverywhere_ChangeNothing(string name)
    {
        Dataset data = Datasets[name];
        TacticalMap map = data.Map().Build();
        var model = new MovementModel(map, data.Rules, data.Body);
        UnitState start = model.CreateState(data.Start, data.Orientation, data.Tu, data.Energy);
        var bodies = new List<BattleUnitSetup>();
        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                try
                {
                    model.CreateState(At(column, row), data.Orientation, 0, 0);
                }
                catch (ArgumentException)
                {
                    continue;
                }

                int index = bodies.Count;
                bodies.Add(new BattleUnitSetup(
                    Id($"C{column}{row}"),
                    (Side)(index % 3),
                    index % 2 == 0 ? UnitCondition.Dead : UnitCondition.Unconscious,
                    Posture.Prone,
                    At(column, row),
                    data.Orientation,
                    data.Body,
                    Fixed(0, 0)));
            }
        }

        Assert.Contains(bodies, body => body.Position == data.Start);
        AssertSameWalking(model, start, Battle(map, data, bodies, data.Tu, data.Energy), [], name);
        AssertSameSingleSteps(map, data, bodies, name);
    }

    /// <summary>
    /// T1K-86 (complément de TJ-14) : une seconde unité, consciente, placée hors de portée de la marche, et une sélection
    /// de cette unité entre deux commandes n'altèrent rien. Données de T05 (8 TU, carte de 5 × 5) avec une unité du
    /// Joueur en (0,0) et une unité Hostile en (4,4) ; données de T13 avec 12 TU et une unité du Joueur en (0,0).
    /// </summary>
    [Theory]
    [InlineData("T05a")]
    [InlineData("T05b")]
    [InlineData("T13a")]
    public void T1K86_ASecondUnitWithoutInteraction_ChangesNothing(string name)
    {
        Dataset data = Datasets[name];
        int tu = name == "T13a" ? 12 : data.Tu;
        TacticalMap map = data.Map().Build();
        var model = new MovementModel(map, data.Rules, data.Body);
        UnitState start = model.CreateState(data.Start, data.Orientation, tu, data.Energy);
        BattleUnitSetup[] others = name == "T13a"
            ? [Unit("Q", Side.Player, UnitCondition.ConsciousFit, 0, 0)]
            : [Unit("Q", Side.Player, UnitCondition.ConsciousFit, 0, 0), Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 4, 4)];
        BattleState battle = Battle(map, data, others, tu, data.Energy);
        Assert.True(BattleRules.CheckSelection(battle, Id("Q")).Accepted);
        AssertSameWalking(model, start, battle, Destinations(start, model.ComputeReachability(start)), name);
    }

    /// <summary>
    /// Moteur d'exécution de la bataille, tel que <c>BattleWalk</c> le construit (inspecté) : le modèle de MEC-0003 avec
    /// les volumes des autres unités conscientes (aucune ici), et chaque pas diagonal par le passage planifié (A-6).
    /// </summary>
    private static MovementModel ExecutionEngine(TacticalMap map, Dataset data) =>
        new(map, data.Rules, data.Body, new UnitOccupants([], data.Body, map.CellWidthMm));

    /// <summary>
    /// Motifs de refus d'un pas (A9, ordre des contrôles de MEC-0003). En I2, la planification et l'exécution d'une
    /// bataille voient les mêmes unités : un pas refusé n'est jamais observable par l'API publique. Le moteur d'exécution
    /// de la bataille, construit comme la bataille le construit, est donc comparé pas à pas à MEC-0003 : pour chaque
    /// essai et chaque direction, avec les ressources de l'essai, puis avec 6 TU, puis avec 2 TU et 1 d'énergie, le
    /// résultat est identique, motif compris ; avec le passage imposé (celui que MEC-0003 retient), aussi.
    /// </summary>
    [Fact]
    public void M6C11_StepRefusalReasons_OfTheBattleExecutionEngine_AreThoseOfMec0003()
    {
        var reasons = new HashSet<StepRefusal>();
        foreach ((string name, Dataset data) in Datasets)
        {
            TacticalMap map = data.Map().Build();
            var model = new MovementModel(map, data.Rules, data.Body);
            MovementModel engine = ExecutionEngine(map, data);
            foreach ((int tu, int energy) in new[] { (data.Tu, data.Energy), (6, 100), (2, 1) })
            {
                UnitState start = model.CreateState(data.Start, data.Orientation, tu, energy);
                foreach (Direction direction in Enum.GetValues<Direction>())
                {
                    StepOutcome reference = model.EvaluateStep(start, direction);
                    reasons.Add(reference.Refusal);
                    Assert.True(reference == engine.EvaluateStep(start, direction), $"{name} {tu}/{energy} : pas {direction}.");
                    if (reference.Passage is Direction passage)
                    {
                        Assert.Equal(reference, engine.EvaluateStep(start, direction, passage));
                    }
                }
            }
        }

        // Tous les motifs physiques et de ressources de MEC-0003 sont rencontrés.
        Assert.Superset(
            new HashSet<StepRefusal>
            {
                StepRefusal.None, StepRefusal.OutsideMap, StepRefusal.ArrivalBlocked, StepRefusal.RotationBlocked, StepRefusal.WallOnEdge,
                StepRefusal.VolumeCollision, StepRefusal.NoPracticablePassage, StepRefusal.InsufficientTu, StepRefusal.InsufficientEnergy,
            },
            reasons);
    }

    /// <summary>
    /// Essais B-4 (g) en banc de test (MEC-0003 A4 g ; LOT-1P livrable 4 §3 : hausses de coût et blocage de la case
    /// d'arrivée ; T1K-94) : la carte ne change jamais dans une bataille, le chemin est donc planifié par la bataille,
    /// puis exécuté par son moteur sur une carte modifiée, avec les passages planifiés. Résultats de MEC-0003 : T16, coût
    /// accru mais payable, débité au coût réel ; T17, pas devenu impayable, refusé, le premier pas conservé ; RL03, case
    /// d'arrivée devenue infranchissable, refusée, sans nouveau calcul. Enfin, ordre des contrôles avec une unité : un
    /// pas à la fois impayable et bloqué par une unité consciente est refusé pour le volume, contrôlé avant les
    /// ressources (MEC-0003, « Exécution d'un ordre »).
    /// </summary>
    [Fact]
    public void B4g_T16_T17_RL03_T1K94_TestBenchExecutionOnAModifiedMap_MatchesMec0003()
    {
        foreach ((Func<TacticalMapBuilder> planned, Func<TacticalMapBuilder> changed, GridPosition from, int tu, GridPosition to) in new (Func<TacticalMapBuilder>, Func<TacticalMapBuilder>, GridPosition, int, GridPosition)[]
        {
            (() => Map(3, 2), () => Map(3, 2).SetTerrain(At(2, 1), TerrainType.Difficult), At(0, 1), 10, At(2, 1)),
            (() => Map(3, 2), () => Map(3, 2).SetTerrain(At(2, 1), TerrainType.VeryDifficult), At(0, 1), 10, At(2, 1)),
            (() => Map(3, 4), () => Map(3, 4).Block(At(0, 1)), At(0, 3), 60, At(1, 0)),
        })
        {
            var data = new Dataset(planned, Standing, MovementRules.Initial, from, Direction.N, tu, 100);
            TacticalMap plannedMap = planned().Build();
            TacticalMap changedMap = changed().Build();
            WalkResult plan = BattleRules.OrderWalk(Battle(plannedMap, data, [], tu, 100), Id("P"), to);
            Direction?[] passages = plan.Order!.Execution!.Steps.Select(step => step.Passage).ToArray();

            var reference = new MovementModel(changedMap, MovementRules.Initial, Standing);
            UnitState start = reference.CreateState(from, Direction.N, tu, 100);
            PathOutcome expected = reference.ExecutePath(start, plan.Order.Path!.Steps);
            PathOutcome actual = ExecutionEngine(changedMap, data).ExecutePath(start, plan.Order.Path.Steps, passages);
            Assert.Equal(expected.Steps, actual.Steps);
            Assert.Equal(expected.FinalState, actual.FinalState);
        }

        // Ordre des contrôles : P en (0,1) orientée E, 10 TU, chemin [E, E] ; la case (2,1) devient très difficile
        // (8 TU pour 6 restants) et une unité consciente se tient en (2,1) au moment de l'exécution.
        var walker = new Dataset(() => Map(3, 2), Standing, MovementRules.Initial, At(0, 1), Direction.E, 10, 100);
        TacticalMap open = Map(3, 2).Build();
        WalkResult east = BattleRules.OrderWalk(Battle(open, walker, [], 10, 100), Id("P"), At(2, 1));
        Assert.Equal([Direction.E, Direction.E], east.Order!.Path!.Steps);
        TacticalMap harder = Map(3, 2).SetTerrain(At(2, 1), TerrainType.VeryDifficult).Build();
        var occupied = new MovementModel(harder, MovementRules.Initial, Standing, new UnitOccupants([(At(2, 1), Direction.N, Standing)], Standing, 1500));
        UnitState origin = new MovementModel(harder, MovementRules.Initial, Standing).CreateState(At(0, 1), Direction.E, 10, 100);
        PathOutcome outcome = occupied.ExecutePath(origin, east.Order.Path.Steps, [null, null]);
        Assert.Equal([StepRefusal.None, StepRefusal.VolumeCollision], outcome.Steps.Select(step => step.Refusal));
        Assert.Equal((At(1, 1), 6, 98), (outcome.FinalState.Position, outcome.FinalState.Tu, outcome.FinalState.Energy));
    }
}
