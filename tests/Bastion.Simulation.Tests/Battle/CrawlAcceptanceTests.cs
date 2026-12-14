using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation fonctionnels de la reptation (LOT-1U, tranche U2 ; MEC-0009, M9-C01, M9-C03 à M9-C08, sections 4 et 9),
/// sur de petites cartes d'essai, contre l'API publique de <see cref="BattleRules"/>. Écrits par l'agent des tests
/// fonctionnels, distinct du développeur du moteur et de l'agent des tests géométriques (<c>CrawlGeometryAcceptanceTests</c>) :
/// aucun attendu n'est tiré du code du moteur.
/// </summary>
/// <remarks>
/// <para>
/// <b>Références indépendantes.</b> Les coûts de la section 4 de la fiche sont écrits à la main (<see cref="HandCost"/> :
/// direction relative r = min(k, 8 − k) calculée avec une table d'angles propre au test, barème 8 et 4, 12 et 6, 10 et 5, 15
/// et 8, facteur de terrain et arrondis de MEC-0003 recalculés à la main dans les données des tests de terrain). Les zones de
/// la marche debout et de la marche basse sont comparées au noyau de MEC-0003 (<see cref="MovementModel"/>, public). Les
/// emprises (cases de la tête et des jambes, centre du volume) sont calculées à la main depuis la règle d'ancrage du couché
/// (tête sur la case, centre du volume 750 mm en arrière le long de la face). La perception est comparée à
/// <see cref="ObservationOracle"/>, déjà éprouvé (LOT-1T).
/// </para>
/// <para>
/// <b>Repère et conventions.</b> Cases de 1 500 mm ; colonne vers l'est, ligne vers le sud ; centre de la case (c, l) en
/// (1 500·c, 1 500·l). Un couché orienté E dont la tête est en (c, l) occupe, selon x, de 1 500·c − 1 650 à 1 500·c + 150 mm et,
/// selon y, 1 500·l ± 300 mm : il déborde de 150 mm devant le centre de sa case et sa case arrière est celle des jambes. Sauf
/// mention, les profils n'ont pas de vue (portée 0) : la perception ne perturbe pas la reptation testée ; les tests de
/// perception donnent une portée. Les ressources des tests de reptation sont larges (60 TU, 100 d'énergie) sauf mention.
/// </para>
/// <para>
/// <b>Limite connue.</b> La zone atteignable est calculée avec les TU et l'énergie disponibles : un ordre accepté est
/// payable en entier sur la vue du Joueur. Une insuffisance de TU ou d'énergie en cours de chemin n'a donc d'autre cause qu'un
/// coût inconnu du Joueur ; elle est essayée par la voie d'essai A4 (g) de MEC-0003 (<see cref="HiddenKit.ExecutedElsewhere"/>),
/// admise dans les tests seulement.
/// </para>
/// </remarks>
public class CrawlAcceptanceTests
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

    /// <summary>Barème de la reptation (MEC-0009, section 4) : avant 8 et 4, latéral et arrière 10 et 5 ; diagonale ×1,5.</summary>
    private static readonly CrawlRules Scale = new(new MovementRules(8, 4, 1.5m), new MovementRules(10, 5, 1.5m));

    private static readonly MovementRules LowRules = new(6, 3, 1.5m);
    private static readonly UnitBody StandingBody = new(600m, 600m, 1800m);
    private static readonly UnitBody KneelingBody = new(600m, 600m, 1200m);
    private static readonly UnitBody ProneBody = new(600m, 1800m, 500m, -750m);
    private static readonly TerrainType PlusQuarter = new("configuré +25 %", 1.25m);

    // ================================================================================================
    // Outils
    // ================================================================================================

    private static TacticalMapBuilder Map(int columns, int rows) => new(columns, rows, 1500m);

    /// <summary>Profil de test avec barème de reptation (par défaut celui de la fiche), 3 TU par huitième de tour, sans vue.</summary>
    private static UnitProfile Crawler(int range = 0, int field = 90, int rotation = 3, CrawlRules? crawl = null) =>
        Custom(fieldDegrees: field, rangeMm: range, rotationTuPerEighth: rotation) with { ProneCrawl = crawl ?? Scale };

    /// <summary>Même profil, avec en plus le barème de la marche basse : les trois modes de déplacement existent.</summary>
    private static UnitProfile AllModes(int range = 0, int rotation = 3) => Crawler(range, rotation: rotation) with { KneelingWalk = LowRules };

    /// <summary>Profil sans aucun barème de déplacement hors de la posture debout.</summary>
    private static UnitProfile StandingOnly(int range = 0, int rotation = 3) => Custom(rangeMm: range, rotationTuPerEighth: rotation);

    private static UnitResources Fixed(int tu, int energy) => new(Math.Max(tu, 1), 0, Math.Max(energy, 1), 0, tu, energy);

    /// <summary>Unité du Joueur « K » (profil à barème de reptation, couchée) sauf mention.</summary>
    private static BattleUnitSetup Walker(
        int column,
        int row,
        Direction orientation,
        UnitProfile? profile = null,
        Posture posture = Posture.Prone,
        int tu = 60,
        int energy = 100,
        UnitCondition condition = UnitCondition.ConsciousFit,
        string id = K) =>
        Member(id, Side.Player, column, row, orientation, profile ?? Crawler(), posture, condition, Fixed(tu, energy));

    /// <summary>Unité sans profil (elle ne voit rien) d'un autre camp ; cachée au Joueur sauf déclaration.</summary>
    private static BattleUnitSetup Other(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        UnitBody? body = null,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit) =>
        Member(
            id,
            side,
            column,
            row,
            orientation,
            null,
            posture,
            condition,
            Fixed(60, 100),
            body ?? posture switch { Posture.Standing => StandingBody, Posture.Kneeling => KneelingBody, _ => ProneBody });

    private static DeclaredKnowledge Declare(string unit) => new(Side.Player, Id(unit));

    private static BattleState Battle(TacticalMap map, IEnumerable<BattleUnitSetup> units, MovementRules? standing = null, params DeclaredKnowledge[] declared) =>
        Start(NewScenario(map, units, declared) with { MovementRules = standing ?? MovementRules.Initial });

    private static (int Tu, int Energy) Resource(BattleState state, string id = K)
    {
        UnitResources resources = Own(state, id).Resources!;
        return (resources.Tu, resources.Energy);
    }

    /// <summary>Observation textuelle, par réflexion, des unités des trois vues : sert à contrôler qu'une opération ne modifie rien.</summary>
    private static string Views(BattleState state) =>
        string.Join("|", Enum.GetValues<Side>().Select(side => BattleTestData.Observe(state.ViewOf(side).Units)));

    private static string PlayerView(BattleState state) => BattleTestData.Observe(state.ViewOf(Side.Player).Units);

    /// <summary>Toutes les cases de la carte, plus deux cases hors de la carte sauf <paramref name="inside"/>.</summary>
    private static IEnumerable<GridPosition> AllCells(int columns, int rows, bool inside = false) =>
        Enumerable.Range(0, rows).SelectMany(row => Enumerable.Range(0, columns).Select(column => At(column, row)))
            .Concat(inside ? [] : [At(-1, -1), At(columns, rows)]);

    private static readonly Dictionary<Direction, int> Angle = new()
    {
        [N] = 0,
        [NE] = 1,
        [E] = 2,
        [SE] = 3,
        [S] = 4,
        [SW] = 5,
        [W] = 6,
        [NW] = 7,
    };

    /// <summary>
    /// Coût d'un pas en reptation sur terrain normal, écrit à la main depuis la section 4 : k est l'écart entre l'orientation
    /// et la direction du pas, en huitièmes de tour, et r = min(k, 8 − k) ; r de 0 ou 1 (avant, avant-oblique) : 8 TU et 4
    /// d'énergie en orthogonal, 12 et 6 en diagonale ; r de 2 à 4 (latéral, arrière-oblique, arrière) : 10 et 5, 15 et 8. Un
    /// pas est diagonal selon sa direction dans la grille (angle impair), non selon r.
    /// </summary>
    private static (int Tu, int Energy) HandCost(Direction orientation, Direction step)
    {
        int k = (Angle[step] - Angle[orientation] + 8) % 8;
        int r = Math.Min(k, 8 - k);
        bool diagonal = Angle[step] % 2 == 1;
        return (r <= 1, diagonal) switch
        {
            (true, false) => (8, 4),
            (true, true) => (12, 6),
            (false, false) => (10, 5),
            (false, true) => (15, 8),
        };
    }

    /// <summary>
    /// Centre du volume couché ancré par la tête, calculé à la main : centre de la case de la tête, reculé de 750 mm le long
    /// de la face (composantes de la face écrites à la main ; 750/√2 par axe pour une face diagonale).
    /// </summary>
    private static (double X, double Y) HandBodyCenter(GridPosition head, Direction orientation)
    {
        double diagonal = 750.0 / Math.Sqrt(2.0);
        (double dx, double dy) = orientation switch
        {
            N => (0.0, -750.0),
            NE => (diagonal, -diagonal),
            E => (750.0, 0.0),
            SE => (diagonal, diagonal),
            S => (0.0, 750.0),
            SW => (-diagonal, diagonal),
            W => (-750.0, 0.0),
            _ => (-diagonal, -diagonal),
        };
        return ((1500.0 * head.Column) - dx, (1500.0 * head.Row) - dy);
    }

    private static void AssertCrawlerState(BattleState state, GridPosition cell, Direction orientation, int tu, int energy, string id = K)
    {
        KnownUnit unit = Own(state, id);
        Assert.Equal((cell, orientation, Posture.Prone, tu, energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
        Assert.Equal((600, 1800, 500), (unit.WidthMm, unit.DepthMm, unit.HeightMm));
    }

    private static string Costs(WalkResult walk) =>
        string.Join(" ", walk.Steps.Select(step => step.Outcome.Cost is StepCost cost ? $"{cost.Tu}/{cost.Energy}" : "-"));

    /// <summary>Zone et chemins de la bataille, égaux à ceux du noyau de MEC-0003 pour l'état de départ donné.</summary>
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

    // ================================================================================================
    // 1. Coûts directionnels : 8 orientations × 8 directions, terrains, zone et limites de ressources
    // ================================================================================================

    /// <summary>
    /// M9-C03, M9-C06, section 4 : depuis chacune des huit orientations, un pas vers chacun des huit voisins, sur carte
    /// ouverte, est un pas unique de cette direction, au coût écrit à la main (<see cref="HandCost"/>). L'ordre débite exactement ce
    /// coût, l'orientation et la posture sont inchangées, aucun pas ne tourne (<see cref="RotationSense.None"/>), l'aperçu annonce
    /// le même coût et la même orientation finale.
    /// </summary>
    [Theory]
    [InlineData(N)]
    [InlineData(NE)]
    [InlineData(E)]
    [InlineData(SE)]
    [InlineData(S)]
    [InlineData(SW)]
    [InlineData(W)]
    [InlineData(NW)]
    public void EveryStep_FromEveryOrientation_CostsByRelativeDirection_AndKeepsFacingAndPosture(Direction orientation)
    {
        BattleState state = Battle(Map(9, 9).Build(), [Walker(4, 4, orientation)]);
        Assert.Equal(LocomotionMode.Crawl, BattleRules.ComputeReachableZone(state, Id(K)).Mode);
        foreach (Direction step in Enum.GetValues<Direction>())
        {
            GridPosition destination = At(4, 4).Step(step);
            (int tu, int energy) = HandCost(orientation, step);
            string what = $"face {orientation}, pas {step}";

            WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), destination);
            Assert.True(preview.Accepted, $"{what} : {preview.Message}");
            Assert.Equal([step], preview.Path!.Steps);
            Assert.Equal((tu, energy, 60 - tu, 100 - energy, orientation), (preview.Path.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));

            WalkResult walk = Walk(state, K, destination);
            Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, $"{what} : {walk.Message}");
            Assert.Equal($"{tu}/{energy}", Costs(walk));
            Assert.Equal([RotationSense.None], walk.Order.Execution.Steps.Select(outcome => outcome.Rotation));
            AssertCrawlerState(walk.State, destination, orientation, 60 - tu, 100 - energy);
        }
    }

    /// <summary>
    /// Facteur de terrain et arrondis de MEC-0003 (Q3.7 à Q3.9, Q3.13) appliqués au barème de la reptation, écrits à la main :
    /// TU et énergie de chaque barème multipliés par le facteur de la case d'arrivée (arrondi supérieur), puis la diagonale
    /// (TU × 1,5 arrondi inférieur, énergie × 1,5 arrondie au supérieur). Par exemple, en terrain difficile (×1,5), un pas
    /// latéral diagonal : 10 → 15 TU, 5 → 8 d'énergie, puis 22 TU et 12 d'énergie. Seul le terrain de la case d'arrivée compte.
    /// </summary>
    [Theory]
    [InlineData("difficile", E, E, 12, 6)]
    [InlineData("difficile", E, NE, 18, 9)]
    [InlineData("difficile", E, N, 15, 8)]
    [InlineData("difficile", E, NW, 22, 12)]
    [InlineData("difficile", E, W, 15, 8)]
    [InlineData("difficile", NE, NE, 18, 9)]
    [InlineData("très difficile", E, E, 16, 8)]
    [InlineData("très difficile", E, NE, 24, 12)]
    [InlineData("très difficile", E, N, 20, 10)]
    [InlineData("très difficile", E, NW, 30, 15)]
    [InlineData("très difficile", E, W, 20, 10)]
    [InlineData("+25 %", E, E, 10, 5)]
    [InlineData("+25 %", E, NE, 15, 8)]
    [InlineData("+25 %", E, N, 13, 7)]
    [InlineData("+25 %", E, NW, 19, 11)]
    [InlineData("+25 %", E, W, 13, 7)]
    [InlineData("normal", NE, SE, 15, 8)]
    [InlineData("normal", NE, NE, 12, 6)]
    public void TerrainFactorAndRoundings_ApplyToTheDirectionalScale_OnTheArrivalCell(string terrain, Direction orientation, Direction step, int tu, int energy)
    {
        TerrainType type = terrain switch
        {
            "difficile" => TerrainType.Difficult,
            "très difficile" => TerrainType.VeryDifficult,
            "+25 %" => PlusQuarter,
            _ => TerrainType.Normal,
        };
        GridPosition start = At(3, 2);
        GridPosition destination = start.Step(step);
        BattleState state = Battle(Map(7, 5).SetTerrain(destination, type).Build(), [Walker(3, 2, orientation)]);

        WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), destination);
        Assert.True(preview.Accepted, preview.Message);
        Assert.Equal((tu, energy), (preview.Path!.Tu, preview.Path.Energy));
        Assert.Equal((60 - tu, 100 - energy, orientation), (preview.TuRemaining, preview.EnergyRemaining, preview.FinalOrientation!.Value));

        WalkResult walk = Walk(state, K, destination);
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, walk.Message);
        AssertCrawlerState(walk.State, destination, orientation, 60 - tu, 100 - energy);
    }

    /// <summary>
    /// Zone atteignable à la main, carte ouverte de 5 × 5 cases, tête en (2,2) : le volume de 1 800 mm doit tenir dans la carte,
    /// donc face à l'est les colonnes 1 à 4 (le corps déborde de 1 650 mm derrière la tête), face à l'ouest les colonnes 0 à 3, face
    /// au nord les lignes 0 à 3, face au sud les lignes 1 à 4 ; la case de départ n'en fait pas partie. Face à l'est, le coût
    /// de chemins écrit à la main (avant, arrière, latéral, obliques, combinaisons de deux pas).
    /// </summary>
    [Fact]
    public void Zone_OnAnOpenMap_IsTheBodyFitting_AndPathCostsAreHandWritten()
    {
        TacticalMap map = Map(5, 5).Build();
        foreach ((Direction orientation, int firstColumn, int lastColumn, int firstRow, int lastRow) in new[]
        {
            (E, 1, 4, 0, 4),
            (W, 0, 3, 0, 4),
            (N, 0, 4, 0, 3),
            (S, 0, 4, 1, 4),
        })
        {
            BattleState state = Battle(map, [Walker(2, 2, orientation, tu: 1000, energy: 1000)]);
            IEnumerable<GridPosition> expected = AllCells(5, 5, inside: true)
                .Where(cell => cell.Column >= firstColumn && cell.Column <= lastColumn && cell.Row >= firstRow && cell.Row <= lastRow && cell != At(2, 2));
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.Equal(LocomotionMode.Crawl, zone.Mode);
            Assert.True(expected.ToHashSet().SetEquals(zone.Cells), $"face {orientation} : zone {string.Join(" ", zone.Cells.OrderBy(cell => cell.Row).ThenBy(cell => cell.Column))}.");
        }

        BattleState east = Battle(map, [Walker(2, 2, E, tu: 1000, energy: 1000)]);
        ReachableZone eastZone = BattleRules.ComputeReachableZone(east, Id(K));
        var costs = new (GridPosition Cell, int Tu, int Energy)[]
        {
            (At(3, 2), 8, 4),
            (At(4, 2), 16, 8),
            (At(1, 2), 10, 5),
            (At(2, 1), 10, 5),
            (At(2, 0), 20, 10),
            (At(2, 4), 20, 10),
            (At(3, 1), 12, 6),
            (At(3, 3), 12, 6),
            (At(1, 1), 15, 8),
            (At(1, 3), 15, 8),
            (At(4, 1), 20, 10),
            (At(4, 3), 20, 10),
            (At(3, 0), 22, 11),
            (At(3, 4), 22, 11),
            (At(4, 0), 24, 12),
            (At(4, 4), 24, 12),
            (At(1, 0), 25, 13),
            (At(1, 4), 25, 13),
        };
        foreach ((GridPosition cell, int tu, int energy) in costs)
        {
            PlannedPath path = eastZone.PathTo(cell)!;
            Assert.True((tu, energy) == (path.Tu, path.Energy), $"{cell} : attendu {tu}/{energy}, obtenu {path.Tu}/{path.Energy}.");
        }
    }

    /// <summary>
    /// Limites de ressources (G3), zone écrite à la main depuis (2,2) face à l'est : avec 20 TU et 10 d'énergie, les treize cases
    /// de coût au plus 20 et 10 ; avec 19 TU, ou avec 9 d'énergie, les quatre cases de coût exactement 20 et 10 disparaissent ; un
    /// ordre juste (20 et 10) laisse 0 TU et 0 d'énergie ; un point de moins refuse l'ordre entier, sans rien changer.
    /// </summary>
    [Fact]
    public void ZoneLimits_AtExactAndInsufficientResources_AreHandWritten_AndRefusalIsAtomic()
    {
        TacticalMap map = Map(5, 5).Build();
        GridPosition[] limit = [At(4, 1), At(4, 3), At(2, 0), At(2, 4)];
        GridPosition[] cheaper =
        [
            At(1, 2), At(3, 2), At(4, 2),
            At(1, 1), At(2, 1), At(3, 1),
            At(1, 3), At(2, 3), At(3, 3),
        ];

        foreach ((int tu, int energy, bool includesLimit) in new[] { (20, 10, true), (19, 10, false), (20, 9, false), (1000, 1000, true) })
        {
            BattleState state = Battle(map, [Walker(2, 2, E, tu: tu, energy: energy)]);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            GridPosition[] must = includesLimit ? [.. cheaper, .. limit] : cheaper;
            Assert.True(must.All(zone.Cells.Contains), $"{tu}/{energy} : cases manquantes.");
            Assert.Equal(includesLimit, zone.Cells.Contains(At(2, 0)));
            if (tu == 20)
            {
                Assert.Equal(must.Length, zone.Cells.Count);
            }
        }

        BattleState exact = Battle(map, [Walker(2, 2, E, tu: 20, energy: 10)]);
        WalkResult spent = Walk(exact, K, At(2, 0));
        Assert.True(spent.Accepted && spent.Order!.Execution!.Completed);
        AssertCrawlerState(spent.State, At(2, 0), E, 0, 0);

        foreach ((int tu, int energy) in new[] { (19, 10), (20, 9) })
        {
            BattleState short1 = Battle(map, [Walker(2, 2, E, tu: tu, energy: energy)]);
            WalkResult refused = Walk(short1, K, At(2, 0));
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, refused.Refusal);
            Assert.Same(short1, refused.State);
            Assert.Equal((tu, energy), Resource(refused.State));
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, BattleRules.PreviewWalk(short1, Id(K), At(2, 0)).Refusal);
        }
    }

    // ================================================================================================
    // 2. Diagonales en L : passage retenu, jambes comprises
    // ================================================================================================

    /// <summary>
    /// M9-C03 : un pas diagonal se fait en L, par le centre d'une case intermédiaire ; le passage est choisi par la priorité N, E,
    /// S, W et figé à la planification. Face à l'est, tête en (3,2), carte de 7 × 5 : carte ouverte, NE par le nord, SE par l'est,
    /// NW par le nord, SW par le sud. Le volume entier doit passer : un bloc en (2,1) ne gêne pas la tête en (3,1), mais ses
    /// jambes ; le passage nord vers (4,1) est alors refusé et le moteur retient le passage est ; un bloc en (4,2) force le passage
    /// sud pour (4,3) ; quand les deux passages sont impraticables, le pas diagonal n'existe pas et le chemin passe ailleurs.
    /// </summary>
    [Fact]
    public void DiagonalSteps_AreInAnL_ThePassageIsKept_AndLegsCanBlockAPassage()
    {
        TacticalMap open = Map(7, 5).Build();
        BattleState state = Battle(open, [Walker(3, 2, E)]);
        foreach ((GridPosition destination, Direction step, Direction passage, GridPosition via) in new[]
        {
            (At(4, 1), NE, N, At(3, 1)),
            (At(4, 3), SE, E, At(4, 2)),
            (At(2, 1), NW, N, At(3, 1)),
            (At(2, 3), SW, S, At(3, 3)),
        })
        {
            WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), destination);
            Assert.Equal([step], preview.Path!.Steps);
            Assert.Equal([passage], preview.Passages.Select(item => item!.Value));
            Assert.Equal([At(3, 2), via, destination], preview.Route);
            WalkResult walk = Walk(state, K, destination);
            Assert.Equal([passage], walk.Steps.Select(item => item.Passage!.Value));
            AssertCrawlerState(walk.State, destination, E, 60 - HandCost(E, step).Tu, 100 - HandCost(E, step).Energy);
        }

        // Un bloc en (2,1) : la tête passerait en (3,1), mais les jambes y seraient sur le bloc ; le passage est refusé, l'est est retenu.
        BattleState legsBlockNorth = Battle(Map(7, 5).Block(At(2, 1)).Build(), [Walker(3, 2, E)]);
        WalkPreview viaEast = BattleRules.PreviewWalk(legsBlockNorth, Id(K), At(4, 1));
        Assert.True(viaEast.Accepted, viaEast.Message);
        Assert.Equal([NE], viaEast.Path!.Steps);
        Assert.Equal([E], viaEast.Passages.Select(item => item!.Value));
        Assert.Equal([At(3, 2), At(4, 2), At(4, 1)], viaEast.Route);
        Assert.Equal((12, 6), (viaEast.Path.Tu, viaEast.Path.Energy));
        Assert.Equal([E], Walk(legsBlockNorth, K, At(4, 1)).Steps.Select(item => item.Passage!.Value));

        // Un bloc en (4,2) : la tête ne passe pas par l'est ; vers (4,3) le passage sud est retenu.
        BattleState blockEast = Battle(Map(7, 5).Block(At(4, 2)).Build(), [Walker(3, 2, E)]);
        WalkPreview viaSouth = BattleRules.PreviewWalk(blockEast, Id(K), At(4, 3));
        Assert.Equal([SE], viaSouth.Path!.Steps);
        Assert.Equal([S], viaSouth.Passages.Select(item => item!.Value));
        Assert.Equal([At(3, 2), At(3, 3), At(4, 3)], viaSouth.Route);

        // Les deux passages impraticables (jambes sur (2,1), tête sur (4,2)) : aucun pas diagonal vers (4,1) ; le chemin, s'il existe, est un détour.
        BattleState pinched = Battle(Map(7, 5).Block(At(2, 1)).Block(At(4, 2)).Build(), [Walker(3, 2, E)]);
        ReachableZone zone = BattleRules.ComputeReachableZone(pinched, Id(K));
        Assert.True(zone.Accepted);
        if (zone.PathTo(At(4, 1)) is PlannedPath detour)
        {
            Assert.NotEqual(NE, detour.Steps[0]);
            Assert.True(detour.Tu > 12, $"détour de {detour.Tu} TU attendu.");
        }

        WalkPreview straight = BattleRules.PreviewWalk(pinched, Id(K), At(4, 1));
        Assert.False(straight.Accepted && straight.Path!.Steps.SequenceEqual([NE]), "Une diagonale en ligne droite n'est pas autorisée.");
    }

    // ================================================================================================
    // 3. Obstruction, contact, levée : perception inchangée, y compris par les jambes
    // ================================================================================================

    /// <summary>
    /// Obstruction par les jambes (M6-C12, M9-C05), pas latéral. K, couché face à l'est, tête en (4,2), jambes en (3,2), carte de
    /// 9 × 5 ; un garde caché, debout, en (3,3). L'ordre vers (4,3), que le Joueur croit libre, est accepté ; le pas vers le sud est
    /// refusé (volume) : la tête serait libre en (4,3), mais les jambes en (3,3) rencontrent le garde, qui est révélé par obstruction.
    /// Rien n'est débité (60 TU, 100 d'énergie), K ne bouge pas, garde sa face et sa posture. Le garde, connu, exclut désormais
    /// (4,3) de la zone ; aucun ordre refusé, aucune fin de phase, aucune marche d'un autre soldat ne lève la révélation ; le
    /// premier pas accepté de K la lève sans trace (« Garde » disparaît) ; aucune autre source ne le connaissait.
    /// </summary>
    [Fact]
    public void HiddenGuardUnderTheLegsOfASidestep_IsRevealedByObstruction_UntilTheNextAcceptedStep()
    {
        TacticalMap map = Map(9, 5).Build();
        BattleState state = Battle(map, [Walker(4, 2, E), Walker(8, 0, S, id: "P2", posture: Posture.Standing), Other("Garde", Side.Hostile, 3, 3, W)]);
        Assert.Equal("", Known(state));
        Assert.Contains(At(4, 3), BattleRules.ComputeReachableZone(state, Id(K)).Cells);

        WalkResult blocked = Walk(state, K, At(4, 3));

        HiddenKit.CheckRestitution(state, blocked);
        Assert.True(blocked.Accepted);
        Assert.Equal([S], blocked.Order!.Path!.Steps);
        Assert.Single(blocked.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, blocked.Steps[0].Outcome.Refusal);
        Assert.False(blocked.Order.Execution!.Completed);
        RevealedUnit revealed = Assert.Single(blocked.Steps[0].RevealedByObstruction);
        Assert.Equal("Garde", revealed.Unit.Id.Value);
        Assert.Null(revealed.Unit.Resources);
        Assert.Null(revealed.Unit.Profile);
        Assert.Equal("Garde[Obstruction]", Known(blocked.State));
        Assert.Null(blocked.Interruption);
        AssertCrawlerState(blocked.State, At(4, 2), E, 60, 100);

        // Le garde connu bloque désormais la planification, jambes comprises : (4,3) et (3,3) sortent de la zone.
        BattleState revealedState = blocked.State;
        ReachableZone zone = BattleRules.ComputeReachableZone(revealedState, Id(K));
        Assert.DoesNotContain(At(4, 3), zone.Cells);
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, Walk(revealedState, K, At(4, 3)).Refusal);

        // Ce qui ne lève pas la révélation : une marche d'un autre soldat, deux fins de phase.
        WalkResult other = Walk(revealedState, "P2", At(8, 1));
        Assert.True(other.Accepted && other.Order!.Execution!.Completed);
        Assert.Equal("Garde[Obstruction]", Known(other.State));
        BattleState turn3 = BattleRules.EndPlayerPhase(BattleRules.EndPlayerPhase(other.State).State).State;
        Assert.Equal((3, "Garde[Obstruction]"), (turn3.Turn, Known(turn3)));

        // Premier pas accepté de K, couché : la révélation disparaît sans trace.
        WalkResult step = Walk(turn3, K, At(5, 2));
        Assert.True(step.Accepted && step.Order!.Execution!.Completed);
        Assert.Equal(["Garde"], step.Steps[0].Disappeared.Select(id => id.Value));
        Assert.Equal("", Known(step.State));
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(step.State, Id("Garde")).Refusal);
        Assert.Equal(Posture.Prone, Own(step.State, K).Posture);
        Assert.Equal(E, Own(step.State, K).Orientation);
    }

    /// <summary>
    /// Obstruction par les jambes lors d'un recul. K, couché face à l'est, tête en (4,2), jambes en (3,2) ; un garde caché en
    /// (2,2), au bout des jambes à reculons. Le recul vers (3,2) est accepté à la planification ; le pas est refusé (les jambes
    /// iraient sur (2,2)) sans débit, le garde est révélé par obstruction ; K reste face à l'est et couché. Un ordre vers l'avant,
    /// en (5,2), est ensuite accepté et lève la révélation.
    /// </summary>
    [Fact]
    public void HiddenGuardBehindTheLegs_BlocksTheBackwardStep_AndIsRevealed()
    {
        TacticalMap map = Map(9, 5).Build();
        BattleState state = Battle(map, [Walker(4, 2, E), Other("Garde", Side.Hostile, 2, 2, E)]);

        WalkResult blocked = Walk(state, K, At(3, 2));

        HiddenKit.CheckRestitution(state, blocked);
        Assert.Equal([W], blocked.Order!.Path!.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, Assert.Single(blocked.Steps).Outcome.Refusal);
        Assert.Equal("Garde", Assert.Single(blocked.Steps[0].RevealedByObstruction).Unit.Id.Value);
        AssertCrawlerState(blocked.State, At(4, 2), E, 60, 100);
        Assert.Equal("Garde[Obstruction]", Known(blocked.State));

        WalkResult forward = Walk(blocked.State, K, At(5, 2));
        Assert.True(forward.Accepted && forward.Order!.Execution!.Completed);
        Assert.Equal("", Known(forward.State));
        AssertCrawlerState(forward.State, At(5, 2), E, 52, 96);
    }

    /// <summary>
    /// Pas déjà faits conservés, pas refusé non débité. K, face à l'est, tête en (1,2), ordre vers (6,2) (cinq pas, 40 TU et 20
    /// d'énergie annoncés) ; un garde caché en (4,2) arrête le troisième pas. Les deux premiers pas, acceptés (16 TU et 8
    /// d'énergie), conservent leurs effets : K est en (3,2), face à l'est, avec 44 TU et 92 d'énergie ; le pas refusé ne coûte
    /// rien. Le garde est connu par obstruction.
    /// </summary>
    [Fact]
    public void AGuardOnTheRoute_StopsTheOrder_PaidStepsAreKept_TheRefusedStepIsNotCharged()
    {
        TacticalMap map = Map(9, 5).Build();
        BattleState state = Battle(map, [Walker(1, 2, E), Other("Garde", Side.Hostile, 4, 2, W)]);
        WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), At(6, 2));
        Assert.Equal((40, 20, 20, 80), (preview.Path!.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining));

        WalkResult walk = Walk(state, K, At(6, 2));

        HiddenKit.CheckRestitution(state, walk);
        Assert.Equal(3, walk.Steps.Count);
        Assert.Equal(StepRefusal.None, walk.Steps[1].Outcome.Refusal);
        Assert.Equal(StepRefusal.VolumeCollision, walk.Steps[2].Outcome.Refusal);
        Assert.Equal([At(2, 2), At(3, 2)], walk.Order!.Execution!.Steps.Where(step => step.Accepted).Select(step => step.State.Position));
        AssertCrawlerState(walk.State, At(3, 2), E, 44, 92);
        Assert.Equal("Garde[Obstruction]", Known(walk.State));
        Assert.Null(walk.Interruption);
    }

    /// <summary>
    /// Contact au repos après un pas (M7-C07). Face à l'est, K a la tête et le dos exposés : un garde de 600 × 2 700 mm (colonne 6)
    /// dont le bord ouest est à 7 650 mm touche exactement la tête de K quand elle arrive en (5,2) (avant du volume à 1 500 × 5 + 150
    /// mm). Après le pas, le garde est connu par contact seul (la source de rencontre, transitoire, disparaît), sans rien débiter de
    /// plus que le pas ; K ramperait d'un pas en arrière pour rompre le contact : le garde cesse d'être connu. Même contact par
    /// les jambes : un garde de la même taille en (3,2), dont le bord est à 5 850 mm, touche K quand ses jambes y arrivent par un recul,
    /// de (6,2) vers (5,2).
    /// </summary>
    [Fact]
    public void ContactAtRest_AfterACrawlStep_IsKnownByContactOnly_AndEndsWhenNoLongerTouching()
    {
        TacticalMap map = Map(9, 5).Build();
        UnitBody longBody = new(600m, 2700m, 1800m);

        // Contact par la tête : garde en (6,2) face à l'est, du côté est de la tête.
        BattleState ahead = Battle(map, [Walker(4, 2, E), Other("Garde", Side.Hostile, 6, 2, E, longBody)]);
        Assert.Equal("", Known(ahead));
        WalkResult touch = Walk(ahead, K, At(5, 2));
        HiddenKit.CheckRestitution(ahead, touch);
        Assert.True(touch.Accepted && touch.Order!.Execution!.Completed);
        Assert.Equal("Garde[Contact]", Known(touch.State));
        KnownUnit contact = touch.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("Garde"));
        Assert.Equal([KnowledgeBasis.Contact], contact.Bases);
        AssertCrawlerState(touch.State, At(5, 2), E, 52, 96);

        WalkResult away = Walk(touch.State, K, At(4, 2));
        Assert.True(away.Accepted && away.Order!.Execution!.Completed);
        Assert.Equal("", Known(away.State));
        Assert.Equal(["Garde"], away.Steps[0].Disappeared.Select(id => id.Value));
        AssertCrawlerState(away.State, At(4, 2), E, 42, 91);

        // Contact par les jambes : garde en (3,2) ; K recule de (6,2) à (5,2), ses jambes (extrémité à 5 850 mm) touchent le bord est du garde.
        BattleState behind = Battle(map, [Walker(6, 2, E), Other("Garde", Side.Hostile, 3, 2, E, longBody)]);
        Assert.Equal("", Known(behind));
        WalkResult legs = Walk(behind, K, At(5, 2));
        HiddenKit.CheckRestitution(behind, legs);
        Assert.True(legs.Accepted && legs.Order!.Execution!.Completed);
        Assert.Equal([W], legs.Order.Path!.Steps);
        Assert.Equal("Garde[Contact]", Known(legs.State));
        AssertCrawlerState(legs.State, At(5, 2), E, 50, 95);
    }

    // ================================================================================================
    // 4. Découverte visuelle et interruption (M7-C08), perception inchangée
    // ================================================================================================

    /// <summary>
    /// M7-C08, M9-C08 : le champ de vision garde le cap pendant la reptation, la perception est recalculée après chaque pas.
    /// K (portée de vue 4 500 mm, champ 90°), couché face à l'est, tête en (1,2) ; un ennemi caché debout en (7,2). La distance du
    /// bord de l'ennemi à l'œil (au centre de la case de la tête) passe sous 4 500 mm à la tête en (4,2), au pas d'indice 2 de
    /// l'ordre vers (5,2) : l'ennemi est repéré, la marche s'interrompt avec un pas restant. Trois pas payés (24 TU et 12
    /// d'énergie), K en (4,2) face à l'est, couché ; le pas suivant n'est pas tenté ; l'oracle confirme chaque pas. L'ordre repris
    /// vers (5,2) va à son terme, sans nouvelle interruption.
    /// </summary>
    [Fact]
    public void NewEnemySighted_InterruptsTheCrawl_AfterTheStepThatSawIt_OrientationKept()
    {
        TacticalMap map = Map(9, 5).Build();
        UnitProfile eyes = Crawler(range: 4500);
        BattleState state = Battle(map, [Walker(1, 2, E, eyes), Other("H", Side.Hostile, 7, 2, W)]);
        var oracle = new ObservationOracle(map);
        AssertSides(oracle, state, player: "");

        WalkResult walk = Walk(state, K, At(5, 2));

        Assert.True(walk.Accepted);
        Assert.Equal(Enumerable.Repeat(E, 4), walk.Order!.Path!.Steps);
        Assert.Equal(3, walk.Steps.Count);
        Assert.Equal("8/4 8/4 8/4", Costs(walk));
        WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
        Assert.Equal(2, interruption.StepIndex);
        Assert.Equal(["H"], interruption.Enemies.Select(unit => unit.Value));
        Assert.Equal(["", "", "H"], walk.Steps.Select(step => Ids(step.Sighted)));
        Assert.Equal((true, false), (walk.Order.Execution!.Interrupted, walk.Order.Execution.Completed));
        Assert.Equal(
            "K : Marche interrompue après le pas 3 : ennemi repéré (H). Pas exécutés : 3 ; coût : 24 TU, 12 d'énergie. Pas 3 : H repérée (vue).",
            walk.Message);
        Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, K)));
        Assert.Equal(Enumerable.Repeat(E, 3), walk.Order.Execution.Steps.Select(step => step.State.Orientation));
        AssertCrawlerState(walk.State, At(4, 2), E, 36, 88);
        Assert.Equal("H[Sight]", Known(walk.State));

        WalkResult rest = Walk(walk.State, K, At(5, 2));
        Assert.True(rest.Accepted && rest.Order!.Execution!.Completed);
        Assert.Null(rest.Interruption);
        AssertCrawlerState(rest.State, At(5, 2), E, 28, 84);
    }

    /// <summary>
    /// Seule la découverte visuelle d'un ennemi conscient, avec des pas restants, interrompt : le corps d'un Hostile mort, repéré
    /// au même pas, n'interrompt pas ; l'ennemi découvert au tout dernier pas n'interrompt pas non plus (la destination est atteinte).
    /// </summary>
    [Fact]
    public void ADeadHostileSighted_DoesNotInterrupt_AndAnEnemySightedOnTheLastStep_DoesNot()
    {
        TacticalMap map = Map(9, 5).Build();
        UnitProfile eyes = Crawler(range: 4500);
        var oracle = new ObservationOracle(map);

        BattleState corpse = Battle(map, [Walker(1, 2, E, eyes), Other("C", Side.Hostile, 7, 2, W, posture: Posture.Prone, condition: UnitCondition.Dead)]);
        WalkResult passes = Walk(corpse, K, At(5, 2));
        Assert.True(passes.Accepted && passes.Order!.Execution!.Completed);
        Assert.Null(passes.Interruption);
        Assert.Contains("C", passes.Steps.SelectMany(step => step.Sighted).Select(unit => unit.Id.Value));
        Assert.All(passes.Steps, step => Assert.Empty(StepDifferences(oracle, corpse, step, K)));
        AssertCrawlerState(passes.State, At(5, 2), E, 28, 84);

        BattleState enemy = Battle(map, [Walker(1, 2, E, eyes), Other("H", Side.Hostile, 7, 2, W)]);
        WalkResult last = Walk(enemy, K, At(4, 2));
        Assert.True(last.Accepted && last.Order!.Execution!.Completed);
        Assert.Null(last.Interruption);
        Assert.Equal(["", "", "H"], last.Steps.Select(step => Ids(step.Sighted)));
        AssertCrawlerState(last.State, At(4, 2), E, 36, 88);
    }

    // ================================================================================================
    // 5. Refus : NoMovementRules, sélection, NotStanding ; refus atomiques en cours de chemin
    // ================================================================================================

    /// <summary>
    /// Arbitrage A1 du propriétaire (mandat LOT-1U v1.3), appliqué à la reptation : un scénario sans barème général de marche refuse
    /// la zone, l'ordre et l'aperçu de toute unité apte, couchée comprise, même quand son profil porte le barème de la reptation ;
    /// ce refus passe avant ceux de la sélection (unité inconnue). Chaque refus est sans débit, sans déplacement, sans révélation
    /// et sans modification de l'état ni des vues.
    /// </summary>
    [Fact]
    public void WithoutAScenarioScale_ACrawlerIsRefusedNoMovementRules_BeforeAnyOtherRefusal()
    {
        TacticalMap map = Map(7, 5).Build();
        BattleState state = Start(NewScenario(map, [Walker(3, 2, E), Other("Garde", Side.Hostile, 3, 3, W)]) with { MovementRules = null });
        Assert.NotNull(Own(state, K).Profile?.ProneCrawl);
        string views = Views(state);

        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
        Assert.Equal(BattleCommandRefusal.NoMovementRules, zone.Refusal);
        Assert.Empty(zone.Cells);
        Assert.Null(zone.Mode);

        foreach (string id in new[] { K, "inconnue", "Garde" })
        {
            WalkResult order = BattleRules.OrderWalk(state, Id(id), At(4, 2));
            Assert.Equal(BattleCommandRefusal.NoMovementRules, order.Refusal);
            Assert.Same(state, order.State);
            Assert.Empty(order.Steps);
            Assert.Null(order.Order);
            WalkPreview preview = BattleRules.PreviewWalk(state, Id(id), At(4, 2));
            Assert.Equal(BattleCommandRefusal.NoMovementRules, preview.Refusal);
            Assert.Null(preview.Path);
            Assert.Empty(preview.FinalCells);
            Assert.Null(preview.FinalBodyCenter);
        }

        Assert.Equal(views, Views(state));
        Assert.Equal("", Known(state));
        AssertCrawlerState(state, At(3, 2), E, 60, 100);
    }

    /// <summary>
    /// Refus conservés quand le scénario a un barème. Après les refus de sélection (unité inconnue, d'un autre camp, inapte), un
    /// couché dont le profil n'a pas de barème de reptation (<see cref="UnitProfile.ProneCrawl"/> absent), ou une unité sans profil,
    /// reste refusé <see cref="BattleCommandRefusal.NotStanding"/> pour la zone, l'ordre et l'aperçu ; de même un agenouillé sans
    /// barème de marche basse. Aucun refus ne débite ni ne modifie l'unité, ne révèle une unité cachée ou ne change une vue ; la
    /// même unité debout marche normalement.
    /// </summary>
    [Fact]
    public void ACrawlerWithoutAScale_StaysRefusedNotStanding_AndSelectionRefusalsComeFirst()
    {
        TacticalMap map = Map(7, 5).Build();
        BattleUnitSetup NoScale(Posture posture) => Walker(3, 2, E, StandingOnly(), posture);
        BattleUnitSetup bare = Member(K, Side.Player, 3, 2, E, null, Posture.Prone, UnitCondition.ConsciousFit, Fixed(60, 100), ProneBody);
        var cases = new (string Name, BattleUnitSetup Unit)[]
        {
            ("couché sans barème de reptation", NoScale(Posture.Prone)),
            ("agenouillé sans barème de marche basse", NoScale(Posture.Kneeling)),
            ("agenouillé, profil à barème de reptation seul", Walker(3, 2, E, Crawler(), Posture.Kneeling)),
            ("couché sans profil", bare),
        };
        foreach ((string name, BattleUnitSetup unit) in cases)
        {
            BattleState state = Battle(map, [unit, Other("Garde", Side.Hostile, 3, 3, W)]);
            string views = Views(state);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.Equal((BattleCommandRefusal.NotStanding, 0), (zone.Refusal, zone.Cells.Count));
            foreach (GridPosition destination in new[] { At(3, 2), At(4, 2), At(2, 2), At(9, 9) })
            {
                WalkResult walk = BattleRules.OrderWalk(state, Id(K), destination);
                Assert.True(walk.Refusal == BattleCommandRefusal.NotStanding, $"{name} → {destination} : {walk.Refusal}");
                Assert.Same(state, walk.State);
                Assert.Null(walk.Order);
                WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), destination);
                Assert.True(preview.Refusal == BattleCommandRefusal.NotStanding, $"{name} → {destination} : aperçu {preview.Refusal}");
                Assert.Null(preview.Path);
            }

            Assert.Equal(views, Views(state));
            Assert.Equal("", Known(state));
            Assert.Equal((60, 100), Resource(state));
        }

        // Les refus de sélection passent avant : unité inconnue, d'un autre camp, inapte (même couchée avec barème ou sans barème).
        BattleState selection = Battle(
            map,
            [Walker(3, 2, E), Walker(1, 0, E, StandingOnly(), condition: UnitCondition.ConsciousUnfit, id: "U"), Walker(1, 4, E, condition: UnitCondition.ConsciousUnfit, id: "V"), Other("H", Side.Hostile, 6, 4, N)],
            null,
            Declare("H"));
        foreach ((string id, BattleCommandRefusal refusal) in new[]
        {
            ("inconnue", BattleCommandRefusal.UnknownUnit),
            ("H", BattleCommandRefusal.NotOwnUnit),
            ("U", BattleCommandRefusal.UnitNotFit),
            ("V", BattleCommandRefusal.UnitNotFit),
        })
        {
            Assert.Equal(refusal, BattleRules.OrderWalk(selection, Id(id), At(4, 2)).Refusal);
            Assert.Equal(refusal, BattleRules.PreviewWalk(selection, Id(id), At(4, 2)).Refusal);
            Assert.Equal(refusal, BattleRules.ComputeReachableZone(selection, Id(id)).Refusal);
        }

        BattleState created = BattleRules.Create(NewScenario(map, [Walker(3, 2, E)]) with { MovementRules = MovementRules.Initial }).State!;
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.OrderWalk(created, Id(K), At(4, 2)).Refusal);

        // La même unité, debout, marche normalement : le profil sans barème n'est refusé que pour sa posture.
        BattleState standing = Battle(map, [Walker(3, 2, E, StandingOnly(), Posture.Standing)]);
        Assert.True(Walk(standing, K, At(4, 2)).Accepted);
    }

    /// <summary>
    /// Refus atomique en cours de chemin, par un coût que le Joueur ne connaît pas (voie d'essai A4 (g) de MEC-0003) : planifié sur
    /// une carte ouverte, un ordre de trois pas de 8 TU et 4 d'énergie est exécuté sur la même bataille dont la dernière case est en
    /// terrain très difficile (16 TU et 8 d'énergie). Avec 24 TU : les deux premiers pas, acceptés, conservent leurs effets (16 TU
    /// et 8 d'énergie, K en (3,2)) ; le troisième est refusé, « TU insuffisantes », sans rien débiter. Avec 12 d'énergie : de même,
    /// « énergie insuffisante ».
    /// </summary>
    [Fact]
    public void InsufficientResourcesInTheMiddleOfAPath_RefuseTheStepAtomically_PaidStepsAreKept()
    {
        TacticalMap open = Map(9, 3).Build();
        TacticalMap harsh = Map(9, 3).SetTerrain(At(4, 1), TerrainType.VeryDifficult).Build();
        foreach ((int tu, int energy, StepRefusal refusal, int tuLeft, int energyLeft) in new[]
        {
            (24, 100, StepRefusal.InsufficientTu, 8, 92),
            (100, 12, StepRefusal.InsufficientEnergy, 84, 4),
        })
        {
            BattleUnitSetup[] units = [Walker(1, 1, E, tu: tu, energy: energy)];
            BattleState planned = Battle(open, units);
            BattleState executed = Battle(harsh, units);
            WalkPreview preview = BattleRules.PreviewWalk(planned, Id(K), At(4, 1));
            Assert.Equal((24, 12), (preview.Path!.Tu, preview.Path.Energy));

            WalkResult walk = HiddenKit.ExecutedElsewhere(planned, executed, K, At(4, 1));

            Assert.True(walk.Accepted);
            Assert.Equal(3, walk.Steps.Count);
            Assert.Equal(refusal, walk.Steps[2].Outcome.Refusal);
            Assert.False(walk.Order!.Execution!.Completed);
            Assert.Equal([At(2, 1), At(3, 1)], walk.Order.Execution.Steps.Where(step => step.Accepted).Select(step => step.State.Position));
            AssertCrawlerState(walk.State, At(3, 1), E, tuLeft, energyLeft);
            Assert.Equal("", Known(walk.State));
            Assert.Empty(walk.Steps[2].RevealedByObstruction);
        }
    }

    // ================================================================================================
    // 6. Rotation et posture : actions distinctes, payantes, inchangées
    // ================================================================================================

    /// <summary>
    /// Rotations volontaires et changements de posture inchangés (M9-C03, M7-C03, M7-C04). Avec 3 TU par huitième de tour : K,
    /// couché face à l'est, pivote vers le nord (2 huitièmes, 6 TU), ou vers le sud-ouest (3 huitièmes, 9 TU), ou fait demi-tour
    /// (4 huitièmes, 12 TU) ; l'orientation change par la seule rotation, la reptation qui suit coûte son barème (avant 8 et 4)
    /// sans tourner. La rotation directe vers une case (<see cref="BattleRules.RotateToward"/>) est identique. Faute de TU, la rotation
    /// est refusée sans rien débiter. Se relever coûte 8 TU, s'agenouiller 4 TU ; chaque posture a son mode de déplacement.
    /// </summary>
    [Fact]
    public void RotationsAndPostureChanges_AreSeparatePaidActions_WhileCrawlNeverTurnsTheBody()
    {
        BattleState state = Battle(Map(9, 9).Build(), [Walker(4, 4, E, AllModes())]);

        UnitActionResult north = Turn(state, K, N);
        Assert.Equal(new StepCost(6, 0), north.Cost);
        AssertCrawlerState(north.State, At(4, 4), N, 54, 100);
        WalkResult forward = Walk(north.State, K, At(4, 3));
        Assert.Equal("8/4", Costs(forward));
        AssertCrawlerState(forward.State, At(4, 3), N, 46, 96);

        UnitActionResult southWest = Turn(state, K, SW);
        Assert.Equal(new StepCost(9, 0), southWest.Cost);
        AssertCrawlerState(southWest.State, At(4, 4), SW, 51, 100);
        UnitActionResult half = Turn(state, K, W);
        Assert.Equal(new StepCost(12, 0), half.Cost);

        UnitActionResult toward = Toward(state, K, At(4, 0));
        Assert.Equal(new StepCost(6, 0), toward.Cost);
        AssertCrawlerState(toward.State, At(4, 4), N, 54, 100);
        Assert.Equal(ActionRefusal.Unchanged, Toward(state, K, At(4, 4)).ActionRefusal);

        BattleState poor = Battle(Map(9, 9).Build(), [Walker(4, 4, E, AllModes(), tu: 5)]);
        UnitActionResult refused = Turn(poor, K, N);
        Assert.Equal(ActionRefusal.InsufficientTu, refused.ActionRefusal);
        Assert.Same(poor, refused.State);

        UnitActionResult kneel = Adopt(state, K, Posture.Kneeling);
        Assert.Equal(new StepCost(4, 0), kneel.Cost);
        Assert.Equal((Posture.Kneeling, E, 56), (Own(kneel.State, K).Posture, Own(kneel.State, K).Orientation, Resource(kneel.State).Tu));
        UnitActionResult stand = Adopt(state, K, Posture.Standing);
        Assert.Equal(new StepCost(8, 0), stand.Cost);
        Assert.Equal(Posture.Standing, Own(stand.State, K).Posture);

        // Le même soldat marche selon sa posture : debout 4 et 2, à genou 6 et 3 (et il tourne vers le pas), couché 8 et 4 (face inchangée).
        WalkResult standing = Walk(stand.State, K, At(4, 3));
        Assert.Equal("4/2", Costs(standing));
        Assert.Equal((Posture.Standing, N), (Own(standing.State, K).Posture, Own(standing.State, K).Orientation));
        WalkResult kneeling = Walk(kneel.State, K, At(4, 3));
        Assert.Equal("6/3", Costs(kneeling));
        Assert.Equal((Posture.Kneeling, N), (Own(kneeling.State, K).Posture, Own(kneeling.State, K).Orientation));
        WalkResult crawling = Walk(state, K, At(4, 3));
        Assert.Equal("10/5", Costs(crawling));
        AssertCrawlerState(crawling.State, At(4, 3), E, 50, 95);
    }

    // ================================================================================================
    // 7. Corps traversables et unités connues
    // ================================================================================================

    /// <summary>
    /// ARB-B étendue (M9-C04) : les corps morts ou inconscients, connus, ne bloquent ni le trajet ni la destination ; aucune case
    /// n'est réservée. Carte d'une ligne de 9 cases ; K, couché face à l'est, tête en (1,0) ; un Hostile mort couché en (3,0), un
    /// Neutre inconscient couché en (5,0) (tous deux déclarés connus). Les cases des corps sont dans la zone, l'ordre vers (7,0)
    /// traverse les deux corps, six pas de 8 TU et 4 d'énergie, sans pas refusé ni révélation ; K peut s'arrêter sur la case d'un corps.
    /// Un garde conscient connu en (3,0) ferme la ligne : la zone se réduit à (2,0), puisque (3,0) et au-delà sont exclus.
    /// </summary>
    [Fact]
    public void DeadAndUnconsciousBodies_AreCrossedAndCanBeStoodOn_ButAKnownGuardBlocks()
    {
        TacticalMap line = Map(9, 1).Build();
        BattleState state = Battle(
            line,
            [
                Walker(1, 0, E),
                Other("Mort", Side.Hostile, 3, 0, E, posture: Posture.Prone, condition: UnitCondition.Dead),
                Other("Inerte", Side.Neutral, 5, 0, E, posture: Posture.Prone, condition: UnitCondition.Unconscious),
            ],
            null,
            Declare("Mort"),
            Declare("Inerte"));
        Assert.Equal("Inerte[Declared] Mort[Declared]", Known(state));
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
        Assert.True(new[] { At(2, 0), At(3, 0), At(4, 0), At(5, 0), At(6, 0), At(7, 0), At(8, 0) }.ToHashSet().SetEquals(zone.Cells));

        WalkPreview preview = BattleRules.PreviewWalk(state, Id(K), At(7, 0));
        Assert.Equal((48, 24, 12, 76), (preview.Path!.Tu, preview.Path.Energy, preview.TuRemaining, preview.EnergyRemaining));
        WalkResult through = Walk(state, K, At(7, 0));
        HiddenKit.CheckRestitution(state, through);
        Assert.True(through.Accepted && through.Order!.Execution!.Completed);
        Assert.All(through.Steps, step => Assert.True(step.Outcome.Accepted));
        Assert.All(through.Steps, step => Assert.Empty(step.RevealedByObstruction));
        AssertCrawlerState(through.State, At(7, 0), E, 12, 76);

        WalkResult onBody = Walk(state, K, At(3, 0));
        Assert.True(onBody.Accepted && onBody.Order!.Execution!.Completed);
        AssertCrawlerState(onBody.State, At(3, 0), E, 44, 92);

        // Arrêté sur le corps, K le touche : connu aussi par contact (M7-C07), sans que le corps bloque rien.
        Assert.Equal("Inerte[Declared] Mort[Declared,Contact]", Known(onBody.State));

        BattleState guarded = Battle(line, [Walker(1, 0, E), Other("Garde", Side.Hostile, 3, 0, W)], null, Declare("Garde"));
        ReachableZone closed = BattleRules.ComputeReachableZone(guarded, Id(K));
        Assert.Equal([At(2, 0)], closed.Cells);
    }

    /// <summary>
    /// Les unités conscientes connues bloquent selon leurs volumes réels, jambes comprises (M9-C04, M7-C10) : carte de 9 × 7, K couché
    /// face à l'est, tête en (4,2) ; un garde connu debout (600 × 600 mm) en (3,3), qui occupe de 4 200 à 4 800 mm selon x comme selon y.
    /// À la main : le volume de K en (c, l) chevauche le garde pour 1 500·c − 1 650 &lt; 4 800 et 1 500·c + 150 &gt; 4 200, soit c = 3 ou 4,
    /// et pour 1 500·l ± 300 chevauchant 4 200 à 4 800, soit l = 3. Seules (3,3) et (4,3) sortent de la zone par rapport à la même
    /// carte sans le garde.
    /// </summary>
    [Fact]
    public void AKnownGuardExcludesExactlyTheCellsWhereTheWholeBodyWouldOverlapIt()
    {
        TacticalMap map = Map(9, 7).Build();
        BattleState free = Battle(map, [Walker(4, 2, E)]);
        BattleState guarded = Battle(map, [Walker(4, 2, E), Other("Garde", Side.Hostile, 3, 3, W)], null, Declare("Garde"));
        HashSet<GridPosition> without = BattleRules.ComputeReachableZone(free, Id(K)).Cells.ToHashSet();
        HashSet<GridPosition> with = BattleRules.ComputeReachableZone(guarded, Id(K)).Cells.ToHashSet();

        Assert.True(without.Contains(At(3, 3)) && without.Contains(At(4, 3)));
        Assert.True(without.Except(with).ToHashSet().SetEquals([At(3, 3), At(4, 3)]), $"cases exclues : {string.Join(" ", without.Except(with))}.");
        Assert.Empty(with.Except(without));
    }

    // ================================================================================================
    // 8. Aperçu = exécution
    // ================================================================================================

    /// <summary>
    /// Concordance de l'aperçu et de l'ordre pour chaque destination d'un état (y compris hors zone, hors de la carte, sur la case de
    /// départ) : l'aperçu ne modifie rien et se répète ; mêmes refus ; chemin, coût, passages, cases égaux ; mode reptation, posture
    /// couchée, orientation finale égale à celle de départ ; centre du volume final et cases (tête puis jambes) calculés à la main ;
    /// pour un ordre mené à son terme, ressources, position, orientation et volume réels égaux à l'aperçu ; pour un ordre interrompu
    /// ou arrêté, les pas exécutés sont le début de l'aperçu, qui décrit l'ordre entier.
    /// </summary>
    private static void AssertPreviewMatchesOrder(BattleState state, IEnumerable<GridPosition> destinations, string what, string id = K)
    {
        KnownUnit start = Own(state, id);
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
            if (!walk.Accepted)
            {
                Assert.False(preview.Accepted);
                Assert.Null(preview.Path);
                Assert.Empty(preview.Passages);
                Assert.Empty(preview.FinalCells);
                Assert.Null(preview.FinalBodyCenter);
                Assert.Null(preview.FinalOrientation);
                continue;
            }

            PlannedPath planned = walk.Order!.Path!;
            Assert.Equal((LocomotionMode.Crawl, Posture.Prone, start.Orientation), (preview.Mode, preview.Posture, preview.FinalOrientation));
            Assert.True(planned.Steps.SequenceEqual(preview.Path!.Steps) && planned.Tu == preview.Path.Tu && planned.Energy == preview.Path.Energy, $"{context} : chemin ou coût différents.");
            Assert.Equal((tu - planned.Tu, energy - planned.Energy), (preview.TuRemaining, preview.EnergyRemaining));
            Assert.True(preview.Route[0] == start.Position && preview.Route[^1] == destination, $"{context} : Route {string.Join(",", preview.Route)}.");
            Assert.True(preview.Cells.Count == planned.Steps.Count && preview.Cells[^1] == destination, $"{context} : Cells {string.Join(",", preview.Cells)}.");
            Assert.Equal(planned.Steps.Count, preview.Passages.Count);

            (double x, double y) = HandBodyCenter(destination, start.Orientation);
            Assert.Equal(x, preview.FinalBodyCenter!.Value.XMm, 6);
            Assert.Equal(y, preview.FinalBodyCenter.Value.YMm, 6);
            Assert.Equal(2, preview.FinalCells.Count);
            Assert.Equal(destination, preview.FinalCells[0]);
            (int columns, int rows) = start.Orientation.Offset();
            Assert.Equal(At(destination.Column - columns, destination.Row - rows), preview.FinalCells[1]);

            Direction?[] executed = walk.Order.Execution!.Steps.Where(step => step.Accepted).Select(step => step.Passage).ToArray();
            Assert.Equal(executed, preview.Passages.Take(executed.Length).ToArray());
            Assert.Equal(planned.Steps.Take(executed.Length), walk.Order.Execution.Steps.Where(step => step.Accepted).Select(step => step.Direction));
            KnownUnit after = Own(walk.State, id);
            Assert.Equal((Posture.Prone, start.Orientation), (after.Posture, after.Orientation));
            if (walk.Order.Execution.Completed && walk.Interruption is null)
            {
                Assert.Equal((destination, preview.TuRemaining, preview.EnergyRemaining), (after.Position, after.Resources!.Tu, after.Resources.Energy));
                Assert.Equal(preview.FinalCells, BattleRules.UnitCells(after));
                GroundPoint center = BattleRules.BodyCenter(after, 1500);
                Assert.Equal(preview.FinalBodyCenter.Value.XMm, center.XMm, 6);
                Assert.Equal(preview.FinalBodyCenter.Value.YMm, center.YMm, 6);
            }
            else
            {
                Assert.True(walk.Steps.Count < planned.Steps.Count || !walk.Order.Execution.Completed, $"{context} : ordre incomplet attendu.");
            }
        }
    }

    /// <summary>
    /// §9 « l'aperçu est identique à l'exécution » sur plusieurs destinations et plusieurs états : face à l'est, au nord-est et au
    /// sud-ouest (obliques), ressources justes, terrains difficiles, murs et blocs, unité connue sur le trajet, unité cachée sur le
    /// trajet (obstruction non anticipée), découverte en route (interruption non anticipée).
    /// </summary>
    [Fact]
    public void Preview_IsTheExecutedPlan_OnManyDestinations_AndManyStates()
    {
        TacticalMap open = Map(7, 5).Build();
        AssertPreviewMatchesOrder(Battle(open, [Walker(3, 2, E)]), AllCells(7, 5), "face E");
        AssertPreviewMatchesOrder(Battle(open, [Walker(3, 2, E, tu: 24, energy: 12)]), AllCells(7, 5), "face E, 24/12");
        AssertPreviewMatchesOrder(Battle(open, [Walker(3, 2, N, tu: 40, energy: 20)]), AllCells(7, 5), "face N, 40/20");
        AssertPreviewMatchesOrder(Battle(open, [Walker(3, 2, NE, tu: 40, energy: 20)]), AllCells(7, 5), "face NE, 40/20");
        AssertPreviewMatchesOrder(Battle(open, [Walker(3, 2, SW, tu: 40, energy: 20)]), AllCells(7, 5), "face SW, 40/20");

        TacticalMap rough = Map(7, 5)
            .SetTerrain(At(4, 2), TerrainType.Difficult)
            .SetTerrain(At(2, 1), TerrainType.VeryDifficult)
            .SetTerrain(At(3, 3), PlusQuarter)
            .Block(At(5, 3))
            .AddWall(At(5, 2), Direction.S, WallType.Standard)
            .AddWall(At(1, 1), Direction.E, WallType.Standard)
            .Build();
        AssertPreviewMatchesOrder(Battle(rough, [Walker(3, 2, N, tu: 45, energy: 25)]), AllCells(7, 5), "terrains, murs, bloc, face N");
        AssertPreviewMatchesOrder(Battle(rough, [Walker(3, 2, E, tu: 45, energy: 25)]), AllCells(7, 5), "terrains, murs, bloc, face E");

        AssertPreviewMatchesOrder(
            Battle(open, [Walker(1, 2, E, tu: 40, energy: 20), Other("Garde", Side.Hostile, 3, 2, W)], null, Declare("Garde")), AllCells(7, 5), "garde connu");
        AssertPreviewMatchesOrder(
            Battle(open, [Walker(1, 2, E, tu: 40, energy: 20), Other("Garde", Side.Hostile, 3, 2, W)]), AllCells(7, 5), "garde caché");
        AssertPreviewMatchesOrder(
            Battle(open, [Walker(1, 2, E, Crawler(range: 4500), tu: 40, energy: 20), Other("H", Side.Hostile, 6, 2, W)]), AllCells(7, 5), "découverte");
    }

    /// <summary>
    /// L'aperçu n'anticipe rien et ne révèle rien : le garde caché sur le trajet est traversé par l'aperçu, qui ne le connaît pas, et
    /// reste inconnu ; l'ordre réel le révèle ensuite et l'aperçu suivant, qui le connaît, contourne la case ; la découverte en route
    /// n'est pas anticipée (le chemin et le coût entiers sont montrés) ; l'aperçu de la zone est celui de <see cref="BattleRules.PreviewWalk"/>.
    /// </summary>
    [Fact]
    public void Preview_AnticipatesNeitherObstructionNorDiscovery_AndZonePreviewsAreThoseOfPreviewWalk()
    {
        TacticalMap map = Map(9, 5).Build();
        BattleState state = Battle(map, [Walker(1, 2, E), Other("Garde", Side.Hostile, 4, 2, W)]);
        string before = Views(state);
        WalkPreview through = BattleRules.PreviewWalk(state, Id(K), At(6, 2));
        Assert.True(through.Accepted);
        Assert.Equal(Enumerable.Repeat(E, 5), through.Path!.Steps);
        Assert.Equal((40, 20, 20, 80), (through.Path.Tu, through.Path.Energy, through.TuRemaining, through.EnergyRemaining));
        Assert.Equal(before, Views(state));
        Assert.Equal("", Known(state));

        WalkResult blocked = Walk(state, K, At(6, 2));
        WalkPreview around = BattleRules.PreviewWalk(blocked.State, Id(K), At(6, 2));
        Assert.True(around.Accepted, around.Message);
        Assert.NotEqual(through.Path.Steps, around.Path!.Steps);
        Assert.Equal(At(3, 2), around.Route[0]);
        Assert.True(around.Path.Tu > 24, $"le détour (depuis (3,2)) doit coûter plus que les trois pas droits de 24 TU : {around.Path.Tu}.");
        Assert.DoesNotContain(At(4, 2), around.Cells);

        BattleState watcher = Battle(map, [Walker(1, 2, E, Crawler(range: 4500)), Other("H", Side.Hostile, 7, 2, W)]);
        WalkPreview full = BattleRules.PreviewWalk(watcher, Id(K), At(5, 2));
        Assert.Equal(Enumerable.Repeat(E, 4), full.Path!.Steps);
        Assert.Equal((32, 16, 28, 84), (full.Path.Tu, full.Path.Energy, full.TuRemaining, full.EnergyRemaining));
        Assert.DoesNotContain("H", full.Message);
        Assert.Equal("", Known(watcher));

        ReachableZone zone = BattleRules.ComputeReachableZone(watcher, Id(K));
        Assert.Equal(LocomotionMode.Crawl, zone.Mode);
        foreach (GridPosition cell in zone.Cells)
        {
            WalkPreview fromZone = zone.PreviewTo(cell);
            WalkPreview direct = BattleRules.PreviewWalk(watcher, Id(K), cell);
            Assert.Equal(BattleTestData.Observe(direct), BattleTestData.Observe(fromZone));
        }

        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, zone.PreviewTo(At(1000, 1000)).Refusal);
    }

    // ================================================================================================
    // 9. Non-fuite : tests jumeaux
    // ================================================================================================

    /// <summary>
    /// Non-fuite (M6-C16, M7-C10) : des états qui ne diffèrent que par une unité cachée au Joueur (absente, ou présente sous divers
    /// camps, postures, orientations, emprises, y compris sur le trajet, sous les jambes ou à portée de contact) donnent des vues
    /// du Joueur égales, des zones et des chemins égaux, des aperçus égaux (observés par réflexion sur toute leur surface publique,
    /// messages compris) pour toutes les destinations ; pour des unités cachées qui ne touchent aucun trajet, les ordres ont aussi
    /// des résultats égaux (pas, vues, message, interruption).
    /// </summary>
    [Fact]
    public void HiddenUnits_NeverLeak_ThroughPreviewsZonesOrOrders_OfACrawler()
    {
        TacticalMap map = Map(7, 5).Build();
        var onPath = new (string Name, BattleUnitSetup? Hidden)[]
        {
            ("aucune", null),
            ("hostile sur le trajet", Other("X", Side.Hostile, 3, 2, W)),
            ("neutre agenouillé sur le trajet", Other("X", Side.Neutral, 3, 2, E, posture: Posture.Kneeling)),
            ("hostile couché sous les jambes", Other("X", Side.Hostile, 2, 2, S, posture: Posture.Prone)),
            ("hostile à large emprise", Other("X", Side.Hostile, 4, 2, N, new UnitBody(1500m, 600m, 1800m))),
            ("hostile au contact (volume de 2 700 mm)", Other("X", Side.Hostile, 3, 3, E, new UnitBody(600m, 2700m, 1800m))),
            ("hostile dans un coin", Other("X", Side.Hostile, 6, 4, N)),
            ("hostile avec profil", Member("X", Side.Hostile, 4, 3, N, Custom(rangeMm: 18000))),
        };
        var all = new List<(string Name, BattleState State)>();
        foreach ((string name, BattleUnitSetup? hidden) in onPath)
        {
            BattleUnitSetup[] units = hidden is null ? [Walker(1, 2, E, tu: 40, energy: 20)] : [Walker(1, 2, E, tu: 40, energy: 20), hidden];
            all.Add((name, Battle(map, units)));
        }

        BattleState reference = all[0].State;
        string playerView = PlayerView(reference);
        ReachableZone expectedZone = BattleRules.ComputeReachableZone(reference, Id(K));
        foreach ((string name, BattleState state) in all)
        {
            Assert.True(playerView == PlayerView(state), $"{name} : la vue du Joueur diffère.");
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(K));
            Assert.Equal(expectedZone.Cells, zone.Cells);
            Assert.Equal(expectedZone.Mode, zone.Mode);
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

        // Ordres : unités cachées qui ne touchent aucun volume de K le long d'un trajet des colonnes 1 à 5, lignes 0 à 3.
        var offPath = new (string Name, BattleUnitSetup? Hidden)[]
        {
            ("aucune", null),
            ("hostile dans un coin", Other("X", Side.Hostile, 6, 4, N)),
            ("neutre couché au coin", Other("X", Side.Neutral, 6, 4, S, posture: Posture.Prone)),
            ("hostile agenouillé", Other("X", Side.Hostile, 5, 4, W, posture: Posture.Kneeling)),
        };
        BattleState baseline = Battle(map, [Walker(1, 2, E, tu: 40, energy: 20)]);
        foreach ((string name, BattleUnitSetup? hidden) in offPath)
        {
            BattleState state = hidden is null ? baseline : Battle(map, [Walker(1, 2, E, tu: 40, energy: 20), hidden]);
            foreach (GridPosition destination in AllCells(7, 5, inside: true).Where(cell => cell.Column <= 5 && cell.Row <= 3))
            {
                WalkResult expected = Walk(baseline, K, destination);
                WalkResult actual = Walk(state, K, destination);
                string context = $"{name} → {destination}";
                Assert.True(expected.Refusal == actual.Refusal, context);
                Assert.True(BattleTestData.Observe(expected.Steps) == BattleTestData.Observe(actual.Steps), $"{context} : pas différents.");
                Assert.True(BattleTestData.Observe(expected.Order) == BattleTestData.Observe(actual.Order), $"{context} : ordre différent.");
                Assert.True(expected.Message == actual.Message, $"{context} : message différent.");
                Assert.True(PlayerView(expected.State) == PlayerView(actual.State), $"{context} : vue différente.");
                Assert.Null(actual.Interruption);
            }
        }
    }

    /// <summary>
    /// Non-fuite des refus : un refus de destination ne dépend pas de ce qui est caché. Avec un garde caché sous les jambes d'une
    /// destination, les ordres refusés (hors zone : faute de TU, sur un bloc, hors de la carte) et leurs aperçus ont le message
    /// et l'état de l'ordre sans garde ; K a 8 TU et 4 d'énergie, de quoi payer un seul pas avant. Un ordre accepté, d'un pas, a
    /// des résultats égaux dans les deux états.
    /// </summary>
    [Fact]
    public void ARefusedOrder_NeverRevealsAHiddenGuardUnderTheLegsOfTheDestination()
    {
        TacticalMap map = Map(9, 5).Block(At(8, 3)).Build();
        BattleState state = Battle(map, [Walker(4, 2, E, tu: 8, energy: 4), Other("Garde", Side.Hostile, 3, 3, W)]);
        BattleState reference = Battle(map, [Walker(4, 2, E, tu: 8, energy: 4)]);
        foreach (GridPosition destination in new[] { At(4, 3), At(8, 3), At(6, 2), At(9, 9), At(-1, 2), At(4, 2) })
        {
            WalkResult order = BattleRules.OrderWalk(state, Id(K), destination);
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, order.Refusal);
            Assert.Equal(BattleRules.OrderWalk(reference, Id(K), destination).Message, order.Message);
            Assert.Same(state, order.State);
            Assert.Equal(BattleTestData.Observe(BattleRules.PreviewWalk(reference, Id(K), destination)), BattleTestData.Observe(BattleRules.PreviewWalk(state, Id(K), destination)));
        }

        WalkResult step = Walk(state, K, At(5, 2));
        WalkResult expected = Walk(reference, K, At(5, 2));
        Assert.True(step.Accepted && expected.Accepted);
        Assert.Equal(BattleTestData.Observe(expected.Steps), BattleTestData.Observe(step.Steps));
        Assert.Equal(expected.Message, step.Message);
        Assert.Equal("", Known(step.State));
        AssertCrawlerState(step.State, At(5, 2), E, 0, 0);
        Assert.Equal("", Known(state));
        AssertCrawlerState(state, At(4, 2), E, 8, 4);
    }

    // ================================================================================================
    // 10. Non-régression : marche debout et marche basse inchangées
    // ================================================================================================

    /// <summary>
    /// Sur les mêmes cartes, les zones, les chemins et les exécutions d'une unité debout et d'une unité agenouillée sont ceux du
    /// noyau de MEC-0003 (barème de scénario pour la marche, barème du profil, 6 TU et 3 d'énergie, pour la marche basse),
    /// que le profil porte ou non un barème de reptation : l'ajout de la reptation ne change rien à ces modes. Chaque pas oriente
    /// l'unité vers sa direction (orientation automatique, Q4.17), la posture ne change pas.
    /// </summary>
    [Theory]
    [InlineData("ouverte")]
    [InlineData("terrains, murs, blocs")]
    public void StandingAndKneelingWalks_AreUnchanged_WhateverTheProfileHoldsForCrawling(string name)
    {
        TacticalMap map = name == "ouverte"
            ? Map(5, 5).Build()
            : Map(5, 5).SetTerrain(At(3, 2), TerrainType.Difficult).SetTerrain(At(2, 1), TerrainType.VeryDifficult).SetTerrain(At(1, 2), PlusQuarter)
                .Block(At(4, 3)).Block(At(2, 3)).AddWall(At(2, 2), Direction.E, WallType.Standard).AddWall(At(1, 2), Direction.N, WallType.Standard).Build();
        foreach (Direction orientation in new[] { N, E, SW })
        {
            foreach ((Posture posture, MovementRules rules, UnitBody body) in new[]
            {
                (Posture.Standing, MovementRules.Initial, StandingBody),
                (Posture.Kneeling, LowRules, KneelingBody),
            })
            {
                var model = new MovementModel(map, rules, body, null);
                UnitState start = model.CreateState(At(2, 2), orientation, 60, 100);
                foreach ((UnitProfile profile, bool executed) in new[] { (AllModes(), true), (AllModes() with { ProneCrawl = null }, false) })
                {
                    BattleState battle = Battle(map, [Walker(2, 2, orientation, profile, posture)]);
                    string what = $"{name}, {posture}, face {orientation}, crawl {profile.ProneCrawl is not null}";
                    AssertZoneAndPaths(model, start, battle, what);
                    Reachability expected = model.ComputeReachability(start);
                    foreach (GridPosition destination in executed ? expected.Zone : [])
                    {
                        WalkResult walk = Walk(battle, K, destination);
                        expected.TryGetPath(destination, out PlannedPath? path);
                        PathOutcome reference = model.ExecutePath(start, path!.Steps);
                        Assert.True(walk.Accepted, $"{what} → {destination} : {walk.Message}");
                        Assert.Equal(reference.FinalState, walk.Order!.FinalState);
                        KnownUnit unit = Own(walk.State, K);
                        Assert.Equal(
                            (reference.FinalState.Position, reference.FinalState.Orientation, reference.FinalState.Tu, reference.FinalState.Energy, posture),
                            (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy, unit.Posture));
                    }
                }
            }
        }
    }

    /// <summary>
    /// Valeurs écrites à la main des modes inchangés, sur une même carte ouverte, tête ou centre en (2,2) face au nord : debout, un
    /// pas à l'est coûte 4 TU et 2 d'énergie et tourne l'unité vers l'est, une diagonale 6 et 3 ; agenouillé, 6 et 3, 9 et 5 ; couché,
    /// le même pas à l'est coûte 10 et 5 (latéral) et ne tourne pas, la diagonale avant 12 et 6. Les mêmes messages d'aperçu : « marche
    /// (debout) », « marche basse (agenouillée) », « reptation (couchée) ».
    /// </summary>
    [Fact]
    public void TheThreeModes_OnTheSameMap_HaveTheirOwnScaleAndLabel()
    {
        TacticalMap map = Map(5, 5).Build();
        foreach ((Posture posture, string label, int orthogonalTu, int orthogonalEnergy, int diagonalTu, int diagonalEnergy, Direction finalFace) in new[]
        {
            (Posture.Standing, "marche (debout)", 4, 2, 6, 3, E),
            (Posture.Kneeling, "marche basse (agenouillée)", 6, 3, 9, 5, E),
            (Posture.Prone, "reptation (couchée)", 10, 5, 12, 6, N),
        })
        {
            BattleState state = Battle(map, [Walker(2, 2, N, AllModes(), posture)]);
            WalkPreview east = BattleRules.PreviewWalk(state, Id(K), At(3, 2));
            Assert.Equal(
                $"Aperçu de K vers (3,2) : {label}, 1 pas, {orthogonalTu} TU et {orthogonalEnergy} d'énergie ; restant : {60 - orthogonalTu} TU, {100 - orthogonalEnergy} d'énergie ; orientation finale {finalFace}.",
                east.Message);
            Assert.Equal(posture, east.Posture);

            WalkPreview diagonal = BattleRules.PreviewWalk(state, Id(K), At(3, 1));
            Assert.True(diagonal.Accepted, diagonal.Message);
            Assert.Equal((diagonalTu, diagonalEnergy), (diagonal.Path!.Tu, diagonal.Path.Energy));
            Assert.Equal(posture, Own(Walk(state, K, At(3, 1)).State, K).Posture);
        }

        Assert.Equal(LocomotionMode.Walk, BattleRules.PreviewWalk(Battle(map, [Walker(2, 2, N, AllModes(), Posture.Standing)]), Id(K), At(3, 2)).Mode);
        Assert.Equal(LocomotionMode.LowWalk, BattleRules.PreviewWalk(Battle(map, [Walker(2, 2, N, AllModes(), Posture.Kneeling)]), Id(K), At(3, 2)).Mode);
        Assert.Equal(LocomotionMode.Crawl, BattleRules.PreviewWalk(Battle(map, [Walker(2, 2, N, AllModes(), Posture.Prone)]), Id(K), At(3, 2)).Mode);
    }

    /// <summary>
    /// Posture jamais modifiée par un ordre de reptation, accepté, refusé, interrompu ou arrêté par un pas refusé, pour toutes les
    /// destinations d'une carte mêlant obstacles, terrain et bord : après chaque ordre, la posture est couchée, l'orientation est celle de
    /// départ, le volume est celui du couché et les ressources sont celles du début moins le coût des pas acceptés.
    /// </summary>
    [Fact]
    public void NoOrder_EverChangesPostureOrFacing_OfACrawler()
    {
        TacticalMap map = Map(7, 5).Block(At(5, 1)).SetTerrain(At(3, 3), TerrainType.Difficult).SetTerrain(At(2, 2), TerrainType.VeryDifficult).Build();
        foreach (Direction orientation in new[] { E, NW })
        {
            BattleState state = Battle(
                map,
                [Walker(3, 2, orientation, Crawler(range: 6000), tu: 50, energy: 30), Other("Garde", Side.Hostile, 5, 3, W), Other("H", Side.Hostile, 0, 4, E)]);
            foreach (GridPosition destination in AllCells(7, 5))
            {
                WalkResult walk = Walk(state, K, destination);
                KnownUnit unit = Own(walk.State, K);
                Assert.Equal((Posture.Prone, orientation), (unit.Posture, unit.Orientation));
                Assert.Equal((600, 1800, 500), (unit.WidthMm, unit.DepthMm, unit.HeightMm));
                int paidTu = 0;
                int paidEnergy = 0;
                IEnumerable<StepOutcome> accepted = walk.Order is null ? [] : walk.Order.Execution!.Steps.Where(outcome => outcome.Accepted);
                foreach (StepOutcome step in accepted)
                {
                    (int tu, int energy) = step.Cost is StepCost cost ? (cost.Tu, cost.Energy) : (0, 0);
                    paidTu += tu;
                    paidEnergy += energy;
                    Assert.Equal(RotationSense.None, step.Rotation);
                }

                Assert.Equal((50 - paidTu, 30 - paidEnergy), (unit.Resources!.Tu, unit.Resources.Energy));
            }
        }
    }
}
