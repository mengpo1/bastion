using System.Diagnostics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Relation statique (classe 1 de D-1′, D-4) : cas exacts du critère C6 et cas du §8, chacun confronté au noyau
/// (dans les deux ordres) et aux oracles O2 et, quand il s'applique, O1. Coordonnées en millimètres, x vers
/// l'est, y vers le sud.
/// </summary>
public class StaticRelationTests(ITestOutputHelper output)
{
    private static readonly Vec[] FixedAxes = [V(1, 0), V(0, 1), V(1, 1), V(1, -1)];

    [Fact]
    public void T1K70Analogue_TwoUnitsOf1500SideBySide_AreInExactContact()
    {
        // 1500 + 1500 : demi-largeurs 750 + 750 = W = 1500, en ligne et en colonne.
        Vec[] k = Shapes.Footprint(0, 0, 1500, 1500, Direction.N);
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Footprint(1500, 0, 1500, 1500, Direction.N), "T1K-70 est", false));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Footprint(0, 1500, 1500, 1500, Direction.E), "T1K-70 sud", false));
    }

    [Fact]
    public void T1K71Analogue_1501_GivesAnOverlapOfExactlyOneMillimetre()
    {
        Vec[] q = Shapes.Footprint(1500, 0, 1501, 1501, Direction.N);
        Vec[] k = Shapes.Footprint(0, 0, 1501, 1501, Direction.N);
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(k, q, "T1K-71 1501 + 1501", false));
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(Shapes.Footprint(0, 0, 1500, 1500, Direction.N), Shapes.Footprint(1500, 0, 1502, 1502, Direction.N), "T1K-71 1500 + 1502", false));

        // Profondeur de recouvrement sur X : exactement 1 mm.
        (Surd _, Surd maxK) = Shapes.Project(k, V(1, 0));
        (Surd minQ, Surd _) = Shapes.Project(q, V(1, 0));
        Same(1, maxK - minQ, "recouvrement de T1K-71");
    }

    [Fact]
    public void SeparationByANormalOfQOnly_700_700()
    {
        // §1.14 : K 600×600 au cap N en (0, 0) ; Q 600×600 au cap NE centrée en (700, 700).
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.N);
        Vec[] q = Shapes.Footprint(700, 700, 600, 600, Direction.NE);
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(k, q, "normale de Q seule"));

        // Avec les seules normales de K (X, Y), on conclurait à tort au chevauchement.
        Assert.True(Shapes.StrictlyOverlapOnAll(k, q, [V(1, 0), V(0, 1)]));

        // La normale séparatrice est celle de Q, D1 = (1, 1) : écart exact 1400 − 300√2 − 600 = 800 − 300√2 > 0.
        (Surd _, Surd maxK) = Shapes.Project(k, V(1, 1));
        (Surd minQ, Surd _) = Shapes.Project(q, V(1, 1));
        Same(S(800, 1, -300, 1), minQ - maxK, "écart sur D1");
        Assert.True((minQ - maxK).Sign > 0);
    }

    [Fact]
    public void SeparationByANormalOfKOnly_SymmetricCase()
    {
        // Cas symétrique : la normale séparatrice est celle du mobile diagonal.
        Vec[] k = Shapes.Footprint(700, 700, 600, 600, Direction.NE);
        Vec[] q = Shapes.Footprint(0, 0, 600, 600, Direction.N);
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(k, q, "normale de K seule"));
        Assert.True(Shapes.StrictlyOverlapOnAll(k, q, [V(1, 0), V(0, 1)]));
    }

    [Fact]
    public void D8a_PoseAtThetaStar_TouchesQ()
    {
        // K 600×800 au cap N tourné de θ* = (3/5, 4/5) : le coin 0 est en (500, 0), sur l'arête x = 500 de Q.
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        Vec[] pose = rotation.Pose(F(3, 5), F(4, 5));
        Same(V(500, 0), pose[0], "coin 0 à θ*");
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(pose, Shapes.Box(500, -300, 2500, 300), "D-8 a à θ*"));
    }

    [Fact]
    public void M24Case_RotatedPoseOfD8a_IsSeparatedFromSmallBox_WhereFixedAxesWouldClaimAnOverlap()
    {
        // K(θ*) de D-8 a, θ* = (3/5, 4/5), contre Q′ = [321, 331] × [−250, −241] : « Séparé ».
        var rotation = Shapes.Rotation(0, 0, 600, 800, Direction.N, Direction.S, RotationSense.Clockwise);
        Vec[] pose = rotation.Pose(F(3, 5), F(4, 5));
        Vec[] q = Shapes.Box(321, -250, 331, -241);
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(pose, q, "M-24 Q′"));

        // Axes figés {X, Y, D1, D2} : recouvrement strict partout, d'où un faux « chevauchement ».
        Assert.True(Shapes.StrictlyOverlapOnAll(pose, q, FixedAxes));

        // La normale réelle séparatrice est celle de l'arête tournée (4, −3) : 2007 > 2000.
        (Surd _, Surd maxK) = Shapes.Project(pose, V(4, -3));
        (Surd minQ, Surd _) = Shapes.Project(q, V(4, -3));
        Same(2000, maxK, "projection de K(θ*)");
        Same(2007, minQ, "projection de Q′");
    }

    [Fact]
    public void ContactKinds_EdgeEdge_CornerEdge_CornerCorner()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 800, Direction.N); // [−300, 300] × [−400, 400]
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Box(300, -100, 900, 100), "arête/arête partielle", false));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Box(300, -400, 900, 400), "arête/arête entière", false));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Box(300, 400, 900, 900), "coin/coin aligné", false));

        // Coin d'un losange sur une arête de K : sommet (300 + 0, 0) du losange de centre (300 + 300√2, 0).
        Vec[] diamond = Shapes.Footprint(S(300, 1, 300, 1), 0, 600, 600, Direction.NE);
        Same(V(300, 0), diamond[2], "sommet ouest du losange");
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, diamond, "coin/arête"));

        // Deux emprises diagonales de centres dans ℚ(√2)² : coin/coin et arête/arête (repère O1 diagonal).
        Vec[] d0 = Shapes.Footprint(0, 0, 600, 600, Direction.NE);
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(d0, Shapes.Footprint(S(0, 1, 600, 1), 0, 600, 600, Direction.NE), "diagonales coin/coin", true));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(d0, Shapes.Footprint(S(0, 1, 300, 1), S(0, 1, 300, 1), 600, 600, Direction.SW), "diagonales arête/arête", true));
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(d0, Shapes.Footprint(S(-1, 1, 300, 1), S(0, 1, 300, 1), 600, 600, Direction.NE), "diagonales chevauchement", true));
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(d0, Shapes.Footprint(S(1, 1, 300, 1), S(0, 1, 300, 1), 600, 600, Direction.NE), "diagonales séparées", true));
    }

    [Fact]
    public void RectangleAgainstWallBlockedCellAndBorder()
    {
        Vec[] k = Shapes.Footprint(0, 0, 600, 600, Direction.E);
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Box(300, -750, 400, 750), "mur de 100 mm en contact", false));
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(k, Shapes.Box(299, -750, 300, 750), "mur de 1 mm chevauchant", false));
        Assert.Equal(StaticRelation.Separated, KernelCheck.Static(k, Shapes.Box(750, -750, 2250, 750), "case bloquée voisine", false));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, Shapes.Box(-5000, -5000, 5000, -300), "bord nord", false));

        // Emprise diagonale plus grande que la case contre un mur ; 3000×1 débordant sur deux cases.
        Assert.Equal(StaticRelation.Overlap, KernelCheck.Static(Shapes.Footprint(0, 0, 2120, 2120, Direction.NE), Shapes.Box(700, -750, 800, 750), "2120×2120 NE contre mur"));
        Assert.Equal(StaticRelation.Contact, KernelCheck.Static(Shapes.Footprint(0, 0, 3000, 1, Direction.N), Shapes.Box(1500, -750, 1600, 750), "3000×1 contre mur", false));
    }

    [Fact]
    public void EightByEightOrientations_KernelAgreesWithOracles()
    {
        // Rectangle contre rectangle, 64 paires d'orientations, à quelques décalages (dont des contacts alignés).
        Vec[] offsets = [V(1500, 0), V(1500, 1500), V(0, 1000), V(850, 0), V(0, 0)];
        int[] counts = new int[3];
        foreach (Direction hk in Enum.GetValues<Direction>())
        {
            foreach (Direction hq in Enum.GetValues<Direction>())
            {
                foreach (Vec offset in offsets)
                {
                    Vec[] k = Shapes.Footprint(0, 0, 600, 800, hk);
                    Vec[] q = Shapes.Footprint(offset.X, offset.Y, 1100, 1000, hq);
                    bool? frame = ExactOracles.IsAligned(hk) == ExactOracles.IsAligned(hq) ? !ExactOracles.IsAligned(hk) : null;
                    counts[(int)KernelCheck.Static(k, q, $"{hk}/{hq}", frame)]++;
                }
            }
        }

        Assert.True(counts[0] > 0 && counts[1] > 0 && counts[2] > 0, $"séparés {counts[0]}, contacts {counts[1]}, chevauchements {counts[2]}");
    }

    [Fact]
    public void D3_HalfTurnGivesTheSamePolygonAndTheSameRelation()
    {
        Vec[] q = Shapes.Box(300, -2000, 2000, -400);
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            Vec[] k = Shapes.Footprint(0, 0, 600, 800, heading);
            Vec[] turned = Shapes.Footprint(0, 0, 600, 800, ExactOracles.Turn(heading, 4));
            for (int corner = 0; corner < 4; corner++)
            {
                Same(k[corner], turned[(corner + 2) % 4], $"{heading} coin {corner}");
            }

            Assert.Equal(KernelCheck.Static(k, q, $"{heading}"), KernelCheck.Static(turned, q, $"{heading} + 180°"));
        }
    }

    [Fact]
    public void NonSymmetricPolygons_StaticEnumeration_KernelAgreesWithO2InBothOrders()
    {
        // MI-1 : polygones convexes non centralement symétriques (triangles, pentagones, deux sens de parcours,
        // toutes les permutations circulaires, sommets dans ℚ(√2)), mobile et Q tous deux non symétriques.
        var clock = Stopwatch.StartNew();
        List<(Vec[] Vertices, string Label)> variants = Shapes.NonSymmetricVariants();
        Vec[] offsets = [V(400, 100), V(650, -50), V(-300, 500), V(S(200, 1, 100, 1), 350), V(550, 450)];
        int[] counts = new int[3];
        for (int i = 0; i < variants.Count; i++)
        {
            for (int j = 0; j < variants.Count; j++)
            {
                Vec[] q = ExactOracles.Translate(variants[j].Vertices, offsets[(i + j) % offsets.Length]);
                counts[(int)KernelCheck.Static(variants[i].Vertices, q, $"K {variants[i].Label}, Q {variants[j].Label}")]++;
            }
        }

        // Contacts sommet/sommet : Q = 2p − K (symétrie centrale de K par son sommet p) ne touche K qu'en p.
        int reflected = 0;
        foreach ((Vec[] k, string label) in variants)
        {
            foreach (Vec vertex in k)
            {
                Vec[] q = k.Select(x => vertex + vertex - x).ToArray();
                Assert.Equal(StaticRelation.Contact, KernelCheck.Static(k, q, $"K {label}, Q = 2p − K en ({vertex.X}, {vertex.Y})"));
                reflected++;
            }
        }

        output.WriteLine($"Polygones non symétriques, statique : {variants.Count} variantes, {variants.Count * variants.Count} paires "
            + $"(séparées {counts[0]}, contacts {counts[1]}, chevauchements {counts[2]}) et {reflected} contacts par symétrie, "
            + $"{clock.Elapsed.TotalSeconds:F1} s.");
        Assert.True(counts[0] > 0 && counts[2] > 0 && reflected > 0);
    }
}
