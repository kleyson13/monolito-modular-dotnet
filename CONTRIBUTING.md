# Como contribuir

1. Branch curta saindo da `main`: `feat/cancelar-pedido`, `fix/total-do-pedido`.
2. Uma mudança por commit, com a mensagem em português.
3. No PR, explique o motivo. Mudança que contraria uma [decisão](docs/decisoes.md) altera a decisão junto.

Antes de abrir o PR:

```bash
dotnet build Loja.slnx
dotnet test Loja.slnx
dotnet format Loja.slnx --verify-no-changes
```

Migration nova:

```bash
dotnet tool restore
dotnet ef migrations add NomeDaMudanca --project src/Loja.Infrastructure --startup-project src/Loja.Api --output-dir Persistence/Migrations
dotnet format Loja.slnx
```
