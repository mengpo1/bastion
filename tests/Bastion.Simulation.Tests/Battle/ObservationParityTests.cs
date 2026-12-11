using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.ObservationKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Comparaison systématique du moteur et de l'oracle d'observation (LOT-1T, contrat §5) : pour chaque état atteint, les
/// sources « vue » et « contact » des vues des trois camps doivent être celles que l'oracle déduit de l'état physique
/// (<see cref="ObservationKit.Differences"/>) ; pour chaque pas de marche, celles de la vue du Joueur. Deux familles : le
/// scénario jouable sous une suite de commandes, et des batailles tirées au hasard avec des graines fixes (déterministes).
/// </summary>
/// <remarks>
/// Le générateur produit des cas fréquents en arithmétique exacte : obstacles de hauteurs égales à des hauteurs d'yeux
/// (lignes exactement au ras du dessus), cibles exactement sur les limites du champ (réseau des cases), murs bout à bout
/// (jonctions), unités longues bord à bord (contact sans chevauchement), corps partageant la case d'une unité. Il ne
/// produit que des scénarios valides au sens du contrat (aucun volume dans un obstacle, aucun chevauchement d'unités
/// conscientes) : toute création doit réussir.
/// </remarks>
public class ObservationParityTests(ITestOutputHelper output)
{
    private static readonly int[] Heights = [500, 900, 1000, 1300, 1650, 1800, 3000];
    private static readonly int[] StandingEyes = [900, 1650, 1800];
    private static readonly int[] KneelingEyes = [600, 1050, 1200];
    private static readonly int[] ProneEyes = [250, 350, 500];
    private static readonly int[] Fields = [90, 180, 270, 360];
    private static readonly int[] Ranges = [0, 1500, 3000, 6000, 18000];
    private static readonly UnitBody LongBody = new(1500m, 600m, 1800m);
    private static readonly UnitBody LyingBody = new(1200m, 600m, 500m);

    /// <summary>
    /// Le scénario jouable sous une suite de commandes qui touche chaque moment de réévaluation (création, pas acceptés,
    /// marche interrompue, rotations, changements de posture, fin de phase) : moteur et oracle concordent pour les trois
    /// camps après chaque commande, et pour le Joueur après chaque pas.
    /// </summary>
    [Fact]
    public void Scenario_EngineMatchesOracle_AfterEveryCommandAndStep()
    {
        BattleScenario scenario = ObservationScenario.Build();
        var oracle = new ObservationOracle(scenario.Map);
        BattleCreation creation = BattleRules.Create(scenario);
        Assert.True(creation.Succeeded, BattleTestData.Describe(creation.Errors));
        var differences = new List<string>(Differences(oracle, creation.State!, "création"));
        BattleState state = BattleRules.Begin(creation.State!).State;

        (string Label, Func<BattleState, object> Command)[] commands =
        [
            ("P3 vers l'est", s => Turn(s, "P3", Direction.E)),
            ("P3 vers le sud-est", s => Turn(s, "P3", Direction.SE)),
            ("P3 vers le nord", s => Turn(s, "P3", Direction.N)),
            ("P4 debout", s => Adopt(s, "P4", Posture.Standing)),
            ("P4 couché", s => Adopt(s, "P4", Posture.Prone)),
            ("P4 agenouillé", s => Adopt(s, "P4", Posture.Kneeling)),
            ("P2 vers (3,10)", s => Walk(s, "P2", At(3, 10))),
            ("P2 vers le nord-est", s => Turn(s, "P2", Direction.NE)),
            ("P1 vers (11,1)", s => Walk(s, "P1", At(11, 1))),
            ("P1 vers le nord", s => Turn(s, "P1", Direction.N)),
            ("P1 reprend", s => Walk(s, "P1", At(11, 1))),
            ("P1 termine", s => Walk(s, "P1", At(11, 1))),
            ("P1 vers le sud", s => Turn(s, "P1", Direction.S)),
            ("P3 vers (12,7)", s => Walk(s, "P3", At(12, 7))),
            ("P3 agenouillé", s => Adopt(s, "P3", Posture.Kneeling)),
            ("P2 couché", s => Adopt(s, "P2", Posture.Prone)),
        ];
        foreach ((string label, Func<BattleState, object> command) in commands)
        {
            object result = command(state);
            BattleState before = state;
            state = result switch
            {
                UnitActionResult action => action.State,
                WalkResult walk => walk.State,
                _ => throw new InvalidOperationException(label),
            };
            if (result is WalkResult walked)
            {
                foreach (WalkStepReport step in walked.Steps)
                {
                    differences.AddRange(StepDifferences(oracle, before, step, label));
                }
            }

            differences.AddRange(Differences(oracle, state, label));
        }

        differences.AddRange(Differences(oracle, BattleRules.EndPlayerPhase(state).State, "fin de phase"));
        Assert.True(differences.Count == 0, string.Join("\n", differences));
    }

    /// <summary>
    /// 400 batailles tirées au hasard (graines 0 à 399) : à la création, moteur et oracle concordent pour les trois camps.
    /// </summary>
    [Fact]
    public void RandomBattles_AtCreation_EngineMatchesOracle()
    {
        var differences = new List<string>();
        int units = 0;
        for (int seed = 0; seed < 400; seed++)
        {
            BattleScenario scenario = RandomBattle(new Random(seed));
            BattleCreation creation = BattleRules.Create(scenario);
            Assert.True(creation.Succeeded, $"graine {seed} : {BattleTestData.Describe(creation.Errors)}");
            units += scenario.Units.Count;
            differences.AddRange(Differences(new ObservationOracle(scenario.Map), creation.State!, $"graine {seed}"));
        }

        output.WriteLine($"400 batailles, {units} unités, {differences.Count} écarts.");
        Assert.True(differences.Count == 0, string.Join("\n", differences.Take(40)));
    }

    /// <summary>
    /// 150 batailles tirées au hasard (graines 1 000 à 1 149), chacune sous trois commandes du Joueur tirées au hasard
    /// (rotation, changement de posture ou marche vers une case de la zone) : moteur et oracle concordent après chaque
    /// commande pour les trois camps, et après chaque pas pour le Joueur.
    /// </summary>
    [Fact]
    public void RandomBattles_UnderRandomCommands_EngineMatchesOracle()
    {
        var differences = new List<string>();
        int commands = 0;
        int steps = 0;
        for (int seed = 1000; seed < 1150; seed++)
        {
            var random = new Random(seed);
            BattleScenario scenario = RandomBattle(random);
            var oracle = new ObservationOracle(scenario.Map);
            BattleState state = Start(scenario);
            differences.AddRange(Differences(oracle, state, $"graine {seed}, début"));
            for (int index = 0; index < 3; index++)
            {
                KnownUnit[] mine = state.ViewOf(Side.Player).Units.Where(unit => unit.Side == Side.Player).ToArray();
                KnownUnit actor = mine[random.Next(mine.Length)];
                string context = $"graine {seed}, commande {index} ({actor.Id})";
                BattleState before = state;
                switch (random.Next(3))
                {
                    case 0:
                        state = Turn(state, actor.Id.Value, (Direction)random.Next(8)).State;
                        break;
                    case 1:
                        state = Adopt(state, actor.Id.Value, (Posture)random.Next(3)).State;
                        break;
                    default:
                        ReachableZone zone = BattleRules.ComputeReachableZone(state, actor.Id);
                        if (zone.Cells.Count == 0)
                        {
                            continue;
                        }

                        WalkResult walk = Walk(state, actor.Id.Value, zone.Cells[random.Next(zone.Cells.Count)]);
                        foreach (WalkStepReport step in walk.Steps)
                        {
                            differences.AddRange(StepDifferences(oracle, before, step, context));
                            steps++;
                        }

                        state = walk.State;
                        break;
                }

                commands++;
                differences.AddRange(Differences(oracle, state, context));
            }
        }

        output.WriteLine($"150 batailles, {commands} commandes, {steps} pas, {differences.Count} écarts.");
        Assert.True(differences.Count == 0, string.Join("\n", differences.Take(40)));
    }

    /// <summary>
    /// Bataille aléatoire valide : carte de 5 à 8 colonnes et de 4 à 6 lignes ; blocs de hauteurs variées ; murs standard ;
    /// de deux à six unités (au moins un soldat du Joueur et un Hostile) : conscientes à profil aléatoire (posture,
    /// orientation, yeux, champ, portée), longues sans profil (1 500 × 600, face au nord, jamais contre un mur ni au bord),
    /// ou corps (morts ou inconscients, couchés, avec ou sans profil) qui peuvent partager une case.
    /// </summary>
    internal static BattleScenario RandomBattle(Random random)
    {
        int columns = random.Next(5, 9);
        int rows = random.Next(4, 7);
        var builder = new TacticalMapBuilder(columns, rows, 1500m);
        var blocked = new HashSet<GridPosition>();
        for (int count = random.Next(0, columns * rows / 5 + 1); count > 0; count--)
        {
            // Un bloc sur deux reçoit un voisin (est, sud ou sud-est) : faces communes et coins communs (jonctions).
            var cell = new GridPosition(random.Next(columns), random.Next(rows));
            GridPosition neighbour = cell.Step(random.Next(3) switch { 0 => Direction.E, 1 => Direction.S, _ => Direction.SE });
            foreach (GridPosition block in random.Next(2) == 0 && neighbour.Column < columns && neighbour.Row < rows ? [cell, neighbour] : new[] { cell })
            {
                builder.Block(block, Heights[random.Next(Heights.Length)]);
                blocked.Add(block);
            }
        }

        var eastWalls = new HashSet<GridPosition>();
        for (int count = random.Next(0, 8); count > 0; count--)
        {
            // Murs isolés ou par paires bout à bout (jonction le long de leurs extrémités).
            int length = random.Next(2) == 0 ? 2 : 1;
            if (random.Next(2) == 0)
            {
                var cell = new GridPosition(random.Next(columns - 1), random.Next(rows - length + 1));
                for (int part = 0; part < length; part++)
                {
                    var piece = new GridPosition(cell.Column, cell.Row + part);
                    builder.AddWall(piece, Direction.E, WallType.Standard);
                    eastWalls.Add(piece);
                }
            }
            else
            {
                var cell = new GridPosition(random.Next(columns - length + 1), random.Next(rows - 1));
                for (int part = 0; part < length; part++)
                {
                    builder.AddWall(new GridPosition(cell.Column + part, cell.Row), Direction.S, WallType.Standard);
                }
            }
        }

        var units = new List<BattleUnitSetup>();
        var occupied = new HashSet<GridPosition>();
        int total = random.Next(2, 7);
        for (int index = 0; index < total; index++)
        {
            Side side = index switch { 0 => Side.Player, 1 => Side.Hostile, _ => (Side)random.Next(3) };
            string id = $"{side.ToString()[0]}{index}";
            for (int attempt = 0; attempt < 100; attempt++)
            {
                var cell = new GridPosition(random.Next(columns), random.Next(rows));
                if (blocked.Contains(cell))
                {
                    continue;
                }

                int kind = random.Next(20);
                var orientation = (Direction)random.Next(8);
                if (kind < 3 && index > 0)
                {
                    UnitCondition condition = random.Next(2) == 0 ? UnitCondition.Dead : UnitCondition.Unconscious;
                    UnitProfile? profile = random.Next(2) == 0 ? RandomProfile(random) : null;
                    units.Add(Member(id, side, cell.Column, cell.Row, orientation, profile, Posture.Prone, condition, Resources(0, 0), LyingBody));
                    break;
                }

                if (occupied.Contains(cell))
                {
                    continue;
                }

                if (kind < 7)
                {
                    if (cell.Column < 1 || cell.Column > columns - 2 || eastWalls.Contains(cell)
                        || eastWalls.Contains(new GridPosition(cell.Column - 1, cell.Row)))
                    {
                        continue;
                    }

                    units.Add(Member(id, side, cell.Column, cell.Row, Direction.N, null, Posture.Standing, UnitCondition.ConsciousFit, body: LongBody));
                }
                else
                {
                    UnitCondition condition = random.Next(8) == 0 ? UnitCondition.ConsciousUnfit : UnitCondition.ConsciousFit;
                    units.Add(Member(id, side, cell.Column, cell.Row, orientation, RandomProfile(random), (Posture)random.Next(3), condition));
                }

                occupied.Add(cell);
                break;
            }
        }

        return NewScenario(builder.Build(), units);
    }

    private static UnitProfile RandomProfile(Random random) =>
        Custom(
            standingEye: StandingEyes[random.Next(StandingEyes.Length)],
            fieldDegrees: Fields[random.Next(Fields.Length)],
            rangeMm: Ranges[random.Next(Ranges.Length)],
            kneelingEye: KneelingEyes[random.Next(KneelingEyes.Length)],
            proneEye: ProneEyes[random.Next(ProneEyes.Length)]);
}
