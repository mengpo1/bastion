namespace Bastion.Simulation.Battle;

/// <summary>
/// Commandes de combat du Joueur (aperçu du tir, ordre de tir, rechargement) : contrôles de commande communs, puis
/// délégation à la planification, à la résolution ou au rechargement ; restitution de ce que le Joueur a le droit de
/// connaître (M6-C16, M7-C10).
/// </summary>
internal static class CombatCommands
{
    internal static ShotPreview Preview(BattleState state, UnitId shooter, UnitId target, FireMode mode)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de tir inconnu.");
        }

        BattleCommandRefusal refusal = Check(state, shooter);
        if (refusal != BattleCommandRefusal.None)
        {
            return new ShotPreview(shooter, target, mode, refusal, ShotRefusal.None, null, null);
        }

        BattleUnit actor = state.Units.Single(unit => unit.Id == shooter);
        ShotPlanning.Outcome planned = ShotPlanning.Plan(state, actor, target, mode);
        ShotRefusal shotRefusal = planned.KnownBlocked ? ShotRefusal.Blocked : planned.Refusal;
        return new ShotPreview(shooter, target, mode, BattleCommandRefusal.None, shotRefusal, planned.Plan, actor);
    }

    internal static ShotResult Shoot(BattleState state, UnitId shooter, UnitId target, FireMode mode)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de tir inconnu.");
        }

        BattleCommandRefusal refusal = Check(state, shooter);
        if (refusal != BattleCommandRefusal.None)
        {
            var refused = new ShotPreview(shooter, target, mode, refusal, ShotRefusal.None, null, null);
            return new ShotResult(state, refused, ShotRefusal.None, null, null, 0, false, null, [], [], [], [], []);
        }

        BattleUnit actor = state.Units.Single(unit => unit.Id == shooter);
        HashSet<UnitId> before = KnownNonPlayer(state);
        ShotResolution.Resolution resolution = ShotResolution.Execute(state, shooter, target, mode);
        ShotRefusal planned = resolution.Planned.KnownBlocked ? ShotRefusal.Blocked : resolution.Planned.Refusal;
        var preview = new ShotPreview(shooter, target, mode, BattleCommandRefusal.None, planned, resolution.Planned.Plan, actor);
        BattleState next = resolution.State;
        if (!resolution.Accepted)
        {
            return new ShotResult(next, preview, resolution.Refusal, null, null, 0, false, null, resolution.RevealedByObstruction, [], [], [], []);
        }

        // Restitution au Joueur de l'ordre entier : aucune étape intermédiaire n'est restituée (mandat LOT-1W, complément).
        HashSet<UnitId> after = KnownNonPlayer(next);
        var met = resolution.Encountered.Select(known => known.Id).ToHashSet();
        List<KnownUnit> sighted = next.ViewOf(Side.Player).Units
            .Where(known => known.Side != Side.Player && !before.Contains(known.Id) && known.Bases.Contains(KnowledgeBasis.Sight))
            .ToList();
        List<UnitId> disappeared = before.Concat(met).Where(id => !after.Contains(id)).Distinct().Order().ToList();
        (BattleState answered, RiposteOutcome ripostes) = Riposte.AfterPlayerAction(next, shooter);
        return new ShotResult(
            answered,
            preview,
            ShotRefusal.None,
            resolution.Roll,
            resolution.Intensity,
            resolution.Damage,
            resolution.Killed,
            resolution.FallOrientation,
            [],
            resolution.Encountered,
            sighted,
            disappeared,
            next.LostToMemory(state, Side.Player))
        {
            Ripostes = ripostes,
        };
    }

    internal static ReloadResult Reload(BattleState state, UnitId unit)
    {
        BattleCommandRefusal refusal = Check(state, unit);
        if (refusal != BattleCommandRefusal.None)
        {
            return new ReloadResult(state, unit, refusal, ReloadRefusal.None, null, null, null);
        }

        ReloadResult reload = Reloading.Reload(state, unit);
        if (!reload.Accepted)
        {
            return reload;
        }

        (BattleState answered, RiposteOutcome ripostes) = Riposte.AfterPlayerAction(reload.State, unit);
        return new ReloadResult(answered, unit, reload.Refusal, reload.ReloadRefusal, reload.Cost, reload.RoundsBefore, reload.RoundsAfter)
        {
            Ripostes = ripostes,
        };
    }

    /// <summary>
    /// Refus de commande, dans cet ordre : ceux de <see cref="BattleRules.CheckSelection"/> (une unité cachée reçoit la
    /// réponse d'une unité inexistante, M6-C16 ; bataille terminée), hors scénario de combat, unité sans données de combat.
    /// </summary>
    private static BattleCommandRefusal Check(BattleState state, UnitId unit)
    {
        BattleCommandRefusal selection = BattleRules.CheckSelection(state, unit).Refusal;
        if (selection != BattleCommandRefusal.None)
        {
            return selection;
        }

        if (!state.IsCombat)
        {
            return BattleCommandRefusal.NoCombat;
        }

        BattleUnit actor = state.Units.Single(candidate => candidate.Id == unit);
        return actor.Combat is null || actor.Profile?.Combat is null ? BattleCommandRefusal.NotCombatant : BattleCommandRefusal.None;
    }

    private static HashSet<UnitId> KnownNonPlayer(BattleState state) =>
        state.Units.Where(unit => unit.Side != Side.Player && state.IsVisibleToPlayer(unit)).Select(unit => unit.Id).ToHashSet();
}
