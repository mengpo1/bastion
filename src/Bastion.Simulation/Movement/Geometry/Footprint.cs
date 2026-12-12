namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Emprise rectangulaire orientée selon l'une des huit directions (A8) : la largeur suit l'axe latéral
/// « droite », la profondeur suit la face. Le rang des coins reprend la convention de <c>Offsets</c> dans la
/// géométrie de pas existante (fichier StepGeometry, L124–138), sans l'appeler : un coin garde son rang d'une
/// orientation à l'autre, d'où offsets(h + 1) = R₄₅ · offsets(h).
/// </summary>
/// <remarks>
/// Repère : x vers l'est, y vers le sud. Cap θ = rang × 45°, compté du nord dans le sens horaire ;
/// face = (sin θ, −cos θ) = R_θ(0, −1), droite = (cos θ, sin θ). R_θ est la matrice de rotation usuelle
/// dans ce repère : θ > 0 correspond au sens horaire à l'écran.
/// </remarks>
internal sealed class Footprint
{
    /// <summary>Construit l'emprise après contrôle de ses préconditions.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Demi-largeur ou demi-profondeur nulle ou négative, ou orientation hors des valeurs de <see cref="Direction"/>.
    /// </exception>
    internal Footprint(Vec center, Rational halfWidth, Rational halfDepth, Direction heading)
    {
        if (halfWidth.Sign <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(halfWidth), halfWidth, "La demi-largeur doit être strictement positive.");
        }

        if (halfDepth.Sign <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(halfDepth), halfDepth, "La demi-profondeur doit être strictement positive.");
        }

        if (!Enum.IsDefined(heading))
        {
            throw new ArgumentOutOfRangeException(nameof(heading), heading, "Orientation inconnue.");
        }

        Center = center;
        HalfWidth = halfWidth;
        HalfDepth = halfDepth;
        Heading = heading;
        RadiusSquared = halfWidth * halfWidth + halfDepth * halfDepth;

        (Vec forward, Vec right) = Frame(heading);
        Vec lateral = right * halfWidth;
        Vec longitudinal = forward * halfDepth;
        Vec[] offsets =
        [
            lateral + longitudinal,
            lateral - longitudinal,
            Opposite(lateral) - longitudinal,
            Opposite(lateral) + longitudinal,
        ];
        CornerOffsets = Array.AsReadOnly(offsets);
    }

    /// <summary>Centre de l'emprise, centre de toute rotation.</summary>
    internal Vec Center { get; }

    /// <summary>Demi-largeur a, mesurée selon l'axe « droite ».</summary>
    internal Rational HalfWidth { get; }

    /// <summary>Demi-profondeur b, mesurée selon la face.</summary>
    internal Rational HalfDepth { get; }

    /// <summary>Orientation de la face.</summary>
    internal Direction Heading { get; }

    /// <summary>R² = a² + b², carré de la distance du centre à chaque coin. R lui-même n'est jamais calculé.</summary>
    internal Rational RadiusSquared { get; }

    /// <summary>
    /// Décalages du centre vers les coins de rangs 0 à 3 : droite + face, droite − face, −droite − face,
    /// −droite + face (chaque terme étant pondéré par sa demi-dimension).
    /// </summary>
    internal IReadOnlyList<Vec> CornerOffsets { get; }

    /// <summary>Polygone de l'emprise ; ses sommets sont les coins dans l'ordre de leurs rangs.</summary>
    internal ConvexPolygon ToPolygon() =>
        new(CornerOffsets.Select(offset => Center + offset).ToArray());

    private static Vec Opposite(Vec vector) => new(-vector.X, -vector.Y);

    /// <summary>
    /// Vecteur de face et vecteur latéral droit de l'orientation, unitaires, exacts dans ℚ(√2). Interne, pour que la table
    /// des huit cadres de l'emprise serve aussi à placer l'œil d'une unité (M7-C02, <c>UnitFootprints.Offset</c>).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Orientation hors des valeurs de <see cref="Direction"/>.</exception>
    internal static (Vec Forward, Vec Right) Frame(Direction heading)
    {
        Surd h = Surd.HalfRoot2;
        (Surd sin, Surd cos) = heading switch
        {
            Direction.N => ((Surd)0, (Surd)1),
            Direction.NE => (h, h),
            Direction.E => ((Surd)1, (Surd)0),
            Direction.SE => (h, -h),
            Direction.S => ((Surd)0, (Surd)(-1)),
            Direction.SW => (-h, -h),
            Direction.W => ((Surd)(-1), (Surd)0),
            Direction.NW => (-h, h),
            _ => throw new ArgumentOutOfRangeException(nameof(heading), heading, "Orientation inconnue."),
        };
        return (new Vec(sin, -cos), new Vec(cos, sin));
    }
}
