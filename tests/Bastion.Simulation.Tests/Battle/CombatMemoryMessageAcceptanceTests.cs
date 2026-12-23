using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants du mandat LOT-1W-T1b-R1, point 2 (T1B-02-B, M8-C16, M8-I06) : « H1 perdu de vue —
/// mémorisé » est dit au passage de la vue directe à la seule mémoire, une fois par passage, et jamais autrement. Un cas de
/// profil de distance (point 3) complète <see cref="WeaponProfileImmutabilityTests"/>. Terrain : carte ouverte de 30 × 12
/// cases, vue de 12 cases, champ de 90° ; Hostiles sans TU sauf mention. Un état contraire aux règles est fabriqué par
/// <see cref="Alter"/>.
/// </summary>
public class CombatMemoryMessageAcceptanceTests
{
    private const string LostH1 = "H1 perdu de vue — mémorisé.";

    private static BattleUnitSetup Enemy(string id, int column, int row, int hitPoints = 30, int tu = 0, int loaded = 10) =>
        Fighter(id, Side.Hostile, column, row, Direction.W, hitPoints: hitPoints, tu: tu, loaded: loaded);

    private static BattleUnitSetup Far() => Enemy("H9", 28, 11);

    /// <summary>P1 en (2,5), face à l'est, voit H1 en (8,5) ; H9 au loin, inconnu.</summary>
    private static BattleState Facing(params BattleUnitSetup[] extra) =>
        Start(Open(30, 12), [Fighter("P1", Side.Player, 2, 5, Direction.E), Enemy("H1", 8, 5), Far(), .. extra]);

    private static BattleState Alter(BattleState state, string id, Func<BattleUnit, BattleUnit> change)
    {
        var units = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == Id(id) ? change(unit) : unit));
        return state.WithKnowledge(units, state.Obstructions, Perception.Compute(state.Map, units));
    }

    private static UnitActionResult Turn(BattleState state, string id, Direction orientation)
    {
        UnitActionResult result = BattleRules.Rotate(state, Id(id), orientation);
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    private static BattleProgress End(BattleState state)
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(state);
        Assert.True(progress.Accepted, progress.Message);
        return progress;
    }

    private static string Ids(IEnumerable<UnitId> units) => string.Join(",", units.Select(unit => unit.Value));

    private static void AssertSilent(string text)
    {
        Assert.DoesNotContain("mémoris", text, StringComparison.Ordinal);
        Assert.DoesNotContain("de vue", text, StringComparison.Ordinal);
    }

    /// <summary>L'action dit exactement ce passage : liste, événement, ligne et fin de message, une seule fois.</summary>
    private static void AssertTold(UnitActionResult result, string units, string sentence)
    {
        Assert.Equal(units, Ids(result.Remembered));
        Assert.Equal([sentence], result.Events.Where(text => text.Contains("mémoris", StringComparison.Ordinal)));
        Assert.Equal([sentence], result.Lines.Where(text => text.Contains("mémoris", StringComparison.Ordinal)));
        Assert.EndsWith(sentence, result.Message, StringComparison.Ordinal);
        Assert.Equal(2, result.Message.Split("mémoris").Length);
    }

    private static void AssertNotTold(UnitActionResult result)
    {
        Assert.Empty(result.Remembered);
        AssertSilent(result.Message + string.Join(" ", result.Events) + string.Join(" ", result.Lines));
    }

    /// <summary>
    /// Marche contrôlée pas à pas contre un attendu tiré des seules vues restituées : ennemis vus avant le pas et connus après
    /// lui par la seule mémoire. Rend les passages, « pas:unités ».
    /// </summary>
    private static string Transitions(BattleState before, WalkResult walk)
    {
        SideView view = before.ViewOf(Side.Player);
        var log = new List<string>();
        foreach (WalkStepReport step in walk.Steps)
        {
            HashSet<UnitId> seen = [.. view.Units.Where(unit => unit.Bases.Contains(KnowledgeBasis.Sight)).Select(unit => unit.Id)];
            string expected = Ids(step.View.Units.Where(unit => unit.Bases.SequenceEqual([KnowledgeBasis.Memory]) && seen.Contains(unit.Id)).Select(unit => unit.Id));
            Assert.Equal(expected, Ids(step.Remembered));
            int number = step.Index + 1;
            string[] told = [.. step.Events.Where(text => text.Contains("mémoris", StringComparison.Ordinal))];
            if (expected.Length == 0)
            {
                Assert.Empty(told);
                AssertSilent(step.Message);
            }
            else
            {
                Assert.StartsWith($"Pas {number} : ", Assert.Single(told), StringComparison.Ordinal);
                Assert.Contains(told[0], step.Message, StringComparison.Ordinal);
                Assert.Contains(told[0], walk.Message, StringComparison.Ordinal);
                log.Add($"{number}:{expected}");
            }

            view = step.View;
        }

        Assert.Equal(log.Count + 1, walk.Message.Split("mémoris").Length);
        return string.Join(" ", log);
    }

    // ------------------------------------------------------------------------------------------------
    // Marche
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P1 va de (2,5) à (8,5), face à l'est ; H1 en (8,8) sort du champ (45°) quand il ne reste que deux colonnes, donc en
    /// (6,5), au pas 4. Les pas 5 et 6 ne répètent rien, et une nouvelle marche non plus.
    /// </summary>
    [Fact]
    public void AWalk_TellsTheLossAtItsExactStep_AndDoesNotRepeatIt()
    {
        BattleState state = Start(Open(30, 12), [Fighter("P1", Side.Player, 2, 5, Direction.E), Enemy("H1", 8, 8), Far()]);
        WalkResult walk = ObservationKit.Walk(state, "P1", At(8, 5));
        Assert.Equal(6, walk.Steps.Count);
        Assert.Equal("4:H1", Transitions(state, walk));
        Assert.Equal(["Pas 4 : " + LostH1], walk.Steps[3].Events);
        Assert.Equal("Memory", Bases(walk.State, Side.Player, "H1"));

        WalkResult next = ObservationKit.Walk(walk.State, "P1", At(10, 5));
        Assert.Equal(2, next.Steps.Count);
        Assert.Equal(string.Empty, Transitions(walk.State, next));
    }

    /// <summary>
    /// Deux passages dans un même ordre : couloir en baïonnette entre des blocs bas (1 000 mm, qui ne cachent pas H1 debout).
    /// P1 voit H1 quand il avance vers l'est et le perd quand il avance vers le nord ; il le revoit entre les deux.
    /// </summary>
    [Fact]
    public void AWalk_TellsASecondLoss_AfterTheEnemyWasSeenAgain()
    {
        GridPosition[] corridor =
        [
            At(2, 7), At(3, 7), At(4, 7), At(4, 6), At(4, 5), At(5, 5), At(6, 5), At(7, 5), At(7, 4), At(7, 3),
        ];
        var map = new TacticalMapBuilder(30, 12, 1500m);
        for (int column = 1; column <= 8; column++)
        {
            for (int row = 2; row <= 8; row++)
            {
                if (!corridor.Contains(At(column, row)))
                {
                    map.Block(At(column, row), 1000);
                }
            }
        }

        BattleState state = Start(map.Build(), [Fighter("P1", Side.Player, 2, 7, Direction.E), Enemy("H1", 12, 8), Far()]);
        Assert.Equal("Sight", Bases(state, Side.Player, "H1"));
        WalkResult walk = ObservationKit.Walk(state, "P1", At(7, 3));
        Assert.Null(walk.Interruption);
        string[] losses = Transitions(state, walk).Split(' ');
        Assert.Equal(2, losses.Length);
        Assert.All(losses, loss => Assert.EndsWith(":H1", loss, StringComparison.Ordinal));
    }

    /// <summary>
    /// Pas refusé : un civil inconnu en (13,5), au bout du chemin, bloque le dernier pas. H1 (5,8) est perdu au pas 3 ; le pas
    /// refusé ne redit rien.
    /// </summary>
    [Fact]
    public void ARefusedStep_RepeatsNothing()
    {
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 0, 5, Direction.E), Enemy("H1", 5, 8), Far(), Civil("N1", 13, 5, Direction.E)]);
        Assert.Null(Bases(state, Side.Player, "N1"));
        WalkResult walk = ObservationKit.Walk(state, "P1", At(13, 5));
        Assert.False(walk.Steps[^1].Outcome.Accepted);
        Assert.Equal("3:H1", Transitions(state, walk));
    }

    // ------------------------------------------------------------------------------------------------
    // Rotation, posture
    // ------------------------------------------------------------------------------------------------

    /// <summary>Rotation : dit une fois ; rien à la suivante, ni quand H1 est revu ; dit de nouveau quand il est reperdu.</summary>
    [Fact]
    public void ARotation_TellsEachLossOnce()
    {
        UnitActionResult lost = Turn(Facing(), "P1", Direction.N);
        AssertTold(lost, "H1", LostH1);
        Assert.Empty(lost.Disappeared);
        UnitActionResult further = Turn(lost.State, "P1", Direction.W);
        AssertNotTold(further);
        UnitActionResult again = Turn(further.State, "P1", Direction.E);
        Assert.Equal("Sight", Bases(again.State, Side.Player, "H1"));
        AssertNotTold(again);
        AssertTold(Turn(again.State, "P1", Direction.S), "H1", LostH1);
    }

    /// <summary>Posture : P1 se couche derrière un bloc de 1 000 mm et perd H1 ; à genou (œil à 1 050 mm), il le revoit.</summary>
    [Fact]
    public void APostureChange_TellsTheLoss()
    {
        BattleState state = Start(new TacticalMapBuilder(30, 12, 1500m).Block(At(3, 5), 1000).Build(),
            [Fighter("P1", Side.Player, 2, 5, Direction.E), Enemy("H1", 8, 5), Far()]);
        UnitActionResult prone = BattleRules.ChangePosture(state, Id("P1"), Posture.Prone);
        AssertTold(prone, "H1", LostH1);
        UnitActionResult kneeling = BattleRules.ChangePosture(prone.State, Id("P1"), Posture.Kneeling);
        Assert.Equal("Sight", Bases(kneeling.State, Side.Player, "H1"));
        AssertNotTold(kneeling);
    }

    /// <summary>
    /// Pluriel, dans l'ordre canonique (ordinal) des identifiants, quel que soit celui du scénario, par une rotation et par
    /// une marche dont le premier pas tourne le dos.
    /// </summary>
    [Fact]
    public void SeveralLosses_AreToldTogether_InCanonicalOrder()
    {
        BattleState state = Start(Open(30, 12),
            [Enemy("H2", 8, 6), Enemy("H10", 8, 4), Fighter("P1", Side.Player, 2, 5, Direction.E), Enemy("H1", 8, 5), Far()]);
        const string Sentence = "H1, H10, H2 perdus de vue — mémorisés.";
        AssertTold(Turn(state, "P1", Direction.N), "H1,H10,H2", Sentence);

        WalkResult walk = ObservationKit.Walk(state, "P1", At(0, 5));
        Assert.Equal("1:H1,H10,H2", Transitions(state, walk));
        Assert.Equal(["Pas 1 : " + Sentence], walk.Steps[0].Events);
    }

    /// <summary>« Vu » s'entend du camp : tant que P2 voit H1, la perte par P1 ne dit rien ; la perte par P2, le dernier, le dit.</summary>
    [Fact]
    public void TheLoss_IsTheSides_NotTheUnits()
    {
        BattleState state = Facing(Fighter("P2", Side.Player, 2, 7, Direction.E));
        UnitActionResult first = Turn(state, "P1", Direction.N);
        Assert.Equal("Sight", Bases(first.State, Side.Player, "H1"));
        AssertNotTold(first);
        AssertTold(Turn(first.State, "P2", Direction.S), "H1", LostH1);
    }

    // ------------------------------------------------------------------------------------------------
    // Tir
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P1 (2,5), face à l'est, voit H1 (8,8) ; H2 (2,0), vu de P2, demande une rotation vers le nord-est, qui fait sortir H1 du
    /// champ. Manqué ou mortel, le tir dit la perte de H1 une fois, jamais H2 ; un second tir ne répète rien. Les autres pertes
    /// au même instant se disent au pluriel.
    /// </summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void AShotRotation_TellsTheLossOfAnotherEnemy(bool kill, bool two)
    {
        BattleUnitSetup[] units =
        [
            Fighter("P1", Side.Player, 2, 5, Direction.E),
            Fighter("P2", Side.Player, 5, 0, Direction.W),
            Enemy("H1", 8, 8),
            Enemy("H2", 2, 0, hitPoints: 6),
            Far(),
            .. two ? [Enemy("H3", 9, 8)] : Array.Empty<BattleUnitSetup>(),
        ];
        BattleState state = Start(Open(30, 12), units);
        Assert.Equal(("Sight", "Sight"), (Bases(state, Side.Player, "H1"), Bases(state, Side.Player, "H2")));
        ShotResult shot = BattleRules.OrderShot(Scripted(state, kill ? [1, 50] : [100, 100]), Id("P1"), Id("H2"), FireMode.Snap);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal((kill, Direction.NE), (shot.TargetKilled, Own(shot.State, "P1").Orientation));
        string sentence = two ? "H1, H3 perdus de vue — mémorisés." : LostH1;
        Assert.Equal(two ? "H1,H3" : "H1", Ids(shot.Remembered));
        Assert.Equal([sentence], shot.Lines.Where(line => line.Contains("mémoris", StringComparison.Ordinal)));
        Assert.Contains(sentence, shot.Message, StringComparison.Ordinal);
        Assert.Empty(shot.Disappeared);
        Assert.Equal("Memory", Bases(shot.State, Side.Player, "H1"));

        if (!kill)
        {
            ShotResult second = BattleRules.OrderShot(shot.State, Id("P1"), Id("H2"), FireMode.Snap);
            Assert.True(second.Accepted, second.Message);
            Assert.Empty(second.Remembered);
            AssertSilent(second.Message);
        }
    }

    /// <summary>
    /// Cible déjà mémorisée (P2 l'a vue, puis s'est détourné) : le tir ne redit pas sa perte ; s'il la tue, la mémoire prend
    /// fin et le corps invisible est dit « n'est plus visible », comme avant.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AShotAtARememberedTarget_TellsNoLoss(bool kill)
    {
        BattleState seen = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 1, 5, Direction.E), Fighter("P2", Side.Player, 10, 5, Direction.E), Enemy("H1", 15, 5, hitPoints: 6), Far()]);
        BattleState state = Turn(seen, "P2", Direction.N).State;
        Assert.Equal("Memory", Bases(state, Side.Player, "H1"));
        ShotResult shot = BattleRules.OrderShot(Scripted(state, kill ? [1, 50] : [100]), Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.Equal(kill, shot.TargetKilled);
        Assert.Empty(shot.Remembered);
        AssertSilent(shot.Message);
        Assert.Equal(kill ? "H1" : string.Empty, Ids(shot.Disappeared));
        Assert.Equal(kill, shot.Lines.Contains("H1 n'est plus visible."));
    }

    // ------------------------------------------------------------------------------------------------
    // Autres sources
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// H1 reste connu par déclaration, ou par le tir qu'il a fait pendant la phase Hostile (M8-C09) : le perdre de vue ne dit
    /// rien.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnotherLastingSource_KeepsTheLossSilent(bool shot)
    {
        BattleUnitSetup[] units = [Fighter("P1", Side.Player, 2, 5, Direction.E, tu: 3), Enemy("H1", 8, 5, tu: shot ? 39 : 0), Far()];
        BattleState state = shot
            ? End(Scripted(Start(Open(30, 12), units), 100)).State
            : Start(Open(30, 12), units, Declare(Side.Player, "H1"));
        string source = shot ? "Shot" : "Declared";
        Assert.Contains(source, Bases(state, Side.Player, "H1")!, StringComparison.Ordinal);
        Assert.Contains("Sight", Bases(state, Side.Player, "H1")!, StringComparison.Ordinal);
        UnitActionResult lost = Turn(state, "P1", Direction.N);
        string bases = Bases(lost.State, Side.Player, "H1")!;
        Assert.Equal([source, "Memory"], bases.Split(',').OrderBy(basis => basis == "Memory"));
        AssertNotTold(lost);
    }

    /// <summary>
    /// Contact, puis obstruction : la source maintient H1 quand P1 le perd de vue, rien n'est dit ; quand P2 s'éloigne, la
    /// source cesse et la mémoire reste seule, sans perte de vue directe à cet instant : rien non plus. Le contact est obtenu
    /// par des volumes aussi larges que la case ; l'obstruction (P2 bloqué par H1) est inscrite par le test.
    /// </summary>
    [Theory]
    [InlineData(KnowledgeBasis.Contact)]
    [InlineData(KnowledgeBasis.Obstruction)]
    public void MemoryLeftAloneByAnotherSource_IsNotALossOfSight(KnowledgeBasis source)
    {
        UnitProfile wide = source == KnowledgeBasis.Contact
            ? Infantry with { Standing = new PostureShape(new UnitBody(1500m, 1500m, 1800m), 1650) }
            : Infantry;
        BattleState state = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.E),
            Fighter("P2", Side.Player, 9, 8, Direction.W, profile: wide),
            Fighter("H1", Side.Hostile, 10, 8, Direction.W, tu: 0, profile: wide),
            Far(),
        ]);
        if (source == KnowledgeBasis.Obstruction)
        {
            state = state.WithKnowledge(state.Units, [new Obstruction(Id("P2"), Id("H1"))], state.Perception);
        }

        Assert.Equal([source, KnowledgeBasis.Sight], state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("H1")).Bases.Order());
        UnitActionResult lost = Turn(state, "P1", Direction.N);
        Assert.Equal([source, KnowledgeBasis.Memory], lost.View.Units.Single(unit => unit.Id == Id("H1")).Bases.Order());
        AssertNotTold(lost);

        WalkResult walk = ObservationKit.Walk(lost.State, "P2", At(7, 8));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal("Memory", Bases(walk.State, Side.Player, "H1"));
        Assert.All(walk.Steps, step => Assert.Empty(step.Remembered));
        AssertSilent(walk.Message);
    }

    // ------------------------------------------------------------------------------------------------
    // Corps, Neutres, hors combat, refus, fin de phase
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un civil et un corps, vus puis perdus avec H1, gardent « ne sont plus visibles » ; seul H1, conscient et ennemi, est dit
    /// mémorisé.
    /// </summary>
    [Fact]
    public void BodiesAndNeutrals_AreNoLongerVisible_NotRemembered()
    {
        BattleState state = Facing(Enemy("H2", 6, 4, hitPoints: 6), Civil("N1", 6, 6, Direction.E));
        ShotResult kill = BattleRules.OrderShot(Scripted(state, 1, 50), Id("P1"), Id("H2"), FireMode.Aimed);
        Assert.True(kill.TargetKilled, kill.Message);
        Assert.Empty(kill.Remembered);
        AssertSilent(kill.Message);
        Assert.Equal(("Sight", "Sight"), (Bases(kill.State, Side.Player, "H2"), Bases(kill.State, Side.Player, "N1")));

        UnitActionResult lost = Turn(kill.State, "P1", Direction.N);
        AssertTold(lost, "H1", LostH1);
        Assert.Equal("H2,N1", Ids(lost.Disappeared));
        Assert.Equal(["H2, N1 ne sont plus visibles.", LostH1], lost.Events);
    }

    /// <summary>Hors combat : aucune mémoire, « n'est plus visible » pour une rotation comme pour une marche (M8-I01, S12).</summary>
    [Fact]
    public void OutsideCombat_NothingIsSaidRemembered()
    {
        UnitProfile infantry = ObservationScenario.Infantry;
        BattleState state = ObservationKit.Start(Open(30, 12),
        [
            ObservationKit.Member("P1", Side.Player, 2, 5, Direction.E, infantry),
            ObservationKit.Member("H1", Side.Hostile, 8, 5, Direction.W, infantry),
        ]);
        UnitActionResult lost = Turn(state, "P1", Direction.N);
        AssertNotTold(lost);
        Assert.Equal(["H1 n'est plus visible."], lost.Events);

        WalkResult walk = ObservationKit.Walk(state, "P1", At(0, 5));
        Assert.Equal("H1", Ids(walk.Steps[0].Disappeared));
        Assert.All(walk.Steps, step => Assert.Empty(step.Remembered));
        AssertSilent(walk.Message);
    }

    /// <summary>Ordres refusés, H1 étant vu puis mémorisé : rien n'est dit.</summary>
    [Fact]
    public void ARefusedOrder_TellsNothing()
    {
        BattleState seen = Start(Open(30, 12), [Fighter("P1", Side.Player, 2, 5, Direction.E, tu: 1), Enemy("H1", 8, 5), Far()]);
        BattleState lost = Alter(seen, "P1", unit => unit with { Orientation = Direction.N });
        Assert.Equal(("Sight", "Memory"), (Bases(seen, Side.Player, "H1"), Bases(lost, Side.Player, "H1")));
        foreach (BattleState state in new[] { seen, lost })
        {
            foreach (UnitActionResult action in new[]
            {
                BattleRules.Rotate(state, Id("P1"), Own(state, "P1").Orientation),
                BattleRules.Rotate(state, Id("P1"), Direction.W),
                BattleRules.ChangePosture(state, Id("P1"), Posture.Prone),
                BattleRules.Rotate(state, Id("H1"), Direction.N),
            })
            {
                Assert.False(action.Accepted, action.Message);
                AssertNotTold(action);
            }

            ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
            Assert.False(shot.Accepted, shot.Message);
            Assert.Empty(shot.Remembered);
            AssertSilent(shot.Message);
            WalkResult walk = BattleRules.OrderWalk(state, Id("P1"), At(0, 5));
            Assert.All(walk.Steps, step => Assert.Empty(step.Remembered));
            AssertSilent(walk.Message);
        }
    }

    private static string Told(BattleProgress progress) =>
        string.Join("\n", [progress.Message, .. progress.EventsVisibleTo(Side.Player).Select(item => item.Message), .. progress.Shots.Select(shot => shot.Message)]);

    /// <summary>
    /// Fin de phase : l'expiration de la mémoire de H1 ne dit rien, ni alors, ni à l'action suivante. H2, resté en vue de P2, est
    /// dit perdu au tour 2 : un nouveau passage, dans une nouvelle phase.
    /// </summary>
    [Fact]
    public void TheEndOfThePhase_TellsNothing()
    {
        BattleState state = Facing(Fighter("P2", Side.Player, 2, 1, Direction.N), Enemy("H2", 2, 0));
        BattleProgress progress = End(Turn(state, "P1", Direction.S).State);
        Assert.Null(Bases(progress.State, Side.Player, "H1"));
        AssertSilent(Told(progress));
        AssertNotTold(Turn(progress.State, "P1", Direction.W));
        AssertTold(Turn(progress.State, "P2", Direction.S), "H2", "H2 perdu de vue — mémorisé.");
    }

    // ------------------------------------------------------------------------------------------------
    // Ce que le camp Hostile perd de vue
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Pendant la phase Hostile, H1 (10,5) voit P1, se tourne vers P2, déclaré, et tire : son camp ne connaît plus P1 que par la
    /// mémoire (H2 tire ensuite sur P1, qu'il ne voit pas). Rien n'en est dit au Joueur.
    /// </summary>
    [Fact]
    public void WhatTheHostileSideLosesFromSight_IsNeverTold_InItsPhase()
    {
        BattleState state = Start(Open(30, 25),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.W),
            Fighter("P2", Side.Player, 13, 5, Direction.E),
            Fighter("H1", Side.Hostile, 10, 5, Direction.W, dexterity: 2, tu: 43),
            Fighter("H2", Side.Hostile, 2, 19, Direction.S, dexterity: 2, tu: 45),
        ], Declare(Side.Hostile, "P2"));
        BattleProgress progress = End(Scripted(state, 100, 100));
        Assert.Equal(["H1>P2", "H2>P1"], progress.Shots.Select(shot => $"{shot.Shooter}>{shot.Target}"));
        AssertSilent(Told(progress));
    }

    /// <summary>
    /// Pendant la phase Joueur, P1 sort du champ de H1, qu'il perd aussi de vue : seul H1 est nommé. Jumeau : H1 tourné vers
    /// l'est n'a jamais vu P1 ; mêmes messages.
    /// </summary>
    [Fact]
    public void WhatTheHostileSideLosesFromSight_IsNeverTold_DuringAWalk()
    {
        WalkResult[] walks = [.. new[] { Direction.W, Direction.E }.Select(facing =>
        {
            BattleState state = Start(Open(30, 12),
                [Fighter("P1", Side.Player, 6, 4, Direction.E), Fighter("H1", Side.Hostile, 8, 5, facing, tu: 0), Far()]);
            Assert.Equal(facing == Direction.W ? "Sight" : null, Bases(state, Side.Hostile, "P1"));
            WalkResult walk = ObservationKit.Walk(state, "P1", At(8, 1));
            Assert.Null(Bases(walk.State, Side.Hostile, "P1"));
            Assert.EndsWith(":H1", Transitions(state, walk), StringComparison.Ordinal);
            return walk;
        })];
        Assert.DoesNotContain("P1 perdu", walks[0].Message, StringComparison.Ordinal);
        Assert.Equal(walks[1].Message, walks[0].Message);
    }

    /// <summary>
    /// P1, seul à voir H1 et H2, est tué pendant la phase Hostile : H2 n'est plus connu et n'est pas mémorisé (vu hors de la
    /// phase du Joueur) ; rien n'est dit, ni à la clôture, ni à l'action suivante.
    /// </summary>
    [Fact]
    public void ALossDuringTheHostilePhase_IsNotToldAsRemembered()
    {
        BattleState state = Start(Open(30, 12),
        [
            Fighter("P1", Side.Player, 2, 5, Direction.E, hitPoints: 6),
            Fighter("P2", Side.Player, 28, 11, Direction.E),
            Enemy("H1", 8, 5, tu: 39),
            Fighter("H2", Side.Hostile, 8, 7, Direction.E, tu: 0),
        ]);
        BattleProgress progress = End(Scripted(state, 1, 50));
        Assert.True(Assert.Single(progress.Shots).Killed);
        Assert.Null(Bases(progress.State, Side.Player, "H2"));
        AssertSilent(Told(progress));
        AssertNotTold(Turn(progress.State, "P2", Direction.N));
    }

    // ------------------------------------------------------------------------------------------------
    // Non-fuite : batailles jumelles (M8-I06)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Messages d'une suite d'ordres du Joueur à partir de P1 face à l'est, sans jamais revoir H1 une fois perdu. H3 (4,1), au
    /// nord, est découvert par la première rotation, puis perdu par la deuxième. <paramref name="afterLoss"/> change l'état réel
    /// à l'insu du camp dès que H1 est mémorisé.
    /// </summary>
    private static string Orders(BattleState state, Func<BattleState, BattleState>? afterLoss = null)
    {
        UnitActionResult lost = Turn(state, "P1", Direction.N);
        AssertTold(lost, "H1", LostH1);
        BattleState current = afterLoss?.Invoke(lost.State) ?? lost.State;
        Assert.Equal("Memory", Bases(current, Side.Player, "H1"));
        UnitActionResult second = Turn(current, "P1", Direction.W);
        AssertTold(second, "H3", "H3 perdu de vue — mémorisé.");
        WalkResult walk = ObservationKit.Walk(second.State, "P1", At(0, 5));
        UnitActionResult kneeling = BattleRules.ChangePosture(walk.State, Id("P1"), Posture.Kneeling);
        BattleProgress end = End(kneeling.State);
        UnitActionResult next = Turn(end.State, "P1", Direction.S);
        string log = string.Join("\n", lost.Message, second.Message, walk.Message, kneeling.Message, Told(end), next.Message);
        Assert.Equal(3, log.Split("mémoris").Length);
        Assert.DoesNotContain("H9", log, StringComparison.Ordinal);
        return log;
    }

    /// <summary>L'état réel de H1, changé à l'insu du camp après sa perte (mort comprise), ne change aucun message.</summary>
    [Theory]
    [InlineData("case")]
    [InlineData("orientation")]
    [InlineData("posture")]
    [InlineData("mort")]
    public void Twins_TheRealStateOfARememberedEnemy_ChangesNoMessage(string change)
    {
        BattleState state = Facing(Enemy("H3", 4, 1));
        string twin = Orders(state, current => Alter(current, "H1", unit => change switch
        {
            "case" => unit with { Position = At(27, 1) },
            "orientation" => unit with { Orientation = Direction.S },
            "posture" => unit with { Posture = Posture.Prone, Body = Infantry.ShapeOf(Posture.Prone).Body },
            _ => unit with { Condition = UnitCondition.Dead },
        }));
        Assert.Equal(Orders(state), twin);
    }

    /// <summary>Ce que la vue ne montre pas de H1 (points de vie, TU, cartouches) ne change aucun message.</summary>
    [Fact]
    public void Twins_TheHiddenFiguresOfALostEnemy_ChangeNoMessage()
    {
        BattleState Build(BattleUnitSetup enemy) =>
            Start(Open(30, 12), [Fighter("P1", Side.Player, 2, 5, Direction.E), enemy, Enemy("H3", 4, 1), Far()]);
        Assert.Equal(Orders(Build(Enemy("H1", 8, 5))), Orders(Build(Enemy("H1", 8, 5, hitPoints: 4, tu: 7, loaded: 0))));
    }

    /// <summary>
    /// Une unité jamais vue ne transparaît pas : H9 absent, au loin, ou caché dans le champ de P1 derrière un bloc plein. Elle
    /// n'est jamais dite perdue.
    /// </summary>
    [Fact]
    public void Twins_AnEnemyNeverSeen_ChangesNoMessage()
    {
        BattleState Build(params BattleUnitSetup[] hidden)
        {
            BattleState state = Start(new TacticalMapBuilder(30, 12, 1500m).Block(At(6, 7)).Build(),
                [Fighter("P1", Side.Player, 2, 5, Direction.E), Enemy("H1", 8, 5), Enemy("H3", 4, 1), .. hidden]);
            Assert.Null(Bases(state, Side.Player, "H9"));
            return state;
        }

        string alone = Orders(Build());
        Assert.Equal(alone, Orders(Build(Far())));
        Assert.Equal(alone, Orders(Build(Enemy("H9", 8, 8))));
    }

    // ------------------------------------------------------------------------------------------------
    // Profil de distance (mandat LOT-1W-T1b-R1, point 3)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un même tableau fourni aux deux modes, puis modifié entre l'aperçu et le tir : aperçu et résolution restent ceux du
    /// profil d'origine (à 3 cases, 60 + 10 = 70 en instantané, 60 + 15 + 10 = 85 en visé, pleine exposition), et deux armes
    /// égales le restent.
    /// </summary>
    [Theory]
    [InlineData(FireMode.Snap, 70)]
    [InlineData(FireMode.Aimed, 85)]
    public void ASharedProfileArray_ChangedAfterThePreview_DoesNotChangeTheShot(FireMode mode, int chance)
    {
        DistancePoint[] supplied = [new(3, 10), new(6, 0)];
        Weapon Rifle(DistancePoint[] profile) => Weapon.ServiceRifle with
        {
            Snap = Weapon.ServiceRifle.Snap with { DistanceProfile = profile },
            Aimed = Weapon.ServiceRifle.Aimed with { DistanceProfile = profile },
        };
        Weapon rifle = Rifle(supplied);
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 2, 5, Direction.E, profile: Infantry with { Combat = new CombatProfile(30, rifle) }), Enemy("H1", 5, 5), Far()]);
        ShotPreview before = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);
        Assert.Equal(chance, before.Plan!.Chance);

        supplied[0] = new DistancePoint(3, -60);

        Assert.Equal(Rifle([new(3, 10), new(6, 0)]), rifle);
        Assert.Equal(before.Plan, BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode).Plan);
        ShotResult hit = BattleRules.OrderShot(Scripted(state, chance, 100), Id("P1"), Id("H1"), mode);
        Assert.True(hit.Hit, hit.Message);
        Assert.False(BattleRules.OrderShot(Scripted(state, chance + 1), Id("P1"), Id("H1"), mode).Hit);
    }
}
