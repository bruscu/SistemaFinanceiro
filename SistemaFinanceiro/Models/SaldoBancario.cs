using System.Collections.Generic;
using System.Linq;

namespace SistemaFinanceiro.Models
{
    public class SaldoBancario
    {
        public int IdSaldo { get; set; }
        public decimal ValorAtual { get; set; }
        public DateTime DataAtualizacao { get; set; }

        public decimal CalcularSaldo(
            List<MovimentacaoFinanceira> movimentacoes)
        {
            decimal receitas = CalcularTotalReceitas(movimentacoes);
            decimal despesas = CalcularTotalDespesas(movimentacoes);

            ValorAtual = receitas - despesas;
            DataAtualizacao = DateTime.Now;

            return ValorAtual;
        }

        public decimal CalcularTotalReceitas(
            List<MovimentacaoFinanceira> movimentacoes)
        {
            return movimentacoes
                .Where(m => m.Tipo == "Receita"
                    && m.DataPagamento.HasValue)
                .Sum(m => m.Valor);
        }

        public decimal CalcularTotalDespesas(
            List<MovimentacaoFinanceira> movimentacoes)
        {
            return movimentacoes
                .Where(m => m.Tipo == "Despesa"
                    && m.DataPagamento.HasValue)
                .Sum(m => m.Valor);
        }
    }
}