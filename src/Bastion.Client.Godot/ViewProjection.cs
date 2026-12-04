using Bastion.Simulation.Movement;
using Godot;

namespace Bastion.Client;

/// <summary>
/// Projection isométrique 2:1 du plateau de bataille (addendum correctif nº 2 du lot 1R). Seul endroit où des
/// coordonnées physiques deviennent des pixels, et inversement. Classe pure : elle ne connaît ni la scène, ni l'écran,
/// ni le moteur, seulement la taille de la carte ; son seul type Godot est <see cref="Vector2"/>.
/// </summary>
/// <remarks>
/// <para>
/// Elle part des coordonnées PHYSIQUES en millimètres : x vers l'est, y vers le sud, z vers le haut ; le centre de la
/// case (c, r) est en ((c + 0,5)·L, (r + 0,5)·L), L étant la largeur de case de la carte. Un étage futur ne sera
/// qu'un z (3 000 mm, registre GE-02).
/// </para>
/// <para>
/// Conventions de Kowlting (<c>src/rendu/plateau.lua</c>) : losange 2:1 de largeur <see cref="CellPixels"/> ; une
/// hauteur égale à la largeur d'une case vaut <see cref="CellPixels"/> pixels (« une hauteur de 1 case vaut
/// LARGEUR_CASE pixels »), soit <see cref="PixelsPerMm"/> pixels par millimètre verticalement. Repère de vue
/// (u, v) : +u descend vers la droite de l'écran, +v vers la gauche ; l'observateur est du côté des grands u + v, en
/// bas. Quatre orientations, séparées d'un quart de tour, comme <c>vue_sous</c> : <see cref="Rotation"/> compte les
/// quarts de tour vers la GAUCHE de l'écran (sens antihoraire). Un quart de tour vers la gauche porte le coin HAUT
/// du plateau au coin GAUCHE, comme dans Kowlting.
/// </para>
/// <para>
/// Le zoom est <see cref="CellPixels"/> ; le panoramique est <see cref="Origin"/>, point de l'écran où se projette le
/// centre du plateau au sol. La rotation se fait autour de ce centre.
/// </para>
/// </remarks>
internal sealed class ViewProjection
{
    /// <summary>Nombre d'orientations de la vue.</summary>
    internal const int Orientations = 4;

    /// <summary>Bornes du zoom : largeur d'une case à l'écran, en pixels.</summary>
    internal const float MinCellPixels = 32f;

    internal const float MaxCellPixels = 480f;

    private readonly float _centerX;
    private readonly float _centerY;

    internal ViewProjection(int columns, int rows, int cellWidthMm)
    {
        Columns = columns;
        Rows = rows;
        CellWidthMm = cellWidthMm;
        _centerX = columns * cellWidthMm / 2f;
        _centerY = rows * cellWidthMm / 2f;
    }

    internal int Columns { get; }

    internal int Rows { get; }

    internal int CellWidthMm { get; }

    /// <summary>Nombre de quarts de tour vers la gauche de l'écran depuis l'orientation initiale : 0 à 3.</summary>
    internal int Rotation { get; private set; }

    /// <summary>Largeur à l'écran du losange d'une case, en pixels : le zoom.</summary>
    internal float CellPixels { get; private set; } = 64f;

    /// <summary>Point de l'écran où se projette le centre du plateau, au sol : le panoramique.</summary>
    internal Vector2 Origin { get; private set; }

    /// <summary>Pixels par millimètre : une hauteur de L millimètres vaut <see cref="CellPixels"/> pixels.</summary>
    internal float PixelsPerMm => CellPixels / CellWidthMm;

    /// <summary>Un quart de tour vers la gauche de l'écran (touche Q de Kowlting, sens antihoraire).</summary>
    internal void RotateLeft() => Rotation = (Rotation + 1) % Orientations;

    /// <summary>Un quart de tour vers la droite de l'écran (touche E de Kowlting, sens horaire).</summary>
    internal void RotateRight() => Rotation = (Rotation + Orientations - 1) % Orientations;

    /// <summary>Point de l'écran d'un point physique, en millimètres.</summary>
    internal Vector2 Project(float xMm, float yMm, float zMm)
    {
        (float u, float v) = ToView(xMm, yMm);
        float k = PixelsPerMm;
        return Origin + new Vector2((u - v) * k / 2f, (u + v) * k / 4f - zMm * k);
    }

    /// <summary>Point de l'écran d'un point physique au sol.</summary>
    internal Vector2 Project(Vector2 groundMm, float zMm = 0f) => Project(groundMm.X, groundMm.Y, zMm);

    /// <summary>
    /// Profondeur d'un point au sol, en millimètres de vue : u + v. Plus elle est grande, plus le point est près de
    /// l'observateur ; l'algorithme du peintre dessine dans l'ordre croissant.
    /// </summary>
    internal float Depth(Vector2 groundMm)
    {
        (float u, float v) = ToView(groundMm.X, groundMm.Y);
        return u + v;
    }

    /// <summary>Point physique au sol (z = 0) sous un point de l'écran : réciproque exacte de <see cref="Project(float, float, float)"/> à z = 0.</summary>
    internal Vector2 GroundAt(Vector2 screen)
    {
        Vector2 d = (screen - Origin) / PixelsPerMm;
        float u = d.X + 2f * d.Y;
        float v = 2f * d.Y - d.X;
        (float x, float y) = Rotation switch
        {
            0 => (u, v),
            1 => (-v, u),
            2 => (-u, -v),
            _ => (v, -u),
        };
        return new Vector2(x + _centerX, y + _centerY);
    }

    /// <summary>Case dont le losange au sol contient un point de l'écran ; elle peut être hors de la carte.</summary>
    internal GridPosition CellAt(Vector2 screen)
    {
        Vector2 ground = GroundAt(screen);
        return new GridPosition(Mathf.FloorToInt(ground.X / CellWidthMm), Mathf.FloorToInt(ground.Y / CellWidthMm));
    }

    /// <summary>Centre physique d'une case, au sol.</summary>
    internal Vector2 CellCenterMm(GridPosition cell) =>
        new((cell.Column + 0.5f) * CellWidthMm, (cell.Row + 0.5f) * CellWidthMm);

    /// <summary>Zoom d'un facteur, borné, en gardant fixe le point du sol situé sous <paramref name="screen"/>.</summary>
    internal void ZoomAt(Vector2 screen, float factor)
    {
        float next = Mathf.Clamp(CellPixels * factor, MinCellPixels, MaxCellPixels);
        Origin = screen - ((screen - Origin) * (next / CellPixels));
        CellPixels = next;
    }

    /// <summary>Déplace la vue d'un vecteur de l'écran.</summary>
    internal void Pan(Vector2 delta) => Origin += delta;

    /// <summary>
    /// Cadrage : le plus grand zoom qui fait tenir le sol du plateau dans la zone donnée, avec, au-dessus, la place
    /// de <paramref name="reserveMm"/> millimètres de hauteur et de <paramref name="labelPixels"/> pixels d'étiquette.
    /// L'empreinte isométrique ne dépend que de la somme colonnes + lignes : elle est la même aux quatre orientations,
    /// comme dans Kowlting, et une rotation ne demande pas de nouveau cadrage.
    /// </summary>
    internal void Fit(Vector2 areaPosition, Vector2 areaSize, float reserveMm, float labelPixels)
    {
        float span = Columns + Rows;
        float reserveCells = reserveMm / CellWidthMm;
        float byWidth = areaSize.X / (span / 2f);
        float byHeight = (areaSize.Y - labelPixels) / ((span / 4f) + reserveCells);
        CellPixels = Mathf.Clamp(Mathf.Min(byWidth, byHeight), MinCellPixels, MaxCellPixels);
        float used = (span * CellPixels / 4f) + (reserveCells * CellPixels) + labelPixels;
        float top = areaPosition.Y + ((areaSize.Y - used) / 2f) + labelPixels + (reserveCells * CellPixels);
        Origin = new Vector2(areaPosition.X + (areaSize.X / 2f), top + (span * CellPixels / 8f));
    }

    /// <summary>Coordonnées de vue (u, v), en millimètres, relatives au centre du plateau.</summary>
    private (float U, float V) ToView(float xMm, float yMm)
    {
        float x = xMm - _centerX;
        float y = yMm - _centerY;
        return Rotation switch
        {
            0 => (x, y),
            1 => (y, -x),
            2 => (-x, -y),
            _ => (-y, x),
        };
    }
}
