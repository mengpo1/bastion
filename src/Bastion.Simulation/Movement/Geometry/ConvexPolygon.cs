namespace Bastion.Simulation.Movement.Geometry;

/// <summary>
/// Polygone convexe fermé, d'intérieur non vide, à sommets dans ℚ(√2)² (hypothèse (E) de D-1′).
/// Les sommets sont copiés à la construction ; l'instance est immuable.
/// </summary>
/// <remarks>
/// Les sommets se suivent dans un sens quelconque, le même sur tout le contour. L'arête i va du sommet i
/// au sommet i + 1 (modulo le nombre de sommets) ; <see cref="EdgeNormals"/>[i] est sa normale extérieure,
/// non normalisée. Les comparaisons de D-4 sont invariantes par un facteur positif : aucune normalisation
/// n'est nécessaire, et aucune racine n'est extraite.
/// </remarks>
internal sealed class ConvexPolygon
{
    /// <summary>Construit le polygone après contrôle de ses préconditions.</summary>
    /// <exception cref="ArgumentNullException">La liste des sommets est nulle.</exception>
    /// <exception cref="ArgumentException">
    /// Moins de trois sommets ; aire nulle, sommets alignés ou répétés ; contour non strictement convexe ou
    /// d'orientation incohérente (par exemple un contour croisé).
    /// </exception>
    internal ConvexPolygon(IReadOnlyList<Vec> vertices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        if (vertices.Count < 3)
        {
            throw new ArgumentException("Un polygone convexe exige au moins trois sommets.", nameof(vertices));
        }

        Vec[] copy = vertices.ToArray();
        int count = copy.Length;

        // Stricte convexité : pour chaque arête, tous les autres sommets sont strictement du même côté de
        // sa droite, et ce côté est le même pour toutes les arêtes. Ce critère exclut l'aire nulle, les
        // sommets alignés ou répétés et les contours croisés.
        int orientation = 0;
        for (int index = 0; index < count; index++)
        {
            Vec start = copy[index];
            int next = (index + 1) % count;
            Vec edge = copy[next] - start;
            for (int other = 0; other < count; other++)
            {
                if (other == index || other == next)
                {
                    continue;
                }

                int side = edge.Cross(copy[other] - start).Sign;
                if (side == 0)
                {
                    throw new ArgumentException(
                        "Polygone dégénéré : aire nulle, sommets alignés ou sommets répétés.", nameof(vertices));
                }

                if (orientation == 0)
                {
                    orientation = side;
                }
                else if (side != orientation)
                {
                    throw new ArgumentException(
                        "Polygone non strictement convexe ou d'orientation incohérente.", nameof(vertices));
                }
            }
        }

        // Normale extérieure de l'arête d : si les autres sommets r vérifient d × (r − début) > 0, la normale
        // (d.Y, −d.X) donne (r − début)·n = −d × (r − début) < 0 ; sinon la normale opposée convient.
        var normals = new Vec[count];
        for (int index = 0; index < count; index++)
        {
            Vec edge = copy[(index + 1) % count] - copy[index];
            normals[index] = orientation > 0 ? new Vec(edge.Y, -edge.X) : new Vec(-edge.Y, edge.X);
        }

        Vertices = Array.AsReadOnly(copy);
        EdgeNormals = Array.AsReadOnly(normals);
    }

    /// <summary>Sommets, dans l'ordre fourni à la construction.</summary>
    internal IReadOnlyList<Vec> Vertices { get; }

    /// <summary>Une normale extérieure non normalisée par arête ; l'arête i va du sommet i au sommet i + 1.</summary>
    internal IReadOnlyList<Vec> EdgeNormals { get; }

    /// <summary>Polygone d'un pavé aligné, sommets dans l'ordre (MinX, MinY), (MaxX, MinY), (MaxX, MaxY), (MinX, MaxY).</summary>
    /// <exception cref="ArgumentException">Le pavé ne vérifie pas MinX &lt; MaxX et MinY &lt; MaxY.</exception>
    internal static ConvexPolygon FromBox(Box box)
    {
        if (box.MinX.CompareTo(box.MaxX) >= 0 || box.MinY.CompareTo(box.MaxY) >= 0)
        {
            throw new ArgumentException("Le pavé doit vérifier MinX < MaxX et MinY < MaxY.", nameof(box));
        }

        return new ConvexPolygon(
        [
            new Vec(box.MinX, box.MinY),
            new Vec(box.MaxX, box.MinY),
            new Vec(box.MaxX, box.MaxY),
            new Vec(box.MinX, box.MaxY),
        ]);
    }

    /// <summary>Copie translatée du polygone ; l'ordre des sommets et les normales sont conservés.</summary>
    internal ConvexPolygon Translated(Vec offset) =>
        new(Vertices.Select(vertex => vertex + offset).ToArray());
}
