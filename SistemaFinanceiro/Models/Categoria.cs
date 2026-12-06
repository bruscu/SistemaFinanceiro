namespace SistemaFinanceiro.Models
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;

        public bool ValidarCategoria(string tipoMovimentacao)
        {
            if (string.IsNullOrWhiteSpace(Nome))
                return false;

            if (Tipo != "Receita"
                && Tipo != "Despesa"
                && Tipo != "Ambas")
                return false;

            if (tipoMovimentacao != "Receita"
                && tipoMovimentacao != "Despesa")
                return false;

            return Tipo == "Ambas" || Tipo == tipoMovimentacao;
        }
    }
}