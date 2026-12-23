using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Refus d'un tir (M8-C03), une fois la commande acceptée, dans l'ordre des contrôles. Tous sont sans coût : ni TU, ni
/// munition, ni tirage ; seul <see cref="Blocked"/> peut révéler, par obstruction, les unités cachées en cause (M8-I04).
/// </summary>
public enum ShotRefusal
{
    None,

    /// <summary>Cible inconnue du camp du tireur, ou inexistante : même réponse (M6-C16).</summary>
    UnknownTarget,

    /// <summary>Cible qui n'est pas un ennemi : unité du même camp, Neutre (M8-C03).</summary>
    NotEnemy,

    /// <summary>Cible qui n'est pas consciente : un corps n'est pas ciblable (M8-C03).</summary>
    TargetDown,

    /// <summary>Distance supérieure à la portée maximale de l'arme (M8-C03).</summary>
    OutOfRange,

    /// <summary>Exposition nulle : aucune ligne de tir dégagée vers un point d'exposition (M8-C03, M8-C04).</summary>
    NoLineOfFire,

    /// <summary>Chargeur engagé vide (M8-C03).</summary>
    EmptyMagazine,

    /// <summary>TU insuffisantes pour le mode, rotation nécessaire comprise ; sans révélation (M8-C03).</summary>
    InsufficientTu,

    /// <summary>Rotation nécessaire impossible : volume balayé bloqué (M8-C06, M7-C04).</summary>
    Blocked,
}

/// <summary>Refus d'un rechargement (M8-C02), sans coût, dans l'ordre des contrôles.</summary>
public enum ReloadRefusal
{
    None,

    /// <summary>Chargeur engagé plein.</summary>
    MagazineFull,

    /// <summary>Aucun chargeur dans la réserve.</summary>
    NoSpareMagazine,

    /// <summary>TU insuffisantes.</summary>
    InsufficientTu,
}

/// <summary>
/// Planification d'un tir, sur la seule connaissance du camp du tireur (M8-C03, M8-C05, M8-C06) : la même pour l'aperçu et
/// pour l'ordre (mandat LOT-1W, §9). Calculée exactement par le moteur ; le client l'affiche sans rien recalculer.
/// </summary>
/// <param name="Mode">Mode de tir.</param>
/// <param name="DistanceSquaredCells">Carré de la distance horizontale entre les cases de référence, en cases (M8-C05).</param>
/// <param name="ExposedPoints">Points d'exposition reliés à l'œil du tireur, de 0 à 18 (M8-C04).</param>
/// <param name="Chance">Chance de toucher, de 0 à 100 % : exactement celle de la résolution (M8-C05).</param>
/// <param name="ModeTu">Coût en TU du mode.</param>
/// <param name="RotationEighths">Huitièmes de tour de la rotation nécessaire (0 : aucune), au plus 4 (M8-C06).</param>
/// <param name="RotationSense">Sens de la rotation nécessaire ; <see cref="RotationSense.None"/> sans rotation.</param>
/// <param name="FinalOrientation">Orientation du tireur au moment du tir.</param>
/// <param name="RotationTu">Coût en TU de la rotation nécessaire.</param>
public sealed record ShotPlan(
    FireMode Mode,
    long DistanceSquaredCells,
    int ExposedPoints,
    int Chance,
    int ModeTu,
    int RotationEighths,
    RotationSense RotationSense,
    Direction FinalOrientation,
    int RotationTu)
{
    /// <summary>Nombre de points d'exposition d'une cible (M8-C04).</summary>
    public const int ExposurePointCount = 18;

    /// <summary>Coût total du tir en TU, rotation nécessaire comprise ; aucune énergie (CB4).</summary>
    public int TotalTu => ModeTu + RotationTu;

    /// <summary>Distance en cases, pour l'affichage seulement : aucune règle ne la relit.</summary>
    public double DistanceCells => Math.Sqrt(DistanceSquaredCells);

    /// <summary>
    /// Modificateur du profil de distance du mode (M8-C15), en points de précision, pour l'affichage seulement : la chance
    /// l'emploie exactement, sans ce nombre arrondi.
    /// </summary>
    public double ProfileModifier { get; init; }

    /// <summary>Le même, écrit avec son signe, au dixième près si besoin : « +25 », « +16,7 », « 0 ».</summary>
    public string ProfileModifierText => CombatText.Signed(ProfileModifier);
}

/// <summary>
/// Aperçu d'un tir (<see cref="BattleRules.PreviewShot"/>) : il ne modifie rien et ne tire aucun nombre. Validité et motif
/// de refus, planification (mode, distance, exposition, chance, coût, rotation) dès que la cible est reconnue et à portée,
/// ressources restantes et état du chargeur. Il ne lit que la connaissance du camp du tireur : il ne révèle aucun bloqueur
/// inconnu (M6-C16) ; la rotation n'est contrôlée sur l'état réel qu'à l'exécution.
/// </summary>
public sealed class ShotPreview
{
    internal ShotPreview(
        UnitId shooter, UnitId target, FireMode mode, BattleCommandRefusal refusal, ShotRefusal shotRefusal, ShotPlan? plan, BattleUnit? actor)
    {
        Shooter = shooter;
        Target = target;
        Mode = mode;
        Refusal = refusal;
        ShotRefusal = shotRefusal;
        Plan = plan;
        TuBefore = actor?.Resources.Tu;
        LoadedRounds = actor?.Combat?.LoadedRounds;
        SpareMagazines = actor?.Combat is Combatant combat ? new ValueList<int>(combat.SpareMagazines) : null;
        MagazineCapacity = actor?.Profile?.Combat?.Weapon.MagazineCapacity;
    }

    public UnitId Shooter { get; }

    public UnitId Target { get; }

    public FireMode Mode { get; }

    /// <summary>Refus de la commande elle-même (sélection, scénario, arme) ; <see cref="BattleCommandRefusal.None"/> sinon.</summary>
    public BattleCommandRefusal Refusal { get; }

    /// <summary>Refus du tir, la commande étant acceptée ; <see cref="Battle.ShotRefusal.None"/> si le tir serait exécuté.</summary>
    public ShotRefusal ShotRefusal { get; }

    /// <summary>Le tir serait-il exécuté sur la connaissance du camp (sous réserve du contrôle réel d'une rotation) ?</summary>
    public bool Valid => Refusal == BattleCommandRefusal.None && ShotRefusal == ShotRefusal.None;

    /// <summary>Planification, dès que la cible est reconnue et à portée ; <c>null</c> sinon.</summary>
    public ShotPlan? Plan { get; }

    /// <summary>TU du tireur avant le tir ; <c>null</c> si la commande est refusée.</summary>
    public int? TuBefore { get; }

    /// <summary>TU qui resteraient après le tir ; <c>null</c> sans planification.</summary>
    public int? TuAfter => Plan is null || TuBefore is null ? null : TuBefore - Plan.TotalTu;

    /// <summary>Cartouches du chargeur engagé ; <c>null</c> si la commande est refusée.</summary>
    public int? LoadedRounds { get; }

    /// <summary>Capacité du chargeur ; <c>null</c> si la commande est refusée.</summary>
    public int? MagazineCapacity { get; }

    /// <summary>Remplissages des chargeurs de réserve ; <c>null</c> si la commande est refusée.</summary>
    public IReadOnlyList<int>? SpareMagazines { get; }

    /// <summary>Compte rendu de l'aperçu, en français.</summary>
    public string Message => CombatText.Preview(this);
}

/// <summary>
/// Résultat d'un ordre de tir d'une unité du Joueur (<see cref="BattleRules.OrderShot"/>), dans ce que le Joueur a le droit
/// de connaître (M6-C16). Refusé, il rend l'état d'entrée, ou, pour une rotation bloquée, un état dont seule la
/// connaissance par obstruction change (M8-I04). Accepté : rotation éventuelle, débit, cartouche consommée, tirage, dégâts,
/// mort et chute, révélation du tireur au camp visé, issue.
/// </summary>
public sealed class ShotResult
{
    internal ShotResult(
        BattleState state,
        ShotPreview preview,
        ShotRefusal shotRefusal,
        int? roll,
        int? intensity,
        int damage,
        bool killed,
        Direction? fallOrientation,
        IReadOnlyList<KnownUnit> revealedByObstruction,
        IReadOnlyList<KnownUnit> encountered,
        IReadOnlyList<KnownUnit> sighted,
        IReadOnlyList<UnitId> disappeared,
        IReadOnlyList<UnitId> remembered)
    {
        State = state;
        Preview = preview;
        ShotRefusal = shotRefusal;
        Roll = roll;
        Intensity = intensity;
        Damage = damage;
        TargetKilled = killed;
        FallOrientation = fallOrientation;
        RevealedByObstruction = new ValueList<KnownUnit>(revealedByObstruction);
        Encountered = new ValueList<KnownUnit>(encountered);
        Sighted = new ValueList<KnownUnit>(sighted);
        Disappeared = new ValueList<UnitId>(disappeared);
        Remembered = new ValueList<UnitId>(remembered);
    }

    /// <summary>État après l'ordre et les ripostes qu'il a provoquées.</summary>
    public BattleState State { get; }

    /// <summary>Planification de l'ordre et contrôles faits sur la connaissance du camp ; mêmes valeurs que l'aperçu.</summary>
    public ShotPreview Preview { get; }

    public UnitId Shooter => Preview.Shooter;

    public UnitId Target => Preview.Target;

    public FireMode Mode => Preview.Mode;

    public BattleCommandRefusal Refusal => Preview.Refusal;

    /// <summary>Refus du tir ; <see cref="Battle.ShotRefusal.Blocked"/> peut venir du seul contrôle réel de la rotation.</summary>
    public ShotRefusal ShotRefusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None && ShotRefusal == ShotRefusal.None;

    /// <summary>Chance utilisée, celle de l'aperçu ; <c>null</c> sans planification.</summary>
    public int? Chance => Preview.Plan?.Chance;

    /// <summary>Tirage de 1 à 100 d'un tir accepté ; <c>null</c> sinon.</summary>
    public int? Roll { get; }

    /// <summary>Le tir a-t-il touché : tirage au plus égal à la chance (M8-C07) ?</summary>
    public bool Hit => Roll is int roll && Chance is int chance && roll <= chance;

    /// <summary>Intensité de 50 à 150 % d'un coup au but ; <c>null</c> sinon.</summary>
    public int? Intensity { get; }

    /// <summary>Dégâts infligés (0 si manqué ou refusé).</summary>
    public int Damage { get; }

    /// <summary>La cible est-elle morte de ce tir ?</summary>
    public bool TargetKilled { get; }

    /// <summary>Orientation du corps après sa chute (M8-C08), si la cible est morte ; <c>null</c> sinon.</summary>
    public Direction? FallOrientation { get; }

    /// <summary>Unités cachées révélées par le blocage de la rotation nécessaire (source obstruction).</summary>
    public IReadOnlyList<KnownUnit> RevealedByObstruction { get; }

    /// <summary>Unités cachées touchées pendant la rotation nécessaire (rencontre, M6-C13 par M7-C04).</summary>
    public IReadOnlyList<KnownUnit> Encountered { get; }

    /// <summary>Unités que le Joueur ne connaissait pas avant l'ordre et qu'il voit après lui.</summary>
    public IReadOnlyList<KnownUnit> Sighted { get; }

    /// <summary>Unités non-Joueur connues avant l'ordre et qui ne le sont plus après lui (S12), dans l'ordre canonique.</summary>
    public IReadOnlyList<UnitId> Disappeared { get; }

    /// <summary>
    /// Unités que le Joueur voyait avant l'ordre et qu'il ne connaît plus après lui que par la mémoire de phase (M8-C16) :
    /// perdues de vue par la rotation nécessaire au tir. Ordre canonique.
    /// </summary>
    public IReadOnlyList<UnitId> Remembered { get; }

    /// <summary>Ripostes provoquées par le tir, après sa résolution (M8-C18) ; les autres propriétés décrivent le tir seul.</summary>
    public RiposteOutcome Ripostes { get; internal init; } = RiposteOutcome.None;

    /// <summary>Vue du Joueur après l'ordre.</summary>
    public SideView View => State.ViewOf(Side.Player);

    /// <summary>Compte rendu, puis un événement par ligne.</summary>
    public IReadOnlyList<string> Lines => CombatText.ShotLines(this);

    /// <summary>Compte rendu complet, en français : <see cref="Lines"/> joint par une espace.</summary>
    public string Message => string.Join(" ", Lines);
}

/// <summary>Résultat d'un rechargement (<see cref="BattleRules.OrderReload"/>) : refusé, il rend l'état d'entrée, sans coût.</summary>
public sealed class ReloadResult
{
    internal ReloadResult(
        BattleState state, UnitId unit, BattleCommandRefusal refusal, ReloadRefusal reloadRefusal, int? cost, int? roundsBefore, int? roundsAfter)
    {
        State = state;
        Unit = unit;
        Refusal = refusal;
        ReloadRefusal = reloadRefusal;
        Cost = cost;
        RoundsBefore = roundsBefore;
        RoundsAfter = roundsAfter;
    }

    public BattleState State { get; }

    public UnitId Unit { get; }

    public BattleCommandRefusal Refusal { get; }

    public ReloadRefusal ReloadRefusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None && ReloadRefusal == ReloadRefusal.None;

    /// <summary>Coût en TU du rechargement (débité s'il est accepté) ; <c>null</c> si la commande est refusée.</summary>
    public int? Cost { get; }

    /// <summary>Cartouches du chargeur engagé avant ; <c>null</c> si la commande est refusée.</summary>
    public int? RoundsBefore { get; }

    /// <summary>Cartouches du chargeur engagé après un rechargement accepté ; <c>null</c> sinon.</summary>
    public int? RoundsAfter { get; }

    /// <summary>Ripostes provoquées par le rechargement (M8-C18).</summary>
    public RiposteOutcome Ripostes { get; internal init; } = RiposteOutcome.None;

    /// <summary>Compte rendu, puis une phrase par riposte.</summary>
    public IReadOnlyList<string> Lines => [CombatText.Reload(this), .. Ripostes.Lines];

    /// <summary>Compte rendu complet, en français : <see cref="Lines"/> joint par une espace.</summary>
    public string Message => string.Join(" ", Lines);
}

/// <summary>
/// Tir d'une phase automatique ou riposte (M8-C19), tel que le Joueur le connaît (M8-C09, M6-C16) : un Hostile qui tire sur
/// une unité du Joueur lui est révélé par ce tir ; le compte rendu ne donne ni sa chance, ni son tirage, ni ses ressources.
/// La riposte d'une unité du Joueur donne sa chance, jamais les points de vie de sa cible.
/// </summary>
/// <param name="Turn">Tour du tir.</param>
/// <param name="Shooter">Tireur, unité du Joueur ou Hostile connu du Joueur par la révélation de ce tir.</param>
/// <param name="Target">Unité visée.</param>
/// <param name="Hit">Touchée ou manquée.</param>
/// <param name="Damage">Dégâts infligés (0 si manquée).</param>
/// <param name="HitPointsAfter">Points de vie de l'unité visée après le tir ; <c>null</c> si elle n'est pas du Joueur.</param>
/// <param name="Killed">L'unité visée est-elle morte de ce tir ?</param>
/// <param name="FallOrientation">Orientation du corps après sa chute, si elle est morte.</param>
public sealed record ShotReport(int Turn, UnitId Shooter, UnitId Target, bool Hit, int Damage, int? HitPointsAfter, bool Killed, Direction? FallOrientation)
{
    /// <summary>Tir de riposte (M8-C19), et non tir ordonné ou décidé pendant la phase du camp du tireur.</summary>
    public bool IsRiposte { get; init; }

    /// <summary>Chance de la riposte d'une unité du Joueur ; <c>null</c> pour tout tir Hostile, dont la chance n'est pas donnée.</summary>
    public int? Chance { get; init; }

    /// <summary>Compte rendu, en français, précédé du tour.</summary>
    public string Message => $"Tour {Turn} — {Text}";

    /// <summary>Le même compte rendu, sans le tour.</summary>
    public string Text
    {
        get
        {
            string order = $"{(IsRiposte ? "Riposte : " : string.Empty)}{Shooter} tire sur {Target}{(Chance is int chance ? $" (chance {chance} %)" : string.Empty)}";
            return !Hit ? $"{order} : manqué."
                : Killed ? $"{order} : touché, {Damage} de dégâts ; {Target} est mort."
                : HitPointsAfter is int left ? $"{order} : touché, {Damage} de dégâts ; il lui reste {left} points de vie."
                : $"{order} : touché, {Damage} de dégâts.";
        }
    }

    /// <summary>Restitution d'un tir accepté, <paramref name="after"/> étant l'état après lui.</summary>
    internal static ShotReport Of(ShotResolution.Resolution shot, BattleState after, UnitId shooter, UnitId target)
    {
        BattleUnit victim = after.Units.Single(unit => unit.Id == target);
        return new ShotReport(
            after.Turn,
            shooter,
            target,
            shot.Intensity is not null,
            shot.Damage,
            victim.Side == Side.Player ? victim.Combat!.HitPoints : null,
            shot.Killed,
            shot.FallOrientation);
    }
}

/// <summary>
/// Ripostes provoquées par une action d'une unité du Joueur (M8-C18 à M8-C20), dans ce qu'il a le droit de connaître :
/// chaque réacteur lui est révélé par son tir (M8-C21).
/// </summary>
public sealed class RiposteOutcome
{
    internal RiposteOutcome(
        IReadOnlyList<ShotReport> shots, IReadOnlyList<UnitId> disappeared, IReadOnlyList<UnitId> remembered, BattleOutcome? outcome)
    {
        Shots = new ValueList<ShotReport>(shots);
        Disappeared = new ValueList<UnitId>(disappeared);
        Remembered = new ValueList<UnitId>(remembered);
        Outcome = outcome;
    }

    /// <summary>Aucune riposte.</summary>
    internal static RiposteOutcome None { get; } = new([], [], [], null);

    /// <summary>Ripostes, dans l'ordre de leur résolution ; vide sans riposte.</summary>
    public IReadOnlyList<ShotReport> Shots { get; }

    /// <summary>Unités que les ripostes, par la mort de l'acteur, font disparaître de la vue du Joueur, dans l'ordre canonique.</summary>
    public IReadOnlyList<UnitId> Disappeared { get; }

    /// <summary>Unités que le Joueur ne connaît plus, après les ripostes, que par la mémoire de phase (M8-C16), dans l'ordre canonique.</summary>
    public IReadOnlyList<UnitId> Remembered { get; }

    /// <summary>Issue de la bataille, si une riposte y met fin ; <c>null</c> sinon.</summary>
    public BattleOutcome? Outcome { get; }

    /// <summary>Une phrase par riposte, puis les pertes de vue, puis l'issue ; vide sans riposte.</summary>
    public IReadOnlyList<string> Lines
    {
        get
        {
            List<string> lines = Shots.Select(shot => shot.Text).ToList();
            if (Disappeared.Count > 0)
            {
                lines.Add($"{string.Join(", ", Disappeared)} {(Disappeared.Count > 1 ? "ne sont plus visibles" : "n'est plus visible")}.");
            }

            if (Remembered.Count > 0)
            {
                lines.Add($"{BattleState.LostToMemoryText(Remembered)}.");
            }

            if (Outcome is BattleOutcome reached)
            {
                lines.Add(BattleRules.OutcomeMessage(reached));
            }

            return lines;
        }
    }
}
