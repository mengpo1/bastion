using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Dégâts et mort (M8-C08) : perte de points de vie, mort à zéro point de vie ou moins, chute du corps, réévaluation de la
/// perception, expirations, puis vérification de l'issue (M8-C13). Aucune armure, inconscience, blessure localisée ou
/// incapacité supplémentaire : une blessure n'est qu'une perte de points de vie.
/// </summary>
internal static class Casualties
{
    /// <summary>
    /// Applique <paramref name="damage"/> points de dégâts à <paramref name="target"/>. Sans mort, seuls ses points de vie
    /// changent. À zéro point de vie ou moins, l'unité meurt : ses points de vie valent 0, son corps tombe (<see cref="Fall"/>)
    /// depuis son volume neutre (un corps n'est jamais penché, M10-C01, M10-C06),
    /// la perception est réévaluée pour elle (elle cesse aussitôt d'informer son camp, M7-C09 annotée), ses déclarations et
    /// ses révélations de tireur expirent (M8-C14, M8-C09), puis l'issue est vérifiée. L'arme et les chargeurs restent
    /// associés au corps, sans récupération possible.
    /// </summary>
    internal static (BattleState State, bool Killed, Direction? FallOrientation) Wound(BattleState state, UnitId target, int damage)
    {
        BattleUnit victim = state.Units.Single(unit => unit.Id == target);
        Combatant combat = victim.Combat!;
        int remaining = combat.HitPoints - damage;
        if (remaining > 0)
        {
            BattleUnit wounded = victim with { Combat = combat with { HitPoints = remaining } };
            var units = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == target ? wounded : unit));
            return (state.WithKnowledge(units, state.Obstructions, state.Perception), false, null);
        }

        (Posture posture, Direction orientation, UnitBody body) = Fall(state.Map, victim);
        BattleUnit dead = victim with
        {
            Condition = UnitCondition.Dead,
            Posture = posture,
            Orientation = orientation,
            Body = body,
            Lean = Lean.None,
            Combat = combat with { HitPoints = 0 },
        };
        var after = new ValueList<BattleUnit>(state.Units.Select(unit => unit.Id == target ? dead : unit));
        BattleState next = state
            .WithKnowledge(after, state.Obstructions, state.Perception.Update(state.Map, after, target))
            .AfterEffectiveChange(target, died: true);
        BattleOutcome? outcome = OutcomeOf(next.Units);
        return (outcome is BattleOutcome reached ? next.Ended(reached) : next, true, posture == Posture.Prone ? orientation : null);
    }

    /// <summary>
    /// Issue de la bataille (M8-C13) : défaite si aucune unité du Joueur n'est apte, prioritaire ; sinon victoire si aucun
    /// Hostile n'est apte ; sinon aucune. Les Neutres n'interviennent pas.
    /// </summary>
    internal static BattleOutcome? OutcomeOf(IReadOnlyList<BattleUnit> units)
    {
        if (!units.Any(unit => unit.Side == Side.Player && unit.Condition.IsFit()))
        {
            return BattleOutcome.Defeat;
        }

        return units.Any(unit => unit.Side == Side.Hostile && unit.Condition.IsFit()) ? null : BattleOutcome.Victory;
    }

    /// <summary>
    /// Chute du corps (M8-C08) : couché, la tête sur sa case (ancrage de <c>MEC-0007</c>), (1) dans son orientation si le
    /// volume couché y tient, (2) sinon dans l'orientation opposée, (3) sinon dans la première orientation libre en tournant
    /// dans le sens horaire depuis la sienne, (4) sinon il conserve sa posture, son orientation et son volume. Une
    /// orientation est libre si le volume couché n'y chevauche ni un obstacle fixe ni le bord de la carte ; les autres
    /// unités ne gênent pas la chute (un corps peut en chevaucher une, M6-C01).
    /// </summary>
    internal static (Posture Posture, Direction Orientation, UnitBody Body) Fall(TacticalMap map, BattleUnit unit)
    {
        UnitBody prone = unit.Profile!.Prone.Body;
        var geometry = new StepGeometry(map, prone);
        int own = (int)unit.Orientation;
        int[] eighths = [0, 4, 1, 2, 3, 5, 6, 7];
        foreach (int turn in eighths)
        {
            var orientation = (Direction)((own + turn) % 8);
            if (geometry.RestIsFree(unit.Position, orientation))
            {
                return (Posture.Prone, orientation, prone);
            }
        }

        return (unit.Posture, unit.Orientation, unit.Body);
    }
}
