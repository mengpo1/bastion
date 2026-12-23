using System.Numerics;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Outils des tests d'acceptation indépendants du combat de T1 (<c>MEC-0008</c> ; mandat LOT-1W, §18) : profils et unités
/// de test, batailles de combat construites par les tests eux-mêmes (aucune dépendance aux placements du scénario jouable),
/// tirages imposés, lecture des vues par la surface publique.
/// </summary>
internal static class CombatKit
{
    /// <summary>
    /// Fantassin de la touche 0 (volumes, yeux, coûts de posture, marche basse, reptation) doté du fusil de dotation et de
    /// 30 points de vie (section 7 de <c>MEC-0008</c>). Copie propre aux tests d'acceptation, indépendante du scénario
    /// jouable.
    /// </summary>
    public static UnitProfile Infantry { get; } =
        ObservationScenario.Profile("fantassin") with { Combat = new CombatProfile(30, Weapon.ServiceRifle) };

    /// <summary>Civil, sans arme : Neutre inactif et non ciblable.</summary>
    public static UnitProfile Civilian { get; } = ObservationScenario.Profile("civil");

    public static UnitId Id(string value) => new(value);

    public static GridPosition At(int column, int row) => new(column, row);

    /// <summary>Ressources : <paramref name="tu"/> TU, plafond 60, récupération <paramref name="recovery"/> ; énergie 100 sans récupération.</summary>
    public static UnitResources Tu(int tu, int recovery = 0) => new(60, recovery, 100, 0, tu, 100);

    /// <summary>
    /// Combattant de test : fantassin (sauf profil donné), apte, chargeur et réserve donnés (par défaut 10 et deux pleins),
    /// TU sans récupération par défaut, pour que les tests maîtrisent les ressources d'une phase à l'autre.
    /// </summary>
    public static BattleUnitSetup Fighter(
        string id,
        Side side,
        int column,
        int row,
        Direction facing,
        Posture posture = Posture.Standing,
        int dexterity = 3,
        int perception = 3,
        int hitPoints = 30,
        int loaded = 10,
        int[]? spares = null,
        int tu = 60,
        int recovery = 0,
        UnitProfile? profile = null)
    {
        UnitProfile chosen = profile ?? Infantry;
        return new BattleUnitSetup(
            Id(id),
            side,
            UnitCondition.ConsciousFit,
            posture,
            At(column, row),
            facing,
            chosen.ShapeOf(posture).Body,
            Tu(tu, recovery),
            chosen,
            new Combatant(dexterity, perception, hitPoints, loaded, spares ?? [10, 10]));
    }

    /// <summary>Civil neutre, sans donnée de combat.</summary>
    public static BattleUnitSetup Civil(string id, int column, int row, Direction facing, Posture posture = Posture.Standing) =>
        new(Id(id), Side.Neutral, UnitCondition.ConsciousFit, posture, At(column, row), facing, Civilian.ShapeOf(posture).Body, Tu(60), Civilian);

    public static DeclaredKnowledge Declare(Side observer, string unit) => new(observer, Id(unit));

    /// <summary>Carte ouverte de cases de 1 500 mm.</summary>
    public static TacticalMap Open(int columns, int rows) => new TacticalMapBuilder(columns, rows, 1500m).Build();

    /// <summary>Scénario de combat : barème initial de la marche, tables expérimentales par défaut, graine 1 par défaut.</summary>
    public static BattleScenario Scenario(
        TacticalMap map, IEnumerable<BattleUnitSetup> units, IEnumerable<DeclaredKnowledge>? declared = null, CombatTables? tables = null, ulong seed = 1) =>
        new(map, units.ToArray(), BattleTestData.Relations, (declared ?? []).ToArray(), [], MovementRules.Initial,
            new CombatSettings(tables ?? CombatTables.Experimental, seed));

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
        Start(Scenario(map, units, declared));

    /// <summary>
    /// Même état, flux de tirages imposé (<see cref="RandomStream.Scripted"/>) : un tirage non prévu, ou hors de
    /// l'intervalle demandé, lève une exception, ce qui rend visible tout tirage en trop.
    /// </summary>
    public static BattleState Scripted(BattleState state, params int[] draws) =>
        state.WithCombat(state.Combat! with { Random = RandomStream.Scripted(draws) });

    /// <summary>Nombre de tirages consommés depuis la création de la bataille (ou depuis l'imposition du flux).</summary>
    public static long Draws(BattleState state) => state.Combat!.Random.Draws;

    /// <summary>Unité telle que son propre camp la connaît (ressources, profil et données de combat compris).</summary>
    public static KnownUnit Own(BattleState state, string id) => ObservationKit.Own(state, id);

    /// <summary>Sources de la connaissance de <paramref name="id"/> par <paramref name="observer"/>, ou <c>null</c> si elle est inconnue.</summary>
    public static string? Bases(BattleState state, Side observer, string id) =>
        state.ViewOf(observer).Units.SingleOrDefault(unit => unit.Id.Value == id) is KnownUnit known
            ? string.Join(",", known.Bases)
            : null;

    /// <summary>Vues des trois camps, sources comprises, et unités propres avec ressources et données de combat.</summary>
    public static string Views(BattleState state) =>
        string.Join(" | ", Enum.GetValues<Side>().Select(side =>
            $"{side}: {ObservationKit.Known(state.ViewOf(side))} ; propres : "
            + string.Join(" ", state.ViewOf(side).Units.Where(unit => unit.Side == side).Select(Describe))));

    /// <summary>Description complète d'une unité propre : état physique, ressources, munitions.</summary>
    public static string Describe(KnownUnit unit) =>
        $"{unit.Id}({unit.Condition},{unit.Posture},{unit.Position},{unit.Orientation},TU={unit.Resources?.Tu},"
        + $"PV={unit.Combat?.HitPoints},cart={unit.Combat?.LoadedRounds},rés=[{string.Join(",", unit.Combat?.SpareMagazines ?? [])}])";

    /// <summary>Unité de bataille construite d'une unité de scénario (pour les calculs du moteur faits hors bataille).</summary>
    public static BattleUnit Unit(BattleUnitSetup setup) => BattleUnit.From(setup);
}

/// <summary>
/// Oracle indépendant de la chance de toucher (M8-C05, M8-C15) : la valeur exacte
/// v = min(B + M + f(√n) − p · max(0, √n − E), 100) · k / 18, avec la pente p = h / 2 en points par case et f le profil de
/// distance du mode, est comparée à des seuils rationnels sans jamais extraire de racine : la précision brute s'écrit
/// a + b√n sur chaque segment du profil, et le signe de a + b√n se lit sur ceux de a et de b, puis sur a² et b²n. Avec
/// k &gt; 0, v ≥ c équivaut à « précision brute ≥ 18c / k et 100 ≥ 18c / k » : la borne à 100 précède l'exposition, sans
/// arrondi. L'arrondi au plus proche, moitié vers le haut, est l'entier r tel que r − 1/2 ≤ v &lt; r + 1/2, trouvé par
/// dichotomie ; puis bornage entre 0 et 100. Arithmétique en <see cref="BigInteger"/>, sans virgule flottante. Méthode
/// différente de celle du moteur (encadrement par racine entière d'une forme linéaire).
/// </summary>
internal static class ChanceOracle
{
    /// <summary>Fraction exacte, dénominateur strictement positif.</summary>
    private readonly record struct Fraction(BigInteger Num, BigInteger Den)
    {
        public static Fraction Of(BigInteger num, BigInteger den) => den.Sign < 0 ? new(-num, -den) : new(num, den);

        public static Fraction operator +(Fraction a, Fraction b) => Of((a.Num * b.Den) + (b.Num * a.Den), a.Den * b.Den);

        public static Fraction operator -(Fraction a, Fraction b) => Of((a.Num * b.Den) - (b.Num * a.Den), a.Den * b.Den);

        public static Fraction operator *(Fraction a, Fraction b) => Of(a.Num * b.Num, a.Den * b.Den);

        public static Fraction operator /(Fraction a, Fraction b) => Of(a.Num * b.Den, a.Den * b.Num);

        public int CompareTo(Fraction other) => ((Num * other.Den) - (other.Num * Den)).Sign;
    }

    /// <summary>Profils du fusil de dotation, recopiés de la section 15 de <c>MEC-0008</c>, et non lus dans le moteur.</summary>
    private static readonly (int Distance, int Modifier)[] SnapProfile = [(3, 15), (6, 0)];

    private static readonly (int Distance, int Modifier)[] AimedProfile = [(3, 25), (6, 0)];

    /// <summary>a + b√n ≥ 0 ?</summary>
    private static bool IsNonNegative(Fraction a, Fraction b, long n)
    {
        int signA = a.Num.Sign;
        int signB = n == 0 ? 0 : b.Num.Sign;
        if (signA >= 0 && signB >= 0)
        {
            return true;
        }

        if (signA <= 0 && signB <= 0)
        {
            return false;
        }

        // Signes contraires : le terme positif l'emporte si son carré est au moins égal à celui de l'autre.
        int squares = (a * a).CompareTo(b * b * Fraction.Of(n, 1));
        return signA > 0 ? squares >= 0 : squares <= 0;
    }

    /// <summary>
    /// Modificateur de profil f(√n) sous la forme (constante, coefficient de √n) : modificateur du premier point en deçà de
    /// lui, interpolation linéaire entre deux points, zéro au-delà du dernier et pour un profil vide.
    /// </summary>
    private static (Fraction Constant, Fraction Root) ProfileAt((int Distance, int Modifier)[] profile, long n)
    {
        Fraction zero = Fraction.Of(0, 1);
        if (profile.Length == 0 || n > (long)profile[^1].Distance * profile[^1].Distance)
        {
            return (zero, zero);
        }

        if (n <= (long)profile[0].Distance * profile[0].Distance)
        {
            return (Fraction.Of(profile[0].Modifier, 1), zero);
        }

        int upper = Array.FindIndex(profile, point => n <= (long)point.Distance * point.Distance);
        (int fromDistance, int fromModifier) = profile[upper - 1];
        (int toDistance, int toModifier) = profile[upper];
        Fraction slope = Fraction.Of(toModifier - fromModifier, toDistance - fromDistance);
        return (Fraction.Of(fromModifier, 1) - (slope * Fraction.Of(fromDistance, 1)), slope);
    }

    /// <summary>
    /// Chance attendue, en pourcentage entier de 0 à 100 : précision de base <paramref name="baseAccuracy"/>, modificateur
    /// du mode <paramref name="modifier"/>, pente <paramref name="lossHalfPoints"/> en demi-points par case, portée efficace
    /// <paramref name="effective"/> en cases, distance √<paramref name="n"/> cases, <paramref name="exposed"/> points
    /// exposés sur 18, profil de distance <paramref name="profile"/> (absent : aucun modificateur).
    /// </summary>
    public static int Expected(
        int baseAccuracy, int modifier, int lossHalfPoints, int effective, long n, int exposed, (int Distance, int Modifier)[]? profile = null)
    {
        if (exposed == 0)
        {
            return 0;
        }

        // Précision brute = constant + root · √n.
        (Fraction constant, Fraction root) = ProfileAt(profile ?? [], n);
        constant += Fraction.Of(baseAccuracy + modifier, 1);
        if (n > (long)effective * effective)
        {
            Fraction slope = Fraction.Of(lossHalfPoints, 2);
            constant += slope * Fraction.Of(effective, 1);
            root -= slope;
        }

        Fraction hundred = Fraction.Of(100, 1);
        bool AtLeast(Fraction threshold)
        {
            Fraction needed = threshold * Fraction.Of(18, exposed);
            return hundred.CompareTo(needed) >= 0 && IsNonNegative(constant - needed, root, n);
        }

        int low = -100000;
        int high = 100000;

        // Plus grand r tel que v ≥ r − 1/2 : c'est l'arrondi, moitié vers le haut.
        while (low < high)
        {
            int middle = low + ((high - low + 1) / 2);
            if (AtLeast(Fraction.Of((2L * middle) - 1, 2)))
            {
                low = middle;
            }
            else
            {
                high = middle - 1;
            }
        }

        return Math.Clamp(low, 0, 100);
    }

    /// <summary>
    /// Chance attendue avec les tables expérimentales (section 7), le fusil de dotation et ses profils de distance
    /// (section 15).
    /// </summary>
    public static int Experimental(int dexterity, int perception, FireMode mode, long n, int exposed) =>
        Expected(
            36 + (8 * dexterity), mode == FireMode.Aimed ? 15 : 0, 9 - perception, 10, n, exposed, mode == FireMode.Aimed ? AimedProfile : SnapProfile);
}

/// <summary>
/// Oracle indépendant des dix-huit points d'exposition (M8-C04, M8-C12), écrit d'après le seul texte de la règle, et de
/// leur blocage par l'oracle de ligne de vue de <see cref="ObservationOracle"/> (M7-C05 : obstacles, frôlement admis,
/// jonctions bloquantes ; unités et corps sans effet). Lecture retenue : six tranches égales de la dimension longitudinale
/// (hauteur debout ou à genou, longueur couché), un point au milieu de chaque tranche ; trois points « répartis » sur la
/// largeur, au milieu de trois bandes égales, soit −L/3, 0 et +L/3 depuis le plan de symétrie ; plan médian du volume réel
/// (centre du volume, ancrage compris) ; couché, plan horizontal relevé à la hauteur de l'œil couché du profil. Les
/// décalages sont tournés par les rotations exactes de <see cref="ExactOracles"/>, pas par le cadre de l'emprise du moteur.
/// </summary>
internal static class ExposureOracle
{
    /// <summary>Points d'exposition, tranche après tranche, de gauche à droite (l'ordre n'est pas comparé).</summary>
    public static List<Point3> Points(ObservationOracle oracle, ObservedUnit target, int proneEyeMm)
    {
        Vec center = oracle.BodyCenter(target);
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)target.Orientation);
        var points = new List<Point3>(18);
        for (int slice = 0; slice < 6; slice++)
        {
            for (int band = -1; band <= 1; band++)
            {
                Rational lateral = Rational.Of(band * (long)target.WidthMm, 3);
                Rational along;
                Rational height;
                if (target.Posture == Posture.Prone)
                {
                    // Milieu de la tranche i le long de la longueur, compté depuis le centre du volume : (2i + 1)/12 − 1/2.
                    along = Rational.Of(((2L * slice) + 1) * target.DepthMm, 12) - Rational.Of(target.DepthMm, 2);
                    height = proneEyeMm;
                }
                else
                {
                    along = Rational.Zero;
                    height = Rational.Of(((2L * slice) + 1) * target.HeightMm, 12);
                }

                // Décalage écrit face au nord (latéral vers l'est, avant vers le nord, y vers le sud), puis tourné.
                Vec offset = ExactOracles.Rotate(new Vec(lateral, -along), cos, sin);
                Vec at = center + offset;
                points.Add(new Point3(at.X, at.Y, height));
            }
        }

        return points;
    }

    /// <summary>Points exposés à <paramref name="eye"/> : lignes dégagées selon l'oracle de M7-C05.</summary>
    public static int Count(ObservationOracle oracle, Point3 eye, ObservedUnit target, int proneEyeMm) =>
        Points(oracle, target, proneEyeMm).Count(point => oracle.LineIsClear(eye, point));

    /// <summary>Œil du tireur dans une orientation donnée (oracle d'observation).</summary>
    public static Point3 EyeOf(ObservationOracle oracle, BattleUnitSetup shooter, Direction orientation) =>
        oracle.Eye(ObservedUnit.From(shooter) with { Orientation = orientation });

    /// <summary>Nombre attendu de points exposés d'une cible de scénario, pour un tireur de scénario tourné vers <paramref name="orientation"/>.</summary>
    public static int Count(TacticalMap map, BattleUnitSetup shooter, Direction orientation, BattleUnitSetup target)
    {
        var oracle = new ObservationOracle(map);
        return Count(oracle, EyeOf(oracle, shooter, orientation), ObservedUnit.From(target), target.Profile!.Prone.EyeHeightMm);
    }

    /// <summary>Forme canonique d'un point pour comparer des ensembles.</summary>
    public static string Key(Surd x, Surd y, Surd z) => $"{x}|{y}|{z}";
}
