using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Marche multi-unités (MEC-0006 : tranche I2, M6-C09 à M6-C11 ; tranche I3, M6-C12 à M6-C16). La recherche de chemin,
/// les coûts, les rotations et le choix des passages sont ceux de MEC-0003 (<see cref="MovementModel"/>, A-3) : le modèle
/// reçoit seulement, en plus des obstacles fixes, les volumes réels des autres unités conscientes
/// (<see cref="UnitOccupants"/>). La planification (zone, chemin, passages) n'utilise que la vue du Joueur, unités
/// révélées comprises ; l'exécution contrôle chaque pas sur l'état réel (QO-16, M6-I09), puis réévalue la connaissance
/// du Joueur (R4) avant le pas suivant, sans jamais recalculer le chemin. Le mode de déplacement suit la posture courante
/// (MEC-0009, M9-C01, <see cref="ModeOf"/>) : marche, marche basse, ou reptation, qui conserve l'orientation de l'unité ;
/// la planification, l'exécution, le pas communiqué et la détection physique lisent le même cap
/// (<see cref="MovementModel.HeadingOf"/>).
/// </summary>
internal static class BattleWalk
{
    /// <summary>
    /// Chemin planifié et passage retenu pour chacun de ses pas (<c>null</c> pour un pas orthogonal), figés (A-6), et
    /// orientation de l'unité à l'arrivée selon le mode (celle du dernier pas pour les marches, l'orientation de départ pour
    /// la reptation).
    /// </summary>
    internal sealed record WalkPlan(PlannedPath Path, IReadOnlyList<Direction?> Passages, Direction FinalOrientation);

    internal static ReachableZone Zone(BattleState state, UnitId unit)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new ReachableZone(unit, refusal, null);
        }

        BattleUnit walker = state.Units.Single(candidate => candidate.Id == unit);
        UnitState start = StartOf(walker);
        MovementModel planning = PlanningModel(state, walker);
        Reachability reachability = planning.ComputeReachability(start);

        // L'aperçu d'une case de la zone réutilise la recherche déjà faite : même chemin, mêmes passages que l'ordre.
        WalkPreview PreviewTo(GridPosition cell) =>
            PlanFrom(planning, start, reachability, cell) is WalkPlan plan
                ? new WalkPreview(
                    unit,
                    cell,
                    walker.Posture,
                    ModeOf(state, walker)!.Value,
                    plan,
                    walker.Position,
                    walker.Resources,
                    walker.Body.ForwardOffsetMm,
                    state.Map.CellWidthMm)
                : new WalkPreview(unit, cell, BattleCommandRefusal.DestinationOutsideZone);
        return new ReachableZone(unit, refusal, reachability, ModeOf(state, walker), PreviewTo);
    }

    internal static WalkResult Order(BattleState state, UnitId unit, GridPosition destination)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new WalkResult(state, unit, destination, refusal, null);
        }

        WalkPlan? plan = Plan(state, unit, destination);
        if (plan is null)
        {
            // Z1 : aucun pas n'est tenté, donc rien n'est révélé (M6-C09).
            return new WalkResult(state, unit, destination, BattleCommandRefusal.DestinationOutsideZone, null);
        }

        return Execute(state, unit, destination, plan);
    }

    /// <summary>
    /// Aperçu de l'ordre (M9-C07) : mêmes refus que <see cref="Order"/>, puis la planification même de l'ordre, sans
    /// exécution, donc sans pas tenté, sans révélation et sans modification de l'état.
    /// </summary>
    internal static WalkPreview Preview(BattleState state, UnitId unit, GridPosition destination) =>
        Zone(state, unit).PreviewTo(destination);

    /// <summary>
    /// Planification seule, sur la vue du Joueur : chemin vers <paramref name="destination"/> et passages retenus, ou
    /// <c>null</c> hors de la zone (Z1). Précondition : l'ordre a passé les refus de <see cref="Check"/>.
    /// </summary>
    internal static WalkPlan? Plan(BattleState state, UnitId unit, GridPosition destination)
    {
        BattleUnit walker = state.Units.Single(candidate => candidate.Id == unit);
        UnitState start = StartOf(walker);
        MovementModel planning = PlanningModel(state, walker);
        return PlanFrom(planning, start, planning.ComputeReachability(start), destination);
    }

    /// <summary>Plan vers <paramref name="destination"/> à partir d'une recherche déjà faite, ou <c>null</c> hors de la zone (Z1).</summary>
    private static WalkPlan? PlanFrom(MovementModel planning, UnitState start, Reachability reachability, GridPosition destination)
    {
        if (!reachability.TryGetPath(destination, out PlannedPath? path))
        {
            return null;
        }

        // Passages retenus par la planification, figés pour l'exécution (A-6) : ceux du plan de chaque pas du chemin, l'unité
        // prenant après chaque pas l'orientation de son mode (MEC-0009, M9-C03 pour la reptation).
        var passages = new List<Direction?>(path.Steps.Count);
        GridPosition cell = start.Position;
        Direction orientation = start.Orientation;
        foreach (Direction step in path.Steps)
        {
            passages.Add(planning.PlanStep(cell, orientation, step).Passage);
            cell = cell.Step(step);
            orientation = planning.HeadingOf(orientation, step);
        }

        return new WalkPlan(path, passages, orientation);
    }

    /// <summary>
    /// Exécution pas à pas d'un plan sur l'état réel (M6-C10), avec réévaluation de la connaissance du Joueur après
    /// chaque pas, accepté ou refusé, et seulement là (R4). Le premier pas refusé arrête l'ordre, sans nouveau calcul
    /// de chemin, même si une unité vient d'être révélée (Q3.4, Q4.21, A-6).
    /// </summary>
    /// <remarks>
    /// Appelée par <see cref="Order"/> avec le plan de la vue du Joueur. Les tests peuvent l'appeler avec un plan établi
    /// sur une autre carte (MEC-0003 A4 (g), repris par B-4 : modification de carte entre planification et exécution
    /// réservée aux essais), seul moyen de construire un pas refusé faute de TU ou d'énergie (M6-C12 (a)).
    /// </remarks>
    internal static WalkResult Execute(BattleState state, UnitId unit, GridPosition destination, WalkPlan plan)
    {
        int walkerIndex = IndexOf(state.Units, unit);
        BattleUnit walker = state.Units[walkerIndex];
        int width = state.Map.CellWidthMm;
        MovementModel real = RealModel(state, walker);
        var others = state.Units
            .Where(other => other.Id != unit && other.Condition.IsConscious())
            .SelectMany(other => BodyGeometry.Of(other, width).Footprints.Select(shape => (Unit: other, Shape: shape)))
            .ToList();
        var knownModels = new Dictionary<string, MovementModel>(StringComparer.Ordinal);

        BattleState current = state;
        UnitState position = StartOf(walker);
        var realSteps = new List<StepOutcome>();
        var toldSteps = new List<StepOutcome>();
        var reports = new List<WalkStepReport>();
        WalkInterruption? interruption = null;
        for (int index = 0; index < plan.Path.Steps.Count; index++)
        {
            Direction direction = plan.Path.Steps[index];
            Direction? passage = plan.Passages[index];
            StepOutcome outcome = real.EvaluateStep(position, direction, passage);
            BattleUnit mover = current.Units[walkerIndex];
            HashSet<UnitId> visibleBefore = VisibleNonPlayer(current);

            IReadOnlyList<RevealedUnit> encountered = [];
            IReadOnlyList<RevealedUnit> obstructed = [];
            BattleState next;
            if (outcome.Accepted)
            {
                // 1. L'état physique avance ; 2. les obstructions dont le marcheur est le révélateur cessent (1P-Q9) ;
                // 3. rencontres (M6-C13) ; 4. perception réévaluée pour le marcheur : vue et contact au repos de tous les
                // camps (M7-C06, M7-C07, M7-C09) ; 5. connues = déclarées ∪ obstruées ∪ au contact ∪ vues.
                UnitState after = outcome.State;
                BattleUnit moved = mover with
                {
                    Position = after.Position,
                    Orientation = after.Orientation,
                    Resources = mover.Resources with { Tu = after.Tu, Energy = after.Energy },
                };
                var units = new ValueList<BattleUnit>(current.Units.Select((candidate, at) => at == walkerIndex ? moved : candidate));
                encountered = Encounters(current, mover.Body, position, outcome, visibleBefore);
                next = current.WithKnowledge(
                    units,
                    current.Obstructions.Where(obstruction => obstruction.Revealer != unit),
                    current.Perception.Update(current.Map, units, unit))
                    .AfterEffectiveChange(unit, stepped: true);
            }
            else
            {
                // Le marcheur ne bouge pas et ne paie rien : l'état physique, donc la perception, est inchangé (M7-C09) ;
                // révélation par blocage selon M6-C12 (a) et (b).
                obstructed = Obstructed(current, mover.Body, position, outcome, real.HeadingOf(position.Orientation, direction), passage, others);
                next = current.WithKnowledge(
                    current.Units,
                    current.Obstructions.Concat(obstructed.Select(revealed => new Obstruction(unit, revealed.Unit.Id))),
                    current.Perception);
            }

            StepOutcome told = Communicated(next, walker, position, direction, passage, outcome, knownModels);
            HashSet<UnitId> visibleAfter = VisibleNonPlayer(next);
            var disappeared = new ValueList<UnitId>(visibleBefore
                .Concat(encountered.Select(revealed => revealed.Unit.Id))
                .Where(id => !visibleAfter.Contains(id))
                .Distinct()
                .Order());
            var sighted = new ValueList<KnownUnit>(next.ViewOf(Side.Player).Units
                .Where(known => known.Side != Side.Player && !visibleBefore.Contains(known.Id) && known.Bases.Contains(KnowledgeBasis.Sight)));
            UnitId[] enemies = sighted
                .Where(known => known.Side == Side.Hostile && known.Condition.IsConscious())
                .Select(known => known.Id)
                .ToArray();

            // Contrôle de riposte après chaque pas accepté, sauf un pas de découverte, dernier pas compris (M8-C18).
            (BattleState answered, RiposteOutcome ripostes) = outcome.Accepted && enemies.Length == 0
                ? Riposte.AfterPlayerAction(next, unit)
                : (next, RiposteOutcome.None);
            reports.Add(new WalkStepReport(
                index,
                told,
                passage,
                new ValueList<RevealedUnit>(encountered),
                new ValueList<RevealedUnit>(obstructed),
                disappeared,
                answered.ViewOf(Side.Player),
                sighted,
                new ValueList<UnitId>(next.LostToMemory(current, Side.Player)))
            {
                Ripostes = ripostes,
            });
            realSteps.Add(outcome);
            toldSteps.Add(told);
            current = answered;
            if (!outcome.Accepted)
            {
                break;
            }

            position = outcome.State;

            // M7-C08 : un ennemi (camp Hostile) conscient, inconnu avant ce pas et vu après lui, interrompt l'ordre s'il
            // reste des pas ; le pas reste acquis et payé. Ni corps, ni Neutre, ni rencontre, ni obstruction n'interrompent.
            // Une riposte, touchée ou manquée, l'interrompt de même (M8-C20).
            bool last = index == plan.Path.Steps.Count - 1;
            if (enemies.Length > 0 && !last)
            {
                interruption = new WalkInterruption(index, new ValueList<UnitId>(enemies));
                break;
            }

            if (ripostes.Shots.Count > 0 && !last)
            {
                interruption = new WalkInterruption(index, new ValueList<UnitId>(ripostes.Shots.Select(shot => shot.Shooter)))
                {
                    Cause = WalkInterruptionCause.Riposte,
                };
                break;
            }
        }

        bool unchanged = !realSteps.Any(step => step.Accepted) && current.Obstructions.SequenceEqual(state.Obstructions);
        bool interrupted = interruption is not null;
        var order = new OrderOutcome(destination, plan.Path, new PathOutcome(position, toldSteps, interrupted), position);
        return new WalkResult(
            unchanged ? state : current,
            unit,
            destination,
            BattleCommandRefusal.None,
            order,
            reports,
            new PathOutcome(position, realSteps, interrupted),
            interruption);
    }

    /// <summary>
    /// Refus d'un ordre de marche, dans cet ordre : absence de barème (motif qui ne dépend que d'elle) ; refus de la
    /// sélection (M6-C07 : bataille non commencée ou suspendue, unité inconnue, d'un autre camp ou non apte ; une unité
    /// cachée reçoit la même réponse qu'une unité inexistante, M6-C16) ; absence de mode de déplacement pour la posture
    /// de l'unité (B-8, MEC-0009 M9-C01) : debout, la marche ; à genou, la marche basse si le profil en définit le barème ;
    /// couchée, la reptation si le profil en définit le barème ; sinon « posture non debout », sans redressement
    /// automatique (1Q-T1). Aucun de ces refus ne tente de pas, donc aucun ne révèle quoi que ce soit (1P-C-3).
    /// </summary>
    private static BattleCommandRefusal Check(BattleState state, UnitId unit)
    {
        if (state.MovementRules is null)
        {
            return BattleCommandRefusal.NoMovementRules;
        }

        BattleCommandRefusal selection = BattleRules.CheckSelection(state, unit).Refusal;
        if (selection != BattleCommandRefusal.None)
        {
            return selection;
        }

        return ModeOf(state, state.Units.Single(candidate => candidate.Id == unit)) is null
            ? BattleCommandRefusal.NotStanding
            : BattleCommandRefusal.None;
    }

    /// <summary>
    /// Mode de déplacement de l'unité dans sa posture courante (MEC-0009, M9-C01) : debout, la marche, avec le barème du
    /// scénario ; à genou, la marche basse, si le profil en définit le barème ; couchée, la reptation, si le profil en
    /// définit le barème ; sinon <c>null</c> : la posture n'a pas de mode.
    /// </summary>
    internal static LocomotionMode? ModeOf(BattleState state, BattleUnit walker) => walker.Posture switch
    {
        Posture.Standing when state.MovementRules is not null => LocomotionMode.Walk,
        Posture.Kneeling when walker.Profile?.KneelingWalk is not null => LocomotionMode.LowWalk,
        Posture.Prone when walker.Profile?.ProneCrawl is not null => LocomotionMode.Crawl,
        _ => null,
    };

    /// <summary>
    /// Rencontres d'un pas accepté (M6-C13) : unités non-Joueur cachées avant le pas, conscientes ou non, que le volume
    /// du marcheur touche, ou, pour un corps, touche ou recouvre, à un instant autre que l'instant initial du pas ; la
    /// portion retenue est la première où cela arrive (R2). Une unité déjà visible n'est pas « rencontrée » : elle
    /// relève du maintien. Aucun préfiltre (voir <see cref="PhysicalDetection"/>).
    /// </summary>
    private static List<RevealedUnit> Encounters(
        BattleState current, UnitBody body, UnitState start, StepOutcome accepted, HashSet<UnitId> visibleBefore)
    {
        int width = current.Map.CellWidthMm;
        var encountered = new List<RevealedUnit>();
        foreach (BattleUnit other in current.Units.Where(other => other.Side != Side.Player && !visibleBefore.Contains(other.Id)))
        {
            // Première portion parmi les parties du volume réel (une au neutre, deux en penché).
            StepPortion? first = BodyGeometry.Of(other, width).Footprints
                .Select(shape => PhysicalDetection.FirstMeeting(width, body, start, accepted, shape))
                .Min();
            if (first is StepPortion portion)
            {
                encountered.Add(new RevealedUnit(BattleState.Describe(other, null, [KnowledgeBasis.Encounter]), portion));
            }
        }

        return encountered;
    }

    /// <summary>
    /// Révélation par blocage d'un pas refusé (M6-C12). (a) 1Q-QF1 : si le coût réel du pas, calculé même quand la
    /// carte ou une unité refuse déjà le pas (A9), dépasse les TU ou l'énergie du marcheur, rien n'est révélé. (b) Sinon,
    /// toutes les unités cachées qui bloquent la première portion physiquement bloquée sont révélées, sans ordre entre
    /// elles (rendues dans l'ordre canonique), et aucune autre, même quand la carte bloque aussi cette portion.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Pas refusé, payable, sans portion bloquée : contradiction avec les contrôles de MEC-0003, jamais attendue.
    /// </exception>
    private static List<RevealedUnit> Obstructed(
        BattleState current,
        UnitBody body,
        UnitState start,
        StepOutcome refused,
        Direction heading,
        Direction? passage,
        IReadOnlyList<(BattleUnit Unit, ConvexPolygon Shape)> others)
    {
        if (refused.Cost is StepCost cost && (cost.Tu > start.Tu || cost.Energy > start.Energy))
        {
            return [];
        }

        (StepPortion Portion, IReadOnlyList<BattleUnit> Blockers) blocked =
            PhysicalDetection.FirstBlockedPortion(current.Map, body, start, refused.Direction, heading, passage, others)
            ?? throw new InvalidOperationException(
                $"Pas {refused.Direction} refusé ({refused.Refusal}), payable, sans portion physiquement bloquée : contradiction.");
        return blocked.Blockers
            .Where(blocker => !current.IsVisibleToPlayer(blocker))
            .Select(blocker => new RevealedUnit(BattleState.Describe(blocker, null, [KnowledgeBasis.Obstruction]), blocked.Portion))
            .ToList();
    }

    /// <summary>
    /// Résultat communiqué d'un pas (M6-C16) : l'évaluation de MEC-0003 du même pas (même passage imposé, mêmes
    /// ressources) contre la carte et les seules unités conscientes visibles du Joueur après la mise à jour de ce pas.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Pas accepté : les unités visibles sont des unités réelles, à leurs positions réelles, donc un sous-ensemble des
    /// obstacles réels ; tout contrôle réussi sur l'état réel réussit sur la vue, et un demi-tour, horaire s'il est
    /// libre en réalité, l'est aussi sur la vue. Le pas communiqué est donc le pas réel (même coût, sens, passage et
    /// état) ; on le vérifie ici.
    /// </para>
    /// <para>
    /// Pas refusé : c'est toujours un refus. Cas (b) : la première portion physiquement bloquée l'est par la carte,
    /// connue (B-7), ou par des unités conscientes visibles ou révélées à ce pas, toutes visibles après lui ; l'ordre
    /// des contrôles de MEC-0003 (case d'arrivée, rotation, passage) suit l'ordre physique des portions, à la case
    /// d'arrivée près, qui relève de la carte ; un contrôle qui échoue sur l'état réel échoue donc aussi sur la vue, au
    /// même rang : même motif. Cas (a), coût supérieur aux TU ou à l'énergie : si le refus réel tient à la carte ou à des
    /// unités visibles, même motif ; s'il tient à une unité restée cachée, les contrôles physiques réussissent sur la
    /// vue et le Joueur reçoit « TU insuffisantes » ou « énergie insuffisante ». Une évaluation sur la vue qui
    /// accepterait le pas contredirait ce raisonnement : elle lève une exception, sans autre comportement de repli.
    /// </para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">Le pas communiqué contredit le pas réel.</exception>
    private static StepOutcome Communicated(
        BattleState next,
        BattleUnit walker,
        UnitState start,
        Direction direction,
        Direction? passage,
        StepOutcome real,
        Dictionary<string, MovementModel> knownModels)
    {
        List<BattleUnit> known = next.Units
            .Where(other => other.Id != walker.Id)
            .Select(other => next.AsKnownTo(Side.Player, other))
            .OfType<BattleUnit>()
            .Where(other => other.Condition.IsConscious())
            .ToList();
        string key = string.Join("\n", known.Select(other => other.Id.Value));
        if (!knownModels.TryGetValue(key, out MovementModel? model))
        {
            model = Model(next, walker, known.Select(other => BodyGeometry.Of(other, next.Map.CellWidthMm)));
            knownModels.Add(key, model);
        }

        StepOutcome told = model.EvaluateStep(start, direction, passage);
        if (real.Accepted)
        {
            return told == real
                ? real
                : throw new InvalidOperationException($"Pas accepté {direction} : le pas communiqué ({told.Message}) diffère du pas réel.");
        }

        return told.Accepted
            ? throw new InvalidOperationException($"Pas {direction} refusé ({real.Refusal}) mais admis sur la vue du Joueur : contradiction.")
            : told;
    }

    private static HashSet<UnitId> VisibleNonPlayer(BattleState state) =>
        state.Units.Where(unit => unit.Side != Side.Player && state.IsVisibleToPlayer(unit)).Select(unit => unit.Id).ToHashSet();

    private static int IndexOf(IReadOnlyList<BattleUnit> units, UnitId unit)
    {
        for (int index = 0; index < units.Count; index++)
        {
            if (units[index].Id == unit)
            {
                return index;
            }
        }

        throw new InvalidOperationException($"Unité {unit} absente de la bataille.");
    }

    private static UnitState StartOf(BattleUnit walker) =>
        new(walker.Position, walker.Orientation, walker.Resources.Tu, walker.Resources.Energy);

    /// <summary>Modèle de planification : obstacles fixes et unités conscientes de la vue du Joueur, sauf le marcheur.</summary>
    private static MovementModel PlanningModel(BattleState state, BattleUnit walker)
    {
        IEnumerable<BodyGeometry> known = state.ViewOf(Side.Player).Units
            .Where(other => other.Id != walker.Id && other.Condition.IsConscious())
            .Select(other => BodyGeometry.Of(other, state.Map.CellWidthMm));
        return Model(state, walker, known);
    }

    /// <summary>Modèle d'exécution : obstacles fixes et unités conscientes réelles, sauf le marcheur.</summary>
    private static MovementModel RealModel(BattleState state, BattleUnit walker)
    {
        IEnumerable<BodyGeometry> real = state.Units
            .Where(other => other.Id != walker.Id && other.Condition.IsConscious())
            .Select(other => BodyGeometry.Of(other, state.Map.CellWidthMm));
        return Model(state, walker, real);
    }

    /// <summary>
    /// Modèle du mode de déplacement de l'unité (<see cref="ModeOf"/>) : marche ou marche basse de MEC-0003 avec leur barème,
    /// reptation à orientation conservée avec le barème du profil (MEC-0009, M9-C03). Précondition : la posture a un mode.
    /// </summary>
    private static MovementModel Model(BattleState state, BattleUnit walker, IEnumerable<BodyGeometry> occupants)
    {
        BattleActions.RequireNeutral(walker);
        var others = UnitOccupants.Of(occupants, walker.Body, state.Map.CellWidthMm);
        return ModeOf(state, walker) switch
        {
            LocomotionMode.Walk => new MovementModel(state.Map, state.MovementRules!, walker.Body, others),
            LocomotionMode.LowWalk => new MovementModel(state.Map, walker.Profile!.KneelingWalk!, walker.Body, others),
            LocomotionMode.Crawl => new MovementModel(state.Map, walker.Profile!.ProneCrawl!, walker.Body, others),
            _ => throw new InvalidOperationException($"L'unité {walker.Id} n'a pas de mode de déplacement dans sa posture."),
        };
    }
}
