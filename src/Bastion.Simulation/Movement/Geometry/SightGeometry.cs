using System.Numerics;
using System.Runtime.CompilerServices;

namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Point de l'espace, en millimètres : x vers l'est et y vers le sud dans ℚ(√2), comme les coins d'une emprise orientée ;
/// z vers le haut depuis le sol, rationnel.
/// </summary>
internal readonly record struct Point3(Surd X, Surd Y, Rational Z);

/// <summary>
/// Prisme droit opaque (MEC-0007, M7-C05) : base fermée alignée [MinX, MaxX] × [MinY, MaxY], de hauteur
/// <see cref="HeightMm"/> depuis le sol. Un obstacle a une base d'intérieur non vide : case infranchissable (sa case
/// entière, hauteur <c>BlockHeightMm</c>) ou mur (pavé de <see cref="StepGeometry"/>, hauteur pleine). Une jonction est
/// l'intersection des bases fermées de deux obstacles qui se touchent sans se chevaucher : un segment ou un point, de la
/// hauteur du plus bas des deux.
/// </summary>
/// <remarks>
/// La ligne de vue traverse un prisme si un instant intérieur du segment a sa projection dans l'intérieur relatif de la
/// base et sa hauteur strictement sous celle du prisme. L'intérieur relatif d'une base est le produit de ceux de ses deux
/// intervalles : un intervalle non dégénéré donne l'intervalle ouvert, un intervalle réduit à un point donne ce point.
/// On retrouve ainsi l'intérieur strict d'un obstacle (a), le segment sans ses extrémités ou le point d'une jonction (b).
/// Les bornes sont des demi-millimètres entiers (largeur de case paire, épaisseurs entières) : elles sont aussi gardées
/// doublées, en entiers, pour les préfiltres.
/// </remarks>
internal sealed class VisualPrism
{
    internal VisualPrism(Rational minX, Rational minY, Rational maxX, Rational maxY, int heightMm, bool isJunction)
    {
        MinX = minX;
        MinY = minY;
        MaxX = maxX;
        MaxY = maxY;
        HeightMm = heightMm;
        IsJunction = isJunction;
        MinX2 = SightGeometry.Doubled(minX);
        MinY2 = SightGeometry.Doubled(minY);
        MaxX2 = SightGeometry.Doubled(maxX);
        MaxY2 = SightGeometry.Doubled(maxY);
    }

    internal Rational MinX { get; }

    internal Rational MinY { get; }

    internal Rational MaxX { get; }

    internal Rational MaxY { get; }

    internal int HeightMm { get; }

    /// <summary>Jonction de deux obstacles jointifs (M7-C05 (b)) plutôt qu'obstacle (M7-C05 (a)).</summary>
    internal bool IsJunction { get; }

    /// <summary>Bornes doublées, en demi-millimètres entiers.</summary>
    internal long MinX2 { get; }

    internal long MinY2 { get; }

    internal long MaxX2 { get; }

    internal long MaxY2 { get; }

    public override string ToString() =>
        $"{(IsJunction ? "jonction" : "obstacle")} [{MinX}, {MaxX}] × [{MinY}, {MaxY}] h {HeightMm}";
}

/// <summary>
/// Ligne de vue tridimensionnelle exacte (MEC-0007, M7-C05 ; extension ciblée du noyau autorisée par le mandat LOT-1T,
/// §6), dans le repère de <see cref="StepGeometry"/> : x vers l'est, y vers le sud, centre de la case (c, l) en
/// (c × W, l × W), z vers le haut depuis le sol. Construite une fois par carte : prismes des obstacles visuels (cases
/// infranchissables à leur hauteur, murs à la hauteur pleine sur le pavé de <see cref="StepGeometry"/>), jonctions des
/// obstacles jointifs et index par case. Les unités et les corps ne masquent pas la vue. Arithmétique exacte, dans ℚ(√2)
/// (<see cref="Surd"/>) : aucune tolérance, aucune virgule flottante.
/// </summary>
/// <remarks>
/// Le segment S(t) = E + t (P − E), t ∈ [0, 1], est bloqué si et seulement s'il existe t ∈ ]0, 1[ et un prisme dont
/// l'intérieur relatif de la base contient la projection de S(t), avec z(t) strictement sous la hauteur du prisme
/// (<see cref="VisualPrism"/>). Chaque condition est linéaire en t : une inégalité stricte définit une demi-droite
/// ouverte, une égalité (axe dégénéré d'une jonction) un instant unique ; leur intersection avec ]0, 1[ se calcule
/// exactement. Frôler un obstacle (face, arête, coin, ras du dessus) ne bloque donc pas ; passer entre deux obstacles
/// jointifs, sous le plus bas des deux, bloque.
/// </remarks>
internal sealed class SightGeometry
{
    private static readonly ConditionalWeakTable<TacticalMap, SightGeometry> Cache = new();

    /// <summary>Encadrement rationnel de √2 : 140/99 &lt; √2 &lt; 99/70, pour les seuls préfiltres en entiers.</summary>
    private static readonly Rational Root2Below = Rational.Of(140, 99);

    private static readonly Rational Root2Above = Rational.Of(99, 70);

    private readonly int _cellWidth;
    private readonly int _columns;
    private readonly int _rows;
    private readonly VisualPrism[] _prisms;
    private readonly int[][] _byCell;

    private SightGeometry(TacticalMap map)
    {
        _cellWidth = map.CellWidthMm;
        _columns = map.Columns;
        _rows = map.Rows;
        List<VisualPrism> obstacles = Obstacles(map);
        List<int>[] obstacleCells = Index(obstacles);
        var prisms = new List<VisualPrism>(obstacles);
        prisms.AddRange(Junctions(obstacles, obstacleCells));
        _prisms = [.. prisms];
        _byCell = Array.ConvertAll(Index(prisms), cell => cell.ToArray());
    }

    /// <summary>Géométrie de vue de la carte, construite à la première demande puis réutilisée (carte immuable).</summary>
    internal static SightGeometry Of(TacticalMap map) => Cache.GetValue(map, static built => new SightGeometry(built));

    /// <summary>Obstacles visuels puis jonctions, dans l'ordre de construction.</summary>
    internal IReadOnlyList<VisualPrism> Prisms => _prisms;

    /// <summary>
    /// Le segment de l'œil <paramref name="eye"/> au point visé <paramref name="target"/> est-il bloqué (M7-C05) ? Seuls
    /// les prismes des cases que touche la boîte englobante du segment sont examinés ; un préfiltre exact en entiers
    /// (séparation du segment et de la base, ou base entièrement sous le segment) écarte ceux qui ne peuvent pas être
    /// traversés, avant le calcul exact dans ℚ(√2).
    /// </summary>
    internal bool IsBlocked(Point3 eye, Point3 target)
    {
        (long eyeLowX, long eyeHighX) = DoubledBounds(eye.X);
        (long eyeLowY, long eyeHighY) = DoubledBounds(eye.Y);
        (long lowX, long highX) = DoubledBounds(target.X);
        (long lowY, long highY) = DoubledBounds(target.Y);
        long minX = Math.Min(eyeLowX, lowX);
        long maxX = Math.Max(eyeHighX, highX);
        long minY = Math.Min(eyeLowY, lowY);
        long maxY = Math.Max(eyeHighY, highY);
        Rational lowestZ = eye.Z.CompareTo(target.Z) <= 0 ? eye.Z : target.Z;

        (int firstColumn, int lastColumn) = CellRange(minX, maxX, _columns);
        (int firstRow, int lastRow) = CellRange(minY, maxY, _rows);
        Span<bool> seen = _prisms.Length <= 1024 ? stackalloc bool[_prisms.Length] : new bool[_prisms.Length];
        Surd dx = target.X - eye.X;
        Surd dy = target.Y - eye.Y;
        Rational dz = target.Z - eye.Z;
        for (int column = firstColumn; column <= lastColumn; column++)
        {
            for (int row = firstRow; row <= lastRow; row++)
            {
                foreach (int index in _byCell[(column * _rows) + row])
                {
                    if (seen[index])
                    {
                        continue;
                    }

                    seen[index] = true;
                    VisualPrism prism = _prisms[index];
                    if (lowestZ.CompareTo(prism.HeightMm) >= 0)
                    {
                        // Segment entièrement au ras ou au-dessus du prisme : z(t) < hauteur est impossible.
                        continue;
                    }

                    if (Separated(prism, eyeLowX, eyeHighX, eyeLowY, eyeHighY, lowX, highX, lowY, highY))
                    {
                        continue;
                    }

                    if (Crosses(eye, dx, dy, dz, prism))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Test exact d'un segment contre un prisme (M7-C05 (a) ou (b)) : existe-t-il t ∈ ]0, 1[ tel que la projection de
    /// S(t) soit dans l'intérieur relatif de la base et z(t) strictement sous la hauteur ? Aucun préfiltre.
    /// </summary>
    internal static bool Crosses(Point3 eye, Point3 target, VisualPrism prism) =>
        Crosses(eye, target.X - eye.X, target.Y - eye.Y, target.Z - eye.Z, prism);

    /// <summary>
    /// Champ de vision (M7-C06 (1)) : en plan, d = P − E est-il dans le secteur de <paramref name="fieldDegrees"/> degrés
    /// centré sur <paramref name="heading"/>, limites comprises, d = 0 compris ? Avec u le vecteur entier de l'orientation
    /// et v = u tourné d'un quart de tour : 90° ⇔ u·d ≥ |v·d| ; 180° ⇔ u·d ≥ 0 ; 270° ⇔ −u·d ≤ |v·d| ; 360° ⇔ toujours.
    /// Comparaisons linéaires exactes : u et v ont la même norme, √2 pour une orientation diagonale.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Angle autre que 90, 180, 270 ou 360 degrés.</exception>
    internal static bool InField(Direction heading, int fieldDegrees, Point3 eye, Point3 target)
    {
        (int ux, int uy) = heading.Offset();
        Surd dx = target.X - eye.X;
        Surd dy = target.Y - eye.Y;
        Surd along = Scaled(dx, ux) + Scaled(dy, uy);
        Surd across = Abs(Scaled(dx, -uy) + Scaled(dy, ux));
        return fieldDegrees switch
        {
            90 => (along - across).Sign >= 0,
            180 => along.Sign >= 0,
            270 => (along + across).Sign >= 0,
            360 => true,
            _ => throw new ArgumentOutOfRangeException(nameof(fieldDegrees), fieldDegrees, "Champ de vision : 90, 180, 270 ou 360 degrés."),
        };
    }

    /// <summary>Portée (M7-C06 (2)) : la distance 3D |P − E| est-elle au plus <paramref name="rangeMm"/> ? Comparaison des carrés.</summary>
    internal static bool InRange(Point3 eye, Point3 target, int rangeMm)
    {
        Surd dx = target.X - eye.X;
        Surd dy = target.Y - eye.Y;
        Rational dz = target.Z - eye.Z;
        Surd squared = (dx * dx) + (dy * dy) + (Surd)(dz * dz);
        return squared.CompareTo((Surd)((long)rangeMm * rangeMm)) <= 0;
    }

    /// <summary>Double d'une borne de prisme, entier par construction (demi-millimètres).</summary>
    /// <exception cref="InvalidOperationException">Borne qui n'est pas un multiple d'un demi-millimètre.</exception>
    internal static long Doubled(Rational value)
    {
        Rational twice = 2 * value;
        return twice.Denominator.IsOne
            ? (long)twice.Numerator
            : throw new InvalidOperationException($"Borne de prisme {value} : un multiple d'un demi-millimètre est attendu.");
    }

    private static bool Crosses(Point3 eye, Surd dx, Surd dy, Rational dz, VisualPrism prism)
    {
        var window = new TimeWindow();
        return window.Above((Surd)(prism.HeightMm - eye.Z), (Surd)(-dz))
            && Axis(ref window, eye.X, dx, prism.MinX, prism.MaxX)
            && Axis(ref window, eye.Y, dy, prism.MinY, prism.MaxY)
            && window.IsInhabited;
    }

    /// <summary>
    /// Contrainte d'un axe : min &lt; x(t) &lt; max pour un intervalle non dégénéré, x(t) = min pour un intervalle réduit à
    /// un point (jonction). Rend faux dès que la fenêtre est vide.
    /// </summary>
    private static bool Axis(ref TimeWindow window, Surd origin, Surd delta, Rational min, Rational max) =>
        min.CompareTo(max) < 0
            ? window.Above(origin - min, delta) && window.Above(max - origin, -delta)
            : window.Zero(origin - min, delta);

    /// <summary>
    /// Préfiltre exact en entiers : la base fermée du prisme est-elle séparée de l'enveloppe convexe de l'œil et de la
    /// boîte entière qui contient le point visé, donc du segment ? Axes x et y, puis normale d'une direction entière
    /// approchée du segment. Un axe séparateur prouve l'absence de tout point commun ; le préfiltre n'écarte donc jamais
    /// un prisme que le segment pourrait traverser.
    /// </summary>
    private static bool Separated(
        VisualPrism prism, long eyeLowX, long eyeHighX, long eyeLowY, long eyeHighY, long lowX, long highX, long lowY, long highY)
    {
        if (Math.Max(eyeHighX, highX) < prism.MinX2 || Math.Min(eyeLowX, lowX) > prism.MaxX2
            || Math.Max(eyeHighY, highY) < prism.MinY2 || Math.Min(eyeLowY, lowY) > prism.MaxY2)
        {
            return true;
        }

        long nx = -(((lowY + highY) / 2) - ((eyeLowY + eyeHighY) / 2));
        long ny = ((lowX + highX) / 2) - ((eyeLowX + eyeHighX) / 2);
        if (nx == 0 && ny == 0)
        {
            return false;
        }

        (long hullMin, long hullMax) = Projection(nx, ny, eyeLowX, eyeHighX, eyeLowY, eyeHighY);
        (long targetMin, long targetMax) = Projection(nx, ny, lowX, highX, lowY, highY);
        (long boxMin, long boxMax) = Projection(nx, ny, prism.MinX2, prism.MaxX2, prism.MinY2, prism.MaxY2);
        return Math.Max(hullMax, targetMax) < boxMin || boxMax < Math.Min(hullMin, targetMin);
    }

    /// <summary>Projection d'une boîte alignée sur l'axe (nx, ny) : minimum et maximum, exacts en entiers.</summary>
    private static (long Min, long Max) Projection(long nx, long ny, long minX, long maxX, long minY, long maxY)
    {
        long x1 = nx * minX;
        long x2 = nx * maxX;
        long y1 = ny * minY;
        long y2 = ny * maxY;
        return (Math.Min(x1, x2) + Math.Min(y1, y2), Math.Max(x1, x2) + Math.Max(y1, y2));
    }

    /// <summary>
    /// Encadrement entier du double d'un nombre a + b√2 : ⌊2 × minorant⌋ et ⌈2 × majorant⌉, avec l'encadrement rationnel
    /// de √2. Exact pour un rationnel.
    /// </summary>
    private static (long Low, long High) DoubledBounds(Surd value)
    {
        if (value.B.Sign == 0)
        {
            return (Floor(2 * value.A), Ceiling(2 * value.A));
        }

        bool positive = value.B.Sign > 0;
        Rational low = value.A + (value.B * (positive ? Root2Below : Root2Above));
        Rational high = value.A + (value.B * (positive ? Root2Above : Root2Below));
        return (Floor(2 * low), Ceiling(2 * high));
    }

    private static long Floor(Rational value)
    {
        BigInteger quotient = BigInteger.DivRem(value.Numerator, value.Denominator, out BigInteger remainder);
        return (long)(remainder.Sign < 0 ? quotient - 1 : quotient);
    }

    private static long Ceiling(Rational value) => -Floor(-value);

    /// <summary>
    /// Cases dont le carré fermé rencontre l'intervalle doublé [min, max] sur un axe : la case c couvre
    /// [2cW − W, 2cW + W] en demi-millimètres. Bornées à la carte.
    /// </summary>
    private (int First, int Last) CellRange(long min, long max, int count)
    {
        long cell = 2L * _cellWidth;
        long first = CeilingDivision(min - _cellWidth, cell);
        long last = FloorDivision(max + _cellWidth, cell);
        return ((int)Math.Max(first, 0), (int)Math.Min(last, count - 1));
    }

    private static long FloorDivision(long value, long divisor) =>
        (value / divisor) - ((value % divisor) < 0 ? 1 : 0);

    private static long CeilingDivision(long value, long divisor) => -FloorDivision(-value, divisor);

    /// <summary>Index par case : pour chaque case, les prismes dont la base fermée rencontre son carré fermé.</summary>
    private List<int>[] Index(IReadOnlyList<VisualPrism> prisms)
    {
        var cells = new List<int>[_columns * _rows];
        for (int cell = 0; cell < cells.Length; cell++)
        {
            cells[cell] = [];
        }

        for (int index = 0; index < prisms.Count; index++)
        {
            VisualPrism prism = prisms[index];
            (int firstColumn, int lastColumn) = CellRange(prism.MinX2, prism.MaxX2, _columns);
            (int firstRow, int lastRow) = CellRange(prism.MinY2, prism.MaxY2, _rows);
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                for (int row = firstRow; row <= lastRow; row++)
                {
                    cells[(column * _rows) + row].Add(index);
                }
            }
        }

        return cells;
    }

    /// <summary>
    /// Obstacles visuels de la carte (M7-C05) : chaque case infranchissable, base la case entière, hauteur
    /// <see cref="TacticalMap.BlockHeightMm"/> ; chaque mur, base le pavé de <see cref="StepGeometry"/> (épaisseur
    /// centrée sur l'arête, longueur d'une case), hauteur <see cref="TacticalMap.FullHeightMm"/>. Les bords de la carte ne
    /// sont pas des obstacles visuels. Ordre : cases par colonne puis par ligne, puis murs par case et par arête.
    /// </summary>
    private static List<VisualPrism> Obstacles(TacticalMap map)
    {
        int width = map.CellWidthMm;
        Rational half = Rational.Of(width, 2);
        var obstacles = new List<VisualPrism>();
        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                var cell = new GridPosition(column, row);
                if (map.IsBlocked(cell))
                {
                    Rational x = (long)column * width;
                    Rational y = (long)row * width;
                    obstacles.Add(new VisualPrism(x - half, y - half, x + half, y + half, map.BlockHeightMm(cell), isJunction: false));
                }
            }
        }

        IEnumerable<KeyValuePair<WallEdge, WallType>> walls = map.Walls
            .OrderBy(wall => wall.Key.Cell.Column).ThenBy(wall => wall.Key.Cell.Row).ThenBy(wall => wall.Key.IsEastEdge);
        foreach ((WallEdge edge, WallType wall) in walls)
        {
            Rational x = (long)edge.Cell.Column * width;
            Rational y = (long)edge.Cell.Row * width;
            Rational halfThickness = Rational.Of(wall.ThicknessMm, 2);
            obstacles.Add(edge.IsEastEdge
                ? new VisualPrism(x + half - halfThickness, y - half, x + half + halfThickness, y + half, TacticalMap.FullHeightMm, isJunction: false)
                : new VisualPrism(x - half, y + half - halfThickness, x + half, y + half + halfThickness, TacticalMap.FullHeightMm, isJunction: false));
        }

        return obstacles;
    }

    /// <summary>
    /// Jonctions (M7-C05 (b)) : pour chaque paire d'obstacles dont les bases fermées se rencontrent sans que leurs
    /// intérieurs se chevauchent, l'intersection des bases fermées (segment ou point), à la hauteur du plus bas. Seules
    /// les paires qui partagent une case de l'index sont comparées : deux bases qui se touchent rencontrent toutes deux le
    /// carré d'une case qui contient un point commun.
    /// </summary>
    private static List<VisualPrism> Junctions(List<VisualPrism> obstacles, List<int>[] cells)
    {
        var junctions = new List<VisualPrism>();
        var compared = new HashSet<(int, int)>();
        foreach (List<int> cell in cells)
        {
            for (int i = 0; i < cell.Count; i++)
            {
                for (int j = i + 1; j < cell.Count; j++)
                {
                    (int first, int second) = cell[i] < cell[j] ? (cell[i], cell[j]) : (cell[j], cell[i]);
                    if (!compared.Add((first, second)))
                    {
                        continue;
                    }

                    VisualPrism a = obstacles[first];
                    VisualPrism b = obstacles[second];
                    Rational minX = Max(a.MinX, b.MinX);
                    Rational maxX = Min(a.MaxX, b.MaxX);
                    Rational minY = Max(a.MinY, b.MinY);
                    Rational maxY = Min(a.MaxY, b.MaxY);
                    int compareX = minX.CompareTo(maxX);
                    int compareY = minY.CompareTo(maxY);
                    bool closedMeet = compareX <= 0 && compareY <= 0;
                    bool interiorsOverlap = compareX < 0 && compareY < 0;
                    if (closedMeet && !interiorsOverlap)
                    {
                        junctions.Add(new VisualPrism(minX, minY, maxX, maxY, Math.Min(a.HeightMm, b.HeightMm), isJunction: true));
                    }
                }
            }
        }

        return junctions;
    }

    private static Rational Min(Rational a, Rational b) => a.CompareTo(b) <= 0 ? a : b;

    private static Rational Max(Rational a, Rational b) => a.CompareTo(b) >= 0 ? a : b;

    private static Surd Abs(Surd value) => value.Sign < 0 ? -value : value;

    /// <summary>Produit par une composante entière d'orientation, −1, 0 ou 1.</summary>
    private static Surd Scaled(Surd value, int factor) => factor switch
    {
        0 => Surd.Zero,
        1 => value,
        -1 => -value,
        _ => value * factor,
    };

    /// <summary>
    /// Ensemble des instants t ∈ ]0, 1[ qui vérifient des contraintes linéaires a + b t &gt; 0 (demi-droites ouvertes)
    /// ou a + b t = 0 (instant unique) : intervalle ouvert ]bas, haut[, éventuellement restreint à un instant. Exact.
    /// </summary>
    private struct TimeWindow
    {
        private Surd _low;
        private Surd _high;
        private Surd? _at;
        private bool _empty;

        public TimeWindow()
        {
            _low = Surd.Zero;
            _high = 1;
            _at = null;
            _empty = false;
        }

        /// <summary>La fenêtre contient-elle au moins un instant ?</summary>
        public readonly bool IsInhabited =>
            !_empty && (_at is Surd at ? _low.CompareTo(at) < 0 && at.CompareTo(_high) < 0 : _low.CompareTo(_high) < 0);

        /// <summary>Ajoute a + b t &gt; 0 ; rend faux si la fenêtre est vide.</summary>
        public bool Above(Surd a, Surd b)
        {
            int sign = b.Sign;
            if (sign == 0)
            {
                _empty |= a.Sign <= 0;
                return !_empty;
            }

            Surd root = -a / b;
            if (sign > 0)
            {
                _low = Surd.Max(_low, root);
            }
            else
            {
                _high = Surd.Min(_high, root);
            }

            _empty |= _low.CompareTo(_high) >= 0;
            return !_empty;
        }

        /// <summary>Ajoute a + b t = 0 ; rend faux si la fenêtre est vide.</summary>
        public bool Zero(Surd a, Surd b)
        {
            if (b.Sign == 0)
            {
                _empty |= a.Sign != 0;
                return !_empty;
            }

            Surd root = -a / b;
            if (_at is Surd at && at.CompareTo(root) != 0)
            {
                _empty = true;
            }

            _at = root;
            _empty |= !(_low.CompareTo(root) < 0 && root.CompareTo(_high) < 0);
            return !_empty;
        }
    }
}
