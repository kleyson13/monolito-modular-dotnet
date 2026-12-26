using System.Net;
using Loja.Api.Http;
using Loja.Application.Catalogo.CriarProduto;
using Loja.Application.Pedidos.CriarPedido;

namespace Loja.IntegrationTests;

public class PedidoTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_ShouldUseTheCatalogPrice()
    {
        var produtoId = await CreateProdutoAsync(32.5m);

        var response = await _client.PostAsJsonAsync("/api/pedidos", new { itens = new[] { new { produtoId, quantidade = 2 } } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(65m, (await response.Content.ReadFromJsonAsync<PedidoCriado>())!.Total);
    }

    [Fact]
    public async Task Post_WhenThereAreNoItems_ShouldAnswer400()
    {
        var response = await _client.PostAsJsonAsync("/api/pedidos", new { itens = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Validacao", (await response.Content.ReadFromJsonAsync<ErroDaApi>())!.Codigo);
    }

    [Fact]
    public async Task Post_WhenAnItemIsNull_ShouldAnswer400()
    {
        var response = await _client.PostAsJsonAsync("/api/pedidos", new { itens = new object?[] { null } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_WhenProductWasDeleted_ShouldAnswer400()
    {
        var produtoId = await CreateProdutoAsync(10m);
        await _client.DeleteAsync($"/api/produtos/{produtoId}");

        var response = await _client.PostAsJsonAsync("/api/pedidos", new { itens = new[] { new { produtoId, quantidade = 1 } } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Pedido.ProdutoIndisponivel", (await response.Content.ReadFromJsonAsync<ErroDaApi>())!.Codigo);
    }

    [Fact]
    public async Task Confirm_WhenRepeated_ShouldAnswer409()
    {
        var produtoId = await CreateProdutoAsync(10m);
        var criado = await _client.PostAsJsonAsync("/api/pedidos", new { itens = new[] { new { produtoId, quantidade = 1 } } });
        var pedido = (await criado.Content.ReadFromJsonAsync<PedidoCriado>())!;

        var primeira = await _client.PostAsync($"/api/pedidos/{pedido.Id}/confirmar", null);
        var segunda = await _client.PostAsync($"/api/pedidos/{pedido.Id}/confirmar", null);

        Assert.Equal(HttpStatusCode.NoContent, primeira.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);
    }

    private async Task<Guid> CreateProdutoAsync(decimal preco)
    {
        var response = await _client.PostAsJsonAsync("/api/produtos", new { nome = $"Produto {Guid.NewGuid()}", preco });
        return (await response.Content.ReadFromJsonAsync<ProdutoCriado>())!.Id;
    }
}
