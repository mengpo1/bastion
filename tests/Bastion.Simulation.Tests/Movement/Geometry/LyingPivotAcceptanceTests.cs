using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Recette géométrique, au niveau du noyau seul (aucune classe de <c>Battle/</c>), du tableau du §2.4 de
/// <c>docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md</c> (colonnes « Proposé »). Couché a = 300, b = 900, pivot (la tête)
/// au centre de la case (0, 0), d = 750 ; cases de 1 500 mm, centre de la case (c, l) en (1 500c, 1 500l), x vers l'est,
/// y vers le sud ; mur = pavé de 100 mm d'épaisseur (±50) sur toute la longueur d'une arête ; unité debout = carré
/// 600 × 600 centré sur une case voisine.
/// </summary>
/// <remarks>
/// Pour chaque ligne du tableau, dans le repère de l'étude, chaque mur des arêtes entre cases de −3..3 et chaque unité
/// des cases −2..2 est DÉCIDÉ par l'oracle : hors de portée (P5), ou par <see cref="PivotKernelCheck.Rotation"/>
/// (témoin P1 si le noyau dit « chevauchement », preuve P4 sinon ; un cas indécis fait échouer) ; le noyau doit
/// concorder, puis l'ensemble des murs qui bloquent et celui des unités chevauchées sont comparés à l'affirmation de
/// l'étude. Les sept autres images par les symétries de la grille (quarts de tour, miroir) passent ensuite par le noyau
/// seul : la grille, les murs, les unités et le gabarit étant invariants, l'attendu exact de chaque image est l'image
/// du verdict certifié. « Bloquer » et « chevaucher » : intérieurs sécants à un angle de I fermé, poses extrêmes
/// comprises ; un simple contact ne bloque pas. Les murs et unités que la pose initiale chevauche déjà (l'arête
/// commune, la case arrière de départ) sont donc comptés, comme dans l'étude pour les arêtes.
/// </remarks>
public class LyingPivotAcceptanceTests(ITestOutputHelper output)
{
    private const long CellSize = 1500;
    private const long HalfCell = 750;
    private const long HalfWall = 50;
    private const long HalfUnit = 300;
    private const int WallRange = 3;
    private const int UnitRange = 2;

    /// <summary>
    /// Une ligne du tableau, dans le repère de l'étude. Les arêtes attendues sont celles issues des coins de case
    /// balayés (signes (sx, sy) du coin (750sx, 750sy)) ; <see cref="Claim.EdgeCount"/> est le nombre écrit dans
    /// l'étude ; <see cref="Claim.Units"/> les cases des unités chevauchées, case arrière de départ comprise (la pose
    /// initiale l'occupe déjà). Pour la ligne « 1 ou 2 cases voisines, selon le cas », que l'étude ne détaille pas, les
    /// cases attendues sont celles des poses cardinales traversées (case arrière de chacune), et
    /// <see cref="Claim.OneOrTwoNeighbours"/> vérifie en plus le nombre annoncé.
    /// </summary>
    private sealed record Claim(
        string Study,
        Direction Start,
        Direction End,
        RotationSense Sense,
        (int Sx, int Sy)[] SweptCorners,
        int EdgeCount,
        (int C, int L)[] Units,
        bool OneOrTwoNeighbours = false);

    private static readonly Dictionary<string, Claim> Claims = new()
    {
        ["A N→NE"] = new(
            "1/8 depuis une cardinale : les 4 arêtes issues du coin balayé ; pas la diagonale arrière",
            Direction.N, Direction.NE, RotationSense.Clockwise, [(-1, 1)], 4, [(0, 1)]),
        ["B N→E"] = new(
            "2/8 depuis une cardinale : les 4 arêtes issues du coin balayé ; la case arrière d'arrivée (W)",
            Direction.N, Direction.E, RotationSense.Clockwise, [(-1, 1)], 4, [(0, 1), (-1, 0)]),
        ["C NE→E"] = new(
            "1/8 depuis une diagonale : les 4 arêtes issues du coin balayé ; la case arrière d'arrivée (W)",
            Direction.NE, Direction.E, RotationSense.Clockwise, [(-1, 1)], 4, [(-1, 0)]),
        ["D NE→SE"] = new(
            "2/8 depuis une diagonale : 7 arêtes ; 1 ou 2 cases voisines selon le cas",
            Direction.NE, Direction.SE, RotationSense.Clockwise, [(-1, 1), (-1, -1)], 7, [(-1, 0)], OneOrTwoNeighbours: true),
        ["E N→SE"] = new(
            "3/8 depuis une cardinale : 7 arêtes ; 1 ou 2 cases voisines selon le cas",
            Direction.N, Direction.SE, RotationSense.Clockwise, [(-1, 1), (-1, -1)], 7, [(0, 1), (-1, 0)], OneOrTwoNeighbours: true),
        ["F NE→S"] = new(
            "3/8 depuis une diagonale : 7 arêtes ; 1 ou 2 cases voisines selon le cas",
            Direction.NE, Direction.S, RotationSense.Clockwise, [(-1, 1), (-1, -1)], 7, [(-1, 0), (0, -1)], OneOrTwoNeighbours: true),
        ["G N→S"] = new(
            "demi-tour depuis une cardinale : 7 arêtes, bloc 2 × 3 du côté balayé ; la case latérale balayée et la case avant",
            Direction.N, Direction.S, RotationSense.Clockwise, [(-1, 1), (-1, -1)], 7, [(0, 1), (-1, 0), (0, -1)]),
        ["H NE→SW horaire"] = new(
            "demi-tour depuis une diagonale : 10 arêtes ; les 2 cases orthogonales du côté balayé, pas la nouvelle case arrière",
            Direction.NE, Direction.SW, RotationSense.Clockwise, [(-1, 1), (-1, -1), (1, -1)], 10, [(-1, 0), (0, -1)]),
        ["I NE→SW antihoraire"] = new(
            "demi-tour depuis une diagonale : 10 arêtes ; les 2 cases orthogonales du côté balayé, pas la nouvelle case arrière",
            Direction.NE, Direction.SW, RotationSense.CounterClockwise, [(-1, 1), (1, 1), (1, -1)], 10, [(0, 1), (1, 0)]),
    };

    public static TheoryData<string> ClaimNames => new(Claims.Keys);

    [Theory]
    [MemberData(nameof(ClaimNames))]
    public void Study24_BlockingWallsAndOverlappedStandingUnits_MatchTheClaim_InTheEightGridSymmetries(string name)
    {
        Claim claim = Claims[name];

        // Cohérence des données de la ligne avec le texte de l'étude (nombre d'arêtes, bloc 2 × 3, nombre de cases).
        HashSet<Edge> claimedEdges = claim.SweptCorners.SelectMany(CornerEdges).ToHashSet();
        Assert.Equal(claim.EdgeCount, claimedEdges.Count);
        if (claim.Start == Direction.N && claim.End == Direction.S)
        {
            // « bloc 2 × 3 du côté balayé » : les 7 arêtes intérieures du bloc {−1, 0} × {−1, 0, 1}.
            Assert.True(claimedEdges.SetEquals(BlockEdges(-1, 0, -1, 1)), "les arêtes des coins balayés sont celles du bloc 2 × 3");
        }

        if (claim.OneOrTwoNeighbours)
        {
            // « 1 ou 2 cases voisines », hors case arrière de départ (S si l'on part de N ; aucune depuis une diagonale).
            Assert.InRange(claim.Units.Count(cell => claim.Start != Direction.N || cell != (0, 1)), 1, 2);
        }

        // Repère de l'étude : verdicts décidés par l'oracle, noyau concordant.
        PivotRotation rotation = Rotation(claim.Start, claim.End, claim.Sense);
        Dictionary<Edge, (bool Overlaps, int Angles)> walls =
            AllEdges().ToDictionary(edge => edge, edge => Certified(rotation, Wall(edge), $"{name}, mur {edge}"));
        Dictionary<(int C, int L), (bool Overlaps, int Angles)> units =
            NeighbourCells().ToDictionary(cell => cell, cell => Certified(rotation, Unit(cell), $"{name}, unité {cell}"));
        HashSet<Edge> blocking = walls.Where(wall => wall.Value.Overlaps).Select(wall => wall.Key).ToHashSet();
        HashSet<(int C, int L)> overlapped = units.Where(unit => unit.Value.Overlaps).Select(unit => unit.Key).ToHashSet();
        int contacts = walls.Values.Concat(units.Values).Sum(verdict => verdict.Angles);
        output.WriteLine($"{name} ({claim.Start} → {claim.End}, {claim.Sense}) : murs qui bloquent {Show(blocking)} ; "
            + $"unités chevauchées {Show(overlapped)} ; angles de contact sans chevauchement : {contacts}.");
        Assert.True(
            claimedEdges.SetEquals(blocking),
            $"ÉCART avec l'étude, {name} ({claim.Study}) : arêtes attendues {Show(claimedEdges)}, obtenues {Show(blocking)}.");
        Assert.True(
            claim.Units.ToHashSet().SetEquals(overlapped),
            $"ÉCART avec l'étude, {name} ({claim.Study}) : unités attendues {Show(claim.Units)}, obtenues {Show(overlapped)}.");

        // Sept autres images : le noyau seul, comparé à l'image exacte des verdicts certifiés.
        int images = 1;
        for (int turns = 0; turns < 4; turns++)
        {
            foreach (bool mirror in new[] { false, true })
            {
                if (turns == 0 && !mirror)
                {
                    continue;
                }

                string image = $"{name}, R{turns * 90}{(mirror ? " miroir" : string.Empty)}";
                PivotRotation mapped = Rotation(
                    MapHeading(claim.Start, turns, mirror),
                    MapHeading(claim.End, turns, mirror),
                    mirror ? Opposite(claim.Sense) : claim.Sense);
                foreach ((Edge edge, (bool Overlaps, int Angles) verdict) in walls)
                {
                    Edge target = MapEdge(edge, turns, mirror);
                    Assert.True(
                        KernelVerdict(mapped, Wall(target), $"{image}, mur {target}") == verdict,
                        $"{image}, mur {target} : le noyau ne donne pas l'image du verdict certifié de {edge} ({verdict}).");
                }

                foreach (((int C, int L) cell, (bool Overlaps, int Angles) verdict) in units)
                {
                    (int C, int L) target = MapCell(cell, turns, mirror);
                    Assert.True(
                        KernelVerdict(mapped, Unit(target), $"{image}, unité {target}") == verdict,
                        $"{image}, unité {target} : le noyau ne donne pas l'image du verdict certifié de {cell} ({verdict}).");
                }

                images++;
            }
        }

        Assert.Equal(8, images);
    }

    private static PivotRotation Rotation(Direction start, Direction end, RotationSense sense) =>
        PivotRotation.Between(V(0, 0), 300, 900, 750, start, end, sense);

    /// <summary>
    /// Verdict décidé : hors de portée (P5), le noyau doit répondre « libre », sans contact ; à portée,
    /// <see cref="PivotKernelCheck.Rotation"/> exige un témoin de chevauchement ou une preuve d'absence, et la liste
    /// exacte des contacts.
    /// </summary>
    private static (bool Overlaps, int Angles) Certified(PivotRotation rotation, Vec[] shape, string what)
    {
        if (PivotOracles.BeyondReach(rotation, shape))
        {
            (bool overlaps, int angles) = KernelVerdict(rotation, shape, what);
            Assert.False(overlaps, $"ARRÊT {what} : Q hors de portée (P5), le noyau répond « chevauchement ».");
            Assert.True(angles == 0, $"ARRÊT {what} : Q hors de portée (P5), {angles} contact(s).");
            return (false, 0);
        }

        RotationContactResult result = PivotKernelCheck.Rotation(rotation, shape, what, sampleDepth: 1, requireFreeProof: true).Result;
        return (result.Overlaps, result.Angles.Count);
    }

    /// <summary>Verdict du noyau seul : deux constructions, <c>RotationOverlaps</c> et <c>RotationContacts</c> cohérents.</summary>
    private static (bool Overlaps, int Angles) KernelVerdict(PivotRotation rotation, Vec[] shape, string what)
    {
        ConvexPolygon polygon = KernelCheck.Polygon(shape);
        RotationSense sense = KernelCheck.Sense(rotation.Sigma);
        Footprint fromPivot = PivotKernelCheck.FromPivot(rotation);
        bool overlaps = ContactGeometry.RotationOverlaps(fromPivot, rotation.EndHeading, sense, polygon);
        RotationContactResult result = ContactGeometry.RotationContacts(fromPivot, rotation.EndHeading, sense, polygon);
        Assert.True(overlaps == result.Overlaps, $"{what} : RotationOverlaps et RotationContacts divergent.");
        Assert.True(
            ContactGeometry.RotationOverlaps(PivotKernelCheck.FromCenter(rotation), rotation.EndHeading, sense, polygon) == overlaps,
            $"{what} : les deux constructions divergent.");
        return (overlaps, result.Angles.Count);
    }

    // ------------------------------------------------------------------------------------------------
    // Grille, murs, unités
    // ------------------------------------------------------------------------------------------------

    /// <summary>Arête entre deux cases voisines, normalisée (plus petite case d'abord, ordre (c, l)).</summary>
    private readonly record struct Edge((int C, int L) First, (int C, int L) Second)
    {
        public static Edge Between((int C, int L) one, (int C, int L) other) =>
            one.C < other.C || (one.C == other.C && one.L < other.L) ? new Edge(one, other) : new Edge(other, one);

        public override string ToString() => $"{First}|{Second}";
    }

    /// <summary>Toutes les arêtes entre cases voisines de −3..3 × −3..3.</summary>
    private static IEnumerable<Edge> AllEdges()
    {
        for (int c = -WallRange; c <= WallRange; c++)
        {
            for (int l = -WallRange; l <= WallRange; l++)
            {
                if (c < WallRange)
                {
                    yield return Edge.Between((c, l), (c + 1, l));
                }

                if (l < WallRange)
                {
                    yield return Edge.Between((c, l), (c, l + 1));
                }
            }
        }
    }

    /// <summary>Cases −2..2 × −2..2 autres que la case de référence.</summary>
    private static IEnumerable<(int C, int L)> NeighbourCells()
    {
        for (int c = -UnitRange; c <= UnitRange; c++)
        {
            for (int l = -UnitRange; l <= UnitRange; l++)
            {
                if (c != 0 || l != 0)
                {
                    yield return (c, l);
                }
            }
        }
    }

    /// <summary>Pavé de 100 mm d'épaisseur sur toute la longueur de l'arête.</summary>
    private static Vec[] Wall(Edge edge)
    {
        ((int c, int l), (int otherC, int _)) = (edge.First, edge.Second);
        if (otherC != c)
        {
            // Voisines est-ouest : arête verticale x = 1 500c + 750.
            long x = CellSize * c + HalfCell;
            return Shapes.Box(x - HalfWall, CellSize * l - HalfCell, x + HalfWall, CellSize * l + HalfCell);
        }

        // Voisines nord-sud : arête horizontale y = 1 500l + 750.
        long y = CellSize * l + HalfCell;
        return Shapes.Box(CellSize * c - HalfCell, y - HalfWall, CellSize * c + HalfCell, y + HalfWall);
    }

    /// <summary>Unité debout : carré 600 × 600 centré sur la case.</summary>
    private static Vec[] Unit((int C, int L) cell) =>
        Shapes.Box(CellSize * cell.C - HalfUnit, CellSize * cell.L - HalfUnit, CellSize * cell.C + HalfUnit, CellSize * cell.L + HalfUnit);

    /// <summary>Les quatre arêtes issues du coin (750sx, 750sy), commun aux cases (0, 0), (sx, 0), (0, sy), (sx, sy).</summary>
    private static IEnumerable<Edge> CornerEdges((int Sx, int Sy) corner)
    {
        (int sx, int sy) = corner;
        yield return Edge.Between((0, 0), (0, sy));
        yield return Edge.Between((sx, 0), (sx, sy));
        yield return Edge.Between((0, 0), (sx, 0));
        yield return Edge.Between((0, sy), (sx, sy));
    }

    /// <summary>Arêtes intérieures du bloc de cases [c0, c1] × [l0, l1].</summary>
    private static HashSet<Edge> BlockEdges(int c0, int c1, int l0, int l1)
    {
        var edges = new HashSet<Edge>();
        for (int c = c0; c <= c1; c++)
        {
            for (int l = l0; l <= l1; l++)
            {
                if (c < c1)
                {
                    edges.Add(Edge.Between((c, l), (c + 1, l)));
                }

                if (l < l1)
                {
                    edges.Add(Edge.Between((c, l), (c, l + 1)));
                }
            }
        }

        return edges;
    }

    // ------------------------------------------------------------------------------------------------
    // Symétries de la grille : miroir (x, y) ↦ (−x, y), puis quarts de tour (x, y) ↦ (−y, x)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le quart de tour envoie la face N (0, −1) sur (1, 0) = E : cap r ↦ r + 2, sens conservé. Le miroir envoie NE sur
    /// NW : cap r ↦ 8 − r, sens inversé.
    /// </summary>
    private static Direction MapHeading(Direction heading, int turns, bool mirror)
    {
        int rank = mirror ? (8 - (int)heading) % 8 : (int)heading;
        return (Direction)((rank + 2 * turns) % 8);
    }

    private static (int C, int L) MapCell((int C, int L) cell, int turns, bool mirror)
    {
        (int c, int l) = mirror ? (-cell.C, cell.L) : cell;
        for (int turn = 0; turn < turns; turn++)
        {
            (c, l) = (-l, c);
        }

        return (c, l);
    }

    private static Edge MapEdge(Edge edge, int turns, bool mirror) =>
        Edge.Between(MapCell(edge.First, turns, mirror), MapCell(edge.Second, turns, mirror));

    private static RotationSense Opposite(RotationSense sense) =>
        sense == RotationSense.Clockwise ? RotationSense.CounterClockwise : RotationSense.Clockwise;

    private static string Show<T>(IEnumerable<T> items) =>
        "{" + string.Join(", ", items.Select(item => item!.ToString()).OrderBy(text => text, StringComparer.Ordinal)) + "}";
}
