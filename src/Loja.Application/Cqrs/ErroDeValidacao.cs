using FluentValidation.Results;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Cqrs;

public static class ErroDeValidacao
{
    public const string Code = "Validacao";

    public static Error From(IReadOnlyList<ValidationFailure> failures) =>
        new(Code, failures[0].ErrorMessage);
}
