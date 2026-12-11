using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Commandes que l'interface de bataille transmet à la scène ; aucune ne contient de règle. Depuis le lot 1T :
/// <paramref name="ChangePosture"/> demande une posture pour l'unité sélectionnée, <paramref name="Pivot"/> la fait
/// pivoter d'un huitième de tour (vrai : à droite, sens horaire), <paramref name="ConsultSide"/> choisit la vue montrée
/// dans le panneau de débogage.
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
    Action<Side> ConsultSide);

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
/// sur le bord droit. Depuis le lot 1S (tranche I3), un bandeau d'événements, posé sur le bandeau d'unité et masqué
/// quand il n'a rien à dire, restitue la relecture d'un ordre, son interruption et ses événements de connaissance ; un
/// bouton bascule du bandeau active le ciblage du terrain (<see cref="TerrainButton"/>). Depuis le lot 1T (MEC-0007), une
/// rangée d'actions de l'unité (<see cref="ActionBar"/>), posée sur le bandeau au-dessus du bloc d'identité, porte les
/// trois postures et le pivotement du soldat, avec leurs coûts ; elle n'apparaît que pour une unité sélectionnée qui a
/// un profil (touche 0), et le bandeau d'événements monte alors au-dessus d'elle. Le panneau de débogage permet de
/// consulter la vue d'un autre camp. Classe simple, sans script Godot : elle construit des nœuds Control sous une
/// CanvasLayer et garde leurs références ; la scène y écrit des textes déjà composés et reçoit les commandes par
/// <see cref="BattleCommands"/>.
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

    // Rangée d'actions de l'unité (lot 1T) : titres de groupe, boutons à pictogramme de 40 px (comme les commandes de vue),
    // coût sous chaque bouton. Valeurs de présentation, à juger à l'écran.
    private const float ActionBarHeight = 88f;
    private const float ActionButtonSize = 40f;
    private const float ActionButtonGap = 6f;
    private const float ActionGroupGap = 26f;
    private const float ActionPadding = 10f;
    private const float ActionTitleTop = 4f;
    private const float ActionButtonTop = 24f;
    private const int ActionFontSize = 14;

    /// <summary>Bas du bandeau d'événements, au-dessus du bandeau d'unité ; il monte au-dessus de la rangée d'actions quand elle est montrée.</summary>
    private const float EventPanelBottom = -BannerHeight - 4f;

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

        // Bandeau d'événements (lot 1S), posé sur le bandeau d'unité, sur toute sa largeur sauf le coin de la rose des
        // vents, qui reste visible ; comme le message du haut, il ne retient aucun clic. Ajouté avant le panneau de
        // débogage, qui le recouvre quand il est ouvert.
        EventPanel = new PanelContainer { Name = "Evenements", MouseFilter = Control.MouseFilterEnum.Ignore };
        EventPanel.AddThemeStyleboxOverride("panel",
            Box(MessageColor, border: ButtonColor with { A = 0.6f }, borderWidth: 0, borderTop: 2, contentX: 12f, contentY: 6f));
        EventPanel.AnchorTop = 1f;
        EventPanel.AnchorRight = 1f;
        EventPanel.AnchorBottom = 1f;
        EventPanel.OffsetLeft = CompassClearance;
        EventPanel.OffsetRight = -Margin;
        EventPanel.OffsetBottom = EventPanelBottom;
        EventPanel.OffsetTop = EventPanel.OffsetBottom;
        EventPanel.GrowVertical = Control.GrowDirection.Begin;
        var eventColumn = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        eventColumn.AddThemeConstantOverride("separation", 2);
        EventHeadline = TextLabel(SmallFontSize + 1, autowrap: true);
        EventHeadline.AddThemeColorOverride("font_color", BattleBoard.HoverColor);
        EventDetails = TextLabel(SmallFontSize, autowrap: true);
        eventColumn.AddChild(EventHeadline);
        eventColumn.AddChild(EventDetails);
        EventPanel.AddChild(eventColumn);
        EventPanel.Visible = false;
        Root.AddChild(EventPanel);

        ActionBar = BuildActionBar(commands);
        Root.AddChild(ActionBar);

        DebugPanel = BuildDebugPanel(commands);
        Root.AddChild(DebugPanel);

        Banner = BuildBanner(commands);
        Root.AddChild(Banner);

        SetDebugVisible(false);
    }

    internal Control Root { get; }

    internal PanelContainer MessagePanel { get; }

    internal Label Message { get; }

    internal PanelContainer TurnPanel { get; }

    internal Label Turn { get; }

    internal Button DebugButton { get; }

    internal PanelContainer DebugPanel { get; }

    /// <summary>Bandeau d'événements (lot 1S), au-dessus du bandeau d'unité ; masqué quand il est vide.</summary>
    internal PanelContainer EventPanel { get; }

    /// <summary>Titre du bandeau d'événements : relecture en cours, interruption, ou événements d'un ordre.</summary>
    internal Label EventHeadline { get; }

    /// <summary>Détail du bandeau d'événements : messages du moteur, ressources restantes.</summary>
    internal Label EventDetails { get; }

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
    /// trois boutons de posture et deux de pivotement du soldat, avec leurs coûts. Masquée sans unité sélectionnée qui a
    /// un profil : les touches 5 à 9 n'en montrent jamais.
    /// </summary>
    internal Panel ActionBar { get; private set; } = null!;

    /// <summary>Boutons de posture : debout, à genou, couché.</summary>
    internal IReadOnlyDictionary<Posture, Button> PostureButtons => _postureButtons;

    /// <summary>Coût affiché sous chaque bouton de posture (« 4 TU », ou « actuelle » pour la posture courante).</summary>
    internal IReadOnlyDictionary<Posture, Label> PostureCostLabels => _postureCosts;

    /// <summary>Pivoter le soldat d'un huitième de tour à gauche (sens antihoraire).</summary>
    internal Button PivotLeftButton { get; private set; } = null!;

    /// <summary>Pivoter le soldat d'un huitième de tour à droite (sens horaire).</summary>
    internal Button PivotRightButton { get; private set; } = null!;

    internal Label PivotLeftCost { get; private set; } = null!;

    internal Label PivotRightCost { get; private set; } = null!;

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
    /// (<c>null</c>). Le bandeau d'événements monte au-dessus d'elle tant qu'elle est montrée.
    /// </summary>
    internal void ShowActions(UnitActions? actions)
    {
        ActionBar.Visible = actions is not null;
        ShownPosture = actions?.Current;
        EventPanel.OffsetBottom = actions is null ? EventPanelBottom : EventPanelBottom - ActionBarHeight - 4f;
        EventPanel.OffsetTop = EventPanel.OffsetBottom;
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

    /// <summary>Texte du bandeau d'événements, titre puis détail, vide s'il est masqué.</summary>
    internal string EventsText => EventPanel.Visible ? $"{EventHeadline.Text}\n{EventDetails.Text}" : string.Empty;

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

    /// <summary>Bandeau d'événements : montré avec ce titre et ce détail, ou masqué si le titre est vide.</summary>
    internal void ShowEvents(string headline, string details)
    {
        EventHeadline.Text = headline;
        EventDetails.Text = details;
        EventDetails.Visible = details.Length > 0;
        EventPanel.Visible = headline.Length > 0;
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
            "Z / X : pivoter le soldat d'un huitième de tour à gauche / à droite (Q / E tournent la vue, pas le soldat)");
        column.AddChild(ViewCommands);
        return panel;
    }

    /// <summary>
    /// Rangée d'actions de l'unité (lot 1T), posée sur le bandeau à gauche, après la rose des vents, comme le bandeau
    /// d'événements : sur un voile sombre filé de bleu en haut, un groupe « Posture » de trois boutons (debout, à genou,
    /// couché) et un groupe « Pivoter le soldat » de deux boutons (huitième de tour à gauche, à droite), chacun avec son
    /// coût dessous. Les pictogrammes montrent le soldat, pour qu'on ne les confonde pas avec la rotation de la vue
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
        float width = pivotLeft + pivotWidth + ActionPadding + 28f;
        bar.AnchorTop = 1f;
        bar.AnchorBottom = 1f;
        bar.OffsetLeft = CompassClearance;
        bar.OffsetRight = CompassClearance + width;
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
    /// s'y ajoutent.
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
            "État : A apte, I inapte, Z inconscient, M mort ; corps en dalle basse sombre.",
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
