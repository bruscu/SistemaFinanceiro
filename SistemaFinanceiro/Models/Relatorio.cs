namespace SistemaFinanceiro.Models
{
    public class Relatorio
    {
        public int IdRelatorio { get; set; }

        public string TipoPeriodo { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; }

        public DateTime DataFim { get; set; }

        public DateTime DataGeracao { get; set; }
    }
}