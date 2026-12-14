using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Client;

/// <summary>
/// Scénarios de la scène de bataille (MEC-0006). Ce sont des données de test au sens d'A-10.4 (1P-Q6 c), et non des
/// règles : le moteur les valide et décide de tout. Les emprises sont données en largeur × profondeur × hauteur (Q1.6),
/// les ressources selon le profil de test Q4.6 sauf mention contraire.
/// <list type="bullet">
/// <item>Touches 5, 6 et 7 (tranche I1 ; mandat LOT-1Q-I1, §3.6), inchangées : carte de 8 × 6 cases de 1 500 mm,
/// case infranchissable en (3,1), mur standard sur l'arête est de (2,0) ; sans barème de marche, H2 cachée.</item>
/// <item>Touche 8 (tranche I2 ; mandat LOT-1R, §7 et §14) : bataille de marche, avec le barème initial de MEC-0003 et
/// toutes les unités non-Joueur déclarées connues du Joueur (garde d'incrément de I2, supprimée par la tranche I3 ; les
/// données de la touche 8 restent inchangées).</item>
/// <item>Touche 9 (tranche I3 ; mandat LOT-1S, §11 et §17) : bataille à unités cachées, copie des données de
/// <c>BattleHiddenDevelopmentTests.HiddenBattle()</c> (tests de la simulation), identiques à l'exception des libellés de
/// relations (« non décidée », comme les touches 5 à 8) ; une seule unité non-Joueur déclarée.</item>
/// <item>Touche 0 (MEC-0007 ; mandat LOT-1T, §10) : observation tactique, scénario jouable à perception visuelle ;
/// copie identique des données des tests d'acceptation de la simulation (<c>ObservationScenario</c>).</item>
/// <item>Touche A (<c>MEC-0008</c> ; mandat LOT-1W, §16 et §17) : scénario de combat de T1, identifiant <see cref="Combat"/>
/// (<see cref="CombatScenario"/>) ; les chiffres sont tous pris.</item>
/// </list>
/// </summary>
internal static class BattleScenarios
{
    /// <summary>Touche de l'observation tactique (MEC-0007), scénario jouable à perception visuelle.</summary>
    internal const int Observation = 0;

    /// <summary>Touche de la bataille principale.</summary>
    internal const int Main = 5;

    /// <summary>Touche de la variante 6 : P1, P2 et P3 conscientes inaptes ; le Joueur n'a plus d'unité apte.</summary>
    internal const int PlayerUnitsUnfit = 6;

    /// <summary>
    /// Touche de la variante 7 : celles de la variante 6, plus H1, H2, H3, H5, N1 et N3 conscientes inaptes ; aucun camp
    /// n'a d'unité apte.
    /// </summary>
    internal const int AllUnitsUnfit = 7;

    /// <summary>Touche de la bataille de marche (tranche I2).</summary>
    internal const int Walk = 8;

    /// <summary>Touche de la bataille à unités cachées (tranche I3).</summary>
    internal const int Hidden = 9;

    /// <summary>
    /// Identifiant du scénario de combat de T1 (<c>MEC-0008</c>, LOT-1W), chargé par la touche <b>A</b> (« affrontement »),
    /// et non par un chiffre : les chiffres 0 et 5 à 9 sont pris, 1 à 4 étant ceux du prototype. Absent de
    /// <see cref="Keys"/>, qui ne liste que les touches de la rangée des chiffres.
    /// </summary>
    internal const int Combat = 10;

    /// <summary>Touches des scénarios de la scène chargés par la rangée des chiffres, dans l'ordre.</summary>
    internal static readonly int[] Keys = [Main, PlayerUnitsUnfit, AllUnitsUnfit, Walk, Hidden, Observation];

    /// <summary>Nom de la touche d'un scénario, tel qu'il s'affiche : le chiffre, ou « A » pour le scénario de combat.</summary>
    internal static string KeyName(int key) => key == Combat ? "A" : key.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Unité Hostile cachée au Joueur : présente dans les données, absente de la vue du Joueur.</summary>
    internal static readonly UnitId HiddenUnit = new("H2");

    private static readonly UnitBody Standing = new(600m, 600m, 1800m);
    private static readonly UnitBody Kneeling = new(600m, 600m, 1200m);
    /// <summary>
    /// Unité couchée, consciente ou non (corps compris) : 600 mm de large, 1 800 mm de long dans le sens de son orientation
    /// (A8), 500 mm de haut, comme le profil couché du fantassin (proposition expérimentale confirmée par le propriétaire
    /// le 12 décembre 2026, dernières observations du LOT-1T, §1). Le corps n'est pas raccourci pour tenir dans sa case.
    /// Il est ancré par la tête (décision du propriétaire du 12 décembre 2026, étude de l'ancrage) : la case de l'unité est
    /// celle de sa tête ; le centre du volume est 750 mm derrière le centre de la case (décalage de −750 mm), et le corps
    /// s'étend sur la case voisine opposée à sa face (case arrière). Le volume doit tenir dans la carte, hors obstacle fixe,
    /// ce que le moteur vérifie à la création. Chaque couché des scénarios a été relu ainsi ; aucun n'a eu à être déplacé
    /// (README du client).
    /// </summary>
    private static readonly UnitBody Lying = new(600m, 1800m, 500m, -750m);
    private static readonly UnitBody Wide = new(2400m, 600m, 1800m);
    private static readonly UnitBody Long = new(1500m, 600m, 1800m);

    /// <summary>Grande unité de la bataille de marche : elle dépasse sa case de 600 mm à l'est et à l'ouest, orientée N.</summary>
    private static readonly UnitBody Big = new(2700m, 1200m, 2000m);

    /// <summary>Unité longue de la bataille de marche, orientée NE : elle dépasse sa case vers le NO et le SE.</summary>
    private static readonly UnitBody LongDiagonal = new(2700m, 600m, 1800m);

    /// <summary>
    /// Unités de la bataille de marche (touche 8). Chaque unité sert un essai de la validation manuelle (README du
    /// client) : P1 et P2 marchent et alternent, P2 traverse le corps H3 puis contourne les cases infranchissables, P1
    /// contourne N1, puis passe en diagonale près de H2 ; H1 exclut de la zone ses cases voisines est et ouest ; P3,
    /// agenouillée, est refusée ; P4, à 24 TU par tour, épuise vite ses TU. P5 et P6, de 1 500 mm de large et orientées N
    /// comme H5 et N3 de la bataille principale, servent l'essai du contact : un pas N de P6, de (7,3) à (7,2), la fait
    /// glisser le long de P5 et la laisse côte à côte avec elle, alignée, au contact exact (centres à 1 500 mm, demi-
    /// largeurs 750 + 750 mm). En colonne 7, P6 ne peut pas tourner, car le bord de la carte l'en empêche ; elle ne marche
    /// que vers le N. Après le contact, P5 garde une marche vers le N, jusqu'en (6,1), où elle peut de nouveau tourner.
    /// </summary>
    private static readonly BattleUnitSetup[] WalkUnits =
    [
        Unit("P1", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 0, 1, Direction.N, Standing, 60, 100),
        Unit("P2", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 0, 3, Direction.N, Standing, 60, 100),
        Unit("P3", Side.Player, UnitCondition.ConsciousFit, Posture.Kneeling, 0, 5, Direction.E, Kneeling, 60, 100),
        new(new UnitId("P4"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(1, 5), Direction.N, Standing,
            new UnitResources(24, 24, 100, 20, 24, 100)),
        Unit("P5", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 6, 2, Direction.N, Long, 60, 100),
        Unit("P6", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 7, 3, Direction.N, Long, 60, 100),
        Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 6, 4, Direction.N, Big, 60, 100),
        Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 5, 2, Direction.NE, LongDiagonal, 60, 100),
        Unit("H3", Side.Hostile, UnitCondition.Dead, Posture.Prone, 1, 3, Direction.E, Lying, 0, 0),
        Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, Posture.Standing, 1, 1, Direction.S, Standing, 60, 100),
    ];

    /// <summary>
    /// Unités de la bataille à unités cachées (touche 9), dans l'ordre de <c>HiddenBattle()</c>. Joueur : P1 à P4 debout,
    /// P2 à 24 TU par tour, P5 agenouillé. H4 seule est déclarée au Joueur ; H1 (garde du couloir), H2 (2 400 mm de large),
    /// H3, N1 (consciente inapte) et N2 (corps couché) ne sont pas déclarées. H2, au contact de P3 dès la création, est
    /// connue par contact au chargement (M7-C07). Le client ne connaît ces unités que par la vue du Joueur, quand une règle
    /// de la simulation les révèle.
    /// </summary>
    private static readonly BattleUnitSetup[] HiddenUnits =
    [
        Unit("P1", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 1, 1, Direction.E, Standing, 60, 100),
        new(new UnitId("P2"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, new GridPosition(0, 4), Direction.E, Standing,
            new UnitResources(24, 24, 100, 20, 24, 100)),
        Unit("P3", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 7, 5, Direction.S, Standing, 60, 100),
        Unit("P4", Side.Player, UnitCondition.ConsciousFit, Posture.Standing, 5, 3, Direction.E, Standing, 60, 100),
        Unit("P5", Side.Player, UnitCondition.ConsciousFit, Posture.Kneeling, 0, 2, Direction.N, Kneeling, 60, 100),
        Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 4, 1, Direction.W, Standing, 60, 100),
        Unit("H2", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 7, 4, Direction.E, Wide, 60, 100),
        Unit("H3", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 0, 3, Direction.S, Standing, 60, 100),
        Unit("H4", Side.Hostile, UnitCondition.ConsciousFit, Posture.Standing, 3, 5, Direction.E, Wide, 60, 100),
        Unit("N1", Side.Neutral, UnitCondition.ConsciousUnfit, Posture.Standing, 1, 3, Direction.S, Standing, 60, 100),
        Unit("N2", Side.Neutral, UnitCondition.Dead, Posture.Prone, 2, 4, Direction.N, Lying, 0, 0),
    ];

    /// <summary>Seule unité non-Joueur déclarée connue du Joueur dans la bataille à unités cachées.</summary>
    private static readonly string[] HiddenBattleDeclared = ["H4"];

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
        Unit("N2", Side.Neutral, UnitCondition.Dead, Posture.Prone, 1, 1, Direction.SE, Lying, 0, 0),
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
        Walk => "bataille de marche",
        Hidden => "bataille à unités cachées",
        Observation => "observation tactique",
        Combat => "scénario de combat",
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Scénario de bataille inconnu : 0, 5 à 9 ou 10 (touche A) attendu."),
    };

    /// <summary>
    /// Mention d'un scénario, ajoutée à l'annonce de son chargement et peinte, discrète, en haut à droite du plateau
    /// (correctif ergonomique du lot 1S, §3) : la bataille à unités cachées est un scénario technique de validation de la
    /// perception physique d'I3 (blocage, contact, rencontre) ; ses unités n'ont pas de profil de vision (M7-C01), et un
    /// soldat n'y voit donc pas un adversaire placé devant lui. Chaîne vide pour les touches 0 et 5 à 8.
    /// </summary>
    internal static string Note(int key) => key == Hidden ? "Scénario technique de validation : perception physique seule, sans vision" : string.Empty;

    /// <summary>Scénario chargé par la touche 0, 5, 6, 7, 8, 9 ou A (scénario de combat, identifiant 10).</summary>
    internal static BattleScenario For(int key) => key switch
    {
        Main => Build([]),
        PlayerUnitsUnfit => Build(UnfitInVariant6),
        AllUnitsUnfit => Build(UnfitInVariant7),
        Walk => BuildWalk(),
        Hidden => BuildHidden(),
        Observation => BuildObservation(),
        Combat => CombatScenario.Build(),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Scénario de bataille inconnu : 0, 5 à 9 ou 10 (touche A) attendu."),
    };

    /// <summary>
    /// Vrai si un ordre de marche de ce scénario est rejoué pas à pas (restitution R2, mandat LOT-1S §6) : la bataille à
    /// unités cachées, l'observation tactique et le scénario de combat (qui reprend ses marches), où la relecture montre le
    /// pas d'une découverte et l'arrêt d'une marche interrompue (MEC-0007) ; les touches 5 à 8 gardent la marche instantanée validée de la tranche I2 (mandat LOT-1S,
    /// §11 : interactions validées préservées).
    /// </summary>
    internal static bool Replayed(int key) => key is Hidden or Observation or Combat;

    /// <summary>
    /// Vrai si le plateau dessine chaque obstacle fixe à sa hauteur réelle (MEC-0007) : <c>BlockHeightMm</c> pour une
    /// case infranchissable, <c>FullHeightMm</c> pour un mur. Seules l'observation tactique et le scénario de combat, où la
    /// hauteur décide de la vue et de la ligne de tir, le font ; les touches 5 à 9, sans perception visuelle, gardent la présentation validée de l'addendum
    /// correctif nº 2 du lot 1R (obstacles et murs à 0,95 case, HAUTEUR_MUR de Kowlting).
    /// </summary>
    internal static bool TrueHeights(int key) => key is Observation or Combat;

    /// <summary>
    /// Bataille de marche : carte de 8 × 6 cases de 1 500 mm, cases infranchissables (3,3) et (3,4), mur standard sur
    /// l'arête est de (2,5) ; barème initial de MEC-0003 (4 TU et 2 d'énergie par pas orthogonal) ; toutes les unités
    /// non-Joueur déclarées connues du Joueur, comme l'exige la garde d'incrément de la tranche I2.
    /// </summary>
    private static BattleScenario BuildWalk()
    {
        TacticalMap map = new TacticalMapBuilder(8, 6, 1500m)
            .Block(new GridPosition(3, 3))
            .Block(new GridPosition(3, 4))
            .AddWall(new GridPosition(2, 5), Direction.E, WallType.Standard)
            .Build();
        DeclaredKnowledge[] declared = WalkUnits
            .Where(unit => unit.Side != Side.Player)
            .Select(unit => new DeclaredKnowledge(Side.Player, unit.Id))
            .ToArray();
        var relations = new SideRelations("non décidée", "non décidée", "non décidée");
        return new BattleScenario(map, WalkUnits, relations, declared, [], MovementRules.Initial);
    }

    /// <summary>
    /// Bataille à unités cachées (touche 9), copie de <c>HiddenBattle()</c> : carte de 10 × 8 cases de 1 500 mm, cases
    /// infranchissables (2,0) à (5,0) et (2,2) à (5,2), qui forment un couloir sur la ligne 1, de la colonne 2 à la
    /// colonne 5 ; aucun mur ; barème initial de MEC-0003. Relations : « non décidée », comme les touches 5 à 8 (libellés
    /// sans effet, QO-14).
    /// </summary>
    private static BattleScenario BuildHidden()
    {
        var builder = new TacticalMapBuilder(10, 8, 1500m);
        for (int column = 2; column <= 5; column++)
        {
            builder.Block(new GridPosition(column, 0)).Block(new GridPosition(column, 2));
        }

        DeclaredKnowledge[] declared = HiddenBattleDeclared.Select(id => new DeclaredKnowledge(Side.Player, new UnitId(id))).ToArray();
        var relations = new SideRelations("non décidée", "non décidée", "non décidée");
        return new BattleScenario(builder.Build(), HiddenUnits, relations, declared, [], MovementRules.Initial);
    }

    /// <summary>
    /// Observation tactique (touche 0) : copie identique, dans l'espace de noms du client, des données des tests
    /// d'acceptation de la simulation (<c>ObservationScenario.cs</c> de part et d'autre ; même méthode que la touche 9).
    /// </summary>
    private static BattleScenario BuildObservation() => ObservationScenario.Build();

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
