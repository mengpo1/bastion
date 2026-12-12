namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Noyau géométrique exact de CT-08 (classes 1 à 4 de D-1′) pour une paire formée d'un mobile K et d'un
/// occupant immobile Q : relation statique (D-4), translation (D-5′), chevauchement d'une rotation (D-2 et
/// méthode des secteurs CE-1) et contacts d'une rotation sans chevauchement (P-CE1).
/// </summary>
/// <remarks>
/// <para>
/// Toutes les quantités appartiennent à ℚ(√2) et toutes les comparaisons passent par <see cref="Surd.Sign"/>
/// ou <see cref="Surd.CompareTo(Surd)"/> : aucune marge numérique, aucune racine extraite (seuls les carrés R_j² des
/// rayons servent).
/// </para>
/// <para>
/// Les fonctions sont pures et déterministes : aucun état, aucun préfiltre de proximité (D-9). Les axes de
/// projection sont les normales réelles des arêtes des deux polygones (D-4, V-1), jamais une liste figée.
/// Le noyau est indépendant du moteur de pas existant.
/// </para>
/// <para>
/// Extension LOT-1T : une rotation se fait autour du pivot de l'emprise (<see cref="Footprint.Pivot"/>), qui peut
/// être décalé du centre le long de la face, strictement à l'intérieur. Chaque coin j décrit alors un arc de rayon
/// propre R_j. D-2, CE-1 et P-CE1 valent coin par coin, chacun avec son R_j² (démonstration :
/// <c>docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md</c>). Avec un décalage nul, tous les R_j² valent
/// R² et les résultats sont ceux d'avant l'extension.
/// </para>
/// </remarks>
internal static class ContactGeometry
{
    /// <summary>
    /// Relation statique de deux polygones convexes (D-4) : séparation stricte sur une normale ⟺ intersection
    /// fermée vide ; sinon séparation large sur une normale ⟺ intérieurs disjoints (contact) ; sinon
    /// chevauchement. Le résultat est symétrique.
    /// </summary>
    /// <exception cref="ArgumentNullException">Un polygone est nul.</exception>
    internal static StaticRelation Classify(ConvexPolygon first, ConvexPolygon second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        bool touching = false;
        foreach (Vec normal in first.EdgeNormals.Concat(second.EdgeNormals))
        {
            (Surd firstMin, Surd firstMax) = Project(first.Vertices, normal);
            (Surd secondMin, Surd secondMax) = Project(second.Vertices, normal);
            int firstBeforeSecond = firstMax.CompareTo(secondMin);
            int secondBeforeFirst = secondMax.CompareTo(firstMin);
            if (firstBeforeSecond < 0 || secondBeforeFirst < 0)
            {
                return StaticRelation.Separated;
            }

            if (firstBeforeSecond == 0 || secondBeforeFirst == 0)
            {
                touching = true;
            }
        }

        return touching ? StaticRelation.Contact : StaticRelation.Overlap;
    }

    /// <summary>
    /// Ensembles temporels de la translation K(t) = <paramref name="moving"/> + t·<paramref name="displacement"/>
    /// face à <paramref name="fixedShape"/> (D-5′ formalisé).
    /// </summary>
    /// <remarks>
    /// Pour chaque normale n des deux polygones : [k⁻, k⁺] et [q⁻, q⁺] sont les projections de K₀ et de Q,
    /// s = v·n. C_n = {t : k⁻ + ts ≤ q⁺ et k⁺ + ts ≥ q⁻} et O_n, le même ensemble aux inégalités strictes.
    /// Si s ≠ 0, C_n = [α_n, β_n] et O_n = ]α_n, β_n[. Si s = 0, C_n et O_n valent ∅ ou ℝ (glissement : C_n = ℝ
    /// et O_n = ∅). Avec α = max α_n et β = min β_n sur les n de pente non nulle (NV-1 : il en existe) :
    /// T_∩ = [α, β] si α ≤ β et si C_n = ℝ pour tout n de pente nulle, sinon ∅ ;
    /// T_o = ]α, β[ si α &lt; β et si O_n = ℝ pour tout n de pente nulle, sinon ∅.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Un polygone est nul.</exception>
    /// <exception cref="ArgumentException">Le déplacement est nul.</exception>
    internal static TranslationContact Translate(ConvexPolygon moving, Vec displacement, ConvexPolygon fixedShape)
    {
        ArgumentNullException.ThrowIfNull(moving);
        ArgumentNullException.ThrowIfNull(fixedShape);
        if (displacement.X.Sign == 0 && displacement.Y.Sign == 0)
        {
            throw new ArgumentException("Le déplacement d'une translation doit être non nul.", nameof(displacement));
        }

        bool hasSlope = false;
        Surd alpha = Surd.Zero;
        Surd beta = Surd.Zero;
        bool closedOnFlatNormals = true;
        bool openOnFlatNormals = true;
        foreach (Vec normal in moving.EdgeNormals.Concat(fixedShape.EdgeNormals))
        {
            (Surd movingMin, Surd movingMax) = Project(moving.Vertices, normal);
            (Surd fixedMin, Surd fixedMax) = Project(fixedShape.Vertices, normal);
            Surd slope = displacement.Dot(normal);
            if (slope.Sign == 0)
            {
                int lowSide = movingMin.CompareTo(fixedMax);
                int highSide = movingMax.CompareTo(fixedMin);
                if (lowSide > 0 || highSide < 0)
                {
                    closedOnFlatNormals = false;
                }

                if (lowSide >= 0 || highSide <= 0)
                {
                    openOnFlatNormals = false;
                }

                continue;
            }

            // k⁺ + ts ≥ q⁻ et k⁻ + ts ≤ q⁺ : les deux bornes valent (q⁻ − k⁺)/s et (q⁺ − k⁻)/s, dans cet ordre
            // si s > 0, dans l'ordre inverse si s < 0.
            Surd entry = (fixedMin - movingMax) / slope;
            Surd exit = (fixedMax - movingMin) / slope;
            (Surd lower, Surd upper) = slope.Sign > 0 ? (entry, exit) : (exit, entry);
            if (hasSlope)
            {
                alpha = Surd.Max(alpha, lower);
                beta = Surd.Min(beta, upper);
            }
            else
            {
                alpha = lower;
                beta = upper;
                hasSlope = true;
            }
        }

        if (!hasSlope)
        {
            // Inaccessible : K₀ a deux normales non colinéaires et v ≠ 0 (NV-1).
            throw new InvalidOperationException("NV-1 : aucune normale de pente non nulle.");
        }

        int order = alpha.CompareTo(beta);
        ExactInterval intersectionOnLine = closedOnFlatNormals && order <= 0
            ? ExactInterval.Closed(alpha, beta)
            : ExactInterval.Empty;
        ExactInterval overlapOnLine = openOnFlatNormals && order < 0
            ? ExactInterval.Open(alpha, beta)
            : ExactInterval.Empty;
        return new TranslationContact(intersectionOnLine, overlapOnLine);
    }

    /// <summary>
    /// Vrai si et seulement s'il existe θ ∈ I avec int K(θ) ∩ int Q ≠ ∅, pour la rotation de
    /// <paramref name="start"/> autour de son pivot jusqu'au cap <paramref name="end"/>, dans le sens
    /// <paramref name="sense"/>.
    /// </summary>
    /// <remarks>
    /// D-2 : pour chaque huitième de tour, la surface balayée est la réunion des deux poses extrêmes et des
    /// quatre secteurs fermés S_j de sommet c (le pivot) et de rayon R_j parcourus par les coins ; l'identité vaut
    /// aussi pour les intérieurs face à un Q convexe d'intérieur non vide. Chaque pose est testée par
    /// <see cref="Classify"/> avec ses propres normales ; chaque secteur par la version ouverte de CE-1.
    /// </remarks>
    /// <exception cref="ArgumentNullException">L'emprise ou le polygone est nul.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Sens autre que horaire ou antihoraire, cap final inconnu, ou amplitude comptée dans le sens donné
    /// supérieure à quatre huitièmes de tour.
    /// </exception>
    /// <exception cref="ArgumentException">Le cap final est égal au cap initial.</exception>
    internal static bool RotationOverlaps(Footprint start, Direction end, RotationSense sense, ConvexPolygon fixedShape)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(fixedShape);
        (int sigma, int eighths) = RotationAmplitude(start.Heading, end, sense);
        return SweepOverlaps(start, sigma, eighths, fixedShape);
    }

    /// <summary>
    /// Contacts de la rotation décrite comme pour <see cref="RotationOverlaps"/>. Si la rotation chevauche,
    /// le résultat porte <c>Overlaps = true</c> et aucun angle (classe 5 de D-1′, limite géométrique). Sinon,
    /// la liste est l'ensemble exact des contacts sur I = σ·[0, θ_f] (P-CE1 et sa réciproque, NV-4) :
    /// les bornes où <see cref="Classify"/> répond « contact », et les angles intérieurs des types (i) et (ii),
    /// sans doublon, triés par cos décroissant (NV-3).
    /// </summary>
    /// <remarks>
    /// P-CE1 (c) : pour un coin j de décalage initial o_j depuis le pivot c, de rayon R_j, et un point candidat w
    /// tel que |w − c|² = R_j², cos θ* = o_j·(w − c)/R_j² et sin θ* = (o_j × (w − c))/R_j², avec
    /// u × v = u_x v_y − u_y v_x. L'angle est intérieur à I si et seulement si sin θ* est du signe de σ et, quand
    /// θ_f &lt; π, cos θ* > cos θ_f. Quand un type (i) et un type (ii) donnent le même angle, seul
    /// <see cref="RotationContactKind.CornerOnVertex"/> est gardé.
    /// </remarks>
    /// <exception cref="ArgumentNullException">L'emprise ou le polygone est nul.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Voir <see cref="RotationOverlaps"/>.</exception>
    /// <exception cref="ArgumentException">Le cap final est égal au cap initial.</exception>
    internal static RotationContactResult RotationContacts(Footprint start, Direction end, RotationSense sense, ConvexPolygon fixedShape)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(fixedShape);
        (int sigma, int eighths) = RotationAmplitude(start.Heading, end, sense);
        if (SweepOverlaps(start, sigma, eighths, fixedShape))
        {
            return new RotationContactResult(true, []);
        }

        (Surd endCos, Surd endSin) = EndAngle(sigma, eighths);
        var angles = new List<RotationContactAngle>();
        if (Classify(start.ToPolygon(), fixedShape) == StaticRelation.Contact)
        {
            angles.Add(new RotationContactAngle(1, 0, RotationContactKind.StartPose, null, null));
        }

        angles.AddRange(InteriorContacts(start, sigma, eighths, endCos, fixedShape));

        if (Classify(Pose(start, end).ToPolygon(), fixedShape) == StaticRelation.Contact)
        {
            angles.Add(new RotationContactAngle(endCos, endSin, RotationContactKind.EndPose, null, null));
        }

        return new RotationContactResult(false, angles);
    }

    /// <summary>Contrôle des préconditions d'une rotation ; rend σ (+1 horaire, −1 antihoraire) et k = θ_f / 45°.</summary>
    private static (int Sigma, int Eighths) RotationAmplitude(Direction startHeading, Direction end, RotationSense sense)
    {
        int sigma = sense switch
        {
            RotationSense.Clockwise => 1,
            RotationSense.CounterClockwise => -1,
            _ => throw new ArgumentOutOfRangeException(nameof(sense), sense, "Le sens doit être horaire ou antihoraire."),
        };
        if (!Enum.IsDefined(end))
        {
            throw new ArgumentOutOfRangeException(nameof(end), end, "Orientation inconnue.");
        }

        if (startHeading == end)
        {
            throw new ArgumentException("Le cap final doit différer du cap initial.", nameof(end));
        }

        int clockwiseEighths = ((int)end - (int)startHeading + 8) % 8;
        int eighths = sigma > 0 ? clockwiseEighths : 8 - clockwiseEighths;
        if (eighths > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(end), end, "L'amplitude, comptée dans le sens donné, doit valoir de un à quatre huitièmes de tour.");
        }

        return (sigma, eighths);
    }

    /// <summary>D-2 : poses extrêmes et secteurs de chaque huitième de tour, en version ouverte.</summary>
    private static bool SweepOverlaps(Footprint start, int sigma, int eighths, ConvexPolygon fixedShape)
    {
        Footprint from = start;
        if (Classify(from.ToPolygon(), fixedShape) == StaticRelation.Overlap)
        {
            return true;
        }

        for (int step = 1; step <= eighths; step++)
        {
            Footprint to = Pose(start, (Direction)(((int)start.Heading + sigma * step + 8) % 8));
            if (Classify(to.ToPolygon(), fixedShape) == StaticRelation.Overlap)
            {
                return true;
            }

            for (int corner = 0; corner < 4; corner++)
            {
                if (SectorOverlaps(
                    start.Pivot, from.PivotCornerOffsets[corner], to.PivotCornerOffsets[corner], start.PivotRadiiSquared[corner], fixedShape))
                {
                    return true;
                }
            }

            from = to;
        }

        return false;
    }

    /// <summary>
    /// CE-1, version ouverte : int S ∩ int Q ≠ ∅ si et seulement si P = W ∩ Q est d'aire non nulle et
    /// dist²(c, P) &lt; R², W étant le coin angulaire fermé de sommet c compris entre les rayons
    /// <paramref name="from"/> et <paramref name="to"/> (angle de 45°). Un P d'aire nulle (vide, point ou
    /// segment) donne faux sans aucun calcul de distance.
    /// </summary>
    private static bool SectorOverlaps(Vec center, Vec from, Vec to, Rational radiusSquared, ConvexPolygon fixedShape)
    {
        if (from.Cross(to).Sign < 0)
        {
            (from, to) = (to, from);
        }

        // En coordonnées relatives à c : W = { p : from × p ≥ 0 et p × to ≥ 0 }, avec from × to > 0.
        // from × p = p·(−from.Y, from.X) et p × to = p·(to.Y, −to.X).
        List<Vec> clipped = fixedShape.Vertices.Select(vertex => vertex - center).ToList();
        clipped = ClipByHalfPlane(clipped, new Vec(-from.Y, from.X));
        clipped = ClipByHalfPlane(clipped, new Vec(to.Y, -to.X));
        if (clipped.Count < 3 || TwiceSignedArea(clipped).Sign == 0)
        {
            return false;
        }

        return DistanceSquaredToOrigin(clipped).CompareTo(radiusSquared) < 0;
    }

    /// <summary>Angles intérieurs des types (i) et (ii) de P-CE1, sans doublon, par cos décroissant.</summary>
    private static List<RotationContactAngle> InteriorContacts(
        Footprint start, int sigma, int eighths, Surd endCos, ConvexPolygon fixedShape)
    {
        Vec center = start.Pivot;
        IReadOnlyList<Vec> vertices = fixedShape.Vertices;
        var found = new List<RotationContactAngle>();

        // Type (i) : sommet q de Q avec |q − c|² = R_j² pour un coin j (le filtre par coin est dans AddCornerCandidates).
        foreach (Vec vertex in vertices)
        {
            AddCornerCandidates(found, start, vertex - center, vertex, RotationContactKind.CornerOnVertex, sigma, eighths, endCos);
        }

        // Type (ii) : pied p de la perpendiculaire abaissée de c sur la droite de l'arête [q₁, q₂],
        // p = q₁ + λ(q₂ − q₁) avec λ = (c − q₁)·(q₂ − q₁)/|q₂ − q₁|², exigé dans l'arête (0 ≤ λ ≤ 1),
        // et dist² = |p − c|² = R_j² pour un coin j.
        for (int index = 0; index < vertices.Count; index++)
        {
            Vec first = vertices[index];
            Vec edge = vertices[(index + 1) % vertices.Count] - first;
            Surd lambda = (center - first).Dot(edge) / edge.Dot(edge);
            if (lambda.Sign < 0 || lambda.CompareTo(1) > 0)
            {
                continue;
            }

            Vec foot = first + edge * lambda;
            AddCornerCandidates(found, start, foot - center, foot, RotationContactKind.CornerOnEdge, sigma, eighths, endCos);
        }

        // NV-3 : sur I, l'ordre de parcours est l'ordre décroissant de cos ; après fusion des doublons,
        // les cos des angles intérieurs sont deux à deux distincts.
        found.Sort((left, right) => right.Cos.CompareTo(left.Cos));
        return found;
    }

    /// <summary>
    /// Pour chaque coin j de rayon R_j égal à |w − c|, angle auquel le coin atteint w = c + <paramref name="relative"/>
    /// (P-CE1 (c)), gardé s'il est intérieur à I (P-CE1, exactitude).
    /// </summary>
    private static void AddCornerCandidates(
        List<RotationContactAngle> found,
        Footprint start,
        Vec relative,
        Vec point,
        RotationContactKind kind,
        int sigma,
        int eighths,
        Surd endCos)
    {
        Surd distanceSquared = relative.Dot(relative);
        for (int corner = 0; corner < 4; corner++)
        {
            Surd radiusSquared = start.PivotRadiiSquared[corner];
            if (distanceSquared.CompareTo(radiusSquared) != 0)
            {
                continue;
            }

            Vec offset = start.PivotCornerOffsets[corner];
            Surd cos = offset.Dot(relative) / radiusSquared;
            Surd sin = offset.Cross(relative) / radiusSquared;
            bool interior = sin.Sign == sigma && (eighths == 4 || cos.CompareTo(endCos) > 0);
            if (interior)
            {
                Merge(found, new RotationContactAngle(cos, sin, kind, corner, point));
            }
        }
    }

    /// <summary>
    /// Ajoute un angle intérieur sans doublon, par comparaison exacte de (cos, sin). Un même angle ne peut
    /// porter qu'un point de contact et qu'un coin (P-CE1 (a), point unique) ; en cas de coïncidence des types
    /// (i) et (ii), <see cref="RotationContactKind.CornerOnVertex"/> est gardé.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Deux contacts distincts au même angle intérieur : contradiction avec P-CE1 (a), jamais attendue.
    /// </exception>
    private static void Merge(List<RotationContactAngle> found, RotationContactAngle candidate)
    {
        for (int index = 0; index < found.Count; index++)
        {
            RotationContactAngle existing = found[index];
            if (existing.Cos.CompareTo(candidate.Cos) != 0 || existing.Sin.CompareTo(candidate.Sin) != 0)
            {
                continue;
            }

            if (existing.Corner != candidate.Corner || !SamePoint(existing.Point, candidate.Point))
            {
                throw new InvalidOperationException(
                    "P-CE1 (a) : deux points de contact distincts au même angle intérieur d'une rotation sans chevauchement.");
            }

            if (candidate.Kind == RotationContactKind.CornerOnVertex)
            {
                found[index] = candidate;
            }

            return;
        }

        found.Add(candidate);
    }

    private static bool SamePoint(Vec? first, Vec? second)
    {
        if (first is not Vec a || second is not Vec b)
        {
            return first is null && second is null;
        }

        return a.X.CompareTo(b.X) == 0 && a.Y.CompareTo(b.Y) == 0;
    }

    /// <summary>(cos θ_f, σ·sin θ_f) pour θ_f = k × 45°, 1 ≤ k ≤ 4.</summary>
    private static (Surd Cos, Surd Sin) EndAngle(int sigma, int eighths)
    {
        Surd h = Surd.HalfRoot2;
        (Surd cos, Surd sin) = eighths switch
        {
            1 => (h, h),
            2 => ((Surd)0, (Surd)1),
            3 => (-h, h),
            4 => ((Surd)(-1), (Surd)0),
            _ => throw new ArgumentOutOfRangeException(nameof(eighths), eighths, "Amplitude hors de un à quatre huitièmes."),
        };
        return (cos, sigma > 0 ? sin : -sin);
    }

    /// <summary>Pose de même pivot et de même décalage au cap <paramref name="heading"/>.</summary>
    private static Footprint Pose(Footprint start, Direction heading) =>
        Footprint.AroundPivot(start.Pivot, start.HalfWidth, start.HalfDepth, heading, start.PivotOffset);

    /// <summary>Projection [min, max] des points sur un axe non normalisé.</summary>
    private static (Surd Min, Surd Max) Project(IReadOnlyList<Vec> points, Vec axis)
    {
        Surd min = points[0].Dot(axis);
        Surd max = min;
        for (int index = 1; index < points.Count; index++)
        {
            Surd value = points[index].Dot(axis);
            min = Surd.Min(min, value);
            max = Surd.Max(max, value);
        }

        return (min, max);
    }

    /// <summary>Partie d'un polygone convexe (éventuellement dégénéré) où p·<paramref name="inward"/> ≥ 0.</summary>
    private static List<Vec> ClipByHalfPlane(List<Vec> polygon, Vec inward)
    {
        var result = new List<Vec>(polygon.Count + 1);
        for (int index = 0; index < polygon.Count; index++)
        {
            Vec current = polygon[index];
            Vec next = polygon[(index + 1) % polygon.Count];
            Surd currentSide = current.Dot(inward);
            Surd nextSide = next.Dot(inward);
            if (currentSide.Sign >= 0)
            {
                result.Add(current);
            }

            if (currentSide.Sign * nextSide.Sign < 0)
            {
                Surd ratio = currentSide / (currentSide - nextSide);
                result.Add(current + (next - current) * ratio);
            }
        }

        return result;
    }

    private static Surd TwiceSignedArea(List<Vec> polygon)
    {
        Surd sum = Surd.Zero;
        for (int index = 0; index < polygon.Count; index++)
        {
            sum += polygon[index].Cross(polygon[(index + 1) % polygon.Count]);
        }

        return sum;
    }

    /// <summary>
    /// Carré de la distance de l'origine à un polygone convexe d'aire non nulle. Précondition contrôlée : un
    /// polygone d'aire nulle (point ou segment) n'a pas d'orientation, et le test d'appartenance de l'origine
    /// n'y aurait aucun sens.
    /// </summary>
    private static Surd DistanceSquaredToOrigin(List<Vec> polygon)
    {
        int orientation = TwiceSignedArea(polygon).Sign;
        if (orientation == 0)
        {
            throw new InvalidOperationException("Distance à un polygone d'aire nulle : cas exclu par construction.");
        }

        bool inside = true;
        Surd best = polygon[0].Dot(polygon[0]);
        for (int index = 0; index < polygon.Count; index++)
        {
            Vec start = polygon[index];
            Vec end = polygon[(index + 1) % polygon.Count];
            Vec edge = end - start;
            // L'origine O est du côté intérieur de l'arête si edge × (O − start) est du signe de l'orientation.
            if (edge.Cross(new Vec(-start.X, -start.Y)).Sign * orientation < 0)
            {
                inside = false;
            }

            best = Surd.Min(best, DistanceSquaredToSegment(start, end));
        }

        return inside ? Surd.Zero : best;
    }

    private static Surd DistanceSquaredToSegment(Vec start, Vec end)
    {
        Vec edge = end - start;
        Surd lengthSquared = edge.Dot(edge);
        if (lengthSquared.Sign == 0)
        {
            return start.Dot(start);
        }

        Surd t = -start.Dot(edge) / lengthSquared;
        if (t.Sign <= 0)
        {
            return start.Dot(start);
        }

        if (t.CompareTo(1) >= 0)
        {
            return end.Dot(end);
        }

        Vec closest = start + edge * t;
        return closest.Dot(closest);
    }
}
