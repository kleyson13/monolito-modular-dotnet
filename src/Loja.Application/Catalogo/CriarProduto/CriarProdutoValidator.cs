using FluentValidation;

namespace Loja.Application.Catalogo.CriarProduto;

internal sealed class CriarProdutoValidator : AbstractValidator<CriarProdutoCommand>
{
    public CriarProdutoValidator()
    {
        RuleFor(command => command.Nome).NotEmpty().WithMessage("Dê um nome ao produto.");
        RuleFor(command => command.Preco).GreaterThan(0).WithMessage("Informe o preço do produto.");
    }
}
