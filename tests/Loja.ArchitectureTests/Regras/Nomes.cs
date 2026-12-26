using System.Reflection;
using System.Text.RegularExpressions;

namespace Loja.ArchitectureTests.Regras;

internal static partial class Nomes
{
    private const BindingFlags Declarados =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static IReadOnlyList<string> FindBooleanosSemIs(Alvo alvo) =>
        alvo.GetTypes(alvo.Domain, "Domain")
            .Concat(alvo.GetTypes(alvo.Application, "Application"))
            .SelectMany(type => type.GetProperties(Declarados))
            .Where(property => property.PropertyType == typeof(bool) && !Booleano().IsMatch(property.Name))
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name}")
            .ToList();

    public static IReadOnlyList<string> FindAssincronosForaDoPadrao(Alvo alvo) =>
        alvo.GetTypes(alvo.Application, "Application")
            .Concat(alvo.GetTypes(alvo.Infrastructure, "Infrastructure"))
            .SelectMany(type => type.GetMethods(Declarados))
            .Where(method => typeof(Task).IsAssignableFrom(method.ReturnType) && !method.Name.Contains('<', StringComparison.Ordinal))
            .Where(method => !method.Name.EndsWith("Async", StringComparison.Ordinal) || !HasCancelamento(method))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}")
            .ToList();

    public static IReadOnlyList<string> FindTestesForaDoPadrao(IEnumerable<Type> tipos) =>
        tipos.SelectMany(type => type.GetMethods(Declarados))
            .Where(method => method.IsDefined(typeof(FactAttribute)) && !Teste().IsMatch(method.Name))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}")
            .ToList();

    private static bool HasCancelamento(MethodInfo method) =>
        method.GetParameters().Any(parameter => parameter.ParameterType == typeof(CancellationToken));

    [GeneratedRegex("^Is[A-Z]")]
    private static partial Regex Booleano();

    [GeneratedRegex("^[A-Z][A-Za-z0-9]*(_When[A-Z][A-Za-z0-9]*)?_Should[A-Z][A-Za-z0-9]*$")]
    private static partial Regex Teste();
}
