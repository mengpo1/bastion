using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de l'oracle d'observation lui-même (<see cref="ObservationOracle"/>), sur des cas élémentaires écrits à la main
/// depuis le contrat du LOT-1T (M7-C02, M7-C05 à M7-C07), puis certification des prémisses géométriques du scénario
/// jouable (<see cref="ObservationScenario"/>). Aucun de ces tests n'appelle le moteur : ils passent avant que la
/// perception soit réalisée. Repère : x vers l'est, y vers le sud, z vers le haut ; cases de 1 500 mm.
/// </summary>
public class ObservationOracleTests
{
    private static ObservationOracle Oracle(int columns, int rows, Action<TacticalMapBuilder>? build = null)
    {
        var builder = new TacticalMapBuilder(columns, rows, 1500m);
        build?.Invoke(builder);
        return new ObservationOracle(builder.Build());
    }

    private static Point3 P(long x, long y, long z) => new(x, y, z);

    // ------------------------------------------------------------------------------------------------
    // M7-C05 : ligne de vue, cas élémentaires
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Mur plein : un mur standard sur l'arête est de (2,1) (pavé x ∈ [3 700, 3 800], y ∈ [750, 2 250], hauteur 3 000)
    /// coupe le segment de (0, 1 500, 1 650) à (6 000, 1 500, 1 800) ; sans mur, ou avec le mur sur l'arête voisine
    /// (2,0), le segment est dégagé.
    /// </summary>
    [Fact]
    public void FullWall_BlocksTheSegmentAcrossIt_NotTheOneBeside()
    {
        Point3 eye = P(0, 1500, 1650);
        Point3 target = P(6000, 1500, 1800);
        ObservationOracle walled = Oracle(5, 3, b => b.AddWall(new GridPosition(2, 1), Direction.E, WallType.Standard));
        Assert.Equal("mur E (2,1)", walled.FirstBlocker(eye, target));
        Assert.True(Oracle(5, 3).LineIsClear(eye, target));
        Assert.True(Oracle(5, 3, b => b.AddWall(new GridPosition(2, 0), Direction.E, WallType.Standard)).LineIsClear(eye, target));
    }

    /// <summary>
    /// Caisse de 1 300 mm en (2,1), observateur en (1,1), cible en (8,1) : agenouillé (yeux 1 050), il ne voit pas le dessus
    /// d'une cible debout (1 800) ; debout (yeux 1 650), il le voit. Une cible agenouillée (dessus 1 200) collée derrière une
    /// caisse en (7,1) est masquée à un observateur debout en (0,1) ; debout (1 800), elle ne l'est pas.
    /// </summary>
    [Fact]
    public void Crate_MasksAKneelingObserverAndAKneelingTarget_NotStandingOnes()
    {
        ObservationOracle near = Oracle(10, 3, b => b.Block(new GridPosition(2, 1), 1300));
        Assert.False(near.LineIsClear(P(1500, 1500, 1050), P(12000, 1500, 1800)));
        Assert.True(near.LineIsClear(P(1500, 1500, 1650), P(12000, 1500, 1800)));

        ObservationOracle far = Oracle(10, 3, b => b.Block(new GridPosition(7, 1), 1300));
        Assert.False(far.LineIsClear(P(0, 1500, 1650), P(12000, 1500, 1200)));
        Assert.False(far.LineIsClear(P(0, 1500, 1650), P(11700, 1200, 1200)));
        Assert.True(far.LineIsClear(P(0, 1500, 1650), P(12000, 1500, 1800)));
    }

    /// <summary>
    /// Muret de 1 000 mm. Collé devant une cible couchée (dessus 500), il la masque à un observateur debout lointain. Collé
    /// devant un observateur agenouillé (yeux 1 050), il le laisse voir tout juste par-dessus : le dessus (1 800) et la
    /// mi-hauteur (900) d'une cible debout à 16,5 m (passage à 1 029,5 mm au bord du muret) ; pas la mi-hauteur d'une cible
    /// agenouillée (600 : passage à 988,6 mm). Couché (yeux 350), il ne voit rien par-dessus.
    /// </summary>
    [Fact]
    public void LowWall_MasksAProneTarget_AKneelingObserverJustSeesOverIt_AProneOneDoesNot()
    {
        ObservationOracle besideTarget = Oracle(13, 3, b => b.Block(new GridPosition(11, 1), 1000));
        Assert.False(besideTarget.LineIsClear(P(0, 1500, 1650), P(18000, 1500, 500)));
        Assert.True(besideTarget.LineIsClear(P(0, 1500, 1650), P(18000, 1500, 1200)));

        ObservationOracle besideObserver = Oracle(13, 3, b => b.Block(new GridPosition(2, 1), 1000));
        Assert.True(besideObserver.LineIsClear(P(1500, 1500, 1050), P(18000, 1500, 1800)));
        Assert.True(besideObserver.LineIsClear(P(1500, 1500, 1050), P(18000, 1500, 900)));
        Assert.False(besideObserver.LineIsClear(P(1500, 1500, 1050), P(18000, 1500, 600)));
        Assert.False(besideObserver.LineIsClear(P(1500, 1500, 350), P(18000, 1500, 1800)));
    }

    /// <summary>
    /// Frôlement (M7-C05) : longer une face (y = 750, face nord du bloc (2,1)), toucher un coin seul, passer exactement au
    /// ras du dessus (z = hauteur) laissent passer la vue ; un millimètre plus à l'intérieur ou plus bas, le segment est
    /// bloqué.
    /// </summary>
    [Fact]
    public void Grazing_AFaceACornerOrTheTop_DoesNotBlock_OneMillimetreInsideDoes()
    {
        ObservationOracle oracle = Oracle(5, 4, b => b.Block(new GridPosition(2, 1), 1300));
        Assert.True(oracle.LineIsClear(P(0, 750, 1000), P(6000, 750, 1000)));
        Assert.False(oracle.LineIsClear(P(0, 751, 1000), P(6000, 751, 1000)));
        Assert.True(oracle.LineIsClear(P(1500, 1500, 1000), P(3000, 0, 1000)));
        Assert.False(oracle.LineIsClear(P(1500, 1500, 1000), P(3001, 0, 1000)));
        Assert.True(oracle.LineIsClear(P(0, 1500, 1300), P(6000, 1500, 1300)));
        Assert.False(oracle.LineIsClear(P(0, 1500, 1299), P(6000, 1500, 1299)));

        // Descente qui touche l'arête du dessus (x = 3 750, z = 1 300) sans passer dessous, puis la même 0,5 mm plus bas.
        Assert.True(oracle.LineIsClear(P(0, 1500, 1600), P(7500, 1500, 1000)));
        Assert.False(oracle.LineIsClear(P(0, 1500, 1600), P(7500, 1500, 999)));
    }

    /// <summary>
    /// Fente entre deux blocs jointifs (M7-C05 (b)) : le long de la face commune des blocs (2,1) et (2,2) (y = 2 250), le
    /// segment est bloqué par la jonction, alors qu'un seul bloc est seulement frôlé. La jonction a la plus petite des deux
    /// hauteurs : avec des blocs de 3 000 et 1 000 mm, le segment passe à z = 1 000 et est bloqué à z = 999.
    /// </summary>
    [Fact]
    public void SlitBetweenJoinedBlocks_Blocks_UnderTheLowerOfTheTwoHeights()
    {
        Point3 eye = P(0, 2250, 900);
        Point3 target = P(6000, 2250, 900);
        Assert.True(Oracle(5, 4, b => b.Block(new GridPosition(2, 1))).LineIsClear(eye, target));
        ObservationOracle joined = Oracle(5, 4, b => b.Block(new GridPosition(2, 1)).Block(new GridPosition(2, 2)));
        Assert.StartsWith("jonction", joined.FirstBlocker(eye, target));

        ObservationOracle mixed = Oracle(5, 4, b => b.Block(new GridPosition(2, 1)).Block(new GridPosition(2, 2), 1000));
        Assert.True(mixed.LineIsClear(P(0, 2250, 1000), P(6000, 2250, 1000)));
        Assert.False(mixed.LineIsClear(P(0, 2250, 999), P(6000, 2250, 999)));
    }

    /// <summary>
    /// Coin commun de deux blocs en diagonale, (2,1) et (3,2), en (3 750, 2 250) : un segment qui ne touche que ce coin est
    /// bloqué par la jonction ponctuelle ; avec l'un des deux blocs seulement, il est dégagé ; un segment qui traverse les deux
    /// intérieurs est bloqué par (a).
    /// </summary>
    [Fact]
    public void CommonCornerOfDiagonalBlocks_Blocks_ASingleCornerDoesNot()
    {
        Point3 from = P(2250, 3750, 900);
        Point3 to = P(5250, 750, 900);
        ObservationOracle both = Oracle(6, 5, b => b.Block(new GridPosition(2, 1)).Block(new GridPosition(3, 2)));
        string? blocker = both.FirstBlocker(from, to);
        Assert.StartsWith("jonction", blocker);
        Assert.Single(both.Junctions, junction => junction.IsPoint);
        Assert.True(Oracle(6, 5, b => b.Block(new GridPosition(2, 1))).LineIsClear(from, to));
        Assert.True(Oracle(6, 5, b => b.Block(new GridPosition(3, 2))).LineIsClear(from, to));
        Assert.StartsWith("bloc", both.FirstBlocker(P(2250, 750, 900), P(5250, 3750, 900)));
    }

    /// <summary>
    /// Fente entre deux murs alignés, sur les arêtes est de (2,0) et de (2,1) : leur jonction est le court segment
    /// x ∈ [3 700, 3 800], y = 750. Le segment horizontal y = 750 la parcourt : bloqué ; avec un seul mur, il ne fait que
    /// longer l'extrémité de ce mur : dégagé. (Un segment oblique traverserait l'épaisseur d'un mur, bloqué par (a).)
    /// </summary>
    [Fact]
    public void SlitBetweenTwoAlignedWalls_Blocks_ASingleWallEndIsOnlyGrazed()
    {
        Point3 eye = P(0, 750, 900);
        Point3 target = P(7500, 750, 900);
        Assert.StartsWith("mur", Oracle(6, 3, b => b.AddWall(new GridPosition(2, 0), Direction.E, WallType.Standard)).FirstBlocker(P(0, 0, 900), P(7500, 1500, 900)));
        ObservationOracle one = Oracle(6, 3, b => b.AddWall(new GridPosition(2, 0), Direction.E, WallType.Standard));
        Assert.True(one.LineIsClear(eye, target));
        ObservationOracle two = Oracle(6, 3, b => b
            .AddWall(new GridPosition(2, 0), Direction.E, WallType.Standard)
            .AddWall(new GridPosition(2, 1), Direction.E, WallType.Standard));
        Assert.StartsWith("jonction", two.FirstBlocker(eye, target));
    }

    /// <summary>
    /// Construction des jonctions : quatre blocs en carré donnent quatre faces communes et deux coins communs (les deux
    /// diagonales du sommet central) ; un mur posé sur l'arête de deux blocs chevauche leurs intérieurs et ne forme pas de
    /// jonction avec eux.
    /// </summary>
    [Fact]
    public void Junctions_AreTouchingPairsWithoutInteriorOverlap()
    {
        ObservationOracle square = Oracle(4, 4, b => b
            .Block(new GridPosition(1, 1)).Block(new GridPosition(2, 1)).Block(new GridPosition(1, 2)).Block(new GridPosition(2, 2)));
        Assert.Equal(4, square.Junctions.Count(junction => !junction.IsPoint));
        Assert.Equal(2, square.Junctions.Count(junction => junction.IsPoint));

        ObservationOracle walled = Oracle(4, 4, b => b
            .Block(new GridPosition(1, 1)).Block(new GridPosition(2, 1)).AddWall(new GridPosition(1, 1), Direction.E, WallType.Standard));
        Assert.Single(walled.Junctions);
    }

    // ------------------------------------------------------------------------------------------------
    // M7-C06 : champ et portée ; M7-C02 : points visés
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Champ, huit orientations et quatre angles : le calcul de l'oracle (rotation de d dans le repère de l'observateur)
    /// coïncide avec la formule du contrat (u vecteur entier de l'orientation, v = u tourné de 90° ; 90° ⇔ u·d ≥ |v·d| ;
    /// 180° ⇔ u·d ≥ 0 ; 270° ⇔ −u·d ≤ |v·d| ; 360° toujours), y compris sur les limites, comprises, et pour des d dans
    /// ℚ(√2). d = 0 est dans le champ.
    /// </summary>
    [Fact]
    public void Field_EightHeadingsFourAngles_MatchTheContractFormula_LimitsIncluded()
    {
        Surd root = new(Rational.Zero, 1);
        var vectors = new List<(Surd X, Surd Y)>();
        for (int x = -3; x <= 3; x++)
        {
            for (int y = -3; y <= 3; y++)
            {
                vectors.Add((x, y));
                vectors.Add((x * 1000 + 1, y * 1000));
                vectors.Add((x * 1000, y * 1000 - 1));
                vectors.Add((root * x, (Surd)y + root));
            }
        }

        int limits = 0;
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            (int ux, int uy) = heading.Offset();
            (int vx, int vy) = (-uy, ux);
            foreach (int field in new[] { 90, 180, 270, 360 })
            {
                foreach ((Surd dx, Surd dy) in vectors)
                {
                    Surd ud = dx * ux + dy * uy;
                    Surd vd = dx * vx + dy * vy;
                    Surd absVd = vd.Sign < 0 ? -vd : vd;
                    int margin = field switch
                    {
                        90 => (ud - absVd).Sign,
                        180 => ud.Sign,
                        270 => (absVd + ud).Sign,
                        _ => 1,
                    };
                    Assert.Equal(margin >= 0, ObservationOracle.InField(heading, field, dx, dy));
                    bool limit = margin == 0 && (dx.Sign != 0 || dy.Sign != 0);
                    Assert.Equal(limit, ObservationOracle.OnFieldLimit(heading, field, dx, dy));
                    limits += limit ? 1 : 0;
                }

                Assert.True(ObservationOracle.InField(heading, field, Surd.Zero, Surd.Zero));
            }
        }

        Assert.True(limits > 100, $"Trop peu de vecteurs sur les limites : {limits}.");
    }

    /// <summary>Portée : distance 3D au plus égale à la portée, limite comprise (exacte, sans tolérance).</summary>
    [Fact]
    public void Range_IsInclusive_AndThreeDimensional()
    {
        Assert.True(ObservationOracle.InRange(P(0, 0, 900), P(1500, 0, 900), 1500));
        Assert.False(ObservationOracle.InRange(P(0, 0, 900), P(1500, 0, 900), 1499));
        Assert.True(ObservationOracle.InRange(P(0, 0, 0), P(1200, 0, 1600), 2000));
        Assert.False(ObservationOracle.InRange(P(0, 0, 0), P(1200, 0, 1601), 2000));
    }

    /// <summary>
    /// Points visés (M7-C02) : centre du dessus, centre à mi-hauteur, quatre coins du dessus du volume orienté ; orienté
    /// au nord-est, un soldat de 600 × 600 a ses coins sur les axes, à 300√2 du centre (calcul exact dans ℚ(√2)). L'œil est
    /// à la hauteur des yeux de la posture : sur l'axe debout ; couché, à la tête, 750 mm devant le centre du volume le long
    /// de la face (M7-C02 modifiée par le mandat LOT-1T v1.1, §4). Ancrage du couché par la tête (décision du propriétaire du
    /// 12 décembre 2026) : le centre du volume couché est 750 mm derrière le centre de la case, si bien que l'œil est au
    /// centre de la case et que les centres visés (dessus, mi-hauteur) sont ceux du volume, 750 mm en arrière.
    /// </summary>
    [Fact]
    public void AimPointsAndEye_FollowPostureAndOrientation_Exactly()
    {
        ObservationOracle oracle = Oracle(4, 4);
        var soldier = new ObservedUnit(new UnitId("S"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(1, 2), Direction.NE, 600, 600, 1800, ObservationScenario.Infantry);
        (string Name, Point3 Position)[] points = oracle.AimPoints(soldier);
        Assert.Equal(["dessus", "mi-hauteur", "coin 0", "coin 1", "coin 2", "coin 3"], points.Select(point => point.Name));
        Surd offset = new(Rational.Zero, 300);
        var expected = new HashSet<string>
        {
            new Point3(1500 + offset, 3000, 1800).ToString(),
            new Point3(1500 - offset, 3000, 1800).ToString(),
            new Point3(1500, 3000 + offset, 1800).ToString(),
            new Point3(1500, 3000 - offset, 1800).ToString(),
        };
        Assert.Equal(expected, points.Skip(2).Select(point => point.Position.ToString()).ToHashSet());
        Assert.Equal(new Point3(1500, 3000, 900).ToString(), points[1].Position.ToString());
        Assert.Equal(new Point3(1500, 3000, 1650).ToString(), oracle.Eye(soldier).ToString());

        // Face NE, la face est (√2/2 ; −√2/2) : 750 mm le long d'elle donnent (375√2 ; −375√2). Couché ancré, centre du
        // volume = centre de la case − 750·face = (1 500 − 375√2 ; 3 000 + 375√2) ; œil = centre du volume + 750·face =
        // centre de la case (1 500 ; 3 000), à 350 mm ; mi-hauteur = centre du volume, à 250 mm.
        Surd back = new(Rational.Zero, 375);
        ObservedUnit lying = soldier.InPosture(Posture.Prone);
        Assert.Equal(-750, lying.ForwardOffsetMm);
        Assert.Equal(new Point3(1500, 3000, 350).ToString(), oracle.Eye(lying).ToString());
        Assert.Equal(new Point3(1500 - back, 3000 + back, 250).ToString(), oracle.AimPoints(lying)[1].Position.ToString());
    }

    /// <summary>
    /// Contact (M7-C07) : un volume large de 2 400 mm touche exactement le soldat de la case voisine (bords à 1 200 et
    /// 1 200 mm) ; deux soldats voisins ne se touchent pas ; un corps recouvert est touché (couché face N, ancré par la
    /// tête : y ∈ [1 350 ; 3 150], sous le volume large, y ∈ [1 200 ; 1 800]).
    /// </summary>
    [Fact]
    public void Contact_ClosedFootprintsMeet()
    {
        ObservationOracle oracle = Oracle(5, 3);
        ObservedUnit wide = Unit("W", Side.Player, 1, 1, Direction.N, 2400, 600, 1800, null);
        ObservedUnit soldier = Unit("S", Side.Hostile, 2, 1, Direction.N, 600, 600, 1800, null);
        ObservedUnit other = Unit("O", Side.Hostile, 0, 0, Direction.N, 600, 600, 1800, null);
        ObservedUnit corpse = Unit("C", Side.Hostile, 1, 1, Direction.N, 600, 1800, 500, null) with { Condition = UnitCondition.Dead, ForwardOffsetMm = -750 };
        Assert.True(oracle.Touch(wide, soldier));
        Assert.False(oracle.Touch(soldier, other));
        Assert.True(oracle.Touch(wide, corpse));
    }

    /// <summary>
    /// Vues des camps (M7-C06, M7-C07, M7-C09) : deux soldats face à face se voient ; un mort ou un inconscient ne voit ni
    /// ne touche ; un inapte voit ; une unité sans profil ne voit pas mais touche ; une portée nulle ne voit rien ; un camp
    /// voit dès qu'une de ses unités voit.
    /// </summary>
    [Fact]
    public void SideViews_ShareWhatAnyConsciousMemberPerceives()
    {
        ObservationOracle oracle = Oracle(8, 3);
        UnitProfile infantry = ObservationScenario.Infantry;
        ObservedUnit p = Unit("P", Side.Player, 0, 1, Direction.E, 600, 600, 1800, infantry);
        ObservedUnit h = Unit("H", Side.Hostile, 6, 1, Direction.W, 600, 600, 1800, infantry);
        Assert.Equal("H[Sight]", oracle.Describe([p, h], Side.Player));
        Assert.Equal("P[Sight]", oracle.Describe([p, h], Side.Hostile));

        Assert.Equal("", oracle.Describe([p with { Condition = UnitCondition.Dead }, h], Side.Player));
        Assert.Equal("", oracle.Describe([p with { Condition = UnitCondition.Unconscious }, h], Side.Player));
        Assert.Equal("H[Sight]", oracle.Describe([p with { Condition = UnitCondition.ConsciousUnfit }, h], Side.Player));
        Assert.Equal("", oracle.Describe([p with { Profile = null }, h], Side.Player));
        Assert.Equal("", oracle.Describe([p with { Profile = infantry with { ViewRangeMm = 0 } }, h], Side.Player));

        ObservedUnit wide = Unit("W", Side.Player, 5, 1, Direction.N, 2400, 600, 1800, null);
        Assert.Equal("H[Contact,Sight]", oracle.Describe([p, wide, h], Side.Player));
        Assert.Equal("", oracle.Describe([p with { Orientation = Direction.W }, wide with { Condition = UnitCondition.Unconscious }, h], Side.Player));
    }

    private static ObservedUnit Unit(string id, Side side, int column, int row, Direction orientation, int width, int depth, int height, UnitProfile? profile) =>
        new(new UnitId(id), side, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(column, row), orientation, width, depth, height, profile);

    // ------------------------------------------------------------------------------------------------
    // Prémisses du scénario jouable, certifiées par l'oracle (conception, contrat §3)
    // ------------------------------------------------------------------------------------------------

    private static readonly BattleScenario Scenario = ObservationScenario.Build();

    private static readonly ObservationOracle Exact = new(Scenario.Map);

    /// <summary>Obstacles épaissis de 1 mm : une vue qui y subsiste ne tient à aucun frôlement ni limite.</summary>
    private static readonly ObservationOracle Thick = new(Scenario.Map, 1);

    /// <summary>Obstacles amincis de 1 mm : une unité qui y reste cachée ne l'est par aucun cas limite.</summary>
    private static readonly ObservationOracle Thin = new(Scenario.Map, -1);

    private static ObservedUnit[] Start => Scenario.Units.Select(ObservedUnit.From).ToArray();

    private static ObservedUnit[] Moved(ObservedUnit[] units, string id, Func<ObservedUnit, ObservedUnit> change) =>
        units.Select(unit => unit.Id.Value == id ? change(unit) : unit).ToArray();

    private static ObservedUnit Get(ObservedUnit[] units, string id) => units.Single(unit => unit.Id.Value == id);

    /// <summary>Le camp voit franchement la cible : par au moins une unité, avec des obstacles épaissis, hors des limites.</summary>
    private static bool FirmlySeen(ObservedUnit[] units, Side side, string target) =>
        units.Where(unit => unit.Side == side).Any(unit => Thick.SeesFirmly(unit, Get(units, target)));

    /// <summary>Le camp ne voit pas la cible, même avec des obstacles amincis de 1 mm.</summary>
    private static bool FirmlyHidden(ObservedUnit[] units, Side side, string target) =>
        units.Where(unit => unit.Side == side).All(unit => !Thin.Sees(unit, Get(units, target)));

    /// <summary>
    /// Création : le Joueur ne voit ni ne touche personne (franchement) ; H3 voit déjà P3 ; le civil N1 voit C1, H1, H2 et
    /// H3, pas H4 couché derrière le muret ; aucun contact.
    /// </summary>
    [Fact]
    public void Scenario_AtCreation_PlayerKnowsNobody_HostileSeesP3()
    {
        ObservedUnit[] units = Start;
        Assert.Equal("", Exact.Describe(units, Side.Player));
        Assert.All(units.Where(unit => unit.Side != Side.Player), unit => Assert.True(FirmlyHidden(units, Side.Player, unit.Id.Value), unit.Id.Value));
        Assert.Equal("P3[Sight]", Exact.Describe(units, Side.Hostile));
        Assert.True(FirmlySeen(units, Side.Hostile, "P3"));
        Assert.Equal("C1[Sight] H1[Sight] H2[Sight] H3[Sight]", Exact.Describe(units, Side.Neutral));
    }

    /// <summary>
    /// Objectifs 2, 3 et 8 : P1 marche vers (11,1) par dix pas est (chemin rectiligne, seul chemin de coût minimal, 40 TU).
    /// Après le pas 0, il voit ensemble N1 (Neutre) et le corps C1 (C1 est en (15,1), face à l'est : couché ancré par la tête,
    /// son corps s'étend vers l'ouest sur (14,1) ; plus près, en (14,1), P1 le verrait dès la création) ; après le pas 6, en (8,1), H1 derrière l'angle
    /// nord-est de la ferme, franchement (la ligne du centre de H1 passe à 250 mm à l'est de l'angle, en (13 000, 2 250)).
    /// H4, couché derrière le muret, reste franchement caché à chaque pas ; agenouillé, il serait vu dès (7,1).
    /// </summary>
    [Fact]
    public void Scenario_Objectives2_3_8_P1AlongTheFarm_SeesN1AndC1ThenH1BehindTheCorner()
    {
        ObservedUnit[] units = Start;
        string[] expected = ["C1 N1", "C1 N1", "C1 N1", "C1 N1", "C1 N1", "C1 N1", "C1 H1 N1"];
        for (int step = 0; step < expected.Length; step++)
        {
            int column = 2 + step;
            units = Moved(units, "P1", unit => unit with { Cell = new GridPosition(column, 1), Orientation = Direction.E });
            string seen = string.Join(" ", Exact.Expect(units)[Side.Player].Keys);
            Assert.Equal(expected[step], seen);
            foreach (string id in seen.Split(' '))
            {
                Assert.True(FirmlySeen(units, Side.Player, id), $"pas {step} : {id}");
            }

            Assert.True(FirmlyHidden(units, Side.Player, "H4"), $"pas {step} : H4");
            Assert.Equal(column >= 7, Thick.SeesFirmly(Get(units, "P1"), Get(units, "H4").InPosture(Posture.Kneeling)));
        }

        Assert.All(Exact.Expect(units)[Side.Player].Values, sources => Assert.Equal(new ExpectedSources(true, false), sources));
    }

    /// <summary>
    /// Objectif 1 : P2 avance de deux pas est dans le chemin. En (2,10), H2 est hors de portée (coin le plus proche à
    /// 19,2 m) ; en (3,10), son coin le plus proche est à √(17 700² + 300² + 150²) ≈ 17 703 mm : H2 est vu, franchement.
    /// </summary>
    [Fact]
    public void Scenario_Objective1_P2AdvancesInTheLane_SeesH2AtDistanceOnItsSecondStep()
    {
        ObservedUnit[] first = Moved(Start, "P2", unit => unit with { Cell = new GridPosition(2, 10) });
        Assert.Equal("", Exact.Describe(first, Side.Player));
        Assert.True(FirmlyHidden(first, Side.Player, "H2"));
        ObservedUnit[] second = Moved(Start, "P2", unit => unit with { Cell = new GridPosition(3, 10) });
        Assert.Equal("H2[Sight]", Exact.Describe(second, Side.Player));
        Assert.True(FirmlySeen(second, Side.Player, "H2"));
        Assert.True(ObservationOracle.InRange(new Point3(4500, 15000, 1650), new Point3(22200, 14700, 1800), 17704));
        Assert.False(ObservationOracle.InRange(new Point3(4500, 15000, 1650), new Point3(22200, 14700, 1800), 17703));
    }

    /// <summary>
    /// Objectifs 4 et 5 : P4, agenouillé derrière la caisse (2,7), ne voit pas H3 et n'en est pas vu (franchement) ; debout,
    /// il le voit à 16,5 m et H3 le voit ; agenouillé de nouveau, plus rien. Couché, rien non plus.
    /// </summary>
    [Fact]
    public void Scenario_Objectives4_5_P4BehindTheCrate_SeesAndIsSeenByH3OnlyStanding()
    {
        ObservedUnit[] kneeling = Start;
        Assert.True(FirmlyHidden(kneeling, Side.Player, "H3"));
        Assert.True(FirmlyHidden(kneeling, Side.Hostile, "P4"));
        ObservedUnit[] standing = Moved(kneeling, "P4", unit => unit.InPosture(Posture.Standing));
        Assert.Equal("H3[Sight]", Exact.Describe(standing, Side.Player));
        Assert.Equal("P3[Sight] P4[Sight]", Exact.Describe(standing, Side.Hostile));
        Assert.True(FirmlySeen(standing, Side.Player, "H3"));
        Assert.True(FirmlySeen(standing, Side.Hostile, "P4"));
        ObservedUnit[] prone = Moved(kneeling, "P4", unit => unit.InPosture(Posture.Prone));
        Assert.Equal("", Exact.Describe(prone, Side.Player));
        Assert.Equal("P3[Sight]", Exact.Describe(prone, Side.Hostile));
    }

    /// <summary>
    /// Objectif 6 : P3, face au nord, ne voit rien ; tourné vers l'est ou le sud-est, il voit H3, franchement ; dans les six
    /// autres orientations, rien.
    /// </summary>
    [Fact]
    public void Scenario_Objective6_P3TurnedEastOrSouthEast_SeesH3()
    {
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            ObservedUnit[] turned = Moved(Start, "P3", unit => unit with { Orientation = heading });
            bool expected = heading is Direction.E or Direction.SE;
            Assert.Equal(expected ? "H3[Sight]" : "", Exact.Describe(turned, Side.Player));
            if (expected)
            {
                Assert.True(FirmlySeen(turned, Side.Player, "H3"));
            }
        }
    }

    /// <summary>
    /// Objectif 7 : P4 debout voit H3 ; P3, face au nord, ne le voit pas lui-même (franchement) ; seul le partage dans le
    /// camp le lui fait connaître.
    /// </summary>
    [Fact]
    public void Scenario_Objective7_H3SeenByP4_NotByP3()
    {
        ObservedUnit[] standing = Moved(Start, "P4", unit => unit.InPosture(Posture.Standing));
        Assert.Equal(["H3"], Exact.SeenBy(Get(standing, "P4"), standing));
        Assert.Empty(Exact.SeenBy(Get(standing, "P3"), standing));
        Assert.False(Thin.Sees(Get(standing, "P3"), Get(standing, "H3")));
    }
}
