using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        public decimal SaldoAtual { get; set; }

        public decimal TotalReceitas { get; set; }

        public decimal TotalDespesas { get; set; }

        public async Task OnGetAsync()
        {
            var movimentacoes = await _context.MovimentacoesFinanceiras
                .ToListAsync();

            var saldo = new SaldoBancario();

            SaldoAtual = saldo.CalcularSaldo(movimentacoes);
            TotalReceitas = saldo.CalcularTotalReceitas(movimentacoes);
            TotalDespesas = saldo.CalcularTotalDespesas(movimentacoes);
        }
    }
}