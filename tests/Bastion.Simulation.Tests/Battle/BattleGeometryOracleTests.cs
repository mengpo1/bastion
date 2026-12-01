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
/// Intégration de la classe 1 du noyau (relation statique exacte de deux emprises) dans la validation initiale,
/// confrontée aux oracles indépendants existants (1P-Q4-bis, mandat §9, critère C6) : O2 <c>ClipRelation</c>
/// (découpage exact de Sutherland–Hodgman) et, quand les deux emprises sont des pavés d'un même repère, O1
/// <c>AlignedFrameRelation</c>. Les sommets sont construits par les oracles (<c>ExactOracles.FootprintVertices</c>),
/// jamais par <c>Footprint</c> ni <c>ConvexPolygon</c>. Mode commun documenté dans <c>ExactOracles</c> : l'arithmétique
/// exacte (<c>Surd</c>, <c>Rational</c>, <c>Vec</c>) est partagée.
/// TOUT DÉSACCORD EST UNE CONDITION D'ARRÊT (§13) : ni le test ni le code ne se retouchent.
/// </summary>
/// <remarks>
/// Énumération calibrée : 5 gabarits × 8 caps pour l'unité A, 5 gabarits × 8 caps pour l'unité B, décalages de −1 à
/// 1 case en colonne et en ligne, soit 40 × 40 × 9 = 14 400 paires, chacune créée par <see cref="BattleRules.Create"/>.
/// Critères : T1K-49, T1K-70, T1K-71 (parties statiques) ; CT-08 (lemme L, C2).
/// </remarks>
public class BattleGeometryOracleTests(ITestOutputHelper output)
{
    private static readonly (int Width, int Depth)[] Templates = [(600, 600), (1200, 600), (1500, 600), (1600, 1600), (2400, 600)];

    private const int CellWidth = 1500;

    private sealed record Placement(int Width, int Depth, Direction Heading, int Column, int Row)
    {
        public Vec[] Vertices { get; } = ExactOracles.FootprintVertices(
            new Vec((Rational)((long)Column * CellWidth), (Rational)((long)Row * CellWidth)),
            Rational.Of(Width, 2),
            Rational.Of(Depth, 2),
            Heading);

        public UnitBody Body { get; } = new(Width, Depth, 1800m);

        public override string ToString() => $"{Width}×{Depth} {Heading} en ({Column},{Row})";
    }

    [Fact]
    public void ClassOne_ValidationDecisionAgreesWithO2AndO1_OverTheCalibratedEnumeration()
    {
        var clock = Stopwatch.StartNew();

        // Carte 5 × 5 sans obstacle : A au centre (2,2), B dans les neuf cases de (1,1) à (3,3). La plus grande portée
        // d'une emprise est 1 237 mm (2 400 × 600 en diagonale), inférieure aux 2 250 mm qui séparent une case
        // intérieure du bord : la carte ne refuse rien.
        TacticalMap map = OpenMap(5, 5);
        var anchors = new List<Placement>();
        var others = new List<Placement>();
        foreach ((int width, int depth) in Templates)
        {
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                anchors.Add(new Placement(width, depth, heading, 2, 2));
                for (int dc = -1; dc <= 1; dc++)
                {
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        others.Add(new Placement(width, depth, heading, 2 + dc, 2 + dr));
                    }
                }
            }
        }

        long total = (long)anchors.Count * others.Count;
        Assert.InRange(total, 10_000, 15_000);

        var failures = new ConcurrentQueue<string>();
        long overlaps = 0;
        long contacts = 0;
        long separated = 0;
        long alignedFrame = 0;
        Parallel.ForEach(anchors, a =>
        {
            long localOverlaps = 0;
            long localContacts = 0;
            long localSeparated = 0;
            long localAligned = 0;
            foreach (Placement b in others)
            {
                BattleCreation creation = BattleRules.Create(Scenario(
                    map,
                    [
                        new BattleUnitSetup(Id("A"), Side.Player, UnitCondition.ConsciousFit, Posture.Standing, At(a.Column, a.Row), a.Heading, a.Body, Profile(60, 100)),
                        new BattleUnitSetup(Id("B"), Side.Hostile, UnitCondition.ConsciousUnfit, Posture.Standing, At(b.Column, b.Row), b.Heading, b.Body, Profile(60, 100)),
                    ]));

                bool refused = creation.State is null;
                bool onlyOverlapError = creation.Errors.Count == 1
                    && creation.Errors[0].Code == BattleSetupErrorCode.ConsciousUnitsOverlap
                    && creation.Errors[0].Units.Select(unit => unit.Value).SequenceEqual(["A", "B"]);
                if (refused != (creation.Errors.Count > 0) || (refused && !onlyOverlapError))
                {
                    failures.Enqueue($"A {a}, B {b} : résultat inattendu : {Describe(creation.Errors)}");
                    continue;
                }

                OracleRelation clip = ExactOracles.ClipRelation(a.Vertices, b.Vertices);
                if (ExactOracles.CommonBoxFrame(a.Vertices, b.Vertices) is bool frame)
                {
                    localAligned++;
                    OracleRelation aligned = ExactOracles.AlignedFrameRelation(a.Vertices, b.Vertices, frame);
                    if (aligned != clip)
                    {
                        failures.Enqueue($"A {a}, B {b} : oracles en désaccord, O1 {aligned}, O2 {clip}");
                    }
                }

                if (refused != (clip == OracleRelation.Overlap))
                {
                    failures.Enqueue($"A {a}, B {b} : validation {(refused ? "refus" : "admission")}, O2 {clip}");
                }

                switch (clip)
                {
                    case OracleRelation.Overlap:
                        localOverlaps++;
                        break;
                    case OracleRelation.Contact:
                        localContacts++;

                        // Lemme L (C2) : un contact sans chevauchement n'existe qu'entre deux emprises orientées N, E, S ou W.
                        if (!ExactOracles.IsAligned(a.Heading) || !ExactOracles.IsAligned(b.Heading))
                        {
                            failures.Enqueue($"lemme L : contact entre A {a} et B {b}, dont un cap diagonal");
                        }

                        break;
                    default:
                        localSeparated++;
                        break;
                }
            }

            Interlocked.Add(ref overlaps, localOverlaps);
            Interlocked.Add(ref contacts, localContacts);
            Interlocked.Add(ref separated, localSeparated);
            Interlocked.Add(ref alignedFrame, localAligned);
        });
        clock.Stop();

        output.WriteLine(
            $"Oracle classe 1 : {total} paires ({anchors.Count} × {others.Count}) ; chevauchements {overlaps}, contacts {contacts}, "
            + $"séparations {separated} ; O1 applicable à {alignedFrame} paires ; durée {clock.Elapsed.TotalSeconds:F2} s.");
        Assert.True(failures.IsEmpty, $"ARRÊT : {failures.Count} désaccord(s). " + string.Join(" | ", failures.Take(5)));

        // L'énumération n'est pas vide de sens : elle contient des contacts exacts, des chevauchements et des séparations.
        Assert.Equal(total, overlaps + contacts + separated);
        Assert.True(contacts > 0 && overlaps > 0 && separated > 0, $"contacts {contacts}, chevauchements {overlaps}, séparations {separated}");
    }
}
