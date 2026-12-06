namespace SistemaFinanceiro.Models
{
    public class LimiteDespesas
    {
        public int IdLimite { get; set; }
        public decimal ValorMaximo { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public int IdUsuario { get; set; }

        public bool ValidarLimite()
        {
            if (ValorMaximo <= 0)
                return false;

            if (DataFim < DataInicio)
                return false;

            return true;
        }

        public bool VerificarLimite(decimal totalDespesas)
        {
            return totalDespesas <= ValorMaximo;
        }
    }
}