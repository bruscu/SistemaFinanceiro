namespace SistemaFinanceiro.Models
{
    public class MovimentacaoFinanceira
    {
        public int IdMovimentacao { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public string Descricao { get; set; } = string.Empty;

        public DateTime DataVencimento { get; set; }

        public DateTime? DataPagamento { get; set; }

        public bool RequerAprovacao { get; set; }

        public int IdUsuario { get; set; }

        public int IdCategoria { get; set; }

        public int IdStatus { get; set; }

        public int? IdTipoPagamento { get; set; }

        public bool ValidarDados()
        {
            if (Valor <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(Descricao))
                return false;

            if (Tipo != "Receita" && Tipo != "Despesa")
                return false;

            return true;
        }
        public void AtualizarStatus(int novoStatus)
        {
            IdStatus = novoStatus;
        }
    }
}