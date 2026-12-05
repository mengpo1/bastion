using System.Text;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Scène de bataille du prototype (MEC-0006 ; tranche I1, mandat LOT-1Q-I1, §3.6 ; tranche I2, mandat LOT-1R, §7),
/// ouverte par la touche 5 depuis la scène du prototype. Quatre scénarios fixes (<see cref="BattleScenarios"/>) se
/// chargent par les touches 5 à 8 ; ce sont des données de test, et non des règles. Toutes les règles (validation,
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

    /// <summary>Marges de la zone du plateau : bord gauche et droit, haut (sous le message), au-dessus du bandeau.</summary>
    private const float AreaSideMargin = 16f;

    private const float AreaTop = 64f;

    private readonly List<string> _journal = [];
    private BattleInterface _ui = null!;
    private BattleBoard _board = null!;
    private bool _leftPressed;
    private GridPosition? _pressedCell;
    private bool _middlePressed;
    private Vector2? _pointer;
    private BattleState? _zoneState;

    /// <summary>Touche du scénario chargé : 5, 6, 7 ou 8.</summary>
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

    /// <summary>Unité sélectionnée, acceptée par le moteur, ou <c>null</c>.</summary>
    internal UnitId? Selected { get; private set; }

    /// <summary>
    /// Zone atteignable de l'unité sélectionnée, rendue par le moteur (acceptée ou refusée), ou <c>null</c> sans sélection.
    /// Ses cases sont dessinées, et un clic sur l'une d'elles est un ordre de marche : le même ensemble sert aux deux.
    /// </summary>
    internal ReachableZone? Zone { get; private set; }

    /// <summary>Dernier ordre de marche soumis au moteur depuis le chargement du scénario, ou <c>null</c>.</summary>
    internal WalkResult? LastWalk { get; private set; }

    /// <summary>
    /// Cases parcourues par le centre de l'unité pendant le dernier déplacement exécuté, case intermédiaire du passage
    /// de chaque pas diagonal comprise, dans l'ordre ; vide après toute autre action.
    /// </summary>
    internal IReadOnlyList<GridPosition> Trace { get; private set; } = [];

    /// <summary>Case survolée par le pointeur, ou <c>null</c> hors de la carte ou sur l'interface.</summary>
    internal GridPosition? Hovered { get; private set; }

    /// <summary>Dernier résultat affiché : un seul message à la fois, remplacé par le suivant.</summary>
    internal string LastResult { get; private set; } = string.Empty;

    /// <summary>
    /// Journal du Joueur : messages des événements qui lui sont visibles et des déplacements exécutés, depuis le
    /// chargement du scénario.
    /// </summary>
    internal IReadOnlyList<string> Journal => _journal;

    /// <summary>Texte du panneau du lot 1R, inchangé, montré dans le panneau de débogage et tenu à jour même masqué.</summary>
    internal string HudText => _ui.Hud.Text;

    /// <summary>Journal affiché, inchangé, montré dans le panneau de débogage et tenu à jour même masqué.</summary>
    internal string JournalText => _ui.Journal.Text;

    /// <summary>Projection courante du plateau : orientation, zoom et panoramique.</summary>
    internal ViewProjection Projection => _board.Projection;

    /// <summary>Hauteur de la dalle d'un corps sur le plateau, en millimètres.</summary>
    internal float CorpseHeightMm => _board.CorpseHeightMm;

    /// <summary>Vrai tant que l'utilisateur n'a ni zoomé ni déplacé la vue : un redimensionnement recadre alors le plateau.</summary>
    internal bool ViewFitted { get; private set; } = true;

    internal BattleInterface Interface => _ui;

    internal bool DebugVisible => _ui.DebugVisible;

    /// <summary>Nombre de bascules du plein écran demandées (F11 ou bouton) : sans affichage, seule trace observable.</summary>
    internal int FullscreenToggles { get; private set; }

    internal string TurnText => _ui.Turn.Text;

    internal string MessageText => _ui.Message.Text;

    /// <summary>Zone utile du plateau : la fenêtre, moins le haut des messages et le bandeau.</summary>
    internal Rect2 BoardArea
    {
        get
        {
            Vector2 size = GetViewportRect().Size;
            return new Rect2(AreaSideMargin, AreaTop, size.X - (2f * AreaSideMargin),
                size.Y - AreaTop - BattleInterface.BannerHeight - BattleInterface.Margin);
        }
    }

    /// <summary>Cases infranchissables et murs dessinés atténués parce qu'ils masquent la case survolée ou une unité connue.</summary>
    internal HashSet<(GridPosition Cell, Direction? Edge)> MaskingVolumes => _board.MaskingVolumes(Frame());

    /// <summary>Unités non-Joueur dessinées atténuées parce qu'elles masquent la case survolée ou l'unité sélectionnée.</summary>
    internal HashSet<UnitId> MaskingUnits => _board.MaskingUnits(Frame());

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
            PointerLeftBoard: PointerLeftBoard));
        GetViewport().SizeChanged += OnViewportResized;
        Load(BattleScenarios.Main, "Bataille principale chargée (touche 5).");
    }

    public override void _ExitTree() => GetViewport().SizeChanged -= OnViewportResized;

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            // Clic gauche au relâchement, seulement si l'enfoncement visait la même case (convention de Kowlting).
            // Un enfoncement sur l'interface n'atteint pas le plateau : son relâchement n'y produit rien.
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                _leftPressed = true;
                _pressedCell = ClickedCell(press.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release:
                if (_leftPressed)
                {
                    _leftPressed = false;
                    GridPosition cell = ClickedCell(release.Position);
                    if (cell == _pressedCell)
                    {
                        LeftClick(cell);
                    }
                }

                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }:
                Deselect();
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Middle } middle:
                _middlePressed = middle.Pressed;
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown, Pressed: true } wheel:
                float notches = wheel.Factor > 0f ? wheel.Factor : 1f;
                ZoomAt(wheel.Position, Mathf.Pow(ZoomStep, wheel.ButtonIndex == MouseButton.WheelUp ? notches : -notches));
                break;
            case InputEventMouseMotion motion:
                if (_middlePressed || (motion.ButtonMask & MouseButtonMask.Middle) != 0)
                {
                    PanBy(motion.Relative);
                }

                _pointer = motion.Position;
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

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, GetViewportRect().Size), BattleBoard.BackgroundColor);
        _board.Draw(this, Frame());
    }

    // ------------------------------------------------------------------------------------------------
    // Visée : seul passage entre l'écran et les cases, par la projection du plateau.
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Case visée par un point de l'écran, au clic comme au survol (décision M2, option B, règle à trois niveaux) : celle
    /// du soldat du Joueur ni mort ni inconscient dessiné le plus devant dont la silhouette contient le point, même à travers une
    /// autre unité dessinée devant lui ; sinon celle de toute autre unité, corps compris, dessinée le plus devant dont la
    /// silhouette contient le point ; sinon la case du sol sous le point ; <c>null</c> hors de la carte.
    /// </summary>
    internal GridPosition? PickAt(Vector2 screen) => _board.PickAt(View, screen);

    /// <summary>Centre du losange au sol d'une case, à l'écran, dans la vue courante.</summary>
    internal Vector2 ScreenPointOf(GridPosition cell) => _board.ScreenPointOf(cell);

    /// <summary>
    /// Case d'un enfoncement ou d'un relâchement du clic gauche : celle que vise <see cref="PickAt"/> ; hors de la
    /// carte, la case brute, non bornée, du sol sous le pointeur. Comme au lot 1R, deux points hors de la carte ne font
    /// un clic que s'ils sont dans la même case brute ; ce clic-là reçoit le message « Clic hors de la carte ».
    /// </summary>
    private GridPosition ClickedCell(Vector2 screen) => PickAt(screen) ?? Projection.CellAt(screen);

    private BoardFrame Frame()
    {
        Rect2 area = BoardArea;
        return new BoardFrame(View, Zone, Trace, Selected, Hovered, DebugVisible, area.Position, area.Size);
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
        }

        if (ScenarioKey(key) is int scenario)
        {
            Load(scenario, $"{Capitalized(BattleScenarios.Title(scenario))} chargée (touche {scenario}).");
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
    /// Scénario d'une touche 5 à 8 de la rangée des chiffres, reconnue par son libellé (clavier QWERTY) ou par sa
    /// position (clavier AZERTY, où ces touches donnent « ( », « - », « è » et « _ » sans la touche Maj) ; sinon
    /// <c>null</c>. Le « - » de la rangée des chiffres n'est donc pas une touche de zoom : seul le − du pavé l'est.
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
        Projection.Fit(area.Position, area.Size, Mathf.Max(_board.WallHeightMm, tallest), LabelReservePixels);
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
    private void Load(int scenario, string message)
    {
        BattleCreation creation = BattleRules.Create(BattleScenarios.For(scenario));
        if (creation.State is null)
        {
            throw new InvalidOperationException(
                $"Scénario de bataille {scenario} refusé par le moteur : {string.Join(" ", creation.Errors.Select(error => error.Message))}");
        }

        BattleProgress begun = BattleRules.Begin(creation.State);
        Scenario = scenario;
        State = begun.State;
        Selected = null;
        LastWalk = null;
        Trace = [];
        _journal.Clear();
        AppendVisibleEvents(begun);
        LastResult = $"{message} {begun.Message}";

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

    /// <summary>Fin de la phase du Joueur, par le moteur ; une sélection que le moteur n'accepte plus est effacée.</summary>
    private void EndPlayerPhase()
    {
        BattleProgress progress = BattleRules.EndPlayerPhase(State);
        State = progress.State;
        Trace = [];
        AppendVisibleEvents(progress);
        LastResult = progress.Message;
        if (Selected is UnitId selected && !BattleRules.CheckSelection(State, selected).Accepted)
        {
            Selected = null;
        }

        Refresh();
    }

    /// <summary>
    /// Clic gauche sur une case. Une case de la zone atteignable de l'unité sélectionnée reçoit un ordre de marche ;
    /// sinon, une case qui porte des unités connues est une demande de sélection ; sinon, la case vide reçoit un ordre
    /// de marche, que le moteur refuse et dont le refus s'affiche, sauf si la bataille n'a pas de marche : le clic garde
    /// alors son effet de la tranche I1.
    /// </summary>
    private void LeftClick(GridPosition? target)
    {
        Trace = [];
        if (target is not GridPosition cell || !View.Map.Contains(cell))
        {
            LastResult = "Clic hors de la carte : aucune sélection.";
            Refresh();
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
    /// Ordre de marche soumis au moteur. S'il exécute au moins un pas, l'état du moteur remplace l'état courant, les
    /// cases parcourues forment la trace et le compte rendu entre au journal ; sinon rien ne change que le message.
    /// </summary>
    private void Walk(UnitId walker, GridPosition destination)
    {
        GridPosition start = View.Units.First(unit => unit.Id == walker).Position;
        WalkResult result = BattleRules.OrderWalk(State, walker, destination);
        LastWalk = result;
        LastResult = result.Message;
        if (result.Order?.Execution is PathOutcome execution && execution.Steps.Any(step => step.Accepted))
        {
            State = result.State;
            Trace = TraceOf(start, execution);
            _journal.Add(result.Message);
        }

        Refresh();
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
        Trace = [];
        LastResult = "Aucune unité sélectionnée (clic droit).";
        Refresh();
    }

    /// <summary>Survol : il ne décide, ne modifie et ne coûte rien ; il ne change que le dessin.</summary>
    private void UpdateHover()
    {
        GridPosition? hovered = _pointer is Vector2 pointer ? PickAt(pointer) : null;
        if (hovered != Hovered)
        {
            Hovered = hovered;
            QueueRedraw();
        }
    }

    private void AppendVisibleEvents(BattleProgress progress) =>
        _journal.AddRange(progress.EventsVisibleTo(Side.Player).Select(phaseEvent => phaseEvent.Message));

    /// <summary>
    /// Relit la vue du Joueur et, si besoin, la zone de l'unité sélectionnée, puis met à jour le message, l'indicateur
    /// de tour, le bandeau, le panneau et le journal de débogage, et le dessin.
    /// </summary>
    private void Refresh()
    {
        View = State.ViewOf(Side.Player);
        if (Selected is not UnitId walker)
        {
            Zone = null;
        }
        else if (Zone?.Unit != walker || !ReferenceEquals(_zoneState, State))
        {
            Zone = BattleRules.ComputeReachableZone(State, walker);
            _zoneState = State;
        }

        _ui.Message.Text = LastResult;
        bool suspended = State.Status == BattleStatus.Suspended;
        _ui.SetTurn(suspended
            ? $"Tour {State.Turn} — {BattleRules.SuspendedMessage}"
            : State.ActiveSide == Side.Player ? $"Tour {State.Turn} — Phase du Joueur" : $"Tour {State.Turn} — Phase : {BattleRules.Label(State.ActiveSide)}",
            suspended);
        RefreshBanner();

        var hud = new StringBuilder();
        hud.Append("Bastion — scène de bataille (MEC-0006, tranches I1 et I2)\n");
        hud.Append($"Scénario : {BattleScenarios.Title(Scenario)} (touche {Scenario})\n");
        hud.Append($"Tour : {State.Turn}\n");
        hud.Append($"Phase : {(State.Status == BattleStatus.Suspended ? "aucune" : BattleRules.Label(State.ActiveSide))}\n");
        hud.Append($"Statut : {StatusText(State.Status)}\n\n");
        if (Selected is UnitId selected && View.Units.FirstOrDefault(unit => unit.Id == selected) is { Resources: { } resources } unit)
        {
            hud.Append($"Unité sélectionnée : {unit.Id}\n");
            hud.Append($"  état : {BattleRules.Label(unit.Condition)}\n");
            hud.Append($"  posture : {BattleRules.Label(unit.Posture)}\n");
            hud.Append($"  TU : {resources.Tu} / {resources.MaxTu}\n");
            hud.Append($"  énergie : {resources.Energy} / {resources.MaxEnergy}\n");
            hud.Append($"  case : {unit.Position}, face : {unit.Orientation}\n");
            hud.Append($"  {Zone!.Message}\n");
        }
        else
        {
            hud.Append("Unité sélectionnée : aucune\n");
        }

        hud.Append($"\nDernier résultat : {LastResult}\n");
        hud.Append($"Chemin exécuté : {ExecutedPathText()}\n\n");
        hud.Append("Clic gauche : sélectionner une unité du Joueur, ou marcher vers une case verte\n");
        hud.Append("Clic droit : désélectionner\n");
        hud.Append("T : terminer la phase du Joueur\n");
        hud.Append("R : réinitialiser le scénario (débogage)\n");
        hud.Append("5 : bataille principale\n");
        hud.Append("6 : variante 6\n");
        hud.Append("7 : variante 7\n");
        hud.Append("8 : bataille de marche\n");
        hud.Append("Échap : retour au prototype");
        _ui.Hud.Text = hud.ToString();

        _ui.Journal.Text = "Journal du Joueur (événements visibles) :\n" + string.Join("\n", _journal.TakeLast(JournalLines));
        UpdateHover();
        QueueRedraw();
    }

    /// <summary>Bandeau : identité et ressources de l'unité sélectionnée, lues dans la vue du Joueur ; sinon une invite.</summary>
    private void RefreshBanner()
    {
        if (Selected is UnitId selected && View.Units.FirstOrDefault(unit => unit.Id == selected) is { } unit)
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
    }

    /// <summary>Pas du dernier déplacement tracé, avec le passage de chaque pas diagonal, ou « aucun ».</summary>
    private string ExecutedPathText() =>
        Trace.Count == 0 || LastWalk?.Order?.Execution is not PathOutcome execution
            ? "aucun"
            : string.Join(" → ", execution.Steps.Where(step => step.Accepted)
                .Select(step => step.Passage is Direction passage ? $"{step.Direction} par {passage}" : step.Direction.ToString()));

    private static string StatusText(BattleStatus status) => status switch
    {
        BattleStatus.Created => "créée, non commencée",
        BattleStatus.AwaitingPlayer => "en attente des ordres du Joueur",
        BattleStatus.Suspended => BattleRules.SuspendedMessage,
        _ => status.ToString(),
    };
}
