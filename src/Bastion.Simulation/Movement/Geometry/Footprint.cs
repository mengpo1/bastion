namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Emprise rectangulaire orientée selon l'une des huit directions (A8) : la largeur suit l'axe latéral
/// « droite », la profondeur suit la face. Le rang des coins reprend la convention de <c>Offsets</c> dans la
/// géométrie de pas existante (fichier StepGeometry, L124–138), sans l'appeler : un coin garde son rang d'une
/// orientation à l'autre, d'où offsets(h + 1) = R₄₅ · offsets(h).
/// </summary>
/// <remarks>
/// <para>
/// Repère : x vers l'est, y vers le sud. Cap θ = rang × 45°, compté du nord dans le sens horaire ;
/// face = (sin θ, −cos θ) = R_θ(0, −1), droite = (cos θ, sin θ). R_θ est la matrice de rotation usuelle
/// dans ce repère : θ > 0 correspond au sens horaire à l'écran.
/// </para>
/// <para>
/// Pivot (LOT-1T, extension du noyau) : le centre de rotation peut être décalé de d le long de la face,
/// pivot = centre + d·face, avec |d| &lt; b (pivot strictement intérieur, domaine de D-2 et de P-CE1 étendus,
/// démonstration : <c>docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md</c>). Les coins sont alors à des
/// distances inégales du pivot. Avec d = 0, le pivot est le centre et l'emprise est celle d'avant l'extension.
/// </para>
/// </remarks>
internal sealed class Footprint
{
    /// <summary>Construit l'emprise, pivot au centre, après contrôle de ses préconditions.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Demi-largeur ou demi-profondeur nulle ou négative, ou orientation hors des valeurs de <see cref="Direction"/>.
    /// </exception>
    internal Footprint(Vec center, Rational halfWidth, Rational halfDepth, Direction heading)
        : this(center, halfWidth, halfDepth, heading, Rational.Zero)
    {
    }

    /// <summary>
    /// Construit l'emprise de centre <paramref name="center"/>, dont le pivot de rotation est à
    /// <paramref name="pivotOffset"/> devant le centre, le long de la face (une valeur négative le place derrière).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Demi-largeur ou demi-profondeur nulle ou négative, orientation hors des valeurs de <see cref="Direction"/>,
    /// ou décalage dont la valeur absolue atteint la demi-profondeur (pivot hors de l'intérieur de l'emprise).
    /// </exception>
    internal Footprint(Vec center, Rational halfWidth, Rational halfDepth, Direction heading, Rational pivotOffset)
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

        if (pivotOffset.CompareTo(halfDepth) >= 0 || pivotOffset.CompareTo(-halfDepth) <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pivotOffset), pivotOffset, "Le pivot doit être strictement intérieur : |décalage| < demi-profondeur.");
        }

        Center = center;
        HalfWidth = halfWidth;
        HalfDepth = halfDepth;
        Heading = heading;
        PivotOffset = pivotOffset;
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

        Vec shift = forward * pivotOffset;
        Pivot = center + shift;
        PivotCornerOffsets = Array.AsReadOnly(offsets.Select(offset => offset - shift).ToArray());

        // Coins avant (rangs 0 et 3) : a² + (b − d)² ; coins arrière (rangs 1 et 2) : a² + (b + d)².
        Rational front = halfWidth * halfWidth + (halfDepth - pivotOffset) * (halfDepth - pivotOffset);
        Rational rear = halfWidth * halfWidth + (halfDepth + pivotOffset) * (halfDepth + pivotOffset);
        PivotRadiiSquared = Array.AsReadOnly(new[] { front, rear, rear, front });
    }

    /// <summary>
    /// Emprise dont le pivot est donné : centre = <paramref name="pivot"/> − <paramref name="pivotOffset"/>·face.
    /// C'est la pose que garde une rotation : même pivot, même décalage, autre cap.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Voir le constructeur.</exception>
    internal static Footprint AroundPivot(Vec pivot, Rational halfWidth, Rational halfDepth, Direction heading, Rational pivotOffset) =>
        new(pivot - Frame(heading).Forward * pivotOffset, halfWidth, halfDepth, heading, pivotOffset);

    /// <summary>Centre du rectangle. C'est aussi le centre de rotation quand le décalage du pivot est nul.</summary>
    internal Vec Center { get; }

    /// <summary>Centre de toute rotation : <see cref="Center"/> + <see cref="PivotOffset"/>·face.</summary>
    internal Vec Pivot { get; }

    /// <summary>Décalage d du pivot le long de la face, compté depuis le centre ; |d| &lt; demi-profondeur.</summary>
    internal Rational PivotOffset { get; }

    /// <summary>Demi-largeur a, mesurée selon l'axe « droite ».</summary>
    internal Rational HalfWidth { get; }

    /// <summary>Demi-profondeur b, mesurée selon la face.</summary>
    internal Rational HalfDepth { get; }

    /// <summary>Orientation de la face.</summary>
    internal Direction Heading { get; }

    /// <summary>
    /// R² = a² + b², carré de la distance du centre du rectangle à chaque coin ; c'est aussi chaque R_j² quand le pivot est
    /// au centre. Les rotations utilisent <see cref="PivotRadiiSquared"/>. R lui-même n'est jamais calculé.
    /// </summary>
    internal Rational RadiusSquared { get; }

    /// <summary>
    /// Décalages du centre vers les coins de rangs 0 à 3 : droite + face, droite − face, −droite − face,
    /// −droite + face (chaque terme étant pondéré par sa demi-dimension).
    /// </summary>
    internal IReadOnlyList<Vec> CornerOffsets { get; }

    /// <summary>Décalages du pivot vers les coins de rangs 0 à 3 ; égaux à <see cref="CornerOffsets"/> si d = 0.</summary>
    internal IReadOnlyList<Vec> PivotCornerOffsets { get; }

    /// <summary>
    /// Carrés R_j² des distances du pivot aux coins de rangs 0 à 3 : a² + (b − d)² pour les coins avant (0 et 3),
    /// a² + (b + d)² pour les coins arrière (1 et 2). Tous égaux à <see cref="RadiusSquared"/> si d = 0.
    /// </summary>
    internal IReadOnlyList<Rational> PivotRadiiSquared { get; }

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
