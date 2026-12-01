using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Marche multi-unités, occupants connus (MEC-0006, tranche I2 : M6-C09 à M6-C11). La recherche de chemin, les coûts,
/// les rotations et le choix des passages sont ceux de MEC-0003 (<see cref="MovementModel"/>, A-3) : le modèle reçoit
/// seulement, en plus des obstacles fixes, les volumes réels des autres unités conscientes (<see cref="UnitOccupants"/>).
/// La planification (zone, chemin, passages) n'utilise que la vue du Joueur ; l'exécution contrôle chaque pas sur l'état
/// réel (QO-16, M6-I09).
/// </summary>
internal static class BattleWalk
{
    internal static ReachableZone Zone(BattleState state, UnitId unit)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new ReachableZone(unit, refusal, null);
        }

        BattleUnit walker = state.Units.Single(candidate => candidate.Id == unit);
        return new ReachableZone(unit, refusal, PlanningModel(state, walker).ComputeReachability(StartOf(walker)));
    }

    internal static WalkResult Order(BattleState state, UnitId unit, GridPosition destination)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new WalkResult(state, unit, destination, refusal, null);
        }

        BattleUnit walker = state.Units.Single(candidate => candidate.Id == unit);
        UnitState start = StartOf(walker);
        MovementModel planning = PlanningModel(state, walker);
        if (!planning.ComputeReachability(start).TryGetPath(destination, out PlannedPath? path))
        {
            // Z1 : aucun pas n'est tenté.
            return new WalkResult(state, unit, destination, BattleCommandRefusal.DestinationOutsideZone, null);
        }

        // Passages retenus par la planification, figés pour l'exécution (A-6) : ceux du plan de chaque pas du chemin.
        var passages = new List<Direction?>(path.Steps.Count);
        GridPosition cell = start.Position;
        Direction orientation = start.Orientation;
        foreach (Direction step in path.Steps)
        {
            passages.Add(planning.PlanStep(cell, orientation, step).Passage);
            cell = cell.Step(step);
            orientation = step;
        }

        PathOutcome execution = RealModel(state, walker).ExecutePath(start, path.Steps, passages);
        var order = new OrderOutcome(destination, path, execution, execution.FinalState);
        if (!execution.Steps.Any(step => step.Accepted))
        {
            return new WalkResult(state, unit, destination, BattleCommandRefusal.None, order);
        }

        UnitState final = execution.FinalState;
        BattleUnit moved = walker with
        {
            Position = final.Position,
            Orientation = final.Orientation,
            Resources = walker.Resources with { Tu = final.Tu, Energy = final.Energy },
        };
        var units = new ValueList<BattleUnit>(state.Units.Select(candidate => candidate.Id == unit ? moved : candidate));
        BattleState next = state.With(units, state.Turn, state.ActiveSide, state.Status, state.Suspension);
        return new WalkResult(next, unit, destination, BattleCommandRefusal.None, order);
    }

    /// <summary>
    /// Refus d'un ordre de marche, dans cet ordre : absence de barème (motif qui ne dépend que d'elle) ; refus de la
    /// sélection (M6-C07 : bataille non commencée ou suspendue, unité inconnue, d'un autre camp ou non apte) ; posture
    /// non debout (B-8), sans redressement automatique (1Q-T1).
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

        return state.Units.Single(candidate => candidate.Id == unit).Posture == Posture.Standing
            ? BattleCommandRefusal.None
            : BattleCommandRefusal.NotStanding;
    }

    private static UnitState StartOf(BattleUnit walker) =>
        new(walker.Position, walker.Orientation, walker.Resources.Tu, walker.Resources.Energy);

    /// <summary>Modèle de planification : obstacles fixes et unités conscientes de la vue du Joueur, sauf le marcheur.</summary>
    private static MovementModel PlanningModel(BattleState state, BattleUnit walker)
    {
        IEnumerable<(GridPosition, Direction, UnitBody)> known = state.ViewOf(Side.Player).Units
            .Where(other => other.Id != walker.Id && other.Condition.IsConscious())
            .Select(other => (other.Position, other.Orientation, new UnitBody(other.WidthMm, other.DepthMm, other.HeightMm)));
        return Model(state, walker, known);
    }

    /// <summary>Modèle d'exécution : obstacles fixes et unités conscientes réelles, sauf le marcheur.</summary>
    private static MovementModel RealModel(BattleState state, BattleUnit walker)
    {
        IEnumerable<(GridPosition, Direction, UnitBody)> real = state.Units
            .Where(other => other.Id != walker.Id && other.Condition.IsConscious())
            .Select(other => (other.Position, other.Orientation, other.Body));
        return Model(state, walker, real);
    }

    private static MovementModel Model(BattleState state, BattleUnit walker, IEnumerable<(GridPosition, Direction, UnitBody)> occupants) =>
        new(state.Map, state.MovementRules!, walker.Body, new UnitOccupants(occupants, walker.Body, state.Map.CellWidthMm));
}
