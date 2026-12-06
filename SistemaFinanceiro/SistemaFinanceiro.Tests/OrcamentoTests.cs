using SistemaFinanceiro.Models;
using Xunit;

namespace SistemaFinanceiro.Tests
{
    public class OrcamentoTests
    {
        [Fact]
        public void DeveValidarOrcamento()
        {
            var orcamento = new Orcamento
            {
                ValorPrevisto = 1000,
                DataInicio = new DateTime(2026, 1, 1),
                DataFim = new DateTime(2026, 1, 31)
            };

            Assert.True(orcamento.ValidarOrcamento());
        }

        [Fact]
        public void DeveCalcularValorUtilizado()
        {
            var orcamento = new Orcamento
            {
                ValorPrevisto = 1000,
                DataInicio = new DateTime(2026, 1, 1),
                DataFim = new DateTime(2026, 1, 31),
                IdCategoria = 1
            };

            var movimentacoes = new List<MovimentacaoFinanceira>
            {
                new()
                {
                    Tipo = "Despesa",
                    Valor = 200,
                    IdCategoria = 1,
                    DataVencimento = new DateTime(2026, 1, 10)
                },
                new()
                {
                    Tipo = "Despesa",
                    Valor = 100,
                    IdCategoria = 1,
                    DataVencimento = new DateTime(2026, 1, 20)
                }
            };

            var resultado = orcamento.CalcularValorUtilizado(movimentacoes);

            Assert.Equal(300, resultado);
        }

        [Fact]
        public void DeveCalcularValorDisponivel()
        {
            var orcamento = new Orcamento
            {
                ValorPrevisto = 1000,
                DataInicio = new DateTime(2026, 1, 1),
                DataFim = new DateTime(2026, 1, 31),
                IdCategoria = 1
            };

            var movimentacoes = new List<MovimentacaoFinanceira>
            {
                new()
                {
                    Tipo = "Despesa",
                    Valor = 300,
                    IdCategoria = 1,
                    DataVencimento = new DateTime(2026, 1, 10)
                }
            };

            var resultado = orcamento.CalcularValorDisponivel(movimentacoes);

            Assert.Equal(700, resultado);
        }
    }
}