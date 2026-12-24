using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.CombatKit;
using static Bastion.Simulation.Tests.Battle.LeanCollisionKit;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests d'acceptation indépendants de l'état de penché et de ses paramètres de profil (LOT-1W-P-1, critère P1-A01 ;
/// <c>MEC-0010</c>, M10-C01 à M10-C03, M10-I06 ; mandat, §2.1 et §2.2), et de la neutralité de tout ce qui est livré
/// (P1-A10). Les états penchés sont des fixtures : aucune commande n'en crée avant P-2.
/// </summary>
public class LeanStateAcceptanceTests
{
    // ------------------------------------------------------------------------------------------------
    // Neutre par défaut
    // ------------------------------------------------------------------------------------------------

    /// <summary>Une unité est neutre par défaut, que son profil porte ou non des paramètres de penché.</summary>
    [Fact]
    public void AUnitIsNeutralByDefault()
    {
        BattleUnitSetup setup = Fighter("P1", Side.Player, 2, 5, Direction.E, profile: Rifleman);
        Assert.Equal(Lean.None, setup.Lean);
        Assert.Equal(default, setup.Lean);
        BattleState state = Start(Open(30, 12), [setup, Fighter("H1", Side.Hostile, 8, 5, Direction.W, tu: 0)]);
        Assert.All(state.Units, unit => Assert.Equal(Lean.None, unit.Lean));
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.All(state.ViewOf(side).Units, unit => Assert.Equal((Lean.None, null), (unit.Lean, unit.UpperBody)));
        }
    }

    /// <summary>Anciens profils : sans paramètres de penché, ils restent valides, égaux à eux-mêmes et sans penché possible.</summary>
    [Fact]
    public void OldProfiles_RemainValid_WithoutLeanParameters()
    {
        var shape = new PostureShape(new UnitBody(600m, 600m, 1800m), 1650);
        Assert.Null(shape.Lean);
        Assert.Equal(shape, new PostureShape(new UnitBody(600m, 600m, 1800m), 1650, 0, 0, null));
        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            Assert.Null(Infantry.ShapeOf(posture).Lean);
            Assert.True(Create(Open(30, 12), Fighter("P1", Side.Player, 2, 5, Direction.E, posture), Remote()).Succeeded);
        }
    }

    /// <summary>
    /// P1-A10 : dans les scénarios livrés (copies de test tenues à parité avec celles du client), toute unité est neutre et
    /// aucun profil ne porte de paramètres de penché ; dans les fichiers de scénario du client, le mot n'apparaît pas.
    /// </summary>
    [Fact]
    public void DeliveredScenarios_HaveNeitherLeaningUnits_NorLeanParameters()
    {
        foreach (BattleScenario scenario in new[] { CombatScenario.Build(), ObservationScenario.Build() })
        {
            Assert.All(scenario.Units, unit => Assert.Equal(Lean.None, unit.Lean));
            Assert.All(
                scenario.Units.Where(unit => unit.Profile is not null).SelectMany(unit => Enum.GetValues<Posture>().Select(unit.Profile!.ShapeOf)),
                shape => Assert.Null(shape.Lean));
            Assert.All(BattleRules.Create(scenario).State!.Units, unit => Assert.Equal(Lean.None, unit.Lean));
        }

        string? root = AppContext.BaseDirectory;
        while (root is not null && !File.Exists(Path.Combine(root, "Bastion.slnx")))
        {
            root = Path.GetDirectoryName(root);
        }

        foreach (string file in new[] { "BattleScenarios.cs", "CombatScenario.cs", "ObservationScenario.cs" })
        {
            string text = File.ReadAllText(Path.Combine(root!, "src/Bastion.Client.Godot", file));
            Assert.DoesNotMatch(@"\bLean(Shape)?\b", text);
        }
    }

    /// <summary>
    /// P1-A10 et mandat §2.2 : aucune API publique ne crée ni ne demande une unité penchée. La propriété de fixture n'est pas
    /// publique ; aucun constructeur ni aucune méthode publique ne reçoit un état de penché ; seule la vue d'un camp, qui n'est
    /// l'entrée d'aucune création, le publie ; les tests sont le seul assembly ami.
    /// </summary>
    [Fact]
    public void NoPublicApi_CanCreateALeaningUnit()
    {
        const BindingFlags all = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Assembly simulation = typeof(BattleRules).Assembly;
        Assert.Null(typeof(BattleUnitSetup).GetProperty("Lean", BindingFlags.Public | BindingFlags.Instance));
        static bool IsLean(Type type) => type == typeof(Lean) || type == typeof(Lean?);
        var receivers = new List<string>();
        foreach (Type type in simulation.GetExportedTypes())
        {
            receivers.AddRange(type.GetConstructors(all).Where(member => member.GetParameters().Any(p => IsLean(p.ParameterType))).Select(member => $"{type.Name}.ctor"));
            receivers.AddRange(type.GetMethods(all).Where(member => member.GetParameters().Any(p => IsLean(p.ParameterType))).Select(member => $"{type.Name}.{member.Name}"));
        }

        Assert.All(receivers, receiver => Assert.Equal("KnownUnit.set_Lean", receiver));
        Assert.Equal(
            ["Bastion.Simulation.Tests"],
            simulation.GetCustomAttributes<System.Runtime.CompilerServices.InternalsVisibleToAttribute>().Select(attribute => attribute.AssemblyName));
    }

    // ------------------------------------------------------------------------------------------------
    // Fixtures penchées valides
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Fixture penchée des deux camps, des deux côtés, debout et à genou, dans les huit orientations : créée, publiée à son
    /// camp avec la partie haute signée (+ à droite), et inchangée par un tour complet (le penché persiste, M10-C06).
    /// </summary>
    [Theory]
    [InlineData(Side.Player)]
    [InlineData(Side.Hostile)]
    public void ALeaningFixture_IsCreated_ForBothSides(Side side)
    {
        int configurations = 0;
        foreach (Posture posture in Upright)
        {
            foreach (Lean lean in Sides)
            {
                foreach (Direction facing in Headings)
                {
                    BattleUnitSetup leaner = Leaner("U", side, 5, 5, facing, lean, posture);
                    BattleUnitSetup other = Fighter("V", side == Side.Player ? Side.Hostile : Side.Player, 25, 5, Direction.E, tu: 0);
                    BattleState state = Start(Open(30, 12), [leaner, other]);
                    foreach (BattleState current in new[] { state, RiposteKit.End(state).State })
                    {
                        KnownUnit own = Own(current, "U");
                        Assert.Equal((lean, posture, facing), (own.Lean, own.Posture, own.Orientation));
                        Assert.Equal(
                            new LeanedUpperBody(600, 600, posture == Posture.Standing ? 1200 : 800, lean == Lean.Right ? 450 : -450),
                            own.UpperBody);
                        Assert.Equal((600, 600, posture == Posture.Standing ? 1800 : 1200), (own.WidthMm, own.DepthMm, own.HeightMm));
                    }

                    configurations++;
                }
            }
        }

        Assert.Equal(32, configurations);
    }

    /// <summary>Consciente mais inapte : l'état penché reste cohérent (seule une unité non consciente le refuse).</summary>
    [Fact]
    public void AnUnfitButConsciousUnit_MayLean() =>
        Assert.True(Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Left) with { Condition = UnitCondition.ConsciousUnfit },
            Fighter("P2", Side.Player, 1, 1, Direction.E), Remote()).Succeeded);

    /// <summary>
    /// Une posture sans paramètres n'interdit que son penché : le profil qui n'en a que debout reste valide à genou, neutre.
    /// </summary>
    [Fact]
    public void LeanParameters_AreOptionalPerPosture()
    {
        UnitProfile standingOnly = WithLean(StandingLean);
        Assert.True(Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Left, profile: standingOnly), Remote()).Succeeded);
        Assert.True(Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.None, Posture.Kneeling, standingOnly), Remote()).Succeeded);
        Assert.Equal("InvalidLean", Codes(Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Left, Posture.Kneeling, standingOnly), Remote())));
    }

    /// <summary>
    /// M10-I06 est un critère des paramètres expérimentaux, non une règle de validité : une partie haute qui déborde de la case
    /// (599 + 300 = 899 mm) est admise en terrain dégagé, dans les huit orientations et des deux côtés.
    /// </summary>
    [Fact]
    public void AnUpperBodyBeyondTheCell_IsNotRefusedForThatAlone()
    {
        UnitProfile beyond = WithLean(StandingLean with { UpperLateralMm = 599 });
        foreach (Direction facing in Headings)
        {
            foreach (Lean lean in Sides)
            {
                BattleCreation creation = Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, facing, lean, profile: beyond), Remote());
                Assert.True(creation.Succeeded, $"{facing} {lean} : {BattleTestData.Describe(creation.Errors)}");
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // États incohérents
    // ------------------------------------------------------------------------------------------------

    private static void AssertRefused(BattleCreation creation, BattleSetupErrorCode code, string unit = "P1")
    {
        Assert.False(creation.Succeeded);
        Assert.Null(creation.State);
        BattleSetupError error = Assert.Single(creation.Errors, error => error.Code == code);
        Assert.Equal([unit], error.Units.Select(id => id.Value));
        Assert.Contains(unit, error.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// États refusés (M10-C01 : couché toujours neutre, profil sans paramètres, Neutres jamais ; contrat : valeur inconnue,
    /// unité non consciente). Jumeau : la même unité, neutre, est admise, sauf l'unité sans profil, déjà refusée au combat.
    /// </summary>
    [Theory]
    [InlineData("valeur inconnue")]
    [InlineData("valeur négative")]
    [InlineData("couchée")]
    [InlineData("sans paramètres")]
    [InlineData("paramètres d'une autre posture")]
    [InlineData("morte")]
    [InlineData("inconsciente")]
    [InlineData("Neutre")]
    public void AnInconsistentLean_IsRefused(string how)
    {
        BattleUnitSetup leaner = Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right);
        BattleUnitSetup wrong = how switch
        {
            "valeur inconnue" => leaner with { Lean = (Lean)3 },
            "valeur négative" => leaner with { Lean = (Lean)(-1) },
            "couchée" => Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right, Posture.Prone),
            "sans paramètres" => Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right, profile: Infantry),
            "paramètres d'une autre posture" => Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right, profile: WithLean(null, KneelingLean)),
            "morte" => leaner with { Condition = UnitCondition.Dead, Combat = leaner.Combat! with { HitPoints = 0 } },
            "inconsciente" => leaner with { Condition = UnitCondition.Unconscious },
            _ => leaner with { Side = Side.Neutral },
        };
        BattleUnitSetup[] others = [Fighter("P2", Side.Player, 1, 1, Direction.E), Remote()];
        AssertRefused(Create(Open(30, 12), [wrong, .. others]), BattleSetupErrorCode.InvalidLean);
        Assert.True(Create(Open(30, 12), [wrong with { Lean = Lean.None }, .. others]).Succeeded);
    }

    /// <summary>Unité penchée sans profil : refusée comme telle, en plus des données de combat manquantes.</summary>
    [Fact]
    public void ALeaningUnitWithoutProfile_IsRefused()
    {
        BattleUnitSetup bare = Leaner("P1", Side.Player, 5, 5, Direction.E, Lean.Right) with { Profile = null, Combat = null };
        AssertRefused(Create(Open(30, 12), bare, Fighter("P2", Side.Player, 1, 1, Direction.E), Remote()), BattleSetupErrorCode.InvalidLean);
    }

    /// <summary>
    /// Hors d'un scénario de combat, le penché n'existe pas (M10-I01) : refusé. Le profil doté de paramètres y reste admis.
    /// </summary>
    [Fact]
    public void OutsideACombatScenario_ALeaningUnitIsRefused()
    {
        UnitProfile unarmed = Rifleman with { Combat = null };
        BattleUnitSetup unit = ObservationKit.Member("P1", Side.Player, 5, 5, Direction.E, unarmed);
        BattleScenario scenario = ObservationKit.NewScenario(Open(30, 12), [unit]);
        Assert.True(BattleRules.Create(scenario).Succeeded);
        AssertRefused(BattleRules.Create(scenario with { Units = [unit with { Lean = Lean.Right }] }), BattleSetupErrorCode.InvalidLean);
    }

    /// <summary>
    /// Volume de l'unité qui n'est pas celui de son profil debout (1 800 mm, partie haute à partir de 1 200) : 1 300 mm, plus haut
    /// que ce bas ; 1 200, à sa hauteur ; 500, au-dessous. Refus par la seule erreur de volume, sans exception, penché ou neutre.
    /// </summary>
    [Theory]
    [InlineData(1300)]
    [InlineData(1200)]
    [InlineData(500)]
    public void ABodyThatIsNotTheProfiles_IsRefusedCleanly_LeaningOrNot(int height)
    {
        foreach (Lean lean in new[] { Lean.None, Lean.Left, Lean.Right })
        {
            BattleUnitSetup unit = Leaner("P1", Side.Player, 5, 5, Direction.E, lean) with { Body = new UnitBody(600m, 600m, height) };
            BattleCreation creation = Create(Open(30, 12), unit, Remote());
            AssertRefused(creation, BattleSetupErrorCode.BodyInconsistentWithProfile);
            Assert.Equal("BodyInconsistentWithProfile", Codes(creation));
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Profils incohérents
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le profil est contrôlé en entier, unité neutre comprise : son défaut ne dépend ni de la posture ni du penché courants.
    /// </summary>
    private static void AssertProfile(UnitProfile profile, bool valid)
    {
        foreach (Lean lean in new[] { Lean.None, Lean.Left, Lean.Right })
        {
            BattleCreation creation = Create(Open(30, 12), Leaner("P1", Side.Player, 5, 5, Direction.E, lean, profile: profile), Remote());
            if (valid)
            {
                Assert.True(creation.Succeeded, $"{lean} : {BattleTestData.Describe(creation.Errors)}");
            }
            else
            {
                AssertRefused(creation, BattleSetupErrorCode.InvalidProfile);
            }
        }
    }

    /// <summary>Des paramètres de penché sur la posture couchée sont refusés (PA-8, « ne pas accepter en silence »).</summary>
    [Fact]
    public void LeanParametersForTheProne_AreRefused() => AssertProfile(WithLean(StandingLean, KneelingLean, KneelingLean), false);

    /// <summary>Grandeurs strictement positives : zéro et −1 sont refusés pour chacune des cinq, debout comme à genou.</summary>
    [Fact]
    public void EveryLeanDimension_MustBePositive()
    {
        foreach (int value in new[] { 0, -1 })
        {
            foreach (Func<LeanShape, LeanShape> change in new Func<LeanShape, LeanShape>[]
            {
                shape => shape with { EyeLateralMm = value },
                shape => shape with { UpperWidthMm = value },
                shape => shape with { UpperDepthMm = value },
                shape => shape with { UpperBottomMm = value },
                shape => shape with { UpperLateralMm = value },
            })
            {
                AssertProfile(WithLean(change(StandingLean), KneelingLean), false);
                AssertProfile(WithLean(StandingLean, change(KneelingLean)), false);
            }
        }

        AssertProfile(Rifleman, true);
    }

    /// <summary>
    /// Bas de la partie haute dans ]0 ; hauteur[. Debout (1 800 mm), 1 et 1 649 mm sont admis (l'œil, à 1 650 mm, reste dans la
    /// partie haute) ; 1 800 et 1 801 mm sont refusés. Avec un œil à 1 800 mm, au sommet, 1 799 mm est encore admis.
    /// </summary>
    [Theory]
    [InlineData(1, 1650, true)]
    [InlineData(1649, 1650, true)]
    [InlineData(1799, 1800, true)]
    [InlineData(1800, 1800, false)]
    [InlineData(1801, 1800, false)]
    public void TheUpperBottom_MustBeInsideTheHeight(int bottom, int eyeHeight, bool valid) =>
        AssertProfile(
            Infantry with
            {
                Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), eyeHeight, Lean: StandingLean with { UpperBottomMm = bottom }),
            },
            valid);

    /// <summary>
    /// Œil penché à l'intérieur strict de la partie haute, à sa hauteur : latéralement, elle va de 150 à 750 mm ; 151 et 749 sont
    /// dedans, 150 et 750 sur une face, 149 et 751 dehors.
    /// </summary>
    [Theory]
    [InlineData(149, false)]
    [InlineData(150, false)]
    [InlineData(151, true)]
    [InlineData(749, true)]
    [InlineData(750, false)]
    [InlineData(751, false)]
    public void TheLeaningEye_MustBeStrictlyInsideTheUpperBody_Laterally(int amplitude, bool valid) =>
        AssertProfile(WithLean(StandingLean with { EyeLateralMm = amplitude }), valid);

    /// <summary>
    /// Même exigence en profondeur : l'œil neutre, 100 mm en avant du centre, est dans la partie basse (±300 mm) ; penché, il
    /// n'est dans la partie haute que si elle a plus de 200 mm de profondeur.
    /// </summary>
    [Theory]
    [InlineData(199, false)]
    [InlineData(200, false)]
    [InlineData(201, true)]
    public void TheLeaningEye_MustBeStrictlyInsideTheUpperBody_InDepth(int depth, bool valid) =>
        AssertProfile(
            Infantry with
            {
                Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), 1650, 100, 0, StandingLean with { UpperDepthMm = depth }),
            },
            valid);

    /// <summary>
    /// L'œil s'apprécie dans la partie située à sa hauteur : plus bas que la partie haute (1 100 mm pour un bas à 1 200), l'œil
    /// penché doit être dans la partie basse (±300 mm) : 299 admis, 300 refusé, 600 refusé, bien que 600 soit à l'aplomb de la
    /// partie haute et intérieur à l'emprise de l'union.
    /// </summary>
    [Theory]
    [InlineData(299, true)]
    [InlineData(300, false)]
    [InlineData(600, false)]
    public void TheLeaningEye_IsCheckedInThePartAtItsHeight(int amplitude, bool valid) =>
        AssertProfile(
            Infantry with
            {
                Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), 1100, Lean: StandingLean with { EyeLateralMm = amplitude }),
            },
            valid);

    /// <summary>
    /// Œil exactement à la hauteur du bas de la partie haute (1 200 mm) : il appartient aux deux parties. À 100 mm, il n'est
    /// intérieur qu'à la basse (±300) ; à 600, qu'à la haute (150 à 750) ; à 750, à aucune. Un millimètre plus haut, seule la
    /// haute compte ; un millimètre plus bas, seule la basse.
    /// </summary>
    [Theory]
    [InlineData(1200, 100, true)]
    [InlineData(1200, 600, true)]
    [InlineData(1200, 750, false)]
    [InlineData(1201, 100, false)]
    [InlineData(1199, 600, false)]
    public void TheLeaningEye_AtTheUpperBottom_MayBeInEitherPart(int eyeHeight, int amplitude, bool valid) =>
        AssertProfile(
            Infantry with
            {
                Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), eyeHeight, Lean: StandingLean with { EyeLateralMm = amplitude }),
            },
            valid);

    /// <summary>
    /// Les deux côtés sont contrôlés, quel que soit le côté penché : un œil neutre 100 mm à droite et une amplitude de 650 mm
    /// donnent 750 mm à droite (sur la face, refusé) et 550 mm à gauche ; 649 mm est admis. Décalage à gauche : miroir.
    /// </summary>
    [Theory]
    [InlineData(100, 649, true)]
    [InlineData(100, 650, false)]
    [InlineData(-100, 649, true)]
    [InlineData(-100, 650, false)]
    [InlineData(100, 251, true)]
    [InlineData(100, 250, false)]
    public void TheLeaningEye_IsCheckedOnBothSides(int neutralLateral, int amplitude, bool valid) =>
        AssertProfile(
            Infantry with
            {
                Standing = new PostureShape(
                    new UnitBody(600m, 600m, 1800m), 1650, 0, neutralLateral, StandingLean with { EyeLateralMm = amplitude }),
            },
            valid);

    /// <summary>
    /// Parties sans recouvrement en plan : la partie haute de 600 mm décalée de 599 mm recouvre encore la basse sur 1 mm ; à
    /// 600 mm elle ne fait que la toucher, à 601 mm elle en est séparée. L'œil, à 600 ou 700 mm, reste intérieur.
    /// </summary>
    [Theory]
    [InlineData(599, true)]
    [InlineData(600, false)]
    [InlineData(601, false)]
    public void TheTwoParts_MustOverlapInPlan(int lateral, bool valid) =>
        AssertProfile(WithLean(StandingLean with { UpperLateralMm = lateral, EyeLateralMm = 700 }), valid);

    // ------------------------------------------------------------------------------------------------
    // Origine du tir, immuabilité
    // ------------------------------------------------------------------------------------------------

    /// <summary>M10-C03 (PA-3) : l'origine du tir est une donnée distincte, de même valeur que l'œil, qu'aucune API ne sépare.</summary>
    [Fact]
    public void TheShotOrigin_IsADistinctDatum_AlwaysEqualToTheEye()
    {
        foreach (PostureShape shape in new[]
        {
            Rifleman.Standing, Rifleman.Kneeling, Rifleman.Prone,
            new PostureShape(new UnitBody(600m, 600m, 1800m), 1500, 40, -30, StandingLean with { EyeLateralMm = 555 }),
        })
        {
            Assert.Equal((shape.EyeHeightMm, shape.EyeForwardMm, shape.EyeLateralMm), (shape.ShotOriginHeightMm, shape.ShotOriginForwardMm, shape.ShotOriginLateralMm));
            Assert.Equal(shape.Lean?.EyeLateralMm, shape.Lean?.ShotOriginLateralMm);
        }

        PropertyInfo[] origins = [.. new[] { typeof(PostureShape), typeof(LeanShape) }.SelectMany(type => type.GetProperties()).Where(p => p.Name.StartsWith("ShotOrigin", StringComparison.Ordinal))];
        Assert.Equal(4, origins.Length);
        Assert.All(origins, property => Assert.False(property.CanWrite, property.Name));
    }

    /// <summary>
    /// Immuabilité : les données de penché n'ont que des accesseurs d'initialisation ; une copie modifiée ne change pas
    /// l'original ; altérer une liste rendue par la géométrie publiée ne change ni l'état ni le calcul suivant.
    /// </summary>
    [Fact]
    public void LeanData_IsImmutable()
    {
        foreach (Type type in new[] { typeof(LeanShape), typeof(PostureShape), typeof(LeanedUpperBody), typeof(BodyVolume), typeof(KnownUnit), typeof(BattleUnitSetup) })
        {
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Where(p => p.SetMethod is not null))
            {
                Assert.Contains(
                    typeof(System.Runtime.CompilerServices.IsExternalInit),
                    property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers());
            }
        }

        BattleUnitSetup setup = Leaner("P1", Side.Player, 5, 5, Direction.NE, Lean.Right);
        _ = setup with { Lean = Lean.Left };
        Assert.Equal(Lean.Right, setup.Lean);

        BattleState state = Start(Open(30, 12), [setup, Remote()]);
        KnownUnit unit = Own(state, "P1");
        string before = Volumes(unit);
        IReadOnlyList<BodyVolume> volumes = BattleRules.BodyVolumes(unit, 1500);
        foreach (BodyVolume volume in volumes)
        {
            if (volume.Corners is IList<GroundPoint> { IsReadOnly: false } corners)
            {
                corners[0] = new GroundPoint(0, 0);
            }
            else if (volume.Corners is GroundPoint[] array)
            {
                array[0] = new GroundPoint(0, 0);
            }
        }

        Assert.Equal(before, Volumes(unit));
        Assert.Equal(before, Volumes(Own(state, "P1")));

        static string Volumes(KnownUnit unit) => string.Join(" | ", BattleRules.BodyVolumes(unit, 1500).Select(volume =>
            $"{volume.BottomMm}-{volume.TopMm} {string.Join(" ", volume.Corners)}"));
    }

    // ------------------------------------------------------------------------------------------------
    // Ordres d'une unité penchée, qui relèvent de P-2
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Marche, zone, aperçu de marche, rotations et changements de posture d'une unité penchée relèvent de P-2 : le moteur ne
    /// les exécute pas à moitié, il signale la limite, et l'état d'entrée reste celui d'avant.
    /// </summary>
    [Fact]
    public void OrdersThatBelongToP2_ChangeNothing()
    {
        foreach (Lean lean in Sides)
        {
            foreach (Posture posture in Upright)
            {
                BattleState state = Start(Open(30, 12), [Leaner("P1", Side.Player, 5, 5, Direction.E, lean, posture, tu: 60), Remote()]);
                string before = View(state, Side.Player) + View(state, Side.Hostile);
                foreach (Action order in new Action[]
                {
                    () => BattleRules.OrderWalk(state, Id("P1"), At(6, 5)),
                    () => BattleRules.ComputeReachableZone(state, Id("P1")),
                    () => BattleRules.PreviewWalk(state, Id("P1"), At(6, 5)),
                    () => BattleRules.Rotate(state, Id("P1"), Direction.S),
                    () => BattleRules.RotateToward(state, Id("P1"), At(5, 9)),
                    () => BattleRules.ChangePosture(state, Id("P1"), posture == Posture.Standing ? Posture.Kneeling : Posture.Standing),
                    () => BattleRules.ChangePosture(state, Id("P1"), Posture.Prone),
                })
                {
                    Assert.Contains("P-2", Assert.Throws<InvalidOperationException>(order).Message, StringComparison.Ordinal);
                    Assert.Equal(before, View(state, Side.Player) + View(state, Side.Hostile));
                }
            }
        }
    }

    /// <summary>
    /// Un tir qui exigerait une rotation du tireur penché est refusé, aperçu compris : ni coût, ni tirage, ni révélation, ni
    /// mutation (l'état rendu est l'état d'entrée). Jumeau neutre : la rotation d'un huitième est faite et le tir accepté.
    /// </summary>
    [Theory]
    [InlineData(Lean.Left)]
    [InlineData(Lean.Right)]
    [InlineData(Lean.None)]
    public void AShotThatNeedsARotation_IsRefusedToALeaningShooter(Lean lean)
    {
        BattleState state = Scripted(
            Start(Open(30, 12), [Leaner("P1", Side.Player, 5, 5, Direction.N, lean, tu: 60), Fighter("H1", Side.Hostile, 11, 5, Direction.E, tu: 0)], Declare(Side.Player, "H1")),
            100);
        ShotPreview preview = BattleRules.PreviewShot(state, Id("P1"), Id("H1"), FireMode.Snap);
        ShotResult shot = BattleRules.OrderShot(state, Id("P1"), Id("H1"), FireMode.Snap);
        if (lean == Lean.None)
        {
            Assert.True(preview.Valid && shot.Accepted, shot.Message);
            Assert.Equal((1, 1L), (preview.Plan!.RotationEighths, Draws(shot.State)));
            return;
        }

        Assert.Equal((ShotRefusal.Blocked, ShotRefusal.Blocked), (preview.ShotRefusal, shot.ShotRefusal));
        Assert.Same(state, shot.State);
        Assert.Empty(shot.RevealedByObstruction);
        Assert.Empty(shot.Encountered);
        Assert.Equal((0L, 60, lean), (Draws(shot.State), Own(shot.State, "P1").Resources!.Tu, Own(shot.State, "P1").Lean));
    }

    /// <summary>Couché toujours neutre (M10-C01) : le corps d'une unité tuée penchée est neutre, sans partie haute.</summary>
    [Theory]
    [InlineData(Lean.Left)]
    [InlineData(Lean.Right)]
    public void ADeadUnit_IsNeutral(Lean lean)
    {
        BattleState state = Start(Open(30, 12),
            [Fighter("P1", Side.Player, 2, 5, Direction.E), Leaner("H1", Side.Hostile, 8, 5, Direction.W, lean, hitPoints: 6), Remote()]);
        Assert.Equal(lean, Seen(state, Side.Player, "H1").Lean);
        ShotResult shot = BattleRules.OrderShot(Scripted(state, 1, 50), Id("P1"), Id("H1"), FireMode.Aimed);
        Assert.True(shot.TargetKilled, shot.Message);
        KnownUnit body = Own(shot.State, "H1");
        Assert.Equal((UnitCondition.Dead, Posture.Prone, Lean.None, null), (body.Condition, body.Posture, body.Lean, body.UpperBody));
        Assert.Single(BattleRules.BodyVolumes(body, 1500));
    }
}
