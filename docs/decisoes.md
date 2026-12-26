# Decisões

## 1. Monólito modular

Um processo, um banco e contextos separados por pasta.

**Descartado:** microsserviços, que cobrariam rede e publicação separada sem necessidade; e um projeto por contexto, que multiplicaria por quatro os `.csproj` a cada contexto novo.

**Custo:** o compilador não protege a fronteira entre pastas. Quem protege é o teste.

## 2. Casos de uso sem mediador

O endpoint injeta o handler, e a validação entra como embrulho no registro.

**Descartado:** biblioteca de mediador, que acrescenta uma dependência e esconde quem trata o comando.

**Custo:** não há publicação de eventos.

## 3. Erro de negócio como retorno

Pedido já confirmado é resposta esperada, não falha do sistema.

**Descartado:** exceção de negócio, que não aparece na assinatura do método.

**Custo:** o `if (result.IsFailure)` se repete, e nada obriga quem chama a olhar o resultado.

## 4. Regra vira teste

Regra que só existe em documento depende de alguém lembrar dela na revisão.

**Descartado:** analisador do Roslyn, que avisaria no editor, mas custa mais para manter.

**Custo:** a falha só aparece ao rodar os testes.
