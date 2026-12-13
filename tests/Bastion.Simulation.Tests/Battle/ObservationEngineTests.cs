using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Tests de développement du moteur (LOT-1T, MEC-0007) : validation des profils (M7-C01), perception visuelle et contact
/// au repos de tous les camps (M7-C06, M7-C07, M7-C09), sources de la vue, recalcul incrémental, changement de posture
/// (M7-C03), rotation volontaire (M7-C04), découverte et interruption de la marche (M7-C08) et non-fuite (M7-C10). Les
/// critères d'acceptation du mandat relèvent des tests d'acceptation, écrits par un agent distinct. Cases de 1 500 mm ;
/// repère : colonne vers l'est, ligne vers le sud ; profil d'essai « fantassin » du contrat (§2) : yeux à 1 650, 1 050
/// et 350 mm, champ de 90°, portée de 18 000 mm, 1 TU par huitième de tour. Couché, le gabarit de 600 × 1 800 × 500 mm
/// est ancré par la tête (décision du propriétaire du 12 décembre 2026) : centre du volume 750 mm derrière le centre de la
/// case, œil 750 mm devant le centre du volume, donc au-dessus du centre de la case, où il était avec le volume centré
/// de la première rédaction.
/// </summary>
public class ObservationEngineTests
{
    private static readonly PostureCosts Transitions =
        new(new StepCost(4, 0), new StepCost(4, 0), new StepCost(8, 0), new StepCost(8, 0), new StepCost(4, 0), new StepCost(4, 0));

    private static readonly UnitProfile Infantry = new(
        "fantassin",
        new PostureShape(new UnitBody(600m, 600m, 1800m), 1650),
        new PostureShape(new UnitBody(600m, 600m, 1200m), 1050),
        new PostureShape(new UnitBody(600m, 1800m, 500m, -750m), 350, 750),
        90,
        18000,
        1,
        Transitions);

    /// <summary>Profil de portée nulle : l'unité ne voit rien, mais tourne, change de posture et touche.</summary>
    private static readonly UnitProfile Blind = Infantry with { TypeName = "aveugle", ViewRangeMm = 0 };

    /// <summary>
    /// Unité dotée d'un profil, dont l'emprise est le volume du profil pour sa posture ; sans récupération, pour que ses
    /// soldes ne changent pas à l'entrée de phase.
    /// </summary>
    private static BattleUnitSetup Soldier(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit,
        UnitProfile? profile = null,
        int tu = 60,
        int energy = 100)
    {
        UnitProfile chosen = profile ?? Infantry;
        return new BattleUnitSetup(Id(id), side, condition, posture, At(column, row), orientation, chosen.ShapeOf(posture).Body, new UnitResources(60, 0, 100, 0, tu, energy), chosen);
    }

    /// <summary>Unité sans profil, d'emprise quelconque.</summary>
    private static BattleUnitSetup Lump(string id, Side side, UnitCondition condition, int column, int row, Direction orientation, UnitBody body, Posture posture = Posture.Standing) =>
        new(Id(id), side, condition, posture, At(column, row), orientation, body, Profile(60, 100));

    private static BattleState Battle(TacticalMap map, IEnumerable<BattleUnitSetup> units, params DeclaredKnowledge[] declared) =>
        Begun(Scenario(map, units, declared) with { MovementRules = MovementRules.Initial }).State;

    /// <summary>Unités d'un autre camp de la vue de <paramref name="side"/>, avec leurs sources : « H1[Contact,Sight] N1[Sight] ».</summary>
    private static string Known(BattleState state, Side side = Side.Player) =>
        string.Join(" ", state.ViewOf(side).Units.Where(unit => unit.Side != side).Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]"));

    private static string[] Ids(IEnumerable<KnownUnit> units) => units.Select(unit => unit.Id.Value).ToArray();

    private static string[] Ids(IEnumerable<UnitId> units) => units.Select(unit => unit.Value).ToArray();

    private static BattleUnit Real(BattleState state, string id) => state.Units.Single(unit => unit.Id == Id(id));

    /// <summary>La perception stockée est celle qu'un calcul complet donnerait sur l'état physique courant (M7-C09).</summary>
    private static void AssertPerceptionIsFresh(BattleState state)
    {
        Perception full = Perception.Compute(state.Map, state.Units);
        Assert.Equal<Observation>(full.Sightings, state.Perception.Sightings);
        Assert.Equal<Observation>(full.Contacts, state.Perception.Contacts);
    }

    // ------------------------------------------------------------------------------------------------
    // Profils (M7-C01)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Une erreur <see cref="BattleSetupErrorCode.InvalidProfile"/> par unité, qui liste tous les défauts du profil, et une
    /// erreur <see cref="BattleSetupErrorCode.BodyInconsistentWithProfile"/> quand l'emprise n'est pas le volume du profil
    /// pour la posture ; elles s'insèrent dans le tri canonique des erreurs, et la création est refusée en bloc.
    /// </summary>
    [Fact]
    public void Profiles_InvalidOrInconsistent_AreRefusedAtCreation_WithAllTheirDefects()
    {
        UnitProfile broken = Infantry with
        {
            TypeName = " ",
            Standing = new PostureShape(new UnitBody(600m, 600m, 1800m), 0),
            Kneeling = new PostureShape(new UnitBody(600m, 600m, 1200m), 1201),
            FieldOfViewDegrees = 45,
            ViewRangeMm = -1,
            RotationTuPerEighth = -1,
            PostureCosts = Transitions with { StandingToKneeling = new StepCost(-1, 0), ProneToKneeling = new StepCost(0, -2) },
        };
        BattleUnitSetup[] units =
        [
            Soldier("P1", Side.Player, 0, 0, Direction.N),
            Soldier("P2", Side.Player, 2, 0, Direction.N, profile: broken),
            Soldier("P3", Side.Player, 4, 0, Direction.N) with { Body = Wide },
            Soldier("P4", Side.Player, 0, 2, Direction.N, profile: broken) with { Body = Kneeling },
            Soldier("P5", Side.Player, 2, 2, Direction.N) with { Resources = new UnitResources(60, 60, 100, 20, 61, 100) },
        ];
        BattleCreation creation = BattleRules.Create(Scenario(OpenMap(6, 4), units));
        Assert.False(creation.Succeeded);
        Assert.Equal(
            [
                (BattleSetupErrorCode.ResourceOutOfBounds, "P5"),
                (BattleSetupErrorCode.InvalidProfile, "P2"),
                (BattleSetupErrorCode.InvalidProfile, "P4"),
                (BattleSetupErrorCode.BodyInconsistentWithProfile, "P3"),
                (BattleSetupErrorCode.BodyInconsistentWithProfile, "P4"),
            ],
            Signature(creation.Errors));
        string message = creation.Errors.Single(error => error.Code == BattleSetupErrorCode.InvalidProfile && error.Units[0] == Id("P2")).Message;
        foreach (string defect in new[]
        {
            "nom de type vide ou blanc", "yeux à 0 mm en posture debout", "yeux à 1201 mm en posture agenouillée", "champ de vision de 45°",
            "portée de -1 mm", "coût de rotation de -1 TU", "transition debout → agenouillée à -1 TU", "transition couchée → agenouillée à 0 TU et -2",
        })
        {
            Assert.Contains(defect, message, StringComparison.Ordinal);
        }

        Assert.Contains("n'est pas le volume de son profil en posture debout", creation.Errors.Single(error => error.Units[0] == Id("P3") && error.Code == BattleSetupErrorCode.BodyInconsistentWithProfile).Message);

        // Profil valide : créé ; le profil n'est restitué que dans la vue du camp de l'unité.
        BattleState state = Battle(OpenMap(6, 4), [Soldier("P1", Side.Player, 0, 0, Direction.S), Soldier("H1", Side.Hostile, 5, 3, Direction.N)], Declare(Side.Player, "H1"));
        Assert.Same(Infantry, state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("P1")).Profile);
        Assert.Null(state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id("H1")).Profile);
        Assert.Same(Infantry, state.ViewOf(Side.Hostile).Units.Single(unit => unit.Id == Id("H1")).Profile);
    }

    // ------------------------------------------------------------------------------------------------
    // Perception (M7-C06, M7-C07, M7-C09)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Vue à distance, partage immédiat dans le camp, mêmes règles pour les trois camps, portée. P1 (1,2) E voit H1 (12,2)
    /// à 16 200 mm de ses coins ; P2 (1,4) N ne la voit pas, mais le camp la connaît. H1, orientée W, voit P1 et P2 ; H2
    /// (14,0) S voit N1 (15,2) ; N1, orientée W, voit H1 ; H2 et N1 sont hors de portée de P1 (19 200 mm et plus).
    /// </summary>
    [Fact]
    public void Sight_AtDistance_IsSharedBySide_WithTheSameRulesForAllSides()
    {
        BattleState state = Battle(
            OpenMap(16, 6),
            [
                Soldier("P1", Side.Player, 1, 2, Direction.E),
                Soldier("P2", Side.Player, 1, 4, Direction.N),
                Soldier("H1", Side.Hostile, 12, 2, Direction.W),
                Soldier("H2", Side.Hostile, 14, 0, Direction.S),
                Soldier("N1", Side.Neutral, 15, 2, Direction.W),
            ]);
        Assert.Equal("H1[Sight]", Known(state));
        Assert.Equal("N1[Sight] P1[Sight] P2[Sight]", Known(state, Side.Hostile));
        Assert.Equal("H1[Sight]", Known(state, Side.Neutral));
        Assert.True(Perception.Sees(state.Map, Real(state, "P1"), Real(state, "H1")));
        Assert.False(Perception.Sees(state.Map, Real(state, "P2"), Real(state, "H1")));
        Assert.Equal([Id("P1")], state.Perception.Sightings.Where(pair => pair.Target == Id("H1") && pair.ObserverSide == Side.Player).Select(pair => pair.Observer));
        AssertPerceptionIsFresh(state);
    }

    /// <summary>
    /// Les unités inconscientes ou mortes ne voient ni ne touchent rien (M7-C09) mais restent découvrables : P1,
    /// inconsciente et orientée vers H1, ne la voit pas ; P2, morte, recouverte par H2 consciente, ne la touche pas ; H1
    /// voit P1 et P2, H2 touche P2. Une unité sans profil ne voit rien mais touche (M7-C01) ; un corps se découvre à la vue.
    /// </summary>
    [Fact]
    public void UnconsciousAndDeadUnits_ContributeNothing_ProfilelessUnitsOnlyTouch_BodiesAreDiscoverable()
    {
        BattleState state = Battle(
            OpenMap(8, 5),
            [
                Soldier("P1", Side.Player, 1, 2, Direction.E, Posture.Prone, UnitCondition.Unconscious),
                Soldier("P2", Side.Player, 2, 3, Direction.N, Posture.Prone, UnitCondition.Dead),
                Soldier("H1", Side.Hostile, 5, 2, Direction.W),
                Lump("H2", Side.Hostile, UnitCondition.ConsciousFit, 3, 3, Direction.N, Wide),
            ]);
        Assert.Equal("", Known(state));
        Assert.Equal("P1[Sight] P2[Contact,Sight]", Known(state, Side.Hostile));
        Assert.DoesNotContain(state.Perception.Sightings.Concat(state.Perception.Contacts), pair => pair.Observer == Id("P1") || pair.Observer == Id("P2"));

        BattleState other = Battle(
            OpenMap(8, 5),
            [
                Lump("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1, Direction.N, Standing),
                Lump("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 1, Direction.N, Wide),
                Soldier("P2", Side.Player, 1, 4, Direction.E),
                Soldier("H2", Side.Hostile, 6, 4, Direction.E, Posture.Prone, UnitCondition.Dead), // E : gabarit couché de 1 800 mm, N sortirait de la carte par la ligne 4
            ]);
        Assert.Equal("H1[Contact] H2[Sight]", Known(other));
        Assert.Equal("P1[Contact]", Known(other, Side.Hostile));
        Assert.DoesNotContain(other.Perception.Sightings, pair => pair.Observer == Id("P1") || pair.Observer == Id("H1"));
    }

    /// <summary>
    /// Composition des sources (M7-C09) dans l'ordre de <see cref="KnowledgeBasis"/> : H1, déclarée, touchée par P1 et vue
    /// par P2, a les trois sources ; H2, cachée, révélée par le blocage d'une rotation de P3, puis vue par P4 après sa
    /// rotation, a l'obstruction et la vue ; la vue de H2 ne la fait pas « repérer » de nouveau, elle était connue.
    /// </summary>
    [Fact]
    public void ViewOf_ListsEveryActiveSource_InCanonicalOrder()
    {
        BattleState state = Battle(
            OpenMap(10, 6),
            [
                Lump("P1", Side.Player, UnitCondition.ConsciousFit, 1, 1, Direction.N, Standing),
                Lump("H1", Side.Hostile, UnitCondition.ConsciousFit, 2, 1, Direction.N, Wide),
                Soldier("P2", Side.Player, 2, 4, Direction.N),
                Soldier("P3", Side.Player, 5, 1, Direction.N),
                Lump("H2", Side.Hostile, UnitCondition.ConsciousFit, 6, 1, Direction.N, new UnitBody(2300m, 600m, 1800m)),
                Soldier("P4", Side.Player, 9, 4, Direction.S),
            ],
            Declare(Side.Player, "H1"));
        Assert.Equal("H1[Declared,Contact,Sight]", Known(state));

        UnitActionResult blocked = BattleRules.Rotate(state, Id("P3"), Direction.E);
        Assert.Equal(ActionRefusal.Blocked, blocked.ActionRefusal);
        Assert.Equal(["H2"], Ids(blocked.RevealedByObstruction));
        Assert.Equal("H1[Declared,Contact,Sight] H2[Obstruction]", Known(blocked.State));

        UnitActionResult turned = BattleRules.Rotate(blocked.State, Id("P4"), Direction.NW);
        Assert.True(turned.Accepted, turned.Message);
        Assert.Empty(turned.Sighted);
        Assert.Equal("H1[Declared,Contact,Sight] H2[Obstruction,Sight]", Known(turned.State));
        AssertPerceptionIsFresh(turned.State);
    }

    /// <summary>
    /// Perception stockée (M7-C09) : après chaque action qui change l'état physique, elle égale le calcul complet ; une
    /// fin de phase et un changement de tour la réutilisent telle quelle.
    /// </summary>
    [Fact]
    public void StoredPerception_IsIncrementallyFresh_AndReusedWhenNothingPhysicalChanges()
    {
        TacticalMap map = new TacticalMapBuilder(12, 8, 1500m)
            .Block(At(4, 2), 1300).Block(At(6, 5)).AddWall(At(8, 1), Direction.S, WallType.Standard).Build();
        BattleState state = Battle(
            map,
            [
                Soldier("P1", Side.Player, 1, 2, Direction.E),
                Soldier("P2", Side.Player, 1, 5, Direction.NE),
                Soldier("P3", Side.Player, 3, 6, Direction.E, Posture.Kneeling),
                Soldier("H1", Side.Hostile, 9, 2, Direction.W),
                Soldier("H2", Side.Hostile, 10, 6, Direction.W, Posture.Kneeling),
                Soldier("H3", Side.Hostile, 8, 4, Direction.N, Posture.Prone, UnitCondition.Dead),
                Soldier("N1", Side.Neutral, 5, 0, Direction.S),
            ]);
        AssertPerceptionIsFresh(state);

        Func<BattleState, BattleState>[] actions =
        [
            current => BattleRules.ChangePosture(current, Id("P1"), Posture.Kneeling).State,
            current => BattleRules.Rotate(current, Id("P2"), Direction.SE).State,
            current => BattleRules.ChangePosture(current, Id("P3"), Posture.Standing).State,
            current => BattleRules.OrderWalk(current, Id("P3"), At(5, 7)).State,
            current => BattleRules.ChangePosture(current, Id("P1"), Posture.Standing).State,
            current => BattleRules.OrderWalk(current, Id("P1"), At(3, 4)).State,
            current => BattleRules.Rotate(current, Id("P1"), Direction.W).State,
        ];
        foreach (Func<BattleState, BattleState> action in actions)
        {
            BattleState next = action(state);
            Assert.NotSame(state, next);
            AssertPerceptionIsFresh(next);
            state = next;
        }

        BattleProgress turn = BattleRules.EndPlayerPhase(state);
        Assert.True(turn.Accepted, turn.Message);
        Assert.Same(state.Perception, turn.State.Perception);
        Assert.Equal(Known(state), Known(turn.State));
    }

    // ------------------------------------------------------------------------------------------------
    // Changement de posture (M7-C03)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Carte de 10 × 6 avec une caisse de 1 300 mm en (4,2). P1 (3,2) E voit H1 (9,2) W par-dessus la caisse, et H1 la
    /// voit ; agenouillées, ni l'une ni l'autre ne verrait plus. P2 n'a que 3 TU ; P3 (1,4) W a, à 50 mm à l'est, H2
    /// cachée, de 2 300 mm de large ; P4 (1,1) W a, à 50 mm à l'est, un corps caché (H3, en (2,1)) de 2 300 mm de long, couché dans le sens
    /// de son orientation (E) ; P3 et P4, couchées face à l'ouest (gabarit ancré par la tête), s'étendent de 150 mm devant le
    /// centre de leur case à 1 650 mm derrière, donc vers l'est, l'œil au-dessus du centre de leur case, sans voir ce qui est
    /// derrière elles ; P5 a un profil dont le volume couché d'essai, centré, de 1 600 mm de long, déborde de la carte en
    /// (9,0) ; P6 n'a pas de profil ; P7 est inapte.
    /// </summary>
    private static BattleState PostureBattle(UnitProfile? p2Profile = null, int p2Energy = 100) => Battle(
        new TacticalMapBuilder(10, 6, 1500m).Block(At(4, 2), 1300).Build(),
        [
            Soldier("P1", Side.Player, 3, 2, Direction.E),
            Soldier("P2", Side.Player, 6, 5, Direction.S, profile: p2Profile, tu: 3, energy: p2Energy),
            Soldier("P3", Side.Player, 1, 4, Direction.W),
            Soldier("P4", Side.Player, 1, 1, Direction.W), // couchée, ancrée par la tête : de x = 1 350 (tête) à 3 150 (pieds), sur H3 (x ≥ 1 850)
            Soldier("P5", Side.Player, 9, 0, Direction.N, profile: Infantry with { TypeName = "grand", Prone = new PostureShape(new UnitBody(600m, 1600m, 500m), 350) }),
            Lump("P6", Side.Player, UnitCondition.ConsciousFit, 7, 3, Direction.N, Standing),
            Soldier("P7", Side.Player, 8, 5, Direction.S, condition: UnitCondition.ConsciousUnfit),
            Soldier("H1", Side.Hostile, 9, 2, Direction.W),
            Lump("H2", Side.Hostile, UnitCondition.ConsciousFit, 2, 4, Direction.N, new UnitBody(2300m, 600m, 1800m)),
            Lump("H3", Side.Hostile, UnitCondition.Dead, 2, 1, Direction.E, new UnitBody(600m, 2300m, 500m), Posture.Prone),
        ]);

    [Fact]
    public void ChangePosture_ChecksInOrder_RefusalsAreAtomic_AcceptedActionUpdatesBodyEyesAndPerception()
    {
        BattleState start = PostureBattle();
        Assert.Equal("H1[Sight]", Known(start));
        Assert.True(start.Perception.Sees(Side.Hostile, Id("P1")));

        // 1. Refus de commande : non commencée, inexistante ou cachée (même réponse), autre camp, inapte, sans profil.
        BattleState created = Created(Scenario(start.Map, [Soldier("P1", Side.Player, 3, 2, Direction.E)]) with { MovementRules = MovementRules.Initial });
        Assert.Equal(BattleCommandRefusal.NotStarted, BattleRules.ChangePosture(created, Id("P1"), Posture.Kneeling).Refusal);
        UnitActionResult hidden = BattleRules.ChangePosture(start, Id("H2"), Posture.Kneeling);
        UnitActionResult missing = BattleRules.ChangePosture(start, Id("X9"), Posture.Kneeling);
        Assert.Equal((BattleCommandRefusal.UnknownUnit, BattleCommandRefusal.UnknownUnit), (hidden.Refusal, missing.Refusal));
        Assert.Equal(missing.Message.Replace("X9", "H2", StringComparison.Ordinal), hidden.Message);
        Assert.Equal(BattleCommandRefusal.NotOwnUnit, BattleRules.ChangePosture(start, Id("H1"), Posture.Kneeling).Refusal);
        Assert.Equal(BattleCommandRefusal.UnitNotFit, BattleRules.ChangePosture(start, Id("P7"), Posture.Kneeling).Refusal);
        UnitActionResult noProfile = BattleRules.ChangePosture(start, Id("P6"), Posture.Kneeling);
        Assert.Equal(BattleCommandRefusal.NoProfile, noProfile.Refusal);
        Assert.StartsWith("Changement de posture de P6 refusé : ", noProfile.Message, StringComparison.Ordinal);
        foreach (UnitActionResult refused in new[] { hidden, missing, noProfile })
        {
            Assert.Same(start, refused.State);
            Assert.Null(refused.Cost);
            Assert.False(refused.Accepted);
        }

        // 2. Inchangée : aucun coût.
        UnitActionResult same = BattleRules.ChangePosture(start, Id("P1"), Posture.Standing);
        Assert.Equal((ActionRefusal.Unchanged, (StepCost?)null), (same.ActionRefusal, same.Cost));
        Assert.Same(start, same.State);
        Assert.Equal("P1 est déjà en posture debout : aucun changement, aucun coût.", same.Message);

        // 3. Ressources, avant la place : rien n'est révélé, même quand un bloqueur caché refuserait la place.
        UnitActionResult poor = BattleRules.ChangePosture(start, Id("P2"), Posture.Kneeling);
        Assert.Equal((ActionRefusal.InsufficientTu, new StepCost(4, 0)), (poor.ActionRefusal, poor.Cost!.Value));
        Assert.Equal("Changement de posture de P2 vers la posture agenouillée refusé : TU insuffisantes (4 requises, 3 disponibles).", poor.Message);
        Assert.Same(start, poor.State);
        BattleState tired = PostureBattle(Infantry with { PostureCosts = Transitions with { StandingToKneeling = new StepCost(2, 5) } }, p2Energy: 2);
        UnitActionResult weak = BattleRules.ChangePosture(tired, Id("P2"), Posture.Kneeling);
        Assert.Equal(ActionRefusal.InsufficientEnergy, weak.ActionRefusal);
        Assert.Equal("Changement de posture de P2 vers la posture agenouillée refusé : énergie insuffisante (5 requise, 2 disponible).", weak.Message);
        Assert.Same(tired, weak.State);
        BattleState sparse = Battle(start.Map, start.Units.Select(unit => SetupOf(unit, unit.Id == Id("P3") ? 7 : unit.Resources.Tu)));
        UnitActionResult unpaid = BattleRules.ChangePosture(sparse, Id("P3"), Posture.Prone);
        Assert.Equal(ActionRefusal.InsufficientTu, unpaid.ActionRefusal);
        Assert.Empty(unpaid.RevealedByObstruction);
        Assert.Same(sparse, unpaid.State);

        // 4. Place : bord de la carte (rien à révéler), puis unité consciente cachée (révélée par obstruction, sans coût).
        UnitActionResult border = BattleRules.ChangePosture(start, Id("P5"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, border.ActionRefusal);
        Assert.Same(start, border.State);
        Assert.Equal("Changement de posture de P5 vers la posture couchée refusé : place insuffisante pour le volume de cette posture.", border.Message);
        UnitActionResult blocked = BattleRules.ChangePosture(start, Id("P3"), Posture.Prone);
        Assert.Equal((ActionRefusal.Blocked, new StepCost(8, 0)), (blocked.ActionRefusal, blocked.Cost!.Value));
        Assert.Equal(["H2"], Ids(blocked.RevealedByObstruction));
        Assert.Equal([KnowledgeBasis.Obstruction], blocked.RevealedByObstruction[0].Bases);
        Assert.Equal(start.Units, blocked.State.Units);
        Assert.Same(start.Perception, blocked.State.Perception);
        Assert.Equal("H1[Sight] H2[Obstruction]", Known(blocked.State));
        Assert.Equal(
            "Changement de posture de P3 vers la posture couchée refusé : place insuffisante pour le volume de cette posture. H2 révélée par blocage.",
            blocked.Message);
        UnitActionResult again = BattleRules.ChangePosture(blocked.State, Id("P3"), Posture.Prone);
        Assert.Equal(ActionRefusal.Blocked, again.ActionRefusal);
        Assert.Empty(again.RevealedByObstruction);
        Assert.Same(blocked.State, again.State);

        // L'obstruction dure à travers les actions acceptées de P3 et cesse à son premier pas de marche accepté (vers l'ouest,
        // dans le sens de son orientation, sans rotation).
        UnitActionResult kneel3 = BattleRules.ChangePosture(blocked.State, Id("P3"), Posture.Kneeling);
        Assert.True(kneel3.Accepted, kneel3.Message);
        Assert.Equal("H1[Sight] H2[Obstruction]", Known(kneel3.State));
        Assert.Equal(BattleCommandRefusal.NotStanding, BattleRules.OrderWalk(kneel3.State, Id("P3"), At(0, 4)).Refusal);
        UnitActionResult stand3 = BattleRules.ChangePosture(kneel3.State, Id("P3"), Posture.Standing);
        WalkResult step = BattleRules.OrderWalk(stand3.State, Id("P3"), At(0, 4));
        Assert.True(Assert.Single(step.Steps).Outcome.Accepted, step.Message);
        Assert.Equal(["H2"], Ids(step.Steps[0].Disappeared));
        Assert.Equal("H1[Sight]", Known(step.State));

        // 5. Acceptée : coût débité, posture, volume et yeux actualisés, perception réévaluée (la caisse masque H1).
        UnitActionResult kneel = BattleRules.ChangePosture(start, Id("P1"), Posture.Kneeling);
        Assert.True(kneel.Accepted, kneel.Message);
        BattleUnit kneeling = Real(kneel.State, "P1");
        Assert.Equal((Posture.Kneeling, Kneeling, 56, 100), (kneeling.Posture, kneeling.Body, kneeling.Resources.Tu, kneeling.Resources.Energy));
        Assert.Equal(0, Perception.Eye(kneeling, 1500).Z.CompareTo(1050));
        Assert.Equal(["H1"], Ids(kneel.Disappeared));
        Assert.Equal("", Known(kneel.State));
        Assert.False(kneel.State.Perception.Sees(Side.Hostile, Id("P1")));
        Assert.Equal("P1 passe en posture agenouillée ; coût : 4 TU, 0 d'énergie. H1 n'est plus visible.", kneel.Message);
        AssertPerceptionIsFresh(kneel.State);
        Assert.Equal(BattleCommandRefusal.NotStanding, BattleRules.OrderWalk(kneel.State, Id("P1"), At(3, 3)).Refusal);

        UnitActionResult stand = BattleRules.ChangePosture(kneel.State, Id("P1"), Posture.Standing);
        Assert.True(stand.Accepted, stand.Message);
        Assert.Equal(["H1"], Ids(stand.Sighted));
        Assert.Equal([KnowledgeBasis.Sight], stand.Sighted[0].Bases);
        Assert.Equal("P1 passe en posture debout ; coût : 4 TU, 0 d'énergie. H1 repérée (vue).", stand.Message);
        Assert.Equal(52, Real(stand.State, "P1").Resources.Tu);

        // Les corps sont traversables : P4 se couche sur le corps caché H3, qu'elle détecte au contact.
        UnitActionResult lie = BattleRules.ChangePosture(start, Id("P4"), Posture.Prone);
        Assert.True(lie.Accepted, lie.Message);
        Assert.Equal("H1[Sight] H3[Contact]", Known(lie.State));
        Assert.Empty(lie.Sighted);
        Assert.Equal("P4 passe en posture couchée ; coût : 8 TU, 0 d'énergie. H3 détectée au contact.", lie.Message);

        Assert.Throws<ArgumentOutOfRangeException>(() => BattleRules.ChangePosture(start, Id("P1"), (Posture)9));
    }

    /// <summary>Description de création d'une unité réelle, avec un solde de TU donné.</summary>
    private static BattleUnitSetup SetupOf(BattleUnit unit, int tu) =>
        new(unit.Id, unit.Side, unit.Condition, unit.Posture, unit.Position, unit.Orientation, unit.Body, unit.Resources with { Tu = tu }, unit.Profile);

    // ------------------------------------------------------------------------------------------------
    // Rotation volontaire (M7-C04)
    // ------------------------------------------------------------------------------------------------

    /// <summary>P1 (2,2) W tourne le dos à H1 (6,2) W, qui la voit ; P2, aveugle, n'a qu'1 TU.</summary>
    [Fact]
    public void Rotate_CostsEighths_TakesTheShortestSense_AndReevaluatesSight()
    {
        BattleState start = Battle(
            OpenMap(10, 8),
            [
                Soldier("P1", Side.Player, 2, 2, Direction.W),
                Soldier("P2", Side.Player, 8, 7, Direction.S, profile: Blind, tu: 1),
                Soldier("H1", Side.Hostile, 6, 2, Direction.W),
            ]);
        Assert.Equal("", Known(start));
        Assert.Equal("P1[Sight]", Known(start, Side.Hostile));

        UnitActionResult same = BattleRules.Rotate(start, Id("P1"), Direction.W);
        Assert.Equal((ActionRefusal.Unchanged, (StepCost?)null), (same.ActionRefusal, same.Cost));
        Assert.Equal("P1 est déjà orientée W : aucune rotation, aucun coût.", same.Message);
        Assert.Same(start, same.State);

        UnitActionResult poor = BattleRules.Rotate(start, Id("P2"), Direction.W);
        Assert.Equal((ActionRefusal.InsufficientTu, new StepCost(2, 0)), (poor.ActionRefusal, poor.Cost!.Value));
        Assert.Equal("Rotation de P2 vers W refusée : TU insuffisantes (2 requises, 1 disponibles).", poor.Message);
        Assert.Same(start, poor.State);

        // Demi-tour : sens horaire, libre sur la vue ; H1 apparaît dans le champ.
        UnitActionResult east = BattleRules.Rotate(start, Id("P1"), Direction.E);
        Assert.True(east.Accepted, east.Message);
        Assert.Equal((RotationSense.Clockwise, new StepCost(4, 0)), (east.Rotation, east.Cost!.Value));
        Assert.Equal(["H1"], Ids(east.Sighted));
        Assert.Equal("P1 tourne vers E, sens horaire ; coût : 4 TU. H1 repérée (vue).", east.Message);
        Assert.Equal((Direction.E, 56, 100), (Real(east.State, "P1").Orientation, Real(east.State, "P1").Resources.Tu, Real(east.State, "P1").Resources.Energy));

        // Deux huitièmes en sens antihoraire : H1 sort du champ ; un huitième en sens horaire : elle est à sa limite (45°).
        UnitActionResult north = BattleRules.Rotate(east.State, Id("P1"), Direction.N);
        Assert.Equal((RotationSense.CounterClockwise, new StepCost(2, 0)), (north.Rotation, north.Cost!.Value));
        Assert.Equal(["H1"], Ids(north.Disappeared));
        Assert.Equal("P1 tourne vers N, sens antihoraire ; coût : 2 TU. H1 n'est plus visible.", north.Message);
        UnitActionResult northEast = BattleRules.Rotate(north.State, Id("P1"), Direction.NE);
        Assert.Equal((RotationSense.Clockwise, new StepCost(1, 0)), (northEast.Rotation, northEast.Cost!.Value));
        Assert.Equal(["H1"], Ids(northEast.Sighted));
        Assert.Equal(53, Real(northEast.State, "P1").Resources.Tu);
        AssertPerceptionIsFresh(northEast.State);

        Assert.Throws<ArgumentOutOfRangeException>(() => BattleRules.Rotate(start, Id("P1"), (Direction)8));
    }

    /// <summary>
    /// P3 (2,4) N a, à 50 mm à l'est, H2 cachée, de 2 300 mm de large ; P4 (6,6) S a de même H3 en (7,6). Le losange d'une
    /// rotation (demi-diagonale de 424 mm) les atteint ; aucune unité du Joueur ne les voit.
    /// </summary>
    [Fact]
    public void Rotate_BlockedByAHiddenUnit_RevealsItWithoutCost_HalfTurnSenseFromTheViewWithoutFallback()
    {
        BattleState start = Battle(
            OpenMap(10, 8),
            [
                Soldier("P3", Side.Player, 2, 4, Direction.N),
                Soldier("P4", Side.Player, 6, 6, Direction.S),
                Lump("H2", Side.Hostile, UnitCondition.ConsciousFit, 3, 4, Direction.N, new UnitBody(2300m, 600m, 1800m)),
                Lump("H3", Side.Hostile, UnitCondition.ConsciousFit, 7, 6, Direction.N, new UnitBody(2300m, 600m, 1800m)),
            ]);
        Assert.Equal("", Known(start));

        // Refus de commande : cachée et inexistante reçoivent la même réponse.
        UnitActionResult hidden = BattleRules.Rotate(start, Id("H2"), Direction.E);
        UnitActionResult missing = BattleRules.Rotate(start, Id("X9"), Direction.E);
        Assert.Equal(BattleCommandRefusal.UnknownUnit, hidden.Refusal);
        Assert.Equal(missing.Message.Replace("X9", "H2", StringComparison.Ordinal), hidden.Message);
        Assert.Equal("Rotation de X9 refusée : unité inconnue.", missing.Message);

        // Bloqueur caché du sens le plus court : refus sans coût ni pivot, H2 révélée par obstruction.
        UnitActionResult blocked = BattleRules.Rotate(start, Id("P3"), Direction.E);
        Assert.Equal((ActionRefusal.Blocked, new StepCost(2, 0)), (blocked.ActionRefusal, blocked.Cost!.Value));
        Assert.Equal(RotationSense.None, blocked.Rotation);
        Assert.Equal(["H2"], Ids(blocked.RevealedByObstruction));
        Assert.Equal(start.Units, blocked.State.Units);
        Assert.Equal("H2[Obstruction]", Known(blocked.State));
        Assert.Equal("Rotation de P3 vers E refusée : le volume balayé chevaucherait un obstacle. H2 révélée par blocage.", blocked.Message);

        // Demi-tour dont les deux sens sont bloqués sur la vue : refus, rien à révéler, état d'entrée.
        UnitActionResult both = BattleRules.Rotate(blocked.State, Id("P3"), Direction.S);
        Assert.Equal(ActionRefusal.Blocked, both.ActionRefusal);
        Assert.Empty(both.RevealedByObstruction);
        Assert.Same(blocked.State, both.State);

        // Demi-tour libre sur la vue, bloqué en réalité par H3 cachée : sens horaire retenu, contrôlé seul, sans repli ;
        // H3 révélée, aucune exception (le volume balayé est le même dans les deux sens).
        UnitActionResult halfTurn = BattleRules.Rotate(start, Id("P4"), Direction.N);
        Assert.Equal(ActionRefusal.Blocked, halfTurn.ActionRefusal);
        Assert.Equal(["H3"], Ids(halfTurn.RevealedByObstruction));
        Assert.Equal((Direction.S, 60), (Real(halfTurn.State, "P4").Orientation, Real(halfTurn.State, "P4").Resources.Tu));
    }

    /// <summary>
    /// Rencontre pendant une rotation (M7-C04, M6-C13) : P5 (1,7) N, aveugle, a au nord un corps caché D (1,6) de 600 ×
    /// 2 200 mm, à 100 mm de son volume. Tournée de N à E, sa pose à 45° (losange de 424 mm) recouvre D, qui est
    /// rencontré puis disparaît, P5 ne le touchant plus au repos ; tournée d'un huitième, elle le recouvre encore au repos.
    /// </summary>
    [Fact]
    public void Rotate_EncountersAHiddenBody_ThatDisappearsWhenNoLongerTouchedAtRest()
    {
        BattleState start = Battle(
            OpenMap(10, 8),
            [
                Soldier("P5", Side.Player, 1, 7, Direction.N, profile: Blind),
                Lump("D", Side.Neutral, UnitCondition.Dead, 1, 6, Direction.N, new UnitBody(600m, 2200m, 500m), Posture.Prone),
            ]);
        Assert.Equal("", Known(start));
        UnitActionResult turn = BattleRules.Rotate(start, Id("P5"), Direction.E);
        Assert.True(turn.Accepted, turn.Message);
        Assert.Equal(["D"], Ids(turn.Encountered));
        Assert.Equal([KnowledgeBasis.Encounter], turn.Encountered[0].Bases);
        Assert.Equal(["D"], Ids(turn.Disappeared));
        Assert.Equal("", Known(turn.State));
        Assert.Equal("P5 tourne vers E, sens horaire ; coût : 2 TU. D rencontrée (rotation). D n'est plus visible.", turn.Message);

        UnitActionResult eighth = BattleRules.Rotate(start, Id("P5"), Direction.NE);
        Assert.Equal(["D"], Ids(eighth.Encountered));
        Assert.Empty(eighth.Disappeared);
        Assert.Equal("D[Contact]", Known(eighth.State));
    }

    // ------------------------------------------------------------------------------------------------
    // Marche (M7-C08)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Carte ouverte de 16 × 6 ; P1 (0,2) E marche vers l'est. Une unité en (13,2) est hors de portée au départ (ses coins
    /// les plus proches à 19 200 mm), à portée après le premier pas (17 700 mm) ; en (15,2), après le troisième.
    /// </summary>
    private static WalkResult Approach(GridPosition destination, params BattleUnitSetup[] others) =>
        BattleRules.OrderWalk(Battle(OpenMap(16, 6), [Soldier("P1", Side.Player, 0, 2, Direction.E), .. others]), Id("P1"), destination);

    [Fact]
    public void Walk_StopsAfterTheStepThatSightsAConsciousHostile_WhenStepsRemain()
    {
        WalkResult walk = Approach(At(5, 2), Soldier("H1", Side.Hostile, 13, 2, Direction.W));
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal(5, walk.Order!.Path!.Steps.Count);
        WalkStepReport step = Assert.Single(walk.Steps);
        Assert.True(step.Outcome.Accepted);
        Assert.Equal(["H1"], Ids(step.Sighted));
        Assert.Equal([KnowledgeBasis.Sight], step.Sighted[0].Bases);
        Assert.Equal(new WalkInterruption(0, [Id("H1")]).Message, walk.Interruption!.Message);
        Assert.Equal(0, walk.Interruption.StepIndex);
        Assert.Equal(["H1"], Ids(walk.Interruption.Enemies));
        Assert.Equal(
            "P1 : Marche interrompue après le pas 1 : ennemi repéré (H1). Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H1 repérée (vue).",
            walk.Message);
        BattleUnit p1 = Real(walk.State, "P1");
        Assert.Equal((At(1, 2), 56, 98), (p1.Position, p1.Resources.Tu, p1.Resources.Energy));
        AssertPerceptionIsFresh(walk.State);

        // Deux ennemis repérés au même pas ; un ennemi repéré au troisième pas.
        WalkResult two = Approach(At(5, 2), Soldier("H1", Side.Hostile, 13, 1, Direction.W), Soldier("H2", Side.Hostile, 13, 3, Direction.W));
        Assert.Equal(0, two.Interruption!.StepIndex);
        Assert.Equal(["H1", "H2"], Ids(two.Interruption.Enemies));
        Assert.StartsWith("P1 : Marche interrompue après le pas 1 : ennemis repérés (H1, H2). ", two.Message, StringComparison.Ordinal);
        WalkResult third = Approach(At(5, 2), Soldier("H1", Side.Hostile, 15, 2, Direction.W));
        Assert.Equal(3, third.Steps.Count);
        Assert.Equal(2, third.Interruption!.StepIndex);
        Assert.All(third.Steps.Take(2), report => Assert.Empty(report.Sighted));
        Assert.Equal(At(3, 2), Real(third.State, "P1").Position);
    }

    [Fact]
    public void Walk_IsNotInterrupted_OnTheLastStep_NorByBodiesNeutralsOrKnownEnemies()
    {
        // Dernier pas : la destination est atteinte, la découverte est restituée.
        WalkResult last = Approach(At(1, 2), Soldier("H1", Side.Hostile, 13, 2, Direction.W));
        Assert.Null(last.Interruption);
        Assert.Equal(["H1"], Ids(Assert.Single(last.Steps).Sighted));
        Assert.Equal("P1 : Destination (1,2) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H1 repérée (vue).", last.Message);

        foreach (BattleUnitSetup other in new[]
        {
            Soldier("N1", Side.Neutral, 13, 2, Direction.W),
            Soldier("H1", Side.Hostile, 13, 2, Direction.N, Posture.Prone, UnitCondition.Dead),
            Soldier("H1", Side.Hostile, 13, 2, Direction.N, Posture.Prone, UnitCondition.Unconscious),
        })
        {
            WalkResult walk = Approach(At(5, 2), other);
            Assert.Null(walk.Interruption);
            Assert.Equal(5, walk.Steps.Count);
            Assert.Equal([other.Id.Value], Ids(walk.Steps[0].Sighted));
            Assert.Equal(At(5, 2), Real(walk.State, "P1").Position);
        }

        // Ennemi déjà connu (déclaré) : vu au premier pas, ni repéré ni interruption.
        WalkResult declared = BattleRules.OrderWalk(
            Battle(OpenMap(16, 6), [Soldier("P1", Side.Player, 0, 2, Direction.E), Soldier("H1", Side.Hostile, 13, 2, Direction.W)], Declare(Side.Player, "H1")),
            Id("P1"),
            At(5, 2));
        Assert.Null(declared.Interruption);
        Assert.All(declared.Steps, report => Assert.Empty(report.Sighted));
        Assert.Equal("H1[Declared,Sight]", Known(declared.State));
    }
}
