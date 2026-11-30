using System.Diagnostics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Translations (classe 2 de D-1′, D-5′, C-4) : cas exacts du critère C6. Chaque cas est confronté au noyau,
/// aux oracles O3 (Minkowski) et O4 (bornes, milieux, extérieurs, avec la relation O2), puis à l'échange de K
/// et Q et au renversement du temps (NV-5 (a)(b)). Coordonnées relatives au centre de départ de K, W = 1500.
/// </summary>
public class TranslationContactTests(ITestOutputHelper output)
{
    private static readonly Vec East = V(1500, 0);
    private static readonly Vec North = V(0, -1500);
    private static readonly Vec South = V(0, 1500);

    private static void Bounds(Vec[] shape, long minX, long minY, long maxX, long maxY, string what)
    {
        (Surd x0, Surd x1) = Shapes.Project(shape, V(1, 0));
        (Surd y0, Surd y1) = Shapes.Project(shape, V(0, 1));
        Same(minX, x0, $"{what} x min");
        Same(minY, y0, $"{what} y min");
        Same(maxX, x1, $"{what} x max");
        Same(maxY, y1, $"{what} y max");
    }

    private static TranslationContact Case(Vec[] k, Vec v, Vec[] q, string what)
    {
        TranslationContact result = KernelCheck.Translation(k, v, q, what);
        KernelCheck.SwapAndReverse(k, v, q, result, what);
        return result;
    }

    [Fact]
    public void Section52_TwoSquares_ContactAtThreeFifthsThenOverlapUntilIdenticalShapes()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.E);
        Vec[] q = Shapes.Footprint(1500, 0, 600, 600, Direction.N);
        TranslationContact r = Case(k, East, q, "§5.2");

        Closed(r.IntersectionOnLine, F(3, 5), F(7, 5), "§5.2 T_∩ sur ℝ");
        Open(r.OverlapOnLine, F(3, 5), F(7, 5), "§5.2 T_o sur ℝ");
        Closed(r.Intersection, F(3, 5), 1, "§5.2 T_∩");
        Interval(r.Overlap, false, F(3, 5), 1, true, "§5.2 T_o");
        SinglePoint(r.Contact, F(3, 5), "§5.2 T_c");
        Assert.True(r.Overlaps);
        Same(F(3, 5), r.OverlapInfimum!.Value, "§5.2 τ_o");
        Assert.False(r.OverlapAtInfimum);

        // À t = 1, K(1) = Q : formes identiques, chevauchement.
        Vec[] arrived = ExactOracles.Translate(k, East);
        for (int corner = 0; corner < 4; corner++)
        {
            Assert.Contains(arrived, p => ExactOracles.SamePoint(p, q[corner]));
        }

        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(arrived, q, "§5.2 à t = 1", false));
    }

    [Fact]
    public void Section54_ContactAtZeroThenOverlap_AlphaIsZero()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.E);
        Vec[] q = Shapes.Footprint(1500, -1500, 2400, 2600, Direction.N);
        Bounds(q, 300, -2800, 2700, -200, "§5.4 Q");
        TranslationContact r = Case(k, East, q, "§5.4");

        Closed(r.IntersectionOnLine, 0, 2, "§5.4 T_∩ sur ℝ");
        Open(r.OverlapOnLine, 0, 2, "§5.4 T_o sur ℝ");
        Closed(r.Intersection, 0, 1, "§5.4 T_∩");
        Interval(r.Overlap, false, 0, 1, true, "§5.4 T_o");
        SinglePoint(r.Contact, 0, "§5.4 T_c");
        Same(0, r.OverlapInfimum!.Value, "§5.4 τ_o");
        Assert.False(r.OverlapAtInfimum);
    }

    [Fact]
    public void Section55_ThreeSetsOnly()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.E);
        Vec[] q = Shapes.Footprint(1500, 0, 1200, 1200, Direction.N);
        TranslationContact r = Case(k, East, q, "§5.5");

        Closed(r.Intersection, F(2, 5), 1, "§5.5 T_∩");
        Interval(r.Overlap, false, F(2, 5), 1, true, "§5.5 T_o");
        SinglePoint(r.Contact, F(2, 5), "§5.5 T_c");

        // Le résultat ne porte que T_∩, T_o, T_c (et leurs versions sur ℝ) et τ_o : ni « non décidé », ni ensemble (β).
        string[] members = typeof(TranslationContact)
            .GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
            .Select(p => p.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(
            ["Contact", "Intersection", "IntersectionOnLine", "Overlap", "OverlapAtInfimum", "OverlapInfimum", "OverlapOnLine", "Overlaps"],
            members);
    }

    [Fact]
    public void R1_PureContactAtTwentyNineThirtiethsMinusRootTwoOverThree()
    {
        // Absolu : K 1000×1000 au cap SE centrée en (0, 1500), v = (1500, 0) ; mur [750, 2250] × [700, 800].
        Vec[] k = Shapes.Footprint(0, 1500, 1000, 1000, Direction.SE);
        Vec[] wall = Shapes.Box(750, 700, 2250, 800);
        TranslationContact r = Case(k, East, wall, "R-1");

        Surd tau = S(29, 30, -1, 3);
        Surd upper = S(31, 30, 1, 3);
        Closed(r.IntersectionOnLine, tau, upper, "R-1 T_∩ sur ℝ");
        Open(r.OverlapOnLine, tau, upper, "R-1 T_o sur ℝ");
        Closed(r.Intersection, tau, 1, "R-1 T_∩");
        Interval(r.Overlap, false, tau, 1, true, "R-1 T_o");
        SinglePoint(r.Contact, tau, "R-1 T_c");
        Same(tau, r.OverlapInfimum!.Value, "R-1 τ_o");
        Assert.False(r.OverlapAtInfimum);

        // Point de contact : sommet (750, 800) du mur, sur l'arête latérale de K(τ) (latéral −500, face 500 − 700√2).
        Vec center = V(1500 * tau, 1500);
        Vec relative = V(750, 800) - center;
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)Direction.SE);
        Vec face = ExactOracles.Rotate(V(0, -1), cos, sin);
        Vec right = ExactOracles.Rotate(V(1, 0), cos, sin);
        Same(-500, relative.Dot(right), "R-1 coordonnée latérale");
        Same(S(500, 1, -700, 1), relative.Dot(face), "R-1 coordonnée de face");
        Assert.True(ExactOracles.PointInConvex(V(750, 800), ExactOracles.Translate(k, East * tau)));
    }

    [Fact]
    public void TwoIsolatedInstants_Units()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.NE);
        Vec[] q = Shapes.Footprint(0, 1500, 100, 3000, Direction.NE);
        TranslationContact r = Case(k, East, q, "deux instants (unités)");

        Surd first = S(1, 1, -7, 30);
        Surd second = S(-1, 1, 6, 5);
        Open(r.OverlapOnLine, first, second, "T_o sur ℝ");
        Closed(r.Intersection, first, second, "T_∩");
        Open(r.Overlap, first, second, "T_o");
        ContactIs(r.Contact, ContactTimesShape.TwoIsolatedPoints, first, second, "T_c");
        Same(first, r.OverlapInfimum!.Value, "τ_o");
        Assert.False(r.OverlapAtInfimum);
    }

    [Fact]
    public void TwoIsolatedInstants_Wall()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.E);
        TranslationContact r = Case(k, East, Shapes.Box(700, -750, 800, 750), "deux instants (mur)");

        Closed(r.Intersection, F(4, 15), F(11, 15), "T_∩");
        Open(r.Overlap, F(4, 15), F(11, 15), "T_o");
        ContactIs(r.Contact, ContactTimesShape.TwoIsolatedPoints, F(4, 15), F(11, 15), "T_c");
    }

    [Fact]
    public void D4_JunctionCounterExample_BothBranchesHaveNoIntersection()
    {
        Vec[] q = Shapes.Footprint(1500, 0, 1100, 1000, Direction.NE);
        Surd gap = S(1500, 1, -1050, 1);
        Assert.True(gap.Sign > 0, "1500² > 2 × 1050²");

        // Branche 1 : v = (0, −1500). Branche 2 : depuis (0, −1500), v = (1500, 0).
        (Vec[] Start, Vec Displacement, Vec Axis)[] branches =
        [
            (Shapes.Footprint(0, 0, 1100, 1000, Direction.NE), North, V(1, 0)),
            (Shapes.Footprint(0, -1500, 1100, 1000, Direction.NE), East, V(0, 1)),
        ];
        foreach ((Vec[] start, Vec v, Vec axis) in branches)
        {
            TranslationContact r = Case(start, v, q, $"D-4 branche v = ({v.X}, {v.Y})");
            Empty(r.IntersectionOnLine, "D-4 T_∩ sur ℝ");
            Empty(r.Intersection, "D-4 T_∩");
            ContactEmpty(r.Contact, "D-4 T_c");

            // Enveloppe de la branche : séparée de Q sur l'axe de raccord, avec l'écart exact 1500 − 1050√2.
            Vec[] hull = [.. start, .. ExactOracles.Translate(start, v)];
            (Surd _, Surd maxHull) = Shapes.Project(hull, axis);
            (Surd minQ, Surd _) = Shapes.Project(q, axis);
            Same(gap, minQ - maxHull, "D-4 écart sur l'axe de raccord");

            // Les seules normales des rectangles (D1, D2) concluraient à tort au chevauchement de l'enveloppe.
            Assert.True(Shapes.StrictlyOverlapOnAll(hull, q, [V(1, 1), V(1, -1)]));
        }
    }

    [Fact]
    public void D8b_SlidingContact_LargeTrueStrictFalse()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.N);
        Vec[] q = Shapes.Footprint(1500, 0, 2400, 600, Direction.N);
        Bounds(q, 300, -300, 2700, 300, "D-8 b Q (arête ouest en x = 300)");
        TranslationContact r = Case(k, North, q, "D-8 b");

        Closed(r.IntersectionOnLine, F(-2, 5), F(2, 5), "D-8 b T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "D-8 b T_o sur ℝ");
        Closed(r.Intersection, 0, F(2, 5), "D-8 b T_∩");
        Empty(r.Overlap, "D-8 b T_o");
        ContactIs(r.Contact, ContactTimesShape.ClosedInterval, 0, F(2, 5), "D-8 b T_c");
        Assert.False(r.Overlaps);
        Assert.Null(r.OverlapInfimum);
        Assert.False(r.OverlapAtInfimum);
    }

    [Fact]
    public void D8c_ContactAtTheInitialInstantOnly()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.N);
        Vec[] q = Shapes.Footprint(0, 1500, 600, 2400, Direction.N);
        TranslationContact r = Case(k, North, q, "D-8 c");

        Closed(r.IntersectionOnLine, -2, 0, "D-8 c T_∩ sur ℝ");
        Open(r.OverlapOnLine, -2, 0, "D-8 c T_o sur ℝ");
        Closed(r.Intersection, 0, 0, "D-8 c T_∩");
        Empty(r.Overlap, "D-8 c T_o");
        SinglePoint(r.Contact, 0, "D-8 c T_c");
        Assert.False(r.Overlaps);
        Assert.Null(r.OverlapInfimum);
        Assert.False(r.OverlapAtInfimum);
    }

    [Fact]
    public void ConstructionA_TranslationAfterRotation_SlidingContactThenSeparated()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 800, Direction.N);
        Vec[] q = Shapes.Box(300, 300, 2700, 2700);
        TranslationContact r = Case(k, North, q, "construction A");

        Closed(r.IntersectionOnLine, F(-31, 15), F(1, 15), "A T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "A T_o sur ℝ");
        ContactIs(r.Contact, ContactTimesShape.ClosedInterval, 0, F(1, 15), "A T_c");
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(ExactOracles.Translate(k, North), q, "A arrivée", false));
    }

    [Fact]
    public void D8a_FinalTranslation_HasNoIntersection_WithExactGapOf200()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 800, Direction.S);
        Vec[] q = Shapes.Box(500, -300, 2500, 300);
        TranslationContact r = Case(k, South, q, "D-8 a translation");
        Empty(r.IntersectionOnLine, "D-8 a T_∩");
        (Surd _, Surd maxK) = Shapes.Project(k, V(1, 0));
        (Surd minQ, Surd _) = Shapes.Project(q, V(1, 0));
        Same(200, minQ - maxK, "D-8 a écart");
    }

    [Fact]
    public void D8d_FinalTranslation_ContactAtZeroOnly()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 800, Direction.S);
        Vec[] q = Shapes.Footprint(1500, -1500, 2400, 2200, Direction.N);
        Bounds(q, 300, -2600, 2700, -400, "D-8 d Q");
        TranslationContact r = Case(k, South, q, "D-8 d translation");
        Closed(r.IntersectionOnLine, -2, 0, "D-8 d T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "D-8 d T_o sur ℝ");
        SinglePoint(r.Contact, 0, "D-8 d T_c");
    }

    [Fact]
    public void SeparatedByAZeroSlopeNormal()
    {
        // Mur au sud, parallèle au déplacement, à 100 mm : seule la normale Y (pente nulle) sépare.
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.N);
        TranslationContact r = Case(k, East, Shapes.Box(-1000, 400, 3000, 900), "normale de pente nulle");
        Empty(r.IntersectionOnLine, "T_∩ sur ℝ");
        Empty(r.OverlapOnLine, "T_o sur ℝ");
        ContactEmpty(r.Contact, "T_c");
    }

    [Fact]
    public void ShapesOfTheContactSet_AllFourAndTheirOverlapCounterparts()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.N);

        // ∅ (aucune rencontre) ; {τ} (α = β, effleurement d'un coin) ; [τ₁, τ₂] (glissement) ; {τ₁, τ₂}.
        ContactEmpty(Case(k, East, Shapes.Box(-1000, 1000, 3000, 1100), "T_c vide").Contact, "∅");
        TranslationContact graze = Case(k, V(600, 600), Shapes.Box(600, -600, 1200, 0), "effleurement");
        Closed(graze.IntersectionOnLine, F(1, 2), F(1, 2), "α = β");
        SinglePoint(graze.Contact, F(1, 2), "{τ}");
        ContactIs(Case(k, East, Shapes.Box(-1000, 300, 1000, 900), "glissement").Contact, ContactTimesShape.ClosedInterval, 0, F(13, 15), "[τ₁, τ₂]");
        ContactIs(Case(k, East, Shapes.Box(400, -100, 500, 100), "traversée").Contact, ContactTimesShape.TwoIsolatedPoints, F(1, 15), F(8, 15), "{τ₁, τ₂}");
    }

    [Fact]
    public void MI1_ReviewerTriangle_NonSymmetricFixedShape_TwoIsolatedContactInstants()
    {
        // Relecture, MI-1 : K₀ = [−300, 300]², v = (1500, 0), Q = triangle dont la première arête est
        // l'hypoténuse x + y = 700. Le coin (300 + 1500t, 300) atteint x + y = 700 en t = 1/15 ; l'arête
        // gauche x = −300 + 1500t quitte x = 700 en t = 2/3.
        Vec[] k = Shapes.Box(-300, -300, 300, 300);
        Vec[] q = [V(0, 700), V(700, 0), V(700, 700)];
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(k, q, "MI-1 au repos"));
        TranslationContact r = Case(k, East, q, "MI-1 triangle");

        Closed(r.IntersectionOnLine, F(1, 15), F(2, 3), "MI-1 T_∩ sur ℝ");
        Open(r.OverlapOnLine, F(1, 15), F(2, 3), "MI-1 T_o sur ℝ");
        Closed(r.Intersection, F(1, 15), F(2, 3), "MI-1 T_∩");
        Open(r.Overlap, F(1, 15), F(2, 3), "MI-1 T_o");
        ContactIs(r.Contact, ContactTimesShape.TwoIsolatedPoints, F(1, 15), F(2, 3), "MI-1 T_c");
        Assert.True(r.Overlaps);
        Same(F(1, 15), r.OverlapInfimum!.Value, "MI-1 τ_o");
        Assert.False(r.OverlapAtInfimum);
    }

    [Fact]
    public void NonSymmetricPolygons_TranslationEnumeration_KernelAgreesWithO3AndO4()
    {
        // MI-1 : translations de polygones non centralement symétriques, mobile et Q, contre O3 (Minkowski) et
        // O4 (bornes, milieux, extérieurs, relation O2 et Classify du noyau à chaque instant).
        var clock = Stopwatch.StartNew();
        List<(Vec[] Vertices, string Label)> variants = Shapes.NonSymmetricVariants();
        Vec[] offsets = [V(400, 100), V(650, -50), V(-300, 500), V(S(200, 1, 100, 1), 350), V(550, 450)];
        Vec[] displacements = [V(1500, 0), V(-700, 900), V(S(0, 1, 500, 1), -300)];
        int translations = 0;
        int overlapping = 0;
        int contactOnly = 0;
        for (int i = 0; i < variants.Count; i++)
        {
            for (int j = 0; j < variants.Count; j++)
            {
                Vec[] q = ExactOracles.Translate(variants[j].Vertices, offsets[(i + 2 * j) % offsets.Length]);
                Vec v = displacements[(i + j) % displacements.Length];
                TranslationContact r = KernelCheck.Translation(variants[i].Vertices, v, q, $"K {variants[i].Label}, Q {variants[j].Label}");
                translations++;
                overlapping += r.Overlaps ? 1 : 0;
                contactOnly += !r.Overlaps && r.Contact.Shape != ContactTimesShape.Empty ? 1 : 0;
            }
        }

        output.WriteLine($"Polygones non symétriques, translation : {translations} translations ({overlapping} avec chevauchement, "
            + $"{contactOnly} avec contact seul), {clock.Elapsed.TotalSeconds:F1} s.");
        Assert.True(overlapping > 0 && translations - overlapping > 0);
    }
}
