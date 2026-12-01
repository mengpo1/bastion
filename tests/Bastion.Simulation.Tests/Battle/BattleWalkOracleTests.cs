using System.Collections.Concurrent;
using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Intégration des classes 2 et 3 du noyau dans la marche (tranche I2 ; mandat LOT-1R §6 et §10 ; 1P-Q4-bis ;
/// MEC-0006 bloc 8 ; LOT-1P livrable 4 §3) : les décisions de pas de la bataille sont confrontées aux oracles
/// indépendants de <c>ExactOracles</c>, O3 pour la translation (T_o), O5 et O7 pour la rotation. Les formes sont
/// construites par les oracles (<c>ExactOracles.FootprintVertices</c>), jamais par <c>Footprint</c>,
/// <c>ConvexPolygon</c> ni <c>UnitFootprints</c>. Mode commun documenté dans <c>ExactOracles</c> : l'arithmétique exacte
/// (<c>Surd</c>, <c>Rational</c>, <c>Vec</c>) est partagée. TOUT DÉSACCORD EST UNE CONDITION D'ARRÊT : ni le test ni le
/// code ne se retouchent.
/// </summary>
/// <remarks>
/// <para>
/// Décision des oracles pour une rotation au centre c, d'amplitude k huitièmes (A5, A7), face à un occupant Q :
/// (1) si dist²(c, Q) &gt; R², Q est hors du disque balayé, car tout point de l'emprise reste à au plus R de c : libre ;
/// (2) une pose de frontière de huitième chevauche Q (O2, poses exactes de O7) : chevauchement ; (3) un échantillon
/// exact supplémentaire chevauche Q (méthode O5) : chevauchement ; (4) O7, T_∩(I) vide : libre ; (5) O5, témoin à u
/// rationnel : chevauchement ; sinon, T_∩(I) ≠ ∅ sans témoin : contact, ou chevauchement plus fin que la profondeur
/// explorée. Ce dernier cas suit le protocole de <c>KernelCheck.Rotation</c> : un refus de la bataille exige un témoin
/// jusqu'à la profondeur 12 ; une admission est acceptée après l'exploration O5 de profondeur 3, sauf pour les sondes
/// serrées, décidées jusqu'à la profondeur 12 dans les deux cas.
/// </para>
/// <para>
/// Translation d'un centre de case à une case voisine : O3 donne T_∩ et T_o sur ℝ ; le pas chevauche si et seulement
/// si T_o ∩ [0, 1] ≠ ∅, arrivée comprise ; un contact seul (T_∩ ∩ [0, 1] ≠ ∅, T_o ∩ [0, 1] = ∅) est admis (A-5).
/// </para>
/// </remarks>
public class BattleWalkOracleTests(ITestOutputHelper output)
{
    private const int StandardCell = 1500;

    private const int ShallowDepth = 3;

    private const int WitnessDepth = 12;

    private enum Verdict
    {
        Free,
        Contact,
        Overlap,
    }

    private static readonly Direction[] Orthogonal = [Direction.N, Direction.E, Direction.S, Direction.W];

    /// <summary>Gabarits des unités mobiles : courant, étroit et profond, grand carré (T13), large, très grand.</summary>
    private static readonly (int Width, int Depth)[] Movers = [(600, 600), (200, 1400), (1600, 1600), (2400, 600), (2700, 1200)];

    /// <summary>Gabarits des occupants : petit, courant, large et mince, grand (forme de T1K-68).</summary>
    private static readonly (int Width, int Depth)[] Occupants = [(100, 100), (600, 600), (2400, 600), (2400, 1200)];

    /// <summary>Les quatre formes distinctes d'un rectangle centré sur les huit caps (N ≡ S, E ≡ W, NE ≡ SW, SE ≡ NW).</summary>
    private static readonly Direction[] OccupantHeadings = [Direction.N, Direction.NE, Direction.E, Direction.SE];

    private static readonly (int Columns, int Rows)[] Neighbours = [(-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1)];

    // ------------------------------------------------------------------------------------------------
    // Oracles composés : aucun appel du noyau ni de UnitFootprints
    // ------------------------------------------------------------------------------------------------

    private static Vec CenterOf(GridPosition cell, int cellWidth) =>
        new((Rational)((long)cell.Column * cellWidth), (Rational)((long)cell.Row * cellWidth));

    private static Vec[] Shape(GridPosition cell, int cellWidth, int width, int depth, Direction heading) =>
        ExactOracles.FootprintVertices(CenterOf(cell, cellWidth), Rational.Of(width, 2), Rational.Of(depth, 2), heading);

    /// <summary>Rotations demandées par le modèle depuis un cap : du côté le plus court (A5), et les deux sens d'un demi-tour (A7).</summary>
    private static IEnumerable<(Direction To, RotationSense Sense, int Sigma, int Eighths)> Rotations(Direction from)
    {
        for (int clockwise = 1; clockwise < 8; clockwise++)
        {
            var to = (Direction)(((int)from + clockwise) % 8);
            if (clockwise <= 4)
            {
                yield return (to, RotationSense.Clockwise, 1, clockwise);
            }

            if (clockwise >= 4)
            {
                yield return (to, RotationSense.CounterClockwise, -1, 8 - clockwise);
            }
        }
    }

    /// <summary>
    /// Translations demandées par le modèle à une unité orientée selon <paramref name="heading"/> : le pas orthogonal
    /// dans son cap, ou, pour un cap diagonal, les deux directions de ses branches (A2 : l'unité reste orientée vers le
    /// pas engagé pendant le trajet en L).
    /// </summary>
    private static Direction[] Legs(Direction heading) =>
        heading.IsDiagonal() ? [heading.Passages().First, heading.Passages().Second] : [heading];

    /// <summary>
    /// Décision des oracles pour une rotation (remarque de la classe) ; <c>null</c> si T_∩(I) ≠ ∅ et qu'aucun témoin
    /// n'est trouvé jusqu'à <paramref name="witnessDepth"/>.
    /// </summary>
    private static Verdict? RotationOracle(
        Vec center,
        int width,
        int depth,
        Direction from,
        int sigma,
        int eighths,
        Vec[] occupant,
        int witnessDepth,
        IReadOnlyList<(Surd Cos, Surd Sin)> extraSamples)
    {
        Rational a = Rational.Of(width, 2);
        Rational b = Rational.Of(depth, 2);
        Vec[] relative = occupant.Select(vertex => vertex - center).ToArray();
        if (ExactOracles.DistanceSquaredFromOrigin(relative).CompareTo(a * a + b * b) > 0)
        {
            return Verdict.Free;
        }

        for (int step = 0; step <= eighths; step++)
        {
            Vec[] pose = ExactOracles.FootprintVertices(center, a, b, ExactOracles.Turn(from, sigma * step));
            if (ExactOracles.ClipRelation(pose, occupant) == OracleRelation.Overlap)
            {
                return Verdict.Overlap;
            }
        }

        var rotation = new OracleRotation(center, a, b, from, sigma, eighths);
        foreach ((Surd cos, Surd sin) in extraSamples)
        {
            if (ExactOracles.InRange(rotation, cos, sin) && ExactOracles.ClipRelation(rotation.Pose(cos, sin), occupant) == OracleRelation.Overlap)
            {
                return Verdict.Overlap;
            }
        }

        if (!ExactOracles.SweepMeetsClosed(rotation, occupant))
        {
            return Verdict.Free;
        }

        return ExactOracles.FindOverlapWitness(rotation, occupant, witnessDepth) is null ? null : Verdict.Overlap;
    }

    /// <summary>I ∩ [0, 1] ≠ ∅, pour un intervalle de l'oracle O3, ouvert ou fermé.</summary>
    private static bool MeetsUnit(OracleInterval interval)
    {
        if (interval.IsEmpty)
        {
            return false;
        }

        int lower = interval.Lower.CompareTo(1);
        int upper = interval.Upper.CompareTo(0);
        return (lower < 0 || (lower == 0 && interval.LowerIncluded)) && (upper > 0 || (upper == 0 && interval.UpperIncluded));
    }

    /// <summary>O3 : chevauchement si T_o ∩ [0, 1] ≠ ∅ ; contact si seulement T_∩ ∩ [0, 1] ≠ ∅ ; sinon libre.</summary>
    private static Verdict TranslationOracle(Vec[] moving, Vec displacement, Vec[] occupant)
    {
        (OracleInterval closed, OracleInterval open) = ExactOracles.MinkowskiTimes(moving, displacement, occupant);
        return MeetsUnit(open) ? Verdict.Overlap : MeetsUnit(closed) ? Verdict.Contact : Verdict.Free;
    }

    /// <summary>Départ et arrivée de la translation sans chevauchement (O2).</summary>
    private static bool EndsAreFree(Vec[] moving, Vec displacement, Vec[] occupant) =>
        ExactOracles.ClipRelation(moving, occupant) != OracleRelation.Overlap
        && ExactOracles.ClipRelation(ExactOracles.Translate(moving, displacement), occupant) != OracleRelation.Overlap;

    /// <summary>Compteurs d'une énumération, par classe et par verdict.</summary>
    private sealed class Tally
    {
        public const int Rotation = 0;
        public const int Translation = 3;
        public const int MiddleOnly = 6;
        public const int MiddleOnlyOrthogonal = 7;

        private readonly long[] _counts = new long[8];

        public long this[int slot] => Interlocked.Read(ref _counts[slot]);

        public long Rotations => this[0] + this[1] + this[2];

        public long Translations => this[3] + this[4] + this[5];

        public void Add(int slot) => Interlocked.Increment(ref _counts[slot]);

        public override string ToString() =>
            $"rotations {Rotations} (libres {this[0]}, contacts sans témoin {this[1]}, chevauchements {this[2]}) ; "
            + $"translations {Translations} (libres {this[3]}, contacts seuls {this[4]}, chevauchements {this[5]}, "
            + $"dont au milieu seulement {this[6]}, dont en pas orthogonal {this[7]})";
    }

    /// <summary>
    /// Confronte les décisions d'une seule instance de <c>UnitOccupants</c> (donc avec ses mémorisations) aux oracles,
    /// pour une unité mobile placée successivement dans chacune des <paramref name="cells"/> : huit caps de départ, huit
    /// rotations par cap, et les translations du pas engagé dans ce cap (<see cref="Legs"/>).
    /// </summary>
    /// <param name="byEighths">
    /// Vrai : le verdict d'une rotation de k huitièmes est la réunion des verdicts des oracles sur chacun de ses
    /// huitièmes (il existe un angle de chevauchement dans [0, kθ] si et seulement s'il en existe un dans l'un des
    /// sous-intervalles : identité ensembliste, distincte de l'identité D-2 propre à un huitième, que O5 et O7
    /// contrôlent). Faux : les oracles reçoivent l'amplitude entière.
    /// </param>
    private static void CompareOccupantDecisions(
        int cellWidth,
        (int Width, int Depth) mover,
        (int Width, int Depth, Direction Heading, GridPosition Cell) placed,
        IReadOnlyList<GridPosition> cells,
        bool byEighths,
        bool deepWhenFree,
        Func<Rational, Rational, Direction, IReadOnlyList<(Surd, Surd)>> extraSamples,
        Tally tally,
        ConcurrentQueue<string> failures)
    {
        var occupants = new UnitOccupants(
            [(placed.Cell, placed.Heading, new UnitBody(placed.Width, placed.Depth, 1800m))],
            new UnitBody(mover.Width, mover.Depth, 1800m),
            cellWidth);
        Vec[] occupant = Shape(placed.Cell, cellWidth, placed.Width, placed.Depth, placed.Heading);
        Rational a = Rational.Of(mover.Width, 2);
        Rational b = Rational.Of(mover.Depth, 2);
        foreach (GridPosition cell in cells)
        {
            Vec center = CenterOf(cell, cellWidth);

            // Verdicts des huitièmes de cette case, mémorisés côté oracle : clé (cap de départ, sens), profondeur.
            var eighthVerdicts = new Dictionary<(Direction, int, int), Verdict?>();
            Verdict? Eighth(Direction from, int sigma, int depth)
            {
                // Le huitième antihoraire de h balaie le même ensemble que le huitième horaire de h − 1.
                Direction start = sigma > 0 ? from : ExactOracles.Turn(from, -1);
                if (!eighthVerdicts.TryGetValue((start, 1, depth), out Verdict? verdict))
                {
                    verdict = RotationOracle(center, mover.Width, mover.Depth, start, 1, 1, occupant, depth, extraSamples(a, b, start));
                    eighthVerdicts[(start, 1, depth)] = verdict;
                }

                return verdict;
            }

            Verdict? Whole(Direction from, int sigma, int eighths, int depth)
            {
                if (!byEighths)
                {
                    return RotationOracle(center, mover.Width, mover.Depth, from, sigma, eighths, occupant, depth, extraSamples(a, b, from));
                }

                Verdict? union = Verdict.Free;
                for (int step = 0; step < eighths; step++)
                {
                    Verdict? part = Eighth(ExactOracles.Turn(from, sigma * step), sigma, depth);
                    if (part == Verdict.Overlap)
                    {
                        return Verdict.Overlap;
                    }

                    union = part is null || union is null ? null : part == Verdict.Contact ? Verdict.Contact : union;
                }

                return union;
            }

            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                string where = $"mobile {mover.Width}×{mover.Depth} cap {heading} en {cell}, occupant {placed.Width}×{placed.Depth} "
                    + $"{placed.Heading} en {placed.Cell}, case de {cellWidth} mm";
                foreach ((Direction to, RotationSense sense, int sigma, int eighths) in Rotations(heading))
                {
                    bool free = occupants.RotationIsFree(cell, heading, to, sense);
                    Verdict? verdict = Whole(heading, sigma, eighths, ShallowDepth);
                    if (verdict is null && (deepWhenFree || !free))
                    {
                        verdict = Whole(heading, sigma, eighths, WitnessDepth);
                    }

                    Verdict final = verdict ?? Verdict.Contact;
                    tally.Add(Tally.Rotation + (int)final);
                    if (free == (final == Verdict.Overlap))
                    {
                        failures.Enqueue($"{where} : rotation vers {to} {sense}, bataille {(free ? "libre" : "bloquée")}, oracles {final}");
                    }
                }

                Vec[] moving = ExactOracles.FootprintVertices(center, a, b, heading);
                foreach (Direction leg in Legs(heading))
                {
                    GridPosition arrival = cell.Step(leg);
                    Vec displacement = CenterOf(arrival, cellWidth) - center;
                    bool free = occupants.TranslationIsFree(cell, arrival, heading);
                    Verdict verdict = TranslationOracle(moving, displacement, occupant);
                    tally.Add(Tally.Translation + (int)verdict);
                    if (verdict == Verdict.Overlap && EndsAreFree(moving, displacement, occupant))
                    {
                        tally.Add(Tally.MiddleOnly);
                        if (leg == heading)
                        {
                            tally.Add(Tally.MiddleOnlyOrthogonal);
                        }
                    }

                    if (free == (verdict == Verdict.Overlap))
                    {
                        failures.Enqueue($"{where} : translation {leg}, bataille {(free ? "libre" : "bloquée")}, O3 {verdict}");
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Énumérations
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Classes 2 et 3 (O3, O5, O7), énumération calibrée en cases de 1 500 mm : 5 gabarits mobiles × 4 gabarits
    /// d'occupants × 4 formes orientées d'occupant (caps N, NE, E, SE) = 80 instances de <c>UnitOccupants</c> ; pour
    /// chacune, l'unité mobile occupe les 8 cases voisines de l'occupant, sur ses 8 caps, avec 8 rotations et
    /// 12 translations par case (une par cap aligné, deux par cap diagonal) : 40 960 rotations et 7 680 translations.
    /// Grandes unités mobiles face à de petits
    /// occupants, et l'inverse. Critères : TJ-26 (occupant connu), T1K-49, T1K-68 à T1K-71 en mouvement (CT-08) ; pour
    /// T1K-68, des chevauchements au seul milieu d'une translation existent, y compris pour un pas orthogonal.
    /// </summary>
    [Fact]
    public void ClassesTwoAndThree_OccupantDecisionsAgreeWithO3O5O7_OverTheCalibratedEnumeration()
    {
        var clock = Stopwatch.StartNew();
        var occupantCell = new GridPosition(4, 3);
        GridPosition[] cells = Neighbours.Select(offset => new GridPosition(occupantCell.Column + offset.Columns, occupantCell.Row + offset.Rows)).ToArray();
        var jobs = (from mover in Movers
                    from occupant in Occupants
                    from heading in OccupantHeadings
                    select (Mover: mover, Placed: (occupant.Width, occupant.Depth, heading, occupantCell))).ToList();

        var tally = new Tally();
        var failures = new ConcurrentQueue<string>();
        Parallel.ForEach(jobs, job => CompareOccupantDecisions(
            StandardCell, job.Mover, job.Placed, cells, byEighths: true, deepWhenFree: false, (_, _, _) => [], tally, failures));
        clock.Stop();

        output.WriteLine($"Classes 2 et 3, énumération calibrée : {jobs.Count} instances × 8 cases × 8 caps ; {tally} ; "
            + $"durée {clock.Elapsed.TotalSeconds:F2} s.");
        Assert.True(failures.IsEmpty, $"ARRÊT : {failures.Count} désaccord(s). " + string.Join(" | ", failures.Take(5)));
        Assert.Equal(80, jobs.Count);
        Assert.Equal(40_960, tally.Rotations);
        Assert.Equal(7_680, tally.Translations);
        Assert.True(tally[0] > 0 && tally[1] > 0 && tally[2] > 0, tally.ToString());
        Assert.True(tally[3] > 0 && tally[4] > 0 && tally[5] > 0, tally.ToString());
        Assert.True(tally[Tally.MiddleOnlyOrthogonal] > 0, "T1K-68 : aucun chevauchement au seul milieu d'un pas orthogonal.");
    }

    /// <summary>Gabarits mobiles à rayon rationnel (a² + b² = R², triplets pythagoriciens), pour les sondes serrées.</summary>
    private static readonly (int Width, int Depth, int Radius)[] PythagoreanMovers =
        [(600, 800, 500), (800, 600, 500), (1200, 1600, 1000), (2400, 1000, 1300), (1000, 2400, 1300)];

    /// <summary>
    /// Angles exacts où un coin de l'emprise pointe vers l'un des quatre axes (P-CE1 : cos θ* = o·e / R,
    /// sin θ* = (o × e) / R pour un vecteur unitaire e) ; rationnels pour un cap N, E, S ou W quand R l'est.
    /// </summary>
    private static Func<Rational, Rational, Direction, IReadOnlyList<(Surd, Surd)>> CornerTowardsAxes(int radius) =>
        (a, b, heading) => ExactOracles.CornerOffsets(a, b, heading)
            .SelectMany(offset => Orthogonal.Select(axis =>
            {
                (int x, int y) = axis.Offset();
                var unit = new Vec(x, y);
                return (offset.Dot(unit) * Rational.Of(1, radius), offset.Cross(unit) * Rational.Of(1, radius));
            }))
            .ToList();

    /// <summary>
    /// Sondes serrées du préfiltre de proximité de <c>UnitOccupants</c> (mandat : sabotage de la portée de l'unité
    /// mobile). Pour chaque gabarit mobile de rayon rationnel R, la case mesure R mm et un occupant de 2 × 2 mm est
    /// placé dans la case voisine, dans chacune des quatre directions : sa face proche est à R − 1 mm du centre de
    /// l'unité mobile, son pavé de proximité commence à R − 2 mm. Un coin de rayon R l'atteint pendant certaines
    /// rotations : l'angle exact où ce coin pointe vers l'occupant est un échantillon supplémentaire (méthode O5), et
    /// chaque rotation est décidée jusqu'à la profondeur 12. Une portée de l'unité mobile réduite à R − 2 mm ou moins
    /// fait manquer au moins un de ces chevauchements : 5 gabarits × 4 cases × 8 caps, soit 1 280 rotations et
    /// 240 translations.
    /// </summary>
    [Fact]
    public void Prefilter_TightProbesAtTheSweptRadius_AgreeWithTheOracles()
    {
        var clock = Stopwatch.StartNew();
        var tally = new Tally();
        var failures = new ConcurrentQueue<string>();
        var overlaps = new ConcurrentDictionary<(int, int), long>();
        Parallel.ForEach(PythagoreanMovers, mover =>
        {
            var local = new Tally();
            GridPosition[] cells = Orthogonal.Select(direction => new GridPosition(0, 0).Step(direction)).ToArray();
            CompareOccupantDecisions(
                mover.Radius, (mover.Width, mover.Depth), (2, 2, Direction.N, new GridPosition(0, 0)), cells, byEighths: false, deepWhenFree: true, CornerTowardsAxes(mover.Radius), local, failures);
            overlaps[(mover.Width, mover.Depth)] = local[2];
            for (int slot = 0; slot < 8; slot++)
            {
                for (long count = local[slot]; count > 0; count--)
                {
                    tally.Add(slot);
                }
            }
        });
        clock.Stop();

        output.WriteLine($"Sondes serrées : {PythagoreanMovers.Length} gabarits × 4 cases × 8 caps ; {tally} ; chevauchements de rotation "
            + $"par gabarit : {string.Join(", ", overlaps.OrderBy(p => p.Key).Select(p => $"{p.Key.Item1}×{p.Key.Item2} : {p.Value}"))} ; "
            + $"durée {clock.Elapsed.TotalSeconds:F2} s.");
        Assert.True(failures.IsEmpty, $"ARRÊT : {failures.Count} désaccord(s). " + string.Join(" | ", failures.Take(5)));
        Assert.Equal(1_280, tally.Rotations);
        Assert.Equal(240, tally.Translations);
        Assert.All(PythagoreanMovers, mover => Assert.True(overlaps[(mover.Width, mover.Depth)] > 0, $"{mover} : aucune sonde atteinte."));
    }

    // ------------------------------------------------------------------------------------------------
    // Bout en bout : la bataille, par son API publique, contre les oracles composés par les règles de MEC-0003
    // ------------------------------------------------------------------------------------------------

    /// <summary>Pas prévu par les oracles : admis (sens de rotation, passage), refusé, ou non décidé à faible profondeur.</summary>
    private sealed record Expected(bool? Admitted, RotationSense Rotation, Direction? Passage);

    /// <summary>
    /// Prévision d'un pas depuis la case <paramref name="from"/>, selon l'ordre des contrôles de MEC-0003 sur une carte
    /// sans obstacle proche : rotation vers le pas (Q4.17), du côté le plus court (A5) ou, pour un demi-tour, horaire puis
    /// antihoraire (A7), décidée par O5 et O7 ; puis translation orthogonale, ou passages diagonaux dans l'ordre de
    /// priorité (A3), chacun libre si ses deux branches le sont, l'unité restant orientée vers le pas (A2), décidées par
    /// O3. Les verdicts des huitièmes sont mémorisés par <paramref name="eighths"/>.
    /// </summary>
    private static Expected Predict(
        GridPosition from, (int Width, int Depth) walker, Direction heading, Direction step, Vec[] occupant, Dictionary<(Direction, int), Verdict?> eighths)
    {
        Vec center = CenterOf(from, StandardCell);
        Verdict? Turn(int sigma, int count)
        {
            Verdict? union = Verdict.Free;
            for (int index = 0; index < count; index++)
            {
                Direction start = sigma > 0 ? ExactOracles.Turn(heading, index) : ExactOracles.Turn(heading, -index - 1);
                if (!eighths.TryGetValue((start, 1), out Verdict? part))
                {
                    part = RotationOracle(center, walker.Width, walker.Depth, start, 1, 1, occupant, ShallowDepth, []);
                    eighths[(start, 1)] = part;
                }

                if (part == Verdict.Overlap)
                {
                    return Verdict.Overlap;
                }

                union = part is null || union is null ? null : union;
            }

            return union;
        }

        int clockwise = ((int)step - (int)heading + 8) % 8;
        RotationSense rotation = RotationSense.None;
        if (clockwise == 4)
        {
            Verdict? first = Turn(1, 4);
            Verdict? second = first == Verdict.Overlap ? Turn(-1, 4) : null;
            if (first is null || (first == Verdict.Overlap && second is null))
            {
                return new Expected(null, RotationSense.None, null);
            }

            if (first == Verdict.Overlap && second == Verdict.Overlap)
            {
                return new Expected(false, RotationSense.None, null);
            }

            rotation = first != Verdict.Overlap ? RotationSense.Clockwise : RotationSense.CounterClockwise;
        }
        else if (clockwise != 0)
        {
            Verdict? verdict = clockwise < 4 ? Turn(1, clockwise) : Turn(-1, 8 - clockwise);
            if (verdict is null)
            {
                return new Expected(null, RotationSense.None, null);
            }

            if (verdict == Verdict.Overlap)
            {
                return new Expected(false, RotationSense.None, null);
            }

            rotation = clockwise < 4 ? RotationSense.Clockwise : RotationSense.CounterClockwise;
        }

        bool LegIsFree(GridPosition start, Direction leg)
        {
            Vec[] moving = Shape(start, StandardCell, walker.Width, walker.Depth, step);
            return TranslationOracle(moving, CenterOf(start.Step(leg), StandardCell) - CenterOf(start, StandardCell), occupant) != Verdict.Overlap;
        }

        if (!step.IsDiagonal())
        {
            return LegIsFree(from, step) ? new Expected(true, rotation, null) : new Expected(false, RotationSense.None, null);
        }

        (Direction firstPassage, Direction secondPassage) = step.Passages();
        foreach (Direction passage in new[] { firstPassage, secondPassage })
        {
            GridPosition middle = from.Step(passage);
            (int dc, int dr) = step.Offset();
            (int pc, int pr) = passage.Offset();
            Direction secondLeg = Orthogonal.Single(direction => direction.Offset() == (dc - pc, dr - pr));
            if (LegIsFree(from, passage) && LegIsFree(middle, secondLeg))
            {
                return new Expected(true, rotation, passage);
            }
        }

        return new Expected(false, RotationSense.None, null);
    }

    private static int Chebyshev(GridPosition first, GridPosition second) =>
        Math.Max(Math.Abs(first.Column - second.Column), Math.Abs(first.Row - second.Row));

    /// <summary>
    /// Bout en bout (M6-C09, M6-C10 ; A2, A3, A5, A7 ; TJ-26 pour un occupant connu ; T1K-50, T1K-51, T1K-63, T1K-64,
    /// T1K-88 ; T1K-49) : carte de 5 × 5 cases de 1 500 mm, unité du Joueur W en (2,2) avec un seul pas payable (6 TU),
    /// une unité consciente connue O ailleurs. La zone de la bataille doit être exactement l'ensemble des pas que
    /// prévoient les oracles composés par l'ordre des contrôles de MEC-0003 ; un pas diagonal admis dont le premier
    /// passage passe près de O, ou que les oracles font passer par le second passage, s'exécute avec le passage et le
    /// sens de rotation prévus. Énumération : W de 600 × 600 mm (O sur les 8 cases voisines) ou de 2 400 × 600 mm (O sur
    /// les 24 autres cases), orientée N ou NE ; O de 600 × 600 ou 2 400 × 600 mm, orientée N ou NE ; soit
    /// 256 configurations, dont celles qui chevauchent au repos sont refusées à la création (M6-C01) et écartées.
    /// </summary>
    [Fact]
    public void EndToEnd_SingleStepZonesAndDiagonalPassages_AgreeWithTheOraclesComposedByMec0003Rules()
    {
        var clock = Stopwatch.StartNew();
        (int, int)[] templates = [(600, 600), (2400, 600)];
        Direction[] headings = [Direction.N, Direction.NE];
        var center = new GridPosition(2, 2);
        var configurations = (from walker in templates
                              from walkerHeading in headings
                              from occupant in templates
                              from occupantHeading in headings
                              from row in Enumerable.Range(0, 5)
                              from column in Enumerable.Range(0, 5)
                              where (column != 2 || row != 2) && (walker.Item1 > 600 || Chebyshev(At(column, row), new GridPosition(2, 2)) == 1)
                              select (Walker: walker, WalkerHeading: walkerHeading, Occupant: occupant, OccupantHeading: occupantHeading, Cell: At(column, row))).ToList();

        var failures = new ConcurrentQueue<string>();
        long created = 0;
        long steps = 0;
        long admitted = 0;
        long secondPassages = 0;
        long undecided = 0;
        long orders = 0;
        Parallel.ForEach(configurations, config =>
        {
            BattleScenario scenario = Scenario(
                OpenMap(5, 5),
                [
                    Unit("W", Side.Player, UnitCondition.ConsciousFit, 2, 2, config.WalkerHeading, body: new UnitBody(config.Walker.Item1, config.Walker.Item2, 1800m), resources: new UnitResources(6, 0, 100, 0, 6, 100)),
                    Unit("O", Side.Neutral, UnitCondition.ConsciousFit, config.Cell.Column, config.Cell.Row, config.OccupantHeading, body: new UnitBody(config.Occupant.Item1, config.Occupant.Item2, 1800m)),
                ],
                [Declare(Side.Player, "O")]);
            BattleCreation creation = BattleRules.Create(scenario with { MovementRules = MovementRules.Initial });
            if (creation.State is null)
            {
                if (creation.Errors.Any(error => error.Code != BattleSetupErrorCode.ConsciousUnitsOverlap && error.Code != BattleSetupErrorCode.FootprintOverlapsFixedObstacle))
                {
                    failures.Enqueue($"{config} : création refusée : {Describe(creation.Errors)}");
                }

                return;
            }

            Interlocked.Increment(ref created);
            BattleState state = BattleRules.Begin(creation.State).State;
            HashSet<GridPosition> zone = BattleRules.ComputeReachableZone(state, Id("W")).Cells.ToHashSet();
            Vec[] occupant = Shape(config.Cell, StandardCell, config.Occupant.Item1, config.Occupant.Item2, config.OccupantHeading);
            var eighths = new Dictionary<(Direction, int), Verdict?>();
            foreach (Direction step in Enum.GetValues<Direction>())
            {
                Interlocked.Increment(ref steps);
                Expected expected = Predict(center, config.Walker, config.WalkerHeading, step, occupant, eighths);
                GridPosition target = center.Step(step);
                if (expected.Admitted is not bool isAdmitted)
                {
                    Interlocked.Increment(ref undecided);
                    continue;
                }

                if (isAdmitted != zone.Contains(target))
                {
                    failures.Enqueue($"{config} : pas {step}, oracles {(isAdmitted ? "admis" : "refusé")}, zone de la bataille {(zone.Contains(target) ? "avec" : "sans")} {target}");
                    continue;
                }

                if (!isAdmitted)
                {
                    continue;
                }

                Interlocked.Increment(ref admitted);
                if (step.IsDiagonal()
                    && (expected.Passage == step.Passages().Second || Chebyshev(config.Cell, center.Step(step.Passages().First)) <= 1))
                {
                    Interlocked.Increment(ref orders);
                    if (expected.Passage == step.Passages().Second)
                    {
                        Interlocked.Increment(ref secondPassages);
                    }

                    StepOutcome outcome = Assert.Single(BattleRules.OrderWalk(state, Id("W"), target).Order!.Execution!.Steps);
                    if (!outcome.Accepted || outcome.Passage != expected.Passage || outcome.Rotation != expected.Rotation)
                    {
                        failures.Enqueue($"{config} : pas {step}, oracles {expected}, bataille {outcome.Refusal} {outcome.Rotation} {outcome.Passage}");
                    }
                }
            }
        });
        clock.Stop();

        output.WriteLine($"Bout en bout : {configurations.Count} configurations, {created} créées ; {steps} pas prévus, {admitted} admis, "
            + $"{undecided} non décidés à la profondeur {ShallowDepth} ; {orders} ordres diagonaux exécutés, dont {secondPassages} par le second passage ; "
            + $"durée {clock.Elapsed.TotalSeconds:F2} s.");
        Assert.True(failures.IsEmpty, $"ARRÊT : {failures.Count} désaccord(s). " + string.Join(" | ", failures.Take(5)));
        Assert.Equal(256, configurations.Count);
        Assert.True(secondPassages > 0 && admitted < steps - undecided, "L'énumération doit contenir des passages seconds et des pas refusés.");
    }

    /// <summary>
    /// Cas remarquables en mouvement (CT-08 reformulé par 1P-Q12 ; A-5, A-10.5), sur une carte de 5 × 5 cases de 1 500 mm,
    /// l'unité du Joueur n'ayant qu'un pas payable ; chaque fait géométrique est confirmé par les oracles :
    /// T1K-68 : unité de 600 mm en (1,3) orientée E, unité de 2 400 × 1 200 mm orientée NE en (1,2) ; le pas E vers (2,3)
    /// est refusé, bien que l'unité soit libre au départ et à l'arrivée (O2), car le volume balayé chevauche au milieu
    /// (O3) ; une unité posée en (2,3) est admise à la création.
    /// T1K-69 : unité de 2 400 × 600 mm orientée N en (2,2), au contact d'une unité de 600 mm en (3,2) ; le pas NE est
    /// refusé, la rotation préparatoire chevauchant (O7, O5).
    /// T1K-70 : la même, pas N : contact glissant, admis (O3 : T_∩ ≠ ∅, T_o = ∅) ; unité de 600 mm en (0,2) orientée E et
    /// unité de 2 400 × 600 mm en (2,2) : le pas E vers (1,2) finit au contact exact (x = 1 800 mm), admis.
    /// T1K-71 : la même avec une unité de 2 402 × 600 mm : l'arrivée chevauche de 1 mm, refusée.
    /// </summary>
    [Theory]
    [InlineData("T1K-68", 600, 600, 1, 3, Direction.E, 2400, 1200, 1, 2, Direction.NE, Direction.E, false)]
    [InlineData("T1K-69", 2400, 600, 2, 2, Direction.N, 600, 600, 3, 2, Direction.N, Direction.NE, false)]
    [InlineData("T1K-70", 2400, 600, 2, 2, Direction.N, 600, 600, 3, 2, Direction.N, Direction.N, true)]
    [InlineData("T1K-70", 600, 600, 0, 2, Direction.E, 2400, 600, 2, 2, Direction.N, Direction.E, true)]
    [InlineData("T1K-71", 600, 600, 0, 2, Direction.E, 2402, 600, 2, 2, Direction.N, Direction.E, false)]
    public void T1K68_T1K69_T1K70_T1K71_RemarkableCasesInMotion_AgreeWithTheOracles(
        string criterion, int width, int depth, int column, int row, Direction heading, int otherWidth, int otherDepth, int otherColumn, int otherRow, Direction otherHeading, Direction step, bool admitted)
    {
        BattleUnitSetup other = Unit("O", Side.Hostile, UnitCondition.ConsciousFit, otherColumn, otherRow, otherHeading, body: new UnitBody(otherWidth, otherDepth, 1800m));
        BattleUnitSetup Walker(GridPosition cell) =>
            Unit("W", Side.Player, UnitCondition.ConsciousFit, cell.Column, cell.Row, heading, body: new UnitBody(width, depth, 1800m), resources: new UnitResources(6, 0, 100, 0, 6, 100));
        BattleScenario Placed(GridPosition cell) => Scenario(OpenMap(5, 5), [Walker(cell), other], [Declare(Side.Player, "O")]) with { MovementRules = MovementRules.Initial };

        var start = new GridPosition(column, row);
        GridPosition target = start.Step(step);
        BattleState state = Begun(Placed(start)).State;
        Assert.Equal(admitted, BattleRules.ComputeReachableZone(state, Id("W")).Cells.Contains(target));

        Vec[] occupant = Shape(new GridPosition(otherColumn, otherRow), StandardCell, otherWidth, otherDepth, otherHeading);
        Vec[] atStart = Shape(start, StandardCell, width, depth, step);
        Vec displacement = CenterOf(target, StandardCell) - CenterOf(start, StandardCell);
        switch (criterion)
        {
            case "T1K-68":
                Assert.True(EndsAreFree(atStart, displacement, occupant));
                Assert.Equal(Verdict.Overlap, TranslationOracle(atStart, displacement, occupant));
                Assert.True(BattleRules.Create(Placed(target)).Succeeded);
                break;
            case "T1K-69":
                Assert.NotEqual(OracleRelation.Overlap, ExactOracles.ClipRelation(Shape(start, StandardCell, width, depth, heading), occupant));
                Assert.Equal(Verdict.Overlap, RotationOracle(CenterOf(start, StandardCell), width, depth, heading, 1, 1, occupant, WitnessDepth, []));
                break;
            default:
                Assert.Equal(admitted ? Verdict.Contact : Verdict.Overlap, TranslationOracle(atStart, displacement, occupant));
                break;
        }
    }
}
