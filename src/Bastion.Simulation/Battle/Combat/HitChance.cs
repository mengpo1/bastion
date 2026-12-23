using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Arithmétique exacte du tir (M8-C05, M8-C08, M8-I02) : distance horizontale, chance de toucher et dégâts, en entiers,
/// sans virgule flottante ni epsilon. La distance entre deux centres de cases vaut √n cases, n entier, irrationnelle en
/// général ; la chance l'emploie sans approximation, par un encadrement entier exact de la racine.
/// </summary>
internal static class HitChance
{
    /// <summary>Nombre de points d'exposition d'une cible (M8-C04, CB3).</summary>
    internal const int ExposurePoints = 18;

    /// <summary>
    /// Carré de la distance horizontale, en cases, entre les centres des cases de référence <paramref name="from"/> et
    /// <paramref name="to"/> (M8-C05 ; pour un couché, la case de la tête, qui est sa case de référence).
    /// </summary>
    internal static long DistanceSquared(GridPosition from, GridPosition to)
    {
        long columns = (long)to.Column - from.Column;
        long rows = (long)to.Row - from.Row;
        return (columns * columns) + (rows * rows);
    }

    /// <summary>La distance √n ne dépasse-t-elle pas <paramref name="rangeCells"/> cases : n ≤ portée² ?</summary>
    internal static bool WithinRange(long distanceSquared, int rangeCells) => distanceSquared <= (long)rangeCells * rangeCells;

    /// <summary>
    /// Chance de toucher, en pourcentage entier de 0 à 100 (M8-C05, M8-C15) : précision brute = précision de base +
    /// modificateur du mode + modificateur du profil de distance − pente × max(0, √n − portée efficace) ; chance =
    /// min(précision brute, 100) × exposition / 18, arrondie une seule fois au plus proche, la moitié vers le haut, puis
    /// bornée entre 0 et 100. La pente est donnée en demi-points par case. Calcul exact : le profil et la perte sont
    /// affines par morceaux en √n et le profil est nul là où la perte ne l'est pas (son dernier point est au plus à la
    /// portée efficace) ; la précision brute vaut donc (P + Q√n) / W, P, Q et W entiers, W positif. Elle atteint 100 si
    /// P − 100 W + Q√n ≥ 0 ; sinon, avec k points exposés, l'arrondi vaut ⌊(2kP + 18W + 2kQ√n) / 36W⌋. Chacune de ces deux
    /// décisions ne dépend que de la partie entière de c√n (<see cref="FloorOfRootMultiple"/>). Sans profil donné, le modificateur
    /// de profil est nul.
    /// </summary>
    internal static int Chance(
        int baseAccuracy,
        int modeModifier,
        int lossHalfPoints,
        int effectiveRangeCells,
        long distanceSquared,
        int exposedPoints,
        IReadOnlyList<DistancePoint>? distanceProfile = null)
    {
        long precision = (long)baseAccuracy + modeModifier;
        long p;
        long q;
        long w;
        if (distanceSquared > (long)effectiveRangeCells * effectiveRangeCells)
        {
            p = checked((2 * precision) + ((long)lossHalfPoints * effectiveRangeCells));
            q = -(long)lossHalfPoints;
            w = 2;
        }
        else
        {
            (long constant, long slope, long divisor) = ProfileModifier(distanceProfile ?? [], distanceSquared);
            p = checked((precision * divisor) + constant);
            q = slope;
            w = divisor;
        }

        long k = exposedPoints;
        if (checked(p - (100 * w) + FloorOfRootMultiple(q, distanceSquared)) >= 0)
        {
            // Précision bornée à 100 avant le facteur d'exposition (RA-A3).
            return (int)FloorDivide((100 * k) + 9, 18);
        }

        long numerator = checked((2 * k * p) + (18 * w) + FloorOfRootMultiple(2 * k * q, distanceSquared));
        return (int)Math.Clamp(FloorDivide(numerator, checked(36 * w)), 0, 100);
    }

    /// <summary>
    /// Modificateur du profil de distance (M8-C15) à √<paramref name="distanceSquared"/> cases, sous la forme exacte
    /// (Constant + Slope × √n) / Divisor, Divisor positif.
    /// </summary>
    internal static (long Constant, long Slope, long Divisor) ProfileModifier(IReadOnlyList<DistancePoint> profile, long distanceSquared)
    {
        for (int index = 0; index < profile.Count; index++)
        {
            DistancePoint next = profile[index];
            if (distanceSquared > (long)next.DistanceCells * next.DistanceCells)
            {
                continue;
            }

            if (index == 0)
            {
                return (next.Modifier, 0, 1);
            }

            DistancePoint previous = profile[index - 1];
            long divisor = (long)next.DistanceCells - previous.DistanceCells;
            long slope = (long)next.Modifier - previous.Modifier;
            return (checked((previous.Modifier * divisor) - (slope * previous.DistanceCells)), slope, divisor);
        }

        return (0, 0, 1);
    }

    /// <summary>Partie entière exacte de <paramref name="factor"/> × √<paramref name="square"/>, facteur négatif compris.</summary>
    internal static long FloorOfRootMultiple(long factor, long square)
    {
        long squared = checked(factor * factor * square);
        long root = IntegerSquareRoot(squared);
        return factor >= 0 ? root
            : root * root == squared ? -root
            : -root - 1;
    }

    /// <summary>
    /// Dégâts d'un coup au but (M8-C08) : puissance × intensité / 100, arrondis au plus proche, la moitié vers le haut.
    /// </summary>
    internal static int Damage(int power, int intensityPercent) => (int)FloorDivide(checked(((long)power * intensityPercent) + 50), 100);

    /// <summary>Partie entière de la racine carrée d'un entier positif ou nul, exacte (méthode de Newton en entiers).</summary>
    internal static long IntegerSquareRoot(long value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Racine d'un nombre négatif.");
        }

        long current = value;
        long next = (value / 2) + (value & 1);
        while (next < current)
        {
            current = next;
            next = (current + (value / current)) / 2;
        }

        return current;
    }

    /// <summary>Division entière arrondie vers −∞.</summary>
    internal static long FloorDivide(long numerator, long denominator)
    {
        long quotient = numerator / denominator;
        return (numerator % denominator != 0) && ((numerator < 0) != (denominator < 0)) ? quotient - 1 : quotient;
    }
}
