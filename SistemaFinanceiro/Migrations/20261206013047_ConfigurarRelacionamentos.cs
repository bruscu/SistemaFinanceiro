using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFinanceiro.Migrations;

/// <inheritdoc />
public partial class _20261206013047_ConfigurarRelacionamentos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Orcamentos_IdCategoria",
            table: "Orcamentos",
            column: "IdCategoria");

        migrationBuilder.CreateIndex(
            name: "IX_Orcamentos_IdUsuario",
            table: "Orcamentos",
            column: "IdUsuario");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentacoesFinanceiras_IdCategoria",
            table: "MovimentacoesFinanceiras",
            column: "IdCategoria");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentacoesFinanceiras_IdStatus",
            table: "MovimentacoesFinanceiras",
            column: "IdStatus");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentacoesFinanceiras_IdTipoPagamento",
            table: "MovimentacoesFinanceiras",
            column: "IdTipoPagamento");

        migrationBuilder.CreateIndex(
            name: "IX_MovimentacoesFinanceiras_IdUsuario",
            table: "MovimentacoesFinanceiras",
            column: "IdUsuario");

        migrationBuilder.CreateIndex(
            name: "IX_LimitesDespesas_IdUsuario",
            table: "LimitesDespesas",
            column: "IdUsuario");

        migrationBuilder.CreateIndex(
            name: "IX_AprovacoesDespesas_IdMovimentacao",
            table: "AprovacoesDespesas",
            column: "IdMovimentacao",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AprovacoesDespesas_IdUsuario",
            table: "AprovacoesDespesas",
            column: "IdUsuario");

        migrationBuilder.AddForeignKey(
            name: "FK_AprovacoesDespesas_MovimentacoesFinanceiras_IdMovimentacao",
            table: "AprovacoesDespesas",
            column: "IdMovimentacao",
            principalTable: "MovimentacoesFinanceiras",
            principalColumn: "IdMovimentacao",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_AprovacoesDespesas_Usuarios_IdUsuario",
            table: "AprovacoesDespesas",
            column: "IdUsuario",
            principalTable: "Usuarios",
            principalColumn: "IdUsuario",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_LimitesDespesas_Usuarios_IdUsuario",
            table: "LimitesDespesas",
            column: "IdUsuario",
            principalTable: "Usuarios",
            principalColumn: "IdUsuario",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentacoesFinanceiras_Categorias_IdCategoria",
            table: "MovimentacoesFinanceiras",
            column: "IdCategoria",
            principalTable: "Categorias",
            principalColumn: "IdCategoria",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentacoesFinanceiras_StatusFinanceiros_IdStatus",
            table: "MovimentacoesFinanceiras",
            column: "IdStatus",
            principalTable: "StatusFinanceiros",
            principalColumn: "IdStatus",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentacoesFinanceiras_TiposPagamento_IdTipoPagamento",
            table: "MovimentacoesFinanceiras",
            column: "IdTipoPagamento",
            principalTable: "TiposPagamento",
            principalColumn: "IdTipoPagamento");

        migrationBuilder.AddForeignKey(
            name: "FK_MovimentacoesFinanceiras_Usuarios_IdUsuario",
            table: "MovimentacoesFinanceiras",
            column: "IdUsuario",
            principalTable: "Usuarios",
            principalColumn: "IdUsuario",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Orcamentos_Categorias_IdCategoria",
            table: "Orcamentos",
            column: "IdCategoria",
            principalTable: "Categorias",
            principalColumn: "IdCategoria",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Orcamentos_Usuarios_IdUsuario",
            table: "Orcamentos",
            column: "IdUsuario",
            principalTable: "Usuarios",
            principalColumn: "IdUsuario",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AprovacoesDespesas_MovimentacoesFinanceiras_IdMovimentacao",
            table: "AprovacoesDespesas");

        migrationBuilder.DropForeignKey(
            name: "FK_AprovacoesDespesas_Usuarios_IdUsuario",
            table: "AprovacoesDespesas");

        migrationBuilder.DropForeignKey(
            name: "FK_LimitesDespesas_Usuarios_IdUsuario",
            table: "LimitesDespesas");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentacoesFinanceiras_Categorias_IdCategoria",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentacoesFinanceiras_StatusFinanceiros_IdStatus",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentacoesFinanceiras_TiposPagamento_IdTipoPagamento",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropForeignKey(
            name: "FK_MovimentacoesFinanceiras_Usuarios_IdUsuario",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropForeignKey(
            name: "FK_Orcamentos_Categorias_IdCategoria",
            table: "Orcamentos");

        migrationBuilder.DropForeignKey(
            name: "FK_Orcamentos_Usuarios_IdUsuario",
            table: "Orcamentos");

        migrationBuilder.DropIndex(
            name: "IX_Orcamentos_IdCategoria",
            table: "Orcamentos");

        migrationBuilder.DropIndex(
            name: "IX_Orcamentos_IdUsuario",
            table: "Orcamentos");

        migrationBuilder.DropIndex(
            name: "IX_MovimentacoesFinanceiras_IdCategoria",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropIndex(
            name: "IX_MovimentacoesFinanceiras_IdStatus",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropIndex(
            name: "IX_MovimentacoesFinanceiras_IdTipoPagamento",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropIndex(
            name: "IX_MovimentacoesFinanceiras_IdUsuario",
            table: "MovimentacoesFinanceiras");

        migrationBuilder.DropIndex(
            name: "IX_LimitesDespesas_IdUsuario",
            table: "LimitesDespesas");

        migrationBuilder.DropIndex(
            name: "IX_AprovacoesDespesas_IdMovimentacao",
            table: "AprovacoesDespesas");

        migrationBuilder.DropIndex(
            name: "IX_AprovacoesDespesas_IdUsuario",
            table: "AprovacoesDespesas");
    }
}
