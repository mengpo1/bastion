using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.LeanCollisionKit;
using Corps = Bastion.Simulation.Tests.Battle.LeanCollisionOracle;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Connaissance de l'état de penché (LOT-1W-P-1, critère P1-A09 ; <c>MEC-0010</c>, C5, M10-I05, M10-C09 annotée ;
/// <c>MEC-0008</c>, M8-C16 ; <c>MEC-0006</c>, M6-C16) : batailles jumelles qui ne diffèrent que par le penché d'une unité
/// inconnue ; non-divulgation du profil ; état mémorisé, jamais l'état réel ultérieur. Les états contraires aux règles
/// (unité mémorisée qui change à l'insu du camp) sont fabriqués par <see cref="LeanCollisionKit.Alter"/>.
/// </summary>
public class LeanKnowledgeAcceptanceTests
{
    private static BattleState Turn(BattleState state, string id, Direction orientation) => RiposteKit.Turn(state, id, orientation).State;

    private static BattleUnit Neutral(BattleUnit unit) => unit with { Lean = Lean.None };

    // ------------------------------------------------------------------------------------------------
    // Jumeaux : penché d'une unité inconnue
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Tout ce que le Joueur obtient du moteur sans rien découvrir : vue, sélection, zones et tous leurs chemins, aperçus et refus
    /// de tir, rotations, postures, marches, commandes adressées à l'unité cachée, fin de phase.
    /// </summary>
    private static string PlayerAnswers(BattleState state)
    {
        var log = new List<string> { View(state, Side.Player) };
        foreach (string id in new[] { "P1", "P2", "H1", "X1" })
        {
            log.Add(BattleRules.CheckSelection(state, Id(id)).Message);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id(id));
            log.Add($"{zone.Message} {string.Join(" ", zone.Cells.Select(cell => $"{cell}:{string.Join("", zone.PathTo(cell)!.Steps)}/{zone.PreviewTo(cell).Message}"))}");
            log.AddRange(new[] { Direction.S, Direction.N, Direction.W }.Select(orientation => Act(BattleRules.Rotate(state, Id(id), orientation))));
            log.AddRange(new[] { Posture.Kneeling, Posture.Prone }.Select(posture => Act(BattleRules.ChangePosture(state, Id(id), posture))));
            WalkResult walk = BattleRules.OrderWalk(state, Id(id), At(2, 7));
            log.Add($"{walk.Refusal} {walk.Message} {View(walk.State, Side.Player)}");
            ReloadResult reload = BattleRules.OrderReload(state, Id(id));
            log.Add($"{reload.Refusal} {reload.Message}");
        }

        foreach (string target in new[] { "H1", "H9", "X1" })
        {
            foreach (FireMode mode in Enum.GetValues<FireMode>())
            {
                log.Add(BattleRules.PreviewShot(state, Id("P1"), Id(target), mode).Message);
                ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id(target), mode);
                Assert.Same(state, shot.State);
                log.Add($"{shot.ShotRefusal} {shot.Message}");
            }
        }

        BattleProgress end = RiposteKit.End(state);
        log.Add($"{end.Message} {string.Join(" ", end.EventsVisibleTo(Side.Player).Select(item => item.Message))} {View(end.State, Side.Player)}");
        return string.Join("\n", log);

        static string Act(UnitActionResult result) => $"{result.Refusal} {result.Message} {View(result.State, Side.Player)}";
    }

    /// <summary>
    /// Camp Joueur : H1, dans le dos des deux soldats, inconnu, est neutre, penché à gauche ou à droite, debout ou à genou. Toutes
    /// les réponses au Joueur sont identiques ; celles qui nomment H1 sont celles d'une unité inexistante.
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing)]
    [InlineData(Posture.Kneeling)]
    public void Twins_TheLeanOfAnUnknownHostile_ChangesNoAnswerToThePlayer(Posture posture)
    {
        BattleState Battle(Lean lean, Direction facing) => Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 5, 5, Direction.W, loaded: 5),
            Fighter("P2", Side.Player, 5, 8, Direction.W, Posture.Kneeling),
            Leaner("H1", Side.Hostile, 9, 5, facing, lean, posture),
            Remote(),
        ]);
        foreach (Direction facing in new[] { Direction.W, Direction.NE })
        {
            BattleState neutral = Battle(Lean.None, facing);
            Assert.Null(Bases(neutral, Side.Player, "H1"));
            string expected = PlayerAnswers(neutral);
            Assert.Contains("H1", expected, StringComparison.Ordinal);
            foreach (Lean lean in Sides)
            {
                BattleState twin = Battle(lean, facing);
                Assert.Equal(expected, PlayerAnswers(twin));
                ShotResult hidden = BattleRules.OrderShot(twin, Id("P1"), Id("H1"), FireMode.Snap);
                Assert.Equal(ShotRefusal.UnknownTarget, hidden.ShotRefusal);
                Assert.Null(hidden.Preview.Plan);
                Assert.Equal(
                    BattleRules.OrderShot(twin, Id("P1"), Id("X1"), FireMode.Snap).Message.Replace("X1", "H1", StringComparison.Ordinal), hidden.Message);
                Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.Rotate(twin, Id("H1"), Direction.S).Refusal);
                Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.OrderWalk(twin, Id("H1"), At(9, 6)).Refusal);
            }
        }
    }

    /// <summary>
    /// Une unité cachée penchée qui bloquera la marche ne transparaît pas avant : zone, tous les chemins et aperçus de P1 (carré de
    /// 1 502 mm sans vue) sont ceux du jumeau neutre ; l'exécution seule la révèle, par obstruction (M6-C12), penché compris.
    /// </summary>
    [Fact]
    public void Twins_AHiddenLeaningBlocker_IsRevealedOnlyByTheRefusedStep()
    {
        BattleState Battle(Lean lean) => Start(Open(30, 12),
            [Fighter("P1", Side.Player, 3, 6, Direction.E, tu: 12, profile: Bulky(1502, 1502)), Leaner("H1", Side.Hostile, 5, 5, Direction.E, lean, profile: Blind(Rifleman)), Remote()]);
        static string Plans(BattleState state)
        {
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id("P1"));
            return zone.Message + string.Concat(zone.Cells.Select(cell => $" {cell}:{string.Join("", zone.PathTo(cell)!.Steps)} {BattleRules.PreviewWalk(state, Id("P1"), cell).Message}"));
        }

        (BattleState neutral, BattleState leaning) = (Battle(Lean.None), Battle(Lean.Right));
        Assert.Equal(Plans(neutral), Plans(leaning));
        Assert.True(BattleRules.ComputeReachableZone(leaning, Id("P1")).Contains(At(5, 6)));

        Assert.Equal(At(5, 6), Own(HiddenKit.Order(neutral, "P1", At(5, 6)).State, "P1").Position);
        WalkResult refused = HiddenKit.Order(leaning, "P1", At(5, 6));
        Assert.Equal(At(4, 6), Own(refused.State, "P1").Position);
        KnownUnit revealed = Seen(refused.State, Side.Player, "H1");
        Assert.Equal((Lean.Right, 450), (revealed.Lean, revealed.UpperBody!.LateralOffsetMm));
        Assert.Null(revealed.Profile);
    }

    /// <summary>
    /// Camp Hostile : P2, dans le dos de H1, inconnu de lui, est neutre ou penché. Mêmes vue, tirs, tirages et vue finale du camp
    /// Hostile ; H1 tire sur P1, qu'il voit.
    /// </summary>
    [Fact]
    public void Twins_TheLeanOfAnUnknownSoldier_ChangesNoHostileDecision()
    {
        foreach (Posture posture in Upright)
        {
            var plays = new List<string>();
            foreach (Lean lean in new[] { Lean.None, Lean.Left, Lean.Right })
            {
                BattleState state = Scripted(Start(Open(30, 12),
                [
                    Fighter("P1", Side.Player, 10, 5, Direction.W, tu: 0),
                    Leaner("P2", Side.Player, 17, 5, Direction.E, lean, posture),
                    Fighter("H1", Side.Hostile, 15, 5, Direction.W, tu: 39),
                ]), 100);
                Assert.Null(Bases(state, Side.Hostile, "P2"));
                BattleProgress end = RiposteKit.End(state);
                Assert.Null(Bases(end.State, Side.Hostile, "P2"));
                plays.Add($"{View(state, Side.Hostile)} / {string.Join(" ", end.Shots)} / {Draws(end.State)} / {View(end.State, Side.Hostile)}");
            }

            Assert.Contains("H1", plays[0], StringComparison.Ordinal);
            Assert.All(plays, play => Assert.Equal(plays[0], play));
            Assert.Contains("/ 1 /", plays[0], StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Planification Hostile : P2, penché ou non, caché en (5,5), gênera la rotation de tir de H1 (5,6), de 900 × 1 201 mm, vers P1
    /// (2,9), déclaré. Le plan, calculé sur la vue du camp, est le même ; seul le contrôle réel refuse le tir et révèle P2 au camp, qui le
    /// prend alors pour cible (un huitième de tour, libre) comme toute unité connue. À bout portant la chance vaut 100 % : le second
    /// tirage, au minimum, est celui des dégâts : P2 (30 PV) y survit et reste penché.
    /// </summary>
    [Fact]
    public void Twins_HostilePlanning_IgnoresAHiddenLeaningBlocker()
    {
        BattleState Battle(Lean lean) => Scripted(Start(Open(30, 12),
        [
            Fighter("H1", Side.Hostile, 5, 6, Direction.E, profile: Bulky(900, 1201), tu: 41),
            Leaner("P2", Side.Player, 5, 5, Direction.E, lean, profile: Blind(Rifleman)),
            Fighter("P1", Side.Player, 2, 9, Direction.S, tu: 0),
        ], Declare(Side.Hostile, "P1")), 100, 50);
        static ShotPlanning.Outcome Plan(BattleState state) =>
            ShotPlanning.Plan(state, state.Units.Single(unit => unit.Id == Id("H1")), Id("P1"), FireMode.Aimed);
        (BattleState neutral, BattleState leaning) = (Battle(Lean.None), Battle(Lean.Right));
        Assert.Equal(Plan(neutral), Plan(leaning));
        Assert.Equal((ShotRefusal.None, 2, false), (Plan(leaning).Refusal, Plan(leaning).Plan!.RotationEighths, Plan(leaning).KnownBlocked));

        Assert.Equal("H1>P1", RiposteKit.Text(RiposteKit.End(neutral).Shots));
        BattleProgress refused = RiposteKit.End(leaning);
        Assert.Equal("H1>P2!", RiposteKit.Text(refused.Shots));
        Assert.Equal((41 - 1 - 24, "Obstruction"), (RiposteKit.TuOf(refused.State, "H1"), Bases(refused.State, Side.Hostile, "P2")));
        Assert.Equal(Lean.Right, Seen(refused.State, Side.Hostile, "P2").Lean);
    }

    // ------------------------------------------------------------------------------------------------
    // Non-divulgation du profil et de l'amplitude de l'œil
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un ennemi vu penché donne son côté et sa partie haute (volume réel), et rien de son profil : deux batailles où seule
    /// l'amplitude de l'œil de l'ennemi diffère (600 ou 200 mm, invisible de l'extérieur) sont identiques pour l'observateur, dans
    /// les deux sens ; ni œil, ni profil, ni ressources ne sont rendus.
    /// </summary>
    [Theory]
    [InlineData(Side.Player)]
    [InlineData(Side.Hostile)]
    public void TheEyeAmplitude_OfAnEnemy_IsNeverTold(Side observer)
    {
        foreach (Lean lean in Sides)
        {
            SideView[] views = [.. new[] { 600, 200 }.Select(amplitude =>
            {
                BattleUnitSetup leaner = Leaner(
                    observer == Side.Player ? "H1" : "P1", observer == Side.Player ? Side.Hostile : Side.Player, 8, 5, Direction.W, lean,
                    profile: WithLean(StandingLean with { EyeLateralMm = amplitude }));
                BattleUnitSetup watcher = Fighter(observer == Side.Player ? "P1" : "H1", observer, 2, 5, Direction.E, tu: 60);
                BattleState state = Start(Open(30, 12), [leaner, watcher]);
                Assert.Equal(amplitude, Math.Abs(BattleRules.ObservationPoint(Own(state, leaner.Id.Value), 1500)!.Value.YMm - 7500));
                return state.ViewOf(observer);
            })];
            Assert.Equal(views[0].Units, views[1].Units);
            KnownUnit enemy = views[0].Units.Single(unit => unit.Side != observer);
            Assert.Equal((lean, new LeanedUpperBody(600, 600, 1200, lean == Lean.Right ? 450 : -450)), (enemy.Lean, enemy.UpperBody));
            Assert.Null(enemy.Profile);
            Assert.Null(enemy.Resources);
            Assert.Null(enemy.Combat);
            Assert.Null(BattleRules.ObservationPoint(enemy, 1500));
        }
    }

    /// <summary>La forme même des données publiées ne porte ni œil ni origine du tir.</summary>
    [Fact]
    public void PublishedTypes_CarryNoEyeDatum()
    {
        static string[] Names(Type type) => [.. type.GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal)];
        Assert.Equal(["BottomMm", "DepthMm", "LateralOffsetMm", "WidthMm"], Names(typeof(LeanedUpperBody)));
        Assert.Equal(["BottomMm", "Corners", "TopMm"], Names(typeof(BodyVolume)));
        Assert.DoesNotContain(Names(typeof(KnownUnit)), name => name.Contains("Eye", StringComparison.Ordinal) || name.Contains("Origin", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------------------------------------
    // Mémoire de phase
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// À l'angle : H1 (2,5), penché à droite, dépasse de 2 points devant P1 (8,7), qui le voit puis se tourne vers le nord. H1 n'est
    /// plus connu que par la mémoire.
    /// </summary>
    private static BattleState Remembered(Posture posture = Posture.Standing)
    {
        BattleState state = Start(Corner(), [Fighter("P1", Side.Player, 8, 7, Direction.W), Leaner("H1", Side.Hostile, 2, 5, Direction.E, Lean.Right, posture), Remote()]);
        Assert.Equal("Sight", Bases(state, Side.Player, "H1"));
        BattleState lost = Turn(state, "P1", Direction.N);
        Assert.Equal("Memory", Bases(lost, Side.Player, "H1"));
        return lost;
    }

    private static string Volumes(KnownUnit unit) =>
        string.Join(" | ", BattleRules.BodyVolumes(unit, 1500).Select(volume => $"{volume.BottomMm}-{volume.TopMm} {string.Join(" ", volume.Corners)}"));

    /// <summary>
    /// L'état penché est mémorisé tel qu'il a été vu, partie haute et volumes compris ; H1 se redresse, change de côté, de posture
    /// ou d'orientation à l'insu du Joueur : vue, volumes, aperçus et tir (chance de 2 points exposés, après un huitième de tour)
    /// restent ceux de l'état mémorisé, alors que l'état réel, neutre ou penché à gauche, n'offrirait aucune ligne de tir.
    /// </summary>
    [Theory]
    [InlineData("redressé")]
    [InlineData("autre côté")]
    [InlineData("couché")]
    [InlineData("tourné")]
    public void TheRememberedLean_OutlivesTheRealOne(string change)
    {
        foreach (Posture posture in Upright)
        {
            BattleState state = Remembered(posture);
            KnownUnit seen = Seen(state, Side.Player, "H1");
            Assert.True(seen.KnownFromMemoryOnly);
            Assert.Equal((Lean.Right, posture, 450), (seen.Lean, seen.Posture, seen.UpperBody!.LateralOffsetMm));
            Assert.Null(seen.Profile);

            BattleState twin = Alter(state, "H1", unit => change switch
            {
                "redressé" => Neutral(unit),
                "autre côté" => unit with { Lean = Lean.Left },
                "couché" => unit with { Lean = Lean.None, Posture = Posture.Prone, Body = Rifleman.Prone.Body },
                _ => unit with { Orientation = Direction.W },
            });
            Assert.NotEqual(Volumes(Own(state, "H1")), Volumes(Own(twin, "H1")));
            Assert.Equal(state.ViewOf(Side.Player).Units, twin.ViewOf(Side.Player).Units);
            Assert.Equal(Volumes(seen), Volumes(Seen(twin, Side.Player, "H1")));

            foreach (FireMode mode in Enum.GetValues<FireMode>())
            {
                ShotPreview expected = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);
                ShotPreview actual = BattleRules.PreviewShot(twin, Id("P1"), Id("H1"), mode);
                Assert.Equal(expected.Plan, actual.Plan);
                Assert.Equal((expected.ShotRefusal, expected.Message), (actual.ShotRefusal, actual.Message));
                int chance = ChanceOracle.Experimental(3, 3, mode, 40, 2);
                Assert.Equal((ShotRefusal.None, 2, chance, 1, Direction.NW),
                    (actual.ShotRefusal, actual.Plan!.ExposedPoints, actual.Plan.Chance, actual.Plan.RotationEighths, actual.Plan.FinalOrientation));
                Assert.True(BattleRules.OrderShot(Scripted(twin, chance, 50), Id("P1"), Id("H1"), mode).Hit);
                Assert.False(BattleRules.OrderShot(Scripted(twin, chance + 1), Id("P1"), Id("H1"), mode).Hit);
            }
        }
    }

    /// <summary>
    /// Sens inverse, et trois comptes différents : H1 (2,5) neutre, vu de (5,8) par l'arête du bloc, est mémorisé neutre ; penché
    /// ensuite à droite ou à gauche à l'insu du Joueur, il garde le compte du neutre.
    /// </summary>
    [Fact]
    public void TheRememberedNeutralState_OutlivesALaterLean()
    {
        BattleUnitSetup shooter = Fighter("P1", Side.Player, 5, 8, Direction.NW);
        BattleUnitSetup Target(Lean lean) => Leaner("H1", Side.Hostile, 2, 5, Direction.E, lean);
        int[] counts = [.. new[] { Lean.None, Lean.Right, Lean.Left }.Select(lean => Corps.Exposed(Corner(), shooter, Target(lean)))];
        Assert.Equal(3, counts.Distinct().Count());
        Assert.All(counts, count => Assert.InRange(count, 1, 17));

        BattleState lost = Turn(Start(Corner(), [shooter, Target(Lean.None), Remote()]), "P1", Direction.E);
        Assert.Equal("Memory", Bases(lost, Side.Player, "H1"));
        foreach (Lean lean in Sides)
        {
            BattleState twin = Alter(lost, "H1", unit => unit with { Lean = lean });
            Assert.Equal((Lean.None, null), (Seen(twin, Side.Player, "H1").Lean, Seen(twin, Side.Player, "H1").UpperBody));
            Assert.Equal(counts[0], BattleRules.PreviewShot(twin, Id("P1"), Id("H1"), FireMode.Snap).Plan!.ExposedPoints);

            // Revu, il est décrit et visé dans son état réel ; reperdu, c'est ce nouvel état qui est mémorisé.
            BattleState again = Turn(twin, "P1", Direction.NW);
            Assert.Equal(("Sight", lean), (Bases(again, Side.Player, "H1"), Seen(again, Side.Player, "H1").Lean));
            BattleState lostAgain = Turn(again, "P1", Direction.E);
            Assert.Equal(("Memory", lean), (Bases(lostAgain, Side.Player, "H1"), Seen(lostAgain, Side.Player, "H1").Lean));
            Assert.Equal(counts[lean == Lean.Right ? 1 : 2], BattleRules.PreviewShot(lostAgain, Id("P1"), Id("H1"), FireMode.Snap).Plan!.ExposedPoints);
        }
    }

    /// <summary>
    /// Les points visés mémorisés décident de la rotation nécessaire au tir : H1 (8,6), à la large partie haute de test penchée vers
    /// P1, est vu par P2, qui se détourne. P1, sans vue, le vise sans rotation, que H1 se soit redressé ou non ; jamais penché, il
    /// demanderait un huitième de tour.
    /// </summary>
    [Fact]
    public void TheNeededRotation_ReadsTheRememberedAimPoints()
    {
        UnitProfile wide = Blind(WithLean(StandingLean with { UpperWidthMm = 1400, UpperLateralMm = 600 }));
        BattleState Battle(Lean lean) => Turn(Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 5, 8, Direction.N, profile: Blind(Infantry)),
            Fighter("P2", Side.Player, 12, 6, Direction.W),
            Leaner("H1", Side.Hostile, 8, 6, Direction.N, lean, profile: wide),
        ]), "P2", Direction.E);
        static int Eighths(BattleState state)
        {
            Assert.Equal("Memory", Bases(state, Side.Player, "H1"));
            return BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Snap).Plan!.RotationEighths;
        }

        Assert.Equal((0, 0), (Eighths(Battle(Lean.Left)), Eighths(Alter(Battle(Lean.Left), "H1", Neutral))));
        Assert.Equal((1, 1), (Eighths(Battle(Lean.None)), Eighths(Alter(Battle(Lean.None), "H1", unit => unit with { Lean = Lean.Left }))));
    }

    /// <summary>
    /// Volume réel et géométrie connue : P1 (5,6), 900 × 1 201 mm, tourne de l'est au sud à côté de H1 (5,5), vu par P2 puis mémorisé.
    /// Le contrôle porte sur le volume réel : mémorisé neutre mais réellement penché, H1 bloque la rotation ; mémorisé penché mais
    /// réellement redressé, il ne la bloque pas. La vue, dans les deux cas, garde l'état mémorisé.
    /// </summary>
    [Theory]
    [InlineData(Lean.None, Lean.Right, false)]
    [InlineData(Lean.Right, Lean.None, true)]
    [InlineData(Lean.Right, Lean.Right, false)]
    [InlineData(Lean.None, Lean.None, true)]
    public void Collisions_AreJudgedOnTheRealVolume_NotTheRememberedOne(Lean remembered, Lean real, bool free)
    {
        BattleState seen = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 5, 6, Direction.E, profile: Bulky(900, 1201)),
            Fighter("P2", Side.Player, 10, 5, Direction.W),
            Leaner("H1", Side.Hostile, 5, 5, Direction.E, remembered, profile: Blind(Rifleman)),
        ]);
        BattleState state = Alter(Turn(seen, "P2", Direction.E), "H1", unit => unit with { Lean = real });
        Assert.Equal(("Memory", remembered), (Bases(state, Side.Player, "H1"), Seen(state, Side.Player, "H1").Lean));
        UnitActionResult turn = BattleRules.Rotate(state, Id("P1"), Direction.S);
        Assert.Equal((free, free ? ActionRefusal.None : ActionRefusal.Blocked), (turn.Accepted, turn.ActionRefusal));
        Assert.Equal(remembered, Seen(turn.State, Side.Player, "H1").Lean);
    }

    /// <summary>
    /// La zone, elle, se planifie sur la géométrie connue : H1 mémorisé penché, réellement redressé, écarte encore (5,6) du carré de
    /// 1 502 mm ; mémorisé neutre, réellement penché, il ne l'écarte pas (M6-C16 : le Joueur n'en sait rien).
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, false)]
    [InlineData(Lean.None, true)]
    public void TheZone_IsPlannedOnTheRememberedVolume(Lean remembered, bool reachable)
    {
        BattleState seen = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 3, 6, Direction.E, profile: Bulky(1502, 1502)),
            Fighter("P2", Side.Player, 10, 4, Direction.W),
            Leaner("H1", Side.Hostile, 5, 5, Direction.E, remembered, profile: Blind(Rifleman)),
        ]);
        BattleState lost = Turn(seen, "P2", Direction.E);
        BattleState twin = Alter(lost, "H1", unit => unit with { Lean = remembered == Lean.None ? Lean.Right : Lean.None });
        foreach (BattleState state in new[] { lost, twin })
        {
            Assert.Equal("Memory", Bases(state, Side.Player, "H1"));
            Assert.Equal(reachable, BattleRules.ComputeReachableZone(state, Id("P1")).Contains(At(5, 6)));
        }
    }

    /// <summary>
    /// Une autre source actuelle prévaut (M8-C16 : seule la mémoire <i>seule</i> décrit l'état mémorisé) : H1 aussi déclaré est
    /// décrit dans son état réel courant.
    /// </summary>
    [Fact]
    public void AnotherSource_GivesTheRealLean()
    {
        BattleState state = Turn(
            Start(Corner(), [Fighter("P1", Side.Player, 8, 7, Direction.W), Leaner("H1", Side.Hostile, 2, 5, Direction.E, Lean.Right), Remote()], Declare(Side.Player, "H1")),
            "P1", Direction.N);
        Assert.Equal(("Declared,Memory", Lean.Right), (Bases(state, Side.Player, "H1"), Seen(state, Side.Player, "H1").Lean));
        KnownUnit now = Seen(Alter(state, "H1", Neutral), Side.Player, "H1");
        Assert.Equal((Lean.None, null), (now.Lean, now.UpperBody));
    }

    /// <summary>
    /// Pas de mémoire au-delà de M8-C16 : l'état penché mémorisé disparaît à la clôture de la phase, sans trace ni cible ; et un
    /// soldat penché vu par les Hostiles pendant la phase Joueur n'est pas mémorisé par eux.
    /// </summary>
    [Fact]
    public void TheRememberedLean_ExpiresWithThePhase()
    {
        BattleState closed = RiposteKit.End(Remembered()).State;
        Assert.Null(Bases(closed, Side.Player, "H1"));
        Assert.Equal(ShotRefusal.UnknownTarget, BattleRules.PreviewShot(closed, Id("P1"), Id("H1"), FireMode.Snap).ShotRefusal);

        BattleState seen = Start(Corner(), [Fighter("H1", Side.Hostile, 8, 7, Direction.W, tu: 0), Leaner("P1", Side.Player, 2, 5, Direction.E, Lean.Right)]);
        Assert.Equal(("Sight", Lean.Right), (Bases(seen, Side.Hostile, "P1"), Seen(seen, Side.Hostile, "P1").Lean));
        Assert.Null(Bases(Alter(seen, "P1", Neutral), Side.Hostile, "P1"));
    }

    /// <summary>
    /// Mémoire du camp Hostile, pendant sa phase : H1 (8,7) a vu P1 penché à l'angle, puis s'est détourné (40 TU : un huitième, un tir
    /// visé et la réserve). Il tire sur l'état mémorisé, à la chance de 2 points exposés, que P1 se soit redressé, ait changé de côté ou
    /// non. Sans mémoire, aucune cible.
    /// </summary>
    [Fact]
    public void TheHostileController_AimsAtTheRememberedLean()
    {
        BattleState start = Start(Corner(), [Fighter("H1", Side.Hostile, 8, 7, Direction.W, tu: 40), Leaner("P1", Side.Player, 2, 5, Direction.E, Lean.Right)]);
        static BattleUnit Away(BattleUnit unit) => unit with { Orientation = Direction.N };
        BattleState state = Alter(start.With(start.Units, 1, Side.Hostile, start.Status, null), "H1", Away);
        Assert.Equal(("Memory", Lean.Right), (Bases(state, Side.Hostile, "P1"), Seen(state, Side.Hostile, "P1").Lean));
        int chance = ChanceOracle.Experimental(3, 3, FireMode.Aimed, 40, 2);
        foreach (Lean real in new[] { Lean.Right, Lean.None, Lean.Left })
        {
            BattleState twin = Alter(state, "P1", unit => unit with { Lean = real });
            Assert.Equal(View(state, Side.Hostile), View(twin, Side.Hostile));
            Assert.Equal("H1>P1!", Play(twin, chance, 50));
            Assert.Equal("H1>P1", Play(twin, chance + 1));
        }

        BattleState never = Alter(start, "H1", Away);
        Assert.Equal(string.Empty, Play(never.With(never.Units, 1, Side.Hostile, never.Status, null)));

        static string Play(BattleState state, params int[] draws)
        {
            var reports = new List<ShotReport>();
            HostileController.Act(Scripted(state, draws), 1, reports);
            return RiposteKit.Text(reports);
        }
    }
}
