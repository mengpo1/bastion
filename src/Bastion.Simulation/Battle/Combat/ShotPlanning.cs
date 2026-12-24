using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Planification d'un tir (M8-C03 à M8-C06), sans mutation ni tirage, sur la seule connaissance du camp du tireur : elle
/// sert à l'aperçu, à l'ordre et au contrôleur Hostile (mandat LOT-1W, §9 et §11, étapes 1 à 3). Seul le contrôle réel
/// d'une rotation nécessaire, fait à l'exécution (<see cref="ShotResolution"/>), lit l'état réel.
/// </summary>
/// <remarks>
/// Ordre des contrôles, chacun refusant sans coût : cible connue du camp (sinon même réponse qu'une cible inexistante),
/// ennemie, consciente ; distance au plus la portée maximale ; exposition non nulle, depuis l'œil du tireur dans
/// l'orientation du tir ; cartouche dans le chargeur ; TU du mode et de la rotation ; enfin la rotation elle-même. Une
/// connaissance de la cible, quelle qu'en soit la source, ne donne pas de ligne de tir : seule la géométrie en donne une.
/// </remarks>
internal static class ShotPlanning
{
    /// <summary>
    /// Résultat d'une planification : refus éventuel ; planification, dès que la cible est reconnue et à portée ;
    /// <paramref name="KnownBlocked"/> : la rotation nécessaire, dont le sens est imposé, serait bloquée sur la vue du camp
    /// (carte ou unité connue). Ce dernier cas ne refuse pas l'ordre ici : l'exécution le refuse par le contrôle réel, qui
    /// révèle aussi les éventuelles unités cachées en cause (M7-C04) ; l'aperçu l'annonce comme un blocage.
    /// </summary>
    internal readonly record struct Outcome(ShotRefusal Refusal, ShotPlan? Plan, bool KnownBlocked);

    /// <summary>Planification du tir de <paramref name="shooter"/>, unité combattante, sur <paramref name="target"/>.</summary>
    internal static Outcome Plan(BattleState state, BattleUnit shooter, UnitId target, FireMode mode)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de tir inconnu.");
        }

        CombatState combat = state.Combat ?? throw new InvalidOperationException("Planification d'un tir hors d'une bataille de combat.");
        Combatant fighter = shooter.Combat ?? throw new InvalidOperationException($"L'unité {shooter.Id} n'est pas combattante.");
        UnitProfile profile = shooter.Profile ?? throw new InvalidOperationException($"L'unité {shooter.Id} n'a pas de profil.");
        Weapon weapon = profile.Combat?.Weapon ?? throw new InvalidOperationException($"Le profil de l'unité {shooter.Id} n'a pas d'arme.");

        // Cible telle que le camp la connaît : dans son état mémorisé si la mémoire de phase en est la seule source (M8-C16).
        if (state.Units.FirstOrDefault(unit => unit.Id == target) is not BattleUnit real
            || state.AsKnownTo(shooter.Side, real) is not BattleUnit aimed)
        {
            return new Outcome(ShotRefusal.UnknownTarget, null, false);
        }

        if (!AreEnemies(shooter.Side, aimed.Side))
        {
            return new Outcome(ShotRefusal.NotEnemy, null, false);
        }

        if (!aimed.Condition.IsConscious())
        {
            return new Outcome(ShotRefusal.TargetDown, null, false);
        }

        long distanceSquared = HitChance.DistanceSquared(shooter.Position, aimed.Position);
        if (!HitChance.WithinRange(distanceSquared, weapon.MaximumRangeCells))
        {
            return new Outcome(ShotRefusal.OutOfRange, null, false);
        }

        Rotation rotation = NeededRotation(state, shooter, aimed);
        int width = state.Map.CellWidthMm;
        Point3 origin = BodyGeometry.Of(shooter with { Orientation = rotation.Final }, width).ShotOrigin;
        int exposed = Exposure.ExposedPoints(state.Map, origin, aimed);
        WeaponMode weaponMode = weapon.ModeOf(mode);
        int chance = HitChance.Chance(
            combat.Tables.BaseAccuracyOf(fighter.Dexterity),
            weaponMode.AccuracyModifier,
            combat.Tables.LossHalfPointsOf(fighter.Perception),
            weapon.EffectiveRangeCells,
            distanceSquared,
            exposed,
            weaponMode.DistanceProfile);
        var plan = new ShotPlan(
            mode,
            distanceSquared,
            exposed,
            chance,
            weaponMode.TuCost,
            rotation.Eighths,
            rotation.Sense,
            rotation.Final,
            checked(rotation.Eighths * profile.RotationTuPerEighth))
        {
            ProfileModifier = ProfileForDisplay(weaponMode, distanceSquared),
        };

        // La rotation de tir d'une unité penchée (M10-C08) relève de P-2 : d'ici là, aucune ne lui est possible.
        bool leanedRotation = shooter.Lean != Lean.None && rotation.Eighths > 0;
        ShotRefusal refusal = exposed == 0 ? ShotRefusal.NoLineOfFire
            : fighter.LoadedRounds == 0 ? ShotRefusal.EmptyMagazine
            : plan.TotalTu > shooter.Resources.Tu ? ShotRefusal.InsufficientTu
            : rotation.NoFreeSense || leanedRotation ? ShotRefusal.Blocked
            : ShotRefusal.None;
        return new Outcome(refusal, plan, refusal == ShotRefusal.None && rotation.KnownBlocked);
    }

    private static double ProfileForDisplay(WeaponMode mode, long distanceSquared)
    {
        (long constant, long slope, long divisor) = HitChance.ProfileModifier(mode.DistanceProfile, distanceSquared);
        return (constant + (slope * Math.Sqrt(distanceSquared))) / divisor;
    }

    /// <summary>Les deux camps sont-ils ennemis : Joueur et Hostile (les Neutres ne sont l'ennemi de personne, M8-C03) ?</summary>
    internal static bool AreEnemies(Side first, Side second) =>
        (first, second) is (Side.Player, Side.Hostile) or (Side.Hostile, Side.Player);

    /// <summary>
    /// Rotation nécessaire au tir (M8-C06) : aucune si au moins un point visé de la cible (M7-C02) est dans le champ du
    /// tireur (M7-C06, limites comprises, quelle que soit la distance) ; sinon le nombre minimal de huitièmes de tour qui l'y
    /// place. À égalité entre deux sens (deux orientations à même distance, ou demi-tour), le sens horaire s'il est libre
    /// sur la vue du camp, sinon l'antihoraire ; aucun libre : <see cref="Rotation.NoFreeSense"/>. Un seul sens possible :
    /// <see cref="Rotation.KnownBlocked"/> dit s'il est bloqué sur la vue du camp. L'œil suit l'orientation essayée.
    /// </summary>
    private static Rotation NeededRotation(BattleState state, BattleUnit shooter, BattleUnit target)
    {
        UnitProfile profile = shooter.Profile!;
        int width = state.Map.CellWidthMm;
        Point3[] aims = Perception.AimPoints(target, width);
        bool InField(Direction orientation)
        {
            Point3 eye = Perception.Eye(shooter with { Orientation = orientation }, width);
            return aims.Any(point => SightGeometry.InField(orientation, profile.FieldOfViewDegrees, eye, point));
        }

        Direction current = shooter.Orientation;
        if (InField(current))
        {
            return new Rotation(0, RotationSense.None, current, false, false);
        }

        for (int eighths = 1; eighths <= 4; eighths++)
        {
            var clockwise = (Direction)(((int)current + eighths) % 8);
            var counterClockwise = (Direction)(((int)current - eighths + 8) % 8);
            bool clockwiseFits = InField(clockwise);
            bool counterClockwiseFits = eighths == 4 ? clockwiseFits : InField(counterClockwise);
            if (clockwiseFits && counterClockwiseFits)
            {
                RotationSense? chosen = RotationRules.ChooseHalfTurn(
                    BattleActions.RotationFreeOnView(state, shooter, clockwise, RotationSense.Clockwise),
                    BattleActions.RotationFreeOnView(state, shooter, counterClockwise, RotationSense.CounterClockwise));
                return chosen switch
                {
                    RotationSense.Clockwise => new Rotation(eighths, RotationSense.Clockwise, clockwise, false, false),
                    RotationSense.CounterClockwise => new Rotation(eighths, RotationSense.CounterClockwise, counterClockwise, false, false),
                    _ => new Rotation(eighths, RotationSense.Clockwise, clockwise, true, true),
                };
            }

            if (clockwiseFits)
            {
                return new Rotation(
                    eighths, RotationSense.Clockwise, clockwise, false, !BattleActions.RotationFreeOnView(state, shooter, clockwise, RotationSense.Clockwise));
            }

            if (counterClockwiseFits)
            {
                return new Rotation(
                    eighths,
                    RotationSense.CounterClockwise,
                    counterClockwise,
                    false,
                    !BattleActions.RotationFreeOnView(state, shooter, counterClockwise, RotationSense.CounterClockwise));
            }
        }

        // Le champ minimal de 90° couvre, avec les huit orientations, toutes les directions du plan (limites comprises).
        throw new InvalidOperationException($"Aucune orientation de {shooter.Id} ne place {target.Id} dans son champ.");
    }

    /// <summary>Rotation nécessaire : huitièmes, sens, orientation finale ; aucun sens libre sur la vue ; sens imposé bloqué sur la vue.</summary>
    private readonly record struct Rotation(int Eighths, RotationSense Sense, Direction Final, bool NoFreeSense, bool KnownBlocked);
}
