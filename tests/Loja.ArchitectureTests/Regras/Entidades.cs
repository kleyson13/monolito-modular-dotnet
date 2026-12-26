using System.Collections;
using System.Reflection;

namespace Loja.ArchitectureTests.Regras;

internal static class Entidades
{
    private const BindingFlags Publicos = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    public static IReadOnlyList<string> FindSettersPublicos(Alvo alvo) =>
        FindPropriedades(alvo, property => property.SetMethod is { IsPublic: true });

    public static IReadOnlyList<string> FindColecoesAlteraveis(Alvo alvo) =>
        FindPropriedades(alvo, property =>
            property.PropertyType != typeof(string)
            && typeof(IEnumerable).IsAssignableFrom(property.PropertyType)
            && !(property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(IReadOnlyCollection<>)));

    public static IReadOnlyList<string> FindConstrutoresPublicos(Alvo alvo) =>
        alvo.GetEntidades()
            .Where(type => type.GetConstructors(Publicos).Length > 0)
            .Select(type => type.Name)
            .ToList();

    private static List<string> FindPropriedades(Alvo alvo, Func<PropertyInfo, bool> isForaDaRegra) =>
        alvo.GetEntidades()
            .SelectMany(type => type.GetProperties(Publicos))
            .Where(isForaDaRegra)
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name}")
            .ToList();
}
