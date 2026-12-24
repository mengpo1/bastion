using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.RiposteKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la riposte dans la bataille (<c>MEC-0008</c>, M8-C13, M8-C20, M8-C21, M8-I01, M8-I07 ;
/// arbitrage A3 ; critères « T4a », lignes « Interruption », non-fuite du journal, « Problème P4 corrigé » et « Déterminisme et
/// rejeu ») : interruption, restitution, batailles jumelles, scénario de combat, rejeu, issue, scénarios hors combat, mesures.
/// </summary>
public class RiposteBattleAcceptanceTests(ITestOutputHelper output)
{
    // ------------------------------------------------------------------------------------------------
    // Interruption
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Une riposte, manquée ou touchée, arrête la marche : le premier pas est acquis et payé (4 TU), les deux suivants ne sont
    /// pas tentés, la cause est restituée. L'ordre peut être redonné.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ARiposte_StopsTheWalk_AfterTheStepThatProvokedIt(bool hit)
    {
        BattleState state = Field(P1(), H1());
        WalkResult walk = Walk(hit ? Scripted(state, Hit, 100, Miss) : state, "P1", 5, 5);
        Assert.Equal(hit ? "R:H1>P1!" : "R:H1>P1", Text(Assert.Single(walk.Steps).Ripostes.Shots));
        Assert.Equal((At(3, 5), 56), (Own(walk.State, "P1").Position, TuOf(walk.State, "P1")));
        Assert.Equal((WalkInterruptionCause.Riposte, 0), (walk.Interruption!.Cause, walk.Interruption.StepIndex));
        Assert.Equal([Id("H1")], walk.Interruption.Enemies);
        Assert.Equal("Marche interrompue après le pas 1 : riposte de H1.", walk.Interruption.Message);
        Assert.Contains(walk.Lines, line => line.StartsWith("Pas 1 — Riposte : H1 tire sur P1", StringComparison.Ordinal));
        Assert.Equal(Side.Player, walk.State.ActiveSide);
    }

    /// <summary>
    /// La marche s'arrête au pas qui provoque la riposte, pas avant : H1, à 52 TU, ne l'emporte qu'au deuxième pas (60, 56,
    /// 52). Jumeau : sans TU, H1 laisse P1 finir ses quatre pas.
    /// </summary>
    [Fact]
    public void TheWalkContinues_UntilAStepProvokesARiposte()
    {
        WalkResult walk = Walk(Field(P1(), H1(tu: 52)), "P1", 6, 5);
        Assert.Equal(["", "R:H1>P1"], walk.Steps.Select(step => Text(step.Ripostes.Shots)));
        Assert.Equal(1, walk.Interruption!.StepIndex);
        Assert.Equal(At(4, 5), Own(walk.State, "P1").Position);

        WalkResult free = Walk(Field(P1(), H1(tu: 0)), "P1", 6, 5);
        Assert.Equal(4, free.Steps.Count);
        Assert.Null(free.Interruption);
    }

    /// <summary>
    /// Riposte au dernier pas : elle a lieu, mais rien n'est interrompu. Deux réacteurs : la cause les cite dans l'ordre de
    /// leurs ripostes (H2 avant H1).
    /// </summary>
    [Fact]
    public void ARiposteOnTheLastStep_InterruptsNothing_AndSeveralReactorsAreNamedInOrder()
    {
        BattleState state = Field(P1(), H1(tu: 57), Fighter("H2", Side.Hostile, 8, 6, Direction.W));
        WalkResult last = Walk(state, "P1", 3, 5);
        Assert.Equal("R:H2>P1 R:H1>P1", Text(last.Steps[0].Ripostes.Shots));
        Assert.Null(last.Interruption);

        WalkResult longer = Walk(state, "P1", 5, 5);
        Assert.Equal([Id("H2"), Id("H1")], longer.Interruption!.Enemies);
        Assert.Equal("Marche interrompue après le pas 1 : ripostes de H2, H1.", longer.Interruption.Message);
    }

    /// <summary>Une riposte n'annule ni la posture prise, ni le tir fait, ni le rechargement, même si elle blesse l'acteur.</summary>
    [Fact]
    public void ActionsAlreadyDone_AreNotUndone()
    {
        BattleState state = Field(P1(), H1());
        BattleState knelt = Kneel(Scripted(state, Hit, 100)).State;
        Assert.Equal((Posture.Kneeling, 56, 18), (Own(knelt, "P1").Posture, TuOf(knelt, "P1"), Own(knelt, "P1").Combat!.HitPoints));

        BattleState reloaded = Reload(Scripted(state, Hit, 100)).State;
        Assert.Equal((10, 48, 18), (Own(reloaded, "P1").Combat!.LoadedRounds, TuOf(reloaded, "P1"), Own(reloaded, "P1").Combat!.HitPoints));

        ShotResult shot = Shoot(Scripted(state, Hit, 100, Hit, 150), "P1", "H1");
        Assert.Equal((12, 18), (shot.Damage, Own(shot.State, "H1").Combat!.HitPoints));
        Assert.Equal((4, 45, 12), (Own(shot.State, "P1").Combat!.LoadedRounds, TuOf(shot.State, "P1"), Own(shot.State, "P1").Combat!.HitPoints));
    }

    /// <summary>Le contrôle suit la résolution du tir : H1, tué par P1, ne riposte pas ; H2, vivant, riposte.</summary>
    [Fact]
    public void AReactorKilledByTheShot_DoesNotAnswer()
    {
        BattleState state = Scripted(Field(P1(), H1(hitPoints: 6), Fighter("H2", Side.Hostile, 8, 6, Direction.W)), Hit, 50, Miss);
        ShotResult shot = Shoot(state, "P1", "H1");
        Assert.True(shot.TargetKilled);
        Assert.Equal("R:H2>P1", Text(shot.Ripostes.Shots));
    }

    // ------------------------------------------------------------------------------------------------
    // Restitution et non-fuite
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Riposte Hostile : ni chance ni donnée du réacteur, dans aucun compte rendu ; les points de vie restants sont ceux de P1.
    /// </summary>
    [Theory]
    [InlineData(false, "Riposte : H1 tire sur P1 : manqué.")]
    [InlineData(true, "Riposte : H1 tire sur P1 : touché, 12 de dégâts ; il lui reste 18 points de vie.")]
    public void AHostileRiposte_IsReportedWithoutItsChance(bool hit, string expected)
    {
        BattleState state = hit ? Scripted(Field(P1(), H1()), Hit, 100) : Field(P1(), H1());
        ReloadResult reload = Reload(state);
        ShotReport report = Assert.Single(reload.Ripostes.Shots);
        Assert.Null(report.Chance);
        Assert.Equal(hit ? 18 : 30, report.HitPointsAfter ?? 30);
        Assert.Equal(expected, report.Text);
        Assert.Equal("Tour 1 — " + expected, report.Message);
        Assert.Equal([expected], reload.Ripostes.Lines);
        Assert.Equal(expected, reload.Lines[^1]);
        Assert.Equal(expected, Kneel(state).Lines[^1]);
        Assert.Equal("Pas 1 — " + expected, Walk(state, "P1", 3, 5).Lines[^1]);
        Assert.DoesNotContain("%", reload.Message + Kneel(state).Message + Walk(state, "P1", 3, 5).Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Riposte du Joueur : chance présente, égale à celle du calcul indépendant et à celle de la résolution (touché à ce
    /// tirage, manqué au suivant), jamais les points de vie de l'ennemi. H1, dos tourné, recharge : à 6 cases, à 4 cases, en
    /// diagonale (√65 cases), et à genou derrière un bloc de 1 000 mm. Le tir Hostile ordinaire ne porte aucune chance.
    /// </summary>
    [Theory]
    [InlineData(8, 5, false)]
    [InlineData(6, 5, false)]
    [InlineData(9, 9, false)]
    [InlineData(8, 5, true)]
    public void ASoldiersRiposte_ShowsItsExactChance_NeverTheEnemysHitPoints(int column, int row, bool covered)
    {
        var builder = new TacticalMapBuilder(30, 12, 1500m);
        if (covered)
        {
            builder.Block(At(column - 1, row), 1000);
        }

        TacticalMap map = builder.Build();
        BattleUnitSetup soldier = P1();
        BattleUnitSetup hostile = Fighter("H1", Side.Hostile, column, row, Direction.E, covered ? Posture.Kneeling : Posture.Standing, loaded: 0, tu: 26);
        int exposed = ExposureOracle.Count(map, soldier, Direction.E, hostile);
        Assert.True(covered ? exposed is > 0 and < 18 : exposed == 18);
        long distance = ((column - 2L) * (column - 2L)) + ((row - 5L) * (row - 5L));
        int chance = ChanceOracle.Experimental(3, 3, FireMode.Snap, distance, exposed);
        BattleState state = Start(map, [soldier, hostile, Far()]);

        ShotReport hit = Assert.Single(End(Scripted(state, chance, 100)).Shots);
        Assert.Equal((true, chance, (int?)null), (hit.IsRiposte, hit.Chance, hit.HitPointsAfter));
        Assert.Equal($"Riposte : P1 tire sur H1 (chance {chance} %) : touché, 12 de dégâts.", hit.Text);
        ShotReport miss = Assert.Single(End(Scripted(state, chance + 1)).Shots);
        Assert.Equal($"Tour 1 — Riposte : P1 tire sur H1 (chance {chance} %) : manqué.", miss.Message);
    }

    /// <summary>Tirs Hostiles ordinaires et ripostes mêlés : seule la riposte du soldat porte une chance.</summary>
    [Fact]
    public void AnOrdinaryHostileShot_CarriesNoChance()
    {
        BattleProgress progress = End(Field(P1(), H1(tu: 39)));
        Assert.Equal("H1>P1 R:P1>H1", Text(progress.Shots));
        Assert.Equal([null, 60], progress.Shots.Select(shot => shot.Chance));
        Assert.Equal("Tour 1 — H1 tire sur P1 : manqué.", progress.Shots[0].Message);
    }

    /// <summary>
    /// Batailles jumelles, réacteur caché : H1 voit P1, qui ne le connaît pas, sans pouvoir riposter (14 TU, chargeur vide, ou
    /// part de TU trop faible) ; jumeau de référence, H1 regarde ailleurs. Comptes rendus et vue du Joueur identiques.
    /// </summary>
    [Fact]
    public void AHiddenEnemyThatDoesNotAnswer_LeavesNoTrace()
    {
        static string Seen(BattleUnitSetup hidden)
        {
            BattleState state = Field(P1(Direction.N), hidden);
            Assert.Null(Bases(state, Side.Player, "H1"));
            UnitActionResult posture = Kneel(state);
            ReloadResult reload = Reload(posture.State);
            WalkResult walk = Walk(reload.State, "P1", 2, 3);
            Assert.Equal(2, walk.Steps.Count);
            return string.Join("\n", posture.Lines.Concat(reload.Lines).Concat(walk.Lines)) + PlayerView(walk.State);
        }

        string reference = Seen(H1(Direction.E));
        Assert.Equal(reference, Seen(H1(tu: 14)));
        Assert.Equal(reference, Seen(H1(loaded: 0)));
        Assert.Equal(reference, Seen(H1(tu: 30)));
    }

    /// <summary>
    /// Batailles jumelles, réacteur qui tire : deux H1 aux chances, points de vie et TU différents, mêmes tirages touchés :
    /// comptes rendus et vue du Joueur identiques. De même pour la cible Hostile d'une riposte du Joueur.
    /// </summary>
    [Fact]
    public void Reports_DoNotDependOnTheEnemysPrivateData()
    {
        static string Suffered(BattleUnitSetup reactor)
        {
            UnitActionResult action = Kneel(Scripted(Field(P1(Direction.N), reactor), Hit, 100));
            Assert.Equal("R:H1>P1!", Text(action.Ripostes.Shots));
            return action.Message + PlayerView(action.State);
        }

        Assert.Equal(Suffered(H1()), Suffered(H1(tu: 57, loaded: 3, hitPoints: 7, dexterity: 1, perception: 1)));

        static string Inflicted(int hitPoints)
        {
            BattleProgress progress = End(Scripted(Field(P1(), H1(Direction.E, tu: 26, loaded: 0, hitPoints: hitPoints)), Hit, 100));
            return string.Join("\n", progress.Shots.Select(shot => $"{shot} {shot.Message}")) + PlayerView(progress.State);
        }

        Assert.Equal(Inflicted(30), Inflicted(13));
    }

    /// <summary>
    /// Pertes de vue dues à la mort de l'acteur : P1 seul voyait H1, H2 et le civil N1. Tué par H1, il laisse H2 à la mémoire et
    /// perd N1 ; H1, révélé par sa riposte, n'est pas annoncé perdu. Une phrase par riposte, puis les pertes de vue ;
    /// <see cref="RiposteOutcome"/> les porte, pas les propriétés de l'action seule.
    /// </summary>
    [Fact]
    public void TheActorsDeath_ReportsWhatThePlayerLosesSightOf()
    {
        BattleState state = Scripted(
            Field(
                P1(hitPoints: 6), Fighter("P2", Side.Player, 2, 0, Direction.W), H1(),
                Fighter("H2", Side.Hostile, 9, 7, Direction.E, tu: 0), Civil("N1", 9, 3, Direction.E)),
            Hit, 50);
        ReloadResult reload = Reload(state);
        Assert.Equal([Id("H2")], reload.Ripostes.Remembered);
        Assert.Equal([Id("N1")], reload.Ripostes.Disappeared);
        Assert.Equal("Riposte : H1 tire sur P1 : touché, 6 de dégâts ; P1 est mort.", reload.Ripostes.Lines[0]);
        Assert.Contains("H2 perdu de vue — mémorisé.", reload.Ripostes.Lines);
        Assert.Contains("N1 n'est plus visible.", reload.Ripostes.Lines);
        Assert.Equal(3, reload.Ripostes.Lines.Count);
        Assert.Equal("Memory", Bases(reload.State, Side.Player, "H2"));
        Assert.Null(Bases(reload.State, Side.Player, "N1"));

        UnitActionResult posture = Kneel(state);
        Assert.Empty(posture.Disappeared);
        Assert.Empty(posture.Remembered);
        Assert.Equal([Id("H2")], posture.Ripostes.Remembered);
    }

    // ------------------------------------------------------------------------------------------------
    // Issue
    // ------------------------------------------------------------------------------------------------

    /// <summary>Victoire par riposte : H1, dernier Hostile, tire et meurt ; la bataille finit aussitôt.</summary>
    [Fact]
    public void ARiposte_CanWinTheBattle()
    {
        BattleState state = Scripted(Start(Open(30, 12), [P1(), H1(hitPoints: 6)]), Miss, Hit, 50);
        BattleProgress progress = End(state);
        Assert.Equal("H1>P1 R:P1>H1!", Text(progress.Shots));
        Assert.Equal((BattleStatus.Ended, BattleOutcome.Victory), (progress.State.Status, progress.State.Outcome!.Value));
        Assert.Equal(1, progress.State.Turn);
        Assert.Equal(BattleRules.OutcomeMessage(BattleOutcome.Victory), progress.Message);
    }

    /// <summary>
    /// Défaite par riposte, à chaque sorte d'action de P1, dernier soldat : l'issue est donnée par la riposte, en dernière
    /// ligne ; H2 ne tire plus et tout ordre est ensuite refusé.
    /// </summary>
    [Theory]
    [InlineData("pas")]
    [InlineData("posture")]
    [InlineData("tir")]
    [InlineData("rechargement")]
    public void ARiposte_CanLoseTheBattle(string action)
    {
        BattleUnitSetup[] units = [P1(hitPoints: 6), H1(), Fighter("H2", Side.Hostile, 8, 6, Direction.W)];
        BattleState state = Scripted(Field(units), action == "tir" ? [Miss, Hit, 50] : [Hit, 50]);
        (BattleState after, RiposteOutcome ripostes, IReadOnlyList<string> lines) = action switch
        {
            "pas" => Of(Walk(state, "P1", 5, 5)),
            "posture" => Of(Kneel(state)),
            "tir" => Of(Shoot(state, "P1", "H1")),
            _ => Of(Reload(state)),
        };
        Assert.Equal("R:H1>P1!", Text(ripostes.Shots));
        Assert.Equal(BattleOutcome.Defeat, ripostes.Outcome);
        Assert.Equal((BattleStatus.Ended, BattleOutcome.Defeat), (after.Status, after.Outcome!.Value));
        Assert.EndsWith(BattleRules.OutcomeMessage(BattleOutcome.Defeat), lines[^1], StringComparison.Ordinal);
        Assert.Equal(60, TuOf(after, "H2"));
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.EndPlayerPhase(after).Refusal);

        static (BattleState, RiposteOutcome, IReadOnlyList<string>) Of(object result) => result switch
        {
            WalkResult walk => (walk.State, Assert.Single(walk.Steps).Ripostes, walk.Lines),
            UnitActionResult unit => (unit.State, unit.Ripostes, unit.Lines),
            ShotResult shot => (shot.State, shot.Ripostes, shot.Lines),
            ReloadResult reload => (reload.State, reload.Ripostes, reload.Lines),
            _ => throw new InvalidOperationException(),
        };
    }

    // ------------------------------------------------------------------------------------------------
    // Scénario de combat : P4, rejeu, mesures
    // ------------------------------------------------------------------------------------------------

    /// <summary>Hostiles aptes qui voient P4 et dont la part de TU est au moins la sienne, sur l'état donné (15 TU et une cartouche compris).</summary>
    private static string[] ExpectedReactors(BattleState before, BattleState after)
    {
        BattleUnit p4 = after.Units.Single(unit => unit.Id == Id("P4"));
        return before.Units
            .Where(unit => unit.Side == Side.Hostile && unit.Condition == UnitCondition.ConsciousFit && Perception.Sees(before.Map, unit, p4)
                && unit.Resources.Tu >= 15 && (long)unit.Resources.Tu * p4.Resources.MaxTu >= (long)p4.Resources.Tu * unit.Resources.MaxTu)
            .OrderByDescending(unit => unit.Resources.Tu)
            .ThenBy(unit => unit.Id)
            .Select(unit => unit.Id.Value)
            .ToArray();
    }

    /// <summary>
    /// Problème P4 corrigé, scénario de combat : P4 se lève derrière sa caisse, tire sur H3, puis se rabaisse. Il subit une
    /// riposte de H3 quand il se montre et une autre quand il tire, avant d'être caché ; rabaissé, plus aucune.
    /// </summary>
    [Fact]
    public void P4_WhoShowsHimselfShootsAndHides_IsShotAtBeforeHiding()
    {
        BattleState start = AllMiss(Start(CombatScenario.Build()));
        UnitActionResult rise = Take(start, Posture.Standing, "P4");
        ShotResult shot = Shoot(rise.State, "P4", "H3");
        UnitActionResult hide = Take(shot.State, Posture.Kneeling, "P4");
        output.WriteLine(string.Join("\n", rise.Lines.Concat(shot.Lines).Concat(hide.Lines)));

        Assert.Contains(Id("H3"), rise.Ripostes.Shots.Select(report => report.Shooter));
        Assert.Contains(Id("H3"), shot.Ripostes.Shots.Select(report => report.Shooter));
        Assert.Equal(ExpectedReactors(start, rise.State), rise.Ripostes.Shots.Select(report => report.Shooter.Value));
        Assert.Equal(ExpectedReactors(rise.State, shot.State), shot.Ripostes.Shots.Select(report => report.Shooter.Value));
        Assert.All(rise.Ripostes.Shots.Concat(shot.Ripostes.Shots), report => Assert.Equal(Id("P4"), report.Target));
        Assert.Empty(hide.Ripostes.Shots);
        Assert.Equal(30, TuOf(hide.State, "H3"));
    }

    /// <summary>Partie fixée du scénario de combat, avec la graine du scénario : trois tours d'ordres, refusés ou non.</summary>
    private static (string Log, List<ShotReport> Ripostes) Play(BattleState state)
    {
        var log = new List<string>();
        var ripostes = new List<ShotReport>();
        void Note(BattleState next, IEnumerable<string> lines, IEnumerable<ShotReport> shots)
        {
            state = next;
            log.AddRange(lines);
            ripostes.AddRange(shots.Where(shot => shot.IsRiposte));
            log.Add($"{Draws(state)} {Views(state)}");
        }

        for (int turn = 0; turn < 3; turn++)
        {
            UnitActionResult rise = BattleRules.ChangePosture(state, Id("P4"), Posture.Standing);
            Note(rise.State, rise.Lines, rise.Ripostes.Shots);
            ShotResult shot = BattleRules.OrderShot(state, Id("P4"), Id("H3"), FireMode.Snap);
            Note(shot.State, shot.Lines, shot.Ripostes.Shots);
            UnitActionResult hide = BattleRules.ChangePosture(state, Id("P4"), Posture.Kneeling);
            Note(hide.State, hide.Lines, hide.Ripostes.Shots);
            WalkResult walk = BattleRules.OrderWalk(state, Id("P3"), At(3, 6 + turn));
            Note(walk.State, walk.Lines, walk.Steps.SelectMany(step => step.Ripostes.Shots));
            ReloadResult reload = BattleRules.OrderReload(state, Id("P3"));
            Note(reload.State, reload.Lines, reload.Ripostes.Shots);
            BattleProgress end = BattleRules.EndPlayerPhase(state);
            Note(end.State, end.Shots.Select(report => report.ToString() + report.Message).Append(end.Message), end.Shots);
        }

        return (string.Join("\n", log), ripostes);
    }

    /// <summary>
    /// Déterminisme et rejeu (M8-I07) : même graine et mêmes ordres, mêmes ripostes, tirages, comptes rendus et vues, d'une
    /// bataille recréée comme du même état rejoué. La partie contient des ripostes des deux camps.
    /// </summary>
    [Fact]
    public void ABattleReplayed_GivesTheSameRipostes()
    {
        BattleState start = Start(CombatScenario.Build());
        (string log, List<ShotReport> ripostes) = Play(start);
        output.WriteLine(string.Join("\n", ripostes.Select(shot => shot.Message)));
        Assert.Contains(ripostes, shot => shot.Shooter.Value.StartsWith('P'));
        Assert.Contains(ripostes, shot => shot.Shooter.Value.StartsWith('H'));
        Assert.Equal(log, Play(start).Log);
        Assert.Equal(log, Play(Start(CombatScenario.Build())).Log);
    }

    /// <summary>
    /// Hors combat (M8-I01), aucun changement : dans le scénario d'observation, où des Hostiles sont en vue, ni la posture, ni la
    /// marche, ni la fin de phase ne produisent de riposte ou de tir.
    /// </summary>
    [Fact]
    public void OutsideCombat_NothingChanges()
    {
        BattleState state = ObservationKit.Start(Open(30, 12),
        [
            ObservationKit.Member("P1", Side.Player, 2, 5, Direction.E, ObservationScenario.Infantry),
            ObservationKit.Member("H1", Side.Hostile, 8, 5, Direction.W, ObservationScenario.Infantry),
        ]);
        Assert.False(state.IsCombat);
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        WalkResult walk = Walk(state, "P1", 5, 5);
        Assert.Equal(3, walk.Steps.Count);
        Assert.Null(walk.Interruption);
        Assert.All(walk.Steps, step => Assert.Empty(step.Ripostes.Shots));
        UnitActionResult action = Kneel(walk.State);
        Assert.Empty(action.Ripostes.Shots);
        Assert.Empty(action.Ripostes.Lines);
        Assert.Single(action.Lines);
        BattleProgress progress = End(action.State);
        Assert.Empty(progress.Shots);
        Assert.Equal(60, TuOf(progress.State, "H1"));
    }

    /// <summary>
    /// Mesures sur le scénario de combat, écrites dans la sortie, sans borne de temps réel (machine partagée) : actions
    /// exposées aux ripostes, planification seule de la marche, et fin de phase avec ripostes des soldats.
    /// </summary>
    [Fact]
    public void Measure_RipostesOnTheCombatScenario()
    {
        BattleState start = AllMiss(Start(CombatScenario.Build()));
        BattleState risen = Take(start, Posture.Standing, "P4").State;
        Measure("P4 se lève, ripostes comprises", () => Take(start, Posture.Standing, "P4").Ripostes.Shots.Count);
        Measure("P4 tire sur H3, ripostes comprises", () => Shoot(risen, "P4", "H3").Ripostes.Shots.Count);
        Measure("référence : aperçu de la même marche, sans exécution ni riposte", () => BattleRules.PreviewWalk(start, Id("P3"), At(3, 5)).Accepted ? 0 : -1);
        Measure("P3 fait un pas, ripostes comprises", () => Walk(start, "P3", 3, 5).Steps.Sum(step => step.Ripostes.Shots.Count));
        Measure("fin de phase Joueur et phase Hostile", () => End(start).Shots.Count);

        void Measure(string label, Func<int> action)
        {
            var first = Stopwatch.StartNew();
            int shots = action();
            first.Stop();
            const int count = 10;
            var repeated = Stopwatch.StartNew();
            for (int index = 0; index < count; index++)
            {
                Assert.Equal(shots, action());
            }

            repeated.Stop();
            output.WriteLine($"{label} : {shots} tir(s) ; premier appel {first.Elapsed.TotalMilliseconds:F2} ms ; "
                + $"moyenne {repeated.Elapsed.TotalMilliseconds / count:F3} ms sur {count} appels");
        }
    }
}
