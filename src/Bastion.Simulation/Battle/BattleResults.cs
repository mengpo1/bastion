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
    /// Profil invalide (MEC-0007) : nom de type vide, hauteur des yeux hors de 1 à la hauteur du volume, yeux décalés hors
    /// de l'intérieur strict de l'emprise, champ de vision autre que 90, 180, 270 ou 360 degrés, portée ou coût négatifs,
    /// paramètres de penché incohérents (<c>MEC-0010</c>).
    /// </summary>
    InvalidProfile,

    /// <summary>Le volume de l'unité n'est pas celui que son profil donne pour sa posture (MEC-0007).</summary>
    BodyInconsistentWithProfile,

    /// <summary>
    /// Données de combat invalides (<c>MEC-0008</c>) : réglages du scénario (tables), arme ou points de vie du profil,
    /// caractéristiques, santé ou munitions de l'unité ; ou données de combat hors d'un scénario de combat.
    /// </summary>
    InvalidCombatData,

    /// <summary>Scénario de combat : unité consciente du Joueur ou Hostile sans données de combat complètes.</summary>
    MissingCombatData,

    /// <summary>Scénario de combat sans combattant apte dans le camp Joueur ou dans le camp Hostile (mandat LOT-1W, §15).</summary>
    NoFitCombatant,

    /// <summary>
    /// État de penché incohérent (<c>MEC-0010</c>, M10-C01) : valeur inconnue, ou unité penchée qui est couchée, sans paramètres
    /// de penché dans sa posture, non consciente, Neutre ou hors d'un scénario de combat.
    /// </summary>
    InvalidLean,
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
    /// Ordre de marche d'une unité apte dont la posture n'a pas de mode de déplacement : couchée, ou agenouillée dont le
    /// profil ne définit pas de barème de marche basse : « posture non debout » (B-8, MEC-0009 M9-C01). Aucun
    /// redressement automatique (1Q-T1) ; aucun débit, aucune modification de l'état, aucune révélation.
    /// </summary>
    NotStanding,

    /// <summary>Destination hors de la zone atteignable : l'ordre est refusé sans aucun pas (Z1).</summary>
    DestinationOutsideZone,

    /// <summary>
    /// Zone ou ordre de marche dans une bataille créée sans barème de marche, comme les scénarios de la tranche I1. Ce
    /// motif technique ne dépend que de l'absence de barème : il est contrôlé avant tout autre.
    /// </summary>
    NoMovementRules,

    /// <summary>
    /// Changement de posture ou rotation volontaire d'une unité sans profil (MEC-0007, M7-C01) : motif technique, qui ne
    /// dépend que du scénario.
    /// </summary>
    NoProfile,

    /// <summary>Bataille de combat terminée (M8-C13) : plus aucune commande n'est acceptée.</summary>
    Ended,

    /// <summary>Commande de combat (tir, rechargement) dans une bataille qui n'est pas un scénario de combat.</summary>
    NoCombat,

    /// <summary>Unité sans données de combat (caractéristiques ou arme de dotation) : elle ne peut ni tirer ni recharger.</summary>
    NotCombatant,
}

/// <summary>
/// Refus d'une action d'une unité acceptée comme commande (changement de posture, rotation volontaire ; MEC-0007). Un
/// refus ne modifie ni l'unité ni ses ressources (refus atomique) ; seul <see cref="Blocked"/> peut révéler des unités
/// cachées, par obstruction.
/// </summary>
public enum ActionRefusal
{
    None,

    /// <summary>La posture ou l'orientation demandée est déjà celle de l'unité : rien n'est fait, rien n'est débité.</summary>
    Unchanged,

    /// <summary>Le coût en TU dépasse les TU de l'unité ; contrôlé avant l'espace, ne révèle rien (D3, 1Q-QF1).</summary>
    InsufficientTu,

    /// <summary>Le coût en énergie dépasse l'énergie de l'unité ; contrôlé avant l'espace, ne révèle rien.</summary>
    InsufficientEnergy,

    /// <summary>
    /// Place insuffisante pour la nouvelle posture, ou volume balayé par la rotation bloqué, par un obstacle fixe ou par
    /// le volume d'une unité consciente. Les unités cachées en cause sont révélées par obstruction (M6-C12, D3, B2).
    /// </summary>
    Blocked,
}

/// <summary>Nature d'une action d'unité (MEC-0007).</summary>
public enum UnitActionKind
{
    /// <summary>Changement de posture (M7-C03).</summary>
    Posture,

    /// <summary>Rotation volontaire sur place (M7-C04).</summary>
    Rotation,
}

/// <summary>
/// Résultat d'un changement de posture (<see cref="BattleRules.ChangePosture"/>) ou d'une rotation volontaire
/// (<see cref="BattleRules.Rotate"/>), dans ce que le Joueur a le droit de connaître (M6-C16). Refusée comme commande
/// (<see cref="Refusal"/>), ou sans effet (<see cref="ActionRefusal.Unchanged"/>, ressources insuffisantes), l'action
/// rend l'état d'entrée lui-même ; refusée faute de place, elle rend un état dont seule la connaissance du Joueur peut
/// changer (obstruction) ; acceptée, elle débite son coût et réévalue la perception de tous les camps.
/// </summary>
public sealed class UnitActionResult
{
    internal UnitActionResult(
        BattleState state,
        UnitId unit,
        UnitActionKind kind,
        Posture? requestedPosture,
        Direction? requestedOrientation,
        BattleCommandRefusal refusal,
        ActionRefusal actionRefusal,
        StepCost? cost,
        RotationSense rotation,
        IReadOnlyList<KnownUnit> revealedByObstruction,
        IReadOnlyList<KnownUnit> encountered,
        IReadOnlyList<KnownUnit> sighted,
        IReadOnlyList<UnitId> disappeared,
        IReadOnlyList<KnownUnit> touched,
        IReadOnlyList<UnitId> remembered)
    {
        State = state;
        Unit = unit;
        Kind = kind;
        RequestedPosture = requestedPosture;
        RequestedOrientation = requestedOrientation;
        Refusal = refusal;
        ActionRefusal = actionRefusal;
        Cost = cost;
        Rotation = rotation;
        RevealedByObstruction = new ValueList<KnownUnit>(revealedByObstruction);
        Encountered = new ValueList<KnownUnit>(encountered);
        Sighted = new ValueList<KnownUnit>(sighted);
        Disappeared = new ValueList<UnitId>(disappeared);
        Touched = new ValueList<KnownUnit>(touched);
        Remembered = new ValueList<UnitId>(remembered);
    }

    /// <summary>État après l'action, ou l'état d'entrée lui-même si rien ne change.</summary>
    public BattleState State { get; }

    public UnitId Unit { get; }

    public UnitActionKind Kind { get; }

    /// <summary>Posture demandée, pour un changement de posture ; sinon <c>null</c>.</summary>
    public Posture? RequestedPosture { get; }

    /// <summary>Orientation demandée, pour une rotation ; sinon <c>null</c>.</summary>
    public Direction? RequestedOrientation { get; }

    /// <summary>Refus de la commande elle-même (sélection, profil) ; <see cref="BattleCommandRefusal.None"/> sinon.</summary>
    public BattleCommandRefusal Refusal { get; }

    /// <summary>Refus de l'action, quand la commande est acceptée ; <see cref="ActionRefusal.None"/> si l'action a lieu.</summary>
    public ActionRefusal ActionRefusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None && ActionRefusal == ActionRefusal.None;

    /// <summary>
    /// Coût configuré de l'action (débité si elle est acceptée ; celui qui manquait si elle est refusée faute de
    /// ressources), ou <c>null</c> si la commande est refusée ou l'action sans objet.
    /// </summary>
    public StepCost? Cost { get; }

    /// <summary>Sens de la rotation effectuée, pour une rotation acceptée ; <see cref="RotationSense.None"/> sinon.</summary>
    public RotationSense Rotation { get; }

    /// <summary>Unités cachées révélées par le refus faute de place (source obstruction), dans l'ordre canonique.</summary>
    public IReadOnlyList<KnownUnit> RevealedByObstruction { get; }

    /// <summary>Unités cachées touchées pendant une rotation acceptée (rencontre, M6-C13), dans l'ordre canonique.</summary>
    public IReadOnlyList<KnownUnit> Encountered { get; }

    /// <summary>Unités que le Joueur ne connaissait pas avant l'action et qu'il voit après elle (source vue).</summary>
    public IReadOnlyList<KnownUnit> Sighted { get; }

    /// <summary>
    /// Unités non-Joueur visibles avant l'action ou rencontrées pendant une rotation acceptée qui ne sont plus visibles
    /// après elle (S12 : sans dernière position), dans l'ordre canonique ; même règle que <see cref="WalkStepReport.Disappeared"/>.
    /// </summary>
    public IReadOnlyList<UnitId> Disappeared { get; }

    /// <summary>
    /// Unités que le Joueur voyait avant l'action et qu'il ne connaît plus après elle que par la mémoire de phase
    /// (<c>MEC-0008</c>, M8-C16), dans l'ordre canonique ; vide hors combat.
    /// </summary>
    public IReadOnlyList<UnitId> Remembered { get; }

    /// <summary>Vue du Joueur après l'action.</summary>
    public SideView View => State.ViewOf(Side.Player);

    /// <summary>
    /// Unités que le Joueur ne connaissait pas avant un changement de posture accepté et qu'il connaît après lui par le
    /// seul contact au repos (M7-C07), sans les voir : cas d'un volume de posture plus grand qui vient toucher une unité
    /// cachée. Pour une rotation, ces unités sont des rencontres (<see cref="Encountered"/>). Interne : elles figurent dans
    /// la vue (source contact), et le message et <see cref="Events"/> les citent.
    /// </summary>
    internal IReadOnlyList<KnownUnit> Touched { get; }

    /// <summary>
    /// Ripostes provoquées par un changement de posture (MEC-0008, M8-C18), jamais par une rotation ; les autres propriétés
    /// décrivent l'action seule, <see cref="State"/> et <see cref="View"/> l'état d'après les ripostes.
    /// </summary>
    public RiposteOutcome Ripostes { get; internal init; } = RiposteOutcome.None;

    /// <summary>
    /// Compte rendu, en français, suivi des événements de connaissance (révélations par blocage, rencontres, repérages par
    /// la vue, contacts, disparitions). Il ne cite que des unités que la règle révèle ou que le Joueur connaissait. C'est
    /// <see cref="Lines"/> joint par une espace.
    /// </summary>
    public string Message => string.Join(" ", Lines);

    /// <summary>
    /// Le même <see cref="Message"/>, découpé en lignes sans rien changer à son texte ni à son ordre (mandat LOT-1T,
    /// dernières observations, §3) : le compte rendu de l'action, puis un événement de connaissance par ligne
    /// (<see cref="Events"/>) ; le compte rendu seul pour une commande refusée.
    /// </summary>
    public IReadOnlyList<string> Lines => Refusal != BattleCommandRefusal.None ? [Report] : [Report, .. Events];

    /// <summary>Compte rendu de l'action, sans ses événements de connaissance.</summary>
    private string Report
    {
        get
        {
            string action = Kind == UnitActionKind.Posture
                ? $"Changement de posture de {Unit}"
                : $"Rotation de {Unit}";
            string refused = Kind == UnitActionKind.Posture ? "refusé" : "refusée";
            if (Refusal != BattleCommandRefusal.None)
            {
                return Refusal == BattleCommandRefusal.Suspended
                    ? $"{action} {refused}. {BattleRules.SuspendedMessage}"
                    : $"{action} {refused} : {BattleRules.RefusalReason(Refusal)}.";
            }

            string target = Kind == UnitActionKind.Posture
                ? $"vers la posture {BattleRules.Label(RequestedPosture!.Value)}"
                : $"vers {RequestedOrientation}";
            UnitResources resources = State.Units.Single(candidate => candidate.Id == Unit).Resources;
            string text = ActionRefusal switch
            {
                ActionRefusal.Unchanged => Kind == UnitActionKind.Posture
                    ? $"{Unit} est déjà en posture {BattleRules.Label(RequestedPosture!.Value)} : aucun changement, aucun coût."
                    : $"{Unit} est déjà orientée {RequestedOrientation} : aucune rotation, aucun coût.",
                ActionRefusal.InsufficientTu =>
                    $"{action} {target} {refused} : TU insuffisantes ({Cost!.Value.Tu} requises, {resources.Tu} disponibles).",
                ActionRefusal.InsufficientEnergy =>
                    $"{action} {target} {refused} : énergie insuffisante ({Cost!.Value.Energy} requise, {resources.Energy} disponible).",
                ActionRefusal.Blocked => Kind == UnitActionKind.Posture
                    ? $"{action} {target} {refused} : place insuffisante pour le volume de cette posture."
                    : $"{action} {target} {refused} : le volume balayé chevaucherait un obstacle.",
                _ => Kind == UnitActionKind.Posture
                    ? $"{Unit} passe en posture {BattleRules.Label(RequestedPosture!.Value)} ; coût : {Cost!.Value.Tu} TU, {Cost.Value.Energy} d'énergie."
                    : $"{Unit} tourne vers {RequestedOrientation}, {(Rotation == RotationSense.Clockwise ? "sens horaire" : "sens antihoraire")} ; "
                        + $"coût : {Cost!.Value.Tu} TU.",
            };
            return text;
        }
    }

    /// <summary>
    /// Événements de connaissance de l'action, une phrase chacun, tels que <see cref="Message"/> les écrit après son
    /// compte rendu : révélations par blocage, rencontres, repérages par la vue, contacts, disparitions, mémorisations ; vide sans
    /// événement. Le client les montre tels quels.
    /// </summary>
    public IReadOnlyList<string> Events
    {
        get
        {
            var sentences = new List<string>();
            Add(sentences, RevealedByObstruction.Select(unit => unit.Id).ToList(), "révélée", " par blocage");
            Add(sentences, Encountered.Select(unit => unit.Id).ToList(), "rencontrée", " (rotation)");
            Add(sentences, Sighted.Select(unit => unit.Id).ToList(), "repérée", " (vue)");
            Add(sentences, Touched.Select(unit => unit.Id).ToList(), "détectée", " au contact");
            if (Disappeared.Count > 0)
            {
                sentences.Add($"{string.Join(", ", Disappeared)} {(Disappeared.Count > 1 ? "ne sont plus visibles" : "n'est plus visible")}.");
            }

            if (Remembered.Count > 0)
            {
                sentences.Add($"{BattleState.LostToMemoryText(Remembered)}.");
            }

            sentences.AddRange(Ripostes.Lines);
            return sentences;
        }
    }

    private static void Add(List<string> sentences, List<UnitId> units, string participle, string how)
    {
        if (units.Count > 0)
        {
            sentences.Add($"{string.Join(", ", units)} {(units.Count > 1 ? participle + "s" : participle)}{how}.");
        }
    }
}

/// <summary>
/// Interruption d'un ordre de marche après le pas d'indice <paramref name="StepIndex"/>, accepté et payé ; les pas suivants
/// ne sont pas exécutés. Causes (<see cref="Cause"/>) : le Joueur a repéré par la vue au moins un ennemi qu'il ne connaissait
/// pas (MEC-0007, M7-C08), ou le pas a provoqué au moins une riposte (MEC-0008, M8-C20). <paramref name="Enemies"/> :
/// identifiants de ces ennemis, dans l'ordre canonique, ou des réacteurs, dans l'ordre de leurs ripostes.
/// </summary>
public sealed record WalkInterruption(int StepIndex, IReadOnlyList<UnitId> Enemies)
{
    /// <summary>Cause de l'interruption : une découverte par défaut.</summary>
    public WalkInterruptionCause Cause { get; init; }

    /// <summary>Cause de l'interruption, en français ; elle ne cite que des ennemis que le Joueur voit, ou que leur riposte lui révèle.</summary>
    public string Message => Cause == WalkInterruptionCause.Riposte
        ? $"Marche interrompue après le pas {StepIndex + 1} : {(Enemies.Count > 1 ? "ripostes" : "riposte")} de {string.Join(", ", Enemies)}."
        : $"Marche interrompue après le pas {StepIndex + 1} : {(Enemies.Count > 1 ? "ennemis repérés" : "ennemi repéré")} "
        + $"({string.Join(", ", Enemies)}).";
}

/// <summary>Cause d'une interruption de marche.</summary>
public enum WalkInterruptionCause
{
    /// <summary>Un ennemi inconnu a été repéré par la vue (M7-C08).</summary>
    Discovery,

    /// <summary>Le pas a provoqué au moins une riposte, touchée ou manquée (M8-C20).</summary>
    Riposte,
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
    internal BattleProgress(BattleState state, IReadOnlyList<PhaseEvent> events, BattleCommandRefusal refusal, IReadOnlyList<ShotReport> shots)
    {
        State = state;
        Events = events;
        Refusal = refusal;
        Shots = new ValueList<ShotReport>(shots);
    }

    /// <summary>
    /// Tirs des phases automatiques d'une bataille de combat (contrôleur Hostile, M8-C10) et ripostes des unités du Joueur
    /// (<see cref="ShotReport.IsRiposte"/>, M8-C19), dans l'ordre de leur résolution, tels que le Joueur les connaît : chaque tireur lui est révélé par son tir (M8-C09). Vide hors combat.
    /// </summary>
    public IReadOnlyList<ShotReport> Shots { get; }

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
        : State.Status == BattleStatus.Ended ? BattleRules.OutcomeMessage(State.Outcome!.Value)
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

    private readonly Func<GridPosition, WalkPreview>? _preview;

    internal ReachableZone(
        UnitId unit,
        BattleCommandRefusal refusal,
        Reachability? reachability,
        LocomotionMode? mode = null,
        Func<GridPosition, WalkPreview>? preview = null)
    {
        Unit = unit;
        Mode = mode;
        _preview = preview;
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
    /// Mode de déplacement de l'unité dans sa posture courante (MEC-0009, M9-C01), même quand la zone est vide ;
    /// <c>null</c> en cas de refus.
    /// </summary>
    public LocomotionMode? Mode { get; }

    /// <summary>
    /// Aperçu du trajet et du coût vers <paramref name="cell"/> (MEC-0009, M9-C07), identique à
    /// <see cref="BattleRules.PreviewWalk"/> sur le même état, sans refaire la recherche de la zone : le chemin est celui
    /// de <see cref="PathTo"/>. Une zone refusée rend un aperçu refusé du même motif ; une case hors de la zone,
    /// <see cref="BattleCommandRefusal.DestinationOutsideZone"/>.
    /// </summary>
    public WalkPreview PreviewTo(GridPosition cell) =>
        _preview?.Invoke(cell) ?? new WalkPreview(Unit, cell, Refusal);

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
        : this(state, unit, destination, refusal, order, [], null, null)
    {
    }

    internal WalkResult(
        BattleState state,
        UnitId unit,
        GridPosition destination,
        BattleCommandRefusal refusal,
        OrderOutcome? order,
        IReadOnlyList<WalkStepReport> steps,
        PathOutcome? realExecution,
        WalkInterruption? interruption)
    {
        State = state;
        Unit = unit;
        Destination = destination;
        Refusal = refusal;
        Order = order;
        Steps = new ValueList<WalkStepReport>(steps);
        RealExecution = realExecution;
        Interruption = interruption;
    }

    public BattleState State { get; }

    public UnitId Unit { get; }

    public GridPosition Destination { get; }

    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>
    /// Interruption de l'ordre par la découverte visuelle d'un ennemi (MEC-0007, M7-C08), ou <c>null</c> : ordre refusé,
    /// mené à son terme, ou arrêté par un pas refusé.
    /// </summary>
    public WalkInterruption? Interruption { get; }

    /// <summary>
    /// Ordre exécuté, au sens de MEC-0003 (chemin planifié, pas exécutés, état final de l'unité), tel qu'il est
    /// communiqué au Joueur, ou <c>null</c> si l'ordre est refusé. Un pas accepté y est identique au pas réel ; un pas
    /// refusé y porte le motif que le Joueur peut connaître (voir <see cref="WalkStepReport.Outcome"/>). Après une
    /// <see cref="Interruption"/>, les pas exécutés sont tous acceptés mais la destination n'est pas atteinte :
    /// <see cref="PathOutcome.Interrupted"/> est vrai, <see cref="PathOutcome.Completed"/> faux, et
    /// <see cref="Message"/> donne l'interruption.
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
    /// Compte rendu, en français ; les coûts sont ceux que le moteur a débités. Une interruption (M7-C08) remplace le
    /// compte rendu de l'ordre de MEC-0003. Les événements de connaissance (révélations par blocage, rencontres, repérages
    /// par la vue, disparitions) s'ajoutent à la fin, pas par pas ; sans événement, le texte est celui de la tranche I2.
    /// C'est <see cref="Lines"/> joint par une espace.
    /// </summary>
    public string Message => string.Join(" ", Lines);

    /// <summary>
    /// Le même <see cref="Message"/>, découpé en lignes sans rien changer à son texte ni à son ordre (mandat LOT-1T,
    /// dernières observations, §3) : le compte rendu de l'ordre, puis un événement de connaissance par ligne, pas par pas
    /// (<see cref="WalkStepReport.Events"/>) ; le compte rendu seul pour un ordre refusé.
    /// </summary>
    public IReadOnlyList<string> Lines
    {
        get
        {
            if (Order?.Execution is not PathOutcome execution)
            {
                return
                [
                    Refusal == BattleCommandRefusal.Suspended
                        ? $"Ordre de marche de {Unit} refusé. {BattleRules.SuspendedMessage}"
                        : $"Ordre de marche de {Unit} vers {Destination} refusé : {BattleRules.RefusalReason(Refusal)}.",
                ];
            }

            StepOutcome[] done = execution.Steps.Where(step => step.Accepted).ToArray();
            int tu = done.Sum(step => step.Cost!.Value.Tu);
            int energy = done.Sum(step => step.Cost!.Value.Energy);
            return
            [
                $"{Unit} : {Interruption?.Message ?? Order.Message} Pas exécutés : {done.Length} ; coût : {tu} TU, {energy} d'énergie.",
                .. Steps.SelectMany(step => step.Events),
            ];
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
/// <param name="View">Vue du Joueur après le pas et ses ripostes éventuelles.</param>
/// <param name="Sighted">
/// Unités que le Joueur ne connaissait pas avant le pas et qu'il voit après lui (source vue, MEC-0007), telles qu'il les
/// connaît après le pas, dans l'ordre canonique ; vide si rien n'est repéré.
/// </param>
/// <param name="Remembered">
/// Unités que le Joueur voyait avant le pas et qu'il ne connaît plus après lui que par la mémoire de phase
/// (<c>MEC-0008</c>, M8-C16), dans l'ordre canonique ; vide hors combat.
/// </param>
public sealed record WalkStepReport(
    int Index,
    StepOutcome Outcome,
    Direction? Passage,
    IReadOnlyList<RevealedUnit> Encountered,
    IReadOnlyList<RevealedUnit> RevealedByObstruction,
    IReadOnlyList<UnitId> Disappeared,
    SideView View,
    IReadOnlyList<KnownUnit> Sighted,
    IReadOnlyList<UnitId> Remembered)
{
    /// <summary>
    /// Ripostes provoquées par ce pas (<c>MEC-0008</c>, M8-C18), dans l'ordre de leur résolution ; les autres propriétés, sauf
    /// <see cref="View"/>, décrivent le pas seul.
    /// </summary>
    public RiposteOutcome Ripostes { get; internal init; } = RiposteOutcome.None;

    /// <summary>Compte rendu du pas, en français : celui de MEC-0003, suivi des événements de connaissance.</summary>
    public string Message => Outcome.Message + KnowledgeEvents;

    /// <summary>
    /// Événements de connaissance du pas, en phrases précédées chacune d'une espace, ou chaîne vide : <see cref="Events"/>
    /// tels que <see cref="Message"/> les écrit.
    /// </summary>
    internal string KnowledgeEvents => string.Concat(Events.Select(sentence => " " + sentence));

    /// <summary>
    /// Événements de connaissance du pas, une phrase chacun, dans l'ordre où <see cref="Message"/> les écrit
    /// (révélations par blocage, rencontres par portion, repérages par la vue, disparitions, mémorisations) ; vide sans événement. Ils
    /// ne citent que des unités que la règle révèle ou que le Joueur connaissait.
    /// </summary>
    public IReadOnlyList<string> Events
    {
        get
        {
            int number = Index + 1;
            var sentences = new List<string>();
            if (RevealedByObstruction.Count > 0)
            {
                sentences.Add($"Pas {number} : {Names(RevealedByObstruction.Select(unit => unit.Unit.Id))} "
                    + $"{Agreed("révélée", RevealedByObstruction.Count)} par blocage ({Label(RevealedByObstruction[0].Portion)}).");
            }

            foreach (IGrouping<StepPortion, RevealedUnit> portion in Encountered.GroupBy(unit => unit.Portion).OrderBy(group => group.Key))
            {
                sentences.Add($"Pas {number} : {Names(portion.Select(unit => unit.Unit.Id))} "
                    + $"{Agreed("rencontrée", portion.Count())} ({Label(portion.Key)}).");
            }

            if (Sighted.Count > 0)
            {
                sentences.Add($"Pas {number} : {Names(Sighted.Select(unit => unit.Id))} {Agreed("repérée", Sighted.Count)} (vue).");
            }

            if (Disappeared.Count > 0)
            {
                sentences.Add($"Pas {number} : {Names(Disappeared)} "
                    + $"{(Disappeared.Count > 1 ? "ne sont plus visibles" : "n'est plus visible")}.");
            }

            if (Remembered.Count > 0)
            {
                sentences.Add($"Pas {number} : {BattleState.LostToMemoryText(Remembered)}.");
            }

            sentences.AddRange(Ripostes.Lines.Select(line => $"Pas {number} — {line}"));

            return sentences;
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
