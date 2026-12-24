using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants du contrôleur Hostile, de l'issue et du déterminisme (<c>MEC-0008</c>, M8-C07,
/// M8-C10, M8-C12, M8-C13, M8-I03 ; mandat LOT-1W, §12, §14, §15 et §18 « IA et issue », « Déterminisme ») : ordre
/// canonique, choix de la cible et du mode, rechargements, immobilité, tirs à 0 %, absence d'action après la mort,
/// contrôles jumeaux de non-fuite des deux côtés, victoire, défaite prioritaire, Neutres ignorés, commandes refusées après
/// la fin, parties rejouées identiques.
/// </summary>
public class CombatHostileAcceptanceTests
{
    private static string Reports(BattleProgress progress) =>
        string.Join(" ; ", progress.Shots.Select(shot => $"{shot.Turn}:{shot.Shooter}>{shot.Target}{(shot.Hit ? "!" : "-")}"));

    private static BattleProgress End(BattleState state)
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(state);
        Assert.True(progress.Accepted, progress.Message);
        return progress;
    }

    // ------------------------------------------------------------------------------------------------
    // Ordre, cible, mode
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ordre canonique (M8-C10) : trois Hostiles, donnés au scénario dans le désordre (H3, H1, H2), connaissant P1 par
    /// déclaration, un tir visé chacun : les tirs sont restitués dans l'ordre H1, H2, H3.
    /// </summary>
    [Fact]
    public void Hostiles_ActInCanonicalOrder()
    {
        BattleState state = Scripted(Start(Scenario(Open(20, 8),
        [
            Fighter("P1", Side.Player, 1, 3, Direction.E, tu: 0),
            Fighter("H3", Side.Hostile, 12, 1, Direction.W, tu: 39),
            Fighter("H1", Side.Hostile, 12, 3, Direction.W, tu: 39),
            Fighter("H2", Side.Hostile, 12, 5, Direction.W, tu: 39),
        ], [Declare(Side.Hostile, "P1")])), 100, 100, 100);
        Assert.Equal("1:H1>P1- ; 1:H2>P1- ; 1:H3>P1-", Reports(End(state)));
    }

    /// <summary>
    /// Choix de la cible (M8-C10) : (a) à chance égale (67 %, à portée efficace, exposition complète), la plus proche : P2 à
    /// 6 cases, où le profil de courte portée est nul (T1b, M8-C15), plutôt que P1 à 8 ; (b) à chance et distance égales (√26 cases), l'ordre canonique : P1 ; (c) la meilleure
    /// chance prime sur la distance : P1, à genou à 4 cases derrière un bloc de 1 000 mm, n'expose que la tranche haute
    /// (3/18, (67 + 25 × 2/3) × 3/18 = 13,94 → 14 %, profil de courte portée compris) ; P2, à √68 ≈ 8,2 cases, est entièrement exposé (67 %) : P2.
    /// </summary>
    [Theory]
    [InlineData("a")]
    [InlineData("b")]
    [InlineData("c")]
    public void TargetChoice_BestChance_ThenNearest_ThenCanonical(string situation)
    {
        TacticalMap map = situation == "c" ? new TacticalMapBuilder(14, 10, 1500m).Block(At(7, 5), 1000).Build() : Open(14, 10);
        BattleUnitSetup hostile = Fighter("H1", Side.Hostile, 10, 5, Direction.W, dexterity: 2, tu: 39);
        (BattleUnitSetup p1, BattleUnitSetup p2, string expected) = situation switch
        {
            "a" => (Fighter("P1", Side.Player, 2, 5, Direction.E, tu: 0), Fighter("P2", Side.Player, 4, 5, Direction.E, tu: 0), "P2"),
            "b" => (Fighter("P1", Side.Player, 5, 4, Direction.E, tu: 0), Fighter("P2", Side.Player, 5, 6, Direction.E, tu: 0), "P1"),
            _ => (Fighter("P1", Side.Player, 6, 5, Direction.E, Posture.Kneeling, tu: 0), Fighter("P2", Side.Player, 2, 7, Direction.E, tu: 0), "P2"),
        };
        if (situation == "c")
        {
            Assert.Equal(3, ExposureOracle.Count(map, hostile, Direction.W, p1));
            Assert.Equal(18, ExposureOracle.Count(map, hostile, Direction.W, p2));
            Assert.Equal(14, ChanceOracle.Experimental(2, 3, FireMode.Aimed, 16, 3));
            Assert.Equal(67, ChanceOracle.Experimental(2, 3, FireMode.Aimed, 68, 18));
        }

        BattleState state = Scripted(Start(map, [p1, p2, hostile], Declare(Side.Hostile, "P1"), Declare(Side.Hostile, "P2")), 100);
        Assert.Equal($"1:H1>{expected}-", Reports(End(state)));
    }

    /// <summary>
    /// Mode (M8-C10, réserve de 15 TU de M8-C22) : tir visé tant que les TU le permettent, sinon instantané ; tirs répétés
    /// tant qu'il reste une cible et les TU d'un tir, réserve gardée. 39 TU : un visé (15 restantes) ; 38 : un instantané (23) ;
    /// 54 : un visé puis un instantané (15) ; 29 : aucun tir. P1, sans TU, ne riposte pas.
    /// </summary>
    [Theory]
    [InlineData(39, 1, 15, 9)]
    [InlineData(38, 1, 23, 9)]
    [InlineData(54, 2, 15, 8)]
    [InlineData(29, 0, 29, 10)]
    public void Mode_IsAimedWhileAffordable_ThenSnap(int tu, int shots, int tuAfter, int rounds)
    {
        BattleState state = Scripted(Start(Open(14, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, tu: 0), Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: tu)],
            Declare(Side.Hostile, "P1")), 100, 100);
        BattleProgress progress = End(state);
        Assert.Equal(shots, progress.Shots.Count);
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal(tuAfter, h1.Resources!.Tu);
        Assert.Equal(rounds, h1.Combat!.LoadedRounds);
    }

    /// <summary>
    /// Les Neutres ne sont jamais visés (M8-C10, M8-C12) : un civil connu, à 2 cases de H1, est ignoré ; H1 tire sur P1, à
    /// 8 cases. Le Joueur ne peut pas viser le civil non plus.
    /// </summary>
    [Fact]
    public void Neutrals_AreNeverTargeted()
    {
        BattleState state = Scripted(Start(Open(14, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E, tu: 0),
            Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: 39),
            Civil("N1", 7, 2, Direction.E),
        ], Declare(Side.Hostile, "P1")), 100);
        Assert.NotNull(Bases(state, Side.Hostile, "N1"));
        Assert.Equal(ShotRefusal.NotEnemy, BattleRules.PreviewShot(state, Id("P1"), Id("N1"), FireMode.Aimed).ShotRefusal);
        Assert.Equal("1:H1>P1-", Reports(End(state)));
    }

    /// <summary>
    /// Une cible dont la rotation nécessaire est bloquée sur la vue du camp est écartée : H1 couché en (5,4), face au nord ;
    /// P1 plein est à 3 cases exigerait un huitième horaire, balayé par les pieds dans le bloc connu (4,5) ; P2 plein nord, à
    /// 4 cases, est dans le champ : H1 tire sur P2, bien que P1 soit plus proche et de meilleure chance (T1b, M8-C15).
    /// </summary>
    [Fact]
    public void ATargetBehindAKnownBlockedRotation_IsDiscarded()
    {
        BattleState state = Scripted(Start(new TacticalMapBuilder(12, 8, 1500m).Block(At(4, 5)).Build(),
        [
            Fighter("P1", Side.Player, 8, 4, Direction.W, tu: 0),
            Fighter("P2", Side.Player, 5, 0, Direction.S, tu: 0),
            Fighter("H1", Side.Hostile, 5, 4, Direction.N, Posture.Prone, dexterity: 2, tu: 39),
        ], Declare(Side.Hostile, "P1"), Declare(Side.Hostile, "P2")), 100);
        Assert.Equal("1:H1>P2-", Reports(End(state)));
        Assert.Equal(Direction.N, Own(End(state).State, "H1").Orientation);
    }

    /// <summary>
    /// Tir à 0 % (mandat §14 et §19 : comportement à observer, la doctrine ne l'interdit pas) : H1, Dex 1 et Per 1, à 25
    /// cases de P1 : 59 − 60 = −1, borné à 0. H1 tire quand même, un tir visé puis un instantané, qui manquent
    /// même au tirage 1, et consomment deux cartouches ; il lui reste 21 TU : recharger entamerait sa réserve de 15 TU (M8-C22), il ne recharge pas.
    /// </summary>
    [Fact]
    public void Hostiles_ShootAtZeroPercent_ObservedBehaviour()
    {
        BattleState state = Scripted(Start(Open(30, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E), Fighter("H1", Side.Hostile, 26, 2, Direction.W, dexterity: 1, perception: 1, tu: 60)],
            Declare(Side.Hostile, "P1")), 1, 1);
        BattleProgress progress = End(state);
        Assert.Equal("1:H1>P1- ; 1:H1>P1-", Reports(progress));
        Assert.Equal(8, Own(progress.State, "H1").Combat!.LoadedRounds);
        Assert.Equal(new[] { 10, 10 }, Own(progress.State, "H1").Combat!.SpareMagazines.ToArray());
        Assert.Equal(21, Own(progress.State, "H1").Resources!.Tu);
        Assert.Equal(30, Own(progress.State, "P1").Combat!.HitPoints);
    }

    // ------------------------------------------------------------------------------------------------
    // Rechargement de l'IA
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Rechargement (M8-C10) : (a) chargeur vidé en cours d'activation : tir (24), rechargement (12), puis plus aucun tir, qui
    /// entamerait la réserve de 15 TU (M8-C22) ; avec 75 TU, tir, rechargement, tir ; vide au départ : rechargement (12), puis tir
    /// (24) ; (b) vide
    /// sans réserve : aucune action ; (c) sans cible, chargeur partiel et réserve plus pleine : rechargement en fin
    /// d'activation ; (d) après un tir, 27 TU restantes : rechargement en fin d'activation, réserve gardée ; (e) réserve moins pleine :
    /// aucun rechargement. Sans ennemi connu (c, e), H1 tourne le dos à P1 et ne le connaît pas.
    /// </summary>
    [Theory]
    [InlineData("a", 1, new[] { 10 }, 60, true, 1, 10, new int[0], 24)]
    [InlineData("a, 75 TU", 1, new[] { 10 }, 75, true, 2, 9, new int[0], 15)]
    [InlineData("a, vide au départ", 0, new[] { 10 }, 60, true, 1, 9, new int[0], 24)]
    [InlineData("b", 0, new int[0], 60, true, 0, 0, new int[0], 60)]
    [InlineData("c", 5, new[] { 10 }, 60, false, 0, 10, new[] { 5 }, 48)]
    [InlineData("d", 5, new[] { 10 }, 51, true, 1, 10, new[] { 4 }, 15)]
    [InlineData("e", 5, new[] { 3 }, 60, false, 0, 5, new[] { 3 }, 60)]
    public void Reload_WhenEmpty_AndAtTheEndOfTheActivation(
        string situation, int loaded, int[] spares, int tu, bool knowsPlayer, int shots, int roundsAfter, int[] sparesAfter, int tuAfter)
    {
        _ = situation;
        BattleState state = Scripted(Start(Scenario(Open(14, 5),
            [
                Fighter("P1", Side.Player, 1, 2, Direction.E, tu: 0),
                Fighter("H1", Side.Hostile, 9, 2, knowsPlayer ? Direction.W : Direction.E, loaded: loaded, spares: spares)
                    with
                { Resources = new UnitResources(Math.Max(60, tu), 0, 100, 0, tu, 100) },
            ],
            knowsPlayer ? [Declare(Side.Hostile, "P1")] : [])), 100, 100);
        Assert.Equal(knowsPlayer, Bases(state, Side.Hostile, "P1") is not null);
        BattleProgress progress = End(state);
        Assert.Equal(shots, progress.Shots.Count);
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal(roundsAfter, h1.Combat!.LoadedRounds);
        Assert.Equal(sparesAfter, h1.Combat.SpareMagazines.ToArray());
        Assert.Equal(tuAfter, h1.Resources!.Tu);
    }

    /// <summary>
    /// Fin d'activation après un tir refusé (M8-C10 : « en fin d'activation, s'il lui reste les TU et que sa réserve
    /// contient un chargeur plus plein que celui engagé », recharger). H1 couché en (5,4), face au nord, 5 cartouches,
    /// réserve [10], 60 TU ; P1, déclaré, au sud-est (rotation de deux huitièmes horaires) ; N1, civil inconnu du camp
    /// Hostile, en (4,4), à l'ouest, sur le passage des pieds. Le tir est refusé par le contrôle réel de la rotation, N1 est
    /// révélé au camp Hostile par obstruction ; il ne reste aucune cible (un Neutre n'en est pas une), et la fin
    /// d'activation recharge (60 TU, réserve plus pleine). (Version d'origine : P3 du Joueur à la place de N1 ; adaptée par
    /// le coordinateur quand le contrôleur a continué avec la cible révélée, voir le test suivant.)
    /// </summary>
    [Fact]
    public void EndOfActivationReload_AlsoFollowsARefusedShot()
    {
        BattleState state = Scripted(Start(Open(14, 8),
        [
            Fighter("P1", Side.Player, 12, 6, Direction.W, tu: 0),
            Civil("N1", 4, 4, Direction.W),
            Fighter("H1", Side.Hostile, 5, 4, Direction.N, Posture.Prone, loaded: 5, spares: [10], tu: 60),
        ], Declare(Side.Hostile, "P1")));
        Assert.Null(Bases(state, Side.Hostile, "N1"));
        BattleProgress progress = End(state);
        Assert.Empty(progress.Shots);
        Assert.Equal("Obstruction", Bases(progress.State, Side.Hostile, "N1"));
        Assert.Equal(Direction.N, Own(progress.State, "H1").Orientation);
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((10, 48), (h1.Combat!.LoadedRounds, h1.Resources!.Tu));
    }

    /// <summary>
    /// Suite d'une activation après un tir refusé (M8-C10 : « il continue tant qu'il a une cible et les TU d'un tir » ;
    /// mandat §14 : aucune boucle sur une action refusée). Même position, mais l'unité cachée sur le passage des pieds est
    /// P3, du Joueur : révélée par obstruction, elle devient une cible ; H1 tire sur elle (un tir visé puis un instantané,
    /// réserve de 15 TU gardée, M8-C22, manqués par les tirages imposés 100 ; Dextérité 2, dont la chance à courte portée reste sous 100 %, T1b, M8-C15). P1 n'est plus retenu parce que sa rotation, à sens unique, est désormais connue bloquée par P3
    /// (le test suivant traite d'une cible qui redevient possible). Un tirage de plus lèverait une exception.
    /// </summary>
    [Fact]
    public void ARefusedShot_DoesNotEndTheActivation_TheRevealedTargetIsShot()
    {
        BattleState state = Scripted(Start(Open(14, 8),
        [
            Fighter("P1", Side.Player, 12, 6, Direction.W, tu: 0),
            Fighter("P3", Side.Player, 4, 4, Direction.W, tu: 0),
            Fighter("H1", Side.Hostile, 5, 4, Direction.N, Posture.Prone, loaded: 5, spares: [10], tu: 60, dexterity: 2),
        ], Declare(Side.Hostile, "P1")), 100, 100);
        BattleProgress progress = End(state);
        Assert.Equal(["P3", "P3"], progress.Shots.Select(shot => shot.Target.Value));
        Assert.All(progress.Shots, shot => Assert.False(shot.Hit));
        Assert.Contains("Obstruction", Bases(progress.State, Side.Hostile, "P3"));
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal(3, h1.Combat!.LoadedRounds);
        Assert.Equal([10], h1.Combat.SpareMagazines);
        Assert.InRange(h1.Resources!.Tu, 15, 26); // Réserve gardée (M8-C22) ; un rechargement de 12 TU l'entamerait.
        Assert.Equal(2, Draws(progress.State));
    }

    /// <summary>
    /// Même cible reprise après un refus (cas du relecteur indépendant ; M8-C10 « il continue tant qu'il a une cible »,
    /// M8-C06). H1 couché, tête en (5,4), face à l'est (corps vers l'ouest), 60 TU ; P1, déclaré au camp Hostile, plein
    /// ouest en (0,4) : il faut trois huitièmes dans un sens ou dans l'autre (SO ou NO), égalité départagée sur la
    /// connaissance du camp, les deux sens étant libres pour lui. N1, civil inconnu du camp Hostile, en (5,3) : les pieds
    /// le heurtent en tournant dans le sens horaire (ils passent au nord), pas dans le sens antihoraire (ils passent au
    /// sud). Le premier essai est refusé et révèle N1 par obstruction ; le sens horaire devient connu bloqué, le tir vers NO
    /// redevient possible et H1 le fait : 3 + 24 TU, puis un tir instantané (15 TU), 18 TU restantes, trop peu pour un
    /// autre tir ou un rechargement, réserve de 15 TU gardée (M8-C22). Tirages imposés 100 (manqués) ; aucun tirage avant le
    /// premier tir accepté.
    /// </summary>
    [Fact]
    public void ARefusedShot_TheSameTargetIsRetriedInTheOtherSenseOnceTheBlockerIsRevealed()
    {
        BattleState state = Scripted(Start(Open(14, 9),
        [
            Fighter("P1", Side.Player, 0, 4, Direction.E, tu: 0),
            Civil("N1", 5, 3, Direction.N),
            Fighter("H1", Side.Hostile, 5, 4, Direction.E, Posture.Prone, tu: 60),
        ], Declare(Side.Hostile, "P1")), 100, 100);
        BattleProgress progress = End(state);
        Assert.Equal(["P1", "P1"], progress.Shots.Select(shot => shot.Target.Value));
        Assert.All(progress.Shots, shot => Assert.False(shot.Hit));
        Assert.Contains("Obstruction", Bases(progress.State, Side.Hostile, "N1")); // vu aussi, une fois H1 tourné vers NO
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((Direction.NW, 18, 8), (h1.Orientation, h1.Resources!.Tu, h1.Combat!.LoadedRounds));
        Assert.Equal(2, Draws(progress.State));
    }

    // ------------------------------------------------------------------------------------------------
    // Immobilité, mort, informations du camp
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Immobilité (M8-C10) : sur six tours où le Joueur ne fait rien, les Hostiles gardent case et posture ; leur
    /// orientation ne change que s'ils ont tiré dans la phase.
    /// </summary>
    [Fact]
    public void Hostiles_NeverMoveNorChangePosture()
    {
        BattleState state = Start(Scenario(Open(24, 12),
        [
            Fighter("P1", Side.Player, 2, 2, Direction.E, recovery: 60),
            Fighter("P2", Side.Player, 2, 8, Direction.E, Posture.Kneeling, recovery: 60),
            Fighter("H1", Side.Hostile, 12, 3, Direction.N, recovery: 60),
            Fighter("H2", Side.Hostile, 13, 9, Direction.E, Posture.Kneeling, recovery: 60),
            Fighter("H3", Side.Hostile, 14, 6, Direction.S, Posture.Prone, recovery: 60),
            Fighter("H4", Side.Hostile, 22, 0, Direction.E, recovery: 60),
        ], [Declare(Side.Hostile, "P1"), Declare(Side.Hostile, "P2")], seed: 424242));
        for (int turn = 0; turn < 6 && state.Status != BattleStatus.Ended; turn++)
        {
            BattleProgress progress = End(state);
            foreach (string id in new[] { "H1", "H2", "H3", "H4" })
            {
                KnownUnit before = Own(state, id);
                KnownUnit after = Own(progress.State, id);
                if (after.Condition != UnitCondition.ConsciousFit)
                {
                    continue;
                }

                Assert.Equal((before.Position, before.Posture), (after.Position, after.Posture));
                if (!progress.Shots.Any(shot => shot.Shooter.Value == id))
                {
                    Assert.Equal(before.Orientation, after.Orientation);
                }
            }

            state = progress.State;
        }
    }

    /// <summary>
    /// Un Hostile mort n'agit plus (M8-C08) : P1 tue H1 (60 TU, qui le connaît par la vue) ; dans la phase Hostile, seul H2,
    /// dont les TU ne reviennent qu'à l'entrée de sa phase, tire. Une unité du Joueur morte ne reçoit plus d'ordre.
    /// </summary>
    [Fact]
    public void ADeadUnit_NeverActsAgain()
    {
        BattleState state = Scripted(Start(Open(14, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E, tu: 24),
            Fighter("P2", Side.Player, 1, 4, Direction.E, hitPoints: 6, tu: 0),
            Fighter("H1", Side.Hostile, 6, 2, Direction.W, hitPoints: 6, tu: 60),
            Fighter("H2", Side.Hostile, 12, 4, Direction.W, tu: 0, recovery: 39),
        ], Declare(Side.Player, "H1"), Declare(Side.Hostile, "P2")), 1, 50, 1, 50);
        ShotResult kill = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(kill.TargetKilled);
        BattleProgress progress = End(kill.State);
        Assert.Equal("1:H2>P2!", Reports(progress));
        Assert.True(progress.Shots[0].Killed);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.OrderShot(progress.State, Id("P2"), Id("H2"), FireMode.Snap).Refusal);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.OrderReload(progress.State, Id("P2")).Refusal);
    }

    /// <summary>
    /// Contrôle jumeau de non-fuite de l'IA (M8-C12) : deux états qui ne diffèrent que par P9, unité du Joueur inconnue du
    /// camp Hostile (à 13 cases de H1, hors de sa portée visuelle, non déclarée), entièrement exposée et meilleure cible
    /// (57 % contre 14 % pour P1, à genou derrière un bloc de 1 000 mm). H1 fait exactement les mêmes choix dans les deux
    /// états : même cible (P1), mêmes tirs, même état final de H1 et même vue du camp Hostile.
    /// </summary>
    [Fact]
    public void Twins_TheHostileControllerIgnoresAnUnknownPlayerUnit()
    {
        TacticalMap map = new TacticalMapBuilder(20, 10, 1500m).Block(At(14, 5), 1000).Build();
        BattleUnitSetup[] common =
        [
            Fighter("P1", Side.Player, 13, 5, Direction.E, Posture.Kneeling, tu: 0),
            Fighter("H1", Side.Hostile, 17, 5, Direction.W, dexterity: 2, tu: 60),
        ];
        BattleUnitSetup p9 = Fighter("P9", Side.Player, 4, 2, Direction.E, tu: 0);
        // P9 à (−13 ; −3) cases de H1 : √178 ≈ 13,342 ; 67 − 3 × 3,342 ≈ 56,97 → 57 %. P1 à 4 cases, 3 points sur 18 : 14 % (T1b, M8-C15).
        Assert.Equal(57, ChanceOracle.Experimental(2, 3, FireMode.Aimed, 178, 18));
        Assert.Equal(3, ExposureOracle.Count(map, common[1], Direction.W, common[0]));
        BattleState with = Scripted(Start(map, [.. common, p9], Declare(Side.Hostile, "P1")), 100, 100);
        BattleState without = Scripted(Start(map, common, Declare(Side.Hostile, "P1")), 100, 100);
        Assert.Null(Bases(with, Side.Hostile, "P9"));
        Assert.Equal(18, ExposureOracle.Count(map, common[1], Direction.W, p9));

        BattleProgress a = End(with);
        BattleProgress b = End(without);
        Assert.Equal("1:H1>P1- ; 1:H1>P1-", Reports(a));
        Assert.Equal(Reports(b), Reports(a));
        Assert.Equal(Describe(Own(b.State, "H1")), Describe(Own(a.State, "H1")));
        Assert.Equal(ObservationKit.Known(b.State, Side.Hostile), ObservationKit.Known(a.State, Side.Hostile));
    }

    /// <summary>
    /// Contrôle jumeau de non-fuite côté Joueur (M6-C16, M8-C03) : deux états qui ne diffèrent que par H9, Hostile inconnu
    /// du Joueur placé sur la ligne de tir de P1 vers H1 (à 14 cases de P1, hors de sa portée visuelle). Aperçus, refus,
    /// messages, résultat du tir (même graine), vue du Joueur et compte rendu de la phase Hostile sont identiques.
    /// </summary>
    [Fact]
    public void Twins_NothingThePlayerReceivesDependsOnAnUnknownHostile()
    {
        BattleUnitSetup[] common =
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 21, 2, Direction.W, tu: 0),
        ];
        BattleUnitSetup h9 = Fighter("H9", Side.Hostile, 15, 2, Direction.N, tu: 0);
        BattleState with = Start(Scenario(Open(24, 5), [.. common, h9], [Declare(Side.Player, "H1")], seed: 77));
        BattleState without = Start(Scenario(Open(24, 5), common, [Declare(Side.Player, "H1")], seed: 77));
        Assert.Null(Bases(with, Side.Player, "H9"));

        foreach (string target in new[] { "H1", "H9", "H8" })
        {
            foreach (FireMode mode in new[] { FireMode.Snap, FireMode.Aimed })
            {
                Assert.Equal(BattleRules.PreviewShot(without, Id("P1"), Id(target), mode).Message, BattleRules.PreviewShot(with, Id("P1"), Id(target), mode).Message);
            }
        }

        ShotResult a = BattleRules.OrderShot(with, Id("P1"), Id("H1"), FireMode.Aimed);
        ShotResult b = BattleRules.OrderShot(without, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.Equal(b.Message, a.Message);
        Assert.Equal((b.Roll, b.Intensity, b.Damage), (a.Roll, a.Intensity, a.Damage));
        Assert.Equal(Views(b.State).Split(" | ")[0], Views(a.State).Split(" | ")[0]);
        Assert.Equal(BattleRules.OrderShot(b.State, Id("P1"), Id("H9"), FireMode.Snap).Message, BattleRules.OrderShot(a.State, Id("P1"), Id("H9"), FireMode.Snap).Message);

        BattleProgress pa = End(a.State);
        BattleProgress pb = End(b.State);
        Assert.Equal(pb.Message, pa.Message);
        Assert.Equal(pb.Shots, pa.Shots);
        Assert.Equal(pb.EventsVisibleTo(Side.Player), pa.EventsVisibleTo(Side.Player));
        Assert.Equal(Views(pb.State).Split(" | ")[0], Views(pa.State).Split(" | ")[0]);
    }

    // ------------------------------------------------------------------------------------------------
    // Issue de la bataille
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Victoire (M8-C13) : P1 tue H1, seul Hostile apte (H2 est conscient mais inapte, N1 neutre vivant) : victoire,
    /// bataille terminée ; toute commande est ensuite refusée « bataille terminée ».
    /// </summary>
    [Fact]
    public void Victory_WhenNoHostileIsFit_ThenEveryCommandIsRefused()
    {
        BattleUnitSetup unfit = Fighter("H2", Side.Hostile, 12, 0, Direction.W, tu: 0) with { Condition = UnitCondition.ConsciousUnfit };
        BattleState state = Scripted(Start(Open(14, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 6, 2, Direction.W, hitPoints: 6, tu: 0),
            unfit,
            Civil("N1", 12, 4, Direction.W),
        ], Declare(Side.Player, "H1")), 1, 50);
        ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(shot.TargetKilled);
        AssertEnded(shot.State, BattleOutcome.Victory);
    }

    /// <summary>
    /// Défaite (M8-C13) : H1 tue P1, seule unité apte du Joueur (P2 est inapte) ; la phase Hostile s'arrête aussitôt : H2,
    /// qui connaît P2, ne tire pas. Défaite, bataille terminée, commandes refusées.
    /// </summary>
    [Fact]
    public void Defeat_WhenNoPlayerUnitIsFit_StopsTheHostilePhase()
    {
        BattleUnitSetup unfit = Fighter("P2", Side.Player, 1, 4, Direction.E) with { Condition = UnitCondition.ConsciousUnfit };
        BattleState state = Scripted(Start(Open(14, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E, hitPoints: 6),
            unfit,
            Fighter("H1", Side.Hostile, 8, 2, Direction.W, tu: 39),
            Fighter("H2", Side.Hostile, 9, 4, Direction.W, tu: 39),
            Civil("N1", 12, 0, Direction.W),
        ], Declare(Side.Hostile, "P1"), Declare(Side.Hostile, "P2")), 1, 50);
        BattleProgress progress = End(state);
        Assert.Equal("1:H1>P1!", Reports(progress));
        AssertEnded(progress.State, BattleOutcome.Defeat);
        Assert.Equal(39, Own(progress.State, "H2").Resources!.Tu);
        Assert.Equal(BattleRules.OutcomeMessage(BattleOutcome.Defeat), progress.Message);
    }

    /// <summary>
    /// Défaite prioritaire en cas d'élimination simultanée (M8-C13) : en T1, un tir ne tue qu'une unité et la création exige
    /// des combattants aptes dans les deux camps, de sorte que la situation n'est pas atteignable par les commandes ; elle
    /// est vérifiée sur la règle de l'issue elle-même, avec un Neutre apte qui n'y change rien.
    /// </summary>
    [Fact]
    public void Defeat_PrevailsOnSimultaneousElimination()
    {
        BattleUnit Dead(string id, Side side) =>
            Unit(Fighter(id, side, 1, 1, Direction.E) with { Condition = UnitCondition.Dead, Posture = Posture.Prone, Body = Infantry.Prone.Body });
        Assert.Equal(BattleOutcome.Defeat, Casualties.OutcomeOf([Dead("P1", Side.Player), Dead("H1", Side.Hostile), Unit(Civil("N1", 3, 3, Direction.N))]));
        Assert.Equal(BattleOutcome.Victory, Casualties.OutcomeOf([Unit(Fighter("P1", Side.Player, 1, 1, Direction.E)), Dead("H1", Side.Hostile)]));
        Assert.Null(Casualties.OutcomeOf([Unit(Fighter("P1", Side.Player, 1, 1, Direction.E)), Unit(Fighter("H1", Side.Hostile, 3, 3, Direction.E))]));
    }

    /// <summary>La création exige au moins un combattant apte dans les camps Joueur et Hostile (mandat §15).</summary>
    [Fact]
    public void Creation_RequiresAFitCombatantOnBothSides()
    {
        BattleCreation creation = BattleRules.Create(Scenario(Open(10, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 6, 2, Direction.W) with { Condition = UnitCondition.ConsciousUnfit },
        ]));
        Assert.False(creation.Succeeded);
        Assert.Contains(creation.Errors, error => error.Code == BattleSetupErrorCode.NoFitCombatant);
    }

    private static void AssertEnded(BattleState state, BattleOutcome outcome)
    {
        Assert.Equal(outcome, state.Outcome);
        Assert.Equal(BattleStatus.Ended, state.Status);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Aimed).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.OrderReload(state, Id("P1")).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.OrderWalk(state, Id("P1"), At(2, 2)).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.Rotate(state, Id("P1"), Direction.S).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.ChangePosture(state, Id("P1"), Posture.Kneeling).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.EndPlayerPhase(state).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.ComputeReachableZone(state, Id("P1")).Refusal);
        Assert.Same(state, BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed).State);
    }

    // ------------------------------------------------------------------------------------------------
    // Déterminisme (M8-C07, M8-I03)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Partie rejouée : même scénario, même graine, mêmes ordres (tirs du Joueur, rechargement, marche, fins de phase sur
    /// plusieurs tours) : comptes rendus, tirs Hostiles, vues des trois camps et issue identiques. Avec une autre graine, la
    /// partie diffère (au moins un tirage).
    /// </summary>
    [Fact]
    public void AReplayedBattle_IsIdentical()
    {
        Assert.Equal(Play(20261214), Play(20261214));
        Assert.NotEqual(Play(20261214), Play(7));

        static string Play(ulong seed)
        {
            BattleState state = Start(Scenario(Open(20, 10),
            [
                Fighter("P1", Side.Player, 2, 2, Direction.E, recovery: 60),
                Fighter("P2", Side.Player, 2, 6, Direction.E, recovery: 60),
                Fighter("H1", Side.Hostile, 11, 2, Direction.W, recovery: 60),
                Fighter("H2", Side.Hostile, 12, 7, Direction.W, Posture.Kneeling, recovery: 60),
            ], [], seed: seed));
            var log = new List<string>();
            for (int turn = 0; turn < 5 && state.Status != BattleStatus.Ended; turn++)
            {
                foreach ((string shooter, string target) in new[] { ("P1", "H1"), ("P2", "H2"), ("P1", "H2") })
                {
                    ShotResult shot = BattleRules.OrderShot(state, Id(shooter), Id(target), FireMode.Snap);
                    log.Add(shot.Message);
                    state = shot.State;
                }

                ReloadResult reload = BattleRules.OrderReload(state, Id("P2"));
                log.Add(reload.Message);
                state = reload.State;
                BattleProgress progress = BattleRules.EndPlayerPhase(state);
                log.Add(progress.Message);
                log.AddRange(progress.Shots.Select(shot => shot.Message));
                state = progress.State;
                log.Add(Views(state));
            }

            log.Add($"{state.Status} {state.Outcome}");
            return string.Join("\n", log);
        }
    }

    /// <summary>
    /// Mêmes état et ordre donnent le même résultat : l'état est immuable, un même ordre rejoué sur le même état rend le
    /// même tirage, et l'état d'entrée n'est pas modifié.
    /// </summary>
    [Fact]
    public void TheSameOrderOnTheSameState_GivesTheSameResult()
    {
        BattleState state = Start(Scenario(Open(14, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E), Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: 0)],
            [Declare(Side.Player, "H1")], seed: 31337));
        string before = Views(state);
        ShotResult first = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        ShotResult second = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.Equal(first.Message, second.Message);
        Assert.Equal(Views(first.State), Views(second.State));
        Assert.Equal(before, Views(state));
        Assert.Equal(0, Draws(state));
    }
}
