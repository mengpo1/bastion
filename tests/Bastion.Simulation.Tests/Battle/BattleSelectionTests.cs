using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Sélection (M6-C07, mandat §3.3) : contrôle sans effet, tenu par le client et validé par le moteur. Critères : TJ-05,
/// TJ-06, TJ-24 ; T1K-36, T1K-59, T1K-60, T1K-99 (partie sélection) ; M6-C16 pour l'unité cachée.
/// </summary>
public class BattleSelectionTests
{
    /// <summary>
    /// Joueur : P1 apte debout à 0 TU et 0 d'énergie, sans récupération ; P2 apte couchée ; P3 apte agenouillée ; P4
    /// consciente inapte ; P5 inconsciente ; P6 morte. Hostile : H1 apte déclarée, H2 apte cachée, H3 morte déclarée.
    /// Neutre : N1 inapte déclarée.
    /// </summary>
    private static BattleScenario Selection(bool withHiddenH2 = true)
    {
        var units = new List<BattleUnitSetup>
        {
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, resources: new UnitResources(60, 0, 100, 0, 0, 0)),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 5, 1, Direction.E, Posture.Prone, Prone),
            Unit("P3", Side.Player, UnitCondition.ConsciousFit, 2, 0, Direction.SW, Posture.Kneeling, Kneeling),
            Unit("P4", Side.Player, UnitCondition.ConsciousUnfit, 3, 0, resources: Profile(10, 10)),
            Unit("P5", Side.Player, UnitCondition.Unconscious, 4, 0, Direction.E, Posture.Prone, Prone),
            Unit("P6", Side.Player, UnitCondition.Dead, 5, 0, Direction.E, Posture.Prone, Prone),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 0, 1),
            Unit("H3", Side.Hostile, UnitCondition.Dead, 2, 1, Direction.E, Posture.Prone, Prone),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousUnfit, 3, 1),
        };
        if (withHiddenH2)
        {
            units.Add(Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 1, 1));
        }

        // Gabarit couché de 1 800 mm ancré par la tête : face à l'est, le corps s'étend vers l'ouest jusqu'à 1 650 mm du
        // centre de sa case. En (1,0), P2 chevaucherait P1 (x de −150 à 1 650 contre −300 à 300) ; en (5,1), il va de
        // x = 5 850 à 7 650, loin de N1 (x ≤ 4 800) et de P6 (ligne 0) : aucun chevauchement ni contact.
        return Scenario(OpenMap(7, 2), units, [Declare(Side.Player, "H1"), Declare(Side.Player, "H3"), Declare(Side.Player, "N1")]);
    }

    /// <summary>
    /// TJ-05 (QO-03, QO-05) : le Joueur sélectionne et resélectionne librement ses unités aptes, sans coût ni
    /// restauration. T1K-59 (A-2) : une apte à 0 TU et 0 d'énergie reste sélectionnable. T1K-99 : une apte couchée ou
    /// agenouillée aussi. La sélection ne change pas l'état : relevé public identique avant et après, et la suite de la
    /// bataille est la même qu'en l'absence de sélection.
    /// </summary>
    [Fact]
    public void TJ05_T1K59_T1K99_FitPlayerUnitsAreSelectableFreely_WithoutCostAndWithoutEffect()
    {
        BattleState state = Begun(Selection()).State;
        string before = Observe(state);
        string continuationWithoutSelection = Observe(BattleRules.EndPlayerPhase(state));

        foreach (string id in new[] { "P1", "P2", "P3", "P1", "P3", "P1" })
        {
            SelectionResult result = BattleRules.CheckSelection(state, Id(id));
            Assert.Equal(new SelectionResult(Id(id), BattleCommandRefusal.None), result);
        }

        Assert.Equal(before, Observe(state));
        Assert.Equal((0, 0), (ResourcesOf(state, "P1").Tu, ResourcesOf(state, "P1").Energy));
        Assert.Equal(continuationWithoutSelection, Observe(BattleRules.EndPlayerPhase(state)));
    }

    /// <summary>
    /// TJ-06 (QO-05, QO-08) et T1K-36 : une unité adverse, inapte, inconsciente ou morte n'est pas sélectionnable ; le
    /// refus est typé (<c>NotOwnUnit</c>, <c>UnitNotFit</c>, <c>UnknownUnit</c>) et sans effet. T1K-60 (A-2, A-10.1) : la
    /// consciente inapte qui a des TU est refusée, mais elle a récupéré à l'entrée de sa phase.
    /// </summary>
    [Fact]
    public void TJ06_T1K36_T1K60_OtherSidesAndUnfitUnitsAreRefused_TypedAndWithoutEffect()
    {
        BattleState state = Begun(Selection()).State;
        string before = Observe(state);

        foreach ((string id, BattleCommandRefusal expected) in new[]
        {
            ("P4", BattleCommandRefusal.UnitNotFit),
            ("P5", BattleCommandRefusal.UnitNotFit),
            ("P6", BattleCommandRefusal.UnitNotFit),
            ("H1", BattleCommandRefusal.NotOwnUnit),
            ("H3", BattleCommandRefusal.NotOwnUnit),
            ("N1", BattleCommandRefusal.NotOwnUnit),
            ("X9", BattleCommandRefusal.UnknownUnit),
        })
        {
            Assert.Equal(new SelectionResult(Id(id), expected), BattleRules.CheckSelection(state, Id(id)));
        }

        Assert.Equal(before, Observe(state));
        Assert.Equal(new UnitResources(60, 60, 100, 20, 60, 30), ResourcesOf(state, "P4"));
    }

    /// <summary>
    /// M6-C16, T1K-100 B, INV-8 : un identifiant d'unité cachée reçoit exactement la réponse qu'il recevrait si l'unité
    /// n'existait pas (même refus <c>UnknownUnit</c>, même message), et la même qu'un identifiant inexistant.
    /// </summary>
    [Fact]
    public void M6C16_HiddenUnitIsAnsweredExactlyLikeANonexistentUnit()
    {
        BattleState withHidden = Begun(Selection()).State;
        BattleState withoutHidden = Begun(Selection(withHiddenH2: false)).State;

        SelectionResult hidden = BattleRules.CheckSelection(withHidden, Id("H2"));
        SelectionResult absent = BattleRules.CheckSelection(withoutHidden, Id("H2"));

        Assert.Equal(BattleCommandRefusal.UnknownUnit, hidden.Refusal);
        Assert.Equal(Observe(absent), Observe(hidden));
        Assert.Equal(BattleRules.CheckSelection(withHidden, Id("X9")).Refusal, hidden.Refusal);
    }

    /// <summary>Mandat §3.3 : la sélection est refusée avant la première entrée de phase et pendant une suspension.</summary>
    [Fact]
    public void SelectionIsRefusedBeforeBeginAndDuringASuspension()
    {
        BattleState created = Created(Selection());
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.CheckSelection(created, Id("P1")).Refusal);

        BattleState suspended = Begun(MainBattle(Variant6Unfit)).State;
        Assert.Equal(BattleCommandRefusal.Suspended, BattleRules.CheckSelection(suspended, Id("H1")).Refusal);
        Assert.Equal(BattleCommandRefusal.Suspended, BattleRules.CheckSelection(suspended, Id("P1")).Refusal);
    }

    /// <summary>
    /// TJ-24 (QO-05, QO-12, QO-13), mandat §5 : aucune commande humaine ne peut viser une phase automatique. Les seules
    /// commandes de phase publiques sont <c>Begin</c> et <c>EndPlayerPhase</c>, qui ne prennent qu'un état, sans camp ;
    /// après toute commande acceptée, la bataille attend le Joueur (camp actif : Joueur) ou est suspendue, jamais en
    /// phase Hostile ou Neutre.
    /// </summary>
    [Fact]
    public void TJ24_NoHumanCommandCanTargetAnAutomaticPhase()
    {
        MethodInfo[] commands = typeof(BattleRules)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.ReturnType == typeof(BattleProgress))
            .OrderBy(method => method.Name, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(["Begin", "EndPlayerPhase"], commands.Select(method => method.Name));
        Assert.All(commands, method => Assert.Equal([typeof(BattleState)], method.GetParameters().Select(p => p.ParameterType)));

        foreach (BattleScenario scenario in new[] { Selection(), MainBattle(), MainBattle(Variant6Unfit), MainBattle(Variant7Unfit) })
        {
            BattleProgress progress = Begun(scenario);
            for (int command = 0; command < 3; command++)
            {
                if (progress.Accepted)
                {
                    Assert.True(
                        (progress.State.Status == BattleStatus.AwaitingPlayer && progress.State.ActiveSide == Side.Player)
                        || progress.State.Status == BattleStatus.Suspended,
                        $"statut {progress.State.Status}, camp actif {progress.State.ActiveSide}");
                }

                progress = BattleRules.EndPlayerPhase(progress.State);
            }
        }
    }
}
