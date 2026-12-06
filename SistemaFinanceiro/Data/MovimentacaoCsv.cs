using System.Globalization;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Data
{
    public class MovimentacaoCsv
    {
        private readonly string caminhoArquivo =
            Path.Combine("Dados", "movimentacoes.csv");

        public void Salvar(MovimentacaoFinanceira movimentacao)
        {
            Directory.CreateDirectory("Dados");

            bool arquivoExiste = File.Exists(caminhoArquivo);

            using (StreamWriter writer = new StreamWriter(
                caminhoArquivo, true))
            {
                if (!arquivoExiste)
                {
                    writer.WriteLine(
                        "Id;Tipo;Valor;Descricao;DataVencimento;" +
                        "DataPagamento;RequerAprovacao;IdUsuario;" +
                        "IdCategoria;IdStatus;IdTipoPagamento");
                }

                writer.WriteLine(
                    $"{movimentacao.IdMovimentacao};" +
                    $"{movimentacao.Tipo};" +
                    $"{movimentacao.Valor.ToString(CultureInfo.InvariantCulture)};" +
                    $"{movimentacao.Descricao};" +
                    $"{movimentacao.DataVencimento.ToString("O", CultureInfo.InvariantCulture)};" +
                    $"{movimentacao.DataPagamento?.ToString("O", CultureInfo.InvariantCulture) ?? ""};" +
                    $"{movimentacao.RequerAprovacao};" +
                    $"{movimentacao.IdUsuario};" +
                    $"{movimentacao.IdCategoria};" +
                    $"{movimentacao.IdStatus};" +
                    $"{movimentacao.IdTipoPagamento?.ToString() ?? ""}");
            }
        }

        public List<MovimentacaoFinanceira> LerTodas()
        {
            List<MovimentacaoFinanceira> movimentacoes = new();

            if (!File.Exists(caminhoArquivo))
                return movimentacoes;

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            foreach (string linha in linhas.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                string[] dados = linha.Split(';');

                MovimentacaoFinanceira movimentacao =
                    new MovimentacaoFinanceira
                    {
                        IdMovimentacao = int.Parse(dados[0]),
                        Tipo = dados[1],
                        Valor = decimal.Parse(
                            dados[2],
                            CultureInfo.InvariantCulture),
                        Descricao = dados[3],

                        DataVencimento = DateTime.ParseExact(
                            dados[4],
                            "O",
                            CultureInfo.InvariantCulture),

                        DataPagamento = string.IsNullOrWhiteSpace(dados[5])
                            ? null
                            : DateTime.ParseExact(
                                dados[5],
                                "O",
                                CultureInfo.InvariantCulture),

                        RequerAprovacao = bool.Parse(dados[6]),
                        IdUsuario = int.Parse(dados[7]),
                        IdCategoria = int.Parse(dados[8]),
                        IdStatus = int.Parse(dados[9]),

                        IdTipoPagamento =
                            dados.Length > 10 &&
                            !string.IsNullOrWhiteSpace(dados[10])
                                ? int.Parse(dados[10])
                                : null
                    };

                movimentacoes.Add(movimentacao);
            }

            return movimentacoes;
        }
    }
}