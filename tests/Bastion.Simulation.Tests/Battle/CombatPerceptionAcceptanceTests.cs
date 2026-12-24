using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants des dégâts, de la mort et de la perception au combat (<c>MEC-0008</c>, M8-C08, M8-C09,
/// M8-C14, section 4, M8-Q1 à M8-Q3 ; mandat LOT-1W, §12, §13 et §18 « Dégâts et perception » ; complément : M8-C14, R1 à
/// R10, atomicité de la rotation de tir). Batailles construites par les tests ; au-delà de 12 cases (18 m), aucune unité
/// n'en voit une autre, de sorte que chaque connaissance a une source maîtrisée (déclaration, tir, vue d'un guetteur).
/// </summary>
public class CombatPerceptionAcceptanceTests
{
    private static ShotResult Shoot(BattleState state, string shooter = "P1", string target = "H1", FireMode mode = FireMode.Aimed) =>
        BattleRules.OrderShot(state, Id(shooter), Id(target), mode);

    private static BattleProgress End(BattleState state)
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(state);
        Assert.True(progress.Accepted, progress.Message);
        return progress;
    }

    private static string Reports(BattleProgress progress) =>
        string.Join(" ; ", progress.Shots.Select(shot => $"{shot.Turn}:{shot.Shooter}>{shot.Target}{(shot.Hit ? "!" : "-")}"));

    /// <summary>
    /// Duel à 15 cases sur carte ouverte de 30 × 5 : P1 en (1,2), H1 en (16,2). Personne ne voit personne. Par défaut,
    /// le Joueur connaît H1 par déclaration, H1 a 39 TU (un tir visé, réserve de 15 TU gardée, M8-C22) sans récupération, face à l'ouest.
    /// </summary>
    private static BattleState LongDuel(
        Posture shooterPosture = Posture.Standing,
        int hostileTu = 39,
        Direction hostileFacing = Direction.W,
        int hostileHitPoints = 30,
        int playerHitPoints = 30,
        bool playerKnowsHostile = true,
        bool hostileKnowsPlayer = false,
        BattleUnitSetup[]? extra = null,
        int playerTu = 60,
        int playerLoaded = 10,
        Direction playerFacing = Direction.E)
    {
        var declared = new List<DeclaredKnowledge>();
        if (playerKnowsHostile)
        {
            declared.Add(Declare(Side.Player, "H1"));
        }

        if (hostileKnowsPlayer)
        {
            declared.Add(Declare(Side.Hostile, "P1"));
        }

        BattleUnitSetup[] units =
        [
            Fighter("P1", Side.Player, 1, 2, playerFacing, shooterPosture, hitPoints: playerHitPoints, loaded: playerLoaded, tu: playerTu),
            Fighter("H1", Side.Hostile, 16, 2, hostileFacing, tu: hostileTu, hitPoints: hostileHitPoints),
            .. extra ?? [],
        ];
        return Start(Scenario(Open(30, 5), units, declared));
    }

    // ------------------------------------------------------------------------------------------------
    // Mort, chute, corps
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Mort à zéro point de vie (M8-C08) : H1 à 12 PV, coup de 12 (intensité 100) : mort, PV ramenés à 0 ; à 13 PV, il
    /// survit avec 1 PV.
    /// </summary>
    [Theory]
    [InlineData(12, true, 0)]
    [InlineData(13, false, 1)]
    public void AUnitDies_AtZeroHitPointsOrLess(int hitPoints, bool dies, int remaining)
    {
        BattleState state = Scripted(LongDuel(hostileTu: 0, hostileHitPoints: hitPoints,
            extra: [Fighter("H2", Side.Hostile, 28, 4, Direction.E, tu: 0)]), 1, 100);
        ShotResult shot = Shoot(state);
        Assert.Equal(12, shot.Damage);
        Assert.Equal(dies, shot.TargetKilled);
        KnownUnit h1 = Own(shot.State, "H1");
        Assert.Equal(remaining, h1.Combat!.HitPoints);
        Assert.Equal(dies ? UnitCondition.Dead : UnitCondition.ConsciousFit, h1.Condition);
        Assert.Null(shot.State.Outcome);
    }

    /// <summary>
    /// Quatre cas de chute (M8-C08) : H1 debout en (5,2), face à l'est, tué par P1 en (1,2). Blocs bas (100 mm) : ils
    /// gênent la chute sans masquer le tir. Couché, le corps s'étend derrière la tête, sur la case arrière.
    /// (1) Aucun bloc : orientation propre, est (corps vers (4,2)). (2) Bloc en (4,2) : orientation opposée, ouest (corps
    /// vers (6,2)). (3) Blocs en (4,2) et (6,2) : en tournant dans le sens horaire depuis l'est, le sud-est (corps vers le
    /// nord-ouest) mord sur (4,2) près de son coin (le bord du corps passe à environ (−962 ; −538) mm de la tête) ; le sud
    /// (corps vers (5,1)) est libre. (4) Les huit voisines bloquées : aucune chute, posture et orientation conservées.
    /// </summary>
    [Theory]
    [InlineData(0, Posture.Prone, Direction.E)]
    [InlineData(1, Posture.Prone, Direction.W)]
    [InlineData(2, Posture.Prone, Direction.S)]
    [InlineData(3, Posture.Standing, Direction.E)]
    public void Fall_FollowsTheFourCases(int scenario, Posture posture, Direction orientation)
    {
        var builder = new TacticalMapBuilder(10, 5, 1500m);
        (int, int)[][] blocks =
        [
            [],
            [(4, 2)],
            [(4, 2), (6, 2)],
            [(4, 1), (4, 2), (4, 3), (5, 1), (5, 3), (6, 1), (6, 2), (6, 3)],
        ];
        foreach ((int column, int row) in blocks[scenario])
        {
            builder.Block(At(column, row), 100);
        }

        BattleState state = Scripted(Start(builder.Build(),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 5, 2, Direction.E, hitPoints: 6, tu: 0),
            Fighter("H2", Side.Hostile, 9, 0, Direction.N, tu: 0),
        ], Declare(Side.Player, "H1")), 1, 50);
        ShotResult shot = Shoot(state);
        Assert.True(shot.TargetKilled, shot.Message);
        KnownUnit body = Own(shot.State, "H1");
        Assert.Equal(UnitCondition.Dead, body.Condition);
        Assert.Equal(posture, body.Posture);
        Assert.Equal(orientation, body.Orientation);
        Assert.Equal(At(5, 2), body.Position);
        Assert.Equal(posture == Posture.Prone ? orientation : null, shot.FallOrientation);
        if (posture == Posture.Prone)
        {
            Assert.Equal((600, 1800, 500, -750), (body.WidthMm, body.DepthMm, body.HeightMm, body.ForwardOffsetMm));
        }
    }

    /// <summary>
    /// Le corps reste traversable (M8-C08) : H1 tué en (5,2), tombé face à l'est, corps sur (4,2) et (5,2) ; P1 marche de
    /// (1,2) à (7,2) à travers le corps : six pas exécutés.
    /// </summary>
    [Fact]
    public void TheBody_IsTraversable()
    {
        BattleState state = Scripted(Start(Open(10, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 5, 2, Direction.E, hitPoints: 6, tu: 0),
            Fighter("H2", Side.Hostile, 9, 0, Direction.N, tu: 0),
        ], Declare(Side.Player, "H1")), 1, 50);
        ShotResult shot = Shoot(state);
        Assert.True(shot.TargetKilled);
        WalkResult walk = BattleRules.OrderWalk(shot.State, Id("P1"), At(7, 2));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal(6, walk.Steps.Count);
        Assert.All(walk.Steps, step => Assert.True(step.Outcome.Accepted));
        Assert.Equal(At(7, 2), Own(walk.State, "P1").Position);
    }

    /// <summary>
    /// Un observateur mort cesse aussitôt d'informer son camp (M8-C08, M7-C09 annotée) : H1 en (6,2), face à l'ouest, voit
    /// P1 et P2 ; H2, au loin, ne voit personne. P1 tue H1 : le camp Hostile ne connaît plus P2 (plus aucune source) et ne
    /// connaît P1 que par la révélation de son tir. Les sources vue et contact des trois camps sont celles de l'oracle
    /// d'observation, qui ignore les observateurs morts.
    /// </summary>
    [Fact]
    public void ADeadObserver_StopsInformingItsSide()
    {
        TacticalMap map = Open(30, 6);
        BattleState state = Scripted(Start(map,
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("P2", Side.Player, 3, 4, Direction.N),
            Fighter("H1", Side.Hostile, 6, 2, Direction.W, hitPoints: 6, tu: 0),
            Fighter("H2", Side.Hostile, 28, 2, Direction.E, tu: 0),
        ]), 1, 50);
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P2"));

        ShotResult shot = Shoot(state);
        Assert.True(shot.TargetKilled);
        Assert.Null(Bases(shot.State, Side.Hostile, "P2"));
        Assert.Equal("Shot", Bases(shot.State, Side.Hostile, "P1"));
        Assert.Equal("Sight", Bases(shot.State, Side.Player, "H1"));
        ObservationKit.AssertMatchesOracle(new ObservationOracle(map), shot.State, "après la mort de H1");
    }

    // ------------------------------------------------------------------------------------------------
    // Révélation du tireur : R1 à R10 (section 4)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// R1 : P1 tire sur H1 (touché ou manqué) sans se déplacer ; il entre dans la vue Hostile dès le tir, y reste pendant
    /// toute la phase Hostile (H1, qui ne le voit pas, le choisit pour cible et tire), puis n'y figure plus au tour 2, faute
    /// d'autre source. Jumeau : sans le tir de P1, H1 ne tire pas.
    /// </summary>
    [Theory]
    [InlineData(100, 0)]
    [InlineData(1, 50)]
    public void R1_TheShooterIsRevealedToTheTargetSideUntilTheEndOfItsNextPhase(int roll, int intensity)
    {
        int[] draws = intensity == 0 ? [roll, 100] : [roll, intensity, 100];
        BattleState state = Scripted(LongDuel(), draws);
        Assert.Null(Bases(state, Side.Hostile, "P1"));
        ShotResult shot = Shoot(state);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal("Shot", Bases(shot.State, Side.Hostile, "P1"));

        BattleProgress hostile = End(shot.State);
        Assert.Equal("1:H1>P1-", Reports(hostile));
        Assert.Equal(2, hostile.State.Turn);
        Assert.Null(Bases(hostile.State, Side.Hostile, "P1"));

        BattleProgress twin = End(Scripted(LongDuel()));
        Assert.Empty(twin.Shots);
    }

    /// <summary>
    /// R2 : P1 tire, puis un pas de son ordre de déplacement est exécuté, dans chacun des trois modes (marche debout, marche
    /// basse à genou, reptation couchée) : la révélation expire à ce pas ; pendant la phase Hostile, H1, sans autre
    /// connaissance de P1, ne le choisit pas (aucun tir : un tirage de plus lèverait une exception).
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing)]
    [InlineData(Posture.Kneeling)]
    [InlineData(Posture.Prone)]
    public void R2_AnExecutedStepEndsTheReveal_InEveryLocomotionMode(Posture posture)
    {
        ShotResult shot = Shoot(Scripted(LongDuel(posture), 100));
        Assert.Equal("Shot", Bases(shot.State, Side.Hostile, "P1"));
        WalkResult walk = BattleRules.OrderWalk(shot.State, Id("P1"), At(1, 3));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Single(walk.Steps);
        Assert.True(walk.Steps[0].Outcome.Accepted);
        Assert.Equal(posture, Own(walk.State, "P1").Posture);
        Assert.Null(Bases(walk.State, Side.Hostile, "P1"));
        BattleProgress hostile = End(walk.State);
        Assert.Empty(hostile.Shots);
    }

    /// <summary>
    /// R3a : P1 tire, puis un ordre de déplacement refusé, une rotation sur place, un changement de posture ou un
    /// rechargement : la révélation est maintenue, et H1 tire sur P1 pendant la phase Hostile.
    /// </summary>
    [Theory]
    [InlineData("marche refusée")]
    [InlineData("rotation")]
    [InlineData("posture")]
    [InlineData("rechargement")]
    public void R3a_RefusedWalkRotationPostureAndReload_KeepTheReveal(string action)
    {
        ShotResult shot = Shoot(Scripted(LongDuel(), 100, 100));
        BattleState after = action switch
        {
            "marche refusée" => Refused(BattleRules.OrderWalk(shot.State, Id("P1"), At(29, 4))),
            "rotation" => Accepted(BattleRules.Rotate(shot.State, Id("P1"), Direction.N)),
            "posture" => Accepted(BattleRules.ChangePosture(shot.State, Id("P1"), Posture.Kneeling)),
            _ => BattleRules.OrderReload(shot.State, Id("P1")) is { Accepted: true } reload ? reload.State : throw new InvalidOperationException(),
        };
        Assert.Equal("Shot", Bases(after, Side.Hostile, "P1"));
        Assert.Equal("1:H1>P1-", Reports(End(after)));

        static BattleState Refused(WalkResult walk)
        {
            Assert.False(walk.Accepted);
            return walk.State;
        }

        static BattleState Accepted(UnitActionResult action)
        {
            Assert.True(action.Accepted, action.Message);
            return action.State;
        }
    }

    /// <summary>
    /// R3b : P1 tire, puis un ordre de déplacement accepté vers (0,2) voit son premier pas bloqué sur l'état réel par un
    /// civil caché derrière lui : aucun pas exécuté (révélation du civil par obstruction), la révélation du tireur est
    /// maintenue et H1 tire.
    /// </summary>
    [Fact]
    public void R3b_AnAcceptedOrderWhoseFirstStepIsBlocked_KeepsTheReveal()
    {
        BattleState state = Scripted(LongDuel(extra: [Civil("N1", 0, 2, Direction.N)]), 100, 100);
        Assert.Null(Bases(state, Side.Player, "N1"));
        ShotResult shot = Shoot(state);
        WalkResult walk = BattleRules.OrderWalk(shot.State, Id("P1"), At(0, 2));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Single(walk.Steps);
        Assert.False(walk.Steps[0].Outcome.Accepted);
        Assert.Equal(At(1, 2), Own(walk.State, "P1").Position);
        Assert.Equal("Obstruction", Bases(walk.State, Side.Player, "N1"));
        Assert.Equal("Shot", Bases(walk.State, Side.Hostile, "P1"));
        Assert.Equal("1:H1>P1-", Reports(End(walk.State)));
    }

    /// <summary>
    /// R4 : H1, qui connaît P1 par déclaration, tire pendant la phase Hostile du tour 1 ; il figure dans la vue du Joueur
    /// pendant la phase Joueur du tour 2 (le Joueur peut le viser) ; la source expire à la clôture de cette phase ; au tour
    /// 3, il n'y figure plus (H1, sans TU, n'a pas retiré).
    /// </summary>
    [Fact]
    public void R4_AHostileShooterIsKnownToThePlayerUntilTheEndOfTheNextPlayerPhase()
    {
        BattleState state = Scripted(LongDuel(playerKnowsHostile: false, hostileKnowsPlayer: true), 100);
        Assert.Null(Bases(state, Side.Player, "H1"));
        BattleProgress first = End(state);
        Assert.Equal("1:H1>P1-", Reports(first));
        Assert.Equal("Shot", Bases(first.State, Side.Player, "H1"));
        Assert.True(BattleRules.PreviewShot(first.State, Id("P1"), Id("H1"), FireMode.Aimed).Valid);

        BattleProgress second = End(first.State);
        Assert.Empty(second.Shots);
        Assert.Equal(3, second.State.Turn);
        Assert.Null(Bases(second.State, Side.Player, "H1"));
        Assert.Equal(ShotRefusal.UnknownTarget, BattleRules.PreviewShot(second.State, Id("P1"), Id("H1"), FireMode.Aimed).ShotRefusal);
    }

    /// <summary>
    /// R5 : à l'échéance, un tireur encore connu par une autre source reste dans la vue du camp visé : par déclaration
    /// (Hostile déclaré connaître P1), par la vue (H2, à 6 cases, face à P1), et, côté Joueur, par déclaration (H1 tire sans
    /// rotation : sa déclaration est maintenue).
    /// </summary>
    [Fact]
    public void R5_AtExpiry_AnotherSourceKeepsTheShooterKnown()
    {
        ShotResult declared = Shoot(Scripted(LongDuel(hostileTu: 0, hostileKnowsPlayer: true), 100));
        Assert.Equal("Declared,Shot", Bases(declared.State, Side.Hostile, "P1"));
        Assert.Equal("Declared", Bases(End(declared.State).State, Side.Hostile, "P1"));

        ShotResult seen = Shoot(Scripted(LongDuel(hostileTu: 0, extra: [Fighter("H2", Side.Hostile, 7, 3, Direction.W, tu: 0)]), 100));
        Assert.Equal("Sight,Shot", Bases(seen.State, Side.Hostile, "P1"));
        Assert.Equal("Sight", Bases(End(seen.State).State, Side.Hostile, "P1"));

        BattleProgress hostileShot = End(Scripted(LongDuel(hostileKnowsPlayer: true), 100));
        Assert.Equal("Declared,Shot", Bases(hostileShot.State, Side.Player, "H1"));
        Assert.Equal("Declared", Bases(End(hostileShot.State).State, Side.Player, "H1"));
    }

    /// <summary>
    /// R6 : à la clôture d'une phase, seules les révélations par tir échues disparaissent ; toutes les autres connaissances
    /// des trois camps (déclaration, vue, obstruction) sont identiques. Clôture de la phase Hostile du tour 1 (révélation de
    /// P1, qui a tiré sur H1), puis clôture de la phase Joueur du tour 2 (révélation de H2, qui a tiré sur P2 au tour 1).
    /// </summary>
    [Fact]
    public void R6_ClosingAPhase_RemovesOnlyTheExpiredShotReveals()
    {
        BattleState state = Scripted(Start(Scenario(Open(30, 8),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("P2", Side.Player, 20, 6, Direction.N),
            Fighter("P3", Side.Player, 3, 6, Direction.E),
            Civil("N1", 2, 6, Direction.N),
            Fighter("H1", Side.Hostile, 16, 2, Direction.W, tu: 0),
            Fighter("H2", Side.Hostile, 24, 6, Direction.W, tu: 39),
            Fighter("H3", Side.Hostile, 28, 0, Direction.E, tu: 0),
        ], [Declare(Side.Player, "H1"), Declare(Side.Player, "H3"), Declare(Side.Hostile, "P3")])), 100, 100);

        // Obstruction : P3 marche vers l'ouest, son premier pas est bloqué par N1, caché derrière lui.
        WalkResult blocked = BattleRules.OrderWalk(state, Id("P3"), At(2, 6));
        Assert.Equal("Obstruction", Bases(blocked.State, Side.Player, "N1"));
        ShotResult shot = Shoot(blocked.State);
        Assert.Equal("Shot", Bases(shot.State, Side.Hostile, "P1"));
        Assert.Equal("Sight", Bases(shot.State, Side.Hostile, "P2"));
        Assert.Equal("Declared", Bases(shot.State, Side.Hostile, "P3"));
        Assert.Null(Bases(shot.State, Side.Player, "H2"));

        // Clôture de la phase Hostile du tour 1 : H2 tire sur P2 ; côté Hostile, seule la révélation de P1 disparaît.
        BattleProgress first = End(shot.State);
        Assert.Equal("1:H2>P2-", Reports(first));
        Assert.Equal(Knowledge(shot.State, Side.Hostile, without: "P1"), Knowledge(first.State, Side.Hostile));
        Assert.Equal(Knowledge(shot.State, Side.Player), Knowledge(first.State, Side.Player, without: "H2"));
        Assert.Equal("Shot", Bases(first.State, Side.Player, "H2"));
        Assert.Equal(Knowledge(shot.State, Side.Neutral), Knowledge(first.State, Side.Neutral));

        // Clôture de la phase Joueur du tour 2 (phase Hostile du tour 2 sans action) : seule la révélation de H2 disparaît.
        BattleProgress second = End(first.State);
        Assert.Empty(second.Shots);
        Assert.Equal(Knowledge(first.State, Side.Player, without: "H2"), Knowledge(second.State, Side.Player));
        Assert.Equal(Knowledge(first.State, Side.Hostile), Knowledge(second.State, Side.Hostile));
        Assert.Equal(Knowledge(first.State, Side.Neutral), Knowledge(second.State, Side.Neutral));
        foreach (string id in new[] { "P1", "P2", "P3", "H1", "H2", "H3", "N1" })
        {
            Assert.Equal(Describe(Own(first.State, id)), Describe(Own(second.State, id)));
        }

        static string Knowledge(BattleState state, Side side, string? without = null) =>
            string.Join(" ", state.ViewOf(side).Units
                .Where(unit => unit.Side != side && unit.Id.Value != without)
                .Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]@{unit.Position}{unit.Orientation}{unit.Posture}{unit.Condition}"));
    }

    /// <summary>
    /// R7 : deux tirs dans la même phase, sans pas entre eux : révélation maintenue jusqu'à la fin de la phase Hostile (H1
    /// riposte, puis P1 n'est plus connu au tour 2). Tir, pas (expiration), nouveau tir : de nouveau révélé, avec l'échéance
    /// du dernier tir (H1 riposte encore).
    /// </summary>
    [Fact]
    public void R7_EachAcceptedShotRenewsTheReveal()
    {
        ShotResult first = Shoot(Scripted(LongDuel(), 100, 100, 100), mode: FireMode.Snap);
        ShotResult second = Shoot(first.State, mode: FireMode.Snap);
        Assert.Equal("Shot", Bases(second.State, Side.Hostile, "P1"));
        BattleProgress end = End(second.State);
        Assert.Equal("1:H1>P1-", Reports(end));
        Assert.Null(Bases(end.State, Side.Hostile, "P1"));

        ShotResult shot = Shoot(Scripted(LongDuel(), 100, 100, 100), mode: FireMode.Snap);
        WalkResult walk = BattleRules.OrderWalk(shot.State, Id("P1"), At(1, 3));
        Assert.Null(Bases(walk.State, Side.Hostile, "P1"));
        ShotResult again = Shoot(walk.State, mode: FireMode.Snap);
        Assert.True(again.Accepted, again.Message);
        Assert.Equal("Shot", Bases(again.State, Side.Hostile, "P1"));
        BattleProgress after = End(again.State);
        Assert.Equal("1:H1>P1-", Reports(after));
        Assert.Null(Bases(after.State, Side.Hostile, "P1"));
    }

    /// <summary>
    /// R8 : un tireur révélé sans ligne de tir dégagée ne peut pas être visé. P1, debout derrière un bloc de 1 000 mm en
    /// (2,2), tire par-dessus sur H1 ; puis il se couche (la révélation est maintenue). Couché, aucun de ses 18 points n'est
    /// relié à l'œil de H1 (oracle) : H1, qui le connaît par le tir et a 60 TU, ne le choisit pas (aucun tir).
    /// </summary>
    [Fact]
    public void R8_ARevealedShooterWithoutLineOfFire_IsNotTargeted()
    {
        TacticalMap map = new TacticalMapBuilder(30, 5, 1500m).Block(At(2, 2), 1000).Build();
        BattleUnitSetup hostile = Fighter("H1", Side.Hostile, 16, 2, Direction.W, tu: 60);
        BattleState state = Scripted(Start(map, [Fighter("P1", Side.Player, 1, 2, Direction.E), hostile], Declare(Side.Player, "H1")), 100);
        ShotResult shot = Shoot(state);
        Assert.True(shot.Accepted, shot.Message);
        UnitActionResult prone = BattleRules.ChangePosture(shot.State, Id("P1"), Posture.Prone);
        Assert.True(prone.Accepted, prone.Message);
        Assert.Equal("Shot", Bases(prone.State, Side.Hostile, "P1"));

        BattleUnitSetup proneP1 = Fighter("P1", Side.Player, 1, 2, Direction.E, Posture.Prone);
        Assert.Equal(0, ExposureOracle.Count(map, hostile, Direction.W, proneP1));
        BattleProgress end = End(prone.State);
        Assert.Empty(end.Shots);
        Assert.Equal(60, Own(end.State, "H1").Resources!.Tu);
    }

    /// <summary>
    /// R9 : non-fuite. Jumeaux : (A) H1 tire sur P1 (manqué) au tour 1 ; (B) H1 n'a pas de TU et ne tire pas. Avant le tir et
    /// après l'échéance (tour 3), la vue du Joueur, les réponses à ses commandes (aperçu, ordre de tir, rechargement,
    /// zone), les messages et les événements de phase qui lui sont visibles sont identiques.
    /// </summary>
    [Fact]
    public void R9_BeforeTheShotAndAfterExpiry_NothingThePlayerReceivesDependsOnTheShooter()
    {
        BattleState a0 = Scripted(LongDuel(playerKnowsHostile: false, hostileKnowsPlayer: true), 100);
        BattleState b0 = Scripted(LongDuel(hostileTu: 0, playerKnowsHostile: false, hostileKnowsPlayer: true));
        AssertSameForThePlayer(a0, b0);

        BattleProgress a1 = End(a0);
        BattleProgress b1 = End(b0);
        Assert.Equal("1:H1>P1-", Reports(a1));
        BattleProgress a2 = End(a1.State);
        BattleProgress b2 = End(b1.State);
        Assert.Equal(a2.Message, b2.Message);
        Assert.Equal(a2.Shots, b2.Shots);
        Assert.Equal(a2.EventsVisibleTo(Side.Player), b2.EventsVisibleTo(Side.Player));
        AssertSameForThePlayer(a2.State, b2.State);

        static void AssertSameForThePlayer(BattleState a, BattleState b)
        {
            Assert.Equal(Views(a).Split(" | ")[0], Views(b).Split(" | ")[0]);
            foreach (string target in new[] { "H1", "H9" })
            {
                Assert.Equal(BattleRules.PreviewShot(a, Id("P1"), Id(target), FireMode.Aimed).Message, BattleRules.PreviewShot(b, Id("P1"), Id(target), FireMode.Aimed).Message);
                Assert.Equal(BattleRules.OrderShot(a, Id("P1"), Id(target), FireMode.Snap).Message, BattleRules.OrderShot(b, Id("P1"), Id(target), FireMode.Snap).Message);
            }

            Assert.Equal(BattleRules.OrderReload(a, Id("P1")).Message, BattleRules.OrderReload(b, Id("P1")).Message);
            Assert.Equal(BattleRules.CheckSelection(a, Id("H1")).Refusal, BattleRules.CheckSelection(b, Id("H1")).Refusal);
            Assert.Equal(
                BattleRules.ComputeReachableZone(a, Id("P1")).Cells.Count,
                BattleRules.ComputeReachableZone(b, Id("P1")).Cells.Count);
        }
    }

    /// <summary>
    /// R10 : un tireur révélé est tué. (a) H1 a tiré au tour 1 ; au tour 2, P1 le tue : la révélation expire à sa mort ; ni
    /// vue ni autre source : le corps disparaît de la vue du Joueur, sans trace (restitué comme disparu). (b) Même chose,
    /// mais P2 voit H1 : le corps reste connu par la vue. (c) Côté Hostile : P1, révélé par son tir, est tué par la riposte
    /// de H1 ; son corps, que nul Hostile ne voit, quitte la vue Hostile.
    /// </summary>
    [Fact]
    public void R10_AKilledShooterStaysKnownOnlyThroughAnotherSource()
    {
        BattleProgress revealed = End(Scripted(LongDuel(playerKnowsHostile: false, hostileKnowsPlayer: true, hostileHitPoints: 6), 100, 1, 50));
        Assert.Equal("Shot", Bases(revealed.State, Side.Player, "H1"));
        ShotResult kill = Shoot(revealed.State);
        Assert.True(kill.TargetKilled, kill.Message);
        Assert.Null(Bases(kill.State, Side.Player, "H1"));
        Assert.Contains(Id("H1"), kill.Disappeared);

        BattleProgress watched = End(Scripted(LongDuel(playerKnowsHostile: false, hostileKnowsPlayer: true, hostileHitPoints: 6,
            extra: [Fighter("P2", Side.Player, 10, 3, Direction.E, tu: 0)]), 100, 1, 50));
        Assert.Equal("Sight,Shot", Bases(watched.State, Side.Player, "H1"));
        ShotResult killSeen = Shoot(watched.State);
        Assert.True(killSeen.TargetKilled);
        Assert.Equal("Sight", Bases(killSeen.State, Side.Player, "H1"));
        Assert.DoesNotContain(Id("H1"), killSeen.Disappeared);

        ShotResult playerShot = Shoot(Scripted(LongDuel(playerHitPoints: 6, extra: [Fighter("P2", Side.Player, 1, 4, Direction.W)]), 100, 1, 50));
        Assert.Equal("Shot", Bases(playerShot.State, Side.Hostile, "P1"));
        BattleProgress riposte = End(playerShot.State);
        Assert.Equal("1:H1>P1!", Reports(riposte));
        Assert.True(riposte.Shots[0].Killed);
        Assert.Null(Bases(riposte.State, Side.Hostile, "P1"));
        Assert.Equal(UnitCondition.Dead, Own(riposte.State, "P1").Condition);
    }

    // ------------------------------------------------------------------------------------------------
    // M8-C14 : connaissances déclarées dans les scénarios de combat
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le camp Hostile connaît P1 par déclaration seulement (15 cases, nul ne le voit). Expiration à un pas exécuté, à une
    /// rotation exécutée (volontaire ou nécessaire au tir), à un changement de posture exécuté ; maintien après un tir sans
    /// rotation (la révélation du tir s'y ajoute), un rechargement et des actions refusées (marche hors zone, rotation et
    /// posture faute de TU, tir refusé).
    /// </summary>
    [Theory]
    [InlineData("pas", null)]
    [InlineData("rotation", null)]
    [InlineData("posture", null)]
    [InlineData("tir avec rotation", "Shot")]
    [InlineData("tir sans rotation", "Declared,Shot")]
    [InlineData("rechargement", "Declared")]
    [InlineData("marche refusée", "Declared")]
    [InlineData("rotation refusée", "Declared")]
    [InlineData("posture refusée", "Declared")]
    [InlineData("tir refusé", "Declared")]
    public void M8C14_DeclaredKnowledge_ExpiresOnlyOnAnEffectiveChange(string action, string? expected)
    {
        BattleState state = Scripted(LongDuel(hostileTu: 0, hostileKnowsPlayer: true, playerLoaded: 5), 100);
        BattleState poor = LongDuel(hostileTu: 0, hostileKnowsPlayer: true, playerTu: 0);
        BattleState north = Scripted(LongDuel(hostileTu: 0, hostileKnowsPlayer: true, playerFacing: Direction.N), 100);
        Assert.Equal("Declared", Bases(state, Side.Hostile, "P1"));
        (bool accepted, BattleState after) = action switch
        {
            "pas" => Walk(BattleRules.OrderWalk(state, Id("P1"), At(1, 3))),
            "rotation" => Act(BattleRules.Rotate(state, Id("P1"), Direction.N)),
            "posture" => Act(BattleRules.ChangePosture(state, Id("P1"), Posture.Kneeling)),
            "tir avec rotation" => Fire(Shoot(north)),
            "tir sans rotation" => Fire(Shoot(state)),
            "rechargement" => BattleRules.OrderReload(state, Id("P1")) is var reload ? (reload.Accepted, reload.State) : default,
            "marche refusée" => Walk(BattleRules.OrderWalk(state, Id("P1"), At(29, 4))),
            "rotation refusée" => Act(BattleRules.Rotate(poor, Id("P1"), Direction.N)),
            "posture refusée" => Act(BattleRules.ChangePosture(poor, Id("P1"), Posture.Kneeling)),
            _ => Fire(Shoot(state, target: "H9")),
        };
        Assert.Equal(!action.Contains("refus", StringComparison.Ordinal), accepted);
        Assert.Equal(expected, Bases(after, Side.Hostile, "P1"));

        static (bool, BattleState) Walk(WalkResult walk) => (walk.Accepted && walk.Steps.All(step => step.Outcome.Accepted), walk.State);

        static (bool, BattleState) Act(UnitActionResult result) => (result.Accepted, result.State);

        static (bool, BattleState) Fire(ShotResult shot) => (shot.Accepted, shot.State);
    }

    /// <summary>
    /// M8-C14 : la disparition d'une déclaration n'annule aucune autre source (H2 voit P1 : après la rotation de P1, il
    /// reste connu par la vue) ; une déclaration expirée ne renaît pas (P1 revient à son orientation : toujours pas
    /// déclarée) ; la mort de l'unité déclarée fait expirer la déclaration (P1 tué par H1, son corps n'est plus connu).
    /// </summary>
    [Fact]
    public void M8C14_OtherSourcesAreIndependent_AnExpiredDeclarationDoesNotRevive_AndDeathEndsIt()
    {
        BattleState seen = LongDuel(hostileTu: 0, hostileKnowsPlayer: true, extra: [Fighter("H2", Side.Hostile, 7, 3, Direction.W, tu: 0)]);
        Assert.Equal("Declared,Sight", Bases(seen, Side.Hostile, "P1"));
        BattleState turned = BattleRules.Rotate(seen, Id("P1"), Direction.NE).State;
        Assert.Equal("Sight", Bases(turned, Side.Hostile, "P1"));

        BattleState alone = BattleRules.Rotate(LongDuel(hostileTu: 0, hostileKnowsPlayer: true), Id("P1"), Direction.N).State;
        BattleState back = BattleRules.Rotate(alone, Id("P1"), Direction.E).State;
        Assert.Null(Bases(back, Side.Hostile, "P1"));
        Assert.Equal(Direction.E, Own(back, "P1").Orientation);

        BattleProgress killed = End(Scripted(LongDuel(hostileKnowsPlayer: true, playerHitPoints: 6,
            extra: [Fighter("P2", Side.Player, 1, 4, Direction.W)]), 1, 50));
        Assert.Equal("1:H1>P1!", Reports(killed));
        Assert.Null(Bases(killed.State, Side.Hostile, "P1"));
    }

    /// <summary>
    /// M8-C14 hors combat : dans un scénario technique (sans réglages de combat), la déclaration est inchangée après un pas,
    /// une rotation et un changement de posture de l'unité déclarée.
    /// </summary>
    [Fact]
    public void M8C14_DoesNotApplyOutsideCombatScenarios()
    {
        UnitProfile infantry = ObservationScenario.Infantry;
        BattleState state = ObservationKit.Start(Open(30, 5),
        [
            ObservationKit.Member("P1", Side.Player, 1, 2, Direction.E, infantry),
            ObservationKit.Member("H1", Side.Hostile, 16, 2, Direction.W, infantry),
        ], Declare(Side.Hostile, "P1"), Declare(Side.Player, "H1"));
        Assert.False(state.IsCombat);
        BattleState stepped = BattleRules.OrderWalk(state, Id("P1"), At(1, 3)).State;
        BattleState turned = BattleRules.Rotate(stepped, Id("P1"), Direction.N).State;
        BattleState knelt = BattleRules.ChangePosture(turned, Id("P1"), Posture.Kneeling).State;
        Assert.Equal((At(1, 3), Direction.N, Posture.Kneeling), (Own(knelt, "P1").Position, Own(knelt, "P1").Orientation, Own(knelt, "P1").Posture));
        Assert.Equal("Declared", Bases(knelt, Side.Hostile, "P1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Atomicité de la rotation de tir (complément)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un Hostile déclaré connu du Joueur pivote puis tire : sa déclaration expire (rotation effective) et le tir le révèle.
    /// La restitution au Joueur de la phase Hostile (tirs, état rendu) ne montre aucune disparition intermédiaire : avant,
    /// H1 est connu (déclaration) ; après, il l'est (tir) ; le compte rendu du tir le nomme. Jumeau sans rotation : la
    /// déclaration est maintenue.
    /// </summary>
    [Fact]
    public void Atomicity_AKnownHostileWhoTurnsAndShoots_NeverDisappearsFromWhatThePlayerIsGiven()
    {
        BattleState state = Scripted(LongDuel(hostileFacing: Direction.E, hostileTu: 42, hostileKnowsPlayer: true), 100);
        Assert.Equal("Declared", Bases(state, Side.Player, "H1"));
        BattleProgress progress = End(state);
        Assert.Equal("1:H1>P1-", Reports(progress));
        Assert.Contains("H1", progress.Shots[0].Message, StringComparison.Ordinal);
        Assert.Equal("Shot", Bases(progress.State, Side.Player, "H1"));
        // Demi-tour minimal : trois huitièmes horaires (E → SE → S → SO) placent P1, plein ouest, sur la limite du champ.
        Assert.Equal(Direction.SW, Own(progress.State, "H1").Orientation);
        Assert.Equal(42 - 24 - 3, Own(progress.State, "H1").Resources!.Tu);

        BattleProgress still = End(Scripted(LongDuel(hostileKnowsPlayer: true), 100));
        Assert.Equal("Declared,Shot", Bases(still.State, Side.Player, "H1"));
    }

    /// <summary>
    /// Côté Joueur : P1, déclaré connu du camp Hostile, pivote pour tirer sur H1 (connu du Joueur par déclaration seulement)
    /// : le compte rendu de l'ordre ne restitue ni apparition ni disparition ; H1 reste connu du Joueur ; le camp Hostile
    /// connaît P1 par le tir, sa déclaration ayant expiré à la rotation.
    /// </summary>
    [Fact]
    public void Atomicity_APlayerShotWithRotation_RestitutesNoArtificialChange()
    {
        BattleState state = Scripted(LongDuel(hostileTu: 0, hostileKnowsPlayer: true, playerFacing: Direction.N), 100);
        ShotResult shot = Shoot(state);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal(1, shot.Preview.Plan!.RotationEighths);
        Assert.Empty(shot.Sighted);
        Assert.Empty(shot.Disappeared);
        Assert.Empty(shot.Encountered);
        Assert.Equal("Declared", Bases(shot.State, Side.Player, "H1"));
        Assert.Equal("Shot", Bases(shot.State, Side.Hostile, "P1"));
    }
}
