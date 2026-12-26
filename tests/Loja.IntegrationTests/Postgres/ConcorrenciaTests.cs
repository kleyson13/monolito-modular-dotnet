using System.Net;
using Loja.Application.Catalogo.CriarProduto;
using Loja.Application.Pedidos.CriarPedido;

namespace Loja.IntegrationTests.Postgres;

public class ConcorrenciaTests(PostgresFactory factory) : IClassFixture<PostgresFactory>
{
    private const int Tentativas = 10;

    [PostgresFact]
    public async Task CriarProduto_WhenTheSameNameArrivesTogether_ShouldAcceptOnlyOne()
    {
        var client = factory.CreateClient();

        var status = await SendTogetherAsync(() => client.PostAsJsonAsync("/api/produtos", new { nome = "Café", preco = 32.5m }));

        Assert.Single(status, HttpStatusCode.Created);
        Assert.Equal(Tentativas - 1, status.Count(codigo => codigo == HttpStatusCode.Conflict));
    }

    [PostgresFact]
    public async Task ConfirmarPedido_WhenConfirmedTogether_ShouldAcceptOnlyOne()
    {
        var client = factory.CreateClient();
        var criado = await client.PostAsJsonAsync("/api/produtos", new { nome = "Chá", preco = 10m });
        var produtoId = (await criado.Content.ReadFromJsonAsync<ProdutoCriado>())!.Id;
        var aberto = await client.PostAsJsonAsync("/api/pedidos", new { itens = new[] { new { produtoId, quantidade = 1 } } });
        var pedidoId = (await aberto.Content.ReadFromJsonAsync<PedidoCriado>())!.Id;

        var status = await SendTogetherAsync(() => client.PostAsync($"/api/pedidos/{pedidoId}/confirmar", null));

        Assert.Single(status, HttpStatusCode.NoContent);
        Assert.Equal(Tentativas - 1, status.Count(codigo => codigo == HttpStatusCode.Conflict));
    }

    private static async Task<HttpStatusCode[]> SendTogetherAsync(Func<Task<HttpResponseMessage>> send) =>
        (await Task.WhenAll(Enumerable.Range(0, Tentativas).Select(_ => send()))).Select(response => response.StatusCode).ToArray();
}
