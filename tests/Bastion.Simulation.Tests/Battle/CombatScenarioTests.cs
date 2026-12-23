using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Démonstrations de jouabilité du scénario de combat de T1 (<see cref="CombatScenario"/> ; mandat LOT-1W, §17) : chaque
/// situation tactique attendue est jouée avec le moteur, par une suite d'ordres déterministes passés par
/// <see cref="BattleRules"/>. Ce ne sont pas des tests d'acceptation des règles (ils relèvent d'un autre agent) : les
/// tirages sont imposés (<see cref="RandomStream.Scripted"/>) quand un résultat précis est nécessaire, et les valeurs
/// numériques relues ici (exposition, chance, coût) sont celles que le moteur calcule ; les contrôles portent sur l'ordre
/// de grandeur et le sens des écarts, pas sur l'arithmétique.
/// </summary>
/// <remarks>
/// Rappel du plan (voir <see cref="CombatScenario"/>) : soldats P1 (1,1), P2 (1,10), P3 (2,5), P4 (1,7) agenouillé derrière la
/// caisse ; Hostiles H1 (14,0) dans le potager, H2 (15,10) au bout du chemin, H3 (12,7) dans la cour, H4 (11,6) derrière la
/// caisse de la cour ; civil N1 (15,1).
/// </remarks>
public class CombatScenarioTests(ITestOutputHelper output)
{
    /// <summary>Tirage « manqué » : 100 dépasse toute chance inférieure à 100 %.</summary>
    private const int Miss = 100;

    /// <summary>Tirage « touché » : 1 est au plus égal à toute chance non nulle.</summary>
    private const int Hit = 1;

    /// <summary>Intensité nominale (100 %) : 12 de dégâts avec le fusil de dotation.</summary>
    private const int Normal = 100;

    /// <summary>Intensité maximale (150 %) : 18 de dégâts ; deux coups au but suffisent pour 30 points de vie.</summary>
    private const int Maximum = 150;

    private static UnitId Id(string value) => new(value);

    private static string Describe(ShotReport shot) => $"{shot.Shooter}>{shot.Target}{(shot.IsRiposte ? " riposte" : string.Empty)}";

    private static GridPosition At(int column, int row) => new(column, row);

    /// <summary>Flux imposé : les tirages donnés, puis des tirages « manqué » (qui sont aussi une intensité valide).</summary>
    private static BattleState Scripted(BattleState state, params int[] draws) =>
        state.WithCombat(state.Combat! with { Random = RandomStream.Scripted([.. draws, .. Enumerable.Repeat(Miss, 64)]) });

    /// <summary>Partie en cours : état courant, ordres du Joueur (avec tirages imposés), journal de test.</summary>
    private sealed class Table(ITestOutputHelper output, BattleState state)
    {
        public BattleState State { get; private set; } = state;

        public BattleUnit Unit(string id) => State.Units.Single(unit => unit.Id == Id(id));

        public int Tu(string id) => Unit(id).Resources.Tu;

        public int HitPoints(string id) => Unit(id).Combat!.HitPoints;

        public bool IsKnownToHostiles(string id) => State.ViewOf(Side.Hostile).Units.Any(unit => unit.Id == Id(id));

        public bool IsKnownToPlayer(string id) => State.ViewOf(Side.Player).Units.Any(unit => unit.Id == Id(id));

        /// <summary>
        /// Marche vers la case, en reprenant l'ordre après chaque interruption (nouvel ennemi repéré, ou riposte, M8-C20) ; les
        /// ripostes éventuelles sont manquées, et le flux de tirages d'avant l'ordre est rétabli. Rend le nombre de ripostes
        /// essuyées.
        /// </summary>
        public int Walk(string id, int column, int row)
        {
            RandomStream before = State.Combat!.Random;
            int ripostes = 0;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                WalkResult walk = BattleRules.OrderWalk(Scripted(State), Id(id), At(column, row));
                output.WriteLine($"  {walk.Message}");
                Assert.True(walk.Accepted, walk.Message);
                State = walk.State.WithCombat(walk.State.Combat! with { Random = before });
                ripostes += walk.Steps.Sum(step => step.Ripostes.Shots.Count);
                if (Unit(id).Position == At(column, row))
                {
                    return ripostes;
                }
            }

            Assert.Fail($"{id} n'atteint pas ({column},{row}).");
            return ripostes;
        }

        /// <summary>
        /// Changement de posture ; les ripostes éventuelles (M8-C18) sont manquées, sauf tirages donnés, et le flux de tirages
        /// d'avant l'ordre est rétabli.
        /// </summary>
        public UnitActionResult Posture(string id, Posture posture, params int[] draws)
        {
            RandomStream before = State.Combat!.Random;
            UnitActionResult action = BattleRules.ChangePosture(Scripted(State, draws), Id(id), posture);
            output.WriteLine($"  {action.Message}");
            Assert.True(action.Accepted, action.Message);
            State = action.State.WithCombat(action.State.Combat! with { Random = before });
            return action;
        }

        public void Turn(string id, Direction direction)
        {
            if (Unit(id).Orientation == direction)
            {
                return;
            }

            UnitActionResult action = BattleRules.Rotate(State, Id(id), direction);
            output.WriteLine($"  {action.Message}");
            Assert.True(action.Accepted, action.Message);
            State = action.State;
        }

        /// <summary>Tir accepté, tirage imposé : touché (avec l'intensité donnée) ou manqué.</summary>
        public ShotResult Shoot(string shooter, string target, FireMode mode, bool hit, int intensity = Normal)
        {
            BattleState before = State;
            ShotResult shot = BattleRules.OrderShot(hit ? Scripted(State, Hit, intensity) : Scripted(State, Miss), Id(shooter), Id(target), mode);
            output.WriteLine($"  {shot.Message}");
            Assert.True(shot.Accepted, shot.Message);
            Assert.Equal(hit, shot.Hit);
            State = shot.State.WithCombat(shot.State.Combat! with { Random = before.Combat!.Random });
            return shot;
        }

        public ReloadResult Reload(string id)
        {
            ReloadResult reload = BattleRules.OrderReload(State, Id(id));
            output.WriteLine($"  {reload.Message}");
            State = reload.State;
            return reload;
        }

        /// <summary>Fin de phase du Joueur, tirages imposés pour les tirs des Hostiles ; le rapport est écrit au journal.</summary>
        public BattleProgress EndPhase(params int[] draws)
        {
            BattleProgress progress = BattleRules.EndPlayerPhase(Scripted(State, draws));
            Assert.True(progress.Accepted, progress.Message);
            output.WriteLine($"  Fin de phase : {progress.Shots.Count} tir(s) des Hostiles.");
            foreach (ShotReport report in progress.Shots)
            {
                output.WriteLine($"    {report.Message}");
            }

            output.WriteLine($"  {progress.Message}");
            State = progress.State;
            return progress;
        }

        public ShotPreview Preview(string shooter, string target, FireMode mode) => BattleRules.PreviewShot(State, Id(shooter), Id(target), mode);

        /// <summary>Planification d'un tir Hostile sur la connaissance de son camp (même calcul que le contrôleur Hostile).</summary>
        public ShotPlanning.Outcome HostilePlan(string hostile, string target, FireMode mode = FireMode.Aimed) =>
            ShotPlanning.Plan(State, Unit(hostile), Id(target), mode);
    }

    private Table Begin()
    {
        BattleCreation creation = BattleRules.Create(CombatScenario.Build());
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        BattleProgress progress = BattleRules.Begin(creation.State!);
        Assert.True(progress.Accepted);
        return new Table(output, progress.State);
    }

    // ------------------------------------------------------------------ création et connaissance initiale

    [Fact]
    public void Creation_succeeds_with_fit_combatants_in_both_sides_and_only_accepted_parameters()
    {
        BattleCreation creation = BattleRules.Create(CombatScenario.Build());
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        BattleState state = BattleRules.Begin(creation.State!).State;
        Assert.True(state.IsCombat);
        Assert.Null(state.Outcome);
        Assert.Equal(BattleStatus.AwaitingPlayer, state.Status);
        Assert.Equal(1, state.Turn);
        Assert.Equal(Side.Player, state.ActiveSide);

        BattleUnit[] soldiers = state.Units.Where(unit => unit.Side == Side.Player).ToArray();
        BattleUnit[] hostiles = state.Units.Where(unit => unit.Side == Side.Hostile).ToArray();
        Assert.Equal(["P1", "P2", "P3", "P4"], soldiers.Select(unit => unit.Id.Value));
        Assert.Equal(["H1", "H2", "H3", "H4"], hostiles.Select(unit => unit.Id.Value));
        Assert.All(soldiers.Concat(hostiles), unit =>
        {
            Assert.Equal(UnitCondition.ConsciousFit, unit.Condition);
            Assert.Equal(30, unit.Combat!.HitPoints);
            Assert.Equal(30, unit.Profile!.Combat!.MaxHitPoints);
            Assert.Equal(Weapon.ServiceRifle, unit.Profile.Combat.Weapon);
            Assert.Equal(10, unit.Combat.LoadedRounds);
            Assert.Equal([10, 10], unit.Combat.SpareMagazines);
            Assert.Equal(60, unit.Resources.Tu);
            Assert.Equal(3, unit.Combat.Perception);
        });
        Assert.All(soldiers, unit => Assert.Equal(3, unit.Combat!.Dexterity));
        Assert.All(hostiles, unit => Assert.Equal(2, unit.Combat!.Dexterity));

        // Le Neutre n'est ni combattant ni ciblable ; plusieurs soldats et plusieurs Hostiles : un affrontement de plusieurs tours.
        BattleUnit civilian = state.Units.Single(unit => unit.Side == Side.Neutral);
        Assert.Null(civilian.Combat);
        Assert.True(soldiers.Length >= 3 && hostiles.Length >= 3);
    }

    [Fact]
    public void Scenario_keeps_the_observation_farm_unchanged_and_P4_behind_the_crate()
    {
        // La carte est celle de la touche 0 (même fabrique) ; P4 reste agenouillé en (1,7), derrière la caisse (2,7).
        BattleScenario scenario = CombatScenario.Build();
        Assert.Equal(ObservationScenario.Map().Columns, scenario.Map.Columns);
        Assert.Equal(ObservationScenario.Map().Rows, scenario.Map.Rows);
        BattleUnitSetup p4 = scenario.Units.Single(unit => unit.Id == Id("P4"));
        Assert.Equal(At(1, 7), p4.Position);
        Assert.Equal(Posture.Kneeling, p4.Posture);
        Assert.Equal(Direction.E, p4.Orientation);
        Assert.Equal(ObservationScenario.CrateHeightMm, 1300);
    }

    [Fact]
    public void At_the_start_the_Player_knows_only_what_the_engine_reveals()
    {
        Table table = Begin();
        SideView view = table.State.ViewOf(Side.Player);
        foreach (KnownUnit unit in view.Units)
        {
            output.WriteLine($"{unit.Id} {unit.Side} {unit.Position} [{string.Join(",", unit.Bases)}]");
        }

        // Seul H3 est vu, par P3 ; ni les autres Hostiles ni le civil ne figurent dans la vue, et rien de leurs ressources.
        Assert.Equal(["H3", "P1", "P2", "P3", "P4"], view.Units.Select(unit => unit.Id.Value));
        Assert.Equal([KnowledgeBasis.Sight], view.Units.Single(unit => unit.Id == Id("H3")).Bases);
        Assert.All(view.Units.Where(unit => unit.Side != Side.Player), unit => Assert.Null(unit.Combat));
        Assert.All(view.Units.Where(unit => unit.Side == Side.Player), unit => Assert.NotNull(unit.Combat));

        // Une unité cachée et une unité inexistante reçoivent la même réponse (pas de fuite par l'aperçu du tir).
        ShotPreview nowhere = table.Preview("P1", "ZZ", FireMode.Snap);
        Assert.Equal(ShotRefusal.UnknownTarget, nowhere.ShotRefusal);
        foreach (string hidden in new[] { "H1", "H2", "H4", "N1" })
        {
            ShotPreview preview = table.Preview("P1", hidden, FireMode.Snap);
            Assert.Equal(ShotRefusal.UnknownTarget, preview.ShotRefusal);
            Assert.Equal(nowhere.Message.Replace("ZZ", hidden, StringComparison.Ordinal), preview.Message);
        }

        // Les Hostiles, eux, voient P3 depuis la cour (vue de leur camp, jamais présentée au Joueur) : sans le tirer
        // d'avance, puisque le Joueur joue le premier.
        Assert.True(table.IsKnownToHostiles("P3"));
        Assert.Equal(60, table.Tu("P3"));
        Assert.Equal(1, table.State.Turn);
    }

    // ------------------------------------------------------------------ échange à découvert, choix du mode, rechargement

    [Fact]
    public void Open_exchange_P3_trades_shots_with_H3_over_the_yard_and_H3_answers_in_its_phase()
    {
        Table table = Begin();
        ShotPreview snap = table.Preview("P3", "H3", FireMode.Snap);
        Assert.True(snap.Valid, snap.Message);
        output.WriteLine(snap.Message);
        Assert.True(snap.Plan!.Chance is > 20 and < 80);
        Assert.Equal(0, snap.Plan.RotationEighths);

        // P3 touche H3 une fois, puis manque ; H3, dont la part de TU est la plus forte, riposte à chaque tir et manque. H3 perd 12 points de vie ; P3 a tiré deux cartouches et dépensé 30 TU.
        Assert.Equal(["H3>P3 riposte"], table.Shoot("P3", "H3", FireMode.Snap, hit: true).Ripostes.Shots.Select(Describe));
        Assert.Equal(["H3>P3 riposte"], table.Shoot("P3", "H3", FireMode.Snap, hit: false).Ripostes.Shots.Select(Describe));
        Assert.Equal(18, table.HitPoints("H3"));
        Assert.Equal(8, table.Unit("P3").Combat!.LoadedRounds);
        Assert.Equal(30, table.Tu("P3"));

        // Phase Hostile : H3, révélé et resté à découvert, tire sur P3 (un tir visé au but, 12, puis un instantané
        // manqué : la réserve de 15 TU lui interdit un second visé, M8-C22) ; P3, à qui il reste 30 TU, riposte au second (M8-C19). H4, derrière
        // sa caisse, ne voit pas P3 (la ferme est entre eux) et ne tire pas.
        BattleProgress end = table.EndPhase(Hit, Normal, Miss);
        Assert.Equal(["H3>P3", "H3>P3", "P3>H3 riposte"], end.Shots.Select(Describe));
        Assert.Equal(18, table.HitPoints("P3"));
        Assert.Equal(30, table.HitPoints("P1"));
        Assert.Null(table.State.Outcome);

        // Tour 2 : l'échange continue, chaque camp a perdu des points de vie sans qu'aucun soit éliminé.
        Assert.Equal(2, table.State.Turn);
        Assert.Equal(60, table.Tu("P3"));
    }

    [Fact]
    public void Choice_between_snap_and_aimed_costs_and_chances_differ_and_the_remaining_budget_matters()
    {
        Table table = Begin();
        ShotPreview snap = table.Preview("P3", "H3", FireMode.Snap);
        ShotPreview aimed = table.Preview("P3", "H3", FireMode.Aimed);
        output.WriteLine(snap.Message);
        output.WriteLine(aimed.Message);
        Assert.Equal(15, snap.Plan!.ModeTu);
        Assert.Equal(24, aimed.Plan!.ModeTu);
        Assert.Equal(snap.Plan.ExposedPoints, aimed.Plan.ExposedPoints);
        Assert.True(aimed.Plan.Chance > snap.Plan.Chance + 5, "Le tir visé doit être sensiblement plus précis.");

        // Quatre tirs instantanés épuisent exactement les 60 TU ; deux tirs visés en laissent 12 : plus de tir, mais
        // exactement de quoi recharger.
        Table fourSnaps = Begin();
        for (int index = 0; index < 4; index++)
        {
            fourSnaps.Shoot("P3", "H3", FireMode.Snap, hit: false);
        }

        Assert.Equal(0, fourSnaps.Tu("P3"));
        Assert.Equal(6, fourSnaps.Unit("P3").Combat!.LoadedRounds);
        Assert.Equal(ShotRefusal.InsufficientTu, fourSnaps.Preview("P3", "H3", FireMode.Snap).ShotRefusal);

        table.Shoot("P3", "H3", FireMode.Aimed, hit: false);
        table.Shoot("P3", "H3", FireMode.Aimed, hit: false);
        Assert.Equal(12, table.Tu("P3"));
        Assert.Equal(8, table.Unit("P3").Combat!.LoadedRounds);
        Assert.Equal(ShotRefusal.InsufficientTu, table.Preview("P3", "H3", FireMode.Snap).ShotRefusal);
        Assert.True(BattleRules.OrderReload(table.State, Id("P3")).Accepted);
    }

    [Fact]
    public void Reload_is_accepted_after_shooting_and_keeps_the_partial_magazine_in_reserve()
    {
        Table table = Begin();
        Assert.Equal(ReloadRefusal.MagazineFull, BattleRules.OrderReload(table.State, Id("P3")).ReloadRefusal);

        table.Shoot("P3", "H3", FireMode.Snap, hit: false);
        table.Shoot("P3", "H3", FireMode.Snap, hit: false);
        table.Shoot("P3", "H3", FireMode.Snap, hit: false);
        Assert.Equal(7, table.Unit("P3").Combat!.LoadedRounds);
        Assert.Equal(15, table.Tu("P3"));

        ReloadResult reload = table.Reload("P3");
        Assert.True(reload.Accepted, reload.Message);
        Assert.Equal(12, reload.Cost);
        Assert.Equal(3, table.Tu("P3"));
        Combatant combat = table.Unit("P3").Combat!;
        Assert.Equal(10, combat.LoadedRounds);
        Assert.Equal([10, 7], combat.SpareMagazines);

        // Le Joueur lit ses munitions dans sa vue : chargeur engagé et réserve.
        KnownUnit p3 = table.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("P3"));
        Assert.Equal(10, p3.Combat!.LoadedRounds);
        Assert.Equal([10, 7], p3.Combat.SpareMagazines);

        // Un chargeur plein ne se recharge pas.
        Assert.Equal(ReloadRefusal.MagazineFull, BattleRules.OrderReload(table.State, Id("P3")).ReloadRefusal);
    }

    // ------------------------------------------------------------------ caisse : sortie d'un couvert pour tirer, repli

    [Fact]
    public void Crate_P4_comes_out_of_cover_to_shoot_then_kneels_back_and_cannot_be_shot()
    {
        Table table = Begin();

        // Agenouillé derrière la caisse, P4 n'a aucune ligne de tir sur H3 (connu par P3) : tir refusé sans coût.
        ShotPreview hidden = table.Preview("P4", "H3", FireMode.Snap);
        Assert.Equal(ShotRefusal.NoLineOfFire, hidden.ShotRefusal);
        output.WriteLine(hidden.Message);

        // Debout (4 TU), il voit H3 en entier, mais H3 et H4 le voient aussi et ripostent (M8-C18) : sortir du couvert n'est plus
        // gratuit. Debout derrière la caisse, P4 est déjà peu exposé à H3.
        UnitActionResult rises = table.Posture("P4", Posture.Standing);
        Assert.Equal(["H3>P4 riposte", "H4>P4 riposte"], rises.Ripostes.Shots.Select(Describe));
        ShotPlanning.Outcome standing = table.HostilePlan("H3", "P4");
        Assert.Equal(ShotRefusal.None, standing.Refusal);
        Assert.True(standing.Plan!.ExposedPoints is > 0 and < 18);
        ShotPreview open = table.Preview("P4", "H3", FireMode.Snap);
        Assert.True(open.Valid, open.Message);
        Assert.Equal(18, open.Plan!.ExposedPoints);
        table.Shoot("P4", "H3", FireMode.Snap, hit: true);
        table.Shoot("P4", "H3", FireMode.Snap, hit: false);

        // Il se rabaisse (4 TU) : agenouillé, il n'est plus exposé du tout, et personne ne riposte à ce repli.
        Assert.Empty(table.Posture("P4", Posture.Kneeling).Ripostes.Shots);
        ShotPlanning.Outcome kneeling = table.HostilePlan("H3", "P4");
        Assert.Equal(ShotRefusal.NoLineOfFire, kneeling.Refusal);
        output.WriteLine($"exposition de P4 à H3 : debout {standing.Plan.ExposedPoints}/18, chance {standing.Plan.Chance} % ; à genou {kneeling.Plan!.ExposedPoints}/18");

        // Les Hostiles connaissent P4 par son tir, mais aucun ne peut le toucher : ils ne tirent que sur P3, resté à découvert.
        Assert.True(table.IsKnownToHostiles("P4"));
        Assert.Equal(60 - 4 - 15 - 15 - 4, table.Tu("P4"));
        BattleProgress end = table.EndPhase(Miss, Miss);
        Assert.DoesNotContain(end.Shots, shot => shot.Target == Id("P4"));
        Assert.All(end.Shots.Where(shot => !shot.IsRiposte), shot => Assert.Equal(Id("P3"), shot.Target));
        Assert.Equal(30, table.HitPoints("P4"));
        Assert.Equal(18, table.HitPoints("H3"));
    }

    [Fact]
    public void Crate_a_Hostile_behind_a_crate_is_a_hard_target_that_asks_for_the_aimed_shot_or_a_flank()
    {
        Table table = Begin();
        table.Posture("P4", Posture.Standing);
        ShotPreview snap = table.Preview("P4", "H4", FireMode.Snap);
        ShotPreview aimed = table.Preview("P4", "H4", FireMode.Aimed);
        output.WriteLine(snap.Message);
        output.WriteLine(aimed.Message);
        ShotPreview openTarget = table.Preview("P4", "H3", FireMode.Snap);
        Assert.True(snap.Valid, snap.Message);
        Assert.True(snap.Plan!.ExposedPoints < openTarget.Plan!.ExposedPoints);
        Assert.True(snap.Plan.Chance < openTarget.Plan.Chance / 2);
        Assert.True(aimed.Plan!.Chance > snap.Plan.Chance);
    }

    // ------------------------------------------------------------------ muret : couvert à genou, progression couchée

    [Fact]
    public void Low_wall_kneeling_behind_it_is_far_less_exposed_than_in_the_open_and_prone_is_not_exposed_at_all()
    {
        // À découvert : P1 longe la ferme par le nord jusqu'en (10,1), devant H1 (14,5), qui le voit ; il s'agenouille.
        Table open = Begin();
        open.Walk("P1", 10, 1);
        open.Posture("P1", Posture.Kneeling);
        Assert.True(open.IsKnownToHostiles("P1"));
        ShotPlanning.Outcome inTheOpen = open.HostilePlan("H1", "P1");
        output.WriteLine($"à genou à découvert en (10,1) : {inTheOpen.Plan!.ExposedPoints}/18, chance {inTheOpen.Plan.Chance} %");

        // Derrière le muret du potager : même marche jusqu'en (12,1), puis debout, à genou, couché.
        Table table = Begin();
        table.Walk("P1", 12, 1);
        Assert.True(table.IsKnownToHostiles("P1"));
        ShotPlanning.Outcome standing = table.HostilePlan("H1", "P1");
        output.WriteLine($"debout derrière le muret : {standing.Plan!.ExposedPoints}/18, chance {standing.Plan.Chance} %");
        table.Posture("P1", Posture.Kneeling);
        ShotPlanning.Outcome behind = table.HostilePlan("H1", "P1");
        output.WriteLine($"à genou derrière le muret en (12,1) : {behind.Plan!.ExposedPoints}/18, chance {behind.Plan.Chance} %");
        Assert.True(behind.Plan.ExposedPoints < standing.Plan.ExposedPoints);
        Assert.True(behind.Plan.ExposedPoints * 2 <= inTheOpen.Plan.ExposedPoints, "Le muret divise l'exposition au moins par deux.");
        Assert.True(behind.Plan.Chance < standing.Plan.Chance && behind.Plan.Chance < inTheOpen.Plan.Chance);

        // Agenouillé, il garde sur H1 une ligne de tir bien meilleure que celle que H1 a sur lui.
        table.Turn("P1", Direction.SE);
        ShotPreview own = table.Preview("P1", "H1", FireMode.Snap);
        output.WriteLine(own.Message);
        Assert.True(own.Plan!.ExposedPoints > behind.Plan.ExposedPoints, "Derrière le muret, le tireur voit plus de H1 que H1 n'en voit.");

        // Couché, plus aucune ligne de tir : H1 ne voit plus P1.
        table.Posture("P1", Posture.Prone);
        Assert.False(table.IsKnownToHostiles("P1"));
    }

    [Fact]
    public void Low_wall_prone_progression_then_kneel_to_shoot_then_back_down_out_of_every_line_of_fire()
    {
        // Tour 1 : P1 longe la ferme par le nord, gagne le muret du potager (44 TU), se couche, et reste invisible pendant la
        // phase Hostile. Le couché, le corps le long du muret (face à l'est), n'a pas de place pour pivoter vers le nord.
        // H1, face au nord, le voit passer : une fois découvert, chaque pas jusqu'au muret l'expose à une riposte (M8-C18).
        Table table = Begin();
        Assert.True(table.Walk("P1", 12, 1) > 0);
        table.Turn("P1", Direction.E);
        table.Posture("P1", Posture.Prone);
        Assert.False(table.IsKnownToHostiles("P1"));
        BattleProgress first = table.EndPhase(Miss, Miss);
        Assert.DoesNotContain(first.Shots, shot => shot.Target == Id("P1"));
        Assert.Equal(30, table.HitPoints("P1"));

        // Tour 2 : il rampe de deux cases le long du muret, hors de vue ; la progression couchée coûte du temps, pas de la vie.
        int tuBefore = table.Tu("P1");
        table.Walk("P1", 14, 1);
        Assert.Equal(At(14, 1), table.Unit("P1").Position);
        Assert.Equal(Posture.Prone, table.Unit("P1").Posture);
        Assert.False(table.IsKnownToHostiles("P1"));
        Assert.True(tuBefore - table.Tu("P1") >= 16, "La reptation coûte au moins 8 TU par case.");

        // Sortie du couvert : il s'agenouille (4 TU), voit H1 et tire deux fois (le premier coup touche). H1, face au nord, le
        // voit aussi et riposte dès qu'il s'agenouille (M8-C18), tirage imposé manqué : seul le couché est sans risque.
        UnitActionResult rises = table.Posture("P1", Posture.Kneeling);
        Assert.Equal("H1>P1 riposte", Describe(rises.Ripostes.Shots[0]));
        table.Turn("P1", Direction.S);
        Assert.True(table.IsKnownToPlayer("H1"));
        ShotPreview preview = table.Preview("P1", "H1", FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        output.WriteLine(preview.Message);
        table.Shoot("P1", "H1", FireMode.Snap, hit: true);
        table.Shoot("P1", "H1", FireMode.Snap, hit: false);
        Assert.Equal(18, table.HitPoints("H1"));

        // Repli : il se recouche derrière le muret (4 TU), sans riposte. Les Hostiles le connaissent par son tir, mais plus aucun n'a de
        // ligne de tir sur lui.
        Assert.True(table.IsKnownToHostiles("P1"));
        Assert.Empty(table.Posture("P1", Posture.Prone).Ripostes.Shots);
        foreach (string hostile in new[] { "H1", "H2", "H3", "H4" })
        {
            Assert.Equal(ShotRefusal.NoLineOfFire, table.HostilePlan(hostile, "P1").Refusal);
        }

        BattleProgress second = table.EndPhase(Miss, Miss);
        Assert.DoesNotContain(second.Shots, shot => shot.Target == Id("P1"));
        Assert.Equal(30, table.HitPoints("P1"));
    }

    // ------------------------------------------------------------------ chemin : repli après un tir

    [Fact]
    public void Road_P2_steps_in_shoots_and_steps_back_out_of_sight_so_that_H2_cannot_answer()
    {
        Table table = Begin();
        Assert.False(table.IsKnownToPlayer("H2"));

        // P2 avance de deux cases : H2, au bout du chemin, apparaît (12 cases). Deux tirs instantanés, puis deux pas en arrière.
        table.Walk("P2", 3, 10);
        Assert.True(table.IsKnownToPlayer("H2"));
        ShotPreview preview = table.Preview("P2", "H2", FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        output.WriteLine(preview.Message);
        table.Shoot("P2", "H2", FireMode.Snap, hit: true);
        table.Shoot("P2", "H2", FireMode.Snap, hit: false);
        Assert.Equal(18, table.HitPoints("H2"));
        Assert.True(table.IsKnownToHostiles("P2"));
        table.Walk("P2", 1, 10);

        // Le premier pas physique de P2 met fin à la révélation par le tir ; hors de portée de vue, il n'est plus connu.
        Assert.False(table.IsKnownToHostiles("P2"));
        Assert.Equal(60 - 8 - 30 - 8, table.Tu("P2"));
        BattleProgress end = table.EndPhase(Miss, Miss);
        Assert.DoesNotContain(end.Shots, shot => shot.Target == Id("P2"));
        Assert.Equal(30, table.HitPoints("P2"));
    }

    [Fact]
    public void Road_P2_staying_in_the_open_is_answered_by_H2()
    {
        Table table = Begin();
        table.Walk("P2", 3, 10);
        table.Shoot("P2", "H2", FireMode.Snap, hit: true);
        table.Shoot("P2", "H2", FireMode.Snap, hit: false);
        BattleProgress end = table.EndPhase(Hit, Normal, Hit, Normal);
        ShotReport[] answers = end.Shots.Where(shot => shot.Shooter == Id("H2")).ToArray();
        Assert.Equal(2, answers.Length);
        Assert.All(answers, shot => Assert.Equal(Id("P2"), shot.Target));
        Assert.Equal(6, table.HitPoints("P2"));
        Assert.Null(table.State.Outcome);
    }

    // ------------------------------------------------------------------ perte d'un soldat, passivité, neutre

    [Fact]
    public void A_soldier_left_in_the_open_can_be_lost_and_the_battle_goes_on()
    {
        Table table = Begin();
        // H3 touche, P3 riposte et manque (M8-C18), H3 l'achève.
        BattleProgress end = table.EndPhase(Hit, Maximum, Miss, Hit, Maximum);
        Assert.Equal(["H3>P3", "P3>H3 riposte", "H3>P3"], end.Shots.Select(Describe));
        Assert.True(end.Shots[^1].Killed);
        Assert.Equal(Id("P3"), end.Shots[^1].Target);
        Assert.Equal(UnitCondition.Dead, table.Unit("P3").Condition);
        Assert.Equal(0, table.HitPoints("P3"));
        output.WriteLine(end.Shots[^1].Message);

        // La perte n'achève pas la bataille ; le soldat mort ne peut plus être sélectionné ; les autres jouent le tour 2.
        Assert.Null(table.State.Outcome);
        Assert.Equal(BattleStatus.AwaitingPlayer, table.State.Status);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.CheckSelection(table.State, Id("P3")).Refusal);
        Assert.True(BattleRules.CheckSelection(table.State, Id("P4")).Accepted);
        KnownUnit body = table.State.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("P3"));
        Assert.Equal(UnitCondition.Dead, body.Condition);
        Assert.Equal(Posture.Prone, body.Posture);
        Assert.Equal(2, table.State.Turn);
    }

    [Fact]
    public void Passive_play_with_the_battle_seed_never_wipes_out_the_squad_in_one_phase()
    {
        Table table = Begin();
        BattleProgress end = BattleRules.EndPlayerPhase(table.State);
        Assert.True(end.Accepted);
        foreach (ShotReport report in end.Shots)
        {
            output.WriteLine(report.Message);
        }

        // Seul P3 est connu des Hostiles ; seul H3 le voit et le tire (un visé et un instantané au plus, M8-C22) ; P3, seul à voir
        // H3, est aussi le seul à riposter, une fois par tir au plus (M8-C20).
        ShotReport[] fire = end.Shots.Where(shot => !shot.IsRiposte).ToArray();
        ShotReport[] ripostes = end.Shots.Where(shot => shot.IsRiposte).ToArray();
        Assert.True(fire.Length <= 2);
        Assert.True(ripostes.Length <= fire.Length);
        Assert.All(fire, shot => Assert.Equal((Id("H3"), Id("P3")), (shot.Shooter, shot.Target)));
        Assert.All(ripostes, shot => Assert.Equal((Id("P3"), Id("H3")), (shot.Shooter, shot.Target)));
        Assert.Equal(3, end.State.Units.Count(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit && unit.Id != Id("P3")));
        Assert.Null(end.State.Outcome);

        // Même graine, mêmes ordres, même phase : même issue (déterminisme).
        BattleProgress again = BattleRules.EndPlayerPhase(Begin().State);
        Assert.Equal(end.Shots, again.Shots);
    }

    // ------------------------------------------------------------------ une bataille complète, jusqu'à la victoire

    [Fact]
    public void A_whole_battle_is_playable_over_three_turns_with_the_loss_of_a_soldier_and_ends_in_victory()
    {
        Table table = Begin();

        // Tour 1. P1 longe la ferme par le nord, gagne le muret du potager et se couche, hors de vue. P3, qui voit H3 depuis le
        // départ, échange deux tirs avec lui (un coup au but) ; H3 riposte pendant sa phase : deux coups au but, P3 est mort.
        table.Walk("P1", 12, 1);
        table.Posture("P1", Posture.Prone);
        table.Shoot("P3", "H3", FireMode.Snap, hit: true);
        table.Shoot("P3", "H3", FireMode.Snap, hit: false);
        BattleProgress first = table.EndPhase(Hit, Maximum, Hit, Maximum);
        Assert.Equal(2, first.Shots.Count);
        Assert.True(first.Shots[^1].Killed);
        Assert.Equal(UnitCondition.Dead, table.Unit("P3").Condition);
        Assert.Equal(18, table.HitPoints("H3"));
        Assert.Null(table.State.Outcome);
        Assert.Equal(2, table.State.Turn);

        // Tour 2. Trois soldats restent. P4 se lève derrière sa caisse, achève H3 en deux tirs et se rabaisse ; P2 avance sur le
        // chemin et abat H2 en deux tirs au but. Plus aucun Hostile ne voit ni ne peut toucher un soldat : la phase est muette.
        table.Posture("P4", Posture.Standing);
        table.Shoot("P4", "H3", FireMode.Snap, hit: true);
        ShotResult kill = table.Shoot("P4", "H3", FireMode.Snap, hit: true);
        Assert.True(kill.TargetKilled);
        table.Posture("P4", Posture.Kneeling);
        table.Walk("P2", 3, 10);
        table.Shoot("P2", "H2", FireMode.Snap, hit: true, Maximum);
        Assert.True(table.Shoot("P2", "H2", FireMode.Snap, hit: true, Maximum).TargetKilled);
        BattleProgress second = table.EndPhase();
        Assert.Empty(second.Shots);
        Assert.Null(table.State.Outcome);
        Assert.Equal(3, table.State.Turn);

        // Tour 3. P1 se relève du sol, derrière le muret, et abat H1 ; P4 se lève, vise H4, derrière la caisse de la cour, et
        // l'abat à son tour, malgré une chance faible : le dernier Hostile tombe, la bataille est gagnée.
        table.Posture("P1", Posture.Kneeling);
        table.Turn("P1", Direction.SE);
        table.Shoot("P1", "H1", FireMode.Snap, hit: true, Maximum);
        Assert.True(table.Shoot("P1", "H1", FireMode.Snap, hit: true, Maximum).TargetKilled);
        Assert.Null(table.State.Outcome);
        table.Posture("P4", Posture.Standing);
        ShotPreview hard = table.Preview("P4", "H4", FireMode.Snap);
        Assert.True(hard.Valid, hard.Message);
        table.Shoot("P4", "H4", FireMode.Snap, hit: true, Maximum);
        ShotResult last = table.Shoot("P4", "H4", FireMode.Snap, hit: true, Maximum);
        Assert.True(last.TargetKilled);
        Assert.Equal(BattleOutcome.Victory, table.State.Outcome);
        Assert.Equal(BattleStatus.Ended, table.State.Status);
        output.WriteLine(last.Message);
        output.WriteLine(BattleRules.OutcomeMessage(BattleOutcome.Victory));

        // Trois soldats sur quatre ont survécu ; la bataille terminée n'accepte plus aucune commande de combat.
        Assert.Equal(3, table.State.Units.Count(unit => unit.Side == Side.Player && unit.Condition == UnitCondition.ConsciousFit));
        Assert.DoesNotContain(table.State.Units, unit => unit.Side == Side.Hostile && unit.Condition == UnitCondition.ConsciousFit);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.EndPlayerPhase(table.State).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.OrderShot(table.State, Id("P4"), Id("H4"), FireMode.Snap).Refusal);
        Assert.Equal(BattleCommandRefusal.Ended, BattleRules.OrderReload(table.State, Id("P4")).Refusal);
    }

    [Fact]
    public void The_civilian_is_known_when_seen_but_cannot_be_shot()
    {
        Table table = Begin();
        table.Walk("P1", 4, 1);
        Assert.True(table.IsKnownToPlayer("N1"));
        ShotPreview preview = table.Preview("P1", "N1", FireMode.Snap);
        Assert.Equal(ShotRefusal.NotEnemy, preview.ShotRefusal);
        output.WriteLine(preview.Message);
        BattleShotAttempt(table);
    }

    private static void BattleShotAttempt(Table table)
    {
        ShotResult refused = BattleRules.OrderShot(table.State, Id("P1"), Id("N1"), FireMode.Snap);
        Assert.False(refused.Accepted);
        Assert.Same(table.State, refused.State);
    }
}
