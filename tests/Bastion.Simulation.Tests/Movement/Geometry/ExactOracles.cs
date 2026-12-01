using System.Numerics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>Relation statique rendue par un oracle (même sens que celle du noyau, type distinct).</summary>
internal enum OracleRelation
{
    Separated,
    Contact,
    Overlap,
}

/// <summary>Nature d'un contact de rotation attendu par l'oracle O6.</summary>
internal enum OracleContactKind
{
    StartPose,
    EndPose,
    CornerOnVertex,
    CornerOnEdge,
}

/// <summary>
/// Intervalle de ℝ calculé par un oracle : vide, ou à bornes exactes ouvertes ou fermées. Type propre aux
/// tests, sans égalité structurelle : toute comparaison passe par <see cref="Surd.CompareTo(Surd)"/>.
/// </summary>
internal sealed class OracleInterval
{
    private OracleInterval(bool isEmpty, Surd lower, bool lowerIncluded, Surd upper, bool upperIncluded)
    {
        IsEmpty = isEmpty;
        Lower = lower;
        LowerIncluded = lowerIncluded;
        Upper = upper;
        UpperIncluded = upperIncluded;
    }

    public static OracleInterval Empty { get; } = new(true, Surd.Zero, false, Surd.Zero, false);

    public bool IsEmpty { get; }

    public Surd Lower { get; }

    public bool LowerIncluded { get; }

    public Surd Upper { get; }

    public bool UpperIncluded { get; }

    public static OracleInterval Closed(Surd lower, Surd upper) => new(false, lower, true, upper, true);

    public static OracleInterval Open(Surd lower, Surd upper) => new(false, lower, false, upper, false);

    /// <summary>Intervalle non vide à inclusions quelconques (semi-ouvert compris).</summary>
    public static OracleInterval Create(Surd lower, bool lowerIncluded, Surd upper, bool upperIncluded) =>
        new(false, lower, lowerIncluded, upper, upperIncluded);

    public bool Contains(Surd t)
    {
        if (IsEmpty)
        {
            return false;
        }

        int fromLower = t.CompareTo(Lower);
        int fromUpper = t.CompareTo(Upper);
        return (fromLower > 0 || (fromLower == 0 && LowerIncluded)) && (fromUpper < 0 || (fromUpper == 0 && UpperIncluded));
    }

    public override string ToString() =>
        IsEmpty ? "∅" : $"{(LowerIncluded ? "[" : "]")}{Lower}, {Upper}{(UpperIncluded ? "]" : "[")}";
}

/// <summary>Contact de rotation attendu par l'oracle O6 (type propre aux tests, sans égalité structurelle).</summary>
internal sealed class OracleContact
{
    public OracleContact(Surd cos, Surd sin, OracleContactKind kind, int? corner, Vec? point)
    {
        Cos = cos;
        Sin = sin;
        Kind = kind;
        Corner = corner;
        Point = point;
    }

    public Surd Cos { get; }

    public Surd Sin { get; }

    public OracleContactKind Kind { get; }

    public int? Corner { get; }

    public Vec? Point { get; }

    public override string ToString() =>
        Corner is null ? $"{Kind} ({Cos}, {Sin})" : $"{Kind} ({Cos}, {Sin}) coin {Corner} en ({Point?.X}, {Point?.Y})";
}

/// <summary>
/// Rotation d'une emprise rectangulaire autour de son centre, décrite sans aucun type du noyau : centre c,
/// demi-largeur a, demi-profondeur b, cap initial, sens σ (+1 horaire, −1 antihoraire) et amplitude k huitièmes.
/// </summary>
internal sealed class OracleRotation
{
    public OracleRotation(Vec center, Rational halfWidth, Rational halfDepth, Direction heading, int sigma, int eighths)
    {
        if (sigma != 1 && sigma != -1)
        {
            throw new ArgumentOutOfRangeException(nameof(sigma), sigma, "σ vaut +1 ou −1.");
        }

        if (eighths < 1 || eighths > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(eighths), eighths, "Amplitude de 1 à 4 huitièmes.");
        }

        Center = center;
        HalfWidth = halfWidth;
        HalfDepth = halfDepth;
        Heading = heading;
        Sigma = sigma;
        Eighths = eighths;
        RadiusSquared = halfWidth * halfWidth + halfDepth * halfDepth;
        Offsets = ExactOracles.CornerOffsets(halfWidth, halfDepth, heading);
        (EndCos, EndSin) = ExactOracles.EighthTurns(sigma * eighths);
    }

    public Vec Center { get; }

    public Rational HalfWidth { get; }

    public Rational HalfDepth { get; }

    public Direction Heading { get; }

    public int Sigma { get; }

    public int Eighths { get; }

    public Rational RadiusSquared { get; }

    /// <summary>Décalages des coins au cap initial, rangs 0 à 3 (convention StepGeometry L124–138).</summary>
    public Vec[] Offsets { get; }

    /// <summary>cos θ_f, θ_f = σ·k·45° compté depuis le cap initial.</summary>
    public Surd EndCos { get; }

    /// <summary>sin θ_f (signé).</summary>
    public Surd EndSin { get; }

    public Direction EndHeading => ExactOracles.Turn(Heading, Sigma * Eighths);

    /// <summary>Sommets de K(θ) = c + R_θ o_j, θ donné par (cos θ, sin θ).</summary>
    public Vec[] Pose(Surd cos, Surd sin) =>
        Offsets.Select(offset => Center + ExactOracles.Rotate(offset, cos, sin)).ToArray();

    public override string ToString() =>
        $"K centre ({Center.X}, {Center.Y}), a = {HalfWidth}, b = {HalfDepth}, cap {Heading}, σ = {Sigma}, k = {Eighths}";
}

/// <summary>
/// Oracles exacts O1 à O7 du §10.1 du mandat LOT-1M, écrits dans les tests et indépendants du noyau
/// (<c>ContactGeometry</c>, <c>ConvexPolygon</c>, <c>Footprint</c>, <c>ExactInterval</c>, <c>ContactTimes</c>,
/// résultats) comme de <c>Collision</c> et de <c>StepGeometry</c> : aucun de ces types n'est appelé ici.
/// </summary>
/// <remarks>
/// <para>
/// <b>Mode commun documenté.</b> Les oracles réutilisent l'arithmétique exacte existante : <see cref="Surd"/>
/// (a + b√2), <see cref="Rational"/>, <see cref="Vec"/> et, pour décrire des pavés, <see cref="Box"/>. Un défaut
/// de <see cref="Surd.Sign"/> ou de <see cref="Surd.CompareTo(Surd)"/> affecterait donc à la fois le noyau et
/// les oracles. Ce mode commun est couvert par un test dédié
/// (<c>KernelBoundaryTests.CommonMode_SurdSignAndCompareTo_MatchDirectBigIntegerEvaluation</c>) qui confronte
/// ces deux opérations à <see cref="DirectSign"/>, calcul direct en <see cref="BigInteger"/> par encadrement de
/// √2 par une racine carrée entière, sans passer par <see cref="Surd"/> ni par <see cref="Rational"/>.
/// </para>
/// <para>
/// <b>Repère.</b> x vers l'est, y vers le sud ; R_θ est la matrice de rotation usuelle dans ce repère et θ > 0
/// correspond au sens horaire à l'écran. Cap de rang r : θ = r × 45°, face = R_θ(0, −1), droite = R_θ(1, 0).
/// Coins de rangs 0 à 3 : a·droite + b·face, a·droite − b·face, −a·droite − b·face, −a·droite + b·face.
/// </para>
/// <para>
/// Aucune virgule flottante, aucune marge : toutes les décisions passent par un signe exact.
/// </para>
/// </remarks>
internal static class ExactOracles
{
    // ------------------------------------------------------------------------------------------------
    // Outils de géométrie élémentaire (propres aux oracles)
    // ------------------------------------------------------------------------------------------------

    /// <summary>R_θ p, θ donné par (cos θ, sin θ).</summary>
    public static Vec Rotate(Vec p, Surd cos, Surd sin) => new(p.X * cos - p.Y * sin, p.X * sin + p.Y * cos);

    /// <summary>(cos, sin) de m × 45° (m signé), par composition de m rotations élémentaires.</summary>
    public static (Surd Cos, Surd Sin) EighthTurns(int m)
    {
        Surd h = new(Rational.Zero, Rational.Of(1, 2));
        Surd stepSin = m >= 0 ? h : -h;
        Surd cos = 1;
        Surd sin = 0;
        int count = m < 0 ? -m : m;
        for (int index = 0; index < count; index++)
        {
            (cos, sin) = (cos * h - sin * stepSin, sin * h + cos * stepSin);
        }

        return (cos, sin);
    }

    /// <summary>Cap tourné de m huitièmes de tour (m > 0 : horaire).</summary>
    public static Direction Turn(Direction heading, int m) => (Direction)((((int)heading + m) % 8 + 8) % 8);

    public static bool IsAligned(Direction heading) => (int)heading % 2 == 0;

    /// <summary>Décalages des coins, rangs 0 à 3, pour le cap donné (construits par rotation de l'axe nord).</summary>
    public static Vec[] CornerOffsets(Rational halfWidth, Rational halfDepth, Direction heading)
    {
        (Surd cos, Surd sin) = EighthTurns((int)heading);
        Vec face = Rotate(new Vec(0, -1), cos, sin);
        Vec right = Rotate(new Vec(1, 0), cos, sin);
        Vec lateral = right * halfWidth;
        Vec longitudinal = face * halfDepth;
        Vec origin = new(0, 0);
        return
        [
            lateral + longitudinal,
            lateral - longitudinal,
            origin - lateral - longitudinal,
            origin - lateral + longitudinal,
        ];
    }

    /// <summary>Sommets d'une emprise orientée de centre c (coins dans l'ordre de leurs rangs).</summary>
    public static Vec[] FootprintVertices(Vec center, Rational halfWidth, Rational halfDepth, Direction heading) =>
        CornerOffsets(halfWidth, halfDepth, heading).Select(offset => center + offset).ToArray();

    /// <summary>Sommets d'un pavé aligné, sans passer par <c>ConvexPolygon.FromBox</c>.</summary>
    public static Vec[] BoxVertices(Rational minX, Rational minY, Rational maxX, Rational maxY) =>
    [
        new Vec(minX, minY),
        new Vec(maxX, minY),
        new Vec(maxX, maxY),
        new Vec(minX, maxY),
    ];

    public static Vec[] Translate(IReadOnlyList<Vec> vertices, Vec offset) => vertices.Select(v => v + offset).ToArray();

    public static Surd TwiceArea(IReadOnlyList<Vec> polygon)
    {
        Surd sum = Surd.Zero;
        for (int index = 0; index < polygon.Count; index++)
        {
            sum += polygon[index].Cross(polygon[(index + 1) % polygon.Count]);
        }

        return sum;
    }

    /// <summary>Appartenance fermée d'un point à un polygone convexe d'aire non nulle.</summary>
    public static bool PointInConvex(Vec point, IReadOnlyList<Vec> polygon)
    {
        int orientation = TwiceArea(polygon).Sign;
        if (orientation == 0)
        {
            throw new InvalidOperationException("Oracle : polygone d'aire nulle.");
        }

        for (int index = 0; index < polygon.Count; index++)
        {
            Vec start = polygon[index];
            Vec edge = polygon[(index + 1) % polygon.Count] - start;
            if (edge.Cross(point - start).Sign * orientation < 0)
            {
                return false;
            }
        }

        return true;
    }

    public static bool SamePoint(Vec first, Vec second) => first.X.CompareTo(second.X) == 0 && first.Y.CompareTo(second.Y) == 0;

    public static bool IsVertex(Vec point, IReadOnlyList<Vec> polygon) => polygon.Any(vertex => SamePoint(vertex, point));

    // ------------------------------------------------------------------------------------------------
    // O1 — repère (u, v) : deux pavés alignés
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O1. Relation de deux rectangles tous deux alignés (repère identité) ou tous deux diagonaux (repère
    /// u = x + y, v = x − y, soit √2 fois le repère tourné de 45°) : dans ce repère, ce sont deux pavés alignés,
    /// comparés coordonnée par coordonnée. Lève une exception si une forme n'est pas un pavé dans ce repère.
    /// </summary>
    public static OracleRelation AlignedFrameRelation(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second, bool diagonalFrame)
    {
        (Surd uMin, Surd uMax, Surd vMin, Surd vMax) a = BoxInFrame(first, diagonalFrame);
        (Surd uMin, Surd uMax, Surd vMin, Surd vMax) b = BoxInFrame(second, diagonalFrame);
        int uLow = a.uMax.CompareTo(b.uMin);
        int uHigh = b.uMax.CompareTo(a.uMin);
        int vLow = a.vMax.CompareTo(b.vMin);
        int vHigh = b.vMax.CompareTo(a.vMin);
        if (uLow < 0 || uHigh < 0 || vLow < 0 || vHigh < 0)
        {
            return OracleRelation.Separated;
        }

        return uLow == 0 || uHigh == 0 || vLow == 0 || vHigh == 0 ? OracleRelation.Contact : OracleRelation.Overlap;
    }

    /// <summary>
    /// O1 en translation : dans le repère où les deux formes sont des pavés alignés, T_∩ et T_o sur ℝ se
    /// calculent coordonnée par coordonnée (le déplacement est transformé comme les points).
    /// </summary>
    public static (OracleInterval Closed, OracleInterval Open) AlignedFrameTimes(IReadOnlyList<Vec> moving, Vec displacement, IReadOnlyList<Vec> fixedShape, bool diagonalFrame)
    {
        (Surd uMin, Surd uMax, Surd vMin, Surd vMax) k = BoxInFrame(moving, diagonalFrame);
        (Surd uMin, Surd uMax, Surd vMin, Surd vMax) q = BoxInFrame(fixedShape, diagonalFrame);
        Vec d = diagonalFrame ? new Vec(displacement.X + displacement.Y, displacement.X - displacement.Y) : displacement;
        Surd? lower = null;
        Surd? upper = null;
        bool closedFeasible = true;
        bool openFeasible = true;
        foreach ((Surd kMin, Surd kMax, Surd qMin, Surd qMax, Surd speed) in new[]
        {
            (k.uMin, k.uMax, q.uMin, q.uMax, d.X),
            (k.vMin, k.vMax, q.vMin, q.vMax, d.Y),
        })
        {
            if (speed.Sign == 0)
            {
                closedFeasible &= kMax.CompareTo(qMin) >= 0 && qMax.CompareTo(kMin) >= 0;
                openFeasible &= kMax.CompareTo(qMin) > 0 && qMax.CompareTo(kMin) > 0;
                continue;
            }

            // kMax + t·speed ≥ qMin et kMin + t·speed ≤ qMax.
            Surd first = (qMin - kMax) / speed;
            Surd second = (qMax - kMin) / speed;
            (Surd low, Surd high) = speed.Sign > 0 ? (first, second) : (second, first);
            lower = lower is Surd l ? Surd.Max(l, low) : low;
            upper = upper is Surd u ? Surd.Min(u, high) : high;
        }

        if (lower is not Surd alpha || upper is not Surd beta)
        {
            throw new InvalidOperationException("O1 : déplacement nul.");
        }

        int order = alpha.CompareTo(beta);
        return (
            closedFeasible && order <= 0 ? OracleInterval.Closed(alpha, beta) : OracleInterval.Empty,
            openFeasible && order < 0 ? OracleInterval.Open(alpha, beta) : OracleInterval.Empty);
    }

    /// <summary>Vrai si la forme est un pavé aligné dans le repère identité (false) ou diagonal (true).</summary>
    public static bool IsBoxInFrame(IReadOnlyList<Vec> polygon, bool diagonalFrame)
    {
        try
        {
            BoxInFrame(polygon, diagonalFrame);
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>Repère commun où les deux formes sont des pavés alignés, s'il existe (O1 applicable).</summary>
    public static bool? CommonBoxFrame(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second)
    {
        foreach (bool frame in new[] { false, true })
        {
            if (IsBoxInFrame(first, frame) && IsBoxInFrame(second, frame))
            {
                return frame;
            }
        }

        return null;
    }

    private static (Surd UMin, Surd UMax, Surd VMin, Surd VMax) BoxInFrame(IReadOnlyList<Vec> polygon, bool diagonalFrame)
    {
        Vec[] mapped = polygon.Select(p => diagonalFrame ? new Vec(p.X + p.Y, p.X - p.Y) : p).ToArray();
        Surd uMin = mapped[0].X;
        Surd uMax = uMin;
        Surd vMin = mapped[0].Y;
        Surd vMax = vMin;
        foreach (Vec p in mapped)
        {
            uMin = Surd.Min(uMin, p.X);
            uMax = Surd.Max(uMax, p.X);
            vMin = Surd.Min(vMin, p.Y);
            vMax = Surd.Max(vMax, p.Y);
        }

        bool isBox = mapped.Length == 4
            && uMin.CompareTo(uMax) < 0
            && vMin.CompareTo(vMax) < 0
            && mapped.All(p => (p.X.CompareTo(uMin) == 0 || p.X.CompareTo(uMax) == 0)
                && (p.Y.CompareTo(vMin) == 0 || p.Y.CompareTo(vMax) == 0));
        if (!isBox)
        {
            throw new InvalidOperationException("O1 : la forme n'est pas un pavé aligné dans le repère choisi.");
        }

        return (uMin, uMax, vMin, vMax);
    }

    // ------------------------------------------------------------------------------------------------
    // O2 — découpage exact de Sutherland–Hodgman
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O2. Relation statique par découpage exact : P = first ∩ second (demi-plans fermés de second). P vide :
    /// séparation ; P d'aire non nulle : chevauchement (int P = int first ∩ int second) ; sinon contact.
    /// </summary>
    public static OracleRelation ClipRelation(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second)
    {
        List<Vec> piece = ClipConvex(first, second);
        if (piece.Count == 0)
        {
            return OracleRelation.Separated;
        }

        return TwiceArea(piece).Sign != 0 ? OracleRelation.Overlap : OracleRelation.Contact;
    }

    /// <summary>Intersection de deux convexes par Sutherland–Hodgman exact (demi-plans fermés du second).</summary>
    public static List<Vec> ClipConvex(IReadOnlyList<Vec> subject, IReadOnlyList<Vec> clip)
    {
        int orientation = TwiceArea(clip).Sign;
        if (orientation == 0)
        {
            throw new InvalidOperationException("O2 : polygone de découpe d'aire nulle.");
        }

        List<Vec> current = subject.ToList();
        for (int index = 0; index < clip.Count && current.Count > 0; index++)
        {
            Vec start = clip[index];
            Vec edge = clip[(index + 1) % clip.Count] - start;
            current = ClipHalfPlane(current, p => edge.Cross(p - start) * orientation);
        }

        return current;
    }

    /// <summary>Partie d'un convexe (éventuellement dégénéré) où la fonction affine est positive ou nulle.</summary>
    public static List<Vec> ClipHalfPlane(List<Vec> polygon, Func<Vec, Surd> side)
    {
        var result = new List<Vec>();
        for (int index = 0; index < polygon.Count; index++)
        {
            Vec current = polygon[index];
            Vec next = polygon[(index + 1) % polygon.Count];
            Surd currentSide = side(current);
            Surd nextSide = side(next);
            if (currentSide.Sign >= 0)
            {
                result.Add(current);
            }

            if ((currentSide.Sign > 0 && nextSide.Sign < 0) || (currentSide.Sign < 0 && nextSide.Sign > 0))
            {
                result.Add(current + (next - current) * (currentSide / (currentSide - nextSide)));
            }
        }

        return result;
    }

    // ------------------------------------------------------------------------------------------------
    // O3 — différence de Minkowski coupée par la droite {t·v}
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O3. T_∩ et T_o sur ℝ : K₀ + t·v rencontre Q ⟺ t·v ∈ D = Q ⊕ (−K₀) = enveloppe convexe des q_i − k_j ;
    /// les intérieurs se rencontrent ⟺ t·v ∈ int D. L'enveloppe est calculée exactement (chaîne monotone),
    /// puis la droite {t·v} est coupée par ses demi-plans fermés (T_∩) ou ouverts (T_o).
    /// </summary>
    public static (OracleInterval Closed, OracleInterval Open) MinkowskiTimes(IReadOnlyList<Vec> moving, Vec displacement, IReadOnlyList<Vec> fixedShape)
    {
        var differences = new List<Vec>();
        foreach (Vec q in fixedShape)
        {
            foreach (Vec k in moving)
            {
                differences.Add(q - k);
            }
        }

        List<Vec> hull = ConvexHull(differences);
        if (hull.Count < 3)
        {
            throw new InvalidOperationException("O3 : enveloppe de Minkowski dégénérée.");
        }

        Surd? lower = null;
        Surd? upper = null;
        bool closedFeasible = true;
        bool openFeasible = true;
        for (int index = 0; index < hull.Count; index++)
        {
            Vec start = hull[index];
            Vec edge = hull[(index + 1) % hull.Count] - start;

            // Intérieur (enveloppe parcourue dans le sens où le produit vectoriel est positif) :
            // edge × (t·v − start) ≥ 0, soit t·(edge × v) ≥ edge × start.
            Surd slope = edge.Cross(displacement);
            Surd offset = edge.Cross(start);
            if (slope.Sign == 0)
            {
                if (offset.Sign > 0)
                {
                    closedFeasible = false;
                }

                if (offset.Sign >= 0)
                {
                    openFeasible = false;
                }

                continue;
            }

            Surd bound = offset / slope;
            if (slope.Sign > 0)
            {
                lower = lower is Surd currentLower ? Surd.Max(currentLower, bound) : bound;
            }
            else
            {
                upper = upper is Surd currentUpper ? Surd.Min(currentUpper, bound) : bound;
            }
        }

        if (lower is not Surd alpha || upper is not Surd beta)
        {
            throw new InvalidOperationException("O3 : droite non bornée dans une enveloppe bornée.");
        }

        int order = alpha.CompareTo(beta);
        OracleInterval closed = closedFeasible && order <= 0 ? OracleInterval.Closed(alpha, beta) : OracleInterval.Empty;
        OracleInterval open = openFeasible && order < 0 ? OracleInterval.Open(alpha, beta) : OracleInterval.Empty;
        return (closed, open);
    }

    /// <summary>Enveloppe convexe stricte (chaîne monotone d'Andrew), produit vectoriel positif à chaque sommet.</summary>
    public static List<Vec> ConvexHull(IEnumerable<Vec> points)
    {
        List<Vec> sorted = points.ToList();
        sorted.Sort((p, q) =>
        {
            int byX = p.X.CompareTo(q.X);
            return byX != 0 ? byX : p.Y.CompareTo(q.Y);
        });

        var lowerChain = new List<Vec>();
        foreach (Vec p in sorted)
        {
            while (lowerChain.Count >= 2 && (lowerChain[^1] - lowerChain[^2]).Cross(p - lowerChain[^2]).Sign <= 0)
            {
                lowerChain.RemoveAt(lowerChain.Count - 1);
            }

            lowerChain.Add(p);
        }

        var upperChain = new List<Vec>();
        for (int index = sorted.Count - 1; index >= 0; index--)
        {
            Vec p = sorted[index];
            while (upperChain.Count >= 2 && (upperChain[^1] - upperChain[^2]).Cross(p - upperChain[^2]).Sign <= 0)
            {
                upperChain.RemoveAt(upperChain.Count - 1);
            }

            upperChain.Add(p);
        }

        lowerChain.RemoveAt(lowerChain.Count - 1);
        upperChain.RemoveAt(upperChain.Count - 1);
        lowerChain.AddRange(upperChain);
        return lowerChain;
    }

    // ------------------------------------------------------------------------------------------------
    // O4 — instants d'échantillonnage : bornes, milieux, extérieurs
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O4. Instants à contrôler : 0, 1, toutes les bornes fournies, les milieux de deux valeurs consécutives
    /// et deux instants extérieurs (plus petite valeur − 1/2, plus grande + 1/2). Sans doublon, triés.
    /// </summary>
    public static List<Surd> SampleTimes(IEnumerable<Surd> notable)
    {
        var values = new List<Surd> { 0, 1 };
        foreach (Surd value in notable)
        {
            AddDistinct(values, value);
        }

        values.Sort((x, y) => x.CompareTo(y));
        var samples = new List<Surd>(values);
        Surd half = Rational.Of(1, 2);
        for (int index = 0; index + 1 < values.Count; index++)
        {
            samples.Add((values[index] + values[index + 1]) * half);
        }

        samples.Add(values[0] - half);
        samples.Add(values[^1] + half);
        samples.Sort((x, y) => x.CompareTo(y));
        return samples;
    }

    private static void AddDistinct(List<Surd> values, Surd value)
    {
        if (!values.Any(existing => existing.CompareTo(value) == 0))
        {
            values.Add(value);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // O5 — échantillons de rotation à u = tan(θ/2)
    // ------------------------------------------------------------------------------------------------

    /// <summary>(cos θ, sin θ) = ((1 − u²)/(1 + u²), 2u/(1 + u²)) pour u = tan(θ/2).</summary>
    public static (Surd Cos, Surd Sin) FromHalfTangent(Surd u)
    {
        Surd square = u * u;
        Surd denominator = 1 + square;
        return ((1 - square) / denominator, (u + u) / denominator);
    }

    /// <summary>
    /// O5. Angles d'échantillonnage de I = σ·[0, θ_f] apportés au niveau <paramref name="depth"/> d'une
    /// subdivision : grille u = m/2^depth (m impair au-delà du niveau 0), et approximations rationnelles
    /// (réduites de √2) des demi-tangentes irrationnelles des frontières de 45° et de 135°. Tous les u sont
    /// rationnels. Pour un demi-tour, K(θ) = K(θ − σπ) (D-3) : l'autre moitié de I est atteinte par u de signe
    /// opposé et l'angle rendu est alors (−cos, −sin), qui appartient bien à I.
    /// </summary>
    public static IEnumerable<(Surd Cos, Surd Sin)> RotationSamplesAtDepth(OracleRotation rotation, int depth)
    {
        int sigma = rotation.Sigma;
        bool halfTurn = rotation.Eighths == 4;
        long bound = rotation.Eighths == 3 ? 3 : 1;
        var halfTangents = new List<Surd>();
        long denominator = 1L << depth;
        for (long m = 0; m <= bound * denominator; m++)
        {
            if (depth > 0 && m % 2 == 0)
            {
                continue;
            }

            halfTangents.Add(Rational.Of(m, denominator));
        }

        if (depth >= 1)
        {
            (long p, long q) = PellConvergent(depth);
            halfTangents.Add(Rational.Of(p - q, q));
            halfTangents.Add(Rational.Of(p + q, q));
        }

        foreach (Surd magnitude in halfTangents)
        {
            // Côté σ : θ ∈ σ·[0, π[.
            (Surd cos, Surd sin) = FromHalfTangent(magnitude * sigma);
            if (InRange(rotation, cos, sin))
            {
                yield return (cos, sin);
            }

            if (halfTurn && magnitude.Sign > 0 && magnitude.CompareTo(1) <= 0)
            {
                // Autre moitié du demi-tour : θ' ∈ −σ·]0, π/2], θ = θ' + σπ.
                (Surd otherCos, Surd otherSin) = FromHalfTangent(-(magnitude * sigma));
                Surd mappedCos = -otherCos;
                Surd mappedSin = -otherSin;
                if (InRange(rotation, mappedCos, mappedSin))
                {
                    yield return (mappedCos, mappedSin);
                }
            }
        }
    }

    /// <summary>Tous les échantillons des niveaux 0 à <paramref name="maxDepth"/>.</summary>
    public static IEnumerable<(Surd Cos, Surd Sin)> RotationSamples(OracleRotation rotation, int maxDepth)
    {
        for (int depth = 0; depth <= maxDepth; depth++)
        {
            foreach ((Surd Cos, Surd Sin) sample in RotationSamplesAtDepth(rotation, depth))
            {
                yield return sample;
            }
        }
    }

    /// <summary>θ ∈ I = σ·[0, θ_f] (cos² + sin² = 1 supposé) : σ·sin ≥ 0 et, si θ_f &lt; π, cos ≥ cos θ_f.</summary>
    public static bool InRange(OracleRotation rotation, Surd cos, Surd sin)
    {
        if (sin.Sign * rotation.Sigma < 0)
        {
            return false;
        }

        // Pour θ_f = π, σ·sin ≥ 0 suffit : θ ∈ σ·[0, π].
        return rotation.Eighths == 4 || cos.CompareTo(rotation.EndCos) >= 0;
    }

    /// <summary>Réduite p/q de √2 de rang n (1/1, 3/2, 7/5, 17/12, …).</summary>
    public static (long P, long Q) PellConvergent(int rank)
    {
        long p = 1;
        long q = 1;
        for (int index = 1; index < rank; index++)
        {
            (p, q) = (p + 2 * q, p + q);
        }

        return (p, q);
    }

    // ------------------------------------------------------------------------------------------------
    // O6 — certificats et liste attendue des contacts d'une rotation sans chevauchement
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O6. Liste attendue des contacts sur I d'une rotation sans chevauchement (P-CE1 et sa réciproque) :
    /// poses extrêmes en contact selon O2, puis angles intérieurs des types (i) (sommet de Q à distance R) et
    /// (ii) (pied de la perpendiculaire sur une arête, dans l'arête, à distance R), fusionnés par (cos, sin) en
    /// gardant le type (i), triés par cos décroissant (NV-3). Écrit indépendamment du noyau.
    /// </summary>
    public static List<OracleContact> ExpectedContacts(OracleRotation rotation, IReadOnlyList<Vec> fixedShape)
    {
        var result = new List<OracleContact>();
        if (ClipRelation(rotation.Pose(1, 0), fixedShape) == OracleRelation.Contact)
        {
            result.Add(new OracleContact(1, 0, OracleContactKind.StartPose, null, null));
        }

        var interior = new List<OracleContact>();
        Surd radiusSquared = rotation.RadiusSquared;
        foreach (Vec vertex in fixedShape)
        {
            Vec relative = vertex - rotation.Center;
            if (relative.Dot(relative).CompareTo(radiusSquared) == 0)
            {
                AddInterior(interior, rotation, relative, vertex, OracleContactKind.CornerOnVertex);
            }
        }

        for (int index = 0; index < fixedShape.Count; index++)
        {
            Vec first = fixedShape[index];
            Vec second = fixedShape[(index + 1) % fixedShape.Count];
            Vec edge = second - first;
            Vec toCenter = rotation.Center - first;

            // Distance² de c à la droite : (edge × (c − q₁))² / |edge|² ; pied dans l'arête si 0 ≤ (c − q₁)·edge ≤ |edge|².
            Surd lengthSquared = edge.Dot(edge);
            Surd along = toCenter.Dot(edge);
            Surd cross = edge.Cross(toCenter);
            if (along.Sign < 0 || along.CompareTo(lengthSquared) > 0)
            {
                continue;
            }

            if ((cross * cross).CompareTo(radiusSquared * lengthSquared) != 0)
            {
                continue;
            }

            Vec foot = first + edge * (along / lengthSquared);
            AddInterior(interior, rotation, foot - rotation.Center, foot, OracleContactKind.CornerOnEdge);
        }

        interior.Sort((left, right) => right.Cos.CompareTo(left.Cos));
        result.AddRange(interior);
        if (ClipRelation(rotation.Pose(rotation.EndCos, rotation.EndSin), fixedShape) == OracleRelation.Contact)
        {
            result.Add(new OracleContact(rotation.EndCos, rotation.EndSin, OracleContactKind.EndPose, null, null));
        }

        return result;
    }

    private static void AddInterior(List<OracleContact> interior, OracleRotation rotation, Vec relative, Vec point, OracleContactKind kind)
    {
        for (int corner = 0; corner < 4; corner++)
        {
            Vec offset = rotation.Offsets[corner];
            Surd cos = offset.Dot(relative) / rotation.RadiusSquared;
            Surd sin = offset.Cross(relative) / rotation.RadiusSquared;
            bool strictlyInside = sin.Sign == rotation.Sigma
                && (rotation.Eighths == 4 || cos.CompareTo(rotation.EndCos) > 0);
            if (!strictlyInside)
            {
                continue;
            }

            int existing = interior.FindIndex(c => c.Cos.CompareTo(cos) == 0 && c.Sin.CompareTo(sin) == 0);
            if (existing < 0)
            {
                interior.Add(new OracleContact(cos, sin, kind, corner, point));
                continue;
            }

            OracleContact previous = interior[existing];
            if (previous.Corner != corner || previous.Point is not Vec previousPoint || !SamePoint(previousPoint, point))
            {
                throw new InvalidOperationException($"O6 : deux contacts distincts au même angle ({cos}, {sin}).");
            }

            if (kind == OracleContactKind.CornerOnVertex)
            {
                interior[existing] = new OracleContact(cos, sin, kind, corner, point);
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // O7 — test de secteur fermé (T_∩(I) ≠ ∅) et recherche d'un témoin de chevauchement
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// O7. T_∩(I) ≠ ∅ ? Identité d'union D-2 pour les fermés : K(θ) rencontre Q pour un θ ∈ I si et seulement si
    /// une pose de frontière de huitième rencontre Q (O2 ≠ séparé) ou si un secteur fermé S_j rencontre Q.
    /// </summary>
    public static bool SweepMeetsClosed(OracleRotation rotation, IReadOnlyList<Vec> fixedShape)
    {
        for (int step = 0; step <= rotation.Eighths; step++)
        {
            Direction heading = Turn(rotation.Heading, rotation.Sigma * step);
            Vec[] pose = FootprintVertices(rotation.Center, rotation.HalfWidth, rotation.HalfDepth, heading);
            if (ClipRelation(pose, fixedShape) != OracleRelation.Separated)
            {
                return true;
            }
        }

        for (int step = 1; step <= rotation.Eighths; step++)
        {
            Vec[] from = CornerOffsets(rotation.HalfWidth, rotation.HalfDepth, Turn(rotation.Heading, rotation.Sigma * (step - 1)));
            Vec[] to = CornerOffsets(rotation.HalfWidth, rotation.HalfDepth, Turn(rotation.Heading, rotation.Sigma * step));
            for (int corner = 0; corner < 4; corner++)
            {
                if (ClosedSectorMeets(rotation.Center, from[corner], to[corner], rotation.RadiusSquared, fixedShape))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Secteur FERMÉ de sommet c, de rayon² r², entre les rayons <paramref name="from"/> et <paramref name="to"/>
    /// (angle &lt; π) : rencontre-t-il Q ? P = coin angulaire fermé ∩ Q, éventuellement réduit à un point ou à un
    /// segment ; la réponse est P ≠ ∅ et dist²(c, P) ≤ r².
    /// </summary>
    public static bool ClosedSectorMeets(Vec center, Vec from, Vec to, Rational radiusSquared, IReadOnlyList<Vec> fixedShape)
    {
        if (from.Cross(to).Sign < 0)
        {
            (from, to) = (to, from);
        }

        List<Vec> piece = fixedShape.Select(vertex => vertex - center).ToList();
        Vec first = from;
        Vec second = to;
        piece = ClipHalfPlane(piece, p => first.Cross(p));
        if (piece.Count > 0)
        {
            piece = ClipHalfPlane(piece, p => p.Cross(second));
        }

        if (piece.Count == 0)
        {
            return false;
        }

        return DistanceSquaredFromOrigin(piece).CompareTo(radiusSquared) <= 0;
    }

    /// <summary>
    /// Distance² de l'origine à un convexe donné par une liste cyclique de points, qui peut décrire un point,
    /// un segment (avec répétitions) ou un polygone d'aire non nulle.
    /// </summary>
    public static Surd DistanceSquaredFromOrigin(IReadOnlyList<Vec> piece)
    {
        int orientation = TwiceArea(piece).Sign;
        if (orientation != 0)
        {
            bool inside = true;
            for (int index = 0; index < piece.Count && inside; index++)
            {
                Vec start = piece[index];
                Vec edge = piece[(index + 1) % piece.Count] - start;
                if (edge.Cross(new Vec(0, 0) - start).Sign * orientation < 0)
                {
                    inside = false;
                }
            }

            if (inside)
            {
                return Surd.Zero;
            }
        }

        Surd best = piece[0].Dot(piece[0]);
        for (int index = 0; index < piece.Count; index++)
        {
            best = Surd.Min(best, SegmentDistanceSquared(piece[index], piece[(index + 1) % piece.Count]));
        }

        return best;
    }

    /// <summary>Distance² de l'origine au segment [a, b], sans division sauf pour la distance perpendiculaire.</summary>
    public static Surd SegmentDistanceSquared(Vec a, Vec b)
    {
        Vec d = b - a;
        Surd lengthSquared = d.Dot(d);
        if (lengthSquared.Sign == 0 || a.Dot(d).Sign >= 0)
        {
            return a.Dot(a);
        }

        if (b.Dot(d).Sign <= 0)
        {
            return b.Dot(b);
        }

        Surd cross = a.Cross(b);
        return cross * cross / lengthSquared;
    }

    /// <summary>
    /// O7. Recherche, par subdivision jusqu'au niveau <paramref name="maxDepth"/>, d'un angle θ ∈ I à
    /// u = tan(θ/2) rationnel tel que K(θ) chevauche Q (O2). Rend null si aucun témoin n'est trouvé.
    /// </summary>
    public static (Surd Cos, Surd Sin)? FindOverlapWitness(OracleRotation rotation, IReadOnlyList<Vec> fixedShape, int maxDepth)
    {
        foreach ((Surd cos, Surd sin) in RotationSamples(rotation, maxDepth))
        {
            if (ClipRelation(rotation.Pose(cos, sin), fixedShape) == OracleRelation.Overlap)
            {
                return (cos, sin);
            }
        }

        return null;
    }

    /// <summary>Niveau de subdivision du premier témoin de chevauchement (O7), ou −1 s'il n'y en a pas.</summary>
    public static int WitnessDepth(OracleRotation rotation, IReadOnlyList<Vec> fixedShape, int maxDepth)
    {
        for (int depth = 0; depth <= maxDepth; depth++)
        {
            foreach ((Surd cos, Surd sin) in RotationSamplesAtDepth(rotation, depth))
            {
                if (ClipRelation(rotation.Pose(cos, sin), fixedShape) == OracleRelation.Overlap)
                {
                    return depth;
                }
            }
        }

        return -1;
    }

    // ------------------------------------------------------------------------------------------------
    // Calcul direct en BigInteger (contrôle du mode commun)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Signe exact de a + b√2 avec a = aNum/aDen et b = bNum/bDen (dénominateurs > 0), sans
    /// <see cref="Surd"/> ni <see cref="Rational"/>. On se ramène à X + Y√2 (X, Y entiers). Si Y ≠ 0,
    /// |X + Y√2| ≥ 1/(|X| + 2|Y|) car X² − 2Y² est un entier non nul ; avec s = ⌊√(2N²)⌋ et
    /// N > |Y|(|X| + 2|Y|), √2 ∈ [s/N, (s + 1)/N[ et l'encadrement de X + Y√2 a le signe exact.
    /// </summary>
    public static int DirectSign(BigInteger aNum, BigInteger aDen, BigInteger bNum, BigInteger bDen)
    {
        if (aDen.Sign <= 0 || bDen.Sign <= 0)
        {
            throw new ArgumentException("Dénominateurs strictement positifs attendus.");
        }

        BigInteger x = aNum * bDen;
        BigInteger y = bNum * aDen;
        if (y.IsZero)
        {
            return x.Sign;
        }

        BigInteger n = BigInteger.Abs(y) * (BigInteger.Abs(x) + 2 * BigInteger.Abs(y)) + 1;
        BigInteger s = IntegerSquareRoot(2 * n * n);
        BigInteger low = x * n + y * (y.Sign > 0 ? s : s + 1);
        BigInteger high = x * n + y * (y.Sign > 0 ? s + 1 : s);
        if (low.Sign != high.Sign || low.IsZero)
        {
            throw new InvalidOperationException("Encadrement de √2 insuffisant : contradiction avec la borne inférieure.");
        }

        return low.Sign;
    }

    /// <summary>⌊√n⌋ par la méthode de Newton entière.</summary>
    public static BigInteger IntegerSquareRoot(BigInteger n)
    {
        if (n.Sign < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n));
        }

        if (n < 2)
        {
            return n;
        }

        BigInteger x = n;
        BigInteger y = (x + 1) / 2;
        while (y < x)
        {
            x = y;
            y = (x + n / x) / 2;
        }

        return x;
    }
}
