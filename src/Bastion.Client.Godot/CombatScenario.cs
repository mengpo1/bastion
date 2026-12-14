using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Client;

/// <summary>
/// Scénario de combat jouable de T1 (<c>MEC-0008</c> ; mandat LOT-1W, §17), donnée de test au sens d'A-10.4 : la ferme de
/// la touche 0 (<see cref="ObservationScenario.Map"/>, carte inchangée, abri de P4 compris), une escouade de quatre soldats à
/// l'ouest et des Hostiles postés à l'est. Le moteur valide le scénario et décide de tout. Copie identique, dans l'espace
/// de noms du client, de la donnée des tests de la simulation (<c>Bastion.Simulation.Tests.Battle.CombatScenario</c>).
/// </summary>
/// <remarks>
/// Version initiale du contrat entre la simulation, le client et le scénario : placements provisoires, à affiner par le
/// travail sur le scénario jouable. Paramètres expérimentaux acceptés pour T1 (section 7 de <c>MEC-0008</c>) : soldats
/// Dextérité 3 et Perception 3, Hostiles Dextérité 2 et Perception 3, 30 points de vie, fusil de dotation, chargeur plein
/// et deux chargeurs de réserve pleins.
/// </remarks>
internal static class CombatScenario
{
    /// <summary>Graine de la bataille (M8-C07).</summary>
    public const ulong Seed = 20261214;

    /// <summary>Points de vie maximaux du fantassin (section 7 de <c>MEC-0008</c>).</summary>
    public const int HitPoints = 30;

    /// <summary>Profil « fantassin » de la touche 0, doté du fusil de dotation et de ses points de vie.</summary>
    public static UnitProfile Infantry { get; } =
        ObservationScenario.Profile("fantassin") with { Combat = new CombatProfile(HitPoints, Weapon.ServiceRifle) };

    /// <summary>Profil du civil, sans arme : les Neutres restent inactifs et ne sont pas ciblables.</summary>
    public static UnitProfile Civilian { get; } = ObservationScenario.Profile("civil");

    /// <summary>Unités du scénario.</summary>
    public static BattleUnitSetup[] Units() =>
    [
        Soldier("P1", 1, 1, Direction.E),
        Soldier("P2", 1, 10, Direction.E),
        Soldier("P3", 2, 5, Direction.E),
        Soldier("P4", 1, 7, Direction.E, Posture.Kneeling),
        Hostile("H1", 12, 4, Direction.W),
        Hostile("H2", 13, 1, Direction.S, Posture.Kneeling),
        Hostile("H3", 12, 7, Direction.W),
        Hostile("H4", 14, 10, Direction.W, Posture.Kneeling),
        Civil("N1", 14, 0, Direction.S),
    ];

    /// <summary>Scénario complet : carte de la touche 0, barème initial de MEC-0003, aucune déclaration, réglages de combat.</summary>
    public static BattleScenario Build() =>
        new(
            ObservationScenario.Map(),
            Units(),
            new SideRelations("non décidée", "non décidée", "non décidée"),
            [],
            [],
            MovementRules.Initial,
            new CombatSettings(CombatTables.Experimental, Seed));

    private static BattleUnitSetup Soldier(string id, int column, int row, Direction orientation, Posture posture = Posture.Standing) =>
        Combatant(id, Side.Player, column, row, orientation, posture, dexterity: 3);

    private static BattleUnitSetup Hostile(string id, int column, int row, Direction orientation, Posture posture = Posture.Standing) =>
        Combatant(id, Side.Hostile, column, row, orientation, posture, dexterity: 2);

    private static BattleUnitSetup Combatant(string id, Side side, int column, int row, Direction orientation, Posture posture, int dexterity) =>
        new(
            new UnitId(id),
            side,
            UnitCondition.ConsciousFit,
            posture,
            new GridPosition(column, row),
            orientation,
            Infantry.ShapeOf(posture).Body,
            new UnitResources(60, 60, 100, 20, 60, 100),
            Infantry,
            new Combatant(dexterity, 3, HitPoints, Weapon.ServiceRifle.MagazineCapacity, [Weapon.ServiceRifle.MagazineCapacity, Weapon.ServiceRifle.MagazineCapacity]));

    private static BattleUnitSetup Civil(string id, int column, int row, Direction orientation) =>
        new(
            new UnitId(id),
            Side.Neutral,
            UnitCondition.ConsciousFit,
            Posture.Standing,
            new GridPosition(column, row),
            orientation,
            Civilian.ShapeOf(Posture.Standing).Body,
            new UnitResources(60, 60, 100, 20, 60, 100),
            Civilian);
}
