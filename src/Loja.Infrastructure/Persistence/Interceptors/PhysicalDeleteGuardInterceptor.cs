using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Loja.Infrastructure.Persistence.Interceptors;

internal sealed class PhysicalDeleteGuardInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ThrowIfDeleting(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDeleting(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void ThrowIfDeleting(DbContext? context)
    {
        var apagada = context?.ChangeTracker.Entries().FirstOrDefault(entry => entry.State == EntityState.Deleted);
        if (apagada is not null)
        {
            throw new InvalidOperationException($"{apagada.Metadata.ClrType.Name} não pode ser apagado fisicamente. Use a exclusão lógica.");
        }
    }
}
