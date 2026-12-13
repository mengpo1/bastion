using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la présentation ligne par ligne des messages du moteur (mandat LOT-1T v1.1, dernières
/// observations de validation, §3 : « Afficher chaque événement sur une ligne distincte » ; « Conserver les messages du
/// moteur, leur contenu et leur chronologie »). Contrat vérifié, pour <see cref="WalkResult"/> et
/// <see cref="UnitActionResult"/> : <c>Message == string.Join(" ", Lines)</c> ; <c>Lines[0]</c> est le compte rendu, sans
/// événement ; les lignes suivantes sont les événements dans l'ordre des pas (ou ceux de l'action) ; chaque événement de
/// marche commence par « Pas n : » (n = rang du pas + 1) et ne contient qu'une phrase ; le message d'un pas est le message de
/// MEC-0003 suivi de ses événements, chacun précédé d'une espace.
/// </summary>
/// <remarks>
/// Les situations (refus, suspension, ordre complet, découvertes à plusieurs pas, interruption, pas à deux événements,
/// actions acceptées, refusées, sans effet) sont construites ici, données fixées explicitement ; les pas où surviennent les
/// événements sont déduits de la portée (18 000 mm, distance en trois dimensions de l'œil au point visé le plus proche) et
/// du champ de 90°, calculs donnés en commentaire.
/// </remarks>
public class MessageLinesAcceptanceTests
{
    private static readonly System.Text.RegularExpressions.Regex StepEventPrefix = new(@"Pas \d+ : ");

    private static UnitProfile Infantry() =>
        new(
            "fantassin",
            new PostureShape(new UnitBody(600m, 600m, 1800m), 1650),
            new PostureShape(new UnitBody(600m, 600m, 1200m), 1050),
            new PostureShape(new UnitBody(600m, 1800m, 500m, -750m), 350, 750),
            FieldOfViewDegrees: 90,
            ViewRangeMm: 18000,
            RotationTuPerEighth: 1,
            new PostureCosts(
                new StepCost(4, 0), new StepCost(4, 0), new StepCost(8, 0), new StepCost(8, 0), new StepCost(4, 0), new StepCost(4, 0)));

    private static BattleUnitSetup Unit(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit)
    {
        UnitProfile profile = Infantry();
        return new BattleUnitSetup(
            new UnitId(id), side, condition, posture, new GridPosition(column, row), orientation, profile.ShapeOf(posture).Body,
            new UnitResources(60, 0, 100, 0, 60, 100), profile);
    }

    private static BattleState Start(TacticalMap map, params BattleUnitSetup[] units)
    {
        BattleCreation creation = BattleRules.Create(
            new BattleScenario(map, units, new SideRelations("j-h", "j-n", "h-n"), [], [], MovementRules.Initial));
        Assert.True(creation.Succeeded, string.Join(" | ", creation.Errors.Select(error => error.Message)));
        BattleProgress begun = BattleRules.Begin(creation.State!);
        Assert.True(begun.Accepted, begun.Refusal.ToString());
        return begun.State;
    }

    private static TacticalMap Open(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    /// <summary>Une seule phrase : un seul point, final, et aucun saut de ligne.</summary>
    private static void AssertOneSentence(string sentence)
    {
        Assert.EndsWith(".", sentence);
        Assert.Equal(1, sentence.Count(character => character == '.'));
        Assert.DoesNotContain('\n', sentence);
    }

    /// <summary>Contrat de présentation d'un ordre de marche ; rend la liste des événements, dans l'ordre des lignes.</summary>
    private static List<string> AssertWalkLines(WalkResult walk)
    {
        Assert.NotEmpty(walk.Lines);
        Assert.Equal(string.Join(" ", walk.Lines), walk.Message);
        Assert.DoesNotMatch(StepEventPrefix, walk.Lines[0]);
        Assert.All(walk.Lines, line => Assert.DoesNotContain('\n', line));

        List<string> events = walk.Steps.SelectMany(step => step.Events).ToList();
        Assert.Equal(events, walk.Lines.Skip(1));
        foreach (WalkStepReport step in walk.Steps)
        {
            Assert.Equal(step.Outcome.Message + string.Concat(step.Events.Select(sentence => " " + sentence)), step.Message);
            foreach (string sentence in step.Events)
            {
                Assert.StartsWith($"Pas {step.Index + 1} : ", sentence);
                AssertOneSentence(sentence);
                Assert.DoesNotContain(sentence, walk.Lines[0]);
            }
        }

        return events;
    }

    /// <summary>Contrat de présentation d'une action d'unité.</summary>
    private static void AssertActionLines(UnitActionResult result)
    {
        Assert.NotEmpty(result.Lines);
        Assert.Equal(string.Join(" ", result.Lines), result.Message);
        Assert.Equal(result.Events, result.Lines.Skip(1));
        Assert.All(result.Lines, line => Assert.DoesNotContain('\n', line));
        foreach (string sentence in result.Events)
        {
            AssertOneSentence(sentence);
            Assert.DoesNotContain(sentence, result.Lines[0]);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Ordres de marche
    // ------------------------------------------------------------------------------------------------

    /// <summary>Ordre refusé (destination hors de la carte, donc hors de la zone ; unité inconnue) : une seule ligne.</summary>
    [Fact]
    public void RefusedWalk_HasASingleLine_TheReport()
    {
        BattleState state = Start(Open(6, 6), Unit("P", Side.Player, 2, 2, Direction.E));
        foreach (WalkResult walk in new[]
        {
            BattleRules.OrderWalk(state, new UnitId("P"), new GridPosition(10, 10)),
            BattleRules.OrderWalk(state, new UnitId("X"), new GridPosition(3, 2)),
        })
        {
            Assert.False(walk.Accepted);
            Assert.Empty(walk.Steps);
            AssertWalkLines(walk);
            Assert.Single(walk.Lines);
        }
    }

    /// <summary>
    /// Ordre dans une bataille suspendue : le seul Joueur est conscient inapte, aucun camp n'a d'unité apte ; la première
    /// entrée en phase suspend la bataille, et l'ordre est refusé sur une ligne.
    /// </summary>
    [Fact]
    public void WalkInASuspendedBattle_HasASingleLine()
    {
        BattleState state = Start(Open(6, 6), Unit("P", Side.Player, 2, 2, Direction.E, condition: UnitCondition.ConsciousUnfit));
        Assert.Equal(BattleStatus.Suspended, state.Status);
        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("P"), new GridPosition(3, 2));
        Assert.Equal(BattleCommandRefusal.Suspended, walk.Refusal);
        AssertWalkLines(walk);
        Assert.Single(walk.Lines);
        Assert.Contains(BattleRules.SuspendedMessage, walk.Lines[0]);
    }

    /// <summary>Ordre complet en terrain dégagé, sans autre unité : aucun événement, une seule ligne.</summary>
    [Fact]
    public void CompletedWalkWithoutEvent_HasASingleLine()
    {
        BattleState state = Start(Open(6, 6), Unit("P", Side.Player, 1, 2, Direction.E));
        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("P"), new GridPosition(3, 2));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal(2, walk.Steps.Count);
        Assert.Null(walk.Interruption);
        Assert.Empty(AssertWalkLines(walk));
        Assert.Single(walk.Lines);
    }

    /// <summary>
    /// Découvertes à plusieurs pas, dont un pas à deux événements. Carte 24 × 7 ; P debout face N en (0, 3), œil à 1 650 mm ;
    /// NA, Neutre debout en (0, 0), visible au départ (droit devant, à 4 500 mm). P marche vers (4, 3) : quatre pas vers l'est.
    /// <list type="bullet">
    /// <item>Pas 1 (P en (1, 3), x = 1 500, désormais face E) : NA, en arrière (dx &lt; 0), sort du champ ; N1, Neutre debout
    /// en (13, 3), coin le plus proche à x = 19 200 : 17 700² + 300² + 150² = 313 402 500 ≤ 324 000 000, repéré. Deux
    /// événements.</item>
    /// <item>Pas 3 (x = 4 500) : N2, Neutre debout en (15, 3), coin à 22 200 : dx = 17 700, repéré (au pas 2, dx = 19 200,
    /// hors de portée).</item>
    /// <item>Pas 4 (x = 6 000) : C1, Hostile mort couché face W en (16, 3), ancré par la tête (de x = 23 850, 150 mm devant
    /// le centre de sa case, à x = 25 650), coin à 23 850, dessus à 500 : 17 850² + 300² + 1 150² = 320 035 000, repéré (au
    /// pas 3, dx = 19 350, hors de portée).</item>
    /// </list>
    /// Ni un Neutre ni un corps n'interrompt la marche : quatre pas, cinq lignes, dans l'ordre des pas.
    /// </summary>
    [Fact]
    public void WalkWithDiscoveriesAtSeveralSteps_ListsOneEventPerLine_InStepOrder()
    {
        BattleState state = Start(
            Open(24, 7),
            Unit("P", Side.Player, 0, 3, Direction.N),
            Unit("NA", Side.Neutral, 0, 0, Direction.S),
            Unit("N1", Side.Neutral, 13, 3, Direction.W),
            Unit("N2", Side.Neutral, 15, 3, Direction.W),
            Unit("C1", Side.Hostile, 16, 3, Direction.W, Posture.Prone, UnitCondition.Dead));
        Assert.Contains(state.ViewOf(Side.Player).Units, unit => unit.Id == new UnitId("NA"));

        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("P"), new GridPosition(4, 3));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Null(walk.Interruption);
        Assert.Equal(4, walk.Steps.Count);
        List<string> events = AssertWalkLines(walk);

        Assert.Equal([2, 0, 1, 1], walk.Steps.Select(step => step.Events.Count));
        Assert.Equal(5, walk.Lines.Count);
        Assert.Contains(walk.Steps[0].Events, sentence => sentence.Contains("N1", StringComparison.Ordinal));
        Assert.Contains(walk.Steps[0].Events, sentence => sentence.Contains("NA", StringComparison.Ordinal));
        Assert.Contains("N2", walk.Steps[2].Events.Single(), StringComparison.Ordinal);
        Assert.Contains("C1", walk.Steps[3].Events.Single(), StringComparison.Ordinal);
        Assert.Equal(["Pas 1", "Pas 1", "Pas 3", "Pas 4"], events.Select(sentence => sentence[..5]));
    }

    /// <summary>
    /// Ordre interrompu : P debout face E en (0, 3) marche vers (5, 3) ; H, Hostile debout face W en (14, 3), coin le plus
    /// proche à x = 20 700. Au pas 1 (x = 1 500), dx = 19 200 : hors de portée ; au pas 2 (x = 3 000), dx = 17 700 :
    /// 313 402 500 ≤ 324 000 000, H est repéré avec trois pas restants : interruption après le pas 2. La première ligne porte
    /// l'interruption, la seconde le repérage.
    /// </summary>
    [Fact]
    public void InterruptedWalk_PutsTheInterruptionInTheReport_AndTheSightingOnItsOwnLine()
    {
        BattleState state = Start(
            Open(20, 7),
            Unit("P", Side.Player, 0, 3, Direction.E),
            Unit("H", Side.Hostile, 14, 3, Direction.W));
        WalkResult walk = BattleRules.OrderWalk(state, new UnitId("P"), new GridPosition(5, 3));
        Assert.True(walk.Accepted, walk.Message);
        Assert.NotNull(walk.Interruption);
        Assert.Equal(1, walk.Interruption!.StepIndex);
        Assert.Equal(2, walk.Steps.Count);
        List<string> events = AssertWalkLines(walk);
        Assert.Equal(2, walk.Lines.Count);
        Assert.Contains(walk.Interruption.Message, walk.Lines[0], StringComparison.Ordinal);
        Assert.StartsWith("Pas 2 : ", events.Single());
        Assert.Contains("H", events.Single(), StringComparison.Ordinal);
    }

    // ------------------------------------------------------------------------------------------------
    // Actions d'unité
    // ------------------------------------------------------------------------------------------------

    /// <summary>Action acceptée sans événement (s'agenouiller en terrain dégagé) : une seule ligne.</summary>
    [Fact]
    public void AcceptedActionWithoutEvent_HasASingleLine()
    {
        BattleState state = Start(Open(6, 6), Unit("P", Side.Player, 2, 2, Direction.E));
        UnitActionResult result = BattleRules.ChangePosture(state, new UnitId("P"), Posture.Kneeling);
        Assert.True(result.Accepted, result.Message);
        AssertActionLines(result);
        Assert.Empty(result.Events);
        Assert.Single(result.Lines);
    }

    /// <summary>
    /// Action acceptée avec repérage : P debout face N en (2, 4) ne voit pas H, debout en (6, 4), plein est (hors du champ de
    /// ±45° autour du nord) ; tourné vers l'est (2 TU), il le voit à 6 000 mm : deux lignes, le compte rendu puis le repérage.
    /// </summary>
    [Fact]
    public void AcceptedRotationWithSighting_PutsTheSightingOnItsOwnLine()
    {
        BattleState state = Start(
            Open(9, 9),
            Unit("P", Side.Player, 2, 4, Direction.N),
            Unit("H", Side.Hostile, 6, 4, Direction.W));
        Assert.DoesNotContain(state.ViewOf(Side.Player).Units, unit => unit.Id == new UnitId("H"));
        UnitActionResult result = BattleRules.Rotate(state, new UnitId("P"), Direction.E);
        Assert.True(result.Accepted, result.Message);
        Assert.Contains(result.Sighted, unit => unit.Id == new UnitId("H"));
        AssertActionLines(result);
        Assert.Equal(2, result.Lines.Count);
        Assert.Contains("H", result.Lines[1], StringComparison.Ordinal);
    }

    /// <summary>
    /// Refusée faute de place : P debout face E en (2, 2), case infranchissable (1, 2), derrière lui ; couché, ancré par la
    /// tête, il irait à 1 650 mm derrière le centre (x = 1 350), au-delà du bord de la case (750) : refus, une seule ligne.
    /// La première rédaction plaçait la case infranchissable devant P, en (3, 2), quand le gabarit couché s'étendait de 900 mm
    /// de part et d'autre du centre ; ancré par la tête, il ne dépasse plus que de 150 mm devant, sans atteindre (3, 2).
    /// </summary>
    [Fact]
    public void ActionRefusedForLackOfRoom_HasASingleLine()
    {
        TacticalMap map = new TacticalMapBuilder(6, 6, 1500m).Block(new GridPosition(1, 2)).Build();
        BattleState state = Start(map, Unit("P", Side.Player, 2, 2, Direction.E));
        UnitActionResult result = BattleRules.ChangePosture(state, new UnitId("P"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, result.ActionRefusal);
        AssertActionLines(result);
        Assert.Single(result.Lines);
    }

    /// <summary>
    /// Refusée faute de place, avec révélation : P debout face N en (4, 4) (y ∈ [5 700, 6 300]) ; H, Hostile couché face S
    /// en (4, 6), ancré par la tête (y ∈ [7 350, 9 150] : tête 150 mm au sud du centre de sa case, pieds 1 650 mm au nord),
    /// derrière P, hors de son champ et sans contact (1 050 mm d'écart) : caché. Couché face N, ancré par la tête, P irait
    /// jusqu'à y = 7 650 (ses pieds, 1 650 mm derrière le centre de sa case) : chevauchement de 300 mm avec H, refus et
    /// révélation par obstruction ; deux lignes. La première rédaction plaçait H en (4, 5), quand le gabarit couché s'étendait
    /// de 900 mm de part et d'autre du centre ; ancré par la tête, H y chevaucherait P debout (y ∈ [5 850, 7 650]), ce que la
    /// création refuse.
    /// </summary>
    [Fact]
    public void ActionRefusedByAHiddenUnit_PutsTheRevelationOnItsOwnLine()
    {
        BattleState state = Start(
            Open(9, 9),
            Unit("P", Side.Player, 4, 4, Direction.N),
            Unit("H", Side.Hostile, 4, 6, Direction.S, Posture.Prone));
        Assert.DoesNotContain(state.ViewOf(Side.Player).Units, unit => unit.Id == new UnitId("H"));
        UnitActionResult result = BattleRules.ChangePosture(state, new UnitId("P"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, result.ActionRefusal);
        Assert.Contains(result.RevealedByObstruction, unit => unit.Id == new UnitId("H"));
        AssertActionLines(result);
        Assert.Equal(2, result.Lines.Count);
        Assert.Contains("H", result.Lines[1], StringComparison.Ordinal);
    }

    /// <summary>Sans effet (posture ou orientation déjà acquise) et commande refusée (unité inconnue) : une seule ligne.</summary>
    [Fact]
    public void UnchangedOrRefusedCommand_HasASingleLine()
    {
        BattleState state = Start(Open(6, 6), Unit("P", Side.Player, 2, 2, Direction.E));
        foreach (UnitActionResult result in new[]
        {
            BattleRules.ChangePosture(state, new UnitId("P"), Posture.Standing),
            BattleRules.Rotate(state, new UnitId("P"), Direction.E),
            BattleRules.RotateToward(state, new UnitId("P"), new GridPosition(2, 2)),
            BattleRules.ChangePosture(state, new UnitId("X"), Posture.Prone),
        })
        {
            Assert.False(result.Accepted);
            AssertActionLines(result);
            Assert.Single(result.Lines);
        }
    }
}
