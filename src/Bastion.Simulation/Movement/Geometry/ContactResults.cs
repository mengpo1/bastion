namespace Bastion.Simulation.Movement.Geometry;

/// <summary>Relation statique de deux polygones convexes fermés d'intérieur non vide (D-4).</summary>
internal enum StaticRelation
{
    /// <summary>Intersection fermée vide : séparation stricte sur au moins une normale.</summary>
    Separated,

    /// <summary>Intersection fermée non vide, intérieurs disjoints : contact sans chevauchement.</summary>
    Contact,

    /// <summary>Intérieurs sécants : chevauchement.</summary>
    Overlap,
}

/// <summary>
/// Ensembles temporels d'une translation K(t) = K₀ + t·v face à un Q immobile (D-5′) : T_∩ (intersection
/// fermée), T_o (chevauchement des intérieurs) et T_c = T_∩ ∖ T_o (contact sans chevauchement), sur ℝ et
/// sur la portion [0, 1], ainsi que τ_o (C-4, précision v2).
/// </summary>
/// <remarks>
/// Toutes les valeurs se déduisent de T_∩ et T_o sur ℝ. Le résultat ne porte que sur la géométrie de la
/// paire (K, Q) ; il ne dépend d'aucune propriété de l'occupant.
/// </remarks>
internal sealed class TranslationContact
{
    /// <summary>Déduit les ensembles sur [0, 1] et τ_o des ensembles sur ℝ.</summary>
    internal TranslationContact(ExactInterval intersectionOnLine, ExactInterval overlapOnLine)
    {
        IntersectionOnLine = intersectionOnLine;
        OverlapOnLine = overlapOnLine;
        Intersection = intersectionOnLine.IntersectUnit();
        Overlap = overlapOnLine.IntersectUnit();
        Contact = ContactTimes.Difference(Intersection, Overlap);
        Overlaps = !Overlap.IsEmpty;
        if (Overlaps)
        {
            // T_o = ]α, β[ sur ℝ. C-4 : τ_o = inf(T_o ∩ [0, 1]) = max(0, α) ; 0 ∈ T_o si et seulement si α < 0.
            Surd alpha = overlapOnLine.Lower;
            OverlapInfimum = Surd.Max(Surd.Zero, alpha);
            OverlapAtInfimum = alpha.Sign < 0;
        }
    }

    /// <summary>T_∩ sur ℝ : ∅ ou [α, β] avec α ≤ β.</summary>
    internal ExactInterval IntersectionOnLine { get; }

    /// <summary>T_o sur ℝ : ∅ ou ]α, β[ avec α &lt; β.</summary>
    internal ExactInterval OverlapOnLine { get; }

    /// <summary>T_∩ ∩ [0, 1] : ∅, {τ} ou [τ₁, τ₂].</summary>
    internal ExactInterval Intersection { get; }

    /// <summary>T_o ∩ [0, 1] : ∅, ]α, β[, [0, β[, ]α, 1] ou [0, 1].</summary>
    internal ExactInterval Overlap { get; }

    /// <summary>T_c ∩ [0, 1] = <see cref="Intersection"/> ∖ <see cref="Overlap"/>.</summary>
    internal ContactTimes Contact { get; }

    /// <summary>Vrai si et seulement si la portion chevauche : T_o ∩ [0, 1] ≠ ∅.</summary>
    internal bool Overlaps { get; }

    /// <summary>
    /// τ_o = inf(T_o ∩ [0, 1]) = max(0, α) si <see cref="Overlaps"/>, sinon <c>null</c>. Si α ≥ 0, τ_o est un
    /// instant de contact pur (τ_o ∈ T_c), jamais un instant de chevauchement, car T_o est ouvert.
    /// </summary>
    internal Surd? OverlapInfimum { get; }

    /// <summary>
    /// Vrai si et seulement si 0 ∈ T_o, soit <see cref="Overlaps"/> et α &lt; 0 (τ_o = 0 ∈ T_o). Faux si α ≥ 0
    /// (pour α = 0, τ_o = 0 ∈ T_c) et faux si la portion ne chevauche pas (précision v2 de C-4).
    /// </summary>
    internal bool OverlapAtInfimum { get; }
}

/// <summary>Nature d'un angle de contact d'une rotation sans chevauchement (P-CE1).</summary>
internal enum RotationContactKind
{
    /// <summary>Contact à la pose initiale (θ = 0), constaté par le prédicat statique.</summary>
    StartPose,

    /// <summary>Contact à la pose finale (θ = σ·θ_f), constaté par le prédicat statique.</summary>
    EndPose,

    /// <summary>Type (i) : un coin de K atteint un sommet de Q, à distance R du centre.</summary>
    CornerOnVertex,

    /// <summary>
    /// Type (ii) : un coin de K atteint le pied de la perpendiculaire abaissée du centre sur la droite d'une
    /// arête de Q, ce pied appartenant à l'arête et la distance valant R.
    /// </summary>
    CornerOnEdge,
}

/// <summary>
/// Angle de contact θ d'une rotation, représenté exactement par (cos θ, sin θ) ∈ ℚ(√2)². L'angle est signé
/// et compté depuis le cap initial ; θ > 0 correspond au sens horaire à l'écran.
/// </summary>
internal readonly struct RotationContactAngle
{
    internal RotationContactAngle(Surd cos, Surd sin, RotationContactKind kind, int? corner, Vec? point)
    {
        Cos = cos;
        Sin = sin;
        Kind = kind;
        Corner = corner;
        Point = point;
    }

    /// <summary>cos θ.</summary>
    internal Surd Cos { get; }

    /// <summary>sin θ, du signe du sens de rotation pour un angle intérieur.</summary>
    internal Surd Sin { get; }

    /// <summary>Nature du contact.</summary>
    internal RotationContactKind Kind { get; }

    /// <summary>Rang j du coin de K en contact (angles intérieurs seulement, <c>null</c> aux poses extrêmes).</summary>
    internal int? Corner { get; }

    /// <summary>
    /// Point de contact unique w, en coordonnées absolues (angles intérieurs seulement, <c>null</c> aux poses
    /// extrêmes) : w = c + R_θ o_j, o_j étant le décalage du coin j au cap initial (P-CE1 (a) et (b)).
    /// </summary>
    internal Vec? Point { get; }

    public override string ToString() =>
        Corner is null
            ? $"{Kind} ({Cos}, {Sin})"
            : $"{Kind} ({Cos}, {Sin}) coin {Corner} en ({Point?.X}, {Point?.Y})";
}

/// <summary>Contacts d'une rotation (P-CE1), ou constat de chevauchement (classe 5 de D-1′).</summary>
internal sealed class RotationContactResult
{
    /// <exception cref="ArgumentException">Une rotation qui chevauche ne porte aucun angle.</exception>
    internal RotationContactResult(bool overlaps, IReadOnlyList<RotationContactAngle> angles)
    {
        ArgumentNullException.ThrowIfNull(angles);
        if (overlaps && angles.Count > 0)
        {
            throw new ArgumentException("Une rotation qui chevauche ne porte aucun angle de contact.", nameof(angles));
        }

        Overlaps = overlaps;
        Angles = Array.AsReadOnly(angles.ToArray());
    }

    /// <summary>
    /// Vrai si la rotation chevauche Q : ses angles relèvent de la classe 5 de D-1′, hors de ℚ(√2) en
    /// général, et ne sont pas pris en charge. C'est une limite géométrique.
    /// </summary>
    internal bool Overlaps { get; }

    /// <summary>
    /// Vide si <see cref="Overlaps"/> ; sinon l'ensemble exact des contacts sur I, bornes comprises, sans
    /// doublon, dans l'ordre de parcours, c'est-à-dire par cos décroissant (NV-3).
    /// </summary>
    internal IReadOnlyList<RotationContactAngle> Angles { get; }
}
