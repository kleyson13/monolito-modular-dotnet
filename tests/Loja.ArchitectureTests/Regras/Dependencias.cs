using System.Reflection;
using NetArchTest.Rules;

namespace Loja.ArchitectureTests.Regras;

internal static class Dependencias
{
    public static IReadOnlyList<string> FindTecnologiaNoDominio(Alvo alvo) =>
        FindDependentes(alvo, alvo.Domain, "Domain",
            "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "Microsoft.Extensions", "System.Text.Json", "FluentValidation");

    public static IReadOnlyList<string> FindOutrasCamadasNoDominio(Alvo alvo) =>
        FindDependentes(alvo, alvo.Domain, "Domain",
            $"{alvo.Raiz}.Application", $"{alvo.Raiz}.Infrastructure", $"{alvo.Raiz}.Api");

    public static IReadOnlyList<string> FindInfraestruturaNaAplicacao(Alvo alvo) =>
        FindDependentes(alvo, alvo.Application, "Application",
            $"{alvo.Raiz}.Infrastructure", $"{alvo.Raiz}.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore");

    public static IReadOnlyList<string> FindApiNaInfraestrutura(Alvo alvo) =>
        FindDependentes(alvo, alvo.Infrastructure, "Infrastructure", $"{alvo.Raiz}.Api");

    public static IReadOnlyList<string> FindBancoNosEndpoints(Alvo alvo) =>
        FindDependentes(alvo, alvo.Api, "Api.Endpoints", $"{alvo.Raiz}.Infrastructure", "Microsoft.EntityFrameworkCore");

    public static IReadOnlyList<string> FindContextosCruzadosNoDominio(Alvo alvo) =>
        FindEntreContextos((origem, destino) =>
            FindDependentes(alvo, alvo.Domain, $"Domain.{origem}", $"{alvo.Raiz}.Domain.{destino}"));

    public static IReadOnlyList<string> FindContextosCruzadosNaAplicacao(Alvo alvo) =>
        FindEntreContextos((origem, destino) =>
        {
            var internos = alvo.GetTypes(alvo.Application, $"Application.{destino}")
                .Where(type => type.Namespace != $"{alvo.Raiz}.Application.{destino}.Contracts")
                .Select(type => type.FullName!);

            return FindDependentes(alvo, alvo.Application, $"Application.{origem}", [.. internos, $"{alvo.Raiz}.Domain.{destino}"]);
        });

    private static List<string> FindEntreContextos(Func<string, string, IReadOnlyList<string>> find) =>
        Alvo.Contextos
            .SelectMany(origem => Alvo.Contextos
                .Where(destino => destino != origem)
                .SelectMany(destino => find(origem, destino)))
            .Distinct()
            .ToList();

    private static IReadOnlyList<string> FindDependentes(Alvo alvo, Assembly assembly, string camada, params string[] proibidos) =>
        Types.InAssembly(assembly)
            .That().ResideInNamespace($"{alvo.Raiz}.{camada}")
            .ShouldNot().HaveDependencyOnAny(proibidos)
            .GetResult()
            .FailingTypes?.Select(type => type.Name).ToList() ?? [];
}
