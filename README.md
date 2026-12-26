# Testes de arquitetura em .NET

Uma loja pequena (catálogo e pedidos) em que as regras de arquitetura, de organização e de nomes são testes. Quem quebra uma regra vê o build falhar com o nome da classe:

```text
ArchitectureTests.ContextosDoDominio_ShouldNotDependOnEachOther [FAIL]
  Assert.Empty() Failure: Collection was not empty
  Collection: ["Pedido"]
```

As regras ficam em [`ArchitectureTests.cs`](tests/Loja.ArchitectureTests/ArchitectureTests.cs). Um teste desses passa à toa se o namespace estiver errado, então [`ViolacoesTests.cs`](tests/Loja.ArchitectureTests/ViolacoesTests.cs) roda as mesmas regras contra um [código errado de propósito](tests/Loja.ArchitectureTests/Violacoes) e confere quem foi pego.

## Documentação

- [Arquitetura](docs/arquitetura.md): camadas, contextos e pastas
- [Padrão de código](docs/padrao-de-codigo.md): nomes, domínio, casos de uso e testes
- [Decisões](docs/decisoes.md): o que foi escolhido e o que custou
- [Como contribuir](CONTRIBUTING.md)

## Rodar

Precisa do SDK do .NET 11.

```bash
dotnet test
dotnet run --project src/Loja.Api   # http://localhost:5080
```

Os testes de concorrência precisam de PostgreSQL e são pulados sem a variável `LOJA_TESTES_POSTGRES`. O CI roda todos.

```bash
docker compose up -d
LOJA_TESTES_POSTGRES="Host=localhost;Port=5436;Username=loja;Password=loja" dotnet test
```

Sem connection string, a API usa banco em memória. Com PostgreSQL:

```bash
docker compose up -d
export ConnectionStrings__Loja="Host=localhost;Port=5436;Database=loja;Username=loja;Password=loja"
dotnet run --project src/Loja.Api
```

## Limites

As regras leem o código compilado: dependência criada por reflexão não aparece. A loja não tem login, porque o assunto aqui é outro.

[MIT](LICENSE)
