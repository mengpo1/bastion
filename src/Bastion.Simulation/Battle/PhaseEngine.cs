namespace Bastion.Simulation.Battle;

/// <summary>
/// Déroulement des phases (M6-C02 à M6-C06) : entrées de phase et récupérations, passages automatiques, contrôleurs
/// provisoires sans action, clôture du cycle et suspensions. Les phases Hostile et Neutre sont traitées dans la
/// commande qui les ouvre ; seule la phase Joueur attend une commande. L'aptitude est réévaluée à chaque entrée de
/// phase et à chaque clôture, sans supposer qu'elle est constante.
/// </summary>
internal static class PhaseEngine
{
    internal static BattleProgress Begin(BattleState created)
    {
        if (created.Status != BattleStatus.Created)
        {
            return Refused(created, BattleCommandRefusal.AlreadyStarted);
        }

        var events = new List<PhaseEvent>();
        var shots = new List<ShotReport>();
        BattleState state = Run(created, created.Turn, Side.Player, events, shots);
        return new BattleProgress(state, new ValueList<PhaseEvent>(events), BattleCommandRefusal.None, shots);
    }

    internal static BattleProgress EndPlayerPhase(BattleState state)
    {
        switch (state.Status)
        {
            case BattleStatus.Created:
                return Refused(state, BattleCommandRefusal.NotStarted);
            case BattleStatus.Suspended:
                return Refused(state, BattleCommandRefusal.Suspended);
            case BattleStatus.Ended:
                return Refused(state, BattleCommandRefusal.Ended);
        }

        var events = new List<PhaseEvent> { Marker(PhaseEventKind.PhaseEnded, state.Turn, Side.Player) };
        var shots = new List<ShotReport>();
        BattleState next = Run(ClosePhase(state, state.Turn, Side.Player), state.Turn, Side.Hostile, events, shots);
        return new BattleProgress(next, new ValueList<PhaseEvent>(events), BattleCommandRefusal.None, shots);
    }

    /// <summary>
    /// Ouvre la phase de <paramref name="side"/> au tour <paramref name="turn"/>, puis enchaîne les phases
    /// automatiques et les clôtures de cycle jusqu'à l'attente du Joueur ou à la suspension.
    /// </summary>
    private static BattleState Run(BattleState start, int turn, Side side, List<PhaseEvent> events, List<ShotReport> shots)
    {
        BattleState state = start;
        IReadOnlyList<BattleUnit> units = state.Units;
        while (true)
        {
            // Entrée de phase (A-10.2) : le camp devient actif, puis ses unités conscientes récupèrent une fois.
            events.Add(Marker(PhaseEventKind.PhaseEntered, turn, side));
            units = Recover(units, side, turn, events);
            if (!HasFitUnit(units, side))
            {
                // QO-09 : sans unité apte, la phase est passée automatiquement et comptée, y compris celle du Joueur.
                events.Add(Marker(PhaseEventKind.PhasePassedWithoutFitUnit, turn, side));
            }
            else if (side == Side.Player)
            {
                return state.With(new ValueList<BattleUnit>(units), turn, Side.Player, BattleStatus.AwaitingPlayer, null);
            }
            else if (side == Side.Hostile && state.IsCombat)
            {
                // Scénario de combat (M6-C03 modifiée par MEC-0008) : le contrôleur fait agir chaque Hostile apte selon
                // M8-C10, puis termine la phase ; la bataille peut s'y terminer (M8-C13).
                state = HostileController.Act(state.With(new ValueList<BattleUnit>(units), turn, Side.Hostile, state.Status, null), turn, shots);
                units = state.Units;
                if (state.Status == BattleStatus.Ended)
                {
                    return state;
                }

                events.Add(Marker(PhaseEventKind.ControllerEndedPhase, turn, side));
            }
            else
            {
                // QO-12 : le contrôleur provisoire termine la phase sans action.
                events.Add(Marker(PhaseEventKind.ControllerEndedPhase, turn, side));
            }

            // Clôture de la phase : seules les révélations de tireur qui y arrivent à échéance cessent (M8-C09, R6).
            state = ClosePhase(state, turn, side);

            if (side != Side.Neutral)
            {
                side = side == Side.Player ? Side.Hostile : Side.Neutral;
                continue;
            }

            // Clôture du cycle (M6-C05, M6-C06).
            if (HasFitUnit(units, Side.Player))
            {
                turn = checked(turn + 1);
                events.Add(Marker(PhaseEventKind.TurnStarted, turn, Side.Player));
                side = Side.Player;
                continue;
            }

            // Suspension sans nouvelle phase ni récupération ; le numéro du cycle achevé est conservé (B-6).
            SuspensionReason reason = HasFitUnit(units, Side.Hostile) || HasFitUnit(units, Side.Neutral)
                ? SuspensionReason.PlayerWithoutFitUnit
                : SuspensionReason.NoSideFit;
            events.Add(Marker(PhaseEventKind.Suspended, turn, Side.Neutral));
            return state.With(new ValueList<BattleUnit>(units), turn, Side.Neutral, BattleStatus.Suspended, reason);
        }
    }

    /// <summary>
    /// Récupération de chaque unité consciente du camp, apte ou inapte, une seule fois : TU = min(TU + récupération,
    /// plafond), et de même pour l'énergie, indépendamment (MEC-0004 §3.1, A-10.1). Les autres unités sont inchangées.
    /// </summary>
    private static List<BattleUnit> Recover(IReadOnlyList<BattleUnit> units, Side side, int turn, List<PhaseEvent> events)
    {
        var recovered = new List<BattleUnit>(units.Count);
        foreach (BattleUnit unit in units)
        {
            if (unit.Side != side || !unit.Condition.IsConscious())
            {
                recovered.Add(unit);
                continue;
            }

            UnitResources before = unit.Resources;
            UnitResources after = before with
            {
                Tu = CappedSum(before.Tu, before.TuRecovery, before.MaxTu),
                Energy = CappedSum(before.Energy, before.EnergyRecovery, before.MaxEnergy),
            };
            events.Add(new PhaseEvent(PhaseEventKind.Recovered, turn, side, unit.Id, before.Tu, after.Tu, before.Energy, after.Energy));
            recovered.Add(unit with { Resources = after });
        }

        return recovered;
    }

    /// <summary>Addition plafonnée sur 64 bits, comme celle de <c>TurnRules.EndTurn</c> : aucun débordement.</summary>
    private static int CappedSum(int current, int recovery, int max) => (int)Math.Min((long)current + recovery, max);

    private static bool HasFitUnit(IReadOnlyList<BattleUnit> units, Side side) =>
        units.Any(unit => unit.Side == side && unit.Condition.IsFit());

    private static PhaseEvent Marker(PhaseEventKind kind, int turn, Side side) => new(kind, turn, side, null, 0, 0, 0, 0);

    private static BattleProgress Refused(BattleState state, BattleCommandRefusal refusal) =>
        new(state, new ValueList<PhaseEvent>([]), refusal, []);

    /// <summary>
    /// Clôture de la phase de <paramref name="side"/> au tour <paramref name="turn"/> dans une bataille de combat : seules
    /// les révélations de tireur qui y arrivent à échéance cessent (M8-C09, événement 3) ; aucune réévaluation de la
    /// perception (M7-C09 annotée). Sans effet hors combat.
    /// </summary>
    private static BattleState ClosePhase(BattleState state, int turn, Side side) =>
        state.Combat is CombatState combat ? state.WithCombat(combat.ClosePhase(turn, side)) : state;
}
