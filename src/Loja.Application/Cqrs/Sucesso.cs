namespace Loja.Application.Cqrs;

public sealed record Sucesso
{
    private Sucesso()
    {
    }

    public static Sucesso Value { get; } = new();
}
