using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Mode de déplacement d'une unité, déduit de sa posture courante (MEC-0009, M9-C01) : un seul ordre de déplacement,
/// exécuté dans la posture, sans changement automatique de posture.
/// </summary>
public enum LocomotionMode
{
    /// <summary>Marche debout (MEC-0003).</summary>
    Walk,

    /// <summary>Marche basse, à genou, avec l'emprise agenouillée et le barème propre du profil (MEC-0009, M9-C02).</summary>
    LowWalk,

    /// <summary>
    /// Reptation, couchée : translation du volume couché, ancré par la tête, dans les huit directions, à orientation conservée,
    /// avec le barème du profil selon la direction relative du pas (MEC-0009, M9-C03, M9-C06).
    /// </summary>
    Crawl,
}

/// <summary>
/// Aperçu du trajet et du coût d'un ordre de marche (MEC-0009, M9-C07) : ce que le moteur exécuterait sur la
/// connaissance actuelle du Joueur, sans rien modifier ni révéler. Il est calculé par la planification même de l'ordre
/// (<see cref="BattleRules.OrderWalk"/>), sur la seule vue du Joueur : il n'anticipe ni une découverte, ni une
/// obstruction cachée, ni une interruption (M7-C08), et ne dépend d'aucune unité que le Joueur ne connaît pas
/// (M6-C16, M7-C10). Le client n'en recalcule aucune valeur.
/// </summary>
public sealed class WalkPreview
{
    internal WalkPreview(UnitId unit, GridPosition destination, BattleCommandRefusal refusal)
    {
        Unit = unit;
        Destination = destination;
        Refusal = refusal;
        Route = [];
        Cells = [];
    }

    internal WalkPreview(
        UnitId unit,
        GridPosition destination,
        Posture posture,
        LocomotionMode mode,
        BattleWalk.WalkPlan plan,
        GridPosition start,
        UnitResources resources,
        int forwardOffsetMm,
        int cellWidthMm)
    {
        PlannedPath path = plan.Path;
        IReadOnlyList<Direction?> passages = plan.Passages;
        Unit = unit;
        Destination = destination;
        Refusal = BattleCommandRefusal.None;
        Posture = posture;
        Mode = mode;
        Path = path;
        Passages = new ValueList<Direction?>(passages);
        var route = new List<GridPosition> { start };
        var cells = new List<GridPosition>();
        GridPosition cell = start;
        for (int index = 0; index < path.Steps.Count; index++)
        {
            if (passages[index] is Direction passage)
            {
                route.Add(cell.Step(passage));
            }

            cell = cell.Step(path.Steps[index]);
            route.Add(cell);
            cells.Add(cell);
        }

        Route = new ValueList<GridPosition>(route);
        Cells = new ValueList<GridPosition>(cells);
        TuRemaining = resources.Tu - path.Tu;
        EnergyRemaining = resources.Energy - path.Energy;
        FinalOrientation = plan.FinalOrientation;
        FinalBodyCenter = BattleRules.BodyCenter(destination, plan.FinalOrientation, forwardOffsetMm, cellWidthMm);
        FinalCells = BattleRules.UnitCells(destination, plan.FinalOrientation, forwardOffsetMm);
    }

    public UnitId Unit { get; }

    public GridPosition Destination { get; }

    /// <summary>Refus de l'ordre que l'exécution donnerait : mêmes motifs que <see cref="WalkResult.Refusal"/>, sans pas tenté.</summary>
    public BattleCommandRefusal Refusal { get; }

    public bool Accepted => Refusal == BattleCommandRefusal.None;

    /// <summary>Posture de l'unité, que l'ordre ne change pas ; <c>null</c> si l'aperçu est refusé.</summary>
    public Posture? Posture { get; }

    /// <summary>Mode de déplacement de cette posture ; <c>null</c> si l'aperçu est refusé.</summary>
    public LocomotionMode? Mode { get; }

    /// <summary>Chemin planifié, pas et coût total en TU et en énergie ; <c>null</c> si l'aperçu est refusé.</summary>
    public PlannedPath? Path { get; }

    /// <summary>
    /// Passage retenu pour chacun des pas du chemin, figé à la planification (A-6) : <c>null</c> pour un pas orthogonal,
    /// sinon la direction orthogonale de la première branche du « L » d'un pas diagonal. Vide si l'aperçu est refusé.
    /// </summary>
    public IReadOnlyList<Direction?> Passages { get; } = [];

    /// <summary>
    /// Cases traversées, de la case de départ à la destination, cases intermédiaires des pas diagonaux comprises : les
    /// diagonales se font en « L » (MEC-0003, A2, A3). Vide si l'aperçu est refusé.
    /// </summary>
    public IReadOnlyList<GridPosition> Route { get; }

    /// <summary>Case d'arrivée de chaque pas du chemin, dans l'ordre, la destination en dernier. Vide si l'aperçu est refusé.</summary>
    public IReadOnlyList<GridPosition> Cells { get; }

    /// <summary>TU qui resteraient à l'unité à l'arrivée ; 0 si l'aperçu est refusé.</summary>
    public int TuRemaining { get; }

    /// <summary>Énergie qui resterait à l'unité à l'arrivée ; 0 si l'aperçu est refusé.</summary>
    public int EnergyRemaining { get; }

    /// <summary>
    /// Orientation de l'unité à l'arrivée : celle du dernier pas pour la marche et la marche basse, qui orientent l'unité
    /// vers le pas engagé (Q4.17) sans supplément de TU ni d'énergie ; l'orientation de départ, conservée, pour la
    /// reptation (M9-C03) ; <c>null</c> si l'aperçu est refusé.
    /// </summary>
    public Direction? FinalOrientation { get; }

    /// <summary>
    /// Centre du volume de l'unité à l'arrivée, dans sa posture et son orientation finale, pour le dessin du volume prévu :
    /// même calcul que <see cref="BattleRules.BodyCenter(KnownUnit, int)"/> (centre de la destination, décalé le long de la
    /// face, en arrière pour un couché) ; <c>null</c> si l'aperçu est refusé.
    /// </summary>
    public GroundPoint? FinalBodyCenter { get; }

    /// <summary>
    /// Cases du volume de l'unité à l'arrivée, pour la lecture seulement, comme <see cref="BattleRules.UnitCells(KnownUnit)"/> :
    /// la destination, puis, pour un couché, la case de ses jambes. Aucune règle ne les lit. Vide si l'aperçu est refusé.
    /// </summary>
    public IReadOnlyList<GridPosition> FinalCells { get; } = [];

    /// <summary>Compte rendu, en français : posture, mode, nombre de pas, coût, ressources restantes et orientation finale.</summary>
    public string Message => Refusal switch
    {
        BattleCommandRefusal.None =>
            $"Aperçu de {Unit} vers {Destination} : {BattleRules.Label(Mode!.Value)} ({BattleRules.Label(Posture!.Value)}), "
            + $"{Path!.Steps.Count} pas, {Path.Tu} TU et {Path.Energy} d'énergie ; "
            + $"restant : {TuRemaining} TU, {EnergyRemaining} d'énergie ; orientation finale {FinalOrientation}.",
        BattleCommandRefusal.Suspended => $"Aperçu de {Unit} indisponible. {BattleRules.SuspendedMessage}",
        _ => $"Aperçu de {Unit} vers {Destination} indisponible : {BattleRules.RefusalReason(Refusal)}.",
    };
}
