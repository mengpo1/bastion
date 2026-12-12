using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.ObservationKit;
using static Bastion.Simulation.Tests.Movement.Geometry.ExactAssert;
using EnginePoint = Bastion.Simulation.Movement.Geometry.Point3;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du moteur pour le mandat LOT-1T v1.1 (§4 et §5) : position d'observation configurable par type
/// et posture (M7-C02 modifiée : hauteur, décalage le long de la face, décalage latéral) et sa validation ; œil exact dans
/// les huit orientations et sa restitution au client (<see cref="BattleRules.ObservationPoint"/>), avec la non-fuite ;
/// préfiltre de portée élargi du décalage de l'œil ; orientation vers une case (<see cref="BattleRules.DirectionToward"/>)
/// et rotation directe (<see cref="BattleRules.RotateToward"/>). Les tests d'acceptation et l'oracle relèvent d'un agent
/// distinct. Cases de 1 500 mm ; repère : x vers l'est, y vers le sud ; centre de la case (c, l) en (1 500·c, 1 500·l).
/// </summary>
public class ObservationEyeEngineTests
{
    private const int Cell = 1500;

    /// <summary>
    /// Profil « fantassin » du scénario d'observation : couché 600 × 1 800 × 500 ancré par la tête (centre du volume 750 mm
    /// derrière le centre de la case), yeux à 350 mm, 750 mm devant le centre du volume (150 mm en arrière de l'avant du
    /// volume), donc au centre de la case.
    /// </summary>
    private static readonly UnitProfile Infantry = ObservationScenario.Infantry;

    /// <summary>Profil d'essai : celui du fantassin, avec la forme couchée donnée.</summary>
    private static UnitProfile WithProne(int eyeHeightMm, int forwardMm, int lateralMm, UnitBody? body = null, int fieldDegrees = 90, int rangeMm = 18000) =>
        Infantry with
        {
            TypeName = "essai",
            Prone = new PostureShape(body ?? BattleTestData.Prone, eyeHeightMm, forwardMm, lateralMm),
            FieldOfViewDegrees = fieldDegrees,
            ViewRangeMm = rangeMm,
        };

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id == Id(id));

    // ------------------------------------------------------------------------------------------------
    // Position d'observation : données et validation (A1, A2, A8)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Données du scénario (A8) : yeux du couché à 350 mm, 750 mm devant le centre du volume, sans décalage latéral, pour le
    /// fantassin et le civil ; debout et agenouillé sans décalage. Validation (A2) : l'œil doit être strictement à l'intérieur
    /// de l'emprise horizontale, 2 × |avant| &lt; profondeur et 2 × |latéral| &lt; largeur, décalages comptés depuis le centre
    /// du volume (ancré par la tête pour le gabarit couché de <see cref="BattleTestData.Prone"/>) ; aux limites admises (899 et
    /// 299 mm pour 600 × 1 800), la création réussit ; sur le bord ou au-delà, une erreur
    /// <see cref="BattleSetupErrorCode.InvalidProfile"/> par unité, sans débordement arithmétique pour les valeurs extrêmes.
    /// </summary>
    [Fact]
    public void Profile_EyeOffsets_MustBeStrictlyInsideTheHorizontalFootprint()
    {
        foreach (UnitProfile profile in new[] { ObservationScenario.Infantry, ObservationScenario.Civilian })
        {
            Assert.Equal((350, 750, 0), (profile.Prone.EyeHeightMm, profile.Prone.EyeForwardMm, profile.Prone.EyeLateralMm));
            Assert.Equal((1650, 0, 0), (profile.Standing.EyeHeightMm, profile.Standing.EyeForwardMm, profile.Standing.EyeLateralMm));
            Assert.Equal((1050, 0, 0), (profile.Kneeling.EyeHeightMm, profile.Kneeling.EyeForwardMm, profile.Kneeling.EyeLateralMm));
        }

        Assert.Equal(new PostureShape(BattleTestData.Standing, 1650, 0, 0), new PostureShape(BattleTestData.Standing, 1650));

        BattleCreation accepted = BattleRules.Create(NewScenario(
            BattleTestData.OpenMap(8, 3),
            [
                Member("P1", Side.Player, 1, 1, Direction.N, Infantry, Posture.Prone),
                Member("P2", Side.Player, 3, 1, Direction.NE, WithProne(350, 899, 299), Posture.Prone),
                Member("P3", Side.Player, 5, 1, Direction.W, WithProne(350, -899, -299), Posture.Prone),
            ]));
        Assert.True(accepted.Succeeded, BattleTestData.Describe(accepted.Errors));

        (string Id, UnitProfile Profile, Posture Posture, string Defect)[] broken =
        [
            ("Q1", WithProne(350, 900, 0), Posture.Prone, "yeux décalés de 900 mm vers l'avant et de 0 mm vers la droite en posture couchée"),
            ("Q2", WithProne(350, -900, 0), Posture.Prone, "yeux décalés de -900 mm vers l'avant et de 0 mm vers la droite en posture couchée"),
            ("Q3", WithProne(350, 0, 300), Posture.Prone, "yeux décalés de 0 mm vers l'avant et de 300 mm vers la droite en posture couchée"),
            ("Q4", WithProne(350, 0, -300), Posture.Prone, "yeux décalés de 0 mm vers l'avant et de -300 mm vers la droite en posture couchée"),
            ("Q5", WithProne(350, int.MinValue, int.MinValue), Posture.Prone, $"yeux décalés de {int.MinValue} mm vers l'avant et de {int.MinValue} mm"),
            ("Q6", Infantry with { TypeName = "essai", Standing = new PostureShape(BattleTestData.Standing, 1650, 300, 0) }, Posture.Standing, "yeux décalés de 300 mm vers l'avant et de 0 mm vers la droite en posture debout"),
        ];
        BattleCreation refused = BattleRules.Create(NewScenario(
            BattleTestData.OpenMap(14, 3),
            broken.Select((entry, index) => Member(entry.Id, Side.Player, 1 + (2 * index), 1, Direction.N, entry.Profile, entry.Posture))));
        Assert.False(refused.Succeeded);
        Assert.Equal(broken.Select(entry => (BattleSetupErrorCode.InvalidProfile, entry.Id)), BattleTestData.Signature(refused.Errors));
        foreach ((string id, _, _, string defect) in broken)
        {
            Assert.Contains(defect, refused.Errors.Single(error => error.Units[0] == Id(id)).Message, StringComparison.Ordinal);
        }

        Assert.Equal(
            "Unité « Q1 » : profil « essai » invalide : yeux décalés de 900 mm vers l'avant et de 0 mm vers la droite en posture "
            + "couchée (strictement à l'intérieur de l'emprise de 600 × 1800 mm, largeur × profondeur, attendus).",
            refused.Errors[0].Message);
    }

    // ------------------------------------------------------------------------------------------------
    // Œil dans les huit orientations et restitution au client (A3, A5)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Œil d'une unité couchée en (2,3), centre de la case (3 000 ; 4 500), volume couché de <see cref="BattleTestData.Prone"/>
    /// ancré par la tête (centre du volume à 750 mm derrière le centre de la case), yeux à 350 mm, 450 mm vers l'avant et
    /// 100 mm vers la droite depuis le centre du volume : centre de la case − 300·avant + 100·droite. Attendus écrits à la
    /// main, a + b√2 sur chaque axe, avec avant = (sin θ, −cos θ) et droite = (cos θ, sin θ) : face N, (3 100 ; 4 800) ; face
    /// NE, (3 000 − 100√2 ; 4 500 + 200√2) ; face E, (2 700 ; 4 600) ; etc. Le moteur (<c>Perception.Eye</c>) les
    /// donne exactement ; <see cref="BattleRules.ObservationPoint"/> donne leur conversion en <see cref="double"/> depuis la
    /// vue propre du camp. Debout, la même unité garde l'œil sur l'axe du centre, à 1 650 mm.
    /// </summary>
    [Theory]
    [InlineData(Direction.N, 3100, 0, 4800, 0)]
    [InlineData(Direction.NE, 3000, -100, 4500, 200)]
    [InlineData(Direction.E, 2700, 0, 4600, 0)]
    [InlineData(Direction.SE, 3000, -200, 4500, -100)]
    [InlineData(Direction.S, 2900, 0, 4200, 0)]
    [InlineData(Direction.SW, 3000, 100, 4500, -200)]
    [InlineData(Direction.W, 3300, 0, 4400, 0)]
    [InlineData(Direction.NW, 3000, 200, 4500, 100)]
    public void Eye_FollowsTheEightOrientations_WithForwardAndLateralOffsets(Direction heading, long xRational, long xRoot, long yRational, long yRoot)
    {
        BattleState state = Start(BattleTestData.OpenMap(5, 6), [Member("P", Side.Player, 2, 3, heading, WithProne(350, 450, 100), Posture.Prone)]);
        BattleUnit unit = Real(state, "P");
        EnginePoint eye = Perception.Eye(unit, Cell);
        Same(S(xRational, 1, xRoot, 1), eye.X, $"{heading} : x de l'œil");
        Same(S(yRational, 1, yRoot, 1), eye.Y, $"{heading} : y de l'œil");
        Assert.Equal(0, eye.Z.CompareTo(350));

        ObservationPoint shown = BattleRules.ObservationPoint(Own(state, "P"), Cell)!.Value;
        Assert.Equal(xRational + (xRoot * Math.Sqrt(2)), shown.XMm, 6);
        Assert.Equal(yRational + (yRoot * Math.Sqrt(2)), shown.YMm, 6);
        Assert.Equal(350, shown.HeightMm);

        EnginePoint standing = Perception.Eye(unit with { Posture = Posture.Standing, Body = BattleTestData.Standing }, Cell);
        Same(V(3000, 4500), V(standing.X, standing.Y), $"{heading} : œil debout");
        Assert.Equal(0, standing.Z.CompareTo(1650));
    }

    /// <summary>
    /// Non-fuite (M6-C16) : la position d'observation n'est rendue que pour une unité dont la vue donne le profil, donc une
    /// unité du camp observateur qui en a un. H1, couchée face à l'ouest en (5,1), est vue par le Joueur : sa vue ne porte
    /// pas son profil, la position est <c>null</c> ; la vue Hostile la rend, tête au centre de sa case (corps ancré par la
    /// tête, étendu vers l'est). Une unité sans profil n'en a pas.
    /// </summary>
    [Fact]
    public void ObservationPoint_OnlyForUnitsWhoseProfileTheViewGives()
    {
        BattleState state = Start(
            BattleTestData.OpenMap(8, 3),
            [
                Member("P1", Side.Player, 1, 1, Direction.E, Infantry),
                Member("P2", Side.Player, 1, 2, Direction.E),
                Member("H1", Side.Hostile, 5, 1, Direction.W, Infantry, Posture.Prone),
            ]);
        Assert.Equal("H1[Sight]", Known(state));
        Assert.Equal("P1[Sight] P2[Sight]", Known(state, Side.Hostile));

        KnownUnit seen = state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("H1"));
        Assert.Null(seen.Profile);
        Assert.Null(BattleRules.ObservationPoint(seen, Cell));
        Assert.Equal(new ObservationPoint(7500, 1500, 350), BattleRules.ObservationPoint(Own(state, "H1"), Cell));
        Assert.Equal(new ObservationPoint(1500, 1500, 1650), BattleRules.ObservationPoint(Own(state, "P1"), Cell));
        Assert.Null(BattleRules.ObservationPoint(Own(state, "P2"), Cell));

        Assert.Throws<ArgumentNullException>(() => BattleRules.ObservationPoint(null!, Cell));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleRules.ObservationPoint(Own(state, "P1"), 0));
    }

    // ------------------------------------------------------------------------------------------------
    // Préfiltre de portée (A4)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// L'œil décalé élargit le préfiltre de portée. P, couchée en (1,1), a l'œil en (1 950 ; 1 500 ; 350) : 450 mm devant
    /// le centre face E, ou 450 mm à droite face N (volume couché de 1 000 mm de large, champ de 180°). H, debout en (8,1),
    /// a son coin le plus proche en (11 700 ; 1 200 ; 1 800) : d² = 9 750² + 300² + 1 450² = 97 255 000 ≤ 9 880² =
    /// 97 614 400 ; P la voit. Depuis le centre, d² = 10 200² + 300² + 1 450² = 106 232 500 : hors de portée. Sans
    /// élargissement, le préfiltre l'écarterait à tort : 2 × 10 500 − (600 + 600) = 19 800 &gt; 2 × 9 880 = 19 760. Le volume
    /// couché d'essai est centré sur sa case (sans ancrage) pour isoler le décalage de l'œil : ancré par la tête, un volume de
    /// 1 800 mm aurait son centre 750 mm derrière celui de la case, et l'œil ne pourrait être à 450 mm devant ce dernier qu'à
    /// 1 200 mm du centre du volume, hors de l'emprise (A2). Le préfiltre élargi de l'ancrage d'une cible couchée est
    /// éprouvé par <see cref="ObservationEyeAcceptanceTests"/>.
    /// </summary>
    [Theory]
    [InlineData(Direction.E, 600, 450, 0, 90)]
    [InlineData(Direction.N, 1000, 0, 450, 180)]
    public void Sight_RangePrefilter_IsWidenedByTheEyeOffset(Direction heading, int proneWidthMm, int forwardMm, int lateralMm, int fieldDegrees)
    {
        Assert.True((9750L * 9750) + (300 * 300) + (1450 * 1450) <= 9880L * 9880, "Prémisse : coin à portée depuis l'œil.");
        Assert.True((10200L * 10200) + (300 * 300) + (1450 * 1450) > 9880L * 9880, "Prémisse : coin hors de portée depuis le centre.");
        UnitProfile watcher = WithProne(350, forwardMm, lateralMm, new UnitBody(proneWidthMm, 1800m, 500m), fieldDegrees, rangeMm: 9880);
        BattleState state = Start(
            BattleTestData.OpenMap(10, 3),
            [
                Member("P", Side.Player, 1, 1, heading, watcher, Posture.Prone),
                Member("H", Side.Hostile, 8, 1, Direction.N),
            ]);
        EnginePoint eye = Perception.Eye(Real(state, "P"), Cell);
        Same(V(1950, 1500), V(eye.X, eye.Y), "œil de P");
        Assert.True(Perception.Sees(state.Map, Real(state, "P"), Real(state, "H")));
        Assert.Equal("H[Sight]", Known(state));
    }

    // ------------------------------------------------------------------------------------------------
    // Orientation vers une case (A6)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// <see cref="BattleRules.DirectionToward"/> : <c>null</c> pour la même case ; les huit pas et leurs multiples donnent leur
    /// direction ; exemples écrits à la main, dont des vecteurs voisins d'une limite de secteur (tan 22,5° ≈ 0,414 21 :
    /// 2/5 = 0,4 reste axial, 5/12 ≈ 0,416 7 et 29/70 ≈ 0,414 29 sont diagonaux, 41/99 ≈ 0,414 14 est axial) ; écarts
    /// extrêmes sans débordement.
    /// </summary>
    [Fact]
    public void DirectionToward_HandWrittenCases()
    {
        Assert.Null(BattleRules.DirectionToward(At(3, 4), At(3, 4)));
        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            (int columns, int rows) = direction.Offset();
            Assert.Equal(direction, BattleRules.DirectionToward(At(3, 4), At(3 + columns, 4 + rows)));
            Assert.Equal(direction, BattleRules.DirectionToward(At(3, 4), At(3 + (7 * columns), 4 + (7 * rows))));
        }

        (int Columns, int Rows, Direction Expected)[] cases =
        [
            (2, 1, Direction.SE), (1, 2, Direction.SE), (3, 1, Direction.E), (1, -2, Direction.NE), (-2, -1, Direction.NW),
            (-1, 3, Direction.S), (-3, 1, Direction.W), (5, 2, Direction.E), (12, 5, Direction.SE), (70, -29, Direction.NE),
            (99, 41, Direction.E), (-41, -99, Direction.N), (-29, 70, Direction.SW),
        ];
        foreach ((int columns, int rows, Direction expected) in cases)
        {
            Assert.True(expected == BattleRules.DirectionToward(At(0, 0), At(columns, rows)), $"({columns}, {rows}) : {expected} attendue.");
            Assert.True(expected == BattleRules.DirectionToward(At(-columns, -rows), At(0, 0)), $"({columns}, {rows}) depuis l'opposé.");
        }

        Assert.Equal(Direction.SE, BattleRules.DirectionToward(At(int.MinValue, int.MinValue), At(int.MaxValue, int.MaxValue)));
        Assert.Equal(Direction.W, BattleRules.DirectionToward(At(int.MaxValue, 0), At(int.MinValue, 1)));
        Assert.Equal(Direction.N, BattleRules.DirectionToward(At(int.MaxValue, int.MaxValue), At(int.MaxValue - 1, int.MinValue)));
    }

    /// <summary>
    /// Confrontation exhaustive, pour tout vecteur entier non nul de [−40, 40]², à un calcul indépendant en virgule flottante
    /// (test seulement) : l'angle compté du nord dans le sens horaire, arrondi au huitième de tour le plus proche. Aucun de
    /// ces vecteurs n'est à moins de 10⁻⁶ degré d'une limite de secteur (la limite est irrationnelle) : l'arrondi n'est
    /// jamais ambigu.
    /// </summary>
    [Fact]
    public void DirectionToward_MatchesTheNearestEighthOfTurn_ForEveryVectorOfASquare()
    {
        for (int columns = -40; columns <= 40; columns++)
        {
            for (int rows = -40; rows <= 40; rows++)
            {
                if (columns == 0 && rows == 0)
                {
                    continue;
                }

                double degrees = (Math.Atan2(columns, -rows) * 180 / Math.PI + 360) % 360;
                double eighths = degrees / 45;
                Assert.True(Math.Abs(eighths - Math.Floor(eighths) - 0.5) * 45 > 1e-6, $"({columns}, {rows}) trop proche d'une limite.");
                var expected = (Direction)((int)Math.Round(eighths, MidpointRounding.AwayFromZero) % 8);
                Assert.True(expected == BattleRules.DirectionToward(At(5, 5), At(5 + columns, 5 + rows)), $"({columns}, {rows}) : {expected} attendue.");
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Rotation directe vers une case (A7)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Carte ouverte de 10 × 8. P1 (2,2) W tourne le dos à H1 (6,2) W, qui la voit ; P3 (2,4) N a, à 50 mm à l'est, H2 cachée,
    /// de 2 300 mm de large ; P2, aveugle, n'a qu'1 TU ; P5 (1,7) N, aveugle, a au nord un corps caché D (1,6) de 600 × 2 200 ;
    /// P6 n'a pas de profil ; P7, inapte, regarde au sud. Le Joueur ne connaît personne.
    /// </summary>
    private static BattleState TowardBattle() => Start(
        BattleTestData.OpenMap(10, 8),
        [
            Member("P1", Side.Player, 2, 2, Direction.W, Infantry),
            Member("P2", Side.Player, 8, 7, Direction.S, Infantry with { ViewRangeMm = 0 }, resources: Resources(1, 100)),
            Member("P3", Side.Player, 2, 4, Direction.N, Infantry),
            Member("P5", Side.Player, 1, 7, Direction.N, Infantry with { ViewRangeMm = 0 }),
            Member("P6", Side.Player, 8, 1, Direction.N),
            Member("P7", Side.Player, 5, 6, Direction.S, Infantry, condition: UnitCondition.ConsciousUnfit),
            Member("H1", Side.Hostile, 6, 2, Direction.W, Infantry),
            Member("H2", Side.Hostile, 3, 4, Direction.N, body: new UnitBody(2300m, 600m, 1800m)),
            Member("D", Side.Neutral, 1, 6, Direction.N, posture: Posture.Prone, condition: UnitCondition.Dead, body: new UnitBody(600m, 2200m, 500m)),
        ]);

    /// <summary>
    /// La rotation directe est la rotation volontaire vers <see cref="BattleRules.DirectionToward"/>, sans autre règle :
    /// pour chaque case désignée, le résultat de <see cref="BattleRules.RotateToward"/> est celui de
    /// <see cref="BattleRules.Rotate"/> vers cette orientation (refus, coût, sens, état, perception, événements, message) :
    /// demi-tour libre et repérage (P1 vers H1), rotation bloquée par une unité cachée révélée sans coût (P3 vers l'est),
    /// TU insuffisantes (P2), rencontre d'un corps caché qui disparaît (P5), orientation déjà dans le secteur de la case
    /// (« inchangée »), case hors de la carte (géométrie pure, sans contrôle de carte).
    /// </summary>
    [Fact]
    public void RotateToward_IsTheVoluntaryRotationTowardTheCellSector_WithNoOtherRule()
    {
        BattleState start = TowardBattle();
        Assert.Equal("", Known(start));

        (string Unit, GridPosition Cell, Direction Expected)[] designations =
        [
            ("P1", At(6, 2), Direction.E),
            ("P1", At(5, 3), Direction.E),
            ("P1", At(4, 3), Direction.SE),
            ("P1", At(5, 4), Direction.SE),
            ("P1", At(2, 0), Direction.N),
            ("P1", At(-5, 2), Direction.W),
            ("P1", At(40, 3), Direction.E),
            ("P3", At(5, 4), Direction.E),
            ("P3", At(3, 1), Direction.N),
            ("P3", At(0, 6), Direction.SW),
            ("P2", At(5, 7), Direction.W),
            ("P5", At(4, 7), Direction.E),
        ];
        foreach ((string id, GridPosition cell, Direction expected) in designations)
        {
            BattleUnit actor = Real(start, id);
            Assert.Equal(expected, BattleRules.DirectionToward(actor.Position, cell));
            UnitActionResult toward = BattleRules.RotateToward(start, Id(id), cell);
            CheckAction(start, toward);
            AssertSameResult(start, BattleRules.Rotate(start, Id(id), expected), toward, $"{id} vers {cell}");
        }

        UnitActionResult turned = BattleRules.RotateToward(start, Id("P1"), At(6, 2));
        Assert.True(turned.Accepted, turned.Message);
        Assert.Equal("P1 tourne vers E, sens horaire ; coût : 4 TU. H1 repérée (vue).", turned.Message);
        UnitActionResult blocked = BattleRules.RotateToward(start, Id("P3"), At(5, 4));
        Assert.Equal((ActionRefusal.Blocked, new StepCost(2, 0)), (blocked.ActionRefusal, blocked.Cost!.Value));
        Assert.Equal("H2[Obstruction]", Known(blocked.State));
        UnitActionResult met = BattleRules.RotateToward(start, Id("P5"), At(4, 7));
        Assert.Equal("P5 tourne vers E, sens horaire ; coût : 2 TU. D rencontrée (rotation). D n'est plus visible.", met.Message);
        Assert.Equal(ActionRefusal.InsufficientTu, BattleRules.RotateToward(start, Id("P2"), At(5, 7)).ActionRefusal);
    }

    /// <summary>
    /// Refus de commande de <see cref="BattleRules.Rotate"/>, dans le même ordre et avec les mêmes messages, sans orientation
    /// demandée : bataille non commencée, unité inexistante ou cachée (même réponse), d'un autre camp, inapte, sans profil ;
    /// ils précèdent le cas de la case de l'unité elle-même, qui est ensuite « inchangée », sans coût, même sans TU.
    /// </summary>
    [Fact]
    public void RotateToward_CommandRefusalsFirst_ThenItsOwnCellIsUnchanged()
    {
        BattleState start = TowardBattle();
        BattleState created = BattleTestData.Created(NewScenario(start.Map, [Member("P1", Side.Player, 2, 2, Direction.W, Infantry)]));
        BattleState sighted = BattleRules.Rotate(start, Id("P1"), Direction.E).State;
        Assert.Equal("H1[Sight]", Known(sighted));
        (BattleState State, string Unit, GridPosition Cell, BattleCommandRefusal Expected)[] refusals =
        [
            (created, "P1", At(2, 2), BattleCommandRefusal.NotStarted),
            (start, "X9", At(2, 2), BattleCommandRefusal.UnknownUnit),
            (start, "H2", At(3, 4), BattleCommandRefusal.UnknownUnit),
            (start, "H1", At(6, 2), BattleCommandRefusal.UnknownUnit),
            (sighted, "H1", At(6, 2), BattleCommandRefusal.NotOwnUnit),
            (start, "P7", At(5, 6), BattleCommandRefusal.UnitNotFit),
            (start, "P6", At(8, 1), BattleCommandRefusal.NoProfile),
            (start, "P6", At(8, 5), BattleCommandRefusal.NoProfile),
        ];
        foreach ((BattleState state, string id, GridPosition cell, BattleCommandRefusal expected) in refusals)
        {
            UnitActionResult toward = BattleRules.RotateToward(state, Id(id), cell);
            UnitActionResult rotate = BattleRules.Rotate(state, Id(id), Direction.E);
            Assert.Equal((expected, ActionRefusal.None, UnitActionKind.Rotation), (toward.Refusal, toward.ActionRefusal, toward.Kind));
            Assert.Null(toward.RequestedOrientation);
            Assert.Null(toward.Cost);
            Assert.Same(state, toward.State);
            Assert.Equal(rotate.Refusal, toward.Refusal);
            Assert.Equal(rotate.Message, toward.Message);
            CheckAction(state, toward);
        }

        UnitActionResult hidden = BattleRules.RotateToward(start, Id("H2"), At(3, 4));
        UnitActionResult missing = BattleRules.RotateToward(start, Id("X9"), At(3, 4));
        Assert.Equal(missing.Message.Replace("X9", "H2", StringComparison.Ordinal), hidden.Message);

        foreach ((string id, Direction orientation) in new[] { ("P1", Direction.W), ("P2", Direction.S) })
        {
            UnitActionResult same = BattleRules.RotateToward(start, Id(id), Real(start, id).Position);
            Assert.Equal((BattleCommandRefusal.None, ActionRefusal.Unchanged, (StepCost?)null, (Direction?)orientation), (same.Refusal, same.ActionRefusal, same.Cost, same.RequestedOrientation));
            Assert.Same(start, same.State);
            Assert.Equal($"{id} est déjà orientée {orientation} : aucune rotation, aucun coût.", same.Message);
            CheckAction(start, same);
        }

        Assert.Throws<ArgumentNullException>(() => BattleRules.RotateToward(null!, Id("P1"), At(0, 0)));
    }

    /// <summary>Deux résultats d'action identiques : refus, coût, sens, demande, événements, message, unités, connaissances et perception.</summary>
    private static void AssertSameResult(BattleState start, UnitActionResult expected, UnitActionResult actual, string context)
    {
        Assert.True(
            (expected.Refusal, expected.ActionRefusal, expected.Cost, expected.Rotation, expected.RequestedOrientation, expected.Kind)
            == (actual.Refusal, actual.ActionRefusal, actual.Cost, actual.Rotation, actual.RequestedOrientation, actual.Kind),
            $"{context} : {actual.Message} au lieu de {expected.Message}");
        Assert.Equal(expected.Message, actual.Message);
        Assert.Equal(expected.Events, actual.Events);
        Assert.Equal(Ids(expected.RevealedByObstruction), Ids(actual.RevealedByObstruction));
        Assert.Equal(Ids(expected.Encountered), Ids(actual.Encountered));
        Assert.Equal(Ids(expected.Sighted), Ids(actual.Sighted));
        Assert.Equal(Ids(expected.Disappeared), Ids(actual.Disappeared));
        Assert.Equal(ReferenceEquals(start, expected.State), ReferenceEquals(start, actual.State));
        Assert.Equal(expected.State.Units, actual.State.Units);
        Assert.Equal(expected.State.Obstructions, actual.State.Obstructions);
        Assert.Equal<Observation>(expected.State.Perception.Sightings, actual.State.Perception.Sightings);
        Assert.Equal<Observation>(expected.State.Perception.Contacts, actual.State.Perception.Contacts);
        foreach (Side side in Enum.GetValues<Side>())
        {
            Assert.Equal(Known(expected.State, side), Known(actual.State, side));
        }
    }
}
