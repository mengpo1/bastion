using Bastion.Simulation.Battle;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du producteur (LOT-1Q, I1). Ils fixent les textes et l'ordre des événements visibles que
/// le journal de la scène affiche (étapes 2 et 5 du README du client), ce que les tests d'acceptation ne couvrent pas.
/// Ils fixent aussi deux choix du producteur que le mandat ne tranche pas : le camp prime sur l'aptitude à la sélection,
/// et un libellé de relation blanc est refusé comme un libellé vide.
/// </summary>
public class BattleDevelopmentTests
{
    [Fact]
    public void MainBattleIsCreatedThenBegunWithPlayerRecovery()
    {
        BattleState created = Created(MainBattle());
        Assert.Equal((1, Side.Player, BattleStatus.Created), (created.Turn, created.ActiveSide, created.Status));
        Assert.Equal(new UnitResources(60, 60, 100, 20, 30, 50), created.ViewOf(Side.Player).Units.Single(u => u.Id == Id("P1")).Resources);

        BattleProgress begun = BattleRules.Begin(created);
        Assert.True(begun.Accepted);
        Assert.Equal((1, Side.Player, BattleStatus.AwaitingPlayer), (begun.State.Turn, begun.State.ActiveSide, begun.State.Status));
        Assert.Null(begun.State.Suspension);
        string[] expected =
        [
            "Tour 1 — phase Joueur : début.",
            "Tour 1 — P1 récupère : TU 30 → 60, énergie 50 → 70.",
            "Tour 1 — P2 récupère : TU 60 → 60, énergie 100 → 100.",
            "Tour 1 — P3 récupère : TU 0 → 60, énergie 0 → 20.",
            "Tour 1 — P4 récupère : TU 10 → 60, énergie 10 → 30.",
        ];
        Assert.Equal(expected, begun.EventsVisibleTo(Side.Player).Select(e => e.Message));

        SideView view = begun.State.ViewOf(Side.Player);
        Assert.Equal(["H1", "H3", "H4", "H5", "N1", "N2", "N3", "P1", "P2", "P3", "P4", "P5"], view.Units.Select(u => u.Id.Value));
        Assert.All(view.Units, u => Assert.Equal(u.Side == Side.Player, u.Resources is not null));
        Assert.All(view.Units, u => Assert.Equal([u.Side == Side.Player ? KnowledgeBasis.Own : KnowledgeBasis.Declared], u.Bases));

        // Adapté au LOT-1T (M7-C07, M7-C09) : avant, ["H1", "H2", "H3", "H4", "H5"] ; H5 (4,0), consciente, touche au repos
        // N3 (5,0) dès la création : le camp Hostile connaît N3 par contact.
        Assert.Equal(["H1", "H2", "H3", "H4", "H5", "N3"], begun.State.ViewOf(Side.Hostile).Units.Select(u => u.Id.Value));
        Assert.Equal([KnowledgeBasis.Contact], begun.State.ViewOf(Side.Hostile).Units.Single(u => u.Id == Id("N3")).Bases);

        Assert.Equal(BattleCommandRefusal.AlreadyStarted, BattleRules.Begin(begun.State).Refusal);
        Assert.Same(begun.State, BattleRules.Begin(begun.State).State);
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.EndPlayerPhase(created).Refusal);
    }

    [Fact]
    public void EndingThePlayerPhaseRunsHostileAndNeutralThenOpensTurnTwo()
    {
        BattleState awaiting = BattleRules.Begin(Created(MainBattle())).State;
        BattleProgress progress = BattleRules.EndPlayerPhase(awaiting);
        Assert.Equal((2, Side.Player, BattleStatus.AwaitingPlayer), (progress.State.Turn, progress.State.ActiveSide, progress.State.Status));

        // Événements réels : récupérations Hostile (H2 cachée comprise) et Neutres, contrôleurs sans action.
        Assert.Contains(progress.Events, e => e.Kind == PhaseEventKind.Recovered && e.Unit == new UnitId("H2"));
        Assert.DoesNotContain(progress.Events, e => e.Unit == new UnitId("H4") || e.Unit == new UnitId("N2"));

        string[] visible =
        [
            "Tour 1 — phase Joueur : fin.",
            "Tour 1 — phase Hostile : début.",
            "Tour 1 — phase Hostile : fin.",
            "Tour 1 — phase Neutre : début.",
            "Tour 1 — phase Neutre : fin.",
            "Début du tour 2.",
            "Tour 2 — phase Joueur : début.",
            "Tour 2 — P1 récupère : TU 60 → 60, énergie 70 → 90.",
            "Tour 2 — P2 récupère : TU 60 → 60, énergie 100 → 100.",
            "Tour 2 — P3 récupère : TU 60 → 60, énergie 20 → 40.",
            "Tour 2 — P4 récupère : TU 60 → 60, énergie 30 → 50.",
        ];
        Assert.Equal(visible, progress.EventsVisibleTo(Side.Player).Select(e => e.Message));
    }

    [Fact]
    public void OtherSideUnfitUnitIsNotOwn_AndBlankRelationLabelIsRefused()
    {
        BattleState begun = BattleRules.Begin(Created(MainBattle())).State;
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.CheckSelection(begun, Id("H4")).Refusal);

        BattleScenario main = MainBattle();
        foreach (SideRelations blank in new SideRelations[] { new(" ", "b", "c"), new("a", " ", "c"), new("a", "b", " ") })
        {
            BattleCreation creation = BattleRules.Create(main with { Relations = blank });
            Assert.Null(creation.State);
            Assert.Equal([BattleSetupErrorCode.InvalidRelations], creation.Errors.Select(e => e.Code));
        }
    }
}
