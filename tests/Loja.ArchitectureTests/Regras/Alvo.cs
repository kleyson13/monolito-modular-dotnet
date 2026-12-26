using System.Reflection;
using System.Runtime.CompilerServices;

namespace Loja.ArchitectureTests.Regras;

internal sealed record Alvo(string Raiz, Assembly Domain, Assembly Application, Assembly Infrastructure, Assembly Api)
{
    public static readonly string[] Contextos = ["Catalogo", "Pedidos"];

    public IReadOnlyList<Type> GetTypes(Assembly assembly, string camada) =>
        assembly.GetTypes()
            .Where(type => !type.IsDefined(typeof(CompilerGeneratedAttribute)))
            .Where(type => $"{type.Namespace}.".StartsWith($"{Raiz}.{camada}.", StringComparison.Ordinal))
            .ToList();

    public IReadOnlyList<Type> GetEntidades() =>
        GetTypes(Domain, "Domain")
            .Where(type => type.IsClass && type.Namespace!.EndsWith(".Entities", StringComparison.Ordinal))
            .ToList();
}
