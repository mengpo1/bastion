using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Rotations (classes 3 et 4 de D-1′ ; D-2, P-CE1, NV-3, NV-4) : cas exacts du critère C6, chacun confronté
/// au noyau, à la liste exacte attendue (valeurs de la consolidation), et aux oracles O5, O6 et O7.
/// Convention : angle signé compté depuis le cap initial, θ > 0 horaire ; coordonnées relatives au centre de K.
/// </summary>
public class RotationContactTests(ITestOutputHelper output)
{
    private static readonly Vec[] D8aBox = Shapes.Box(500, -300, 2500, 300);

    private static OracleContact Edge(Surd cos, Surd sin, int corner, Vec point) =>
        new(cos, sin, OracleContactKind.CornerOnEdge, corner, point);

    private static OracleContact Vertex(Surd cos, Surd sin, int corner, Vec point) =>
        new(cos, sin, OracleContactKind.CornerOnVertex, corner, point);

    private static OracleContact Start() => new(1, 0, OracleContactKind.StartPose, null, null);

    private static OracleContact End(Surd cos, Surd sin) => new(cos, sin, OracleContactKind.EndPose, null, null);

    private static RotationContactResult Case(OracleRotation rotation, Vec[] q, string what, params OracleContact[] expected)
    {
        RotationContactResult result = KernelCheck.Rotation(rotation, q, what);
        Assert.False(result.Overlaps, $"{what} : chevauchement inattendu.");
        SameAngles(expected, result.Angles, what);
        return result;
    }

    [Fact]
    public void D8a_ClockwiseHalfTurn_TwoInteriorContactsAtFivehundredZero()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        Case(rotation, D8aBox, "D-8 a horaire",
            Edge(F(3, 5), F(4, 5), 0, V(500, 0)),
            Edge(F(-3, 5), F(4, 5), 3, V(500, 0)));
    }

    [Fact]
    public void D8a_CounterClockwiseHalfTurn_CornersShiftedByTwoAndOrderReversed()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.CounterClockwise);
        Case(rotation, D8aBox, "D-8 a antihoraire",
            Edge(F(3, 5), F(-4, 5), 1, V(500, 0)),
            Edge(F(-3, 5), F(-4, 5), 2, V(500, 0)));
    }

    [Fact]
    public void D8d_SingleContactAtTheFinalPoseOnly()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.E, Direction.S, RotationSense.Clockwise);
        Vec[] q = Shapes.Footprint(1500, -1500, 2400, 2200, Direction.N);
        Case(rotation, q, "D-8 d", End(0, 1));

        // Le coin (−400, −300) atteint le sommet (300, −400) de Q à θ_f seulement.
        Same(V(-400, -300), rotation.Offsets[2], "D-8 d coin 2");
        Same(V(300, -400), ExactOracles.Rotate(rotation.Offsets[2], 0, 1), "D-8 d coin 2 à θ_f");
    }

    [Fact]
    public void ConstructionA_CounterClockwiseEighth_NoInteriorContact_EdgeContactAtTheEnd()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.NE, Direction.N, RotationSense.CounterClockwise);
        Vec[] q = Shapes.Box(300, 300, 2700, 2700);
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(rotation.Pose(1, 0), q, "A départ"));
        Case(rotation, q, "construction A", End(S(0, 1, 1, 2), S(0, 1, -1, 2)));

        // Coin exact au départ (écart E-a de la consolidation) : (−50√2, 350√2), qui arrive en (300, 400).
        Same(V(S(0, 1, -50, 1), S(0, 1, 350, 1)), KernelCheck.Footprint(rotation).CornerOffsets[1], "A coin 1 au cap NE");
        Same(V(300, 400), ExactOracles.Rotate(rotation.Offsets[1], rotation.EndCos, rotation.EndSin), "A coin 1 à θ_f");
    }

    [Fact]
    public void E19_OverlapIsReportedWithoutAnyAngle()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec[] q = Shapes.Box(450, -300, 2550, 300);
        RotationContactResult result = KernelCheck.Rotation(rotation, q, "E-19");
        Assert.True(result.Overlaps);
        Assert.Empty(result.Angles);
        Assert.True(ContactGeometry.RotationOverlaps(KernelCheck.Footprint(rotation), Direction.E, RotationSense.Clockwise, KernelCheck.Polygon(q)));

        // L'échantillon u = tan(θ/2) = 4/11, soit (105/137, 88/137), chevauche (O5).
        (Surd cos, Surd sin) = ExactOracles.FromHalfTangent(F(4, 11));
        Same(F(105, 137), cos, "E-19 cos");
        Same(F(88, 137), sin, "E-19 sin");
        Assert.Equal(OracleRelation.Overlap, ExactOracles.ClipRelation(rotation.Pose(cos, sin), q));
    }

    [Fact]
    public void RationalsAreNotEnough_ClockwiseHalfTurnFromNorthEast()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.NE, Direction.SW, RotationSense.Clockwise);
        Case(rotation, D8aBox, "ℚ insuffisant horaire",
            Edge(S(0, 1, 7, 10), S(0, 1, 1, 10), 0, V(500, 0)),
            Edge(S(0, 1, 1, 10), S(0, 1, 7, 10), 3, V(500, 0)));
    }

    [Fact]
    public void RationalsAreNotEnough_CounterClockwiseHalfTurnFromNorthEast()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.NE, Direction.SW, RotationSense.CounterClockwise);
        Case(rotation, D8aBox, "ℚ insuffisant antihoraire",
            Edge(S(0, 1, -1, 10), S(0, 1, -7, 10), 1, V(500, 0)),
            Edge(S(0, 1, -7, 10), S(0, 1, -1, 10), 2, V(500, 0)));
    }

    [Fact]
    public void CounterClockwiseQuarterTurn_NorthToWest_SingleContactOfCornerOne()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.W, RotationSense.CounterClockwise);
        Case(rotation, D8aBox, "antihoraire", Edge(F(3, 5), F(-4, 5), 1, V(500, 0)));
    }

    [Fact]
    public void M15Case_OnlyTheFinalPoseOverlaps()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.NE, RotationSense.Clockwise);
        Vec[] q = Shapes.Box(340, 50, 370, 70);
        RotationContactResult result = KernelCheck.Rotation(rotation, q, "M-15");
        Assert.True(result.Overlaps);

        // Départ séparé, quatre secteurs (fermés) vides, seule K(NE) chevauche.
        Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(rotation.Pose(1, 0), q));
        Vec[] end = ExactOracles.CornerOffsets(rotation.HalfWidth, rotation.HalfDepth, Direction.NE);
        for (int corner = 0; corner < 4; corner++)
        {
            Assert.False(ExactOracles.ClosedSectorMeets(rotation.Center, rotation.Offsets[corner], end[corner], rotation.RadiusSquared, q), $"secteur {corner}");
        }

        Assert.Equal(OracleRelation.Overlap, ExactOracles.ClipRelation(rotation.Pose(rotation.EndCos, rotation.EndSin), q));
    }

    [Fact]
    public void M18Case_InitialCornerOnVertexContact_ExactList()
    {
        // Contact initial coin/sommet en (300, −400) ; le coin 3 rejoint ce sommet en (7/25, 24/25).
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.E, RotationSense.Clockwise);
        Case(rotation, Shapes.Box(300, -2000, 2000, -400), "M-18",
            Start(),
            Vertex(F(7, 25), F(24, 25), 3, V(300, -400)));
    }

    [Fact]
    public void FootprintCornerRanks_FollowTheStepGeometryConvention_AndTurnWithTheHeading()
    {
        // Rangs au cap N : droite + face, droite − face, −droite − face, −droite + face (a = 300, b = 400).
        var north = new Footprint(V(0, 0), 300, 400, Direction.N);
        Vec[] expected = [V(300, -400), V(300, 400), V(-300, 400), V(-300, -400)];
        for (int corner = 0; corner < 4; corner++)
        {
            Same(expected[corner], north.CornerOffsets[corner], $"N coin {corner}");
        }

        // offsets(h + 1) = R₄₅ · offsets(h) pour les huit caps, et sommets du polygone dans l'ordre des rangs.
        (Surd cos45, Surd sin45) = ExactOracles.EighthTurns(1);
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            var current = new Footprint(V(7, -3), Half(601), Half(801), heading);
            var next = new Footprint(V(7, -3), Half(601), Half(801), ExactOracles.Turn(heading, 1));
            Vec[] oracle = ExactOracles.CornerOffsets(Half(601), Half(801), heading);
            for (int corner = 0; corner < 4; corner++)
            {
                Same(ExactOracles.Rotate(current.CornerOffsets[corner], cos45, sin45), next.CornerOffsets[corner], $"{heading} coin {corner}");
                Same(oracle[corner], current.CornerOffsets[corner], $"{heading} coin {corner} (oracle)");
                Same(V(7, -3) + oracle[corner], current.ToPolygon().Vertices[corner], $"{heading} sommet {corner}");
            }

            Same(F(601 * 601 + 801 * 801, 4), current.RadiusSquared, $"{heading} R²");
        }
    }

    [Fact]
    public void AllAmplitudesBothSensesFromEightHeadings_AgainstUnitsAndBoxes()
    {
        // 45°, 90°, 135° et 180°, dans les deux sens, depuis les huit caps ; Q emprise ou pavé.
        Vec[][] shapes =
        [
            D8aBox,
            Shapes.Box(300, -2000, 2000, -400),
            Shapes.Box(450, -300, 2550, 300),
            Shapes.Footprint(1500, 0, 600, 600, Direction.N),
            Shapes.Footprint(700, 700, 600, 600, Direction.NE),
            Shapes.Footprint(S(0, 1, 500, 1), S(0, 1, 500, 1), 600, 800, Direction.SE),
        ];
        int overlaps = 0;
        int withContacts = 0;
        int free = 0;
        int[] witnessDepths = new int[13];
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            foreach (int sigma in new[] { 1, -1 })
            {
                for (int eighths = 1; eighths <= 4; eighths++)
                {
                    var rotation = new OracleRotation(V(0, 0), 300, 400, heading, sigma, eighths);
                    for (int index = 0; index < shapes.Length; index++)
                    {
                        RotationContactResult result = KernelCheck.Rotation(rotation, shapes[index], $"Q{index}", sampleDepth: 2);
                        if (result.Overlaps)
                        {
                            overlaps++;
                            int depth = ExactOracles.WitnessDepth(rotation, shapes[index], 12);
                            witnessDepths[depth]++;
                        }
                        else if (result.Angles.Count > 0)
                        {
                            withContacts++;
                        }
                        else
                        {
                            free++;
                        }
                    }
                }
            }
        }

        output.WriteLine($"Rotations : {overlaps} avec chevauchement, {withContacts} avec contacts, {free} libres ; "
            + $"niveau du premier témoin O7 : {string.Join(", ", witnessDepths.Select((count, depth) => $"{depth}:{count}"))}.");
        Assert.True(overlaps > 0 && withContacts > 0 && free > 0, $"chevauchements {overlaps}, avec contacts {withContacts}, libres {free}");
    }
}
