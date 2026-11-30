namespace Bastion.Simulation.Movement.Geometry;

/// <summary>Relation géométrique entre deux régions de surface positive.</summary>
internal enum FootprintRelation
{
    Separated,
    ContactOnly,
    InteriorOverlap,
}

/// <summary>Une rencontre pendant une rotation sans angle exact annoncé.</summary>
internal enum RotationContactResult
{
    Separated,
    ContactWithoutExactAngle,
    InteriorOverlap,
    IndeterminateInitialContact,
}

/// <summary>Intervalle exact dans [0,1] ; les bornes peuvent être ouvertes pour le chevauchement.</summary>
internal readonly record struct ExactTimeInterval(
    Surd Start, Surd End, bool IncludesStart, bool IncludesEnd, bool IsEmpty)
{
    internal static ExactTimeInterval Empty => new(0, 0, false, false, true);

    internal bool Contains(Surd t) => !IsEmpty
        && (t.CompareTo(Start) > 0 || (t.CompareTo(Start) == 0 && IncludesStart))
        && (t.CompareTo(End) < 0 || (t.CompareTo(End) == 0 && IncludesEnd));
}

internal readonly record struct TranslationContacts(ExactTimeInterval Contact, ExactTimeInterval InteriorOverlap);

/// <summary>
/// Prédicats de CT08-1 : calculs exacts en Q(sqrt(2)) pour les états et translations.
/// Les rotations renvoient un fait géométrique sans inventer d'angle exact.
/// Aucune règle de déplacement, de révélation ou de sélection de bloqueurs n'est appliquée.
/// </summary>
internal static class FootprintContact
{
    private static readonly Vec[] Axes = [new(1, 0), new(0, 1), new(1, 1), new(1, -1)];

    internal static FootprintRelation AtRest(Footprint a, Footprint b) => Relate(a.Corners(), b.Corners());

    /// <summary>
    /// Translation rectiligne de la première emprise à orientation constante. Contact :
    /// intersection fermée des surfaces ; chevauchement : intersection des intérieurs.
    /// Les fenêtres sont restreintes à [0,1], avec inclusion des bornes explicitée.
    /// </summary>
    internal static TranslationContacts Translate(Footprint mobile, Footprint other, Vec displacement)
    {
        Vec[] first = mobile.Corners();
        Vec[] second = other.Corners();
        var contact = new WindowBuilder();
        var overlap = new WindowBuilder();

        foreach (Vec axis in Axes)
        {
            (Surd minA, Surd maxA) = Project(first, axis);
            (Surd minB, Surd maxB) = Project(second, axis);
            Surd velocity = displacement.Dot(axis);
            if (velocity.Sign == 0)
            {
                if (maxA.CompareTo(minB) < 0 || maxB.CompareTo(minA) < 0)
                {
                    contact.Invalidate();
                }

                if (maxA.CompareTo(minB) <= 0 || maxB.CompareTo(minA) <= 0)
                {
                    overlap.Invalidate();
                }

                continue;
            }

            // minA + v*t <= maxB, maxA + v*t >= minB ; strictement pour les intérieurs.
            Surd enter = velocity.Sign > 0
                ? (minB - maxA) / velocity
                : (maxB - minA) / velocity;
            Surd leave = velocity.Sign > 0
                ? (maxB - minA) / velocity
                : (minB - maxA) / velocity;
            contact.Lower(enter, inclusive: true);
            contact.Upper(leave, inclusive: true);
            overlap.Lower(enter, inclusive: false);
            overlap.Upper(leave, inclusive: false);
        }

        return new TranslationContacts(contact.Build(), overlap.Build());
    }

    /// <summary>
    /// Rotation continue par huitièmes de tour. Le contact initial sans chevauchement
    /// est volontairement indéterminé (O-1). Aucune durée ni valeur d'angle n'est inventée.
    /// </summary>
    internal static RotationContactResult Rotate(
        Footprint mobile, Footprint other, Direction destination, RotationSense sense)
    {
        int count = sense switch
        {
            RotationSense.Clockwise => ((int)destination - (int)mobile.Heading + 8) % 8,
            RotationSense.CounterClockwise => ((int)mobile.Heading - (int)destination + 8) % 8,
            RotationSense.None when mobile.Heading == destination => 0,
            _ => throw new ArgumentOutOfRangeException(nameof(sense)),
        };
        if (count > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(destination), "Au plus un demi-tour est pris en charge.");
        }

        FootprintRelation initial = AtRest(mobile, other);
        if (initial == FootprintRelation.InteriorOverlap)
        {
            return RotationContactResult.InteriorOverlap;
        }

        if (count == 0)
        {
            return initial == FootprintRelation.ContactOnly
                ? RotationContactResult.ContactWithoutExactAngle
                : RotationContactResult.Separated;
        }

        if (initial == FootprintRelation.ContactOnly)
        {
            return RotationContactResult.IndeterminateInitialContact;
        }

        Vec[] stationary = other.Corners();
        bool touched = false;
        int direction = sense == RotationSense.Clockwise ? 1 : -1;
        Direction current = mobile.Heading;
        for (int step = 0; step < count; step++)
        {
            Direction next = (Direction)(((int)current + direction + 8) % 8);
            Vec[] before = mobile.WithHeading(current).Corners();
            Vec[] after = mobile.WithHeading(next).Corners();
            FootprintRelation end = Relate(after, stationary);
            if (end == FootprintRelation.InteriorOverlap)
            {
                return RotationContactResult.InteriorOverlap;
            }

            touched |= end == FootprintRelation.ContactOnly;
            for (int corner = 0; corner < 4; corner++)
            {
                Vec from = before[corner] - mobile.Center;
                Vec to = after[corner] - mobile.Center;
                List<Vec> clipped = ClipToEighth(stationary, mobile.Center, from, to);
                if (clipped.Count == 0)
                {
                    continue;
                }

                Surd minDistanceSquared = DistanceSquaredToPolygon(clipped);
                if (TwiceArea(clipped).Sign != 0
                    && minDistanceSquared.CompareTo(mobile.RadiusSquared) < 0)
                {
                    return RotationContactResult.InteriorOverlap;
                }

                if (minDistanceSquared.CompareTo(mobile.RadiusSquared) <= 0)
                {
                    touched = true;
                }
            }

            current = next;
        }

        return touched ? RotationContactResult.ContactWithoutExactAngle : RotationContactResult.Separated;
    }

    /// <summary>
    /// Le volume de translation (enveloppe convexe départ/arrivée) a les normales
    /// des rectangles et celle du raccord orthogonal, toutes présentes dans Axes.
    /// </summary>
    internal static FootprintRelation TranslationHull(Footprint mobile, Footprint other, Vec displacement)
    {
        Vec[] start = mobile.Corners();
        Vec[] end = mobile.MovedBy(displacement).Corners();
        return Relate([.. start, .. end], other.Corners());
    }

    private static FootprintRelation Relate(IReadOnlyList<Vec> a, IReadOnlyList<Vec> b)
    {
        bool touches = false;
        foreach (Vec axis in Axes)
        {
            (Surd minA, Surd maxA) = Project(a, axis);
            (Surd minB, Surd maxB) = Project(b, axis);
            int left = maxA.CompareTo(minB);
            int right = maxB.CompareTo(minA);
            if (left < 0 || right < 0)
            {
                return FootprintRelation.Separated;
            }

            touches |= left == 0 || right == 0;
        }

        return touches ? FootprintRelation.ContactOnly : FootprintRelation.InteriorOverlap;
    }

    private static (Surd Min, Surd Max) Project(IReadOnlyList<Vec> polygon, Vec axis)
    {
        Surd min = polygon[0].Dot(axis);
        Surd max = min;
        for (int i = 1; i < polygon.Count; i++)
        {
            Surd value = polygon[i].Dot(axis);
            min = Surd.Min(min, value);
            max = Surd.Max(max, value);
        }

        return (min, max);
    }

    private static List<Vec> ClipToEighth(IReadOnlyList<Vec> polygon, Vec center, Vec from, Vec to)
    {
        int sign = from.Cross(to).Sign;
        if (sign == 0)
        {
            throw new InvalidOperationException("Secteur de rotation dégénéré.");
        }

        List<Vec> translated = polygon.Select(point => point - center).ToList();
        List<Vec> first = Clip(translated, point => from.Cross(point) * sign);
        return Clip(first, point => point.Cross(to) * sign);
    }

    private static List<Vec> Clip(IReadOnlyList<Vec> polygon, Func<Vec, Surd> side)
    {
        var result = new List<Vec>();
        for (int i = 0; i < polygon.Count; i++)
        {
            Vec a = polygon[i];
            Vec b = polygon[(i + 1) % polygon.Count];
            Surd sa = side(a);
            Surd sb = side(b);
            bool insideA = sa.Sign >= 0;
            bool insideB = sb.Sign >= 0;
            if (insideA && insideB)
            {
                result.Add(b);
            }
            else if (insideA != insideB)
            {
                Vec intersection = a + (b - a) * (sa / (sa - sb));
                result.Add(intersection);
                if (insideB)
                {
                    result.Add(b);
                }
            }
        }

        return result;
    }

    private static Surd TwiceArea(IReadOnlyList<Vec> polygon)
    {
        Surd sum = 0;
        for (int i = 0; i < polygon.Count; i++)
        {
            sum += polygon[i].Cross(polygon[(i + 1) % polygon.Count]);
        }

        return sum;
    }

    private static Surd DistanceSquaredToPolygon(IReadOnlyList<Vec> polygon)
    {
        Surd best = polygon[0].Dot(polygon[0]);
        int orientation = TwiceArea(polygon).Sign;
        bool inside = orientation != 0;
        for (int i = 0; i < polygon.Count; i++)
        {
            Vec a = polygon[i];
            Vec b = polygon[(i + 1) % polygon.Count];
            if (orientation != 0 && (a.Cross(b - a) * orientation).Sign < 0)
            {
                inside = false;
            }

            best = Surd.Min(best, DistanceSquaredToSegment(a, b));
        }

        return inside ? 0 : best;
    }

    private static Surd DistanceSquaredToSegment(Vec start, Vec end)
    {
        Vec edge = end - start;
        Surd length = edge.Dot(edge);
        if (length.Sign == 0)
        {
            return start.Dot(start);
        }

        Surd t = -start.Dot(edge) / length;
        if (t.Sign <= 0)
        {
            return start.Dot(start);
        }

        if (t.CompareTo(1) >= 0)
        {
            return end.Dot(end);
        }

        Vec closest = start + edge * t;
        return closest.Dot(closest);
    }

    private sealed class WindowBuilder
    {
        private Surd _low = 0;
        private Surd _high = 1;
        private bool _lowInclusive = true;
        private bool _highInclusive = true;
        private bool _invalid;

        internal void Invalidate() => _invalid = true;

        internal void Lower(Surd value, bool inclusive)
        {
            int comparison = value.CompareTo(_low);
            if (comparison > 0)
            {
                _low = value;
                _lowInclusive = inclusive;
            }
            else if (comparison == 0)
            {
                _lowInclusive &= inclusive;
            }
        }

        internal void Upper(Surd value, bool inclusive)
        {
            int comparison = value.CompareTo(_high);
            if (comparison < 0)
            {
                _high = value;
                _highInclusive = inclusive;
            }
            else if (comparison == 0)
            {
                _highInclusive &= inclusive;
            }
        }

        internal ExactTimeInterval Build()
        {
            int cmp = _low.CompareTo(_high);
            if (_invalid || cmp > 0 || (cmp == 0 && (!_lowInclusive || !_highInclusive)))
            {
                return ExactTimeInterval.Empty;
            }

            return new ExactTimeInterval(_low, _high, _lowInclusive, _highInclusive, false);
        }
    }
}
