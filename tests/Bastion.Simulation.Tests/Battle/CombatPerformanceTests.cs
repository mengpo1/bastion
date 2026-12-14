using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Mesures du combat de T1 (mandat LOT-1W, §19 ; critère « performance d'une évaluation de tir mesurée dans des situations
/// représentatives ») : aperçu d'un tir, calcul d'exposition et phase Hostile représentative. Les durées sont écrites dans
/// la sortie du test ; aucune borne de temps réel n'est imposée (machine partagée), seul le bon déroulement est vérifié.
/// Premier appel mesuré à part (compilation à la volée comprise), puis moyenne sur des appels répétés.
/// </summary>
public class CombatPerformanceTests(ITestOutputHelper output)
{
    private void Report(string label, Stopwatch first, Stopwatch repeated, int count) =>
        output.WriteLine(
            $"{label} : premier appel {first.Elapsed.TotalMilliseconds:F2} ms ; moyenne {repeated.Elapsed.TotalMilliseconds / count:F3} ms sur {count} appels");

    /// <summary>
    /// Ferme de la touche 0 : tireurs dans les trois postures, cibles derrière le muret, derrière la caisse, dans la cour et
    /// une cible exigeant un demi-tour ; aperçu du tir visé par l'API publique.
    /// </summary>
    [Fact]
    public void Measure_ShotPreview_AndExposure()
    {
        BattleState state = Start(Scenario(ObservationScenario.Map(),
        [
            Fighter("P1", Side.Player, 1, 1, Direction.E),
            Fighter("P2", Side.Player, 1, 7, Direction.E, Posture.Kneeling),
            Fighter("P3", Side.Player, 4, 9, Direction.W, Posture.Prone),
            Fighter("H1", Side.Hostile, 13, 1, Direction.S, Posture.Kneeling),
            Fighter("H2", Side.Hostile, 12, 7, Direction.W),
            Fighter("H3", Side.Hostile, 12, 4, Direction.W, Posture.Prone),
        ], [Declare(Side.Player, "H1"), Declare(Side.Player, "H2"), Declare(Side.Player, "H3")]));
        (string, string)[] pairs = [("P1", "H1"), ("P1", "H2"), ("P2", "H2"), ("P2", "H3"), ("P3", "H2"), ("P3", "H1")];

        var first = Stopwatch.StartNew();
        ShotPreview initial = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        first.Stop();
        Assert.Equal(BattleCommandRefusal.None, initial.Refusal);

        const int rounds = 100;
        var repeated = Stopwatch.StartNew();
        for (int round = 0; round < rounds; round++)
        {
            foreach ((string shooter, string target) in pairs)
            {
                Assert.NotNull(BattleRules.PreviewShot(state, Id(shooter), Id(target), FireMode.Aimed).Plan);
            }
        }

        repeated.Stop();
        Report("aperçu de tir (ferme, 6 couples tireur-cible)", first, repeated, rounds * pairs.Length);
        foreach ((string shooter, string target) in pairs)
        {
            output.WriteLine($"  {BattleRules.PreviewShot(state, Id(shooter), Id(target), FireMode.Aimed).Message}");
        }

        // Calcul d'exposition seul (dix-huit lignes de vue exactes), cible à genou derrière le muret.
        TacticalMap map = ObservationScenario.Map();
        BattleUnit target1 = Unit(Fighter("H1", Side.Hostile, 13, 1, Direction.S, Posture.Kneeling));
        var eye = Perception.Eye(Unit(Fighter("P1", Side.Player, 13, 8, Direction.N)), map.CellWidthMm);
        var firstExposure = Stopwatch.StartNew();
        int exposed = Exposure.ExposedPoints(map, eye, target1);
        firstExposure.Stop();
        const int exposures = 2000;
        var repeatedExposure = Stopwatch.StartNew();
        for (int index = 0; index < exposures; index++)
        {
            Assert.Equal(exposed, Exposure.ExposedPoints(map, eye, target1));
        }

        repeatedExposure.Stop();
        Report($"exposition seule (à genou derrière le muret, {exposed}/18)", firstExposure, repeatedExposure, exposures);
    }

    /// <summary>
    /// Phase Hostile représentative : scénario de combat jouable (<see cref="CombatScenario.Build"/>, sans dépendre de ses
    /// placements), le Joueur ne faisant que terminer ses phases ; chaque fin de phase Joueur enchaîne la phase Hostile
    /// (activations, choix de cible, tirs) et la phase Neutre.
    /// </summary>
    [Fact]
    public void Measure_RepresentativeHostilePhase()
    {
        BattleState state = Start(CombatScenario.Build());
        var timings = new List<double>();
        int shots = 0;
        for (int turn = 0; turn < 6 && state.Status != BattleStatus.Ended; turn++)
        {
            var watch = Stopwatch.StartNew();
            BattleProgress progress = BattleRules.EndPlayerPhase(state);
            watch.Stop();
            Assert.True(progress.Accepted, progress.Message);
            timings.Add(watch.Elapsed.TotalMilliseconds);
            shots += progress.Shots.Count;
            output.WriteLine($"tour {state.Turn} : {watch.Elapsed.TotalMilliseconds:F2} ms, {progress.Shots.Count} tirs Hostiles ; {progress.Message}");
            state = progress.State;
        }

        output.WriteLine($"phases Hostiles : {timings.Count}, tirs : {shots}, première {timings[0]:F2} ms, "
            + $"moyenne des suivantes {(timings.Count > 1 ? timings.Skip(1).Average() : 0):F2} ms, maximum {timings.Max():F2} ms");
    }
}
