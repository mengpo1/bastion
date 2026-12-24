using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.LeanCollisionKit;
using Corps = Bastion.Simulation.Tests.Battle.LeanCollisionOracle;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Représentation géométrique commune (LOT-1W-P-1, critère P1-A08 ; <c>MEC-0010</c>, C1, M10-I03) : pour chaque consommateur
/// du moteur, un test dont le résultat change entre l'unité penchée et la même unité neutre. Un consommateur qui relirait
/// l'œil, le volume ou la grille neutres échoue donc ici. Attendus à la main, ou par <see cref="LeanCollisionOracle"/>.
/// </summary>
/// <remarks>
/// <para>Consommateurs couverts par les autres fichiers du critère, sans les répéter : création (<see
/// cref="LeanCollisionAcceptanceTests.EdgeWalls_BlockAsInTheStudy_InEveryPose"/>), exécution d'une marche et d'une reptation,
/// rotation, posture, contact au repos (<see cref="LeanCollisionAcceptanceTests"/>, jumeaux neutres compris), mémoire de phase
/// (<see cref="LeanKnowledgeAcceptanceTests"/>).</para>
/// <para>L'angle (<see cref="LeanCollisionKit.Corner"/>), unité penchée en (2,5) face à l'est, autre unité en (8,7) ou, en
/// miroir, (8,3) : depuis l'œil penché (0 ; 600), la ligne vers le point le plus bas en y de la cible, (9 000 ; 2 800), passe
/// l'arête du bloc (750 ; 750) à y = 783 : 18 points sur 18. Depuis l'œil neutre, tout est masqué. Dans l'autre sens, de
/// (9 000 ; 3 000), seule la bande haute extérieure (y = 650) passe, à 846 ; celle de 450 passe à 663, sous l'arête : 2 points
/// (deux tranches hautes), et aucun au neutre.</para>
/// <para>Données destinées au client (P-3) : <c>KnownUnit.Lean</c>, <c>KnownUnit.UpperBody</c>, <c>BodyVolumes</c>,
/// <c>ObservationPoint</c>. Leur dessin et la désignation à l'écran ne sont pas vérifiés ici.</para>
/// </remarks>
public class LeanSharedGeometryAcceptanceTests
{
    private const int Behind = 40; // Carré de la distance, en cases : 6² + 2².

    /// <summary>Unité à l'angle, penchée du côté libre (ou neutre), et ligne de l'autre unité.</summary>
    public static TheoryData<Lean, Posture> Poses => new()
    {
        { Lean.Right, Posture.Standing },
        { Lean.Right, Posture.Kneeling },
        { Lean.Left, Posture.Standing },
        { Lean.Left, Posture.Kneeling },
    };

    private static int RowBeyond(Lean lean) => lean == Lean.Right ? 7 : 3;

    // ------------------------------------------------------------------------------------------------
    // Planification de la marche et zone
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Zone, chemin, aperçu et ordre lisent l'union de l'unité connue. P1, carré de 1 502 mm sans vue, est en (3,6) face à
    /// l'est ; U, penchée à droite en (5,5) face à l'est, déborde vers (5,6) : la case sort de la zone, alors qu'elle est à deux pas
    /// (8 TU) si U est neutre ou penchée à gauche, ou si P1 ne mesure que 1 500 mm (contact admis). U est un allié ou un
    /// Hostile déclaré.
    /// </summary>
    [Theory]
    [InlineData(Side.Player)]
    [InlineData(Side.Hostile)]
    public void Planning_ReadsTheUnion(Side side)
    {
        foreach ((Lean lean, int size, bool reachable) in new[] { (Lean.Right, 1502, false), (Lean.Right, 1500, true), (Lean.None, 1502, true), (Lean.Left, 1502, true) })
        {
            BattleUnitSetup walker = Fighter("P1", Side.Player, 3, 6, Direction.E, tu: 12, profile: Bulky(size, size));
            BattleState state = Start(
                Open(30, 12), [walker, Leaner("U", side, 5, 5, Direction.E, lean, profile: Blind(Rifleman)), Remote()],
                side == Side.Hostile ? [Declare(Side.Player, "U")] : []);
            ReachableZone zone = BattleRules.ComputeReachableZone(state, Id("P1"));
            Assert.Equal(reachable, zone.Contains(At(5, 6)));
            Assert.Equal(reachable ? 8 : null, zone.PathTo(At(5, 6))?.Tu);
            Assert.Equal(
                reachable ? BattleCommandRefusal.None : BattleCommandRefusal.DestinationOutsideZone,
                BattleRules.PreviewWalk(state, Id("P1"), At(5, 6)).Refusal);
            WalkResult walk = BattleRules.OrderWalk(state, Id("P1"), At(5, 6));
            Assert.Equal((reachable, At(reachable ? 5 : 3, 6)), (walk.Accepted, Own(walk.State, "P1").Position));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Vue
    // ------------------------------------------------------------------------------------------------

    /// <summary>Vue comme observateur et vue comme cible : à l'angle, tout tient au penché du bon côté, dans les deux sens.</summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void Sight_UsesTheLeaningEye_AndTheLeaningAimPoints(Lean lean, Posture posture)
    {
        Lean opposite = lean == Lean.Left ? Lean.Right : Lean.Left;
        foreach (Lean actual in new[] { lean, Lean.None, opposite })
        {
            BattleState state = Start(Corner(),
            [
                Leaner("P1", Side.Player, 2, 5, Direction.E, actual, posture),
                Fighter("H1", Side.Hostile, 8, RowBeyond(lean), Direction.W, tu: 0),
            ]);
            string? expected = actual == lean ? "Sight" : null;
            Assert.Equal((expected, expected), (Bases(state, Side.Player, "H1"), Bases(state, Side.Hostile, "P1")));
        }
    }

    /// <summary>
    /// Vue comme cible, à la limite de portée : P1 en (5,10) face au nord, œil à 7 500 mm au sud de H1. Penché vers lui, H1 a ses
    /// coins hauts à √(300² + 6 750² + 150²) ≈ 6 758,3 mm : vu à 6 759 mm de portée, non à 6 758. Neutre, son coin le plus proche
    /// est à plus de 7 200 mm. Un préfiltre calculé sur le volume neutre (7 500 − 600 = 6 900 mm) l'écarterait à tort.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 6759, true)]
    [InlineData(Lean.Right, 6758, false)]
    [InlineData(Lean.None, 6759, false)]
    [InlineData(Lean.Left, 6759, false)]
    public void SightRange_ReachesTheLeaningTarget(Lean lean, int range, bool seen)
    {
        BattleState state = Start(Open(11, 12),
        [
            Fighter("P1", Side.Player, 5, 10, Direction.N, profile: Infantry with { ViewRangeMm = range }),
            Leaner("H1", Side.Hostile, 5, 5, Direction.E, lean, profile: Blind(Rifleman)),
        ]);
        Assert.Equal(seen ? "Sight" : null, Bases(state, Side.Player, "H1"));
    }

    /// <summary>
    /// Vue comme observateur, à la limite de portée : P1 en (5,10), champ de 180° face à l'est (le nord en est la limite), penché à
    /// gauche, a l'œil 600 mm plus près de H1 neutre : √(300² + 6 600² + 150²) ≈ 6 608,5 mm.
    /// </summary>
    [Theory]
    [InlineData(Lean.Left, 6609, true)]
    [InlineData(Lean.Left, 6608, false)]
    [InlineData(Lean.None, 6609, false)]
    [InlineData(Lean.Right, 6609, false)]
    public void SightRange_StartsFromTheLeaningEye(Lean lean, int range, bool seen)
    {
        BattleState state = Start(Open(11, 12),
        [
            Leaner("P1", Side.Player, 5, 10, Direction.E, lean, profile: Rifleman with { ViewRangeMm = range, FieldOfViewDegrees = 180 }),
            Fighter("H1", Side.Hostile, 5, 5, Direction.N, tu: 0, profile: Blind(Infantry)),
        ]);
        Assert.Equal(seen ? "Sight" : null, Bases(state, Side.Player, "H1"));
    }

    // ------------------------------------------------------------------------------------------------
    // Exposition et tir
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Exposition comme tireur : cible déclarée derrière l'angle. Penché, 18/18, chance pleine, appliquée au pourcent près par
    /// l'ordre de tir ; neutre, ligne de tir absente.
    /// </summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void Exposure_IsTakenFromTheLeaningEye(Lean lean, Posture posture)
    {
        foreach (Lean actual in new[] { lean, Lean.None })
        {
            BattleUnitSetup shooter = Leaner("P1", Side.Player, 2, 5, Direction.E, actual, posture, tu: 60);
            BattleUnitSetup target = Fighter("H1", Side.Hostile, 8, RowBeyond(lean), Direction.W, tu: 0);
            Assert.Equal(actual == lean ? 18 : 0, Corps.Exposed(Corner(), shooter, target));
            AssertShot(Start(Corner(), [shooter, target], Declare(Side.Player, "H1")), actual == lean ? 18 : 0);
        }
    }

    /// <summary>Exposition comme cible : 2/18 penchée (bande haute extérieure des deux tranches hautes), 0 au neutre.</summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void Exposure_IsCountedOnTheLeaningTarget(Lean lean, Posture posture)
    {
        foreach (Lean actual in new[] { lean, Lean.None })
        {
            BattleUnitSetup shooter = Fighter("P1", Side.Player, 8, RowBeyond(lean), Direction.W);
            BattleUnitSetup target = Leaner("H1", Side.Hostile, 2, 5, Direction.E, actual, posture);
            Assert.Equal(actual == lean ? 2 : 0, Corps.Exposed(Corner(), shooter, target));
            AssertShot(Start(Corner(), [shooter, target], Declare(Side.Player, "H1")), actual == lean ? 2 : 0);
        }
    }

    private static void AssertShot(BattleState state, int exposed)
    {
        foreach (FireMode mode in Enum.GetValues<FireMode>())
        {
            ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), mode);
            Assert.Equal((exposed, 0), (preview.Plan!.ExposedPoints, preview.Plan.RotationEighths));
            Assert.Equal(exposed == 0 ? ShotRefusal.NoLineOfFire : ShotRefusal.None, preview.ShotRefusal);
            if (exposed > 0)
            {
                int chance = ChanceOracle.Experimental(3, 3, mode, Behind, exposed);
                Assert.Equal(chance, preview.Plan.Chance);
                Assert.True(BattleRules.OrderShot(Scripted(state, chance, 50), Id("P1"), Id("H1"), mode).Hit);
                Assert.False(BattleRules.OrderShot(Scripted(state, chance + 1), Id("P1"), Id("H1"), mode).Hit);
            }
        }
    }

    /// <summary>
    /// Champ du tireur penché (M8-C06) : P1 en (5,8) face au nord, H1 neutre en (8,6), coin le plus favorable à 4 200 mm à l'est et
    /// 3 300 au nord. Avec une amplitude de test de 1 000 mm, l'œil penché à droite le met dans le champ (3 200 ≤ 3 300) : tir sans
    /// rotation. Avec 600 mm (3 600), une rotation serait nécessaire : refus ; au neutre, elle est d'un huitième.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 1000, ShotRefusal.None, 0)]
    [InlineData(Lean.Right, 600, ShotRefusal.Blocked, null)]
    [InlineData(Lean.None, 1000, ShotRefusal.None, 1)]
    public void TheFieldOfFire_StartsFromTheLeaningEye(Lean lean, int amplitude, ShotRefusal refusal, int? eighths)
    {
        UnitProfile wide = WithLean(StandingLean with { EyeLateralMm = amplitude, UpperWidthMm = 1200, UpperLateralMm = 590 });
        BattleState state = Start(Open(30, 12),
            [Leaner("P1", Side.Player, 5, 8, Direction.N, lean, profile: wide, tu: 60), Fighter("H1", Side.Hostile, 8, 6, Direction.E, tu: 0)],
            Declare(Side.Player, "H1"));
        ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Snap);
        Assert.Equal(refusal, preview.ShotRefusal);
        Assert.Equal(eighths == 0 ? "Sight" : null, Bases(state, Side.Player, "H1") == "Declared,Sight" ? "Sight" : null);
        if (eighths is int expected)
        {
            Assert.Equal(expected, preview.Plan!.RotationEighths);
            Assert.Equal(1L, Draws(BattleRules.OrderShot(Scripted(state, 100), Id("P1"), Id("H1"), FireMode.Snap).State));
        }
    }

    /// <summary>
    /// Points visés d'une cible penchée dans la rotation nécessaire au tir : même place, tireur neutre. La partie haute de test
    /// (1 400 mm, décalée de 600) met les coins de H1, face au nord et penché à gauche (ouest), à 3 200 mm à l'est : dans le champ,
    /// sans rotation. Neutre : un huitième.
    /// </summary>
    [Theory]
    [InlineData(Lean.Left, 0)]
    [InlineData(Lean.None, 1)]
    public void TheNeededRotation_ReadsTheLeaningAimPoints(Lean lean, int eighths)
    {
        UnitProfile wide = Blind(WithLean(StandingLean with { UpperWidthMm = 1400, UpperLateralMm = 600 }));
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 5, 8, Direction.N), Leaner("H1", Side.Hostile, 8, 6, Direction.N, lean, profile: wide)],
            Declare(Side.Player, "H1"));
        Assert.Equal(eighths, BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Snap).Plan!.RotationEighths);
    }

    /// <summary>
    /// Rotation de tir d'un tireur neutre contre un voisin penché : P1 (5,6), 900 × 1 201 mm, face à l'est, vise H2 en (2,9), au
    /// sud-ouest : deux huitièmes vers le sud, dont le volume balayé chevauche la partie haute de H1 (5,5). Caché : l'aperçu
    /// l'ignore, l'ordre est refusé sans coût ni tirage et le révèle. Déclaré : l'aperçu refuse déjà. H1 neutre : le tir part. À
    /// 1 200 mm : le tir part et rencontre H1.
    /// </summary>
    [Theory]
    [InlineData(Lean.Right, 1201)]
    [InlineData(Lean.Right, 1200)]
    [InlineData(Lean.None, 1201)]
    public void TheShotRotation_SweepsAgainstTheLeaningVolume(Lean lean, int depth)
    {
        BattleUnitSetup[] units =
        [
            Fighter("P1", Side.Player, 5, 6, Direction.E, profile: Bulky(900, depth)),
            Leaner("H1", Side.Hostile, 5, 5, Direction.E, lean, profile: Blind(Rifleman)),
            Fighter("H2", Side.Hostile, 2, 9, Direction.S, tu: 0),
        ];
        bool blocked = lean == Lean.Right && depth == 1201;
        BattleState hidden = Scripted(Start(Open(30, 12), units, Declare(Side.Player, "H2")), 100);
        ShotPreview preview = BattleRules.PreviewShot(hidden, Id("P1"), Id("H2"), FireMode.Snap);
        Assert.True(preview.Valid, preview.Message);
        Assert.Equal((2, Direction.S), (preview.Plan!.RotationEighths, preview.Plan.FinalOrientation));

        ShotResult shot = BattleRules.OrderShot(hidden, Id("P1"), Id("H2"), FireMode.Snap);
        Assert.Equal(blocked ? ShotRefusal.Blocked : ShotRefusal.None, shot.ShotRefusal);
        Assert.Equal(blocked ? (0L, 60) : (1L, 43), (Draws(shot.State), Own(shot.State, "P1").Resources!.Tu));
        Assert.Equal(blocked ? "Obstruction" : null, Bases(shot.State, Side.Player, "H1"));
        Assert.Equal(lean == Lean.Right && !blocked ? "H1" : string.Empty, ObservationKit.Ids(shot.Encountered));

        BattleState known = Start(Open(30, 12), units, Declare(Side.Player, "H1"), Declare(Side.Player, "H2"));
        Assert.Equal(blocked ? ShotRefusal.Blocked : ShotRefusal.None, BattleRules.PreviewShot(known, Id("P1"), Id("H2"), FireMode.Snap).ShotRefusal);
    }

    // ------------------------------------------------------------------------------------------------
    // Riposte et contrôleur Hostile
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Réacteur penché (M8-C19) : H1, à l'angle, voit P1 et riposte à son rechargement depuis son œil penché, sans rotation, à la
    /// chance de 18 points exposés ; il reste penché. Neutre : il ne voit pas P1, aucune riposte.
    /// </summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void ALeaningReactor_RipostesFromItsLeaningEye(Lean lean, Posture posture) =>
        AssertRiposte(
            lean,
            actual => Fighter("P1", Side.Player, 8, RowBeyond(lean), Direction.W, loaded: 5),
            actual => Leaner("H1", Side.Hostile, 2, 5, Direction.E, actual, posture, tu: 60),
            18);

    /// <summary>Acteur penché : H1, neutre, voit P1 dépasser de l'angle et riposte sur 2 points exposés ; P1 neutre, rien.</summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void ARiposteOnALeaningActor_CountsItsLeaningPoints(Lean lean, Posture posture) =>
        AssertRiposte(
            lean,
            actual => Leaner("P1", Side.Player, 2, 5, Direction.E, actual, posture, tu: 60, loaded: 5),
            actual => Fighter("H1", Side.Hostile, 8, RowBeyond(lean), Direction.W),
            2);

    private static void AssertRiposte(Lean lean, Func<Lean, BattleUnitSetup> actor, Func<Lean, BattleUnitSetup> reactor, int exposed)
    {
        int chance = ChanceOracle.Experimental(3, 3, FireMode.Snap, Behind, exposed);
        BattleState state = Start(Corner(), [actor(lean), reactor(lean)]);
        ReloadResult hit = RiposteKit.Reload(Scripted(state, chance, 50));
        Assert.Equal("R:H1>P1!", RiposteKit.Text(hit.Ripostes.Shots));
        Assert.Equal("R:H1>P1", RiposteKit.Text(RiposteKit.Reload(Scripted(state, chance + 1)).Ripostes.Shots));
        Assert.Equal((Own(state, "H1").Lean, Own(state, "H1").Orientation, 45), (Own(hit.State, "H1").Lean, Own(hit.State, "H1").Orientation, RiposteKit.TuOf(hit.State, "H1")));

        ReloadResult neutral = RiposteKit.Reload(Scripted(Start(Corner(), [actor(Lean.None), reactor(Lean.None)])));
        Assert.Empty(neutral.Ripostes.Shots);
    }

    /// <summary>
    /// Contrôleur Hostile (39 TU : un tir visé et la réserve de 15), tireur penché à l'angle puis cible penchée à l'angle : un tir,
    /// à la chance de 18 puis de 2 points exposés. Neutre : aucune cible, aucun tir ni tirage. Les fixtures Hostiles penchées ne
    /// valent pas penché en jeu (M10-C10).
    /// </summary>
    [Theory]
    [MemberData(nameof(Poses))]
    public void TheHostileController_ReadsTheLeaningGeometry(Lean lean, Posture posture)
    {
        foreach (bool shooterLeans in new[] { true, false })
        {
            BattleUnitSetup[] Units(Lean actual) => shooterLeans
                ? [Leaner("H1", Side.Hostile, 2, 5, Direction.E, actual, posture, tu: 39), Fighter("P1", Side.Player, 8, RowBeyond(lean), Direction.W, tu: 0)]
                : [Fighter("H1", Side.Hostile, 8, RowBeyond(lean), Direction.W, tu: 39), Leaner("P1", Side.Player, 2, 5, Direction.E, actual, posture)];
            int chance = ChanceOracle.Experimental(3, 3, FireMode.Aimed, Behind, shooterLeans ? 18 : 2);
            BattleState state = Start(Corner(), Units(lean));
            BattleProgress hit = RiposteKit.End(Scripted(state, chance, 50));
            Assert.Equal("H1>P1!", RiposteKit.Text(hit.Shots));
            Assert.Equal((15, 24), (RiposteKit.TuOf(hit.State, "H1"), Own(hit.State, "P1").Combat!.HitPoints));
            Assert.Equal("H1>P1", RiposteKit.Text(RiposteKit.End(Scripted(state, chance + 1)).Shots));
            Assert.Empty(RiposteKit.End(Scripted(Start(Corner(), Units(Lean.None)))).Shots);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Données publiées
    // ------------------------------------------------------------------------------------------------

    /// <summary>Attendu écrit à la main : P1 en (5,5), centre (7 500 ; 7 500), face à l'est, penché à droite (sud).</summary>
    [Fact]
    public void PublishedGeometry_FacingEast_LeaningRight()
    {
        BattleState state = Start(Open(30, 12), [Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right), Remote()]);
        KnownUnit unit = Own(state, "P1");
        Assert.Equal(new ObservationPoint(7500, 8100, 1650), BattleRules.ObservationPoint(unit, 1500));
        IReadOnlyList<BodyVolume> volumes = BattleRules.BodyVolumes(unit, 1500);
        Assert.Equal([(0.0, 1200.0), (1200.0, 1800.0)], volumes.Select(volume => (volume.BottomMm, volume.TopMm)));
        Assert.Equal([(7200, 7200), (7200, 7800), (7800, 7200), (7800, 7800)], Corners(volumes[0]));
        Assert.Equal([(7200, 7650), (7200, 8250), (7800, 7650), (7800, 8250)], Corners(volumes[1]));

        static (double, double)[] Corners(BodyVolume volume) => [.. volume.Corners.Select(corner => (corner.XMm, corner.YMm)).Order()];
    }

    /// <summary>
    /// Œil et volumes publiés, dans les 32 poses penchées et les 24 neutres (couché compris, une seule partie), égaux à l'oracle à
    /// 10⁻⁶ mm près. Les volumes sont donnés à l'identique à l'autre camp qui voit l'unité ; l'œil, non.
    /// </summary>
    [Fact]
    public void PublishedGeometry_MatchesTheOracle_InEveryPose()
    {
        int poses = 0;
        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            foreach (Direction facing in Headings)
            {
                foreach (Lean lean in posture == Posture.Prone ? [Lean.None] : new[] { Lean.None, Lean.Left, Lean.Right })
                {
                    BattleUnitSetup setup = Leaner("P1", Side.Player, 5, 5, facing, lean, posture);
                    BattleState state = Start(Open(30, 12), [setup, Fighter("H1", Side.Hostile, 9, 5, Direction.W, tu: 0)]);
                    int bottom = lean == Lean.None ? setup.Body.HeightMm : posture == Posture.Standing ? 1200 : 800;
                    foreach (KnownUnit unit in new[] { Own(state, "P1"), Seen(state, Side.Hostile, "P1") })
                    {
                        IReadOnlyList<BodyVolume> volumes = BattleRules.BodyVolumes(unit, 1500);
                        List<Vec[]> parts = Corps.Parts(setup);
                        Assert.Equal(parts.Count, volumes.Count);
                        Assert.Equal((0.0, (double)bottom, (double)setup.Body.HeightMm), (volumes[0].BottomMm, volumes[0].TopMm, volumes[^1].TopMm));
                        Assert.Equal(lean == Lean.None ? 0.0 : bottom, volumes[^1].BottomMm);
                        for (int part = 0; part < parts.Count; part++)
                        {
                            Assert.Equal(4, volumes[part].Corners.Count);
                            Assert.All(parts[part], vertex => Assert.Single(volumes[part].Corners, corner =>
                                Math.Abs(corner.XMm - ObservationKit.Display(vertex.X)) < 1e-6 && Math.Abs(corner.YMm - ObservationKit.Display(vertex.Y)) < 1e-6));
                        }
                    }

                    ObservationPoint shown = BattleRules.ObservationPoint(Own(state, "P1"), 1500)!.Value;
                    Point3 eye = Corps.Eye(setup);
                    Assert.True(
                        Math.Abs(shown.XMm - ObservationKit.Display(eye.X)) < 1e-6 && Math.Abs(shown.YMm - ObservationKit.Display(eye.Y)) < 1e-6
                        && Math.Abs(shown.HeightMm - ObservationKit.Display(eye.Z)) < 1e-6,
                        $"{posture} {facing} {lean} : {shown}, oracle {eye}");
                    Assert.Null(BattleRules.ObservationPoint(Seen(state, Side.Hostile, "P1"), 1500));
                    poses++;
                }
            }
        }

        Assert.Equal(56, poses);
    }
}
