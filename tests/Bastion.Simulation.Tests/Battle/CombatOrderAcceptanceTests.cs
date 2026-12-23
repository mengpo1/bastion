using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants des ordres de tir et de rechargement (<c>MEC-0008</c>, M8-C02, M8-C03, M8-C06,
/// M8-C07, M8-I04 ; mandat LOT-1W, §7, §9, §11, §12 et §18 « Ordres et ressources ») : rotation nécessaire ou inutile depuis
/// les huit orientations, départage, coûts cumulés, refus atomiques (état rendu lui-même, aucun tirage), blocage connu et
/// blocage caché révélé par obstruction, cartouches consommées touché ou manqué, chargeur vide, rechargement et chargeurs
/// partiels, ordre des tirages. Attendus écrits à la main.
/// </summary>
public class CombatOrderAcceptanceTests
{
    private static ShotPreview Preview(BattleState state, string target = "H1", FireMode mode = FireMode.Aimed, string shooter = "P1") =>
        BattleRules.PreviewShot(state, Id(shooter), Id(target), mode);

    private static ShotResult Shoot(BattleState state, string target = "H1", FireMode mode = FireMode.Aimed, string shooter = "P1") =>
        BattleRules.OrderShot(state, Id(shooter), Id(target), mode);

    /// <summary>P1 en (1,2) dans l'orientation donnée, H1 en (11,2) face à l'ouest, déclaré connu, sans TU.</summary>
    private static BattleState Facing(Direction orientation, int tu = 60, Posture posture = Posture.Standing) =>
        Start(Open(16, 5), [Fighter("P1", Side.Player, 1, 2, orientation, posture, tu: tu), Fighter("H1", Side.Hostile, 11, 2, Direction.W, tu: 0)],
            Declare(Side.Player, "H1"));

    // ------------------------------------------------------------------------------------------------
    // Rotation nécessaire ou inutile, huit orientations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Cible plein est, à 10 cases ; champ de 90°, limites comprises. Ses coins visés sont à ±300 mm au nord et au sud de
    /// l'axe : face au nord-est ou au sud-est, le coin le plus proche est dans le champ (aucune rotation). Depuis le nord,
    /// un huitième horaire (NE) ; depuis le sud, un huitième antihoraire (SE) ; depuis le nord-ouest, deux horaires ; depuis
    /// le sud-ouest, deux antihoraires ; depuis l'ouest, trois dans chaque sens, départagés vers l'horaire (NE), libre.
    /// Coût : tir visé 24 TU + 1 TU par huitième (fantassin). L'ordre accepté tourne le tireur, débite le total et consomme
    /// une cartouche.
    /// </summary>
    [Theory]
    [InlineData(Direction.N, 1, RotationSense.Clockwise, Direction.NE)]
    [InlineData(Direction.NE, 0, RotationSense.None, Direction.NE)]
    [InlineData(Direction.E, 0, RotationSense.None, Direction.E)]
    [InlineData(Direction.SE, 0, RotationSense.None, Direction.SE)]
    [InlineData(Direction.S, 1, RotationSense.CounterClockwise, Direction.SE)]
    [InlineData(Direction.SW, 2, RotationSense.CounterClockwise, Direction.SE)]
    [InlineData(Direction.W, 3, RotationSense.Clockwise, Direction.NE)]
    [InlineData(Direction.NW, 2, RotationSense.Clockwise, Direction.NE)]
    public void NeededRotation_FromEachOrientation_IsMinimal_AndIsPaidWithTheShot(Direction from, int eighths, RotationSense sense, Direction final)
    {
        BattleState state = Scripted(Facing(from), 100);
        ShotPreview preview = Preview(state);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(eighths, preview.Plan!.RotationEighths);
        Assert.Equal(sense, preview.Plan.RotationSense);
        Assert.Equal(final, preview.Plan.FinalOrientation);
        Assert.Equal(eighths, preview.Plan.RotationTu);
        Assert.Equal(24 + eighths, preview.Plan.TotalTu);
        Assert.Equal(60 - 24 - eighths, preview.TuAfter);
        Assert.Equal(18, preview.Plan.ExposedPoints);
        Assert.Equal(10, preview.LoadedRounds);
        Assert.Equal(10, preview.MagazineCapacity);
        Assert.Equal(new[] { 10, 10 }, preview.SpareMagazines!.ToArray());

        ShotResult shot = Shoot(state);
        Assert.True(shot.Accepted, shot.Message);
        KnownUnit p1 = Own(shot.State, "P1");
        Assert.Equal(final, p1.Orientation);
        Assert.Equal(60 - 24 - eighths, p1.Resources!.Tu);
        Assert.Equal(9, p1.Combat!.LoadedRounds);
        Assert.Equal(At(1, 2), p1.Position);
    }

    /// <summary>
    /// Coûts cumulés au plus juste : face au nord, la rotation d'un huitième coûte 1 TU. Avec 25 TU, le tir visé (24 + 1)
    /// passe et laisse 0 TU ; avec 24 TU, il est refusé faute de TU, sans coût, et le tir instantané (15 + 1) passe.
    /// </summary>
    [Fact]
    public void CumulatedCost_ModePlusRotation_IsCheckedExactly()
    {
        ShotPreview exact = Preview(Facing(Direction.N, tu: 25));
        Assert.True(exact.Valid, exact.Message);
        Assert.Equal(0, exact.TuAfter);

        BattleState short24 = Scripted(Facing(Direction.N, tu: 24), 100);
        Assert.Equal(ShotRefusal.InsufficientTu, Preview(short24).ShotRefusal);
        ShotResult refused = Shoot(short24);
        Assert.Equal(ShotRefusal.InsufficientTu, refused.ShotRefusal);
        Assert.Same(short24, refused.State);

        ShotResult snap = Shoot(short24, mode: FireMode.Snap);
        Assert.True(snap.Accepted, snap.Message);
        Assert.Equal(8, Own(snap.State, "P1").Resources!.Tu);
        Assert.Equal(Direction.NE, Own(snap.State, "P1").Orientation);
    }

    /// <summary>
    /// Tireur couché en (5,2) face au nord (corps vers le sud), cible plein sud en (5,10) : trois huitièmes dans chaque sens
    /// (SE ou SO) la placent dans le champ, limites comprises. Départage : horaire, libre (SE). Un bloc connu en (4,2), à
    /// l'ouest, est balayé par les pieds pendant la rotation horaire (passage par l'est, corps vers l'ouest) : antihoraire
    /// (SO), qui balaie l'est, libre.
    /// </summary>
    [Fact]
    public void TiedRotation_IsClockwise_UnlessClockwiseIsBlockedOnTheView()
    {
        BattleState Prone(TacticalMap map) =>
            Start(map, [Fighter("P1", Side.Player, 5, 2, Direction.N, Posture.Prone), Fighter("H1", Side.Hostile, 5, 10, Direction.N, tu: 0)],
                Declare(Side.Player, "H1"));

        ShotPlan free = Preview(Prone(Open(11, 12))).Plan!;
        Assert.Equal((3, RotationSense.Clockwise, Direction.SE), (free.RotationEighths, free.RotationSense, free.FinalOrientation));

        BattleState blocked = Prone(new TacticalMapBuilder(11, 12, 1500m).Block(At(4, 2)).Build());
        ShotPreview preview = Preview(blocked);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal((3, RotationSense.CounterClockwise, Direction.SW), (preview.Plan!.RotationEighths, preview.Plan.RotationSense, preview.Plan.FinalOrientation));
        ShotResult shot = Shoot(Scripted(blocked, 100));
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal(Direction.SW, Own(shot.State, "P1").Orientation);
    }

    /// <summary>
    /// Rotation nécessaire à sens unique, bloquée sur la vue (bloc connu en (4,3), au sud-ouest, balayé par les pieds du
    /// couché qui pivote d'un huitième vers le nord-est) : aperçu et ordre refusés « rotation bloquée », sans coût ni
    /// tirage, aucune révélation, état rendu lui-même. Avec des TU insuffisantes, le refus est « TU insuffisantes ».
    /// </summary>
    [Fact]
    public void KnownBlockedRotation_RefusesWithoutCost_AndResourcesAreCheckedFirst()
    {
        BattleState Prone(int tu) => Scripted(Start(
            new TacticalMapBuilder(14, 6, 1500m).Block(At(4, 3)).Build(),
            [Fighter("P1", Side.Player, 5, 2, Direction.N, Posture.Prone, tu: tu), Fighter("H1", Side.Hostile, 12, 2, Direction.W, tu: 0)],
            Declare(Side.Player, "H1")));

        BattleState state = Prone(60);
        ShotPreview preview = Preview(state);
        Assert.Equal(ShotRefusal.Blocked, preview.ShotRefusal);
        Assert.Equal((1, Direction.NE), (preview.Plan!.RotationEighths, preview.Plan.FinalOrientation));
        ShotResult shot = Shoot(state);
        Assert.Equal(ShotRefusal.Blocked, shot.ShotRefusal);
        Assert.Same(state, shot.State);
        Assert.Empty(shot.RevealedByObstruction);

        BattleState poor = Prone(24);
        Assert.Equal(ShotRefusal.InsufficientTu, Preview(poor).ShotRefusal);
        Assert.Same(poor, Shoot(poor).State);
    }

    /// <summary>
    /// Blocage caché (M8-C06, M7-C04) : même couché qu'au départage, un civil N1 caché en (4,2), à l'ouest, hors du champ et
    /// sans contact. L'aperçu, sur la vue du Joueur, annonce la rotation horaire (SE), valide. L'ordre la contrôle sur l'état
    /// réel : refusée, N1 révélé par obstruction ; ni TU, ni cartouche, ni orientation, ni tirage. Le même ordre, N1
    /// désormais connu, prend l'antihoraire et tire. Avec des TU insuffisantes, aucun contrôle physique : refus sans
    /// révélation.
    /// </summary>
    [Fact]
    public void HiddenBlocker_RefusesTheShot_IsRevealedByObstruction_AndNothingIsSpent()
    {
        BattleState Prone(int tu) => Start(Open(11, 12),
        [
            Fighter("P1", Side.Player, 5, 2, Direction.N, Posture.Prone, tu: tu),
            Fighter("H1", Side.Hostile, 5, 10, Direction.N, tu: 0),
            Civil("N1", 4, 2, Direction.N),
        ], Declare(Side.Player, "H1"));

        BattleState state = Scripted(Prone(60));
        Assert.Null(Bases(state, Side.Player, "N1"));
        ShotPreview preview = Preview(state);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal(RotationSense.Clockwise, preview.Plan!.RotationSense);

        ShotResult blocked = Shoot(state);
        Assert.Equal(ShotRefusal.Blocked, blocked.ShotRefusal);
        Assert.False(blocked.Accepted);
        Assert.Equal(new[] { "N1" }, blocked.RevealedByObstruction.Select(unit => unit.Id.Value));
        Assert.Equal("Obstruction", Bases(blocked.State, Side.Player, "N1"));
        Assert.Equal(Own(state, "P1"), Own(blocked.State, "P1"));
        Assert.Equal(0, Draws(blocked.State));
        Assert.Null(blocked.Roll);
        Assert.Contains("N1", blocked.Message, StringComparison.Ordinal);
        Assert.Equal(ObservationKit.Known(state, Side.Hostile), ObservationKit.Known(blocked.State, Side.Hostile));

        BattleState retry = Scripted(blocked.State, 100);
        ShotPreview second = Preview(retry);
        Assert.Equal(RotationSense.CounterClockwise, second.Plan!.RotationSense);
        ShotResult shot = Shoot(retry);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal(Direction.SW, Own(shot.State, "P1").Orientation);

        BattleState poor = Scripted(Prone(26));
        ShotResult refused = Shoot(poor);
        Assert.Equal(ShotRefusal.InsufficientTu, refused.ShotRefusal);
        Assert.Same(poor, refused.State);
        Assert.Empty(refused.RevealedByObstruction);
    }

    /// <summary>
    /// Une découverte pendant la rotation n'interrompt pas le tir (mandat §11) : P1 en (5,5) face au nord pivote de deux
    /// huitième vers le nord-est pour viser H1 (20,5), déclaré, hors de portée visuelle ; il découvre H2 en (9,3), dans le
    /// champ face au nord-est, pas face au nord. Le tir a
    /// lieu ; H2 est restitué comme repéré.
    /// </summary>
    [Fact]
    public void ADiscoveryDuringTheRotation_DoesNotInterruptTheShot()
    {
        BattleState state = Scripted(Start(Open(22, 10),
        [
            Fighter("P1", Side.Player, 5, 5, Direction.N),
            Fighter("H1", Side.Hostile, 20, 5, Direction.W, tu: 0),
            Fighter("H2", Side.Hostile, 9, 3, Direction.N, tu: 0),
        ], Declare(Side.Player, "H1")), 100);
        Assert.Null(Bases(state, Side.Player, "H2"));
        ShotResult shot = Shoot(state);
        Assert.True(shot.Accepted, shot.Message);
        Assert.Equal(100, shot.Roll);
        Assert.Equal(new[] { "H2" }, shot.Sighted.Select(unit => unit.Id.Value));
        Assert.Empty(shot.Disappeared);
        Assert.Equal("Sight", Bases(shot.State, Side.Player, "H2"));
    }

    // ------------------------------------------------------------------------------------------------
    // Refus atomiques
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Chaque motif de refus du tir (M8-C03) : l'ordre rend l'état d'entrée lui-même, aucun tirage (flux imposé vide), et
    /// l'aperçu donne le même motif. Bataille : P1 (3,4) face à l'est ; P2 équipier ; N1 civil connu ; H1 cible valide à
    /// 5 cases ; H2 caché (derrière un mur) ; H3 corps connu ; H4 à 26 cases ; H5 derrière un mur, déclaré.
    /// </summary>
    [Theory]
    [InlineData("ZZ", 60, 10, ShotRefusal.UnknownTarget)]
    [InlineData("H2", 60, 10, ShotRefusal.UnknownTarget)]
    [InlineData("P2", 60, 10, ShotRefusal.NotEnemy)]
    [InlineData("N1", 60, 10, ShotRefusal.NotEnemy)]
    [InlineData("H3", 60, 10, ShotRefusal.TargetDown)]
    [InlineData("H4", 60, 10, ShotRefusal.OutOfRange)]
    [InlineData("H5", 60, 10, ShotRefusal.NoLineOfFire)]
    [InlineData("H1", 60, 0, ShotRefusal.EmptyMagazine)]
    [InlineData("H1", 23, 10, ShotRefusal.InsufficientTu)]
    public void EveryShotRefusal_IsAtomic_AndConsumesNoDraw(string target, int tu, int loaded, ShotRefusal expected)
    {
        var builder = new TacticalMapBuilder(32, 8, 1500m);
        for (int row = 0; row < 4; row++)
        {
            builder.AddWall(At(9, row), Direction.E, WallType.Standard);
        }

        BattleState state = Scripted(Start(Scenario(builder.Build(),
        [
            Fighter("P1", Side.Player, 3, 4, Direction.E, tu: tu, loaded: loaded),
            Fighter("P2", Side.Player, 5, 5, Direction.E),
            Civil("N1", 6, 3, Direction.W),
            Fighter("H1", Side.Hostile, 8, 4, Direction.W, tu: 0),
            Fighter("H2", Side.Hostile, 13, 1, Direction.N, tu: 0),
            new BattleUnitSetup(Id("H3"), Side.Hostile, UnitCondition.Dead, Posture.Prone, At(7, 5), Direction.E, Infantry.Prone.Body, Tu(0), Infantry,
                new Combatant(2, 3, 0, 10, [])),
            Fighter("H4", Side.Hostile, 29, 4, Direction.W, tu: 0),
            Fighter("H5", Side.Hostile, 11, 1, Direction.W, tu: 0),
        ], [Declare(Side.Player, "H4"), Declare(Side.Player, "H5")])));
        Assert.Null(Bases(state, Side.Player, "H2"));
        Assert.NotNull(Bases(state, Side.Player, "N1"));
        Assert.NotNull(Bases(state, Side.Player, "H3"));

        ShotPreview preview = Preview(state, target);
        Assert.Equal(expected, preview.ShotRefusal);
        Assert.False(preview.Valid);
        ShotResult shot = Shoot(state, target);
        Assert.Equal(expected, shot.ShotRefusal);
        Assert.Same(state, shot.State);
        Assert.Equal(0, Draws(shot.State));
        Assert.Null(shot.Roll);
        Assert.Equal(0, shot.Damage);
        if (expected is ShotRefusal.UnknownTarget or ShotRefusal.NotEnemy or ShotRefusal.TargetDown)
        {
            Assert.Null(preview.Plan);
        }

        // Le tir instantané est refusé pour le même motif (sauf TU, où 15 ≤ 23).
        if (expected != ShotRefusal.InsufficientTu)
        {
            Assert.Equal(expected, Shoot(state, target, FireMode.Snap).ShotRefusal);
        }
    }

    /// <summary>
    /// Une unité inconnue reçoit la même réponse qu'une unité inexistante (M6-C16, M8-C03) : aperçu et ordre, motif et
    /// message, à l'identifiant près.
    /// </summary>
    [Fact]
    public void UnknownTarget_GetsTheAnswerOfANonexistentOne()
    {
        BattleState state = Start(Open(16, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            Fighter("H1", Side.Hostile, 14, 2, Direction.E, tu: 0),
        ]);
        Assert.Null(Bases(state, Side.Player, "H1"));
        ShotPreview hidden = Preview(state, "H1");
        ShotPreview none = Preview(state, "H9");
        Assert.Equal(none.ShotRefusal, hidden.ShotRefusal);
        Assert.Equal(none.Message.Replace("H9", "H1", StringComparison.Ordinal), hidden.Message);
        Assert.Null(hidden.Plan);
        ShotResult shotHidden = Shoot(state, "H1");
        ShotResult shotNone = Shoot(state, "H9");
        Assert.Equal(shotNone.Message.Replace("H9", "H1", StringComparison.Ordinal), shotHidden.Message);
        Assert.Same(state, shotHidden.State);
    }

    /// <summary>
    /// Refus de commande (sélection) : unité morte, unité adverse, unité cachée, bataille non commencée ; hors scénario de
    /// combat, « combat indisponible ».
    /// </summary>
    [Fact]
    public void CommandRefusals_ComeBeforeShotChecks()
    {
        BattleScenario scenario = Scenario(Open(16, 5),
        [
            Fighter("P1", Side.Player, 1, 2, Direction.E),
            new BattleUnitSetup(Id("P2"), Side.Player, UnitCondition.Dead, Posture.Prone, At(3, 2), Direction.E, Infantry.Prone.Body, Tu(0), Infantry,
                new Combatant(3, 3, 0, 10, [])),
            Fighter("H1", Side.Hostile, 8, 2, Direction.W, tu: 0),
            Fighter("H2", Side.Hostile, 14, 4, Direction.E, tu: 0),
        ]);
        BattleState created = BattleRules.Create(scenario).State!;
        Assert.Equal(BattleCommandRefusal.NotStarted, Preview(created).Refusal);
        BattleState state = Start(scenario);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, Shoot(state, shooter: "P2").Refusal);
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, Shoot(state, "P1", shooter: "H1").Refusal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, Shoot(state, "P1", shooter: "H2").Refusal);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, BattleRules.OrderReload(state, Id("H2")).Refusal);
        Assert.Same(state, Shoot(state, shooter: "P2").State);

        BattleState technical = BattleRules.Begin(BattleRules.Create(ObservationScenario.Build()).State!).State;
        Assert.Equal(BattleCommandRefusal.NoCombat, BattleRules.OrderShot(technical, Id("P1"), Id("H1"), FireMode.Aimed).Refusal);
    }

    // ------------------------------------------------------------------------------------------------
    // Munitions, tirages, dégâts
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ordre des tirages (M8-C07, M8-C08) : touché, deux tirages (1 à 100, puis intensité 50 à 150) ; manqué, un seul.
    /// Une cartouche par tir, touché ou manqué ; chargeur vide : refus. P1 a 2 cartouches ; tir instantané, chance 60 à
    /// 5 cases. Tirages : 60 (touché), 77 (intensité : 12 × 0,77 = 9,24 → 9) ; puis 61 (manqué). H1 : 30 − 9 = 21 PV.
    /// </summary>
    [Fact]
    public void Rounds_AreSpentOnHitAndMiss_DrawsAreOrdered_AndAnEmptyMagazineRefuses()
    {
        BattleState state = Scripted(Start(Open(12, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, loaded: 2, spares: []), Fighter("H1", Side.Hostile, 6, 2, Direction.W, tu: 0)],
            Declare(Side.Player, "H1")), 65, 77, 66);

        // 5 cases : 60 de base + 5 du profil de courte portée (T1b, M8-C15).
        ShotResult hit = Shoot(state, mode: FireMode.Snap);
        Assert.Equal(65, hit.Chance);
        Assert.True(hit.Hit);
        Assert.Equal((65, 77, 9), (hit.Roll!.Value, hit.Intensity!.Value, hit.Damage));
        Assert.Equal(2, Draws(hit.State));
        Assert.Equal(1, Own(hit.State, "P1").Combat!.LoadedRounds);
        Assert.Equal(21, Own(hit.State, "H1").Combat!.HitPoints);

        ShotResult miss = Shoot(hit.State, mode: FireMode.Snap);
        Assert.False(miss.Hit);
        Assert.Equal(66, miss.Roll);
        Assert.Null(miss.Intensity);
        Assert.Equal(0, miss.Damage);
        Assert.Equal(3, Draws(miss.State));
        Assert.Equal(0, Own(miss.State, "P1").Combat!.LoadedRounds);
        Assert.Equal(21, Own(miss.State, "H1").Combat!.HitPoints);
        Assert.Equal(30, Own(miss.State, "P1").Resources!.Tu);

        ShotResult empty = Shoot(miss.State, mode: FireMode.Snap);
        Assert.Equal(ShotRefusal.EmptyMagazine, empty.ShotRefusal);
        Assert.Same(miss.State, empty.State);
        Assert.Equal(ReloadRefusal.NoSpareMagazine, BattleRules.OrderReload(miss.State, Id("P1")).ReloadRefusal);
    }

    /// <summary>
    /// Ni l'aperçu ni un refus ne consomment de tirage (flux à graine) : le tir accepté qui suit trois aperçus et trois
    /// refus obtient le même tirage que le tir accepté fait directement.
    /// </summary>
    [Fact]
    public void PreviewsAndRefusals_DoNotAdvanceTheSeededStream()
    {
        BattleState Fresh() => Start(Scenario(Open(16, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E), Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: 0)],
            [Declare(Side.Player, "H1")], seed: 987654321));

        ShotResult direct = Shoot(Fresh());
        BattleState state = Fresh();
        Preview(state);
        Preview(state, mode: FireMode.Snap);
        Preview(state, "H9");
        state = Shoot(state, "H9").State;
        state = Shoot(state, "P1").State;
        state = BattleRules.OrderReload(state, Id("P1")).State;
        ShotResult after = Shoot(state);
        Assert.Equal(direct.Roll, after.Roll);
        Assert.Equal(direct.Intensity, after.Intensity);
        Assert.Equal(Draws(direct.State), Draws(after.State));
    }

    /// <summary>
    /// Bornes d'intensité et arrondi des dégâts (M8-C08) : fusil de puissance 12 : 50 % → 6, 150 % → 18, 54 % → 6,48 → 6,
    /// 55 % → 6,6 → 7 ; arme d'essai de puissance 25 : 50 % → 12,5 → 13 (moitié vers le haut), 54 % → 13,5 → 14,
    /// 150 % → 37,5 → 38. Cible à 40 PV (profil d'essai), qui survit.
    /// </summary>
    [Theory]
    [InlineData(12, 50, 6)]
    [InlineData(12, 150, 18)]
    [InlineData(12, 54, 6)]
    [InlineData(12, 55, 7)]
    [InlineData(25, 50, 13)]
    [InlineData(25, 54, 14)]
    [InlineData(25, 150, 38)]
    public void Damage_IsPowerTimesIntensity_RoundedHalfUp(int power, int intensity, int damage)
    {
        UnitProfile armed = Infantry with { Combat = new CombatProfile(40, Weapon.ServiceRifle with { Power = power }) };
        BattleState state = Scripted(Start(Open(12, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, profile: armed), Fighter("H1", Side.Hostile, 6, 2, Direction.W, hitPoints: 40, tu: 0, profile: armed)],
            Declare(Side.Player, "H1")), 1, intensity);
        ShotResult shot = Shoot(state);
        Assert.Equal(intensity, shot.Intensity);
        Assert.Equal(damage, shot.Damage);
        Assert.Equal(40 - damage, Own(shot.State, "H1").Combat!.HitPoints);
        Assert.False(shot.TargetKilled);
    }

    // ------------------------------------------------------------------------------------------------
    // Rechargement
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Rechargement (M8-C02) : engage le chargeur le plus plein ; le chargeur retiré retourne en réserve s'il n'est pas vide,
    /// disparaît sinon ; 12 TU, aucune énergie. Refus, sans coût et dans cet ordre : chargeur plein, réserve vide, TU.
    /// </summary>
    [Theory]
    [InlineData(4, new[] { 3, 7, 5 }, 60, 7, new[] { 5, 4, 3 }, 48)]
    [InlineData(0, new[] { 3, 7, 5 }, 60, 7, new[] { 5, 3 }, 48)]
    [InlineData(9, new[] { 10 }, 12, 10, new[] { 9 }, 0)]
    [InlineData(0, new[] { 2 }, 60, 2, new int[0], 48)]
    public void Reload_EngagesTheFullest_KeepsPartials_DropsEmpties(int loaded, int[] spares, int tu, int engaged, int[] reserve, int tuAfter)
    {
        BattleState state = Start(Open(12, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, loaded: loaded, spares: spares, tu: tu), Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: 0)]);
        string hostileBefore = ObservationKit.Known(state, Side.Hostile);
        ReloadResult reload = BattleRules.OrderReload(state, Id("P1"));
        Assert.True(reload.Accepted, reload.Message);
        Assert.Equal(12, reload.Cost);
        Assert.Equal((loaded, engaged), (reload.RoundsBefore!.Value, reload.RoundsAfter!.Value));
        KnownUnit p1 = Own(reload.State, "P1");
        Assert.Equal(engaged, p1.Combat!.LoadedRounds);
        Assert.Equal(reserve, p1.Combat.SpareMagazines.ToArray());
        Assert.Equal(tuAfter, p1.Resources!.Tu);
        Assert.Equal(100, p1.Resources.Energy);
        Assert.Equal(hostileBefore, ObservationKit.Known(reload.State, Side.Hostile));
    }

    [Theory]
    [InlineData(10, new[] { 10 }, 60, ReloadRefusal.MagazineFull)]
    [InlineData(10, new int[0], 0, ReloadRefusal.MagazineFull)]
    [InlineData(3, new int[0], 60, ReloadRefusal.NoSpareMagazine)]
    [InlineData(3, new int[0], 0, ReloadRefusal.NoSpareMagazine)]
    [InlineData(3, new[] { 10 }, 11, ReloadRefusal.InsufficientTu)]
    public void ReloadRefusals_AreOrdered_AndAtomic(int loaded, int[] spares, int tu, ReloadRefusal expected)
    {
        BattleState state = Start(Open(12, 5),
            [Fighter("P1", Side.Player, 1, 2, Direction.E, loaded: loaded, spares: spares, tu: tu), Fighter("H1", Side.Hostile, 9, 2, Direction.W, tu: 0)]);
        ReloadResult reload = BattleRules.OrderReload(state, Id("P1"));
        Assert.Equal(expected, reload.ReloadRefusal);
        Assert.Same(state, reload.State);
    }

    /// <summary>
    /// Ajout après la relecture (constat m-1) : rotation connue bloquée (bloc de la carte sur le passage des pieds). L'aperçu
    /// et l'aperçu rendu avec l'ordre disent la même chose : refus <c>Blocked</c>, aperçu non valide ; l'ordre est refusé
    /// sans effet ni tirage.
    /// </summary>
    [Fact]
    public void KnownBlockedRotation_ThePreviewOfTheOrderMatchesThePreview()
    {
        // P1 couché en (5,4) face au nord, corps vers le sud ; H1 déclaré au sud-est : deux huitièmes horaires, les pieds
        // passent par l'ouest, où se trouve le bloc (4,4).
        BattleState state = Scripted(Start(new TacticalMapBuilder(14, 8, 1500m).Block(At(4, 4)).Build(),
        [
            Fighter("P1", Side.Player, 5, 4, Direction.N, Posture.Prone),
            Fighter("H1", Side.Hostile, 12, 6, Direction.W, tu: 0),
        ], Declare(Side.Player, "H1")));
        ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        ShotResult result = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.Equal((ShotRefusal.Blocked, false), (preview.ShotRefusal, preview.Valid));
        Assert.Equal((ShotRefusal.Blocked, false), (result.ShotRefusal, result.Accepted));
        Assert.Equal((ShotRefusal.Blocked, false), (result.Preview.ShotRefusal, result.Preview.Valid));
        Assert.Equal(preview.Message, result.Preview.Message);
        Assert.Same(state, result.State);
        Assert.Equal(0, Draws(result.State));
    }

    /// <summary>
    /// Ajout après la relecture (constat m-3) : rencontre pendant la rotation de tir du Joueur et restitution de l'ordre
    /// entier. P1 couché en (5,4), face au nord, corps vers le sud ; le corps d'un Hostile, inconnu, en (4,4) (à l'ouest) ;
    /// H1 déclaré. Vers H1 en (8,8), trois huitièmes horaires (SE) : les pieds passent par l'ouest, rencontrent le corps
    /// (il ne bloque pas) puis s'en éloignent (nord-ouest) : rencontré, il n'est plus connu après l'ordre et figure parmi
    /// les disparitions. Vers H1 en (9,8), deux huitièmes (E) : les pieds finissent à l'ouest, sur le corps : rencontré, il
    /// reste connu par contact et ne disparaît pas.
    /// </summary>
    [Theory]
    [InlineData(8, 8, 3, true)]
    [InlineData(9, 8, 2, false)]
    public void EncounterDuringTheShotRotation_IsRestitutedOverTheWholeOrder(int column, int row, int eighths, bool disappears)
    {
        BattleUnitSetup body = new(Id("H9"), Side.Hostile, UnitCondition.Dead, Posture.Prone, At(4, 4), Direction.N, Civilian.Prone.Body, Tu(0), Civilian);
        BattleState state = Scripted(Start(Open(14, 10),
        [
            Fighter("P1", Side.Player, 5, 4, Direction.N, Posture.Prone),
            body,
            Fighter("H1", Side.Hostile, column, row, Direction.W, tu: 0),
        ], Declare(Side.Player, "H1")), 100);
        Assert.Null(Bases(state, Side.Player, "H9"));
        ShotResult result = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Snap);
        Assert.True(result.Accepted, result.Message);
        Assert.Equal((eighths, RotationSense.Clockwise), (result.Preview.Plan!.RotationEighths, result.Preview.Plan.RotationSense));
        Assert.Equal(["H9"], result.Encountered.Select(unit => unit.Id.Value));
        Assert.Equal(disappears ? ["H9"] : [], result.Disappeared.Select(unit => unit.Value));
        Assert.Equal(disappears ? null : "Contact", Bases(result.State, Side.Player, "H9"));
        Assert.DoesNotContain("H1", result.Disappeared.Select(unit => unit.Value));
    }
}
