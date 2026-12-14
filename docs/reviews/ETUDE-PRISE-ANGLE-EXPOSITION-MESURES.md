# Annexe — Mesures de l'étude « Prise d'angle et exposition tactique »

> **Annexe de la version 1, remplacée.** Les mesures de référence sont désormais celles de la version 2 : `ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/` (assertions reproductibles, `run.sh`, `resultats.txt`). Les écarts de la version 1 (seuils tronqués, volume de réciprocité sortant de la case) sont décrits au §14 de l'étude. Cette annexe est conservée pour la traçabilité.

Annexe de `ETUDE-PRISE-ANGLE-EXPOSITION.md`. Mesures exactes faites avec le noyau de Bastion de la PR nº 49 (commit `35b60ac`), dans un arbre de travail séparé, par un test jetable qui n'est pas versionné dans le dépôt. Le code est reproduit ici pour permettre de refaire les mesures ; il n'ajoute aucune règle.

## Commande

```bash
dotnet test tests/Bastion.Simulation.Tests --filter "FullyQualifiedName~CornerProbe"
```

Résultat : `Passed!  - Failed: 0, Passed: 1, Skipped: 0, Total: 1`, code de sortie 0 (SDK .NET 10.0.116).

## Convention

- Carte de la touche 0 (`ObservationScenario.Map`), profil « fantassin ».
- Exposition : nombre des 18 points de `Exposure.Points` reliés à l'origine par une ligne non bloquée (`SightGeometry.IsBlocked`).
- Penché simulé : œil décalé de L le long de la droite de l'orientation (`Footprint.Frame`). Pour la réciprocité, les points d'exposition dont la hauteur atteint le seuil indiqué sont décalés de la même façon.
- « tir (épaule −150) » : origine du tir abaissée de 150 mm sous l'œil.

## Sortie brute

```
== Cas A : P3 debout face E, colonne c ligne 5, sans penché : exposition de H3 (/18), de H4
P3 (2,5) : H3 14  H4 0  ; réciproque H3->P3 17
P3 (3,5) : H3 10  H4 0  ; réciproque H3->P3 10
P3 (4,5) : H3 0  H4 0  ; réciproque H3->P3 0
P3 (5,5) : H3 0  H4 0  ; réciproque H3->P3 0
== Cas A : P3 (5,5) face E, œil décalé à droite (sud) de L mm ; réciproque : tranches >= 1200 mm décalées de L
L=150 : œil->H3 0  tir(épaule -150)->H3 0  œil->H4 0  ; H3->P3 penché(>=1200) 0  (>=1500) 0
L=300 : œil->H3 0  tir(épaule -150)->H3 0  œil->H4 0  ; H3->P3 penché(>=1200) 0  (>=1500) 0
L=450 : œil->H3 0  tir(épaule -150)->H3 0  œil->H4 0  ; H3->P3 penché(>=1200) 2  (>=1500) 1
L=500 : œil->H3 0  tir(épaule -150)->H3 0  œil->H4 0  ; H3->P3 penché(>=1200) 2  (>=1500) 1
L=550 : œil->H3 0  tir(épaule -150)->H3 0  œil->H4 0  ; H3->P3 penché(>=1200) 2  (>=1500) 1
L=600 : œil->H3 10  tir(épaule -150)->H3 10  œil->H4 0  ; H3->P3 penché(>=1200) 4  (>=1500) 2
L=650 : œil->H3 10  tir(épaule -150)->H3 10  œil->H4 0  ; H3->P3 penché(>=1200) 4  (>=1500) 2
L=700 : œil->H3 10  tir(épaule -150)->H3 10  œil->H4 6  ; H3->P3 penché(>=1200) 4  (>=1500) 2
L=750 : œil->H3 10  tir(épaule -150)->H3 10  œil->H4 6  ; H3->P3 penché(>=1200) 4  (>=1500) 2
== Cas A : P3 (5,5) agenouillé face E, œil décalé à droite
L=0 : œil->H3 0
L=300 : œil->H3 0
L=450 : œil->H3 0
L=600 : œil->H3 8
L=750 : œil->H3 8
== Cas B : P4 (1,7) face E ; caisse (2,7) 1 300 mm
à genou : œil->H3 0 ; H3->P4 0
debout : œil->H3 18 ; H3->P4 6
debout, origine de tir 1 500 : ->H3 18
à genou, œil décalé -750 : ->H3 0
à genou, œil décalé -600 : ->H3 0
à genou, œil décalé -450 : ->H3 0
à genou, œil décalé 450 : ->H3 0
à genou, œil décalé 600 : ->H3 0
à genou, œil décalé 750 : ->H3 0
== Cas B : hauteur d'œil à genou minimale pour voir H3 par-dessus la caisse
œil à 1200 : ->H3 0
œil à 1300 : ->H3 6
œil à 1350 : ->H3 9
œil à 1400 : ->H3 12
œil à 1500 : ->H3 18
== Variante muret 1 000 mm en (2,7) : P4 à genou ->H3 12 ; H3->P4 à genou 3 ; origine de tir 900 ->H3 0
== P3 sorti en (5,6) debout face E : ->H3 18 ; H3->P3 18
== P3 (5,5) agenouillé penché 600 : H3->P3 (>=800 décalées) 4
```

## Code du test jetable

```csharp
using System.Text;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Battle;
using Point3 = Bastion.Simulation.Movement.Geometry.Point3;
using ObservationScenario = Bastion.Simulation.Tests.Battle.ObservationScenario;

namespace Bastion.Simulation.Tests.Probe;

public sealed class CornerProbe
{
    private static readonly UnitProfile P = ObservationScenario.Profile("fantassin");

    private static Point3 Shift(Point3 p, Direction o, long lateral, long forward = 0, long dz = 0)
    {
        (Vec f, Vec r) = Footprint.Frame(o);
        Vec at = new Vec(p.X, p.Y) + (r * (Surd)(Rational)lateral) + (f * (Surd)(Rational)forward);
        return new Point3(at.X, at.Y, p.Z + dz);
    }

    private static Point3 EyeOf(int c, int l, Direction o, Posture po) => Perception.Eye(new GridPosition(c, l), o, P.ShapeOf(po), 1500);

    private static Point3[] Pts(int c, int l, Direction o, Posture po) => Exposure.Points(new GridPosition(c, l), o, po, P.ShapeOf(po).Body, P.Prone.EyeHeightMm, 1500);

    // Penché : les tranches dont le milieu est au-dessus de seuil sont décalées latéralement de lean.
    private static Point3[] Leaned(Point3[] pts, Direction o, long lean, Rational threshold) =>
        pts.Select(p => p.Z.CompareTo(threshold) >= 0 ? Shift(p, o, lean) : p).ToArray();

    private static int Count(SightGeometry s, Point3 eye, Point3[] pts) => pts.Count(p => !s.IsBlocked(eye, p));

    [Fact]
    public void Run()
    {
        TacticalMap map = ObservationScenario.Map();
        SightGeometry s = SightGeometry.Of(map);
        var o = new StringBuilder();
        Point3[] h3 = Pts(12, 7, Direction.W, Posture.Standing);
        Point3[] h4 = Pts(11, 6, Direction.W, Posture.Standing);
        Point3 h3Eye = EyeOf(12, 7, Direction.W, Posture.Standing);
        o.AppendLine("== Cas A : P3 debout face E, colonne c ligne 5, sans penché : exposition de H3 (/18), de H4");
        for (int c = 2; c <= 5; c++)
        {
            Point3 e = EyeOf(c, 5, Direction.E, Posture.Standing);
            o.AppendLine($"P3 ({c},5) : H3 {Count(s, e, h3)}  H4 {Count(s, e, h4)}  ; réciproque H3->P3 {Count(s, h3Eye, Pts(c, 5, Direction.E, Posture.Standing))}");
        }

        o.AppendLine("== Cas A : P3 (5,5) face E, œil décalé à droite (sud) de L mm ; réciproque : tranches >= 1200 mm décalées de L");
        foreach (long lean in new long[] { 150, 300, 450, 500, 550, 600, 650, 700, 750 })
        {
            Point3 e = Shift(EyeOf(5, 5, Direction.E, Posture.Standing), Direction.E, lean);
            Point3 fire = Shift(e, Direction.E, 0, 0, -150);
            Point3[] me = Leaned(Pts(5, 5, Direction.E, Posture.Standing), Direction.E, lean, 1200);
            Point3[] meHead = Leaned(Pts(5, 5, Direction.E, Posture.Standing), Direction.E, lean, 1500);
            o.AppendLine($"L={lean} : œil->H3 {Count(s, e, h3)}  tir(épaule -150)->H3 {Count(s, fire, h3)}  œil->H4 {Count(s, e, h4)}  ; H3->P3 penché(>=1200) {Count(s, h3Eye, me)}  (>=1500) {Count(s, h3Eye, meHead)}");
        }

        o.AppendLine("== Cas A : P3 (5,5) agenouillé face E, œil décalé à droite");
        foreach (long lean in new long[] { 0, 300, 450, 600, 750 })
        {
            Point3 e = Shift(EyeOf(5, 5, Direction.E, Posture.Kneeling), Direction.E, lean);
            o.AppendLine($"L={lean} : œil->H3 {Count(s, e, h3)}");
        }

        o.AppendLine("== Cas B : P4 (1,7) face E ; caisse (2,7) 1 300 mm");
        Point3[] p4k = Pts(1, 7, Direction.E, Posture.Kneeling);
        Point3[] p4s = Pts(1, 7, Direction.E, Posture.Standing);
        o.AppendLine($"à genou : œil->H3 {Count(s, EyeOf(1, 7, Direction.E, Posture.Kneeling), h3)} ; H3->P4 {Count(s, h3Eye, p4k)}");
        o.AppendLine($"debout : œil->H3 {Count(s, EyeOf(1, 7, Direction.E, Posture.Standing), h3)} ; H3->P4 {Count(s, h3Eye, p4s)}");
        o.AppendLine($"debout, origine de tir 1 500 : ->H3 {Count(s, Shift(EyeOf(1, 7, Direction.E, Posture.Standing), Direction.E, 0, 0, -150), h3)}");
        foreach (long lean in new long[] { -750, -600, -450, 450, 600, 750 })
        {
            Point3 e = Shift(EyeOf(1, 7, Direction.E, Posture.Kneeling), Direction.E, lean);
            o.AppendLine($"à genou, œil décalé {lean} : ->H3 {Count(s, e, h3)}");
        }

        o.AppendLine("== Cas B : hauteur d'œil à genou minimale pour voir H3 par-dessus la caisse");
        foreach (long dz in new long[] { 150, 250, 300, 350, 450 })
        {
            Point3 e = Shift(EyeOf(1, 7, Direction.E, Posture.Kneeling), Direction.E, 0, 0, dz);
            o.AppendLine($"œil à {1050 + dz} : ->H3 {Count(s, e, h3)}");
        }

        // Variante : abri bas de 1 000 mm à la place de la caisse (muret).
        var b = new TacticalMapBuilder(16, 12, 1500m);
        b.Block(new GridPosition(2, 7), 1000);
        SightGeometry low = SightGeometry.Of(b.Build());
        o.AppendLine($"== Variante muret 1 000 mm en (2,7) : P4 à genou ->H3 {Count(low, EyeOf(1, 7, Direction.E, Posture.Kneeling), h3)} ; H3->P4 à genou {Count(low, h3Eye, p4k)} ; origine de tir 900 ->H3 {Count(low, Shift(EyeOf(1, 7, Direction.E, Posture.Kneeling), Direction.E, 0, 0, -150), h3)}");
        o.AppendLine($"== P3 sorti en (5,6) debout face E : ->H3 {Count(s, EyeOf(5, 6, Direction.E, Posture.Standing), h3)} ; H3->P3 {Count(s, h3Eye, Pts(5, 6, Direction.E, Posture.Standing))}");
        o.AppendLine($"== P3 (5,5) agenouillé penché 600 : H3->P3 (>=800 décalées) {Count(s, h3Eye, Leaned(Pts(5, 5, Direction.E, Posture.Kneeling), Direction.E, 600, 800))}");
        File.WriteAllText("/tmp/probe.txt", o.ToString());
    }
}
```
