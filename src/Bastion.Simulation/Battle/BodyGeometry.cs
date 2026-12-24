using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Partie du volume réel : prisme droit d'emprise <paramref name="Footprint"/>, entre deux hauteurs.
/// <paramref name="ReachHalfMm"/> majore, en demi-millimètres et sur chaque axe, l'écart de ses points au centre de la case
/// (préfiltres de proximité) : largeur + profondeur + 2 × |décalage le long de la face| + 2 × |décalage latéral|.
/// </summary>
internal sealed record BodyPart(ConvexPolygon Footprint, int BottomMm, int TopMm, long ReachHalfMm);

/// <summary>
/// Géométrie du corps d'une unité, établie depuis sa case, son orientation, sa posture, son état de penché et les données de
/// son volume (<c>MEC-0010</c>, M10-C02 à M10-C04, M10-I03, C1). Seule construction du volume réel, de l'œil, de l'origine du
/// tir, des points visés et des points d'exposition d'une unité immobile : collisions, contact, perception, exposition et
/// données publiées la lisent. Exacte dans ℚ(√2), sans virgule flottante ni tolérance (M10-I02).
/// </summary>
/// <remarks>
/// Neutre, le volume n'a qu'une partie : celui de la posture, ancré sur la case. Penché, il en a deux : le volume de la
/// posture jusqu'au bas de la partie haute, puis la partie haute, centrée sur l'axe vertical du volume et décalée du côté du
/// penché. Les collisions se jugent en plan, sur l'union exacte des emprises (PA-12) : ni boîte englobante, ni enveloppe
/// convexe.
/// </remarks>
internal sealed class BodyGeometry
{
    private readonly GridPosition _cell;
    private readonly Direction _orientation;
    private readonly Posture _posture;
    private readonly UnitBody _body;
    private readonly LeanedUpperBody? _upper;
    private readonly UnitProfile? _profile;
    private readonly Lean _lean;
    private readonly int _cellWidthMm;
    private Footprint? _lowerPose;
    private Footprint? _topPose;
    private BodyPart[]? _parts;

    private BodyGeometry(
        GridPosition cell, Direction orientation, Posture posture, UnitBody body, Lean lean, LeanedUpperBody? upper, UnitProfile? profile, int cellWidthMm)
    {
        if (lean != Lean.None && upper is null)
        {
            throw new InvalidOperationException($"Unité penchée ({lean}) en {cell} sans paramètres de penché dans sa posture ({posture}).");
        }

        _cell = cell;
        _orientation = orientation;
        _posture = posture;
        _body = body;
        _upper = upper;
        _profile = profile;
        _lean = lean;
        _cellWidthMm = cellWidthMm;
    }

    /// <summary>Case de référence de l'unité.</summary>
    internal GridPosition Cell => _cell;

    /// <summary>Emprise du volume de la posture, inchangée par le penché.</summary>
    private Footprint LowerPose => _lowerPose ??= UnitFootprints.Pose(_cell, _orientation, _body, _cellWidthMm);

    /// <summary>Emprise du dessus : celle de la partie haute en penché, celle du volume de la posture au neutre.</summary>
    private Footprint TopPose => _topPose ??= _upper is LeanedUpperBody upper
        ? new Footprint(
            LowerPose.Center + UnitFootprints.Offset(_orientation, 0, upper.LateralOffsetMm),
            Rational.Of(upper.WidthMm, 2),
            Rational.Of(upper.DepthMm, 2),
            _orientation)
        : LowerPose;

    /// <summary>Parties du volume réel : une au neutre ; penché, la basse puis la haute.</summary>
    internal IReadOnlyList<BodyPart> Parts => _parts ??= _upper is LeanedUpperBody upper
        ?
        [
            new BodyPart(LowerPose.ToPolygon(), 0, upper.BottomMm, LowerReachHalfMm),
            new BodyPart(TopPose.ToPolygon(), upper.BottomMm, _body.HeightMm, UpperReachHalfMm),
        ]
        : [new BodyPart(LowerPose.ToPolygon(), 0, _body.HeightMm, LowerReachHalfMm)];

    /// <summary>Emprises des parties ; l'emprise de l'unité est leur union.</summary>
    internal IReadOnlyList<ConvexPolygon> Footprints => Parts.Select(part => part.Footprint).ToArray();

    /// <summary>Plus grande des portées des parties (<see cref="BodyPart.ReachHalfMm"/>).</summary>
    internal long ReachHalfMm => Math.Max(LowerReachHalfMm, UpperReachHalfMm);

    private long LowerReachHalfMm => (long)_body.WidthMm + _body.DepthMm + (2L * Math.Abs((long)_body.ForwardOffsetMm));

    private long UpperReachHalfMm => _upper is LeanedUpperBody upper
        ? (long)upper.WidthMm + upper.DepthMm + (2L * (Math.Abs((long)_body.ForwardOffsetMm) + Math.Abs((long)upper.LateralOffsetMm)))
        : 0;

    /// <summary>Géométrie d'une unité de la bataille, dans son état réel ou tel qu'un camp le connaît (<see cref="BattleState.AsKnownTo"/>).</summary>
    internal static BodyGeometry Of(BattleUnit unit, int cellWidthMm) =>
        new(unit.Position, unit.Orientation, unit.Posture, unit.Body, unit.Lean, UpperOf(unit), unit.Profile, cellWidthMm);

    /// <summary>Géométrie d'une unité telle que la vue d'un camp la décrit ; sans profil publié, elle n'a ni œil ni origine du tir.</summary>
    internal static BodyGeometry Of(KnownUnit unit, int cellWidthMm) =>
        new(
            unit.Position,
            unit.Orientation,
            unit.Posture,
            new UnitBody(unit.WidthMm, unit.DepthMm, unit.HeightMm, unit.ForwardOffsetMm),
            unit.Lean,
            unit.UpperBody,
            unit.Profile,
            cellWidthMm);

    /// <summary>
    /// Partie haute de l'unité penchée, décalage signé selon le côté, ou <c>null</c> au neutre ou sans paramètres de penché
    /// (données que <see cref="BattleRules.Create"/> refuse pour une unité penchée).
    /// </summary>
    internal static LeanedUpperBody? UpperOf(BattleUnit unit) =>
        unit.Lean != Lean.None && unit.Profile?.ShapeOf(unit.Posture).Lean is LeanShape lean
            ? new LeanedUpperBody(lean.UpperWidthMm, lean.UpperDepthMm, lean.UpperBottomMm, Sign(unit.Lean) * lean.UpperLateralMm)
            : null;

    /// <summary>Signe du décalage latéral : droite positive, gauche négative, neutre nul.</summary>
    private static int Sign(Lean lean) => lean switch
    {
        Lean.None => 0,
        Lean.Left => -1,
        Lean.Right => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(lean), lean, "État de penché inconnu."),
    };

    /// <summary>
    /// Œil (M7-C02, M10-C03) : centre du volume, décalé de l'œil de la posture dans le cadre de l'orientation et, penché, de
    /// l'amplitude du profil du côté du penché ; hauteur de l'œil de la posture, penché ou non.
    /// </summary>
    /// <exception cref="InvalidOperationException">L'unité n'a pas de profil : elle n'a pas d'yeux.</exception>
    internal Point3 Eye
    {
        get
        {
            PostureShape shape = Shape;
            return At(shape.EyeForwardMm, shape.EyeLateralMm, shape.Lean?.EyeLateralMm ?? 0, shape.EyeHeightMm);
        }
    }

    /// <summary>Origine du tir (PA-3) : point distinct de l'œil dans le profil, de même valeur, penché ou non.</summary>
    /// <exception cref="InvalidOperationException">L'unité n'a pas de profil.</exception>
    internal Point3 ShotOrigin
    {
        get
        {
            PostureShape shape = Shape;
            return At(shape.ShotOriginForwardMm, shape.ShotOriginLateralMm, shape.Lean?.ShotOriginLateralMm ?? 0, shape.ShotOriginHeightMm);
        }
    }

    /// <summary>
    /// Portée de l'œil autour du centre de la case, en demi-millimètres et sur chaque axe : 2 × (|avant| + |latéral|), décalage
    /// d'ancrage et amplitude du penché compris.
    /// </summary>
    internal long EyeReachHalfMm
    {
        get
        {
            PostureShape shape = Shape;
            long lateral = shape.EyeLateralMm + ((long)Sign(_lean) * (shape.Lean?.EyeLateralMm ?? 0));
            return 2 * (Math.Abs((long)_body.ForwardOffsetMm + shape.EyeForwardMm) + Math.Abs(lateral));
        }
    }

    private PostureShape Shape =>
        _profile?.ShapeOf(_posture) ?? throw new InvalidOperationException($"L'unité en {_cell} n'a pas de profil : elle n'a pas d'yeux.");

    private Point3 At(int forwardMm, int lateralMm, int amplitudeMm, int heightMm)
    {
        Vec at = UnitFootprints.Center(_cell, _cellWidthMm)
            + UnitFootprints.Offset(_orientation, _body.ForwardOffsetMm + forwardMm, lateralMm + (Sign(_lean) * amplitudeMm));
        return new Point3(at.X, at.Y, heightMm);
    }

    /// <summary>
    /// Six points visés (M7-C02, M10-C04) : centre du dessus, centre à mi-hauteur, puis les quatre coins du dessus. Penché, le
    /// dessus est celui de la partie haute ; le centre à mi-hauteur reste celui du volume de la posture.
    /// </summary>
    internal Point3[] AimPoints()
    {
        Rational top = _body.HeightMm;
        var points = new Point3[6];
        points[0] = new Point3(TopPose.Center.X, TopPose.Center.Y, top);
        points[1] = new Point3(LowerPose.Center.X, LowerPose.Center.Y, Rational.Of(_body.HeightMm, 2));
        for (int corner = 0; corner < 4; corner++)
        {
            Vec at = TopPose.Center + TopPose.CornerOffsets[corner];
            points[2 + corner] = new Point3(at.X, at.Y, top);
        }

        return points;
    }

    /// <summary>
    /// Dix-huit points d'exposition (M8-C04, M10-C04 ; grille décrite par <see cref="Exposure"/>). Penché, les points dont la
    /// hauteur est au moins celle du bas de la partie haute sont au milieu des trois bandes égales de sa largeur, dans son
    /// plan médian ; les autres sont inchangés. Ordre : tranche après tranche, depuis le bas (debout, à genou) ou l'arrière
    /// (couché) ; dans chaque tranche, de gauche à droite.
    /// </summary>
    /// <param name="proneEyeHeightMm">Hauteur du plan des points d'un couché.</param>
    internal Point3[] ExposurePoints(int proneEyeHeightMm)
    {
        (Vec forward, Vec right) = Footprint.Frame(_orientation);
        var points = new Point3[HitChance.ExposurePoints];
        int index = 0;
        for (int slice = 0; slice < 6; slice++)
        {
            Rational height = _posture == Posture.Prone ? proneEyeHeightMm : Rational.Of(((2L * slice) + 1) * _body.HeightMm, 12);
            bool leaned = _upper is LeanedUpperBody upper && height.CompareTo(upper.BottomMm) >= 0;
            Vec middle = leaned ? TopPose.Center : LowerPose.Center;
            if (_posture == Posture.Prone)
            {
                // Le long de la face, de l'arrière vers l'avant : milieu de la tranche i à (2i − 5) / 12 de la longueur
                // depuis le centre du volume.
                middle += forward * (Surd)Rational.Of(((2L * slice) - 5) * _body.DepthMm, 12);
            }

            long width = leaned ? _upper!.WidthMm : _body.WidthMm;
            for (int band = -1; band <= 1; band++)
            {
                Vec at = middle + (right * (Surd)Rational.Of(band * width, 3));
                points[index++] = new Point3(at.X, at.Y, height);
            }
        }

        return points;
    }

    /// <summary>Les intérieurs des deux emprises se chevauchent-ils ? Le contact est admis (A-5).</summary>
    internal bool Overlaps(BodyGeometry other) =>
        Parts.Any(part => other.Parts.Any(facing => UnitFootprints.Overlap(part.Footprint, facing.Footprint)));

    /// <summary>Les emprises fermées se rencontrent-elles, par contact ou par chevauchement (M6-C14, M7-C07) ?</summary>
    internal bool Meets(BodyGeometry other) =>
        Parts.Any(part => other.Parts.Any(facing => UnitFootprints.Meet(part.Footprint, facing.Footprint)));

    /// <summary>
    /// La partie haute penchée est-elle libre de tout obstacle fixe (murs, cases infranchissables, bords de la carte), en plan ?
    /// Vrai au neutre. Contrôle de MEC-0003 (<see cref="StepGeometry"/>) appliqué à cette partie ; le volume de la posture
    /// garde le sien.
    /// </summary>
    internal bool UpperRestIsFree(TacticalMap map) =>
        _upper is not LeanedUpperBody upper
        || new StepGeometry(map, new UnitBody(upper.WidthMm, upper.DepthMm, _body.HeightMm - upper.BottomMm))
            .RestIsFree(_cell, _orientation, _body.ForwardOffsetMm, upper.LateralOffsetMm);
}
