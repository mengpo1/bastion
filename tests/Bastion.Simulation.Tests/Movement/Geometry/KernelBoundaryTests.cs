using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Frontières du noyau : préconditions et exceptions (C8, §6), absence de toute réponse « non décidé » (C8),
/// visibilité interne des types ajoutés (C3, option A), pureté et immuabilité, gardes internes accessibles, et
/// contrôle du mode commun des oracles (Surd.Sign et CompareTo confrontés à un calcul direct en BigInteger).
/// </summary>
public class KernelBoundaryTests
{
    private static readonly Footprint North600x800 = new(V(0, 0), 300, 400, Direction.N);
    private static readonly ConvexPolygon D8aBox = ConvexPolygon.FromBox(new Box(500, -300, 2500, 300));

    [Fact]
    public void C8_E19_OverlapTrueAndNoAngle()
    {
        RotationContactResult result = ContactGeometry.RotationContacts(North600x800, Direction.E, RotationSense.Clockwise, ConvexPolygon.FromBox(new Box(450, -300, 2550, 300)));
        Assert.True(result.Overlaps);
        Assert.Empty(result.Angles);
    }

    [Fact]
    public void C8_QSegment_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(500, -300), V(500, 300)]));
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(500, -300), V(500, 0), V(500, 300)]));
    }

    [Fact]
    public void C8_RotationOf225Degrees_Throws()
    {
        // N → SW horaire : 5 huitièmes ; N → NE antihoraire : 7 huitièmes.
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationOverlaps(North600x800, Direction.SW, RotationSense.Clockwise, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationContacts(North600x800, Direction.SW, RotationSense.Clockwise, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationOverlaps(North600x800, Direction.SE, RotationSense.CounterClockwise, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationContacts(North600x800, Direction.NE, RotationSense.CounterClockwise, D8aBox));
    }

    [Fact]
    public void C8_ZeroDisplacement_Throws()
    {
        Assert.Throws<ArgumentException>(() => ContactGeometry.Translate(North600x800.ToPolygon(), V(0, 0), D8aBox));
        Assert.Throws<ArgumentException>(() => ContactGeometry.Translate(North600x800.ToPolygon(), V(S(1, 1, -1, 1) - S(1, 1, -1, 1), 0), D8aBox));
    }

    [Fact]
    public void C8_RotationSenseNone_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationOverlaps(North600x800, Direction.E, RotationSense.None, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationContacts(North600x800, Direction.E, RotationSense.None, D8aBox));
    }

    [Fact]
    public void OtherPreconditions_Throw()
    {
        Assert.Throws<ArgumentException>(() => ContactGeometry.RotationOverlaps(North600x800, Direction.N, RotationSense.Clockwise, D8aBox));
        Assert.Throws<ArgumentException>(() => ContactGeometry.RotationContacts(North600x800, Direction.N, RotationSense.CounterClockwise, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => ContactGeometry.RotationOverlaps(North600x800, (Direction)8, RotationSense.Clockwise, D8aBox));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(V(0, 0), 0, 400, Direction.N));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(V(0, 0), 300, -1, Direction.N));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(V(0, 0), 300, 400, (Direction)9));
        Assert.Throws<ArgumentException>(() => ConvexPolygon.FromBox(new Box(0, 0, 0, 10)));
        Assert.Throws<ArgumentException>(() => ConvexPolygon.FromBox(new Box(0, 10, 10, 10)));

        // Non convexe, croisé, sommet répété.
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(0, 0), V(10, 0), V(2, 2), V(0, 10)]));
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(0, 0), V(10, 10), V(10, 0), V(0, 10)]));
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(0, 0), V(10, 0), V(10, 0), V(0, 10)]));
        Assert.Throws<ArgumentNullException>(() => ContactGeometry.Classify(null!, D8aBox));
        Assert.Throws<ArgumentException>(() => ExactInterval.Closed(2, 1));
        Assert.Throws<ArgumentException>(() => ExactInterval.Open(1, 1));
    }

    [Fact]
    public void InternalCoherenceGuards_ThatAreReachableFromTheTests()
    {
        // ContactTimes.Difference : T_∩ non fermé, T_o hors de T_∩, bornes incompatibles avec D-5′.
        Assert.Throws<ArgumentException>(() => ContactTimes.Difference(ExactInterval.Open(0, 1), ExactInterval.Empty));
        Assert.Throws<ArgumentException>(() => ContactTimes.Difference(ExactInterval.Empty, ExactInterval.Open(0, 1)));
        Assert.Throws<ArgumentException>(() => ContactTimes.Difference(ExactInterval.Closed(0, 1), ExactInterval.Open(F(1, 2), 1)));
        Assert.Throws<ArgumentException>(() => new RotationContactResult(true, [new RotationContactAngle(1, 0, RotationContactKind.StartPose, null, null)]));
        Assert.Throws<InvalidOperationException>(() => ExactInterval.Empty.Lower);
        Assert.Throws<InvalidOperationException>(() => default(ContactTimes).First);
    }

    [Fact]
    public void C8_NoUndecidedAnswer_ClosedSetsOfOutcomes()
    {
        Assert.Equal(["Separated", "Contact", "Overlap"], Enum.GetNames<StaticRelation>());
        Assert.Equal(["Empty", "SinglePoint", "TwoIsolatedPoints", "ClosedInterval"], Enum.GetNames<ContactTimesShape>());
        Assert.Equal(["StartPose", "EndPose", "CornerOnVertex", "CornerOnEdge"], Enum.GetNames<RotationContactKind>());
        string[] resultMembers = typeof(RotationContactResult)
            .GetProperties(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .Select(p => p.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(["Angles", "Overlaps"], resultMembers);
    }

    [Fact]
    public void C3_AddedTypesAreInternal_AndTheOnlyFriendIsTheTestAssembly()
    {
        Type[] added =
        [
            typeof(ConvexPolygon), typeof(Footprint), typeof(ExactInterval), typeof(ContactTimesShape), typeof(ContactTimes),
            typeof(StaticRelation), typeof(TranslationContact), typeof(RotationContactKind), typeof(RotationContactAngle),
            typeof(RotationContactResult), typeof(ContactGeometry),
        ];
        Assert.All(added, type => Assert.False(type.IsVisible, $"{type.Name} est visible hors de l'assembly."));
        string[] friends = typeof(ContactGeometry).Assembly
            .GetCustomAttributes<InternalsVisibleToAttribute>()
            .Select(a => a.AssemblyName)
            .ToArray();
        Assert.Equal(["Bastion.Simulation.Tests"], friends);
    }

    [Fact]
    public void Purity_ConvexPolygonCopiesItsVertices_AndResultsAreDeterministic()
    {
        Vec[] vertices = [V(500, -300), V(2500, -300), V(2500, 300), V(500, 300)];
        var polygon = new ConvexPolygon(vertices);
        vertices[0] = V(-100000, -100000);
        Same(V(500, -300), polygon.Vertices[0], "sommet copié");

        ConvexPolygon k = North600x800.ToPolygon();
        TranslationContact first = ContactGeometry.Translate(k, V(1500, 0), polygon);
        TranslationContact second = ContactGeometry.Translate(k, V(1500, 0), polygon);
        SameInterval(first.IntersectionOnLine, second.IntersectionOnLine, "déterminisme T_∩");
        SameInterval(first.OverlapOnLine, second.OverlapOnLine, "déterminisme T_o");
        RotationContactResult a = ContactGeometry.RotationContacts(North600x800, Direction.S, RotationSense.Clockwise, polygon);
        RotationContactResult b = ContactGeometry.RotationContacts(North600x800, Direction.S, RotationSense.Clockwise, polygon);
        Assert.Equal(a.Angles.Count, b.Angles.Count);
        for (int index = 0; index < a.Angles.Count; index++)
        {
            Same(a.Angles[index].Cos, b.Angles[index].Cos, "déterminisme cos");
            Same(a.Angles[index].Sin, b.Angles[index].Sin, "déterminisme sin");
        }
    }

    [Fact]
    public void EdgeNormalsAreOutward_ForBothVertexOrders()
    {
        Vec[] clockwise = [V(0, 0), V(10, 0), V(S(5, 1, 1, 1), 7)];
        Vec[] counterClockwise = clockwise.Reverse().ToArray();
        foreach (Vec[] vertices in new[] { clockwise, counterClockwise })
        {
            var polygon = new ConvexPolygon(vertices);
            for (int edge = 0; edge < vertices.Length; edge++)
            {
                Vec normal = polygon.EdgeNormals[edge];
                Same(0, normal.Dot(vertices[(edge + 1) % vertices.Length] - vertices[edge]), $"normale {edge} orthogonale");
                for (int other = 0; other < vertices.Length; other++)
                {
                    Assert.True((vertices[other] - vertices[edge]).Dot(normal).Sign <= 0, $"normale {edge} extérieure");
                }
            }

            Vec shift = V(S(1, 2, 3, 1), -7);
            ConvexPolygon moved = polygon.Translated(shift);
            for (int index = 0; index < vertices.Length; index++)
            {
                Same(vertices[index] + shift, moved.Vertices[index], "translation des sommets");
            }
        }
    }

    [Fact]
    public void CommonMode_SurdSignAndCompareTo_MatchDirectBigIntegerEvaluation()
    {
        // Grille énumérée : a, b ∈ {p/q : −7 ≤ p ≤ 7, q ∈ {1, 2, 3, 5}}, plus des quasi-zéros de Pell (p ± q√2 proches de 0).
        var grid = new List<(BigInteger Num, BigInteger Den)>();
        foreach (int q in new[] { 1, 2, 3, 5 })
        {
            for (int p = -7; p <= 7; p++)
            {
                grid.Add((p, q));
            }
        }

        int signChecks = 0;
        foreach ((BigInteger aNum, BigInteger aDen) in grid)
        {
            foreach ((BigInteger bNum, BigInteger bDen) in grid)
            {
                var value = new Surd(Rational.Of(aNum, aDen), Rational.Of(bNum, bDen));
                Assert.Equal(ExactOracles.DirectSign(aNum, aDen, bNum, bDen), value.Sign);
                signChecks++;
            }
        }

        for (int rank = 1; rank <= 25; rank++)
        {
            (BigInteger p, BigInteger q) = Pell(rank);
            foreach ((BigInteger x, BigInteger y) in new[] { (p, -q), (-p, q), (p, q), (2 * q, -p), (-2 * q, p) })
            {
                foreach (BigInteger den in new BigInteger[] { 1, 7 })
                {
                    var value = new Surd(Rational.Of(x, den), Rational.Of(y, den));
                    Assert.Equal(ExactOracles.DirectSign(x, den, y, den), value.Sign);
                    signChecks++;
                }
            }
        }

        // CompareTo : sign(u − v) calculé sans Surd ni Rational (différences de fractions en BigInteger).
        var sample = grid.Where((_, index) => index % 7 == 0).ToList();
        int compareChecks = 0;
        foreach ((BigInteger aNum, BigInteger aDen) in sample)
        {
            foreach ((BigInteger bNum, BigInteger bDen) in sample)
            {
                foreach ((BigInteger cNum, BigInteger cDen) in sample)
                {
                    foreach ((BigInteger dNum, BigInteger dDen) in sample)
                    {
                        var left = new Surd(Rational.Of(aNum, aDen), Rational.Of(bNum, bDen));
                        var right = new Surd(Rational.Of(cNum, cDen), Rational.Of(dNum, dDen));
                        int direct = ExactOracles.DirectSign(aNum * cDen - cNum * aDen, aDen * cDen, bNum * dDen - dNum * bDen, bDen * dDen);
                        Assert.Equal(direct, left.CompareTo(right));
                        compareChecks++;
                    }
                }
            }
        }

        Assert.True(signChecks > 3000 && compareChecks > 500, $"{signChecks} signes, {compareChecks} comparaisons");
    }

    private static (BigInteger P, BigInteger Q) Pell(int rank)
    {
        BigInteger p = 1;
        BigInteger q = 1;
        for (int index = 1; index < rank; index++)
        {
            (p, q) = (p + 2 * q, p + q);
        }

        return (p, q);
    }
}
