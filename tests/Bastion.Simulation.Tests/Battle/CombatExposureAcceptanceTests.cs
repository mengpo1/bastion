using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de l'exposition et de la géométrie du tir (<c>MEC-0008</c>, M8-C03, M8-C04, M8-C06,
/// M8-C07, M8-C12 ; mandat LOT-1W, §8 et §18) : placement des dix-huit points contre <see cref="ExposureOracle"/> (trois
/// postures, huit orientations, volumes décentrés), blocage contre l'oracle de ligne de vue de
/// <see cref="ObservationOracle"/> (obstacles, frôlement, jointures), exigences de M8-C04 (muret, tête qui dépasse),
/// expositions complète, partielle et nulle, distinction entre points visés (champ, rotation) et points d'exposition,
/// unités et corps sans effet sur le tir. Aucun attendu n'est calculé par <c>Exposure</c>, <c>ShotPlanning</c>,
/// <c>HitChance</c> ni par le noyau <c>SightGeometry</c>.
/// </summary>
public class CombatExposureAcceptanceTests(ITestOutputHelper output)
{
    private static ShotPreview Preview(BattleState state, string shooter = "P1", string target = "H1", FireMode mode = FireMode.Aimed) =>
        BattleRules.PreviewShot(state, Id(shooter), Id(target), mode);

    // ------------------------------------------------------------------------------------------------
    // Placement des dix-huit points
    // ------------------------------------------------------------------------------------------------

    public static TheoryData<Posture, Direction> PosturesAndOrientations()
    {
        var data = new TheoryData<Posture, Direction>();
        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            foreach (Direction orientation in Enum.GetValues<Direction>())
            {
                data.Add(posture, orientation);
            }
        }

        return data;
    }

    /// <summary>
    /// Les points du moteur sont exactement ceux de la lecture indépendante de M8-C04 : trois postures × huit orientations,
    /// couché décentré (ancré par la tête, centre du volume 750 mm derrière la case), plan couché à 350 mm (œil couché du
    /// fantassin), largeurs aux tiers. Valeurs attendues écrites à la main pour la cible debout face au nord en (5,5)
    /// (centre (7 500 ; 7 500)) : x ∈ {7 300 ; 7 500 ; 7 700}, z ∈ {150 ; 450 ; 750 ; 1 050 ; 1 350 ; 1 650}.
    /// </summary>
    [Theory]
    [MemberData(nameof(PosturesAndOrientations))]
    public void ExposurePoints_AreThoseOfTheIndependentReading(Posture posture, Direction orientation)
    {
        BattleUnitSetup setup = Fighter("H1", Side.Hostile, 5, 5, orientation, posture);
        var oracle = new ObservationOracle(Open(11, 11));
        List<string> expected = ExposureOracle.Points(oracle, ObservedUnit.From(setup), 350)
            .Select(point => ExposureOracle.Key(point.X, point.Y, point.Z))
            .Order(StringComparer.Ordinal)
            .ToList();
        List<string> engine = Exposure.Points(Unit(setup), 1500)
            .Select(point => ExposureOracle.Key(point.X, point.Y, point.Z))
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.Equal(18, engine.Distinct().Count());
        Assert.Equal(expected, engine);

        if (posture == Posture.Standing && orientation == Direction.N)
        {
            var hand = new List<string>();
            foreach (int z in new[] { 150, 450, 750, 1050, 1350, 1650 })
            {
                foreach (int x in new[] { 7300, 7500, 7700 })
                {
                    hand.Add(ExposureOracle.Key(x, 7500, z));
                }
            }

            Assert.Equal(hand.Order(StringComparer.Ordinal), engine);
        }

        if (posture == Posture.Prone && orientation == Direction.E)
        {
            // Couché face à l'est, tête en (5,5) : centre du volume en x = 7 500 − 750 = 6 750 ; tranches de 300 mm de
            // 5 850 à 7 650 (milieux 6 000, 6 300, …, 7 500) ; largeur sur l'axe nord-sud : y ∈ {7 300 ; 7 500 ; 7 700} ;
            // z = 350 (œil couché).
            var hand = new List<string>();
            foreach (int x in new[] { 6000, 6300, 6600, 6900, 7200, 7500 })
            {
                foreach (int y in new[] { 7300, 7500, 7700 })
                {
                    hand.Add(ExposureOracle.Key(x, y, 350));
                }
            }

            Assert.Equal(hand.Order(StringComparer.Ordinal), engine);
        }
    }

    /// <summary>
    /// Volume large de 2 400 × 600 mm (décalage latéral ±800 mm) et volume décentré vers l'avant : mêmes points que
    /// l'oracle dans les huit orientations.
    /// </summary>
    [Fact]
    public void ExposurePoints_OfWideAndOffsetBodies_MatchTheOracle()
    {
        UnitProfile wide = Infantry with { Standing = new PostureShape(new UnitBody(2400m, 600m, 1800m), 1650) };
        UnitProfile offset = Infantry with { Kneeling = new PostureShape(new UnitBody(600m, 900m, 1200m, 150m), 1050) };
        var oracle = new ObservationOracle(Open(11, 11));
        foreach (Direction orientation in Enum.GetValues<Direction>())
        {
            foreach (BattleUnitSetup setup in new[]
            {
                Fighter("H1", Side.Hostile, 5, 5, orientation, Posture.Standing, profile: wide),
                Fighter("H1", Side.Hostile, 5, 5, orientation, Posture.Kneeling, profile: offset),
            })
            {
                Assert.Equal(
                    ExposureOracle.Points(oracle, ObservedUnit.From(setup), 350).Select(p => ExposureOracle.Key(p.X, p.Y, p.Z)).Order(StringComparer.Ordinal),
                    Exposure.Points(Unit(setup), 1500).Select(p => ExposureOracle.Key(p.X, p.Y, p.Z)).Order(StringComparer.Ordinal));
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Exposition complète, partielle et nulle ; obstacles, frôlement, jointures
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Frôlement admis (M7-C05) : tireur debout (œil à 1 650 mm) en (1,2), cible à genou face à l'est en (6,2), à 7 500 mm ;
    /// bloc en (3,2), dont l'arête lointaine est à 3 750 mm du tireur. La ligne vers la tranche basse (z = 100) y passe à
    /// 1 650 − 1 550 × 3 750 / 7 500 = 875 mm. Bloc de 875 mm : la ligne frôle l'arête, les 18 points sont exposés ; bloc de
    /// 876 mm : les trois points de la tranche basse sont masqués, 15 points (la tranche suivante, z = 300, passe à 975 mm).
    /// </summary>
    [Theory]
    [InlineData(875, 18)]
    [InlineData(876, 15)]
    public void GrazingTheTopEdge_IsClear_OneMillimetreHigherIsBlocked(int blockHeight, int expected)
    {
        TacticalMap map = new TacticalMapBuilder(10, 5, 1500m).Block(At(3, 2), blockHeight).Build();
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 1, 2, Direction.E);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 6, 2, Direction.E, Posture.Kneeling, tu: 0);
        Assert.Equal(expected, ExposureOracle.Count(map, shooter, Direction.E, target));
        ShotPreview preview = Preview(Start(map, [shooter, target], Declare(Side.Player, "H1")));
        Assert.Equal(expected, preview.Plan!.ExposedPoints);
    }

    /// <summary>
    /// Exposition partielle et arrondi unique : tireur debout en (1,2), cible debout face à l'est en (12,2), à 11 cases ;
    /// bloc de 1 000 mm en (11,2), juste devant elle (arête lointaine à 15 750 mm). Les lignes vers les tranches
    /// z = 150, 450 et 750 y passent à 1 650 − (1 650 − z) × 15 750 / 16 500, soit 218, 504 et 791 mm, sous 1 000 : masquées ;
    /// z = 1 050 passe à 1 077 mm : dégagée. Exposition 9/18. Soldat Dex 3, Per 2, tir instantané :
    /// (60 − 3,5 × 1) × 9/18 = 28,25 → 28 ; arrondir d'abord la chance à pleine exposition (56,5 → 57) donnerait 28,5 → 29.
    /// </summary>
    [Fact]
    public void PartialExposure_ScalesTheChance_WithASingleRounding()
    {
        TacticalMap map = new TacticalMapBuilder(16, 5, 1500m).Block(At(11, 2), 1000).Build();
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 1, 2, Direction.E, perception: 2);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 12, 2, Direction.E, tu: 0);
        Assert.Equal(9, ExposureOracle.Count(map, shooter, Direction.E, target));
        BattleState state = Start(map, [shooter, target], Declare(Side.Player, "H1"));
        ShotPreview snap = Preview(state, mode: FireMode.Snap);
        Assert.True(snap.Valid, snap.Message);
        Assert.Equal(9, snap.Plan!.ExposedPoints);
        Assert.Equal(28, snap.Plan.Chance);
        Assert.Equal(ChanceOracle.Experimental(3, 2, FireMode.Snap, 121, 9), snap.Plan.Chance);

        // Tir visé : (75 − 3,5) × 9/18 = 35,75 → 36.
        Assert.Equal(36, Preview(state).Plan!.Chance);

        // La résolution emploie la même chance : tirage 28 touche, 29 manque.
        Assert.True(BattleRules.OrderShot(Scripted(state, 28, 50), Id("P1"), Id("H1"), FireMode.Snap).Hit);
        Assert.False(BattleRules.OrderShot(Scripted(state, 29), Id("P1"), Id("H1"), FireMode.Snap).Hit);
    }

    /// <summary>
    /// Jointure (M7-C05 (b)) : tireur en (2,2), cible en (5,5), face au sud-est (sa largeur est perpendiculaire à la
    /// ligne) ; blocs pleins en (4,3) et (3,4), qui ne se touchent qu'en un point, le coin (5 250 ; 5 250), exactement sur
    /// la ligne des centres. La colonne centrale des points passe par ce point de jonction : bloquée ; les colonnes
    /// latérales (±200 mm perpendiculairement) passent dans l'un ou l'autre bloc : bloquées. Exposition nulle : refus sans
    /// coût. Sans le bloc (3,4), la colonne centrale frôle le coin du bloc (4,3) et la colonne latérale du côté libéré
    /// passe dans la case (3,4) vide : 12 points exposés.
    /// </summary>
    [Fact]
    public void JointedBlocks_BlockTheLineThroughTheirJunction_ExposureZeroIsARefusal()
    {
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 2, 2, Direction.SE);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 5, 5, Direction.SE, tu: 0);

        TacticalMap jointed = new TacticalMapBuilder(8, 8, 1500m).Block(At(4, 3)).Block(At(3, 4)).Build();
        Assert.Equal(0, ExposureOracle.Count(jointed, shooter, Direction.SE, target));
        BattleState state = Start(jointed, [shooter, target], Declare(Side.Player, "H1"));
        ShotPreview preview = Preview(state);
        Assert.Equal(ShotRefusal.NoLineOfFire, preview.ShotRefusal);
        Assert.Equal(0, preview.Plan!.ExposedPoints);
        BattleState scripted = Scripted(state);
        ShotResult shot = BattleRules.OrderShot(scripted, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.Equal(ShotRefusal.NoLineOfFire, shot.ShotRefusal);
        Assert.Same(scripted, shot.State);

        TacticalMap single = new TacticalMapBuilder(8, 8, 1500m).Block(At(4, 3)).Build();
        int expected = ExposureOracle.Count(single, shooter, Direction.SE, target);
        Assert.Equal(12, expected);
        Assert.Equal(expected, Preview(Start(single, [shooter, target], Declare(Side.Player, "H1"))).Plan!.ExposedPoints);
    }

    /// <summary>
    /// Une connaissance ne donne pas de ligne de tir (M8-C03, CB6) : H1, déclaré connu, derrière un mur standard pleine
    /// hauteur, n'est pas exposé ; refus « aucune ligne de tir », sans coût.
    /// </summary>
    [Fact]
    public void Knowledge_DoesNotGiveALineOfFireThroughAWall()
    {
        var builder = new TacticalMapBuilder(10, 5, 1500m);
        for (int row = 0; row < 5; row++)
        {
            builder.AddWall(At(4, row), Direction.E, WallType.Standard);
        }

        TacticalMap map = builder.Build();
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 1, 2, Direction.E);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 7, 2, Direction.W, tu: 0);
        Assert.Equal(0, ExposureOracle.Count(map, shooter, Direction.E, target));
        Assert.Equal(ShotRefusal.NoLineOfFire, Preview(Start(map, [shooter, target], Declare(Side.Player, "H1"))).ShotRefusal);
    }

    // ------------------------------------------------------------------------------------------------
    // Exigences de M8-C04 sur la ferme de la touche 0
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Derrière le muret de 1 000 mm du potager (ligne 2, colonnes 12 à 15), une cible en (13,1), face au sud, est moins
    /// exposée à genou que debout, pour plusieurs tireurs placés au sud (debout ou à genou) ; chaque exposition est celle de
    /// l'oracle.
    /// </summary>
    [Fact]
    public void BehindTheLowWall_KneelingIsLessExposedThanStanding()
    {
        TacticalMap map = ObservationScenario.Map();
        (int Column, int Row)[] cells = [(13, 8), (12, 6), (15, 7), (11, 5), (14, 4)];
        (int Column, int Row, Posture Posture)[] shooters = cells
            .SelectMany(cell => new[] { (cell.Column, cell.Row, Posture.Standing), (cell.Column, cell.Row, Posture.Kneeling) })
            .ToArray();
        foreach ((int column, int row, Posture shooterPosture) in shooters)
        {
            var exposures = new Dictionary<Posture, int>();
            foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
            {
                BattleUnitSetup shooter = Fighter("P1", Side.Player, column, row, Direction.N, shooterPosture);
                BattleUnitSetup target = Fighter("H1", Side.Hostile, 13, 1, Direction.S, posture, tu: 0);
                int expected = ExposureOracle.Count(map, shooter, Direction.N, target);
                ShotPreview preview = Preview(Start(map, [shooter, target], Declare(Side.Player, "H1")));
                Assert.Equal(expected, preview.Plan!.ExposedPoints);
                exposures[posture] = expected;
            }

            output.WriteLine($"tireur {shooterPosture} en ({column},{row}) : debout {exposures[Posture.Standing]}, à genou {exposures[Posture.Kneeling]}");
            Assert.True(
                exposures[Posture.Kneeling] < exposures[Posture.Standing],
                $"Tireur {shooterPosture} en ({column},{row}) : à genou {exposures[Posture.Kneeling]}, debout {exposures[Posture.Standing]}.");
        }
    }

    /// <summary>
    /// Un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête (M8-C04) : (a) à genou derrière le muret
    /// de 1 000 mm (œil à 1 050 mm), en (13,1), face à un ennemi debout en (13,8) ; (b) debout derrière la caisse de
    /// 1 300 mm de P4 (œil à 1 650 mm), en (1,7), face à un ennemi debout en (12,7). Dans chaque cas, le tireur a une ligne de
    /// tir, et l'ennemi, en retour, voit au moins un point de la tranche haute du tireur (z = 1 100 à genou, 1 650 debout).
    /// </summary>
    [Theory]
    [InlineData(13, 1, Direction.S, Posture.Kneeling, 13, 8, Direction.N, 1100)]
    [InlineData(1, 7, Direction.E, Posture.Standing, 12, 7, Direction.W, 1650)]
    public void AShooterWhoseEyeClearsTheCover_ExposesPartOfItsHead(
        int column, int row, Direction facing, Posture posture, int enemyColumn, int enemyRow, Direction enemyFacing, int headHeight)
    {
        TacticalMap map = ObservationScenario.Map();
        var oracle = new ObservationOracle(map);

        // Le tireur abrité vise l'ennemi.
        BattleUnitSetup sheltered = Fighter("P1", Side.Player, column, row, facing, posture);
        BattleUnitSetup enemy = Fighter("H1", Side.Hostile, enemyColumn, enemyRow, enemyFacing, tu: 0);
        int outward = ExposureOracle.Count(map, sheltered, facing, enemy);
        Assert.True(outward > 0);
        Assert.Equal(outward, Preview(Start(map, [sheltered, enemy], Declare(Side.Player, "H1"))).Plan!.ExposedPoints);

        // L'ennemi riposte : mêmes positions, camps échangés.
        BattleUnitSetup shooterBack = Fighter("P1", Side.Player, enemyColumn, enemyRow, enemyFacing);
        BattleUnitSetup shelteredTarget = Fighter("H1", Side.Hostile, column, row, facing, posture, tu: 0);
        Point3 enemyEye = oracle.Eye(ObservedUnit.From(shooterBack));
        List<Point3> head = ExposureOracle.Points(oracle, ObservedUnit.From(shelteredTarget), 350)
            .Where(point => point.Z.CompareTo((Rational)headHeight) == 0)
            .ToList();
        Assert.Equal(3, head.Count);
        Assert.Contains(head, point => oracle.LineIsClear(enemyEye, point));
        int inward = ExposureOracle.Count(map, shooterBack, enemyFacing, shelteredTarget);
        ShotPreview back = Preview(Start(map, [shooterBack, shelteredTarget], Declare(Side.Player, "H1")));
        Assert.Equal(inward, back.Plan!.ExposedPoints);
        Assert.True(back.Valid, back.Message);
        output.WriteLine($"abrité {posture} : expose {outward}/18 de l'ennemi, est exposé à {inward}/18");
    }

    /// <summary>
    /// Exposition calculée par le moteur contre l'oracle sur la ferme de la touche 0 : tireurs debout, à genou et couchés en
    /// plusieurs cases, cibles dans les trois postures et quatre orientations en plusieurs cases (murs, blocs, caisses,
    /// muret, jointures de la ferme). Les configurations que la création refuse (volume couché hors carte ou dans un obstacle)
    /// sont écartées et comptées.
    /// </summary>
    [Fact]
    public void EngineExposure_MatchesTheOracle_AcrossTheFarm()
    {
        TacticalMap map = ObservationScenario.Map();
        var oracle = new ObservationOracle(map);
        (int, int)[] shooterCells = [(1, 1), (2, 5), (4, 7), (10, 9), (13, 6), (9, 1)];
        (int, int)[] targetCells = [(13, 1), (12, 4), (12, 7), (11, 3), (5, 6), (14, 10)];
        Direction[] orientations = [Direction.N, Direction.E, Direction.SE, Direction.W];
        int compared = 0;
        int skipped = 0;
        int partial = 0;
        var mismatches = new List<string>();
        foreach ((int sc, int sr) in shooterCells)
        {
            foreach (Posture shooterPosture in Enum.GetValues<Posture>())
            {
                foreach ((int tc, int tr) in targetCells)
                {
                    foreach (Posture targetPosture in Enum.GetValues<Posture>())
                    {
                        foreach (Direction orientation in orientations)
                        {
                            BattleUnitSetup shooter = Fighter("P1", Side.Player, sc, sr, Direction.E, shooterPosture);
                            BattleUnitSetup target = Fighter("H1", Side.Hostile, tc, tr, orientation, targetPosture, tu: 0);
                            BattleCreation creation = BattleRules.Create(Scenario(map, [shooter, target], [Declare(Side.Player, "H1")]));
                            if (!creation.Succeeded)
                            {
                                skipped++;
                                continue;
                            }

                            BattleState state = BattleRules.Begin(creation.State!).State;
                            ShotPreview preview = Preview(state);
                            if (preview.Plan is not ShotPlan plan)
                            {
                                mismatches.Add($"({sc},{sr}) {shooterPosture} → ({tc},{tr}) {targetPosture} {orientation} : aucune planification ({preview.Message})");
                                continue;
                            }

                            // L'œil du fantassin est au centre de sa case dans toutes les orientations : l'œil de l'oracle ne
                            // dépend pas de l'orientation finale.
                            int expected = ExposureOracle.Count(
                                oracle, oracle.Eye(ObservedUnit.From(shooter) with { Orientation = plan.FinalOrientation }), ObservedUnit.From(target), 350);
                            compared++;
                            if (expected is > 0 and < 18)
                            {
                                partial++;
                            }

                            if (expected != plan.ExposedPoints)
                            {
                                mismatches.Add($"({sc},{sr}) {shooterPosture} → ({tc},{tr}) {targetPosture} {orientation} : moteur {plan.ExposedPoints}, oracle {expected}");
                            }
                        }
                    }
                }
            }
        }

        output.WriteLine($"comparées {compared}, écartées {skipped}, expositions partielles {partial}");
        Assert.True(mismatches.Count == 0, string.Join("\n", mismatches.Take(30)));
        Assert.True(compared >= 300, $"{compared} configurations comparées seulement.");
        Assert.True(partial >= 30, $"{partial} expositions partielles seulement.");
    }

    // ------------------------------------------------------------------------------------------------
    // Points visés (champ, rotation) et points d'exposition
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le champ décide de la rotation par les points visés de M7-C02, pas par les points d'exposition (M8-C06) : tireur en
    /// (1,10) face au nord, champ de 90° ; cible large de 2 400 × 600 mm face au nord, centrée en (7,5), soit
    /// (+9 000 ; −7 500) mm de l'œil. Son coin avant gauche (−1 200 ; −300) est en (+7 800 ; −7 800) : exactement sur la
    /// limite du champ (45°), comprise ; ses points d'exposition (x ≥ +8 200 pour y = −7 500) sont tous hors du champ. Aucune
    /// rotation n'est nécessaire, et les 18 points, reliés à l'œil sur carte ouverte, comptent tous.
    /// </summary>
    [Fact]
    public void FieldIsDecidedByAimPoints_NotByExposurePoints()
    {
        UnitProfile wide = Infantry with { Standing = new PostureShape(new UnitBody(2400m, 600m, 1800m), 1650) };
        TacticalMap map = Open(12, 12);
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 1, 10, Direction.N);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 7, 5, Direction.N, profile: wide, tu: 0);

        // Prémisses, par l'oracle d'observation : un point visé dans le champ (sur sa limite), aucun point d'exposition.
        var oracle = new ObservationOracle(map);
        Point3 eye = oracle.Eye(ObservedUnit.From(shooter));
        bool InField(Point3 point) => ObservationOracle.InField(Direction.N, 90, point.X - eye.X, point.Y - eye.Y);
        Assert.Contains(oracle.AimPoints(ObservedUnit.From(target)), aim => InField(aim.Position));
        Assert.DoesNotContain(ExposureOracle.Points(oracle, ObservedUnit.From(target), 350), InField);

        ShotPreview preview = Preview(Start(map, [shooter, target], Declare(Side.Player, "H1")));
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(0, preview.Plan!.RotationEighths);
        Assert.Equal(Direction.N, preview.Plan.FinalOrientation);
        Assert.Equal(18, preview.Plan.ExposedPoints);
        Assert.Equal(24, preview.Plan.TotalTu);
    }

    /// <summary>
    /// L'exposition se calcule depuis l'œil du tireur dans l'orientation du tir, après la rotation nécessaire (M8-C06) :
    /// profil d'essai dont l'œil debout est 290 mm devant le centre. Tireur en (5,5) face au sud, cible debout en (15,1) :
    /// rotation de deux huitièmes vers l'est (antihoraire). Bloc plein en (6,4) : l'oracle donne des expositions différentes
    /// depuis l'œil face au sud et depuis l'œil face à l'est ; le moteur rend celle de l'œil face à l'est.
    /// </summary>
    [Fact]
    public void Exposure_IsComputedFromTheEyeInTheFiringOrientation()
    {
        UnitProfile forwardEye = Infantry with { Standing = Infantry.Standing with { EyeForwardMm = 290 } };
        TacticalMap map = new TacticalMapBuilder(20, 12, 1500m).Block(At(6, 4)).Build();
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 5, 5, Direction.S, profile: forwardEye);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 15, 1, Direction.W, tu: 0);
        int fromEast = ExposureOracle.Count(map, shooter, Direction.E, target);
        int fromSouth = ExposureOracle.Count(map, shooter, Direction.S, target);
        output.WriteLine($"œil face à l'est : {fromEast} ; œil face au sud : {fromSouth}");
        Assert.NotEqual(fromEast, fromSouth);

        ShotPreview preview = Preview(Start(map, [shooter, target], Declare(Side.Player, "H1")));
        Assert.Equal(2, preview.Plan!.RotationEighths);
        Assert.Equal(RotationSense.CounterClockwise, preview.Plan.RotationSense);
        Assert.Equal(Direction.E, preview.Plan.FinalOrientation);
        Assert.Equal(fromEast, preview.Plan.ExposedPoints);
    }

    /// <summary>
    /// Une cible hors de la portée visuelle (20 cases, au-delà de 18 m) n'est pas vue, mais elle est exposée : la vue
    /// (points visés, portée visuelle) ne décide pas de l'exposition. Connue par la vue d'un équipier (M8-C03 : « un
    /// équipier peut fournir cette connaissance »), elle peut être visée par un tireur qui ne la voit pas.
    /// </summary>
    [Fact]
    public void ATargetSeenOnlyByATeammate_CanBeShotByAShooterWhoDoesNotSeeIt()
    {
        BattleState state = Start(Open(30, 6),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("P2", Side.Player, 12, 4, Direction.E),
            Fighter("H1", Side.Hostile, 21, 2, Direction.N, tu: 0),
        ]);
        Assert.Equal("Sight", Bases(state, Side.Player, "H1"));
        ShotPreview preview = Preview(state);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(18, preview.Plan!.ExposedPoints);
        Assert.Equal(400L, preview.Plan.DistanceSquaredCells);
    }

    // ------------------------------------------------------------------------------------------------
    // Unités et corps ne bloquent pas le tir (M8-C07)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sur la ligne de P1 (1,2) vers H1 (11,2) : un civil, un Hostile, un équipier debout et un corps couché, en (4,2) à
    /// (7,2). La planification est la même qu'en leur absence : 18 points exposés.
    /// </summary>
    [Fact]
    public void UnitsAndBodies_DoNotBlockTheShot()
    {
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 1, 2, Direction.E);
        BattleUnitSetup target = Fighter("H1", Side.Hostile, 11, 2, Direction.W, tu: 0);
        BattleUnitSetup body = new(Id("H9"), Side.Hostile, UnitCondition.Dead, Posture.Prone, At(7, 2), Direction.E, Civilian.Prone.Body, Tu(0), Civilian);
        BattleState clear = Start(Open(14, 5), [shooter, target], Declare(Side.Player, "H1"));
        BattleState crowded = Start(Open(14, 5),
        [
            shooter,
            target,
            Civil("N1", 4, 2, Direction.N),
            Fighter("H2", Side.Hostile, 5, 2, Direction.W, tu: 0),
            Fighter("P2", Side.Player, 6, 2, Direction.E, tu: 0),
            body,
        ], Declare(Side.Player, "H1"));
        ShotPlan alone = Preview(clear).Plan!;
        ShotPlan among = Preview(crowded).Plan!;
        Assert.Equal(18, alone.ExposedPoints);
        Assert.Equal(alone, among);
    }
}
