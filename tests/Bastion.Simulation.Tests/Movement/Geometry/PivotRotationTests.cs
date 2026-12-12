using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Extension LOT-1T du noyau CT-08 : pivot décalé de d le long de la face, strictement intérieur (|d| &lt; b), un rayon
/// R_j par coin. Construction (valeurs exactes), non-régression à d = 0, chevauchement (D-2 étendu), réunion fermée par
/// coin et NV-4, contacts (P-CE1 étendu). Chaque attendu vient des oracles de <see cref="PivotOracles"/> ou d'un calcul
/// exact écrit ici ; aucun ne vient du noyau.
/// </summary>
/// <remarks>
/// Repère : x vers l'est, y vers le sud ; θ > 0 horaire à l'écran. Gabarit couché : a = 300, b = 900, d = 750, pivot (la
/// tête) à l'origine ; au cap N, o₀ = (300, −150), o₁ = (300, 1 650), o₂ = (−300, 1 650), o₃ = (−300, −150), d'où
/// R_avant² = 112 500 (rangs 0 et 3) et R_arrière² = 2 812 500 (rangs 1 et 2).
/// </remarks>
public class PivotRotationTests(ITestOutputHelper output)
{
    private static readonly Vec Origin = V(0, 0);

    private static PivotRotation Lying(Direction start, Direction end, RotationSense sense) =>
        PivotRotation.Between(Origin, 300, 900, 750, start, end, sense);

    private static PivotRotation Template(Rational a, Rational b, Rational d, Direction start, Direction end, RotationSense sense) =>
        PivotRotation.Between(Origin, a, b, d, start, end, sense);

    private static OracleContact Vertex(Surd cos, Surd sin, int corner, Vec point) => new(cos, sin, OracleContactKind.CornerOnVertex, corner, point);

    private static OracleContact Edge(Surd cos, Surd sin, int corner, Vec point) => new(cos, sin, OracleContactKind.CornerOnEdge, corner, point);

    private static OracleContact Start() => new(1, 0, OracleContactKind.StartPose, null, null);

    private static OracleContact End(Surd cos, Surd sin) => new(cos, sin, OracleContactKind.EndPose, null, null);

    // ------------------------------------------------------------------------------------------------
    // 1. Construction
    // ------------------------------------------------------------------------------------------------

    /// <summary>Emprises de construction : centre, a, b, d (dont d proche de ±b, d négatif, centre irrationnel).</summary>
    private static readonly (Vec Center, Rational A, Rational B, Rational D)[] ConstructionCases =
    [
        (V(0, 0), 300, 900, 750),
        (V(0, 0), 300, 900, -750),
        (V(7, -3), Half(601), Half(1801), Rational.Of(-1499, 2)),
        (V(S(1, 3, 250, 1), F(-2, 7)), 500, 200, Rational.Of(1, 7)),
        (V(-4500, 3000), 300, 400, 399),
        (V(1500, 1500), 300, 400, Rational.Of(-3999, 10)),
    ];

    [Fact]
    public void Construction_EightHeadings_PivotCornerOffsetsAndRadiiMatchTheOracle()
    {
        (Surd cos45, Surd sin45) = ExactOracles.EighthTurns(1);
        foreach ((Vec center, Rational a, Rational b, Rational d) in ConstructionCases)
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                string what = $"centre ({center.X}, {center.Y}), a = {a}, b = {b}, d = {d}, cap {heading}";

                // Oracle : pivot = centre + d·face, calculé ici ; puis rotation de ce pivot.
                Vec pivot = center + PivotOracles.Face(heading) * d;
                var rotation = new PivotRotation(pivot, a, b, d, heading, 1, 1);
                Same(center, rotation.Center, $"{what} : oracle, centre = pivot − d·face");

                var footprint = new Footprint(center, a, b, heading, d);
                Footprint around = Footprint.AroundPivot(pivot, a, b, heading, d);
                PivotKernelCheck.SameFootprint(rotation, footprint, $"{what} (constructeur)");
                PivotKernelCheck.SameFootprint(rotation, around, $"{what} (AroundPivot)");

                // Formule du contrat, confrontée aux carrés MESURÉS par l'oracle et à ceux du noyau.
                Rational front = a * a + (b - d) * (b - d);
                Rational rear = a * a + (b + d) * (b + d);
                for (int corner = 0; corner < 4; corner++)
                {
                    Rational expected = corner is 0 or 3 ? front : rear;
                    Assert.True(rotation.RadiiSquared[corner].CompareTo(expected) == 0, $"{what} : oracle R² du coin {corner}.");
                    Assert.True(footprint.PivotRadiiSquared[corner].CompareTo(expected) == 0, $"{what} : noyau R² du coin {corner}.");
                    Same(footprint.Center + footprint.CornerOffsets[corner], footprint.Pivot + footprint.PivotCornerOffsets[corner], $"{what} : même coin {corner} depuis le centre et depuis le pivot");
                    Same(rotation.PoseAtHeading(heading)[corner], rotation.Pose(1, 0)[corner], $"{what} : oracle, pose initiale {corner}");
                }

                // Rotation rigide autour du pivot : la pose de même pivot au cap suivant est R₄₅ de celle-ci, rang pour rang.
                Footprint next = Footprint.AroundPivot(pivot, a, b, ExactOracles.Turn(heading, 1), d);
                Same(pivot, next.Pivot, $"{what} : pivot conservé");
                for (int corner = 0; corner < 4; corner++)
                {
                    Same(ExactOracles.Rotate(footprint.PivotCornerOffsets[corner], cos45, sin45), next.PivotCornerOffsets[corner], $"{what} : R₄₅ o_{corner}");
                    Same(rotation.Pose(rotation.EndCos, rotation.EndSin)[corner], rotation.PoseAtHeading(rotation.EndHeading)[corner], $"{what} : oracle, pose finale {corner}");
                }
            }
        }
    }

    [Fact]
    public void Construction_LyingTemplate_ExactPivotCentreOffsetsAndRadii()
    {
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            Footprint lying = Footprint.AroundPivot(Origin, 300, 900, heading, 750);
            Same(Origin, lying.Pivot, $"{heading} : pivot");
            Same(PivotOracles.Face(heading) * -750, lying.Center, $"{heading} : centre 750 mm derrière la tête");
            Assert.True(lying.PivotOffset.CompareTo(750) == 0, $"{heading} : PivotOffset");
            Assert.True(lying.RadiusSquared.CompareTo(900_000) == 0, $"{heading} : RadiusSquared = a² + b² inchangé");
            Rational[] radii = [112_500, 2_812_500, 2_812_500, 112_500];
            for (int corner = 0; corner < 4; corner++)
            {
                Assert.True(lying.PivotRadiiSquared[corner].CompareTo(radii[corner]) == 0, $"{heading} : R² du coin {corner} = {lying.PivotRadiiSquared[corner]}.");
            }
        }

        // Valeurs explicites au cap N et au cap NE (R₄₅ (x, y) = ((x − y)√2/2, (x + y)√2/2)).
        Footprint north = Footprint.AroundPivot(Origin, 300, 900, Direction.N, 750);
        Same(V(0, 750), north.Center, "N : centre");
        Vec[] northOffsets = [V(300, -150), V(300, 1650), V(-300, 1650), V(-300, -150)];
        Vec[] northCorners = [V(300, -150), V(300, 1650), V(-300, 1650), V(-300, -150)];
        Footprint northEast = Footprint.AroundPivot(Origin, 300, 900, Direction.NE, 750);
        Same(V(S(0, 1, -375, 1), S(0, 1, 375, 1)), northEast.Center, "NE : centre");
        Vec[] northEastOffsets =
        [
            V(S(0, 1, 225, 1), S(0, 1, 75, 1)),
            V(S(0, 1, -675, 1), S(0, 1, 975, 1)),
            V(S(0, 1, -975, 1), S(0, 1, 675, 1)),
            V(S(0, 1, -75, 1), S(0, 1, -225, 1)),
        ];
        for (int corner = 0; corner < 4; corner++)
        {
            Same(northOffsets[corner], north.PivotCornerOffsets[corner], $"N : o_{corner}");
            Same(northCorners[corner], north.ToPolygon().Vertices[corner], $"N : sommet {corner}");
            Same(northEastOffsets[corner], northEast.PivotCornerOffsets[corner], $"NE : o_{corner}");
        }

        // Centre (0, 750) donné au constructeur : même emprise.
        var fromCenter = new Footprint(V(0, 750), 300, 900, Direction.N, 750);
        Same(Origin, fromCenter.Pivot, "N : pivot depuis le centre");
    }

    [Fact]
    public void Construction_OffsetReachingTheHalfDepth_IsRefused_JustInsideIsAccepted()
    {
        Rational tiny = Rational.Of(1, 1_000_000);
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            foreach ((Rational a, Rational b) in new (Rational, Rational)[] { (300, 900), (300, 400), (Half(601), Half(1801)), (1, Rational.Of(1, 2)) })
            {
                Rational[] refused = [b, -b, b + tiny, -b - tiny, b + 1, -b - 1, 10 * b, -10 * b];
                foreach (Rational d in refused)
                {
                    Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(V(5, -5), a, b, heading, d));
                    Assert.Throws<ArgumentOutOfRangeException>(() => Footprint.AroundPivot(V(5, -5), a, b, heading, d));
                }

                foreach (Rational d in new[] { b - tiny, tiny - b, Rational.Zero, b / 2, -(b / 2) })
                {
                    var footprint = new Footprint(V(5, -5), a, b, heading, d);
                    Footprint around = Footprint.AroundPivot(V(5, -5), a, b, heading, d);
                    Same(V(5, -5) + PivotOracles.Face(heading) * d, footprint.Pivot, $"{heading}, b = {b}, d = {d} : pivot");
                    Same(V(5, -5) - PivotOracles.Face(heading) * d, around.Center, $"{heading}, b = {b}, d = {d} : centre depuis le pivot");
                    Rational front = a * a + (b - d) * (b - d);
                    Assert.True(footprint.PivotRadiiSquared[0].CompareTo(front) == 0 && footprint.PivotRadiiSquared[3].CompareTo(front) == 0, $"{heading}, d = {d} : R_avant²");
                }
            }
        }

        // Juste en deçà de b : le pivot est à 10⁻⁶ mm derrière la face avant, R_avant² = a² + 10⁻¹².
        var nearFront = new Footprint(Origin, 300, 900, Direction.N, 900 - tiny);
        Assert.True(nearFront.PivotRadiiSquared[0].CompareTo(90_000 + tiny * tiny) == 0, "R_avant² juste en deçà de b");
        Same(V(300, -tiny), nearFront.PivotCornerOffsets[0], "o₀ juste en deçà de b");
    }

    [Fact]
    public void Construction_OtherPreconditionsWithAnOffset_AreUnchanged()
    {
        foreach (Rational d in new[] { Rational.Zero, Rational.Of(1, 3) })
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, 0, 900, Direction.N, d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, -1, 900, Direction.N, d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, 300, 900, (Direction)8, d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, 300, 900, (Direction)(-1), d));
            Assert.Throws<ArgumentOutOfRangeException>(() => Footprint.AroundPivot(Origin, 0, 900, Direction.N, d));
            Assert.Throws<ArgumentOutOfRangeException>(() => Footprint.AroundPivot(Origin, 300, 900, (Direction)8, d));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, 300, 0, Direction.N, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(Origin, 300, -1, Direction.N, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Footprint.AroundPivot(Origin, 300, 0, Direction.N, 0));
    }

    [Fact]
    public void Construction_ZeroOffset_EqualsTheFourArgumentConstructorMemberByMember()
    {
        (Vec Center, Rational A, Rational B)[] cases =
        [
            (V(0, 0), 300, 400),
            (V(7, -3), Half(601), Half(801)),
            (V(S(1, 3, 250, 1), F(-2, 7)), 300, 900),
        ];
        foreach ((Vec center, Rational a, Rational b) in cases)
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                var four = new Footprint(center, a, b, heading);
                foreach ((Footprint other, string name) in new[]
                {
                    (new Footprint(center, a, b, heading, 0), "constructeur, d = 0"),
                    (Footprint.AroundPivot(center, a, b, heading, 0), "AroundPivot, d = 0"),
                })
                {
                    string what = $"{name}, centre ({center.X}, {center.Y}), cap {heading}";
                    Same(four.Center, other.Center, $"{what} : Center");
                    Same(four.Pivot, other.Pivot, $"{what} : Pivot");
                    Same(four.Center, other.Pivot, $"{what} : Pivot = Center");
                    Assert.True(other.PivotOffset.Sign == 0 && four.PivotOffset.Sign == 0, $"{what} : PivotOffset nul.");
                    Assert.True(four.HalfWidth.CompareTo(other.HalfWidth) == 0 && four.HalfDepth.CompareTo(other.HalfDepth) == 0, $"{what} : dimensions.");
                    Assert.True(four.Heading == other.Heading, $"{what} : cap.");
                    Assert.True(four.RadiusSquared.CompareTo(other.RadiusSquared) == 0, $"{what} : RadiusSquared.");
                    for (int corner = 0; corner < 4; corner++)
                    {
                        Same(four.CornerOffsets[corner], other.CornerOffsets[corner], $"{what} : CornerOffsets[{corner}]");
                        Same(four.PivotCornerOffsets[corner], other.PivotCornerOffsets[corner], $"{what} : PivotCornerOffsets[{corner}]");
                        Same(four.CornerOffsets[corner], other.PivotCornerOffsets[corner], $"{what} : PivotCornerOffsets = CornerOffsets");
                        Assert.True(other.PivotRadiiSquared[corner].CompareTo(four.RadiusSquared) == 0, $"{what} : R² du coin {corner} = R².");
                        Same(four.ToPolygon().Vertices[corner], other.ToPolygon().Vertices[corner], $"{what} : sommet {corner}");
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 2. Non-régression à d = 0
    // ------------------------------------------------------------------------------------------------

    [Fact]
    public void NonRegression_ZeroOffset_ThreeConstructionsGiveTheSameRotationResults_AndOraclesCoincide()
    {
        Vec[][] shapes =
        [
            Shapes.Box(500, -300, 2500, 300),
            Shapes.Box(300, -2000, 2000, -400),
            Shapes.Box(450, -300, 2550, 300),
            Shapes.Footprint(1500, 0, 600, 600, Direction.N),
            Shapes.Footprint(700, 700, 600, 600, Direction.NE),
            Shapes.Footprint(S(0, 1, 500, 1), S(0, 1, 500, 1), 600, 800, Direction.SE),
        ];
        int cases = 0;
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            foreach (int sigma in new[] { 1, -1 })
            {
                for (int eighths = 1; eighths <= 4; eighths++)
                {
                    var centred = new OracleRotation(Origin, 300, 400, heading, sigma, eighths);
                    var pivoted = new PivotRotation(Origin, 300, 400, 0, heading, sigma, eighths);
                    RotationSense sense = KernelCheck.Sense(sigma);
                    Footprint four = new(Origin, 300, 400, heading);
                    Footprint[] others = [new(Origin, 300, 400, heading, 0), Footprint.AroundPivot(Origin, 300, 400, heading, 0)];
                    for (int index = 0; index < shapes.Length; index++)
                    {
                        string what = $"d = 0, cap {heading}, σ = {sigma}, k = {eighths}, Q{index}";
                        ConvexPolygon q = KernelCheck.Polygon(shapes[index]);
                        bool overlaps = ContactGeometry.RotationOverlaps(four, centred.EndHeading, sense, q);
                        RotationContactResult contacts = ContactGeometry.RotationContacts(four, centred.EndHeading, sense, q);
                        foreach (Footprint other in others)
                        {
                            Assert.True(ContactGeometry.RotationOverlaps(other, centred.EndHeading, sense, q) == overlaps, $"{what} : RotationOverlaps.");
                            PivotKernelCheck.SameKernelAngles(contacts, ContactGeometry.RotationContacts(other, centred.EndHeading, sense, q), $"{what} : RotationContacts");
                        }

                        // Oracles à pivot, à d = 0, contre les oracles centrés O6 et O7 (auto-contrôle des oracles).
                        Assert.True(
                            PivotOracles.SweepMeetsClosed(pivoted, shapes[index]) == ExactOracles.SweepMeetsClosed(centred, shapes[index]),
                            $"{what} : P2 et O7 divergent à d = 0.");
                        if (!overlaps)
                        {
                            List<OracleContact> centredList = ExactOracles.ExpectedContacts(centred, shapes[index]);
                            SameOracleLists(centredList, PivotOracles.ExpectedContacts(pivoted, shapes[index]), $"{what} : P3 et O6");
                        }

                        cases++;
                    }
                }
            }
        }

        Assert.Equal(384, cases);
    }

    // ------------------------------------------------------------------------------------------------
    // 3. Chevauchement : témoins, absences prouvées, balayage large
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Q traversé par l'arc d'un coin à un angle intérieur seulement : ni la pose initiale ni la pose finale ne le
    /// rencontrent ; le noyau doit répondre « chevauchement » et P1 doit trouver un témoin à faible profondeur.
    /// </summary>
    [Fact]
    public void Overlap_IntermediateAnglesOnly_KernelOverlapsAndAWitnessIsFound()
    {
        (PivotRotation Rotation, Vec[] Q, string Name)[] cases =
        [
            (Lying(Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-1450, 900, -1300, 1000), "couché, arc arrière gauche vers 45°"),
            (Lying(Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-80, -345, -40, -320), "couché, arc avant gauche vers 53°"),
            (Template(300, 900, -750, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(900, -1450, 1000, -1300), "d = −750, arc avant (long) vers 45°"),
            (Lying(Direction.N, Direction.S, RotationSense.Clockwise), Shapes.Box(-1000, -1420, -900, -1340), "couché, demi-tour, arc arrière vers 135°"),
            (Template(300, 400, 399, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-800, 330, -750, 380), "d = b − 1, arc arrière vers 45°"),
            (Template(500, 200, 150, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-620, -130, -580, -80), "a > b, arc arrière vers 45°"),
        ];
        var depths = new List<int>();
        foreach ((PivotRotation baseRotation, Vec[] baseQ, string name) in cases)
        {
            foreach ((PivotRotation rotation, Vec[] q, _, string variant) in Variants(baseRotation, baseQ, []))
            {
                string what = $"{name} [{variant}]";
                Assert.True(ExactOracles.ClipRelation(rotation.Pose(1, 0), q) != OracleRelation.Overlap, $"{what} : la pose initiale chevauche déjà.");
                Assert.True(ExactOracles.ClipRelation(rotation.Pose(rotation.EndCos, rotation.EndSin), q) != OracleRelation.Overlap, $"{what} : la pose finale chevauche déjà.");
                PivotOutcome outcome = PivotKernelCheck.Rotation(rotation, q, what, witnessDepth: 6);
                Assert.True(outcome.Result.Overlaps, $"{what} : chevauchement attendu.");
                depths.Add(outcome.WitnessDepth);
            }
        }

        output.WriteLine($"Témoins intermédiaires : {depths.Count} cas, niveaux {string.Join(", ", depths.GroupBy(d => d).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"))}.");
        Assert.All(depths, depth => Assert.InRange(depth, 1, 6));
    }

    /// <summary>
    /// Q entre les deux rayons, dans des directions balayées seulement par les coins à rayon court : aucune rencontre.
    /// P2 répond non, P4 le prouve sans D-2, le noyau répond « sans chevauchement » et liste vide. Le même Q serait
    /// déclaré rencontré si tous les secteurs prenaient le plus grand rayon (erreur détectée par ces cas).
    /// </summary>
    [Fact]
    public void Overlap_BetweenTheTwoRadii_SweptOnlyByTheShortCorners_IsProvenFree()
    {
        (PivotRotation Rotation, Vec[] Q, string Name)[] cases =
        [
            (Lying(Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(400, -900, 700, -500), "couché, NE entre les rayons"),
            (Lying(Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-100, -700, 100, -400), "couché, N entre les rayons"),
            (Lying(Direction.N, Direction.S, RotationSense.Clockwise), Shapes.Box(500, -200, 1500, 200), "couché, demi-tour, E balayé par l'avant"),
            (Template(300, 900, -750, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-100, 400, 100, 700), "d = −750, S balayé par l'arrière (court)"),
        ];
        int count = 0;
        foreach ((PivotRotation baseRotation, Vec[] baseQ, string name) in cases)
        {
            foreach ((PivotRotation rotation, Vec[] q, _, string variant) in Variants(baseRotation, baseQ, []))
            {
                string what = $"{name} [{variant}]";
                PivotOutcome outcome = PivotKernelCheck.Rotation(rotation, q, what, requireFreeProof: true);
                Assert.False(outcome.Result.Overlaps, $"{what} : chevauchement inattendu.");
                Assert.Empty(outcome.Result.Angles);
                Assert.False(outcome.Meets, $"{what} : P2 rencontre.");
                Assert.True(WrongModelMeets(rotation, q, rotation.MaxRadiusSquared), $"{what} : le modèle à rayon unique max R_j aurait dû se tromper (cas non discriminant).");
                count++;
            }
        }

        Assert.Equal(4 * 17, count);
    }

    /// <summary>
    /// Q au-delà de √(a² + b²) mais en deçà du grand rayon, traversé seulement par l'arc d'un coin long entre deux poses
    /// de huitième : chevauchement, avec témoin. Le modèle à rayon unique R² = a² + b² autour du pivot le manquerait.
    /// </summary>
    [Fact]
    public void Overlap_BeyondTheCentredRadius_SweptOnlyByALongCorner_IsDetected()
    {
        (PivotRotation Rotation, Vec[] Q, string Name)[] cases =
        [
            (Lying(Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(-480, 1090, -440, 1130), "couché, à 1 175–1 228 mm, entre les poses N et NE"),
            (Lying(Direction.N, Direction.S, RotationSense.Clockwise), Shapes.Box(-1420, -920, -1400, -900), "couché, demi-tour, entre les poses E et SE"),
            (Template(300, 900, -750, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.Box(340, -1650, 370, -1625), "d = −750, entre les poses N et NE"),
        ];
        int count = 0;
        foreach ((PivotRotation baseRotation, Vec[] baseQ, string name) in cases)
        {
            foreach ((PivotRotation rotation, Vec[] q, _, string variant) in Variants(baseRotation, baseQ, []))
            {
                string what = $"{name} [{variant}]";
                PivotOutcome outcome = PivotKernelCheck.Rotation(rotation, q, what, witnessDepth: 8);
                Assert.True(outcome.Result.Overlaps, $"{what} : chevauchement attendu.");
                Rational centred = rotation.HalfWidth * rotation.HalfWidth + rotation.HalfDepth * rotation.HalfDepth;
                Assert.False(WrongModelMeets(rotation, q, centred), $"{what} : le modèle à rayon unique a² + b² aurait dû le manquer (cas non discriminant).");
                count++;
            }
        }

        Assert.Equal(3 * 17, count);
    }

    /// <summary>
    /// Balayage large : sept gabarits (d positif, négatif, proche de ±b, petit ; a &lt; b et a > b ; pivot à l'origine,
    /// déplacé ou irrationnel), huit caps, deux sens, un à quatre huitièmes, Q variés (pavés alignés, losange, triangle,
    /// pentagone à sommets en √2, mur mince, petit carré, Q lointain, triangle tangent). Chaque cas passe par
    /// <see cref="PivotKernelCheck.Rotation"/> : tout chevauchement du noyau a un témoin, tout échantillon qui
    /// chevauche est vu, NV-4 tient, et chaque liste de contacts est exacte et certifiée. Le gabarit couché (d = 750)
    /// parcourt les 64 rotations (8 caps × 2 sens × 4 amplitudes) ; pour tenir le budget de durée, les six autres en
    /// parcourent 16 (8 caps × 2 sens, une amplitude qui tourne avec le cap, le sens et le gabarit : chaque amplitude
    /// revient quatre fois par gabarit).
    /// </summary>
    [Fact]
    public void Overlap_Sweep_OffsetsHeadingsSensesAmplitudesAndShapes()
    {
        (Rational A, Rational B, Rational D, Vec Pivot, Rational Scale, string Name)[] templates =
        [
            (300, 900, 750, Origin, 1, "couché d = 750"),
            (300, 900, -750, Origin, 1, "couché d = −750"),
            (300, 400, 399, Origin, Rational.Of(1, 2), "d = b − 1"),
            (300, 400, -399, V(-3000, 1500), Rational.Of(1, 2), "d = −b + 1, pivot déplacé"),
            (500, 200, 150, Origin, Rational.Of(2, 5), "a > b"),
            (Half(601), Half(1801), Rational.Of(1499, 2), V(4500, -3000), 1, "demi-entiers"),
            (300, 900, Rational.Of(1, 7), V(S(0, 1, 100, 1), F(1, 3)), 1, "d = 1/7, pivot irrationnel"),
        ];
        int overlaps = 0;
        int withContacts = 0;
        int free = 0;
        int freeProven = 0;
        int[] witnessDepths = new int[11];
        int aimed = 0;
        int cases = 0;
        for (int template = 0; template < templates.Length; template++)
        {
            (Rational a, Rational b, Rational d, Vec pivot, Rational scale, string name) = templates[template];
            Vec[][] shapes = SweepShapes(scale).Select(shape => ExactOracles.Translate(shape, pivot)).ToArray();
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                foreach (int sigma in new[] { 1, -1 })
                {
                    for (int eighths = 1; eighths <= 4; eighths++)
                    {
                        if (template > 0 && eighths != ((int)heading + template + (sigma > 0 ? 0 : 1)) % 4 + 1)
                        {
                            continue;
                        }

                        var rotation = new PivotRotation(pivot, a, b, d, heading, sigma, eighths);
                        for (int index = 0; index < shapes.Length; index++)
                        {
                            PivotOutcome outcome = PivotKernelCheck.Rotation(rotation, shapes[index], $"{name}, Q{index}", sampleDepth: 1);
                            cases++;
                            if (outcome.Result.Overlaps)
                            {
                                overlaps++;
                                if (outcome.AimedWitness)
                                {
                                    aimed++;
                                }
                                else
                                {
                                    witnessDepths[outcome.WitnessDepth]++;
                                }
                            }
                            else
                            {
                                withContacts += outcome.Result.Angles.Count > 0 ? 1 : 0;
                                free += outcome.Result.Angles.Count == 0 ? 1 : 0;
                                freeProven += outcome.FreeProven ? 1 : 0;
                            }
                        }
                    }
                }
            }
        }

        output.WriteLine($"Balayage : {cases} cas, {overlaps} avec chevauchement, {withContacts} avec contacts, {free} libres ; "
            + $"absence prouvée par P4/P5 : {freeProven} sur {withContacts + free} ; "
            + $"niveau du premier témoin : {string.Join(", ", witnessDepths.Select((n, depth) => $"{depth}:{n}"))} ; témoins visés : {aimed}.");
        Assert.Equal((64 + 6 * 16) * SweepShapes(1).Count(), cases);
        Assert.True(overlaps > 0 && withContacts > 0 && free > 0, $"chevauchements {overlaps}, avec contacts {withContacts}, libres {free}");
    }

    /// <summary>Q du balayage large, à l'échelle donnée, relatifs au pivot.</summary>
    private static IEnumerable<Vec[]> SweepShapes(Rational scale)
    {
        (Surd c45, Surd s45) = ExactOracles.EighthTurns(1);
        Vec[] pentagon = [V(0, 0), V(500, 0), V(650, 300), V(250, 550), V(-100, 250)];
        Vec[][] shapes =
        [
            Shapes.Box(-1100, 800, -900, 1000),
            Shapes.Box(-800, -750, -700, 750),
            Shapes.Footprint(1000, 1000, 400, 400, Direction.NE),
            [V(900, -900), V(1600, -700), V(1000, -300)],
            ExactOracles.Translate(pentagon.Select(p => ExactOracles.Rotate(p, c45, s45)).ToArray(), V(-1500, -1300)),
            Shapes.Box(1300, 600, 1310, 610),
            Shapes.Box(4000, -500, 5000, 500),
            Shapes.Box(-100, -700, 100, -400),
            Shapes.TangentTriangle(Origin, V(-1500, 750)),
            Shapes.Box(300, -2000, 400, 2000),
        ];
        return shapes.Select(shape => shape.Select(p => p * scale).ToArray());
    }

    /// <summary>
    /// Réunion fermée d'un modèle FAUX où tous les secteurs ont le même rayon² : sert à montrer qu'un cas distingue
    /// le rayon propre de chaque coin d'un rayon unique (il ne sert jamais d'attendu).
    /// </summary>
    private static bool WrongModelMeets(PivotRotation rotation, IReadOnlyList<Vec> q, Rational radiusSquared)
    {
        for (int step = 0; step <= rotation.Eighths; step++)
        {
            if (ExactOracles.ClipRelation(rotation.PoseAtHeading(ExactOracles.Turn(rotation.Heading, rotation.Sigma * step)), q) != OracleRelation.Separated)
            {
                return true;
            }
        }

        for (int step = 1; step <= rotation.Eighths; step++)
        {
            Vec[] from = PivotOracles.OffsetsAt(rotation, ExactOracles.Turn(rotation.Heading, rotation.Sigma * (step - 1)));
            Vec[] to = PivotOracles.OffsetsAt(rotation, ExactOracles.Turn(rotation.Heading, rotation.Sigma * step));
            for (int corner = 0; corner < 4; corner++)
            {
                if (ExactOracles.ClosedSectorMeets(rotation.Pivot, from[corner], to[corner], radiusSquared, q))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // ------------------------------------------------------------------------------------------------
    // 4. Réunion fermée par coin et NV-4
    // ------------------------------------------------------------------------------------------------

    [Fact]
    public void ClosedUnion_EachCornerAtItsOwnRadius_TangentMeets_JustBeyondDoesNot_AndNV4()
    {
        var rotation = Lying(Direction.N, Direction.E, RotationSense.Clockwise);
        (Vec W, int[] Corners, string Name)[] tangents =
        [
            (V(-1500, 750), [1, 2], "arrière, |w|² = 2 812 500"),
            (V(-60, -330), [3], "avant, |w|² = 112 500"),
        ];
        foreach ((Vec w, int[] corners, string name) in tangents)
        {
            Same(rotation.RadiiSquared[corners[0]], w.Dot(w), $"{name} : |w|²");
            Vec[] tangent = Shapes.TangentTriangle(Origin, w);

            // Aucune pose de frontière de huitième ne le rencontre ; seuls les secteurs des coins attendus, à LEUR rayon.
            for (int step = 0; step <= rotation.Eighths; step++)
            {
                Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(rotation.PoseAtHeading(ExactOracles.Turn(Direction.N, step)), tangent));
            }

            var meeting = new HashSet<int>();
            for (int step = 1; step <= rotation.Eighths; step++)
            {
                Vec[] from = PivotOracles.OffsetsAt(rotation, ExactOracles.Turn(Direction.N, step - 1));
                Vec[] to = PivotOracles.OffsetsAt(rotation, ExactOracles.Turn(Direction.N, step));
                for (int corner = 0; corner < 4; corner++)
                {
                    if (ExactOracles.ClosedSectorMeets(Origin, from[corner], to[corner], rotation.RadiiSquared[corner], tangent))
                    {
                        meeting.Add(corner);
                    }
                }
            }

            Assert.True(meeting.SetEquals(corners), $"{name} : secteurs qui rencontrent [{string.Join(", ", meeting)}].");
            Assert.True(PivotOracles.SweepMeetsClosed(rotation, tangent), $"{name} : P2.");

            // NV-4 : rencontre sans chevauchement ⟺ liste non vide (ici, un contact par coin attendu).
            PivotOutcome touching = PivotKernelCheck.Rotation(rotation, tangent, $"{name}, tangent", sampleDepth: 3, certificateDepth: 6);
            Assert.False(touching.Result.Overlaps, $"{name} : chevauchement inattendu.");
            Assert.True(touching.Meets);
            Assert.Equal(corners.Length, touching.Result.Angles.Count);
            Assert.True(touching.FreeProven, $"{name} : P4 ouvert, coupé aux angles de contact, n'a pas conclu.");

            // Repoussé de 1/1000 : plus aucune rencontre, liste vide, absence prouvée (P5 pour l'arrière, P4 pour l'avant).
            Vec[] beyond = Shapes.TangentTriangle(Origin, w * F(1001, 1000));
            Assert.False(PivotOracles.SweepMeetsClosed(rotation, beyond), $"{name} : P2 repoussé.");
            PivotOutcome apart = PivotKernelCheck.Rotation(rotation, beyond, $"{name}, repoussé", sampleDepth: 3, certificateDepth: 7, requireFreeProof: true);
            Assert.False(apart.Result.Overlaps);
            Assert.Empty(apart.Result.Angles);
        }

        // Sensibilité au rayon propre : avec R_arrière² pour tous les coins, le triangle avant repoussé serait rencontré
        // (faux positif) ; avec R_avant² pour tous, le triangle arrière tangent serait manqué.
        Vec[] frontPushed = Shapes.TangentTriangle(Origin, V(-60, -330) * F(1001, 1000));
        Assert.True(WrongModelMeets(rotation, frontPushed, 2_812_500), "faux modèle : R_arrière² partout rencontre le triangle avant repoussé.");
        Assert.False(WrongModelMeets(rotation, Shapes.TangentTriangle(Origin, V(-1500, 750)), 112_500), "faux modèle : R_avant² partout manque le triangle arrière.");
    }

    // ------------------------------------------------------------------------------------------------
    // 5. Contacts : listes exactes, coin par coin
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Listes exactes calculées à la main, comparées à P3 et au noyau, puis par rotation de 45° (ℚ(√2)), symétrie et
    /// translation. Coins avant seuls, coins arrière seuls, deux coins au même sommet à deux angles, types (i) et (ii),
    /// poses extrêmes, d négatif ; et un sommet à la distance R_arrière que seuls les coins avant visent (jamais rendu).
    /// </summary>
    [Fact]
    public void Contacts_ExactListsCornerByCorner_WithRotatedMirroredAndTranslatedVariants()
    {
        var clockwise = Lying(Direction.N, Direction.E, RotationSense.Clockwise);
        Vec rear = V(-1500, 750);
        Vec front = V(-60, -330);
        Vec farEast = V(1650, 300);
        Vec longFront = V(1140, -1230);
        Vec shortRear = V(60, 330);
        (PivotRotation Rotation, Vec[] Q, OracleContact[] Expected, string Name)[] cases =
        [
            (clockwise, Shapes.TangentTriangle(Origin, rear),
                [Vertex(F(3, 5), F(4, 5), 2, rear), Vertex(F(7, 25), F(24, 25), 1, rear)],
                "arrière seuls, type (i), deux coins au même sommet"),
            (clockwise, [V(-1350, 1050), V(-1650, 450), V(-2400, 825), V(-2100, 1425)],
                [Edge(F(3, 5), F(4, 5), 2, rear), Edge(F(7, 25), F(24, 25), 1, rear)],
                "arrière seuls, type (ii)"),
            (clockwise, Shapes.TangentTriangle(Origin, front),
                [Vertex(F(3, 5), F(4, 5), 3, front)],
                "avant seul, type (i), sommet à R_avant (aucun coin arrière)"),
            (clockwise, [V(-5, -340), V(-115, -320), V(-175, -650), V(-65, -670)],
                [Edge(F(3, 5), F(4, 5), 3, front)],
                "avant seul, type (ii)"),
            (Lying(Direction.N, Direction.S, RotationSense.Clockwise), Shapes.TangentTriangle(Origin, farEast),
                [],
                "sommet à R_arrière visé seulement par les coins avant : rien"),
            (Lying(Direction.N, Direction.S, RotationSense.CounterClockwise), Shapes.TangentTriangle(Origin, farEast),
                [Vertex(F(44, 125), F(-117, 125), 1, farEast), Vertex(0, -1, 2, farEast)],
                "même sommet, demi-tour antihoraire : les deux coins arrière"),
            (clockwise, Shapes.Box(300, 400, 800, 1000), [Start()], "pose initiale seule"),
            (clockwise, Shapes.Box(-1000, -700, -500, -300), [End(0, 1)], "pose finale seule"),
            (Template(300, 900, -750, Direction.N, Direction.E, RotationSense.Clockwise), Shapes.TangentTriangle(Origin, longFront),
                [Vertex(F(527, 625), F(336, 625), 0, longFront), Vertex(F(3, 5), F(4, 5), 3, longFront)],
                "d = −750 : les deux coins avant (longs) au même sommet"),
            (Template(300, 900, -750, Direction.N, Direction.E, RotationSense.Clockwise), [V(5, 340), V(115, 320), V(175, 650), V(65, 670)],
                [Edge(F(3, 5), F(4, 5), 1, shortRear)],
                "d = −750 : coin arrière (court), type (ii)"),
        ];
        int runs = 0;
        foreach ((PivotRotation baseRotation, Vec[] baseQ, OracleContact[] baseExpected, string name) in cases)
        {
            foreach ((PivotRotation rotation, Vec[] q, OracleContact[] expected, string variant) in Variants(baseRotation, baseQ, baseExpected))
            {
                string what = $"{name} [{variant}]";
                SameOracleLists(expected, PivotOracles.ExpectedContacts(rotation, q), $"{what} : P3 contre la liste écrite à la main");
                PivotOutcome outcome = PivotKernelCheck.Rotation(rotation, q, what, sampleDepth: 3, certificateDepth: 6);
                Assert.False(outcome.Result.Overlaps, $"{what} : chevauchement inattendu.");
                SameAngles(expected, outcome.Result.Angles, $"{what} : liste écrite à la main");
                Assert.True(outcome.FreeProven, $"{what} : absence de chevauchement non prouvée par P4.");

                // Aucun contact rendu pour un coin dont le rayon n'est pas la distance du point au pivot.
                foreach (RotationContactAngle angle in outcome.Result.Angles.Where(a => a.Corner is not null))
                {
                    Vec relative = angle.Point!.Value - rotation.Pivot;
                    Same(rotation.RadiiSquared[angle.Corner!.Value], relative.Dot(relative), $"{what} : rayon du coin {angle.Corner}");
                }

                runs++;
            }
        }

        Assert.Equal(10 * 17, runs);
    }

    // ------------------------------------------------------------------------------------------------
    // Outils
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le cas et ses images : rotations de m × 45° (m = 0 à 7), chacune avec ou sans la symétrie x ↦ −x (sens inversé,
    /// coins de rangs j ↦ 3 − j, angles (cos, sin) ↦ (cos, −sin)), et une translation de (3 000, −1 500). Les attendus
    /// sont transformés de la même façon.
    /// </summary>
    private static IEnumerable<(PivotRotation Rotation, Vec[] Q, OracleContact[] Expected, string Variant)> Variants(
        PivotRotation rotation, Vec[] q, OracleContact[] expected)
    {
        for (int turns = 0; turns < 8; turns++)
        {
            foreach (bool mirrored in new[] { false, true })
            {
                (Surd cos, Surd sin) = ExactOracles.EighthTurns(turns);
                Vec Map(Vec p)
                {
                    Vec rotated = ExactOracles.Rotate(p, cos, sin);
                    return mirrored ? new Vec(-rotated.X, rotated.Y) : rotated;
                }

                Direction heading = ExactOracles.Turn(rotation.Heading, turns);
                if (mirrored)
                {
                    heading = (Direction)((8 - (int)heading) % 8);
                }

                var image = new PivotRotation(Map(rotation.Pivot), rotation.HalfWidth, rotation.HalfDepth, rotation.PivotOffset, heading, mirrored ? -rotation.Sigma : rotation.Sigma, rotation.Eighths);
                OracleContact[] mapped = expected.Select(contact => new OracleContact(
                    contact.Cos,
                    mirrored ? -contact.Sin : contact.Sin,
                    contact.Kind,
                    contact.Corner is int corner && mirrored ? 3 - corner : contact.Corner,
                    contact.Point is Vec point ? Map(point) : null)).ToArray();
                yield return (image, q.Select(Map).ToArray(), mapped, $"R{turns * 45}{(mirrored ? " miroir" : "")}");
            }
        }

        Vec shift = V(3000, -1500);
        var moved = new PivotRotation(rotation.Pivot + shift, rotation.HalfWidth, rotation.HalfDepth, rotation.PivotOffset, rotation.Heading, rotation.Sigma, rotation.Eighths);
        OracleContact[] shifted = expected.Select(contact => new OracleContact(contact.Cos, contact.Sin, contact.Kind, contact.Corner, contact.Point is Vec point ? point + shift : null)).ToArray();
        yield return (moved, ExactOracles.Translate(q, shift), shifted, "translaté");
    }

    /// <summary>Deux listes d'oracle identiques : longueur, ordre, (cos, sin), nature, coin et point.</summary>
    private static void SameOracleLists(IReadOnlyList<OracleContact> expected, IReadOnlyList<OracleContact> actual, string what)
    {
        string Describe() => $"{what} : attendu [{string.Join("; ", expected)}], obtenu [{string.Join("; ", actual)}].";
        Assert.True(expected.Count == actual.Count, Describe());
        for (int index = 0; index < expected.Count; index++)
        {
            OracleContact e = expected[index];
            OracleContact a = actual[index];
            bool samePoint = (e.Point, a.Point) switch
            {
                (null, null) => true,
                (Vec ep, Vec ap) => ExactOracles.SamePoint(ep, ap),
                _ => false,
            };
            Assert.True(e.Cos.CompareTo(a.Cos) == 0 && e.Sin.CompareTo(a.Sin) == 0 && e.Kind == a.Kind && e.Corner == a.Corner && samePoint, Describe());
        }
    }
}
