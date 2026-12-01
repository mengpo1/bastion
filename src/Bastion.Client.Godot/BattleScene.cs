using System.Text;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;
using Godot;
using Side = Bastion.Simulation.Battle.Side;

namespace Bastion.Client;

/// <summary>
/// Scène de bataille du prototype (MEC-0006, tranche I1 ; mandat LOT-1Q-I1, §3.6), ouverte par la touche 5 depuis la
/// scène du prototype. Trois scénarios fixes (<see cref="BattleScenarios"/>) se chargent par les touches 5 à 7 ; ce
/// sont des données de test, et non des règles. Toutes les règles (validation, phases, récupérations, suspensions,
/// sélection, vues) viennent de Bastion.Simulation : la scène convertit les clics en cases, appelle le moteur et
/// dessine ce que la vue du Joueur contient. Les coordonnées flottantes ne servent qu'au dessin. La sélection
/// courante est tenue ici, et chaque sélection est validée par le moteur (QO-03).
/// </summary>
public partial class BattleScene : Node2D
{
    /// <summary>Chemin de cette scène, ouverte par la touche 5 du prototype.</summary>
    internal const string ScenePath = "res://Battle.tscn";

    /// <summary>Scène du prototype, rechargée par la touche Échap : elle s'ouvre sur son scénario 1.</summary>
    internal const string PrototypePath = "res://Main.tscn";

    private const float CellPixels = 60f;
    private const int JournalLines = 10;
    private static readonly Vector2 GridOrigin = new(24f, 24f);

    private static readonly Color FloorColor = new(0.82f, 0.82f, 0.78f);
    private static readonly Color BlockedColor = new(0.25f, 0.25f, 0.28f);
    private static readonly Color LineColor = new(0.35f, 0.35f, 0.35f);
    private static readonly Color WallColor = new(0.08f, 0.08f, 0.08f);
    private static readonly Color PlayerColor = new(0.15f, 0.35f, 0.80f);
    private static readonly Color HostileColor = new(0.80f, 0.15f, 0.15f);
    private static readonly Color NeutralColor = new(0.92f, 0.78f, 0.10f);
    private static readonly Color DeadColor = new(0.45f, 0.45f, 0.45f);
    private static readonly Color HeadingColor = new(1f, 1f, 1f);
    private static readonly Color SelectionColor = new(0.10f, 0.95f, 0.35f);
    private static readonly Color TextColor = new(0.05f, 0.05f, 0.05f);

    private readonly List<string> _journal = [];
    private Label _hud = null!;
    private Label _journalLabel = null!;

    /// <summary>Touche du scénario chargé : 5, 6 ou 7.</summary>
    internal int Scenario { get; private set; }

    /// <summary>État de bataille courant, tel que le moteur l'a rendu.</summary>
    internal BattleState State { get; private set; } = null!;

    /// <summary>Vue du Joueur de l'état courant, rendue par le moteur.</summary>
    internal SideView View { get; private set; } = null!;

    /// <summary>Unités dessinées : celles de la vue du Joueur, les corps en premier pour rester sous les autres.</summary>
    internal IReadOnlyList<KnownUnit> DrawnUnits { get; private set; } = [];

    /// <summary>Unité sélectionnée, acceptée par le moteur, ou <c>null</c>.</summary>
    internal UnitId? Selected { get; private set; }

    /// <summary>Dernier résultat affiché.</summary>
    internal string LastResult { get; private set; } = string.Empty;

    /// <summary>Journal du Joueur : messages des événements qui lui sont visibles, depuis le chargement du scénario.</summary>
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
        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click)
        {
            SelectAt(CellAt(click.Position));
        }
        else if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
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
        }
    }

    public override void _Draw()
    {
        TacticalMap map = View.Map;
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                var rect = new Rect2(GridOrigin + new Vector2(column, row) * CellPixels, CellPixels, CellPixels);
                DrawRect(rect, map.IsBlocked(cell) ? BlockedColor : FloorColor);
                DrawRect(rect, LineColor, filled: false, width: 1f);
                if (map.IsBlocked(cell))
                {
                    DrawLine(rect.Position, rect.End, FloorColor, 2f);
                    DrawLine(new Vector2(rect.End.X, rect.Position.Y), new Vector2(rect.Position.X, rect.End.Y), FloorColor, 2f);
                }
            }
        }

        // Murs : lus sur les arêtes est et sud de chaque case, tracés à l'épaisseur donnée par le moteur.
        float scale = CellPixels / map.CellWidthMm;
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                var cell = new GridPosition(column, row);
                Vector2 corner = GridOrigin + new Vector2(column, row) * CellPixels;
                if (column + 1 < map.Columns && map.WallBetween(cell, Direction.E) is WallType east)
                {
                    DrawLine(corner + new Vector2(CellPixels, 0f), corner + new Vector2(CellPixels, CellPixels), WallColor, east.ThicknessMm * scale);
                }

                if (row + 1 < map.Rows && map.WallBetween(cell, Direction.S) is WallType south)
                {
                    DrawLine(corner + new Vector2(0f, CellPixels), corner + new Vector2(CellPixels, CellPixels), WallColor, south.ThicknessMm * scale);
                }
            }
        }

        foreach (KnownUnit unit in DrawnUnits)
        {
            DrawUnit(unit, scale);
        }

        DrawLegend(map);
    }

    /// <summary>Centre, en pixels, d'une case de la carte.</summary>
    internal static Vector2 CellCenter(GridPosition cell) =>
        GridOrigin + (new Vector2(cell.Column, cell.Row) + new Vector2(0.5f, 0.5f)) * CellPixels;

    private static GridPosition CellAt(Vector2 position)
    {
        Vector2 local = (position - GridOrigin) / CellPixels;
        return new GridPosition(Mathf.FloorToInt(local.X), Mathf.FloorToInt(local.Y));
    }

    /// <summary>
    /// Scénario d'une touche 5 à 7 de la rangée des chiffres, reconnue par son libellé (clavier QWERTY) ou par sa
    /// position (clavier AZERTY, où ces touches donnent « ( », « - » et « è » sans la touche Maj) ; sinon <c>null</c>.
    /// </summary>
    private static int? ScenarioKey(InputEventKey key)
    {
        foreach (int scenario in new[] { BattleScenarios.Main, BattleScenarios.PlayerUnitsUnfit, BattleScenarios.AllUnitsUnfit })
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
        AppendVisibleEvents(progress);
        LastResult = progress.Message;
        if (Selected is UnitId selected && !BattleRules.CheckSelection(State, selected).Accepted)
        {
            Selected = null;
        }

        Refresh();
    }

    /// <summary>
    /// Sélection par un clic : les unités de la vue du Joueur centrées sur la case cliquée sont soumises au moteur, dans
    /// l'ordre de la vue ; la première acceptée devient la sélection. Sans acceptation, la sélection ne change pas.
    /// </summary>
    private void SelectAt(GridPosition cell)
    {
        if (!View.Map.Contains(cell))
        {
            LastResult = "Clic hors de la carte : aucune sélection.";
            Refresh();
            return;
        }

        SelectionResult? refused = null;
        foreach (KnownUnit unit in View.Units.Where(unit => unit.Position == cell))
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

        LastResult = refused?.Message ?? $"Aucune unité connue en {cell} : aucune sélection.";
        Refresh();
    }

    private void AppendVisibleEvents(BattleProgress progress) =>
        _journal.AddRange(progress.EventsVisibleTo(Side.Player).Select(phaseEvent => phaseEvent.Message));

    /// <summary>Relit la vue du Joueur, puis met à jour le panneau, le journal et le dessin.</summary>
    private void Refresh()
    {
        View = State.ViewOf(Side.Player);
        DrawnUnits = View.Units
            .OrderBy(unit => unit.Condition is UnitCondition.Unconscious or UnitCondition.Dead ? 0 : 1)
            .ToList();

        var hud = new StringBuilder();
        hud.Append("Bastion — scène de bataille (MEC-0006, tranche I1)\n");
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
        }
        else
        {
            hud.Append("Unité sélectionnée : aucune\n");
        }

        hud.Append($"\nDernier résultat : {LastResult}\n\n");
        hud.Append("Clic gauche : sélectionner une unité du Joueur\n");
        hud.Append("T : terminer la phase du Joueur\n");
        hud.Append("R : réinitialiser le scénario (débogage)\n");
        hud.Append("5 : bataille principale\n");
        hud.Append("6 : variante 6\n");
        hud.Append("7 : variante 7\n");
        hud.Append("Échap : retour au prototype");
        _hud.Text = hud.ToString();

        _journalLabel.Text = "Journal du Joueur (événements visibles) :\n" + string.Join("\n", _journal.TakeLast(JournalLines));
        QueueRedraw();
    }

    private static string StatusText(BattleStatus status) => status switch
    {
        BattleStatus.Created => "créée, non commencée",
        BattleStatus.AwaitingPlayer => "en attente des ordres du Joueur",
        BattleStatus.Suspended => BattleRules.SuspendedMessage,
        _ => status.ToString(),
    };

    /// <summary>
    /// Dessine une unité selon son emprise réelle orientée (A8 : largeur perpendiculaire à la face, profondeur selon
    /// la face), en couleur de son camp ; marque d'état et de posture, trait d'orientation, cadre de sélection.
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
        Color fill = unit.Condition switch
        {
            UnitCondition.ConsciousFit => side,
            UnitCondition.ConsciousUnfit => side.Lerp(FloorColor, 0.5f),
            UnitCondition.Unconscious => side.Lerp(FloorColor, 0.75f),
            _ => DeadColor,
        };
        DrawColoredPolygon(corners, fill);
        DrawPolyline([.. corners, corners[0]], side.Darkened(0.35f), 2f);
        if (unit.Condition is UnitCondition.Unconscious or UnitCondition.Dead)
        {
            DrawLine(corners[0], corners[2], side.Darkened(0.35f), 1.5f);
            DrawLine(corners[1], corners[3], side.Darkened(0.35f), 1.5f);
        }

        DrawLine(center, center + forward * (unit.DepthMm * scale / 2f + 6f), HeadingColor, 2f);
        if (Selected == unit.Id)
        {
            DrawPolyline([.. corners, corners[0]], SelectionColor, 4f);
        }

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
        DrawStringOutline(font, position, text, HorizontalAlignment.Center, Width, Size, 3, FloorColor);
        DrawString(font, position, text, HorizontalAlignment.Center, Width, Size, TextColor);
    }

    /// <summary>Légende sous la carte : couleurs des camps, marques d'état et de posture, sélection, terrain.</summary>
    private void DrawLegend(TacticalMap map)
    {
        Font font = ThemeDB.FallbackFont;
        const int FontSize = 12;
        const float Swatch = 14f;
        float top = GridOrigin.Y + map.Rows * CellPixels + 10f;
        var entries = new (string Text, Color Color, bool Outline)[]
        {
            ("Joueur", PlayerColor, false),
            ("Hostile", HostileColor, false),
            ("Neutre", NeutralColor, false),
            ("sélection", SelectionColor, true),
        };
        for (int index = 0; index < entries.Length; index++)
        {
            var position = new Vector2(GridOrigin.X + index * 120f, top);
            var rect = new Rect2(position, Swatch, Swatch);
            if (entries[index].Outline)
            {
                DrawRect(rect, entries[index].Color, filled: false, width: 3f);
            }
            else
            {
                DrawRect(rect, entries[index].Color);
            }

            DrawString(font, position + new Vector2(Swatch + 6f, 12f), entries[index].Text, fontSize: FontSize);
        }

        string[] lines =
        [
            "État : A apte, I inapte, Z inconscient, M mort (corps barré).",
            "Posture : D debout, G agenouillé, C couché. Trait blanc : face.",
            "Case grise barrée : infranchissable. Trait noir : mur.",
        ];
        for (int index = 0; index < lines.Length; index++)
        {
            DrawString(font, new Vector2(GridOrigin.X, top + 30f + index * 16f), lines[index], fontSize: FontSize);
        }
    }

    private static Color SideColor(Side side) => side switch
    {
        Side.Player => PlayerColor,
        Side.Hostile => HostileColor,
        _ => NeutralColor,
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
