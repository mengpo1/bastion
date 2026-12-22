namespace Bastion.Simulation.Battle;

/// <summary>
/// Contrôleur Hostile de T1 (M8-C10, M8-C12) : pendant la phase Hostile d'une bataille de combat, chaque Hostile apte
/// agit à son tour, dans l'ordre canonique, sans se déplacer ni changer de posture. Ses décisions ne lisent que la
/// connaissance de son camp (<see cref="ShotPlanning"/> sur la vue Hostile) ; les contrôles réels restent ceux du moteur
/// (<see cref="ShotResolution"/>, <see cref="Reloading"/>). Les Neutres restent inactifs.
/// </summary>
/// <remarks>
/// Doctrine, pour un Hostile : recharger si l'arme est vide ; choisir une cible parmi les unités du Joueur conscientes
/// connues de son camp qu'il peut viser (exposées à son œil et à portée, rotation comprise), en tir visé si ses TU le
/// permettent, sinon instantané ; retenir la meilleure chance, puis la plus faible distance, puis l'ordre canonique ;
/// tirer ; recommencer tant qu'il a une cible et les TU d'un tir. Une chance nulle n'écarte pas une cible (mandat LOT-1W,
/// §14). En fin d'activation, recharger s'il lui reste les TU et si sa réserve contient un chargeur plus plein que celui
/// engagé. Choix technique contre les boucles (mandat LOT-1W, §14) : un tir refusé par le contrôle réel (rotation
/// bloquée par une unité que le camp ignorait) révèle le bloqueur au camp par obstruction ; la décision est alors reprise
/// sur cette connaissance accrue (« il continue tant qu'il a une cible ») : même cible dans l'autre sens d'un demi-tour
/// devenu le seul libre, autre cible, ou aucune. Un refus qui n'aurait rien révélé arrête les tirs, puisque la même
/// connaissance redonnerait la même décision ; le nombre de refus d'une activation est ainsi borné par le nombre
/// d'unités. Un rechargement refusé arrête aussi les tirs ; chaque tir accepté consomme une cartouche, en nombre fini. La
/// fin d'activation suit dans tous les cas.
/// </remarks>
internal static class HostileController
{
    /// <summary>
    /// Activations de la phase Hostile du tour <paramref name="turn"/>. Les tirs acceptés sont restitués dans
    /// <paramref name="reports"/>, tels que le Joueur les connaît. S'arrête dès que la bataille est terminée.
    /// </summary>
    internal static BattleState Act(BattleState state, int turn, List<ShotReport> reports)
    {
        BattleState current = state;
        List<UnitId> order = current.Units
            .Where(unit => unit.Side == Side.Hostile && unit.Condition.IsFit() && unit.Combat is not null && unit.Profile?.Combat is not null)
            .Select(unit => unit.Id)
            .ToList();
        foreach (UnitId hostile in order)
        {
            if (current.Status == BattleStatus.Ended)
            {
                break;
            }

            current = Activate(current, hostile, turn, reports);
        }

        return current;
    }

    private static BattleState Activate(BattleState state, UnitId hostile, int turn, List<ShotReport> reports)
    {
        BattleState current = state;
        while (current.Status != BattleStatus.Ended && Self(current, hostile).Condition.IsFit())
        {
            if (Self(current, hostile).Combat!.LoadedRounds == 0)
            {
                ReloadResult reload = Reloading.Reload(current, hostile);
                if (!reload.Accepted)
                {
                    break;
                }

                current = reload.State;
            }

            if (ChooseTarget(current, Self(current, hostile)) is not (UnitId target, FireMode mode))
            {
                break;
            }

            int obstructions = current.Obstructions.Count;
            ShotResolution.Resolution shot = ShotResolution.Execute(current, hostile, target, mode);
            current = shot.State;
            if (!shot.Accepted)
            {
                if (current.Obstructions.Count > obstructions)
                {
                    continue;
                }

                break;
            }

            BattleUnit victim = current.Units.Single(unit => unit.Id == target);
            reports.Add(new ShotReport(turn, hostile, target, shot.Intensity is not null, shot.Damage, victim.Combat!.HitPoints, shot.Killed, shot.FallOrientation));
        }

        // Fin d'activation : rechargement si la réserve contient un chargeur plus plein que celui engagé.
        BattleUnit self = Self(current, hostile);
        if (current.Status != BattleStatus.Ended
            && self.Condition.IsFit()
            && self.Resources.Tu >= self.Profile!.Combat!.Weapon.ReloadTu
            && self.Combat!.SpareMagazines.Any(rounds => rounds > self.Combat.LoadedRounds))
        {
            ReloadResult reload = Reloading.Reload(current, hostile);
            if (reload.Accepted)
            {
                current = reload.State;
            }
        }

        return current;
    }

    /// <summary>
    /// Cible et mode (M8-C10) : parmi les unités du Joueur conscientes connues du camp Hostile, celles qu'un tir visé, à
    /// défaut instantané, atteindrait sur la connaissance du camp ; meilleure chance, puis plus faible distance, puis ordre
    /// canonique. <c>null</c> sans cible.
    /// </summary>
    private static (UnitId Target, FireMode Mode)? ChooseTarget(BattleState state, BattleUnit shooter)
    {
        (UnitId Target, FireMode Mode, int Chance, long Distance)? best = null;
        foreach (KnownUnit known in state.ViewOf(Side.Hostile).Units)
        {
            if (known.Side != Side.Player || !known.Condition.IsConscious())
            {
                continue;
            }

            ShotPlanning.Outcome aimed = ShotPlanning.Plan(state, shooter, known.Id, FireMode.Aimed);
            ShotPlanning.Outcome chosen = aimed.Refusal == ShotRefusal.InsufficientTu
                ? ShotPlanning.Plan(state, shooter, known.Id, FireMode.Snap)
                : aimed;
            if (chosen.Refusal != ShotRefusal.None || chosen.KnownBlocked || chosen.Plan is not ShotPlan plan)
            {
                continue;
            }

            if (best is not { } current
                || plan.Chance > current.Chance
                || (plan.Chance == current.Chance && plan.DistanceSquaredCells < current.Distance))
            {
                best = (known.Id, plan.Mode, plan.Chance, plan.DistanceSquaredCells);
            }
        }

        return best is { } found ? (found.Target, found.Mode) : null;
    }

    private static BattleUnit Self(BattleState state, UnitId unit) => state.Units.Single(candidate => candidate.Id == unit);
}
