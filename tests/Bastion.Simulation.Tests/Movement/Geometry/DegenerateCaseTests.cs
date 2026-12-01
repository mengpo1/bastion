using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Critère C11 : cas dégénérés de la liste du §10.5 du mandat, plus les cas de rotation du §8 (secteur tangent,
/// sommet à distance R, secteur colinéaire à une arête, contact à une frontière de 45° intermédiaire). Chaque cas
/// passe par le noyau et par les oracles (O2 à O7 selon le cas).
/// </summary>
public class DegenerateCaseTests
{
    private static readonly Vec[] Square600 = Shapes.Footprint(0, 0, 600, 600, Direction.N);
    private static readonly Vec East = V(1500, 0);

    [Fact]
    public void SlopeZero_LargeTrue_StrictFalse_IsASlidingContact()
    {
        // Contrainte de pente nulle (normale Y) : large vraie (y_max(K) = y_min(Q)), stricte fausse.
        TranslationContact r = KernelCheck.Translation(Square600, East, Shapes.Box(-1000, 300, 1000, 900), "s = 0");
        Closed(r.IntersectionOnLine, F(-13, 15), F(13, 15), "T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "T_o sur ℝ");
        ContactIs(r.Contact, ContactTimesShape.ClosedInterval, 0, F(13, 15), "T_c");
    }

    [Fact]
    public void AlphaEqualsBeta_SingleInstantOnTheLine()
    {
        TranslationContact r = KernelCheck.Translation(Square600, V(600, 600), Shapes.Box(600, -600, 1200, 0), "α = β");
        Closed(r.IntersectionOnLine, F(1, 2), F(1, 2), "T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "T_o sur ℝ");
        SinglePoint(r.Contact, F(1, 2), "T_c");
    }

    [Fact]
    public void BoundsExactlyAtZeroOrOne()
    {
        // α = 0 (§5.4 en réduit) : contact pur à 0 puis chevauchement.
        TranslationContact alphaZero = KernelCheck.Translation(Square600, East, Shapes.Box(300, -2800, 2700, -200), "α = 0");
        SinglePoint(alphaZero.Contact, 0, "α = 0 T_c");
        Assert.False(alphaZero.OverlapAtInfimum);

        // Contact au seul instant final : T_c = {1}.
        TranslationContact atOne = KernelCheck.Translation(Square600, East, Shapes.Box(1800, -300, 2400, 300), "T_c = {1}");
        Closed(atOne.Intersection, 1, 1, "T_∩");
        Empty(atOne.Overlap, "T_o");
        SinglePoint(atOne.Contact, 1, "T_c");

        // β = 1 avec α < 0 : T_o ∩ [0, 1] = [0, 1[ et T_c = {1}.
        TranslationContact betaOne = KernelCheck.Translation(Square600, East, Shapes.Box(0, -300, 1200, 300), "β = 1");
        Open(betaOne.OverlapOnLine, F(-1, 5), 1, "β = 1 T_o sur ℝ");
        Interval(betaOne.Overlap, true, 0, 1, false, "β = 1 T_o");
        SinglePoint(betaOne.Contact, 1, "β = 1 T_c");
        Assert.True(betaOne.OverlapAtInfimum);
        Same(0, betaOne.OverlapInfimum!.Value, "β = 1 τ_o");

        // α < 0 = β : la portion ne chevauche pas ; T_c = {0}.
        TranslationContact betaZero = KernelCheck.Translation(Square600, East, Shapes.Box(-900, -300, -300, 300), "α < 0 = β");
        Open(betaZero.OverlapOnLine, F(-4, 5), 0, "α < 0 = β T_o sur ℝ");
        Empty(betaZero.Overlap, "α < 0 = β T_o");
        SinglePoint(betaZero.Contact, 0, "α < 0 = β T_c");
        Assert.Null(betaZero.OverlapInfimum);
        Assert.False(betaZero.OverlapAtInfimum);
    }

    [Fact]
    public void AlphaNegative_OverlapFromTheStart()
    {
        TranslationContact r = KernelCheck.Translation(Square600, East, Shapes.Box(-100, -300, 400, 300), "α < 0");
        Open(r.OverlapOnLine, F(-4, 15), F(7, 15), "T_o sur ℝ");
        Interval(r.Overlap, true, 0, F(7, 15), false, "T_o");
        SinglePoint(r.Contact, F(7, 15), "T_c");
        Same(0, r.OverlapInfimum!.Value, "τ_o");
        Assert.True(r.OverlapAtInfimum);
    }

    [Fact]
    public void QContainsK_StaticTranslationAndRotation()
    {
        Vec[] q = Shapes.Box(-1000, -1000, 3000, 1000);
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(Square600, q, "Q contient K", false));
        TranslationContact r = KernelCheck.Translation(Square600, East, q, "Q contient K");
        Closed(r.Overlap, 0, 1, "T_o");
        ContactEmpty(r.Contact, "T_c");
        Assert.True(r.OverlapAtInfimum);
        RotationContactResult rotation = KernelCheck.Rotation(Shapes.Rotation(0, 0, 600, 600, Direction.N, Direction.E, RotationSense.Clockwise), q, "Q contient K");
        Assert.True(rotation.Overlaps);
    }

    [Fact]
    public void Templates1x1And3000x1_AndHalfIntegerHalfDimensions()
    {
        // 1 × 1 (demi-dimensions 1/2) glissant le long d'un mur.
        Vec[] tiny = Shapes.Footprint(0, 0, 1, 1, Direction.N);
        TranslationContact slide = KernelCheck.Translation(tiny, East, Shapes.Box(-1000, Rational.Of(1, 2), 1000, 100), "1×1 glissant");
        ContactIs(slide.Contact, ContactTimesShape.ClosedInterval, 0, F(667, 1000), "1×1 T_c");

        // 3000 × 1 : contact statique et rotation avec contact de sommet à distance R (deux coins le rejoignent).
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(Shapes.Footprint(0, 0, 3000, 1, Direction.E), Shapes.Box(Rational.Of(1, 2), 1500, 900, 1600), "3000×1 E", false));
        var needle = Shapes.Rotation(0, 0, 3000, 1, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec w = ExactOracles.Rotate(needle.Offsets[0], F(3, 5), F(4, 5));
        RotationContactResult result = KernelCheck.Rotation(needle, Shapes.TangentTriangle(V(0, 0), w), "3000×1");
        Assert.Equal(2, result.Angles.Count);
        Assert.Contains(result.Angles, a => a.Corner == 0 && a.Cos.CompareTo(F(3, 5)) == 0 && a.Sin.CompareTo(F(4, 5)) == 0 && a.Kind == RotationContactKind.CornerOnVertex);

        // 601 × 801 : demi-dimensions demi-entières, contact au coin 0 en (3/5, 4/5), point (5007/10, 1/10).
        var odd = Shapes.Rotation(0, 0, 601, 801, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec oddPoint = ExactOracles.Rotate(odd.Offsets[0], F(3, 5), F(4, 5));
        Same(V(F(5007, 10), F(1, 10)), oddPoint, "601×801 point");
        RotationContactResult oddResult = KernelCheck.Rotation(odd, Shapes.TangentTriangle(V(0, 0), oddPoint), "601×801");
        SameAngles([new OracleContact(F(3, 5), F(4, 5), OracleContactKind.CornerOnVertex, 0, oddPoint)], oddResult.Angles, "601×801");
    }

    [Fact]
    public void SquareFootprint_AEqualsB()
    {
        var square = Shapes.Rotation(0, 0, 600, 600, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec w = V(420, 60);
        Same(w, ExactOracles.Rotate(square.Offsets[0], F(3, 5), F(4, 5)), "a = b point");
        RotationContactResult r = KernelCheck.Rotation(square, Shapes.TangentTriangle(V(0, 0), w), "a = b");
        SameAngles([new OracleContact(F(3, 5), F(4, 5), OracleContactKind.CornerOnVertex, 0, w)], r.Angles, "a = b");
    }

    [Fact]
    public void ContactAtAnIntermediateFortyFiveDegreeBoundary()
    {
        // Rotation horaire de 90° depuis N : le coin 0 atteint (350√2, −50√2) exactement à θ = 45°.
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec w = V(S(0, 1, 350, 1), S(0, 1, -50, 1));
        RotationContactResult r = KernelCheck.Rotation(rotation, Shapes.TangentTriangle(V(0, 0), w), "frontière de 45°");
        SameAngles([new OracleContact(S(0, 1, 1, 2), S(0, 1, 1, 2), OracleContactKind.CornerOnVertex, 0, w)], r.Angles, "frontière de 45°");
    }

    [Fact]
    public void TwoFixedShapesTouchedAtTheSameAngle_PairByPair()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        RotationContactResult east = KernelCheck.Rotation(rotation, Shapes.Box(500, -300, 2500, 300), "Q est");
        RotationContactResult west = KernelCheck.Rotation(rotation, Shapes.Box(-2500, -300, -500, 300), "Q ouest");
        Assert.Contains(east.Angles, a => a.Cos.CompareTo(F(3, 5)) == 0 && a.Sin.CompareTo(F(4, 5)) == 0 && a.Corner == 0);
        Assert.Contains(west.Angles, a => a.Cos.CompareTo(F(3, 5)) == 0 && a.Sin.CompareTo(F(4, 5)) == 0 && a.Corner == 2);
    }

    [Fact]
    public void FootOnAVertex_IsReportedAsCornerOnVertex()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        RotationContactResult r = KernelCheck.Rotation(rotation, Shapes.Box(500, 0, 2500, 300), "pied sur un sommet");
        SameAngles(
            [
                new OracleContact(F(3, 5), F(4, 5), OracleContactKind.CornerOnVertex, 0, V(500, 0)),
                new OracleContact(F(-3, 5), F(4, 5), OracleContactKind.CornerOnVertex, 3, V(500, 0)),
            ],
            r.Angles,
            "pied sur un sommet");
    }

    [Fact]
    public void FootOutsideTheEdge_NoContactAtAll()
    {
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        RotationContactResult r = KernelCheck.Rotation(rotation, Shapes.Box(500, 100, 2500, 300), "pied hors de l'arête");
        Assert.False(r.Overlaps);
        Assert.Empty(r.Angles);
    }

    [Fact]
    public void SectorTangentToAnEdge_D8a_AndVertexAtDistanceR()
    {
        var halfTurn = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        Assert.False(KernelCheck.Rotation(halfTurn, Shapes.Box(500, -300, 2500, 300), "secteur tangent").Overlaps);

        // dist² de c à l'arête x = 500 : exactement R² = 250 000 ; un pas de plus vers c donne un chevauchement.
        Assert.True(KernelCheck.Rotation(halfTurn, Shapes.Box(499, -300, 2500, 300), "secteur sécant").Overlaps);

        var quarter = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.E, RotationSense.Clockwise);
        RotationContactResult r = KernelCheck.Rotation(quarter, Shapes.Box(300, -2000, 2000, -400), "sommet à distance R");
        Assert.Equal(RotationContactKind.StartPose, r.Angles[0].Kind);
        Assert.Equal(RotationContactKind.CornerOnVertex, r.Angles[1].Kind);
    }

    [Fact]
    public void SectorCollinearWithAnEdge_DegeneratePieceIsASegment()
    {
        // Arête de Q portée par le rayon du coin 0 au départ : P = coin angulaire ∩ Q est un segment.
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.E, RotationSense.Clockwise);
        Vec[] q = [V(300, -400), V(600, -800), V(300, -800)];
        RotationContactResult r = KernelCheck.Rotation(rotation, q, "secteur colinéaire");
        SameAngles(
            [
                new OracleContact(1, 0, OracleContactKind.StartPose, null, null),
                new OracleContact(F(7, 25), F(24, 25), OracleContactKind.CornerOnVertex, 3, V(300, -400)),
            ],
            r.Angles,
            "secteur colinéaire");

        // Le secteur FERMÉ du coin 0 rencontre Q (segment à distance R) ; il ne le chevauche pas.
        Vec[] end = ExactOracles.CornerOffsets(rotation.HalfWidth, rotation.HalfDepth, Direction.NE);
        Assert.True(ExactOracles.ClosedSectorMeets(rotation.Center, rotation.Offsets[0], end[0], rotation.RadiusSquared, q));
    }

    [Fact]
    public void InitialAndFinalContacts_AndAnglesWithANonZeroRootTwoPart()
    {
        // Contact initial puis final dans la même rotation : Q touche K(N) et K(E) sans être balayé.
        var rotation = Shapes.Rotation(0, 0, 600, 600, Direction.N, Direction.E, RotationSense.Clockwise);
        RotationContactResult r = KernelCheck.Rotation(rotation, Shapes.Box(-2000, 300, -300, 2000), "initial et final");
        Assert.Equal(RotationContactKind.StartPose, r.Angles[0].Kind);
        Assert.Equal(RotationContactKind.EndPose, r.Angles[^1].Kind);

        // Angles à partie en √2 non nulle (ℚ insuffisant).
        var diagonal = Shapes.Rotation(0, 0, 600, 800, Direction.NE, Direction.SW, RotationSense.Clockwise);
        RotationContactResult d = KernelCheck.Rotation(diagonal, Shapes.Box(500, -300, 2500, 300), "partie en √2");
        Assert.All(d.Angles, a => Assert.True(a.Cos.B.Sign != 0 && a.Sin.B.Sign != 0));
    }

    [Fact]
    public void ElongatedFootprint_ThreeEighths_UnsweptRegionInsideTheDisk_HasNoContact()
    {
        // 3000 × 1 au cap N, rotation horaire de 135° : les quatre secteurs laissent non balayés les cônes
        // de directions ]135,02°, 179,98°[ et ]315,02°, 359,98°[, à l'intérieur même du disque de rayon R.
        // Un Q placé dans ce cône, à distance < R, n'est ni chevauché ni touché ; aucun angle n'est attendu.
        var needle = Shapes.Rotation(0, 0, 3000, 1, Direction.N, Direction.SE, RotationSense.Clockwise);

        // Sommet (−300, 100) à distance² 100 000 < R² (type (i) si l'égalité devenait une inégalité).
        Vec[] vertexInside = [V(-300, 100), V(-400, 100), V(-400, 130)];
        RotationContactResult byVertex = KernelCheck.Rotation(needle, vertexInside, "3000×1, sommet intérieur au disque");
        Assert.False(byVertex.Overlaps);
        Assert.Empty(byVertex.Angles);

        // Arête de pied (−300, 100), dans l'arête, à distance² 100 000 < R² (type (ii) dans le même cas).
        Vec[] footInside = [V(-310, 70), V(-290, 130), V(-400, F(400, 3))];
        RotationContactResult byFoot = KernelCheck.Rotation(needle, footInside, "3000×1, pied intérieur au disque");
        Assert.False(byFoot.Overlaps);
        Assert.Empty(byFoot.Angles);
    }

    [Fact]
    public void QSegment_IsRejected()
    {
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(500, 0), V(500, 300)]));
        Assert.Throws<ArgumentException>(() => new ConvexPolygon([V(500, 0), V(500, 150), V(500, 300)]));
        Assert.Throws<ArgumentException>(() => ConvexPolygon.FromBox(new Box(500, -1000, 500, 1000)));
    }
}
