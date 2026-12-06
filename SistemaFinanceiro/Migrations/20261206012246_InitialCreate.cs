using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFinanceiro.Migrations;

/// <inheritdoc />
public partial class _20261206012246_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AprovacoesDespesas",
            columns: table => new
            {
                IdAprovacao = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                IdMovimentacao = table.Column<int>(type: "INTEGER", nullable: false),
                IdUsuario = table.Column<int>(type: "INTEGER", nullable: false),
                DataAprovacao = table.Column<DateTime>(type: "TEXT", nullable: true),
                Decisao = table.Column<string>(type: "TEXT", nullable: false),
                Justificativa = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AprovacoesDespesas", x => x.IdAprovacao);
            });

        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                IdCategoria = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Descricao = table.Column<string>(type: "TEXT", nullable: false),
                Tipo = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categorias", x => x.IdCategoria);
            });

        migrationBuilder.CreateTable(
            name: "LimitesDespesas",
            columns: table => new
            {
                IdLimite = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ValorMaximo = table.Column<decimal>(type: "TEXT", nullable: false),
                DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                IdUsuario = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LimitesDespesas", x => x.IdLimite);
            });

        migrationBuilder.CreateTable(
            name: "MovimentacoesFinanceiras",
            columns: table => new
            {
                IdMovimentacao = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Tipo = table.Column<string>(type: "TEXT", nullable: false),
                Valor = table.Column<decimal>(type: "TEXT", nullable: false),
                Descricao = table.Column<string>(type: "TEXT", nullable: false),
                DataVencimento = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataPagamento = table.Column<DateTime>(type: "TEXT", nullable: true),
                RequerAprovacao = table.Column<bool>(type: "INTEGER", nullable: false),
                IdUsuario = table.Column<int>(type: "INTEGER", nullable: false),
                IdCategoria = table.Column<int>(type: "INTEGER", nullable: false),
                IdStatus = table.Column<int>(type: "INTEGER", nullable: false),
                IdTipoPagamento = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovimentacoesFinanceiras", x => x.IdMovimentacao);
            });

        migrationBuilder.CreateTable(
            name: "Orcamentos",
            columns: table => new
            {
                IdOrcamento = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Descricao = table.Column<string>(type: "TEXT", nullable: false),
                ValorPrevisto = table.Column<decimal>(type: "TEXT", nullable: false),
                DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                IdCategoria = table.Column<int>(type: "INTEGER", nullable: false),
                IdUsuario = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orcamentos", x => x.IdOrcamento);
            });

        migrationBuilder.CreateTable(
            name: "Relatorios",
            columns: table => new
            {
                IdRelatorio = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TipoPeriodo = table.Column<string>(type: "TEXT", nullable: false),
                DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataGeracao = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Relatorios", x => x.IdRelatorio);
            });

        migrationBuilder.CreateTable(
            name: "SaldosBancarios",
            columns: table => new
            {
                IdSaldo = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ValorAtual = table.Column<decimal>(type: "TEXT", nullable: false),
                DataAtualizacao = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SaldosBancarios", x => x.IdSaldo);
            });

        migrationBuilder.CreateTable(
            name: "StatusFinanceiros",
            columns: table => new
            {
                IdStatus = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Descricao = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StatusFinanceiros", x => x.IdStatus);
            });

        migrationBuilder.CreateTable(
            name: "TiposPagamento",
            columns: table => new
            {
                IdTipoPagamento = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Descricao = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TiposPagamento", x => x.IdTipoPagamento);
            });

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                IdUsuario = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: false),
                Perfil = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AprovacoesDespesas");

        migrationBuilder.DropTable(
            name: "Categorias");

        migrationBuilder.DropTable(
            name: "LimitesDespesas");

        migrationBuilder.DropTable(
            name: "MovimentacoesFinanceiras");

        migrationBuilder.DropTable(
            name: "Orcamentos");

        migrationBuilder.DropTable(
            name: "Relatorios");

        migrationBuilder.DropTable(
            name: "SaldosBancarios");

        migrationBuilder.DropTable(
            name: "StatusFinanceiros");

        migrationBuilder.DropTable(
            name: "TiposPagamento");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
