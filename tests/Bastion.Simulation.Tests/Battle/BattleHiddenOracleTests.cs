using System.Collections.Concurrent;
using System.Diagnostics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using Xunit.Abstractions;
using static Bastion.Simulation.Tests.Battle.BattleTestData;
using static Bastion.Simulation.Tests.Battle.HiddenKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation de la tranche I3 de MEC-0006 (LOT-1S) : intégration des classes 2 à 4 du noyau (instants de
/// contact en translation, contacts en rotation) confrontée, sur des pas réels de bataille, aux oracles exacts O2, O3,
/// O4, O5, O6 et O7 du LOT-1M (<see cref="ExactOracles"/>, qui n'appellent jamais le noyau). Mandat LOT-1S §12
/// (« oracles O3, O4 et O6 ») ; livrable 4 §4 du LOT-1P (« intégration de la classe 4 et des instants de contact testée
/// contre les oracles ») ; CT-08 reformulé au bloc 7 de MEC-0006.
/// </summary>
public class BattleHiddenOracleTests(ITestOutputHelper output)
{
    private const int Origin = 3;

    private static readonly (string Name, UnitBody Body)[] Movers = [("600x600", Std), ("600x800", Deep), ("2400x600", Wide)];

    private static readonly Direction[] MoverHeadings = [Direction.N, Direction.NE];

    private static readonly (string Name, UnitBody Body)[] Occupants = [("600x600", Std), ("600x2000", Pillar), ("2400x600", Wide)];

    private static readonly Direction[] OccupantHeadings = [Direction.N, Direction.NE, Direction.E, Direction.SE];

    /// <summary>Cases de l'occupant autour de la case de départ (3,3) : les 8 voisines et les 4 cases orthogonales à 2.</summary>
    private static readonly (int Columns, int Rows)[] Offsets =
        [(-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1), (0, -2), (2, 0), (0, 2), (-2, 0)];

    private static readonly TacticalMap Map = OpenMap(7, 7);

    /// <summary>
    /// Pas d'échantillonnage des 1 728 configurations (premier avec 2, 3, 4 et 12, il mêle toutes les dimensions) : 1 sur 7
    /// garde la durée sous 10 s. L'énumération complète (13 824 ordres) a été exécutée une fois avec un pas de 1, sans
    /// écart (rapport de l'auteur des tests d'acceptation).
    /// </summary>
    private const int Stride = 7;

    private sealed record Case(string Mover, UnitBody MoverBody, Direction Heading, string Occupant, UnitBody OccupantBody, Direction OccupantHeading, (int Columns, int Rows) Offset, bool Body);

    /// <summary>
    /// Énumération : un soldat (trois emprises, caps N et NE) fait un pas, dans chacune des huit directions, près d'une
    /// unité cachée (trois emprises, quatre caps, douze cases), consciente apte puis corps mort. Pour chaque pas, les
    /// oracles prédisent, sans le noyau, la portion bloquée (unité consciente) ou la portion de rencontre et le maintien
    /// par contact au repos ; la bataille doit rendre exactement cela (M6-C12 (b), M6-C13, M6-C14, R2).
    /// </summary>
    /// <remarks>
    /// Prédiction. Rotation préparatoire (A5, A7 ; demi-tour horaire, l'autre sens étant vérifié équivalent) : O7
    /// (<see cref="ExactOracles.SweepMeetsClosed"/>) dit si le balayage fermé rencontre l'occupant ; un chevauchement est
    /// prouvé par un témoin O5 ; sans chevauchement, O6 (<see cref="ExactOracles.ExpectedContacts"/>) donne les angles
    /// de contact, chacun recertifié par O2 (<see cref="ExactOracles.ClipRelation"/>) ; seul un angle autre que la pose de
    /// départ compte (M6-C13, 1Q-T2). Protocole du LOT-1M pour la recherche de témoin : profondeur 3 d'abord, 12 quand la
    /// bataille rend un blocage ou une rencontre en rotation que la profondeur 3 n'explique pas. Translations (passage A3
    /// pour un pas diagonal, seul connu du plan) : O3 (<see cref="ExactOracles.MinkowskiTimes"/>) donne T_∩ et T_o sur
    /// ℝ, recertifiés par O4 (<see cref="HiddenKit.CheckO4"/>) ; une rencontre exige un instant de T_∩ ∩ [0, 1] autre
    /// que l'instant initial du pas ; un blocage, un instant de T_o ∩ [0, 1]. Repos final : O2.
    /// <para>
    /// Cas non constructible, documenté et non fabriqué (mandat §12, CT-08 reformulé) : la rencontre d'une unité
    /// consciente pendant une branche d'un pas diagonal. Le marcheur y est orienté à 45° ; la somme de Minkowski M de son
    /// emprise (opposée) et d'un occupant de dimensions entières centré sur une case est { p : n·p ≤ H(n) }, où chaque
    /// borne H additionne des supports positifs. Pour une normale d'axe, le support du marcheur vaut (a + b)/√2 ; pour une
    /// normale à 45°, √2·H vaut √2 fois une somme d'entiers positifs, plus un entier. Aucune droite d'appui de M ne passe
    /// donc par un point entier, ni n'est une droite d'ordonnée ou d'abscisse entière : une branche, qui va d'un centre
    /// de case à un autre le long d'un axe, ne peut ni effleurer M, ni s'arrêter sur son bord ; tout contact y ouvre un
    /// chevauchement, qui bloque. C'est pourquoi PA1-43 n'existe
    /// qu'avec un corps (livrable 4 §4 du LOT-1P). L'énumération complète n'en a rencontré aucun.
    /// </para>
    /// </remarks>
    [Fact]
    public void O3_O4_O6_OneStepOrdersNearAHiddenUnit_BlockingEncounterAndMaintenance_MatchTheExactOracles()
    {
        var cases = new List<Case>();
        foreach ((string mover, UnitBody moverBody) in Movers)
        {
            foreach (Direction heading in MoverHeadings)
            {
                foreach ((string occupant, UnitBody occupantBody) in Occupants)
                {
                    foreach (Direction occupantHeading in OccupantHeadings)
                    {
                        foreach ((int, int) offset in Offsets)
                        {
                            cases.Add(new Case(mover, moverBody, heading, occupant, occupantBody, occupantHeading, offset, Body: false));
                            cases.Add(new Case(mover, moverBody, heading, occupant, occupantBody, occupantHeading, offset, Body: true));
                        }
                    }
                }
            }
        }

        cases = cases.Where((_, index) => index % Stride == 0).ToList();
        var failures = new ConcurrentQueue<string>();
        var tally = new ConcurrentDictionary<string, int>();
        var watch = Stopwatch.StartNew();
        Parallel.ForEach(cases, item =>
        {
            try
            {
                Check(item, tally, failures);
            }
            catch (Exception exception)
            {
                failures.Enqueue($"{Describe(item)} : {exception.GetType().Name} {exception.Message}");
            }
        });
        watch.Stop();

        output.WriteLine($"{cases.Count} configurations, {watch.Elapsed.TotalSeconds:F1} s.");
        foreach (KeyValuePair<string, int> entry in tally.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            output.WriteLine($"{entry.Key} : {entry.Value}");
        }

        Assert.True(failures.IsEmpty, $"{failures.Count} écarts, dont :\n" + string.Join("\n", failures.Take(15)));
        foreach (string category in new[]
        {
            "conscient : refusé, révélé @Rotation", "conscient : refusé, révélé @FirstTranslation", "conscient : refusé, révélé @SecondTranslation",
            "conscient : rencontré @Rotation", "conscient : rencontré @FirstTranslation",
            "corps : rencontré @Rotation", "corps : rencontré @FirstTranslation", "corps : rencontré @SecondTranslation",
            "rencontre à un instant unique de translation", "rencontre en rotation à un angle unique (O6, sans chevauchement)",
            "maintenu par contact au repos", "rencontré puis disparu dans le pas",

            // Adapté au LOT-1T (M7-C07) : avant, « contact à l'instant initial seulement : rien » ; un contact au repos
            // initial fait désormais connaître l'occupant dès la création.
            "connu au contact dès la création : destination hors zone", "connu au contact dès la création : maintenu",
            "connu au contact dès la création : disparu dans le pas",
        })
        {
            Assert.True(tally.GetValueOrDefault(category) > 0, $"Catégorie jamais exercée : {category}.");
        }
    }

    private static string Describe(Case item) =>
        $"mobile {item.Mover} cap {item.Heading}, {(item.Body ? "corps" : "conscient")} {item.Occupant} cap {item.OccupantHeading} en ({Origin + item.Offset.Columns},{Origin + item.Offset.Rows})";

    private static void Count(ConcurrentDictionary<string, int> tally, string category) => tally.AddOrUpdate(category, 1, (_, value) => value + 1);

    private static void Check(Case item, ConcurrentDictionary<string, int> tally, ConcurrentQueue<string> failures)
    {
        GridPosition start = At(Origin, Origin);
        // 6 TU : un seul pas payable, la zone se limite aux huit voisines (planification peu coûteuse).
        BattleUnitSetup mover = Soldier("P", Origin, Origin, item.Heading, item.MoverBody, Fixed(6, 100));
        int column = Origin + item.Offset.Columns;
        int row = Origin + item.Offset.Rows;
        BattleUnitSetup occupant = item.Body
            ? Corpse("H", column, row, item.OccupantHeading, item.OccupantBody)
            : Foe("H", column, row, item.OccupantHeading, item.OccupantBody);
        Vec[] target = Shape(occupant);
        OracleRelation initial = ExactOracles.ClipRelation(Shape(mover), target);
        if (!item.Body && initial == OracleRelation.Overlap)
        {
            Count(tally, "écarté : chevauchement initial de deux conscients (refusé à la création)");
            return;
        }

        BattleCreation creation = BattleRules.Create(Walking(Map, [mover, occupant]));
        if (!creation.Succeeded)
        {
            failures.Enqueue($"{Describe(item)} : création refusée ({BattleTestData.Describe(creation.Errors)}).");
            return;
        }

        BattleState state = BattleRules.Begin(creation.State!).State;

        // Adapté au LOT-1T (M7-C07) : un soldat conscient qui touche l'occupant au repos (contact ou recouvrement d'un
        // corps) le fait connaître dès la création, par contact ; l'occupant n'est alors plus caché, ni rencontré, ni
        // révélé par blocage : il entre dans le plan du Joueur (voir CheckKnownFromTheStart).
        bool touchedAtRest = initial != OracleRelation.Separated;
        Assert.True((touchedAtRest ? "H[Contact]" : "") == Known(state), $"{Describe(item)} : connaissance initiale « {Known(state)} ».");
        int width = item.MoverBody.WidthMm;
        int depth = item.MoverBody.DepthMm;
        Rational halfWidth = Rational.Of(width, 2);
        Rational halfDepth = Rational.Of(depth, 2);
        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            GridPosition destination = start.Step(direction);
            string what = $"{Describe(item)}, pas {direction}";

            // Rotation préparatoire (A5 : le plus court ; demi-tour horaire, A7).
            int turn = (((int)direction - (int)item.Heading) % 8 + 8) % 8;
            OracleRotation? rotation = turn == 0 ? null
                : turn <= 4 ? new OracleRotation(CenterOf(start), halfWidth, halfDepth, item.Heading, 1, turn)
                : new OracleRotation(CenterOf(start), halfWidth, halfDepth, item.Heading, -1, 8 - turn);
            bool rotationMeets = rotation is not null && ExactOracles.SweepMeetsClosed(rotation, target);
            bool rotationOverlap = rotationMeets && ExactOracles.FindOverlapWitness(rotation!, target, 3) is not null;
            bool rotationContact = false;
            bool singleAngle = false;
            if (rotationMeets && !rotationOverlap)
            {
                List<OracleContact> contacts = ExactOracles.ExpectedContacts(rotation!, target);
                foreach (OracleContact contact in contacts)
                {
                    Assert.True(OracleRelation.Contact == ExactOracles.ClipRelation(rotation!.Pose(contact.Cos, contact.Sin), target), $"{what} : angle O6 non recertifié par O2.");
                }

                rotationContact = contacts.Any(contact => contact.Kind != OracleContactKind.StartPose);
                singleAngle = contacts.Any(contact => contact.Kind is OracleContactKind.CornerOnEdge or OracleContactKind.CornerOnVertex);
            }

            if (turn == 4)
            {
                var other = new OracleRotation(CenterOf(start), halfWidth, halfDepth, item.Heading, -1, 4);
                Assert.True(rotationMeets == ExactOracles.SweepMeetsClosed(other, target), $"{what} : sens du demi-tour.");
            }

            // Translations : pas orthogonal, ou deux branches par le passage A3, seul connu du plan.
            var legs = new List<(OracleInterval Closed, OracleInterval Open)>();
            GridPosition middle = direction.IsDiagonal() ? start.Step(Preferred(direction)) : destination;
            foreach ((GridPosition from, GridPosition to) in direction.IsDiagonal() ? [(start, middle), (middle, destination)] : new[] { (start, destination) })
            {
                Vec[] moving = Shape(from, width, depth, direction);
                Vec displacement = CenterOf(to) - CenterOf(from);
                (OracleInterval closed, OracleInterval open) = ExactOracles.MinkowskiTimes(moving, displacement, target);
                if (MeetsUnit(closed, afterStart: false))
                {
                    CheckO4(moving, displacement, target, closed, open);
                }

                legs.Add((closed, open));
            }

            OracleRelation rest = ExactOracles.ClipRelation(Shape(destination, width, depth, direction), target);

            WalkResult walk = BattleRules.OrderWalk(state, Id("P"), destination);
            CheckRestitution(state, walk);
            if (touchedAtRest)
            {
                CheckKnownFromTheStart(item, direction, rotationOverlap, legs, rest, walk, tally, what);
                continue;
            }

            Assert.True(walk.Accepted, $"{what} : {walk.Message}");
            WalkStepReport step = Assert.Single(walk.Steps);

            // Protocole du témoin : profondeur 12 quand la bataille rend en rotation ce que la profondeur 3 n'explique pas.
            bool deepRotation = step.RevealedByObstruction.Any(unit => unit.Portion == StepPortion.Rotation)
                || (item.Body && step.Encountered.Any(unit => unit.Portion == StepPortion.Rotation) && !rotationContact);
            if (rotationMeets && !rotationOverlap && deepRotation && ExactOracles.FindOverlapWitness(rotation!, target, 12) is not null)
            {
                rotationOverlap = true;
                rotationContact = false;
                singleAngle = false;
            }

            StepPortion? blocked = null;
            if (!item.Body)
            {
                blocked = rotationOverlap ? StepPortion.Rotation
                    : MeetsUnit(legs[0].Open, afterStart: false) ? StepPortion.FirstTranslation
                    : legs.Count > 1 && MeetsUnit(legs[1].Open, afterStart: false) ? StepPortion.SecondTranslation
                    : null;
            }

            if (blocked is not null)
            {
                Assert.False(step.Outcome.Accepted, $"{what} : pas accepté, attendu bloqué @{blocked}.");
                Assert.Equal([$"H@{blocked}"], Blocked(step));
                Assert.Equal("H[Obstruction]", Known(walk.State));
                Count(tally, $"conscient : refusé, révélé @{blocked}");
                continue;
            }

            Assert.True(step.Outcome.Accepted, $"{what} : {step.Outcome.Message}");
            StepPortion? met = rotation is not null && (rotationContact || (item.Body && rotationOverlap)) ? StepPortion.Rotation
                : MeetsUnit(legs[0].Closed, afterStart: rotation is null) ? StepPortion.FirstTranslation
                : legs.Count > 1 && MeetsUnit(legs[1].Closed, afterStart: false) ? StepPortion.SecondTranslation
                : null;
            bool maintained = met is not null && (item.Body ? rest != OracleRelation.Separated : rest == OracleRelation.Contact);
            Assert.True(
                (met is null ? [] : new[] { $"H@{met}" }).SequenceEqual(Met(step)),
                $"{what} : rencontre attendue {met?.ToString() ?? "aucune"}, rendue [{string.Join(", ", Met(step))}].");
            Assert.True(
                (maintained ? "H[Contact]" : "") == Known(walk.State),
                $"{what} : connaissance attendue {(maintained ? "H[Contact]" : "aucune")}, rendue « {Known(walk.State)} ».");

            string kind = item.Body ? "corps" : "conscient";
            if (met is null)
            {
                // Adapté au LOT-1T (M7-C07) : un contact à l'instant initial seulement suppose un contact au repos initial,
                // traité par CheckKnownFromTheStart.
                Assert.False(rotation is null && MeetsUnit(legs[0].Closed, afterStart: false), $"{what} : contact initial non connu.");
                Count(tally, $"{kind} : rien");
                continue;
            }

            Count(tally, $"{kind} : rencontré @{met}");
            Count(tally, maintained ? "maintenu par contact au repos" : "rencontré puis disparu dans le pas");
            if (met == StepPortion.Rotation && singleAngle && !item.Body)
            {
                Count(tally, "rencontre en rotation à un angle unique (O6, sans chevauchement)");
            }

            if (met != StepPortion.Rotation)
            {
                OracleInterval closed = legs[met == StepPortion.FirstTranslation ? 0 : 1].Closed;
                if (closed.Lower.CompareTo(closed.Upper) == 0 || closed.Lower.CompareTo(1) == 0)
                {
                    Count(tally, "rencontre à un instant unique de translation");
                }
            }
        }
    }

    /// <summary>
    /// Adapté au LOT-1T (M7-C07) : occupant connu par contact au repos dès la création. Le plan, établi sur la vue du
    /// Joueur qui porte l'occupant exact, coïncide avec le réel : la destination sort de la zone si l'occupant conscient
    /// bloque le pas (rotation, ou passage préféré et autre passage d'un pas diagonal) ; sinon le pas est accepté, sans
    /// rencontre (l'occupant n'était pas caché) ni obstruction, et l'occupant reste connu si et seulement si le soldat le
    /// touche encore au repos ; sinon il disparaît. Remplace, pour ces configurations, la lecture d'I3 « contact à
    /// l'instant initial seulement : rien » et ses rencontres ou blocages d'une unité cachée.
    /// </summary>
    private static void CheckKnownFromTheStart(
        Case item,
        Direction direction,
        bool rotationOverlap,
        List<(OracleInterval Closed, OracleInterval Open)> legs,
        OracleRelation rest,
        WalkResult walk,
        ConcurrentDictionary<string, int> tally,
        string what)
    {
        bool preferredBlocked = !item.Body && (rotationOverlap || MeetsUnit(legs[0].Open, afterStart: false) || (legs.Count > 1 && MeetsUnit(legs[1].Open, afterStart: false)));
        if (!walk.Accepted)
        {
            Assert.True(walk.Refusal == BattleCommandRefusal.DestinationOutsideZone, $"{what} : {walk.Message}");
            Assert.True(preferredBlocked, $"{what} : destination hors zone sans blocage prédit.");
            Count(tally, "connu au contact dès la création : destination hors zone");
            return;
        }

        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.True(step.Outcome.Accepted, $"{what} : {step.Outcome.Message}");
        if (preferredBlocked)
        {
            // Seul l'autre passage d'un pas diagonal peut contourner un occupant connu qui bloque le passage préféré.
            Assert.True(direction.IsDiagonal() && !rotationOverlap && step.Passage != Preferred(direction), $"{what} : pas accepté malgré un blocage prédit.");
            Count(tally, "connu au contact dès la création : autre passage");
        }

        bool keeps = rest != OracleRelation.Separated;
        Assert.True(Met(step).Length == 0 && Blocked(step).Length == 0, $"{what} : rencontre ou obstruction d'une unité connue.");
        Assert.True((keeps ? "H[Contact]" : "") == Known(walk.State), $"{what} : connaissance rendue « {Known(walk.State)} ».");
        Assert.True((keeps ? "" : "H") == string.Join(" ", Gone(step)), $"{what} : disparitions [{string.Join(", ", Gone(step))}].");
        Count(tally, keeps ? "connu au contact dès la création : maintenu" : "connu au contact dès la création : disparu dans le pas");
    }

    /// <summary>Passage préféré d'un pas diagonal (A3 de MEC-0003) : N pour NE et NW, E pour SE, S pour SW.</summary>
    private static Direction Preferred(Direction diagonal) => diagonal switch
    {
        Direction.NE or Direction.NW => Direction.N,
        Direction.SE => Direction.E,
        _ => Direction.S,
    };
}
