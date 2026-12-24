using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Commandes d'une bataille de MEC-0006 : création atomique, première entrée de phase, fin de la phase Joueur, contrôle
/// de sélection (tranche I1) ; zone atteignable et ordre de marche, occupants connus (tranche I2) ; unités cachées,
/// blocages, rencontres, maintien et non-fuite (tranche I3) ; et messages. Toutes les règles viennent de MEC-0006 et,
/// pour la marche, de MEC-0003. Les fonctions sont pures : mêmes entrées, même résultat (QO-13).
/// </summary>
public static class BattleRules
{
    /// <summary>
    /// Message unique de suspension, affiché au Joueur pour les deux motifs internes A-10.3 et B-3 (1P-Q5, 1Q-A10.3).
    /// </summary>
    public const string SuspendedMessage = "Bataille suspendue : aucune unité jouable.";

    /// <summary>
    /// Valide tout le scénario avant de créer quoi que ce soit (A-10.6, M6-C01). S'il existe au moins une erreur, rend
    /// leur liste complète, dans l'ordre canonique, et aucun état ; sinon, l'état créé : tour 1, phase Joueur, sans
    /// récupération (M6-C02). Le résultat ne dépend pas de l'ordre des unités ni des déclarations dans le scénario.
    /// </summary>
    /// <exception cref="ArgumentNullException">Le scénario, sa carte, ses relations, une de ses listes est nul.</exception>
    /// <exception cref="ArgumentException">Un élément d'une liste, une emprise ou des ressources sont nuls.</exception>
    public static BattleCreation Create(BattleScenario scenario) => BattleValidation.Create(scenario);

    /// <summary>
    /// Première entrée en phase Joueur (M6-C02, A-9) : récupération du Joueur, puis, sans unité apte, passage
    /// automatique et phases suivantes. Refus <see cref="BattleCommandRefusal.AlreadyStarted"/> si la bataille a déjà
    /// commencé.
    /// </summary>
    public static BattleProgress Begin(BattleState created)
    {
        ArgumentNullException.ThrowIfNull(created);
        return PhaseEngine.Begin(created);
    }

    /// <summary>
    /// Fin explicite de la phase Joueur (M6-C04), acceptée seulement en attente du Joueur : phases Hostile et Neutre,
    /// puis clôture du cycle (M6-C05, M6-C06). Refus <see cref="BattleCommandRefusal.NotStarted"/> ou
    /// <see cref="BattleCommandRefusal.Suspended"/> sinon.
    /// </summary>
    public static BattleProgress EndPlayerPhase(BattleState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return PhaseEngine.EndPlayerPhase(state);
    }

    /// <summary>
    /// Contrôle, sans rien modifier, la sélection d'une unité par le Joueur (M6-C07) : acceptée pour une unité du Joueur
    /// consciente apte, pendant l'attente du Joueur, quels que soient ses soldes et sa posture (T1K-59, T1K-99). Une
    /// unité que le Joueur ne connaît pas reçoit la même réponse qu'une unité inexistante (M6-C16).
    /// </summary>
    public static SelectionResult CheckSelection(BattleState state, UnitId unit)
    {
        ArgumentNullException.ThrowIfNull(state);
        BattleCommandRefusal refusal = state.Status switch
        {
            BattleStatus.Created => BattleCommandRefusal.NotStarted,
            BattleStatus.Suspended => BattleCommandRefusal.Suspended,
            BattleStatus.Ended => BattleCommandRefusal.Ended,
            _ => state.ViewOf(Side.Player).Units.FirstOrDefault(known => known.Id == unit) switch
            {
                null => BattleCommandRefusal.UnknownUnit,
                { Side: not Side.Player } => BattleCommandRefusal.NotOwnUnit,
                { Condition: not UnitCondition.ConsciousFit } => BattleCommandRefusal.UnitNotFit,
                _ => BattleCommandRefusal.None,
            },
        };
        return new SelectionResult(unit, refusal);
    }

    /// <summary>
    /// Zone atteignable d'une unité du Joueur (M6-C09), sans rien modifier : calculée avec ses TU et son énergie, sur la
    /// vue du Joueur, selon les règles de MEC-0003 ; les unités conscientes connues, déclarées ou révélées, bloquent
    /// selon leurs volumes réels, les corps sont traversables ; une unité cachée n'a aucun effet (M6-C16). Refus, dans
    /// cet ordre : <see cref="BattleCommandRefusal.NoMovementRules"/> si le scénario n'a pas de barème ; ceux de
    /// <see cref="CheckSelection"/> ; <see cref="BattleCommandRefusal.NotStanding"/> pour une unité dont la posture n'a
    /// pas de mode de déplacement : agenouillée dont le profil ne définit pas de barème de marche basse, ou couchée dont le
    /// profil ne définit pas de barème de reptation (MEC-0009, M9-C01). Une unité agenouillée ou couchée dont le profil
    /// définit le barème se déplace dans sa posture, sans en changer ; couchée, elle rampe sans tourner (M9-C03) : sa zone
    /// se calcule à orientation fixe, avec le coût de chaque pas selon sa direction relative au corps.
    /// </summary>
    public static ReachableZone ComputeReachableZone(BattleState state, UnitId unit)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleWalk.Zone(state, unit);
    }

    /// <summary>
    /// Ordre de marche d'une unité du Joueur vers <paramref name="destination"/> (M6-C09, M6-C10). Après les refus de
    /// <see cref="ComputeReachableZone"/>, une destination hors de la zone est refusée sans aucun pas
    /// (<see cref="BattleCommandRefusal.DestinationOutsideZone"/>, Z1). Sinon, le chemin planifié est exécuté pas à
    /// pas sur l'état réel, dans l'ordre des contrôles de MEC-0003, chaque pas diagonal par le passage retenu à la
    /// planification (A-6) ; le premier pas refusé arrête l'ordre, sans nouveau calcul de chemin. Un refus d'ordre ne
    /// modifie rien. Après chaque pas exécuté, accepté ou refusé, la connaissance du Joueur est réévaluée (R4, M7-C09) :
    /// révélation par blocage (M6-C12), rencontres (M6-C13), vue et contact au repos de tous les camps (M7-C06, M7-C07),
    /// disparitions ; le résultat ne communique que ce que le Joueur a le droit de connaître (M6-C16, M7-C10) et
    /// restitue chaque pas (<see cref="WalkResult.Steps"/>). Un pas accepté qui fait voir au Joueur un ennemi conscient
    /// qu'il ne connaissait pas interrompt l'ordre s'il reste des pas (<see cref="WalkResult.Interruption"/>, M7-C08).
    /// </summary>
    public static WalkResult OrderWalk(BattleState state, UnitId unit, GridPosition destination)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleWalk.Order(state, unit, destination);
    }

    /// <summary>
    /// Aperçu du trajet et du coût de l'ordre de marche d'une unité du Joueur vers <paramref name="destination"/>
    /// (MEC-0009, M9-C07), sans rien modifier : les mêmes refus que <see cref="OrderWalk"/>, puis le chemin que la
    /// planification de l'ordre retiendrait sur la vue du Joueur, avec ses passages, son coût en TU et en énergie, les
    /// ressources restantes, l'orientation finale et le mode de déplacement. L'aperçu n'anticipe ni découverte, ni
    /// obstruction cachée, ni interruption, et ne révèle aucune unité inconnue du Joueur (M6-C16).
    /// </summary>
    public static WalkPreview PreviewWalk(BattleState state, UnitId unit, GridPosition destination)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleWalk.Preview(state, unit, destination);
    }

    /// <summary>
    /// Changement de posture d'une unité du Joueur vers <paramref name="posture"/> (MEC-0007, M7-C03) : une action
    /// distincte, directe entre deux quelconques des trois postures, payée selon le profil de l'unité. Refus de commande,
    /// dans cet ordre : ceux de <see cref="CheckSelection"/>, puis <see cref="BattleCommandRefusal.NoProfile"/>. Refus de
    /// l'action, dans cet ordre, sans coût ni modification de l'unité : posture inchangée ; TU, puis énergie
    /// insuffisantes, sans révélation ; place insuffisante pour le volume de la nouvelle posture, avec révélation par
    /// obstruction des unités cachées en cause. Acceptée : volume, hauteur des yeux et perception de tous les camps sont
    /// actualisés.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Posture hors de l'énumération.</exception>
    public static UnitActionResult ChangePosture(BattleState state, UnitId unit, Posture posture)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleActions.ChangePosture(state, unit, posture);
    }

    /// <summary>
    /// Rotation volontaire sur place d'une unité du Joueur vers <paramref name="orientation"/> (MEC-0007, M7-C04), payée
    /// par huitième de tour selon son profil. Refus de commande comme <see cref="ChangePosture"/>. Refus de l'action,
    /// dans cet ordre, sans coût ni modification de l'unité : orientation inchangée ; TU insuffisantes, sans
    /// révélation ; volume balayé bloqué dans le sens retenu, avec révélation par obstruction des unités cachées en
    /// cause. Le sens est le plus court ; pour un demi-tour, horaire s'il est libre sur la vue du Joueur, sinon
    /// antihoraire, puis contrôlé sur l'état réel sans repli sur l'autre sens. Acceptée : orientation et perception de
    /// tous les camps sont actualisées, et les unités cachées touchées pendant la rotation sont restituées (rencontres).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Orientation hors des huit directions.</exception>
    public static UnitActionResult Rotate(BattleState state, UnitId unit, Direction orientation)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleActions.Rotate(state, unit, orientation);
    }

    /// <summary>
    /// Rotation directe d'une unité du Joueur vers la case <paramref name="cell"/> (mandat LOT-1T v1.1, §5) : la rotation
    /// volontaire de <see cref="Rotate"/> (M7-C04) vers <see cref="DirectionToward"/> de la case de l'unité à
    /// <paramref name="cell"/>, avec toutes ses règles et aucune autre (sens le plus court, demi-tour, coût par huitième de
    /// tour, volume balayé, refus sans coût, révélation par obstruction, rencontres, perception réévaluée). Refus de
    /// commande de <see cref="Rotate"/>, dans le même ordre, sans orientation demandée ; puis, si <paramref name="cell"/> est
    /// la case de l'unité, <see cref="ActionRefusal.Unchanged"/> sans coût. La case n'est pas contrôlée contre la carte.
    /// </summary>
    public static UnitActionResult RotateToward(BattleState state, UnitId unit, GridPosition cell)
    {
        ArgumentNullException.ThrowIfNull(state);
        return BattleActions.RotateToward(state, unit, cell);
    }

    /// <summary>
    /// Orientation de <paramref name="from"/> vers <paramref name="to"/> (mandat LOT-1T v1.1, §5) : <c>null</c> si les cases
    /// sont égales ; sinon l'orientation dont le secteur de 45° (± 22,5° autour de sa face ; N vers les lignes
    /// décroissantes) contient le vecteur <paramref name="to"/> − <paramref name="from"/>. Arithmétique entière exacte. Avec
    /// a et b les écarts absolus de colonnes et de lignes, le vecteur est à moins de 22,5° de l'axe des lignes si et
    /// seulement si b &gt; (1 + √2) a, soit b − a &gt; 0 et (b − a)² &gt; 2a² ; de même pour l'axe des colonnes ; sinon il
    /// est diagonal. Un vecteur entier non nul n'est jamais sur une limite de secteur : il y faudrait a/b ou b/a égal à
    /// tan 22,5° = √2 − 1, irrationnel, ou une composante nulle, qui place le vecteur sur un axe, au milieu d'un secteur.
    /// </summary>
    public static Direction? DirectionToward(GridPosition from, GridPosition to)
    {
        long columns = (long)to.Column - from.Column;
        long rows = (long)to.Row - from.Row;
        if (columns == 0 && rows == 0)
        {
            return null;
        }

        long across = Math.Abs(columns);
        long along = Math.Abs(rows);
        if (WithinHalfEighth(along, across))
        {
            return rows < 0 ? Direction.N : Direction.S;
        }

        if (WithinHalfEighth(across, along))
        {
            return columns > 0 ? Direction.E : Direction.W;
        }

        return (columns > 0, rows < 0) switch
        {
            (true, true) => Direction.NE,
            (true, false) => Direction.SE,
            (false, false) => Direction.SW,
            (false, true) => Direction.NW,
        };
    }

    /// <summary>
    /// Position d'observation d'une unité connue (M7-C02 ; mandat LOT-1T v1.1, §4), pour le dessin du champ de vision : l'œil
    /// même de la perception, pour la case, l'orientation, la posture et l'état de penché de l'unité, calculé exactement puis converti en
    /// <see cref="double"/>. <c>null</c> si la vue ne donne pas de profil à l'unité, ce qui est le cas de toute unité d'un
    /// autre camp que l'observateur (non-fuite, M6-C16).
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="unit"/> est nulle.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Largeur de case nulle ou négative, posture ou orientation inconnue.</exception>
    /// <exception cref="InvalidOperationException">Unité penchée dont la partie haute n'est pas décrite : aucune vue n'en produit.</exception>
    public static ObservationPoint? ObservationPoint(KnownUnit unit, int cellWidthMm)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellWidthMm);
        if (unit.Profile is null)
        {
            return null;
        }

        Point3 eye = BodyGeometry.Of(unit, cellWidthMm).Eye;
        return new ObservationPoint(Display(eye.X), Display(eye.Y), Display(eye.Z));
    }

    /// <summary>
    /// Centre du volume de la posture d'une unité connue (A1, ancrage ; penché non compris), pour le dessin de son corps, de son emprise et de son cadre :
    /// centre de sa case, décalé de <see cref="KnownUnit.ForwardOffsetMm"/> le long de sa face, calculé exactement puis
    /// converti en <see cref="double"/>. C'est le centre de l'emprise que les règles emploient.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="unit"/> est nulle.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Largeur de case nulle ou négative, ou orientation inconnue.</exception>
    public static GroundPoint BodyCenter(KnownUnit unit, int cellWidthMm)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellWidthMm);
        return BodyCenter(unit.Position, unit.Orientation, unit.ForwardOffsetMm, cellWidthMm);
    }

    /// <summary>Centre du volume d'une unité ancrée sur <paramref name="cell"/> : voir <see cref="BodyCenter(KnownUnit, int)"/>.</summary>
    internal static GroundPoint BodyCenter(GridPosition cell, Direction orientation, int forwardOffsetMm, int cellWidthMm)
    {
        Vec center = UnitFootprints.Center(cell, cellWidthMm) + UnitFootprints.Offset(orientation, forwardOffsetMm, 0);
        return new GroundPoint(Display(center.X), Display(center.Y));
    }

    /// <summary>
    /// Volume réel d'une unité connue, pour le dessin de son corps et sa désignation (<c>MEC-0010</c>, M10-C02, C1) : une partie au
    /// neutre ; penché, la partie basse puis la partie haute décalée. C'est le volume que les règles emploient
    /// (<see cref="BodyGeometry"/>), établi sur la seule vue du camp, donc sur l'état mémorisé d'une unité connue de mémoire.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="unit"/> est nulle.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Largeur de case nulle ou négative, ou orientation inconnue.</exception>
    /// <exception cref="InvalidOperationException">Unité penchée dont la partie haute n'est pas décrite : aucune vue n'en produit.</exception>
    public static IReadOnlyList<BodyVolume> BodyVolumes(KnownUnit unit, int cellWidthMm)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellWidthMm);
        return new ValueList<BodyVolume>(BodyGeometry.Of(unit, cellWidthMm).Parts.Select(part => new BodyVolume(
            new ValueList<GroundPoint>(part.Footprint.Vertices.Select(corner => new GroundPoint(Display(corner.X), Display(corner.Y)))),
            part.BottomMm,
            part.TopMm)));
    }

    /// <summary>
    /// Cases d'une unité connue, pour la lecture et la désignation seulement (étude de l'ancrage, §1 et §5) : sa case de
    /// référence, puis, si son volume est décalé, la case voisine du côté du décalage le long de sa face, c'est-à-dire la
    /// case arrière d'un couché. Elles se déduisent de la case, de l'orientation et du décalage ; rien ne les enregistre, et
    /// aucune règle ne les lit : collisions, contacts, vue et occupation restent jugés sur le volume réel.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="unit"/> est nulle.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Orientation inconnue.</exception>
    public static IReadOnlyList<GridPosition> UnitCells(KnownUnit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return UnitCells(unit.Position, unit.Orientation, unit.ForwardOffsetMm);
    }

    /// <summary>Cases d'une unité ancrée sur <paramref name="cell"/> : voir <see cref="UnitCells(KnownUnit)"/>.</summary>
    internal static IReadOnlyList<GridPosition> UnitCells(GridPosition cell, Direction orientation, int forwardOffsetMm)
    {
        (int columns, int rows) = orientation.Offset();
        int sign = Math.Sign(forwardOffsetMm);
        return sign == 0
            ? [cell]
            : [cell, new GridPosition(cell.Column + (sign * columns), cell.Row + (sign * rows))];
    }

    /// <summary>
    /// Aperçu d'un tir de l'unité du Joueur <paramref name="shooter"/> sur <paramref name="target"/> dans le mode
    /// <paramref name="mode"/> (<c>MEC-0008</c>, M8-C03 à M8-C06 ; mandat LOT-1W, §9), sans rien modifier ni tirer : la même
    /// planification que <see cref="OrderShot"/>, sur la seule connaissance du Joueur. Refus de commande, dans cet ordre :
    /// ceux de <see cref="CheckSelection"/>, <see cref="BattleCommandRefusal.NoCombat"/> hors scénario de combat,
    /// <see cref="BattleCommandRefusal.NotCombatant"/> pour une unité sans arme. Refus du tir (<see cref="ShotRefusal"/>),
    /// dans cet ordre : cible inconnue ou inexistante (même réponse), non ennemie, non consciente ; hors de portée ;
    /// exposition nulle ; chargeur vide ; TU insuffisantes, rotation nécessaire comprise ; rotation impossible sur la vue du
    /// Joueur. Une rotation bloquée par une unité qu'il ne connaît pas n'est découverte qu'à l'exécution.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Mode hors de l'énumération.</exception>
    public static ShotPreview PreviewShot(BattleState state, UnitId shooter, UnitId target, FireMode mode)
    {
        ArgumentNullException.ThrowIfNull(state);
        return CombatCommands.Preview(state, shooter, target, mode);
    }

    /// <summary>
    /// Ordre de tir d'une unité du Joueur (<c>MEC-0008</c>, M8-C03 à M8-C09) : les refus de <see cref="PreviewShot"/>, dans
    /// le même ordre, puis, si une rotation est nécessaire, le contrôle réel de son volume balayé (refus sans coût, avec
    /// révélation par obstruction des unités cachées en cause, sans tir). Accepté : rotation, débit des TU, cartouche
    /// consommée, tirage du touché puis de l'intensité, dégâts, mort et chute éventuelles, révélation du tireur au camp
    /// visé, issue de la bataille. La chance appliquée est celle de l'aperçu.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Mode hors de l'énumération.</exception>
    public static ShotResult OrderShot(BattleState state, UnitId shooter, UnitId target, FireMode mode)
    {
        ArgumentNullException.ThrowIfNull(state);
        return CombatCommands.Shoot(state, shooter, target, mode);
    }

    /// <summary>
    /// Rechargement d'une unité du Joueur (<c>MEC-0008</c>, M8-C02) : refus de commande de <see cref="PreviewShot"/> ; refus
    /// sans coût, dans cet ordre : chargeur engagé plein, réserve vide, TU insuffisantes. Accepté : le chargeur le plus plein
    /// de la réserve est engagé, le chargeur retiré y retourne s'il n'est pas vide, les TU de l'arme sont débitées.
    /// </summary>
    public static ReloadResult OrderReload(BattleState state, UnitId unit)
    {
        ArgumentNullException.ThrowIfNull(state);
        return CombatCommands.Reload(state, unit);
    }

    /// <summary>Annonce de l'issue d'une bataille de combat, en français (M8-C13).</summary>
    public static string OutcomeMessage(BattleOutcome outcome) => outcome switch
    {
        BattleOutcome.Victory => "Victoire : aucun Hostile n'est plus en état de combattre.",
        BattleOutcome.Defeat => "Défaite : aucun soldat n'est plus en état de combattre.",
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "Issue inconnue."),
    };

    /// <summary>Libellé d'un mode de tir, en français.</summary>
    public static string Label(FireMode mode) => mode switch
    {
        FireMode.Snap => "tir instantané",
        FireMode.Aimed => "tir visé",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de tir inconnu."),
    };

    /// <summary>Message d'une commande refusée, en français.</summary>
    public static string RefusalMessage(BattleCommandRefusal refusal) => refusal switch
    {
        BattleCommandRefusal.None => "Commande acceptée.",
        BattleCommandRefusal.Suspended => $"Commande refusée. {SuspendedMessage}",
        _ => $"Commande refusée : {RefusalReason(refusal)}.",
    };

    /// <summary>Libellé d'un camp, en français.</summary>
    public static string Label(Side side) => side switch
    {
        Side.Player => "Joueur",
        Side.Hostile => "Hostile",
        Side.Neutral => "Neutre",
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "Camp inconnu."),
    };

    /// <summary>Libellé d'un état tactique, en français.</summary>
    public static string Label(UnitCondition condition) => condition switch
    {
        UnitCondition.ConsciousFit => "consciente apte",
        UnitCondition.ConsciousUnfit => "consciente inapte",
        UnitCondition.Unconscious => "inconsciente",
        UnitCondition.Dead => "morte",
        _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, "État inconnu."),
    };

    /// <summary>Libellé d'une posture, en français.</summary>
    public static string Label(Posture posture) => posture switch
    {
        Posture.Standing => "debout",
        Posture.Kneeling => "agenouillée",
        Posture.Prone => "couchée",
        _ => throw new ArgumentOutOfRangeException(nameof(posture), posture, "Posture inconnue."),
    };

    /// <summary>Libellé d'un mode de déplacement, en français.</summary>
    public static string Label(LocomotionMode mode) => mode switch
    {
        LocomotionMode.Walk => "marche",
        LocomotionMode.LowWalk => "marche basse",
        LocomotionMode.Crawl => "reptation",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de déplacement inconnu."),
    };

    /// <summary>Raison d'un refus autre que la suspension, en minuscules et sans point final.</summary>
    internal static string RefusalReason(BattleCommandRefusal refusal) => refusal switch
    {
        BattleCommandRefusal.NotStarted => "la bataille n'a pas commencé",
        BattleCommandRefusal.AlreadyStarted => "la bataille a déjà commencé",
        BattleCommandRefusal.Suspended => "la bataille est arrêtée",
        BattleCommandRefusal.UnknownUnit => "unité inconnue",
        BattleCommandRefusal.NotOwnUnit => "unité d'un autre camp que le Joueur",
        BattleCommandRefusal.UnitNotFit => "unité du Joueur non apte",
        BattleCommandRefusal.NotStanding => "posture non debout",
        BattleCommandRefusal.DestinationOutsideZone => "destination hors de la zone atteignable",
        BattleCommandRefusal.NoMovementRules => "marche indisponible, le scénario ne fournit aucun barème de marche",
        BattleCommandRefusal.NoProfile => "action indisponible, le scénario ne fournit aucun profil pour cette unité",
        BattleCommandRefusal.Ended => "la bataille est terminée",
        BattleCommandRefusal.NoCombat => "combat indisponible, ce scénario n'est pas un scénario de combat",
        BattleCommandRefusal.NotCombatant => "unité sans arme de dotation",
        BattleCommandRefusal.None => "aucun refus",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Refus inconnu."),
    };

    /// <summary>
    /// Le vecteur d'écarts absolus <paramref name="axis"/>, le long d'un axe, et <paramref name="other"/>, le long de
    /// l'autre, est-il à moins de 22,5° du premier axe : axis − other &gt; √2 × other ? Exact en entiers de 128 bits.
    /// </summary>
    private static bool WithinHalfEighth(long axis, long other)
    {
        Int128 gap = axis - other;
        return gap > 0 && gap * gap > 2 * (Int128)other * other;
    }

    /// <summary>Conversion d'affichage, après le calcul exact, d'un nombre a + b√2 en <see cref="double"/>.</summary>
    private static double Display(Surd value) => Display(value.A) + (Display(value.B) * Math.Sqrt(2));

    private static double Display(Rational value) => (double)value.Numerator / (double)value.Denominator;
}
