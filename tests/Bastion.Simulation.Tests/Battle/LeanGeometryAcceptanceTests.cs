using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la géométrie du penché (LOT-1W-P-1, P1-A02 ; <c>MEC-0010</c>, M10-C02 à M10-C04,
/// M10-I02, M10-I06, section 5) : prismes, emprises, œil, origine du tir, points visés et chacun des dix-huit points
/// d'exposition d'une unité penchée, comparés exactement à <see cref="LeanOracle"/> et à des attendus écrits à la main ;
/// partie haute dans la case ; réflexion gauche/droite ; neutre et couché inchangés ; profils à œil et ancrage décentrés.
/// </summary>
public class LeanGeometryAcceptanceTests(ITestOutputHelper output)
{
    private const int Cell = LeanKit.CellMm;

    private static readonly Direction[] Orientations = Enum.GetValues<Direction>();

    // ------------------------------------------------------------------------------------------------
    // Lecture de la géométrie du moteur, en clés exactes
    // ------------------------------------------------------------------------------------------------

    private static string Key(Surd x, Surd y, Surd z) => ExposureOracle.Key(x, y, z);

    /// <summary>Partie du volume : hauteurs et sommets, sans égard à l'ordre des sommets.</summary>
    private static string PartKey(IEnumerable<Vec> vertices, int bottom, int top) =>
        $"[{bottom};{top}] " + string.Join(" ", vertices.Select(vertex => $"{vertex.X}|{vertex.Y}").Order(StringComparer.Ordinal));

    private static string[] Parts(BodyGeometry body) =>
        body.Parts.Select(part => PartKey(part.Footprint.Vertices, part.BottomMm, part.TopMm)).ToArray();

    private static string[] Footprints(BodyGeometry body) => body.Footprints.Select(footprint => PartKey(footprint.Vertices, 0, 0)).ToArray();

    /// <summary>Bataille réelle sur carte ouverte : l'unité et, loin d'elle, l'ennemi qu'exige un scénario de combat.</summary>
    private static BattleState Battle(BattleUnitSetup unit) =>
        CombatKit.Start(CombatKit.Open(11, 11), [unit, CombatKit.Fighter("H9", Side.Hostile, 0, 0, Direction.N)]);

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id.Value == id);

    /// <summary>
    /// Compare toute la géométrie d'une unité, telle que le moteur la rend, à l'oracle : volume réel et emprises, œil,
    /// origine du tir, points visés et les dix-huit points d'exposition, un par un et dans l'ordre annoncé (de bas en haut, de
    /// gauche à droite). Les façades lues par la perception et par le tir doivent rendre la même géométrie.
    /// </summary>
    private static void AssertGeometry(BattleUnitSetup setup, string context)
    {
        var oracle = new LeanOracle(CombatKit.Open(11, 11));
        LeanedUnit expected = LeanKit.Of(setup);
        BattleState state = Battle(setup);
        BattleUnit unit = Real(state, setup.Id.Value);
        Assert.Equal(setup.Lean, unit.Lean);
        int proneEye = setup.Profile!.Prone.EyeHeightMm;
        BodyGeometry body = BodyGeometry.Of(unit, Cell);

        OraclePart[] parts = oracle.Parts(expected);
        Assert.Equal(parts.Select(part => PartKey(part.Vertices, part.BottomMm, part.TopMm)), Parts(body));
        Assert.Equal(parts.Select(part => PartKey(part.Vertices, 0, 0)), Footprints(body));

        Point3 eye = oracle.Eye(expected);
        Assert.Equal(LeanOracle.Key(eye), Key(body.Eye.X, body.Eye.Y, body.Eye.Z));
        Point3 shot = oracle.ShotOrigin(expected);
        Assert.Equal(LeanOracle.Key(shot), Key(body.ShotOrigin.X, body.ShotOrigin.Y, body.ShotOrigin.Z));
        var perceived = Perception.Eye(unit, Cell);
        Assert.Equal(LeanOracle.Key(eye), Key(perceived.X, perceived.Y, perceived.Z));

        // Points visés : centre du dessus, centre à mi-hauteur, puis les coins du dessus, sans égard à leur ordre.
        string[] aims = oracle.AimPoints(expected).Select(LeanOracle.Key).ToArray();
        foreach (string[] engine in new[]
        {
            body.AimPoints().Select(point => Key(point.X, point.Y, point.Z)).ToArray(),
            Perception.AimPoints(unit, Cell).Select(point => Key(point.X, point.Y, point.Z)).ToArray(),
        })
        {
            Assert.Equal(6, engine.Distinct().Count());
            Assert.Equal(aims[..2], engine[..2]);
            Assert.Equal(aims[2..].Order(StringComparer.Ordinal), engine[2..].Order(StringComparer.Ordinal));
        }

        string[] exposure = oracle.ExposurePoints(expected).Select(LeanOracle.Key).ToArray();
        foreach (string[] engine in new[]
        {
            body.ExposurePoints(proneEye).Select(point => Key(point.X, point.Y, point.Z)).ToArray(),
            Exposure.Points(unit, Cell).Select(point => Key(point.X, point.Y, point.Z)).ToArray(),
        })
        {
            Assert.Equal(18, engine.Length);
            for (int index = 0; index < 18; index++)
            {
                Assert.True(
                    exposure[index] == engine[index],
                    $"{context} : point {index} (tranche {index / 3}, bande {(index % 3) - 1}) : moteur {engine[index]}, oracle {exposure[index]}.");
            }
        }

        // Géométrie connue : reconstruite de la vue du camp de l'unité, elle est la même (volume et œil).
        KnownUnit known = CombatKit.Own(state, setup.Id.Value);
        BodyGeometry published = BodyGeometry.Of(known, Cell);
        Assert.Equal(Parts(body), Parts(published));
        Assert.Equal(LeanOracle.Key(eye), Key(published.Eye.X, published.Eye.Y, published.Eye.Z));
    }

    // ------------------------------------------------------------------------------------------------
    // Huit orientations, deux côtés, deux postures
    // ------------------------------------------------------------------------------------------------

    public static TheoryData<Posture, Lean, Direction> LeanedStates()
    {
        var data = new TheoryData<Posture, Lean, Direction>();
        foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
        {
            foreach (Lean lean in new[] { Lean.Left, Lean.Right })
            {
                foreach (Direction orientation in Orientations)
                {
                    data.Add(posture, lean, orientation);
                }
            }
        }

        return data;
    }

    /// <summary>
    /// Profil expérimental (section 5) : la géométrie rendue par le moteur est celle de l'oracle, et la partie haute reste
    /// dans la case (M10-I06) : son débord maximal depuis le centre vaut exactement 750 mm dans une orientation
    /// orthogonale (450 + 300) et (750 + 300)·√2/2 = 525√2 ≈ 742,5 mm en diagonale.
    /// </summary>
    [Theory]
    [MemberData(nameof(LeanedStates))]
    public void LeanedGeometry_IsThatOfTheIndependentReading(Posture posture, Lean lean, Direction orientation)
    {
        BattleUnitSetup setup = LeanKit.Soldier("P1", Side.Player, 5, 4, orientation, posture, lean);
        AssertGeometry(setup, LeanKit.Describe(setup));

        BodyGeometry body = BodyGeometry.Of(CombatKit.Unit(setup), Cell);
        Assert.Equal(2, body.Parts.Count);
        var center = new Vec(5L * Cell, 4L * Cell);
        Surd reach = Surd.Zero;
        foreach (Vec vertex in body.Parts[1].Footprint.Vertices)
        {
            Vec offset = vertex - center;
            foreach (Surd coordinate in new[] { offset.X, -offset.X, offset.Y, -offset.Y })
            {
                reach = Surd.Max(reach, coordinate);
            }
        }

        Assert.True(reach.CompareTo(750) <= 0, $"La partie haute sort de la case : débord {reach}.");
        bool diagonal = (int)orientation % 2 == 1;
        Assert.Equal(0, reach.CompareTo(diagonal ? new Surd(Rational.Zero, 525) : (Surd)750));
    }

    /// <summary>
    /// Attendus écrits à la main, debout face au nord, penché à droite, en (5,5) (centre (7 500 ; 7 500)) : la droite est
    /// l'est. Partie basse 7 200–7 800 de 0 à 1 200 mm ; partie haute x de 7 650 à 8 250, y de 7 200 à 7 800, de 1 200 à
    /// 1 800 mm ; œil (8 100 ; 7 500 ; 1 650) ; points visés (7 950 ; 7 500 ; 1 800), (7 500 ; 7 500 ; 900) et les quatre coins du
    /// dessus ; tranches de 150 à 1 050 mm à x = 7 300, 7 500, 7 700, tranches de 1 350 et 1 650 mm à x = 7 750, 7 950, 8 150.
    /// </summary>
    [Fact]
    public void Standing_FacingNorth_LeaningRight_ByHand()
    {
        BattleUnit unit = CombatKit.Unit(LeanKit.Soldier("P1", Side.Player, 5, 5, Direction.N, Posture.Standing, Lean.Right));
        AssertByHand(
            unit,
            [
                PartKey([new Vec(7200, 7200), new Vec(7800, 7200), new Vec(7800, 7800), new Vec(7200, 7800)], 0, 1200),
                PartKey([new Vec(7650, 7200), new Vec(8250, 7200), new Vec(8250, 7800), new Vec(7650, 7800)], 1200, 1800),
            ],
            Key(8100, 7500, 1650),
            [
                Key(7950, 7500, 1800), Key(7500, 7500, 900),
                Key(7650, 7200, 1800), Key(8250, 7200, 1800), Key(8250, 7800, 1800), Key(7650, 7800, 1800),
            ],
            [
                Key(7300, 7500, 150), Key(7500, 7500, 150), Key(7700, 7500, 150),
                Key(7300, 7500, 450), Key(7500, 7500, 450), Key(7700, 7500, 450),
                Key(7300, 7500, 750), Key(7500, 7500, 750), Key(7700, 7500, 750),
                Key(7300, 7500, 1050), Key(7500, 7500, 1050), Key(7700, 7500, 1050),
                Key(7750, 7500, 1350), Key(7950, 7500, 1350), Key(8150, 7500, 1350),
                Key(7750, 7500, 1650), Key(7950, 7500, 1650), Key(8150, 7500, 1650),
            ]);
    }

    /// <summary>
    /// Attendus écrits à la main, à genou face à l'est, penché à gauche, en (5,5) : la gauche est le nord (y décroissant).
    /// Partie haute x de 7 200 à 7 800, y de 6 750 à 7 350, de 800 à 1 200 mm ; œil (7 500 ; 6 900 ; 1 050) ; points visés
    /// (7 500 ; 7 050 ; 1 200) et (7 500 ; 7 500 ; 600) ; de gauche à droite (du nord au sud), tranches de 100 à 700 mm à
    /// y = 7 300, 7 500, 7 700, tranches de 900 et 1 100 mm à y = 6 850, 7 050, 7 250.
    /// </summary>
    [Fact]
    public void Kneeling_FacingEast_LeaningLeft_ByHand()
    {
        BattleUnit unit = CombatKit.Unit(LeanKit.Soldier("P1", Side.Player, 5, 5, Direction.E, Posture.Kneeling, Lean.Left));
        AssertByHand(
            unit,
            [
                PartKey([new Vec(7200, 7200), new Vec(7800, 7200), new Vec(7800, 7800), new Vec(7200, 7800)], 0, 800),
                PartKey([new Vec(7200, 6750), new Vec(7800, 6750), new Vec(7800, 7350), new Vec(7200, 7350)], 800, 1200),
            ],
            Key(7500, 6900, 1050),
            [
                Key(7500, 7050, 1200), Key(7500, 7500, 600),
                Key(7200, 6750, 1200), Key(7800, 6750, 1200), Key(7800, 7350, 1200), Key(7200, 7350, 1200),
            ],
            [
                Key(7500, 7300, 100), Key(7500, 7500, 100), Key(7500, 7700, 100),
                Key(7500, 7300, 300), Key(7500, 7500, 300), Key(7500, 7700, 300),
                Key(7500, 7300, 500), Key(7500, 7500, 500), Key(7500, 7700, 500),
                Key(7500, 7300, 700), Key(7500, 7500, 700), Key(7500, 7700, 700),
                Key(7500, 6850, 900), Key(7500, 7050, 900), Key(7500, 7250, 900),
                Key(7500, 6850, 1100), Key(7500, 7050, 1100), Key(7500, 7250, 1100),
            ]);
    }

    /// <summary>
    /// Attendus écrits à la main en diagonale : debout face au nord-est, penché à droite, en (5,5). La face est
    /// (√2/2 ; −√2/2), la droite (√2/2 ; √2/2) : un décalage latéral L déplace de (L√2/2 ; L√2/2). Œil : 600 mm, soit
    /// +300√2 sur chaque axe ; centre du haut : +225√2. Coin (latéral a, avant b) : (+(a + b)√2/2 ; +(a − b)√2/2), avec a = 150 ou
    /// 750 et b = ±300 : (525 ; 225), (225 ; 525), (−75 ; 225), (225 ; −75) fois √2. Points hauts : 250, 450 et 650 mm, soit
    /// +125√2, +225√2, +325√2 sur chaque axe ; points bas : ±200 mm, soit ±100√2.
    /// </summary>
    [Fact]
    public void Standing_FacingNorthEast_LeaningRight_ByHand()
    {
        BattleUnit unit = CombatKit.Unit(LeanKit.Soldier("P1", Side.Player, 5, 5, Direction.NE, Posture.Standing, Lean.Right));
        static Surd At(int root) => new(7500, root);
        var exposure = new List<string>();
        foreach (int z in new[] { 150, 450, 750, 1050 })
        {
            exposure.AddRange([Key(At(-100), At(-100), z), Key(7500, 7500, z), Key(At(100), At(100), z)]);
        }

        foreach (int z in new[] { 1350, 1650 })
        {
            exposure.AddRange([Key(At(125), At(125), z), Key(At(225), At(225), z), Key(At(325), At(325), z)]);
        }

        AssertByHand(
            unit,
            [
                PartKey([new Vec(At(300), At(0)), new Vec(At(0), At(300)), new Vec(At(-300), At(0)), new Vec(At(0), At(-300))], 0, 1200),
                PartKey([new Vec(At(525), At(225)), new Vec(At(225), At(525)), new Vec(At(-75), At(225)), new Vec(At(225), At(-75))], 1200, 1800),
            ],
            Key(At(300), At(300), 1650),
            [
                Key(At(225), At(225), 1800), Key(7500, 7500, 900),
                Key(At(525), At(225), 1800), Key(At(225), At(525), 1800), Key(At(-75), At(225), 1800), Key(At(225), At(-75), 1800),
            ],
            exposure);
    }

    private static void AssertByHand(BattleUnit unit, string[] parts, string eye, string[] aims, IReadOnlyList<string> exposure)
    {
        BodyGeometry body = BodyGeometry.Of(unit, Cell);
        Assert.Equal(parts, Parts(body));
        Assert.Equal(eye, Key(body.Eye.X, body.Eye.Y, body.Eye.Z));
        Assert.Equal(eye, Key(body.ShotOrigin.X, body.ShotOrigin.Y, body.ShotOrigin.Z));
        string[] engine = body.AimPoints().Select(point => Key(point.X, point.Y, point.Z)).ToArray();
        Assert.Equal(aims[..2], engine[..2]);
        Assert.Equal(aims[2..].Order(StringComparer.Ordinal), engine[2..].Order(StringComparer.Ordinal));
        Assert.Equal(exposure, body.ExposurePoints(350).Select(point => Key(point.X, point.Y, point.Z)));
    }

    /// <summary>
    /// Paramètres livrés au type de données <see cref="LeanShape"/> : ceux de la section 5 de la fiche, écrits à la main dans
    /// <see cref="LeanKit"/> ; l'origine du tir y a la valeur de l'œil (PA-3).
    /// </summary>
    [Fact]
    public void ExperimentalParameters_AreThoseOfTheDecision()
    {
        Assert.Equal(LeanKit.StandingLean, LeanShape.ExperimentalStanding);
        Assert.Equal(LeanKit.KneelingLean, LeanShape.ExperimentalKneeling);
        foreach (PostureShape shape in new[] { LeanKit.Infantry.Standing, LeanKit.Infantry.Kneeling, LeanKit.Infantry.Prone })
        {
            Assert.Equal((shape.EyeHeightMm, shape.EyeForwardMm, shape.EyeLateralMm), (shape.ShotOriginHeightMm, shape.ShotOriginForwardMm, shape.ShotOriginLateralMm));
        }

        Assert.Equal(600, LeanShape.ExperimentalStanding.ShotOriginLateralMm);
        Assert.Equal(600, LeanShape.ExperimentalKneeling.ShotOriginLateralMm);
    }

    // ------------------------------------------------------------------------------------------------
    // Profils décentrés, bornes des tranches
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Œil et ancrage décentrés : debout, volume de 700 × 900 × 1 900 mm ancré 120 mm vers l'avant, œil 130 mm devant et 40 mm à
    /// droite du centre du volume, haut du corps de 500 × 400 mm à partir de 1 100 mm, décalé de 380 mm, œil déplacé de
    /// 450 mm ; à genou, volume de 640 × 800 × 1 300 mm ancré 100 mm vers l'arrière, œil 60 mm derrière et 25 mm à gauche.
    /// Trois tranches debout (à 1 108,3 mm et plus) suivent le haut du corps, au lieu de deux. Décalages de l'œil : 490 mm à
    /// droite, 410 mm à gauche, debout ; 395 et 445 mm, à genou : la réflexion n'y est pas symétrique.
    /// </summary>
    [Fact]
    public void OffCentreEyeAndAnchor_MatchTheOracle()
    {
        UnitProfile profile = CombatKit.Infantry with
        {
            Standing = new PostureShape(new UnitBody(700m, 900m, 1900m, 120m), 1700, 130, 40, new LeanShape(450, 500, 400, 1100, 380)),
            Kneeling = new PostureShape(new UnitBody(640m, 800m, 1300m, -100m), 1150, -60, -25, new LeanShape(420, 520, 360, 850, 300)),
        };
        int compared = 0;
        foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
        {
            foreach (Lean lean in Enum.GetValues<Lean>())
            {
                foreach (Direction orientation in Orientations)
                {
                    BattleUnitSetup setup = LeanKit.Soldier("P1", Side.Player, 4, 6, orientation, posture, lean, profile);
                    AssertGeometry(setup, LeanKit.Describe(setup));
                    compared++;
                }
            }
        }

        // À la main, debout face au sud penché à gauche en (4,6) (centre (6 000 ; 9 000)) : la face est +y, la gauche est
        // l'est. Centre du volume (6 000 ; 9 120) ; œil : 40 mm à droite (ouest) puis 450 mm à gauche, soit x = 6 410, et
        // y = 9 250 ; centre du haut (6 380 ; 9 120) ; bandes de gauche à droite, d'est en ouest, à 6 380 + 500/3, 6 380 et
        // 6 380 − 500/3 ; quatrième tranche (indice 3) à 1 900 × 7/12 mm, déjà décalée.
        BodyGeometry body = BodyGeometry.Of(
            CombatKit.Unit(LeanKit.Soldier("P1", Side.Player, 4, 6, Direction.S, Posture.Standing, Lean.Left, profile)), Cell);
        Assert.Equal(Key(6410, 9250, 1700), Key(body.Eye.X, body.Eye.Y, body.Eye.Z));
        var points = body.ExposurePoints(350);
        Assert.Equal(Key((Rational)6380 + Rational.Of(500, 3), 9120, Rational.Of(1900 * 7, 12)), Key(points[9].X, points[9].Y, points[9].Z));
        Assert.Equal(Key((Rational)6000 + Rational.Of(700, 3), 9120, Rational.Of(1900 * 5, 12)), Key(points[6].X, points[6].Y, points[6].Z));
        output.WriteLine($"profil décentré : {compared} états comparés");
    }

    /// <summary>
    /// M10-C04, « au moins » : bas de la partie haute exactement à la hauteur d'une tranche (1 350 mm) : la tranche suit le
    /// haut du corps ; un millimètre plus haut, elle reste sur le bas et seule la dernière tranche est décalée.
    /// </summary>
    [Theory]
    [InlineData(1349, 2)]
    [InlineData(1350, 2)]
    [InlineData(1351, 1)]
    public void ASliceExactlyAtTheBottomOfTheUpperPart_FollowsIt(int bottom, int shiftedSlices)
    {
        UnitProfile profile = LeanKit.With(LeanKit.StandingLean with { UpperBottomMm = bottom }, null);
        BattleUnitSetup setup = LeanKit.Soldier("P1", Side.Player, 5, 5, Direction.N, Posture.Standing, Lean.Right, profile);
        AssertGeometry(setup, $"bas à {bottom} mm");
        var points = BodyGeometry.Of(CombatKit.Unit(setup), Cell).ExposurePoints(350);
        Assert.Equal(shiftedSlices, Enumerable.Range(0, 6).Count(slice => points[(3 * slice) + 1].X.CompareTo(7500) != 0));
    }

    // ------------------------------------------------------------------------------------------------
    // Neutre et couché inchangés
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Une unité neutre dont le profil porte des paramètres de penché a la géométrie de la même unité sans paramètres, dans
    /// les trois postures et les huit orientations : une seule partie, le volume de la posture (M7-C02, M8-C04) ; le couché
    /// n'a jamais qu'une partie (PA-8).
    /// </summary>
    [Fact]
    public void NeutralAndProne_KeepTheGeometryOfTheirPosture()
    {
        int compared = 0;
        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            foreach (Direction orientation in Orientations)
            {
                BattleUnitSetup able = LeanKit.Soldier("P1", Side.Player, 5, 5, orientation, posture);
                Assert.Equal(Lean.None, able.Lean);
                AssertGeometry(able, LeanKit.Describe(able));
                BodyGeometry body = BodyGeometry.Of(CombatKit.Unit(able), Cell);
                BodyGeometry plain = BodyGeometry.Of(CombatKit.Unit(CombatKit.Fighter("P1", Side.Player, 5, 5, orientation, posture)), Cell);
                Assert.Single(body.Parts);
                Assert.Equal(Parts(plain), Parts(body));
                Assert.Equal(Key(plain.Eye.X, plain.Eye.Y, plain.Eye.Z), Key(body.Eye.X, body.Eye.Y, body.Eye.Z));
                Assert.Equal(
                    plain.ExposurePoints(350).Select(point => Key(point.X, point.Y, point.Z)),
                    body.ExposurePoints(350).Select(point => Key(point.X, point.Y, point.Z)));
                compared++;
            }
        }

        output.WriteLine($"{compared} états neutres comparés");
    }

    // ------------------------------------------------------------------------------------------------
    // Réflexion gauche/droite
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Réflexion est-ouest (colonne c → C − 1 − c, orientation renversée, droite ↔ gauche) : chaque point du corps penché à
    /// droite a pour image le point correspondant du corps penché à gauche ; les bandes d'exposition s'échangent (gauche ↔
    /// droite) dans chaque tranche.
    /// </summary>
    [Fact]
    public void Mirroring_SwapsLeftAndRight_PointByPoint()
    {
        const int Columns = 11;
        int compared = 0;
        foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
        {
            foreach (Lean lean in new[] { Lean.Left, Lean.Right })
            {
                foreach (Direction orientation in Orientations)
                {
                    BattleUnitSetup setup = LeanKit.Soldier("P1", Side.Player, 3, 6, orientation, posture, lean);
                    BodyGeometry body = BodyGeometry.Of(CombatKit.Unit(setup), Cell);
                    BodyGeometry image = BodyGeometry.Of(CombatKit.Unit(LeanKit.Mirror(setup, Columns)), Cell);
                    Assert.Equal(LeanKit.MirrorKey(body.Eye.X, body.Eye.Y, body.Eye.Z, Columns), Key(image.Eye.X, image.Eye.Y, image.Eye.Z));
                    Assert.Equal(
                        body.AimPoints().Select(point => LeanKit.MirrorKey(point.X, point.Y, point.Z, Columns)).Order(StringComparer.Ordinal),
                        image.AimPoints().Select(point => Key(point.X, point.Y, point.Z)).Order(StringComparer.Ordinal));
                    var points = body.ExposurePoints(350);
                    var images = image.ExposurePoints(350);
                    for (int index = 0; index < 18; index++)
                    {
                        var swapped = images[(3 * (index / 3)) + 2 - (index % 3)];
                        Assert.Equal(LeanKit.MirrorKey(points[index].X, points[index].Y, points[index].Z, Columns), Key(swapped.X, swapped.Y, swapped.Z));
                    }

                    compared++;
                }
            }
        }

        output.WriteLine($"{compared} états réfléchis point par point");
    }

    /// <summary>
    /// Réflexion d'une situation entière : la ferme de la touche 0 et les unités réfléchies donnent les mêmes vues et les mêmes
    /// expositions, dans les deux sens, tireur penché des deux côtés dans les huit orientations, debout et à genou ; les points
    /// exposés eux-mêmes se correspondent.
    /// </summary>
    [Fact]
    public void Mirroring_KeepsSightAndExposure_OnTheFarm()
    {
        TacticalMap map = ObservationScenario.Map();
        TacticalMap mirrored = LeanKit.Mirror(map);
        var sight = SightGeometry.Of(map);
        var mirroredSight = SightGeometry.Of(mirrored);
        (int Column, int Row)[] shooters = [(5, 5), (9, 6), (13, 1)];
        BattleUnitSetup[] targets =
        [
            LeanKit.Soldier("H1", Side.Hostile, 12, 7, Direction.W),
            LeanKit.Soldier("H1", Side.Hostile, 14, 5, Direction.NW, Posture.Kneeling, Lean.Left),
            LeanKit.Soldier("H1", Side.Hostile, 2, 4, Direction.SE, Posture.Standing, Lean.Right),
            LeanKit.Soldier("H1", Side.Hostile, 10, 9, Direction.NE, Posture.Prone),
        ];
        int compared = 0;
        int partial = 0;
        int seen = 0;
        foreach ((int column, int row) in shooters)
        {
            foreach ((Posture posture, Lean lean, Direction orientation) in States())
            {
                BattleUnitSetup shooter = LeanKit.Soldier("P1", Side.Player, column, row, orientation, posture, lean);
                foreach (BattleUnitSetup target in targets)
                {
                    BattleUnit first = CombatKit.Unit(shooter);
                    BattleUnit second = CombatKit.Unit(target);
                    BattleUnit firstImage = CombatKit.Unit(LeanKit.Mirror(shooter, map.Columns));
                    BattleUnit secondImage = CombatKit.Unit(LeanKit.Mirror(target, map.Columns));
                    string context = $"{LeanKit.Describe(shooter)} → {LeanKit.Describe(target)}";
                    int outward = Exposure.ExposedPoints(map, Perception.Eye(first, Cell), second);
                    int inward = Exposure.ExposedPoints(map, Perception.Eye(second, Cell), first);
                    Assert.True(outward == Exposure.ExposedPoints(mirrored, Perception.Eye(firstImage, Cell), secondImage), context);
                    Assert.True(inward == Exposure.ExposedPoints(mirrored, Perception.Eye(secondImage, Cell), firstImage), context);
                    Assert.True(Perception.Sees(map, first, second) == Perception.Sees(mirrored, firstImage, secondImage), context);
                    Assert.True(Perception.Sees(map, second, first) == Perception.Sees(mirrored, secondImage, firstImage), context);
                    Assert.Equal(
                        Exposure.Points(second, Cell).Where(point => !sight.IsBlocked(Perception.Eye(first, Cell), point))
                            .Select(point => LeanKit.MirrorKey(point.X, point.Y, point.Z, map.Columns)).Order(StringComparer.Ordinal),
                        Exposure.Points(secondImage, Cell).Where(point => !mirroredSight.IsBlocked(Perception.Eye(firstImage, Cell), point))
                            .Select(point => Key(point.X, point.Y, point.Z)).Order(StringComparer.Ordinal));
                    compared++;
                    partial += outward is > 0 and < 18 || inward is > 0 and < 18 ? 1 : 0;
                    seen += Perception.Sees(map, first, second) ? 1 : 0;
                }
            }
        }

        output.WriteLine($"{compared} couples réfléchis, dont {partial} à exposition partielle et {seen} vus");
        Assert.True(partial >= 30 && seen >= 30, $"Couverture insuffisante : {partial} expositions partielles, {seen} vues.");
    }

    private static IEnumerable<(Posture Posture, Lean Lean, Direction Orientation)> States() =>
        from posture in new[] { Posture.Standing, Posture.Kneeling }
        from lean in new[] { Lean.Left, Lean.Right }
        from orientation in Orientations
        select (posture, lean, orientation);

    // ------------------------------------------------------------------------------------------------
    // Portée visuelle, de l'œil penché au corps penché
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// La portée se compte de l'œil penché aux points visés penchés (M7-C06, M10-C03, M10-C04). Observateur en (1,5), face au nord,
    /// champ de 270°, penché à droite (vers l'est) ; cible à 13 cases à l'est, face au nord, penchée à gauche (vers l'ouest) : le coin visé
    /// le plus proche est à 19 500 − 600 − 750 = 18 150 mm vers l'est, 300 mm de côté et 150 mm plus haut, soit
    /// √329 535 000 ≈ 18 153,1 mm. Vue à 18 154 mm de portée, non à 18 153 ; un seul des deux au neutre : hors de portée.
    /// </summary>
    [Theory]
    [InlineData(18154, Lean.Right, Lean.Left, true)]
    [InlineData(18153, Lean.Right, Lean.Left, false)]
    [InlineData(18154, Lean.None, Lean.Left, false)]
    [InlineData(18154, Lean.Right, Lean.None, false)]
    public void Range_IsCountedFromTheLeanedEyeToTheLeanedBody(int rangeMm, Lean observerLean, Lean targetLean, bool seen)
    {
        TacticalMap map = CombatKit.Open(16, 11);
        UnitProfile profile = LeanKit.Infantry with { FieldOfViewDegrees = 270, ViewRangeMm = rangeMm };
        BattleUnitSetup observer = LeanKit.Soldier("P1", Side.Player, 1, 5, Direction.N, lean: observerLean, profile: profile);
        BattleUnitSetup target = LeanKit.Soldier("H1", Side.Hostile, 14, 5, Direction.N, lean: targetLean);
        Assert.Equal(seen, new LeanOracle(map).Sees(LeanKit.Of(observer), LeanKit.Of(target)));
        Assert.Equal(seen, Perception.Sees(map, CombatKit.Unit(observer), CombatKit.Unit(target)));
        Assert.Equal(seen ? "Sight" : null, CombatKit.Bases(CombatKit.Start(map, [observer, target]), Side.Player, "H1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Données publiées : volume et position d'observation affichés
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Données destinées au futur rendu (M10-I03, C1) : volumes et position d'observation rendus par la surface publique pour
    /// l'unité de son propre camp, égaux à l'oracle converti pour l'affichage, à 10⁻⁶ mm près (seule tolérance, propre aux
    /// valeurs d'affichage en virgule flottante).
    /// </summary>
    [Fact]
    public void PublishedVolumesAndEye_AreThoseOfTheOracle()
    {
        var oracle = new LeanOracle(CombatKit.Open(11, 11));
        foreach ((Posture posture, Lean lean, Direction orientation) in States())
        {
            BattleUnitSetup setup = LeanKit.Soldier("P1", Side.Player, 5, 4, orientation, posture, lean);
            KnownUnit known = CombatKit.Own(Battle(setup), "P1");
            Assert.Equal(lean, known.Lean);
            IReadOnlyList<BodyVolume> volumes = BattleRules.BodyVolumes(known, Cell);
            OraclePart[] parts = oracle.Parts(LeanKit.Of(setup));
            Assert.Equal(parts.Length, volumes.Count);
            for (int index = 0; index < parts.Length; index++)
            {
                Assert.Equal(parts[index].BottomMm, volumes[index].BottomMm, 1e-6);
                Assert.Equal(parts[index].TopMm, volumes[index].TopMm, 1e-6);
                Assert.Equal(4, volumes[index].Corners.Count);
                foreach (Vec vertex in parts[index].Vertices)
                {
                    Assert.Contains(volumes[index].Corners, corner =>
                        Math.Abs(corner.XMm - ObservationKit.Display(vertex.X)) < 1e-6 && Math.Abs(corner.YMm - ObservationKit.Display(vertex.Y)) < 1e-6);
                }
            }

            Point3 eye = oracle.Eye(LeanKit.Of(setup));
            ObservationPoint shown = Assert.NotNull(BattleRules.ObservationPoint(known, Cell));
            Assert.Equal(ObservationKit.Display(eye.X), shown.XMm, 1e-6);
            Assert.Equal(ObservationKit.Display(eye.Y), shown.YMm, 1e-6);
            Assert.Equal(ObservationKit.Display(eye.Z), shown.HeightMm, 1e-6);
        }
    }
}
