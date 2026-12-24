using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Unité telle que l'oracle du penché la décrit : état physique de <see cref="ObservedUnit"/> et état de penché (M10-C01).
/// Construite depuis un <see cref="BattleUnitSetup"/>, jamais depuis la géométrie du moteur.
/// </summary>
internal sealed record LeanedUnit(ObservedUnit Unit, Lean Lean)
{
    /// <summary>+1 vers la droite de l'orientation, −1 vers la gauche, 0 au neutre.</summary>
    public int Sign => Lean switch
    {
        Lean.None => 0,
        Lean.Right => 1,
        Lean.Left => -1,
        _ => throw new InvalidOperationException($"État de penché inconnu : {Lean}."),
    };

    /// <summary>Paramètres de penché de la posture courante ; exigés d'une unité penchée, debout ou à genou (M10-C01, PA-8).</summary>
    public LeanShape Parameters
    {
        get
        {
            Assert.NotEqual(Lean.None, Lean);
            Assert.NotEqual(Posture.Prone, Unit.Posture);
            LeanShape? shape = Unit.Profile!.ShapeOf(Unit.Posture).Lean;
            Assert.NotNull(shape);
            return shape;
        }
    }

    public static LeanedUnit From(BattleUnitSetup setup) => new(ObservedUnit.From(setup), setup.Lean);
}

/// <summary>Partie du volume réel : prisme droit de base <paramref name="Vertices"/>, entre deux hauteurs (M10-C02).</summary>
internal sealed record OraclePart(Vec[] Vertices, int BottomMm, int TopMm);

/// <summary>
/// Oracle indépendant du penché (<c>MEC-0010</c>, M10-C02 à M10-C04), écrit d'après le seul texte de la fiche et bâti sur
/// <see cref="ObservationOracle"/> (centre du volume, œil et points visés neutres, ligne de vue de M7-C05, champ, portée),
/// <see cref="ExposureOracle"/> (18 points neutres de M8-C04) et <see cref="ExactOracles"/> (rotations et emprises). Aucun appel
/// de <c>BodyGeometry</c>, <c>UnitFootprints</c>, <c>Footprint</c>, <c>Exposure</c>, <c>Perception</c>, <c>SightGeometry</c> ni
/// <c>StepGeometry</c>. Mode commun : l'arithmétique exacte et les paramètres lus dans le profil, qui sont des données ;
/// ceux de la section 5 de la fiche sont en outre vérifiés par des attendus écrits à la main.
/// </summary>
/// <remarks>
/// <para>
/// <b>Lectures retenues.</b> « Axe de l'unité » (M10-C02) : l'axe vertical du centre du volume réel, comme pour les points visés
/// « sur l'axe » de M7-C02 annotée ; il ne se distingue de l'axe de la case que pour un volume ancré hors du centre, ce que
/// le profil expérimental n'a ni debout ni à genou. L'œil penché est l'œil de la posture, décalages propres compris, déplacé
/// ensuite de l'amplitude du profil (M10-C03).
/// </para>
/// <para>
/// <b>Points d'exposition</b> (M10-C04) : un point dont la hauteur est <i>au moins</i> celle du bas de la partie haute suit
/// celle-ci : milieu d'une des trois bandes égales de la largeur de la partie haute, dans le plan médian de cette partie ; tout
/// autre point est celui de <see cref="ExposureOracle.Points"/>.
/// </para>
/// </remarks>
internal sealed class LeanOracle(ObservationOracle sight)
{
    /// <summary>
    /// Lignes déjà calculées, par œil et par point : plusieurs états (penché à droite face au nord, à gauche face au sud)
    /// partagent la même géométrie. La clé est la géométrie exacte elle-même.
    /// </summary>
    private readonly Dictionary<(string Eye, string Point), bool> _lines = [];

    public LeanOracle(TacticalMap map)
        : this(new ObservationOracle(map))
    {
    }

    public ObservationOracle Sight { get; } = sight;

    /// <summary>Centre en plan de la partie haute : axe de l'unité, puis décalage latéral du profil du côté du penché (M10-C02).</summary>
    public Vec UpperCenter(LeanedUnit unit) =>
        Sight.BodyCenter(unit.Unit) + ObservationOracle.EyeOffset(unit.Unit.Orientation, 0, unit.Sign * unit.Parameters.UpperLateralMm);

    /// <summary>Volume réel (M10-C02) : une partie au neutre ; en penché, la partie basse puis la partie haute.</summary>
    public OraclePart[] Parts(LeanedUnit unit)
    {
        Vec[] posture = Sight.Footprint(unit.Unit);
        if (unit.Lean == Lean.None)
        {
            return [new OraclePart(posture, 0, unit.Unit.HeightMm)];
        }

        LeanShape shape = unit.Parameters;
        Vec[] upper = ExactOracles.FootprintVertices(
            UpperCenter(unit), Rational.Of(shape.UpperWidthMm, 2), Rational.Of(shape.UpperDepthMm, 2), unit.Unit.Orientation);
        return [new OraclePart(posture, 0, shape.UpperBottomMm), new OraclePart(upper, shape.UpperBottomMm, unit.Unit.HeightMm)];
    }

    /// <summary>Œil (M10-C03) : œil de la posture, décalé de l'amplitude du profil du côté du penché, à la même hauteur.</summary>
    public Point3 Eye(LeanedUnit unit)
    {
        Point3 eye = Sight.Eye(unit.Unit);
        if (unit.Lean == Lean.None)
        {
            return eye;
        }

        Vec offset = ObservationOracle.EyeOffset(unit.Unit.Orientation, 0, unit.Sign * unit.Parameters.EyeLateralMm);
        return new Point3(eye.X + offset.X, eye.Y + offset.Y, eye.Z);
    }

    /// <summary>Origine du tir (PA-3, M10-C03) : point distinct du profil, de même valeur que l'œil, penché ou non.</summary>
    public Point3 ShotOrigin(LeanedUnit unit) => Eye(unit);

    /// <summary>
    /// Points visés (M10-C04), dans l'ordre de M7-C02 : centre du dessus, centre à mi-hauteur, quatre coins du dessus. En
    /// penché, le centre et les coins du dessus sont ceux de la partie haute ; le centre à mi-hauteur est inchangé.
    /// </summary>
    public Point3[] AimPoints(LeanedUnit unit)
    {
        Point3[] neutral = Sight.AimPoints(unit.Unit).Select(aim => aim.Position).ToArray();
        if (unit.Lean == Lean.None)
        {
            return neutral;
        }

        Surd top = (Rational)unit.Unit.HeightMm;
        Vec center = UpperCenter(unit);
        return
        [
            new Point3(center.X, center.Y, top),
            neutral[1],
            .. Parts(unit)[1].Vertices.Select(corner => new Point3(corner.X, corner.Y, top)),
        ];
    }

    /// <summary>
    /// Les 18 points d'exposition (M8-C04, M10-C04), tranche après tranche de bas en haut (d'arrière en avant, couché) et de
    /// gauche à droite dans chaque tranche.
    /// </summary>
    public Point3[] ExposurePoints(LeanedUnit unit)
    {
        Point3[] points = ExposureOracle.Points(Sight, unit.Unit, unit.Unit.Profile!.Prone.EyeHeightMm).ToArray();
        if (unit.Lean == Lean.None)
        {
            return points;
        }

        LeanShape shape = unit.Parameters;
        Vec center = UpperCenter(unit);
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)unit.Unit.Orientation);
        for (int index = 0; index < points.Length; index++)
        {
            if (points[index].Z.CompareTo((Rational)shape.UpperBottomMm) < 0)
            {
                continue;
            }

            // Bande gauche, médiane ou droite : centres à −L/3, 0 et +L/3 du plan de symétrie de la partie haute.
            Rational lateral = Rational.Of(((index % 3) - 1) * (long)shape.UpperWidthMm, 3);
            Vec at = center + ExactOracles.Rotate(new Vec(lateral, 0), cos, sin);
            points[index] = new Point3(at.X, at.Y, points[index].Z);
        }

        return points;
    }

    /// <summary>Points de la tête : les trois points de la tranche d'exposition la plus haute (1 650 mm debout, 1 100 mm à genou).</summary>
    public Point3[] HeadPoints(LeanedUnit unit)
    {
        Assert.NotEqual(Posture.Prone, unit.Unit.Posture);
        return ExposurePoints(unit)[15..];
    }

    /// <summary>Lignes dégagées (M7-C05) de <paramref name="eye"/> vers chacun des points, dans leur ordre.</summary>
    public bool[] Clear(Point3 eye, IReadOnlyList<Point3> points)
    {
        string origin = Key(eye);
        return points.Select(point =>
        {
            (string Eye, string Point) key = (origin, Key(point));
            if (!_lines.TryGetValue(key, out bool clear))
            {
                clear = Sight.LineIsClear(eye, point);
                _lines.Add(key, clear);
            }

            return clear;
        }).ToArray();
    }

    /// <summary>Exposition de <paramref name="target"/> à <paramref name="shooter"/> dans son orientation : nombre de points sur 18.</summary>
    public int Count(LeanedUnit shooter, LeanedUnit target) => Clear(ShotOrigin(shooter), ExposurePoints(target)).Count(clear => clear);

    /// <summary>Vue (M7-C06) : au moins un point visé dans le champ, à portée et relié à l'œil par une ligne dégagée.</summary>
    public bool Sees(LeanedUnit observer, LeanedUnit target)
    {
        if (!observer.Unit.IsConscious || observer.Unit.Profile is not { ViewRangeMm: > 0 } profile)
        {
            return false;
        }

        Point3 eye = Eye(observer);
        return AimPoints(target).Any(point =>
            ObservationOracle.InField(observer.Unit.Orientation, profile.FieldOfViewDegrees, point.X - eye.X, point.Y - eye.Y)
            && ObservationOracle.InRange(eye, point, profile.ViewRangeMm)
            && Clear(eye, [point])[0]);
    }

    /// <summary>Une partie du volume réel chevauche-t-elle intérieurement, en plan, un obstacle fixe (PA-12) ?</summary>
    public bool OverlapsObstacle(LeanedUnit unit) =>
        Parts(unit).Any(part => Sight.Prisms.Any(prism =>
            ExactOracles.ClipRelation(part.Vertices, ExactOracles.BoxVertices(prism.MinX, prism.MinY, prism.MaxX, prism.MaxY)) == OracleRelation.Overlap));

    /// <summary>Les volumes réels de deux unités se chevauchent-ils intérieurement, en plan (PA-12 : une partie quelconque de chacune) ?</summary>
    public bool Overlap(LeanedUnit first, LeanedUnit second) =>
        Parts(first).Any(part => Parts(second).Any(other => ExactOracles.ClipRelation(part.Vertices, other.Vertices) == OracleRelation.Overlap));

    /// <summary>
    /// Emprise tout entière dans la carte ? Les bords extérieurs passent à une demi-case des centres des cases extrêmes.
    /// </summary>
    public bool InsideMap(LeanedUnit unit, TacticalMap map)
    {
        Rational low = -Rational.Of(map.CellWidthMm, 2);
        Rational right = low + ((long)map.Columns * map.CellWidthMm);
        Rational bottom = low + ((long)map.Rows * map.CellWidthMm);
        return Parts(unit).SelectMany(part => part.Vertices).All(vertex =>
            vertex.X.CompareTo(low) >= 0 && vertex.X.CompareTo(right) <= 0 && vertex.Y.CompareTo(low) >= 0 && vertex.Y.CompareTo(bottom) <= 0);
    }

    public static string Key(Point3 point) => ExposureOracle.Key(point.X, point.Y, point.Z);
}

/// <summary>
/// Unités penchées, cartes et réflexions des tests d'acceptation du penché (LOT-1W-P-1). Les paramètres de la section 5 de
/// <c>MEC-0010</c> sont recopiés ici, et non lus dans le moteur ; les unités sont créées par les API de production.
/// </summary>
internal static class LeanKit
{
    public const int CellMm = 1500;

    public static LeanShape StandingLean { get; } = new(EyeLateralMm: 600, UpperWidthMm: 600, UpperDepthMm: 600, UpperBottomMm: 1200, UpperLateralMm: 450);

    public static LeanShape KneelingLean { get; } = new(EyeLateralMm: 600, UpperWidthMm: 600, UpperDepthMm: 600, UpperBottomMm: 800, UpperLateralMm: 450);

    /// <summary>Fantassin de combat doté des paramètres de penché de la section 5 de la fiche.</summary>
    public static UnitProfile Infantry { get; } = With(StandingLean, KneelingLean);

    public static UnitProfile With(LeanShape? standing, LeanShape? kneeling) => CombatKit.Infantry with
    {
        Standing = CombatKit.Infantry.Standing with { Lean = standing },
        Kneeling = CombatKit.Infantry.Kneeling with { Lean = kneeling },
    };

    /// <summary>Même profil, amplitude de l'œil remplacée debout et à genou : variation confinée aux tests (P1-A04).</summary>
    public static UnitProfile WithAmplitude(int eyeLateralMm) =>
        With(StandingLean with { EyeLateralMm = eyeLateralMm }, KneelingLean with { EyeLateralMm = eyeLateralMm });

    public static BattleUnitSetup Soldier(
        string id, Side side, int column, int row, Direction facing, Posture posture = Posture.Standing, Lean lean = Lean.None, UnitProfile? profile = null) =>
        CombatKit.Fighter(id, side, column, row, facing, posture, profile: profile ?? Infantry) with { Lean = lean };

    public static LeanedUnit Of(BattleUnitSetup setup) => LeanedUnit.From(setup);

    /// <summary>Forme courte d'un état, pour les constats : « (5,5) debout E droite ».</summary>
    public static string Describe(BattleUnitSetup unit)
    {
        string posture = unit.Posture switch { Posture.Standing => "debout", Posture.Kneeling => "à genou", _ => "couché" };
        string lean = unit.Lean switch { Lean.Left => " gauche", Lean.Right => " droite", _ => string.Empty };
        return $"({unit.Position.Column},{unit.Position.Row}) {posture} {unit.Orientation}{lean}";
    }

    // ------------------------------------------------------------------------------------------------
    // Réflexion est-ouest : colonne c → C − 1 − c, orientation de rang r → −r, droite ↔ gauche
    // ------------------------------------------------------------------------------------------------

    public static Direction Mirror(Direction orientation) => (Direction)((8 - (int)orientation) % 8);

    public static Lean Mirror(Lean lean) => lean switch { Lean.Left => Lean.Right, Lean.Right => Lean.Left, _ => Lean.None };

    public static BattleUnitSetup Mirror(BattleUnitSetup unit, int columns) => unit with
    {
        Position = new GridPosition(columns - 1 - unit.Position.Column, unit.Position.Row),
        Orientation = Mirror(unit.Orientation),
        Lean = Mirror(unit.Lean),
    };

    public static TacticalMap Mirror(TacticalMap map)
    {
        var builder = new TacticalMapBuilder(map.Columns, map.Rows, map.CellWidthMm);
        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                var cell = new GridPosition(column, row);
                var image = new GridPosition(map.Columns - 1 - column, row);
                if (map.IsBlocked(cell))
                {
                    builder.Block(image, map.BlockHeightMm(cell));
                }

                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    builder.AddWall(image, Direction.W, east);
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    builder.AddWall(image, Direction.S, south);
                }
            }
        }

        return builder.Build();
    }

    /// <summary>Clé de l'image d'un point par la réflexion : x → (C − 1) · 1 500 − x.</summary>
    public static string MirrorKey(Surd x, Surd y, Surd z, int columns) =>
        ExposureOracle.Key((Surd)((columns - 1L) * CellMm) - x, y, z);
}
