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
/// la largeur (600) est perpendiculaire à la face, la profondeur (1 800) la suit. Ancrage par la tête (décision du
/// propriétaire du 12 décembre 2026) : le centre de la case est la tête, pivot des rotations, et le centre du volume est
/// 750 mm en arrière, le long de la face. L'emprise couchée est donc (centre − 750·avant) ± 900·avant ± 300·droite : elle
/// va de 150 mm devant le centre de la case à 1 650 mm derrière. En diagonale, h = √2/2 : les sommets valent par exemple,
/// face NE, depuis le centre de la case, (450h ; 150h) et (−150h ; −450h) pour l'avant, soit (318,2 ; 106,1) et
/// (−106,1 ; −318,2) mm, et (−1 950h ; 1 350h) et (−1 350h ; 1 950h) pour l'arrière.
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
    /// <summary>Gabarit couché ancré par la tête : centre du volume 750 mm en arrière du centre de la case.</summary>
    private static readonly UnitBody ProneBody = new(600m, 1800m, 500m, -750m);

    /// <summary>√2 / 2, exact.</summary>
    private static readonly Surd H = new(Rational.Zero, Rational.Half);

    /// <summary>
    /// Profil « fantassin » du contrat, écrit ici en entier : debout 600 × 600 × 1 800, yeux 1 650 ; agenouillé
    /// 600 × 600 × 1 200, yeux 1 050 ; couché 600 × 1 800 × 500 ancré par la tête (centre du volume 750 mm en arrière du
    /// centre de la case), yeux à 350 mm, 750 mm devant le centre du volume, donc au centre de la case ; champ 90° ; portée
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

    /// <summary>
    /// Sommets attendus de l'emprise couchée ancrée par la tête : centre du volume c = centre de la case − 750·avant, puis
    /// c ± 900·avant ± 300·droite.
    /// </summary>
    private static Vec[] ExpectedProneCorners(int column, int row, Direction heading)
    {
        Vec c = Center(column, row) - (Ahead(heading) * 750);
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
    /// Le profil du scénario jouable porte le gabarit du contrat : couché 600 × 1 800 × 500 ancré par la tête (centre du
    /// volume 750 mm en arrière du centre de la case), yeux à 350 mm et 750 mm devant le centre du volume, sans décalage
    /// latéral ; debout et agenouillé inchangés (yeux sur l'axe à 1 650 et 1 050).
    /// </summary>
    [Fact]
    public void ScenarioProfile_HasThe1800ProneTemplate_AndUnchangedStandingAndKneelingEyes()
    {
        UnitProfile scenario = ObservationScenario.Infantry;
        Assert.Equal(new PostureShape(new UnitBody(600m, 1800m, 500m, -750m), 350, 750, 0), scenario.Prone);
        Assert.Equal(new PostureShape(new UnitBody(600m, 600m, 1800m), 1650, 0, 0), scenario.Standing);
        Assert.Equal(new PostureShape(new UnitBody(600m, 600m, 1200m), 1050, 0, 0), scenario.Kneeling);
        // U1 (MEC-0009) : le profil du scénario reçoit en plus le barème expérimental de la marche basse (6 TU et 3 d'énergie) ;
        // U2 : celui de la reptation (8 TU et 4 d'énergie vers l'avant et l'avant-oblique, 10 et 5 sinon). Gabarits inchangés.
        Assert.Equal(
            Infantry() with
            {
                KneelingWalk = new MovementRules(6, 3, 1.5m),
                ProneCrawl = new CrawlRules(new MovementRules(8, 4, 1.5m), new MovementRules(10, 5, 1.5m)),
            },
            scenario);
    }

    /// <summary>
    /// Emprise exacte d'un couché conscient avec profil, dans les huit orientations : (centre de la case − 750·avant)
    /// ± 900·avant ± 300·droite, et la vue publique (dont le client tire dessin, sélection et ciblage) annonce
    /// 600 × 1 800 × 500, l'ancrage de −750 mm et la même orientation.
    /// </summary>
    [Fact]
    public void ConsciousProne_FootprintIsAnchoredByTheHead_750mmBehindTheCellCenter_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, Posture.Prone));
            AssertProneFootprint(state, "P", 4, 4, heading);
            KnownUnit seen = Seen(state, "P");
            Assert.Equal(
                (600, 1800, 500, -750, heading, Posture.Prone),
                (seen.WidthMm, seen.DepthMm, seen.HeightMm, seen.ForwardOffsetMm, seen.Orientation, seen.Posture));
        }
    }

    /// <summary>
    /// Même gabarit ancré pour un couché inconscient ou mort, avec ou sans profil (le corps sans profil porte explicitement
    /// le volume 600 × 1 800 × 500 ancré de −750 mm : c'est la donnée du scénario), dans les huit orientations.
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
                    Assert.Equal((600, 1800, 500, -750), (seen.WidthMm, seen.DepthMm, seen.HeightMm, seen.ForwardOffsetMm));
                }
            }
        }
    }

    /// <summary>
    /// En orientation cardinale, le corps n'est pas raccourci et, ancré par la tête, ne dépasse pas de sa case vers
    /// l'avant : son bord avant est à 900 − 750 = 150 mm devant le centre, 600 mm en deçà du bord de la case ; vers
    /// l'arrière, il s'étend à 900 + 750 = 1 650 mm du centre, soit 900 mm dans la case arrière ; sur le travers, il reste à
    /// 300 mm du centre (450 mm en deçà du bord). Face E en (4, 4) : x de 4 350 à 6 150, la case allant de 5 250 à 6 750.
    /// </summary>
    [Fact]
    public void CardinalProne_DoesNotOverhangAhead_AndReaches900mmIntoTheCellBehind()
    {
        BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        BattleUnit unit = Real(state, "P");
        IReadOnlyList<Vec> corners = UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, W).Vertices;
        Surd maxX = corners.Select(v => v.X).Aggregate(Surd.Max);
        Surd minX = corners.Select(v => v.X).Aggregate(Surd.Min);
        Surd maxY = corners.Select(v => v.Y).Aggregate(Surd.Max);
        Surd minY = corners.Select(v => v.Y).Aggregate(Surd.Min);
        Assert.Equal(0, (maxX - (Surd)6000).CompareTo((Surd)150));
        Assert.Equal(0, ((Surd)(6000 + 750) - maxX).CompareTo((Surd)600));
        Assert.Equal(0, ((Surd)(6000 - 750) - minX).CompareTo((Surd)900));
        Assert.Equal(0, maxY.CompareTo((Surd)6300));
        Assert.Equal(0, minY.CompareTo((Surd)5700));
    }

    // ------------------------------------------------------------------------------------------------
    // 2. Collisions et contacts à la création
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bord de la carte (x et y de −750 à 12 750) : le corps couché s'étend à 1 650 mm derrière le centre de sa case et à
    /// 150 mm devant. Face E en (0, 4), l'arrière atteint x = −1 650 &lt; −750 (bord ouest) : refus ; de même face W en
    /// (8, 4) (x jusqu'à 12 000 + 1 650 = 13 650 &gt; 12 750), face S en (4, 0) (y dès −1 650) et face N en (4, 8) (y jusqu'à
    /// 13 650). La tête vers le bord, le corps tient : face W en (0, 4) (x de −150 à 1 650), face E en (8, 4), face N en
    /// (4, 0) et face S en (4, 8) : admis ; debout (x dès −300) ou couché face N (x de −300 à 300) en (0, 4) : admis. Mêmes
    /// règles pour un corps mort ou inconscient, avec ou sans profil.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingTheMapBorder_IsRefused_WhereStandingOrTurnedProneFits()
    {
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.E, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 8, 4, Direction.W, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 4, 0, Direction.S, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(Open(9, 9), Unit("P", Side.Player, 4, 8, Direction.N, Posture.Prone)), "P");
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 0, 4, Direction.W, Posture.Prone)).Succeeded);
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 8, 4, Direction.E, Posture.Prone)).Succeeded);
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 4, 0, Direction.N, Posture.Prone)).Succeeded);
        Assert.True(Create(Open(9, 9), Unit("P", Side.Player, 4, 8, Direction.S, Posture.Prone)).Succeeded);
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
    /// Mur standard (100 mm, centré sur l'arête) à l'est de (4, 4) : pavé x ∈ [6 700, 6 800]. Couché face W en (4, 4) : le
    /// corps s'étend vers l'est jusqu'à x = 6 000 + 1 650 = 7 650, y ∈ [5 700, 6 300] dans la longueur du mur : refus, de
    /// même pour un corps mort sans profil. Debout face E (x ≤ 6 300), couché face N (x ≤ 6 300) ou couché face E, la tête
    /// vers le mur (x ≤ 6 150) : admis.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingAWall_IsRefused_WhereStandingFits()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.E, WallType.Standard).Build();
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.W, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("C", Side.Player, 4, 4, Direction.W, Posture.Prone, UnitCondition.Dead, withProfile: false)), "C");
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.N, Posture.Prone)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone)).Succeeded);
    }

    /// <summary>
    /// Case infranchissable (5, 4) : x ∈ [6 750, 8 250], y ∈ [5 250, 6 750]. Couché face W en (4, 4) (le corps s'étend
    /// jusqu'à x = 7 650) : refus. Couché face SW, l'arrière vers le nord-est : l'arête gauche du corps, du sommet avant
    /// (6 000 + 150h ; 6 000 + 450h) ≈ (6 106,1 ; 6 318,2) au sommet arrière (6 000 + 1 950h ; 6 000 − 1 350h)
    /// ≈ (7 378,9 ; 5 045,4), franchit x = 6 750 en y = 5 250 + 300√2 ≈ 5 674,3, dans la case : refus, pour un soldat comme
    /// pour un corps. Debout face E ou NE (demi-diagonale 424,3 &lt; 750), couché face N, ou couché la tête vers la case,
    /// face E (x ≤ 6 150) ou NE (x ≤ 6 000 + 450h ≈ 6 318,2) : admis.
    /// </summary>
    [Fact]
    public void Creation_ProneOverlappingAnImpassableCell_IsRefused_CardinalAndDiagonal_WhereStandingFits()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build();
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.W, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("P", Side.Player, 4, 4, Direction.SW, Posture.Prone)), "P");
        AssertRefusedOnFixedObstacle(Create(map, Unit("C", Side.Player, 4, 4, Direction.SW, Posture.Prone, UnitCondition.Unconscious)), "C");
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.NE)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.N, Posture.Prone)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone)).Succeeded);
        Assert.True(Create(map, Unit("P", Side.Player, 4, 4, Direction.NE, Posture.Prone)).Succeeded);
    }

    /// <summary>
    /// Deux couchés conscients face E en (3, 4) et (4, 4) : x ∈ [2 850, 4 650] et [4 350, 6 150], chevauchement de 300 mm
    /// (1 800 &gt; 1 500) : refus <see cref="BattleSetupErrorCode.ConsciousUnitsOverlap"/>. Côte à côte nord-sud, en (4, 3)
    /// et (4, 4) : y ∈ [4 200, 4 800] et [5 700, 6 300], 900 mm d'écart : admis, et sans contact (le Hostile n'est pas
    /// détecté au contact ; il est aussi hors du champ de P, face E : depuis l'œil, au centre de sa case (6 000 ; 4 500), le
    /// point visé le plus en avant, (6 150 ; 5 700), est à 150 mm devant et 1 200 mm sur le côté, hors du secteur de 45°).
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
    /// Contact exact admis. Ancré par la tête, un couché face E va de 1 650 mm à l'ouest du centre de sa case à 150 mm à
    /// l'est. Sur une carte à cases de 3 300 mm (x de −1 650 à 4 950), un couché face E en (0, 1) va de x = −1 650 (le bord
    /// ouest, au contact) à 150, et un couché face W en (1, 1) de 3 150 à 4 950 (le bord est, au contact) : la création
    /// réussit. Sur une carte à cases de 1 800 mm, un couché face W en (0, 1) va de x = −150 à 1 650, et un couché face W
    /// en (1, 1) de 1 650 à 3 450 : les pieds du premier touchent la tête du second sans chevauchement. La création réussit
    /// et le contact au repos fait connaître le Hostile au Joueur (M7-C07).
    /// </summary>
    [Fact]
    public void Creation_ExactContactOfTwoProneBodies_AndWithTheMapBorder_IsAdmitted()
    {
        BattleCreation borders = Create(
            Open(2, 3, 3300),
            Unit("P", Side.Player, 0, 1, Direction.E, Posture.Prone),
            Unit("Q", Side.Player, 1, 1, Direction.W, Posture.Prone));
        Assert.True(borders.Succeeded, string.Join(" | ", borders.Errors.Select(error => error.Message)));

        BattleState state = Start(
            Open(4, 3, 1800),
            Unit("P", Side.Player, 0, 1, Direction.W, Posture.Prone),
            Unit("H", Side.Hostile, 1, 1, Direction.W, Posture.Prone));
        Assert.Contains(KnowledgeBasis.Contact, Seen(state, "H").Bases);
    }

    /// <summary>
    /// Les corps restent traversables : un couché conscient face E en (4, 4) (x de 4 350 à 6 150) chevauche de 300 mm un
    /// corps couché face E en (5, 4) (x de 5 850 à 7 650), mort ou inconscient, avec ou sans profil : la création est
    /// admise.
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
    /// Se coucher faute de place, la même case et la même orientation suffisant debout ou agenouillé. Ancré par la tête, le
    /// corps couché s'étendrait jusqu'à 1 650 mm derrière le centre de la case : face W en (4, 4), dans la case
    /// infranchissable (5, 4) ou à travers le mur à l'est de (4, 4) (x jusqu'à 7 650) ; face SW, l'arrière vers le
    /// nord-est, dans (5, 4) ; face E en (0, 4), au-delà du bord ouest ; face W en (8, 4), au-delà du bord est. Refus
    /// <see cref="ActionRefusal.Blocked"/> : l'unité réelle est inchangée (posture, orientation, TU, énergie).
    /// </summary>
    [Fact]
    public void LyingDown_WithoutRoomForThe1800Body_IsRefusedWithoutCost()
    {
        var cases = new (TacticalMap Map, int Column, Direction Heading, Posture From)[]
        {
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.W, Posture.Standing),
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.W, Posture.Kneeling),
            (new TacticalMapBuilder(9, 9, W).Block(new GridPosition(5, 4)).Build(), 4, Direction.SW, Posture.Standing),
            (new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.E, WallType.Standard).Build(), 4, Direction.W, Posture.Standing),
            (Open(9, 9), 0, Direction.E, Posture.Standing),
            (Open(9, 9), 8, Direction.W, Posture.Kneeling),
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
    /// Se coucher contre une unité consciente : P debout face E en (4, 4) (x de 5 700 à 6 300) et Q couché face E en (3, 4)
    /// (x de 2 850 à 4 650) ne se touchent pas ; couché, P irait de 4 350 à 6 150, sur 300 mm du corps de Q : refus sans
    /// coût. Si Q est un corps (mort ou inconscient), il est traversable : P se couche, pour 8 TU. (Q est derrière P : face
    /// E en (5, 4), ancré par la tête, il irait de x = 5 850 à 7 650 et chevaucherait P debout dès la création.)
    /// </summary>
    [Fact]
    public void LyingDown_AgainstAConsciousUnit_IsRefused_ButOverABody_IsAccepted()
    {
        BattleState before = Start(
            Open(9, 9),
            Unit("P", Side.Player, 4, 4, Direction.E),
            Unit("Q", Side.Player, 3, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(before, refused, "P");

        foreach (UnitCondition condition in new[] { UnitCondition.Unconscious, UnitCondition.Dead })
        {
            BattleState withBody = Start(
                Open(9, 9),
                Unit("P", Side.Player, 4, 4, Direction.E),
                Unit("Q", Side.Player, 3, 4, Direction.E, Posture.Prone, condition));
            UnitActionResult accepted = BattleRules.ChangePosture(withBody, new UnitId("P"), Posture.Prone);
            Assert.True(accepted.Accepted, accepted.Message);
            Assert.Equal((Posture.Prone, 52), (Seen(accepted.State, "P").Posture, Seen(accepted.State, "P").Resources!.Tu));
        }
    }

    /// <summary>
    /// En terrain dégagé, au coût du profil : debout → couché 8 TU, agenouillé → couché 4 TU, couché → debout 8 TU,
    /// couché → agenouillé 4 TU, sans énergie ; le couché prend l'emprise 600 × 1 800 × 500 orientée comme l'unité et ancrée
    /// par la tête (−750 mm), debout et agenouillé l'emprise de 600 × 600 centrée sur la case.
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
                    Assert.Equal((600, 1800, 500, -750), (after.WidthMm, after.DepthMm, after.HeightMm, after.ForwardOffsetMm));
                    AssertProneFootprint(result.State, "P", 4, 4, heading);
                }
                else
                {
                    Assert.Equal((600, 0), (after.DepthMm, after.ForwardOffsetMm));
                }
            }
        }
    }

    /// <summary>
    /// Se relever reste possible : couché face E en (4, 4) entre deux cases infranchissables (4, 3) et (4, 5), qui
    /// l'empêchent de pivoter (voir plus bas), et sur un corps couché face E en (5, 4) (x de 5 850 à 7 650) qu'il chevauche
    /// de 300 mm ; debout ou agenouillé (600 × 600), il tient dans sa case.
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
    /// poses E et W (|y − 6 000| ≤ 300) sont libres, mais pendant un demi-tour autour de la tête, par le nord comme par le
    /// sud, l'arrière du corps balaie, du côté opposé au passage de la face, un demi-disque de rayon √(1 650² + 300²)
    /// ≈ 1 677,05 &gt; 750 : refus sans coût. Debout, le rayon balayé est 300√2 ≈ 424,3 : demi-tour accepté, sens horaire,
    /// 4 TU.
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
    /// Le corps couché pivote autour de sa tête, au centre de sa case : pendant une rotation, l'arrière balaie le côté
    /// opposé au passage de la face, jusqu'à √(1 650² + 300²) ≈ 1 677,05 mm du centre, et l'avant ne s'en écarte que de
    /// √(150² + 300²) ≈ 335,41 mm. Avec la seule case infranchissable (4, 5) au sud (y − 6 000 ≥ 750), un couché face E en
    /// (4, 4) tourne vers le sud (quart de tour horaire : la face passe au sud-est, l'arrière au nord-ouest ; 2 TU), mais
    /// pas vers le nord (l'arrière passerait au sud-ouest puis au sud : refus sans coût) ; son demi-tour vers l'ouest est
    /// horaire (la face par le sud, l'arrière par le nord ; 4 TU). Avec la seule case infranchissable (4, 3) au nord, le
    /// sens horaire est bloqué et le demi-tour passe par le sens antihoraire (4 TU). Debout (rayon 424,3), le demi-tour est
    /// accepté, sens horaire, 4 TU.
    /// </summary>
    [Fact]
    public void ProneRotation_WithASingleBlockOnOneSide_PivotsAboutTheHead_TheTailSweepingTheSideOppositeToTheFace()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(4, 5)).Build();
        BattleState before = Start(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));

        UnitActionResult towardSouth = BattleRules.Rotate(before, new UnitId("P"), Direction.S);
        Assert.True(towardSouth.Accepted, towardSouth.Message);
        Assert.Equal((RotationSense.Clockwise, 58), (towardSouth.Rotation, Seen(towardSouth.State, "P").Resources!.Tu));
        AssertProneFootprint(towardSouth.State, "P", 4, 4, Direction.S);

        UnitActionResult towardNorth = BattleRules.Rotate(before, new UnitId("P"), Direction.N);
        Assert.Equal(ActionRefusal.Blocked, towardNorth.ActionRefusal);
        AssertUnchanged(before, towardNorth, "P");

        UnitActionResult halfTurn = BattleRules.Rotate(before, new UnitId("P"), Direction.W);
        Assert.True(halfTurn.Accepted, halfTurn.Message);
        Assert.Equal((RotationSense.Clockwise, 56), (halfTurn.Rotation, Seen(halfTurn.State, "P").Resources!.Tu));
        AssertProneFootprint(halfTurn.State, "P", 4, 4, Direction.W);

        TacticalMap northOnly = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(4, 3)).Build();
        UnitActionResult otherWay = BattleRules.Rotate(Start(northOnly, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone)), new UnitId("P"), Direction.W);
        Assert.True(otherWay.Accepted, otherWay.Message);
        Assert.Equal((RotationSense.CounterClockwise, 56), (otherWay.Rotation, Seen(otherWay.State, "P").Resources!.Tu));

        BattleState standing = Start(map, Unit("P", Side.Player, 4, 4, Direction.E));
        UnitActionResult turned = BattleRules.Rotate(standing, new UnitId("P"), Direction.W);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((RotationSense.Clockwise, 56), (turned.Rotation, Seen(turned.State, "P").Resources!.Tu));
    }

    /// <summary>
    /// Un huitième de tour, E → SE, avec un mur au nord de (4, 4) (pavé y ∈ [5 200, 5 300], x ∈ [5 250, 6 750]) : l'arrière
    /// du couché passe au nord-ouest. Face SE, l'arête gauche du corps, du sommet avant (6 000 + 450h ; 6 000 − 150h)
    /// ≈ (6 318,2 ; 5 893,9) au sommet arrière (6 000 − 1 350h ; 6 000 − 1 950h) ≈ (5 045,4 ; 4 621,1), traverse le mur (en
    /// y = 5 300, x = 5 300 + 300√2 ≈ 5 724,3) : refus sans coût. Debout, la demi-diagonale 424,3 reste loin du mur
    /// (y ≥ 5 575,7) : accepté, 1 TU. La même règle vaut pour la rotation vers une case (<see cref="BattleRules.RotateToward"/>) :
    /// vers (4, 8), face S, refus pour le couché, dont le corps s'étendrait vers le nord jusqu'à y = 4 350, à travers le mur.
    /// La tête vers le mur, en revanche, le couché tourne : l'avant ne s'écarte pas de plus de √(150² + 300²) ≈ 335,41 mm
    /// du centre (y ≥ 5 664,6) et l'arrière passe au sud ; E → NE est accepté (1 TU), et vers (4, 0), face N (2 TU).
    /// </summary>
    [Fact]
    public void ProneEighthTurn_SwingingTheTailIntoAWall_IsRefused_WhileStandingTurns_AndRotateTowardAppliesTheSameRule()
    {
        TacticalMap map = new TacticalMapBuilder(9, 9, W).AddWall(new GridPosition(4, 4), Direction.N, WallType.Standard).Build();
        BattleState prone = Start(map, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.Rotate(prone, new UnitId("P"), Direction.SE);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(prone, refused, "P");

        UnitActionResult refusedToward = BattleRules.RotateToward(prone, new UnitId("P"), new GridPosition(4, 8));
        Assert.Equal(ActionRefusal.Blocked, refusedToward.ActionRefusal);
        AssertUnchanged(prone, refusedToward, "P");

        UnitActionResult headFirst = BattleRules.Rotate(prone, new UnitId("P"), Direction.NE);
        Assert.True(headFirst.Accepted, headFirst.Message);
        Assert.Equal(59, Seen(headFirst.State, "P").Resources!.Tu);
        UnitActionResult headFirstToward = BattleRules.RotateToward(prone, new UnitId("P"), new GridPosition(4, 0));
        Assert.True(headFirstToward.Accepted, headFirstToward.Message);
        Assert.Equal((Direction.N, 58), (Seen(headFirstToward.State, "P").Orientation, Seen(headFirstToward.State, "P").Resources!.Tu));

        BattleState standing = Start(map, Unit("P", Side.Player, 4, 4, Direction.E));
        UnitActionResult turned = BattleRules.Rotate(standing, new UnitId("P"), Direction.SE);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal(59, Seen(turned.State, "P").Resources!.Tu);
    }

    /// <summary>
    /// Autour de la tête, l'avant du couché ne balaie qu'un disque de rayon √(150² + 300²) ≈ 335,41 mm ; l'arrière, du côté
    /// opposé au passage de la face, va jusqu'à ≈ 1 677,05 mm. Avec la seule case infranchissable (5, 3), au nord-est, dont
    /// le coin le plus proche (6 750 ; 5 250) est à 750√2 ≈ 1 060,7 mm du centre, un quart de tour E → N du couché (la face
    /// passe au nord-est, l'arrière au sud-ouest) est accepté (2 TU, sens antihoraire). Il en va de même vers une case, par
    /// <see cref="BattleRules.RotateToward"/> vers (4, 0). L'emprise suit l'orientation finale N. Avec la seule case
    /// infranchissable (3, 5), au sud-ouest, à la même distance, l'arrière la balaie (face NE, à mi-chemin, ses sommets
    /// (6 000 − 1 950h ; 6 000 + 1 350h) ≈ (4 621,1 ; 6 954,6) et (6 000 − 1 350h ; 6 000 + 1 950h) ≈ (5 045,4 ; 7 378,9)
    /// sont dans la case) : les deux commandes sont refusées, sans coût, bien que la pose finale N soit libre.
    /// </summary>
    [Fact]
    public void ProneQuarterTurn_PastADiagonalBlockOnTheHeadSide_IsAccepted_ByRotateAndRotateToward_ButNotOnTheTailSide()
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

        TacticalMap tailSide = new TacticalMapBuilder(9, 9, W).Block(new GridPosition(3, 5)).Build();
        BattleState blocked = Start(tailSide, Unit("P", Side.Player, 4, 4, Direction.E, Posture.Prone));
        UnitActionResult refused = BattleRules.Rotate(blocked, new UnitId("P"), Direction.N);
        Assert.Equal(ActionRefusal.Blocked, refused.ActionRefusal);
        AssertUnchanged(blocked, refused, "P");
        UnitActionResult refusedToward = BattleRules.RotateToward(blocked, new UnitId("P"), new GridPosition(4, 0));
        Assert.Equal(ActionRefusal.Blocked, refusedToward.ActionRefusal);
        AssertUnchanged(blocked, refusedToward, "P");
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
    /// Position d'observation couchée, huit orientations : au centre de la case, la tête, à 350 mm ; c'est 750 mm devant le
    /// centre du volume, lui-même 750 mm en arrière du centre de la case (en diagonale, chaque composante de ce décalage vaut
    /// ±375√2 ≈ ±530,33 mm, exact). Depuis le centre du volume, le décalage de l'œil projeté sur l'avant vaut 750, sur la
    /// droite 0 : l'œil est à 900 − 750 = 150 mm en arrière de l'avant du volume (tête de rayon 150 dont le bord avant est
    /// le bout du corps) et strictement à l'intérieur de l'emprise (|750| &lt; 900, |0| &lt; 300). La position publique
    /// (<see cref="BattleRules.ObservationPoint"/>) est la même, en <see cref="double"/> : (6 000 ; 6 000 ; 350) dans les
    /// huit orientations.
    /// </summary>
    [Fact]
    public void ProneEye_IsAtTheCellCenter_750mmAheadOfTheVolumeCenter_At350mm_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            BattleState state = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, heading, Posture.Prone));
            BattleUnit unit = Real(state, "P");
            EnginePoint eye = Perception.Eye(unit, W);
            Assert.True(Same(new Vec(eye.X, eye.Y), Center(4, 4)), $"{heading} : œil ({eye.X} ; {eye.Y}), attendu (6 000 ; 6 000).");
            Assert.Equal(0, eye.Z.CompareTo(350));

            // Centre du volume : moyenne des quatre sommets de l'emprise exacte que le moteur heurte.
            IReadOnlyList<Vec> corners = UnitFootprints.Polygon(unit.Position, unit.Orientation, unit.Body, W).Vertices;
            Vec volumeCenter = (corners[0] + corners[1] + corners[2] + corners[3]) * Rational.Of(1, 4);
            Vec expectedCenter = Center(4, 4) - (Ahead(heading) * 750);
            Assert.True(
                Same(volumeCenter, expectedCenter),
                $"{heading} : centre du volume ({volumeCenter.X} ; {volumeCenter.Y}), attendu ({expectedCenter.X} ; {expectedCenter.Y}).");

            Vec offset = new Vec(eye.X, eye.Y) - volumeCenter;
            Assert.Equal(0, offset.Dot(Ahead(heading)).CompareTo((Surd)750));
            Assert.Equal(0, offset.Dot(RightOf(heading)).CompareTo(Surd.Zero));
            Assert.Equal(0, ((Surd)900 - offset.Dot(Ahead(heading))).CompareTo((Surd)150));

            ObservationPoint shown = BattleRules.ObservationPoint(Seen(state, "P"), W)!.Value;
            Assert.Equal(6000d, shown.XMm, 6);
            Assert.Equal(6000d, shown.YMm, 6);
            Assert.Equal(350d, shown.HeightMm, 6);
        }

        // Valeurs exactes en diagonale, écrites sans multiplication : face NE, œil en (6 000 ; 6 000), centre du volume en
        // (6 000 − 375√2 ; 6 000 + 375√2).
        BattleState northEast = Start(Open(9, 9), Unit("P", Side.Player, 4, 4, Direction.NE, Posture.Prone));
        BattleUnit diagonalUnit = Real(northEast, "P");
        EnginePoint diagonal = Perception.Eye(diagonalUnit, W);
        Assert.Equal(0, diagonal.X.CompareTo((Surd)6000));
        Assert.Equal(0, diagonal.Y.CompareTo((Surd)6000));
        IReadOnlyList<Vec> diagonalCorners = UnitFootprints.Polygon(diagonalUnit.Position, diagonalUnit.Orientation, diagonalUnit.Body, W).Vertices;
        Vec diagonalCenter = (diagonalCorners[0] + diagonalCorners[1] + diagonalCorners[2] + diagonalCorners[3]) * Rational.Of(1, 4);
        Assert.Equal(0, diagonalCenter.X.CompareTo(new Surd(6000, -375)));
        Assert.Equal(0, diagonalCenter.Y.CompareTo(new Surd(6000, 375)));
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
    /// Un couché voit grâce à son œil, à la tête, ce que le centre de son volume ne verrait pas. P couché face E en (1, 5),
    /// œil au centre de sa case, en (1 500 ; 7 500 ; 350). H couché face W en (13, 5), ancré par la tête : x ∈ [19 350,
    /// 21 150], y ∈ [7 200, 7 800], dessus à 500 mm. Point visé le plus proche : un coin du dessus (19 350 ; 7 200 ou
    /// 7 800 ; 500). Depuis l'œil : 17 850² + 300² + 150² = 318 735 000 ≤ 18 000² = 324 000 000, dans le champ
    /// (|dy| = 300 ≤ dx) : H est vu. Avec un profil identique dont l'œil couché est au centre du volume (décalage 0), en
    /// (750 ; 7 500 ; 350), dx ≥ 18 600 &gt; 18 000 pour tous les points visés : H n'est pas vu.
    /// </summary>
    [Fact]
    public void ProneObserver_SeesATarget_ThanksToTheEyeAtTheHead_ThatTheVolumeCenterWouldNotSee()
    {
        // H est en (13, 5) : en (14, 5), ancré par la tête, son corps commencerait à x = 20 850, hors de portée de l'œil.
        BattleState forward = Start(
            Open(16, 11),
            Unit("P", Side.Player, 1, 5, Direction.E, Posture.Prone),
            Unit("H", Side.Hostile, 13, 5, Direction.W, Posture.Prone));
        Assert.Contains(KnowledgeBasis.Sight, Seen(forward, "H").Bases);

        BattleState centered = Start(
            Open(16, 11),
            Unit("P", Side.Player, 1, 5, Direction.E, Posture.Prone, profile: Infantry(proneEyeForward: 0)),
            Unit("H", Side.Hostile, 13, 5, Direction.W, Posture.Prone));
        Assert.False(Knows(centered, "H"));
    }

    /// <summary>
    /// Derrière un muret : P couché face NE en (2, 9), muret de 1 000 mm en (3, 8) (x ∈ [3 750, 5 250],
    /// y ∈ [11 250, 12 750]). Ancré par la tête, le bord avant du couché est à 150 mm du centre de sa case le long de la
    /// diagonale NE, et le coin du muret (3 750 ; 12 750) à 750√2 ≈ 1 060,7 mm de ce centre : la tête en est à ≈ 910,7 mm,
    /// sans le chevaucher. Son œil, au centre de sa case (3 000 ; 13 500), à 350 mm, regarde H agenouillé face SW en
    /// (6, 5) ; toute ligne vers un point visé de H entre dans le muret (au plus tard vers t ≈ 0,135 du trajet) et le
    /// traverse à une hauteur d'au plus 350 + 850 × 0,375 = 668,75 mm &lt; 1 000 : H n'est pas vu. Agenouillé (4 TU),
    /// l'œil à 1 050 mm au même point passe au-dessus du muret vers le dessus de H (1 200 mm), à 1 068,75 mm au moins dans
    /// le muret : H est repéré par la vue.
    /// </summary>
    [Fact]
    public void ProneObserver_BehindALowWall_DoesNotSeeBeyond_ButKneelingSees()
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
    /// (9 000 ; 0 ; 1 650). H couché face E en (5, 5), ancré par la tête : x ∈ [5 850, 7 650] (sa case commence à 6 750 :
    /// les pieds débordent de 900 mm à l'ouest), y ∈ [7 200, 7 800], dessus à 500 mm. Bloc plein (3 000 mm) en (5, 4) :
    /// x ∈ [6 750, 8 250], y ∈ [5 250, 6 750]. Les lignes vers les points visés entrent dans le bloc, sauf une : vers le
    /// centre du volume (6 750 ; 7 500), en y = 5 250, x = 7 425 ; vers les coins avant (7 650 ; 7 200) et (7 650 ; 7 800),
    /// x = 8 015,625 et ≈ 8 091,3 ; vers le coin arrière droit (5 850 ; 7 800), x ≈ 6 879,8 ; toutes à moins de 3 000 mm
    /// de haut. Vers le coin arrière gauche (5 850 ; 7 200), la ligne x = 9 000 − 3 150t,
    /// y = 7 200t passe en y = 5 250 à x = 6 703,125 &lt; 6 750, à l'ouest du bloc, puis s'en écarte : H est vu par ce seul
    /// coin débordant. Contre-épreuve : H debout dans la même case (coins à x ≥ 7 200, dessus à 1 800) n'est pas vu, chaque
    /// ligne entrant dans le bloc (vers (7 200 ; 7 200), en y = 5 250, x = 7 687,5 ; vers (7 800 ; 7 800), x ≈ 8 192).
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
