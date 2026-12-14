// Expériences isolées de l'étude « Prise d'angle et exposition tactique » (docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION.md).
// Ce fichier N'EST PAS une partie du moteur ni de la suite de tests du dépôt : run.sh le copie, le temps d'une exécution,
// dans un arbre de travail jetable du code de T1 (PR nº 49), puis supprime cet arbre. Le penché n'existe pas dans le
// moteur : il est modélisé ici, à titre d'essai, par des points et des volumes décalés. Ce qui est croisé : chaque compte
// d'exposition est fait deux fois, avec l'œil et les 18 points du moteur (Perception.Eye, Exposure.Points, SightGeometry)
// et avec ceux des oracles indépendants des tests de T1 (ObservationOracle.Eye, ExposureOracle.Points, LineIsClear), le
// même décalage de penché étant ajouté de part et d'autre ; les deux comptes doivent être égaux. Pour les vues, les points
// visés penchés sont construits ici une seule fois et seuls l'œil, le champ, la portée et la ligne sont croisés. Les seuils
// d'E-01 viennent du moteur et sont contrôlés par un calcul analytique.
using System.Text;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Battle;
using Bastion.Simulation.Tests.Movement.Geometry;
using EPoint = Bastion.Simulation.Movement.Geometry.Point3;
using OPoint = Bastion.Simulation.Tests.Battle.Point3;
using ObservationScenario = Bastion.Simulation.Tests.Battle.ObservationScenario;

namespace Bastion.Simulation.Tests.Experiences;

/// <summary>
/// Modèle d'essai d'un penché : l'œil se décale de <paramref name="EyeLateralMm"/> le long de la droite de l'orientation
/// (signe : + à droite, − à gauche) ; la partie haute du volume, au-dessus de BottomNum/BottomDen de la hauteur, de largeur
/// <paramref name="BoxWidthMm"/> et de la profondeur du volume, se décale de <paramref name="BoxShiftMm"/>.
/// </summary>
internal sealed record LeanModel(string Name, int EyeLateralMm, int BoxShiftMm, int BoxWidthMm, int BottomNum, int BottomDen)
{
    public static LeanModel HeadShoulders { get; } = new("tête et épaules", 600, 450, 600, 2, 3);

    public static LeanModel HeadOnly { get; } = new("tête seule", 600, 600, 300, 5, 6);

    public static LeanModel StudyV1 { get; } = new("version 1 de l'étude", 600, 600, 600, 2, 3);

    public static LeanModel Torso { get; } = new("buste (moitié haute)", 600, 450, 600, 1, 2);

    public LeanModel Side(int sign) => this with { EyeLateralMm = sign * EyeLateralMm, BoxShiftMm = sign * BoxShiftMm };

    public Rational Bottom(int heightMm) => Rational.Of((long)heightMm * BottomNum, BottomDen);
}

public sealed class LeanExperiments
{
    private const int Cell = 1500;
    private static readonly UnitProfile P = ObservationScenario.Profile("fantassin");
    private static readonly StringBuilder Report = new();

    // ---------------------------------------------------------------- géométrie du moteur

    private static Vec EngineOffset(Direction o, Rational lateral, Rational forward)
    {
        (Vec f, Vec r) = Footprint.Frame(o);
        return (r * (Surd)lateral) + (f * (Surd)forward);
    }

    private static EPoint EngineEye(GridPosition c, Direction o, Posture po, LeanModel? lean)
    {
        EPoint eye = Perception.Eye(c, o, P.ShapeOf(po), Cell);
        if (lean is null)
        {
            return eye;
        }

        Vec at = new Vec(eye.X, eye.Y) + EngineOffset(o, lean.EyeLateralMm, 0);
        return new EPoint(at.X, at.Y, eye.Z);
    }

    private static EPoint[] EnginePoints(GridPosition c, Direction o, Posture po, LeanModel? lean)
    {
        UnitBody body = P.ShapeOf(po).Body;
        EPoint[] points = Exposure.Points(c, o, po, body, P.Prone.EyeHeightMm, Cell);
        if (lean is null || po == Posture.Prone)
        {
            return points;
        }

        Vec center = UnitFootprints.Center(c, Cell);
        Rational bottom = lean.Bottom(body.HeightMm);
        var result = new EPoint[points.Length];
        for (int i = 0; i < points.Length; i++)
        {
            int band = (i % 3) - 1;
            EPoint p = points[i];
            if (p.Z.CompareTo(bottom) >= 0)
            {
                Vec at = center + EngineOffset(o, lean.BoxShiftMm + Rational.Of(band * (long)lean.BoxWidthMm, 3), 0);
                result[i] = new EPoint(at.X, at.Y, p.Z);
            }
            else
            {
                result[i] = p;
            }
        }

        return result;
    }

    /// <summary>Points visés (M7-C02) d'une unité penchée : dessus et coins du dessus suivent la partie haute ; mi-hauteur inchangée.</summary>
    private static EPoint[] EngineAims(GridPosition c, Direction o, Posture po, LeanModel? lean)
    {
        UnitBody body = P.ShapeOf(po).Body;
        Vec center = UnitFootprints.Center(c, Cell);
        Rational top = body.HeightMm;
        Rational shift = lean?.BoxShiftMm ?? 0;
        Rational half = Rational.Of(lean?.BoxWidthMm ?? body.WidthMm, 2);
        Rational halfDepth = Rational.Of(body.DepthMm, 2);
        var aims = new List<EPoint>();
        Vec topCenter = center + EngineOffset(o, shift, 0);
        aims.Add(new EPoint(topCenter.X, topCenter.Y, top));
        aims.Add(new EPoint(center.X, center.Y, Rational.Of(body.HeightMm, 2)));
        foreach ((int a, int b) in new[] { (1, 1), (1, -1), (-1, -1), (-1, 1) })
        {
            Vec at = center + EngineOffset(o, shift + (a * half), b * halfDepth);
            aims.Add(new EPoint(at.X, at.Y, top));
        }

        return [.. aims];
    }

    // ---------------------------------------------------------------- géométrie de l'oracle (indépendante)

    private static Vec OracleOffset(Direction o, Rational lateral, Rational forward)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)o);
        return ExactOracles.Rotate(new Vec(lateral, -forward), cos, sin);
    }

    private static ObservedUnit Observed(GridPosition c, Direction o, Posture po)
    {
        UnitBody body = P.ShapeOf(po).Body;
        return new ObservedUnit(new UnitId("essai"), Side.Player, UnitCondition.ConsciousFit, po, c, o,
            (int)body.WidthMm, (int)body.DepthMm, (int)body.HeightMm, P, (int)body.ForwardOffsetMm);
    }

    /// <summary>Œil de l'oracle d'observation de T1, plus le décalage latéral du penché.</summary>
    private static OPoint OracleEye(TacticalMap map, GridPosition c, Direction o, Posture po, LeanModel? lean)
    {
        OPoint eye = new ObservationOracle(map).Eye(Observed(c, o, po));
        Vec at = new Vec(eye.X, eye.Y) + OracleOffset(o, lean?.EyeLateralMm ?? 0, 0);
        return new OPoint(at.X, at.Y, eye.Z);
    }

    /// <summary>
    /// Points de l'oracle d'exposition de T1 (couché compris : longueur et hauteur de l'œil couché), puis, debout ou à genou,
    /// translation latérale des points de la partie haute : de ±L/3 (corps neutre) à décalage ± largeur/3 (boîte penchée).
    /// </summary>
    private static OPoint[] OraclePoints(TacticalMap map, GridPosition c, Direction o, Posture po, LeanModel? lean)
    {
        UnitBody body = P.ShapeOf(po).Body;
        // Ordre des points de l'oracle au commit 35b60ac : tranche après tranche, bandes −1, 0, +1 (sa documentation ne
        // garantit pas cet ordre ; il est vérifié ici par l'égalité des comptes, tranche haute comprise).
        List<OPoint> points = ExposureOracle.Points(new ObservationOracle(map), Observed(c, o, po), P.Prone.EyeHeightMm);
        if (lean is null || po == Posture.Prone)
        {
            return [.. points];
        }

        Surd bottom = (Surd)lean.Bottom(body.HeightMm);
        var result = new OPoint[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            int band = (i % 3) - 1;
            OPoint p = points[i];
            if (p.Z.CompareTo(bottom) >= 0)
            {
                Rational delta = lean.BoxShiftMm + Rational.Of(band * (long)lean.BoxWidthMm, 3) - Rational.Of(band * (long)body.WidthMm, 3);
                Vec at = new Vec(p.X, p.Y) + OracleOffset(o, delta, 0);
                result[i] = new OPoint(at.X, at.Y, p.Z);
            }
            else
            {
                result[i] = p;
            }
        }

        return result;
    }

    private static OPoint ToOracle(EPoint p) => new(p.X, p.Y, (Surd)p.Z);

    // ---------------------------------------------------------------- comptes croisés

    private static int Exposed(TacticalMap map, EPoint eye, EPoint[] engine, OPoint oEye, OPoint[] oracle)
    {
        SightGeometry sight = SightGeometry.Of(map);
        var check = new ObservationOracle(map);
        int byEngine = engine.Count(p => !sight.IsBlocked(eye, p));
        int byOracle = oracle.Count(p => check.LineIsClear(oEye, p));
        Assert.Equal(byOracle, byEngine);
        return byEngine;
    }

    /// <summary>Exposition de la cible (posture, penché) pour le tireur (posture, penché), croisée moteur et oracle.</summary>
    private static int Exposure2(
        TacticalMap map,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) shooter,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) target) =>
        Exposed(
            map,
            EngineEye(shooter.C, shooter.O, shooter.Po, shooter.L),
            EnginePoints(target.C, target.O, target.Po, target.L),
            OracleEye(map, shooter.C, shooter.O, shooter.Po, shooter.L),
            OraclePoints(map, target.C, target.O, target.Po, target.L));

    /// <summary>Vue (M7-C06) : un point visé dans le champ de 90°, à 18 m, par une ligne dégagée ; moteur et oracle.</summary>
    private static bool Sees(
        TacticalMap map,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) observer,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) target)
    {
        SightGeometry sight = SightGeometry.Of(map);
        var check = new ObservationOracle(map);
        EPoint eye = EngineEye(observer.C, observer.O, observer.Po, observer.L);
        EPoint[] aims = EngineAims(target.C, target.O, target.Po, target.L);
        bool byEngine = aims.Any(p => SightGeometry.InField(observer.O, 90, eye, p) && SightGeometry.InRange(eye, p, 18000) && !sight.IsBlocked(eye, p));
        OPoint oEye = OracleEye(map, observer.C, observer.O, observer.Po, observer.L);
        bool byOracle = aims.Select(ToOracle).Any(p =>
            ObservationOracle.InField(observer.O, 90, p.X - oEye.X, p.Y - oEye.Y)
            && ObservationOracle.InRange(oEye, p, 18000)
            && check.LineIsClear(oEye, p));
        Assert.Equal(byOracle, byEngine);
        return byEngine;
    }

    private static void Log(string line)
    {
        lock (Report)
        {
            Report.AppendLine(line);
            string? path = Environment.GetEnvironmentVariable("BASTION_EXPERIENCES_OUT");
            if (path is not null)
            {
                File.AppendAllText(path, line + Environment.NewLine);
            }
        }
    }

    private static readonly GridPosition P3At = new(5, 5);
    private static readonly GridPosition H3At = new(12, 7);

    // ================================================================ R6 : seuils exacts du cas A

    /// <summary>
    /// Seuil analytique (oracle indépendant de toute ligne de vue) : plus petit décalage entier L de l'œil de P3, en (5,5)
    /// face à l'est, pour lequel la droite vers le point (xt, yt) passe au sud de l'angle sud-ouest de la ferme (8 250 ;
    /// 8 250) ou le frôle : y(8 250) ≥ 8 250, soit 7 500 + L ≥ (8 250 (xt − 7 500) − 750 yt) / (xt − 8 250).
    /// </summary>
    private static long AnalyticThreshold(Surd xt, Surd yt)
    {
        Surd bound = ((8250 * (xt - 7500)) - (750 * yt)) / (xt - 8250);
        long l = 0;
        while (((Surd)(7500 + l)).CompareTo(bound) < 0)
        {
            l++;
        }

        return l;
    }

    [Fact]
    public void R6_SeuilsDuCasA()
    {
        TacticalMap map = ObservationScenario.Map();
        SightGeometry sight = SightGeometry.Of(map);
        EPoint[] h3 = EnginePoints(H3At, Direction.W, Posture.Standing, null);
        Log("== Cas A sans penché : P3 debout face à l'est, colonnes 2 à 5 de la ligne 5, puis (5,6)");
        var expected = new Dictionary<GridPosition, (int, int)>
        {
            [new GridPosition(2, 5)] = (14, 17),
            [new GridPosition(3, 5)] = (10, 10),
            [new GridPosition(4, 5)] = (0, 0),
            [new GridPosition(5, 5)] = (0, 0),
            [new GridPosition(5, 6)] = (18, 18),
        };
        foreach ((GridPosition cell, (int, int) values) in expected)
        {
            int outgoing = Exposure2(map, (cell, Direction.E, Posture.Standing, null), (H3At, Direction.W, Posture.Standing, null));
            int incoming = Exposure2(map, (H3At, Direction.W, Posture.Standing, null), (cell, Direction.E, Posture.Standing, null));
            Log($"P3 en {cell} : P3 → H3 {outgoing}/18 ; H3 → P3 {incoming}/18");
            Assert.Equal(values, (outgoing, incoming));
        }

        Log("== R6 — seuils du cas A : plus petit décalage L (mm) de l'œil de P3 en (5,5) face à l'est, par point de H3");
        var thresholds = new int?[h3.Length];
        for (int i = 0; i < h3.Length; i++)
        {
            int? first = null;
            for (int l = 0; l <= 750; l++)
            {
                bool clear = !sight.IsBlocked(EngineEye(P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = l }), h3[i]);
                if (clear && first is null)
                {
                    first = l;
                }

                // Monotonie : une fois visible, le point le reste jusqu'au bord de la case.
                Assert.True(first is null || clear, $"point {i} : visible à {first}, masqué à {l}");
            }

            thresholds[i] = first;
            long analytic = AnalyticThreshold(h3[i].X, h3[i].Y);
            if (first is int seen)
            {
                Assert.Equal(analytic, seen);
            }
            else
            {
                // Jamais visible : masqué par un autre obstacle que l'angle de la ferme, à identifier par l'oracle.
                var check = new ObservationOracle(map);
                string? blocker = check.FirstBlocker(OracleEye(map, P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = 750 }), ToOracle(h3[i]));
                Assert.Equal("bloc (10,6)", blocker);
            }

            Log($"tranche {i / 3} (z = {h3[i].Z}), bande {(i % 3) - 1} (y = {h3[i].Y}) : seuil {(first?.ToString() ?? "jamais (caisse (10,6))")}, analytique {analytic}");
        }

        Assert.Equal([562, 577, 593], thresholds.Where(t => t is not null).Select(t => t!.Value).Distinct().Order().ToArray());
        foreach (int l in new[] { 547, 548, 561, 562, 576, 577, 592, 593, 600, 750 })
        {
            int count = Exposure2(map, (P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = l }), (H3At, Direction.W, Posture.Standing, null));
            bool sees = Sees(map, (P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = l }), (H3At, Direction.W, Posture.Standing, null));
            Log($"L = {l} : exposition de H3 {count}/18 ; P3 voit H3 : {sees}");
            int expectedCount = l < 562 ? 0 : l < 577 ? 6 : l < 593 ? 8 : 10;
            Assert.Equal((expectedCount, l >= 548), (count, sees));
        }

        // À 548 mm, le seul point visé de H3 visible est son coin sud-ouest du dessus (17 700 ; 10 800 ; 1 800).
        EPoint eye548 = EngineEye(P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = 548 });
        EPoint[] visible = [.. EngineAims(H3At, Direction.W, Posture.Standing, null).Where(p => !sight.IsBlocked(eye548, p))];
        Log($"L = 548 : points visés de H3 visibles : {string.Join(" ", visible.Select(p => $"({p.X} ; {p.Y} ; {p.Z})"))}");
        Assert.Single(visible);
        Assert.Equal("(17700 ; 10800 ; 1800)", $"({visible[0].X} ; {visible[0].Y} ; {visible[0].Z})");

        Assert.Equal(0, Exposure2(map, (P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = 561 }), (H3At, Direction.W, Posture.Standing, null)));
        Assert.Equal(10, Exposure2(map, (P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders with { EyeLateralMm = 593 }), (H3At, Direction.W, Posture.Standing, null)));
    }

    // ================================================================ R6 : muret du potager, carte originale

    [Fact]
    public void R6_MuretDeLaCarteOriginale()
    {
        TacticalMap map = ObservationScenario.Map();
        Log("== R6 — muret du potager (cases (12..15,2), 1 000 mm), carte originale de la touche 0");
        var soldier = new GridPosition(13, 1);
        var h1 = new GridPosition(14, 5);
        var results = new Dictionary<(Posture, Posture), (int Out, int In)>();
        foreach (Posture s in new[] { Posture.Standing, Posture.Kneeling, Posture.Prone })
        {
            foreach (Posture t in new[] { Posture.Standing, Posture.Kneeling, Posture.Prone })
            {
                int out_ = Exposure2(map, (soldier, Direction.S, s, null), (h1, Direction.N, t, null));
                int in_ = Exposure2(map, (h1, Direction.N, t, null), (soldier, Direction.S, s, null));
                Log($"soldat (13,1) face au sud {s} / Hostile (14,5) face au nord {t} : soldat → Hostile {out_}/18 ; Hostile → soldat {in_}/18");
                results[(s, t)] = (out_, in_);
            }
        }

        // Valeurs constatées, croisées moteur et oracle à chaque mesure.
        Assert.Equal((18, 9), results[(Posture.Standing, Posture.Standing)]);
        Assert.Equal((18, 9), results[(Posture.Standing, Posture.Kneeling)]);
        Assert.Equal((18, 3), results[(Posture.Standing, Posture.Prone)]);
        Assert.Equal((9, 3), results[(Posture.Kneeling, Posture.Standing)]);
        Assert.Equal((3, 3), results[(Posture.Kneeling, Posture.Kneeling)]);
        Assert.Equal((0, 0), results[(Posture.Kneeling, Posture.Prone)]);
        Assert.Equal((0, 0), results[(Posture.Prone, Posture.Standing)]);
        Assert.Equal((0, 0), results[(Posture.Prone, Posture.Kneeling)]);
        Assert.Equal((0, 0), results[(Posture.Prone, Posture.Prone)]);

        // Exigence de M8-C04 : derrière le muret, une cible à genou est moins exposée qu'une cible debout.
        Assert.True(results[(Posture.Kneeling, Posture.Standing)].In < results[(Posture.Standing, Posture.Standing)].In);
    }

    // ================================================================ R1, cas C : modèles de volume penché et réciprocité

    [Fact]
    public void R1_R3_ReciprociteSelonLeVolume()
    {
        TacticalMap map = ObservationScenario.Map();
        Log("== R1 / cas C — P3 (5,5) face à l'est penché à droite (sud) contre H3 (12,7) face à l'ouest");
        foreach (Posture po in new[] { Posture.Standing, Posture.Kneeling })
        {
            foreach (LeanModel model in new[] { LeanModel.HeadShoulders, LeanModel.HeadOnly, LeanModel.Torso, LeanModel.StudyV1 })
            {
                var p3 = (P3At, Direction.E, po, (LeanModel?)model);
                var h3 = (H3At, Direction.W, Posture.Standing, (LeanModel?)null);
                int o = Exposure2(map, p3, h3);
                int i = Exposure2(map, h3, p3);
                bool seesOut = Sees(map, p3, h3);
                bool seesIn = Sees(map, h3, p3);
                Log($"{po}, {model.Name} : P3 → H3 {o}/18, P3 voit H3 {seesOut} ; H3 → P3 {i}/18, H3 voit P3 {seesIn}");
                int expectedIn = model == LeanModel.StudyV1 ? 4 : model == LeanModel.Torso ? 3 : 2;
                Assert.Equal((po == Posture.Standing ? 10 : 8, expectedIn, true, true), (o, i, seesOut, seesIn));
                Assert.True(TopExposure(map, h3, p3) > 0); // M8-C04 : la tête de P3, dont l'œil dépasse, est exposée
            }
        }

        var lean = (P3At, Direction.E, Posture.Standing, (LeanModel?)LeanModel.HeadShoulders);
        var target = (H3At, Direction.W, Posture.Standing, (LeanModel?)null);
        Assert.Equal(10, Exposure2(map, lean, target));
        Assert.True(Sees(map, target, lean));
        Assert.Equal(2, Exposure2(map, target, lean));
        Assert.Equal(4, Exposure2(map, target, (P3At, Direction.E, Posture.Standing, (LeanModel?)LeanModel.StudyV1)));
    }

    // ================================================================ Généralité : un angle de bâtiment, toutes les cibles d'un quadrant

    [Fact]
    public void General_AngleDeBatiment()
    {
        // Bâtiment de 3 000 mm, colonnes 8 et 9, lignes 2 à 9 ; tireur en (7,9) contre la façade ouest, face à l'est,
        // penché à droite (au sud) ; cibles debout, face à l'ouest, sur toutes les cases des colonnes 10 à 19, lignes 10 à 19.
        // Une cible gagnée est tirable telle quelle si le tireur la voit, sinon seulement sur la connaissance d'un tiers
        // (M8-C03) ; dans les deux cas le tir part face à l'est, sans rotation. Le champ et la portée sont comptés à part.
        var builder = new TacticalMapBuilder(20, 20, 1500m);
        for (int col = 8; col <= 9; col++)
        {
            for (int row = 2; row <= 9; row++)
            {
                builder.Block(new GridPosition(col, row));
            }
        }

        TacticalMap map = builder.Build();
        var at = new GridPosition(7, 9);
        Log("== Généralité — angle sud-ouest d'un bâtiment, tireur en (7,9) face à l'est, 100 cibles debout des colonnes 10 à 19, lignes 10 à 19");
        foreach ((LeanModel model, Posture po) in new[] { (LeanModel.HeadShoulders, Posture.Standing), (LeanModel.HeadShoulders, Posture.Kneeling), (LeanModel.Torso, Posture.Standing) })
        {
            int neutral = 0, gained = 0, seen = 0, outOfField = 0, outOfRange = 0;
            int sumOut = 0, sumIn = 0, sumOutSeen = 0, sumInSeen = 0, noRiposte = 0, noHead = 0, targetSees = 0;
            foreach (int col in Enumerable.Range(10, 10))
            {
                foreach (int row in Enumerable.Range(10, 10))
                {
                    var target = (new GridPosition(col, row), Direction.W, Posture.Standing, (LeanModel?)null);
                    if (Exposure2(map, (at, Direction.E, po, null), target) > 0)
                    {
                        neutral++;
                        continue;
                    }

                    var shooter = (at, Direction.E, po, (LeanModel?)model);
                    int outgoing = Exposure2(map, shooter, target);
                    if (outgoing == 0)
                    {
                        continue;
                    }

                    // Cible gagnée par le seul penché : exposition, riposte et tête du tireur, sur toutes.
                    gained++;
                    int incoming = Exposure2(map, target, shooter);
                    sumOut += outgoing;
                    sumIn += incoming;
                    noRiposte += incoming == 0 ? 1 : 0;
                    noHead += TopExposure(map, target, shooter) == 0 ? 1 : 0;
                    targetSees += Sees(map, target, shooter) ? 1 : 0;
                    if (Sees(map, shooter, target))
                    {
                        seen++;
                        sumOutSeen += outgoing;
                        sumInSeen += incoming;
                        continue;
                    }

                    // Non vue : hors du champ de 90°, ou dans le champ mais au-delà de 18 m (tous les points visés).
                    EPoint eye = EngineEye(at, Direction.E, po, model);
                    EPoint[] aims = EngineAims(target.Item1, target.Item2, target.Item3, null);
                    bool inField = aims.Any(p => SightGeometry.InField(Direction.E, 90, eye, p));
                    bool inRange = aims.Any(p => SightGeometry.InRange(eye, p, 18000));
                    outOfField += inField ? 0 : 1;
                    outOfRange += inField && !inRange ? 1 : 0;
                }
            }

            string mean(int sum, int n) => n == 0 ? "—" : $"{(double)sum / n:0.00}";
            Log($"{model.Name}, {po} : visables sans penché {neutral} ; gagnées par le penché {gained}, dont vues {seen}, non vues hors du champ {outOfField}, non vues dans le champ au-delà de 18 m {outOfRange}");
            Log($"  sur les {gained} gagnées : exposition moyenne de la cible {mean(sumOut, gained)}/18, du tireur penché {mean(sumIn, gained)}/18 ; sans riposte possible {noRiposte} ; sans point exposé dans la tranche de la tête {noHead} ; elles voient le tireur sans tourner {targetSees}");
            Log($"  sur les {seen} vues : exposition moyenne de la cible {mean(sumOutSeen, seen)}/18, du tireur penché {mean(sumInSeen, seen)}/18");
            Assert.Equal(0, noRiposte);
            Assert.Equal(0, noHead); // M8-C04 : un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête
            Assert.Equal((36, 51, 36), (neutral, gained, seen));
            Assert.Equal((0, 15), (outOfField, outOfRange)); // non vues : toutes dans le champ, au-delà de 18 m
        }
    }

    /// <summary>Points exposés de la tranche haute (tête, M8-C04), croisés moteur et oracle.</summary>
    private static int TopExposure(
        TacticalMap map,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) shooter,
        (GridPosition C, Direction O, Posture Po, LeanModel? L) target) =>
        Exposed(
            map,
            EngineEye(shooter.C, shooter.O, shooter.Po, shooter.L),
            EnginePoints(target.C, target.O, target.Po, target.L)[15..],
            OracleEye(map, shooter.C, shooter.O, shooter.Po, shooter.L),
            OraclePoints(map, target.C, target.O, target.Po, target.L)[15..]);

    // ================================================================ R6 : cas B, P4 à genou derrière sa caisse

    [Fact]
    public void R6_CasB_CaisseDeP4()
    {
        TacticalMap map = ObservationScenario.Map();
        var p4 = new GridPosition(1, 7);
        var h3 = (H3At, Direction.W, Posture.Standing, (LeanModel?)null);
        Log("== R6 — cas B : P4 (1,7) face à l'est derrière la caisse (2,7) de 1 300 mm, contre H3 (12,7) debout face à l'ouest");
        int kOut = Exposure2(map, (p4, Direction.E, Posture.Kneeling, null), h3);
        int kIn = Exposure2(map, h3, (p4, Direction.E, Posture.Kneeling, null));
        int sOut = Exposure2(map, (p4, Direction.E, Posture.Standing, null), h3);
        int sIn = Exposure2(map, h3, (p4, Direction.E, Posture.Standing, null));
        Log($"à genou : P4 → H3 {kOut}/18 ; H3 → P4 {kIn}/18 — debout : P4 → H3 {sOut}/18 ; H3 → P4 {sIn}/18");
        Assert.Equal((0, 0, 18, 6), (kOut, kIn, sOut, sIn));
        foreach (int side in new[] { 1, -1 })
        {
            var leaned = (p4, Direction.E, Posture.Kneeling, (LeanModel?)LeanModel.HeadShoulders.Side(side));
            int o = Exposure2(map, leaned, h3);
            int i = Exposure2(map, h3, leaned);
            Log($"à genou penché {(side > 0 ? "à droite" : "à gauche")} : P4 → H3 {o}/18 ; H3 → P4 {i}/18");
            Assert.Equal((0, 0), (o, i));
        }

        // Hauteur d'œil à genou nécessaire (œil seul relevé, au centre de la case) ; moteur et oracle.
        var expected = new Dictionary<int, int> { [1200] = 0, [1300] = 6, [1350] = 9, [1400] = 12, [1500] = 18 };
        EPoint baseEye = EngineEye(p4, Direction.E, Posture.Kneeling, null);
        OPoint baseOracle = OracleEye(map, p4, Direction.E, Posture.Kneeling, null);
        foreach ((int height, int value) in expected)
        {
            int n = Exposed(
                map,
                baseEye with { Z = height },
                EnginePoints(H3At, Direction.W, Posture.Standing, null),
                baseOracle with { Z = (Surd)(Rational)height },
                OraclePoints(map, H3At, Direction.W, Posture.Standing, null));
            Log($"œil à {height} mm : P4 → H3 {n}/18");
            Assert.Equal(value, n);
        }
    }

    // ================================================================ R1 : volume penché, cases voisines, murs, diagonales

    private static ConvexPolygon UpperBox(GridPosition c, Direction o, Posture po, LeanModel lean, Rational shift)
    {
        UnitBody body = P.ShapeOf(po).Body;
        Vec center = UnitFootprints.Center(c, Cell);
        Rational a = Rational.Of(lean.BoxWidthMm, 2);
        Rational b = Rational.Of(body.DepthMm, 2);
        return new ConvexPolygon(new[] { (1, 1), (1, -1), (-1, -1), (-1, 1) }
            .Select(corner => center + EngineOffset(o, shift + (corner.Item1 * a), corner.Item2 * b)).ToArray());
    }

    private static ConvexPolygon WallSlab(GridPosition c, Direction edge)
    {
        Rational x = (long)c.Column * Cell;
        Rational y = (long)c.Row * Cell;
        Rational h = Rational.Of(Cell, 2);
        Rational t = Rational.Of(WallType.Standard.ThicknessMm, 2);
        (Rational minX, Rational minY, Rational maxX, Rational maxY) = edge switch
        {
            Direction.E => (x + h - t, y - h, x + h + t, y + h),
            Direction.W => (x - h - t, y - h, x - h + t, y + h),
            Direction.S => (x - h, y + h - t, x + h, y + h + t),
            Direction.N => (x - h, y - h - t, x + h, y - h + t),
            _ => throw new ArgumentOutOfRangeException(nameof(edge)),
        };
        return new ConvexPolygon([new Vec(minX, minY), new Vec(maxX, minY), new Vec(maxX, maxY), new Vec(minX, maxY)]);
    }

    [Fact]
    public void R1_VolumePencheDansLaCase()
    {
        var c = new GridPosition(5, 5);
        Vec center = UnitFootprints.Center(c, Cell);
        Log("== R1 — volume penché (tête et épaules) : débord maximal depuis le centre de la case, murs d'arête touchés, voisins");
        int proneConflicts = 0;
        int proneValid = 0;
        foreach (LeanModel model in new[] { LeanModel.HeadShoulders, LeanModel.HeadOnly, LeanModel.StudyV1 })
        {
            Surd worst = Surd.Zero;
            foreach (Direction o in Enum.GetValues<Direction>())
            {
                foreach (int side in new[] { 1, -1 })
                {
                    LeanModel lean = model.Side(side);
                    ConvexPolygon box = UpperBox(c, o, Posture.Standing, lean, lean.BoxShiftMm);
                    foreach (Vec v in box.Vertices)
                    {
                        Surd dx = v.X - center.X;
                        Surd dy = v.Y - center.Y;
                        worst = Surd.Max(worst, Surd.Max(dx.Sign < 0 ? -dx : dx, dy.Sign < 0 ? -dy : dy));
                    }

                    if (model == LeanModel.HeadShoulders)
                    {
                        // Murs d'arête : chevauchement à l'arrivée, et balayage de la translation depuis le neutre.
                        ConvexPolygon neutral = UpperBox(c, o, Posture.Standing, lean, 0);
                        Vec move = EngineOffset(o, lean.BoxShiftMm, 0);
                        var touched = new List<string>();
                        foreach (Direction edge in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
                        {
                            ConvexPolygon wall = WallSlab(c, edge);
                            bool end = UnitFootprints.Overlap(box, wall);
                            bool swept = ContactGeometry.Translate(neutral, move, wall).Overlaps;
                            Assert.Equal(end, swept); // rien entre le neutre et le penché, dans la case, hors des murs d'arête
                            if (end)
                            {
                                touched.Add(edge.ToString());
                            }
                        }

                        // Changement direct de côté : balayage de −décalage à +décalage.
                        ConvexPolygon other = UpperBox(c, o, Posture.Standing, lean, -lean.BoxShiftMm);
                        bool directSweepHitsOnlyWhatEndsHit = new[] { Direction.N, Direction.E, Direction.S, Direction.W }.All(edge =>
                            ContactGeometry.Translate(other, move * (Surd)2, WallSlab(c, edge)).Overlaps
                            == (UnitFootprints.Overlap(box, WallSlab(c, edge)) || UnitFootprints.Overlap(other, WallSlab(c, edge))));
                        Assert.True(directSweepHitsOnlyWhatEndsHit);
                        Log($"{o} {(side > 0 ? "droite" : "gauche")} : murs d'arête bloquants {string.Join(",", touched)}");
                        Assert.Equal((int)o % 2 == 0 ? 1 : 2, touched.Count);

                        // Voisins debout ou à genou : jamais touchés. Voisins couchés conscients : conflits possibles en plan.
                        ConvexPolygon body = UnitFootprints.Polygon(c, o, P.Standing.Body, Cell);
                        foreach (Direction toward in Enum.GetValues<Direction>())
                        {
                            (int dx, int dy) = toward.Offset();
                            var n = new GridPosition(c.Column + dx, c.Row + dy);
                            foreach (Direction no in Enum.GetValues<Direction>())
                            {
                                foreach (Posture np in new[] { Posture.Standing, Posture.Kneeling })
                                {
                                    Assert.False(UnitFootprints.Overlap(box, UnitFootprints.Polygon(n, no, P.ShapeOf(np).Body, Cell)));
                                }

                                ConvexPolygon prone = UnitFootprints.Polygon(n, no, P.Prone.Body, Cell);
                                if (!UnitFootprints.Overlap(body, prone))
                                {
                                    proneValid++;
                                    if (UnitFootprints.Overlap(box, prone))
                                    {
                                        proneConflicts++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Log($"{model.Name} : débord maximal {worst} mm (bord de case : 750)");
            if (model == LeanModel.StudyV1)
            {
                Assert.True(worst.CompareTo((Surd)750) > 0, "le volume de la version 1 sort de la case");
            }
            else
            {
                Assert.True(worst.CompareTo((Surd)750) <= 0, $"{model.Name} doit rester dans la case");
            }
        }

        Log($"couchés conscients voisins compatibles avec le corps neutre : {proneValid} cas ; en conflit avec le haut du corps penché, en plan : {proneConflicts}");
        Assert.Equal(960, proneValid);
        Assert.Equal(24, proneConflicts);
    }

    // ================================================================ R2 : rotation en penché

    [Fact]
    public void R2_RotationEnPenche()
    {
        var c = new GridPosition(5, 5);
        Vec pivot = UnitFootprints.Center(c, Cell);
        Log("== R2 — rotation en penché : rayon des coins du haut du corps autour du pivot (centre de la case)");
        foreach (LeanModel model in new[] { LeanModel.HeadShoulders, LeanModel.HeadOnly })
        {
            Surd worst = Surd.Zero;
            Surd nearest = (Surd)(long)1_000_000_000;
            foreach (Direction o in Enum.GetValues<Direction>())
            {
                foreach (Vec v in UpperBox(c, o, Posture.Standing, model, model.BoxShiftMm).Vertices)
                {
                    Surd dx = v.X - pivot.X;
                    Surd dy = v.Y - pivot.Y;
                    Surd r2 = (dx * dx) + (dy * dy);
                    worst = Surd.Max(worst, r2);
                }

                // Distance du pivot au côté intérieur de la boîte : le pivot est-il hors du volume ?
                Rational inner = model.BoxShiftMm - Rational.Of(model.BoxWidthMm, 2);
                nearest = Surd.Min(nearest, (Surd)inner);
            }

            Log($"{model.Name} : rayon² maximal {worst} mm² (bord de case orthogonal : 750² = 562500) ; côté intérieur de la boîte à {nearest} mm du pivot");

            // Le balayage d'une rotation rigide en penché sort du disque inscrit dans la case : il atteint la zone des murs d'arête.
            Assert.True(worst.CompareTo((Surd)(750L * 750)) > 0);

            // Le pivot est hors du volume penché (côté intérieur à 150 ou 450 mm) : hors du domaine du noyau de rotation
            // (pivot strictement intérieur au volume, et seulement le long de la face : Footprint.AroundPivot).
            Assert.True(nearest.Sign > 0);
        }
    }

    // ================================================================ R3 : perception effective dans une bataille réelle

    /// <summary>
    /// Profil d'essai dont l'œil debout est décalé de <paramref name="lateralMm"/> à droite. Le moteur exige un œil
    /// strictement à l'intérieur de l'emprise : l'emprise debout est donc élargie à 2 × décalage + 200 mm (au plus 1 400 mm,
    /// dans la case). Cet artifice ne sert qu'aux tirs et aux vues DE P3 ; l'exposition DE P3 est mesurée à part, sur le
    /// volume penché modélisé (cas (e)).
    /// </summary>
    private static UnitProfile EyeShifted(int lateralMm) =>
        lateralMm == 0
            ? CombatKit.Infantry
            : CombatKit.Infantry with
            {
                Standing = CombatKit.Infantry.Standing with
                {
                    EyeLateralMm = lateralMm,
                    Body = new UnitBody((2 * lateralMm) + 200, 600m, 1800m),
                },
            };

    private static BattleUnitSetup[] CaseAUnits(int p3EyeLateral) =>
    [
        CombatKit.Fighter("P3", Side.Player, 5, 5, Direction.E, profile: EyeShifted(p3EyeLateral)),
        CombatKit.Fighter("P4", Side.Player, 1, 7, Direction.E, Posture.Kneeling),
        CombatKit.Fighter("H3", Side.Hostile, 12, 7, Direction.W, dexterity: 2),
    ];

    [Fact]
    public void R3_PerceptionEffective()
    {
        TacticalMap map = ObservationScenario.Map();
        Log("== R3 — perception effective (bataille réelle du moteur de T1 ; penché simulé par le seul décalage de l'œil de P3)");

        // (a) Œil décalé de 600 mm : vu, ciblable, chance.
        BattleState a = CombatKit.Start(map, CaseAUnits(600));
        BattleUnit p3 = a.Units.Single(u => u.Id.Value == "P3");
        ShotPlanning.Outcome plan = ShotPlanning.Plan(a, p3, new UnitId("H3"), FireMode.Aimed);
        Log($"(a) œil à 600 mm : H3 connu du Joueur par {CombatKit.Bases(a, Side.Player, "H3")} ; tir visé : refus {plan.Refusal}, {plan.Plan?.ExposedPoints}/18, chance {plan.Plan?.Chance} %");
        Assert.Equal(ShotRefusal.None, plan.Refusal);
        Assert.Equal(10, plan.Plan!.ExposedPoints);
        Assert.Equal(ChanceOracle.Experimental(3, 3, FireMode.Aimed, 53, 10), plan.Plan.Chance);

        // (b) Œil décalé de 555 mm : H3 vu par un coin du dessus, mais aucun point d'exposition : tir refusé.
        BattleState b = CombatKit.Start(map, CaseAUnits(555));
        ShotPlanning.Outcome planB = ShotPlanning.Plan(b, b.Units.Single(u => u.Id.Value == "P3"), new UnitId("H3"), FireMode.Aimed);
        Log($"(b) œil à 555 mm : H3 connu par {CombatKit.Bases(b, Side.Player, "H3")} ; tir visé : refus {planB.Refusal}");
        Assert.Equal("Sight", CombatKit.Bases(b, Side.Player, "H3"));
        Assert.Equal(ShotRefusal.NoLineOfFire, planB.Refusal);

        // (c) Sans penché : H3 inconnu du Joueur, même réponse qu'une cible inexistante.
        BattleState c = CombatKit.Start(map, CaseAUnits(0));
        ShotPlanning.Outcome planC = ShotPlanning.Plan(c, c.Units.Single(u => u.Id.Value == "P3"), new UnitId("H3"), FireMode.Aimed);
        Log($"(c) sans penché : H3 connu par {CombatKit.Bases(c, Side.Player, "H3") ?? "personne"} ; tir : {planC.Refusal}");
        Assert.Null(CombatKit.Bases(c, Side.Player, "H3"));
        Assert.Equal(ShotRefusal.UnknownTarget, planC.Refusal);

        // (d) H3 connaît P3 (déclaration, comme une révélation par le tir) mais P3 redressé n'est pas exposé : refus.
        BattleState d = CombatKit.Start(map, CaseAUnits(0), CombatKit.Declare(Side.Hostile, "P3"));
        ShotPlanning.Outcome planD = ShotPlanning.Plan(d, d.Units.Single(u => u.Id.Value == "H3"), new UnitId("P3"), FireMode.Aimed);
        Log($"(d) H3 connaît P3 redressé : tir de H3 : {planD.Refusal}");
        Assert.Equal(ShotRefusal.NoLineOfFire, planD.Refusal);

        // (e) Riposte sur P3 penché (tête et épaules) : exposition et chance de H3, Dextérité 2, Perception 3.
        int riposte = Exposure2(map, (H3At, Direction.W, Posture.Standing, null), (P3At, Direction.E, Posture.Standing, LeanModel.HeadShoulders));
        int chance = ChanceOracle.Experimental(2, 3, FireMode.Aimed, 53, riposte);
        Log($"(e) riposte de H3 sur P3 penché : {riposte}/18, chance du tir visé {chance} % (chance de P3 sur H3 : {plan.Plan.Chance} %)");
        Assert.Equal(2, riposte);
        Assert.Equal(7, chance);

        // (f) Tir sur une cible connue par déclaration du scénario (M8-C14, comme une connaissance transmise), au-delà de la portée visuelle du tireur (19,5 m > 18 m).
        TacticalMap open = CombatKit.Open(16, 3);
        BattleState f = CombatKit.Start(
            open,
            [CombatKit.Fighter("A", Side.Player, 0, 1, Direction.E), CombatKit.Fighter("B", Side.Hostile, 13, 1, Direction.W)],
            CombatKit.Declare(Side.Player, "B"));
        ShotPlanning.Outcome planF = ShotPlanning.Plan(f, f.Units.Single(u => u.Id.Value == "A"), new UnitId("B"), FireMode.Aimed);
        bool aSees = Perception.Sees(open, f.Units.Single(u => u.Id.Value == "A"), f.Units.Single(u => u.Id.Value == "B"));
        Log($"(f) cible connue par déclaration (M8-C14), hors de vue du tireur (vue : {aSees}) : refus {planF.Refusal}, {planF.Plan?.ExposedPoints}/18, chance {planF.Plan?.Chance} %");
        Assert.False(aSees);
        Assert.Equal(ShotRefusal.None, planF.Refusal);
        Assert.Equal(18, planF.Plan!.ExposedPoints);
        Assert.Equal(66, planF.Plan.Chance);
    }
}
