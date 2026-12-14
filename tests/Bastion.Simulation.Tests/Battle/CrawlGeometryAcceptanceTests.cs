using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation géométriques de la reptation (LOT-1U, tranche U2 ; MEC-0009 : M9-C03, M9-C04, M9-C06, sections 4,
/// 8 et 9, critères U2 ; étude LOT-1U, §3.2 à §3.4, et ses démonstrations). Écrits par l'agent des tests géométriques,
/// distinct du développeur du moteur, depuis la fiche et l'étude ; aucun attendu n'est recopié d'une sortie du moteur.
/// </summary>
/// <remarks>
/// <para>
/// <b>Oracle employé : <see cref="CrawlSweepOracle"/>, « enveloppe et découpage » (OE-D)</b>, exact et indépendant du
/// moteur : volume balayé par une translation = enveloppe convexe des deux poses extrêmes (chaîne monotone),
/// chevauchement par découpage de Sutherland–Hodgman et aire signée, bords par les sommets, contacts par événements
/// « sommet sur arête ». Il n'appelle ni <c>StepGeometry</c>, ni <c>Collision</c>, ni <c>ContactGeometry</c>, ni
/// <c>UnitFootprints</c> ; le moteur, lui, décide par axes séparateurs (obstacles fixes) et par intervalles de temps axe
/// par axe (unités). Les deux formulations de l'oracle (enveloppe, événements) sont confrontées entre elles. Un relecteur
/// indépendant prendra un oracle différent (par exemple O3, <c>ExactOracles.MinkowskiTimes</c>).
/// </para>
/// <para>
/// <b>Attendus à la main</b> : coordonnées du gabarit, tableau du §3.2 de l'étude (couché de cap N), barème de la section 4
/// de la fiche et ses arrondis, zones et refus des cas limites. Chacun est d'abord contrôlé contre l'oracle (prémisse),
/// puis contre le moteur.
/// </para>
/// <para>
/// <b>Repère</b> : x vers l'est, y vers le sud ; cases de 1 500 mm, centre de la case (c, l) en (1 500·c, 1 500·l). Gabarit
/// couché expérimental 600 × 1 800 × 500 mm, ancré par la tête : centre du volume 750 mm derrière le centre de la case ; le
/// corps va de 150 mm devant ce centre à 1 650 mm derrière ; rayon maximal depuis le pivot √(300² + 1 650²) ≈ 1 677,05 mm.
/// Barème de la reptation (section 4) : avant et avant-oblique 8 TU et 4 d'énergie par pas orthogonal, 12 et 6 en
/// diagonale ; latéral, arrière-oblique et arrière 10 et 5, 15 et 8.
/// </para>
/// <para>
/// <b>Moteur</b> : modèle interne de reptation (<c>MovementModel(TacticalMap, CrawlRules, UnitBody, IStepOccupants?)</c>,
/// occupants <see cref="UnitOccupants"/>) pour les énumérations ; API publique de <see cref="BattleRules"/> (zone, ordre,
/// aperçu, rotation) pour les situations de bataille, détection physique comprise (contact au repos, obstruction et
/// rencontre d'unités cachées, <c>PhysicalDetection</c>, énumérées elles aussi contre l'oracle), passage figé à
/// l'exécution et corps traversables. Hors périmètre : perception, combat, diagonale en ligne droite (calculée par
/// l'oracle seulement pour montrer qu'un refus n'en dépend pas).
/// </para>
/// <para>
/// <b>Exactitude</b> : toute décision géométrique est un signe exact. La seule comparaison flottante porte sur une valeur
/// d'affichage, le centre du volume final de l'aperçu (<see cref="GroundPoint"/>, en <c>double</c>), comparé à 10⁻⁶ mm
/// près à la conversion du centre exact de l'oracle, comme dans <c>ObservationKit</c>.
/// </para>
/// </remarks>
public class CrawlGeometryAcceptanceTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SE = Direction.SE;
    private const Direction S = Direction.S;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;
    private const Direction NW = Direction.NW;

    private const int Cell = 1500;
    private const string R = "R";

    private static readonly UnitBody Prone = new(600m, 1800m, 500m, -750m);
    private static readonly UnitBody Standing = new(600m, 600m, 1800m);
    private static readonly UnitBody Kneeling = new(600m, 600m, 1200m);

    /// <summary>Barème de reptation de la section 4 de MEC-0009 (profil expérimental).</summary>
    private static readonly CrawlRules Crawl = new(new MovementRules(8, 4, 1.5m), new MovementRules(10, 5, 1.5m));

    private static readonly TerrainType PlusQuarter = new("configuré +25 %", 1.25m);
    private static readonly TerrainType[] Terrains = [TerrainType.Normal, TerrainType.Difficult, TerrainType.VeryDifficult, PlusQuarter];
    private static readonly Direction[] Headings = [N, NE, E, SE, S, SW, W, NW];
    private static readonly Direction[] Diagonals = [NE, SE, SW, NW];

    /// <summary>Case de départ des énumérations, au centre d'une carte de 9 × 9 cases.</summary>
    private static readonly GridPosition Center = new(4, 4);

    // ================================================================================================
    // Barème écrit à la main (MEC-0009, section 4 ; MEC-0003, Q3.7 à Q3.9 et Q3.13)
    // ================================================================================================

    /// <summary>
    /// Classe relative du pas, écrite à la main : ligne = orientation (N, NE, E, SE, S, SW, W, NW), colonne = direction du
    /// pas, dans le même ordre ; F avant (r = 0), f avant-oblique (1), L latéral (2), b arrière-oblique (3), B arrière (4).
    /// </summary>
    private static readonly string[] RelativeTable =
    [
        "FfLbBbLf",
        "fFfLbBbL",
        "LfFfLbBb",
        "bLfFfLbB",
        "BbLfFfLb",
        "bBbLfFfL",
        "LbBbLfFf",
        "fLbBbLfF",
    ];

    /// <summary>
    /// Coût d'un pas, écrit à la main, selon son barème (avant et avant-oblique : base 8 TU et 4 d'énergie ; sinon 10 et 5),
    /// sa forme et le terrain d'arrivée : facteur de terrain sur la base, arrondi supérieur ; en diagonale, TU × 1,5 arrondi
    /// inférieur, énergie × 1,5 arrondie supérieure.
    /// </summary>
    private static (int Tu, int Energy) HandCost(bool forward, bool diagonal, TerrainType terrain) =>
        (forward, diagonal, terrain.Name) switch
        {
            (true, false, "normal") => (8, 4),
            (true, true, "normal") => (12, 6),
            (false, false, "normal") => (10, 5),
            (false, true, "normal") => (15, 8),
            (true, false, "difficile") => (12, 6),
            (true, true, "difficile") => (18, 9),
            (false, false, "difficile") => (15, 8),
            (false, true, "difficile") => (22, 12),
            (true, false, "très difficile") => (16, 8),
            (true, true, "très difficile") => (24, 12),
            (false, false, "très difficile") => (20, 10),
            (false, true, "très difficile") => (30, 15),
            (true, false, "configuré +25 %") => (10, 5),
            (true, true, "configuré +25 %") => (15, 8),
            (false, false, "configuré +25 %") => (13, 7),
            (false, true, "configuré +25 %") => (19, 11),
            _ => throw new ArgumentOutOfRangeException(nameof(terrain), terrain.Name, "Terrain sans coût écrit."),
        };

    private static char Relative(Direction orientation, Direction step) => RelativeTable[(int)orientation][(int)step];

    private static (int Tu, int Energy) Expected(Direction orientation, Direction step, TerrainType terrain) =>
        HandCost(Relative(orientation, step) is 'F' or 'f', step is NE or SE or SW or NW, terrain);

    // ================================================================================================
    // Outils
    // ================================================================================================

    private static TacticalMapBuilder Map(int columns, int rows) => new(columns, rows, Cell);

    private static GridPosition Rel(int dx, int dy) => new(Center.Column + dx, Center.Row + dy);

    private static IEnumerable<(int Dx, int Dy)> Window(int radius) =>
        Enumerable.Range(-radius, (2 * radius) + 1).SelectMany(dx => Enumerable.Range(-radius, (2 * radius) + 1).Select(dy => (dx, dy)));

    /// <summary>Arêtes d'une fenêtre de 7 × 7 cases autour du centre, bord extérieur compris : 56 arêtes est et 56 arêtes sud.</summary>
    private static IEnumerable<(GridPosition Cell, Direction Side)> Edges() =>
        Enumerable.Range(-4, 8).SelectMany(dx => Enumerable.Range(-3, 7).Select(dy => (Rel(dx, dy), E)))
            .Concat(Enumerable.Range(-3, 7).SelectMany(dx => Enumerable.Range(-4, 8).Select(dy => (Rel(dx, dy), S))));

    private static WallType Wall(int thicknessMm) => thicknessMm == 100 ? WallType.Standard : new WallType($"mur de {thicknessMm}", thicknessMm);

    /// <summary>Modèle de reptation du moteur (constructeur interne), avec les unités données comme occupants.</summary>
    private static MovementModel Engine(TacticalMap map, IReadOnlyList<OracleUnit>? units = null) =>
        new(map, Crawl, Prone, new UnitOccupants((units ?? []).Select(unit => (unit.Cell, unit.Heading, unit.Body)), Prone, map.CellWidthMm));

    private static CrawlSweepWorld Oracle(TacticalMap map, IReadOnlyList<OracleUnit>? units = null) => new(map, Prone, units);

    /// <summary>
    /// Écart entre le moteur et l'oracle pour un pas de reptation depuis <paramref name="from"/> au cap
    /// <paramref name="heading"/> : motif, passage retenu, absence de rotation, coût de la section 4 (terrain d'arrivée) ; si le
    /// départ est libre et le pas admis, exécution : case d'arrivée, orientation conservée, ressources débitées, passage.
    /// <c>null</c> sans écart.
    /// </summary>
    private static string? Gap(MovementModel engine, CrawlSweepWorld oracle, GridPosition from, Direction heading, Direction direction)
    {
        StepPlan plan = engine.PlanStep(from, heading, direction);
        (StepRefusal refusal, Direction? passage) = oracle.Step(from, heading, direction);
        string where = $"{from} cap {heading} pas {direction}";
        if (plan.Refusal != refusal || plan.Passage != passage || plan.Rotation != RotationSense.None)
        {
            return $"{where} : moteur {plan.Refusal}, passage {plan.Passage}, rotation {plan.Rotation} ; oracle {refusal}, passage {passage}.";
        }

        if (refusal == StepRefusal.OutsideMap)
        {
            return plan.Cost is null ? null : $"{where} : coût {plan.Cost} rendu pour une case hors de la carte.";
        }

        GridPosition to = CrawlSweepOracle.Next(from, direction);
        (int tu, int energy) = Expected(heading, direction, engine.Map.TerrainAt(to));
        if (plan.Cost != new StepCost(tu, energy))
        {
            return $"{where} : coût {plan.Cost}, attendu {tu} TU et {energy} d'énergie.";
        }

        if (refusal == StepRefusal.None && oracle.RestFree(from, heading))
        {
            StepOutcome outcome = engine.EvaluateStep(engine.CreateState(from, heading, 100, 100), direction);
            if (!outcome.Accepted || outcome.State.Position != to || outcome.State.Orientation != heading
                || outcome.State.Tu != 100 - tu || outcome.State.Energy != 100 - energy || outcome.Passage != passage
                || outcome.Rotation != RotationSense.None)
            {
                return $"{where} : exécution « {outcome.Message} », case {outcome.State.Position}, cap {outcome.State.Orientation}.";
            }
        }

        return null;
    }

    /// <summary>Le moteur admet-il l'état de départ (obstacles fixes et bords seulement) ?</summary>
    private static bool EngineRest(MovementModel engine, GridPosition cell, Direction heading)
    {
        try
        {
            engine.CreateState(cell, heading, 100, 100);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>L'oracle admet-il la pose de départ, obstacles fixes et bords seulement ?</summary>
    private static bool OracleRestOfMap(CrawlSweepWorld oracle, GridPosition cell, Direction heading)
    {
        if (!oracle.Inside(cell) || oracle.Blocked(cell))
        {
            return false;
        }

        OracleLeg rest = oracle.Judge(oracle.Pose(cell, heading));
        return !rest.LeavesMap && !rest.HitsFixed;
    }

    private static void AssertNoGap(List<string> gaps, string what) =>
        Assert.True(gaps.Count == 0, $"{what} : {gaps.Count} écart(s) moteur / oracle.\n" + string.Join("\n", gaps.Take(25)));

    /// <summary>
    /// Attendus écrits à la main pour des pas depuis une pose : chacun est contrôlé contre l'oracle (prémisse), puis contre
    /// le moteur (motif, passage, puis coût et exécution par <see cref="Gap"/>).
    /// </summary>
    private static void AssertSteps(
        TacticalMap map,
        IReadOnlyList<OracleUnit> units,
        GridPosition from,
        Direction heading,
        params (Direction Step, StepRefusal Refusal, Direction? Passage)[] expected)
    {
        CrawlSweepWorld oracle = Oracle(map, units);
        MovementModel engine = Engine(map, units);
        Assert.True(oracle.RestFree(from, heading), $"Prémisse : la pose de départ {from}, cap {heading}, est libre.");
        foreach ((Direction step, StepRefusal refusal, Direction? passage) in expected)
        {
            (StepRefusal Refusal, Direction? Passage) premise = oracle.Step(from, heading, step);
            Assert.True(
                premise == (refusal, passage),
                $"Prémisse contredite par l'oracle : pas {step}, attendu {refusal}/{passage}, oracle {premise.Refusal}/{premise.Passage}.");
            StepPlan plan = engine.PlanStep(from, heading, step);
            Assert.True(
                (plan.Refusal, plan.Passage) == (refusal, passage),
                $"Moteur : pas {step} depuis {from} cap {heading} : {plan.Refusal}/{plan.Passage}, attendu {refusal}/{passage}.");
            Assert.Null(Gap(engine, oracle, from, heading, step));
        }
    }

    // ----- Batailles -----

    private static UnitProfile Crawler() => Custom(rangeMm: 0) with { ProneCrawl = Crawl };

    private static UnitResources Fixed(int tu, int energy) => new(Math.Max(tu, 1), 0, Math.Max(energy, 1), 0, tu, energy);

    /// <summary>Rampant du Joueur « R » : profil à barème de reptation, sans vue, couché.</summary>
    private static BattleUnitSetup Walker(GridPosition cell, Direction heading, int tu = 60, int energy = 100) =>
        Member(R, Side.Player, cell.Column, cell.Row, heading, Crawler(), Posture.Prone, UnitCondition.ConsciousFit, Fixed(tu, energy));

    /// <summary>Unité sans profil d'un autre camp (elle ne voit rien), couchée si son volume est celui du couché.</summary>
    private static BattleUnitSetup Other(string id, GridPosition cell, Direction heading, UnitBody body, UnitCondition condition = UnitCondition.ConsciousFit) =>
        Member(id, Side.Hostile, cell.Column, cell.Row, heading, null, body == Prone ? Posture.Prone : Posture.Standing, condition, Fixed(60, 100), body);

    private static BattleState Battle(TacticalMap map, IEnumerable<BattleUnitSetup> units, params string[] declared) =>
        Start(NewScenario(map, units, declared.Select(id => new DeclaredKnowledge(Side.Player, Id(id))).ToArray()));

    private static KnownUnit Mine(BattleState state) => Own(state, R);

    // ================================================================================================
    // 0. L'oracle : coordonnées écrites à la main, et accord de ses deux formulations
    // ================================================================================================

    /// <summary>
    /// Gabarit couché ancré par la tête, cap N et cap NE, sur la case (0, 0) : sommets écrits à la main (h = √2/2), avant à
    /// 150 mm devant le pivot, arrière à 1 650 mm derrière ; distance au pivot des coins arrière √(300² + 1 650²) pour les
    /// huit caps, celle des coins avant √(300² + 150²).
    /// </summary>
    [Fact]
    public void Oracle_ProneFootprint_MatchesHandWrittenCorners_ForEveryHeading()
    {
        var h = new Surd(Rational.Zero, Rational.Half);
        var origin = new GridPosition(0, 0);
        Vec[] north = CrawlSweepOracle.Body(origin, N, Prone, Cell);
        Vec[] expectedNorth = [new(300, -150), new(300, 1650), new(-300, 1650), new(-300, -150)];
        AssertSameCorners(expectedNorth, north);

        Vec[] northEast = CrawlSweepOracle.Body(origin, NE, Prone, Cell);
        Vec[] expectedNorthEast =
        [
            new(h * 450, h * 150),
            new(h * -1350, h * 1950),
            new(h * -1950, h * 1350),
            new(h * -150, h * -450),
        ];
        AssertSameCorners(expectedNorthEast, northEast);

        foreach (Direction heading in Headings)
        {
            Vec[] corners = CrawlSweepOracle.Body(origin, heading, Prone, Cell);
            Assert.Equal(0, corners[0].Dot(corners[0]).CompareTo((Surd)(300L * 300 + 150L * 150)));
            Assert.Equal(0, corners[1].Dot(corners[1]).CompareTo((Surd)2_812_500));
            Assert.Equal(0, corners[2].Dot(corners[2]).CompareTo((Surd)2_812_500));
            Assert.Equal(0, corners[3].Dot(corners[3]).CompareTo((Surd)(300L * 300 + 150L * 150)));
        }
    }

    /// <summary>Égalité exacte des sommets par la valeur (deux écritures d'un même rationnel peuvent différer champ à champ).</summary>
    private static void AssertSameCorners(Vec[] expected, Vec[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (int corner = 0; corner < expected.Length; corner++)
        {
            Assert.True(
                expected[corner].X.CompareTo(actual[corner].X) == 0 && expected[corner].Y.CompareTo(actual[corner].Y) == 0,
                $"Sommet {corner} : attendu {expected[corner]}, obtenu {actual[corner]}.");
        }
    }

    /// <summary>
    /// Contact et chevauchement de l'oracle sur des cas écrits à la main : deux carrés côte à côte se touchent sans se
    /// chevaucher ; un recouvrement de 300 mm est un chevauchement ; un carré de 600 mm qui avance de 1 500 mm vers un autre
    /// à 900 mm le touche de t = 3/5 à t = 7/5.
    /// </summary>
    [Fact]
    public void Oracle_ContactAndOverlap_OnHandComputedSquares()
    {
        Vec[] square = CrawlSweepOracle.Rectangle(-300, -300, 300, 300);
        Vec[] touching = CrawlSweepOracle.Rectangle(300, -300, 900, 300);
        Vec[] overlapping = CrawlSweepOracle.Rectangle(0, -300, 600, 300);
        Assert.True(CrawlSweepOracle.Meet(square, touching));
        Assert.False(CrawlSweepOracle.InteriorsOverlap(square, touching));
        Assert.True(CrawlSweepOracle.InteriorsOverlap(square, overlapping));

        Vec[] far = CrawlSweepOracle.Rectangle(1200, -300, 1800, 300);
        (Surd Lower, Surd Upper)? times = CrawlSweepOracle.ContactTimes(square, new Vec(1500, 0), far);
        Assert.NotNull(times);
        Assert.Equal(0, times.Value.Lower.CompareTo((Surd)Rational.Of(3, 5)));
        Assert.Equal(0, times.Value.Upper.CompareTo((Surd)Rational.Of(7, 5)));
        Assert.Null(CrawlSweepOracle.ContactTimes(square, new Vec(0, 1500), far));
    }

    /// <summary>
    /// Les deux formulations de l'oracle s'accordent sur chaque translation du couché (huit caps, quatre déplacements) contre
    /// des cases, des murs épais et des unités debout et couchées voisines : (i) enveloppe des poses extrêmes et découpage ;
    /// (ii) intervalle T_∩ par événements « sommet sur arête », puis découpage statique de la pose au milieu de
    /// T_∩ ∩ [0, 1]. La seconde ne suppose pas la Dém. 1.
    /// </summary>
    [Fact]
    public void Oracle_HullAndEventFormulations_AgreeOnEveryLegOfTheProneTemplate()
    {
        var shapes = new List<(string Name, Vec[] Shape)>();
        foreach ((int dx, int dy) in Window(2).Where(offset => offset != (0, 0)))
        {
            Rational x = (long)Rel(dx, dy).Column * Cell;
            Rational y = (long)Rel(dx, dy).Row * Cell;
            shapes.Add(($"case {Rel(dx, dy)}", CrawlSweepOracle.Rectangle(x - 750, y - 750, x + 750, y + 750)));
            shapes.Add(($"mur épais est de {Rel(dx, dy)}", CrawlSweepOracle.Rectangle(x + 750 - 1000, y - 750, x + 750 + 1000, y + 750)));
            shapes.Add(($"debout NE en {Rel(dx, dy)}", CrawlSweepOracle.Body(Rel(dx, dy), NE, Standing, Cell)));
            foreach (Direction heading in new[] { N, NE, E, SW })
            {
                shapes.Add(($"couché {heading} en {Rel(dx, dy)}", CrawlSweepOracle.Body(Rel(dx, dy), heading, Prone, Cell)));
            }
        }

        var gaps = new List<string>();
        int overlaps = 0;
        foreach (Direction heading in Headings)
        {
            Vec[] start = CrawlSweepOracle.Body(Center, heading, Prone, Cell);
            foreach (Direction side in new[] { N, E, S, W })
            {
                Vec displacement = CrawlSweepOracle.Pivot(CrawlSweepOracle.Next(Center, side), Cell) - CrawlSweepOracle.Pivot(Center, Cell);
                Vec[] swept = CrawlSweepOracle.Swept(start, displacement);
                foreach ((string name, Vec[] shape) in shapes)
                {
                    bool byHull = CrawlSweepOracle.InteriorsOverlap(shape, swept);
                    bool byEvents = EventOverlap(start, displacement, shape);
                    overlaps += byHull ? 1 : 0;
                    if (byHull != byEvents)
                    {
                        gaps.Add($"cap {heading}, pas {side}, {name} : enveloppe {byHull}, événements {byEvents}.");
                    }
                }
            }
        }

        AssertNoGap(gaps, "Formulations de l'oracle");
        Assert.True(overlaps > 100, $"Couverture : {overlaps} chevauchements seulement.");
    }

    /// <summary>
    /// Chevauchement par la seconde formulation : T_∩ = [t₀, t₁] (événements) ; il y a chevauchement pendant [0, 1] si et
    /// seulement si I = [max(t₀, 0), min(t₁, 1)] est d'intérieur non vide et que la pose au milieu de I chevauche (l'ensemble
    /// des instants de chevauchement est ]t₀, t₁[ ou vide).
    /// </summary>
    private static bool EventOverlap(Vec[] start, Vec displacement, Vec[] shape)
    {
        if (CrawlSweepOracle.ContactTimes(start, displacement, shape) is not (Surd lower, Surd upper))
        {
            return false;
        }

        Surd from = Surd.Max(lower, Surd.Zero);
        Surd to = Surd.Min(upper, 1);
        if (from.CompareTo(to) >= 0)
        {
            return false;
        }

        Surd middle = (from + to) / 2;
        return CrawlSweepOracle.InteriorsOverlap(shape, CrawlSweepOracle.Translate(start, displacement * middle));
    }

    // ================================================================================================
    // 1. Parité de collision du gabarit couché : 8 caps × 8 pas, obstacles isolés, bords, cartes encombrées
    // ================================================================================================

    private sealed record Setting(string Name, TacticalMap Map, IReadOnlyList<OracleUnit> Units);

    public static TheoryData<string> ObstacleKinds => new()
    {
        "case", "mur de 100", "mur de 1300", "mur de 2000", "mur de 2600", "debout", "à genou", "couché",
    };

    /// <summary>
    /// Obstacles isolés autour du rampant posé au centre (4, 4) d'une carte de 9 × 9 : fenêtre de 7 × 7 cases (indices
    /// relatifs −3 à 3), qui couvre toute la portée d'un pas, L compris (Dém. 9 : 3 177,05 mm au plus du pivot de départ ;
    /// une unité couchée voisine porte à 1 677,05 mm de son propre pivot). Murs : toutes les arêtes de la fenêtre, bord
    /// extérieur compris ; épaisseurs de 100 mm et de 1 300, 2 000 et 2 600 mm (seul un mur épais distingue un préfiltre de
    /// portée calculé pour un volume centré, étude §3.4). Unités : debout (caps N et NE), à genou (E et SW), couchées
    /// (huit caps).
    /// </summary>
    private static IEnumerable<Setting> Singles(string kind)
    {
        IEnumerable<(int Dx, int Dy)> window = Window(3).Where(offset => offset != (0, 0));
        return kind switch
        {
            "case" => window.Select(offset => new Setting($"case {Rel(offset.Dx, offset.Dy)}", Map(9, 9).Block(Rel(offset.Dx, offset.Dy)).Build(), [])),
            "debout" => Units(window, Standing, [N, NE]),
            "à genou" => Units(window, Kneeling, [E, SW]),
            "couché" => Units(window, Prone, Headings),
            _ when kind.StartsWith("mur de ", StringComparison.Ordinal) => Edges().Select(edge =>
            {
                WallType wall = Wall(int.Parse(kind["mur de ".Length..], System.Globalization.CultureInfo.InvariantCulture));
                return new Setting($"{wall.Name} sur l'arête {edge.Side} de {edge.Cell}", Map(9, 9).AddWall(edge.Cell, edge.Side, wall).Build(), []);
            }),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Genre d'obstacle inconnu."),
        };
    }

    private static IEnumerable<Setting> Units(IEnumerable<(int Dx, int Dy)> window, UnitBody body, Direction[] headings) =>
        window.SelectMany(offset => headings.Select(heading =>
        {
            GridPosition cell = Rel(offset.Dx, offset.Dy);
            return new Setting(
                $"unité {body.WidthMm}×{body.DepthMm}×{body.HeightMm} cap {heading} en {cell}",
                Map(9, 9).Build(),
                [new OracleUnit("U", cell, heading, body)]);
        }));

    /// <summary>
    /// MEC-0009 §9 (U2, parité de collision étendue au gabarit couché ; étude §3.4) : pour chaque obstacle isolé de la
    /// fenêtre (cases infranchissables, murs d'arête de 100 mm et murs épais, unités debout, à genou et couchées), les huit
    /// caps et les huit pas (quatre translations orthogonales, quatre pas en L), le moteur de reptation rend le motif, le
    /// passage, le coût et l'exécution de l'oracle ; l'état de départ est admis par le moteur si et seulement si l'oracle
    /// le dit libre de la carte.
    /// </summary>
    [Theory]
    [MemberData(nameof(ObstacleKinds))]
    public void CollisionParity_ProneTemplate_EightHeadingsEightSteps_AgainstEveryIsolatedObstacle(string kind)
    {
        var gaps = new List<string>();
        int freeStarts = 0;
        int physicalRefusals = 0;
        foreach (Setting setting in Singles(kind))
        {
            MovementModel engine = Engine(setting.Map, setting.Units);
            CrawlSweepWorld oracle = Oracle(setting.Map, setting.Units);
            foreach (Direction heading in Headings)
            {
                if (EngineRest(engine, Center, heading) != OracleRestOfMap(oracle, Center, heading))
                {
                    gaps.Add($"{setting.Name} — repos cap {heading} : moteur {EngineRest(engine, Center, heading)}.");
                }

                bool free = oracle.RestFree(Center, heading);
                freeStarts += free ? 1 : 0;
                foreach (Direction direction in Headings)
                {
                    if (Gap(engine, oracle, Center, heading, direction) is string gap)
                    {
                        gaps.Add($"{setting.Name} — {gap}");
                    }

                    if (free && oracle.Step(Center, heading, direction).Refusal is StepRefusal.VolumeCollision or StepRefusal.NoPracticablePassage)
                    {
                        physicalRefusals++;
                    }
                }
            }
        }

        AssertNoGap(gaps, $"Parité, obstacles « {kind} »");
        Assert.True(freeStarts > 0 && physicalRefusals > 0, $"Couverture « {kind} » : {freeStarts} départs libres, {physicalRefusals} refus physiques.");
    }

    /// <summary>
    /// A3 et A-6 (M9-C03) sur les quatre diagonales et les huit caps : parmi les obstacles isolés de la fenêtre, le moteur
    /// retient le premier passage, se replie sur le second, ou refuse faute de L praticable, exactement comme l'oracle (parité
    /// ci-dessus) ; chacune des trois issues se produit pour chacun des 32 couples (cap, diagonale), depuis un départ libre.
    /// </summary>
    [Fact]
    public void DiagonalSteps_EveryHeading_TakeFirstPassage_FallBackToSecond_OrAreRefused()
    {
        var outcomes = new Dictionary<(Direction Heading, Direction Step), HashSet<string>>();
        var gaps = new List<string>();
        foreach (Setting setting in new[] { "case", "mur de 100", "debout", "couché" }.SelectMany(Singles))
        {
            MovementModel engine = Engine(setting.Map, setting.Units);
            CrawlSweepWorld oracle = Oracle(setting.Map, setting.Units);
            foreach (Direction heading in Headings)
            {
                if (!oracle.RestFree(Center, heading))
                {
                    continue;
                }

                foreach (Direction step in Diagonals)
                {
                    StepPlan plan = engine.PlanStep(Center, heading, step);
                    if (Gap(engine, oracle, Center, heading, step) is string gap)
                    {
                        gaps.Add($"{setting.Name} — {gap}");
                    }

                    string outcome = plan.Refusal == StepRefusal.NoPracticablePassage ? "refus"
                        : plan.Passage == CrawlSweepOracle.Passages(step).First ? "premier"
                        : plan.Passage == CrawlSweepOracle.Passages(step).Second ? "second"
                        : plan.Refusal.ToString();
                    if (!outcomes.TryGetValue((heading, step), out HashSet<string>? seen))
                    {
                        seen = [];
                        outcomes[(heading, step)] = seen;
                    }

                    seen.Add(outcome);
                }
            }
        }

        AssertNoGap(gaps, "Pas diagonaux");
        foreach (Direction heading in Headings)
        {
            foreach (Direction step in Diagonals)
            {
                HashSet<string> seen = outcomes[(heading, step)];
                Assert.True(
                    seen.Contains("premier") && seen.Contains("second") && seen.Contains("refus"),
                    $"Cap {heading}, pas {step} : issues {string.Join(", ", seen)}.");
            }
        }
    }

    public static TheoryData<int, int> BorderMaps => new() { { 2, 3 }, { 3, 3 }, { 3, 4 }, { 4, 4 }, { 5, 3 }, { 3, 6 } };

    /// <summary>
    /// MEC-0009 §9 (U2, bords de carte) : sur une carte nue, pour chaque case, chaque cap et chaque pas, le moteur rend le
    /// verdict de l'oracle, dont la seule cause de refus physique est le bord ; l'état de départ est admis par le moteur si et
    /// seulement si l'oracle le dit dans la carte. Des pas sont refusés par le bord alors que la case d'arrivée est dans la
    /// carte : les jambes sortiraient.
    /// </summary>
    [Theory]
    [MemberData(nameof(BorderMaps))]
    public void CollisionParity_MapBorders_EveryCellHeadingAndStep(int columns, int rows)
    {
        TacticalMap map = Map(columns, rows).Build();
        MovementModel engine = Engine(map);
        CrawlSweepWorld oracle = Oracle(map);
        var gaps = new List<string>();
        int legsOut = 0;
        for (int column = 0; column < columns; column++)
        {
            for (int row = 0; row < rows; row++)
            {
                var cell = new GridPosition(column, row);
                foreach (Direction heading in Headings)
                {
                    bool rest = OracleRestOfMap(oracle, cell, heading);
                    if (EngineRest(engine, cell, heading) != rest)
                    {
                        gaps.Add($"repos {cell} cap {heading} : oracle {rest}.");
                    }

                    if (!rest)
                    {
                        continue;
                    }

                    foreach (Direction direction in Headings)
                    {
                        if (Gap(engine, oracle, cell, heading, direction) is string gap)
                        {
                            gaps.Add(gap);
                        }

                        if (oracle.Step(cell, heading, direction).Refusal is StepRefusal.VolumeCollision or StepRefusal.NoPracticablePassage)
                        {
                            legsOut++;
                        }
                    }
                }
            }
        }

        AssertNoGap(gaps, $"Bords, carte {columns} × {rows}");
        Assert.True(legsOut > 0, "Couverture : aucun pas refusé par le bord avec une arrivée dans la carte.");
    }

    public static TheoryData<int> Seeds => new() { 11, 23, 37, 41, 59, 73 };

    /// <summary>
    /// Parité sur des cartes encombrées (graine fixe) : cases infranchissables, murs de 100, 900 et 2 000 mm, terrains
    /// normal, difficile, très difficile et +25 %, unités debout, à genou et couchées de caps variés. Pour chaque case et
    /// chaque cap où l'oracle dit le rampant libre au repos, les huit pas ont le verdict, le passage, le coût et l'exécution
    /// de l'oracle ; le repos est jugé de même par le moteur et l'oracle pour toutes les cases et tous les caps.
    /// </summary>
    [Theory]
    [MemberData(nameof(Seeds))]
    public void CollisionParity_ClutteredMaps_EveryFreeStart(int seed)
    {
        var random = new Random(seed);
        const int size = 7;
        TacticalMapBuilder builder = Map(size, size);
        var blocked = new HashSet<GridPosition>();
        for (int index = 0; index < 6; index++)
        {
            var cell = new GridPosition(random.Next(size), random.Next(size));
            builder.Block(cell);
            blocked.Add(cell);
        }

        WallType[] walls = [WallType.Standard, Wall(900), Wall(2000)];
        for (int index = 0; index < 7; index++)
        {
            var cell = new GridPosition(random.Next(size - 1), random.Next(size - 1));
            builder.AddWall(cell, random.Next(2) == 0 ? E : S, walls[random.Next(walls.Length)]);
        }

        TerrainType[] terrains = [TerrainType.Difficult, TerrainType.VeryDifficult, PlusQuarter];
        for (int index = 0; index < 10; index++)
        {
            builder.SetTerrain(new GridPosition(random.Next(size), random.Next(size)), terrains[random.Next(terrains.Length)]);
        }

        UnitBody[] bodies = [Standing, Kneeling, Prone, Prone];
        var units = new List<OracleUnit>();
        for (int index = 0; index < 3; index++)
        {
            var cell = new GridPosition(random.Next(size), random.Next(size));
            if (!blocked.Contains(cell))
            {
                units.Add(new OracleUnit($"U{index}", cell, Headings[random.Next(8)], bodies[random.Next(bodies.Length)]));
            }
        }

        TacticalMap map = builder.Build();
        MovementModel engine = Engine(map, units);
        CrawlSweepWorld oracle = Oracle(map, units);
        var gaps = new List<string>();
        int checkedSteps = 0;
        for (int column = 0; column < size; column++)
        {
            for (int row = 0; row < size; row++)
            {
                var cell = new GridPosition(column, row);
                foreach (Direction heading in Headings)
                {
                    if (EngineRest(engine, cell, heading) != OracleRestOfMap(oracle, cell, heading))
                    {
                        gaps.Add($"repos {cell} cap {heading} : oracle {OracleRestOfMap(oracle, cell, heading)}.");
                    }

                    if (!oracle.RestFree(cell, heading))
                    {
                        continue;
                    }

                    foreach (Direction direction in Headings)
                    {
                        checkedSteps++;
                        if (Gap(engine, oracle, cell, heading, direction) is string gap)
                        {
                            gaps.Add(gap);
                        }
                    }
                }
            }
        }

        AssertNoGap(gaps, $"Carte encombrée, graine {seed}");
        Assert.True(checkedSteps > 100, $"Couverture : {checkedSteps} pas contrôlés seulement.");
    }

    // ================================================================================================
    // 2. Tableau du §3.2 de l'étude, passages en L, jamais de ligne droite
    // ================================================================================================

    /// <summary>
    /// Étude LOT-1U, §3.2, « Ce que le terrain exige d'un couché » : couché de cap N, tête sur (0, 0), corps sur (0, 1) ;
    /// pour chaque obstacle isolé de la fenêtre de 7 × 7 cases qui laisse libre la pose de départ, les cases infranchissables,
    /// les murs de 100 mm et les unités debout qui bloquent chaque mouvement sont exactement ceux du tableau. Le moteur est
    /// interrogé pour l'avant, le recul, le latéral et chaque L pris isolément (passage imposé), et par
    /// <see cref="BattleRules.Rotate"/> pour la rotation volontaire N → E (M7-C04, inchangée) ; l'oracle, pour tous les
    /// mouvements de translation, ligne droite comprise (qui n'existe pas dans le moteur).
    /// </summary>
    [Fact]
    public void StudyTable_HeadingN_IsolatedCellsWallsAndStandingUnits_BlockExactlyTheTabulatedMovements()
    {
        string[] movements = ["avant", "recul", "latéral E", "NE par N", "NE par E", "NE en ligne droite", "rotation N → E"];
        var expectedCells = new Dictionary<string, string>
        {
            ["avant"] = "(0,-1)",
            ["recul"] = "(0,2)",
            ["latéral E"] = "(1,0) (1,1)",
            ["NE par N"] = "(0,-1) (1,-1) (1,0)",
            ["NE par E"] = "(1,-1) (1,0) (1,1)",
            ["NE en ligne droite"] = "(0,-1) (1,-1) (1,0) (1,1)",
            ["rotation N → E"] = "(-1,0) (-1,1)",
        };
        var expectedWalls = new Dictionary<string, int>
        {
            ["avant"] = 1,
            ["recul"] = 1,
            ["latéral E"] = 3,
            ["NE par N"] = 4,
            ["NE par E"] = 4,
            ["NE en ligne droite"] = 6,
            ["rotation N → E"] = 3,
        };
        var expectedUnits = new Dictionary<string, string>
        {
            ["avant"] = "(0,-1)",
            ["recul"] = "(0,2)",
            ["latéral E"] = "(1,0) (1,1)",
            ["NE par N"] = "(0,-1) (1,-1) (1,0)",
            ["NE par E"] = "(1,-1) (1,0) (1,1)",
            ["NE en ligne droite"] = "(1,-1) (1,0)",
            ["rotation N → E"] = "(-1,0)",
        };

        var engineCells = movements.ToDictionary(movement => movement, _ => new List<(int, int)>());
        var oracleCells = movements.ToDictionary(movement => movement, _ => new List<(int, int)>());
        var engineWalls = movements.ToDictionary(movement => movement, _ => 0);
        var oracleWalls = movements.ToDictionary(movement => movement, _ => 0);
        var engineUnits = movements.ToDictionary(movement => movement, _ => new List<(int, int)>());
        var oracleUnits = movements.ToDictionary(movement => movement, _ => new List<(int, int)>());

        foreach ((int dx, int dy) in Window(3).Where(offset => offset != (0, 0)))
        {
            TacticalMap map = Map(9, 9).Block(Rel(dx, dy)).Build();
            Record(map, [], [], (blocked, into) => into[blocked].Add((dx, dy)), engineCells, oracleCells);
        }

        foreach ((GridPosition cell, Direction side) in Edges())
        {
            TacticalMap map = Map(9, 9).AddWall(cell, side, WallType.Standard).Build();
            Record(map, [], [], (blocked, into) => into[blocked].Add((0, 0)), engineCells: null, oracleCells: null, engineWalls, oracleWalls);
        }

        foreach ((int dx, int dy) in Window(3).Where(offset => offset != (0, 0)))
        {
            OracleUnit unit = new("U", Rel(dx, dy), N, Standing);
            Record(Map(9, 9).Build(), [unit], [Other("U", Rel(dx, dy), N, Standing)], (blocked, into) => into[blocked].Add((dx, dy)), engineUnits, oracleUnits);
        }

        foreach (string movement in movements)
        {
            string Describe(List<(int Dx, int Dy)> cells) =>
                string.Join(" ", cells.OrderBy(cell => cell.Dx).ThenBy(cell => cell.Dy).Select(cell => $"({cell.Dx},{cell.Dy})"));

            if (movement != "rotation N → E")
            {
                Assert.True(Describe(oracleCells[movement]) == expectedCells[movement], $"Prémisse (oracle), cases, {movement} : {Describe(oracleCells[movement])}.");
                Assert.True(oracleWalls[movement] == expectedWalls[movement], $"Prémisse (oracle), murs, {movement} : {oracleWalls[movement]}.");
                Assert.True(Describe(oracleUnits[movement]) == expectedUnits[movement], $"Prémisse (oracle), unités, {movement} : {Describe(oracleUnits[movement])}.");
            }

            if (movement != "NE en ligne droite")
            {
                Assert.True(Describe(engineCells[movement]) == expectedCells[movement], $"Moteur, cases, {movement} : {Describe(engineCells[movement])}.");
                Assert.True(engineWalls[movement] == expectedWalls[movement], $"Moteur, murs, {movement} : {engineWalls[movement]}.");
                Assert.True(Describe(engineUnits[movement]) == expectedUnits[movement], $"Moteur, unités, {movement} : {Describe(engineUnits[movement])}.");
            }
        }
    }

    /// <summary>
    /// Évalue les mouvements du tableau de l'étude pour une carte et ses unités, si la pose de départ est libre : un appel
    /// de <paramref name="add"/> par mouvement bloqué, pour le moteur et pour l'oracle ; les murs sont comptés.
    /// </summary>
    private static void Record(
        TacticalMap map,
        IReadOnlyList<OracleUnit> units,
        BattleUnitSetup[] battleUnits,
        Action<string, Dictionary<string, List<(int, int)>>> add,
        Dictionary<string, List<(int, int)>>? engineCells,
        Dictionary<string, List<(int, int)>>? oracleCells,
        Dictionary<string, int>? engineWalls = null,
        Dictionary<string, int>? oracleWalls = null)
    {
        CrawlSweepWorld oracle = Oracle(map, units);
        if (!oracle.RestFree(Center, N))
        {
            return;
        }

        MovementModel engine = Engine(map, units);
        UnitState state = engine.CreateState(Center, N, 100, 100);
        GridPosition diagonal = CrawlSweepOracle.Next(Center, NE);
        var engineBlocked = new Dictionary<string, bool>
        {
            ["avant"] = !engine.EvaluateStep(state, N).Accepted,
            ["recul"] = !engine.EvaluateStep(state, S).Accepted,
            ["latéral E"] = !engine.EvaluateStep(state, E).Accepted,
            ["NE par N"] = !engine.EvaluateStep(state, NE, N).Accepted,
            ["NE par E"] = !engine.EvaluateStep(state, NE, E).Accepted,
            ["rotation N → E"] = !BattleRules.Rotate(Battle(map, [Walker(Center, N), .. battleUnits]), Id(R), E).Accepted,
        };
        var oracleBlocked = new Dictionary<string, bool>
        {
            ["avant"] = oracle.Step(Center, N, N).Refusal != StepRefusal.None,
            ["recul"] = oracle.Step(Center, N, S).Refusal != StepRefusal.None,
            ["latéral E"] = oracle.Step(Center, N, E).Refusal != StepRefusal.None,
            ["NE par N"] = oracle.Blocked(diagonal) || !oracle.PassageFree(Center, N, diagonal, N),
            ["NE par E"] = oracle.Blocked(diagonal) || !oracle.PassageFree(Center, E, diagonal, N),
            ["NE en ligne droite"] = !oracle.StraightDiagonalFree(Center, NE, N),
        };

        foreach ((string movement, bool blocked) in engineBlocked.Where(entry => entry.Value))
        {
            if (engineCells is not null)
            {
                add(movement, engineCells);
            }

            if (engineWalls is not null)
            {
                engineWalls[movement]++;
            }
        }

        foreach ((string movement, bool blocked) in oracleBlocked.Where(entry => entry.Value))
        {
            if (oracleCells is not null)
            {
                add(movement, oracleCells);
            }

            if (oracleWalls is not null)
            {
                oracleWalls[movement]++;
            }
        }
    }

    public static TheoryData<Direction, Direction, string, string> PassageCases => new()
    {
        // Cap N, pas NE (passages N puis E) : cases à dégager, étude §3.2 : L par N (0,−1), (1,−1), (1,0) ; L par E (1,−1), (1,0), (1,1).
        { N, NE, "", "None N" },
        { N, NE, "(0,-1)", "None E" },
        { N, NE, "(1,1)", "None N" },
        { N, NE, "(0,-1) (1,1)", "NoPracticablePassage" },
        { N, NE, "(1,0)", "NoPracticablePassage" },
        { N, NE, "(1,-1)", "ArrivalBlocked" },
        // Cap N, pas SE (passages E puis S) : L par E (1,0), (1,1), (1,2) ; L par S (0,2), (1,1), (1,2), calculés à la main.
        { N, SE, "", "None E" },
        { N, SE, "(1,0)", "None S" },
        { N, SE, "(0,2)", "None E" },
        { N, SE, "(1,2)", "NoPracticablePassage" },
        { N, SE, "(1,0) (0,2)", "NoPracticablePassage" },
        { N, SE, "(1,1)", "ArrivalBlocked" },
        // Cap N, pas NW (passages N puis W), symétrique de NE : L par N (0,−1), (−1,−1), (−1,0) ; L par W (−1,−1), (−1,0), (−1,1).
        { N, NW, "(0,-1)", "None W" },
        { N, NW, "(-1,1)", "None N" },
        { N, NW, "(-1,0)", "NoPracticablePassage" },
        // Cap NE, pas NE (avant, passages N puis E) : chaque L demande une case de plus que la ligne droite, (−1,−1) par N,
        // (1,1) par E (axe du corps par le coin commun de la case intermédiaire).
        { NE, NE, "", "None N" },
        { NE, NE, "(-1,-1)", "None E" },
        { NE, NE, "(1,1)", "None N" },
        { NE, NE, "(-1,-1) (1,1)", "NoPracticablePassage" },
    };

    /// <summary>
    /// A3 et A-6 (M9-C03) : le pas diagonal emprunte le premier passage praticable dans l'ordre N, E, S, W, se replie sur le
    /// second, ou est refusé si aucun L n'est praticable ; la case d'arrivée infranchissable est refusée d'abord. Cases
    /// relatives au rampant posé en (4, 4) ; attendus écrits à la main (étude §3.2 et calcul), contrôlés contre l'oracle
    /// puis le moteur.
    /// </summary>
    [Theory]
    [MemberData(nameof(PassageCases))]
    public void DiagonalStep_FirstPracticablePassageInPriorityOrder_ElseSecond_ElseRefused(Direction heading, Direction step, string blocked, string expected)
    {
        TacticalMapBuilder builder = Map(9, 9);
        foreach (string cell in blocked.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            int[] parts = cell.Trim('(', ')').Split(',').Select(part => int.Parse(part, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            builder.Block(Rel(parts[0], parts[1]));
        }

        string[] words = expected.Split(' ');
        var refusal = Enum.Parse<StepRefusal>(words[0]);
        Direction? passage = words.Length > 1 ? Enum.Parse<Direction>(words[1]) : null;
        AssertSteps(builder.Build(), [], Center, heading, (step, refusal, passage));
    }

    /// <summary>
    /// L1 et M9-C03 : « les diagonales en ligne droite ne sont pas autorisées ». Trois situations où l'oracle établit que la
    /// ligne droite passerait (volume balayé libre) alors qu'aucun L ne passe : le pas est refusé, faute de passage.
    /// (a) Relecture de l'étude (MA-2) : couché de cap N, unités debout en (0,−1) et (1,1). (b) Couché de cap NE, pas dans
    /// l'axe du corps, cases infranchissables en (−1,−1) et (1,1). (c) Même pas, murs de 100 mm sur l'arête ouest de (0,−1)
    /// et l'arête sud de (1,0), qui n'aboutissent pas au coin commun du pas.
    /// </summary>
    [Fact]
    public void DiagonalStep_WhereOnlyTheStraightLineWouldPass_IsRefused()
    {
        var cases = new (string Name, TacticalMap Map, OracleUnit[] Units, Direction Heading)[]
        {
            ("unités debout (MA-2)", Map(9, 9).Build(), [new("A", Rel(0, -1), N, Standing), new("B", Rel(1, 1), N, Standing)], N),
            ("cases, cap NE", Map(9, 9).Block(Rel(-1, -1)).Block(Rel(1, 1)).Build(), [], NE),
            ("murs, cap NE", Map(9, 9).AddWall(Rel(0, -1), W, WallType.Standard).AddWall(Rel(1, 0), S, WallType.Standard).Build(), [], NE),
        };
        foreach ((string name, TacticalMap map, OracleUnit[] units, Direction heading) in cases)
        {
            CrawlSweepWorld oracle = Oracle(map, units);
            GridPosition to = CrawlSweepOracle.Next(Center, NE);
            Assert.True(oracle.RestFree(Center, heading), $"{name} : prémisse, départ libre.");
            Assert.True(oracle.RestFree(to, heading), $"{name} : prémisse, arrivée libre.");
            Assert.True(oracle.StraightDiagonalFree(Center, NE, heading), $"{name} : prémisse, la ligne droite passerait.");
            Assert.False(oracle.PassageFree(Center, N, to, heading), $"{name} : prémisse, le L par N est bloqué.");
            Assert.False(oracle.PassageFree(Center, E, to, heading), $"{name} : prémisse, le L par E est bloqué.");

            StepPlan plan = Engine(map, units).PlanStep(Center, heading, NE);
            Assert.True(plan.Refusal == StepRefusal.NoPracticablePassage, $"{name} : moteur {plan.Refusal}, passage {plan.Passage}.");
        }

        // Par l'API publique : unités connues de (a), l'ordre vers la case diagonale ne prend jamais le pas NE direct.
        BattleState battle = Battle(
            Map(9, 9).Build(),
            [Walker(Center, N), Other("A", Rel(0, -1), N, Standing), Other("B", Rel(1, 1), N, Standing)],
            "A",
            "B");
        PlannedPath? path = BattleRules.ComputeReachableZone(battle, Id(R)).PathTo(Rel(1, -1));
        Assert.True(path is null || !path.Steps.SequenceEqual([NE]), "Le chemin vers (1,−1) n'est pas le pas NE direct.");
    }

    // ================================================================================================
    // 3. Cas limites : contact exact, couloirs, couchés voisins, bords, cap diagonal
    // ================================================================================================

    /// <summary>
    /// Couloir de 600 mm pour un corps de 600 mm (étude §3.4) : murs de 900 mm sur les arêtes ouest et est de la colonne 2
    /// (faces en x = 2 700 et 3 300), mur de 1 200 mm sur l'arête nord de (2, 1) (face sud en y = 1 350). Le couché de cap N
    /// touche les deux murs sans les chevaucher : il avance et recule ; en (2, 1), sa tête (y = 1 350) touche le mur du nord.
    /// Zone écrite à la main depuis (2, 3) : (2, 2) 8 TU, (2, 1) 16 TU, (2, 4) 10 TU, (2, 5) 20 TU ; (2, 0) derrière le mur,
    /// (2, 6) jambes hors de la carte. L'oracle confirme que ce sont des contacts exacts.
    /// </summary>
    [Fact]
    public void ExactContact_SixHundredMillimetreCorridor_IsAdmitted()
    {
        TacticalMapBuilder builder = Map(5, 7);
        for (int row = 0; row < 7; row++)
        {
            builder.AddWall(new GridPosition(2, row), W, Wall(900)).AddWall(new GridPosition(2, row), E, Wall(900));
        }

        TacticalMap map = builder.AddWall(new GridPosition(2, 1), N, Wall(1200)).Build();
        var start = new GridPosition(2, 3);
        CrawlSweepWorld oracle = Oracle(map);

        // Prémisses : contact sans chevauchement avec le mur ouest pendant l'avance, et avec le mur nord à l'arrivée en (2, 1).
        Vec[] westWall = CrawlSweepOracle.Rectangle(1800, 3750, 2700, 5250);
        Vec[] northWall = CrawlSweepOracle.Rectangle(2250, 150, 3750, 1350);
        Vec[] forward = CrawlSweepOracle.Swept(oracle.Pose(start, N), new Vec(0, -1500));
        Assert.True(CrawlSweepOracle.Meet(westWall, forward) && !CrawlSweepOracle.InteriorsOverlap(westWall, forward));
        Vec[] arrival = oracle.Pose(new GridPosition(2, 1), N);
        Assert.True(CrawlSweepOracle.Meet(northWall, arrival) && !CrawlSweepOracle.InteriorsOverlap(northWall, arrival));

        AssertSteps(
            map,
            [],
            start,
            N,
            (N, StepRefusal.None, null),
            (S, StepRefusal.None, null),
            (E, StepRefusal.WallOnEdge, null),
            (W, StepRefusal.WallOnEdge, null),
            (NE, StepRefusal.NoPracticablePassage, null),
            (SW, StepRefusal.NoPracticablePassage, null));
        AssertSteps(map, [], new GridPosition(2, 1), N, (N, StepRefusal.WallOnEdge, null), (S, StepRefusal.None, null));
        AssertZone(map, start, N, "(2,1):16/8 (2,2):8/4 (2,4):10/5 (2,5):20/10");
    }

    /// <summary>
    /// Couloirs d'une case (étude §3.3, §3.4) : 400 mm de jeu par côté entre murs de 100 mm, 450 mm entre cases
    /// infranchissables. Le couché de cap N y avance et y recule (zone écrite à la main) ; les pas latéraux et les L sont
    /// refusés ; la rotation volontaire, hors reptation, échoue (M7-C04 inchangée) : dès le premier huitième, la pose finale
    /// chevauche déjà la paroi (oracle). Le couché ne tient pas dans le couloir en cap diagonal.
    /// </summary>
    [Theory]
    [InlineData("murs de 100 mm")]
    [InlineData("cases infranchissables")]
    public void OneCellCorridor_ProneAdvancesAndBacksUp_ButCannotTurn(string sides)
    {
        TacticalMapBuilder builder = Map(5, 7);
        for (int row = 0; row < 7; row++)
        {
            if (sides == "murs de 100 mm")
            {
                builder.AddWall(new GridPosition(2, row), W, WallType.Standard).AddWall(new GridPosition(2, row), E, WallType.Standard);
            }
            else
            {
                builder.Block(new GridPosition(1, row)).Block(new GridPosition(3, row));
            }
        }

        TacticalMap map = builder.Build();
        var start = new GridPosition(2, 3);
        CrawlSweepWorld oracle = Oracle(map);

        // Jeu par côté : corps x ∈ [2 700, 3 300] ; faces des murs en 2 300 et 3 700 (400 mm), des cases en 2 250 et 3 750 (450 mm).
        int play = sides == "murs de 100 mm" ? 400 : 450;
        Vec[] leftFace = CrawlSweepOracle.Rectangle(2700 - play - 10, 4000, 2700 - play, 4100);
        Vec[] gapStrip = CrawlSweepOracle.Rectangle(2700 - play, 4000, 2700, 4100);
        Assert.True(oracle.Judge(leftFace).HitsFixed, "Prémisse : la paroi commence à la distance de jeu.");
        Assert.False(oracle.Judge(gapStrip).HitsFixed, "Prémisse : le jeu est libre.");

        StepRefusal lateral = sides == "murs de 100 mm" ? StepRefusal.WallOnEdge : StepRefusal.ArrivalBlocked;
        AssertSteps(
            map,
            [],
            start,
            N,
            (N, StepRefusal.None, null),
            (S, StepRefusal.None, null),
            (E, lateral, null),
            (W, lateral, null),
            (NE, sides == "murs de 100 mm" ? StepRefusal.NoPracticablePassage : StepRefusal.ArrivalBlocked, null),
            (SE, sides == "murs de 100 mm" ? StepRefusal.NoPracticablePassage : StepRefusal.ArrivalBlocked, null));
        AssertZone(map, start, N, "(2,0):24/12 (2,1):16/8 (2,2):8/4 (2,4):10/5 (2,5):20/10");

        foreach (Direction heading in new[] { NE, SE, SW, NW })
        {
            Assert.False(oracle.RestFree(start, heading), $"Prémisse : pas de place en cap {heading}.");
        }

        BattleState battle = Battle(map, [Walker(start, N)]);
        foreach (Direction target in new[] { NE, NW, E, W, S })
        {
            Assert.True(oracle.Judge(oracle.Pose(start, target is E or S ? NE : target is W ? NW : target)).HitsFixed, "Prémisse : le premier huitième finit dans la paroi.");
            UnitActionResult turn = Turn(battle, R, target);
            Assert.Equal(ActionRefusal.Blocked, turn.ActionRefusal);
            Assert.Equal((start, N, 60), (Mine(turn.State).Position, Mine(turn.State).Orientation, Mine(turn.State).Resources!.Tu));
        }
    }

    /// <summary>
    /// Couchés voisins (étude §3.3, §3.4) : alignés à une case d'intervalle, deux couchés se chevaucheraient de 300 mm (la
    /// bataille est refusée) ; à deux cases, 1 200 mm séparent les jambes du rampant de la tête du voisin : l'avance, les pas
    /// latéraux et les L qui s'en écartent sont admis, le recul est refusé (il chevaucherait de 300 mm) et le pas SW se replie
    /// sur le passage W. Côte à côte à deux colonnes, le pas latéral laisse 900 mm.
    /// </summary>
    [Fact]
    public void ProneNeighbours_At300And1200Millimetres()
    {
        TacticalMap map = Map(5, 8).Build();
        Vec[] head = CrawlSweepOracle.Body(new GridPosition(2, 3), N, Prone, Cell);
        Vec[] legs = CrawlSweepOracle.Body(new GridPosition(2, 2), N, Prone, Cell);
        List<Vec> overlap = CrawlSweepOracle.Clip(head, legs);
        (Surd minX, Surd maxX, Surd minY, Surd maxY) = CrawlSweepOracle.Bounds(overlap);
        Assert.Equal(0, (maxY - minY).CompareTo((Surd)300));
        Assert.Equal(0, (maxX - minX).CompareTo((Surd)600));
        BattleCreation refused = BattleRules.Create(NewScenario(map, [Walker(new GridPosition(2, 2), N), Other("P", new GridPosition(2, 3), N, Prone)]));
        Assert.Contains(refused.Errors, error => error.Code == BattleSetupErrorCode.ConsciousUnitsOverlap);

        OracleUnit[] behind = [new("P", new GridPosition(2, 4), N, Prone)];
        Vec[] gap = CrawlSweepOracle.Rectangle(2700, 4650, 3300, 5850);
        Assert.False(Oracle(map, behind).Judge(gap).Units.Count > 0, "Prémisse : 1 200 mm libres entre les jambes et la tête du voisin.");
        AssertSteps(
            map,
            behind,
            new GridPosition(2, 2),
            N,
            (N, StepRefusal.None, null),
            (NE, StepRefusal.None, N),
            (E, StepRefusal.None, null),
            (SE, StepRefusal.None, E),
            (S, StepRefusal.VolumeCollision, null),
            (SW, StepRefusal.None, W),
            (W, StepRefusal.None, null),
            (NW, StepRefusal.None, N));

        BattleState battle = Battle(map, [Walker(new GridPosition(2, 2), N), Other("P", new GridPosition(2, 4), N, Prone)], "P");
        ReachableZone zone = BattleRules.ComputeReachableZone(battle, Id(R));
        Assert.False(zone.Contains(new GridPosition(2, 3)), "Le recul vers le voisin est hors de la zone.");
        Assert.True(zone.Contains(new GridPosition(2, 1)) && zone.Contains(new GridPosition(1, 2)) && zone.Contains(new GridPosition(3, 2)));

        OracleUnit[] side = [new("P", new GridPosition(3, 2), N, Prone)];
        AssertSteps(map, side, new GridPosition(1, 2), N, (E, StepRefusal.None, null), (W, StepRefusal.None, null));
        Vec[] lane = CrawlSweepOracle.Rectangle(3300, 2850, 4200, 4650);
        Assert.Empty(Oracle(map, side).Judge(lane).Units);
    }

    /// <summary>
    /// Bords de carte (étude §3.4), attendus écrits à la main sur une carte de 5 × 5 (bords en x, y = −750 et 6 750) :
    /// recul au cap N depuis (2, 3), jambes en y = 7 650 ; recul au cap E depuis (1, 2), jambes en x = −1 650 ; au cap NE
    /// depuis (1, 2), pas arrière-oblique W et pas latéral NW, jambes en x = −1 950·√2/2 ≈ −1 378,9 : refusés alors que la case d'arrivée
    /// est dans la carte. Le long du bord, les pas latéraux d'un cap N restent admis ; vers l'extérieur, hors carte.
    /// </summary>
    [Fact]
    public void MapBorders_LateralAndBackwardSteps_AreRefusedWhenTheLegsWouldLeaveTheMap()
    {
        TacticalMap map = Map(5, 5).Build();
        AssertSteps(map, [], new GridPosition(2, 3), N, (S, StepRefusal.VolumeCollision, null), (E, StepRefusal.None, null), (N, StepRefusal.None, null));
        AssertSteps(map, [], new GridPosition(1, 2), E, (W, StepRefusal.VolumeCollision, null), (N, StepRefusal.None, null), (S, StepRefusal.None, null));
        AssertSteps(
            map,
            [],
            new GridPosition(1, 2),
            NE,
            (W, StepRefusal.VolumeCollision, null),
            (NW, StepRefusal.NoPracticablePassage, null),
            (SE, StepRefusal.None, E),
            (E, StepRefusal.None, null));
        AssertSteps(map, [], new GridPosition(0, 1), N, (W, StepRefusal.OutsideMap, null), (E, StepRefusal.None, null), (S, StepRefusal.None, null));
        AssertSteps(map, [], new GridPosition(4, 0), N, (E, StepRefusal.OutsideMap, null), (N, StepRefusal.OutsideMap, null), (W, StepRefusal.None, null));

        // Les jambes ne sortent pas d'une demi-case seulement : le recul au cap N depuis (2, 2) reste admis (jambes en 6 150).
        AssertSteps(map, [], new GridPosition(2, 2), N, (S, StepRefusal.None, null));
    }

    /// <summary>
    /// Cap diagonal (M9-C03) : au cap NE, en terrain ouvert, les huit pas sont admis, sans rotation, au premier passage pour
    /// les diagonales, avec le barème de la section 4 (N et E avant-obliques orthogonaux 8 TU ; NE avant diagonal 12 TU ;
    /// SE et NW latéraux diagonaux 15 TU ; S et W arrière-obliques orthogonaux 10 TU ; SW arrière diagonal 15 TU).
    /// </summary>
    [Fact]
    public void DiagonalHeading_OpenGround_EightStepsAdmitted_WithFirstPassages()
    {
        AssertSteps(
            Map(9, 9).Build(),
            [],
            Center,
            NE,
            (N, StepRefusal.None, null),
            (NE, StepRefusal.None, N),
            (E, StepRefusal.None, null),
            (SE, StepRefusal.None, E),
            (S, StepRefusal.None, null),
            (SW, StepRefusal.None, S),
            (W, StepRefusal.None, null),
            (NW, StepRefusal.None, N));
        Assert.Equal((8, 4), Expected(NE, N, TerrainType.Normal));
        Assert.Equal((12, 6), Expected(NE, NE, TerrainType.Normal));
        Assert.Equal((15, 8), Expected(NE, SE, TerrainType.Normal));
        Assert.Equal((10, 5), Expected(NE, S, TerrainType.Normal));
        Assert.Equal((15, 8), Expected(NE, SW, TerrainType.Normal));
    }

    // ================================================================================================
    // 4. Jambes
    // ================================================================================================

    /// <summary>
    /// Un obstacle que seules les jambes rencontrent bloque le pas : couché de cap N en (2, 2) (tête y ∈ [2 850, 3 000],
    /// jambes jusqu'à y = 4 650) ; case (3, 3) pour le pas latéral E ; case (2, 4), mur de l'arête sud de (2, 3) ou unité
    /// debout en (2, 4) pour le recul (jambes jusqu'à 6 150). Un obstacle devant la tête mais hors du volume balayé ne bloque
    /// pas : case (3, 1), mur de l'arête nord de (2, 2) ou unité debout en (3, 1) n'empêchent ni le latéral, ni le recul.
    /// </summary>
    [Fact]
    public void Legs_BlockBackwardAndLateralSteps_WhileObstaclesAheadOfTheHeadOutsideTheSweepDoNot()
    {
        var at = new GridPosition(2, 2);
        AssertSteps(Map(6, 7).Block(new GridPosition(3, 3)).Build(), [], at, N, (E, StepRefusal.VolumeCollision, null), (N, StepRefusal.None, null), (W, StepRefusal.None, null));
        AssertSteps(Map(6, 7).Block(new GridPosition(2, 4)).Build(), [], at, N, (S, StepRefusal.VolumeCollision, null), (E, StepRefusal.None, null));
        AssertSteps(Map(6, 7).AddWall(new GridPosition(2, 3), S, WallType.Standard).Build(), [], at, N, (S, StepRefusal.VolumeCollision, null));
        AssertSteps(Map(6, 7).Build(), [new OracleUnit("U", new GridPosition(2, 4), N, Standing)], at, N, (S, StepRefusal.VolumeCollision, null), (N, StepRefusal.None, null));
        AssertSteps(Map(6, 7).Build(), [new OracleUnit("U", new GridPosition(3, 3), E, Kneeling)], at, N, (E, StepRefusal.VolumeCollision, null));

        AssertSteps(Map(6, 7).Block(new GridPosition(3, 1)).Build(), [], at, N, (E, StepRefusal.None, null), (S, StepRefusal.None, null), (SE, StepRefusal.None, E));
        AssertSteps(Map(6, 7).Block(new GridPosition(2, 1)).Build(), [], at, N, (S, StepRefusal.None, null), (E, StepRefusal.None, null), (W, StepRefusal.None, null), (N, StepRefusal.ArrivalBlocked, null));
        AssertSteps(Map(6, 7).AddWall(at, N, WallType.Standard).Build(), [], at, N, (E, StepRefusal.None, null), (W, StepRefusal.None, null), (S, StepRefusal.None, null), (N, StepRefusal.WallOnEdge, null));
        AssertSteps(Map(6, 7).Build(), [new OracleUnit("U", new GridPosition(3, 1), N, Standing)], at, N, (E, StepRefusal.None, null), (S, StepRefusal.None, null));
    }

    /// <summary>
    /// Préfiltre de portée (étude §3.4, Dém. 3) : un mur épais de 2 000 mm sur l'arête sud de (4, 6), deux cases derrière
    /// les jambes (face nord en y = 8 750), est atteint par le recul de (4, 4) à (4, 5), jambes jusqu'à y = 9 150 ; il est à
    /// 1 250 mm du pivot d'arrivée, au-delà du rayon d'un volume centré (948,7 mm) mais en deçà de celui du couché ancré
    /// (1 677,05 mm). Il ne gêne ni le repos ni l'avance.
    /// </summary>
    [Fact]
    public void ThickWallTwoCellsBehind_IsReachedOnlyByTheLegs_AndBlocksTheBackwardStep()
    {
        TacticalMap map = Map(9, 9).AddWall(Rel(0, 2), S, Wall(2000)).Build();
        AssertSteps(map, [], Center, N, (S, StepRefusal.VolumeCollision, null), (N, StepRefusal.None, null), (E, StepRefusal.None, null), (SE, StepRefusal.None, E));
    }

    // ================================================================================================
    // 5. Coûts et orientation
    // ================================================================================================

    /// <summary>
    /// MEC-0009 section 4 : classe relative r = min(k, 8 − k) pour les 64 couples (orientation, direction), et coût de la
    /// section 4 avec le facteur de terrain et les arrondis (normal, difficile ×1,5, très difficile ×2, et +25 % pour
    /// l'ordre des arrondis), contre les tables écrites à la main : par <see cref="CrawlRules"/>, puis par le modèle de
    /// reptation du moteur, terrain d'arrivée posé sur la case visée ; l'orientation est conservée et aucune rotation n'a
    /// lieu.
    /// </summary>
    [Fact]
    public void Costs_EightHeadingsEightSteps_FourTerrains_MatchTheHandWrittenTable()
    {
        var gaps = new List<string>();
        foreach (Direction heading in Headings)
        {
            foreach (Direction step in Headings)
            {
                var relative = (RelativeDirection)"FfLbB".IndexOf(Relative(heading, step), StringComparison.Ordinal);
                if (CrawlRules.Relative(heading, step) != relative)
                {
                    gaps.Add($"classe {heading}/{step} : {CrawlRules.Relative(heading, step)}, attendu {relative}.");
                }

                foreach (TerrainType terrain in Terrains)
                {
                    (int tu, int energy) = Expected(heading, step, terrain);
                    if (Crawl.CostOf(heading, step, terrain) != new StepCost(tu, energy))
                    {
                        gaps.Add($"CrawlRules {heading}/{step}/{terrain.Name} : {Crawl.CostOf(heading, step, terrain)}, attendu {tu}/{energy}.");
                    }

                    TacticalMap map = Map(9, 9).SetTerrain(CrawlSweepOracle.Next(Center, step), terrain).Build();
                    if (Gap(Engine(map), Oracle(map), Center, heading, step) is string gap)
                    {
                        gaps.Add($"{terrain.Name} — {gap}");
                    }
                }
            }
        }

        AssertNoGap(gaps, "Barème");
    }

    /// <summary>
    /// Par l'API publique, terrain normal : pour chaque orientation et chaque direction, l'ordre vers la case voisine
    /// exécute le seul pas direct (moins cher que tout chemin de deux pas), débite le coût de la table, garde l'orientation
    /// et la posture couchée ; l'aperçu annonce le même chemin, les mêmes ressources restantes et l'orientation conservée.
    /// </summary>
    [Fact]
    public void OneStepOrders_EveryHeadingAndDirection_DebitTheTableCost_AndKeepTheOrientation()
    {
        foreach (Direction heading in Headings)
        {
            BattleState battle = Battle(Map(9, 9).Build(), [Walker(Center, heading)]);
            foreach (Direction step in Headings)
            {
                GridPosition to = CrawlSweepOracle.Next(Center, step);
                (int tu, int energy) = Expected(heading, step, TerrainType.Normal);
                WalkPreview preview = BattleRules.PreviewWalk(battle, Id(R), to);
                Assert.True(preview.Accepted, $"Aperçu {heading}/{step} : {preview.Refusal}.");
                Assert.Equal([step], preview.Path!.Steps);
                Assert.Equal((LocomotionMode.Crawl, heading, 60 - tu, 100 - energy), (preview.Mode!.Value, preview.FinalOrientation!.Value, preview.TuRemaining, preview.EnergyRemaining));

                WalkResult walk = Walk(battle, R, to);
                Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, $"Ordre {heading}/{step} : {walk.Message}");
                Assert.Equal([step], walk.Order.Path!.Steps);
                StepOutcome done = walk.Steps.Single().Outcome;
                Assert.Equal((new StepCost(tu, energy), RotationSense.None, heading), (done.Cost!.Value, done.Rotation, done.State.Orientation));
                KnownUnit unit = Mine(walk.State);
                Assert.Equal((to, heading, Posture.Prone, 60 - tu, 100 - energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
            }
        }
    }

    /// <summary>
    /// Zone asymétrique (étude §2.3) : avec 24 TU, au cap N, trois pas d'avance (24 TU) mais deux de recul seulement (20 TU ;
    /// le troisième coûterait 30) ; au cap E, de même vers l'est et l'ouest. Valeurs écrites à la main.
    /// </summary>
    [Fact]
    public void ReachableZone_IsAsymmetric_ForwardIsCheaperThanBackward()
    {
        BattleState north = Battle(Map(9, 9).Build(), [Walker(Center, N, tu: 24)]);
        ReachableZone zone = BattleRules.ComputeReachableZone(north, Id(R));
        Assert.Equal(LocomotionMode.Crawl, zone.Mode);
        Assert.Equal((24, 12), (zone.PathTo(Rel(0, -3))!.Tu, zone.PathTo(Rel(0, -3))!.Energy));
        Assert.Equal((20, 10), (zone.PathTo(Rel(0, 2))!.Tu, zone.PathTo(Rel(0, 2))!.Energy));
        Assert.False(zone.Contains(Rel(0, 3)));
        Assert.Equal((20, 10), (zone.PathTo(Rel(2, 0))!.Tu, zone.PathTo(Rel(2, 0))!.Energy));
        Assert.False(zone.Contains(Rel(3, 0)));

        BattleState east = Battle(Map(9, 9).Build(), [Walker(Center, E, tu: 24)]);
        ReachableZone eastZone = BattleRules.ComputeReachableZone(east, Id(R));
        Assert.True(eastZone.Contains(Rel(3, 0)) && !eastZone.Contains(Rel(-3, 0)) && eastZone.Contains(Rel(-2, 0)));
        Assert.Equal(24, eastZone.PathTo(Rel(3, 0))!.Tu);
    }

    // ================================================================================================
    // 6. Zone atteignable : oracle exhaustif contre le moteur
    // ================================================================================================

    private sealed record ZoneCase(
        Func<TacticalMap> Map,
        GridPosition Start,
        Direction Heading,
        int Tu,
        int Energy,
        (string Id, GridPosition Cell, Direction Heading, UnitBody Body, bool Known)[] Others);

    private static readonly Dictionary<string, ZoneCase> ZoneCases = new()
    {
        ["ouvert, cap N"] = new(() => Map(7, 7).Build(), new GridPosition(3, 3), N, 30, 100, []),
        ["ouvert, cap NE"] = new(() => Map(7, 7).Build(), new GridPosition(3, 3), NE, 36, 100, []),
        ["ouvert, cap SW, énergie limitante"] = new(() => Map(7, 7).Build(), new GridPosition(3, 3), SW, 60, 17, []),
        ["encombré, cap E"] = new(
            () => Map(8, 7).Block(new GridPosition(5, 2)).Block(new GridPosition(2, 5)).Block(new GridPosition(6, 5))
                .AddWall(new GridPosition(4, 3), N, WallType.Standard).AddWall(new GridPosition(2, 2), E, WallType.Standard)
                .AddWall(new GridPosition(5, 4), S, Wall(2000))
                .SetTerrain(new GridPosition(4, 4), TerrainType.Difficult).SetTerrain(new GridPosition(3, 2), TerrainType.VeryDifficult)
                .SetTerrain(new GridPosition(5, 3), PlusQuarter).Build(),
            new GridPosition(3, 3),
            E,
            48,
            21,
            [("H1", new GridPosition(6, 1), S, Standing, true), ("H2", new GridPosition(1, 1), E, Prone, true), ("H3", new GridPosition(4, 6), W, Prone, true)]),
        ["encombré, cap SE, inconnue ignorée"] = new(
            () => Map(7, 7).Block(new GridPosition(1, 4)).AddWall(new GridPosition(3, 5), N, WallType.Standard)
                .SetTerrain(new GridPosition(2, 2), TerrainType.Difficult).Build(),
            new GridPosition(3, 3),
            SE,
            45,
            100,
            [("K", new GridPosition(5, 4), NE, Prone, true), ("X", new GridPosition(4, 3), N, Standing, false)]),
    };

    public static TheoryData<string> ZoneCaseNames => new(ZoneCases.Keys);

    /// <summary>
    /// Z1, G3, G4 et M9-C03 : la zone de reptation de <see cref="BattleRules.ComputeReachableZone"/> est exactement celle
    /// d'une recherche exhaustive de l'oracle sur (case, TU, énergie) à orientation fixe, avec les pas de l'oracle et les
    /// coûts de la table écrite à la main, sur la vue du Joueur (unités connues seulement) ; pour chaque case, le chemin
    /// du moteur a les TU minimales puis l'énergie minimale de l'oracle, et se rejoue pas à pas sous l'oracle (pas admis,
    /// passages, coûts) ; l'aperçu garde l'orientation et annonce les passages de l'oracle et le volume final (centre et
    /// cases, caps diagonaux compris).
    /// </summary>
    [Theory]
    [MemberData(nameof(ZoneCaseNames))]
    public void ReachableZone_IsTheExhaustiveOracleZone_WithBestCosts_AndPathsReplayUnderTheOracle(string name)
    {
        ZoneCase zoneCase = ZoneCases[name];
        TacticalMap map = zoneCase.Map();
        BattleState battle = Battle(
            map,
            [Walker(zoneCase.Start, zoneCase.Heading, zoneCase.Tu, zoneCase.Energy), .. zoneCase.Others.Select(other => Other(other.Id, other.Cell, other.Heading, other.Body))],
            zoneCase.Others.Where(other => other.Known).Select(other => other.Id).ToArray());
        CrawlSweepWorld oracle = Oracle(
            map,
            zoneCase.Others.Where(other => other.Known).Select(other => new OracleUnit(other.Id, other.Cell, other.Heading, other.Body)).ToList());
        Dictionary<GridPosition, (int Tu, int Energy)> expected = oracle.Zone(
            zoneCase.Start, zoneCase.Heading, zoneCase.Tu, zoneCase.Energy, (step, to) => Expected(zoneCase.Heading, step, map.TerrainAt(to)));

        ReachableZone zone = BattleRules.ComputeReachableZone(battle, Id(R));
        Assert.True(zone.Accepted, zone.Message);
        Assert.Equal(LocomotionMode.Crawl, zone.Mode);
        Assert.True(
            zone.Cells.ToHashSet().SetEquals(expected.Keys),
            $"{name} : zone du moteur {zone.Cells.Count} cases, oracle {expected.Count} ; en trop : "
            + string.Join(" ", zone.Cells.Except(expected.Keys)) + " ; manquantes : " + string.Join(" ", expected.Keys.Except(zone.Cells)));
        Assert.True(expected.Count >= 5, $"{name} : zone trop petite pour être probante.");

        foreach (GridPosition cell in zone.Cells)
        {
            PlannedPath path = zone.PathTo(cell)!;
            Assert.True((path.Tu, path.Energy) == expected[cell], $"{name}, {cell} : coût {path.Tu}/{path.Energy}, oracle {expected[cell]}.");
            GridPosition at = zoneCase.Start;
            int tu = 0;
            int energy = 0;
            var passages = new List<Direction?>();
            foreach (Direction step in path.Steps)
            {
                (StepRefusal refusal, Direction? passage) = oracle.Step(at, zoneCase.Heading, step);
                Assert.True(refusal == StepRefusal.None, $"{name}, {cell} : pas {step} depuis {at} refusé par l'oracle ({refusal}).");
                passages.Add(passage);
                at = CrawlSweepOracle.Next(at, step);
                (int stepTu, int stepEnergy) = Expected(zoneCase.Heading, step, map.TerrainAt(at));
                tu += stepTu;
                energy += stepEnergy;
            }

            Assert.Equal((cell, path.Tu, path.Energy), (at, tu, energy));
            WalkPreview preview = zone.PreviewTo(cell);
            Assert.Equal(zoneCase.Heading, preview.FinalOrientation);
            Assert.Equal(passages, preview.Passages);
            AssertFinalVolume(preview, cell, zoneCase.Heading, name);
        }
    }

    /// <summary>
    /// Volume final annoncé par l'aperçu d'un couché (M9-C07, étendu par U2) : centre = pivot de la destination − 750 mm le
    /// long de la face (oracle) ; cases = la destination, puis sa voisine du côté opposé à la face (case des jambes, en
    /// diagonale pour un cap diagonal), convention de lecture de <see cref="BattleRules.UnitCells(KnownUnit)"/>.
    /// </summary>
    private static void AssertFinalVolume(WalkPreview preview, GridPosition cell, Direction heading, string name)
    {
        Vec center = CrawlSweepOracle.Pivot(cell, Cell) + (CrawlSweepOracle.Face(heading) * -750);
        Assert.True(
            Math.Abs(preview.FinalBodyCenter!.Value.XMm - Display(center.X)) < 1e-6 && Math.Abs(preview.FinalBodyCenter.Value.YMm - Display(center.Y)) < 1e-6,
            $"{name}, {cell} : centre final {preview.FinalBodyCenter}.");
        (int columns, int rows) = CrawlSweepOracle.Offset(heading);
        Assert.Equal([cell, new GridPosition(cell.Column - columns, cell.Row - rows)], preview.FinalCells);
    }

    /// <summary>
    /// M9-C03, A-6, A9 : pour chaque case de la zone de deux cas (ouvert au cap N ; encombré au cap E), l'ordre exécute le
    /// chemin planifié avec les passages figés, chaque pas garde l'orientation et la posture, débite son coût de table ; l'unité
    /// arrive sur la case, orientée comme au départ, avec les ressources de l'aperçu. Le volume final annoncé par l'aperçu
    /// (centre pivot + o·face, et cases) est celui de l'oracle.
    /// </summary>
    [Theory]
    [InlineData("ouvert, cap N")]
    [InlineData("encombré, cap E")]
    public void Orders_ToEveryZoneCell_FollowThePlan_KeepTheOrientation_AndDebitTheTableCosts(string name)
    {
        ZoneCase zoneCase = ZoneCases[name];
        TacticalMap map = zoneCase.Map();
        BattleState battle = Battle(
            map,
            [Walker(zoneCase.Start, zoneCase.Heading, zoneCase.Tu, zoneCase.Energy), .. zoneCase.Others.Select(other => Other(other.Id, other.Cell, other.Heading, other.Body))],
            zoneCase.Others.Where(other => other.Known).Select(other => other.Id).ToArray());
        ReachableZone zone = BattleRules.ComputeReachableZone(battle, Id(R));
        foreach (GridPosition cell in zone.Cells)
        {
            WalkPreview preview = zone.PreviewTo(cell);
            WalkResult walk = Walk(battle, R, cell);
            Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, $"{name}, {cell} : {walk.Message}");
            Assert.Equal(preview.Path!.Steps, walk.Order.Path!.Steps);
            GridPosition at = zoneCase.Start;
            for (int index = 0; index < walk.Steps.Count; index++)
            {
                WalkStepReport report = walk.Steps[index];
                Direction step = preview.Path.Steps[index];
                at = CrawlSweepOracle.Next(at, step);
                (int tu, int energy) = Expected(zoneCase.Heading, step, map.TerrainAt(at));
                Assert.Equal(preview.Passages[index], report.Passage);
                Assert.Equal(preview.Passages[index], report.Outcome.Passage);
                Assert.Equal((at, zoneCase.Heading, RotationSense.None, new StepCost(tu, energy)), (report.Outcome.State.Position, report.Outcome.State.Orientation, report.Outcome.Rotation, report.Outcome.Cost!.Value));
            }

            KnownUnit unit = Mine(walk.State);
            Assert.Equal(
                (cell, zoneCase.Heading, Posture.Prone, preview.TuRemaining, preview.EnergyRemaining),
                (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
            AssertFinalVolume(preview, cell, zoneCase.Heading, name);
        }
    }

    // ================================================================================================
    // 7. Unités cachées : obstruction par les jambes, seconde branche d'un L, rencontre, refus atomique
    // ================================================================================================

    /// <summary>
    /// M6-C12 (b), M9-C05, A9 : couché de cap N en (2, 2), Hostile debout caché en (3, 3), à côté des jambes. La
    /// planification l'ignore (vue du Joueur) et retient le pas latéral E ; à l'exécution, les jambes le chevauchent (oracle)
    /// : le pas est refusé, sans déplacement, rotation ni débit, et l'Hostile est révélé par obstruction sur la translation.
    /// Au cap de la direction (E), le même pas ne le toucherait pas (prémisse) : la détection lit le cap du rampant.
    /// </summary>
    [Fact]
    public void HiddenUnitBesideTheLegs_BlocksTheLateralStep_AndIsRevealedByObstruction()
    {
        TacticalMap map = Map(7, 7).Build();
        var start = new GridPosition(2, 2);
        var to = new GridPosition(3, 2);
        OracleUnit hidden = new("H", new GridPosition(3, 3), N, Standing);
        CrawlSweepWorld oracle = Oracle(map, [hidden]);
        Assert.True(oracle.RestFree(start, N), "Prémisse : départ libre.");
        Assert.Equal(["H"], oracle.Leg(start, to, N).Units);
        Assert.Empty(oracle.Leg(start, to, E).Units);

        BattleState battle = Battle(map, [Walker(start, N), Other("H", hidden.Cell, N, Standing)]);
        Assert.DoesNotContain(battle.ViewOf(Side.Player).Units, unit => unit.Id == Id("H"));
        WalkResult walk = Walk(battle, R, to);
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal([E], walk.Order!.Path!.Steps);
        WalkStepReport report = Assert.Single(walk.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, report.Outcome.Refusal);
        RevealedUnit revealed = Assert.Single(report.RevealedByObstruction);
        Assert.Equal((Id("H"), StepPortion.FirstTranslation), (revealed.Unit.Id, revealed.Portion));
        KnownUnit unit = Mine(walk.State);
        Assert.Equal((start, N, Posture.Prone, 60, 100), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    /// <summary>
    /// M6-C12 (b), A-6 : couché de cap N en (2, 2), Hostile debout caché en (3, 4). L'ordre vers (3, 3) (pas SE, 15 TU) est
    /// planifié par le passage E ; la première branche (2, 2) → (3, 2) est libre, la seconde (3, 2) → (3, 3) chevauche
    /// l'Hostile par les jambes (oracle) : refus, révélation sur la seconde translation, aucun débit.
    /// </summary>
    [Fact]
    public void HiddenUnitOnTheSecondLegOfAnL_IsRevealedOnTheSecondTranslation()
    {
        TacticalMap map = Map(7, 7).Build();
        var start = new GridPosition(2, 2);
        OracleUnit hidden = new("H", new GridPosition(3, 4), N, Standing);
        CrawlSweepWorld oracle = Oracle(map, [hidden]);
        Assert.Empty(oracle.Leg(start, new GridPosition(3, 2), N).Units);
        Assert.Equal(["H"], oracle.Leg(new GridPosition(3, 2), new GridPosition(3, 3), N).Units);

        BattleState battle = Battle(map, [Walker(start, N), Other("H", hidden.Cell, N, Standing)]);
        WalkResult walk = Walk(battle, R, new GridPosition(3, 3));
        Assert.Equal([SE], walk.Order!.Path!.Steps);
        WalkStepReport report = Assert.Single(walk.Steps);
        Assert.Equal(E, report.Passage);
        Assert.Equal(StepRefusal.NoPracticablePassage, report.Outcome.Refusal);
        RevealedUnit revealed = Assert.Single(report.RevealedByObstruction);
        Assert.Equal((Id("H"), StepPortion.SecondTranslation), (revealed.Unit.Id, revealed.Portion));
        Assert.Equal((start, N, 60, 100), (Mine(walk.State).Position, Mine(walk.State).Orientation, Mine(walk.State).Resources!.Tu, Mine(walk.State).Resources!.Energy));
    }

    /// <summary>
    /// M6-C13 : un Hostile caché de 600 × 2 700 mm, cap N, en (3, 4) (y ∈ [4 650, 7 350]), est touché sans chevauchement par
    /// les jambes du couché de cap N qui se décale de (2, 2) à (3, 2) (jambes en y = 4 650) : contact de t = 3/5 à la fin du
    /// pas (oracle, T_∩ = [3/5, 7/5]). Le pas est accepté et l'Hostile rencontré sur la translation. Au cap de la direction
    /// (E), il ne serait pas touché (prémisse).
    /// </summary>
    [Fact]
    public void HiddenUnitTouchedByTheLegs_IsEncounteredDuringTheTranslation()
    {
        var pillar = new UnitBody(600m, 2700m, 1800m);
        TacticalMap map = Map(7, 7).Build();
        var start = new GridPosition(2, 2);
        var to = new GridPosition(3, 2);
        Vec[] shape = CrawlSweepOracle.Body(new GridPosition(3, 4), N, pillar, Cell);
        Vec displacement = new(1500, 0);
        Assert.Equal((Surd)Rational.Of(3, 5), CrawlSweepOracle.ContactTimes(CrawlSweepOracle.Body(start, N, Prone, Cell), displacement, shape)!.Value.Lower);
        Assert.Equal((Surd)Rational.Of(7, 5), CrawlSweepOracle.ContactTimes(CrawlSweepOracle.Body(start, N, Prone, Cell), displacement, shape)!.Value.Upper);
        Assert.Empty(Oracle(map, [new OracleUnit("H", new GridPosition(3, 4), N, pillar)]).Leg(start, to, N).Units);
        Assert.Null(CrawlSweepOracle.ContactTimes(CrawlSweepOracle.Body(start, E, Prone, Cell), displacement, shape));

        BattleState battle = Battle(map, [Walker(start, N), Other("H", new GridPosition(3, 4), N, pillar)]);
        WalkResult walk = Walk(battle, R, to);
        WalkStepReport report = Assert.Single(walk.Steps);
        Assert.True(report.Outcome.Accepted, report.Outcome.Message);
        RevealedUnit met = Assert.Single(report.Encountered);
        Assert.Equal((Id("H"), StepPortion.FirstTranslation), (met.Unit.Id, met.Portion));
        Assert.Equal((to, N, 50, 95), (Mine(walk.State).Position, Mine(walk.State).Orientation, Mine(walk.State).Resources!.Tu, Mine(walk.State).Resources!.Energy));
    }

    /// <summary>
    /// Recul derrière un muret (critère U2) : couché de cap N en (2, 2) derrière un muret de 1 000 mm en (2, 1) ; un Hostile
    /// couché caché, cap S, en (2, 5), a le dos à 1 200 mm des jambes. Le recul vers (2, 3) les ferait chevaucher de 300 mm
    /// (oracle) : il est refusé sans débit, l'Hostile révélé par obstruction. Sans lui, le recul est admis (10 TU) et
    /// l'orientation conservée.
    /// </summary>
    [Fact]
    public void BackingUpBehindALowWall_LegsMeetAHiddenProneFoe_FeetToFeet()
    {
        TacticalMap map = Map(5, 8).Block(new GridPosition(2, 1), 1000).Build();
        var start = new GridPosition(2, 2);
        var back = new GridPosition(2, 3);
        OracleUnit foe = new("H", new GridPosition(2, 5), S, Prone);
        CrawlSweepWorld oracle = Oracle(map, [foe]);
        Assert.True(oracle.RestFree(start, N), "Prémisse : départ libre.");
        Assert.Equal(["H"], oracle.Leg(start, back, N).Units);
        Vec[] overlap = CrawlSweepOracle.Clip(CrawlSweepOracle.Body(foe.Cell, S, Prone, Cell), oracle.Pose(back, N)).ToArray();
        Assert.Equal(0, (CrawlSweepOracle.Bounds(overlap).MaxY - CrawlSweepOracle.Bounds(overlap).MinY).CompareTo((Surd)300));

        BattleState battle = Battle(map, [Walker(start, N), Other("H", foe.Cell, S, Prone)]);
        WalkResult walk = Walk(battle, R, back);
        WalkStepReport report = Assert.Single(walk.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, report.Outcome.Refusal);
        Assert.Equal((Id("H"), StepPortion.FirstTranslation), (report.RevealedByObstruction.Single().Unit.Id, report.RevealedByObstruction.Single().Portion));
        Assert.Equal((start, N, 60, 100), (Mine(walk.State).Position, Mine(walk.State).Orientation, Mine(walk.State).Resources!.Tu, Mine(walk.State).Resources!.Energy));

        BattleState alone = Battle(map, [Walker(start, N)]);
        WalkResult free = Walk(alone, R, back);
        Assert.True(free.Order!.Execution!.Completed, free.Message);
        Assert.Equal((back, N, 50, 95), (Mine(free.State).Position, Mine(free.State).Orientation, Mine(free.State).Resources!.Tu, Mine(free.State).Resources!.Energy));
    }

    /// <summary>
    /// A-6 (M9-C03) à l'exécution : couché de cap N en (2, 2), ordre vers (3, 3) (pas SE, arrière-oblique, 15 TU) planifié
    /// sur la vue du Joueur par le premier passage, E. Un Hostile debout caché en (3, 2), sur la case intermédiaire de ce
    /// passage, bloque sa première branche, alors que le passage S serait libre (oracle). Le passage figé n'est pas remplacé :
    /// le pas est refusé sans débit, et l'Hostile révélé par obstruction sur la première translation.
    /// </summary>
    [Fact]
    public void FrozenPassage_HiddenUnitOnThePlannedL_IsRefused_WithoutFallingBackToTheOtherL()
    {
        TacticalMap map = Map(7, 7).Build();
        var start = new GridPosition(2, 2);
        var to = new GridPosition(3, 3);
        OracleUnit hidden = new("H", new GridPosition(3, 2), N, Standing);
        CrawlSweepWorld oracle = Oracle(map, [hidden]);
        Assert.True(Oracle(map).Step(start, N, SE) == (StepRefusal.None, E), "Prémisse : sur la vue du Joueur, le pas SE passe par E.");
        Assert.False(CrawlSweepOracle.Meet(CrawlSweepOracle.Body(hidden.Cell, N, Standing, Cell), oracle.Pose(start, N)), "Prémisse : aucun contact au repos.");
        Assert.Equal(["H"], oracle.Leg(start, new GridPosition(3, 2), N).Units);
        Assert.True(oracle.PassageFree(start, S, to, N), "Prémisse : le L par S serait libre.");

        BattleState battle = Battle(map, [Walker(start, N), Other("H", hidden.Cell, N, Standing)]);
        Assert.DoesNotContain(battle.ViewOf(Side.Player).Units, unit => unit.Id == Id("H"));
        WalkResult walk = Walk(battle, R, to);
        Assert.Equal([SE], walk.Order!.Path!.Steps);
        WalkStepReport report = Assert.Single(walk.Steps);
        Assert.Equal(E, report.Passage);
        Assert.Equal(StepRefusal.NoPracticablePassage, report.Outcome.Refusal);
        RevealedUnit revealed = Assert.Single(report.RevealedByObstruction);
        Assert.Equal((Id("H"), StepPortion.FirstTranslation), (revealed.Unit.Id, revealed.Portion));
        KnownUnit unit = Mine(walk.State);
        Assert.Equal((start, N, Posture.Prone, 60, 100), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    /// <summary>
    /// Hostile caché « pilier » de 600 × 2 700 mm, sans décalage : à deux cases des jambes ou d'un côté, ses faces tombent
    /// exactement sur celles du couché, d'où des contacts sans chevauchement.
    /// </summary>
    private static readonly UnitBody Pillar = new(600m, 2700m, 1800m);

    public static TheoryData<string> HiddenKinds => new() { "debout", "couché", "pilier" };

    /// <summary>
    /// M6-C12 (b), M6-C13, M7-C07 et M9-C05, systématiquement : un Hostile (debout de cap N ; couché de caps N et SE ;
    /// pilier de caps N et E) est posé sur chaque case de la fenêtre de 7 × 7 cases autour du rampant, pour chacun des huit
    /// caps du rampant ; celui-ci (15 TU : un seul pas possible) reçoit l'ordre vers chacune des huit cases voisines, par
    /// l'API publique. Attendus de l'oracle : l'Hostile est connu dès la création si et seulement s'il touche la pose de
    /// départ (M7-C07), et la planification en tient compte ; sinon, caché, il est ignoré par la planification (pas direct,
    /// premier passage), puis, à l'exécution, révélé par obstruction sur la première translation dont le volume balayé le
    /// chevauche (pas refusé sans débit), ou rencontré sur la première translation où il est touché à un instant autre que
    /// l'instant initial du pas (T_∩ de l'oracle ; pas accepté, orientation conservée, coût de la table). Un Hostile qui
    /// chevaucherait la pose de départ est écarté (bataille invalide). Pour le temps de calcul, seuls sont joués les pas dont
    /// la boîte du balayage (pose étendue du déplacement, L compris, élargie d'un millimètre) rencontre celle de l'Hostile :
    /// les autres ne peuvent ni le chevaucher ni le toucher. Cette sélection ne décide d'aucun attendu.
    /// </summary>
    [Theory]
    [MemberData(nameof(HiddenKinds))]
    public void HiddenUnit_EveryPlacementHeadingAndStep_ObstructionAndEncounter_MatchTheOracle(string kind)
    {
        (UnitBody body, Direction[] bodyHeadings) = kind switch
        {
            "debout" => (Standing, new[] { N }),
            "couché" => (Prone, new[] { N, SE }),
            "pilier" => (Pillar, new[] { N, E }),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Genre d'Hostile inconnu."),
        };

        TacticalMap map = Map(9, 9).Build();
        CrawlSweepWorld empty = Oracle(map);
        var gaps = new List<string>();
        var outcomes = new Dictionary<string, int>();
        foreach ((int dx, int dy) in Window(3).Where(offset => offset != (0, 0)))
        {
            foreach (Direction bodyHeading in bodyHeadings)
            {
                var hidden = new OracleUnit("H", Rel(dx, dy), bodyHeading, body);
                Vec[] shape = CrawlSweepOracle.Body(hidden.Cell, bodyHeading, body, Cell);
                CrawlSweepWorld real = Oracle(map, [hidden]);
                foreach (Direction heading in Headings)
                {
                    Vec[] pose = empty.Pose(Center, heading);
                    (Surd minX, Surd maxX, Surd minY, Surd maxY) = CrawlSweepOracle.Bounds(pose);
                    List<Direction> steps = Headings.Where(step =>
                    {
                        // Boîte du balayage d'un pas vers la voisine, L compris, élargie d'un millimètre.
                        (int columns, int rows) = CrawlSweepOracle.Offset(step);
                        return !CrawlSweepOracle.BoxesApart(
                            (minX + Math.Min(0, columns * Cell) - 1, maxX + Math.Max(0, columns * Cell) + 1, minY + Math.Min(0, rows * Cell) - 1, maxY + Math.Max(0, rows * Cell) + 1),
                            CrawlSweepOracle.Bounds(shape));
                    }).ToList();
                    if (CrawlSweepOracle.InteriorsOverlap(shape, pose) || steps.Count == 0)
                    {
                        continue;
                    }

                    bool touching = CrawlSweepOracle.Meet(shape, pose);
                    BattleState battle = Battle(map, [Walker(Center, heading, tu: 15), Other("H", hidden.Cell, bodyHeading, body)]);
                    string where = $"Hostile cap {bodyHeading} en {hidden.Cell}, rampant cap {heading}";
                    if (battle.ViewOf(Side.Player).Units.Any(unit => unit.Id == Id("H")) != touching)
                    {
                        gaps.Add($"{where} : Hostile connu au départ ≠ contact au repos ({touching}).");
                        continue;
                    }

                    Tally(outcomes, touching ? "connu au repos" : "caché au départ");
                    foreach (Direction step in steps)
                    {
                        if (HiddenGap(battle, touching ? real : empty, real, shape, heading, step, touching, outcomes) is string gap)
                        {
                            gaps.Add($"{where} : {gap}");
                        }
                    }
                }
            }
        }

        AssertNoGap(gaps, $"Unités cachées « {kind} »");
        string coverage = string.Join(", ", outcomes.OrderBy(entry => entry.Key, StringComparer.Ordinal).Select(entry => $"{entry.Key} {entry.Value}"));
        string[] required = kind == "pilier"
            ? ["obstruction 1re translation", "obstruction 2de translation", "rencontre 1re translation", "rencontre 2de translation", "connu au repos", "hors zone"]
            : ["obstruction 1re translation", "obstruction 2de translation", "sans événement"];
        Assert.True(required.All(outcomes.ContainsKey), $"Couverture « {kind} » : {coverage}.");
    }

    private static void Tally(Dictionary<string, int> counts, string key) => counts[key] = counts.GetValueOrDefault(key) + 1;

    /// <summary>
    /// Écart entre l'ordre du moteur vers la voisine <paramref name="step"/> du centre et l'attendu de l'oracle (voir
    /// <see cref="HiddenUnit_EveryPlacementHeadingAndStep_ObstructionAndEncounter_MatchTheOracle"/>) ; <c>null</c> sans écart.
    /// </summary>
    private static string? HiddenGap(
        BattleState battle,
        CrawlSweepWorld planning,
        CrawlSweepWorld real,
        Vec[] shape,
        Direction heading,
        Direction step,
        bool known,
        Dictionary<string, int> outcomes)
    {
        GridPosition to = CrawlSweepOracle.Next(Center, step);
        WalkResult walk = Walk(battle, R, to);
        (StepRefusal planned, Direction? passage) = planning.Step(Center, heading, step);
        if (planned != StepRefusal.None)
        {
            // 15 TU : un chemin de deux pas coûte au moins 16 TU ; la voisine refusée en un pas est hors de la zone.
            Tally(outcomes, "hors zone");
            return walk.Refusal == BattleCommandRefusal.DestinationOutsideZone
                ? null
                : $"pas {step} : ordre « {walk.Refusal} », attendu hors zone ({planned}).";
        }

        var legs = new List<(GridPosition From, GridPosition To, StepPortion Portion)>();
        if (passage is Direction side)
        {
            GridPosition middle = CrawlSweepOracle.Next(Center, side);
            legs.Add((Center, middle, StepPortion.FirstTranslation));
            legs.Add((middle, to, StepPortion.SecondTranslation));
        }
        else
        {
            legs.Add((Center, to, StepPortion.FirstTranslation));
        }

        StepPortion? obstruction = null;
        StepPortion? meeting = null;
        if (!known)
        {
            obstruction = legs.Where(leg => real.Leg(leg.From, leg.To, heading).Units.Count > 0).Select(leg => (StepPortion?)leg.Portion).FirstOrDefault();
            for (int index = 0; obstruction is null && meeting is null && index < legs.Count; index++)
            {
                (GridPosition from, GridPosition next, StepPortion portion) = legs[index];
                Vec displacement = CrawlSweepOracle.Pivot(next, Cell) - CrawlSweepOracle.Pivot(from, Cell);
                if (CrawlSweepOracle.ContactTimes(real.Pose(from, heading), displacement, shape) is (Surd lower, Surd upper)
                    && lower.CompareTo(1) <= 0
                    && (index == 0 ? upper.Sign > 0 : upper.Sign >= 0))
                {
                    meeting = portion;
                }
            }
        }

        (int tu, int energy) = Expected(heading, step, TerrainType.Normal);
        string expected = obstruction is StepPortion blocked
            ? Describe(CrawlSweepOracle.IsDiagonal(step) ? StepRefusal.NoPracticablePassage : StepRefusal.VolumeCollision, passage, [], [blocked], Center, heading, 15, 100)
            : Describe(StepRefusal.None, passage, meeting is StepPortion met ? [met] : [], [], to, heading, 15 - tu, 100 - energy);
        Tally(outcomes, obstruction is StepPortion first ? $"obstruction {Ordinal(first)} translation"
            : meeting is StepPortion second ? $"rencontre {Ordinal(second)} translation"
            : "sans événement");

        if (!walk.Accepted || !walk.Order!.Path!.Steps.SequenceEqual([step]) || walk.Steps.Count != 1)
        {
            return $"pas {step} : ordre « {walk.Refusal} », chemin {(walk.Order?.Path is PlannedPath path ? string.Join(" ", path.Steps) : "aucun")}, attendu {expected}.";
        }

        WalkStepReport report = walk.Steps[0];
        KnownUnit unit = Mine(walk.State);
        string actual = Describe(
            report.Outcome.Refusal,
            report.Passage,
            report.Encountered.Where(revealed => revealed.Unit.Id == Id("H")).Select(revealed => revealed.Portion).ToArray(),
            report.RevealedByObstruction.Where(revealed => revealed.Unit.Id == Id("H")).Select(revealed => revealed.Portion).ToArray(),
            unit.Position,
            unit.Orientation,
            unit.Resources!.Tu,
            unit.Resources.Energy);
        bool foreign = report.Encountered.Concat(report.RevealedByObstruction).Any(revealed => revealed.Unit.Id != Id("H"));
        return actual == expected && !foreign && report.Outcome.Rotation == RotationSense.None ? null : $"pas {step} : moteur {actual}, oracle {expected}.";
    }

    private static string Ordinal(StepPortion portion) => portion == StepPortion.FirstTranslation ? "1re" : "2de";

    private static string Describe(
        StepRefusal refusal,
        Direction? passage,
        StepPortion[] encountered,
        StepPortion[] obstructed,
        GridPosition cell,
        Direction orientation,
        int tu,
        int energy) =>
        $"{refusal}, passage {passage?.ToString() ?? "—"}, rencontre [{string.Join(" ", encountered)}], "
        + $"obstruction [{string.Join(" ", obstructed)}], {cell} cap {orientation}, {tu} TU, {energy} E";

    // ================================================================================================
    // 8. Corps morts ou inconscients (ARB-B étendue à la reptation, M9-C04)
    // ================================================================================================

    /// <summary>
    /// M9-C04 (ARB-B étendue à la reptation) et M6-C13 pour un corps : couché de cap N en (2, 2) ; un corps couché de cap S
    /// en (2, 5), pieds vers les siens, ne le touche pas au repos (1 200 mm), mais un Hostile conscient à sa place bloquerait
    /// le recul vers (2, 3), qui le chevaucherait de 300 mm (oracle). (a) Corps mort connu : la zone est exactement celle de
    /// la carte nue (oracle sans unité), et l'ordre vers (2, 4), à travers le corps, s'exécute (20 TU, 10 E), orientation
    /// conservée. (b) Corps inconscient caché : le recul vers (2, 3) est accepté, et le corps, recouvert par les jambes,
    /// rencontré sur la translation.
    /// </summary>
    [Fact]
    public void Bodies_DoNotBlockTheCrawl_AndAHiddenBodyUnderTheLegsIsEncountered()
    {
        TacticalMap map = Map(5, 8).Build();
        var start = new GridPosition(2, 2);
        var bodyCell = new GridPosition(2, 5);
        CrawlSweepWorld bare = Oracle(map);
        Assert.Equal(["B"], Oracle(map, [new OracleUnit("B", bodyCell, S, Prone)]).Leg(start, new GridPosition(2, 3), N).Units);
        Assert.False(CrawlSweepOracle.Meet(CrawlSweepOracle.Body(bodyCell, S, Prone, Cell), bare.Pose(start, N)), "Prémisse : aucun contact au repos.");

        BattleState known = Battle(map, [Walker(start, N), Other("B", bodyCell, S, Prone, UnitCondition.Dead)], "B");
        ReachableZone zone = BattleRules.ComputeReachableZone(known, Id(R));
        Dictionary<GridPosition, (int Tu, int Energy)> expected = bare.Zone(start, N, 60, 100, (step, to) => Expected(N, step, map.TerrainAt(to)));
        Assert.True(zone.Cells.ToHashSet().SetEquals(expected.Keys), $"Zone : {zone.Cells.Count} cases, oracle sans unité {expected.Count}.");
        Assert.All(zone.Cells, cell => Assert.Equal(expected[cell], (zone.PathTo(cell)!.Tu, zone.PathTo(cell)!.Energy)));
        WalkResult through = Walk(known, R, new GridPosition(2, 4));
        Assert.True(through.Order!.Execution!.Completed, through.Message);
        Assert.Equal([S, S], through.Order.Path!.Steps);
        Assert.Equal((new GridPosition(2, 4), N, 40, 90), (Mine(through.State).Position, Mine(through.State).Orientation, Mine(through.State).Resources!.Tu, Mine(through.State).Resources!.Energy));

        BattleState hidden = Battle(map, [Walker(start, N), Other("B", bodyCell, S, Prone, UnitCondition.Unconscious)]);
        Assert.DoesNotContain(hidden.ViewOf(Side.Player).Units, unit => unit.Id == Id("B"));
        WalkResult back = Walk(hidden, R, new GridPosition(2, 3));
        WalkStepReport report = Assert.Single(back.Steps);
        Assert.True(report.Outcome.Accepted, report.Outcome.Message);
        RevealedUnit met = Assert.Single(report.Encountered);
        Assert.Equal((Id("B"), StepPortion.FirstTranslation), (met.Unit.Id, met.Portion));
        Assert.Empty(report.RevealedByObstruction);
        Assert.Equal((new GridPosition(2, 3), N, 50, 95), (Mine(back.State).Position, Mine(back.State).Orientation, Mine(back.State).Resources!.Tu, Mine(back.State).Resources!.Energy));
    }

    // ================================================================================================
    // Zone écrite à la main
    // ================================================================================================

    /// <summary>
    /// Zone de reptation écrite à la main, « (c,l):TU/énergie » par case, ordre canonique (ligne puis colonne) : contrôlée
    /// contre la recherche exhaustive de l'oracle (prémisse), puis contre <see cref="BattleRules.ComputeReachableZone"/>.
    /// </summary>
    private static void AssertZone(TacticalMap map, GridPosition start, Direction heading, string expected)
    {
        static string Describe(IEnumerable<(GridPosition Cell, int Tu, int Energy)> cells) =>
            string.Join(" ", cells.OrderBy(cell => cell.Cell.Row).ThenBy(cell => cell.Cell.Column).Select(cell => $"({cell.Cell.Column},{cell.Cell.Row}):{cell.Tu}/{cell.Energy}"));

        Dictionary<GridPosition, (int Tu, int Energy)> oracle = Oracle(map).Zone(start, heading, 60, 100, (step, to) => Expected(heading, step, map.TerrainAt(to)));
        Assert.Equal(expected, Describe(oracle.Select(entry => (entry.Key, entry.Value.Tu, entry.Value.Energy))));

        ReachableZone zone = BattleRules.ComputeReachableZone(Battle(map, [Walker(start, heading)]), Id(R));
        Assert.Equal(expected, Describe(zone.Cells.Select(cell => (cell, zone.PathTo(cell)!.Tu, zone.PathTo(cell)!.Energy))));
    }
}
