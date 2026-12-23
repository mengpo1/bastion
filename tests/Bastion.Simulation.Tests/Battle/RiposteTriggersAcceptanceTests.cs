using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.RiposteKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Outils des tests d'acceptation indépendants de la riposte (<c>MEC-0008</c>, T4a). Terrain courant : carte ouverte de
/// 30 × 12 cases, vue de 12 cases, champ de 90°. Situation de base : P1 en (2,5) face à l'est et H1 en (8,5) face à l'ouest,
/// à 6 cases, se voient. H9, au loin, dos tourné et sans TU, évite que la mort d'un Hostile termine la bataille.
/// </summary>
internal static class RiposteKit
{
    /// <summary>Tirage qui manque toujours : aucune chance de ces tests n'atteint 100 %.</summary>
    public const int Miss = 100;

    /// <summary>Tirage qui touche toute chance non nulle.</summary>
    public const int Hit = 1;

    public static BattleUnitSetup P1(
        Direction facing = Direction.E, Posture posture = Posture.Standing, int tu = 60, int loaded = 5, int hitPoints = 30, int recovery = 0) =>
        Fighter("P1", Side.Player, 2, 5, facing, posture, hitPoints: hitPoints, loaded: loaded, tu: tu, recovery: recovery);

    public static BattleUnitSetup H1(
        Direction facing = Direction.W, int tu = 60, int loaded = 10, int hitPoints = 30, int dexterity = 3, int perception = 3) =>
        Fighter("H1", Side.Hostile, 8, 5, facing, hitPoints: hitPoints, loaded: loaded, tu: tu, dexterity: dexterity, perception: perception);

    public static BattleUnitSetup Far() => Fighter("H9", Side.Hostile, 28, 11, Direction.E, tu: 0);

    /// <summary>Bataille sur la carte ouverte, H9 ajouté, tirages tous manqués (le nombre consommé reste lisible par <see cref="Draws"/>).</summary>
    public static BattleState Field(params BattleUnitSetup[] units) => AllMiss(Start(Open(30, 12), [.. units, Far()]));

    public static BattleState Field(DeclaredKnowledge[] declared, params BattleUnitSetup[] units) =>
        AllMiss(Start(Open(30, 12), [.. units, Far()], declared));

    public static BattleState AllMiss(BattleState state) => Scripted(state, Enumerable.Repeat(Miss, 200).ToArray());

    /// <summary>« H1&gt;P1 » manqué, « H1&gt;P1! » touché ; « R: » devant une riposte.</summary>
    public static string Text(IEnumerable<ShotReport> shots) =>
        string.Join(" ", shots.Select(shot => $"{(shot.IsRiposte ? "R:" : string.Empty)}{shot.Shooter}>{shot.Target}{(shot.Hit ? "!" : string.Empty)}"));

    public static int TuOf(BattleState state, string id) => Own(state, id).Resources!.Tu;

    public static UnitActionResult Kneel(BattleState state, string id = "P1") => Take(state, Posture.Kneeling, id);

    public static UnitActionResult Take(BattleState state, Posture posture, string id = "P1")
    {
        UnitActionResult result = BattleRules.ChangePosture(state, Id(id), posture);
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    public static ReloadResult Reload(BattleState state, string id = "P1")
    {
        ReloadResult result = BattleRules.OrderReload(state, Id(id));
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    public static ShotResult Shoot(BattleState state, string shooter, string target, FireMode mode = FireMode.Snap)
    {
        ShotResult result = BattleRules.OrderShot(state, Id(shooter), Id(target), mode);
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    public static WalkResult Walk(BattleState state, string id, int column, int row)
    {
        WalkResult result = BattleRules.OrderWalk(state, Id(id), At(column, row));
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    public static UnitActionResult Turn(BattleState state, string id, Direction orientation)
    {
        UnitActionResult result = BattleRules.Rotate(state, Id(id), orientation);
        Assert.True(result.Accepted, result.Message);
        return result;
    }

    public static BattleProgress End(BattleState state)
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(state);
        Assert.True(progress.Accepted, progress.Message);
        return progress;
    }

    /// <summary>Change l'état réel d'une unité hors des règles et recalcule la perception : outil des tests jumeaux.</summary>
    public static BattleState Alter(BattleState state, string id, Func<BattleUnit, BattleUnit> change)
    {
        var units = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == Id(id) ? change(unit) : unit));
        return state.WithKnowledge(units, state.Obstructions, Perception.Compute(state.Map, units));
    }

    /// <summary>Tout ce que montre la vue du Joueur : unités connues avec sources et état, unités propres en détail.</summary>
    public static string PlayerView(BattleState state) =>
        string.Join(" | ", state.ViewOf(Side.Player).Units.Select(unit => $"{Describe(unit)}[{string.Join(",", unit.Bases)}]"));
}

/// <summary>
/// Tests d'acceptation indépendants de la riposte : déclencheurs et pas de découverte (<c>MEC-0008</c>, M8-C18 ; critères
/// « T4a » de la section 17, lignes « Déclencheurs » et « Pas de découverte »).
/// </summary>
public class RiposteTriggersAcceptanceTests
{
    /// <summary>
    /// Un pas exécuté déclenche un contrôle dans chacun des trois modes (debout 4 TU, à genou 6, couché 8) : H1 riposte une
    /// fois, pour 15 TU et une cartouche, sur la position d'après le pas.
    /// </summary>
    [Theory]
    [InlineData(Posture.Standing, 56)]
    [InlineData(Posture.Kneeling, 54)]
    [InlineData(Posture.Prone, 52)]
    public void AStep_InEachMode_TriggersOneCheck(Posture posture, int tuAfter)
    {
        WalkResult walk = Walk(Field(P1(posture: posture), H1()), "P1", 3, 5);
        Assert.Equal("R:H1>P1", Text(Assert.Single(walk.Steps).Ripostes.Shots));
        Assert.Equal(At(3, 5), Own(walk.State, "P1").Position);
        Assert.Equal((tuAfter, 45), (TuOf(walk.State, "P1"), TuOf(walk.State, "H1")));
        Assert.Equal(9, Own(walk.State, "H1").Combat!.LoadedRounds);
        Assert.Equal(1, Draws(walk.State));
    }

    [Theory]
    [InlineData(Posture.Kneeling)]
    [InlineData(Posture.Prone)]
    public void APostureChange_TriggersOneCheck(Posture posture)
    {
        UnitActionResult action = Take(Field(P1(), H1()), posture);
        Assert.Equal("R:H1>P1", Text(action.Ripostes.Shots));
        Assert.Equal((posture, 45), (Own(action.State, "P1").Posture, TuOf(action.State, "H1")));
        Assert.Equal(1, Draws(action.State));
    }

    /// <summary>
    /// Un tir, sans rotation (P1 face à l'est) ou avec rotation nécessaire (face au nord, H1 déclaré), déclenche un seul
    /// contrôle, après la résolution du tir : premier tirage pour P1, second pour la riposte.
    /// </summary>
    [Theory]
    [InlineData(Direction.E, 0)]
    [InlineData(Direction.N, 1)]
    public void AShot_WithOrWithoutRotation_TriggersOneCheck_AfterItsResolution(Direction facing, int eighths)
    {
        BattleState state = Scripted(Field([Declare(Side.Player, "H1")], P1(facing), H1()), Hit, 100, Miss);
        ShotResult shot = Shoot(state, "P1", "H1");
        Assert.Equal(eighths, shot.Preview.Plan!.RotationEighths);
        Assert.True(shot.Hit);
        Assert.Equal("R:H1>P1", Text(shot.Ripostes.Shots));
        Assert.Equal(18, Own(shot.State, "H1").Combat!.HitPoints);
        Assert.Equal((45 - eighths, 45), (TuOf(shot.State, "P1"), TuOf(shot.State, "H1")));
        Assert.Equal(3, Draws(shot.State));
    }

    [Fact]
    public void AReload_TriggersOneCheck()
    {
        ReloadResult reload = Reload(Field(P1(), H1()));
        Assert.Equal("R:H1>P1", Text(reload.Ripostes.Shots));
        Assert.Equal((48, 45), (TuOf(reload.State, "P1"), TuOf(reload.State, "H1")));
        Assert.Equal(1, Draws(reload.State));
    }

    /// <summary>Une rotation volontaire simple ne déclenche rien, alors que toutes les autres conditions sont réunies.</summary>
    [Fact]
    public void AVoluntaryRotation_TriggersNothing()
    {
        UnitActionResult turn = Turn(Field(P1(), H1()), "P1", Direction.NE);
        Assert.Empty(turn.Ripostes.Shots);
        Assert.Equal(0, Draws(turn.State));
        Assert.Equal(60, TuOf(turn.State, "H1"));
        Assert.Equal("R:H1>P1", Text(Kneel(turn.State).Ripostes.Shots)); // jumeau : la même situation permet la riposte
    }

    /// <summary>
    /// Une action refusée ne déclenche rien : posture déjà prise ou sans place (N1, caché, sur les futurs pieds de P1),
    /// marche hors de la zone, premier pas bloqué par N1, tir sans cartouche, rechargement d'un chargeur plein.
    /// </summary>
    [Theory]
    [InlineData("posture inchangée")]
    [InlineData("posture bloquée")]
    [InlineData("marche refusée")]
    [InlineData("pas bloqué")]
    [InlineData("tir refusé")]
    [InlineData("rechargement refusé")]
    public void ARefusedAction_TriggersNothing(string action)
    {
        bool behind = action == "posture bloquée";
        BattleState state = Field(
            P1(loaded: action == "tir refusé" ? 0 : 10),
            H1(),
            Civil("N1", behind ? 1 : 2, behind ? 5 : 6, Direction.E));
        Assert.Null(Bases(state, Side.Player, "N1"));
        BattleState after;
        RiposteOutcome ripostes;
        switch (action)
        {
            case "posture inchangée":
            case "posture bloquée":
                UnitActionResult posture = BattleRules.ChangePosture(state, Id("P1"), behind ? Posture.Prone : Posture.Standing);
                Assert.Equal(behind ? ActionRefusal.Blocked : ActionRefusal.Unchanged, posture.ActionRefusal);
                (after, ripostes) = (posture.State, posture.Ripostes);
                break;
            case "marche refusée":
                WalkResult refused = BattleRules.OrderWalk(state, Id("P1"), At(29, 0));
                Assert.False(refused.Accepted);
                Assert.Empty(refused.Steps);
                (after, ripostes) = (refused.State, RiposteOutcome.None);
                break;
            case "pas bloqué":
                WalkResult blocked = Walk(state, "P1", 2, 6);
                Assert.Equal(At(2, 5), Own(blocked.State, "P1").Position);
                Assert.Equal("Obstruction", Bases(blocked.State, Side.Player, "N1"));
                Assert.All(blocked.Steps, step => Assert.Empty(step.Ripostes.Shots));
                Assert.Null(blocked.Interruption);
                (after, ripostes) = (blocked.State, RiposteOutcome.None);
                break;
            case "tir refusé":
                ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Snap);
                Assert.False(shot.Accepted);
                (after, ripostes) = (shot.State, shot.Ripostes);
                break;
            default:
                ReloadResult reload = BattleRules.OrderReload(state, Id("P1"));
                Assert.Equal(ReloadRefusal.MagazineFull, reload.ReloadRefusal);
                (after, ripostes) = (reload.State, reload.Ripostes);
                break;
        }

        Assert.Empty(ripostes.Shots);
        Assert.Empty(ripostes.Lines);
        Assert.Equal(0, Draws(after));
        Assert.Equal((60, 60), (TuOf(after, "P1"), TuOf(after, "H1")));
    }

    /// <summary>
    /// Aucune cascade (RA-B8, M8-I08), dans les deux phases : P2, plein de TU, voit H1 riposter sur P1 et ne tire pas ; H2,
    /// qui n'a que 29 TU, donc aucun tir à lui (M8-C22), voit P1 riposter sur H1 et ne tire pas.
    /// </summary>
    [Fact]
    public void ARiposte_NeverTriggersAnother()
    {
        UnitActionResult action = Kneel(Field(P1(), Fighter("P2", Side.Player, 2, 7, Direction.E), H1()));
        Assert.Equal("R:H1>P1", Text(action.Ripostes.Shots));
        Assert.Equal(60, TuOf(action.State, "P2"));

        BattleProgress progress = End(Field(P1(tu: 40), H1(tu: 39), Fighter("H2", Side.Hostile, 8, 7, Direction.W, tu: 29)));
        Assert.Equal("H1>P1 R:P1>H1", Text(progress.Shots));
        Assert.Equal((25, 29), (TuOf(progress.State, "P1"), TuOf(progress.State, "H2")));
    }

    /// <summary>
    /// Une fin de phase ne déclenche rien, ni pour H1 (29 TU : il peut riposter, mais la réserve lui interdit tout tir à lui),
    /// à la fin de la phase Joueur, ni pour P2 (60 TU) à la fin de la phase Hostile.
    /// </summary>
    [Fact]
    public void TheEndOfAPhase_TriggersNothing()
    {
        BattleState state = Field(P1(tu: 14), Fighter("P2", Side.Player, 2, 7, Direction.E), H1(tu: 29));
        BattleProgress progress = End(state);
        Assert.Empty(progress.Shots);
        Assert.Equal(0, Draws(progress.State));
        Assert.Equal("R:H1>P1", Text(Kneel(state).Ripostes.Shots)); // jumeau : H1 pouvait riposter
    }

    // ------------------------------------------------------------------------------------------------
    // Pas de découverte
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P1, face au nord, marche vers l'est : son premier pas lui fait découvrir H1, qui le voyait déjà. Aucune riposte, que la
    /// marche s'interrompe (destination plus loin) ou que ce pas soit le dernier ; l'action suivante est exposée.
    /// </summary>
    [Theory]
    [InlineData(5)]
    [InlineData(3)]
    public void TheDiscoveryStep_ProvokesNoRiposte_EvenLast_ButTheNextActionDoes(int destination)
    {
        BattleState state = Field(P1(Direction.N), H1());
        Assert.Null(Bases(state, Side.Player, "H1"));
        Assert.NotNull(Bases(state, Side.Hostile, "P1"));
        WalkResult walk = Walk(state, "P1", destination, 5);
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.Equal(["H1"], step.Sighted.Select(unit => unit.Id.Value));
        Assert.Empty(step.Ripostes.Shots);
        Assert.Equal(0, Draws(walk.State));
        Assert.Equal(destination == 3 ? null : WalkInterruptionCause.Discovery, walk.Interruption?.Cause);

        Assert.Equal("R:H1>P1", Text(Kneel(walk.State).Ripostes.Shots));
        Assert.Equal("R:H1>P1", Text(Walk(walk.State, "P1", 4, 5).Steps[0].Ripostes.Shots));
    }

    /// <summary>
    /// Le pas de découverte n'expose à aucune riposte, même d'un ennemi déjà connu : H1 est déclaré, H2 est découvert. Jumeau :
    /// H2 déclaré aussi, rien n'est découvert, H1 et H2 ripostent.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheDiscoveryStep_ExemptsTheActorFromEveryReactor(bool secondKnown)
    {
        DeclaredKnowledge[] declared = secondKnown ? [Declare(Side.Player, "H1"), Declare(Side.Player, "H2")] : [Declare(Side.Player, "H1")];
        WalkResult walk = Walk(Field(declared, P1(Direction.N), H1(), Fighter("H2", Side.Hostile, 8, 6, Direction.W)), "P1", 3, 5);
        Assert.Equal(secondKnown ? "R:H1>P1 R:H2>P1" : string.Empty, Text(walk.Steps[0].Ripostes.Shots));
    }

    /// <summary>
    /// Voir un civil inconnu n'est pas une découverte (« une unité ennemie consciente ») : le pas reste exposé.
    /// </summary>
    [Fact]
    public void SightingANeutral_IsNotADiscovery()
    {
        WalkResult walk = Walk(Field([Declare(Side.Player, "H1")], P1(Direction.N), H1(), Civil("N1", 7, 6, Direction.E)), "P1", 3, 5);
        Assert.Contains("N1", walk.Steps[0].Sighted.Select(unit => unit.Id.Value));
        Assert.Equal("R:H1>P1", Text(walk.Steps[0].Ripostes.Shots));
    }

    /// <summary>
    /// Revoir une unité mémorisée n'est pas une découverte (M8-C16) : P1 voit H1, se tourne vers le nord (H1 n'est plus que
    /// mémorisé), puis fait un pas vers l'est qui le lui montre de nouveau : H1 riposte.
    /// </summary>
    [Fact]
    public void SeeingARememberedEnemyAgain_IsNotADiscovery()
    {
        BattleState turned = Turn(Field(P1(), H1()), "P1", Direction.N).State;
        Assert.Equal("Memory", Bases(turned, Side.Player, "H1"));
        WalkResult walk = Walk(turned, "P1", 4, 5);
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.Empty(step.Sighted);
        Assert.Equal("R:H1>P1", Text(step.Ripostes.Shots));
        Assert.Equal(WalkInterruptionCause.Riposte, walk.Interruption!.Cause);
    }

    /// <summary>
    /// Seul le pas est exempté (IC-05-A) : se lever derrière un muret de 1 000 mm fait découvrir H1, qui riposte ; un tir dont
    /// la rotation fait découvrir H2 expose aux ripostes de H1 et de H2.
    /// </summary>
    [Fact]
    public void APostureOrAShotThatDiscoversAnEnemy_StillTriggers()
    {
        BattleState prone = AllMiss(Start(new TacticalMapBuilder(30, 12, 1500m).Block(At(3, 5), 1000).Build(), [P1(posture: Posture.Prone), H1(), Far()]));
        Assert.Null(Bases(prone, Side.Player, "H1"));
        UnitActionResult rise = Take(prone, Posture.Standing);
        Assert.Equal(["H1"], rise.Sighted.Select(unit => unit.Id.Value));
        Assert.Equal("R:H1>P1", Text(rise.Ripostes.Shots));

        BattleState armed = Field([Declare(Side.Player, "H1")], P1(Direction.N), H1(), Fighter("H2", Side.Hostile, 8, 3, Direction.W));
        Assert.Null(Bases(armed, Side.Player, "H2"));
        ShotResult shot = Shoot(armed, "P1", "H1");
        Assert.Equal(["H2"], shot.Sighted.Select(unit => unit.Id.Value));
        Assert.Equal("R:H1>P1 R:H2>P1", Text(shot.Ripostes.Shots));
    }
}
