using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Codes des erreurs de création (M6-C01, A-10.6). L'ordre des valeurs est celui du tri canonique des erreurs.
/// </summary>
public enum BattleSetupErrorCode
{
    /// <summary>Identifiant vide ou blanc.</summary>
    EmptyUnitId,

    /// <summary>Deux unités ou plus ont le même identifiant (comparaison ordinale).</summary>
    DuplicateUnitId,

    /// <summary>Camp hors de l'énumération, pour une unité ou un observateur déclaré.</summary>
    UnknownSide,

    /// <summary>État tactique hors de l'énumération.</summary>
    UnknownCondition,

    /// <summary>Posture hors de l'énumération.</summary>
    UnknownPosture,

    /// <summary>Orientation hors des huit directions.</summary>
    UnknownOrientation,

    /// <summary>Plafond nul ou négatif, ou récupération négative (MEC-0004 §3.2).</summary>
    InvalidResourceParameter,

    /// <summary>Solde négatif ou supérieur à son plafond, sans écrêtage (MEC-0004 §3.2).</summary>
    ResourceOutOfBounds,

    /// <summary>Case hors de la carte.</summary>
    PositionOutsideMap,

    /// <summary>Case infranchissable.</summary>
    PositionOnImpassableCell,

    /// <summary>L'emprise au repos chevauche un mur, une case infranchissable ou un bord de la carte.</summary>
    FootprintOverlapsFixedObstacle,

    /// <summary>Deux unités conscientes, aptes ou inaptes, se chevauchent intérieurement (L878, A-5, B-5).</summary>
    ConsciousUnitsOverlap,

    /// <summary>Une case ou un mur est déclaré inconnu d'un camp (B-7).</summary>
    UnknownFixedTerrain,

    /// <summary>Une déclaration vise une unité inexistante.</summary>
    DeclarationUnknownUnit,

    /// <summary>Une déclaration vise une unité du camp observateur.</summary>
    DeclarationOwnSide,

    /// <summary>Une déclaration est répétée.</summary>
    DuplicateDeclaration,

    /// <summary>Un libellé de relation est vide (QO-14).</summary>
    InvalidRelations,
}

/// <summary>Erreur de création : code, message en français et identifiants des unités en cause, dans l'ordre canonique.</summary>
public sealed record BattleSetupError(BattleSetupErrorCode Code, string Message, IReadOnlyList<UnitId> Units);

/// <summary>
/// Résultat de <see cref="BattleRules.Create"/> : l'état créé et aucune erreur, ou aucun état et la liste complète
/// des erreurs, triées par code, puis par identifiants, puis par message (A-10.6, CT-02).
/// </summary>
public sealed record BattleCreation(BattleState? State, IReadOnlyList<BattleSetupError> Errors)
{
    public bool Succeeded => State is not null;
}

/// <summary>Refus typé d'une commande (CT-04). Un refus ne modifie rien (M6-I06).</summary>
public enum BattleCommandRefusal
{
    None,

    /// <summary>La bataille est créée, mais sa première phase n'est pas ouverte.</summary>
    NotStarted,

    /// <summary>La première entrée de phase a déjà eu lieu.</summary>
    AlreadyStarted,

    /// <summary>La bataille est suspendue (M6-C06) ; elle n'a pas de reprise.</summary>
    Suspended,

    /// <summary>Unité inexistante, ou unité d'un autre camp que le camp ne connaît pas (M6-C16).</summary>
    UnknownUnit,

    /// <summary>Unité connue d'un autre camp.</summary>
    NotOwnUnit,

    /// <summary>Unité du Joueur consciente inapte, inconsciente ou morte (A-2).</summary>
    UnitNotFit,

    /// <summary>
    /// Ordre de marche d'une unité apte agenouillée ou couchée : « posture non debout » (B-8). Aucun redressement
    /// automatique (1Q-T1) ; aucun débit, aucune modification de l'état.
    /// </summary>
    NotStanding,

    /// <summary>Destination hors de la zone atteignable : l'ordre est refusé sans aucun pas (Z1).</summary>
    DestinationOutsideZone,

    /// <summary>
    /// Zone ou ordre de marche dans une bataille créée sans barème de marche, comme les scénarios de la tranche I1. Ce
    /// motif technique ne dépend que de l'absence de barème : il est contrôlé avant tout autre.
    /// </summary>
    NoMovementRules,
}

/// <summary>Nature d'un événement de phase.</summary>
public enum PhaseEventKind
{
    /// <summary>Entrée dans la phase du camp : il devient actif (A-10.2).</summary>
    PhaseEntered,

    /// <summary>Récupération d'une unité consciente du camp, plafonnée (MEC-0004 §3.1), avec ses soldes avant et après.</summary>
    Recovered,

    /// <summary>Phase passée automatiquement, et comptée, faute d'unité apte (QO-09).</summary>
    PhasePassedWithoutFitUnit,

    /// <summary>Phase terminée par son contrôleur provisoire, sans action (QO-12).</summary>
    ControllerEndedPhase,

    /// <summary>Le tour augmente : retour effectif en phase Joueur (QO-02).</summary>
    TurnStarted,

    /// <summary>
    /// Bataille suspendue à la clôture du cycle. L'événement ne porte aucun motif (1Q-A10.3) ; son message est
    /// <see cref="BattleRules.SuspendedMessage"/>.
    /// </summary>
    Suspended,

    /// <summary>
    /// Fin de phase sans motif : fin de la phase Joueur sur commande explicite (M6-C04) ; pour un observateur, fin de la
    /// phase d'un autre camp, dont le motif n'est pas montré (M6-C16).
    /// </summary>
    PhaseEnded,
}

/// <summary>
/// Événement de phase. <paramref name="Unit"/> et les soldes ne servent qu'à <see cref="PhaseEventKind.Recovered"/> ;
/// ils valent <c>null</c> et 0 ailleurs. Aucun événement ne porte de motif de suspension (1Q-A10.3).
/// </summary>
public sealed record PhaseEvent(
    PhaseEventKind Kind,
    int Turn,
    Side Side,
    UnitId? Unit,
    int TuBefore,
    int TuAfter,
    int EnergyBefore,
    int EnergyAfter)
{
    /// <summary>Compte rendu de l'événement, en français, pour le journal.</summary>
    public string Message => Kind switch
    {
        PhaseEventKind.PhaseEntered => $"Tour {Turn} — phase {BattleRules.Label(Side)} : début.",
        PhaseEventKind.Recovered =>
            $"Tour {Turn} — {Unit} récupère : TU {TuBefore} → {TuAfter}, énergie {EnergyBefore} → {EnergyAfter}.",
        PhaseEventKind.PhasePassedWithoutFitUnit =>
            $"Tour {Turn} — phase {BattleRules.Label(Side)} passée automatiquement : aucune unité apte.",
        PhaseEventKind.ControllerEndedPhase =>
            $"Tour {Turn} — phase {BattleRules.Label(Side)} terminée par son contrôleur, sans action.",
        PhaseEventKind.TurnStarted => $"Début du tour {Turn}.",
        PhaseEventKind.Suspended => BattleRules.SuspendedMessage,
        PhaseEventKind.PhaseEnded => $"Tour {Turn} — phase {BattleRules.Label(Side)} : fin.",
        _ => throw new InvalidOperationException($"Événement inconnu : {Kind}."),
    };
}

/// <summary>
/// Résultat d'une commande de phase (<see cref="BattleRules.Begin"/>, <see cref="BattleRules.EndPlayerPhase"/>) : le
/// nouvel état, ou l'état d'entrée lui-même en cas de refus, et les événements produits, sans événement en cas de
/// refus. Les événements complets restent internes : un camp n'en reçoit que la projection
/// <see cref="EventsVisibleTo"/>.
/// </summary>
public sealed class BattleProgress
{
    internal BattleProgress(BattleState state, IReadOnlyList<PhaseEvent> events, BattleCommandRefusal refusal)
    {
        State = state;
        Events = events;
        Refusal = refusal;
    }

    public BattleState State { get; }

    /// <summary>
    /// Événements réels, dans leur ordre, y compris ceux des unités cachées. Internes : ils permettraient de
    /// distinguer les motifs de suspension (1Q-A10.3, INV-8).
    /// </summary>
    internal IReadOnlyList<PhaseEvent> Events { get; }

    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>Compte rendu de la commande, en français.</summary>
    public string Message => !Accepted ? BattleRules.RefusalMessage(Refusal)
        : State.Status == BattleStatus.Suspended ? BattleRules.SuspendedMessage
        : $"Tour {State.Turn} — phase {BattleRules.Label(State.ActiveSide)} : en attente des ordres.";

    /// <summary>
    /// Événements visibles d'un camp (M6-C16, CT-07) : ceux de ses propres phases, avec le détail de ses
    /// récupérations ; pour les phases des autres camps, seulement l'entrée et une fin sans motif
    /// (<see cref="PhaseEventKind.PhaseEnded"/>), sans détail par unité ; les débuts de tour ; la suspension, sans motif.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Camp hors de l'énumération.</exception>
    public IReadOnlyList<PhaseEvent> EventsVisibleTo(Side observer)
    {
        if (!Enum.IsDefined(observer))
        {
            throw new ArgumentOutOfRangeException(nameof(observer), observer, "Camp inconnu.");
        }

        var visible = new List<PhaseEvent>();
        foreach (PhaseEvent phaseEvent in Events)
        {
            if (phaseEvent.Side == observer
                || phaseEvent.Kind is PhaseEventKind.PhaseEntered or PhaseEventKind.PhaseEnded
                    or PhaseEventKind.TurnStarted or PhaseEventKind.Suspended)
            {
                visible.Add(phaseEvent);
            }
            else if (phaseEvent.Kind is PhaseEventKind.PhasePassedWithoutFitUnit or PhaseEventKind.ControllerEndedPhase)
            {
                visible.Add(new PhaseEvent(PhaseEventKind.PhaseEnded, phaseEvent.Turn, phaseEvent.Side, null, 0, 0, 0, 0));
            }
        }

        return new ValueList<PhaseEvent>(visible);
    }
}

/// <summary>Résultat d'un contrôle de sélection (M6-C07) : il ne modifie rien.</summary>
public sealed record SelectionResult(UnitId Unit, BattleCommandRefusal Refusal)
{
    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>Compte rendu, en français. Il ne dépend que de l'identifiant demandé et du refus (M6-C16).</summary>
    public string Message => Accepted
        ? $"Unité {Unit} sélectionnée."
        : Refusal == BattleCommandRefusal.Suspended
            ? $"Sélection de {Unit} refusée. {BattleRules.SuspendedMessage}"
            : $"Sélection de {Unit} refusée : {BattleRules.RefusalReason(Refusal)}.";
}

/// <summary>
/// Zone atteignable d'une unité du Joueur (M6-C09, Z1, G3, G4, Q4.16), calculée par
/// <see cref="BattleRules.ComputeReachableZone"/> avec ses TU et son énergie, sur la vue du Joueur : les unités
/// conscientes connues y bloquent selon leurs volumes réels, les corps y sont traversables (S10, ARB-B). La case de
/// départ n'en fait pas partie. Le calcul ne modifie rien.
/// </summary>
public sealed class ReachableZone
{
    private readonly Reachability? _reachability;

    internal ReachableZone(UnitId unit, BattleCommandRefusal refusal, Reachability? reachability)
    {
        Unit = unit;
        Refusal = refusal;
        _reachability = reachability;
        Cells = new ValueList<GridPosition>(
            (reachability?.Zone ?? []).OrderBy(cell => cell.Row).ThenBy(cell => cell.Column));
    }

    public UnitId Unit { get; }

    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>Cases de la zone, dans l'ordre canonique : par ligne, puis par colonne. Vide en cas de refus.</summary>
    public IReadOnlyList<GridPosition> Cells { get; }

    public bool Contains(GridPosition cell) => _reachability?.Contains(cell) ?? false;

    /// <summary>
    /// Chemin choisi vers une case de la zone (G4 puis Q4.16), avec son coût total calculé par le moteur, ou
    /// <c>null</c> hors de la zone.
    /// </summary>
    public PlannedPath? PathTo(GridPosition cell) =>
        _reachability is not null && _reachability.TryGetPath(cell, out PlannedPath? path) ? path : null;

    /// <summary>Compte rendu, en français.</summary>
    public string Message => Refusal switch
    {
        BattleCommandRefusal.None => $"Zone atteignable de {Unit} : {Cells.Count} {(Cells.Count > 1 ? "cases" : "case")}.",
        BattleCommandRefusal.Suspended => $"Zone atteignable de {Unit} indisponible. {BattleRules.SuspendedMessage}",
        _ => $"Zone atteignable de {Unit} indisponible : {BattleRules.RefusalReason(Refusal)}.",
    };
}

/// <summary>
/// Résultat d'un ordre de marche (<see cref="BattleRules.OrderWalk"/> ; M6-C09, M6-C10, M6-C12 à M6-C16). Refusé, il ne
/// porte aucun ordre exécuté et <see cref="State"/> est l'état d'entrée lui-même. Accepté, <see cref="Order"/> décrit,
/// au sens de MEC-0003, le chemin planifié et ses pas exécutés sur l'état réel, tels qu'ils sont communiqués au Joueur :
/// un pas refusé arrête l'ordre sans déplacer l'unité ni rien débiter, et les pas précédents gardent leurs effets et
/// leurs coûts (A9). <see cref="Steps"/> restitue chaque pas exécuté, avec ses effets sur la connaissance du Joueur
/// (R2). Si aucun pas n'est accepté et qu'aucune connaissance ne change, l'état rendu est l'état d'entrée lui-même.
/// </summary>
/// <remarks>
/// Rien de ce résultat ne dépend d'une unité que le Joueur ne connaît pas, sauf au moment et dans la mesure où une
/// règle la lui révèle (M6-C16) : les pas, les motifs, les messages et la restitution sont ceux que le Joueur a le
/// droit de connaître. Le résultat réel du contrôle des pas reste interne (<see cref="RealExecution"/>).
/// </remarks>
public sealed class WalkResult
{
    internal WalkResult(BattleState state, UnitId unit, GridPosition destination, BattleCommandRefusal refusal, OrderOutcome? order)
        : this(state, unit, destination, refusal, order, [], null)
    {
    }

    internal WalkResult(
        BattleState state,
        UnitId unit,
        GridPosition destination,
        BattleCommandRefusal refusal,
        OrderOutcome? order,
        IReadOnlyList<WalkStepReport> steps,
        PathOutcome? realExecution)
    {
        State = state;
        Unit = unit;
        Destination = destination;
        Refusal = refusal;
        Order = order;
        Steps = new ValueList<WalkStepReport>(steps);
        RealExecution = realExecution;
    }

    public BattleState State { get; }

    public UnitId Unit { get; }

    public GridPosition Destination { get; }

    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>
    /// Ordre exécuté, au sens de MEC-0003 (chemin planifié, pas exécutés, état final de l'unité), tel qu'il est
    /// communiqué au Joueur, ou <c>null</c> si l'ordre est refusé. Un pas accepté y est identique au pas réel ; un pas
    /// refusé y porte le motif que le Joueur peut connaître (voir <see cref="WalkStepReport.Outcome"/>).
    /// </summary>
    public OrderOutcome? Order { get; }

    /// <summary>
    /// Restitution pas à pas (R2) : un élément par pas exécuté, accepté ou refusé, dans l'ordre ; vide si l'ordre est
    /// refusé. Elle suffit à rejouer l'ordre sans lire l'état réel.
    /// </summary>
    public IReadOnlyList<WalkStepReport> Steps { get; }

    /// <summary>
    /// Résultat réel du contrôle des pas sur l'état réel, ou <c>null</c> si l'ordre est refusé. Interne : son dernier
    /// motif peut dépendre d'une unité restée cachée (M6-C12 (a)).
    /// </summary>
    internal PathOutcome? RealExecution { get; }

    /// <summary>
    /// Compte rendu, en français ; les coûts sont ceux que le moteur a débités. Les événements de connaissance
    /// (révélations par blocage, rencontres, disparitions) s'ajoutent à la fin, pas par pas ; sans événement, le texte
    /// est celui de la tranche I2.
    /// </summary>
    public string Message
    {
        get
        {
            if (Order?.Execution is not PathOutcome execution)
            {
                return Refusal == BattleCommandRefusal.Suspended
                    ? $"Ordre de marche de {Unit} refusé. {BattleRules.SuspendedMessage}"
                    : $"Ordre de marche de {Unit} vers {Destination} refusé : {BattleRules.RefusalReason(Refusal)}.";
            }

            StepOutcome[] done = execution.Steps.Where(step => step.Accepted).ToArray();
            int tu = done.Sum(step => step.Cost!.Value.Tu);
            int energy = done.Sum(step => step.Cost!.Value.Energy);
            return $"{Unit} : {Order.Message} Pas exécutés : {done.Length} ; coût : {tu} TU, {energy} d'énergie."
                + string.Concat(Steps.Select(step => step.KnowledgeEvents));
        }
    }
}

/// <summary>
/// Portion physique d'un pas, dans l'ordre physique (matrice du LOT-1P, §3.5 ; M6-C12 (b), M6-C13, R2).
/// </summary>
public enum StepPortion
{
    /// <summary>Rotation préparatoire, au centre de la case de départ.</summary>
    Rotation,

    /// <summary>
    /// Translation d'un pas orthogonal, ou première branche d'un pas diagonal, jusqu'au centre de la case intermédiaire
    /// du passage retenu à la planification.
    /// </summary>
    FirstTranslation,

    /// <summary>Seconde branche d'un pas diagonal, de la case intermédiaire à la case d'arrivée.</summary>
    SecondTranslation,
}

/// <summary>
/// Unité révélée au Joueur pendant un pas (M6-C12, M6-C13) : instantané tel que le Joueur la connaît à ce moment, avec
/// la source de la révélation (<see cref="KnowledgeBasis.Obstruction"/> ou <see cref="KnowledgeBasis.Encounter"/>) et
/// sans ressources, et portion du pas où elle survient (R2) : la première portion bloquée pour une obstruction, la
/// première portion où l'unité est touchée pour une rencontre.
/// </summary>
public sealed record RevealedUnit(KnownUnit Unit, StepPortion Portion);

/// <summary>
/// Restitution d'un pas exécuté d'un ordre de marche (R2, M6-C12 à M6-C14), dans ce que le Joueur a le droit de
/// connaître (M6-C16).
/// </summary>
/// <param name="Index">Rang du pas dans l'ordre, à partir de 0 : celui de ce pas dans <c>Order.Execution.Steps</c>.</param>
/// <param name="Outcome">
/// Résultat communiqué du pas ; <c>Outcome.State</c> est l'état de l'unité après le pas. Un pas accepté est identique au
/// pas réel. Pour un pas refusé, c'est l'évaluation de MEC-0003 du même pas (même passage imposé, mêmes ressources)
/// contre la carte et les seules unités conscientes visibles du Joueur après ce pas : toujours un refus, de même motif
/// que le refus réel, sauf quand celui-ci tient à une unité restée cachée faute de TU ou d'énergie (M6-C12 (a), 1Q-QF1),
/// où le Joueur reçoit « TU insuffisantes » ou « énergie insuffisante ».
/// </param>
/// <param name="Passage">
/// Passage diagonal retenu par la planification du Joueur pour ce pas et figé pour l'exécution (A-6), ou <c>null</c>
/// pour un pas orthogonal ; donné aussi pour un pas refusé, dont <c>Outcome.Passage</c> est vide. Il situe les branches
/// d'un pas diagonal (<see cref="StepPortion"/>) : première branche vers la case voisine dans cette direction, seconde
/// branche de celle-ci à la case d'arrivée. Donnée du plan du Joueur, elle ne dépend d'aucune unité cachée (M6-C16).
/// </param>
/// <param name="Encountered">
/// Unités cachées rencontrées pendant ce pas accepté (M6-C13), source <see cref="KnowledgeBasis.Encounter"/>, dans
/// l'ordre canonique ; vide pour un pas refusé.
/// </param>
/// <param name="RevealedByObstruction">
/// Unités cachées révélées par le refus de ce pas (M6-C12), source <see cref="KnowledgeBasis.Obstruction"/>, toutes de la
/// même portion bloquée, dans l'ordre canonique ; vide pour un pas accepté.
/// </param>
/// <param name="Disappeared">
/// Identifiants des unités non-Joueur visibles avant le pas ou rencontrées pendant celui-ci qui ne sont plus visibles
/// après lui (S12 : sans dernière position), dans l'ordre canonique.
/// </param>
/// <param name="View">Vue du Joueur après le pas.</param>
public sealed record WalkStepReport(
    int Index,
    StepOutcome Outcome,
    Direction? Passage,
    IReadOnlyList<RevealedUnit> Encountered,
    IReadOnlyList<RevealedUnit> RevealedByObstruction,
    IReadOnlyList<UnitId> Disappeared,
    SideView View)
{
    /// <summary>Compte rendu du pas, en français : celui de MEC-0003, suivi des événements de connaissance.</summary>
    public string Message => Outcome.Message + KnowledgeEvents;

    /// <summary>
    /// Événements de connaissance du pas, en phrases précédées chacune d'une espace, ou chaîne vide. Ils ne citent que
    /// des unités que la règle révèle ou que le Joueur connaissait.
    /// </summary>
    internal string KnowledgeEvents
    {
        get
        {
            int number = Index + 1;
            var text = new System.Text.StringBuilder();
            if (RevealedByObstruction.Count > 0)
            {
                text.Append($" Pas {number} : {Names(RevealedByObstruction.Select(unit => unit.Unit.Id))} "
                    + $"{Agreed("révélée", RevealedByObstruction.Count)} par blocage ({Label(RevealedByObstruction[0].Portion)}).");
            }

            foreach (IGrouping<StepPortion, RevealedUnit> portion in Encountered.GroupBy(unit => unit.Portion).OrderBy(group => group.Key))
            {
                text.Append($" Pas {number} : {Names(portion.Select(unit => unit.Unit.Id))} "
                    + $"{Agreed("rencontrée", portion.Count())} ({Label(portion.Key)}).");
            }

            if (Disappeared.Count > 0)
            {
                text.Append($" Pas {number} : {Names(Disappeared)} "
                    + $"{(Disappeared.Count > 1 ? "ne sont plus visibles" : "n'est plus visible")}.");
            }

            return text.ToString();
        }
    }

    private string Label(StepPortion portion) => portion switch
    {
        StepPortion.Rotation => "rotation",
        StepPortion.FirstTranslation => Outcome.Direction.IsDiagonal() ? "première branche" : "translation",
        StepPortion.SecondTranslation => "seconde branche",
        _ => throw new ArgumentOutOfRangeException(nameof(portion), portion, "Portion inconnue."),
    };

    private static string Names(IEnumerable<UnitId> units) => string.Join(", ", units);

    private static string Agreed(string participle, int count) => count > 1 ? participle + "s" : participle;
}
