using Loja.Domain.Catalogo.Entities;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Domain.Catalogo;

public static class CatalogoErrors
{
    public static readonly Error NomeInvalido = new("Produto.NomeInvalido", $"Dê ao produto um nome de até {Produto.NomeMaximo} caracteres.");

    public static readonly Error NomeEmUso = Error.Conflito("Produto.NomeEmUso", "Já existe um produto com esse nome.");

    public static readonly Error PrecoInvalido = new("Produto.PrecoInvalido", "Informe um preço maior que zero, de até R$ 999.999,99 e com no máximo duas casas decimais.");

    public static readonly Error NaoEncontrado = Error.NaoEncontrado("Produto.NaoEncontrado", "Produto não encontrado.");
}
