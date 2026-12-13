using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation de la marche basse (LOT-1U v1.2, tranche U1 ; MEC-0009, sections 3, 4, 6 et 9, critères U1),
/// écrits depuis la fiche et le mandat par un agent distinct du développeur, contre l'API publique de
/// <see cref="BattleRules"/> : aucun attendu n'est tiré du code de <c>BattleWalk</c> ni de <c>WalkPreview</c>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Référence indépendante.</b> Les zones, chemins, coûts et exécutions d'une unité agenouillée sont comparés au noyau de
/// MEC-0003 (<see cref="MovementModel"/>, public), construit avec le barème du profil (<see cref="UnitProfile.KneelingWalk"/>)
/// et l'emprise agenouillée (600 × 600 × 1 200 mm sauf mention) : c'est l'oracle de marche. La perception est comparée à
/// <see cref="ObservationOracle"/>, déjà éprouvé (LOT-1T). Les valeurs du barème expérimental (marche debout 4 TU et 2 d'énergie
/// en orthogonal, 6 et 3 en diagonale ; marche basse 6 et 3, 9 et 5) sont aussi écrites à la main.
/// </para>
/// <para>
/// <b>Hors périmètre, non testé comme attendu</b> : reptation (U2), diagonales en ligne droite, combat. Cases de 1 500 mm ;
/// repère des cases : colonne vers l'est, ligne vers le sud. Sauf mention, les profils de marche basse n'ont pas de vue
/// (portée 0) : la perception ne perturbe pas la marche testée ; les tests de perception donnent une portée.
/// </para>
/// </remarks>
public class LowWalkAcceptanceTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SE = Direction.SE;
    private const Direction S = Direction.S;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;
    private const Direction NW = Direction.NW;

    private const string K = "K";

    /// <summary>Barème expérimental de la marche basse (MEC-0009, section 4) : 6 TU et 3 d'énergie, diagonale ×1,5.</summary>
    private static readonly MovementRules LowRules = new(6, 3, 1.5m);

    private static readonly UnitBody StandingBody = new(600m, 600m, 1800m);
    private static readonly UnitBody KneelingBody = new(600m, 600m, 1200m);
    private static readonly TerrainType PlusQuarter = new("configuré +25 %", 1.25m);

    // ================================================================================================
    // Outils
    // ================================================================================================

    private static TacticalMapBuilder Map(int columns, int rows) => new(columns, rows, 1500m);

    /// <summary>Profil de test avec barème de marche basse (par défaut celui de la fiche) et, sauf mention, sans vue.</summary>
    private static UnitProfile Low(MovementRules? rules = null, int range = 0, int field = 90, UnitBody? kneeling = null, int rotation = 5) =>
        Custom(fieldDegrees: field, rangeMm: range, rotationTuPerEighth: rotation, kneeling: kneeling) with { KneelingWalk = rules ?? LowRules };

    /// <summary>Même profil, sans barème de marche basse (les profils existants).</summary>
    private static UnitProfile NoLow(int range = 0, int rotation = 5) => Custom(rangeMm: range, rotationTuPerEighth: rotation);

    /// <summary>Ressources sans récupération : la fin de phase ne les change pas.</summary>
    private static UnitResources Fixed(int tu, int energy) => new(Math.Max(tu, 1), 0, Math.Max(energy, 1), 0, tu, energy);

    /// <summary>Unité du Joueur « K » (profil à barème de marche basse, agenouillée) sauf mention.</summary>
    private static BattleUnitSetup Walker(
        int column,
        int row,
        Direction orientation,
        UnitProfile? profile = null,
        Posture posture = Posture.Kneeling,
        int tu = 60,
        int energy = 100,
        UnitCondition condition = UnitCondition.ConsciousFit,
        string id = K) =>
        Member(id, Side.Player, column, row, orientation, profile ?? Low(), posture, condition, Fixed(tu, energy));

    /// <summary>Unité sans profil (elle ne voit rien) d'un autre camp ; cachée au Joueur sauf déclaration.</summary>
    private static BattleUnitSetup Other(string id, Side side, int column, int row, Direction orientation, UnitBody? body = null, Posture posture = Posture.Standing, UnitCondition condition = UnitCondition.ConsciousFit) =>
        Member(id, side, column, row, orientation, null, posture, condition, Fixed(60, 100), body ?? (posture == Posture.Standing ? StandingBody : KneelingBody));

    private static BattleState Battle(TacticalMap map, IEnumerable<BattleUnitSetup> units, MovementRules? standing = null, params DeclaredKnowledge[] declared) =>
        Start(NewScenario(map, units, declared) with { MovementRules = standing ?? MovementRules.Initial });

    private static (int Tu, int Energy) Resource(BattleState state, string id = K)
    {
        UnitResources resources = Own(state, id).Resources!;
        return (resources.Tu, resources.Energy);
    }

    /// <summary>
    /// Observation textuelle, par réflexion, des unités des trois vues (soldes, profils, sources de connaissance comprises) :
    /// sert à contrôler qu'une opération ne modifie rien. La carte n'est pas parcourue (elle ne change jamais ici).
    /// </summary>
    private static string Views(BattleState state) =>
        string.Join("|", Enum.GetValues<Side>().Select(side => BattleTestData.Observe(state.ViewOf(side).Units)));

    /// <summary>
    /// Toutes les cases de la carte, plus deux cases hors de la carte (refus Z1) sauf <paramref name="inside"/> ; le coût d'un
    /// ordre étant dominé par la création des vues, les essais exhaustifs ne multiplient pas les marges.
    /// </summary>
    private static string PlayerView(BattleState state) => BattleTestData.Observe(state.ViewOf(Side.Player).Units);

    private static IEnumerable<GridPosition> AllCells(int columns, int rows, bool inside = false) =>
        Enumerable.Range(0, rows).SelectMany(row => Enumerable.Range(0, columns).Select(column => At(column, row)))
            .Concat(inside ? [] : [At(-1, -1), At(columns, rows)]);

    private static MovementModel Model(TacticalMap map, MovementRules rules, UnitBody body, IEnumerable<(GridPosition, Direction, UnitBody)>? occupants = null) =>
        new(map, rules, body, occupants is null ? null : new UnitOccupants(occupants, body, map.CellWidthMm));

    /// <summary>Zone et chemins de la bataille, égaux à ceux de MEC-0003 pour l'état de départ donné.</summary>
    private static void AssertZoneAndPaths(MovementModel model, UnitState start, BattleState battle, string what, string id = K)
    {
        Reachability expected = model.ComputeReachability(start);
        ReachableZone zone = BattleRules.ComputeReachableZone(battle, Id(id));
        Assert.True(zone.Accepted, $"{what} : {zone.Refusal}");
        Assert.True(expected.Zone.ToHashSet().SetEquals(zone.Cells), $"{what} : zones différentes (attendu {expected.Zone.Count} cases, obtenu {zone.Cells.Count}).");
        foreach (GridPosition cell in expected.Zone)
        {
            Assert.True(expected.TryGetPath(cell, out PlannedPath? path));
            PlannedPath actual = zone.PathTo(cell)!;
            Assert.True(path.Steps.SequenceEqual(actual.Steps) && path.Tu == actual.Tu && path.Energy == actual.Energy, $"{what} : chemin vers {cell}.");
        }
    }

    /// <summary>
    /// Pour chaque case de la zone de MEC-0003 : l'ordre de la bataille exécute le chemin de MEC-0003 pas à pas (mêmes pas,
    /// mêmes coûts, sens de rotation, passages), l'unité reste agenouillée avec son emprise agenouillée, et son état final
    /// (case, orientation, TU, énergie) est celui du noyau. Hors zone : refus Z1 sans effet.
    /// </summary>
    private static void AssertSameExecution(MovementModel model, UnitState start, BattleState battle, UnitBody body, IEnumerable<GridPosition> destinations, string what, string id = K)
    {
        Reachability expected = model.ComputeReachability(start);
        foreach (GridPosition destination in destinations)
        {
            WalkResult walk = Walk(battle, id, destination);
            if (!expected.TryGetPath(destination, out PlannedPath? path))
            {
                Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
                Assert.Same(battle, walk.State);
                continue;
            }

            PathOutcome reference = model.ExecutePath(start, path.Steps);
            Assert.True(walk.Accepted, $"{what} : ordre vers {destination} : {walk.Message}");
            Assert.Equal(path.Steps, walk.Order!.Path!.Steps);
            Assert.Equal(reference.Steps, walk.Order.Execution!.Steps);
            Assert.Equal(reference.FinalState, walk.Order.FinalState);
            KnownUnit unit = Own(walk.State, id);
            Assert.Equal(
                (reference.FinalState.Position, reference.FinalState.Orientation, reference.FinalState.Tu, reference.FinalState.Energy),
                (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy));
            Assert.Equal((Posture.Kneeling, (int)body.WidthMm, (int)body.DepthMm, (int)body.HeightMm), (unit.Posture, unit.WidthMm, unit.DepthMm, unit.HeightMm));
        }
    }

    // ================================================================================================
    // 1. Zones, chemins, coûts et exécution : identité avec le noyau de MEC-0003 sous le barème du profil
    // ================================================================================================

    private sealed record Dataset(Func<TacticalMapBuilder> Map, UnitBody Body, GridPosition Start, Direction Orientation);

    private static TacticalMapBuilder Corridor()
    {
        TacticalMapBuilder map = Map(3, 3);
        for (int row = 0; row < 3; row++)
        {
            map.AddWall(At(1, row), Direction.W, WallType.Standard).AddWall(At(1, row), Direction.E, WallType.Standard);
        }

        return map;
    }

    private static readonly Dictionary<string, Dataset> Datasets = new()
    {
        ["open"] = new(() => Map(5, 5), KneelingBody, At(2, 2), N),
        ["terrain"] = new(
            () => Map(5, 5).SetTerrain(At(3, 2), TerrainType.Difficult).SetTerrain(At(2, 1), TerrainType.VeryDifficult).SetTerrain(At(1, 2), PlusQuarter)
                .SetTerrain(At(3, 3), TerrainType.Difficult).SetTerrain(At(1, 1), TerrainType.VeryDifficult).SetTerrain(At(2, 3), PlusQuarter),
            KneelingBody, At(2, 2), E),
        ["walls-blocks"] = new(
            () => Map(5, 5).Block(At(2, 1)).Block(At(4, 3)).AddWall(At(2, 2), Direction.E, WallType.Standard).AddWall(At(1, 2), Direction.N, WallType.Standard)
                .AddWall(At(3, 3), Direction.S, WallType.Standard),
            KneelingBody, At(2, 2), S),
        ["pinched-diagonals"] = new(() => Map(5, 5).Block(At(3, 2)).Block(At(2, 1)).Block(At(1, 3)).AddWall(At(2, 3), Direction.E, WallType.Standard), KneelingBody, At(2, 2), N),
        ["corridor-1300"] = new(Corridor, new UnitBody(1300m, 1300m, 1200m), At(1, 1), N),
        ["corridor-1400x600"] = new(Corridor, new UnitBody(1400m, 600m, 1200m), At(1, 1), E),
        ["corner-start"] = new(() => Map(4, 4).SetTerrain(At(1, 1), TerrainType.Difficult), KneelingBody, At(0, 3), NE),
    };

    public static TheoryData<string> Names => new(Datasets.Keys);

    /// <summary>Soldes de ressources de départ : suffisants, justes et insuffisants pour un ou deux pas.</summary>
    private static readonly (int Tu, int Energy)[] Balances =
        [(60, 100), (6, 3), (5, 100), (100, 2), (9, 5), (9, 4), (8, 100), (11, 6), (12, 6), (12, 5), (13, 7), (24, 13), (30, 12)];

    /// <summary>Soldes pour lesquels les ordres sont aussi exécutés (la zone et les chemins le sont pour tous).</summary>
    private static readonly (int Tu, int Energy)[] ExecutedBalances = [(60, 100), (12, 6), (9, 5), (30, 12)];

    /// <summary>
    /// MEC-0009 M9-C01 à M9-C05, §9 (critères de zone, de coût et d'emprise) : pour chaque jeu de données (terrains
    /// difficiles, murs, blocs, diagonales pincées, couloirs avec grandes emprises agenouillées) et chaque solde de
    /// ressources, la zone et les chemins d'une unité agenouillée sont ceux de MEC-0003 sous le barème du profil avec
    /// l'emprise agenouillée ; les ordres exécutent le même chemin, pas à pas, à genou, sans changement de posture.
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void KneelingZonePathsAndExecution_AreThoseOfMec0003UnderTheProfileScale(string name)
    {
        Dataset data = Datasets[name];
        TacticalMap map = data.Map().Build();
        var model = Model(map, LowRules, data.Body);
        UnitProfile profile = Low(kneeling: data.Body);
        foreach ((int tu, int energy) in Balances)
        {
            UnitState start = model.CreateState(data.Start, data.Orientation, tu, energy);
            BattleState battle = Battle(map, [Walker(data.Start.Column, data.Start.Row, data.Orientation, profile, tu: tu, energy: energy)]);
            string what = $"{name} {tu}/{energy}";
            AssertZoneAndPaths(model, start, battle, what);
            if (ExecutedBalances.Contains((tu, energy)))
            {
                AssertSameExecution(model, start, battle, data.Body, AllCells(map.Columns, map.Rows), what);
            }
        }
    }

    /// <summary>
    /// §9 « identité des zones debout/agenouillée sous barème équivalent (même géométrie) » : une unité agenouillée au barème
    /// de profil (6, 3, 1,5) a la même zone et les mêmes chemins qu'une unité debout dont le barème de scénario est (6, 3, 1,5),
    /// quand les deux emprises sont égales (600 × 600).
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void KneelingZone_EqualsTheStandingZoneUnderAnEquivalentScale_ForEqualFootprints(string name)
    {
        Dataset data = Datasets[name];
        if (data.Body.WidthMm != 600m || data.Body.DepthMm != 600m)
        {
            return;
        }

        TacticalMap map = data.Map().Build();
        foreach ((int tu, int energy) in Balances)
        {
            BattleState kneeling = Battle(map, [Walker(data.Start.Column, data.Start.Row, data.Orientation, tu: tu, energy: energy)]);
            BattleState standing = Battle(map, [Walker(data.Start.Column, data.Start.Row, data.Orientation, posture: Posture.Standing, tu: tu, energy: energy)], LowRules);
            ReachableZone low = BattleRules.ComputeReachableZone(kneeling, Id(K));
            ReachableZone up = BattleRules.ComputeReachableZone(standing, Id(K));
            Assert.True(low.Accepted && up.Accepted);
            Assert.Equal(up.Cells, low.Cells);
            foreach (GridPosition cell in up.Cells)
            {
                PlannedPath expected = up.PathTo(cell)!;
                PlannedPath actual = low.PathTo(cell)!;
                Assert.True(expected.Steps.SequenceEqual(actual.Steps) && expected.Tu == actual.Tu && expected.Energy == actual.Energy, $"{name} {tu}/{energy} : chemin vers {cell}.");
            }
        }
    }

    /// <summary>
    /// L'emprise agenouillée du profil est celle qui compte (et non l'emprise debout) : sur le couloir de T14, un corps
    /// agenouillé de 1 300 × 1 300 mm n'a pas la zone d'un corps debout de 600 × 600 mm ; la prémisse est contrôlée.
    /// </summary>
    [Fact]
    public void KneelingFootprint_NotTheStandingOne_DecidesTheZone()
    {
        TacticalMap map = Corridor().Build();
        UnitBody wide = new(1300m, 1300m, 1200m);
        HashSet<GridPosition> wideZone = Model(map, LowRules, wide).ComputeReachability(Model(map, LowRules, wide).CreateState(At(1, 1), N, 60, 100)).Zone.ToHashSet();
        HashSet<GridPosition> thinZone = Model(map, LowRules, StandingBody).ComputeReachability(Model(map, LowRules, StandingBody).CreateState(At(1, 1), N, 60, 100)).Zone.ToHashSet();
        Assert.False(wideZone.SetEquals(thinZone), "Prémisse : les deux emprises doivent donner des zones différentes.");

        BattleState battle = Battle(map, [Walker(1, 1, N, Low(kneeling: wide))]);
        Assert.True(wideZone.SetEquals(BattleRules.ComputeReachableZone(battle, Id(K)).Cells));
        KnownUnit unit = Own(battle, K);
        Assert.Equal((Posture.Kneeling, 1300, 1300, 1200), (unit.Posture, unit.WidthMm, unit.DepthMm, unit.HeightMm));
    }

    /// <summary>
    /// Unités connues sur le chemin : une unité déclarée connue (corps debout, ici une colonne longue) bloque une unité
    /// agenouillée selon l'emprise agenouillée et son volume réel ; la zone est celle de MEC-0003 avec cet occupant.
    /// </summary>
    [Fact]
    public void KnownUnits_BlockTheKneelingWalkerByTheirRealVolumes()
    {
        UnitBody wideKneeling = new(1300m, 1300m, 1200m);
        UnitBody pillar = new(600m, 2000m, 1800m);
        TacticalMap map = Map(7, 5).Build();
        BattleUnitSetup walker = Walker(0, 2, E, Low(kneeling: wideKneeling));
        BattleUnitSetup foe = Other("Pilier", Side.Hostile, 3, 1, N, pillar);
        BattleState battle = Battle(map, [walker, foe], null, Declare(Side.Player, "Pilier"));
        var model = Model(map, LowRules, wideKneeling, [(At(3, 1), N, pillar)]);
        UnitState start = model.CreateState(At(0, 2), E, 60, 100);
        AssertZoneAndPaths(model, start, battle, "pilier connu");
        AssertSameExecution(model, start, battle, wideKneeling, AllCells(7, 5), "pilier connu");

        // Prémisse : la même scène sans l'occupant donne une autre zone (l'occupant bloque bien).
        Assert.False(Model(map, LowRules, wideKneeling).ComputeReachability(start).Zone.ToHashSet().SetEquals(model.ComputeReachability(start).Zone));
    }

    private static DeclaredKnowledge Declare(Side observer, string unit) => new(observer, Id(unit));

    // ================================================================================================
    // 2. Barème expérimental écrit à la main : coûts, diagonales, terrains, limites de ressources
    // ================================================================================================

    /// <summary>
    /// §4 : marche basse 6 TU et 3 d'énergie en orthogonal, 9 TU et 5 d'énergie en diagonale (4,5 arrondi) ; plusieurs pas
    /// s'additionnent. La zone donne le coût du chemin, l'ordre le débite exactement.
    /// </summary>
    [Theory]
    [InlineData(2, 1, 6, 3)]
    [InlineData(3, 2, 6, 3)]
    [InlineData(2, 3, 6, 3)]
    [InlineData(1, 2, 6, 3)]
    [InlineData(3, 1, 9, 5)]
    [InlineData(1, 1, 9, 5)]
    [InlineData(3, 3, 9, 5)]
    [InlineData(1, 3, 9, 5)]
    [InlineData(2, 0, 12, 6)]
    [InlineData(4, 2, 12, 6)]
    [InlineData(4, 3, 15, 8)]
    [InlineData(4, 4, 18, 10)]
    [InlineData(0, 0, 18, 10)]
    public void LowWalkCosts_FollowTheExperimentalScale_OnNormalTerrain(int column, int row, int tu, int energy)
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(2, 2, N)]);
        GridPosition destination = At(column, row);
        PlannedPath path = BattleRules.ComputeReachableZone(state, Id(K)).PathTo(destination)!;
        Assert.Equal((tu, energy), (path.Tu, path.Energy));
        WalkResult walk = Walk(state, K, destination);
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, walk.Message);
        Assert.Equal((60 - tu, 100 - energy), Resource(walk.State));
        Assert.Equal(destination, Own(walk.State, K).Position);
    }

    /// <summary>
    /// Le barème debout reste 4 TU et 2 d'énergie en orthogonal, 6 et 3 en diagonale (mêmes unités, debout, même carte) :
    /// la marche basse coûte plus que la marche debout du barème expérimental.
    /// </summary>
    [Theory]
    [InlineData(3, 2, 4, 2)]
    [InlineData(3, 1, 6, 3)]
    [InlineData(4, 2, 8, 4)]
    public void StandingWalkCosts_StayOnTheExperimentalScale_EvenWithAKneelingScaleInTheProfile(int column, int row, int tu, int energy)
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(2, 2, N, posture: Posture.Standing)]);
        WalkResult walk = Walk(state, K, At(column, row));
        Assert.True(walk.Accepted);
        Assert.Equal((60 - tu, 100 - energy), Resource(walk.State));
        Assert.Equal(Posture.Standing, Own(walk.State, K).Posture);
    }

    /// <summary>
    /// Terrains (facteurs inchangés, M9-C03) : arrivée en terrain très difficile (×2) : 12 TU et 6 d'énergie en
    /// orthogonal ; les autres combinaisons (difficile ×1,5, +25 %, diagonales, arrondis) sont comparées au noyau de MEC-0003
    /// (voir aussi le jeu « terrain » des essais d'identité).
    /// </summary>
    [Fact]
    public void Terrain_VeryDifficultArrival_DoublesTheLowWalkCost_AndOtherFactorsFollowMec0003()
    {
        TacticalMap map = Map(5, 5).SetTerrain(At(3, 2), TerrainType.VeryDifficult).SetTerrain(At(1, 2), TerrainType.Difficult).SetTerrain(At(2, 1), PlusQuarter).Build();
        BattleState state = Battle(map, [Walker(2, 2, N)]);
        WalkResult veryDifficult = Walk(state, K, At(3, 2));
        Assert.Equal([E], veryDifficult.Order!.Path!.Steps);
        Assert.Equal((48, 94), Resource(veryDifficult.State));

        // Les trois facteurs et leur arrondi : coût de chaque pas orthogonal et diagonal comparé au noyau.
        var model = Model(map, LowRules, KneelingBody);
        UnitState start = model.CreateState(At(2, 2), N, 60, 100);
        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            StepOutcome reference = model.EvaluateStep(start, direction);
            WalkResult walk = Walk(state, K, At(2, 2).Step(direction));
            Assert.True(walk.Accepted, direction.ToString());
            if (walk.Order!.Path!.Steps.SequenceEqual([direction]))
            {
                Assert.Equal((60 - reference.Cost!.Value.Tu, 100 - reference.Cost.Value.Energy), Resource(walk.State));
            }
        }
    }

    /// <summary>
    /// Limites de ressources (TU et énergie justes ou insuffisantes) : zone attendue à la main pour chaque solde, depuis
    /// (2,2) sur terrain normal ; pas de pas partiel, une destination hors zone est refusée sans effet.
    /// </summary>
    [Theory]
    [InlineData(5, 100, "")]
    [InlineData(100, 2, "")]
    [InlineData(6, 3, "orth")]
    [InlineData(8, 100, "orth")]
    [InlineData(100, 4, "orth")]
    [InlineData(9, 4, "orth")]
    [InlineData(9, 5, "ring")]
    [InlineData(11, 6, "ring")]
    [InlineData(12, 5, "ring")]
    [InlineData(12, 6, "ring+2")]
    public void ZoneLimits_AtExactAndInsufficientResources(int tu, int energy, string expected)
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(2, 2, N, tu: tu, energy: energy)]);
        GridPosition[] orthogonal = [At(2, 1), At(3, 2), At(2, 3), At(1, 2)];
        GridPosition[] diagonal = [At(3, 1), At(3, 3), At(1, 3), At(1, 1)];
        GridPosition[] straightTwo = [At(2, 0), At(4, 2), At(2, 4), At(0, 2)];
        IEnumerable<GridPosition> wanted = expected switch
        {
            "" => [],
            "orth" => orthogonal,
            "ring" => orthogonal.Concat(diagonal),
            _ => orthogonal.Concat(diagonal).Concat(straightTwo),
        };
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
        Assert.True(zone.Accepted);
        Assert.True(wanted.ToHashSet().SetEquals(zone.Cells), $"{tu}/{energy} : obtenu {string.Join(" ", zone.Cells)}.");
        foreach (GridPosition cell in AllCells(5, 5))
        {
            WalkResult walk = Walk(state, K, cell);
            Assert.Equal(wanted.Contains(cell), walk.Accepted);
            if (!walk.Accepted)
            {
                Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
                Assert.Same(state, walk.State);
            }
        }
    }

    /// <summary>Soldes exacts : l'ordre le plus coûteux payable laisse 0 TU et 0 d'énergie ; sans un point, il est refusé.</summary>
    [Fact]
    public void ExactResources_AreSpentToZero_AndOneMissingPointRefusesTheWholeOrder()
    {
        BattleState exact = Battle(Map(5, 5).Build(), [Walker(2, 2, N, tu: 12, energy: 6)]);
        WalkResult walk = Walk(exact, K, At(2, 0));
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed);
        Assert.Equal((0, 0), Resource(walk.State));

        foreach ((int tu, int energy) in new[] { (11, 6), (12, 5) })
        {
            BattleState short1 = Battle(Map(5, 5).Build(), [Walker(2, 2, N, tu: tu, energy: energy)]);
            WalkResult refused = Walk(short1, K, At(2, 0));
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, refused.Refusal);
            Assert.Same(short1, refused.State);
            Assert.Equal((tu, energy), Resource(refused.State));
        }
    }

    // ================================================================================================
    // 3. Huit directions, orientation automatique, diagonales en L, absence de redressement
    // ================================================================================================

    /// <summary>
    /// Huit directions, depuis chacune des huit orientations de départ : un pas vers un voisin est un pas de cette direction,
    /// à genou, avec l'emprise agenouillée, l'orientation finale est celle du pas (orientation automatique), le coût est
    /// 6 et 3 (orthogonal) ou 9 et 5 (diagonale) quel que soit l'angle de rotation (le profil facture 5 TU par huitième de
    /// tour : aucune rotation n'est ajoutée), et le pas est identique à celui de MEC-0003.
    /// </summary>
    [Fact]
    public void EightDirections_FromEveryOrientation_TurnAutomaticallyWithoutExtraCost()
    {
        TacticalMap map = Map(5, 5).Build();
        var model = Model(map, LowRules, KneelingBody);
        foreach (Direction orientation in Enum.GetValues<Direction>())
        {
            BattleState state = Battle(map, [Walker(2, 2, orientation)]);
            UnitState start = model.CreateState(At(2, 2), orientation, 60, 100);
            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                bool diagonal = direction is NE or SE or SW or NW;
                GridPosition target = At(2, 2).Step(direction);
                WalkResult walk = Walk(state, K, target);
                string context = $"orientation {orientation}, pas {direction}";
                Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, context);
                Assert.Equal([direction], walk.Order.Path!.Steps);
                StepOutcome step = Assert.Single(walk.Order.Execution.Steps);
                Assert.Equal(model.EvaluateStep(start, direction), step);
                Assert.Equal(diagonal ? (51, 95) : (54, 97), Resource(walk.State));
                Assert.Equal(diagonal, step.Passage is not null);
                if (step.Passage is Direction passage)
                {
                    Assert.Contains(passage, new[] { N, E, S, W });
                }

                KnownUnit unit = Own(walk.State, K);
                Assert.Equal((target, direction, Posture.Kneeling, 600, 600, 1200), (unit.Position, unit.Orientation, unit.Posture, unit.WidthMm, unit.DepthMm, unit.HeightMm));
            }
        }
    }

    /// <summary>
    /// Pas diagonal en L, jamais en ligne droite : quand les deux cases orthogonales voisines sont infranchissables, la
    /// diagonale n'est pas franchissable directement. Avec 9 TU et 5 d'énergie (un seul pas diagonal payable, aucun détour),
    /// (3,1) est hors zone depuis (2,2) si (3,2) et (2,1) sont bloquées ; il est dans la zone, par le passage libre, si une
    /// seule l'est ; un mur sur l'arête d'un des deux passages ferme ce passage.
    /// </summary>
    [Fact]
    public void Diagonals_AreAnLShape_NeverAStraightLine()
    {
        TacticalMap bothBlocked = Map(5, 5).Block(At(3, 2)).Block(At(2, 1)).Build();
        BattleState pinched = Battle(bothBlocked, [Walker(2, 2, N, tu: 9, energy: 5)]);
        Assert.False(BattleRules.ComputeReachableZone(pinched, Id(K)).Contains(At(3, 1)));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, Walk(pinched, K, At(3, 1)).Refusal);

        foreach ((TacticalMap map, Direction free) in new[]
        {
            (Map(5, 5).Block(At(3, 2)).Build(), N),
            (Map(5, 5).Block(At(2, 1)).Build(), E),
            (Map(5, 5).AddWall(At(2, 2), Direction.E, WallType.Standard).Build(), N),
            (Map(5, 5).AddWall(At(2, 2), Direction.N, WallType.Standard).Build(), E),
        })
        {
            BattleState state = Battle(map, [Walker(2, 2, N, tu: 9, energy: 5)]);
            WalkResult walk = Walk(state, K, At(3, 1));
            Assert.True(walk.Accepted && walk.Order!.Execution!.Completed);
            Assert.Equal(free, Assert.Single(walk.Order.Execution.Steps).Passage);
            Assert.Equal(At(3, 1), Own(walk.State, K).Position);
            Assert.Equal((0, 0), Resource(walk.State));
        }
    }

    /// <summary>
    /// Absence de redressement : après tout ordre accepté, l'unité est toujours agenouillée, son volume est celui du profil
    /// agenouillé et le coût débité est celui des seuls pas (aucun coût de posture ni de rotation). Les deux autres
    /// camps ne voient pas de changement de posture.
    /// </summary>
    [Fact]
    public void NoAutomaticStandingUp_PostureAndFootprintAreKept_AndNoPostureCostIsPaid()
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(0, 4, N), Other("H", Side.Hostile, 4, 0, S)]);
        WalkResult walk = Walk(state, K, At(3, 2));
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed);
        KnownUnit unit = Own(walk.State, K);
        Assert.Equal((Posture.Kneeling, 600, 600, 1200), (unit.Posture, unit.WidthMm, unit.DepthMm, unit.HeightMm));
        Assert.All(walk.Steps, step => Assert.Equal(Posture.Kneeling, step.View.Units.Single(u => u.Id == Id(K)).Posture));
        int spent = walk.Order.Execution.Steps.Sum(step => step.Cost!.Value.Tu);
        Assert.Equal(60 - spent, unit.Resources!.Tu);
        Assert.Equal(Posture.Kneeling, Own(walk.State, K).Posture);
    }

    // ================================================================================================
    // 4. Refus conservé : posture sans barème (NotStanding), refus atomiques
    // ================================================================================================

    /// <summary>
    /// B-8 conservé (M9-C01) : une unité agenouillée sans barème de marche basse (profil existant ou aucun profil), ou couchée
    /// (avec ou sans barème), reste refusée <see cref="BattleCommandRefusal.NotStanding"/> pour la zone, l'ordre et l'aperçu,
    /// sans coût, sans déplacement et sans révélation, même avec une unité cachée sur le chemin.
    /// </summary>
    [Fact]
    public void WithoutAScaleForItsPosture_TheUnitStaysRefusedNotStanding_WithoutCostMoveOrReveal()
    {
        var cases = new (string Name, BattleUnitSetup Walker)[]
        {
            ("agenouillée, profil sans barème", Walker(0, 2, E, NoLow(), Posture.Kneeling)),
            ("agenouillée, sans profil", Member(K, Side.Player, 0, 2, E, null, Posture.Kneeling, resources: Fixed(60, 100), body: KneelingBody)),
            ("couchée, profil avec barème de marche basse", Walker(1, 2, E, Low(), Posture.Prone)),
            ("couchée, profil sans barème", Walker(1, 2, E, NoLow(), Posture.Prone)),
            ("couchée, sans profil", Member(K, Side.Player, 1, 2, E, null, Posture.Prone, resources: Fixed(60, 100), body: new UnitBody(600m, 1800m, 500m, -750m))),
        };
        foreach ((string name, BattleUnitSetup walker) in cases)
        {
            BattleState state = Battle(Map(7, 5).Build(), [walker, Other("Garde", Side.Hostile, 3, 2, W)]);
            string before = Views(state);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.Equal((BattleCommandRefusal.NotStanding, 0), (zone.Refusal, zone.Cells.Count));
            foreach (GridPosition destination in new[] { At(2, 2), At(5, 2), At(1, 2), At(9, 9) })
            {
                WalkResult walk = Walk(state, K, destination);
                Assert.True(walk.Refusal == BattleCommandRefusal.NotStanding, $"{name} → {destination} : {walk.Refusal}");
                Assert.Same(state, walk.State);
                Assert.Null(walk.Order);
                WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), destination);
                Assert.True(preview.Refusal == BattleCommandRefusal.NotStanding, $"{name} → {destination} : aperçu {preview.Refusal}");
                Assert.False(preview.Accepted);
                Assert.Null(preview.Path);
            }

            Assert.Equal(before, Views(state));
            Assert.Equal("", Known(state));
            Assert.Equal((60, 100), Resource(state));
        }
    }

    /// <summary>
    /// Les refus de commande qui précèdent sont ceux de l'unité debout, identiques pour l'ordre et pour l'aperçu, avec et sans
    /// barème de marche basse : unité inconnue, d'un autre camp, inapte, bataille non commencée.
    /// </summary>
    [Fact]
    public void CommandRefusals_AreTheSameForOrderAndPreview_OfAKneelingWalker()
    {
        TacticalMap map = Map(5, 5).Build();
        BattleState state = Battle(map, [Walker(2, 2, N), Walker(0, 0, N, id: "U", condition: UnitCondition.ConsciousUnfit), Other("H", Side.Hostile, 4, 4, N)], null, Declare(Side.Player, "H"));
        var created = BattleRules.Create(NewScenario(map, [Walker(2, 2, N)]) with { MovementRules = MovementRules.Initial });
        Assert.True(created.Succeeded);
        foreach ((BattleState subject, string id) in new[] { (state, "inconnue"), (state, "H"), (state, "U"), (created.State!, K) })
        {
            WalkResult walk = BattleRules.OrderWalk(subject, Id(id), At(3, 2));
            WalkPreview preview = BattleRules.PreviewWalk(subject, Id(id), At(3, 2));
            Assert.NotEqual(BattleCommandRefusal.None, walk.Refusal);
            Assert.Equal(walk.Refusal, preview.Refusal);
            Assert.Same(subject, walk.State);
        }

        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.OrderWalk(state, Id("inconnue"), At(3, 2)).Refusal);
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.OrderWalk(state, Id("H"), At(3, 2)).Refusal);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.OrderWalk(state, Id("U"), At(3, 2)).Refusal);
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.OrderWalk(created.State!, Id(K), At(3, 2)).Refusal);
    }

    /// <summary>
    /// Arbitrage A1 du propriétaire (mandat LOT-1U v1.3) : un scénario qui ne définit aucun barème général de marche
    /// (<see cref="BattleCommandRefusal.NoMovementRules"/>) refuse la zone, l'ordre et l'aperçu de toute unité apte, debout
    /// ou agenouillée, même quand le profil de l'unité agenouillée possède un barème de marche basse. Chaque refus est sans
    /// débit, sans déplacement et sans modification de l'état ni des vues.
    /// </summary>
    [Fact]
    public void WithoutAScenarioScale_StandingAndKneelingAreBothRefusedNoMovementRules_WithoutAnyChange()
    {
        TacticalMap map = Map(5, 5).Build();
        BattleState standing = Start(NewScenario(map, [Walker(2, 2, N, posture: Posture.Standing)]) with { MovementRules = null });
        BattleState kneeling = Start(NewScenario(map, [Walker(2, 2, N)]) with { MovementRules = null });
        Assert.Equal(Posture.Kneeling, Own(kneeling, K).Posture);
        Assert.NotNull(Own(kneeling, K).Profile?.KneelingWalk);

        foreach (BattleState state in new[] { standing, kneeling })
        {
            string views = Views(state);
            (int Tu, int Energy) resources = Resource(state);
            Assert.Equal((60, 100), resources);

            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.Equal(BattleCommandRefusal.NoMovementRules, zone.Refusal);
            Assert.Empty(zone.Cells);
            Assert.Null(zone.Mode);

            WalkResult order = BattleRules.OrderWalk(state, Id(K), At(3, 2));
            Assert.Equal(BattleCommandRefusal.NoMovementRules, order.Refusal);
            Assert.Same(state, order.State);
            Assert.Empty(order.Steps);
            Assert.Null(order.Order);

            WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), At(3, 2));
            Assert.Equal(BattleCommandRefusal.NoMovementRules, preview.Refusal);
            Assert.Null(preview.Path);

            Assert.Equal(views, Views(state));
            Assert.Equal(resources, Resource(state));
            Assert.Equal(At(2, 2), Own(state, K).Position);
        }
    }

    /// <summary>
    /// Refus atomiques : un ordre refusé (destination hors de la zone, sur la case de départ, hors de la carte, sur un bloc,
    /// faute de ressources) ne débite rien et ne modifie ni l'unité ni les vues ; il ne révèle pas une unité cachée placée
    /// sur le trajet le plus court.
    /// </summary>
    [Fact]
    public void RefusedOrders_ChangeNothing_AndRevealNothing()
    {
        TacticalMap map = Map(7, 5).Block(At(5, 0)).Build();
        BattleState state = Battle(map, [Walker(0, 2, E, tu: 15, energy: 100), Other("Garde", Side.Hostile, 2, 2, W)]);
        string before = Views(state);
        foreach (GridPosition destination in new[] { At(0, 2), At(-1, 2), At(7, 2), At(5, 0), At(6, 4), At(4, 2) })
        {
            WalkResult walk = Walk(state, K, destination);
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
            Assert.Same(state, walk.State);
            Assert.Empty(walk.Steps);
            Assert.Null(walk.Order);
            Assert.Null(walk.Interruption);
        }

        Assert.Equal(before, Views(state));
        Assert.Equal((15, 100), Resource(state));
        Assert.Equal("", Known(state));
    }

    // ================================================================================================
    // 5. Obstruction : révélation par un pas refusé, durée, indépendance des autres sources
    // ================================================================================================

    /// <summary>
    /// Règles d'obstruction applicables à la marche basse (§9) : un garde caché coupe le couloir de la ligne 2 ; les deux
    /// premiers pas à genou sont acceptés, le troisième est refusé (volume), sans coût, l'unité reste agenouillée en (2,2)
    /// avec 48 TU et 94 d'énergie ; le garde est connu par obstruction, sans ressources ni profil ; une autre unité agenouillée
    /// qui marche, deux fins de phase, un ordre refusé ne lèvent pas la révélation ; le premier pas accepté de l'unité
    /// révélatrice, à genou, la lève sans trace ; le garde connu oblige à un détour de 24 TU et 13 d'énergie (NE, E, SE).
    /// </summary>
    [Fact]
    public void HiddenGuard_RevealedByAKneelingWalker_UntilItsFirstAcceptedStep()
    {
        TacticalMap map = Map(7, 5).Build();
        BattleState state = Battle(map, [Walker(0, 2, E), Walker(6, 0, S, id: "P2"), Other("Garde", Side.Hostile, 3, 2, W)]);
        Assert.Equal("", Known(state));
        Assert.True(BattleRules.ComputeReachableZone(state, Id("P2")).Contains(At(3, 2)));

        WalkResult walk = Walk(state, K, At(5, 2));
        HiddenKit.CheckRestitution(state, walk);
        Assert.True(walk.Accepted);
        Assert.Equal([E, E, E, E, E], walk.Order!.Path!.Steps);
        Assert.Equal(3, walk.Steps.Count);
        Assert.False(walk.Order.Execution!.Completed);
        Assert.Equal(StepRefusal.VolumeCollision, walk.Steps[2].Outcome.Refusal);
        RevealedUnit revealed = Assert.Single(walk.Steps[2].RevealedByObstruction);
        Assert.Equal("Garde", revealed.Unit.Id.Value);
        Assert.Null(revealed.Unit.Resources);
        Assert.Null(revealed.Unit.Profile);
        Assert.Equal("Garde[Obstruction]", Known(walk.State));
        KnownUnit walker = Own(walk.State, K);
        Assert.Equal((At(2, 2), E, Posture.Kneeling, 48, 94), (walker.Position, walker.Orientation, walker.Posture, walker.Resources!.Tu, walker.Resources.Energy));

        // La connaissance du camp : obstacle connu de P2 ; détour de K par les diagonales (NE, E, SE), 24 TU et 13 d'énergie.
        BattleState revealedState = walk.State;
        Assert.False(BattleRules.ComputeReachableZone(revealedState, Id("P2")).Contains(At(3, 2)));
        ReachableZone zone = BattleRules.ComputeReachableZone(revealedState, Id(K));
        Assert.False(zone.Contains(At(3, 2)));
        PlannedPath detour = zone.PathTo(At(5, 2))!;
        Assert.Equal([NE, E, SE], detour.Steps);
        Assert.Equal((24, 13), (detour.Tu, detour.Energy));

        // Ce qui ne lève pas la révélation.
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, Walk(revealedState, K, At(3, 2)).Refusal);
        WalkResult other = Walk(revealedState, "P2", At(6, 1));
        Assert.True(other.Accepted && other.Order!.Execution!.Completed);
        Assert.Empty(other.Steps[0].Disappeared);
        Assert.Equal("Garde[Obstruction]", Known(other.State));
        BattleState turn2 = BattleRules.EndPlayerPhase(other.State).State;
        BattleState turn3 = BattleRules.EndPlayerPhase(turn2).State;
        Assert.Equal((3, "Garde[Obstruction]"), (turn3.Turn, Known(turn3)));

        // Premier pas accepté de l'observateur concerné, à genou : la révélation disparaît sans trace.
        WalkResult step = Walk(turn3, K, At(2, 1));
        Assert.True(step.Accepted && step.Order!.Execution!.Completed);
        Assert.Equal(["Garde"], step.Steps[0].Disappeared.Select(id => id.Value));
        Assert.Equal("", Known(step.State));
        Assert.DoesNotContain("Garde", BattleTestData.Observe(step.State.ViewOf(Side.Player).Units));
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(step.State, Id("Garde")).Refusal);
        Assert.Equal(Posture.Kneeling, Own(step.State, K).Posture);
    }

    /// <summary>
    /// Un pas refusé d'emblée n'est pas un pas accepté : à genou, un garde caché juste devant l'unité la bloque dès le
    /// premier pas, la révèle, sans coût ni pivot ; la révélation n'est pas levée par ce pas refusé mais par le premier pas
    /// accepté qui suit.
    /// </summary>
    [Fact]
    public void FirstStepRefused_RevealsTheGuard_WithoutCostOrPivot_AndOnlyAnAcceptedStepLiftsIt()
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(0, 2, N, Low(rotation: 0)), Other("Garde", Side.Hostile, 1, 2, W)]);
        WalkResult blocked = Walk(state, K, At(3, 2));
        Assert.True(blocked.Accepted);
        Assert.Equal(StepRefusal.VolumeCollision, Assert.Single(blocked.Steps).Outcome.Refusal);
        Assert.Equal((At(0, 2), N, 60, 100), (Own(blocked.State, K).Position, Own(blocked.State, K).Orientation, Resource(blocked.State).Tu, Resource(blocked.State).Energy));
        Assert.Equal("Garde[Obstruction]", Known(blocked.State));

        WalkResult around = Walk(blocked.State, K, At(0, 1));
        Assert.True(around.Accepted && around.Order!.Execution!.Completed);
        Assert.Equal("", Known(around.State));
    }

    /// <summary>
    /// Indépendance des sources : le garde, révélé par l'obstruction de K (à genou), est ensuite vu par un guetteur du Joueur
    /// (rotation vers lui) ; au premier pas accepté de K, la source « obstruction » est levée mais la source « vue » demeure
    /// (le garde reste connu) ; il disparaît quand le guetteur ne le voit plus.
    /// </summary>
    [Fact]
    public void OtherKnowledgeSources_RemainIndependent_OfTheObstructionLifted()
    {
        UnitProfile watcherProfile = Custom(rangeMm: 18000, fieldDegrees: 90);
        BattleState state = Battle(Map(7, 5).Build(), [Walker(0, 2, E), Member("W", Side.Player, 3, 4, S, watcherProfile), Other("Garde", Side.Hostile, 3, 2, W)]);
        Assert.Equal("", Known(state));
        WalkResult blocked = Walk(state, K, At(5, 2));
        Assert.Equal("Garde[Obstruction]", Known(blocked.State));

        UnitActionResult seen = Turn(blocked.State, "W", N);
        Assert.True(seen.ActionRefusal == ActionRefusal.None, seen.Message);
        KnownUnit both = seen.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("Garde"));
        Assert.Equivalent(new[] { KnowledgeBasis.Obstruction, KnowledgeBasis.Sight }, both.Bases);

        WalkResult lifted = Walk(seen.State, K, At(2, 1));
        Assert.True(lifted.Accepted && lifted.Order!.Execution!.Completed);
        Assert.Empty(lifted.Steps[0].Disappeared);
        KnownUnit remaining = lifted.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("Garde"));
        Assert.Equal([KnowledgeBasis.Sight], remaining.Bases);

        UnitActionResult away = Turn(lifted.State, "W", S);
        Assert.Equal("", Known(away.State));
    }

    /// <summary>
    /// Emprise agenouillée dans les collisions : un pilier caché (600 × 2 000 mm) à la case (3,1) bloque une unité agenouillée
    /// dont l'emprise est de 1 300 × 1 300 mm au troisième pas de la ligne 2, alors qu'une unité debout de 600 × 600 mm le
    /// traverse sans le toucher ; l'obstruction la révèle.
    /// </summary>
    [Fact]
    public void KneelingFootprint_DecidesObstruction_ByTheKneelingVolume()
    {
        UnitBody pillar = new(600m, 2000m, 1800m);
        TacticalMap map = Map(7, 5).Build();
        UnitProfile wide = Low(kneeling: new UnitBody(1300m, 1300m, 1200m));
        BattleState kneeling = Battle(map, [Walker(0, 2, E, wide), Other("Pilier", Side.Hostile, 3, 1, N, pillar)]);
        WalkResult blocked = Walk(kneeling, K, At(5, 2));
        Assert.True(blocked.Accepted);
        Assert.Equal(StepRefusal.VolumeCollision, blocked.Steps[^1].Outcome.Refusal);
        Assert.Equal(3, blocked.Steps.Count);
        Assert.Equal("Pilier[Obstruction]", Known(blocked.State));
        Assert.Equal(At(2, 2), Own(blocked.State, K).Position);

        BattleState standing = Battle(map, [Walker(0, 2, E, wide, Posture.Standing), Other("Pilier", Side.Hostile, 3, 1, N, pillar)]);
        WalkResult through = Walk(standing, K, At(5, 2));
        Assert.True(through.Accepted && through.Order!.Execution!.Completed);
        Assert.Equal("", Known(through.State));
    }

    // ================================================================================================
    // 6. Perception inchangée : découvertes, interruption, comparaison à l'oracle
    // ================================================================================================

    /// <summary>
    /// M7-C08 à genou : un Hostile conscient, hors du champ au départ, est repéré au premier pas (le pas tourne l'unité vers
    /// lui) ; la marche est interrompue après ce pas, avec des pas restants ; l'unité reste agenouillée, 6 TU et 3 d'énergie
    /// débités ; l'ennemi est connu par la vue ; l'ordre repris, le même ennemi ne réinterrompt pas.
    /// </summary>
    [Fact]
    public void NewEnemySighted_InterruptsTheKneelingWalk_AfterTheStepThatSawIt()
    {
        UnitProfile eyes = Low(range: 18000, field: 90);
        TacticalMap map = Map(7, 5).Build();
        BattleState state = Battle(map, [Walker(0, 2, N, eyes), Other("H", Side.Hostile, 5, 2, W)]);
        var oracle = new ObservationOracle(map);
        AssertSides(oracle, state, player: "");

        WalkResult walk = Walk(state, K, At(3, 2));
        Assert.True(walk.Accepted);
        Assert.Equal([E, E, E], walk.Order!.Path!.Steps);
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(0, interruption.StepIndex);
        Assert.Equal(["H"], interruption.Enemies.Select(id => id.Value));
        Assert.Single(walk.Steps);
        Assert.False(walk.Order.Execution!.Completed);
        KnownUnit unit = Own(walk.State, K);
        Assert.Equal((At(1, 2), E, Posture.Kneeling, 54, 97), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
        Assert.Equal("H[Sight]", Known(walk.State));
        Assert.Contains("H", walk.Message);
        AssertMatchesOracle(oracle, walk.State, "après interruption");

        WalkResult resumed = Walk(walk.State, K, At(3, 2));
        Assert.True(resumed.Accepted && resumed.Order!.Execution!.Completed && resumed.Interruption is null);
        Assert.Equal((At(3, 2), 42, 91), (Own(resumed.State, K).Position, Resource(resumed.State).Tu, Resource(resumed.State).Energy));
    }

    /// <summary>Un Neutre repéré n'interrompt pas la marche basse : elle se termine ; il est connu par la vue.</summary>
    [Fact]
    public void NewNeutralSighted_DoesNotInterruptTheKneelingWalk()
    {
        BattleState state = Battle(Map(7, 5).Build(), [Walker(0, 2, N, Low(range: 18000, field: 90)), Other("C", Side.Neutral, 5, 2, W)]);
        Assert.Equal("", Known(state));
        WalkResult walk = Walk(state, K, At(3, 2));
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed);
        Assert.Null(walk.Interruption);
        Assert.Equal(3, walk.Steps.Count);
        Assert.Equal("C[Sight]", Known(walk.State));
        Assert.Contains(walk.Steps, step => step.Sighted.Any(unit => unit.Id == Id("C")));
    }

    /// <summary>
    /// Perception inchangée (§9, « aucun bonus de discrétion ni malus de perception ») : sur une petite carte à obstacles
    /// de hauteurs diverses, avec Hostiles et Neutres, pour chaque destination de la zone d'une unité agenouillée à vue
    /// large, (1) les sources « vue » et « contact » des trois camps, après l'ordre et après chaque pas, sont celles de
    /// l'oracle d'observation (yeux agenouillés) ; (2) la connaissance du Joueur est celle qu'aurait une unité placée au
    /// repos, à genou, à la case, à l'orientation et à l'étape où le pas s'est arrêté : le déplacement ne change rien à la
    /// perception.
    /// </summary>
    [Fact]
    public void Perception_AfterEachStep_IsTheOraclesAndTheRestingOnes()
    {
        TacticalMap map = Map(7, 5).Block(At(2, 1), 1300).Block(At(4, 3), 1300).Block(At(3, 0)).Block(At(5, 2), 1000).AddWall(At(1, 3), Direction.E, WallType.Standard).Build();
        var oracle = new ObservationOracle(map);
        foreach (int field in new[] { 90, 180, 360 })
        {
            UnitProfile eyes = Low(range: 18000, field: field);
            BattleUnitSetup[] others =
            [
                Other("H1", Side.Hostile, 6, 0, SW),
                Other("H2", Side.Hostile, 6, 4, W, posture: Posture.Kneeling),
                Other("N1", Side.Neutral, 4, 1, S),
                Other("H3", Side.Hostile, 0, 3, N, new UnitBody(600m, 1800m, 500m, -750m), Posture.Prone),
            ];
            BattleState state = Battle(map, [Walker(0, 2, E, eyes), .. others]);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.NotEmpty(zone.Cells);
            foreach (GridPosition destination in zone.Cells)
            {
                string context = $"champ {field}°, vers {destination}";
                WalkResult walk = Walk(state, K, destination);
                Assert.True(walk.Accepted, context);
                AssertMatchesOracle(oracle, walk.State, context);
                Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, context)));

                KnownUnit end = Own(walk.State, K);
                BattleUnitSetup rested = Walker(end.Position.Column, end.Position.Row, end.Orientation, eyes);
                BattleState atRest = Battle(map, [rested, .. others]);
                Assert.True(
                    Perceived(atRest.ViewOf(Side.Player)) == Perceived(walk.State.ViewOf(Side.Player)),
                    $"{context} : connaissance en marche « {Perceived(walk.State.ViewOf(Side.Player))} », au repos « {Perceived(atRest.ViewOf(Side.Player))} ».");
            }
        }
    }

    // ================================================================================================
    // 7. Non-régression : l'unité debout se comporte comme avant ; le barème est propre au profil
    // ================================================================================================

    /// <summary>
    /// Non-régression : le barème debout n'est pas altéré par le profil agenouillé. Une unité debout, quel que soit le barème
    /// de marche basse de son profil (aucun, celui de la fiche, un barème absurde), a la zone, les chemins et l'exécution
    /// de MEC-0003 sous le barème du scénario ; elle marche en mode « marche » (debout), avec l'emprise debout.
    /// </summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void StandingUnit_BehavesAsBefore_WhateverTheKneelingScaleOfItsProfile(string name)
    {
        Dataset data = Datasets[name];
        if (data.Body.WidthMm != 600m || data.Body.DepthMm != 600m)
        {
            return;
        }

        TacticalMap map = data.Map().Build();
        var model = Model(map, MovementRules.Initial, StandingBody);
        UnitState start = model.CreateState(data.Start, data.Orientation, 60, 100);
        Reachability expected = model.ComputeReachability(start);
        foreach (UnitProfile profile in new[] { NoLow(), Low(), Low(new MovementRules(90, 50, 3m)) })
        {
            BattleState battle = Battle(map, [Walker(data.Start.Column, data.Start.Row, data.Orientation, profile, Posture.Standing)]);
            string what = $"{name} debout, barème bas {profile.KneelingWalk?.ToString() ?? "aucun"}";
            AssertZoneAndPaths(model, start, battle, what);
            foreach (GridPosition destination in AllCells(map.Columns, map.Rows, inside: true))
            {
                WalkResult walk = Walk(battle, K, destination);
                if (!expected.TryGetPath(destination, out PlannedPath? path))
                {
                    Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
                    continue;
                }

                PathOutcome reference = model.ExecutePath(start, path.Steps);
                Assert.Equal(reference.Steps, walk.Order!.Execution!.Steps);
                KnownUnit unit = Own(walk.State, K);
                Assert.Equal((Posture.Standing, 600, 600, 1800), (unit.Posture, unit.WidthMm, unit.DepthMm, unit.HeightMm));
                Assert.Equal((reference.FinalState.Position, reference.FinalState.Tu, reference.FinalState.Energy), (unit.Position, unit.Resources!.Tu, unit.Resources.Energy));
            }
        }
    }

    /// <summary>
    /// Coûts configurables par profil, indépendants du barème de scénario : pour plusieurs barèmes de profil et plusieurs
    /// barèmes de scénario (debout), la marche à genou suit exactement le noyau de MEC-0003 sous le barème du profil.
    /// </summary>
    [Fact]
    public void KneelingScale_IsConfigurablePerProfile_AndIndependentOfTheScenarioScale()
    {
        TacticalMap map = Datasets["terrain"].Map().Build();
        foreach (MovementRules profileScale in new[] { LowRules, new MovementRules(8, 4, 2m), new MovementRules(1, 1, 1.5m), new MovementRules(3, 5, 3m) })
        {
            var model = Model(map, profileScale, KneelingBody);
            UnitState start = model.CreateState(At(2, 2), E, 60, 100);
            foreach (MovementRules scenarioScale in new[] { MovementRules.Initial, new MovementRules(10, 5, 2m) })
            {
                BattleState battle = Battle(map, [Walker(2, 2, E, Low(profileScale))], scenarioScale);
                string what = $"profil {profileScale}, scénario {scenarioScale}";
                AssertZoneAndPaths(model, start, battle, what);
                AssertSameExecution(model, start, battle, KneelingBody, AllCells(5, 5, inside: true), what);
            }
        }
    }

    /// <summary>
    /// Une même unité marche selon sa posture courante : agenouillée, au barème de marche basse ; redressée par une action
    /// de posture, au barème debout ; agenouillée de nouveau, au barème de marche basse ; couchée, elle est refusée.
    /// </summary>
    [Fact]
    public void ScaleFollowsTheCurrentPosture_OfTheSameUnit()
    {
        BattleState state = Battle(Map(5, 5).Build(), [Walker(2, 2, N, Low(rotation: 1))]);
        Assert.Equal((54, 97), Resource(Walk(state, K, At(2, 1)).State));

        UnitActionResult up = Adopt(state, K, Posture.Standing);
        Assert.Equal(ActionRefusal.None, up.ActionRefusal);
        (int tu, int energy) = Resource(up.State);
        Assert.Equal((tu - 4, energy - 2), Resource(Walk(up.State, K, At(2, 1)).State));
        Assert.Equal(Posture.Standing, Own(Walk(up.State, K, At(2, 1)).State, K).Posture);

        UnitActionResult down = Adopt(up.State, K, Posture.Kneeling);
        Assert.Equal(ActionRefusal.None, down.ActionRefusal);
        (tu, energy) = Resource(down.State);
        Assert.Equal((tu - 6, energy - 3), Resource(Walk(down.State, K, At(2, 1)).State));

        UnitActionResult prone = Adopt(down.State, K, Posture.Prone);
        Assert.Equal(ActionRefusal.None, prone.ActionRefusal);
        Assert.Equal(BattleCommandRefusal.NotStanding, BattleRules.OrderWalk(prone.State, Id(K), At(2, 1)).Refusal);
    }

    /// <summary>
    /// Intégration au scénario d'observation (profil « fantassin » à barème de marche basse, scénario existant) : le soldat P4,
    /// agenouillé, marche à genou d'un pas vers le nord (6 TU et 3 d'énergie) et reste agenouillé ; un soldat debout du
    /// même scénario garde le coût debout.
    /// </summary>
    [Fact]
    public void ObservationScenario_KneelingSoldier_WalksLow_AndStandingSoldiersKeepTheirCosts()
    {
        BattleState state = Start(ObservationScenario.Build());
        WalkResult p4 = Walk(state, "P4", At(1, 6));
        Assert.True(p4.Accepted && p4.Order!.Execution!.Completed, p4.Message);
        Assert.Equal((54, 97), Resource(p4.State, "P4"));
        Assert.Equal(Posture.Kneeling, Own(p4.State, "P4").Posture);

        WalkResult p2 = Walk(state, "P2", At(1, 9));
        Assert.True(p2.Accepted && p2.Order!.Execution!.Completed, p2.Message);
        Assert.Equal((56, 98), Resource(p2.State, "P2"));
    }

    // ================================================================================================
    // 8. Aperçu : concordance avec le plan exécuté, absence d'effet, non-fuite
    // ================================================================================================

    private static void AssertPreviewMatchesOrder(BattleState state, IEnumerable<GridPosition> destinations, LocomotionMode mode, Posture posture, string what, string id = K)
    {
        (int tu, int energy) = Resource(state, id);
        string before = Views(state);
        foreach (GridPosition destination in destinations)
        {
            string context = $"{what} → {destination}";
            WalkPreview preview = BattleRules.PreviewWalk(state, Id(id), destination);
            Assert.True(before == Views(state), $"{context} : l'aperçu a modifié l'état.");
            Assert.Equal(BattleTestData.Observe(preview), BattleTestData.Observe(BattleRules.PreviewWalk(state, Id(id), destination)));
            WalkResult walk = Walk(state, id, destination);
            Assert.True(walk.Refusal == preview.Refusal, $"{context} : ordre {walk.Refusal}, aperçu {preview.Refusal}.");
            Assert.Equal((Id(id), destination), (preview.Unit, preview.Destination));
            if (!walk.Accepted)
            {
                Assert.False(preview.Accepted);
                Assert.Null(preview.Path);
                Assert.Empty(preview.Passages);
                continue;
            }

            PlannedPath planned = walk.Order!.Path!;
            PlannedPath shown = Assert.IsType<PlannedPath>(preview.Path);
            Assert.True(planned.Steps.SequenceEqual(shown.Steps) && planned.Tu == shown.Tu && planned.Energy == shown.Energy, $"{context} : chemin ou coût différents.");
            Assert.Equal((mode, posture), (preview.Mode, preview.Posture));
            Assert.Equal((tu - planned.Tu, energy - planned.Energy), (preview.TuRemaining, preview.EnergyRemaining));
            Assert.Equal(planned.Steps[^1], preview.FinalOrientation);

            // Lecture retenue de Route et Cells (non définis par le mandat) : le trajet va de la case de départ à la destination,
            // et les cases du chemin se terminent à la destination.
            Assert.True(preview.Route.Count >= planned.Steps.Count + 1 && preview.Route[0] == Own(state, id).Position && preview.Route[^1] == destination, $"{context} : Route {string.Join(",", preview.Route)}.");
            Assert.True(preview.Cells.Count == planned.Steps.Count && preview.Cells[^1] == destination, $"{context} : Cells {string.Join(",", preview.Cells)}.");

            Direction?[] executed = walk.Order.Execution!.Steps.Where(step => step.Accepted).Select(step => step.Passage).ToArray();
            Assert.Equal(executed, preview.Passages.Take(executed.Length).ToArray());
            if (walk.Order.Execution.Completed && walk.Interruption is null)
            {
                KnownUnit unit = Own(walk.State, id);
                Assert.Equal((unit.Resources!.Tu, unit.Resources.Energy, unit.Orientation), (preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation));
                Assert.Equal(destination, unit.Position);
                Assert.Equal(executed.Length, preview.Passages.Count);
            }
            else if (walk.Interruption is not null)
            {
                // L'aperçu n'anticipe pas l'interruption : il décrit l'ordre entier.
                Assert.True(walk.Steps.Count < planned.Steps.Count);
                Assert.Equal(planned.Steps.Count, preview.Passages.Count);
            }
        }
    }

    /// <summary>
    /// §9 : concordance aperçu / plan exécuté, sur toutes les destinations (y compris hors zone, hors de la carte et la case
    /// de départ) de plusieurs états : terrain ouvert, terrains difficiles, murs et blocs, ressources limitées, unité
    /// connue sur le trajet, unité debout, unité cachée sur le trajet (obstruction non anticipée) et découverte en route
    /// (interruption non anticipée).
    /// </summary>
    [Fact]
    public void Preview_MatchesTheExecutedPlan_OnManyDestinationsOfTheSameState()
    {
        TacticalMap open = Map(5, 5).Build();
        AssertPreviewMatchesOrder(Battle(open, [Walker(2, 2, N, tu: 30, energy: 15)]), AllCells(5, 5), LocomotionMode.LowWalk, Posture.Kneeling, "ouvert, 30/15");
        AssertPreviewMatchesOrder(Battle(open, [Walker(0, 4, NE, tu: 20, energy: 11)]), AllCells(5, 5), LocomotionMode.LowWalk, Posture.Kneeling, "ouvert, 20/11");
        AssertPreviewMatchesOrder(Battle(open, [Walker(2, 2, N, tu: 12, energy: 6)]), AllCells(5, 5), LocomotionMode.LowWalk, Posture.Kneeling, "ouvert, 12/6 juste");

        foreach (string name in new[] { "terrain", "walls-blocks", "pinched-diagonals", "corner-start" })
        {
            Dataset data = Datasets[name];
            TacticalMap map = data.Map().Build();
            AssertPreviewMatchesOrder(
                Battle(map, [Walker(data.Start.Column, data.Start.Row, data.Orientation, tu: 24, energy: 13)]), AllCells(map.Columns, map.Rows), LocomotionMode.LowWalk, Posture.Kneeling, name);
        }

        // Unité connue sur le trajet, puis unité cachée sur le trajet (le plan la traverse : aperçu non modifié).
        TacticalMap corridor = Map(7, 5).Build();
        AssertPreviewMatchesOrder(
            Battle(corridor, [Walker(0, 2, E, tu: 24, energy: 13), Other("Garde", Side.Hostile, 3, 2, W)], null, Declare(Side.Player, "Garde")), AllCells(7, 5), LocomotionMode.LowWalk, Posture.Kneeling, "garde connu");
        AssertPreviewMatchesOrder(
            Battle(corridor, [Walker(0, 2, E, tu: 24, energy: 13), Other("Garde", Side.Hostile, 3, 2, W)]), AllCells(7, 5), LocomotionMode.LowWalk, Posture.Kneeling, "garde caché");

        // Découverte en route : l'aperçu décrit l'ordre entier.
        AssertPreviewMatchesOrder(
            Battle(corridor, [Walker(0, 2, N, Low(range: 18000), tu: 24, energy: 13), Other("H", Side.Hostile, 5, 2, W)]), AllCells(7, 5), LocomotionMode.LowWalk, Posture.Kneeling, "découverte");

        // Unité debout : mode « marche », barème debout.
        AssertPreviewMatchesOrder(Battle(open, [Walker(2, 2, N, posture: Posture.Standing, tu: 24, energy: 13)]), AllCells(5, 5), LocomotionMode.Walk, Posture.Standing, "debout");
    }

    /// <summary>
    /// Valeurs écrites à la main : de (2,2), 60 TU et 100 d'énergie, l'aperçu de (4,2) à genou est le chemin [E, E], 12 TU et
    /// 6 d'énergie, il reste 48 TU et 94 d'énergie, orientation finale E, mode de marche basse, posture agenouillée ;
    /// debout, [E, E], 8 TU et 4, il reste 52 et 96, mode de marche ; vers (3,1), un pas diagonal par un passage orthogonal.
    /// </summary>
    [Fact]
    public void Preview_HandWrittenValues()
    {
        BattleState kneeling = Battle(Map(5, 5).Build(), [Walker(2, 2, N)]);
        WalkPreview east = BattleRules.PreviewWalk(kneeling, Id(K), At(4, 2));
        Assert.True(east.Accepted, east.Message);
        Assert.Equal([E, E], east.Path!.Steps);
        Assert.Equal((12, 6), (east.Path.Tu, east.Path.Energy));
        Assert.Equal((48, 94, E), (east.TuRemaining, east.EnergyRemaining, east.FinalOrientation));
        Assert.Equal((LocomotionMode.LowWalk, Posture.Kneeling), (east.Mode, east.Posture));

        WalkPreview diagonal = BattleRules.PreviewWalk(kneeling, Id(K), At(3, 1));
        Assert.Equal([NE], diagonal.Path!.Steps);
        Assert.Equal((51, 95, NE), (diagonal.TuRemaining, diagonal.EnergyRemaining, diagonal.FinalOrientation));
        Assert.Contains(Assert.Single(diagonal.Passages), new Direction?[] { N, E });

        BattleState standing = Battle(Map(5, 5).Build(), [Walker(2, 2, N, posture: Posture.Standing)]);
        WalkPreview walk = BattleRules.PreviewWalk(standing, Id(K), At(4, 2));
        Assert.Equal((52, 96, E, LocomotionMode.Walk, Posture.Standing), (walk.TuRemaining, walk.EnergyRemaining, walk.FinalOrientation, walk.Mode, walk.Posture));

        WalkPreview self = BattleRules.PreviewWalk(kneeling, Id(K), At(2, 2));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, self.Refusal);
    }

    /// <summary>
    /// L'aperçu n'anticipe rien : un garde caché sur le trajet est traversé par l'aperçu (qui ne le connaît pas) et reste
    /// inconnu (aucune révélation, aucun état modifié) ; l'ordre réel révèle le garde ensuite, et l'aperçu suivant, qui le
    /// connaît, contourne le garde ; une découverte en route n'est pas anticipée (tout le chemin et le coût entier sont
    /// montrés).
    /// </summary>
    [Fact]
    public void Preview_AnticipatesNeitherObstructionNorDiscovery()
    {
        TacticalMap map = Map(7, 5).Build();
        BattleState state = Battle(map, [Walker(0, 2, E), Other("Garde", Side.Hostile, 3, 2, W)]);
        string before = Views(state);
        WalkPreview through = BattleRules.PreviewWalk(state, Id(K), At(5, 2));
        Assert.True(through.Accepted);
        Assert.Equal([E, E, E, E, E], through.Path!.Steps);
        Assert.Equal((30, 85), (through.TuRemaining, through.EnergyRemaining));
        Assert.Equal(before, Views(state));
        Assert.Equal("", Known(state));

        WalkResult blocked = Walk(state, K, At(5, 2));
        WalkPreview around = BattleRules.PreviewWalk(blocked.State, Id(K), At(5, 2));
        Assert.Equal([NE, E, SE], around.Path!.Steps);
        Assert.Equal((48 - 24, 94 - 13), (around.TuRemaining, around.EnergyRemaining));

        BattleState watcher = Battle(map, [Walker(0, 2, N, Low(range: 18000)), Other("H", Side.Hostile, 5, 2, W)]);
        WalkPreview full = BattleRules.PreviewWalk(watcher, Id(K), At(3, 2));
        Assert.Equal([E, E, E], full.Path!.Steps);
        Assert.Equal((42, 91), (full.TuRemaining, full.EnergyRemaining));
        Assert.Equal("", Known(watcher));
    }

    /// <summary>
    /// Non-fuite (M6-C16, M7-C10) : des états qui ne diffèrent que par une unité cachée au Joueur (absente, ou présente sous
    /// divers camps, postures, orientations, emprises, y compris sur le trajet) donnent des aperçus égaux, observés par
    /// réflexion sur toute leur surface publique, pour toutes les destinations, des zones et des chemins égaux ; pour des
    /// unités cachées hors du trajet, les ordres ont aussi des résultats égaux (pas, vues, message, interruption).
    /// </summary>
    [Fact]
    public void HiddenUnits_NeverLeak_ThroughPreviewsZonesOrOrders()
    {
        TacticalMap map = Map(7, 5).Build();
        var onPath = new (string Name, BattleUnitSetup? Hidden)[]
        {
            ("aucune", null),
            ("hostile sur le trajet", Other("X", Side.Hostile, 3, 2, W)),
            ("neutre sur le trajet, agenouillé", Other("X", Side.Neutral, 3, 2, E, posture: Posture.Kneeling)),
            ("hostile couché sur le trajet", Other("X", Side.Hostile, 2, 2, S, new UnitBody(600m, 1800m, 500m, -750m), Posture.Prone)),
            ("hostile à large emprise", Other("X", Side.Hostile, 4, 2, N, new UnitBody(1500m, 600m, 1800m))),
            ("hostile dans un coin", Other("X", Side.Hostile, 6, 4, N)),
            ("hostile avec profil", Member("X", Side.Hostile, 3, 3, N, Custom(rangeMm: 18000))),
        };
        var all = new List<(string Name, BattleState State)>();
        foreach ((string name, BattleUnitSetup? hidden) in onPath)
        {
            BattleUnitSetup[] units = hidden is null ? [Walker(0, 2, E, tu: 24, energy: 13), Walker(0, 0, E, id: "P2")] : [Walker(0, 2, E, tu: 24, energy: 13), Walker(0, 0, E, id: "P2"), hidden];
            all.Add((name, Battle(map, units)));
        }

        BattleState reference = all[0].State;
        string playerView = PlayerView(reference);
        foreach ((string name, BattleState state) in all)
        {
            Assert.True(playerView == PlayerView(state), $"{name} : la vue du Joueur diffère.");
            Assert.Equal("", Known(state));
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            ReachableZone expectedZone = BattleRules.ComputeReachableZone(reference, Id(K));
            Assert.Equal(expectedZone.Cells, zone.Cells);
            foreach (GridPosition cell in zone.Cells)
            {
                PlannedPath expectedPath = expectedZone.PathTo(cell)!;
                PlannedPath actualPath = zone.PathTo(cell)!;
                Assert.True(expectedPath.Steps.SequenceEqual(actualPath.Steps) && expectedPath.Tu == actualPath.Tu && expectedPath.Energy == actualPath.Energy, $"{name} : chemin vers {cell}.");
            }

            foreach (GridPosition destination in AllCells(7, 5))
            {
                string expected = BattleTestData.Observe(BattleRules.PreviewWalk(reference, Id(K), destination));
                string actual = BattleTestData.Observe(BattleRules.PreviewWalk(state, Id(K), destination));
                Assert.True(expected == actual, $"{name} → {destination} : l'aperçu diffère de celui de l'état sans unité cachée.");
            }
        }

        // Ordres : unités cachées qui ne croisent aucun trajet vers les colonnes 0 à 4 des lignes 0 à 3.
        var offPath = new (string Name, BattleUnitSetup? Hidden)[]
        {
            ("aucune", null),
            ("hostile dans un coin", Other("X", Side.Hostile, 6, 4, N)),
            ("neutre couché au coin", Other("X", Side.Neutral, 6, 3, S, new UnitBody(600m, 1800m, 500m, -750m), Posture.Prone)),
            ("hostile agenouillé", Other("X", Side.Hostile, 5, 4, W, posture: Posture.Kneeling)),
        };
        BattleState baseline = Battle(map, [Walker(0, 2, E, tu: 24, energy: 13), Walker(0, 0, E, id: "P2")]);
        foreach ((string name, BattleUnitSetup? hidden) in offPath)
        {
            BattleState state = hidden is null ? baseline : Battle(map, [Walker(0, 2, E, tu: 24, energy: 13), Walker(0, 0, E, id: "P2"), hidden]);
            foreach (GridPosition destination in AllCells(7, 5, inside: true).Where(cell => cell.Column <= 4 && cell.Row <= 3))
            {
                WalkResult expected = Walk(baseline, K, destination);
                WalkResult actual = Walk(state, K, destination);
                string context = $"{name} → {destination}";
                Assert.True(expected.Refusal == actual.Refusal, context);
                Assert.True(BattleTestData.Observe(expected.Steps) == BattleTestData.Observe(actual.Steps), $"{context} : pas différents.");
                Assert.True(BattleTestData.Observe(expected.Order) == BattleTestData.Observe(actual.Order), $"{context} : ordre différent.");
                Assert.True(expected.Message == actual.Message, $"{context} : message différent.");
                Assert.True(BattleTestData.Observe(expected.State.ViewOf(Side.Player).Units) == BattleTestData.Observe(actual.State.ViewOf(Side.Player).Units), $"{context} : vue différente.");
                Assert.Null(actual.Interruption);
            }
        }
    }
}
