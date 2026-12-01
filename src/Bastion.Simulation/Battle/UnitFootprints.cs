using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Passage d'une unité au noyau géométrique exact, pour la seule relation statique de deux emprises (classe 1,
/// 1P-Q4) : <see cref="Footprint"/>, <see cref="ConvexPolygon"/> et <see cref="ContactGeometry.Classify"/>, et aucune
/// autre fonction du noyau (AN-2). Le noyau n'est appelé que d'ici et reste interne (M6-I04, INV-3).
/// </summary>
/// <remarks>
/// Convention de <c>StepGeometry</c> : x vers l'est, y vers le sud ; le centre de la case (c, l) est en
/// (c × W, l × W), W étant la largeur de case de la carte. L'unité est centrée sur sa case (1P-Q2) ; ses
/// demi-dimensions sont des rationnels exacts. Aucune virgule flottante, aucune tolérance.
/// </remarks>
internal static class UnitFootprints
{
    /// <summary>Polygone exact de l'emprise au repos d'une unité centrée sur <paramref name="cell"/>.</summary>
    internal static ConvexPolygon Polygon(GridPosition cell, Direction orientation, UnitBody body, int cellWidthMm)
    {
        var center = new Vec((Rational)((long)cell.Column * cellWidthMm), (Rational)((long)cell.Row * cellWidthMm));
        return new Footprint(center, Rational.Of(body.WidthMm, 2), Rational.Of(body.DepthMm, 2), orientation).ToPolygon();
    }

    /// <summary>Les intérieurs des deux emprises se chevauchent-ils ? Le contact sans chevauchement est admis (A-5).</summary>
    internal static bool Overlap(ConvexPolygon first, ConvexPolygon second) =>
        ContactGeometry.Classify(first, second) == StaticRelation.Overlap;
}
