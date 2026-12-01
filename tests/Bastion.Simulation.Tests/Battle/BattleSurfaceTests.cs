using System.Reflection;
using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Battle;

/// <summary>
/// Surface publique, par réflexion (mandat §6 et §9, critère C3) : INV-3, aucun type du noyau géométrique n'apparaît
/// dans la surface publique ; INV-8, le motif de suspension reste interne. La comparaison des sorties publiques des
/// deux motifs est faite par <c>BattlePhaseTests.A103_B3_DistinctInternalReasons_SameMessage_NoPublicMemberDistinguishesThem</c>.
/// </summary>
public class BattleSurfaceTests
{
    private const BindingFlags Visible = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Assembly Simulation = typeof(BattleRules).Assembly;

    /// <summary>Membres accessibles hors de l'assembly : publics ou protégés (famille, ou famille ou assembly).</summary>
    private static bool IsExposed(MemberInfo member) => member switch
    {
        MethodBase method => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly,
        FieldInfo field => field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly,
        PropertyInfo property => property.GetAccessors(nonPublic: true).Any(IsExposed),
        EventInfo @event => @event.AddMethod is MethodInfo add && IsExposed(add),
        Type nested => nested.IsNestedPublic || nested.IsNestedFamily || nested.IsNestedFamORAssem,
        _ => false,
    };

    /// <summary>Types nommés par la signature d'un membre exposé, y compris les arguments génériques et les éléments.</summary>
    private static IEnumerable<Type> SignatureTypes(MemberInfo member) => member switch
    {
        MethodInfo method => method.GetParameters().Select(p => p.ParameterType).Append(method.ReturnType),
        ConstructorInfo constructor => constructor.GetParameters().Select(p => p.ParameterType),
        FieldInfo field => [field.FieldType],
        PropertyInfo property => property.GetIndexParameters().Select(p => p.ParameterType).Append(property.PropertyType),
        EventInfo @event => @event.EventHandlerType is Type handler ? [handler] : [],
        _ => [],
    };

    private static IEnumerable<Type> Expand(Type type)
    {
        yield return type;
        if (type.HasElementType && type.GetElementType() is Type element)
        {
            foreach (Type inner in Expand(element))
            {
                yield return inner;
            }
        }

        if (type.IsGenericType)
        {
            foreach (Type inner in type.GetGenericArguments().SelectMany(Expand))
            {
                yield return inner;
            }
        }
    }

    /// <summary>Tous les types nommés par la surface exposée des types publics de l'assembly de simulation.</summary>
    private static List<(string Where, Type Type)> ExposedSurface()
    {
        var surface = new List<(string, Type)>();
        foreach (Type type in Simulation.GetExportedTypes())
        {
            IEnumerable<Type> heritage = new[] { type.BaseType }.OfType<Type>().Concat(type.GetInterfaces());
            surface.AddRange(heritage.SelectMany(Expand).Select(t => ($"{type.FullName} (héritage)", t)));
            foreach (MemberInfo member in type.GetMembers(Visible).Where(IsExposed))
            {
                surface.AddRange(SignatureTypes(member).SelectMany(Expand).Select(t => ($"{type.FullName}.{member.Name}", t)));
            }
        }

        return surface;
    }

    /// <summary>
    /// INV-3, M6-I04, critère C3 : aucun membre exposé d'un type public de la simulation, et en particulier de
    /// <c>Bastion.Simulation.Battle</c>, ne nomme un type du noyau : <c>Footprint</c>, <c>ConvexPolygon</c>, <c>Surd</c>,
    /// <c>Rational</c>, <c>Vec</c>, <c>ContactGeometry</c>, ni aucun autre type de son espace de noms ; ces types restent
    /// non publics.
    /// </summary>
    [Fact]
    public void INV3_NoKernelTypeAppearsInThePublicSurface()
    {
        Type[] named = [typeof(Footprint), typeof(ConvexPolygon), typeof(Surd), typeof(Rational), typeof(Vec), typeof(ContactGeometry)];
        string kernelNamespace = typeof(ContactGeometry).Namespace!;
        Type[] kernel = Simulation.GetTypes().Where(t => t.Namespace == kernelNamespace).ToArray();
        Assert.All(named, t => Assert.Contains(t, kernel));
        Assert.All(kernel, t => Assert.False(t.IsVisible, $"{t.FullName} est visible hors de l'assembly."));

        List<(string Where, Type Type)> surface = ExposedSurface();
        Assert.Contains(surface, entry => entry.Where.StartsWith("Bastion.Simulation.Battle.", StringComparison.Ordinal));
        Assert.DoesNotContain(surface, entry => entry.Type.Namespace == kernelNamespace);
    }

    /// <summary>
    /// INV-8, 1Q-A10.3 : le motif de suspension est un type interne ; la propriété qui le porte est interne ; aucun
    /// membre exposé ne le nomme ; aucune valeur d'énumération publique ne porte le nom d'un motif ; le statut public n'a
    /// qu'une seule valeur de suspension.
    /// </summary>
    [Fact]
    public void INV8_SuspensionReasonStaysInternal()
    {
        Assert.False(typeof(SuspensionReason).IsVisible);
        PropertyInfo suspension = typeof(BattleState).GetProperty(nameof(BattleState.Suspension), BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.NotNull(suspension);
        Assert.False(IsExposed(suspension));

        Assert.DoesNotContain(ExposedSurface(), entry => entry.Type == typeof(SuspensionReason));

        IEnumerable<string> publicEnumValues = Simulation.GetExportedTypes().Where(t => t.IsEnum).SelectMany(Enum.GetNames);
        Assert.DoesNotContain(publicEnumValues, name => Enum.GetNames<SuspensionReason>().Contains(name));
        Assert.Single(Enum.GetNames<BattleStatus>(), name => name.Contains("Suspend", StringComparison.Ordinal));
    }
}
