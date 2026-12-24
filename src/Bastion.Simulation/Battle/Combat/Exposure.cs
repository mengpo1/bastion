using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Exposition d'une cible (MEC-0008, M8-C04) : nombre de ses dix-huit points d'exposition reliés à l'œil du tireur par une
/// ligne dégagée selon le noyau exact de la ligne de vue de M7-C05 (<see cref="SightGeometry.IsBlocked"/> : mêmes obstacles
/// visuels, frôlement admis, passage entre obstacles jointifs bloqué ; unités et corps sans effet, M8-C07). Calcul exact
/// dans ℚ(√2), aucune virgule flottante (M8-I02). Ces points sont distincts des points visés de la perception (M7-C02,
/// <see cref="Perception.AimPoints"/>), qui ne décident que de la rotation nécessaire (M8-C06).
/// </summary>
/// <remarks>
/// <para>
/// Grille (CB3, M8-C04) : six tranches égales le long de la dimension longitudinale du volume réel (la hauteur debout ou à
/// genou ; la longueur, le long de la face, couché), un point au milieu de chaque tranche dans cette dimension, à
/// (2i + 1) / 12 de la dimension depuis son extrémité (i de 0 à 5) ; trois points sur la largeur ; le tout dans le plan
/// médian du volume réel qui contient ces deux dimensions : plan vertical passant par le centre du volume et parallèle à
/// sa largeur, debout et à genou ; plan horizontal, couché, relevé à la hauteur de l'œil de la posture couchée de la
/// cible (œil nominal de son type, M8-C12). Le volume est placé selon son ancrage (A1) et l'une des huit orientations.
/// </para>
/// <para>
/// Choix technique du placement transversal (M8-C04, mandat LOT-1W §8) : les trois points sont les milieux de trois bandes
/// égales de la largeur, à −L/3, 0 et +L/3 du plan de symétrie, L étant la largeur. C'est la construction des tranches
/// longitudinales (milieu de chaque tranche) appliquée à la largeur : répartition symétrique et régulière, chaque point
/// représentant une même part de la largeur, tous strictement à l'intérieur du volume (aucun point sur une face, où le
/// frôlement d'un obstacle voisin compterait comme dégagé). Les deux exigences de M8-C04 sont vérifiées par un oracle
/// indépendant dans les tests.
/// </para>
/// <para>
/// Unité penchée (<c>MEC-0010</c>, M10-C04) : les points situés au moins à la hauteur du bas de la partie haute suivent cette
/// partie, aux milieux des trois bandes de sa largeur ; les autres sont inchangés.
/// </para>
/// </remarks>
internal static class Exposure
{
    /// <summary>
    /// Les dix-huit points d'exposition d'une unité de la bataille, dans sa posture et son état de penché courants, dans l'ordre
    /// de <see cref="BodyGeometry.ExposurePoints"/>, qui les construit.
    /// </summary>
    internal static Point3[] Points(BattleUnit target, int cellWidthMm) =>
        BodyGeometry.Of(target, cellWidthMm).ExposurePoints(ProneEyeHeightOf(target));

    /// <summary>
    /// Nombre de points d'exposition de <paramref name="target"/> (0 à 18) reliés à <paramref name="eye"/> par une ligne
    /// dégagée (M7-C05). Seule la carte arrête une ligne.
    /// </summary>
    internal static int ExposedPoints(TacticalMap map, Point3 eye, BattleUnit target)
    {
        SightGeometry sight = SightGeometry.Of(map);
        int exposed = 0;
        foreach (Point3 point in Points(target, map.CellWidthMm))
        {
            if (!sight.IsBlocked(eye, point))
            {
                exposed++;
            }
        }

        return exposed;
    }

    /// <summary>
    /// Hauteur de l'œil couché de la cible : œil nominal de la posture couchée de son type, donnée publique du gabarit
    /// (M8-C12, D18), ou mi-hauteur du volume si elle n'a pas de profil (cas sans objet dans un scénario de combat, où toute
    /// cible consciente a un profil).
    /// </summary>
    private static int ProneEyeHeightOf(BattleUnit target) =>
        target.Profile is UnitProfile profile ? profile.Prone.EyeHeightMm : Math.Max(1, target.Body.HeightMm / 2);
}
