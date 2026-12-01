using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Assertions exactes du lot LOT-1M. Aucune égalité structurelle (<c>==</c>, <c>Equals</c>,
/// <c>Assert.Equal</c>, hachage) n'est employée sur <see cref="Surd"/>, <see cref="Rational"/>, <see cref="Vec"/>
/// ni sur les types qui les contiennent : toute comparaison passe par <see cref="Surd.CompareTo(Surd)"/>.
/// </summary>
internal static class ExactAssert
{
    public static Surd N(long value) => value;

    public static Surd F(long numerator, long denominator) => Rational.Of(numerator, denominator);

    /// <summary>an/ad + (bn/bd)·√2.</summary>
    public static Surd S(long an, long ad, long bn, long bd) => new(Rational.Of(an, ad), Rational.Of(bn, bd));

    public static Vec V(Surd x, Surd y) => new(x, y);

    public static Rational Half(long dimension) => Rational.Of(dimension, 2);

    public static void Same(Surd expected, Surd actual, string what)
    {
        if (expected.CompareTo(actual) != 0)
        {
            Assert.Fail($"{what} : attendu {expected}, obtenu {actual}.");
        }
    }

    public static void Same(Vec expected, Vec actual, string what)
    {
        if (!ExactOracles.SamePoint(expected, actual))
        {
            Assert.Fail($"{what} : attendu ({expected.X}, {expected.Y}), obtenu ({actual.X}, {actual.Y}).");
        }
    }

    public static void Empty(ExactInterval actual, string what)
    {
        if (!actual.IsEmpty)
        {
            Assert.Fail($"{what} : attendu ∅, obtenu {actual}.");
        }
    }

    public static void Interval(ExactInterval actual, bool lowerIncluded, Surd lower, Surd upper, bool upperIncluded, string what)
    {
        string expected = $"{(lowerIncluded ? "[" : "]")}{lower}, {upper}{(upperIncluded ? "]" : "[")}";
        bool same = !actual.IsEmpty
            && actual.LowerIncluded == lowerIncluded
            && actual.UpperIncluded == upperIncluded
            && actual.Lower.CompareTo(lower) == 0
            && actual.Upper.CompareTo(upper) == 0;
        if (!same)
        {
            Assert.Fail($"{what} : attendu {expected}, obtenu {actual}.");
        }
    }

    public static void Closed(ExactInterval actual, Surd lower, Surd upper, string what) =>
        Interval(actual, true, lower, upper, true, what);

    public static void Open(ExactInterval actual, Surd lower, Surd upper, string what) =>
        Interval(actual, false, lower, upper, false, what);

    public static void SameInterval(OracleInterval expected, ExactInterval actual, string what)
    {
        if (expected.IsEmpty)
        {
            Empty(actual, what);
            return;
        }

        Interval(actual, expected.LowerIncluded, expected.Lower, expected.Upper, expected.UpperIncluded, what);
    }

    public static void SameInterval(ExactInterval expected, ExactInterval actual, string what)
    {
        if (expected.IsEmpty)
        {
            Empty(actual, what);
            return;
        }

        Interval(actual, expected.LowerIncluded, expected.Lower, expected.Upper, expected.UpperIncluded, what);
    }

    public static void ContactEmpty(ContactTimes actual, string what)
    {
        if (actual.Shape != ContactTimesShape.Empty)
        {
            Assert.Fail($"{what} : attendu T_c = ∅, obtenu {actual}.");
        }
    }

    public static void ContactIs(ContactTimes actual, ContactTimesShape shape, Surd first, Surd second, string what)
    {
        bool same = actual.Shape == shape
            && shape != ContactTimesShape.Empty
            && actual.First.CompareTo(first) == 0
            && actual.Second.CompareTo(second) == 0;
        if (!same)
        {
            Assert.Fail($"{what} : attendu {shape} ({first}, {second}), obtenu {actual.Shape} {actual}.");
        }
    }

    public static void SinglePoint(ContactTimes actual, Surd value, string what) =>
        ContactIs(actual, ContactTimesShape.SinglePoint, value, value, what);

    public static StaticRelation ToKernel(OracleRelation relation) => relation switch
    {
        OracleRelation.Separated => StaticRelation.Separated,
        OracleRelation.Contact => StaticRelation.Contact,
        OracleRelation.Overlap => StaticRelation.Overlap,
        _ => throw new ArgumentOutOfRangeException(nameof(relation)),
    };

    public static RotationContactKind ToKernel(OracleContactKind kind) => kind switch
    {
        OracleContactKind.StartPose => RotationContactKind.StartPose,
        OracleContactKind.EndPose => RotationContactKind.EndPose,
        OracleContactKind.CornerOnVertex => RotationContactKind.CornerOnVertex,
        OracleContactKind.CornerOnEdge => RotationContactKind.CornerOnEdge,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// <summary>Liste EXACTE des angles : longueur, ordre, (cos, sin), nature, coin et point.</summary>
    public static void SameAngles(IReadOnlyList<OracleContact> expected, IReadOnlyList<RotationContactAngle> actual, string what)
    {
        string Describe() =>
            $"{what} : attendu [{string.Join("; ", expected)}], obtenu [{string.Join("; ", actual)}].";
        if (expected.Count != actual.Count)
        {
            Assert.Fail(Describe());
        }

        for (int index = 0; index < expected.Count; index++)
        {
            OracleContact e = expected[index];
            RotationContactAngle a = actual[index];
            bool samePoint = (e.Point, a.Point) switch
            {
                (null, null) => true,
                (Vec ep, Vec ap) => ExactOracles.SamePoint(ep, ap),
                _ => false,
            };
            bool same = e.Cos.CompareTo(a.Cos) == 0
                && e.Sin.CompareTo(a.Sin) == 0
                && ToKernel(e.Kind) == a.Kind
                && e.Corner == a.Corner
                && samePoint;
            if (!same)
            {
                Assert.Fail(Describe());
            }
        }
    }

    /// <summary>Intersection d'un intervalle d'oracle avec [0, 1], calculée indépendamment du noyau.</summary>
    public static OracleInterval ClampToUnit(OracleInterval interval)
    {
        if (interval.IsEmpty)
        {
            return interval;
        }

        Surd lower = interval.Lower;
        bool lowerIncluded = interval.LowerIncluded;
        Surd upper = interval.Upper;
        bool upperIncluded = interval.UpperIncluded;
        if (lower.Sign < 0)
        {
            lower = 0;
            lowerIncluded = true;
        }

        if (upper.CompareTo(1) > 0)
        {
            upper = 1;
            upperIncluded = true;
        }

        int order = lower.CompareTo(upper);
        if (order > 0 || (order == 0 && !(lowerIncluded && upperIncluded)))
        {
            return OracleInterval.Empty;
        }

        return OracleInterval.Create(lower, lowerIncluded, upper, upperIncluded);
    }
}

/// <summary>
/// Confrontation du noyau aux oracles O1 à O7 (C9). Chaque fonction appelle le noyau, calcule la même grandeur
/// par un ou plusieurs oracles indépendants, et échoue au premier désaccord exact en donnant les données du cas.
/// Tout désaccord est une condition d'arrêt du mandat (§12) : il ne se corrige ni par une marge numérique ni en
/// retouchant le test.
/// </summary>
internal static class KernelCheck
{
    public static ConvexPolygon Polygon(IReadOnlyList<Vec> vertices) => new(vertices);

    public static Footprint Footprint(OracleRotation rotation) =>
        new(rotation.Center, rotation.HalfWidth, rotation.HalfDepth, rotation.Heading);

    public static RotationSense Sense(int sigma) => sigma > 0 ? RotationSense.Clockwise : RotationSense.CounterClockwise;

    public static string Describe(IReadOnlyList<Vec> polygon) =>
        "[" + string.Join("; ", polygon.Select(p => $"({p.X}, {p.Y})")) + "]";

    /// <summary>
    /// Relation statique : noyau dans les deux ordres (symétrie), O2 dans les deux ordres, et O1 si
    /// <paramref name="diagonalFrame"/> est fourni (paires alignée/alignée ou diagonale/diagonale).
    /// </summary>
    public static StaticRelation Static(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second, string what, bool? diagonalFrame = null)
    {
        StaticRelation kernel = ContactGeometry.Classify(Polygon(first), Polygon(second));
        StaticRelation swapped = ContactGeometry.Classify(Polygon(second), Polygon(first));
        StaticRelation clip = ExactAssert.ToKernel(ExactOracles.ClipRelation(first, second));
        StaticRelation clipSwapped = ExactAssert.ToKernel(ExactOracles.ClipRelation(second, first));
        string data = $"{what} : K = {Describe(first)}, Q = {Describe(second)}";
        Assert.True(kernel == swapped, $"{data} : noyau non symétrique ({kernel} / {swapped}).");
        Assert.True(clip == clipSwapped, $"{data} : O2 non symétrique ({clip} / {clipSwapped}).");
        Assert.True(kernel == clip, $"ARRÊT {data} : noyau {kernel}, O2 {clip}.");
        bool? common = ExactOracles.CommonBoxFrame(first, second);
        Assert.True(diagonalFrame is null || diagonalFrame == common, $"{data} : repère O1 attendu {diagonalFrame}, trouvé {common}.");
        if (common is bool frame)
        {
            StaticRelation aligned = ExactAssert.ToKernel(ExactOracles.AlignedFrameRelation(first, second, frame));
            Assert.True(kernel == aligned, $"ARRÊT {data} : noyau {kernel}, O1 {aligned}.");
        }

        return kernel;
    }

    /// <summary>
    /// Translation : noyau confronté à O3 (T_∩ et T_o sur ℝ), aux formes et à τ_o recalculés depuis O3
    /// (D-5′, C-4), puis, si <paramref name="sampleTimes"/>, à O4 (bornes, milieux, extérieurs) avec la relation
    /// O2 et la relation du noyau à chaque instant échantillonné (postcondition de <c>Translate</c>).
    /// </summary>
    public static TranslationContact Translation(IReadOnlyList<Vec> moving, Vec displacement, IReadOnlyList<Vec> fixedShape, string what, bool sampleTimes = true)
    {
        ConvexPolygon fixedPolygon = Polygon(fixedShape);
        TranslationContact result = ContactGeometry.Translate(Polygon(moving), displacement, fixedPolygon);
        string data = $"{what} : K₀ = {Describe(moving)}, v = ({displacement.X}, {displacement.Y}), Q = {Describe(fixedShape)}";

        (OracleInterval closed, OracleInterval open) = ExactOracles.MinkowskiTimes(moving, displacement, fixedShape);
        ExactAssert.SameInterval(closed, result.IntersectionOnLine, $"ARRÊT {data} : T_∩ sur ℝ contre O3");
        ExactAssert.SameInterval(open, result.OverlapOnLine, $"ARRÊT {data} : T_o sur ℝ contre O3");
        if (ExactOracles.CommonBoxFrame(moving, fixedShape) is bool frame)
        {
            (OracleInterval closedO1, OracleInterval openO1) = ExactOracles.AlignedFrameTimes(moving, displacement, fixedShape, frame);
            ExactAssert.SameInterval(closedO1, result.IntersectionOnLine, $"ARRÊT {data} : T_∩ sur ℝ contre O1");
            ExactAssert.SameInterval(openO1, result.OverlapOnLine, $"ARRÊT {data} : T_o sur ℝ contre O1");
        }

        OracleInterval closedUnit = ExactAssert.ClampToUnit(closed);
        OracleInterval openUnit = ExactAssert.ClampToUnit(open);
        ExactAssert.SameInterval(closedUnit, result.Intersection, $"{data} : T_∩ ∩ [0, 1]");
        ExactAssert.SameInterval(openUnit, result.Overlap, $"{data} : T_o ∩ [0, 1]");
        CheckContactTimes(closedUnit, openUnit, result.Contact, data);

        Assert.True(result.Overlaps == !openUnit.IsEmpty, $"{data} : Overlaps.");
        if (openUnit.IsEmpty)
        {
            Assert.True(result.OverlapInfimum is null, $"{data} : τ_o défini sans chevauchement.");
            Assert.False(result.OverlapAtInfimum, $"{data} : OverlapAtInfimum sans chevauchement.");
        }
        else
        {
            Surd expectedInfimum = Surd.Max(Surd.Zero, open.Lower);
            Assert.True(result.OverlapInfimum is Surd, $"{data} : τ_o absent.");
            ExactAssert.Same(expectedInfimum, result.OverlapInfimum!.Value, $"{data} : τ_o = max(0, α)");
            Assert.True(result.OverlapAtInfimum == openUnit.Contains(0), $"{data} : OverlapAtInfimum ⟺ 0 ∈ T_o.");
        }

        CheckForms(result, data);
        if (sampleTimes)
        {
            CheckSamples(moving, displacement, fixedShape, fixedPolygon, result, closed, open, data);
        }

        return result;
    }

    /// <summary>
    /// NV-5 (a) et (b) sur un cas de translation : échange de K et Q avec −v (ensembles identiques) ; départ en
    /// K₀ + v avec −v (T′ = {1 − t}, inclusions des bornes échangées). Chaque variante passe elle-même par les
    /// oracles.
    /// </summary>
    public static void SwapAndReverse(IReadOnlyList<Vec> moving, Vec displacement, IReadOnlyList<Vec> fixedShape, TranslationContact original, string what, bool sampleTimes = true)
    {
        Vec opposite = new Vec(0, 0) - displacement;
        TranslationContact swapped = Translation(fixedShape, opposite, moving, $"{what} (échange de K et Q)", sampleTimes);
        ExactAssert.SameInterval(original.IntersectionOnLine, swapped.IntersectionOnLine, $"{what} : NV-5 (a) T_∩ sur ℝ");
        ExactAssert.SameInterval(original.OverlapOnLine, swapped.OverlapOnLine, $"{what} : NV-5 (a) T_o sur ℝ");
        ExactAssert.SameInterval(original.Intersection, swapped.Intersection, $"{what} : NV-5 (a) T_∩ ∩ [0, 1]");
        ExactAssert.SameInterval(original.Overlap, swapped.Overlap, $"{what} : NV-5 (a) T_o ∩ [0, 1]");
        SameContact(original.Contact, swapped.Contact, false, $"{what} : NV-5 (a) T_c");

        TranslationContact reversed = Translation(ExactOracles.Translate(moving, displacement), opposite, fixedShape, $"{what} (renversement du temps)", sampleTimes);
        Reversed(original.IntersectionOnLine, reversed.IntersectionOnLine, $"{what} : NV-5 (b) T_∩ sur ℝ");
        Reversed(original.OverlapOnLine, reversed.OverlapOnLine, $"{what} : NV-5 (b) T_o sur ℝ");
        Reversed(original.Intersection, reversed.Intersection, $"{what} : NV-5 (b) T_∩ ∩ [0, 1]");
        Reversed(original.Overlap, reversed.Overlap, $"{what} : NV-5 (b) T_o ∩ [0, 1]");
        SameContact(original.Contact, reversed.Contact, true, $"{what} : NV-5 (b) T_c");
    }

    /// <summary>T′ = {1 − t : t ∈ T} : bornes 1 − β et 1 − α, inclusions échangées.</summary>
    public static void Reversed(ExactInterval original, ExactInterval reversed, string what)
    {
        if (original.IsEmpty)
        {
            ExactAssert.Empty(reversed, what);
            return;
        }

        ExactAssert.Interval(reversed, original.UpperIncluded, 1 - original.Upper, 1 - original.Lower, original.LowerIncluded, what);
    }

    /// <summary>Même T_c, éventuellement renversé (t ↦ 1 − t).</summary>
    public static void SameContact(ContactTimes expected, ContactTimes actual, bool reversed, string what)
    {
        if (expected.Shape == ContactTimesShape.Empty)
        {
            ExactAssert.ContactEmpty(actual, what);
            return;
        }

        Surd first = reversed ? 1 - expected.Second : expected.First;
        Surd second = reversed ? 1 - expected.First : expected.Second;
        ExactAssert.ContactIs(actual, expected.Shape, first, second, what);
    }

    /// <summary>T_c ∩ [0, 1] = (T_∩ ∩ [0, 1]) ∖ (T_o ∩ [0, 1]), recalculé depuis O3.</summary>
    private static void CheckContactTimes(OracleInterval closedUnit, OracleInterval openUnit, ContactTimes actual, string data)
    {
        if (closedUnit.IsEmpty)
        {
            ExactAssert.ContactEmpty(actual, $"{data} : T_c");
            return;
        }

        Surd lower = closedUnit.Lower;
        Surd upper = closedUnit.Upper;
        if (openUnit.IsEmpty)
        {
            if (lower.CompareTo(upper) == 0)
            {
                ExactAssert.SinglePoint(actual, lower, $"{data} : T_c");
            }
            else
            {
                ExactAssert.ContactIs(actual, ContactTimesShape.ClosedInterval, lower, upper, $"{data} : T_c");
            }

            return;
        }

        bool lowerContact = !openUnit.Contains(lower);
        bool upperContact = !openUnit.Contains(upper);
        if (lowerContact && upperContact)
        {
            ExactAssert.ContactIs(actual, ContactTimesShape.TwoIsolatedPoints, lower, upper, $"{data} : T_c");
        }
        else if (lowerContact)
        {
            ExactAssert.SinglePoint(actual, lower, $"{data} : T_c");
        }
        else if (upperContact)
        {
            ExactAssert.SinglePoint(actual, upper, $"{data} : T_c");
        }
        else
        {
            ExactAssert.ContactEmpty(actual, $"{data} : T_c");
        }
    }

    /// <summary>Tableau des formes de D-5′ : formes possibles et impossibles.</summary>
    private static void CheckForms(TranslationContact result, string data)
    {
        if (!result.OverlapOnLine.IsEmpty)
        {
            ExactAssert.Closed(result.IntersectionOnLine, result.OverlapOnLine.Lower, result.OverlapOnLine.Upper, $"{data} : T_∩ = adh(T_o)");
        }

        if (!result.Intersection.IsEmpty)
        {
            Assert.True(result.Intersection.LowerIncluded && result.Intersection.UpperIncluded, $"{data} : T_∩ ∩ [0, 1] fermé.");
        }

        if (!result.Overlap.IsEmpty)
        {
            Assert.True(result.Overlap.Lower.CompareTo(result.Overlap.Upper) < 0, $"{data} : T_o n'est jamais un singleton.");
            if (result.Overlap.LowerIncluded)
            {
                Assert.True(result.Overlap.Lower.Sign == 0 && result.OverlapOnLine.Lower.Sign < 0, $"{data} : [0, β[ exige α < 0.");
            }

            if (result.Overlap.UpperIncluded)
            {
                Assert.True(result.Overlap.Upper.CompareTo(1) == 0 && result.OverlapOnLine.Upper.CompareTo(1) > 0, $"{data} : ]α, 1] exige β > 1.");
            }
        }

        switch (result.Contact.Shape)
        {
            case ContactTimesShape.TwoIsolatedPoints:
                Assert.False(result.OverlapOnLine.IsEmpty, $"{data} : deux points isolés exigent T_o ≠ ∅.");
                Assert.True(result.Contact.First.CompareTo(result.Contact.Second) < 0, $"{data} : τ₁ < τ₂.");
                break;
            case ContactTimesShape.ClosedInterval:
                Assert.True(result.OverlapOnLine.IsEmpty, $"{data} : un segment de contact exige T_o = ∅.");
                Assert.True(result.Contact.First.CompareTo(result.Contact.Second) < 0, $"{data} : τ₁ < τ₂.");
                break;
            case ContactTimesShape.SinglePoint:
                ExactAssert.Same(result.Contact.First, result.Contact.Second, $"{data} : singleton");
                break;
        }
    }

    /// <summary>O4 : appartenance exacte aux bornes, aux milieux et hors des intervalles.</summary>
    private static void CheckSamples(
        IReadOnlyList<Vec> moving,
        Vec displacement,
        IReadOnlyList<Vec> fixedShape,
        ConvexPolygon fixedPolygon,
        TranslationContact result,
        OracleInterval closed,
        OracleInterval open,
        string data)
    {
        var notable = new List<Surd>();
        foreach (OracleInterval interval in new[] { closed, open })
        {
            if (!interval.IsEmpty)
            {
                notable.Add(interval.Lower);
                notable.Add(interval.Upper);
            }
        }

        foreach (ExactInterval interval in new[] { result.IntersectionOnLine, result.OverlapOnLine, result.Intersection, result.Overlap })
        {
            if (!interval.IsEmpty)
            {
                notable.Add(interval.Lower);
                notable.Add(interval.Upper);
            }
        }

        foreach (Surd t in ExactOracles.SampleTimes(notable))
        {
            Vec[] moved = ExactOracles.Translate(moving, displacement * t);
            OracleRelation oracle = ExactOracles.ClipRelation(moved, fixedShape);
            StaticRelation kernel = ContactGeometry.Classify(Polygon(moved), fixedPolygon);
            string at = $"ARRÊT {data} : t = {t}";
            Assert.True(kernel == ExactAssert.ToKernel(oracle), $"{at} : Classify {kernel}, O2 {oracle}.");
            bool inUnit = t.Sign >= 0 && t.CompareTo(1) <= 0;
            Assert.True(result.IntersectionOnLine.Contains(t) == (oracle != OracleRelation.Separated), $"{at} : T_∩ sur ℝ.");
            Assert.True(result.OverlapOnLine.Contains(t) == (oracle == OracleRelation.Overlap), $"{at} : T_o sur ℝ.");
            Assert.True(result.Intersection.Contains(t) == (inUnit && oracle != OracleRelation.Separated), $"{at} : T_∩ ∩ [0, 1].");
            Assert.True(result.Overlap.Contains(t) == (inUnit && oracle == OracleRelation.Overlap), $"{at} : T_o ∩ [0, 1].");
            Assert.True(result.Contact.Contains(t) == (inUnit && oracle == OracleRelation.Contact), $"{at} : T_c ∩ [0, 1].");
        }
    }

    /// <summary>
    /// Rotation : <c>RotationOverlaps</c> et <c>RotationContacts</c> confrontés à O5 (échantillons à u rationnel,
    /// contrôle unilatéral, et appartenance des échantillons en contact à la liste), O7 (secteur fermé, NV-4, et
    /// témoin de chevauchement par subdivision) et O6 (certificats et liste exacte attendue).
    /// </summary>
    public static RotationContactResult Rotation(OracleRotation rotation, IReadOnlyList<Vec> fixedShape, string what, int sampleDepth = 3, int witnessDepth = 12)
    {
        Footprint start = Footprint(rotation);
        string data = $"{what} : {rotation}, Q = {Describe(fixedShape)}";
        for (int corner = 0; corner < 4; corner++)
        {
            ExactAssert.Same(rotation.Offsets[corner], start.CornerOffsets[corner], $"{data} : décalage du coin {corner}");
        }

        ConvexPolygon fixedPolygon = Polygon(fixedShape);
        RotationSense sense = Sense(rotation.Sigma);
        bool overlaps = ContactGeometry.RotationOverlaps(start, rotation.EndHeading, sense, fixedPolygon);
        RotationContactResult result = ContactGeometry.RotationContacts(start, rotation.EndHeading, sense, fixedPolygon);
        Assert.True(overlaps == result.Overlaps, $"{data} : RotationOverlaps et RotationContacts divergent.");
        if (result.Overlaps)
        {
            Assert.True(result.Angles.Count == 0, $"{data} : une rotation qui chevauche ne porte aucun angle.");
        }

        // O5 : un échantillon qui chevauche impose « chevauchement » ; sans chevauchement, un échantillon en
        // contact doit figurer dans la liste.
        foreach ((Surd cos, Surd sin) in ExactOracles.RotationSamples(rotation, sampleDepth))
        {
            OracleRelation sample = ExactOracles.ClipRelation(rotation.Pose(cos, sin), fixedShape);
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

        // O7 : T_∩(I) ≠ ∅ ⟺ chevauchement ou liste non vide (NV-4).
        bool meets = ExactOracles.SweepMeetsClosed(rotation, fixedShape);
        Assert.True(meets == (overlaps || result.Angles.Count > 0), $"ARRÊT {data} : O7 T_∩(I) ≠ ∅ = {meets}, noyau Overlaps = {overlaps}, {result.Angles.Count} angle(s).");
        if (overlaps)
        {
            (Surd Cos, Surd Sin)? witness = ExactOracles.FindOverlapWitness(rotation, fixedShape, witnessDepth);
            Assert.True(witness is not null, $"ARRÊT {data} : aucun témoin de chevauchement à u rationnel jusqu'au niveau {witnessDepth}.");
            return result;
        }

        Certify(rotation, fixedShape, fixedPolygon, result, data);
        ExactAssert.SameAngles(ExactOracles.ExpectedContacts(rotation, fixedShape), result.Angles, $"ARRÊT {data} : liste O6");
        return result;
    }

    /// <summary>O6 : certificats de chaque angle rendu (§6 du mandat).</summary>
    private static void Certify(OracleRotation rotation, IReadOnlyList<Vec> fixedShape, ConvexPolygon fixedPolygon, RotationContactResult result, string data)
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
            Assert.True(ExactOracles.ClipRelation(pose, fixedShape) == OracleRelation.Contact, $"ARRÊT {at} : O2 ne voit pas de contact.");
            Assert.True(ContactGeometry.Classify(Polygon(pose), fixedPolygon) == StaticRelation.Contact, $"{at} : Classify aux normales tournées.");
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

    private static void CertifyInterior(OracleRotation rotation, IReadOnlyList<Vec> fixedShape, RotationContactAngle angle, string at)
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
        ExactAssert.Same(point, rotation.Center + ExactOracles.Rotate(rotation.Offsets[j], angle.Cos, angle.Sin), $"{at} : c + R_θ o_j = w");
        Assert.True(ExactOracles.PointInConvex(point, fixedShape), $"{at} : w ∈ Q.");
        Vec relative = point - rotation.Center;
        ExactAssert.Same(rotation.RadiusSquared, relative.Dot(relative), $"{at} : |w − c|² = R²");

        // P-CE1 (a) : K(θ*) ∩ Q = {w} exactement, par le découpage exact O2 (dans les deux ordres).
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

        Assert.True(onPerpendicularEdge, $"{at} : type (ii) exige w pied de la perpendiculaire, dans une arête de Q.");
    }
}

/// <summary>Constructeurs de formes des tests (sommets calculés par les oracles, jamais par le noyau).</summary>
internal static class Shapes
{
    /// <summary>Emprise « largeur × profondeur » (A8) de centre (cx, cy) et de cap donné.</summary>
    public static Vec[] Footprint(Surd cx, Surd cy, long width, long depth, Direction heading) =>
        ExactOracles.FootprintVertices(new Vec(cx, cy), Rational.Of(width, 2), Rational.Of(depth, 2), heading);

    /// <summary>Pavé aligné [x0, x1] × [y0, y1].</summary>
    public static Vec[] Box(Rational x0, Rational y0, Rational x1, Rational y1) => ExactOracles.BoxVertices(x0, y0, x1, y1);

    /// <summary>Rotation de l'emprise « largeur × profondeur » de <paramref name="heading"/> vers <paramref name="end"/>.</summary>
    public static OracleRotation Rotation(Surd cx, Surd cy, long width, long depth, Direction heading, Direction end, RotationSense sense)
    {
        int clockwise = ((int)end - (int)heading + 8) % 8;
        int sigma = sense == RotationSense.Clockwise ? 1 : -1;
        int eighths = sigma > 0 ? clockwise : (8 - clockwise) % 8;
        return new OracleRotation(new Vec(cx, cy), Rational.Of(width, 2), Rational.Of(depth, 2), heading, sigma, eighths);
    }

    /// <summary>
    /// Triangle extérieur tangent au disque de centre c et de rayon |w| en c + w : sommets c + w, c + 2w + w⊥ et
    /// c + 2w − w⊥. Il est contenu dans le demi-plan p·w ≥ |w|² et ne rencontre le disque fermé qu'en c + w.
    /// </summary>
    public static Vec[] TangentTriangle(Vec center, Vec w)
    {
        Vec perpendicular = new(-w.Y, w.X);
        return [center + w, center + w + w + perpendicular, center + w + w - perpendicular];
    }

    /// <summary>Projection [min, max] sur un axe, calculée dans les tests (démonstrations d'axes manquants).</summary>
    public static (Surd Min, Surd Max) Project(IReadOnlyList<Vec> polygon, Vec axis)
    {
        Surd min = polygon[0].Dot(axis);
        Surd max = min;
        foreach (Vec p in polygon)
        {
            min = Surd.Min(min, p.Dot(axis));
            max = Surd.Max(max, p.Dot(axis));
        }

        return (min, max);
    }

    /// <summary>
    /// Polygones convexes NON centralement symétriques (MI-1) : deux triangles et deux pentagones, dont un à
    /// sommets à partie en √2 non nulle et un obtenu par rotation de 45°. Chaque base est déclinée dans les deux
    /// sens de parcours et pour toutes ses permutations circulaires, si bien que chaque arête est la première
    /// (et porte la première normale) dans au moins une variante. Déterministe ; 32 variantes.
    /// </summary>
    public static List<(Vec[] Vertices, string Label)> NonSymmetricVariants()
    {
        (Surd c45, Surd s45) = ExactOracles.EighthTurns(1);
        Vec[] pentagon = [new(0, 0), new(500, 0), new(650, 300), new(250, 550), new(-100, 250)];
        (Vec[] Vertices, string Name)[] bases =
        [
            ([new(0, 0), new(600, 0), new(100, 450)], "T1"),
            ([new(0, 0), new(new Surd(300, 100), 0), new(50, new Surd(0, 200))], "T3 (√2)"),
            (pentagon, "P1"),
            (pentagon.Select(p => ExactOracles.Rotate(p, c45, s45)).ToArray(), "P2 = R45·P1"),
        ];
        var variants = new List<(Vec[], string)>();
        foreach ((Vec[] vertices, string name) in bases)
        {
            foreach (bool reversed in new[] { false, true })
            {
                Vec[] ordered = reversed ? vertices.Reverse().ToArray() : vertices;
                for (int shift = 0; shift < ordered.Length; shift++)
                {
                    Vec[] rotated = ordered.Skip(shift).Concat(ordered.Take(shift)).ToArray();
                    variants.Add((rotated, $"{name}{(reversed ? " inversé" : "")} décalé de {shift}"));
                }
            }
        }

        return variants;
    }

    /// <summary>Vrai si les projections se recouvrent strictement sur chacun des axes donnés.</summary>
    public static bool StrictlyOverlapOnAll(IReadOnlyList<Vec> first, IReadOnlyList<Vec> second, IEnumerable<Vec> axes) =>
        axes.All(axis =>
        {
            (Surd minA, Surd maxA) = Project(first, axis);
            (Surd minB, Surd maxB) = Project(second, axis);
            return maxA.CompareTo(minB) > 0 && maxB.CompareTo(minA) > 0;
        });
}
