using System.Net;
using Loja.Api.Http;
using Loja.Application.Catalogo.Queries;

namespace Loja.IntegrationTests;

public class ProdutoTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_ShouldAnswerWithTheAddressOfTheProduct()
    {
        var response = await _client.PostAsJsonAsync("/api/produtos", new { nome = "Café", preco = 32.5m });

        var produto = await _client.GetFromJsonAsync<ProdutoDto>(response.Headers.Location);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Café", produto!.Nome);
    }

    [Fact]
    public async Task Post_WhenNameIsTaken_ShouldAnswer409()
    {
        await _client.PostAsJsonAsync("/api/produtos", new { nome = "Chá", preco = 10m });

        var response = await _client.PostAsJsonAsync("/api/produtos", new { nome = "CHÁ", preco = 12m });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Produto.NomeEmUso", (await response.Content.ReadFromJsonAsync<ErroDaApi>())!.Codigo);
    }

    [Fact]
    public async Task Get_WhenItDoesNotExist_ShouldAnswer404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/produtos/{Guid.NewGuid()}")).StatusCode);
}
