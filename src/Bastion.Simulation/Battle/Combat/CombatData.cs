namespace Bastion.Simulation.Battle;

/// <summary>Mode de tir du fusil de dotation (MEC-0008, M8-C02) : instantané ou visé. Aucun autre mode en T1 (ni rafale).</summary>
public enum FireMode
{
    /// <summary>Tir instantané.</summary>
    Snap,

    /// <summary>Tir visé.</summary>
    Aimed,
}

/// <summary>
/// Point d'un profil de distance (M8-C15) : à <paramref name="DistanceCells"/> cases, la précision reçoit
/// <paramref name="Modifier"/> points de pourcentage, bonus ou malus.
/// </summary>
public readonly record struct DistancePoint(int DistanceCells, int Modifier);

/// <summary>
/// Mode d'une arme (M8-C02) : coût fixe en TU et modificateur de précision, en points de pourcentage. Aucune action de
/// combat ne dépense d'énergie (CB4).
/// </summary>
public sealed record WeaponMode(int TuCost, int AccuracyModifier)
{
    /// <summary>
    /// Profil de distance du mode (M8-C15), vide par défaut (modificateur nul) : points aux distances strictement
    /// croissantes, positives ou nulles, dont le dernier a un modificateur nul et une distance au plus égale à la portée
    /// efficace de l'arme. En deçà du premier point, son modificateur ; entre deux points, interpolation linéaire exacte ;
    /// au-delà du dernier, zéro. La liste fournie est copiée : la modifier ensuite ne change pas le mode. Une liste nulle est
    /// gardée telle quelle, puis refusée par la création de la bataille.
    /// </summary>
    public IReadOnlyList<DistancePoint> DistanceProfile
    {
        get => _distanceProfile;
        init => _distanceProfile = value is null ? null! : new ValueList<DistancePoint>(value);
    }

    private readonly ValueList<DistancePoint> _distanceProfile = new([]);

    /// <summary>Égalité de valeur, profil compris, point par point.</summary>
    public bool Equals(WeaponMode? other) =>
        other is not null
        && TuCost == other.TuCost
        && AccuracyModifier == other.AccuracyModifier
        && DistanceProfile.SequenceEqual(other.DistanceProfile);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(TuCost);
        hash.Add(AccuracyModifier);
        foreach (DistancePoint point in DistanceProfile)
        {
            hash.Add(point);
        }

        return hash.ToHashCode();
    }
}

/// <summary>
/// Définition d'une arme de dotation (M8-C02, section 7 de <c>MEC-0008</c>) : puissance, deux modes, portées efficace et
/// maximale en cases, capacité du chargeur et coût du rechargement en TU. Donnée de profil, expérimentale et configurable,
/// et non un équilibrage définitif. Sans inventaire : l'arme est portée par le profil de l'unité.
/// </summary>
/// <param name="Name">Nom de l'arme, non vide.</param>
/// <param name="Power">Puissance, positive ou nulle : les dégâts d'un coup au but en sont une fraction de 50 à 150 % (M8-C08).</param>
/// <param name="EffectiveRangeCells">Portée efficace, en cases : au-delà, la précision diminue (M8-C05).</param>
/// <param name="MaximumRangeCells">Portée maximale, en cases : au-delà, le tir est refusé (M8-C03).</param>
/// <param name="MagazineCapacity">Capacité d'un chargeur, en cartouches, strictement positive.</param>
/// <param name="ReloadTu">Coût du rechargement en TU, positif ou nul ; sans énergie.</param>
public sealed record Weapon(
    string Name,
    int Power,
    WeaponMode Snap,
    WeaponMode Aimed,
    int EffectiveRangeCells,
    int MaximumRangeCells,
    int MagazineCapacity,
    int ReloadTu)
{
    /// <summary>
    /// Fusil de dotation des essais (sections 7 et 15 de <c>MEC-0008</c>, paramètres expérimentaux acceptés) : profil de
    /// courte portée + 15 en instantané et + 25 en visé jusqu'à 3 cases, puis décroissance linéaire jusqu'à 0 à 6 cases.
    /// </summary>
    public static Weapon ServiceRifle { get; } = new(
        "fusil de dotation",
        12,
        new WeaponMode(15, 0) { DistanceProfile = [new(3, 15), new(6, 0)] },
        new WeaponMode(24, 15) { DistanceProfile = [new(3, 25), new(6, 0)] },
        10,
        25,
        10,
        12);

    /// <summary>Mode demandé.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Mode hors de l'énumération.</exception>
    public WeaponMode ModeOf(FireMode mode) => mode switch
    {
        FireMode.Snap => Snap,
        FireMode.Aimed => Aimed,
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode de tir inconnu."),
    };
}

/// <summary>
/// Données de combat d'un type d'unité (M8-C01, M8-C02) : points de vie maximaux et arme de dotation, portée par le profil.
/// Facultatives dans <see cref="UnitProfile"/> : seules les unités d'un scénario de combat en ont besoin.
/// </summary>
public sealed record CombatProfile(int MaxHitPoints, Weapon Weapon);

/// <summary>
/// Caractéristiques, santé et munitions d'une unité combattante (M8-C01, M8-C02) : Dextérité et Perception, entières de 1 à
/// 6 ; points de vie courants ; cartouches du chargeur engagé ; réserve de chargeurs compatibles, simple liste de
/// remplissages, sans grille ni poids. Valeur par unité, donnée par le scénario puis tenue par le moteur ; la réserve est
/// rangée du plus plein au moins plein.
/// </summary>
/// <param name="Dexterity">Dextérité, de 1 à 6 : précision de base (M8-C05).</param>
/// <param name="Perception">
/// Perception, de 1 à 6 : perte de précision avec la distance (M8-C05). Elle n'a aucun effet sur la vision (M8-I05).
/// </param>
/// <param name="HitPoints">Points de vie courants, de 0 au maximum du profil.</param>
/// <param name="LoadedRounds">Cartouches du chargeur engagé, de 0 à la capacité.</param>
/// <param name="SpareMagazines">Remplissages des chargeurs de réserve, chacun de 1 à la capacité : un chargeur vide n'en fait pas partie.</param>
public sealed record Combatant(int Dexterity, int Perception, int HitPoints, int LoadedRounds, IReadOnlyList<int> SpareMagazines)
{
    /// <summary>Égalité de valeur, réserve comprise, élément par élément.</summary>
    public bool Equals(Combatant? other) =>
        other is not null
        && Dexterity == other.Dexterity
        && Perception == other.Perception
        && HitPoints == other.HitPoints
        && LoadedRounds == other.LoadedRounds
        && SpareMagazines.SequenceEqual(other.SpareMagazines);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Dexterity);
        hash.Add(Perception);
        hash.Add(HitPoints);
        hash.Add(LoadedRounds);
        foreach (int magazine in SpareMagazines)
        {
            hash.Add(magazine);
        }

        return hash.ToHashCode();
    }

    /// <summary>Forme canonique : réserve copiée et rangée du plus plein au moins plein.</summary>
    internal Combatant Normalized() =>
        this with { SpareMagazines = new ValueList<int>(SpareMagazines.OrderByDescending(rounds => rounds)) };
}

/// <summary>
/// Tables de conversion des caractéristiques (M8-C01, M8-C05), configurables : une entrée par valeur de 1 à 6.
/// <see cref="BaseAccuracy"/> donne la précision de base selon la Dextérité ; <see cref="DistanceLossHalfPoints"/> donne
/// la pente de la perte à distance selon la Perception, en demi-points de pourcentage par case au-delà de la portée
/// efficace (la pente est rationnelle : 3,5 points s'écrit 7). Les listes fournies sont copiées : les modifier ensuite ne
/// change pas les tables. Une liste nulle est gardée telle quelle, puis refusée par la création de la bataille.
/// </summary>
public sealed record CombatTables(IReadOnlyList<int> BaseAccuracy, IReadOnlyList<int> DistanceLossHalfPoints)
{
    private readonly ValueList<int> _baseAccuracy = Copy(BaseAccuracy);
    private readonly ValueList<int> _distanceLossHalfPoints = Copy(DistanceLossHalfPoints);

    /// <summary>Précision de base, en pourcentage, par Dextérité de 1 à 6 (M8-C01, M8-C05).</summary>
    public IReadOnlyList<int> BaseAccuracy
    {
        get => _baseAccuracy;
        init => _baseAccuracy = Copy(value);
    }

    /// <summary>Pente de la perte à distance, en demi-points de pourcentage par case, par Perception de 1 à 6 (M8-C01, M8-C05).</summary>
    public IReadOnlyList<int> DistanceLossHalfPoints
    {
        get => _distanceLossHalfPoints;
        init => _distanceLossHalfPoints = Copy(value);
    }

    /// <summary>Nombre d'entrées de chaque table : caractéristiques de 1 à 6 (M8-C01).</summary>
    public const int Entries = 6;

    /// <summary>
    /// Tables expérimentales acceptées pour T1 (section 7 de <c>MEC-0008</c>) : précision de base = 36 + 8 × Dextérité ;
    /// pente = (9 − Perception) / 2 points par case.
    /// </summary>
    public static CombatTables Experimental { get; } = new(
        new ValueList<int>([44, 52, 60, 68, 76, 84]),
        new ValueList<int>([8, 7, 6, 5, 4, 3]));

    /// <summary>Précision de base d'une Dextérité de 1 à 6.</summary>
    internal int BaseAccuracyOf(int dexterity) => BaseAccuracy[dexterity - 1];

    /// <summary>Pente de la perte, en demi-points par case, d'une Perception de 1 à 6.</summary>
    internal int LossHalfPointsOf(int perception) => DistanceLossHalfPoints[perception - 1];

    private static ValueList<int> Copy(IReadOnlyList<int> values) => values is null ? null! : new ValueList<int>(values);
}

/// <summary>
/// Réglages d'un scénario de combat (<c>MEC-0008</c>) : tables de conversion et graine de la bataille (M8-C07). Un scénario
/// qui en porte est un scénario de combat, où les règles de T1 s'appliquent ; les autres conservent leurs comportements.
/// </summary>
public sealed record CombatSettings(CombatTables Tables, ulong Seed);

/// <summary>Issue d'une bataille de combat (M8-C13).</summary>
public enum BattleOutcome
{
    /// <summary>Aucun Hostile n'est apte.</summary>
    Victory,

    /// <summary>Aucune unité du Joueur n'est apte ; prioritaire en cas d'élimination simultanée.</summary>
    Defeat,
}
