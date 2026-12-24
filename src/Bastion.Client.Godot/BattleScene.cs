using System.Globalization;
using System.Text;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Scène de bataille du prototype (MEC-0006 ; tranche I1, mandat LOT-1Q-I1, §3.6 ; tranche I2, mandat LOT-1R, §7 ;
/// tranche I3, mandat LOT-1S, §11), ouverte par la touche 5 depuis la scène du prototype. Cinq scénarios fixes
/// (<see cref="BattleScenarios"/>) se chargent par les touches 5 à 9 ; ce sont des données de test, et non des règles. Toutes les règles (validation,
/// phases, récupérations, suspensions, sélection, vues, zone atteignable, chemins, coûts et refus de la marche)
/// viennent de Bastion.Simulation : la scène convertit les clics en cases, appelle le moteur et dessine ce que la vue
/// du Joueur et les résultats du moteur contiennent. Les coordonnées flottantes ne servent qu'au dessin. La sélection
/// courante est tenue ici, et chaque sélection est validée par le moteur (QO-03).
/// </summary>
/// <remarks>
/// <para>
/// Conventions d'interaction reprises de Kowlting (addendum du mandat LOT-1R) : clic gauche au relâchement, sur la case
/// de l'enfoncement ; clic droit qui désélectionne, sans jamais défaire un déplacement ; repère de sélection jaune pur ;
/// survol jaune clair ; zone atteignable en vert sourd, le même ensemble servant au dessin et à l'acceptation du clic ;
/// marche en un seul clic ; un seul message de résultat à la fois.
/// </para>
/// <para>
/// Présentation (addendum correctif nº 2 du lot 1R) : plateau isométrique (<see cref="BattleBoard"/>, projection
/// <see cref="ViewProjection"/>), commandes de vue (rotation, zoom, panoramique, recadrage, plein écran), bandeau
/// d'unité et panneau de débogage (<see cref="BattleInterface"/>). Le panneau de débogage garde le texte du panneau et
/// le journal du lot 1R, sans changement de contenu.
/// </para>
/// <para>
/// Tranche I3 (lot 1S) : la scène n'interroge que la vue du Joueur et les résultats publics des commandes ; une unité
/// cachée n'y figure pas, n'est ni dessinée ni pointable, et aucun texte ne la nomme avant que la simulation la révèle.
/// Dans la bataille à unités cachées (touche 9), un ordre exécuté est rejoué pas à pas sur le plateau à partir de la
/// seule restitution du moteur (<see cref="WalkResult.Steps"/>, R2), puis l'état final s'affiche ; un clic ou une
/// touche pendant la relecture la termine aussitôt : la commande de la touche, sauf Échap, est alors exécutée une fois, le clic ne
/// l'est pas et le bandeau d'événements le dit (MEC-0008, M8-C23 ; toutes les relectures).
/// </para>
/// <para>
/// Correctif ergonomique du lot 1S : la case survolée garde une tolérance de quelques pixels à ses frontières
/// (<see cref="UpdateHover"/>), et le clic vise la case que le survol montre (<see cref="AimClick"/>). La tolérance ne
/// s'applique qu'au-dessus du sol nu (aucune silhouette sous le pointeur) : elle y garde la case montrée sur environ
/// 3 pixels, qu'elle soit une case du sol ou celle d'une silhouette que le pointeur vient de quitter. Sur une silhouette,
/// la cible est exactement celle de la règle à trois niveaux (arbitrage M2 : niveau, puis l'unité dessinée le plus
/// devant). La touche 9 est annoncée comme un scénario technique de validation (perception physique seule,
/// sans vision ; <see cref="BattleScenarios.Note"/>).
/// </para>
/// <para>
/// Accessibilité des cases masquées (lot 1S) : deux modes de ciblage (<see cref="TargetingMode"/>). Le mode normal, par
/// défaut, est la règle M2 ci-dessus, inchangée. Le mode terrain vise la case du sol sous le pointeur, sans silhouette ;
/// il est effectif tant que le bouton bascule du bandeau est enfoncé ou que la touche Alt (Option sur Mac) est tenue
/// (<see cref="Targeting"/>). Survol et clic passent par la même lecture, dans le mode effectif ; la case reçoit ensuite
/// la même réponse par case que dans le mode normal (sélection, ordre de marche, refus du moteur).
/// </para>
/// <para>
/// Observation tactique (MEC-0007, lot 1T ; touche 0) : changement de posture et pivot d'un huitième de tour du soldat
/// sélectionné (rangée d'actions au-dessus du bandeau, touches D, G, C, Z et X), soumis à
/// <see cref="BattleRules.ChangePosture"/> et <see cref="BattleRules.Rotate"/> ; la scène n'en calcule ni le coût ni
/// l'effet. Les découvertes par la vue (<see cref="UnitActionResult.Sighted"/>, <see cref="WalkStepReport.Sighted"/>)
/// et l'interruption d'une marche (<see cref="WalkResult.Interruption"/>) s'affichent au bandeau d'événements, au
/// journal et par un repère « ! » ; le champ de vision du soldat sélectionné est une simple présentation de son profil.
/// Le panneau de débogage, seul, consulte la vue d'un autre camp (<see cref="BattleState.ViewOf"/>).
/// </para>
/// <para>
/// Orienter vers une case (LOT-1T v1.1, §5) : la touche F ou le bouton « Orienter » de la rangée d'actions ouvre, pour
/// l'unité sélectionnée, un mode distinct du déplacement, du ciblage du terrain (Alt) et de la rotation de la vue (Q, E) :
/// le prochain clic gauche sur une case, unité comprise, n'est ni une sélection ni un ordre de marche, mais la commande
/// <see cref="BattleRules.RotateToward"/>, dont le moteur décide (orientation, sens, coût, refus). Le mode est visible :
/// bouton enfoncé, consigne au bandeau d'événements, case survolée et flèche de l'orientation visée
/// (<see cref="BattleRules.DirectionToward"/>, simple aperçu) dans une teinte propre, zone atteignable masquée. Il se
/// ferme à la commande envoyée, acceptée ou refusée : un clic ne vaut qu'une rotation, et le clic suivant retrouve son
/// sens habituel, si bien qu'aucune action payante ne part d'un clic fait par habitude ; refaire F pour une autre case.
/// Échap, le clic droit (qui garde la sélection), F ou le bouton l'annulent sans rien envoyer ; toute autre commande
/// (posture, pivot, fin de phase) ou tout changement de sélection (chargement, R) le ferment aussi.
/// </para>
/// <para>
/// Combat (<c>MEC-0008</c>, mandat LOT-1W, §16 ; touche A) : dans une bataille de combat (<see cref="BattleState.IsCombat"/>), un
/// panneau montre le soldat sélectionné (points de vie, Dextérité, Perception, arme, chargeur, réserve), les commandes de tir
/// (S : mode tir ; I, V : tir instantané, visé ; L : recharger) et l'aperçu du tir sur l'ennemi survolé, rendu par
/// <see cref="BattleRules.PreviewShot"/>. En mode tir (<see cref="Firing"/>), la silhouette d'un ennemi connu est prioritaire
/// au survol et au clic (M8-C03) et un clic gauche sur elle envoie <see cref="BattleRules.OrderShot"/> ; hors du mode tir, le
/// ciblage (M2, Terrain) est inchangé. Le client ne calcule aucun résultat : aperçu, tirage, dégâts, morts, révélations,
/// issue et phase Hostile (<see cref="BattleProgress.Shots"/>) viennent du moteur ; la scène les écrit au journal, au bandeau
/// d'événements et au panneau, et le plateau les restitue par un trait du tireur à la cible, une marque touché ou manqué et
/// le corps couché que la vue dessine déjà (effets provisoires, ils disparaissent à la commande suivante). Les ripostes
/// (M8-C18 à M8-C21 ; <see cref="RiposteOutcome"/>) suivent la même voie, dans l'ordre de leur résolution ; celles d'une marche
/// ne sont montrées et annoncées qu'à partir du pas rejoué qui les provoque. Une bataille
/// terminée (<see cref="BattleStatus.Ended"/>) affiche son issue (<see cref="BattleRules.OutcomeMessage"/>) ; le moteur
/// refuse alors toute commande.
/// </para>
/// </remarks>
public partial class BattleScene : Node2D
{
    /// <summary>Chemin de cette scène, ouverte par la touche 5 du prototype.</summary>
    internal const string ScenePath = "res://Battle.tscn";

    /// <summary>Scène du prototype, rechargée par la touche Échap : elle s'ouvre sur son scénario 1.</summary>
    internal const string PrototypePath = "res://Main.tscn";

    private const int JournalLines = 10;

    /// <summary>Facteur d'un cran de molette, d'un bouton ou d'une touche de zoom.</summary>
    internal const float ZoomStep = 1.15f;

    /// <summary>Déplacement de la vue par une flèche, en pixels.</summary>
    internal const float ArrowPanPixels = 48f;

    /// <summary>Pixels de panoramique par unité de défilement à deux doigts (pavé tactile).</summary>
    private const float PanGesturePixels = 32f;

    /// <summary>Hauteur réservée aux étiquettes au-dessus des unités, dans le cadrage.</summary>
    private const float LabelReservePixels = 28f;

    /// <summary>
    /// Durée d'un pas rejoué, en secondes (restitution R2, touche 9). Le mandat ne fixe aucune durée (§6 : ne pas
    /// inventer de durée de visibilité supplémentaire) ; l'ordre de grandeur, 0,2 à 0,3 s par pas, vient du brief du
    /// coordinateur (décision technique). Un quart de seconde : un peu plus que la transition d'orientation de Kowlting
    /// (<c>DUREE_TRANSITION_ORIENTATION</c>, 0,20 s), pour que la position, la face et une unité rencontrée se lisent à
    /// chaque pas, et assez court pour qu'un ordre de cinq pas dure un peu plus d'une seconde. La relecture ne prolonge
    /// la visibilité de rien : chaque pas rejoué dure le même temps, rencontre ou non.
    /// </summary>
    internal const double ReplayStepSeconds = 0.25;

    /// <summary>
    /// Plus grand déplacement du pointeur, en pixels de la toile, sur lequel la case survolée garde sa tolérance
    /// (<see cref="UpdateHover"/>) : quatre fois <see cref="BattleBoard.RetentionPixels"/>. Une souris lente ou hésitante
    /// avance par petits pas ; un saut plus grand (pointeur rentré sur le plateau, geste rapide) relit la règle au point même.
    /// </summary>
    internal const float RetentionStepPixels = 4f * BattleBoard.RetentionPixels;

    /// <summary>Marges de la zone du plateau : bord gauche et droit, haut (sous le message), au-dessus du bandeau.</summary>
    private const float AreaSideMargin = 16f;

    private const float AreaTop = 64f;

    private readonly List<string> _journal = [];

    // Les mêmes entrées du journal, ligne par ligne (LOT-1T, dernières observations, §3) : une entrée garde le message du
    // moteur, joint par une espace dans <see cref="_journal"/>, et s'affiche une ligne par événement.
    private readonly List<IReadOnlyList<string>> _journalLines = [];
    private BattleInterface _ui = null!;
    private BattleBoard _board = null!;
    private bool _leftPressed;
    private GridPosition? _pressedCell;
    private bool _middlePressed;
    private Vector2? _pointer;
    private Vector2? _hoverPointer;
    private BattleState? _zoneState;
    private LocomotionMode? _zoneMode;
    private (BattleState State, UnitId Unit, GridPosition Cell, WalkPreview Preview)? _previewCache;
    private WalkReplay? _replay;
    private string _eventHeadline = string.Empty;
    private string _eventDetails = string.Empty;
    private bool _altHeld;
    private readonly List<UnitId> _spotted = [];
    private Side _consultedSide = Side.Player;
    private bool _firing;
    private FireMode _fireMode = FireMode.Snap;
    private readonly List<string> _combatLog = [];
    private List<ShotMark> _shotMarks = [];
    private (BattleState State, UnitId Shooter, UnitId Target, FireMode Mode, ShotPreview Preview)? _shotPreviewCache;
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    /// <summary>Nombre de lignes du journal des tirs montrées par le panneau de combat.</summary>
    private const int CombatLogLines = 8;

    /// <summary>Touche du scénario chargé : 0, 5, 6, 7, 8 ou 9, ou 10 pour le scénario de combat (touche A).</summary>
    internal int Scenario { get; private set; }

    /// <summary>État de bataille courant, tel que le moteur l'a rendu.</summary>
    internal BattleState State { get; private set; } = null!;

    /// <summary>Vue du Joueur de l'état courant, rendue par le moteur.</summary>
    internal SideView View { get; private set; } = null!;

    /// <summary>
    /// Unités réellement peintes par le plateau à son dernier dessin (<see cref="BattleBoard.LastPainted"/>), dans
    /// l'ordre du peintre ; vide avant le premier dessin.
    /// </summary>
    internal IReadOnlyList<KnownUnit> DrawnUnits => _board?.LastPainted ?? [];

    /// <summary>
    /// Unités que le plateau montre, et seules pointables : celles de la vue du Joueur ; pendant la relecture d'un ordre,
    /// celles de la vue du Joueur après le pas rejoué, plus les unités rencontrées pendant ce pas (source « rencontre »).
    /// </summary>
    internal IReadOnlyList<KnownUnit> DisplayedUnits => _replay?.Units ?? View.Units;

    /// <summary>Vrai pendant la relecture d'un ordre (touche 9).</summary>
    internal bool Replaying => _replay is not null;

    /// <summary>Rang, à partir de 0, du pas rejoué, ou <c>null</c> hors relecture.</summary>
    internal int? ReplayStep => _replay?.Index;

    /// <summary>Portions marquées au sol pour le pas rejoué ; vide hors relecture.</summary>
    internal IReadOnlyList<PortionMark> ReplayPortions => _replay?.Portions ?? [];

    /// <summary>Trace dessinée pendant la relecture : cases parcourues jusqu'au pas rejoué compris ; vide hors relecture.</summary>
    internal IReadOnlyList<GridPosition> ReplayTrace => _replay?.Trace ?? [];

    /// <summary>
    /// Vrai si la relecture avance seule, d'un pas toutes les <see cref="ReplayStepSeconds"/> secondes (par défaut) ;
    /// le contrôle fumée l'arrête pour la mener pas à pas (<see cref="AdvanceReplay"/>), de façon déterministe.
    /// </summary>
    internal bool ReplayClockRunning { get; set; } = true;

    /// <summary>Texte du bandeau d'événements, vide s'il est masqué.</summary>
    internal string EventsText => _ui.EventsText;

    /// <summary>
    /// Message affiché en haut à gauche et dans le panneau de débogage : le dernier résultat ; pendant la relecture d'un
    /// ordre, une simple annonce, le compte rendu du moteur, qui nomme les événements de tous les pas, ne s'affichant
    /// qu'à la fin de la relecture.
    /// </summary>
    private string ShownResult => _replay is { } replay ? replay.Announcement : LastResult;

    /// <summary>Texte de l'étiquette détaillée du survol au dernier dessin, vide sans étiquette.</summary>
    internal string HoverDetailText => _board?.LastDetail ?? string.Empty;

    /// <summary>Unités peintes avec le contour de la mémoire (M8-C16) au dernier dessin (contrôle fumée).</summary>
    internal IReadOnlyCollection<UnitId> MemoryContours => _board?.LastMemoryContours ?? [];

    /// <summary>Coordonnées de la case ciblée peintes sous le curseur au dernier dessin, par exemple « (4,1) », vide sans case ciblée.</summary>
    internal string CursorText => _board?.LastCursorText ?? string.Empty;

    /// <summary>Hauteur de la boîte filaire du curseur au dernier dessin, en millimètres ; 0 sans case ciblée.</summary>
    internal float CursorHeightMm => _board?.LastCursorHeightMm ?? 0f;

    /// <summary>Couleur de la boîte filaire du curseur au dernier dessin, ou <c>null</c> sans boîte.</summary>
    internal Color? CursorBoxColor => _board?.LastCursorBoxColor;

    /// <summary>Marques du curseur au sol (voile, puis contours) peintes au dernier dessin : polygone, couleur, largeur (0 pour le voile).</summary>
    internal IReadOnlyList<(Vector2[] Polygon, Color Color, float Width)> CursorMarks => _board?.LastCursorMarks ?? [];

    /// <summary>
    /// Cases mises en évidence par le curseur au dernier dessin : la case ciblée, puis la case arrière d'un couché qu'elle
    /// désigne (ancrage du couché) ; vide sans case ciblée.
    /// </summary>
    internal IReadOnlyList<GridPosition> CursorCells => _board?.LastCursorCells ?? [];

    /// <summary>Unité entourée de la boîte de sélection au dernier dessin, ou <c>null</c>.</summary>
    internal UnitId? SelectionBoxed => _board?.LastSelectionBoxed;

    /// <summary>Couleur de la boîte de sélection peinte au dernier dessin, ou <c>null</c>.</summary>
    internal Color? SelectionBoxColor => _board?.LastSelectionBoxColor;

    /// <summary>Couleur de l'identifiant d'une unité peint au dernier dessin, ou <c>null</c> s'il n'est pas peint.</summary>
    internal Color? LabelColorOf(UnitId id) => _board is not null && _board.LastLabelColors.TryGetValue(id, out Color color) ? color : null;

    /// <summary>Mention du scénario peinte en haut à droite du plateau au dernier dessin, vide pour les touches 5 à 8.</summary>
    internal string NoteText => _board?.LastNote ?? string.Empty;

    /// <summary>Vrai tant que la touche Alt (Option sur Mac) est tenue, selon ses appuis et relâchements et les modificateurs de la souris.</summary>
    internal bool AltHeld => _altHeld;

    /// <summary>
    /// Mode de ciblage effectif, au survol comme au clic : terrain tant que le bouton bascule du bandeau est enfoncé ou
    /// qu'Alt est tenue ; normal sinon, par défaut.
    /// </summary>
    internal TargetingMode Targeting => _ui.TerrainPressed || _altHeld ? TargetingMode.Terrain : TargetingMode.Normal;

    /// <summary>Mention du mode de ciblage peinte sur le plateau au dernier dessin, vide en mode normal.</summary>
    internal string TargetingNoteText => _board?.LastTargetingNote ?? string.Empty;

    /// <summary>Opacités (faces, traits) de la peinture d'une unité au dernier dessin, ou <c>null</c> si elle n'est pas peinte.</summary>
    internal (float Face, float Line)? UnitAlphaOf(UnitId id) =>
        _board is not null && _board.LastUnitAlphas.TryGetValue(id, out (float Face, float Line) alphas) ? alphas : null;

    /// <summary>Nom de la touche du ciblage temporaire, tel qu'il est gravé sur le clavier : Option sur Mac, Alt ailleurs.</summary>
    private static string AltKeyName => OS.GetName() == "macOS" ? "Option" : "Alt";

    /// <summary>Hauteur de la boîte du curseur que le plateau donnerait à une case, avec les unités dessinées (contrôle fumée).</summary>
    internal float CursorHeightMmAt(GridPosition cell) => _board.CursorHeightMm(DisplayedUnits, cell);

    /// <summary>Unité sélectionnée, acceptée par le moteur, ou <c>null</c>.</summary>
    internal UnitId? Selected { get; private set; }

    /// <summary>
    /// Zone atteignable de l'unité sélectionnée, rendue par le moteur (acceptée ou refusée), ou <c>null</c> sans sélection.
    /// Ses cases sont dessinées, et un clic sur l'une d'elles est un ordre de marche : le même ensemble sert aux deux.
    /// </summary>
    internal ReachableZone? Zone { get; private set; }

    /// <summary>
    /// Aperçu (LOT-1U, M9-C07) de l'ordre de marche de l'unité sélectionnée vers la case survolée, rendu par
    /// <see cref="ReachableZone.PreviewTo"/> sur l'état courant : le même plan que le clic exécutera. <c>null</c> hors de la
    /// zone atteignable (donc pour une unité refusée : agenouillée ou couchée sans barème), sans case survolée ou sans unité
    /// sélectionnée, pendant une relecture et en mode « orienter vers une case ». Mis en cache par (état, unité, case) : le
    /// moteur n'est interrogé qu'à un changement de l'un des trois ; la lecture ne modifie rien.
    /// </summary>
    internal WalkPreview? Preview
    {
        get
        {
            if (_replay is not null || Orienting || _firing || Selected is not UnitId walker || Hovered is not GridPosition cell
                || Zone is not { Accepted: true } zone || !ReferenceEquals(_zoneState, State) || zone.Unit != walker || !zone.Contains(cell))
            {
                return null;
            }

            if (_previewCache is { } cached && ReferenceEquals(cached.State, State) && cached.Unit == walker && cached.Cell == cell)
            {
                return cached.Preview.Accepted ? cached.Preview : null;
            }

            WalkPreview preview = zone.PreviewTo(cell);
            _previewCache = (State, walker, cell, preview);
            return preview.Accepted ? preview : null;
        }
    }

    /// <summary>Texte du cartouche de l'aperçu au dernier dessin, vide sans aperçu.</summary>
    internal string PreviewText => _board?.LastPreviewText ?? string.Empty;

    /// <summary>Cases du trait du trajet prévu au dernier dessin ; vide sans aperçu.</summary>
    internal IReadOnlyList<GridPosition> PreviewRoute => _board?.LastPreviewRoute ?? [];

    /// <summary>Flèche d'orientation finale de l'aperçu au dernier dessin (orientation et direction à l'écran), ou <c>null</c> sans aperçu.</summary>
    internal (Direction Facing, Vector2 Arrow)? PreviewArrow => _board?.LastPreviewArrow;

    /// <summary>
    /// Volume final prévu d'un couché qui rampe au dernier dessin (centre du moteur, orientation conservée, sommets, cases
    /// soulignées, tête), ou <c>null</c> sans aperçu de reptation : la marche et la marche basse n'en dessinent aucun.
    /// </summary>
    internal CrawlVolumeMark? PreviewVolume => _board?.LastPreviewVolume;

    /// <summary>Dernier ordre de marche soumis au moteur depuis le chargement du scénario, ou <c>null</c>.</summary>
    internal WalkResult? LastWalk { get; private set; }

    /// <summary>
    /// Cases parcourues par le centre de l'unité pendant le dernier déplacement exécuté, case intermédiaire du passage
    /// de chaque pas diagonal comprise, dans l'ordre ; vide après toute autre action.
    /// </summary>
    internal IReadOnlyList<GridPosition> Trace { get; private set; } = [];

    /// <summary>Case survolée par le pointeur, ou <c>null</c> hors de la carte ou sur l'interface.</summary>
    internal GridPosition? Hovered { get; private set; }

    /// <summary>Dernière position connue du pointeur sur le plateau, ou <c>null</c> s'il est sur l'interface.</summary>
    internal Vector2? Pointer => _pointer;

    /// <summary>Case effectivement visée par le dernier clic gauche transmis au plateau (enfoncement et relâchement sur la même case).</summary>
    internal GridPosition? LastClickCell { get; private set; }

    /// <summary>Dernier résultat affiché : un seul message à la fois, remplacé par le suivant.</summary>
    internal string LastResult { get; private set; } = string.Empty;

    /// <summary>
    /// Journal du Joueur : messages des événements qui lui sont visibles et des déplacements exécutés, depuis le
    /// chargement du scénario.
    /// </summary>
    internal IReadOnlyList<string> Journal => _journal;

    /// <summary>
    /// Les mêmes entrées du journal, ligne par ligne, dans l'ordre du moteur : jointes par une espace, les lignes d'une
    /// entrée redonnent exactement son message (<see cref="Journal"/>).
    /// </summary>
    internal IReadOnlyList<IReadOnlyList<string>> JournalEntries => _journalLines;

    /// <summary>Texte du panneau du lot 1R, inchangé, montré dans le panneau de débogage et tenu à jour même masqué.</summary>
    internal string HudText => _ui.Hud.Text;

    /// <summary>Journal affiché, inchangé, montré dans le panneau de débogage et tenu à jour même masqué.</summary>
    internal string JournalText => _ui.Journal.Text;

    /// <summary>Projection courante du plateau : orientation, zoom et panoramique.</summary>
    internal ViewProjection Projection => _board.Projection;

    /// <summary>
    /// Figure peinte d'une unité au dernier dessin (LOT-1T v1.1, §3) : style (couché volontaire, inconscient, mort…),
    /// couleurs du corps et de la tête, nez, marque, hauteurs peinte et de ciblage ; <c>null</c> si elle n'est pas peinte.
    /// </summary>
    internal PaintedFigure? DrawnFigureOf(UnitId id) =>
        _board is not null && _board.LastUnitFigures.TryGetValue(id, out PaintedFigure figure) ? figure : null;

    /// <summary>Vrai tant que l'utilisateur n'a ni zoomé ni déplacé la vue : un redimensionnement recadre alors le plateau.</summary>
    internal bool ViewFitted { get; private set; } = true;

    internal BattleInterface Interface => _ui;

    internal bool DebugVisible => _ui.DebugVisible;

    /// <summary>Nombre de bascules du plein écran demandées (F11 ou bouton) : sans affichage, seule trace observable.</summary>
    internal int FullscreenToggles { get; private set; }

    internal string TurnText => _ui.Turn.Text;

    internal string MessageText => _ui.Message.Text;

    /// <summary>Rectangle du message en haut à gauche.</summary>
    internal Rect2 MessageRect => _ui.MessagePanel.GetGlobalRect();

    /// <summary>
    /// Zone utile du plateau : la fenêtre, moins le haut des messages, le bandeau et, au-dessus de lui, la bande de
    /// commandes (rangée d'actions et bandeau d'événements, LOT-1T v1.1, §6) : le plateau cadré n'y passe jamais dessous.
    /// Dans une bataille de combat, la place du panneau de combat (<see cref="BattleInterface.CombatReserve"/>) en est aussi retirée à droite.
    /// </summary>
    internal Rect2 BoardArea
    {
        get
        {
            Vector2 size = GetViewportRect().Size;

            // Bataille de combat : le panneau de combat prend le bord droit, le plateau cadré ne passe pas dessous.
            float combat = State is { IsCombat: true } ? BattleInterface.CombatReserve : 0f;
            return new Rect2(AreaSideMargin, AreaTop, size.X - (2f * AreaSideMargin) - combat, size.Y - AreaTop - BattleInterface.BottomReserve);
        }
    }

    /// <summary>Cases infranchissables et murs dessinés atténués parce qu'ils masquent la case survolée ou une unité connue.</summary>
    internal HashSet<(GridPosition Cell, Direction? Edge)> MaskingVolumes => _board.MaskingVolumes(Frame());

    /// <summary>
    /// Unités dessinées atténuées : non-Joueur qui masquent la case survolée ou l'unité sélectionnée ; en mode terrain, en
    /// plus, toute unité qui masque la case ciblée, soldats du Joueur compris.
    /// </summary>
    internal HashSet<UnitId> MaskingUnits => _board.MaskingUnits(Frame());

    /// <summary>Dernière action d'unité (posture, pivot) soumise au moteur depuis le chargement du scénario, ou <c>null</c>.</summary>
    internal UnitActionResult? LastAction { get; private set; }

    /// <summary>
    /// Unités marquées « repérée » : celles que la dernière action ou le dernier ordre a fait voir (source vue) ; pendant
    /// la relecture d'un ordre, celles du pas rejoué. Vide après toute autre commande.
    /// </summary>
    internal IReadOnlyList<UnitId> Spotted => _replay?.Spotted ?? _spotted;

    /// <summary>Unités marquées « repérée » au dernier dessin.</summary>
    internal IReadOnlyCollection<UnitId> SpottedDrawn => _board?.LastSpotted ?? [];

    /// <summary>Obstacles fixes peints au dernier dessin : case, bord (mur) ou <c>null</c> (case bloquée), hauteur dessinée, couleur.</summary>
    internal IReadOnlyList<(GridPosition Cell, Direction? Edge, float HeightMm, Color Color)> DrawnObstacles => _board?.LastObstacles ?? [];

    /// <summary>
    /// Champ de vision peint au dernier dessin, mesuré sur son arc (unité, axe au sol, ouverture en degrés, rayon en
    /// millimètres, morceaux visibles), ou <c>null</c>.
    /// </summary>
    internal (UnitId Unit, Vector2 Axis, float SpanDegrees, float RadiusMm, int Pieces)? FieldOfViewDrawn => _board?.LastFieldOfView;

    /// <summary>
    /// Forme peinte d'une unité au dernier dessin, mesurée sur l'emprise qui la peint (largeur, profondeur, hauteur en
    /// millimètres, direction de la face au sol), ou <c>null</c> si elle n'est pas peinte.
    /// </summary>
    internal (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward)? DrawnShapeOf(UnitId id) =>
        _board is not null && _board.LastUnitShapes.TryGetValue(id, out (float WidthMm, float DepthMm, float HeightMm, Vector2 Forward) shape) ? shape : null;

    /// <summary>
    /// Emprise au sol d'une unité peinte au dernier dessin, en millimètres : les quatre sommets qui la peignent, ou
    /// <c>null</c> si elle n'est pas peinte.
    /// </summary>
    internal Vector2[]? DrawnFootprintOf(UnitId id) =>
        _board is not null && _board.LastUnitFootprints.TryGetValue(id, out Vector2[]? foot) ? foot : null;

    /// <summary>Emprise au sol de la boîte de sélection peinte au dernier dessin, en millimètres, ou <c>null</c> sans sélection.</summary>
    internal Vector2[]? SelectionFootprint => _board?.LastSelectionFootprint;

    /// <summary>
    /// Cases que le cadre de sélection met en évidence au dernier dessin, chacune par une boîte jaune pur : les deux cases
    /// d'un couché sélectionné (ancrage du couché) ; vide sans sélection ou pour une unité d'une seule case.
    /// </summary>
    internal IReadOnlyList<GridPosition> SelectionCells => _board?.LastSelectionCells ?? [];

    /// <summary>
    /// Sommet du secteur du champ de vision peint au dernier dessin, au sol, en millimètres, dans le repère du plateau
    /// (centre de la case (c, l) en ((c + ½)·W, (l + ½)·W)), ou <c>null</c> : l'aplomb de l'œil du moteur (LOT-1T v1.1, §4).
    /// </summary>
    internal Vector2? FieldOfViewApexMm => _board?.LastFieldOfViewApexMm;

    /// <summary>
    /// Vrai tant que le mode « orienter vers une case » de l'unité sélectionnée est actif (LOT-1T v1.1, §5) : le prochain
    /// clic gauche sur une case envoie <see cref="BattleRules.RotateToward"/>.
    /// </summary>
    internal bool Orienting { get; private set; }

    /// <summary>
    /// Aperçu du mode « orienter vers une case » peint au dernier dessin (unité, orientation visée, direction de la flèche
    /// au sol), ou <c>null</c> hors du mode.
    /// </summary>
    internal (UnitId Unit, Direction? Facing, Vector2 Arrow)? OrientPreview => _board?.LastOrientPreview;

    /// <summary>Camp dont le panneau de débogage montre la vue : le Joueur par défaut, à chaque chargement.</summary>
    internal Side ConsultedSide => _consultedSide;

    /// <summary>Texte de la vue consultée dans le panneau de débogage, tenu à jour même masqué.</summary>
    internal string ConsultedViewText => _ui.ConsultedView.Text;

    public override void _Ready()
    {
        WindowSetup.AdaptOnce();
        _ui = new BattleInterface(this, new BattleCommands(
            EndTurn: EndPlayerPhase,
            ToggleDebug: ToggleDebug,
            RotateLeft: RotateLeft,
            RotateRight: RotateRight,
            ZoomIn: () => ZoomAtCenter(ZoomStep),
            ZoomOut: () => ZoomAtCenter(1f / ZoomStep),
            ToggleFullscreen: ToggleFullscreen,
            PointerLeftBoard: PointerLeftBoard,
            TerrainToggled: TargetingChanged,
            ChangePosture: ChangePosture,
            Pivot: Pivot,
            ToggleOrient: ToggleOrient,
            ConsultSide: ConsultSide,
            ToggleFire: ToggleFire,
            SelectFireMode: SelectFireMode,
            Reload: Reload));
        _ui.MessagePanel.Resized += QueueRedraw; // les cartouches des tirs se placent sous lui
        GetViewport().SizeChanged += OnViewportResized;
        Load(BattleScenarios.Main, "Bataille principale chargée (touche 5).");
    }

    public override void _ExitTree() => GetViewport().SizeChanged -= OnViewportResized;

    /// <summary>
    /// Relecture : un pas de plus toutes les <see cref="ReplayStepSeconds"/> secondes, tant que l'horloge tourne. La durée
    /// d'un pas se mesure à l'horloge monotone, à partir de la première image où il est montré : le temps passé à traiter
    /// l'ordre, avant la première image de la relecture, n'est pas compté, et une image lente ne fait jamais sauter un pas
    /// (au plus un pas par image). Chaque pas reste donc affiché au moins <see cref="ReplayStepSeconds"/> secondes, durée
    /// arrondie à l'image suivante. Au début de chaque image, relecture ou non, la hauteur du bandeau d'événements suit son
    /// contenu mis en page (<see cref="BattleInterface.UpdateEventLayout"/>), largeur de la fenêtre comprise.
    /// </summary>
    public override void _Process(double delta)
    {
        _ui.UpdateEventLayout();
        _ui.UpdateCombatLayout();
        if (_replay is null || !ReplayClockRunning)
        {
            return;
        }

        ulong now = Time.GetTicksUsec();
        if (_replay.StepShownAtUsec is not ulong shown)
        {
            _replay.StepShownAtUsec = now;
            return;
        }

        if (now - shown >= (ulong)(ReplayStepSeconds * 1_000_000))
        {
            AdvanceReplay();
            if (_replay is not null)
            {
                _replay.StepShownAtUsec = now;
            }
        }
    }

    /// <summary>
    /// Avant l'interface et le plateau. D'abord la touche Alt (Option sur Mac), qui tient le ciblage du terrain : lue par
    /// ses appuis et relâchements, échos ignorés, et resynchronisée par les modificateurs de chaque événement de la souris,
    /// sur le plateau comme sur l'interface (un appui ou une relâche perdus sont ainsi rattrapés au mouvement suivant).
    /// Modificateur du ciblage, elle n'a aucun autre effet et ne termine pas une relecture : comme la molette et le
    /// survol, elle ne change que la lecture de la case. Ensuite, pendant la relecture (M8-C23) : une autre touche la
    /// termine, puis sa commande éventuelle s'exécute une seule fois, comme si la touche avait été pressée après elle
    /// (<see cref="KeyPressed"/>), sauf Échap, qui ne fait que la terminer (T1B-01-B) ; la répétition automatique d'une touche maintenue est ignorée. Un clic la termine et n'est
    /// pas exécuté (<see cref="InterruptReplay"/>). Aucune commande n'atteint donc le moteur tant qu'elle dure. La molette,
    /// les gestes et le survol, qui ne changent que la vue, restent actifs.
    /// </summary>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey { Keycode: Key.Alt } alt)
        {
            if (!alt.Echo)
            {
                SetAltHeld(alt.Pressed);
            }

            return;
        }

        if (@event is InputEventMouse mouse)
        {
            SetAltHeld(mouse.AltPressed);
        }

        if (_replay is null)
        {
            return;
        }

        if (@event is InputEventKey { Pressed: true } key)
        {
            GetViewport().SetInputAsHandled();
            if (!key.Echo)
            {
                FinishReplay();

                // Exception d'Échap (T1B-01-B) : elle ne fait que terminer la relecture ; un nouvel appui agit comme d'habitude.
                if (key.Keycode != Key.Escape)
                {
                    KeyPressed(key);
                }
            }
        }
        else if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right or MouseButton.Middle } click)
        {
            GetViewport().SetInputAsHandled();
            InterruptReplay(click);
        }
    }

    /// <summary>
    /// Clic pendant la relecture (M8-C23) : il la termine et n'est pas exécuté. Le bandeau d'événements le signale, au-dessus
    /// des événements de l'ordre rejoué, pour un clic sur le plateau et pour un clic gauche sur un bouton de l'interface,
    /// désactivé ou non, dont la commande est nommée ; un clic ailleurs dans l'interface ne laisse aucun message.
    /// </summary>
    private void InterruptReplay(InputEventMouseButton click)
    {
        // Lu avant la fin de la relecture, qui change la mise en page de l'interface.
        (bool onInterface, string? command) = _ui.CommandAt(click.Position);
        EndReplay();
        string notice = !onInterface ? "Relecture terminée : clic non exécuté."
            : command is not null && click.ButtonIndex == MouseButton.Left ? $"Relecture terminée : commande « {command} » non exécutée."
            : string.Empty;
        if (notice.Length > 0)
        {
            _eventDetails = string.Join("\n", new[] { _eventHeadline, _eventDetails }.Where(text => text.Length > 0));
            _eventHeadline = notice;

            // Bandeau ramené à sa première ligne : la molette, active pendant la relecture, a pu le faire défiler.
            _ui.ResetEventView();
        }

        Refresh();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            // Clic gauche au relâchement, seulement si l'enfoncement visait la même case (convention de Kowlting).
            // Un enfoncement sur l'interface n'atteint pas le plateau : son relâchement n'y produit rien.
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                _leftPressed = true;
                _pressedCell = AimClick(press.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release:
                if (_leftPressed)
                {
                    _leftPressed = false;
                    GridPosition cell = AimClick(release.Position);
                    if (cell == _pressedCell)
                    {
                        LastClickCell = cell;
                        LeftClick(cell);
                    }
                }

                break;
            // Clic droit : désélectionne ; en mode « orienter vers une case », annule seulement le mode, sélection gardée.
            case InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }:
                if (_firing)
                {
                    CancelFire("clic droit");
                }
                else if (Orienting)
                {
                    CancelOrient("clic droit");
                }
                else
                {
                    Deselect();
                }

                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Middle } middle:
                _middlePressed = middle.Pressed;
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown, Pressed: true } wheel:
                float notches = wheel.Factor > 0f ? wheel.Factor : 1f;
                ZoomAt(wheel.Position, Mathf.Pow(ZoomStep, wheel.ButtonIndex == MouseButton.WheelUp ? notches : -notches));
                break;
            case InputEventMouseMotion motion:
                // Le pointeur est noté avant le glissé : la case survolée est relue à sa nouvelle position, dans la vue
                // déplacée, et non à l'ancienne.
                _pointer = motion.Position;
                if (_middlePressed || (motion.ButtonMask & MouseButtonMask.Middle) != 0)
                {
                    PanBy(motion.Relative);
                }

                UpdateHover();
                break;
            case InputEventMagnifyGesture magnify when magnify.Factor > 0f:
                ZoomAt(magnify.Position, magnify.Factor);
                break;
            case InputEventPanGesture pan:
                PanBy(-pan.Delta * PanGesturePixels);
                break;
            case InputEventKey { Pressed: true } key:
                KeyPressed(key);
                break;
        }
    }

    /// <summary>
    /// Perte du focus de la fenêtre ou de l'application (Alt+Tab, par exemple) : la relâche d'Alt n'arrivera pas ; Alt est
    /// tenue pour relâchée, et le ciblage revient au mode du bouton.
    /// </summary>
    public override void _Notification(int what)
    {
        if (what is (int)NotificationWMWindowFocusOut or (int)NotificationApplicationFocusOut)
        {
            SetAltHeld(false);
        }
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, GetViewportRect().Size), BattleBoard.BackgroundColor);
        _board.Draw(this, Frame());
    }

    // ------------------------------------------------------------------------------------------------
    // Visée : seul passage entre l'écran et les cases, par la projection du plateau.
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Case visée par un point de l'écran, au clic comme au survol, dans le mode de ciblage <paramref name="mode"/>, par
    /// défaut le mode effectif (<see cref="Targeting"/>). Mode normal (décision M2, option B, règle à trois niveaux) : celle
    /// du soldat du Joueur ni mort ni inconscient dessiné le plus devant dont la silhouette contient le point, même à travers une
    /// autre unité dessinée devant lui ; sinon celle de toute autre unité, corps compris, dessinée le plus devant dont la
    /// silhouette contient le point ; sinon la case du sol sous le point ; <c>null</c> hors de la carte. Mode terrain :
    /// toujours la case du sol sous le point, <c>null</c> hors de la carte.
    /// </summary>
    internal GridPosition? PickAt(Vector2 screen, TargetingMode? mode = null) => _board.PickAt(DisplayedUnits, View.Map, screen, mode ?? Targeting, _firing);

    /// <summary>Unité dont la silhouette retient le point dans <see cref="PickAt"/>, ou <c>null</c> quand le point vise le sol.</summary>
    internal KnownUnit? PickedUnitAt(Vector2 screen, TargetingMode? mode = null) =>
        _board.TargetAt(DisplayedUnits, View.Map, screen, mode ?? Targeting, _firing).Unit;

    /// <summary>Case de <see cref="PickAt"/> et unité qui la retient (<c>null</c> pour le sol), en une seule évaluation (contrôle fumée).</summary>
    internal (GridPosition? Cell, KnownUnit? Unit) TargetAt(Vector2 screen, TargetingMode? mode = null) =>
        _board.TargetAt(DisplayedUnits, View.Map, screen, mode ?? Targeting, _firing);

    /// <summary>Centre du losange au sol d'une case, à l'écran, dans la vue courante.</summary>
    internal Vector2 ScreenPointOf(GridPosition cell) => _board.ScreenPointOf(cell);

    /// <summary>
    /// Case d'un enfoncement ou d'un relâchement du clic gauche : le pointeur est porté au point du clic et la case
    /// survolée relue par <see cref="UpdateHover"/>, la méthode et l'état du survol ; le clic vise la case que le survol
    /// montre (correctif ergonomique du lot 1S). Hors de la carte, la case brute, non bornée, du sol sous le pointeur.
    /// Comme au lot 1R, deux points hors de la carte ne font un clic que s'ils sont dans la même case brute ; ce clic-là
    /// reçoit le message « Clic hors de la carte ».
    /// </summary>
    private GridPosition AimClick(Vector2 screen)
    {
        _pointer = screen;
        UpdateHover();
        return Hovered ?? Projection.CellAt(screen);
    }

    private BoardFrame Frame()
    {
        Rect2 area = BoardArea;
        float messageBottom = MessageRect.End.Y;
        string note = BattleScenarios.Note(Scenario);
        TargetingMode targeting = Targeting;
        string targetingNote = targeting == TargetingMode.Normal ? string.Empty
            : _ui.TerrainPressed ? "Ciblage : terrain"
            : $"Ciblage : terrain ({AltKeyName} maintenue)";
        bool trueHeights = BattleScenarios.TrueHeights(Scenario);

        // Mode « orienter vers une case » : orientation visée par la case survolée, lue par DirectionToward (simple aperçu,
        // rien n'est décidé ici) ; la zone atteignable n'est pas dessinée, un clic n'étant alors pas un ordre de marche.
        OrientMark? orient = Orienting && Selected is UnitId turner && View.Units.FirstOrDefault(unit => unit.Id == turner) is { } turning
            ? new OrientMark(turner, Hovered is GridPosition aimed ? BattleRules.DirectionToward(turning.Position, aimed) : null)
            : null;
        return _replay is { } replay
            ? new BoardFrame(View, replay.Units, null, replay.Trace, Selected, Hovered, DebugVisible, area.Position, area.Size, replay.Portions, note,
                targeting, targetingNote, trueHeights, replay.Spotted, Shots: replay.Shots, MessageBottom: messageBottom)
            : new BoardFrame(View, View.Units, orient is null && !_firing ? Zone : null, Trace, Selected, Hovered, DebugVisible, area.Position, area.Size, [], note,
                targeting, targetingNote, trueHeights, _spotted, orient, orient is null ? Preview : null, _firing, AimMarkNow(), _shotMarks, messageBottom);
    }

    /// <summary>Note l'état d'Alt ; si le mode de ciblage effectif en change, la case survolée est relue aussitôt.</summary>
    private void SetAltHeld(bool held)
    {
        if (held != _altHeld)
        {
            TargetingMode before = Targeting;
            _altHeld = held;
            if (Targeting != before)
            {
                TargetingChanged();
            }
        }
    }

    /// <summary>
    /// Le mode de ciblage effectif a pu changer (bouton, Alt, perte du focus) : sans effet de jeu, le bouton du bandeau
    /// montre le mode effectif, la case survolée est relue sous le pointeur, comme après une rotation ou un zoom, puis le
    /// plateau redessiné (curseur, atténuation, mention).
    /// </summary>
    private void TargetingChanged()
    {
        _ui.ShowTargeting(Targeting == TargetingMode.Terrain);
        UpdateHover();
        QueueRedraw();
    }

    // ------------------------------------------------------------------------------------------------
    // Commandes
    // ------------------------------------------------------------------------------------------------

    private void KeyPressed(InputEventKey key)
    {
        // La répétition automatique ne sert qu'au déplacement de la vue par les flèches.
        if (ArrowPan(key.Keycode) is Vector2 arrow)
        {
            PanBy(arrow);
            return;
        }

        if (key.Echo)
        {
            return;
        }

        switch (key.Keycode)
        {
            // Échap : annule d'abord le mode tir, puis le mode « orienter vers une case », s'ils sont actifs ; sinon, retour au prototype.
            case Key.Escape when _firing:
                CancelFire("Échap");
                return;
            case Key.Escape when Orienting:
                CancelOrient("Échap");
                return;
            case Key.Escape:
                GetTree().ChangeSceneToFile(PrototypePath);
                return;
            case Key.R:
                // Commande de débogage, et non règle de gameplay : recrée et recommence le scénario courant.
                Load(Scenario, $"{Capitalized(BattleScenarios.Title(Scenario))} réinitialisée (touche R).");
                return;
            case Key.T:
                EndPlayerPhase();
                return;
            case Key.Q:
                RotateLeft();
                return;
            case Key.E:
                RotateRight();
                return;
            case Key.KpAdd:
                ZoomAtCenter(ZoomStep);
                return;
            case Key.KpSubtract:
                ZoomAtCenter(1f / ZoomStep);
                return;
            case Key.Home:
                ResetView();
                return;
            case Key.F11:
                ToggleFullscreen();
                return;

            // Commandes du soldat sélectionné (lot 1T), reconnues par leur libellé : D (debout), G (à genou), C (couché),
            // Z et X (pivoter à gauche, à droite) ; depuis le LOT-1T v1.1 (§5), F (« faire face » : orienter vers une
            // case). Q et E restent la rotation de la vue. Avec Ctrl ou Cmd (raccourcis habituels comme Ctrl+Z, Ctrl+C ou
            // Ctrl+F), elles ne font rien : une action payante ne part pas par réflexe.
            case Key.D or Key.G or Key.C or Key.Z or Key.X or Key.F or Key.A or Key.S or Key.I or Key.V or Key.L when key.CtrlPressed || key.MetaPressed:
                return;

            // Combat (LOT-1W), reconnu par le libellé de la touche : A charge le scénario de combat (les chiffres sont pris) ;
            // S ouvre ou ferme le mode tir ; I et V choisissent le tir instantané ou visé ; L recharge. Sans effet hors d'une
            // bataille de combat (A excepté). R reste la réinitialisation du scénario, et non le rechargement.
            case Key.A:
                Load(BattleScenarios.Combat, $"{Capitalized(BattleScenarios.Title(BattleScenarios.Combat))} chargée (touche A).");
                return;
            case Key.S:
                ToggleFire();
                return;
            case Key.I:
                SelectFireMode(FireMode.Snap);
                return;
            case Key.V:
                SelectFireMode(FireMode.Aimed);
                return;
            case Key.L:
                Reload();
                return;
            case Key.F:
                ToggleOrient();
                return;
            case Key.D:
                ChangePosture(Posture.Standing);
                return;
            case Key.G:
                ChangePosture(Posture.Kneeling);
                return;
            case Key.C:
                ChangePosture(Posture.Prone);
                return;
            case Key.Z:
                Pivot(clockwise: false);
                return;
            case Key.X:
                Pivot(clockwise: true);
                return;
        }

        if (ScenarioKey(key) is int scenario)
        {
            Load(scenario, $"{Capitalized(BattleScenarios.Title(scenario))} chargée (touche {BattleScenarios.KeyName(scenario)}).");
        }
    }

    /// <summary>Déplacement de la vue d'une flèche : la vue glisse vers la flèche, donc le plateau dans l'autre sens.</summary>
    private static Vector2? ArrowPan(Key key) => key switch
    {
        Key.Left => new Vector2(ArrowPanPixels, 0f),
        Key.Right => new Vector2(-ArrowPanPixels, 0f),
        Key.Up => new Vector2(0f, ArrowPanPixels),
        Key.Down => new Vector2(0f, -ArrowPanPixels),
        _ => null,
    };

    /// <summary>
    /// Scénario d'une touche 0 ou 5 à 9 de la rangée des chiffres, reconnue par son libellé (clavier QWERTY) ou par sa
    /// position (clavier AZERTY, où ces touches donnent « à », « ( », « - », « è », « _ » et « ç » sans la touche Maj) ;
    /// sinon <c>null</c>. Le « - » de la rangée des chiffres n'est donc pas une touche de zoom : seul le − du pavé l'est.
    /// </summary>
    private static int? ScenarioKey(InputEventKey key)
    {
        foreach (int scenario in BattleScenarios.Keys)
        {
            Key digit = Key.Key0 + scenario;
            if (key.Keycode == digit || key.PhysicalKeycode == digit)
            {
                return scenario;
            }
        }

        return null;
    }

    private static string Capitalized(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    private void RotateLeft() => ChangeView(Projection.RotateLeft, adjusts: false);

    private void RotateRight() => ChangeView(Projection.RotateRight, adjusts: false);

    private void ZoomAt(Vector2 screen, float factor) => ChangeView(() => Projection.ZoomAt(screen, factor), adjusts: true);

    private void ZoomAtCenter(float factor) => ZoomAt(BoardArea.GetCenter(), factor);

    private void PanBy(Vector2 delta) => ChangeView(() => Projection.Pan(delta), adjusts: true);

    /// <summary>Recadre le plateau dans sa zone (touche Origine) : la vue suit de nouveau la taille de la fenêtre.</summary>
    private void ResetView()
    {
        ViewFitted = true;
        ChangeView(FitView, adjusts: false);
    }

    /// <summary>Change la vue, sans effet de jeu : la case survolée est relue sous le pointeur, puis le plateau redessiné.</summary>
    private void ChangeView(Action change, bool adjusts)
    {
        change();
        if (adjusts)
        {
            ViewFitted = false;
        }

        UpdateHover();
        QueueRedraw();
    }

    private void FitView()
    {
        Rect2 area = BoardArea;
        float tallest = View.Units.Select(unit => (float)unit.HeightMm).DefaultIfEmpty(0f).Max();
        float obstacles = _board.TallestObstacleMm(View.Map, BattleScenarios.TrueHeights(Scenario));
        Projection.Fit(area.Position, area.Size, Mathf.Max(obstacles, tallest), LabelReservePixels);
    }

    private void OnViewportResized()
    {
        if (ViewFitted && _board is not null)
        {
            FitView();
        }

        UpdateHover();
        QueueRedraw();
    }

    private void ToggleDebug()
    {
        _ui.SetDebugVisible(!_ui.DebugVisible);
        QueueRedraw();
    }

    private void ToggleFullscreen()
    {
        FullscreenToggles++;
        DisplayServer.WindowSetMode(DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen
            ? DisplayServer.WindowMode.Windowed
            : DisplayServer.WindowMode.Fullscreen);
    }

    /// <summary>Le pointeur entre sur l'interface : plus aucune case n'est survolée.</summary>
    private void PointerLeftBoard()
    {
        _pointer = null;
        UpdateHover();
    }

    /// <summary>Crée le scénario par le moteur, puis ouvre sa première phase ; la sélection et le journal repartent de zéro.</summary>
    private void Load(int scenario, string message) => LoadScenario(BattleScenarios.For(scenario), scenario, message);

    /// <summary>
    /// Charge les données <paramref name="data"/> sous la clé de scénario <paramref name="scenario"/> (titre, mention, hauteurs,
    /// relecture de cette clé) : celles de <see cref="BattleScenarios.For"/> pour une touche, ou, pour le contrôle fumée, de
    /// petites données de test qui permettent d'atteindre l'issue d'une bataille de combat. Le reste est celui d'un chargement.
    /// </summary>
    internal void LoadScenario(BattleScenario data, int scenario, string message)
    {
        BattleCreation creation = BattleRules.Create(data);
        if (creation.State is null)
        {
            throw new InvalidOperationException(
                $"Scénario de bataille {scenario} refusé par le moteur : {string.Join(" ", creation.Errors.Select(error => error.Message))}");
        }

        BattleProgress begun = BattleRules.Begin(creation.State);

        // Chaque bataille chargée, par R comme par les touches 5 à 9, part du mode de ciblage normal, celui qui vise les
        // silhouettes : un clic sur un soldat le sélectionne dès le départ. Alt, état d'une touche physique, est gardée ;
        // le bouton montre le mode effectif qui en résulte.
        _ui.SetTerrainPressed(false);
        _ui.ShowTargeting(Targeting == TargetingMode.Terrain);
        Scenario = scenario;
        State = begun.State;
        Selected = null;
        Orienting = false;
        _firing = false;
        _fireMode = FireMode.Snap;
        _combatLog.Clear();
        _shotMarks = [];
        _shotPreviewCache = null;
        LastShot = null;
        LastReload = null;
        LastHostileShots = [];
        LastWalk = null;
        LastAction = null;
        _consultedSide = Side.Player;
        _ui.ShowConsultedSide(Side.Player);
        Trace = [];
        _replay = null;
        ClearEvents();
        _journal.Clear();
        _journalLines.Clear();
        AppendVisibleEvents(begun);
        string note = BattleScenarios.Note(scenario);
        LastResult = note.Length > 0 ? $"{message} {note}. {begun.Message}" : $"{message} {begun.Message}";

        // La vue (orientation, zoom, panoramique) est gardée d'un scénario à l'autre tant que la carte a les mêmes
        // dimensions ; une autre carte reçoit une vue neuve. Une vue que l'utilisateur n'a ni zoomée ni déplacée est
        // recadrée sur le scénario chargé, dont les unités les plus hautes fixent la marge du haut.
        TacticalMap map = State.Map;
        if (_board is null || _board.Projection.Columns != map.Columns || _board.Projection.Rows != map.Rows
            || _board.Projection.CellWidthMm != map.CellWidthMm)
        {
            _board = new BattleBoard(new ViewProjection(map.Columns, map.Rows, map.CellWidthMm));
            ViewFitted = true;
        }

        View = State.ViewOf(Side.Player);
        if (ViewFitted)
        {
            FitView();
        }

        Refresh();
    }

    /// <summary>
    /// Fin de la phase du Joueur, par le moteur ; une sélection que le moteur n'accepte plus est effacée. Pendant une
    /// relecture, rien n'est envoyé au moteur : la relecture se termine seulement (garde, l'entrée étant déjà retenue).
    /// </summary>
    private void EndPlayerPhase()
    {
        if (_replay is not null)
        {
            FinishReplay();
            return;
        }

        Orienting = false;
        _firing = false;
        ClearEvents();
        BattleProgress progress = BattleRules.EndPlayerPhase(State);
        State = progress.State;
        Trace = [];
        AppendVisibleEvents(progress);
        LastResult = progress.Message;
        LastHostileShots = progress.Shots;
        if (progress.Shots.Count > 0)
        {
            // Phase Hostile d'une bataille de combat : les tirs Hostiles et les ripostes des soldats que le moteur a rendus,
            // entrelacés dans l'ordre de leur résolution, avec leurs effets sur le plateau.
            _eventHeadline = HostilePhaseHeadline(progress.Shots);
            LastResult = $"{progress.Message} {_eventHeadline}";
            _eventDetails = string.Join("\n", progress.Shots.Select(shot => shot.Message));
            _shotMarks = progress.Shots.Select(shot => MarkOf(shot, byPlayer: shot.IsRiposte)).ToList();
            _combatLog.AddRange(progress.Shots.Select(shot => shot.Message));
        }

        if (progress.State.Status == BattleStatus.Ended && progress.Accepted)
        {
            _combatLog.Add(BattleRules.OutcomeMessage(progress.State.Outcome!.Value));
            if (_eventHeadline.Length == 0)
            {
                _eventHeadline = progress.Message;
            }
        }

        DropRefusedSelection();
        Refresh();
    }

    /// <summary>
    /// Titre du bandeau après une phase Hostile : nombre de tirs Hostiles, puis de ripostes des soldats (M8-C19), chacun s'il
    /// y en a ; un rechargement Hostile peut provoquer une riposte sans aucun tir Hostile.
    /// </summary>
    private static string HostilePhaseHeadline(IReadOnlyList<ShotReport> shots)
    {
        int ripostes = shots.Count(shot => shot.IsRiposte);
        int hostile = shots.Count - ripostes;
        var parts = new List<string>();
        if (hostile > 0)
        {
            parts.Add($"{hostile} {Agreed("tir", hostile)} sur vos soldats");
        }

        if (ripostes > 0)
        {
            parts.Add($"{ripostes} {Agreed("riposte", ripostes)} de vos soldats");
        }

        return $"Phase Hostile : {string.Join(", ", parts)}.";
    }

    /// <summary>
    /// Clic gauche sur une case. Une case de la zone atteignable de l'unité sélectionnée reçoit un ordre de marche ;
    /// sinon, une case qui porte des unités connues est une demande de sélection ; sinon, la case vide reçoit un ordre
    /// de marche, que le moteur refuse et dont le refus s'affiche, sauf si la bataille n'a pas de marche : le clic garde
    /// alors son effet de la tranche I1. En mode « orienter vers une case » (LOT-1T v1.1, §5), toute case de la carte,
    /// unité comprise, reçoit la commande <see cref="BattleRules.RotateToward"/> de l'unité sélectionnée, et rien d'autre :
    /// ni sélection, ni ordre de marche ; hors de la carte, rien n'est envoyé et le mode reste actif.
    /// </summary>
    private void LeftClick(GridPosition? target)
    {
        Trace = [];
        ClearEvents();
        if (target is not GridPosition cell || !View.Map.Contains(cell))
        {
            LastResult = Orienting ? "Clic hors de la carte : aucune orientation." : "Clic hors de la carte : aucune sélection.";
            Refresh();
            return;
        }

        if (Orienting && Selected is UnitId turner)
        {
            Act(BattleRules.RotateToward(State, turner, cell));
            return;
        }

        // Mode tir (LOT-1W) : le clic ne marche ni ne sélectionne un terrain ; il vise un ennemi connu, ou change de soldat.
        if (_firing && Selected is UnitId shooter)
        {
            ClickInFireMode(shooter, cell);
            return;
        }

        if (Selected is UnitId walker && Zone is { Accepted: true } zone && zone.Contains(cell))
        {
            Walk(walker, cell);
            return;
        }

        List<KnownUnit> here = View.Units.Where(unit => unit.Position == cell).ToList();
        if (here.Count > 0)
        {
            SelectAmong(here);
            return;
        }

        if (Selected is UnitId selected && Zone is { Refusal: not BattleCommandRefusal.NoMovementRules })
        {
            Walk(selected, cell);
            return;
        }

        LastResult = $"Aucune unité connue en {cell} : aucune sélection.";
        Refresh();
    }

    /// <summary>
    /// Sélection : les unités connues de la case sont soumises au moteur, dans l'ordre de la vue ; la première acceptée
    /// devient la sélection. Sans acceptation, la sélection ne change pas et le premier refus s'affiche.
    /// </summary>
    private void SelectAmong(IEnumerable<KnownUnit> units)
    {
        SelectionResult? refused = null;
        foreach (KnownUnit unit in units)
        {
            SelectionResult result = BattleRules.CheckSelection(State, unit.Id);
            if (result.Accepted)
            {
                Selected = unit.Id;
                LastResult = result.Message;
                Refresh();
                return;
            }

            refused ??= result;
        }

        LastResult = refused!.Message;
        Refresh();
    }

    /// <summary>
    /// Ordre de marche soumis au moteur. L'état rendu par le moteur remplace l'état courant s'il en diffère : un pas
    /// accepté, ou, depuis la tranche I3, une révélation par blocage au premier pas. S'il exécute au moins un pas, accepté
    /// ou refusé, son compte rendu entre au journal, ses interruption et événements de connaissance au bandeau
    /// d'événements, et les cases parcourues forment la trace ; dans la bataille à unités cachées, il est rejoué pas à pas,
    /// et son compte rendu n'entre au journal et ne s'affiche qu'à la fin de la relecture, pour ne rien annoncer d'un pas
    /// avant qu'il soit montré (R2). Un ordre refusé ne change que le message.
    /// </summary>
    private void Walk(UnitId walker, GridPosition destination)
    {
        if (_replay is not null)
        {
            FinishReplay();
            return;
        }

        GridPosition start = View.Units.First(unit => unit.Id == walker).Position;
        WalkResult result = BattleRules.OrderWalk(State, walker, destination);
        LastWalk = result;
        LastResult = result.Message;
        if (!ReferenceEquals(result.State, State))
        {
            State = result.State;
        }

        if (result.Order?.Execution is PathOutcome execution && execution.Steps.Count > 0)
        {
            if (execution.Steps.Any(step => step.Accepted))
            {
                Trace = TraceOf(start, execution);
            }

            (_eventHeadline, _eventDetails) = EventSummary(result);
            _spotted.AddRange(result.Steps.SelectMany(step => step.Sighted).Select(unit => unit.Id).Distinct());
            if (BattleScenarios.Replayed(Scenario) && result.Steps.Count > 0)
            {
                _replay = new WalkReplay(result, start);
            }
            else
            {
                RecordWalk(result);
            }
        }

        Refresh();
    }

    /// <summary>
    /// Compte rendu d'un ordre de marche entièrement montré : il entre au journal ; ses ripostes (M8-C18) entrent au journal des
    /// tirs, et leurs marques restent sur le plateau jusqu'à la commande suivante. Une sélection que le moteur n'accepte plus
    /// (marcheur tué, bataille terminée) est effacée.
    /// </summary>
    private void RecordWalk(WalkResult result)
    {
        AddJournal(result.Lines);
        foreach (WalkStepReport step in result.Steps)
        {
            RecordRipostes(step.Ripostes);
        }

        DropRefusedSelection();
    }

    /// <summary>
    /// Ripostes Hostiles à une action du Joueur, dans l'ordre de leur résolution : lignes du moteur au journal des tirs, marques
    /// de tir après celles de l'action. Sans effet sans riposte.
    /// </summary>
    private void RecordRipostes(RiposteOutcome ripostes)
    {
        _combatLog.AddRange(ripostes.Lines);
        _shotMarks.AddRange(ripostes.Shots.Select(shot => MarkOf(shot, byPlayer: false)));
    }

    /// <summary>
    /// Bandeau d'événements d'un ordre exécuté : en cas d'interruption par la découverte d'un ennemi (MEC-0007, M7-C08),
    /// « Marche de P1 interrompue au pas n sur m : ennemi repéré. » (« ennemis repérés » s'ils sont plusieurs), ou par une
    /// riposte (MEC-0008, M8-C20), « … : riposte de H3. » (« ripostes de H3, H1 »), suivi de la
    /// cause écrite par le moteur ; en cas de
    /// pas refusé, « Déplacement interrompu au pas n : » suivi du message du moteur pour ce pas ; dans les deux cas,
    /// les ressources restantes de l'unité. Ensuite, les événements de connaissance de chaque pas, tels que le moteur
    /// les écrit (révélations par blocage, rencontres, découvertes par la vue, disparitions). Rien si l'ordre s'achève
    /// sans événement.
    /// </summary>
    private static (string Headline, string Details) EventSummary(WalkResult result)
    {
        List<string> events = result.Steps.SelectMany(step => step.Events).ToList();
        if (result.Interruption is { } interruption)
        {
            List<string> details = [interruption.Message, .. RemainingResources(result), .. events];
            int planned = result.Order?.Path?.Steps.Count ?? result.Steps.Count;
            int count = interruption.Enemies.Count;
            string cause = interruption.Cause == WalkInterruptionCause.Riposte
                ? RiposteNames(interruption.Enemies)
                : $"{Agreed("ennemi", count)} {Agreed("repéré", count)}";
            return ($"Marche de {result.Unit} interrompue au pas {interruption.StepIndex + 1} sur {planned} : {cause}.", string.Join("\n", details));
        }

        if (result.Steps.LastOrDefault(step => !step.Outcome.Accepted) is { } refused)
        {
            List<string> details = [.. RemainingResources(result), .. events];
            return ($"Déplacement interrompu au pas {refused.Index + 1} : {refused.Outcome.Message}", string.Join("\n", details));
        }

        return events.Count == 0 ? (string.Empty, string.Empty) : ($"Événements de l'ordre de {result.Unit} :", string.Join("\n", events));
    }

    /// <summary>Ressources restantes du marcheur, lues dans la vue du Joueur après l'ordre ; aucune ligne s'il n'y figure pas ou s'il est mort.</summary>
    private static IEnumerable<string> RemainingResources(WalkResult result)
    {
        if (result.State.ViewOf(Side.Player).Units.FirstOrDefault(unit => unit.Id == result.Unit) is { Condition: not UnitCondition.Dead, Resources: { } left })
        {
            yield return $"Ressources restantes de {result.Unit} : {left.Tu} / {left.MaxTu} TU, {left.Energy} / {left.MaxEnergy} d'énergie.";
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Combat (MEC-0008, LOT-1W)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Vrai tant que le mode tir est actif : la silhouette d'un ennemi connu est prioritaire au survol et au clic (M8-C03), le
    /// clic gauche sur elle ordonne le tir du mode choisi (<see cref="FireModeChosen"/>), et la zone atteignable n'est pas
    /// dessinée (un clic n'est pas un ordre de marche). Le mode reste actif après un tir, pour tirer de nouveau ; S, Échap, le
    /// clic droit ou le bouton le quittent, et la fin de phase, le chargement, une action de posture ou de pivot le ferment.
    /// </summary>
    internal bool Firing => _firing;

    /// <summary>Mode du tir ordonné par le mode tir : instantané par défaut, ou visé.</summary>
    internal FireMode FireModeChosen => _fireMode;

    /// <summary>Dernier ordre de tir soumis au moteur depuis le chargement du scénario, ou <c>null</c>.</summary>
    internal ShotResult? LastShot { get; private set; }

    /// <summary>Dernier ordre de rechargement soumis au moteur depuis le chargement du scénario, ou <c>null</c>.</summary>
    internal ReloadResult? LastReload { get; private set; }

    /// <summary>Tirs Hostiles et ripostes des soldats de la dernière phase Hostile rendus par le moteur, tels que le Joueur les connaît ; vide sans phase Hostile.</summary>
    internal IReadOnlyList<ShotReport> LastHostileShots { get; private set; } = [];

    /// <summary>Journal des tirs, dégâts et morts du panneau de combat, depuis le chargement : les lignes du moteur, dans l'ordre.</summary>
    internal IReadOnlyList<string> CombatLog => _combatLog;

    /// <summary>Texte du panneau de combat tel qu'il est montré ; vide hors d'une bataille de combat.</summary>
    internal string CombatPanelText => _ui.CombatPanelText;

    /// <summary>Annonce de l'issue montrée au plateau (titre puis texte du moteur), ou chaîne vide sans issue.</summary>
    internal string OutcomeText => _ui.OutcomePanel.Visible ? $"{_ui.OutcomeTitle.Text}\n{_ui.OutcomeMessage.Text}" : string.Empty;

    /// <summary>Tirs restitués au dernier dessin : tireur, cible, issue, extrémités et couleur du trait à l'écran, rang, tirets d'une riposte et centre de la pastille.</summary>
    internal IReadOnlyList<(UnitId Shooter, UnitId Target, ShotKind Kind, Vector2 From, Vector2 To, Color Line, int Rank, bool Dashed, Vector2 Badge)> ShotsDrawn => _board?.LastShots ?? [];

    /// <summary>Cartouches des tirs peints au dernier dessin, un par cible.</summary>
    internal IReadOnlyList<(UnitId Target, string Text, Rect2 Box)> ShotCardsDrawn => _board?.LastShotCards ?? [];

    /// <summary>Aperçu du tir peint au dernier dessin (tireur, cible, exécutable, texte), ou <c>null</c>.</summary>
    internal (UnitId Shooter, UnitId Target, bool Valid, string Text)? AimDrawn => _board?.LastAim;

    /// <summary>
    /// Cible du tir à la case donnée, parmi les unités dessinées qui ne sont pas du Joueur : un ennemi ni mort ni inconscient
    /// d'abord, sinon toute autre unité connue (le moteur refuse alors le tir, motif à l'appui) ; <c>null</c> sans unité.
    /// </summary>
    private KnownUnit? TargetAtCell(GridPosition cell)
    {
        List<KnownUnit> here = DisplayedUnits.Where(unit => unit.Position == cell && unit.Side != Side.Player).ToList();
        return here.FirstOrDefault(unit => unit.Side == Side.Hostile && unit.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious))
            ?? here.FirstOrDefault();
    }

    /// <summary>Unité visée par le survol en mode tir, ou <c>null</c>.</summary>
    internal KnownUnit? HoveredTarget => _firing && Hovered is GridPosition cell ? TargetAtCell(cell) : null;

    /// <summary>
    /// Aperçu du tir de l'unité sélectionnée sur l'ennemi survolé, rendu par <see cref="BattleRules.PreviewShot"/> dans le mode de
    /// tir choisi, ou <c>null</c> hors du mode tir ou sans cible survolée. Mis en cache par (état, tireur, cible, mode) : le
    /// moteur n'est interrogé qu'à un changement de l'un des quatre ; la lecture ne modifie rien.
    /// </summary>
    internal ShotPreview? ShotPreviewNow
    {
        get
        {
            if (!_firing || Selected is not UnitId shooter || HoveredTarget is not { } target)
            {
                return null;
            }

            if (_shotPreviewCache is { } cached && ReferenceEquals(cached.State, State) && cached.Shooter == shooter && cached.Target == target.Id
                && cached.Mode == _fireMode)
            {
                return cached.Preview;
            }

            ShotPreview preview = BattleRules.PreviewShot(State, shooter, target.Id, _fireMode);
            _shotPreviewCache = (State, shooter, target.Id, _fireMode, preview);
            return preview;
        }
    }

    /// <summary>Soldat à qui s'adresse une commande de combat, ou <c>null</c> ; sans sélection, un message l'explique.</summary>
    private UnitId? CombatUnit()
    {
        if (_replay is not null)
        {
            FinishReplay();
            return null;
        }

        if (Selected is UnitId selected)
        {
            return selected;
        }

        Trace = [];
        ClearEvents();
        LastResult = "Aucune unité sélectionnée : sélectionnez un soldat du Joueur avant de tirer ou de recharger.";
        Refresh();
        return null;
    }

    /// <summary>
    /// Touche S ou bouton « Mode tir » : ouvre le mode tir du soldat sélectionné, ou le ferme. Sans effet hors d'une bataille de
    /// combat. Rien n'est envoyé au moteur ici ; l'ordre part au clic sur un ennemi (<see cref="ClickInFireMode"/>).
    /// </summary>
    private void ToggleFire()
    {
        if (!State.IsCombat)
        {
            return;
        }

        if (_firing)
        {
            CancelFire(null);
            return;
        }

        if (CombatUnit() is UnitId unit)
        {
            Orienting = false;
            _firing = true;
            LastResult = $"Mode tir de {unit} : {BattleRules.Label(_fireMode)}. Clic gauche sur un ennemi connu pour tirer ; S, Échap ou clic droit pour quitter.";
            Refresh();
        }
    }

    /// <summary>Quitte le mode tir sans rien envoyer au moteur : la sélection est gardée, un message le dit.</summary>
    private void CancelFire(string? cause)
    {
        _firing = false;
        LastResult = $"Mode tir quitté{(cause is null ? string.Empty : $" ({cause})")}.";
        Refresh();
    }

    /// <summary>
    /// Choix du tir instantané ou visé (touches I et V, boutons du panneau) : le mode est retenu, et le mode tir s'ouvre pour le
    /// soldat sélectionné s'il ne l'est pas. Sans effet hors d'une bataille de combat.
    /// </summary>
    private void SelectFireMode(FireMode mode)
    {
        if (!State.IsCombat)
        {
            return;
        }

        _fireMode = mode;
        if (_firing)
        {
            LastResult = $"Tir : {BattleRules.Label(mode)}.";
            Refresh();
        }
        else
        {
            ToggleFire();
        }
    }

    /// <summary>
    /// Clic gauche en mode tir : une unité qui n'est pas du Joueur (un ennemi connu en priorité) reçoit l'ordre de tir du
    /// soldat sélectionné ; un soldat du Joueur est sélectionné (le mode reste actif) ; toute autre case ne fait rien d'autre
    /// qu'un rappel de la consigne.
    /// </summary>
    private void ClickInFireMode(UnitId shooter, GridPosition cell)
    {
        KnownUnit? target = TargetAtCell(cell);
        if (target is { Side: Side.Hostile } && target.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious))
        {
            Shoot(shooter, target.Id);
            return;
        }

        List<KnownUnit> own = View.Units.Where(unit => unit.Position == cell && unit.Side == Side.Player).ToList();
        if (own.Count > 0)
        {
            SelectAmong(own);
            return;
        }

        if (target is not null)
        {
            Shoot(shooter, target.Id);
            return;
        }

        LastResult = "Mode tir : cliquez la silhouette d'un ennemi connu (S, Échap ou clic droit pour quitter le mode).";
        Refresh();
    }

    /// <summary>
    /// Ordre de tir soumis au moteur. Tout vient du résultat : message et lignes (tirage, dégâts, mort, repérages, issue) pour
    /// le message, le bandeau d'événements et le journal ; état rendu ; marque du tir sur le plateau. Un tir refusé ne change
    /// que le message (et la connaissance, pour une rotation bloquée par une unité cachée) ; un tir accepté entre au journal
    /// et au journal des tirs du panneau ; les ripostes qu'il provoque suivent ses lignes et sa marque. Une sélection que le
    /// moteur n'accepte plus (tireur tué, bataille terminée) est effacée.
    /// </summary>
    private void Shoot(UnitId shooter, UnitId target)
    {
        if (_replay is not null)
        {
            FinishReplay();
            return;
        }

        Orienting = false;
        Trace = [];
        ClearEvents();
        ShotResult result = BattleRules.OrderShot(State, shooter, target, _fireMode);
        LastShot = result;
        LastResult = result.Message;
        if (!ReferenceEquals(result.State, State))
        {
            State = result.State;
        }

        if (result.Accepted || result.RevealedByObstruction.Count > 0)
        {
            AddJournal(result.Lines);
        }

        if (result.Accepted)
        {
            _combatLog.AddRange(result.Lines);
            _shotMarks =
            [
                new ShotMark(shooter, target, !result.Hit ? ShotKind.Miss : result.TargetKilled ? ShotKind.Kill : ShotKind.Hit,
                    ShotText(result.Hit, result.Damage, result.TargetKilled), true),
                .. result.Ripostes.Shots.Select(riposte => MarkOf(riposte, byPlayer: false)),
            ];
        }

        _spotted.AddRange(result.Sighted.Select(unit => unit.Id));
        (_eventHeadline, _eventDetails) = Answered(
            $"Tir de {shooter} sur {target}, {ShotText(result.Hit, result.Damage, result.TargetKilled)}", result.Ripostes, result.Lines, RemainingCombat(shooter));
        DropRefusedSelection();
        Refresh();
    }

    /// <summary>
    /// Rechargement du soldat sélectionné (touche L, bouton), soumis au moteur ; son message s'affiche, l'état rendu remplace
    /// l'état courant, un rechargement accepté entre au journal et au journal des tirs, suivi des ripostes qu'il provoque. Une
    /// sélection que le moteur n'accepte plus est effacée. Sans effet hors d'une bataille de combat.
    /// </summary>
    private void Reload()
    {
        if (!State.IsCombat || CombatUnit() is not UnitId unit)
        {
            return;
        }

        Orienting = false;
        Trace = [];
        ClearEvents();
        ReloadResult result = BattleRules.OrderReload(State, unit);
        LastReload = result;
        LastResult = result.Message;
        if (!ReferenceEquals(result.State, State))
        {
            State = result.State;
        }

        if (result.Accepted)
        {
            AddJournal(result.Lines);
            _combatLog.Add(result.Lines[0]);
            RecordRipostes(result.Ripostes);
        }

        (_eventHeadline, _eventDetails) = Answered($"Rechargement de {unit}", result.Ripostes, result.Lines, RemainingCombat(unit));
        DropRefusedSelection();
        Refresh();
    }

    /// <summary>
    /// Bandeau d'un tir ou d'un rechargement : la première ligne du moteur en titre, puis les autres. S'il a provoqué des
    /// ripostes, un titre court les annonce d'emblée (« Tir de P4 sur H3, touché : 10 ; ripostes de H3, H4. »), suivi de toutes
    /// les lignes du moteur, dans leur ordre.
    /// </summary>
    private static (string Headline, string Details) Answered(string action, RiposteOutcome ripostes, IReadOnlyList<string> lines, IEnumerable<string> remaining) =>
        ripostes.Shots.Count == 0
            ? (lines[0], string.Join("\n", [.. lines.Skip(1), .. remaining]))
            : ($"{action} ; {RiposteNames(ripostes)}.", string.Join("\n", [.. lines, .. remaining]));

    /// <summary>« riposte de H3 » ou « ripostes de H3, H4 », dans l'ordre de leur résolution.</summary>
    internal static string RiposteNames(RiposteOutcome ripostes) => RiposteNames([.. ripostes.Shots.Select(shot => shot.Shooter)]);

    private static string RiposteNames(IReadOnlyList<UnitId> reactors) => $"{Agreed("riposte", reactors.Count)} de {string.Join(", ", reactors)}";

    /// <summary>Ressources de combat restantes du soldat, lues dans la vue du Joueur : TU et chargeur ; aucune ligne s'il n'y figure pas ou s'il est mort.</summary>
    private IEnumerable<string> RemainingCombat(UnitId unit)
    {
        KnownUnit? known = State.ViewOf(Side.Player).Units.FirstOrDefault(candidate => candidate.Id == unit);
        if (known is { Condition: not UnitCondition.Dead, Resources: { } tu, Combat: { } combat })
        {
            yield return $"Restant à {unit} : {tu.Tu} / {tu.MaxTu} TU, chargeur {combat.LoadedRounds} / {known.Profile?.Combat?.Weapon.MagazineCapacity.ToString(French) ?? "?"}.";
        }
    }

    /// <summary>Marque d'un tir restitué par le moteur, Hostile ou riposte ; <paramref name="byPlayer"/> : le tireur est un soldat du Joueur.</summary>
    internal static ShotMark MarkOf(ShotReport shot, bool byPlayer) =>
        new(shot.Shooter, shot.Target, !shot.Hit ? ShotKind.Miss : shot.Killed ? ShotKind.Kill : ShotKind.Hit,
            ShotText(shot.Hit, shot.Damage, shot.Killed), byPlayer, shot.IsRiposte);

    /// <summary>Texte de la marque d'un tir sur la cible : « manqué », « touché : 12 » ou « touché : 12 — mort » ; valeurs du moteur.</summary>
    private static string ShotText(bool hit, int damage, bool killed) =>
        !hit ? "manqué" : killed ? $"touché : {damage} — mort" : $"touché : {damage}";

    /// <summary>
    /// Lignes de l'aperçu d'un tir exécutable, lues dans la planification du moteur : mode, chance, exposition, distance et
    /// modificateur du profil de distance (M8-C15), coût
    /// (mode et rotation), rotation éventuelle, TU restantes et état du chargeur. Aucune valeur n'est calculée ici.
    /// </summary>
    internal static IReadOnlyList<string> PreviewLines(ShotPreview preview)
    {
        ShotPlan plan = preview.Plan!;
        string rotation = plan.RotationEighths == 0
            ? "Rotation : aucune"
            : $"Rotation : {plan.RotationEighths}/8 de tour {(plan.RotationSense == RotationSense.Clockwise ? "à droite" : "à gauche")} vers {plan.FinalOrientation} ({plan.RotationTu} TU)";
        return
        [
            $"Chance : {plan.Chance} %    Exposition : {plan.ExposedPoints} / {ShotPlan.ExposurePointCount}",
            $"Distance : {plan.DistanceCells.ToString("0.0", French)} cases (précision {plan.ProfileModifierText})",
            $"Coût : {plan.ModeTu} (mode) + {plan.RotationTu} (rotation) = {plan.TotalTu} TU",
            rotation,
            $"TU restantes : {preview.TuAfter}    Chargeur : {preview.LoadedRounds} / {preview.MagazineCapacity}",
        ];
    }

    /// <summary>Marque de l'aperçu du tir pour le plateau : lignes courtes du cartouche de la cible, ou <c>null</c> sans aperçu.</summary>
    private AimMark? AimMarkNow()
    {
        if (ShotPreviewNow is not { } preview)
        {
            return null;
        }

        IReadOnlyList<string> lines = preview.Valid
            ? [$"{BattleRules.Label(preview.Mode)} : {preview.Plan!.Chance} %", $"Exposition {preview.Plan.ExposedPoints}/{ShotPlan.ExposurePointCount}", $"Coût {preview.Plan.TotalTu} TU"]
            : ["Tir impossible"];
        return new AimMark(preview.Shooter, preview.Target, preview.Valid, lines);
    }

    /// <summary>
    /// Statut montré : celui de l'état courant ; pendant la relecture d'un ordre, celui d'avant sa fin, pour ne pas annoncer
    /// l'issue de la bataille avant que le pas dont la riposte la provoque soit montré.
    /// </summary>
    private BattleStatus ShownStatus => _replay is null ? State.Status : BattleStatus.AwaitingPlayer;

    /// <summary>
    /// Met à jour le panneau de combat et l'annonce de l'issue : soldat sélectionné (lu dans la vue du Joueur), commandes,
    /// aperçu du tir sur l'ennemi survolé ou motif de refus du moteur, escouade, ennemis connus et journal des tirs.
    /// </summary>
    private void RefreshCombat()
    {
        if (ShownStatus == BattleStatus.Ended && State.Outcome is BattleOutcome outcome)
        {
            bool victory = outcome == BattleOutcome.Victory;
            _ui.ShowOutcome(victory ? "VICTOIRE" : "DÉFAITE", BattleRules.OutcomeMessage(outcome), victory);
        }
        else
        {
            _ui.ShowOutcome(null, string.Empty, false);
        }

        KnownUnit? selected = Selected is UnitId id ? DisplayedUnits.FirstOrDefault(unit => unit.Id == id) : null;
        CombatSoldierView? soldier = selected is { Side: Side.Player, Combat: { } combat, Profile.Combat: { } profile }
            ? new CombatSoldierView(selected.Id, combat.HitPoints, profile.MaxHitPoints, combat.Dexterity, combat.Perception, profile.Weapon.Name,
                combat.LoadedRounds, profile.Weapon.MagazineCapacity, combat.SpareMagazines, profile.Weapon.Snap.TuCost, profile.Weapon.Aimed.TuCost,
                profile.Weapon.ReloadTu)
            : null;
        bool ended = ShownStatus == BattleStatus.Ended;
        bool canAct = soldier is not null && State.Status == BattleStatus.AwaitingPlayer && _replay is null;

        string previewTitle = string.Empty;
        string previewText = string.Empty;
        if (_firing && soldier is not null)
        {
            if (ShotPreviewNow is { } preview)
            {
                previewTitle = preview.Valid ? $"Tir sur {preview.Target} : possible" : $"Tir sur {preview.Target} : impossible";
                previewText = preview.Valid ? string.Join("\n", PreviewLines(preview)) : preview.Message;
            }
            else
            {
                bool anyEnemy = DisplayedUnits.Any(unit => unit.Side == Side.Hostile && unit.Condition is not (UnitCondition.Dead or UnitCondition.Unconscious));
                previewTitle = $"Mode tir : {BattleRules.Label(_fireMode)}";
                previewText = anyEnemy
                    ? "Survolez un ennemi connu : chance, exposition, coût. Clic gauche : tirer."
                    : "Aucun ennemi connu : trouvez-en un (déplacement, rotation) avant de tirer.";
            }
        }

        string hint = ended ? "Bataille terminée : le moteur refuse toute commande. R : recommencer le scénario."
            : soldier is null ? "Cliquez un soldat du Joueur pour le sélectionner."
            : _firing ? "Mode tir : clic gauche sur un ennemi pour tirer ; S, Échap, clic droit : quitter."
            : "S : mode tir — I / V : tir instantané ou visé — L : recharger.";
        _ui.ShowCombat(State.IsCombat, soldier, _fireMode, _firing, canAct, previewTitle, previewText, SquadText(), CombatLogText(), hint);
    }

    /// <summary>Escouade du Joueur et ennemis connus, d'après la vue du Joueur : états, points de vie, TU et munitions de chaque soldat.</summary>
    private string SquadText()
    {
        var lines = new List<string> { "Escouade :" };
        foreach (KnownUnit unit in DisplayedUnits.Where(unit => unit.Side == Side.Player && unit.Combat is not null))
        {
            string marker = unit.Id == Selected ? ">" : " ";
            if (unit.Condition == UnitCondition.Dead)
            {
                lines.Add($"{marker} {unit.Id} : mort");
                continue;
            }

            Combatant combat = unit.Combat!;
            string max = unit.Profile?.Combat is { } profile ? $" / {profile.MaxHitPoints}" : string.Empty;
            string tu = unit.Resources is { } resources ? $"{resources.Tu} TU" : "— TU";
            string state = unit.Condition == UnitCondition.ConsciousFit ? string.Empty : $" ({BattleRules.Label(unit.Condition)})";
            lines.Add($"{marker} {unit.Id} : PV {combat.HitPoints}{max}, {tu}, chargeur {combat.LoadedRounds} (+{combat.SpareMagazines.Count}){state}");
        }

        List<KnownUnit> enemies = DisplayedUnits.Where(unit => unit.Side == Side.Hostile).ToList();
        lines.Add(enemies.Count == 0
            ? "Ennemis connus : aucun"
            : "Ennemis connus : " + string.Join(", ", enemies.Select(unit =>
                unit.Condition is UnitCondition.Dead or UnitCondition.Unconscious
                    ? $"{unit.Id} ({BattleRules.Label(unit.Condition)})"
                    : $"{unit.Id} ({string.Join(", ", unit.Bases.Select(BattleBoard.BasisLabel))})")));
        return string.Join("\n", lines);
    }

    private string CombatLogText() =>
        "Journal des tirs :\n" + (_combatLog.Count == 0 ? "(aucun tir)" : string.Join("\n", _combatLog.TakeLast(CombatLogLines)));

    // ------------------------------------------------------------------------------------------------
    // Actions du soldat sélectionné (MEC-0007, lot 1T)
    // ------------------------------------------------------------------------------------------------

    /// <summary>Changement de posture de l'unité sélectionnée (bouton ou touche D, G, C), soumis au moteur.</summary>
    private void ChangePosture(Posture posture)
    {
        if (ActingUnit() is UnitId unit)
        {
            Act(BattleRules.ChangePosture(State, unit, posture));
        }
    }

    /// <summary>
    /// Pivot de l'unité sélectionnée d'un huitième de tour (bouton ou touche Z, X), soumis au moteur : vers la gauche,
    /// sens antihoraire vu de dessus ; vers la droite, sens horaire. Seule l'orientation visée est choisie ici, à partir de
    /// celle de la vue du Joueur ; coût, refus et effet viennent du moteur.
    /// </summary>
    private void Pivot(bool clockwise)
    {
        if (ActingUnit() is UnitId unit && View.Units.FirstOrDefault(known => known.Id == unit) is { } known)
        {
            var target = (Direction)(((int)known.Orientation + (clockwise ? 1 : 7)) % 8);
            Act(BattleRules.Rotate(State, unit, target));
        }
    }

    /// <summary>
    /// Touche F ou bouton « Orienter » (LOT-1T v1.1, §5) : ouvre le mode « orienter vers une case » pour l'unité
    /// sélectionnée, ou le ferme s'il est actif. Rien n'est envoyé au moteur ici : la commande part au clic sur une case
    /// (<see cref="LeftClick"/>), et c'est le moteur qui l'accepte ou la refuse (unité sans profil des touches 5 à 9
    /// comprise, comme pour Z et X). Sans sélection, le message habituel s'affiche et le mode reste fermé. À l'ouverture,
    /// le bandeau d'événements est replié et montre la consigne du mode ; les événements de la commande précédente
    /// reviennent si le mode est annulé.
    /// </summary>
    private void ToggleOrient()
    {
        if (Orienting)
        {
            CancelOrient(null);
            return;
        }

        if (ActingUnit() is UnitId)
        {
            Orienting = true;
            _firing = false;
            _ui.ResetEventView();
            Refresh();
        }

        _ui.ShowOrienting(Orienting);
    }

    /// <summary>
    /// Annule le mode « orienter vers une case » sans rien envoyer au moteur (Échap, clic droit, touche F ou bouton) : la
    /// sélection est gardée, un message le dit, et le clic gauche retrouve son sens habituel.
    /// </summary>
    private void CancelOrient(string? cause)
    {
        Orienting = false;
        LastResult = Selected is UnitId unit
            ? $"Orientation de {unit} annulée{(cause is null ? string.Empty : $" ({cause})")}."
            : "Orientation annulée.";
        Refresh();
    }

    /// <summary>
    /// Unité à qui s'adresse une action, ou <c>null</c> : pendant la relecture, l'action la termine seulement (garde,
    /// l'entrée étant déjà retenue) ; sans sélection, un message l'explique et rien n'est envoyé au moteur.
    /// </summary>
    private UnitId? ActingUnit()
    {
        if (_replay is not null)
        {
            FinishReplay();
            return null;
        }

        if (Selected is UnitId selected)
        {
            return selected;
        }

        Trace = [];
        ClearEvents();
        LastResult = "Aucune unité sélectionnée : sélectionnez un soldat du Joueur avant de changer sa posture ou de le faire pivoter.";
        Refresh();
        return null;
    }

    /// <summary>
    /// Résultat d'une action d'unité, rendu par le moteur : son message s'affiche ; l'état rendu remplace l'état courant
    /// s'il en diffère (action acceptée, ou révélation par obstruction d'un refus faute de place) ; une commande acceptée
    /// par le moteur, action refusée comprise, entre au journal ; ses événements de connaissance passent au bandeau
    /// d'événements, et les unités repérées par la vue reçoivent le repère « ! ». Un refus ne change que ce que le moteur rend.
    /// Les ripostes à un changement de posture (M8-C18) s'y ajoutent au journal des tirs et sur le plateau, et une sélection que le
    /// moteur n'accepte plus est effacée. Toute action ferme le mode « orienter vers une case » (LOT-1T v1.1, §5), la sienne comprise.
    /// </summary>
    private void Act(UnitActionResult result)
    {
        Orienting = false;
        _firing = false;
        Trace = [];
        ClearEvents();
        LastAction = result;
        LastResult = result.Message;
        if (!ReferenceEquals(result.State, State))
        {
            State = result.State;
        }

        if (result.Refusal == BattleCommandRefusal.None)
        {
            AddJournal(result.Lines);
        }

        RecordRipostes(result.Ripostes);
        _spotted.AddRange(result.Sighted.Select(unit => unit.Id));
        (_eventHeadline, _eventDetails) = ActionEvents(result);
        DropRefusedSelection();
        Refresh();
    }

    /// <summary>
    /// Bandeau d'événements d'une action : en titre, les unités repérées par la vue s'il y en a, sinon « Événements de
    /// l'action de P4 : » ; puis les événements de connaissance tels que le moteur les écrit
    /// (<see cref="UnitActionResult.Events"/> : révélations par blocage, rencontres, repérages, contacts, disparitions, puis ripostes),
    /// une phrase par ligne ; rien sans événement. Des ripostes sont annoncées dès le titre (« Action de P3 ; riposte de H3. »).
    /// </summary>
    private static (string Headline, string Details) ActionEvents(UnitActionResult result)
    {
        if (result.Events.Count == 0)
        {
            return (string.Empty, string.Empty);
        }

        string headline = result.Sighted.Count > 0
            ? $"{Names(result.Sighted)} {Agreed("repérée", result.Sighted.Count)} par la vue de {result.Unit}."
            : $"Événements de l'action de {result.Unit} :";
        if (result.Ripostes.Shots.Count > 0)
        {
            headline = $"{(result.Sighted.Count > 0 ? headline.TrimEnd('.') : $"Action de {result.Unit}")} ; {RiposteNames(result.Ripostes)}.";
        }

        return (headline, string.Join("\n", result.Events));
    }

    private static string Names(IEnumerable<KnownUnit> units) => string.Join(", ", units.Select(unit => unit.Id));

    private static string Agreed(string word, int count) => count > 1 ? $"{word}s" : word;

    /// <summary>Passe au pas suivant de la relecture, ou la termine après le dernier.</summary>
    internal void AdvanceReplay()
    {
        if (_replay is null)
        {
            return;
        }

        if (!_replay.Advance())
        {
            EndReplay();
        }

        Refresh();
    }

    /// <summary>Termine la relecture : l'état final s'affiche (clic, touche, ou contrôle fumée).</summary>
    internal void FinishReplay()
    {
        if (_replay is not null)
        {
            EndReplay();
            Refresh();
        }
    }

    /// <summary>Fin de la relecture : le compte rendu de l'ordre entre au journal, ses ripostes au journal des tirs, et l'état final s'affichera.</summary>
    private void EndReplay()
    {
        WalkResult result = _replay!.Result;
        _replay = null;
        RecordWalk(result);
    }

    /// <summary>
    /// Efface le bandeau d'événements et les repères « repérée » : chaque commande repart d'un bandeau vide, replié, qui
    /// montre de nouveau les événements et non le journal (LOT-1T v1.1, §6). Les marques de tir du plateau (LOT-1W) disparaissent aussi.
    /// </summary>
    private void ClearEvents()
    {
        _eventHeadline = string.Empty;
        _eventDetails = string.Empty;
        _spotted.Clear();
        _shotMarks = [];
        _ui.ResetEventView();
    }

    /// <summary>Cases visitées par le centre de l'unité : départ, case intermédiaire du passage d'un pas diagonal, arrivée de chaque pas.</summary>
    private static List<GridPosition> TraceOf(GridPosition start, PathOutcome execution)
    {
        var cells = new List<GridPosition> { start };
        foreach (StepOutcome step in execution.Steps.Where(step => step.Accepted))
        {
            if (step.Passage is Direction passage)
            {
                cells.Add(cells[^1].Step(passage));
            }

            cells.Add(step.State.Position);
        }

        return cells;
    }

    /// <summary>Clic droit : désélectionne. Il ne défait jamais un déplacement (convention de Kowlting).</summary>
    private void Deselect()
    {
        Selected = null;
        _firing = false;
        Trace = [];
        ClearEvents();
        LastResult = "Aucune unité sélectionnée (clic droit).";
        Refresh();
    }

    /// <summary>
    /// Survol : il ne modifie ni l'état de la bataille ni la sélection et ne coûte rien ; il change le dessin et désigne
    /// la case que vise le clic. La case survolée est celle de la règle à trois niveaux (<see cref="PickAt"/>), avec une
    /// tolérance (correctif ergonomique du lot 1S) : si le pointeur n'a bougé que de <see cref="RetentionStepPixels"/>
    /// pixels au plus depuis la dernière lecture (vue ou unités changées sous un pointeur immobile comprises), la case déjà
    /// survolée est gardée, quand aucune silhouette ne contient le pointeur, tant que la règle la donne encore à
    /// <see cref="BattleBoard.RetentionPixels"/> pixels du pointeur (<see cref="BattleBoard.StablePickAt"/>) ; sur une
    /// silhouette, la règle s'applique au point même. Après un plus grand déplacement, la règle s'applique au point même.
    /// La lecture se fait dans le mode de ciblage effectif (<see cref="Targeting"/>) ; en mode terrain, aucune silhouette
    /// ne compte et la tolérance s'applique partout. Le clic passe par cette méthode (<see cref="AimClick"/>) : il vise la
    /// case que le survol montre, dans les deux modes.
    /// </summary>
    private void UpdateHover()
    {
        GridPosition? kept = _pointer is Vector2 now && _hoverPointer is Vector2 before && now.DistanceTo(before) <= RetentionStepPixels
            ? Hovered
            : null;
        GridPosition? hovered = _pointer is Vector2 pointer ? _board.StablePickAt(DisplayedUnits, View.Map, pointer, kept, Targeting, _firing) : null;
        _hoverPointer = _pointer;
        if (hovered != Hovered)
        {
            Hovered = hovered;
            if (_firing)
            {
                // L'aperçu du tir suit l'ennemi survolé : le panneau de combat est relu.
                RefreshCombat();
            }

            QueueRedraw();
        }
    }

    /// <summary>
    /// Journal des événements visibles du Joueur, dans l'ordre du moteur ; les tirs et ripostes de la phase Hostile
    /// (<see cref="BattleProgress.Shots"/>) s'y inscrivent juste après l'entrée dans cette phase, où ils ont eu lieu, puis,
    /// si la bataille s'achève, l'annonce de son issue.
    /// </summary>
    private void AppendVisibleEvents(BattleProgress progress)
    {
        List<PhaseEvent> events = progress.EventsVisibleTo(Side.Player).ToList();
        int hostile = events.FindIndex(phaseEvent => phaseEvent.Kind == PhaseEventKind.PhaseEntered && phaseEvent.Side == Side.Hostile);
        for (int index = 0; index < events.Count; index++)
        {
            AddJournal([events[index].Message]);
            if (index == hostile)
            {
                progress.Shots.ToList().ForEach(shot => AddJournal([shot.Message]));
            }
        }

        if (hostile < 0)
        {
            progress.Shots.ToList().ForEach(shot => AddJournal([shot.Message]));
        }

        if (progress.Accepted && progress.State.Status == BattleStatus.Ended)
        {
            AddJournal([BattleRules.OutcomeMessage(progress.State.Outcome!.Value)]);
        }
    }

    /// <summary>Une sélection que le moteur n'accepte plus (unité hors de combat, bataille terminée) est effacée.</summary>
    private void DropRefusedSelection()
    {
        if (Selected is UnitId selected && !BattleRules.CheckSelection(State, selected).Accepted)
        {
            Selected = null;
            _firing = false;
        }
    }

    /// <summary>Ajoute une entrée au journal : ses lignes, dans l'ordre du moteur ; son message est ces lignes jointes par une espace.</summary>
    private void AddJournal(IReadOnlyList<string> lines)
    {
        _journalLines.Add(lines);
        _journal.Add(string.Join(" ", lines));
    }

    /// <summary>
    /// Relit la vue du Joueur et, si besoin, la zone de l'unité sélectionnée, puis met à jour le message, l'indicateur
    /// de tour, le bandeau, le panneau et le journal de débogage, et le dessin.
    /// </summary>
    private void Refresh()
    {
        View = State.ViewOf(Side.Player);

        // Le mode « orienter vers une case » n'existe qu'avec une unité sélectionnée, hors relecture.
        Orienting &= Selected is not null && _replay is null;
        _firing &= Selected is not null && _replay is null && State.IsCombat && State.Status != BattleStatus.Ended;
        if (Selected is not UnitId walker)
        {
            Zone = null;
            _zoneMode = null;
        }
        else if (Zone?.Unit != walker || !ReferenceEquals(_zoneState, State))
        {
            Zone = BattleRules.ComputeReachableZone(State, walker);
            _zoneState = State;

            // Mode de déplacement de la posture courante, que seul le moteur connaît, pour le panneau ; absent si la zone est refusée.
            _zoneMode = Zone.Mode;
        }

        _ui.Message.Text = ShownResult;
        bool suspended = ShownStatus == BattleStatus.Suspended;
        bool ended = ShownStatus == BattleStatus.Ended;
        _ui.SetTurn(suspended
            ? $"Tour {State.Turn} — {BattleRules.SuspendedMessage}"
            : ended ? $"Tour {State.Turn} — Bataille terminée : {(State.Outcome == BattleOutcome.Victory ? "victoire" : "défaite")}"
            : State.ActiveSide == Side.Player ? $"Tour {State.Turn} — Phase du Joueur" : $"Tour {State.Turn} — Phase : {BattleRules.Label(State.ActiveSide)}",
            suspended || (ended && State.Outcome == BattleOutcome.Defeat));
        RefreshBanner();
        if (_replay is { } replay)
        {
            _ui.ShowEvents(replay.Headline, replay.Details);
        }
        else if (Orienting && Selected is UnitId turner)
        {
            // Consigne du mode, à la place des événements de la commande précédente, qui ne sont pas effacés.
            _ui.ShowEvents($"Orienter {turner} vers une case : clic gauche sur la case visée.",
                "La flèche montre la face visée ; le moteur décide du coût et des refus. Échap, clic droit ou F : annuler.");
        }
        else
        {
            _ui.ShowEvents(_eventHeadline, _eventDetails);
        }

        var hud = new StringBuilder();
        hud.Append("Bastion — scène de bataille (MEC-0006, tranches I1 à I3 ; MEC-0007)\n");
        hud.Append($"Scénario : {BattleScenarios.Title(Scenario)} (touche {BattleScenarios.KeyName(Scenario)})\n");
        hud.Append($"Tour : {State.Turn}\n");
        hud.Append($"Phase : {(suspended || ended ? "aucune" : BattleRules.Label(State.ActiveSide))}\n");
        hud.Append($"Statut : {StatusText()}\n\n");
        if (Selected is UnitId selected && DisplayedUnits.FirstOrDefault(unit => unit.Id == selected) is { Resources: { } resources } unit)
        {
            hud.Append($"Unité sélectionnée : {unit.Id}\n");
            hud.Append($"  état : {BattleRules.Label(unit.Condition)}\n");
            hud.Append($"  posture : {BattleRules.Label(unit.Posture)}\n");
            hud.Append($"  TU : {resources.Tu} / {resources.MaxTu}\n");
            hud.Append($"  énergie : {resources.Energy} / {resources.MaxEnergy}\n");
            hud.Append($"  case : {unit.Position}, face : {unit.Orientation}\n");
            hud.Append(_replay is null ? $"  {Zone!.Message}\n" : "  zone atteignable : affichée après la relecture\n");
            if (_replay is null && _zoneMode is LocomotionMode mode)
            {
                hud.Append($"  mode de déplacement : {BattleRules.Label(mode)} ({BattleRules.Label(unit.Posture)})\n");
            }
        }
        else
        {
            hud.Append("Unité sélectionnée : aucune\n");
        }

        hud.Append($"\nDernier résultat : {ShownResult}\n");
        hud.Append($"Chemin exécuté : {ExecutedPathText()}\n\n");
        hud.Append("Clic gauche : sélectionner une unité du Joueur, ou marcher vers une case verte\n");
        hud.Append("Clic droit : désélectionner\n");
        hud.Append("T : terminer la phase du Joueur\n");
        hud.Append("R : réinitialiser le scénario (débogage)\n");
        hud.Append("5 : bataille principale\n");
        hud.Append("6 : variante 6\n");
        hud.Append("7 : variante 7\n");
        hud.Append("8 : bataille de marche\n");
        hud.Append("9 : bataille à unités cachées\n");
        hud.Append("0 : observation tactique\n");
        hud.Append("A : scénario de combat (MEC-0008)\n");
        hud.Append("D / G / C : mettre le soldat sélectionné debout, à genou, couché\n");
        hud.Append("Z / X : pivoter le soldat sélectionné à gauche, à droite\n");
        hud.Append("F : orienter le soldat sélectionné vers une case (puis clic gauche ; Échap ou clic droit : annuler)\n");
        if (State.IsCombat)
        {
            hud.Append("S : mode tir (clic gauche sur un ennemi connu : tirer ; S, Échap ou clic droit : quitter)\n");
            hud.Append("I / V : tir instantané / visé\n");
            hud.Append("L : recharger le soldat sélectionné\n");
        }

        hud.Append("Échap : retour au prototype");
        _ui.Hud.Text = hud.ToString();
        _ui.ConsultedView.Text = ConsultedText();

        _ui.Journal.Text = "Journal du Joueur (événements visibles) :\n" + string.Join("\n", _journalLines.TakeLast(JournalLines).SelectMany(lines => lines));
        _ui.ShowHistory(_journalLines);
        RefreshCombat();
        UpdateHover();
        QueueRedraw();
    }

    /// <summary>
    /// Bandeau : identité et ressources de l'unité sélectionnée, lues dans la vue du Joueur (pendant une relecture, celle
    /// d'après le pas rejoué) ; sinon une invite.
    /// </summary>
    private void RefreshBanner()
    {
        if (Selected is UnitId selected && DisplayedUnits.FirstOrDefault(unit => unit.Id == selected) is { } unit)
        {
            UnitResources? resources = unit.Resources;
            _ui.ShowUnit(
                $"{unit.Id} — {BattleRules.Label(unit.Side)}",
                $"État : {BattleRules.Label(unit.Condition)}\nPosture : {BattleRules.Label(unit.Posture)}",
                resources is null ? "—" : $"{resources.Tu} / {resources.MaxTu}",
                resources?.Tu ?? 0,
                resources?.MaxTu ?? 1,
                resources is null ? "—" : $"{resources.Energy} / {resources.MaxEnergy}",
                resources?.Energy ?? 0,
                resources?.MaxEnergy ?? 1);
        }
        else
        {
            _ui.ShowInvite("Aucune unité sélectionnée", "Clic gauche sur une unité du Joueur (jaune) pour la sélectionner.");
        }

        _ui.ShowActions(ShownStatus == BattleStatus.Ended
            ? null
            : ActionsOf(Selected is UnitId chosen ? DisplayedUnits.FirstOrDefault(unit => unit.Id == chosen) : null));
        _ui.ShowOrienting(Orienting);
    }

    /// <summary>
    /// Rangée d'actions d'une unité sélectionnée : seulement pour un soldat du Joueur, non réduit à un corps, dont la vue
    /// donne le profil (touche 0) ; ses coûts sont lus dans ce profil, tels que le scénario les configure. Sinon
    /// <c>null</c>, et la rangée reste masquée (touches 5 à 9 inchangées).
    /// </summary>
    private static UnitActions? ActionsOf(KnownUnit? unit)
    {
        if (unit is not { Side: Side.Player, Profile: { } profile } || unit.Condition is UnitCondition.Dead or UnitCondition.Unconscious)
        {
            return null;
        }

        var costs = Enum.GetValues<Posture>().Where(posture => posture != unit.Posture)
            .ToDictionary(posture => posture, posture => profile.PostureCosts.Of(unit.Posture, posture));
        return new UnitActions(unit.Posture, costs, profile.RotationTuPerEighth);
    }

    /// <summary>Choix du camp consulté dans le panneau de débogage (M7-C10) : sans effet sur le plateau ni sur le jeu.</summary>
    private void ConsultSide(Side side)
    {
        _consultedSide = side;
        _ui.ShowConsultedSide(side);
        _ui.ConsultedView.Text = ConsultedText();
    }

    /// <summary>
    /// Vue consultée en débogage : pour le Joueur, un renvoi au plateau, qui la montre déjà ; pour un autre camp, ses
    /// unités connues, telles que <see cref="BattleState.ViewOf"/> les rend pour l'état courant (pendant une relecture,
    /// l'état final de l'ordre). Ce texte n'existe que dans le panneau de débogage.
    /// </summary>
    private string ConsultedText()
    {
        if (_consultedSide == Side.Player)
        {
            return "Vue du Joueur : celle du plateau.";
        }

        SideView view = State.ViewOf(_consultedSide);
        var text = new StringBuilder($"Vue du camp {BattleRules.Label(_consultedSide)} (débogage{(_replay is null ? string.Empty : ", état final de l'ordre rejoué")}) — "
            + $"{view.Units.Count} {(view.Units.Count > 1 ? "unités connues" : "unité connue")} :");
        foreach (KnownUnit unit in view.Units)
        {
            string source = unit.Bases.Count == 0 ? "—" : string.Join(", ", unit.Bases.Select(BattleBoard.BasisLabel));
            text.Append($"\n{unit.Id} — {BattleRules.Label(unit.Side)}, {BattleRules.Label(unit.Condition)}, {BattleRules.Label(unit.Posture)}, "
                + $"{unit.Position}, face {unit.Orientation} ; source : {source}");
        }

        return text.ToString();
    }

    /// <summary>
    /// Pas du dernier déplacement tracé, avec le passage de chaque pas diagonal, ou « aucun ». Pendant la relecture, seuls
    /// les pas déjà rejoués, suivis de « (relecture en cours) » : comme le message et le journal, le panneau de débogage
    /// n'annonce rien d'un pas, ni la suite ni un refus, avant qu'il soit montré ; la valeur finale revient à la fin de la
    /// relecture, naturelle ou forcée.
    /// </summary>
    private string ExecutedPathText()
    {
        if (_replay is { } replay)
        {
            return $"{AcceptedStepsText(replay.ReplayedSteps.Select(step => step.Outcome))} (relecture en cours)";
        }

        return Trace.Count == 0 || LastWalk?.Order?.Execution is not PathOutcome execution ? "aucun" : AcceptedStepsText(execution.Steps);
    }

    /// <summary>Pas acceptés, séparés par une flèche, avec le passage de chaque pas diagonal ; « aucun » s'il n'y en a pas.</summary>
    private static string AcceptedStepsText(IEnumerable<StepOutcome> steps)
    {
        string[] accepted = steps.Where(step => step.Accepted)
            .Select(step => step.Passage is Direction passage ? $"{step.Direction} par {passage}" : step.Direction.ToString())
            .ToArray();
        return accepted.Length == 0 ? "aucun" : string.Join(" → ", accepted);
    }

    private string StatusText() => ShownStatus switch
    {
        BattleStatus.Created => "créée, non commencée",
        BattleStatus.AwaitingPlayer => "en attente des ordres du Joueur",
        BattleStatus.Suspended => BattleRules.SuspendedMessage,
        BattleStatus.Ended => State.Outcome is BattleOutcome outcome ? $"terminée. {BattleRules.OutcomeMessage(outcome)}" : "terminée",
        _ => State.Status.ToString(),
    };
}

/// <summary>
/// Relecture pas à pas d'un ordre de marche (restitution R2 ; mandat LOT-1S, §6 ;
/// <c>docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md</c>, §4), tirée de la seule restitution publique du moteur (<see cref="WalkResult.Steps"/>) : pour chaque pas exécuté, accepté ou refusé,
/// la vue du Joueur après le pas (position et face du marcheur, unités révélées, disparitions), les unités rencontrées
/// pendant ce pas, montrées le temps de ce pas seulement, et la portion où chaque rencontre ou révélation survient,
/// située au sol grâce au passage retenu (<see cref="WalkStepReport.Passage"/>). Aucune position n'est gardée d'un pas
/// à l'autre pour une unité qui n'est plus dans la vue (S12).
/// </summary>
internal sealed class WalkReplay
{
    private readonly List<GridPosition> _starts = [];

    internal WalkReplay(WalkResult result, GridPosition start)
    {
        Result = result;
        _starts.Add(start);
        foreach (WalkStepReport step in result.Steps)
        {
            _starts.Add(step.Outcome.State.Position);
        }

        Show(0);
    }

    /// <summary>Résultat de l'ordre rejoué ; son compte rendu entre au journal à la fin de la relecture.</summary>
    internal WalkResult Result { get; }

    /// <summary>Rang du pas rejoué, à partir de 0.</summary>
    internal int Index { get; private set; }

    /// <summary>Instant (horloge monotone, en microsecondes) de la première image où le pas rejoué est montré ; <c>null</c> avant.</summary>
    internal ulong? StepShownAtUsec { get; set; }

    /// <summary>Restitution du pas rejoué.</summary>
    internal WalkStepReport Step => Result.Steps[Index];

    /// <summary>Unités montrées : vue du Joueur après le pas, plus les rencontrées du pas, dans l'ordre des identifiants.</summary>
    internal IReadOnlyList<KnownUnit> Units { get; private set; } = [];

    /// <summary>Cases parcourues jusqu'au pas rejoué compris, case du passage de chaque pas diagonal comprise.</summary>
    internal IReadOnlyList<GridPosition> Trace { get; private set; } = [];

    /// <summary>Portions du pas rejoué où une unité est rencontrée ou révélée par blocage.</summary>
    internal IReadOnlyList<PortionMark> Portions { get; private set; } = [];

    /// <summary>Unités repérées par la vue pendant le pas rejoué (source vue), qui reçoivent le repère « ! » le temps du pas.</summary>
    internal IReadOnlyList<UnitId> Spotted { get; private set; } = [];

    /// <summary>Marques des ripostes provoquées par le pas rejoué (M8-C18), dans l'ordre de leur résolution.</summary>
    internal IReadOnlyList<ShotMark> Shots { get; private set; } = [];

    /// <summary>
    /// Détail du bandeau d'événements pendant la relecture : message de MEC-0003 du pas, puis chacun de ses événements
    /// (découvertes par la vue et ripostes comprises, écrites par le moteur), un par ligne, cause de l'interruption écrite par le moteur au pas où la marche s'arrête, puis l'invite à terminer
    /// la relecture.
    /// </summary>
    internal string Details
    {
        get
        {
            List<string> lines = [Step.Outcome.Message, .. Step.Events];
            if (Result.Interruption is { } interruption && interruption.StepIndex == Index)
            {
                lines.Add(interruption.Message);
            }

            lines.Add("Clic ou Échap : fin de la relecture. Autre touche : fin, puis commande.");
            return string.Join("\n", lines);
        }
    }

    /// <summary>Pas déjà rejoués, jusqu'au pas montré compris.</summary>
    internal IEnumerable<WalkStepReport> ReplayedSteps => Result.Steps.Take(Index + 1);

    /// <summary>Message affiché pendant la relecture, à la place du compte rendu : unité et destination de l'ordre.</summary>
    internal string Announcement => $"Ordre de marche de {Result.Unit} vers {Result.Destination} : relecture pas à pas.";

    /// <summary>Titre du bandeau d'événements : unité, rang du pas et nombre de pas du chemin prévu, puis les ripostes du pas rejoué.</summary>
    internal string Headline =>
        $"Relecture de l'ordre de {Result.Unit} : pas {Index + 1} sur {Result.Order?.Path?.Steps.Count ?? Result.Steps.Count}"
        + (Shots.Count > 0 ? $" ; {BattleScene.RiposteNames(Step.Ripostes)}" : string.Empty);

    /// <summary>Passe au pas suivant ; faux après le dernier pas, la relecture étant alors terminée.</summary>
    internal bool Advance()
    {
        if (Index + 1 >= Result.Steps.Count)
        {
            return false;
        }

        Show(Index + 1);
        return true;
    }

    private void Show(int index)
    {
        Index = index;
        WalkStepReport step = Result.Steps[index];
        Spotted = step.Sighted.Select(unit => unit.Id).ToList();
        Shots = step.Ripostes.Shots.Select(shot => BattleScene.MarkOf(shot, byPlayer: false)).ToList();

        // Une unité rencontrée et encore vue après le pas garde sa fiche de la vue, à laquelle s'ajoute la source
        // « rencontre » le temps du pas ; une unité rencontrée qui n'est plus vue après le pas n'est montrée que pendant lui.
        var encountered = step.Encountered.Select(revealed => revealed.Unit).ToList();
        Units = step.View.Units
            .Select(unit => encountered.Any(met => met.Id == unit.Id) && !unit.Bases.Contains(KnowledgeBasis.Encounter)
                ? unit with { Bases = [.. unit.Bases, KnowledgeBasis.Encounter] }
                : unit)
            .Concat(encountered.Where(met => step.View.Units.All(unit => unit.Id != met.Id)))
            .OrderBy(unit => unit.Id)
            .ToList();

        var trace = new List<GridPosition> { _starts[0] };
        foreach (WalkStepReport done in Result.Steps.Take(index + 1).Where(done => done.Outcome.Accepted))
        {
            if (done.Outcome.Passage is Direction passage)
            {
                trace.Add(trace[^1].Step(passage));
            }

            trace.Add(done.Outcome.State.Position);
        }

        Trace = trace.Count > 1 ? trace : [];

        GridPosition start = _starts[index];
        GridPosition arrival = start.Step(step.Outcome.Direction);
        Portions = step.RevealedByObstruction.Concat(step.Encountered)
            .Select(revealed => revealed.Portion)
            .Distinct()
            .Order()
            .Select(portion => portion switch
            {
                StepPortion.Rotation => new PortionMark(portion, start, start),
                StepPortion.FirstTranslation when step.Passage is Direction passage => new PortionMark(portion, start, start.Step(passage)),
                StepPortion.FirstTranslation => new PortionMark(portion, start, arrival),
                _ => new PortionMark(portion, step.Passage is Direction second ? start.Step(second) : start, arrival),
            })
            .ToList();
    }
}
