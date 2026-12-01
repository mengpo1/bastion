using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Client;

/// <summary>
/// Scénarios de la scène de bataille (MEC-0006, tranche I1 ; mandat LOT-1Q-I1, §3.6). Ce sont des données de test au
/// sens d'A-10.4 (1P-Q6 c), et non des règles : le moteur les valide et décide de tout. Carte de 8 × 6 cases de
/// 1 500 mm, case infranchissable en (3,1), mur standard sur l'arête est de (2,0). Les emprises sont données en
/// largeur × profondeur × hauteur (Q1.6), les ressources selon le profil de test Q4.6.
/// </summary>
internal static class BattleScenarios
{
    /// <summary>Touche de la bataille principale.</summary>
    internal const int Main = 5;

    /// <summary>Touche de la variante 6 : P1, P2 et P3 conscientes inaptes ; le Joueur n'a plus d'unité apte.</summary>
    internal const int PlayerUnitsUnfit = 6;

    /// <summary>
    /// Touche de la variante 7 : celles de la variante 6, plus H1, H2, H3, H5, N1 et N3 conscientes inaptes ; aucun camp
    /// n'a d'unité apte.
    /// </summary>
    internal const int AllUnitsUnfit = 7;

    /// <summary>Unité Hostile cachée au Joueur : présente dans les données, absente de la vue du Joueur.</summary>
    internal static readonly UnitId HiddenUnit = new("H2");

    private static readonly UnitBody Standing = new(600m, 600m, 1800m);
    private static readonly UnitBody Kneeling = new(600m, 600m, 1200m);
    private static readonly UnitBody Lying = new(1200m, 600m, 500m);
    private static readonly UnitBody Wide = new(2400m, 600m, 1800m);
    private static readonly UnitBody Long = new(1500m, 600m, 1800m);

    /// <summary>Unités de la bataille principale, dans l'ordre du tableau du mandat.</summary>
    private static readonly BattleUnitSetup[] MainUnits =
    [
        Unit("P1", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 1, 4, Direction.N, Standing, 30, 50),
        Unit("P2", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 2, 4, Direction.NE, Standing, 60, 100),
        Unit("P3", Side.Player, UnitCondition.ConsciousFit, Posture.Kneeling, 3, 5, Direction.E, Kneeling, 0, 0),
        Unit("P4", Side.Player, UnitCondition.ConsciousUnfit, Posture.Prone, 1, 2, Direction.E, Lying, 10, 10),
        Unit("P5", Side.Player, UnitCondition.Dead, Posture.Prone, 2, 3, Direction.NE, Lying, 0, 0),
        Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 5, 1, Direction.S, Standing, 60, 100),
        Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 6, 1, Direction.S, Standing, 60, 100),
        Unit("H3", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 5, 4, Direction.N, Wide, 60, 100),
        Unit("H4", Side.Hostile, UnitCondition.Unconscious, Posture.Prone, 6, 3, Direction.N, Lying, 0, 0),
        Unit("H5", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 4, 0, Direction.N, Long, 60, 100),
        Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, Posture.Standing, 7, 5, Direction.W, Standing, 60, 100),
        Unit("N2", Side.Neutral, UnitCondition.Dead, Posture.Prone, 0, 0, Direction.SE, Lying, 0, 0),
        Unit("N3", Side.Neutral, UnitCondition.ConsciousFit, Posture.Standing, 5, 0, Direction.N, Long, 60, 100),
    ];

    /// <summary>Unités non-Joueur déclarées connues du Joueur : toutes, sauf H2, cachée.</summary>
    private static readonly string[] DeclaredToPlayer = ["H1", "H3", "H4", "H5", "N1", "N2", "N3"];

    private static readonly string[] UnfitInVariant6 = ["P1", "P2", "P3"];

    private static readonly string[] UnfitInVariant7 = ["P1", "P2", "P3", "H1", "H2", "H3", "H5", "N1", "N3"];

    /// <summary>Titre affiché d'un scénario. Il ne nomme aucun motif de suspension (1Q-A10.3).</summary>
    internal static string Title(int key) => key switch
    {
        Main => "bataille principale",
        PlayerUnitsUnfit => "variante 6",
        AllUnitsUnfit => "variante 7",
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Scénario de bataille inconnu : 5, 6 ou 7 attendu."),
    };

    /// <summary>Scénario chargé par la touche 5, 6 ou 7.</summary>
    internal static BattleScenario For(int key) => key switch
    {
        Main => Build([]),
        PlayerUnitsUnfit => Build(UnfitInVariant6),
        AllUnitsUnfit => Build(UnfitInVariant7),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Scénario de bataille inconnu : 5, 6 ou 7 attendu."),
    };

    private static BattleScenario Build(string[] madeUnfit)
    {
        TacticalMap map = new TacticalMapBuilder(8, 6, 1500m)
            .Block(new GridPosition(3, 1))
            .AddWall(new GridPosition(2, 0), Direction.E, WallType.Standard)
            .Build();
        BattleUnitSetup[] units = MainUnits
            .Select(unit => madeUnfit.Contains(unit.Id.Value) ? unit with { Condition = UnitCondition.ConsciousUnfit } : unit)
            .ToArray();
        DeclaredKnowledge[] declared = DeclaredToPlayer.Select(id => new DeclaredKnowledge(Side.Player, new UnitId(id))).ToArray();

        // Valeurs et effets des relations non décidés (QO-14, LOT-1K/06 L39) : aucun libellé n'en invente.
        var relations = new SideRelations("non décidée", "non décidée", "non décidée");
        return new BattleScenario(map, units, relations, declared, []);
    }

    private static BattleUnitSetup Unit(string id, Side side, UnitCondition condition, Posture posture, int column, int row, Direction orientation, UnitBody body, int tu, int energy) =>
        new(new UnitId(id), side, condition, posture, new GridPosition(column, row), orientation, body, new UnitResources(60, 60, 100, 20, tu, energy));
}
