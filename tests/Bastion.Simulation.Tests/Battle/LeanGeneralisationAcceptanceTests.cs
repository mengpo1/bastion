using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Cartes déterministes de la généralisation (P1-A07, C6), écrites à la main ou tirées d'une suite congruentielle fixe :
/// bâtiments, caisses, murets, murs d'arête sur les quatre côtés, obstacles jointifs par une arête ou par un coin.
/// </summary>
internal static class LeanMaps
{
    private static readonly WallType Thick = new("épais", 300m);

    public static string[] Names { get; } = ["ferme", "bâtiments", "caisses et murets", "murs d'arête", "mixte", "semée 1", "semée 2"];

    public static TacticalMap Of(string name) => name switch
    {
        "ferme" => ObservationScenario.Map(),
        "bâtiments" => Draw(
        [
            "............",
            "..##....#...", // (8,1) et (9,2) ne se touchent que par un coin.
            "..##.....#..",
            "............",
            "....#.......", // Façade en escalier.
            "....##...##.",
            "....###..##.",
            "............",
            ".#....##....",
            "............",
        ]),
        "caisses et murets" => Draw(
        [
            "............",
            "..c...mm....",
            "..c....m....",
            ".....c......", // (5,3) et (4,4), caisse et muret, jointifs par un coin.
            "...mm..c.cm.", // Caisse et muret jointifs par une arête.
            "..mm.....mc.",
            "............",
            ".c.c..mmmm..", // Créneau d'une case entre deux caisses.
            ".......c....",
            "............",
        ]),
        "murs d'arête" => Walls(
            Builder(12, 10),
            // Pièce de (3..5, 3..5), quatre côtés, une ouverture au nord et une à l'est.
            [
                (3, 3, Direction.N), (5, 3, Direction.N), (3, 3, Direction.W), (3, 4, Direction.W), (3, 5, Direction.W),
                (3, 5, Direction.S), (4, 5, Direction.S), (5, 5, Direction.S), (5, 3, Direction.E), (5, 5, Direction.E),
                // Murs isolés, sur chacun des quatre côtés d'une case libre, et un angle.
                (8, 2, Direction.N), (8, 4, Direction.E), (8, 6, Direction.S), (8, 8, Direction.W), (10, 7, Direction.N), (10, 7, Direction.E),
            ],
            // Murs épais (300 mm) : 150 mm dans chaque case.
            [(1, 7, Direction.E), (1, 8, Direction.E), (10, 3, Direction.S)]).Build(),
        "mixte" => Walls(
            Draw(Builder(12, 10),
            [
                "............",
                "..##..c.....",
                "..##....m...",
                "......#.....",
                ".c....#..#..",
                ".c......c...",
                "....m.......",
                "...##..#.#..", // Créneau d'une case entre deux blocs pleins.
                "............",
                "............",
            ]),
            // Murs dans le prolongement d'une façade, contre une caisse, contre un muret, et mur isolé.
            [
                (4, 2, Direction.S), (5, 2, Direction.S), (1, 5, Direction.S), (2, 5, Direction.S), (8, 2, Direction.E), (8, 3, Direction.E),
                (5, 7, Direction.E), (9, 8, Direction.N), (6, 5, Direction.W), (10, 5, Direction.N),
            ],
            [(4, 8, Direction.E)]).Build(),
        "semée 1" => Seeded(20261224),
        "semée 2" => Seeded(48271),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Carte inconnue."),
    };

    private static TacticalMapBuilder Builder(int columns, int rows) => new(columns, rows, 1500m);

    /// <summary>« # » : bloc plein de 3 000 mm ; « c » : caisse de 1 300 mm ; « m » : muret de 1 000 mm ; « . » : case libre.</summary>
    private static TacticalMapBuilder Draw(TacticalMapBuilder builder, string[] rows)
    {
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                var cell = new GridPosition(column, row);
                switch (rows[row][column])
                {
                    case '#':
                        builder.Block(cell);
                        break;
                    case 'c':
                        builder.Block(cell, ObservationScenario.CrateHeightMm);
                        break;
                    case 'm':
                        builder.Block(cell, ObservationScenario.LowWallHeightMm);
                        break;
                    default:
                        break;
                }
            }
        }

        return builder;
    }

    private static TacticalMap Draw(string[] rows) => Draw(Builder(rows[0].Length, rows.Length), rows).Build();

    private static TacticalMapBuilder Walls(
        TacticalMapBuilder builder, (int Column, int Row, Direction Side)[] standard, (int Column, int Row, Direction Side)[] thick)
    {
        foreach ((int column, int row, Direction side) in standard)
        {
            builder.AddWall(new GridPosition(column, row), side, WallType.Standard);
        }

        foreach ((int column, int row, Direction side) in thick)
        {
            builder.AddWall(new GridPosition(column, row), side, Thick);
        }

        return builder;
    }

    /// <summary>
    /// Carte semée par la suite x → 48 271·x mod (2³¹ − 1) : sur 100, 8 blocs pleins, 7 caisses, 5 murets ; sur chaque arête
    /// est ou sud, 8 murs standard et 2 épais.
    /// </summary>
    private static TacticalMap Seeded(long seed)
    {
        const int Columns = 12;
        const int Rows = 10;
        long value = seed;
        int Next()
        {
            value = value * 48271 % 2147483647;
            return (int)(value % 100);
        }

        TacticalMapBuilder builder = Builder(Columns, Rows);
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                var cell = new GridPosition(column, row);
                int draw = Next();
                if (draw < 20)
                {
                    builder.Block(cell, draw < 8 ? TacticalMap.FullHeightMm : draw < 15 ? ObservationScenario.CrateHeightMm : ObservationScenario.LowWallHeightMm);
                }

                foreach ((Direction side, bool inside) in new[] { (Direction.E, column + 1 < Columns), (Direction.S, row + 1 < Rows) })
                {
                    draw = Next();
                    if (inside && draw < 10)
                    {
                        builder.AddWall(cell, side, draw < 8 ? WallType.Standard : Thick);
                    }
                }
            }
        }

        return builder.Build();
    }

    public static IEnumerable<GridPosition> FreeCells(TacticalMap map) =>
        from row in Enumerable.Range(0, map.Rows)
        from column in Enumerable.Range(0, map.Columns)
        let cell = new GridPosition(column, row)
        where !map.IsBlocked(cell)
        select cell;

    /// <summary>Case libre dont un côté au moins porte un mur ou une case infranchissable : un abri où se pencher.</summary>
    public static bool IsSheltered(TacticalMap map, GridPosition cell) =>
        new[] { (Direction.N, 0, -1), (Direction.E, 1, 0), (Direction.S, 0, 1), (Direction.W, -1, 0) }.Any(side =>
        {
            var neighbour = new GridPosition(cell.Column + side.Item2, cell.Row + side.Item3);
            return map.Contains(neighbour) && (map.IsBlocked(neighbour) || map.WallBetween(cell, side.Item1) is not null);
        });

    /// <summary><paramref name="count"/> éléments régulièrement espacés d'une liste, choisis avant toute mesure.</summary>
    public static T[] Spread<T>(IEnumerable<T> items, int count)
    {
        T[] all = items.ToArray();
        return all.Length <= count ? all : Enumerable.Range(0, count).Select(index => all[((2 * index) + 1) * all.Length / (2 * count)]).ToArray();
    }
}

/// <summary>Contre-exemples connus de la seconde exigence de M8-C04 en penché, lecture étroite (P1-A07).</summary>
internal static class LeanHeadCounterexamples
{
    /// <summary>« tireur penché | cible | points de la cible exposés au tireur », par carte de <see cref="LeanMaps"/>.</summary>
    public static readonly (string Map, string Text)[] All =
    [
        ("ferme", """
            (2,6) debout E gauche | (15,5) à genou W gauche | 1
            (6,6) debout E gauche | (12,5) à genou W gauche | 1
            """),
        ("bâtiments", """
            (1,2) à genou SE droite | (8,5) à genou NW droite | 2
            (1,2) à genou SE droite | (8,5) debout NW droite | 2
            (1,2) debout SE droite | (8,5) à genou NW droite | 2
            (1,2) debout SE droite | (8,5) debout NW droite | 2
            (1,7) à genou SE droite | (9,9) à genou W gauche | 2
            (1,7) à genou SE droite | (9,9) debout W gauche | 2
            (1,7) debout SE droite | (9,9) à genou W gauche | 2
            (1,7) debout SE droite | (9,9) debout W gauche | 2
            (1,9) à genou NE gauche | (9,7) à genou W droite | 2
            (1,9) à genou NE gauche | (9,7) debout W droite | 2
            (1,9) debout NE gauche | (9,7) à genou W droite | 2
            (1,9) debout NE gauche | (9,7) debout W droite | 2
            (11,6) à genou W gauche | (3,8) à genou E | 6
            (11,6) à genou W gauche | (3,8) couché E | 1
            (11,6) à genou W gauche | (3,8) debout E | 6
            (11,6) debout W gauche | (3,8) à genou E | 6
            (11,6) debout W gauche | (3,8) couché E | 1
            (11,6) debout W gauche | (3,8) debout E | 6
            (8,2) à genou NW droite | (0,0) à genou E gauche | 2
            (8,2) à genou NW droite | (0,0) debout E gauche | 2
            (8,2) debout NW droite | (0,0) à genou E gauche | 2
            (8,2) debout NW droite | (0,0) debout E gauche | 2
            """),
        ("caisses et murets", """
            (2,4) à genou E gauche | (9,3) à genou W gauche | 1
            (3,8) à genou N droite | (5,0) à genou S | 1
            (7,9) à genou N droite | (9,1) à genou S | 2
            """),
        ("murs d'arête", """
            (10,6) à genou W droite | (2,0) à genou SE | 6
            (10,6) à genou W droite | (2,0) debout SE | 6
            (10,6) debout W droite | (2,0) à genou SE | 6
            (10,6) debout W droite | (2,0) debout SE | 6
            (5,2) à genou SE gauche | (8,9) à genou NW gauche | 4
            (5,2) à genou SE gauche | (8,9) debout NW gauche | 4
            (5,2) debout SE gauche | (8,9) à genou NW gauche | 4
            (5,2) debout SE gauche | (8,9) debout NW gauche | 4
            (8,8) à genou NW droite | (0,5) à genou E gauche | 16
            (8,8) à genou NW droite | (0,5) debout E gauche | 16
            (8,8) à genou W droite | (0,5) à genou E gauche | 16
            (8,8) à genou W droite | (0,5) debout E gauche | 16
            (8,8) debout NW droite | (0,5) à genou E gauche | 16
            (8,8) debout NW droite | (0,5) debout E gauche | 16
            (8,8) debout W droite | (0,5) à genou E gauche | 16
            (8,8) debout W droite | (0,5) debout E gauche | 16
            """),
        ("mixte", """
            (0,5) debout E droite | (9,6) à genou W droite | 2
            (0,5) debout E droite | (9,6) debout W droite | 2
            (6,0) à genou S gauche | (8,8) à genou N | 6
            (6,0) à genou S gauche | (8,8) couché N | 1
            (6,2) à genou SE gauche | (9,9) à genou NW gauche | 2
            (7,2) à genou S gauche | (8,9) à genou N gauche | 2
            """),
        ("semée 1", """
            (1,8) debout E droite | (5,9) couché W | 16
            (1,8) debout E droite | (6,9) couché W | 18
            (10,2) à genou W droite | (3,1) à genou E droite | 2
            (10,2) debout W droite | (3,1) à genou E droite | 3
            (11,0) à genou SW droite | (2,5) debout NE gauche | 2
            (11,0) à genou W gauche | (2,1) à genou E gauche | 2
            (11,4) à genou W gauche | (4,5) à genou E gauche | 2
            (11,7) à genou W gauche | (3,9) à genou E | 6
            (11,7) à genou W gauche | (3,9) couché E | 1
            (11,7) à genou W gauche | (3,9) debout E | 6
            (2,1) à genou E gauche | (9,0) à genou W gauche | 2
            (2,1) debout E gauche | (10,0) à genou W gauche | 1
            (2,1) debout E gauche | (9,0) à genou W gauche | 2
            (2,7) debout E droite | (9,8) à genou W droite | 1
            (2,7) debout E droite | (9,8) debout W droite | 2
            (3,5) debout E gauche | (11,4) à genou W gauche | 1
            (4,7) à genou N gauche | (3,0) à genou S gauche | 2
            (5,9) à genou N gauche | (3,1) à genou S | 6
            (5,9) à genou N gauche | (3,1) couché S | 1
            (5,9) debout N gauche | (3,1) à genou S | 6
            (5,9) debout N gauche | (3,1) couché S | 1
            (7,0) debout SW droite | (6,8) à genou N droite | 14
            (7,0) debout SW droite | (6,8) debout N droite | 14
            (7,4) à genou W droite | (0,2) à genou E gauche | 12
            (7,4) à genou W droite | (0,2) debout E gauche | 12
            (7,4) debout W droite | (0,2) à genou E gauche | 12
            (7,4) debout W droite | (0,2) debout E gauche | 12
            (8,1) à genou SE gauche | (10,9) debout N droite | 1
            (8,1) debout SE gauche | (10,9) à genou N droite | 1
            (8,1) debout SE gauche | (10,9) debout N droite | 2
            (9,2) debout S droite | (8,9) à genou N droite | 1
            (9,2) debout S droite | (8,9) debout N droite | 2
            (9,2) debout S gauche | (10,7) à genou N gauche | 1
            (9,2) debout S gauche | (10,9) à genou N gauche | 2
            (9,2) debout S gauche | (10,9) debout N gauche | 2
            """),
        ("semée 2", """
            (0,2) debout SE droite | (6,3) à genou W | 4
            (0,2) debout SE droite | (6,3) debout W | 4
            (1,2) debout E droite | (11,4) debout W | 4
            (1,2) debout E droite | (4,3) couché W | 11
            (1,2) debout E droite | (5,3) à genou W | 12
            (1,2) debout E droite | (5,3) couché W | 9
            (1,2) debout E droite | (5,3) debout W | 12
            (1,2) debout E droite | (7,3) à genou W gauche | 4
            (1,2) debout E droite | (7,3) debout W gauche | 4
            (1,2) debout E droite | (8,3) à genou W gauche | 2
            (1,2) debout E droite | (8,3) debout W gauche | 2
            (1,2) debout E droite | (8,4) debout W droite | 4
            (1,2) debout E droite | (9,4) à genou W droite | 2
            (1,2) debout E droite | (9,4) debout W droite | 4
            (1,5) à genou E gauche | (11,0) à genou SW | 12
            (1,5) à genou E gauche | (11,0) debout SW | 12
            (1,5) à genou NE gauche | (11,0) à genou SW | 8
            (1,5) à genou NE gauche | (11,0) debout SW | 10
            (1,5) debout E gauche | (11,0) à genou SW | 12
            (1,5) debout E gauche | (11,0) debout SW | 12
            (1,5) debout NE gauche | (11,0) à genou SW | 12
            (1,5) debout NE gauche | (11,0) debout SW | 12
            (10,6) à genou W droite | (0,5) à genou E | 12
            (10,6) à genou W droite | (0,5) debout E | 12
            (10,6) debout W droite | (0,5) à genou E | 12
            (10,6) debout W droite | (0,5) debout E | 12
            (11,4) debout W droite | (0,7) à genou E droite | 1
            (11,4) debout W droite | (0,7) debout E droite | 2
            (11,4) debout W droite | (5,3) à genou E droite | 1
            (11,4) debout W gauche | (5,5) à genou E gauche | 1
            (2,4) debout N gauche | (1,1) à genou S gauche | 1
            (3,0) debout S droite | (2,4) debout N | 4
            (4,6) debout N gauche | (0,0) à genou SE | 2
            (9,7) à genou W droite | (4,3) à genou SE gauche | 2
            (9,7) à genou W droite | (4,3) debout SE gauche | 2
            (9,7) debout W droite | (4,3) à genou SE gauche | 2
            (9,7) debout W droite | (4,3) debout SE gauche | 2
            (9,8) à genou N gauche | (7,3) debout S droite | 2
            (9,8) debout N gauche | (7,3) debout S droite | 4
            (9,9) à genou N gauche | (7,2) debout S droite | 2
            (9,9) debout N gauche | (7,2) debout S droite | 4
            """),
    ];

    public static IEnumerable<(BattleUnitSetup Shooter, BattleUnitSetup Target, int Exposed)> Of(string map) =>
        All.Where(entry => entry.Map == map)
            .SelectMany(entry => entry.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Select(line =>
            {
                string[] fields = line.Split('|', StringSplitOptions.TrimEntries);
                return (Parse("P1", Side.Player, fields[0]), Parse("H1", Side.Hostile, fields[1]), int.Parse(fields[2], System.Globalization.CultureInfo.InvariantCulture));
            });

    /// <summary>Lecture inverse de <see cref="LeanKit.Describe"/>.</summary>
    private static BattleUnitSetup Parse(string id, Side side, string text)
    {
        string[] words = text.Replace("à genou", "agenouillé", StringComparison.Ordinal).Split(' ');
        int[] cell = words[0].Trim('(', ')').Split(',').Select(value => int.Parse(value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Posture posture = words[1] switch { "debout" => Posture.Standing, "agenouillé" => Posture.Kneeling, _ => Posture.Prone };
        Lean lean = words.Length < 4 ? Lean.None : words[3] == "gauche" ? Lean.Left : Lean.Right;
        BattleUnitSetup unit = LeanKit.Soldier(id, side, cell[0], cell[1], Enum.Parse<Direction>(words[2]), posture, lean);
        Assert.Equal(text, LeanKit.Describe(unit));
        return unit;
    }
}

/// <summary>
/// Tests d'acceptation indépendants de la généralisation de la prise d'angle (LOT-1W-P-1, P1-A07 ; <c>MEC-0010</c>, C6, section
/// 9 ; <c>MEC-0008</c>, M8-C04) : égalité du moteur et de <see cref="LeanOracle"/> pour chaque vue et chaque compte
/// d'exposition, dans les deux sens, sur les sept cartes de <see cref="LeanMaps"/> ; mesure des deux exigences de M8-C04, tous
/// contre-exemples rapportés.
/// </summary>
/// <remarks>
/// <para>
/// <b>Échantillon</b>, fixé avant toute mesure : par carte, <see cref="ShooterCells"/> cases abritées (un mur ou un obstacle sur un
/// côté au moins) régulièrement espacées, tireur penché dans les huit orientations, des deux côtés, debout et à genou ;
/// <see cref="TargetCells"/> cases libres régulièrement espacées, où la cible prend tour à tour les dix états de
/// <see cref="TargetStates"/> (debout, à genou, couchée, penchée). Seuls sont écartés, et comptés, les états que la création
/// refuse (corps dans un mur, hors de la carte ou dans le tireur).
/// </para>
/// <para>
/// <b>Première exigence de M8-C04</b> (« derrière le muret de 1 000 mm du scénario de la touche 0, une cible à genou est moins
/// exposée qu'une cible debout »). Lecture testée : cible en (12..15, 1), tireur au sud du muret ; même case, même orientation, même
/// côté de penché ; « derrière le muret » : le muret masque au moins un des dix-huit points de la cible debout, qui garde au
/// moins un point exposé ; « moins exposée » : strictement moins de points exposés.
/// </para>
/// <para>
/// <b>Seconde exigence</b> (« un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête »). « Tireur » : la cible est
/// dans son champ sans rotation et lui expose au moins un point ; « une partie de sa tête » : au moins un des trois points de sa
/// tranche d'exposition la plus haute (1 650 mm debout, 1 100 mm à genou), relié à l'œil de la cible. Deux lectures de « l'œil dépasse
/// d'un abri » sont mesurées. <b>Étroite</b> : l'œil du tireur est à découvert pour l'œil de la cible (ligne d'œil à œil
/// dégagée). <b>Large</b>, celle des mesures E-03 et E-07 de l'étude : il suffit que le tireur ait une ligne de tir ; la cible peut alors
/// avoir l'œil lui-même masqué par son propre abri.
/// </para>
/// <para>
/// <b>Constat</b> : aucune des deux lectures n'est satisfaite partout. La lecture étroite l'est toujours au neutre (un point de la
/// tête est à la verticale de l'œil, à sa hauteur ou au-dessus) et face à un seul obstacle convexe (l'ombre d'un convexe est
/// convexe : elle ne peut couvrir les points à 450 et 650 mm de l'axe sans couvrir l'œil, à 600 mm entre eux). Elle échoue quand
/// l'œil passe par une fente entre deux obstacles, plus étroite que l'écart des points voisins (<see cref="LeanHeadCounterexamples"/>) : le tireur
/// est alors exposé à 0/18. La grille, l'amplitude et l'exigence sont des décisions du propriétaire : les tests figent la mesure,
/// ils n'en ajustent aucune.
/// </para>
/// </remarks>
public class LeanGeneralisationAcceptanceTests(ITestOutputHelper output)
{
    private const int ShooterCells = 5;
    private const int TargetCells = 6;

    /// <summary>États de cible essayés tour à tour : posture, penché, orientation.</summary>
    private static readonly (Posture Posture, Lean Lean, Direction Orientation)[] TargetStates =
    [
        (Posture.Standing, Lean.None, Direction.N),
        (Posture.Kneeling, Lean.Right, Direction.NE),
        (Posture.Prone, Lean.None, Direction.W),
        (Posture.Standing, Lean.Left, Direction.SW),
        (Posture.Kneeling, Lean.None, Direction.SE),
        (Posture.Standing, Lean.Right, Direction.W),
        (Posture.Prone, Lean.None, Direction.NW),
        (Posture.Kneeling, Lean.Left, Direction.S),
        (Posture.Standing, Lean.None, Direction.NE),
        (Posture.Kneeling, Lean.None, Direction.E),
    ];

    /// <summary>Couple mesuré par l'oracle : expositions et vues dans les deux sens, têtes et yeux.</summary>
    private sealed record Pair(
        BattleUnitSetup Shooter, BattleUnitSetup Target, int Outward, int Inward, bool Sees, bool Seen, bool HeadExposed, bool EyesClear, bool InField)
    {
        public bool IsFiring => InField && Outward > 0;

        public override string ToString() =>
            $"{LeanKit.Describe(Shooter)} → {LeanKit.Describe(Target)} : expose la cible à {Outward}/18, exposé à {Inward}/18, "
            + $"tête {(HeadExposed ? "exposée" : "cachée")}, d'œil à œil {(EyesClear ? "dégagé" : "masqué")}";
    }

    private sealed record Sample(Pair[] Pairs, int Shooters, int RefusedShooters, int RefusedTargets);

    /// <summary>Échantillons déjà mesurés, partagés par les tests de la classe (exécutés l'un après l'autre).</summary>
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<Sample>> Samples = new();

    private static Sample SampleOf(string name) => Samples.GetOrAdd(name, key => new Lazy<Sample>(() => Measure(key))).Value;

    private static Sample Measure(string name)
    {
        TacticalMap map = LeanMaps.Of(name);
        var oracle = new LeanOracle(map);
        GridPosition[] free = LeanMaps.FreeCells(map).ToArray();
        var pairs = new List<Pair>();
        int shooters = 0;
        int refusedShooters = 0;
        int refusedTargets = 0;
        int state = 0;
        foreach (GridPosition cell in LeanMaps.Spread(free.Where(cell => LeanMaps.IsSheltered(map, cell)), ShooterCells))
        {
            foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
            {
                foreach (Lean lean in new[] { Lean.Left, Lean.Right })
                {
                    foreach (Direction orientation in Enum.GetValues<Direction>())
                    {
                        BattleUnitSetup shooter = LeanKit.Soldier("P1", Side.Player, cell.Column, cell.Row, orientation, posture, lean);
                        if (!IsFree(oracle, map, shooter))
                        {
                            refusedShooters++;
                            continue;
                        }

                        shooters++;
                        foreach (GridPosition place in LeanMaps.Spread(free.Where(place => place != cell), TargetCells))
                        {
                            (Posture targetPosture, Lean targetLean, Direction targetOrientation) = TargetStates[state++ % TargetStates.Length];
                            BattleUnitSetup target = LeanKit.Soldier("H1", Side.Hostile, place.Column, place.Row, targetOrientation, targetPosture, targetLean);
                            if (!IsFree(oracle, map, target) || oracle.Overlap(LeanKit.Of(shooter), LeanKit.Of(target)))
                            {
                                refusedTargets++;
                                continue;
                            }

                            pairs.Add(Measure(oracle, shooter, target));
                        }
                    }
                }
            }
        }

        return new Sample(pairs.ToArray(), shooters, refusedShooters, refusedTargets);
    }

    private static bool IsFree(LeanOracle oracle, TacticalMap map, BattleUnitSetup unit) =>
        !oracle.OverlapsObstacle(LeanKit.Of(unit)) && oracle.InsideMap(LeanKit.Of(unit), map);

    private static Pair Measure(LeanOracle oracle, BattleUnitSetup shooterSetup, BattleUnitSetup targetSetup)
    {
        LeanedUnit shooter = LeanKit.Of(shooterSetup);
        LeanedUnit target = LeanKit.Of(targetSetup);
        Point3 eye = oracle.Eye(shooter);
        Point3 back = oracle.Eye(target);
        return new Pair(
            shooterSetup,
            targetSetup,
            oracle.Count(shooter, target),
            oracle.Count(target, shooter),
            oracle.Sees(shooter, target),
            oracle.Sees(target, shooter),
            oracle.Clear(back, oracle.HeadPoints(shooter)).Contains(true),
            oracle.Clear(back, [eye])[0],
            oracle.AimPoints(target).Any(point => ObservationOracle.InField(
                shooterSetup.Orientation, shooterSetup.Profile!.FieldOfViewDegrees, point.X - eye.X, point.Y - eye.Y)));
    }

    public static TheoryData<string> Maps()
    {
        var data = new TheoryData<string>();
        foreach (string name in LeanMaps.Names)
        {
            data.Add(name);
        }

        return data;
    }

    // ------------------------------------------------------------------------------------------------
    // Égalité du moteur et de l'oracle
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Chaque couple de l'échantillon : exposition de la cible au tireur penché, exposition du tireur en retour, vues dans les deux
    /// sens, égales pour le moteur et pour l'oracle.
    /// </summary>
    [Theory]
    [MemberData(nameof(Maps))]
    public void EngineMatchesTheOracle_ForEverySightAndExposure(string name)
    {
        TacticalMap map = LeanMaps.Of(name);
        Sample sample = SampleOf(name);
        var mismatches = new List<string>();
        foreach (Pair pair in sample.Pairs)
        {
            BattleUnit shooter = CombatKit.Unit(pair.Shooter);
            BattleUnit target = CombatKit.Unit(pair.Target);
            int outward = Exposure.ExposedPoints(map, Perception.Eye(shooter, map.CellWidthMm), target);
            int inward = Exposure.ExposedPoints(map, Perception.Eye(target, map.CellWidthMm), shooter);
            bool sees = Perception.Sees(map, shooter, target);
            bool seen = Perception.Sees(map, target, shooter);
            if ((outward, inward, sees, seen) != (pair.Outward, pair.Inward, pair.Sees, pair.Seen))
            {
                mismatches.Add($"{pair} ; moteur : {outward}/18, {inward}/18 ; vues moteur {sees}/{seen}, oracle {pair.Sees}/{pair.Seen}");
            }
        }

        int partial = sample.Pairs.Count(pair => pair.Outward is > 0 and < 18 || pair.Inward is > 0 and < 18);
        output.WriteLine(
            $"{name} : {sample.Shooters} tireurs penchés ({sample.RefusedShooters} refusés par un obstacle), {sample.Pairs.Length} couples, soit "
            + $"{2 * sample.Pairs.Length} expositions et {2 * sample.Pairs.Length} vues comparées ({sample.RefusedTargets} cibles écartées) ; "
            + $"expositions partielles {partial}, nulles {sample.Pairs.Count(pair => pair.Outward == 0)}, cibles vues {sample.Pairs.Count(pair => pair.Sees)}, tireurs vus {sample.Pairs.Count(pair => pair.Seen)}");
        output.WriteLine("  couples par état de cible : " + string.Join(", ", sample.Pairs
            .GroupBy(pair => (pair.Target.Posture, Leaned: pair.Target.Lean != Lean.None))
            .Select(group => $"{group.Key.Posture}{(group.Key.Leaned ? " penchée" : string.Empty)} {group.Count()}")));
        Assert.True(mismatches.Count == 0, $"{mismatches.Count} écarts :\n" + string.Join("\n", mismatches.Take(30)));
        Assert.True(sample.Pairs.Length >= 300, $"{sample.Pairs.Length} couples seulement.");
        Assert.True(partial >= 30, $"{partial} expositions partielles seulement.");
    }

    /// <summary>
    /// Les mêmes égalités dans des batailles réelles (création, vues des deux camps, aperçu de tir), sur un couple sur vingt-trois
    /// de l'échantillon ; et l'acceptation des corps par la création : une unité penchée est refusée si et seulement si l'une de ses
    /// deux parties chevauche un mur ou un obstacle.
    /// </summary>
    [Fact]
    public void RealBattles_MatchTheOracle()
    {
        int battles = 0;
        int previews = 0;
        int rotations = 0;
        int refused = 0;
        foreach (string name in LeanMaps.Names)
        {
            TacticalMap map = LeanMaps.Of(name);
            var oracle = new LeanOracle(map);
            Pair[] pairs = SampleOf(name).Pairs;
            for (int index = 0; index < pairs.Length; index += 23)
            {
                Pair pair = pairs[index];
                BattleState state = CombatKit.Start(map, [pair.Shooter, pair.Target]);
                Assert.True(pair.Sees == (CombatKit.Bases(state, Side.Player, "H1")?.Contains("Sight", StringComparison.Ordinal) ?? false), $"{name} : {pair}");
                Assert.True(pair.Seen == (CombatKit.Bases(state, Side.Hostile, "P1")?.Contains("Sight", StringComparison.Ordinal) ?? false), $"{name} : {pair}");
                battles++;

                ShotPreview preview = BattleRules.PreviewShot(
                    CombatKit.Start(map, [pair.Shooter, pair.Target], CombatKit.Declare(Side.Player, "H1")), CombatKit.Id("P1"), CombatKit.Id("H1"), FireMode.Aimed);
                if (pair.InField)
                {
                    Assert.True(pair.Outward == preview.Plan!.ExposedPoints, $"{name} : {pair} ; aperçu {preview.Plan.ExposedPoints}/18");
                    Assert.Equal(0, preview.Plan.RotationEighths);
                    Assert.Equal(pair.Outward > 0, preview.Valid);
                    previews++;
                }
                else
                {
                    // La rotation d'un tireur penché relève de P-2 : aucun tir n'est possible hors du champ.
                    Assert.False(preview.Valid, $"{name} : {pair}");
                    rotations++;
                }
            }

            foreach (GridPosition cell in LeanMaps.Spread(LeanMaps.FreeCells(map).Where(cell => LeanMaps.IsSheltered(map, cell)), ShooterCells))
            {
                // Un scénario de combat exige un ennemi : neutre, à deux cases au moins, sans effet sur l'acceptation du corps.
                GridPosition far = LeanMaps.FreeCells(map).Last(place => Math.Max(Math.Abs(place.Column - cell.Column), Math.Abs(place.Row - cell.Row)) >= 2);
                BattleUnitSetup enemy = LeanKit.Soldier("H1", Side.Hostile, far.Column, far.Row, Direction.N);
                foreach (Lean lean in new[] { Lean.Left, Lean.Right })
                {
                    foreach (Direction orientation in Enum.GetValues<Direction>())
                    {
                        BattleUnitSetup unit = LeanKit.Soldier("P1", Side.Player, cell.Column, cell.Row, orientation, Posture.Standing, lean);
                        bool accepted = BattleRules.Create(CombatKit.Scenario(map, [unit, enemy])).Succeeded;
                        Assert.True(IsFree(oracle, map, unit) == accepted, $"{name} : {LeanKit.Describe(unit)}, création {(accepted ? "acceptée" : "refusée")}");
                        refused += accepted ? 0 : 1;
                    }
                }
            }
        }

        output.WriteLine($"{battles} batailles, {previews} aperçus de tir sans rotation, {rotations} hors du champ, {refused} créations refusées comme prévu");
        Assert.True(battles >= 100 && previews >= 30 && refused > 0);
    }

    // ------------------------------------------------------------------------------------------------
    // Première exigence de M8-C04 : le muret de la touche 0
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Première exigence, unité penchée comprise, sur quatre cases de cible, huit orientations et trois états de penché, contre des
    /// tireurs au sud du muret, dans les trois postures. Constat : elle est satisfaite pour tout tireur debout ou à genou ; contre
    /// un tireur couché au sud-ouest, qui voit au-delà du bout ouest du muret, le haut du corps penché d'une cible en (12,1) déborde de
    /// côté et la compte autant à genou que debout. Compte exact de ces égalités, toutes rapportées.
    /// </summary>
    [Fact]
    public void FirstRequirement_BehindTheLowWall_KneelingIsLessExposed_ExceptAroundItsEnd()
    {
        TacticalMap map = ObservationScenario.Map();
        var oracle = new LeanOracle(map);
        (int Column, int Row)[] cells = [(10, 3), (9, 4), (9, 5), (8, 7), (11, 5), (14, 4), (12, 7), (15, 8)];
        string[] lowWall = ["bloc (12,2)", "bloc (13,2)", "bloc (14,2)", "bloc (15,2)"];
        int behind = 0;
        int beside = 0;
        int hidden = 0;
        var counterexamples = new List<(Posture Shooter, string Text)>();
        foreach ((int column, int row) in cells)
        {
            foreach (Posture posture in Enum.GetValues<Posture>())
            {
                BattleUnitSetup shooter = LeanKit.Soldier("P1", Side.Player, column, row, Direction.N, posture);
                BattleUnit engineShooter = CombatKit.Unit(shooter);
                Point3 eye = oracle.Eye(LeanKit.Of(shooter));
                for (int targetColumn = 12; targetColumn <= 15; targetColumn++)
                {
                    foreach (Lean lean in Enum.GetValues<Lean>())
                    {
                        foreach (Direction orientation in Enum.GetValues<Direction>())
                        {
                            BattleUnitSetup standing = LeanKit.Soldier("H1", Side.Hostile, targetColumn, 1, orientation, Posture.Standing, lean);
                            BattleUnitSetup kneeling = LeanKit.Soldier("H1", Side.Hostile, targetColumn, 1, orientation, Posture.Kneeling, lean);
                            Point3[] points = oracle.ExposurePoints(LeanKit.Of(standing));
                            int high = oracle.Clear(eye, points).Count(clear => clear);
                            int low = oracle.Count(LeanKit.Of(shooter), LeanKit.Of(kneeling));
                            Assert.Equal(high, Exposure.ExposedPoints(map, Perception.Eye(engineShooter, map.CellWidthMm), CombatKit.Unit(standing)));
                            Assert.Equal(low, Exposure.ExposedPoints(map, Perception.Eye(engineShooter, map.CellWidthMm), CombatKit.Unit(kneeling)));
                            Assert.True(low <= high, "À genou, une cible n'est jamais plus exposée que debout ici.");
                            if (high == 0)
                            {
                                hidden++;
                            }
                            else if (high == 18 || !points.Any(point => lowWall.Contains(oracle.Sight.FirstBlocker(eye, point))))
                            {
                                beside++;
                            }
                            else
                            {
                                behind++;
                                if (low >= high)
                                {
                                    counterexamples.Add((posture, $"{LeanKit.Describe(shooter)} → {LeanKit.Describe(standing)} : debout {high}/18, à genou {low}/18"));
                                }
                            }
                        }
                    }
                }
            }
        }

        output.WriteLine($"derrière le muret {behind}, hors de son masque {beside}, cible entièrement cachée {hidden} ; contre-exemples {counterexamples.Count}");
        counterexamples.ForEach(entry => output.WriteLine("  " + entry.Text));
        Assert.All(counterexamples, entry => Assert.Equal(Posture.Prone, entry.Shooter));
        Assert.Equal(18, counterexamples.Count);
    }

    // ------------------------------------------------------------------------------------------------
    // Seconde exigence de M8-C04 : la tête d'un tireur dont l'œil dépasse
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Mesure de la seconde exigence sur l'échantillon, selon les deux lectures (remarques de la classe) : nombre exact de
    /// situations et de contre-exemples, tous rapportés. L'échantillon ne contient aucun contre-exemple de la lecture étroite, qui en a
    /// pourtant (test suivant) ; la lecture large n'est pas satisfaite.
    /// </summary>
    [Fact]
    public void SecondRequirement_MeasuredOnTheSample()
    {
        int narrow = 0;
        int narrowFailures = 0;
        int wide = 0;
        int wideFailures = 0;
        int noReply = 0;
        foreach (string name in LeanMaps.Names)
        {
            foreach (Pair pair in SampleOf(name).Pairs.Where(pair => pair.IsFiring))
            {
                wide++;
                narrow += pair.EyesClear ? 1 : 0;
                if (!pair.HeadExposed)
                {
                    wideFailures++;
                    narrowFailures += pair.EyesClear ? 1 : 0;
                    noReply += pair.Inward == 0 ? 1 : 0;
                    output.WriteLine($"{(pair.EyesClear ? "ÉTROITE" : "large")} — {name} : {pair}");
                }
            }
        }

        output.WriteLine($"lecture étroite : {narrowFailures} contre-exemples sur {narrow} situations ; lecture large : {wideFailures} sur {wide}, dont {noReply} où le tireur n'a aucun point exposé");
        Assert.Equal((606, 0, 641, 25, 22), (narrow, narrowFailures, wide, wideFailures, noReply));
    }

    /// <summary>
    /// Contre-exemples de la lecture étroite, tous réels : l'œil du tireur penché est vu de l'œil de la cible, le tireur l'a dans son
    /// champ et a une ligne de tir, et aucun de ses dix-huit points, tête comprise, n'est exposé en retour. Liste complète des
    /// contre-exemples d'une énumération faite une fois, hors de la suite, sur les sept cartes : tireurs penchés de toutes les cases
    /// abritées, cibles de toutes les cases libres tournées vers le tireur, debout, à genou, couchées ou penchées (685 890 situations de la
    /// lecture étroite). Chaque cas est vérifié ici par l'oracle et par le moteur.
    /// </summary>
    [Theory]
    [MemberData(nameof(Maps))]
    public void SecondRequirement_KnownCounterexamplesOfTheNarrowReading_AreReal(string name)
    {
        TacticalMap map = LeanMaps.Of(name);
        var oracle = new LeanOracle(map);
        int count = 0;
        foreach ((BattleUnitSetup shooterSetup, BattleUnitSetup targetSetup, int exposed) in LeanHeadCounterexamples.Of(name))
        {
            Assert.True(IsFree(oracle, map, shooterSetup) && IsFree(oracle, map, targetSetup));
            Pair pair = Measure(oracle, shooterSetup, targetSetup);
            string context = $"{name} : {pair}";
            Assert.True(pair.IsFiring && pair.EyesClear && !pair.HeadExposed && pair.Inward == 0, context);
            Assert.True(exposed == pair.Outward, context);

            BattleState state = CombatKit.Start(map, [shooterSetup, targetSetup]);
            BattleUnit shooter = state.Units.Single(unit => unit.Id == shooterSetup.Id);
            BattleUnit target = state.Units.Single(unit => unit.Id == targetSetup.Id);
            var sight = SightGeometry.Of(map);
            var eye = Perception.Eye(shooter, map.CellWidthMm);
            var back = Perception.Eye(target, map.CellWidthMm);
            Assert.False(sight.IsBlocked(back, eye), context);
            Assert.True(Exposure.ExposedPoints(map, eye, target) == exposed, context);
            Assert.True(Exposure.ExposedPoints(map, back, shooter) == 0, context);
            count++;
        }

        output.WriteLine($"{name} : {count} contre-exemples vérifiés");
        Assert.Equal(LeanHeadCounterexamples.Of(name).Count(), count);
        Assert.NotEqual(0, count);
    }

    /// <summary>
    /// Au neutre, la lecture étroite est toujours satisfaite : si l'œil est à découvert, le point central de la tête, à la verticale de
    /// l'œil et jamais plus bas, l'est aussi. Vérifié sur les cases de l'échantillon.
    /// </summary>
    [Fact]
    public void SecondRequirement_NarrowReading_HoldsForNeutralShooters()
    {
        int checkedEyes = 0;
        foreach (string name in LeanMaps.Names)
        {
            TacticalMap map = LeanMaps.Of(name);
            var oracle = new LeanOracle(map);
            GridPosition[] free = LeanMaps.FreeCells(map).ToArray();
            foreach (GridPosition cell in LeanMaps.Spread(free.Where(cell => LeanMaps.IsSheltered(map, cell)), ShooterCells))
            {
                foreach (Posture posture in new[] { Posture.Standing, Posture.Kneeling })
                {
                    LeanedUnit shooter = LeanKit.Of(LeanKit.Soldier("P1", Side.Player, cell.Column, cell.Row, Direction.N, posture));
                    foreach (GridPosition place in LeanMaps.Spread(free.Where(place => place != cell), 20))
                    {
                        foreach (Posture enemy in Enum.GetValues<Posture>())
                        {
                            Point3 back = oracle.Eye(LeanKit.Of(LeanKit.Soldier("H1", Side.Hostile, place.Column, place.Row, Direction.N, enemy)));
                            if (oracle.Clear(back, [oracle.Eye(shooter)])[0])
                            {
                                checkedEyes++;
                                Assert.True(oracle.Clear(back, oracle.HeadPoints(shooter))[1], $"{name} : {cell} {posture} vu de {place} {enemy}");
                            }
                        }
                    }
                }
            }
        }

        output.WriteLine($"{checkedEyes} yeux neutres à découvert, tête toujours exposée");
        Assert.True(checkedEyes >= 500, $"{checkedEyes} situations seulement.");
    }
}
