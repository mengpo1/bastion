using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de l'ancrage du personnage couché par la tête (décision du propriétaire du 12 décembre
/// 2026 ; étude <c>docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md</c>, §2.1 à §2.9). Écrits par un agent distinct du
/// développeur, depuis la décision, l'étude et la géométrie : seule l'API publique du moteur est employée, et aucun attendu
/// n'est recopié d'une sortie du moteur.
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud, z vers le haut ; cases de 1 500 mm, centre de la case (c, l) en (1 500·c, 1 500·l).
/// θ compté du nord dans le sens horaire ; face = (sin θ, −cos θ), droite = (cos θ, sin θ) ; h = √2/2.
/// </para>
/// <para>
/// Couché ancré : la case de l'unité (case de référence) est celle de la tête ; le volume de 600 × 1 800 × 500 mm a son
/// centre à 750 mm derrière le centre de la case, le long de la face. Dans le repère (u le long de la face, v le long de la
/// droite) centré sur la case : u ∈ [−1 650, 150], v ∈ [−300, 300] ; coins avant 150·face ± 300·droite, coins arrière
/// −1 650·face ± 300·droite. En diagonale, l'extrême du corps selon un axe de la carte vaut 450h ≈ 318,198 mm du côté de la
/// face (coin avant, coordonnée transverse ±150h ≈ ±106,066) et 1 950h ≈ 1 378,858 mm du côté opposé (coin arrière,
/// transverse ±1 350h ≈ ±954,594). Rayons de rotation autour du centre de la case : 335,4 mm pour les coins avant,
/// √(1 650² + 300²) ≈ 1 677,05 mm pour les coins arrière.
/// </para>
/// <para>
/// Toutes les données (profil, volumes, cartes, unités) sont fixées ici, sans l'outillage partagé. Sensibilité : avec
/// <see cref="ProneBody"/> centré (décalage 0 au lieu de −750), ces tests doivent échouer en grand nombre.
/// </para>
/// </remarks>
public class ProneAnchoringAcceptanceTests
{
    private const int Cell = 1500;

    /// <summary>√2 / 2.</summary>
    private static readonly double H = Math.Sqrt(2) / 2;

    private static readonly Direction[] Headings =
        [Direction.N, Direction.NE, Direction.E, Direction.SE, Direction.S, Direction.SW, Direction.W, Direction.NW];

    private static readonly Direction[] Cardinals = [Direction.N, Direction.E, Direction.S, Direction.W];

    private static readonly Direction[] Diagonals = [Direction.NE, Direction.SE, Direction.SW, Direction.NW];

    private static readonly UnitBody StandingBody = new(600m, 600m, 1800m);

    private static readonly UnitBody KneelingBody = new(600m, 600m, 1200m);

    /// <summary>
    /// Couché, conscient, inconscient ou mort (décision du 12 décembre 2026) : 600 × 1 800 × 500 mm, centre du volume à
    /// 750 mm derrière le centre de la case de référence, le long de la face. C'est la seule donnée d'ancrage du fichier.
    /// </summary>
    private static readonly UnitBody ProneBody = new(600m, 1800m, 500m, -750m);

    /// <summary>
    /// Profil « fantassin » de la décision : debout 600 × 600 × 1 800, œil à 1 650 ; à genou 600 × 600 × 1 200, œil à 1 050 ;
    /// couché ancré, œil à 350 mm et 750 mm devant le centre du volume, donc au centre de la case. Champ de 90°, portée de
    /// 18 000 mm, 1 TU par huitième de tour ; coûts de test : debout ↔ à genou 4 TU, à genou ↔ couché 4 TU, debout ↔ couché
    /// 8 TU, sans énergie.
    /// </summary>
    private static readonly UnitProfile Infantry = new(
        "fantassin",
        new PostureShape(StandingBody, 1650),
        new PostureShape(KneelingBody, 1050),
        new PostureShape(ProneBody, 350, 750),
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

    /// <summary>Face proche d'une sonde : 1 mm dans le corps visé, au contact exact, ou 1 mm en deçà.</summary>
    private enum Fit
    {
        Overlap,
        Contact,
        Gap,
    }

    /// <summary>États couchés de la décision : conscient avec profil ; inconscient et mort, avec et sans profil.</summary>
    public static TheoryData<UnitCondition, bool> ProneStates => new()
    {
        { UnitCondition.ConsciousFit, true },
        { UnitCondition.Unconscious, true },
        { UnitCondition.Unconscious, false },
        { UnitCondition.Dead, true },
        { UnitCondition.Dead, false },
    };

    /// <summary>Corps : inconscient et mort, avec et sans profil.</summary>
    public static TheoryData<UnitCondition, bool> BodyStates => new()
    {
        { UnitCondition.Unconscious, true },
        { UnitCondition.Unconscious, false },
        { UnitCondition.Dead, true },
        { UnitCondition.Dead, false },
    };

    // ------------------------------------------------------------------------------------------------
    // Outillage local
    // ------------------------------------------------------------------------------------------------

    /// <summary>Ressources pleines, sans récupération : 60 TU, 100 d'énergie.</summary>
    private static UnitResources Full => new(60, 0, 100, 0, 60, 100);

    private static GridPosition At(int column, int row) => new(column, row);

    private static TacticalMap Open(int columns, int rows, int cellMm = Cell) => new TacticalMapBuilder(columns, rows, cellMm).Build();

    private static TacticalMap Map(int columns, int rows, Func<TacticalMapBuilder, TacticalMapBuilder> build) =>
        build(new TacticalMapBuilder(columns, rows, Cell)).Build();

    /// <summary>
    /// Unité de test : avec profil, son volume est celui du profil pour sa posture ; sans profil, le même volume, donné
    /// explicitement (corps sans profil).
    /// </summary>
    private static BattleUnitSetup Member(
        string id,
        Side side,
        int column,
        int row,
        Direction heading,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit,
        bool withProfile = true)
    {
        UnitBody body = posture switch
        {
            Posture.Standing => StandingBody,
            Posture.Kneeling => KneelingBody,
            _ => ProneBody,
        };
        return new BattleUnitSetup(new UnitId(id), side, condition, posture, At(column, row), heading, body, Full, withProfile ? Infantry : null);
    }

    /// <summary>
    /// Sonde : unité consciente debout, sans profil (elle ne voit rien et ne pivote pas), d'emprise
    /// <paramref name="widthMm"/> × <paramref name="depthMm"/>, la profondeur le long de son orientation, centrée sur sa case.
    /// </summary>
    private static BattleUnitSetup Probe(string id, int column, int row, Direction heading, int widthMm, int depthMm, Side side = Side.Player) =>
        new(new UnitId(id), side, UnitCondition.ConsciousFit, Posture.Standing, At(column, row), heading, new UnitBody(widthMm, depthMm, 1800m), Full);

    private static BattleCreation Create(TacticalMap map, params BattleUnitSetup[] units) => CreateWith(map, units, []);

    private static BattleCreation CreateWith(TacticalMap map, BattleUnitSetup[] units, DeclaredKnowledge[] declared) =>
        BattleRules.Create(new BattleScenario(map, units, new SideRelations("j-h", "j-n", "h-n"), declared, [], MovementRules.Initial));

    private static BattleState Created(BattleCreation creation)
    {
        Assert.True(creation.Succeeded, "Création refusée : " + Describe(creation));
        return creation.State!;
    }

    /// <summary>Bataille créée sans erreur puis commencée (tour 1, phase Joueur).</summary>
    private static BattleState Start(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleProgress begun = BattleRules.Begin(Created(Create(map, units)));
        Assert.True(begun.Accepted, begun.Message);
        return begun.State;
    }

    private static string Describe(BattleCreation creation) =>
        string.Join(" | ", creation.Errors.Select(error => $"{error.Code} [{string.Join(",", error.Units)}] {error.Message}"));

    private static void AssertRefusedOnFixedObstacle(BattleCreation creation, string id, string context)
    {
        Assert.False(creation.Succeeded, $"{context} : création admise.");
        Assert.Contains(
            creation.Errors,
            error => error.Code == BattleSetupErrorCode.FootprintOverlapsFixedObstacle && error.Units.Count == 1 && error.Units[0].Value == id);
    }

    private static void AssertConsciousOverlap(BattleCreation creation, string first, string second, string context)
    {
        Assert.False(creation.Succeeded, $"{context} : création admise.");
        Assert.Contains(
            creation.Errors,
            error => error.Code == BattleSetupErrorCode.ConsciousUnitsOverlap
                && error.Units.Count == 2 && error.Units[0].Value == first && error.Units[1].Value == second);
    }

    /// <summary>L'unité telle que son propre camp la connaît (case, orientation, posture, volume, profil, ressources).</summary>
    private static KnownUnit Own(BattleState state, string id)
    {
        foreach (Side side in Enum.GetValues<Side>())
        {
            KnownUnit? unit = state.ViewOf(side).Units.SingleOrDefault(known => known.Id.Value == id && known.Side == side);
            if (unit is not null)
            {
                return unit;
            }
        }

        throw new InvalidOperationException($"Unité {id} absente de la vue de son camp.");
    }

    private static KnownUnit? Seen(BattleState state, string id, Side observer = Side.Player) =>
        state.ViewOf(observer).Units.SingleOrDefault(unit => unit.Id.Value == id);

    /// <summary>Sources de la connaissance de <paramref name="id"/> dans la vue de <paramref name="observer"/>, ou « inconnue ».</summary>
    private static string Bases(BattleState state, string id, Side observer = Side.Player) =>
        Seen(state, id, observer) is KnownUnit unit ? string.Join(",", unit.Bases) : "inconnue";

    private static int Tu(BattleState state, string id) => Own(state, id).Resources!.Tu;

    /// <summary>Cases dans l'ordre des lignes, puis des colonnes : une zone se compare sans dépendre de l'ordre rendu.</summary>
    private static GridPosition[] RowMajor(IEnumerable<GridPosition> cells) => [.. cells.OrderBy(cell => cell.Row).ThenBy(cell => cell.Column)];

    /// <summary>Face unitaire, écrite à la main : N = (0, −1), puis sens horaire.</summary>
    private static (double X, double Y) Face(Direction heading) => heading switch
    {
        Direction.N => (0, -1),
        Direction.NE => (H, -H),
        Direction.E => (1, 0),
        Direction.SE => (H, H),
        Direction.S => (0, 1),
        Direction.SW => (-H, H),
        Direction.W => (-1, 0),
        Direction.NW => (-H, -H),
        _ => throw new ArgumentOutOfRangeException(nameof(heading)),
    };

    /// <summary>Case arrière : la voisine opposée à la face, écrite à la main, diagonale comprise.</summary>
    private static GridPosition Behind(int column, int row, Direction heading) => heading switch
    {
        Direction.N => At(column, row + 1),
        Direction.NE => At(column - 1, row + 1),
        Direction.E => At(column - 1, row),
        Direction.SE => At(column - 1, row - 1),
        Direction.S => At(column, row - 1),
        Direction.SW => At(column + 1, row - 1),
        Direction.W => At(column + 1, row),
        Direction.NW => At(column + 1, row + 1),
        _ => throw new ArgumentOutOfRangeException(nameof(heading)),
    };

    /// <summary>Pas d'une case dans une direction cardinale, écrit à la main.</summary>
    private static (int Columns, int Rows) Step(Direction cardinal) => cardinal switch
    {
        Direction.N => (0, -1),
        Direction.E => (1, 0),
        Direction.S => (0, 1),
        Direction.W => (-1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(cardinal)),
    };

    /// <summary>Centre attendu du volume couché : centre de la case − 750·face.</summary>
    private static (double X, double Y) ProneCenter(int column, int row, Direction heading)
    {
        (double fx, double fy) = Face(heading);
        return ((column * Cell) - (750 * fx), (row * Cell) - (750 * fy));
    }

    /// <summary>
    /// Orientation tournée de <paramref name="eighths"/> huitièmes de tour dans le sens horaire (les valeurs de
    /// <see cref="Direction"/> croissent dans ce sens).
    /// </summary>
    private static Direction Turned(Direction heading, int eighths) => (Direction)(((int)heading + eighths + 8) % 8);

    /// <summary>Arêtes avant de la case de référence : celle de la face en cardinal, les deux composantes en diagonale.</summary>
    private static Direction[] FrontEdges(Direction heading) =>
        heading.IsDiagonal() ? [Turned(heading, -1), Turned(heading, 1)] : [heading];

    private static void AssertGround(double x, double y, GroundPoint actual, string context) =>
        Assert.True(
            Math.Abs(actual.XMm - x) < 1e-6 && Math.Abs(actual.YMm - y) < 1e-6,
            $"{context} : centre du volume ({actual.XMm} ; {actual.YMm}), attendu ({x} ; {y}).");

    private static void AssertEye(KnownUnit unit, double x, double y, double height, string context)
    {
        ObservationPoint? shown = BattleRules.ObservationPoint(unit, Cell);
        Assert.True(
            shown is ObservationPoint point
                && Math.Abs(point.XMm - x) < 1e-6 && Math.Abs(point.YMm - y) < 1e-6 && Math.Abs(point.HeightMm - height) < 1e-6,
            $"{context} : œil {shown?.ToString() ?? "absent"}, attendu ({x} ; {y} ; {height}).");
    }

    /// <summary>Action refusée faute de place : ni coût, ni changement de l'unité, ni sens de rotation.</summary>
    private static void AssertBlockedWithoutCost(BattleState before, UnitActionResult result, string id, string context)
    {
        Assert.Equal(BattleCommandRefusal.None, result.Refusal);
        Assert.True(result.ActionRefusal == ActionRefusal.Blocked, $"{context} : {result.Message}");
        Assert.Equal(RotationSense.None, result.Rotation);
        KnownUnit was = Own(before, id);
        KnownUnit now = Own(result.State, id);
        Assert.Equal((was.Posture, was.Position, was.Orientation, was.Resources), (now.Posture, now.Position, now.Orientation, now.Resources));
    }

    /// <summary>
    /// Bataille de 9 × 9 cases : H, Hostile couché en (4, 4) (centre (6 000 ; 6 000)) orienté <paramref name="heading"/>, et la
    /// sonde S du Joueur sur la case à <paramref name="cells"/> cases de (4, 4) dans la direction cardinale
    /// <paramref name="toward"/>, orientée dans cette direction, de largeur <paramref name="widthMm"/> ; sa face proche est à
    /// <paramref name="nearMm"/> mm du centre de (4, 4) le long de <paramref name="toward"/>, d'où sa profondeur
    /// 2·(1 500·cells − nearMm).
    /// </summary>
    private static BattleCreation WithProbe(Direction heading, UnitCondition condition, bool withProfile, Direction toward, int cells, int nearMm, int widthMm)
    {
        (int columns, int rows) = Step(toward);
        return Create(
            Open(9, 9),
            Member("H", Side.Hostile, 4, 4, heading, Posture.Prone, condition, withProfile),
            Probe("S", 4 + (cells * columns), 4 + (cells * rows), toward, widthMm, 2 * ((Cell * cells) - nearMm)));
    }

    /// <summary>
    /// Constat d'une sonde (M6-C01, M7-C07) : contre un couché conscient, un chevauchement intérieur refuse la création ;
    /// sinon la création est admise, et le Joueur connaît H par contact s'il y a contact ou, pour un corps, recouvrement ; il
    /// l'ignore s'il reste un écart (la sonde, sans profil, ne voit rien).
    /// </summary>
    private static void AssertProbe(BattleCreation creation, UnitCondition condition, Fit fit, string context)
    {
        if (fit == Fit.Overlap && condition == UnitCondition.ConsciousFit)
        {
            AssertConsciousOverlap(creation, "H", "S", context);
            return;
        }

        Assert.True(creation.Succeeded, $"{context} : création refusée : {Describe(creation)}");
        string expected = fit == Fit.Gap ? "inconnue" : nameof(KnowledgeBasis.Contact);
        string actual = Bases(creation.State!, "H");
        Assert.True(actual == expected, $"{context} : H « {actual} » dans la vue du Joueur, attendu « {expected} ».");
    }

    // ------------------------------------------------------------------------------------------------
    // 1. Emprise ancrée dans les huit orientations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 1 (§2.1, §2.2, §2.7) : couché conscient avec profil, inconscient et mort, avec et sans profil, dans les huit
    /// orientations, en (4, 4), centre (6 000 ; 6 000). Volume 600 × 1 800 × 500, décalage −750 mm, dans sa vue propre comme
    /// dans celle du Joueur, à qui H est déclarée. Centre du volume : 6 000 − 750·face, soit (6 000 ; 6 750) face N,
    /// (6 000 − 375√2 ; 6 000 + 375√2) ≈ (5 469,670 ; 6 530,330) face NE, (5 250 ; 6 000) face E, etc. Cases : (4, 4), puis la
    /// voisine opposée à la face : (4, 5) face N, (3, 5) NE, (3, 4) E, (3, 3) SE, (4, 3) S, (5, 3) SW, (5, 4) W, (5, 5) NW.
    /// Avec profil, l'œil reste au centre de la case, à 350 mm ; le Joueur ne reçoit ni le profil ni l'œil de H.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProneStates))]
    public void ProneBody_IsCentred750mmBehindTheHeadCell_OverItsReferenceAndBackCells_InAllEightHeadings(UnitCondition condition, bool withProfile)
    {
        foreach (Direction heading in Headings)
        {
            BattleState state = Created(CreateWith(
                Open(9, 9),
                [Member("J", Side.Player, 0, 0, Direction.N), Member("H", Side.Hostile, 4, 4, heading, Posture.Prone, condition, withProfile)],
                [new DeclaredKnowledge(Side.Player, new UnitId("H"))]));
            (double x, double y) = ProneCenter(4, 4, heading);
            GridPosition[] cells = [At(4, 4), Behind(4, 4, heading)];
            KnownUnit own = Own(state, "H");
            KnownUnit seen = Seen(state, "H") ?? throw new InvalidOperationException($"{heading} : H déclarée absente de la vue du Joueur.");
            foreach ((KnownUnit unit, string view) in new[] { (own, "vue propre"), (seen, "vue du Joueur") })
            {
                string context = $"{heading}, {condition}, profil {withProfile}, {view}";
                Assert.Equal((Posture.Prone, At(4, 4), heading), (unit.Posture, unit.Position, unit.Orientation));
                Assert.Equal((600, 1800, 500, -750), (unit.WidthMm, unit.DepthMm, unit.HeightMm, unit.ForwardOffsetMm));
                AssertGround(x, y, BattleRules.BodyCenter(unit, Cell), context);
                Assert.Equal(cells, BattleRules.UnitCells(unit));
            }

            Assert.Null(seen.Profile);
            Assert.Null(BattleRules.ObservationPoint(seen, Cell));
            if (withProfile)
            {
                AssertEye(own, 6000, 6000, 350, $"{heading}, {condition}");
            }
            else
            {
                Assert.Null(BattleRules.ObservationPoint(own, Cell));
            }
        }
    }

    /// <summary>
    /// Cas 1 : debout et à genou, le volume reste centré sur la case (décalage 0, centre (6 000 ; 6 000)) et l'unité n'a
    /// qu'une case, dans les huit orientations.
    /// </summary>
    [Fact]
    public void StandingAndKneeling_StayCentredOnTheirSingleCell_InAllEightHeadings()
    {
        foreach (Direction heading in Headings)
        {
            foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
            {
                KnownUnit unit = Own(Created(Create(Open(9, 9), Member("P", Side.Player, 4, 4, heading, posture))), "P");
                Assert.Equal(0, unit.ForwardOffsetMm);
                AssertGround(6000, 6000, BattleRules.BodyCenter(unit, Cell), $"{posture} {heading}");
                Assert.Equal(new[] { At(4, 4) }, BattleRules.UnitCells(unit));
            }
        }
    }

    /// <summary>
    /// Cas 1, bords par sondes, orientations cardinales (§2.2). Les quatre bords du corps sont des droites entières : tête
    /// u = 150 (sonde sur la voisine avant, à 1 500 mm : profondeur 2·(1 500 − 150) = 2 700), pieds u = −1 650 (sonde à deux
    /// cases derrière, à 3 000 mm : 2·(3 000 − 1 650) = 2 700), flancs v = ±300 (voisines latérales : 2·(1 500 − 300) = 2 400) ;
    /// largeur 600, centrée sur l'axe de la sonde, d'où un contact le long d'un segment. Au contact exact, la création est
    /// admise et le Joueur connaît H par contact ; face 1 mm plus près (profondeur + 2), un couché conscient est chevauché :
    /// refus, et un corps est recouvert : contact ; 1 mm plus loin (profondeur − 2) : écart, H reste inconnue. Les quatre
    /// droites fixent les quatre coins.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProneStates))]
    public void CardinalProne_HeadEdge150mmAhead_FeetEdge1650mmBehind_Sides300mm_LocatedByContactProbes(UnitCondition condition, bool withProfile)
    {
        foreach (Direction heading in Cardinals)
        {
            var edges = new (string Name, Direction Toward, int Cells, int EdgeMm)[]
            {
                ("tête", heading, 1, 150),
                ("pieds", Turned(heading, 4), 2, 1650),
                ("flanc droit", Turned(heading, 2), 1, 300),
                ("flanc gauche", Turned(heading, 6), 1, 300),
            };
            foreach ((string name, Direction toward, int cells, int edge) in edges)
            {
                foreach ((Fit fit, int near) in new[] { (Fit.Overlap, edge - 1), (Fit.Contact, edge), (Fit.Gap, edge + 1) })
                {
                    AssertProbe(
                        WithProbe(heading, condition, withProfile, toward, cells, near, 600),
                        condition,
                        fit,
                        $"{heading}, {condition}, profil {withProfile}, {name}, face de la sonde à {near} mm");
                }
            }
        }
    }

    /// <summary>
    /// Cas 1, coins par sondes, orientations diagonales (§2.2). Chaque coin est l'extrême du corps selon un axe de la carte :
    /// vers les deux directions cardinales à 45° de la face, un coin avant à 450h ≈ 318,198 mm du centre de (4, 4) (transverse
    /// ±106,066) ; vers les deux autres, un coin arrière à 1 950h ≈ 1 378,858 mm (transverse ±954,594). Sonde sur la voisine
    /// cardinale (à 1 500 mm), large de 600 (coin avant) ou de 2 000 (coin arrière, pour couvrir la transverse). Face proche au
    /// millimètre entier en deçà du coin, à 318 ou 1 378 mm (profondeur 2 364 ou 244) : chevauchement de 0,198 ou 0,858 mm ; au
    /// millimètre entier au-delà, 319 ou 1 379 mm (profondeur 2 362 ou 242) : écart de 0,802 ou 0,142 mm. Le contact exact
    /// étant irrationnel, les coins sont ainsi encadrés au millimètre. Corps centré (sans ancrage) : coins à 1 200h ≈
    /// 848,5 mm selon chaque axe, d'autres constats.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProneStates))]
    public void DiagonalProne_CornersAt318_198And1378_858mm_BracketedToTheMillimetreByProbes(UnitCondition condition, bool withProfile)
    {
        foreach (Direction heading in Diagonals)
        {
            foreach (Direction toward in Cardinals)
            {
                bool ahead = ((int)toward - (int)heading + 8) % 8 is 1 or 7;
                (int inside, int outside, int width) = ahead ? (318, 319, 600) : (1378, 1379, 2000);
                string context = $"{heading}, {condition}, profil {withProfile}, vers {toward}";
                AssertProbe(WithProbe(heading, condition, withProfile, toward, 1, inside, width), condition, Fit.Overlap, $"{context}, face à {inside} mm");
                AssertProbe(WithProbe(heading, condition, withProfile, toward, 1, outside, width), condition, Fit.Gap, $"{context}, face à {outside} mm");
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 2. Œil
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 2 (§2.1, §2.6) : l'œil couché est au centre de la case, à 350 mm, dans les huit orientations (750 mm devant le
    /// centre du volume, lui-même 750 mm derrière le centre de la case) ; debout et à genou, au même point horizontal, à 1 650
    /// et 1 050 mm. Corps centré (sans ancrage) : l'œil couché serait 750 mm devant le centre de la case.
    /// </summary>
    [Fact]
    public void ProneEye_IsOverTheCellCentre_350mmHigh_InAllEightHeadings_BelowTheKneelingAndStandingEyes()
    {
        foreach (Direction heading in Headings)
        {
            foreach ((Posture posture, int height) in new[] { (Posture.Prone, 350), (Posture.Kneeling, 1050), (Posture.Standing, 1650) })
            {
                KnownUnit unit = Own(Created(Create(Open(9, 9), Member("P", Side.Player, 4, 4, heading, posture))), "P");
                AssertEye(unit, 6000, 6000, height, $"{posture} {heading}");
            }
        }
    }

    /// <summary>
    /// Cas 2, enchaînement debout → couché → à genou → debout en (4, 4), face N puis face NE : l'œil reste au-dessus de
    /// (6 000 ; 6 000) et ne fait que changer de hauteur (1 650, 350, 1 050, 1 650) ; le centre du volume passe 750 mm derrière
    /// la case, puis y revient ; case et orientation inchangées ; 8 + 4 + 4 TU.
    /// </summary>
    [Theory]
    [InlineData(Direction.N)]
    [InlineData(Direction.NE)]
    public void PostureSequence_StandingProneKneelingStanding_NeverMovesTheEyeHorizontally(Direction heading)
    {
        BattleState state = Start(Open(9, 9), Member("P", Side.Player, 4, 4, heading));
        AssertEye(Own(state, "P"), 6000, 6000, 1650, $"{heading}, départ");
        (double px, double py) = ProneCenter(4, 4, heading);
        var sequence = new (Posture To, int Tu, int Eye, double X, double Y)[]
        {
            (Posture.Prone, 52, 350, px, py),
            (Posture.Kneeling, 48, 1050, 6000, 6000),
            (Posture.Standing, 44, 1650, 6000, 6000),
        };
        foreach ((Posture to, int tu, int eye, double x, double y) in sequence)
        {
            UnitActionResult result = BattleRules.ChangePosture(state, new UnitId("P"), to);
            Assert.True(result.Accepted, $"{heading} → {to} : {result.Message}");
            state = result.State;
            KnownUnit unit = Own(state, "P");
            Assert.Equal((to, At(4, 4), heading, tu), (unit.Posture, unit.Position, unit.Orientation, unit.Resources!.Tu));
            AssertEye(unit, 6000, 6000, eye, $"{heading} → {to}");
            AssertGround(x, y, BattleRules.BodyCenter(unit, Cell), $"{heading} → {to}");
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 3. Se coucher face à un obstacle, dos à un obstacle ; volume final seul contrôlé
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 3 (§2.2, §2.3, §5) : se coucher face à un mur d'arête, l'arrière libre, est accepté, dans les huit orientations.
    /// Mur standard de 100 mm, centré sur l'arête, face à 700 mm du centre de la case, sur l'arête avant (cardinal) ou sur
    /// les deux arêtes avant (diagonale) : tête à 150 mm, écart 550 mm ; coin avant à 450h ≈ 318,198 mm, écart ≈ 381,8 mm.
    /// Debout → couché 8 TU, à genou → couché 4 TU ; le centre du volume passe 750 mm derrière la case.
    /// </summary>
    [Fact]
    public void LyingDown_FacingAnEdgeWall_WithTheBackFree_IsAccepted()
    {
        foreach (Direction heading in Headings)
        {
            TacticalMap map = Map(9, 9, builder => FrontEdges(heading).Aggregate(builder, (b, edge) => b.AddWall(At(4, 4), edge, WallType.Standard)));
            foreach ((Posture from, int tu) in new[] { (Posture.Standing, 52), (Posture.Kneeling, 56) })
            {
                BattleState before = Start(map, Member("P", Side.Player, 4, 4, heading, from));
                UnitActionResult lying = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
                Assert.True(lying.Accepted, $"{heading} depuis {from} : {lying.Message}");
                KnownUnit after = Own(lying.State, "P");
                Assert.Equal((Posture.Prone, At(4, 4), heading, tu), (after.Posture, after.Position, after.Orientation, after.Resources!.Tu));
                (double x, double y) = ProneCenter(4, 4, heading);
                AssertGround(x, y, BattleRules.BodyCenter(after, Cell), $"{heading} depuis {from}");
            }
        }
    }

    /// <summary>
    /// Cas 3, écarts au millimètre, à la création : un mur d'épaisseur T sur une arête de (4, 4) a sa face à 750 − T/2 mm du
    /// centre de la case. Cardinal, arête avant, tête à 150 mm : T = 1 200 = 100 + 2 × 550, contact exact, admis ; T = 1 202,
    /// chevauchement de 1 mm, refus. Diagonale, chacune des deux arêtes avant, coin avant à 318,198 mm : T = 862 (face à 319)
    /// admis, T = 864 (face à 318) refusé ; avec le mur standard, l'écart est donc 381,8 mm, au millimètre près.
    /// </summary>
    [Fact]
    public void FrontWallClearance_Is550mmCardinal_And381_8mmDiagonal_ToTheMillimetre()
    {
        foreach (Direction heading in Headings)
        {
            (int admitted, int refused) = heading.IsDiagonal() ? (862, 864) : (1200, 1202);
            foreach (Direction edge in FrontEdges(heading))
            {
                BattleCreation touching = ProneFacingWall(heading, edge, admitted);
                Assert.True(touching.Succeeded, $"{heading}, mur {edge} de {admitted} mm : {Describe(touching)}");
                AssertRefusedOnFixedObstacle(ProneFacingWall(heading, edge, refused), "P", $"{heading}, mur {edge} de {refused} mm");
            }
        }
    }

    private static BattleCreation ProneFacingWall(Direction heading, Direction edge, int thicknessMm) =>
        Create(
            Map(9, 9, builder => builder.AddWall(At(4, 4), edge, new WallType("épais", thicknessMm))),
            Member("P", Side.Player, 4, 4, heading, Posture.Prone));

    /// <summary>
    /// Cas 3 : se coucher face à un muret ou une caisse (case infranchissable de 1 000 mm) dans la case avant est accepté.
    /// Cardinal : face du muret à 750 mm du centre, tête à 150 mm, écart 600 mm. Diagonale : murets sur les deux voisines
    /// cardinales avant et caisse sur la voisine diagonale avant ; coins avant à 318,198 mm, écart 431,8 mm des faces.
    /// En diagonale, les murs qui ne partent pas du coin commun aux cases de référence et arrière ne gênent pas : face NE en
    /// (4, 4), coin commun (5 250 ; 6 750) ; murs à l'ouest et au sud de (3, 5), à l'ouest de (3, 4), au sud de (4, 5).
    /// </summary>
    [Fact]
    public void LyingDown_FacingALowWallOrACrateInTheFrontCells_IsAccepted()
    {
        foreach (Direction heading in Headings)
        {
            Direction[] front = heading.IsDiagonal() ? [Turned(heading, -1), heading, Turned(heading, 1)] : [heading];
            TacticalMap map = Map(9, 9, builder => front.Aggregate(builder, (b, side) => b.Block(At(4, 4).Step(side), 1000)));
            BattleState before = Start(map, Member("P", Side.Player, 4, 4, heading));
            UnitActionResult lying = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
            Assert.True(lying.Accepted, $"{heading} : {lying.Message}");
            Assert.Equal((Posture.Prone, 52), (Own(lying.State, "P").Posture, Tu(lying.State, "P")));
        }

        TacticalMap walls = Map(9, 9, builder => builder
            .AddWall(At(3, 5), Direction.W, WallType.Standard)
            .AddWall(At(3, 5), Direction.S, WallType.Standard)
            .AddWall(At(3, 4), Direction.W, WallType.Standard)
            .AddWall(At(4, 5), Direction.S, WallType.Standard));
        BattleState northEast = Start(walls, Member("P", Side.Player, 4, 4, Direction.NE));
        UnitActionResult accepted = BattleRules.ChangePosture(northEast, new UnitId("P"), Posture.Prone);
        Assert.True(accepted.Accepted, accepted.Message);
    }

    /// <summary>
    /// Cas 3 : dos à un obstacle, se coucher est refusé sans coût (posture, case, orientation, TU et énergie inchangées).
    /// Cardinal, face N ou E en (4, 4) : mur sur l'arête commune aux cases de référence et arrière, que le corps traverse ;
    /// case arrière infranchissable (pleine, ou muret). Diagonale, face NE : le corps passe sur le coin commun
    /// (5 250 ; 6 750), à u = −1 060,7 et v = 0 ; un mur sur l'une des quatre arêtes qui en partent (ouest et sud de (4, 4),
    /// est et nord de (3, 5)) le chevauche, de même que la case arrière (3, 5) ou l'une des cases latérales (3, 4) et (4, 5),
    /// où le corps couvre un triangle de 9 dm² (côtés de 424,3 mm).
    /// </summary>
    [Fact]
    public void LyingDown_WithTheBackToAWallOrAnImpassableCell_IsRefusedWithoutCost()
    {
        var cases = new (string Name, Direction Heading, TacticalMap Map)[]
        {
            ("N, mur sur l'arête commune", Direction.N, Map(9, 9, b => b.AddWall(At(4, 4), Direction.S, WallType.Standard))),
            ("N, case arrière infranchissable", Direction.N, Map(9, 9, b => b.Block(At(4, 5)))),
            ("E, mur sur l'arête commune", Direction.E, Map(9, 9, b => b.AddWall(At(4, 4), Direction.W, WallType.Standard))),
            ("E, muret dans la case arrière", Direction.E, Map(9, 9, b => b.Block(At(3, 4), 1000))),
            ("NE, case arrière", Direction.NE, Map(9, 9, b => b.Block(At(3, 5)))),
            ("NE, case latérale ouest", Direction.NE, Map(9, 9, b => b.Block(At(3, 4)))),
            ("NE, case latérale sud", Direction.NE, Map(9, 9, b => b.Block(At(4, 5)))),
            ("NE, mur à l'ouest de (4, 4)", Direction.NE, Map(9, 9, b => b.AddWall(At(4, 4), Direction.W, WallType.Standard))),
            ("NE, mur au sud de (4, 4)", Direction.NE, Map(9, 9, b => b.AddWall(At(4, 4), Direction.S, WallType.Standard))),
            ("NE, mur à l'est de (3, 5)", Direction.NE, Map(9, 9, b => b.AddWall(At(3, 5), Direction.E, WallType.Standard))),
            ("NE, mur au nord de (3, 5)", Direction.NE, Map(9, 9, b => b.AddWall(At(3, 5), Direction.N, WallType.Standard))),
        };
        foreach ((string name, Direction heading, TacticalMap map) in cases)
        {
            foreach (Posture from in new[] { Posture.Standing, Posture.Kneeling })
            {
                BattleState before = Start(map, Member("P", Side.Player, 4, 4, heading, from));
                UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
                AssertBlockedWithoutCost(before, result, "P", $"{name}, depuis {from}");
                Assert.Equal((60, 100), (Tu(result.State, "P"), Own(result.State, "P").Resources!.Energy));
            }
        }
    }

    /// <summary>
    /// Cas 3 (§2.3, M7-C03) : seul le volume final est contrôlé, contact admis. P debout face N en (4, 4) ; sonde X du Joueur
    /// en (4, 6), centre y = 9 000, de profondeur D : face nord à 9 000 − D/2. Couché, P irait jusqu'à y = 6 000 + 1 650 =
    /// 7 650 : D = 2 700 (face à 7 650) donne le contact exact, accepté, 8 TU ; D = 2 702 (face à 7 649), chevauchement de
    /// 1 mm : refus sans coût.
    /// </summary>
    [Fact]
    public void LyingDown_FinalVolumeChecked_ExactContactAdmitted_OneMillimetreMoreRefusedWithoutCost()
    {
        BattleState touching = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N), Probe("X", 4, 6, Direction.N, 600, 2700));
        UnitActionResult accepted = BattleRules.ChangePosture(touching, new UnitId("P"), Posture.Prone);
        Assert.True(accepted.Accepted, accepted.Message);
        Assert.Equal((Posture.Prone, 52), (Own(accepted.State, "P").Posture, Tu(accepted.State, "P")));

        BattleState overlapping = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N), Probe("X", 4, 6, Direction.N, 600, 2702));
        AssertBlockedWithoutCost(overlapping, BattleRules.ChangePosture(overlapping, new UnitId("P"), Posture.Prone), "P", "sonde de 2 702 mm");
    }

    /// <summary>
    /// Cas 3 (§2.3) : se relever ou s'agenouiller ramène le volume centré sur la case de la tête, contrôlé comme volume final.
    /// P couché face N en (4, 4) : tête à y = 5 850. Sonde X en (4, 3), centre y = 4 500, de profondeur D : face sud à
    /// 4 500 + D/2. Debout ou à genou (600 × 600), le volume irait de y = 5 700 à 6 300, 150 mm devant la tête. D = 2 400
    /// (face à 5 700) : contact exact, se relever (8 TU) et s'agenouiller (4 TU) acceptés ; D = 2 402 (face à 5 701) : refus
    /// sans coût ; D = 2 700 (face à 5 850, au contact de la tête) : couché admis à la création, relevé refusé.
    /// </summary>
    [Fact]
    public void RisingFromProne_BringsTheVolumeBackCentredOnTheHeadCell_CheckedAsTheFinalVolume()
    {
        foreach ((int depth, bool admitted) in new[] { (2400, true), (2402, false), (2700, false) })
        {
            foreach ((Posture to, int tu) in new[] { (Posture.Standing, 52), (Posture.Kneeling, 56) })
            {
                BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Probe("X", 4, 3, Direction.S, 600, depth));
                UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), to);
                if (admitted)
                {
                    Assert.True(result.Accepted, $"sonde de {depth} mm, vers {to} : {result.Message}");
                    Assert.Equal((to, tu), (Own(result.State, "P").Posture, Tu(result.State, "P")));
                }
                else
                {
                    AssertBlockedWithoutCost(before, result, "P", $"sonde de {depth} mm, vers {to}");
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 4. Bord de la carte
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 4 (§2.7, M6-C01) : carte 9 × 9, bords à −750 et 12 750. Tête vers le bord, le corps tient : (4, 0) face N,
    /// y ∈ [−150, 1 650] ; (0, 4) face W, x ∈ [−150, 1 650] ; (0, 0) face NW, coins (106,1 ; −318,2), (−318,2 ; 106,1),
    /// (1 378,9 ; 954,6), (954,6 ; 1 378,9) ; (8, 8) face SE et (8, 4) face E, (4, 8) face S, symétriques. Dos au bord, le corps
    /// sortirait de 900 mm (cardinal) ou de 628,9 mm (diagonale, coin arrière à −1 378,9) : refus, pour un couché conscient
    /// avec profil comme pour un corps inconscient ou mort, avec ou sans profil.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProneStates))]
    public void Creation_HeadTowardTheMapEdge_IsAdmitted_BackToIt_IsRefused(UnitCondition condition, bool withProfile)
    {
        var cases = new (int Column, int Row, Direction Toward, Direction Away)[]
        {
            (4, 0, Direction.N, Direction.S),
            (0, 4, Direction.W, Direction.E),
            (0, 0, Direction.NW, Direction.SE),
            (8, 8, Direction.SE, Direction.NW),
            (8, 4, Direction.E, Direction.W),
            (4, 8, Direction.S, Direction.N),
        };
        foreach ((int column, int row, Direction toward, Direction away) in cases)
        {
            BattleCreation admitted = Create(
                Open(9, 9),
                Member("J", Side.Player, 4, 4, Direction.N),
                Member("H", Side.Hostile, column, row, toward, Posture.Prone, condition, withProfile));
            Assert.True(admitted.Succeeded, $"({column}, {row}) face {toward}, {condition}, profil {withProfile} : {Describe(admitted)}");
            BattleCreation refused = Create(
                Open(9, 9),
                Member("J", Side.Player, 4, 4, Direction.N),
                Member("H", Side.Hostile, column, row, away, Posture.Prone, condition, withProfile));
            AssertRefusedOnFixedObstacle(refused, "H", $"({column}, {row}) face {away}, {condition}, profil {withProfile}");
        }
    }

    /// <summary>
    /// Cas 4, contact exact avec le bord : cases de 1 100 mm, couché face S en (2, 1), centre de case y = 1 100 ; pieds à
    /// 1 100 − 1 650 = −550, exactement sur le bord nord (−1 100/2) : admis. Cases de 1 098 mm (la largeur est paire) : pieds
    /// à 1 098 − 1 650 = −552, au-delà du bord (−549) de 3 mm : refus.
    /// </summary>
    [Fact]
    public void Creation_FeetExactlyOnTheMapEdge_IsAdmitted_ThreeMillimetresBeyond_IsRefused()
    {
        BattleCreation touching = Create(Open(5, 4, 1100), Member("P", Side.Player, 2, 1, Direction.S, Posture.Prone));
        Assert.True(touching.Succeeded, Describe(touching));
        AssertRefusedOnFixedObstacle(Create(Open(5, 4, 1098), Member("P", Side.Player, 2, 1, Direction.S, Posture.Prone)), "P", "cases de 1 098 mm");
    }

    /// <summary>
    /// Cas 4, en se couchant : tête vers le bord, accepté ((4, 0) face N, (0, 0) face NW) ; dos au bord, refusé sans coût
    /// ((4, 0) face S, (0, 0) face SE), debout comme à genou.
    /// </summary>
    [Fact]
    public void LyingDown_HeadTowardTheMapEdge_IsAccepted_BackToIt_IsRefusedWithoutCost()
    {
        foreach ((int column, int row, Direction heading, bool admitted) in new[]
        {
            (4, 0, Direction.N, true),
            (0, 0, Direction.NW, true),
            (4, 0, Direction.S, false),
            (0, 0, Direction.SE, false),
        })
        {
            foreach (Posture from in new[] { Posture.Standing, Posture.Kneeling })
            {
                BattleState before = Start(Open(9, 9), Member("P", Side.Player, column, row, heading, from));
                UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
                if (admitted)
                {
                    Assert.True(result.Accepted, $"({column}, {row}) face {heading} depuis {from} : {result.Message}");
                }
                else
                {
                    AssertBlockedWithoutCost(before, result, "P", $"({column}, {row}) face {heading} depuis {from}");
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 5. Rotations du couché
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 5 (§2.4) : P couché face N en (4, 4). N → E : la case arrière d'arrivée est (3, 4). Q, debout du Joueur en (3, 4),
    /// x ∈ [4 200, 4 800], y ∈ [5 700, 6 300] ; face E, le corps irait de x = 6 000 − 1 650 = 4 350 à 6 150 sur la même
    /// bande : chevauchement de 450 mm, refus sans coût. Sans Q : accepté, 2 TU, sens horaire.
    /// </summary>
    [Fact]
    public void ProneTurningNorthToEast_IsBlockedByAStandingUnitInTheArrivalBackCell_WithoutCost()
    {
        BattleState free = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone));
        UnitActionResult turned = BattleRules.Rotate(free, new UnitId("P"), Direction.E);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((Direction.E, RotationSense.Clockwise, 58), (Own(turned.State, "P").Orientation, turned.Rotation, Tu(turned.State, "P")));

        BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Member("Q", Side.Player, 3, 4, Direction.N));
        AssertBlockedWithoutCost(before, BattleRules.Rotate(before, new UnitId("P"), Direction.E), "P", "N → E, Q en (3, 4)");
    }

    /// <summary>
    /// Cas 5 (§2.4) : Q debout en (3, 5), case diagonale arrière d'arrivée de N → NE : x ∈ [4 200, 4 800], y ∈ [7 200, 7 800].
    /// Son coin le plus proche, (4 800 ; 7 200), est à 1 200√2 ≈ 1 697,06 mm du centre de (4, 4), au-delà du rayon des coins
    /// arrière (1 677,05) : le balayage ne l'atteint pas ; face NE, le bord arrière (u = −1 650) passe à ≈ 47,06 mm de ce coin.
    /// Accepté, 1 TU, sens horaire. Le quart de tour N → E, qui balaie la même région jusqu'à l'ouest, est lui aussi libre
    /// (2 TU).
    /// </summary>
    [Fact]
    public void ProneTurningNorthToNorthEast_IsNotHinderedByAStandingUnitInTheDiagonalBackCell()
    {
        foreach ((Direction to, int tu) in new[] { (Direction.NE, 59), (Direction.E, 58) })
        {
            BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Member("Q", Side.Player, 3, 5, Direction.N));
            UnitActionResult turned = BattleRules.Rotate(before, new UnitId("P"), to);
            Assert.True(turned.Accepted, $"N → {to} : {turned.Message}");
            Assert.Equal((to, RotationSense.Clockwise, tu), (Own(turned.State, "P").Orientation, turned.Rotation, Tu(turned.State, "P")));
        }
    }

    /// <summary>
    /// Cas 5, volume balayé exact autour de la tête (§2.4, §4) : P couché face N en (4, 4) tourne vers NE ; Q, sonde carrée
    /// de côté s centrée en (3, 5) : coin le plus proche (4 500 + s/2 ; 7 500 − s/2), à √2·(1 500 − s/2) du pivot, au relèvement
    /// 225°. Le coin arrière gauche de P balaie le secteur de rayon 1 677,05 mm du relèvement 190,3° (pose N, coin
    /// (5 700 ; 7 650)) au relèvement 235,3° (pose NE). s = 630 : coin à 1 675,84 mm, dans le secteur : refus sans coût,
    /// alors que ni la pose de départ (écart 885 mm) ni la pose d'arrivée (coin à u = h·(630 − 3 000) ≈ −1 675,84 < −1 650 :
    /// écart ≈ 25,8 mm) ne touchent Q. s = 626 : coin à 1 678,67 mm, hors d'atteinte : accepté, 1 TU.
    /// </summary>
    [Fact]
    public void ProneTurning_SweepsTheFeetOnA1677mmRadiusAroundTheHead_EvenWhereNeitherPoseTouches()
    {
        BattleState blocked = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Probe("Q", 3, 5, Direction.N, 630, 630));
        AssertBlockedWithoutCost(blocked, BattleRules.Rotate(blocked, new UnitId("P"), Direction.NE), "P", "carré de 630 mm");

        BattleState free = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Probe("Q", 3, 5, Direction.N, 626, 626));
        UnitActionResult turned = BattleRules.Rotate(free, new UnitId("P"), Direction.NE);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((Direction.NE, 59), (Own(turned.State, "P").Orientation, Tu(turned.State, "P")));
    }

    /// <summary>
    /// Cas 5 (§2.4) : un couché pivote le long d'un mur placé devant lui. Mur standard au nord de (4, 4), pavé
    /// y ∈ [5 200, 5 300]. P couché face N : sa tête (coins avant à 335,4 mm du pivot) ne l'atteint pas, et ses jambes balaient
    /// le côté opposé. N → E (2 TU) et N → NE (1 TU), sens horaire ; N → W (2 TU) et N → NW (1 TU), sens antihoraire :
    /// acceptés. N → S : la pose finale s'étend de y = 4 350 à 6 150, à travers le mur : refus sans coût, dans les deux sens.
    /// </summary>
    [Fact]
    public void ProneTurning_AlongAWallInFront_IsAccepted_ButNotIntoIt()
    {
        TacticalMap map = Map(9, 9, b => b.AddWall(At(4, 4), Direction.N, WallType.Standard));
        BattleState before = Start(map, Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone));
        foreach ((Direction to, RotationSense sense, int tu) in new[]
        {
            (Direction.E, RotationSense.Clockwise, 58),
            (Direction.NE, RotationSense.Clockwise, 59),
            (Direction.W, RotationSense.CounterClockwise, 58),
            (Direction.NW, RotationSense.CounterClockwise, 59),
        })
        {
            UnitActionResult turned = BattleRules.Rotate(before, new UnitId("P"), to);
            Assert.True(turned.Accepted, $"N → {to} : {turned.Message}");
            Assert.Equal((to, sense, tu), (Own(turned.State, "P").Orientation, turned.Rotation, Tu(turned.State, "P")));
        }

        AssertBlockedWithoutCost(before, BattleRules.Rotate(before, new UnitId("P"), Direction.S), "P", "N → S, mur devant");
    }

    /// <summary>
    /// Cas 5, demi-tour (§2.4, M7-C04) : P couché face N en (4, 4) tourne vers S. Sens horaire, la face passe par E et les
    /// jambes par W (coins arrière jusqu'à x = 6 000 − 1 650 = 4 350) ; sens antihoraire, les jambes passent par E
    /// (x = 7 650) ; la tête reste à 335,4 mm du pivot. Case infranchissable (3, 4) (x ≤ 5 250) : horaire bloqué, antihoraire
    /// libre : accepté, sens antihoraire, 4 TU. Unité debout du Joueur en (3, 4) : de même. Case infranchissable (5, 4)
    /// (x ≥ 6 750) : horaire libre, accepté, sens horaire. Les deux cases : refus sans coût.
    /// </summary>
    [Fact]
    public void ProneHalfTurn_TakesTheClockwiseSenseWhenFree_OtherwiseTheCounterClockwiseSense()
    {
        var cases = new (string Name, TacticalMap Map, BattleUnitSetup[] Others, RotationSense Sense)[]
        {
            ("bloc à l'ouest", Map(9, 9, b => b.Block(At(3, 4))), [], RotationSense.CounterClockwise),
            ("unité debout à l'ouest", Open(9, 9), [Member("Q", Side.Player, 3, 4, Direction.N)], RotationSense.CounterClockwise),
            ("bloc à l'est", Map(9, 9, b => b.Block(At(5, 4))), [], RotationSense.Clockwise),
            ("unité debout à l'est", Open(9, 9), [Member("Q", Side.Player, 5, 4, Direction.N)], RotationSense.Clockwise),
            ("blocs des deux côtés", Map(9, 9, b => b.Block(At(3, 4)).Block(At(5, 4))), [], RotationSense.None),
        };
        foreach ((string name, TacticalMap map, BattleUnitSetup[] others, RotationSense sense) in cases)
        {
            BattleState before = Start(map, [Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), .. others]);
            UnitActionResult result = BattleRules.Rotate(before, new UnitId("P"), Direction.S);
            if (sense == RotationSense.None)
            {
                AssertBlockedWithoutCost(before, result, "P", name);
            }
            else
            {
                Assert.True(result.Accepted, $"{name} : {result.Message}");
                Assert.Equal((Direction.S, sense, 56), (Own(result.State, "P").Orientation, result.Rotation, Tu(result.State, "P")));
            }
        }
    }

    /// <summary>
    /// Cas 5, depuis une diagonale (§2.4) : P couché face NE en (4, 4), coins arrière à 1 677,05 mm du pivot. Une unité debout
    /// sur une voisine orthogonale (boîte à 1 200 mm du pivot) est à la portée des jambes ; sur une voisine diagonale (coin le
    /// plus proche à 1 200√2 ≈ 1 697,06 mm), jamais. Ni la pose de départ ni la pose d'arrivée SW ne touchent ces unités
    /// (écarts ≥ 336,4 mm des voisines orthogonales ; 47,06 mm de la case arrière de chaque pose). Demi-tour NE → SW, 4 TU : en
    /// sens horaire, les jambes passent par W puis N (face E, x ∈ [4 350, 6 150] contre x ≤ 4 800 pour une unité en (3, 4) :
    /// 450 mm de chevauchement ; face S, de même en y pour (4, 3)) ; en sens antihoraire, par S puis E. Unité en (3, 4) ou
    /// (4, 3) : sens antihoraire ; en (5, 4) ou (4, 5) : sens horaire ; une unité sur chacune des quatre voisines diagonales,
    /// dont la nouvelle case arrière (5, 3) : sens horaire ; en (3, 4) et (5, 4) : refus sans coût. Huitième NE → E : refusé
    /// par une unité en (3, 4), case arrière d'arrivée (pose finale x ∈ [4 350, 6 150]) ; accepté, 1 TU, avec une unité en
    /// (3, 5), l'ancienne case arrière, que le coin arrière droit frôle à ≈ 20 mm (1 697,06 − 1 677,05).
    /// </summary>
    [Fact]
    public void ProneTurningFromADiagonal_TheLegsReachTheOrthogonalNeighboursOnly()
    {
        var halfTurns = new (string Name, (int Column, int Row)[] Cells, RotationSense Sense)[]
        {
            ("unité en (3, 4)", [(3, 4)], RotationSense.CounterClockwise),
            ("unité en (4, 3)", [(4, 3)], RotationSense.CounterClockwise),
            ("unité en (5, 4)", [(5, 4)], RotationSense.Clockwise),
            ("unité en (4, 5)", [(4, 5)], RotationSense.Clockwise),
            ("unités sur les quatre voisines diagonales", [(3, 3), (5, 3), (5, 5), (3, 5)], RotationSense.Clockwise),
            ("unités en (3, 4) et (5, 4)", [(3, 4), (5, 4)], RotationSense.None),
        };
        foreach ((string name, (int Column, int Row)[] cells, RotationSense sense) in halfTurns)
        {
            BattleState before = Start(
                Open(9, 9),
                [
                    Member("P", Side.Player, 4, 4, Direction.NE, Posture.Prone),
                    .. cells.Select((cell, index) => Member($"Q{index}", Side.Player, cell.Column, cell.Row, Direction.N)),
                ]);
            UnitActionResult result = BattleRules.Rotate(before, new UnitId("P"), Direction.SW);
            if (sense == RotationSense.None)
            {
                AssertBlockedWithoutCost(before, result, "P", name);
            }
            else
            {
                Assert.True(result.Accepted, $"{name} : {result.Message}");
                Assert.Equal((Direction.SW, sense, 56), (Own(result.State, "P").Orientation, result.Rotation, Tu(result.State, "P")));
            }
        }

        BattleState arrival = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.NE, Posture.Prone), Member("Q", Side.Player, 3, 4, Direction.N));
        AssertBlockedWithoutCost(arrival, BattleRules.Rotate(arrival, new UnitId("P"), Direction.E), "P", "NE → E, unité en (3, 4)");

        BattleState former = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.NE, Posture.Prone), Member("Q", Side.Player, 3, 5, Direction.N));
        UnitActionResult turned = BattleRules.Rotate(former, new UnitId("P"), Direction.E);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal((Direction.E, RotationSense.Clockwise, 59), (Own(turned.State, "P").Orientation, turned.Rotation, Tu(turned.State, "P")));
    }

    /// <summary>
    /// Cas 5 et 10 (M7-C04, M7-C10) : le sens d'un demi-tour se choisit sur la vue du Joueur. H, Hostile debout sans profil en
    /// (3, 4), est cachée : à 90° de la face de P (hors du champ de 90°) et sans contact (x ≤ 4 800 contre 5 700). Le sens
    /// horaire, libre sur la vue, est retenu, puis contrôlé sur l'état réel, où H le bloque : refus sans coût, sans repli sur
    /// l'antihoraire, et H révélée par obstruction. Au second ordre, H est connue : l'horaire est bloqué sur la vue,
    /// l'antihoraire est retenu et accepté, 4 TU.
    /// </summary>
    [Fact]
    public void ProneHalfTurn_SenseChosenOnThePlayerView_AHiddenUnitBlocksItWithoutFallback_AndIsRevealed()
    {
        BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Probe("H", 3, 4, Direction.N, 600, 600, Side.Hostile));
        Assert.Equal("inconnue", Bases(before, "H"));

        UnitActionResult first = BattleRules.Rotate(before, new UnitId("P"), Direction.S);
        AssertBlockedWithoutCost(before, first, "P", "premier demi-tour");
        Assert.Equal(new[] { "H" }, first.RevealedByObstruction.Select(unit => unit.Id.Value));
        Assert.Equal(nameof(KnowledgeBasis.Obstruction), Bases(first.State, "H"));

        UnitActionResult second = BattleRules.Rotate(first.State, new UnitId("P"), Direction.S);
        Assert.True(second.Accepted, second.Message);
        Assert.Equal((Direction.S, RotationSense.CounterClockwise, 56), (Own(second.State, "P").Orientation, second.Rotation, Tu(second.State, "P")));
    }

    // ------------------------------------------------------------------------------------------------
    // 6. Deux couchés
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 6 (§2.5) : deux couchés conscients du Joueur, A puis B. Chacun occupe u ∈ [−1 650, 150] le long de sa face. Même
    /// sens sur des cases voisines cardinales (N : B de y = 7 350 à 9 150, A jusqu'à 7 650 ; E de même) : chevauchement de
    /// 300 mm, refus ; à deux cases : 1 200 mm, admis. Tête contre tête, voisines cardinales (A face S de 4 350 à 6 150, B face
    /// N de 7 350 à 9 150 ; de même en E-W) : 1 200 mm, admis. Pieds contre pieds : voisines, mêmes emprises, refus ; à deux
    /// cases (A face N en (4, 3) jusqu'à 6 150, B face S en (4, 5) dès 5 850) : 300 mm, refus ; à trois cases : 1 200 mm,
    /// admis. Côte à côte, même sens ou sens opposés : 900 mm, admis. Même sens, voisines diagonales (B dans la case arrière de
    /// A, centre à u = −1 500√2 ≈ −2 121,32 sur l'axe de A) : 2 121,32 − 1 650 − 150 ≈ 321,32 mm, admis, faces NE et SW.
    /// Tête contre tête, voisines diagonales : 2 121,32 − 300 ≈ 1 821,32 mm, admis. Pieds contre pieds, voisines diagonales :
    /// chevauchement de 1 178,7 mm, refus.
    /// </summary>
    [Theory]
    [InlineData(4, 4, Direction.N, 4, 5, Direction.N, false)]
    [InlineData(4, 4, Direction.E, 3, 4, Direction.E, false)]
    [InlineData(4, 4, Direction.N, 4, 6, Direction.N, true)]
    [InlineData(4, 4, Direction.S, 4, 5, Direction.N, true)]
    [InlineData(4, 4, Direction.W, 3, 4, Direction.E, true)]
    [InlineData(4, 4, Direction.N, 4, 5, Direction.S, false)]
    [InlineData(4, 3, Direction.N, 4, 5, Direction.S, false)]
    [InlineData(4, 3, Direction.N, 4, 6, Direction.S, true)]
    [InlineData(4, 4, Direction.N, 5, 4, Direction.N, true)]
    [InlineData(4, 4, Direction.N, 5, 4, Direction.S, true)]
    [InlineData(4, 4, Direction.NE, 3, 5, Direction.NE, true)]
    [InlineData(4, 4, Direction.SW, 5, 3, Direction.SW, true)]
    [InlineData(4, 4, Direction.SW, 3, 5, Direction.NE, true)]
    [InlineData(4, 4, Direction.NE, 3, 5, Direction.SW, false)]
    public void TwoConsciousProneUnits_OverlapOnlyWhereTheirRealVolumesDo(int aColumn, int aRow, Direction aHeading, int bColumn, int bRow, Direction bHeading, bool admitted)
    {
        BattleCreation creation = Create(
            Open(9, 9),
            Member("A", Side.Player, aColumn, aRow, aHeading, Posture.Prone),
            Member("B", Side.Player, bColumn, bRow, bHeading, Posture.Prone));
        if (admitted)
        {
            Assert.True(creation.Succeeded, Describe(creation));
        }
        else
        {
            AssertConsciousOverlap(creation, "A", "B", $"A ({aColumn}, {aRow}) {aHeading}, B ({bColumn}, {bRow}) {bHeading}");
        }
    }

    /// <summary>
    /// Cas 6, écart de 321 mm au millimètre : A couché face NE en (4, 4) ; B, couché conscient sans profil face NE en (3, 5),
    /// case arrière de A, allongé vers l'avant de 2x : profondeur 1 800 + 2x, décalage −750 + x, donc tête à 150 + 2x mm devant
    /// le centre de sa case et pieds inchangés. Écart = 2 121,32 − 1 650 − (150 + 2x) = 321,32 − 2x. x = 160 : 1,32 mm, admis ;
    /// x = 161 : −0,68 mm, refus.
    /// </summary>
    [Fact]
    public void SameSenseProneUnitsOnDiagonalNeighbours_Are321mmApart_ToTheMillimetre()
    {
        foreach ((int x, bool admitted) in new[] { (160, true), (161, false) })
        {
            var b = new BattleUnitSetup(
                new UnitId("B"), Side.Player, UnitCondition.ConsciousFit, Posture.Prone, At(3, 5), Direction.NE,
                new UnitBody(600m, 1800 + (2 * x), 500m, -750 + x), Full);
            BattleCreation creation = Create(Open(9, 9), Member("A", Side.Player, 4, 4, Direction.NE, Posture.Prone), b);
            if (admitted)
            {
                Assert.True(creation.Succeeded, $"x = {x} : {Describe(creation)}");
            }
            else
            {
                AssertConsciousOverlap(creation, "A", "B", $"x = {x}");
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 7. Déplacements d'une unité debout
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Couloir des cas 7 : carte 5 × 3, ligne 1 libre ; cases infranchissables (0, 0), (1, 0), (3, 0), (4, 0) et toute la
    /// ligne 2. Q, couché du Joueur face N en (2, 0) : corps x ∈ [2 700, 3 300], y ∈ [−150, 1 650], dont 900 mm dans sa case
    /// arrière (2, 1) ; il reste à 450 mm des blocs voisins, à 600 mm de la ligne 2. W, debout du Joueur, part de (0, 1) face E.
    /// </summary>
    private static BattleState Corridor(UnitCondition condition, bool withProfile) =>
        Start(
            Map(5, 3, b => b.Block(At(0, 0)).Block(At(1, 0)).Block(At(3, 0)).Block(At(4, 0))
                .Block(At(0, 2)).Block(At(1, 2)).Block(At(2, 2)).Block(At(3, 2)).Block(At(4, 2))),
            Member("Q", Side.Player, 2, 0, Direction.N, Posture.Prone, condition, withProfile),
            Member("W", Side.Player, 0, 1, Direction.E));

    /// <summary>
    /// Cas 7 (§2.5, §2.9) : W arrive librement en (1, 1) (x ≤ 1 800) ; le pas vers (2, 1) porterait W (y ∈ [1 200, 1 800]) sur
    /// les jambes de Q dès que son bord oriental dépasse x = 2 700. La zone de W se réduit à (1, 1) : (2, 1) n'est ni une destination
    /// ni un passage, et (3, 1), (4, 1), qu'on n'atteint qu'en le traversant, sont hors de la zone ; les ordres vers (2, 1) et
    /// (4, 1) sont refusés sans aucun pas.
    /// </summary>
    [Fact]
    public void StandingUnit_CanNeitherStopInNorCrossTheCardinalBackCellOfAConsciousProne()
    {
        BattleState state = Corridor(UnitCondition.ConsciousFit, true);
        ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("W"));
        Assert.True(zone.Accepted, zone.Message);
        Assert.Equal(new[] { At(1, 1) }, zone.Cells);
        foreach (GridPosition destination in new[] { At(2, 1), At(4, 1) })
        {
            WalkResult walk = BattleRules.OrderWalk(state, new UnitId("W"), destination);
            Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
            Assert.Empty(walk.Steps);
        }
    }

    /// <summary>
    /// Cas 7 (§2.9, ARB-B, M6-C09) : même couloir, Q inconsciente ou morte, avec ou sans profil : son corps est traversable.
    /// La zone de W est (1, 1), (2, 1), (3, 1), (4, 1), et (2, 0), case de la tête, terrain ouvert atteint par N depuis
    /// (2, 1) (x ∈ [2 700, 3 300], à 450 mm des blocs (1, 0) et (3, 0)) ; le chemin vers (4, 1) traverse la case arrière
    /// (E, E, E, E : 16 TU, 8 d'énergie) et s'exécute en entier ; W peut aussi s'arrêter en (2, 1), sur les jambes (8 TU, 4
    /// d'énergie).
    /// </summary>
    [Theory]
    [MemberData(nameof(BodyStates))]
    public void StandingUnit_CrossesAndStopsInTheBackCellOfADeadOrUnconsciousBody(UnitCondition condition, bool withProfile)
    {
        BattleState state = Corridor(condition, withProfile);
        ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("W"));
        Assert.Equal(RowMajor([At(1, 1), At(2, 1), At(3, 1), At(4, 1), At(2, 0)]), RowMajor(zone.Cells));
        Assert.Equal(new[] { Direction.E, Direction.E, Direction.E, Direction.E }, zone.PathTo(At(4, 1))!.Steps);

        foreach ((GridPosition destination, int tu, int energy) in new[] { (At(4, 1), 44, 92), (At(2, 1), 52, 96) })
        {
            WalkResult walk = BattleRules.OrderWalk(state, new UnitId("W"), destination);
            Assert.True(walk.Accepted, walk.Message);
            Assert.True(walk.Order!.Execution!.Completed, walk.Message);
            KnownUnit w = Own(walk.State, "W");
            Assert.Equal((destination, tu, energy), (w.Position, w.Resources!.Tu, w.Resources.Energy));
        }
    }

    /// <summary>
    /// Cas 7 (§2.2, §2.9) : en diagonale, la case arrière n'est pas interdite. Q couché du Joueur face NE en (3, 2), centre de
    /// case (4 500 ; 3 000), case arrière (2, 3) ; bord arrière u = −1 650, soit x − y = 1 500 − 1 650√2 ≈ −833,45. W, debout
    /// face N en (2, 5), va en (2, 3) par N, N (8 TU, 4 d'énergie) : sa boîte x ∈ [2 700, 3 300] a toujours x − y ≤ 3 300 −
    /// 4 200 = −900, d'où un écart final de (900 − 833,45)·h ≈ 47,06 mm. Encadrement à la création : un carré de 666 mm en
    /// (2, 3) (coin (3 333 ; 4 167), x − y = −834) reste à 0,39 mm, admis ; de 668 mm (x − y = −832), il chevauche de 1,03 mm :
    /// refus.
    /// </summary>
    [Fact]
    public void StandingUnit_CanStopInTheDiagonalBackCellOfAConsciousProne_47mmFromItsFeet()
    {
        BattleState state = Start(Open(6, 7), Member("Q", Side.Player, 3, 2, Direction.NE, Posture.Prone), Member("W", Side.Player, 2, 5, Direction.N));
        ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("W"));
        Assert.True(zone.Contains(At(2, 3)), "La case arrière diagonale (2, 3) devrait être dans la zone.");
        Assert.Equal(new[] { Direction.N, Direction.N }, zone.PathTo(At(2, 3))!.Steps);
        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("W"), At(2, 3));
        Assert.True(walk.Accepted && walk.Order!.Execution!.Completed, walk.Message);
        KnownUnit w = Own(walk.State, "W");
        Assert.Equal((At(2, 3), Direction.N, 52, 96), (w.Position, w.Orientation, w.Resources!.Tu, w.Resources.Energy));

        BattleCreation clear = Create(Open(6, 7), Member("Q", Side.Player, 3, 2, Direction.NE, Posture.Prone), Probe("S", 2, 3, Direction.N, 666, 666));
        Assert.True(clear.Succeeded, Describe(clear));
        AssertConsciousOverlap(
            Create(Open(6, 7), Member("Q", Side.Player, 3, 2, Direction.NE, Posture.Prone), Probe("S", 2, 3, Direction.N, 668, 668)),
            "Q",
            "S",
            "carré de 668 mm");
    }

    /// <summary>
    /// Cas 7, marcheur de petite emprise (§2.5, §2.9, M6-C09) : la case arrière cardinale d'un couché conscient est interdite
    /// parce que ses jambes l'occupent, quelle que soit la taille du marcheur. P, couché conscient du Joueur face N en (4, 4) :
    /// corps x ∈ [5 700, 6 300], y ∈ [5 850, 7 650] (6 000 − 150 à 6 000 + 1 650). S, unité du Joueur debout sans profil, de
    /// 100 × 100 mm, en (4, 6), face N, à 8 950 − 7 650 = 1 300 mm des pieds. En (4, 5), S occuperait x ∈ [5 950, 6 050],
    /// y ∈ [7 450, 7 550] : tout entière dans les jambes, à plus de 1 450 mm du centre de la case de P, là où n'arrivent que
    /// les jambes (un corps centré s'arrêterait à y = 6 900). (4, 5) n'est donc ni une destination ni un passage, et (4, 4),
    /// case de la tête, non plus ; S contourne P : (3, 5), (5, 5), (3, 4) et (4, 3) sont dans sa zone ; l'ordre vers (4, 5)
    /// est refusé sans aucun pas.
    /// </summary>
    [Fact]
    public void SmallWalker_IsKeptOutOfTheCardinalBackCellOfAKnownProne_WhereOnlyItsLegsReach()
    {
        BattleState state = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone), Probe("S", 4, 6, Direction.N, 100, 100));
        ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("S"));
        Assert.True(zone.Accepted, zone.Message);
        foreach (GridPosition cell in new[] { At(4, 5), At(4, 4) })
        {
            Assert.False(zone.Contains(cell), $"{cell} ne devrait pas être dans la zone de S.");
        }

        foreach (GridPosition cell in new[] { At(3, 5), At(5, 5), At(3, 4), At(4, 3) })
        {
            Assert.True(zone.Contains(cell), $"{cell} devrait être dans la zone de S.");
        }

        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("S"), At(4, 5));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
        Assert.Empty(walk.Steps);
    }

    /// <summary>
    /// Cas 7 et 9, même marcheur de 100 × 100 mm face à un couché caché (§2.5, M6-C10, M6-C12) : H, Hostile couché conscient
    /// face N en (4, 4), est inconnue du Joueur (S, sans profil, ne voit rien, et reste à 1 300 mm de ses pieds). (4, 5) est
    /// dans la zone calculée sur la vue du Joueur, mais le pas N y est refusé sur l'état réel : en (4, 5), S serait tout
    /// entière dans les jambes de H (x ∈ [5 950, 6 050], y ∈ [7 450, 7 550] contre y ≤ 7 650). Refus sans coût : S reste en
    /// (4, 6) avec 60 TU et 100 d'énergie, et H est révélée par obstruction, à la translation.
    /// </summary>
    [Fact]
    public void SmallWalker_StepIntoTheCardinalBackCellOfAHiddenProne_IsRefusedAndRevealsIt()
    {
        BattleState state = Start(Open(9, 9), Member("H", Side.Hostile, 4, 4, Direction.N, Posture.Prone), Probe("S", 4, 6, Direction.N, 100, 100));
        Assert.Equal("inconnue", Bases(state, "H"));
        Assert.True(BattleRules.ComputeReachableZone(state, new UnitId("S")).Contains(At(4, 5)));

        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("S"), At(4, 5));
        Assert.True(walk.Accepted, walk.Message);
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, step.Outcome.Refusal);
        RevealedUnit revealed = Assert.Single(step.RevealedByObstruction);
        Assert.Equal(("H", StepPortion.FirstTranslation), (revealed.Unit.Id.Value, revealed.Portion));
        KnownUnit s = Own(walk.State, "S");
        Assert.Equal((At(4, 6), 60, 100), (s.Position, s.Resources!.Tu, s.Resources.Energy));
        Assert.Equal(nameof(KnowledgeBasis.Obstruction), Bases(walk.State, "H"));
    }

    /// <summary>
    /// Cas 7, planification sur la vue du Joueur, en diagonale (§2.2, §2.9, M6-C09) : la zone se calcule avec le volume réel
    /// d'un couché connu, décalage compris. Carte 5 × 4, cases infranchissables (0, 1), (0, 2), (0, 3), (1, 3), (2, 3). H,
    /// Hostile couché conscient face NE en (2, 1), déclarée au Joueur : centre de case (3 000 ; 1 500), case arrière (1, 2),
    /// cases latérales (1, 1) et (2, 2). Dans son repère, u = h·((x − 3 000) − (y − 1 500)) et v = h·((x − 3 000) + (y − 1 500)),
    /// le corps occupe u ∈ [−1 650, 150], |v| ≤ 300 : il passe au-dessus du coin commun (2 250 ; 2 250). W, debout du Joueur
    /// face S en (1, 1), est à (4 075,7 − 3 600)·h ≈ 336,4 mm du flanc de H (droite x + y = 4 500 − 300√2). La case arrière
    /// (1, 2) serait tenable (écart 47,06 mm), mais on n'y entre que par S depuis (1, 1) ou par W depuis (2, 2), les autres
    /// voisines étant infranchissables ou la case de la tête : le pas S balaie x ∈ [1 200, 1 800], y ∈ [1 200, 3 300], qui
    /// contient (1 800 ; 2 500), où u = −2 200h ≈ −1 555,6 et v = −200h ≈ −141,4, dans les jambes ; le pas W, symétrique, de
    /// même. La zone de W est donc toute case libre de la carte sauf la case de la tête (2, 1) et la case arrière (1, 2), et
    /// (2, 2) ne s'atteint qu'en contournant la tête : NE, SE, SW, 3 × 6 = 18 TU (passages en L par (1, 0), (3, 0), (3, 2)),
    /// au lieu de 6 TU par (1, 2). L'ordre vers (1, 2) est refusé sans aucun pas. Avec un corps centré (u ∈ [−900, 900]), le
    /// pas S serait libre et (1, 2) dans la zone, à 4 TU.
    /// </summary>
    [Fact]
    public void PlayerZone_AroundAKnownDiagonalProne_ExcludesItsBackCell_AndGoesRoundTheHead()
    {
        TacticalMap map = Map(5, 4, b => b.Block(At(0, 1)).Block(At(0, 2)).Block(At(0, 3)).Block(At(1, 3)).Block(At(2, 3)));
        BattleProgress begun = BattleRules.Begin(Created(CreateWith(
            map,
            [Member("W", Side.Player, 1, 1, Direction.S), Member("H", Side.Hostile, 2, 1, Direction.NE, Posture.Prone)],
            [new DeclaredKnowledge(Side.Player, new UnitId("H"))])));
        Assert.True(begun.Accepted, begun.Message);
        BattleState state = begun.State;
        Assert.Equal(-750, Seen(state, "H")!.ForwardOffsetMm);

        ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("W"));
        Assert.True(zone.Accepted, zone.Message);
        Assert.Equal(
            RowMajor([At(0, 0), At(1, 0), At(2, 0), At(3, 0), At(4, 0), At(3, 1), At(4, 1), At(2, 2), At(3, 2), At(4, 2), At(3, 3), At(4, 3)]),
            RowMajor(zone.Cells));
        Assert.Equal(18, zone.PathTo(At(2, 2))!.Tu);

        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("W"), At(1, 2));
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
        Assert.Empty(walk.Steps);
    }

    // ------------------------------------------------------------------------------------------------
    // 8. Perception
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 8 (§2.6, M7-C02) : les centres du dessus et de mi-hauteur du couché sont au centre de son volume, 750 mm derrière
    /// le centre de sa case. Carte 5 × 12. H, Hostile couché face E en (2, 1) : centre de case (3 000 ; 1 500), corps
    /// x ∈ [1 350, 3 150], y ∈ [1 200, 1 800], centre du volume (2 250 ; 1 500) ; coins à x = 3 150 (avant) et 1 350
    /// (arrière). P, debout face N en (2, 11), œil (3 000 ; 16 500 ; 1 650). Dans la ligne 2 (y ∈ [2 250, 3 750]) : case
    /// infranchissable pleine (1, 2), x ≤ 2 250 ; mur « épais » de 2 700 mm sur l'arête est de (2, 2), pavé
    /// x ∈ [2 400, 5 100] : fente x ∈ ]2 250, 2 400[. La ligne de l'œil au centre du volume traverse la ligne 2 entre
    /// x = 3 000 − 750 × 14 250/15 000 = 2 287,5 et 3 000 − 750 × 12 750/15 000 = 2 362,5 : dans la fente. Vers les coins avant,
    /// x ≈ 3 125 à 3 145 : dans le mur ; vers les coins arrière, x ≈ 1 400 à 1 625 : dans le bloc ; vers le centre de la case
    /// (3 000 ; 1 500) : dans le mur. H est donc vu par les seuls centres de son volume (à ≈ 15 063 mm, 2,9° de la face).
    /// Contre-épreuves sur la même carte : H debout ou à genou en (2, 1) (points à x ∈ [2 700, 3 300], lignes dans le mur), ou
    /// couché face W (corps vers l'est, x ∈ [2 850, 4 650]) : non vue.
    /// </summary>
    [Fact]
    public void ProneTarget_IsSeenThroughTheCentreOfItsVolumeAlone()
    {
        TacticalMap map = Map(5, 12, b => b.Block(At(1, 2)).AddWall(At(2, 2), Direction.E, new WallType("épais", 2700m)));
        BattleState state = Start(map, Member("P", Side.Player, 2, 11, Direction.N), Member("H", Side.Hostile, 2, 1, Direction.E, Posture.Prone));
        Assert.Equal(nameof(KnowledgeBasis.Sight), Bases(state, "H"));

        foreach ((Direction heading, Posture posture) in new[] { (Direction.E, Posture.Standing), (Direction.E, Posture.Kneeling), (Direction.W, Posture.Prone) })
        {
            BattleState other = Start(map, Member("P", Side.Player, 2, 11, Direction.N), Member("H", Side.Hostile, 2, 1, heading, posture));
            Assert.True(Bases(other, "H") == "inconnue", $"H {posture} face {heading} : {Bases(other, "H")}");
        }
    }

    /// <summary>
    /// Cas 8 (§2.6) : un observateur qui ne voit que les jambes voit le couché. Carte 10 × 4. H, Hostile couché face N en
    /// (2, 1) : coins avant (2 700 et 3 300 ; 1 350), coins arrière (2 700 et 3 300 ; 3 150) dans la case arrière (2, 2), centre
    /// du volume (3 000 ; 2 250). Case infranchissable pleine (3, 1) : x ∈ [3 750, 5 250], y ∈ [750, 2 250]. P, debout face W
    /// en (8, 1), œil (12 000 ; 1 500 ; 1 650). Vers le coin arrière (3 300 ; 3 150), la ligne passe en x = 5 250 à
    /// y = 1 500 + 1 650 × 6 750/8 700 ≈ 2 780 et en x = 3 750 à y ≈ 3 065 : au sud du bloc ; vers (2 700 ; 3 150) : y ≈ 2 698
    /// et 2 964. Vers le centre du volume, en x = 5 250 : y = 1 500 + 750 × 6 750/9 000 = 2 062,5, dans le bloc ; vers les coins
    /// avant (y ≤ 1 500) : dans le bloc. H est vue par ses seules jambes. Contre-épreuves : H debout (points à |y − 1 500| ≤ 300)
    /// ou couchée face E (corps vers l'ouest, y ∈ [1 200, 1 800]) : toutes les lignes passent dans le bloc, non vue.
    /// </summary>
    [Fact]
    public void ProneTarget_IsSeenByAnObserverWhoCanSeeOnlyItsLegs()
    {
        TacticalMap map = Map(10, 4, b => b.Block(At(3, 1)));
        BattleState state = Start(map, Member("P", Side.Player, 8, 1, Direction.W), Member("H", Side.Hostile, 2, 1, Direction.N, Posture.Prone));
        Assert.Equal(nameof(KnowledgeBasis.Sight), Bases(state, "H"));

        foreach ((Direction heading, Posture posture) in new[] { (Direction.N, Posture.Standing), (Direction.E, Posture.Prone) })
        {
            BattleState other = Start(map, Member("P", Side.Player, 8, 1, Direction.W), Member("H", Side.Hostile, 2, 1, heading, posture));
            Assert.True(Bases(other, "H") == "inconnue", $"H {posture} face {heading} : {Bases(other, "H")}");
        }
    }

    /// <summary>
    /// Cas 8, couché derrière un muret (§2.6) : carte 5 × 6. P, couché du Joueur face N en (2, 4) : centre de case
    /// (3 000 ; 6 000), œil à 350 mm, tête à y = 5 850. Muret de 1 000 mm en (2, 3) : y ∈ [3 750, 5 250], à 600 mm de la tête.
    /// K, Hostile à genou face S en (2, 1) : œil (3 000 ; 1 500 ; 1 050), volume y ∈ [1 200, 1 800], dessus à 1 200.
    /// P ne voit pas K : toute ligne de son œil vers un point visé de K (y ≤ 1 800, z ≤ 1 200) arrive sur la face sud du muret
    /// (750 mm plus loin) à z ≤ 350 + 850 × 750/4 200 ≈ 501,8 &lt; 1 000. K ne voit pas P : vers les points visés de P (z ≤ 500,
    /// y de 5 850 à 7 650), la ligne entre dans le muret par sa face nord à z ≤ 1 050 − 550 × 2 250/6 150 ≈ 848,8 &lt; 1 000.
    /// À genou (4 TU), l'œil de P monte à 1 050 mm au même point : vers le dessus de K, z = 1 050 + 150·t passe au-dessus du
    /// muret ; K est repérée par la vue. Un soldat Hostile debout (œil à 1 650) en (2, 2), à 3 000 mm, voit le haut des pieds
    /// de P : vers (2 700 ou 3 300 ; 7 650 ; 500), z = 1 650 − 1 150 × 2 250/4 650 ≈ 1 093,5 &gt; 1 000 sur la face sud du muret
    /// (limite, D étant la distance du soldat au centre de la case de P : 1 150·(D − 750) = 650·(D + 1 650), D = 3 870 mm) ;
    /// P ne le voit pas. En (2, 1), à 4 500 mm, z ≈ 948,8 : il ne voit pas P.
    /// </summary>
    [Fact]
    public void ProneBehindALowWall_IsHiddenAndBlind_WhileKneelingItSeesOverIt()
    {
        TacticalMap map = Map(5, 6, b => b.Block(At(2, 3), 1000));
        BattleState state = Start(map, Member("P", Side.Player, 2, 4, Direction.N, Posture.Prone), Member("K", Side.Hostile, 2, 1, Direction.S, Posture.Kneeling));
        Assert.Equal("inconnue", Bases(state, "K"));
        Assert.Equal("inconnue", Bases(state, "P", Side.Hostile));

        UnitActionResult kneel = BattleRules.ChangePosture(state, new UnitId("P"), Posture.Kneeling);
        Assert.True(kneel.Accepted, kneel.Message);
        Assert.Equal(56, Tu(kneel.State, "P"));
        Assert.Contains(kneel.Sighted, unit => unit.Id.Value == "K");
        Assert.Equal(nameof(KnowledgeBasis.Sight), Bases(kneel.State, "K"));

        BattleState near = Start(map, Member("P", Side.Player, 2, 4, Direction.N, Posture.Prone), Member("T", Side.Hostile, 2, 2, Direction.S));
        Assert.Equal(nameof(KnowledgeBasis.Sight), Bases(near, "P", Side.Hostile));
        Assert.Equal("inconnue", Bases(near, "T"));

        BattleState far = Start(map, Member("P", Side.Player, 2, 4, Direction.N, Posture.Prone), Member("T", Side.Hostile, 2, 1, Direction.S));
        Assert.Equal("inconnue", Bases(far, "P", Side.Hostile));
    }

    // ------------------------------------------------------------------------------------------------
    // 9. Contact au repos et obstruction
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 9 (§2.5, M6-C12) : H, Hostile couché conscient sans profil face N en (4, 4), est cachée : W, debout du Joueur sans
    /// profil en (4, 6) (y ∈ [8 700, 9 300]), ne la voit pas et ne la touche pas (pieds de H à y = 7 650). La zone de W,
    /// calculée sur la vue du Joueur, contient (4, 5). Le pas N vers (4, 5) porterait W à y ∈ [7 200, 7 800], sur les jambes
    /// de H : refusé sur l'état réel, sans coût ; H est révélée par obstruction, à la translation.
    /// </summary>
    [Fact]
    public void HiddenProne_IsRevealedByObstruction_WhenAPlayerUnitTriesToEnterItsBackCell()
    {
        BattleState state = Start(
            Open(9, 9),
            Member("H", Side.Hostile, 4, 4, Direction.N, Posture.Prone, withProfile: false),
            Member("W", Side.Player, 4, 6, Direction.N, withProfile: false));
        Assert.Equal("inconnue", Bases(state, "H"));
        Assert.True(BattleRules.ComputeReachableZone(state, new UnitId("W")).Contains(At(4, 5)));

        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("W"), At(4, 5));
        Assert.True(walk.Accepted, walk.Message);
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.False(step.Outcome.Accepted, walk.Message);
        RevealedUnit revealed = Assert.Single(step.RevealedByObstruction);
        Assert.Equal(("H", StepPortion.FirstTranslation), (revealed.Unit.Id.Value, revealed.Portion));
        KnownUnit w = Own(walk.State, "W");
        Assert.Equal((At(4, 6), 60, 100), (w.Position, w.Resources!.Tu, w.Resources.Energy));
        Assert.Equal(nameof(KnowledgeBasis.Obstruction), Bases(walk.State, "H"));
    }

    /// <summary>
    /// Cas 9 (§2.3, M7-C03) : P, debout face N en (4, 4), veut se coucher ; X, Hostile debout sans profil, cachée dans la
    /// future case arrière (4, 5) : y ∈ [7 200, 7 800], derrière P (hors de son champ) et sans contact avec P debout
    /// (y ≤ 6 300). Couché, P irait jusqu'à 7 650 : refus sans coût, X révélée par obstruction.
    /// </summary>
    [Fact]
    public void LyingDown_OverAHiddenUnitInTheFutureBackCell_IsRefusedWithoutCost_AndRevealsIt()
    {
        BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N), Probe("X", 4, 5, Direction.N, 600, 600, Side.Hostile));
        Assert.Equal("inconnue", Bases(before, "X"));
        UnitActionResult result = BattleRules.ChangePosture(before, new UnitId("P"), Posture.Prone);
        AssertBlockedWithoutCost(before, result, "P", "X cachée en (4, 5)");
        Assert.Equal(new[] { "X" }, result.RevealedByObstruction.Select(unit => unit.Id.Value));
        Assert.Equal(nameof(KnowledgeBasis.Obstruction), Bases(result.State, "X"));
    }

    /// <summary>
    /// Cas 9, contact au repos par les jambes (M7-C07) : H couchée face N en (4, 4), jambes x ∈ [5 700, 6 300] jusqu'à
    /// y = 7 650. Sonde S du Joueur en (5, 5), orientée W, de 600 × 2 400 : x ∈ [6 300, 8 700], y ∈ [7 200, 7 800] ; elle touche
    /// le flanc droit de H (x = 6 300) sur y ∈ [7 200, 7 650], dans la case arrière seulement : le Joueur connaît H par contact,
    /// qu'elle soit consciente ou un corps, dès la création. Corps centré (sans ancrage) : H s'arrêterait à y = 6 900.
    /// </summary>
    [Theory]
    [MemberData(nameof(ProneStates))]
    public void ContactAtRest_ThroughTheLegsAlone_MakesTheProneKnown(UnitCondition condition, bool withProfile)
    {
        BattleCreation creation = Create(
            Open(9, 9),
            Member("H", Side.Hostile, 4, 4, Direction.N, Posture.Prone, condition, withProfile),
            Probe("S", 5, 5, Direction.W, 600, 2400));
        Assert.Equal(nameof(KnowledgeBasis.Contact), Bases(Created(creation), "H"));
    }

    // ------------------------------------------------------------------------------------------------
    // 10. Non-fuite
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 10 (M6-C16, M7-C10) : J, debout du Joueur face N en (0, 0) ; H, Hostile couchée face NE en (4, 4), et K, Hostile
    /// debout face N en (7, 7), toutes deux avec profil et déclarées au Joueur. La vue du Joueur donne le décalage du volume de
    /// chaque unité connue (H : −750, d'où son centre (5 469,670 ; 6 530,330) et ses cases (4, 4) et (3, 5) ; K : 0, une case),
    /// mais ni profil, ni ressources, ni position d'observation des unités d'un autre camp ; dans chaque vue, seules les unités
    /// du camp observateur dotées d'un profil ont une position d'observation.
    /// </summary>
    [Fact]
    public void PlayerView_GivesTheVolumeOffsetOfKnownUnits_ButNoObservationPointOfOtherSides()
    {
        BattleState state = Created(CreateWith(
            Open(9, 9),
            [
                Member("J", Side.Player, 0, 0, Direction.N),
                Member("H", Side.Hostile, 4, 4, Direction.NE, Posture.Prone),
                Member("K", Side.Hostile, 7, 7, Direction.N),
            ],
            [new DeclaredKnowledge(Side.Player, new UnitId("H")), new DeclaredKnowledge(Side.Player, new UnitId("K"))]));
        KnownUnit h = Seen(state, "H")!;
        Assert.Equal((-750, (UnitProfile?)null, (UnitResources?)null), (h.ForwardOffsetMm, h.Profile, h.Resources));
        (double x, double y) = ProneCenter(4, 4, Direction.NE);
        AssertGround(x, y, BattleRules.BodyCenter(h, Cell), "H dans la vue du Joueur");
        Assert.Equal(new[] { At(4, 4), At(3, 5) }, BattleRules.UnitCells(h));
        KnownUnit k = Seen(state, "K")!;
        Assert.Equal(0, k.ForwardOffsetMm);
        Assert.Equal(new[] { At(7, 7) }, BattleRules.UnitCells(k));

        foreach (Side observer in Enum.GetValues<Side>())
        {
            foreach (KnownUnit unit in state.ViewOf(observer).Units)
            {
                ObservationPoint? point = BattleRules.ObservationPoint(unit, Cell);
                bool expected = unit.Side == observer && unit.Profile is not null;
                Assert.True(point.HasValue == expected, $"Vue {observer}, {unit.Id} : position d'observation {point?.ToString() ?? "absente"}.");
                Assert.True(unit.Side == observer || unit.Profile is null, $"Vue {observer} : profil de {unit.Id} divulgué.");
            }
        }
    }

    /// <summary>
    /// Cas 10 : une unité cachée ne laisse rien paraître. J, debout du Joueur face W en (0, 8), ne voit ni ne touche H, Hostile
    /// en (4, 4) (au nord-est de J, hors de son champ). Que H soit absente, couchée face N (jambes en (4, 5)), couchée face S
    /// (jambes en (4, 3)) ou debout, la vue du Joueur et la zone de J sont identiques, et (4, 3), (4, 4), (4, 5) restent dans
    /// la zone.
    /// </summary>
    [Fact]
    public void HiddenProne_LeavesNoTraceInThePlayerView_NorInTheZone()
    {
        BattleUnitSetup j = Member("J", Side.Player, 0, 8, Direction.W);
        var variants = new (string Name, BattleUnitSetup[] Units)[]
        {
            ("sans H", [j]),
            ("H couchée face N", [j, Member("H", Side.Hostile, 4, 4, Direction.N, Posture.Prone)]),
            ("H couchée face S", [j, Member("H", Side.Hostile, 4, 4, Direction.S, Posture.Prone)]),
            ("H debout", [j, Member("H", Side.Hostile, 4, 4, Direction.N)]),
        };
        string? referenceView = null;
        IReadOnlyList<GridPosition>? referenceZone = null;
        foreach ((string name, BattleUnitSetup[] units) in variants)
        {
            BattleState state = Start(Open(9, 9), units);
            string view = string.Join(" ; ", state.ViewOf(Side.Player).Units.Select(unit =>
                $"{unit.Id} {unit.Side} {unit.Condition} {unit.Posture} {unit.Position} {unit.Orientation} {unit.WidthMm}×{unit.DepthMm}×{unit.HeightMm} "
                + $"{unit.ForwardOffsetMm} [{string.Join(",", unit.Bases)}] {unit.Resources}"));
            ReachableZone zone = BattleRules.ComputeReachableZone(state, new UnitId("J"));
            Assert.True(zone.Contains(At(4, 3)) && zone.Contains(At(4, 4)) && zone.Contains(At(4, 5)), name);
            referenceView ??= view;
            referenceZone ??= zone.Cells;
            Assert.True(view == referenceView, $"{name} : vue du Joueur « {view} », attendu « {referenceView} ».");
            Assert.Equal(referenceZone, zone.Cells);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // 11. Orientation vers une case
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas 11 (§2.8, M7-C04 complétée) : l'orientation vers une case se calcule depuis le centre de la case de référence (la
    /// tête), non depuis la case arrière ni le centre du volume. P couché face N en (4, 4), case arrière (4, 5), centre du
    /// volume (6 000 ; 6 750). Vers (6, 5) : écart (2, 1) depuis (4, 4), à 26,6° de l'est, au-delà de 22,5° : SE, 3 huitièmes
    /// horaires, 3 TU ; depuis (4, 5), l'écart (2, 0) donnerait E, et depuis le centre du volume, (3 000 ; 750), à 14° de l'est,
    /// E aussi. Vers (2, 5) : (−2, 1), SW, 3 huitièmes antihoraires ; depuis (4, 5), W. Vers sa propre case arrière (4, 5) :
    /// S, demi-tour de 4 TU, sens horaire en terrain dégagé. Vers (4, 4) : orientation inchangée, sans coût.
    /// </summary>
    [Fact]
    public void RotateToward_IsComputedFromTheHeadCell()
    {
        BattleState before = Start(Open(9, 9), Member("P", Side.Player, 4, 4, Direction.N, Posture.Prone));
        foreach ((GridPosition cell, Direction heading, RotationSense sense, int tu) in new[]
        {
            (At(6, 5), Direction.SE, RotationSense.Clockwise, 57),
            (At(2, 5), Direction.SW, RotationSense.CounterClockwise, 57),
            (At(4, 5), Direction.S, RotationSense.Clockwise, 56),
        })
        {
            UnitActionResult result = BattleRules.RotateToward(before, new UnitId("P"), cell);
            Assert.True(result.Accepted, $"vers {cell} : {result.Message}");
            Assert.Equal((heading, sense, tu), (Own(result.State, "P").Orientation, result.Rotation, Tu(result.State, "P")));
            Assert.Equal(At(4, 4), Own(result.State, "P").Position);
        }

        UnitActionResult unchanged = BattleRules.RotateToward(before, new UnitId("P"), At(4, 4));
        Assert.Equal(ActionRefusal.Unchanged, unchanged.ActionRefusal);
        Assert.Equal(60, Tu(unchanged.State, "P"));
    }
}
