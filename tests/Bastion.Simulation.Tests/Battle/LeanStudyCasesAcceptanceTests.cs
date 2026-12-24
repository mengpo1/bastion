using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants des situations de l'étude « Prise d'angle » sur la ferme de la touche 0 (LOT-1W-P-1,
/// P1-A04, P1-A05, P1-A06 ; <c>MEC-0010</c>, section 9) : cas A (P3 au coin de la ferme contre H3, seuils d'amplitude), cas B (P4 à
/// genou derrière sa caisse), cas C (exposition réciproque de P3 penché), muret du potager. Chaque compte est lu dans une
/// bataille réelle du moteur (création, vue du camp, aperçu de tir) et comparé à <see cref="LeanOracle"/> et à la valeur
/// donnée par le mandat. Seuls les comptes géométriques sont repris de l'étude, pas ses chances de toucher.
/// </summary>
public class LeanStudyCasesAcceptanceTests(ITestOutputHelper output)
{
    private static readonly TacticalMap Farm = ObservationScenario.Map();

    /// <summary>P3 au coin sud-ouest de la ferme, face à l'est : sa droite, le sud, est le côté ouvert.</summary>
    private static BattleUnitSetup P3(Side side, Posture posture, Lean lean, UnitProfile? profile = null) =>
        LeanKit.Soldier("P3", side, 5, 5, Direction.E, posture, lean, profile);

    private static BattleUnitSetup H3(Side side, Posture posture = Posture.Standing) => LeanKit.Soldier("H3", side, 12, 7, Direction.W, posture);

    /// <summary>
    /// Exposition de <paramref name="target"/> au tir de <paramref name="shooter"/>, lue dans l'aperçu de tir d'une bataille
    /// réelle où la cible est déclarée connue (la connaissance ne change pas l'exposition, M8-C03). Contrôles génériques :
    /// égalité avec l'oracle et avec la façade <see cref="Exposure.ExposedPoints"/>, aucune rotation nécessaire, refus
    /// « aucune ligne de tir » si et seulement si l'exposition est nulle.
    /// </summary>
    private static int Exposed(BattleUnitSetup shooter, BattleUnitSetup target)
    {
        string context = $"{LeanKit.Describe(shooter)} → {LeanKit.Describe(target)}";
        BattleState state = CombatKit.Start(Farm, [shooter, target], CombatKit.Declare(Side.Player, target.Id.Value));
        ShotPreview preview = BattleRules.PreviewShot(state, shooter.Id, target.Id, FireMode.Aimed);
        ShotPlan plan = Assert.IsType<ShotPlan>(preview.Plan);
        int expected = new LeanOracle(Farm).Count(LeanKit.Of(shooter), LeanKit.Of(target));
        Assert.True(expected == plan.ExposedPoints, $"{context} : moteur {plan.ExposedPoints}, oracle {expected}.");
        Assert.Equal(0, plan.RotationEighths);
        Assert.Equal(expected == 0 ? ShotRefusal.NoLineOfFire : ShotRefusal.None, preview.ShotRefusal);

        BattleUnit real = state.Units.Single(unit => unit.Id == shooter.Id);
        BattleUnit aimed = state.Units.Single(unit => unit.Id == target.Id);
        Assert.Equal(expected, Exposure.ExposedPoints(Farm, Perception.Eye(real, LeanKit.CellMm), aimed));
        return expected;
    }

    /// <summary>Le tireur voit-il la cible, seul de son camp, sans aucune déclaration ? Vue de la bataille, façade et oracle concordent.</summary>
    private static bool Sees(BattleUnitSetup observer, BattleUnitSetup target)
    {
        BattleState state = CombatKit.Start(Farm, [observer, target]);
        bool expected = new LeanOracle(Farm).Sees(LeanKit.Of(observer), LeanKit.Of(target));
        Assert.Equal(expected ? "Sight" : null, CombatKit.Bases(state, observer.Side, target.Id.Value));
        Assert.Equal(expected, Perception.Sees(
            Farm, state.Units.Single(unit => unit.Id == observer.Id), state.Units.Single(unit => unit.Id == target.Id)));
        return expected;
    }

    // ------------------------------------------------------------------------------------------------
    // P1-A04 — cas A
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas A avec les paramètres validés : P3 en (5,5), penché à droite à 600 mm, voit H3 et l'expose à 10/18 debout, 8/18 à
    /// genou ; neutre ou penché du côté de la ferme, il ne le voit pas et ne l'expose pas (0/18).
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing, Lean.Right, 10)]
    [InlineData(Posture.Kneeling, Lean.Right, 8)]
    [InlineData(Posture.Standing, Lean.None, 0)]
    [InlineData(Posture.Kneeling, Lean.None, 0)]
    [InlineData(Posture.Standing, Lean.Left, 0)]
    [InlineData(Posture.Kneeling, Lean.Left, 0)]
    public void CaseA_P3AtTheCornerOfTheFarm(Posture posture, Lean lean, int exposed)
    {
        BattleUnitSetup shooter = P3(Side.Player, posture, lean);
        Assert.Equal(exposed, Exposed(shooter, H3(Side.Hostile)));
        Assert.Equal(lean == Lean.Right, Sees(shooter, H3(Side.Hostile)));
    }

    /// <summary>Le tir de P3 penché se résout avec l'exposition de l'aperçu, sans déclaration : H3 est connu par la vue.</summary>
    [Fact]
    public void CaseA_TheLeanedShooterKnowsItsTargetBySight()
    {
        BattleState state = CombatKit.Start(Farm, [P3(Side.Player, Posture.Standing, Lean.Right), H3(Side.Hostile)]);
        Assert.Equal("Sight", CombatKit.Bases(state, Side.Player, "H3"));
        ShotPreview preview = BattleRules.PreviewShot(state, CombatKit.Id("P3"), CombatKit.Id("H3"), FireMode.Aimed);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(10, preview.Plan!.ExposedPoints);

        BattleState neutral = CombatKit.Start(Farm, [P3(Side.Player, Posture.Standing, Lean.None), H3(Side.Hostile)]);
        Assert.Equal(
            ShotRefusal.UnknownTarget,
            BattleRules.PreviewShot(neutral, CombatKit.Id("P3"), CombatKit.Id("H3"), FireMode.Aimed).ShotRefusal);
    }

    /// <summary>
    /// Seuils du cas A, amplitude de l'œil variée dans le test seulement : 547 mm, ni vue ni exposition ; 548 à 561 mm, vue
    /// sans exposition ; 562 mm, 6/18 ; 577 mm, 8/18 ; 593 mm, 10/18, comme à 600 mm.
    /// </summary>
    /// <remarks>
    /// À la main : l'œil est en (7 500 ; 7 500 + L), le coin sud-ouest de la ferme en (8 250 ; 8 250), et H3 a ses bandes en
    /// x = 18 000, y = 10 700, 10 500 et 10 300. La droite de l'œil au point (18 000 ; y) passe ce coin au quatorzième du trajet
    /// (750 sur 10 500) : 13(7 500 + L) + y ≥ 14 × 8 250, soit L ≥ (18 000 − y)/13 = 561,5, 576,9 et 592,3 mm, d'où 562, 577 et
    /// 593 en entiers. Pour le coin du dessus de H3 (17 700 ; 10 800), à 750 sur 10 200, L ≥ 547,6, d'où 548. La caisse
    /// (10,6) masque les quatre tranches basses des deux bandes nord : 6, puis 6 + 2, puis 6 + 2 + 2.
    /// </remarks>
    [Theory]
    [InlineData(547, false, 0)]
    [InlineData(548, true, 0)]
    [InlineData(561, true, 0)]
    [InlineData(562, true, 6)]
    [InlineData(576, true, 6)]
    [InlineData(577, true, 8)]
    [InlineData(592, true, 8)]
    [InlineData(593, true, 10)]
    [InlineData(600, true, 10)]
    public void CaseA_AmplitudeThresholds(int eyeLateralMm, bool seen, int exposed)
    {
        BattleUnitSetup shooter = P3(Side.Player, Posture.Standing, Lean.Right, LeanKit.WithAmplitude(eyeLateralMm));
        BattleUnitSetup target = H3(Side.Hostile);
        Assert.Equal(seen, Sees(shooter, target));
        Assert.Equal(exposed, Exposed(shooter, target));

        // Quels points : à 548 mm, un seul point visé, le coin (17 700 ; 10 800 ; 1 800) ; à 561 mm, l'autre coin sud du
        // dessus aussi, (18 300 ; 10 800), dont le seuil est à 559,7 mm ; aucun point d'exposition. Puis, à chaque seuil, une bande
        // de plus, la bande sud (y = 10 700) d'abord, en entier, puis les deux tranches hautes des deux autres.
        var oracle = new LeanOracle(Farm);
        Point3 eye = oracle.Eye(LeanKit.Of(shooter));
        if (exposed == 0 && seen)
        {
            Assert.Equal(
                (eyeLateralMm == 548 ? new[] { 17700 } : [17700, 18300]).Select(x => ExposureOracle.Key(x, 10800, 1800)),
                oracle.AimPoints(LeanKit.Of(target)).Where(point => oracle.Sight.LineIsClear(eye, point)).Select(LeanOracle.Key).Order(StringComparer.Ordinal));
        }

        var expected = new List<string>();
        foreach ((int y, int threshold, int lowest) in new[] { (10700, 562, 0), (10500, 577, 4), (10300, 593, 4) })
        {
            for (int slice = lowest; slice < 6 && eyeLateralMm >= threshold; slice++)
            {
                expected.Add(ExposureOracle.Key(18000, y, 150 + (300 * slice)));
            }
        }

        BattleUnit engineShooter = CombatKit.Unit(shooter);
        var sight = SightGeometry.Of(Farm);
        Assert.Equal(
            expected.Order(StringComparer.Ordinal),
            Exposure.Points(CombatKit.Unit(target), LeanKit.CellMm)
                .Where(point => !sight.IsBlocked(Perception.Eye(engineShooter, LeanKit.CellMm), point))
                .Select(point => ExposureOracle.Key(point.X, point.Y, point.Z))
                .Order(StringComparer.Ordinal));
        output.WriteLine($"L = {eyeLateralMm} : vue {seen}, exposition {exposed}/18");
    }

    /// <summary>
    /// Vue et exposition sont distinctes : à 555 mm, H3 est connu par la vue seule (un coin du dessus), et le tir est refusé
    /// faute de ligne de tir, sans coût ni mutation.
    /// </summary>
    [Fact]
    public void CaseA_SeenByACornerOnly_GivesNoLineOfFire()
    {
        BattleState state = CombatKit.Scripted(CombatKit.Start(
            Farm, [P3(Side.Player, Posture.Standing, Lean.Right, LeanKit.WithAmplitude(555)), H3(Side.Hostile)]));
        Assert.Equal("Sight", CombatKit.Bases(state, Side.Player, "H3"));
        ShotPreview preview = BattleRules.PreviewShot(state, CombatKit.Id("P3"), CombatKit.Id("H3"), FireMode.Aimed);
        Assert.Equal(ShotRefusal.NoLineOfFire, preview.ShotRefusal);
        ShotResult shot = BattleRules.OrderShot(state, CombatKit.Id("P3"), CombatKit.Id("H3"), FireMode.Aimed);
        Assert.Equal(ShotRefusal.NoLineOfFire, shot.ShotRefusal);
        Assert.Same(state, shot.State);
    }

    // ------------------------------------------------------------------------------------------------
    // P1-A05 — cas B et C
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cas B : P4 à genou en (1,7), face à l'est, contre sa caisse de 1 300 mm : 0/18 vers H3 debout, neutre ou penché d'un côté
    /// ou de l'autre, et 0/18 en retour ; l'œil, à 1 050 mm, reste sous le dessus de la caisse, qui couvre toute la case.
    /// </summary>
    [Theory]
    [InlineData(Lean.None)]
    [InlineData(Lean.Left)]
    [InlineData(Lean.Right)]
    public void CaseB_KneelingBehindTheCrate_LeaningDoesNotHelp(Lean lean)
    {
        Assert.Equal(0, Exposed(LeanKit.Soldier("P4", Side.Player, 1, 7, Direction.E, Posture.Kneeling, lean), H3(Side.Hostile)));
        Assert.Equal(0, Exposed(H3(Side.Player), LeanKit.Soldier("P4", Side.Hostile, 1, 7, Direction.E, Posture.Kneeling, lean)));
        Assert.False(Sees(LeanKit.Soldier("P4", Side.Player, 1, 7, Direction.E, Posture.Kneeling, lean), H3(Side.Hostile)));
    }

    /// <summary>
    /// Cas C, exposition réciproque : P3 penché au coin de la ferme est exposé à H3 à 2/18, debout comme à genou, et H3 le
    /// voit ; neutre, il l'est à 0/18. Les deux points exposés sont ceux de la bande extérieure (650 mm) des deux tranches
    /// hautes. Mesure géométrique, pas un tir de riposte : elle est lue dans la bataille même du cas A (géométrie directe) et
    /// dans l'aperçu de tir de la même situation, camps échangés.
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing, Lean.Right, 2)]
    [InlineData(Posture.Kneeling, Lean.Right, 2)]
    [InlineData(Posture.Standing, Lean.None, 0)]
    [InlineData(Posture.Kneeling, Lean.None, 0)]
    public void CaseC_TheLeanedShooterIsExposedInReturn(Posture posture, Lean lean, int exposed)
    {
        Assert.Equal(exposed, Exposed(H3(Side.Player), P3(Side.Hostile, posture, lean)));
        Assert.Equal(exposed > 0, Sees(H3(Side.Player), P3(Side.Hostile, posture, lean)));

        BattleState state = CombatKit.Start(Farm, [P3(Side.Player, posture, lean), H3(Side.Hostile)]);
        BattleUnit p3 = state.Units.Single(unit => unit.Id.Value == "P3");
        BattleUnit h3 = state.Units.Single(unit => unit.Id.Value == "H3");
        var eye = Perception.Eye(h3, LeanKit.CellMm);
        Assert.Equal(exposed, Exposure.ExposedPoints(Farm, eye, p3));
        Assert.Equal(exposed > 0 ? "Sight" : null, CombatKit.Bases(state, Side.Hostile, "P3"));

        // Bande extérieure, au sud : y = 7 500 + 650, aux hauteurs des deux tranches hautes.
        int[] heights = posture == Posture.Standing ? [1350, 1650] : [900, 1100];
        var sight = SightGeometry.Of(Farm);
        Assert.Equal(
            exposed == 0 ? [] : heights.Select(z => ExposureOracle.Key(7500, 8150, z)),
            Exposure.Points(p3, LeanKit.CellMm).Where(point => !sight.IsBlocked(eye, point)).Select(point => ExposureOracle.Key(point.X, point.Y, point.Z)));
    }

    // ------------------------------------------------------------------------------------------------
    // P1-A06 — muret du potager
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Muret de 1 000 mm de la carte d'origine (E-02) : soldat en (13,1) face au sud, Hostile en (14,5) face au nord ; exposition
    /// de l'Hostile, puis exposition en retour du soldat, pour les neuf couples de postures. À genou contre un Hostile
    /// debout : 9/18 et 3/18 ; debout, le même soldat est exposé à 9/18 au lieu de 3/18 ; couché, personne ne s'expose.
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing, Posture.Standing, 18, 9)]
    [InlineData(Posture.Standing, Posture.Kneeling, 18, 9)]
    [InlineData(Posture.Standing, Posture.Prone, 18, 3)]
    [InlineData(Posture.Kneeling, Posture.Standing, 9, 3)]
    [InlineData(Posture.Kneeling, Posture.Kneeling, 3, 3)]
    [InlineData(Posture.Kneeling, Posture.Prone, 0, 0)]
    [InlineData(Posture.Prone, Posture.Standing, 0, 0)]
    [InlineData(Posture.Prone, Posture.Kneeling, 0, 0)]
    [InlineData(Posture.Prone, Posture.Prone, 0, 0)]
    public void LowWall_NinePairsOfPostures(Posture soldier, Posture hostile, int outward, int inward)
    {
        Assert.Equal(outward, Exposed(Soldier(Side.Player, soldier), Enemy(Side.Hostile, hostile)));
        Assert.Equal(inward, Exposed(Enemy(Side.Player, hostile), Soldier(Side.Hostile, soldier)));
    }

    /// <summary>
    /// Même muret, soldat penché : derrière un muret qui déborde des deux côtés, le penché ne change pas la hauteur de l'œil ;
    /// l'exposition donnée et reçue, à genou puis debout, reste celle de l'oracle, et le soldat à genou reste strictement moins
    /// exposé que debout (première exigence de M8-C04, unité penchée comprise).
    /// </summary>
    [Theory]
    [InlineData(Lean.Left)]
    [InlineData(Lean.Right)]
    public void LowWall_Leaned_KneelingStaysLessExposedThanStanding(Lean lean)
    {
        int kneeling = Exposed(Enemy(Side.Player, Posture.Standing), Soldier(Side.Hostile, Posture.Kneeling, lean));
        int standing = Exposed(Enemy(Side.Player, Posture.Standing), Soldier(Side.Hostile, Posture.Standing, lean));
        int outward = Exposed(Soldier(Side.Player, Posture.Kneeling, lean), Enemy(Side.Hostile, Posture.Standing));
        output.WriteLine($"penché {lean} : à genou, expose l'Hostile à {outward}/18, exposé à {kneeling}/18 ; debout, exposé à {standing}/18");
        Assert.True(kneeling < standing, $"À genou {kneeling}, debout {standing}.");
        Assert.True(kneeling > 0 && outward > 0);
    }

    private static BattleUnitSetup Soldier(Side side, Posture posture, Lean lean = Lean.None) =>
        LeanKit.Soldier("P1", side, 13, 1, Direction.S, posture, lean);

    private static BattleUnitSetup Enemy(Side side, Posture posture) => LeanKit.Soldier("H1", side, 14, 5, Direction.N, posture);
}
