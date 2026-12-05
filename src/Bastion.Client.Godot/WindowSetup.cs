using Godot;

namespace Bastion.Client;

/// <summary>
/// Adaptation de la fenêtre à l'écran, une seule fois au démarrage (addendum correctif nº 2 du lot 1R). Sur un écran
/// Retina, Godot 4 compte la taille de la fenêtre en pixels physiques : la fenêtre de base y paraîtrait deux fois trop
/// petite. L'aide multiplie donc la taille de base de <c>project.godot</c> par l'échelle de l'écran, la réduit si elle
/// dépasse 90 % de la zone utilisable, centre la fenêtre et pose une taille minimale. Le mode d'étirement
/// <c>canvas_items</c> fait ensuite suivre l'interface et le plateau.
/// </summary>
/// <remarks>
/// Aide statique appelée par la première scène (et par la scène de bataille, si elle est lancée seule depuis
/// l'éditeur), plutôt qu'un autoload : un appel explicite et visible, sans nœud global de plus dans l'arbre ni section
/// supplémentaire dans <c>project.godot</c>. Elle n'adapte rien à l'écran en mode headless, où elle donne seulement la
/// taille de base à la fenêtre racine virtuelle, ni pendant le contrôle fumée : celui-ci envoie ses clics en pixels de la
/// toile, que Godot interprète en pixels de fenêtre ; il lui faut une fenêtre à la taille de base, à l'échelle 1. Le
/// calcul lui-même, <see cref="Compute"/>, est pur et vérifié par le contrôle fumée.
/// </remarks>
internal static class WindowSetup
{
    /// <summary>Taille de base de la fenêtre, celle de <c>project.godot</c>.</summary>
    internal static readonly Vector2I BaseSize = new(1280, 900);

    /// <summary>Part de la zone utilisable de l'écran que la fenêtre ne dépasse pas.</summary>
    internal const float MaxScreenShare = 0.9f;

    /// <summary>Taille minimale, en part de la taille de base, avant l'échelle de l'écran.</summary>
    internal const float MinSizeShare = 0.6f;

    private static bool _done;

    /// <summary>Vrai si l'adaptation a été appliquée à la fenêtre.</summary>
    internal static bool Applied { get; private set; }

    /// <summary>Adapte la fenêtre à l'écran, une seule fois par processus ; pas en mode headless ni en contrôle fumée.</summary>
    internal static void AdaptOnce()
    {
        if (_done)
        {
            return;
        }

        _done = true;
        if (DisplayServer.GetName() == "headless")
        {
            // Sans affichage, la fenêtre racine reste virtuelle, de 64 × 64 pixels : l'étirement canvas_items y
            // réduirait la toile au vingtième, et un clic donné en pixels de fenêtre tomberait vingt fois trop loin.
            // Elle reçoit la taille de base : la toile y est à l'échelle 1, comme sous Xvfb ou sur un écran d'échelle 1.
            ((SceneTree)Engine.GetMainLoop()).Root.Size = BaseSize;
            return;
        }

        if (OS.GetCmdlineUserArgs().Contains("--smoke-test"))
        {
            return;
        }

        int screen = DisplayServer.WindowGetCurrentScreen();
        (Vector2I size, Vector2I position, Vector2I minimum) =
            Compute(BaseSize, DisplayServer.ScreenGetScale(screen), DisplayServer.ScreenGetUsableRect(screen));

        // Par le nœud de la fenêtre racine, et non par DisplayServer seul : constaté sous Xvfb, un
        // DisplayServer.WindowSetSize au démarrage redimensionne la fenêtre du système sans prévenir la fenêtre racine,
        // dont la toile garde alors l'ancienne taille, sans étirement, jusqu'au redimensionnement suivant.
        Window root = ((SceneTree)Engine.GetMainLoop()).Root;
        root.Size = size;
        root.MinSize = minimum;
        root.Position = position;
        Applied = true;
    }

    /// <summary>
    /// Taille, position et taille minimale de la fenêtre pour une échelle d'écran et une zone utilisable données :
    /// taille de base × échelle, réduite en gardant les proportions si elle dépasse 90 % de la zone utilisable,
    /// centrée dans cette zone ; taille minimale de 60 % de la base × échelle, sans dépasser la taille retenue.
    /// </summary>
    internal static (Vector2I Size, Vector2I Position, Vector2I MinSize) Compute(Vector2I baseSize, float scale, Rect2I usable)
    {
        float safeScale = scale > 0f ? scale : 1f;
        var wanted = new Vector2(baseSize.X * safeScale, baseSize.Y * safeScale);
        var limit = new Vector2(usable.Size.X * MaxScreenShare, usable.Size.Y * MaxScreenShare);
        float reduction = Mathf.Min(1f, Mathf.Min(limit.X / wanted.X, limit.Y / wanted.Y));
        var size = new Vector2I(Mathf.RoundToInt(wanted.X * reduction), Mathf.RoundToInt(wanted.Y * reduction));
        Vector2I position = usable.Position + ((usable.Size - size) / 2);
        var minimum = new Vector2I(
            Mathf.Min(size.X, Mathf.RoundToInt(baseSize.X * MinSizeShare * safeScale)),
            Mathf.Min(size.Y, Mathf.RoundToInt(baseSize.Y * MinSizeShare * safeScale)));
        return (size, position, minimum);
    }
}
