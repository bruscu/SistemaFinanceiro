namespace SistemaFinanceiro.Models
{
    public class TipoPagamento
    {
        public int IdTipoPagamento { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;
    }
}