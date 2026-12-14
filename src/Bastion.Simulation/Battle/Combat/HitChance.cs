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
    /// Chance de toucher, en pourcentage entier de 0 à 100 (M8-C05) :
    /// (précision de base + modificateur du mode − pente × max(0, √n − portée efficace)) × exposition / 18, arrondie une
    /// seule fois au plus proche, la moitié vers le haut, puis bornée entre 0 et 100. La pente est donnée en demi-points
    /// par case. Calcul exact : avec k les points exposés, h la pente en demi-points, E la portée efficace et B + M la
    /// précision avant perte, 36 × valeur = A − C√n, où A = k (2 (B + M) + h E) et C = k h (au-delà de la portée efficace ;
    /// sinon A = 2 k (B + M) et C = 0). L'arrondi vaut ⌊(A + 18 − C√n) / 36⌋ ; avec t = ⌊C√n⌋ = ⌊√(C² n)⌋, c'est
    /// ⌊(A + 18 − t) / 36⌋ si C² n est un carré parfait, et ⌊(A + 17 − t) / 36⌋ sinon, C√n étant alors strictement entre t
    /// et t + 1.
    /// </summary>
    internal static int Chance(int baseAccuracy, int modeModifier, int lossHalfPoints, int effectiveRangeCells, long distanceSquared, int exposedPoints)
    {
        long precision = (long)baseAccuracy + modeModifier;
        long k = exposedPoints;
        long a;
        long c;
        if (distanceSquared <= (long)effectiveRangeCells * effectiveRangeCells)
        {
            a = checked(2 * k * precision);
            c = 0;
        }
        else
        {
            a = checked(k * ((2 * precision) + ((long)lossHalfPoints * effectiveRangeCells)));
            c = checked(k * lossHalfPoints);
        }

        long squared = checked(c * c * distanceSquared);
        long root = IntegerSquareRoot(squared);
        long numerator = root * root == squared ? checked(a + 18 - root) : checked(a + 17 - root);
        long rounded = FloorDivide(numerator, 36);
        return (int)Math.Clamp(rounded, 0, 100);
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
