using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la mémoire de phase (<c>MEC-0008</c>, M8-C16, M8-I06, critères « T1b » de la
/// section 17 ; RA-C1, RA-C2, IC-08-A) : acquisition, maintien, état mémorisé, ciblage, expiration, mort, exclusions,
/// symétrie des camps, marche (M7-C08), scénarios hors combat, et non-fuite par batailles jumelles. Les états contraires aux
/// règles des tests jumeaux (unité mémorisée déplacée ou morte à l'insu du camp) sont fabriqués par <see cref="Alter"/>.
/// Terrain : carte ouverte de 30 × 12 cases, vue de 12 cases, champ de 90° ; Hostiles sans TU sauf mention.
/// </summary>
public class CombatPhaseMemoryAcceptanceTests
{
    private static BattleUnitSetup Far(string id = "H9") => Fighter(id, Side.Hostile, 28, 11, Direction.E, tu: 0);

    private static BattleProgress End(BattleState state)
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(state);
        Assert.True(progress.Accepted, progress.Message);
        return progress;
    }

    private static BattleState Turn(BattleState state, string id, Direction orientation)
    {
        UnitActionResult result = BattleRules.Rotate(state, Id(id), orientation);
        Assert.True(result.Accepted, result.Message);
        return result.State;
    }

    private static KnownUnit Seen(BattleState state, Side observer, string id) =>
        state.ViewOf(observer).Units.Single(unit => unit.Id == Id(id));

    /// <summary>État décrit d'une unité connue : condition, case, orientation, posture et volume.</summary>
    private static string Shown(KnownUnit unit) =>
        $"{unit.Condition} {unit.Position} {unit.Orientation} {unit.Posture} {unit.WidthMm}x{unit.DepthMm}x{unit.HeightMm}@{unit.ForwardOffsetMm}";

    private static string Reports(IEnumerable<ShotReport> shots) =>
        string.Join(" ; ", shots.Select(shot => $"{shot.Turn}:{shot.Shooter}>{shot.Target}{(shot.Hit ? "!" : "-")}"));

    /// <summary>
    /// Change l'état réel d'une unité hors des règles, puis recalcule la perception physique : outil des tests jumeaux
    /// (section 17 : « modifié par le test hors des règles »).
    /// </summary>
    private static BattleState Alter(BattleState state, string id, Func<BattleUnit, BattleUnit> change)
    {
        var units = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == Id(id) ? change(unit) : unit));
        return state.WithKnowledge(units, state.Obstructions, Perception.Compute(state.Map, units));
    }

    private static BattleUnit In(BattleUnit unit, Posture posture) => unit with { Posture = posture, Body = Infantry.ShapeOf(posture).Body };

    /// <summary>P1 en (2,5) face à l'est voit H1 en (8,5), à 6 cases, face à l'ouest ; H9 au loin, inconnu.</summary>
    private static BattleState Facing(Direction playerFacing = Direction.E, params BattleUnitSetup[] extra) =>
        Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 2, 5, playerFacing),
            Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 0),
            Far(),
            .. extra,
        ]);

    /// <summary>
    /// Guetteur : P2 en (10,5) voit H1 en (15,5), puis se tourne vers le nord ; P1 en (1,5), à 14 cases de H1, ne l'a jamais
    /// vu et ne peut pas le voir. H1 n'est plus connu que par la mémoire. <paramref name="wall"/> : bloc plein en (8,5), entre
    /// P1 et H1.
    /// </summary>
    private static BattleState Scouted(bool look = true, bool wall = false, Direction shooterFacing = Direction.E, int hitPoints = 30, int tu = 60)
    {
        var map = new TacticalMapBuilder(30, 12, 1500m);
        if (wall)
        {
            map.Block(At(8, 5));
        }

        BattleState state = Start(map.Build(),
        [
            Fighter("P1", Side.Player, 1, 5, shooterFacing, tu: tu),
            Fighter("P2", Side.Player, 10, 5, look ? Direction.E : Direction.N),
            Fighter("H1", Side.Hostile, 15, 5, Direction.W, hitPoints: hitPoints, tu: 0),
            Far(),
        ]);
        Assert.Equal(look ? "Sight" : null, Bases(state, Side.Player, "H1"));
        return look ? Turn(state, "P2", Direction.N) : state;
    }

    // ------------------------------------------------------------------------------------------------
    // Acquisition, maintien, état mémorisé
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Vue puis perdue de vue par une rotation (vers le nord), une marche (vers l'ouest, qui tourne le dos) ou un changement
    /// de posture (couché derrière un bloc de 1 000 mm : la ligne de l'œil, 350 mm, vers le sommet de H1 n'est qu'à 712 mm au
    /// bord du bloc) : H1 reste connu par la seule mémoire, dans l'état vu, sans ressources ni données de combat, et n'est pas
    /// restitué comme disparu.
    /// </summary>
    [Theory]
    [InlineData("rotation")]
    [InlineData("marche")]
    [InlineData("posture")]
    public void AnEnemyLostFromSight_StaysKnownByMemoryAlone(string how)
    {
        BattleState state = how == "posture"
            ? Start(new TacticalMapBuilder(30, 12, 1500m).Block(At(3, 5), 1000).Build(),
                [Fighter("P1", Side.Player, 2, 5, Direction.E), Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 0), Far()])
            : Facing();
        Assert.Equal("Sight", Bases(state, Side.Player, "H1"));
        string seen = Shown(Seen(state, Side.Player, "H1"));
        Assert.False(Seen(state, Side.Player, "H1").KnownFromMemoryOnly);

        BattleState after;
        string message;
        if (how == "marche")
        {
            WalkResult walk = ObservationKit.Walk(state, "P1", At(0, 5));
            Assert.True(walk.Accepted, walk.Message);
            (after, message) = (walk.State, walk.Message);
        }
        else
        {
            UnitActionResult action = how == "rotation"
                ? BattleRules.Rotate(state, Id("P1"), Direction.N)
                : BattleRules.ChangePosture(state, Id("P1"), Posture.Prone);
            Assert.True(action.Accepted, action.Message);
            Assert.Empty(action.Disappeared);
            (after, message) = (action.State, action.Message);
        }

        Assert.Equal("Memory", Bases(after, Side.Player, "H1"));
        KnownUnit remembered = Seen(after, Side.Player, "H1");
        Assert.True(remembered.KnownFromMemoryOnly);
        Assert.Equal(seen, Shown(remembered));
        Assert.Null(remembered.Resources);
        Assert.Null(remembered.Combat);
        Assert.Null(remembered.Profile);
        // Mandat LOT-1W-T1b-R1, T1B-02-B : la perte de vue est dite, une fois ; elle ne l'était pas dans T1b.
        Assert.EndsWith($"{(how == "marche" ? "Pas 1 : " : string.Empty)}H1 perdu de vue — mémorisé.", message, StringComparison.Ordinal);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(message, "H1"));
        Assert.Null(Bases(after, Side.Player, "H9"));
    }

    /// <summary>
    /// Acquisition « à un instant quelconque de la phase » : H1, inconnu au début de la phase, est vu après une rotation puis
    /// perdu par une autre : il est mémorisé.
    /// </summary>
    [Fact]
    public void AnEnemySeenAtAnyMomentOfThePhase_IsRemembered()
    {
        BattleState state = Facing(Direction.N);
        Assert.Null(Bases(state, Side.Player, "H1"));
        BattleState seen = Turn(state, "P1", Direction.E);
        Assert.Equal("Sight", Bases(seen, Side.Player, "H1"));
        Assert.Equal("Memory", Bases(Turn(seen, "P1", Direction.S), Side.Player, "H1"));
    }

    /// <summary>
    /// La mémoire est indépendante des autres sources (M7-C09) : H1 déclaré et vu, puis perdu de vue, est connu par
    /// déclaration et par mémoire ; à la clôture, seule la mémoire disparaît.
    /// </summary>
    [Fact]
    public void Memory_IsIndependentFromTheOtherSources()
    {
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 2, 5, Direction.E), Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 0)],
            Declare(Side.Player, "H1"));
        Assert.Equal("Declared,Sight", Bases(state, Side.Player, "H1"));
        BattleState lost = Turn(state, "P1", Direction.N);
        Assert.Equal("Declared,Memory", Bases(lost, Side.Player, "H1"));
        Assert.False(Seen(lost, Side.Player, "H1").KnownFromMemoryOnly);
        Assert.Equal("Declared", Bases(End(lost).State, Side.Player, "H1"));
    }

    /// <summary>
    /// Aucun suivi (M8-I06) et mise à jour par une nouvelle vue : H1, mémorisé debout face à l'ouest, est mis à genou face au
    /// sud hors des règles ; la mémoire garde l'ancien état ; P1 le revoit : état réel ; P1 le perd : nouvel état mémorisé.
    /// </summary>
    [Fact]
    public void Memory_KeepsTheLastSeenState_AndANewSightUpdatesIt()
    {
        BattleState lost = Turn(Facing(), "P1", Direction.N);
        string first = Shown(Seen(lost, Side.Player, "H1"));
        BattleState changed = Alter(lost, "H1", unit => In(unit, Posture.Kneeling) with { Orientation = Direction.S });
        Assert.Equal("Memory", Bases(changed, Side.Player, "H1"));
        Assert.Equal(first, Shown(Seen(changed, Side.Player, "H1")));

        BattleState again = Turn(changed, "P1", Direction.E);
        Assert.Equal("Sight", Bases(again, Side.Player, "H1"));
        BattleState lostAgain = Turn(again, "P1", Direction.N);
        KnownUnit remembered = Seen(lostAgain, Side.Player, "H1");
        Assert.True(remembered.KnownFromMemoryOnly);
        Assert.Equal((Posture.Kneeling, Direction.S, 1200), (remembered.Posture, remembered.Orientation, remembered.HeightMm));
    }

    // ------------------------------------------------------------------------------------------------
    // Ciblage (RA-C2)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Tir permis sur une unité connue par la seule mémoire : P1, à 14 cases, visé 75 − 3 × 4 = 63 % ; aperçu et résolution
    /// égaux ; coût, cartouche et blessure ordinaires ; la cible, vivante, reste mémorisée. Jumeau : jamais vue, elle reçoit
    /// la réponse d'une unité inexistante.
    /// </summary>
    [Fact]
    public void ARememberedEnemy_CanBeShot()
    {
        BattleState state = Scouted();
        Assert.Equal("Memory", Bases(state, Side.Player, "H1"));
        ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal((196L, 18, 63, 24), (preview.Plan!.DistanceSquaredCells, preview.Plan.ExposedPoints, preview.Plan.Chance, preview.Plan.TotalTu));

        ShotResult hit = BattleRules.OrderShot(Scripted(state, 63, 100), Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(hit.Accepted && hit.Hit, hit.Message);
        Assert.Equal((36, 9), (Own(hit.State, "P1").Resources!.Tu, Own(hit.State, "P1").Combat!.LoadedRounds));
        Assert.Equal(18, Own(hit.State, "H1").Combat!.HitPoints);
        Assert.Equal("Memory", Bases(hit.State, Side.Player, "H1"));
        Assert.Empty(hit.Disappeared);
        Assert.False(BattleRules.OrderShot(Scripted(state, 64), Id("P1"), Id("H1"), FireMode.Aimed).Hit);

        AssertAnsweredAsNonexistent(Scouted(look: false));
    }

    /// <summary>
    /// Rotation de tir vers une cible mémorisée : P1, face au nord, pivote d'un huitième (le nord-est a l'est à la limite de
    /// son champ), calculé sur l'état mémorisé.
    /// </summary>
    [Fact]
    public void AShotAtARememberedEnemy_IncludesTheNeededRotation()
    {
        ShotResult shot = BattleRules.OrderShot(Scripted(Scouted(shooterFacing: Direction.N), 100), Id("P1"), Id("H1"), FireMode.Snap);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal((1, Direction.NE), (shot.Preview.Plan!.RotationEighths, shot.Preview.Plan.FinalOrientation));
        Assert.Equal(Direction.NE, Own(shot.State, "P1").Orientation);
        Assert.Equal(60 - 15 - 1, Own(shot.State, "P1").Resources!.Tu);
    }

    /// <summary>
    /// Sans ligne de tir dégagée (bloc plein entre P1 et H1), refus sans coût, état rendu inchangé, et même réponse que si H1
    /// était encore vu par le guetteur. Sans assez de TU (10), même absence de coût.
    /// </summary>
    [Fact]
    public void AShotAtARememberedEnemy_IsRefusedWithoutCost()
    {
        BattleState state = Scouted(wall: true);
        BattleState watched = Turn(state, "P2", Direction.E);
        Assert.Equal(("Memory", "Sight"), (Bases(state, Side.Player, "H1"), Bases(watched, Side.Player, "H1")));
        foreach (FireMode mode in Enum.GetValues<FireMode>())
        {
            ShotResult refused = BattleRules.OrderShot(Scripted(state), Id("P1"), Id("H1"), mode);
            Assert.Equal(ShotRefusal.NoLineOfFire, refused.ShotRefusal);
            Assert.Same(refused.State, BattleRules.OrderShot(refused.State, Id("P1"), Id("H1"), mode).State);
            Assert.Equal(Views(state), Views(refused.State));
            Assert.Equal(0, Draws(refused.State));
            Assert.Equal(BattleRules.OrderShot(watched, Id("P1"), Id("H1"), mode).Message, refused.Message);
        }

        BattleState poor = Scouted(tu: 10);
        ShotResult shot = BattleRules.OrderShot(poor, Id("P1"), Id("H1"), FireMode.Snap);
        Assert.Equal(ShotRefusal.InsufficientTu, shot.ShotRefusal);
        Assert.Same(poor, shot.State);
    }

    private static void AssertAnsweredAsNonexistent(BattleState state)
    {
        Assert.Null(Bases(state, Side.Player, "H1"));
        ShotResult hidden = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        ShotResult missing = BattleRules.OrderShot(state, Id("P1"), Id("X1"), FireMode.Aimed);
        Assert.Equal(ShotRefusal.UnknownTarget, hidden.ShotRefusal);
        Assert.Same(state, hidden.State);
        Assert.Null(hidden.Preview.Plan);
        Assert.Equal(missing.Message.Replace("X1", "H1", StringComparison.Ordinal), hidden.Message);
    }

    // ------------------------------------------------------------------------------------------------
    // Fin : clôture de la phase, mort
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Expiration à la clôture de la phase du camp, et d'elle seule : H1, mémorisé, redevient inconnu, sans trace, et n'est
    /// plus ciblable ; toutes les autres connaissances des trois camps (vue de H3 et du civil par P2, déclaration de H9, vues
    /// des Hostiles et du civil) sont identiques avant et après, faute de réévaluation générale. Au tour 2, H3, toujours vu à
    /// l'ouverture de la phase, est de nouveau mémorisé quand P2 se détourne.
    /// </summary>
    [Fact]
    public void Memory_ExpiresWhenItsPhaseCloses_AndNothingElseChanges()
    {
        BattleState state = Turn(
            Start(Open(30, 12),
            [
                Fighter("P1", Side.Player, 2, 5, Direction.E),
                Fighter("P2", Side.Player, 2, 1, Direction.N),
                Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 0),
                Fighter("H3", Side.Hostile, 2, 0, Direction.S, tu: 0),
                Civil("N1", 3, 0, Direction.S),
                Far(),
            ], Declare(Side.Player, "H9")),
            "P1", Direction.S);
        string[] before = [.. Enum.GetValues<Side>().Select(side => ObservationKit.Known(state, side))];
        Assert.Contains("H1[Memory]", before[(int)Side.Player], StringComparison.Ordinal);
        Assert.Contains("H9[Declared]", before[(int)Side.Player], StringComparison.Ordinal);

        BattleProgress progress = End(state);
        Assert.Empty(progress.Shots);
        string[] after = [.. Enum.GetValues<Side>().Select(side => ObservationKit.Known(progress.State, side))];
        before[(int)Side.Player] = before[(int)Side.Player].Replace("H1[Memory] ", string.Empty, StringComparison.Ordinal);
        Assert.Equal(before, after);
        AssertAnsweredAsNonexistent(progress.State);

        Assert.Contains(KnowledgeBasis.Sight, Seen(progress.State, Side.Player, "H3").Bases);
        BattleState turned = Turn(progress.State, "P2", Direction.S);
        Assert.Contains(KnowledgeBasis.Memory, Seen(turned, Side.Player, "H3").Bases);
    }

    /// <summary>
    /// Mort observée par le résultat du tir du camp : H1, connu par la seule mémoire, est tué par P1 ; la mémoire prend fin,
    /// son corps, que personne ne voit, n'est plus connu et est restitué comme disparu.
    /// </summary>
    [Fact]
    public void Memory_EndsWhenTheSideKillsTheUnit()
    {
        ShotResult shot = BattleRules.OrderShot(Scripted(Scouted(hitPoints: 6), 1, 50), Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(shot.TargetKilled, shot.Message);
        Assert.Equal(["H1"], shot.Disappeared.Select(id => id.Value));
        Assert.Null(Bases(shot.State, Side.Player, "H1"));
    }

    /// <summary>
    /// Les corps ne sont pas mémorisés : H1, tué sous les yeux de P1, est connu par la vue ; P1 se détourne : le corps n'est
    /// plus connu, bien que H1 vivant ait été vu dans la même phase.
    /// </summary>
    [Fact]
    public void ABody_IsNeverRemembered()
    {
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 2, 5, Direction.E), Fighter("H1", Side.Hostile, 8, 5, Direction.W, hitPoints: 6, tu: 0), Far()]);
        ShotResult shot = BattleRules.OrderShot(Scripted(state, 1, 50), Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(shot.TargetKilled, shot.Message);
        Assert.Equal("Sight", Bases(shot.State, Side.Player, "H1"));
        Assert.Null(Bases(Turn(shot.State, "P1", Direction.N), Side.Player, "H1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Exclusions : Neutres, phase d'un autre camp, scénarios hors combat
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Les Neutres ne relèvent pas de la mémoire : un civil vu puis perdu de vue disparaît (S12). Un camp Neutre ne mémorise
    /// rien non plus : pendant sa phase, un civil qui se détourne (hors des règles) oublie P1 et H1.
    /// </summary>
    [Fact]
    public void Neutrals_AreNotRemembered_AndDoNotRemember()
    {
        BattleState state = Facing(Direction.E, Civil("N1", 6, 6, Direction.W));
        Assert.Equal("Sight", Bases(state, Side.Player, "N1"));
        Assert.Equal("Sight", Bases(state, Side.Neutral, "P1"));
        BattleState lost = Turn(state, "P1", Direction.N);
        Assert.Null(Bases(lost, Side.Player, "N1"));
        Assert.Equal("Memory", Bases(lost, Side.Player, "H1"));

        BattleState neutralPhase = state.With(state.Units, 1, Side.Neutral, state.Status, null);
        BattleState away = Alter(neutralPhase, "N1", unit => unit with { Orientation = Direction.S });
        Assert.Null(Bases(away, Side.Neutral, "P1"));
        Assert.Null(Bases(away, Side.Neutral, "H1"));
    }

    /// <summary>
    /// Une unité vue pendant la phase d'un autre camp n'est pas mémorisée. P1, en (6,4), dans le champ de H1 (8,5) face à
    /// l'ouest, va en (8,1), au nord de H1 : dès qu'il sort du champ, le camp Hostile ne le connaît plus, et H1, qui a 39 TU,
    /// ne tire pas pendant sa phase. Jumeau : P1 reste en vue, H1 tire.
    /// </summary>
    [Fact]
    public void AUnitSeenDuringAnotherSidesPhase_IsNotRemembered_ByTheHostiles()
    {
        BattleState state = Start(Open(30, 12), [Fighter("P1", Side.Player, 6, 4, Direction.E, loaded: 0), Fighter("H1", Side.Hostile, 8, 5, Direction.W, dexterity: 2, tu: 39)]);
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        Assert.Equal("1:H1>P1-", Reports(End(Scripted(state, 100)).Shots));

        WalkResult walk = ObservationKit.Walk(state, "P1", At(8, 1));
        Assert.Equal(At(8, 1), Own(walk.State, "P1").Position);
        Assert.Null(Bases(walk.State, Side.Hostile, "P1"));
        Assert.Empty(End(Scripted(walk.State)).Shots);
    }

    /// <summary>
    /// Même exclusion pour le Joueur : P1, seul à voir H1 et H2, est tué par H1 pendant la phase Hostile. Au tour 2, le Joueur
    /// ne connaît H1 que par son tir, et ne connaît plus H2, vu pendant la phase Joueur close et pendant la phase Hostile.
    /// </summary>
    [Fact]
    public void AUnitSeenDuringAnotherSidesPhase_IsNotRemembered_ByThePlayer()
    {
        BattleState state = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.E, hitPoints: 6),
            Fighter("P2", Side.Player, 28, 11, Direction.E),
            Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 39),
            Fighter("H2", Side.Hostile, 8, 7, Direction.E, tu: 0),
        ]);
        Assert.Equal("Sight", Bases(state, Side.Player, "H2"));
        BattleProgress progress = End(Scripted(state, 1, 50));
        Assert.True(Assert.Single(progress.Shots).Killed);
        Assert.Equal((2, "Shot"), (progress.State.Turn, Bases(progress.State, Side.Player, "H1")));
        Assert.Null(Bases(progress.State, Side.Player, "H2"));
    }

    /// <summary>
    /// Hors d'un scénario de combat (M8-I01, S12) : H1 vu puis perdu de vue disparaît sans trace, est restitué comme disparu,
    /// et le revoir interrompt de nouveau la marche.
    /// </summary>
    [Fact]
    public void OutsideACombatScenario_NothingIsRemembered()
    {
        UnitProfile infantry = ObservationScenario.Infantry;
        BattleState state = ObservationKit.Start(Open(30, 12),
        [
            ObservationKit.Member("P1", Side.Player, 2, 5, Direction.E, infantry),
            ObservationKit.Member("H1", Side.Hostile, 8, 5, Direction.W, infantry),
        ]);
        Assert.False(state.IsCombat);
        Assert.Equal("Sight", Bases(state, Side.Player, "H1"));
        UnitActionResult turned = BattleRules.Rotate(state, Id("P1"), Direction.N);
        Assert.Null(Bases(turned.State, Side.Player, "H1"));
        Assert.Equal(["H1"], turned.Disappeared.Select(id => id.Value));
        WalkResult walk = ObservationKit.Walk(turned.State, "P1", At(5, 5));
        Assert.Equal(["H1"], walk.Interruption!.Enemies.Select(id => id.Value));
    }

    // ------------------------------------------------------------------------------------------------
    // Symétrie : le camp Hostile
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Mémoire du camp Hostile, par la seule surface publique. H1 (10,5) voit P1 (2,5) à l'ouverture de sa phase, puis se
    /// tourne vers P2 (13,5), déclaré, plus proche (92 % contre 67 %), et tire : il ne voit plus P1. H2 (2,19), à 14 cases de
    /// P1, trop loin pour le voir, joue ensuite : P1, mémorisé, lui donne 55 %, contre 44 % pour P2 à √317 cases ; il tire sur
    /// P1. Au tour 2, la mémoire a expiré avec la phase Hostile. Jumeau : H1, d'abord face au nord, n'a jamais vu P1 ; H2 tire
    /// sur P2.
    /// </summary>
    [Theory]
    [InlineData(Direction.W, "1:H1>P2- ; 1:H2>P1-")]
    [InlineData(Direction.N, "1:H1>P2- ; 1:H2>P2-")]
    public void TheHostileSide_RemembersInItsOwnPhase(Direction firstFacing, string expected)
    {
        Assert.Equal(55, ChanceOracle.Experimental(2, 3, FireMode.Aimed, 196, 18));
        Assert.Equal(44, ChanceOracle.Experimental(2, 3, FireMode.Aimed, 317, 18)); // 67 − 3 × (√317 − 10) = 43,59.
        BattleState state = Start(Open(30, 25),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.W),
            Fighter("P2", Side.Player, 13, 5, Direction.E),
            Fighter("H1", Side.Hostile, 10, 5, firstFacing, dexterity: 2, tu: 43),
            Fighter("H2", Side.Hostile, 2, 19, Direction.S, dexterity: 2, tu: 45),
        ], Declare(Side.Hostile, "P2"));
        Assert.Equal(firstFacing == Direction.W ? "Sight" : null, Bases(state, Side.Hostile, "P1"));
        BattleProgress progress = End(Scripted(state, 100, 100));
        Assert.Equal(expected, Reports(progress.Shots));
        Assert.Null(Bases(progress.State, Side.Hostile, "P1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Marche : M7-C08, zone
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// La première vue de H1 interrompt la marche de P1 vers l'est dès son premier pas ; revoir H1 mémorisé ne l'interrompt
    /// pas : les trois pas sont exécutés, H1 n'est pas restitué comme repéré. À la phase suivante, la mémoire ayant expiré, le
    /// revoir est une découverte.
    /// </summary>
    [Fact]
    public void SeeingARememberedEnemyAgain_DoesNotInterruptTheWalk()
    {
        WalkResult discovery = ObservationKit.Walk(Facing(Direction.N), "P1", At(5, 5));
        Assert.Single(discovery.Steps);
        Assert.Equal(["H1"], discovery.Interruption!.Enemies.Select(id => id.Value));

        BattleState lost = Turn(Facing(), "P1", Direction.N);
        WalkResult again = ObservationKit.Walk(lost, "P1", At(5, 5));
        Assert.Null(again.Interruption);
        Assert.Equal(3, again.Steps.Count);
        Assert.All(again.Steps, step => Assert.Empty(step.Sighted));
        Assert.Equal("Sight", Bases(again.State, Side.Player, "H1"));

        WalkResult next = ObservationKit.Walk(End(lost).State, "P1", At(5, 5));
        Assert.Single(next.Steps);
        Assert.Equal(["H1"], next.Interruption!.Enemies.Select(id => id.Value));
    }

    /// <summary>
    /// Une découverte interrompt toujours, et ne nomme que l'ennemi nouveau : P1 revoit H1 mémorisé au premier pas, puis
    /// découvre H3, d'abord hors de la portée de vue, plus loin sur son chemin.
    /// </summary>
    [Fact]
    public void AnotherEnemy_StillInterruptsTheWalk()
    {
        BattleState lost = Turn(Facing(Direction.E, Fighter("H3", Side.Hostile, 17, 5, Direction.E, tu: 0)), "P1", Direction.N);
        Assert.Null(Bases(lost, Side.Player, "H3"));
        WalkResult walk = ObservationKit.Walk(lost, "P1", At(7, 5));
        Assert.True(walk.Steps.Count > 1);
        Assert.Equal(["H3"], walk.Interruption!.Enemies.Select(id => id.Value));
    }

    /// <summary>
    /// La zone et l'aperçu de marche tiennent compte d'une unité mémorisée comme d'une unité vue : la case de H1 n'est pas
    /// une destination. Jumeau : H1 jamais vu, sa case est offerte (M6-C16).
    /// </summary>
    [Fact]
    public void TheZone_AvoidsARememberedEnemy()
    {
        BattleState seen = Facing();
        BattleState lost = Turn(seen, "P1", Direction.N);
        Assert.False(BattleRules.ComputeReachableZone(seen, Id("P1")).Contains(At(8, 5)));
        Assert.False(BattleRules.ComputeReachableZone(lost, Id("P1")).Contains(At(8, 5)));
        Assert.NotEqual(BattleCommandRefusal.None, BattleRules.PreviewWalk(lost, Id("P1"), At(8, 5)).Refusal);
        Assert.True(BattleRules.ComputeReachableZone(Facing(Direction.N), Id("P1")).Contains(At(8, 5)));
    }

    // ------------------------------------------------------------------------------------------------
    // Non-fuite : batailles jumelles (M8-I06)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Tout ce que le Joueur obtient du moteur dans cet état, sans rien apprendre de nouveau par la vue : sa vue complète,
    /// aperçus de tir et de marche, zones, comptes rendus de rotation, de posture et de tir, et fin de phase.
    /// </summary>
    private static string PlayerAnswers(BattleState state, bool fire = true)
    {
        var log = new List<string> { View(state, Side.Player) };
        foreach (string shooter in new[] { "P1", "P2" })
        {
            foreach (string target in new[] { "H1", "H9", "X1" })
            {
                foreach (FireMode mode in Enum.GetValues<FireMode>())
                {
                    log.Add(BattleRules.PreviewShot(state, Id(shooter), Id(target), mode).Message);
                }
            }

            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(shooter));
            log.Add($"{zone.Message} {string.Join(" ", zone.Cells)}");
            foreach (GridPosition cell in new[] { At(15, 5), At(14, 5), At(16, 6), At(10, 2), At(1, 7), At(27, 2) })
            {
                WalkPreview preview = zone.PreviewTo(cell);
                log.Add($"{shooter} {cell} {preview.Message} {string.Join(" ", preview.Route)}");
            }

            UnitActionResult turned = BattleRules.Rotate(state, Id(shooter), Direction.W);
            UnitActionResult knelt = BattleRules.ChangePosture(state, Id(shooter), Posture.Kneeling);
            WalkResult walk = BattleRules.OrderWalk(state, Id(shooter), At(shooter == "P1" ? 1 : 10, 3));
            log.Add($"{turned.Message} {View(turned.State, Side.Player)}");
            log.Add($"{knelt.Message} {View(knelt.State, Side.Player)}");
            log.Add($"{walk.Message} {View(walk.State, Side.Player)}");
        }

        if (fire)
        {
            foreach (int[] draws in new[] { new[] { 100 }, [1, 50] })
            {
                ShotResult shot = BattleRules.OrderShot(Scripted(state, draws), Id("P1"), Id("H1"), FireMode.Aimed);
                log.Add($"{shot.Accepted} {shot.Message} {View(shot.State, Side.Player)}");
            }
        }

        BattleProgress end = End(state);
        log.Add($"{end.Message} {string.Join(" ", end.EventsVisibleTo(Side.Player).Select(item => item.Message))} {View(end.State, Side.Player)}");
        return string.Join("\n", log);
    }

    private static string View(BattleState state, Side side) =>
        string.Join(" ; ", state.ViewOf(side).Units.Select(unit =>
            $"{Describe(unit)} {unit.Side} {Shown(unit)} [{string.Join(",", unit.Bases)}]"));

    /// <summary>
    /// H1, mémorisé en (15,5) debout face à l'ouest, change réellement d'état à l'insu du Joueur : autre case, orientation,
    /// posture, ou mort (non observée, IC-08-A). Mêmes vues, aperçus, zones, comptes rendus et fin de phase que le jumeau
    /// inchangé. Pour le mort, la réponse à un tir est laissée ouverte par M8-C16 : seul l'aperçu est comparé.
    /// </summary>
    [Theory]
    [InlineData("case")]
    [InlineData("orientation")]
    [InlineData("posture")]
    [InlineData("mort")]
    public void Twins_TheRealStateOfARememberedEnemy_IsNeverTold(string change)
    {
        BattleState state = Scouted();
        BattleState twin = Alter(state, "H1", unit => change switch
        {
            "case" => unit with { Position = At(27, 1) },
            "orientation" => unit with { Orientation = Direction.S },
            "posture" => In(unit, Posture.Prone),
            _ => unit with { Condition = UnitCondition.Dead },
        });
        Assert.Equal("Memory", Bases(twin, Side.Player, "H1"));
        Assert.NotEqual(Describe(Own(state, "H1")), Describe(Own(twin, "H1")));
        bool fire = change != "mort";
        Assert.Equal(PlayerAnswers(state, fire), PlayerAnswers(twin, fire));
    }

    /// <summary>
    /// Un ennemi jamais vu ne transparaît pas, qu'un autre soit mémorisé ou non : H9 ailleurs, dans une autre posture ; et,
    /// après expiration, H1 lui-même.
    /// </summary>
    [Fact]
    public void Twins_AnUnseenOrForgottenEnemy_IsNeverTold()
    {
        BattleState state = Scouted();
        BattleState twin = Alter(state, "H9", unit => In(unit, Posture.Kneeling) with { Position = At(26, 2) });
        Assert.Equal(PlayerAnswers(state), PlayerAnswers(twin));

        BattleState expired = End(state).State;
        BattleState moved = Alter(expired, "H1", unit => unit with { Position = At(27, 1) });
        Assert.Null(Bases(expired, Side.Player, "H1"));
        Assert.Equal(PlayerAnswers(expired), PlayerAnswers(moved));
    }

    /// <summary>
    /// Décisions de l'IA (M8-C12, M8-I06) : phase Hostile ouverte, H1 (10,5) a vu P1 (2,5) puis s'est détourné ; H2 (16,5), à
    /// 14 cases, tire sur l'état mémorisé. Que P1 ait réellement changé de case, de posture ou d'orientation à l'insu des
    /// Hostiles ne change ni leur vue, ni leur tir. Sans mémoire, aucun tir.
    /// </summary>
    [Theory]
    [InlineData("case")]
    [InlineData("posture")]
    [InlineData("orientation")]
    public void Twins_TheHostileController_OnlyUsesTheRememberedState(string change)
    {
        BattleState start = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.W),
            Fighter("H1", Side.Hostile, 10, 5, Direction.W, tu: 0),
            Fighter("H2", Side.Hostile, 16, 5, Direction.W, tu: 39),
        ]);
        static BattleUnit Away(BattleUnit unit) => unit with { Orientation = Direction.N };
        BattleState state = Alter(start.With(start.Units, 1, Side.Hostile, start.Status, null), "H1", Away);
        Assert.Equal("Memory", Bases(state, Side.Hostile, "P1"));
        BattleState twin = Alter(state, "P1", unit => change switch
        {
            "case" => unit with { Position = At(2, 10) },
            "posture" => In(unit, Posture.Prone),
            _ => unit with { Orientation = Direction.S },
        });

        (string shots, string view) = Play(state);
        Assert.Equal("1:H2>P1!", shots);
        Assert.Equal((shots, view), Play(twin));

        // Vu pendant la phase Joueur seulement, P1 n'est pas mémorisé : H2 n'a aucune cible.
        BattleState never = Alter(start, "H1", Away);
        Assert.Null(Bases(never, Side.Hostile, "P1"));
        Assert.Equal(string.Empty, Play(never.With(never.Units, 1, Side.Hostile, never.Status, null)).Shots);

        static (string Shots, string View) Play(BattleState state)
        {
            var reports = new List<ShotReport>();
            BattleState after = HostileController.Act(Scripted(state, 63, 50), 1, reports);
            return (Reports(reports), View(after, Side.Hostile));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Déterminisme
    // ------------------------------------------------------------------------------------------------

    /// <summary>Même graine, mêmes ordres, mémoire comprise : mêmes comptes rendus et mêmes vues (M8-I03).</summary>
    [Fact]
    public void ABattleWithMemory_IsReplayedIdentically()
    {
        static string Play()
        {
            var log = new List<string>();
            BattleState state = Scouted();
            for (int turn = 0; turn < 2; turn++)
            {
                ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Snap);
                state = Turn(Turn(shot.State, "P2", Direction.E), "P2", Direction.N);
                log.Add($"{shot.Message} {Views(state)}");
                state = End(state).State;
                log.Add(Views(state));
            }

            return string.Join("\n", log);
        }

        Assert.Equal(Play(), Play());
    }
}
