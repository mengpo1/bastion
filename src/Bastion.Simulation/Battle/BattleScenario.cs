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
/// centrée sur sa case (1P-Q2) ; les huit orientations sont admises pour toute posture et tout état (1P-Q3).
/// </summary>
public sealed record BattleUnitSetup(
    UnitId Id,
    Side Side,
    UnitCondition Condition,
    Posture Posture,
    GridPosition Position,
    Direction Orientation,
    UnitBody Body,
    UnitResources Resources);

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
/// Barème de la marche (MEC-0003), donnée facultative du scénario (garde d'incrément de la tranche I2, LOT-1P,
/// livrable 4, §3). Sans barème, tout ordre de marche est refusé (<see cref="BattleCommandRefusal.NoMovementRules"/>)
/// et des unités cachées sont admises, comme en I1. Avec un barème, toutes les unités non-Joueur doivent être déclarées
/// connues du Joueur, sinon la création est refusée (<see cref="BattleSetupErrorCode.HiddenUnitsDeferredToI3"/>).
/// </param>
public sealed record BattleScenario(
    TacticalMap Map,
    IReadOnlyList<BattleUnitSetup> Units,
    SideRelations Relations,
    IReadOnlyList<DeclaredKnowledge> DeclaredKnowledge,
    IReadOnlyList<UnknownFixedTerrain> UnknownFixedTerrain,
    MovementRules? MovementRules = null);
