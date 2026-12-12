using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;
using Bastion.Simulation.Tests.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Unité telle que l'oracle d'observation la décrit : état physique seul (camp, état tactique, posture, case,
/// orientation, volume réel et son ancrage, profil). Construite depuis un <see cref="BattleUnitSetup"/> ou depuis l'unité
/// d'un camp dans sa propre vue (<see cref="KnownUnit"/> avec <c>Bases = [Own]</c>), jamais depuis l'état interne du
/// moteur.
/// </summary>
/// <param name="ForwardOffsetMm">
/// Ancrage du volume (décision du propriétaire du 12 décembre 2026, ancrage du couché par la tête) : décalage signé du
/// centre du volume depuis le centre de la case, le long de la face, en millimètres ; −750 pour le couché ancré par la
/// tête, 0 pour un volume centré.
/// </param>
internal sealed record ObservedUnit(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Cell,
    Direction Orientation,
    int WidthMm,
    int DepthMm,
    int HeightMm,
    UnitProfile? Profile,
    int ForwardOffsetMm = 0)
{
    public bool IsConscious => Condition is UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit;

    public static ObservedUnit From(BattleUnitSetup setup) =>
        new(setup.Id, setup.Side, setup.Condition, setup.Posture, setup.Position, setup.Orientation,
            setup.Body.WidthMm, setup.Body.DepthMm, setup.Body.HeightMm, setup.Profile, setup.Body.ForwardOffsetMm);

    public static ObservedUnit From(KnownUnit own) =>
        new(own.Id, own.Side, own.Condition, own.Posture, own.Position, own.Orientation, own.WidthMm, own.DepthMm, own.HeightMm, own.Profile,
            own.ForwardOffsetMm);

    /// <summary>
    /// L'unité dans une autre posture : volume du profil pour cette posture, ancrage compris (M7-C03, point 5). Exige un
    /// profil.
    /// </summary>
    public ObservedUnit InPosture(Posture posture)
    {
        UnitProfile profile = Profile ?? throw new InvalidOperationException($"{Id} n'a pas de profil.");
        UnitBody body = profile.ShapeOf(posture).Body;
        return this with
        {
            Posture = posture,
            WidthMm = body.WidthMm,
            DepthMm = body.DepthMm,
            HeightMm = body.HeightMm,
            ForwardOffsetMm = body.ForwardOffsetMm,
        };
    }
}

/// <summary>Point de l'espace, en millimètres : x vers l'est, y vers le sud, z vers le haut depuis le sol.</summary>
internal readonly record struct Point3(Surd X, Surd Y, Surd Z)
{
    public override string ToString() => $"({X}; {Y}; {Z})";
}

/// <summary>
/// Prisme droit opaque de l'oracle : base fermée [MinX, MaxX] × [MinY, MaxY], hauteur en millimètres (M7-C05). Une case
/// infranchissable donne la case entière et sa hauteur ; un mur donne le pavé de son arête (épaisseur centrée,
/// longueur d'une case) et la hauteur pleine.
/// </summary>
internal sealed record OraclePrism(string Label, Rational MinX, Rational MinY, Rational MaxX, Rational MaxY, int HeightMm);

/// <summary>
/// Jonction de deux prismes distincts dont les bases fermées se touchent sans que leurs intérieurs se chevauchent
/// (M7-C05 (b)) : leur intersection, un segment aligné ou un point, et la plus petite des deux hauteurs.
/// </summary>
internal sealed record OracleJunction(string Label, Rational MinX, Rational MinY, Rational MaxX, Rational MaxY, int HeightMm)
{
    public bool IsPoint => MinX.CompareTo(MaxX) == 0 && MinY.CompareTo(MaxY) == 0;
}

/// <summary>Constat de l'oracle pour un point visé : champ, limite du champ, portée et ligne de vue.</summary>
internal sealed record AimCheck(string Point, Point3 Position, bool InField, bool OnFieldLimit, bool InRange, bool Clear)
{
    public bool Seen => InField && InRange && Clear;
}

/// <summary>Sources physiques attendues d'une unité dans la vue d'un camp : vue (M7-C06) et contact au repos (M7-C07).</summary>
internal readonly record struct ExpectedSources(bool Sight, bool Contact);

/// <summary>
/// Oracle d'observation, écrit dans les tests seulement et indépendant du moteur (aucun appel de <c>StepGeometry</c>,
/// <c>UnitFootprints</c>, <c>ContactGeometry</c>, <c>Collision</c> ni du code de perception). Il réalise, à partir des seuls
/// textes du contrat du LOT-1T : M7-C02 (œil, à la position d'observation modifiée par le mandat LOT-1T v1.1, §4, et
/// points visés), M7-C05 (ligne de vue 3D, frôlement admis, jonctions
/// bloquantes), M7-C06 (champ, portée, partage dans le camp) et M7-C07 (contact au repos) ; et l'ancrage du couché par la
/// tête (décision du propriétaire du 12 décembre 2026) : volume décalé le long de la face, décalages de l'œil comptés
/// depuis le centre du volume (<see cref="BodyCenter"/>).
/// </summary>
/// <remarks>
/// <para>
/// <b>Méthode, choisie différente de celle que le moteur emploiera probablement</b> (coupure de Liang et Barsky : un
/// intervalle de t par obstacle, intersecté avec ]0, 1[). Ici, chaque condition de blocage est d'abord écrite comme un
/// prédicat <i>ponctuel</i>, lu littéralement dans M7-C05 : « le point S(t) est-il dans l'intérieur strict de la base
/// d'un prisme, sous sa hauteur ? » (a) ; « est-il dans l'intérieur relatif d'une jonction, sous la plus petite des deux
/// hauteurs ? » (b). Pour un prisme ou une jonction donnés, ce prédicat ne dépend que des signes de cinq fonctions
/// affines de t (x(t) − bornes en x, y(t) − bornes en y, z(t) − hauteur) : il est constant entre deux valeurs de coupure
/// consécutives, où l'une de ces fonctions s'annule. L'oracle l'évalue donc exactement aux coupures elles-mêmes et au
/// milieu de chaque intervalle entre deux coupures consécutives de [0, 1] ; cet échantillon fini décide exactement s'il
/// existe un t ∈ ]0, 1[ qui bloque. Pour (a), l'ensemble des t bloquants est ouvert : les milieux suffisent ; pour (b),
/// il peut se réduire à un instant isolé, d'où l'évaluation aux coupures.
/// </para>
/// <para>
/// <b>Champ.</b> Le moteur utilisera probablement les produits scalaires entiers du contrat (u·d ≥ |v·d|). L'oracle fait
/// tourner d dans le repère de l'observateur (rotation exacte de −θ dans ℚ(√2), <see cref="ExactOracles.Rotate"/>),
/// puis compare la composante avant et la composante latérale : même secteur, autre calcul.
/// </para>
/// <para>
/// <b>Mode commun assumé.</b> L'arithmétique exacte (<see cref="Rational"/>, <see cref="Surd"/>, <see cref="Vec"/>) est
/// partagée avec le noyau ; elle est couverte par <c>KernelBoundaryTests</c>. Les emprises (coins, contact) viennent de
/// <see cref="ExactOracles"/> (oracles O1 et O2 du LOT-1M), eux-mêmes indépendants du noyau. Aucune virgule flottante,
/// aucune tolérance.
/// </para>
/// <para>
/// <b>Lecture littérale retenue</b> (contrat, M7-C05) : les bords de la carte ne sont pas des obstacles visuels ; seuls le
/// sont les cases infranchissables et les murs. Les jonctions sont calculées entre tous les prismes, murs et blocs mêlés.
/// </para>
/// </remarks>
internal sealed class ObservationOracle
{
    private readonly List<OraclePrism> _prisms;
    private readonly List<OracleJunction> _junctions;

    public ObservationOracle(TacticalMap map)
        : this(map, 0)
    {
    }

    /// <summary>
    /// Oracle dont chaque prisme est épaissi de <paramref name="marginMm"/> en plan et en hauteur (négatif : aminci). Sert
    /// seulement à vérifier qu'une prémisse de scénario ne tient pas à un frôlement exact : une vue qui subsiste quand les
    /// obstacles sont épaissis de 1 mm est franche.
    /// </summary>
    public ObservationOracle(TacticalMap map, int marginMm)
    {
        CellMm = map.CellWidthMm;
        _prisms = BuildPrisms(map)
            .Select(prism => prism with
            {
                MinX = prism.MinX - marginMm,
                MinY = prism.MinY - marginMm,
                MaxX = prism.MaxX + marginMm,
                MaxY = prism.MaxY + marginMm,
                HeightMm = prism.HeightMm + marginMm,
            })
            .ToList();
        _junctions = BuildJunctions(_prisms);
    }

    public int CellMm { get; }

    public IReadOnlyList<OraclePrism> Prisms => _prisms;

    public IReadOnlyList<OracleJunction> Junctions => _junctions;

    // ------------------------------------------------------------------------------------------------
    // M7-C02 : œil et points visés
    // ------------------------------------------------------------------------------------------------

    public Vec Center(GridPosition cell) => new((Rational)((long)cell.Column * CellMm), (Rational)((long)cell.Row * CellMm));

    /// <summary>
    /// Centre du volume réel (ancrage du couché par la tête, décision du propriétaire du 12 décembre 2026) : centre de la
    /// case, décalé de <see cref="ObservedUnit.ForwardOffsetMm"/> le long de la face (<see cref="EyeOffset"/>, sans décalage
    /// latéral). Couché du gabarit humain : centre de la case − 750·face ; volume centré : centre de la case.
    /// </summary>
    public Vec BodyCenter(ObservedUnit unit) => Center(unit.Cell) + EyeOffset(unit.Orientation, unit.ForwardOffsetMm, 0);

    /// <summary>
    /// Œil (M7-C02 modifiée par le mandat LOT-1T v1.1, §4 ; annotation du 12 décembre 2026 ; ancrage du couché par la tête,
    /// décision du 12 décembre 2026) : position d'observation de la posture courante, à la hauteur des yeux du profil,
    /// décalée depuis le centre du volume (<see cref="BodyCenter"/>) du décalage longitudinal vers la face et du décalage
    /// latéral vers la droite, dans le repère de l'orientation (<see cref="EyeOffset"/>). Sans décalage d'œil ni d'ancrage
    /// (debout et agenouillé du fantassin), l'œil reste sur l'axe vertical du centre de la case ; couché, le volume est
    /// 750 mm derrière le centre de la case et l'œil 750 mm devant le centre du volume : il est au centre de la case.
    /// </summary>
    public Point3 Eye(ObservedUnit observer)
    {
        UnitProfile profile = observer.Profile ?? throw new InvalidOperationException($"{observer.Id} n'a pas de profil : pas d'œil.");
        PostureShape shape = profile.ShapeOf(observer.Posture);
        Vec at = BodyCenter(observer) + EyeOffset(observer.Orientation, shape.EyeForwardMm, shape.EyeLateralMm);
        return new Point3(at.X, at.Y, (Rational)shape.EyeHeightMm);
    }

    /// <summary>
    /// Décalage horizontal de l'œil, exact dans ℚ(√2). Calcul propre à l'oracle, sans le cadre de l'emprise du moteur : le
    /// décalage est écrit face au nord, (latéral ; −avant) (la droite est alors l'est, la face le nord, y vers le sud), puis
    /// tourné de θ = rang × 45°, sens horaire à l'écran, par composition de rotations élémentaires
    /// (<see cref="ExactOracles.EighthTurns"/>, <see cref="ExactOracles.Rotate"/>), comme les coins des emprises de l'oracle.
    /// </summary>
    public static Vec EyeOffset(Direction heading, int forwardMm, int lateralMm)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns((int)heading);
        return ExactOracles.Rotate(new Vec(lateralMm, -forwardMm), cos, sin);
    }

    /// <summary>
    /// Points visés, dans la posture courante (volume réel, ancré) : centre du dessus, centre à mi-hauteur, puis les quatre
    /// coins du dessus du volume orienté (coins dans ℚ(√2) pour une orientation diagonale). Les centres sont ceux du volume
    /// (<see cref="BodyCenter"/>), pas ceux de la case.
    /// </summary>
    public (string Name, Point3 Position)[] AimPoints(ObservedUnit target)
    {
        Vec center = BodyCenter(target);
        Surd top = (Rational)target.HeightMm;
        Surd middle = Rational.Of(target.HeightMm, 2);
        Vec[] corners = ExactOracles.FootprintVertices(center, Rational.Of(target.WidthMm, 2), Rational.Of(target.DepthMm, 2), target.Orientation);
        return
        [
            ("dessus", new Point3(center.X, center.Y, top)),
            ("mi-hauteur", new Point3(center.X, center.Y, middle)),
            ("coin 0", new Point3(corners[0].X, corners[0].Y, top)),
            ("coin 1", new Point3(corners[1].X, corners[1].Y, top)),
            ("coin 2", new Point3(corners[2].X, corners[2].Y, top)),
            ("coin 3", new Point3(corners[3].X, corners[3].Y, top)),
        ];
    }

    // ------------------------------------------------------------------------------------------------
    // M7-C06 (1) et (2) : champ et portée
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Le vecteur en plan (dx, dy), de l'œil vers le point, est-il dans le secteur de <paramref name="fieldDegrees"/>
    /// centré sur <paramref name="heading"/>, limites comprises ? d = 0 est dedans.
    /// </summary>
    public static bool InField(Direction heading, int fieldDegrees, Surd dx, Surd dy) =>
        FieldPosition(heading, fieldDegrees, dx, dy) >= 0;

    /// <summary>Le vecteur est-il exactement sur une limite du secteur (90, 180 ou 270 degrés) ?</summary>
    public static bool OnFieldLimit(Direction heading, int fieldDegrees, Surd dx, Surd dy) =>
        fieldDegrees != 360 && FieldPosition(heading, fieldDegrees, dx, dy) == 0 && (dx.Sign != 0 || dy.Sign != 0);

    /// <summary>
    /// Signe de la marge dans le secteur, dans le repère de l'observateur : d tourné de −θ (cap de rang r, θ = r × 45°,
    /// sens horaire à l'écran, repère de <see cref="ExactOracles"/>), la face devient le nord (0, −1) ; « avant » = −y,
    /// « latéral » = |x|. 90° : avant − latéral ; 180° : avant ; 270° : avant + latéral ; 360° : toujours dedans.
    /// </summary>
    private static int FieldPosition(Direction heading, int fieldDegrees, Surd dx, Surd dy)
    {
        (Surd cos, Surd sin) = ExactOracles.EighthTurns(-(int)heading);
        Vec local = ExactOracles.Rotate(new Vec(dx, dy), cos, sin);
        Surd ahead = -local.Y;
        Surd lateral = local.X.Sign < 0 ? -local.X : local.X;
        return fieldDegrees switch
        {
            90 => (ahead - lateral).Sign,
            180 => ahead.Sign,
            270 => (ahead + lateral).Sign,
            360 => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(fieldDegrees), fieldDegrees, "Champ hors de {90, 180, 270, 360}."),
        };
    }

    /// <summary>Distance 3D de l'œil au point au plus égale à la portée (comparaison exacte des carrés).</summary>
    public static bool InRange(Point3 eye, Point3 point, int rangeMm)
    {
        Surd dx = point.X - eye.X;
        Surd dy = point.Y - eye.Y;
        Surd dz = point.Z - eye.Z;
        Surd squared = dx * dx + dy * dy + dz * dz;
        return squared.CompareTo((long)rangeMm * rangeMm) <= 0;
    }

    // ------------------------------------------------------------------------------------------------
    // M7-C05 : ligne de vue
    // ------------------------------------------------------------------------------------------------

    /// <summary>Le segment de l'œil au point visé est-il dégagé, au sens de M7-C05 ?</summary>
    public bool LineIsClear(Point3 eye, Point3 point) => FirstBlocker(eye, point) is null;

    /// <summary>Libellé du premier prisme (a) ou de la première jonction (b) qui bloque le segment, ou <c>null</c>.</summary>
    public string? FirstBlocker(Point3 eye, Point3 point)
    {
        Surd minX = Surd.Min(eye.X, point.X);
        Surd maxX = Surd.Max(eye.X, point.X);
        Surd minY = Surd.Min(eye.Y, point.Y);
        Surd maxY = Surd.Max(eye.Y, point.Y);
        foreach (OraclePrism prism in _prisms)
        {
            // Aucun point du segment ne peut être dans l'intérieur strict de la base : le pavé fermé du segment ne
            // rencontre pas l'intérieur ouvert de la base.
            if (((Surd)prism.MaxX).CompareTo(minX) <= 0 || ((Surd)prism.MinX).CompareTo(maxX) >= 0
                || ((Surd)prism.MaxY).CompareTo(minY) <= 0 || ((Surd)prism.MinY).CompareTo(maxY) >= 0)
            {
                continue;
            }

            if (PrismBlocks(eye, point, prism))
            {
                return prism.Label;
            }
        }

        foreach (OracleJunction junction in _junctions)
        {
            if (((Surd)junction.MaxX).CompareTo(minX) < 0 || ((Surd)junction.MinX).CompareTo(maxX) > 0
                || ((Surd)junction.MaxY).CompareTo(minY) < 0 || ((Surd)junction.MinY).CompareTo(maxY) > 0)
            {
                continue;
            }

            if (JunctionBlocks(eye, point, junction))
            {
                return junction.Label;
            }
        }

        return null;
    }

    /// <summary>(a) : existe-t-il un milieu entre deux coupures consécutives où S(t) est dans le prisme ouvert en plan, sous sa hauteur ?</summary>
    private static bool PrismBlocks(Point3 eye, Point3 point, OraclePrism prism)
    {
        List<Surd> cuts = Cuts(eye, point, prism.MinX, prism.MaxX, prism.MinY, prism.MaxY, prism.HeightMm);
        for (int index = 0; index + 1 < cuts.Count; index++)
        {
            Surd t = (cuts[index] + cuts[index + 1]) * Rational.Half;
            Point3 at = At(eye, point, t);
            if (Between(prism.MinX, at.X, prism.MaxX) && Between(prism.MinY, at.Y, prism.MaxY)
                && at.Z.CompareTo((Rational)prism.HeightMm) < 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>(b) : existe-t-il, parmi les coupures intérieures et les milieux, un t où S(t) est dans l'intérieur relatif de la jonction, sous la hauteur ?</summary>
    private static bool JunctionBlocks(Point3 eye, Point3 point, OracleJunction junction)
    {
        List<Surd> cuts = Cuts(eye, point, junction.MinX, junction.MaxX, junction.MinY, junction.MaxY, junction.HeightMm);
        var candidates = new List<Surd>(2 * cuts.Count);
        for (int index = 0; index + 1 < cuts.Count; index++)
        {
            if (index > 0)
            {
                candidates.Add(cuts[index]);
            }

            candidates.Add((cuts[index] + cuts[index + 1]) * Rational.Half);
        }

        foreach (Surd t in candidates)
        {
            Point3 at = At(eye, point, t);
            if (at.Z.CompareTo((Rational)junction.HeightMm) >= 0)
            {
                continue;
            }

            bool inside = junction.IsPoint
                ? at.X.CompareTo(junction.MinX) == 0 && at.Y.CompareTo(junction.MinY) == 0
                : junction.MinX.CompareTo(junction.MaxX) == 0
                    ? at.X.CompareTo(junction.MinX) == 0 && Between(junction.MinY, at.Y, junction.MaxY)
                    : at.Y.CompareTo(junction.MinY) == 0 && Between(junction.MinX, at.X, junction.MaxX);
            if (inside)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Coupures du segment pour un pavé et une hauteur : 0, 1 et les t ∈ ]0, 1[ où x(t), y(t) ou z(t) atteint une borne,
    /// triées et sans doublon.
    /// </summary>
    private static List<Surd> Cuts(Point3 eye, Point3 point, Rational minX, Rational maxX, Rational minY, Rational maxY, int height)
    {
        var cuts = new List<Surd> { Surd.Zero, (Surd)1 };
        AddCut(cuts, eye.X, point.X - eye.X, minX);
        AddCut(cuts, eye.X, point.X - eye.X, maxX);
        AddCut(cuts, eye.Y, point.Y - eye.Y, minY);
        AddCut(cuts, eye.Y, point.Y - eye.Y, maxY);
        AddCut(cuts, eye.Z, point.Z - eye.Z, height);
        cuts.Sort((first, second) => first.CompareTo(second));
        var distinct = new List<Surd>(cuts.Count);
        foreach (Surd cut in cuts)
        {
            if (distinct.Count == 0 || distinct[^1].CompareTo(cut) != 0)
            {
                distinct.Add(cut);
            }
        }

        return distinct;
    }

    private static void AddCut(List<Surd> cuts, Surd origin, Surd delta, Rational bound)
    {
        if (delta.Sign == 0)
        {
            return;
        }

        Surd t = ((Surd)bound - origin) / delta;
        if (t.Sign > 0 && t.CompareTo(1) < 0)
        {
            cuts.Add(t);
        }
    }

    private static Point3 At(Point3 eye, Point3 point, Surd t) =>
        new(eye.X + (point.X - eye.X) * t, eye.Y + (point.Y - eye.Y) * t, eye.Z + (point.Z - eye.Z) * t);

    private static bool Between(Rational low, Surd value, Rational high) => value.CompareTo(low) > 0 && value.CompareTo(high) < 0;

    // ------------------------------------------------------------------------------------------------
    // M7-C06 : vue d'une unité, d'un camp
    // ------------------------------------------------------------------------------------------------

    /// <summary>Constat point par point de l'observation de <paramref name="target"/> par <paramref name="observer"/>.</summary>
    public AimCheck[] Check(ObservedUnit observer, ObservedUnit target)
    {
        UnitProfile profile = observer.Profile ?? throw new InvalidOperationException($"{observer.Id} n'a pas de profil.");
        Point3 eye = Eye(observer);
        return AimPoints(target).Select(aim =>
        {
            Surd dx = aim.Position.X - eye.X;
            Surd dy = aim.Position.Y - eye.Y;
            bool inField = InField(observer.Orientation, profile.FieldOfViewDegrees, dx, dy);
            bool onLimit = OnFieldLimit(observer.Orientation, profile.FieldOfViewDegrees, dx, dy);
            bool inRange = InRange(eye, aim.Position, profile.ViewRangeMm);
            bool clear = LineIsClear(eye, aim.Position);
            return new AimCheck(aim.Name, aim.Position, inField, onLimit, inRange, clear);
        }).ToArray();
    }

    /// <summary>
    /// <paramref name="observer"/> voit-il <paramref name="target"/> (M7-C06) : observateur conscient, distinct de la cible,
    /// avec un profil de portée strictement positive, et au moins un point visé dans le champ, à portée, par une ligne
    /// dégagée ? Les points sont essayés dans l'ordre, avec arrêt au premier vu.
    /// </summary>
    public bool Sees(ObservedUnit observer, ObservedUnit target)
    {
        if (observer.Id == target.Id || !observer.IsConscious || observer.Profile is not { ViewRangeMm: > 0 } profile)
        {
            return false;
        }

        Point3 eye = Eye(observer);
        foreach ((string _, Point3 position) in AimPoints(target))
        {
            if (InField(observer.Orientation, profile.FieldOfViewDegrees, position.X - eye.X, position.Y - eye.Y)
                && InRange(eye, position, profile.ViewRangeMm)
                && LineIsClear(eye, position))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// M7-C07 : les emprises fermées se rencontrent-elles (contact ou chevauchement, relation O2 de
    /// <see cref="ExactOracles.ClipRelation"/>) ?
    /// </summary>
    public bool Touch(ObservedUnit first, ObservedUnit second) =>
        ExactOracles.ClipRelation(Footprint(first), Footprint(second)) != OracleRelation.Separated;

    /// <summary>Sommets de l'emprise réelle, autour du centre du volume (<see cref="BodyCenter"/>).</summary>
    public Vec[] Footprint(ObservedUnit unit) =>
        ExactOracles.FootprintVertices(BodyCenter(unit), Rational.Of(unit.WidthMm, 2), Rational.Of(unit.DepthMm, 2), unit.Orientation);

    /// <summary>
    /// Sources physiques attendues, pour chaque camp, de chaque unité d'un autre camp : vue (une unité consciente du camp
    /// la voit) et contact (une unité consciente du camp la touche). Les unités sans aucune des deux n'y figurent pas.
    /// </summary>
    public Dictionary<Side, SortedDictionary<string, ExpectedSources>> Expect(IReadOnlyList<ObservedUnit> units)
    {
        var result = new Dictionary<Side, SortedDictionary<string, ExpectedSources>>();
        foreach (Side side in Enum.GetValues<Side>())
        {
            var known = new SortedDictionary<string, ExpectedSources>(StringComparer.Ordinal);
            ObservedUnit[] members = units.Where(unit => unit.Side == side && unit.IsConscious).ToArray();
            foreach (ObservedUnit target in units.Where(unit => unit.Side != side))
            {
                bool contact = members.Any(member => Touch(member, target));
                bool sight = members.Any(member => Sees(member, target));
                if (sight || contact)
                {
                    known[target.Id.Value] = new ExpectedSources(sight, contact);
                }
            }

            result[side] = known;
        }

        return result;
    }

    /// <summary>
    /// Vue franche : au moins un point visé strictement dans le champ (hors limite), à au moins 1 mm en deçà de la portée et
    /// par une ligne dégagée pour cet oracle. Avec un oracle épaissi de 1 mm, la vue ne tient à aucun cas limite.
    /// </summary>
    public bool SeesFirmly(ObservedUnit observer, ObservedUnit target)
    {
        if (observer.Id == target.Id || !observer.IsConscious || observer.Profile is not { ViewRangeMm: > 1 } profile)
        {
            return false;
        }

        Point3 eye = Eye(observer);
        return AimPoints(target).Any(aim =>
            InField(observer.Orientation, profile.FieldOfViewDegrees, aim.Position.X - eye.X, aim.Position.Y - eye.Y)
            && !OnFieldLimit(observer.Orientation, profile.FieldOfViewDegrees, aim.Position.X - eye.X, aim.Position.Y - eye.Y)
            && InRange(eye, aim.Position, profile.ViewRangeMm - 1)
            && LineIsClear(eye, aim.Position));
    }

    /// <summary>Unités d'autres camps vues par la seule unité <paramref name="observer"/>, triées.</summary>
    public string[] SeenBy(ObservedUnit observer, IEnumerable<ObservedUnit> units) =>
        units.Where(unit => unit.Side != observer.Side && Sees(observer, unit))
            .Select(unit => unit.Id.Value).OrderBy(id => id, StringComparer.Ordinal).ToArray();

    /// <summary>Forme textuelle d'un camp, comparable à <see cref="ObservationKit.Perceived(SideView)"/>.</summary>
    public static string Describe(SortedDictionary<string, ExpectedSources> known) =>
        string.Join(" ", known.Select(entry => entry.Key + "["
            + string.Join(",", new[] { entry.Value.Contact ? "Contact" : null, entry.Value.Sight ? "Sight" : null }.Where(name => name is not null))
            + "]"));

    public string Describe(IReadOnlyList<ObservedUnit> units, Side side) => Describe(Expect(units)[side]);

    // ------------------------------------------------------------------------------------------------
    // Construction des prismes et des jonctions, depuis la seule surface publique de la carte
    // ------------------------------------------------------------------------------------------------

    private static List<OraclePrism> BuildPrisms(TacticalMap map)
    {
        int width = map.CellWidthMm;
        Rational half = Rational.Of(width, 2);
        var prisms = new List<OraclePrism>();
        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                var cell = new GridPosition(column, row);
                Rational x = (long)column * width;
                Rational y = (long)row * width;
                if (map.IsBlocked(cell))
                {
                    prisms.Add(new OraclePrism($"bloc {cell}", x - half, y - half, x + half, y + half, map.BlockHeightMm(cell)));
                }

                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    Rational thickness = Rational.Of(east.ThicknessMm, 2);
                    prisms.Add(new OraclePrism($"mur E {cell}", x + half - thickness, y - half, x + half + thickness, y + half, TacticalMap.FullHeightMm));
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    Rational thickness = Rational.Of(south.ThicknessMm, 2);
                    prisms.Add(new OraclePrism($"mur S {cell}", x - half, y + half - thickness, x + half, y + half + thickness, TacticalMap.FullHeightMm));
                }
            }
        }

        return prisms;
    }

    private static List<OracleJunction> BuildJunctions(List<OraclePrism> prisms)
    {
        var junctions = new List<OracleJunction>();
        for (int i = 0; i < prisms.Count; i++)
        {
            for (int j = i + 1; j < prisms.Count; j++)
            {
                OraclePrism a = prisms[i];
                OraclePrism b = prisms[j];
                Rational minX = Max(a.MinX, b.MinX);
                Rational maxX = Min(a.MaxX, b.MaxX);
                Rational minY = Max(a.MinY, b.MinY);
                Rational maxY = Min(a.MaxY, b.MaxY);
                int width = maxX.CompareTo(minX);
                int depth = maxY.CompareTo(minY);
                if (width < 0 || depth < 0 || (width > 0 && depth > 0))
                {
                    continue; // disjointes, ou intérieurs qui se chevauchent
                }

                junctions.Add(new OracleJunction($"jonction {a.Label} / {b.Label}", minX, minY, maxX, maxY, Math.Min(a.HeightMm, b.HeightMm)));
            }
        }

        return junctions;
    }

    private static Rational Min(Rational a, Rational b) => a.CompareTo(b) <= 0 ? a : b;

    private static Rational Max(Rational a, Rational b) => a.CompareTo(b) >= 0 ? a : b;
}
