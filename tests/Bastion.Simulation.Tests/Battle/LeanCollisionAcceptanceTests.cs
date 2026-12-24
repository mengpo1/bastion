using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.LeanCollisionKit;
using Corps = Bastion.Simulation.Tests.Battle.LeanCollisionOracle;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants des collisions d'un corps penché (LOT-1W-P-1, critère P1-A03 ; <c>MEC-0010</c>, M10-C02,
/// PA-12 ; règles de contact A-5, d'obstruction M6-C12, de rencontre M6-C13, de contact au repos M7-C07, corps
/// traversables). Attendus écrits à la main ou rendus par <see cref="LeanCollisionOracle"/>.
/// </summary>
/// <remarks>
/// <b>Union, boîte et enveloppe.</b> Avec les paramètres de la section 5, les deux parties ont la même profondeur : leur union
/// est exactement un rectangle orienté de 1 050 × 600 mm, qui est aussi son enveloppe convexe. Les cas qui distinguent
/// l'union d'une boîte ou d'une enveloppe emploient donc une partie haute moins profonde (<see cref="Tee"/>), donnée de test.
/// </remarks>
public class LeanCollisionAcceptanceTests
{
    /// <summary>
    /// Partie haute de 200 mm de profondeur : l'union a un creux de chaque côté. Face à l'est, penché à droite : partie basse
    /// [−300 ; 300]², partie haute x ∈ [−100 ; 100], y ∈ [150 ; 750].
    /// </summary>
    private static readonly UnitProfile Tee = WithLean(StandingLean with { UpperDepthMm = 200 }, KneelingLean with { UpperDepthMm = 200 });

    private static BattleUnitSetup P1(Direction facing, Lean lean, Posture posture = Posture.Standing, UnitProfile? profile = null, int column = 5, int row = 5) =>
        Leaner("P1", Side.Player, column, row, facing, lean, posture, Blind(profile ?? Rifleman));

    private static BattleUnitSetup H1(Direction facing, Lean lean, UnitProfile? profile = null, Posture posture = Posture.Standing) =>
        Leaner("H1", Side.Hostile, 5, 5, facing, lean, posture, Blind(profile ?? Rifleman));

    /// <summary>Marcheur ou voisin du Joueur ou des Hostiles, de volume donné, sans vue.</summary>
    private static BattleUnitSetup Block(string id, Side side, int column, int row, Direction facing, int widthMm, int depthMm, int tu = 60) =>
        Fighter(id, side, column, row, facing, tu: tu, profile: Bulky(widthMm, depthMm));

    private static GridPosition Beside(Direction direction, int column = 5, int row = 5) => At(column, row).Step(direction);

    private static void AssertCreation(TacticalMap map, BattleSetupErrorCode? refusal, string context, params BattleUnitSetup[] units)
    {
        BattleCreation creation = Create(map, units);
        Assert.True(
            (creation.Succeeded ? null : Codes(creation)) == refusal?.ToString(),
            $"{context} : attendu {refusal?.ToString() ?? "création"}, obtenu « {BattleTestData.Describe(creation.Errors)} ».");
    }

    // ------------------------------------------------------------------------------------------------
    // Union exacte
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Un voisin dont un coin entre dans le creux de l'union, sans toucher aucune partie, est admis : coin en (200 ; 400) dans le
    /// repère de l'unité (avant ; côté penché), hors des deux parties mais dans l'enveloppe convexe et dans la boîte. Avancé
    /// jusqu'à la face de la partie haute (100 mm), il la touche : admis ; un demi-millimètre de plus : refusé. Quatre
    /// orientations droites, deux côtés, debout et à genou.
    /// </summary>
    [Fact]
    public void TheFootprint_IsTheExactUnion_NeitherABoxNorAHull()
    {
        foreach (Posture posture in Upright)
        {
            foreach (Direction facing in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
            {
                foreach (Lean lean in Sides)
                {
                    GridPosition cell = Beside(facing).Step(Corps.Toward(facing, lean));
                    foreach ((int depth, bool touches, bool overlaps) in new[] { (2600, false, false), (2799, false, false), (2800, true, false), (2801, true, true) })
                    {
                        string context = $"{posture} {facing} {lean}, voisin de {depth} mm";
                        BattleUnitSetup leaner = P1(facing, lean, posture, Tee);
                        BattleUnitSetup neighbour = Block("H1", Side.Hostile, cell.Column, cell.Row, facing, 2200, depth);
                        List<Vec[]> union = Corps.Parts(leaner);
                        Assert.Equal((touches, overlaps), (Corps.Meet(union, Corps.Parts(neighbour)), Corps.Overlap(union, Corps.Parts(neighbour))));
                        Assert.True(Corps.Overlap([Corps.Hull(union)], Corps.Parts(neighbour)), $"{context} : le voisin doit entrer dans l'enveloppe.");

                        AssertCreation(Open(11, 11), overlaps ? BattleSetupErrorCode.ConsciousUnitsOverlap : null, context, leaner, neighbour);
                        AssertCreation(Open(11, 11), null, $"{context}, jumeau neutre", leaner with { Lean = Lean.None }, neighbour);
                        if (!overlaps)
                        {
                            Assert.Equal(touches ? "Contact" : null, Bases(Start(Open(11, 11), [leaner, neighbour]), Side.Player, "H1"));
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// La partie basse reste dans l'union : du côté opposé au penché, un voisin de 2 400 mm de large va jusqu'à la face basse
    /// (300 mm, contact admis) ; 2 401 mm la chevauche. Du côté penché, la limite est la face haute (750 mm).
    /// </summary>
    [Theory]
    [InlineData(false, 2400, false)]
    [InlineData(false, 2401, true)]
    [InlineData(true, 1500, false)]
    [InlineData(true, 1501, true)]
    [InlineData(true, 2400, true)]
    public void BothParts_BelongToTheFootprint(bool leaningSide, int width, bool overlaps)
    {
        foreach (Direction facing in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            foreach (Lean lean in Sides)
            {
                Direction toward = Corps.Toward(facing, lean);
                GridPosition cell = Beside(leaningSide ? toward : ExactOracles.Turn(toward, 4));
                AssertCreation(
                    Open(11, 11),
                    overlaps ? BattleSetupErrorCode.ConsciousUnitsOverlap : null,
                    $"{facing} {lean}, {width} mm",
                    P1(facing, lean),
                    Block("H1", Side.Hostile, cell.Column, cell.Row, facing, width, 100));
            }
        }
    }

    /// <summary>
    /// Deux unités penchées l'une vers l'autre, dans deux cases voisines : leurs parties hautes se touchent au bord commun
    /// (450 + 300 = 750 mm), contact admis et connu des deux camps ; 1 mm de décalage de plus : chevauchement.
    /// </summary>
    [Theory]
    [InlineData(450, false)]
    [InlineData(451, true)]
    public void TwoLeaningUnits_MayTouchButNotOverlap(int lateral, bool overlaps)
    {
        BattleUnitSetup north = P1(Direction.E, Lean.Right);
        BattleUnitSetup south = Leaner(
            "H1", Side.Hostile, 5, 6, Direction.E, Lean.Left, profile: Blind(WithLean(StandingLean with { UpperLateralMm = lateral })));
        AssertCreation(Open(11, 11), overlaps ? BattleSetupErrorCode.ConsciousUnitsOverlap : null, $"{lateral} mm", north, south);
        if (!overlaps)
        {
            BattleState state = Start(Open(11, 11), [north, south]);
            Assert.Equal(("Contact", "Contact"), (Bases(state, Side.Player, "H1"), Bases(state, Side.Hostile, "P1")));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Obstacles fixes
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Table de l'étude (E-04) : murs d'arête de la case, épais de 100 mm, que le corps penché chevauche. Une orientation
    /// droite en rencontre un, une diagonale deux. Réécrite de <c>resultats.txt</c>.
    /// </summary>
    private static readonly Dictionary<(Direction, Lean), string> BlockingWalls = new()
    {
        [(Direction.N, Lean.Right)] = "E",
        [(Direction.N, Lean.Left)] = "W",
        [(Direction.NE, Lean.Right)] = "E,S",
        [(Direction.NE, Lean.Left)] = "N,W",
        [(Direction.E, Lean.Right)] = "S",
        [(Direction.E, Lean.Left)] = "N",
        [(Direction.SE, Lean.Right)] = "S,W",
        [(Direction.SE, Lean.Left)] = "N,E",
        [(Direction.S, Lean.Right)] = "W",
        [(Direction.S, Lean.Left)] = "E",
        [(Direction.SW, Lean.Right)] = "N,W",
        [(Direction.SW, Lean.Left)] = "E,S",
        [(Direction.W, Lean.Right)] = "N",
        [(Direction.W, Lean.Left)] = "S",
        [(Direction.NW, Lean.Right)] = "N,E",
        [(Direction.NW, Lean.Left)] = "S,W",
    };

    /// <summary>
    /// Murs d'arête : 2 postures × 8 orientations × 2 côtés × 4 arêtes, par création réelle, par la table de l'étude et par
    /// l'oracle. Au neutre, aucun mur n'est chevauché.
    /// </summary>
    [Fact]
    public void EdgeWalls_BlockAsInTheStudy_InEveryPose()
    {
        int configurations = 0;
        foreach (Direction edge in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            TacticalMap map = new TacticalMapBuilder(11, 11, 1500m).AddWall(At(5, 5), edge, WallType.Standard).Build();
            foreach (Posture posture in Upright)
            {
                foreach (((Direction facing, Lean lean), string walls) in BlockingWalls)
                {
                    BattleUnitSetup leaner = P1(facing, lean, posture);
                    bool blocked = walls.Split(',').Contains(edge.ToString());
                    Assert.Equal(!blocked, Corps.FitsMap(map, Corps.Parts(leaner)));
                    AssertCreation(
                        map, blocked ? BattleSetupErrorCode.FootprintOverlapsFixedObstacle : null, $"{posture} {facing} {lean}, mur {edge}",
                        leaner, Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0));
                    AssertCreation(map, null, $"{posture} {facing} neutre, mur {edge}",
                        leaner with { Lean = Lean.None }, Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0));
                    configurations++;
                }
            }
        }

        Assert.Equal(128, configurations);
    }

    /// <summary>
    /// Limite au millimètre, dans les 16 poses. Mur (face à 700 mm) : en orientation droite, contact à 400 mm de décalage (400 + 300),
    /// chevauchement à 401 ; en diagonale, la pointe de la partie haute est à (d + 600)/√2, soit 699,3 mm pour d = 389 et 700,04
    /// pour d = 390. Cases voisines infranchissables (face à 750 mm) : contact à 450 et chevauchement à 451 ; en diagonale
    /// 749,8 mm pour 460 et 750,2 pour 461. La table expérimentale (450) tient donc entre des blocs, jamais contre un mur.
    /// </summary>
    [Fact]
    public void FixedObstacles_AdmitContact_AndRefuseOneMillimetreMore()
    {
        var walled = new TacticalMapBuilder(11, 11, 1500m);
        foreach (Direction edge in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            walled.AddWall(At(5, 5), edge, WallType.Standard);
        }

        var boxed = new TacticalMapBuilder(11, 11, 1500m);
        foreach (Direction direction in Headings)
        {
            boxed.Block(Beside(direction));
        }

        foreach ((TacticalMap map, int straight, int diagonal) in new[] { (walled.Build(), 400, 389), (boxed.Build(), 450, 460) })
        {
            foreach (Direction facing in Headings)
            {
                foreach (Lean lean in Sides)
                {
                    int last = facing.IsDiagonal() ? diagonal : straight;
                    foreach (int lateral in new[] { last, last + 1 })
                    {
                        BattleUnitSetup leaner = P1(facing, lean, profile: WithLean(StandingLean with { UpperLateralMm = lateral }));
                        Assert.Equal(lateral == last, Corps.FitsMap(map, Corps.Parts(leaner)));
                        AssertCreation(
                            map, lateral == last ? null : BattleSetupErrorCode.FootprintOverlapsFixedObstacle, $"{facing} {lean}, décalage {lateral}",
                            leaner, Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0));
                    }
                }
            }
        }
    }

    /// <summary>
    /// Bord de la carte : dans une case de coin, le penché vers le bord touche la limite (750 mm) et reste admis dans les huit
    /// orientations ; 1 mm de plus vers le bord (461 mm en diagonale) sort de la carte et est refusé ; le même décalage vers
    /// l'intérieur est admis.
    /// </summary>
    [Fact]
    public void TheMapBorder_IsNotCrossed()
    {
        TacticalMap map = Open(11, 11);
        int refused = 0;
        foreach (Direction facing in Headings)
        {
            foreach (Lean lean in Sides)
            {
                BattleUnitSetup other = Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0);
                AssertCreation(map, null, $"{facing} {lean}", P1(facing, lean, column: 0, row: 0), other);
                BattleUnitSetup wider = P1(
                    facing, lean, profile: WithLean(StandingLean with { UpperLateralMm = facing.IsDiagonal() ? 461 : 451 }), column: 0, row: 0);
                Direction toward = Corps.Toward(facing, lean);
                bool outside = toward is not (Direction.E or Direction.SE or Direction.S);
                Assert.Equal(!outside, Corps.FitsMap(map, Corps.Parts(wider)));
                AssertCreation(map, outside ? BattleSetupErrorCode.FootprintOverlapsFixedObstacle : null, $"{facing} {lean}, vers {toward}", wider, other);
                refused += outside ? 1 : 0;
            }
        }

        Assert.Equal(10, refused);
    }

    /// <summary>
    /// Angles diagonaux. L'unité face au nord-est se penche à droite vers le coin sud-est de sa case, en (750 ; 750), sur une
    /// partie haute de 900 mm de large (donnée de test, seule assez large pour l'atteindre). Bloc en (6,6), dont l'angle est à
    /// 750√2 = 1 060,66 mm : la face, à d + 450, l'atteint à 611 et non à 610. Mur au sud de (6,5), dont l'angle est en
    /// (750 ; 700) et donc à 1 025,3 mm : 576 et non 575. Avec les paramètres expérimentaux (face à 750 mm), les deux sont loin.
    /// </summary>
    [Theory]
    [InlineData("bloc", 610, 611)]
    [InlineData("mur", 575, 576)]
    public void DiagonalCorners_AreJudgedExactly(string obstacle, int free, int blocked)
    {
        var builder = new TacticalMapBuilder(11, 11, 1500m);
        TacticalMap map = (obstacle == "bloc" ? builder.Block(At(6, 6)) : builder.AddWall(At(6, 5), Direction.S, WallType.Standard)).Build();
        BattleUnitSetup other = Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0);
        AssertCreation(map, null, "paramètres expérimentaux", P1(Direction.NE, Lean.Right), other);
        foreach (int lateral in new[] { free, blocked })
        {
            BattleUnitSetup leaner = P1(Direction.NE, Lean.Right, profile: WithLean(StandingLean with { UpperLateralMm = lateral, UpperWidthMm = 900 }));
            Assert.Equal(lateral == free, Corps.FitsMap(map, Corps.Parts(leaner)));
            AssertCreation(map, lateral == free ? null : BattleSetupErrorCode.FootprintOverlapsFixedObstacle, $"{obstacle}, {lateral} mm", leaner, other);
        }
    }

    /// <summary>
    /// Contact en un seul point : partie haute de 1 500 mm de profondeur, face à l'est, penchée à droite ; son coin est celui du
    /// bloc diagonal (6,6), en (750 ; 750) : admis. À 1 502 mm et 451 mm, le coin entre de 1 mm dans le bloc : refusé.
    /// </summary>
    [Theory]
    [InlineData(1500, 450, true)]
    [InlineData(1502, 450, true)]
    [InlineData(1500, 451, true)]
    [InlineData(1502, 451, false)]
    public void APointContactWithABlock_IsAdmitted(int depth, int lateral, bool free)
    {
        TacticalMap map = new TacticalMapBuilder(11, 11, 1500m).Block(At(6, 6)).Build();
        AssertCreation(
            map, free ? null : BattleSetupErrorCode.FootprintOverlapsFixedObstacle, $"{depth} × {lateral}",
            P1(Direction.E, Lean.Right, profile: WithLean(StandingLean with { UpperDepthMm = depth, UpperLateralMm = lateral })),
            Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0));
    }

    // ------------------------------------------------------------------------------------------------
    // Protocole E-04 : voisins couchés conscients
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Protocole E-04 : unité en (5,5), 8 orientations × 2 côtés ; voisin couché conscient dans l'une des 8 cases voisines, 8
    /// orientations. Sur 1 024 configurations, 960 sont valides au neutre ; 24 deviennent un conflit <b>en plan</b> avec la partie
    /// haute, qu'aucune intersection en volume n'accompagne (le couché mesure 500 mm, la partie haute commence à 1 200 ou 800).
    /// Loi écrite à la main : le voisin est couché en s'éloignant dans une case diagonale, son corps revenant vers l'unité, et
    /// cette diagonale est celle du penché ou en est à 45°.
    /// </summary>
    /// <remarks>
    /// <b>Conflit statique et refus de commande.</b> Ces 24 cas sont ici des refus de <i>création</i> : deux volumes réels
    /// conscients se chevauchent au repos. P-1 n'a pas de commande de penché ; en P-2, les mêmes configurations deviendront des
    /// refus de se pencher, faute de place (M10-C05), avec révélation d'une unité cachée en cause. Ce test ne les vérifie pas.
    /// Le compte de l'étude porte sur les mêmes 960 configurations : les 64 autres chevauchent déjà le volume neutre.
    /// </remarks>
    [Theory]
    [InlineData(Posture.Standing)]
    [InlineData(Posture.Kneeling)]
    public void StudyProtocolE04_Gives24PlanConflicts_Among960ValidConfigurations(Posture posture)
    {
        TacticalMap map = Open(11, 11);
        int valid = 0;
        int conflicts = 0;
        foreach (Direction facing in Headings)
        {
            foreach (Lean lean in Sides)
            {
                BattleUnitSetup leaner = P1(facing, lean, posture);
                List<Vec[]> union = Corps.Parts(leaner);
                foreach (Direction toward in Headings)
                {
                    foreach (Direction lying in Headings)
                    {
                        GridPosition cell = Beside(toward);
                        BattleUnitSetup prone = Fighter("H1", Side.Hostile, cell.Column, cell.Row, lying, Posture.Prone, tu: 0, profile: Blind(Infantry));
                        List<Vec[]> body = Corps.Parts(prone);
                        string context = $"{posture} {facing} {lean}, voisin {toward} couché {lying}";
                        bool neutral = !Corps.Overlap([union[0]], body);
                        AssertCreation(map, neutral ? null : BattleSetupErrorCode.ConsciousUnitsOverlap, $"{context}, neutre", leaner with { Lean = Lean.None }, prone);
                        if (!neutral)
                        {
                            AssertCreation(map, BattleSetupErrorCode.ConsciousUnitsOverlap, context, leaner, prone);
                            continue;
                        }

                        valid++;
                        bool conflict = Corps.Overlap(union, body);
                        int apart = ((int)toward - (int)Corps.Toward(facing, lean) + 8) % 8;
                        Assert.Equal(lying == toward && toward.IsDiagonal() && apart is (0 or 1 or 7), conflict);
                        AssertCreation(map, conflict ? BattleSetupErrorCode.ConsciousUnitsOverlap : null, context, leaner, prone);
                        if (!conflict)
                        {
                            continue;
                        }

                        conflicts++;

                        // Un corps mort ou inconscient, au même endroit, est traversable : admis, et connu par recouvrement.
                        foreach (UnitCondition condition in new[] { UnitCondition.Dead, UnitCondition.Unconscious })
                        {
                            BattleState state = Start(map, [leaner, prone with { Condition = condition }, Fighter("H2", Side.Hostile, 10, 10, Direction.E, tu: 0)]);
                            Assert.Equal("Contact", Bases(state, Side.Player, "H1"));
                        }
                    }
                }
            }
        }

        Assert.Equal((960, 24), (valid, conflicts));
    }

    /// <summary>
    /// Voisins debout ou à genou, centrés dans leur case : jamais touchés par une unité penchée avec les paramètres
    /// expérimentaux (2 postures de l'unité × 16 poses × 8 cases × 8 orientations × 2 postures du voisin, par l'oracle ;
    /// création réelle pour l'unité debout).
    /// </summary>
    [Fact]
    public void UprightNeighbours_AreNeverTouched()
    {
        TacticalMap map = Open(11, 11);
        foreach (Posture posture in Upright)
        {
            foreach (Direction facing in Headings)
            {
                foreach (Lean lean in Sides)
                {
                    BattleUnitSetup leaner = P1(facing, lean, posture);
                    List<Vec[]> union = Corps.Parts(leaner);
                    foreach (Direction toward in Headings)
                    {
                        foreach (Direction heading in Headings)
                        {
                            foreach (Posture other in Upright)
                            {
                                GridPosition cell = Beside(toward);
                                BattleUnitSetup neighbour = Fighter("H1", Side.Hostile, cell.Column, cell.Row, heading, other, tu: 0, profile: Blind(Infantry));
                                Assert.False(Corps.Meet(union, Corps.Parts(neighbour)));
                                if (posture == Posture.Standing && other == Posture.Standing)
                                {
                                    BattleCreation creation = Create(map, leaner, neighbour);
                                    Assert.True(creation.Succeeded, $"{facing} {lean}, voisin {toward} {heading}");
                                    Assert.Empty(creation.State!.Perception.Contacts);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Marche d'une unité neutre le long d'un voisin penché
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// P1, neutre et sans vue, marche vers l'est de (3,6) à (7,6), au sud de H1 (5,5), caché, face à l'est. Largeur 1 502 mm : il
    /// entre de 1 mm dans la partie haute penchée à droite au second pas, refusé sans coût, H1 révélé par obstruction dans la
    /// translation. 1 500 mm : il la longe au contact, admis, rencontre puis contact au repos en (5,6), sans interrompre la
    /// marche ; le contact cesse à l'arrivée en (6,6), H1 disparaît donc au troisième pas.
    /// 1 498 mm : rien. H1 neutre ou penché à gauche : rien, à toute largeur.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 1498, "")]
    [InlineData(Lean.Right, 1500, "rencontre")]
    [InlineData(Lean.Right, 1502, "obstruction")]
    [InlineData(Lean.None, 1502, "")]
    [InlineData(Lean.Left, 1502, "")]
    public void AWalk_MeetsTheRealLeaningVolume(Lean lean, int width, string expected)
    {
        foreach (Posture posture in Upright)
        {
            BattleState state = Start(Open(11, 11), [Block("P1", Side.Player, 3, 6, Direction.E, width, 600), H1(Direction.E, lean, posture: posture)]);
            Assert.Null(Bases(state, Side.Player, "H1"));
            WalkResult walk = HiddenKit.Order(state, "P1", At(7, 6));
            Assert.True(walk.Accepted, walk.Message);
            Assert.True(walk.Steps[0].Outcome.Accepted);
            Assert.Empty(walk.Steps[0].Encountered);
            WalkStepReport second = walk.Steps[1];
            switch (expected)
            {
                case "obstruction":
                    Assert.Equal((2, false), (walk.Steps.Count, second.Outcome.Accepted));
                    Assert.Equal(["H1@FirstTranslation"], HiddenKit.Blocked(second));
                    Assert.Equal((At(4, 6), 56), (Own(walk.State, "P1").Position, Own(walk.State, "P1").Resources!.Tu));
                    Assert.Equal("Obstruction", Bases(walk.State, Side.Player, "H1"));
                    Assert.Equal(lean, Seen(walk.State, Side.Player, "H1").Lean);
                    break;
                case "rencontre":
                    Assert.Equal(["H1@FirstTranslation"], HiddenKit.Met(second));
                    Assert.Equal(lean, second.Encountered[0].Unit.Lean);
                    Assert.Equal("H1[Contact]", ObservationKit.Known(second.View));
                    Assert.Equal((4, At(7, 6)), (walk.Steps.Count, Own(walk.State, "P1").Position));
                    Assert.Equal(["H1"], HiddenKit.Gone(walk.Steps[2]));
                    Assert.Null(Bases(walk.State, Side.Player, "H1"));
                    break;
                default:
                    Assert.Equal((4, At(7, 6)), (walk.Steps.Count, Own(walk.State, "P1").Position));
                    Assert.All(walk.Steps, step => Assert.Empty(step.Encountered));
                    Assert.Null(Bases(walk.State, Side.Player, "H1"));
                    break;
            }
        }
    }

    /// <summary>
    /// Campagne contre l'oracle de translation : un pas droit d'un marcheur mince (100 mm de profondeur) de 1 200 à 2 200 mm de
    /// large, le long de H1, dans les quatre directions et sur les deux couloirs voisins, H1 dans ses 8 orientations, neutre et
    /// penché des deux côtés, avec les paramètres expérimentaux et avec le creux de <see cref="Tee"/>. Refus et obstruction,
    /// rencontre et contact au repos égaux à l'oracle ; les trois issues, et leur différence avec le neutre, sont observées.
    /// </summary>
    [Fact]
    public void StraightSteps_AlongALeaningUnit_MatchTheSweepOracle()
    {
        int steps = 0;
        int blocked = 0;
        int met = 0;
        int differs = 0;
        foreach (UnitProfile profile in new[] { Rifleman, Tee })
        {
            foreach (Direction facing in Headings)
            {
                foreach (Direction direction in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
                {
                    foreach (int lane in new[] { 2, -2 })
                    {
                        GridPosition arrival = Beside(ExactOracles.Turn(direction, lane));
                        GridPosition start = arrival.Step(ExactOracles.Turn(direction, 4));
                        foreach (int width in new[] { 1200, 1500, 1520, 1800, 2200 })
                        {
                            string? neutral = null;
                            foreach (Lean lean in new[] { Lean.None, Lean.Left, Lean.Right })
                            {
                                BattleUnitSetup walker = Block("P1", Side.Player, start.Column, start.Row, direction, width, 100, tu: 4);
                                BattleUnitSetup hidden = H1(facing, lean, profile);
                                List<Vec[]> still = Corps.Parts(hidden);
                                if (Corps.Meet(Corps.Parts(walker), still))
                                {
                                    continue;
                                }

                                (int dx, int dy) = direction.Offset();
                                (bool overlaps, bool meets) = Corps.Sweep(Corps.Parts(walker)[0], new Vec(1500 * dx, 1500 * dy), still);
                                bool rests = Corps.Meet(Corps.Parts(walker with { Position = arrival }), still);
                                string expected = overlaps ? "obstruction" : meets ? rests ? "rencontre, contact" : "rencontre" : "libre";
                                WalkResult walk = HiddenKit.Order(Start(Open(11, 11), [walker, hidden]), "P1", arrival);
                                WalkStepReport step = Assert.Single(walk.Steps);
                                string actual = !step.Outcome.Accepted ? step.RevealedByObstruction.Count == 1 ? "obstruction" : "refus muet"
                                    : step.Encountered.Count == 1 ? Bases(walk.State, Side.Player, "H1") == "Contact" ? "rencontre, contact" : "rencontre"
                                    : "libre";
                                Assert.True(expected == actual, $"H1 {facing} {lean}, {width} mm vers {direction} en {arrival} : oracle « {expected} », moteur « {actual} ».");
                                neutral ??= actual;
                                steps++;
                                blocked += overlaps ? 1 : 0;
                                met += !overlaps && meets ? 1 : 0;
                                differs += actual != neutral ? 1 : 0;
                            }
                        }
                    }
                }
            }
        }

        Assert.True(steps > 1500 && blocked > 100 && met > 10 && differs > 100, $"{steps} pas, {blocked} bloqués, {met} rencontres, {differs} différents du neutre.");
    }

    /// <summary>
    /// Reptation d'un fantassin ordinaire : couché en (7,7) face au sud-est, il recule d'une case vers le nord-ouest ; ses pieds
    /// arriveraient dans la partie haute de H1, en (5,5) face à l'est penché à droite (l'un des 24 conflits). Le pas est refusé et
    /// H1 révélé dans la seconde branche ; H1 neutre, il est exécuté. C'est le seul cas ordinaire du profil expérimental : un
    /// marcheur debout ou à genou, centré, n'atteint jamais la case de l'unité penchée sans atteindre son corps neutre.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, false)]
    [InlineData(Lean.None, true)]
    [InlineData(Lean.Left, true)]
    public void ACrawl_IsBlockedByTheUpperBody(Lean lean, bool free)
    {
        BattleState state = Start(Open(12, 12), [Fighter("P1", Side.Player, 7, 7, Direction.SE, Posture.Prone, profile: Blind(Infantry)), H1(Direction.E, lean)]);
        WalkResult walk = HiddenKit.Order(state, "P1", At(6, 6));
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.Equal(free, step.Outcome.Accepted);
        Assert.Equal(free ? [] : new[] { "H1@SecondTranslation" }, HiddenKit.Blocked(step));
        Assert.Equal(free ? null : "Obstruction", Bases(walk.State, Side.Player, "H1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Rotation et posture d'une unité neutre
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Rotation d'un quart de tour (est vers sud) de P1 en (5,6), large de 900 mm : ses coins passent à √(450² + (p/2)²) du
    /// centre, soit 750 mm pour 1 200 mm de profondeur. H1 (5,5), caché, penché à droite, a sa face haute à 750 mm de ce centre.
    /// 1 200 : contact à un seul angle, rencontre sans contact au repos ensuite ; 1 201 : chevauchement, refus sans coût et
    /// obstruction ; 1 199 : rien. H1 neutre ou penché à gauche : rien.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 1199, "")]
    [InlineData(Lean.Right, 1200, "rencontre")]
    [InlineData(Lean.Right, 1201, "obstruction")]
    [InlineData(Lean.None, 1201, "")]
    [InlineData(Lean.Left, 1201, "")]
    public void ARotation_SweepsAgainstTheRealLeaningVolume(Lean lean, int depth, string expected)
    {
        BattleState state = Start(Open(11, 11), [Block("P1", Side.Player, 5, 6, Direction.E, 900, depth), H1(Direction.E, lean)]);
        Assert.Null(Bases(state, Side.Player, "H1"));
        UnitActionResult turn = ObservationKit.Turn(state, "P1", Direction.S);
        Assert.Equal(expected != "obstruction", turn.Accepted);
        Assert.Equal(expected == "obstruction" ? "H1" : string.Empty, ObservationKit.Ids(turn.RevealedByObstruction));
        Assert.Equal(expected == "rencontre" ? "H1" : string.Empty, ObservationKit.Ids(turn.Encountered));
        Assert.Equal(expected == "obstruction" ? 60 : 58, Own(turn.State, "P1").Resources!.Tu);
        Assert.Equal(expected == "obstruction" ? "Obstruction" : null, Bases(turn.State, Side.Player, "H1"));
        Assert.All(turn.Encountered.Concat(turn.RevealedByObstruction), unit => Assert.Equal(lean, unit.Lean));
    }

    /// <summary>
    /// Changement de posture d'un fantassin ordinaire, debout en (6,6) face au sud-est, dos à H1 (5,5) face à l'est, qu'il ne
    /// connaît pas. H1 penché à droite : se coucher étendrait ses pieds dans la partie haute, refus sans coût et obstruction ;
    /// H1 neutre ou penché à gauche : il se couche. S'agenouiller est toujours possible.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, false)]
    [InlineData(Lean.None, true)]
    [InlineData(Lean.Left, true)]
    public void AProneChange_IsBlockedByTheUpperBody(Lean lean, bool free)
    {
        foreach (Posture leaning in Upright)
        {
            BattleState state = Start(Open(12, 12), [Fighter("P1", Side.Player, 6, 6, Direction.SE), Leaner("H1", Side.Hostile, 5, 5, Direction.E, lean, leaning)]);
            Assert.Null(Bases(state, Side.Player, "H1"));
            UnitActionResult lie = ObservationKit.Adopt(state, "P1", Posture.Prone);
            Assert.Equal(free, lie.Accepted);
            Assert.Equal(free ? ActionRefusal.None : ActionRefusal.Blocked, lie.ActionRefusal);
            Assert.Equal(free ? string.Empty : "H1", ObservationKit.Ids(lie.RevealedByObstruction));
            Assert.Equal(free ? 52 : 60, Own(lie.State, "P1").Resources!.Tu);
            Assert.Equal(free ? null : "Obstruction", Bases(lie.State, Side.Player, "H1"));
            Assert.True(ObservationKit.Adopt(state, "P1", Posture.Kneeling).Accepted);
        }
    }

    /// <summary>
    /// Contact au repos après un changement de posture : corps couché de test dont les pieds arrivent exactement à la face haute de
    /// H1 (2 250 mm derrière la tête) : admis, H1 détecté au contact ; un demi-millimètre de plus : refusé. H1 neutre : rien.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 2400, "Contact")]
    [InlineData(Lean.Right, 2401, "Obstruction")]
    [InlineData(Lean.None, 2401, null)]
    public void AProneChange_MayTouchTheUpperBody(Lean lean, int depth, string? expected)
    {
        UnitProfile lanky = Blind(Infantry) with { Prone = new PostureShape(new UnitBody(600m, depth, 500m, -1050m), 350, 750) };
        BattleState state = Start(Open(12, 12), [Fighter("P1", Side.Player, 5, 7, Direction.S, profile: lanky), H1(Direction.E, lean)]);
        UnitActionResult lie = ObservationKit.Adopt(state, "P1", Posture.Prone);
        Assert.Equal(expected != "Obstruction", lie.Accepted);
        Assert.Equal(expected, Bases(lie.State, Side.Player, "H1"));
        Assert.Equal(expected == "Contact" ? "H1" : string.Empty, ObservationKit.Ids(lie.Touched));
    }

    // ------------------------------------------------------------------------------------------------
    // Contact au repos
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Contact au repos dès la création (M7-C07) : un voisin de 1 500 mm de large et de 100 mm de profondeur touche la face haute, les
    /// deux camps se connaissent ; à 1 499 mm, ou si l'unité est neutre ou penchée de l'autre côté, aucun contact. Huit poses
    /// droites. Le voisin mince écarte tout préfiltre calculé sur le volume neutre (600 + 600 + 1 500 + 100 &lt; 2 × 1 500).
    /// </summary>
    [Fact]
    public void ContactAtRest_IsJudgedOnTheUnion()
    {
        foreach (Direction facing in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            foreach (Lean side in Sides)
            {
                GridPosition cell = Beside(Corps.Toward(facing, side));
                foreach ((Lean lean, int width, bool contact) in new[]
                {
                    (side, 1500, true), (side, 1499, false), (Lean.None, 1500, false), (side == Lean.Left ? Lean.Right : Lean.Left, 1500, false),
                })
                {
                    BattleState state = Start(Open(11, 11), [P1(facing, lean), Block("H1", Side.Hostile, cell.Column, cell.Row, facing, width, 100, tu: 0)]);
                    string? expected = contact ? "Contact" : null;
                    Assert.Equal((expected, expected), (Bases(state, Side.Player, "H1"), Bases(state, Side.Hostile, "P1")));
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Ancrage avant décentré
    // ------------------------------------------------------------------------------------------------

    /// <summary>Profil sans vue, debout, de volume ancré <paramref name="forward"/> mm en avant du centre de la case, penché selon <paramref name="lean"/>.</summary>
    private static UnitProfile Anchored(int widthMm, int depthMm, int forward, LeanShape lean) =>
        Blind(Infantry) with { Standing = new PostureShape(new UnitBody(widthMm, depthMm, 1800m, forward), 1650, Lean: lean) };

    /// <summary>
    /// La partie haute suit l'ancrage du volume (« centrée sur l'axe », M10-C02). Case close de quatre murs (faces à 700 mm) ou de
    /// huit blocs (750 mm). Orientation droite, partie haute de 1 200 mm de profondeur : sa face est à f + 600, contact pour un
    /// ancrage f de 100 ou 150 mm. Diagonale, 200 mm de profondeur : sa pointe est à (f + 100 + 750)/√2, soit 699,3 mm pour
    /// f = 139 et 700,04 pour 140 ; 749,5 pour 210 et 750,2 pour 211. Un millimètre d'ancrage de plus : refusé, la partie basse
    /// restant libre. Ancrage vers l'avant et vers l'arrière, huit orientations, deux côtés.
    /// </summary>
    [Fact]
    public void TheUpperBody_FollowsTheAnchor_AgainstFixedObstacles()
    {
        var walled = new TacticalMapBuilder(11, 11, 1500m);
        foreach (Direction edge in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            walled.AddWall(At(5, 5), edge, WallType.Standard);
        }

        var boxed = new TacticalMapBuilder(11, 11, 1500m);
        foreach (Direction direction in Headings)
        {
            boxed.Block(Beside(direction));
        }

        LeanShape deep = StandingLean with { UpperDepthMm = 1200, UpperLateralMm = 350 };
        LeanShape shallow = StandingLean with { UpperDepthMm = 200 };
        foreach ((TacticalMap map, int straight, int diagonal) in new[] { (walled.Build(), 100, 139), (boxed.Build(), 150, 210) })
        {
            foreach (Direction facing in Headings)
            {
                foreach (Lean lean in Sides)
                {
                    int last = facing.IsDiagonal() ? diagonal : straight;
                    foreach (int forward in new[] { last, last + 1, -last, -last - 1 })
                    {
                        string context = $"{facing} {lean}, ancrage {forward}";
                        BattleUnitSetup leaner = P1(facing, lean, profile: Anchored(600, 600, forward, facing.IsDiagonal() ? shallow : deep));
                        List<Vec[]> parts = Corps.Parts(leaner);
                        bool free = Corps.FitsMap(map, parts);
                        Assert.True(Corps.FitsMap(map, [parts[0]]), $"{context} : la partie basse doit rester libre.");
                        Assert.Equal(Math.Abs(forward) == last, free);
                        BattleUnitSetup other = Fighter("H1", Side.Hostile, 9, 9, Direction.E, tu: 0);
                        AssertCreation(map, free ? null : BattleSetupErrorCode.FootprintOverlapsFixedObstacle, context, leaner, other);
                        AssertCreation(map, null, $"{context}, jumeau neutre", leaner with { Lean = Lean.None }, other);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Partie haute longue et étroite (60 × 600 mm, décalée de 50) sur un volume mince (100 × 402 mm) : ancrée à f, sa face est à
    /// f + 300 mm du centre de la case, au-delà de celle du volume (f + 201). Sans l'ancrage, sa portée ne serait que de 380 mm.
    /// </summary>
    private static UnitProfile Lance(int forward) => Anchored(100, 402, forward, new LeanShape(50, 60, 600, 1200, 50));

    /// <summary>
    /// Contact au repos en bout de portée : voisin de 2 000 mm de large, de 60 mm de profondeur, dont l'extrémité est à 500 mm du
    /// centre de l'unité. Ancrage de 200 mm : la partie haute seule la touche ; 199 mm, ou neutre : rien. Portées sans l'ancrage de
    /// la partie haute : 451 (volume) et 380 mm, plus 1 030 pour le voisin, donc moins que les 1 500 mm entre les cases.
    /// </summary>
    [Fact]
    public void ContactAtRest_CountsTheAnchorOfTheUpperBody()
    {
        foreach (Direction facing in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            foreach (Lean side in Sides)
            {
                foreach (int sign in new[] { 1, -1 })
                {
                    GridPosition cell = Beside(ExactOracles.Turn(facing, sign > 0 ? 0 : 4));
                    foreach ((Lean lean, int forward, bool contact) in new[] { (side, 200, true), (side, 199, false), (Lean.None, 200, false) })
                    {
                        BattleUnitSetup leaner = P1(facing, lean, profile: Lance(sign * forward));
                        BattleUnitSetup neighbour = Block("H1", Side.Hostile, cell.Column, cell.Row, ExactOracles.Turn(facing, 2), 2000, 60, tu: 0);
                        Assert.Equal(contact, Corps.Meet(Corps.Parts(leaner), Corps.Parts(neighbour)));
                        Assert.False(Corps.Meet([Corps.Parts(leaner)[0]], Corps.Parts(neighbour)));
                        BattleState state = Start(Open(11, 11), [leaner, neighbour]);
                        string? expected = contact ? "Contact" : null;
                        Assert.Equal((expected, expected), (Bases(state, Side.Player, "H1"), Bases(state, Side.Hostile, "P1")));
                    }
                }
            }
        }
    }

    /// <summary>
    /// Vue en bout de portée : observateur à six cases (9 000 mm), œil à la hauteur du dessus. Le coin haut le plus proche de la
    /// cible est à 8 500 mm devant lui et 20 mm de côté, soit 8 500,02 mm : vu à 8 501 mm de portée, non à 8 500 ; cible neutre ou
    /// ancrée au centre : non vue. Sans l'ancrage de la partie haute, la cible serait écartée à moins de 9 000 − 451 = 8 549 mm.
    /// </summary>
    [Fact]
    public void Sight_AtTheEndOfTheRange_CountsTheAnchorOfTheUpperBody()
    {
        TacticalMap map = Open(17, 17);
        var oracle = new LeanOracle(map);
        foreach (Direction facing in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
        {
            foreach (Lean side in Sides)
            {
                foreach (int sign in new[] { 1, -1 })
                {
                    Direction toward = ExactOracles.Turn(facing, sign > 0 ? 0 : 4);
                    GridPosition cell = Enumerable.Range(0, 6).Aggregate(At(8, 8), (from, _) => from.Step(toward));
                    foreach ((Lean lean, int forward, int range, bool seen) in new[]
                    {
                        (side, 200, 8501, true), (side, 200, 8500, false), (side, 0, 8501, false), (Lean.None, 200, 8501, false),
                    })
                    {
                        UnitProfile eyes = Infantry with { Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), 1800), ViewRangeMm = range };
                        BattleUnitSetup observer = Fighter("P1", Side.Player, cell.Column, cell.Row, ExactOracles.Turn(toward, 4), profile: eyes);
                        BattleUnitSetup target = Leaner("H1", Side.Hostile, 8, 8, facing, lean, profile: Lance(sign * forward));
                        Assert.Equal(seen, oracle.Sees(LeanedUnit.From(observer), LeanedUnit.From(target)));
                        Assert.Equal(seen ? "Sight" : null, Bases(Start(map, [observer, target]), Side.Player, "H1"));
                    }
                }
            }
        }
    }

    /// <summary>
    /// Occupation en bout de portée : H1, caché, face au nord-est, penché à droite, ancré à 430 mm ; la pointe de sa partie haute
    /// (600 × 200 mm) est à (430 + 850)/√2 = 905 mm à l'est de son centre, celle de son volume à 834. P1, large de 1 200 mm et
    /// profond de 100, monte la colonne voisine : son flanc est à 900 mm, il est arrêté par la seule partie haute. Ancrage nul
    /// (601 mm) ou neutre : il passe sans rien rencontrer. Sans l'ancrage, les portées (850 + 650) seraient tout juste tangentes.
    /// Quatre rotations de la scène ; même volume obtenu par la face et le côté opposés, ancrage vers l'arrière.
    /// </summary>
    [Fact]
    public void Occupation_CountsTheAnchorOfTheUpperBody()
    {
        LeanShape shallow = StandingLean with { UpperDepthMm = 200 };
        for (int turn = 0; turn < 8; turn += 2)
        {
            Direction walking = ExactOracles.Turn(Direction.N, turn);
            GridPosition arrival = Beside(ExactOracles.Turn(Direction.E, turn));
            GridPosition start = arrival.Step(ExactOracles.Turn(Direction.S, turn));
            foreach ((int about, Lean side, int sign) in new[] { (0, Lean.Right, 1), (4, Lean.Left, -1) })
            {
                foreach ((Lean lean, int forward, bool blocked) in new[] { (side, 430, true), (side, 0, false), (Lean.None, 430, false) })
                {
                    BattleUnitSetup walker = Block("P1", Side.Player, start.Column, start.Row, walking, 1200, 100);
                    BattleUnitSetup hidden = H1(ExactOracles.Turn(Direction.NE, turn + about), lean, Anchored(600, 900, sign * forward, shallow));
                    List<Vec[]> still = Corps.Parts(hidden);
                    (int dx, int dy) = walking.Offset();
                    var displacement = new Vec(1500 * dx, 1500 * dy);
                    Assert.Equal((blocked, blocked), Corps.Sweep(Corps.Parts(walker)[0], displacement, still));
                    Assert.Equal((false, false), Corps.Sweep(Corps.Parts(walker)[0], displacement, [still[0]]));

                    WalkStepReport step = Assert.Single(HiddenKit.Order(Start(Open(11, 11), [walker, hidden]), "P1", arrival).Steps);
                    Assert.Equal(!blocked, step.Outcome.Accepted);
                    Assert.Equal(blocked ? ["H1@FirstTranslation"] : [], HiddenKit.Blocked(step));
                    Assert.Empty(step.Encountered);
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Portion de la rencontre
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Les deux parties d'une unité cachée rencontrées à deux portions d'un même pas : la portion publiée est la première
    /// (M6-C13). P1 (900 × 1 200 mm), face au nord, fait un pas vers l'est : ses coins passent à 750 mm du centre pendant la
    /// rotation, puis son flanc sud longe la ligne à 450 mm. H1, face au nord, a une partie dont la face est à 750 mm au sud,
    /// touchée à un seul angle, et l'autre dont la face est à 450 mm, plus à l'est, touchée dans la translation. Partie haute
    /// première : H1 au sud-est, penché à gauche ; partie basse première : H1 au sud, penché à droite. Volumes de test, portions
    /// de chaque partie données par l'oracle ; quatre rotations de la scène.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AnEncounter_IsPublishedAtTheFirstPortion_OfEitherPart(bool upperFirst)
    {
        UnitProfile profile = upperFirst
            ? Anchored(600, 2100, 0, new LeanShape(1000, 1500, 1500, 1200, 1000))
            : Anchored(1400, 1500, 0, new LeanShape(1250, 1200, 2100, 1200, 1250));
        for (int turn = 0; turn < 8; turn += 2)
        {
            Direction facing = ExactOracles.Turn(Direction.N, turn);
            Direction walking = ExactOracles.Turn(Direction.E, turn);
            GridPosition arrival = Beside(walking);
            GridPosition cell = (upperFirst ? arrival : At(5, 5)).Step(ExactOracles.Turn(Direction.S, turn));
            BattleUnitSetup walker = Block("P1", Side.Player, 5, 5, facing, 900, 1200);
            BattleUnitSetup hidden = Leaner("H1", Side.Hostile, cell.Column, cell.Row, facing, upperFirst ? Lean.Left : Lean.Right, profile: profile);

            // Oracle : portion de chaque partie, sans aucun chevauchement (rien n'est plus près du pivot que le rayon des coins).
            var center = new Vec(5 * 1500, 5 * 1500);
            var rotation = new OracleRotation(center, 450, 600, facing, 1, 2);
            (int dx, int dy) = walking.Offset();
            Vec[] turned = Corps.Parts(walker with { Orientation = walking })[0];
            StepPortion[] portions = Corps.Parts(hidden).Select(part =>
            {
                Assert.True(ExactOracles.DistanceSquaredFromOrigin([.. part.Select(vertex => vertex - center)]).CompareTo(rotation.RadiusSquared) >= 0);
                (bool overlaps, bool meets) = Corps.Sweep(turned, new Vec(1500 * dx, 1500 * dy), [part]);
                Assert.False(overlaps);
                bool rotating = ExactOracles.SweepMeetsClosed(rotation, part);
                Assert.True(rotating || meets);
                return rotating ? StepPortion.Rotation : StepPortion.FirstTranslation;
            }).ToArray();
            Assert.Equal(
                upperFirst ? [StepPortion.FirstTranslation, StepPortion.Rotation] : [StepPortion.Rotation, StepPortion.FirstTranslation], portions);

            BattleState state = Start(Open(11, 11), [walker, hidden]);
            Assert.Null(Bases(state, Side.Player, "H1"));
            WalkStepReport step = Assert.Single(HiddenKit.Order(state, "P1", arrival).Steps);
            Assert.True(step.Outcome.Accepted);
            Assert.Equal([$"H1@{portions.Min()}"], HiddenKit.Met(step));
        }
    }
}
