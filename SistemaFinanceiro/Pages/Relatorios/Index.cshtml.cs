using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages.Relatorios
{
    public class IndexModel : PageModel
    {
        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DateTime DataInicio { get; set; } = DateTime.Today.AddDays(-30);

        [BindProperty]
        public DateTime DataFim { get; set; } = DateTime.Today;

        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal Saldo { get; set; }

        public bool RelatorioGerado { get; set; }

        public async Task OnGetAsync()
        {
            await GerarRelatorio();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (DataInicio > DataFim)
            {
                ModelState.AddModelError(string.Empty,
                    "A data inicial não pode ser posterior à data final.");

                return Page();
            }

            await GerarRelatorio();

            return Page();
        }

        private async Task GerarRelatorio()
        {
            var movimentacoes = await _context.MovimentacoesFinanceiras
                .Where(m => m.DataPagamento.HasValue
                    && m.DataPagamento.Value.Date >= DataInicio.Date
                    && m.DataPagamento.Value.Date <= DataFim.Date)
                .ToListAsync();

            TotalReceitas = movimentacoes
                .Where(m => m.Tipo == "Receita")
                .Sum(m => m.Valor);

            TotalDespesas = movimentacoes
                .Where(m => m.Tipo == "Despesa")
                .Sum(m => m.Valor);

            Saldo = TotalReceitas - TotalDespesas;

            var relatorio = new Relatorio
            {
                TipoPeriodo = "Personalizado",
                DataInicio = DataInicio,
                DataFim = DataFim,
                DataGeracao = DateTime.Now
            };

            _context.Relatorios.Add(relatorio);
            await _context.SaveChangesAsync();

            RelatorioGerado = true;
        }
    }
}