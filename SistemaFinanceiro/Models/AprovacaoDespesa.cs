using System.ComponentModel.DataAnnotations;

namespace SistemaFinanceiro.Models
{
    public class AprovacaoDespesa
    {
        public int IdAprovacao { get; set; }
        public int IdMovimentacao { get; set; }
        public int IdUsuario { get; set; }
        public DateTime? DataAprovacao { get; set; }
        public string Decisao { get; set; } = "Pendente";
        public string Justificativa { get; set; } = string.Empty;

        public void Aprovar()
        {
            if (!EstaPendente())
                return;

            Decisao = "Aprovada";
            DataAprovacao = DateTime.Now;
        }

        public void Rejeitar(string justificativa)
        {
            if (!EstaPendente())
                return;

            Decisao = "Rejeitada";
            Justificativa = justificativa;
            DataAprovacao = DateTime.Now;
        }

        public bool EstaPendente()
        {
            return Decisao == "Pendente";
        }
    }
}