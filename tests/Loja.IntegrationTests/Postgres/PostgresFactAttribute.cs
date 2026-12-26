namespace Loja.IntegrationTests.Postgres;

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (PostgresFactory.ConnectionString is null)
        {
            Skip = $"Defina {PostgresFactory.Variavel} para rodar com PostgreSQL.";
        }
    }
}
