using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Source de la connaissance d'une unité dans la vue d'un camp (addendum du LOT-1P, points 2, 4 et 7 ; M6-C14). Les
/// sources de détection physique (obstruction, contact maintenu, rencontre) ne concernent que la vue du Joueur ; elles
/// ne constituent pas le système de perception de Bastion, que de futures sources pourront compléter (mandat LOT-1S,
/// §10). L'ordre des valeurs est celui dans lequel une vue liste les sources d'une unité.
/// </summary>
public enum KnowledgeBasis
{
    /// <summary>Unité du camp observateur.</summary>
    Own,

    /// <summary>Unité d'un autre camp, déclarée connue par le scénario (A-10.4, 1P-Q6 a et b).</summary>
    Declared,

    /// <summary>
    /// Obstruction (M6-C12) : l'unité a bloqué la première portion bloquée d'un pas refusé d'une unité du Joueur ; la
    /// source dure jusqu'au premier pas accepté de cette unité (1P-Q9), à travers sélections, phases et tours.
    /// </summary>
    Obstruction,

    /// <summary>
    /// Contact maintenu (M6-C14, PA-α étendue par 1P-Q11) : une unité du Joueur touche l'unité, ou, pour un corps, le
    /// touche ou le recouvre. Cette source maintient une unité déjà visible ou rencontrée ; elle n'en révèle aucune.
    /// </summary>
    Contact,

    /// <summary>
    /// Rencontre (M6-C13) : source transitoire d'un pas accepté. Elle n'apparaît que dans la restitution de ce pas
    /// (<see cref="WalkStepReport.Encountered"/>), jamais dans une vue rendue par <see cref="BattleState.ViewOf"/>.
    /// </summary>
    Encounter,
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
/// canonique de leurs identifiants. Aucune unité cachée n'y figure ; pour le Joueur, les unités révélées y figurent
/// tant qu'une source les maintient (M6-C14). Immuable ; rendue par <see cref="BattleState.ViewOf"/>.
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
