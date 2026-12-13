using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.BattleTestData;
using static Bastion.Simulation.Tests.Battle.HiddenKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation de la tranche I3 de MEC-0006 (mandat LOT-1S §12), écrits depuis les textes normatifs par
/// l'auteur des tests d'acceptation : M6-C12 à M6-C16 (section 12 de MEC-0006 prévalant : 1Q-QF1, 1Q-T2), livrable 4
/// §4 et matrice §3.4 et §3.5 du LOT-1P, critères TJ et T1K du LOT-1K, contrats CT du LOT-1L, cas PA1 constructibles.
/// Chaque scénario certifie ses prémisses géométriques par les oracles exacts du LOT-1M (O2, O3, O4, O5, O6, O7), qui
/// n'appellent jamais le noyau. Les ordres passent par l'API publique, sauf la voie d'essai A4 (g) (carte modifiée
/// entre planification et exécution), réservée aux tests. Chaque ordre subit les contrôles communs de restitution de
/// <see cref="HiddenKit.CheckRestitution"/>.
/// </summary>
public class BattleHiddenAcceptanceTests
{
    private const Direction N = Direction.N;
    private const Direction NE = Direction.NE;
    private const Direction E = Direction.E;
    private const Direction S = Direction.S;
    private const Direction W = Direction.W;

    // ------------------------------------------------------------------------------------------------
    // Blocage par une unité cachée (M6-C12) et durée de l'obstruction
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportements 2, 3, 6 et 10 (§12) ; M6-C12 (b) et (c), M6-C14, M6-C15 ; TJ-25, T1K-42, T1K-66 ; T1K-79, T1K-90,
    /// PA1-40 (vue du camp, aucune mémoire d'unité) ; PA1-19, PA1-33, PA1-35, PA1-44, PA1-47 ; CT-10 ; essais manuels 1
    /// et 2. Un garde caché coupe le couloir de la ligne 2 : les deux premiers pas de P1 sont acceptés, le troisième est
    /// refusé sans coût ni pivot (A9) ; le garde est révélé et devient un obstacle connu de P3 ; l'ordre n'est ni repris
    /// ni recalculé. L'obstruction survit à la sélection, au calcul d'une zone, au pas d'une autre unité, à un ordre
    /// refusé, à deux fins de phase et deux changements de tour ; elle cesse au premier pas accepté de P1, sans trace.
    /// </summary>
    [Fact]
    public void Behaviours2_3_6_10_TJ25_T1K42_T1K66_PA1_33_44_HiddenGuardInCorridor_RevealedUntilTheRevealersFirstAcceptedStep()
    {
        BattleState state = Start(OpenMap(7, 5), [Soldier("P1", 0, 2, E), Soldier("P3", 6, 0, S), Foe("Garde", 3, 2, W)]);
        Assert.Equal("", Known(state));
        Assert.True(BattleRules.ComputeReachableZone(state, Id("P3")).Contains(At(3, 2)));

        WalkResult walk = Order(state, "P1", At(5, 2));
        Assert.True(walk.Accepted);
        Assert.Equal([E, E, E, E, E], walk.Order!.Path!.Steps);
        Assert.Equal(3, walk.Steps.Count);
        Assert.False(walk.Order.Execution!.Completed);
        Assert.Equal(StepRefusal.VolumeCollision, walk.Steps[2].Outcome.Refusal);
        Assert.Equal(["Garde@FirstTranslation"], Blocked(walk.Steps[2]));
        Assert.All(walk.Steps, step => Assert.Empty(step.Encountered));
        Assert.Equal(walk.Steps[1].Outcome.State, walk.Steps[2].Outcome.State);
        AssertAt(walk.State, "P1", At(2, 2), E, 52, 96);
        KnownUnit garde = walk.Steps[2].RevealedByObstruction[0].Unit;
        Assert.Equal((Side.Hostile, At(3, 2), W), (garde.Side, garde.Position, garde.Orientation));
        Assert.Equal("Garde[Obstruction]", Known(walk.State));
        Assert.Contains("Garde", walk.Message);

        // M6-C15 : obstacle connu de toutes les unités du Joueur, par la vue du camp.
        BattleState revealed = walk.State;
        Assert.False(BattleRules.ComputeReachableZone(revealed, Id("P3")).Contains(At(3, 2)));
        ReachableZone p1Zone = BattleRules.ComputeReachableZone(revealed, Id("P1"));
        Assert.False(p1Zone.Contains(At(3, 2)));
        PlannedPath detour = p1Zone.PathTo(At(5, 2))!;
        Assert.DoesNotContain(At(3, 2), Cells(At(2, 2), detour.Steps));
        Assert.Equal(16, detour.Tu);

        // M6-C12 (c) : rien de ceci n'interrompt l'obstruction.
        Assert.True(BattleRules.CheckSelection(revealed, Id("P3")).Accepted);
        Assert.True(BattleRules.CheckSelection(revealed, Id("P1")).Accepted);
        Assert.Equal(BattleCommandRefusal.DestinationOutsideZone, Order(revealed, "P1", At(3, 2)).Refusal);
        WalkResult other = Completed(revealed, "P3", At(6, 1), S);
        Assert.Empty(other.Steps[0].Disappeared);
        Assert.Equal("Garde[Obstruction]", Known(other.State));
        BattleState turn2 = BattleRules.EndPlayerPhase(other.State).State;
        Assert.Equal((2, Side.Player, "Garde[Obstruction]"), (turn2.Turn, turn2.ActiveSide, Known(turn2)));
        BattleState turn3 = BattleRules.EndPlayerPhase(turn2).State;
        Assert.Equal((3, Side.Player, "Garde[Obstruction]"), (turn3.Turn, turn3.ActiveSide, Known(turn3)));

        // Premier pas accepté du révélateur : disparition sans marqueur ni dernière position (S12, PA1-47).
        WalkResult step = Completed(turn3, "P1", At(2, 1), N);
        Assert.Equal(["Garde"], Gone(step.Steps[0]));
        Assert.Equal("", Known(step.State));
        Assert.DoesNotContain("Garde", Observe(step.State.ViewOf(Side.Player)));
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.CheckSelection(step.State, Id("Garde")).Refusal);
    }

    /// <summary>
    /// Comportements 9 et 10 ; M6-C14 (contact maintenu, 1P-Q11 : maintien par toute unité du Joueur) ; essai du LOT-1P
    /// « seconde unité au contact statique » ; PA1-34, PA1-46 (la source de A cesse, celle de B demeure) ; essai manuel 8.
    /// Adapté au LOT-1T (M7-C07, contact au repos dès la création) : avant, P2, large, touchait le garde caché dès la
    /// création sans rien révéler (PA1-22, PA1-37) ; désormais le garde est connu par contact dès la création et à travers
    /// la fin de phase, puis disparaît quand P2 s'écarte. Révélé ensuite par l'obstruction de P1, il regagne la source
    /// « contact » quand P2 revient à son contact, garde cette source au premier pas accepté de P1 et à travers le tour,
    /// puis disparaît quand P2 s'éloigne de nouveau (vers l'ouest : le demi-tour vers l'est balaierait le garde).
    /// </summary>
    [Fact]
    public void Behaviours9_10_PA1_22_34_37_46_StaticContactOfASecondSoldier_KnownAtRestAndMaintained()
    {
        BattleUnitSetup p2 = Soldier("P2", 3, 3, E, Wide);
        BattleUnitSetup garde = Foe("Garde", 3, 2, W);
        Assert.Equal(OracleRelation.Contact, ExactOracles.ClipRelation(Shape(p2), Shape(garde)));
        BattleState state = Start(OpenMap(7, 5), [Soldier("P1", 0, 2, E), p2, Soldier("P3", 6, 0, S), garde]);

        // Adapté (M7-C07) : avant, « » à la création et après la fin de phase.
        Assert.Equal("Garde[Contact]", Known(state));
        BattleState still = BattleRules.EndPlayerPhase(state).State;
        Assert.Equal("Garde[Contact]", Known(still));

        // Adapté (M7-C07) : P2 s'écarte d'abord, pour que le garde, redevenu caché, puisse bloquer P1.
        WalkResult apart = Completed(still, "P2", At(4, 3), E);
        Assert.Empty(apart.Steps[0].Encountered);
        Assert.Equal(["Garde"], Gone(apart.Steps[0]));
        Assert.Equal("", Known(apart.State));

        WalkResult blocked = Order(apart.State, "P1", At(5, 2));
        Assert.Equal(["Garde@FirstTranslation"], Blocked(blocked.Steps[^1]));
        Assert.Equal("Garde[Obstruction]", Known(blocked.State));

        // Adapté (M7-C07) : le retour de P2 au contact du garde, connu, lui ajoute la source « contact » sans rencontre
        // (avant, P2 n'avait pas bougé et la source « contact » apparaissait au pas suivant d'une unité du Joueur).
        WalkResult back = Completed(blocked.State, "P2", At(3, 3), W);
        Assert.Empty(back.Steps[0].Encountered);
        Assert.Equal("Garde[Obstruction,Contact]", Known(back.State));

        WalkResult p3 = Completed(back.State, "P3", At(6, 1), S);
        Assert.Equal("Garde[Obstruction,Contact]", Known(p3.State));

        WalkResult p1 = Completed(p3.State, "P1", At(2, 1), N);
        Assert.Empty(p1.Steps[0].Disappeared);
        Assert.Equal("Garde[Contact]", Known(p1.State));
        BattleState turn = BattleRules.EndPlayerPhase(p1.State).State;
        Assert.Equal("Garde[Contact]", Known(turn));

        // Adapté : P2, désormais orientée W, s'éloigne vers l'ouest (avant : vers l'est, P2 étant orientée E).
        WalkResult away = Completed(turn, "P2", At(2, 3), W);
        Assert.Empty(away.Steps[0].Encountered);
        Assert.Equal(["Garde"], Gone(away.Steps[0]));
        Assert.Equal("", Known(away.State));
    }

    /// <summary>
    /// Comportement 5 ; M6-C12 (b), 1P-Q8, 1P-C-2 b2 ; essai du LOT-1P « deux bloqueurs dans la même portion » ; PA1-16
    /// (bloqueur de la rotation : refus sans pivot ni coût) ; PA1-48 (portions successives : seule la première). La
    /// rotation N → W de P balaie le disque de 424 mm, où entrent Haut et Bas (600 × 2 200 mm, à 400 mm du centre) ;
    /// Ouest ne bloque que la translation. Témoin : sans Haut ni Bas, Ouest est révélé. Demi-tour (A7) : ses deux sens
    /// rencontrent Haut (O5), il est bloqué et révèle Haut.
    /// </summary>
    [Fact]
    public void Behaviour5_PA1_16_48_LOT1P_TwoBlockersOfTheFirstBlockedPortion_BothRevealed_LaterPortionNever()
    {
        BattleUnitSetup p = Soldier("P", 2, 2, N);
        BattleUnitSetup haut = Foe("Haut", 2, 1, N, Tall);
        BattleUnitSetup bas = Foe("Bas", 2, 3, N, Tall);
        BattleUnitSetup ouest = Foe("Ouest", 1, 2, N);
        var turnWest = new OracleRotation(CenterOf(At(2, 2)), 300, 300, N, -1, 2);
        Assert.NotNull(ExactOracles.FindOverlapWitness(turnWest, Shape(haut), 12));
        Assert.NotNull(ExactOracles.FindOverlapWitness(turnWest, Shape(bas), 12));
        Assert.False(ExactOracles.SweepMeetsClosed(turnWest, Shape(ouest)));
        Assert.True(MeetsUnit(Leg(600, 600, W, At(2, 2), At(1, 2), Shape(ouest)).Open, afterStart: false));

        WalkResult both = Order(Start(OpenMap(5, 5), [p, haut, bas, ouest]), "P", At(1, 2));
        WalkStepReport step = Assert.Single(both.Steps);
        Assert.Equal((W, StepRefusal.RotationBlocked), (step.Outcome.Direction, step.Outcome.Refusal));
        Assert.Equal(["Bas@Rotation", "Haut@Rotation"], Blocked(step));
        Assert.Equal("Bas[Obstruction] Haut[Obstruction]", Known(both.State));
        AssertAt(both.State, "P", At(2, 2), N, 60, 100);

        WalkResult control = Order(Start(OpenMap(5, 5), [p, ouest]), "P", At(1, 2));
        Assert.Equal(StepRefusal.VolumeCollision, Assert.Single(control.Steps).Outcome.Refusal);
        Assert.Equal(["Ouest@FirstTranslation"], Blocked(control.Steps[0]));

        foreach (int sigma in new[] { 1, -1 })
        {
            Assert.NotNull(ExactOracles.FindOverlapWitness(new OracleRotation(CenterOf(At(2, 2)), 300, 300, N, sigma, 4), Shape(haut), 12));
        }

        WalkResult halfTurn = Order(Start(OpenMap(5, 5), [p, haut]), "P", At(2, 3));
        Assert.Equal([S], halfTurn.Order!.Path!.Steps);
        Assert.Equal(StepRefusal.RotationBlocked, Assert.Single(halfTurn.Steps).Outcome.Refusal);
        Assert.Equal(["Haut@Rotation"], Blocked(halfTurn.Steps[0]));
        AssertAt(halfTurn.State, "P", At(2, 2), N, 60, 100);
    }

    /// <summary>
    /// Comportement 5 ; matrice du LOT-1P §3.5 (les deux exemples) ; essai du LOT-1P « rotation bloquée par la carte et
    /// unité cachée plus loin » ; M6-C12 (b) « même quand la première portion bloquée l'est par la carte » ; M6-C16 (le
    /// motif communiqué est celui de la carte, connue). Voie A4 (g) : planifié sur la carte ouverte, exécuté sur la même
    /// bataille dont une case est devenue infranchissable. (1) La rotation de P, large, est bloquée par la case (2,1) ;
    /// Loin ne bloque que la translation : rien. Témoin sur la carte ouverte : Loin est révélé. (2) La case d'arrivée
    /// (1,2) est infranchissable et Haut, caché, bloque la rotation, première portion physique : Haut est révélé, le motif
    /// reste « case d'arrivée infranchissable » (ordre des contrôles de MEC-0003 inchangé).
    /// </summary>
    [Fact]
    public void Behaviour5_LOT1P_MapBlockedFirstPortion_RevealsNothingFurther_HiddenRotationBlocker_RevealedBeforeABlockedArrival()
    {
        TacticalMap open = OpenMap(5, 5);
        BattleUnitSetup wide = Soldier("P", 2, 2, N, Wide);
        BattleUnitSetup loin = Foe("Loin", 1, 1, N, Deep);
        Assert.False(ExactOracles.SweepMeetsClosed(new OracleRotation(CenterOf(At(2, 2)), 1200, 300, N, -1, 2), Shape(loin)));
        Assert.True(MeetsUnit(Leg(2400, 600, W, At(2, 2), At(1, 2), Shape(loin)).Open, afterStart: false));
        BattleUnitSetup[] first = [wide, loin];
        TacticalMap northBlocked = new TacticalMapBuilder(5, 5, CellMm).Block(At(2, 1)).Build();
        WalkResult map = ExecutedElsewhere(Start(open, first), Start(northBlocked, first), "P", At(1, 2));
        WalkStepReport step = Assert.Single(map.Steps);
        Assert.Equal(StepRefusal.RotationBlocked, step.Outcome.Refusal);
        Assert.Empty(step.RevealedByObstruction);
        Assert.Equal("", Known(map.State));
        Assert.DoesNotContain("Loin", map.Message);

        WalkResult control = Order(Start(open, first), "P", At(1, 2));
        Assert.Equal(["Loin@FirstTranslation"], Blocked(Assert.Single(control.Steps)));

        BattleUnitSetup[] second = [Soldier("P", 2, 2, N), Foe("Haut", 2, 1, N, Tall)];
        TacticalMap westBlocked = new TacticalMapBuilder(5, 5, CellMm).Block(At(1, 2)).Build();
        WalkResult arrival = ExecutedElsewhere(Start(open, second), Start(westBlocked, second), "P", At(1, 2));
        step = Assert.Single(arrival.Steps);
        Assert.Equal(StepRefusal.ArrivalBlocked, step.Outcome.Refusal);
        Assert.Equal(["Haut@Rotation"], Blocked(step));
        Assert.Equal("Haut[Obstruction]", Known(arrival.State));
        AssertAt(arrival.State, "P", At(2, 2), N, 60, 100);
    }

    /// <summary>
    /// Comportements 3 et 4 ; M6-C12 (a) remplacé par 1Q-QF1 (TU **ou** énergie) ; essai du LOT-1P « pas impayable avec
    /// bloqueur caché » ; PA1-14 (contact de rotation prévu, pas refusé faute de TU), PA1-25 (contact initial, pas refusé
    /// faute d'énergie ; attendu historique adapté à 1Q-QF1 : rien, même pour un vrai bloqueur) ; matrice du LOT-1P §3.1
    /// (c) : le motif communiqué est le premier contrôle en échec que le Joueur peut connaître (carte, unités connues, puis
    /// TU, puis énergie). Voie A4 (g) : la case d'arrivée devient très difficile (8 TU, 4 d'énergie) ou un mur apparaît.
    /// Aucun pas refusé ne débite ni ne pivote.
    /// </summary>
    [Fact]
    public void Behaviours3_4_1QQF1_PA1_14_25_UnpayableStep_RevealsNoBlocker_AndTellsOnlyWhatThePlayerCanKnow()
    {
        TacticalMap open = OpenMap(4, 3);
        TacticalMap harsh = Harsh(4, 3, At(1, 1));
        TacticalMap walled = new TacticalMapBuilder(4, 3, CellMm).AddWall(At(0, 1), E, WallType.Standard).Build();
        TacticalMap walledHarsh = new TacticalMapBuilder(4, 3, CellMm)
            .SetTerrain(At(1, 1), TerrainType.VeryDifficult).AddWall(At(0, 1), E, WallType.Standard).Build();
        (UnitResources Resources, TacticalMap Map, StepRefusal Told, bool Revealed)[] cases =
        [
            (Fixed(6, 100), harsh, StepRefusal.InsufficientTu, false),
            (Fixed(60, 3), harsh, StepRefusal.InsufficientEnergy, false),
            (Fixed(6, 3), harsh, StepRefusal.InsufficientTu, false),
            (Fixed(60, 100), harsh, StepRefusal.VolumeCollision, true),
            (Fixed(60, 100), walled, StepRefusal.WallOnEdge, true),
            (Fixed(6, 100), walledHarsh, StepRefusal.WallOnEdge, false),
        ];
        foreach ((UnitResources resources, TacticalMap map, StepRefusal told, bool revealed) in cases)
        {
            BattleUnitSetup[] units = [Soldier("P", 0, 1, E, resources: resources), Foe("Guetteur", 1, 1, W)];
            WalkResult walk = ExecutedElsewhere(Start(open, units), Start(map, units), "P", At(1, 1));
            WalkStepReport step = Assert.Single(walk.Steps);
            string what = $"{told} ({resources.Tu} TU, {resources.Energy} d'énergie)";
            Assert.True(told == step.Outcome.Refusal, $"{what} : motif {step.Outcome.Refusal}.");
            Assert.Equal(revealed ? ["Guetteur@FirstTranslation"] : [], Blocked(step));
            Assert.Equal(revealed ? "Guetteur[Obstruction]" : "", Known(walk.State));
            AssertAt(walk.State, "P", At(0, 1), E, resources.Tu, resources.Energy);
            if (!revealed)
            {
                Assert.DoesNotContain("Guetteur", walk.Message);
            }

            if (told is StepRefusal.InsufficientTu or StepRefusal.InsufficientEnergy)
            {
                Assert.Equal(new StepCost(8, 4), step.Outcome.Cost);
            }
        }

        // PA1-14 : rotation N → E qui toucherait Pilier (contact certifié par O6), pas impayable en TU.
        BattleUnitSetup[] rotating = [Soldier("P", 1, 1, N, Deep, Fixed(6, 100)), Foe("Pilier", 1, 2, N, Pillar)];
        WalkResult pa114 = ExecutedElsewhere(Start(OpenMap(6, 6), rotating), Start(Harsh(6, 6, At(2, 1)), rotating), "P", At(2, 1));
        Assert.Equal(StepRefusal.InsufficientTu, Assert.Single(pa114.Steps).Outcome.Refusal);
        Assert.Empty(pa114.Steps[0].RevealedByObstruction);
        AssertAt(pa114.State, "P", At(1, 1), N, 6, 100);
        Assert.Equal("", Known(pa114.State));

        // PA1-25 : contact initial avec Longe, pas refusé faute d'énergie.
        BattleUnitSetup[] touching = [Soldier("P", 3, 3, E, resources: Fixed(60, 3)), Foe("Longe", 3, 2, E, Wide)];
        WalkResult pa125 = ExecutedElsewhere(Start(OpenMap(7, 5), touching), Start(Harsh(7, 5, At(4, 3)), touching), "P", At(4, 3));
        Assert.Equal(StepRefusal.InsufficientEnergy, Assert.Single(pa125.Steps).Outcome.Refusal);

        // Adapté au LOT-1T (M7-C07) : avant, « » ; le contact au repos fait connaître Longe dès la création, et le pas
        // refusé n'y ajoute aucune obstruction.
        Assert.Empty(pa125.Steps[0].RevealedByObstruction);
        Assert.Equal("Longe[Contact]", Known(pa125.State));

        // Bloqueur caché de la rotation, pas impayable : rien, et le Joueur apprend « TU insuffisantes ».
        BattleUnitSetup[] rotationBlocker = [Soldier("P", 2, 2, N, resources: Fixed(6, 100)), Foe("Haut", 2, 1, N, Tall)];
        WalkResult unpaid = ExecutedElsewhere(Start(OpenMap(5, 5), rotationBlocker), Start(Harsh(5, 5, At(1, 2)), rotationBlocker), "P", At(1, 2));
        Assert.Equal(StepRefusal.InsufficientTu, Assert.Single(unpaid.Steps).Outcome.Refusal);
        Assert.Empty(unpaid.Steps[0].RevealedByObstruction);
        Assert.Equal("", Known(unpaid.State));
    }

    /// <summary>
    /// TJ-26, T1K-65, CT-09, CT-10 ; PA1-42 ; essai manuel 6 ; M6-C12 (b) pour un pas diagonal. Le passage N (A3), retenu
    /// à la planification et figé (A-6), est coupé par Nord dans la première branche ; Arrivee bloquerait la seconde :
    /// seul Nord est révélé, sans essai du passage E. Le nouvel ordre, planifié sur la vue qui connaît Nord, retient le
    /// passage E ; sa seconde branche révèle Arrivee. Flanc occupe la case du passage non retenu mais déborde dans la
    /// seconde branche du passage retenu : il est révélé (aucune immunité de la case non choisie).
    /// </summary>
    [Fact]
    public void TJ26_T1K65_CT09_PA1_42_DiagonalStep_FrozenPassage_FirstBlockedBranchOnly_NoFallback()
    {
        BattleUnitSetup nord = Foe("Nord", 1, 2, N);
        BattleUnitSetup arrivee = Foe("Arrivee", 2, 2, N);
        Assert.True(MeetsUnit(Leg(600, 600, NE, At(1, 3), At(1, 2), Shape(nord)).Open, afterStart: false));
        Assert.False(MeetsUnit(Leg(600, 600, NE, At(1, 3), At(1, 2), Shape(arrivee)).Closed, afterStart: false));
        Assert.True(MeetsUnit(Leg(600, 600, NE, At(1, 2), At(2, 2), Shape(arrivee)).Open, afterStart: false));
        BattleState state = Start(OpenMap(5, 5), [Soldier("P", 1, 3, NE), nord, arrivee]);

        WalkResult first = Order(state, "P", At(2, 2));
        WalkStepReport step = Assert.Single(first.Steps);
        Assert.Equal((NE, (Direction?)N, StepRefusal.NoPracticablePassage), (step.Outcome.Direction, step.Passage, step.Outcome.Refusal));
        Assert.Equal(["Nord@FirstTranslation"], Blocked(step));
        Assert.Equal("Nord[Obstruction]", Known(first.State));
        AssertAt(first.State, "P", At(1, 3), NE, 60, 100);

        WalkResult second = Order(first.State, "P", At(2, 2));
        step = Assert.Single(second.Steps);
        Assert.Equal(((Direction?)E, StepRefusal.NoPracticablePassage), (step.Passage, step.Outcome.Refusal));
        Assert.Equal(["Arrivee@SecondTranslation"], Blocked(step));
        Assert.Equal("Arrivee[Obstruction] Nord[Obstruction]", Known(second.State));
        AssertAt(second.State, "P", At(1, 3), NE, 60, 100);

        BattleUnitSetup flanc = Foe("Flanc", 2, 2, E, Wide);
        Assert.False(MeetsUnit(Leg(600, 600, NE, At(1, 2), At(1, 1), Shape(flanc)).Closed, afterStart: false));
        Assert.True(MeetsUnit(Leg(600, 600, NE, At(1, 1), At(2, 1), Shape(flanc)).Open, afterStart: false));
        WalkResult flank = Order(Start(OpenMap(5, 5), [Soldier("P", 1, 2, NE), flanc]), "P", At(2, 1));
        step = Assert.Single(flank.Steps);
        Assert.Equal(((Direction?)N, StepRefusal.NoPracticablePassage), (step.Passage, step.Outcome.Refusal));
        Assert.Equal(["Flanc@SecondTranslation"], Blocked(step));
    }

    // ------------------------------------------------------------------------------------------------
    // Rencontres (M6-C13), maintien et disparition (M6-C14)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportements 7, 9 et 10 ; M6-C13 en translation ; T1K-40, T1K-41 ; PA1-20, PA1-27, PA1-31, PA1-32, PA1-35 ;
    /// essai manuel 4 ; CT-08 (contact bord à bord) ; O3 et O4. P1 longe le grand côté de Longe : contact (sans
    /// chevauchement) de t = 3/5 à la fin du second pas ; Longe est rencontrée dans cette translation, la marche continue,
    /// et le contact au repos la maintient. P2, au contact statique, la maintient quand P1 s'éloigne ; elle disparaît
    /// quand P2 s'éloigne à son tour. Adapté au LOT-1T (M7-C07, contact au repos dès la création) : P2 touchant Longe dès
    /// la création, Longe est connue au départ ; P2 s'écarte donc d'abord (Longe disparaît), pour que P1 puisse la
    /// rencontrer, puis revient à son contact, sans rencontre, Longe étant alors connue ; P2, orientée W au retour,
    /// s'éloigne enfin vers l'ouest (le demi-tour vers l'est balaierait Longe).
    /// </summary>
    [Fact]
    public void Behaviours7_9_10_T1K40_T1K41_PA1_20_27_32_SkirtedHiddenUnit_EncounteredInTranslation_ThenMaintained()
    {
        BattleUnitSetup longe = Foe("Longe", 3, 2, E, Wide);
        BattleUnitSetup p2 = Soldier("P2", 3, 3, E);
        (OracleInterval closed, OracleInterval open) = Leg(600, 600, E, At(2, 1), At(3, 1), Shape(longe));
        Assert.True(open.IsEmpty);
        Assert.Equal((0, 0), (closed.Lower.CompareTo(Frac(3, 5)), closed.Upper.CompareTo(Frac(7, 5))));
        CheckO4(Shape(At(2, 1), 600, 600, E), CenterOf(At(3, 1)) - CenterOf(At(2, 1)), Shape(longe), closed, open);
        Assert.False(MeetsUnit(Leg(600, 600, E, At(1, 1), At(2, 1), Shape(longe)).Closed, afterStart: false));
        Assert.Equal(OracleRelation.Contact, ExactOracles.ClipRelation(Shape(p2), Shape(longe)));
        BattleState state = Start(OpenMap(7, 5), [Soldier("P1", 1, 1, E), p2, longe]);

        // Adapté (M7-C07) : avant, « » à la création, et P1 partait de cet état.
        Assert.Equal("Longe[Contact]", Known(state));
        WalkResult apart = Completed(state, "P2", At(4, 3), E);
        Assert.Equal(["Longe"], Gone(apart.Steps[0]));
        Assert.Equal("", Known(apart.State));

        WalkResult walk = Completed(apart.State, "P1", At(3, 1), E, E);
        Assert.Empty(walk.Steps[0].Encountered);
        Assert.Equal(["Longe@FirstTranslation"], Met(walk.Steps[1]));
        KnownUnit met = walk.Steps[1].Encountered[0].Unit;
        Assert.Equal((Side.Hostile, At(3, 2), E), (met.Side, met.Position, met.Orientation));
        Assert.Equal("Longe[Contact]", Known(walk.State));
        Assert.Contains("Longe", walk.Message);

        // Adapté (M7-C07) : retour de P2 au contact de Longe, connue : ni rencontre ni disparition.
        WalkResult back = Completed(walk.State, "P2", At(3, 3), W);
        Assert.Empty(back.Steps[0].Encountered);
        Assert.Empty(back.Steps[0].Disappeared);
        Assert.Equal("Longe[Contact]", Known(back.State));

        WalkResult leave = Completed(back.State, "P1", At(4, 1), E);
        Assert.Empty(leave.Steps[0].Encountered);
        Assert.Empty(leave.Steps[0].Disappeared);
        Assert.Equal("Longe[Contact]", Known(leave.State));

        // Adapté : P2, orientée W, s'éloigne vers (2,3) (avant : vers (4,3), P2 étant restée orientée E).
        WalkResult away = Completed(leave.State, "P2", At(2, 3), W);
        Assert.Equal(["Longe"], Gone(away.Steps[0]));
        Assert.Equal("", Known(away.State));
    }

    /// <summary>
    /// Essais du LOT-1P « contact seulement à l'instant initial » et « contact frontal à l'arrivée » ; M6-C13 et 1Q-T2
    /// (mécanisme provisoire : un contact qui n'existe qu'à l'instant initial ne révèle rien) ; PA1-49 ; PA1-24 (contact
    /// initial prolongé le long de la frontière : rencontre) ; PA1-18, PA1-26 (séparés à la fin du pas : disparition) ;
    /// essai manuel 5. O3 : Q, au contact au départ, s'éloigne (T_∩ ∩ [0, 1] = {0}) : rien ; R glisse le long de Longe
    /// (contact sur [0, 2/5]) : rencontrée puis disparue dans le même pas ; F arrive au contact (T_∩ ∩ [0, 1] = {1}) :
    /// rencontrée à l'arrivée, maintenue à travers le tour. Adapté au LOT-1T (M7-C07, contact au repos dès la création) :
    /// Q et R touchant Longe au repos dès la création, Longe est connue par contact au départ ; elle n'est donc rencontrée
    /// ni par Q ni par R ; elle reste connue après le pas de Q, R la touchant encore, et disparaît au pas de R. Le cas F est
    /// inchangé.
    /// </summary>
    [Fact]
    public void LOT1P_PA1_18_24_26_49_ContactAtRestKnownFromCreation_FrontalArrivalIsAnEncounter()
    {
        BattleUnitSetup longe = Foe("Longe", 3, 2, E, Wide);
        Vec[] target = Shape(longe);
        (OracleInterval Closed, OracleInterval Open) q = Leg(600, 600, S, At(3, 3), At(3, 4), target);
        Assert.False(MeetsUnit(q.Closed, afterStart: true));
        Assert.True(MeetsUnit(q.Closed, afterStart: false));
        (OracleInterval Closed, OracleInterval Open) r = Leg(600, 600, E, At(3, 1), At(4, 1), target);
        Assert.True(r.Open.IsEmpty);
        Assert.Equal((0, true), (r.Closed.Upper.CompareTo(Frac(2, 5)), MeetsUnit(r.Closed, afterStart: true)));
        (OracleInterval Closed, OracleInterval Open) f = Leg(600, 600, S, At(3, 0), At(3, 1), target);
        Assert.Equal((0, false), (f.Closed.Lower.CompareTo(1), f.Open.Contains(1)));
        BattleState state = Start(OpenMap(7, 5), [Soldier("Q", 3, 3, S), Soldier("R", 3, 1, E), Soldier("F", 3, 0, S), longe]);

        // Adapté (M7-C07) : avant, Longe restait cachée (« » après le pas de Q) et R la rencontrait
        // (« Longe@FirstTranslation ») avant qu'elle ne disparaisse dans le même pas.
        Assert.Equal("Longe[Contact]", Known(state));
        WalkResult qWalk = Completed(state, "Q", At(3, 4), S);
        Assert.Empty(qWalk.Steps[0].Encountered);
        Assert.Empty(qWalk.Steps[0].Disappeared);
        Assert.Equal("Longe[Contact]", Known(qWalk.State));

        WalkResult rWalk = Completed(qWalk.State, "R", At(4, 1), E);
        Assert.Empty(rWalk.Steps[0].Encountered);
        Assert.Equal(["Longe"], Gone(rWalk.Steps[0]));
        Assert.Equal("", Known(rWalk.State));

        WalkResult fWalk = Completed(rWalk.State, "F", At(3, 1), S);
        Assert.Equal(["Longe@FirstTranslation"], Met(fWalk.Steps[0]));
        Assert.Equal("Longe[Contact]", Known(fWalk.State));
        Assert.Equal("Longe[Contact]", Known(BattleRules.EndPlayerPhase(fWalk.State).State));
    }

    /// <summary>
    /// CT-08 (contact en rotation sans chevauchement) ; O6 ; PA1-12, PA1-29 (contact de rotation transitoire puis
    /// translation séparatrice) ; PA1-15, PA1-30 (contact seulement prévu d'un pas refusé : rien ; le vrai bloqueur est
    /// révélé). P, de 600 × 800 mm (demi-diagonale exacte de 500 mm), tourne de N vers E : selon O6, son coin touche le bord
    /// de Pilier en un seul angle, cos θ = 4/5, sin θ = 3/5, sans chevauchement (O5) ; Pilier est rencontré dans la
    /// rotation et disparaît à la fin du pas. Avec Bloqueur dans la translation, le pas est refusé : Bloqueur seul.
    /// </summary>
    [Fact]
    public void CT08_O6_PA1_12_15_29_30_RotationContactAtTheCertifiedAngle_IsAnEncounter_ButNotInARefusedStep()
    {
        BattleUnitSetup pilier = Foe("Pilier", 1, 2, N, Pillar);
        var rotation = new OracleRotation(CenterOf(At(1, 1)), 300, 400, N, 1, 2);
        OracleContact contact = Assert.Single(ExactOracles.ExpectedContacts(rotation, Shape(pilier)));
        Assert.Equal(OracleContactKind.CornerOnEdge, contact.Kind);
        Assert.Equal((0, 0), (contact.Cos.CompareTo(Frac(4, 5)), contact.Sin.CompareTo(Frac(3, 5))));
        Assert.Null(ExactOracles.FindOverlapWitness(rotation, Shape(pilier), 12));
        Assert.True(ExactOracles.SweepMeetsClosed(rotation, Shape(pilier)));
        Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(Shape(At(1, 1), 600, 800, N), Shape(pilier)));
        Assert.False(MeetsUnit(Leg(600, 800, E, At(1, 1), At(2, 1), Shape(pilier)).Closed, afterStart: false));

        WalkResult walk = Completed(Start(OpenMap(6, 6), [Soldier("P", 1, 1, N, Deep), pilier]), "P", At(3, 1), E, E);
        Assert.Equal(RotationSense.Clockwise, walk.Steps[0].Outcome.Rotation);
        Assert.Equal(["Pilier@Rotation"], Met(walk.Steps[0]));
        Assert.Equal(["Pilier"], Gone(walk.Steps[0]));
        Assert.Empty(walk.Steps[1].Encountered);
        Assert.Equal("", Known(walk.State));

        BattleUnitSetup bloqueur = Foe("Bloqueur", 2, 1, N);
        Assert.True(MeetsUnit(Leg(600, 800, E, At(1, 1), At(2, 1), Shape(bloqueur)).Open, afterStart: false));
        WalkResult refused = Order(Start(OpenMap(6, 6), [Soldier("P", 1, 1, N, Deep), pilier, bloqueur]), "P", At(3, 1));
        Assert.Equal([E, E], refused.Order!.Path!.Steps);
        WalkStepReport step = Assert.Single(refused.Steps);
        Assert.Equal(StepRefusal.VolumeCollision, step.Outcome.Refusal);
        Assert.Equal(["Bloqueur@FirstTranslation"], Blocked(step));
        Assert.Equal("Bloqueur[Obstruction]", Known(refused.State));
        AssertAt(refused.State, "P", At(1, 1), N, 60, 100);
    }

    /// <summary>
    /// Comportement 8 ; M6-C13 et M6-C14 pour les corps (1P-Q7 : rencontre par contact ou recouvrement, visible tant que
    /// le recouvrement dure, aucune mémoire) ; PA1-21 ; PA1-23 (version avec un corps : contact initial maintenu pendant
    /// une rotation acceptée) ; PA1-13, PA1-28, PA1-38 (formes « translation seule », avec un corps : contact au milieu du
    /// pas seulement) ; essai manuel 3. Aucun corps n'interrompt la marche (ARB-B). Adapté au LOT-1T (M7-C07, contact au
    /// repos dès la création) : P2 recouvrant Gisant dès la création, Gisant est connu par contact au départ ; la
    /// rotation de P2 ne le rencontre donc plus, et il disparaît à la fin du pas.
    /// </summary>
    [Fact]
    public void Behaviour8_PA1_13_21_23_28_38_HiddenBodies_RevealedByContactOrOverlap_WithoutStoppingTheWalk()
    {
        BattleUnitSetup corps = Corpse("Corps", 2, 1, N);
        BattleUnitSetup gisant = Corpse("Gisant", 5, 3, E, side: Side.Hostile, condition: UnitCondition.Unconscious);
        BattleUnitSetup dalle = Corpse("Dalle", 1, 3, Direction.SE, Slab);
        // Corps, couché dans le sens de son orientation (N), s'étend de ± 300 mm en x : P1 le touche à t = 3/5 du pas.
        (OracleInterval Closed, OracleInterval Open) corpsLeg = Leg(600, 600, E, At(1, 1), At(2, 1), Shape(corps));
        Assert.Equal((0, false), (corpsLeg.Closed.Lower.CompareTo(Frac(3, 5)), corpsLeg.Open.IsEmpty));
        Assert.Equal(OracleRelation.Overlap, ExactOracles.ClipRelation(Shape(At(5, 3), 600, 600, N), Shape(gisant)));
        Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(Shape(At(6, 3), 600, 600, E), Shape(gisant)));
        (OracleInterval Closed, OracleInterval Open) dalleLeg = Leg(600, 600, E, At(1, 4), At(2, 4), Shape(dalle));
        Assert.True(dalleLeg.Closed.Lower.Sign > 0 && dalleLeg.Closed.Upper.CompareTo(1) < 0 && !dalleLeg.Open.IsEmpty, $"{dalleLeg.Closed}");
        BattleState state = Start(OpenMap(7, 5), [Soldier("P1", 1, 1, E), Soldier("P2", 5, 3, N), Soldier("P3", 1, 4, E), corps, gisant, dalle]);

        // Adapté (M7-C07) : avant, « » ; le camp, l'état et l'absence de ressources de Gisant, lus avant sur l'unité
        // rencontrée, se lisent désormais dans la vue initiale.
        Assert.Equal("Gisant[Contact]", Known(state));
        KnownUnit gisantSeen = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("Gisant"));
        Assert.Equal((Side.Hostile, UnitCondition.Unconscious, null), (gisantSeen.Side, gisantSeen.Condition, gisantSeen.Resources));

        WalkResult onto = Completed(state, "P1", At(2, 1), E);
        Assert.Equal(["Corps@FirstTranslation"], Met(onto.Steps[0]));
        Assert.Equal("Corps[Contact] Gisant[Contact]", Known(onto.State));
        BattleState later = BattleRules.EndPlayerPhase(onto.State).State;
        Assert.Equal("Corps[Contact] Gisant[Contact]", Known(later));
        WalkResult off = Completed(later, "P1", At(3, 1), E);
        Assert.Empty(off.Steps[0].Encountered);
        Assert.Equal(["Corps"], Gone(off.Steps[0]));

        Assert.Equal("Gisant[Contact]", Known(off.State));

        // Adapté (M7-C07) : avant, « Gisant@Rotation » rencontrée ; Gisant, déjà connue, n'est plus rencontrée.
        WalkResult turn = Completed(off.State, "P2", At(6, 3), E);
        Assert.Empty(turn.Steps[0].Encountered);
        Assert.Equal(["Gisant"], Gone(turn.Steps[0]));
        Assert.Equal("", Known(turn.State));

        WalkResult across = Completed(turn.State, "P3", At(2, 4), E);
        Assert.Equal(["Dalle@FirstTranslation"], Met(across.Steps[0]));
        Assert.Equal(["Dalle"], Gone(across.Steps[0]));
        Assert.Equal("", Known(across.State));
    }

    /// <summary>
    /// PA1-43 (version avec des corps) ; M6-C13 « pour un corps, à la première portion où il est touché ». Pas diagonal
    /// par le passage N : Tapis, étendu dans la case du passage, est recouvert dans la première branche ; Natte, dans la
    /// case d'arrivée, dans la seconde. Tapis disparaît à la fin du pas, Natte reste recouverte donc visible. Corps ancrés
    /// par la tête (décision du propriétaire du 12 décembre 2026) : face au nord, un corps va de 150 mm au nord du centre
    /// de sa case à 1 650 mm au sud. Tapis a sa tête en (1,1) et ses pieds dans la case du passage (y de 1 350 à 3 150) :
    /// tête en (1,2), il recouvrirait la case de départ (1,3) et serait connu par contact dès la création. Natte, tête en
    /// (2,2) (x de 2 700 à 3 300, y de 2 850 à 4 650), reste hors d'atteinte au départ et dans la première branche.
    /// </summary>
    [Fact]
    public void PA1_43_DiagonalStep_BodiesMetInTheFirstOrSecondBranch_AreRestitutedByPortion()
    {
        BattleUnitSetup tapis = Corpse("Tapis", 1, 1, N);
        BattleUnitSetup natte = Corpse("Natte", 2, 2, N);
        Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(Shape(At(1, 3), 600, 600, NE), Shape(tapis)));
        Assert.True(MeetsUnit(Leg(600, 600, NE, At(1, 3), At(1, 2), Shape(tapis)).Closed, afterStart: true));
        Assert.False(MeetsUnit(Leg(600, 600, NE, At(1, 3), At(1, 2), Shape(natte)).Closed, afterStart: false));
        Assert.True(MeetsUnit(Leg(600, 600, NE, At(1, 2), At(2, 2), Shape(natte)).Open, afterStart: false));
        WalkResult walk = Completed(Start(OpenMap(5, 5), [Soldier("P", 1, 3, NE), tapis, natte]), "P", At(2, 2), NE);
        Assert.Equal(N, walk.Steps[0].Passage);
        Assert.Equal(["Natte@SecondTranslation", "Tapis@FirstTranslation"], Met(walk.Steps[0]));
        Assert.Equal(["Tapis"], Gone(walk.Steps[0]));
        Assert.Equal("Natte[Contact]", Known(walk.State));
    }

    // ------------------------------------------------------------------------------------------------
    // Connaissance déclarée (M6-C14) et vues des autres camps (bloc 9)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportement 11 ; M6-C14 (« la fin d'une perception n'efface pas une connaissance déclarée ») ; 1P-Q6 a, 1P-Q7
    /// (un corps déclaré reste connu) ; T1K-80 (aucune transmission vers les camps Hostile et Neutre). P1 traverse la
    /// Relique déclarée puis longe et quitte Longe, déclarée : la source « contact » s'ajoute et se retire, la déclaration
    /// demeure ; une unité déjà connue n'est pas « rencontrée ». Les vues Hostile et Neutre restent identiques.
    /// </summary>
    [Fact]
    public void Behaviour11_T1K80_DeclaredKnowledge_IsIndependentOfPerceptionSources_OtherSidesLearnNothing()
    {
        BattleState state = Start(
            OpenMap(7, 5),
            [Soldier("P1", 1, 1, E), Soldier("P2", 0, 4, E), Foe("Longe", 3, 2, E, Wide), Corpse("Relique", 2, 1, N)],
            Declare(Side.Player, "Longe"), Declare(Side.Player, "Relique"), Declare(Side.Hostile, "P2"));
        string hostile = Observe(state.ViewOf(Side.Hostile));
        string neutral = Observe(state.ViewOf(Side.Neutral));
        Assert.Equal("Longe[Declared] Relique[Declared]", Known(state));

        WalkResult walk = Completed(state, "P1", At(3, 1), E, E);
        Assert.All(walk.Steps, step => Assert.Empty(step.Encountered));
        Assert.All(walk.Steps, step => Assert.Empty(step.Disappeared));
        Assert.Equal("Longe[Declared] Relique[Declared,Contact]", Known(walk.Steps[0].View));
        Assert.Equal("Longe[Declared,Contact] Relique[Declared]", Known(walk.State));

        WalkResult away = Completed(walk.State, "P1", At(4, 1), E);
        Assert.Empty(away.Steps[0].Disappeared);
        Assert.Equal("Longe[Declared] Relique[Declared]", Known(away.State));
        BattleState next = BattleRules.EndPlayerPhase(away.State).State;
        Assert.Equal("Longe[Declared] Relique[Declared]", Known(next));
        Assert.Equal(hostile, Observe(next.ViewOf(Side.Hostile)));
        Assert.Equal(neutral, Observe(next.ViewOf(Side.Neutral)));
    }

    // ------------------------------------------------------------------------------------------------
    // Compléments après la relecture indépendante (constats m-2, m-3, m-4 ; sabotages M02, M07, M09, M12)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Comportements 2, 9 et 10 ; M6-C12 (b) (« toutes les unités <b>cachées</b> qui bloquent la première portion ») et
    /// M6-C14 (« U, <b>visible avant l'événement</b> ou rencontrée pendant celui-ci, reste au contact d'une unité du
    /// Joueur ») pour une unité déjà visible avant le pas. Constats m-4 et m-3 de la relecture (sabotages M07 et M12).
    /// (1) P1 rencontre H, couché en travers de la ligne 1, à l'arrivée de son premier pas (contact frontal au seul
    /// instant 1, O3) ; H est maintenu par ce contact. Le pas suivant, planifié quand H était caché, est refusé par H :
    /// déjà visible, H n'est pas « révélé par blocage » (aucune obstruction, aucune phrase, source Contact seule).
    /// (2) H, de 2 400 × 2 400 mm, touche P1 (O2) et bloque sa rotation de S vers SE (témoin O5) : il est révélé par
    /// obstruction (P1 → H). Le pas accepté suivant de P1 glisse le long de H et finit au contact d'angle (O3 : contact
    /// sans chevauchement de t = 0 à t = 1 ; O2 à l'arrivée) : l'obstruction cesse à ce pas, mais H, visible avant lui,
    /// reste visible par contact ; il n'est ni rencontré de nouveau ni disparu. Adapté au LOT-1T (M7-C07, contact au repos
    /// dès la création) pour (2) : H touchant P1 au repos, il est connu par contact dès la création ; le plan, établi sur
    /// une vue qui le connaît, le contourne, et rien n'est révélé par obstruction ; le pas glissant le long de H, depuis
    /// l'état initial, le laisse visible par contact, sans rencontre ni disparition. La fin d'une obstruction relayée par
    /// un contact est couverte par <see cref="Behaviours9_10_PA1_22_34_37_46_StaticContactOfASecondSoldier_KnownAtRestAndMaintained"/>.
    /// </summary>
    [Fact]
    public void Behaviours2_9_10_M6C12b_M6C14_UnitVisibleBeforeTheStep_NotRevealedAgainByBlocking_KeptByItsRevealersContact()
    {
        // (1) Bloqueur déjà visible au pas refusé.
        BattleUnitSetup front = Foe("H", 2, 1, N, Wide);
        (OracleInterval Closed, OracleInterval Open) arrival = Leg(600, 600, E, At(0, 1), At(1, 1), Shape(front));
        Assert.Equal(0, arrival.Closed.Lower.CompareTo(1));
        Assert.False(MeetsUnit(arrival.Open, afterStart: false));
        Assert.True(MeetsUnit(Leg(600, 600, E, At(1, 1), At(2, 1), Shape(front)).Open, afterStart: false));
        WalkResult walk = Order(Start(OpenMap(6, 3), [Soldier("P1", 0, 1, E), front]), "P1", At(4, 1));
        Assert.Equal([E, E, E, E], walk.Order!.Path!.Steps);
        Assert.Equal(2, walk.Steps.Count);
        Assert.Equal(["H@FirstTranslation"], Met(walk.Steps[0]));
        Assert.Equal("H[Contact]", Known(walk.Steps[0].View));
        WalkStepReport refused = walk.Steps[1];
        Assert.Equal(StepRefusal.VolumeCollision, refused.Outcome.Refusal);
        Assert.Empty(refused.RevealedByObstruction);
        Assert.Empty(refused.Disappeared);
        Assert.Equal("H[Contact]", Known(walk.State));
        Assert.DoesNotContain("par blocage", walk.Message);
        AssertAt(walk.State, "P1", At(1, 1), E, 56, 98);

        // (2) Unité révélée par l'obstruction de P1, touchée par P1 pendant et à l'arrivée de son pas accepté suivant.
        BattleUnitSetup block = Foe("H", 2, 1, N, new UnitBody(2400m, 2400m, 1800m));
        Assert.Equal(OracleRelation.Contact, ExactOracles.ClipRelation(Shape(At(1, 1), 600, 600, S), Shape(block)));
        Assert.NotNull(ExactOracles.FindOverlapWitness(new OracleRotation(CenterOf(At(1, 1)), 300, 300, S, -1, 1), Shape(block), 12));
        (OracleInterval Closed, OracleInterval Open) slide = Leg(600, 600, S, At(1, 1), At(1, 2), Shape(block));
        Assert.True(slide.Open.IsEmpty, $"{slide.Open}");
        Assert.True(slide.Closed.Lower.Sign <= 0 && slide.Closed.Upper.CompareTo(1) == 0, $"{slide.Closed}");
        Assert.Equal(OracleRelation.Contact, ExactOracles.ClipRelation(Shape(At(1, 2), 600, 600, S), Shape(block)));
        BattleState touching = Start(OpenMap(6, 4), [Soldier("P1", 1, 1, S), block]);

        // Adapté (M7-C07) : avant, H cachée, rotation S → SE refusée et « H@Rotation » révélée par obstruction, puis
        // « H[Obstruction] » ; désormais H est connue par contact au départ, et l'ordre, planifié en la connaissant,
        // s'exécute sans pas refusé ni obstruction.
        Assert.Equal("H[Contact]", Known(touching));
        WalkResult around = Order(touching, "P1", At(3, 3));
        Assert.True(around.Order!.Execution!.Completed, around.Message);
        Assert.NotEqual(Direction.SE, around.Order.Path!.Steps[0]);
        Assert.All(around.Steps, step => Assert.Empty(step.RevealedByObstruction));
        WalkResult along = Completed(touching, "P1", At(1, 2), S);
        Assert.Empty(along.Steps[0].Encountered);
        Assert.Empty(along.Steps[0].Disappeared);
        Assert.Equal("H[Contact]", Known(along.State));
        Assert.DoesNotContain("n'est plus visible", along.Message);
        AssertAt(along.State, "P1", At(1, 2), S, 56, 98);
    }

    /// <summary>
    /// M6-C14 et 1P-Q11 (« tant qu'au moins une unité du Joueur maintient un contact physique ») ; comportement 9.
    /// Lecture littérale d'I3 (« quel que soit son état ») <b>remplacée au LOT-1T par M7-C07 et M7-C09</b> : seul le
    /// contact au repos d'une unité consciente est une source ; une unité inconsciente ou morte n'apporte rien. Constat
    /// m-2 de la relecture (sabotage M09). Q, unité du Joueur consciente inapte (à genoux), inconsciente ou morte
    /// (couchée), longue de 2 400 mm d'ouest en est (à genoux : 2 400 × 600 face N ; couchée : 600 × 2 400 face E, longue
    /// dans le sens de son orientation, même emprise), touche H sans le chevaucher (O2). Consciente inapte, Q fait
    /// connaître H par contact dès la création ; l'ordre de P1, planifié en connaissant H, la contourne sans obstruction et H reste connue. Inconsciente
    /// ou morte, Q ne fait rien connaître : P1 révèle H par blocage, puis s'en éloigne ; l'obstruction cesse et H disparaît
    /// (avant : H restait visible par le seul contact de Q, dans les trois états).
    /// </summary>
    [Fact]
    public void M6C14_1PQ11_ReplacedByM7C07_OnlyAConsciousPlayerUnitMakesAUnitKnownByContact()
    {
        (UnitCondition Condition, Posture Posture)[] maintainers =
            [(UnitCondition.ConsciousUnfit, Posture.Kneeling), (UnitCondition.Unconscious, Posture.Prone), (UnitCondition.Dead, Posture.Prone)];
        foreach ((UnitCondition condition, Posture posture) in maintainers)
        {
            BattleUnitSetup q = posture == Posture.Prone
                ? Unit("Q", Side.Player, condition, 2, 1, E, posture, new UnitBody(600m, 2400m, 500m), Profile(0, 0))
                : Unit("Q", Side.Player, condition, 2, 1, N, posture, new UnitBody(2400m, 600m, 500m), Profile(0, 0));
            BattleUnitSetup h = Foe("H", 3, 1, N);
            Assert.Equal(OracleRelation.Contact, ExactOracles.ClipRelation(Shape(q), Shape(h)));
            Assert.Equal(OracleRelation.Separated, ExactOracles.ClipRelation(Shape(At(3, 3), 600, 600, S), Shape(h)));
            BattleState state = Start(OpenMap(6, 5), [Soldier("P1", 3, 3, N), q, h]);

            if (condition == UnitCondition.ConsciousUnfit)
            {
                // Adapté (M7-C07) : Q, consciente, fait connaître H par contact au repos dès la création.
                Assert.Equal("H[Contact]", Known(state));
                WalkResult around = Order(state, "P1", At(3, 0));
                Assert.True(around.Order!.Execution!.Completed, around.Message);
                Assert.All(around.Steps, step => Assert.Empty(step.RevealedByObstruction));
                Assert.All(around.Steps, step => Assert.Empty(step.Disappeared));
                Assert.Equal("H[Contact]", Known(around.State));
                continue;
            }

            Assert.Equal("", Known(state));
            WalkResult blocked = Order(state, "P1", At(3, 0));
            Assert.Equal(2, blocked.Steps.Count);
            Assert.Equal(["H@FirstTranslation"], Blocked(blocked.Steps[1]));
            Assert.Equal("H[Obstruction]", Known(blocked.State));

            // Adapté (M7-C09) : avant, aucune disparition et « H[Contact] » maintenue par Q ; une unité inconsciente ou
            // morte n'apporte aucune source.
            WalkResult away = Completed(blocked.State, "P1", At(3, 3), S);
            Assert.True(Gone(away.Steps[0]).SequenceEqual(["H"]), $"{condition} : disparitions [{string.Join(", ", Gone(away.Steps[0]))}].");
            Assert.True(Known(away.State).Length == 0, $"{condition} : « {Known(away.State)} ».");
            Assert.Contains("H n'est plus visible", away.Message);
        }
    }

    /// <summary>
    /// Comportement 4 ; frontière de 1Q-QF1 (M6-C12 (a)) : un pas dont le coût réel égale exactement les TU, l'énergie ou
    /// les deux est payable ; (a) ne s'applique pas et son bloqueur caché est révélé selon (b). Sabotage M02 de la
    /// relecture (« ≥ » au lieu de « > »). Le jumeau sans Guetteur prouve l'égalité : le même pas y est accepté et vide
    /// exactement les TU ou l'énergie. Le cas impayable d'une unité est couvert par
    /// <see cref="Behaviours3_4_1QQF1_PA1_14_25_UnpayableStep_RevealsNoBlocker_AndTellsOnlyWhatThePlayerCanKnow"/>.
    /// </summary>
    [Fact]
    public void Behaviour4_1QQF1_StepPayableToTheLastPoint_RevealsItsHiddenBlocker()
    {
        foreach (UnitResources resources in new[] { Fixed(4, 100), Fixed(60, 2), Fixed(4, 2) })
        {
            BattleUnitSetup walker = Soldier("P", 0, 1, E, resources: resources);
            WalkResult twin = Completed(Start(OpenMap(4, 3), [walker]), "P", At(1, 1), E);
            AssertAt(twin.State, "P", At(1, 1), E, resources.Tu - 4, resources.Energy - 2);

            WalkResult walk = Order(Start(OpenMap(4, 3), [walker, Foe("Guetteur", 1, 1, W)]), "P", At(1, 1));
            WalkStepReport step = Assert.Single(walk.Steps);
            string what = $"{resources.Tu} TU, {resources.Energy} d'énergie";
            Assert.True(step.Outcome.Refusal == StepRefusal.VolumeCollision, $"{what} : motif {step.Outcome.Refusal}.");
            Assert.True(Blocked(step).SequenceEqual(["Guetteur@FirstTranslation"]), $"{what} : bloqueurs révélés [{string.Join(",", Blocked(step))}].");
            Assert.Equal("Guetteur[Obstruction]", Known(walk.State));
            Assert.Contains("par blocage", walk.Message);
            AssertAt(walk.State, "P", At(0, 1), E, resources.Tu, resources.Energy);
        }
    }
}
