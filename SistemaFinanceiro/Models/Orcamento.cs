using System.Collections.Generic;
using System.Linq;

namespace SistemaFinanceiro.Models
{
    public class Orcamento
    {
        public int IdOrcamento { get; set; }
        public string Descricao { get; set; } = string.Empty;

        public decimal ValorPrevisto { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public int IdCategoria { get; set; }
        public int IdUsuario { get; set; }

        public bool ValidarOrcamento()
        {
            if (ValorPrevisto <= 0)
                return false;

            if (DataFim < DataInicio)
                return false;

            return true;
        }

        public decimal CalcularValorUtilizado(
            List<MovimentacaoFinanceira> movimentacoes)
        {
            return movimentacoes
                .Where(m => m.Tipo == "Despesa"
                    && m.IdCategoria == IdCategoria
                    && m.DataVencimento >= DataInicio
                    && m.DataVencimento <= DataFim)
                .Sum(m => m.Valor);
        }

        public decimal CalcularValorDisponivel(
            List<MovimentacaoFinanceira> movimentacoes)
        {
            return ValorPrevisto - CalcularValorUtilizado(movimentacoes);
        }
    }
}