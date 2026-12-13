using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Outils communs des tests d'observation (LOT-1T, MEC-0007) : profils et unités de test, lecture des vues par la seule
/// surface publique, reconstitution de l'état physique depuis la vue propre de chaque camp, comparaison avec
/// <see cref="ObservationOracle"/>, et contrôles génériques des comptes rendus de marche, de rotation et de posture.
/// </summary>
internal static class ObservationKit
{
    // ------------------------------------------------------------------------------------------------
    // Profils, unités et batailles de test
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Profil de test : volumes du fantassin (contrat §2) sauf mention, et valeurs choisies par le test. Sans
    /// <paramref name="postureCost"/>, les coûts de posture sont ceux du fantassin.
    /// </summary>
    public static UnitProfile Custom(
        int standingEye = 1650,
        int fieldDegrees = 90,
        int rangeMm = 18000,
        int rotationTuPerEighth = 1,
        UnitBody? standing = null,
        UnitBody? kneeling = null,
        UnitBody? prone = null,
        int kneelingEye = 1050,
        int proneEye = 350,
        StepCost? postureCost = null,
        string typeName = "essai")
    {
        PostureCosts costs = postureCost is StepCost cost
            ? new PostureCosts(cost, cost, cost, cost, cost, cost)
            : ObservationScenario.Infantry.PostureCosts;
        return new UnitProfile(
            typeName,
            new PostureShape(standing ?? new UnitBody(600m, 600m, 1800m), standingEye),
            new PostureShape(kneeling ?? new UnitBody(600m, 600m, 1200m), kneelingEye),
            // Couché par défaut : corps du fantassin, ancré par la tête, œil 750 mm devant le centre du volume, donc au centre
            // de la case, comme avant l'ancrage ; un corps couché fourni par le test garde l'œil au centre de son volume.
            new PostureShape(prone ?? new UnitBody(600m, 1800m, 500m, -750m), proneEye, prone is null ? 750 : 0),
            fieldDegrees,
            rangeMm,
            rotationTuPerEighth,
            costs);
    }

    /// <summary>
    /// Unité de test. Avec un profil, le volume est celui du profil pour la posture, sauf <paramref name="body"/> explicite ;
    /// sans profil, <paramref name="body"/> ou le volume debout standard. Ressources pleines (60 TU, 100 d'énergie, sans
    /// récupération) sauf mention.
    /// </summary>
    public static BattleUnitSetup Member(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        UnitProfile? profile = null,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit,
        UnitResources? resources = null,
        UnitBody? body = null) =>
        new(
            new UnitId(id),
            side,
            condition,
            posture,
            new GridPosition(column, row),
            orientation,
            body ?? profile?.ShapeOf(posture).Body ?? new UnitBody(600m, 600m, 1800m),
            resources ?? new UnitResources(60, 0, 100, 0, 60, 100),
            profile);

    /// <summary>Ressources sans récupération : la fin de phase ne les change pas.</summary>
    public static UnitResources Resources(int tu, int energy) => new(60, 0, 100, 0, tu, energy);

    public static BattleScenario NewScenario(TacticalMap map, IEnumerable<BattleUnitSetup> units, params DeclaredKnowledge[] declared) =>
        new(map, units.ToArray(), BattleTestData.Relations, declared, [], MovementRules.Initial);

    /// <summary>Bataille créée sans erreur puis commencée (tour 1, phase Joueur).</summary>
    public static BattleState Start(BattleScenario scenario)
    {
        BattleCreation creation = BattleRules.Create(scenario);
        Assert.True(creation.Succeeded, "Création refusée : " + BattleTestData.Describe(creation.Errors));
        BattleProgress begun = BattleRules.Begin(creation.State!);
        Assert.True(begun.Accepted, begun.Refusal.ToString());
        return begun.State;
    }

    public static BattleState Start(TacticalMap map, IEnumerable<BattleUnitSetup> units, params DeclaredKnowledge[] declared) =>
        Start(NewScenario(map, units, declared));

    public static UnitId Id(string value) => new(value);

    public static GridPosition At(int column, int row) => new(column, row);

    // ------------------------------------------------------------------------------------------------
    // Lecture des vues
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Unités d'autres camps qu'une vue connaît par vue ou par contact, avec ces seules sources : « id[Contact,Sight] »,
    /// triées par identifiant. Forme de <see cref="ObservationOracle.Describe(SortedDictionary{string, ExpectedSources})"/>.
    /// </summary>
    public static string Perceived(SideView view) =>
        string.Join(" ", view.Units
            .Where(unit => unit.Side != view.Observer && (unit.Bases.Contains(KnowledgeBasis.Sight) || unit.Bases.Contains(KnowledgeBasis.Contact)))
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .Select(unit => unit.Id + "["
                + string.Join(",", unit.Bases.Where(basis => basis is KnowledgeBasis.Contact or KnowledgeBasis.Sight))
                + "]"));

    /// <summary>Toutes les unités d'autres camps d'une vue, avec toutes leurs sources : « id[Declared,Sight] », triées.</summary>
    public static string Known(SideView view) =>
        string.Join(" ", view.Units
            .Where(unit => unit.Side != view.Observer)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]"));

    public static string Known(BattleState state, Side side = Side.Player) => Known(state.ViewOf(side));

    public static string Ids(IEnumerable<UnitId> units) => string.Join(" ", units.Select(unit => unit.Value).OrderBy(id => id, StringComparer.Ordinal));

    public static string Ids(IEnumerable<KnownUnit> units) => Ids(units.Select(unit => unit.Id));

    public static KnownUnit Own(BattleState state, string id)
    {
        foreach (Side side in Enum.GetValues<Side>())
        {
            KnownUnit? unit = state.ViewOf(side).Units.SingleOrDefault(known => known.Id.Value == id && known.Side == side);
            if (unit is not null)
            {
                return unit;
            }
        }

        throw new InvalidOperationException($"Unité {id} absente de la vue de son camp.");
    }

    // ------------------------------------------------------------------------------------------------
    // État physique et comparaison avec l'oracle
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// État physique d'une bataille reconstitué par la seule surface publique : chaque camp connaît ses propres unités en
    /// entier (posture, case, orientation, volume, profil) ; leur réunion est l'état physique complet.
    /// </summary>
    public static ObservedUnit[] Physical(BattleState state) =>
        Enum.GetValues<Side>()
            .SelectMany(side => state.ViewOf(side).Units.Where(unit => unit.Side == side))
            .Select(ObservedUnit.From)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .ToArray();

    /// <summary>
    /// État physique après un pas de marche : les unités du Joueur telles que la vue du pas les montre, les autres telles
    /// que dans <paramref name="reference"/> (seul le Joueur agit dans ce lot ; les contrôleurs Hostile et Neutre passent).
    /// </summary>
    public static ObservedUnit[] Physical(BattleState reference, SideView playerView) =>
        playerView.Units.Where(unit => unit.Side == Side.Player).Select(ObservedUnit.From)
            .Concat(Physical(reference).Where(unit => unit.Side != Side.Player))
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .ToArray();

    /// <summary>
    /// Compare, pour les trois camps, les sources « vue » et « contact » rendues par le moteur à celles de l'oracle ;
    /// rend la liste des écarts (vide si tout concorde). Toute unité d'une vue doit porter au moins une source.
    /// </summary>
    public static List<string> Differences(ObservationOracle oracle, BattleState state, string context)
    {
        var differences = new List<string>();
        Dictionary<Side, SortedDictionary<string, ExpectedSources>> expected = oracle.Expect(Physical(state));
        foreach (Side side in Enum.GetValues<Side>())
        {
            SideView view = state.ViewOf(side);
            string engine = Perceived(view);
            string wanted = ObservationOracle.Describe(expected[side]);
            if (engine != wanted)
            {
                differences.Add($"{context} — camp {side} : moteur « {engine} », oracle « {wanted} ».");
            }

            foreach (KnownUnit unit in view.Units.Where(unit => unit.Bases.Count == 0))
            {
                differences.Add($"{context} — camp {side} : {unit.Id} figure sans source.");
            }
        }

        return differences;
    }

    /// <summary>Écarts de la vue du Joueur d'un pas de marche avec l'oracle.</summary>
    public static List<string> StepDifferences(ObservationOracle oracle, BattleState reference, WalkStepReport step, string context)
    {
        string engine = Perceived(step.View);
        string wanted = ObservationOracle.Describe(oracle.Expect(Physical(reference, step.View))[Side.Player]);
        return engine == wanted ? [] : [$"{context}, pas {step.Index} — Joueur : moteur « {engine} », oracle « {wanted} »."];
    }

    public static void AssertMatchesOracle(ObservationOracle oracle, BattleState state, string context)
    {
        List<string> differences = Differences(oracle, state, context);
        Assert.True(differences.Count == 0, string.Join("\n", differences));
    }

    /// <summary>
    /// Attendus écrits à la main pour les vues des trois camps (sources « vue » et « contact » seulement), vérifiés d'abord
    /// contre l'oracle (prémisse du test), puis contre le moteur. <c>null</c> : camp non contrôlé.
    /// </summary>
    public static void AssertSides(ObservationOracle oracle, BattleState state, string? player, string? hostile = null, string? neutral = null)
    {
        Dictionary<Side, SortedDictionary<string, ExpectedSources>> expected = oracle.Expect(Physical(state));
        foreach ((Side side, string? wanted) in new[] { (Side.Player, player), (Side.Hostile, hostile), (Side.Neutral, neutral) })
        {
            if (wanted is not null)
            {
                Assert.True(
                    ObservationOracle.Describe(expected[side]) == wanted,
                    $"Prémisse du test contredite par l'oracle, camp {side} : attendu « {wanted} », oracle « {ObservationOracle.Describe(expected[side])} ». "
                    + "L'état physique est lu dans la vue propre de chaque camp : vérifier d'abord que le moteur y rend le profil "
                    + "(KnownUnit.Profile) et le volume réel des unités.");
            }
        }

        foreach ((Side side, string? wanted) in new[] { (Side.Player, player), (Side.Hostile, hostile), (Side.Neutral, neutral) })
        {
            if (wanted is not null)
            {
                Assert.Equal(wanted, Perceived(state.ViewOf(side)));
            }
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Commandes par l'API publique, avec contrôles génériques
    // ------------------------------------------------------------------------------------------------

    /// <summary>Ordre de marche par l'API publique, suivi des contrôles génériques de <see cref="CheckWalk"/>.</summary>
    public static WalkResult Walk(BattleState state, string id, GridPosition destination)
    {
        WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
        CheckWalk(state, walk);
        return walk;
    }

    /// <summary>
    /// Contrôles génériques d'un ordre de marche (R2, M7-C08, M7-C09) : un ordre refusé rend l'état d'entrée, sans pas ni
    /// interruption ; sinon un rapport par pas exécuté, dans l'ordre ; seul le dernier peut être refusé ; aucune vue ne
    /// porte la source transitoire de rencontre ; la dernière vue est celle de l'état rendu ; chaque unité repérée
    /// (<see cref="WalkStepReport.Sighted"/>) porte la source vue et n'était pas connue avant le pas ; une interruption
    /// suit le pas qui a repéré ses ennemis (Hostiles conscients), avec des pas restants, et aucun pas antérieur n'a repéré
    /// d'Hostile conscient ; sans interruption ni refus, tous les pas du chemin sont exécutés.
    /// </summary>
    public static void CheckWalk(BattleState before, WalkResult walk)
    {
        if (!walk.Accepted)
        {
            Assert.Same(before, walk.State);
            Assert.Empty(walk.Steps);
            Assert.Null(walk.Interruption);
            return;
        }

        PlannedPath path = walk.Order!.Path!;
        PathOutcome execution = walk.Order.Execution!;
        Assert.Equal(execution.Steps.Count, walk.Steps.Count);
        SideView previous = before.ViewOf(Side.Player);
        int firstHostileSighting = -1;
        for (int index = 0; index < walk.Steps.Count; index++)
        {
            WalkStepReport step = walk.Steps[index];
            Assert.Equal(index, step.Index);
            Assert.True(step.Outcome.Accepted || index == walk.Steps.Count - 1, $"Pas {index} refusé avant la fin de l'ordre.");
            Assert.All(step.View.Units, unit => Assert.DoesNotContain(KnowledgeBasis.Encounter, unit.Bases));
            HashSet<UnitId> knownBefore = previous.Units.Select(unit => unit.Id).ToHashSet();
            foreach (KnownUnit sighted in step.Sighted)
            {
                Assert.DoesNotContain(sighted.Id, knownBefore);
                Assert.Contains(KnowledgeBasis.Sight, sighted.Bases);
                Assert.Contains(step.View.Units, unit => unit.Id == sighted.Id && unit.Bases.Contains(KnowledgeBasis.Sight));
            }

            if (step.Outcome.Accepted && step.Sighted.Any(IsConsciousHostile) && firstHostileSighting < 0)
            {
                firstHostileSighting = index;
            }

            previous = step.View;
        }

        if (walk.Steps.Count > 0)
        {
            Assert.Equal(Known(walk.Steps[^1].View), Known(walk.State));
        }

        if (walk.Interruption is WalkInterruption interruption)
        {
            Assert.Equal(walk.Steps.Count - 1, interruption.StepIndex);
            Assert.True(walk.Steps[^1].Outcome.Accepted, "Une interruption suit un pas accepté.");
            Assert.True(walk.Steps.Count < path.Steps.Count, "Pas d'interruption sur le dernier pas.");
            Assert.Equal(interruption.StepIndex, firstHostileSighting);
            Assert.NotEmpty(interruption.Enemies);
            Assert.Equal(interruption.Enemies.Select(unit => unit.Value).OrderBy(id => id, StringComparer.Ordinal), interruption.Enemies.Select(unit => unit.Value));
            Assert.Equal(
                Ids(walk.Steps[^1].Sighted.Where(IsConsciousHostile)),
                Ids(interruption.Enemies));
        }
        else
        {
            Assert.True(
                firstHostileSighting < 0 || firstHostileSighting == path.Steps.Count - 1,
                "Un ennemi repéré avec des pas restants doit interrompre la marche.");
            if (walk.Steps.All(step => step.Outcome.Accepted))
            {
                Assert.Equal(path.Steps.Count, walk.Steps.Count);
            }
        }
    }

    private static bool IsConsciousHostile(KnownUnit unit) =>
        unit.Side == Side.Hostile && unit.Condition is UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit;

    public static UnitActionResult Adopt(BattleState state, string id, Posture posture)
    {
        UnitActionResult result = BattleRules.ChangePosture(state, Id(id), posture);
        CheckAction(state, result);
        return result;
    }

    public static UnitActionResult Turn(BattleState state, string id, Direction orientation)
    {
        UnitActionResult result = BattleRules.Rotate(state, Id(id), orientation);
        CheckAction(state, result);
        return result;
    }

    /// <summary>Rotation directe vers une case (mandat LOT-1T v1.1, §5), suivie des contrôles génériques d'une action.</summary>
    public static UnitActionResult Toward(BattleState state, string id, GridPosition cell)
    {
        UnitActionResult result = BattleRules.RotateToward(state, Id(id), cell);
        CheckAction(state, result);
        return result;
    }

    // ------------------------------------------------------------------------------------------------
    // Position d'observation rendue au client (M7-C02 modifiée, M7-C10)
    // ------------------------------------------------------------------------------------------------

    /// <summary>Conversion d'affichage, propre aux tests, d'un nombre exact a + b√2 en <see cref="double"/>.</summary>
    public static double Display(Surd value) =>
        ((double)value.A.Numerator / (double)value.A.Denominator) + ((double)value.B.Numerator / (double)value.B.Denominator * Math.Sqrt(2));

    /// <summary>
    /// Positions d'observation rendues au client (<see cref="BattleRules.ObservationPoint"/>) pour chaque unité de chaque
    /// vue : pour une unité du camp observateur dotée d'un profil, l'œil de l'oracle, converti pour l'affichage, à 10⁻⁶ mm
    /// près ; pour toute autre unité, ni profil dans la vue ni position (non-fuite, M7-C10). Rend la liste des écarts.
    /// </summary>
    public static List<string> ObservationPointDifferences(ObservationOracle oracle, BattleState state, string context)
    {
        var differences = new List<string>();
        foreach (Side side in Enum.GetValues<Side>())
        {
            foreach (KnownUnit unit in state.ViewOf(side).Units)
            {
                ObservationPoint? shown = BattleRules.ObservationPoint(unit, oracle.CellMm);
                if (unit.Side != side || unit.Profile is null)
                {
                    if (unit.Side != side && unit.Profile is not null)
                    {
                        differences.Add($"{context} — vue {side} : profil de {unit.Id}, d'un autre camp, divulgué.");
                    }

                    if (shown is not null)
                    {
                        differences.Add($"{context} — vue {side} : position d'observation de {unit.Id} rendue sans profil : {shown}.");
                    }

                    continue;
                }

                Point3 eye = oracle.Eye(ObservedUnit.From(unit));
                if (shown is not ObservationPoint point
                    || Math.Abs(point.XMm - Display(eye.X)) > 1e-6
                    || Math.Abs(point.YMm - Display(eye.Y)) > 1e-6
                    || Math.Abs(point.HeightMm - Display(eye.Z)) > 1e-6)
                {
                    differences.Add($"{context} — vue {side} : position d'observation de {unit.Id} {shown?.ToString() ?? "absente"}, œil de l'oracle {eye}.");
                }
            }
        }

        return differences;
    }

    /// <summary>
    /// Contrôles génériques d'une action (M7-C03, M7-C04, M7-C09) : refusée comme commande, sans effet ou faute de
    /// ressources, elle rend l'état d'entrée lui-même, sans événement ; refusée faute de place, elle ne change ni l'unité
    /// ni ses ressources ; les unités repérées portent la source vue et n'étaient pas connues ; les disparues étaient
    /// connues, ou rencontrées pendant la rotation, et ne le sont plus ; les révélées par obstruction portent cette source.
    /// </summary>
    public static void CheckAction(BattleState before, UnitActionResult result)
    {
        SideView viewBefore = before.ViewOf(Side.Player);
        SideView viewAfter = result.View;

        // Événements de connaissance : les phrases que le client montre telles quelles terminent le message, dans l'ordre.
        Assert.EndsWith(string.Concat(result.Events.Select(sentence => " " + sentence)), result.Message, StringComparison.Ordinal);
        if (result.Refusal != BattleCommandRefusal.None
            || result.ActionRefusal is ActionRefusal.Unchanged or ActionRefusal.InsufficientTu or ActionRefusal.InsufficientEnergy)
        {
            Assert.Same(before, result.State);
            Assert.Empty(result.Events);
            Assert.Empty(result.Sighted);
            Assert.Empty(result.Disappeared);
            Assert.Empty(result.Encountered);
            Assert.Empty(result.RevealedByObstruction);
            Assert.Equal(RotationSense.None, result.Rotation);
            return;
        }

        if (result.ActionRefusal == ActionRefusal.Blocked)
        {
            KnownUnit was = viewBefore.Units.Single(unit => unit.Id == result.Unit);
            KnownUnit now = viewAfter.Units.Single(unit => unit.Id == result.Unit);
            Assert.Equal(was, now with { Bases = was.Bases });
            Assert.Equal(RotationSense.None, result.Rotation);
            Assert.Empty(result.Encountered);
            foreach (KnownUnit revealed in result.RevealedByObstruction)
            {
                Assert.DoesNotContain(viewBefore.Units, unit => unit.Id == revealed.Id);
                Assert.Contains(viewAfter.Units, unit => unit.Id == revealed.Id && unit.Bases.Contains(KnowledgeBasis.Obstruction));
            }
        }
        else
        {
            Assert.Empty(result.RevealedByObstruction);
        }

        HashSet<UnitId> knownBefore = viewBefore.Units.Select(unit => unit.Id).ToHashSet();
        HashSet<UnitId> knownAfter = viewAfter.Units.Select(unit => unit.Id).ToHashSet();
        foreach (KnownUnit sighted in result.Sighted)
        {
            Assert.DoesNotContain(sighted.Id, knownBefore);
            Assert.Contains(viewAfter.Units, unit => unit.Id == sighted.Id && unit.Bases.Contains(KnowledgeBasis.Sight));
        }

        // Disparues : connues avant l'action, ou rencontrées pendant la rotation, et plus connues après elle (même règle que
        // WalkStepReport.Disappeared, I3).
        foreach (UnitId gone in result.Disappeared)
        {
            Assert.True(knownBefore.Contains(gone) || result.Encountered.Any(met => met.Id == gone), gone.ToString());
            Assert.DoesNotContain(gone, knownAfter);
        }

        foreach (KnownUnit met in result.Encountered)
        {
            Assert.Equal(UnitActionKind.Rotation, result.Kind);
            Assert.DoesNotContain(met.Id, knownBefore);
        }

        Assert.All(viewAfter.Units, unit => Assert.DoesNotContain(KnowledgeBasis.Encounter, unit.Bases));
    }
}
