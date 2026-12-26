using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Domain.Pedidos;

public static class PedidosErrors
{
    public static readonly Error SemItens = new("Pedido.SemItens", "Inclua ao menos um item no pedido.");

    public static readonly Error QuantidadeInvalida = new("Pedido.QuantidadeInvalida", "A quantidade precisa ser maior que zero.");

    public static readonly Error ProdutoIndisponivel = new("Pedido.ProdutoIndisponivel", "Um dos produtos não está no catálogo.");

    public static readonly Error JaConfirmado = Error.Conflito("Pedido.JaConfirmado", "Este pedido já foi confirmado.");

    public static readonly Error NaoEncontrado = Error.NaoEncontrado("Pedido.NaoEncontrado", "Pedido não encontrado.");
}
