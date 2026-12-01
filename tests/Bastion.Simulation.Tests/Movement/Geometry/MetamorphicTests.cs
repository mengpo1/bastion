using System.Diagnostics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Critère C10 : relations métamorphiques NV-5 (a) à (e), dans leurs énoncés corrigés du §1.18 de la
/// consolidation v2, et identité de D-3, vérifiées sur des énumérations. Chaque cas d'origine passe d'abord
/// par les oracles (O3 en translation ; O5, O6, O7 en rotation).
/// </summary>
/// <remarks>
/// Énumérations : translation, 3 gabarits × 8 caps × 3 vecteurs × 6 formes Q = 432 cas ; rotation,
/// 2 gabarits × 8 caps × 2 sens × 4 amplitudes × 6 formes Q = 768 cas. Isométries : rotations de 45° et 90°,
/// translation de (7√2, −3), leur composée, et les quatre symétries d'axe x = 0, y = 0, y = x, y = −x.
/// Homothéties : λ = 3/7 et λ = 2.
/// </remarks>
public class MetamorphicTests(ITestOutputHelper output)
{
    private sealed class Isometry(string name, Func<Vec, Vec> linear, Vec shift, Func<Direction, Direction> heading, bool direct)
    {
        public string Name { get; } = name;

        public bool Direct { get; } = direct;

        public Vec Point(Vec p) => linear(p) + shift;

        public Vec Vector(Vec v) => linear(v);

        public Direction Heading(Direction h) => heading(h);

        public Vec[] Shape(IReadOnlyList<Vec> polygon) => polygon.Select(Point).ToArray();
    }

    private static readonly Vec Shift = V(S(0, 1, 7, 1), -3);

    private static Direction Rank(int rank) => (Direction)(((rank % 8) + 8) % 8);

    private static readonly Isometry[] Isometries = BuildIsometries();

    private static Isometry[] BuildIsometries()
    {
        (Surd c45, Surd s45) = ExactOracles.EighthTurns(1);
        (Surd c90, Surd s90) = ExactOracles.EighthTurns(2);
        Vec zero = V(0, 0);
        return
        [
            new("rotation de 45°", p => ExactOracles.Rotate(p, c45, s45), zero, h => Rank((int)h + 1), true),
            new("rotation de 90°", p => ExactOracles.Rotate(p, c90, s90), zero, h => Rank((int)h + 2), true),
            new("translation (7√2, −3)", p => p, Shift, h => h, true),
            new("rotation de 45° puis translation", p => ExactOracles.Rotate(p, c45, s45), Shift, h => Rank((int)h + 1), true),
            new("symétrie x ↦ −x", p => V(-p.X, p.Y), zero, h => Rank(8 - (int)h), false),
            new("symétrie y ↦ −y", p => V(p.X, -p.Y), zero, h => Rank(4 - (int)h), false),
            new("symétrie y = x", p => V(p.Y, p.X), zero, h => Rank(6 - (int)h), false),
            new("symétrie y = −x", p => V(-p.Y, -p.X), zero, h => Rank(2 - (int)h), false),
        ];
    }

    private static readonly Rational[] Ratios = [Rational.Of(3, 7), 2];

    private static readonly (long Width, long Depth)[] TranslationTemplates = [(600, 800), (601, 801), (1100, 1000)];

    private static readonly Vec[] Displacements = [V(1500, 0), V(0, -1500), V(750, 750)];

    private static readonly Vec[][] TranslationTargets =
    [
        Shapes.Box(500, -300, 2500, 300),
        Shapes.Box(700, -750, 800, 750),
        Shapes.Footprint(1500, 0, 600, 600, Direction.N),
        Shapes.Footprint(0, 1500, 100, 3000, Direction.NE),
        Shapes.Footprint(700, 700, 600, 600, Direction.NE),
        Shapes.Box(300, 300, 2700, 2700),
    ];

    private static readonly Vec[][] RotationTargets =
    [
        Shapes.Box(500, -300, 2500, 300),
        Shapes.Box(300, -2000, 2000, -400),
        Shapes.Box(450, -300, 2550, 300),
        Shapes.TangentTriangle(V(0, 0), V(S(0, 1, 350, 1), S(0, 1, -50, 1))),
        Shapes.Footprint(1500, 0, 600, 600, Direction.N),
        Shapes.Footprint(S(0, 1, 500, 1), S(0, 1, 500, 1), 600, 800, Direction.SE),
    ];

    private static void SameTimes(TranslationContact expected, TranslationContact actual, string what)
    {
        SameInterval(expected.IntersectionOnLine, actual.IntersectionOnLine, $"{what} T_∩ sur ℝ");
        SameInterval(expected.OverlapOnLine, actual.OverlapOnLine, $"{what} T_o sur ℝ");
        SameInterval(expected.Intersection, actual.Intersection, $"{what} T_∩");
        SameInterval(expected.Overlap, actual.Overlap, $"{what} T_o");
        KernelCheck.SameContact(expected.Contact, actual.Contact, false, $"{what} T_c");
        Assert.True(expected.Overlaps == actual.Overlaps && expected.OverlapAtInfimum == actual.OverlapAtInfimum, $"{what} : Overlaps / OverlapAtInfimum.");
        if (expected.OverlapInfimum is Surd tau)
        {
            Same(tau, actual.OverlapInfimum!.Value, $"{what} τ_o");
        }
    }

    [Fact]
    public void NV5_Translations_SwapReverseIsometriesAndHomotheties()
    {
        var clock = Stopwatch.StartNew();
        int cases = 0;
        foreach ((long width, long depth) in TranslationTemplates)
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                Vec[] k = Shapes.Footprint(0, 0, width, depth, heading);
                foreach (Vec v in Displacements)
                {
                    for (int index = 0; index < TranslationTargets.Length; index++)
                    {
                        Vec[] q = TranslationTargets[index];
                        string what = $"{width}×{depth} {heading}, v = ({v.X}, {v.Y}), Q{index}";
                        TranslationContact original = KernelCheck.Translation(k, v, q, what, sampleTimes: false);
                        StaticRelation atRest = ContactGeometry.Classify(KernelCheck.Polygon(k), KernelCheck.Polygon(q));

                        // (a) et (b).
                        KernelCheck.SwapAndReverse(k, v, q, original, what, sampleTimes: false);

                        // (c) isométries : ensembles temporels et relation statique inchangés.
                        foreach (Isometry g in Isometries)
                        {
                            Vec[] gk = g.Shape(k);
                            Vec[] gq = g.Shape(q);
                            TranslationContact image = KernelCheck.Translation(gk, g.Vector(v), gq, $"{what} [{g.Name}]", sampleTimes: false);
                            SameTimes(original, image, $"{what} : NV-5 (c) {g.Name}");
                            Assert.Equal(atRest, ContactGeometry.Classify(KernelCheck.Polygon(gk), KernelCheck.Polygon(gq)));
                        }

                        // (d) homothéties de rapport rationnel positif.
                        foreach (Rational ratio in Ratios)
                        {
                            Vec[] sk = k.Select(p => p * ratio).ToArray();
                            Vec[] sq = q.Select(p => p * ratio).ToArray();
                            TranslationContact image = KernelCheck.Translation(sk, v * ratio, sq, $"{what} [λ = {ratio}]", sampleTimes: false);
                            SameTimes(original, image, $"{what} : NV-5 (d) λ = {ratio}");
                        }

                        cases++;
                    }
                }
            }
        }

        output.WriteLine($"NV-5 translations : {cases} cas d'origine, {clock.Elapsed.TotalSeconds:F1} s.");
        Assert.Equal(432, cases);
    }

    private static RotationContactResult Kernel(OracleRotation rotation, IReadOnlyList<Vec> q) =>
        ContactGeometry.RotationContacts(KernelCheck.Footprint(rotation), rotation.EndHeading, KernelCheck.Sense(rotation.Sigma), KernelCheck.Polygon(q));

    private static void SameMapped(
        RotationContactResult expected,
        RotationContactResult actual,
        Func<RotationContactAngle, (Surd Cos, Surd Sin, RotationContactKind Kind, int? Corner, Vec? Point)> map,
        bool reverse,
        string what)
    {
        Assert.True(expected.Overlaps == actual.Overlaps, $"{what} : Overlaps {expected.Overlaps} / {actual.Overlaps}.");
        Assert.True(expected.Angles.Count == actual.Angles.Count, $"{what} : [{string.Join("; ", expected.Angles)}] / [{string.Join("; ", actual.Angles)}].");
        int count = expected.Angles.Count;
        for (int index = 0; index < count; index++)
        {
            (Surd cos, Surd sin, RotationContactKind kind, int? corner, Vec? point) = map(expected.Angles[index]);
            RotationContactAngle a = actual.Angles[reverse ? count - 1 - index : index];
            bool samePoint = (point, a.Point) switch
            {
                (null, null) => true,
                (Vec p, Vec q) => ExactOracles.SamePoint(p, q),
                _ => false,
            };
            bool same = cos.CompareTo(a.Cos) == 0 && sin.CompareTo(a.Sin) == 0 && kind == a.Kind && corner == a.Corner && samePoint;
            Assert.True(same, $"{what} : attendu ({cos}, {sin}, {kind}, {corner}), obtenu {a}.");
        }
    }

    [Fact]
    public void NV5_Rotations_IsometriesHomothetiesAndHalfTurn_AndD3Identity()
    {
        var clock = Stopwatch.StartNew();
        int cases = 0;
        int withAngles = 0;
        foreach ((long width, long depth) in new (long, long)[] { (600, 800), (601, 801) })
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                foreach (int sigma in new[] { 1, -1 })
                {
                    for (int eighths = 1; eighths <= 4; eighths++)
                    {
                        var rotation = new OracleRotation(V(0, 0), Rational.Of(width, 2), Rational.Of(depth, 2), heading, sigma, eighths);
                        for (int index = 0; index < RotationTargets.Length; index++)
                        {
                            Vec[] q = RotationTargets[index];
                            string what = $"{rotation}, Q{index}";
                            RotationContactResult original = KernelCheck.Rotation(rotation, q, what, sampleDepth: 1);
                            withAngles += original.Angles.Count > 0 ? 1 : 0;

                            // (c) isométries directes : contacts inchangés (w transporté) ; indirectes : sens inversé,
                            // (cos, sin) ↦ (cos, −sin), j ↦ 3 − j, ordre conservé.
                            foreach (Isometry g in Isometries)
                            {
                                var image = new OracleRotation(g.Point(rotation.Center), rotation.HalfWidth, rotation.HalfDepth, g.Heading(heading), g.Direct ? sigma : -sigma, eighths);
                                Assert.Equal(g.Heading(rotation.EndHeading), image.EndHeading);
                                RotationContactResult mapped = Kernel(image, g.Shape(q));
                                SameMapped(
                                    original,
                                    mapped,
                                    a => g.Direct
                                        ? (a.Cos, a.Sin, a.Kind, a.Corner, a.Point is Vec w ? g.Point(w) : null)
                                        : (a.Cos, -a.Sin, a.Kind, a.Corner is int j ? 3 - j : null, a.Point is Vec w2 ? g.Point(w2) : null),
                                    false,
                                    $"{what} : NV-5 (c) {g.Name}");
                            }

                            // (d) homothéties : angles et coins inchangés, points multipliés par λ.
                            foreach (Rational ratio in Ratios)
                            {
                                var image = new OracleRotation(rotation.Center * ratio, rotation.HalfWidth * ratio, rotation.HalfDepth * ratio, heading, sigma, eighths);
                                RotationContactResult scaled = Kernel(image, q.Select(p => p * ratio).ToArray());
                                SameMapped(original, scaled, a => (a.Cos, a.Sin, a.Kind, a.Corner, a.Point is Vec w ? w * ratio : null), false, $"{what} : NV-5 (d) λ = {ratio}");
                            }

                            // (e) et D-3 : demi-tour dans l'autre sens.
                            if (eighths == 4)
                            {
                                var opposite = new OracleRotation(rotation.Center, rotation.HalfWidth, rotation.HalfDepth, heading, -sigma, 4);
                                Assert.True(
                                    ContactGeometry.RotationOverlaps(KernelCheck.Footprint(rotation), rotation.EndHeading, KernelCheck.Sense(sigma), KernelCheck.Polygon(q))
                                    == ContactGeometry.RotationOverlaps(KernelCheck.Footprint(opposite), opposite.EndHeading, KernelCheck.Sense(-sigma), KernelCheck.Polygon(q)),
                                    $"{what} : D-3, balayages horaire et antihoraire identiques.");
                                SameMapped(
                                    original,
                                    Kernel(opposite, q),
                                    a => (-a.Cos, -a.Sin, a.Kind switch
                                    {
                                        RotationContactKind.StartPose => RotationContactKind.EndPose,
                                        RotationContactKind.EndPose => RotationContactKind.StartPose,
                                        _ => a.Kind,
                                    }, a.Corner is int j ? (j + 2) % 4 : null, a.Point),
                                    true,
                                    $"{what} : NV-5 (e)");
                            }

                            cases++;
                        }
                    }
                }
            }
        }

        output.WriteLine($"NV-5 rotations : {cases} cas d'origine, {withAngles} avec contacts, {clock.Elapsed.TotalSeconds:F1} s.");
        Assert.Equal(768, cases);
        Assert.True(withAngles > 0);
    }

    [Fact]
    public void D3_FootprintAndHalfTurnedFootprint_AreTheSamePolygon_ForTranslationsToo()
    {
        Vec[] q = Shapes.Footprint(0, 1500, 100, 3000, Direction.NE);
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            var footprint = new Footprint(V(0, 0), 300, 400, heading);
            var turned = new Footprint(V(0, 0), 300, 400, ExactOracles.Turn(heading, 4));
            for (int corner = 0; corner < 4; corner++)
            {
                Same(footprint.CornerOffsets[corner], turned.CornerOffsets[(corner + 2) % 4], $"D-3 {heading} coin {corner}");
            }

            TranslationContact a = ContactGeometry.Translate(footprint.ToPolygon(), V(1500, 0), KernelCheck.Polygon(q));
            TranslationContact b = ContactGeometry.Translate(turned.ToPolygon(), V(1500, 0), KernelCheck.Polygon(q));
            SameTimes(a, b, $"D-3 {heading}");
        }
    }
}
