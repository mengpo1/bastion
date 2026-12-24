using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.RiposteKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la riposte : phase Hostile, réserve et révélation (<c>MEC-0008</c>, M8-C10, M8-C20 à
/// M8-C22, section 4 ; arbitrages A1, A2 et A4 du mandat de T4a ; critères « T4a », lignes « Réciprocité », « Révélation du
/// réacteur » et « Réserve des Hostiles »).
/// </summary>
public class RiposteHostilePhaseAcceptanceTests
{
    // ------------------------------------------------------------------------------------------------
    // Réciprocité
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Les soldats ripostent aux tirs Hostiles avec les TU gardés, un contrôle par tir, et la restitution suit l'ordre de
    /// résolution. H1 (60) : visé (36), instantané (21) ; P1 (60) riposte aux deux (30). Sous 15 TU, P1 ne riposte pas.
    /// </summary>
    [Theory]
    [InlineData(60, "H1>P1 R:P1>H1 H1>P1 R:P1>H1", 30)]
    [InlineData(14, "H1>P1 H1>P1", 14)]
    public void Soldiers_AnswerHostileShots_WithTheTuTheyKept(int tu, string expected, int tuAfter)
    {
        BattleProgress progress = End(Field(P1(tu: tu), H1()));
        Assert.Equal(expected, Text(progress.Shots));
        Assert.Equal((tuAfter, 21), (TuOf(progress.State, "P1"), TuOf(progress.State, "H1")));
        Assert.Equal(progress.Shots.Count, Draws(progress.State));
    }

    /// <summary>
    /// Ordre entrelacé à deux contre deux : chaque tir Hostile est suivi de ses ripostes, par part de TU décroissante (P2
    /// avant P1), avant l'activation suivante. Les tirages imposés suivent le même ordre : seul le cinquième tir touche.
    /// </summary>
    [Fact]
    public void Shots_AreReportedInTheOrderOfResolution()
    {
        BattleState state = Scripted(
            Field(
                P1(tu: 40), Fighter("P2", Side.Player, 2, 6, Direction.E),
                H1(tu: 39), Fighter("H2", Side.Hostile, 8, 6, Direction.W, tu: 39)),
            Miss, Miss, Miss, Miss, Hit, 100, Miss);
        BattleProgress progress = End(state);
        Assert.Equal("H1>P1 R:P2>H1 R:P1>H1 H2>P2 R:P2>H2! R:P1>H2", Text(progress.Shots));
        Assert.Equal((10, 30), (TuOf(progress.State, "P1"), TuOf(progress.State, "P2")));
        Assert.Equal(18, Own(progress.State, "H2").Combat!.HitPoints);
        Assert.All(progress.Shots, shot => Assert.Equal(1, shot.Turn));
    }

    /// <summary>Un rechargement Hostile (H1, dos tourné, chargeur vide, 26 TU) déclenche la riposte de P1, qui le voit.</summary>
    [Fact]
    public void Soldiers_AnswerAHostileReload()
    {
        BattleProgress progress = End(Field(P1(), H1(Direction.E, tu: 26, loaded: 0)));
        Assert.Equal("R:P1>H1", Text(progress.Shots));
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((14, 10), (h1.Resources!.Tu, h1.Combat!.LoadedRounds));
        Assert.Equal(45, TuOf(progress.State, "P1"));
    }

    /// <summary>
    /// Le rechargement de fin d'activation d'un chargeur entamé (H1, dos tourné, 27 TU, réserve de 15 gardée) déclenche lui
    /// aussi la riposte de P1. Jumeau : à 26 TU, H1 ne recharge pas et P1 ne riposte pas.
    /// </summary>
    [Theory]
    [InlineData(27, "R:P1>H1", 15, 10)]
    [InlineData(26, "", 26, 5)]
    public void Soldiers_AnswerAHostileReload_AtTheEndOfItsActivation(int tu, string expected, int tuAfter, int rounds)
    {
        BattleProgress progress = End(Field(P1(), H1(Direction.E, tu: tu, loaded: 5)));
        Assert.Equal(expected, Text(progress.Shots));
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((tuAfter, rounds), (h1.Resources!.Tu, h1.Combat!.LoadedRounds));
    }

    /// <summary>
    /// Un Hostile tué par une riposte cesse d'agir : H1 avait encore les TU d'un tir ; H2 joue ensuite son activation.
    /// </summary>
    [Fact]
    public void AHostileKilledByARiposte_StopsActing()
    {
        BattleState state = Scripted(
            Field(P1(tu: 40), H1(hitPoints: 6), Fighter("H2", Side.Hostile, 8, 6, Direction.W, tu: 30)), Miss, Hit, 50, Miss, Miss);
        BattleProgress progress = End(state);
        Assert.Equal("H1>P1 R:P1>H1! H2>P1 R:P1>H2", Text(progress.Shots));
        Assert.True(progress.Shots[1].Killed);
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((UnitCondition.Dead, 36, 9), (h1.Condition, h1.Resources!.Tu, h1.Combat!.LoadedRounds));
    }

    /// <summary>Un soldat tué par un tir ne riposte pas ; son équipier, qui voit le tireur, riposte.</summary>
    [Fact]
    public void ASoldierKilledByAShot_DoesNotAnswer_ButATeammateDoes()
    {
        BattleState state = Scripted(
            Field(P1(hitPoints: 6), Fighter("P2", Side.Player, 1, 6, Direction.E), H1(tu: 39)), Hit, 50, Miss);
        Assert.Equal("H1>P1! R:P2>H1", Text(End(state).Shots));
    }

    // ------------------------------------------------------------------------------------------------
    // Révélation du réacteur
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// H1 voit P1, qui lui tourne le flanc (face au nord) et ne le connaît pas. Sa riposte le révèle au Joueur (source « tir »)
    /// jusqu'à la fin de la phase Joueur en cours ; une seconde riposte la renouvelle sans en reporter l'échéance. Après la
    /// phase, H1, qui n'a pas tiré à son tour (15 TU, réserve), n'est plus connu.
    /// </summary>
    [Fact]
    public void AReactorIsRevealed_UntilTheEndOfTheCurrentPhase_AndRenewalDoesNotExtendIt()
    {
        BattleState state = Field(P1(Direction.N), H1(tu: 45));
        Assert.Null(Bases(state, Side.Player, "H1"));
        BattleState first = AllMiss(state);
        first = Alter(first, "P1", unit => unit with { Resources = unit.Resources with { Tu = 30 } });
        BattleState once = Kneel(first).State;
        Assert.Equal((30, "Shot"), (TuOf(once, "H1"), Bases(once, Side.Player, "H1")));
        UnitActionResult second = Take(once, Posture.Standing);
        Assert.Equal("R:H1>P1", Text(second.Ripostes.Shots));
        ShotReveal reveal = Assert.Single(second.State.Combat!.Reveals);
        Assert.Equal((Id("H1"), Side.Player, 1, Side.Player), (reveal.Shooter, reveal.Observer, reveal.ExpiryTurn, reveal.ExpirySide));

        BattleProgress progress = End(second.State);
        Assert.Empty(progress.Shots);
        Assert.Equal(2, progress.State.Turn);
        Assert.Null(Bases(progress.State, Side.Player, "H1"));
    }

    /// <summary>
    /// Les tirs que le réacteur fait ensuite dans sa propre phase suivent la section 4 : H1 riposte (45), puis tire en visé
    /// pendant sa phase (21) ; il reste révélé pendant toute la phase Joueur du tour 2, et plus après.
    /// </summary>
    [Fact]
    public void LaterOrdinaryShots_FollowSection4()
    {
        UnitActionResult action = Kneel(Field(P1(Direction.N), H1()));
        BattleProgress first = End(action.State);
        Assert.Equal("H1>P1", Text(first.Shots));
        Assert.Equal("Shot", Bases(first.State, Side.Player, "H1"));
        BattleProgress second = End(first.State);
        Assert.Empty(second.Shots);
        Assert.Null(Bases(second.State, Side.Player, "H1"));
    }

    /// <summary>
    /// La mort du réacteur met fin à sa révélation : P2, à 14 cases, hors de portée de vue, tue H1 révélé ; le corps, que
    /// personne ne voit, n'est plus connu du Joueur.
    /// </summary>
    [Fact]
    public void TheReactorsDeath_EndsItsRevelation()
    {
        BattleState state = Scripted(
            Field(P1(Direction.N), Fighter("P2", Side.Player, 22, 5, Direction.W), H1(hitPoints: 6)), Miss, Hit, 50);
        BattleState revealed = Kneel(state).State;
        Assert.Equal("Shot", Bases(revealed, Side.Player, "H1"));
        ShotResult shot = Shoot(revealed, "P2", "H1");
        Assert.True(shot.TargetKilled);
        Assert.Null(Bases(shot.State, Side.Player, "H1"));
    }

    /// <summary>
    /// Symétrie : P1 riposte au rechargement de H1, dos tourné ; révélé au camp Hostile pour la phase en cours, il devient la
    /// cible de H2, qui tournait le dos et joue ensuite (trois huitièmes de tour et un tir visé : 42 − 27 = 15). Sans H2, P1
    /// n'est plus connu du camp Hostile après cette phase. Jumeau : sans TU, P1 ne riposte pas et n'est pas visé.
    /// </summary>
    [Fact]
    public void ASoldiersRiposte_RevealsHimToTheHostiles_ForTheirPhaseOnly()
    {
        BattleUnitSetup reloading = H1(Direction.E, tu: 26, loaded: 0);
        BattleUnitSetup second = Fighter("H2", Side.Hostile, 8, 7, Direction.E, tu: 42);
        Assert.Equal("R:P1>H1 H2>P1 R:P1>H2", Text(End(Field(P1(), reloading, second)).Shots));
        Assert.Empty(End(Field(P1(tu: 14), reloading, second)).Shots);

        BattleProgress alone = End(Field(P1(), reloading));
        Assert.Equal("R:P1>H1", Text(alone.Shots));
        Assert.Null(Bases(alone.State, Side.Hostile, "P1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Réserve des Hostiles
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Réserve stricte et choix du mode (M8-C22, A2), P1 déclaré, sans TU donc sans riposte. Coûts : visé 24, instantané 15,
    /// un TU par huitième de tour (face au nord : 1 ; face à l'est : 3). Visé si le reste est d'au moins 15, sinon
    /// instantané sous la même réserve, sinon rien, pas même la rotation.
    /// </summary>
    [Theory]
    [InlineData(Direction.W, 14, 0, 14)]
    [InlineData(Direction.W, 15, 0, 15)]
    [InlineData(Direction.W, 29, 0, 29)]
    [InlineData(Direction.W, 30, 1, 15)]
    [InlineData(Direction.W, 38, 1, 23)]
    [InlineData(Direction.W, 39, 1, 15)]
    [InlineData(Direction.W, 41, 1, 17)]
    [InlineData(Direction.W, 42, 1, 18)]
    [InlineData(Direction.W, 45, 1, 21)] // visé d'abord : deux instantanés auraient laissé 15
    [InlineData(Direction.W, 54, 2, 15)]
    [InlineData(Direction.N, 30, 0, 30)]
    [InlineData(Direction.N, 31, 1, 15)]
    [InlineData(Direction.N, 39, 1, 23)]
    [InlineData(Direction.N, 40, 1, 15)]
    [InlineData(Direction.E, 30, 0, 30)]
    [InlineData(Direction.E, 32, 0, 32)]
    [InlineData(Direction.E, 33, 1, 15)]
    [InlineData(Direction.E, 38, 1, 20)]
    [InlineData(Direction.E, 41, 1, 23)]
    [InlineData(Direction.E, 42, 1, 15)]
    public void Reserve_GovernsTheShotAndItsMode_RotationIncluded(Direction facing, int tu, int shots, int tuAfter)
    {
        BattleProgress progress = End(Field([Declare(Side.Hostile, "P1")], P1(tu: 0), H1(facing, tu: tu)));
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((shots, tuAfter), (progress.Shots.Count, h1.Resources!.Tu));
        Assert.Equal(10 - shots, h1.Combat!.LoadedRounds);
        if (shots == 0)
        {
            Assert.Equal(facing, h1.Orientation);
        }
    }

    /// <summary>
    /// Chargeur vide (LF-3-A, A1) : rechargé dès 12 TU, jamais en dessous, réserve ou non ; ensuite, rien sous 15 TU, et rien
    /// qui entame la réserve au-dessus (27 : 15 restantes ; 41 : 29 ; 42 : 30, un instantané). P1, visible, est sans TU.
    /// </summary>
    [Theory]
    [InlineData(11, 11, 0, 0)]
    [InlineData(12, 0, 10, 0)]
    [InlineData(14, 2, 10, 0)]
    [InlineData(15, 3, 10, 0)]
    [InlineData(26, 14, 10, 0)]
    [InlineData(27, 15, 10, 0)]
    [InlineData(41, 29, 10, 0)]
    [InlineData(42, 15, 9, 1)]
    public void AnEmptyMagazine_MayBeReloadedBelowTheReserve_ThenNothingElse(int tu, int tuAfter, int rounds, int shots)
    {
        BattleProgress progress = End(Field(P1(tu: 0), H1(tu: tu, loaded: 0)));
        KnownUnit h1 = Own(progress.State, "H1");
        Assert.Equal((tuAfter, rounds, shots), (h1.Resources!.Tu, h1.Combat!.LoadedRounds, progress.Shots.Count));
    }

    /// <summary>
    /// Chargeur entamé (5 sur 10, réserve pleine) : rechargement en fin d'activation soumis à la réserve, avec ou sans cible
    /// (H1 face à P1 ou dos tourné).
    /// </summary>
    [Theory]
    [InlineData(12, 12, 5)]
    [InlineData(14, 14, 5)]
    [InlineData(26, 26, 5)]
    [InlineData(27, 15, 10)]
    [InlineData(29, 17, 10)]
    public void APartialMagazine_IsReloadedOnlyWithinTheReserve(int tu, int tuAfter, int rounds)
    {
        foreach (Direction facing in new[] { Direction.W, Direction.E })
        {
            BattleProgress progress = End(Field(P1(tu: 0), H1(facing, tu: tu, loaded: 5)));
            Assert.Empty(progress.Shots);
            KnownUnit h1 = Own(progress.State, "H1");
            Assert.Equal((tuAfter, rounds), (h1.Resources!.Tu, h1.Combat!.LoadedRounds));
        }
    }

    /// <summary>
    /// Aucune autre exception : pour tous les TU de 0 à 60, trois orientations et trois chargeurs, un Hostile finit sa phase
    /// avec au moins 15 TU, ou sans avoir rien dépensé, ou après le seul rechargement d'un chargeur vide. Un entrant sous 15 TU
    /// ne tire jamais.
    /// </summary>
    [Fact]
    public void Reserve_HasNoOtherException()
    {
        foreach (int loaded in new[] { 0, 5, 10 })
        {
            foreach (Direction facing in new[] { Direction.W, Direction.N, Direction.E })
            {
                for (int tu = 0; tu <= 60; tu++)
                {
                    BattleProgress progress = End(Field([Declare(Side.Hostile, "P1")], P1(tu: 0), H1(facing, tu: tu, loaded: loaded)));
                    int left = TuOf(progress.State, "H1");
                    bool emptyReload = loaded == 0 && progress.Shots.Count == 0 && left == tu - 12;
                    Assert.True(left >= 15 || left == tu || emptyReload, $"{tu} TU, chargeur {loaded}, face {facing} : reste {left}.");
                    Assert.True(tu >= 15 || progress.Shots.Count == 0, $"{tu} TU, chargeur {loaded}, face {facing} : a tiré.");
                }
            }
        }
    }

    /// <summary>
    /// Tir ordinaire à 0 % conservé (P2, IC-10-A, A2) : H1, Dextérité 1 et Perception 1, à 25 cases, tire en visé avec 39 TU et
    /// en instantané avec 30, et manque même au tirage 1.
    /// </summary>
    [Theory]
    [InlineData(39)]
    [InlineData(30)]
    public void OrdinaryShotsAtZeroPercent_AreKept(int tu)
    {
        Assert.Equal(0, ChanceOracle.Experimental(1, 1, FireMode.Aimed, 625, 18));
        BattleState state = Field(
            [Declare(Side.Hostile, "P1")],
            Fighter("P1", Side.Player, 1, 5, Direction.E),
            Fighter("H1", Side.Hostile, 26, 5, Direction.W, dexterity: 1, perception: 1, tu: tu));
        BattleProgress progress = End(Scripted(state, 1));
        Assert.Equal("H1>P1", Text(progress.Shots));
        Assert.Equal(15, TuOf(progress.State, "H1"));
    }

    /// <summary>
    /// La réserve sert à la riposte : H1 finit sa phase à 15 TU ; au tour 2, P1 (8 TU récupérés à chaque entrée de phase,
    /// 16 TU, puis 12) s'agenouille, et H1 dépense ses 15 TU.
    /// </summary>
    [Fact]
    public void TheReserve_PaysForTheNextRiposte()
    {
        BattleProgress progress = End(Field(P1(tu: 0, recovery: 8), H1(tu: 39)));
        Assert.Equal((16, 15), (TuOf(progress.State, "P1"), TuOf(progress.State, "H1")));
        UnitActionResult action = Kneel(progress.State);
        Assert.Equal("R:H1>P1", Text(action.Ripostes.Shots));
        Assert.Equal(0, TuOf(action.State, "H1"));
    }
}
