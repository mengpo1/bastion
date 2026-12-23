using System.Globalization;
using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>Comptes rendus des commandes de combat, en français. Ils ne citent que ce que le Joueur a le droit de connaître.</summary>
internal static class CombatText
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    /// <summary>Motif d'un refus de tir, en minuscules et sans point final.</summary>
    internal static string Reason(ShotRefusal refusal) => refusal switch
    {
        ShotRefusal.UnknownTarget => "cible inconnue",
        ShotRefusal.NotEnemy => "la cible n'est pas un ennemi",
        ShotRefusal.TargetDown => "la cible n'est pas consciente",
        ShotRefusal.OutOfRange => "cible hors de portée",
        ShotRefusal.NoLineOfFire => "aucune ligne de tir dégagée (exposition nulle)",
        ShotRefusal.EmptyMagazine => "chargeur vide",
        ShotRefusal.InsufficientTu => "TU insuffisantes",
        ShotRefusal.Blocked => "la rotation nécessaire au tir est bloquée",
        ShotRefusal.None => "aucun refus",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Refus de tir inconnu."),
    };

    /// <summary>Motif d'un refus de rechargement, en minuscules et sans point final.</summary>
    internal static string Reason(ReloadRefusal refusal) => refusal switch
    {
        ReloadRefusal.MagazineFull => "chargeur engagé plein",
        ReloadRefusal.NoSpareMagazine => "aucun chargeur de réserve",
        ReloadRefusal.InsufficientTu => "TU insuffisantes",
        ReloadRefusal.None => "aucun refus",
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Refus de rechargement inconnu."),
    };

    /// <summary>Figures d'une planification : mode, distance, exposition, chance, coût et rotation.</summary>
    internal static string Figures(ShotPlan plan)
    {
        string rotation = plan.RotationEighths == 0
            ? "sans rotation"
            : $"rotation de {plan.RotationEighths} huitième{(plan.RotationEighths > 1 ? "s" : string.Empty)} de tour vers {plan.FinalOrientation} "
                + $"({plan.RotationTu} TU)";
        string profile = plan.ProfileModifier == 0 ? string.Empty : $" (précision {Signed(plan.ProfileModifier)})";
        return $"{BattleRules.Label(plan.Mode)}, distance {plan.DistanceCells.ToString("0.0", French)} cases{profile}, exposition "
            + $"{plan.ExposedPoints}/{ShotPlan.ExposurePointCount}, chance {plan.Chance} %, coût {plan.TotalTu} TU, {rotation}";
    }

    /// <summary>Modificateur de précision affiché avec son signe, au dixième de point près si besoin : « +25 », « +16,7 », « −5 ».</summary>
    internal static string Signed(double modifier) => modifier.ToString("+0.#;−0.#;0", French);

    internal static string Preview(ShotPreview preview)
    {
        if (preview.Refusal != BattleCommandRefusal.None)
        {
            return preview.Refusal == BattleCommandRefusal.Suspended
                ? $"Tir impossible. {BattleRules.SuspendedMessage}"
                : $"Tir impossible : {BattleRules.RefusalReason(preview.Refusal)}.";
        }

        string figures = preview.Plan is ShotPlan plan ? $" ({Figures(plan)})" : string.Empty;
        return preview.ShotRefusal == ShotRefusal.None
            ? $"Tir de {preview.Shooter} sur {preview.Target}{figures} ; TU restantes {preview.TuAfter}."
            : $"Tir de {preview.Shooter} sur {preview.Target} impossible : {Reason(preview.ShotRefusal)}{figures}.";
    }

    internal static IReadOnlyList<string> ShotLines(ShotResult result)
    {
        if (result.Refusal != BattleCommandRefusal.None)
        {
            return [result.Refusal == BattleCommandRefusal.Suspended
                ? $"Tir refusé. {BattleRules.SuspendedMessage}"
                : $"Tir refusé : {BattleRules.RefusalReason(result.Refusal)}."];
        }

        var lines = new List<string>();
        if (!result.Accepted)
        {
            lines.Add($"Tir de {result.Shooter} sur {result.Target} refusé : {Reason(result.ShotRefusal)} ; aucun coût.");
            Add(lines, result.RevealedByObstruction.Select(unit => unit.Id).ToList(), "révélée", " par blocage");
            return lines;
        }

        ShotPlan plan = result.Preview.Plan!;
        string outcome = !result.Hit
            ? $"manqué (tirage {result.Roll} pour {plan.Chance} %)"
            : $"touché (tirage {result.Roll} pour {plan.Chance} %), {result.Damage} de dégâts (intensité {result.Intensity} %)";
        lines.Add($"{result.Shooter} tire sur {result.Target} ({Figures(plan)}) : {outcome}.");
        if (result.TargetKilled)
        {
            lines.Add($"{result.Target} est mort.");
        }

        Add(lines, result.Encountered.Select(unit => unit.Id).ToList(), "rencontrée", " (rotation)");
        Add(lines, result.Sighted.Select(unit => unit.Id).ToList(), "repérée", " (vue)");
        if (result.Disappeared.Count > 0)
        {
            lines.Add($"{string.Join(", ", result.Disappeared)} {(result.Disappeared.Count > 1 ? "ne sont plus visibles" : "n'est plus visible")}.");
        }

        if (result.Remembered.Count > 0)
        {
            lines.Add($"{BattleState.LostToMemoryText(result.Remembered)}.");
        }

        // Issue due au tir lui-même ; celle d'une riposte est la dernière ligne des ripostes.
        if (result.State.Outcome is BattleOutcome reached && result.Ripostes.Outcome is null)
        {
            lines.Add(BattleRules.OutcomeMessage(reached));
        }

        lines.AddRange(result.Ripostes.Lines);

        return lines;
    }

    internal static string Reload(ReloadResult result)
    {
        if (result.Refusal != BattleCommandRefusal.None)
        {
            return result.Refusal == BattleCommandRefusal.Suspended
                ? $"Rechargement refusé. {BattleRules.SuspendedMessage}"
                : $"Rechargement refusé : {BattleRules.RefusalReason(result.Refusal)}.";
        }

        return result.ReloadRefusal == ReloadRefusal.None
            ? $"{result.Unit} recharge : {result.RoundsBefore} → {result.RoundsAfter} cartouches ; coût : {result.Cost} TU."
            : $"Rechargement de {result.Unit} refusé : {Reason(result.ReloadRefusal)} ; aucun coût.";
    }

    private static void Add(List<string> lines, List<UnitId> units, string participle, string how)
    {
        if (units.Count > 0)
        {
            lines.Add($"{string.Join(", ", units)} {(units.Count > 1 ? participle + "s" : participle)}{how}.");
        }
    }
}
