using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Turns;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Phases, récupérations et suspensions (M6-C02 à M6-C06, mandat §3.2). Critères : TJ-01 à TJ-04, TJ-08 à TJ-10,
/// TJ-19, TJ-21, TJ-28 ; T1K-29, T1K-31 à T1K-33, T1K-54 à T1K-57, T1K-61, T1K-62, T1K-73, T1K-75, T1K-76, T1K-78,
/// T1K-87, T1K-91, T1K-97, T1K-98, T1K-99 (partie phase). Les événements complets et le motif de suspension sont lus par
/// l'accès interne ; tout le reste par la surface publique.
/// </summary>
public class BattlePhaseTests
{
    /// <summary>Message unique de suspension, recopié du mandat (§3.2 ; 1P-Q5, 1Q-A10.3).</summary>
    private const string Suspended = "Bataille suspendue : aucune unité jouable.";

    /// <summary>Libellés qu'aucun texte destiné au Joueur ne doit porter (1Q-A10.3, INV-8).</summary>
    private static readonly string[] InternalReasonLabels =
        ["aucun camp apte", "contrôleurs inactifs", "joueur sans unité apte", "A-10.3", "B-3", "NoSideFit", "PlayerWithoutFitUnit"];

    /// <summary>Plafonds 50 TU et 40 d'énergie ; récupérations 7 et 3 ; soldes donnés.</summary>
    private static UnitResources Small(int tu, int energy) => new(50, 7, 40, 3, tu, energy);

    /// <summary>
    /// Scénario des cycles : chaque camp a des unités de chaque état. Le Joueur : P1 apte, P2 inapte, P3 inconsciente,
    /// P4 morte ; Hostile : H1 apte, H2 inapte, H3 morte ; Neutre : N1 apte (ou inapte), N2 inconsciente. Les
    /// conscientes partent de 0 TU et 0 d'énergie, les autres de 5 et 5. Gabarit couché de 1 800 mm, ancré par la tête : les
    /// corps, orientés à l'est, vont de 1 650 mm à l'ouest du centre de leur case à 150 mm à l'est. La carte garde la colonne
    /// et la ligne ajoutées pour le volume centré de la première rédaction, dont le corps de N2, en dernière colonne, débordait.
    /// </summary>
    private static BattleScenario Cycles(UnitCondition n1 = UnitCondition.ConsciousFit) => Scenario(
        OpenMap(6, 3),
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, resources: Small(0, 0)),
            Unit("P2", Side.Player, UnitCondition.ConsciousUnfit, 1, 0, resources: Small(0, 0)),
            Unit("P3", Side.Player, UnitCondition.Unconscious, 2, 0, orientation: Direction.E, posture: Posture.Prone, body: Prone, resources: Small(5, 5)),
            Unit("P4", Side.Player, UnitCondition.Dead, 3, 0, orientation: Direction.E, posture: Posture.Prone, body: Prone, resources: Small(5, 5)),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 0, 1, resources: Small(0, 0)),
            Unit("H2", Side.Hostile, UnitCondition.ConsciousUnfit, 1, 1, resources: Small(0, 0)),
            Unit("H3", Side.Hostile, UnitCondition.Dead, 2, 1, orientation: Direction.E, posture: Posture.Prone, body: Prone, resources: Small(5, 5)),
            Unit("N1", Side.Neutral, n1, 3, 1, resources: Small(0, 0)),
            Unit("N2", Side.Neutral, UnitCondition.Unconscious, 4, 1, orientation: Direction.E, posture: Posture.Prone, body: Prone, resources: Small(5, 5)),
        ]);

    private static (int Tu, int Energy) Balance(BattleState state, string id)
    {
        UnitResources resources = ResourcesOf(state, id);
        return (resources.Tu, resources.Energy);
    }

    /// <summary>Soldes après k récupérations de 7 TU et 3 d'énergie depuis 0, plafonnées à 50 et 40.</summary>
    private static (int Tu, int Energy) After(int recoveries) => (Math.Min(7 * recoveries, 50), Math.Min(3 * recoveries, 40));

    /// <summary>Événements d'entrée, de récupération et de fin d'une phase, dans leur ordre (accès interne).</summary>
    private static (PhaseEventKind Kind, Side Side, string? Unit)[] PhaseOf(BattleProgress progress, Side side, int turn) =>
        progress.Events
            .Where(e => e.Side == side && e.Turn == turn && e.Kind is PhaseEventKind.PhaseEntered or PhaseEventKind.Recovered
                or PhaseEventKind.PhasePassedWithoutFitUnit or PhaseEventKind.ControllerEndedPhase)
            .Select(e => (e.Kind, e.Side, e.Unit?.Value))
            .ToArray();

    // ------------------------------------------------------------------------------------------------
    // Départ, cycles et récupérations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// M6-C02, A-9 : la bataille créée est au tour 1, phase Joueur, sans récupération (T1K-61 : soldes validés puis
    /// laissés tels quels, aucun bonus de création) ; la première entrée en phase Joueur récupère les seules unités
    /// conscientes du Joueur (TJ-08, première entrée comprise) ; Hostile et Neutre ne sont pas restaurés au lancement
    /// global (TJ-09, T1K-62).
    /// </summary>
    [Fact]
    public void M6C02_T1K61_T1K62_CreationRecoversNothing_FirstEntryRecoversOnlyThePlayer()
    {
        BattleState created = Created(Cycles());
        Assert.Equal((1, Side.Player, BattleStatus.Created), (created.Turn, created.ActiveSide, created.Status));
        Assert.Equal((0, 0), Balance(created, "P1"));
        Assert.Equal((0, 0), Balance(created, "H1"));

        BattleProgress begun = BattleRules.Begin(created);

        Assert.Equal(BattleCommandRefusal.None, begun.Refusal);
        Assert.Equal((1, Side.Player, BattleStatus.AwaitingPlayer), (begun.State.Turn, begun.State.ActiveSide, begun.State.Status));
        Assert.Equal([(Side.Player, 1)], PhaseEntries(begun));
        Assert.Equal(After(1), Balance(begun.State, "P1"));
        Assert.Equal(After(1), Balance(begun.State, "P2"));
        Assert.Equal((5, 5), Balance(begun.State, "P3"));
        Assert.Equal((5, 5), Balance(begun.State, "P4"));
        foreach (string other in new[] { "H1", "H2", "N1" })
        {
            Assert.Equal((0, 0), Balance(begun.State, other));
        }

        // L'état créé est conservé tel quel : aucune récupération ne lui a été appliquée.
        Assert.Equal((0, 0), Balance(created, "P1"));
        Assert.Equal(BattleStatus.Created, created.Status);
    }

    /// <summary>
    /// TJ-01, TJ-02, M6-C05 : ordre Joueur, Hostile, Neutre, puis Joueur au tour suivant ; le tour augmente une fois par
    /// cycle, au retour effectif en phase Joueur, et non à chaque phase. TJ-08, TJ-09, TJ-10, A-10.1 : à chaque entrée,
    /// les seules unités conscientes du camp, aptes ou inaptes, récupèrent une fois ; jamais celles des autres camps ;
    /// jamais les inconscientes ni les mortes. TJ-21 : les soldes du Joueur sont conservés pendant les phases Hostile et
    /// Neutre. T1K-73 : l'inconsciente reste représentée, inapte, et ne se réveille pas.
    /// </summary>
    [Fact]
    public void TJ01_TJ02_TJ08_TJ09_TJ10_TJ21_T1K73_ThreeCyclesFollowTheOrderAndEachSideRecoversOncePerEntry()
    {
        BattleProgress progress = Begun(Cycles());
        for (int cycle = 1; cycle <= 3; cycle++)
        {
            BattleState before = progress.State;
            progress = BattleRules.EndPlayerPhase(before);

            Assert.Equal(BattleCommandRefusal.None, progress.Refusal);
            Assert.Equal((cycle + 1, Side.Player, BattleStatus.AwaitingPlayer), (progress.State.Turn, progress.State.ActiveSide, progress.State.Status));
            Assert.Equal([(Side.Hostile, cycle), (Side.Neutral, cycle), (Side.Player, cycle + 1)], PhaseEntries(progress));
            Assert.Single(progress.Events, e => e.Kind == PhaseEventKind.TurnStarted);

            // TJ-21 et TJ-09 : aucune récupération d'une unité hors de la phase de son camp.
            Assert.All(
                progress.Events.Where(e => e.Kind == PhaseEventKind.Recovered),
                e => Assert.Equal(e.Side, before.ViewOf(e.Side).Units.Single(u => u.Id == e.Unit).Side));

            // Le Joueur a eu cycle + 1 entrées, Hostile et Neutre cycle entrées.
            Assert.Equal(After(cycle + 1), Balance(progress.State, "P1"));
            Assert.Equal(After(cycle + 1), Balance(progress.State, "P2"));
            Assert.Equal(After(cycle), Balance(progress.State, "H1"));
            Assert.Equal(After(cycle), Balance(progress.State, "H2"));
            Assert.Equal(After(cycle), Balance(progress.State, "N1"));
            foreach (string body in new[] { "P3", "P4", "H3", "N2" })
            {
                Assert.Equal((5, 5), Balance(progress.State, body));
                Assert.DoesNotContain(progress.Events, e => e.Unit == Id(body));
            }
        }

        // T1K-73 : l'inconsciente du Joueur est toujours représentée, inconsciente, et non sélectionnable.
        Assert.Equal(UnitCondition.Unconscious, progress.State.ViewOf(Side.Player).Units.Single(u => u.Id == Id("P3")).Condition);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.CheckSelection(progress.State, Id("P3")).Refusal);
    }

    /// <summary>
    /// TJ-03, TJ-04, T1K-55, M6-C03 : à l'entrée de phase, dans l'ordre d'A-10.2, le camp devient actif, ses
    /// conscientes récupèrent, puis, sans unité apte, la phase est passée automatiquement (QO-09) ; avec une unité apte,
    /// Hostile ou Neutre est terminée par son contrôleur sans action (QO-12). Rien d'autre ne change.
    /// </summary>
    [Fact]
    public void TJ03_TJ04_T1K55_RecoveryComesFirst_ThenAutomaticPassOrControllerEndWithoutAction()
    {
        BattleProgress begun = Begun(Cycles(n1: UnitCondition.ConsciousUnfit));
        BattleProgress progress = BattleRules.EndPlayerPhase(begun.State);

        Assert.Equal(
            [
                (PhaseEventKind.PhaseEntered, Side.Hostile, null),
                (PhaseEventKind.Recovered, Side.Hostile, "H1"),
                (PhaseEventKind.Recovered, Side.Hostile, "H2"),
                (PhaseEventKind.ControllerEndedPhase, Side.Hostile, null),
            ],
            PhaseOf(progress, Side.Hostile, 1));
        Assert.Equal(
            [
                (PhaseEventKind.PhaseEntered, Side.Neutral, null),
                (PhaseEventKind.Recovered, Side.Neutral, "N1"),
                (PhaseEventKind.PhasePassedWithoutFitUnit, Side.Neutral, null),
            ],
            PhaseOf(progress, Side.Neutral, 1));

        // Sans action : hors des soldes, toutes les unités sont identiques (case, orientation, état, posture).
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.Equal(
                Observe(begun.State.ViewOf(side).Units.Select(u => u with { Resources = null })),
                Observe(progress.State.ViewOf(side).Units.Select(u => u with { Resources = null })));
        }

        Assert.Equal(2, progress.State.Turn);
    }

    /// <summary>
    /// T1K-31, T1K-32 (QO-10) : des unités de même type (même emprise) gardent leurs plafonds et leurs récupérations
    /// propres, donnés par le scénario, sans profil résolu par le moteur (QO-11, CT-05). T1K-33 : une récupération
    /// supérieure au plafond est bornée par min(…), ressource par ressource, indépendamment.
    /// </summary>
    [Fact]
    public void T1K31_T1K32_T1K33_RecoveriesAreIndividualAndBoundedPerResource()
    {
        BattleState state = Begun(Scenario(
            OpenMap(4, 1),
            [
                Unit("A", Side.Player, UnitCondition.ConsciousFit, 0, 0, resources: new UnitResources(50, 7, 40, 3, 45, 39)),
                Unit("B", Side.Player, UnitCondition.ConsciousFit, 1, 0, resources: new UnitResources(30, 11, 90, 25, 0, 10)),
                Unit("C", Side.Player, UnitCondition.ConsciousUnfit, 2, 0, resources: new UnitResources(20, 25, 10, 0, 5, 4)),
                Unit("D", Side.Player, UnitCondition.ConsciousFit, 3, 0, resources: new UnitResources(60, 60, 100, 20, 60, 100)),
            ])).State;

        Assert.Equal(new UnitResources(50, 7, 40, 3, 50, 40), ResourcesOf(state, "A"));
        Assert.Equal(new UnitResources(30, 11, 90, 25, 11, 35), ResourcesOf(state, "B"));
        Assert.Equal(new UnitResources(20, 25, 10, 0, 20, 4), ResourcesOf(state, "C"));
        Assert.Equal(new UnitResources(60, 60, 100, 20, 60, 100), ResourcesOf(state, "D"));
    }

    /// <summary>
    /// Critère C7, parité des formules : pour les mêmes paramètres et soldes, la récupération d'une entrée de phase
    /// (Joueur à <c>Begin</c>, Hostile à <c>EndPlayerPhase</c>) donne exactement les soldes de
    /// <see cref="TurnRules.EndTurn"/> (MEC-0004 §3.1), y compris aux bornes et avec des récupérations de
    /// <see cref="int.MaxValue"/>. T1K-56, T1K-57, T1K-87 : la fin de tour de MEC-0004 garde son déclenchement et son
    /// contrat (tour + 1, soldes plafonnés) et l'état de bataille ne contient aucun <see cref="TurnState"/> (M6-I02) ;
    /// la non-régression complète repose sur les tests de <c>Turns/</c>, inchangés.
    /// </summary>
    [Fact]
    public void C7_RecoveryFormulaMatchesTurnRulesEndTurn_T1K56_T1K57_T1K87()
    {
        int[] caps = [1, 60, 100, int.MaxValue];
        int[] recoveries = [0, 1, 20, 60, 61, int.MaxValue];
        var profiles = new List<(int Max, int Recovery, int Current)>();
        foreach (int cap in caps)
        {
            foreach (int recovery in recoveries)
            {
                foreach (int current in new[] { 0, cap / 2, cap })
                {
                    profiles.Add((cap, recovery, current));
                }
            }
        }

        // Chaque unité combine un profil de TU et un autre profil d'énergie ; 72 unités du Joueur, 8 Hostiles.
        var units = new List<BattleUnitSetup>();
        for (int index = 0; index < profiles.Count; index++)
        {
            (int maxTu, int tuRecovery, int tu) = profiles[index];
            (int maxEnergy, int energyRecovery, int energy) = profiles[(index * 7 + 3) % profiles.Count];
            var resources = new UnitResources(maxTu, tuRecovery, maxEnergy, energyRecovery, tu, energy);
            units.Add(Unit($"P{index:D2}", Side.Player, UnitCondition.ConsciousFit, index % 9, index / 9, resources: resources));
            if (index % 9 == 0)
            {
                units.Add(Unit($"H{index:D2}", Side.Hostile, UnitCondition.ConsciousUnfit, index % 9, 8 + (index / 9), resources: resources));
            }
        }

        BattleProgress begun = Begun(Scenario(OpenMap(9, 16), units));
        BattleState afterHostile = BattleRules.EndPlayerPhase(begun.State).State;
        var unitModel = new MovementModel(OpenMap(1, 1), MovementRules.Initial, Standing);
        foreach (BattleUnitSetup unit in units)
        {
            UnitResources r = unit.Resources;
            var rules = new TurnRules(r.MaxTu, r.TuRecovery, r.MaxEnergy, r.EnergyRecovery);
            TurnState start = rules.Start(unitModel.CreateState(At(0, 0), Direction.N, r.Tu, r.Energy));
            TurnOutcome outcome = rules.EndTurn(start);
            Assert.Equal(start.Turn + 1, outcome.After.Turn);

            BattleState observed = unit.Side == Side.Player ? begun.State : afterHostile;
            Assert.Equal((outcome.After.Unit.Tu, outcome.After.Unit.Energy), Balance(observed, unit.Id.Value));
        }

        // M6-I02 : aucun membre de l'état de bataille, public ou interne, n'est un TurnState ou un TurnRules.
        foreach (Type type in new[] { typeof(BattleState), typeof(BattleProgress), typeof(SideView) })
        {
            IEnumerable<Type> memberTypes = type
                .GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .Select(member => member switch { FieldInfo f => f.FieldType, PropertyInfo p => p.PropertyType, _ => typeof(void) });
            Assert.DoesNotContain(memberTypes, t => t == typeof(TurnState) || t == typeof(TurnRules));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Attente explicite du Joueur
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// TJ-19, T1K-54, T1K-91, M6-C04 : un Joueur dont la seule unité apte est à 0 TU et 0 d'énergie, sans récupération,
    /// reste en attente : sa phase ne s'achève que sur la commande explicite, sans suspension B-3 (épuisement n'est pas
    /// inaptitude). T1K-99 (partie phase), B-8 : un Joueur dont toutes les unités aptes sont agenouillées ou couchées
    /// reste apte et garde la commande de fin de phase, sans suspension pour ce seul motif.
    /// </summary>
    [Fact]
    public void TJ19_T1K54_T1K91_T1K99_APlayerWithAFitUnitAwaitsTheExplicitEnd_WhateverItsResourcesOrPosture()
    {
        BattleScenario exhausted = Scenario(
            OpenMap(3, 1),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, resources: new UnitResources(60, 0, 100, 0, 0, 0)),
                Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 0),
            ]);
        // Couché ancré par la tête, face à l'est, P2 s'étend jusqu'à 1 650 mm à l'ouest du centre de sa case : en (1,0), il
        // chevaucherait P1 (x de −150 à 1 650 contre −300 à 300). La carte reçoit une ligne de plus, et P2 passe en (1,1).
        BattleScenario notStanding = Scenario(
            OpenMap(4, 2),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0, Direction.E, Posture.Kneeling, Kneeling),
                Unit("P2", Side.Player, UnitCondition.ConsciousFit, 1, 1, Direction.E, Posture.Prone, Prone),
                Unit("P3", Side.Player, UnitCondition.ConsciousUnfit, 2, 0),
                Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 3, 0),
            ]);

        foreach (BattleScenario scenario in new[] { exhausted, notStanding })
        {
            BattleProgress begun = Begun(scenario);
            Assert.Equal((1, Side.Player, BattleStatus.AwaitingPlayer), (begun.State.Turn, begun.State.ActiveSide, begun.State.Status));
            Assert.Null(begun.State.Suspension);
            Assert.DoesNotContain(begun.Events, e => e.Kind is PhaseEventKind.PhasePassedWithoutFitUnit or PhaseEventKind.Suspended);

            // Ni la lecture des vues ni les sélections ne terminent la phase.
            foreach (KnownUnit unit in begun.State.ViewOf(Side.Player).Units)
            {
                BattleRules.CheckSelection(begun.State, unit.Id);
            }

            Assert.Equal(BattleStatus.AwaitingPlayer, begun.State.Status);

            BattleProgress ended = BattleRules.EndPlayerPhase(begun.State);
            Assert.Equal((2, Side.Player, BattleStatus.AwaitingPlayer), (ended.State.Turn, ended.State.ActiveSide, ended.State.Status));
        }

        Assert.Equal((0, 0), Balance(BattleRules.EndPlayerPhase(Begun(exhausted).State).State, "P1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Suspensions
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// TJ-28, T1K-75, B-3, B-6 : le Joueur n'a aucune unité apte, Hostile en a une, les contrôleurs sont sans action.
    /// Les trois phases du cycle sont ouvertes, récupérées puis passées ou terminées, et comptées ; la bataille est
    /// suspendue à la clôture, au tour 1, sans issue, avec le motif interne B-3 (« joueur sans unité apte, contrôleurs
    /// inactifs ») et le message unique.
    /// </summary>
    [Fact]
    public void TJ28_T1K75_PlayerWithoutFitUnit_CycleIsPassedAndCounted_ThenSuspendedWithReasonB3()
    {
        BattleProgress progress = Begun(Scenario(
            OpenMap(4, 1),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousUnfit, 0, 0, resources: Small(0, 0)),
                Unit("P2", Side.Player, UnitCondition.Dead, 1, 0, Direction.E, Posture.Prone, Prone, Small(0, 0)),
                Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 0, resources: Small(0, 0)),
                Unit("N1", Side.Neutral, UnitCondition.ConsciousUnfit, 3, 0, resources: Small(0, 0)),
            ]));

        Assert.Equal([(Side.Player, 1), (Side.Hostile, 1), (Side.Neutral, 1)], PhaseEntries(progress));
        Assert.Equal(
            [(PhaseEventKind.PhaseEntered, Side.Player, null), (PhaseEventKind.Recovered, Side.Player, "P1"), (PhaseEventKind.PhasePassedWithoutFitUnit, Side.Player, null)],
            PhaseOf(progress, Side.Player, 1));
        Assert.Equal(
            [(PhaseEventKind.PhaseEntered, Side.Hostile, null), (PhaseEventKind.Recovered, Side.Hostile, "H1"), (PhaseEventKind.ControllerEndedPhase, Side.Hostile, null)],
            PhaseOf(progress, Side.Hostile, 1));
        Assert.Equal(
            [(PhaseEventKind.PhaseEntered, Side.Neutral, null), (PhaseEventKind.Recovered, Side.Neutral, "N1"), (PhaseEventKind.PhasePassedWithoutFitUnit, Side.Neutral, null)],
            PhaseOf(progress, Side.Neutral, 1));
        Assert.Equal(PhaseEventKind.Suspended, progress.Events[^1].Kind);
        Assert.DoesNotContain(progress.Events, e => e.Kind == PhaseEventKind.TurnStarted);

        Assert.Equal((1, BattleStatus.Suspended), (progress.State.Turn, progress.State.Status));
        Assert.Equal(SuspensionReason.PlayerWithoutFitUnit, progress.State.Suspension);
        Assert.Equal(Suspended, progress.Message);
        Assert.Equal(After(1), Balance(progress.State, "P1"));
        Assert.Equal(After(1), Balance(progress.State, "H1"));
    }

    /// <summary>
    /// T1K-29, T1K-76, T1K-97, A-10.3 : aucun camp n'a d'unité apte, dès l'état initial, et même sans aucune unité ; les
    /// trois phases sont ouvertes, les conscientes récupèrent, chaque phase est passée, puis la bataille est suspendue
    /// avec le motif A-10.3 (« aucun camp apte »), prioritaire sur B-3, au tour 1, avec le même message.
    /// </summary>
    [Fact]
    public void T1K29_T1K76_T1K97_NoSideFit_EveryPhaseIsPassed_ThenSuspendedWithPriorityReasonA103()
    {
        // Gabarit couché de 1 800 mm, ancré par la tête : corps orientés à l'est, de 1 650 mm à l'ouest du centre de leur case
        // à 150 mm à l'est. La carte garde la colonne ajoutée pour le volume centré de la première rédaction, dont le corps de
        // N1 débordait.
        BattleScenario noFit = Scenario(
            OpenMap(5, 1),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousUnfit, 0, 0, resources: Small(0, 0)),
                Unit("H1", Side.Hostile, UnitCondition.Unconscious, 1, 0, Direction.E, Posture.Prone, Prone, Small(0, 0)),
                Unit("H2", Side.Hostile, UnitCondition.ConsciousUnfit, 2, 0, resources: Small(0, 0)),
                Unit("N1", Side.Neutral, UnitCondition.Dead, 3, 0, Direction.E, Posture.Prone, Prone, Small(0, 0)),
            ]);
        BattleScenario empty = Scenario(OpenMap(2, 2), []);

        foreach (BattleScenario scenario in new[] { noFit, empty })
        {
            BattleProgress progress = Begun(scenario);
            Assert.Equal([(Side.Player, 1), (Side.Hostile, 1), (Side.Neutral, 1)], PhaseEntries(progress));
            foreach (Side side in Enum.GetValues<Side>())
            {
                Assert.Equal(PhaseEventKind.PhasePassedWithoutFitUnit, PhaseOf(progress, side, 1)[^1].Kind);
                Assert.DoesNotContain(PhaseOf(progress, side, 1), e => e.Kind == PhaseEventKind.ControllerEndedPhase);
            }

            Assert.Equal((1, BattleStatus.Suspended), (progress.State.Turn, progress.State.Status));
            Assert.Equal(SuspensionReason.NoSideFit, progress.State.Suspension);
            Assert.Equal(Suspended, progress.Message);
        }

        BattleState suspended = Begun(noFit).State;
        Assert.Equal(After(1), Balance(suspended, "P1"));
        Assert.Equal(After(1), Balance(suspended, "H2"));
        Assert.Equal((0, 0), Balance(suspended, "H1"));
    }

    /// <summary>
    /// T1K-78, T1K-98, B-6, INV-5 : une bataille suspendue conserve le numéro du cycle achevé (1), n'ouvre aucune phase
    /// ni récupération du tour 2, n'a ni issue ni reprise (hors combat, le statut ne prend pas d'autre valeur que
    /// <c>Created</c>, <c>AwaitingPlayer</c> et <c>Suspended</c> ; <c>Ended</c>, ajouté par <c>MEC-0008</c> (M8-C13,
    /// M6-C06 annotée), n'existe que pour l'issue des scénarios de combat) ; toute commande y est refusée, sans
    /// événement, en rendant l'état d'entrée lui-même, intact.
    /// </summary>
    [Fact]
    public void T1K78_T1K98_SuspendedBattleKeepsTurnOneOpensNothingAndRefusesEveryCommand()
    {
        foreach (string[] unfit in new[] { Variant6Unfit, Variant7Unfit })
        {
            BattleState suspended = Begun(MainBattle(unfit)).State;
            string before = Observe(suspended);
            (int, int) p1 = Balance(suspended, "P1");

            BattleProgress end = BattleRules.EndPlayerPhase(suspended);
            BattleProgress begin = BattleRules.Begin(suspended);
            SelectionResult selection = BattleRules.CheckSelection(suspended, Id("P1"));

            Assert.Equal(BattleCommandRefusal.Suspended, end.Refusal);
            Assert.Equal(BattleCommandRefusal.AlreadyStarted, begin.Refusal);
            Assert.Equal(BattleCommandRefusal.Suspended, selection.Refusal);
            Assert.Same(suspended, end.State);
            Assert.Same(suspended, begin.State);
            Assert.Empty(end.Events);
            Assert.Empty(begin.Events);
            Assert.Equal(before, Observe(suspended));
            Assert.Equal((1, BattleStatus.Suspended), (suspended.Turn, suspended.Status));
            Assert.Equal(p1, Balance(suspended, "P1"));
            Assert.False(suspended.IsCombat);
            Assert.Null(suspended.Outcome);
        }

        Assert.Equal(["Created", "AwaitingPlayer", "Suspended", "Ended"], Enum.GetNames<BattleStatus>());
    }

    /// <summary>
    /// INV-5, mandat §3.2 : <c>Begin</c> n'est accepté qu'une fois (<c>AlreadyStarted</c> ensuite) ;
    /// <c>EndPlayerPhase</c> n'est accepté qu'en attente du Joueur (<c>NotStarted</c> avant <c>Begin</c>). Chaque refus
    /// rend l'état d'entrée lui-même, intact, sans événement.
    /// </summary>
    [Fact]
    public void INV5_BeginOnceAndEndOnlyWhileAwaiting_RefusalsChangeNothing()
    {
        BattleState created = Created(Cycles());
        BattleState awaiting = BattleRules.Begin(created).State;
        BattleState turnTwo = BattleRules.EndPlayerPhase(awaiting).State;

        foreach ((BattleProgress refused, BattleState input, BattleCommandRefusal expected) in new[]
        {
            (BattleRules.EndPlayerPhase(created), created, BattleCommandRefusal.NotStarted),
            (BattleRules.Begin(awaiting), awaiting, BattleCommandRefusal.AlreadyStarted),
            (BattleRules.Begin(turnTwo), turnTwo, BattleCommandRefusal.AlreadyStarted),
        })
        {
            string before = Observe(input);
            Assert.Equal(expected, refused.Refusal);
            Assert.Same(input, refused.State);
            Assert.Empty(refused.Events);
            Assert.Empty(refused.EventsVisibleTo(Side.Player));
            Assert.Equal(before, Observe(input));
        }
    }

    /// <summary>
    /// 1Q-A10.3, INV-8, M6-C06 : deux batailles identiques pour le Joueur, sauf l'état d'une unité Hostile cachée (apte :
    /// motif B-3 ; inapte : motif A-10.3). Par l'accès interne, les motifs sont distincts ; par la surface publique,
    /// tout est identique : chaque propriété publique de la progression et de l'état, et chaque méthode publique qui
    /// prend un camp, appelée pour le Joueur, sont relevées par réflexion et comparées. Le message est exactement
    /// « Bataille suspendue : aucune unité jouable. », avec des espaces ordinaires avant le deux-points ; aucun texte
    /// destiné au Joueur ne porte un autre libellé de suspension, et l'événement visible de suspension n'a pas de motif.
    /// </summary>
    [Fact]
    public void A103_B3_DistinctInternalReasons_SameMessage_NoPublicMemberDistinguishesThem()
    {
        BattleProgress Variant(UnitCondition hidden, Direction playerOrientation = Direction.N) => Begun(Scenario(
            OpenMap(4, 1),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousUnfit, 0, 0, playerOrientation),
                Unit("H1", Side.Hostile, hidden, 2, 0),
            ]));

        BattleProgress b3 = Variant(UnitCondition.ConsciousFit);
        BattleProgress a103 = Variant(UnitCondition.ConsciousUnfit);

        Assert.Equal(SuspensionReason.PlayerWithoutFitUnit, b3.State.Suspension);
        Assert.Equal(SuspensionReason.NoSideFit, a103.State.Suspension);
        Assert.Equal(Observe(b3), Observe(a103));

        // Contrôle de sensibilité du relevé : une différence que le Joueur connaît (l'orientation de P1) y apparaît, et
        // le relevé porte bien le message et l'unité P1.
        Assert.NotEqual(Observe(b3), Observe(Variant(UnitCondition.ConsciousFit, Direction.E)));
        Assert.Contains(Suspended, Observe(b3), StringComparison.Ordinal);
        Assert.Contains("String:P1", Observe(b3), StringComparison.Ordinal);

        Assert.Equal("Bataille suspendue : aucune unité jouable.", BattleRules.SuspendedMessage);
        Assert.Equal(' ', BattleRules.SuspendedMessage[BattleRules.SuspendedMessage.IndexOf(':', StringComparison.Ordinal) - 1]);
        foreach (BattleProgress progress in new[] { b3, a103 })
        {
            Assert.Equal(Suspended, progress.Message);
            PhaseEvent shown = Assert.Single(progress.EventsVisibleTo(Side.Player), e => e.Kind == PhaseEventKind.Suspended);
            Assert.Equal(Suspended, shown.Message);
            Assert.Null(shown.Unit);

            var texts = new List<string> { progress.Message, BattleRules.EndPlayerPhase(progress.State).Message, BattleRules.CheckSelection(progress.State, Id("P1")).Message };
            texts.AddRange(progress.EventsVisibleTo(Side.Player).Select(e => e.Message));
            foreach (string text in texts)
            {
                foreach (string label in InternalReasonLabels)
                {
                    Assert.DoesNotContain(label, text, StringComparison.OrdinalIgnoreCase);
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Bataille principale de la scène (§3.6)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Mandat §3.6 et §9 : un scénario équivalent à la bataille principale de la scène est créé sans erreur, au tour 1,
    /// phase Joueur ; la première entrée récupère P1 à P4 (profil Q4.6) et pas le mort P5 ; la vue du Joueur compte
    /// douze unités, sans H2 ; la fin de phase ouvre le tour 2. Variante 6 : suspension de motif interne B-3 ;
    /// variante 7 : motif A-10.3 ; toutes deux au tour 1, avec le même message et les mêmes événements visibles.
    /// </summary>
    [Fact]
    public void MainBattleOfTheScene_IsCreatedWithoutError_AndItsVariantsSuspendAsExpected()
    {
        BattleState created = Created(MainBattle());
        Assert.Equal((1, Side.Player, BattleStatus.Created), (created.Turn, created.ActiveSide, created.Status));

        BattleProgress begun = BattleRules.Begin(created);
        Assert.Equal((1, BattleStatus.AwaitingPlayer), (begun.State.Turn, begun.State.Status));
        Assert.Equal((60, 70), Balance(begun.State, "P1"));
        Assert.Equal((60, 100), Balance(begun.State, "P2"));
        Assert.Equal((60, 20), Balance(begun.State, "P3"));
        Assert.Equal((60, 30), Balance(begun.State, "P4"));
        Assert.Equal((0, 0), Balance(begun.State, "P5"));
        Assert.Equal(12, begun.State.ViewOf(Side.Player).Units.Count);
        Assert.DoesNotContain(begun.State.ViewOf(Side.Player).Units, u => u.Id == Id("H2"));

        BattleProgress ended = BattleRules.EndPlayerPhase(begun.State);
        Assert.Equal((2, Side.Player, BattleStatus.AwaitingPlayer), (ended.State.Turn, ended.State.ActiveSide, ended.State.Status));

        BattleProgress six = Begun(MainBattle(Variant6Unfit));
        BattleProgress seven = Begun(MainBattle(Variant7Unfit));
        Assert.Equal(SuspensionReason.PlayerWithoutFitUnit, six.State.Suspension);
        Assert.Equal(SuspensionReason.NoSideFit, seven.State.Suspension);
        foreach (BattleProgress variant in new[] { six, seven })
        {
            Assert.Equal((1, BattleStatus.Suspended, Suspended), (variant.State.Turn, variant.State.Status, variant.Message));
        }

        Assert.Equal(Observe(six.EventsVisibleTo(Side.Player)), Observe(seven.EventsVisibleTo(Side.Player)));
    }
}
