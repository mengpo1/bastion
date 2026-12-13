using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;
using static Bastion.Simulation.Tests.Battle.HiddenKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation de la tranche I3 de MEC-0006 (LOT-1S) : non-fuite (M6-C16) par la technique du jumeau, vues et
/// provenance (CT-07), déterminisme (CT-11) et parité avec MEC-0003 d'une bataille mono-unité (CT-12, non-régression
/// d'I2).
/// </summary>
/// <remarks>
/// <para>
/// <b>CT-13 — critères exclus ou ouverts, sans assertion positive.</b> Critères <c>X</c> du LOT-1K hors du premier
/// incrément, qu'aucun test d'I3 ne transforme en scénario exécutable : T1K-30 (aptitude acquise par transition), T1K-37
/// et T1K-74 (réveil), T1K-58 (surcharge), T1K-67 (obstruction pendant un pas déjà engagé : aucun événement n'est simulé
/// pendant un pas), T1K-77 (inaptitude par transition), T1K-89 (tir, IA active, posture, étage). Critères <c>O</c> :
/// T1K-45 (graines différentes : le test de déterminisme ci-dessous compare des exécutions identiques et des ordres
/// d'unités permutés, jamais des graines différentes) et T1K-48 (ciblage d'une unité neutre ou alliée : aucun ciblage
/// n'existe). PA1-39 est exclu (hors premier incrément : aucune obstruction ne cesse sans pas du Joueur). PA1-23 n'est
/// pas constructible pour un occupant conscient (contre-expertise du LOT-1P §9 : un contact maintenu sur un intervalle de
/// rotation exige un chevauchement) ; sa version avec un corps est dans <see cref="BattleHiddenAcceptanceTests"/>.
/// </para>
/// </remarks>
public class BattleHiddenNonLeakTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction S = Direction.S;
    private const Direction W = Direction.W;

    private static readonly DeclaredKnowledge[] TwinDeclared = [Declare(Side.Player, "D"), Declare(Side.Player, "N")];

    /// <summary>Unités communes aux deux jumeaux : quatre soldats (dont un agenouillé et un à 10 TU), deux unités déclarées.</summary>
    private static BattleUnitSetup[] Common =>
    [
        Soldier("P1", 0, 2, E),
        Soldier("P2", 1, 4, NE),
        Soldier("P3", 4, 1, E, Kneeling, posture: Posture.Kneeling),
        Soldier("P4", 0, 0, E, resources: Fixed(10, 100)),
        Foe("D", 6, 4, W),
        Corpse("N", 6, 1, N), // (6,1) : gabarit couché de 1 800 mm ancré par la tête, face au nord, de y = 1 350 à 3 150
    ];

    /// <summary>
    /// Unités cachées du jumeau A : Garde, à 900 mm de la ligne de P1 (PA1-17) et voisin du soldat agenouillé (PA1-45) ;
    /// Coin, dans la case du passage diagonal non retenu de P2 (PA1-41) ; Corps2, un corps à l'écart.
    /// </summary>
    private static BattleUnitSetup[] Hidden => [Foe("Garde", 3, 1, S), Foe("Coin", 2, 4, N), Corpse("Corps2", 5, 1, N)];

    private static string ZoneTrace(BattleState state, string id)
    {
        ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
        return Observe(zone) + string.Concat(zone.Cells.Select(cell => $" {cell}:{Observe(zone.PathTo(cell))}"));
    }

    /// <summary>
    /// M6-C16 et comportements 1 et 12 (côté simulation : toute la surface publique lue par le client) ; T1K-39,
    /// T1K-100 B en marche, CT-04, CT-09 (zone et chemins sur la vue autorisée) ; PA1-17, PA1-36 (aucun rayon de
    /// détection, aucune révélation passive) ; PA1-41 (unité dans le passage non retenu, sans contact : rien, pas de
    /// repli) ; PA1-45 et essai manuel 7 (soldat agenouillé voisin d'une unité cachée ; ordre trop lointain) : refus sans
    /// pas ni révélation. Deux batailles identiques, sauf trois unités cachées dans A : début, sélections, zones et tous
    /// leurs chemins, ordres, restitutions, messages, événements visibles et vues du Joueur sont identiques, tant
    /// qu'aucune règle ne révèle rien. Une commande visant une unité cachée reçoit la réponse d'une unité inexistante. Une
    /// révélation légitime ne change ensuite que ce qu'elle révèle.
    /// </summary>
    [Fact]
    public void M6C16_Behaviours1_12_T1K39_T1K100B_PA1_17_36_41_45_TwinBattles_HiddenUnitsChangeNoAnswerUntilRevealed()
    {
        TacticalMap map = OpenMap(7, 5);
        BattleProgress beginA = Begun(Walking(map, [.. Common, .. Hidden], TwinDeclared));
        BattleProgress beginB = Begun(Walking(map, Common, TwinDeclared));
        Assert.Equal(Observe(beginB), Observe(beginA));
        BattleState a = beginA.State;
        BattleState b = beginB.State;

        string[] ids = ["P1", "P2", "P3", "P4", "D", "N", "Garde", "Coin", "Corps2", "Inexistante"];
        foreach (string id in ids)
        {
            Assert.Equal(Observe(BattleRules.CheckSelection(b, Id(id))), Observe(BattleRules.CheckSelection(a, Id(id))));
            Assert.Equal(ZoneTrace(b, id), ZoneTrace(a, id));
        }

        foreach (string hidden in new[] { "Garde", "Coin", "Corps2" })
        {
            SelectionResult selection = BattleRules.CheckSelection(a, Id(hidden));
            SelectionResult nothing = BattleRules.CheckSelection(a, Id("Inexistante"));
            Assert.Equal(BattleCommandRefusal.UnknownUnit, selection.Refusal);
            Assert.Equal(nothing.Message.Replace("Inexistante", "?", StringComparison.Ordinal), selection.Message.Replace(hidden, "?", StringComparison.Ordinal));
        }

        (string Unit, GridPosition Destination, BattleCommandRefusal Refusal)[] orders =
        [
            ("P1", At(3, 2), BattleCommandRefusal.None),
            ("P2", At(2, 3), BattleCommandRefusal.None),
            ("P3", At(4, 0), BattleCommandRefusal.NotStanding),
            ("P4", At(6, 0), BattleCommandRefusal.DestinationOutsideZone),
            ("Garde", At(3, 0), BattleCommandRefusal.UnknownUnit),
            ("Inexistante", At(3, 0), BattleCommandRefusal.UnknownUnit),
            ("D", At(5, 4), BattleCommandRefusal.NotOwnUnit),
        ];
        foreach ((string unit, GridPosition destination, BattleCommandRefusal refusal) in orders)
        {
            WalkResult walkA = Order(a, unit, destination);
            WalkResult walkB = Order(b, unit, destination);
            Assert.Equal(refusal, walkA.Refusal);
            Assert.Equal(Observe(walkB), Observe(walkA));
            Assert.All(walkA.Steps, step => Assert.Empty(step.Encountered));
            a = walkA.State;
            b = walkB.State;
        }

        Assert.Equal([E, E, E], Order(beginA.State, "P1", At(3, 2)).Order!.Path!.Steps);
        Assert.Equal(N, Order(beginA.State, "P2", At(2, 3)).Steps[0].Passage);

        BattleProgress phaseA = BattleRules.EndPlayerPhase(a);
        BattleProgress phaseB = BattleRules.EndPlayerPhase(b);
        Assert.Equal(Observe(phaseB), Observe(phaseA));
        Assert.Equal("D[Declared] N[Declared]", Known(phaseA.State));

        // La révélation de Garde par P1 ne change que ce qu'elle révèle.
        WalkResult revealA = Order(phaseA.State, "P1", At(3, 0));
        WalkResult walkedB = Order(phaseB.State, "P1", At(3, 0));
        Assert.Equal(["Garde@FirstTranslation"], Blocked(Assert.Single(revealA.Steps)));
        Assert.True(walkedB.Order!.Execution!.Completed);
        Assert.Equal("D[Declared] Garde[Obstruction] N[Declared]", Known(revealA.State));
        Assert.Equal("D[Declared] N[Declared]", Known(walkedB.State));
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.CheckSelection(revealA.State, Id("Garde")).Refusal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(walkedB.State, Id("Garde")).Refusal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(revealA.State, Id("Coin")).Refusal);
    }

    /// <summary>
    /// CT-07 et M6-I09 : un même état physique vu selon deux connaissances autorisées (Garde déclaré ou caché) donne
    /// des zones et des chemins propres à chaque vue, l'état réel restant identique ; l'exécution contrôle l'état réel
    /// dans les deux cas (T1K-39 ; QO-16).
    /// </summary>
    [Fact]
    public void CT07_SamePhysicalState_DifferentAuthorizedViews_GiveDifferentPlans()
    {
        BattleUnitSetup[] units = [Soldier("P1", 0, 2, E), Foe("Garde", 3, 2, W)];
        BattleState hidden = Start(OpenMap(7, 5), units);
        BattleState declared = Start(OpenMap(7, 5), units, Declare(Side.Player, "Garde"));
        Assert.Equal(Observe(hidden.Units), Observe(declared.Units));

        ReachableZone blind = BattleRules.ComputeReachableZone(hidden, Id("P1"));
        ReachableZone informed = BattleRules.ComputeReachableZone(declared, Id("P1"));
        Assert.True(blind.Contains(At(3, 2)));
        Assert.False(informed.Contains(At(3, 2)));
        Assert.Equal([E, E, E, E, E], blind.PathTo(At(5, 2))!.Steps);
        PlannedPath detour = informed.PathTo(At(5, 2))!;
        Assert.DoesNotContain(At(3, 2), Cells(At(0, 2), detour.Steps));
        Assert.Equal(24, detour.Tu);

        Assert.False(Order(hidden, "P1", At(5, 2)).Order!.Execution!.Completed);
        Assert.True(Order(declared, "P1", At(5, 2)).Order!.Execution!.Completed);
    }

    /// <summary>
    /// CT-11 (QO-13) : deux exécutions identiques d'une même suite de commandes, avec obstruction, rencontres,
    /// disparitions et changements de tour, donnent des sorties identiques, état interne compris ; une permutation de
    /// l'ordre des unités du scénario (essai proposé, non imposé) donne les mêmes résultats au sens des règles (unités
    /// révélées, rencontrées et disparues, positions, motifs, connaissances), comparés sans ordre entre unités.
    /// T1K-45 (graines différentes) reste un critère <c>O</c> sans assertion.
    /// </summary>
    [Fact]
    public void CT11_SameInputsGiveSameOutputs_PermutedUnitOrderGivesSameRuleOutcomes()
    {
        BattleUnitSetup[] units =
        [
            Soldier("P1", 0, 2, E), Soldier("P2", 1, 0, E), Soldier("P3", 3, 3, E),
            Foe("Garde", 3, 2, W), Corpse("Corps", 2, 0, E), Foe("Longe", 5, 2, E, Wide),
        ];
        Assert.Equal(Script(units, full: true), Script(units, full: true));
        Assert.Equal(Script(units, full: false), Script([.. units.Reverse()], full: false));
    }

    private static List<string> Script(BattleUnitSetup[] units, bool full)
    {
        var trace = new List<string>();
        BattleState state = Start(OpenMap(7, 5), units);
        (string Unit, GridPosition Destination)[] orders =
        [
            ("P1", At(5, 2)), ("P2", At(3, 0)), ("P3", At(5, 3)), ("P2", At(5, 1)), ("P1", At(2, 1)), ("P3", At(6, 4)),
        ];
        foreach ((string unit, GridPosition destination) in orders)
        {
            WalkResult walk = Order(state, unit, destination);
            state = walk.State;
            // M7-C07 : le contact maintenu d'I3 (état interne Maintained) est remplacé par le contact au repos, porté avec la
            // vue par la perception de l'état ; la trace de l'état interne compare donc ses deux listes de paires.
            trace.Add(full ? Observe(walk) + Observe(state.Units) + Observe(state.Obstructions) + Observe(state.Perception.Contacts) + Observe(state.Perception.Sightings)
                : string.Join(" | ", walk.Steps.Select(step =>
                    $"{step.Outcome.Direction} {step.Outcome.Refusal} {step.Passage} {string.Join(",", Met(step))} {string.Join(",", Blocked(step))} {string.Join(",", Gone(step))}"))
                    + $" => {Known(state)} {string.Join(",", Sorted(state.ViewOf(Side.Player).Units.Where(u => u.Side == Side.Player).Select(u => $"{u.Id}{u.Position}{u.Orientation}")))}");
            if (unit == "P2")
            {
                BattleProgress phase = BattleRules.EndPlayerPhase(state);
                state = phase.State;
                trace.Add(full ? Observe(phase) + Observe(state.ViewOf(Side.Hostile)) + Observe(state.ViewOf(Side.Neutral)) : Known(state));
            }
        }

        return trace;
    }

    /// <summary>
    /// CT-12 et non-régression d'I2 : dans une bataille mono-unité, sans aucune unité cachée, chaque ordre est celui de
    /// MEC-0003 (<see cref="MovementModel.ExecuteOrder"/>) ; la restitution ne porte aucun événement de connaissance et le
    /// message garde exactement le format d'I2. Voie A4 (g) : sur une carte modifiée après la planification (case bloquée,
    /// mur, terrain très difficile), les pas communiqués, refus compris, sont ceux de
    /// <see cref="MovementModel.ExecutePath(UnitState, IReadOnlyList{Direction})"/> sur la carte réelle (aucune unité
    /// cachée : le motif communiqué est le motif réel).
    /// </summary>
    [Fact]
    public void CT12_MonoUnitBattleWithoutHiddenUnit_KeepsMEC0003AndI2Behaviour()
    {
        TacticalMap map = new TacticalMapBuilder(6, 5, CellMm)
            .AddWall(At(1, 0), E, WallType.Standard).Block(At(2, 2))
            .SetTerrain(At(3, 1), TerrainType.VeryDifficult).SetTerrain(At(1, 2), TerrainType.Difficult).Build();
        var model = new MovementModel(map, MovementRules.Initial, Std);
        BattleState state = Start(map, [Soldier("P", 0, 0, E)]);
        UnitState unit = model.CreateState(At(0, 0), E, 60, 100);
        foreach (GridPosition destination in new[] { At(4, 1), At(1, 3), At(5, 4), At(0, 0), At(5, 0) })
        {
            OrderOutcome expected = model.ExecuteOrder(unit, destination);
            WalkResult walk = Order(state, "P", destination);
            if (expected.Path is null)
            {
                Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, walk.Refusal);
                continue;
            }

            Assert.Equal(expected.Path.Steps, walk.Order!.Path!.Steps);
            Assert.Equal(expected.Execution!.Steps, walk.Order.Execution!.Steps);
            Assert.Equal(expected.FinalState, walk.Order.FinalState);
            Assert.All(walk.Steps, step => Assert.True(step.Encountered.Count + step.RevealedByObstruction.Count + step.Disappeared.Count == 0));
            StepOutcome[] done = expected.Execution.Steps.Where(step => step.Accepted).ToArray();
            Assert.Equal(
                $"P : {expected.Message} Pas exécutés : {done.Length} ; coût : {done.Sum(step => step.Cost!.Value.Tu)} TU, {done.Sum(step => step.Cost!.Value.Energy)} d'énergie.",
                walk.Message);
            state = walk.State;
            unit = expected.FinalState;
        }

        BattleState planned = Start(map, [Soldier("P", 0, 4, E, resources: Fixed(10, 100))]);
        TacticalMap[] modified =
        [
            new TacticalMapBuilder(6, 5, CellMm).AddWall(At(1, 0), E, WallType.Standard).Block(At(2, 2)).Block(At(2, 4)).Build(),
            new TacticalMapBuilder(6, 5, CellMm).AddWall(At(1, 0), E, WallType.Standard).Block(At(2, 2)).AddWall(At(1, 4), E, WallType.Standard).Build(),
            new TacticalMapBuilder(6, 5, CellMm).AddWall(At(1, 0), E, WallType.Standard).Block(At(2, 2)).SetTerrain(At(1, 4), TerrainType.VeryDifficult).Build(),
        ];
        StepRefusal[] refusals = [StepRefusal.ArrivalBlocked, StepRefusal.WallOnEdge, StepRefusal.InsufficientTu];
        for (int index = 0; index < modified.Length; index++)
        {
            BattleState executed = Start(modified[index], [Soldier("P", 0, 4, E, resources: Fixed(10, 100))]);
            WalkResult walk = ExecutedElsewhere(planned, executed, "P", At(2, 4));
            PathOutcome real = new MovementModel(modified[index], MovementRules.Initial, Std)
                .ExecutePath(new MovementModel(modified[index], MovementRules.Initial, Std).CreateState(At(0, 4), E, 10, 100), walk.Order!.Path!.Steps);
            Assert.Equal(real.Steps, walk.Order.Execution!.Steps);
            Assert.Equal(refusals[index], real.Refused!.Refusal);
            Assert.All(walk.Steps, step => Assert.True(step.Encountered.Count + step.RevealedByObstruction.Count + step.Disappeared.Count == 0));
        }
    }
}
