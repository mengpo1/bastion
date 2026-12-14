namespace Bastion.Simulation.Battle;

/// <summary>
/// Rechargement (M8-C02) : action distincte, au coût en TU de l'arme, sans énergie. Elle engage le chargeur le plus plein
/// de la réserve ; le chargeur retiré y retourne s'il contient encore des cartouches, et disparaît s'il est vide. Refusée
/// sans coût, dans cet ordre : chargeur engagé plein, réserve vide, TU insuffisantes. Ni la perception ni les connaissances
/// déclarées ne changent (M8-C14).
/// </summary>
internal static class Reloading
{
    /// <summary>Rechargement de <paramref name="unit"/>, unité combattante d'une bataille de combat, sans contrôle de commande.</summary>
    internal static ReloadResult Reload(BattleState state, UnitId unit)
    {
        BattleUnit actor = state.Units.Single(candidate => candidate.Id == unit);
        Combatant combat = actor.Combat!;
        Weapon weapon = actor.Profile!.Combat!.Weapon;
        int before = combat.LoadedRounds;
        ReloadRefusal refusal = before >= weapon.MagazineCapacity ? ReloadRefusal.MagazineFull
            : combat.SpareMagazines.Count == 0 ? ReloadRefusal.NoSpareMagazine
            : weapon.ReloadTu > actor.Resources.Tu ? ReloadRefusal.InsufficientTu
            : ReloadRefusal.None;
        if (refusal != ReloadRefusal.None)
        {
            return new ReloadResult(state, unit, BattleCommandRefusal.None, refusal, weapon.ReloadTu, before, null);
        }

        // Réserve rangée du plus plein au moins plein : le premier chargeur est le plus plein.
        int engaged = combat.SpareMagazines[0];
        IEnumerable<int> spares = combat.SpareMagazines.Skip(1);
        if (before > 0)
        {
            spares = spares.Append(before);
        }

        BattleUnit reloaded = actor with
        {
            Resources = actor.Resources with { Tu = actor.Resources.Tu - weapon.ReloadTu },
            Combat = (combat with { LoadedRounds = engaged, SpareMagazines = spares.ToList() }).Normalized(),
        };
        var units = new ValueList<BattleUnit>(state.Units.Select(candidate => candidate.Id == unit ? reloaded : candidate));
        BattleState next = state.WithKnowledge(units, state.Obstructions, state.Perception);
        return new ReloadResult(next, unit, BattleCommandRefusal.None, ReloadRefusal.None, weapon.ReloadTu, before, engaged);
    }
}
