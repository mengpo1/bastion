namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Parité des deux copies du scénario de combat de T1 (LOT-1W, §17) : celle des tests de la simulation
/// (<see cref="CombatScenario"/>) et celle du client Godot (<c>src/Bastion.Client.Godot/CombatScenario.cs</c>, espace de noms
/// <c>Bastion.Client</c>). Elles doivent être identiques, à l'espace de noms et au commentaire de provenance près : la
/// comparaison lit les deux fichiers depuis la racine du dépôt, retire la ligne d'espace de noms et les lignes de commentaire
/// de documentation (<c>///</c>), puis compare le code restant ligne à ligne.
/// </summary>
public class CombatScenarioParityTests
{
    private static string RepositoryRoot()
    {
        string? directory = AppContext.BaseDirectory;
        while (directory is not null && !File.Exists(Path.Combine(directory, "Bastion.slnx")))
        {
            directory = Path.GetDirectoryName(directory);
        }

        return directory ?? throw new InvalidOperationException("Racine du dépôt introuvable (Bastion.slnx).");
    }

    private static string[] Code(string relativePath) =>
        File.ReadAllLines(Path.Combine(RepositoryRoot(), relativePath))
            .Where(line => !line.TrimStart().StartsWith("///", StringComparison.Ordinal) && !line.StartsWith("namespace ", StringComparison.Ordinal))
            .ToArray();

    [Fact]
    public void Client_copy_is_identical_to_the_test_data_apart_from_namespace_and_documentation()
    {
        string[] tests = Code("tests/Bastion.Simulation.Tests/Battle/CombatScenario.cs");
        string[] client = Code("src/Bastion.Client.Godot/CombatScenario.cs");
        Assert.True(tests.Length > 50, "Le fichier des tests paraît vide.");
        Assert.Equal(tests, client);
    }

    [Fact]
    public void Both_copies_declare_their_own_namespace()
    {
        string root = RepositoryRoot();
        Assert.Contains("namespace Bastion.Simulation.Tests.Battle;", File.ReadAllText(Path.Combine(root, "tests/Bastion.Simulation.Tests/Battle/CombatScenario.cs")), StringComparison.Ordinal);
        Assert.Contains("namespace Bastion.Client;", File.ReadAllText(Path.Combine(root, "src/Bastion.Client.Godot/CombatScenario.cs")), StringComparison.Ordinal);
    }
}
