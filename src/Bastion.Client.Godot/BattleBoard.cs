using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Ce que le plateau montre à une image : vue du Joueur (sa carte), unités dessinées, zone, trace, sélection, survol,
/// débogage, zone utile et, pendant la relecture d'un ordre (R2), portions marquées au sol. Hors relecture, les unités
/// dessinées sont celles de la vue du Joueur ; pendant la relecture, celles de la vue du Joueur après le pas rejoué,
/// plus les unités rencontrées pendant ce pas (<see cref="BattleScene.DisplayedUnits"/>). <paramref name="Targeting"/> est
/// le mode de ciblage effectif, qui a désigné <paramref name="Hovered"/> ; <paramref name="TargetingNote"/>, sa mention sur
/// le plateau (« Ciblage : terrain »), ou une chaîne vide en mode normal. <paramref name="Note"/> est la
/// mention discrète du scénario, en haut à droite du plateau (scénario technique de la touche 9), ou une chaîne vide.
/// <paramref name="TrueHeights"/> : les obstacles fixes sont dessinés à leur hauteur réelle (MEC-0007, touche 0) ; sinon
/// à la hauteur de présentation validée des touches 5 à 9. <paramref name="Spotted"/> : unités que la dernière action a
/// fait repérer par la vue (MEC-0007), marquées d'un repère tant qu'elles sont dessinées ; vide par défaut.
/// </summary>
internal sealed record BoardFrame(
    SideView View,
    IReadOnlyList<KnownUnit> Units,
    ReachableZone? Zone,
    IReadOnlyList<GridPosition> Trace,
    UnitId? Selected,
    GridPosition? Hovered,
    bool Debug,
    Vector2 AreaPosition,
    Vector2 AreaSize,
    IReadOnlyList<PortionMark> Portions,
    string Note,
    TargetingMode Targeting,
    string TargetingNote,
    bool TrueHeights = false,
    IReadOnlyCollection<UnitId>? Spotted = null);

/// <summary>
/// Mode de ciblage du pointeur (lot 1S, accessibilité des cases masquées) : comment un point de l'écran désigne une case,
/// au survol comme au clic. Il désigne une case et n'en suppose rien : ce que la case reçoit (sélection, ordre de marche,
/// refus) reste décidé par la scène et le moteur, case par case, dans les deux modes. Il pourra servir à d'autres
/// ciblages (grenades, interactions avec l'environnement), qui n'existent pas encore.
/// </summary>
internal enum TargetingMode
{
    /// <summary>Par défaut : règle à trois niveaux de la décision M2 (silhouettes des unités dessinées, puis le sol).</summary>
    Normal,

    /// <summary>Priorité au terrain : la case du sol sous le point (z = 0), aucune silhouette n'étant prise en compte.</summary>
    Terrain,
}

/// <summary>
/// Portion d'un pas marquée au sol pendant la relecture d'un ordre (R2) : celle d'une rencontre ou d'une révélation par
/// blocage, du centre de <paramref name="From"/> à celui de <paramref name="To"/>. Une rotation se fait sur place :
/// <paramref name="From"/> et <paramref name="To"/> sont alors la case de départ du pas. Une branche de pas diagonal va
/// de la case de départ à la case du passage retenu (première branche), ou de celle-ci à la case d'arrivée (seconde).
/// </summary>
internal readonly record struct PortionMark(StepPortion Portion, GridPosition From, GridPosition To);

/// <summary>
/// Plateau isométrique de la scène de bataille (addendum correctif nº 2 du lot 1R) : volumes, ordre du peintre, choix
/// de la case visée par un clic et dessin. Il dessine ce que la vue du Joueur et les résultats du moteur contiennent,
/// et ne décide d'aucune règle : la zone, le chemin, les coûts et les refus viennent de <c>BattleRules</c>. Les
/// volumes sont tirés des millimètres du moteur (emprise orientée, hauteur, épaisseur des murs) et passent tous par
/// <see cref="ViewProjection"/>.
/// </summary>
/// <remarks>
/// Langage visuel de Kowlting (<c>src/rendu/plateau.lua</c>), valeurs reprises par leur nom : sol, zone, murs, ombrage
/// des faces, tête, boîtes filaires de la sélection et du survol, atténuation des volumes gênants. Tri de profondeur : le
/// sol de toutes les cases d'abord, puis tous les volumes, triés par la profondeur projetée de leur centre au sol, de
/// l'arrière vers l'avant. Ce tri par centre est exact pour des volumes contenus dans leur case ; pour une grande
/// emprise (H1, H2, H3 de la bataille principale) ou un mur long d'une case, il peut se tromper quand deux volumes
/// voisins se recouvrent à l'écran : limite acceptée par le cadrage. Curseur tactique (correctif ergonomique du lot 1S) :
/// la case ciblée reçoit un voile et un contour cerné d'encre sur son losange au sol, une boîte filaire qui entoure
/// l'unité visée, et ses coordonnées dans un cartouche ; la sélection garde sa seule boîte jaune pur et l'identifiant de
/// l'unité sélectionnée s'écrit dans ce jaune. Rien de cela ne dépend d'une unité cachée. Le survol garde une tolérance
/// de quelques pixels (<see cref="StablePickAt"/>), au-dessus du sol nu seulement : sur une silhouette, la cible est
/// exactement celle de la règle à trois niveaux. Mode de ciblage du terrain (<see cref="TargetingMode.Terrain"/>,
/// accessibilité des cases masquées, lot 1S) : aucune silhouette ne compte, la case est celle du sol sous le pointeur,
/// avec la même tolérance partout ; toute unité dessinée devant la case ciblée qui la masque (centre, milieux des
/// demi-diagonales ou sommets du losange), soldats du Joueur compris, est peinte atténuée, et le mode est mentionné en
/// haut à droite du plateau.
/// </remarks>
internal sealed class BattleBoard
{
    // Palette de Kowlting (src/rendu/plateau.lua), reprise par le nom de chaque valeur. Le Neutre, absent de Kowlting,
    // garde le bleu azur du lot 1R ; le chemin exécuté garde le rose du chemin adverse de Kowlting.
    internal static readonly Color BackgroundColor = new(0.02f, 0.02f, 0.03f);
    internal static readonly Color FloorColor = new(0.25f, 0.28f, 0.32f); // COULEUR_CASE
    internal static readonly Color GridLineColor = new(0.10f, 0.10f, 0.12f); // COULEUR_TRAIT
    internal static readonly Color ReachableColor = new(0.30f, 0.55f, 0.35f); // COULEUR_ZONE
    internal static readonly Color ObstacleColor = new(0.55f, 0.20f, 0.18f); // COULEUR_MUR
    internal static readonly Color ObstacleOutlineColor = new(0.12f, 0.05f, 0.05f); // COULEUR_MUR_CONTOUR
    internal static readonly Color TraceColor = new(0.92f, 0.62f, 0.72f); // COULEUR_CHEMIN_ENNEMI
    internal static readonly Color TraceLineColor = new(0.55f, 0.18f, 0.35f);
    internal static readonly Color PlayerColor = new(0.85f, 0.75f, 0.20f); // COULEUR_PION
    internal static readonly Color HostileColor = new(0.86f, 0.18f, 0.42f); // COULEUR_ADVERSAIRE
    internal static readonly Color NeutralColor = new(0.30f, 0.62f, 0.95f);
    internal static readonly Color PlayerBodyColor = new(0.50f, 0.50f, 0.53f); // COULEUR_CORPS_PERSONNAGE
    internal static readonly Color HostileBodyColor = new(0.12f, 0.36f, 0.40f); // COULEUR_CORPS
    internal static readonly Color NeutralBodyColor = new(0.14f, 0.24f, 0.42f);
    internal static readonly Color HeadColor = new(0.95f, 0.88f, 0.72f); // COULEUR_TETE
    internal static readonly Color SelectionColor = new(1f, 1f, 0f); // COULEUR_MARQUEUR_DE_SELECTION
    internal static readonly Color HoverColor = new(0.95f, 0.95f, 0.35f); // COULEUR_CURSEUR
    internal static readonly Color InkColor = new(0.03f, 0.03f, 0.04f);
    internal static readonly Color TextColor = new(1f, 1f, 1f);

    /// <summary>Marque au sol d'une portion de pas pendant la relecture : blanc cerné d'encre, distinct de la trace rose.</summary>
    internal static readonly Color PortionColor = new(1f, 1f, 1f);

    /// <summary>
    /// Obstacle bas (MEC-0007 : case infranchissable moins haute que <see cref="TacticalMap.FullHeightMm"/>, caisse ou
    /// muret) : la brique de COULEUR_MUR éclaircie, même famille que les obstacles pleins, plus claire parce que plus
    /// basse ; son contour reste celui des murs. Valeur de présentation, à juger à l'écran.
    /// </summary>
    internal static readonly Color LowObstacleColor = new(0.74f, 0.47f, 0.38f);

    /// <summary>
    /// Champ de vision de l'unité sélectionnée, au sol : l'ambre de COULEUR_VISEE de Kowlting, teinte de son contour de
    /// zone de portée (COULEUR_CONTOUR_ZONE_DE_PORTEE, opacité 0,70, trait de 2 px) ; voile très léger dedans.
    /// </summary>
    internal static readonly Color FieldOfViewLineColor = new(0.70f, 0.45f, 0.15f, 0.70f);

    internal static readonly Color FieldOfViewFillColor = new(0.70f, 0.45f, 0.15f, 0.10f);

    private static readonly Color PlayerOutline = new(0.22f, 0.19f, 0.05f); // COULEUR_PION_CONTOUR
    private static readonly Color HostileOutline = new(0.30f, 0.04f, 0.14f); // COULEUR_ADVERSAIRE_CONTOUR
    private static readonly Color NeutralOutline = new(0.05f, 0.14f, 0.28f);
    private static readonly Color PlayerBodyOutline = new(0.22f, 0.22f, 0.24f); // COULEUR_CORPS_PERSONNAGE_CONTOUR
    private static readonly Color HostileBodyOutline = new(0.03f, 0.12f, 0.14f); // COULEUR_CORPS_CONTOUR
    private static readonly Color NeutralBodyOutline = new(0.04f, 0.08f, 0.16f);
    private static readonly Color CompassColor = new(0.70f, 0.72f, 0.76f);

    // Ombrage des faces (K_DESSUS, K_FACE_X, K_FACE_Y) et atténuation des arêtes hautes des boîtes (K_ARETE_HAUTE).
    private const float TopShade = 1.00f;
    private const float LighterFaceShade = 0.74f;
    private const float DarkerFaceShade = 0.52f;
    private const float UpperEdgeShade = 0.55f;

    // Hauteurs, en cases : HAUTEUR_MUR, HAUTEUR_CURSEUR, HAUTEUR_CORPS.
    private const float WallHeightCells = 0.95f;
    private const float CursorHeightCells = 1.00f;
    private const float CorpseHeightCells = 0.08f;

    // Murs gênants, politique TRANSPARENT : ALPHA_MUR_ATTENUE et ALPHA_TRAIT_MUR_ATTENUE.
    private const float MaskingFaceAlpha = 0.32f;
    private const float MaskingLineAlpha = 0.55f;

    // Silhouette : jambes jusqu'à 0,42 de la hauteur (PROPORTION_HAUT_JAMBES), plus étroites que le torse ; tête de
    // 180 mm de rayon, environ 0,10 de la hauteur d'un soldat debout (PROPORTION_RAYON_TETE). Calibration à l'œil.
    private const float LegsTopShare = 0.42f;
    private const float LegsFootprintShare = 0.62f;
    private const float HeadRadiusMm = 180f;
    private const float HeadScreenShare = 0.85f;
    private const float ProneBodyShare = 0.62f;

    // Marge de la boîte de sélection autour de l'emprise, et sa hauteur relative à celle de l'unité.
    private const float SelectionMarginMm = 90f;
    private const float SelectionHeightShare = 1.06f;

    // Curseur tactique (correctif ergonomique du lot 1S) : la case ciblée porte un VOILE sur son losange au sol, comme la
    // case visée de Kowlting (DEC-LANCER : « un VOILE sur le losange du sol »), dans la teinte du curseur, et un contour
    // de ce losange cerné d'encre, lisible sur le sol, la zone verte et la trace rose ; la sélection, état retenu, garde
    // sa seule boîte jaune pur autour de l'unité, sans voile. Valeurs de présentation, à juger à l'écran.
    private const float CursorVeilAlpha = 0.42f;
    private const float CursorOutlineWidth = 3f;
    private const float CursorInkWidth = 7f;

    /// <summary>
    /// Tolérance du survol, en pixels de la toile (correctif ergonomique du lot 1S) : au-dessus du sol nu, la case survolée
    /// est gardée tant que la règle la donne encore à cette distance du pointeur (<see cref="StablePickAt"/>). Trois pixels : au-delà de
    /// l'hésitation ordinaire d'une main (un ou deux pixels), en deçà du quart du plus petit losange (32 × 16 px).
    /// </summary>
    internal const float RetentionPixels = 3f;

    /// <summary>Points essayés autour du pointeur pour la tolérance : huit directions, à <see cref="RetentionPixels"/> pixels.</summary>
    private static readonly Vector2[] RetentionOffsets =
        Enumerable.Range(0, 8).Select(index => Vector2.FromAngle(index * Mathf.Tau / 8f) * RetentionPixels).ToArray();

    internal const int LabelFontSize = 16;
    internal const int DetailFontSize = 15;
    internal const int CursorTagFontSize = 15;
    internal const int NoteFontSize = 14;
    internal const int TargetingNoteFontSize = 16;

    private enum Rank
    {
        Obstacle,
        Wall,
        Corpse,
        Unit,
        Selection,
        Hover,
    }

    internal BattleBoard(ViewProjection projection) => Projection = projection;

    internal ViewProjection Projection { get; }

    /// <summary>
    /// Unités réellement peintes par le dernier <see cref="Draw"/>, dans l'ordre du peintre ; vide avant le premier
    /// dessin. Le contrôle fumée y vérifie que le plateau ne peint que la vue du Joueur.
    /// </summary>
    internal IReadOnlyList<KnownUnit> LastPainted { get; private set; } = [];

    /// <summary>
    /// Texte de l'étiquette détaillée peinte par le dernier <see cref="Draw"/>, ses lignes jointes, ou chaîne vide sans
    /// étiquette. Le contrôle fumée y vérifie que le survol ne nomme aucune unité cachée.
    /// </summary>
    internal string LastDetail { get; private set; } = string.Empty;

    /// <summary>
    /// Coordonnées de la case ciblée peintes par le dernier <see cref="Draw"/> sous son losange, par exemple « (4,1) », ou
    /// chaîne vide sans case ciblée.
    /// </summary>
    internal string LastCursorText { get; private set; } = string.Empty;

    /// <summary>Hauteur de la boîte filaire du curseur peinte par le dernier <see cref="Draw"/>, en millimètres ; 0 sans case ciblée.</summary>
    internal float LastCursorHeightMm { get; private set; }

    /// <summary>Couleur de la boîte filaire du curseur peinte par le dernier <see cref="Draw"/>, ou <c>null</c> sans boîte.</summary>
    internal Color? LastCursorBoxColor { get; private set; }

    /// <summary>
    /// Marques du curseur au sol peintes par le dernier <see cref="Draw"/>, dans l'ordre : polygone, couleur et largeur du
    /// trait (0 pour le voile, rempli). Relevées par la routine même qui les peint (<see cref="CursorMark"/>) ; vide sans
    /// case ciblée.
    /// </summary>
    internal IReadOnlyList<(Vector2[] Polygon, Color Color, float Width)> LastCursorMarks => _cursorMarks;

    /// <summary>Couleur de l'identifiant de chaque unité, peint par le dernier <see cref="Draw"/>.</summary>
    internal IReadOnlyDictionary<UnitId, Color> LastLabelColors => _labelColors;

    /// <summary>Mention du scénario peinte par le dernier <see cref="Draw"/>, ou chaîne vide.</summary>
    internal string LastNote { get; private set; } = string.Empty;

    /// <summary>Mention du mode de ciblage peinte par le dernier <see cref="Draw"/>, ou chaîne vide (mode normal).</summary>
    internal string LastTargetingNote { get; private set; } = string.Empty;

    /// <summary>
    /// Opacités de peinture de chaque unité au dernier <see cref="Draw"/> (faces, traits) : 1 et 1 pour une unité opaque,
    /// celles des volumes gênants pour une unité atténuée. Relevées par la routine même qui peint l'unité.
    /// </summary>
    internal IReadOnlyDictionary<UnitId, (float Face, float Line)> LastUnitAlphas => _unitAlphas;

    /// <summary>Unité entourée de la boîte de sélection jaune pur au dernier <see cref="Draw"/>, ou <c>null</c>.</summary>
    internal UnitId? LastSelectionBoxed { get; private set; }

    /// <summary>Couleur de la boîte de sélection peinte par le dernier <see cref="Draw"/>, ou <c>null</c> sans sélection.</summary>
    internal Color? LastSelectionBoxColor { get; private set; }

    /// <summary>
    /// Obstacles fixes peints par le dernier <see cref="Draw"/> : case, arête (E ou S pour un mur, <c>null</c> pour une
    /// case infranchissable), hauteur dessinée en millimètres et couleur des faces. Relevés par la routine même qui les
    /// peint.
    /// </summary>
    internal IReadOnlyList<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> LastObstacles => _obstacles;

    /// <summary>
    /// Forme de chaque unité peinte par le dernier <see cref="Draw"/>, mesurée sur l'emprise qui la peint (millimètres) :
    /// largeur, profondeur, hauteur du sommet et direction de la face au sol (x vers l'est, y vers le sud, vecteur unité).
    /// </summary>
    internal IReadOnlyDictionary<UnitId, (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)> LastUnitShapes => _unitShapes;

    /// <summary>
    /// Emprise au sol de chaque unité peinte par le dernier <see cref="Draw"/>, en millimètres (x vers l'est, y vers le
    /// sud) : les quatre sommets mêmes qui la peignent, relevés avec sa forme (<see cref="LastUnitShapes"/>).
    /// </summary>
    internal IReadOnlyDictionary<UnitId, Vector2[]> LastUnitFootprints => _unitFootprints;

    /// <summary>
    /// Emprise au sol de la boîte de sélection peinte par le dernier <see cref="Draw"/>, en millimètres : les quatre sommets
    /// mêmes qui la peignent ; <c>null</c> sans sélection.
    /// </summary>
    internal Vector2[]? LastSelectionFootprint { get; private set; }

    /// <summary>
    /// Sommet du secteur du champ de vision peint par le dernier <see cref="Draw"/>, au sol, en millimètres : le point d'où
    /// partent ses bords ; <c>null</c> s'il n'est pas peint.
    /// </summary>
    internal Vector2? LastFieldOfViewApexMm { get; private set; }

    /// <summary>
    /// Champ de vision peint au sol par le dernier <see cref="Draw"/>, mesuré sur les points mêmes de son arc : unité,
    /// axe (du centre de l'unité vers le milieu de l'arc, vecteur unité au sol, x vers l'est, y vers le sud), ouverture
    /// en degrés, rayon en millimètres et nombre de morceaux du secteur découpé aux bords de la carte ; <c>null</c> s'il
    /// n'est pas peint.
    /// </summary>
    internal (UnitId Unit, Vector2 Axis, float SpanDegrees, float RadiusMm, int Pieces)? LastFieldOfView { get; private set; }

    /// <summary>Unités marquées du repère de découverte par le dernier <see cref="Draw"/>.</summary>
    internal IReadOnlyCollection<UnitId> LastSpotted => _spotted;

    private readonly List<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> _obstacles = [];

    private readonly List<UnitId> _spotted = [];

    private readonly List<(Vector2[] Polygon, Color Color, float Width)> _cursorMarks = [];

    private readonly Dictionary<UnitId, Color> _labelColors = [];

    private readonly Dictionary<UnitId, (float Face, float Line)> _unitAlphas = [];

    private readonly Dictionary<UnitId, (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)> _unitShapes = [];

    private readonly Dictionary<UnitId, Vector2[]> _unitFootprints = [];

    /// <summary>Hauteur des cases infranchissables et des murs, en millimètres (0,95 case, HAUTEUR_MUR).</summary>
    internal float WallHeightMm => WallHeightCells * Projection.CellWidthMm;

    /// <summary>
    /// Hauteur dessinée d'un obstacle fixe, en millimètres. Hauteurs réelles (<paramref name="trueHeights"/>,
    /// MEC-0007) : celle que la carte donne à une case infranchissable (<see cref="TacticalMap.BlockHeightMm"/>), la
    /// hauteur pleine (<see cref="TacticalMap.FullHeightMm"/>) pour un mur. Sinon, la hauteur de présentation validée
    /// des touches 5 à 9 (<see cref="WallHeightMm"/>), pour les deux.
    /// </summary>
    internal float ObstacleHeightMm(TacticalMap map, GridPosition cell, Direction? edge, bool trueHeights) =>
        !trueHeights ? WallHeightMm
        : edge is null ? map.BlockHeightMm(cell)
        : TacticalMap.FullHeightMm;

    /// <summary>Hauteur du plus haut obstacle dessiné, en millimètres : la marge du haut du cadrage.</summary>
    internal float TallestObstacleMm(TacticalMap map, bool trueHeights) =>
        StaticVolumes(map).Select(volume => ObstacleHeightMm(map, volume.Cell, volume.Edge, trueHeights)).DefaultIfEmpty(WallHeightMm).Max();

    /// <summary>Obstacle bas : case infranchissable moins haute que la hauteur pleine, dessinée à sa hauteur réelle.</summary>
    private static bool IsLowObstacle(TacticalMap map, GridPosition cell, Direction? edge, bool trueHeights) =>
        trueHeights && edge is null && map.BlockHeightMm(cell) < TacticalMap.FullHeightMm;

    /// <summary>Hauteur de la dalle d'un corps, en millimètres (0,08 case, HAUTEUR_CORPS).</summary>
    internal float CorpseHeightMm => CorpseHeightCells * Projection.CellWidthMm;

    /// <summary>Centre d'une case au sol, à l'écran, selon la vue courante.</summary>
    internal Vector2 ScreenPointOf(GridPosition cell) => Projection.Project(Projection.CellCenterMm(cell));

    /// <summary>
    /// Case visée par un point de l'écran, au clic comme au survol (décision M2 du propriétaire, option B, règle à trois
    /// niveaux). Parmi les unités dessinées <paramref name="units"/>, celles de la vue du Joueur (une unité cachée n'est
    /// pas dessinée, donc pas pointable : le point vise alors le sol), dont la silhouette contient le point, la priorité la plus haute l'emporte
    /// (<see cref="ClickPriority"/> : un soldat du Joueur ni mort ni inconscient, puis toute autre unité, corps compris), et, à
    /// priorité égale, l'unité dessinée le plus devant ; la case visée est celle de l'unité retenue. Sans silhouette sous
    /// le point, c'est la case du sol sous le point, à z = 0 ; <c>null</c> hors de la carte. Une case que des silhouettes
    /// couvrent entièrement se vise en tournant la vue, ou en mode terrain. En mode terrain (<paramref name="mode"/>),
    /// aucune silhouette ne compte : c'est toujours la case du sol sous le point, ou <c>null</c> hors de la carte.
    /// </summary>
    internal GridPosition? PickAt(IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, TargetingMode mode) =>
        TargetAt(units, map, screen, mode).Cell;

    /// <summary>
    /// Cible de <see cref="PickAt"/> et unité dont la silhouette la retient : <c>null</c> quand c'est le sol (ou hors de
    /// la carte), donc toujours en mode terrain.
    /// </summary>
    internal (GridPosition? Cell, KnownUnit? Unit) TargetAt(IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, TargetingMode mode) =>
        TargetAmong(Silhouettes(units, mode), map, screen);

    /// <summary>
    /// Case survolée et visée par le clic, avec une tolérance de <see cref="RetentionPixels"/> pixels au-dessus du sol nu
    /// (correctif ergonomique du lot 1S). Quand une silhouette contient le pointeur, la case est exactement celle de
    /// <see cref="PickAt"/> au point même (décision M2 : niveau de priorité, puis, à niveau égal, l'unité dessinée le plus
    /// devant) ; aucune tolérance ne s'y applique. Quand aucune silhouette ne contient le pointeur (sol nu, ou hors de la
    /// carte), la case <paramref name="kept"/>, montrée jusque-là, est gardée si <see cref="PickAt"/> la donne encore en
    /// l'un des huit points situés à <see cref="RetentionPixels"/> pixels du pointeur, que ce soit une case du sol ou la
    /// case d'une silhouette voisine ; sinon, c'est la case de <see cref="PickAt"/> au point même. Ainsi, une hésitation
    /// de la main à la frontière de deux cases du sol, ou juste en sortant d'une silhouette, ne fait plus basculer la
    /// case ; le pointeur qui entre dans une silhouette la vise dès son premier pixel, et d'une silhouette à l'autre la
    /// règle s'applique telle quelle. Seules comptent les unités dessinées <paramref name="units"/> ; une unité cachée n'y
    /// joue aucun rôle. En mode terrain (<paramref name="mode"/>), aucune silhouette ne compte, ni au point ni autour : la
    /// case est celle du sol, et la tolérance s'applique partout, comme au-dessus du sol nu.
    /// </summary>
    internal GridPosition? StablePickAt(IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, GridPosition? kept, TargetingMode mode)
    {
        List<(KnownUnit Unit, Vector2[] Hull, (int, float, int, int) Key)> silhouettes = Silhouettes(units, mode);
        (GridPosition? strict, KnownUnit? strictUnit) = TargetAmong(silhouettes, map, screen);
        if (kept is not GridPosition keep || strict == keep || strictUnit is not null)
        {
            return strict;
        }

        return RetentionOffsets.Any(offset => TargetAmong(silhouettes, map, screen + offset).Cell == keep) ? keep : strict;
    }

    /// <summary>
    /// Hauteur de la boîte filaire du curseur sur une case : une case (HAUTEUR_CURSEUR de Kowlting), ou, si une unité
    /// dessinée s'y tient plus haut, la hauteur de la boîte de sélection de la plus haute : comme dans Kowlting, la boîte
    /// entoure l'unité visée, et le pointeur posé sur sa silhouette reste dans la boîte. Seules les unités dessinées
    /// comptent : à l'emplacement d'une unité cachée, la boîte est celle d'une case vide.
    /// </summary>
    internal float CursorHeightMm(IReadOnlyList<KnownUnit> units, GridPosition cell) =>
        Mathf.Max(CursorHeightCells * Projection.CellWidthMm,
            units.Where(unit => unit.Position == cell).Select(unit => TopMm(unit) * SelectionHeightShare).DefaultIfEmpty(0f).Max());

    /// <summary>
    /// Silhouettes pointables : en mode normal, celle de chaque unité dessinée, avec sa clé de priorité (priorité M2,
    /// profondeur, rang, ordre de la vue) ; en mode terrain, aucune, sans même lire les unités.
    /// </summary>
    private List<(KnownUnit Unit, Vector2[] Hull, (int, float, int, int) Key)> Silhouettes(IReadOnlyList<KnownUnit> units, TargetingMode mode) =>
        mode == TargetingMode.Terrain
            ? []
            : units.Select((unit, index) => (unit, Silhouette(unit), (ClickPriority(unit), Projection.Depth(CenterMm(unit)), (int)UnitRank(unit), index)))
                .ToList();

    private (GridPosition? Cell, KnownUnit? Unit) TargetAmong(List<(KnownUnit Unit, Vector2[] Hull, (int, float, int, int) Key)> silhouettes,
        TacticalMap map, Vector2 screen)
    {
        KnownUnit? best = null;
        (int Priority, float Depth, int Rank, int Sequence) bestKey = default;
        foreach ((KnownUnit unit, Vector2[] hull, (int, float, int, int) key) in silhouettes)
        {
            if (Contains(hull, screen) && (best is null || key.CompareTo(bestKey) > 0))
            {
                best = unit;
                bestKey = key;
            }
        }

        if (best is not null)
        {
            return (best.Position, best);
        }

        GridPosition cell = Projection.CellAt(screen);
        return (map.Contains(cell) ? cell : null, null);
    }

    /// <summary>
    /// Cases infranchissables et murs qui masquent la case survolée, une unité connue de la vue (corps compris) ou, aux
    /// hauteurs réelles (touche 0), le dessus d'un obstacle bas : volumes plus proches de l'observateur dont la silhouette
    /// couvre un point de la cible. Ils sont peints atténués (POLITIQUE_TRANSPARENT). Les murs sont désignés par leur case
    /// et leur arête (E ou S), les cases infranchissables par leur case seule.
    /// </summary>
    internal HashSet<(GridPosition Cell, Direction? Edge)> MaskingVolumes(BoardFrame frame)
    {
        List<(float Depth, Vector2[] Points)> targets = HoveredTarget(frame);
        targets.AddRange(frame.Units.Select(UnitTarget));
        targets.AddRange(LowObstacleTargets(frame));
        var masking = new HashSet<(GridPosition, Direction?)>();
        foreach ((GridPosition cell, Direction? edge, Vector2[] foot) in StaticVolumes(frame.View.Map))
        {
            float height = ObstacleHeightMm(frame.View.Map, cell, edge, frame.TrueHeights);
            if (Masks(Projection.Depth(Centroid(foot)), Hull(foot, 0f, height), targets))
            {
                masking.Add((cell, edge));
            }
        }

        return masking;
    }

    /// <summary>
    /// Unités Hostiles ou Neutres, et corps de ces camps, qui masquent la case survolée ou l'unité sélectionnée : elles
    /// sont peintes atténuées, comme les murs gênants. En mode normal, les unités du Joueur restent opaques. En mode
    /// terrain, toute unité dessinée qui masque la case ciblée est atténuée en plus, soldats du Joueur compris, et le
    /// masque se juge sur 9 points de la case au lieu de 5 : les 4 sommets du losange s'ajoutent, pour dégager son contour
    /// (une unité qui n'en couvre qu'un bord est atténuée). Une unité qui se tient sur cette case, à la même profondeur,
    /// n'est pas devant elle et ne l'est pas à ce titre. Seules comptent les unités dessinées : une unité cachée n'atténue
    /// rien et n'est jamais atténuée.
    /// </summary>
    internal HashSet<UnitId> MaskingUnits(BoardFrame frame)
    {
        List<(float Depth, Vector2[] Points)> targets = HoveredTarget(frame);
        if (frame.Selected is UnitId selected && frame.Units.FirstOrDefault(unit => unit.Id == selected) is { } chosen)
        {
            targets.Add(UnitTarget(chosen));
        }

        bool terrain = frame.Targeting == TargetingMode.Terrain;
        List<(float Depth, Vector2[] Points)> outlined = terrain ? HoveredTarget(frame, withCorners: true) : [];
        return frame.Units
            .Where(unit =>
            {
                float depth = Projection.Depth(CenterMm(unit));
                Vector2[] silhouette = Silhouette(unit);
                return (unit.Side != Side.Player && Masks(depth, silhouette, targets)) || (terrain && Masks(depth, silhouette, outlined));
            })
            .Select(unit => unit.Id)
            .ToHashSet();
    }

    /// <summary>
    /// Points de la case survolée : son centre et le milieu de chaque demi-diagonale du losange ; avec
    /// <paramref name="withCorners"/> (atténuation du mode terrain), aussi les 4 sommets du losange.
    /// </summary>
    private List<(float Depth, Vector2[] Points)> HoveredTarget(BoardFrame frame, bool withCorners = false)
    {
        var targets = new List<(float Depth, Vector2[] Points)>();
        if (frame.Hovered is GridPosition hovered)
        {
            Vector2[] diamond = CellPolygon(hovered, 0f);
            Vector2 center = ScreenPointOf(hovered);
            Vector2[] points = [center, .. diamond.Select(corner => center.Lerp(corner, 0.5f))];
            targets.Add((Projection.Depth(Projection.CellCenterMm(hovered)), withCorners ? [.. points, .. diamond] : points));
        }

        return targets;
    }

    /// <summary>
    /// Dessus de chaque obstacle bas, aux hauteurs réelles (MEC-0007) : son centre et le milieu de chaque demi-diagonale,
    /// à sa hauteur. Un volume plus haut qui le cache est atténué, pour qu'une caisse ou un muret, abris du scénario, se
    /// lise depuis toutes les vues.
    /// </summary>
    private IEnumerable<(float Depth, Vector2[] Points)> LowObstacleTargets(BoardFrame frame)
    {
        TacticalMap map = frame.View.Map;
        foreach ((GridPosition cell, Direction? edge, Vector2[] foot) in StaticVolumes(map))
        {
            if (IsLowObstacle(map, cell, edge, frame.TrueHeights))
            {
                float height = map.BlockHeightMm(cell);
                Vector2 center = Centroid(foot);
                Vector2[] top = [center, .. foot.Select(corner => center.Lerp(corner, 0.5f))];
                yield return (Projection.Depth(center), [.. top.Select(point => Projection.Project(point, height))]);
            }
        }
    }

    /// <summary>Points d'une unité : l'axe de sa case, au quart, à 0,6 et à 0,9 de son sommet dessiné.</summary>
    private (float Depth, Vector2[] Points) UnitTarget(KnownUnit unit)
    {
        Vector2 ground = CenterMm(unit);
        float top = TopMm(unit);
        return (Projection.Depth(ground),
            [Projection.Project(ground, top * 0.25f), Projection.Project(ground, top * 0.6f), Projection.Project(ground, top * 0.9f)]);
    }

    /// <summary>Un volume masque une cible s'il est plus proche de l'observateur et que sa silhouette couvre un de ses points.</summary>
    private static bool Masks(float depth, Vector2[] hull, List<(float Depth, Vector2[] Points)> targets) =>
        targets.Any(target => depth > target.Depth && target.Points.Any(point => Contains(hull, point)));

    /// <summary>Dessine le plateau sur <paramref name="canvas"/>, pendant son <c>_Draw</c>.</summary>
    internal void Draw(CanvasItem canvas, BoardFrame frame)
    {
        TacticalMap map = frame.View.Map;

        // 1. Sol de toutes les cases : chemin exécuté, sinon zone, sinon sol ; trait sombre.
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                Color fill = frame.Trace.Contains(cell) ? TraceColor
                    : frame.Zone is { } zone && zone.Contains(cell) ? ReachableColor
                    : FloorColor;
                Vector2[] diamond = CellPolygon(cell, 0f);
                Fill(canvas, diamond, fill);
                Outline(canvas, diamond, GridLineColor, 1f);
            }
        }

        // 1 bis. Champ de vision de l'unité sélectionnée, au sol (MEC-0007) : secteur lu dans son profil, sans aucun
        // calcul de visibilité ; sous le curseur, la trace et les volumes.
        LastFieldOfView = null;
        LastFieldOfViewApexMm = null;
        if (frame.Selected is UnitId viewer && frame.Units.FirstOrDefault(unit => unit.Id == viewer) is { Profile: { } profile } seeing
            && !IsBody(seeing))
        {
            LastFieldOfView = PaintFieldOfView(canvas, map, seeing, profile);
        }

        // 1 ter. Case ciblée par le curseur : voile de son losange et contour cerné d'encre, au sol, donc sous les volumes
        // placés devant elle (correctif ergonomique du lot 1S).
        _cursorMarks.Clear();
        if (frame.Hovered is GridPosition target)
        {
            Vector2[] diamond = CellPolygon(target, 0f);
            CursorMark(canvas, diamond, HoverColor with { A = CursorVeilAlpha }, 0f);
            CursorMark(canvas, diamond, InkColor, CursorInkWidth);
            CursorMark(canvas, diamond, HoverColor, CursorOutlineWidth);
        }

        // 2. Trait fin du chemin exécuté, au niveau du sol, par les centres des cases parcourues.
        if (frame.Trace.Count > 1)
        {
            canvas.DrawPolyline(frame.Trace.Select(ScreenPointOf).ToArray(), TraceLineColor,
                Mathf.Max(2f, Projection.CellPixels * 0.025f), antialiased: true);
        }

        // 2 bis. Pendant la relecture d'un ordre (R2), portions du pas rejoué où une unité est rencontrée ou révélée.
        foreach (PortionMark mark in frame.Portions)
        {
            PaintPortion(canvas, mark);
        }

        // 3. Volumes, triés par la profondeur de leur centre au sol, de l'arrière vers l'avant.
        HashSet<(GridPosition, Direction?)> masking = MaskingVolumes(frame);
        var items = new List<(float Depth, int Rank, int Sequence, Action Paint)>();
        _obstacles.Clear();
        foreach ((GridPosition cell, Direction? edge, Vector2[] foot) in StaticVolumes(map))
        {
            bool masks = masking.Contains((cell, edge));
            float height = ObstacleHeightMm(map, cell, edge, frame.TrueHeights);
            bool low = IsLowObstacle(map, cell, edge, frame.TrueHeights);
            Color color = low ? LowObstacleColor : ObstacleColor;
            void Paint()
            {
                float faceAlpha = masks ? MaskingFaceAlpha : 1f;
                float lineAlpha = masks ? MaskingLineAlpha : 1f;
                PaintBox(canvas, foot, 0f, height, color, ObstacleOutlineColor, faceAlpha, lineAlpha);
                if (low)
                {
                    PaintLid(canvas, foot, height, lineAlpha);
                }

                _obstacles.Add((cell, edge, height, color));
            }

            items.Add((Projection.Depth(Centroid(foot)), (int)(edge is null ? Rank.Obstacle : Rank.Wall), items.Count, Paint));
        }

        HashSet<UnitId> fading = MaskingUnits(frame);
        var painted = new List<KnownUnit>();
        _unitAlphas.Clear();
        _unitShapes.Clear();
        _unitFootprints.Clear();
        LastSelectionBoxed = null;
        LastSelectionBoxColor = null;
        LastSelectionFootprint = null;
        for (int index = 0; index < frame.Units.Count; index++)
        {
            KnownUnit unit = frame.Units[index];
            float depth = Projection.Depth(CenterMm(unit));
            bool fades = fading.Contains(unit.Id);
            Action paintUnit = () =>
            {
                float faceAlpha = fades ? MaskingFaceAlpha : 1f;
                float lineAlpha = fades ? MaskingLineAlpha : 1f;
                PaintUnit(canvas, unit, faceAlpha, lineAlpha);
                painted.Add(unit);
                _unitAlphas[unit.Id] = (faceAlpha, lineAlpha);
            };
            items.Add((depth, (int)UnitRank(unit), index, paintUnit));
            if (unit.Id == frame.Selected)
            {
                Action paintSelection = () =>
                {
                    Vector2[] box = Footprint(unit, 1f, SelectionMarginMm);
                    PaintWireBox(canvas, box, unit.HeightMm * SelectionHeightShare, SelectionColor);
                    LastSelectionBoxed = unit.Id;
                    LastSelectionBoxColor = SelectionColor;
                    LastSelectionFootprint = box;
                };
                items.Add((depth, (int)Rank.Selection, index, paintSelection));
            }
        }

        LastCursorHeightMm = 0f;
        LastCursorBoxColor = null;
        if (frame.Hovered is GridPosition hoveredCell)
        {
            float cursorHeight = CursorHeightMm(frame.Units, hoveredCell);
            Action paintCursorBox = () =>
            {
                PaintWireBox(canvas, CellSquare(hoveredCell), cursorHeight, HoverColor);
                LastCursorHeightMm = cursorHeight;
                LastCursorBoxColor = HoverColor;
            };
            items.Add((Projection.Depth(Projection.CellCenterMm(hoveredCell)), (int)Rank.Hover, 0, paintCursorBox));
        }

        items.Sort((left, right) => Compare((left.Depth, left.Rank, left.Sequence), (right.Depth, right.Rank, right.Sequence)));
        foreach ((_, _, _, Action paint) in items)
        {
            paint();
        }

        LastPainted = painted;

        // 4. Étiquettes, au-dessus de tout : identifiant court de chaque unité (celui de l'unité sélectionnée dans le jaune
        // de la sélection), coordonnées de la case ciblée, détail de l'unité survolée.
        Font font = ThemeDB.FallbackFont;
        _labelColors.Clear();
        foreach (KnownUnit unit in frame.Units)
        {
            Vector2 top = Projection.Project(CenterMm(unit), TopMm(unit));
            string text = frame.Debug ? $"{unit.Id} {ConditionMark(unit.Condition)} {PostureMark(unit.Posture)}" : unit.Id.ToString();
            _labelColors[unit.Id] = DrawOutlinedText(canvas, font, top + new Vector2(0f, -8f), text, LabelFontSize, unit.Id == frame.Selected ? SelectionColor : null);
        }

        // 4 bis. Repère de découverte (MEC-0007) sur chaque unité dessinée que la dernière action a fait repérer par la vue.
        _spotted.Clear();
        foreach (KnownUnit unit in frame.Units.Where(unit => frame.Spotted?.Contains(unit.Id) == true))
        {
            PaintSpotted(canvas, font, Projection.Project(CenterMm(unit), TopMm(unit)) + new Vector2(0f, -36f), unit.Side);
            _spotted.Add(unit.Id);
        }

        LastCursorText = frame.Hovered is GridPosition tagged ? DrawCursorTag(canvas, font, frame, tagged) : string.Empty;
        LastDetail = frame.Hovered is GridPosition detailed ? DrawDetail(canvas, font, frame, detailed) : string.Empty;

        // 5. Rose des vents, dans le coin bas gauche du plateau ; mention du scénario, discrète, en haut à droite ; dessous,
        // mention du mode de ciblage du terrain, dans le jaune du curseur.
        DrawCompass(canvas, font, frame.AreaPosition + new Vector2(42f, frame.AreaSize.Y - 42f));
        LastNote = frame.Note;
        if (frame.Note.Length > 0)
        {
            Vector2 position = frame.AreaPosition + new Vector2(0f, NoteFontSize + 6f);
            canvas.DrawStringOutline(font, position, frame.Note, HorizontalAlignment.Right, frame.AreaSize.X - 8f, NoteFontSize, 4, InkColor);
            canvas.DrawString(font, position, frame.Note, HorizontalAlignment.Right, frame.AreaSize.X - 8f, NoteFontSize, CompassColor);
        }

        LastTargetingNote = frame.TargetingNote;
        if (frame.TargetingNote.Length > 0)
        {
            DrawTargetingNote(canvas, font, frame);
        }
    }

    /// <summary>
    /// Mention du mode de ciblage du terrain, « Ciblage : terrain », dans un cartouche comme celui des coordonnées (noir
    /// cerné de la teinte du curseur, texte dans cette teinte), en haut à droite du plateau, sous la mention du scénario
    /// quand il y en a une : elle ne masque ni cette mention, ni l'indicateur de tour, ni le bandeau.
    /// </summary>
    private static void DrawTargetingNote(CanvasItem canvas, Font font, BoardFrame frame)
    {
        const float Padding = 6f;
        Vector2 size = font.GetStringSize(frame.TargetingNote, HorizontalAlignment.Left, -1f, TargetingNoteFontSize)
            + new Vector2(2f * Padding, 2f * Padding);
        float top = frame.AreaPosition.Y + (frame.Note.Length > 0 ? NoteFontSize + 14f : 4f);
        var anchor = new Vector2(Mathf.Max(frame.AreaPosition.X, frame.AreaPosition.X + frame.AreaSize.X - 8f - size.X), top);
        var box = new Rect2(anchor, size);
        canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(box, HoverColor, filled: false, width: 1.5f);
        canvas.DrawString(font, anchor + new Vector2(Padding, Padding + font.GetAscent(TargetingNoteFontSize)), frame.TargetingNote,
            HorizontalAlignment.Left, -1f, TargetingNoteFontSize, HoverColor);
    }

    /// <summary>
    /// Coordonnées de la case ciblée, « (colonne,ligne) », dans un cartouche noir cerné de la teinte du curseur, centré
    /// sous la pointe basse de son losange au sol, et gardé dans la zone du plateau. Rend le texte peint.
    /// </summary>
    private string DrawCursorTag(CanvasItem canvas, Font font, BoardFrame frame, GridPosition cell)
    {
        const float Padding = 5f;
        string text = cell.ToString();
        Vector2 size = font.GetStringSize(text, HorizontalAlignment.Left, -1f, CursorTagFontSize) + new Vector2(2f * Padding, 2f * Padding);
        Vector2 bottom = CellPolygon(cell, 0f).OrderByDescending(corner => corner.Y).First();
        var anchor = new Vector2(bottom.X - (size.X / 2f), bottom.Y + 6f);
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;
        anchor.X = Mathf.Clamp(anchor.X, frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - size.X));
        anchor.Y = Mathf.Clamp(anchor.Y, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - size.Y));
        var box = new Rect2(anchor, size);
        canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(box, HoverColor, filled: false, width: 1.5f);
        canvas.DrawString(font, anchor + new Vector2(Padding, Padding + font.GetAscent(CursorTagFontSize)), text, HorizontalAlignment.Left, -1f,
            CursorTagFontSize, HoverColor);
        return text;
    }

    // ------------------------------------------------------------------------------------------------
    // Volumes
    // ------------------------------------------------------------------------------------------------

    /// <summary>Cases infranchissables (arête <c>null</c>) et murs des arêtes est et sud, avec leur emprise en millimètres.</summary>
    private IEnumerable<(GridPosition Cell, Direction? Edge, Vector2[] Foot)> StaticVolumes(TacticalMap map)
    {
        float width = map.CellWidthMm;
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                if (map.IsBlocked(cell))
                {
                    yield return (cell, null, CellSquare(cell));
                }

                // Murs de Bastion : des arêtes de case, d'une épaisseur donnée par le moteur, en prismes minces le long
                // de l'arête, de la hauteur d'une case infranchissable.
                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    float x = (column + 1) * width;
                    float half = east.ThicknessMm / 2f;
                    yield return (cell, Direction.E, Rectangle(x - half, row * width, x + half, (row + 1) * width));
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    float y = (row + 1) * width;
                    float half = south.ThicknessMm / 2f;
                    yield return (cell, Direction.S, Rectangle(column * width, y - half, (column + 1) * width, y + half));
                }
            }
        }
    }

    private static Rank UnitRank(KnownUnit unit) => IsBody(unit) ? Rank.Corpse : Rank.Unit;

    private static bool IsBody(KnownUnit unit) => unit.Condition is UnitCondition.Unconscious or UnitCondition.Dead;

    /// <summary>
    /// Priorité d'une silhouette au clic et au survol (décision M2, option B, règle à trois niveaux) : 2 pour un soldat du
    /// Joueur ni mort ni inconscient, comme avant la décision M2, qui l'emporte sur toute autre unité, même dessinée devant
    /// lui ; 1 pour toute autre unité peinte, quels que soient son camp, son état et sa posture, corps compris, qui
    /// l'emporte sur le terrain situé derrière elle. Le sol, sans silhouette, vient en dernier.
    /// </summary>
    private static int ClickPriority(KnownUnit unit) => unit.Side == Side.Player && !IsBody(unit) ? 2 : 1;

    private Vector2 CenterMm(KnownUnit unit) => Projection.CellCenterMm(unit.Position);

    /// <summary>Hauteur du sommet dessiné d'une unité : la dalle pour un corps, la hauteur du moteur sinon.</summary>
    private float TopMm(KnownUnit unit) => IsBody(unit) ? CorpseHeightMm : unit.HeightMm;

    /// <summary>
    /// Emprise orientée d'une unité, en millimètres (A8) : largeur perpendiculaire à la face, profondeur selon la face,
    /// centrée sur sa case ; réduite par <paramref name="share"/> ou élargie de <paramref name="marginMm"/>.
    /// </summary>
    private Vector2[] Footprint(KnownUnit unit, float share = 1f, float marginMm = 0f)
    {
        float angle = (int)unit.Orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 center = CenterMm(unit);
        Vector2 lateral = right * ((unit.WidthMm * share / 2f) + marginMm);
        Vector2 longitudinal = forward * ((unit.DepthMm * share / 2f) + marginMm);
        return
        [
            center - lateral - longitudinal,
            center + lateral - longitudinal,
            center + lateral + longitudinal,
            center - lateral + longitudinal,
        ];
    }

    /// <summary>Silhouette d'une unité à l'écran : enveloppe convexe de la boîte de son emprise, du sol à son sommet.</summary>
    private Vector2[] Silhouette(KnownUnit unit) => Hull(Footprint(unit), 0f, TopMm(unit));

    private Vector2[] CellSquare(GridPosition cell)
    {
        float width = Projection.CellWidthMm;
        return Rectangle(cell.Column * width, cell.Row * width, (cell.Column + 1) * width, (cell.Row + 1) * width);
    }

    private Vector2[] CellPolygon(GridPosition cell, float zMm) => CellSquare(cell).Select(corner => Projection.Project(corner, zMm)).ToArray();

    private static Vector2[] Rectangle(float left, float top, float right, float bottom) =>
        [new(left, top), new(right, top), new(right, bottom), new(left, bottom)];

    private static Vector2 Centroid(Vector2[] points) => points.Aggregate(Vector2.Zero, (sum, point) => sum + point) / points.Length;

    /// <summary>
    /// Unité : un corps est une dalle basse de 0,08 case sur son emprise réelle (HAUTEUR_CORPS), dans la couleur de corps
    /// de son camp ; sinon, jambes et torse en prismes de la couleur du camp, ternie si l'unité est inapte, puis une tête
    /// crème cernée de sombre, avec un nez du côté de la face. Un soldat couché est une dalle, la tête du côté de la face.
    /// Une unité qui masque la cible est peinte avec les opacités des murs gênants.
    /// </summary>
    private void PaintUnit(CanvasItem canvas, KnownUnit unit, float faceAlpha, float lineAlpha)
    {
        Vector2[] foot = Footprint(unit);
        if (IsBody(unit))
        {
            PaintBox(canvas, foot, 0f, TopMm(unit), BodyFill(unit), BodyOutline(unit.Side), faceAlpha, lineAlpha);
            RecordShape(unit, foot, TopMm(unit));
            return;
        }

        Color side = SideColor(unit.Side);
        Color fill = unit.Condition == UnitCondition.ConsciousFit ? side : side.Lerp(FloorColor, 0.5f);
        Color outline = SideOutline(unit.Side);
        float height = unit.HeightMm;
        float radius = Mathf.Min(HeadRadiusMm, Mathf.Min(0.45f * Mathf.Min(unit.WidthMm, unit.DepthMm), 0.4f * height));
        Vector2 center = CenterMm(unit);
        Vector2 forward = Forward(unit.Orientation);
        Vector2 headGround = center;
        if (unit.Posture == Posture.Prone)
        {
            PaintBox(canvas, foot, 0f, height * ProneBodyShare, fill, outline, faceAlpha, lineAlpha);
            headGround = center + (forward * Mathf.Max(0f, (unit.DepthMm / 2f) - radius));
        }
        else
        {
            float legsTop = height * LegsTopShare;
            float torsoTop = height - (1.8f * radius);
            PaintBox(canvas, Footprint(unit, LegsFootprintShare), 0f, legsTop, fill, outline, faceAlpha, lineAlpha);
            PaintBox(canvas, foot, legsTop, torsoTop, fill, outline, faceAlpha, lineAlpha);
        }

        RecordShape(unit, foot, height);

        Vector2 head = Projection.Project(headGround, height - radius);
        float pixels = radius * Projection.PixelsPerMm * HeadScreenShare;
        Vector2 direction = (Projection.Project(headGround + (forward * 100f), height - radius) - head).Normalized();
        canvas.DrawCircle(head, pixels, HeadColor with { A = faceAlpha });
        canvas.DrawArc(head, pixels, 0f, Mathf.Tau, 32, outline with { A = lineAlpha }, 1.5f, antialiased: true);
        PaintNose(canvas, head, direction, pixels, faceAlpha);
    }

    /// <summary>
    /// Relève la forme peinte d'une unité, mesurée sur l'emprise même qui la peint : largeur (côté latéral), profondeur
    /// (côté longitudinal), hauteur du sommet et direction de la face au sol (de l'arrière vers l'avant de l'emprise) ;
    /// et les sommets de cette emprise (<see cref="LastUnitFootprints"/>).
    /// </summary>
    private void RecordShape(KnownUnit unit, Vector2[] foot, float heightMm)
    {
        _unitShapes[unit.Id] = (foot[0].DistanceTo(foot[1]), foot[0].DistanceTo(foot[3]), heightMm, (foot[3] - foot[0]).Normalized());
        _unitFootprints[unit.Id] = foot;
    }

    /// <summary>
    /// Nez : un coin sombre posé sur la tête, qui en dépasse du côté de la face. Il est peint par-dessus la tête quelle
    /// que soit l'orientation, pour que la face se lise aussi d'une unité tournée vers le fond.
    /// </summary>
    private static void PaintNose(CanvasItem canvas, Vector2 head, Vector2 direction, float radius, float alpha)
    {
        Vector2 across = new Vector2(-direction.Y, direction.X) * (radius * 0.5f);
        Vector2 root = head + (direction * radius * 0.45f);
        Vector2[] nose = [head + (direction * radius * 1.7f), root + across, root - across];
        canvas.DrawColoredPolygon(nose, InkColor with { A = alpha });
    }

    private static Vector2 Forward(Direction orientation)
    {
        float angle = (int)orientation * Mathf.Pi / 4f;
        return new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
    }

    /// <summary>
    /// Prisme d'emprise <paramref name="footMm"/>, de <paramref name="bottomMm"/> à <paramref name="topMm"/> : les faces
    /// latérales tournées vers l'observateur (celles de la chaîne basse de l'emprise à l'écran), puis le dessus, chacune
    /// cernée. Ombrage de Kowlting : dessus × 1,00 ; face de droite × 0,74 et face de gauche × 0,52, interpolées pour
    /// une emprise orientée en diagonale.
    /// </summary>
    private void PaintBox(CanvasItem canvas, Vector2[] footMm, float bottomMm, float topMm, Color color, Color outline,
        float faceAlpha = 1f, float lineAlpha = 1f)
    {
        Vector2[] bottom = footMm.Select(point => Projection.Project(point, bottomMm)).ToArray();
        Vector2[] top = footMm.Select(point => Projection.Project(point, topMm)).ToArray();
        if (SignedArea(bottom) < 0f)
        {
            Array.Reverse(bottom);
            Array.Reverse(top);
        }

        Color line = outline with { A = lineAlpha };
        for (int index = 0; index < bottom.Length; index++)
        {
            int next = (index + 1) % bottom.Length;
            Vector2 start = bottom[index];
            Vector2 end = bottom[next];
            if (end.X - start.X < -0.01f)
            {
                Vector2[] face = [start, end, top[next], top[index]];
                Fill(canvas, face, Shade(color, FaceShade(start, end)) with { A = faceAlpha });
                Outline(canvas, face, line, 1f);
            }
        }

        Fill(canvas, top, Shade(color, TopShade) with { A = faceAlpha });
        Outline(canvas, top, line, 1f);
    }

    /// <summary>Boîte filaire (curseur, sélection) : arêtes du sol en pleine teinte, arêtes hautes et montants × 0,55.</summary>
    private void PaintWireBox(CanvasItem canvas, Vector2[] footMm, float heightMm, Color color)
    {
        Vector2[] bottom = footMm.Select(point => Projection.Project(point)).ToArray();
        Vector2[] top = footMm.Select(point => Projection.Project(point, heightMm)).ToArray();
        Color upper = Shade(color, UpperEdgeShade);
        Outline(canvas, top, upper, 2f);
        for (int index = 0; index < bottom.Length; index++)
        {
            canvas.DrawLine(bottom[index], top[index], upper, 2f, antialiased: true);
        }

        Outline(canvas, bottom, color, 2.5f);
    }

    private static float FaceShade(Vector2 start, Vector2 end)
    {
        // Une arête de case vaut (±W/2, ±W/4) à l'écran : sa pente normalisée vaut ±0,447. Descendre vers la gauche,
        // c'est la face de droite (K_FACE_X) ; monter vers la gauche, la face de gauche (K_FACE_Y).
        Vector2 edge = end - start;
        float slope = Mathf.Clamp(edge.Y / edge.Length() / 0.4472136f, -1f, 1f);
        return ((LighterFaceShade + DarkerFaceShade) / 2f) + (slope * (LighterFaceShade - DarkerFaceShade) / 2f);
    }

    private static Color Shade(Color color, float factor) => new(color.R * factor, color.G * factor, color.B * factor, color.A);

    private static Color SideColor(Side side) => side switch
    {
        Side.Player => PlayerColor,
        Side.Hostile => HostileColor,
        _ => NeutralColor,
    };

    private static Color SideOutline(Side side) => side switch
    {
        Side.Player => PlayerOutline,
        Side.Hostile => HostileOutline,
        _ => NeutralOutline,
    };

    private static Color BodyFill(KnownUnit unit)
    {
        Color body = unit.Side switch
        {
            Side.Player => PlayerBodyColor,
            Side.Hostile => HostileBodyColor,
            _ => NeutralBodyColor,
        };
        return unit.Condition == UnitCondition.Unconscious ? body.Lerp(SideColor(unit.Side), 0.35f) : body;
    }

    private static Color BodyOutline(Side side) => side switch
    {
        Side.Player => PlayerBodyOutline,
        Side.Hostile => HostileBodyOutline,
        _ => NeutralBodyOutline,
    };

    internal static string ConditionMark(UnitCondition condition) => condition switch
    {
        UnitCondition.ConsciousFit => "A",
        UnitCondition.ConsciousUnfit => "I",
        UnitCondition.Unconscious => "Z",
        _ => "M",
    };

    internal static string PostureMark(Posture posture) => posture switch
    {
        Posture.Standing => "D",
        Posture.Kneeling => "G",
        _ => "C",
    };

    // ------------------------------------------------------------------------------------------------
    // Étiquettes et rose des vents
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Étiquette détaillée des unités dessinées sur la case survolée : identifiant, camp, état, posture et, pour une unité
    /// d'un autre camp, la source de sa connaissance (<see cref="SourceText"/>). Rend ses lignes jointes, ou une chaîne
    /// vide si la case ne porte aucune unité dessinée.
    /// </summary>
    private string DrawDetail(CanvasItem canvas, Font font, BoardFrame frame, GridPosition cell)
    {
        List<KnownUnit> here = frame.Units.Where(unit => unit.Position == cell).ToList();
        if (here.Count == 0)
        {
            return string.Empty;
        }

        string[] lines = here
            .SelectMany(unit => new[]
            {
                $"{unit.Id} — {BattleRules.Label(unit.Side)}",
                $"{BattleRules.Label(unit.Condition)}, {BattleRules.Label(unit.Posture)}",
                SourceText(unit),
            })
            .Where(line => line.Length > 0)
            .ToArray();
        const float LineHeight = 20f;
        const float Padding = 8f;
        float width = lines.Max(line => font.GetStringSize(line, HorizontalAlignment.Left, -1f, DetailFontSize).X) + (2f * Padding);
        float height = (lines.Length * LineHeight) + (2f * Padding);
        KnownUnit tallest = here.OrderByDescending(TopMm).First();
        Vector2 anchor = Projection.Project(CenterMm(tallest), TopMm(tallest)) + new Vector2(Projection.CellPixels * 0.22f, -height - 4f);
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;
        anchor.X = Mathf.Clamp(anchor.X, frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - width));
        anchor.Y = Mathf.Clamp(anchor.Y, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - height));
        var box = new Rect2(anchor, width, height);
        canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(box, HoverColor, filled: false, width: 1f);
        for (int index = 0; index < lines.Length; index++)
        {
            canvas.DrawString(font, anchor + new Vector2(Padding, Padding + 15f + (index * LineHeight)), lines[index],
                HorizontalAlignment.Left, -1f, DetailFontSize, TextColor);
        }

        return string.Join("\n", lines);
    }

    /// <summary>
    /// Source de la connaissance d'une unité d'un autre camp, telle que la vue du Joueur la donne (M6-C14, M7-C09) :
    /// « Source : déclarée », « blocage », « contact », « vue », ou plusieurs, dans l'ordre de la vue ; « rencontre »
    /// pendant le pas rejoué où l'unité est rencontrée. Chaîne vide pour une unité du Joueur.
    /// </summary>
    internal static string SourceText(KnownUnit unit) =>
        unit.Bases.Contains(KnowledgeBasis.Own) ? string.Empty : $"Source : {string.Join(", ", unit.Bases.Select(BasisLabel))}";

    internal static string BasisLabel(KnowledgeBasis basis) => basis switch
    {
        KnowledgeBasis.Declared => "déclarée",
        KnowledgeBasis.Obstruction => "blocage",
        KnowledgeBasis.Contact => "contact",
        KnowledgeBasis.Encounter => "rencontre",
        KnowledgeBasis.Sight => "vue",
        _ => "propre",
    };

    /// <summary>
    /// Champ de vision d'une unité au sol (MEC-0007), présentation des seules données de son profil : secteur centré
    /// sur l'axe de ses yeux (centre de sa case), d'angle <see cref="UnitProfile.FieldOfViewDegrees"/> autour de son
    /// orientation et de rayon <see cref="UnitProfile.ViewRangeMm"/>, découpé aux bords de la carte ; voile ambre très
    /// léger, et contour (bords et arc) dans l'ambre du contour de portée de Kowlting. Aucune ligne de vue n'est
    /// calculée : obstacles et unités n'y changent rien, et une unité dans le secteur n'est pas forcément vue (portée
    /// mesurée en 3D jusqu'aux points visés, ligne de vue) ; la règle est celle du moteur. Rend ce qui est peint, mesuré
    /// sur l'arc : axe vers son point du milieu (nombre pair de segments), ouverture, rayon.
    /// </summary>
    private (UnitId, Vector2, float, float, int)? PaintFieldOfView(CanvasItem canvas, TacticalMap map, KnownUnit unit, UnitProfile profile)
    {
        if (profile.ViewRangeMm <= 0)
        {
            return null;
        }

        Vector2 eye = CenterMm(unit);
        float facing = (int)unit.Orientation * Mathf.Pi / 4f;
        float half = profile.FieldOfViewDegrees * Mathf.Pi / 360f;
        bool full = profile.FieldOfViewDegrees >= 360;
        int segments = 2 * Math.Max(6, profile.FieldOfViewDegrees / 6);
        var arc = new List<Vector2>();
        for (int index = 0; index <= segments; index++)
        {
            float angle = facing - half + (2f * half * index / segments);
            arc.Add(eye + (new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle)) * profile.ViewRangeMm));
        }

        Vector2[] sector = full ? [.. arc.SkipLast(1)] : [eye, .. arc];
        Vector2[] board = Rectangle(0f, 0f, map.Columns * (float)map.CellWidthMm, map.Rows * (float)map.CellWidthMm);
        Godot.Collections.Array<Vector2[]> pieces = Geometry2D.IntersectPolygons(sector, board);
        foreach (Vector2[] piece in pieces)
        {
            Fill(canvas, [.. piece.Select(point => Projection.Project(point))], FieldOfViewFillColor);
        }

        Vector2[] contour = full ? [.. arc] : [eye, .. arc, eye];
        foreach (Vector2[] line in Geometry2D.IntersectPolylineWithPolygon(contour, board))
        {
            canvas.DrawPolyline([.. line.Select(point => Projection.Project(point))], FieldOfViewLineColor, 2f, antialiased: true);
        }

        Vector2 axis = arc[segments / 2] - eye;
        float span = 2f * Mathf.RadToDeg(Mathf.Abs(axis.AngleTo(arc[0] - eye)));
        LastFieldOfViewApexMm = eye;
        return (unit.Id, axis.Normalized(), span, axis.Length(), pieces.Count);
    }

    /// <summary>
    /// Couvercle d'un obstacle bas : un carré inscrit dans son dessus, en trait sombre, pour qu'une caisse ou un muret se
    /// distingue d'un bloc plein même vu d'en haut.
    /// </summary>
    private void PaintLid(CanvasItem canvas, Vector2[] footMm, float heightMm, float lineAlpha)
    {
        Vector2 center = Centroid(footMm);
        Vector2[] lid = [.. footMm.Select(point => Projection.Project(center.Lerp(point, 0.62f), heightMm))];
        Outline(canvas, lid, ObstacleOutlineColor with { A = lineAlpha * 0.8f }, 1.5f);
    }

    /// <summary>
    /// Repère de découverte (MEC-0007) : un « ! » blanc dans un disque de la couleur du camp, cerné d'encre, au-dessus de
    /// l'identifiant d'une unité que la dernière action a fait repérer par la vue.
    /// </summary>
    private static void PaintSpotted(CanvasItem canvas, Font font, Vector2 center, Side side)
    {
        const float Radius = 10f;
        canvas.DrawCircle(center, Radius + 2f, InkColor);
        canvas.DrawCircle(center, Radius, SideColor(side));
        DrawOutlinedText(canvas, font, center + new Vector2(0f, 6f), "!", LabelFontSize, TextColor);
    }

    /// <summary>
    /// Marque au sol d'une portion de pas (R2) : un trait blanc épais, cerné d'encre, d'un centre de case à l'autre, avec
    /// un point à chaque bout ; pour une rotation, sur place, un anneau autour du centre de la case.
    /// </summary>
    private void PaintPortion(CanvasItem canvas, PortionMark mark)
    {
        float width = Mathf.Max(3f, Projection.CellPixels * 0.05f);
        Vector2 from = ScreenPointOf(mark.From);
        Vector2 to = ScreenPointOf(mark.To);
        if (mark.From == mark.To)
        {
            Vector2 center = Projection.CellCenterMm(mark.From);
            float radius = Projection.CellWidthMm * 0.32f;
            Vector2[] ring = Enumerable.Range(0, 33)
                .Select(index => Projection.Project(center + (Vector2.FromAngle(index * Mathf.Tau / 32f) * radius)))
                .ToArray();
            canvas.DrawPolyline(ring, InkColor, width + 3f, antialiased: true);
            canvas.DrawPolyline(ring, PortionColor, width, antialiased: true);
            return;
        }

        canvas.DrawLine(from, to, InkColor, width + 3f, antialiased: true);
        canvas.DrawLine(from, to, PortionColor, width, antialiased: true);
        foreach (Vector2 end in new[] { from, to })
        {
            canvas.DrawCircle(end, width * 1.4f, InkColor);
            canvas.DrawCircle(end, width, PortionColor);
        }
    }

    /// <summary>Rose des vents discrète : directions N, E, S et W de la carte, projetées selon la vue courante.</summary>
    private void DrawCompass(CanvasItem canvas, Font font, Vector2 center)
    {
        const float Arm = 22f;
        canvas.DrawCircle(center, 38f, new Color(0f, 0f, 0f, 0.45f));
        Vector2 origin = Projection.CellCenterMm(new GridPosition(0, 0));
        foreach ((string name, Direction direction) in new[] { ("N", Direction.N), ("E", Direction.E), ("S", Direction.S), ("W", Direction.W) })
        {
            (int columns, int rows) = direction.Offset();
            Vector2 screen = (Projection.Project(origin + new Vector2(columns, rows)) - Projection.Project(origin)).Normalized();
            bool north = direction == Direction.N;
            canvas.DrawLine(center, center + (screen * Arm), north ? HoverColor : CompassColor, north ? 3f : 1.5f, antialiased: true);
            DrawOutlinedText(canvas, font, center + (screen * (Arm + 8f)) + new Vector2(0f, 5f), name, 15, north ? HoverColor : CompassColor);
        }
    }

    /// <summary>Texte centré, cerné d'encre ; rend la couleur peinte.</summary>
    private static Color DrawOutlinedText(CanvasItem canvas, Font font, Vector2 baselineCenter, string text, int size, Color? color = null)
    {
        const float Width = 120f;
        Vector2 position = baselineCenter - new Vector2(Width / 2f, 0f);
        Color painted = color ?? TextColor;
        canvas.DrawStringOutline(font, position, text, HorizontalAlignment.Center, Width, size, 4, InkColor);
        canvas.DrawString(font, position, text, HorizontalAlignment.Center, Width, size, painted);
        return painted;
    }

    // ------------------------------------------------------------------------------------------------
    // Géométrie plane de l'écran
    // ------------------------------------------------------------------------------------------------

    private static int Compare((float Depth, int Rank, int Sequence) left, (float Depth, int Rank, int Sequence) right)
    {
        int depth = left.Depth.CompareTo(right.Depth);
        if (depth != 0)
        {
            return depth;
        }

        int rank = left.Rank.CompareTo(right.Rank);
        return rank != 0 ? rank : left.Sequence.CompareTo(right.Sequence);
    }

    /// <summary>Enveloppe convexe, à l'écran, de la boîte d'emprise <paramref name="footMm"/> entre deux hauteurs.</summary>
    private Vector2[] Hull(Vector2[] footMm, float bottomMm, float topMm) =>
        ConvexHull(footMm.Select(point => Projection.Project(point, bottomMm))
            .Concat(footMm.Select(point => Projection.Project(point, topMm))).ToArray());

    /// <summary>Enveloppe convexe (chaîne monotone d'Andrew), dans le sens trigonométrique du repère de l'écran.</summary>
    private static Vector2[] ConvexHull(Vector2[] points)
    {
        Vector2[] sorted = points.OrderBy(point => point.X).ThenBy(point => point.Y).ToArray();
        var hull = new List<Vector2>();
        foreach (IEnumerable<Vector2> pass in new[] { sorted, sorted.Reverse() })
        {
            int start = hull.Count;
            foreach (Vector2 point in pass)
            {
                while (hull.Count >= start + 2 && Cross(hull[^2], hull[^1], point) <= 0f)
                {
                    hull.RemoveAt(hull.Count - 1);
                }

                hull.Add(point);
            }

            hull.RemoveAt(hull.Count - 1);
        }

        return hull.ToArray();
    }

    private static float Cross(Vector2 origin, Vector2 a, Vector2 b) => ((a.X - origin.X) * (b.Y - origin.Y)) - ((a.Y - origin.Y) * (b.X - origin.X));

    /// <summary>Le point est-il dans le polygone convexe (bords compris) ?</summary>
    private static bool Contains(Vector2[] convex, Vector2 point)
    {
        if (convex.Length < 3)
        {
            return false;
        }

        bool positive = false;
        bool negative = false;
        for (int index = 0; index < convex.Length; index++)
        {
            float cross = Cross(convex[index], convex[(index + 1) % convex.Length], point);
            positive |= cross > 0f;
            negative |= cross < 0f;
        }

        return !(positive && negative);
    }

    private static float SignedArea(Vector2[] polygon)
    {
        float sum = 0f;
        for (int index = 0; index < polygon.Length; index++)
        {
            Vector2 a = polygon[index];
            Vector2 b = polygon[(index + 1) % polygon.Length];
            sum += (a.X * b.Y) - (b.X * a.Y);
        }

        return sum / 2f;
    }

    private static void Fill(CanvasItem canvas, Vector2[] polygon, Color color)
    {
        // Un polygone d'aire quasi nulle ferait échouer la triangulation de Godot : il n'est pas peint.
        if (Mathf.Abs(SignedArea(polygon)) > 0.25f)
        {
            canvas.DrawColoredPolygon(polygon, color);
        }
    }

    private static void Outline(CanvasItem canvas, Vector2[] polygon, Color color, float width) =>
        canvas.DrawPolyline([.. polygon, polygon[0]], color, width, antialiased: true);

    /// <summary>
    /// Marque du curseur au sol : le voile (<paramref name="width"/> nulle, polygone rempli) ou un contour ; peinte puis
    /// relevée dans <see cref="LastCursorMarks"/>, pour que le contrôle fumée lise ce qui est réellement peint.
    /// </summary>
    private void CursorMark(CanvasItem canvas, Vector2[] polygon, Color color, float width)
    {
        if (width > 0f)
        {
            Outline(canvas, polygon, color, width);
        }
        else
        {
            Fill(canvas, polygon, color);
        }

        _cursorMarks.Add((polygon, color, width));
    }
}
