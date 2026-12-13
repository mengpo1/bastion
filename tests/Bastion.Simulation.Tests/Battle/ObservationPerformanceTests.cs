using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Performances de l'observation dans des situations représentatives (LOT-1T, contrat §5 ; mandat §13) : création, marche
/// de 8 à 10 pas, rotation et changement de posture, mesurées une fois chacune (premier appel compris, donc compilation à
/// la volée comprise) et écrites dans la sortie du test. Borne large, 2 s, pour la création, la rotation, le changement de
/// posture et l'exécution d'une marche au chemin déjà planifié, dont la perception fait l'essentiel du coût : le test ne
/// signale qu'une dérive grossière, de plusieurs ordres de grandeur ; il ne mesure pas finement. En particulier, il ne
/// détecte PAS qu'une mise à jour incrémentale soit remplacée par un recalcul complet à chaque pas (quelques dizaines de
/// millisecondes de plus sur ces cartes, relecture indépendante du LOT-1T) : l'égalité des deux calculs est gardée par
/// <see cref="ObservationParityTests"/>, et leurs coûts sont écrits dans la sortie du test dense. L'ordre de marche complet
/// est mesuré sans borne, comme dans <c>BattleHiddenDevelopmentTests.Timing_ZoneAndOrder_InTheHiddenBattle</c> : son coût
/// vient surtout de la planification de MEC-0003 (zone atteignable), inchangée par le lot ; en compilation Debug, sur
/// 30 × 30, elle dépasse déjà la seconde, et une borne de temps réel sur machine partagée rendrait le test instable
/// (constaté à l'intégration : 2 s dépassées sous charge).
/// </summary>
public class ObservationPerformanceTests(ITestOutputHelper output)
{
    private const long BoundMs = 2000;

    private T Measure<T>(string label, Func<T> command, bool bounded = true)
    {
        var watch = Stopwatch.StartNew();
        T result = command();
        watch.Stop();
        output.WriteLine($"{label} : {watch.Elapsed.TotalMilliseconds:F1} ms{(bounded ? string.Empty : " (sans borne)")}");
        if (bounded)
        {
            Assert.True(watch.ElapsedMilliseconds <= BoundMs, $"{label} : {watch.ElapsedMilliseconds} ms, au-delà de {BoundMs} ms.");
        }

        return result;
    }

    /// <summary>
    /// Scénario jouable : création ; marche de P1 de huit pas vers (0,9), sans découverte (oracle) ; rotation de P3 ; P4 debout.
    /// </summary>
    [Fact]
    public void Scenario_CreationWalkRotationAndPosture_WithinTheBound()
    {
        BattleScenario scenario = ObservationScenario.Build();
        BattleCreation creation = Measure("scénario, création", () => BattleRules.Create(scenario));
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        BattleState state = BattleRules.Begin(creation.State!).State;

        WalkResult walk = Measure("scénario, marche de P1 vers (0,9)", () => BattleRules.OrderWalk(state, Id("P1"), At(0, 9)), bounded: false);
        output.WriteLine($"  pas exécutés : {walk.Steps.Count}");
        Assert.Equal(8, walk.Steps.Count);
        UnitActionResult turn = Measure("scénario, rotation de P3 vers l'est", () => BattleRules.Rotate(walk.State, Id("P3"), Direction.E));
        Assert.True(turn.Accepted);
        UnitActionResult stand = Measure("scénario, P4 debout", () => BattleRules.ChangePosture(turn.State, Id("P4"), Posture.Standing));
        Assert.True(stand.Accepted);
    }

    /// <summary>
    /// Grande bataille : carte de 30 × 30, bâtiments en blocs pleins, caisses, un mur de clôture ; 12 soldats du Joueur, 12
    /// Hostiles et 2 Neutres, tous à profil « fantassin ». Création ; marche de neuf pas vers l'est ; demi-tour ; changement
    /// de posture.
    /// </summary>
    [Fact]
    public void LargeBattle_30x30_With12UnitsPerSide_WithinTheBound()
    {
        var builder = new TacticalMapBuilder(30, 30, 1500m);
        for (int column = 0; column < 30; column++)
        {
            for (int row = 0; row < 30; row++)
            {
                if (column % 6 == 3 && row % 6 is 2 or 3)
                {
                    builder.Block(At(column, row));
                }
                else if (column % 7 == 5 && row % 5 == 1)
                {
                    builder.Block(At(column, row), ObservationScenario.CrateHeightMm);
                }
            }
        }

        for (int column = 5; column <= 10; column++)
        {
            builder.AddWall(At(column, 12), Direction.S, WallType.Standard);
        }

        UnitProfile infantry = ObservationScenario.Infantry;
        var units = new List<BattleUnitSetup>();
        for (int index = 0; index < 12; index++)
        {
            units.Add(Member($"P{index:00}", Side.Player, 1, 2 + 2 * index, Direction.E, infantry));
            units.Add(Member($"H{index:00}", Side.Hostile, 28, 3 + 2 * index, Direction.W, infantry));
        }

        units.Add(Member("N1", Side.Neutral, 14, 10, Direction.S, infantry));
        units.Add(Member("N2", Side.Neutral, 16, 20, Direction.N, infantry));
        BattleScenario scenario = NewScenario(builder.Build(), units);

        BattleCreation creation = Measure("30 × 30, création", () => BattleRules.Create(scenario));
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        BattleState state = BattleRules.Begin(creation.State!).State;

        WalkResult walk = Measure("30 × 30, marche de P01 vers (10,4)", () => BattleRules.OrderWalk(state, Id("P01"), At(10, 4)), bounded: false);
        output.WriteLine($"  pas exécutés : {walk.Steps.Count} ; interruption : {walk.Interruption?.StepIndex.ToString() ?? "aucune"}");
        Assert.True(walk.Accepted, walk.Message);
        UnitActionResult turn = Measure("30 × 30, demi-tour de P05", () => BattleRules.Rotate(walk.State, Id("P05"), Direction.W));
        Assert.True(turn.Accepted);
        UnitActionResult kneel = Measure("30 × 30, P07 agenouillé", () => BattleRules.ChangePosture(turn.State, Id("P07"), Posture.Kneeling));
        Assert.True(kneel.Accepted);
    }

    /// <summary>
    /// Bataille dense (scénario de la relecture indépendante) : 30 × 30, caisses et blocs pleins réguliers, mur de clôture ;
    /// 12 soldats face à 12 Hostiles à courte distance, 2 Neutres, tous à champ de 360° : des dizaines de paires vues.
    /// Création ; calcul complet et mise à jour incrémentale de la perception (sans borne, pour comparaison) ; exécution
    /// d'une marche au chemin déjà planifié ; demi-tour ; changement de posture.
    /// </summary>
    [Fact]
    public void DenseBattle_360Degrees_ManyPairsSeen_WithinTheBound()
    {
        var builder = new TacticalMapBuilder(30, 30, 1500m);
        for (int column = 0; column < 30; column++)
        {
            for (int row = 0; row < 30; row++)
            {
                if (column % 4 == 2 && row % 4 == 2)
                {
                    builder.Block(At(column, row), ObservationScenario.CrateHeightMm);
                }
                else if (column % 6 == 4 && row % 5 == 3)
                {
                    builder.Block(At(column, row));
                }
            }
        }

        for (int column = 3; column <= 20; column++)
        {
            builder.AddWall(At(column, 14), Direction.S, WallType.Standard);
        }

        UnitProfile wide = ObservationScenario.Infantry with { FieldOfViewDegrees = 360 };
        var units = new List<BattleUnitSetup>();
        for (int index = 0; index < 12; index++)
        {
            units.Add(Member($"P{index:00}", Side.Player, 9 + (index % 4 * 2), 9 + (index / 4 * 2), (Direction)(index % 8), wide));
            units.Add(Member($"H{index:00}", Side.Hostile, 9 + (index % 4 * 2), 18 + (index / 4 * 2), (Direction)((index + 3) % 8), wide));
        }

        units.Add(Member("N1", Side.Neutral, 4, 14, Direction.S, wide));
        units.Add(Member("N2", Side.Neutral, 24, 15, Direction.N, wide));
        BattleScenario scenario = NewScenario(builder.Build(), units);

        BattleCreation creation = Measure("dense, création", () => BattleRules.Create(scenario));
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        BattleState state = BattleRules.Begin(creation.State!).State;
        output.WriteLine($"  paires vues : {state.Perception.Sightings.Count} ; contacts : {state.Perception.Contacts.Count}");
        Assert.True(state.Perception.Sightings.Count >= 20, "scénario dense : au moins vingt paires vues attendues.");
        Measure("dense, calcul complet de la perception", () => Perception.Compute(state.Map, state.Units), bounded: false);
        Measure("dense, mise à jour incrémentale (P05)", () => state.Perception.Update(state.Map, state.Units, Id("P05")), bounded: false);

        BattleWalk.WalkPlan plan = BattleWalk.Plan(state, Id("P05"), At(12, 7))!;
        WalkResult walk = Measure("dense, exécution d'une marche au chemin planifié", () => BattleWalk.Execute(state, Id("P05"), At(12, 7), plan));
        output.WriteLine($"  pas exécutés : {walk.Steps.Count}");
        Assert.True(walk.Accepted, walk.Message);
        Assert.NotEmpty(walk.Steps);
        UnitActionResult turn = Measure("dense, demi-tour de P05", () => BattleRules.Rotate(state, Id("P05"), Direction.NE));
        Assert.True(turn.Accepted, turn.Message);
        UnitActionResult kneel = Measure("dense, P06 agenouillé", () => BattleRules.ChangePosture(state, Id("P06"), Posture.Kneeling));
        Assert.True(kneel.Accepted, kneel.Message);
    }
}
