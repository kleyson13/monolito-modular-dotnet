using FluentValidation;
using Loja.Domain.SharedKernel.Primitives;

namespace Loja.Application.Cqrs;

public sealed class ValidacaoDeComando<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    IEnumerable<IValidator<TCommand>> validators) : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public async Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        var failures = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(command, cancellationToken);
            failures.AddRange(result.Errors);
        }

        return failures.Count > 0
            ? Result<TResponse>.Failure(ErroDeValidacao.From(failures))
            : await inner.HandleAsync(command, cancellationToken);
    }
}
