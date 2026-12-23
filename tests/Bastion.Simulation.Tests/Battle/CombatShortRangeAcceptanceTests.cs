using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants du profil de précision de courte portée (<c>MEC-0008</c>, M8-C15, paramètres de la
/// section 15, critères « T1b » de la section 17 ; RA-A1 à RA-A4) : modificateur aux points, entre eux, avant le premier et
/// au-delà du dernier, distances irrationnelles comprises ; borne à 100 avant l'exposition ; arrondi unique ; profil vide ;
/// refus des profils mal formés ; chance affichée égale à la chance résolue. Attendus écrits à la main d'après la fiche et
/// contrôlés par <see cref="ChanceOracle"/> ; aucun n'est produit par le moteur.
/// </summary>
public class CombatShortRangeAcceptanceTests
{
    /// <summary>
    /// P1 en (1,1), face à l'est, H1 à (1 + dx, 1 + dy), déclaré connu du Joueur, sans TU, sur une carte de 30 × 8 cases.
    /// <paramref name="blockHeight"/> : bloc sur la case qui précède H1 en ligne droite, pour une exposition partielle.
    /// </summary>
    private static BattleState Duel(
        int dx, int dy, int dexterity = 3, int perception = 3, int? blockHeight = null, UnitProfile? profile = null, int hostileHitPoints = 30)
    {
        var builder = new TacticalMapBuilder(30, 8, 1500m);
        if (blockHeight is int height)
        {
            builder.Block(At(dx, 1), height);
        }

        return Start(Scenario(
            builder.Build(),
            [
                Fighter("P1", Side.Player, 1, 1, Direction.E, dexterity: dexterity, perception: perception, profile: profile),
                Fighter("H1", Side.Hostile, 1 + dx, 1 + dy, Direction.W, hitPoints: hostileHitPoints, tu: 0),
            ],
            [Declare(Side.Player, "H1")]));
    }

    private static ShotPreview Preview(BattleState state, FireMode mode)
    {
        ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);
        Assert.True(preview.Valid, preview.Message);
        return preview;
    }

    /// <summary>Fantassin dont les deux modes du fusil portent le profil donné.</summary>
    private static UnitProfile WithProfile(params (int Distance, int Modifier)[] points)
    {
        DistancePoint[] profile = [.. points.Select(point => new DistancePoint(point.Distance, point.Modifier))];
        return WithProfiles(profile, profile);
    }

    private static UnitProfile WithProfiles(DistancePoint[] snap, DistancePoint[] aimed)
    {
        Weapon rifle = Weapon.ServiceRifle;
        return Infantry with
        {
            Combat = new CombatProfile(30, rifle with
            {
                Snap = rifle.Snap with { DistanceProfile = snap },
                Aimed = rifle.Aimed with { DistanceProfile = aimed },
            }),
        };
    }

    // ------------------------------------------------------------------------------------------------
    // Prémisse : l'oracle reproduit des exemples calculés à la main
    // ------------------------------------------------------------------------------------------------

    /// <summary>Précision de base + mode + profil − perte, bornée à 100, puis × k/18, avec le profil visé (3 ; + 25), (6 ; 0).</summary>
    [Theory]
    [InlineData(60, 15, 9L, 18, 100)] // 75 + 25 = 100.
    [InlineData(60, 15, 1L, 18, 100)] // En deçà du premier point : + 25.
    [InlineData(60, 15, 16L, 18, 92)] // 75 + 25 × 2/3 = 91,67 → 92.
    [InlineData(60, 15, 10L, 18, 99)] // d = √10 ≈ 3,1623 : 75 + 23,65 = 98,65 → 99.
    [InlineData(60, 15, 36L, 18, 75)] // Dernier point : 0.
    [InlineData(60, 15, 144L, 18, 69)] // 75 − 3 × 2 = 69.
    [InlineData(84, 15, 9L, 18, 100)] // 124 → 100.
    [InlineData(84, 15, 9L, 15, 83)] // 100 × 15/18 = 83,33 → 83 (124 × 15/18 = 103 donnerait 100).
    [InlineData(84, 15, 9L, 17, 94)] // 100 × 17/18 = 94,44 → 94.
    [InlineData(60, 15, 25L, 9, 42)] // (75 + 8,33) × 1/2 = 41,67 → 42.
    [InlineData(60, 15, 9L, 0, 0)] // Exposition nulle.
    public void ChanceOracle_ReproducesTheHandComputedProfileExamples(int baseAccuracy, int modifier, long n, int exposed, int expected) =>
        Assert.Equal(expected, ChanceOracle.Expected(baseAccuracy, modifier, 6, 10, n, exposed, [(3, 25), (6, 0)]));

    // ------------------------------------------------------------------------------------------------
    // Tableau de la section 15
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Lignes à 18/18 du tableau de la section 15, Perception 3 : instantané et visé de la Dextérité 3, visé de la
    /// Dextérité 2, à 1, 2 et 3 cases (« 1 à 3 »), 4, 5, 6, 8 et 10 (« 6 à 10 »), 12, 15, 20 et 25 cases.
    /// </summary>
    [Theory]
    [InlineData(3, FireMode.Snap, new[] { 75, 75, 75, 70, 65, 60, 60, 60, 54, 45, 30, 15 })]
    [InlineData(3, FireMode.Aimed, new[] { 100, 100, 100, 92, 83, 75, 75, 75, 69, 60, 45, 30 })]
    [InlineData(2, FireMode.Aimed, new[] { 92, 92, 92, 84, 75, 67, 67, 67, 61, 52, 37, 22 })]
    public void SectionFifteenTable_AtFullExposure(int dexterity, FireMode mode, int[] expected)
    {
        int[] distances = [1, 2, 3, 4, 5, 6, 8, 10, 12, 15, 20, 25];
        for (int index = 0; index < distances.Length; index++)
        {
            int distance = distances[index];
            ShotPlan plan = Preview(Duel(distance, 0, dexterity), mode).Plan!;
            Assert.Equal(18, plan.ExposedPoints);
            Assert.True(expected[index] == plan.Chance, $"{distance} cases : attendu {expected[index]}, moteur {plan.Chance}.");
            Assert.Equal(expected[index], ChanceOracle.Experimental(dexterity, 3, mode, (long)distance * distance, 18));
        }
    }

    /// <summary>
    /// Ligne à 9/18 du tableau (Dextérité 3, visé), de bout en bout : un bloc de 1 000 mm devant H1 debout cache les trois
    /// tranches basses. La ligne vers la tranche à 750 mm, au bord du bloc côté H1, passe sous 1 000 mm
    /// (1 650 − 900 (d − 0,5)/d, au plus 975 mm à 2 cases) ; celle vers 1 050 mm passe au-dessus. À 1 case, il n'y a pas de
    /// place pour un bloc : exposition imposée au calcul.
    /// </summary>
    [Theory]
    [InlineData(1, 50)]
    [InlineData(2, 50)]
    [InlineData(3, 50)]
    [InlineData(4, 46)]
    [InlineData(5, 42)]
    [InlineData(6, 38)]
    [InlineData(10, 38)]
    [InlineData(12, 35)]
    [InlineData(15, 30)]
    [InlineData(20, 23)]
    [InlineData(25, 15)]
    public void SectionFifteenTable_AtHalfExposure(int distance, int expected)
    {
        Assert.Equal(expected, ChanceOracle.Experimental(3, 3, FireMode.Aimed, (long)distance * distance, 9));
        if (distance == 1)
        {
            Assert.Equal(expected, HitChance.Chance(60, 15, 6, 10, 1, 9, Weapon.ServiceRifle.Aimed.DistanceProfile));
            return;
        }

        ShotPlan plan = Preview(Duel(distance, 0, blockHeight: 1000), FireMode.Aimed).Plan!;
        Assert.Equal(9, plan.ExposedPoints);
        Assert.Equal(expected, plan.Chance);
    }

    /// <summary>
    /// Distances diagonales, irrationnelles, entre les deux points du profil et de part et d'autre : visé 75 + 25 (6 − d)/3,
    /// instantané 60 + 5 (6 − d), Dextérité 3.
    /// </summary>
    [Theory]
    [InlineData(1, 1, 100, 75)] // √2 et √5, √8 : en deçà du premier point.
    [InlineData(2, 1, 100, 75)]
    [InlineData(2, 2, 100, 75)]
    [InlineData(3, 1, 99, 74)] // √10 ≈ 3,1623 : 98,65 ; 74,19.
    [InlineData(3, 2, 95, 72)] // √13 ≈ 3,6056 : 94,95 ; 71,97.
    [InlineData(4, 1, 91, 69)] // √17 ≈ 4,1231 : 90,64 ; 69,38.
    [InlineData(3, 3, 90, 69)] // √18 ≈ 4,2426 : 89,64 ; 68,79.
    [InlineData(4, 2, 88, 68)] // √20 ≈ 4,4721 : 87,73 ; 67,64.
    [InlineData(4, 3, 83, 65)] // √25 = 5 exactement : 83,33 ; 65.
    [InlineData(5, 1, 83, 65)] // √26 ≈ 5,0990 : 82,508 ; 64,505 (juste au-dessus des deux moitiés).
    [InlineData(5, 2, 80, 63)] // √29 ≈ 5,3852 : 80,12 ; 63,07.
    [InlineData(4, 4, 78, 62)] // √32 ≈ 5,6569 : 77,86 ; 61,72.
    [InlineData(5, 3, 76, 61)] // √34 ≈ 5,8310 : 76,41 ; 60,85.
    [InlineData(6, 1, 75, 60)] // √37 ≈ 6,0828 : au-delà du dernier point.
    public void DiagonalDistances_AreInterpolatedExactly(int dx, int dy, int aimed, int snap)
    {
        long n = (dx * dx) + (dy * dy);
        BattleState state = Duel(dx, dy);
        foreach ((FireMode mode, int expected) in new[] { (FireMode.Aimed, aimed), (FireMode.Snap, snap) })
        {
            ShotPlan plan = Preview(state, mode).Plan!;
            Assert.Equal(18, plan.ExposedPoints);
            Assert.Equal(n, plan.DistanceSquaredCells);
            Assert.Equal(expected, ChanceOracle.Experimental(3, 3, mode, n, 18));
            Assert.Equal(expected, plan.Chance);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Borne à 100 avant l'exposition (RA-A3)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Dextérité 6, visé à 3 cases, précision brute 84 + 15 + 25 = 124 : 100 % à 18/18, où le tirage 100 touche ; derrière un
    /// bloc de 500 mm, qui ne cache que la tranche basse, 15/18 : 100 × 15/18 = 83,33 → 83 %, où 83 touche et 84 manque.
    /// </summary>
    [Fact]
    public void RawPrecisionAboveHundred_DoesNotCompensateAPartialExposure()
    {
        BattleState open = Duel(3, 0, dexterity: 6);
        Assert.Equal(100, Preview(open, FireMode.Aimed).Plan!.Chance);
        Assert.True(BattleRules.OrderShot(Scripted(open, 100, 50), Id("P1"), Id("H1"), FireMode.Aimed).Hit);

        BattleState covered = Duel(3, 0, dexterity: 6, blockHeight: 500);
        ShotPlan plan = Preview(covered, FireMode.Aimed).Plan!;
        Assert.Equal(15, plan.ExposedPoints);
        Assert.Equal(83, plan.Chance);
        Assert.True(BattleRules.OrderShot(Scripted(covered, 83, 50), Id("P1"), Id("H1"), FireMode.Aimed).Hit);
        Assert.False(BattleRules.OrderShot(Scripted(covered, 84), Id("P1"), Id("H1"), FireMode.Aimed).Hit);
    }

    /// <summary>
    /// Conditions de 100 % (section 15) : visé, 18/18, jusqu'à 3,06 cases à la Dextérité 3, 4,02 à 4, 4,98 à 5, 5,94 à 6.
    /// Pour chaque Dextérité, la dernière distance réalisable sous la limite et la première au-delà. À 17/18, jamais plus de
    /// 94 %. Jamais 100 % aux Dextérités 1 et 2, ni en instantané (maximum 99 % à la Dextérité 6).
    /// </summary>
    [Fact]
    public void HundredPercent_RequiresAimedFullExposureAndTheDocumentedDistances()
    {
        foreach ((int dexterity, long last, long next) in new[] { (3, 9L, 10L), (4, 16L, 17L), (5, 20L, 25L), (6, 34L, 36L) })
        {
            Assert.Equal(100, Engine(dexterity, FireMode.Aimed, last, 18));
            Assert.Equal(99, Engine(dexterity, FireMode.Aimed, next, 18));
            Assert.Equal(94, Engine(dexterity, FireMode.Aimed, last, 17));
        }

        for (long n = 1; n <= 625; n++)
        {
            Assert.True(Engine(1, FireMode.Aimed, n, 18) < 100);
            Assert.True(Engine(2, FireMode.Aimed, n, 18) <= 92);
            Assert.True(Engine(6, FireMode.Snap, n, 18) <= 99);
        }

        Assert.Equal(99, Engine(6, FireMode.Snap, 9, 18));

        static int Engine(int dexterity, FireMode mode, long n, int exposed) =>
            HitChance.Chance(
                36 + (8 * dexterity), mode == FireMode.Aimed ? 15 : 0, 6, 10, n, exposed, Weapon.ServiceRifle.ModeOf(mode).DistanceProfile);
    }

    // ------------------------------------------------------------------------------------------------
    // Formes de profil : arithmétique exacte, malus de distance minimale, profil vide
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Calcul exact du moteur contre l'oracle, sur toutes les distances réalisables jusqu'à 25 cases, toutes les expositions
    /// de 0 à 18 et des profils variés : ceux du fusil, un malus de distance minimale, un profil non monotone à quatre points,
    /// un premier point à 0, un dernier point à la portée efficace, un point unique, un profil vide.
    /// </summary>
    [Fact]
    public void ExactChance_WithProfiles_AgreesWithTheOracle()
    {
        (int Distance, int Modifier)[][] profiles =
        [
            [],
            [(0, 0)],
            [(3, 25), (6, 0)],
            [(3, 15), (6, 0)],
            [(1, -40), (4, 0)],
            [(0, -90), (2, 13), (7, 31), (10, 0)],
            [(2, 7), (9, 0)],
        ];
        long[] distances = [.. Enumerable.Range(0, 26).SelectMany(a => Enumerable.Range(0, 26).Select(b => (long)((a * a) + (b * b))))
            .Where(n => n <= 625).Distinct().Order()];
        var mismatches = new List<string>();
        foreach ((int Distance, int Modifier)[] profile in profiles)
        {
            DistancePoint[] points = [.. profile.Select(point => new DistancePoint(point.Distance, point.Modifier))];
            foreach (int precision in new[] { 44, 60, 75, 84, 99 })
            {
                foreach (int halves in new[] { 3, 6, 7 })
                {
                    for (int exposed = 0; exposed <= 18; exposed++)
                    {
                        foreach (long n in distances)
                        {
                            int engine = HitChance.Chance(precision, 0, halves, 10, n, exposed, points);
                            int oracle = ChanceOracle.Expected(precision, 0, halves, 10, n, exposed, profile);
                            if (engine != oracle)
                            {
                                mismatches.Add($"[{string.Join(" ", profile)}] P={precision} h={halves} k={exposed} n={n} : moteur {engine}, oracle {oracle}");
                            }
                        }
                    }
                }
            }
        }

        Assert.True(mismatches.Count == 0, string.Join("\n", mismatches.Take(20)));
    }

    /// <summary>
    /// Malus de distance minimale (1 ; − 30), (4 ; 0), instantané 60 : 30 % à 1 case, 40 à 2, 50 à 3, 60 à 4 ; à √2 cases,
    /// 60 − 30 + 10 (√2 − 1) = 34,14 → 34.
    /// </summary>
    [Theory]
    [InlineData(1, 0, 30)]
    [InlineData(1, 1, 34)]
    [InlineData(2, 0, 40)]
    [InlineData(3, 0, 50)]
    [InlineData(4, 0, 60)]
    [InlineData(5, 0, 60)]
    public void ANegativeModifier_IsAMinimumRangePenalty(int dx, int dy, int expected) =>
        Assert.Equal(expected, Preview(Duel(dx, dy, profile: WithProfile((1, -30), (4, 0))), FireMode.Snap).Plan!.Chance);

    /// <summary>
    /// Profil vide : aucun modificateur, à toute distance ; et le profil du fusil ne change rien à partir de 6 cases (« chances
    /// inchangées à partir de 6 cases »), mais change la chance à 5 cases.
    /// </summary>
    [Fact]
    public void AnEmptyProfile_IsNeutral_AndTheRifleProfileChangesNothingFromSixCells()
    {
        UnitProfile bare = WithProfile();
        foreach (FireMode mode in Enum.GetValues<FireMode>())
        {
            int flat = mode == FireMode.Aimed ? 75 : 60;
            for (int distance = 1; distance <= 25; distance++)
            {
                ShotPlan without = Preview(Duel(distance, 0, profile: bare), mode).Plan!;
                Assert.Equal(flat - (3 * Math.Max(0, distance - 10)), without.Chance);
                Assert.Equal("0", without.ProfileModifierText);
                int with = Preview(Duel(distance, 0), mode).Plan!.Chance;
                Assert.Equal(distance >= 6, with == without.Chance);
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Validation des profils
    // ------------------------------------------------------------------------------------------------

    public static TheoryData<string, int[], bool> Profiles() => new()
    {
        { "vide", [], true },
        { "fusil", [3, 25, 6, 0], true },
        { "dernier point à la portée efficace", [3, 25, 10, 0], true },
        { "malus puis plage favorable", [1, -30, 3, 10, 5, 0], true },
        { "point unique nul", [4, 0], true },
        { "distances égales", [3, 25, 3, 0], false },
        { "distances décroissantes", [6, 25, 3, 0], false },
        { "décroissance au milieu", [1, 5, 5, 10, 4, 3, 6, 0], false },
        { "dernier modificateur positif", [3, 25, 6, 1], false },
        { "dernier modificateur négatif", [3, 25, 6, -1], false },
        { "point unique non nul", [3, 25], false },
        { "dernier point au-delà de la portée efficace", [3, 25, 11, 0], false },
        { "distance négative", [-1, 25, 6, 0], false },
    };

    /// <summary>
    /// Profil mal formé, dans l'un ou l'autre mode : scénario refusé à la création (données de combat invalides), unité
    /// nommée ; profil bien formé : accepté.
    /// </summary>
    [Theory]
    [MemberData(nameof(Profiles))]
    public void MalformedProfiles_AreRefusedAtCreation(string label, int[] flat, bool valid)
    {
        DistancePoint[] points = [.. flat.Chunk(2).Select(pair => new DistancePoint(pair[0], pair[1]))];
        foreach (UnitProfile profile in new[] { WithProfiles(points, []), WithProfiles([], points) })
        {
            BattleCreation creation = BattleRules.Create(Scenario(
                Open(12, 5), [Fighter("P1", Side.Player, 1, 2, Direction.E, profile: profile), Fighter("H1", Side.Hostile, 9, 2, Direction.W)]));
            Assert.True(valid == creation.Succeeded, $"{label} : {BattleTestData.Describe(creation.Errors)}");
            if (!valid)
            {
                BattleSetupError error = Assert.Single(creation.Errors);
                Assert.Equal(BattleSetupErrorCode.InvalidCombatData, error.Code);
                Assert.Equal([Id("P1")], error.Units);
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Aperçu, résolution, tireur Hostile, déterminisme
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// L'aperçu affiche le modificateur de profil (section 17), et la chance affichée est celle de la résolution, à
    /// exposition complète et partielle : le tirage égal à la chance touche, le suivant manque.
    /// </summary>
    [Theory]
    [InlineData(3, 0, FireMode.Aimed, null, "+25")]
    [InlineData(2, 1, FireMode.Snap, null, "+15")]
    [InlineData(4, 0, FireMode.Aimed, null, "+16,7")] // 25 × 2/3 = 16,67.
    [InlineData(4, 0, FireMode.Snap, null, "+10")]
    [InlineData(5, 0, FireMode.Aimed, 1000, "+8,3")] // 25/3 = 8,33.
    [InlineData(4, 1, FireMode.Snap, null, "+9,4")] // 5 × (6 − √17) = 9,38.
    [InlineData(6, 0, FireMode.Aimed, null, "0")]
    [InlineData(12, 0, FireMode.Snap, null, "0")]
    public void ThePreviewShowsTheProfileModifier_AndItsChanceIsTheResolvedOne(int dx, int dy, FireMode mode, int? blockHeight, string modifier)
    {
        BattleState state = Duel(dx, dy, blockHeight: blockHeight);
        ShotPreview preview = Preview(state, mode);
        Assert.Equal(modifier, preview.Plan!.ProfileModifierText);
        if (modifier != "0")
        {
            Assert.Contains(modifier, preview.Message, StringComparison.Ordinal);
        }

        int chance = preview.Plan.Chance;
        Assert.Equal(ChanceOracle.Experimental(3, 3, mode, (dx * dx) + (dy * dy), preview.Plan.ExposedPoints), chance);
        ShotResult hit = BattleRules.OrderShot(Scripted(state, chance, 50), Id("P1"), Id("H1"), mode);
        Assert.Equal((chance, true), (hit.Chance, hit.Hit));
        if (chance < 100)
        {
            Assert.False(BattleRules.OrderShot(Scripted(state, chance + 1), Id("P1"), Id("H1"), mode).Hit);
        }
    }

    /// <summary>
    /// Le profil vaut pour les deux camps : H1, Dextérité 2, tire en visé sur P1 à 3 cases (92 %) puis à 5 cases (75 %) : le
    /// tirage égal à la chance touche, le suivant manque.
    /// </summary>
    [Theory]
    [InlineData(3, 92)]
    [InlineData(5, 75)]
    public void TheProfile_AppliesToHostileShots(int distance, int chance)
    {
        BattleState state = Start(Open(12, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E, tu: 0),
            Fighter("H1", Side.Hostile, 1 + distance, 2, Direction.W, dexterity: 2, tu: 39),
        ]);
        Assert.True(Assert.Single(BattleRules.EndPlayerPhase(Scripted(state, chance, 50)).Shots).Hit);
        Assert.False(Assert.Single(BattleRules.EndPlayerPhase(Scripted(state, chance + 1)).Shots).Hit);
    }

    /// <summary>Même graine, mêmes ordres à courte portée : mêmes comptes rendus et mêmes vues (M8-I03).</summary>
    [Fact]
    public void ShortRangeShots_AreDeterministic()
    {
        static string Play()
        {
            BattleState state = Duel(4, 1, hostileHitPoints: 30);
            var log = new List<string>();
            foreach (FireMode mode in new[] { FireMode.Aimed, FireMode.Snap, FireMode.Snap })
            {
                ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), mode);
                state = shot.State;
                log.Add($"{shot.Roll}/{shot.Intensity}/{shot.Damage} {shot.Message} {Views(state)}");
            }

            return string.Join("\n", log);
        }

        Assert.Equal(Play(), Play());
    }
}
