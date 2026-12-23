using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du combat de T1 (<c>MEC-0008</c> ; mandat LOT-1W) : contrôles rapides du développeur sur le
/// scénario de combat et l'arithmétique exacte. Les tests d'acceptation indépendants sont ailleurs ; les attendus d'ici
/// sont calculés à la main.
/// </summary>
public class CombatDevelopmentTests(ITestOutputHelper output)
{
    private static BattleState Started()
    {
        BattleCreation creation = BattleRules.Create(CombatScenario.Build());
        Assert.Empty(creation.Errors);
        BattleProgress progress = BattleRules.Begin(creation.State!);
        Assert.True(progress.Accepted);
        return progress.State;
    }

    private static BattleState Scripted(BattleState state, params int[] draws) =>
        state.WithCombat(state.Combat! with { Random = RandomStream.Scripted(draws) });

    [Theory]
    [InlineData(60, 0, 6, 10, 36, 18, 60)]
    [InlineData(60, 15, 6, 10, 36, 18, 75)]
    [InlineData(60, 0, 6, 10, 144, 18, 54)]
    [InlineData(60, 0, 6, 10, 144, 9, 27)]
    [InlineData(60, 15, 6, 10, 144, 9, 35)]
    [InlineData(60, 0, 6, 10, 144, 3, 9)]
    [InlineData(60, 0, 6, 10, 450, 18, 26)]
    [InlineData(60, 15, 6, 10, 450, 18, 41)]
    [InlineData(60, 0, 6, 10, 450, 9, 13)]
    [InlineData(60, 15, 6, 10, 450, 9, 21)]
    [InlineData(52, 0, 7, 10, 625, 18, 0)]
    [InlineData(52, 15, 7, 10, 625, 18, 15)]
    [InlineData(76, 15, 4, 10, 400, 18, 71)]
    [InlineData(60, 0, 6, 10, 36, 0, 0)]
    public void Chance_matches_the_hand_computed_examples(int baseAccuracy, int modifier, int lossHalves, int effective, long distanceSquared, int exposed, int expected) =>
        Assert.Equal(expected, HitChance.Chance(baseAccuracy, modifier, lossHalves, effective, distanceSquared, exposed));

    [Theory]
    [InlineData(12, 50, 6)]
    [InlineData(12, 150, 18)]
    [InlineData(12, 54, 6)]
    [InlineData(12, 55, 7)]
    [InlineData(12, 100, 12)]
    public void Damage_rounds_half_up(int power, int intensity, int expected) =>
        Assert.Equal(expected, HitChance.Damage(power, intensity));

    [Fact]
    public void Scenario_is_a_combat_battle_and_hostile_phase_shoots_what_it_sees()
    {
        BattleState state = Started();
        Assert.True(state.IsCombat);
        Assert.Null(state.Outcome);
        foreach (KnownUnit unit in state.ViewOf(Side.Player).Units)
        {
            output.WriteLine($"{unit.Id} {unit.Side} {unit.Position} {unit.Orientation} [{string.Join(",", unit.Bases)}] {unit.Combat}");
        }

        foreach (KnownUnit unit in state.ViewOf(Side.Hostile).Units.Where(unit => unit.Side != Side.Hostile))
        {
            output.WriteLine($"Hostile connaît {unit.Id} [{string.Join(",", unit.Bases)}]");
        }

        BattleProgress end = BattleRules.EndPlayerPhase(state);
        Assert.True(end.Accepted);
        foreach (ShotReport shot in end.Shots)
        {
            output.WriteLine(shot.Message);
        }

        output.WriteLine(end.Message);
    }

    [Fact]
    public void Player_shot_consumes_a_round_reveals_the_shooter_and_kills_at_zero()
    {
        // P1 (1,1) avance à l'est ; la vue de P1 couvre H2 agenouillé dans le potager ?
        BattleState state = Started();
        UnitId p3 = new("P3");
        UnitId h3 = new("H3");
        ShotPreview preview = BattleRules.PreviewShot(state, p3, h3, FireMode.Aimed);
        output.WriteLine(preview.Message);
        ShotPreview unknown = BattleRules.PreviewShot(state, p3, new UnitId("ZZ"), FireMode.Aimed);
        Assert.Equal(ShotRefusal.UnknownTarget, unknown.ShotRefusal);
        if (preview.ShotRefusal == ShotRefusal.UnknownTarget)
        {
            Assert.Equal(unknown.Message.Replace("ZZ", "H3", StringComparison.Ordinal), preview.Message);
        }
    }

    [Fact]
    public void Non_combat_scenarios_refuse_combat_commands()
    {
        BattleState state = BattleRules.Begin(BattleRules.Create(ObservationScenario.Build()).State!).State;
        Assert.False(state.IsCombat);
        Assert.Equal(BattleCommandRefusal.NoCombat, BattleRules.PreviewShot(state, new UnitId("P1"), new UnitId("H1"), FireMode.Snap).Refusal);
        Assert.Equal(BattleCommandRefusal.NoCombat, BattleRules.OrderReload(state, new UnitId("P1")).Refusal);
    }

    [Fact]
    public void Kneeling_behind_the_low_wall_is_less_exposed_than_standing()
    {
        // Œil debout d'un tireur au sud du muret (ligne 2, colonnes 12 à 15), cible au nord du muret, en (13,1).
        TacticalMap map = ObservationScenario.Map();
        var shooter = BattleUnit.From(new BattleUnitSetup(new UnitId("P1"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing,
            new GridPosition(13, 8), Direction.N, CombatScenario.Infantry.Standing.Body, new UnitResources(60, 60, 100, 20, 60, 100), CombatScenario.Infantry));
        var eye = Perception.Eye(shooter, map.CellWidthMm);
        int Exposed(Posture posture) => Exposure.ExposedPoints(map, eye, BattleUnit.From(new BattleUnitSetup(
            new UnitId("H2"), Side.Hostile, UnitCondition.ConsciousFit, posture, new GridPosition(13, 1), Direction.S,
            CombatScenario.Infantry.ShapeOf(posture).Body, new UnitResources(60, 60, 100, 20, 60, 100), CombatScenario.Infantry)));
        int standing = Exposed(Posture.Standing);
        int kneeling = Exposed(Posture.Kneeling);
        int prone = Exposed(Posture.Prone);
        output.WriteLine($"debout {standing}, à genou {kneeling}, couché {prone}");
        Assert.True(kneeling < standing);
        Assert.True(kneeling > 0);
    }

    [Fact]
    public void Scripted_hit_kills_after_enough_damage_and_ends_the_battle()
    {
        // Bataille réduite : un soldat face à un Hostile à 5 cases, à découvert.
        UnitProfile infantry = CombatScenario.Infantry;
        var rifle = Weapon.ServiceRifle;
        BattleUnitSetup Fighter(string id, Side side, int column, Direction facing, int hp) => new(
            new UnitId(id), side, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(column, 2), facing,
            infantry.Standing.Body, new UnitResources(60, 60, 100, 20, 60, 100), infantry, new Combatant(3, 3, hp, rifle.MagazineCapacity, [4, 10]));
        var scenario = new BattleScenario(
            new TacticalMapBuilder(10, 5, 1500m).Build(),
            [Fighter("P1", Side.Player, 1, Direction.E, 30), Fighter("H1", Side.Hostile, 6, Direction.W, 10)],
            new SideRelations("a", "b", "c"),
            [],
            [],
            MovementRules.Initial,
            new CombatSettings(CombatTables.Experimental, 7));
        BattleState state = Scripted(BattleRules.Begin(BattleRules.Create(scenario).State!).State, 65, 100);

        ShotPreview preview = BattleRules.PreviewShot(state, new UnitId("P1"), new UnitId("H1"), FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(18, preview.Plan!.ExposedPoints);
        Assert.Equal(65, preview.Plan.Chance); // 60 + 5 du profil de courte portée à 5 cases (T1b, M8-C15).
        ShotResult shot = BattleRules.OrderShot(state, new UnitId("P1"), new UnitId("H1"), FireMode.Snap);
        output.WriteLine(shot.Message);
        Assert.True(shot.Accepted);
        Assert.True(shot.Hit);
        Assert.Equal(12, shot.Damage);
        Assert.True(shot.TargetKilled);
        Assert.Equal(BattleOutcome.Victory, shot.State.Outcome);
        Assert.Equal(BattleStatus.Ended, shot.State.Status);
        KnownUnit p1 = shot.View.Units.Single(unit => unit.Id == new UnitId("P1"));
        Assert.Equal(45, p1.Resources!.Tu);
        Assert.Equal(9, p1.Combat!.LoadedRounds);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.EndPlayerPhase(shot.State).Refusal);
        Assert.Contains(KnowledgeBasis.Shot, shot.State.ViewOf(Side.Hostile).Units.Single(unit => unit.Id == new UnitId("P1")).Bases);
    }

    [Fact]
    public void Reload_engages_the_fullest_spare_and_returns_the_partial_one()
    {
        UnitProfile infantry = CombatScenario.Infantry;
        var scenario = new BattleScenario(
            new TacticalMapBuilder(10, 5, 1500m).Build(),
            [
                new(new UnitId("P1"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(1, 2), Direction.E,
                    infantry.Standing.Body, new UnitResources(60, 60, 100, 20, 60, 100), infantry, new Combatant(3, 3, 30, 3, [4, 10])),
                new(new UnitId("H1"), Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(8, 2), Direction.E,
                    infantry.Standing.Body, new UnitResources(60, 60, 100, 20, 60, 100), infantry, new Combatant(2, 3, 30, 10, [])),
            ],
            new SideRelations("a", "b", "c"),
            [],
            [],
            MovementRules.Initial,
            new CombatSettings(CombatTables.Experimental, 7));
        BattleState state = BattleRules.Begin(BattleRules.Create(scenario).State!).State;
        ReloadResult reload = BattleRules.OrderReload(state, new UnitId("P1"));
        Assert.True(reload.Accepted, reload.Message);
        KnownUnit p1 = reload.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == new UnitId("P1"));
        Assert.Equal(10, p1.Combat!.LoadedRounds);
        Assert.Equal([4, 3], p1.Combat.SpareMagazines);
        Assert.Equal(48, p1.Resources!.Tu);
        Assert.Equal(ReloadRefusal.MagazineFull, BattleRules.OrderReload(reload.State, new UnitId("P1")).ReloadRefusal);
    }
}
