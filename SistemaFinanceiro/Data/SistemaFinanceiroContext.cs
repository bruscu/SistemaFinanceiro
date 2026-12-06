using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Data
{
    public class SistemaFinanceiroContext : DbContext
    {
        public SistemaFinanceiroContext(DbContextOptions<SistemaFinanceiroContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<MovimentacaoFinanceira> MovimentacoesFinanceiras { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<StatusFinanceiro> StatusFinanceiros { get; set; }

        public DbSet<TipoPagamento> TiposPagamento { get; set; }

        public DbSet<SaldoBancario> SaldosBancarios { get; set; }

        public DbSet<Relatorio> Relatorios { get; set; }

        public DbSet<Orcamento> Orcamentos { get; set; }

        public DbSet<LimiteDespesas> LimitesDespesas { get; set; }

        public DbSet<AprovacaoDespesa> AprovacoesDespesas { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().HasKey(u => u.IdUsuario);
            modelBuilder.Entity<MovimentacaoFinanceira>().HasKey(m => m.IdMovimentacao);
            modelBuilder.Entity<Categoria>().HasKey(c => c.IdCategoria);
            modelBuilder.Entity<StatusFinanceiro>().HasKey(s => s.IdStatus);
            modelBuilder.Entity<TipoPagamento>().HasKey(t => t.IdTipoPagamento);
            modelBuilder.Entity<SaldoBancario>().HasKey(s => s.IdSaldo);
            modelBuilder.Entity<Relatorio>().HasKey(r => r.IdRelatorio);
            modelBuilder.Entity<Orcamento>().HasKey(o => o.IdOrcamento);
            modelBuilder.Entity<LimiteDespesas>().HasKey(l => l.IdLimite);
            modelBuilder.Entity<AprovacaoDespesa>().HasKey(a => a.IdAprovacao);

            modelBuilder.Entity<MovimentacaoFinanceira>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(m => m.IdUsuario);

            modelBuilder.Entity<MovimentacaoFinanceira>()
                .HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(m => m.IdCategoria);

            modelBuilder.Entity<MovimentacaoFinanceira>()
                .HasOne<StatusFinanceiro>()
                .WithMany()
                .HasForeignKey(m => m.IdStatus);

            modelBuilder.Entity<MovimentacaoFinanceira>()
                .HasOne<TipoPagamento>()
                .WithMany()
                .HasForeignKey(m => m.IdTipoPagamento);

            modelBuilder.Entity<Orcamento>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(o => o.IdUsuario);

            modelBuilder.Entity<Orcamento>()
                .HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(o => o.IdCategoria);

            modelBuilder.Entity<LimiteDespesas>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(l => l.IdUsuario);

            modelBuilder.Entity<AprovacaoDespesa>()
                .HasOne<MovimentacaoFinanceira>()
                .WithOne()
                .HasForeignKey<AprovacaoDespesa>(a => a.IdMovimentacao);

            modelBuilder.Entity<AprovacaoDespesa>()
                .HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(a => a.IdUsuario);

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    IdUsuario = 1,
                    Nome = "Usuário padrão",
                    Email = "usuario@local.com",
                    Perfil = "Administrador"
                }
            );

            modelBuilder.Entity<StatusFinanceiro>().HasData(
                new StatusFinanceiro
                {
                    IdStatus = 1,
                    Nome = "Pendente",
                    Descricao = "Movimentação pendente"
                },
                new StatusFinanceiro
                {
                    IdStatus = 2,
                    Nome = "Pago",
                    Descricao = "Movimentação paga"
                },
                new StatusFinanceiro
                {
                    IdStatus = 3,
                    Nome = "Atrasado",
                    Descricao = "Movimentação vencida e não paga"
                }
            );

            modelBuilder.Entity<TipoPagamento>().HasData(
                new TipoPagamento
                {
                    IdTipoPagamento = 1,
                    Nome = "Dinheiro",
                    Descricao = "Pagamento em dinheiro"
                },
                new TipoPagamento
                {
                    IdTipoPagamento = 2,
                    Nome = "Pix",
                    Descricao = "Pagamento via Pix"
                },
                new TipoPagamento
                {
                    IdTipoPagamento = 3,
                    Nome = "Cartão de crédito",
                    Descricao = "Pagamento com cartão de crédito"
                },
                new TipoPagamento
                {
                    IdTipoPagamento = 4,
                    Nome = "Cartão de débito",
                    Descricao = "Pagamento com cartão de débito"
                },
                new TipoPagamento
                {
                    IdTipoPagamento = 5,
                    Nome = "Transferência",
                    Descricao = "Pagamento por transferência bancária"
                }
            );
        }
    }
}
