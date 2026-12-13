using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Création atomique (M6-C01, mandat LOT-1Q I1 §3.1) : chaque code d'erreur, refus atomique sans état, erreurs
/// multiples dans l'ordre canonique, cas admis, géométrie exacte au repos. Critères : TJ-15, TJ-17, TJ-22, TJ-27,
/// T1K-34, T1K-49, T1K-53, T1K-70, T1K-71, T1K-76 (admission), T1K-82 à T1K-85, T1K-95, T1K-100 (A et B).
/// </summary>
public class BattleCreationTests
{
    // ------------------------------------------------------------------------------------------------
    // Chaque code d'erreur, seul
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Scénario de base valide : carte 5 × 3, case infranchissable en (4,2), mur standard sur l'arête est de (0,0) ;
    /// P1, H1 et N1 debout, aptes, en (1,1), (2,1) et (3,1) ; le Joueur connaît H1.
    /// </summary>
    private static TacticalMap BaseMap() =>
        new TacticalMapBuilder(5, 3, 1500m).Block(At(4, 2)).AddWall(At(0, 0), Direction.E, WallType.Standard).Build();

    private static BattleUnitSetup BaseP1 => Unit("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1, resources: Profile(30, 50));

    private static BattleScenario Base(
        Func<BattleUnitSetup, BattleUnitSetup>? p1 = null,
        BattleUnitSetup? extra = null,
        Func<BattleUnitSetup, BattleUnitSetup>? n1 = null,
        DeclaredKnowledge? extraDeclaration = null,
        UnknownFixedTerrain? unknown = null,
        SideRelations? relations = null)
    {
        var units = new List<BattleUnitSetup>
        {
            (p1 ?? (unit => unit))(BaseP1),
            Unit("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 1),
            (n1 ?? (unit => unit))(Unit("N1", Side.Neutral, UnitCondition.ConsciousFit, 3, 1)),
        };
        if (extra is not null)
        {
            units.Add(extra);
        }

        var declarations = new List<DeclaredKnowledge> { Declare(Side.Player, "H1") };
        if (extraDeclaration is not null)
        {
            declarations.Add(extraDeclaration);
        }

        return Scenario(BaseMap(), units, declarations, unknown is null ? [] : [unknown], relations);
    }

    private static (BattleScenario Scenario, BattleSetupErrorCode Code, string Units) ErrorCase(string name) => name switch
    {
        "identifiant vide" => (Base(p1: u => u with { Id = Id(string.Empty) }), BattleSetupErrorCode.EmptyUnitId, string.Empty),
        "identifiant blanc" => (Base(p1: u => u with { Id = Id("  ") }), BattleSetupErrorCode.EmptyUnitId, "  "),
        "identifiant dupliqué" => (Base(extra: Unit("H1", Side.Hostile, UnitCondition.ConsciousUnfit, 0, 2)), BattleSetupErrorCode.DuplicateUnitId, "H1"),
        "camp d'unité inconnu" => (Base(p1: u => u with { Side = (Side)3 }), BattleSetupErrorCode.UnknownSide, "P1"),
        "camp observateur inconnu" => (Base(extraDeclaration: Declare((Side)3, "H1")), BattleSetupErrorCode.UnknownSide, "H1"),
        "état inconnu" => (Base(p1: u => u with { Condition = (UnitCondition)4 }), BattleSetupErrorCode.UnknownCondition, "P1"),
        "posture inconnue" => (Base(p1: u => u with { Posture = (Posture)3 }), BattleSetupErrorCode.UnknownPosture, "P1"),
        "orientation inconnue" => (Base(p1: u => u with { Orientation = (Direction)8 }), BattleSetupErrorCode.UnknownOrientation, "P1"),
        "plafond de TU nul" => (Base(p1: u => u with { Resources = new UnitResources(0, 60, 100, 20, 0, 50) }), BattleSetupErrorCode.InvalidResourceParameter, "P1"),
        "récupération de TU négative" => (Base(p1: u => u with { Resources = new UnitResources(60, -1, 100, 20, 30, 50) }), BattleSetupErrorCode.InvalidResourceParameter, "P1"),
        "plafond d'énergie nul" => (Base(p1: u => u with { Resources = new UnitResources(60, 60, 0, 20, 30, 0) }), BattleSetupErrorCode.InvalidResourceParameter, "P1"),
        "récupération d'énergie négative" => (Base(p1: u => u with { Resources = new UnitResources(60, 60, 100, -1, 30, 50) }), BattleSetupErrorCode.InvalidResourceParameter, "P1"),
        "TU au-dessus du plafond" => (Base(p1: u => u with { Resources = Profile(61, 50) }), BattleSetupErrorCode.ResourceOutOfBounds, "P1"),
        "TU négatives" => (Base(p1: u => u with { Resources = Profile(-1, 50) }), BattleSetupErrorCode.ResourceOutOfBounds, "P1"),
        "énergie au-dessus du plafond" => (Base(p1: u => u with { Resources = Profile(30, 101) }), BattleSetupErrorCode.ResourceOutOfBounds, "P1"),
        "énergie négative" => (Base(p1: u => u with { Resources = Profile(30, -1) }), BattleSetupErrorCode.ResourceOutOfBounds, "P1"),
        "case hors de la carte à l'est" => (Base(p1: u => u with { Position = At(5, 1) }), BattleSetupErrorCode.PositionOutsideMap, "P1"),
        "case hors de la carte au nord" => (Base(p1: u => u with { Position = At(1, -1) }), BattleSetupErrorCode.PositionOutsideMap, "P1"),
        "case infranchissable" => (Base(p1: u => u with { Position = At(4, 2) }), BattleSetupErrorCode.PositionOnImpassableCell, "P1"),

        // 1 500 mm de large en (0,0) : face ouest du mur standard à 700 mm du centre ; contact seul avec le bord ouest.
        "emprise sur un mur" => (Base(p1: u => u with { Position = At(0, 0), Body = Long }), BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "P1"),

        // 1 600 mm de large en (3,2) : 800 mm à l'est du centre, la case (4,2) commence à 750 mm.
        "emprise sur une case infranchissable" => (Base(p1: u => u with { Position = At(3, 2), Body = new UnitBody(1600m, 600m, 1800m) }), BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "P1"),

        // 1 502 mm de profondeur en (1,0), orientée N : 751 mm au nord du centre, le bord est à 750 mm.
        "emprise sur le bord" => (Base(p1: u => u with { Position = At(1, 0), Body = new UnitBody(600m, 1502m, 1800m) }), BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "P1"),
        "conscientes superposées" => (Base(n1: u => u with { Position = At(2, 1), Condition = UnitCondition.ConsciousUnfit }), BattleSetupErrorCode.ConsciousUnitsOverlap, "H1,N1"),
        "case déclarée inconnue" => (Base(unknown: new UnknownFixedTerrain(Side.Player, At(0, 1), null)), BattleSetupErrorCode.UnknownFixedTerrain, string.Empty),
        "mur déclaré inconnu" => (Base(unknown: new UnknownFixedTerrain(Side.Hostile, At(0, 0), Direction.E)), BattleSetupErrorCode.UnknownFixedTerrain, string.Empty),
        "déclaration d'une unité inexistante" => (Base(extraDeclaration: Declare(Side.Player, "X9")), BattleSetupErrorCode.DeclarationUnknownUnit, "X9"),
        "déclaration d'une unité du camp observateur" => (Base(extraDeclaration: Declare(Side.Player, "P1")), BattleSetupErrorCode.DeclarationOwnSide, "P1"),
        "déclaration répétée" => (Base(extraDeclaration: Declare(Side.Player, "H1")), BattleSetupErrorCode.DuplicateDeclaration, "H1"),
        "relation Joueur-Hostile vide" => (Base(relations: Relations with { PlayerHostile = string.Empty }), BattleSetupErrorCode.InvalidRelations, string.Empty),
        "relation Joueur-Neutre vide" => (Base(relations: Relations with { PlayerNeutral = string.Empty }), BattleSetupErrorCode.InvalidRelations, string.Empty),
        "relation Hostile-Neutre vide" => (Base(relations: Relations with { HostileNeutral = string.Empty }), BattleSetupErrorCode.InvalidRelations, string.Empty),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Cas inconnu."),
    };

    /// <summary>
    /// Mandat §5 : les erreurs de données sont collectées, sans exception (voir le cas par code ci-dessous) ; les
    /// exceptions sont réservées aux arguments nuls.
    /// </summary>
    [Fact]
    public void BaseScenarioOfTheErrorCases_IsAdmitted_AndNullArgumentsAreTheOnlyExceptions()
    {
        BattleState state = Created(Base());
        Assert.Equal((1, Side.Player, BattleStatus.Created), (state.Turn, state.ActiveSide, state.Status));

        Assert.Throws<ArgumentNullException>(() => BattleRules.Create(null!));
        Assert.Throws<ArgumentNullException>(() => BattleRules.Begin(null!));
        Assert.Throws<ArgumentNullException>(() => BattleRules.EndPlayerPhase(null!));
        Assert.Throws<ArgumentNullException>(() => BattleRules.CheckSelection(null!, Id("P1")));
    }

    /// <summary>
    /// A-10.6, M6-C01 : chaque code du tableau du §3.1, provoqué seul sur le scénario de base valide, donne exactement
    /// cette erreur, avec un message et les identifiants en cause, et aucun état. TJ-17 et T1K-85 (camp inconnu ;
    /// une « unité sans camp » n'est représentable que par une valeur hors de l'énumération) ; T1K-34 et T1K-83
    /// (paramètres et soldes hors bornes, sans écrêtage) ; TJ-27 et T1K-82 (identifiant dupliqué) ; T1K-100 A
    /// (terrain fixe déclaré inconnu).
    /// </summary>
    [Theory]
    [InlineData("identifiant vide")]
    [InlineData("identifiant blanc")]
    [InlineData("identifiant dupliqué")]
    [InlineData("camp d'unité inconnu")]
    [InlineData("camp observateur inconnu")]
    [InlineData("état inconnu")]
    [InlineData("posture inconnue")]
    [InlineData("orientation inconnue")]
    [InlineData("plafond de TU nul")]
    [InlineData("récupération de TU négative")]
    [InlineData("plafond d'énergie nul")]
    [InlineData("récupération d'énergie négative")]
    [InlineData("TU au-dessus du plafond")]
    [InlineData("TU négatives")]
    [InlineData("énergie au-dessus du plafond")]
    [InlineData("énergie négative")]
    [InlineData("case hors de la carte à l'est")]
    [InlineData("case hors de la carte au nord")]
    [InlineData("case infranchissable")]
    [InlineData("emprise sur un mur")]
    [InlineData("emprise sur une case infranchissable")]
    [InlineData("emprise sur le bord")]
    [InlineData("conscientes superposées")]
    [InlineData("case déclarée inconnue")]
    [InlineData("mur déclaré inconnu")]
    [InlineData("déclaration d'une unité inexistante")]
    [InlineData("déclaration d'une unité du camp observateur")]
    [InlineData("déclaration répétée")]
    [InlineData("relation Joueur-Hostile vide")]
    [InlineData("relation Joueur-Neutre vide")]
    [InlineData("relation Hostile-Neutre vide")]
    public void A106_EachSetupErrorCode_IsDetectedAlone_WithoutAnyState(string caseName)
    {
        (BattleScenario scenario, BattleSetupErrorCode code, string units) = ErrorCase(caseName);

        BattleCreation creation = BattleRules.Create(scenario);

        Assert.Null(creation.State);
        Assert.Equal([(code, units)], Signature(creation.Errors));
        BattleSetupError error = creation.Errors[0];
        Assert.False(string.IsNullOrWhiteSpace(error.Message), "Une erreur porte un message (A-10.6).");
        foreach (UnitId unit in error.Units.Where(unit => !string.IsNullOrWhiteSpace(unit.Value)))
        {
            Assert.Contains(unit.Value, error.Message, StringComparison.Ordinal);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Erreurs multiples, ordre canonique, refus atomique
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// A-10.6, CT-02, INV-5 : quatorze défauts répartis sur treize codes sont tous rendus, triés par code (ordre du
    /// tableau du §3.1) puis par identifiant (ordinal) ; aucun état n'est créé et le scénario d'entrée est intact.
    /// L'indépendance de cet ordre à la permutation des unités est vérifiée par <c>BattleDeterminismTests</c>.
    /// </summary>
    [Fact]
    public void A106_AllErrorsAreReturnedInCanonicalOrder_AndNothingIsCreated()
    {
        BattleUnitSetup[] units =
        [
            Unit("R2", Side.Player, UnitCondition.ConsciousFit, 0, 1, resources: Profile(61, 50)),
            Unit("W", Side.Player, UnitCondition.ConsciousFit, 0, 0, body: Long),
            Unit("Z", (Side)5, UnitCondition.ConsciousFit, 4, 0),
            Unit("A2", Side.Hostile, UnitCondition.ConsciousUnfit, 2, 1),
            Unit("D", Side.Neutral, UnitCondition.ConsciousFit, 3, 0),
            Unit(string.Empty, Side.Player, UnitCondition.Dead, 1, 1, posture: Posture.Prone, body: Prone), // (1,1) : gabarit couché de 1 800 mm ancré par la tête, face au nord, de y = 1 350 à 3 150 : dans la carte, loin du mur de (0,0)
            Unit("O", Side.Neutral, UnitCondition.ConsciousFit, 7, 7),
            Unit("A1", Side.Player, UnitCondition.ConsciousFit, 2, 1),
            Unit("D", Side.Hostile, UnitCondition.ConsciousFit, 2, 0),
            Unit("B", Side.Neutral, UnitCondition.ConsciousFit, 4, 2),
            Unit("R1", Side.Player, UnitCondition.ConsciousFit, 3, 1, resources: Profile(30, -1)),
        ];
        DeclaredKnowledge[] declarations =
        [
            Declare(Side.Player, "A2"),
            Declare(Side.Hostile, "A2"),
            Declare(Side.Player, "nobody"),
            Declare(Side.Player, "A2"),
        ];
        UnknownFixedTerrain[] unknown = [new UnknownFixedTerrain(Side.Neutral, At(1, 1), null)];
        BattleUnitSetup[] unitsBefore = units.ToArray();
        DeclaredKnowledge[] declarationsBefore = declarations.ToArray();
        var scenario = new BattleScenario(BaseMap(), units, new SideRelations("x", "y", string.Empty), declarations, unknown);

        BattleCreation creation = BattleRules.Create(scenario);

        Assert.Null(creation.State);
        (BattleSetupErrorCode, string)[] expected =
        [
            (BattleSetupErrorCode.EmptyUnitId, string.Empty),
            (BattleSetupErrorCode.DuplicateUnitId, "D"),
            (BattleSetupErrorCode.UnknownSide, "Z"),
            (BattleSetupErrorCode.ResourceOutOfBounds, "R1"),
            (BattleSetupErrorCode.ResourceOutOfBounds, "R2"),
            (BattleSetupErrorCode.PositionOutsideMap, "O"),
            (BattleSetupErrorCode.PositionOnImpassableCell, "B"),
            (BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "W"),
            (BattleSetupErrorCode.ConsciousUnitsOverlap, "A1,A2"),
            (BattleSetupErrorCode.UnknownFixedTerrain, string.Empty),
            (BattleSetupErrorCode.DeclarationUnknownUnit, "nobody"),
            (BattleSetupErrorCode.DeclarationOwnSide, "A2"),
            (BattleSetupErrorCode.DuplicateDeclaration, "A2"),
            (BattleSetupErrorCode.InvalidRelations, string.Empty),
        ];
        Assert.Equal(expected, Signature(creation.Errors));
        Assert.All(creation.Errors, error => Assert.False(string.IsNullOrWhiteSpace(error.Message)));

        // INV-5 : le scénario d'entrée n'est pas modifié.
        Assert.Equal(unitsBefore, units);
        Assert.Equal(declarationsBefore, declarations);
    }

    // ------------------------------------------------------------------------------------------------
    // Géométrie exacte au repos entre emprises (1P-C-1)
    // ------------------------------------------------------------------------------------------------

    private static BattleCreation Pair(
        UnitBody westBody,
        GridPosition westCell,
        UnitBody eastBody,
        GridPosition eastCell,
        Direction westOrientation = Direction.N,
        Direction eastOrientation = Direction.N,
        UnitCondition westCondition = UnitCondition.ConsciousFit,
        UnitCondition eastCondition = UnitCondition.ConsciousUnfit,
        Posture westPosture = Posture.Standing,
        Posture eastPosture = Posture.Standing) =>
        BattleRules.Create(Scenario(
            OpenMap(4, 4),
            [
                new BattleUnitSetup(Id("A"), Side.Player, westCondition, westPosture, westCell, westOrientation, westBody, Profile(60, 100)),
                new BattleUnitSetup(Id("B"), Side.Hostile, eastCondition, eastPosture, eastCell, eastOrientation, eastBody, Profile(60, 100)),
            ]));

    private static void AssertAdmitted(BattleCreation creation, string what)
    {
        Assert.True(creation.Errors.Count == 0, $"{what} : erreurs inattendues : {Describe(creation.Errors)}");
        Assert.NotNull(creation.State);
    }

    private static void AssertOverlapRefused(BattleCreation creation, string what)
    {
        Assert.True(creation.State is null, $"{what} : un état a été créé.");
        Assert.True(
            Signature(creation.Errors).SequenceEqual([(BattleSetupErrorCode.ConsciousUnitsOverlap, "A,B")]),
            $"{what} : attendu ConsciousUnitsOverlap [A,B] seul ; obtenu {Describe(creation.Errors)}");
    }

    /// <summary>
    /// T1K-70 : deux emprises de 1 500 × 600 mm orientées N dans deux cases voisines est-ouest sont en contact
    /// exact (750 + 750 = 1 500 mm) : admis, sans marge. T1K-71 : une emprise de 1 502 mm et une de 1 500 mm se
    /// chevauchent de 1 mm (751 + 750) : refus. Cases intérieures, pour que l'emprise de 1 502 mm ne touche pas le
    /// bord. Une apte et une inapte : toutes deux conscientes (L878).
    /// </summary>
    [Fact]
    public void T1K70_ExactContactIsAdmitted_T1K71_OneMillimetreOfOverlapIsRefused()
    {
        var w1500 = new UnitBody(1500m, 600m, 1800m);
        var w1502 = new UnitBody(1502m, 600m, 1800m);

        AssertAdmitted(Pair(w1500, At(1, 1), w1500, At(2, 1)), "T1K-70, 1 500 + 1 500");
        AssertOverlapRefused(Pair(w1502, At(1, 1), w1500, At(2, 1)), "T1K-71, 1 502 + 1 500");
        AssertOverlapRefused(Pair(w1500, At(1, 1), w1502, At(2, 1)), "T1K-71, 1 500 + 1 502");
    }

    /// <summary>
    /// T1K-49, T1K-53, Q1.2 : grandes et petites emprises, postures différentes, dans des cases voisines ; le volume
    /// rectangulaire orienté réel décide, une emprise peut dépasser sa case.
    /// </summary>
    [Fact]
    public void T1K49_T1K53_LargeNarrowAndNonStandingFootprintsInNeighbouringCells()
    {
        var w602 = new UnitBody(602m, 600m, 1800m);
        var square1600 = new UnitBody(1600m, 1600m, 1800m);

        // 2 400 mm (1 200 de chaque côté, dépasse sa case) contre 600 mm : 1 200 + 300 = 1 500, contact.
        AssertAdmitted(Pair(Wide, At(1, 1), Standing, At(2, 1)), "2 400 N contre 600 N, voisines est-ouest");
        AssertOverlapRefused(Pair(Wide, At(1, 1), w602, At(2, 1)), "2 400 N contre 602 N : 1 mm");

        // 2 400 × 600 orientées N l'une au-dessus de l'autre : 300 + 300 < 1 500, séparées ; orientées E, la largeur
        // passe en nord-sud : 1 200 + 1 200 > 1 500, chevauchement.
        AssertAdmitted(Pair(Wide, At(1, 1), Wide, At(1, 2)), "2 400 N au-dessus de 2 400 N");
        AssertOverlapRefused(Pair(Wide, At(1, 1), Wide, At(1, 2), Direction.E, Direction.E), "2 400 E au-dessus de 2 400 E");

        // 1 600 × 1 600 : voisines orthogonales ou diagonales, 800 + 800 > 1 500.
        AssertOverlapRefused(Pair(square1600, At(1, 1), square1600, At(2, 1)), "1 600 voisines est-ouest");
        AssertOverlapRefused(Pair(square1600, At(1, 1), square1600, At(2, 2)), "1 600 voisines en diagonale");

        // T1K-53 : couchée consciente inapte, 600 × 1 800 orientée E, longue dans le sens de son orientation et ancrée par
        // la tête (décision du propriétaire du 12 décembre 2026) : son corps va de 150 mm à l'est du centre de sa case
        // (900 − 750) à 1 650 mm à l'ouest (900 + 750). Devant la tête, une emprise debout de 2 700 mm (1 350 mm de chaque
        // côté) dans la case voisine : 150 + 1 350 = 1 500, contact ; de 2 702 mm : 1 mm de chevauchement. Derrière les
        // pieds, la même emprise deux cases plus à l'ouest : 1 650 + 1 350 = 3 000, contact ; de 2 702 mm : 1 mm de
        // chevauchement.
        var w2700 = new UnitBody(2700m, 600m, 1800m);
        var w2702 = new UnitBody(2702m, 600m, 1800m);
        AssertAdmitted(
            Pair(Prone, At(1, 1), w2700, At(2, 1), Direction.E, westCondition: UnitCondition.ConsciousUnfit, westPosture: Posture.Prone),
            "couchée 1 800 E contre debout 2 700 N, devant la tête");
        AssertOverlapRefused(
            Pair(Prone, At(1, 1), w2702, At(2, 1), Direction.E, westCondition: UnitCondition.ConsciousUnfit, westPosture: Posture.Prone),
            "couchée 1 800 E contre debout 2 702 N, devant la tête");
        AssertAdmitted(
            Pair(w2700, At(1, 1), Prone, At(3, 1), Direction.N, Direction.E, eastPosture: Posture.Prone),
            "debout 2 700 N contre couchée 1 800 E, derrière les pieds");
        AssertOverlapRefused(
            Pair(w2702, At(1, 1), Prone, At(3, 1), Direction.N, Direction.E, eastPosture: Posture.Prone),
            "debout 2 702 N contre couchée 1 800 E, derrière les pieds");

        // Agenouillée sur la case d'une couchée consciente : chevauchement.
        AssertOverlapRefused(
            Pair(Prone, At(1, 1), Kneeling, At(1, 1), Direction.E, Direction.SW, UnitCondition.ConsciousUnfit, UnitCondition.ConsciousFit, Posture.Prone, Posture.Kneeling),
            "agenouillée sur une couchée consciente");
    }

    /// <summary>
    /// §9 : un couché orienté NE est admis seul, puis refusé contre un mur. Gabarit couché de 1 800 mm (dernières
    /// observations du LOT-1T), ancré par la tête (décision du propriétaire du 12 décembre 2026) : sur une carte à cases
    /// de 1 800 mm, pivot au centre de la case (1,1), centre du volume 750 mm en arrière le long de la face. Avec
    /// h = √2/2, avant (h ; −h) et droite (h ; h), les sommets sont, depuis le pivot, (−750h ± 900h ± 300h ;
    /// 750h ∓ 900h ± 300h) : (225√2 ; 75√2), (−75√2 ; −225√2), (−975√2 ; 675√2) et (−675√2 ; 975√2). Côté tête, le sommet
    /// le plus à l'est est à 225√2 ≈ 318,20 mm du pivot : un mur d'épaisseur e sur l'arête est, de face à 900 − e/2, ne
    /// chevauche que si e &gt; 1 800 − 450√2 ≈ 1 163,60 mm (admis à 1 163, refusé à 1 164). Côté pieds, le corps franchit
    /// l'arête ouest (x = −900 depuis le pivot) pour y de 900 − 300√2 ≈ 475,74 à 900 + 300√2 : le mur standard y est
    /// refusé. Le disque balayé autour du pivot (rayon √(1 650² + 300²) ≈ 1 677,05 mm) atteindrait tout mur de la case :
    /// le volume réel décide.
    /// </summary>
    [Fact]
    public void ProneFacingNorthEast_IsAdmittedAlone_ThenRefusedAgainstAWall()
    {
        BattleCreation Alone(WallType? wall, Direction side = Direction.E)
        {
            var map = new TacticalMapBuilder(3, 3, 1800m);
            if (wall is not null)
            {
                map.AddWall(At(1, 1), side, wall);
            }

            return BattleRules.Create(Scenario(
                map.Build(),
                [Unit("P", Side.Player, UnitCondition.ConsciousFit, 1, 1, Direction.NE, Posture.Prone, Prone)]));
        }

        AssertAdmitted(Alone(null), "couché NE sans mur");
        AssertAdmitted(Alone(WallType.Standard), "couché NE, mur standard de 100 mm à l'est");
        AssertAdmitted(Alone(new WallType("mur de 1 163 mm", 1163m)), "couché NE, mur de 1 163 mm à l'est");
        foreach (BattleCreation refused in new[] { Alone(new WallType("mur de 1 164 mm", 1164m)), Alone(WallType.Standard, Direction.W) })
        {
            Assert.Null(refused.State);
            Assert.Equal([(BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "P")], Signature(refused.Errors));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Cas admis du §3.1
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// 1P-Q3 : les huit orientations sont admises pour toute posture et tout état. 96 unités (8 × 3 × 4), une toutes les
    /// deux cases d'une carte de 25 × 17 (gabarit couché de 1 800 mm : un couché déborde sur les cases voisines, qui doivent
    /// rester libres, et ne doit pas toucher le bord), réparties entre les trois camps ; chaque vue restitue l'orientation, la posture et
    /// l'état donnés.
    /// </summary>
    [Fact]
    public void P1Q3_EightOrientationsForEveryPostureAndEveryCondition_AreAdmitted()
    {
        var units = new List<BattleUnitSetup>();
        foreach (Direction orientation in Enum.GetValues<Direction>())
        {
            foreach (Posture posture in Enum.GetValues<Posture>())
            {
                foreach (UnitCondition condition in Enum.GetValues<UnitCondition>())
                {
                    int index = units.Count;
                    UnitBody body = posture switch { Posture.Standing => Standing, Posture.Kneeling => Kneeling, _ => Prone };
                    units.Add(Unit($"U{index:D2}", (Side)(index % 3), condition, (2 * (index % 12)) + 1, (2 * (index / 12)) + 1, orientation, posture, body));
                }
            }
        }

        BattleState state = Created(Scenario(OpenMap(25, 17), units));

        foreach (BattleUnitSetup setup in units)
        {
            KnownUnit known = state.ViewOf(setup.Side).Units.Single(unit => unit.Id == setup.Id);
            Assert.Equal((setup.Orientation, setup.Posture, setup.Condition, setup.Position), (known.Orientation, known.Posture, known.Condition, known.Position));
        }
    }

    /// <summary>
    /// Section 2 de MEC-0005, point 2 ; B-5 : un conscient sur un corps mort ou inconscient, et deux corps superposés,
    /// sont admis. TJ-22, T1K-84, T1K-95 : la même superposition est refusée dès que les deux unités sont conscientes,
    /// même quand la situation invoque une cohabitation G2 antérieure (consciente inapte couchée sous une unité debout,
    /// comme après un réveil) : le scénario n'offre aucune dispense.
    /// </summary>
    [Fact]
    public void B5_ConsciousOnABodyIsAdmitted_TJ22_T1K84_T1K95_ConsciousOverlapIsRefusedEvenAsG2()
    {
        AssertAdmitted(Pair(Standing, At(1, 1), Prone, At(1, 1), Direction.N, Direction.E, UnitCondition.ConsciousFit, UnitCondition.Dead, Posture.Standing, Posture.Prone), "debout sur un mort");
        AssertAdmitted(Pair(Standing, At(1, 1), Prone, At(1, 1), Direction.N, Direction.SE, UnitCondition.ConsciousUnfit, UnitCondition.Unconscious, Posture.Standing, Posture.Prone), "inapte sur un inconscient");
        AssertAdmitted(Pair(Prone, At(1, 1), Prone, At(1, 1), Direction.N, Direction.E, UnitCondition.Dead, UnitCondition.Unconscious, Posture.Prone, Posture.Prone), "deux corps superposés");

        AssertOverlapRefused(Pair(Standing, At(1, 1), Prone, At(1, 1), Direction.N, Direction.E, UnitCondition.ConsciousFit, UnitCondition.ConsciousUnfit, Posture.Standing, Posture.Prone), "cohabitation G2 : debout sur une consciente inapte");
        AssertOverlapRefused(Pair(Standing, At(1, 1), Standing, At(1, 1), Direction.N, Direction.N, UnitCondition.ConsciousUnfit, UnitCondition.ConsciousUnfit), "deux inaptes superposées");
    }

    /// <summary>
    /// TJ-15 : deux unités identiques (case, orientation, emprise, ressources) exigent des identifiants distincts, et
    /// leur occupation est vérifiée séparément. TJ-27, T1K-82 : un identifiant dupliqué est refusé, sans renumérotation
    /// ni état ; la comparaison est ordinale (« P1 » et « p1 » sont distincts).
    /// </summary>
    [Fact]
    public void TJ15_TJ27_T1K82_IdentifiersAreUniqueOrdinalAndNeverRenumbered()
    {
        BattleUnitSetup Twin(string id, UnitCondition condition) =>
            Unit(id, Side.Player, condition, 1, 1, Direction.E, Posture.Prone, Prone, Profile(20, 30));

        // Deux conscientes identiques : chacune occupe son volume, d'où le chevauchement.
        BattleCreation conscious = BattleRules.Create(Scenario(OpenMap(3, 3), [Twin("A", UnitCondition.ConsciousFit), Twin("B", UnitCondition.ConsciousUnfit)]));
        Assert.Null(conscious.State);
        Assert.Equal([(BattleSetupErrorCode.ConsciousUnitsOverlap, "A,B")], Signature(conscious.Errors));

        // Une consciente et un mort identiques : deux unités distinctes, toutes deux présentes.
        BattleState twins = Created(Scenario(OpenMap(3, 3), [Twin("A", UnitCondition.ConsciousFit), Twin("B", UnitCondition.Dead)]));
        Assert.Equal(["A", "B"], twins.ViewOf(Side.Player).Units.Select(unit => unit.Id.Value));

        // Même identifiant : refus, aucun état, aucune renumérotation.
        BattleCreation duplicated = BattleRules.Create(Scenario(OpenMap(3, 3), [Twin("A", UnitCondition.Dead), Twin("A", UnitCondition.Unconscious)]));
        Assert.Null(duplicated.State);
        Assert.Equal([(BattleSetupErrorCode.DuplicateUnitId, "A")], Signature(duplicated.Errors));

        // Trois porteurs du même identifiant : seulement des erreurs d'identifiant dupliqué, qui le nomment.
        BattleCreation tripled = BattleRules.Create(Scenario(
            OpenMap(3, 3),
            [Unit("P1", Side.Player, UnitCondition.Dead, 0, 0), Unit("P1", Side.Player, UnitCondition.Dead, 1, 0), Unit("P1", Side.Hostile, UnitCondition.Dead, 2, 0)]));
        Assert.Null(tripled.State);
        Assert.NotEmpty(tripled.Errors);
        Assert.All(tripled.Errors, error => Assert.Equal((BattleSetupErrorCode.DuplicateUnitId, "P1"), (error.Code, string.Join(",", error.Units.Select(unit => unit.Value)))));

        // Comparaison ordinale : la casse distingue.
        BattleState cased = Created(Scenario(OpenMap(3, 3), [Unit("P1", Side.Player, UnitCondition.ConsciousFit, 0, 0), Unit("p1", Side.Player, UnitCondition.ConsciousFit, 2, 2)]));
        Assert.Equal(2, cased.ViewOf(Side.Player).Units.Count);
    }

    /// <summary>
    /// T1K-34, T1K-83, MEC-0004 §3.2 : les bornes sont admises telles quelles (solde nul, solde au plafond,
    /// récupération nulle ou supérieure au plafond), sans écrêtage ni bonus de création ; hors bornes, voir le cas
    /// par code ci-dessus : aucun état, donc aucune valeur écrêtée.
    /// </summary>
    [Fact]
    public void T1K34_T1K83_ResourceBoundsAreAdmittedUnchanged()
    {
        UnitResources[] admitted =
        [
            new(60, 60, 100, 20, 60, 100),
            new(60, 0, 100, 0, 0, 0),
            new(50, 80, 40, 90, 49, 1),
            new(1, 0, 1, 0, 1, 1),
        ];
        BattleUnitSetup[] units = admitted.Select((resources, index) => Unit($"P{index}", Side.Player, UnitCondition.ConsciousFit, index, 0, resources: resources)).ToArray();

        BattleState state = Created(Scenario(OpenMap(4, 1), units));

        for (int index = 0; index < admitted.Length; index++)
        {
            Assert.Equal(admitted[index], ResourcesOf(state, $"P{index}"));
        }
    }

    /// <summary>
    /// T1K-76 (admission), A-10.3 : une bataille sans unité apte, et même sans aucune unité, est admise. Son
    /// déroulement est vérifié par <c>BattlePhaseTests</c>.
    /// </summary>
    [Fact]
    public void T1K76_BattleWithoutFitUnitOrWithoutAnyUnit_IsAdmitted()
    {
        BattleState empty = Created(Scenario(OpenMap(2, 2), []));
        Assert.Empty(empty.ViewOf(Side.Player).Units);

        BattleState unfit = Created(Scenario(
            OpenMap(4, 1), // gabarit couché de 1 800 mm ancré par la tête : corps orientés à l'est, étendus vers l'ouest (H jusqu'à x = −150, dans la carte)
            [
                Unit("P", Side.Player, UnitCondition.ConsciousUnfit, 0, 0),
                Unit("H", Side.Hostile, UnitCondition.Unconscious, 1, 0, Direction.E, Posture.Prone, Prone),
                Unit("N", Side.Neutral, UnitCondition.Dead, 2, 0, Direction.E, Posture.Prone, Prone),
            ]));
        Assert.Equal(BattleStatus.Created, unfit.Status);
    }

    /// <summary>
    /// T1K-100, B-7 : scénario A, une case ou un mur de terrain fixe déclaré inconnu d'un camp, refusé sans correction ;
    /// scénario B, identique avec terrain et murs connus mais un occupant caché, admis : l'occupant ne figure pas dans
    /// la vue du Joueur. 1P-Q6 b : déclarer toutes les unités non-Joueur est admis.
    /// </summary>
    [Fact]
    public void T1K100_UnknownFixedTerrainIsRefused_HiddenOccupantIsAdmitted_TotalDeclarationIsAdmitted()
    {
        BattleScenario main = MainBattle();

        // A : case, puis mur, déclarés inconnus du Joueur.
        foreach (UnknownFixedTerrain unknown in new[]
        {
            new UnknownFixedTerrain(Side.Player, At(3, 1), null),
            new UnknownFixedTerrain(Side.Player, At(2, 0), Direction.E),
        })
        {
            BattleCreation refused = BattleRules.Create(main with { UnknownFixedTerrain = [unknown] });
            Assert.Null(refused.State);
            Assert.Equal([(BattleSetupErrorCode.UnknownFixedTerrain, string.Empty)], Signature(refused.Errors));
        }

        // B : la bataille principale, où H2 est cachée.
        BattleState hidden = Created(main);
        Assert.DoesNotContain(hidden.ViewOf(Side.Player).Units, unit => unit.Id == Id("H2"));
        Assert.Contains(hidden.ViewOf(Side.Hostile).Units, unit => unit.Id == Id("H2"));

        // 1P-Q6 b : toutes les unités non-Joueur déclarées, y compris H2.
        BattleState total = Created(main with { DeclaredKnowledge = [.. main.DeclaredKnowledge, Declare(Side.Player, "H2")] });
        Assert.Equal(13, total.ViewOf(Side.Player).Units.Count);
    }
}
