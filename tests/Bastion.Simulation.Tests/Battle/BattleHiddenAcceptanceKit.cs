using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;
using static Bastion.Simulation.Tests.Battle.BattleTestData;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Outils des tests d'acceptation de la tranche I3 de MEC-0006 (mandat LOT-1S §12), écrits par l'auteur des tests
/// d'acceptation, agent distinct du producteur. Les attendus se déduisent du mandat, de MEC-0006 (M6-C12 à M6-C16,
/// section 12 qui prévaut : 1Q-QF1, 1Q-T2), du livrable 4 §4 et de la matrice §3.4 et §3.5 du LOT-1P, jamais du code
/// produit, dont seule l'API est lue. Cases de 1 500 mm ; repère : colonne vers l'est, ligne vers le sud ; le centre de
/// la case (c, l) est en (1 500·c, 1 500·l) mm ; emprise « largeur × profondeur » (A8 : la largeur est perpendiculaire
/// au cap). Barème initial de MEC-0003 : pas orthogonal 4 TU et 2 d'énergie, pas diagonal 6 TU et 3 d'énergie ; arrivée
/// en terrain très difficile : 8 TU et 4 d'énergie.
/// </summary>
internal static class HiddenKit
{
    public const int CellMm = 1500;

    /// <summary>Soldat courant (Q1.6) : 600 × 600 mm ; demi-diagonale ≈ 424 mm.</summary>
    public static readonly UnitBody Std = new(600m, 600m, 1800m);

    /// <summary>600 × 800 mm : demi-diagonale exacte de 500 mm (triangle 3-4-5), d'où des contacts de rotation rationnels.</summary>
    public static readonly UnitBody Deep = new(600m, 800m, 1800m);

    /// <summary>600 × 2 000 mm : orienté N, il s'étend de ± 1 000 mm en y, jusqu'à 500 mm du centre de la case voisine.</summary>
    public static readonly UnitBody Pillar = new(600m, 2000m, 1800m);

    /// <summary>600 × 2 200 mm : orienté N, il s'arrête à 400 mm du centre de la case voisine, dans le disque de 424 mm.</summary>
    public static readonly UnitBody Tall = new(600m, 2200m, 1800m);

    /// <summary>
    /// Corps couché de 600 × 1 800 × 500 mm, long de 1 800 mm dans le sens de son orientation (A8), ancré par la tête
    /// (décision du propriétaire du 12 décembre 2026) : centre du volume 750 mm en arrière du centre de sa case, si bien que
    /// le corps va de 150 mm devant ce centre à 1 650 mm derrière.
    /// </summary>
    public static readonly UnitBody Lying = new(600m, 1800m, 500m, -750m);

    /// <summary>
    /// Dalle couchée de 600 × 3 000 × 500 mm (corps), longue dans le sens de son orientation, utilisée orientée SE : même
    /// emprise que la dalle de 3 000 × 600 mm orientée NE des essais d'I3.
    /// </summary>
    public static readonly UnitBody Slab = new(600m, 3000m, 500m);

    /// <summary>60 TU (récupération 60) et 100 d'énergie (récupération 20) : le profil de test Q4.6.</summary>
    public static UnitResources Full => Profile(60, 100);

    /// <summary>Ressources sans récupération, pour que l'entrée de phase ne les change pas.</summary>
    public static UnitResources Fixed(int tu, int energy) => new(60, 0, 100, 0, tu, energy);

    public static BattleUnitSetup Soldier(
        string id,
        int column,
        int row,
        Direction orientation,
        UnitBody? body = null,
        UnitResources? resources = null,
        Posture posture = Posture.Standing) =>
        Unit(id, Side.Player, UnitCondition.ConsciousFit, column, row, orientation, posture, body ?? Std, resources ?? Full);

    public static BattleUnitSetup Foe(
        string id,
        int column,
        int row,
        Direction orientation,
        UnitBody? body = null,
        Side side = Side.Hostile,
        UnitCondition condition = UnitCondition.ConsciousFit) =>
        Unit(id, side, condition, column, row, orientation, Posture.Standing, body ?? Std, Full);

    public static BattleUnitSetup Corpse(
        string id,
        int column,
        int row,
        Direction orientation,
        UnitBody? body = null,
        Side side = Side.Neutral,
        UnitCondition condition = UnitCondition.Dead) =>
        Unit(id, side, condition, column, row, orientation, Posture.Prone, body ?? Lying, Profile(0, 0));

    /// <summary>Scénario de marche : barème initial ; les unités non déclarées restent cachées (garde d'I2 supprimée).</summary>
    public static BattleScenario Walking(TacticalMap map, IEnumerable<BattleUnitSetup> units, params DeclaredKnowledge[] declared) =>
        Scenario(map, units, declared) with { MovementRules = MovementRules.Initial };

    /// <summary>Bataille créée puis commencée (tour 1, phase Joueur).</summary>
    public static BattleState Start(TacticalMap map, IEnumerable<BattleUnitSetup> units, params DeclaredKnowledge[] declared) =>
        Begun(Walking(map, units, declared)).State;

    public static TacticalMap Harsh(int columns, int rows, params GridPosition[] veryDifficult)
    {
        var builder = new TacticalMapBuilder(columns, rows, CellMm);
        foreach (GridPosition cell in veryDifficult)
        {
            builder.SetTerrain(cell, TerrainType.VeryDifficult);
        }

        return builder.Build();
    }

    /// <summary>
    /// Connaissance du Joueur sur les unités des autres camps, lue par la seule surface publique : « id[sources] »,
    /// triées par identifiant (aucun ordre entre unités n'est normatif). Chaîne vide si le Joueur ne connaît aucune
    /// unité d'un autre camp.
    /// </summary>
    public static string Known(BattleState state) => Known(state.ViewOf(Side.Player));

    public static string Known(SideView view) =>
        string.Join(" ", view.Units.Where(unit => unit.Side != Side.Player)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases)}]"));

    public static KnownUnit Mine(BattleState state, string id) =>
        state.ViewOf(Side.Player).Units.Single(unit => unit.Id == Id(id) && unit.Side == Side.Player);

    public static void AssertAt(BattleState state, string id, GridPosition cell, Direction orientation, int tu, int energy)
    {
        KnownUnit unit = Mine(state, id);
        Assert.Equal((cell, orientation, tu, energy), (unit.Position, unit.Orientation, unit.Resources!.Tu, unit.Resources.Energy));
    }

    /// <summary>Unités rencontrées d'un pas : « id@portion », triées (1P-Q8 : aucun ordre entre elles).</summary>
    public static string[] Met(WalkStepReport step) => Sorted(step.Encountered.Select(unit => $"{unit.Unit.Id}@{unit.Portion}"));

    /// <summary>Unités révélées par obstruction d'un pas : « id@portion », triées.</summary>
    public static string[] Blocked(WalkStepReport step) => Sorted(step.RevealedByObstruction.Select(unit => $"{unit.Unit.Id}@{unit.Portion}"));

    public static string[] Gone(WalkStepReport step) => Sorted(step.Disappeared.Select(unit => unit.Value));

    public static string[] Sorted(IEnumerable<string> values) => values.OrderBy(value => value, StringComparer.Ordinal).ToArray();

    /// <summary>Cases successives d'un chemin, départ exclu.</summary>
    public static GridPosition[] Cells(GridPosition start, IEnumerable<Direction> path)
    {
        var cells = new List<GridPosition>();
        foreach (Direction direction in path)
        {
            start = start.Step(direction);
            cells.Add(start);
        }

        return cells.ToArray();
    }

    /// <summary>
    /// Ordre de marche par l'API publique, suivi des contrôles communs de la restitution (<see cref="CheckRestitution"/>).
    /// </summary>
    public static WalkResult Order(BattleState state, string id, GridPosition destination)
    {
        WalkResult walk = BattleRules.OrderWalk(state, Id(id), destination);
        CheckRestitution(state, walk);
        return walk;
    }

    /// <summary>
    /// Contrôles communs de tout ordre (R2, M6-C14 à M6-C16, T1K-80) : un ordre refusé rend l'état d'entrée sans
    /// restitution ; sinon un élément par pas exécuté, dans l'ordre, égal au pas communiqué ; seul le dernier pas peut
    /// être refusé ; une rencontre n'existe que pour un pas accepté et une obstruction que pour un pas refusé ; aucune
    /// vue ne porte la source transitoire de rencontre ; chaque vue de la restitution ne contient que des unités que le
    /// Joueur connaissait avant l'ordre ou qu'une règle lui a révélées pendant l'ordre ; une unité disparue n'est plus
    /// dans la vue de son pas ; la dernière vue est la vue de l'état rendu ; les vues Hostile et Neutre n'apprennent
    /// rien de la marche (bloc 9 de MEC-0006 ; adapté au LOT-1T, M7-C07 et M7-C09 : elles suivent le contact au repos et
    /// la vue de leurs unités, voir <see cref="OtherSidesLearnNothingFromTheWalk"/>).
    /// </summary>
    public static void CheckRestitution(BattleState before, WalkResult walk)
    {
        if (!walk.Accepted)
        {
            Assert.Null(walk.Order);
            Assert.Empty(walk.Steps);
            Assert.Same(before, walk.State);
            return;
        }

        IReadOnlyList<StepOutcome> steps = walk.Order!.Execution!.Steps;
        Assert.Equal(steps.Count, walk.Steps.Count);
        var legitimate = before.ViewOf(Side.Player).Units.Select(unit => unit.Id).ToHashSet();
        var visible = Others(before.ViewOf(Side.Player));
        for (int index = 0; index < steps.Count; index++)
        {
            WalkStepReport report = walk.Steps[index];
            Assert.Equal(index, report.Index);
            Assert.Equal(steps[index], report.Outcome);
            if (index < steps.Count - 1)
            {
                Assert.True(report.Outcome.Accepted, "Seul le dernier pas d'un ordre peut être refusé.");
            }

            if (report.Outcome.Accepted)
            {
                Assert.Empty(report.RevealedByObstruction);
            }
            else
            {
                Assert.Empty(report.Encountered);
                Assert.True(report.RevealedByObstruction.Select(unit => unit.Portion).Distinct().Count() <= 1, "Obstructions de portions différentes.");
            }

            foreach (RevealedUnit met in report.Encountered)
            {
                Assert.DoesNotContain(met.Unit.Id, visible);
                Assert.Equal([KnowledgeBasis.Encounter], met.Unit.Bases);
                Assert.Null(met.Unit.Resources);
                Assert.NotEqual(Side.Player, met.Unit.Side);
                legitimate.Add(met.Unit.Id);
            }

            foreach (RevealedUnit revealed in report.RevealedByObstruction)
            {
                Assert.DoesNotContain(revealed.Unit.Id, visible);
                Assert.Contains(revealed.Unit.Id, Others(report.View));
                Assert.Equal([KnowledgeBasis.Obstruction], revealed.Unit.Bases);
                Assert.Null(revealed.Unit.Resources);
                Assert.NotEqual(Side.Player, revealed.Unit.Side);
                legitimate.Add(revealed.Unit.Id);
            }

            Assert.Equal(Side.Player, report.View.Observer);
            foreach (KnownUnit seen in report.View.Units)
            {
                Assert.Contains(seen.Id, legitimate);
                Assert.DoesNotContain(KnowledgeBasis.Encounter, seen.Bases);
                if (seen.Side != Side.Player)
                {
                    Assert.Null(seen.Resources);
                }
            }

            // Disparition (S12) : exactement les unités visibles avant le pas ou rencontrées pendant celui-ci qui ne le
            // sont plus après lui.
            HashSet<UnitId> after = Others(report.View);
            var expectedGone = visible.Union(report.Encountered.Select(unit => unit.Unit.Id)).Where(id => !after.Contains(id));
            Assert.Equal(Sorted(expectedGone.Select(id => id.Value)), Gone(report));
            visible = after;
        }

        Assert.Equal(Observe(walk.State.ViewOf(Side.Player)), Observe(walk.Steps[^1].View));
        OtherSidesLearnNothingFromTheWalk(before, walk.State);
    }

    /// <summary>
    /// Adapté au LOT-1T (M7-C07, M7-C09) : les camps Hostile et Neutre perçoivent désormais, selon les mêmes règles que le
    /// Joueur, par le contact au repos et la vue de leurs unités conscientes ; ils n'apprennent toujours rien par
    /// obstruction ni par rencontre, sources du seul camp qui agit, et leurs unités et déclarations restent les mêmes.
    /// </summary>
    public static void OtherSidesLearnNothingFromTheWalk(BattleState before, BattleState after)
    {
        KnowledgeBasis[] allowed = [KnowledgeBasis.Own, KnowledgeBasis.Declared, KnowledgeBasis.Contact, KnowledgeBasis.Sight];
        foreach (Side other in new[] { Side.Hostile, Side.Neutral })
        {
            SideView view = after.ViewOf(other);
            Assert.All(view.Units, unit => Assert.All(unit.Bases, basis => Assert.Contains(basis, allowed)));
            Assert.Equal(OwnOrDeclared(before.ViewOf(other)), OwnOrDeclared(view));
        }
    }

    /// <summary>Unités d'une vue connues comme propres ou déclarées, avec ces seules sources.</summary>
    private static string[] OwnOrDeclared(SideView view) =>
        view.Units
            .Where(unit => unit.Bases.Contains(KnowledgeBasis.Own) || unit.Bases.Contains(KnowledgeBasis.Declared))
            .Select(unit => $"{unit.Id}[{string.Join(",", unit.Bases.Where(basis => basis is KnowledgeBasis.Own or KnowledgeBasis.Declared))}]")
            .ToArray();

    public static HashSet<UnitId> Others(SideView view) =>
        view.Units.Where(unit => unit.Side != Side.Player).Select(unit => unit.Id).ToHashSet();

    /// <summary>Ordre accepté par l'API publique dont tous les pas sont exécutés et dont le chemin est celui attendu.</summary>
    public static WalkResult Completed(BattleState state, string id, GridPosition destination, params Direction[] path)
    {
        WalkResult walk = Order(state, id, destination);
        Assert.True(walk.Accepted, walk.Message);
        Assert.Equal(path, walk.Order!.Path!.Steps);
        Assert.True(walk.Order.Execution!.Completed, walk.Message);
        Assert.Equal(path, walk.Order.Execution.Steps.Select(step => step.Direction));
        return walk;
    }

    /// <summary>
    /// Voie d'essai A4 (g) de MEC-0003, admise dans les tests seulement : le chemin est planifié sur
    /// <paramref name="planned"/> (vue du Joueur de cette bataille), puis exécuté sur <paramref name="executed"/>, la même
    /// bataille dont la carte a changé. Surface interne citée au §2 du rapport du producteur (<c>BattleWalk.Plan</c> et
    /// <c>BattleWalk.Execute</c>).
    /// </summary>
    public static WalkResult ExecutedElsewhere(BattleState planned, BattleState executed, string id, GridPosition destination)
    {
        BattleWalk.WalkPlan? plan = BattleWalk.Plan(planned, Id(id), destination);
        Assert.NotNull(plan);
        WalkResult walk = BattleWalk.Execute(executed, Id(id), destination, plan!);
        CheckRestitution(executed, walk);
        return walk;
    }

    // ------------------------------------------------------------------------------------------------
    // Formes des oracles indépendants (ExactOracles : aucun appel du noyau ni de UnitFootprints)
    // ------------------------------------------------------------------------------------------------

    public static Vec CenterOf(GridPosition cell) =>
        new((Rational)((long)cell.Column * CellMm), (Rational)((long)cell.Row * CellMm));

    public static Vec[] Shape(GridPosition cell, int widthMm, int depthMm, Direction heading) =>
        ExactOracles.FootprintVertices(CenterOf(cell), Rational.Of(widthMm, 2), Rational.Of(depthMm, 2), heading);

    /// <summary>
    /// Emprise d'une unité du scénario, ancrée sur sa case : centre du volume décalé de <see cref="UnitBody.ForwardOffsetMm"/>
    /// le long de la face (0 debout ou à genou ; −750 pour le corps couché, ancré par la tête), face obtenue comme pour les
    /// coins par rotation de l'axe nord.
    /// </summary>
    public static Vec[] Shape(BattleUnitSetup unit)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)unit.Orientation);
        Vec shift = ExactOracles.Rotate(new Vec(0, -unit.Body.ForwardOffsetMm), cos, sin);
        return ExactOracles.FootprintVertices(
            CenterOf(unit.Position) + shift, Rational.Of(unit.Body.WidthMm, 2), Rational.Of(unit.Body.DepthMm, 2), unit.Orientation);
    }

    /// <summary>
    /// O3 sur la translation d'une case à une case voisine orthogonale, le mobile gardant le cap <paramref name="heading"/> :
    /// (T_∩, T_o) sur ℝ, en fraction du trajet.
    /// </summary>
    public static (OracleInterval Closed, OracleInterval Open) Leg(int widthMm, int depthMm, Direction heading, GridPosition from, GridPosition to, Vec[] fixedShape) =>
        ExactOracles.MinkowskiTimes(Shape(from, widthMm, depthMm, heading), CenterOf(to) - CenterOf(from), fixedShape);

    /// <summary>
    /// O4 : à chaque instant échantillonné (bornes, milieux, instants extérieurs), la relation exacte O2 du mobile
    /// translaté et de l'occupant est celle que prédisent T_o et T_∩ de O3.
    /// </summary>
    public static void CheckO4(Vec[] moving, Vec displacement, Vec[] fixedShape, OracleInterval closed, OracleInterval open)
    {
        var notable = new List<Surd>();
        foreach (OracleInterval interval in new[] { closed, open })
        {
            if (!interval.IsEmpty)
            {
                notable.Add(interval.Lower);
                notable.Add(interval.Upper);
            }
        }

        foreach (Surd t in ExactOracles.SampleTimes(notable))
        {
            OracleRelation expected = open.Contains(t) ? OracleRelation.Overlap : closed.Contains(t) ? OracleRelation.Contact : OracleRelation.Separated;
            Assert.Equal(expected, ExactOracles.ClipRelation(ExactOracles.Translate(moving, displacement * t), fixedShape));
        }
    }

    /// <summary>I ∩ [0, 1] (ou ]0, 1] si <paramref name="afterStart"/>) est-il non vide ?</summary>
    public static bool MeetsUnit(OracleInterval interval, bool afterStart)
    {
        if (interval.IsEmpty)
        {
            return false;
        }

        int lower = interval.Lower.CompareTo(1);
        int upper = interval.Upper.CompareTo(0);
        bool lowerOk = lower < 0 || (lower == 0 && interval.LowerIncluded);
        bool upperOk = afterStart ? upper > 0 : upper > 0 || (upper == 0 && interval.UpperIncluded);
        return lowerOk && upperOk;
    }

    public static Surd Frac(long numerator, long denominator) => Rational.Of(numerator, denominator);
}
