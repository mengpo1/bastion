using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du producteur (LOT-1S, tranche I3 de MEC-0006) : scénario de validation manuelle de la
/// future touche 9 du client (« Bataille à unités cachées », A-10.4) et démonstration de chacun de ses essais ; motif
/// communiqué d'un pas refusé (M6-C16, 1Q-QF1) ; symétrie du demi-tour (A7) ; temps d'une zone et d'un ordre. Ils
/// fixent des choix du producteur (forme de la restitution, textes des événements de connaissance) ; les critères
/// d'acceptation du mandat relèvent des tests d'acceptation.
/// </summary>
public class BattleHiddenDevelopmentTests(ITestOutputHelper output)
{
    // ------------------------------------------------------------------------------------------------
    // Scénario de la touche 9, copie de données (A-10.4)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Bataille à unités cachées : carte de 10 × 8 cases de 1 500 mm, barème initial de MEC-0003. Cases
    /// infranchissables (2,0) à (5,0) et (2,2) à (5,2) : couloir sur la ligne 1, de la colonne 2 à la colonne 5.
    /// Joueur : P1 (1,1) E, P2 (0,4) E avec 24 TU, P3 (7,5) S, P4 (5,3) E, debout ; P5 (0,2) N, agenouillé. Cachées :
    /// H1 (4,1), garde du couloir ; H2 (7,4), 2 400 × 600 mm orientée E, au contact de P3 ; H3 (0,3) ; N1 (1,3),
    /// consciente inapte ; N2 (2,4), corps couché de 600 × 1 800 mm orienté N (long dans le sens de son orientation).
    /// Déclarée : H4 (3,5), 2 400 × 600 mm
    /// orientée E.
    /// </summary>
    internal static BattleScenario HiddenBattle()
    {
        TacticalMapBuilder builder = new(10, 8, 1500m);
        for (int column = 2; column <= 5; column++)
        {
            builder.Block(At(column, 0)).Block(At(column, 2));
        }

        BattleUnitSetup[] units =
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1, Direction.E),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 0, 4, Direction.E, resources: new UnitResources(24, 24, 100, 20, 24, 100)),
            Unit("P3", Side.Player, UnitCondition.ConsciousFit, 7, 5, Direction.S),
            Unit("P4", Side.Player, UnitCondition.ConsciousFit, 5, 3, Direction.E),
            Unit("P5", Side.Player, UnitCondition.ConsciousFit, 0, 2, Direction.N, Posture.Kneeling, Kneeling),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 4, 1, Direction.W),
            Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 7, 4, Direction.E, body: Wide),
            Unit("H3", Side.Hostile, UnitCondition.ConsciousFit, 0, 3, Direction.S),
            Unit("H4", Side.Hostile, UnitCondition.ConsciousFit, 3, 5, Direction.E, body: Wide),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousUnfit, 1, 3, Direction.S),
            Unit("N2", Side.Neutral, UnitCondition.Dead, 2, 4, Direction.N, Posture.Prone, Prone, Profile(0, 0)),
        ];
        return WithRules(Scenario(builder.Build(), units, [Declare(Side.Player, "H4")]));
    }

    /// <summary>Scénario doté du barème initial de MEC-0003.</summary>
    private static BattleScenario WithRules(BattleScenario scenario) => scenario with { MovementRules = MovementRules.Initial };

    /// <summary>Unités non-Joueur de la vue du Joueur avec leurs sources, par exemple « H1[Obstruction] H4[Declared] ».</summary>
    private static string Known(SideView view) =>
        string.Join(" ", view.Units.Where(unit => unit.Side != Side.Player).Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]"));

    private static string Known(BattleState state) => Known(state.ViewOf(Side.Player));

    private static string Names(IEnumerable<RevealedUnit> units) => string.Join(" ", units.Select(unit => $"{unit.Unit.Id}:{unit.Portion}"));

    /// <summary>
    /// Ordre accepté ; contrôle que la restitution suit l'exécution communiquée et porte le passage planifié de chaque pas
    /// diagonal, qu'un pas accepté communiqué est le pas réel et qu'un pas refusé communiqué porte le motif réel (aucun
    /// cas (a) dans le scénario), et que les autres camps n'apprennent rien de la marche (ni obstruction ni rencontre).
    /// </summary>
    private static WalkResult Walk(BattleState state, string id, GridPosition destination)
    {
        WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
        Assert.True(walk.Accepted, walk.Message);
        IReadOnlyList<StepOutcome> told = walk.Order!.Execution!.Steps;
        IReadOnlyList<StepOutcome> real = walk.RealExecution!.Steps;
        Assert.Equal(real.Count, told.Count);
        Assert.Equal(told.Count, walk.Steps.Count);
        for (int index = 0; index < told.Count; index++)
        {
            Assert.Equal(index, walk.Steps[index].Index);
            Assert.Same(told[index], walk.Steps[index].Outcome);
            Assert.Equal(real[index].Refusal, told[index].Refusal);
            Assert.Equal(told[index].Direction.IsDiagonal(), walk.Steps[index].Passage is not null);
            if (real[index].Accepted)
            {
                Assert.Equal(real[index], told[index]);
                Assert.Equal(told[index].Passage, walk.Steps[index].Passage);
            }

            Assert.DoesNotContain(walk.Steps[index].View.Units, unit => unit.Bases.Contains(KnowledgeBasis.Encounter));
        }

        Assert.Equal(Observe(walk.Steps[^1].View), Observe(walk.State.ViewOf(Side.Player)));

        // Adapté au LOT-1T (M7-C07, M7-C09) : les autres camps perçoivent désormais par contact au repos et par la vue ;
        // ils n'apprennent toujours rien par obstruction ni par rencontre.
        HiddenKit.OtherSidesLearnNothingFromTheWalk(state, walk.State);
        return walk;
    }

    /// <summary>Position, orientation et soldes d'une unité du Joueur, lus dans la vue du Joueur.</summary>
    private static void AssertAt(BattleState state, string id, GridPosition position, Direction orientation, int tu, int energy)
    {
        KnownUnit unit = state.ViewOf(Side.Player).Units.Single(known => known.Id == Id(id));
        Assert.Equal((position, orientation, tu, energy), (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy));
    }

    // ------------------------------------------------------------------------------------------------
    // Essais du scénario (livrable 4 §4 du LOT-1P, mandat LOT-1S §17)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Essais 1 et 2 : garde caché dans un couloir. P1 → (6,1) : chemin planifié [E, E, E, E, E] ; deux pas acceptés,
    /// le troisième, (3,1) → (4,1), refusé (volume) sans coût ; H1 révélée par blocage (translation), ordre interrompu,
    /// P1 en (3,1) avec 52 TU et 96 d'énergie. H1 devient un obstacle connu de la zone. Elle reste visible à travers la
    /// sélection, la fin de phase et le changement de tour, puis disparaît au premier pas accepté de P1 (P1 → (2,1),
    /// demi-tour puis pas W). Une commande visant H1 reçoit la réponse d'une unité inexistante tant que H1 est cachée.
    /// Depuis le LOT-1T (M7-C07), H2, au contact au repos de P3 dès la création, est connue par contact tout du long.
    /// </summary>
    [Fact]
    public void Trials1And2_GuardInCorridor_RevealedByBlocking_PersistsAcrossPhases_DisappearsOnFirstAcceptedStep()
    {
        BattleState start = Begun(HiddenBattle()).State;

        // Adapté au LOT-1T (M7-C07) : « H4[Declared] » → « H2[Contact] H4[Declared] » ici et dans la suite de l'essai.
        Assert.Equal("H2[Contact] H4[Declared]", Known(start));
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(start, Id("H1")).Refusal);
        Assert.Equal(
            BattleRules.OrderWalk(start, Id("X9"), At(1, 2)).Message.Replace("X9", "H1", StringComparison.Ordinal),
            BattleRules.OrderWalk(start, Id("H1"), At(1, 2)).Message);
        Assert.Equal(
            BattleRules.ComputeReachableZone(start, Id("X9")).Message.Replace("X9", "H1", StringComparison.Ordinal),
            BattleRules.ComputeReachableZone(start, Id("H1")).Message);
        Assert.Contains(At(4, 1), BattleRules.ComputeReachableZone(start, Id("P1")).Cells);

        WalkResult blocked = Walk(start, "P1", At(6, 1));
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E, Direction.E], blocked.Order!.Path!.Steps);
        Assert.Equal(3, blocked.Steps.Count);
        Assert.Equal(StepRefusal.VolumeCollision, blocked.Steps[2].Outcome.Refusal);
        Assert.Equal("H1:FirstTranslation", Names(blocked.Steps[2].RevealedByObstruction));
        Assert.Equal([KnowledgeBasis.Obstruction], blocked.Steps[2].RevealedByObstruction[0].Unit.Bases);
        Assert.All(blocked.Steps.Take(2), step => Assert.Equal("H2[Contact] H4[Declared]", Known(step.View)));
        Assert.Equal("H1[Obstruction] H2[Contact] H4[Declared]", Known(blocked.Steps[2].View));
        AssertAt(blocked.State, "P1", At(3, 1), Direction.E, 52, 96);
        Assert.EndsWith(
            "Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 3 : H1 révélée par blocage (translation).",
            blocked.Message,
            StringComparison.Ordinal);
        Assert.DoesNotContain(At(4, 1), BattleRules.ComputeReachableZone(blocked.State, Id("P1")).Cells);
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.CheckSelection(blocked.State, Id("H1")).Refusal);

        // Essai 2 : sélection, fin de phase et nouveau tour ne modifient pas la révélation.
        Assert.True(BattleRules.CheckSelection(blocked.State, Id("P1")).Accepted);
        BattleProgress turn2 = BattleRules.EndPlayerPhase(blocked.State);
        Assert.True(turn2.Accepted, turn2.Message);
        Assert.Equal(2, turn2.State.Turn);
        Assert.Equal("H1[Obstruction] H2[Contact] H4[Declared]", Known(turn2.State));

        WalkResult back = Walk(turn2.State, "P1", At(2, 1));
        StepOutcome west = Assert.Single(back.Steps).Outcome;
        Assert.True(west.Accepted);
        Assert.Equal(RotationSense.Clockwise, west.Rotation);
        Assert.Equal([Id("H1")], back.Steps[0].Disappeared);
        Assert.Equal("H2[Contact] H4[Declared]", Known(back.State));
        Assert.EndsWith(" Pas 1 : H1 n'est plus visible.", back.Message, StringComparison.Ordinal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(back.State, Id("H1")).Refusal);
    }

    /// <summary>
    /// Essai 3 : corps caché traversé et indépendance des sources. P2 → (4,4) : [E, E, E, E]. Au pas 2, N2 est
    /// rencontrée pendant la translation (contact dès t = 0,6), puis maintenue tant que P2 la recouvre ; au pas 3, N2
    /// disparaît et la déclarée H4, touchée par P2 en (3,4), reçoit aussi la source Contact ; au pas 4, H4 n'a plus que
    /// sa déclaration, sans disparaître. P2 finit en (4,4) avec 8 TU et 92 d'énergie. Variante en deux ordres, P2 → (2,4)
    /// puis P2 → (4,4) : N2 reste visible tant que P2 s'y tient, fin de phase comprise, et disparaît à son départ.
    /// Depuis le LOT-1T (M7-C07), H2, au contact au repos de P3 dès la création, est connue par contact tout du long.
    /// </summary>
    [Fact]
    public void Trial3_CorpseCrossed_EncounteredThenMaintained_DeclaredUnitKeepsItsDeclaration()
    {
        WalkResult walk = Walk(Begun(HiddenBattle()).State, "P2", At(4, 4));
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E], walk.Order!.Path!.Steps);
        Assert.Equal(4, walk.Steps.Count);
        Assert.All(walk.Steps, step => Assert.True(step.Outcome.Accepted));

        Assert.Equal("N2:FirstTranslation", Names(walk.Steps[1].Encountered));
        KnownUnit corpse = walk.Steps[1].Encountered[0].Unit;
        Assert.Equal((UnitCondition.Dead, At(2, 4), Direction.N, 600, 1800), (corpse.Condition, corpse.Position, corpse.Orientation, corpse.WidthMm, corpse.DepthMm));
        Assert.Null(corpse.Resources);
        Assert.Equal([KnowledgeBasis.Encounter], corpse.Bases);

        // Adapté au LOT-1T (M7-C07) : chaque vue commence par « H2[Contact] », H2 étant au contact au repos de P3.
        string[] expected = ["H2[Contact] H4[Declared]", "H2[Contact] H4[Declared] N2[Contact]", "H2[Contact] H4[Declared,Contact]", "H2[Contact] H4[Declared]"];
        Assert.Equal(expected, walk.Steps.Select(step => Known(step.View)));
        Assert.Equal([Id("N2")], walk.Steps[2].Disappeared);
        Assert.Empty(walk.Steps[3].Disappeared);
        AssertAt(walk.State, "P2", At(4, 4), Direction.E, 8, 92);
        Assert.EndsWith(
            "Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. Pas 2 : N2 rencontrée (translation). Pas 3 : N2 n'est plus visible.",
            walk.Message,
            StringComparison.Ordinal);

        // Variante en deux ordres : arrêt sur le corps, qui reste visible, puis départ, qui le fait disparaître.
        WalkResult stop = Walk(Begun(HiddenBattle()).State, "P2", At(2, 4));
        Assert.Equal("H2[Contact] H4[Declared] N2[Contact]", Known(stop.State));
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.CheckSelection(stop.State, Id("N2")).Refusal);
        Assert.Equal("H2[Contact] H4[Declared] N2[Contact]", Known(BattleRules.EndPlayerPhase(stop.State).State));
        WalkResult leave = Walk(stop.State, "P2", At(4, 4));
        Assert.Equal(["H2[Contact] H4[Declared,Contact]", "H2[Contact] H4[Declared]"], leave.Steps.Select(step => Known(step.View)));
        Assert.Equal("P2 : Destination (4,4) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 1 : N2 n'est plus visible.", leave.Message);
    }

    /// <summary>
    /// Essais 4 et 8 : unité longée et maintenue par un second soldat ; soldat au contact dès le départ. Adapté au
    /// LOT-1T (M7-C07, contact au repos dès la création) : P3 touchant H2 dès la création, H2 est connue par contact au
    /// départ. Essai 8 : le pas S de P3 vers (7,6) ne révèle rien et fait disparaître H2, que plus aucune unité ne touche
    /// (avant : H2 restait cachée et ce pas ne changeait rien). Essai 4 : P4 → (9,3) : [E, E, E, E] ; H2, déjà connue,
    /// n'est pas rencontrée (avant : rencontrée au pas 2) ; P3 la maintient à tous les pas ; ensuite, P3 → (7,6) : H2
    /// disparaît. Pour conserver la couverture de la rencontre longée, le même ordre de P4 est rejoué une fois P3 partie :
    /// au pas 2, H2 est rencontrée pendant la translation (contact dès t = 0,6) et connue par contact en (7,3), puis
    /// disparaît au pas 3, faute de second soldat.
    /// </summary>
    [Fact]
    public void Trials4And8_SkirtedUnitMaintainedBySecondSoldier_ContactAtStartKnownAtRest()
    {
        BattleState start = Begun(HiddenBattle()).State;
        Assert.Equal("H2[Contact] H4[Declared]", Known(start));

        // Essai 8, adapté (M7-C07) : avant, aucune disparition et « H4[Declared] » avant comme après le pas.
        WalkResult still = Walk(start, "P3", At(7, 6));
        Assert.True(Assert.Single(still.Steps).Outcome.Accepted);
        Assert.Empty(still.Steps[0].Encountered);
        Assert.Equal([Id("H2")], still.Steps[0].Disappeared);
        Assert.Equal("H4[Declared]", Known(still.State));
        Assert.Equal("P3 : Destination (7,6) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H2 n'est plus visible.", still.Message);

        // Essai 4, adapté (M7-C07) : H2, connue par contact de P3, n'est pas rencontrée (avant : « H2:FirstTranslation »
        // au pas 2, et « H4[Declared] » au pas 1).
        WalkResult skirt = Walk(start, "P4", At(9, 3));
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E], skirt.Order!.Path!.Steps);
        Assert.All(skirt.Steps, step => Assert.Empty(step.Encountered));
        Assert.All(skirt.Steps, step => Assert.Equal("H2[Contact] H4[Declared]", Known(step.View)));
        Assert.All(skirt.Steps, step => Assert.Empty(step.Disappeared));
        AssertAt(skirt.State, "P4", At(9, 3), Direction.E, 44, 92);

        WalkResult leave = Walk(skirt.State, "P3", At(7, 6));
        Assert.Equal([Id("H2")], Assert.Single(leave.Steps).Disappeared);
        Assert.Equal("H4[Declared]", Known(leave.State));
        Assert.EndsWith(" Pas 1 : H2 n'est plus visible.", leave.Message, StringComparison.Ordinal);

        // Rencontre longée, P3 partie : couverture de l'ancien essai 4 conservée.
        WalkResult alone = Walk(still.State, "P4", At(9, 3));
        Assert.Equal([Direction.E, Direction.E, Direction.E, Direction.E], alone.Order!.Path!.Steps);
        Assert.Equal("H2:FirstTranslation", Names(alone.Steps[1].Encountered));
        Assert.Equal(
            ["H4[Declared]", "H2[Contact] H4[Declared]", "H4[Declared]", "H4[Declared]"],
            alone.Steps.Select(step => Known(step.View)));
        Assert.Equal([Id("H2")], alone.Steps[2].Disappeared);
        AssertAt(alone.State, "P4", At(9, 3), Direction.E, 44, 92);
        Assert.EndsWith(" Pas 2 : H2 rencontrée (translation). Pas 3 : H2 n'est plus visible.", alone.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Essai 5 : contact frontal à l'arrivée. P4 → (7,2) : [NE par le passage E, E], sans rencontre ; puis P4 → (7,3) :
    /// rotation horaire de E à S, puis translation dont la face avant ne touche H2 qu'à l'instant t = 1 ; H2 est
    /// rencontrée (translation) et maintenue. Adapté au LOT-1T (M7-C07) : P3 s'écarte d'abord vers (7,6), sans quoi H2,
    /// au contact au repos de P3, serait connue dès la création et ne pourrait plus être rencontrée.
    /// </summary>
    [Fact]
    public void Trial5_FrontalContactOnlyOnArrival_IsAnEncounter()
    {
        BattleState start = Walk(Begun(HiddenBattle()).State, "P3", At(7, 6)).State;
        Assert.Equal("H4[Declared]", Known(start));
        Assert.Equal([Direction.E, null], BattleWalk.Plan(start, Id("P4"), At(7, 2))!.Passages);
        WalkResult approach = Walk(start, "P4", At(7, 2));
        Assert.Equal([Direction.NE, Direction.E], approach.Order!.Path!.Steps);
        Assert.Equal([Direction.E, null], approach.Steps.Select(step => step.Passage));
        Assert.All(approach.Steps, step => Assert.True(step.Outcome.Accepted && step.Encountered.Count == 0));
        AssertAt(approach.State, "P4", At(7, 2), Direction.E, 50, 95);
        Assert.Equal("H4[Declared]", Known(approach.State));

        WalkResult arrive = Walk(approach.State, "P4", At(7, 3));
        WalkStepReport south = Assert.Single(arrive.Steps);
        Assert.Equal((Direction.S, RotationSense.Clockwise), (south.Outcome.Direction, south.Outcome.Rotation));
        Assert.Equal("H2:FirstTranslation", Names(south.Encountered));
        Assert.Equal("H2[Contact] H4[Declared]", Known(arrive.State));
        Assert.EndsWith(" Pas 1 : H2 rencontrée (translation).", arrive.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Essai 6 : pas diagonal dont les deux branches sont bloquées. P2 → (1,3) : [NE], passage N retenu (priorité A3) ;
    /// H3 bloque la première branche et elle seule est révélée ; N1, consciente inapte, qui bloque la seconde branche,
    /// reste cachée. Un nouvel ordre, planifié avec H3 connue, retient le passage E : N1 bloque sa seconde branche et
    /// est révélée à son tour ; H3 reste visible, P2 n'ayant fait aucun pas accepté.
    /// </summary>
    [Fact]
    public void Trial6_DiagonalStepWithBothBranchesBlocked_OnlyTheFirstBlockedPortionReveals()
    {
        WalkResult first = Walk(Begun(HiddenBattle()).State, "P2", At(1, 3));
        StepOutcome refused = Assert.Single(first.Steps).Outcome;
        Assert.Equal((Direction.NE, StepRefusal.NoPracticablePassage), (refused.Direction, refused.Refusal));
        Assert.Equal(Direction.N, first.Steps[0].Passage);
        Assert.Null(refused.Passage);
        Assert.Equal("H3:FirstTranslation", Names(first.Steps[0].RevealedByObstruction));
        // Adapté au LOT-1T (M7-C07) : H2, au contact au repos de P3, est connue par contact dès la création.
        Assert.Equal("H2[Contact] H3[Obstruction] H4[Declared]", Known(first.State));
        AssertAt(first.State, "P2", At(0, 4), Direction.E, 24, 100);
        Assert.EndsWith(" Pas 1 : H3 révélée par blocage (première branche).", first.Message, StringComparison.Ordinal);

        Assert.Equal([Direction.N], BattleWalk.Plan(Begun(HiddenBattle()).State, Id("P2"), At(1, 3))!.Passages);
        Assert.Equal([Direction.E], BattleWalk.Plan(first.State, Id("P2"), At(1, 3))!.Passages);
        WalkResult second = Walk(first.State, "P2", At(1, 3));
        Assert.Equal("N1:SecondTranslation", Names(Assert.Single(second.Steps).RevealedByObstruction));
        Assert.Equal(Direction.E, second.Steps[0].Passage);
        Assert.Equal("H2[Contact] H3[Obstruction] H4[Declared] N1[Obstruction]", Known(second.State));
        Assert.EndsWith(" Pas 1 : N1 révélée par blocage (seconde branche).", second.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Essai 7 : ordre hors zone faute de TU (P2 → (9,4), 36 TU au moins pour 24) et ordre d'un soldat agenouillé
    /// voisin d'une unité cachée (P5, voisin de H3) : refusés sans aucun pas, ils ne révèlent rien et rendent l'état
    /// d'entrée lui-même.
    /// </summary>
    [Fact]
    public void Trial7_OrdersRefusedWithoutAnyStep_RevealNothing()
    {
        BattleState start = Begun(HiddenBattle()).State;
        foreach ((string id, GridPosition destination, BattleCommandRefusal expected) in new[]
        {
            ("P2", At(9, 4), BattleCommandRefusal.DestinationOutsideZone),
            ("P5", At(0, 1), BattleCommandRefusal.NotStanding),
        })
        {
            WalkResult walk = BattleRules.OrderWalk(start, Id(id), destination);
            Assert.Equal(expected, walk.Refusal);
            Assert.Same(start, walk.State);
            Assert.Null(walk.Order);
            Assert.Empty(walk.Steps);

            // Adapté au LOT-1T (M7-C07) : H2, au contact au repos de P3, est connue par contact dès la création.
            Assert.Equal("H2[Contact] H4[Declared]", Known(walk.State));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Motif communiqué (M6-C16, 1Q-QF1), symétrie du demi-tour (A7), temps
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Motif communiqué d'un pas refusé. (a) 1Q-QF1, par la voie d'essai de MEC-0003 A4 (g) : plan établi sur une carte
    /// ordinaire, exécution sur une carte où la case d'arrivée est très difficile (8 TU, 4 d'énergie) et occupée par H
    /// cachée. Le refus réel est « volume » ; le coût dépassant les TU, ou l'énergie, rien n'est révélé et le Joueur
    /// reçoit « TU insuffisantes », ou « énergie insuffisante ». Avec H déclarée, le motif communiqué est le motif réel.
    /// (b) Ressources suffisantes : H est révélée et le motif communiqué est le motif réel. Enfin, balayage sur une
    /// petite carte : pour chaque case, emprise et cap d'une unité cachée, P1 marche d'un pas vers chacune de ses cases
    /// voisines ; aucune évaluation sur la vue ne contredit l'état réel (aucune exception), un pas accepté communiqué est
    /// le pas réel et un pas refusé communiqué porte le motif réel.
    /// </summary>
    [Fact]
    public void CommunicatedOutcome_IsAlwaysARefusal_HiddenCostCaseRevealsNothing_AcceptedStepsAreTheRealOnes()
    {
        TacticalMap plain = OpenMap(4, 3);
        TacticalMap harsh = new TacticalMapBuilder(4, 3, 1500m).SetTerrain(At(1, 1), TerrainType.VeryDifficult).Build();
        foreach ((UnitResources resources, bool declared, StepRefusal told, string known) in new[]
        {
            (new UnitResources(60, 0, 100, 0, 6, 100), false, StepRefusal.InsufficientTu, ""),
            (new UnitResources(60, 0, 100, 0, 60, 3), false, StepRefusal.InsufficientEnergy, ""),
            (new UnitResources(60, 0, 100, 0, 6, 100), true, StepRefusal.VolumeCollision, "H[Declared]"),
            (new UnitResources(60, 0, 100, 0, 60, 100), false, StepRefusal.VolumeCollision, "H[Obstruction]"),
        })
        {
            BattleState Battle(TacticalMap map, bool declaredH) => Begun(WithRules(Scenario(
                map,
                [
                    Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 1, Direction.E, resources: resources),
                    Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 1, 1),
                ],
                declaredH ? [Declare(Side.Player, "H")] : []))).State;

            // Plan sur la carte ordinaire, H cachée : [E] ; exécution sur la carte modifiée (A4 (g)).
            BattleWalk.WalkPlan plan = BattleWalk.Plan(Battle(plain, false), Id("P1"), At(1, 1))!;
            Assert.Equal([Direction.E], plan.Path.Steps);
            BattleState executed = Battle(harsh, declared);
            WalkResult walk = BattleWalk.Execute(executed, Id("P1"), At(1, 1), plan);
            output.WriteLine(walk.Message);

            StepOutcome real = Assert.Single(walk.RealExecution!.Steps);
            WalkStepReport step = Assert.Single(walk.Steps);
            Assert.Equal(StepRefusal.VolumeCollision, real.Refusal);
            Assert.Equal(new StepCost(8, 4), real.Cost);
            Assert.Equal(told, step.Outcome.Refusal);
            Assert.Equal(real.Cost, step.Outcome.Cost);
            Assert.Same(step.Outcome, walk.Order!.Execution!.Steps[0]);
            Assert.Equal(known, Known(walk.State));
            Assert.Equal(known.Contains("Obstruction", StringComparison.Ordinal) ? 1 : 0, step.RevealedByObstruction.Count);
            Assert.Equal(executed.Units, walk.State.Units);
            if (known.Length == 0)
            {
                Assert.Same(executed, walk.State);
                Assert.DoesNotContain("H", walk.Message, StringComparison.Ordinal);
            }
        }

        // Balayage : P1 en (2,2) orientée N, 6 TU, donc des ordres d'un pas vers les huit cases voisines (rotations de 0 à
        // 4 huitièmes, pas orthogonaux et diagonaux) ; H cachée, de trois emprises et deux caps, sur chaque case.
        int refusals = 0;
        int revealed = 0;
        int orders = 0;
        TacticalMap small = new TacticalMapBuilder(5, 5, 1500m).Block(At(4, 0)).Build();
        var configurations = (from body in new[] { Standing, Wide, Long }
                              from orientation in new[] { Direction.N, Direction.NE }
                              from column in Enumerable.Range(0, 5)
                              from row in Enumerable.Range(0, 5)
                              select (body, orientation, column, row)).ToList();
        Parallel.ForEach(configurations, configuration =>
        {
            BattleCreation creation = BattleRules.Create(WithRules(Scenario(
                small,
                [
                    Unit("P1", Side.Player, UnitCondition.ConsciousFit, 2, 2, Direction.N, resources: new UnitResources(6, 0, 100, 0, 6, 100)),
                    Unit("H", Side.Hostile, UnitCondition.ConsciousFit, configuration.column, configuration.row, configuration.orientation, body: configuration.body),
                ])));
            if (!creation.Succeeded)
            {
                return;
            }

            BattleState state = BattleRules.Begin(creation.State!).State;
            foreach (GridPosition destination in BattleRules.ComputeReachableZone(state, Id("P1")).Cells)
            {
                WalkResult walk = Walk(state, "P1", destination);
                Interlocked.Increment(ref orders);
                Interlocked.Add(ref refusals, walk.Order!.Execution!.Completed ? 0 : 1);
                Interlocked.Add(ref revealed, walk.Steps.Sum(step => step.RevealedByObstruction.Count + step.Encountered.Count));
            }
        });

        output.WriteLine($"Balayage : {orders} ordres, dont {refusals} interrompus ; {revealed} révélations.");
        Assert.True(refusals > 0 && revealed > 0, "Le balayage doit comporter des pas refusés et des révélations.");
    }

    /// <summary>
    /// Symétrie du demi-tour (A7) : l'emprise étant un rectangle centré, donc symétrique par rapport à son centre, les
    /// deux sens d'un demi-tour balaient la même région ; un demi-tour est donc bloqué par les mêmes unités dans les deux
    /// sens, et ses bloqueurs ne dépendent pas du sens. Vérifié pour trois emprises et huit caps de départ, face à des
    /// unités de trois emprises et deux caps sur les 24 cases voisines, puis face à une case infranchissable sur chacune
    /// de ces cases ou à un mur ; enfin, de bout en bout, un demi-tour bloqué par une unité cachée la révèle (rotation).
    /// </summary>
    [Fact]
    public void HalfTurn_BothSensesSweepTheSameRegion_BlockedHalfTurnRevealsItsHiddenBlocker()
    {
        const int width = 1500;
        GridPosition centre = At(2, 2);
        int overlapping = 0;
        foreach (UnitBody walker in new[] { Standing, Wide, Long })
        {
            foreach (Direction from in Enum.GetValues<Direction>())
            {
                Direction to = (Direction)(((int)from + 4) % 8);
                Assert.Equal(4, RotationRules.ClockwiseEighths(from, to));
                foreach (UnitBody body in new[] { Standing, Wide, Long })
                {
                    foreach (Direction heading in new[] { Direction.N, Direction.NE })
                    {
                        for (int column = 0; column < 5; column++)
                        {
                            for (int row = 0; row < 5; row++)
                            {
                                if (At(column, row) == centre)
                                {
                                    continue;
                                }

                                ConvexPolygon shape = UnitFootprints.Polygon(At(column, row), heading, body, width);
                                bool clockwise = UnitFootprints.RotationOverlaps(centre, from, to, RotationSense.Clockwise, walker, width, shape);
                                bool counter = UnitFootprints.RotationOverlaps(centre, from, to, RotationSense.CounterClockwise, walker, width, shape);
                                Assert.Equal(clockwise, counter);
                                overlapping += clockwise ? 1 : 0;
                            }
                        }
                    }
                }
            }
        }

        Assert.True(overlapping > 0);

        // Même symétrie pour les obstacles fixes : une case infranchissable sur chacune des 24 cases voisines, ou un mur
        // sur une arête de la case centrale.
        int mapBlocked = 0;
        var maps = new List<TacticalMap>();
        for (int column = 0; column < 5; column++)
        {
            for (int row = 0; row < 5; row++)
            {
                if (At(column, row) != centre)
                {
                    maps.Add(new TacticalMapBuilder(5, 5, 1500m).Block(At(column, row)).Build());
                }
            }
        }

        maps.Add(new TacticalMapBuilder(5, 5, 1500m).AddWall(centre, Direction.E, WallType.Standard).Build());
        foreach (TacticalMap map in maps)
        {
            foreach (UnitBody walker in new[] { Standing, Wide, Long })
            {
                var geometry = new StepGeometry(map, walker);
                foreach (Direction from in Enum.GetValues<Direction>())
                {
                    Direction to = (Direction)(((int)from + 4) % 8);
                    bool clockwise = geometry.RotationIsFree(centre, from, to, RotationSense.Clockwise);
                    Assert.Equal(clockwise, geometry.RotationIsFree(centre, from, to, RotationSense.CounterClockwise));
                    mapBlocked += clockwise ? 0 : 1;
                }
            }
        }

        Assert.True(mapBlocked > 0);

        BattleState state = Begun(WithRules(Scenario(
            OpenMap(5, 5),
            [
                Unit("P1", Side.Player, UnitCondition.ConsciousFit, 2, 2, Direction.E, body: Wide),
                Unit("H", Side.Hostile, UnitCondition.ConsciousFit, 3, 2),
            ]))).State;
        WalkResult walk = Walk(state, "P1", At(1, 2));
        StepOutcome refused = Assert.Single(walk.Steps).Outcome;
        Assert.Equal((Direction.W, StepRefusal.RotationBlocked), (refused.Direction, refused.Refusal));
        Assert.Equal("H:Rotation", Names(walk.Steps[0].RevealedByObstruction));
        Assert.EndsWith(" Pas 1 : H révélée par blocage (rotation).", walk.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// Temps utiles au joueur dans le scénario de la touche 9 : une zone (P1, au départ) et un ordre longeant H2 (P4 →
    /// (9,3) ; depuis le LOT-1T, M7-C07, H2 est connue par contact dès la création et n'est plus rencontrée), moyennés sur
    /// 5 répétitions après une exécution de chauffe. Mesure rapportée, sans seuil.
    /// </summary>
    [Fact]
    public void Timing_ZoneAndOrder_InTheHiddenBattle()
    {
        BattleState start = Begun(HiddenBattle()).State;
        Assert.True(BattleRules.ComputeReachableZone(start, Id("P1")).Accepted);
        Assert.True(BattleRules.OrderWalk(start, Id("P4"), At(9, 3)).Accepted);

        const int repetitions = 5;
        var clock = Stopwatch.StartNew();
        for (int index = 0; index < repetitions; index++)
        {
            BattleRules.ComputeReachableZone(start, Id("P1"));
        }

        double zone = clock.Elapsed.TotalMilliseconds / repetitions;
        clock.Restart();
        for (int index = 0; index < repetitions; index++)
        {
            BattleRules.OrderWalk(start, Id("P4"), At(9, 3));
        }

        double order = clock.Elapsed.TotalMilliseconds / repetitions;
        output.WriteLine($"Zone de P1 : {zone:F1} ms ; ordre P4 → (9,3) : {order:F1} ms (moyennes sur {repetitions}).");
    }
}
