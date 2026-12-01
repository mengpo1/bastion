using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Statut d'une bataille. Les phases Hostile et Neutre n'ont pas de statut propre : leurs contrôleurs provisoires
/// sont sans action (QO-12) et elles sont traitées dans la commande qui les ouvre ; aucune commande humaine ne peut
/// donc viser une phase automatique (TJ-24).
/// </summary>
public enum BattleStatus
{
    /// <summary>Bataille créée, au tour 1, phase Joueur, avant la première entrée de phase (M6-C02).</summary>
    Created,

    /// <summary>Phase Joueur ouverte : elle attend une commande explicite du Joueur (M6-C04).</summary>
    AwaitingPlayer,

    /// <summary>
    /// Bataille suspendue à la clôture d'un cycle (M6-C06), sans reprise ni issue. Le Joueur ne reçoit que le message
    /// <see cref="BattleRules.SuspendedMessage"/>, quel que soit le motif interne (1Q-A10.3).
    /// </summary>
    Suspended,
}

/// <summary>
/// Motif interne d'une suspension (M6-C06, 1Q-A10.3). Il reste interne au moteur : aucun membre public, aucune vue,
/// aucun événement visible ni aucun message ne permet de distinguer les deux motifs (INV-8).
/// </summary>
internal enum SuspensionReason
{
    /// <summary>A-10.3, nom technique « aucun camp apte » : aucun camp n'a d'unité apte. Prioritaire.</summary>
    NoSideFit,

    /// <summary>
    /// B-3, nom technique « joueur sans unité apte, contrôleurs inactifs » (1P-Q5, option B) : le Joueur n'a aucune
    /// unité apte, un autre camp en a au moins une, et les contrôleurs Hostile et Neutre sont sans action.
    /// </summary>
    PlayerWithoutFitUnit,
}

/// <summary>Unité dans l'état de bataille : données du scénario et ressources courantes. Immuable.</summary>
internal sealed record BattleUnit(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    UnitBody Body,
    UnitResources Resources)
{
    internal static BattleUnit From(BattleUnitSetup setup) =>
        new(setup.Id, setup.Side, setup.Condition, setup.Posture, setup.Position, setup.Orientation, setup.Body, setup.Resources);
}

/// <summary>
/// État d'une bataille de MEC-0006, distinct de <c>TurnState</c> (QO-15, M6-I02). Immuable : chaque commande rend un
/// nouvel état, et un refus rend l'état d'entrée lui-même (M6-I06). Se crée par <see cref="BattleRules.Create"/>.
/// Les unités sont rangées dans l'ordre canonique de leurs identifiants (QO-13). L'état réel n'est lu publiquement
/// que par projection : <see cref="ViewOf"/> rend la vue d'un camp.
/// </summary>
public sealed class BattleState
{
    private readonly HashSet<(Side Observer, UnitId Unit)> _declarations;

    internal BattleState(
        TacticalMap map,
        SideRelations relations,
        IReadOnlyList<BattleUnit> units,
        IReadOnlyList<DeclaredKnowledge> declarations,
        MovementRules? movementRules,
        int turn,
        Side activeSide,
        BattleStatus status,
        SuspensionReason? suspension)
    {
        Map = map;
        MovementRules = movementRules;
        Relations = relations;
        Units = units;
        Declarations = declarations;
        _declarations = declarations.Select(declaration => (declaration.Observer, declaration.Unit)).ToHashSet();
        Turn = turn;
        ActiveSide = activeSide;
        Status = status;
        Suspension = suspension;
    }

    /// <summary>
    /// Numéro du tour courant ; le premier porte le numéro 1. Il n'augmente qu'au retour effectif en phase Joueur
    /// (QO-02) ; après une suspension, c'est celui du cycle achevé (B-6).
    /// </summary>
    public int Turn { get; }

    /// <summary>
    /// Camp de la dernière phase ouverte : Joueur à la création et en attente du Joueur ; Neutre après une suspension,
    /// prononcée à la clôture du cycle, après la phase Neutre.
    /// </summary>
    public Side ActiveSide { get; }

    public BattleStatus Status { get; }

    /// <summary>Motif interne de la suspension, ou <c>null</c> ; aucun membre public ne l'expose (1Q-A10.3).</summary>
    internal SuspensionReason? Suspension { get; }

    /// <summary>Carte, entièrement connue de tous les camps (B-7).</summary>
    public TacticalMap Map { get; }

    /// <summary>
    /// Barème de la marche donné par le scénario, ou <c>null</c> : sans barème, tout ordre de marche est refusé (garde
    /// d'incrément de la tranche I2).
    /// </summary>
    internal MovementRules? MovementRules { get; }

    /// <summary>Relations entre les camps, conservées telles que le scénario les donne (QO-14).</summary>
    public SideRelations Relations { get; }

    /// <summary>Unités réelles, cachées comprises, dans l'ordre canonique.</summary>
    internal IReadOnlyList<BattleUnit> Units { get; }

    /// <summary>Connaissances déclarées, rangées par observateur puis par unité.</summary>
    internal IReadOnlyList<DeclaredKnowledge> Declarations { get; }

    /// <summary>
    /// Vue d'un camp (M6-C08, CT-07) : la carte entière (B-7) ; ses unités, avec leurs ressources ; les unités des
    /// autres camps qu'il a déclarées connues, sans leurs ressources ; aucune unité cachée. Chaque unité porte la source
    /// de sa connaissance. Ordre canonique des identifiants.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Camp hors de l'énumération.</exception>
    public SideView ViewOf(Side observer)
    {
        if (!Enum.IsDefined(observer))
        {
            throw new ArgumentOutOfRangeException(nameof(observer), observer, "Camp inconnu.");
        }

        var known = new List<KnownUnit>();
        foreach (BattleUnit unit in Units)
        {
            if (unit.Side == observer)
            {
                known.Add(Describe(unit, unit.Resources, KnowledgeBasis.Own));
            }
            else if (_declarations.Contains((observer, unit.Id)))
            {
                known.Add(Describe(unit, null, KnowledgeBasis.Declared));
            }
        }

        return new SideView(observer, Map, new ValueList<KnownUnit>(known));
    }

    /// <summary>Copie de l'état avec de nouvelles unités et un nouveau déroulement ; le reste est conservé.</summary>
    internal BattleState With(IReadOnlyList<BattleUnit> units, int turn, Side activeSide, BattleStatus status, SuspensionReason? suspension) =>
        new(Map, Relations, units, Declarations, MovementRules, turn, activeSide, status, suspension);

    private static KnownUnit Describe(BattleUnit unit, UnitResources? resources, KnowledgeBasis basis) =>
        new(
            unit.Id,
            unit.Side,
            unit.Condition,
            unit.Posture,
            unit.Position,
            unit.Orientation,
            unit.Body.WidthMm,
            unit.Body.DepthMm,
            unit.Body.HeightMm,
            resources,
            new ValueList<KnowledgeBasis>([basis]));
}
