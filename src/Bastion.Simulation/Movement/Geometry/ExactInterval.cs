namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Intervalle borné de ℝ, vide ou à bornes exactes dans ℚ(√2), chacune ouverte ou fermée.
/// Un singleton s'écrit [τ, τ]. La valeur par défaut de la structure est l'intervalle vide.
/// </summary>
/// <remarks>
/// Toutes les comparaisons passent par <see cref="Surd.CompareTo(Surd)"/> et <see cref="Surd.Sign"/>.
/// Aucune égalité structurelle n'est définie ni employée sur ce type.
/// </remarks>
internal readonly struct ExactInterval
{
    private readonly bool _nonEmpty;
    private readonly Surd _lower;
    private readonly bool _lowerIncluded;
    private readonly Surd _upper;
    private readonly bool _upperIncluded;

    private ExactInterval(Surd lower, bool lowerIncluded, Surd upper, bool upperIncluded)
    {
        _nonEmpty = true;
        _lower = lower;
        _lowerIncluded = lowerIncluded;
        _upper = upper;
        _upperIncluded = upperIncluded;
    }

    /// <summary>Intervalle vide.</summary>
    internal static ExactInterval Empty => default;

    /// <summary>Vrai pour l'intervalle vide.</summary>
    internal bool IsEmpty => !_nonEmpty;

    /// <summary>Borne inférieure.</summary>
    /// <exception cref="InvalidOperationException">L'intervalle est vide.</exception>
    internal Surd Lower => _nonEmpty ? _lower : throw EmptyBound();

    /// <summary>Vrai si la borne inférieure appartient à l'intervalle.</summary>
    /// <exception cref="InvalidOperationException">L'intervalle est vide.</exception>
    internal bool LowerIncluded => _nonEmpty ? _lowerIncluded : throw EmptyBound();

    /// <summary>Borne supérieure.</summary>
    /// <exception cref="InvalidOperationException">L'intervalle est vide.</exception>
    internal Surd Upper => _nonEmpty ? _upper : throw EmptyBound();

    /// <summary>Vrai si la borne supérieure appartient à l'intervalle.</summary>
    /// <exception cref="InvalidOperationException">L'intervalle est vide.</exception>
    internal bool UpperIncluded => _nonEmpty ? _upperIncluded : throw EmptyBound();

    /// <summary>Intervalle fermé [lower, upper] ; un singleton si les deux bornes sont égales.</summary>
    /// <exception cref="ArgumentException">lower > upper.</exception>
    internal static ExactInterval Closed(Surd lower, Surd upper)
    {
        if (lower.CompareTo(upper) > 0)
        {
            throw new ArgumentException("Un intervalle fermé exige lower ≤ upper.", nameof(upper));
        }

        return new ExactInterval(lower, true, upper, true);
    }

    /// <summary>Intervalle ouvert ]lower, upper[.</summary>
    /// <exception cref="ArgumentException">lower ≥ upper.</exception>
    internal static ExactInterval Open(Surd lower, Surd upper)
    {
        if (lower.CompareTo(upper) >= 0)
        {
            throw new ArgumentException("Un intervalle ouvert exige lower < upper.", nameof(upper));
        }

        return new ExactInterval(lower, false, upper, false);
    }

    /// <summary>Appartenance exacte de <paramref name="t"/>, bornes comprises selon leur inclusion.</summary>
    internal bool Contains(Surd t)
    {
        if (!_nonEmpty)
        {
            return false;
        }

        int fromLower = t.CompareTo(_lower);
        int fromUpper = t.CompareTo(_upper);
        return (fromLower > 0 || (fromLower == 0 && _lowerIncluded))
            && (fromUpper < 0 || (fromUpper == 0 && _upperIncluded));
    }

    /// <summary>
    /// Intersection avec la portion [0, 1]. Une borne ramenée à 0 ou à 1 y devient fermée ; une borne qui
    /// vaut déjà 0 ou 1 garde son inclusion. Le résultat peut être semi-ouvert, par exemple ]α, 1] ou [0, β[.
    /// </summary>
    internal ExactInterval IntersectUnit()
    {
        if (!_nonEmpty)
        {
            return Empty;
        }

        Surd lower = _lower;
        bool lowerIncluded = _lowerIncluded;
        if (lower.Sign < 0)
        {
            lower = Surd.Zero;
            lowerIncluded = true;
        }

        Surd one = 1;
        Surd upper = _upper;
        bool upperIncluded = _upperIncluded;
        if (upper.CompareTo(one) > 0)
        {
            upper = one;
            upperIncluded = true;
        }

        int order = lower.CompareTo(upper);
        if (order > 0 || (order == 0 && !(lowerIncluded && upperIncluded)))
        {
            return Empty;
        }

        return new ExactInterval(lower, lowerIncluded, upper, upperIncluded);
    }

    public override string ToString() =>
        _nonEmpty
            ? $"{(_lowerIncluded ? "[" : "]")}{_lower}, {_upper}{(_upperIncluded ? "]" : "[")}"
            : "∅";

    private static InvalidOperationException EmptyBound() =>
        new("L'intervalle vide n'a pas de borne.");
}

/// <summary>Formes possibles de T_c ∩ [0, 1] pour une paire (K, Q) d'une translation (D-5′, tableau des formes).</summary>
internal enum ContactTimesShape
{
    /// <summary>∅.</summary>
    Empty,

    /// <summary>{τ}.</summary>
    SinglePoint,

    /// <summary>{τ₁, τ₂} avec τ₁ &lt; τ₂ ; seulement si T_o ≠ ∅ (lemme D-5′).</summary>
    TwoIsolatedPoints,

    /// <summary>[τ₁, τ₂] avec τ₁ &lt; τ₂ ; seulement si T_o = ∅ (lemme D-5′).</summary>
    ClosedInterval,
}

/// <summary>
/// T_c ∩ [0, 1], instants de contact sans chevauchement d'une translation sur la portion :
/// ∅, {τ}, {τ₁, τ₂} avec τ₁ &lt; τ₂, ou [τ₁, τ₂] avec τ₁ &lt; τ₂. T_c n'est jamais un intervalle ouvert ou
/// semi-ouvert, ni la réunion d'un point et d'un intervalle (D-5′). La valeur par défaut est ∅.
/// </summary>
internal readonly struct ContactTimes
{
    private readonly Surd _first;
    private readonly Surd _second;

    private ContactTimes(ContactTimesShape shape, Surd first, Surd second)
    {
        Shape = shape;
        _first = first;
        _second = second;
    }

    /// <summary>Forme de l'ensemble.</summary>
    internal ContactTimesShape Shape { get; }

    /// <summary>τ pour {τ}, τ₁ pour {τ₁, τ₂} et pour [τ₁, τ₂].</summary>
    /// <exception cref="InvalidOperationException">L'ensemble est vide.</exception>
    internal Surd First => Shape == ContactTimesShape.Empty ? throw EmptySet() : _first;

    /// <summary>τ pour {τ} (même valeur que <see cref="First"/>), τ₂ pour {τ₁, τ₂} et pour [τ₁, τ₂].</summary>
    /// <exception cref="InvalidOperationException">L'ensemble est vide.</exception>
    internal Surd Second => Shape == ContactTimesShape.Empty ? throw EmptySet() : _second;

    /// <summary>Appartenance exacte de <paramref name="t"/>.</summary>
    internal bool Contains(Surd t) => Shape switch
    {
        ContactTimesShape.Empty => false,
        ContactTimesShape.SinglePoint => t.CompareTo(_first) == 0,
        ContactTimesShape.TwoIsolatedPoints => t.CompareTo(_first) == 0 || t.CompareTo(_second) == 0,
        ContactTimesShape.ClosedInterval => t.CompareTo(_first) >= 0 && t.CompareTo(_second) <= 0,
        _ => throw new InvalidOperationException("Forme d'ensemble inconnue."),
    };

    /// <summary>
    /// T_c ∩ [0, 1] = (T_∩ ∩ [0, 1]) ∖ (T_o ∩ [0, 1]), à partir des deux ensembles restreints à la portion.
    /// </summary>
    /// <remarks>
    /// Lemme D-5′ : si T_o ≠ ∅, alors T_∩ = adh(T_o) ; restreints à [0, 1] avec T_o ∩ [0, 1] ≠ ∅, les deux
    /// ensembles ont donc les mêmes bornes, et T_c ne contient que les bornes de T_∩ exclues de T_o
    /// (au plus deux points isolés). Si T_o ∩ [0, 1] = ∅, T_c ∩ [0, 1] = T_∩ ∩ [0, 1].
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// <paramref name="intersection"/> n'est ni vide ni fermé, ou les deux ensembles ne vérifient pas la
    /// relation d'adhérence du lemme D-5′.
    /// </exception>
    internal static ContactTimes Difference(ExactInterval intersection, ExactInterval overlap)
    {
        if (intersection.IsEmpty)
        {
            if (!overlap.IsEmpty)
            {
                throw new ArgumentException("T_o ∩ [0, 1] doit être contenu dans T_∩ ∩ [0, 1].", nameof(overlap));
            }

            return default;
        }

        if (!intersection.LowerIncluded || !intersection.UpperIncluded)
        {
            throw new ArgumentException("T_∩ ∩ [0, 1] est un intervalle fermé.", nameof(intersection));
        }

        Surd lower = intersection.Lower;
        Surd upper = intersection.Upper;
        if (overlap.IsEmpty)
        {
            return lower.CompareTo(upper) == 0
                ? new ContactTimes(ContactTimesShape.SinglePoint, lower, lower)
                : new ContactTimes(ContactTimesShape.ClosedInterval, lower, upper);
        }

        if (overlap.Lower.CompareTo(lower) != 0 || overlap.Upper.CompareTo(upper) != 0)
        {
            throw new ArgumentException("Lemme D-5′ : adh(T_o ∩ [0, 1]) doit valoir T_∩ ∩ [0, 1].", nameof(overlap));
        }

        bool lowerContact = !overlap.LowerIncluded;
        bool upperContact = !overlap.UpperIncluded;
        if (lowerContact && upperContact)
        {
            return new ContactTimes(ContactTimesShape.TwoIsolatedPoints, lower, upper);
        }

        if (lowerContact)
        {
            return new ContactTimes(ContactTimesShape.SinglePoint, lower, lower);
        }

        return upperContact
            ? new ContactTimes(ContactTimesShape.SinglePoint, upper, upper)
            : default;
    }

    public override string ToString() => Shape switch
    {
        ContactTimesShape.SinglePoint => $"{{{_first}}}",
        ContactTimesShape.TwoIsolatedPoints => $"{{{_first}, {_second}}}",
        ContactTimesShape.ClosedInterval => $"[{_first}, {_second}]",
        _ => "∅",
    };

    private static InvalidOperationException EmptySet() =>
        new("L'ensemble vide n'a pas d'élément.");
}
