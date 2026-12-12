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
/// Le mandat LOT-1T v1.1 ajoute à chacune des positions d'observation hors du centre (§4 : soldats couchés du scénario,
/// profils aléatoires à yeux décalés), la rotation directe vers une case (§5) et les positions d'observation rendues au
/// client.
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
    private static readonly UnitBody LyingBody = new(600m, 1800m, 500m, -750m);

    /// <summary>
    /// Positions d'observation (vers la face ; vers la droite), comptées depuis le centre du volume, tirées pour les familles
    /// « yeux décalés » (M7-C01 complétée, M7-C02 modifiée), de signes variés et jusqu'au bord de l'emprise : 2|f| &lt; 600
    /// et 2|l| &lt; 600 debout et agenouillé ; 2|f| &lt; 1 800 et 2|l| &lt; 600 couché (la position du fantassin, 750 ; 0,
    /// comprise : l'œil au centre de la case de référence du couché ancré par la tête).
    /// </summary>
    private static readonly (int Forward, int Lateral)[] UprightEyeOffsets = [(0, 0), (299, 0), (-299, 0), (150, -200), (-100, 299)];
    private static readonly (int Forward, int Lateral)[] ProneEyeOffsets = [(750, 0), (899, 0), (-899, 0), (300, 299), (-450, -150), (0, -299)];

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
    /// Le scénario jouable avec des soldats couchés, ancrés par la tête (décision du propriétaire du 12 décembre 2026) :
    /// l'œil est au centre de la case de référence, 750 mm devant le centre du volume (section 6 de MEC-0007). Ils pivotent
    /// par la rotation directe vers des cases (mandat LOT-1T v1.1, §§ 4 et 5) : moteur et oracle concordent pour les trois
    /// camps après chaque commande et pour le Joueur après chaque pas ; la position d'observation de chaque unité de chaque
    /// vue est l'œil de l'oracle, ou absente pour une unité d'un autre camp
    /// (<see cref="ObservationKit.ObservationPointDifferences"/>). Le parcours est discriminant : dès que P2 est couché, et
    /// dans tous les états suivants, l'oracle aux yeux ramenés au centre du volume (décalages de l'œil nuls) prévoit
    /// d'autres vues. P2, couché en (3,10), a H2 (debout en (15,10), face ouest du volume en x = 22 200) plein est. De la
    /// tête, en (4 500 ; 15 000 ; 350), le coin du dessus (22 200 ; 14 700 ou 15 300 ; 1 800) est à
    /// √(17 700² + 300² + 1 450²) ≈ 17 762 mm ≤ 18 000, dans le champ face à l'est, au nord-est ou au sud-est (à moins de
    /// 45° de l'axe) : H2 est vu. Du centre du volume, 750 mm en arrière, chaque point visé de H2 est à plus de 18 000 mm
    /// (dx ≥ 22 200 − 4 500 + 375√2 ≈ 18 230). P2 reste couché jusqu'au bout, face au nord-est, au sud-est puis à l'est.
    /// P1 marche jusqu'en (4,1) au lieu de (11,1) (en (8,1), au pied de la ferme, le corps couché de 1 800 mm ne peut pivoter
    /// ni vers le nord-ouest, ni vers le nord, ni vers le nord-est : l'arrière du corps balaierait la ferme), et ses
    /// rotations visent les cases voisines de (4,1) dans les mêmes directions qu'avant depuis (8,1).
    /// </summary>
    [Fact]
    public void Scenario_ProneSoldiersRotatingTowardCells_EngineMatchesOracle()
    {
        BattleScenario scenario = ObservationScenario.Build();
        var oracle = new ObservationOracle(scenario.Map);
        BattleState state = Start(scenario);
        var differences = new List<string>(ObservationPointDifferences(oracle, state, "début"));
        var sensitive = new List<string>();

        (string Label, Func<BattleState, object> Command)[] commands =
        [
            ("P2 vers (3,10)", s => Walk(s, "P2", At(3, 10))),
            ("P2 couché", s => Adopt(s, "P2", Posture.Prone)),
            ("P2 vers (5,8)", s => Toward(s, "P2", At(5, 8))),
            ("P2 vers (5,12)", s => Toward(s, "P2", At(5, 12))),
            ("P2 vers (15,10)", s => Toward(s, "P2", At(15, 10))),
            ("P3 couché", s => Adopt(s, "P3", Posture.Prone)),
            ("P3 vers (12,7)", s => Toward(s, "P3", At(12, 7))),
            ("P3 vers (1,0)", s => Toward(s, "P3", At(1, 0))),
            ("P4 couché", s => Adopt(s, "P4", Posture.Prone)),
            ("P4 vers (1,0)", s => Toward(s, "P4", At(1, 0))),
            ("P4 vers (5,11)", s => Toward(s, "P4", At(5, 11))),
            ("P1 vers (4,1)", s => Walk(s, "P1", At(4, 1))),
            ("P1 couché", s => Adopt(s, "P1", Posture.Prone)),
            ("P1 vers (5,2)", s => Toward(s, "P1", At(5, 2))),
            ("P1 vers (5,0)", s => Toward(s, "P1", At(5, 0))),
            ("P1 vers (15,3)", s => Toward(s, "P1", At(15, 3))),
            ("P1 vers (4,0)", s => Toward(s, "P1", At(4, 0))),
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
            differences.AddRange(ObservationPointDifferences(oracle, state, label));
            if (EyeSensitive(oracle, state))
            {
                sensitive.Add(label);
            }
        }

        differences.AddRange(Differences(oracle, BattleRules.EndPlayerPhase(state).State, "fin de phase"));
        output.WriteLine($"{commands.Length} commandes, {differences.Count} écarts ; états sensibles à la position de l'œil : {string.Join(" ; ", sensitive)}.");
        Assert.True(differences.Count == 0, string.Join("\n", differences));
        Assert.Equal(commands.Skip(1).Select(command => command.Label), sensitive);
    }

    /// <summary>
    /// 400 batailles tirées au hasard avec des positions d'observation décalées (graines 2 000 à 2 399) : à la création,
    /// moteur et oracle concordent pour les trois camps, et la position d'observation de chaque unité de chaque vue est
    /// l'œil de l'oracle, ou absente (non-fuite). Le jeu est discriminant : dans 39 batailles (30 au moins exigées),
    /// l'oracle aux yeux ramenés au centre prévoit d'autres vues, si bien qu'un moteur qui laisserait l'œil au centre y
    /// divergerait de l'oracle.
    /// </summary>
    [Fact]
    public void RandomBattles_WithOffsetEyes_AtCreation_EngineMatchesOracle()
    {
        var differences = new List<string>();
        int units = 0;
        int sensitive = 0;
        for (int seed = 2000; seed < 2400; seed++)
        {
            BattleScenario scenario = RandomBattle(new Random(seed), offsetEyes: true);
            BattleCreation creation = BattleRules.Create(scenario);
            Assert.True(creation.Succeeded, $"graine {seed} : {BattleTestData.Describe(creation.Errors)}");
            units += scenario.Units.Count;
            var oracle = new ObservationOracle(scenario.Map);
            differences.AddRange(Differences(oracle, creation.State!, $"graine {seed}"));
            differences.AddRange(ObservationPointDifferences(oracle, creation.State!, $"graine {seed}"));
            sensitive += EyeSensitive(oracle, creation.State!) ? 1 : 0;
        }

        output.WriteLine($"400 batailles, {units} unités, {sensitive} sensibles à la position de l'œil, {differences.Count} écarts.");
        Assert.True(differences.Count == 0, string.Join("\n", differences.Take(40)));
        Assert.True(sensitive >= 30, $"Jeu peu discriminant : {sensitive} batailles sensibles à la position de l'œil.");
    }

    /// <summary>
    /// 150 batailles tirées au hasard avec des positions d'observation décalées (graines 3 000 à 3 149), chacune sous quatre
    /// commandes du Joueur tirées au hasard : rotation, changement de posture, marche vers une case de la zone, ou rotation
    /// directe vers une case tirée dans la carte ou jusqu'à deux cases hors d'elle. Moteur et oracle concordent après chaque
    /// commande pour les trois camps, et après chaque pas pour le Joueur ; positions d'observation conformes à l'oracle. Une
    /// rotation directe dont la commande est acceptée rend exactement le résultat de la rotation volontaire vers
    /// l'orientation attendue par le test (<see cref="Sector"/>), ou vers l'orientation courante pour sa propre case. Jeu
    /// discriminant : 53 états atteints (40 au moins exigés) sont sensibles à la position de l'œil.
    /// </summary>
    [Fact]
    public void RandomBattles_WithOffsetEyes_UnderRandomCommands_IncludingRotateToward_EngineMatchesOracle()
    {
        var differences = new List<string>();
        int commands = 0;
        int towards = 0;
        int steps = 0;
        int sensitive = 0;
        for (int seed = 3000; seed < 3150; seed++)
        {
            var random = new Random(seed);
            BattleScenario scenario = RandomBattle(random, offsetEyes: true);
            var oracle = new ObservationOracle(scenario.Map);
            BattleState state = Start(scenario);
            differences.AddRange(Differences(oracle, state, $"graine {seed}, début"));
            for (int index = 0; index < 4; index++)
            {
                KnownUnit[] mine = state.ViewOf(Side.Player).Units.Where(unit => unit.Side == Side.Player).ToArray();
                KnownUnit actor = mine[random.Next(mine.Length)];
                string context = $"graine {seed}, commande {index} ({actor.Id})";
                BattleState before = state;
                switch (random.Next(4))
                {
                    case 0:
                        state = Turn(state, actor.Id.Value, (Direction)random.Next(8)).State;
                        break;
                    case 1:
                        state = Adopt(state, actor.Id.Value, (Posture)random.Next(3)).State;
                        break;
                    case 2:
                        var cell = new GridPosition(random.Next(-2, scenario.Map.Columns + 2), random.Next(-2, scenario.Map.Rows + 2));
                        UnitActionResult toward = Toward(state, actor.Id.Value, cell);
                        if (toward.Refusal == BattleCommandRefusal.None)
                        {
                            Direction expected = cell == actor.Position ? actor.Orientation : Sector(actor.Position, cell);
                            UnitActionResult rotation = BattleRules.Rotate(state, actor.Id, expected);
                            if (BattleTestData.Observe(rotation) != BattleTestData.Observe(toward) || !Physical(rotation.State).SequenceEqual(Physical(toward.State)))
                            {
                                differences.Add($"{context} : vers {cell}, « {toward.Message} » au lieu de « {rotation.Message} » (vers {expected}).");
                            }

                            towards++;
                        }

                        state = toward.State;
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
                differences.AddRange(ObservationPointDifferences(oracle, state, context));
                sensitive += EyeSensitive(oracle, state) ? 1 : 0;
            }
        }

        output.WriteLine($"150 batailles, {commands} commandes dont {towards} rotations directes acceptées comme commandes, {steps} pas, "
            + $"{sensitive} états sensibles à la position de l'œil, {differences.Count} écarts.");
        Assert.True(differences.Count == 0, string.Join("\n", differences.Take(40)));
        Assert.True(sensitive >= 40, $"Jeu peu discriminant : {sensitive} états sensibles à la position de l'œil.");
    }

    /// <summary>
    /// Vrai si l'oracle prévoit, pour au moins un camp, d'autres vues quand toutes les positions d'observation sont
    /// ramenées sur l'axe du centre du volume (décalages de l'œil nuls : règle antérieure à la modification de M7-C02) :
    /// l'état discrimine alors un moteur qui laisserait l'œil au centre du volume. Le volume debout ou agenouillé est
    /// centré sur sa case ; le volume couché ancré par la tête est centré 750 mm en arrière du centre de sa case.
    /// </summary>
    private static bool EyeSensitive(ObservationOracle oracle, BattleState state)
    {
        ObservedUnit[] physical = Physical(state);
        ObservedUnit[] centred = physical.Select(unit => unit with { Profile = Centred(unit.Profile) }).ToArray();
        Dictionary<Side, SortedDictionary<string, ExpectedSources>> now = oracle.Expect(physical);
        Dictionary<Side, SortedDictionary<string, ExpectedSources>> before = oracle.Expect(centred);
        return Enum.GetValues<Side>().Any(side => ObservationOracle.Describe(now[side]) != ObservationOracle.Describe(before[side]));
    }

    private static UnitProfile? Centred(UnitProfile? profile) =>
        profile is null
            ? null
            : profile with
            {
                Standing = profile.Standing with { EyeForwardMm = 0, EyeLateralMm = 0 },
                Kneeling = profile.Kneeling with { EyeForwardMm = 0, EyeLateralMm = 0 },
                Prone = profile.Prone with { EyeForwardMm = 0, EyeLateralMm = 0 },
            };

    /// <summary>
    /// Orientation attendue par le test pour une case désignée, calculée en flottants, indépendamment du moteur : angle depuis
    /// le nord (lignes décroissantes), sens horaire, arrondi au multiple de 45° le plus proche. Sans ambiguïté pour les
    /// écarts tirés ici (au plus 10 colonnes et 8 lignes) : une limite de secteur a une pente irrationnelle
    /// (tan 22,5° = √2 − 1) dont aucun de ces vecteurs n'approche à moins d'un centième de radian.
    /// </summary>
    private static Direction Sector(GridPosition from, GridPosition to)
    {
        double degrees = Math.Atan2(to.Column - from.Column, from.Row - to.Row) * 180 / Math.PI;
        return (Direction)((((int)Math.Round(degrees / 45) % 8) + 8) % 8);
    }

    /// <summary>
    /// Bataille aléatoire valide : carte de 5 à 8 colonnes et de 4 à 6 lignes ; blocs de hauteurs variées ; murs standard ;
    /// de deux à six unités (au moins un soldat du Joueur et un Hostile) : conscientes à profil aléatoire (posture,
    /// orientation, yeux, champ, portée), longues sans profil (1 500 × 600, face au nord, jamais contre un mur ni au bord),
    /// ou corps (morts ou inconscients, couchés, avec ou sans profil) qui peuvent partager une case. Avec
    /// <paramref name="offsetEyes"/>, chaque profil tiré reçoit en plus des positions d'observation décalées
    /// (<see cref="UprightEyeOffsets"/>, <see cref="ProneEyeOffsets"/>) ; sans lui, la suite des tirages est inchangée, et
    /// avec elle les batailles des graines existantes.
    /// </summary>
    internal static BattleScenario RandomBattle(Random random, bool offsetEyes = false)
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

        TacticalMap map = builder.Build();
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
                    UnitProfile? profile = random.Next(2) == 0 ? RandomProfile(random, offsetEyes) : null;
                    if (TryAdd(map, units, Member(id, side, cell.Column, cell.Row, orientation, profile, Posture.Prone, condition, Resources(0, 0), LyingBody)))
                    {
                        break;
                    }

                    continue;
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

                    if (!TryAdd(map, units, Member(id, side, cell.Column, cell.Row, Direction.N, null, Posture.Standing, UnitCondition.ConsciousFit, body: LongBody)))
                    {
                        continue;
                    }
                }
                else
                {
                    UnitCondition condition = random.Next(8) == 0 ? UnitCondition.ConsciousUnfit : UnitCondition.ConsciousFit;
                    if (!TryAdd(map, units, Member(id, side, cell.Column, cell.Row, orientation, RandomProfile(random, offsetEyes), (Posture)random.Next(3), condition)))
                    {
                        continue;
                    }
                }

                occupied.Add(cell);
                break;
            }
        }

        return NewScenario(map, units);
    }

    /// <summary>
    /// Ajoute l'unité si la bataille reste admise par la création. Gabarit couché de 1 800 mm ancré par la tête : le corps
    /// s'étend sur 900 mm dans la case arrière (et, en diagonale, sur les cases voisines de l'arrière), si bien qu'un tirage
    /// au bord de la carte, contre un mur ou un bloc, ou sur une unité consciente n'est plus valide ; le tirage de la case
    /// est alors refait. La création ne sert ici que de filtre de validité des données : ce que le test compare reste le
    /// moteur à l'oracle.
    /// </summary>
    private static bool TryAdd(TacticalMap map, List<BattleUnitSetup> units, BattleUnitSetup candidate)
    {
        if (!BattleRules.Create(NewScenario(map, [.. units, candidate])).Succeeded)
        {
            return false;
        }

        units.Add(candidate);
        return true;
    }

    private static UnitProfile RandomProfile(Random random, bool offsetEyes)
    {
        UnitProfile profile = Custom(
            standingEye: StandingEyes[random.Next(StandingEyes.Length)],
            fieldDegrees: Fields[random.Next(Fields.Length)],
            rangeMm: Ranges[random.Next(Ranges.Length)],
            kneelingEye: KneelingEyes[random.Next(KneelingEyes.Length)],
            proneEye: ProneEyes[random.Next(ProneEyes.Length)]);
        if (!offsetEyes)
        {
            return profile;
        }

        (int standingForward, int standingLateral) = UprightEyeOffsets[random.Next(UprightEyeOffsets.Length)];
        (int kneelingForward, int kneelingLateral) = UprightEyeOffsets[random.Next(UprightEyeOffsets.Length)];
        (int proneForward, int proneLateral) = ProneEyeOffsets[random.Next(ProneEyeOffsets.Length)];
        return profile with
        {
            Standing = profile.Standing with { EyeForwardMm = standingForward, EyeLateralMm = standingLateral },
            Kneeling = profile.Kneeling with { EyeForwardMm = kneelingForward, EyeLateralMm = kneelingLateral },
            Prone = profile.Prone with { EyeForwardMm = proneForward, EyeLateralMm = proneLateral },
        };
    }
}
