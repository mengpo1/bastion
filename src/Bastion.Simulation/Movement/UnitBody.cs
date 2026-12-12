namespace Bastion.Simulation.Movement;

/// <summary>
/// Emprise rectangulaire de l'unité, configurable par type (Q1.2), orientée selon A8 :
/// largeur perpendiculaire à la direction de face, profondeur parallèle, hauteur verticale.
/// Dans MEC-0003, le contrôle se fait en plan (A2) : la hauteur est conservée mais n'intervient pas.
/// </summary>
/// <remarks>
/// Ancrage (LOT-1T, ancrage du couché par la tête, décision du propriétaire du 12 décembre 2026) : l'unité est placée par
/// sa case de référence, dont le centre est le pivot de toute rotation ; le centre du volume est à
/// <see cref="ForwardOffsetMm"/> millimètres de ce centre, le long de la face (négatif : vers l'arrière). Debout et à
/// genou, 0 : le volume est centré sur la case. Couché, −750 : la tête est sur la case de référence et le corps s'étend
/// vers l'arrière. Le décalage est strictement inférieur, en valeur absolue, à la demi-profondeur : le pivot reste à
/// l'intérieur du volume, domaine du noyau géométrique (<c>docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md</c>).
/// </remarks>
public sealed record UnitBody
{
    /// <exception cref="ArgumentException">Une dimension ou le décalage n'est pas un nombre entier de millimètres.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Dimension nulle ou négative, ou décalage dont la valeur absolue atteint la demi-profondeur.
    /// </exception>
    public UnitBody(decimal widthMm, decimal depthMm, decimal heightMm, decimal forwardOffsetMm = 0m)
    {
        WidthMm = Millimetres.RequirePositiveInteger(widthMm, "La largeur de l'unité", nameof(widthMm));
        DepthMm = Millimetres.RequirePositiveInteger(depthMm, "La profondeur de l'unité", nameof(depthMm));
        HeightMm = Millimetres.RequirePositiveInteger(heightMm, "La hauteur de l'unité", nameof(heightMm));
        ForwardOffsetMm = Millimetres.RequireInteger(forwardOffsetMm, "Le décalage du volume", nameof(forwardOffsetMm));
        if (2L * Math.Abs((long)ForwardOffsetMm) >= DepthMm)
        {
            throw new ArgumentOutOfRangeException(
                nameof(forwardOffsetMm),
                forwardOffsetMm,
                $"Le décalage du volume doit être strictement inférieur à sa demi-profondeur ({DepthMm} / 2 mm) : le centre "
                + $"de la case de référence, pivot des rotations, reste à l'intérieur du volume ; valeur reçue : {forwardOffsetMm} mm.");
        }
    }

    /// <summary>Profil humain initial, debout : 600 × 600 × 1 800 mm (Q1.6).</summary>
    public static UnitBody StandardHuman { get; } = new(600m, 600m, 1800m);

    public int WidthMm { get; }

    public int DepthMm { get; }

    public int HeightMm { get; }

    /// <summary>
    /// Décalage du centre du volume depuis le centre de la case de référence, le long de la face, en millimètres entiers
    /// (positif vers l'avant) ; |décalage| &lt; profondeur / 2.
    /// </summary>
    public int ForwardOffsetMm { get; }
}
