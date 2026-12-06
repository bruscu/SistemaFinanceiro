using SistemaFinanceiro.Models;
using Xunit;

namespace SistemaFinanceiro.Tests
{
    public class SaldoBancarioTests
    {
        [Fact]
        public void DeveCalcularSaldoCorretamente()
        {
            var movimentacoes = new List<MovimentacaoFinanceira>
            {
                new() { Tipo = "Receita", Valor = 3000, DataPagamento = DateTime.Now },
                new() { Tipo = "Despesa", Valor = 1000, DataPagamento = DateTime.Now }
            };

            var saldo = new SaldoBancario();

            var resultado = saldo.CalcularSaldo(movimentacoes);

            Assert.Equal(2000, resultado);
        }

        [Fact]
        public void DeveCalcularTotalReceitas()
        {
            var movimentacoes = new List<MovimentacaoFinanceira>
            {
                new() { Tipo = "Receita", Valor = 3000, DataPagamento = DateTime.Now },
                new() { Tipo = "Receita", Valor = 500, DataPagamento = DateTime.Now }
            };

            var saldo = new SaldoBancario();

            var resultado = saldo.CalcularTotalReceitas(movimentacoes);

            Assert.Equal(3500, resultado);
        }

        [Fact]
        public void DeveCalcularTotalDespesas()
        {
            var movimentacoes = new List<MovimentacaoFinanceira>
            {
                new() { Tipo = "Despesa", Valor = 1000, DataPagamento = DateTime.Now },
                new() { Tipo = "Despesa", Valor = 500, DataPagamento = DateTime.Now }
            };

            var saldo = new SaldoBancario();

            var resultado = saldo.CalcularTotalDespesas(movimentacoes);

            Assert.Equal(1500, resultado);
        }
    }
}