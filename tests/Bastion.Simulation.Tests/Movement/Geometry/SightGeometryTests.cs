using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Tests de développement du moteur (LOT-1T, MEC-0007) : primitive de ligne de vue exacte (M7-C05), champ de vision et
/// portée (M7-C06). Cases de 1 500 mm ; repère de <see cref="StepGeometry"/> : x vers l'est, y vers le sud, centre de la
/// case (c, l) en (1 500·c, 1 500·l), z vers le haut. La case (2,1) couvre donc [2 250, 3 750] × [750, 2 250].
/// </summary>
public class SightGeometryTests
{
    private static readonly Surd Root2 = new(Rational.Zero, 1);

    private static Point3 P(Surd x, Surd y, Rational z) => new(x, y, z);

    private static TacticalMap Map(Action<TacticalMapBuilder> build, int columns = 8, int rows = 6)
    {
        var builder = new TacticalMapBuilder(columns, rows, 1500m);
        build(builder);
        return builder.Build();
    }

    /// <summary>
    /// Résultat du test indexé et préfiltré, contrôlé contre le test exact de chaque prisme, sans index ni préfiltre :
    /// les deux doivent toujours coïncider.
    /// </summary>
    private static bool Blocked(TacticalMap map, Point3 eye, Point3 target)
    {
        SightGeometry sight = SightGeometry.Of(map);
        bool blocked = sight.IsBlocked(eye, target);
        Assert.Equal(sight.Prisms.Any(prism => SightGeometry.Crosses(eye, target, prism)), blocked);
        Assert.Equal(blocked, sight.IsBlocked(target, eye));
        return blocked;
    }

    // ------------------------------------------------------------------------------------------------
    // Obstacle seul (M7-C05 (a)) : intérieur bloque, frôler ne bloque pas
    // ------------------------------------------------------------------------------------------------

    [Fact]
    public void Block_Interior_Blocks_GrazingAFaceAnEdgeOrACorner_DoesNot()
    {
        TacticalMap map = Map(builder => builder.Block(new GridPosition(2, 1)));

        // Intérieur.
        Assert.True(Blocked(map, P(0, 1500, 1650), P(6000, 1500, 1650)));

        // Face nord (y = 750), parcourue sur toute sa longueur ; face ouest atteinte seulement à l'extrémité (t = 1).
        Assert.False(Blocked(map, P(0, 750, 1000), P(6000, 750, 1000)));
        Assert.False(Blocked(map, P(0, 1500, 1000), P(2250, 1500, 1000)));

        // Arête verticale (2 250, 750) touchée en plan sans entrer ; la même droite décalée d'un millimètre entre.
        Assert.False(Blocked(map, P(1500, 1500, 1000), P(3000, 0, 1000)));
        Assert.True(Blocked(map, P(1500, 1501, 1000), P(3000, 1, 1000)));

        // Ras du dessus (z = 3 000) : laisse passer ; un millimètre plus bas : bloque.
        Assert.False(Blocked(map, P(0, 1500, 3000), P(6000, 1500, 3000)));
        Assert.True(Blocked(map, P(0, 1500, 2999), P(6000, 1500, 2999)));

        // Arête du dessus (x = 2 250, z = 3 000) touchée par un segment montant ; un millimètre plus bas, il entre.
        Assert.False(Blocked(map, P(1500, 1500, 2500), P(3000, 1500, 3500)));
        Assert.True(Blocked(map, P(1500, 1500, 2499), P(3000, 1500, 3499)));

        // Coin du dessus (2 250, 750, 3 000) : le segment entre en plan dans la base mais au-dessus du prisme.
        Assert.False(Blocked(map, P(1500, 0, 2000), P(3000, 1500, 4000)));
        Assert.True(Blocked(map, P(1500, 0, 1999), P(3000, 1500, 3999)));
    }

    [Fact]
    public void Wall_BlocksAcrossItsEdge_NotAlongItsFace_NorAboveItsFullHeight()
    {
        // Mur standard (100 mm) sur l'arête est de (1,1) : pavé [2 200, 2 300] × [750, 2 250], hauteur 3 000.
        TacticalMap map = Map(builder => builder.AddWall(new GridPosition(1, 1), Direction.E, WallType.Standard));
        VisualPrism wall = Assert.Single(SightGeometry.Of(map).Prisms);
        Assert.Equal((2200, 750, 2300, 2250, TacticalMap.FullHeightMm, false), ((int)wall.MinX2 / 2, (int)wall.MinY2 / 2, (int)wall.MaxX2 / 2, (int)wall.MaxY2 / 2, wall.HeightMm, wall.IsJunction));

        Assert.True(Blocked(map, P(1500, 1500, 1650), P(3000, 1500, 1800)));
        Assert.False(Blocked(map, P(2200, 0, 1650), P(2200, 3000, 1650)));
        Assert.False(Blocked(map, P(1500, 1500, 3000), P(3000, 1500, 3000)));
        Assert.True(Blocked(map, P(1500, 1500, 3000), P(3000, 1500, 2999)));
    }

    /// <summary>
    /// Bloc bas (caisse de 1 300 mm) en (5,2) : il masque une cible agenouillée (dessus à 1 200 mm) juste derrière lui à
    /// un observateur debout (yeux à 1 650 mm), pas une cible debout (dessus à 1 800 mm) ; un observateur agenouillé (yeux
    /// à 1 050 mm) juste derrière ne voit pas le dessus d'un soldat debout lointain, un observateur debout le voit.
    /// </summary>
    [Fact]
    public void LowBlock_HidesUpToItsHeight()
    {
        TacticalMap map = Map(builder => builder.Block(new GridPosition(5, 2), 1300), columns: 12);
        Assert.Equal(1300, Assert.Single(SightGeometry.Of(map).Prisms).HeightMm);

        Assert.True(Blocked(map, P(0, 3000, 1650), P(9000, 3000, 1200)));
        Assert.False(Blocked(map, P(0, 3000, 1650), P(9000, 3000, 1800)));
        Assert.True(Blocked(map, P(6000, 3000, 1050), P(16500, 3000, 1800)));
        Assert.False(Blocked(map, P(6000, 3000, 1650), P(16500, 3000, 1800)));
    }

    // ------------------------------------------------------------------------------------------------
    // Jonctions (M7-C05 (b))
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Deux blocs voisins (2,1) et (2,2) : leur face commune y = 2 250, x ∈ [2 250, 3 750], est une jonction de la hauteur
    /// du plus bas. Un segment qui la longe sous cette hauteur est bloqué (fente de largeur nulle), au-dessus il passe ; un
    /// segment qui ne touche que l'extrémité de la jonction (intérieur relatif exclu) passe.
    /// </summary>
    [Fact]
    public void Slit_AlongTheCommonFaceOfTwoAdjoiningBlocks_IsBlockedUnderTheLowerOne()
    {
        TacticalMap map = Map(builder => builder.Block(new GridPosition(2, 1)).Block(new GridPosition(2, 2), 1000));
        IReadOnlyList<VisualPrism> prisms = SightGeometry.Of(map).Prisms;
        Assert.Equal(3, prisms.Count);
        VisualPrism junction = prisms[2];
        Assert.True(junction.IsJunction);
        Assert.Equal((4500L, 4500L, 7500L, 4500L, 1000), (junction.MinX2, junction.MinY2, junction.MaxX2, junction.MaxY2, junction.HeightMm));

        Assert.True(Blocked(map, P(0, 2250, 999), P(6000, 2250, 999)));
        Assert.False(Blocked(map, P(0, 2250, 1000), P(6000, 2250, 1000)));
        Assert.False(Blocked(map, P(0, 2250, 1500), P(6000, 2250, 1500)));

        // Le long de x = 2 250 (faces ouest des deux blocs) : il ne touche la jonction qu'en son extrémité.
        Assert.False(Blocked(map, P(2250, 0, 500), P(2250, 4500, 500)));

        // Sans le second bloc, le même segment frôle seulement la face sud du premier.
        TacticalMap single = Map(builder => builder.Block(new GridPosition(2, 1)));
        Assert.False(Blocked(single, P(0, 2250, 999), P(6000, 2250, 999)));
    }

    /// <summary>
    /// Deux blocs en diagonale (2,1) et (3,2) partagent le seul point (3 750, 2 250) : un segment qui passe entre eux par
    /// ce point est bloqué sous la hauteur du plus bas, pas au-dessus.
    /// </summary>
    [Fact]
    public void SharedCornerOfDiagonalBlocks_IsBlocked()
    {
        TacticalMap map = Map(builder => builder.Block(new GridPosition(2, 1)).Block(new GridPosition(3, 2), 1300));
        VisualPrism point = SightGeometry.Of(map).Prisms[2];
        Assert.Equal((7500L, 4500L, 7500L, 4500L, 1300, true), (point.MinX2, point.MinY2, point.MaxX2, point.MaxY2, point.HeightMm, point.IsJunction));

        Assert.True(Blocked(map, P(3000, 3000, 1000), P(4500, 1500, 1000)));
        Assert.False(Blocked(map, P(3000, 3000, 1300), P(4500, 1500, 1300)));

        // Sans le second bloc, le même segment ne fait que toucher le coin du premier.
        TacticalMap single = Map(builder => builder.Block(new GridPosition(2, 1)));
        Assert.False(Blocked(single, P(3000, 3000, 1000), P(4500, 1500, 1000)));
    }

    /// <summary>
    /// Deux murs colinéaires sur les arêtes est de (0,0) et (0,1) : leurs pavés se touchent sur un segment de 100 mm en
    /// y = 750 ; un segment qui passe exactement entre eux est bloqué. Deux murs en angle se chevauchent : aucune jonction.
    /// </summary>
    [Fact]
    public void JointBetweenTwoCollinearWalls_IsBlocked_CornerWallsOverlapWithoutJunction()
    {
        TacticalMap collinear = Map(builder => builder
            .AddWall(new GridPosition(0, 0), Direction.E, WallType.Standard)
            .AddWall(new GridPosition(0, 1), Direction.E, WallType.Standard));
        Assert.Equal(1, SightGeometry.Of(collinear).Prisms.Count(prism => prism.IsJunction));
        Assert.True(Blocked(collinear, P(0, 750, 1650), P(1500, 750, 1650)));

        TacticalMap corner = Map(builder => builder
            .AddWall(new GridPosition(1, 1), Direction.E, WallType.Standard)
            .AddWall(new GridPosition(1, 1), Direction.S, WallType.Standard));
        Assert.Equal(2, SightGeometry.Of(corner).Prisms.Count);
        Assert.DoesNotContain(SightGeometry.Of(corner).Prisms, prism => prism.IsJunction);
    }

    // ------------------------------------------------------------------------------------------------
    // Coordonnées dans ℚ(√2)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Points de ℚ(√2), comme les coins d'une unité orientée en diagonale : un segment qui passe exactement par le coin
    /// (2 250, 750) du bloc (2,1) entre dans le bloc selon (1, 1) et le frôle selon (1, −1) ; deux segments horizontaux à
    /// 0,26 mm de part et d'autre de la face nord sont distingués exactement (324 + 300√2 ≈ 748,26 ; 326 + 300√2 ≈ 750,26).
    /// </summary>
    [Fact]
    public void IrrationalCoordinates_AreDecidedExactly()
    {
        TacticalMap map = Map(builder => builder.Block(new GridPosition(2, 1)));
        Surd offset = 300 * Root2;
        Assert.True(Blocked(map, P(2250 - offset, 750 - offset, 1000), P(2250 + offset, 750 + offset, 1000)));
        Assert.False(Blocked(map, P(2250 - offset, 750 + offset, 1000), P(2250 + offset, 750 - offset, 1000)));
        Assert.False(Blocked(map, P(0, 324 + offset, 1000), P(6000, 324 + offset, 1000)));
        Assert.True(Blocked(map, P(0, 326 + offset, 1000), P(6000, 326 + offset, 1000)));
    }

    /// <summary>
    /// Index et préfiltres : sur une carte chargée (blocs de hauteurs variées, murs, jonctions), le test indexé et
    /// préfiltré rend exactement le test brut de tous les prismes, pour des yeux et des points visés de toutes les cases,
    /// rationnels et irrationnels, à plusieurs hauteurs.
    /// </summary>
    [Fact]
    public void IndexedTest_MatchesTheBruteForceTest_OnAClutteredMap()
    {
        TacticalMap map = Map(
            builder => builder
                .Block(new GridPosition(2, 1)).Block(new GridPosition(2, 2), 1000).Block(new GridPosition(3, 3), 1300)
                .Block(new GridPosition(5, 1), 1300).Block(new GridPosition(6, 2))
                .AddWall(new GridPosition(4, 4), Direction.E, WallType.Standard)
                .AddWall(new GridPosition(4, 3), Direction.E, WallType.Standard)
                .AddWall(new GridPosition(1, 4), Direction.S, WallType.Standard),
            columns: 8,
            rows: 6);
        Surd offset = 300 * Root2;
        var points = new List<Point3>();
        for (int column = 0; column < 8; column += 1)
        {
            for (int row = 0; row < 6; row += 1)
            {
                if (map.IsBlocked(new GridPosition(column, row)))
                {
                    continue;
                }

                points.Add(P(1500 * column, 1500 * row, (column + row) % 2 == 0 ? 1650 : 1050));
                points.Add(P((1500 * column) + offset, 1500 * row, 900));
            }
        }

        int blocked = 0;
        int pairs = 0;
        for (int i = 0; i < points.Count; i++)
        {
            for (int j = i + 1; j < points.Count; j += 3)
            {
                pairs++;
                blocked += Blocked(map, points[i], points[j]) ? 1 : 0;
            }
        }

        Assert.InRange(blocked, 1, pairs - 1);
    }

    // ------------------------------------------------------------------------------------------------
    // Champ de vision et portée (M7-C06)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Limites du champ pour les huit orientations et les quatre angles, avec u le vecteur entier de l'orientation et v,
    /// u tourné d'un quart de tour : 90° admet u, u ± v (limites à 45°), refuse u ± 2v et ±v ; 180° admet ±v (limites),
    /// refuse −u et −u ± v ; 270° admet −u ± v (limites), refuse −u ; 360° admet tout. d = 0 est toujours dedans. Un angle
    /// non prévu lève une exception.
    /// </summary>
    [Fact]
    public void FieldLimits_ForEveryOrientationAndAngle()
    {
        foreach (Direction heading in Enum.GetValues<Direction>())
        {
            (int ux, int uy) = heading.Offset();
            (int vx, int vy) = (-uy, ux);
            bool In(int degrees, int a, int b) =>
                SightGeometry.InField(heading, degrees, P(1500, 1500, 1650), P(1500 + (1000 * ((a * ux) + (b * vx))), 1500 + (1000 * ((a * uy) + (b * vy))), 0));

            foreach (int degrees in new[] { 90, 180, 270, 360 })
            {
                Assert.True(In(degrees, 0, 0), $"{heading} {degrees}° : d = 0.");
                Assert.True(In(degrees, 1, 0), $"{heading} {degrees}° : u.");
                Assert.True(In(degrees, 1, 1) && In(degrees, 1, -1), $"{heading} {degrees}° : u ± v.");
                Assert.Equal(degrees >= 180, In(degrees, 0, 1) && In(degrees, 0, -1));
                Assert.Equal(degrees >= 180, In(degrees, 1, 2) && In(degrees, 1, -2));
                Assert.Equal(degrees >= 270, In(degrees, -1, 1) && In(degrees, -1, -1));
                Assert.Equal(degrees >= 270, In(degrees, -1, 2));
                Assert.Equal(degrees == 360, In(degrees, -1, 0) || In(degrees, -2, 1) || In(degrees, -2, -1));
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => SightGeometry.InField(heading, 45, P(0, 0, 0), P(1, 0, 0)));
        }

        // Diagonale exacte : NE, cible à 45° exactement (plein est, dans ℚ(√2)) ; dedans à 90°.
        Assert.True(SightGeometry.InField(Direction.NE, 90, P(0, 0, 0), P(300 * Root2, 0, 0)));
        Assert.False(SightGeometry.InField(Direction.NE, 90, P(0, 0, 0), P(300 * Root2, 1, 0)));
    }

    [Fact]
    public void Range_IsThe3DDistance_BoundIncluded()
    {
        Assert.True(SightGeometry.InRange(P(0, 0, 0), P(3000, 4000, 12000), 13000));
        Assert.False(SightGeometry.InRange(P(0, 0, 0), P(3000, 4000, 12000), 12999));
        Surd offset = 300 * Root2;
        Assert.True(SightGeometry.InRange(P(0, 0, 0), P(offset, offset, 0), 600));
        Assert.False(SightGeometry.InRange(P(0, 0, 0), P(offset, offset, 0), 599));
        Assert.True(SightGeometry.InRange(P(5, 5, 5), P(5, 5, 5), 0));
    }
}
