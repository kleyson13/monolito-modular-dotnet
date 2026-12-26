using Loja.Api.Modules;
using Loja.Application.Cqrs;
using Loja.ArchitectureTests.Regras;
using Loja.Domain.SharedKernel.Primitives;
using Loja.Infrastructure.Modules;

namespace Loja.ArchitectureTests;

public class ArchitectureTests
{
    private static readonly Alvo Loja = new(
        "Loja",
        typeof(Entity).Assembly,
        typeof(ICommand<>).Assembly,
        typeof(IModule).Assembly,
        typeof(IEndpointModule).Assembly);

    private static readonly Type[] Testes =
    [
        .. typeof(ArchitectureTests).Assembly.GetTypes().Where(type => type.Namespace == typeof(ArchitectureTests).Namespace),
        .. typeof(Domain.UnitTests.PedidoTests).Assembly.GetTypes(),
        .. typeof(IntegrationTests.PedidoTests).Assembly.GetTypes()
    ];

    [Fact]
    public void Dominio_ShouldNotDependOnFrameworks() => Assert.Empty(Dependencias.FindTecnologiaNoDominio(Loja));

    [Fact]
    public void Dominio_ShouldNotDependOnOtherLayers() => Assert.Empty(Dependencias.FindOutrasCamadasNoDominio(Loja));

    [Fact]
    public void Aplicacao_ShouldNotDependOnInfrastructure() => Assert.Empty(Dependencias.FindInfraestruturaNaAplicacao(Loja));

    [Fact]
    public void Infraestrutura_ShouldNotDependOnApi() => Assert.Empty(Dependencias.FindApiNaInfraestrutura(Loja));

    [Fact]
    public void Endpoints_ShouldNeverTouchTheDatabase() => Assert.Empty(Dependencias.FindBancoNosEndpoints(Loja));

    [Fact]
    public void ContextosDoDominio_ShouldNotDependOnEachOther() => Assert.Empty(Dependencias.FindContextosCruzadosNoDominio(Loja));

    [Fact]
    public void ContextosDaAplicacao_ShouldReachSiblingsOnlyThroughContracts() => Assert.Empty(Dependencias.FindContextosCruzadosNaAplicacao(Loja));

    [Fact]
    public void Entidades_ShouldNotExposePublicSetters() => Assert.Empty(Entidades.FindSettersPublicos(Loja));

    [Fact]
    public void Entidades_ShouldNotHavePublicConstructors() => Assert.Empty(Entidades.FindConstrutoresPublicos(Loja));

    [Fact]
    public void Entidades_ShouldExposeCollectionsAsReadOnly() => Assert.Empty(Entidades.FindColecoesAlteraveis(Loja));

    [Fact]
    public void CommandHandlers_ShouldBeInternalSealedAndLiveNextToTheirCommand() => Assert.Empty(Organizacao.FindHandlersForaDoPadrao(Loja));

    [Fact]
    public void ContextosDaAplicacao_ShouldKeepTheirRootNamespaceEmpty() => Assert.Empty(Organizacao.FindTiposNaRaizDoContexto(Loja));

    [Fact]
    public void Repositorios_ShouldLiveInRepositoriesFolders() => Assert.Empty(Organizacao.FindRepositoriosForaDaPasta(Loja));

    [Fact]
    public void ConfiguracoesDoEf_ShouldLiveInPersistenceFolders() => Assert.Empty(Organizacao.FindConfiguracoesForaDaPasta(Loja));

    [Fact]
    public void ContextoComRepositorio_ShouldDeclareAModule() => Assert.Empty(Organizacao.FindContextosSemModulo(Loja));

    [Fact]
    public void Booleanos_ShouldStartWithIs() => Assert.Empty(Nomes.FindBooleanosSemIs(Loja));

    [Fact]
    public void MetodosAssincronos_ShouldEndWithAsyncAndAcceptCancellation() => Assert.Empty(Nomes.FindAssincronosForaDoPadrao(Loja));

    [Fact]
    public void Testes_ShouldFollowTheNamingPattern() => Assert.Empty(Nomes.FindTestesForaDoPadrao(Testes));
}
