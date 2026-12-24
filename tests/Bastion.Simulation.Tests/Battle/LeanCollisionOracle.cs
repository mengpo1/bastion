using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Oracle indépendant du corps penché pour les collisions, la vue et l'exposition des tests A01, A03, A08 et A09 du
/// LOT-1W-P-1, écrit d'après les seuls textes de <c>MEC-0010</c> (M10-C02 à M10-C04, section 5) : partie basse, volume de la
/// posture ; partie haute, boîte des dimensions du profil, centrée sur l'axe puis décalée latéralement ; collisions sur
/// l'union exacte des deux emprises. Les emprises et leurs relations viennent de <see cref="ExactOracles"/> (rotations
/// élémentaires, découpage de Sutherland–Hodgman, différence de Minkowski), les obstacles de
/// <see cref="ObservationOracle.Prisms"/>, les lignes de vue de <see cref="ObservationOracle.LineIsClear"/>. Aucun appel à la
/// géométrie du moteur ; seule l'arithmétique exacte est commune.
/// </summary>
internal static class LeanCollisionOracle
{
    /// <summary>+1 à droite, −1 à gauche, 0 au neutre.</summary>
    public static int Sign(Lean lean) => lean switch
    {
        Lean.Right => 1,
        Lean.Left => -1,
        Lean.None => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(lean)),
    };

    /// <summary>Direction de la grille vers laquelle l'unité se penche : un quart de tour depuis sa face, à droite ou à gauche.</summary>
    public static Direction Toward(Direction facing, Lean lean) => ExactOracles.Turn(facing, 2 * Sign(lean));

    /// <summary>Emprises des parties : une au neutre ; en penché, la basse puis la haute.</summary>
    public static List<Vec[]> Parts(BattleUnitSetup unit, int cellMm = 1500)
    {
        Vec center = Center(unit, cellMm);
        var parts = new List<Vec[]>
        {
            ExactOracles.FootprintVertices(center, Rational.Of(unit.Body.WidthMm, 2), Rational.Of(unit.Body.DepthMm, 2), unit.Orientation),
        };
        if (unit.Lean != Lean.None)
        {
            LeanShape shape = ShapeOf(unit);
            parts.Add(ExactOracles.FootprintVertices(
                center + ObservationOracle.EyeOffset(unit.Orientation, 0, Sign(unit.Lean) * shape.UpperLateralMm),
                Rational.Of(shape.UpperWidthMm, 2),
                Rational.Of(shape.UpperDepthMm, 2),
                unit.Orientation));
        }

        return parts;
    }

    /// <summary>Les intérieurs des unions se chevauchent-ils ? Vrai dès qu'une paire de parties se chevauche.</summary>
    public static bool Overlap(IEnumerable<Vec[]> first, IReadOnlyList<Vec[]> second) =>
        first.Any(a => second.Any(b => ExactOracles.ClipRelation(a, b) == OracleRelation.Overlap));

    /// <summary>Les unions fermées se rencontrent-elles, par contact ou par chevauchement ?</summary>
    public static bool Meet(IEnumerable<Vec[]> first, IReadOnlyList<Vec[]> second) =>
        first.Any(a => second.Any(b => ExactOracles.ClipRelation(a, b) != OracleRelation.Separated));

    /// <summary>
    /// L'union tient-elle dans la carte sans chevaucher un obstacle fixe (mur, case infranchissable) ? Contact admis, bord de
    /// la carte compris.
    /// </summary>
    public static bool FitsMap(TacticalMap map, IReadOnlyList<Vec[]> parts)
    {
        Rational half = Rational.Of(map.CellWidthMm, 2);
        Surd maxX = Rational.Of((long)map.Columns * map.CellWidthMm, 1) - half;
        Surd maxY = Rational.Of((long)map.Rows * map.CellWidthMm, 1) - half;
        Surd min = -(Surd)half;
        bool inside = parts.All(part => part.All(v =>
            v.X.CompareTo(min) >= 0 && v.Y.CompareTo(min) >= 0 && v.X.CompareTo(maxX) <= 0 && v.Y.CompareTo(maxY) <= 0));
        return inside && !new ObservationOracle(map).Prisms.Any(prism =>
            Overlap(parts, [ExactOracles.BoxVertices(prism.MinX, prism.MinY, prism.MaxX, prism.MaxY)]));
    }

    /// <summary>Enveloppe convexe des parties : modèle erroné dont l'union doit se distinguer.</summary>
    public static Vec[] Hull(IReadOnlyList<Vec[]> parts) => [.. ExactOracles.ConvexHull(parts.SelectMany(part => part))];

    /// <summary>
    /// Translation de <paramref name="moving"/> de <paramref name="displacement"/> contre des parties immobiles : y a-t-il
    /// chevauchement intérieur sur [0, 1], et rencontre fermée à un instant autre que 0 ? (Minkowski, oracle O3.)
    /// </summary>
    public static (bool Overlaps, bool MeetsAfterStart) Sweep(Vec[] moving, Vec displacement, IReadOnlyList<Vec[]> still)
    {
        bool overlaps = false;
        bool meets = false;
        foreach (Vec[] part in still)
        {
            (OracleInterval closed, OracleInterval open) = ExactOracles.MinkowskiTimes(moving, displacement, part);
            overlaps |= !open.IsEmpty && open.Upper.Sign > 0 && open.Lower.CompareTo(1) < 0;
            meets |= !closed.IsEmpty && closed.Upper.Sign > 0 && closed.Lower.CompareTo(1) <= 0;
        }

        return (overlaps, meets);
    }

    /// <summary>Œil (M10-C03) : œil de la posture, décalé latéralement de l'amplitude, à la même hauteur.</summary>
    public static Point3 Eye(BattleUnitSetup unit, int cellMm = 1500)
    {
        PostureShape shape = unit.Profile!.ShapeOf(unit.Posture);
        int lateral = shape.EyeLateralMm + (unit.Lean == Lean.None ? 0 : Sign(unit.Lean) * ShapeOf(unit).EyeLateralMm);
        Vec at = Center(unit, cellMm) + ObservationOracle.EyeOffset(unit.Orientation, shape.EyeForwardMm, lateral);
        return new Point3(at.X, at.Y, (Rational)shape.EyeHeightMm);
    }

    /// <summary>
    /// Points exposés d'une cible debout ou à genou (M10-C04) : tranche i à (2i + 1)/12 de la hauteur ; bandes au milieu des
    /// tiers de la largeur de la partie basse ou, à partir du bas de la partie haute, de la partie haute décalée.
    /// </summary>
    public static int Exposed(TacticalMap map, BattleUnitSetup shooter, BattleUnitSetup target)
    {
        var oracle = new ObservationOracle(map);
        Point3 eye = Eye(shooter);
        int count = 0;
        for (int slice = 0; slice < 6; slice++)
        {
            Rational height = Rational.Of(((2L * slice) + 1) * target.Body.HeightMm, 12);
            bool upper = target.Lean != Lean.None && height.CompareTo(ShapeOf(target).UpperBottomMm) >= 0;
            int width = upper ? ShapeOf(target).UpperWidthMm : target.Body.WidthMm;
            int shift = upper ? Sign(target.Lean) * ShapeOf(target).UpperLateralMm : 0;
            for (int band = -1; band <= 1; band++)
            {
                (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)target.Orientation);
                Vec at = Center(target, map.CellWidthMm)
                    + ExactOracles.Rotate(new Vec(Rational.Of(band * (long)width, 3) + (Rational)shift, 0), cos, sin);
                count += oracle.LineIsClear(eye, new Point3(at.X, at.Y, height)) ? 1 : 0;
            }
        }

        return count;
    }

    private static LeanShape ShapeOf(BattleUnitSetup unit) =>
        unit.Profile!.ShapeOf(unit.Posture).Lean ?? throw new InvalidOperationException($"{unit.Id} n'a pas de paramètres de penché.");

    private static Vec Center(BattleUnitSetup unit, int cellMm) =>
        new Vec((Rational)((long)unit.Position.Column * cellMm), (Rational)((long)unit.Position.Row * cellMm))
        + ObservationOracle.EyeOffset(unit.Orientation, unit.Body.ForwardOffsetMm, 0);
}

/// <summary>
/// Unités et cartes des tests A01, A03, A08 et A09 du LOT-1W-P-1. Le repère des commentaires est centré sur la case de l'unité
/// penchée, en millimètres : x vers l'est, y vers le sud ; case de ±750.
/// </summary>
internal static class LeanCollisionKit
{
    /// <summary>Paramètres de la section 5 de <c>MEC-0010</c>, écrits ici et non lus dans le moteur.</summary>
    public static readonly LeanShape StandingLean = new(600, 600, 600, 1200, 450);

    public static readonly LeanShape KneelingLean = new(600, 600, 600, 800, 450);

    /// <summary>Fantassin armé dont les deux postures dressées portent les paramètres de penché.</summary>
    public static readonly UnitProfile Rifleman = WithLean(StandingLean, KneelingLean);

    public static readonly Lean[] Sides = [Lean.Left, Lean.Right];

    public static readonly Direction[] Headings = Enum.GetValues<Direction>();

    public static readonly Posture[] Upright = [Posture.Standing, Posture.Kneeling];

    public static UnitProfile WithLean(LeanShape? standing, LeanShape? kneeling = null, LeanShape? prone = null) =>
        Infantry with
        {
            Standing = Infantry.Standing with { Lean = standing },
            Kneeling = Infantry.Kneeling with { Lean = kneeling },
            Prone = Infantry.Prone with { Lean = prone },
        };

    /// <summary>Même profil, sans vue (portée nulle) : seuls les contacts et les collisions font connaître une unité.</summary>
    public static UnitProfile Blind(UnitProfile profile) => profile with { ViewRangeMm = 0 };

    /// <summary>Profil sans vue dont le volume debout a la largeur et la profondeur données.</summary>
    public static UnitProfile Bulky(int widthMm, int depthMm) =>
        Blind(Infantry) with { Standing = new PostureShape(new UnitBody(widthMm, depthMm, 1800m), 1650) };

    /// <summary>Unité penchée, ou neutre avec le même profil si <paramref name="lean"/> est <see cref="Lean.None"/>.</summary>
    public static BattleUnitSetup Leaner(
        string id,
        Side side,
        int column,
        int row,
        Direction facing,
        Lean lean,
        Posture posture = Posture.Standing,
        UnitProfile? profile = null,
        int tu = 0,
        int loaded = 10,
        int hitPoints = 30) =>
        Fighter(id, side, column, row, facing, posture, tu: tu, loaded: loaded, hitPoints: hitPoints, profile: profile ?? Rifleman) with { Lean = lean };

    /// <summary>Hostile lointain, dos tourné, sans TU : garde la bataille ouverte.</summary>
    public static BattleUnitSetup Remote(string id = "H9") => Fighter(id, Side.Hostile, 28, 11, Direction.E, tu: 0);

    public static BattleCreation Create(TacticalMap map, params BattleUnitSetup[] units) => BattleRules.Create(Scenario(map, units));

    public static string Codes(BattleCreation creation) =>
        string.Join(",", creation.Errors.Select(error => error.Code).Distinct().OrderBy(code => code));

    /// <summary>
    /// L'angle : bloc plein en (3,5), de 750 à 2 250 mm à l'est du centre de (2,5) et de −750 à +750 mm en y. Une unité en
    /// (2,5) face à l'est, neutre, ne voit rien au-delà ; penchée à droite (sud), son œil est en (0 ; 600).
    /// </summary>
    public static TacticalMap Corner() => new TacticalMapBuilder(30, 12, 1500m).Block(At(3, 5)).Build();

    public static KnownUnit Seen(BattleState state, Side observer, string id) =>
        state.ViewOf(observer).Units.Single(unit => unit.Id == Id(id));

    /// <summary>Unités d'un camp telles que sa vue les donne, penché et partie haute compris, sous forme comparable.</summary>
    public static string View(BattleState state, Side side) =>
        string.Join(" ; ", state.ViewOf(side).Units.Select(unit =>
            $"{Describe(unit)} {unit.Side} {unit.WidthMm}x{unit.DepthMm}x{unit.HeightMm}@{unit.ForwardOffsetMm} {unit.Lean} {unit.UpperBody} "
            + $"[{string.Join(",", unit.Bases)}]"));

    /// <summary>Change l'état réel d'une unité hors des règles et recalcule la perception : outil des tests jumeaux.</summary>
    public static BattleState Alter(BattleState state, string id, Func<BattleUnit, BattleUnit> change)
    {
        var units = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == Id(id) ? change(unit) : unit));
        return state.WithKnowledge(units, state.Obstructions, Perception.Compute(state.Map, units));
    }
}
