using System.Globalization;
using Loja.Domain.Catalogo;
using Loja.Domain.Catalogo.Entities;

namespace Loja.Domain.UnitTests;

public class ProdutoTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_ShouldTrimTheName() =>
        Assert.Equal("Café", Produto.Create("  Café ", 32.5m, Agora).Value.Nome);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenNameIsBlank_ShouldFail(string nome) =>
        Assert.Equal(CatalogoErrors.NomeInvalido, Produto.Create(nome, 10m, Agora).Error);

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("0.001")]
    [InlineData("1000000")]
    public void Create_WhenPriceIsInvalid_ShouldFail(string preco) =>
        Assert.Equal(CatalogoErrors.PrecoInvalido, Produto.Create("Café", decimal.Parse(preco, CultureInfo.InvariantCulture), Agora).Error);

    [Fact]
    public void Delete_WhenAlreadyDeleted_ShouldKeepTheFirstDate()
    {
        var produto = Produto.Create("Café", 32.5m, Agora).Value;

        produto.Delete(Agora);
        produto.Delete(Agora.AddDays(1));

        Assert.True(produto.IsExcluido);
        Assert.Equal(Agora, produto.ExcluidoEm);
    }
}
