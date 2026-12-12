using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.ObservationKit;
using EnginePoint = Bastion.Simulation.Movement.Geometry.Point3;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Concordance de l'emprise couchée dans le moteur (décision du propriétaire du 12 décembre 2026, transcription
/// <c>docs/mandates/BASTION-MANDAT-LOT-1T-v1.0-CORRECTION-EMPRISE-COUCHEE-transcription.md</c>) : un personnage couché du
/// profil expérimental a une emprise de 600 mm de largeur, 1 800 mm de profondeur et 500 mm de hauteur (gabarit confirmé le 12 décembre 2026, dernières observations du LOT-1T, §1 : il dépasse de 150 mm devant et derrière en orientation cardinale), et « la longueur du
/// corps doit suivre l'orientation du personnage » ; cette cohérence vaut aussi pour les corps morts ou inconscients
/// couchés. Tests d'acceptation écrits par un agent distinct du développeur de la correction, depuis l'énoncé du propriétaire
/// et la convention A8 (MEC-0003 ; MEC-0007, section 6), sans recopier le code du moteur.
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud, z vers le haut ; centre de la case (c, l) en (1 500·c, 1 500·l) mm. A8 : la largeur
/// est perpendiculaire à la face, la profondeur lui est parallèle. Les vecteurs unitaires « avant » (la face) et « droite »
/// de chaque orientation sont écrits à la main ci-dessous (N = (0, −1), puis sens horaire par huitièmes de tour ; droite =
/// avant tourné d'un quart de tour horaire). Les sommets attendus d'un corps couché sont donc centre ± 900·avant ±
/// 300·droite, exacts dans ℚ(√2) pour une orientation diagonale. Aucune virgule flottante, aucune tolérance : toute
/// comparaison passe par <c>CompareTo</c> (<see cref="ExactAssert"/> en donne la raison).
/// </para>
/// <para>
/// Couvert ici, côté moteur : données (profils et corps couchés des scénarios d'essai), emprise physique, œil et points
/// visés (M7-C02, contre-vérifiés par l'oracle indépendant <see cref="ObservationOracle"/>), collisions et contact entre
/// unités, contre le terrain fixe, pendant une marche et en se couchant, rotation dans les huit orientations (M7-C04),
/// corps morts ou inconscients avec et sans profil, vue d'une cible couchée par les coins de sa longueur. Le dessin et le
/// cadre de sélection du client Godot relèvent d'un autre agent ; ici, on vérifie seulement que la vue publique (case,
/// orientation, largeur, profondeur), dont le client tire son dessin, désigne exactement l'emprise que le moteur heurte.
/// </para>
/// </remarks>
public class ProneFootprintConcordanceTests
{
    private const int Cell = 1500;

    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction SE = Direction.SE;
    private const Direction S = Direction.S;
    private const Direction SW = Direction.SW;
    private const Direction W = Direction.W;
    private const Direction NW = Direction.NW;

    private static readonly Direction[] Headings = [N, NE, E, SE, S, SW, W, NW];

    /// <summary>Le profil expérimental « fantassin » du scénario d'observation (contrat §2), tel que les tests le partagent.</summary>
    private static readonly UnitProfile Infantry = ObservationScenario.Infantry;

    /// <summary>√2 / 2, exact.</summary>
    private static readonly Surd HalfRoot2 = new(Rational.Zero, Rational.Half);

    // ------------------------------------------------------------------------------------------------
    // Attendus écrits à la main
    // ------------------------------------------------------------------------------------------------

    private static Vec V(Surd x, Surd y) => new(x, y);

    /// <summary>Vecteur unitaire « avant » (face) : N = (0, −1), puis sens horaire par huitièmes de tour.</summary>
    private static Vec Ahead(Direction heading) => heading switch
    {
        Direction.N => V(0, -1),
        Direction.NE => V(HalfRoot2, -HalfRoot2),
        Direction.E => V(1, 0),
        Direction.SE => V(HalfRoot2, HalfRoot2),
        Direction.S => V(0, 1),
        Direction.SW => V(-HalfRoot2, HalfRoot2),
        Direction.W => V(-1, 0),
        Direction.NW => V(-HalfRoot2, -HalfRoot2),
        _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Orientation inconnue."),
    };

    /// <summary>Vecteur unitaire « droite » : l'avant tourné d'un quart de tour horaire (face au nord, la droite est l'est).</summary>
    private static Vec RightOf(Direction heading) => heading switch
    {
        Direction.N => V(1, 0),
        Direction.NE => V(HalfRoot2, HalfRoot2),
        Direction.E => V(0, 1),
        Direction.SE => V(-HalfRoot2, HalfRoot2),
        Direction.S => V(-1, 0),
        Direction.SW => V(-HalfRoot2, -HalfRoot2),
        Direction.W => V(0, -1),
        Direction.NW => V(HalfRoot2, -HalfRoot2),
        _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Orientation inconnue."),
    };

    private static Vec Center(GridPosition cell) => V((long)cell.Column * Cell, (long)cell.Row * Cell);

    /// <summary>Sommets attendus d'une emprise largeur × profondeur (A8) : centre ± (profondeur/2)·avant ± (largeur/2)·droite.</summary>
    private static Vec[] Corners(GridPosition cell, Direction heading, int widthMm, int depthMm)
    {
        Vec center = Center(cell);
        Vec along = Ahead(heading) * Rational.Of(depthMm, 2);
        Vec across = RightOf(heading) * Rational.Of(widthMm, 2);
        return [center + along + across, center + along - across, center - along - across, center - along + across];
    }

    /// <summary>Sommets attendus d'un corps couché du gabarit confirmé du propriétaire : centre ± 900·avant ± 300·droite.</summary>
    private static Vec[] Lying(GridPosition cell, Direction heading)
    {
        Vec center = Center(cell);
        Vec along = Ahead(heading) * 900;
        Vec across = RightOf(heading) * 300;
        return [center + along + across, center + along - across, center - along - across, center - along + across];
    }

    /// <summary>
    /// Relation attendue, calculée à la main, entre un corps couché en (1,1) et un voisin en (2,1), orienté N, de 600 mm de
    /// profondeur et de largeur donnée : bord ouest du voisin à 1 500 − largeur/2 mm à l'est du centre du corps (900 pour
    /// 1 200 mm, 700 pour 1 600 mm). Le corps porte vers l'est à 300 mm face N ou S, à 900 mm face E ou W, à 300 + 300√2 ≈
    /// 724,3 mm en diagonale (son coin le plus à l'est, à 600√2 ≈ 848,5 mm, est à y = ∓300√2 ≈ ∓424 mm, hors de la bande de ±300
    /// du voisin ; dans cette bande, son bord est à x = 300√2 − y, soit 300 + 300√2 en y = −300) ; dans chaque cas, ses points les plus à l'est sont à une ordonnée strictement
    /// comprise dans celles du voisin (± 300), ou les couvrent : la comparaison en x décide.
    /// </summary>
    private static string ExpectedRelation(int neighbourWidthMm, Direction heading)
    {
        Surd reach = heading switch
        {
            Direction.N or Direction.S => 300,
            Direction.E or Direction.W => 900,
            _ => new Surd(300, 300),
        };
        int sign = reach.CompareTo(1500 - (neighbourWidthMm / 2));
        return sign < 0 ? "séparés" : sign == 0 ? "contact" : "chevauchement";
    }

    // ------------------------------------------------------------------------------------------------
    // Lecture du moteur et comparaisons exactes
    // ------------------------------------------------------------------------------------------------

    private static TacticalMap Open(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    /// <summary>Bataille créée sans erreur, non commencée (la perception est calculée dès la création, M7-C09).</summary>
    private static BattleState Created(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleCreation creation = BattleRules.Create(NewScenario(map, units));
        Assert.True(creation.Succeeded, "Création refusée : " + BattleTestData.Describe(creation.Errors));
        return creation.State!;
    }

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id == Id(id));

    /// <summary>Emprise physique d'une unité de l'état, telle que le moteur l'emploie pour les collisions et le contact.</summary>
    private static ConvexPolygon Shape(BattleUnit unit) => UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, Cell);

    private static ConvexPolygon Shape(BattleUnitSetup unit) => UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, Cell);

    private static string Relation(ConvexPolygon first, ConvexPolygon second) =>
        UnitFootprints.Overlap(first, second) ? "chevauchement" : UnitFootprints.Meet(first, second) ? "contact" : "séparés";

    private static string OracleText(OracleRelation relation) => relation switch
    {
        OracleRelation.Overlap => "chevauchement",
        OracleRelation.Contact => "contact",
        _ => "séparés",
    };

    private static (int Width, int Depth, int Height) Dimensions(UnitBody body) => (body.WidthMm, body.DepthMm, body.HeightMm);

    private static bool Same(Vec first, Vec second) => first.X.CompareTo(second.X) == 0 && first.Y.CompareTo(second.Y) == 0;

    private static string Text(Vec point) => $"({point.X} ; {point.Y})";

    private static string Text(IEnumerable<Vec> points) => string.Join(" ", points.Select(Text));

    /// <summary>Les sommets obtenus sont exactement les quatre attendus, chacun une fois, dans un ordre quelconque.</summary>
    private static void AssertCorners(IReadOnlyList<Vec> expected, IReadOnlyList<Vec> actual, string what)
    {
        bool same = actual.Count == expected.Count && expected.All(corner => actual.Count(vertex => Same(vertex, corner)) == 1);
        Assert.True(same, $"{what} : sommets attendus {Text(expected)}, obtenus {Text(actual)}.");
    }

    /// <summary>
    /// Points visés du moteur (M7-C02) d'un corps couché : centre du dessus à 500 mm, centre à mi-hauteur à 250 mm, puis les
    /// quatre coins du dessus, qui sont les sommets attendus de l'emprise, à 500 mm.
    /// </summary>
    private static void AssertEngineAimPoints(EnginePoint[] points, GridPosition cell, Direction heading, string what)
    {
        Assert.True(points.Length == 6, $"{what} : {points.Length} points visés au lieu de 6.");
        Vec center = Center(cell);
        (string Name, Rational Height)[] axis = [("centre du dessus", 500), ("centre à mi-hauteur", 250)];
        for (int index = 0; index < 2; index++)
        {
            EnginePoint point = points[index];
            Assert.True(
                Same(V(point.X, point.Y), center) && point.Z.CompareTo(axis[index].Height) == 0,
                $"{what}, {axis[index].Name} : attendu {Text(center)} à {axis[index].Height} mm, obtenu {Text(V(point.X, point.Y))} à {point.Z} mm.");
        }

        Assert.All(points.Skip(2), point => Assert.True(point.Z.CompareTo(500) == 0, $"{what} : coin du dessus à {point.Z} mm au lieu de 500."));
        AssertCorners(Lying(cell, heading), points.Skip(2).Select(point => V(point.X, point.Y)).ToArray(), what + ", coins du dessus");
    }

    // ================================================================================================
    // 1. Données
    // ================================================================================================

    /// <summary>
    /// Données corrigées : le profil couché du fantassin et du civil du scénario d'observation vaut 600 × 1 800 × 500, yeux
    /// à 350 mm ; les unités couchées de ce scénario (H4, consciente, et C1, morte) ont ce volume ; les corps couchés des
    /// données d'I3 (<see cref="HiddenKit"/>, <see cref="BattleTestData"/> et la bataille principale du §3.6) aussi.
    /// </summary>
    [Fact]
    public void Data_ProneProfileAndLyingBodiesOfTheTestScenarios_Are600Wide1800Deep500High()
    {
        foreach (UnitProfile profile in new[] { ObservationScenario.Infantry, ObservationScenario.Civilian })
        {
            Assert.Equal((600, 1800, 500, 350), (profile.Prone.Body.WidthMm, profile.Prone.Body.DepthMm, profile.Prone.Body.HeightMm, profile.Prone.EyeHeightMm));
        }

        BattleUnitSetup[] observation = ObservationScenario.Units().Where(unit => unit.Posture == Posture.Prone).ToArray();
        Assert.Equal(["C1", "H4"], observation.Select(unit => unit.Id.Value).Order(StringComparer.Ordinal));
        Assert.All(observation, unit => Assert.Equal((600, 1800, 500), Dimensions(unit.Body)));

        Assert.Equal((600, 1800, 500), Dimensions(HiddenKit.Lying));
        Assert.Equal((600, 1800, 500), Dimensions(HiddenKit.Corpse("X", 0, 0, N).Body));
        Assert.Equal((600, 1800, 500), Dimensions(BattleTestData.Prone));
        BattleUnitSetup[] main = BattleTestData.MainBattle().Units.Where(unit => unit.Posture == Posture.Prone).ToArray();
        Assert.Equal(["H4", "N2", "P4", "P5"], main.Select(unit => unit.Id.Value).Order(StringComparer.Ordinal));
        Assert.All(main, unit => Assert.Equal((600, 1800, 500), Dimensions(unit.Body)));
    }

    // ================================================================================================
    // 2. Emprise physique
    // ================================================================================================

    /// <summary>
    /// Emprise du moteur d'une unité couchée du profil (<c>UnitFootprints.Pose</c> et <c>UnitFootprints.Polygon</c>), dans
    /// chacune des huit orientations : centre de la case, demi-largeur 300 et demi-profondeur 900 mm, sommets exactement
    /// centre ± 900·avant ± 300·droite ; le grand axe (1 800 mm) est donc celui de l'avant, le petit (600 mm) celui de la
    /// droite.
    /// </summary>
    [Theory]
    [InlineData(Direction.N)]
    [InlineData(Direction.NE)]
    [InlineData(Direction.E)]
    [InlineData(Direction.SE)]
    [InlineData(Direction.S)]
    [InlineData(Direction.SW)]
    [InlineData(Direction.W)]
    [InlineData(Direction.NW)]
    public void Footprint_ProneProfile_IsCentrePlusOrMinus900AheadAnd300Right(Direction heading)
    {
        GridPosition cell = At(2, 3);
        UnitBody body = Infantry.Prone.Body;
        Footprint pose = UnitFootprints.Pose(cell, heading, body, Cell);
        Assert.True(Same(pose.Center, Center(cell)), $"{heading} : centre {Text(pose.Center)}.");
        Assert.True(
            pose.HalfWidth.CompareTo(300) == 0 && pose.HalfDepth.CompareTo(900) == 0 && pose.Heading == heading,
            $"{heading} : demi-largeur {pose.HalfWidth}, demi-profondeur {pose.HalfDepth}, orientation {pose.Heading}.");

        ConvexPolygon polygon = UnitFootprints.Polygon(cell, heading, body, Cell);
        AssertCorners(Lying(cell, heading), polygon.Vertices, $"emprise couchée face {heading}");

        // Étendues : 1 800 mm le long de l'avant, 600 mm le long de la droite.
        Vec center = Center(cell);
        Surd[] along = polygon.Vertices.Select(vertex => (vertex - center).Dot(Ahead(heading))).ToArray();
        Surd[] across = polygon.Vertices.Select(vertex => (vertex - center).Dot(RightOf(heading))).ToArray();
        Assert.True(
            (along.Max() - along.Min()).CompareTo(1800) == 0 && (across.Max() - across.Min()).CompareTo(600) == 0,
            $"{heading} : étendue {along.Max() - along.Min()} le long de l'avant, {across.Max() - across.Min()} le long de la droite.");
    }

    /// <summary>
    /// Mêmes emprises, coordonnées écrites en toutes lettres (garde contre une erreur commune à la table des vecteurs) : en
    /// (1,1), face E, x ∈ [600 ; 2 400] et y ∈ [1 200 ; 1 800] ; face N, x ∈ [1 200 ; 1 800] et y ∈ [600 ; 2 400] ; face NE,
    /// sommets (1 500 + 600√2 ; 1 500 − 300√2), (1 500 + 300√2 ; 1 500 − 600√2), (1 500 − 600√2 ; 1 500 + 300√2) et
    /// (1 500 − 300√2 ; 1 500 + 600√2).
    /// </summary>
    [Fact]
    public void Footprint_FacingEastNorthOrNorthEast_LiteralCorners()
    {
        UnitBody body = Infantry.Prone.Body;
        AssertCorners([V(600, 1200), V(2400, 1200), V(2400, 1800), V(600, 1800)], UnitFootprints.Polygon(At(1, 1), E, body, Cell).Vertices, "face E en (1,1)");
        AssertCorners([V(1200, 600), V(1800, 600), V(1800, 2400), V(1200, 2400)], UnitFootprints.Polygon(At(1, 1), N, body, Cell).Vertices, "face N en (1,1)");
        Surd r = new(Rational.Zero, 150); // 150√2
        AssertCorners(
            [V(1500 + (4 * r), 1500 - (2 * r)), V(1500 + (2 * r), 1500 - (4 * r)), V(1500 - (4 * r), 1500 + (2 * r)), V(1500 - (2 * r), 1500 + (4 * r))],
            UnitFootprints.Polygon(At(1, 1), NE, body, Cell).Vertices,
            "face NE en (1,1)");
    }

    // ================================================================================================
    // 3. Points de perception (M7-C02)
    // ================================================================================================

    /// <summary>
    /// Œil et points visés d'une unité couchée du profil, dans les huit orientations, par le moteur
    /// (<c>Perception.Eye</c>, <c>Perception.AimPoints</c>) puis, contre-vérification indépendante, par l'oracle
    /// (<see cref="ObservationOracle.Eye"/>, <see cref="ObservationOracle.AimPoints"/>) : œil à la tête, 750 mm devant le
    /// centre de la case le long de l'avant, à 350 mm (M7-C02 modifiée par le mandat LOT-1T v1.1, §4), pour le moteur comme
    /// pour l'oracle, mis à jour par les tests d'acceptation du même mandat ; centre du dessus à 500 mm, centre à mi-hauteur
    /// à 250 mm, quatre coins du dessus aux sommets attendus.
    /// </summary>
    [Theory]
    [InlineData(Direction.N)]
    [InlineData(Direction.NE)]
    [InlineData(Direction.E)]
    [InlineData(Direction.SE)]
    [InlineData(Direction.S)]
    [InlineData(Direction.SW)]
    [InlineData(Direction.W)]
    [InlineData(Direction.NW)]
    public void PerceptionPoints_ProneProfile_FollowTheOrientation_EngineAndOracle(Direction heading)
    {
        TacticalMap map = Open(4, 5);
        GridPosition cell = At(1, 2);
        BattleUnitSetup setup = Member("P", Side.Player, 1, 2, heading, Infantry, Posture.Prone);
        BattleUnit unit = Real(Created(map, setup), "P");
        Vec center = Center(cell);

        Vec head = center + (Ahead(heading) * 750);
        EnginePoint eye = Perception.Eye(unit, Cell);
        Assert.True(Same(V(eye.X, eye.Y), head) && eye.Z.CompareTo(350) == 0, $"{heading} : œil du moteur en {Text(V(eye.X, eye.Y))} à {eye.Z} mm.");
        AssertEngineAimPoints(Perception.AimPoints(unit, Cell), cell, heading, $"moteur, face {heading}");

        var oracle = new ObservationOracle(map);
        ObservedUnit observed = ObservedUnit.From(setup);
        Point3 oracleEye = oracle.Eye(observed);
        Assert.True(Same(V(oracleEye.X, oracleEye.Y), head) && oracleEye.Z.CompareTo(350) == 0, $"{heading} : œil de l'oracle {oracleEye}.");
        (string Name, Point3 Position)[] points = oracle.AimPoints(observed);
        Assert.Equal(["dessus", "mi-hauteur", "coin 0", "coin 1", "coin 2", "coin 3"], points.Select(point => point.Name));
        Assert.True(Same(V(points[0].Position.X, points[0].Position.Y), center) && points[0].Position.Z.CompareTo(500) == 0, $"{heading} : oracle, dessus {points[0].Position}.");
        Assert.True(Same(V(points[1].Position.X, points[1].Position.Y), center) && points[1].Position.Z.CompareTo(250) == 0, $"{heading} : oracle, mi-hauteur {points[1].Position}.");
        Assert.All(points.Skip(2), point => Assert.True(point.Position.Z.CompareTo(500) == 0, $"{heading} : oracle, {point.Name} {point.Position}."));
        AssertCorners(Lying(cell, heading), points.Skip(2).Select(point => V(point.Position.X, point.Position.Y)).ToArray(), $"oracle, face {heading}");
    }

    /// <summary>
    /// Les points visés servent à la vue (M7-C06) : O, debout en (0,1) face à l'est, yeux à 1 650 mm, portée de 5 600 mm
    /// (31 360 000 mm²) ; P couché en (4,1), centre (6 000 ; 1 500). Face N, ses points les plus proches sont les coins
    /// (5 700 ; 600 ou 2 400 ; 500), à d² = 5 700² + 900² + 1 150² = 34 622 500 mm², et le centre du dessus est à
    /// 37 322 500 mm² : hors de portée, P n'est pas vu. Tourné face E (deux huitièmes, 2 TU), sa longueur pointe vers O : coins
    /// (5 100 ; 1 200 ou 1 800 ; 500), à d² = 5 100² + 300² + 1 150² = 27 422 500 mm², dans le champ et à portée : P est vu,
    /// et la vue Hostile le montre face E, 600 × 1 800 × 500. Tourné face S, il ne l'est plus. P ne voit O dans aucune de ces
    /// orientations (O est derrière ou sur son flanc). Attendus confrontés d'abord à l'oracle.
    /// </summary>
    [Fact]
    public void Sight_AProneTargetIsReachedThroughTheCornersOfItsLength_RotationShowsThenHidesIt()
    {
        TacticalMap map = Open(6, 3);
        var oracle = new ObservationOracle(map);
        BattleUnitSetup watcher = Member("O", Side.Hostile, 0, 1, E, Custom(rangeMm: 5600, typeName: "guetteur"));
        BattleState state = Start(map, [Member("P", Side.Player, 4, 1, N, Infantry, Posture.Prone), watcher]);
        AssertSides(oracle, state, "", "");

        UnitActionResult east = Turn(state, "P", E);
        Assert.True(east.Accepted, east.Message);
        AssertSides(oracle, east.State, "", "P[Sight]");
        KnownUnit seen = east.State.ViewOf(Side.Hostile).Units.Single(unit => unit.Id == Id("P"));
        Assert.Equal((At(4, 1), E, Posture.Prone, 600, 1800, 500), (seen.Position, seen.Orientation, seen.Posture, seen.WidthMm, seen.DepthMm, seen.HeightMm));

        UnitActionResult south = Turn(east.State, "P", S);
        Assert.True(south.Accepted, south.Message);
        AssertSides(oracle, south.State, "", "");
    }

    // ================================================================================================
    // 4. Collisions et contact, le long du corps et non en travers
    // ================================================================================================

    /// <summary>
    /// P, du Joueur, couché en (1,1), dans les huit orientations ; H, Hostile sans profil, conscient, en (2,1), orienté N,
    /// 1 200 × 600 (bord ouest à 2 400) ou 1 600 × 600 (bord ouest à 2 200). Relation attendue calculée à la main
    /// (<see cref="ExpectedRelation"/>) : face E ou W, le corps va jusqu'à x = 2 400, au contact du premier voisin et dans le
    /// second ; face N ou S, jusqu'à 1 800 seulement, séparé des deux ; en diagonale, jusqu'à 1 500 + 300 + 300√2 ≈ 2 224,3
    /// dans la bande du voisin, séparé du premier et dans le second (le gabarit de 1 800 mm porte moins loin en diagonale,
    /// 724,3 mm, que face E ou W, 900 mm : les deux largeurs sont choisies pour que la diagonale tombe de part et d'autre du
    /// contact). Le moteur (<c>UnitFootprints.Meet</c>, <c>UnitFootprints.Overlap</c>) et l'oracle O2 donnent cette relation. Par
    /// l'API publique : un chevauchement refuse la création (<see cref="BattleSetupErrorCode.ConsciousUnitsOverlap"/>) ; un
    /// contact la laisse passer et donne la source « contact » dans les deux vues (H, sans profil, ne fait que toucher ; P, face
    /// E, voit aussi H) ; séparés, aucune source.
    /// </summary>
    [Fact]
    public void Contact_AlongTheBodyNotAcross_InTheEightOrientations_CreationAndViews()
    {
        var expectedTable = new List<string>();
        var engineTable = new List<string>();
        foreach (int width in new[] { 1200, 1600 })
        {
            foreach (Direction heading in Headings)
            {
                TacticalMap map = Open(5, 3);
                var oracle = new ObservationOracle(map);
                BattleUnitSetup lying = Member("P", Side.Player, 1, 1, heading, Infantry, Posture.Prone);
                BattleUnitSetup neighbour = Member("H", Side.Hostile, 2, 1, N, body: new UnitBody(width, 600m, 1800m));
                string expected = ExpectedRelation(width, heading);
                string engine = Relation(Shape(lying), Shape(neighbour));
                string independent = OracleText(ExactOracles.ClipRelation(oracle.Footprint(ObservedUnit.From(lying)), oracle.Footprint(ObservedUnit.From(neighbour))));
                Assert.True(independent == expected, $"Prémisse contredite par l'oracle O2 ({width}, {heading}) : attendu {expected}, oracle {independent}.");
                expectedTable.Add($"{width}/{heading}:{expected}");
                engineTable.Add($"{width}/{heading}:{engine}");

                BattleCreation creation = BattleRules.Create(NewScenario(map, [lying, neighbour]));
                if (expected == "chevauchement")
                {
                    Assert.Equal([(BattleSetupErrorCode.ConsciousUnitsOverlap, "H,P")], BattleTestData.Signature(creation.Errors));
                    Assert.Null(creation.State);
                    continue;
                }

                Assert.True(creation.Succeeded, $"{width}, {heading} : " + BattleTestData.Describe(creation.Errors));
                string player = expected == "séparés" ? "" : heading == E ? "H[Contact,Sight]" : "H[Contact]";
                AssertSides(oracle, creation.State!, player, expected == "contact" ? "P[Contact]" : "");
            }
        }

        Assert.Equal(expectedTable, engineTable);
    }

    /// <summary>
    /// Se coucher (M7-C03, point 4) allonge le corps dans le sens de l'orientation : P debout en (1,1), à côté de H (Hostile
    /// sans profil, (2,1), orienté N, 1 200 ou 1 600 mm de large). Face E contre H de 1 200 mm (bord à 2 400), se coucher est
    /// accepté au contact : H est alors touché et touche P. Face E contre H de 1 600 mm (bord à 2 200), refusé faute de place,
    /// H étant déjà connu par la vue : rien à révéler, l'état d'entrée est rendu. Face N, accepté dans les deux cas, sans
    /// contact. Le corps couché du moteur et la vue propre (600 × 1 800 × 500, même orientation) concordent.
    /// </summary>
    [Fact]
    public void LyingDown_TheBodyLengthensAlongTheOrientation_ContactAdmittedOverlapRefused()
    {
        foreach (int width in new[] { 1200, 1600 })
        {
            foreach (Direction heading in new[] { E, N })
            {
                TacticalMap map = Open(5, 3);
                var oracle = new ObservationOracle(map);
                BattleState state = Start(map, [Member("P", Side.Player, 1, 1, heading, Infantry), Member("H", Side.Hostile, 2, 1, N, body: new UnitBody(width, 600m, 1800m))]);
                AssertSides(oracle, state, heading == E ? "H[Sight]" : "", "");

                UnitActionResult lie = Adopt(state, "P", Posture.Prone);
                string context = $"{width}, face {heading}";
                if (heading == E && width == 1600)
                {
                    Assert.Equal(ActionRefusal.Blocked, lie.ActionRefusal);
                    Assert.Same(state, lie.State);
                    continue;
                }

                Assert.True(lie.Accepted, $"{context} : {lie.Message}");
                bool touching = heading == E;
                AssertSides(oracle, lie.State, touching ? "H[Contact,Sight]" : "", touching ? "P[Contact]" : "");
                KnownUnit own = Own(lie.State, "P");
                Assert.Equal((heading, Posture.Prone, 600, 1800, 500), (own.Orientation, own.Posture, own.WidthMm, own.DepthMm, own.HeightMm));
                ConvexPolygon body = Shape(Real(lie.State, "P"));
                AssertCorners(Lying(At(1, 1), heading), body.Vertices, context + ", moteur");
                AssertCorners(Corners(own.Position, own.Orientation, own.WidthMm, own.DepthMm), body.Vertices, context + ", vue propre");
            }
        }
    }

    /// <summary>
    /// Terrain fixe (contrôle de MEC-0003 appelé à la création et au changement de posture) : mur épais sur l'arête est de
    /// (1,1), de 900 mm (face ouest à 1 800) ou de 1 000 mm (face ouest à 1 750), y ∈ [750 ; 2 250]. Gabarit couché de
    /// 1 800 mm : il dépasse de 150 mm de sa case face E ou W (jusqu'à x = 2 400), donc touche l'arête est de sa case, et aucun
    /// mur d'arête, même mince, ne le laisse passer ; la limite exacte de contact se lit désormais sur l'axe court (300 mm de
    /// part et d'autre), d'où ces épaisseurs (l'ancien essai de 300 et 400 mm la lisait sur l'axe long, à 1 200 mm). Couché du
    /// profil en (1,1), face N ou S (jusqu'à x = 1 800) : admis au contact du mur de 900, refusé contre celui de 1 000
    /// (<see cref="BattleSetupErrorCode.FootprintOverlapsFixedObstacle"/>) ; face E ou W (jusqu'à 2 400) et en diagonale (jusqu'à
    /// ≈ 2 348) : refusé contre les deux. Se coucher face E contre le mur de 900 mm est refusé faute de place, état d'entrée
    /// rendu ; face N, accepté (au contact).
    /// </summary>
    [Fact]
    public void FixedObstacle_TheLongAxisFollowsTheOrientation_AtCreationAndWhenLyingDown()
    {
        foreach (int thickness in new[] { 900, 1000 })
        {
            TacticalMap map = new TacticalMapBuilder(4, 3, 1500m).AddWall(At(1, 1), E, new WallType("épais", thickness)).Build();
            foreach (Direction heading in Headings)
            {
                bool free = (heading is N or S) && thickness == 900;
                BattleCreation creation = BattleRules.Create(NewScenario(map, [Member("P", Side.Player, 1, 1, heading, Infantry, Posture.Prone)]));
                if (free)
                {
                    Assert.True(creation.Succeeded, $"mur de {thickness}, face {heading} : " + BattleTestData.Describe(creation.Errors));
                }
                else
                {
                    Assert.Equal([(BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "P")], BattleTestData.Signature(creation.Errors));
                }
            }
        }

        TacticalMap thick = new TacticalMapBuilder(4, 3, 1500m).AddWall(At(1, 1), E, new WallType("épais", 900m)).Build();
        BattleState facingEast = Start(thick, [Member("P", Side.Player, 1, 1, E, Infantry)]);
        UnitActionResult blocked = Adopt(facingEast, "P", Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, blocked.ActionRefusal);
        Assert.Same(facingEast, blocked.State);
        UnitActionResult facingNorth = Adopt(Start(thick, [Member("P", Side.Player, 1, 1, N, Infantry)]), "P", Posture.Prone);
        Assert.True(facingNorth.Accepted, facingNorth.Message);
    }

    /// <summary>
    /// Volumes de collision pendant une marche (M6-C09, M6-C10) : M, du Joueur, sans profil, 2 400 × 600 orienté N en (2,2)
    /// (x ∈ [1 800 ; 4 200]), fait un pas vers (2,1). H, Hostile caché, couché du profil en (1,1). Face N, H va jusqu'à
    /// x = 1 800 : le pas glisse le long de lui, au contact, et M, arrivé, le touche au repos. Face E, H va jusqu'à
    /// x = 2 400 et couvre y ∈ [1 200 ; 1 800] : le pas le chevaucherait, il est refusé et H est révélé par obstruction ; M
    /// reste en (2,2).
    /// </summary>
    [Fact]
    public void Walk_BesideAHiddenProneUnit_CollidesAlongItsBody()
    {
        foreach (Direction heading in new[] { N, E })
        {
            TacticalMap map = Open(5, 4);
            BattleState state = Start(map, [Member("M", Side.Player, 2, 2, N, body: new UnitBody(2400m, 600m, 1800m)), Member("H", Side.Hostile, 1, 1, heading, Infantry, Posture.Prone)]);
            Assert.Equal("", Known(state));
            WalkResult walk = Walk(state, "M", At(2, 1));
            Assert.True(walk.Accepted, walk.Message);
            Assert.True(walk.Steps.Count == 1, $"face {heading} : {walk.Steps.Count} pas.");
            if (heading == N)
            {
                Assert.True(walk.Steps[0].Outcome.Accepted, walk.Message);
                Assert.Equal(At(2, 1), Own(walk.State, "M").Position);
                AssertSides(new ObservationOracle(map), walk.State, "H[Contact]");
            }
            else
            {
                Assert.False(walk.Steps[0].Outcome.Accepted, walk.Message);
                Assert.Equal(At(2, 2), Own(walk.State, "M").Position);
                Assert.Equal("H[Obstruction]", Known(walk.State));
            }
        }
    }

    // ================================================================================================
    // 5. Rotation (M7-C04)
    // ================================================================================================

    /// <summary>
    /// Un soldat couché du profil, en terrain libre, pivote d'un huitième de tour à la fois dans les huit orientations, dans
    /// le sens horaire puis dans le sens antihoraire : chaque pivot est accepté (1 TU, sens du plus court chemin) ;
    /// l'orientation de l'état et de la vue suit ; l'emprise du moteur et les points visés suivent ; la vue propre
    /// (case, orientation, 600 × 1 800 × 500) désigne exactement l'emprise du moteur.
    /// </summary>
    [Fact]
    public void Rotation_EighthByEighth_InTheEightOrientations_StateFootprintAndAimPointsFollow()
    {
        BattleState state = Start(Open(3, 3), [Member("P", Side.Player, 1, 1, N, Infantry, Posture.Prone)]);
        int tu = 60;
        (Direction[] Tour, RotationSense Sense)[] tours =
        [
            ([NE, E, SE, S, SW, W, NW, N], RotationSense.Clockwise),
            ([NW, W, SW, S, SE, E, NE, N], RotationSense.CounterClockwise),
        ];
        foreach ((Direction[] tour, RotationSense sense) in tours)
        {
            foreach (Direction heading in tour)
            {
                UnitActionResult turn = Turn(state, "P", heading);
                Assert.True(turn.Accepted, $"vers {heading} : {turn.Message}");
                Assert.Equal((sense, (StepCost?)new StepCost(1, 0)), (turn.Rotation, turn.Cost));
                state = turn.State;
                tu--;

                KnownUnit own = Own(state, "P");
                Assert.Equal((At(1, 1), heading, Posture.Prone, 600, 1800, 500, tu), (own.Position, own.Orientation, own.Posture, own.WidthMm, own.DepthMm, own.HeightMm, own.Resources!.Tu));
                BattleUnit real = Real(state, "P");
                Assert.Equal(heading, real.Orientation);
                ConvexPolygon body = Shape(real);
                AssertCorners(Lying(At(1, 1), heading), body.Vertices, $"après le pivot vers {heading}");
                AssertCorners(Corners(own.Position, own.Orientation, own.WidthMm, own.DepthMm), body.Vertices, $"vue propre, face {heading}");
                AssertEngineAimPoints(Perception.AimPoints(real, Cell), At(1, 1), heading, $"points visés après le pivot vers {heading}");
            }
        }
    }

    /// <summary>
    /// Pivot N → NE (un huitième, horaire) d'un corps couché, refusé faute de place parce que ses 1 800 mm s'allongeraient vers
    /// un voisin, alors qu'un corps en travers (1 200 × 600) passerait ; et le cas inverse. Voisin H,
    /// Hostile déclaré, sans profil, 2 300 × 2 300 orienté N.
    /// (A) H en (2,1) : x ∈ [1 850 ; 4 150], y ∈ [350 ; 2 650] ; P en (1,2), centre (1 500 ; 3 000). Face NE, le bout du
    /// corps, à 900 mm devant le centre, est en (1 500 + 450√2 ; 3 000 − 450√2) ≈ (2 136 ; 2 364), dans H : refus, état
    /// d'entrée rendu. Un corps en travers ne porte qu'à 300 mm devant lui : pour tout angle de 0 à 45°, un de ses points
    /// au-delà de y = 2 650 vers le nord serait à moins de 350 mm à l'est du centre ; il passe.
    /// (B) H en (2,2) : x et y ∈ [1 850 ; 4 150] ; P en (1,1). Face NE, le corps en travers porte sa largeur de 1 200 mm vers
    /// le sud-est, jusqu'à (1 500 + 300√2 ; 1 500 + 300√2) ≈ (1 924 ; 1 924), dans H : refusé ; le corps couché du profil n'a
    /// que 300 mm de ce côté et passe.
    /// </summary>
    [Fact]
    public void Rotation_RefusedWhenTheLongBodyWouldReachTheNeighbour_TransverseBodyBehavesTheOtherWay()
    {
        UnitProfile transverse = Custom(prone: new UnitBody(1200m, 600m, 500m), typeName: "en travers");
        UnitBody block = new(2300m, 2300m, 1800m);
        TacticalMap map = Open(5, 4);
        DeclaredKnowledge declared = new(Side.Player, Id("H"));

        // (A) Voisin au nord-est.
        Vec tip = Center(At(1, 2)) + (Ahead(NE) * 900);
        Assert.True(tip.X.CompareTo(1850) > 0 && tip.X.CompareTo(4150) < 0 && tip.Y.CompareTo(350) > 0 && tip.Y.CompareTo(2650) < 0, $"Prémisse : bout du corps {Text(tip)}.");
        BattleUnitSetup northEast = Member("H", Side.Hostile, 2, 1, N, body: block);
        BattleState a = Start(map, [Member("P", Side.Player, 1, 2, N, Infantry, Posture.Prone), northEast], declared);
        UnitActionResult refused = Turn(a, "P", NE);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        Assert.Same(a, refused.State);
        Assert.Equal(N, Real(refused.State, "P").Orientation);
        UnitActionResult acrossA = Turn(Start(map, [Member("P", Side.Player, 1, 2, N, transverse, Posture.Prone), northEast], declared), "P", NE);
        Assert.True(acrossA.Accepted, "(A) corps en travers : " + acrossA.Message);

        // (B) Voisin au sud-est.
        Vec side = Center(At(1, 1)) + (RightOf(NE) * 600);
        Assert.True(side.X.CompareTo(1850) > 0 && side.Y.CompareTo(1850) > 0 && side.X.CompareTo(4150) < 0 && side.Y.CompareTo(4150) < 0, $"Prémisse : flanc du corps en travers {Text(side)}.");
        BattleUnitSetup southEast = Member("H", Side.Hostile, 2, 2, N, body: block);
        UnitActionResult accepted = Turn(Start(map, [Member("P", Side.Player, 1, 1, N, Infantry, Posture.Prone), southEast], declared), "P", NE);
        Assert.True(accepted.Accepted, "(B) corps du profil : " + accepted.Message);
        Assert.Equal(NE, Real(accepted.State, "P").Orientation);
        BattleState b = Start(map, [Member("P", Side.Player, 1, 1, N, transverse, Posture.Prone), southEast], declared);
        UnitActionResult acrossB = Turn(b, "P", NE);
        Assert.Equal(ActionRefusal.Blocked, acrossB.ActionRefusal);
        Assert.Same(b, acrossB.State);
    }

    // ================================================================================================
    // 6. Corps morts et inconscients couchés
    // ================================================================================================

    /// <summary>
    /// Unité dotée du profil, morte ou inconsciente, couchée : une emprise de 1 200 × 600 × 500 est refusée
    /// (<see cref="BattleSetupErrorCode.BodyInconsistentWithProfile"/>, seule erreur) ; avec celle du profil, la création passe.
    /// Dans les huit orientations, à côté de H (Hostile sans profil, conscient, (2,1), orienté N, bord ouest à 2 400 ou 2 200),
    /// le corps a l'emprise orientée attendue : relation (séparés, contact ou chevauchement, admis pour un corps) du moteur
    /// égale à celle calculée à la main ; H le touche (source « contact » de la vue Hostile) sauf quand ils sont séparés (face N ou S, et
    /// en diagonale contre le plus étroit) ; ses points
    /// visés suivent son orientation. Le corps, inconscient ou mort, ne perçoit rien : vue du Joueur vide.
    /// </summary>
    [Fact]
    public void DeadOrUnconsciousWithProfile_LieWithTheProfileBody_AlongTheirOrientation()
    {
        foreach (UnitCondition condition in new[] { UnitCondition.Dead, UnitCondition.Unconscious })
        {
            BattleUnitSetup across = Member("C", Side.Player, 1, 1, E, Infantry, Posture.Prone, condition, Resources(0, 0), new UnitBody(1200m, 600m, 500m));
            BattleCreation refused = BattleRules.Create(NewScenario(Open(5, 3), [across]));
            Assert.Equal([(BattleSetupErrorCode.BodyInconsistentWithProfile, "C")], BattleTestData.Signature(refused.Errors));

            foreach (int width in new[] { 1200, 1600 })
            {
                foreach (Direction heading in Headings)
                {
                    TacticalMap map = Open(5, 3);
                    string context = $"{condition}, voisin de {width}, face {heading}";
                    BattleUnitSetup corpse = Member("C", Side.Player, 1, 1, heading, Infantry, Posture.Prone, condition, Resources(0, 0));
                    BattleState state = Created(map, corpse, Member("H", Side.Hostile, 2, 1, N, body: new UnitBody(width, 600m, 1800m)));
                    BattleUnit body = Real(state, "C");
                    Assert.Equal((600, 1800, 500), Dimensions(body.Body));
                    AssertCorners(Lying(At(1, 1), heading), Shape(body).Vertices, context);
                    string relation = Relation(Shape(body), Shape(Real(state, "H")));
                    Assert.True(relation == ExpectedRelation(width, heading), $"{context} : relation {relation}, attendue {ExpectedRelation(width, heading)}.");
                    AssertSides(new ObservationOracle(map), state, "", relation == "séparés" ? "" : "C[Contact]");
                    AssertEngineAimPoints(Perception.AimPoints(body, Cell), At(1, 1), heading, context);
                }
            }
        }
    }

    /// <summary>
    /// Corps sans profil des scénarios d'I3 : un corps de <see cref="HiddenKit.Corpse"/> (600 × 1 800 × 500), mort neutre ou
    /// inconscient hostile, en (1,1), a dans les huit orientations l'emprise et les points visés attendus ; un soldat du
    /// Joueur de 1 600 mm de large en (2,1) (bord ouest à 2 200) le touche sauf face N ou S. Les quatre unités couchées de la
    /// bataille principale d'I3 (§3.6 : P4 consciente inapte face E, P5 morte face NE, H4 inconsciente face N, N2 morte face
    /// SE) ont l'emprise orientée attendue.
    /// </summary>
    [Fact]
    public void ProfilelessLyingBodiesOfI3_FollowTheSameOrientedFootprint()
    {
        foreach ((Side side, UnitCondition condition) in new[] { (Side.Neutral, UnitCondition.Dead), (Side.Hostile, UnitCondition.Unconscious) })
        {
            foreach (Direction heading in Headings)
            {
                string context = $"{condition}, face {heading}";
                BattleUnitSetup corpse = HiddenKit.Corpse("Corps", 1, 1, heading, side: side, condition: condition);
                BattleUnitSetup soldier = HiddenKit.Soldier("P", 2, 1, N, new UnitBody(1600m, 600m, 1800m));
                BattleState state = BattleTestData.Created(HiddenKit.Walking(BattleTestData.OpenMap(5, 3), [soldier, corpse]));
                BattleUnit body = Real(state, "Corps");
                Assert.Null(body.Profile);
                AssertCorners(Lying(At(1, 1), heading), Shape(body).Vertices, context);
                AssertEngineAimPoints(Perception.AimPoints(body, Cell), At(1, 1), heading, context);
                Assert.True(HiddenKit.Known(state) == (heading is N or S ? "" : "Corps[Contact]"), $"{context} : « {HiddenKit.Known(state)} ».");
            }
        }

        BattleState main = BattleTestData.Created(BattleTestData.MainBattle());
        BattleUnit[] lying = main.Units.Where(unit => unit.Posture == Posture.Prone).OrderBy(unit => unit.Id.Value, StringComparer.Ordinal).ToArray();
        Assert.Equal(
            [("H4", At(6, 3), N), ("N2", At(1, 1), SE), ("P4", At(1, 2), E), ("P5", At(2, 3), NE)],
            lying.Select(unit => (unit.Id.Value, unit.Position, unit.Orientation)));
        foreach (BattleUnit unit in lying)
        {
            AssertCorners(Lying(unit.Position, unit.Orientation), Shape(unit).Vertices, $"bataille principale, {unit.Id}");
        }
    }
}
