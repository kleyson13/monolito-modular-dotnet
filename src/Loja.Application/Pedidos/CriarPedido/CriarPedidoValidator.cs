using FluentValidation;

namespace Loja.Application.Pedidos.CriarPedido;

internal sealed class CriarPedidoValidator : AbstractValidator<CriarPedidoCommand>
{
    public CriarPedidoValidator()
    {
        RuleFor(command => command.Itens).NotEmpty().WithMessage("Inclua ao menos um item no pedido.");
        RuleForEach(command => command.Itens).NotNull().WithMessage("Há um item vazio no pedido.");
    }
}
