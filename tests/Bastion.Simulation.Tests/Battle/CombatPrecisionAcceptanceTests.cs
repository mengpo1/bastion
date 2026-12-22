using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la précision et de la distance (<c>MEC-0008</c>, M8-C05, M8-C07, M8-I02 ; mandat
/// LOT-1W, §6, §10 et §18 « Précision et géométrie ») : six valeurs de chaque caractéristique, deux modes, distances
/// orthogonales et diagonales jusqu'à la portée maximale de 25 cases, frontières exactes de l'arrondi unique, chances de 0
/// et 100 %, identité de la chance affichée et de la chance résolue. Attendus écrits à la main (calcul commenté) et
/// contrôlés par <see cref="ChanceOracle"/> ; aucun attendu n'est produit par le moteur.
/// </summary>
public class CombatPrecisionAcceptanceTests
{
    /// <summary>
    /// Duel sur une carte ouverte de 30 × 30 cases : P1 en (1,1), face à l'est, H1 à (1 + dx, 1 + dy), face à l'ouest,
    /// connu du Joueur par déclaration (au-delà de 12 cases, P1 ne le voit pas) ; H1 sans TU, il n'agit pas.
    /// </summary>
    private static BattleState Duel(
        int dx, int dy, int dexterity = 3, int perception = 3, CombatTables? tables = null, Posture targetPosture = Posture.Standing, int tu = 60) =>
        Start(Scenario(
            Open(30, 30),
            [
                Fighter("P1", Side.Player, 1, 1, Direction.E, dexterity: dexterity, perception: perception, tu: tu),
                Fighter("H1", Side.Hostile, 1 + dx, 1 + dy, Direction.W, targetPosture, tu: 0),
            ],
            [Declare(Side.Player, "H1")],
            tables));

    private static ShotPreview Preview(BattleState state, FireMode mode) => BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);

    // ------------------------------------------------------------------------------------------------
    // Oracle de la chance : contrôlé d'abord contre des valeurs écrites à la main
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Prémisse : l'oracle reproduit les exemples calculés à la main. Notation : B + M − pente × max(0, d − 10), × k/18.
    /// </summary>
    [Theory]
    [InlineData(60, 0, 6, 100L, 18, 60)] // 60 − 3 × 0 = 60.
    [InlineData(60, 15, 6, 400L, 18, 45)] // 75 − 3 × 10 = 45.
    [InlineData(60, 0, 7, 121L, 18, 57)] // 60 − 3,5 × 1 = 56,5 → 57 (moitié vers le haut).
    [InlineData(60, 0, 7, 121L, 9, 28)] // (60 − 3,5) × 9/18 = 28,25 → 28 (un seul arrondi ; 56,5 → 57 puis 28,5 → 29 serait faux).
    [InlineData(60, 15, 6, 100L, 9, 38)] // 75 × 9/18 = 37,5 → 38.
    [InlineData(60, 15, 6, 113L, 18, 73)] // d = √113 ≈ 10,630 : 75 − 3 × 0,630 ≈ 73,11 → 73 (arrondir d à 11 donnerait 72).
    [InlineData(44, 0, 8, 625L, 18, 0)] // 44 − 4 × 15 = −16 → 0.
    [InlineData(44, 0, 8, 405L, 18, 4)] // d = √405 ≈ 20,1246 : 44 − 4 × 10,1246 ≈ 3,5016 → 4 (juste au-dessus de la moitié).
    [InlineData(44, 0, 5, 458L, 18, 15)] // d = √458 ≈ 21,4009 : 44 − 2,5 × 11,4009 ≈ 15,4977 → 15 (juste au-dessous).
    [InlineData(52, 0, 6, 580L, 12, 7)] // d = √580 ≈ 24,0832 : (52 − 3 × 14,0832) × 12/18 ≈ 6,50029 → 7.
    [InlineData(60, 0, 7, 337L, 12, 20)] // d = √337 ≈ 18,3576 : (60 − 3,5 × 8,3576) × 12/18 ≈ 20,49903 → 20.
    [InlineData(85, 15, 6, 100L, 18, 100)] // 85 + 15 = 100.
    [InlineData(90, 15, 6, 100L, 18, 100)] // 105 → borné à 100.
    public void ChanceOracle_ReproducesTheHandComputedExamples(int baseAccuracy, int modifier, int lossHalves, long n, int exposed, int expected) =>
        Assert.Equal(expected, ChanceOracle.Expected(baseAccuracy, modifier, lossHalves, 10, n, exposed));

    // ------------------------------------------------------------------------------------------------
    // Six valeurs de chaque caractéristique, deux modes
    // ------------------------------------------------------------------------------------------------

    public static TheoryData<int, int, FireMode> EveryCharacteristic()
    {
        var data = new TheoryData<int, int, FireMode>();
        for (int dexterity = 1; dexterity <= 6; dexterity++)
        {
            for (int perception = 1; perception <= 6; perception++)
            {
                data.Add(dexterity, perception, FireMode.Snap);
                data.Add(dexterity, perception, FireMode.Aimed);
            }
        }

        return data;
    }

    /// <summary>
    /// À 20 cases en ligne droite, exposition complète sur carte ouverte : chance = 36 + 8 × Dex + M − (9 − Per)/2 × 10,
    /// entier exact (5 × (9 − Per)) ; à 10 cases, aucune perte : 36 + 8 × Dex + M. Coût du mode : 15 TU instantané, 24 visé.
    /// </summary>
    [Theory]
    [MemberData(nameof(EveryCharacteristic))]
    public void Chance_ForEveryDexterityPerceptionAndMode_IsTheTableFormula(int dexterity, int perception, FireMode mode)
    {
        int modifier = mode == FireMode.Aimed ? 15 : 0;
        int atTwenty = Math.Clamp(36 + (8 * dexterity) + modifier - (5 * (9 - perception)), 0, 100);
        int atTen = 36 + (8 * dexterity) + modifier;

        ShotPreview far = Preview(Duel(20, 0, dexterity, perception), mode);
        Assert.True(far.Valid, far.Message);
        Assert.Equal(18, far.Plan!.ExposedPoints);
        Assert.Equal(400L, far.Plan.DistanceSquaredCells);
        Assert.Equal(atTwenty, far.Plan.Chance);
        Assert.Equal(ChanceOracle.Experimental(dexterity, perception, mode, 400, 18), far.Plan.Chance);
        Assert.Equal(mode == FireMode.Aimed ? 24 : 15, far.Plan.TotalTu);
        Assert.Equal(mode, far.Plan.Mode);

        ShotPreview near = Preview(Duel(10, 0, dexterity, perception), mode);
        Assert.Equal(atTen, near.Plan!.Chance);
    }

    // ------------------------------------------------------------------------------------------------
    // Distance horizontale, portée maximale incluse, diagonales exactes
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Soldat Dex 3, Per 3, tir visé (75, pente 3) : distances orthogonales et diagonales, exposition complète. Au-delà de
    /// 25 cases (n &gt; 625), refus « hors de portée », sans planification.
    /// </summary>
    [Theory]
    [InlineData(10, 0, 75)] // d = 10 : aucune perte.
    [InlineData(10, 1, 75)] // d = √101 ≈ 10,050 : 75 − 0,150 = 74,85 → 75.
    [InlineData(11, 0, 72)] // 75 − 3 = 72.
    [InlineData(7, 8, 73)] // d = √113 ≈ 10,630 : 73,11 → 73.
    [InlineData(12, 12, 54)] // d = √288 ≈ 16,971 : 75 − 20,912 = 54,09 → 54.
    [InlineData(20, 0, 45)] // 75 − 30.
    [InlineData(17, 18, 31)] // d = √613 ≈ 24,759 : 75 − 44,277 = 30,72 → 31.
    [InlineData(25, 0, 30)] // d = 25, portée maximale incluse : 75 − 45 = 30.
    [InlineData(15, 20, 30)] // d = √625 = 25 exactement, en diagonale : incluse.
    [InlineData(24, 7, 30)] // d = √625 = 25 exactement : incluse.
    [InlineData(25, 1, -1)] // d = √626 > 25 : hors de portée.
    [InlineData(18, 18, -1)] // d = √648 ≈ 25,46 > 25 : hors de portée.
    public void Distance_IsExactBetweenReferenceCells_AndTheMaximumRangeIsIncluded(int dx, int dy, int expected)
    {
        ShotPreview preview = Preview(Duel(dx, dy), FireMode.Aimed);
        if (expected < 0)
        {
            Assert.Equal(ShotRefusal.OutOfRange, preview.ShotRefusal);
            Assert.Null(preview.Plan);
            return;
        }

        Assert.True(preview.Valid, preview.Message);
        Assert.Equal((long)((dx * dx) + (dy * dy)), preview.Plan!.DistanceSquaredCells);
        Assert.Equal(expected, preview.Plan.Chance);
        Assert.Equal(ChanceOracle.Experimental(3, 3, FireMode.Aimed, (dx * dx) + (dy * dy), 18), preview.Plan.Chance);
    }

    /// <summary>
    /// Ancrage par la tête (M8-C05) : la distance d'une cible couchée se mesure à la case de sa tête. H1 couché, face à
    /// l'est, tête à 25 cases et corps vers l'ouest (pieds à environ 24 cases) : à portée. Face à l'ouest, tête à 26 cases et
    /// pieds vers l'est, plus loin encore : hors de portée. Et tête à 26 cases, face à l'est, pieds vers l'ouest dans la
    /// 25e case : toujours hors de portée, puisque seule la tête compte.
    /// </summary>
    [Fact]
    public void ProneTarget_DistanceIsMeasuredAtTheHeadCell()
    {
        BattleState Prone(int dx, Direction facing) => Start(Scenario(
            Open(30, 5),
            [
                Fighter("P1", Side.Player, 1, 2, Direction.E),
                Fighter("H1", Side.Hostile, 1 + dx, 2, facing, Posture.Prone, tu: 0),
            ],
            [Declare(Side.Player, "H1")]));

        ShotPreview atRange = Preview(Prone(25, Direction.E), FireMode.Snap);
        Assert.True(atRange.Valid, atRange.Message);
        Assert.Equal(625L, atRange.Plan!.DistanceSquaredCells);
        Assert.Equal(ShotRefusal.OutOfRange, Preview(Prone(26, Direction.E), FireMode.Snap).ShotRefusal);
        Assert.Equal(ShotRefusal.OutOfRange, Preview(Prone(26, Direction.W), FireMode.Snap).ShotRefusal);
    }

    /// <summary>
    /// Tireur couché : la distance part de la case de sa tête. P1 couché face à l'est en (1,2), corps vers l'ouest dans la
    /// case (0,2) ; H1 à 25 cases de la tête : à portée, distance 625.
    /// </summary>
    [Fact]
    public void ProneShooter_DistanceIsMeasuredFromItsHeadCell()
    {
        BattleState state = Start(Scenario(
            Open(30, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, Posture.Prone), Fighter("H1", Side.Hostile, 26, 2, Direction.W, tu: 0)],
            [Declare(Side.Player, "H1")]));
        ShotPreview preview = Preview(state, FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(625L, preview.Plan!.DistanceSquaredCells);
    }

    // ------------------------------------------------------------------------------------------------
    // Frontières exactes de l'arrondi unique
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Moitiés exactes et voisins irrationnels, exposition complète, de bout en bout par l'aperçu.
    /// </summary>
    [Theory]
    [InlineData(3, 2, FireMode.Snap, 11, 0, 57)] // 60 − 3,5 × 1 = 56,5 → 57 (arrondir la perte d'abord donnerait 56).
    [InlineData(3, 4, FireMode.Aimed, 11, 0, 73)] // 75 − 2,5 = 72,5 → 73.
    [InlineData(3, 6, FireMode.Snap, 11, 0, 59)] // 60 − 1,5 = 58,5 → 59.
    [InlineData(3, 2, FireMode.Snap, 13, 0, 50)] // 60 − 3,5 × 3 = 49,5 → 50.
    [InlineData(3, 2, FireMode.Aimed, 15, 0, 58)] // 75 − 3,5 × 5 = 57,5 → 58.
    [InlineData(1, 1, FireMode.Snap, 18, 9, 4)] // 44 − 4 × (√405 − 10) ≈ 3,50155 → 4.
    [InlineData(1, 1, FireMode.Aimed, 18, 9, 19)] // 59 − 40,4984 ≈ 18,50155 → 19.
    [InlineData(2, 1, FireMode.Snap, 18, 9, 12)] // 52 − 40,4984 ≈ 11,50155 → 12.
    [InlineData(1, 4, FireMode.Snap, 17, 13, 15)] // 44 − 2,5 × (√458 − 10) ≈ 15,49766 → 15.
    [InlineData(1, 4, FireMode.Aimed, 17, 13, 30)] // 59 − 28,50234 ≈ 30,49766 → 30.
    [InlineData(2, 4, FireMode.Snap, 17, 13, 23)] // 52 − 28,50234 ≈ 23,49766 → 23.
    public void Rounding_IsSingle_HalfUp_AndExactNearTheHalf(int dexterity, int perception, FireMode mode, int dx, int dy, int expected)
    {
        ShotPreview preview = Preview(Duel(dx, dy, dexterity, perception), mode);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(18, preview.Plan!.ExposedPoints);
        Assert.Equal(expected, preview.Plan.Chance);
        Assert.Equal(ChanceOracle.Experimental(dexterity, perception, mode, (dx * dx) + (dy * dy), 18), preview.Plan.Chance);
    }

    /// <summary>
    /// Arithmétique exacte du moteur contre l'oracle, sur toutes les distances réalisables jusqu'à 25 cases, pour les six
    /// précisions de base, les deux modes, les six pentes et plusieurs expositions. Contrôle large du calcul exact (aucun
    /// attendu n'est tiré du moteur).
    /// </summary>
    [Fact]
    public void ExactChance_AgreesWithTheOracle_OnEveryReachableDistance()
    {
        var distances = new SortedSet<long>();
        for (int a = 0; a <= 25; a++)
        {
            for (int b = 0; b <= 25; b++)
            {
                if ((a * a) + (b * b) <= 625)
                {
                    distances.Add((a * a) + (b * b));
                }
            }
        }

        var mismatches = new List<string>();
        foreach (int baseAccuracy in new[] { 44, 52, 60, 68, 76, 84 })
        {
            foreach (int modifier in new[] { 0, 15 })
            {
                foreach (int halves in new[] { 3, 4, 5, 6, 7, 8 })
                {
                    foreach (int exposed in new[] { 0, 1, 5, 9, 12, 17, 18 })
                    {
                        foreach (long n in distances)
                        {
                            int engine = HitChance.Chance(baseAccuracy, modifier, halves, 10, n, exposed);
                            int oracle = ChanceOracle.Expected(baseAccuracy, modifier, halves, 10, n, exposed);
                            if (engine != oracle)
                            {
                                mismatches.Add($"B={baseAccuracy} M={modifier} h={halves} k={exposed} n={n} : moteur {engine}, oracle {oracle}");
                            }
                        }
                    }
                }
            }
        }

        Assert.True(mismatches.Count == 0, string.Join("\n", mismatches.Take(20)));
    }

    // ------------------------------------------------------------------------------------------------
    // Chances de 0 et de 100 % : aucune borne de 5 ou 95 %, aucun refus pour chance nulle
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Dex 1, Per 1, tir instantané à 25 cases : 44 − 4 × 15 = −16, bornée à 0 ; le tir est accepté (une chance nulle n'est
    /// pas un refus) et le tirage 1, le plus favorable, manque. Une cartouche est consommée.
    /// </summary>
    [Fact]
    public void ZeroChance_IsNotARefusal_AndNeverHits()
    {
        BattleState state = Scripted(Duel(25, 0, dexterity: 1, perception: 1), 1);
        ShotPreview preview = Preview(state, FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(0, preview.Plan!.Chance);
        ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Snap);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal(1, shot.Roll);
        Assert.False(shot.Hit);
        Assert.Null(shot.Intensity);
        Assert.Equal(1, Draws(shot.State));
        Assert.Equal(9, Own(shot.State, "P1").Combat!.LoadedRounds);
    }

    /// <summary>
    /// Tables configurables : précision de base 85 pour la Dextérité 6, tir visé à 10 cases : 85 + 15 = 100 exactement ; le
    /// tirage 100, le moins favorable, touche. Précision 90 : 105, bornée à 100 (et non 95).
    /// </summary>
    [Theory]
    [InlineData(85)]
    [InlineData(90)]
    public void HundredChance_IsNotCappedAt95_AndTheWorstRollHits(int sixthBase)
    {
        var tables = new CombatTables(new ValueList<int>([44, 52, 60, 68, 76, sixthBase]), new ValueList<int>([8, 7, 6, 5, 4, 3]));
        BattleState state = Scripted(Duel(10, 0, dexterity: 6, tables: tables), 100, 100);
        ShotPreview preview = Preview(state, FireMode.Aimed);
        Assert.Equal(100, preview.Plan!.Chance);
        ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(shot.Hit);
        Assert.Equal(100, shot.Intensity);
        Assert.Equal(12, shot.Damage);
    }

    /// <summary>
    /// Les tables sont lues par l'aperçu : une table de pente modifiée change la chance (Per 3 : pente 10 demi-points, soit
    /// 5 points par case) : 75 − 5 × 10 = 25 à 20 cases.
    /// </summary>
    [Fact]
    public void ConfiguredTables_AreTheOnesApplied()
    {
        var tables = new CombatTables(new ValueList<int>([44, 52, 60, 68, 76, 84]), new ValueList<int>([8, 7, 10, 5, 4, 3]));
        Assert.Equal(25, Preview(Duel(20, 0, tables: tables), FireMode.Aimed).Plan!.Chance);
    }

    // ------------------------------------------------------------------------------------------------
    // La chance affichée est celle de la résolution
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Pour plusieurs tireurs et distances, le tirage égal à la chance affichée touche et le tirage suivant manque : la
    /// résolution compare le tirage à la chance de l'aperçu, ni plus ni moins (M8-C05, M8-C07).
    /// </summary>
    [Theory]
    [InlineData(3, 3, FireMode.Aimed, 7, 8)]
    [InlineData(3, 2, FireMode.Snap, 11, 0)]
    [InlineData(1, 1, FireMode.Aimed, 18, 9)]
    [InlineData(6, 6, FireMode.Snap, 4, 3)]
    [InlineData(2, 5, FireMode.Aimed, 17, 18)]
    public void DisplayedChance_IsTheResolvedChance(int dexterity, int perception, FireMode mode, int dx, int dy)
    {
        BattleState state = Duel(dx, dy, dexterity, perception);
        int chance = Preview(state, mode).Plan!.Chance;
        Assert.Equal(ChanceOracle.Experimental(dexterity, perception, mode, (dx * dx) + (dy * dy), 18), chance);

        ShotResult atChance = BattleRules.OrderShot(Scripted(state, chance, 100), Id("P1"), Id("H1"), mode);
        Assert.Equal(chance, atChance.Chance);
        Assert.True(atChance.Hit, atChance.Message);
        Assert.Equal(2, Draws(atChance.State));

        ShotResult above = BattleRules.OrderShot(Scripted(state, chance + 1), Id("P1"), Id("H1"), mode);
        Assert.False(above.Hit, above.Message);
        Assert.Equal(1, Draws(above.State));
    }

    // ------------------------------------------------------------------------------------------------
    // La Perception n'a aucun effet sur la vision (M8-I05)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Test jumeau : sur la carte de la touche 0, mêmes unités, Perception 1 ou 6 pour tous les combattants ; les vues des
    /// trois camps sont identiques.
    /// </summary>
    [Fact]
    public void Perception_HasNoEffectOnVision()
    {
        BattleState With(int perception) => Start(Scenario(
            ObservationScenario.Map(),
            [
                Fighter("P1", Side.Player, 1, 1, Direction.E, perception: perception),
                Fighter("P3", Side.Player, 2, 5, Direction.E, perception: perception),
                Fighter("P4", Side.Player, 1, 7, Direction.E, Posture.Kneeling, perception: perception),
                Fighter("H1", Side.Hostile, 12, 4, Direction.W, perception: perception),
                Fighter("H3", Side.Hostile, 12, 7, Direction.W, perception: perception),
                Fighter("H4", Side.Hostile, 14, 3, Direction.W, Posture.Prone, perception: perception),
            ]));
        BattleState low = With(1);
        BattleState high = With(6);
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.Equal(ObservationKit.Known(low.ViewOf(side)), ObservationKit.Known(high.ViewOf(side)));
        }

        Assert.NotEqual(string.Empty, ObservationKit.Known(low.ViewOf(Side.Hostile)));
    }
}
