using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using EnginePoint = Bastion.Simulation.Movement.Geometry.Point3;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants du gabarit humain couché de 600 × 1 800 × 500 mm et de la position d'observation
/// couchée (mandat LOT-1T v1.1, dernières observations de validation, §1 et §2 ; MEC-0007, M7-C02 modifiée, M7-C03, M7-C04,
/// M7-C06, section 6). Écrits par un agent distinct du développeur, depuis le mandat, le contrat de vérification et la
/// géométrie ; aucun attendu n'est recopié d'une sortie du moteur.
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud, z vers le haut ; centre de la case (c, l) en (1 500·c, 1 500·l) mm. Avant (face) =
/// (sin θ, −cos θ), droite = (cos θ, sin θ), θ compté du nord dans le sens horaire par huitièmes de tour. Convention A8 :
/// la largeur (600) est perpendiculaire à la face, la profondeur (1 800) la suit. L'emprise couchée est donc
/// centre ± 900·avant ± 300·droite. En diagonale, h = √2/2 : les sommets valent par exemple, face NE, (±1 200h, ∓600h) et
/// (±600h, ∓1 200h), soit (848,5 ; −424,3) et (424,3 ; −848,5) mm pour l'avant.
/// </para>
/// <para>
/// Toutes les données (profil, carte, unités) sont fixées ici, sans dépendre de l'outillage partagé dont certaines
/// constantes peuvent encore valoir l'ancien gabarit. Les comparaisons géométriques sont exactes (ℚ(√2), <c>CompareTo</c>),
/// sans virgule flottante sauf pour la position d'observation publique, convertie en <see cref="double"/> par le moteur.
/// </para>
/// </remarks>
public class ProneTemplate1800AcceptanceTests
{
    private const int W = 1500;

    private static readonly Direction[] Headings =
        [Direction.N, Direction.NE, Direction.E, Direction.SE, Direction.S, Direction.SW, Direction.W, Direction.NW];

    private static readonly UnitBody StandingBody = new(600m, 600m, 1800m);
    private static readonly UnitBody KneelingBody = new(600m, 600m, 1200m);
    private static readonly UnitBody ProneBody = new(600m, 1800m, 500m);

    /// <summary>√2 / 2, exact.</summary>
    private static readonly Surd H = new(Rational.Zero, Rational.Half);

    /// <summary>
    /// Profil « fantassin » du contrat, écrit ici en entier : debout 600 × 600 × 1 800, yeux 1 650 ; agenouillé
    /// 600 × 600 × 1 200, yeux 1 050 ; couché 600 × 1 800 × 500, yeux à 350 mm, 750 mm devant le centre ; champ 90° ; portée
    /// 18 000 mm ; 1 TU par huitième de tour ; debout ↔ agenouillé 4 TU, agenouillé ↔ couché 4 TU, debout ↔ couché 8 TU,
    /// sans énergie.
    /// </summary>
    private static UnitProfile Infantry(int proneEyeForward = 750) =>
        new(
            "fantassin",
            new PostureShape(StandingBody, 1650),
            new PostureShape(KneelingBody, 1050),
            new PostureShape(ProneBody, 350, proneEyeForward),
            FieldOfViewDegrees: 90,
            ViewRangeMm: 18000,
            RotationTuPerEighth: 1,
            new PostureCosts(
                StandingToKneeling: new StepCost(4, 0),
                KneelingToStanding: new StepCost(4, 0),
                StandingToProne: new StepCost(8, 0),
                ProneToStanding: new StepCost(8, 0),
                KneelingToProne: new StepCost(4, 0),
                ProneToKneeling: new StepCost(4, 0)));

    // ------------------------------------------------------------------------------------------------
    // Outillage local
    // ------------------------------------------------------------------------------------------------

    private static BattleUnitSetup Unit(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit,
        bool withProfile = true,
        UnitProfile? profile = null,
        int tu = 60)
    {
        UnitProfile? chosen = withProfile ? profile ?? Infantry() : null;
        UnitBody body = posture switch
        {
            Posture.Standing => StandingBody,
            Posture.Kneeling => KneelingBody,
            _ => ProneBody,
        };
        return new BattleUnitSetup(
            new UnitId(id), side, condition, posture, new GridPosition(column, row), orientation, body,
            new UnitResources(60, 0, 100, 0, tu, 100), chosen);
    }

    private static TacticalMap Open(int columns, int rows, int cellWidth = W) =>
        new TacticalMapBuilder(columns, rows, cellWidth).Build();

    private static BattleScenario Scenario(TacticalMap map, params BattleUnitSetup[] units) =>
        new(map, units, new SideRelations("j-h", "j-n", "h-n"), [], [], MovementRules.Initial);

    private static BattleCreation Create(TacticalMap map, params BattleUnitSetup[] units) =>
        BattleRules.Create(Scenario(map, units));

    private static BattleState Start(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleCreation creation = Create(map, units);
        Assert.True(creation.Succeeded, "Création refusée : " + string.Join(" | ", creation.Errors.Select(error => error.Message)));
        BattleProgress begun = BattleRules.Begin(creation.State!);
        Assert.True(begun.Accepted, begun.Refusal.ToString());
        return begun.State;
    }

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id == new UnitId(id));

    private static KnownUnit Seen(BattleState state, string id) => state.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId(id));

    private static bool Knows(BattleState state, string id) => state.ViewOf(Side.Player).Units.Any(unit => unit.Id == new UnitId(id));

    /// <summary>Avant unitaire, écrit à la main : N = (0, −1), puis sens horaire.</summary>
    private static Vec Ahead(Direction heading) => heading switch
    {
        Direction.N => new Vec(0, -1),
        Direction.NE => new Vec(H, -H),
        Direction.E => new Vec(1, 0),
        Direction.SE => new Vec(H, H),
        Direction.S => new Vec(0, 1),
        Direction.SW => new Vec(-H, H),
        Direction.W => new Vec(-1, 0),
        Direction.NW => new Vec(-H, -H),
        _ => throw new ArgumentOutOfRangeException(nameof(heading)),
    };

    /// <summary>Droite unitaire, écrite à la main : l'avant tourné d'un quart de tour horaire (face N, droite E).</summary>
    private static Vec RightOf(Direction heading) => heading switch
    {
        Direction.N => new Vec(1, 0),
        Direction.NE => new Vec(H, H),
        Direction.E => new Vec(0, 1),
        Direction.SE => new Vec(-H, H),
        Direction.S => new Vec(-1, 0),
        Direction.SW => new Vec(-H, -H),
        Direction.W => new Vec(0, -1),
        Direction.NW => new Vec(H, -H),
        _ => throw new ArgumentOutOfRangeException(nameof(heading)),
    };

    private static Vec Center(int column, int row) => new((long)column * W, (long)row * W);

    private static bool Same(Vec a, Vec b) => a.X.CompareTo(b.X) == 0 && a.Y.CompareTo(b.Y) == 0;

    /// <summary>Sommets attendus de l'emprise couchée : centre ± 900·avant ± 300·droite.</summary>
    private static Vec[] ExpectedProneCorners(int column, int row, Direction heading)
    {
        Vec c = Center(column, row);
        Vec f = Ahead(heading) * 900;
        Vec r = RightOf(heading) * 300;
        return [c + f + r, c + f - r, c - f - r, c - f + r];
    }

    /// <summary>L'emprise que le moteur heurte (polygone exact de l'unité réelle) a exactement les sommets attendus.</summary>
    private static void AssertProneFootprint(BattleState state, string id, int column, int row, Direction heading)
    {
        BattleUnit unit = Real(state, id);
        Assert.Equal(new GridPosition(column, row), unit.Position);
        Assert.Equal(heading, unit.Orientation);
        IReadOnlyList<Vec> actual = UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, W).Vertices;
        Assert.Equal(4, actual.Count);
        foreach (Vec corner in ExpectedProneCorners(column, row, heading))
        {
            Assert.True(
                actual.Count(vertex => Same(vertex, corner)) == 1,
                $"{id} {heading} : sommet attendu ({corner.X} ; {corner.Y}) absent de [{string.Join(" ; ", actual.Select(v => $"({v.X}, {v.Y})"))}].");
        }
    }

    private static void AssertRefusedOnFixedObstacle(BattleCreation creation, string id)
    {
        Assert.False(creation.Succeeded);
        Assert.Contains(
            creation.Errors,
            error => error.Code == BattleSetupErrorCode.FootprintOverlapsFixedObstacle && error.Units.SequenceEqual([new UnitId(id)]));
    }

    private static void AssertUnchanged(BattleState before, UnitActionResult result, string id)
    {
        Assert.Equal(Real(before, id), Real(result.State, id));
    }

    // ------------------------------------------------------------------------------------------------
    // 1. Gabarit : données et emprise dans les huit orientations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le profil du scénario jouable porte le gabarit du contrat : couché 600 × 1 800 × 500, yeux à 350 mm et 750 mm devant
    /// le centre, sans décalage latéral ; debout et agenouillé inchangés (yeux sur l'axe à 1 650 et 1 050).
    /// </summary>
    [Fact]
    public void ScenarioProfile_HasThe1800ProneTemplate_AndUnchangedStandingAndKneelingEyes()
    {
        UnitProfile scenario = ObservationScenario.Infantry;
        Assert.Equal(new PostureShape(new UnitBody(600m, 1800m, 500m), 350, 750, 0), scenario.Prone);
        Assert.Equal(new PostureShape(new UnitBody(600m, 600m, 1800m), 1650, 0, 0), scenario.Standing);
        Assert.Equal(new PostureShape(new UnitBody(600m, 600m, 1200m), 1050, 0, 0), scenario.Kneeling);
        Assert.Equal(Infantry(), scenario);
    }

    /// <summary>
    /// Emprise exacte d'un couché conscient avec profil, dans les huit orientations : centre ± 900·avant ± 300·droite, et la
    /// vue publique (dont le client tire dessin, sélection et ciblage) annonce 600 × 1 800 × 500 avec la même orientation.
    /// </summary>
    [Fact]
    public void ConsciousProne_FootprintIsCenterPlusMinus900AheadPlusMinus300Right_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, Posture.Prone));
            AssertProneFootprint(state, "P", 4, 4, heading);
            KnownUnit seen = Seen(state, "P");
            Assert.Equal((600, 1800, 500, heading, Posture.Prone), (seen.WidthMm, seen.DepthMm, seen.HeightMm, seen.Orientation, seen.Posture));
        }
    }

    /// <summary>
    /// Même gabarit pour un couché inconscient ou mort, avec ou sans profil (le corps sans profil porte explicitement le
    /// volume 600 × 1 800 × 500 : c'est la donnée du scénario), dans les huit orientations.
    /// </summary>
    [Fact]
    public void UnconsciousOrDeadProne_WithOrWithoutProfile_HaveTheSameFootprint_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            foreach (UnitCondition condition in new[] { UnitCondition.Unconscious, UnitCondition.Dead })
            {
                foreach (bool withProfile in new[] { true, false })
                {
                    BattleState state = Start(
                        Open(9, 9),
                        Unit("P", Side.Player, 0, 0, Direction.S),
                        Unit("C", Side.Player, 4, 4, heading, Posture.Prone, condition, withProfile));
                    AssertProneFootprint(state, "C", 4, 4, heading);
                    KnownUnit seen = Seen(state, "C");
                    Assert.Equal((600, 1800, 500), (seen.WidthMm, seen.DepthMm, seen.HeightMm));
                }
            }
        }
    }

    /// <summary>
    /// En orientation cardinale, le corps n'est pas raccourci : il dépasse de sa case de 900 − 750 = 150 mm devant et
    /// derrière, et reste à 300 mm du centre sur le travers (450 mm en deçà du bord). Face E en (4, 4) : x de 5 100 à 6 900,
    /// la case allant de 5 250 à 6 750.
    /// </summary>
    [Fact]
    public void CardinalProne_OverhangsItsCellBy150mmAheadAndBehind()
    {
        BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        BattleUnit unit = Real(state, "P");
        IReadOnlyList<Vec> corners = UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, W).Vertices;
        Surd maxX = corners.Select(v => v.X).Aggregate(Surd.Max);
        Surd minX = corners.Select(v => v.X).Aggregate(Surd.Min);
        Surd maxY = corners.Select(v => v.Y).Aggregate(Surd.Max);
        Surd minY = corners.Select(v => v.Y).Aggregate(Surd.Min);
        Assert.Equal(0, (maxX - (Surd)(6000 + 750)).CompareTo((Surd)150));
        Assert.Equal(0, ((Surd)(6000 - 750) - minX).CompareTo((Surd)150));
        Assert.Equal(0, maxY.CompareTo((Surd)6300));
        Assert.Equal(0, minY.CompareTo((Surd)5700));
    }

    // ------------------------------------------------------------------------------------------------
    // 2. Collisions et contacts à la création
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bord de la carte : face E en (0, 4), l'arrière atteint x = −900 &lt; −750 (bord ouest) : refus ; debout (−300) ou
    /// couché face N (x de −300 à 300) dans la même case : admis. Face N en (4, 0) : y = −900 &lt; −750 : refus. Mêmes
    /// règles pour un corps mort ou inconscient, avec ou sans profil.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingTheMapBorder_IsRefused_WhereStandingOrTurnedProneFits()
    {
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.E, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.W, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 4, 0, Direction.N, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 8, 4, Direction.E, Posture.Prone)), "P");
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.E)).Succeeded);
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.N, Posture.Prone)).Succeeded);

        foreach (UnitCondition condition in new[] { UnitCondition.Unconscious, UnitCondition.Dead })
        {
            foreach (bool withProfile in new[] { true, false })
            {
                BattleCreation creation = Create(
                    Open(9, 9),
                    Unit("P", Side.Player, 4, 4, Direction.S),
                    Unit("C", Side.Hostile, 0, 4, Direction.E, Posture.Prone, condition, withProfile));
                AssertRefusedOnFixedObstacle(creation, "C");
            }
        }
    }

    /// <summary>
    /// Mur standard (100 mm, centré sur l'arête) à l'est de (4, 4) : pavé x ∈ [6 700, 6 800]. Couché face E en (4, 4) : x
    /// jusqu'à 6 900 et y ∈ [5 700, 6 300] dans la longueur du mur : refus. Debout face E (x ≤ 6 300) ou couché face N
    /// (x ≤ 6 300) : admis.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingAWall_IsRefused_WhereStandingFits()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.E, WallType.Standard).Build();
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("C", Side.Player, 4, 4, Direction.W, Posture.Prone, UnitCondition.Dead, withProfile: false)), "C");
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.N, Posture.Prone)).Succeeded);
    }

    /// <summary>
    /// Case infranchissable (5, 4) : x ∈ [6 750, 8 250], y ∈ [5 250, 6 750]. Couché face E en (4, 4) (x jusqu'à 6 900) :
    /// refus. Couché face NE : sommet avant droit en (6 000 + 1 200h ; 6 000 − 600h) ≈ (6 848,5 ; 5 575,7), dans la case :
    /// refus. Debout face E ou NE (demi-diagonale 424,3 &lt; 750), couché face N : admis.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingAnImpassableCell_IsRefused_CardinalAndDiagonal_WhereStandingFits()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build();
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.NE, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("C", Side.Player, 4, 4, Direction.SW, Posture.Prone, UnitCondition.Unconscious)), "C");
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.NE)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.N, Posture.Prone)).Succeeded);
    }

    /// <summary>
    /// Deux couchés conscients face E en (3, 4) et (4, 4) : x ∈ [3 600, 5 400] et [5 100, 6 900], chevauchement de 300 mm
    /// (1 800 &gt; 1 500) : refus <see cref="BattleSetupErrorCode.ConsciousUnitsOverlap"/>. Côte à côte nord-sud, en (4, 3)
    /// et (4, 4) : y ∈ [4 200, 4 800] et [5 700, 6 300], 900 mm d'écart : admis, et sans contact (le Hostile n'est pas
    /// détecté au contact ; il est aussi hors du champ de P, face E : depuis l'œil (6 750 ; 4 500), le point visé le plus
    /// proche de l'axe, (6 900 ; 5 700), est à 150 mm devant et 1 200 mm sur le côté, hors du secteur de 45°).
    /// </summary>
    [Fact]
    public void Creation_TwoConsciousProneEastWestNeighbours_Overlap_NorthSouthNeighbours_DoNotEvenTouch()
    {
        BattleCreation overlap = Create(
            Open(9, 9),
            Unit("A", Side.Player, 3, 4, Direction.E, Posture.Prone),
            Unit("B", Side.Player, 4, 4, Direction.E, Posture.Prone));
        Assert.False(overlap.Succeeded);
        Assert.Contains(
            overlap.Errors,
            error => error.Code == BattleSetupErrorCode.ConsciousUnitsOverlap && error.Units.SequenceEqual([new UnitId("A"), new UnitId("B")]));

        BattleState state = Start(
            Open(9, 9),
            Unit("P", Side.Player, 4, 3, Direction.E, Posture.Prone),
            Unit("H", Side.Hostile, 4, 4, Direction.E, Posture.Prone));
        Assert.False(Knows(state, "H"));
    }

    /// <summary>
    /// Contact exact admis : sur une carte à cases de 1 800 mm, un couché face E en (0, 1) va de x = −900 (le bord ouest,
    /// au contact) à 900 ; un couché face E en (1, 1) va de 900 à 2 700 : les deux corps se touchent sans se chevaucher.
    /// La création réussit et le contact au repos fait connaître le Hostile au Joueur (M7-C07).
    /// </summary>
    [Fact]
    public void Creation_ExactContactOfTwoProneBodies_AndWithTheMapBorder_IsAdmitted()
    {
        BattleState state = Start(
            Open(4, 3, 1800),
            Unit("P", Side.Player, 0, 1, Direction.E, Posture.Prone),
            Unit("H", Side.Hostile, 1, 1, Direction.E, Posture.Prone));
        Assert.Contains(KnowledgeBasis.Contact, Seen(state, "H").Bases);
    }

    /// <summary>
    /// Les corps restent traversables : un couché conscient face E en (4, 4) (x jusqu'à 6 900) chevauche de 300 mm un corps
    /// couché face E en (5, 4) (x dès 6 600), mort ou inconscient, avec ou sans profil : la création est admise.
    /// </summary>
    [Fact]
    public void Creation_ConsciousProneOverlappingAProneBody_IsAdmitted()
    {
        foreach (UnitCondition condition in new[] { UnitCondition.Unconscious, UnitCondition.Dead })
        {
            foreach (bool withProfile in new[] { true, false })
            {
                BattleCreation creation = Create(
                    Open(9, 9),
                    Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone),
                    Unit("C", Side.Hostile, 5, 4, Direction.E, Posture.Prone, condition, withProfile));
                Assert.True(creation.Succeeded, string.Join(" | ", creation.Errors.Select(error => error.Message)));
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 3. Changements de posture
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Se coucher faute de place, la même case et la même orientation suffisant debout : case infranchissable (5, 4), mur à
    /// l'est de (4, 4), bord ouest de la carte (face E en (0, 4)), diagonale face NE contre (5, 4). Refus
    /// <see cref="ActionRefusal.Blocked"/> : l'unité réelle est inchangée (posture, orientation, TU, énergie).
    /// </summary>
    [Fact]
    public void LyingDown_WithoutRoomForThe1800Body_IsRefusedWithoutCost()
    {
        var cases = new (TacticalMap Map, int Column, Direction Heading, Posture From)[]
        {
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.E, Posture.Standing),
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.E, Posture.Kneeling),
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.NE, Posture.Standing),
            (new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.E, WallType.Standard).Build(), 4, Direction.E, Posture.Standing),
            (Open(9, 9), 0, Direction.E, Posture.Standing),
            (Open(9, 9), 0, Direction.W, Posture.Kneeling),
        };
        foreach ((TacticalMap map, int column, Direction heading, Posture from) in cases)
        {
            BattleState before = Start(map, Unit("P", Side.Player, column, 4, heading, from));
            UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
            Assert.Equal(BattleCommandRefusal.None, result.Refusal);
            Assert.Equal(ActionRefusal.Blocked, result.ActionRefusal);
            AssertUnchanged(before, result, "P");
            Assert.Equal((from, 60, 100), (Seen(result.State, "P").Posture, Seen(result.State, "P").Resources!.Tu, Seen(result.State, "P").Resources!.Energy));
        }
    }

    /// <summary>
    /// Se coucher contre une unité consciente : P debout face E en (4, 4) (x ≤ 6 300) et Q couché face E en (5, 4) (x dès
    /// 6 600) ne se touchent pas ; couché, P irait jusqu'à 6 900 : refus sans coût. Si Q est un corps (mort ou inconscient),
    /// il est traversable : P se couche, pour 8 TU.
    /// </summary>
    [Fact]
    public void LyingDown_AgainstAConsciousUnit_IsRefused_ButOverABody_IsAccepted()
    {
        BattleState before = Start(
            Open(9, 9),
            Unit("P", Side.Player, 4, 4, Direction.E),
            Unit("Q", Side.Player, 5, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(before, refused, "P");

        foreach (UnitCondition condition in new[] { UnitCondition.Unconscious, UnitCondition.Dead })
        {
            BattleState withBody = Start(
                Open(9, 9),
                Unit("P", Side.Player, 4, 4, Direction.E),
                Unit("Q", Side.Player, 5, 4, Direction.E, Posture.Prone, condition));
            UnitActionResult accepted = BattleRules.ChangePosture(withBody, new UnitId("P"), Posture.Prone);
            Assert.True(accepted.Accepted, accepted.Message);
            Assert.Equal((Posture.Prone, 52), (Seen(accepted.State, "P").Posture, Seen(accepted.State, "P").Resources!.Tu));
        }
    }

    /// <summary>
    /// En terrain dégagé, au coût du profil : debout → couché 8 TU, agenouillé → couché 4 TU, couché → debout 8 TU,
    /// couché → agenouillé 4 TU, sans énergie ; le couché prend l'emprise 600 × 1 800 × 500 orientée comme l'unité.
    /// </summary>
    [Fact]
    public void PostureChanges_InOpenGround_CostTheProfileAndApplyThe1800Body()
    {
        var transitions = new (Posture From, Posture To, int Tu)[]
        {
            (Posture.Standing, Posture.Prone, 8),
            (Posture.Kneeling, Posture.Prone, 4),
            (Posture.Prone, Posture.Standing, 8),
            (Posture.Prone, Posture.Kneeling, 4),
        };
        foreach ((Posture from, Posture to, int tu) in transitions)
        {
            foreach (Direction heading in new[] { Direction.E, Direction.SW })
            {
                BattleState before = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, from));
                UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), to);
                Assert.True(result.Accepted, result.Message);
                Assert.Equal(new StepCost(tu, 0), result.Cost);
                KnownUnit after = Seen(result.State, "P");
                Assert.Equal((to, heading, 60 - tu, 100), (after.Posture, after.Orientation, after.Resources!.Tu, after.Resources.Energy));
                if (to == Posture.Prone)
                {
                    Assert.Equal((600, 1800, 500), (after.WidthMm, after.DepthMm, after.HeightMm));
                    AssertProneFootprint(result.State, "P", 4, 4, heading);
                }
                else
                {
                    Assert.Equal(600, after.DepthMm);
                }
            }
        }
    }

    /// <summary>
    /// Se relever reste possible : couché face E en (4, 4) entre deux cases infranchissables (4, 3) et (4, 5), qui
    /// l'empêchent de pivoter (voir plus bas), et sur un corps couché en (5, 4) qu'il chevauche ; debout ou agenouillé
    /// (600 × 600), il tient dans sa case.
    /// </summary>
    [Fact]
    public void RisingFromProne_RemainsPossible_InACorridorAndOverABody()
    {
        TacticalMap corridor = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(4, 3)).Block(new GridPosition(4, 5)).Build();
        foreach ((Posture to, int tu) in new[] { (Posture.Standing, 8), (Posture.Kneeling, 4) })
        {
            BattleState before = Start(
                corridor,
                Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone),
                Unit("C", Side.Hostile, 5, 4, Direction.E, Posture.Prone, UnitCondition.Dead));
            UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), to);
            Assert.True(result.Accepted, result.Message);
            Assert.Equal((to, 60 - tu), (Seen(result.State, "P").Posture, Seen(result.State, "P").Resources!.Tu));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 4. Rotations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Volume balayé : couché face E en (4, 4) entre les cases infranchissables (4, 3) et (4, 5) (|y − 6 000| ≥ 750). Les
    /// poses E et W (|y − 6 000| ≤ 300) sont libres, mais un demi-tour, par le nord comme par le sud, balaie un disque de
    /// rayon √(900² + 300²) ≈ 948,7 &gt; 750 : refus sans coût. Debout, le rayon balayé est 300√2 ≈ 424,3 : demi-tour accepté,
    /// sens horaire, 4 TU.
    /// </summary>
    [Fact]
    public void ProneHalfTurn_BlockedOnBothSidesOfTheSweep_IsRefused_WhileStandingTurns()
    {
        TacticalMap corridor = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(4, 3)).Block(new GridPosition(4, 5)).Build();
        BattleState prone = Start(corridor, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.Rotate(prone, new UnitId("P"), Direction.W);
        Assert.Equal(BattleCommandRefusal.None, refused.Refusal);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(prone, refused, "P");
        AssertProneFootprint(refused.State, "P", 4, 4, Direction.E);

        BattleState standing = Start(corridor, Unit("P", Side.Player, 4, 4, Direction.E));
        UnitActionResult turned = BattleRules.Rotate(standing, new UnitId("P"), Direction.W);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((RotationSense.Clockwise, 56), (turned.Rotation, Seen(turned.State, "P").Resources!.Tu));
    }

    /// <summary>
    /// Le corps couché est centré sur sa case : pendant un demi-tour, l'avant balaie une moitié du disque de rayon ≈ 948,7 mm
    /// et l'arrière l'autre moitié, quel que soit le sens. Avec la seule case infranchissable (4, 5) au sud (y − 6 000 ≥ 750),
    /// les poses E et W sont libres mais le demi-tour est refusé dans les deux sens (par le nord, c'est l'arrière qui passe
    /// au sud), sans coût. Debout (rayon 424,3), le demi-tour est accepté, sens horaire, 4 TU.
    /// </summary>
    [Fact]
    public void ProneHalfTurn_WithASingleBlockOnOneSide_IsRefused_BecauseTheTailSweepsTheOtherHalf()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(4, 5)).Build();
        BattleState before = Start(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        UnitActionResult result = BattleRules.Rotate(before, new UnitId("P"), Direction.W);
        Assert.Equal(ActionRefusal.Blocked, result.ActionRefusal);
        AssertUnchanged(before, result, "P");

        BattleState standing = Start(map, Unit("P", Side.Player, 4, 4, Direction.E));
        UnitActionResult turned = BattleRules.Rotate(standing, new UnitId("P"), Direction.W);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((RotationSense.Clockwise, 56), (turned.Rotation, Seen(turned.State, "P").Resources!.Tu));
    }

    /// <summary>
    /// Un huitième de tour, E → NE, avec un mur au nord de (4, 4) (pavé y ∈ [5 200, 5 300], x ∈ [5 250, 6 750]) : face NE,
    /// le sommet avant gauche du couché est en (6 000 + 600h ; 6 000 − 1 200h) ≈ (6 424,3 ; 5 151,5), au-delà du mur ; le
    /// segment qui le joint au centre traverse le mur (en y = 5 250, x = 6 375) : refus sans coût. Debout, la demi-diagonale
    /// 424,3 reste loin du mur (y ≥ 5 575,7) : accepté, 1 TU. La même règle vaut pour la rotation vers une case
    /// (<see cref="BattleRules.RotateToward"/>) : vers (4, 0), face N, refus pour le couché.
    /// </summary>
    [Fact]
    public void ProneEighthTurn_IntoAWall_IsRefused_WhileStandingTurns_AndRotateTowardAppliesTheSameRule()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.N, WallType.Standard).Build();
        BattleState prone = Start(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.Rotate(prone, new UnitId("P"), Direction.NE);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(prone, refused, "P");

        UnitActionResult refusedToward = BattleRules.RotateToward(prone, new UnitId("P"), new GridPosition(4, 0));
        Assert.Equal(ActionRefusal.Blocked, refusedToward.ActionRefusal);
        AssertUnchanged(prone, refusedToward, "P");

        BattleState standing = Start(map, Unit("P", Side.Player, 4, 4, Direction.E));
        UnitActionResult turned = BattleRules.Rotate(standing, new UnitId("P"), Direction.NE);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal(59, Seen(turned.State, "P").Resources!.Tu);
    }

    /// <summary>
    /// Le balayage est borné par la demi-diagonale ≈ 948,7 mm : avec la seule case infranchissable (5, 3), dont le coin le
    /// plus proche (6 750 ; 5 250) est à 750√2 ≈ 1 060,7 mm du centre, un quart de tour E → N du couché est accepté (2 TU,
    /// sens antihoraire). Il en va de même vers une case, par <see cref="BattleRules.RotateToward"/> vers (4, 0), en terrain
    /// dégagé comme ici. L'emprise suit l'orientation finale N.
    /// </summary>
    [Fact]
    public void ProneQuarterTurn_PastADiagonalBlockBeyondTheSweptRadius_IsAccepted_ByRotateAndRotateToward()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 3)).Build();
        BattleState before = Start(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));

        UnitActionResult rotated = BattleRules.Rotate(before, new UnitId("P"), Direction.N);
        Assert.True(rotated.Accepted, rotated.Message);
        Assert.Equal((RotationSense.CounterClockwise, 58), (rotated.Rotation, Seen(rotated.State, "P").Resources!.Tu));
        AssertProneFootprint(rotated.State, "P", 4, 4, Direction.N);

        UnitActionResult toward = BattleRules.RotateToward(before, new UnitId("P"), new GridPosition(4, 0));
        Assert.True(toward.Accepted, toward.Message);
        Assert.Equal((Direction.N, 58), (Seen(toward.State, "P").Orientation, Seen(toward.State, "P").Resources!.Tu));
        AssertProneFootprint(toward.State, "P", 4, 4, Direction.N);
    }

    /// <summary>
    /// En terrain dégagé, le couché pivote vers chacune des sept autres orientations, au coût d'un TU par huitième (au plus
    /// court : 1, 2, 3 ou 4 huitièmes), et son emprise suit l'orientation finale.
    /// </summary>
    [Fact]
    public void ProneRotation_InOpenGround_IsAcceptedTowardEveryHeading_AndTheFootprintFollows()
    {
        BattleState before = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        foreach (Direction heading in Headings.Where(heading => heading != Direction.E))
        {
            int eighths = Math.Abs((int)heading - (int)Direction.E);
            eighths = Math.Min(eighths, 8 - eighths);
            UnitActionResult result = BattleRules.Rotate(before, new UnitId("P"), heading);
            Assert.True(result.Accepted, result.Message);
            Assert.Equal(60 - eighths, Seen(result.State, "P").Resources!.Tu);
            AssertProneFootprint(result.State, "P", 4, 4, heading);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 5. Yeux
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Position d'observation couchée, huit orientations : centre + 750·avant, à 350 mm. En diagonale, chaque composante du
    /// décalage vaut ±375√2 ≈ ±530,33 mm (exact). Le décalage projeté sur l'avant vaut 750, sur la droite 0 : l'œil est à
    /// 900 − 750 = 150 mm en arrière de l'avant du volume (tête de rayon 150 dont le bord avant est le bout du corps) et
    /// strictement à l'intérieur de l'emprise (|750| &lt; 900, |0| &lt; 300). La position publique
    /// (<see cref="BattleRules.ObservationPoint"/>) est la même, en <see cref="double"/>.
    /// </summary>
    [Fact]
    public void ProneEye_Is750mmAheadOfTheCenter_At350mm_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, Posture.Prone));
            EnginePoint eye = Perception.Eye(Real(state, "P"), W);
            Vec expected = Center(4, 4) + (Ahead(heading) * 750);
            Assert.True(Same(new Vec(eye.X, eye.Y), expected), $"{heading} : œil ({eye.X} ; {eye.Y}), attendu ({expected.X} ; {expected.Y}).");
            Assert.Equal(0, eye.Z.CompareTo(350));

            Vec offset = new Vec(eye.X, eye.Y) - Center(4, 4);
            Assert.Equal(0, offset.Dot(Ahead(heading)).CompareTo((Surd)750));
            Assert.Equal(0, offset.Dot(RightOf(heading)).CompareTo(Surd.Zero));
            Assert.Equal(0, ((Surd)900 - offset.Dot(Ahead(heading))).CompareTo((Surd)150));

            ObservationPoint shown = BattleRules.ObservationPoint(Seen(state, "P"), W)!.Value;
            double h = Math.Sqrt(2) / 2;
            (double fx, double fy) = heading switch
            {
                Direction.N => (0d, -1d),
                Direction.NE => (h, -h),
                Direction.E => (1d, 0d),
                Direction.SE => (h, h),
                Direction.S => (0d, 1d),
                Direction.SW => (-h, h),
                Direction.W => (-1d, 0d),
                _ => (-h, -h),
            };
            Assert.Equal(6000 + (750 * fx), shown.XMm, 6);
            Assert.Equal(6000 + (750 * fy), shown.YMm, 6);
            Assert.Equal(350d, shown.HeightMm, 6);
        }

        // Valeur exacte en diagonale, écrite sans multiplication : face NE, (6 000 + 375√2 ; 6 000 − 375√2).
        BattleState northEast = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, Direction.NE, Posture.Prone));
        EnginePoint diagonal = Perception.Eye(Real(northEast, "P"), W);
        Assert.Equal(0, diagonal.X.CompareTo(new Surd(6000, 375)));
        Assert.Equal(0, diagonal.Y.CompareTo(new Surd(6000, -375)));
    }

    /// <summary>Debout et agenouillé, huit orientations : yeux sur l'axe du centre, à 1 650 et 1 050 mm, inchangés.</summary>
    [Fact]
    public void StandingAndKneelingEyes_StayOnTheCenterAxis_At1650And1050_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            foreach ((Posture posture, int height) in new[] { (Posture.Standing, 1650), (Posture.Kneeling, 1050) })
            {
                BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, posture));
                EnginePoint eye = Perception.Eye(Real(state, "P"), W);
                Assert.True(Same(new Vec(eye.X, eye.Y), Center(4, 4)), $"{posture} {heading}");
                Assert.Equal(0, eye.Z.CompareTo(height));
                ObservationPoint shown = BattleRules.ObservationPoint(Seen(state, "P"), W)!.Value;
                Assert.Equal((6000d, 6000d, (double)height), (shown.XMm, shown.YMm, shown.HeightMm));
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 6. Conséquences sur la perception
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un couché voit grâce à son œil avancé ce que le centre de sa case ne verrait pas. P couché face E en (1, 5), œil en
    /// (2 250 ; 7 500 ; 350). H couché face W en (14, 5) : x ∈ [20 100, 21 900], y ∈ [7 200, 7 800], dessus à 500 mm. Point
    /// visé le plus proche : un coin du dessus (20 100 ; 7 200 ou 7 800 ; 500). Depuis l'œil : 17 850² + 300² + 150²
    /// = 318 735 000 ≤ 18 000² = 324 000 000, dans le champ (|dy| = 300 ≤ dx) : H est vu. Avec un profil identique dont
    /// l'œil couché est au centre (décalage 0), dx = 18 600 &gt; 18 000 pour tous les points visés : H n'est pas vu.
    /// </summary>
    [Fact]
    public void ProneObserver_SeesATarget_ThanksToTheEye750mmAhead_ThatTheCellCenterWouldNotSee()
    {
        BattleState forward = Start(
            Open(16, 11),
            Unit("P", Side.Player, 1, 5, Direction.E, Posture.Prone),
            Unit("H", Side.Hostile, 14, 5, Direction.W, Posture.Prone));
        Assert.Contains(KnowledgeBasis.Sight, Seen(forward, "H").Bases);

        BattleState centered = Start(
            Open(16, 11),
            Unit("P", Side.Player, 1, 5, Direction.E, Posture.Prone, profile: Infantry(proneEyeForward: 0)),
            Unit("H", Side.Hostile, 14, 5, Direction.W, Posture.Prone));
        Assert.False(Knows(centered, "H"));
    }

    /// <summary>
    /// La tête contre un muret : P couché face NE en (2, 9), muret de 1 000 mm en (3, 8) (x ∈ [3 750, 5 250],
    /// y ∈ [11 250, 12 750]). Le bord avant du couché est à 900 mm du centre le long de la diagonale NE, le coin du muret
    /// (3 750 ; 12 750) à 1 500·√2/2 ≈ 1 060,7 mm : la tête est à ≈ 160,7 mm du muret, sans le chevaucher. Son œil, en
    /// (3 000 + 375√2 ; 13 500 − 375√2) ≈ (3 530,3 ; 12 969,7) à 350 mm, regarde H agenouillé face SW en (6, 5) ; toute ligne
    /// vers un point visé de H traverse le muret à une hauteur au plus d'environ 600 mm &lt; 1 000 : H n'est pas vu.
    /// Agenouillé (4 TU), l'œil à 1 050 mm sur l'axe du centre passe au-dessus du muret vers le dessus de H (1 200 mm) : H
    /// est repéré par la vue.
    /// </summary>
    [Fact]
    public void ProneObserver_HeadAgainstALowWall_DoesNotSeeBeyond_ButKneelingSees()
    {
        TacticalMap map = new TacticalMapBuilder(12, 12, W).Block(new GridPosition(3, 8), 1000).Build();
        BattleState prone = Start(
            map,
            Unit("P", Side.Player, 2, 9, Direction.NE, Posture.Prone),
            Unit("H", Side.Hostile, 6, 5, Direction.SW, Posture.Kneeling));
        Assert.False(Knows(prone, "H"));

        UnitActionResult kneel = BattleRules.ChangePosture(prone, new UnitId("P"), Posture.Kneeling);
        Assert.True(kneel.Accepted, kneel.Message);
        Assert.Equal(new StepCost(4, 0), kneel.Cost);
        Assert.Contains(kneel.Sighted, unit => unit.Id == new UnitId("H"));
        Assert.Contains(KnowledgeBasis.Sight, Seen(kneel.State, "H").Bases);
    }

    /// <summary>
    /// Une cible couchée vue par la seule partie de son corps qui déborde de sa case. P debout face S en (6, 0), œil en
    /// (9 000 ; 0 ; 1 650). H couché face E en (5, 5) : x ∈ [6 600, 8 400] (la case s'arrête à 8 250), dessus à 500 mm.
    /// Bloc plein (3 000 mm) en (5, 4) : x ∈ [6 750, 8 250], y ∈ [5 250, 6 750]. Toute ligne vers un point visé d'abscisse
    /// au plus 8 250 entre dans le bloc : vers le centre (7 500 ; 7 500), en y = 5 250, x = 7 950 ; vers le coin
    /// (6 600 ; 7 200), x ≈ 7 250 ; vers (6 600 ; 7 800), x ≈ 7 385 ; à moins de 1 000 mm de haut. Vers les coins est
    /// (8 400 ; 7 200 ou 7 800), x = 9 000 − 600t reste &gt; 8 250 pour t ≤ 1 : la ligne longe la colonne 6, dégagée. H est
    /// donc vu par les seuls coins débordants. Contre-épreuve : H debout dans la même case (coins à x ≤ 7 800, dessus à
    /// 1 800) n'est pas vu, chaque ligne entrant dans le bloc (vers (7 800 ; 7 800), en y = 5 250, x ≈ 8 192). Avec un corps
    /// de 1 200 mm, qui s'arrêterait à x = 8 100 dans sa case, les coins est seraient eux aussi masqués (la ligne franchit
    /// x = 8 250 en y = 6 000 ou 6 500, dans le bloc).
    /// </summary>
    [Fact]
    public void ProneTarget_IsSeenOnlyThroughThePartOfItsBodyThatOverhangsItsCell()
    {
        TacticalMap map = new TacticalMapBuilder(12, 12, W).Block(new GridPosition(5, 4)).Build();
        BattleState prone = Start(
            map,
            Unit("P", Side.Player, 6, 0, Direction.S),
            Unit("H", Side.Hostile, 5, 5, Direction.E, Posture.Prone));
        Assert.Contains(KnowledgeBasis.Sight, Seen(prone, "H").Bases);

        BattleState standing = Start(
            map,
            Unit("P", Side.Player, 6, 0, Direction.S),
            Unit("H", Side.Hostile, 5, 5, Direction.E));
        Assert.False(Knows(standing, "H"));
    }
}
