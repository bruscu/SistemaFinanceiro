using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SistemaFinanceiro.Migrations;

/// <inheritdoc />
public partial class _20261206211756_AdicionarTiposPagamento : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "TiposPagamento",
            columns: new[] { "IdTipoPagamento", "Descricao", "Nome" },
            values: new object[,]
            {
                { 1, "Pagamento em dinheiro", "Dinheiro" },
                { 2, "Pagamento via Pix", "Pix" },
                { 3, "Pagamento com cartão de crédito", "Cartão de crédito" },
                { 4, "Pagamento com cartão de débito", "Cartão de débito" },
                { 5, "Pagamento por transferência bancária", "Transferência" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "TiposPagamento",
            keyColumn: "IdTipoPagamento",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "TiposPagamento",
            keyColumn: "IdTipoPagamento",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "TiposPagamento",
            keyColumn: "IdTipoPagamento",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "TiposPagamento",
            keyColumn: "IdTipoPagamento",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "TiposPagamento",
            keyColumn: "IdTipoPagamento",
            keyValue: 5);
    }
}
