using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement.Geometry;

/// <summary>
/// Garde du contrat orthogonal de <see cref="StepGeometry.TranslationIsFree"/> (mandat LOT-1U v1.4, §7 ; MEC-0009,
/// section 8) : le test des axes séparateurs de cette primitive n'est exact que pour une translation d'une case à une voisine
/// orthogonale. Tout autre appel lève <see cref="ArgumentException"/> au lieu de rendre une réponse qui pourrait être
/// fausse ; les appels valides (quatre voisines orthogonales, tout cap, volume centré ou décalé) répondent comme avant.
/// Constat m1 de la relecture indépendante du lot (garde non couverte par un test).
/// </summary>
public sealed class TranslationContractTests
{
    private static readonly UnitBody Prone = new(600m, 1800m, 500m, -750m);

    private static TacticalMap Open() => new TacticalMapBuilder(7, 7, 1500m).Build();

    public static TheoryData<int, int> OutOfContract() => new()
    {
        { 0, 0 },
        { 1, 1 },
        { -1, 1 },
        { 2, 0 },
        { 0, -2 },
        { 2, 1 },
    };

    [Theory]
    [MemberData(nameof(OutOfContract))]
    public void TranslationToANonOrthogonalNeighbour_IsRefusedByTheGuard_ForEveryHeadingAndBody(int columns, int rows)
    {
        var from = new GridPosition(3, 3);
        var to = new GridPosition(3 + columns, 3 + rows);
        foreach (UnitBody body in new[] { UnitBody.StandardHuman, Prone })
        {
            var geometry = new StepGeometry(Open(), body);
            foreach (Direction heading in Enum.GetValues<Direction>())
            {
                ArgumentException error = Assert.Throws<ArgumentException>(() => geometry.TranslationIsFree(from, to, heading));
                Assert.Equal("to", error.ParamName);
            }
        }
    }

    [Fact]
    public void TranslationToAnOrthogonalNeighbour_IsAnsweredAsBefore_FreeOnAnOpenMap()
    {
        var from = new GridPosition(3, 3);
        foreach (UnitBody body in new[] { UnitBody.StandardHuman, Prone })
        {
            var geometry = new StepGeometry(Open(), body);
            foreach (Direction side in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
            {
                foreach (Direction heading in Enum.GetValues<Direction>())
                {
                    Assert.True(geometry.TranslationIsFree(from, from.Step(side), heading), $"{body} {side} {heading}");
                }
            }
        }
    }
}
