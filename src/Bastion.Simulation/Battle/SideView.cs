using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Source de la connaissance d'une unité dans la vue d'un camp (addendum du LOT-1P, points 2, 4 et 7). La tranche I1
/// n'en connaît que deux ; la tranche I3 ajoutera l'obstruction, la rencontre et le contact maintenu (M6-C14).
/// </summary>
public enum KnowledgeBasis
{
    /// <summary>Unité du camp observateur.</summary>
    Own,

    /// <summary>Unité d'un autre camp, déclarée connue par le scénario (A-10.4, 1P-Q6 a et b).</summary>
    Declared,
}

/// <summary>
/// Unité telle qu'un camp la connaît : identité, camp, état tactique, posture, case, orientation et emprise réelle,
/// en millimètres entiers. <paramref name="Resources"/> n'est donné que pour les unités du camp observateur ;
/// <paramref name="Bases"/> liste la ou les sources de cette connaissance.
/// </summary>
public sealed record KnownUnit(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    int WidthMm,
    int DepthMm,
    int HeightMm,
    UnitResources? Resources,
    IReadOnlyList<KnowledgeBasis> Bases);

/// <summary>
/// Vue d'un camp (M6-C08) : la carte entière, connue de tous (B-7), et les unités que ce camp connaît, dans l'ordre
/// canonique de leurs identifiants. Aucune unité cachée n'y figure. Immuable ; rendue par
/// <see cref="BattleState.ViewOf"/>.
/// </summary>
public sealed class SideView
{
    internal SideView(Side observer, TacticalMap map, IReadOnlyList<KnownUnit> units)
    {
        Observer = observer;
        Map = map;
        Units = units;
    }

    public Side Observer { get; }

    public TacticalMap Map { get; }

    public IReadOnlyList<KnownUnit> Units { get; }
}
