using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Résolution d'un tir (M8-C03 à M8-C09 ; mandat LOT-1W, §11 et §12), pour une unité de l'un ou l'autre camp. Étapes : la
/// planification sur la connaissance du camp (<see cref="ShotPlanning"/>), sans mutation ; puis, si une rotation est
/// nécessaire, le contrôle réel de son volume balayé ; enfin l'exécution, qui n'a lieu que si toutes les conditions sont
/// réunies. Un refus ne débite rien, ne consomme ni cartouche ni tirage ; seule la rotation bloquée sur l'état réel révèle,
/// par obstruction au camp du tireur, les unités cachées en cause (M7-C04), et aucun tir n'a lieu après elle.
/// </summary>
/// <remarks>
/// Exécution d'un tir accepté, dans cet ordre : rotation éventuelle (orientation, perception réévaluée pour le tireur,
/// expiration de ses déclarations, M8-C14 ; une découverte n'interrompt pas le tir) ; débit des TU du mode et de la rotation
/// et consommation d'une cartouche ; tirage du touché de 1 à 100, puis, en cas de coup au but, tirage de l'intensité de 50 à
/// 150 % ; dégâts ; révélation du tireur au camp visé, touché ou manqué (M8-C09) ; mort éventuelle de la cible
/// (<see cref="Casualties.Wound"/>), puis vérification de l'issue. La chance appliquée est celle de la planification,
/// donc de l'aperçu.
/// </remarks>
internal static class ShotResolution
{
    /// <summary>Détail d'une résolution, pour le compte rendu du Joueur ou du contrôleur.</summary>
    internal sealed record Resolution(
        BattleState State,
        ShotPlanning.Outcome Planned,
        ShotRefusal Refusal,
        int? Roll,
        int? Intensity,
        int Damage,
        bool Killed,
        Direction? FallOrientation,
        IReadOnlyList<KnownUnit> RevealedByObstruction,
        IReadOnlyList<KnownUnit> Encountered)
    {
        internal bool Accepted => Refusal == ShotRefusal.None;
    }

    /// <summary>
    /// Tir de <paramref name="shooter"/>, unité combattante apte, sur <paramref name="target"/>, dans une bataille de combat
    /// non terminée ; les contrôles de commande sont faits par l'appelant. <paramref name="riposte"/> : tir fait pendant la phase
    /// du camp visé (M8-C19), dont la révélation expire à la fin de cette phase (M8-C21).
    /// </summary>
    internal static Resolution Execute(BattleState state, UnitId shooter, UnitId target, FireMode mode, bool riposte = false)
    {
        BattleUnit actor = state.Units.Single(unit => unit.Id == shooter);
        ShotPlanning.Outcome planned = ShotPlanning.Plan(state, actor, target, mode);
        if (planned.Refusal != ShotRefusal.None)
        {
            return Refused(state, planned, planned.Refusal);
        }

        ShotPlan plan = planned.Plan!;
        BattleState current = state;
        IReadOnlyList<KnownUnit> encountered = [];
        if (plan.RotationEighths > 0)
        {
            // Contrôle réel du seul sens retenu, sans repli (M7-C04).
            (bool mapFree, List<BattleUnit> blockers) = BattleActions.RotationBlockers(state, actor, plan.FinalOrientation, plan.RotationSense);
            if (!mapFree || blockers.Count > 0)
            {
                List<BattleUnit> hidden = blockers.Where(blocker => !state.IsKnownTo(actor.Side, blocker)).OrderBy(blocker => blocker.Id).ToList();
                BattleState revealedState = hidden.Count == 0
                    ? state
                    : state.WithKnowledge(
                        state.Units,
                        state.Obstructions.Concat(hidden.Select(blocker => new Obstruction(shooter, blocker.Id))),
                        state.Perception);
                List<KnownUnit> revealed = actor.Side == Side.Player
                    ? hidden.Select(blocker => BattleState.Describe(blocker, null, [KnowledgeBasis.Obstruction])).ToList()
                    : [];
                return Refused(revealedState, planned, ShotRefusal.Blocked) with { RevealedByObstruction = revealed };
            }

            if (actor.Side == Side.Player)
            {
                encountered = BattleActions.RotationEncounters(state, actor, plan.FinalOrientation, plan.RotationSense);
            }

            BattleUnit turned = actor with { Orientation = plan.FinalOrientation };
            var rotatedUnits = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == shooter ? turned : unit));
            current = state
                .WithKnowledge(rotatedUnits, state.Obstructions, state.Perception.Update(state.Map, rotatedUnits, shooter))
                .AfterEffectiveChange(shooter);
        }

        // Débit, cartouche consommée, touché ou manqué.
        BattleUnit firing = current.Units.Single(unit => unit.Id == shooter);
        Combatant fighter = firing.Combat!;
        BattleUnit fired = firing with
        {
            Resources = firing.Resources with { Tu = firing.Resources.Tu - plan.TotalTu },
            Combat = fighter with { LoadedRounds = fighter.LoadedRounds - 1 },
        };
        var firedUnits = new ValueList<BattleUnit>(current.Units.Select(unit => unit.Id == shooter ? fired : unit));
        current = current.WithKnowledge(firedUnits, current.Obstructions, current.Perception);

        CombatState combat = current.Combat!;
        (int roll, RandomStream stream) = combat.Random.Draw(1, 100);
        int? intensity = null;
        int damage = 0;
        if (roll <= plan.Chance)
        {
            (int drawn, stream) = stream.Draw(50, 150);
            intensity = drawn;
            damage = HitChance.Damage(firing.Profile!.Combat!.Weapon.Power, drawn);
        }

        BattleUnit victim = current.Units.Single(unit => unit.Id == target);
        current = current.WithCombat((combat with { Random = stream }).Reveal(shooter, firing.Side, victim.Side, current.Turn, riposte));

        bool killed = false;
        Direction? fall = null;
        if (intensity is not null)
        {
            (current, killed, fall) = Casualties.Wound(current, target, damage);
            if (killed)
            {
                // Le résultat du tir est restitué au camp du tireur : il a observé cette mort, même sans voir la cible (M8-C16).
                current = current.WithCombat(current.Combat!.Forget(firing.Side, target));
            }
        }

        return new Resolution(current, planned, ShotRefusal.None, roll, intensity, damage, killed, fall, [], encountered);
    }

    private static Resolution Refused(BattleState state, ShotPlanning.Outcome planned, ShotRefusal refusal) =>
        new(state, planned, refusal, null, null, 0, false, null, [], []);
}
