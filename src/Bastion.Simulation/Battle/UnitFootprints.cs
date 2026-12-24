using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Passage d'une unité au noyau géométrique exact (1P-Q4) : relation statique de deux emprises (classe 1, tranche I1 :
/// <see cref="Footprint"/>, <see cref="ConvexPolygon"/>, <see cref="ContactGeometry.Classify"/>), chevauchement en
/// translation (classe 2, T_o : <see cref="ContactGeometry.Translate"/>) et en rotation (classe 3 :
/// <see cref="ContactGeometry.RotationOverlaps"/>), tranche I2 ; puis, tranche I3 (mandat LOT-1S, §9) : contacts au
/// repos (<see cref="ContactGeometry.Classify"/>, contact ou chevauchement), contacts et instants de contact en
/// translation (T_∩, donc T_c, de <see cref="ContactGeometry.Translate"/>), et contacts d'une rotation sans
/// chevauchement (classe 4 : <see cref="ContactGeometry.RotationContacts"/>, dans son domaine validé, amplitude d'au
/// plus quatre huitièmes ; une rotation qui chevauche n'y donne aucun angle, la classe 5 restant exclue). Enfin, mandat
/// LOT-1T v1.1 (§4) : le cadre d'une orientation (<see cref="Footprint.Frame"/>), pour décaler l'œil d'une unité
/// (<see cref="Offset"/>). Aucune autre fonction du noyau n'est appelée. Le noyau n'est appelé que d'ici et reste interne
/// (M6-I04, INV-3).
/// </summary>
/// <remarks>
/// Convention de <c>StepGeometry</c> : x vers l'est, y vers le sud ; le centre de la case (c, l) est en
/// (c × W, l × W), W étant la largeur de case de la carte. L'unité est ancrée sur sa case de référence (LOT-1T) : le
/// centre de la case est le pivot de ses rotations, et le centre de son volume en est décalé de
/// <see cref="UnitBody.ForwardOffsetMm"/> le long de la face (0 debout et à genou, centré comme le voulait 1P-Q2 ; −750
/// couché). Ses demi-dimensions et son décalage sont des rationnels exacts. Aucune virgule flottante, aucune tolérance.
/// </remarks>
internal static class UnitFootprints
{
    /// <summary>Polygone exact de l'emprise au repos d'une unité ancrée sur <paramref name="cell"/>.</summary>
    internal static ConvexPolygon Polygon(GridPosition cell, Direction orientation, UnitBody body, int cellWidthMm) =>
        Pose(cell, orientation, body, cellWidthMm).ToPolygon();

    /// <summary>Les intérieurs des deux emprises se chevauchent-ils ? Le contact sans chevauchement est admis (A-5).</summary>
    internal static bool Overlap(ConvexPolygon first, ConvexPolygon second) =>
        ContactGeometry.Classify(first, second) == StaticRelation.Overlap;

    /// <summary>
    /// Emprise orientée d'une unité ancrée sur <paramref name="cell"/> : pivot au centre de la case, centre du volume à
    /// <see cref="UnitBody.ForwardOffsetMm"/> le long de la face, donc décalage du pivot de −ForwardOffsetMm depuis le centre
    /// du volume (<see cref="Footprint.AroundPivot"/>). Sans décalage, c'est l'emprise centrée d'avant l'ancrage.
    /// </summary>
    internal static Footprint Pose(GridPosition cell, Direction orientation, UnitBody body, int cellWidthMm) =>
        Footprint.AroundPivot(
            Center(cell, cellWidthMm),
            Rational.Of(body.WidthMm, 2),
            Rational.Of(body.DepthMm, 2),
            orientation,
            (Rational)(-(long)body.ForwardOffsetMm));

    /// <summary>Centre exact de la case.</summary>
    internal static Vec Center(GridPosition cell, int cellWidthMm) =>
        new((Rational)((long)cell.Column * cellWidthMm), (Rational)((long)cell.Row * cellWidthMm));

    /// <summary>
    /// Décalage horizontal orienté, exact dans ℚ(√2) : <paramref name="forwardMm"/> le long de la face et
    /// <paramref name="lateralMm"/> le long de la droite de <paramref name="orientation"/>, sur le cadre de l'emprise
    /// (<see cref="Footprint.Frame"/>, A8). Sert à placer l'œil d'une unité (M7-C02).
    /// </summary>
    internal static Vec Offset(Direction orientation, int forwardMm, int lateralMm)
    {
        (Vec forward, Vec right) = Footprint.Frame(orientation);
        return (forward * forwardMm) + (right * lateralMm);
    }

    /// <summary>
    /// Les emprises fermées se rencontrent-elles, par contact ou par chevauchement (classe 1 : intersection fermée non
    /// vide, <see cref="StaticRelation.Separated"/> exclu) ? Relation du contact maintenu (M6-C14).
    /// </summary>
    internal static bool Meet(ConvexPolygon first, ConvexPolygon second) =>
        ContactGeometry.Classify(first, second) != StaticRelation.Separated;

    /// <summary>
    /// Classe 3 : la rotation de l'emprise ancrée sur <paramref name="cell"/>, autour du centre de la case, du cap <paramref name="from"/> au cap
    /// <paramref name="to"/> dans le sens donné, chevauche-t-elle l'intérieur de <paramref name="shape"/> ?
    /// </summary>
    internal static bool RotationOverlaps(
        GridPosition cell, Direction from, Direction to, RotationSense sense, UnitBody body, int cellWidthMm, ConvexPolygon shape) =>
        ContactGeometry.RotationOverlaps(Pose(cell, from, body, cellWidthMm), to, sense, shape);

    /// <summary>
    /// Classes 3 et 4 : l'emprise fermée rencontre-t-elle <paramref name="shape"/> à un angle de la rotation autre que
    /// la pose de départ, poses intermédiaires et finale comprises ? Un chevauchement vaut rencontre : l'ensemble de ses
    /// angles est ouvert dans l'amplitude, il contient donc des angles non nuls. Sinon, ce sont les angles de contact
    /// exacts de <see cref="ContactGeometry.RotationContacts"/> (P-CE1), <see cref="RotationContactKind.StartPose"/>
    /// exclu.
    /// </summary>
    internal static bool RotationMeetsAfterStart(
        GridPosition cell, Direction from, Direction to, RotationSense sense, UnitBody body, int cellWidthMm, ConvexPolygon shape)
    {
        RotationContactResult contacts = ContactGeometry.RotationContacts(Pose(cell, from, body, cellWidthMm), to, sense, shape);
        return contacts.Overlaps || contacts.Angles.Any(angle => angle.Kind != RotationContactKind.StartPose);
    }

    /// <summary>
    /// Classe 2 : T_o ∩ [0, 1] ≠ ∅ pour la translation de l'emprise orientée selon <paramref name="heading"/>, du centre
    /// de <paramref name="from"/> à celui de la case voisine <paramref name="to"/>.
    /// </summary>
    internal static bool TranslationOverlaps(
        GridPosition from, GridPosition to, Direction heading, UnitBody body, int cellWidthMm, ConvexPolygon shape) =>
        Translation(from, to, heading, body, cellWidthMm, shape).Overlaps;

    /// <summary>
    /// Classes 2 et 4 : T_∩ ∩ [0, 1], intervalle fermé, contient-il un instant de la portion, en excluant l'instant 0
    /// si <paramref name="excludeStart"/> ? Contact et chevauchement comptent tous deux ; avec l'instant 0 exclu, il faut
    /// que la borne supérieure de T_∩ ∩ [0, 1] soit strictement positive.
    /// </summary>
    internal static bool TranslationMeets(
        GridPosition from, GridPosition to, Direction heading, UnitBody body, int cellWidthMm, ConvexPolygon shape, bool excludeStart)
    {
        ExactInterval meeting = Translation(from, to, heading, body, cellWidthMm, shape).Intersection;
        return !meeting.IsEmpty && (!excludeStart || meeting.Upper.Sign > 0);
    }

    private static TranslationContact Translation(
        GridPosition from, GridPosition to, Direction heading, UnitBody body, int cellWidthMm, ConvexPolygon shape) =>
        ContactGeometry.Translate(
            Polygon(from, heading, body, cellWidthMm),
            Center(to, cellWidthMm) - Center(from, cellWidthMm),
            shape);
}

/// <summary>
/// Volumes réels d'unités conscientes immobiles, obstacles pour les pas d'une unité mobile (M6-C09, M6-C10 ; A-5,
/// Q1.2, QO-17) : le modèle de marche de MEC-0003 les interroge aux mêmes points que les obstacles fixes. Un pas est
/// bloqué si et seulement si le volume réel de l'unité mobile chevauche intérieurement celui d'un occupant à un
/// instant de la rotation ou de la translation, arrivée comprise ; le contact est admis. Les corps morts ou
/// inconscients ne sont jamais des occupants (S10, ARB-B) : l'appelant ne les donne pas.
/// </summary>
/// <remarks>
/// <para>
/// Le résultat est celui des prédicats exacts du noyau (classes 2 et 3), sans tolérance. Pour la durée du calcul, un
/// occupant n'est soumis au noyau que s'il peut être atteint : préfiltre de proximité en entiers, du même esprit que
/// celui des obstacles fixes de <c>StepGeometry</c> (<c>Near</c>), qui n'écarte jamais un occupant dont l'intérieur
/// pourrait être chevauché.
/// </para>
/// <para>
/// Justification du préfiltre : tout point intérieur d'une emprise de demi-dimensions a et b, de volume décalé de o
/// le long de la face, est à une distance du centre de sa case strictement inférieure à √(a² + (b + |o|)²) ≤ a + b + |o|
/// (distance du pivot au coin le plus éloigné), donc, sur chaque axe, à moins de a + b + |o| de ce centre. Pendant une
/// rotation autour du centre c de la case, l'intérieur reste dans le pavé ouvert de centre c et de demi-côté
/// a + b + |o| ; pendant une translation, dans le pavé ouvert qui englobe les pavés des deux poses extrêmes. Si le pavé
/// fermé du mobile et celui de l'occupant sont disjoints ou seulement tangents sur un axe, les pavés ouverts sont
/// disjoints, et aucun chevauchement intérieur n'est possible : le noyau répondrait « libre ». Les bornes sont calculées
/// en entiers, en demi-millimètres (2a + 2b + 2|o| = largeur + profondeur + 2|o|), sans arrondi. La partie haute d'un
/// occupant penché, décalée en plus de l latéralement, a de même la portée a + b + |o| + |l| (<see cref="BodyPart"/>).
/// </para>
/// </remarks>
internal sealed class UnitOccupants : IStepOccupants
{
    private readonly UnitBody _body;
    private readonly int _cellWidthMm;
    private readonly long _reach;
    private readonly List<Occupant> _occupants;

    /// <param name="occupants">Case, orientation et emprise de chaque occupant, ancré sur sa case.</param>
    /// <param name="body">Emprise de l'unité mobile.</param>
    /// <param name="cellWidthMm">Largeur de case de la carte.</param>
    internal UnitOccupants(IEnumerable<(GridPosition Cell, Direction Orientation, UnitBody Body)> occupants, UnitBody body, int cellWidthMm)
        : this(
            occupants.Select(occupant => new Occupant(
                UnitFootprints.Polygon(occupant.Cell, occupant.Orientation, occupant.Body, cellWidthMm),
                Bounds(occupant.Cell, occupant.Cell, Reach(occupant.Body), cellWidthMm))),
            body,
            cellWidthMm)
    {
    }

    /// <param name="occupants">
    /// Volume réel de chaque occupant : une emprise au neutre, deux en penché, dont l'union fait obstacle (M10-C02).
    /// </param>
    /// <param name="body">Emprise de l'unité mobile.</param>
    /// <param name="cellWidthMm">Largeur de case de la carte.</param>
    internal static UnitOccupants Of(IEnumerable<BodyGeometry> occupants, UnitBody body, int cellWidthMm) =>
        new(
            occupants.SelectMany(occupant => occupant.Parts.Select(part =>
                new Occupant(part.Footprint, Bounds(occupant.Cell, occupant.Cell, part.ReachHalfMm, cellWidthMm)))),
            body,
            cellWidthMm);

    private UnitOccupants(IEnumerable<Occupant> occupants, UnitBody body, int cellWidthMm)
    {
        _body = body;
        _cellWidthMm = cellWidthMm;
        _reach = Reach(body);
        _occupants = occupants.ToList();
    }

    /// <summary>Classe 3 : aucun chevauchement intérieur pendant la rotation autour du centre de la case, poses extrêmes comprises.</summary>
    public bool RotationIsFree(GridPosition cell, Direction from, Direction to, RotationSense sense)
    {
        int step = sense == RotationSense.Clockwise ? 1 : -1;
        for (Direction heading = from; heading != to; heading = (Direction)(((int)heading + step + 8) % 8))
        {
            if (!_eighths.TryGetValue((cell, heading, sense), out bool free))
            {
                Footprint start = UnitFootprints.Pose(cell, heading, _body, _cellWidthMm);
                var next = (Direction)(((int)heading + step + 8) % 8);
                Box2 reach = Bounds(cell, cell, _reach, _cellWidthMm);
                free = _occupants.All(occupant => !reach.Meets(occupant.Bounds)
                    || !ContactGeometry.RotationOverlaps(start, next, sense, occupant.Shape));
                _eighths[(cell, heading, sense)] = free;
            }

            if (!free)
            {
                return false;
            }
        }

        return true;
    }

    private readonly Dictionary<(GridPosition, Direction, RotationSense), bool> _eighths = new();

    /// <summary>Classe 2 : T_o ∩ [0, 1] vide pour la translation du centre de la case de départ à celui d'arrivée.</summary>
    public bool TranslationIsFree(GridPosition from, GridPosition to, Direction heading)
    {
        if (!_translations.TryGetValue((from, to, heading), out bool free))
        {
            free = ComputeTranslationIsFree(from, to, heading);
            _translations[(from, to, heading)] = free;
        }

        return free;
    }

    private readonly Dictionary<(GridPosition, GridPosition, Direction), bool> _translations = new();

    private bool ComputeTranslationIsFree(GridPosition from, GridPosition to, Direction heading)
    {
        ConvexPolygon moving = UnitFootprints.Polygon(from, heading, _body, _cellWidthMm);
        Vec displacement = UnitFootprints.Center(to, _cellWidthMm) - UnitFootprints.Center(from, _cellWidthMm);
        Box2 reach = Bounds(from, to, _reach, _cellWidthMm);
        return _occupants.All(occupant => !reach.Meets(occupant.Bounds)
            || !ContactGeometry.Translate(moving, displacement, occupant.Shape).Overlaps);
    }

    /// <summary>Portée d'une emprise, en demi-millimètres : largeur + profondeur + 2 × |décalage du volume|.</summary>
    private static long Reach(UnitBody body) => (long)body.WidthMm + body.DepthMm + (2L * Math.Abs((long)body.ForwardOffsetMm));

    /// <summary>
    /// Pavé, en demi-millimètres, qui contient toute emprise de portée <paramref name="reach"/> (<see cref="Reach"/>)
    /// ancrée sur un point du segment qui joint les centres des deux cases.
    /// </summary>
    private static Box2 Bounds(GridPosition first, GridPosition second, long reach, int cellWidthMm)
    {
        long width = 2L * cellWidthMm;
        return new Box2(
            Math.Min(first.Column, second.Column) * width - reach,
            Math.Max(first.Column, second.Column) * width + reach,
            Math.Min(first.Row, second.Row) * width - reach,
            Math.Max(first.Row, second.Row) * width + reach);
    }

    private sealed record Occupant(ConvexPolygon Shape, Box2 Bounds);

    /// <summary>Pavé fermé aligné, en entiers.</summary>
    private readonly record struct Box2(long MinX, long MaxX, long MinY, long MaxY)
    {
        /// <summary>Les intérieurs des deux pavés se rencontrent-ils ? Faux s'ils sont disjoints ou seulement tangents.</summary>
        public bool Meets(Box2 other) =>
            MaxX > other.MinX && other.MaxX > MinX && MaxY > other.MinY && other.MaxY > MinY;
    }
}
