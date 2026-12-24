using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Volume réel et position d'observation (« œil ») d'un type d'unité dans une posture (MEC-0007, M7-C02 modifiée par le
/// mandat LOT-1T v1.1, §4) : l'œil est à <paramref name="EyeHeightMm"/> millimètres au-dessus du sol, de 1 à la hauteur du
/// volume, décalé du centre de l'emprise de <paramref name="EyeForwardMm"/> le long de la face (positif vers l'avant) et
/// de <paramref name="EyeLateralMm"/> le long de la droite (positif à droite), strictement à l'intérieur de l'emprise
/// horizontale. Les décalages suivent les huit orientations de l'unité (cadre A8 de l'emprise). Sans décalage, l'œil est
/// sur l'axe vertical du centre : positions actuelles debout et agenouillé.
/// </summary>
/// <param name="Lean">
/// Paramètres de penché de la posture (<c>MEC-0010</c>, M10-C02, M10-C03) : donnée facultative, debout ou à genou seulement. Sans
/// eux, une unité de ce type ne peut pas être penchée dans cette posture.
/// </param>
public sealed record PostureShape(UnitBody Body, int EyeHeightMm, int EyeForwardMm = 0, int EyeLateralMm = 0, LeanShape? Lean = null)
{
    /// <summary>Hauteur de l'origine du tir, donnée distincte de l'œil et de même valeur (<c>MEC-0010</c>, PA-3).</summary>
    public int ShotOriginHeightMm => EyeHeightMm;

    /// <summary>Décalage de l'origine du tir le long de la face : celui de l'œil (PA-3).</summary>
    public int ShotOriginForwardMm => EyeForwardMm;

    /// <summary>Décalage de l'origine du tir le long de la droite, au neutre : celui de l'œil (PA-3).</summary>
    public int ShotOriginLateralMm => EyeLateralMm;
}

/// <summary>
/// Position d'observation d'une unité (M7-C02), pour l'affichage seulement : abscisse vers l'est et ordonnée vers le sud,
/// dans le repère de la carte (centre de la case (c, l) en (c × W, l × W)), et hauteur au-dessus du sol, en millimètres.
/// Calculée exactement par le moteur puis convertie en <see cref="double"/> ; aucune règle ne la relit.
/// </summary>
public readonly record struct ObservationPoint(double XMm, double YMm, double HeightMm);

/// <summary>
/// Point au sol, pour l'affichage seulement : abscisse vers l'est et ordonnée vers le sud, dans le repère de la carte
/// (centre de la case (c, l) en (c × W, l × W)), en millimètres. Calculé exactement par le moteur puis converti en
/// <see cref="double"/> ; aucune règle ne le relit.
/// </summary>
public readonly record struct GroundPoint(double XMm, double YMm);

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
/// Profil d'un type d'unité (MEC-0007) : volume et position des yeux par posture (Q1.2, QO-11, C1), champ de vision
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
/// <param name="KneelingWalk">
/// Barème de la marche basse, à genou (MEC-0009, M9-C06, tranche U1) : donnée de profil facultative, expérimentale et
/// configurable, et non un équilibrage définitif. Même forme que le barème de la marche debout du scénario
/// (<see cref="BattleScenario.MovementRules"/>) : coût de base en TU et en énergie sur terrain normal, multiplicateur
/// d'énergie des diagonales ; facteur de terrain et arrondis de MEC-0003 inchangés. Sans barème, une unité agenouillée de ce
/// profil garde le refus « posture non debout » (<see cref="BattleCommandRefusal.NotStanding"/>, B-8), sans coût ni
/// révélation : les profils existants sont inchangés.
/// </param>
/// <param name="ProneCrawl">
/// Barème de la reptation, couchée (MEC-0009, M9-C03, M9-C06, tranche U2) : donnée de profil facultative, expérimentale et
/// configurable, et non un équilibrage définitif ; deux barèmes selon la direction du pas relative au corps (avant et
/// avant-oblique ; latéral, arrière-oblique et arrière), facteur de terrain et arrondis de MEC-0003 inchangés. Sans barème,
/// une unité couchée de ce profil garde le refus « posture non debout » (<see cref="BattleCommandRefusal.NotStanding"/>,
/// B-8), sans coût ni révélation.
/// </param>
/// <param name="Combat">
/// Données de combat du type (<c>MEC-0008</c>, M8-C01, M8-C02) : points de vie maximaux et arme de dotation. Facultatives :
/// seules les unités d'un scénario de combat en ont besoin.
/// </param>
public sealed record UnitProfile(
    string TypeName,
    PostureShape Standing,
    PostureShape Kneeling,
    PostureShape Prone,
    int FieldOfViewDegrees,
    int ViewRangeMm,
    int RotationTuPerEighth,
    PostureCosts PostureCosts,
    MovementRules? KneelingWalk = null,
    CrawlRules? ProneCrawl = null,
    CombatProfile? Combat = null)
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
