namespace Bastion.Simulation.Battle;

/// <summary>
/// Flux déterministe de tirages d'une bataille de combat (M8-C07, M8-I03, EN-10 par renvoi) : une graine par bataille,
/// un flux immuable, des tirages entiers uniformes. Mêmes graine et suite de tirages : mêmes valeurs. Seuls les tirs
/// acceptés tirent (touché, puis intensité en cas de coup au but) ; les refus et les aperçus ne tirent jamais.
/// </summary>
/// <remarks>
/// Choix technique : générateur SplitMix64 (état de 64 bits, incrément constant, mélange en trois passes), écrit ici pour
/// ne dépendre d'aucune implémentation de la plateforme ; tirage uniforme sans biais sur un intervalle par rejet des
/// valeurs de la dernière tranche incomplète. Les tests peuvent imposer les tirages par <see cref="Scripted"/>.
/// </remarks>
internal sealed class RandomStream
{
    private const ulong Increment = 0x9E3779B97F4A7C15UL;

    private readonly ulong _state;
    private readonly int[]? _script;

    private RandomStream(ulong state, int[]? script, long draws)
    {
        _state = state;
        _script = script;
        Draws = draws;
    }

    /// <summary>Nombre de tirages déjà effectués depuis la création de la bataille.</summary>
    internal long Draws { get; }

    /// <summary>Flux d'une graine.</summary>
    internal static RandomStream FromSeed(ulong seed) => new(seed, null, 0);

    /// <summary>
    /// Flux imposé, pour les tests : chaque tirage rend la valeur suivante de <paramref name="values"/>, qui doit être dans
    /// l'intervalle demandé ; un tirage de trop, ou hors de l'intervalle, lève <see cref="InvalidOperationException"/>.
    /// </summary>
    internal static RandomStream Scripted(params int[] values) => new(0, values.ToArray(), 0);

    /// <summary>Tirage entier uniforme de <paramref name="min"/> à <paramref name="max"/> compris, et le flux suivant.</summary>
    internal (int Value, RandomStream Next) Draw(int min, int max)
    {
        if (max < min)
        {
            throw new ArgumentOutOfRangeException(nameof(max), max, "Intervalle de tirage vide.");
        }

        if (_script is not null)
        {
            if (Draws >= _script.Length)
            {
                throw new InvalidOperationException($"Tirage imposé nº {Draws + 1} absent : {_script.Length} tirages prévus.");
            }

            int scripted = _script[Draws];
            if (scripted < min || scripted > max)
            {
                throw new InvalidOperationException($"Tirage imposé nº {Draws + 1} hors de l'intervalle {min} à {max} : {scripted}.");
            }

            return (scripted, new RandomStream(_state, _script, Draws + 1));
        }

        ulong span = (ulong)((long)max - min + 1);
        ulong excess = ((ulong.MaxValue % span) + 1) % span;
        ulong state = _state;
        long draws = Draws;
        while (true)
        {
            state = unchecked(state + Increment);
            ulong value = Mix(state);
            if (value <= ulong.MaxValue - excess)
            {
                return ((int)((long)min + (long)(value % span)), new RandomStream(state, null, draws + 1));
            }
        }
    }

    private static ulong Mix(ulong z)
    {
        unchecked
        {
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }

    public override bool Equals(object? obj) =>
        obj is RandomStream other && _state == other._state && Draws == other.Draws && ReferenceEquals(_script, other._script);

    public override int GetHashCode() => HashCode.Combine(_state, Draws);
}
