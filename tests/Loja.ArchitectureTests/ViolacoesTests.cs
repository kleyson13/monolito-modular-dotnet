using System.Reflection;
using Loja.ArchitectureTests.Regras;

namespace Loja.ArchitectureTests;

public class ViolacoesTests
{
    private static readonly Assembly Assembly = typeof(ViolacoesTests).Assembly;

    private static readonly Alvo Violacoes = new("Violacoes", Assembly, Assembly, Assembly, Assembly);

    [Fact]
    public void Dependencias_ShouldCatchTheWrongCode()
    {
        Assert.Equal(["PedidoComBanco"], Dependencias.FindTecnologiaNoDominio(Violacoes));
        Assert.Equal(["PedidoComCasoDeUso"], Dependencias.FindOutrasCamadasNoDominio(Violacoes));
        Assert.Equal(["ConfirmarPedidoCommandHandler"], Dependencias.FindInfraestruturaNaAplicacao(Violacoes));
        Assert.Equal(["PedidoConfiguration"], Dependencias.FindApiNaInfraestrutura(Violacoes));
        Assert.Equal(["PedidoEndpoints"], Dependencias.FindBancoNosEndpoints(Violacoes));
        Assert.Equal(["PedidoComProduto"], Dependencias.FindContextosCruzadosNoDominio(Violacoes));
        Assert.Equal(["ConfirmarPedidoCommandHandler"], Dependencias.FindContextosCruzadosNaAplicacao(Violacoes));
    }

    [Fact]
    public void Entidades_ShouldCatchTheWrongCode()
    {
        Assert.Equal(["Produto.Preco"], Entidades.FindSettersPublicos(Violacoes));
        Assert.Equal(["Produto.Etiquetas"], Entidades.FindColecoesAlteraveis(Violacoes));
        Assert.Contains("Produto", Entidades.FindConstrutoresPublicos(Violacoes));
    }

    [Fact]
    public void Organizacao_ShouldCatchTheWrongCode()
    {
        Assert.Equal(["ConfirmarPedidoCommandHandler"], Organizacao.FindHandlersForaDoPadrao(Violacoes));
        Assert.Equal(["PrecosInternos"], Organizacao.FindTiposNaRaizDoContexto(Violacoes));
        Assert.Equal(["PedidoRepository"], Organizacao.FindRepositoriosForaDaPasta(Violacoes));
        Assert.Equal(["PedidoConfiguration"], Organizacao.FindConfiguracoesForaDaPasta(Violacoes));
        Assert.Equal(["Pedidos"], Organizacao.FindContextosSemModulo(Violacoes));
    }

    [Fact]
    public void Nomes_ShouldCatchTheWrongCode()
    {
        Assert.Equal(["Produto.Ativo"], Nomes.FindBooleanosSemIs(Violacoes));
        Assert.Equal(["ConfirmarPedidoCommandHandler.Handle", "PedidoRepository.SaveAsync"], Nomes.FindAssincronosForaDoPadrao(Violacoes));
        Assert.Equal(["PedidoTests.TestaPedido"], Nomes.FindTestesForaDoPadrao(Violacoes.GetTypes(Assembly, "Testes")));
    }
}
