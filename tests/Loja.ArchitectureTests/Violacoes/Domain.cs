using Microsoft.EntityFrameworkCore;

namespace Violacoes.Domain.Catalogo.Entities
{
    public sealed class Produto
    {
        public decimal Preco { get; set; }

        public bool Ativo => Preco > 0;

        public List<string> Etiquetas { get; } = [];
    }
}

namespace Violacoes.Domain.Pedidos.Entities
{
    public sealed class PedidoComProduto
    {
        public decimal Sum(Catalogo.Entities.Produto produto) => produto.Preco;
    }

    public sealed class PedidoComBanco
    {
        public int Save(DbContext db) => db.SaveChanges();
    }

    public sealed class PedidoComCasoDeUso
    {
        public Application.Pedidos.ConfirmarPedido.ConfirmarPedidoCommandHandler? Handler { get; private set; }
    }
}
