# Padrão de código

## Nomes

Substantivo do domínio em português; verbo, prefixo e peça técnica em inglês.

| Elemento | Certo | Errado |
| :--- | :--- | :--- |
| Entidade, enum, propriedade | `ItemDoPedido`, `PrecoUnitario` | `OrderItem` |
| Método | `Create`, `AddItem`, `FindAsync` | `Adicionar` |
| Booleano | `IsConfirmado` | `Confirmado` |
| Caso de uso | `CriarPedidoCommand`, `CriarPedidoCommandHandler`, `CriarPedidoValidator` | `PedidoService` |
| Erro | `PedidosErrors.JaConfirmado`, código `Pedido.JaConfirmado` | `PedidoException` |
| Tabela e coluna | `item_do_pedido`, no singular | `ItensPedido` |
| JSON | `produtoId` | `produto_id` |
| Teste | `Confirm_WhenAlreadyConfirmed_ShouldFail` | `TestaConfirmacao` |

O nome do caso de uso é a exceção: o verbo fica em português, porque é o nome da ação para o cliente.

Texto que a pessoa lê é sempre em português do Brasil.

## Domínio

1. Entidade nasce por fábrica e muda por método de negócio. Sem construtor ou `set` públicos.
2. Coleção sai como `IReadOnlyCollection<T>`.
3. A data chega por parâmetro (`now`). O domínio não lê o relógio.

## Casos de uso

1. Comando, handler e validador na mesma pasta. O handler é `internal sealed`.
2. O validador confere a entrada. A regra fica na entidade, que precisa estar certa sem ele.
3. Regra de negócio devolve `Result`. Exceção é para o inesperado.
4. Handler não se registra à mão: `AddApplication` encontra todos.

## C#

1. Método assíncrono termina em `Async`, recebe `CancellationToken` e repassa.
2. Leitura usa `AsNoTracking()`.
3. Sem comentários: o motivo vai no PR.
4. Aviso é erro, e o `.editorconfig` manda na formatação.

## Regra nova

1. Escreva a busca em `tests/Loja.ArchitectureTests/Regras`: ela devolve quem está fora.
2. Inclua o caso errado em `Violacoes` e confira em `ViolacoesTests`.
3. Só então aplique à loja, em `ArchitectureTests`.
