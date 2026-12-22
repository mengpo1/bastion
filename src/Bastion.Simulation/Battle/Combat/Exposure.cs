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
/// </remarks>
internal static class Exposure
{
    /// <summary>
    /// Les dix-huit points d'exposition d'une unité placée sur <paramref name="cell"/>, orientée <paramref name="orientation"/>,
    /// de volume <paramref name="body"/> dans la posture <paramref name="posture"/> ; <paramref name="proneEyeHeightMm"/> est
    /// la hauteur du plan des points pour un couché. Ordre : tranche après tranche, depuis le bas (debout, à genou) ou
    /// l'arrière (couché) ; dans chaque tranche, de gauche à droite.
    /// </summary>
    internal static Point3[] Points(GridPosition cell, Direction orientation, Posture posture, UnitBody body, int proneEyeHeightMm, int cellWidthMm)
    {
        (Vec forward, Vec right) = Footprint.Frame(orientation);
        Vec center = UnitFootprints.Center(cell, cellWidthMm) + (forward * (Surd)(Rational)body.ForwardOffsetMm);
        var points = new Point3[HitChance.ExposurePoints];
        int index = 0;
        for (int slice = 0; slice < 6; slice++)
        {
            for (int band = -1; band <= 1; band++)
            {
                Vec across = right * (Surd)Rational.Of(band * (long)body.WidthMm, 3);
                if (posture == Posture.Prone)
                {
                    // Le long de la face, de l'arrière vers l'avant : milieu de la tranche i à (2i − 5) / 12 de la longueur
                    // depuis le centre du volume.
                    Vec along = forward * (Surd)Rational.Of(((2L * slice) - 5) * body.DepthMm, 12);
                    Vec at = center + along + across;
                    points[index++] = new Point3(at.X, at.Y, proneEyeHeightMm);
                }
                else
                {
                    Vec at = center + across;
                    points[index++] = new Point3(at.X, at.Y, Rational.Of(((2L * slice) + 1) * body.HeightMm, 12));
                }
            }
        }

        return points;
    }

    /// <summary>Points d'exposition d'une unité de la bataille, dans sa posture courante.</summary>
    internal static Point3[] Points(BattleUnit target, int cellWidthMm) =>
        Points(target.Position, target.Orientation, target.Posture, target.Body, ProneEyeHeightOf(target), cellWidthMm);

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
