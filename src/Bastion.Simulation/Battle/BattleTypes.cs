using System.Collections;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Camps d'une bataille (QO-01), dans l'ordre fixe de leurs phases au sein d'un cycle : Joueur, Hostile, Neutre
/// (M6-C05). L'ordre des valeurs est significatif.
/// </summary>
public enum Side
{
    Player,
    Hostile,
    Neutral,
}

/// <summary>
/// État tactique d'une unité (M6-C01). Seule une unité consciente apte est apte (A-2) ; l'aptitude ne dépend jamais
/// des soldes de TU ou d'énergie. Les unités conscientes, aptes ou inaptes, récupèrent à l'entrée de la phase de leur
/// camp ; les inconscientes et les mortes ne récupèrent pas (A-10.1).
/// </summary>
public enum UnitCondition
{
    ConsciousFit,
    ConsciousUnfit,
    Unconscious,
    Dead,
}

/// <summary>Posture d'une unité (M6-C01). Aucun changement de posture n'existe dans MEC-0006 (section 9 ; 1Q-T1).</summary>
public enum Posture
{
    Standing,
    Kneeling,
    Prone,
}

/// <summary>
/// Identifiant d'unité, unique dans une bataille (A-10.6). Égalité et ordre ordinaux : l'ordre canonique des unités
/// est celui de leurs identifiants (QO-13, CT-11).
/// </summary>
public readonly record struct UnitId(string Value) : IComparable<UnitId>
{
    public int CompareTo(UnitId other) => string.CompareOrdinal(Value, other.Value);

    public override string ToString() => Value ?? string.Empty;
}

/// <summary>Propriétés des états tactiques utilisées par les règles.</summary>
internal static class UnitConditionExtensions
{
    /// <summary>Consciente, apte ou inapte : récupère à l'entrée de phase (A-10.1) et occupe son volume (L878, A-5).</summary>
    internal static bool IsConscious(this UnitCondition condition) =>
        condition is UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit;

    /// <summary>Apte au sens d'A-2 : évaluée par l'état tactique seul.</summary>
    internal static bool IsFit(this UnitCondition condition) => condition == UnitCondition.ConsciousFit;
}

/// <summary>
/// Liste immuable à égalité de valeur : deux listes sont égales si elles ont les mêmes éléments dans le même ordre.
/// Elle donne aux résultats publics (erreurs, unités d'une vue) une égalité structurelle, utile pour comparer deux
/// exécutions (INV-6). Choix technique, sans valeur de règle.
/// </summary>
internal sealed class ValueList<T> : IReadOnlyList<T>, IEquatable<ValueList<T>>
{
    private readonly T[] _items;

    internal ValueList(IEnumerable<T> items) => _items = items.ToArray();

    public int Count => _items.Length;

    public T this[int index] => _items[index];

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_items).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool Equals(ValueList<T>? other) => other is not null && _items.SequenceEqual(other._items);

    public override bool Equals(object? obj) => Equals(obj as ValueList<T>);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (T item in _items)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }

    public override string ToString() => $"[{string.Join(", ", _items)}]";
}
