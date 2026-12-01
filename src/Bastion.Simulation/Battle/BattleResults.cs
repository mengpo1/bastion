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

    /// <summary>
    /// Garde d'incrément de la tranche I2 : le scénario fournit un barème de marche, mais une unité non-Joueur n'est
    /// pas déclarée connue du Joueur ; « unités cachées prises en charge à la tranche I3 » (LOT-1P, livrable 4, §3).
    /// </summary>
    HiddenUnitsDeferredToI3,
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
    /// Ordre de marche dans une bataille créée sans barème de marche (garde d'incrément de la tranche I2). Ce motif
    /// technique ne dépend que de l'absence de barème : il est contrôlé avant tout autre.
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
/// Résultat d'un ordre de marche (<see cref="BattleRules.OrderWalk"/> ; M6-C09, M6-C10). Refusé, il ne porte aucun
/// ordre exécuté et <see cref="State"/> est l'état d'entrée lui-même. Accepté, <see cref="Order"/> décrit, au sens de
/// MEC-0003, le chemin planifié et ses pas exécutés sur l'état réel : un pas refusé arrête l'ordre sans rien modifier,
/// et les pas précédents gardent leurs effets et leurs coûts (A9). Si aucun pas n'est exécuté, l'état est inchangé.
/// </summary>
public sealed class WalkResult
{
    internal WalkResult(BattleState state, UnitId unit, GridPosition destination, BattleCommandRefusal refusal, OrderOutcome? order)
    {
        State = state;
        Unit = unit;
        Destination = destination;
        Refusal = refusal;
        Order = order;
    }

    public BattleState State { get; }

    public UnitId Unit { get; }

    public GridPosition Destination { get; }

    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>Ordre exécuté, au sens de MEC-0003 (chemin planifié, pas exécutés, état final de l'unité), ou <c>null</c> si l'ordre est refusé.</summary>
    public OrderOutcome? Order { get; }

    /// <summary>Compte rendu, en français ; les coûts sont ceux que le moteur a débités.</summary>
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
            return $"{Unit} : {Order.Message} Pas exécutés : {done.Length} ; coût : {tu} TU, {energy} d'énergie.";
        }
    }
}
