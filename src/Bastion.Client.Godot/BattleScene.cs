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
/// Conventions d'interaction reprises de Kowlting (addendum du mandat LOT-1R) : clic gauche au relâchement, sur la case
/// de l'enfoncement ; clic droit qui désélectionne, sans jamais défaire un déplacement ; repère de sélection en carré
/// jaune pur ; survol en contour jaune clair ; zone atteignable en vert sourd, le même ensemble servant au dessin et à
/// l'acceptation du clic ; marche en un seul clic ; un seul message de résultat à la fois.
/// </remarks>
public partial class BattleScene : Node2D
{
    /// <summary>Chemin de cette scène, ouverte par la touche 5 du prototype.</summary>
    internal const string ScenePath = "res://Battle.tscn";

    /// <summary>Scène du prototype, rechargée par la touche Échap : elle s'ouvre sur son scénario 1.</summary>
    internal const string PrototypePath = "res://Main.tscn";

    private const int JournalLines = 10;

    // Palette de Kowlting (conventions du LOT-1R) : fond sombre, sol gris bleuté, zone vert sourd, obstacles rouge
    // brique, Joueur jaune, Hostile cramoisi ; corps en dalle sombre colorée selon le camp. Le Neutre, absent de
    // Kowlting, reçoit un bleu azur qu'aucune marque de Kowlting n'emploie.
    private static readonly Color BackgroundColor = new(0.04f, 0.04f, 0.05f);
    private static readonly Color FloorColor = new(0.25f, 0.28f, 0.32f);
    private static readonly Color GridLineColor = new(0.14f, 0.16f, 0.19f);
    private static readonly Color ReachableColor = new(0.30f, 0.55f, 0.35f);
    private static readonly Color ObstacleColor = new(0.55f, 0.20f, 0.18f);
    private static readonly Color TraceColor = new(0.92f, 0.62f, 0.72f);
    private static readonly Color TraceLineColor = new(0.55f, 0.18f, 0.35f);
    private static readonly Color PlayerColor = new(0.85f, 0.75f, 0.20f);
    private static readonly Color HostileColor = new(0.86f, 0.18f, 0.42f);
    private static readonly Color NeutralColor = new(0.30f, 0.62f, 0.95f);
    private static readonly Color PlayerBodyColor = new(0.50f, 0.50f, 0.53f);
    private static readonly Color HostileBodyColor = new(0.12f, 0.36f, 0.40f);
    private static readonly Color NeutralBodyColor = new(0.14f, 0.24f, 0.42f);
    private static readonly Color SelectionColor = new(1f, 1f, 0f);
    private static readonly Color HoverColor = new(0.95f, 0.95f, 0.35f);
    private static readonly Color HeadingColor = new(1f, 1f, 1f);
    private static readonly Color InkColor = new(0.03f, 0.03f, 0.04f);
    private static readonly Color TextColor = new(1f, 1f, 1f);

    private readonly List<string> _journal = [];
    private Label _hud = null!;
    private Label _journalLabel = null!;
    private GridPosition? _pressedCell;
    private BattleState? _zoneState;

    /// <summary>Touche du scénario chargé : 5, 6, 7 ou 8.</summary>
    internal int Scenario { get; private set; }

    /// <summary>État de bataille courant, tel que le moteur l'a rendu.</summary>
    internal BattleState State { get; private set; } = null!;

    /// <summary>Vue du Joueur de l'état courant, rendue par le moteur.</summary>
    internal SideView View { get; private set; } = null!;

    /// <summary>Unités dessinées : celles de la vue du Joueur, les corps en premier pour rester sous les autres.</summary>
    internal IReadOnlyList<KnownUnit> DrawnUnits { get; private set; } = [];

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

    /// <summary>Case survolée par le pointeur, ou <c>null</c> hors de la carte.</summary>
    internal GridPosition? Hovered { get; private set; }

    /// <summary>Dernier résultat affiché : un seul message à la fois, remplacé par le suivant.</summary>
    internal string LastResult { get; private set; } = string.Empty;

    /// <summary>
    /// Journal du Joueur : messages des événements qui lui sont visibles et des déplacements exécutés, depuis le
    /// chargement du scénario.
    /// </summary>
    internal IReadOnlyList<string> Journal => _journal;

    internal string HudText => _hud.Text;

    internal string JournalText => _journalLabel.Text;

    public override void _Ready()
    {
        _hud = GetNode<Label>("Hud");
        _journalLabel = GetNode<Label>("Journal");
        Load(BattleScenarios.Main, "Bataille principale chargée (touche 5).");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            // Clic gauche au relâchement, seulement si l'enfoncement visait la même case (convention de Kowlting).
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } press:
                _pressedCell = CellAt(press.Position);
                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false } release:
                GridPosition? pressed = _pressedCell;
                _pressedCell = null;
                if (pressed is GridPosition cell && cell == CellAt(release.Position))
                {
                    LeftClick(cell);
                }

                break;
            case InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true }:
                Deselect();
                break;
            case InputEventMouseMotion motion:
                Hover(CellAt(motion.Position));
                break;
            case InputEventKey { Pressed: true, Echo: false } key:
                if (key.Keycode == Key.Escape)
                {
                    GetTree().ChangeSceneToFile(PrototypePath);
                }
                else if (key.Keycode == Key.R)
                {
                    // Commande de débogage, et non règle de gameplay : recrée et recommence le scénario courant.
                    Load(Scenario, $"{Capitalized(BattleScenarios.Title(Scenario))} réinitialisée (touche R).");
                }
                else if (key.Keycode == Key.T)
                {
                    EndPlayerPhase();
                }
                else if (ScenarioKey(key) is int scenario)
                {
                    Load(scenario, $"{Capitalized(BattleScenarios.Title(scenario))} chargée (touche {scenario}).");
                }

                break;
        }
    }

    public override void _Draw()
    {
        TacticalMap map = View.Map;
        DrawRect(new Rect2(Vector2.Zero, GetViewportRect().Size), BackgroundColor);
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                Rect2 rect = CellRect(cell);
                Color fill = map.IsBlocked(cell) ? ObstacleColor
                    : Trace.Contains(cell) ? TraceColor
                    : Zone is { } zone && zone.Contains(cell) ? ReachableColor
                    : FloorColor;
                DrawRect(rect, fill);
                DrawRect(rect, GridLineColor, filled: false, width: 1f);
                if (map.IsBlocked(cell))
                {
                    DrawLine(rect.Position, rect.End, BackgroundColor, 2f);
                    DrawLine(new Vector2(rect.End.X, rect.Position.Y), new Vector2(rect.Position.X, rect.End.Y), BackgroundColor, 2f);
                }
            }
        }

        // Murs : lus sur les arêtes est et sud de chaque case, tracés à l'épaisseur donnée par le moteur.
        float scale = PixelsPerMillimetre(map);
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                Rect2 rect = CellRect(cell);
                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    DrawLine(new Vector2(rect.End.X, rect.Position.Y), rect.End, ObstacleColor, east.ThicknessMm * scale);
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    DrawLine(new Vector2(rect.Position.X, rect.End.Y), rect.End, ObstacleColor, south.ThicknessMm * scale);
                }
            }
        }

        if (Trace.Count > 1)
        {
            DrawPolyline(Trace.Select(CellCenter).ToArray(), TraceLineColor, 3f);
        }

        foreach (KnownUnit unit in DrawnUnits)
        {
            DrawUnit(unit, scale);
        }

        if (Selected is UnitId selected && View.Units.FirstOrDefault(unit => unit.Id == selected) is { } selectedUnit)
        {
            DrawRect(CellRect(selectedUnit.Position).Grow(-2f), SelectionColor, filled: false, width: 3f);
        }

        // Le survol passe devant le repère de sélection (convention de Kowlting).
        if (Hovered is GridPosition hovered)
        {
            DrawRect(CellRect(hovered).Grow(-5f), HoverColor, filled: false, width: 2f);
        }

        DrawLegend(map);
    }

    // ------------------------------------------------------------------------------------------------
    // Projection : seul endroit où les cases deviennent des pixels, et inversement. Vue du dessus, case carrée.
    // Un client isométrique ne changerait que ces fonctions et le dessin des emprises (DrawUnit).
    // ------------------------------------------------------------------------------------------------

    private const float CellPixels = 60f;
    private static readonly Vector2 GridOrigin = new(24f, 24f);

    /// <summary>Rectangle, en pixels, d'une case de la carte.</summary>
    private static Rect2 CellRect(GridPosition cell) =>
        new(GridOrigin + new Vector2(cell.Column, cell.Row) * CellPixels, CellPixels, CellPixels);

    /// <summary>Centre, en pixels, d'une case de la carte.</summary>
    internal static Vector2 CellCenter(GridPosition cell) => CellRect(cell).GetCenter();

    /// <summary>Case qui contient un point de l'écran : réciproque exacte de <see cref="CellRect"/>.</summary>
    internal static GridPosition CellAt(Vector2 position)
    {
        Vector2 local = (position - GridOrigin) / CellPixels;
        return new GridPosition(Mathf.FloorToInt(local.X), Mathf.FloorToInt(local.Y));
    }

    /// <summary>Échelle du dessin des volumes réels et des murs : pixels par millimètre.</summary>
    private static float PixelsPerMillimetre(TacticalMap map) => CellPixels / map.CellWidthMm;

    // ------------------------------------------------------------------------------------------------
    // Commandes
    // ------------------------------------------------------------------------------------------------

    /// <summary>
    /// Scénario d'une touche 5 à 8 de la rangée des chiffres, reconnue par son libellé (clavier QWERTY) ou par sa
    /// position (clavier AZERTY, où ces touches donnent « ( », « - », « è » et « _ » sans la touche Maj) ; sinon
    /// <c>null</c>.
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
    private void LeftClick(GridPosition cell)
    {
        Trace = [];
        if (!View.Map.Contains(cell))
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

    /// <summary>Survol : il ne décide, ne modifie et ne coûte rien ; il ne change que le contour dessiné.</summary>
    private void Hover(GridPosition cell)
    {
        GridPosition? hovered = View.Map.Contains(cell) ? cell : null;
        if (hovered != Hovered)
        {
            Hovered = hovered;
            QueueRedraw();
        }
    }

    private void AppendVisibleEvents(BattleProgress progress) =>
        _journal.AddRange(progress.EventsVisibleTo(Side.Player).Select(phaseEvent => phaseEvent.Message));

    /// <summary>Relit la vue du Joueur et, si besoin, la zone de l'unité sélectionnée, puis met à jour le panneau, le journal et le dessin.</summary>
    private void Refresh()
    {
        View = State.ViewOf(Side.Player);
        DrawnUnits = View.Units
            .OrderBy(unit => unit.Condition is UnitCondition.Unconscious or UnitCondition.Dead ? 0 : 1)
            .ToList();
        if (Selected is not UnitId walker)
        {
            Zone = null;
        }
        else if (Zone?.Unit != walker || !ReferenceEquals(_zoneState, State))
        {
            Zone = BattleRules.ComputeReachableZone(State, walker);
            _zoneState = State;
        }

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
        _hud.Text = hud.ToString();

        _journalLabel.Text = "Journal du Joueur (événements visibles) :\n" + string.Join("\n", _journal.TakeLast(JournalLines));
        QueueRedraw();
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

    /// <summary>
    /// Dessine une unité selon son emprise réelle orientée (A8 : largeur perpendiculaire à la face, profondeur selon
    /// la face), en couleur de son camp ; un corps en dalle sombre de la couleur de son camp, barrée ; marque d'état et
    /// de posture, trait d'orientation.
    /// </summary>
    private void DrawUnit(KnownUnit unit, float scale)
    {
        float angle = (int)unit.Orientation * Mathf.Pi / 4f;
        var forward = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
        var right = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 center = CellCenter(unit.Position);
        Vector2 lateral = right * (unit.WidthMm * scale / 2f);
        Vector2 longitudinal = forward * (unit.DepthMm * scale / 2f);
        Vector2[] corners =
        [
            center + lateral + longitudinal,
            center + lateral - longitudinal,
            center - lateral - longitudinal,
            center - lateral + longitudinal,
        ];

        Color side = SideColor(unit.Side);
        bool body = unit.Condition is UnitCondition.Unconscious or UnitCondition.Dead;
        Color fill = unit.Condition switch
        {
            UnitCondition.ConsciousFit => side,
            UnitCondition.ConsciousUnfit => side.Lerp(FloorColor, 0.5f),
            UnitCondition.Unconscious => BodyColor(unit.Side).Lerp(side, 0.35f),
            _ => BodyColor(unit.Side),
        };
        DrawColoredPolygon(corners, fill);
        DrawPolyline([.. corners, corners[0]], body ? side : side.Darkened(0.45f), body ? 1.5f : 2f);
        if (body)
        {
            DrawLine(corners[0], corners[2], side, 1.5f);
            DrawLine(corners[1], corners[3], side, 1.5f);
        }

        Vector2 tip = center + forward * (unit.DepthMm * scale / 2f + 6f);
        DrawLine(center, tip, InkColor, 4f);
        DrawLine(center, tip, HeadingColor, 2f);

        Font font = ThemeDB.FallbackFont;
        string mark = $"{ConditionMark(unit.Condition)} {PostureMark(unit.Posture)}";
        DrawLabel(font, center + new Vector2(0f, -1f), unit.Id.ToString());
        DrawLabel(font, center + new Vector2(0f, 11f), mark);
    }

    private void DrawLabel(Font font, Vector2 baseline, string text)
    {
        const int Size = 11;
        const float Width = 60f;
        Vector2 position = baseline - new Vector2(Width / 2f, 0f);
        DrawStringOutline(font, position, text, HorizontalAlignment.Center, Width, Size, 3, InkColor);
        DrawString(font, position, text, HorizontalAlignment.Center, Width, Size, TextColor);
    }

    /// <summary>Légende sous la carte : couleurs des camps, zone, chemin, repères, obstacles ; marques d'état et de posture.</summary>
    private void DrawLegend(TacticalMap map)
    {
        Font font = ThemeDB.FallbackFont;
        const int FontSize = 12;
        const float Swatch = 14f;
        float top = CellRect(new GridPosition(0, map.Rows)).Position.Y + 10f;
        var entries = new (string Text, Color Color, bool Outline)[]
        {
            ("Joueur", PlayerColor, false),
            ("Hostile", HostileColor, false),
            ("Neutre", NeutralColor, false),
            ("obstacle, mur", ObstacleColor, false),
            ("zone atteignable", ReachableColor, false),
            ("chemin exécuté", TraceColor, false),
            ("sélection", SelectionColor, true),
            ("survol", HoverColor, true),
        };
        for (int index = 0; index < entries.Length; index++)
        {
            var position = new Vector2(GridOrigin.X + index % 4 * 120f, top + index / 4 * 18f);
            var rect = new Rect2(position, Swatch, Swatch);
            if (entries[index].Outline)
            {
                DrawRect(rect, entries[index].Color, filled: false, width: 2f);
            }
            else
            {
                DrawRect(rect, entries[index].Color);
            }

            DrawString(font, position + new Vector2(Swatch + 6f, 12f), entries[index].Text, fontSize: FontSize);
        }

        string[] lines =
        [
            "État : A apte, I inapte, Z inconscient, M mort ; corps en dalle sombre barrée.",
            "Posture : D debout, G agenouillé, C couché. Trait blanc : face.",
        ];
        for (int index = 0; index < lines.Length; index++)
        {
            DrawString(font, new Vector2(GridOrigin.X, top + 48f + index * 15f), lines[index], fontSize: FontSize);
        }
    }

    private static Color SideColor(Side side) => side switch
    {
        Side.Player => PlayerColor,
        Side.Hostile => HostileColor,
        _ => NeutralColor,
    };

    private static Color BodyColor(Side side) => side switch
    {
        Side.Player => PlayerBodyColor,
        Side.Hostile => HostileBodyColor,
        _ => NeutralBodyColor,
    };

    private static string ConditionMark(UnitCondition condition) => condition switch
    {
        UnitCondition.ConsciousFit => "A",
        UnitCondition.ConsciousUnfit => "I",
        UnitCondition.Unconscious => "Z",
        _ => "M",
    };

    private static string PostureMark(Posture posture) => posture switch
    {
        Posture.Standing => "D",
        Posture.Kneeling => "G",
        _ => "C",
    };
}
