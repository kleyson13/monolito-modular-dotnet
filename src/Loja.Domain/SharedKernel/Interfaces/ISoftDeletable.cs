namespace Loja.Domain.SharedKernel.Interfaces;

public interface ISoftDeletable
{
    bool IsExcluido { get; }

    DateTimeOffset? ExcluidoEm { get; }

    void Delete(DateTimeOffset now);
}
