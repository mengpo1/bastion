using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Movement;

/// <summary>
/// Marche sur terrain plat (MEC-0003) pour une carte, un barème et une emprise d'unité donnés.
/// Les calculs de zone et de chemin ne modifient rien ; un pas ne produit un nouvel état que si tous
/// ses contrôles réussissent (A9).
/// </summary>
public sealed class MovementModel
{
    private readonly StepGeometry _geometry;
    private readonly IStepOccupants? _occupants;
    private readonly CrawlRules? _crawl;
    private readonly Dictionary<(GridPosition Cell, Direction Orientation, Direction Step), StepPlan> _plans = new();

    public MovementModel(TacticalMap map, MovementRules rules, UnitBody body)
        : this(map, rules, body, null)
    {
    }

    /// <summary>
    /// Modèle dont les contrôles physiques d'un pas tiennent compte, en plus des obstacles fixes de la carte, des
    /// volumes d'occupants donnés (MEC-0006, tranche I2). Sans occupant, il est identique au modèle public.
    /// </summary>
    internal MovementModel(TacticalMap map, MovementRules rules, UnitBody body, IStepOccupants? occupants)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        Body = body ?? throw new ArgumentNullException(nameof(body));
        _geometry = new StepGeometry(map, body);
        _occupants = occupants;
    }

    /// <summary>
    /// Modèle de la reptation (MEC-0009, M9-C03, tranche U2) : l'unité translate son volume sans le tourner. Son orientation
    /// est conservée à chaque pas : aucune rotation préparatoire, translations au cap de l'unité, état d'arrivée de même
    /// orientation ; le coût d'un pas suit sa direction relative à cette orientation (<see cref="CrawlRules"/>). Trajets,
    /// passages en L (A2, A3), ordre des contrôles, refus atomiques et occupants sont ceux de la marche. Ici,
    /// <see cref="Rules"/> désigne le barème des pas vers l'avant ; le coût de chaque pas est celui de <paramref name="crawl"/>.
    /// </summary>
    internal MovementModel(TacticalMap map, CrawlRules crawl, UnitBody body, IStepOccupants? occupants)
        : this(map, (crawl ?? throw new ArgumentNullException(nameof(crawl))).Forward, body, occupants)
    {
        _crawl = crawl;
    }

    public TacticalMap Map { get; }

    public MovementRules Rules { get; }

    public UnitBody Body { get; }

    /// <summary>
    /// Cap de l'unité pendant un pas dans la direction <paramref name="direction"/>, et à son arrivée, depuis l'orientation
    /// <paramref name="orientation"/> : la direction du pas pour la marche, orientée vers le pas engagé (Q4.17, A2) ;
    /// l'orientation inchangée pour la reptation (M9-C03).
    /// </summary>
    internal Direction HeadingOf(Direction orientation, Direction direction) => _crawl is null ? direction : orientation;

    /// <summary>
    /// Crée l'état d'une unité après avoir vérifié qu'il est admissible : case de la carte, non
    /// infranchissable, ressources positives ou nulles, emprise au repos sans chevauchement.
    /// </summary>
    public UnitState CreateState(GridPosition position, Direction orientation, int tu, int energy)
    {
        if (!Map.Contains(position))
        {
            throw new ArgumentException($"Position initiale non admissible : la case {position} est hors de la carte.", nameof(position));
        }

        if (Map.IsBlocked(position))
        {
            throw new ArgumentException($"Position initiale non admissible : la case {position} est infranchissable.", nameof(position));
        }

        if (tu < 0 || energy < 0)
        {
            throw new ArgumentException($"Les TU et l'énergie ne peuvent pas être négatives ; reçu : {tu} TU, {energy} d'énergie.", nameof(tu));
        }

        if (!_geometry.RestIsFree(position, orientation))
        {
            throw new ArgumentException(
                $"Position initiale non admissible : en {position}, orientée {orientation}, l'emprise de l'unité chevauche un obstacle.",
                nameof(position));
        }

        return new UnitState(position, orientation, tu, energy);
    }

    /// <summary>
    /// Évalue un pas depuis l'état donné, sans le modifier. Tous les contrôles (rotation, passage,
    /// coût réel et ressources) précèdent toute modification : si l'un échoue, l'état rendu est
    /// l'état initial, inchangé (A9).
    /// </summary>
    public StepOutcome EvaluateStep(UnitState state, Direction direction) => EvaluateStep(state, direction, null);

    /// <summary>
    /// Évalue un pas comme <see cref="EvaluateStep(UnitState, Direction)"/>. Si <paramref name="requiredPassage"/> est
    /// donné, le pas diagonal n'emprunte que ce passage, retenu par une planification antérieure, sans repli sur
    /// l'autre (A-6 de MEC-0006) ; la rotation, puis ce passage, puis le coût et les ressources sont contrôlés dans
    /// l'ordre habituel.
    /// </summary>
    internal StepOutcome EvaluateStep(UnitState state, Direction direction, Direction? requiredPassage)
    {
        ArgumentNullException.ThrowIfNull(state);
        StepPlan plan = requiredPassage is null
            ? PlanStep(state.Position, state.Orientation, direction)
            : ComputeStepPlan(state.Position, state.Orientation, direction, requiredPassage);
        if (plan.Refusal != StepRefusal.None)
        {
            return new StepOutcome(direction, plan.Refusal, plan.Cost, RotationSense.None, null, state);
        }

        StepCost cost = plan.Cost!.Value;
        if (cost.Tu > state.Tu)
        {
            return new StepOutcome(direction, StepRefusal.InsufficientTu, cost, RotationSense.None, null, state);
        }

        if (cost.Energy > state.Energy)
        {
            return new StepOutcome(direction, StepRefusal.InsufficientEnergy, cost, RotationSense.None, null, state);
        }

        UnitState next = state with
        {
            Position = state.Position.Step(direction),
            Orientation = HeadingOf(state.Orientation, direction),
            Tu = state.Tu - cost.Tu,
            Energy = state.Energy - cost.Energy,
        };
        return new StepOutcome(direction, StepRefusal.None, cost, plan.Rotation, plan.Passage, next);
    }

    /// <summary>Zone atteignable et meilleurs chemins depuis l'état donné (Z1, G3, G4, Q4.16). Ne modifie rien.</summary>
    public Reachability ComputeReachability(UnitState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return PathSearch.Run(this, state);
    }

    /// <summary>
    /// Exécute un chemin pas à pas. Le premier pas refusé arrête l'ordre, sans nouveau calcul de
    /// chemin (Q3.4, Q4.21) ; les pas déjà exécutés gardent leurs effets et leurs coûts (A9).
    /// Le coût de chaque pas est son coût réel sur cette carte (M-05).
    /// </summary>
    public PathOutcome ExecutePath(UnitState state, IReadOnlyList<Direction> path) => ExecutePath(state, path, null);

    /// <summary>
    /// Exécute un chemin comme <see cref="ExecutePath(UnitState, IReadOnlyList{Direction})"/>. Si
    /// <paramref name="passages"/> est donné, il porte, pour chaque pas, le passage diagonal retenu par la
    /// planification, ou <c>null</c> pour un pas orthogonal ; chaque pas diagonal n'emprunte que ce passage.
    /// </summary>
    internal PathOutcome ExecutePath(UnitState state, IReadOnlyList<Direction> path, IReadOnlyList<Direction?>? passages)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(path);
        if (passages is not null && passages.Count != path.Count)
        {
            throw new ArgumentException("Un passage, ou null, est attendu pour chaque pas du chemin.", nameof(passages));
        }

        var outcomes = new List<StepOutcome>();
        UnitState current = state;
        for (int index = 0; index < path.Count; index++)
        {
            StepOutcome outcome = EvaluateStep(current, path[index], passages?[index]);
            outcomes.Add(outcome);
            if (!outcome.Accepted)
            {
                break;
            }

            current = outcome.State;
        }

        return new PathOutcome(current, outcomes);
    }

    /// <summary>
    /// Ordre vers une destination : refusé si elle n'appartient pas à la zone atteignable (Z1) ; sinon,
    /// exécution du chemin choisi selon G4 et Q4.16.
    /// </summary>
    public OrderOutcome ExecuteOrder(UnitState state, GridPosition destination)
    {
        Reachability reachability = ComputeReachability(state);
        if (!reachability.TryGetPath(destination, out PlannedPath? path))
        {
            return new OrderOutcome(destination, null, null, state);
        }

        PathOutcome execution = ExecutePath(state, path.Steps);
        return new OrderOutcome(destination, path, execution, execution.FinalState);
    }

    /// <summary>Contrôles d'un pas qui ne dépendent pas des ressources, mis en cache par carte.</summary>
    internal StepPlan PlanStep(GridPosition from, Direction orientation, Direction direction)
    {
        var key = (from, orientation, direction);
        if (!_plans.TryGetValue(key, out StepPlan? plan))
        {
            plan = ComputeStepPlan(from, orientation, direction);
            _plans[key] = plan;
        }

        return plan;
    }

    /// <summary>
    /// Contrôles d'un pas, dans l'ordre de MEC-0003. Pour un pas diagonal, <paramref name="requiredPassage"/>, s'il est
    /// donné, est le seul passage essayé ; sinon les deux le sont, dans l'ordre de priorité (A3).
    /// </summary>
    private StepPlan ComputeStepPlan(GridPosition from, Direction orientation, Direction direction, Direction? requiredPassage = null)
    {
        if (requiredPassage is Direction required
            && (!direction.IsDiagonal() || (required != direction.Passages().First && required != direction.Passages().Second)))
        {
            throw new ArgumentException(
                $"Le passage imposé {required} n'est pas l'un des deux passages du pas {direction}.", nameof(requiredPassage));
        }

        GridPosition to = from.Step(direction);
        if (!Map.Contains(to))
        {
            return StepPlan.Refused(StepRefusal.OutsideMap, null);
        }

        StepCost cost = _crawl?.CostOf(orientation, direction, Map.TerrainAt(to)) ?? Rules.CostOf(direction, Map.TerrainAt(to));
        if (Map.IsBlocked(to))
        {
            return StepPlan.Refused(StepRefusal.ArrivalBlocked, cost);
        }

        // 1. Rotation vers le pas engagé (Q4.17), au centre de la case de départ (A5, A7). La reptation conserve son
        // orientation (M9-C03) : son cap est l'orientation de départ, et aucune rotation n'a lieu.
        Direction heading = HeadingOf(orientation, direction);
        RotationSense rotation = RotationSense.None;
        int eighths = RotationRules.ClockwiseEighths(orientation, heading);
        if (eighths == 4)
        {
            bool clockwiseFree = RotationIsFree(from, orientation, heading, RotationSense.Clockwise);
            bool counterClockwiseFree = !clockwiseFree
                && RotationIsFree(from, orientation, heading, RotationSense.CounterClockwise);
            RotationSense? chosen = RotationRules.ChooseHalfTurn(clockwiseFree, counterClockwiseFree);
            if (chosen is null)
            {
                return StepPlan.Refused(StepRefusal.RotationBlocked, cost);
            }

            rotation = chosen.Value;
        }
        else if (eighths != 0)
        {
            // Rotation de 45°, 90° ou 135° : du côté le plus court (A5).
            rotation = eighths < 4 ? RotationSense.Clockwise : RotationSense.CounterClockwise;
            if (!RotationIsFree(from, orientation, heading, rotation))
            {
                return StepPlan.Refused(StepRefusal.RotationBlocked, cost);
            }
        }

        // 2. Passage et volume le long du trajet (G1, A2, A3), au cap du pas : le volume réel, décalé s'il l'est, est
        // translaté sans tourner, le long de côtés de case seulement.
        if (!direction.IsDiagonal())
        {
            if (Map.WallBetween(from, direction) is not null)
            {
                return StepPlan.Refused(StepRefusal.WallOnEdge, cost);
            }

            return TranslationIsFree(from, to, heading)
                ? StepPlan.Admitted(cost, rotation, null)
                : StepPlan.Refused(StepRefusal.VolumeCollision, cost);
        }

        (Direction first, Direction second) = direction.Passages();
        Direction[] passages = requiredPassage is Direction only ? [only] : [first, second];
        foreach (Direction passage in passages)
        {
            if (PassageIsPracticable(from, passage, to, heading))
            {
                return StepPlan.Admitted(cost, rotation, passage);
            }
        }

        return StepPlan.Refused(StepRefusal.NoPracticablePassage, cost);
    }

    /// <summary>
    /// Passage orthogonal d'un pas diagonal : ouvert au sens de S3 et N2 (case intermédiaire franchissable,
    /// aucun mur sur les deux arêtes traversées), puis libre au sens physique sur tout le trajet en L,
    /// l'unité gardant le cap <paramref name="heading"/> : orientée vers le pas engagé pour la marche (ARB-A, G1, A2),
    /// son orientation de départ pour la reptation (M9-C03).
    /// </summary>
    private bool PassageIsPracticable(GridPosition from, Direction passage, GridPosition to, Direction heading)
    {
        GridPosition middle = from.Step(passage);
        if (!Map.Contains(middle) || Map.IsBlocked(middle))
        {
            return false;
        }

        Direction secondLeg = DirectionBetween(middle, to);
        if (Map.WallBetween(from, passage) is not null || Map.WallBetween(middle, secondLeg) is not null)
        {
            return false;
        }

        return TranslationIsFree(from, middle, heading) && TranslationIsFree(middle, to, heading);
    }

    /// <summary>
    /// Rotation au centre de la case libre des obstacles fixes (A5, A7), puis des occupants s'il y en a : les deux
    /// contrôles sont faits au même point de l'ordre des contrôles.
    /// </summary>
    private bool RotationIsFree(GridPosition cell, Direction from, Direction to, RotationSense sense) =>
        _geometry.RotationIsFree(cell, from, to, sense)
        && (_occupants is null || _occupants.RotationIsFree(cell, from, to, sense));

    /// <summary>Translation d'une case à une voisine orthogonale libre des obstacles fixes (A2), puis des occupants.</summary>
    private bool TranslationIsFree(GridPosition from, GridPosition to, Direction heading) =>
        _geometry.TranslationIsFree(from, to, heading)
        && (_occupants is null || _occupants.TranslationIsFree(from, to, heading));

    private static Direction DirectionBetween(GridPosition from, GridPosition to) =>
        (to.Column - from.Column, to.Row - from.Row) switch
        {
            (0, -1) => Direction.N,
            (1, 0) => Direction.E,
            (0, 1) => Direction.S,
            (-1, 0) => Direction.W,
            _ => throw new InvalidOperationException($"Les cases {from} et {to} ne sont pas voisines orthogonales."),
        };
}

/// <summary>
/// Volumes mobiles qui s'ajoutent aux obstacles fixes de la carte dans les contrôles physiques d'un pas (MEC-0006,
/// tranche I2 : volumes réels d'autres unités). Le modèle les interroge aux mêmes points que les obstacles fixes,
/// pour le volume de son unité, ancrée sur ses cases ; un contact sans chevauchement est libre (Q4.2, A-5).
/// </summary>
internal interface IStepOccupants
{
    /// <summary>La rotation au centre de <paramref name="cell"/>, de <paramref name="from"/> à <paramref name="to"/> dans le sens donné, est-elle libre ?</summary>
    bool RotationIsFree(GridPosition cell, Direction from, Direction to, RotationSense sense);

    /// <summary>La translation de <paramref name="from"/> à la case voisine orthogonale <paramref name="to"/>, orientée selon <paramref name="heading"/>, est-elle libre ?</summary>
    bool TranslationIsFree(GridPosition from, GridPosition to, Direction heading);
}

/// <summary>Contrôles d'un pas indépendants des ressources : refus éventuel, coût réel, rotation, passage.</summary>
internal sealed record StepPlan(StepRefusal Refusal, StepCost? Cost, RotationSense Rotation, Direction? Passage)
{
    public static StepPlan Refused(StepRefusal refusal, StepCost? cost) => new(refusal, cost, RotationSense.None, null);

    public static StepPlan Admitted(StepCost cost, RotationSense rotation, Direction? passage) => new(StepRefusal.None, cost, rotation, passage);
}
