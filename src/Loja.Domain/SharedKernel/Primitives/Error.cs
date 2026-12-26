namespace Loja.Domain.SharedKernel.Primitives;

public enum ErrorType
{
    Validacao = 0,
    NaoEncontrado = 1,
    Conflito = 2
}

public sealed record Error(string Code, string Message, ErrorType Type = ErrorType.Validacao)
{
    public static Error NaoEncontrado(string code, string message) => new(code, message, ErrorType.NaoEncontrado);

    public static Error Conflito(string code, string message) => new(code, message, ErrorType.Conflito);
}
