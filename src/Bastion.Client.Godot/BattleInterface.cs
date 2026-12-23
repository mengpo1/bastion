using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Commandes que l'interface de bataille transmet à la scène ; aucune ne contient de règle. Depuis le lot 1T :
/// <paramref name="ChangePosture"/> demande une posture pour l'unité sélectionnée, <paramref name="Pivot"/> la fait
/// pivoter d'un huitième de tour (vrai : à droite, sens horaire), <paramref name="ConsultSide"/> choisit la vue montrée
/// dans le panneau de débogage. Depuis le LOT-1T v1.1 (§5), <paramref name="ToggleOrient"/> ouvre ou ferme le mode
/// « orienter vers une case » de l'unité sélectionnée. Depuis le LOT-1W (<c>MEC-0008</c>), <paramref name="ToggleFire"/> ouvre ou
/// ferme le mode tir, <paramref name="SelectFireMode"/> choisit le tir instantané ou visé, <paramref name="Reload"/> demande le
/// rechargement du soldat sélectionné.
/// </summary>
internal sealed record BattleCommands(
    Action EndTurn,
    Action ToggleDebug,
    Action RotateLeft,
    Action RotateRight,
    Action ZoomIn,
    Action ZoomOut,
    Action ToggleFullscreen,
    Action PointerLeftBoard,
    Action TerrainToggled,
    Action<Posture> ChangePosture,
    Action<bool> Pivot,
    Action ToggleOrient,
    Action<Side> ConsultSide,
    Action ToggleFire,
    Action<FireMode> SelectFireMode,
    Action Reload);

/// <summary>
/// Ce que le panneau de combat montre du soldat sélectionné (LOT-1W), lu dans la vue du Joueur (<see cref="KnownUnit.Combat"/>
/// et le profil de son arme) : points de vie, caractéristiques, arme, chargeur engagé et réserve, coûts de mode. Données, pas
/// règles : le moteur décide de chaque tir et de son coût réel.
/// </summary>
internal sealed record CombatSoldierView(
    UnitId Unit,
    int HitPoints,
    int MaxHitPoints,
    int Dexterity,
    int Perception,
    string Weapon,
    int Loaded,
    int Capacity,
    IReadOnlyList<int> Spare,
    int SnapTu,
    int AimedTu,
    int ReloadTu);

/// <summary>
/// Actions offertes à l'unité sélectionnée (lot 1T, MEC-0007), lues dans sa fiche de la vue du Joueur : posture et
/// orientation courantes, coût de chaque changement de posture (<see cref="PostureCosts.Of"/>) et d'un huitième de tour
/// (<see cref="UnitProfile.RotationTuPerEighth"/>), tels que le profil les donne. Ce sont des données, pas une règle :
/// le moteur décide de chaque action et de son coût réel.
/// </summary>
internal sealed record UnitActions(Posture Current, IReadOnlyDictionary<Posture, StepCost> PostureCosts, int TuPerEighth);

/// <summary>
/// Interface de la scène de bataille (addendum correctif nº 2 du lot 1R) : message de résultat en haut à gauche,
/// indicateur de tour et bouton DEBUG en haut à droite, bandeau d'unité en bas, panneau de débogage masqué par défaut
/// sur le bord droit. Depuis le lot 1S (tranche I3), un bandeau d'événements, masqué quand il n'a rien à dire, restitue
/// la relecture d'un ordre, son interruption et ses événements de connaissance ; un bouton bascule du bandeau active le
/// ciblage du terrain (<see cref="TerrainButton"/>). Depuis le lot 1T (MEC-0007), une rangée d'actions de l'unité
/// (<see cref="ActionBar"/>) porte les trois postures et le pivotement du soldat, avec leurs coûts ; elle n'apparaît que
/// pour une unité sélectionnée qui a un profil (touche 0). Le panneau de débogage permet de consulter la vue d'un autre
/// camp. Depuis le LOT-1T v1.1 (§6), une bande de commandes de <see cref="StripHeight"/> pixels, au-dessus du bandeau
/// d'unité et hors de la zone du plateau, porte la rangée d'actions à gauche et le bandeau d'événements à droite, à
/// hauteur fixe : il ne couvre plus le plateau cadré. Replié par défaut, il montre son titre et les premières lignes
/// (cause d'une interruption, ressources restantes, ou message du pas rejoué), défile à la molette, se déplie sur
/// demande (<see cref="EventExpandButton"/>) et montre sur demande le journal du Joueur, le plus récent en premier
/// (<see cref="HistoryButton"/>). La rangée d'actions porte aussi, depuis le LOT-1T v1.1 (§5), le bouton du mode
/// « orienter vers une case » (<see cref="OrientButton"/>), enfoncé tant que le mode est actif, qui teinte alors le titre
/// du bandeau d'événements, où s'écrit la consigne du mode. Classe simple, sans script Godot : elle construit des nœuds
/// Control sous une CanvasLayer et garde leurs références ; la scène y écrit des textes déjà composés et reçoit les
/// commandes par <see cref="BattleCommands"/>.
/// </summary>
/// <remarks>
/// Valeurs reprises de Kowlting (<c>src/rendu/interface.lua</c>), par leur nom : COULEUR_BOUTON, COULEUR_TEXTE,
/// COULEUR_VOILE, COULEUR_TEXTE_ETEINT, TAILLE_FONTE 18, HAUTEUR_BARRE 120, MARGE_BANDEAU 8, TAILLE_ICONE 48,
/// ECART_ICONES 16, bouton DEBUG de 80 × 36 et pictogramme de fin de tour. Les blocs latéraux du bandeau sont plus
/// larges que les blocs de main de Kowlting (224 × 64) : ils portent trois lignes d'identité ou deux jauges.
/// </remarks>
internal sealed class BattleInterface
{
    internal const float BannerHeight = 120f; // HAUTEUR_BARRE
    internal const float Margin = 8f; // MARGE_BANDEAU

    /// <summary>Retrait gauche du bandeau d'événements : la rose des vents, centrée à 42 px du coin bas gauche du plateau, reste visible.</summary>
    private const float CompassClearance = 96f;
    internal const float IconSize = 48f; // TAILLE_ICONE
    internal const float IconGap = 16f; // ECART_ICONES
    internal const int FontSize = 18; // TAILLE_FONTE
    internal const int SmallFontSize = 16;
    internal const int DebugFontSize = 15;

    private const float SideBlockWidth = 320f;
    private const float ViewButtonSize = 40f;
    private const float ViewButtonGap = 8f;
    private const float DebugButtonWidth = 80f;
    private const float DebugButtonHeight = 36f;
    private const float DebugPanelWidth = 470f;
    private const float GaugeHeight = 14f;

    /// <summary>Largeur du panneau de combat (LOT-1W), sur le bord droit, sous l'indicateur de tour.</summary>
    internal const float CombatPanelWidth = 340f;

    /// <summary>Place que le panneau de combat prend à droite du plateau, écarts compris : le plateau cadré ne passe pas dessous.</summary>
    internal const float CombatReserve = CombatPanelWidth + Margin + 8f;

    private const float CombatPanelTop = 12f + DebugButtonHeight + 8f;

    /// <summary>
    /// Hauteur de la bande de commandes (LOT-1T v1.1, §6), entre la zone du plateau et le bandeau d'unité : celle de la
    /// rangée d'actions, que le bandeau d'événements replié ne dépasse pas (son titre et deux lignes).
    /// </summary>
    internal const float StripHeight = 88f;

    /// <summary>Écart entre la bande de commandes et ses voisins (bandeau d'unité, zone du plateau).</summary>
    internal const float StripGap = 4f;

    /// <summary>Hauteur réservée sous la zone du plateau : bandeau d'unité, bande de commandes et leurs écarts.</summary>
    internal const float BottomReserve = BannerHeight + StripGap + StripHeight + StripGap;

    // Rangée d'actions de l'unité (lot 1T) : titres de groupe, boutons à pictogramme de 40 px (comme les commandes de vue),
    // coût sous chaque bouton. Valeurs de présentation, à juger à l'écran.
    private const float ActionBarHeight = StripHeight;
    private const float ActionButtonSize = 40f;
    private const float ActionButtonGap = 6f;
    private const float ActionGroupGap = 26f;
    private const float ActionPadding = 10f;
    private const float ActionTitleTop = 4f;
    private const float ActionButtonTop = 24f;
    private const int ActionFontSize = 14;

    /// <summary>
    /// Largeur de la rangée d'actions : trois boutons de posture, deux de pivot, celui du mode « orienter vers une case »
    /// (LOT-1T v1.1, §5), leurs écarts et marges ; la marge de droite laisse la place du titre « Orienter (F) ».
    /// </summary>
    private const float ActionBarWidth = ActionPadding + (3f * ActionButtonSize) + (2f * ActionButtonGap) + ActionGroupGap
        + (2f * ActionButtonSize) + ActionButtonGap + ActionGroupGap + ActionButtonSize + ActionPadding + 44f;

    /// <summary>Bas de la bande de commandes, juste au-dessus du bandeau d'unité.</summary>
    private const float EventPanelBottom = -BannerHeight - StripGap;

    /// <summary>
    /// Bord gauche du bandeau d'événements : à droite de la place de la rangée d'actions, qu'elle soit montrée ou non,
    /// pour que le bandeau ne bouge pas quand elle apparaît.
    /// </summary>
    private const float EventPanelLeft = CompassClearance + ActionBarWidth + (2f * StripGap);

    // Bouton du journal, au bout droit de la bande de commandes ; bouton de dépliage, en haut à droite du bandeau.
    private const float HistoryButtonWidth = 96f;
    private const float HistoryButtonHeight = 30f;
    private const float ExpandButtonSize = 26f;

    /// <summary>Part de la hauteur de la fenêtre que le bandeau d'événements déplié ne dépasse pas (il défile au-delà).</summary>
    private const float ExpandedShare = 0.6f;

    internal static readonly Color ButtonColor = new(0.30f, 0.45f, 0.60f); // COULEUR_BOUTON
    internal static readonly Color TextColor = new(1f, 1f, 1f); // COULEUR_TEXTE
    internal static readonly Color VeilColor = new(0f, 0f, 0f, 0.55f); // COULEUR_VOILE
    internal static readonly Color DimTextColor = new(0.55f, 0.55f, 0.58f); // COULEUR_TEXTE_ETEINT
    private static readonly Color ButtonHoverColor = new(0.38f, 0.55f, 0.72f);
    private static readonly Color ButtonPressedColor = new(0.22f, 0.34f, 0.46f);
    private static readonly Color BannerColor = new(0.05f, 0.05f, 0.06f);
    private static readonly Color DebugPanelColor = new(0.02f, 0.02f, 0.03f, 0.9f);
    private static readonly Color MessageColor = new(0f, 0f, 0f, 0.85f);
    private static readonly Color GaugeTrackColor = new(0.10f, 0.14f, 0.20f);
    private static readonly Color TuGaugeColor = new(0.40f, 0.72f, 0.46f);
    private static readonly Color EnergyGaugeColor = new(0.95f, 0.75f, 0.30f);

    private const string ViewCaptionText = "Vue";

    // Cadres du bouton du ciblage du terrain relâché : mode normal, ou mode terrain par Alt (ShowTargeting).
    private StyleBoxFlat _terrainIdle = null!;
    private StyleBoxFlat _terrainLit = null!;

    internal BattleInterface(Node owner, BattleCommands commands)
    {
        var layer = new CanvasLayer { Name = "Interface" };
        owner.AddChild(layer);

        Root = new Control { Name = "Racine", MouseFilter = Control.MouseFilterEnum.Ignore, Theme = BuildTheme() };
        Root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(Root);

        // Message du dernier résultat : en haut à gauche, sur fond noir, replié ; il ne retient aucun clic.
        MessagePanel = new PanelContainer { Name = "Message", MouseFilter = Control.MouseFilterEnum.Ignore };
        MessagePanel.AddThemeStyleboxOverride("panel", Box(MessageColor, contentX: 12f, contentY: 8f));
        MessagePanel.AnchorRight = 0.5f;
        MessagePanel.OffsetLeft = 16f;
        MessagePanel.OffsetTop = 12f;
        MessagePanel.OffsetRight = -16f;
        MessagePanel.OffsetBottom = 12f;
        Message = TextLabel(FontSize, autowrap: true);
        MessagePanel.AddChild(Message);
        Root.AddChild(MessagePanel);

        // Indicateur de tour et bouton DEBUG, en haut à droite.
        DebugButton = new Button
        {
            Name = "BoutonDebug",
            Text = "DEBUG",
            FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(DebugButtonWidth, DebugButtonHeight),
        };
        DebugButton.AddThemeFontSizeOverride("font_size", FontSize);
        DebugButton.Pressed += commands.ToggleDebug;
        DebugButton.MouseEntered += commands.PointerLeftBoard;
        Place(DebugButton, right: -Margin, top: 12f, width: DebugButtonWidth, height: DebugButtonHeight);
        Root.AddChild(DebugButton);

        TurnPanel = new PanelContainer { Name = "Tour", MouseFilter = Control.MouseFilterEnum.Ignore };
        TurnPanel.AnchorLeft = 1f;
        TurnPanel.AnchorRight = 1f;
        TurnPanel.OffsetRight = -Margin - DebugButtonWidth - 12f;
        TurnPanel.OffsetLeft = TurnPanel.OffsetRight;
        TurnPanel.OffsetTop = 12f;
        TurnPanel.OffsetBottom = 12f + DebugButtonHeight;
        TurnPanel.GrowHorizontal = Control.GrowDirection.Begin;
        Turn = TextLabel(FontSize);
        Turn.VerticalAlignment = VerticalAlignment.Center;
        TurnPanel.AddChild(Turn);
        Root.AddChild(TurnPanel);

        // Panneau de combat (LOT-1W) et annonce de l'issue : masqués hors d'une bataille de combat.
        CombatPanel = BuildCombatPanel(commands);
        Root.AddChild(CombatPanel);
        OutcomePanel = BuildOutcomePanel();
        Root.AddChild(OutcomePanel);

        // Bandeau d'événements (lot 1S ; LOT-1T v1.1, §6) : dans la bande de commandes, hors de la zone du plateau, à droite
        // de la place de la rangée d'actions et à gauche du bouton du journal. Replié, il ne dépasse pas la bande : titre,
        // puis les lignes qui y tiennent, le reste à la molette ; déplié à la demande, il monte au-dessus d'elle. Il
        // retient les clics, comme le bandeau d'unité. Ajouté avant le panneau de débogage, qui le recouvre ouvert.
        EventPanel = BuildEventPanel(commands);
        Root.AddChild(EventPanel);

        // Journal du Joueur (historique des événements visibles depuis le chargement), au bout droit de la bande : bascule
        // à la Kowlting, comme le bouton du ciblage du terrain.
        HistoryButton = new Button
        {
            Name = "BoutonJournal",
            Text = "Journal",
            ToggleMode = true,
            FocusMode = Control.FocusModeEnum.None,
            TooltipText = "Journal du Joueur : historique des événements visibles depuis le chargement, le plus récent en premier (bascule)",
        };
        HistoryButton.AddThemeFontSizeOverride("font_size", SmallFontSize);
        HistoryButton.AddThemeStyleboxOverride("normal", Box(VeilColor, border: TextColor, borderWidth: 1));
        HistoryButton.AddThemeStyleboxOverride("hover", Box(VeilColor, border: BattleBoard.HoverColor, borderWidth: 1));
        foreach (string state in new[] { "pressed", "hover_pressed" })
        {
            HistoryButton.AddThemeStyleboxOverride(state, Box(ButtonColor, border: BattleBoard.HoverColor, borderWidth: 2));
        }

        HistoryButton.AnchorLeft = 1f;
        HistoryButton.AnchorRight = 1f;
        HistoryButton.AnchorTop = 1f;
        HistoryButton.AnchorBottom = 1f;
        HistoryButton.OffsetRight = -Margin;
        HistoryButton.OffsetLeft = -Margin - HistoryButtonWidth;
        HistoryButton.OffsetBottom = EventPanelBottom;
        HistoryButton.OffsetTop = EventPanelBottom - HistoryButtonHeight;
        HistoryButton.MouseEntered += commands.PointerLeftBoard;
        HistoryButton.Toggled += shown =>
        {
            HistoryShown = shown;
            _eventScroll.ScrollVertical = 0;
            ApplyEventView();
        };
        Root.AddChild(HistoryButton);

        ActionBar = BuildActionBar(commands);
        Root.AddChild(ActionBar);

        DebugPanel = BuildDebugPanel(commands);
        Root.AddChild(DebugPanel);

        Banner = BuildBanner(commands);
        Root.AddChild(Banner);

        NameCommands();
        SetDebugVisible(false);
        ApplyEventView();
    }

    internal Control Root { get; }

    internal PanelContainer MessagePanel { get; }

    internal Label Message { get; }

    internal PanelContainer TurnPanel { get; }

    internal Label Turn { get; }

    internal Button DebugButton { get; }

    /// <summary>
    /// Ce que porte un point de l'écran : l'interface (vrai) ou le plateau (faux), et, sur un bouton, le nom de sa commande
    /// (M8-C23, LF-4-B). Même lecture que celle des clics par Godot : le contrôle visible le plus en avant qui n'ignore pas la
    /// souris, dans la zone visible de ses parents.
    /// </summary>
    internal (bool OnInterface, string? Command) CommandAt(Vector2 screen)
    {
        Control? hit = ControlAt(Root, screen);
        for (Node? node = hit; node is Control; node = node.GetParent())
        {
            if (node is BaseButton button)
            {
                return (true, _commandNames.TryGetValue(button, out string? name) ? name : button.Name);
            }
        }

        return (hit is not null, null);
    }

    /// <summary>Boutons de l'interface dont la commande a un nom (M8-C23) ; le contrôle fumée vérifie qu'aucun ne manque.</summary>
    internal IReadOnlyDictionary<BaseButton, string> CommandNames => _commandNames;

    private readonly Dictionary<BaseButton, string> _commandNames = [];

    private static Control? ControlAt(Control control, Vector2 screen)
    {
        bool inside = control.GetGlobalRect().HasPoint(screen);
        if (!control.Visible || (!inside && control.ClipContents))
        {
            return null;
        }

        for (int index = control.GetChildCount() - 1; index >= 0; index--)
        {
            if (control.GetChild(index) is Control child && ControlAt(child, screen) is { } hit)
            {
                return hit;
            }
        }

        return inside && control.MouseFilter != Control.MouseFilterEnum.Ignore ? control : null;
    }

    /// <summary>Nom de la commande de chaque bouton, cité quand un clic pendant une relecture ne l'exécute pas (LF-4-B).</summary>
    private void NameCommands()
    {
        _commandNames[EndTurnButton] = "Fin de phase";
        _commandNames[DebugButton] = "Débogage";
        _commandNames[HistoryButton] = "Journal";
        _commandNames[EventExpandButton] = "Déplier les événements";
        _commandNames[FireButton] = "Mode tir";
        _commandNames[SnapButton] = "Tir instantané";
        _commandNames[AimedButton] = "Tir visé";
        _commandNames[ReloadButton] = "Recharger";
        _commandNames[_postureButtons[Posture.Standing]] = "Se mettre debout";
        _commandNames[_postureButtons[Posture.Kneeling]] = "Se mettre à genou";
        _commandNames[_postureButtons[Posture.Prone]] = "Se coucher";
        _commandNames[PivotLeftButton] = "Pivoter à gauche";
        _commandNames[PivotRightButton] = "Pivoter à droite";
        _commandNames[OrientButton] = "Orienter vers une case";
        _commandNames[RotateLeftButton] = "Tourner la vue à gauche";
        _commandNames[RotateRightButton] = "Tourner la vue à droite";
        _commandNames[ZoomInButton] = "Zoom avant";
        _commandNames[ZoomOutButton] = "Zoom arrière";
        _commandNames[FullscreenButton] = "Plein écran";
        _commandNames[TerrainButton] = "Ciblage du terrain";
        foreach ((Side side, Button button) in _sideButtons)
        {
            _commandNames[button] = $"Vue du camp {BattleRules.Label(side)}";
        }
    }

    internal PanelContainer DebugPanel { get; }

    /// <summary>
    /// Bandeau d'événements (lot 1S), dans la bande de commandes au-dessus du bandeau d'unité (LOT-1T v1.1, §6) ; masqué
    /// quand il n'a ni événement ni journal à montrer.
    /// </summary>
    internal PanelContainer EventPanel { get; }

    /// <summary>Titre du bandeau d'événements : relecture en cours, interruption, ou événements d'un ordre.</summary>
    internal Label EventHeadline { get; private set; } = null!;

    /// <summary>Détail du bandeau d'événements : messages du moteur, ressources restantes.</summary>
    internal Label EventDetails { get; private set; } = null!;

    /// <summary>Bouton en haut à droite du bandeau d'événements : le déplier pour tout montrer, ou le replier dans la bande.</summary>
    internal Button EventExpandButton { get; private set; } = null!;

    /// <summary>Bouton bascule du journal, au bout droit de la bande de commandes : le bandeau montre alors le journal.</summary>
    internal Button HistoryButton { get; }

    /// <summary>Titre du journal dans le bandeau d'événements, montré à la place du titre des événements.</summary>
    internal Label HistoryTitle { get; private set; } = null!;

    /// <summary>Journal du Joueur montré par le bandeau d'événements : ses lignes, la plus récente en premier.</summary>
    internal Label HistoryText { get; private set; } = null!;

    /// <summary>Vrai quand le bandeau d'événements est déplié (à la demande), faux quand il est replié dans la bande.</summary>
    internal bool EventsExpanded { get; private set; }

    /// <summary>Vrai quand le contenu du bandeau d'événements dépasse la bande de commandes (bouton de dépliage montré).</summary>
    internal bool EventsOverflow { get; private set; }

    /// <summary>Vrai quand le bandeau d'événements montre le journal au lieu des événements.</summary>
    internal bool HistoryShown { get; private set; }

    private ScrollContainer _eventScroll = null!;
    private VBoxContainer _eventBody = null!;

    internal Label Hud { get; private set; } = null!;

    internal Label Journal { get; private set; } = null!;

    internal Label ViewCommands { get; private set; } = null!;

    internal Panel Banner { get; }

    internal Label Identity { get; private set; } = null!;

    internal Label Details { get; private set; } = null!;

    internal HBoxContainer TuRow { get; private set; } = null!;

    internal Label TuName { get; private set; } = null!;

    internal ProgressBar TuGauge { get; private set; } = null!;

    internal Label TuText { get; private set; } = null!;

    internal HBoxContainer EnergyRow { get; private set; } = null!;

    internal Label EnergyName { get; private set; } = null!;

    internal ProgressBar EnergyGauge { get; private set; } = null!;

    internal Label EnergyText { get; private set; } = null!;

    internal Label NoResources { get; private set; } = null!;

    internal Button EndTurnButton { get; private set; } = null!;

    internal Button RotateLeftButton { get; private set; } = null!;

    internal Button RotateRightButton { get; private set; } = null!;

    internal Button ZoomInButton { get; private set; } = null!;

    internal Button ZoomOutButton { get; private set; } = null!;

    internal Button FullscreenButton { get; private set; } = null!;

    /// <summary>Légende des commandes de vue : « Vue », ou la légende courte du bouton survolé.</summary>
    internal Label ViewCaption { get; private set; } = null!;

    /// <summary>Légende « Fin de tour », sous le bouton de fin de tour.</summary>
    internal Label EndTurnCaption { get; private set; } = null!;

    /// <summary>Bloc des ressources, à droite du bandeau : la légende des commandes de vue doit rester avant lui.</summary>
    internal Control ResourcesBlock { get; private set; } = null!;

    /// <summary>
    /// Bouton bascule du ciblage du terrain (lot 1S, accessibilité des cases masquées), à droite des commandes de vue :
    /// enfoncé, le mode terrain est actif ; relâché par défaut. Il montre aussi le mode effectif
    /// (<see cref="ShowTargeting"/>) : bord jaune clair et pictogramme allumé dès que le mode est terrain, Alt comprise ;
    /// fond bleu seulement quand il est enfoncé. Le bandeau reste visible quand le panneau de débogage couvre la mention
    /// du plateau.
    /// </summary>
    internal Button TerrainButton { get; private set; } = null!;

    /// <summary>Légende « Terrain », sous le bouton bascule du ciblage du terrain.</summary>
    internal Label TerrainCaption { get; private set; } = null!;

    /// <summary>Vrai quand le bouton bascule du ciblage du terrain est enfoncé.</summary>
    internal bool TerrainPressed => TerrainButton.ButtonPressed;

    /// <summary>Vrai quand le bouton du ciblage du terrain montre le mode terrain comme effectif (<see cref="ShowTargeting"/>).</summary>
    internal bool TerrainShown { get; private set; }

    /// <summary>Relâche ou enfonce le bouton du ciblage du terrain sans émettre sa commande (chargement d'une bataille).</summary>
    internal void SetTerrainPressed(bool pressed)
    {
        TerrainButton.SetPressedNoSignal(pressed);
        TerrainButton.QueueRedraw();
    }

    /// <summary>
    /// Montre sur le bouton du ciblage du terrain le mode effectif, bouton ou Alt : en mode terrain, bord jaune clair (la
    /// teinte du curseur) et pictogramme allumé, même bouton relâché ; sinon, bord blanc fin et pictogramme éteint. Le
    /// fond enfoncé reste réservé au bouton enfoncé.
    /// </summary>
    internal void ShowTargeting(bool terrain)
    {
        TerrainShown = terrain;
        StyleBoxFlat released = terrain ? _terrainLit : _terrainIdle;
        TerrainButton.AddThemeStyleboxOverride("normal", released);
        TerrainButton.AddThemeStyleboxOverride("hover", released);
        TerrainButton.QueueRedraw();
    }

    internal bool DebugVisible => DebugPanel.Visible;

    /// <summary>
    /// Rangée d'actions de l'unité sélectionnée (lot 1T, MEC-0007), posée sur le bandeau au-dessus du bloc d'identité :
    /// trois boutons de posture et deux de pivotement du soldat, avec leurs coûts, puis le bouton du mode « orienter vers
    /// une case » (LOT-1T v1.1, §5). Masquée sans unité sélectionnée qui a un profil : les touches 5 à 9 n'en montrent
    /// jamais.
    /// </summary>
    internal Panel ActionBar { get; private set; } = null!;

    /// <summary>Boutons de posture : debout, à genou, couché.</summary>
    internal IReadOnlyDictionary<Posture, Button> PostureButtons => _postureButtons;

    /// <summary>Pivoter le soldat d'un huitième de tour à gauche (sens antihoraire).</summary>
    internal Button PivotLeftButton { get; private set; } = null!;

    /// <summary>Pivoter le soldat d'un huitième de tour à droite (sens horaire).</summary>
    internal Button PivotRightButton { get; private set; } = null!;

    internal Label PivotLeftCost { get; private set; } = null!;

    internal Label PivotRightCost { get; private set; } = null!;

    /// <summary>
    /// Bouton bascule du mode « orienter vers une case » (LOT-1T v1.1, §5), après les boutons de pivot : enfoncé tant que
    /// le mode est actif (<see cref="ShowOrienting"/>) ; sa commande ouvre ou ferme le mode, comme la touche F.
    /// </summary>
    internal Button OrientButton { get; private set; } = null!;

    /// <summary>Coût sous le bouton du mode « orienter vers une case » : celui d'un huitième de tour, lu dans le profil, « par 8e ».</summary>
    internal Label OrientCost { get; private set; } = null!;

    /// <summary>Vrai quand l'interface montre le mode « orienter vers une case » actif (bouton enfoncé, titre du bandeau teinté).</summary>
    internal bool OrientShown { get; private set; }

    /// <summary>
    /// Montre le mode « orienter vers une case » actif ou non : bouton enfoncé, sans émettre sa commande ; titre du bandeau
    /// d'événements, où la scène écrit la consigne du mode, dans la teinte du mode (sinon celle du curseur).
    /// </summary>
    internal void ShowOrienting(bool active)
    {
        OrientShown = active;
        OrientButton.SetPressedNoSignal(active);
        OrientButton.QueueRedraw();
        EventHeadline.AddThemeColorOverride("font_color", active ? BattleBoard.OrientColor : BattleBoard.HoverColor);
    }

    // ------------------------------------------------------------------------------------------------
    // Combat (MEC-0008, LOT-1W)
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Panneau de combat (LOT-1W), sur le bord droit sous l'indicateur de tour, seulement dans une bataille de combat : le
    /// soldat sélectionné (points de vie, Dextérité, Perception, arme, chargeur engagé et réserve), les commandes de tir
    /// (mode tir, tir instantané ou visé, rechargement), l'aperçu du tir sur l'ennemi survolé ou le motif de refus du moteur,
    /// l'escouade et le journal des tirs. Il défile si la fenêtre est trop basse. Il retient les clics, comme le bandeau.
    /// </summary>
    internal PanelContainer CombatPanel { get; }

    /// <summary>Annonce de l'issue d'une bataille de combat, au haut du plateau : victoire ou défaite, texte du moteur.</summary>
    internal PanelContainer OutcomePanel { get; }

    internal Label OutcomeTitle { get; private set; } = null!;

    internal Label OutcomeMessage { get; private set; } = null!;

    internal Label CombatTitle { get; private set; } = null!;

    internal Label CombatHint { get; private set; } = null!;

    internal Label CombatStats { get; private set; } = null!;

    internal ProgressBar HitPointsGauge { get; private set; } = null!;

    internal Label HitPointsText { get; private set; } = null!;

    internal ProgressBar MagazineGauge { get; private set; } = null!;

    internal Label MagazineText { get; private set; } = null!;

    internal Label ReserveText { get; private set; } = null!;

    /// <summary>Bouton bascule du mode tir : enfoncé tant que le mode est actif ; sa commande est celle de la touche S.</summary>
    internal Button FireButton { get; private set; } = null!;

    internal Button SnapButton { get; private set; } = null!;

    internal Button AimedButton { get; private set; } = null!;

    internal Button ReloadButton { get; private set; } = null!;

    internal Label PreviewTitle { get; private set; } = null!;

    internal Label PreviewBody { get; private set; } = null!;

    internal Label SquadText { get; private set; } = null!;

    internal Label CombatLog { get; private set; } = null!;

    private ScrollContainer _combatScroll = null!;
    private VBoxContainer _combatBody = null!;
    private Control _soldierBlock = null!;

    /// <summary>Vrai quand le panneau de combat montre le soldat sélectionné et ses commandes de tir.</summary>
    internal bool SoldierShown => _soldierBlock.Visible;

    /// <summary>
    /// Texte du panneau de combat tel qu'il est montré, lignes jointes : titre, soldat, aperçu, escouade et journal ; vide s'il est masqué.
    /// </summary>
    internal string CombatPanelText => CombatPanel.Visible
        ? string.Join("\n", new[]
            {
                CombatTitle.Text, CombatHint.Visible ? CombatHint.Text : string.Empty,
                _soldierBlock.Visible ? $"{CombatStats.Text}\nPV {HitPointsText.Text}\nChargeur {MagazineText.Text}\n{ReserveText.Text}" : string.Empty,
                PreviewTitle.Visible ? $"{PreviewTitle.Text}\n{PreviewBody.Text}" : string.Empty,
                SquadText.Text, CombatLog.Text,
            }.Where(line => line.Length > 0))
        : string.Empty;

    /// <summary>Vrai quand l'interface montre le mode tir actif (bouton enfoncé).</summary>
    internal bool FireShown { get; private set; }

    /// <summary>
    /// Montre le panneau de combat : masqué hors d'une bataille de combat (<c>null</c>) ; sinon, le titre, l'escouade et le
    /// journal, et, avec un soldat sélectionné (<paramref name="soldier"/>), ses données et ses commandes. Le mode de tir
    /// choisi et le mode tir actif y sont allumés sans émettre de commande ; <paramref name="preview"/> est le texte de
    /// l'aperçu du tir sur l'ennemi survolé (titre et lignes), ou vide.
    /// </summary>
    internal void ShowCombat(bool inCombat, CombatSoldierView? soldier, FireMode mode, bool firing, bool canAct,
        string previewTitle, string previewText, string squad, string log, string hint)
    {
        CombatPanel.Visible = inCombat;
        if (!inCombat)
        {
            return;
        }

        CombatTitle.Text = soldier is null ? "Combat" : $"Combat — {soldier.Unit}";
        CombatHint.Text = hint;
        CombatHint.Visible = hint.Length > 0;
        _soldierBlock.Visible = soldier is not null;
        if (soldier is not null)
        {
            CombatStats.Text = $"Dextérité {soldier.Dexterity}   Perception {soldier.Perception}\nArme : {soldier.Weapon}";
            HitPointsGauge.MaxValue = Math.Max(1, soldier.MaxHitPoints);
            HitPointsGauge.Value = soldier.HitPoints;
            HitPointsText.Text = $"{soldier.HitPoints} / {soldier.MaxHitPoints}";
            MagazineGauge.MaxValue = Math.Max(1, soldier.Capacity);
            MagazineGauge.Value = soldier.Loaded;
            MagazineText.Text = $"{soldier.Loaded} / {soldier.Capacity}";
            ReserveText.Text = soldier.Spare.Count == 0
                ? "Réserve : aucun chargeur"
                : $"Réserve : {soldier.Spare.Count} chargeur{(soldier.Spare.Count > 1 ? "s" : string.Empty)} ({string.Join(", ", soldier.Spare)} cartouches)";
            SnapButton.Text = $"Instantané (I)\n{soldier.SnapTu} TU";
            AimedButton.Text = $"Visé (V)\n{soldier.AimedTu} TU";
            ReloadButton.Text = $"Recharger (L)\n{soldier.ReloadTu} TU";
        }

        foreach (Button button in new[] { FireButton, SnapButton, AimedButton, ReloadButton })
        {
            button.Disabled = !canAct;
        }

        FireShown = firing;
        FireButton.SetPressedNoSignal(firing);
        FireButton.QueueRedraw();
        SnapButton.SetPressedNoSignal(mode == FireMode.Snap);
        AimedButton.SetPressedNoSignal(mode == FireMode.Aimed);
        PreviewTitle.Visible = previewText.Length > 0;
        PreviewBody.Visible = previewText.Length > 0;
        PreviewTitle.Text = previewTitle;
        PreviewBody.Text = previewText;
        SquadText.Text = squad;
        CombatLog.Text = log;
        UpdateCombatLayout();
    }

    /// <summary>
    /// Annonce de l'issue : masquée sans issue (<c>null</c>) ; sinon le titre « VICTOIRE » ou « DÉFAITE » et le texte du moteur
    /// (<see cref="BattleRules.OutcomeMessage"/>).
    /// </summary>
    internal void ShowOutcome(string? title, string message, bool victory)
    {
        OutcomePanel.Visible = title is not null;
        if (title is null)
        {
            return;
        }

        OutcomeTitle.Text = title;
        OutcomeMessage.Text = message;
        Color tint = victory ? new Color(0.45f, 0.85f, 0.50f) : BattleBoard.HostileColor;
        OutcomeTitle.AddThemeColorOverride("font_color", tint);
        OutcomePanel.AddThemeStyleboxOverride("panel", Box(MessageColor, border: tint, borderWidth: 2, contentX: 18f, contentY: 10f));
    }

    /// <summary>
    /// Hauteur du panneau de combat selon son contenu mis en page (appelée à chaque image) : sa hauteur naturelle, sans
    /// dépasser la place entre l'indicateur de tour et la bande de commandes ; au-delà, il défile.
    /// </summary>
    internal void UpdateCombatLayout()
    {
        if (!CombatPanel.Visible)
        {
            return;
        }

        float frame = CombatPanel.GetThemeStylebox("panel").GetMinimumSize().Y;
        float natural = frame + _combatBody.GetCombinedMinimumSize().Y;
        float available = Mathf.Max(120f, Root.Size.Y - CombatPanelTop - BottomReserve - 4f);
        float bottom = CombatPanelTop + Mathf.Min(natural, available);
        if (!Mathf.IsEqualApprox(CombatPanel.OffsetBottom, bottom))
        {
            CombatPanel.OffsetBottom = bottom;
        }
    }

    private PanelContainer BuildCombatPanel(BattleCommands commands)
    {
        var panel = new PanelContainer { Name = "PanneauCombat", MouseFilter = Control.MouseFilterEnum.Stop };
        panel.AddThemeStyleboxOverride("panel", Box(MessageColor, border: ButtonColor, borderWidth: 1, contentX: 10f, contentY: 8f));
        panel.AnchorLeft = 1f;
        panel.AnchorRight = 1f;
        panel.OffsetLeft = -Margin - CombatPanelWidth;
        panel.OffsetRight = -Margin;
        panel.OffsetTop = CombatPanelTop;
        panel.OffsetBottom = CombatPanelTop + 200f;
        panel.MouseEntered += commands.PointerLeftBoard;
        panel.Visible = false;

        _combatScroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        panel.AddChild(_combatScroll);
        _combatBody = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        _combatBody.AddThemeConstantOverride("separation", 5);
        _combatScroll.AddChild(_combatBody);

        CombatTitle = TextLabel(FontSize + 1);
        CombatTitle.AddThemeColorOverride("font_color", BattleBoard.AimColor);
        _combatBody.AddChild(CombatTitle);
        CombatHint = TextLabel(SmallFontSize - 1, autowrap: true);
        CombatHint.AddThemeColorOverride("font_color", new Color(0.80f, 0.84f, 0.88f));
        _combatBody.AddChild(CombatHint);

        // Bloc du soldat sélectionné : caractéristiques, points de vie, chargeur, réserve, puis les commandes de tir.
        var soldier = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        soldier.AddThemeConstantOverride("separation", 4);
        CombatStats = TextLabel(SmallFontSize, autowrap: true);
        soldier.AddChild(CombatStats);
        (HBoxContainer hitRow, ProgressBar hitGauge, Label hitText) = CombatRow("PV", new Color(0.86f, 0.30f, 0.30f));
        HitPointsGauge = hitGauge;
        HitPointsText = hitText;
        soldier.AddChild(hitRow);
        (HBoxContainer magazineRow, ProgressBar magazineGauge, Label magazineText) = CombatRow("Chargeur", new Color(0.92f, 0.82f, 0.40f));
        MagazineGauge = magazineGauge;
        MagazineText = magazineText;
        soldier.AddChild(magazineRow);
        ReserveText = TextLabel(SmallFontSize - 1, autowrap: true);
        soldier.AddChild(ReserveText);

        var firing = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        firing.AddThemeConstantOverride("separation", 6);
        FireButton = CombatButton("BoutonModeTir", "Mode tir (S)\nclic sur un ennemi : tirer",
            "Mode tir (S) : le clic gauche sur la silhouette d'un ennemi connu ordonne le tir du mode choisi ; S, Échap ou clic droit : quitter", toggle: true);
        FireButton.Pressed += commands.ToggleFire;
        ReloadButton = CombatButton("BoutonRecharger", "Recharger (L)", "Recharger : engage le chargeur de réserve le plus rempli (L)", toggle: false);
        ReloadButton.Pressed += commands.Reload;
        firing.AddChild(FireButton);
        firing.AddChild(ReloadButton);
        soldier.AddChild(firing);
        var modes = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        modes.AddThemeConstantOverride("separation", 6);
        var group = new ButtonGroup();
        SnapButton = CombatButton("BoutonInstantane", "Instantané (I)", "Tir instantané (I) : moins de TU, moins précis", toggle: true);
        AimedButton = CombatButton("BoutonVise", "Visé (V)", "Tir visé (V) : plus de TU, plus précis", toggle: true);
        SnapButton.ButtonGroup = group;
        AimedButton.ButtonGroup = group;
        SnapButton.Pressed += () => commands.SelectFireMode(FireMode.Snap);
        AimedButton.Pressed += () => commands.SelectFireMode(FireMode.Aimed);
        modes.AddChild(SnapButton);
        modes.AddChild(AimedButton);
        soldier.AddChild(modes);
        _soldierBlock = soldier;
        _combatBody.AddChild(soldier);

        PreviewTitle = TextLabel(SmallFontSize, autowrap: true);
        PreviewTitle.AddThemeColorOverride("font_color", BattleBoard.AimColor);
        PreviewBody = TextLabel(SmallFontSize - 1, autowrap: true);
        _combatBody.AddChild(PreviewTitle);
        _combatBody.AddChild(PreviewBody);

        _combatBody.AddChild(new HSeparator());
        SquadText = TextLabel(SmallFontSize - 1, autowrap: true);
        _combatBody.AddChild(SquadText);
        _combatBody.AddChild(new HSeparator());
        CombatLog = TextLabel(SmallFontSize - 1, autowrap: true);
        _combatBody.AddChild(CombatLog);
        return panel;
    }

    /// <summary>Ligne du panneau de combat : nom, jauge et nombres « actuel / maximum ».</summary>
    private static (HBoxContainer Row, ProgressBar Gauge, Label Value) CombatRow(string name, Color fill)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        Label label = TextLabel(SmallFontSize, text: name);
        label.CustomMinimumSize = new Vector2(78f, 0f);
        ProgressBar gauge = Gauge(fill);
        gauge.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        gauge.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        Label value = TextLabel(SmallFontSize);
        value.CustomMinimumSize = new Vector2(64f, 0f);
        value.HorizontalAlignment = HorizontalAlignment.Right;
        row.AddChild(label);
        row.AddChild(gauge);
        row.AddChild(value);
        return (row, gauge, value);
    }

    private static Button CombatButton(string name, string text, string tip, bool toggle)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            TooltipText = tip,
            ToggleMode = toggle,
            FocusMode = Control.FocusModeEnum.None,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(0f, 44f),
        };
        button.AddThemeFontSizeOverride("font_size", SmallFontSize - 1);
        if (toggle)
        {
            foreach (string state in new[] { "pressed", "hover_pressed" })
            {
                button.AddThemeStyleboxOverride(state, Box(ButtonPressedColor, border: BattleBoard.AimColor, borderWidth: 2));
            }
        }

        button.AddThemeStyleboxOverride("disabled", Box(new Color(0.12f, 0.16f, 0.22f)));
        button.AddThemeColorOverride("font_disabled_color", DimTextColor);
        return button;
    }

    private PanelContainer BuildOutcomePanel()
    {
        var panel = new PanelContainer { Name = "Issue", MouseFilter = Control.MouseFilterEnum.Ignore };
        panel.AnchorLeft = 0.5f;
        panel.AnchorRight = 0.5f;
        panel.OffsetTop = 150f;
        panel.OffsetLeft = -230f - (CombatReserve / 2f);
        panel.OffsetRight = 230f - (CombatReserve / 2f);
        panel.OffsetBottom = 150f;
        panel.GrowVertical = Control.GrowDirection.End;
        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 4);
        OutcomeTitle = TextLabel(34);
        OutcomeTitle.HorizontalAlignment = HorizontalAlignment.Center;
        OutcomeMessage = TextLabel(FontSize, autowrap: true);
        OutcomeMessage.HorizontalAlignment = HorizontalAlignment.Center;
        var hint = TextLabel(SmallFontSize - 1, autowrap: true, text: "R : recommencer le scénario — Échap : retour au prototype");
        hint.HorizontalAlignment = HorizontalAlignment.Center;
        hint.AddThemeColorOverride("font_color", DimTextColor with { R = 0.80f, G = 0.84f, B = 0.88f });
        column.AddChild(OutcomeTitle);
        column.AddChild(OutcomeMessage);
        column.AddChild(hint);
        panel.AddChild(column);
        panel.Visible = false;
        return panel;
    }

    /// <summary>Posture montrée comme courante par la rangée d'actions (bouton allumé), ou <c>null</c> si elle est masquée.</summary>
    internal Posture? ShownPosture { get; private set; }

    /// <summary>Coûts affichés par la rangée d'actions, dans l'ordre des boutons, ou chaîne vide si elle est masquée.</summary>
    internal string ActionsText => ActionBar.Visible
        ? string.Join(" ; ", _postureCosts.Values.Select(label => label.Text).Concat([PivotLeftCost.Text, PivotRightCost.Text]))
        : string.Empty;

    /// <summary>Boutons du choix de la vue consultée dans le panneau de débogage : Joueur, Hostile, Neutre.</summary>
    internal IReadOnlyDictionary<Side, Button> SideButtons => _sideButtons;

    /// <summary>Vue d'un autre camp, dans le seul panneau de débogage ; un simple rappel quand la vue consultée est celle du Joueur.</summary>
    internal Label ConsultedView { get; private set; } = null!;

    private readonly Dictionary<Posture, Button> _postureButtons = [];
    private readonly Dictionary<Posture, Label> _postureCosts = [];
    private readonly Dictionary<Side, Button> _sideButtons = [];

    /// <summary>
    /// Montre la rangée d'actions pour l'unité sélectionnée, avec ses coûts, sa posture courante allumée ; ou la masque
    /// (<c>null</c>). Elle partage la bande de commandes avec le bandeau d'événements, qui ne bouge pas.
    /// </summary>
    internal void ShowActions(UnitActions? actions)
    {
        ActionBar.Visible = actions is not null;
        ShownPosture = actions?.Current;
        if (actions is null)
        {
            return;
        }

        foreach ((Posture posture, Button button) in _postureButtons)
        {
            bool current = posture == actions.Current;
            _postureCosts[posture].Text = current ? "actuelle"
                : actions.PostureCosts.TryGetValue(posture, out StepCost cost) ? CostText(cost) : "—";
            foreach (string state in new[] { "normal", "hover" })
            {
                if (current)
                {
                    button.AddThemeStyleboxOverride(state, Box(ButtonPressedColor, border: BattleBoard.HoverColor, borderWidth: 2));
                }
                else
                {
                    button.RemoveThemeStyleboxOverride(state);
                }
            }

            button.QueueRedraw();
        }

        string pivot = CostText(new StepCost(actions.TuPerEighth, 0));
        PivotLeftCost.Text = pivot;
        PivotRightCost.Text = pivot;
        OrientCost.Text = $"{pivot}/8e";
    }

    /// <summary>Coût d'une action : « 4 TU », et l'énergie seulement si elle n'est pas nulle.</summary>
    private static string CostText(StepCost cost) => cost.Energy == 0 ? $"{cost.Tu} TU" : $"{cost.Tu} TU, {cost.Energy} én.";

    /// <summary>Enfonce le bouton du camp consulté au débogage, sans émettre sa commande.</summary>
    internal void ShowConsultedSide(Side side)
    {
        foreach ((Side each, Button button) in _sideButtons)
        {
            button.SetPressedNoSignal(each == side);
        }
    }

    /// <summary>Texte du bloc d'identité du bandeau, ses lignes jointes.</summary>
    internal string IdentityText => $"{Identity.Text}\n{Details.Text}";

    /// <summary>
    /// Texte des événements montrés par le bandeau, titre puis détail, en entier même replié (le reste se lit à la
    /// molette ou déplié) ; vide sans événement, ou quand le bandeau montre le journal.
    /// </summary>
    internal string EventsText => EventPanel.Visible && !HistoryShown ? $"{EventHeadline.Text}\n{EventDetails.Text}" : string.Empty;

    /// <summary>Texte du bloc des ressources du bandeau, vide s'il est masqué.</summary>
    internal string ResourcesText =>
        TuRow.Visible ? $"{TuName.Text} {TuText.Text}\n{EnergyName.Text} {EnergyText.Text}" : string.Empty;

    /// <summary>Montre ou masque le panneau de débogage ; le bouton DEBUG prend l'aplat de Kowlting de l'état.</summary>
    internal void SetDebugVisible(bool visible)
    {
        DebugPanel.Visible = visible;
        Color fill = visible ? ButtonColor : VeilColor;
        foreach (string state in new[] { "normal", "hover", "pressed", "hover_pressed" })
        {
            DebugButton.AddThemeStyleboxOverride(state, Box(fill, border: TextColor, borderWidth: 1));
        }

        Color text = visible ? TextColor : DimTextColor;
        foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color" })
        {
            DebugButton.AddThemeColorOverride(state, text);
        }
    }

    /// <summary>Indicateur de tour : voile sombre en phase du Joueur, aplat cramoisi quand la bataille est suspendue.</summary>
    internal void SetTurn(string text, bool suspended)
    {
        Turn.Text = text;
        TurnPanel.AddThemeStyleboxOverride("panel",
            Box(suspended ? BattleBoard.HostileColor : VeilColor, contentX: 12f, contentY: 4f));
    }

    /// <summary>Bandeau avec une unité sélectionnée : identité à gauche, ressources à droite, nombres et jauges.</summary>
    internal void ShowUnit(string identity, string details, string tu, float tuValue, float tuMax, string energy,
        float energyValue, float energyMax)
    {
        Identity.Text = identity;
        Details.Text = details;
        TuText.Text = tu;
        TuGauge.MaxValue = Math.Max(1f, tuMax);
        TuGauge.Value = tuValue;
        EnergyText.Text = energy;
        EnergyGauge.MaxValue = Math.Max(1f, energyMax);
        EnergyGauge.Value = energyValue;
        SetResourcesShown(true);
    }

    /// <summary>Bandeau d'événements : montré avec ce titre et ce détail, ou masqué si le titre est vide (sauf journal montré).</summary>
    internal void ShowEvents(string headline, string details)
    {
        EventHeadline.Text = headline;
        EventDetails.Text = details;
        ApplyEventView();
    }

    /// <summary>Journal du Joueur pour le bandeau d'événements (les mêmes lignes que le journal de débogage), une ligne par événement, l'entrée la plus récente en premier, les lignes d'une entrée dans l'ordre du moteur.</summary>
    internal void ShowHistory(IReadOnlyList<IReadOnlyList<string>> journal) =>
        HistoryText.Text = journal.Count == 0 ? "(aucun événement)" : string.Join("\n", journal.Reverse().SelectMany(lines => lines));

    /// <summary>
    /// Bandeau d'événements d'une nouvelle commande : replié, il montre de nouveau les événements et non le journal, et son
    /// défilement revient en haut.
    /// </summary>
    internal void ResetEventView()
    {
        EventsExpanded = false;
        HistoryShown = false;
        HistoryButton.SetPressedNoSignal(false);
        _eventScroll.ScrollVertical = 0;
        ApplyEventView();
    }

    /// <summary>Déplie le bandeau d'événements, ou le replie dans la bande de commandes (son bouton à chevron).</summary>
    private void ToggleEventsExpanded()
    {
        EventsExpanded = !EventsExpanded;
        _eventScroll.ScrollVertical = 0;
        ApplyEventView();
        UpdateEventLayout();
    }

    /// <summary>Montre les événements ou le journal, selon la bascule ; le bandeau est masqué s'il n'a rien à montrer.</summary>
    private void ApplyEventView()
    {
        bool events = EventHeadline.Text.Length > 0;
        EventHeadline.Visible = !HistoryShown;
        EventDetails.Visible = !HistoryShown && EventDetails.Text.Length > 0;
        HistoryTitle.Visible = HistoryShown;
        HistoryText.Visible = HistoryShown;
        EventPanel.Visible = events || HistoryShown;
        EventExpandButton.TooltipText = EventsExpanded
            ? "Replier le bandeau d'événements dans la bande de commandes"
            : "Déplier le bandeau d'événements pour tout lire (sinon : molette)";
        EventExpandButton.QueueRedraw();
    }

    /// <summary>
    /// Hauteur du bandeau d'événements selon son contenu mis en page à la largeur courante (appelée à chaque image) :
    /// replié, sa hauteur naturelle sans dépasser la bande de commandes ; déplié, sa hauteur naturelle sans dépasser
    /// <see cref="ExpandedShare"/> de la fenêtre. Le bouton de dépliage n'est montré que si le contenu dépasse la bande.
    /// </summary>
    internal void UpdateEventLayout()
    {
        float frame = EventPanel.GetThemeStylebox("panel").GetMinimumSize().Y;
        float natural = frame + Mathf.Max(_eventBody.GetCombinedMinimumSize().Y, ExpandButtonSize);
        EventsOverflow = natural > StripHeight + 0.5f;
        EventExpandButton.Visible = EventsOverflow;
        float limit = Mathf.Max(StripHeight, Root.Size.Y * ExpandedShare);
        float height = EventsExpanded ? Mathf.Min(natural, limit) : Mathf.Min(natural, StripHeight);
        float top = EventPanelBottom - height;
        if (!Mathf.IsEqualApprox(EventPanel.OffsetTop, top))
        {
            EventPanel.OffsetTop = top;
        }
    }

    /// <summary>Bandeau sans sélection : un texte d'invite remplace l'identité, et les ressources ne montrent rien.</summary>
    internal void ShowInvite(string title, string invite)
    {
        Identity.Text = title;
        Details.Text = invite;
        SetResourcesShown(false);
    }

    private void SetResourcesShown(bool shown)
    {
        TuRow.Visible = shown;
        EnergyRow.Visible = shown;
        NoResources.Visible = !shown;
    }

    // ------------------------------------------------------------------------------------------------
    // Construction
    // ------------------------------------------------------------------------------------------------

    private static Theme BuildTheme()
    {
        var theme = new Theme { DefaultFontSize = SmallFontSize };
        theme.SetColor("font_color", "Label", TextColor);
        theme.SetColor("font_outline_color", "Label", BattleBoard.InkColor);
        theme.SetColor("font_color", "Button", TextColor);
        theme.SetStylebox("normal", "Button", Box(ButtonColor));
        theme.SetStylebox("hover", "Button", Box(ButtonHoverColor));
        theme.SetStylebox("pressed", "Button", Box(ButtonPressedColor));
        theme.SetStylebox("hover_pressed", "Button", Box(ButtonPressedColor));
        theme.SetStylebox("focus", "Button", new StyleBoxEmpty());
        theme.SetStylebox("panel", "TooltipPanel", Box(new Color(0.08f, 0.08f, 0.10f), border: ButtonColor, borderWidth: 1, contentX: 8f, contentY: 4f));
        theme.SetColor("font_color", "TooltipLabel", TextColor);
        theme.SetFontSize("font_size", "TooltipLabel", DebugFontSize);
        return theme;
    }

    private PanelContainer BuildDebugPanel(BattleCommands commands)
    {
        var panel = new PanelContainer { Name = "PanneauDebug", MouseFilter = Control.MouseFilterEnum.Stop };
        panel.AddThemeStyleboxOverride("panel", Box(DebugPanelColor, border: ButtonColor, borderWidth: 1, contentX: 12f, contentY: 10f));
        panel.AnchorLeft = 1f;
        panel.AnchorRight = 1f;
        panel.AnchorBottom = 1f;
        panel.OffsetLeft = -Margin - DebugPanelWidth;
        panel.OffsetRight = -Margin;
        panel.OffsetTop = 12f + DebugButtonHeight + 8f;
        panel.OffsetBottom = -BannerHeight - Margin;
        panel.MouseEntered += commands.PointerLeftBoard;

        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            FocusMode = Control.FocusModeEnum.None,
        };
        panel.AddChild(scroll);
        var column = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Pass };
        column.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(column);

        // Vue consultée (lot 1T), en tête du panneau pour rester à portée sans défilement : celle du Joueur par défaut,
        // celle du plateau ; celle d'un autre camp, au seul débogage (M7-C10 : les vues des autres camps ne sont jamais
        // présentées au Joueur ailleurs).
        var sides = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        sides.AddThemeConstantOverride("separation", 8);
        sides.AddChild(TextLabel(DebugFontSize, text: "Vue consultée :"));
        var group = new ButtonGroup();
        foreach (Side side in new[] { Side.Player, Side.Hostile, Side.Neutral })
        {
            var button = new Button
            {
                Name = $"BoutonVue{side}",
                Text = BattleRules.Label(side),
                ToggleMode = true,
                ButtonGroup = group,
                FocusMode = Control.FocusModeEnum.None,
                TooltipText = side == Side.Player ? "Vue du Joueur : celle du plateau" : $"Consulter la vue du camp {BattleRules.Label(side)} (débogage)",
            };
            button.AddThemeFontSizeOverride("font_size", DebugFontSize);
            button.AddThemeStyleboxOverride("pressed", Box(ButtonColor, border: BattleBoard.HoverColor, borderWidth: 2));
            button.AddThemeStyleboxOverride("hover_pressed", Box(ButtonColor, border: BattleBoard.HoverColor, borderWidth: 2));
            button.AddThemeStyleboxOverride("normal", Box(VeilColor, border: TextColor, borderWidth: 1));
            button.Pressed += () => commands.ConsultSide(side);
            sides.AddChild(button);
            _sideButtons[side] = button;
        }

        _sideButtons[Side.Player].SetPressedNoSignal(true);
        column.AddChild(sides);
        ConsultedView = TextLabel(DebugFontSize, autowrap: true);
        ConsultedView.Name = "VueConsultee";
        column.AddChild(ConsultedView);
        column.AddChild(new HSeparator());

        Hud = TextLabel(DebugFontSize, autowrap: true);
        Hud.Name = "Hud";
        Journal = TextLabel(DebugFontSize, autowrap: true);
        Journal.Name = "Journal";
        column.AddChild(Hud);
        column.AddChild(new HSeparator());
        column.AddChild(Journal);
        column.AddChild(new HSeparator());
        column.AddChild(BuildLegend());
        column.AddChild(new HSeparator());
        ViewCommands = TextLabel(DebugFontSize, autowrap: true);
        ViewCommands.Text = string.Join("\n",
            "Commandes de vue :",
            "Q / E : tourner la vue d'un quart de tour à gauche / à droite",
            "Molette, pincement, + / − du pavé numérique : zoom vers le pointeur",
            "Clic milieu glissé, défilement à deux doigts, flèches : déplacer la vue",
            "Origine (Home) : recadrer la vue",
            "F11 : plein écran",
            "Bouton DEBUG : afficher ou masquer ce panneau",
            "",
            "Commandes du soldat sélectionné (touche 0, unités avec profil) :",
            "D / G / C : se mettre debout / à genou / se coucher",
            "Z / X : pivoter le soldat d'un huitième de tour à gauche / à droite (Q / E tournent la vue, pas le soldat)",
            "",
            "Scénario de combat (touche A ; MEC-0008) :",
            "S : mode tir (clic gauche sur un ennemi connu : tirer ; S, Échap ou clic droit : quitter)",
            "I / V : tir instantané / visé",
            "L : recharger le soldat sélectionné");
        column.AddChild(ViewCommands);
        return panel;
    }

    /// <summary>
    /// Bandeau d'événements (LOT-1T v1.1, §6), sur le voile sombre filé de bleu en haut du lot 1S : une zone qui défile à la
    /// molette, avec le titre (dans la teinte du curseur, comme avant) puis le détail des événements (messages du moteur,
    /// cause d'une interruption, ressources restantes, découvertes) ou, à la demande, le journal du Joueur ; à sa droite,
    /// en haut, le bouton de dépliage. Ancré au bas de la bande de commandes ; sa hauteur suit son contenu sans dépasser
    /// la bande tant qu'il est replié (<see cref="UpdateEventLayout"/>).
    /// </summary>
    private PanelContainer BuildEventPanel(BattleCommands commands)
    {
        var panel = new PanelContainer { Name = "Evenements", MouseFilter = Control.MouseFilterEnum.Stop };
        panel.AddThemeStyleboxOverride("panel",
            Box(MessageColor, border: ButtonColor with { A = 0.6f }, borderWidth: 0, borderTop: 2, contentX: 12f, contentY: 6f));
        panel.AnchorTop = 1f;
        panel.AnchorRight = 1f;
        panel.AnchorBottom = 1f;
        panel.OffsetLeft = EventPanelLeft;
        panel.OffsetRight = -Margin - HistoryButtonWidth - (2f * StripGap);
        panel.OffsetBottom = EventPanelBottom;
        panel.OffsetTop = EventPanelBottom - StripHeight;
        panel.GrowVertical = Control.GrowDirection.Begin;
        panel.MouseEntered += commands.PointerLeftBoard;

        // Tout le texte, titre compris, est dans la zone qui défile : la taille minimale du bandeau ne dépend pas de la mise
        // en page des lignes. Un libellé pas encore mis en page (bandeau masqué jusque-là, largeur nulle) annonce une
        // hauteur minimale démesurée, une ligne par mot ; hors de la zone qui défile, elle forcerait le bandeau, qui croît
        // vers le haut, à couvrir le plateau le temps d'une image (constaté au contrôle fumée, pointeur immobile).
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        _eventScroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            FocusMode = Control.FocusModeEnum.None,
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        _eventBody = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        _eventBody.AddThemeConstantOverride("separation", 2);
        EventHeadline = TextLabel(SmallFontSize + 1, autowrap: true);
        EventHeadline.AddThemeColorOverride("font_color", BattleBoard.HoverColor);
        HistoryTitle = TextLabel(SmallFontSize + 1, autowrap: true, text: "Journal du Joueur (événements visibles), le plus récent en premier :");
        HistoryTitle.AddThemeColorOverride("font_color", BattleBoard.HoverColor);
        HistoryTitle.Visible = false;
        EventDetails = TextLabel(SmallFontSize, autowrap: true);
        HistoryText = TextLabel(SmallFontSize, autowrap: true);
        HistoryText.Name = "Historique";
        HistoryText.Visible = false;
        _eventBody.AddChild(EventHeadline);
        _eventBody.AddChild(HistoryTitle);
        _eventBody.AddChild(EventDetails);
        _eventBody.AddChild(HistoryText);
        _eventScroll.AddChild(_eventBody);

        EventExpandButton = IconButton("BoutonDeplierEvenements", string.Empty, ExpandButtonSize, button => DrawChevron(button, up: !EventsExpanded));
        EventExpandButton.SizeFlagsVertical = Control.SizeFlags.ShrinkBegin;
        EventExpandButton.Pressed += ToggleEventsExpanded;
        EventExpandButton.MouseEntered += commands.PointerLeftBoard;
        row.AddChild(_eventScroll);
        row.AddChild(EventExpandButton);
        panel.AddChild(row);
        panel.Visible = false;
        return panel;
    }

    /// <summary>
    /// Rangée d'actions de l'unité (lot 1T), posée sur le bandeau à gauche, après la rose des vents, comme le bandeau
    /// d'événements : sur un voile sombre filé de bleu en haut, un groupe « Posture » de trois boutons (debout, à genou,
    /// couché) et un groupe « Pivoter le soldat » de deux boutons (huitième de tour à gauche, à droite), chacun avec son
    /// coût dessous ; depuis le LOT-1T v1.1 (§5), un groupe « Orienter (F) » d'un bouton bascule, le coût d'un huitième de
    /// tour dessous. Les pictogrammes montrent le soldat, pour qu'on ne les confonde pas avec la rotation de la vue
    /// (Q / E, boutons du groupe « Vue »). Elle retient les clics, comme le bandeau, et n'en laisse aucun au plateau.
    /// </summary>
    private Panel BuildActionBar(BattleCommands commands)
    {
        var bar = new Panel { Name = "ActionsUnite", MouseFilter = Control.MouseFilterEnum.Stop };
        bar.AddThemeStyleboxOverride("panel", Box(MessageColor, border: ButtonColor with { A = 0.6f }, borderWidth: 0, borderTop: 2));
        bar.MouseEntered += commands.PointerLeftBoard;

        float postureWidth = (3f * ActionButtonSize) + (2f * ActionButtonGap);
        float pivotLeft = ActionPadding + postureWidth + ActionGroupGap;
        float pivotWidth = (2f * ActionButtonSize) + ActionButtonGap;
        bar.AnchorTop = 1f;
        bar.AnchorBottom = 1f;
        bar.OffsetLeft = CompassClearance;
        bar.OffsetRight = CompassClearance + ActionBarWidth;
        bar.OffsetBottom = EventPanelBottom;
        bar.OffsetTop = EventPanelBottom - ActionBarHeight;

        Label postureTitle = TextLabel(ActionFontSize, text: "Posture (D, G, C)");
        Place(postureTitle, left: ActionPadding, top: ActionTitleTop, width: postureWidth + 20f, height: 18f);
        bar.AddChild(postureTitle);
        Label pivotTitle = TextLabel(ActionFontSize, text: "Pivoter (Z, X)");
        Place(pivotTitle, left: pivotLeft, top: ActionTitleTop, width: pivotWidth + 40f, height: 18f);
        bar.AddChild(pivotTitle);

        var postures = new (Posture Posture, string Name, string Tip)[]
        {
            (Posture.Standing, "BoutonDebout", "Se mettre debout (D)"),
            (Posture.Kneeling, "BoutonAGenou", "Se mettre à genou (G)"),
            (Posture.Prone, "BoutonCouche", "Se coucher (C)"),
        };
        for (int index = 0; index < postures.Length; index++)
        {
            (Posture posture, string name, string tip) = postures[index];
            float left = ActionPadding + (index * (ActionButtonSize + ActionButtonGap));
            Button button = IconButton(name, tip, ActionButtonSize, button => DrawPosture(button, posture, ShownPosture == posture));
            button.Pressed += () => commands.ChangePosture(posture);
            Place(button, left: left, top: ActionButtonTop, width: ActionButtonSize, height: ActionButtonSize);
            bar.AddChild(button);
            _postureButtons[posture] = button;
            _postureCosts[posture] = CostLabel(bar, left);
        }

        PivotLeftButton = IconButton("BoutonPivoterGauche", "Pivoter le soldat d'un huitième de tour à gauche (Z)", ActionButtonSize,
            button => DrawPivot(button, clockwise: false));
        PivotLeftButton.Pressed += () => commands.Pivot(false);
        Place(PivotLeftButton, left: pivotLeft, top: ActionButtonTop, width: ActionButtonSize, height: ActionButtonSize);
        bar.AddChild(PivotLeftButton);
        PivotLeftCost = CostLabel(bar, pivotLeft);

        float pivotRight = pivotLeft + ActionButtonSize + ActionButtonGap;
        PivotRightButton = IconButton("BoutonPivoterDroite", "Pivoter le soldat d'un huitième de tour à droite (X)", ActionButtonSize,
            button => DrawPivot(button, clockwise: true));
        PivotRightButton.Pressed += () => commands.Pivot(true);
        Place(PivotRightButton, left: pivotRight, top: ActionButtonTop, width: ActionButtonSize, height: ActionButtonSize);
        bar.AddChild(PivotRightButton);
        PivotRightCost = CostLabel(bar, pivotRight);

        // Mode « orienter vers une case » (LOT-1T v1.1, §5), groupe à part après les pivots : bascule à la Kowlting, comme
        // le bouton du ciblage du terrain, mais dans la teinte du mode ; la scène en tient l'état (ShowOrienting).
        float orientLeft = pivotLeft + pivotWidth + ActionGroupGap;
        Label orientTitle = TextLabel(ActionFontSize, text: "Orienter (F)");
        Place(orientTitle, left: orientLeft, top: ActionTitleTop, width: ActionButtonSize + 50f, height: 18f);
        bar.AddChild(orientTitle);
        OrientButton = IconButton("BoutonOrienter",
            "Orienter le soldat vers une case (F) : cliquer ensuite la case visée ; Échap, clic droit ou F : annuler",
            ActionButtonSize, button => DrawOrient(button, OrientShown));
        OrientButton.ToggleMode = true;
        foreach (string state in new[] { "pressed", "hover_pressed" })
        {
            OrientButton.AddThemeStyleboxOverride(state, Box(ButtonPressedColor, border: BattleBoard.OrientColor, borderWidth: 2));
        }

        OrientButton.Toggled += _ => commands.ToggleOrient();
        Place(OrientButton, left: orientLeft, top: ActionButtonTop, width: ActionButtonSize, height: ActionButtonSize);
        bar.AddChild(OrientButton);
        OrientCost = CostLabel(bar, orientLeft);

        bar.Visible = false;
        return bar;
    }

    /// <summary>Coût sous un bouton de la rangée d'actions, centré sur lui.</summary>
    private static Label CostLabel(Control bar, float buttonLeft)
    {
        Label label = TextLabel(ActionFontSize);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        Place(label, left: buttonLeft - 14f, top: ActionButtonTop + ActionButtonSize + 2f, width: ActionButtonSize + 28f, height: 18f);
        bar.AddChild(label);
        return label;
    }

    /// <summary>
    /// Légende des couleurs et des marques, reprise de la scène du lot 1R : ses huit pastilles sont inchangées ; ses deux
    /// lignes de texte sont réécrites pour le nouveau dessin (dalle de corps, nez) et une troisième est ajoutée (marques
    /// en débogage). Depuis le lot 1T, deux pastilles (obstacle bas, champ de vision) et une ligne (repère de découverte)
    /// s'y ajoutent. Depuis le LOT-1T v1.1 (§3), la ligne des états décrit les trois figures couchées (couché volontaire,
    /// inconscient, mort) au lieu de la dalle de corps abandonnée, et une pastille donne la teinte du mode « orienter vers
    /// une case » (§5).
    /// </summary>
    private static Control BuildLegend()
    {
        var legend = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        var grid = new GridContainer { Columns = 2, MouseFilter = Control.MouseFilterEnum.Ignore };
        grid.AddThemeConstantOverride("h_separation", 16);
        var entries = new (string Text, Color Color, bool Outline)[]
        {
            ("Joueur", BattleBoard.PlayerColor, false),
            ("Hostile", BattleBoard.HostileColor, false),
            ("Neutre", BattleBoard.NeutralColor, false),
            ("obstacle, mur", BattleBoard.ObstacleColor, false),
            ("zone atteignable", BattleBoard.ReachableColor, false),
            ("chemin exécuté", BattleBoard.TraceColor, false),
            ("sélection", BattleBoard.SelectionColor, true),
            ("survol", BattleBoard.HoverColor, true),
            ("obstacle bas (touche 0)", BattleBoard.LowObstacleColor, false),
            ("champ de vision", BattleBoard.FieldOfViewLineColor, true),
            ("orienter vers une case (F)", BattleBoard.OrientColor, true),
            ("ennemi mémorisé", BattleBoard.MemoryColor, true),
        };
        foreach ((string text, Color color, bool outline) in entries)
        {
            var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
            var swatch = new Panel { CustomMinimumSize = new Vector2(16f, 16f), MouseFilter = Control.MouseFilterEnum.Ignore };
            swatch.AddThemeStyleboxOverride("panel", outline ? Box(Colors.Transparent, border: color, borderWidth: 2) : Box(color));
            swatch.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
            row.AddChild(swatch);
            row.AddChild(TextLabel(DebugFontSize, text: text));
            grid.AddChild(row);
        }

        legend.AddChild(grid);
        legend.AddChild(TextLabel(DebugFontSize, autowrap: true, text: string.Join("\n",
            "État : A apte, I inapte, Z inconscient, M mort. Couché conscient : couleur du camp, nez ;",
            "inconscient : couleur à demi perdue, tête éteinte, « z » ; mort : couleur de corps, tête grise, croix.",
            "Posture : D debout, G agenouillé, C couché. Nez sombre de la tête : face.",
            "Marques d'état et de posture : à côté de l'identifiant, en débogage.",
            "« ! » au-dessus d'une unité : repérée par la vue lors de la dernière action.")));
        return legend;
    }

    private Panel BuildBanner(BattleCommands commands)
    {
        var banner = new Panel { Name = "Bandeau", MouseFilter = Control.MouseFilterEnum.Stop };
        banner.AddThemeStyleboxOverride("panel", Box(BannerColor, border: ButtonColor with { A = 0.6f }, borderWidth: 0, borderTop: 2));
        banner.AnchorTop = 1f;
        banner.AnchorRight = 1f;
        banner.AnchorBottom = 1f;
        banner.OffsetTop = -BannerHeight;
        banner.MouseEntered += commands.PointerLeftBoard;

        // Bloc d'identité, à gauche.
        var identityBlock = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        identityBlock.AddThemeStyleboxOverride("panel", Box(ButtonColor, contentX: 12f, contentY: 8f));
        Place(identityBlock, left: Margin, top: Margin, width: SideBlockWidth, height: BannerHeight - (2f * Margin));
        var identityColumn = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        identityColumn.AddThemeConstantOverride("separation", 2);
        Identity = TextLabel(FontSize + 2);
        Details = TextLabel(SmallFontSize, autowrap: true);
        identityColumn.AddChild(Identity);
        identityColumn.AddChild(Details);
        identityBlock.AddChild(identityColumn);
        banner.AddChild(identityBlock);

        // Bloc des ressources, à droite : un titre, puis une ligne par ressource, nom, jauge et nombres.
        var resourcesBlock = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        resourcesBlock.AddThemeStyleboxOverride("panel", Box(ButtonColor, contentX: 12f, contentY: 8f));
        Place(resourcesBlock, right: -Margin, top: Margin, width: SideBlockWidth, height: BannerHeight - (2f * Margin));
        var resourcesColumn = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        resourcesColumn.AddThemeConstantOverride("separation", 6);
        Label title = TextLabel(FontSize + 2, text: "Ressources");
        resourcesColumn.AddChild(title);
        (TuRow, TuName, TuGauge, TuText) = ResourceRow("TU", TuGaugeColor);
        (EnergyRow, EnergyName, EnergyGauge, EnergyText) = ResourceRow("Énergie", EnergyGaugeColor);
        NoResources = TextLabel(SmallFontSize, text: "—");
        NoResources.AddThemeColorOverride("font_color", DimTextColor with { R = 0.80f, G = 0.84f, B = 0.88f });
        resourcesColumn.AddChild(TuRow);
        resourcesColumn.AddChild(EnergyRow);
        resourcesColumn.AddChild(NoResources);
        resourcesBlock.AddChild(resourcesColumn);
        banner.AddChild(resourcesBlock);
        ResourcesBlock = resourcesBlock;

        // Commandes, au centre : fin de tour, puis les commandes de vue, légendées dessous.
        const float GroupGap = 2f * IconGap;
        float viewWidth = (5f * ViewButtonSize) + (4f * ViewButtonGap);
        float groupWidth = IconSize + GroupGap + viewWidth;
        float left = -groupWidth / 2f;
        const float IconTop = 10f;

        EndTurnButton = IconButton("BoutonFinDeTour", "Terminer la phase du Joueur (T)", IconSize, DrawEndTurn);
        EndTurnButton.Pressed += commands.EndTurn;
        PlaceCentered(EndTurnButton, left, IconTop, IconSize, IconSize);
        banner.AddChild(EndTurnButton);
        EndTurnCaption = TextLabel(SmallFontSize, text: "Fin de tour");
        EndTurnCaption.HorizontalAlignment = HorizontalAlignment.Center;
        PlaceCentered(EndTurnCaption, left + (IconSize / 2f) - 60f, IconTop + IconSize + 4f, 120f, 24f);
        banner.AddChild(EndTurnCaption);

        float viewLeft = left + IconSize + GroupGap;
        float viewTop = IconTop + ((IconSize - ViewButtonSize) / 2f);
        ViewCaption = TextLabel(SmallFontSize, text: ViewCaptionText);
        ViewCaption.HorizontalAlignment = HorizontalAlignment.Center;
        PlaceCentered(ViewCaption, viewLeft - 40f, IconTop + IconSize + 4f, viewWidth + 80f, 24f);
        banner.AddChild(ViewCaption);

        // Chaque bouton a deux textes : l'infobulle native (TooltipText), complète, et une légende courte, affichée sous
        // les boutons pendant le survol, qui tient entre « Fin de tour » et le bloc des ressources.
        var views = new (string Name, string Tip, string Caption, Action<Button> Paint, Action Command)[]
        {
            ("BoutonTournerGauche", "Tourner la vue à gauche (Q)", "Tourner à gauche (Q)", button => DrawRotate(button, clockwise: false), commands.RotateLeft),
            ("BoutonTournerDroite", "Tourner la vue à droite (E)", "Tourner à droite (E)", button => DrawRotate(button, clockwise: true), commands.RotateRight),
            ("BoutonZoomAvant", "Zoom avant (molette, + du pavé numérique)", "Zoom avant", button => DrawZoom(button, plus: true), commands.ZoomIn),
            ("BoutonZoomArriere", "Zoom arrière (molette, − du pavé numérique)", "Zoom arrière", button => DrawZoom(button, plus: false), commands.ZoomOut),
            ("BoutonPleinEcran", "Plein écran (F11)", "Plein écran (F11)", DrawFullscreen, commands.ToggleFullscreen),
        };
        var buttons = new List<Button>();
        for (int index = 0; index < views.Length; index++)
        {
            (string name, string tip, string caption, Action<Button> paint, Action command) = views[index];
            Button button = IconButton(name, tip, ViewButtonSize, paint);
            button.Pressed += command;
            button.MouseEntered += () => ViewCaption.Text = caption;
            button.MouseExited += () => ViewCaption.Text = ViewCaptionText;
            PlaceCentered(button, viewLeft + (index * (ViewButtonSize + ViewButtonGap)), viewTop, ViewButtonSize, ViewButtonSize);
            banner.AddChild(button);
            buttons.Add(button);
        }

        RotateLeftButton = buttons[0];
        RotateRightButton = buttons[1];
        ZoomInButton = buttons[2];
        ZoomOutButton = buttons[3];
        FullscreenButton = buttons[4];

        // Bouton bascule du ciblage du terrain (lot 1S), à droite des commandes de vue, après le même écart que celui qui
        // les sépare de la fin de tour ; aucune commande existante ne se déplace. Bascule à la Kowlting, comme le bouton
        // DEBUG : relâché, voile sombre cerné de blanc et pictogramme éteint ; enfoncé, aplat bleu cerné de la teinte du
        // curseur et pictogramme blanc. Alt tenue, bouton relâché : voile sombre cerné de la teinte du curseur et
        // pictogramme blanc (ShowTargeting).
        float terrainLeft = left + groupWidth + GroupGap;
        TerrainButton = IconButton("BoutonCiblageTerrain",
            "Ciblage du terrain : la case du sol sous le pointeur, devant les silhouettes (bascule) ; ou maintenir Alt (Option sur Mac)",
            ViewButtonSize, button => DrawTerrain(button, TerrainShown));
        TerrainButton.ToggleMode = true;
        _terrainIdle = Box(VeilColor, border: TextColor, borderWidth: 1);
        _terrainLit = Box(VeilColor, border: BattleBoard.HoverColor, borderWidth: 2);
        ShowTargeting(false);
        foreach (string state in new[] { "pressed", "hover_pressed" })
        {
            TerrainButton.AddThemeStyleboxOverride(state, Box(ButtonColor, border: BattleBoard.HoverColor, borderWidth: 2));
        }

        TerrainButton.Toggled += _ =>
        {
            TerrainButton.QueueRedraw();
            commands.TerrainToggled();
        };

        // Comme pour le bouton DEBUG : un pointeur venu du plateau directement sur le bouton, sans passer par le fond du
        // bandeau, n'y laisse aucune case survolée (le bandeau ne signale pas cette entrée), et la bascule ne relit pas
        // la case sous une position périmée du pointeur.
        TerrainButton.MouseEntered += commands.PointerLeftBoard;
        PlaceCentered(TerrainButton, terrainLeft, viewTop, ViewButtonSize, ViewButtonSize);
        banner.AddChild(TerrainButton);
        TerrainCaption = TextLabel(SmallFontSize, text: "Terrain");
        TerrainCaption.HorizontalAlignment = HorizontalAlignment.Center;
        PlaceCentered(TerrainCaption, terrainLeft + (ViewButtonSize / 2f) - 40f, IconTop + IconSize + 4f, 80f, 24f);
        banner.AddChild(TerrainCaption);
        return banner;
    }

    private static Button IconButton(string name, string tip, float size, Action<Button> paint)
    {
        var button = new Button
        {
            Name = name,
            TooltipText = tip,
            FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(size, size),
        };
        button.Draw += () => paint(button);
        return button;
    }

    /// <summary>Ligne d'une ressource : son nom, sa jauge et ses nombres « restant / maximum ».</summary>
    private static (HBoxContainer Row, Label Name, ProgressBar Gauge, Label Value) ResourceRow(string name, Color fill)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 10);
        Label label = TextLabel(SmallFontSize + 1, text: name);
        label.CustomMinimumSize = new Vector2(72f, 0f);
        ProgressBar gauge = Gauge(fill);
        gauge.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        gauge.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        Label value = TextLabel(SmallFontSize + 1);
        value.CustomMinimumSize = new Vector2(84f, 0f);
        value.HorizontalAlignment = HorizontalAlignment.Right;
        row.AddChild(label);
        row.AddChild(gauge);
        row.AddChild(value);
        return (row, label, gauge, value);
    }

    private static ProgressBar Gauge(Color fill)
    {
        var gauge = new ProgressBar
        {
            ShowPercentage = false,
            CustomMinimumSize = new Vector2(0f, GaugeHeight),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Step = 1,
        };
        gauge.AddThemeStyleboxOverride("background", Box(GaugeTrackColor, border: BattleBoard.InkColor, borderWidth: 1));
        gauge.AddThemeStyleboxOverride("fill", Box(fill));
        return gauge;
    }

    private static Label TextLabel(int size, bool autowrap = false, string text = "")
    {
        var label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", size);
        if (autowrap)
        {
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        }

        return label;
    }

    private static StyleBoxFlat Box(Color fill, Color? border = null, int borderWidth = 0, int? borderTop = null,
        float contentX = 0f, float contentY = 0f)
    {
        var box = new StyleBoxFlat { BgColor = fill };
        if (border is Color color)
        {
            box.BorderColor = color;
            box.SetBorderWidthAll(borderWidth);
            if (borderTop is int top)
            {
                box.BorderWidthTop = top;
            }
        }

        box.ContentMarginLeft = contentX;
        box.ContentMarginRight = contentX;
        box.ContentMarginTop = contentY;
        box.ContentMarginBottom = contentY;
        return box;
    }

    /// <summary>Contrôle ancré en haut à gauche (<paramref name="left"/>) ou en haut à droite (<paramref name="right"/>, négatif) de son parent.</summary>
    private static void Place(Control control, float top, float width, float height, float? left = null, float? right = null)
    {
        if (right is float fromRight)
        {
            control.AnchorLeft = 1f;
            control.AnchorRight = 1f;
            control.OffsetLeft = fromRight - width;
            control.OffsetRight = fromRight;
        }
        else
        {
            control.OffsetLeft = left ?? 0f;
            control.OffsetRight = (left ?? 0f) + width;
        }

        control.OffsetTop = top;
        control.OffsetBottom = top + height;
    }

    /// <summary>Contrôle ancré au milieu du bord haut de son parent, décalé de <paramref name="left"/> pixels.</summary>
    private static void PlaceCentered(Control control, float left, float top, float width, float height)
    {
        control.AnchorLeft = 0.5f;
        control.AnchorRight = 0.5f;
        control.OffsetLeft = left;
        control.OffsetRight = left + width;
        control.OffsetTop = top;
        control.OffsetBottom = top + height;
    }

    // ------------------------------------------------------------------------------------------------
    // Pictogrammes, dessinés en code, blancs sur l'aplat du bouton
    // ------------------------------------------------------------------------------------------------

    /// <summary>Fin de tour (Kowlting) : un triangle plein pointant à droite, buté contre une barre verticale.</summary>
    private static void DrawEndTurn(Button button)
    {
        float side = button.Size.X;
        float margin = side / 4f;
        button.DrawColoredPolygon(
            [new(margin, margin), new(margin, side - margin), new(side - margin - (side / 8f), side / 2f)], TextColor);
        button.DrawRect(new Rect2(side - margin - (side / 12f), margin, side / 12f, side - (2f * margin)), TextColor);
    }

    /// <summary>
    /// Rotation : un arc de trois quarts de tour qui s'achève en haut (12 h) sur une pointe horizontale, dans le sens de
    /// la rotation à l'écran : vers la gauche pour tourner à gauche (sens antihoraire), vers la droite pour tourner à
    /// droite (sens horaire).
    /// </summary>
    private static void DrawRotate(Button button, bool clockwise)
    {
        float side = button.Size.X;
        Vector2 center = button.Size / 2f;
        float radius = side * 0.26f;
        float end = -Mathf.Pi / 2f;
        float sweep = (clockwise ? 1f : -1f) * Mathf.Pi * 1.5f;
        button.DrawArc(center, radius, end - sweep, end, 24, TextColor, side * 0.08f, antialiased: true);
        Vector2 tip = center + new Vector2(Mathf.Cos(end), Mathf.Sin(end)) * radius;
        Vector2 tangent = new Vector2(-Mathf.Sin(end), Mathf.Cos(end)) * (clockwise ? 1f : -1f);
        Vector2 normal = new(-tangent.Y, tangent.X);
        float head = side * 0.16f;
        button.DrawColoredPolygon([tip + (tangent * head), tip + (normal * head * 0.8f), tip - (normal * head * 0.8f)], TextColor);
    }

    /// <summary>
    /// Posture (lot 1T) : le soldat vu de profil, sur une ligne de sol, debout, à genou (une jambe repliée en avant,
    /// l'autre genou à terre) ou couché ; dans la teinte du curseur sur le bouton de la posture courante.
    /// </summary>
    private static void DrawPosture(Button button, Posture posture, bool current)
    {
        float side = button.Size.X;
        Color color = current ? BattleBoard.HoverColor : TextColor;
        float width = side * 0.09f;
        Vector2 At(float x, float y) => new(side * x, side * y);
        void Limb(params Vector2[] points) => button.DrawPolyline(points, color, width, antialiased: true);
        button.DrawLine(At(0.14f, 0.86f), At(0.86f, 0.86f), DimTextColor, side * 0.04f);
        switch (posture)
        {
            case Posture.Standing:
                button.DrawCircle(At(0.5f, 0.20f), side * 0.08f, color);
                Limb(At(0.5f, 0.30f), At(0.5f, 0.58f));
                Limb(At(0.40f, 0.84f), At(0.5f, 0.58f), At(0.60f, 0.84f));
                break;
            case Posture.Kneeling:
                button.DrawCircle(At(0.42f, 0.38f), side * 0.08f, color);
                Limb(At(0.42f, 0.48f), At(0.42f, 0.66f));
                Limb(At(0.42f, 0.66f), At(0.64f, 0.66f), At(0.64f, 0.84f));
                Limb(At(0.42f, 0.66f), At(0.34f, 0.84f), At(0.20f, 0.84f));
                break;
            default:
                button.DrawCircle(At(0.22f, 0.70f), side * 0.08f, color);
                Limb(At(0.32f, 0.76f), At(0.84f, 0.80f));
                break;
        }
    }

    /// <summary>
    /// Pivoter le soldat (lot 1T) : le soldat vu de dessus (une tête et son nez, vers le haut) et un arc d'un huitième de
    /// tour qui part de sa face vers la gauche ou vers la droite. Distinct de la rotation de la vue (arc de trois quarts
    /// de tour, sans soldat).
    /// </summary>
    private static void DrawPivot(Button button, bool clockwise)
    {
        float side = button.Size.X;
        var center = new Vector2(side * 0.5f, side * 0.58f);
        float head = side * 0.13f;
        button.DrawCircle(center, head, BattleBoard.HeadColor);
        button.DrawColoredPolygon(
            [center + new Vector2(0f, -head * 1.55f), center + new Vector2(-head * 0.5f, -head * 0.45f), center + new Vector2(head * 0.5f, -head * 0.45f)],
            BattleBoard.InkColor);
        float radius = side * 0.32f;
        float start = -Mathf.Pi / 2f;
        float end = start + ((clockwise ? 1f : -1f) * Mathf.Pi / 4f * 1.6f);
        button.DrawArc(center, radius, start, end, 16, TextColor, side * 0.07f, antialiased: true);
        Vector2 tip = center + (new Vector2(Mathf.Cos(end), Mathf.Sin(end)) * radius);
        Vector2 tangent = new Vector2(-Mathf.Sin(end), Mathf.Cos(end)) * (clockwise ? 1f : -1f);
        Vector2 normal = new(-tangent.Y, tangent.X);
        float arrow = side * 0.14f;
        button.DrawColoredPolygon([tip + (tangent * arrow), tip + (normal * arrow * 0.75f), tip - (normal * arrow * 0.75f)], TextColor);
    }

    /// <summary>
    /// Orienter vers une case (LOT-1T v1.1, §5) : le soldat vu de dessus (une tête et son nez), une flèche droite qui part
    /// de lui vers le losange d'une case, en haut à droite. Distinct des pivots (arc d'un huitième) et de la rotation de la
    /// vue ; flèche et case dans la teinte du mode quand il est actif (<paramref name="active"/>), en blanc sinon.
    /// </summary>
    private static void DrawOrient(Button button, bool active)
    {
        float side = button.Size.X;
        Color color = active ? BattleBoard.OrientColor : TextColor;
        var center = new Vector2(side * 0.30f, side * 0.70f);
        float head = side * 0.12f;
        Vector2 toward = new Vector2(1f, -1f).Normalized();
        var across = new Vector2(-toward.Y, toward.X);
        button.DrawCircle(center, head, BattleBoard.HeadColor);
        button.DrawColoredPolygon(
            [center + (toward * head * 1.55f), center + (toward * head * 0.45f) + (across * head * 0.5f), center + (toward * head * 0.45f) - (across * head * 0.5f)],
            BattleBoard.InkColor);
        var target = new Vector2(side * 0.74f, side * 0.26f);
        float half = side * 0.16f;
        Vector2[] diamond = [target + new Vector2(-half, 0f), target + new Vector2(0f, -half / 2f), target + new Vector2(half, 0f), target + new Vector2(0f, half / 2f)];
        button.DrawPolyline([.. diamond, diamond[0]], color, side * 0.06f, antialiased: true);
        Vector2 start = center + (toward * head * 1.9f);
        Vector2 tip = target - (toward * side * 0.07f);
        float arrow = side * 0.12f;
        button.DrawLine(start, tip - (toward * arrow * 0.8f), color, side * 0.07f, antialiased: true);
        button.DrawColoredPolygon([tip, tip - (toward * arrow) + (across * arrow * 0.6f), tip - (toward * arrow) - (across * arrow * 0.6f)], color);
    }

    /// <summary>Dépliage du bandeau d'événements : un chevron vers le haut pour le déplier, vers le bas pour le replier.</summary>
    private static void DrawChevron(Button button, bool up)
    {
        float side = button.Size.X;
        float half = side * 0.26f;
        float rise = side * 0.14f * (up ? 1f : -1f);
        Vector2 center = button.Size / 2f;
        button.DrawPolyline([center + new Vector2(-half, rise), center + new Vector2(0f, -rise), center + new Vector2(half, rise)],
            TextColor, side * 0.10f, antialiased: true);
    }

    /// <summary>Zoom : une loupe, marquée + ou −.</summary>
    private static void DrawZoom(Button button, bool plus)
    {
        float side = button.Size.X;
        var center = new Vector2(side * 0.43f, side * 0.43f);
        float radius = side * 0.22f;
        float width = side * 0.07f;
        button.DrawArc(center, radius, 0f, Mathf.Tau, 32, TextColor, width, antialiased: true);
        Vector2 handle = center + (new Vector2(1f, 1f).Normalized() * radius);
        button.DrawLine(handle, new Vector2(side * 0.80f, side * 0.80f), TextColor, side * 0.10f, antialiased: true);
        float arm = radius * 0.55f;
        button.DrawLine(center - new Vector2(arm, 0f), center + new Vector2(arm, 0f), TextColor, width, antialiased: true);
        if (plus)
        {
            button.DrawLine(center - new Vector2(0f, arm), center + new Vector2(0f, arm), TextColor, width, antialiased: true);
        }
    }

    /// <summary>
    /// Ciblage du terrain : le losange d'une case du sol, visée par une flèche qui descend jusqu'à son centre ; blanc quand
    /// le mode terrain est effectif (<paramref name="lit"/>, bouton ou Alt), éteint sinon.
    /// </summary>
    private static void DrawTerrain(Button button, bool lit)
    {
        float side = button.Size.X;
        Color color = lit ? TextColor : DimTextColor;
        float width = side * 0.07f;
        var center = new Vector2(side * 0.5f, side * 0.68f);
        float half = side * 0.30f;
        Vector2[] diamond = [center + new Vector2(-half, 0f), center + new Vector2(0f, -half / 2f), center + new Vector2(half, 0f), center + new Vector2(0f, half / 2f)];
        button.DrawPolyline([.. diamond, diamond[0]], color, width, antialiased: true);
        var top = new Vector2(center.X, side * 0.14f);
        float head = side * 0.12f;
        button.DrawLine(top, center - new Vector2(0f, head), color, width, antialiased: true);
        button.DrawColoredPolygon([center, center + new Vector2(-head * 0.8f, -head), center + new Vector2(head * 0.8f, -head)], color);
    }

    /// <summary>Plein écran : quatre coins en équerre.</summary>
    private static void DrawFullscreen(Button button)
    {
        float side = button.Size.X;
        float margin = side * 0.24f;
        float arm = side * 0.18f;
        float width = side * 0.08f;
        foreach ((float x, float y) in new[] { (0f, 0f), (1f, 0f), (0f, 1f), (1f, 1f) })
        {
            var corner = new Vector2(x == 0f ? margin : side - margin, y == 0f ? margin : side - margin);
            float dx = x == 0f ? arm : -arm;
            float dy = y == 0f ? arm : -arm;
            button.DrawLine(corner, corner + new Vector2(dx, 0f), TextColor, width);
            button.DrawLine(corner, corner + new Vector2(0f, dy), TextColor, width);
        }
    }
}
