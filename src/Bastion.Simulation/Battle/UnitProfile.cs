using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Volume réel et hauteur des yeux d'un type d'unité dans une posture (MEC-0007, M7-C02) : l'œil est sur l'axe vertical
/// du centre de l'unité, à <paramref name="EyeHeightMm"/> millimètres au-dessus du sol, de 1 à la hauteur du volume.
/// </summary>
public sealed record PostureShape(UnitBody Body, int EyeHeightMm);

/// <summary>
/// Coûts des six transitions directes de posture (MEC-0007, M7-C03 ; paquet D, D1 et D2), en TU et en énergie, positifs
/// ou nuls. Données expérimentales configurables par type, et non un équilibrage définitif.
/// </summary>
public sealed record PostureCosts(
    StepCost StandingToKneeling,
    StepCost KneelingToStanding,
    StepCost StandingToProne,
    StepCost ProneToStanding,
    StepCost KneelingToProne,
    StepCost ProneToKneeling)
{
    /// <summary>Coût de la transition directe de <paramref name="from"/> à <paramref name="to"/>.</summary>
    /// <exception cref="ArgumentException">Les deux postures sont égales : ce n'est pas une transition.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Posture hors de l'énumération.</exception>
    public StepCost Of(Posture from, Posture to) => (from, to) switch
    {
        (Posture.Standing, Posture.Kneeling) => StandingToKneeling,
        (Posture.Kneeling, Posture.Standing) => KneelingToStanding,
        (Posture.Standing, Posture.Prone) => StandingToProne,
        (Posture.Prone, Posture.Standing) => ProneToStanding,
        (Posture.Kneeling, Posture.Prone) => KneelingToProne,
        (Posture.Prone, Posture.Kneeling) => ProneToKneeling,
        _ when from == to && Enum.IsDefined(from) => throw new ArgumentException($"La posture {from} n'est pas une transition.", nameof(to)),
        _ => throw new ArgumentOutOfRangeException(nameof(from), (from, to), "Posture inconnue."),
    };
}

/// <summary>
/// Profil d'un type d'unité (MEC-0007) : volume et hauteur des yeux par posture (Q1.2, QO-11, C1), champ de vision
/// orienté (B1), portée visuelle (E4), coût d'une rotation volontaire par huitième de tour (B2) et coûts des
/// changements de posture (D2). Ce sont des données de scénario, expérimentales et configurables, et non un
/// équilibrage définitif. Une unité sans profil ne voit rien, ne change pas de posture et ne tourne pas sur place ; elle
/// peut être vue et elle détecte par contact (MEC-0007, M7-C01).
/// </summary>
/// <param name="TypeName">Nom du type, non vide (par exemple « fantassin »).</param>
/// <param name="FieldOfViewDegrees">
/// Angle du champ de vision horizontal, centré sur l'orientation, limites comprises : 90, 180, 270 ou 360 degrés. Ces
/// seules valeurs gardent un test exact par comparaisons linéaires avec huit orientations (M6-I04) ; 90° est la valeur
/// initiale d'expérimentation (B1).
/// </param>
/// <param name="ViewRangeMm">Portée visuelle, en millimètres entiers, positive ou nulle ; 0 : l'unité ne voit rien.</param>
/// <param name="RotationTuPerEighth">Coût en TU d'un huitième de tour de rotation volontaire, positif ou nul.</param>
public sealed record UnitProfile(
    string TypeName,
    PostureShape Standing,
    PostureShape Kneeling,
    PostureShape Prone,
    int FieldOfViewDegrees,
    int ViewRangeMm,
    int RotationTuPerEighth,
    PostureCosts PostureCosts)
{
    /// <summary>Volume et yeux du type dans la posture donnée.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Posture hors de l'énumération.</exception>
    public PostureShape ShapeOf(Posture posture) => posture switch
    {
        Posture.Standing => Standing,
        Posture.Kneeling => Kneeling,
        Posture.Prone => Prone,
        _ => throw new ArgumentOutOfRangeException(nameof(posture), posture, "Posture inconnue."),
    };
}
