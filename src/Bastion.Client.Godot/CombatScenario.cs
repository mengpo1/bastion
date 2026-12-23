using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Client;

/// <summary>
/// Scénario de combat jouable de T1 (<c>MEC-0008</c> ; mandat LOT-1W, §17), donnée de test au sens d'A-10.4 : la ferme de
/// la touche 0 (<see cref="ObservationScenario.Map"/>, carte inchangée, abri de P4 compris), une escouade de quatre soldats à
/// l'ouest et quatre Hostiles postés à l'est (immobiles en T1), plus un civil. Le moteur valide le scénario et décide de
/// tout. Copie identique, dans l'espace de noms du client, de la donnée des tests de la simulation
/// (<c>Bastion.Simulation.Tests.Battle.CombatScenario</c>).
/// </summary>
/// <remarks>
/// <para>
/// Paramètres expérimentaux acceptés pour T1 (section 7 de <c>MEC-0008</c>), seuls utilisés : soldats Dextérité 3 et
/// Perception 3, Hostiles Dextérité 2 et Perception 3, 30 points de vie, fusil de dotation, chargeur plein et deux chargeurs de
/// réserve pleins, ressources du fantassin de la touche 0 (60 TU). Les placements, postures, orientations, le nombre d'unités,
/// le civil et la graine sont des choix de scénario, ajustables sans toucher aux règles.
/// </para>
/// <code>
///        0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
///    0   .  .  .  .  .  .  .  .  .  .  .  .  .  .  . N1     potager (lignes 0-1, colonnes 12-15)
///    1   . P1  .  .  .  .  .  .  .  .  .  .  .  .  .  .
///    2   .  .  .  .  .  .  #  #  #  .  .  .  m  m  m  m     m : muret du potager, 1 000 mm
///    3   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .     # : ferme, blocs pleins de 3 000 mm
///    4   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .
///    5   .  . P3  .  .  .  #  #  #  .  .  .  .  . H1  .     H1 face au nord
///    6   .  .  .  .  .  .  .  .  .  . c H4  .  .  .  .     c : caisse, 1 300 mm ; H4 face à l'ouest, collé à la caisse
///    7   . P4  c  .  .  .  .  .  .  .  .  . H3  .  .  .     cour de la ferme ; P4 agenouillé derrière sa caisse (abri de la touche 0)
///    8   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
///                 =  =  =  =  =  =  =  =  =  =              = : mur de clôture (arêtes sud de (3..12, 8))
///    9   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .     chemin (lignes 9-11)
///   10   . P2  .  .  .  .  .  .  .  .  .  .  .  .  . H2
///   11   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
/// </code>
/// <para>
/// Soldats : P1 (1,1), P2 (1,10) et P3 (2,5) debout face à l'est, P4 (1,7) agenouillé face à l'est. Hostiles, debout :
/// H1 (14,5) face au nord, H2 (15,10) face à l'ouest, H3 (12,7) face à l'ouest, H4 (11,6) face à l'ouest. Civil N1 (15,0), Neutre,
/// inactif et non ciblable.
/// </para>
/// <para>
/// Situations proposées, toutes certifiées par <c>CombatScenarioTests</c> :
/// </para>
/// <list type="bullet">
/// <item>Échange à découvert : P3 et H3 se voient dès le départ à 10 cases. Le Joueur joue le premier ; H3 riposte (T4a,
/// M8-C18) aux tirs de P3, puis tire pendant sa phase sur tout soldat resté à découvert devant lui. H4, derrière la caisse de
/// la cour, ne voit pas P3 (la ferme est entre eux).</item>
/// <item>Choix instantané ou visé, rechargement : quatre instantanés épuisent les 60 TU, deux visés en laissent 12, juste de
/// quoi recharger ; le chargeur partiel retourne en réserve.</item>
/// <item>Sortie d'un couvert pour tirer, repli : P4 se lève derrière sa caisse (4 TU), tire, se rabaisse (4 TU) et n'est plus
/// exposé ; H3 et H4, qui le voient debout, ripostent (T4a). H4, collé à la caisse de la cour, est une cible difficile (la
/// caisse le cache jusqu'à la poitrine à P4). P2 avance de deux cases sur le chemin, tire sur H2 à 12 cases et recule hors de
/// vue : la révélation par le tir expire à son premier pas.</item>
/// <item>Muret à genou et progression couchée : tous les Hostiles sont au sud du muret du potager. Un soldat qui longe la
/// ferme par le nord gagne l'abri du muret, sous la riposte de H1 dès qu'il l'a repéré (T4a) ; agenouillé il y est quatre
/// fois moins exposé qu'à découvert, couché il ne l'est plus du tout et peut ramper le long du muret, hors de vue de tous les
/// Hostiles, sortir à genou pour tirer, sous la riposte de H1 (T4a), puis se recoucher.</item>
/// <item>Perte d'un soldat, élimination des Hostiles : H3 et H1 tuent un soldat laissé à découvert en deux tirs heureux (18 de
/// dégâts à 150 %) ; les quatre Hostiles s'éliminent en trois tours.</item>
/// </list>
/// <para>
/// Au départ, le Joueur ne connaît que H3 (vu par P3) ; il ne connaît ni les autres Hostiles ni le civil. Les Hostiles voient P3.
/// </para>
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
        Hostile("H1", 14, 5, Direction.N),
        Hostile("H2", 15, 10, Direction.W),
        Hostile("H3", 12, 7, Direction.W),
        Hostile("H4", 11, 6, Direction.W),
        Civil("N1", 15, 0, Direction.S),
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
