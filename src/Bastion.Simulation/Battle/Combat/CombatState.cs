using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Révélation temporaire du tireur (M8-C09, section 4 de <c>MEC-0008</c>) : après un tir accepté de
/// <paramref name="Shooter"/>, le camp visé <paramref name="Observer"/> le connaît par cette source, indépendante des
/// autres, jusqu'au premier des trois événements : premier pas exécuté et accepté du tireur, mort du tireur, clôture de la
/// phase <paramref name="ExpirySide"/> du tour <paramref name="ExpiryTurn"/>, première phase complète du camp visé qui
/// commence après le tir. Un nouveau tir accepté la remplace, avec l'échéance de ce dernier tir. Donnée interne de l'état.
/// </summary>
internal readonly record struct ShotReveal(UnitId Shooter, Side Observer, int ExpiryTurn, Side ExpirySide);

/// <summary>
/// Mémoire de phase (M8-C16) : le camp <paramref name="Observer"/> a vu l'unité ennemie <paramref name="Unit"/>, consciente,
/// pendant sa phase en cours ; le reste est l'état dans lequel il l'a vue en dernier. Instantané : il ne lit jamais l'état
/// réel ultérieur de l'unité (M8-I06). Donnée interne de l'état.
/// </summary>
internal readonly record struct PhaseMemory(
    Side Observer, UnitId Unit, UnitCondition Condition, Posture Posture, GridPosition Position, Direction Orientation, UnitBody Body,
    Lean Lean)
{
    internal static PhaseMemory Of(Side observer, BattleUnit seen) =>
        new(observer, seen.Id, seen.Condition, seen.Posture, seen.Position, seen.Orientation, seen.Body, seen.Lean);

    /// <summary>L'unité dans son état mémorisé ; son identité, son camp et le gabarit de son type ne changent pas.</summary>
    internal BattleUnit Recall(BattleUnit unit) =>
        unit with { Condition = Condition, Posture = Posture, Position = Position, Orientation = Orientation, Body = Body, Lean = Lean };
}

/// <summary>
/// État propre à une bataille de combat (<c>MEC-0008</c>, T1 et T1b) : tables de conversion, flux de tirages, révélations
/// temporaires des tireurs, mémoires de phase et issue. Absent (<c>null</c>) d'une bataille qui n'est pas un scénario de combat : aucune règle
/// de combat ne s'y applique (M8-I01). Immuable.
/// </summary>
internal sealed record CombatState(
    CombatTables Tables, RandomStream Random, ValueList<ShotReveal> Reveals, ValueList<PhaseMemory> Memories, BattleOutcome? Outcome)
{
    /// <summary>État initial d'un scénario de combat : aucune révélation, aucune mémoire, aucune issue, flux de la graine.</summary>
    internal static CombatState Start(CombatSettings settings) =>
        new(settings.Tables, RandomStream.FromSeed(settings.Seed), new ValueList<ShotReveal>([]), new ValueList<PhaseMemory>([]), null);

    /// <summary>Le camp connaît-il l'unité par la révélation d'un de ses tirs ?</summary>
    internal bool IsRevealed(Side observer, UnitId unit) => Reveals.Any(reveal => reveal.Observer == observer && reveal.Shooter == unit);

    /// <summary>
    /// Révélation d'un tir accepté de <paramref name="shooter"/>, du camp <paramref name="shooterSide"/>, sur le camp
    /// <paramref name="observer"/>, pendant la phase de son camp au tour <paramref name="turn"/> : elle remplace celle de ce
    /// tireur pour ce camp. Échéance : la première phase du camp visé qui commence après le tir, au même tour si ce camp
    /// joue après celui du tireur dans le cycle (M6-C05), au tour suivant sinon (section 4 de <c>MEC-0008</c>). Une
    /// <paramref name="riposte"/> a lieu pendant la phase du camp visé : sa révélation expire à la fin de cette phase (M8-C21).
    /// </summary>
    internal CombatState Reveal(UnitId shooter, Side shooterSide, Side observer, int turn, bool riposte = false)
    {
        int expiryTurn = riposte || observer > shooterSide ? turn : checked(turn + 1);
        var reveal = new ShotReveal(shooter, observer, expiryTurn, observer);
        return this with
        {
            Reveals = Ordered(Reveals.Where(existing => !(existing.Shooter == shooter && existing.Observer == observer)).Append(reveal)),
        };
    }

    /// <summary>Fin des révélations d'un tireur : son premier pas exécuté et accepté, ou sa mort (M8-C09, événements 1 et 2).</summary>
    internal CombatState EndRevealsOf(UnitId shooter) =>
        Reveals.Any(reveal => reveal.Shooter == shooter)
            ? this with { Reveals = Ordered(Reveals.Where(reveal => reveal.Shooter != shooter)) }
            : this;

    /// <summary>
    /// Clôture de la phase de <paramref name="side"/> au tour <paramref name="turn"/> : seules les révélations qui y arrivent
    /// à échéance (M8-C09, événement 3 ; R6) et les mémoires de phase de ce camp (M8-C16) disparaissent, ensemble. Aucune
    /// autre source n'est réévaluée.
    /// </summary>
    internal CombatState ClosePhase(int turn, Side side) =>
        this with
        {
            Reveals = Ordered(Reveals.Where(reveal => !(reveal.ExpiryTurn == turn && reveal.ExpirySide == side))),
            Memories = new ValueList<PhaseMemory>(Memories.Where(memory => memory.Observer != side)),
        };

    /// <summary>Mémoire de phase que le camp garde de l'unité (M8-C16), ou <c>null</c>.</summary>
    internal PhaseMemory? MemoryOf(Side observer, UnitId unit)
    {
        foreach (PhaseMemory memory in Memories)
        {
            if (memory.Observer == observer && memory.Unit == unit)
            {
                return memory;
            }
        }

        return null;
    }

    /// <summary>
    /// Mémoire de phase du camp <paramref name="active"/>, dont la phase est en cours (M8-C16) : chaque ennemi conscient
    /// qu'il voit y entre, ou y est mis à jour ; un ennemi qu'il voit mort ou inconscient en sort. Les autres souvenirs sont
    /// gardés tels quels, sans lire l'état réel de leur unité. Les Neutres n'ont pas de mémoire et n'y entrent pas.
    /// </summary>
    internal CombatState Remember(Side active, IReadOnlyList<BattleUnit> units, Perception perception)
    {
        List<BattleUnit> seen = units
            .Where(unit => ShotPlanning.AreEnemies(active, unit.Side) && perception.Sees(active, unit.Id))
            .ToList();
        if (seen.Count == 0)
        {
            return this;
        }

        var memories = new ValueList<PhaseMemory>(Memories
            .Where(memory => memory.Observer != active || seen.All(unit => unit.Id != memory.Unit))
            .Concat(seen.Where(unit => unit.Condition.IsConscious()).Select(unit => PhaseMemory.Of(active, unit)))
            .OrderBy(memory => memory.Observer)
            .ThenBy(memory => memory.Unit));
        return memories.Equals(Memories) ? this : this with { Memories = memories };
    }

    /// <summary>Le camp a observé la mort de l'unité (M8-C16) : il ne la garde plus en mémoire.</summary>
    internal CombatState Forget(Side observer, UnitId unit) =>
        this with { Memories = new ValueList<PhaseMemory>(Memories.Where(memory => memory.Observer != observer || memory.Unit != unit)) };

    private static ValueList<ShotReveal> Ordered(IEnumerable<ShotReveal> reveals) =>
        new(reveals.OrderBy(reveal => reveal.Observer).ThenBy(reveal => reveal.Shooter));
}
