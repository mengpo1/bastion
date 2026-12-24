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

    /// <summary>
    /// Bataille de combat terminée par son issue (<c>MEC-0008</c>, M8-C13 : <see cref="BattleState.Outcome"/>) : aucune
    /// commande n'est plus acceptée. N'existe que dans un scénario de combat.
    /// </summary>
    Ended,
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

/// <summary>
/// Unité dans l'état de bataille : données du scénario, ressources courantes, profil éventuel de son type (MEC-0007) et état
/// de penché (<c>MEC-0010</c>, M10-C01). <paramref name="Body"/> reste le volume de la posture ; le volume réel, penché
/// compris, est celui de <see cref="BodyGeometry"/>. Immuable.
/// </summary>
internal sealed record BattleUnit(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    UnitBody Body,
    UnitResources Resources,
    UnitProfile? Profile = null,
    Combatant? Combat = null,
    Lean Lean = Lean.None)
{
    internal static BattleUnit From(BattleUnitSetup setup) =>
        new(setup.Id, setup.Side, setup.Condition, setup.Posture, setup.Position, setup.Orientation, setup.Body, setup.Resources, setup.Profile,
            setup.Combat?.Normalized(), setup.Lean);
}

/// <summary>
/// État d'une bataille de MEC-0006 et MEC-0007, distinct de <c>TurnState</c> (QO-15, M6-I02). Immuable : chaque commande
/// rend un nouvel état, et un refus rend l'état d'entrée lui-même (M6-I06). Se crée par <see cref="BattleRules.Create"/>.
/// Les unités sont rangées dans l'ordre canonique de leurs identifiants (QO-13). L'état réel n'est lu publiquement
/// que par projection : <see cref="ViewOf"/> rend la vue d'un camp.
/// </summary>
public sealed class BattleState
{
    private readonly HashSet<(Side Observer, UnitId Unit)> _declarations;
    private readonly HashSet<(Side Observer, UnitId Unit)> _obstructed;

    /// <summary>
    /// État sans obstruction, dont la perception est calculée en entier (création, M7-C09 : la vue et le contact au repos
    /// sont évalués dès la création).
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
        CombatState? combat = null)
        : this(map, relations, units, declarations, movementRules, turn, activeSide, status, suspension, [], Perception.Compute(map, units), combat)
    {
    }

    /// <summary>
    /// État complet. <paramref name="obstructions"/> porte les obstructions actives (M6-C12), rangées dans l'ordre
    /// canonique ; <paramref name="perception"/> est la perception de l'état physique de <paramref name="units"/>, que
    /// l'appelant a calculée ou conservée (M7-C09).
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
        Perception perception,
        CombatState? combat = null)
    {
        Map = map;
        Combat = combat;
        MovementRules = movementRules;
        Relations = relations;
        Units = units;
        Declarations = declarations;
        _declarations = declarations.Select(declaration => (declaration.Observer, declaration.Unit)).ToHashSet();
        Obstructions = new ValueList<Obstruction>(obstructions.Distinct().OrderBy(o => o.Revealer).ThenBy(o => o.Unit));
        Dictionary<UnitId, Side> sides = units.ToDictionary(unit => unit.Id, unit => unit.Side);
        _obstructed = Obstructions.Select(obstruction => (sides[obstruction.Revealer], obstruction.Unit)).ToHashSet();
        Perception = perception;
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

    /// <summary>
    /// Vrai pour une bataille de combat (<c>MEC-0008</c>), créée d'un scénario qui porte des réglages de combat
    /// (<see cref="BattleScenario.Combat"/>) ; les autres batailles conservent leurs comportements (M8-I01).
    /// </summary>
    public bool IsCombat => Combat is not null;

    /// <summary>Issue d'une bataille de combat terminée (M8-C13), ou <c>null</c>.</summary>
    public BattleOutcome? Outcome => Combat?.Outcome;

    /// <summary>État propre au combat (tirages, révélations des tireurs, issue), ou <c>null</c> hors scénario de combat.</summary>
    internal CombatState? Combat { get; }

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
    /// Obstructions actives (M6-C12, M7-C03, M7-C04) : paires (révélateur, unité révélée), rangées par révélateur puis par
    /// unité ; elles renseignent le camp du révélateur. Une obstruction cesse au premier pas de marche accepté de son
    /// révélateur (1P-Q9) ; ni la sélection, ni une fin de phase, ni un changement de tour, ni une rotation ou un
    /// changement de posture ne la modifient.
    /// </summary>
    internal IReadOnlyList<Obstruction> Obstructions { get; }

    /// <summary>
    /// Vue et contact au repos de tous les camps (M7-C06, M7-C07), pour l'état physique des unités ; elle remplace le
    /// contact maintenu de la tranche I3. Calculée à la création, recalculée après chaque changement physique, conservée
    /// telle quelle par les transitions de phase (M7-C09).
    /// </summary>
    internal Perception Perception { get; }

    /// <summary>
    /// Vue d'un camp (M6-C08, CT-07, M7-C09) : la carte entière (B-7) ; ses unités, avec leurs ressources et le profil de
    /// leur type ; les unités des autres camps qu'il connaît, sans leurs ressources ni leur profil ; aucune unité cachée.
    /// Un camp connaît une unité d'un autre camp par déclaration, par obstruction (camp du révélateur), par contact au
    /// repos d'une de ses unités conscientes ou par la vue d'une de ses unités conscientes ; les mêmes règles valent pour
    /// les trois camps. Chaque unité figure une seule fois, avec toutes ses sources actives (la mémoire seulement si la vue ne la fait plus connaître), dans l'ordre de
    /// <see cref="KnowledgeBasis"/>. Ordre canonique des identifiants. Une unité sans source n'y figure pas, sans marqueur
    /// ni dernière position (S12) ; dans une bataille de combat, la mémoire de phase est une source, et l'unité qu'elle seule
    /// fait connaître est décrite dans son état mémorisé (M8-C16).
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
                known.Add(Describe(unit, unit.Resources, [KnowledgeBasis.Own], unit.Profile, unit.Combat));
                continue;
            }

            List<KnowledgeBasis> bases = BasesOf(observer, unit);
            if (bases.Count > 0)
            {
                known.Add(Describe(AsKnownTo(observer, unit)!, null, bases));
            }
        }

        return new SideView(observer, Map, new ValueList<KnownUnit>(known));
    }

    /// <summary>Le camp connaît-il l'unité d'un autre camp par au moins une source active (M7-C09) ?</summary>
    internal bool IsKnownTo(Side observer, BattleUnit unit) =>
        IsPresentlyKnownTo(observer, unit) || Combat?.MemoryOf(observer, unit.Id) is not null;

    /// <summary>
    /// L'unité telle que le camp la connaît, ou <c>null</c> s'il ne la connaît pas : son état réel si une source autre que
    /// la mémoire est active, sinon son état mémorisé (M8-C16, M8-I06). Tout calcul fait pour un camp sur une unité d'un
    /// autre camp part de cette description.
    /// </summary>
    internal BattleUnit? AsKnownTo(Side observer, BattleUnit unit) =>
        IsPresentlyKnownTo(observer, unit) ? unit : Combat?.MemoryOf(observer, unit.Id)?.Recall(unit);

    /// <summary>Le camp connaît-il l'unité par une source active autre que la mémoire de phase ?</summary>
    private bool IsPresentlyKnownTo(Side observer, BattleUnit unit) =>
        unit.Side == observer
        || _declarations.Contains((observer, unit.Id))
        || _obstructed.Contains((observer, unit.Id))
        || Perception.Touches(observer, unit.Id)
        || Perception.Sees(observer, unit.Id)
        || (Combat?.IsRevealed(observer, unit.Id) ?? false);

    /// <summary>L'unité est-elle connue du Joueur : unité du Joueur, ou unité connue par une source active ?</summary>
    internal bool IsVisibleToPlayer(BattleUnit unit) => IsKnownTo(Side.Player, unit);

    /// <summary>
    /// Copie de l'état avec de nouvelles unités et un nouveau déroulement ; le reste, obstructions et perception comprises,
    /// est conservé (M6-C12 (c) ; M7-C09 : une fin de phase ou un changement de tour ne réévalue rien). Réservée aux
    /// transitions de phase, qui ne changent que les ressources : l'état physique des unités doit rester celui de cet état.
    /// Dans une bataille de combat, le camp dont la phase s'ouvre met en mémoire les ennemis qu'il voit déjà (M8-C16).
    /// </summary>
    internal BattleState With(IReadOnlyList<BattleUnit> units, int turn, Side activeSide, BattleStatus status, SuspensionReason? suspension) =>
        new(Map, Relations, units, Declarations, MovementRules, turn, activeSide, status, suspension, Obstructions, Perception,
            Combat?.Remember(activeSide, units, Perception));

    /// <summary>
    /// Copie de l'état après un événement physique (pas, rotation, posture, refusé ou accepté) : nouvelles unités, nouvelles
    /// obstructions et perception correspondante. Dans une bataille de combat, la mémoire de phase du camp actif suit cette
    /// perception (M8-C16) : tout ce que ce camp voit à un instant de sa phase passe par ici ou par <see cref="With"/>.
    /// </summary>
    internal BattleState WithKnowledge(IReadOnlyList<BattleUnit> units, IEnumerable<Obstruction> obstructions, Perception perception) =>
        new(Map, Relations, units, Declarations, MovementRules, Turn, ActiveSide, Status, Suspension, obstructions, perception,
            Combat?.Remember(ActiveSide, units, perception));

    /// <summary>Copie de l'état avec un nouvel état de combat ; le reste est conservé. Réservée aux batailles de combat.</summary>
    internal BattleState WithCombat(CombatState combat) =>
        new(Map, Relations, Units, Declarations, MovementRules, Turn, ActiveSide, Status, Suspension, Obstructions, Perception, combat);

    /// <summary>
    /// Bataille de combat terminée par son issue (M8-C13) : statut <see cref="BattleStatus.Ended"/>, issue enregistrée ;
    /// le reste est conservé.
    /// </summary>
    internal BattleState Ended(BattleOutcome outcome) =>
        new(Map, Relations, Units, Declarations, MovementRules, Turn, ActiveSide, BattleStatus.Ended, Suspension, Obstructions, Perception,
            Combat! with { Outcome = outcome });

    /// <summary>
    /// Expirations liées à un changement effectif de l'unité <paramref name="unit"/> dans une bataille de combat ; sans effet
    /// hors combat (M8-I01). Toute connaissance déclarée de cette unité, quel que soit le camp qui la détient, expire
    /// (M8-C14 : pas exécuté et accepté, rotation exécutée, changement de posture exécuté, mort) ; une déclaration expirée ne
    /// renaît pas. Si <paramref name="stepped"/> (pas exécuté et accepté) ou <paramref name="died"/>, ses révélations de
    /// tireur cessent aussi (M8-C09, événements 1 et 2). Aucune autre source n'est touchée.
    /// </summary>
    internal BattleState AfterEffectiveChange(UnitId unit, bool stepped = false, bool died = false)
    {
        if (Combat is not CombatState combat)
        {
            return this;
        }

        IReadOnlyList<DeclaredKnowledge> declarations = Declarations.Any(declaration => declaration.Unit == unit)
            ? new ValueList<DeclaredKnowledge>(Declarations.Where(declaration => declaration.Unit != unit))
            : Declarations;
        CombatState next = stepped || died ? combat.EndRevealsOf(unit) : combat;
        return ReferenceEquals(declarations, Declarations) && ReferenceEquals(next, combat)
            ? this
            : new(Map, Relations, Units, declarations, MovementRules, Turn, ActiveSide, Status, Suspension, Obstructions, Perception, next);
    }

    /// <summary>
    /// Unités que le camp <paramref name="observer"/> voyait dans l'état <paramref name="before"/> et qu'il ne connaît plus ici
    /// que par la mémoire (M8-C16, T1B-02-B), dans l'ordre canonique. Ne lit que les sources du camp ; vide hors combat.
    /// </summary>
    internal IReadOnlyList<UnitId> LostToMemory(BattleState before, Side observer) =>
        Combat is null
            ? []
            : ViewOf(observer).Units
                .Where(known => known.KnownFromMemoryOnly && before.Perception.Sees(observer, known.Id))
                .Select(known => known.Id)
                .ToList();

    /// <summary>Phrase de <see cref="LostToMemory"/>, sans point final : « H1 perdu de vue — mémorisé ».</summary>
    internal static string LostToMemoryText(IReadOnlyList<UnitId> units) =>
        $"{string.Join(", ", units)} {(units.Count > 1 ? "perdus de vue — mémorisés" : "perdu de vue — mémorisé")}";

    /// <summary>Instantané d'une unité telle qu'un camp la connaît, avec les sources données et, pour son camp, son profil.</summary>
    internal static KnownUnit Describe(
        BattleUnit unit, UnitResources? resources, IEnumerable<KnowledgeBasis> bases, UnitProfile? profile = null, Combatant? combat = null) =>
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
            new ValueList<KnowledgeBasis>(bases),
            profile,
            unit.Body.ForwardOffsetMm,
            combat)
        {
            Lean = unit.Lean,
            UpperBody = BodyGeometry.UpperOf(unit),
        };

    /// <summary>Sources actives de la connaissance d'une unité d'un autre camp, dans l'ordre de <see cref="KnowledgeBasis"/>.</summary>
    private List<KnowledgeBasis> BasesOf(Side observer, BattleUnit unit)
    {
        var bases = new List<KnowledgeBasis>(4);
        if (_declarations.Contains((observer, unit.Id)))
        {
            bases.Add(KnowledgeBasis.Declared);
        }

        if (_obstructed.Contains((observer, unit.Id)))
        {
            bases.Add(KnowledgeBasis.Obstruction);
        }

        if (Perception.Touches(observer, unit.Id))
        {
            bases.Add(KnowledgeBasis.Contact);
        }

        if (Perception.Sees(observer, unit.Id))
        {
            bases.Add(KnowledgeBasis.Sight);
        }

        if (Combat?.IsRevealed(observer, unit.Id) ?? false)
        {
            bases.Add(KnowledgeBasis.Shot);
        }

        // Une unité vue est mémorisée au même instant : la mémoire n'est citée que quand la vue ne la fait plus connaître.
        if (!Perception.Sees(observer, unit.Id) && Combat?.MemoryOf(observer, unit.Id) is not null)
        {
            bases.Add(KnowledgeBasis.Memory);
        }

        return bases;
    }
}

/// <summary>
/// Obstruction active (M6-C12) : l'unité <paramref name="Unit"/>, cachée au Joueur, a bloqué la première portion bloquée
/// d'un pas refusé de son unité <paramref name="Revealer"/>, ou un changement de posture ou une rotation de celle-ci
/// (MEC-0007, M7-C03, M7-C04). Elle dure jusqu'au premier pas de marche accepté du révélateur (1P-Q9). Donnée interne de
/// l'état ; le camp du révélateur n'en voit que la source <see cref="KnowledgeBasis.Obstruction"/>.
/// </summary>
internal readonly record struct Obstruction(UnitId Revealer, UnitId Unit);
