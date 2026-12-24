namespace Bastion.Simulation.Battle;

/// <summary>
/// État de penché d'une unité (<c>MEC-0010</c>, M10-C01), relatif à son orientation. Seule une unité debout ou à genou, dont le
/// profil porte des paramètres de penché pour cette posture, peut être penchée ; toute autre unité est neutre.
/// </summary>
public enum Lean
{
    /// <summary>Neutre : non penchée. Valeur par défaut.</summary>
    None,

    /// <summary>Penchée à gauche de son orientation.</summary>
    Left,

    /// <summary>Penchée à droite de son orientation.</summary>
    Right,
}

/// <summary>
/// Paramètres de penché d'un type d'unité dans une posture (<c>MEC-0010</c>, M10-C02, M10-C03 et section 5), en millimètres
/// entiers strictement positifs : données de profil expérimentales et configurables, sans côté (le signe vient de
/// <see cref="Lean"/>). La partie haute du volume penché est une boîte de <paramref name="UpperWidthMm"/> ×
/// <paramref name="UpperDepthMm"/>, de <paramref name="UpperBottomMm"/> au sommet du volume de la posture, dont le centre est
/// décalé de <paramref name="UpperLateralMm"/> du centre de ce volume, du côté du penché.
/// </summary>
/// <param name="EyeLateralMm">Amplitude de l'œil : son décalage latéral, du côté du penché, à hauteur inchangée.</param>
/// <param name="UpperWidthMm">Largeur de la partie haute.</param>
/// <param name="UpperDepthMm">Profondeur de la partie haute.</param>
/// <param name="UpperBottomMm">Hauteur du bas de la partie haute, strictement comprise entre 0 et la hauteur du volume.</param>
/// <param name="UpperLateralMm">Décalage latéral du centre de la partie haute.</param>
public sealed record LeanShape(int EyeLateralMm, int UpperWidthMm, int UpperDepthMm, int UpperBottomMm, int UpperLateralMm)
{
    /// <summary>Paramètres initiaux du fantassin debout (<c>MEC-0010</c>, section 5). Aucun scénario livré ne les emploie en P-1.</summary>
    public static LeanShape ExperimentalStanding { get; } = new(600, 600, 600, 1200, 450);

    /// <summary>Paramètres initiaux du fantassin à genou (<c>MEC-0010</c>, section 5). Aucun scénario livré ne les emploie en P-1.</summary>
    public static LeanShape ExperimentalKneeling { get; } = new(600, 600, 600, 800, 450);

    /// <summary>Amplitude de l'origine du tir : celle de l'œil (PA-3).</summary>
    public int ShotOriginLateralMm => EyeLateralMm;
}

/// <summary>
/// Partie haute du volume d'une unité penchée telle qu'un camp la connaît (<c>MEC-0010</c>, M10-C02, M10-C09), en
/// millimètres : largeur, profondeur, hauteur de son bas (son sommet est celui du volume) et décalage latéral signé de son
/// centre depuis celui du volume, positif vers la droite de l'orientation. Comme les dimensions et l'ancrage, elle place le
/// volume réel sans rien dire du profil ; l'amplitude de l'œil n'y figure pas.
/// </summary>
public sealed record LeanedUpperBody(int WidthMm, int DepthMm, int BottomMm, int LateralOffsetMm);

/// <summary>
/// Partie du volume réel d'une unité connue, pour l'affichage et la désignation : prisme droit dont <paramref name="Corners"/>
/// sont les quatre sommets au sol, dans l'ordre du contour, entre les hauteurs <paramref name="BottomMm"/> et
/// <paramref name="TopMm"/>. Calculée exactement par le moteur puis convertie ; aucune règle ne la relit.
/// </summary>
public sealed record BodyVolume(IReadOnlyList<GroundPoint> Corners, double BottomMm, double TopMm);
