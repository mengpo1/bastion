using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.ObservationKit;
using EnginePoint = Bastion.Simulation.Movement.Geometry.Point3;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation du mandat LOT-1T v1.1 (§4, position des yeux ; §5, rotation directe vers une case ; §9, points 3 à
/// 7 et 9), écrits par un agent distinct du développeur du moteur, depuis MEC-0007 telle qu'annotée le 12 décembre 2026 :
/// M7-C01 (position d'observation configurable par type et posture), M7-C02 modifiée (l'œil est à la position
/// d'observation de la posture courante, décalé depuis le centre de la case vers la face et vers la droite, dans le repère
/// de l'orientation), M7-C04 complétée (orientation désignée par une case), M7-C06 (sommet du champ, origine de la portée et
/// de la ligne de vue : l'œil) et section 6 (fantassin couché : yeux à 350 mm, 750 mm devant le centre du volume ; debout
/// et agenouillé sur l'axe). Depuis l'ancrage par la tête (décision du propriétaire du 12 décembre 2026), le volume couché
/// est centré 750 mm derrière le centre de la case : l'œil couché du fantassin est au centre de sa case.
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud, z vers le haut ; cases de 1 500 mm, centre de la case (c, l) en (1 500·c ;
/// 1 500·l). Face d'une orientation de rang r (θ = r × 45° depuis le nord, sens horaire) : (sin θ ; −cos θ) ; droite :
/// (cos θ ; sin θ). Les attendus sont écrits à la main (coordonnées a + b√2, distances au millimètre, secteurs en degrés) ;
/// chaque vue attendue est d'abord confrontée à l'oracle indépendant (<see cref="ObservationOracle"/>, dont l'œil est
/// calculé sans le cadre d'emprise du moteur), puis au moteur. L'orientation attendue d'une rotation directe est écrite à la
/// main, jamais lue dans <see cref="BattleRules.DirectionToward"/>.
/// </para>
/// <para>
/// <b>Jumeau « ancienne règle ».</b> Pour montrer ce que change le déplacement de l'œil (§9, point 5), une même situation est
/// jouée avec le profil du scénario et avec un jumeau dont l'œil couché est ramené sur l'axe du centre du volume (décalages
/// nuls, position antérieure à la modification de M7-C02 ; le volume couché étant ancré par la tête, ce centre est 750 mm
/// derrière celui de la case, et la tête 750 mm devant lui) : la vue change, dans un sens ou dans l'autre.
/// </para>
/// <para>
/// Les tests de développement du moteur (<see cref="ObservationEyeEngineTests"/>) couvrent la validation des décalages, un
/// cas construit du préfiltre de portée, <see cref="BattleRules.DirectionToward"/> en détail et l'équivalence de base de la
/// rotation directe ; ils ne sont pas repris ici. La parité systématique avec des yeux décalés est dans
/// <see cref="ObservationParityTests"/>.
/// </para>
/// </remarks>
public class ObservationEyeAcceptanceTests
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

    /// <summary>
    /// Profil « fantassin » du scénario (section 6) : couché 600 × 1 800 × 500, ancré par la tête (centre du volume 750 mm
    /// derrière le centre de la case), yeux à 350 mm, 750 mm devant le centre du volume, donc au centre de la case.
    /// </summary>
    private static readonly UnitProfile Infantry = ObservationScenario.Infantry;

    /// <summary>
    /// Gabarit humain couché, 600 × 1 800 × 500, ancré par la tête : de 150 mm devant le centre de sa case à 1 650 mm derrière.
    /// </summary>
    private static readonly UnitBody LyingBody = new(600m, 1800m, 500m, -750m);

    private static readonly UnitBody DeepBody = new(600m, 1400m, 1800m);

    private static TacticalMap Open(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    /// <summary>Le profil donné, avec la position d'observation couchée donnée (hauteur des yeux inchangée).</summary>
    private static UnitProfile WithProneEye(UnitProfile profile, int forwardMm, int lateralMm) =>
        profile with { Prone = profile.Prone with { EyeForwardMm = forwardMm, EyeLateralMm = lateralMm } };

    /// <summary>
    /// Jumeau « ancienne règle » : le même profil, l'œil couché ramené sur l'axe du centre du volume, 750 mm derrière le centre
    /// de la case (le volume couché du profil est ancré par la tête).
    /// </summary>
    private static UnitProfile Centred(UnitProfile profile) => WithProneEye(profile, 0, 0);

    /// <summary>
    /// Corps hostile : mort, sans profil, couché, 600 × 1 800 × 500, la longueur dans le sens de son orientation, ancré par la
    /// tête (<see cref="LyingBody"/>).
    /// </summary>
    private static BattleUnitSetup Corpse(string id, GridPosition cell, Direction heading) =>
        Member(id, Side.Hostile, cell.Column, cell.Row, heading, null, Posture.Prone, UnitCondition.Dead, Resources(0, 0), LyingBody);

    /// <summary>Cible hostile consciente, sans profil (elle ne voit rien), orientée au nord ; 600 × 600 × 1 800 sauf mention.</summary>
    private static BattleUnitSetup Target(string id, int column, int row, UnitBody? body = null) =>
        Member(id, Side.Hostile, column, row, N, body: body);

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id == Id(id));

    private static void AssertPoint(Surd x, Surd y, int z, Surd actualX, Surd actualY, Surd actualZ, string what) =>
        Assert.True(
            x.CompareTo(actualX) == 0 && y.CompareTo(actualY) == 0 && actualZ.CompareTo(z) == 0,
            $"{what} : attendu ({x} ; {y} ; {z}), obtenu ({actualX} ; {actualY} ; {actualZ}).");

    /// <summary>
    /// Deux résultats d'action identiques pour tout ce que le Joueur reçoit (relevé de la surface publique), et dans l'état
    /// physique et les vues des trois camps.
    /// </summary>
    private static void AssertSameAs(BattleState start, UnitActionResult expected, UnitActionResult actual, string context)
    {
        Assert.True(
            BattleTestData.Observe(expected) == BattleTestData.Observe(actual),
            $"{context} : « {actual.Message} » au lieu de « {expected.Message} ».");
        Assert.Equal(ReferenceEquals(start, expected.State), ReferenceEquals(start, actual.State));
        Assert.Equal(Physical(expected.State), Physical(actual.State));
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.Equal(Known(expected.State, side), Known(actual.State, side));
        }
    }

    private static void AssertOwn(BattleState state, string id, GridPosition cell, Direction orientation, Posture posture, int tu, int energy)
    {
        KnownUnit unit = Own(state, id);
        Assert.Equal((cell, orientation, posture, tu, energy), (unit.Position, unit.Orientation, unit.Posture, unit.Resources!.Tu, unit.Resources.Energy));
    }

    private static string Zone(BattleState state, string id)
    {
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
        return BattleTestData.Observe(zone) + string.Concat(zone.Cells.Select(cell => $" {cell}:{BattleTestData.Observe(zone.PathTo(cell))}"));
    }

    // ================================================================================================
    // A. Position d'observation dans les huit orientations (M7-C02 modifiée ; §9, point 3)
    // ================================================================================================

    /// <summary>
    /// Œil couché dans les huit orientations, centre de la case (6,6) en (9 000 ; 9 000). Les décalages de l'œil se comptent
    /// depuis le centre du volume, ancré par la tête : centre de la case − 750·face. Profil du scénario (yeux à 350 mm, 750 mm
    /// vers la face, 0 vers la droite) : (centre − 750·face) + 750·face = centre de la case, (9 000 ; 9 000), dans les huit
    /// orientations. Profil d'essai à décalages de signes opposés (−250 vers la face, 200 vers la droite : œil en arrière et à
    /// droite du centre du volume) : centre − 1 000·face + 200·droite ; face N, (9 200 ; 10 000) ; face NE, (9 000 − 400√2 ;
    /// 9 000 + 600√2) ; face E, (8 000 ; 9 200) ; face SE, (9 000 − 600√2 ; 9 000 − 400√2) ; face W, (10 000 ; 8 800) ; etc.
    /// Attendus écrits à la main dans les données ; égaux, exactement, à l'œil de l'oracle et à celui du moteur
    /// (<c>Perception.Eye</c>, l'œil même de la perception), et, à 10⁻⁶ mm près, à la position d'observation que la vue du
    /// Joueur rend au client (<see cref="BattleRules.ObservationPoint"/>). Dans la même bataille, un soldat debout en (2,2)
    /// et un agenouillé en (10,10), même orientation et même profil, ont l'œil sur l'axe du centre de leur case, à 1 650 et
    /// 1 050 mm (positions antérieures conservées).
    /// </summary>
    [Theory]
    [InlineData(Direction.N, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.NE, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.E, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.SE, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.S, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.SW, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.W, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.NW, 750, 0, 9000, 0, 9000, 0)]
    [InlineData(Direction.N, -250, 200, 9200, 0, 10000, 0)]
    [InlineData(Direction.NE, -250, 200, 9000, -400, 9000, 600)]
    [InlineData(Direction.E, -250, 200, 8000, 0, 9200, 0)]
    [InlineData(Direction.SE, -250, 200, 9000, -600, 9000, -400)]
    [InlineData(Direction.S, -250, 200, 8800, 0, 8000, 0)]
    [InlineData(Direction.SW, -250, 200, 9000, 400, 9000, -600)]
    [InlineData(Direction.W, -250, 200, 10000, 0, 8800, 0)]
    [InlineData(Direction.NW, -250, 200, 9000, 600, 9000, 400)]
    public void Eye_InTheEightOrientations_HandWritten_EqualsOracleEngineAndPlayerView(
        Direction heading, int forwardMm, int lateralMm, long xRational, long xRoot, long yRational, long yRoot)
    {
        UnitProfile profile = (forwardMm, lateralMm) == (750, 0)
            ? Infantry
            : WithProneEye(Infantry, forwardMm, lateralMm) with { TypeName = "essai" };
        Assert.Equal((350, 750, 0, -750), (Infantry.Prone.EyeHeightMm, Infantry.Prone.EyeForwardMm, Infantry.Prone.EyeLateralMm, Infantry.Prone.Body.ForwardOffsetMm));

        TacticalMap map = Open(13, 13);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map,
        [
            Member("P", Side.Player, 6, 6, heading, profile, Posture.Prone),
            Member("D", Side.Player, 2, 2, heading, profile),
            Member("G", Side.Player, 10, 10, heading, profile, Posture.Kneeling),
        ]);

        (string Id, Surd X, Surd Y, int Z)[] expected =
        [
            ("P", new Surd(xRational, xRoot), new Surd(yRational, yRoot), 350),
            ("D", (Surd)3000L, (Surd)3000L, 1650),
            ("G", (Surd)15000L, (Surd)15000L, 1050),
        ];
        foreach ((string id, Surd x, Surd y, int z) in expected)
        {
            string what = $"{id}, face {heading}";
            Point3 independent = oracle.Eye(ObservedUnit.From(Own(state, id)));
            AssertPoint(x, y, z, independent.X, independent.Y, independent.Z, what + ", oracle");
            EnginePoint engine = Perception.Eye(Real(state, id), Cell);
            AssertPoint(x, y, z, engine.X, engine.Y, engine.Z, what + ", moteur");

            ObservationPoint shown = BattleRules.ObservationPoint(Own(state, id), Cell)
                ?? throw new InvalidOperationException($"{what} : aucune position d'observation dans la vue du Joueur.");
            Assert.True(
                Math.Abs(shown.XMm - Display(x)) <= 1e-6 && Math.Abs(shown.YMm - Display(y)) <= 1e-6 && shown.HeightMm == z,
                $"{what}, vue du Joueur : {shown} au lieu de ({Display(x)} ; {Display(y)} ; {z}).");
        }
    }

    /// <summary>
    /// Portée depuis la tête (M7-C06 ; §9, points 3 et 5), dans les huit orientations. P, couché en (6,6), regarde dans
    /// l'orientation h ; un corps hostile C (mort, sans profil, 600 × 1 800 × 500 ancré par la tête, couché face h) est à
    /// 5 cases le long de h (orientation axiale, portée de 6 000 mm) ou à 4 cases en diagonale (portée de 7 200 mm). Ses
    /// points les plus proches sont les deux coins arrière du dessus (les pieds), à 1 650 mm en deçà du centre de sa case le
    /// long de h, à 300 mm de part et d'autre et à 500 mm de haut. Depuis la tête (au centre de la case de P, à 350 mm) :
    /// axial, √(5 850² + 300² + 150²) ≈ 5 860 mm ≤ 6 000 ; diagonal, √((6 000√2 − 1 650)² + 300² + 150²) ≈ 6 844 mm ≤ 7 200 :
    /// C est vu. Depuis le centre du volume (jumeau « ancienne règle », 750 mm derrière la tête) : ≈ 6 609 et ≈ 7 593 mm, hors
    /// de portée. En axial, le préfiltre de portée doit tenir compte de l'ancrage de C : sans lui,
    /// 2 × 7 500 − (600 + 1 800) = 12 600 &gt; 2 × 6 000 écarterait C à tort. Puis rotation directe (§5) : P, tourné d'un
    /// quart de tour à droite de h (C hors du champ), désigne la case de C ; il pivote vers h (2 huitièmes antihoraires, 2 TU)
    /// et C est repéré (vue), la perception étant réévaluée ; le jumeau pivote de même et ne voit rien.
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
    public void Range_FromTheHead_ACorpseAlongTheOrientation_SeenOnlyFromTheHead_AndFoundByRotatingTowardItsCell(Direction heading)
    {
        bool diagonal = (int)heading % 2 == 1;
        int cells = diagonal ? 4 : 5;
        UnitProfile head = Infantry with { ViewRangeMm = diagonal ? 7200 : 6000 };
        UnitProfile centre = Centred(head);
        (int columns, int rows) = heading.Offset();
        GridPosition target = At(6 + (cells * columns), 6 + (cells * rows));
        BattleUnitSetup corpse = Corpse("C", target, heading);
        TacticalMap map = Open(13, 13);
        var oracle = new ObservationOracle(map);

        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 6, heading, head, Posture.Prone), corpse]), "C[Sight]");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 6, heading, centre, Posture.Prone), corpse]), "");

        var away = (Direction)(((int)heading + 2) % 8);
        BattleState turned = Start(map, [Member("P", Side.Player, 6, 6, away, head, Posture.Prone), corpse]);
        AssertSides(oracle, turned, "");
        UnitActionResult toward = Toward(turned, "P", target);
        Assert.Equal(
            (true, (Direction?)heading, RotationSense.CounterClockwise, (StepCost?)new StepCost(2, 0)),
            (toward.Accepted, toward.RequestedOrientation, toward.Rotation, toward.Cost));
        Assert.Equal("C", Ids(toward.Sighted));
        Assert.Equal(["C repérée (vue)."], toward.Events);
        AssertSides(oracle, toward.State, "C[Sight]");
        AssertOwn(toward.State, "P", At(6, 6), heading, Posture.Prone, 58, 100);

        UnitActionResult blind = Toward(Start(map, [Member("P", Side.Player, 6, 6, away, centre, Posture.Prone), corpse]), "P", target);
        Assert.Equal((true, (Direction?)heading), (blind.Accepted, blind.RequestedOrientation));
        Assert.Empty(blind.Sighted);
        AssertSides(oracle, blind.State, "");
    }

    // ================================================================================================
    // B. Champ et portée partent de l'œil (M7-C06 ; §9, point 5)
    // ================================================================================================

    /// <summary>
    /// Champ de 90° (profil du scénario). P, couché face à l'est en (1,1), tête au centre de sa case (1 500 ; 1 500), centre
    /// du volume en (750 ; 1 500). T, Hostile sans profil, de 750 × 750 × 1 800, est en (2,3), centre (3 000 ; 4 500) : depuis
    /// le centre du volume, son coin (3 375 ; 4 125) est exactement sur la limite du champ (2 625 devant, 2 625 de côté : 45°,
    /// comprise), ses autres points dehors : vu. Depuis la tête, tous ses points sont plus de côté que devant (au mieux
    /// 1 875 devant, 2 625 de côté) : hors du champ, non vu. L'œil avancé resserre le champ : vu → non vu. (La première
    /// rédaction, au corps centré sur la case, plaçait une cible de 400 × 400 en (3,3) ; avec l'ancrage, le centre du volume
    /// est sur l'arête de la case, et aucune cible centrée sur une case n'a son centre sur la limite de son champ : T est
    /// rapprochée d'une colonne et élargie pour qu'un coin y tombe.)
    /// </summary>
    [Fact]
    public void Field90_ATargetOnTheLimitFromTheCentre_IsOutsideTheFieldOfTheHead()
    {
        TacticalMap map = Open(6, 6);
        var oracle = new ObservationOracle(map);
        BattleUnitSetup narrow = Target("T", 2, 3, new UnitBody(750m, 750m, 1800m));
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 1, 1, E, Infantry, Posture.Prone), narrow]), "");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 1, 1, E, Centred(Infantry), Posture.Prone), narrow]), "T[Sight]");
    }

    /// <summary>
    /// Champ de 180° (profil d'essai) : une cible juste derrière la tête mais devant le centre du volume. P, couché face à
    /// l'est en (2,1), tête au centre de sa case, x = 3 000, centre du volume en x = 2 250, pieds en x = 1 350. T, Hostile sans
    /// profil de 2 100 × 600 × 1 800 en (1,3), occupe x ∈ [450 ; 2 550] : ses coins est sont 300 mm devant le centre du volume
    /// (dans le demi-plan du centre : vu par l'ancienne règle) mais 450 mm derrière la tête (hors du demi-plan de la tête : non
    /// vu). T2, debout en (3,3), x ∈ [4 200 ; 4 800], est devant les deux : vu. T3, en (0,1), x ≤ 300, derrière le couché : vu
    /// par aucun. (La première rédaction plaçait P en (1,1) et T, de 600 mm, en (1,3) ; avec l'ancrage, le centre du volume de
    /// P en (1,1) serait en x = 750 et aucune cible de 600 mm centrée sur une case n'aurait ses coins est entre lui et la tête :
    /// P est décalé d'une colonne vers l'est, T2 avec lui, et T élargi.)
    /// </summary>
    [Fact]
    public void Field180_ATargetJustBehindTheHeadButAheadOfTheCentre_IsNotSeen()
    {
        TacticalMap map = Open(5, 5);
        var oracle = new ObservationOracle(map);
        UnitProfile wide = Infantry with { TypeName = "essai", FieldOfViewDegrees = 180 };
        BattleUnitSetup[] targets = [Target("T", 1, 3, new UnitBody(2100m, 600m, 1800m)), Target("T2", 3, 3), Target("T3", 0, 1)];
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 2, 1, E, wide, Posture.Prone), .. targets]), "T2[Sight]");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 2, 1, E, Centred(wide), Posture.Prone), .. targets]), "T[Sight] T2[Sight]");
    }

    /// <summary>
    /// Portée depuis l'œil, dans les deux sens (champ de 360°, portée de 8 500 mm, profil d'essai). P, couché face à l'est en
    /// (6,1), tête au centre de sa case (9 000 ; 1 500 ; 350), centre du volume en (8 250 ; 1 500). TA, debout en (11,1),
    /// devant : coin le plus proche (16 200 ; 1 200 ; 1 800) à √(7 200² + 300² + 1 450²) ≈ 7 351 mm de la tête, vu ;
    /// √(7 950² + 300² + 1 450²) ≈ 8 087 mm du centre du volume, vu aussi. TB, debout en (0,1), derrière : coin
    /// (300 ; 1 200 ; 1 800) à √(8 700² + 300² + 1 450²) ≈ 8 825 mm de la tête, hors de portée ; ≈ 8 087 mm du centre du
    /// volume, vu par l'ancienne règle. À portée depuis le centre, hors de portée depuis la tête : vu → non vu. (La première
    /// rédaction, tête à 750 mm devant le centre de la case, plaçait TA en (12,1) avec une portée de 9 000 mm ; la tête étant
    /// désormais au centre de la case, TA est rapprochée d'une colonne et la portée ramenée entre 8 087 et 8 825 mm.)
    /// </summary>
    [Fact]
    public void Range_ATargetBehindTheProne_InRangeOfTheCentreButNotOfTheHead()
    {
        TacticalMap map = Open(13, 3);
        var oracle = new ObservationOracle(map);
        UnitProfile all = Infantry with { TypeName = "essai", FieldOfViewDegrees = 360, ViewRangeMm = 8500 };
        BattleUnitSetup[] targets = [Target("TA", 11, 1), Target("TB", 0, 1)];
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 1, E, all, Posture.Prone), .. targets]), "TA[Sight]");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 1, E, Centred(all), Posture.Prone), .. targets]), "TA[Sight] TB[Sight]");
    }

    // ================================================================================================
    // C. Personnage couché derrière un obstacle (M7-C05, M7-C06 ; §9, points 4 et 5)
    // ================================================================================================

    /// <summary>
    /// La tête voit par-delà l'angle d'un mur ce que le centre du volume ne voyait pas. O, couché face au nord en (1,7), tête
    /// au centre de sa case (1 500 ; 10 500), centre du volume en (1 500 ; 11 250) ; un mur standard sur l'arête est de sa
    /// case occupe x ∈ [2 200 ; 2 300], y ∈ [9 750 ; 11 250]. T, debout sans profil en (4,3), a ses points en
    /// x ∈ [5 700 ; 6 300], y ∈ [4 200 ; 4 800]. Champ de 180° (profil d'essai), pour que T soit dans le champ des deux
    /// positions de l'œil. Depuis le centre du volume, les lignes vers les six points de T coupent la face ouest du mur
    /// (x = 2 200) à y ∈ [10 075 ; ≈ 10 309] : dans le mur, T est masqué. Depuis la tête, elles la coupent à
    /// y ∈ [9 450 ; 9 668,75], au nord de l'extrémité du mur (9 750) : la tête voit T. Sans le mur, les deux voient T. Non vu
    /// → vu. (La première rédaction plaçait T en (7,3), pour une tête à 750 mm devant le centre de la case ; la tête étant
    /// désormais au centre de la case, au milieu du mur, T est rapprochée pour des lignes plus raides, qui passent au nord de
    /// l'extrémité du mur depuis la tête et non depuis le centre du volume.)
    /// </summary>
    [Fact]
    public void Wall_TheHeadSeesPastItsEnd_WhatTheCentreDidNotSee()
    {
        UnitProfile wide = Infantry with { TypeName = "essai", FieldOfViewDegrees = 180 };
        BattleUnitSetup target = Target("T", 4, 3);
        TacticalMap walled = new TacticalMapBuilder(9, 9, 1500m).AddWall(At(1, 7), E, WallType.Standard).Build();
        var oracle = new ObservationOracle(walled);
        AssertSides(oracle, Start(walled, [Member("O", Side.Player, 1, 7, N, wide, Posture.Prone), target]), "T[Sight]");
        AssertSides(oracle, Start(walled, [Member("O", Side.Player, 1, 7, N, Centred(wide), Posture.Prone), target]), "");

        TacticalMap open = Open(9, 9);
        var openOracle = new ObservationOracle(open);
        AssertSides(openOracle, Start(open, [Member("O", Side.Player, 1, 7, N, Centred(wide), Posture.Prone), target]), "T[Sight]");
    }

    /// <summary>
    /// Muret de 1 000 mm, dans les huit orientations : P, couché en (6,6) face h, la tête près du muret de la deuxième case
    /// dans la direction h (axial : 2 250 mm de la tête, au centre de la case de P, au muret ; le gabarit couché, ancré par la
    /// tête, ne dépasse que de 150 mm devant ce centre et laisse libre la case voisine), ne voit pas H, debout, à 5 cases
    /// au-delà, et H ne le voit pas : l'œil de la tête, à 350 mm, reste sous le muret, et les points visés du couché, à 500 mm,
    /// sont masqués à H. Le jumeau à l'œil au centre du volume, 750 mm plus loin du muret, ne voit pas davantage. Agenouillé
    /// (yeux à 1 050 mm, sur l'axe), P voit H par-dessus le muret et H le voit.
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
    public void LowWall_MasksAProneSoldierWhoseHeadIsNearIt_KneelingSeesOver(Direction heading)
    {
        (int columns, int rows) = heading.Offset();
        TacticalMap map = new TacticalMapBuilder(13, 13, 1500m).Block(At(6 + (2 * columns), 6 + (2 * rows)), ObservationScenario.LowWallHeightMm).Build();
        var oracle = new ObservationOracle(map);
        BattleUnitSetup enemy = Member("H", Side.Hostile, 6 + (5 * columns), 6 + (5 * rows), (Direction)(((int)heading + 4) % 8), Infantry);

        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 6, heading, Infantry, Posture.Prone), enemy]), "", "");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 6, heading, Centred(Infantry), Posture.Prone), enemy]), "", "");
        AssertSides(oracle, Start(map, [Member("P", Side.Player, 6, 6, heading, Infantry, Posture.Kneeling), enemy]), "H[Sight]", "P[Sight]");
    }

    // ================================================================================================
    // D. Découverte et interruption qui dépendent de l'œil (M7-C03, M7-C08 ; §9, point 5)
    // ================================================================================================

    /// <summary>
    /// Se coucher fait découvrir un ennemi que seule la tête atteint. Ancrée par la tête, l'unité qui se couche garde l'œil
    /// au-dessus du centre de sa case, mais le descend à 350 mm, plus près d'une cible basse. P, debout en (1,1) face à l'est
    /// (gabarit couché ancré par la tête : en colonne 0, couché face à l'est, ses pieds sortiraient de la carte), portée de
    /// 5 870 mm ; H, Hostile couché sans profil (600 × 1 800 × 500, ancré par la tête) en (5,1) face à l'ouest, x ∈ [7 350 ;
    /// 9 150] : ses points les plus proches sont les coins avant du dessus, (7 350 ; 1 200 ou 1 800 ; 500). Debout (œil
    /// (1 500 ; 1 500 ; 1 650)) : √(5 850² + 300² + 1 150²) ≈ 5 970 mm, hors de portée. Agenouillé (œil sur l'axe à 1 050 mm) :
    /// √(5 850² + 300² + 550²) ≈ 5 883 mm, rien. Couché (8 TU, sans énergie), la tête en (1 500 ; 1 500 ; 350) :
    /// √(5 850² + 300² + 150²) ≈ 5 860 mm ≤ 5 870 : H est repéré (vue). Le jumeau couché à l'œil au centre du volume, en
    /// (750 ; 1 500 ; 350) : ≈ 6 609 mm, rien. (La première rédaction, tête à 750 mm devant le centre de la case, visait H
    /// debout en (13,1) avec une portée de 17 500 mm ; la tête restant désormais au-dessus du centre de la case, seule la
    /// hauteur de l'œil change en se couchant, d'où une cible basse.)
    /// </summary>
    [Fact]
    public void LyingDown_DiscoversAnEnemyThatOnlyTheHeadReaches()
    {
        TacticalMap map = Open(14, 3);
        var oracle = new ObservationOracle(map);
        UnitProfile far = Infantry with { TypeName = "essai", ViewRangeMm = 5870 };
        BattleUnitSetup enemy = Member("H", Side.Hostile, 5, 1, W, null, Posture.Prone, body: LyingBody);
        BattleState state = Start(map, [Member("P", Side.Player, 1, 1, E, far), enemy]);
        AssertSides(oracle, state, "");

        UnitActionResult kneel = Adopt(state, "P", Posture.Kneeling);
        Assert.True(kneel.Accepted, kneel.Message);
        Assert.Empty(kneel.Sighted);
        AssertSides(oracle, kneel.State, "");

        UnitActionResult prone = Adopt(state, "P", Posture.Prone);
        Assert.True(prone.Accepted, prone.Message);
        Assert.Equal(new StepCost(8, 0), prone.Cost);
        Assert.Equal("H", Ids(prone.Sighted));
        Assert.Equal(["H repérée (vue)."], prone.Events);
        AssertSides(oracle, prone.State, "H[Sight]");
        AssertOwn(prone.State, "P", At(1, 1), E, Posture.Prone, 52, 100);

        UnitActionResult centred = Adopt(Start(map, [Member("P", Side.Player, 1, 1, E, Centred(far)), enemy]), "P", Posture.Prone);
        Assert.True(centred.Accepted, centred.Message);
        Assert.Empty(centred.Sighted);
        AssertSides(oracle, centred.State, "");
    }

    /// <summary>
    /// Interruption de marche (M7-C08) qui dépend de l'œil : la position d'observation est configurable pour chaque posture
    /// (M7-C01 complétée), debout compris. « Éclaireur » d'essai : yeux debout 250 mm devant le centre (2 × 250 &lt; 600),
    /// portée de 17 500 mm. P, en (0,1) face à l'est, marche vers (4,1) ; H, debout sans profil, est en (13,1), coin le plus
    /// proche (19 200 ; 1 200 ; 1 800). Après le pas 0, en (1,1), l'œil est en (1 750 ; 1 500 ; 1 650) :
    /// √(17 450² + 300² + 150²) ≈ 17 453 mm ≤ 17 500 : H repéré, marche interrompue, un pas payé (4 TU, 2 d'énergie). Jumeau
    /// sans décalage : ≈ 17 703 mm après le pas 0, rien ; ≈ 16 203 mm après le pas 1 : interruption un pas plus tard.
    /// </summary>
    [Fact]
    public void Walk_InterruptedOneStepEarlier_ByAStandingEyeAheadOfTheCentre()
    {
        TacticalMap map = Open(14, 3);
        var oracle = new ObservationOracle(map);
        UnitProfile far = Infantry with { TypeName = "essai", ViewRangeMm = 17500 };
        UnitProfile scout = far with { TypeName = "éclaireur", Standing = far.Standing with { EyeForwardMm = 250 } };
        BattleUnitSetup enemy = Target("H", 13, 1);
        (UnitProfile Profile, int Steps, int Tu, int Energy)[] cases = [(scout, 1, 56, 98), (far, 2, 52, 96)];
        foreach ((UnitProfile profile, int steps, int tu, int energy) in cases)
        {
            BattleState state = Start(map, [Member("P", Side.Player, 0, 1, E, profile), enemy]);
            AssertSides(oracle, state, "");

            WalkResult walk = Walk(state, "P", At(4, 1));

            Assert.Equal([E, E, E, E], walk.Order!.Path!.Steps);
            Assert.Equal(steps, walk.Steps.Count);
            WalkInterruption interruption = Assert.IsType<WalkInterruption>(walk.Interruption);
            Assert.Equal((steps - 1, "H"), (interruption.StepIndex, Ids(interruption.Enemies)));
            Assert.All(walk.Steps, step => Assert.Empty(StepDifferences(oracle, state, step, profile.TypeName)));
            AssertSides(oracle, walk.State, "H[Sight]");
            AssertOwn(walk.State, "P", At(steps, 1), E, Posture.Standing, tu, energy);
        }
    }

    // ================================================================================================
    // E. Rotation directe vers une case (M7-C04 complétée ; §9, points 6 et 7)
    // ================================================================================================

    /// <summary>
    /// Orientation désignée par une case, écrite à la main (angle depuis le nord, sens horaire, du centre de la case de P vers
    /// celui de la case désignée ; secteurs de 45° centrés sur les huit orientations, tan 22,5° = √2 − 1 ≈ 0,414 2). P, debout
    /// en (5,5) face au nord, profil d'essai à 3 TU par huitième de tour. Pour chaque case, dans la carte ou hors d'elle (aucun
    /// contrôle de carte), la rotation directe donne exactement la rotation volontaire vers l'orientation attendue (même
    /// relevé public, même état, mêmes vues) ; son coût est le nombre de huitièmes du plus court chemin × 3 TU, sans énergie ;
    /// le demi-tour libre se fait dans le sens horaire ; une case du secteur nord laisse l'orientation inchangée, sans coût.
    /// </summary>
    [Fact]
    public void RotateToward_TheHandWrittenSector_CostPerEighthWithoutEnergy_OnOrOffTheMap()
    {
        UnitProfile slow = Infantry with { TypeName = "pivot lent", RotationTuPerEighth = 3 };
        BattleState start = Start(Open(11, 11), [Member("P", Side.Player, 5, 5, N, slow)]);

        (GridPosition Cell, Direction Expected, int Eighths, RotationSense Sense, string Why)[] designations =
        [
            (At(5, 1), N, 0, RotationSense.None, "(0, −4) : 0°"),
            (At(6, 2), N, 0, RotationSense.None, "(1, −3) : 18,4°"),
            (At(-2, -12), N, 0, RotationSense.None, "(−7, −17) : 337,6°, 7/17 ≈ 0,411 8 < 0,414 2"),
            (At(7, 2), NE, 1, RotationSense.Clockwise, "(2, −3) : 33,7°"),
            (At(12, 2), NE, 1, RotationSense.Clockwise, "(7, −3) : 66,8°, 3/7 ≈ 0,428 6"),
            (At(10, 3), E, 2, RotationSense.Clockwise, "(5, −2) : 68,2°, 2/5 = 0,4"),
            (At(45, 4), E, 2, RotationSense.Clockwise, "(40, −1) : 88,6°"),
            (At(14, 9), SE, 3, RotationSense.Clockwise, "(9, 4) : 114,0°, 4/9 ≈ 0,444"),
            (At(7, 10), S, 4, RotationSense.Clockwise, "(2, 5) : 158,2°, demi-tour libre"),
            (At(0, 17), SW, 3, RotationSense.CounterClockwise, "(−5, 12) : 202,6°, 5/12 ≈ 0,416 7"),
            (At(-12, 12), W, 2, RotationSense.CounterClockwise, "(−17, 7) : 247,6°, 7/17 ≈ 0,411 8"),
            (At(2, 3), NW, 1, RotationSense.CounterClockwise, "(−3, −2) : 303,7°"),
            (At(-995, 1005), SW, 3, RotationSense.CounterClockwise, "(−1 000, 1 000) : 225°"),
            (At(int.MinValue, int.MaxValue), SW, 3, RotationSense.CounterClockwise, "(−2³¹ − 5, 2³¹ − 6) : ≈ 225°"),
        ];
        foreach ((GridPosition cell, Direction expected, int eighths, RotationSense sense, string why) in designations)
        {
            string context = $"vers {cell}, {why}";
            UnitActionResult toward = Toward(start, "P", cell);
            AssertSameAs(start, BattleRules.Rotate(start, Id("P"), expected), toward, context);
            Assert.True((Direction?)expected == toward.RequestedOrientation, $"{context} : {toward.RequestedOrientation} au lieu de {expected}.");
            Assert.Equal(UnitActionKind.Rotation, toward.Kind);
            Assert.Null(toward.RequestedPosture);
            if (eighths == 0)
            {
                Assert.Equal((ActionRefusal.Unchanged, (StepCost?)null), (toward.ActionRefusal, toward.Cost));
                Assert.Same(start, toward.State);
                continue;
            }

            Assert.True(toward.Accepted, $"{context} : {toward.Message}");
            Assert.Equal((sense, (StepCost?)new StepCost(3 * eighths, 0)), (toward.Rotation, toward.Cost));
            AssertOwn(toward.State, "P", At(5, 5), expected, Posture.Standing, 60 - (3 * eighths), 100);
        }
    }

    /// <summary>
    /// Demi-tour, volume balayé, TU et propre case (M7-C04, sans changement) par une case désignée, profil long d'essai
    /// (600 × 1 400 debout, demi-diagonale ≈ 761 mm). (1) Libre : P (2,1) face N désigne (2,2), au sud : demi-tour horaire,
    /// 4 TU. (2) Bloc connu en (2,1), P en (1,1) : vers (1,2) (S), (4,1) (E) et (−3,0) (W, hors de la carte), refus faute de
    /// place, sans coût ni révélation, état d'entrée rendu ; vers (2,0) (NE, un huitième, 707 mm) : accepté. (3) G, Hostile
    /// caché de 1 600 × 600 en (3,1), P en (2,1) : vers (2,2) ou (2,4) (S, hors de la carte), le sens horaire est retenu sur
    /// la vue, contrôlé sur l'état réel, bloqué : refus sans coût, G révélé par obstruction, sans repli sur l'autre sens. (4)
    /// Même situation avec 3 TU : TU insuffisantes (4 TU), sans révélation. (5) Sa propre case, sans aucun TU : orientation
    /// inchangée, sans coût. Chaque résultat est celui de la rotation volontaire vers l'orientation attendue.
    /// </summary>
    [Fact]
    public void RotateToward_HalfTurnSweptVolumeTuAndOwnCell_AsTheVoluntaryRotation()
    {
        UnitProfile deep = Custom(standing: DeepBody);

        BattleState free = Start(Open(6, 3), [Member("P", Side.Player, 2, 1, N, deep)]);
        UnitActionResult half = Toward(free, "P", At(2, 2));
        AssertSameAs(free, BattleRules.Rotate(free, Id("P"), S), half, "demi-tour libre");
        Assert.Equal((true, RotationSense.Clockwise, (StepCost?)new StepCost(4, 0)), (half.Accepted, half.Rotation, half.Cost));

        BattleState byBlock = Start(new TacticalMapBuilder(5, 3, 1500m).Block(At(2, 1)).Build(), [Member("P", Side.Player, 1, 1, N, deep)]);
        foreach ((GridPosition cell, Direction expected) in new[] { (At(1, 2), S), (At(4, 1), E), (At(-3, 0), W) })
        {
            UnitActionResult blocked = Toward(byBlock, "P", cell);
            AssertSameAs(byBlock, BattleRules.Rotate(byBlock, Id("P"), expected), blocked, $"bloc, vers {cell}");
            Assert.Equal(ActionRefusal.Blocked, blocked.ActionRefusal);
            Assert.Empty(blocked.RevealedByObstruction);
            AssertOwn(blocked.State, "P", At(1, 1), N, Posture.Standing, 60, 100);
        }

        UnitActionResult eighth = Toward(byBlock, "P", At(2, 0));
        Assert.Equal((true, (Direction?)NE, (StepCost?)new StepCost(1, 0)), (eighth.Accepted, eighth.RequestedOrientation, eighth.Cost));

        BattleUnitSetup hidden = Member("G", Side.Hostile, 3, 1, N, body: new UnitBody(1600m, 600m, 1800m));
        BattleState concealed = Start(Open(6, 3), [Member("P", Side.Player, 2, 1, N, deep), hidden]);
        Assert.Equal("", Known(concealed));
        foreach (GridPosition cell in new[] { At(2, 2), At(2, 4) })
        {
            UnitActionResult revealed = Toward(concealed, "P", cell);
            AssertSameAs(concealed, BattleRules.Rotate(concealed, Id("P"), S), revealed, $"G caché, vers {cell}");
            Assert.Equal((ActionRefusal.Blocked, "G"), (revealed.ActionRefusal, Ids(revealed.RevealedByObstruction)));
            Assert.Equal("G[Obstruction]", Known(revealed.State));
            AssertOwn(revealed.State, "P", At(2, 1), N, Posture.Standing, 60, 100);
        }

        BattleState poor = Start(Open(6, 3), [Member("P", Side.Player, 2, 1, N, deep, resources: Resources(3, 100)), hidden]);
        UnitActionResult short3 = Toward(poor, "P", At(2, 2));
        AssertSameAs(poor, BattleRules.Rotate(poor, Id("P"), S), short3, "TU insuffisantes");
        Assert.Equal((ActionRefusal.InsufficientTu, (StepCost?)new StepCost(4, 0)), (short3.ActionRefusal, short3.Cost));
        Assert.Empty(short3.RevealedByObstruction);
        Assert.Equal("", Known(short3.State));

        BattleState exhausted = Start(Open(6, 3), [Member("P", Side.Player, 2, 1, W, deep, resources: Resources(0, 100))]);
        UnitActionResult own = Toward(exhausted, "P", At(2, 1));
        AssertSameAs(exhausted, BattleRules.Rotate(exhausted, Id("P"), W), own, "propre case");
        Assert.Equal((ActionRefusal.Unchanged, (StepCost?)null, (Direction?)W), (own.ActionRefusal, own.Cost, own.RequestedOrientation));
        Assert.Same(exhausted, own.State);
    }

    /// <summary>
    /// Refus de commande (M7-C04 : « refus de la commande comme pour M7-C03 »), avant tout examen de la case désignée, propre
    /// case comprise : bataille non commencée ; bataille suspendue (aucune unité jouable du Joueur) ; unité inexistante et
    /// unité hostile cachée (même réponse, au nom près, M6-C16) ; unité hostile connue (déclarée) ; unités du Joueur inapte,
    /// inapte sans profil (l'inaptitude passe avant l'absence de profil), inconsciente et morte ; unité sans profil. Chaque
    /// refus rend l'état d'entrée, sans coût ni orientation demandée, avec le message de la rotation volontaire refusée.
    /// </summary>
    [Fact]
    public void RotateToward_CommandRefusals_PrecedeEvenItsOwnCell_WithoutCostNorOrientation()
    {
        TacticalMap map = Open(8, 4);
        BattleScenario scenario = NewScenario(
            map,
            [
                Member("A", Side.Player, 1, 1, W, Infantry),
                Member("U", Side.Player, 3, 1, N, Infantry, condition: UnitCondition.ConsciousUnfit),
                Member("UZ", Side.Player, 5, 1, N, null, condition: UnitCondition.ConsciousUnfit),
                Member("I", Side.Player, 1, 3, E, Infantry, Posture.Prone, UnitCondition.Unconscious, Resources(0, 0)),
                Member("M", Side.Player, 3, 3, E, Infantry, Posture.Prone, UnitCondition.Dead, Resources(0, 0)),
                Member("Z", Side.Player, 7, 1, N),
                Member("D", Side.Hostile, 7, 3, W, Infantry),
                Member("H", Side.Hostile, 5, 3, N, Infantry),
            ],
            new DeclaredKnowledge(Side.Player, Id("D")));
        BattleState created = BattleRules.Create(scenario).State!;
        BattleState state = Start(scenario);
        Assert.Equal("D[Declared]", Known(state));
        BattleState suspended = BattleRules.Begin(BattleTestData.Created(NewScenario(
            Open(4, 3),
            [Member("U", Side.Player, 1, 1, N, Infantry, condition: UnitCondition.ConsciousUnfit), Member("D", Side.Hostile, 3, 1, W, Infantry)]))).State;
        Assert.Equal(BattleStatus.Suspended, suspended.Status);

        (BattleState State, string Unit, GridPosition Own, BattleCommandRefusal Expected)[] refusals =
        [
            (created, "A", At(1, 1), BattleCommandRefusal.NotStarted),
            (suspended, "U", At(1, 1), BattleCommandRefusal.Suspended),
            (state, "X9", At(0, 0), BattleCommandRefusal.UnknownUnit),
            (state, "H", At(5, 3), BattleCommandRefusal.UnknownUnit),
            (state, "D", At(7, 3), BattleCommandRefusal.NotOwnUnit),
            (state, "U", At(3, 1), BattleCommandRefusal.UnitNotFit),
            (state, "UZ", At(5, 1), BattleCommandRefusal.UnitNotFit),
            (state, "I", At(1, 3), BattleCommandRefusal.UnitNotFit),
            (state, "M", At(3, 3), BattleCommandRefusal.UnitNotFit),
            (state, "Z", At(7, 1), BattleCommandRefusal.NoProfile),
        ];
        foreach ((BattleState before, string id, GridPosition ownCell, BattleCommandRefusal expected) in refusals)
        {
            string rotateMessage = BattleRules.Rotate(before, Id(id), E).Message;
            foreach (GridPosition cell in new[] { ownCell, At(ownCell.Column + 3, ownCell.Row - 1), At(-40, 40) })
            {
                UnitActionResult toward = Toward(before, id, cell);
                Assert.True(
                    (expected, ActionRefusal.None, UnitActionKind.Rotation) == (toward.Refusal, toward.ActionRefusal, toward.Kind),
                    $"{id} vers {cell} : {toward.Refusal}, {toward.ActionRefusal} au lieu de {expected}.");
                Assert.Null(toward.RequestedOrientation);
                Assert.Null(toward.Cost);
                Assert.Same(before, toward.State);
                Assert.Equal(rotateMessage, toward.Message);
            }
        }

        Assert.Equal(
            Toward(state, "X9", At(5, 3)).Message.Replace("X9", "#", StringComparison.Ordinal),
            Toward(state, "H", At(5, 3)).Message.Replace("H", "#", StringComparison.Ordinal));
    }

    /// <summary>
    /// Rencontre et perception (M7-C04, M6-C13, M7-C09). (1) P, debout en (1,1) face au nord, désigne (0,1), à l'ouest : 2
    /// huitièmes antihoraires, 2 TU ; à mi-course, son coin recouvre le corps caché C (600 × 2 300, couché face à l'est en
    /// (2,1), x ≥ 1 850) : C est restitué comme rencontré, puis disparaît, comme pour la rotation volontaire vers l'ouest.
    /// (2) Scénario jouable : P3, face au nord en (2,5), désigne la case (9,5), plein est : il pivote vers l'est (2 TU) et
    /// découvre H3 dans la cour (objectif 6 par la rotation directe).
    /// </summary>
    [Fact]
    public void RotateToward_RestitutesEncounters_AndReevaluatesPerception()
    {
        TacticalMap map = Open(5, 3);
        var oracle = new ObservationOracle(map);
        BattleState state = Start(map,
        [
            Member("P", Side.Player, 1, 1, N, Infantry),
            Member("C", Side.Hostile, 2, 1, E, null, Posture.Prone, UnitCondition.Dead, Resources(0, 0), new UnitBody(600m, 2300m, 500m)),
        ]);
        AssertSides(oracle, state, "");
        UnitActionResult met = Toward(state, "P", At(0, 1));
        AssertSameAs(state, BattleRules.Rotate(state, Id("P"), W), met, "rencontre");
        Assert.Equal((true, RotationSense.CounterClockwise, (StepCost?)new StepCost(2, 0)), (met.Accepted, met.Rotation, met.Cost));
        Assert.Equal(("C", "C", ""), (Ids(met.Encountered), Ids(met.Disappeared), Ids(met.Sighted)));
        AssertSides(oracle, met.State, "");

        BattleState scenario = Start(ObservationScenario.Build());
        UnitActionResult east = Toward(scenario, "P3", At(9, 5));
        Assert.Equal((true, (Direction?)E, RotationSense.Clockwise, (StepCost?)new StepCost(2, 0)), (east.Accepted, east.RequestedOrientation, east.Rotation, east.Cost));
        Assert.Equal("H3", Ids(east.Sighted));
        AssertSides(new ObservationOracle(ObservationScenario.Map()), east.State, "H3[Sight]", "P3[Sight]");
        AssertOwn(east.State, "P3", At(2, 5), E, Posture.Standing, 58, 100);
    }

    /// <summary>
    /// Aucun conflit avec la marche ni la posture (§9, point 7). P, debout en (1,2) face au nord ; H, Hostile caché, en
    /// (6,3). (1) P désigne (3,2), case de sa zone : il pivote vers l'est (2 TU) sans bouger, sans changer de posture ni
    /// d'énergie, et voit H. Sa zone et ses chemins sont ensuite ceux d'un jumeau créé directement face à l'est avec 58 TU,
    /// qui voit H dès la création : la zone ne change que par l'orientation, les TU et la perception (la case de H, dans la
    /// zone avant, n'y est plus) ; un ordre de marche vers (3,2) donne la même réponse dans les deux. (2) P désigne la case de
    /// H, connue : une rotation acceptée ou « inchangée », jamais un refus de marche. (3) Couché, P désigne une case : il
    /// pivote et reste couché, sans redressement ; un ordre de déplacement s'exécute en reptation (MEC-0009, U2 : le profil
    /// du scénario porte désormais un barème de reptation ; jadis refusé « posture non debout »), toujours sans redressement
    /// et sans rotation : un pas latéral, 10 TU et 5 d'énergie, P restant couché face au sud.
    /// </summary>
    [Fact]
    public void RotateToward_NeverMovesNorStandsUp_ZoneAndPathsChangeOnlyThroughOrientationTuAndPerception()
    {
        TacticalMap map = Open(9, 5);
        BattleUnitSetup enemy = Member("H", Side.Hostile, 6, 3, N, Infantry);
        BattleState state = Start(map, [Member("P", Side.Player, 1, 2, N, Infantry), enemy]);
        Assert.Equal("", Known(state));
        Assert.True(BattleRules.ComputeReachableZone(state, Id("P")).Contains(At(6, 3)));

        UnitActionResult turned = Toward(state, "P", At(3, 2));
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((UnitActionKind.Rotation, (Posture?)null, "H"), (turned.Kind, turned.RequestedPosture, Ids(turned.Sighted)));
        AssertOwn(turned.State, "P", At(1, 2), E, Posture.Standing, 58, 100);
        Assert.False(BattleRules.ComputeReachableZone(turned.State, Id("P")).Contains(At(6, 3)));

        BattleState twin = Start(map, [Member("P", Side.Player, 1, 2, E, Infantry, resources: Resources(58, 100)), enemy]);
        Assert.Equal(Known(twin), Known(turned.State));
        Assert.Equal(Zone(twin, "P"), Zone(turned.State, "P"));
        Assert.Equal(BattleTestData.Observe(BattleRules.OrderWalk(twin, Id("P"), At(3, 2))), BattleTestData.Observe(BattleRules.OrderWalk(turned.State, Id("P"), At(3, 2))));

        UnitActionResult atEnemy = Toward(turned.State, "P", At(6, 3));
        Assert.Equal((BattleCommandRefusal.None, ActionRefusal.Unchanged), (atEnemy.Refusal, atEnemy.ActionRefusal));
        UnitActionResult atEnemyFromNorth = Toward(state, "P", At(6, 3));
        Assert.True(atEnemyFromNorth.Accepted, atEnemyFromNorth.Message);
        AssertOwn(atEnemyFromNorth.State, "P", At(1, 2), E, Posture.Standing, 58, 100);

        BattleState lying = Start(map, [Member("P", Side.Player, 1, 2, N, Infantry, Posture.Prone), enemy]);
        UnitActionResult proneTurn = Toward(lying, "P", At(1, 4));
        Assert.True(proneTurn.Accepted, proneTurn.Message);
        AssertOwn(proneTurn.State, "P", At(1, 2), S, Posture.Prone, 56, 100);
        WalkResult crawl = BattleRules.OrderWalk(proneTurn.State, Id("P"), At(2, 2));
        Assert.Equal(BattleCommandRefusal.None, crawl.Refusal);
        AssertOwn(crawl.State, "P", At(2, 2), S, Posture.Prone, 46, 95);
    }

    // ================================================================================================
    // F. Non-fuite (M7-C10 ; §9, point 9)
    // ================================================================================================

    /// <summary>
    /// Jumeaux (technique de <see cref="BattleHiddenNonLeakTests"/>). Carte de 10 × 5 : mur standard sur les arêtes est de la
    /// colonne 6 ; muret de 1 000 mm en (3,2) et (3,3). P, debout en (2,2) face à l'ouest. Batailles identiques, sauf des
    /// Hostiles sans profil : X, debout dans la case désignée (8,2), derrière le mur ; Z, couché (600 × 1 800 × 500, ancré par
    /// la tête, face au nord : x ∈ [5 700 ; 6 300], y ∈ [2 850 ; 4 650]) en (4,2), sur la trajectoire de la vue mais masqué
    /// par le muret (après le demi-tour, les lignes de l'œil de P vers les points visés de Z sortent du muret à ≈ 866 mm au
    /// plus) ; les deux. (Le muret ne couvrait que (3,2) dans la première rédaction, au corps couché centré sur sa case :
    /// ancré par la tête, Z s'étend jusqu'à y = 4 650, et ses coins sud, que les lignes de l'œil atteignent par-dessus la
    /// face sud de (3,2) à plus de 1 000 mm, ne sont masqués que par la case (3,3).) Commandes : rotation directe vers (8,2)
    /// (demi-tour horaire, 4 TU),
    /// vers (4,2), la case de Z (même demi-tour), vers sa propre case, et vers (8,2) avec 3 TU (refusée) : tout ce que le
    /// Joueur reçoit est identique (résultat, message, orientation demandée, coût, vue). Révélation prévue par la règle : Y,
    /// debout en (5,2), sur la trajectoire et non masqué, est repéré (vue) après chacun des deux demi-tours ; le reste du
    /// résultat est inchangé, le message ne gagne que « Y repérée (vue). » ; les deux autres commandes restent identiques.
    /// </summary>
    [Fact]
    public void NonLeak_AHiddenUnitInTheDesignatedCellOrOnTheLine_ChangesNothing_ButWhatTheRuleReveals()
    {
        TacticalMapBuilder builder = new TacticalMapBuilder(10, 5, 1500m)
            .Block(At(3, 2), ObservationScenario.LowWallHeightMm)
            .Block(At(3, 3), ObservationScenario.LowWallHeightMm);
        for (int row = 0; row < 5; row++)
        {
            builder.AddWall(At(6, row), E, WallType.Standard);
        }

        TacticalMap map = builder.Build();
        var oracle = new ObservationOracle(map);
        BattleUnitSetup x = Target("X", 8, 2);
        BattleUnitSetup z = Member("Z", Side.Hostile, 4, 2, N, null, Posture.Prone, body: LyingBody);
        (string Label, BattleUnitSetup[] Extra)[] twins = [("X", [x]), ("Z", [z]), ("X et Z", [x, z])];

        UnitActionResult[] Commands(BattleUnitSetup[] extra)
        {
            BattleState rich = Start(map, [Member("P", Side.Player, 2, 2, W, Infantry), .. extra]);
            BattleState poor = Start(map, [Member("P", Side.Player, 2, 2, W, Infantry, resources: Resources(3, 100)), .. extra]);
            Assert.Equal("", Known(rich));
            return [Toward(rich, "P", At(8, 2)), Toward(rich, "P", At(4, 2)), Toward(rich, "P", At(2, 2)), Toward(poor, "P", At(8, 2))];
        }

        UnitActionResult[] reference = Commands([]);
        Assert.Equal((true, (Direction?)E, RotationSense.Clockwise, (StepCost?)new StepCost(4, 0)), (reference[0].Accepted, reference[0].RequestedOrientation, reference[0].Rotation, reference[0].Cost));
        Assert.Equal(ActionRefusal.InsufficientTu, reference[3].ActionRefusal);
        foreach ((string label, BattleUnitSetup[] extra) in twins)
        {
            UnitActionResult[] results = Commands(extra);
            for (int index = 0; index < results.Length; index++)
            {
                Assert.True(BattleTestData.Observe(reference[index]) == BattleTestData.Observe(results[index]), $"{label}, commande {index} : « {results[index].Message} ».");
            }

            AssertSides(oracle, results[0].State, "");
        }

        UnitActionResult[] revealed = Commands([Target("Y", 5, 2)]);
        for (int index = 0; index < 2; index++)
        {
            UnitActionResult seen = revealed[index];
            UnitActionResult blind = reference[index];
            Assert.Equal(
                (blind.Refusal, blind.ActionRefusal, blind.Cost, blind.Rotation, blind.RequestedOrientation),
                (seen.Refusal, seen.ActionRefusal, seen.Cost, seen.Rotation, seen.RequestedOrientation));
            Assert.Equal(Own(blind.State, "P"), Own(seen.State, "P"));
            Assert.Equal(blind.Message + " Y repérée (vue).", seen.Message);
            Assert.Equal("Y", Ids(seen.Sighted));
            Assert.Equal(["Y repérée (vue)."], seen.Events);
            AssertSides(oracle, seen.State, "Y[Sight]");
        }

        for (int index = 2; index < revealed.Length; index++)
        {
            Assert.True(BattleTestData.Observe(reference[index]) == BattleTestData.Observe(revealed[index]), $"Y, commande {index}.");
        }
    }

    /// <summary>
    /// Positions d'observation dans le scénario jouable (M7-C02 modifiée, M7-C10) : P4 se relève (H3 vu), P1 longe la ferme
    /// (interrompu en (8,1)), puis se couche face à l'est. Sa position d'observation est sa tête, au centre de sa case (corps
    /// ancré par la tête, étendu vers l'ouest), écrite à la main : (8 × 1 500 ; 1 500 ; 350) = (12 000 ; 1 500 ; 350). Dans
    /// chaque vue, chaque unité du camp dotée d'un profil a pour
    /// position d'observation l'œil de l'oracle ; les unités des autres camps (H1, H3, N1, C1 pour le Joueur ; P1, P3, P4
    /// pour les Hostiles, etc.) n'ont ni profil ni position (<c>null</c>), le civil N1 compris ; perception conforme à
    /// l'oracle à chaque étape.
    /// </summary>
    [Fact]
    public void Scenario_ObservationPoints_OwnUnitsOnly_TheProneSoldierAtItsHead()
    {
        var oracle = new ObservationOracle(ObservationScenario.Map());
        BattleState state = Start(ObservationScenario.Build());
        Assert.Empty(ObservationPointDifferences(oracle, state, "début"));

        state = Adopt(state, "P4", Posture.Standing).State;
        state = Walk(state, "P1", At(11, 1)).State;
        Assert.Equal("C1[Sight] H1[Sight] H3[Sight] N1[Sight]", Known(state));
        UnitActionResult prone = Adopt(state, "P1", Posture.Prone);
        Assert.True(prone.Accepted, prone.Message);
        state = prone.State;

        Assert.Equal(new ObservationPoint(12000, 1500, 350), BattleRules.ObservationPoint(Own(state, "P1"), Cell));
        AssertMatchesOracle(oracle, state, "P1 couché");
        Assert.Empty(ObservationPointDifferences(oracle, state, "P1 couché"));
        foreach (string other in new[] { "C1", "H1", "H3", "N1" })
        {
            KnownUnit seen = state.ViewOf(Side.Player).Units.Single(unit => unit.Id.Value == other);
            Assert.NotEqual(Side.Player, seen.Side);
            Assert.Null(seen.Profile);
            Assert.Null(BattleRules.ObservationPoint(seen, Cell));
        }

        KnownUnit seenP4 = state.ViewOf(Side.Hostile).Units.Single(unit => unit.Id.Value == "P4");
        Assert.Null(seenP4.Profile);
        Assert.Null(BattleRules.ObservationPoint(seenP4, Cell));
    }
}
