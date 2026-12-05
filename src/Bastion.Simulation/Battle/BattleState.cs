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
    private readonly HashSet<UnitId> _obstructed;
    private readonly HashSet<UnitId> _maintained;

    /// <summary>État sans connaissance acquise : ni obstruction ni maintien (création, tranches I1 et I2).</summary>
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
        : this(map, relations, units, declarations, movementRules, turn, activeSide, status, suspension, [], [])
    {
    }

    /// <summary>
    /// État complet. <paramref name="obstructions"/> et <paramref name="maintained"/> portent les connaissances acquises
    /// par le Joueur (M6-C12, M6-C14) ; ils sont rangés dans l'ordre canonique.
    /// </summary>
    internal BattleState(
        TacticalMap map,
        SideRelations relations,
        IReadOnlyList<BattleUnit> units,
        IReadOnlyList<DeclaredKnowledge> declarations,
        MovementRules? movementRules,
        int turn,
        Side activeSide,
        BattleStatus status,
        SuspensionReason? suspension,
        IEnumerable<Obstruction> obstructions,
        IEnumerable<UnitId> maintained)
    {
        Map = map;
        MovementRules = movementRules;
        Relations = relations;
        Units = units;
        Declarations = declarations;
        _declarations = declarations.Select(declaration => (declaration.Observer, declaration.Unit)).ToHashSet();
        Obstructions = new ValueList<Obstruction>(obstructions.Distinct().OrderBy(o => o.Revealer).ThenBy(o => o.Unit));
        Maintained = new ValueList<UnitId>(maintained.Distinct().Order());
        _obstructed = Obstructions.Select(obstruction => obstruction.Unit).ToHashSet();
        _maintained = Maintained.ToHashSet();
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
    /// Barème de la marche donné par le scénario, ou <c>null</c> : sans barème, toute demande de zone et tout ordre de
    /// marche sont refusés (<see cref="BattleCommandRefusal.NoMovementRules"/>). Le barème n'impose plus de déclarer
    /// les unités non-Joueur : la garde d'incrément de la tranche I2 est supprimée en I3 (LOT-1S).
    /// </summary>
    internal MovementRules? MovementRules { get; }

    /// <summary>Relations entre les camps, conservées telles que le scénario les donne (QO-14).</summary>
    public SideRelations Relations { get; }

    /// <summary>Unités réelles, cachées comprises, dans l'ordre canonique.</summary>
    internal IReadOnlyList<BattleUnit> Units { get; }

    /// <summary>Connaissances déclarées, rangées par observateur puis par unité.</summary>
    internal IReadOnlyList<DeclaredKnowledge> Declarations { get; }

    /// <summary>
    /// Obstructions actives du Joueur (M6-C12) : paires (révélateur, unité révélée), rangées par révélateur puis par
    /// unité. Une obstruction cesse au premier pas accepté de son révélateur (1P-Q9) ; ni la sélection, ni une fin de
    /// phase, ni un changement de tour ne la modifient.
    /// </summary>
    internal IReadOnlyList<Obstruction> Obstructions { get; }

    /// <summary>
    /// Unités non-Joueur maintenues visibles par contact (M6-C14), dans l'ordre canonique, telles que le dernier pas
    /// d'une unité du Joueur les a évaluées (R4) ; aucune autre commande ne les réévalue.
    /// </summary>
    internal IReadOnlyList<UnitId> Maintained { get; }

    /// <summary>
    /// Vue d'un camp (M6-C08, CT-07) : la carte entière (B-7) ; ses unités, avec leurs ressources ; les unités des
    /// autres camps qu'il connaît, sans leurs ressources ; aucune unité cachée. Le Joueur connaît une unité non-Joueur
    /// par déclaration, obstruction ou contact maintenu (M6-C14) ; les autres camps ne connaissent que leurs
    /// déclarations, puisqu'ils n'apprennent rien des déplacements du Joueur (bloc 9). Chaque unité figure une seule
    /// fois, avec toutes ses sources actives, dans l'ordre de <see cref="KnowledgeBasis"/>. Ordre canonique des
    /// identifiants. Aucune mémoire : une unité sans source n'y figure pas, sans marqueur ni dernière position (S12).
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
                known.Add(Describe(unit, unit.Resources, [KnowledgeBasis.Own]));
                continue;
            }

            var bases = new List<KnowledgeBasis>(3);
            if (_declarations.Contains((observer, unit.Id)))
            {
                bases.Add(KnowledgeBasis.Declared);
            }

            if (observer == Side.Player && _obstructed.Contains(unit.Id))
            {
                bases.Add(KnowledgeBasis.Obstruction);
            }

            if (observer == Side.Player && _maintained.Contains(unit.Id))
            {
                bases.Add(KnowledgeBasis.Contact);
            }

            if (bases.Count > 0)
            {
                known.Add(Describe(unit, null, bases));
            }
        }

        return new SideView(observer, Map, new ValueList<KnownUnit>(known));
    }

    /// <summary>L'unité non-Joueur est-elle visible du Joueur : déclarée, obstruée ou maintenue (M6-C14) ?</summary>
    internal bool IsVisibleToPlayer(BattleUnit unit) =>
        unit.Side == Side.Player
        || _declarations.Contains((Side.Player, unit.Id))
        || _obstructed.Contains(unit.Id)
        || _maintained.Contains(unit.Id);

    /// <summary>
    /// Copie de l'état avec de nouvelles unités et un nouveau déroulement ; le reste, connaissances acquises comprises,
    /// est conservé (M6-C12 (c), M6-C14 : une fin de phase ou un changement de tour ne les modifie pas).
    /// </summary>
    internal BattleState With(IReadOnlyList<BattleUnit> units, int turn, Side activeSide, BattleStatus status, SuspensionReason? suspension) =>
        new(Map, Relations, units, Declarations, MovementRules, turn, activeSide, status, suspension, Obstructions, Maintained);

    /// <summary>Copie de l'état après un pas : nouvelles unités et nouvelles connaissances acquises du Joueur.</summary>
    internal BattleState WithKnowledge(IReadOnlyList<BattleUnit> units, IEnumerable<Obstruction> obstructions, IEnumerable<UnitId> maintained) =>
        new(Map, Relations, units, Declarations, MovementRules, Turn, ActiveSide, Status, Suspension, obstructions, maintained);

    /// <summary>Instantané d'une unité telle qu'un camp la connaît, avec les sources données.</summary>
    internal static KnownUnit Describe(BattleUnit unit, UnitResources? resources, IEnumerable<KnowledgeBasis> bases) =>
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
            new ValueList<KnowledgeBasis>(bases));
}

/// <summary>
/// Obstruction active (M6-C12) : l'unité <paramref name="Unit"/>, cachée au Joueur, a bloqué la première portion bloquée
/// d'un pas refusé de son unité <paramref name="Revealer"/>. Donnée interne de l'état ; le Joueur n'en voit que la
/// source <see cref="KnowledgeBasis.Obstruction"/>.
/// </summary>
internal readonly record struct Obstruction(UnitId Revealer, UnitId Unit);
