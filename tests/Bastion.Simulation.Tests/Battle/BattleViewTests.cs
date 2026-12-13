using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Vues des camps et événements visibles (M6-C08, M6-C16, mandat §3.4). Critères : T1K-43, T1K-44, T1K-81, T1K-100 B ;
/// INV-8 pour la vue et les événements du Joueur.
/// </summary>
public class BattleViewTests
{
    /// <summary>
    /// Joueur : P1 apte, P2 inapte couchée. Hostile : H1 apte, H2 apte. Neutre : N1 apte, N2 morte. Le Joueur connaît
    /// H1 et N1 ; Hostile connaît P1, N1 et N2 ; Neutre ne déclare rien.
    /// </summary>
    private static BattleScenario Knowledge() => Scenario(
        OpenMap(6, 3), // gabarit couché de 1 800 mm : une colonne et une ligne de plus pour que le corps de N2, en (4,1), tienne
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, Direction.E, resources: Profile(30, 50)),
            // Couché ancré par la tête, face à l'est : en (1,0), son corps (x de −150 à 1 650) chevaucherait P1 ; en (1,1),
            // une ligne plus bas, il ne touche personne.
            Unit("P2", Side.Player, UnitCondition.ConsciousUnfit, 1, 1, Direction.E, Posture.Prone, Prone, Profile(10, 10)),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 0, Direction.S),
            Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 3, 0, Direction.SW),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, 4, 0, Direction.W),
            Unit("N2", Side.Neutral, UnitCondition.Dead, 4, 1, Direction.NW, Posture.Prone, Prone, Profile(0, 0)),
        ],
        [
            Declare(Side.Player, "H1"),
            Declare(Side.Player, "N1"),
            Declare(Side.Hostile, "P1"),
            Declare(Side.Hostile, "N1"),
            Declare(Side.Hostile, "N2"),
        ]);

    /// <summary>
    /// T1K-43 (QO-13) : chaque camp ne reçoit que ses informations autorisées. T1K-44 : la position d'une unité que
    /// Hostile ne connaît pas (P2) ne figure pas dans sa vue. T1K-81 (A-10.4) : une unité déclarée connue figure avec sa
    /// source <c>Declared</c> et sans ses ressources ; les unités du camp avec la source <c>Own</c> et leurs ressources.
    /// B-7 : la vue porte la carte entière. Les données d'une unité connue sont celles du scénario.
    /// </summary>
    [Fact]
    public void T1K43_T1K44_T1K81_EachSideSeesItsOwnUnitsWithResourcesAndItsDeclaredUnitsWithoutResources()
    {
        BattleScenario scenario = Knowledge();
        BattleState state = Begun(scenario).State;

        foreach ((Side observer, string[] own, string[] declared) in new[]
        {
            (Side.Player, new[] { "P1", "P2" }, new[] { "H1", "N1" }),
            (Side.Hostile, new[] { "H1", "H2" }, new[] { "N1", "N2", "P1" }),
            (Side.Neutral, new[] { "N1", "N2" }, Array.Empty<string>()),
        })
        {
            SideView view = state.ViewOf(observer);
            Assert.Equal(observer, view.Observer);
            Assert.Same(state.Map, view.Map);
            Assert.Equal(own.Concat(declared).Order(StringComparer.Ordinal), view.Units.Select(u => u.Id.Value).Order(StringComparer.Ordinal));
            Assert.Equal(view.Units.Select(u => u.Id.Value).Order(StringComparer.Ordinal), view.Units.Select(u => u.Id.Value));

            foreach (KnownUnit known in view.Units)
            {
                BattleUnitSetup setup = scenario.Units.Single(u => u.Id == known.Id);
                Assert.Equal(
                    (setup.Side, setup.Condition, setup.Posture, setup.Position, setup.Orientation, setup.Body.WidthMm, setup.Body.DepthMm, setup.Body.HeightMm),
                    (known.Side, known.Condition, known.Posture, known.Position, known.Orientation, known.WidthMm, known.DepthMm, known.HeightMm));
                if (own.Contains(known.Id.Value))
                {
                    Assert.Equal([KnowledgeBasis.Own], known.Bases);
                    Assert.NotNull(known.Resources);
                }
                else
                {
                    Assert.Equal([KnowledgeBasis.Declared], known.Bases);
                    Assert.Null(known.Resources);
                }
            }
        }

        Assert.Equal(new UnitResources(60, 60, 100, 20, 60, 70), state.ViewOf(Side.Player).Units.Single(u => u.Id == Id("P1")).Resources);
    }

    /// <summary>
    /// M6-C08, 1P-Q6 a : une déclaration reste valable pendant toute la bataille ; sur quatre cycles et après une
    /// suspension, la vue du Joueur garde les mêmes unités connues, avec les mêmes sources, et n'en gagne aucune.
    /// </summary>
    [Fact]
    public void M6C08_DeclarationsLastForTheWholeBattle_AcrossCyclesAndSuspension()
    {
        BattleProgress progress = Begun(Knowledge());
        string Known(BattleState state, Side side) =>
            Observe(state.ViewOf(side).Units.Select(u => (u.Id.Value, Bases: string.Join("+", u.Bases), u.Condition, u.Position)));
        string player = Known(progress.State, Side.Player);
        string hostile = Known(progress.State, Side.Hostile);

        for (int cycle = 0; cycle < 4; cycle++)
        {
            progress = BattleRules.EndPlayerPhase(progress.State);
            Assert.Equal(BattleCommandRefusal.None, progress.Refusal);
            Assert.Equal(player, Known(progress.State, Side.Player));
            Assert.Equal(hostile, Known(progress.State, Side.Hostile));
        }

        Assert.Equal(5, progress.State.Turn);

        BattleState suspended = Begun(MainBattle(Variant6Unfit)).State;
        Assert.Equal(BattleStatus.Suspended, suspended.Status);
        Assert.Equal(
            MainDeclared.Order(StringComparer.Ordinal),
            suspended.ViewOf(Side.Player).Units.Where(u => u.Bases.Contains(KnowledgeBasis.Declared)).Select(u => u.Id.Value).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// T1K-100 B, M6-C16, INV-8 : des unités cachées ne changent rien de ce que le Joueur observe. Deux batailles ne
    /// diffèrent que par deux unités cachées, H2 et N3 ; sans N3, le camp Neutre n'a aucune unité et sa phase est passée
    /// automatiquement, alors qu'avec N3 elle est terminée par son contrôleur. Après la première entrée et deux fins
    /// de phase, le relevé public complet (vue du Joueur, événements qui lui sont visibles, messages, statut, tour) est
    /// identique.
    /// </summary>
    [Fact]
    public void T1K100B_M6C16_HiddenUnitsChangeNothingThePlayerObserves()
    {
        BattleScenario World(bool withHidden)
        {
            var units = new List<BattleUnitSetup>
            {
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0),
                Unit("P2", Side.Player, UnitCondition.ConsciousUnfit, 1, 0),
                Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 0),
            };
            if (withHidden)
            {
                units.Add(Unit("H2", Side.Hostile, UnitCondition.ConsciousUnfit, 3, 0));
                units.Add(Unit("N3", Side.Neutral, UnitCondition.ConsciousFit, 4, 0));
            }

            return Scenario(OpenMap(5, 1), units, [Declare(Side.Player, "H1")]);
        }

        BattleProgress hidden = Begun(World(true));
        BattleProgress absent = Begun(World(false));
        Assert.Equal(Observe(absent), Observe(hidden));
        for (int cycle = 0; cycle < 2; cycle++)
        {
            hidden = BattleRules.EndPlayerPhase(hidden.State);
            absent = BattleRules.EndPlayerPhase(absent.State);
            Assert.Equal(Observe(absent), Observe(hidden));
        }

        // Les mondes diffèrent bien dans l'état réel : la phase Neutre n'y est pas traitée de la même façon.
        Assert.Contains(hidden.Events, e => e.Side == Side.Neutral && e.Kind == PhaseEventKind.ControllerEndedPhase);
        Assert.Contains(absent.Events, e => e.Side == Side.Neutral && e.Kind == PhaseEventKind.PhasePassedWithoutFitUnit);
    }

    /// <summary>
    /// Mandat §3.4, M6-C16, T1K-43, T1K-44 : pour chaque camp observateur, <c>EventsVisibleTo</c> détaille les
    /// récupérations de ses propres unités, telles qu'elles ont eu lieu ; pour les phases des autres camps, il ne montre
    /// que leur entrée et une fin, sans unité, sans solde, sans récupération ni motif de passage.
    /// </summary>
    [Fact]
    public void EventsVisibleTo_DetailOnlyTheObserversOwnUnits_AndShowOtherPhasesWithoutDetail()
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(Begun(Knowledge()).State);
        PhaseEventKind[] detailKinds = [PhaseEventKind.Recovered, PhaseEventKind.PhasePassedWithoutFitUnit, PhaseEventKind.ControllerEndedPhase];

        foreach (Side observer in Enum.GetValues<Side>())
        {
            IReadOnlyList<PhaseEvent> visible = progress.EventsVisibleTo(observer);

            Assert.Equal(
                Observe(progress.Events.Where(e => e.Kind == PhaseEventKind.Recovered && e.Side == observer)),
                Observe(visible.Where(e => e.Kind == PhaseEventKind.Recovered)));

            IEnumerable<PhaseEvent> others = visible.Where(e => e.Side != observer && e.Kind != PhaseEventKind.TurnStarted && e.Kind != PhaseEventKind.Suspended);
            Assert.All(others, e =>
            {
                Assert.DoesNotContain(e.Kind, detailKinds);
                Assert.Null(e.Unit);
                Assert.Equal((0, 0, 0, 0), (e.TuBefore, e.TuAfter, e.EnergyBefore, e.EnergyAfter));
            });

            // Chaque phase d'un autre camp, ouverte et close dans cette commande, montre son entrée et sa fin ; la phase
            // Joueur du tour 2, ouverte et en attente, n'a pas encore de fin.
            foreach ((Side side, int turn) in PhaseEntries(progress).Where(entry => entry.Side != observer && entry != (Side.Player, progress.State.Turn)))
            {
                Assert.Contains(visible, e => e.Kind == PhaseEventKind.PhaseEntered && e.Side == side && e.Turn == turn);
                Assert.Contains(visible, e => e.Kind != PhaseEventKind.PhaseEntered && e.Side == side && e.Turn == turn);
            }

            foreach (PhaseEvent e in visible.Where(e => e.Unit is not null))
            {
                Assert.Equal(observer, e.Side);
            }
        }

        // T1K-44 : Hostile ne voit aucune récupération du Joueur, ni l'identifiant d'une unité du Joueur.
        Assert.DoesNotContain(progress.EventsVisibleTo(Side.Hostile), e => e.Unit is UnitId id && id.Value.StartsWith('P'));
    }
}
