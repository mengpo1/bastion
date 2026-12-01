using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Parité de la validation contre la carte avec <see cref="MovementModel.CreateState"/> (mandat §3.1 et §9, critère
/// C7 ; A-3, CT-12) sur les configurations de MEC-0003 T12, T13, T14, T19 et T24 à T28, et leurs variantes non debout.
/// Pour chaque configuration, chaque emprise, chaque case de la carte et de sa couronne extérieure et chacune des huit
/// orientations, la bataille refuse l'unité si et seulement si <c>CreateState</c> la refuse, avec le code qui
/// correspond à la cause : case hors de la carte, case infranchissable, ou emprise sur un obstacle fixe. Les postures
/// agenouillée et couchée et les quatre états sont essayés : aucun ne change le contrôle contre la carte (INV-4).
/// </summary>
public class BattleMapParityTests
{
    private sealed record Configuration(string Name, Func<TacticalMapBuilder> Map, UnitBody[] Bodies);

    private static TacticalMapBuilder Map(int columns, int rows) => new(columns, rows, 1500m);

    private static TacticalMapBuilder Corridor()
    {
        TacticalMapBuilder map = Map(3, 3);
        for (int row = 0; row < 3; row++)
        {
            map.AddWall(At(1, row), Direction.W, WallType.Standard).AddWall(At(1, row), Direction.E, WallType.Standard);
        }

        return map;
    }

    /// <summary>Configurations de MEC-0003 (registre, L609–L625), avec l'emprise couchée de la scène en variante.</summary>
    private static readonly Configuration[] Configurations =
    [
        new("T12", Corridor, [new UnitBody(1400m, 600m, 1800m), new UnitBody(1402m, 600m, 1800m), Prone]),
        new("T13", () => Map(5, 6).Block(At(3, 1)), [new UnitBody(1600m, 1600m, 1800m), Prone]),
        new("T14", Corridor, [new UnitBody(1300m, 1300m, 1800m), Prone]),
        new("T19", () => Map(5, 5).Block(At(3, 2)), [new UnitBody(1600m, 1600m, 1800m), Prone]),
        new("T24", () => Map(3, 3).AddWall(At(1, 1), Direction.E, WallType.Standard), [Standing, Prone]),
        new("T25", () => Map(3, 3).AddWall(At(1, 1), Direction.N, WallType.Standard), [new UnitBody(1400m, 200m, 1800m), Prone]),
        new("T26", () => Map(3, 3).AddWall(At(1, 1), Direction.E, WallType.Standard), [new UnitBody(200m, 1400m, 1800m), Prone]),
        new("T27", () => Map(3, 3), [Standing, Prone]),
        new("T28", Corridor, [new UnitBody(1400m, 200m, 1800m), Prone]),
    ];

    /// <summary>Verdict de MEC-0003 : code attendu de la bataille, ou <c>null</c> si <c>CreateState</c> admet l'état.</summary>
    private static BattleSetupErrorCode? MovementVerdict(MovementModel model, GridPosition cell, Direction orientation)
    {
        try
        {
            model.CreateState(cell, orientation, 0, 0);
            return null;
        }
        catch (ArgumentException)
        {
            return !model.Map.Contains(cell) ? BattleSetupErrorCode.PositionOutsideMap
                : model.Map.IsBlocked(cell) ? BattleSetupErrorCode.PositionOnImpassableCell
                : BattleSetupErrorCode.FootprintOverlapsFixedObstacle;
        }
    }

    private static string Name(GridPosition cell, Direction orientation) => $"u{cell.Column}_{cell.Row}_{orientation}";

    [Fact]
    public void A3_CT12_MapValidationMatchesMovementModelCreateState_OnMec0003ConfigurationsAndNonStandingVariants()
    {
        int compared = 0;
        int refusedByMovement = 0;
        var failures = new List<string>();
        foreach (Configuration configuration in Configurations)
        {
            TacticalMap map = configuration.Map().Build();
            foreach (UnitBody body in configuration.Bodies)
            {
                var model = new MovementModel(map, MovementRules.Initial, body);
                var cells = new List<GridPosition>();
                for (int column = -1; column <= map.Columns; column++)
                {
                    for (int row = -1; row <= map.Rows; row++)
                    {
                        cells.Add(At(column, row));
                    }
                }

                var expected = new Dictionary<string, BattleSetupErrorCode?>();
                foreach (GridPosition cell in cells)
                {
                    foreach (Direction orientation in Enum.GetValues<Direction>())
                    {
                        expected[Name(cell, orientation)] = MovementVerdict(model, cell, orientation);
                    }
                }

                refusedByMovement += expected.Values.Count(code => code is not null);

                // Corps (morts ou inconscients, agenouillés ou couchés) : toutes les poses dans un même scénario, car les
                // corps ne sont pas comparés entre eux ; chaque unité doit recevoir exactement le verdict de MEC-0003.
                foreach ((UnitCondition condition, Posture posture) in new[] { (UnitCondition.Dead, Posture.Prone), (UnitCondition.Unconscious, Posture.Kneeling) })
                {
                    BattleUnitSetup[] bodies = expected.Keys
                        .Select(name => name.Split('_'))
                        .Select(parts => new BattleUnitSetup(
                            Id(string.Join('_', parts)),
                            Side.Hostile,
                            condition,
                            posture,
                            At(int.Parse(parts[0][1..], System.Globalization.CultureInfo.InvariantCulture), int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)),
                            Enum.Parse<Direction>(parts[2]),
                            body,
                            Profile(0, 0)))
                        .ToArray();
                    BattleCreation creation = BattleRules.Create(Scenario(map, bodies));
                    var actual = creation.Errors.ToDictionary(error => error.Units.Single().Value, error => (BattleSetupErrorCode?)error.Code);
                    foreach ((string name, BattleSetupErrorCode? code) in expected)
                    {
                        compared++;
                        BattleSetupErrorCode? battle = actual.TryGetValue(name, out BattleSetupErrorCode? found) ? found : null;
                        if (battle != code)
                        {
                            failures.Add($"{configuration.Name}, {body.WidthMm}×{body.DepthMm}, {condition} {posture}, {name} : MEC-0003 {code?.ToString() ?? "admis"}, bataille {battle?.ToString() ?? "admis"}");
                        }
                    }

                    Assert.Equal(creation.Errors.Count == 0, creation.State is not null);
                }

                // Conscientes, debout apte et couchée inapte : une unité par scénario, cases de la carte seulement.
                foreach ((UnitCondition condition, Posture posture) in new[] { (UnitCondition.ConsciousFit, Posture.Standing), (UnitCondition.ConsciousUnfit, Posture.Prone) })
                {
                    foreach (GridPosition cell in cells.Where(map.Contains))
                    {
                        foreach (Direction orientation in Enum.GetValues<Direction>())
                        {
                            compared++;
                            BattleCreation creation = BattleRules.Create(Scenario(
                                map,
                                [new BattleUnitSetup(Id("U"), Side.Player, condition, posture, cell, orientation, body, Profile(0, 0))]));
                            BattleSetupErrorCode? battle = creation.Errors.Count == 0 ? null : creation.Errors.Single().Code;
                            BattleSetupErrorCode? code = expected[Name(cell, orientation)];
                            if (battle != code || (creation.State is null) != (code is not null))
                            {
                                failures.Add($"{configuration.Name}, {body.WidthMm}×{body.DepthMm}, {condition} {posture}, {Name(cell, orientation)} : MEC-0003 {code?.ToString() ?? "admis"}, bataille {Describe(creation.Errors)}");
                            }
                        }
                    }
                }
            }
        }

        Assert.True(failures.Count == 0, $"{failures.Count} écart(s) de parité : " + string.Join(" | ", failures.Take(8)));
        Assert.True(compared > 5_000 && refusedByMovement > 0, $"{compared} comparaisons, {refusedByMovement} refus de MEC-0003");
    }

    /// <summary>
    /// Points d'ancrage tirés des énoncés de MEC-0003, attendus sans passer par <c>CreateState</c>, pour que la parité
    /// ne soit pas vide de sens : T12 (1 400 mm entre deux murs à ± 700 mm : contact admis ; contre-épreuve à 1 402 mm
    /// refusée), T13 (1 600 × 1 600 en (2,4) orientée N admise ; en (2,2) orientée N, chevauche la case (3,1) ; orientée
    /// NW, ne la chevauche pas), T14 (1 300 × 1 300 orientée N admise dans le couloir ; orientée NE, ≈ 919 mm &gt; 700,
    /// refusée), T19 (position initiale en chevauchement refusée), T24 à T28 (positions initiales admises, y compris
    /// T25 et T26 orientées NE, ≈ 565,69 mm &lt; 700), chacune aussi en posture couchée.
    /// </summary>
    [Theory]
    [InlineData("T12", 1400, 600, 1, 1, Direction.N, true)]
    [InlineData("T12", 1402, 600, 1, 1, Direction.N, false)]
    [InlineData("T13", 1600, 1600, 2, 4, Direction.N, true)]
    [InlineData("T13", 1600, 1600, 2, 2, Direction.N, false)]
    [InlineData("T13", 1600, 1600, 2, 2, Direction.NW, true)]
    [InlineData("T14", 1300, 1300, 1, 1, Direction.N, true)]
    [InlineData("T14", 1300, 1300, 1, 1, Direction.NE, false)]
    [InlineData("T19", 1600, 1600, 2, 2, Direction.N, false)]
    [InlineData("T24", 600, 600, 1, 1, Direction.N, true)]
    [InlineData("T25", 1400, 200, 1, 1, Direction.N, true)]
    [InlineData("T25", 1400, 200, 1, 1, Direction.NE, true)]
    [InlineData("T26", 200, 1400, 1, 1, Direction.NE, true)]
    [InlineData("T27", 600, 600, 1, 1, Direction.N, true)]
    [InlineData("T28", 1400, 200, 1, 1, Direction.N, true)]
    public void Mec0003Anchors_AreReproducedByTheBattleValidation(string configuration, int width, int depth, int column, int row, Direction orientation, bool admitted)
    {
        TacticalMap map = Configurations.Single(c => c.Name == configuration).Map().Build();
        var body = new UnitBody(width, depth, 1800m);
        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            BattleCreation creation = BattleRules.Create(Scenario(
                map,
                [new BattleUnitSetup(Id("U"), Side.Player, UnitCondition.ConsciousFit, posture, At(column, row), orientation, body, Profile(60, 100))]));
            if (admitted)
            {
                Assert.True(creation.Errors.Count == 0, $"{configuration} {posture} : {Describe(creation.Errors)}");
            }
            else
            {
                Assert.Null(creation.State);
                Assert.Equal([(BattleSetupErrorCode.FootprintOverlapsFixedObstacle, "U")], Signature(creation.Errors));
            }
        }
    }
}
