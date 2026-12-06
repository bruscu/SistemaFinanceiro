using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SistemaFinanceiro.Migrations;

/// <inheritdoc />
public partial class _20261206212559_AdicionarStatusFinanceiros : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "StatusFinanceiros",
            columns: new[] { "IdStatus", "Descricao", "Nome" },
            values: new object[,]
            {
                { 2, "Movimentação paga", "Pago" },
                { 3, "Movimentação vencida e não paga", "Atrasado" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "StatusFinanceiros",
            keyColumn: "IdStatus",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "StatusFinanceiros",
            keyColumn: "IdStatus",
            keyValue: 3);
    }
}
