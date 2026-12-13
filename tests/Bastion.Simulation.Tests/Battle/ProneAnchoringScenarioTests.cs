using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Consolidation de l'ancrage du couché par la tête (décision du propriétaire du 12 décembre 2026 ; étude
/// <c>docs/reviews/LOT-1T-ETUDE-ANCRAGE-COUCHE.md</c>, §2 ; registre, fiche MEC-0007) dans le scénario jouable (<see
/// cref="ObservationScenario"/>, touche 0 du client) : ce que le propriétaire validera à la main autour de P4,
/// agenouillé face à l'est derrière la caisse de 1 300 mm. Écrits par un agent distinct du développeur, par la seule
/// API publique du moteur ; chaque attendu est calculé à la main dans le commentaire de son test, jamais recopié d'une
/// sortie du moteur. Les règles générales de l'ancrage sont éprouvées par <see cref="ProneAnchoringAcceptanceTests"/> ;
/// ce fichier n'en retient que les conséquences propres au scénario.
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud, z vers le haut ; centre de la case (c, l) en (1 500·c ; 1 500·l) mm ; θ compté
/// du nord dans le sens horaire ; face (sin θ ; −cos θ), droite (cos θ ; sin θ) ; h = √2/2.
/// </para>
/// <para>
/// P4, en (1,7) : sa tête et son œil sont à l'aplomb du centre de sa case, T = (1 500 ; 10 500), dans toutes les
/// postures. Couché, son volume de 600 × 1 800 × 500 mm a son centre en T − 750·face ; dans le repère (u le long de la
/// face, v le long de la droite) centré sur T : u ∈ [−1 650 ; 150], v ∈ [−300 ; 300]. Il pivote autour de T : coins de
/// la tête (u = 150, v = ±300) à √(150² + 300²) ≈ 335,4 mm, coins des pieds (u = −1 650, v = ±300) à √(1 650² + 300²) ≈
/// 1 677,05 mm.
/// </para>
/// <para>
/// Caisse (2,7) : x ∈ [2 250 ; 3 750], y ∈ [9 750 ; 11 250], 1 300 mm de haut ; autre caisse (10,6) : x ∈ [14 250 ;
/// 15 750], y ∈ [8 250 ; 9 750] ; ferme : x ∈ [8 250 ; 12 750], y ∈ [2 250 ; 8 250] ; clôture (murs de 100 mm) : y ∈
/// [12 700 ; 12 800], x ∈ [3 750 ; 18 750]. Bord ouest de la carte : x = −750. H3, debout en (12,7) face à l'ouest :
/// œil en (18 000 ; 10 500 ; 1 650), volume x ∈ [17 700 ; 18 300], y ∈ [10 200 ; 10 800], 1 800 mm de haut. Profil
/// « fantassin » (<see cref="ObservationScenario.Infantry"/>) : champ de 90°, portée de 18 000 mm, 1 TU par huitième de
/// tour ; les coûts sont lus dans ce profil, jamais dans un résultat du moteur.
/// </para>
/// </remarks>
public class ProneAnchoringScenarioTests
{
    private const int Cell = 1500;

    /// <summary>√2 / 2.</summary>
    private static readonly double H = Math.Sqrt(2) / 2;

    private static readonly UnitProfile Infantry = ObservationScenario.Infantry;

    // ------------------------------------------------------------------------------------------------
    // Outillage local
    // ------------------------------------------------------------------------------------------------

    private static BattleState Scenario() => Start(ObservationScenario.Build());

    private static ObservationOracle ScenarioOracle() => new(ObservationScenario.Map());

    /// <summary>P4 couché face à l'est derrière la caisse, depuis le départ du scénario (premier test).</summary>
    private static BattleState LyingP4()
    {
        UnitActionResult lying = Adopt(Scenario(), "P4", Posture.Prone);
        Assert.True(lying.Accepted, lying.Message);
        return lying.State;
    }

    /// <summary>
    /// Le scénario et deux sondes : Hostiles conscientes debout, sans profil (elles ne voient rien), de 600 mm de
    /// large : X en (0,6), orientée S, et Y en (0,8), orientée N, de profondeurs données le long de leur orientation.
    /// </summary>
    private static BattleState WithProbes(int northDepthMm, int southDepthMm) =>
        Start(ObservationScenario.Build() with
        {
            Units =
            [
                .. ObservationScenario.Units(),
                Probe("X", 0, 6, Direction.S, northDepthMm),
                Probe("Y", 0, 8, Direction.N, southDepthMm),
            ],
        });

    private static BattleUnitSetup Probe(string id, int column, int row, Direction heading, int depthMm) =>
        new(Id(id), Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, At(column, row), heading,
            new UnitBody(600m, depthMm, 1800m), Resources(60, 100));

    /// <summary>Unité telle que l'oracle la décrit, depuis la vue propre de son camp.</summary>
    private static ObservedUnit Observed(BattleState state, string id) =>
        Physical(state).Single(unit => unit.Id.Value == id);

    /// <summary>Face unitaire, écrite à la main : N = (0 ; −1), puis sens horaire.</summary>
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

    /// <summary>
    /// Point T + u·face + v·droite du repère de P4, la droite étant la face tournée d'un quart de tour horaire.
    /// </summary>
    private static (double X, double Y) FromHead(Direction heading, double u, double v)
    {
        (double fx, double fy) = Face(heading);
        (double rx, double ry) = (-fy, fx);
        return (1500 + (u * fx) + (v * rx), 10500 + (u * fy) + (v * ry));
    }

    /// <summary>Case arrière de P4, en (1,7) : la voisine opposée à la face, écrite à la main.</summary>
    private static GridPosition BehindP4(Direction heading) => heading switch
    {
        Direction.N => At(1, 8),
        Direction.NE => At(0, 8),
        Direction.E => At(0, 7),
        Direction.SE => At(0, 6),
        Direction.S => At(1, 6),
        _ => throw new ArgumentOutOfRangeException(nameof(heading)),
    };

    private static void AssertGround(GroundPoint actual, double x, double y, string context) =>
        Assert.True(
            Math.Abs(actual.XMm - x) < 1e-6 && Math.Abs(actual.YMm - y) < 1e-6,
            $"{context} : centre du volume ({actual.XMm} ; {actual.YMm}), attendu ({x} ; {y}).");

    /// <summary>
    /// Position d'observation rendue au client : à l'aplomb de T = (1 500 ; 10 500), à la hauteur donnée.
    /// </summary>
    private static void AssertEyeOverTheCell(KnownUnit unit, double height, string context)
    {
        ObservationPoint? shown = BattleRules.ObservationPoint(unit, Cell);
        Assert.True(
            shown is ObservationPoint point
                && Math.Abs(point.XMm - 1500) < 1e-6 && Math.Abs(point.YMm - 10500) < 1e-6
                && Math.Abs(point.HeightMm - height) < 1e-6,
            $"{context} : œil {shown?.ToString() ?? "absent"}, attendu (1 500 ; 10 500 ; {height}).");
    }

    /// <summary>Action de P4 refusée faute de place : ni coût, ni changement de P4, ni sens de rotation.</summary>
    private static void AssertBlockedWithoutCost(BattleState before, UnitActionResult result, string context)
    {
        Assert.Equal(BattleCommandRefusal.None, result.Refusal);
        Assert.True(result.ActionRefusal == ActionRefusal.Blocked, $"{context} : {result.Message}");
        Assert.Equal(RotationSense.None, result.Rotation);
        KnownUnit was = Own(before, "P4");
        KnownUnit now = Own(result.State, "P4");
        Assert.Equal(
            (was.Posture, was.Position, was.Orientation, was.ForwardOffsetMm, was.Resources),
            (now.Posture, now.Position, now.Orientation, now.ForwardOffsetMm, now.Resources));
    }

    /// <summary>Refus contre un obstacle fixe, que chacun connaît : rien n'est révélé, aucune vue ne change.</summary>
    private static void AssertNothingRevealed(BattleState before, UnitActionResult result)
    {
        Assert.Empty(result.RevealedByObstruction);
        Assert.Empty(result.Events);
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.Equal(Known(before, side), Known(result.State, side));
        }
    }

    /// <summary>Points visés vus selon l'oracle : exactement les points (x ; y) attendus, à 10⁻⁶ mm près.</summary>
    private static void AssertSeenPoints(AimCheck[] checks, (double X, double Y)[] expected, string context)
    {
        (double X, double Y)[] seen = checks.Where(check => check.Seen)
            .Select(check => (Display(check.Position.X), Display(check.Position.Y)))
            .ToArray();
        bool same = seen.Length == expected.Length
            && expected.All(point => seen.Any(other =>
                Math.Abs(other.X - point.X) < 1e-6 && Math.Abs(other.Y - point.Y) < 1e-6));
        Assert.True(same, $"{context} : points vus {Text(seen)}, attendus {Text(expected)}.");
    }

    private static string Text(IEnumerable<(double X, double Y)> points) =>
        string.Join(" ", points.Select(point => FormattableString.Invariant($"({point.X:F1} ; {point.Y:F1})")));

    // ------------------------------------------------------------------------------------------------
    // 1. Se coucher face à la caisse, l'arrière libre
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Demande du propriétaire : P4, agenouillé face à l'est derrière la caisse, se couche ; l'arrière est libre, c'est
    /// accepté. Coût : la donnée du profil pour agenouillé → couché, <see cref="PostureCosts.KneelingToProne"/> (4 TU
    /// sans énergie selon l'en-tête du scénario ; le test lit la donnée, pas ce nombre) : 60 TU − 4 = 56, énergie 100.
    /// Case (1,7) et orientation E inchangées. Vue du Joueur : 600 × 1 800 × 500, décalage −750 ; centre du volume T −
    /// 750·(1 ; 0) = (750 ; 10 500) ; cases (1,7), celle de la tête, puis (0,7), celle des jambes ; œil en (1 500 ;
    /// 10 500 ; 350). Volume réel : x ∈ [750 − 900 ; 750 + 900] = [−150 ; 1 650], y ∈ [10 500 ∓ 300] ; l'avant à 2 250
    /// − 1 650 = 600 mm de la face ouest de la caisse, les pieds à −150 − (−750) = 600 mm du bord ouest de la carte.
    /// </summary>
    /// <remarks>
    /// Perception, point par point. P4 → H3 : œil (1 500 ; 10 500 ; 350) ; points visés de H3 : centre du dessus
    /// (18 000 ; 10 500 ; 1 800), centre à mi-hauteur (… ; 900), coins du dessus (17 700 ou 18 300 ; 10 200 ou 10 800 ;
    /// 1 800). Tous dans le champ (|dy| ≤ 300 ≤ dx) et à portée (le plus loin à √(16 800² + 300² + 1 450²) ≈ 16 865
    /// mm). Chaque ligne traverse la bande x ∈ [2 250 ; 3 750] de la caisse avec |y − 10 500| ≤ 300 × 2 250 / 16 200
    /// &lt; 42, dans sa bande y ∈ [9 750 ; 11 250], à au plus 350 + 1 450 × 2 250 / 16 200 ≈ 551 mm &lt; 1 300 : coupée
    /// par la caisse. H3 → P4 : œil (18 000 ; 10 500 ; 1 650) ; points visés de P4 couché : centre du dessus (750 ;
    /// 10 500 ; 500), à mi-hauteur (… ; 250), coins de la tête (1 650 ; 10 200 ou 10 800 ; 500), coins des pieds
    /// (−150 ; 10 200 ou 10 800 ; 500). Tous dans le champ ; à portée (17 288, 17 307 et 16 393 mm), sauf les pieds :
    /// √(18 150² + 300² + 1 150²) ≈ 18 189 mm &gt; 18 000. Chaque ligne traverse la caisse dans sa bande y, à au plus
    /// 1 650 − 1 150 × 14 250 / 18 150 ≈ 747 mm &lt; 1 300 : coupée. Ni l'un ni l'autre ne voit, franchement (la caisse
    /// amincie de 1 mm masque encore), et aucune vue ne change : le Joueur ne voit personne, les Hostiles voient P3
    /// seul.
    /// </remarks>
    [Fact]
    public void LyingDown_P4FacingTheCrate_IsAccepted_HeadOnItsCell_LegsOverTheCellBehind_SeeingAndSeenByNobody()
    {
        BattleState before = Scenario();
        KnownUnit kneeling = Own(before, "P4");
        Assert.Equal(Infantry, kneeling.Profile);
        Assert.Equal(
            (At(1, 7), Direction.E, Posture.Kneeling, 60, 100),
            (kneeling.Position, kneeling.Orientation, kneeling.Posture,
                kneeling.Resources!.Tu, kneeling.Resources.Energy));

        UnitActionResult lying = Adopt(before, "P4", Posture.Prone);

        StepCost cost = Infantry.PostureCosts.KneelingToProne;
        Assert.True(lying.Accepted, lying.Message);
        Assert.Equal(
            (UnitActionKind.Posture, (Posture?)Posture.Prone, RotationSense.None, (StepCost?)cost),
            (lying.Kind, lying.RequestedPosture, lying.Rotation, lying.Cost));
        KnownUnit own = Own(lying.State, "P4");
        Assert.Equal(
            (At(1, 7), Direction.E, Posture.Prone, 60 - cost.Tu, 100 - cost.Energy),
            (own.Position, own.Orientation, own.Posture, own.Resources!.Tu, own.Resources.Energy));
        Assert.Equal((600, 1800, 500, -750), (own.WidthMm, own.DepthMm, own.HeightMm, own.ForwardOffsetMm));
        GroundPoint centre = BattleRules.BodyCenter(own, Cell);
        AssertGround(centre, 750, 10500, "P4 couché");
        Assert.Equal(new[] { At(1, 7), At(0, 7) }, BattleRules.UnitCells(own));
        AssertEyeOverTheCell(own, 350, "P4 couché");

        // Volume réel, depuis la vue : centre ± demi-profondeur le long de la face (x), ± demi-largeur en travers (y).
        double west = centre.XMm - (own.DepthMm / 2.0);
        double east = centre.XMm + (own.DepthMm / 2.0);
        Assert.Equal((-150.0, 1650.0), (west, east));
        Assert.Equal((10200.0, 10800.0), (centre.YMm - (own.WidthMm / 2.0), centre.YMm + (own.WidthMm / 2.0)));
        Assert.Equal(600.0, 2250 - east);
        Assert.Equal(600.0, west + 750);

        // Perception, sur l'état : aucun événement, vues des trois camps confrontées à l'oracle puis au moteur.
        Assert.Empty(lying.Sighted);
        Assert.Empty(lying.Disappeared);
        Assert.Empty(lying.Events);
        ObservationOracle oracle = ScenarioOracle();
        AssertSides(oracle, lying.State, "", "P3[Sight]", "C1[Sight] H1[Sight] H2[Sight] H3[Sight]");
        Assert.Equal("", Known(lying.State));
        Assert.Equal("P3[Sight]", Known(lying.State, Side.Hostile));

        // Perception, par l'oracle, point par point : la caisse coupe chaque ligne, dans les deux sens.
        ObservedUnit p4 = Observed(lying.State, "P4");
        ObservedUnit h3 = Observed(lying.State, "H3");
        foreach (AimCheck aim in oracle.Check(p4, h3))
        {
            string? blocker = oracle.FirstBlocker(oracle.Eye(p4), aim.Position);
            Assert.True(
                aim.InField && aim.InRange && blocker == "bloc (2,7)",
                $"P4 → H3, {aim} : {blocker ?? "dégagée"}.");
        }

        AimCheck[] towardP4 = oracle.Check(h3, p4);
        foreach (AimCheck aim in towardP4)
        {
            bool feet = Math.Abs(Display(aim.Position.X) + 150) < 1e-6;
            string? blocker = oracle.FirstBlocker(oracle.Eye(h3), aim.Position);
            Assert.True(
                aim.InField && aim.InRange != feet && blocker == "bloc (2,7)",
                $"H3 → P4, {aim} : {blocker ?? "dégagée"}.");
        }

        Assert.Equal(2, towardP4.Count(aim => !aim.InRange));
        var thin = new ObservationOracle(ObservationScenario.Map(), -1);
        Assert.False(thin.Sees(p4, h3));
        Assert.False(thin.Sees(h3, p4));
    }

    /// <summary>
    /// Le volume réel de P4 couché, situé par le moteur lui-même (contact et place), sans passer par la vue. Sondes X
    /// en (0,6), centre (0 ; 9 000), et Y en (0,8), centre (0 ; 12 000), toutes deux sur x ∈ [−300 ; 300]. Cachées au
    /// Joueur avant l'action : à l'ouest des yeux de P1, P2 et P4 (face à l'est), au sud de celui de P3 (face au nord),
    /// sans contact avec P4 agenouillé (x ∈ [1 200 ; 1 800]). De 2 400 mm de profondeur, X s'arrête à y = 9 000 + 1 200
    /// = 10 200 et Y commence à y = 12 000 − 1 200 = 10 800 : exactement aux flancs de P4 couché, y = 10 500 ∓ 300, sur
    /// x ∈ [−150 ; 300], dans la case arrière (0,7) où vont les jambes. Se coucher est accepté (contact admis : le
    /// volume ne passe ni au nord de 10 200 ni au sud de 10 800) et P4 touche les deux sondes (le volume atteint ces
    /// deux flancs à l'ouest de x = 300) : le Joueur connaît X et Y par contact, les Hostiles P4 par contact.
    /// Agenouillé, ou couché centré sur sa case (x ≥ 600), P4 ne les toucherait pas. X de 2 402 mm (jusqu'à y =
    /// 10 201) : chevauchement de 1 mm, refus sans coût, X révélée par obstruction ; Y, qui ne serait que touchée,
    /// reste cachée.
    /// </summary>
    [Fact]
    public void LyingDown_TheLegsReachTheCellBehind_TheirFlanksLocatedToTheMillimetreByHiddenProbes()
    {
        ObservationOracle oracle = ScenarioOracle();
        BattleState touching = WithProbes(2400, 2400);
        Assert.Equal("", Known(touching));

        UnitActionResult accepted = Adopt(touching, "P4", Posture.Prone);

        Assert.True(accepted.Accepted, accepted.Message);
        AssertSides(oracle, accepted.State, "X[Contact] Y[Contact]", "P3[Sight] P4[Contact]");
        Assert.Contains("au contact", Assert.Single(accepted.Events), StringComparison.Ordinal);

        BattleState overlapping = WithProbes(2402, 2400);
        Assert.Equal("", Known(overlapping));

        UnitActionResult refused = Adopt(overlapping, "P4", Posture.Prone);

        AssertBlockedWithoutCost(overlapping, refused, "X de 2 402 mm");
        Assert.Equal("X", Ids(refused.RevealedByObstruction));
        Assert.Equal("X[Obstruction]", Known(refused.State));
    }

    /// <summary>
    /// Sensibilité, par les données : variante du scénario dont le seul changement est le corps couché du profil de P4,
    /// centré sur sa case (décalage 0 au lieu de −750 ; mêmes dimensions, mêmes yeux, mêmes coûts). P4 agenouillé y est
    /// identique, profil mis à part. Couché centré face à l'est, son volume irait de x = 1 500 − 900 = 600 à 1 500 +
    /// 900 = 2 400 : 150 mm sur la caisse (face ouest à 2 250). Refus faute de place, sans coût, rien à révéler
    /// (obstacle fixe). Le profil n'est changé que pour P4 : couché centré, le corps C1, en (15,1) face à l'est, irait
    /// jusqu'à x = 22 500 + 900 = 23 400, au-delà du bord est de la carte (23 250), et la création serait refusée.
    /// </summary>
    [Fact]
    public void LyingDown_TheSameActionWithACentredProneBody_IsRefusedWithoutCost_ItsFrontWouldBeOnTheCrate()
    {
        UnitProfile centred = Infantry with { Prone = Infantry.Prone with { Body = new UnitBody(600m, 1800m, 500m) } };
        Assert.Equal((-750, 0), (Infantry.Prone.Body.ForwardOffsetMm, centred.Prone.Body.ForwardOffsetMm));
        Assert.Equal(
            (Infantry.Prone.Body.WidthMm, Infantry.Prone.Body.DepthMm, Infantry.Prone.Body.HeightMm),
            (centred.Prone.Body.WidthMm, centred.Prone.Body.DepthMm, centred.Prone.Body.HeightMm));
        Assert.Equal(Infantry.Prone, centred.Prone with { Body = Infantry.Prone.Body });
        Assert.Equal(Infantry, centred with { Prone = Infantry.Prone });
        BattleState before = Start(ObservationScenario.Build() with
        {
            Units = ObservationScenario.Units()
                .Select(unit => unit.Id.Value == "P4" ? unit with { Profile = centred } : unit)
                .ToArray(),
        });
        KnownUnit variant = Own(before, "P4");
        Assert.Equal(Own(Scenario(), "P4") with { Profile = centred, Bases = variant.Bases }, variant);

        UnitActionResult refused = Adopt(before, "P4", Posture.Prone);

        AssertBlockedWithoutCost(before, refused, "corps couché centré");
        AssertNothingRevealed(before, refused);
        KnownUnit after = Own(refused.State, "P4");
        Assert.Equal((Posture.Kneeling, 60, 100), (after.Posture, after.Resources!.Tu, after.Resources.Energy));
    }

    // ------------------------------------------------------------------------------------------------
    // 2. Transitions de posture
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Objectif 5, depuis le sol : P4 agenouillé → couché → debout. Coûts lus dans le profil, <see
    /// cref="PostureCosts.KneelingToProne"/> puis <see cref="PostureCosts.ProneToStanding"/> (4 puis 8 TU, sans
    /// énergie, selon l'en-tête) : 60 → 56 → 48 TU, énergie 100. L'œil reste à l'aplomb de T, à 1 050, 350 puis 1 650
    /// mm : agenouillé et debout, sur l'axe du volume centré ; couché, 750 mm devant le centre du volume, lui-même 750
    /// mm derrière T. Debout, le volume revient centré, sur la seule case (1,7) : centre en T, x ∈ [1 200 ; 1 800],
    /// libre. L'œil à 1 650 mm passe au-dessus de la caisse : vers le coin (17 700 ; 10 200 ; 1 800) de H3, la ligne
    /// est à 1 650 + 150 × 2 250 / 16 200 ≈ 1 671 mm à la face est de la caisse (x = 3 750), au-dessus de 1 300 ; H3
    /// est repéré, et H3, l'œil aussi à 1 650 mm, voit P4 (vers le dessus de P4, à 1 800 mm, sa ligne est à ≈ 1 780 mm
    /// au même endroit).
    /// </summary>
    [Fact]
    public void PostureSequence_KneelingProneStanding_TheEyeStaysOverTheCellCentre_StandingSeesH3OverTheCrate()
    {
        BattleState kneeling = Scenario();
        AssertEyeOverTheCell(Own(kneeling, "P4"), 1050, "agenouillé");

        UnitActionResult lying = Adopt(kneeling, "P4", Posture.Prone);
        Assert.True(lying.Accepted, lying.Message);
        AssertEyeOverTheCell(Own(lying.State, "P4"), 350, "couché");

        UnitActionResult standing = Adopt(lying.State, "P4", Posture.Standing);

        StepCost first = Infantry.PostureCosts.KneelingToProne;
        StepCost second = Infantry.PostureCosts.ProneToStanding;
        Assert.True(standing.Accepted, standing.Message);
        Assert.Equal((StepCost?)second, standing.Cost);
        KnownUnit up = Own(standing.State, "P4");
        Assert.Equal(
            (At(1, 7), Direction.E, Posture.Standing, 60 - first.Tu - second.Tu, 100 - first.Energy - second.Energy),
            (up.Position, up.Orientation, up.Posture, up.Resources!.Tu, up.Resources.Energy));
        Assert.Equal((600, 600, 1800, 0), (up.WidthMm, up.DepthMm, up.HeightMm, up.ForwardOffsetMm));
        AssertGround(BattleRules.BodyCenter(up, Cell), 1500, 10500, "debout");
        Assert.Equal(new[] { At(1, 7) }, BattleRules.UnitCells(up));
        AssertEyeOverTheCell(up, 1650, "debout");
        Assert.Equal("H3", Ids(standing.Sighted));
        AssertSides(ScenarioOracle(), standing.State, "H3[Sight]", "P3[Sight] P4[Sight]");
    }

    // ------------------------------------------------------------------------------------------------
    // 3. Rotations de P4 couché face à la caisse
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P4 couché face à l'est (56 TU) pivote autour de sa tête T, vers un côté libre : N (2 huitièmes, antihoraire), NE
    /// (1, antihoraire), SE (1, horaire) ou S (2, horaire) ; coût : huitièmes × 1 TU (profil), sans énergie.
    /// Antihoraire, la face va de l'est vers le nord et les pieds de l'ouest vers le sud, par le sud-ouest, sur (0,7),
    /// (0,8) et (1,8) ; horaire, de l'ouest vers le nord, par le nord-ouest, sur (0,7), (0,6) et (1,6) : cases libres ;
    /// P3, en (2,5), a son coin le plus proche, (2 700 ; 7 800), à √(1 200² + 2 700²) ≈ 2 955 mm de T, hors du cercle
    /// des pieds (1 677,05 mm). La caisse n'est jamais atteinte : à tout instant, les coins de la tête sont à x ≤ 1 500
    /// + 335,4 = 1 835,4 et ceux des pieds, en x = 1 500 − 1 650·sin θ ± 300·cos θ avec θ entre 0° et 180°, à x ≤ 1 500
    /// + 300 = 1 800 (face au nord ou au sud) ; la caisse commence à x = 2 250. Les pieds restent dans la carte : x ≥
    /// 1 500 − 1 677,05 ≈ −177 &gt; −750, y ∈ [10 500 ∓ 1 677,05]. Pose finale : centre du volume T − 750·face, cases
    /// (1,7) puis la case arrière (N : (1,8) ; NE : (0,8) ; SE : (0,6) ; S : (1,6)), œil inchangé en (1 500 ; 10 500 ;
    /// 350).
    /// </summary>
    /// <remarks>
    /// Perception. P4 ne voit toujours aucun Hostile : face N ou S, H3 (à l'est) est hors du champ ; face NE ou SE, H3
    /// (et, face NE, H1) y sont en partie, mais derrière la caisse pour un œil à 350 mm (vers le centre de H1, la ligne
    /// coupe x = 2 250 en y ≈ 10 295, à 416 mm de haut). Mais les pieds sortent de la bande y ∈ [9 750 ; 11 250] que la
    /// caisse masque à H3. Face N, coins des pieds (1 200 ou 1 800 ; 12 150 ; 500) : les lignes de l'œil de H3 coupent
    /// la face est de la caisse (x = 3 750) en y = 10 500 + 1 650 × 14 250 / 16 800 ≈ 11 900 et 10 500 + 1 650 × 14 250
    /// / 16 200 ≈ 11 951, au sud de la caisse, et y restent ; elles ne rencontrent ni l'autre caisse ni la ferme (y ≥
    /// 10 500), ni la clôture (y ≤ 12 150 &lt; 12 700) ; distances √(16 800² + 1 650² + 1 150²) ≈ 16 920 et √(16 200² +
    /// 1 650² + 1 150²) ≈ 16 324 mm ; dans le champ (|dy| &lt; |dx|). Les quatre autres points restent masqués : coins
    /// de la tête à y = 10 350 ; centres en (1 500 ; 11 250), dont la ligne coupe x = 3 750 en y ≈ 11 148 et x = 2 250
    /// en y ≈ 11 216, dans la bande, sous 1 300 mm. Face S, symétrique : pieds à y = 8 850, lignes à y ≈ 9 100 et 9 049
    /// en x = 3 750 (au nord de la caisse), à y ≈ 10 279 et 10 271 en x = 15 750 (au sud de la caisse (10,6)), au sud
    /// de la ferme (y ≥ 8 850). Face NE, pieds en T − 1 650·face ± 300·droite = (121,1 ; 11 454,6) et (545,4 ;
    /// 11 878,9) : lignes à y ≈ 11 260,8 et 11 625,7 en x = 3 750, au sud de la caisse ; distances ≈ 17 941 et 17 547
    /// mm. Face SE, symétriques : y ≈ 9 739,2 et 9 374,3 en x = 3 750, et y &gt; 10 200 sous la caisse (10,6). Dans les
    /// quatre cas, H3 voit P4 par les deux seuls coins des pieds, franchement (obstacles épaissis de 1 mm) : les
    /// Hostiles connaissent P4 par la vue ; le Joueur n'en sait rien (aucun événement).
    /// </remarks>
    [Theory]
    [InlineData(Direction.N, RotationSense.CounterClockwise, 2)]
    [InlineData(Direction.NE, RotationSense.CounterClockwise, 1)]
    [InlineData(Direction.SE, RotationSense.Clockwise, 1)]
    [InlineData(Direction.S, RotationSense.Clockwise, 2)]
    public void ProneP4_TurningToAFreeSide_PivotsAboutTheHead_AndH3ThenSeesItsFeetOnly(
        Direction heading,
        RotationSense sense,
        int eighths)
    {
        BattleState lying = LyingP4();

        UnitActionResult turned = Turn(lying, "P4", heading);

        Assert.True(turned.Accepted, turned.Message);
        StepCost cost = new(eighths * Infantry.RotationTuPerEighth, 0);
        Assert.Equal((sense, (StepCost?)cost), (turned.Rotation, turned.Cost));
        KnownUnit own = Own(turned.State, "P4");
        int tu = 60 - Infantry.PostureCosts.KneelingToProne.Tu - cost.Tu;
        Assert.Equal(
            (At(1, 7), heading, Posture.Prone, tu, 100),
            (own.Position, own.Orientation, own.Posture, own.Resources!.Tu, own.Resources.Energy));
        (double x, double y) = FromHead(heading, -750, 0);
        AssertGround(BattleRules.BodyCenter(own, Cell), x, y, $"face {heading}");
        Assert.Equal(new[] { At(1, 7), BehindP4(heading) }, BattleRules.UnitCells(own));
        AssertEyeOverTheCell(own, 350, $"face {heading}");

        Assert.Empty(turned.Events);
        Assert.Empty(turned.Encountered);
        ObservationOracle oracle = ScenarioOracle();
        AssertSides(oracle, turned.State, "", "P3[Sight] P4[Sight]");
        Assert.Equal("", Known(turned.State));
        ObservedUnit h3 = Observed(turned.State, "H3");
        ObservedUnit p4 = Observed(turned.State, "P4");
        AssertSeenPoints(
            oracle.Check(h3, p4),
            [FromHead(heading, -1650, -300), FromHead(heading, -1650, 300)],
            $"H3 → P4 face {heading}");
        var thick = new ObservationOracle(ObservationScenario.Map(), 1);
        Assert.True(thick.SeesFirmly(h3, p4), $"face {heading} : vue non franche.");
    }

    /// <summary>
    /// Trois huitièmes vers le côté de la caisse : NW (antihoraire) ou SW (horaire). Face NW, les pieds vont vers le
    /// sud-est ; le coin sud-ouest de la caisse, (2 250 ; 11 250), est à (750 ; 750) de T, soit u = −750√2 ≈ −1 060,7
    /// et v = 0 : sur l'axe du corps, entre la tête (u = 150) et les pieds (u = −1 650). Le corps couvrirait
    /// l'intérieur de la caisse autour de ce coin : par exemple, u ≈ −1 060,7 et v = 100 donnent (2 320,7 ; 11 179,3),
    /// dans la caisse. Face SW, de même avec le coin nord-ouest (2 250 ; 9 750) : v = −100 donne (2 320,7 ; 9 820,7).
    /// Refus faute de place, sans coût ; la caisse étant un obstacle fixe connu, rien n'est révélé.
    /// </summary>
    [Theory]
    [InlineData(Direction.NW)]
    [InlineData(Direction.SW)]
    public void ProneP4_ThreeEighthsTowardTheCrate_WouldLayTheLegsAcrossACrateCorner_IsRefusedWithoutCost(
        Direction heading)
    {
        BattleState lying = LyingP4();

        UnitActionResult refused = Turn(lying, "P4", heading);

        AssertBlockedWithoutCost(lying, refused, $"vers {heading}");
        AssertNothingRevealed(lying, refused);
    }

    /// <summary>
    /// Demi-tour de P4 couché face à la caisse : face à l'ouest, les pieds iraient à l'est, x ∈ [1 500 − 150 ; 1 500 +
    /// 1 650] = [1 350 ; 3 150], 900 mm sur la caisse (x ≥ 2 250). Refus sans coût, dans les deux sens. Demandé
    /// directement (vers W, ou vers la case arrière (0,7), plein ouest de (1,7)), aucun des deux sens n'est libre sur
    /// la vue du Joueur, qui connaît la caisse : refus sans sens retenu, rien à révéler. Chaque sens, par quarts de
    /// tour : antihoraire, par le nord (accordé, test précédent) puis vers W, les pieds passant du sud à l'est par le
    /// sud-est, à travers le coin sud-ouest de la caisse ; horaire, par le sud puis vers W, par le nord-est et le coin
    /// nord-ouest : chaque fois refusé, sans coût.
    /// </summary>
    [Fact]
    public void ProneP4_HalfTurnOntoTheCrate_IsRefusedWithoutCost_InBothSenses()
    {
        BattleState lying = LyingP4();

        UnitActionResult direct = Turn(lying, "P4", Direction.W);
        AssertBlockedWithoutCost(lying, direct, "demi-tour direct");
        AssertNothingRevealed(lying, direct);

        UnitActionResult toward = Toward(lying, "P4", At(0, 7));
        Assert.Equal((Direction?)Direction.W, toward.RequestedOrientation);
        AssertBlockedWithoutCost(lying, toward, "vers la case arrière (0,7)");
        AssertNothingRevealed(lying, toward);

        foreach ((Direction quarter, string sense) in new[] { (Direction.N, "antihoraire"), (Direction.S, "horaire") })
        {
            UnitActionResult first = Turn(lying, "P4", quarter);
            Assert.True(first.Accepted, first.Message);

            UnitActionResult second = Turn(first.State, "P4", Direction.W);

            AssertBlockedWithoutCost(first.State, second, $"par {quarter}, sens {sense}");
            AssertNothingRevealed(first.State, second);
        }
    }
}
