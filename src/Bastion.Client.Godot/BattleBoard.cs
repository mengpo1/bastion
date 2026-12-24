using System.Globalization;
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
/// <paramref name="Orient"/> : mode « orienter vers une case » actif (LOT-1T v1.1, §5), avec l'unité à tourner et
/// l'orientation visée par la case survolée ; <c>null</c> hors du mode.
/// <paramref name="Preview"/> : aperçu de l'ordre de marche vers la case survolée (LOT-1U, tranche U1, M9-C07), tel que
/// <see cref="BattleRules.PreviewWalk"/> le rend ; <c>null</c> hors de la zone atteignable, pendant une relecture, en mode
/// « orienter vers une case » et sans unité sélectionnée. Le plateau l'affiche, sans en recalculer aucune valeur.
/// <paramref name="Shooting"/> : mode tir actif (<c>MEC-0008</c>, LOT-1W) ; la silhouette d'un ennemi connu y est prioritaire
/// (M8-C03) et le curseur prend la teinte du tir. <paramref name="Aim"/> : aperçu du tir sur l'ennemi survolé, tel que
/// <see cref="BattleRules.PreviewShot"/> le rend ; <c>null</c> sans mode tir ou sans ennemi survolé. <paramref name="Shots"/> :
/// tirs restitués de la dernière commande, du Joueur ou de la phase Hostile ; vide par défaut. Rien n'y est calculé.
/// <paramref name="MessageBottom"/> : bas du message en haut à gauche, sous lequel restent les cartouches des tirs.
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
    IReadOnlyCollection<UnitId>? Spotted = null,
    OrientMark? Orient = null,
    WalkPreview? Preview = null,
    bool Shooting = false,
    AimMark? Aim = null,
    IReadOnlyList<ShotMark>? Shots = null,
    float MessageBottom = 0f);

/// <summary>Issue d'un tir restitué : manqué, touché, ou touché et mortel.</summary>
internal enum ShotKind
{
    Miss,
    Hit,
    Kill,
}

/// <summary>
/// Tir restitué sur le plateau (LOT-1W) : trait du tireur à la cible, marque d'issue sur la cible, et son texte, tels que le
/// moteur les a rendus (<see cref="ShotResult"/>, <see cref="ShotReport"/>). <paramref name="ByPlayer"/> distingue le
/// tir du Joueur (jaune) d'un tir Hostile (cramoisi) ; <paramref name="Riposte"/>, une riposte (M8-C18) d'un autre tir.
/// Effet provisoire, sans règle : il disparaît à la commande suivante.
/// </summary>
internal sealed record ShotMark(UnitId Shooter, UnitId Target, ShotKind Kind, string Text, bool ByPlayer, bool Riposte = false);

/// <summary>
/// Aperçu d'un tir pour le dessin (mode tir, LOT-1W) : tireur, cible, tir exécutable ou non, et lignes du cartouche, toutes
/// lues dans <see cref="ShotPreview"/>.
/// </summary>
internal sealed record AimMark(UnitId Shooter, UnitId Target, bool Valid, IReadOnlyList<string> Lines);

/// <summary>
/// Volume final prévu d'un couché qui rampe, relevé au dessin (U2) : <paramref name="CenterMm"/>, centre du volume ;
/// <paramref name="Facing"/>, orientation conservée ; <paramref name="CornersMm"/>, sommets de l'emprise (repère du plateau) ;
/// <paramref name="Cells"/>, cases soulignées ; <paramref name="HeadMm"/>, centre au sol de la tête peinte, du côté de la face.
/// </summary>
internal sealed record CrawlVolumeMark(Vector2 CenterMm, Direction Facing, Vector2[] CornersMm, IReadOnlyList<GridPosition> Cells, Vector2 HeadMm);

/// <summary>
/// Mode « orienter vers une case » (LOT-1T v1.1, §5), pour le dessin : unité sélectionnée à tourner, et orientation que
/// <see cref="BattleRules.DirectionToward"/> donne de sa case à la case survolée (<c>null</c> sans case survolée, ou sur
/// sa propre case). Simple aperçu : le coût, le sens et les refus restent ceux du moteur, au clic.
/// </summary>
internal readonly record struct OrientMark(UnitId Unit, Direction? Facing);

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
/// Style de la figure peinte d'une unité (LOT-1T v1.1, §3) : il dit l'état, la posture n'en change que la silhouette
/// (couchée ou dressée). Simple présentation de l'état et de la posture de la vue : aucune règle n'en dépend.
/// </summary>
internal enum FigureStyle
{
    /// <summary>Consciente, debout ou à genou : couleur du camp, tête crème, nez du côté de la face.</summary>
    Upright,

    /// <summary>Consciente et couchée (couché volontaire) : même peinture que debout, silhouette couchée.</summary>
    Prone,

    /// <summary>Inconsciente : couleur du camp à demi perdue, tête crème éteinte, sans nez, marque « z ».</summary>
    Unconscious,

    /// <summary>Morte : couleur de corps du camp (perte de la couleur), tête grise, sans nez, figure barrée d'une croix.</summary>
    Dead,
}

/// <summary>Marque peinte sur la figure d'un corps : aucune, « z » (inconscient), croix (mort).</summary>
internal enum FigureMark
{
    None,
    Asleep,
    Struck,
}

/// <summary>
/// Figure peinte d'une unité, relevée par la routine même qui la peint : style, couleur du corps (faces), couleur de la
/// tête, présence du nez, marque, et hauteur du sommet peint et de la silhouette de ciblage, en millimètres (les deux
/// valent la hauteur du volume de la vue) ; centre de la tête peinte (x vers l'est et y vers le sud dans le repère du
/// plateau, centre de la case (c, l) en ((c + ½)·W, (l + ½)·W), z hauteur au-dessus du sol) et son rayon, en millimètres
/// (LOT-1T v1.1, §4).
/// </summary>
internal readonly record struct PaintedFigure(
    FigureStyle Style, Color Body, Color Head, bool Nose, FigureMark Mark, float TopMm, float TargetTopMm, Vector3 HeadMm, float HeadRadiusMm);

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
/// emprise (H1, H2, H3 de la bataille principale), un couché, étendu sur deux cases, ou un mur long d'une case, il peut
/// se tromper quand deux volumes voisins se recouvrent à l'écran : limite acceptée par le cadrage. Curseur tactique
/// (correctif ergonomique du lot 1S) :
/// la case ciblée reçoit un voile et un contour cerné d'encre sur son losange au sol, une boîte filaire qui entoure
/// l'unité visée, et ses coordonnées dans un cartouche ; la sélection garde sa seule boîte jaune pur et l'identifiant de
/// l'unité sélectionnée s'écrit dans ce jaune. Rien de cela ne dépend d'une unité cachée. Le survol garde une tolérance
/// de quelques pixels (<see cref="StablePickAt"/>), au-dessus du sol nu seulement : sur une silhouette, la cible est
/// exactement celle de la règle à trois niveaux. Mode de ciblage du terrain (<see cref="TargetingMode.Terrain"/>,
/// accessibilité des cases masquées, lot 1S) : aucune silhouette ne compte, la case est celle du sol sous le pointeur,
/// avec la même tolérance partout ; toute unité dessinée devant la case ciblée qui la masque (centre, milieux des
/// demi-diagonales ou sommets du losange), soldats du Joueur compris, est peinte atténuée, et le mode est mentionné en
/// haut à droite du plateau. Mode « orienter vers une case » (LOT-1T v1.1, §5 ; <see cref="BoardFrame.Orient"/>) : le
/// curseur de la case survolée (voile, contour, boîte filaire, cartouche) passe de la teinte du curseur à celle du mode
/// (<see cref="OrientColor"/>), le cartouche ajoute l'orientation visée, et une flèche, tracée au sol et peinte
/// au-dessus des volumes, part du centre de la case de l'unité dans cette orientation ; la scène ne passe alors pas de
/// zone atteignable. Œil (LOT-1T v1.1, §4) : le secteur du champ de vision part de la position d'observation que le
/// moteur donne (<see cref="BattleRules.ObservationPoint"/>), et la tête d'une unité couchée est peinte centrée sur elle
/// quand la vue la donne. Ancrage du couché (décision du propriétaire du 12 décembre 2026) : le corps, son emprise
/// peinte, sa silhouette de ciblage, son cadre de sélection et sa profondeur de tri se placent autour du centre du
/// volume que le moteur donne (<see cref="BattleRules.BodyCenter"/>), 750 mm derrière le centre de la case pour un
/// couché ; la case de l'unité, celle qui la désigne, reste sa case de référence. Le curseur et le cadre de sélection
/// mettent en évidence les deux cases d'un couché (<see cref="BattleRules.UnitCells"/>), chacun avec sa présentation.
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

    /// <summary>
    /// Teinte du mode « orienter vers une case » (LOT-1T v1.1, §5) : un cyan clair, propre au mode, distinct du jaune du
    /// curseur et de la sélection, de l'ambre du champ de vision, du vert de la zone, du rose de la trace et du bleu du
    /// camp Neutre (plus vert et plus clair). Case survolée, flèche de l'orientation visée, bouton et consigne du mode.
    /// Valeur de présentation, à juger à l'écran.
    /// </summary>
    internal static readonly Color OrientColor = new(0.35f, 0.92f, 0.92f);

    /// <summary>
    /// Teinte de l'aperçu d'un ordre de marche (LOT-1U, M9-C07) : trajet prévu, flèche de l'orientation finale et cartouche
    /// du coût, cernés d'encre ; un blanc bleuté, distinct du vert de la zone, du rose de la trace exécutée, du jaune du
    /// curseur, de l'ambre du champ de vision et du cyan du mode « orienter vers une case ». Valeur de présentation, à
    /// juger à l'écran.
    /// </summary>
    internal static readonly Color PreviewColor = new(0.82f, 0.90f, 1f);

    /// <summary>Teinte du mode tir (LOT-1W) : curseur, trait et cartouche de l'aperçu d'un tir exécutable.</summary>
    internal static readonly Color AimColor = new(1f, 0.55f, 0.15f);

    /// <summary>Teinte d'un tir refusé par le moteur (aperçu) et d'un tir manqué.</summary>
    internal static readonly Color MissColor = new(0.72f, 0.76f, 0.82f);

    /// <summary>Teinte d'un tir au but.</summary>
    internal static readonly Color HitColor = new(1f, 0.30f, 0.12f);

    /// <summary>Contour en tirets d'un ennemi connu par la seule mémoire (M8-C16) : lilas, distinct des autres marques.</summary>
    internal static readonly Color MemoryColor = new(0.80f, 0.62f, 1f);

    private const float MemoryLineWidth = 3f;
    private const float MemoryInkWidth = 6f;
    private const float MemoryDash = 7f;

    // Tirs restitués (LOT-1W-T4a-R1) : tirets d'une riposte, pastille du numéro. Valeurs de présentation, à juger à l'écran.
    private const float RiposteDash = 12f;
    private const float BadgeRadius = 10f;
    private const float BadgeSpacing = (2f * BadgeRadius) + 5f;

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

    // Hauteurs, en cases : HAUTEUR_MUR, HAUTEUR_CURSEUR. La dalle de corps de 0,08 case (HAUTEUR_CORPS) est abandonnée
    // (LOT-1T v1.1, §3) : un corps est peint à son volume physique, comme toute unité.
    private const float WallHeightCells = 0.95f;
    private const float CursorHeightCells = 1.00f;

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

    // Tête d'une unité couchée (LOT-1T v1.1, §4) : 150 mm de rayon, centrée sur l'œil du moteur quand la vue le donne ;
    // pour le gabarit couché de 600 × 1 800 × 500, ancré par la tête (décision du 12 décembre 2026 : centre du volume
    // 750 mm derrière le centre de la case, yeux à 350 mm au centre de la case), elle reste dans le volume : 750 + 150 =
    // 900, le bout du corps, et 350 + 150 = 500, son sommet. Sans œil connu (autre camp, unité sans profil), même rayon,
    // au bout du corps du côté de la face, compté depuis le centre du volume, et sous son sommet, ce qui coïncide avec
    // l'œil pour ce gabarit.
    private const float ProneHeadRadiusMm = 150f;

    // Flèche de l'orientation visée en mode « orienter vers une case » : tracée au sol, du centre de la case de l'unité
    // sur 0,9 case, pointe de 0,22 case, trait d'au moins 3 px cerné d'encre. Valeurs de présentation, à juger à l'écran.
    private const float OrientArrowShare = 0.9f;
    private const float OrientArrowHeadShare = 0.22f;

    // Flèche de l'orientation finale de l'aperçu d'un ordre de marche : même tracé, plus courte, pour ne pas déborder de la
    // case d'arrivée.
    private const float PreviewArrowShare = 0.6f;

    // Corps (LOT-1T v1.1, §3 ; direction de Kowlting : « c'est la perte de couleur qui dit la mort »). Inconscient : la
    // couleur de corps du camp reprend 35 % de la couleur du camp (valeur du lot 1R), la tête crème s'éteint vers elle de
    // 45 %. Mort : la couleur de corps seule, la tête grise (la luminance de cette couleur, sans teinte, éclaircie de
    // 25 %). Valeurs de présentation, à juger à l'écran.
    private const float UnconsciousTint = 0.35f;
    private const float UnconsciousHeadDimming = 0.45f;
    private const float DeadHeadLightening = 0.25f;

    // Croix du mort : sur le dessus du buste, de l'arrière jusqu'à la tête, à 70 % de la largeur ; trait d'encre.
    private const float StruckAcrossShare = 0.7f;
    private const float StruckRearShare = 0.8f;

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
    /// Texte du cartouche de l'aperçu d'un ordre de marche peint par le dernier <see cref="Draw"/> (<see cref="PreviewLines"/>,
    /// lignes jointes), ou chaîne vide sans aperçu.
    /// </summary>
    internal string LastPreviewText { get; private set; } = string.Empty;

    /// <summary>Cases du trait du trajet prévu peint par le dernier <see cref="Draw"/> (celles de <c>WalkPreview.Route</c>) ; vide sans aperçu.</summary>
    internal IReadOnlyList<GridPosition> LastPreviewRoute { get; private set; } = [];

    /// <summary>
    /// Direction de la flèche d'orientation finale peinte à la case d'arrivée par le dernier <see cref="Draw"/>, mesurée de
    /// sa base à sa pointe (vecteur unité), et orientation qu'elle figure ; <c>null</c> sans aperçu.
    /// </summary>
    internal (Direction Facing, Vector2 Arrow)? LastPreviewArrow { get; private set; }

    /// <summary>Point de la silhouette d'une unité où un tir s'ancre : sa poitrine, aux trois quarts de sa hauteur, à l'aplomb du centre de son volume.</summary>
    private Vector2 ChestOf(KnownUnit unit) => Projection.Project(BodyCenterMm(unit), TopMm(unit) * 0.75f);

    /// <summary>
    /// Tirs restitués de la dernière commande (LOT-1W) dont le trait a été peint, relevé du dernier dessin pour le contrôle fumée ;
    /// <c>Rank</c> : rang du tir, porté par la pastille en <c>Badge</c> ; <c>Dashed</c> : trait en tirets, celui d'une riposte.
    /// </summary>
    internal IReadOnlyList<(UnitId Shooter, UnitId Target, ShotKind Kind, Vector2 From, Vector2 To, Color Line, int Rank, bool Dashed, Vector2 Badge)> LastShots => _shots;

    private readonly List<(UnitId Shooter, UnitId Target, ShotKind Kind, Vector2 From, Vector2 To, Color Line, int Rank, bool Dashed, Vector2 Badge)> _shots = [];

    /// <summary>Cartouches des tirs peints au dernier dessin, un par cible : ses lignes et son rectangle ; relevé pour le contrôle fumée.</summary>
    internal IReadOnlyList<(UnitId Target, string Text, Rect2 Box)> LastShotCards => _shotCards;

    private readonly List<(UnitId Target, string Text, Rect2 Box)> _shotCards = [];

    /// <summary>Aperçu du tir peint au dernier dessin (tireur, cible, tir exécutable, lignes), ou <c>null</c> : relevé pour le contrôle fumée.</summary>
    internal (UnitId Shooter, UnitId Target, bool Valid, string Text)? LastAim { get; private set; }

    /// <summary>
    /// Tirs de la dernière commande, restitués de façon provisoire et sobre, numérotés dans l'ordre de leur résolution
    /// (LOT-1W-T4a-R1). Un trait du tireur à la cible, jaune pour le Joueur et cramoisi pour un Hostile, cerné d'encre : plein
    /// pour un tir, en tirets pour une riposte ; dessus, une pastille porte son numéro. Sur la cible, une étoile rouge-orangé pour
    /// un coup au but, un anneau gris barré pour un tir manqué, et un cartouche qui nomme chaque tir reçu
    /// (<see cref="PaintShotCards"/>). Le corps couché d'un mort est celui que la vue du Joueur dessine déjà. Un tireur ou une
    /// cible qui n'est pas dans la vue du Joueur n'est pas dessiné : aucune position n'est devinée. Aucune règle ni aucun
    /// résultat n'est calculé ici.
    /// </summary>
    private void PaintShots(CanvasItem canvas, Font font, BoardFrame frame)
    {
        _shots.Clear();
        _shotCards.Clear();
        IReadOnlyList<ShotMark> marks = frame.Shots ?? [];
        float width = Mathf.Max(3f, Projection.CellPixels * 0.04f);
        float radius = Mathf.Max(11f, Projection.CellPixels * 0.18f);
        for (int index = 0; index < marks.Count; index++)
        {
            ShotMark mark = marks[index];
            if (frame.Units.FirstOrDefault(unit => unit.Id == mark.Shooter) is not { } shooter
                || frame.Units.FirstOrDefault(unit => unit.Id == mark.Target) is not { } target)
            {
                continue;
            }

            // Tirs échangés par les deux mêmes unités : traits parallèles, rangés dans l'ordre des tirs de part et d'autre de
            // l'axe commun, pour qu'aucun n'en couvre un autre. L'axe a un sens fixe, quel que soit le tireur.
            Vector2 from = ChestOf(shooter);
            Vector2 to = ChestOf(target);
            bool forward = mark.Shooter.CompareTo(mark.Target) < 0;
            Vector2 axis = forward ? to - from : from - to;
            List<int> between = Enumerable.Range(0, marks.Count).Where(other => SamePair(marks[other], mark)).ToList();
            Vector2 aside = axis.Normalized().Orthogonal() * (between.IndexOf(index) - ((between.Count - 1) / 2f)) * (width + 7f);
            from += aside;
            to += aside;

            Color line = mark.ByPlayer ? PlayerColor : HostileColor;
            if (mark.Riposte)
            {
                canvas.DrawDashedLine(from, to, InkColor, width + 4f, RiposteDash, antialiased: true);
                canvas.DrawDashedLine(from, to, line, width, RiposteDash, antialiased: true);
            }
            else
            {
                canvas.DrawLine(from, to, InkColor, width + 4f, antialiased: true);
                canvas.DrawLine(from, to, line, width, antialiased: true);
            }

            if (mark.Kind == ShotKind.Miss)
            {
                canvas.DrawArc(to, radius, 0f, Mathf.Tau, 24, InkColor, 6f, antialiased: true);
                canvas.DrawArc(to, radius, 0f, Mathf.Tau, 24, MissColor, 3f, antialiased: true);
                foreach (float sign in new[] { -1f, 1f })
                {
                    Vector2 a = to + (new Vector2(-1f, -sign) * radius * 0.6f);
                    Vector2 b = to + (new Vector2(1f, sign) * radius * 0.6f);
                    canvas.DrawLine(a, b, InkColor, 6f, antialiased: true);
                    canvas.DrawLine(a, b, MissColor, 3f, antialiased: true);
                }
            }
            else
            {
                Vector2[] star = Enumerable.Range(0, 16)
                    .Select(point => to + (Vector2.FromAngle((point * Mathf.Tau / 16f) - (Mathf.Pi / 2f)) * (point % 2 == 0 ? radius * 1.25f : radius * 0.55f)))
                    .ToArray();
                canvas.DrawColoredPolygon(star, HitColor);
                canvas.DrawPolyline([.. star, star[0]], InkColor, 2.5f, antialiased: true);
            }

            // Pastilles réparties le long de l'axe, du premier au dernier tir ; celle qui en toucherait une autre glisse sur son
            // trait vers la place libre la plus proche, à défaut la plus dégagée (unités voisines, trait trop court).
            float share = 0.2f + (0.6f * (index + 0.5f) / marks.Count);
            Vector2 badge = Enumerable.Range(0, 41)
                .Select(step => share + ((step + 1) / 2 * (step % 2 == 0 ? 0.02f : -0.02f)))
                .Where(at => at is >= 0.1f and <= 0.9f)
                .Select(at => from.Lerp(to, forward ? at : 1f - at))
                .MaxBy(at => Mathf.Min(BadgeSpacing, _shots.Select(shot => shot.Badge.DistanceTo(at)).DefaultIfEmpty(BadgeSpacing).Min()));
            _shots.Add((mark.Shooter, mark.Target, mark.Kind, from, to, line, index + 1, mark.Riposte, badge));
        }

        // Pastilles après tous les traits, pour qu'aucun ne les couvre.
        foreach (var shot in _shots)
        {
            canvas.DrawCircle(shot.Badge, BadgeRadius + 2f, InkColor);
            canvas.DrawCircle(shot.Badge, BadgeRadius, shot.Line);
            string rank = shot.Rank.ToString(CultureInfo.InvariantCulture);
            float rankWidth = font.GetStringSize(rank, HorizontalAlignment.Left, -1f, CursorTagFontSize).X;
            Vector2 at = shot.Badge + new Vector2(-rankWidth / 2f, (font.GetAscent(CursorTagFontSize) - font.GetDescent(CursorTagFontSize)) / 2f);
            canvas.DrawStringOutline(font, at, rank, HorizontalAlignment.Left, -1f, CursorTagFontSize, 4, InkColor);
            canvas.DrawString(font, at, rank, HorizontalAlignment.Left, -1f, CursorTagFontSize, TextColor);
        }

        PaintShotCards(canvas, font, frame, marks, radius);
    }

    private static bool SamePair(ShotMark first, ShotMark second) =>
        (first.Shooter == second.Shooter && first.Target == second.Target) || (first.Shooter == second.Target && first.Target == second.Shooter);

    /// <summary>
    /// Cartouche de chaque cible : une ligne par tir reçu, « 2. Riposte H3 → P4, manqué », dans l'ordre des numéros, de la teinte
    /// de son issue. Quatre places sont essayées : du côté opposé aux tireurs, au-dessus de son nom, de l'autre côté, sous la case.
    /// La première qui couvre le moins est retenue, un autre cartouche et l'étiquette de survol pesant plus qu'une pastille ou
    /// qu'un nom d'unité. Toutes sont ramenées dans la surface du plateau, sous le message en haut à gauche.
    /// </summary>
    private void PaintShotCards(CanvasItem canvas, Font font, BoardFrame frame, IReadOnlyList<ShotMark> marks, float radius)
    {
        const float Padding = 5f;
        const float LineHeight = 21f;
        const float NameWidth = 32f;
        const float NameHeight = 32f;
        const int Size = LabelFontSize;
        float top = Mathf.Max(frame.AreaPosition.Y, frame.MessageBottom + 4f);
        Rect2 area = new(frame.AreaPosition.X, top, frame.AreaSize.X, frame.AreaPosition.Y + frame.AreaSize.Y - top);
        Rect2? hovered = frame.Hovered is GridPosition cell ? DetailOf(font, frame, cell)?.Box : null;
        Rect2[] names = [.. frame.Units.Select(unit => Projection.Project(BodyCenterMm(unit), TopMm(unit)))
            .Select(top => new Rect2(top.X - (NameWidth / 2f), top.Y - NameHeight, NameWidth, NameHeight))];
        foreach (var received in marks.Select((mark, index) => (Mark: mark, Rank: index + 1)).GroupBy(entry => entry.Mark.Target))
        {
            if (frame.Units.FirstOrDefault(unit => unit.Id == received.Key) is not { } target)
            {
                continue;
            }

            string[] lines = [.. received.Select(entry =>
                $"{entry.Rank}. {(entry.Mark.Riposte ? "Riposte" : "Tir")} {entry.Mark.Shooter} → {entry.Mark.Target}, {entry.Mark.Text}")];
            var size = new Vector2(
                lines.Max(text => font.GetStringSize(text, HorizontalAlignment.Left, -1f, Size).X) + (2f * Padding),
                (lines.Length * LineHeight) + (2f * Padding));
            Vector2 chest = ChestOf(target);
            float[] shooters = [.. frame.Units.Where(unit => received.Any(entry => entry.Mark.Shooter == unit.Id)).Select(unit => ChestOf(unit).X)];
            bool toTheRight = shooters.Length == 0 || shooters.Average() <= chest.X;
            var right = new Vector2(chest.X + radius + 8f, chest.Y - 12f);
            var left = new Vector2(chest.X - radius - 8f - size.X, chest.Y - 12f);
            Vector2 above = Projection.Project(BodyCenterMm(target), TopMm(target)) - new Vector2(size.X - (NameWidth / 2f), size.Y + NameHeight);
            Vector2 below = CellPolygon(target.Position, 0f).MaxBy(corner => corner.Y) + new Vector2(-size.X / 2f, 6f);
            Vector2[] places = [toTheRight ? right : left, above, toTheRight ? left : right, below];
            Rect2 box = places.Select(place => new Rect2(Inside(place), size))
                .MinBy(place => names.Count(name => name.Intersects(place)) + _shots.Count(shot => place.HasPoint(shot.Badge))
                    + (100 * _shotCards.Count(card => card.Box.Intersects(place))) + (hovered is { } label && label.Intersects(place) ? 100 : 0));

            canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.88f));
            canvas.DrawRect(box, TextColor, filled: false, width: 1.5f);
            int row = 0;
            foreach (var entry in received)
            {
                canvas.DrawString(font, box.Position + new Vector2(Padding, Padding + font.GetAscent(Size) + (row * LineHeight)), lines[row],
                    HorizontalAlignment.Left, -1f, Size, entry.Mark.Kind == ShotKind.Miss ? MissColor : HitColor);
                row++;
            }

            _shotCards.Add((received.Key, string.Join("\n", lines), box));

            Vector2 Inside(Vector2 corner) => new(
                Mathf.Clamp(corner.X, area.Position.X, Mathf.Max(area.Position.X, area.End.X - size.X)),
                Mathf.Clamp(corner.Y, area.Position.Y, Mathf.Max(area.Position.Y, area.End.Y - size.Y)));
        }
    }

    /// <summary>
    /// Aperçu du tir sur l'ennemi survolé, en mode tir (LOT-1W) : trait pointillé du tireur à la cible, orange si le moteur
    /// exécuterait le tir, gris sinon, et cartouche de la cible (chance, exposition, coût, ou refus), toutes valeurs lues dans
    /// <see cref="AimMark"/>, donc dans <see cref="ShotPreview"/>.
    /// </summary>
    private void PaintAim(CanvasItem canvas, Font font, BoardFrame frame)
    {
        LastAim = null;
        if (frame.Aim is not { } aim
            || frame.Units.FirstOrDefault(unit => unit.Id == aim.Shooter) is not { } shooter
            || frame.Units.FirstOrDefault(unit => unit.Id == aim.Target) is not { } target)
        {
            return;
        }

        Color color = aim.Valid ? AimColor : MissColor;
        Vector2 from = ChestOf(shooter);
        Vector2 to = ChestOf(target);
        float width = Mathf.Max(2.5f, Projection.CellPixels * 0.03f);

        // Un tir déjà restitué entre les deux unités garde son trait seul : les pointillés de l'aperçu le feraient prendre pour
        // une riposte (LOT-1W-T4a-R1). Le cartouche de l'aperçu reste.
        if (!_shots.Any(shot => (shot.Shooter == aim.Shooter && shot.Target == aim.Target) || (shot.Shooter == aim.Target && shot.Target == aim.Shooter)))
        {
            canvas.DrawDashedLine(from, to, InkColor, width + 3f, width * 3f);
            canvas.DrawDashedLine(from, to, color, width, width * 3f);
        }

        const float Padding = 5f;
        const float LineHeight = 20f;
        float textWidth = aim.Lines.Max(text => font.GetStringSize(text, HorizontalAlignment.Left, -1f, CursorTagFontSize + 1).X);
        var size = new Vector2(textWidth + (2f * Padding), (aim.Lines.Count * LineHeight) + (2f * Padding));
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;

        // Sous le losange de la case de la cible et sous le cartouche des coordonnées, comme celui de l'aperçu d'une marche ;
        // au-dessus du losange si la place manque en bas.
        Vector2[] diamond = CellPolygon(target.Position, 0f);
        Vector2 bottom = diamond.OrderByDescending(corner => corner.Y).First();
        float tagHeight = font.GetStringSize(target.Position.ToString(), HorizontalAlignment.Left, -1f, CursorTagFontSize).Y + (2f * Padding);
        float below = bottom.Y + 6f + tagHeight + 4f;
        float above = diamond.Min(corner => corner.Y) - size.Y - 6f;
        var anchor = new Vector2(
            Mathf.Clamp(bottom.X - (size.X / 2f), frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - size.X)),
            Mathf.Clamp(below + size.Y <= areaEnd.Y ? below : above, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - size.Y)));
        canvas.DrawRect(new Rect2(anchor, size), new Color(0f, 0f, 0f, 0.88f));
        canvas.DrawRect(new Rect2(anchor, size), color, filled: false, width: 1.5f);
        for (int index = 0; index < aim.Lines.Count; index++)
        {
            canvas.DrawString(font, anchor + new Vector2(Padding, Padding + font.GetAscent(CursorTagFontSize + 1) + (index * LineHeight)), aim.Lines[index],
                HorizontalAlignment.Left, -1f, CursorTagFontSize + 1, index == 0 ? color : TextColor);
        }

        LastAim = (aim.Shooter, aim.Target, aim.Valid, string.Join("\n", aim.Lines));
    }

    /// <summary>
    /// Volume final prévu d'un couché qui rampe (U2), tel que le dernier <see cref="Draw"/> l'a peint : centre du volume
    /// (<c>WalkPreview.FinalBodyCenter</c>, repère du plateau, en millimètres), orientation, sommets de l'emprise, case de la
    /// tête puis des jambes soulignées (<c>WalkPreview.FinalCells</c>) et centre de la tête peinte à la face ; <c>null</c> sans
    /// aperçu de reptation (la marche et la marche basse ne dessinent aucun volume).
    /// </summary>
    internal CrawlVolumeMark? LastPreviewVolume { get; private set; }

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

    /// <summary>
    /// Cases mises en évidence par le curseur au dernier <see cref="Draw"/> (voile, contour et boîte filaire de chacune),
    /// la case ciblée d'abord, puis les autres cases des unités qu'elle désigne (<see cref="CursorCells"/> : la case arrière
    /// d'un couché) ; vide sans case ciblée.
    /// </summary>
    internal IReadOnlyList<GridPosition> LastCursorCells { get; private set; } = [];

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

    /// <summary>Unités peintes avec le contour de la mémoire au dernier dessin (contrôle fumée).</summary>
    internal IReadOnlyCollection<UnitId> LastMemoryContours => _memoryContours;

    private readonly HashSet<UnitId> _memoryContours = [];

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
    /// Figure de chaque unité peinte par le dernier <see cref="Draw"/> (LOT-1T v1.1, §3) : style (couché volontaire,
    /// inconscient, mort…), couleurs, nez, marque, hauteurs peinte et de ciblage ; relevée par la routine qui la peint.
    /// </summary>
    internal IReadOnlyDictionary<UnitId, PaintedFigure> LastUnitFigures => _unitFigures;

    /// <summary>
    /// Emprise au sol de la boîte de sélection peinte par le dernier <see cref="Draw"/>, en millimètres : les quatre sommets
    /// mêmes qui la peignent ; <c>null</c> sans sélection.
    /// </summary>
    internal Vector2[]? LastSelectionFootprint { get; private set; }

    /// <summary>
    /// Cases que le cadre de sélection peint par le dernier <see cref="Draw"/> met en évidence, chacune par une boîte jaune
    /// pur posée sur la case : les deux cases d'un couché sélectionné (<see cref="BattleRules.UnitCells"/>, ancrage du
    /// couché) ; vide sans sélection, ou pour une unité d'une seule case, que sa seule boîte entoure.
    /// </summary>
    internal IReadOnlyList<GridPosition> LastSelectionCells => _selectionCells;

    /// <summary>
    /// Sommet du secteur du champ de vision peint par le dernier <see cref="Draw"/>, au sol, en millimètres, dans le
    /// repère du plateau : le point d'où partent ses bords, à l'aplomb de l'œil que le moteur donne (LOT-1T v1.1, §4) ;
    /// <c>null</c> s'il n'est pas peint.
    /// </summary>
    internal Vector2? LastFieldOfViewApexMm { get; private set; }

    /// <summary>
    /// Champ de vision peint au sol par le dernier <see cref="Draw"/>, mesuré sur les points mêmes de son arc : unité,
    /// axe (du sommet du secteur vers le milieu de l'arc, vecteur unité au sol, x vers l'est, y vers le sud), ouverture
    /// en degrés, rayon en millimètres et nombre de morceaux du secteur découpé aux bords de la carte ; <c>null</c> s'il
    /// n'est pas peint.
    /// </summary>
    internal (UnitId Unit, Vector2 Axis, float SpanDegrees, float RadiusMm, int Pieces)? LastFieldOfView { get; private set; }

    /// <summary>
    /// Aperçu du mode « orienter vers une case » peint par le dernier <see cref="Draw"/> (LOT-1T v1.1, §5) : unité,
    /// orientation visée (<c>null</c> : aucune flèche, sans case survolée ou sur sa propre case) et direction de la flèche
    /// peinte au sol, mesurée de sa base à sa pointe (vecteur unité ; nul sans flèche) ; <c>null</c> hors du mode.
    /// </summary>
    internal (UnitId Unit, Direction? Facing, Vector2 Arrow)? LastOrientPreview { get; private set; }

    /// <summary>Unités marquées du repère de découverte par le dernier <see cref="Draw"/>.</summary>
    internal IReadOnlyCollection<UnitId> LastSpotted => _spotted;

    private readonly List<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> _obstacles = [];

    private readonly List<UnitId> _spotted = [];

    private readonly List<(Vector2[] Polygon, Color Color, float Width)> _cursorMarks = [];

    private readonly List<GridPosition> _selectionCells = [];

    private readonly Dictionary<UnitId, Color> _labelColors = [];

    private readonly Dictionary<UnitId, (float Face, float Line)> _unitAlphas = [];

    private readonly Dictionary<UnitId, (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)> _unitShapes = [];

    private readonly Dictionary<UnitId, Vector2[]> _unitFootprints = [];

    private readonly Dictionary<UnitId, PaintedFigure> _unitFigures = [];

    /// <summary>
    /// Centres de volume déjà donnés par le moteur (<see cref="BodyCenterMm"/>), par case, orientation et décalage, seuls
    /// paramètres de <see cref="BattleRules.BodyCenter"/> pour la largeur de case du plateau : le calcul exact du moteur,
    /// en rationnels, est trop lent pour être refait pour chaque unité à chaque mouvement du pointeur (mesuré au contrôle
    /// fumée : la sonde du curseur passait de 21 à 73 s).
    /// </summary>
    private readonly Dictionary<(GridPosition Cell, Direction Facing, int OffsetMm), Vector2> _bodyCenters = [];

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
    internal GridPosition? PickAt(IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, TargetingMode mode, bool shooting = false) =>
        TargetAt(units, map, screen, mode, shooting).Cell;

    /// <summary>
    /// Cible de <see cref="PickAt"/> et unité dont la silhouette la retient : <c>null</c> quand c'est le sol (ou hors de
    /// la carte), donc toujours en mode terrain.
    /// </summary>
    internal (GridPosition? Cell, KnownUnit? Unit) TargetAt(
        IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, TargetingMode mode, bool shooting = false) =>
        TargetAmong(Silhouettes(units, mode, shooting), map, screen);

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
    internal GridPosition? StablePickAt(
        IReadOnlyList<KnownUnit> units, TacticalMap map, Vector2 screen, GridPosition? kept, TargetingMode mode, bool shooting = false)
    {
        List<(KnownUnit Unit, Vector2[] Hull, (int, float, int, int) Key)> silhouettes = Silhouettes(units, mode, shooting);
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
    private List<(KnownUnit Unit, Vector2[] Hull, (int, float, int, int) Key)> Silhouettes(
        IReadOnlyList<KnownUnit> units, TargetingMode mode, bool shooting = false) =>
        mode == TargetingMode.Terrain
            ? []
            : units.Select((unit, index) => (unit, Silhouette(unit),
                (ClickPriority(unit, shooting), Projection.Depth(BodyCenterMm(unit)), (int)UnitRank(unit), index)))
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
        targets.AddRange(frame.Units.SelectMany(UnitTargets));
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
            targets.AddRange(UnitTargets(chosen));
        }

        bool terrain = frame.Targeting == TargetingMode.Terrain;
        List<(float Depth, Vector2[] Points)> outlined = terrain ? HoveredTarget(frame, withCorners: true) : [];
        return frame.Units
            .Where(unit =>
            {
                float depth = Projection.Depth(BodyCenterMm(unit));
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

    /// <summary>
    /// Points d'une unité : l'axe du centre de son volume (<see cref="BodyCenterMm"/>), au quart, à 0,6 et à 0,9 de son
    /// sommet dessiné ; pour une unité dont le volume est décalé (couché ancré, étendu sur deux cases), aussi l'axe du
    /// centre de sa case, où est sa tête, chacun à sa profondeur : un volume placé devant l'un ou l'autre est atténué.
    /// </summary>
    private IEnumerable<(float Depth, Vector2[] Points)> UnitTargets(KnownUnit unit)
    {
        Vector2[] axes = unit.ForwardOffsetMm == 0 ? [BodyCenterMm(unit)] : [BodyCenterMm(unit), Projection.CellCenterMm(unit.Position)];
        float top = TopMm(unit);
        return axes.Select(ground => (Projection.Depth(ground),
            new[] { Projection.Project(ground, top * 0.25f), Projection.Project(ground, top * 0.6f), Projection.Project(ground, top * 0.9f) }));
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
        // placés devant elle (correctif ergonomique du lot 1S) ; dans la teinte du mode « orienter vers une case » quand il
        // est actif (LOT-1T v1.1, §5). Un couché désigné par sa case met en évidence ses deux cases, de la même façon
        // (ancrage du couché) : les voiles d'abord, puis les contours, pour que l'arête commune reste cernée.
        _cursorMarks.Clear();
        Color cursor = CursorColor(frame);
        List<GridPosition> cursorCells = CursorCells(frame);
        List<Vector2[]> diamonds = cursorCells.Select(cell => CellPolygon(cell, 0f)).ToList();
        diamonds.ForEach(diamond => CursorMark(canvas, diamond, cursor with { A = CursorVeilAlpha }, 0f));
        diamonds.ForEach(diamond => CursorMark(canvas, diamond, InkColor, CursorInkWidth));
        diamonds.ForEach(diamond => CursorMark(canvas, diamond, cursor, CursorOutlineWidth));
        LastCursorCells = cursorCells;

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
        _unitFigures.Clear();
        LastSelectionBoxed = null;
        LastSelectionBoxColor = null;
        LastSelectionFootprint = null;
        _selectionCells.Clear();
        _memoryContours.Clear();
        for (int index = 0; index < frame.Units.Count; index++)
        {
            KnownUnit unit = frame.Units[index];
            float depth = Projection.Depth(BodyCenterMm(unit));
            bool fades = fading.Contains(unit.Id);
            Action paintUnit = () =>
            {
                float faceAlpha = fades ? MaskingFaceAlpha : 1f;
                float lineAlpha = fades ? MaskingLineAlpha : 1f;
                PaintUnit(canvas, unit, faceAlpha, lineAlpha);
                if (unit.KnownFromMemoryOnly)
                {
                    PaintMemoryContour(canvas, unit, lineAlpha);
                }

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

                // Ancrage du couché : le cadre de sélection met aussi en évidence chacune des deux cases d'un couché, par
                // la même boîte jaune pur, à la même hauteur, posée sur la case comme la boîte du curseur ; ni voile, ni
                // contour, ni coordonnées, réservés au ciblage. Une unité d'une seule case garde sa seule boîte.
                IReadOnlyList<GridPosition> cells = BattleRules.UnitCells(unit);
                foreach (GridPosition cell in cells.Count > 1 ? cells.Where(map.Contains) : [])
                {
                    Action paintCell = () =>
                    {
                        PaintWireBox(canvas, CellSquare(cell), unit.HeightMm * SelectionHeightShare, SelectionColor);
                        _selectionCells.Add(cell);
                    };
                    items.Add((Projection.Depth(Projection.CellCenterMm(cell)), (int)Rank.Selection, index, paintCell));
                }
            }
        }

        // Boîte filaire du curseur sur chaque case mise en évidence, de la hauteur que donne la case ciblée.
        LastCursorHeightMm = 0f;
        LastCursorBoxColor = null;
        if (frame.Hovered is GridPosition hoveredCell)
        {
            float cursorHeight = CursorHeightMm(frame.Units, hoveredCell);
            foreach (GridPosition boxed in cursorCells)
            {
                Action paintCursorBox = () =>
                {
                    PaintWireBox(canvas, CellSquare(boxed), cursorHeight, cursor);
                    LastCursorHeightMm = cursorHeight;
                    LastCursorBoxColor = cursor;
                };
                items.Add((Projection.Depth(Projection.CellCenterMm(boxed)), (int)Rank.Hover, 0, paintCursorBox));
            }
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
            Vector2 top = Projection.Project(BodyCenterMm(unit), TopMm(unit));
            string text = frame.Debug ? $"{unit.Id} {ConditionMark(unit.Condition)} {PostureMark(unit.Posture)}" : unit.Id.ToString();
            _labelColors[unit.Id] = DrawOutlinedText(canvas, font, top + new Vector2(0f, -8f), text, LabelFontSize, unit.Id == frame.Selected ? SelectionColor : null);
        }

        // 4 bis. Repère de découverte (MEC-0007) sur chaque unité dessinée que la dernière action a fait repérer par la vue.
        _spotted.Clear();
        foreach (KnownUnit unit in frame.Units.Where(unit => frame.Spotted?.Contains(unit.Id) == true))
        {
            PaintSpotted(canvas, font, Projection.Project(BodyCenterMm(unit), TopMm(unit)) + new Vector2(0f, -36f), unit.Side);
            _spotted.Add(unit.Id);
        }

        // 4 ter. Mode « orienter vers une case » : flèche de l'orientation visée, tracée au sol mais peinte au-dessus de
        // tout, comme le cartouche : sous les volumes, un mur placé devant (la clôture de la touche 0, dans la vue de
        // départ) la cachait presque entière.
        LastOrientPreview = frame.Orient is { } orient ? PaintOrientArrow(canvas, frame, orient) : null;
        LastCursorText = frame.Hovered is GridPosition tagged ? DrawCursorTag(canvas, font, frame, tagged) : string.Empty;
        PaintPreview(canvas, font, frame);
        PaintShots(canvas, font, frame);
        PaintAim(canvas, font, frame);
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
    /// Teinte du curseur de la case ciblée : celle du mode « orienter vers une case » quand il est actif, sinon la teinte
    /// du curseur.
    /// </summary>
    private static Color CursorColor(BoardFrame frame) => frame.Orient is not null ? OrientColor : frame.Shooting ? AimColor : HoverColor;

    /// <summary>
    /// Flèche de l'orientation visée en mode « orienter vers une case » (LOT-1T v1.1, §5) : tracée au sol, du centre de la
    /// case de l'unité (sa case de référence, d'où l'orientation vers la case survolée est calculée, et où se trouve l'œil
    /// d'un couché ancré) dans la direction de <see cref="OrientMark.Facing"/>, dans la teinte du mode cernée d'encre, et
    /// peinte au-dessus des volumes et des unités, avec les étiquettes, pour rester lisible ; aucune flèche sans
    /// orientation visée. Rend l'aperçu peint, mesuré sur la flèche.
    /// </summary>
    private (UnitId, Direction?, Vector2) PaintOrientArrow(CanvasItem canvas, BoardFrame frame, OrientMark orient)
    {
        if (orient.Facing is not Direction facing || frame.Units.FirstOrDefault(unit => unit.Id == orient.Unit) is not { } unit)
        {
            return (orient.Unit, orient.Facing, Vector2.Zero);
        }

        return (orient.Unit, facing, PaintArrow(canvas, unit.Position, facing, OrientArrowShare, OrientColor));
    }

    /// <summary>
    /// Flèche tracée au sol du centre de <paramref name="cell"/> dans la direction <paramref name="facing"/>, sur
    /// <paramref name="lengthShare"/> case, cernée d'encre ; rend sa direction, de sa base à sa pointe (vecteur unité).
    /// </summary>
    private Vector2 PaintArrow(CanvasItem canvas, GridPosition cell, Direction facing, float lengthShare, Color color)
    {
        Vector2 center = Projection.CellCenterMm(cell);
        Vector2 forward = Forward(facing);
        var right = new Vector2(-forward.Y, forward.X);
        float length = Projection.CellWidthMm * lengthShare;
        float head = Projection.CellWidthMm * OrientArrowHeadShare;
        Vector2 tip = center + (forward * length);
        Vector2 neck = tip - (forward * head);
        float width = Mathf.Max(3f, Projection.CellPixels * 0.05f);
        Vector2[] point = [Projection.Project(tip), Projection.Project(neck + (right * head * 0.6f)), Projection.Project(neck - (right * head * 0.6f))];
        canvas.DrawLine(Projection.Project(center), Projection.Project(neck), InkColor, width + 4f, antialiased: true);
        canvas.DrawPolyline([.. point, point[0]], InkColor, 4f, antialiased: true);
        canvas.DrawLine(Projection.Project(center), Projection.Project(neck), color, width, antialiased: true);
        canvas.DrawColoredPolygon(point, color);
        return (tip - center).Normalized();
    }

    /// <summary>
    /// Lignes du cartouche de l'aperçu d'un ordre de marche (M9-C07), composées des seuls champs de
    /// <see cref="WalkPreview"/> : mode et posture, nombre de pas, coût, ressources restantes, orientation finale.
    /// </summary>
    internal static string[] PreviewLines(WalkPreview preview) =>
    [
        $"{BattleRules.Label(preview.Mode!.Value)} ({BattleRules.Label(preview.Posture!.Value)}) : {preview.Path!.Steps.Count} pas",
        $"Coût : {preview.Path.Tu} TU, {preview.Path.Energy} énergie",
        $"Restant : {preview.TuRemaining} TU, {preview.EnergyRemaining} énergie",
        $"Orientation finale : {preview.FinalOrientation}{(preview.Mode == LocomotionMode.Crawl ? " (conservée)" : string.Empty)}",
    ];

    /// <summary>
    /// Aperçu d'un ordre de marche vers la case survolée (LOT-1U, M9-C07) : trait du trajet prévu, par les cases de
    /// <c>Route</c> (en « L » pour les diagonales), flèche de l'orientation finale à la case d'arrivée et cartouche du mode,
    /// du coût et des ressources restantes. Tracé comme la flèche du mode « orienter vers une case », au-dessus des
    /// volumes, pour rester lisible derrière un mur ; rien n'est calculé ici, tout vient de <see cref="BoardFrame.Preview"/>.
    /// </summary>
    private void PaintPreview(CanvasItem canvas, Font font, BoardFrame frame)
    {
        LastPreviewText = string.Empty;
        LastPreviewRoute = [];
        LastPreviewArrow = null;
        LastPreviewVolume = null;
        if (frame.Preview is not { Accepted: true, Route.Count: > 1 } preview)
        {
            return;
        }

        // Reptation seulement : volume final du couché, sous le trait, la flèche et le cartouche.
        if (preview.Mode == LocomotionMode.Crawl)
        {
            LastPreviewVolume = PaintCrawlVolume(canvas, frame, preview);
        }

        Vector2[] line = preview.Route.Select(ScreenPointOf).ToArray();
        float width = Mathf.Max(3f, Projection.CellPixels * 0.04f);
        canvas.DrawPolyline(line, InkColor, width + 4f, antialiased: true);
        canvas.DrawPolyline(line, PreviewColor, width, antialiased: true);
        Direction facing = preview.FinalOrientation!.Value;
        LastPreviewArrow = (facing, PaintArrow(canvas, preview.Destination, facing, PreviewArrowShare, PreviewColor));
        LastPreviewRoute = preview.Route;

        // Cartouche : sous celui des coordonnées s'il y tient, sinon au-dessus du losange de la case d'arrivée.
        const float Padding = 5f;
        const float LineHeight = 18f;
        string[] lines = PreviewLines(preview);
        float textWidth = lines.Max(text => font.GetStringSize(text, HorizontalAlignment.Left, -1f, CursorTagFontSize).X);
        var size = new Vector2(textWidth + (2f * Padding), (lines.Length * LineHeight) + (2f * Padding));
        Vector2[] diamond = CellPolygon(preview.Destination, 0f);
        Vector2 bottom = diamond.OrderByDescending(corner => corner.Y).First();
        float tagHeight = font.GetStringSize(preview.Destination.ToString(), HorizontalAlignment.Left, -1f, CursorTagFontSize).Y + (2f * Padding);
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;
        float below = bottom.Y + 6f + tagHeight + 4f;
        float top = below + size.Y <= areaEnd.Y ? below : diamond.Min(corner => corner.Y) - size.Y - 6f;
        var anchor = new Vector2(
            Mathf.Clamp(bottom.X - (size.X / 2f), frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - size.X)),
            Mathf.Clamp(top, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - size.Y)));
        canvas.DrawRect(new Rect2(anchor, size), new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(new Rect2(anchor, size), PreviewColor, filled: false, width: 1.5f);
        for (int index = 0; index < lines.Length; index++)
        {
            canvas.DrawString(font, anchor + new Vector2(Padding, Padding + font.GetAscent(CursorTagFontSize) + (index * LineHeight)), lines[index],
                HorizontalAlignment.Left, -1f, CursorTagFontSize, PreviewColor);
        }

        LastPreviewText = string.Join("\n", lines);
    }

    /// <summary>
    /// Volume final prévu d'un couché qui rampe (U2) : contour filaire du rectangle de l'unité (largeur et profondeur de sa
    /// vue connue, sa posture ne changeant pas) placé au <c>FinalBodyCenter</c> du moteur, orienté selon la
    /// <c>FinalOrientation</c> du moteur, dans la teinte de l'aperçu cernée d'encre ; la face est le bord avant, épaissi, avec le
    /// cercle de la tête (même rayon et même côté que la tête peinte d'un couché) ; les <c>FinalCells</c> sont soulignées par
    /// le contour de leur losange. Rien n'est calculé : centre, orientation et cases viennent du moteur ; seule la conversion
    /// du centre au repère du plateau est celle de <see cref="BodyCenterMm"/>. Rend le relevé, ou <c>null</c> si l'unité ou
    /// l'un des champs manque.
    /// </summary>
    private CrawlVolumeMark? PaintCrawlVolume(CanvasItem canvas, BoardFrame frame, WalkPreview preview)
    {
        if (preview.FinalBodyCenter is not GroundPoint engine || preview.FinalOrientation is not Direction facing
            || frame.Units.FirstOrDefault(unit => unit.Id == preview.Unit) is not { } unit)
        {
            return null;
        }

        float half = Projection.CellWidthMm / 2f;
        var center = new Vector2((float)engine.XMm + half, (float)engine.YMm + half);
        Vector2[] foot = Footprint(center, facing, unit.WidthMm, unit.DepthMm);
        float height = TopMm(unit);

        // Cases du volume, soulignées d'abord : sous le filaire.
        foreach (GridPosition cell in preview.FinalCells)
        {
            Vector2[] diamond = CellPolygon(cell, 0f);
            canvas.DrawPolyline([.. diamond, diamond[0]], InkColor, 5f, antialiased: true);
            canvas.DrawPolyline([.. diamond, diamond[0]], PreviewColor with { A = 0.75f }, 2f, antialiased: true);
        }

        PaintOutlinedWireBox(canvas, foot, height);

        // Face : bord avant épaissi, et tête (cercle) du même rayon et du même côté que celle d'un couché peint.
        Vector2 forward = Forward(facing);
        Vector2 front0 = foot[2];
        Vector2 front1 = foot[3];
        float radius = Mathf.Min(ProneHeadRadiusMm, Mathf.Min(0.45f * Mathf.Min(unit.WidthMm, unit.DepthMm), 0.4f * height));
        Vector2 headGround = center + (forward * Mathf.Max(0f, (unit.DepthMm / 2f) - radius));
        Vector2 a = Projection.Project(front0, height);
        Vector2 b = Projection.Project(front1, height);
        canvas.DrawLine(a, b, InkColor, 7f, antialiased: true);
        canvas.DrawLine(a, b, PreviewColor, 3.5f, antialiased: true);
        Vector2 head = Projection.Project(headGround, Mathf.Max(0f, height - radius));
        float pixels = radius * Projection.PixelsPerMm * HeadScreenShare;
        canvas.DrawArc(head, pixels, 0f, Mathf.Tau, 32, InkColor, 4f, antialiased: true);
        canvas.DrawArc(head, pixels, 0f, Mathf.Tau, 32, PreviewColor, 2f, antialiased: true);
        return new CrawlVolumeMark(center, facing, foot, preview.FinalCells, headGround);
    }

    /// <summary>Boîte filaire de l'aperçu : <see cref="PaintWireBox"/> cernée d'encre, dans la teinte de l'aperçu.</summary>
    private void PaintOutlinedWireBox(CanvasItem canvas, Vector2[] footMm, float heightMm)
    {
        Vector2[] bottom = footMm.Select(point => Projection.Project(point)).ToArray();
        Vector2[] top = footMm.Select(point => Projection.Project(point, heightMm)).ToArray();
        Outline(canvas, bottom, InkColor, 5f);
        Outline(canvas, top, InkColor, 5f);
        for (int index = 0; index < bottom.Length; index++)
        {
            canvas.DrawLine(bottom[index], top[index], InkColor, 5f, antialiased: true);
        }

        PaintWireBox(canvas, footMm, heightMm, PreviewColor);
    }

    /// <summary>
    /// Coordonnées de la case ciblée, « (colonne,ligne) », dans un cartouche noir cerné de la teinte du curseur, centré
    /// sous la pointe basse de son losange au sol, et gardé dans la zone du plateau. En mode « orienter vers une case »,
    /// dans la teinte du mode, suivies de l'orientation visée, par exemple « (5,3) → NE ». Rend le texte peint.
    /// </summary>
    private string DrawCursorTag(CanvasItem canvas, Font font, BoardFrame frame, GridPosition cell)
    {
        const float Padding = 5f;
        Color color = CursorColor(frame);
        string text = frame.Orient is { Facing: Direction facing } ? $"{cell} → {facing}" : cell.ToString();
        Vector2 size = font.GetStringSize(text, HorizontalAlignment.Left, -1f, CursorTagFontSize) + new Vector2(2f * Padding, 2f * Padding);
        Vector2 bottom = CellPolygon(cell, 0f).OrderByDescending(corner => corner.Y).First();
        var anchor = new Vector2(bottom.X - (size.X / 2f), bottom.Y + 6f);
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;
        anchor.X = Mathf.Clamp(anchor.X, frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - size.X));
        anchor.Y = Mathf.Clamp(anchor.Y, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - size.Y));
        var box = new Rect2(anchor, size);
        canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(box, color, filled: false, width: 1.5f);
        canvas.DrawString(font, anchor + new Vector2(Padding, Padding + font.GetAscent(CursorTagFontSize)), text, HorizontalAlignment.Left, -1f,
            CursorTagFontSize, color);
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
    /// l'emporte sur le terrain situé derrière elle. Le sol, sans silhouette, vient en dernier. En mode tir
    /// (<paramref name="shooting"/>, <c>MEC-0008</c> M8-C03, LOT-1W), la silhouette d'un ennemi connu (Hostile, ni mort ni
    /// inconscient) est prioritaire (3) : elle l'emporte sur toute autre, même dessinée devant elle. Hors du mode tir, la règle
    /// à trois niveaux est inchangée.
    /// </summary>
    private static int ClickPriority(KnownUnit unit, bool shooting = false) =>
        shooting && unit.Side == Side.Hostile && !IsBody(unit) ? 3 : unit.Side == Side.Player && !IsBody(unit) ? 2 : 1;

    /// <summary>
    /// Centre du volume d'une unité au sol (ancrage du couché, décision du propriétaire du 12 décembre 2026), tel que le
    /// moteur le donne (<see cref="BattleRules.BodyCenter"/>), ramené au repère du plateau comme l'œil (<see cref="EyeOf"/>),
    /// en millimètres : le centre de sa case debout et à genou ; couchée, 750 mm derrière lui le long de la face. Le corps,
    /// son emprise peinte, sa silhouette de ciblage, son cadre de sélection, sa profondeur de tri et son étiquette se
    /// placent autour de lui ; la case de l'unité (survol, curseur, orientation vers une case) reste sa case de référence.
    /// Rien n'est calculé ici.
    /// </summary>
    private Vector2 BodyCenterMm(KnownUnit unit)
    {
        (GridPosition, Direction, int) pose = (unit.Position, unit.Orientation, unit.ForwardOffsetMm);
        if (!_bodyCenters.TryGetValue(pose, out Vector2 center))
        {
            GroundPoint engine = BattleRules.BodyCenter(unit, Projection.CellWidthMm);
            float half = Projection.CellWidthMm / 2f;
            _bodyCenters[pose] = center = new Vector2((float)engine.XMm + half, (float)engine.YMm + half);
        }

        return center;
    }

    /// <summary>
    /// Cases mises en évidence par le curseur : la case ciblée d'abord ; puis, hors du mode « orienter vers une case », qui
    /// ne vise qu'une case vers laquelle se tourner, les autres cases des unités dessinées dont c'est la case
    /// (<see cref="BattleRules.UnitCells"/> : la case arrière d'un couché, étude de l'ancrage, §2.8), puisque le clic sur
    /// la case ciblée s'adresse à elles. Vide sans case ciblée. Les parties vides de la case arrière désignent cette case
    /// seule, qui ne porte pas le couché : elle n'est alors mise en évidence que seule.
    /// </summary>
    private static List<GridPosition> CursorCells(BoardFrame frame)
    {
        if (frame.Hovered is not GridPosition hovered)
        {
            return [];
        }

        List<GridPosition> cells = [hovered];
        if (frame.Orient is null)
        {
            foreach (KnownUnit unit in frame.Units.Where(unit => unit.Position == hovered))
            {
                foreach (GridPosition cell in BattleRules.UnitCells(unit))
                {
                    if (!cells.Contains(cell) && frame.View.Map.Contains(cell))
                    {
                        cells.Add(cell);
                    }
                }
            }
        }

        return cells;
    }

    /// <summary>
    /// Œil d'une unité (M7-C02, modifiée par le LOT-1T v1.1, §4), tel que le moteur le donne
    /// (<see cref="BattleRules.ObservationPoint"/>), ramené au repère du plateau (centre de la case (c, l) en
    /// ((c + ½)·W, (l + ½)·W), quand le moteur le place en (c·W, l·W)) : point au sol et hauteur, en millimètres ;
    /// <c>null</c> si la vue ne donne pas de profil à l'unité (autre camp, unité sans profil). Rien n'est calculé ici.
    /// </summary>
    private (Vector2 GroundMm, float HeightMm)? EyeOf(KnownUnit unit)
    {
        if (BattleRules.ObservationPoint(unit, Projection.CellWidthMm) is not { } eye)
        {
            return null;
        }

        float half = Projection.CellWidthMm / 2f;
        return (new Vector2((float)eye.XMm + half, (float)eye.YMm + half), (float)eye.HeightMm);
    }

    /// <summary>
    /// Hauteur du sommet dessiné d'une unité, corps compris : la hauteur de son volume dans la vue (LOT-1T v1.1, §3 : la
    /// dalle de 120 mm des corps est abandonnée). Elle borne la figure peinte et sa silhouette de ciblage.
    /// </summary>
    private static float TopMm(KnownUnit unit) => unit.HeightMm;

    /// <summary>
    /// Emprise orientée d'une unité, en millimètres (A8) : largeur perpendiculaire à la face, profondeur selon la face,
    /// centrée sur le centre de son volume que le moteur donne (<see cref="BodyCenterMm"/> : le centre de sa case debout et
    /// à genou, 750 mm derrière lui couchée) ; réduite par <paramref name="share"/> ou élargie de <paramref name="marginMm"/>.
    /// </summary>
    private Vector2[] Footprint(KnownUnit unit, float share = 1f, float marginMm = 0f) =>
        Footprint(BodyCenterMm(unit), unit.Orientation, unit.WidthMm, unit.DepthMm, share, marginMm);

    /// <summary>
    /// Emprise orientée de largeur <paramref name="widthMm"/> et de profondeur <paramref name="depthMm"/>, centrée sur
    /// <paramref name="center"/> (repère du plateau, en millimètres) : celle d'une unité (<see cref="Footprint(KnownUnit, float, float)"/>)
    /// et celle du volume final prévu d'un couché qui rampe (<see cref="PaintCrawlVolume"/>).
    /// </summary>
    private static Vector2[] Footprint(Vector2 center, Direction orientation, float widthMm, float depthMm, float share = 1f, float marginMm = 0f)
    {
        float angle = (int)orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 lateral = right * ((widthMm * share / 2f) + marginMm);
        Vector2 longitudinal = forward * ((depthMm * share / 2f) + marginMm);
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
    /// Unité, corps compris, peinte à son volume physique (emprise orientée et hauteur de la vue ; LOT-1T v1.1, §3),
    /// autour du centre de son volume que le moteur donne (<see cref="BodyCenterMm"/>) :
    /// couchée, un buste bas sur toute l'emprise (0,62 de la hauteur) et la tête du côté de la face, qui atteint le
    /// sommet du volume (150 mm de rayon, centrée sur l'œil que le moteur donne quand la vue le donne, LOT-1T v1.1, §4,
    /// au centre de la case pour un couché ancré ; sinon au bout avant du corps, sous son sommet) ; dressée, jambes, torse
    /// et tête, inchangés. L'état choisit la peinture
    /// (<see cref="StyleOf"/>) : consciente, couleur du camp (ternie si inapte), tête crème et nez du côté de la face ;
    /// inconsciente, couleur de corps du camp
    /// reprenant une part de sa couleur, tête crème éteinte, sans nez, et un « z » ; morte, couleur de corps seule (la
    /// perte de couleur dit la mort, comme dans Kowlting), tête grise, sans nez, buste barré d'une croix d'encre. Une
    /// unité qui masque la cible est peinte avec les opacités des murs gênants. La figure est relevée
    /// (<see cref="LastUnitFigures"/>).
    /// </summary>
    private void PaintUnit(CanvasItem canvas, KnownUnit unit, float faceAlpha, float lineAlpha)
    {
        Vector2[] foot = Footprint(unit);
        FigureStyle style = StyleOf(unit);
        bool body = style is FigureStyle.Unconscious or FigureStyle.Dead;
        Color side = SideColor(unit.Side);
        Color fill = style switch
        {
            FigureStyle.Dead => BodyColor(unit.Side),
            FigureStyle.Unconscious => BodyColor(unit.Side).Lerp(side, UnconsciousTint),
            _ => unit.Condition == UnitCondition.ConsciousFit ? side : side.Lerp(FloorColor, 0.5f),
        };
        Color headColor = style switch
        {
            FigureStyle.Dead => Grey(fill).Lightened(DeadHeadLightening),
            FigureStyle.Unconscious => HeadColor.Lerp(fill, UnconsciousHeadDimming),
            _ => HeadColor,
        };
        FigureMark mark = style switch
        {
            FigureStyle.Dead => FigureMark.Struck,
            FigureStyle.Unconscious => FigureMark.Asleep,
            _ => FigureMark.None,
        };
        Color outline = body ? BodyOutline(unit.Side) : SideOutline(unit.Side);
        float height = TopMm(unit);
        bool lying = unit.Posture == Posture.Prone;
        float radius = Mathf.Min(lying ? ProneHeadRadiusMm : HeadRadiusMm, Mathf.Min(0.45f * Mathf.Min(unit.WidthMm, unit.DepthMm), 0.4f * height));
        Vector2 center = BodyCenterMm(unit);
        Vector2 forward = Forward(unit.Orientation);
        Vector2 headGround = center;
        float headHeight = height - radius;
        float torsoTop;
        float frontOfMark;
        if (lying)
        {
            torsoTop = height * ProneBodyShare;
            PaintBox(canvas, foot, 0f, torsoTop, fill, outline, faceAlpha, lineAlpha);

            // Tête centrée sur l'œil du moteur quand la vue le donne (LOT-1T v1.1, §4 ; au centre de la case pour un couché
            // ancré) ; sinon au bout du corps du côté de la face, compté depuis le centre du volume, sous son sommet, au même
            // rayon.
            if (EyeOf(unit) is { } eye)
            {
                headGround = eye.GroundMm;
                headHeight = eye.HeightMm;
            }
            else
            {
                headGround = center + (forward * Mathf.Max(0f, (unit.DepthMm / 2f) - radius));
            }

            frontOfMark = (headGround - center).Dot(forward) - radius;
        }
        else
        {
            float legsTop = height * LegsTopShare;
            torsoTop = height - (1.8f * radius);
            PaintBox(canvas, Footprint(unit, LegsFootprintShare), 0f, legsTop, fill, outline, faceAlpha, lineAlpha);
            PaintBox(canvas, foot, legsTop, torsoTop, fill, outline, faceAlpha, lineAlpha);
            frontOfMark = unit.DepthMm / 2f * StruckRearShare;
        }

        if (mark == FigureMark.Struck)
        {
            PaintStruck(canvas, unit, torsoTop, -unit.DepthMm / 2f * StruckRearShare, frontOfMark, lineAlpha);
        }

        RecordShape(unit, foot, height);

        Vector2 head = Projection.Project(headGround, headHeight);
        float pixels = radius * Projection.PixelsPerMm * HeadScreenShare;
        Vector2 direction = (Projection.Project(headGround + (forward * 100f), headHeight) - head).Normalized();
        canvas.DrawCircle(head, pixels, headColor with { A = faceAlpha });
        canvas.DrawArc(head, pixels, 0f, Mathf.Tau, 32, outline with { A = lineAlpha }, 1.5f, antialiased: true);
        if (!body)
        {
            PaintNose(canvas, head, direction, pixels, faceAlpha);
        }

        if (mark == FigureMark.Asleep)
        {
            PaintAsleep(canvas, head, pixels, headColor, faceAlpha, lineAlpha);
        }

        _unitFigures[unit.Id] = new PaintedFigure(style, fill, headColor, !body, mark, height, TopMm(unit),
            new Vector3(headGround.X, headGround.Y, headHeight), radius);
    }

    /// <summary>
    /// Contour d'une unité connue par la seule mémoire (M8-C16, RA-C3) : tirets de <see cref="MemoryColor"/> cernés d'encre
    /// autour de la silhouette ; la figure elle-même est peinte comme celle d'une unité vue.
    /// </summary>
    private void PaintMemoryContour(CanvasItem canvas, KnownUnit unit, float lineAlpha)
    {
        Vector2[] hull = Silhouette(unit);
        Outline(canvas, hull, InkColor with { A = lineAlpha }, MemoryInkWidth);
        for (int index = 0; index < hull.Length; index++)
        {
            canvas.DrawDashedLine(hull[index], hull[(index + 1) % hull.Length], MemoryColor with { A = lineAlpha }, MemoryLineWidth, MemoryDash,
                antialiased: true);
        }

        _memoryContours.Add(unit.Id);
    }

    /// <summary>
    /// Style de la figure d'une unité, d'après son état et sa posture dans la vue : morte, inconsciente, sinon consciente
    /// couchée (couché volontaire) ou dressée.
    /// </summary>
    private static FigureStyle StyleOf(KnownUnit unit) => unit.Condition switch
    {
        UnitCondition.Dead => FigureStyle.Dead,
        UnitCondition.Unconscious => FigureStyle.Unconscious,
        _ => unit.Posture == Posture.Prone ? FigureStyle.Prone : FigureStyle.Upright,
    };

    /// <summary>
    /// Croix du mort : deux traits d'encre en diagonale sur le dessus du buste, de <paramref name="rearMm"/> à
    /// <paramref name="frontMm"/> le long de la face (la tête, peinte ensuite, n'est pas barrée), sur 70 % de la largeur.
    /// </summary>
    private void PaintStruck(CanvasItem canvas, KnownUnit unit, float topMm, float rearMm, float frontMm, float lineAlpha)
    {
        Vector2 center = BodyCenterMm(unit);
        Vector2 forward = Forward(unit.Orientation);
        var right = new Vector2(-forward.Y, forward.X);
        float across = unit.WidthMm / 2f * StruckAcrossShare;
        Vector2 Corner(float along, float lateral) => Projection.Project(center + (forward * along) + (right * lateral), topMm);
        float width = Mathf.Max(1.5f, Projection.CellPixels * 0.025f);
        Color ink = InkColor with { A = lineAlpha };
        canvas.DrawLine(Corner(rearMm, -across), Corner(frontMm, across), ink, width, antialiased: true);
        canvas.DrawLine(Corner(rearMm, across), Corner(frontMm, -across), ink, width, antialiased: true);
    }

    /// <summary>
    /// Marque de l'inconscient : un « z » cerné d'encre, dans la couleur de la tête éclaircie, posé en haut à droite de la
    /// tête, à une taille qui suit le zoom (12 à 22 px).
    /// </summary>
    private static void PaintAsleep(CanvasItem canvas, Vector2 head, float radiusPixels, Color color, float faceAlpha, float lineAlpha)
    {
        Font font = ThemeDB.FallbackFont;
        int size = Mathf.Clamp(Mathf.RoundToInt(radiusPixels * 2f), 12, 22);
        Vector2 baseline = head + new Vector2(radiusPixels * 1.1f, -radiusPixels * 0.6f);
        canvas.DrawStringOutline(font, baseline, "z", HorizontalAlignment.Left, -1f, size, 3, InkColor with { A = lineAlpha });
        canvas.DrawString(font, baseline, "z", HorizontalAlignment.Left, -1f, size, color.Lightened(0.2f) with { A = faceAlpha });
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

    /// <summary>Gris de même luminance (Rec. 601) : la couleur sans sa teinte.</summary>
    private static Color Grey(Color color)
    {
        float luminance = (0.299f * color.R) + (0.587f * color.G) + (0.114f * color.B);
        return new Color(luminance, luminance, luminance, color.A);
    }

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

    /// <summary>Couleur de corps d'un camp (palette du lot 1R, d'après Kowlting) : gris, sarcelle sombre ou bleu sombre.</summary>
    private static Color BodyColor(Side side) => side switch
    {
        Side.Player => PlayerBodyColor,
        Side.Hostile => HostileBodyColor,
        _ => NeutralBodyColor,
    };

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
        if (DetailOf(font, frame, cell) is not { } detail)
        {
            return string.Empty;
        }

        (string[] lines, Rect2 box) = detail;
        canvas.DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        canvas.DrawRect(box, HoverColor, filled: false, width: 1f);
        for (int index = 0; index < lines.Length; index++)
        {
            canvas.DrawString(font, box.Position + new Vector2(DetailPadding, DetailPadding + 15f + (index * DetailLineHeight)), lines[index],
                HorizontalAlignment.Left, -1f, DetailFontSize, TextColor);
        }

        return string.Join("\n", lines);
    }

    private const float DetailLineHeight = 20f;
    private const float DetailPadding = 8f;

    /// <summary>Lignes et rectangle de l'étiquette d'une case survolée, ou <c>null</c> si elle ne porte aucune unité dessinée.</summary>
    private (string[] Lines, Rect2 Box)? DetailOf(Font font, BoardFrame frame, GridPosition cell)
    {
        List<KnownUnit> here = frame.Units.Where(unit => unit.Position == cell).ToList();
        if (here.Count == 0)
        {
            return null;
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
        float width = lines.Max(line => font.GetStringSize(line, HorizontalAlignment.Left, -1f, DetailFontSize).X) + (2f * DetailPadding);
        float height = (lines.Length * DetailLineHeight) + (2f * DetailPadding);
        KnownUnit tallest = here.OrderByDescending(TopMm).First();
        Vector2 anchor = Projection.Project(BodyCenterMm(tallest), TopMm(tallest)) + new Vector2(Projection.CellPixels * 0.22f, -height - 4f);
        Vector2 areaEnd = frame.AreaPosition + frame.AreaSize;
        anchor.X = Mathf.Clamp(anchor.X, frame.AreaPosition.X, Mathf.Max(frame.AreaPosition.X, areaEnd.X - width));
        anchor.Y = Mathf.Clamp(anchor.Y, frame.AreaPosition.Y, Mathf.Max(frame.AreaPosition.Y, areaEnd.Y - height));
        return (lines, new Rect2(anchor, width, height));
    }

    /// <summary>
    /// Source de la connaissance d'une unité d'un autre camp, telle que la vue du Joueur la donne (M6-C14, M7-C09) :
    /// « Source : déclarée », « blocage », « contact », « vue », « tir » (révélation par un tir, LOT-1W), « mémoire » (M8-C16), ou plusieurs, dans l'ordre de la vue ; « rencontre »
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
        KnowledgeBasis.Shot => "tir",
        KnowledgeBasis.Memory => "mémoire",
        _ => "propre",
    };

    /// <summary>
    /// Champ de vision d'une unité au sol (MEC-0007), présentation des seules données de son profil : secteur parti de
    /// l'aplomb de ses yeux, tels que le moteur les place (<see cref="BattleRules.ObservationPoint"/> ; LOT-1T v1.1, §4 :
    /// centre de sa case debout et à genou, et couché depuis l'ancrage par la tête), d'angle <see cref="UnitProfile.FieldOfViewDegrees"/>
    /// autour de son orientation et de rayon <see cref="UnitProfile.ViewRangeMm"/>, découpé aux bords de la carte ; voile ambre très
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

        Vector2 eye = EyeOf(unit)?.GroundMm ?? Projection.CellCenterMm(unit.Position);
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
