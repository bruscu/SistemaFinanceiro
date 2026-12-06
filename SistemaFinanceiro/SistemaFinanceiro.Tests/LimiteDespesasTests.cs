using SistemaFinanceiro.Models;
using Xunit;

namespace SistemaFinanceiro.Tests
{
    public class LimiteDespesasTests
    {
        [Fact]
        public void DeveValidarLimite()
        {
            var limite = new LimiteDespesas
            {
                ValorMaximo = 1000,
                DataInicio = new DateTime(2026, 1, 1),
                DataFim = new DateTime(2026, 1, 31)
            };

            Assert.True(limite.ValidarLimite());
        }

        [Fact]
        public void DeveIdentificarLimiteDentroDoValor()
        {
            var limite = new LimiteDespesas
            {
                ValorMaximo = 1000
            };

            Assert.True(limite.VerificarLimite(500));
        }

        [Fact]
        public void DeveIdentificarLimiteUltrapassado()
        {
            var limite = new LimiteDespesas
            {
                ValorMaximo = 1000
            };

            Assert.False(limite.VerificarLimite(1200));
        }
    }
}