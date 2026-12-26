using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loja.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261226203041_CriaLoja : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "pedido",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                confirmado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_pedido", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "produto",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                preco = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                criado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_excluido = table.Column<bool>(type: "boolean", nullable: false),
                excluido_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                nome_normalizado = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true, computedColumnSql: "lower(nome)", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_produto", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "item_do_pedido",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                preco_unitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                quantidade = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_item_do_pedido", x => x.id);
                table.ForeignKey(
                    name: "fk_item_do_pedido_pedidos_pedido_id",
                    column: x => x.pedido_id,
                    principalTable: "pedido",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_item_do_pedido_produto_produto_id",
                    column: x => x.produto_id,
                    principalTable: "produto",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_item_do_pedido_pedido_id",
            table: "item_do_pedido",
            column: "pedido_id");

        migrationBuilder.CreateIndex(
            name: "ix_item_do_pedido_produto_id",
            table: "item_do_pedido",
            column: "produto_id");

        migrationBuilder.CreateIndex(
            name: "ix_produto_nome_normalizado",
            table: "produto",
            column: "nome_normalizado",
            unique: true,
            filter: "not is_excluido");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "item_do_pedido");

        migrationBuilder.DropTable(
            name: "pedido");

        migrationBuilder.DropTable(
            name: "produto");
    }
}
