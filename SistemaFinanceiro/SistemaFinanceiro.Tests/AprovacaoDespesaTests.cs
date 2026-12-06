using SistemaFinanceiro.Models;
using Xunit;

namespace SistemaFinanceiro.Tests
{
    public class AprovacaoDespesaTests
    {
        [Fact]
        public void DeveIniciarComoPendente()
        {
            var aprovacao = new AprovacaoDespesa();

            Assert.True(aprovacao.EstaPendente());
        }

        [Fact]
        public void DeveAprovarDespesa()
        {
            var aprovacao = new AprovacaoDespesa();

            aprovacao.Aprovar();

            Assert.Equal("Aprovada", aprovacao.Decisao);
            Assert.False(aprovacao.EstaPendente());
            Assert.NotNull(aprovacao.DataAprovacao);
        }

        [Fact]
        public void DeveRejeitarDespesa()
        {
            var aprovacao = new AprovacaoDespesa();

            aprovacao.Rejeitar("Despesa fora do orçamento.");

            Assert.Equal("Rejeitada", aprovacao.Decisao);
            Assert.Equal("Despesa fora do orçamento.", aprovacao.Justificativa);
            Assert.False(aprovacao.EstaPendente());
            Assert.NotNull(aprovacao.DataAprovacao);
        }
    }
}