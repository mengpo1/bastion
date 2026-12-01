using System.Collections.Concurrent;
using System.Diagnostics;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Critère C5 : parité du booléen « chevauchement » du noyau avec <c>Collision.ConvexOverlapsBox</c> (statique,
/// enveloppe de translation) et avec la composition par huitièmes de <c>ConvexOverlapsBox</c> et de
/// <c>SectorOverlapsBox</c> (rotations de 45° à 180° dans les sens légaux), sur 8 caps du mobile × pavés alignés
/// (cases bloquées, murs de 1, 100 et 3001 mm, occupants N/S ou E/W représentés par des pavés).
/// CONTRÔLE DE NON-RÉGRESSION SEULEMENT : il ne remplace aucun oracle indépendant (C9).
/// </summary>
/// <remarks>
/// Domaine complet du critère C5 (aucune réduction) : 6 gabarits × 8 caps = 48 mobiles ; pavés aux décalages
/// de −2 à 2 cases (W = 1500) : 9 pavés par case (case bloquée, 3 murs × 2 arêtes, occupant du gabarit du mobile
/// au cap N et au cap E), soit 225 pavés. Statique : 10 800 paires ; translation (4 directions) : 43 200 ;
/// rotation (8 rotations légales par cap) : 86 400 rotations.
/// </remarks>
public class CollisionParityTests(ITestOutputHelper output)
{
    private const long Cell = 1500;

    private static readonly (long Width, long Depth)[] Templates = [(600, 600), (1400, 200), (200, 1400), (1600, 1600), (600, 800), (1100, 1000)];

    private sealed class Mobile((long Width, long Depth) template, Direction heading)
    {
        public Direction Heading { get; } = heading;

        public Rational HalfWidth { get; } = Rational.Of(template.Width, 2);

        public Rational HalfDepth { get; } = Rational.Of(template.Depth, 2);

        public (long Width, long Depth) Template { get; } = template;

        public Vec[] Corners { get; } = Shapes.Footprint(0, 0, template.Width, template.Depth, heading);

        public string Label => $"{Template.Width}×{Template.Depth} {Heading}";
    }

    private static IEnumerable<Mobile> Mobiles() =>
        Templates.SelectMany(t => Enum.GetValues<Direction>().Select(h => new Mobile(t, h)));

    /// <summary>Pavés d'obstacle des cases de décalage −range..range, pour un mobile de gabarit donné.</summary>
    private static List<(Box Box, string Label)> Boxes((long Width, long Depth) occupant, int range)
    {
        var boxes = new List<(Box, string)>();
        Rational half = Rational.Of(Cell, 2);
        for (int dx = -range; dx <= range; dx++)
        {
            for (int dy = -range; dy <= range; dy++)
            {
                Rational x = dx * Cell;
                Rational y = dy * Cell;
                boxes.Add((new Box(x - half, y - half, x + half, y + half), $"case bloquée ({dx}, {dy})"));
                foreach (long thickness in new long[] { 1, 100, 3001 })
                {
                    Rational t = Rational.Of(thickness, 2);
                    boxes.Add((new Box(x + half - t, y - half, x + half + t, y + half), $"mur est {thickness} ({dx}, {dy})"));
                    boxes.Add((new Box(x - half, y + half - t, x + half, y + half + t), $"mur sud {thickness} ({dx}, {dy})"));
                }

                Rational w = Rational.Of(occupant.Width, 2);
                Rational d = Rational.Of(occupant.Depth, 2);
                boxes.Add((new Box(x - w, y - d, x + w, y + d), $"occupant N/S ({dx}, {dy})"));
                boxes.Add((new Box(x - d, y - w, x + d, y + w), $"occupant E/W ({dx}, {dy})"));
            }
        }

        return boxes;
    }

    /// <summary>Normales de l'emprise orientée transmises à <c>Collision</c> : face et droite (comme StepGeometry).</summary>
    private static Vec[] Axes(Direction heading)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)heading);
        return [ExactOracles.Rotate(V(0, -1), cos, sin), ExactOracles.Rotate(V(1, 0), cos, sin)];
    }

    private static Vec[] BoxPolygonVertices(Box box) => Shapes.Box(box.MinX, box.MinY, box.MaxX, box.MaxY);

    private static void Report(ConcurrentQueue<string> failures, string what) =>
        Assert.True(failures.IsEmpty, $"{what} : {failures.Count} divergence(s). " + string.Join(" | ", failures.Take(5)));

    [Fact]
    public void Static_KernelOverlapMatchesConvexOverlapsBox()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long pairs = 0;
        long overlaps = 0;
        Parallel.ForEach(Mobiles(), k =>
        {
            ConvexPolygon polygon = KernelCheck.Polygon(k.Corners);
            foreach ((Box box, string label) in Boxes(k.Template, 2))
            {
                bool kernel = ContactGeometry.Classify(polygon, ConvexPolygon.FromBox(box)) == StaticRelation.Overlap;
                bool existing = Collision.ConvexOverlapsBox(k.Corners, Axes(k.Heading), box);
                if (kernel != existing)
                {
                    failures.Enqueue($"{k.Label}, {label} : noyau {kernel}, Collision {existing}");
                }

                Interlocked.Increment(ref pairs);
                if (kernel)
                {
                    Interlocked.Increment(ref overlaps);
                }
            }
        });

        output.WriteLine($"C5 statique : {pairs} paires, {overlaps} chevauchements, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C5 statique");
        Assert.Equal(10_800, pairs);
    }

    [Fact]
    public void Translation_KernelOverlapsMatchesHullOverlap()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long translations = 0;
        long overlaps = 0;
        Vec[] displacements = [V(Cell, 0), V(-Cell, 0), V(0, Cell), V(0, -Cell)];
        Parallel.ForEach(Mobiles(), k =>
        {
            ConvexPolygon polygon = KernelCheck.Polygon(k.Corners);
            foreach ((Box box, string label) in Boxes(k.Template, 2))
            {
                ConvexPolygon boxPolygon = ConvexPolygon.FromBox(box);
                foreach (Vec v in displacements)
                {
                    bool kernel = ContactGeometry.Translate(polygon, v, boxPolygon).Overlaps;
                    Vec[] hull = [.. k.Corners, .. ExactOracles.Translate(k.Corners, v)];
                    bool existing = Collision.ConvexOverlapsBox(hull, Axes(k.Heading), box);
                    if (kernel != existing)
                    {
                        failures.Enqueue($"{k.Label}, {label}, v = ({v.X}, {v.Y}) : noyau {kernel}, Collision {existing}");
                    }

                    Interlocked.Increment(ref translations);
                    if (kernel)
                    {
                        Interlocked.Increment(ref overlaps);
                    }
                }
            }
        });

        output.WriteLine($"C5 translation : {translations} translations, {overlaps} chevauchements, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C5 translation");
        Assert.Equal(43_200, translations);
    }

    [Fact]
    public void Rotation_KernelOverlapsMatchesEighthByEighthComposition()
    {
        var clock = Stopwatch.StartNew();
        var failures = new ConcurrentQueue<string>();
        long rotations = 0;
        long overlaps = 0;
        Parallel.ForEach(Mobiles(), k =>
        {
            var start = new Footprint(V(0, 0), k.HalfWidth, k.HalfDepth, k.Heading);
            Rational radiusSquared = k.HalfWidth * k.HalfWidth + k.HalfDepth * k.HalfDepth;

            // Rotations légales : 1 à 3 huitièmes dans le sens le plus court, demi-tour dans les deux sens.
            (int Sigma, int Eighths)[] legal = [(1, 1), (-1, 1), (1, 2), (-1, 2), (1, 3), (-1, 3), (1, 4), (-1, 4)];
            foreach ((Box box, string label) in Boxes(k.Template, 2))
            {
                ConvexPolygon boxPolygon = ConvexPolygon.FromBox(box);
                foreach ((int sigma, int eighths) in legal)
                {
                    Direction end = ExactOracles.Turn(k.Heading, sigma * eighths);
                    bool kernel = ContactGeometry.RotationOverlaps(start, end, KernelCheck.Sense(sigma), boxPolygon);
                    bool existing = false;
                    for (int step = 1; step <= eighths && !existing; step++)
                    {
                        Direction from = ExactOracles.Turn(k.Heading, sigma * (step - 1));
                        Direction to = ExactOracles.Turn(k.Heading, sigma * step);
                        Vec[] fromOffsets = ExactOracles.CornerOffsets(k.HalfWidth, k.HalfDepth, from);
                        Vec[] toOffsets = ExactOracles.CornerOffsets(k.HalfWidth, k.HalfDepth, to);
                        existing = Collision.ConvexOverlapsBox(fromOffsets, Axes(from), box)
                            || Collision.ConvexOverlapsBox(toOffsets, Axes(to), box)
                            || Enumerable.Range(0, 4).Any(j => Collision.SectorOverlapsBox(V(0, 0), fromOffsets[j], toOffsets[j], radiusSquared, box));
                    }

                    if (kernel != existing)
                    {
                        failures.Enqueue($"{k.Label}, {label}, σ = {sigma}, k = {eighths} : noyau {kernel}, Collision {existing}");
                    }

                    Interlocked.Increment(ref rotations);
                    if (kernel)
                    {
                        Interlocked.Increment(ref overlaps);
                    }
                }
            }
        });

        output.WriteLine($"C5 rotation : {rotations} rotations, {overlaps} chevauchements, {clock.Elapsed.TotalSeconds:F1} s.");
        Report(failures, "C5 rotation");
        Assert.Equal(86_400, rotations);
    }

    [Fact]
    public void ParityIsNotAnOracle_KnownDivergenceOfTheExistingSectorRoutineOnContact()
    {
        // D-8 a : le Q de [500, 2500] × [−300, 300] n'est jamais chevauché ; la parité porte sur ce booléen.
        // Les contacts (deux angles intérieurs) ne relèvent que des oracles O5 à O7, jamais de Collision.
        var start = new Footprint(V(0, 0), 300, 400, Direction.N);
        Box box = new(500, -300, 2500, 300);
        Assert.False(ContactGeometry.RotationOverlaps(start, Direction.S, RotationSense.Clockwise, ConvexPolygon.FromBox(box)));
        Assert.False(Collision.SectorOverlapsBox(V(0, 0), V(300, -400), V(S(0, 1, 350, 1), S(0, 1, -50, 1)), 250000, box));
        Assert.Equal(2, ContactGeometry.RotationContacts(start, Direction.S, RotationSense.Clockwise, KernelCheck.Polygon(BoxPolygonVertices(box))).Angles.Count);
    }
}
