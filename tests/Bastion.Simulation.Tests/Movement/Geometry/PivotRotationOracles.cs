using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Rotation d'une emprise rectangulaire autour d'un pivot décalé le long de sa face (extension LOT-1T du noyau),
/// décrite sans aucun type du noyau : pivot c, demi-largeur a, demi-profondeur b, décalage d (centre du rectangle
/// = c − d·face), cap initial, sens σ (+1 horaire, −1 antihoraire) et amplitude k huitièmes de tour.
/// </summary>
/// <remarks>
/// Les décalages o_j du pivot vers les coins sont construits ici, depuis <see cref="ExactOracles.CornerOffsets"/>, et
/// R_j² est MESURÉ (|o_j|², dont la partie en √2 doit être nulle) : aucune formule du noyau n'est reprise.
/// </remarks>
internal sealed class PivotRotation
{
    public PivotRotation(Vec pivot, Rational halfWidth, Rational halfDepth, Rational pivotOffset, Direction heading, int sigma, int eighths)
    {
        if (sigma != 1 && sigma != -1)
        {
            throw new ArgumentOutOfRangeException(nameof(sigma), sigma, "σ vaut +1 ou −1.");
        }

        if (eighths < 1 || eighths > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(eighths), eighths, "Amplitude de 1 à 4 huitièmes.");
        }

        Pivot = pivot;
        HalfWidth = halfWidth;
        HalfDepth = halfDepth;
        PivotOffset = pivotOffset;
        Heading = heading;
        Sigma = sigma;
        Eighths = eighths;
        Center = PivotOracles.CenterOf(pivot, pivotOffset, heading);
        Offsets = PivotOracles.PivotCornerOffsets(halfWidth, halfDepth, pivotOffset, heading);
        RadiiSquared = Offsets.Select(PivotOracles.SquaredLength).ToArray();
        (EndCos, EndSin) = ExactOracles.EighthTurns(sigma * eighths);

        // Quatre quadrants du rectangle, coupé par les deux droites du pivot parallèles à ses côtés ; chacun a le pivot
        // pour sommet (décalages depuis le pivot, au cap initial).
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)heading);
        Vec lateral = ExactOracles.Rotate(new Vec(1, 0), cos, sin) * halfWidth;
        Vec front = PivotOracles.Face(heading) * (halfDepth - pivotOffset);
        Vec back = PivotOracles.Face(heading) * -(halfDepth + pivotOffset);
        Vec zero = new(0, 0);
        Vec opposite = zero - lateral;
        QuadrantOffsets =
        [
            [zero, lateral, lateral + front, front],
            [zero, lateral, lateral + back, back],
            [zero, opposite, opposite + back, back],
            [zero, opposite, opposite + front, front],
        ];
    }

    public Vec Pivot { get; }

    public Rational HalfWidth { get; }

    public Rational HalfDepth { get; }

    /// <summary>Décalage d du pivot le long de la face, compté depuis le centre du rectangle.</summary>
    public Rational PivotOffset { get; }

    public Direction Heading { get; }

    public int Sigma { get; }

    public int Eighths { get; }

    /// <summary>Centre du rectangle au cap initial : c − d·face.</summary>
    public Vec Center { get; }

    /// <summary>Décalages o_j du pivot vers les coins de rangs 0 à 3, au cap initial.</summary>
    public Vec[] Offsets { get; }

    /// <summary>R_j² = |o_j|², mesurés.</summary>
    public Rational[] RadiiSquared { get; }

    /// <summary>Sommets (décalages depuis le pivot) des quatre quadrants du rectangle découpé au pivot, au cap initial.</summary>
    public Vec[][] QuadrantOffsets { get; }

    /// <summary>cos θ_f, θ_f = σ·k·45° compté depuis le cap initial.</summary>
    public Surd EndCos { get; }

    /// <summary>sin θ_f (signé).</summary>
    public Surd EndSin { get; }

    public Direction EndHeading => ExactOracles.Turn(Heading, Sigma * Eighths);

    public Rational MaxRadiusSquared => RadiiSquared.Aggregate((x, y) => x.CompareTo(y) >= 0 ? x : y);

    /// <summary>
    /// Rotation centrée de mêmes σ, k et cap, qui ne sert qu'à tirer les angles d'échantillonnage d'O5 : ceux-ci ne
    /// dépendent que de σ, de k et de θ_f, et chaque pose est ensuite calculée ici, autour du pivot.
    /// </summary>
    public OracleRotation SamplingProxy => new(Pivot, HalfWidth, HalfDepth, Heading, Sigma, Eighths);

    /// <summary>Sommets de K(θ) = c + R_θ o_j, θ donné par (cos θ, sin θ), coins dans l'ordre de leurs rangs.</summary>
    public Vec[] Pose(Surd cos, Surd sin) => Offsets.Select(offset => Pivot + ExactOracles.Rotate(offset, cos, sin)).ToArray();

    /// <summary>Emprise de même pivot et de même décalage au cap donné, construite directement (sans rotation).</summary>
    public Vec[] PoseAtHeading(Direction heading) =>
        ExactOracles.FootprintVertices(PivotOracles.CenterOf(Pivot, PivotOffset, heading), HalfWidth, HalfDepth, heading);

    /// <summary>Rotation de <paramref name="heading"/> vers <paramref name="end"/> dans le sens donné.</summary>
    public static PivotRotation Between(Vec pivot, Rational halfWidth, Rational halfDepth, Rational pivotOffset, Direction heading, Direction end, RotationSense sense)
    {
        int clockwise = ((int)end - (int)heading + 8) % 8;
        int sigma = sense == RotationSense.Clockwise ? 1 : -1;
        int eighths = sigma > 0 ? clockwise : (8 - clockwise) % 8;
        return new PivotRotation(pivot, halfWidth, halfDepth, pivotOffset, heading, sigma, eighths);
    }

    public override string ToString() =>
        $"K pivot ({Pivot.X}, {Pivot.Y}), a = {HalfWidth}, b = {HalfDepth}, d = {PivotOffset}, cap {Heading}, σ = {Sigma}, k = {Eighths}";
}

/// <summary>
/// Oracles exacts de la rotation à pivot décalé (LOT-1T), écrits dans les tests et indépendants du noyau : aucun type
/// du noyau n'est appelé ici (ni <c>ContactGeometry</c>, ni <c>Footprint</c>, ni <c>ConvexPolygon</c>, ni leurs
/// résultats). Ils réutilisent les outils statiques d'<see cref="ExactOracles"/> (découpage exact O2, angles O5,
/// secteur fermé O7, enveloppe convexe, distance à l'origine), avec le même mode commun documenté.
/// </summary>
/// <remarks>
/// <para>
/// P1 : témoin de chevauchement, relation statique exacte par découpage (O2) aux deux poses extrêmes puis aux angles à
/// demi-tangente exacte d'O5 ; P1 bis, pour les chevauchements très minces : témoin visé, angle où un coin s'aligne
/// sur un sommet de Q ou sur le pied d'une perpendiculaire issue du pivot, encadré par dichotomie exacte.
/// P2 : réunion FERMÉE par coin (D-2 étendu, version fermée) : poses de frontière de huitième et secteurs fermés de
/// sommet le pivot, chacun à SON R_j² mesuré. P3 : liste attendue des contacts (P-CE1 étendu), types (i) et (ii)
/// cherchés coin par coin avec R_j².
/// </para>
/// <para>
/// P4 : certificat d'absence qui ne repose PAS sur D-2. Entre deux angles θ₁ et θ₂ d'écart au plus 45°, chaque coin
/// parcourt un arc contenu dans le triangle formé par sa corde et le point T où se coupent les tangentes aux deux
/// extrémités : T = c + (R_θ₁ o_j + R_θ₂ o_j) / (1 + cos(θ₂ − θ₁)), exact dans ℚ(√2). Chaque pose intermédiaire,
/// enveloppe convexe de ses coins, est donc contenue dans l'enveloppe convexe H des deux poses et des quatre points T.
/// Si int H ∩ int Q = ∅ (resp. H ∩ Q = ∅) sur chaque morceau, aucune pose de I ne chevauche (resp. ne rencontre) Q.
/// À défaut, la même enveloppe est construite pour chacun des quatre quadrants du rectangle coupé par les deux droites
/// du pivot parallèles à ses côtés (chaque quadrant a le pivot pour sommet, leur réunion est la pose) ; il suffit que
/// les quatre soient libres, car un ouvert non vide recouvert par quatre fermés rencontre l'intérieur de l'un d'eux.
/// Ces enveloppes collent mieux au balayage quand un côté touche Q dans une pose extrême. Les morceaux sont coupés aux
/// huitièmes, aux angles de contact attendus, puis en deux tant qu'il le faut, par demi-tangente relative (dans
/// ℚ(√2)). P5 : borne du disque, toute pose étant dans le disque fermé de centre le pivot et de rayon max R_j.
/// </para>
/// </remarks>
internal static class PivotOracles
{
    /// <summary>Précision des témoins visés : dichotomie jusqu'à 2^−32 sur la demi-tangente relative.</summary>
    public const int AimedBits = 32;

    /// <summary>tan 22,5° = √2 − 1 : demi-tangente d'un huitième de tour.</summary>
    private static readonly Surd EighthHalfTangent = new(-1, 1);

    /// <summary>Vecteur de face du cap, R_θ(0, −1), construit par rotation de l'axe nord.</summary>
    public static Vec Face(Direction heading)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)heading);
        return ExactOracles.Rotate(new Vec(0, -1), cos, sin);
    }

    /// <summary>Centre du rectangle dont le pivot est donné : c − d·face.</summary>
    public static Vec CenterOf(Vec pivot, Rational pivotOffset, Direction heading) => pivot - Face(heading) * pivotOffset;

    /// <summary>Décalages du pivot vers les coins : décalages depuis le centre, moins d·face.</summary>
    public static Vec[] PivotCornerOffsets(Rational halfWidth, Rational halfDepth, Rational pivotOffset, Direction heading)
    {
        Vec shift = Face(heading) * pivotOffset;
        return ExactOracles.CornerOffsets(halfWidth, halfDepth, heading).Select(offset => offset - shift).ToArray();
    }

    /// <summary>|v|², dont la partie en √2 doit être nulle (vecteur d'une emprise : cadre orthonormé).</summary>
    public static Rational SquaredLength(Vec vector)
    {
        Surd square = vector.Dot(vector);
        if (square.B.Sign != 0)
        {
            throw new InvalidOperationException($"Oracle à pivot : |v|² = {square} n'est pas rationnel.");
        }

        return square.A;
    }

    // ------------------------------------------------------------------------------------------------
    // P1 — échantillons et témoin de chevauchement
    // ------------------------------------------------------------------------------------------------

    /// <summary>Angles d'O5 des niveaux 0 à <paramref name="maxDepth"/> (ils ne dépendent que de σ, k et θ_f).</summary>
    public static IEnumerable<(Surd Cos, Surd Sin)> Samples(PivotRotation rotation, int maxDepth) =>
        ExactOracles.RotationSamples(rotation.SamplingProxy, maxDepth);

    /// <summary>Premier angle θ ∈ I à demi-tangente exacte où K(θ) chevauche Q (O2), avec son niveau ; null sinon.</summary>
    public static (Surd Cos, Surd Sin, int Depth)? FindOverlapWitness(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, int maxDepth)
    {
        // O5 n'échantillonne pas la pose finale exacte quand sa demi-tangente est irrationnelle ou infinie (1, 3 ou
        // 4 huitièmes) : les deux poses extrêmes, qui appartiennent à I fermé, sont essayées d'abord, au niveau 0.
        foreach ((Surd cos, Surd sin) in new[] { ((Surd)1, (Surd)0), (rotation.EndCos, rotation.EndSin) })
        {
            if (ExactOracles.ClipRelation(rotation.Pose(cos, sin), fixedShape) == OracleRelation.Overlap)
            {
                return (cos, sin, 0);
            }
        }

        OracleRotation proxy = rotation.SamplingProxy;
        for (int depth = 0; depth <= maxDepth; depth++)
        {
            foreach ((Surd cos, Surd sin) in ExactOracles.RotationSamplesAtDepth(proxy, depth))
            {
                if (ExactOracles.ClipRelation(rotation.Pose(cos, sin), fixedShape) == OracleRelation.Overlap)
                {
                    return (cos, sin, depth);
                }
            }
        }

        return null;
    }

    // ------------------------------------------------------------------------------------------------
    // P2 — réunion fermée, un secteur par coin à son propre rayon
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// T_∩(I) ≠ ∅ selon D-2 étendu (version fermée) : une pose de frontière de huitième rencontre Q (O2 ≠ séparé), ou
    /// un secteur fermé de sommet le pivot, de rayon² R_j², entre o_j au huitième m − 1 et o_j au huitième m, rencontre Q.
    /// </summary>
    public static bool SweepMeetsClosed(PivotRotation rotation, IReadOnlyList<Vec> fixedShape)
    {
        for (int step = 0; step <= rotation.Eighths; step++)
        {
            Direction heading = ExactOracles.Turn(rotation.Heading, rotation.Sigma * step);
            if (ExactOracles.ClipRelation(rotation.PoseAtHeading(heading), fixedShape) != OracleRelation.Separated)
            {
                return true;
            }
        }

        for (int step = 1; step <= rotation.Eighths; step++)
        {
            Vec[] from = OffsetsAt(rotation, ExactOracles.Turn(rotation.Heading, rotation.Sigma * (step - 1)));
            Vec[] to = OffsetsAt(rotation, ExactOracles.Turn(rotation.Heading, rotation.Sigma * step));
            for (int corner = 0; corner < 4; corner++)
            {
                if (ExactOracles.ClosedSectorMeets(rotation.Pivot, from[corner], to[corner], rotation.RadiiSquared[corner], fixedShape))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Décalages du pivot vers les coins de la pose de même pivot au cap donné.</summary>
    public static Vec[] OffsetsAt(PivotRotation rotation, Direction heading) =>
        PivotCornerOffsets(rotation.HalfWidth, rotation.HalfDepth, rotation.PivotOffset, heading);

    // ------------------------------------------------------------------------------------------------
    // P3 — liste attendue des contacts d'une rotation sans chevauchement
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Liste attendue (P-CE1 étendu et sa réciproque) : pose initiale en contact selon O2 ; angles intérieurs où un coin
    /// j atteint un sommet w de Q avec |w − c|² = R_j² (type (i)) ou le pied, dans l'arête, de la perpendiculaire
    /// abaissée de c sur une arête, à distance² R_j² (type (ii)) ; pose finale en contact. Fusion par (cos, sin) en
    /// gardant le type (i) ; tri par cos décroissant. N'a de sens que si la rotation ne chevauche pas.
    /// </summary>
    public static List<OracleContact> ExpectedContacts(PivotRotation rotation, IReadOnlyList<Vec> fixedShape)
    {
        var result = new List<OracleContact>();
        if (ExactOracles.ClipRelation(rotation.Pose(1, 0), fixedShape) == OracleRelation.Contact)
        {
            result.Add(new OracleContact(1, 0, OracleContactKind.StartPose, null, null));
        }

        var interior = new List<OracleContact>();
        foreach (Vec vertex in fixedShape)
        {
            Vec relative = vertex - rotation.Pivot;
            Surd distanceSquared = relative.Dot(relative);
            for (int corner = 0; corner < 4; corner++)
            {
                if (distanceSquared.CompareTo(rotation.RadiiSquared[corner]) == 0)
                {
                    AddInterior(interior, rotation, corner, relative, vertex, OracleContactKind.CornerOnVertex);
                }
            }
        }

        for (int index = 0; index < fixedShape.Count; index++)
        {
            Vec first = fixedShape[index];
            Vec edge = fixedShape[(index + 1) % fixedShape.Count] - first;
            Vec toPivot = rotation.Pivot - first;
            Surd lengthSquared = edge.Dot(edge);
            Surd along = toPivot.Dot(edge);
            if (along.Sign < 0 || along.CompareTo(lengthSquared) > 0)
            {
                continue;
            }

            // Distance² du pivot à la droite : (edge × (c − q₁))² / |edge|².
            Surd cross = edge.Cross(toPivot);
            Vec foot = first + edge * (along / lengthSquared);
            for (int corner = 0; corner < 4; corner++)
            {
                if ((cross * cross).CompareTo(rotation.RadiiSquared[corner] * lengthSquared) == 0)
                {
                    AddInterior(interior, rotation, corner, foot - rotation.Pivot, foot, OracleContactKind.CornerOnEdge);
                }
            }
        }

        interior.Sort((left, right) => right.Cos.CompareTo(left.Cos));
        result.AddRange(interior);
        if (ExactOracles.ClipRelation(rotation.Pose(rotation.EndCos, rotation.EndSin), fixedShape) == OracleRelation.Contact)
        {
            result.Add(new OracleContact(rotation.EndCos, rotation.EndSin, OracleContactKind.EndPose, null, null));
        }

        return result;
    }

    private static void AddInterior(List<OracleContact> interior, PivotRotation rotation, int corner, Vec relative, Vec point, OracleContactKind kind)
    {
        // R_θ o_j = w − c avec |w − c| = |o_j| : cos θ = o_j·(w − c)/R_j², sin θ = o_j × (w − c)/R_j².
        Vec offset = rotation.Offsets[corner];
        Surd radiusSquared = rotation.RadiiSquared[corner];
        Surd cos = offset.Dot(relative) / radiusSquared;
        Surd sin = offset.Cross(relative) / radiusSquared;
        bool strictlyInside = sin.Sign == rotation.Sigma
            && (rotation.Eighths == 4 || cos.CompareTo(rotation.EndCos) > 0);
        if (!strictlyInside)
        {
            return;
        }

        int existing = interior.FindIndex(c => c.Cos.CompareTo(cos) == 0 && c.Sin.CompareTo(sin) == 0);
        if (existing < 0)
        {
            interior.Add(new OracleContact(cos, sin, kind, corner, point));
            return;
        }

        OracleContact previous = interior[existing];
        if (previous.Corner != corner || previous.Point is not Vec previousPoint || !ExactOracles.SamePoint(previousPoint, point))
        {
            throw new InvalidOperationException($"Oracle à pivot : deux contacts distincts au même angle ({cos}, {sin}).");
        }

        if (kind == OracleContactKind.CornerOnVertex)
        {
            interior[existing] = new OracleContact(cos, sin, kind, corner, point);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // P4 — certificat d'absence par enveloppes (indépendant de D-2) ; P5 — borne du disque
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P4. Vrai si, morceau par morceau, l'enveloppe H (deux poses extrêmes du morceau et quatre points de tangence),
    /// ou à défaut chacune des quatre enveloppes de quadrant, ne chevauche pas Q (<paramref name="closed"/> faux) ou ne
    /// le rencontre pas (<paramref name="closed"/> vrai). Un morceau qui échoue est coupé en deux, jusqu'à
    /// <paramref name="maxDepth"/> fois. Faux = non prouvé.
    /// </summary>
    public static bool HullCertificate(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, bool closed, int maxDepth, IEnumerable<(Surd Cos, Surd Sin)> breakpoints)
    {
        var cuts = breakpoints.ToList();
        (Surd eighthCos, Surd _) = ExactOracles.EighthTurns(1);
        for (int step = 0; step < rotation.Eighths; step++)
        {
            (Surd baseCos, Surd baseSin) = ExactOracles.EighthTurns(rotation.Sigma * step);
            var halfTangents = new List<Surd> { 0, EighthHalfTangent };
            foreach ((Surd cos, Surd sin) in cuts)
            {
                // ψ = θ* − σ·step·45° ; φ = σψ ; coupure si 0 < φ < 45°, à u = tan(φ/2) = sin φ / (1 + cos φ).
                Surd psiCos = cos * baseCos + sin * baseSin;
                Surd phiSin = (sin * baseCos - cos * baseSin) * rotation.Sigma;
                if (phiSin.Sign > 0 && psiCos.CompareTo(eighthCos) > 0)
                {
                    Surd u = phiSin / (1 + psiCos);
                    if (!halfTangents.Any(existing => existing.CompareTo(u) == 0))
                    {
                        halfTangents.Add(u);
                    }
                }
            }

            halfTangents.Sort((x, y) => x.CompareTo(y));
            for (int index = 0; index + 1 < halfTangents.Count; index++)
            {
                if (!PieceIsClear(rotation, fixedShape, closed, baseCos, baseSin, halfTangents[index], halfTangents[index + 1], maxDepth))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>θ = σ·step·45° + σφ, φ = 2 atan u, donné par (cos, sin).</summary>
    private static (Surd Cos, Surd Sin) AngleAt(int sigma, Surd baseCos, Surd baseSin, Surd u)
    {
        (Surd cos, Surd sin) = ExactOracles.FromHalfTangent(u);
        Surd signedSin = sin * sigma;
        return (baseCos * cos - baseSin * signedSin, baseSin * cos + baseCos * signedSin);
    }

    private static bool PieceIsClear(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, bool closed, Surd baseCos, Surd baseSin, Surd low, Surd high, int depthLeft)
    {
        (Surd cos1, Surd sin1) = AngleAt(rotation.Sigma, baseCos, baseSin, low);
        (Surd cos2, Surd sin2) = AngleAt(rotation.Sigma, baseCos, baseSin, high);
        Surd scale = (Surd)1 / (1 + cos1 * cos2 + sin1 * sin2);

        // Enveloppe du rectangle entier ; à défaut, enveloppes des quatre quadrants (leur réunion contient aussi chaque
        // pose intermédiaire, et elle colle mieux au balayage quand un côté pivote autour du pied de la perpendiculaire).
        if (HullIsClear(rotation, rotation.Offsets, fixedShape, closed, cos1, sin1, cos2, sin2, scale)
            || rotation.QuadrantOffsets.All(quadrant => HullIsClear(rotation, quadrant, fixedShape, closed, cos1, sin1, cos2, sin2, scale)))
        {
            return true;
        }

        if (depthLeft == 0)
        {
            return false;
        }

        Surd middle = (low + high) * Rational.Half;
        return PieceIsClear(rotation, fixedShape, closed, baseCos, baseSin, low, middle, depthLeft - 1)
            && PieceIsClear(rotation, fixedShape, closed, baseCos, baseSin, middle, high, depthLeft - 1);
    }

    /// <summary>Enveloppe des sommets donnés aux deux angles et de leurs points de tangence : libre de Q ?</summary>
    private static bool HullIsClear(PivotRotation rotation, IReadOnlyList<Vec> offsets, IReadOnlyList<Vec> fixedShape, bool closed, Surd cos1, Surd sin1, Surd cos2, Surd sin2, Surd scale)
    {
        var points = new List<Vec>(3 * offsets.Count);
        foreach (Vec offset in offsets)
        {
            Vec first = ExactOracles.Rotate(offset, cos1, sin1);
            Vec second = ExactOracles.Rotate(offset, cos2, sin2);
            points.Add(rotation.Pivot + first);
            points.Add(rotation.Pivot + second);
            points.Add(rotation.Pivot + (first + second) * scale);
        }

        OracleRelation relation = ExactOracles.ClipRelation(ExactOracles.ConvexHull(points), fixedShape);
        return closed ? relation == OracleRelation.Separated : relation != OracleRelation.Overlap;
    }

    /// <summary>
    /// P1 bis. Témoin visé, pour les chevauchements très minces où un coin dépasse à peine un sommet de Q ou une arête près
    /// du pied de la perpendiculaire issue du pivot. Pour chaque huitième, chaque coin j et chaque cible t (sommet de Q,
    /// ou pied dans l'arête), l'angle où la direction de R_θ o_j passe par celle de t − c est encadré par dichotomie
    /// exacte sur la demi-tangente relative (signe de (R_θ o_j) × (t − c)), jusqu'à 2^−<paramref name="bits"/> ; les bornes
    /// et le milieu de l'encadrement final sont essayés par O2.
    /// </summary>
    public static (Surd Cos, Surd Sin)? FindAimedWitness(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, int bits)
    {
        var targets = fixedShape.Select(vertex => vertex - rotation.Pivot).ToList();
        for (int index = 0; index < fixedShape.Count; index++)
        {
            Vec first = fixedShape[index];
            Vec edge = fixedShape[(index + 1) % fixedShape.Count] - first;
            Surd along = (rotation.Pivot - first).Dot(edge);
            if (along.Sign > 0 && along.CompareTo(edge.Dot(edge)) < 0)
            {
                targets.Add(first + edge * (along / edge.Dot(edge)) - rotation.Pivot);
            }
        }

        for (int step = 0; step < rotation.Eighths; step++)
        {
            (Surd baseCos, Surd baseSin) = ExactOracles.EighthTurns(rotation.Sigma * step);
            foreach (Vec offset in rotation.Offsets)
            {
                foreach (Vec target in targets)
                {
                    int Side(Surd u)
                    {
                        (Surd cos, Surd sin) = AngleAt(rotation.Sigma, baseCos, baseSin, u);
                        return ExactOracles.Rotate(offset, cos, sin).Cross(target).Sign;
                    }

                    Surd low = 0;
                    Surd high = EighthHalfTangent;
                    int lowSide = Side(low);
                    int highSide = Side(high);
                    if (lowSide == 0 || highSide == 0 || lowSide == highSide)
                    {
                        continue;
                    }

                    for (int iteration = 0; iteration < bits; iteration++)
                    {
                        Surd middle = (low + high) * Rational.Half;
                        int middleSide = Side(middle);
                        if (middleSide == 0)
                        {
                            low = middle;
                            high = middle;
                            break;
                        }

                        if (middleSide == lowSide)
                        {
                            low = middle;
                        }
                        else
                        {
                            high = middle;
                        }
                    }

                    foreach (Surd u in new[] { low, (low + high) * Rational.Half, high })
                    {
                        (Surd cos, Surd sin) = AngleAt(rotation.Sigma, baseCos, baseSin, u);
                        if (ExactOracles.Rotate(offset, cos, sin).Dot(target).Sign > 0
                            && ExactOracles.ClipRelation(rotation.Pose(cos, sin), fixedShape) == OracleRelation.Overlap)
                        {
                            return (cos, sin);
                        }
                    }
                }
            }
        }

        return null;
    }

    /// <summary>P5. Vrai si la distance² du pivot à Q dépasse max R_j² : aucune pose ne rencontre Q.</summary>
    public static bool BeyondReach(PivotRotation rotation, IReadOnlyList<Vec> fixedShape)
    {
        List<Vec> relative = fixedShape.Select(vertex => vertex - rotation.Pivot).ToList();
        return ExactOracles.DistanceSquaredFromOrigin(relative).CompareTo(rotation.MaxRadiusSquared) > 0;
    }

    /// <summary>Angles intérieurs (types (i) et (ii)) d'une liste de contacts.</summary>
    public static List<(Surd Cos, Surd Sin)> InteriorAngles(IEnumerable<OracleContact> contacts) =>
        contacts
            .Where(contact => contact.Kind is OracleContactKind.CornerOnVertex or OracleContactKind.CornerOnEdge)
            .Select(contact => (contact.Cos, contact.Sin))
            .ToList();
}

/// <summary>Bilan d'une confrontation du noyau aux oracles à pivot (<see cref="PivotKernelCheck.Rotation"/>).</summary>
internal sealed class PivotOutcome
{
    public required RotationContactResult Result { get; init; }

    /// <summary>T_∩(I) ≠ ∅ selon la réunion fermée par coin (P2).</summary>
    public required bool Meets { get; init; }

    /// <summary>Niveau du premier témoin de chevauchement (P1), ou −1.</summary>
    public int WitnessDepth { get; init; } = -1;

    /// <summary>Chevauchement attesté par un témoin visé (P1 bis), faute de témoin échantillonné.</summary>
    public bool AimedWitness { get; init; }

    /// <summary>Sans chevauchement : absence de chevauchement (ou de rencontre, sans contact) prouvée par P4 ou P5.</summary>
    public bool FreeProven { get; init; }
}

/// <summary>
/// Confrontation du noyau étendu (pivot décalé) aux oracles à pivot. Le noyau est appelé sur les deux constructions
/// (<c>new Footprint(centre, a, b, cap, d)</c> et <c>Footprint.AroundPivot</c>), qui doivent répondre à l'identique.
/// </summary>
internal static class PivotKernelCheck
{
    public static Footprint FromCenter(PivotRotation rotation) =>
        new(rotation.Center, rotation.HalfWidth, rotation.HalfDepth, rotation.Heading, rotation.PivotOffset);

    public static Footprint FromPivot(PivotRotation rotation) =>
        Footprint.AroundPivot(rotation.Pivot, rotation.HalfWidth, rotation.HalfDepth, rotation.Heading, rotation.PivotOffset);

    /// <summary>Membres de l'emprise du noyau confrontés à l'oracle (valeurs exactes).</summary>
    public static void SameFootprint(PivotRotation rotation, Footprint footprint, string what)
    {
        ExactAssert.Same(rotation.Pivot, footprint.Pivot, $"{what} : Pivot");
        ExactAssert.Same(rotation.Center, footprint.Center, $"{what} : Center");
        Assert.True(footprint.PivotOffset.CompareTo(rotation.PivotOffset) == 0, $"{what} : PivotOffset {footprint.PivotOffset}.");
        Assert.True(footprint.HalfWidth.CompareTo(rotation.HalfWidth) == 0, $"{what} : HalfWidth.");
        Assert.True(footprint.HalfDepth.CompareTo(rotation.HalfDepth) == 0, $"{what} : HalfDepth.");
        Assert.True(footprint.Heading == rotation.Heading, $"{what} : Heading.");
        Rational expectedRadius = rotation.HalfWidth * rotation.HalfWidth + rotation.HalfDepth * rotation.HalfDepth;
        Assert.True(footprint.RadiusSquared.CompareTo(expectedRadius) == 0, $"{what} : RadiusSquared {footprint.RadiusSquared}, attendu {expectedRadius}.");
        Vec[] fromCenter = ExactOracles.CornerOffsets(rotation.HalfWidth, rotation.HalfDepth, rotation.Heading);
        Assert.Equal(4, footprint.CornerOffsets.Count);
        Assert.Equal(4, footprint.PivotCornerOffsets.Count);
        Assert.Equal(4, footprint.PivotRadiiSquared.Count);
        for (int corner = 0; corner < 4; corner++)
        {
            ExactAssert.Same(fromCenter[corner], footprint.CornerOffsets[corner], $"{what} : CornerOffsets[{corner}]");
            ExactAssert.Same(rotation.Offsets[corner], footprint.PivotCornerOffsets[corner], $"{what} : PivotCornerOffsets[{corner}]");
            Assert.True(
                footprint.PivotRadiiSquared[corner].CompareTo(rotation.RadiiSquared[corner]) == 0,
                $"{what} : PivotRadiiSquared[{corner}] = {footprint.PivotRadiiSquared[corner]}, attendu {rotation.RadiiSquared[corner]}.");
            ExactAssert.Same(rotation.Pivot + rotation.Offsets[corner], footprint.ToPolygon().Vertices[corner], $"{what} : sommet {corner}");
        }
    }

    /// <summary>
    /// Rotation à pivot : noyau (deux constructions, <c>RotationOverlaps</c> et <c>RotationContacts</c>) confronté à
    /// P5 (borne du disque), P1 (échantillons : un chevauchement impose « chevauchement » ; un contact sans
    /// chevauchement doit être listé ; une rencontre impose T_∩(I) ≠ ∅ selon P2), P2 et NV-4. S'il y a chevauchement,
    /// un témoin P1 ou P1 bis est exigé (faute de témoin, l'échec dit d'abord si P4 prouve l'absence, ce qui désignerait
    /// le noyau) ; sinon, les certificats de chaque angle, la liste exacte P3 et la tentative de preuve d'absence par P4.
    /// </summary>
    public static PivotOutcome Rotation(
        PivotRotation rotation,
        IReadOnlyList<Vec> fixedShape,
        string what,
        int sampleDepth = 2,
        int witnessDepth = 10,
        int certificateDepth = 5,
        bool requireFreeProof = false)
    {
        string data = $"{what} : {rotation}, Q = {KernelCheck.Describe(fixedShape)}";
        Footprint fromCenter = FromCenter(rotation);
        Footprint fromPivot = FromPivot(rotation);
        SameFootprint(rotation, fromCenter, $"{data} (constructeur)");
        SameFootprint(rotation, fromPivot, $"{data} (AroundPivot)");

        ConvexPolygon fixedPolygon = KernelCheck.Polygon(fixedShape);
        RotationSense sense = KernelCheck.Sense(rotation.Sigma);
        bool overlaps = ContactGeometry.RotationOverlaps(fromCenter, rotation.EndHeading, sense, fixedPolygon);
        RotationContactResult result = ContactGeometry.RotationContacts(fromCenter, rotation.EndHeading, sense, fixedPolygon);
        Assert.True(overlaps == result.Overlaps, $"{data} : RotationOverlaps et RotationContacts divergent.");
        Assert.True(
            ContactGeometry.RotationOverlaps(fromPivot, rotation.EndHeading, sense, fixedPolygon) == overlaps,
            $"{data} : les deux constructions divergent sur RotationOverlaps.");
        SameKernelAngles(result, ContactGeometry.RotationContacts(fromPivot, rotation.EndHeading, sense, fixedPolygon), $"{data} : constructions");
        if (overlaps)
        {
            Assert.True(result.Angles.Count == 0, $"{data} : une rotation qui chevauche ne porte aucun angle.");
        }

        bool meets = PivotOracles.SweepMeetsClosed(rotation, fixedShape);
        if (PivotOracles.BeyondReach(rotation, fixedShape))
        {
            Assert.False(meets, $"ARRÊT {data} : Q hors de portée (P5), la réunion fermée P2 le rencontre.");
            Assert.False(overlaps, $"ARRÊT {data} : Q hors de portée (P5), le noyau répond « chevauchement ».");
            Assert.True(result.Angles.Count == 0, $"ARRÊT {data} : Q hors de portée (P5), {result.Angles.Count} contact(s).");
            return new PivotOutcome { Result = result, Meets = false, FreeProven = true };
        }

        foreach ((Surd cos, Surd sin) in PivotOracles.Samples(rotation, sampleDepth))
        {
            OracleRelation sample = ExactOracles.ClipRelation(rotation.Pose(cos, sin), fixedShape);
            if (sample != OracleRelation.Separated)
            {
                Assert.True(meets, $"ARRÊT {data} : l'échantillon ({cos}, {sin}) rencontre Q, la réunion fermée P2 non (D-2 étendu).");
            }

            if (sample == OracleRelation.Overlap)
            {
                Assert.True(overlaps, $"ARRÊT {data} : l'échantillon ({cos}, {sin}) chevauche, le noyau répond « sans chevauchement ».");
            }
            else if (sample == OracleRelation.Contact && !overlaps)
            {
                bool listed = result.Angles.Any(a => a.Cos.CompareTo(cos) == 0 && a.Sin.CompareTo(sin) == 0);
                Assert.True(listed, $"ARRÊT {data} : contact à l'échantillon ({cos}, {sin}) absent de la liste.");
            }
        }

        Assert.True(
            meets == (overlaps || result.Angles.Count > 0),
            $"ARRÊT {data} : NV-4, réunion fermée P2 = {meets}, noyau Overlaps = {overlaps}, {result.Angles.Count} angle(s).");

        if (overlaps)
        {
            int? depth = PivotOracles.FindOverlapWitness(rotation, fixedShape, witnessDepth)?.Depth;
            bool aimed = depth is null && PivotOracles.FindAimedWitness(rotation, fixedShape, PivotOracles.AimedBits) is not null;
            if (depth is null && !aimed)
            {
                Assert.False(
                    PivotOracles.HullCertificate(rotation, fixedShape, false, certificateDepth, []),
                    $"ARRÊT {data} : le noyau répond « chevauchement », le certificat d'enveloppes P4 prouve qu'il n'y en a pas.");
                Assert.Fail($"ARRÊT {data} : aucun témoin de chevauchement, ni échantillonné jusqu'au niveau {witnessDepth}, ni visé.");
            }

            return new PivotOutcome { Result = result, Meets = meets, WitnessDepth = depth ?? -1, AimedWitness = aimed };
        }

        Certify(rotation, fixedShape, fixedPolygon, result, data);
        List<OracleContact> expected = PivotOracles.ExpectedContacts(rotation, fixedShape);
        ExactAssert.SameAngles(expected, result.Angles, $"ARRÊT {data} : liste P3");

        // Sans rencontre, l'absence se prouve en fermé ; avec contacts, en ouvert, morceaux coupés aux angles de contact.
        bool freeProven = meets
            ? PivotOracles.HullCertificate(rotation, fixedShape, false, certificateDepth, PivotOracles.InteriorAngles(expected))
            : PivotOracles.HullCertificate(rotation, fixedShape, true, certificateDepth, []);
        Assert.True(freeProven || !requireFreeProof, $"{data} : absence de chevauchement non prouvée par P4 (niveau {certificateDepth}).");
        return new PivotOutcome { Result = result, Meets = meets, FreeProven = freeProven };
    }

    /// <summary>Même résultat du noyau, membre à membre (chevauchement et liste exacte des angles).</summary>
    public static void SameKernelAngles(RotationContactResult expected, RotationContactResult actual, string what)
    {
        Assert.True(expected.Overlaps == actual.Overlaps, $"{what} : Overlaps {expected.Overlaps} / {actual.Overlaps}.");
        string Describe() => $"{what} : [{string.Join("; ", expected.Angles)}] / [{string.Join("; ", actual.Angles)}].";
        Assert.True(expected.Angles.Count == actual.Angles.Count, Describe());
        for (int index = 0; index < expected.Angles.Count; index++)
        {
            RotationContactAngle e = expected.Angles[index];
            RotationContactAngle a = actual.Angles[index];
            bool samePoint = (e.Point, a.Point) switch
            {
                (null, null) => true,
                (Vec ep, Vec ap) => ExactOracles.SamePoint(ep, ap),
                _ => false,
            };
            bool same = e.Cos.CompareTo(a.Cos) == 0 && e.Sin.CompareTo(a.Sin) == 0 && e.Kind == a.Kind && e.Corner == a.Corner && samePoint;
            Assert.True(same, Describe());
        }
    }

    /// <summary>Certificats de chaque angle rendu, autour du pivot et avec le rayon propre du coin.</summary>
    private static void Certify(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, ConvexPolygon fixedPolygon, RotationContactResult result, string data)
    {
        IReadOnlyList<RotationContactAngle> angles = result.Angles;
        for (int index = 0; index < angles.Count; index++)
        {
            RotationContactAngle angle = angles[index];
            string at = $"{data} : angle {index} {angle}";
            ExactAssert.Same(1, angle.Cos * angle.Cos + angle.Sin * angle.Sin, $"{at} : cos² + sin²");
            if (index > 0)
            {
                Assert.True(angles[index - 1].Cos.CompareTo(angle.Cos) > 0, $"{at} : liste triée par cos strictement décroissant (NV-3).");
            }

            Vec[] pose = rotation.Pose(angle.Cos, angle.Sin);
            Assert.True(ExactOracles.ClipRelation(pose, fixedShape) == OracleRelation.Contact, $"ARRÊT {at} : O2 ne voit pas de contact à cet angle.");
            Assert.True(ContactGeometry.Classify(KernelCheck.Polygon(pose), fixedPolygon) == StaticRelation.Contact, $"{at} : Classify à cet angle.");
            switch (angle.Kind)
            {
                case RotationContactKind.StartPose:
                    Assert.True(index == 0, $"{at} : la pose initiale vient en premier.");
                    ExactAssert.Same(1, angle.Cos, $"{at} : cos");
                    ExactAssert.Same(0, angle.Sin, $"{at} : sin");
                    Assert.True(angle.Corner is null && angle.Point is null, $"{at} : ni coin ni point aux poses extrêmes.");
                    break;
                case RotationContactKind.EndPose:
                    Assert.True(index == angles.Count - 1, $"{at} : la pose finale vient en dernier.");
                    ExactAssert.Same(rotation.EndCos, angle.Cos, $"{at} : cos θ_f");
                    ExactAssert.Same(rotation.EndSin, angle.Sin, $"{at} : sin θ_f");
                    Assert.True(angle.Corner is null && angle.Point is null, $"{at} : ni coin ni point aux poses extrêmes.");
                    break;
                default:
                    CertifyInterior(rotation, fixedShape, angle, at);
                    break;
            }
        }
    }

    private static void CertifyInterior(PivotRotation rotation, IReadOnlyList<Vec> fixedShape, RotationContactAngle angle, string at)
    {
        Assert.True(angle.Sin.Sign == rotation.Sigma, $"{at} : sin du signe de σ.");
        if (rotation.Eighths < 4)
        {
            Assert.True(angle.Cos.CompareTo(rotation.EndCos) > 0, $"{at} : cos > cos θ_f.");
        }

        Assert.True(angle.Corner is int corner && corner >= 0 && corner < 4, $"{at} : rang de coin.");
        Assert.True(angle.Point is not null, $"{at} : point de contact.");
        Vec point = angle.Point!.Value;
        int j = angle.Corner!.Value;
        ExactAssert.Same(point, rotation.Pivot + ExactOracles.Rotate(rotation.Offsets[j], angle.Cos, angle.Sin), $"{at} : c + R_θ o_j = w");
        Assert.True(ExactOracles.PointInConvex(point, fixedShape), $"{at} : w ∈ Q.");
        Vec relative = point - rotation.Pivot;
        ExactAssert.Same(rotation.RadiiSquared[j], relative.Dot(relative), $"{at} : |w − c|² = R_j² du coin {j}");

        // P-CE1 (a) étendu : K(θ*) ∩ Q = {w} exactement (O2, dans les deux ordres).
        Vec[] pose = rotation.Pose(angle.Cos, angle.Sin);
        foreach (List<Vec> piece in new[] { ExactOracles.ClipConvex(pose, fixedShape), ExactOracles.ClipConvex(fixedShape, pose) })
        {
            bool single = piece.Count > 0 && piece.All(p => ExactOracles.SamePoint(p, point));
            Assert.True(single, $"ARRÊT {at} : P-CE1 (a), K(θ*) ∩ Q ≠ {{w}} : [{string.Join("; ", piece.Select(p => $"({p.X}, {p.Y})"))}].");
        }

        bool isVertex = ExactOracles.IsVertex(point, fixedShape);
        if (angle.Kind == RotationContactKind.CornerOnVertex)
        {
            Assert.True(isVertex, $"{at} : type (i) exige un sommet de Q.");
            return;
        }

        Assert.True(angle.Kind == RotationContactKind.CornerOnEdge, $"{at} : nature.");
        Assert.False(isVertex, $"{at} : un sommet de Q se déclare de type (i).");
        bool onPerpendicularEdge = false;
        for (int index = 0; index < fixedShape.Count; index++)
        {
            Vec first = fixedShape[index];
            Vec edge = fixedShape[(index + 1) % fixedShape.Count] - first;
            bool onLine = edge.Cross(point - first).Sign == 0;
            bool within = (point - first).Dot(edge).Sign >= 0 && (point - first).Dot(edge).CompareTo(edge.Dot(edge)) <= 0;
            bool perpendicular = relative.Dot(edge).Sign == 0;
            onPerpendicularEdge |= onLine && within && perpendicular;
        }

        Assert.True(onPerpendicularEdge, $"{at} : type (ii) exige w pied de la perpendiculaire issue du pivot, dans une arête de Q.");
    }
}
