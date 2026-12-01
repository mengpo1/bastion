using System.Reflection;
using System.Runtime.CompilerServices;
using Bastion.Simulation.Battle;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Relations entre camps (QO-14, mandat §3.5) : trois libellés opaques, conservés sans interprétation et sans moyen de
/// les changer en cours de bataille. Critères : T1K-46, T1K-47. Le refus d'un libellé vide est vérifié par
/// <c>BattleCreationTests</c> (<c>InvalidRelations</c>).
/// </summary>
public class BattleRelationsTests
{
    /// <summary>
    /// T1K-46 : les relations sont un paramètre du scénario, conservé tel quel, indépendant de l'ordre des phases ; deux
    /// scénarios qui ne diffèrent que par leurs relations ont les mêmes phases, événements et vues.
    /// </summary>
    [Fact]
    public void T1K46_RelationsAreAScenarioParameter_KeptAsGiven_AndIndependentOfThePhaseOrder()
    {
        var first = new SideRelations("hostiles", "neutres", "hostiles");
        var second = new SideRelations("alliés", "alliés", "en paix");
        BattleProgress a = Begun(MainBattle() with { Relations = first });
        BattleProgress b = Begun(MainBattle() with { Relations = second });

        for (int cycle = 0; cycle < 2; cycle++)
        {
            Assert.Equal(first, a.State.Relations);
            Assert.Equal(second, b.State.Relations);
            Assert.Equal(PhaseEntries(a), PhaseEntries(b));
            Assert.Equal(Observe(a.Events), Observe(b.Events));
            foreach (Side side in Enum.GetValues<Side>())
            {
                Assert.Equal(Observe(a.State.ViewOf(side)), Observe(b.State.ViewOf(side)));
            }

            a = BattleRules.EndPlayerPhase(a.State);
            b = BattleRules.EndPlayerPhase(b.State);
        }
    }

    /// <summary>
    /// T1K-47 : les relations sont stables pendant toute la bataille. Elles restent celles de la création après chaque
    /// commande ; l'état n'a pas de modificateur ; aucune commande publique ne prend de relations ; les libellés de
    /// <see cref="SideRelations"/> ne s'écrivent qu'à l'initialisation.
    /// </summary>
    [Fact]
    public void T1K47_RelationsCannotChangeDuringTheBattle()
    {
        var relations = new SideRelations("r1", "r2", "r3");
        BattleState created = Created(MainBattle() with { Relations = relations });
        BattleProgress progress = BattleRules.Begin(created);
        for (int cycle = 0; cycle < 3; cycle++)
        {
            Assert.Same(created.Relations, progress.State.Relations);
            progress = BattleRules.EndPlayerPhase(progress.State);
        }

        Assert.Equal(new SideRelations("r1", "r2", "r3"), progress.State.Relations);

        PropertyInfo stateRelations = typeof(BattleState).GetProperty(nameof(BattleState.Relations))!;
        Assert.Null(stateRelations.GetSetMethod(nonPublic: true));

        foreach (Type type in new[] { typeof(BattleRules), typeof(BattleState), typeof(BattleProgress), typeof(SideView) })
        {
            IEnumerable<MethodInfo> methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance);
            Assert.DoesNotContain(methods, method => method.GetParameters().Any(p => p.ParameterType == typeof(SideRelations)));
        }

        foreach (PropertyInfo label in typeof(SideRelations).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.PropertyType == typeof(string)))
        {
            MethodInfo? setter = label.GetSetMethod();
            Assert.True(
                setter is null || setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)),
                $"{label.Name} a un modificateur public autre qu'à l'initialisation.");
        }
    }
}
