using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Détection physique de la tranche I3 (M6-C12 à M6-C14) : portions d'un pas, première portion physiquement bloquée et
/// ses bloqueurs, rencontres pendant un pas accepté, contact maintenu. Ce n'est pas le système de perception de Bastion
/// (mandat LOT-1S, §10) : seulement les déclencheurs et le maintien adoptés pour le premier incrément. Tous les
/// prédicats sont exacts, sans tolérance ni virgule flottante (M6-I04) ; ceux du noyau passent par
/// <see cref="UnitFootprints"/>, ceux de la carte par la géométrie de pas de MEC-0003 (<see cref="StepGeometry"/>).
/// </summary>
/// <remarks>
/// <para>
/// Portions d'un pas, dans l'ordre physique (matrice du LOT-1P, §3.5) : la rotation préparatoire, s'il y en a une, au
/// centre de la case de départ ; la translation d'un pas orthogonal, ou la première branche d'un pas diagonal jusqu'au
/// centre de la case intermédiaire du passage retenu à la planification ; la seconde branche d'un pas diagonal.
/// Pendant les translations, l'unité est orientée vers le pas engagé (ARB-A, A2), comme dans <see cref="MovementModel"/>.
/// </para>
/// <para>
/// Aucun préfiltre de proximité n'est employé ici : chaque unité est soumise au noyau. Le préfiltre de
/// <see cref="UnitOccupants"/>, conçu pour écarter des pavés seulement tangents, éliminerait des contacts ; il ne sert
/// qu'aux chevauchements, dans la marche de la tranche I2.
/// </para>
/// </remarks>
internal static class PhysicalDetection
{
    /// <summary>Une portion de translation : de la case <c>From</c> à la case voisine <c>To</c>, par l'arête <c>Side</c>.</summary>
    private readonly record struct Leg(StepPortion Portion, GridPosition From, GridPosition To, Direction Side);

    /// <summary>
    /// Première portion physiquement bloquée d'un pas refusé (M6-C12 (b)) et unités conscientes qui la bloquent, rangées
    /// dans l'ordre canonique ; <c>null</c> si aucune portion n'est bloquée. Une portion est bloquée si le volume réel
    /// qu'elle balaie chevauche (intérieurs) un obstacle fixe, c'est-à-dire un mur sur l'arête traversée, une case de
    /// passage ou d'arrivée infranchissable ou hors de la carte, ou un pavé de <see cref="StepGeometry"/>, ou le volume
    /// d'une unité consciente, apte ou inapte. Un demi-tour n'est bloqué que si ses deux sens le sont (A7) ; ses
    /// bloqueurs sont alors les unités chevauchées dans l'un ou l'autre sens. Les bloqueurs sont rendus même si la
    /// carte bloque aussi la portion ; aucune portion ultérieure n'est examinée (1P-C-2 b2, 1P-Q8).
    /// </summary>
    /// <param name="others">Unités conscientes réelles autres que le marcheur, avec leurs emprises.</param>
    internal static (StepPortion Portion, IReadOnlyList<BattleUnit> Blockers)? FirstBlockedPortion(
        TacticalMap map,
        UnitBody body,
        UnitState start,
        Direction direction,
        Direction? passage,
        IReadOnlyList<(BattleUnit Unit, ConvexPolygon Shape)> others)
    {
        var geometry = new StepGeometry(map, body);
        int width = map.CellWidthMm;
        GridPosition cell = start.Position;

        int eighths = RotationRules.ClockwiseEighths(start.Orientation, direction);
        if (eighths != 0)
        {
            RotationSense[] senses = eighths == 4
                ? [RotationSense.Clockwise, RotationSense.CounterClockwise]
                : [eighths < 4 ? RotationSense.Clockwise : RotationSense.CounterClockwise];
            bool blocked = true;
            var blockers = new List<BattleUnit>();
            foreach (RotationSense sense in senses)
            {
                List<BattleUnit> overlapped = others
                    .Where(other => UnitFootprints.RotationOverlaps(cell, start.Orientation, direction, sense, body, width, other.Shape))
                    .Select(other => other.Unit)
                    .ToList();
                blocked &= overlapped.Count > 0 || !geometry.RotationIsFree(cell, start.Orientation, direction, sense);
                blockers.AddRange(overlapped);
            }

            if (blocked)
            {
                return (StepPortion.Rotation, Canonical(blockers));
            }
        }

        foreach (Leg leg in Legs(cell, direction, passage))
        {
            bool byMap = !map.Contains(leg.To)
                || map.IsBlocked(leg.To)
                || map.WallBetween(leg.From, leg.Side) is not null
                || !geometry.TranslationIsFree(leg.From, leg.To, direction);
            List<BattleUnit> overlapped = others
                .Where(other => UnitFootprints.TranslationOverlaps(leg.From, leg.To, direction, body, width, other.Shape))
                .Select(other => other.Unit)
                .ToList();
            if (byMap || overlapped.Count > 0)
            {
                return (leg.Portion, Canonical(overlapped));
            }
        }

        return null;
    }

    /// <summary>
    /// Première portion d'un pas accepté où le volume fermé du marcheur rencontre <paramref name="shape"/> à un instant
    /// autre que l'instant initial du pas (M6-C13, 1P-Q10, 1Q-T2), ou <c>null</c>. L'instant initial est la pose de
    /// départ de la rotation s'il y en a une, sinon l'instant 0 de la première translation ; dans une portion
    /// ultérieure, tout instant compte, arrivée comprise. Contact et chevauchement comptent : le chevauchement n'est
    /// possible qu'avec un corps, que le marcheur peut toucher ou recouvrir.
    /// </summary>
    /// <param name="start">État du marcheur avant le pas.</param>
    /// <param name="accepted">Résultat réel du pas, accepté : sens de rotation et passage effectifs.</param>
    internal static StepPortion? FirstMeeting(int cellWidthMm, UnitBody body, UnitState start, StepOutcome accepted, ConvexPolygon shape)
    {
        bool rotates = accepted.Rotation != RotationSense.None;
        if (rotates && UnitFootprints.RotationMeetsAfterStart(
            start.Position, start.Orientation, accepted.Direction, accepted.Rotation, body, cellWidthMm, shape))
        {
            return StepPortion.Rotation;
        }

        bool first = !rotates;
        foreach (Leg leg in Legs(start.Position, accepted.Direction, accepted.Passage))
        {
            if (UnitFootprints.TranslationMeets(leg.From, leg.To, accepted.Direction, body, cellWidthMm, shape, excludeStart: first))
            {
                return leg.Portion;
            }

            first = false;
        }

        return null;
    }

    /// <summary>
    /// Contact maintenu (M6-C14, 1P-Q11, lecture littérale) : au moins une unité du Joueur, quel que soit son état,
    /// touche l'unité ou, pour un corps, le touche ou le recouvre (intersection fermée non vide).
    /// </summary>
    internal static bool IsTouchedByPlayer(ConvexPolygon shape, IReadOnlyList<ConvexPolygon> playerShapes) =>
        playerShapes.Any(player => UnitFootprints.Meet(player, shape));

    /// <summary>Portions de translation d'un pas, dans l'ordre physique.</summary>
    /// <exception cref="InvalidOperationException">Pas diagonal sans passage retenu.</exception>
    private static Leg[] Legs(GridPosition from, Direction direction, Direction? passage)
    {
        GridPosition to = from.Step(direction);
        if (!direction.IsDiagonal())
        {
            return [new Leg(StepPortion.FirstTranslation, from, to, direction)];
        }

        Direction chosen = passage
            ?? throw new InvalidOperationException($"Le pas diagonal {direction} n'a pas de passage retenu à la planification.");
        GridPosition middle = from.Step(chosen);
        Direction second = SideBetween(middle, to);
        return
        [
            new Leg(StepPortion.FirstTranslation, from, middle, chosen),
            new Leg(StepPortion.SecondTranslation, middle, to, second),
        ];
    }

    private static Direction SideBetween(GridPosition from, GridPosition to) =>
        (to.Column - from.Column, to.Row - from.Row) switch
        {
            (0, -1) => Direction.N,
            (1, 0) => Direction.E,
            (0, 1) => Direction.S,
            (-1, 0) => Direction.W,
            _ => throw new InvalidOperationException($"Les cases {from} et {to} ne sont pas voisines orthogonales."),
        };

    private static IReadOnlyList<BattleUnit> Canonical(IEnumerable<BattleUnit> units) =>
        new ValueList<BattleUnit>(units.DistinctBy(unit => unit.Id).OrderBy(unit => unit.Id));
}
