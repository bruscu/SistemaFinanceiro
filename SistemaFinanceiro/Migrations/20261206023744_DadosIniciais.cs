using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFinanceiro.Migrations;

/// <inheritdoc />
public partial class _20261206023744_DadosIniciais : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "StatusFinanceiros",
            columns: new[] { "IdStatus", "Descricao", "Nome" },
            values: new object[] { 1, "Movimentação pendente", "Pendente" });

        migrationBuilder.InsertData(
            table: "Usuarios",
            columns: new[] { "IdUsuario", "Email", "Nome", "Perfil" },
            values: new object[] { 1, "usuario@local.com", "Usuário padrão", "Administrador" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "StatusFinanceiros",
            keyColumn: "IdStatus",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Usuarios",
            keyColumn: "IdUsuario",
            keyValue: 1);
    }
}
