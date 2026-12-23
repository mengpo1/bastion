using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.RiposteKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de la riposte : réacteurs, tir et initiative (<c>MEC-0008</c>, M8-C19, M8-C20, M8-I08 ;
/// critères « T4a », lignes « Réacteurs » et « Initiative »). L'action de P1 est le plus souvent un rechargement (12 TU), qui
/// ne change ni sa case, ni son orientation, ni sa posture : seule la condition étudiée diffère entre les jumeaux.
/// </summary>
public class RiposteReactorsAcceptanceTests
{
    private static readonly UnitProfile FarSighted = Infantry with { ViewRangeMm = 60000 };

    // ------------------------------------------------------------------------------------------------
    // Les six conditions, isolées
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Condition 1, vue directe. H1 tourne le dos à P1, que son camp connaît autrement : vue d'un équipier (H2, sans TU),
    /// mémoire (état fabriqué, une mémoire Hostile ne survivant pas à la phase Hostile), révélation par un tir, déclaration,
    /// obstruction (état fabriqué). Aucune riposte ; jumeau, H1 seulement retourné vers P1 : une riposte.
    /// </summary>
    [Theory]
    [InlineData("équipier", "Sight")]
    [InlineData("mémoire", "Memory")]
    [InlineData("révélation", "Shot")]
    [InlineData("déclaration", "Declared")]
    [InlineData("obstruction", "Obstruction")]
    public void Condition1_OnlyTheReactorsOwnSightAllowsARiposte(string source, string basis)
    {
        BattleUnitSetup[] units = source == "équipier"
            ? [P1(), H1(Direction.E), Fighter("H2", Side.Hostile, 8, 7, Direction.W, tu: 0)]
            : [P1(), H1(Direction.E)];
        BattleState state = Field(source == "déclaration" ? [Declare(Side.Hostile, "P1")] : [], units);
        switch (source)
        {
            case "révélation":
                ShotResult shot = Shoot(state, "P1", "H1");
                Assert.Empty(shot.Ripostes.Shots);
                state = shot.State;
                break;
            case "mémoire":
                BattleState facing = Alter(state, "H1", unit => unit with { Orientation = Direction.W });
                facing = facing.WithCombat(facing.Combat!.Remember(Side.Hostile, facing.Units, facing.Perception));
                state = Alter(facing, "H1", unit => unit with { Orientation = Direction.E });
                break;
            case "obstruction":
                state = state.WithKnowledge(state.Units, [new Obstruction(Id("H1"), Id("P1"))], state.Perception);
                break;
        }

        state = AllMiss(state);
        Assert.Equal(basis, Bases(state, Side.Hostile, "P1"));
        ReloadResult blind = Reload(state);
        Assert.Empty(blind.Ripostes.Shots);
        Assert.Equal(basis, Bases(blind.State, Side.Hostile, "P1"));
        Assert.Equal((0, 60), (Draws(blind.State), TuOf(blind.State, "H1")));

        ReloadResult seen = Reload(Alter(state, "H1", unit => unit with { Orientation = Direction.W }));
        Assert.Equal("R:H1>P1", Text(seen.Ripostes.Shots));
    }

    /// <summary>
    /// Condition 1 seule en cause : H2, tourné vers P1 et avec tous ses TU, est à 15 cases, au-delà de sa vue (12 cases) mais
    /// à portée ; P1 est connu de son camp par la vue de H1, sans TU. Le tir instantané de H2 est planifiable, sans rotation
    /// et à chance non nulle ; il ne voit pas P1 lui-même : aucune riposte. Jumeau : H2 à vue longue riposte.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Condition1_APlannableShotIsNotEnough_WithoutTheReactorsOwnSight(bool farSighted)
    {
        BattleState state = AllMiss(Field(
            P1(),
            H1(tu: 0),
            Fighter("H2", Side.Hostile, 17, 5, Direction.W, profile: farSighted ? FarSighted : null)));
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        ShotPlanning.Outcome plan = ShotPlanning.Plan(state, state.Units.Single(unit => unit.Id == Id("H2")), Id("P1"), FireMode.Snap);
        Assert.Equal(ShotRefusal.None, plan.Refusal);
        Assert.Equal(0, plan.Plan!.RotationEighths);
        Assert.True(plan.Plan.Chance > 0);
        Assert.Equal(farSighted ? "R:H2>P1" : string.Empty, Text(Reload(state).Ripostes.Shots));
    }

    /// <summary>
    /// Condition 1, contact : deux volumes de 1 500 mm de côté, dans deux cases voisines, se touchent. H1, dos tourné, connaît
    /// P1 par ce seul contact et ne riposte pas.
    /// </summary>
    [Fact]
    public void Condition1_ContactIsNotSight()
    {
        UnitProfile wide = Infantry with { Standing = new PostureShape(new UnitBody(1500m, 1500m, 1800m), 1650) };
        BattleState state = Field(
            Fighter("P1", Side.Player, 2, 5, Direction.E, loaded: 5, profile: wide),
            Fighter("H1", Side.Hostile, 3, 5, Direction.E, profile: wide));
        Assert.Equal("Contact", Bases(state, Side.Hostile, "P1"));
        Assert.Empty(Reload(state).Ripostes.Shots);
        Assert.Equal("R:H1>P1", Text(Reload(Alter(state, "H1", unit => unit with { Orientation = Direction.W })).Ripostes.Shots));
    }

    /// <summary>
    /// Condition 2, exposition. P1 et H1 à genou (œil à 1 050 mm), bloc devant P1 : à 1 150 mm, H1 voit le dessus de P1
    /// (1 200 mm, point visé) mais aucun de ses points d'exposition (le plus haut à 1 100 mm) ; à 1 000 mm, il en voit.
    /// </summary>
    [Theory]
    [InlineData(1150, false)]
    [InlineData(1000, true)]
    public void Condition2_ExposureMustNotBeZero(int blockHeight, bool riposte)
    {
        TacticalMap map = new TacticalMapBuilder(30, 12, 1500m).Block(At(3, 5), blockHeight).Build();
        BattleUnitSetup actor = P1(posture: Posture.Kneeling);
        BattleUnitSetup reactor = Fighter("H1", Side.Hostile, 8, 5, Direction.W, Posture.Kneeling);
        Assert.Equal(riposte, ExposureOracle.Count(map, reactor, Direction.W, actor) > 0);
        BattleState state = AllMiss(Start(map, [actor, reactor, Far()]));
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(Reload(state).Ripostes.Shots));
    }

    /// <summary>Condition 3, portée maximale de 25 cases : H1, de vue très longue et très bon tireur, riposte à 25 cases et non à 26.</summary>
    [Theory]
    [InlineData(26, true)]
    [InlineData(27, false)]
    public void Condition3_TheActorMustBeWithinMaximumRange(int column, bool riposte)
    {
        BattleState state = Field(
            Fighter("P1", Side.Player, 1, 5, Direction.E, loaded: 5),
            Fighter("H1", Side.Hostile, column, 5, Direction.W, dexterity: 6, perception: 6, profile: FarSighted));
        Assert.Equal("Sight", Bases(state, Side.Hostile, "P1"));
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(Reload(state).Ripostes.Shots));
    }

    /// <summary>Condition 4, une cartouche dans le chargeur engagé ; la réserve pleine ne compte pas.</summary>
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void Condition4_AnEngagedRoundIsNeeded(int loaded, bool riposte)
    {
        ReloadResult reload = Reload(Field(P1(), H1(loaded: loaded)));
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(reload.Ripostes.Shots));
        Assert.Equal(0, Own(reload.State, "H1").Combat!.LoadedRounds);
    }

    /// <summary>Condition 5, 15 TU : P1 finit à 0 TU, l'initiative ne joue donc aucun rôle entre 14 et 15.</summary>
    [Theory]
    [InlineData(14, false)]
    [InlineData(15, true)]
    public void Condition5_ASnapShotMustBeAffordable(int tu, bool riposte)
    {
        ReloadResult reload = Reload(Field(P1(tu: 12), H1(tu: tu)));
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(reload.Ripostes.Shots));
        Assert.Equal(riposte ? 0 : 14, TuOf(reload.State, "H1"));
    }

    /// <summary>
    /// Condition 6, chance non nulle, pour les deux camps. Dextérité 1 et Perception 1, instantané, à découvert : 44 − 4 × 10 =
    /// 4 % à 20 cases ; 44 − 4 × 11 = 0 % à 21 cases. Réacteur Hostile pendant la phase Joueur, puis soldat pendant la phase
    /// Hostile (H1, dos tourné et chargeur vide, recharge).
    /// </summary>
    [Theory]
    [InlineData(21, 4)]
    [InlineData(22, 0)]
    public void Condition6_AZeroChanceIsExcluded_ForBothSides(int column, int chance)
    {
        Assert.Equal(chance, ChanceOracle.Experimental(1, 1, FireMode.Snap, (column - 1L) * (column - 1L), 18));
        BattleState hostileReacts = Field(
            Fighter("P1", Side.Player, 1, 5, Direction.E, loaded: 5),
            Fighter("H1", Side.Hostile, column, 5, Direction.W, dexterity: 1, perception: 1, profile: FarSighted));
        Assert.Equal("Sight", Bases(hostileReacts, Side.Hostile, "P1"));
        Assert.Equal(chance > 0 ? "R:H1>P1" : string.Empty, Text(Reload(hostileReacts).Ripostes.Shots));

        BattleProgress soldierReacts = End(Field(
            Fighter("P1", Side.Player, 1, 5, Direction.E, dexterity: 1, perception: 1, profile: FarSighted),
            Fighter("H1", Side.Hostile, column, 5, Direction.E, loaded: 0, tu: 26)));
        Assert.Equal(14, TuOf(soldierReacts.State, "H1"));
        Assert.Equal(chance > 0 ? "R:P1>H1" : string.Empty, Text(soldierReacts.Shots));
        Assert.Equal(chance > 0 ? 45 : 60, TuOf(soldierReacts.State, "P1"));
    }

    /// <summary>Seule une unité apte riposte : H1, conscient mais inapte, voit P1 et ne tire pas.</summary>
    [Fact]
    public void AnUnfitUnit_NeverReacts() =>
        Assert.Empty(Reload(Field(P1(), H1() with { Condition = UnitCondition.ConsciousUnfit })).Ripostes.Shots);

    /// <summary>
    /// Les Neutres ne ripostent jamais, à aucun des deux camps : le civil N1, même doté ici d'un fusil, de TU et de la vue de
    /// P1 et de H1, ne tire ni quand P1 agit, ni quand H1 recharge.
    /// </summary>
    [Fact]
    public void Neutrals_NeverReact()
    {
        BattleState state = Field(
            P1(tu: 14), H1(tu: 26, loaded: 0), Fighter("N1", Side.Neutral, 5, 9, Direction.N));
        Assert.Equal("Sight", Bases(state, Side.Neutral, "P1"));
        Assert.Equal("Sight", Bases(state, Side.Neutral, "H1"));
        UnitActionResult action = Kneel(state);
        Assert.Empty(action.Ripostes.Shots);
        BattleProgress progress = End(action.State);
        Assert.Equal(14, TuOf(progress.State, "H1"));
        Assert.Empty(progress.Shots);
        Assert.Equal(60, TuOf(progress.State, "N1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Le tir de riposte
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le réacteur ne pivote pas et ne change pas de posture, même s'il voit l'acteur au bord de son champ (à genou, face au
    /// nord-ouest, P1 à l'ouest) : 15 TU, une cartouche, l'énergie intacte, la réserve de chargeurs aussi.
    /// </summary>
    [Fact]
    public void TheReactor_PaysASnapShot_AndNeitherTurnsNorChangesPosture()
    {
        BattleState state = Field(P1(), Fighter("H1", Side.Hostile, 8, 5, Direction.NW, Posture.Kneeling));
        BattleState after = Reload(state).State;
        KnownUnit before = Own(state, "H1");
        KnownUnit h1 = Own(after, "H1");
        Assert.Equal((At(8, 5), Direction.NW, Posture.Kneeling), (h1.Position, h1.Orientation, h1.Posture));
        Assert.Equal(before.Resources! with { Tu = 45 }, h1.Resources);
        Assert.Equal(9, h1.Combat!.LoadedRounds);
        Assert.Equal([10, 10], h1.Combat.SpareMagazines);
    }

    /// <summary>
    /// Tir instantané ordinaire : la chance de M8-C05 et M8-C15, sans malus propre, décide du coup au pourcent près. Riposte
    /// Hostile à 6 cases (52 %, Dextérité 2) et à 3 cases (67 %, profil de courte portée) ; dégâts 12 × 150 % = 18.
    /// </summary>
    [Theory]
    [InlineData(8, 52)]
    [InlineData(5, 67)]
    public void TheRiposteChance_IsExactlyThatOfASnapShot(int column, int chance)
    {
        Assert.Equal(chance, ChanceOracle.Experimental(2, 3, FireMode.Snap, (column - 2L) * (column - 2L), 18));
        BattleState state = Field(P1(), Fighter("H1", Side.Hostile, column, 5, Direction.W, dexterity: 2));
        ReloadResult hit = Reload(Scripted(state, chance, 150));
        Assert.Equal("R:H1>P1!", Text(hit.Ripostes.Shots));
        Assert.Equal((18, 12), (hit.Ripostes.Shots[0].Damage, Own(hit.State, "P1").Combat!.HitPoints));
        Assert.Equal("R:H1>P1", Text(Reload(Scripted(state, chance + 1)).Ripostes.Shots));
    }

    // ------------------------------------------------------------------------------------------------
    // Initiative
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Part de l'acteur après le débit de son action, égalité en faveur du réacteur : P1, à 60/60, recharge et passe à 48/60 ;
    /// H1 riposte à 48/60 et non à 47/60. Maxima différents : 80/100 vaut 48/60, 79/100 non.
    /// </summary>
    [Theory]
    [InlineData(48, 60, true)]
    [InlineData(47, 60, false)]
    [InlineData(80, 100, true)]
    [InlineData(79, 100, false)]
    public void Initiative_ComparesTheShareAfterTheAction_AndATieFavoursTheReactor(int tu, int maximum, bool riposte)
    {
        BattleState state = Field(P1(), H1() with { Resources = new UnitResources(maximum, 0, 100, 0, tu, 100) });
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(Reload(state).Ripostes.Shots));
    }

    /// <summary>
    /// Comparaison exacte (M8-I02) : 999 999 999 / 1 999 999 999 et 999 999 998 / 1 999 999 997 diffèrent de 2,5 × 10⁻¹⁹, moins
    /// que la précision d'un double, et leurs produits croisés débordent un entier de 32 bits. La plus grande des deux
    /// l'emporte, dans un sens comme dans l'autre.
    /// </summary>
    [Theory]
    [InlineData(999_999_999, 1_999_999_999, 999_999_998, 1_999_999_997, false)]
    [InlineData(999_999_998, 1_999_999_997, 999_999_999, 1_999_999_999, true)]
    public void Initiative_IsExact_BeyondFloatingPoint(int actorTu, int actorMaximum, int reactorTu, int reactorMaximum, bool riposte)
    {
        Assert.Equal((double)actorTu / actorMaximum, (double)reactorTu / reactorMaximum);
        BattleState state = Field(
            P1() with { Resources = new UnitResources(actorMaximum, 0, 100, 0, actorTu + 12, 100) },
            H1() with { Resources = new UnitResources(reactorMaximum, 0, 100, 0, reactorTu, 100) });
        ReloadResult reload = Reload(state);
        Assert.Equal(actorTu, TuOf(reload.State, "P1"));
        Assert.Equal(riposte ? "R:H1>P1" : string.Empty, Text(reload.Ripostes.Shots));
    }

    /// <summary>Même initiative pour les soldats : H1 tire (60 − 24 = 36/60) ; P1 riposte à 36/60, pas à 35/60.</summary>
    [Theory]
    [InlineData(36, "H1>P1 R:P1>H1 H1>P1 R:P1>H1")]
    [InlineData(35, "H1>P1 H1>P1 R:P1>H1")]
    public void Initiative_IsTheSameForSoldiers(int tu, string expected)
    {
        // Second tir de H1, instantané : 21/60 ; P1, à 21/60 ou 35/60, y riposte.
        Assert.Equal(expected, Text(End(Field(P1(tu: tu), H1())).Shots));
    }

    /// <summary>
    /// Ordre : part décroissante (H3 60/60), puis ordre canonique à égalité (H1 54/60 et H2 90/100), quel que soit l'ordre du
    /// scénario. Chacun une seule fois, malgré des TU pour plusieurs tirs ; chacun de nouveau au déclencheur suivant.
    /// </summary>
    [Fact]
    public void Ripostes_FollowTheShare_ThenTheCanonicalOrder_OncePerReactor()
    {
        BattleState state = Field(
            P1(),
            Fighter("H3", Side.Hostile, 8, 6, Direction.W),
            Fighter("H2", Side.Hostile, 8, 4, Direction.W) with { Resources = new UnitResources(100, 0, 100, 0, 90, 100) },
            H1(tu: 54));
        ReloadResult reload = Reload(state);
        Assert.Equal("R:H3>P1 R:H1>P1 R:H2>P1", Text(reload.Ripostes.Shots));
        Assert.Equal((39, 75, 45), (TuOf(reload.State, "H1"), TuOf(reload.State, "H2"), TuOf(reload.State, "H3")));

        // P1 passe de 48 à 20 TU ; parts : H1 39/60 = 0,65, H2 75/100 et H3 45/60 = 0,75 (égalité).
        BattleState later = Alter(reload.State, "P1", unit => unit with { Resources = unit.Resources with { Tu = 24 } });
        Assert.Equal("R:H2>P1 R:H3>P1 R:H1>P1", Text(Kneel(later).Ripostes.Shots));
    }

    /// <summary>
    /// À la mort de l'acteur, les ripostes restantes n'ont pas lieu : H3 tue P1, H1 et H2 gardent TU et cartouches. Jumeau, P1
    /// survivant : les trois tirent.
    /// </summary>
    [Theory]
    [InlineData(6, "R:H3>P1!")]
    [InlineData(7, "R:H3>P1! R:H1>P1 R:H2>P1")]
    public void TheActorsDeath_CancelsTheRemainingRipostes(int hitPoints, string expected)
    {
        BattleState state = Scripted(
            Field(
                P1(hitPoints: hitPoints), Fighter("P2", Side.Player, 2, 0, Direction.W),
                H1(tu: 54), Fighter("H2", Side.Hostile, 8, 4, Direction.W, tu: 54), Fighter("H3", Side.Hostile, 8, 6, Direction.W)),
            Hit, 50, Miss, Miss);
        ReloadResult reload = Reload(state);
        bool died = hitPoints == 6;
        Assert.Equal(expected, Text(reload.Ripostes.Shots));
        Assert.Equal(died, reload.Ripostes.Shots[0].Killed);
        Assert.Equal(died ? UnitCondition.Dead : UnitCondition.ConsciousFit, Own(reload.State, "P1").Condition);
        Assert.Equal(died ? (54, 54) : (39, 39), (TuOf(reload.State, "H1"), TuOf(reload.State, "H2")));
        Assert.Null(reload.Ripostes.Outcome);
        Assert.Equal(BattleStatus.AwaitingPlayer, reload.State.Status);
    }
}
