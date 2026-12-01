using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Déterminisme (QO-13, M6-I07, INV-6, CT-11) : mêmes entrées, mêmes résultats ; une permutation des unités ou des
/// déclarations du scénario ne change ni l'état, ni les événements, ni les erreurs. Critère : TJ-18 ; essai de
/// permutation proposé par LOT-1L/02 L112. Aucune graine n'existe en I1 : aucune règle ne tire au hasard.
/// </summary>
public class BattleDeterminismTests
{
    /// <summary>Déroulement complet : création, première entrée, sélections, deux fins de phase.</summary>
    private static string Run(BattleScenario scenario)
    {
        BattleCreation creation = BattleRules.Create(scenario);
        var trace = new List<string> { Observe(creation.Errors) };
        if (creation.State is null)
        {
            return string.Join("\n", trace);
        }

        BattleProgress progress = BattleRules.Begin(creation.State);
        for (int step = 0; step < 3; step++)
        {
            // Relevé public complet, puis état réel et événements complets (accès interne).
            trace.Add(Observe(progress));
            trace.Add(Observe(progress.State.Units));
            trace.Add(Observe(progress.Events));
            trace.Add(Observe(progress.State.Suspension));
            foreach (Side side in Enum.GetValues<Side>())
            {
                trace.Add(Observe(progress.State.ViewOf(side)));
                trace.Add(Observe(progress.EventsVisibleTo(side)));
            }

            foreach (string id in new[] { "P1", "P4", "H1", "H2", "X9" })
            {
                trace.Add(Observe(BattleRules.CheckSelection(progress.State, Id(id))));
            }

            progress = BattleRules.EndPlayerPhase(progress.State);
        }

        return string.Join("\n", trace);
    }

    /// <summary>Scénario invalide : identifiant dupliqué, chevauchement, solde hors bornes, déclarations fautives.</summary>
    private static BattleScenario Invalid()
    {
        BattleScenario main = MainBattle();
        return main with
        {
            Units =
            [
                .. main.Units.Select(u => u.Id.Value == "P3" ? u with { Resources = Profile(61, 0) } : u),
                Unit("P1", Side.Player, UnitCondition.Dead, 7, 0, posture: Posture.Prone, body: Prone),
                Unit("X", Side.Neutral, UnitCondition.ConsciousFit, 1, 4),
                Unit("Y", Side.Hostile, UnitCondition.ConsciousUnfit, 2, 4),
            ],
            DeclaredKnowledge = [.. main.DeclaredKnowledge, Declare(Side.Player, "P2"), Declare(Side.Player, "Q"), Declare(Side.Hostile, "Q")],
        };
    }

    private static IEnumerable<T[]> Permutations<T>(IReadOnlyList<T> items)
    {
        int n = items.Count;
        yield return items.Reverse().ToArray();
        yield return items.Skip(5 % n).Concat(items.Take(5 % n)).ToArray();
        yield return items.Where((_, i) => i % 2 == 1).Concat(items.Where((_, i) => i % 2 == 0)).ToArray();
        yield return items.Select((item, i) => (item, key: (i * 5 + 3) % n)).OrderBy(p => p.key).Select(p => p.item).ToArray();
    }

    /// <summary>TJ-18 (QO-13) : deux exécutions des mêmes entrées, sur des objets distincts, sont identiques en tout point.</summary>
    [Fact]
    public void TJ18_SameInputsGiveTheSameResults()
    {
        foreach (Func<BattleScenario> scenario in new Func<BattleScenario>[] { () => MainBattle(), () => MainBattle(Variant6Unfit), () => MainBattle(Variant7Unfit), Invalid })
        {
            Assert.Equal(Run(scenario()), Run(scenario()));
        }
    }

    /// <summary>
    /// INV-6, CT-11 : quatre permutations des unités, et des déclarations, de la bataille principale, de ses variantes et
    /// d'un scénario invalide donnent les mêmes erreurs, les mêmes états réels, les mêmes événements, les mêmes vues et
    /// les mêmes réponses que l'ordre d'origine.
    /// </summary>
    [Fact]
    public void INV6_CT11_PermutingUnitsAndDeclarations_ChangesNeitherStateNorEventsNorErrors()
    {
        // Le scénario invalide l'est bien, avec plusieurs codes, dont deux erreurs de même code et de mêmes identifiants.
        Assert.Equal(
            [
                BattleSetupErrorCode.DuplicateUnitId,
                BattleSetupErrorCode.ResourceOutOfBounds,
                BattleSetupErrorCode.ConsciousUnitsOverlap,
                BattleSetupErrorCode.ConsciousUnitsOverlap,
                BattleSetupErrorCode.DeclarationUnknownUnit,
                BattleSetupErrorCode.DeclarationUnknownUnit,
                BattleSetupErrorCode.DeclarationOwnSide,
            ],
            BattleRules.Create(Invalid()).Errors.Select(e => e.Code));

        foreach (BattleScenario scenario in new[] { MainBattle(), MainBattle(Variant6Unfit), MainBattle(Variant7Unfit), Invalid() })
        {
            string reference = Run(scenario);
            List<BattleUnitSetup[]> units = Permutations(scenario.Units).ToList();
            List<DeclaredKnowledge[]> declarations = Permutations(scenario.DeclaredKnowledge).ToList();
            for (int index = 0; index < units.Count; index++)
            {
                Assert.Equal(reference, Run(scenario with { Units = units[index] }));
                Assert.Equal(reference, Run(scenario with { Units = units[index], DeclaredKnowledge = declarations[index] }));
            }
        }
    }
}
