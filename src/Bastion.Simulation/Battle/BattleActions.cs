using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Actions d'une unité du Joueur sur place (MEC-0007) : changement de posture (M7-C03) et rotation volontaire (M7-C04).
/// Chaque contrôle suit l'ordre du contrat ; un refus est atomique : ni coût ni modification de l'unité, et seul le refus
/// faute de place révèle, par obstruction, les unités cachées en cause. Une action acceptée débite son coût, actualise
/// l'unité et réévalue la perception de tous les camps pour cette unité (M7-C09).
/// </summary>
internal static class BattleActions
{
    internal static UnitActionResult ChangePosture(BattleState state, UnitId unit, Posture posture)
    {
        if (!Enum.IsDefined(posture))
        {
            throw new ArgumentOutOfRangeException(nameof(posture), posture, "Posture inconnue.");
        }

        var request = new Request(state, unit, UnitActionKind.Posture, posture, null);
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return request.Refused(refusal);
        }

        BattleUnit actor = state.Units.Single(candidate => candidate.Id == unit);
        RequireNeutral(actor);
        UnitProfile profile = actor.Profile!;
        if (posture == actor.Posture)
        {
            return request.Without(ActionRefusal.Unchanged, null);
        }

        // Ressources, avant l'espace : aucun de ces refus ne révèle rien (D3, 1Q-QF1).
        StepCost cost = profile.PostureCosts.Of(actor.Posture, posture);
        if (cost.Tu > actor.Resources.Tu)
        {
            return request.Without(ActionRefusal.InsufficientTu, cost);
        }

        if (cost.Energy > actor.Resources.Energy)
        {
            return request.Without(ActionRefusal.InsufficientEnergy, cost);
        }

        // Place : le volume de la nouvelle posture, placé depuis la case (ancré par la tête pour un couché, A1), orientation
        // courante, ne chevauche ni un obstacle
        // fixe (mur, case infranchissable, bord) ni le volume d'une unité consciente, apte ou inapte ; contact admis, corps
        // traversables.
        UnitBody body = profile.ShapeOf(posture).Body;
        int width = state.Map.CellWidthMm;
        bool mapFree = new StepGeometry(state.Map, body).RestIsFree(actor.Position, actor.Orientation);
        BodyGeometry placed = BodyGeometry.Of(actor with { Posture = posture, Body = body }, width);
        List<BattleUnit> blockers = ConsciousOthers(state, unit)
            .Where(other => placed.Overlaps(BodyGeometry.Of(other, width)))
            .ToList();
        if (!mapFree || blockers.Count > 0)
        {
            return request.Blocked(cost, blockers);
        }

        BattleUnit changed = actor with
        {
            Posture = posture,
            Body = body,
            Resources = actor.Resources with { Tu = actor.Resources.Tu - cost.Tu, Energy = actor.Resources.Energy - cost.Energy },
        };
        return request.Accepted(changed, cost, RotationSense.None, []);
    }

    internal static UnitActionResult Rotate(BattleState state, UnitId unit, Direction orientation)
    {
        if (!Enum.IsDefined(orientation))
        {
            throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation inconnue.");
        }

        var request = new Request(state, unit, UnitActionKind.Rotation, null, orientation);
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return request.Refused(refusal);
        }

        BattleUnit actor = state.Units.Single(candidate => candidate.Id == unit);
        RequireNeutral(actor);
        UnitProfile profile = actor.Profile!;
        if (orientation == actor.Orientation)
        {
            return request.Without(ActionRefusal.Unchanged, null);
        }

        // Coût : plus court nombre de huitièmes de tour (1 à 4), 0 énergie ; TU insuffisantes ne révèlent rien.
        int clockwise = RotationRules.ClockwiseEighths(actor.Orientation, orientation);
        int eighths = Math.Min(clockwise, 8 - clockwise);
        var cost = new StepCost(checked(eighths * profile.RotationTuPerEighth), 0);
        if (cost.Tu > actor.Resources.Tu)
        {
            return request.Without(ActionRefusal.InsufficientTu, cost);
        }

        int width = state.Map.CellWidthMm;
        var geometry = new StepGeometry(state.Map, actor.Body);
        RotationSense sense;
        if (eighths < 4)
        {
            sense = clockwise < 4 ? RotationSense.Clockwise : RotationSense.CounterClockwise;
        }
        else
        {
            // Demi-tour : sens choisi sur la vue du Joueur (carte et unités conscientes qu'il connaît), horaire s'il y est
            // libre, sinon antihoraire ; les deux sens bloqués sur la vue : refus, sans rien à révéler (la cause est
            // connue). Pour un volume centré sur sa case, la région balayée est la même dans les deux sens (symétrie
            // centrale) ; pour un volume ancré décalé, celui du couché, chaque sens balaie son propre côté, et le choix
            // compte.
            List<BattleUnit> known = KnownConsciousOthers(state, actor);
            RotationSense? chosen = RotationRules.ChooseHalfTurn(
                IsFree(geometry, actor, orientation, RotationSense.Clockwise, known, width),
                IsFree(geometry, actor, orientation, RotationSense.CounterClockwise, known, width));
            if (chosen is not RotationSense free)
            {
                return request.Blocked(cost, []);
            }

            sense = free;
        }

        // Contrôle sur l'état réel du seul sens retenu, sans repli sur l'autre sens (analogue d'A-6).
        List<BattleUnit> blockers = ConsciousOthers(state, unit)
            .Where(other => RotationOverlaps(actor, orientation, sense, other, width))
            .ToList();
        if (!geometry.RotationIsFree(actor.Position, actor.Orientation, orientation, sense) || blockers.Count > 0)
        {
            return request.Blocked(cost, blockers);
        }

        // Rencontres (M6-C13 étendue par M7-C04) : unités cachées au Joueur, de tout état, touchées pendant la rotation à
        // un instant autre que l'initial ; source transitoire, restituée dans le résultat.
        List<KnownUnit> encountered = state.Units
            .Where(other => other.Side != Side.Player && !state.IsVisibleToPlayer(other))
            .Where(other => RotationMeets(actor, orientation, sense, other, width))
            .Select(other => BattleState.Describe(other, null, [KnowledgeBasis.Encounter]))
            .ToList();
        BattleUnit changed = actor with
        {
            Orientation = orientation,
            Resources = actor.Resources with { Tu = actor.Resources.Tu - cost.Tu },
        };
        return request.Accepted(changed, cost, sense, encountered);
    }

    /// <summary>
    /// Rotation directe vers une case (mandat LOT-1T v1.1, §5) : les refus de commande de <see cref="Rotate"/>, dans le même
    /// ordre, sans orientation demandée (elle dépend de la case de l'unité, qui n'est pas encore reconnue) ; la case de
    /// l'unité elle-même : <see cref="ActionRefusal.Unchanged"/> ; sinon la rotation volontaire vers
    /// <see cref="BattleRules.DirectionToward"/>, par <see cref="Rotate"/> sans aucune autre règle. Géométrie pure : la case
    /// n'est pas contrôlée contre la carte.
    /// </summary>
    internal static UnitActionResult RotateToward(BattleState state, UnitId unit, GridPosition cell)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new Request(state, unit, UnitActionKind.Rotation, null, null).Refused(refusal);
        }

        BattleUnit actor = state.Units.Single(candidate => candidate.Id == unit);
        return BattleRules.DirectionToward(actor.Position, cell) is Direction orientation
            ? Rotate(state, unit, orientation)
            : new Request(state, unit, UnitActionKind.Rotation, null, actor.Orientation).Without(ActionRefusal.Unchanged, null);
    }

    /// <summary>
    /// Refus de commande, dans cet ordre : ceux de <see cref="BattleRules.CheckSelection"/> (une unité cachée reçoit la
    /// réponse d'une unité inexistante, M6-C16), puis <see cref="BattleCommandRefusal.NoProfile"/>. Aucun ne révèle rien.
    /// </summary>
    private static BattleCommandRefusal Check(BattleState state, UnitId unit)
    {
        BattleCommandRefusal selection = BattleRules.CheckSelection(state, unit).Refusal;
        if (selection != BattleCommandRefusal.None)
        {
            return selection;
        }

        return state.Units.Single(candidate => candidate.Id == unit).Profile is null
            ? BattleCommandRefusal.NoProfile
            : BattleCommandRefusal.None;
    }

    /// <summary>
    /// La rotation de <paramref name="actor"/> vers <paramref name="to"/>, dans le sens <paramref name="sense"/>, est-elle
    /// libre sur la vue de son camp : carte et unités conscientes que ce camp connaît (M7-C04 lue pour le camp de l'acteur,
    /// M8-C06) ? Aucune unité cachée à ce camp n'intervient (M6-C16).
    /// </summary>
    internal static bool RotationFreeOnView(BattleState state, BattleUnit actor, Direction to, RotationSense sense)
    {
        int width = state.Map.CellWidthMm;
        List<BattleUnit> known = KnownConsciousOthers(state, actor);
        return IsFree(new StepGeometry(state.Map, actor.Body), actor, to, sense, known, width);
    }

    /// <summary>
    /// Contrôle réel du volume balayé par la rotation de <paramref name="actor"/> (M7-C04) : la carte est-elle libre, et
    /// quelles unités conscientes, connues ou non, la rotation chevaucherait-elle ? Sans repli sur l'autre sens.
    /// </summary>
    internal static (bool MapFree, List<BattleUnit> Blockers) RotationBlockers(BattleState state, BattleUnit actor, Direction to, RotationSense sense)
    {
        int width = state.Map.CellWidthMm;
        bool mapFree = new StepGeometry(state.Map, actor.Body).RotationIsFree(actor.Position, actor.Orientation, to, sense);
        List<BattleUnit> blockers = ConsciousOthers(state, actor.Id)
            .Where(other => RotationOverlaps(actor, to, sense, other, width))
            .ToList();
        return (mapFree, blockers);
    }

    /// <summary>
    /// Rencontres d'une rotation acceptée d'une unité du Joueur (M6-C13 étendue par M7-C04) : unités non-Joueur cachées au
    /// Joueur, de tout état, touchées pendant la rotation à un instant autre que l'initial ; source transitoire.
    /// </summary>
    internal static List<KnownUnit> RotationEncounters(BattleState state, BattleUnit actor, Direction to, RotationSense sense)
    {
        int width = state.Map.CellWidthMm;
        return state.Units
            .Where(other => other.Side != Side.Player && !state.IsVisibleToPlayer(other))
            .Where(other => RotationMeets(actor, to, sense, other, width))
            .Select(other => BattleState.Describe(other, null, [KnowledgeBasis.Encounter]))
            .ToList();
    }

    /// <summary>La rotation est-elle libre de la carte et des occupants donnés (chevauchement des intérieurs) ?</summary>
    private static bool IsFree(
        StepGeometry geometry, BattleUnit actor, Direction to, RotationSense sense, IEnumerable<BattleUnit> occupants, int width) =>
        geometry.RotationIsFree(actor.Position, actor.Orientation, to, sense)
        && !occupants.Any(other => RotationOverlaps(actor, to, sense, other, width));

    /// <summary>Unités conscientes, aptes ou inaptes, autres que l'acteur : les seules dont le volume fait obstacle.</summary>
    private static IEnumerable<BattleUnit> ConsciousOthers(BattleState state, UnitId unit) =>
        state.Units.Where(other => other.Id != unit && other.Condition.IsConscious());

    /// <summary>
    /// Les mêmes unités, sur la vue du camp de l'acteur : celles qu'il connaît, telles qu'il les connaît (état mémorisé
    /// compris, M8-C16).
    /// </summary>
    private static List<BattleUnit> KnownConsciousOthers(BattleState state, BattleUnit actor) =>
        state.Units
            .Where(other => other.Id != actor.Id)
            .Select(other => state.AsKnownTo(actor.Side, other))
            .OfType<BattleUnit>()
            .Where(other => other.Condition.IsConscious())
            .ToList();

    /// <summary>La rotation de l'acteur, neutre, chevauche-t-elle l'intérieur du volume réel de l'autre unité, penché compris ?</summary>
    private static bool RotationOverlaps(BattleUnit actor, Direction to, RotationSense sense, BattleUnit other, int width) =>
        BodyGeometry.Of(other, width).Footprints.Any(shape =>
            UnitFootprints.RotationOverlaps(actor.Position, actor.Orientation, to, sense, actor.Body, width, shape));

    /// <summary>La rotation de l'acteur, neutre, rencontre-t-elle, après la pose de départ, le volume réel de l'autre unité ?</summary>
    private static bool RotationMeets(BattleUnit actor, Direction to, RotationSense sense, BattleUnit other, int width) =>
        BodyGeometry.Of(other, width).Footprints.Any(shape =>
            UnitFootprints.RotationMeetsAfterStart(actor.Position, actor.Orientation, to, sense, actor.Body, width, shape));

    /// <summary>
    /// Les ordres qui changent la case, l'orientation ou la posture d'une unité penchée relèvent de P-2 (M10-C06, M10-C07) :
    /// d'ici là, aucune unité penchée n'existe hors des batailles synthétiques des tests, et un tel ordre est une erreur
    /// d'appel, signalée avant toute mutation.
    /// </summary>
    /// <exception cref="InvalidOperationException">L'unité est penchée.</exception>
    internal static void RequireNeutral(BattleUnit unit)
    {
        if (unit.Lean != Lean.None)
        {
            throw new InvalidOperationException(
                $"L'unité {unit.Id} est penchée : déplacement, rotation et changement de posture en penché relèvent de P-2 (MEC-0010).");
        }
    }

    /// <summary>Demande d'action et construction de ses résultats.</summary>
    private sealed record Request(BattleState State, UnitId Unit, UnitActionKind Kind, Posture? Posture, Direction? Orientation)
    {
        /// <summary>Commande refusée : l'état d'entrée lui-même, sans coût.</summary>
        public UnitActionResult Refused(BattleCommandRefusal refusal) =>
            Result(State, refusal, ActionRefusal.None, null, RotationSense.None, [], [], [], [], [], []);

        /// <summary>Action sans effet (inchangée, ressources insuffisantes) : l'état d'entrée lui-même, rien de révélé.</summary>
        public UnitActionResult Without(ActionRefusal refusal, StepCost? cost) =>
            Result(State, BattleCommandRefusal.None, refusal, cost, RotationSense.None, [], [], [], [], [], []);

        /// <summary>
        /// Refus faute de place, sans coût : les unités cachées au Joueur parmi <paramref name="blockers"/> sont révélées
        /// par obstruction, l'acteur étant le révélateur (M6-C12, 1P-Q9 : jusqu'à son premier pas de marche accepté). Si
        /// aucune n'est cachée, l'état d'entrée est rendu lui-même.
        /// </summary>
        public UnitActionResult Blocked(StepCost cost, IReadOnlyList<BattleUnit> blockers)
        {
            List<BattleUnit> hidden = blockers.Where(blocker => !State.IsVisibleToPlayer(blocker)).OrderBy(blocker => blocker.Id).ToList();
            if (hidden.Count == 0)
            {
                return Result(State, BattleCommandRefusal.None, ActionRefusal.Blocked, cost, RotationSense.None, [], [], [], [], [], []);
            }

            BattleState next = State.WithKnowledge(
                State.Units,
                State.Obstructions.Concat(hidden.Select(blocker => new Obstruction(Unit, blocker.Id))),
                State.Perception);
            List<KnownUnit> revealed = hidden.Select(blocker => BattleState.Describe(blocker, null, [KnowledgeBasis.Obstruction])).ToList();
            return Result(next, BattleCommandRefusal.None, ActionRefusal.Blocked, cost, RotationSense.None, revealed, [], [], [], [], []);
        }

        /// <summary>
        /// Action acceptée : l'unité changée remplace l'acteur, la perception est réévaluée pour elle ; découvertes par la
        /// vue, par le seul contact au repos, et disparitions, du point de vue du Joueur.
        /// </summary>
        public UnitActionResult Accepted(BattleUnit changed, StepCost cost, RotationSense sense, IReadOnlyList<KnownUnit> encountered)
        {
            HashSet<UnitId> before = KnownNonPlayer(State);
            var units = new ValueList<BattleUnit>(State.Units.Select(candidate => candidate.Id == Unit ? changed : candidate));

            // Scénario de combat : la posture ou l'orientation de l'unité change effectivement, ses déclarations expirent
            // (M8-C14) ; sans effet ailleurs.
            BattleState next = State.WithKnowledge(units, State.Obstructions, State.Perception.Update(State.Map, units, Unit))
                .AfterEffectiveChange(Unit);
            HashSet<UnitId> after = KnownNonPlayer(next);
            List<KnownUnit> discovered = next.ViewOf(Side.Player).Units
                .Where(known => known.Side != Side.Player && !before.Contains(known.Id))
                .ToList();
            var met = encountered.Select(known => known.Id).ToHashSet();
            List<KnownUnit> sighted = discovered.Where(known => known.Bases.Contains(KnowledgeBasis.Sight)).ToList();
            List<KnownUnit> touched = discovered
                .Where(known => !known.Bases.Contains(KnowledgeBasis.Sight) && !met.Contains(known.Id))
                .ToList();
            List<UnitId> disappeared = before.Concat(met).Where(id => !after.Contains(id)).Distinct().Order().ToList();

            // Un changement de posture accepté déclenche un contrôle de riposte, même s'il fait découvrir un ennemi ; une rotation
            // volontaire n'en déclenche pas (M8-C18).
            (BattleState answered, RiposteOutcome ripostes) = Kind == UnitActionKind.Posture
                ? Riposte.AfterPlayerAction(next, Unit)
                : (next, RiposteOutcome.None);
            return Result(
                answered,
                BattleCommandRefusal.None,
                ActionRefusal.None,
                cost,
                sense,
                [],
                encountered,
                sighted,
                disappeared,
                touched,
                next.LostToMemory(State, Side.Player),
                ripostes);
        }

        private UnitActionResult Result(
            BattleState state,
            BattleCommandRefusal refusal,
            ActionRefusal actionRefusal,
            StepCost? cost,
            RotationSense sense,
            IReadOnlyList<KnownUnit> revealed,
            IReadOnlyList<KnownUnit> encountered,
            IReadOnlyList<KnownUnit> sighted,
            IReadOnlyList<UnitId> disappeared,
            IReadOnlyList<KnownUnit> touched,
            IReadOnlyList<UnitId> remembered,
            RiposteOutcome? ripostes = null) =>
            new(state, Unit, Kind, Posture, Orientation, refusal, actionRefusal, cost, sense, revealed, encountered, sighted, disappeared, touched, remembered)
            {
                Ripostes = ripostes ?? RiposteOutcome.None,
            };

        private static HashSet<UnitId> KnownNonPlayer(BattleState state) =>
            state.Units.Where(unit => unit.Side != Side.Player && state.IsVisibleToPlayer(unit)).Select(unit => unit.Id).ToHashSet();
    }
}
