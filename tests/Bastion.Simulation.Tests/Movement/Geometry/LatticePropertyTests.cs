using System.Collections.Concurrent;
using System.Diagnostics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Critère C7 : lemme L, C1 et C3 (a)(b) sur des énumérations finies (W ∈ {2, 4, 1500}, gabarits dont 1×1,
/// 3000×1 et 2120×2120, 8 × 8 orientations, décalages de −3 à 3 cases), avec confrontation de chaque
/// configuration à un oracle indépendant (C9 : O1 pour les paires de même type, O2 ou O3 sinon).
/// TOUT ÉCHEC EST UNE CONDITION D'ARRÊT (§11 C7, §12) : ni le test ni le code ne se retouchent ; les données
/// exactes du cas sont dans le message.
/// </summary>
/// <remarks>
/// Taille calibrée pour la CI (consignée au rapport et écrite dans la sortie du test) :
/// lemme L, 3 × 5 × 5 × 64 × 49 = 235 200 paires statiques ; C1, 3 × 3 × 3 × 64 × 49 = 84 672 translations
/// de vecteur (W, 0) (les vecteurs (0, W), (−W, 0) et (0, −W) s'en déduisent par les rotations de 90°, qui
/// conservent l'énumération et sont contrôlées par NV-5 (c)) ; C3 (a), 3 × 4 × 5 × 347 = 20 820 paires ;
/// C3 (b), 3 × 4 × 3 × 347 × 4 = 49 968 translations dans les quatre directions.
/// </remarks>
public class LatticePropertyTests(ITestOutputHelper output)
{
    private static readonly long[] CellWidths = [2, 4, 1500];

    private static readonly (long Width, long Depth)[] LemmaTemplates = [(1, 1), (3000, 1), (2120, 2120), (600, 800), (1100, 1000)];

    private static readonly (long Width, long Depth)[] TranslationTemplates = [(1, 1), (3000, 1), (2120, 2120)];

    private static readonly Direction[] Diagonals = [Direction.NE, Direction.SE, Direction.SW, Direction.NW];

    private sealed class Shape(Vec[] vertices, Direction heading, string label)
    {
        public Vec[] Vertices { get; } = vertices;

        public ConvexPolygon Polygon { get; } = KernelCheck.Polygon(vertices);

        public Direction Heading { get; } = heading;

        public bool Aligned { get; } = ExactOracles.IsAligned(heading);

        public string Label { get; } = label;
    }

    private static List<Shape> Units(long cellWidth, (long Width, long Depth)[] templates, int range)
    {
        var units = new List<Shape>();
        foreach ((long width, long depth) in templates)
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                for (int dx = -range; dx <= range; dx++)
                {
                    for (int dy = -range; dy <= range; dy++)
                    {
                        Vec[] vertices = Shapes.Footprint(dx * cellWidth, dy * cellWidth, width, depth, heading);
                        units.Add(new Shape(vertices, heading, $"{width}×{depth} {heading} en ({dx}, {dy})·W"));
                    }
                }
            }
        }

        return units;
    }

    private static bool SameInterval(OracleInterval oracle, ExactInterval kernel)
    {
        if (oracle.IsEmpty || kernel.IsEmpty)
        {
            return oracle.IsEmpty && kernel.IsEmpty;
        }

        return oracle.LowerIncluded == kernel.LowerIncluded
            && oracle.UpperIncluded == kernel.UpperIncluded
            && oracle.Lower.CompareTo(kernel.Lower) == 0
            && oracle.Upper.CompareTo(kernel.Upper) == 0;
    }

    private static void Report(ConcurrentQueue<string> failures, string what)
    {
        Assert.True(failures.IsEmpty, $"ARRÊT {what} : {failures.Count} échec(s). " + string.Join(" | ", failures.Take(5)));
    }

    [Fact]
    public void LemmaL_ContactWithoutOverlapAtRest_OnlyBetweenAlignedFootprints()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long pairs = 0;
        long contacts = 0;
        long overlaps = 0;
        foreach (long cellWidth in CellWidths)
        {
            List<Shape> others = Units(cellWidth, LemmaTemplates, 3);
            List<Shape> movers = Units(cellWidth, LemmaTemplates, 0);
            Parallel.ForEach(movers, k =>
            {
                long localContacts = 0;
                long localOverlaps = 0;
                foreach (Shape q in others)
                {
                    StaticRelation kernel = ContactGeometry.Classify(k.Polygon, q.Polygon);
                    OracleRelation oracle = k.Aligned == q.Aligned
                        ? ExactOracles.AlignedFrameRelation(k.Vertices, q.Vertices, !k.Aligned)
                        : ExactOracles.ClipRelation(k.Vertices, q.Vertices);
                    if (kernel != ToKernel(oracle))
                    {
                        failures.Enqueue($"W = {cellWidth}, K {k.Label}, Q {q.Label} : noyau {kernel}, oracle {oracle}");
                    }

                    if (oracle == OracleRelation.Contact)
                    {
                        localContacts++;
                        if (!(k.Aligned && q.Aligned))
                        {
                            failures.Enqueue($"lemme L, W = {cellWidth}, K {k.Label}, Q {q.Label} : contact avec une emprise diagonale");
                        }
                    }
                    else if (oracle == OracleRelation.Overlap)
                    {
                        localOverlaps++;
                    }
                }

                Interlocked.Add(ref pairs, others.Count);
                Interlocked.Add(ref contacts, localContacts);
                Interlocked.Add(ref overlaps, localOverlaps);
            });
        }

        output.WriteLine($"Lemme L : {pairs} paires, {contacts} contacts (tous alignés), {overlaps} chevauchements, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "lemme L");
        Assert.Equal(235_200, pairs);
        Assert.True(contacts > 0, "énumération sans aucun contact : test vide.");
    }

    [Fact]
    public void C1_LatticeTranslationWithoutOverlap_DiagonalMeansNoIntersection_AlignedMeansContactAtZeroOrOne()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long translations = 0;
        long withoutOverlap = 0;
        long sliding = 0;
        long frontal = 0;
        foreach (long cellWidth in CellWidths)
        {
            List<Shape> others = Units(cellWidth, TranslationTemplates, 3);
            List<Shape> movers = Units(cellWidth, TranslationTemplates, 0);
            Vec displacement = V(cellWidth, 0);
            Parallel.ForEach(movers, k =>
            {
                long localFree = 0;
                long localSliding = 0;
                long localFrontal = 0;
                foreach (Shape q in others)
                {
                    TranslationContact r = ContactGeometry.Translate(k.Polygon, displacement, q.Polygon);
                    (OracleInterval closed, OracleInterval open) = k.Aligned == q.Aligned
                        ? ExactOracles.AlignedFrameTimes(k.Vertices, displacement, q.Vertices, !k.Aligned)
                        : ExactOracles.MinkowskiTimes(k.Vertices, displacement, q.Vertices);
                    string data = $"W = {cellWidth}, K {k.Label}, Q {q.Label}, v = (W, 0)";
                    if (!SameInterval(closed, r.IntersectionOnLine) || !SameInterval(open, r.OverlapOnLine))
                    {
                        failures.Enqueue($"{data} : noyau T_∩ {r.IntersectionOnLine} T_o {r.OverlapOnLine}, oracle {closed} {open}");
                        continue;
                    }

                    if (r.Overlaps)
                    {
                        continue;
                    }

                    localFree++;
                    if (!(k.Aligned && q.Aligned))
                    {
                        if (!r.Intersection.IsEmpty)
                        {
                            failures.Enqueue($"C1 {data} : emprise diagonale, T_∩ ∩ [0, 1] = {r.Intersection}");
                        }

                        continue;
                    }

                    if (r.Contact.Shape != ContactTimesShape.Empty && !r.Contact.Contains(0) && !r.Contact.Contains(1))
                    {
                        failures.Enqueue($"C1 {data} : T_c = {r.Contact} ne contient ni 0 ni 1");
                    }

                    if (r.OverlapOnLine.IsEmpty && !r.IntersectionOnLine.IsEmpty)
                    {
                        // Glissement : T_∩ = [m − e/W, m + e/W], m entier, e = somme des demi-étendues selon v.
                        localSliding++;
                        Surd middle = (r.IntersectionOnLine.Lower + r.IntersectionOnLine.Upper) * F(1, 2);
                        Surd halfLength = (r.IntersectionOnLine.Upper - r.IntersectionOnLine.Lower) * F(1, 2);
                        (Surd kMin, Surd kMax) = Shapes.Project(k.Vertices, V(1, 0));
                        (Surd qMin, Surd qMax) = Shapes.Project(q.Vertices, V(1, 0));
                        Surd e = (kMax - kMin + qMax - qMin) * F(1, 2);
                        bool integerMiddle = middle.B.Sign == 0 && middle.A.Denominator.IsOne;
                        if (!integerMiddle || (halfLength * cellWidth).CompareTo(e) != 0)
                        {
                            failures.Enqueue($"C1 {data} : glissement T_∩ = {r.IntersectionOnLine} n'est pas [m − e/W, m + e/W]");
                        }
                    }
                    else if (!r.OverlapOnLine.IsEmpty && r.Contact.Shape != ContactTimesShape.Empty)
                    {
                        // Contact frontal : T_c = {0} ou {1}.
                        localFrontal++;
                        bool single = r.Contact.Shape == ContactTimesShape.SinglePoint;
                        if (!single || (r.Contact.First.Sign != 0 && r.Contact.First.CompareTo(1) != 0))
                        {
                            failures.Enqueue($"C1 {data} : contact frontal T_c = {r.Contact}");
                        }
                    }
                }

                Interlocked.Add(ref translations, others.Count);
                Interlocked.Add(ref withoutOverlap, localFree);
                Interlocked.Add(ref sliding, localSliding);
                Interlocked.Add(ref frontal, localFrontal);
            });
        }

        output.WriteLine($"C1 : {translations} translations, {withoutOverlap} sans chevauchement, {sliding} glissements, {frontal} contacts frontaux, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C1");
        Assert.Equal(84_672, translations);
        Assert.True(sliding > 0 && frontal > 0, "énumération sans glissement ou sans contact frontal : test vide.");
    }

    /// <summary>Pavés alignés rationnels : cases, murs de 1, 100 et 3001 mm (arêtes est et sud), quatre bords.</summary>
    private static List<Shape> RationalBoxes(long cellWidth)
    {
        var boxes = new List<Shape>();
        Rational half = Rational.Of(cellWidth, 2);
        for (int dx = -3; dx <= 3; dx++)
        {
            for (int dy = -3; dy <= 3; dy++)
            {
                Rational x = dx * cellWidth;
                Rational y = dy * cellWidth;
                boxes.Add(new Shape(Shapes.Box(x - half, y - half, x + half, y + half), Direction.N, $"case ({dx}, {dy})"));
                foreach (long thickness in new long[] { 1, 100, 3001 })
                {
                    Rational t = Rational.Of(thickness, 2);
                    boxes.Add(new Shape(Shapes.Box(x + half - t, y - half, x + half + t, y + half), Direction.N, $"mur est {thickness} ({dx}, {dy})"));
                    boxes.Add(new Shape(Shapes.Box(x - half, y + half - t, x + half, y + half + t), Direction.N, $"mur sud {thickness} ({dx}, {dy})"));
                }
            }
        }

        Rational edge = 3 * cellWidth + half;
        Rational margin = 10 * cellWidth + 4000;
        boxes.Add(new Shape(Shapes.Box(-edge - margin, -edge - margin, -edge, edge + margin), Direction.N, "bord ouest"));
        boxes.Add(new Shape(Shapes.Box(edge, -edge - margin, edge + margin, edge + margin), Direction.N, "bord est"));
        boxes.Add(new Shape(Shapes.Box(-edge - margin, -edge - margin, edge + margin, -edge), Direction.N, "bord nord"));
        boxes.Add(new Shape(Shapes.Box(-edge - margin, edge, edge + margin, edge + margin), Direction.N, "bord sud"));
        return boxes;
    }

    [Fact]
    public void C3a_DiagonalFootprintNeverInContactWithoutOverlapWithARationalAlignedBox()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long pairs = 0;
        long overlaps = 0;
        foreach (long cellWidth in CellWidths)
        {
            List<Shape> boxes = RationalBoxes(cellWidth);
            var movers = LemmaTemplates.SelectMany(t => Diagonals.Select(h => new Shape(Shapes.Footprint(0, 0, t.Width, t.Depth, h), h, $"{t.Width}×{t.Depth} {h}"))).ToList();
            Parallel.ForEach(movers, k =>
            {
                long localOverlaps = 0;
                foreach (Shape box in boxes)
                {
                    StaticRelation kernel = ContactGeometry.Classify(k.Polygon, box.Polygon);
                    OracleRelation oracle = ExactOracles.ClipRelation(k.Vertices, box.Vertices);
                    if (kernel != ToKernel(oracle))
                    {
                        failures.Enqueue($"W = {cellWidth}, K {k.Label}, {box.Label} : noyau {kernel}, O2 {oracle}");
                    }

                    if (oracle == OracleRelation.Contact)
                    {
                        failures.Enqueue($"C3 (a), W = {cellWidth}, K {k.Label}, {box.Label} : contact sans chevauchement");
                    }

                    localOverlaps += oracle == OracleRelation.Overlap ? 1 : 0;
                }

                Interlocked.Add(ref pairs, boxes.Count);
                Interlocked.Add(ref overlaps, localOverlaps);
            });
        }

        output.WriteLine($"C3 (a) : {pairs} paires, {overlaps} chevauchements, aucun contact, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C3 (a)");
        Assert.Equal(20_820, pairs);
    }

    [Fact]
    public void C3b_DiagonalFootprintTranslationWithoutOverlap_HasNoIntersection()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long translations = 0;
        long free = 0;
        long overlapping = 0;
        foreach (long cellWidth in CellWidths)
        {
            List<Shape> boxes = RationalBoxes(cellWidth);
            Vec[] displacements = [V(cellWidth, 0), V(-cellWidth, 0), V(0, cellWidth), V(0, -cellWidth)];
            var movers = TranslationTemplates.SelectMany(t => Diagonals.Select(h => new Shape(Shapes.Footprint(0, 0, t.Width, t.Depth, h), h, $"{t.Width}×{t.Depth} {h}"))).ToList();
            var jobs = movers.SelectMany(k => displacements.Select(v => (K: k, V: v))).ToList();
            Parallel.ForEach(jobs, job =>
            {
                long localFree = 0;
                long localOverlapping = 0;
                foreach (Shape box in boxes)
                {
                    TranslationContact r = ContactGeometry.Translate(job.K.Polygon, job.V, box.Polygon);
                    (OracleInterval closed, OracleInterval open) = ExactOracles.MinkowskiTimes(job.K.Vertices, job.V, box.Vertices);
                    string data = $"W = {cellWidth}, K {job.K.Label}, {box.Label}, v = ({job.V.X}, {job.V.Y})";
                    if (!SameInterval(closed, r.IntersectionOnLine) || !SameInterval(open, r.OverlapOnLine))
                    {
                        failures.Enqueue($"{data} : noyau T_∩ {r.IntersectionOnLine} T_o {r.OverlapOnLine}, O3 {closed} {open}");
                        continue;
                    }

                    if (r.Overlaps)
                    {
                        localOverlapping++;
                        continue;
                    }

                    localFree++;
                    if (!r.Intersection.IsEmpty)
                    {
                        failures.Enqueue($"C3 (b) {data} : T_o ∩ [0, 1] = ∅ mais T_∩ ∩ [0, 1] = {r.Intersection}");
                    }
                }

                Interlocked.Add(ref translations, boxes.Count);
                Interlocked.Add(ref free, localFree);
                Interlocked.Add(ref overlapping, localOverlapping);
            });
        }

        output.WriteLine($"C3 (b) : {translations} translations, {free} sans chevauchement, {overlapping} avec chevauchement, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C3 (b)");
        Assert.Equal(49_968, translations);
        Assert.True(free > 0 && overlapping > 0);
    }

    [Fact]
    public void R1_CounterTest_C3WithoutItsHypothesisFails()
    {
        // R-1 : emprise diagonale centrée dans ℚ², pavé aligné rationnel, translation (W, 0) ; T_o ∩ [0, 1] ≠ ∅.
        Vec[] k = Shapes.Footprint(0, 1500, 1000, 1000, Direction.SE);
        Vec[] wall = Shapes.Box(750, 700, 2250, 800);
        TranslationContact r = KernelCheck.Translation(k, V(1500, 0), wall, "R-1 contre-test");
        Assert.True(r.Overlaps, "R-1 sort de l'hypothèse de C3 (b) : T_o ∩ [0, 1] ≠ ∅.");

        // La conclusion de C3 (b), « T_∩ ∩ [0, 1] = ∅ », est fausse sans l'hypothèse : le prédicat du test échoue.
        bool conclusionOfC3b = r.Intersection.IsEmpty;
        Assert.False(conclusionOfC3b);

        // C3 (c) : T_c ∩ [0, 1] peut être non vide.
        SinglePoint(r.Contact, S(29, 30, -1, 3), "R-1 T_c");
    }
}
