using Bastion.Simulation.Movement;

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
    /// <see cref="CheckSelection"/> ; <see cref="BattleCommandRefusal.NotStanding"/> pour une unité agenouillée ou
    /// couchée.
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
        BattleCommandRefusal.None => "aucun refus",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Refus inconnu."),
    };
}
