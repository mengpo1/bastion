namespace Bastion.Simulation.Movement;

/// <summary>
/// Direction d'un pas relative à l'orientation du corps (MEC-0009, section 4) : soit k l'écart, en huitièmes de tour,
/// entre l'orientation et la direction du pas, la classe est r = min(k, 8 − k). Un pas est orthogonal ou diagonal selon sa
/// direction dans la grille, non selon cette classe.
/// </summary>
public enum RelativeDirection
{
    /// <summary>r = 0 : dans l'axe de la face.</summary>
    Forward = 0,

    /// <summary>r = 1 : à 45° de la face.</summary>
    ForwardOblique = 1,

    /// <summary>r = 2 : perpendiculaire à la face, d'un côté ou de l'autre.</summary>
    Lateral = 2,

    /// <summary>r = 3 : à 135° de la face.</summary>
    BackwardOblique = 3,

    /// <summary>r = 4 : à l'opposé de la face.</summary>
    Backward = 4,
}

/// <summary>
/// Barème de la reptation (MEC-0009, M9-C03, M9-C06, section 4) : le couché translate son volume sans le tourner, et le coût
/// d'un pas dépend de sa direction relative à l'orientation du corps. Deux barèmes de la forme de celui de la marche
/// (<see cref="MovementRules"/>) : l'un pour l'avant et l'avant-oblique, l'autre pour le latéral, l'arrière-oblique et
/// l'arrière. Chacun applique, sans changement, le facteur de terrain et les arrondis de MEC-0003 (Q3.7 à Q3.9, Q3.13).
/// Données de profil expérimentales et configurables, et non un équilibrage définitif.
/// </summary>
public sealed record CrawlRules
{
    /// <param name="forward">Barème des pas vers l'avant et l'avant-oblique.</param>
    /// <param name="lateralOrBackward">Barème des pas latéraux, arrière-obliques et vers l'arrière.</param>
    /// <exception cref="ArgumentNullException">Un barème est absent.</exception>
    public CrawlRules(MovementRules forward, MovementRules lateralOrBackward)
    {
        Forward = forward ?? throw new ArgumentNullException(nameof(forward));
        LateralOrBackward = lateralOrBackward ?? throw new ArgumentNullException(nameof(lateralOrBackward));
    }

    /// <summary>Barème des pas vers l'avant et l'avant-oblique.</summary>
    public MovementRules Forward { get; }

    /// <summary>Barème des pas latéraux, arrière-obliques et vers l'arrière.</summary>
    public MovementRules LateralOrBackward { get; }

    /// <summary>Classe de la direction du pas <paramref name="step"/> relative à l'orientation <paramref name="orientation"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Direction ou orientation inconnue.</exception>
    public static RelativeDirection Relative(Direction orientation, Direction step)
    {
        if (!Enum.IsDefined(orientation))
        {
            throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation inconnue.");
        }

        if (!Enum.IsDefined(step))
        {
            throw new ArgumentOutOfRangeException(nameof(step), step, "Direction inconnue.");
        }

        int eighths = ((int)step - (int)orientation + 8) % 8;
        return (RelativeDirection)Math.Min(eighths, 8 - eighths);
    }

    /// <summary>Barème applicable à un pas de la classe donnée.</summary>
    public MovementRules RulesFor(RelativeDirection relative) =>
        relative <= RelativeDirection.ForwardOblique ? Forward : LateralOrBackward;

    /// <summary>
    /// Coût d'un pas dans la direction <paramref name="step"/>, pour un corps orienté selon <paramref name="orientation"/>,
    /// selon le terrain de la case d'arrivée : le barème de la classe relative du pas, avec le calcul de
    /// <see cref="MovementRules.CostOf"/> (facteur de terrain, puis règle des diagonales de la grille).
    /// </summary>
    public StepCost CostOf(Direction orientation, Direction step, TerrainType arrival) =>
        RulesFor(Relative(orientation, step)).CostOf(step, arrival);
}
