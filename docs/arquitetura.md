# Arquitetura

Monólito modular com Clean Architecture e DDD.

`Loja.Domain` → `Loja.Application` → `Loja.Infrastructure` → `Loja.Api`

1. **Domínio puro.** Nada de EF Core, ASP.NET, FluentValidation ou `Microsoft.Extensions`.
2. **Aplicação sem banco.** Conhece contratos, nunca o EF Core.
3. **Endpoint não toca no banco.** Só o `Program.cs` conhece a infraestrutura, porque é ele que monta o sistema.

## Contextos

`Catalogo` e `Pedidos` são pastas dentro de cada camada. O que é comum fica no `SharedKernel`.

1. No domínio, um contexto não referencia o outro: `ItemDoPedido` guarda o `ProdutoId`, não o `Produto`.
2. Na aplicação, um contexto só alcança o outro pela pasta `Contracts`. Pedidos lê o preço por `ICatalogoDeProdutos`.
3. Na infraestrutura, cada contexto se registra pelo próprio `<Contexto>Module`.
4. A chave estrangeira entre `item_do_pedido` e `produto` existe. A independência é do código, não dos dados.

## Pastas

```text
Loja.Domain/<Contexto>/          Entities, Enums, Repositories, <Contexto>Errors
Loja.Application/<Contexto>/     uma pasta por caso de uso, Contracts, Queries
Loja.Infrastructure/<Contexto>/  Persistence, Repositories, Queries, <Contexto>Module
Loja.Api/Endpoints/<Contexto>/   um arquivo por recurso
```

## Escrita e leitura

**Escrita:** o endpoint chama `ICommandHandler<TCommand, TResponse>`. `ValidacaoDeComando` embrulha o handler e barra entrada malformada. O handler coordena, a entidade decide e o erro volta como `Result`.

**Leitura:** o endpoint usa um contrato de `Queries`, que projeta direto no DTO.

## Persistência

1. Um `DbContext` só, que também é o `IUnitOfWork`.
2. Estrutura só muda por migration.
3. Nada é apagado fisicamente: `PhysicalDeleteGuardInterceptor` recusa. Exclusão é `Delete(now)`.
4. Corrida se resolve no banco. O nome do produto tem índice único e o status do pedido é token de concorrência; `TrySaveChangesAsync` transforma o conflito em 409.
