using System.Collections;
using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Données et outils des tests d'acceptation de la tranche I1 de MEC-0006 (mandat LOT-1Q I1 v1.2, §9). Les attendus
/// se déduisent du mandat et de la fiche MEC-0006, jamais du code produit. Cases de 1 500 mm sauf mention contraire ;
/// repère des cases : colonne vers l'est, ligne vers le sud.
/// </summary>
internal static class BattleTestData
{
    /// <summary>Emprises de la scène (§3.6), en largeur × profondeur × hauteur (Q1.6, A8).</summary>
    public static readonly UnitBody Standing = new(600m, 600m, 1800m);

    public static readonly UnitBody Kneeling = new(600m, 600m, 1200m);

    /// <summary>
    /// Unité couchée (corps compris) : 600 × 1 800 × 500 mm, longue dans le sens de son orientation (A8) ; gabarit humain
    /// couché des dernières observations du LOT-1T (§1), ancré par la tête (décision du propriétaire du 12 décembre 2026) :
    /// centre du volume 750 mm derrière le centre de la case, le long de sa face ; le corps s'étend de 150 mm devant ce
    /// centre à 1 650 mm derrière, et dépasse ainsi de 900 mm dans la case de derrière.
    /// </summary>
    public static readonly UnitBody Prone = new(600m, 1800m, 500m, -750m);

    public static readonly UnitBody Wide = new(2400m, 600m, 1800m);

    public static readonly UnitBody Long = new(1500m, 600m, 1800m);

    /// <summary>Libellés de relation quelconques : leurs valeurs ne sont pas décidées (QO-14, LOT-1K/06 L39).</summary>
    public static readonly SideRelations Relations = new("libellé J-H", "libellé J-N", "libellé H-N");

    /// <summary>Profil de test Q4.6 : 60 TU maximales et 60 récupérées, 100 d'énergie maximale et 20 récupérées.</summary>
    public static UnitResources Profile(int tu, int energy) => new(60, 60, 100, 20, tu, energy);

    public static UnitId Id(string value) => new(value);

    public static GridPosition At(int column, int row) => new(column, row);

    public static TacticalMap OpenMap(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    public static BattleUnitSetup Unit(
        string id,
        Side side,
        UnitCondition condition,
        int column,
        int row,
        Direction orientation = Direction.N,
        Posture posture = Posture.Standing,
        UnitBody? body = null,
        UnitResources? resources = null) =>
        new(Id(id), side, condition, posture, At(column, row), orientation, body ?? Standing, resources ?? Profile(60, 100));

    public static BattleScenario Scenario(
        TacticalMap map,
        IEnumerable<BattleUnitSetup> units,
        IEnumerable<DeclaredKnowledge>? declared = null,
        IEnumerable<UnknownFixedTerrain>? unknownTerrain = null,
        SideRelations? relations = null) =>
        new(map, units.ToArray(), relations ?? Relations, (declared ?? []).ToArray(), (unknownTerrain ?? []).ToArray());

    public static DeclaredKnowledge Declare(Side observer, string unit) => new(observer, Id(unit));

    /// <summary>Crée la bataille et exige qu'elle le soit sans erreur.</summary>
    public static BattleState Created(BattleScenario scenario)
    {
        BattleCreation creation = BattleRules.Create(scenario);
        Assert.True(creation.Errors.Count == 0, "Erreurs inattendues : " + Describe(creation.Errors));
        Assert.NotNull(creation.State);
        return creation.State!;
    }

    /// <summary>Crée la bataille puis traite sa première entrée de phase (M6-C02).</summary>
    public static BattleProgress Begun(BattleScenario scenario)
    {
        BattleProgress progress = BattleRules.Begin(Created(scenario));
        Assert.Equal(BattleCommandRefusal.None, progress.Refusal);
        return progress;
    }

    public static string Describe(IEnumerable<BattleSetupError> errors) =>
        string.Join(" | ", errors.Select(error => $"{error.Code} [{string.Join(", ", error.Units.Select(unit => unit.Value))}] {error.Message}"));

    /// <summary>Codes et identifiants d'une liste d'erreurs, pour une comparaison lisible.</summary>
    public static (BattleSetupErrorCode Code, string Units)[] Signature(IEnumerable<BattleSetupError> errors) =>
        errors.Select(error => (error.Code, string.Join(",", error.Units.Select(unit => unit.Value)))).ToArray();

    /// <summary>
    /// Ressources d'une unité lues par la seule surface publique : dans la vue de son propre camp, qui est la seule à
    /// les porter (§3.4).
    /// </summary>
    public static UnitResources ResourcesOf(BattleState state, string id)
    {
        foreach (Side side in Enum.GetValues<Side>())
        {
            KnownUnit? unit = state.ViewOf(side).Units.SingleOrDefault(known => known.Id == Id(id) && known.Side == side);
            if (unit is not null)
            {
                Assert.NotNull(unit.Resources);
                return unit.Resources!;
            }
        }

        throw new InvalidOperationException($"Unité {id} absente de la vue de son camp.");
    }

    /// <summary>Camps et tours des entrées de phase réelles (accès interne aux événements complets).</summary>
    public static (Side Side, int Turn)[] PhaseEntries(BattleProgress progress) =>
        progress.Events.Where(e => e.Kind == PhaseEventKind.PhaseEntered).Select(e => (e.Side, e.Turn)).ToArray();

    // ------------------------------------------------------------------------------------------------
    // Bataille principale de la scène (mandat, §3.6) et ses variantes 6 et 7
    // ------------------------------------------------------------------------------------------------

    /// <summary>Carte de 8 × 6 cases de 1 500 mm ; case infranchissable en (3,1) ; mur standard sur l'arête est de (2,0).</summary>
    public static TacticalMap MainMap() =>
        new TacticalMapBuilder(8, 6, 1500m)
            .Block(At(3, 1))
            .AddWall(At(2, 0), Direction.E, WallType.Standard)
            .Build();

    /// <summary>Variante 6 (§3.6) : P1, P2 et P3 conscientes inaptes ; attendu, suspension de motif B-3.</summary>
    public static readonly string[] Variant6Unfit = ["P1", "P2", "P3"];

    /// <summary>Variante 7 (§3.6) : celles de la variante 6, plus les aptes non-Joueur ; attendu, motif A-10.3.</summary>
    public static readonly string[] Variant7Unfit = ["P1", "P2", "P3", "H1", "H2", "H3", "H5", "N1", "N3"];

    /// <summary>Unités non-Joueur déclarées connues du Joueur dans la bataille principale ; H2 est cachée.</summary>
    public static readonly string[] MainDeclared = ["H1", "H3", "H4", "H5", "N1", "N2", "N3"];

    /// <summary>
    /// Bataille principale du §3.6, données reprises du tableau du mandat ; <paramref name="unfit"/> liste les unités
    /// rendues conscientes inaptes (variantes 6 et 7).
    /// </summary>
    public static BattleScenario MainBattle(params string[] unfit)
    {
        BattleUnitSetup[] units =
        [
            Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 4, Direction.N, Posture.Standing, Standing, Profile(30, 50)),
            Unit("P2", Side.Player, UnitCondition.ConsciousFit, 2, 4, Direction.NE, Posture.Standing, Standing, Profile(60, 100)),
            Unit("P3", Side.Player, UnitCondition.ConsciousFit, 3, 5, Direction.E, Posture.Kneeling, Kneeling, Profile(0, 0)),
            Unit("P4", Side.Player, UnitCondition.ConsciousUnfit, 1, 2, Direction.E, Posture.Prone, Prone, Profile(10, 10)),
            Unit("P5", Side.Player, UnitCondition.Dead, 2, 3, Direction.NE, Posture.Prone, Prone, Profile(0, 0)),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 5, 1, Direction.S, Posture.Standing, Standing, Profile(60, 100)),
            Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, 6, 1, Direction.S, Posture.Standing, Standing, Profile(60, 100)),
            Unit("H3", Side.Hostile, UnitCondition.ConsciousFit, 5, 4, Direction.N, Posture.Standing, Wide, Profile(60, 100)),
            Unit("H4", Side.Hostile, UnitCondition.Unconscious, 6, 3, Direction.N, Posture.Prone, Prone, Profile(0, 0)),
            Unit("H5", Side.Hostile, UnitCondition.ConsciousFit, 4, 0, Direction.N, Posture.Standing, Long, Profile(60, 100)),
            Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, 7, 5, Direction.W, Posture.Standing, Standing, Profile(60, 100)),
            Unit("N2", Side.Neutral, UnitCondition.Dead, 1, 1, Direction.SE, Posture.Prone, Prone, Profile(0, 0)),
            Unit("N3", Side.Neutral, UnitCondition.ConsciousFit, 5, 0, Direction.N, Posture.Standing, Long, Profile(60, 100)),
        ];
        units = units.Select(unit => unfit.Contains(unit.Id.Value) ? unit with { Condition = UnitCondition.ConsciousUnfit } : unit).ToArray();
        return Scenario(MainMap(), units, MainDeclared.Select(id => Declare(Side.Player, id)));
    }

    // ------------------------------------------------------------------------------------------------
    // Relevé de la surface publique par réflexion
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Relevé textuel de tout ce que la surface publique montre d'une valeur, sans connaissance préalable de ses
    /// membres : propriétés publiques d'instance et méthodes publiques déclarées qui prennent un seul camp, appelées
    /// pour le Joueur ; séquences élément par élément. Un membre public ajouté entre dans le relevé.
    /// </summary>
    internal static string Observe(object? value, int depth = 0)
    {
        if (value is null)
        {
            return "null";
        }

        Type type = value.GetType();
        if (type.IsPrimitive || type.IsEnum || value is string or decimal)
        {
            return $"{type.Name}:{value}";
        }

        if (value is IEnumerable sequence)
        {
            return "[" + string.Join(", ", sequence.Cast<object?>().Select(item => Observe(item, depth + 1))) + "]";
        }

        if (depth > 8)
        {
            return type.Name;
        }

        var parts = new List<string>();
        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.GetIndexParameters().Length == 0).OrderBy(p => p.Name, StringComparer.Ordinal))
        {
            parts.Add($"{property.Name}={Observe(property.GetValue(value), depth + 1)}");
        }

        foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName && m.GetParameters() is [{ ParameterType: var parameter }] && parameter == typeof(Side))
            .OrderBy(m => m.Name, StringComparer.Ordinal))
        {
            parts.Add($"{method.Name}(Player)={Observe(method.Invoke(value, [Side.Player]), depth + 1)}");
        }

        return type.Name + "{" + string.Join("; ", parts) + "}";
    }
}
