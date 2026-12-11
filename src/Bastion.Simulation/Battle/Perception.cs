using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Paire observateur → cible d'un autre camp : <paramref name="Observer"/>, du camp <paramref name="ObserverSide"/>, voit
/// ou touche <paramref name="Target"/>. Donnée interne de l'état.
/// </summary>
internal readonly record struct Observation(UnitId Observer, Side ObserverSide, UnitId Target);

/// <summary>
/// Perception de tous les camps (MEC-0007) : paires observateur → cible d'un autre camp qui se voient (M7-C06) ou se
/// touchent au repos (M7-C07). Elle ne dépend que de l'état physique (cases, orientations, postures, volumes, états,
/// profils, carte) : l'état la stocke et ne la recalcule que quand l'état physique change, et seulement pour les paires
/// qui impliquent l'unité qui a changé (<see cref="Update"/>, M7-C09). Une sélection, une demande de zone, une fin de
/// phase ou un changement de tour ne la recalculent jamais. Immuable ; paires rangées par observateur puis par cible.
/// </summary>
/// <remarks>
/// Seules les unités conscientes, aptes ou inaptes, observent : les mortes et les inconscientes ne produisent ni ne
/// maintiennent aucune information par vue ou contact, mais restent des cibles (M7-C09). La vue exige en plus un profil
/// de portée strictement positive (M7-C01). Les mêmes règles valent pour les trois camps ; il n'y a pas de radio, mais
/// tout ce qu'une unité perçoit est aussitôt connu de son camp.
/// </remarks>
internal sealed class Perception
{
    private readonly HashSet<(Side Side, UnitId Target)> _seen;
    private readonly HashSet<(Side Side, UnitId Target)> _touched;

    private Perception(IEnumerable<Observation> sightings, IEnumerable<Observation> contacts)
    {
        Sightings = new ValueList<Observation>(sightings.OrderBy(pair => pair.Observer).ThenBy(pair => pair.Target));
        Contacts = new ValueList<Observation>(contacts.OrderBy(pair => pair.Observer).ThenBy(pair => pair.Target));
        _seen = Sightings.Select(pair => (pair.ObserverSide, pair.Target)).ToHashSet();
        _touched = Contacts.Select(pair => (pair.ObserverSide, pair.Target)).ToHashSet();
    }

    /// <summary>Paires (observateur, cible) où l'observateur voit la cible (M7-C06).</summary>
    internal IReadOnlyList<Observation> Sightings { get; }

    /// <summary>Paires (observateur, cible) où l'observateur, conscient, touche la cible au repos (M7-C07).</summary>
    internal IReadOnlyList<Observation> Contacts { get; }

    /// <summary>Le camp voit-il l'unité, par au moins une de ses unités (M7-C06) ?</summary>
    internal bool Sees(Side side, UnitId target) => _seen.Contains((side, target));

    /// <summary>Le camp touche-t-il l'unité au repos, par au moins une de ses unités conscientes (M7-C07) ?</summary>
    internal bool Touches(Side side, UnitId target) => _touched.Contains((side, target));

    /// <summary>Perception complète : toutes les paires d'unités de camps différents (création, M7-C09).</summary>
    internal static Perception Compute(TacticalMap map, IReadOnlyList<BattleUnit> units)
    {
        var context = new Context(map);
        var sightings = new List<Observation>();
        var contacts = new List<Observation>();
        foreach (BattleUnit observer in units)
        {
            foreach (BattleUnit target in units)
            {
                if (target.Side != observer.Side)
                {
                    Evaluate(context, observer, target, sightings, contacts);
                }
            }
        }

        return new Perception(sightings, contacts);
    }

    /// <summary>
    /// Perception après un changement physique de la seule unité <paramref name="changed"/> (pas, rotation, posture) :
    /// les paires qui ne l'impliquent pas sont conservées telles quelles, les autres sont recalculées.
    /// </summary>
    internal Perception Update(TacticalMap map, IReadOnlyList<BattleUnit> units, UnitId changed)
    {
        var context = new Context(map);
        BattleUnit moved = units.Single(unit => unit.Id == changed);
        var sightings = Sightings.Where(pair => pair.Observer != changed && pair.Target != changed).ToList();
        var contacts = Contacts.Where(pair => pair.Observer != changed && pair.Target != changed).ToList();
        foreach (BattleUnit other in units)
        {
            if (other.Side != moved.Side)
            {
                Evaluate(context, moved, other, sightings, contacts);
                Evaluate(context, other, moved, sightings, contacts);
            }
        }

        return new Perception(sightings, contacts);
    }

    /// <summary>
    /// Vue (M7-C06) : <paramref name="observer"/>, conscient, doté d'un profil de portée strictement positive, voit-il au
    /// moins un point visé de <paramref name="target"/> dans son champ, à sa portée et par une ligne de vue dégagée ? Les
    /// contrôles d'un point vont du moins coûteux au plus coûteux ; le premier point vu suffit.
    /// </summary>
    internal static bool Sees(TacticalMap map, BattleUnit observer, BattleUnit target) =>
        Sees(new Context(map), observer, target);

    /// <summary>Œil d'une unité dotée d'un profil (M7-C02) : axe vertical du centre de sa case, hauteur des yeux de sa posture.</summary>
    internal static Point3 Eye(BattleUnit unit, int cellWidthMm)
    {
        UnitProfile profile = unit.Profile ?? throw new InvalidOperationException($"L'unité {unit.Id} n'a pas de profil : elle n'a pas d'yeux.");
        return new Point3(
            (long)unit.Position.Column * cellWidthMm,
            (long)unit.Position.Row * cellWidthMm,
            profile.ShapeOf(unit.Posture).EyeHeightMm);
    }

    /// <summary>
    /// Points visés d'une unité dans sa posture courante (M7-C02) : centre du dessus (hauteur h), centre à mi-hauteur
    /// (h/2), puis les quatre coins du dessus du volume orienté (hauteur h), exacts dans ℚ(√2) pour une orientation
    /// diagonale. h est la hauteur du volume réel.
    /// </summary>
    internal static Point3[] AimPoints(BattleUnit unit, int cellWidthMm)
    {
        Footprint pose = UnitFootprints.Pose(unit.Position, unit.Orientation, unit.Body, cellWidthMm);
        Rational top = unit.Body.HeightMm;
        var points = new Point3[6];
        points[0] = new Point3(pose.Center.X, pose.Center.Y, top);
        points[1] = new Point3(pose.Center.X, pose.Center.Y, Rational.Of(unit.Body.HeightMm, 2));
        for (int corner = 0; corner < 4; corner++)
        {
            Vec at = pose.Center + pose.CornerOffsets[corner];
            points[2 + corner] = new Point3(at.X, at.Y, top);
        }

        return points;
    }

    private static void Evaluate(Context context, BattleUnit observer, BattleUnit target, List<Observation> sightings, List<Observation> contacts)
    {
        if (!observer.Condition.IsConscious())
        {
            return;
        }

        if (Sees(context, observer, target))
        {
            sightings.Add(new Observation(observer.Id, observer.Side, target.Id));
        }

        if (Touches(context.Width, observer, target))
        {
            contacts.Add(new Observation(observer.Id, observer.Side, target.Id));
        }
    }

    private static bool Sees(Context context, BattleUnit observer, BattleUnit target)
    {
        if (!observer.Condition.IsConscious() || observer.Profile is not { ViewRangeMm: > 0 } profile)
        {
            return false;
        }

        // Préfiltre exact en entiers : tout point visé est, sur chaque axe, à au plus (largeur + profondeur) / 2 du centre
        // de la cible ; au-delà de la portée de ce décalage près en distance de Tchebychev du plan, aucun point n'est à portée.
        long reach2 = (long)target.Body.WidthMm + target.Body.DepthMm;
        long chebyshev = (long)context.Width * Math.Max(
            Math.Abs(target.Position.Column - observer.Position.Column),
            Math.Abs(target.Position.Row - observer.Position.Row));
        if ((2 * chebyshev) - reach2 > 2L * profile.ViewRangeMm)
        {
            return false;
        }

        Point3 eye = Eye(observer, context.Width);
        foreach (Point3 point in AimPoints(target, context.Width))
        {
            if (SightGeometry.InField(observer.Orientation, profile.FieldOfViewDegrees, eye, point)
                && SightGeometry.InRange(eye, point, profile.ViewRangeMm)
                && !context.Sight.IsBlocked(eye, point))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Contact au repos (M7-C07) : les emprises fermées se rencontrent (contact ou recouvrement d'un corps). Préfiltre
    /// exact : au-delà, en distance de Tchebychev des centres, de la somme des demi-portées des deux emprises, elles sont
    /// séparées.
    /// </summary>
    private static bool Touches(int width, BattleUnit observer, BattleUnit target)
    {
        long chebyshev = (long)width * Math.Max(
            Math.Abs(target.Position.Column - observer.Position.Column),
            Math.Abs(target.Position.Row - observer.Position.Row));
        long reaches = (long)observer.Body.WidthMm + observer.Body.DepthMm + target.Body.WidthMm + target.Body.DepthMm;
        if (2 * chebyshev > reaches)
        {
            return false;
        }

        return UnitFootprints.Meet(
            UnitFootprints.Polygon(observer.Position, observer.Orientation, observer.Body, width),
            UnitFootprints.Polygon(target.Position, target.Orientation, target.Body, width));
    }

    /// <summary>Carte, largeur de case et géométrie de vue d'un calcul.</summary>
    private sealed class Context(TacticalMap map)
    {
        public int Width { get; } = map.CellWidthMm;

        public SightGeometry Sight { get; } = SightGeometry.Of(map);
    }
}
