using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Immuabilité des tables de combat (M8-C01, M8-C05 ; mandat LOT-1W-TECH-01) : les listes fournies sont copiées, à la
/// construction comme par <c>with</c> ; les modifier ensuite ne change ni les tables, ni leur égalité, ni leur code de
/// hachage, ni les probabilités d'une bataille déjà créée, et les listes exposées ne sont pas modifiables.
/// </summary>
public class CombatTablesImmutabilityTests
{
    private static readonly int[] Accuracy = [44, 52, 60, 68, 76, 84];
    private static readonly int[] Loss = [8, 7, 6, 5, 4, 3];

    [Fact]
    public void MutatingTheSuppliedCollections_ChangesNeitherTheTables_NorTheirHash()
    {
        int[] accuracy = [.. Accuracy];
        List<int> loss = [.. Loss];
        var tables = new CombatTables(accuracy, loss);
        CombatTables copy = tables with { };
        int hash = tables.GetHashCode();

        accuracy[2] = 0;
        loss.Clear();

        Assert.Equal(Accuracy, tables.BaseAccuracy);
        Assert.Equal(Loss, tables.DistanceLossHalfPoints);
        Assert.Equal(tables, copy);
        Assert.Equal(CombatTables.Experimental, tables);
        Assert.Equal(hash, tables.GetHashCode());
    }

    /// <summary>Les listes données par <c>with</c>, différentes de celles d'origine, sont retenues puis protégées de même.</summary>
    [Fact]
    public void MutatingTheCollectionsSuppliedThroughWith_ChangesNothing()
    {
        int[] accuracy = [45, 53, 61, 69, 77, 85];
        int[] loss = [9, 8, 7, 6, 5, 4];
        CombatTables tables = CombatTables.Experimental with { BaseAccuracy = accuracy, DistanceLossHalfPoints = loss };

        accuracy[2] = 0;
        loss[2] = 99;

        Assert.Equal([45, 53, 61, 69, 77, 85], tables.BaseAccuracy);
        Assert.Equal([9, 8, 7, 6, 5, 4], tables.DistanceLossHalfPoints);
        Assert.Equal(Accuracy, CombatTables.Experimental.BaseAccuracy);
        Assert.Equal(Loss, CombatTables.Experimental.DistanceLossHalfPoints);
    }

    /// <summary>
    /// Dextérité 3, Perception 3, cible debout et découverte à 14 cases : 60 − 3 × (14 − 10) = 48 % en instantané, 63 % en
    /// visé (H1 est déclaré connu, car P1 ne voit pas au-delà de 12 cases). Chaque table est modifiée seule, pour qu'aucune ne masque l'autre.
    /// </summary>
    [Theory]
    [InlineData(FireMode.Snap, 48, true)]
    [InlineData(FireMode.Snap, 48, false)]
    [InlineData(FireMode.Aimed, 63, true)]
    [InlineData(FireMode.Aimed, 63, false)]
    public void MutatingASuppliedTable_ChangesNoProbabilityOfACreatedBattle(FireMode mode, int expected, bool mutateAccuracy)
    {
        int[] accuracy = [.. Accuracy];
        int[] loss = [.. Loss];
        BattleState state = Start(Scenario(
            Open(20, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E), Fighter("H1", Side.Hostile, 15, 2, Direction.W)],
            [Declare(Side.Player, "H1")],
            new CombatTables(accuracy, loss)));
        ShotPreview before = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);

        (mutateAccuracy ? accuracy : loss)[2] = 20;

        ShotPreview after = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);
        Assert.Equal(expected, before.Plan!.Chance);
        Assert.Equal(before.Plan, after.Plan);
    }

    [Fact]
    public void TheExposedTables_CannotBeModifiedThroughACast()
    {
        var supplied = new CombatTables((int[])[.. Accuracy], new List<int>(Loss));

        foreach (CombatTables tables in new[] { supplied, CombatTables.Experimental })
        {
            foreach (IReadOnlyList<int> exposed in new[] { tables.BaseAccuracy, tables.DistanceLossHalfPoints })
            {
                Assert.False(exposed is int[] or IList<int> or System.Collections.IList);
            }
        }
    }

    /// <summary>Une liste nulle reste refusée par la création de la bataille, comme avant la copie.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ANullTable_IsStillRefusedByTheCreation(bool nullAccuracy)
    {
        var tables = new CombatTables(nullAccuracy ? null! : Accuracy, nullAccuracy ? Loss : null!);
        BattleScenario scenario = Scenario(
            Open(6, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E), Fighter("H1", Side.Hostile, 4, 2, Direction.W)],
            tables: tables);

        Assert.Throws<ArgumentNullException>(() => BattleRules.Create(scenario));
    }
}
