namespace Bastion.Simulation.Battle;

/// <summary>
/// Contrôle de riposte (M8-C18 à M8-C21) : après une action acceptée d'une unité, sur l'état qui en résulte, les unités
/// ennemies qui la voient elles-mêmes et satisfont l'initiative lui répondent chacune par un tir instantané ordinaire. La
/// règle est la même pour les deux camps (IC-06-A). Étape interne de la commande qui l'a déclenchée : l'appelant l'invoque
/// une seule fois par action déclenchante (pas, posture, tir, rechargement), jamais pour une rotation volontaire, un pas de
/// découverte ou une riposte (RA-B8).
/// </summary>
internal static class Riposte
{
    /// <summary>
    /// Ripostes à l'action de <paramref name="actor"/>, déjà exécutée et débitée dans <paramref name="state"/>, dans l'ordre de
    /// leur résolution : part de TU décroissante, puis ordre canonique (M8-C20). Les conditions de M8-C19 sont vérifiées de
    /// nouveau avant chaque tir ; la mort de l'acteur ou l'issue de la bataille annule les ripostes restantes. Sans effet hors
    /// combat ni après l'issue.
    /// </summary>
    internal static (BattleState State, IReadOnlyList<ShotReport> Shots) Resolve(BattleState state, UnitId actor)
    {
        if (!state.IsCombat || state.Status == BattleStatus.Ended)
        {
            return (state, []);
        }

        BattleUnit target = Unit(state, actor);
        List<UnitId> reactors = state.Units
            .Where(unit => CanRiposte(state, unit, target) && HasInitiative(unit.Resources, target.Resources))
            .OrderByDescending(unit => unit.Resources, TuShare)
            .ThenBy(unit => unit.Id)
            .Select(unit => unit.Id)
            .ToList();
        BattleState current = state;
        var shots = new List<ShotReport>();
        foreach (UnitId reactor in reactors)
        {
            if (current.Status == BattleStatus.Ended || !CanRiposte(current, Unit(current, reactor), Unit(current, actor)))
            {
                continue;
            }

            ShotResolution.Resolution shot = ShotResolution.Execute(current, reactor, actor, FireMode.Snap, riposte: true);
            if (!shot.Accepted)
            {
                throw new InvalidOperationException($"Riposte de {reactor} sur {actor} refusée ({shot.Refusal}) après son contrôle.");
            }

            current = shot.State;
            shots.Add(ShotReport.Of(shot, current, reactor, actor) with
            {
                IsRiposte = true,
                Chance = Unit(current, reactor).Side == Side.Player ? shot.Planned.Plan!.Chance : null,
            });
        }

        return (current, shots);
    }

    /// <summary>
    /// <see cref="Resolve"/> après une action du Joueur, avec ce que ces ripostes lui font perdre de vue (la mort de l'acteur
    /// éteint ce qu'il voyait) et l'issue éventuelle.
    /// </summary>
    internal static (BattleState State, RiposteOutcome Outcome) AfterPlayerAction(BattleState state, UnitId actor)
    {
        (BattleState next, IReadOnlyList<ShotReport> shots) = Resolve(state, actor);
        return shots.Count == 0
            ? (state, RiposteOutcome.None)
            : (next, new RiposteOutcome(
                shots,
                state.Units
                    .Where(unit => unit.Side != Side.Player && state.IsVisibleToPlayer(unit) && !next.IsVisibleToPlayer(Unit(next, unit.Id)))
                    .Select(unit => unit.Id)
                    .ToList(),
                next.LostToMemory(state, Side.Player),
                next.Outcome));
    }

    /// <summary>
    /// Conditions de M8-C19 : unité apte et armée d'un camp ennemi de l'acteur conscient, qui le voit elle-même, et dont le tir
    /// instantané est planifié sans refus (portée, exposition, cartouche, TU) ni rotation, avec une chance non nulle.
    /// </summary>
    private static bool CanRiposte(BattleState state, BattleUnit reactor, BattleUnit actor)
    {
        if (!ShotPlanning.AreEnemies(reactor.Side, actor.Side)
            || !actor.Condition.IsConscious()
            || !reactor.Condition.IsFit()
            || reactor.Combat is null
            || reactor.Profile?.Combat is null
            || !state.Perception.Sightings.Any(pair => pair.Observer == reactor.Id && pair.Target == actor.Id))
        {
            return false;
        }

        ShotPlanning.Outcome planned = ShotPlanning.Plan(state, reactor, actor.Id, FireMode.Snap);
        return planned is { Refusal: ShotRefusal.None, Plan: { RotationEighths: 0, Chance: > 0 } };
    }

    /// <summary>Part de TU du réacteur au moins égale à celle de l'acteur (M8-C20), comparée exactement.</summary>
    private static bool HasInitiative(UnitResources reactor, UnitResources actor) => TuShare.Compare(reactor, actor) >= 0;

    /// <summary>Ordre des parts de TU, TU courants / TU maximaux, par produits croisés (M8-I02).</summary>
    private static readonly Comparer<UnitResources> TuShare =
        Comparer<UnitResources>.Create((first, second) => ((long)first.Tu * second.MaxTu).CompareTo((long)second.Tu * first.MaxTu));

    private static BattleUnit Unit(BattleState state, UnitId id) => state.Units.Single(unit => unit.Id == id);
}
