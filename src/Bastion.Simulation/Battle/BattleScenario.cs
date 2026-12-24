using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Ressources individuelles d'une unité (QO-10) : plafonds et récupérations par entrée de phase des TU et de
/// l'énergie, et soldes courants. Les contrôles sont ceux de MEC-0004 §3.2 : plafonds strictement positifs,
/// récupérations positives ou nulles, soldes entre 0 et le plafond, sans écrêtage. Ils sont faits à la création de la
/// bataille (<see cref="BattleRules.Create"/>), qui refuse un scénario invalide.
/// </summary>
public sealed record UnitResources(int MaxTu, int TuRecovery, int MaxEnergy, int EnergyRecovery, int Tu, int Energy);

/// <summary>
/// Unité d'un scénario (M6-C01) : identifiant, camp, état tactique, posture, case, orientation, emprise effective de
/// son type dans sa posture (QO-11, Q1.2 : le moteur ne choisit aucune valeur par défaut) et ressources. L'unité est
/// ancrée sur sa case (1P-Q2, A1) : le centre de son volume est celui de la case, décalé de
/// <see cref="UnitBody.ForwardOffsetMm"/> le long de sa face (couché : tête sur la case, corps vers l'arrière) ; les huit
/// orientations sont admises pour toute posture et tout état (1P-Q3).
/// </summary>
/// <param name="Combat">
/// Caractéristiques, santé et munitions de l'unité (<c>MEC-0008</c>), dans un scénario de combat seulement ; son profil
/// doit alors porter des données de combat (<see cref="UnitProfile.Combat"/>).
/// </param>
/// <param name="Profile">
/// Profil de son type (MEC-0007) : volumes et yeux par posture, champ de vision, portée, coûts de rotation et de
/// posture. Facultatif : sans profil, l'unité ne voit rien et ne peut ni changer de posture ni tourner sur place, comme
/// dans les scénarios techniques d'I3 (MEC-0007, M7-C01). Avec un profil, <paramref name="Body"/> doit être le volume du
/// profil dans la posture de l'unité.
/// </param>
public sealed record BattleUnitSetup(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    UnitBody Body,
    UnitResources Resources,
    UnitProfile? Profile = null,
    Combatant? Combat = null)
{
    /// <summary>
    /// État de penché initial (<c>MEC-0010</c>, M10-C01), neutre par défaut. Interne : réservé aux batailles synthétiques des
    /// tests d'acceptation (mandat LOT-1W-P-1, §2.2) ; aucun scénario livré ne peut créer une unité penchée.
    /// </summary>
    internal Lean Lean { get; init; }
}

/// <summary>
/// Relations entre les camps (QO-14) : un libellé non vide par paire, conservé sans interprétation ni modification
/// en cours de bataille (T1K-46, T1K-47). Leurs valeurs et leurs effets ne sont pas décidés (LOT-1K/06 L39).
/// </summary>
public sealed record SideRelations(string PlayerHostile, string PlayerNeutral, string HostileNeutral);

/// <summary>
/// Connaissance initiale déclarée par le scénario (A-10.4, 1P-Q6 b) : le camp <paramref name="Observer"/> connaît
/// l'unité <paramref name="Unit"/> d'un autre camp pendant toute la bataille (1P-Q6 a, M6-C08).
/// </summary>
public sealed record DeclaredKnowledge(Side Observer, UnitId Unit);

/// <summary>
/// Déclaration d'un terrain fixe inconnu d'un camp : une case, ou un mur si <paramref name="WallSide"/> est donné.
/// Le terrain fixe est entièrement connu de tous les camps dans MEC-0006 (B-7) : toute déclaration de ce type est
/// refusée à la création (T1K-100, scénario A). Elle n'existe que pour pouvoir être refusée explicitement.
/// </summary>
public sealed record UnknownFixedTerrain(Side Observer, GridPosition Cell, Direction? WallSide);

/// <summary>
/// Scénario d'une bataille (M6-C01) : carte, unités des trois camps, relations, connaissances déclarées et
/// déclarations de terrain inconnu. C'est une donnée de test au sens d'A-10.4 ; il est validé en entier par
/// <see cref="BattleRules.Create"/>.
/// </summary>
/// <param name="MovementRules">
/// Barème de la marche (MEC-0003), donnée facultative du scénario. Sans barème, toute demande de zone et tout ordre de
/// marche sont refusés (<see cref="BattleCommandRefusal.NoMovementRules"/>), comme pour les scénarios de la tranche I1.
/// Avec ou sans barème, des unités non-Joueur peuvent rester cachées au Joueur (1P-Q6 b, B-7) : la garde d'incrément de
/// la tranche I2, qui imposait de les déclarer toutes, est supprimée en I3 (LOT-1S, mandat §4).
/// </param>
/// <param name="Combat">
/// Réglages de combat (<c>MEC-0008</c>) : leur présence fait du scénario un scénario de combat, où s'appliquent les règles
/// de T1 (tir, dégâts et mort, révélation du tireur, expiration des connaissances déclarées, Hostiles postés, issue). Sans
/// réglages, le scénario conserve les comportements de <c>MEC-0006</c>, <c>MEC-0007</c> et <c>MEC-0009</c>.
/// </param>
public sealed record BattleScenario(
    TacticalMap Map,
    IReadOnlyList<BattleUnitSetup> Units,
    SideRelations Relations,
    IReadOnlyList<DeclaredKnowledge> DeclaredKnowledge,
    IReadOnlyList<UnknownFixedTerrain> UnknownFixedTerrain,
    MovementRules? MovementRules = null,
    CombatSettings? Combat = null);
