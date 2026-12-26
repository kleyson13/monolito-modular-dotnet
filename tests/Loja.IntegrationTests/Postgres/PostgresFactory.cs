using Loja.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Loja.IntegrationTests.Postgres;

public sealed class PostgresFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Variavel = "LOJA_TESTES_POSTGRES";

    private readonly string _banco = $"loja_{Guid.NewGuid():N}";

    public static string? ConnectionString => Environment.GetEnvironmentVariable(Variavel);

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (ConnectionString is not null)
        {
            await using var scope = Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<LojaDbContext>().Database.EnsureDeletedAsync();
        }

        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Loja", new NpgsqlConnectionStringBuilder(ConnectionString) { Database = _banco }.ConnectionString);
}
