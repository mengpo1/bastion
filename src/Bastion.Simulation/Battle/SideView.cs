using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Source de la connaissance d'une unité dans la vue d'un camp (addendum du LOT-1P, points 2, 4 et 7 ; M6-C14). Les
/// sources de détection physique (obstruction, contact maintenu, rencontre) ne concernent que la vue du Joueur ; elles
/// ne constituent pas le système de perception de Bastion, que de futures sources pourront compléter (mandat LOT-1S,
/// §10). L'ordre des valeurs est celui dans lequel une vue liste les sources d'une unité.
/// </summary>
public enum KnowledgeBasis
{
    /// <summary>Unité du camp observateur.</summary>
    Own,

    /// <summary>Unité d'un autre camp, déclarée connue par le scénario (A-10.4, 1P-Q6 a et b).</summary>
    Declared,

    /// <summary>
    /// Obstruction (M6-C12) : l'unité a bloqué la première portion bloquée d'un pas refusé d'une unité du Joueur ; la
    /// source dure jusqu'au premier pas accepté de cette unité (1P-Q9), à travers sélections, phases et tours.
    /// </summary>
    Obstruction,

    /// <summary>
    /// Contact maintenu (M6-C14, PA-α étendue par 1P-Q11) : une unité du Joueur touche l'unité, ou, pour un corps, le
    /// touche ou le recouvre. Cette source maintient une unité déjà visible ou rencontrée ; elle n'en révèle aucune.
    /// </summary>
    Contact,

    /// <summary>
    /// Rencontre (M6-C13) : source transitoire d'un pas accepté. Elle n'apparaît que dans la restitution de ce pas
    /// (<see cref="WalkStepReport.Encountered"/>), jamais dans une vue rendue par <see cref="BattleState.ViewOf"/>.
    /// </summary>
    Encounter,

    /// <summary>
    /// Vue (MEC-0007, M7-C06) : au moins une unité consciente du camp observateur voit l'unité, c'est-à-dire l'un de ses
    /// points visés, dans son champ, à sa portée et par une ligne de vue dégagée. Réévaluée à chaque événement physique,
    /// jamais par une sélection, une fin de phase ou un changement de tour.
    /// </summary>
    Sight,

    /// <summary>
    /// Révélation par le tir (<c>MEC-0008</c>, M8-C09) : l'unité a tiré sur une unité du camp observateur, touché ou
    /// manqué ; la source dure jusqu'à son premier pas exécuté et accepté, sa mort, ou la clôture de la première phase
    /// complète du camp observateur qui commence après le tir. Scénarios de combat seulement.
    /// </summary>
    Shot,

    /// <summary>
    /// Mémoire de phase (<c>MEC-0008</c>, M8-C16) : le camp observateur a vu cette unité ennemie, consciente, pendant sa
    /// phase en cours, et ne la voit plus. La source dure jusqu'à la clôture de cette phase, ou jusqu'à la mort de l'unité si
    /// le camp l'observe. Seule source de l'unité, elle la décrit dans l'état où le camp l'a vue en dernier. Scénarios de
    /// combat seulement.
    /// </summary>
    Memory,
}

/// <summary>
/// Unité telle qu'un camp la connaît : identité, camp, état tactique, posture, case, orientation et emprise réelle,
/// en millimètres entiers. <paramref name="Resources"/> n'est donné que pour les unités du camp observateur ;
/// <paramref name="Bases"/> liste la ou les sources de cette connaissance. Une unité connue par la seule mémoire
/// (<see cref="KnownFromMemoryOnly"/>) est décrite dans l'état où le camp l'a vue en dernier (M8-C16).
/// </summary>
/// <param name="Profile">Profil du type (MEC-0007), donné seulement pour les unités du camp observateur qui en ont un.</param>
/// <param name="Combat">
/// Caractéristiques, santé et munitions (<c>MEC-0008</c>, M8-C01, M8-C02), données seulement pour les unités du camp
/// observateur qui en ont, comme les ressources ; jamais pour une unité d'un autre camp.
/// </param>
/// <param name="ForwardOffsetMm">
/// Ancrage du volume (A1) : décalage signé, en millimètres, du centre du volume par rapport au centre de la case, le long
/// de la face (négatif vers l'arrière) ; −750 pour un couché ancré par la tête, 0 pour un volume centré. Donné pour toute
/// unité connue, comme les dimensions : il place le volume réel, il ne dit rien du profil.
/// </param>
public sealed record KnownUnit(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    int WidthMm,
    int DepthMm,
    int HeightMm,
    UnitResources? Resources,
    IReadOnlyList<KnowledgeBasis> Bases,
    UnitProfile? Profile = null,
    int ForwardOffsetMm = 0,
    Combatant? Combat = null)
{
    /// <summary>État de penché de l'unité (<c>MEC-0010</c>, M10-C09), réel ou mémorisé comme sa posture.</summary>
    public Lean Lean { get; init; }

    /// <summary>
    /// Partie haute du volume d'une unité penchée, <c>null</c> au neutre. <see cref="WidthMm"/>, <see cref="DepthMm"/> et
    /// <see cref="HeightMm"/> restent ceux du volume de la posture ; <see cref="BattleRules.BodyVolumes"/> donne le volume réel
    /// complet.
    /// </summary>
    public LeanedUpperBody? UpperBody { get; init; }

    /// <summary>L'unité n'est-elle connue que par la mémoire de phase (M8-C16) ?</summary>
    public bool KnownFromMemoryOnly => Bases.Count == 1 && Bases[0] == KnowledgeBasis.Memory;
}

/// <summary>
/// Vue d'un camp (M6-C08) : la carte entière, connue de tous (B-7), et les unités que ce camp connaît, dans l'ordre
/// canonique de leurs identifiants. Aucune unité cachée n'y figure ; pour le Joueur, les unités révélées y figurent
/// tant qu'une source les maintient (M6-C14). Immuable ; rendue par <see cref="BattleState.ViewOf"/>.
/// </summary>
public sealed class SideView
{
    internal SideView(Side observer, TacticalMap map, IReadOnlyList<KnownUnit> units)
    {
        Observer = observer;
        Map = map;
        Units = units;
    }

    public Side Observer { get; }

    public TacticalMap Map { get; }

    public IReadOnlyList<KnownUnit> Units { get; }
}
