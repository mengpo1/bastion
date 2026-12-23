using Bastion.Simulation.Battle;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Immuabilité du profil de distance d'un mode de tir (M8-C15 ; mandat LOT-1W-T1b-R1, point 3) : la liste fournie est copiée,
/// et la modifier ensuite ne change ni le mode, ni son égalité, ni son code de hachage, ni une bataille déjà créée.
/// </summary>
public class WeaponProfileImmutabilityTests
{
    [Fact]
    public void MutatingTheSuppliedArray_ChangesNeitherTheMode_NorItsHash()
    {
        DistancePoint[] supplied = [new(3, 15), new(6, 0)];
        var mode = new WeaponMode(15, 0) { DistanceProfile = supplied };
        WeaponMode copy = mode with { TuCost = 16 };
        WeaponMode twin = new(15, 0) { DistanceProfile = [new(3, 15), new(6, 0)] };
        int hash = mode.GetHashCode();

        supplied[0] = new DistancePoint(3, 90);

        Assert.Equal([new DistancePoint(3, 15), new DistancePoint(6, 0)], mode.DistanceProfile);
        Assert.Equal([new DistancePoint(3, 15), new DistancePoint(6, 0)], copy.DistanceProfile);
        Assert.Equal(twin, mode);
        Assert.Equal(hash, mode.GetHashCode());
    }

    [Fact]
    public void MutatingTheSuppliedList_ChangesNoPreviewOfACreatedBattle()
    {
        var supplied = new List<DistancePoint> { new(3, 15), new(6, 0) };
        Weapon rifle = Weapon.ServiceRifle with { Snap = Weapon.ServiceRifle.Snap with { DistanceProfile = supplied } };
        BattleScenario scenario = CombatScenario.Build();
        UnitProfile Armed(UnitProfile profile) => profile with { Combat = profile.Combat! with { Weapon = rifle } };
        BattleUnitSetup[] units =
        [
            .. scenario.Units
                .Where(unit => unit.Id.Value is "P3" or "H3")
                .Select(unit => unit with { Profile = Armed(unit.Profile!), Position = new(unit.Id.Value == "P3" ? 9 : 12, 7) }),
        ];
        BattleState state = BattleRules.Begin(BattleRules.Create(scenario with { Units = units }).State!).State;
        ShotPreview before = BattleRules.PreviewShot(state, new UnitId("P3"), new UnitId("H3"), FireMode.Snap);

        supplied.Clear();

        ShotPreview after = BattleRules.PreviewShot(state, new UnitId("P3"), new UnitId("H3"), FireMode.Snap);
        Assert.Equal(75, before.Plan!.Chance);
        Assert.Equal(before.Plan, after.Plan);
    }

    [Fact]
    public void TheExposedProfile_CannotBeModifiedThroughACast()
    {
        var mode = new WeaponMode(15, 0) { DistanceProfile = new DistancePoint[] { new(3, 15), new(6, 0) } };

        Assert.False(mode.DistanceProfile is DistancePoint[] or IList<DistancePoint>);
    }
}
