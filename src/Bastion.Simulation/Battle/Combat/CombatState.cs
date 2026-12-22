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
/// État propre à une bataille de combat (<c>MEC-0008</c>, T1) : tables de conversion, flux de tirages, révélations
/// temporaires des tireurs et issue. Absent (<c>null</c>) d'une bataille qui n'est pas un scénario de combat : aucune règle
/// de combat ne s'y applique (M8-I01). Immuable.
/// </summary>
internal sealed record CombatState(CombatTables Tables, RandomStream Random, ValueList<ShotReveal> Reveals, BattleOutcome? Outcome)
{
    /// <summary>État initial d'un scénario de combat : aucune révélation, aucune issue, flux de la graine.</summary>
    internal static CombatState Start(CombatSettings settings) =>
        new(settings.Tables, RandomStream.FromSeed(settings.Seed), new ValueList<ShotReveal>([]), null);

    /// <summary>Le camp connaît-il l'unité par la révélation d'un de ses tirs ?</summary>
    internal bool IsRevealed(Side observer, UnitId unit) => Reveals.Any(reveal => reveal.Observer == observer && reveal.Shooter == unit);

    /// <summary>
    /// Révélation d'un tir accepté de <paramref name="shooter"/>, du camp <paramref name="shooterSide"/>, sur le camp
    /// <paramref name="observer"/>, pendant la phase de son camp au tour <paramref name="turn"/> : elle remplace celle de ce
    /// tireur pour ce camp. Échéance : la première phase du camp visé qui commence après le tir, au même tour si ce camp
    /// joue après celui du tireur dans le cycle (M6-C05), au tour suivant sinon (section 4 de <c>MEC-0008</c>).
    /// </summary>
    internal CombatState Reveal(UnitId shooter, Side shooterSide, Side observer, int turn)
    {
        int expiryTurn = observer > shooterSide ? turn : checked(turn + 1);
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
    /// à échéance disparaissent (M8-C09, événement 3 ; R6). Aucune autre source n'est réévaluée.
    /// </summary>
    internal CombatState ClosePhase(int turn, Side side) =>
        Reveals.Any(reveal => reveal.ExpiryTurn == turn && reveal.ExpirySide == side)
            ? this with { Reveals = Ordered(Reveals.Where(reveal => !(reveal.ExpiryTurn == turn && reveal.ExpirySide == side))) }
            : this;

    private static ValueList<ShotReveal> Ordered(IEnumerable<ShotReveal> reveals) =>
        new(reveals.OrderBy(reveal => reveal.Observer).ThenBy(reveal => reveal.Shooter));
}
