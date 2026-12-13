using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Oracle exact de la reptation (LOT-1U, tranche U2 ; MEC-0009, M9-C03, M9-C04, sections 8 et 9), dit « enveloppe et
/// découpage » (OE-D). Écrit par l'agent des tests géométriques, distinct du développeur du moteur, depuis la fiche, l'étude
/// LOT-1U (§3) et ses démonstrations ; aucune logique de collision du moteur n'a servi à l'écrire.
/// </summary>
/// <remarks>
/// <para>
/// <b>Méthode.</b>
/// (1) <i>Emprise</i> : rectangle de demi-largeur a et de demi-profondeur b dont le centre est décalé de o le long de la
/// face depuis le pivot, centre de la case de référence ; sommets pivot + (o ± b)·face ± a·droite, la face étant lue dans une
/// table propre à l'oracle (<see cref="Face"/>). Couché : a = 300, b = 900, o = −750 ; le corps va de 150 mm devant le
/// pivot à 1 650 mm derrière.
/// (2) <i>Translation</i> d'une case à une voisine, cap fixe : volume balayé = enveloppe convexe des deux poses extrêmes
/// (Dém. 1 de l'étude, valable pour tout déplacement), calculée par la chaîne monotone d'Andrew, sans aucune liste d'axes.
/// (3) <i>Chevauchement</i> d'intérieurs avec un obstacle convexe (case infranchissable, mur d'arête, emprise d'une unité) :
/// découpage exact de Sutherland–Hodgman de l'obstacle par l'enveloppe (demi-plans fermés), puis aire signée de la pièce :
/// non nulle si et seulement si les intérieurs se rencontrent. Le contact seul (pièce d'aire nulle) est libre (A-5).
/// (4) <i>Bords</i> : la carte est le rectangle fermé de ses cases ; le balayage la quitte, au sens des intérieurs, si et
/// seulement si l'un de ses sommets est strictement dehors.
/// (5) <i>Contacts</i> (rencontres, M6-C13) : intervalle exact T_∩ des instants où le mobile et un convexe fixe se rencontrent
/// (fermés), borné par le plus petit et le plus grand des événements « sommet sur arête », dans les deux sens.
/// (6) <i>Pas</i> (A2, A3, A-6 relus dans MEC-0003 et M9-C03) : case d'arrivée dans la carte et franchissable, mur de l'arête
/// traversée, volume ; pas diagonal en L par le premier passage praticable dans l'ordre N, E, S, W, la case intermédiaire
/// devant être franchissable et les deux arêtes traversées sans mur ; jamais de ligne droite. La ligne droite n'est
/// calculée que pour démontrer qu'un refus n'en dépend pas (<see cref="CrawlSweepWorld.StraightDiagonalFree"/>).
/// </para>
/// <para>
/// <b>Indépendance.</b> Aucun appel à <c>StepGeometry</c>, <c>Collision</c>, <c>ContactGeometry</c>, <c>Footprint</c>,
/// <c>ConvexPolygon</c>, <c>UnitFootprints</c>, <c>MovementModel</c> ni <c>PhysicalDetection</c>. Le moteur décide par axes
/// séparateurs (obstacles fixes) et par intervalles de temps calculés axe par axe (D-5′, unités) ; l'oracle n'emploie ni
/// l'un ni l'autre, et ne contient aucun préfiltre de portée : son seul filtre écarte un obstacle dont la boîte englobante
/// exacte, calculée sur ses sommets, est disjointe ou tangente de celle du balayage. Sont partagés : les nombres exacts du
/// dépôt (<see cref="Rational"/>, <see cref="Surd"/>, <see cref="Vec"/>, mode commun couvert par
/// <c>KernelBoundaryTests.CommonMode_SurdSignAndCompareTo_MatchDirectBigIntegerEvaluation</c>), la lecture des données
/// (<see cref="TacticalMap"/> : dimensions, cases infranchissables, murs ; <see cref="UnitBody"/> : dimensions et
/// décalage) et l'énumération <see cref="StepRefusal"/>, utilisée comme simple étiquette. Un relecteur indépendant peut
/// prendre un oracle différent de celui-ci : O3 (<c>ExactOracles.MinkowskiTimes</c>, différence de Minkowski coupée par la
/// droite du déplacement) ou un test d'axes séparateurs complet.
/// </para>
/// <para>Aucune virgule flottante, aucune tolérance : toute décision passe par un signe exact.</para>
/// </remarks>
internal static class CrawlSweepOracle
{
    /// <summary>√2 / 2, exact.</summary>
    private static readonly Surd H = new(Rational.Zero, Rational.Half);

    /// <summary>
    /// Vecteur unitaire de face du cap (x vers l'est, y vers le sud ; le nord est −y). Table écrite à la main pour l'oracle.
    /// </summary>
    public static Vec Face(Direction heading) => heading switch
    {
        Direction.N => new Vec(0, -1),
        Direction.NE => new Vec(H, -H),
        Direction.E => new Vec(1, 0),
        Direction.SE => new Vec(H, H),
        Direction.S => new Vec(0, 1),
        Direction.SW => new Vec(-H, H),
        Direction.W => new Vec(-1, 0),
        Direction.NW => new Vec(-H, -H),
        _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Cap inconnu."),
    };

    /// <summary>Vecteur unitaire de la droite du cap : la face tournée d'un quart de tour dans le sens horaire à l'écran.</summary>
    public static Vec Right(Direction heading)
    {
        Vec face = Face(heading);
        return new Vec(-face.Y, face.X);
    }

    /// <summary>Décalage d'un pas dans la direction donnée, en colonnes et en lignes (table propre à l'oracle).</summary>
    public static (int Columns, int Rows) Offset(Direction direction) => direction switch
    {
        Direction.N => (0, -1),
        Direction.NE => (1, -1),
        Direction.E => (1, 0),
        Direction.SE => (1, 1),
        Direction.S => (0, 1),
        Direction.SW => (-1, 1),
        Direction.W => (-1, 0),
        Direction.NW => (-1, -1),
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Direction inconnue."),
    };

    public static GridPosition Next(GridPosition cell, Direction direction)
    {
        (int columns, int rows) = Offset(direction);
        return new GridPosition(cell.Column + columns, cell.Row + rows);
    }

    public static bool IsDiagonal(Direction direction) => direction is Direction.NE or Direction.SE or Direction.SW or Direction.NW;

    /// <summary>Passages d'un pas diagonal dans l'ordre de priorité N, E, S, W (A3), écrits à la main.</summary>
    public static (Direction First, Direction Second) Passages(Direction diagonal) => diagonal switch
    {
        Direction.NE => (Direction.N, Direction.E),
        Direction.SE => (Direction.E, Direction.S),
        Direction.SW => (Direction.S, Direction.W),
        Direction.NW => (Direction.N, Direction.W),
        _ => throw new ArgumentOutOfRangeException(nameof(diagonal), diagonal, "Seul un pas diagonal a des passages."),
    };

    /// <summary>Direction orthogonale de la case <paramref name="from"/> à sa voisine <paramref name="to"/>.</summary>
    public static Direction Between(GridPosition from, GridPosition to) => (to.Column - from.Column, to.Row - from.Row) switch
    {
        (0, -1) => Direction.N,
        (1, 0) => Direction.E,
        (0, 1) => Direction.S,
        (-1, 0) => Direction.W,
        _ => throw new ArgumentException($"Cases {from} et {to} non voisines orthogonales."),
    };

    /// <summary>Centre exact de la case : pivot d'une unité ancrée sur elle.</summary>
    public static Vec Pivot(GridPosition cell, int cellWidthMm) =>
        new((long)cell.Column * cellWidthMm, (long)cell.Row * cellWidthMm);

    /// <summary>
    /// Sommets de l'emprise ancrée sur <paramref name="cell"/> au cap <paramref name="heading"/> : avant-droit, arrière-droit,
    /// arrière-gauche, avant-gauche ; pivot + (o ± b)·face ± a·droite.
    /// </summary>
    public static Vec[] Body(GridPosition cell, Direction heading, UnitBody body, int cellWidthMm)
    {
        Vec pivot = Pivot(cell, cellWidthMm);
        Vec face = Face(heading);
        Vec right = Right(heading);
        Surd halfWidth = Rational.Of(body.WidthMm, 2);
        Surd front = Rational.Of((2L * body.ForwardOffsetMm) + body.DepthMm, 2);
        Surd back = Rational.Of((2L * body.ForwardOffsetMm) - body.DepthMm, 2);
        return
        [
            pivot + (face * front) + (right * halfWidth),
            pivot + (face * back) + (right * halfWidth),
            pivot + (face * back) - (right * halfWidth),
            pivot + (face * front) - (right * halfWidth),
        ];
    }

    /// <summary>Rectangle aligné fermé [minX, maxX] × [minY, maxY], sommets dans l'ordre.</summary>
    public static Vec[] Rectangle(Rational minX, Rational minY, Rational maxX, Rational maxY) =>
        [new Vec(minX, minY), new Vec(maxX, minY), new Vec(maxX, maxY), new Vec(minX, maxY)];

    public static Vec[] Translate(IReadOnlyList<Vec> polygon, Vec offset) => polygon.Select(point => point + offset).ToArray();

    /// <summary>Enveloppe convexe stricte (chaîne monotone d'Andrew) : sommets sans doublon ni alignement, sens constant.</summary>
    public static Vec[] Hull(IEnumerable<Vec> points)
    {
        List<Vec> sorted = points.ToList();
        sorted.Sort((p, q) =>
        {
            int byX = p.X.CompareTo(q.X);
            return byX != 0 ? byX : p.Y.CompareTo(q.Y);
        });
        var hull = new List<Vec>();
        foreach (Vec point in sorted)
        {
            while (hull.Count >= 2 && Turn(hull[^2], hull[^1], point) <= 0)
            {
                hull.RemoveAt(hull.Count - 1);
            }

            hull.Add(point);
        }

        int lower = hull.Count;
        for (int index = sorted.Count - 2; index >= 0; index--)
        {
            Vec point = sorted[index];
            while (hull.Count > lower && Turn(hull[^2], hull[^1], point) <= 0)
            {
                hull.RemoveAt(hull.Count - 1);
            }

            hull.Add(point);
        }

        hull.RemoveAt(hull.Count - 1);
        if (hull.Count < 3)
        {
            throw new InvalidOperationException("Oracle : enveloppe d'aire nulle.");
        }

        return hull.ToArray();
    }

    /// <summary>Volume balayé par la translation du polygone convexe <paramref name="start"/> de <paramref name="displacement"/>.</summary>
    public static Vec[] Swept(IReadOnlyList<Vec> start, Vec displacement) => Hull(start.Concat(Translate(start, displacement)));

    /// <summary>Double de l'aire signée.</summary>
    public static Surd TwiceArea(IReadOnlyList<Vec> polygon)
    {
        Surd sum = Surd.Zero;
        for (int index = 0; index < polygon.Count; index++)
        {
            sum += polygon[index].Cross(polygon[(index + 1) % polygon.Count]);
        }

        return sum;
    }

    /// <summary>
    /// Sutherland–Hodgman exact : partie du polygone convexe <paramref name="subject"/> contenue dans le polygone convexe
    /// <paramref name="convex"/> (demi-plans fermés). Vide si et seulement si les deux convexes fermés sont disjoints.
    /// </summary>
    public static List<Vec> Clip(IReadOnlyList<Vec> subject, IReadOnlyList<Vec> convex)
    {
        int orientation = TwiceArea(convex).Sign;
        if (orientation == 0)
        {
            throw new InvalidOperationException("Oracle : polygone de découpe d'aire nulle.");
        }

        var current = new List<Vec>(subject);
        for (int index = 0; index < convex.Count && current.Count > 0; index++)
        {
            Vec start = convex[index];
            Vec edge = convex[(index + 1) % convex.Count] - start;
            var next = new List<Vec>(current.Count + 2);
            for (int vertex = 0; vertex < current.Count; vertex++)
            {
                Vec here = current[vertex];
                Vec there = current[(vertex + 1) % current.Count];
                Surd hereSide = Side(edge, here - start, orientation);
                Surd thereSide = Side(edge, there - start, orientation);
                if (hereSide.Sign >= 0)
                {
                    next.Add(here);
                }

                if (hereSide.Sign * thereSide.Sign < 0)
                {
                    next.Add(here + ((there - here) * (hereSide / (hereSide - thereSide))));
                }
            }

            current = next;
        }

        return current;
    }

    /// <summary>Les intérieurs des deux convexes se rencontrent-ils ? (pièce commune d'aire non nulle)</summary>
    public static bool InteriorsOverlap(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second) =>
        TwiceArea(Clip(first, second)).Sign != 0;

    /// <summary>Les deux convexes fermés se rencontrent-ils, par contact ou par chevauchement ?</summary>
    public static bool Meet(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second) => Clip(first, second).Count > 0;

    /// <summary>
    /// Intervalle fermé T_∩ = [t₀, t₁] des instants t (réels) où <paramref name="moving"/> + t·<paramref name="displacement"/>
    /// rencontre <paramref name="fixedShape"/> (fermés), ou <c>null</c> s'il est vide. Ses bornes sont des instants de contact
    /// sans chevauchement, où un sommet de l'un est sur une arête de l'autre : ce sont le plus petit et le plus grand des
    /// événements « sommet sur arête » (sommets du mobile contre les arêtes fixes, sommets fixes contre les arêtes mobiles).
    /// Une arête parallèle au déplacement est ignorée : ses extrémités sont atteintes par les arêtes voisines, non
    /// parallèles. Les deux polygones doivent être strictement convexes.
    /// </summary>
    public static (Surd Lower, Surd Upper)? ContactTimes(IReadOnlyList<Vec> moving, Vec displacement, IReadOnlyList<Vec> fixedShape)
    {
        Surd? lower = null;
        Surd? upper = null;
        foreach (Surd time in Events(moving, displacement, fixedShape).Concat(Events(fixedShape, new Vec(-displacement.X, -displacement.Y), moving)))
        {
            lower = lower is Surd low ? Surd.Min(low, time) : time;
            upper = upper is Surd high ? Surd.Max(high, time) : time;
        }

        return lower is Surd first && upper is Surd last ? (first, last) : null;
    }

    /// <summary>Boîte englobante exacte d'un polygone.</summary>
    public static (Surd MinX, Surd MaxX, Surd MinY, Surd MaxY) Bounds(IReadOnlyList<Vec> polygon)
    {
        Surd minX = polygon[0].X;
        Surd maxX = minX;
        Surd minY = polygon[0].Y;
        Surd maxY = minY;
        foreach (Vec point in polygon)
        {
            minX = Surd.Min(minX, point.X);
            maxX = Surd.Max(maxX, point.X);
            minY = Surd.Min(minY, point.Y);
            maxY = Surd.Max(maxY, point.Y);
        }

        return (minX, maxX, minY, maxY);
    }

    /// <summary>
    /// Les boîtes sont-elles disjointes ou seulement tangentes ? Alors les intérieurs des polygones ne peuvent pas se
    /// rencontrer (ils sont inclus dans les intérieurs des boîtes).
    /// </summary>
    public static bool BoxesApart(
        (Surd MinX, Surd MaxX, Surd MinY, Surd MaxY) first,
        (Surd MinX, Surd MaxX, Surd MinY, Surd MaxY) second) =>
        first.MaxX.CompareTo(second.MinX) <= 0
        || second.MaxX.CompareTo(first.MinX) <= 0
        || first.MaxY.CompareTo(second.MinY) <= 0
        || second.MaxY.CompareTo(first.MinY) <= 0;

    private static IEnumerable<Surd> Events(IReadOnlyList<Vec> points, Vec velocity, IReadOnlyList<Vec> polygon)
    {
        foreach (Vec point in points)
        {
            for (int index = 0; index < polygon.Count; index++)
            {
                // point + t·velocity = q₁ + s·(q₂ − q₁), s ∈ [0, 1] : t = (d × e) / (v × e), s = (d × v) / (v × e), d = q₁ − point.
                Vec origin = polygon[index];
                Vec edge = polygon[(index + 1) % polygon.Count] - origin;
                Surd denominator = velocity.Cross(edge);
                if (denominator.Sign == 0)
                {
                    continue;
                }

                Vec gap = origin - point;
                Surd along = gap.Cross(velocity) / denominator;
                if (along.Sign >= 0 && along.CompareTo(1) <= 0)
                {
                    yield return gap.Cross(edge) / denominator;
                }
            }
        }
    }

    private static Surd Side(Vec edge, Vec relative, int orientation)
    {
        Surd cross = edge.Cross(relative);
        return orientation > 0 ? cross : -cross;
    }

    private static int Turn(Vec origin, Vec first, Vec second) => (first - origin).Cross(second - origin).Sign;
}

/// <summary>Unité vue par l'oracle : identifiant, case de référence, cap et volume (ancrage du LOT-1T).</summary>
internal sealed record OracleUnit(string Id, GridPosition Cell, Direction Heading, UnitBody Body);

/// <summary>Verdict d'une portion de translation : sortie de carte, obstacle fixe chevauché, unités chevauchées.</summary>
internal sealed record OracleLeg(bool LeavesMap, bool HitsFixed, IReadOnlyList<string> Units)
{
    public bool Free => !LeavesMap && !HitsFixed && Units.Count == 0;
}

/// <summary>
/// Monde de l'oracle : une carte (cases infranchissables, murs d'arête, bords), des unités immobiles et le volume du rampant,
/// de cap fixe. Toutes les décisions passent par <see cref="CrawlSweepOracle"/>. Les portions calculées sont gardées en
/// mémoire par (départ, arrivée, cap).
/// </summary>
internal sealed class CrawlSweepWorld
{
    private readonly TacticalMap _map;
    private readonly UnitBody _walker;
    private readonly int _width;
    private readonly Rational _minX;
    private readonly Rational _minY;
    private readonly Rational _maxX;
    private readonly Rational _maxY;
    private readonly List<(Vec[] Shape, (Surd, Surd, Surd, Surd) Box)> _fixed = [];
    private readonly List<(string Id, Vec[] Shape, (Surd, Surd, Surd, Surd) Box)> _units = [];
    private readonly Dictionary<(GridPosition, GridPosition, Direction), OracleLeg> _legs = [];

    public CrawlSweepWorld(TacticalMap map, UnitBody walker, IEnumerable<OracleUnit>? units = null)
    {
        _map = map;
        _walker = walker;
        _width = map.CellWidthMm;
        Rational half = Rational.Of(_width, 2);
        _minX = -half;
        _minY = -half;
        _maxX = ((long)(map.Columns - 1) * _width) + half;
        _maxY = ((long)(map.Rows - 1) * _width) + half;

        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                var cell = new GridPosition(column, row);
                Rational x = (long)column * _width;
                Rational y = (long)row * _width;
                if (map.IsBlocked(cell))
                {
                    AddFixed(CrawlSweepOracle.Rectangle(x - half, y - half, x + half, y + half));
                }

                // Mur sur l'arête est ou sud de la case : pavé centré sur l'arête, de toute sa longueur, de son épaisseur.
                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    Rational thickness = Rational.Of(east.ThicknessMm, 2);
                    AddFixed(CrawlSweepOracle.Rectangle(x + half - thickness, y - half, x + half + thickness, y + half));
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    Rational thickness = Rational.Of(south.ThicknessMm, 2);
                    AddFixed(CrawlSweepOracle.Rectangle(x - half, y + half - thickness, x + half, y + half + thickness));
                }
            }
        }

        foreach (OracleUnit unit in units ?? [])
        {
            Vec[] shape = CrawlSweepOracle.Body(unit.Cell, unit.Heading, unit.Body, _width);
            _units.Add((unit.Id, shape, CrawlSweepOracle.Bounds(shape)));
        }
    }

    public TacticalMap Map => _map;

    public bool Inside(GridPosition cell) =>
        cell.Column >= 0 && cell.Column < _map.Columns && cell.Row >= 0 && cell.Row < _map.Rows;

    public bool Blocked(GridPosition cell) => _map.IsBlocked(cell);

    public bool Wall(GridPosition cell, Direction side) => _map.WallBetween(cell, side) is not null;

    /// <summary>Le polygone sort-il de la carte, au sens des intérieurs (un sommet strictement dehors) ?</summary>
    public bool LeavesMap(IReadOnlyList<Vec> polygon) => polygon.Any(point =>
        point.X.CompareTo(_minX) < 0 || point.X.CompareTo(_maxX) > 0 || point.Y.CompareTo(_minY) < 0 || point.Y.CompareTo(_maxY) > 0);

    /// <summary>Verdict d'un polygone convexe quelconque contre la carte et les unités du monde.</summary>
    public OracleLeg Judge(IReadOnlyList<Vec> polygon)
    {
        (Surd, Surd, Surd, Surd) box = CrawlSweepOracle.Bounds(polygon);
        bool hitsFixed = _fixed.Any(obstacle =>
            !CrawlSweepOracle.BoxesApart(box, obstacle.Box) && CrawlSweepOracle.InteriorsOverlap(obstacle.Shape, polygon));
        List<string> units = _units
            .Where(unit => !CrawlSweepOracle.BoxesApart(box, unit.Box) && CrawlSweepOracle.InteriorsOverlap(unit.Shape, polygon))
            .Select(unit => unit.Id)
            .ToList();
        return new OracleLeg(LeavesMap(polygon), hitsFixed, units);
    }

    /// <summary>Emprise au repos du rampant ancrée sur <paramref name="cell"/> au cap donné.</summary>
    public Vec[] Pose(GridPosition cell, Direction heading) => CrawlSweepOracle.Body(cell, heading, _walker, _width);

    /// <summary>Le rampant tient-il au repos sur la case, au cap donné ?</summary>
    public bool RestFree(GridPosition cell, Direction heading) => Inside(cell) && !Blocked(cell) && Judge(Pose(cell, heading)).Free;

    /// <summary>Translation du rampant de <paramref name="from"/> à la case voisine <paramref name="to"/>, au cap fixe.</summary>
    public OracleLeg Leg(GridPosition from, GridPosition to, Direction heading)
    {
        if (!_legs.TryGetValue((from, to, heading), out OracleLeg? leg))
        {
            Vec[] start = Pose(from, heading);
            leg = Judge(CrawlSweepOracle.Swept(start, CrawlSweepOracle.Pivot(to, _width) - CrawlSweepOracle.Pivot(from, _width)));
            _legs[(from, to, heading)] = leg;
        }

        return leg;
    }

    /// <summary>
    /// Pas de reptation au cap fixe <paramref name="heading"/> : motif de refus dans l'ordre des contrôles (hors carte, case
    /// d'arrivée infranchissable, puis mur de l'arête et volume pour un pas orthogonal, passages pour un pas diagonal) et
    /// passage retenu pour un pas diagonal admis.
    /// </summary>
    public (StepRefusal Refusal, Direction? Passage) Step(GridPosition from, Direction heading, Direction direction)
    {
        GridPosition to = CrawlSweepOracle.Next(from, direction);
        if (!Inside(to))
        {
            return (StepRefusal.OutsideMap, null);
        }

        if (Blocked(to))
        {
            return (StepRefusal.ArrivalBlocked, null);
        }

        if (!CrawlSweepOracle.IsDiagonal(direction))
        {
            if (Wall(from, direction))
            {
                return (StepRefusal.WallOnEdge, null);
            }

            return Leg(from, to, heading).Free ? (StepRefusal.None, null) : (StepRefusal.VolumeCollision, null);
        }

        (Direction first, Direction second) = CrawlSweepOracle.Passages(direction);
        foreach (Direction passage in new[] { first, second })
        {
            if (PassageFree(from, passage, to, heading))
            {
                return (StepRefusal.None, passage);
            }
        }

        return (StepRefusal.NoPracticablePassage, null);
    }

    /// <summary>
    /// Passage en L : case intermédiaire dans la carte et franchissable, aucun mur sur les deux arêtes traversées, et les
    /// deux translations libres.
    /// </summary>
    public bool PassageFree(GridPosition from, Direction passage, GridPosition to, Direction heading)
    {
        GridPosition middle = CrawlSweepOracle.Next(from, passage);
        if (!Inside(middle) || Blocked(middle))
        {
            return false;
        }

        Direction secondLeg = CrawlSweepOracle.Between(middle, to);
        if (Wall(from, passage) || Wall(middle, secondLeg))
        {
            return false;
        }

        return Leg(from, middle, heading).Free && Leg(middle, to, heading).Free;
    }

    /// <summary>
    /// Diagonale en ligne droite (exclue par L1 et M9-C03) : volume balayé par la translation directe, cap fixe, libre de la
    /// carte et des unités ? Sert seulement à montrer qu'un refus du L ne dépend pas d'elle.
    /// </summary>
    public bool StraightDiagonalFree(GridPosition from, Direction diagonal, Direction heading)
    {
        GridPosition to = CrawlSweepOracle.Next(from, diagonal);
        Vec[] start = Pose(from, heading);
        return Judge(CrawlSweepOracle.Swept(start, CrawlSweepOracle.Pivot(to, _width) - CrawlSweepOracle.Pivot(from, _width))).Free;
    }

    /// <summary>
    /// Zone exhaustive à cap fixe : tous les états (case, TU dépensées, énergie dépensée) atteignables pas à pas avec les
    /// pas admis par l'oracle et les coûts donnés, dans les budgets ; pour chaque case autre que le départ, le meilleur coût
    /// (TU minimales, puis énergie minimale parmi elles). Recherche complète, sans élagage : exacte même quand l'énergie
    /// limite.
    /// </summary>
    public Dictionary<GridPosition, (int Tu, int Energy)> Zone(
        GridPosition start, Direction heading, int tu, int energy, Func<Direction, GridPosition, (int Tu, int Energy)> cost)
    {
        var seen = new HashSet<(GridPosition, int, int)> { (start, 0, 0) };
        var pending = new Queue<(GridPosition Cell, int Tu, int Energy)>();
        pending.Enqueue((start, 0, 0));
        var best = new Dictionary<GridPosition, (int Tu, int Energy)>();
        while (pending.TryDequeue(out (GridPosition Cell, int Tu, int Energy) state))
        {
            if (state.Cell != start
                && (!best.TryGetValue(state.Cell, out (int Tu, int Energy) known)
                    || state.Tu < known.Tu
                    || (state.Tu == known.Tu && state.Energy < known.Energy)))
            {
                best[state.Cell] = (state.Tu, state.Energy);
            }

            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                if (Step(state.Cell, heading, direction).Refusal != StepRefusal.None)
                {
                    continue;
                }

                GridPosition to = CrawlSweepOracle.Next(state.Cell, direction);
                (int stepTu, int stepEnergy) = cost(direction, to);
                (GridPosition, int, int) next = (to, state.Tu + stepTu, state.Energy + stepEnergy);
                if (next.Item2 <= tu && next.Item3 <= energy && seen.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }

        return best;
    }

    private void AddFixed(Vec[] shape) => _fixed.Add((shape, CrawlSweepOracle.Bounds(shape)));
}
