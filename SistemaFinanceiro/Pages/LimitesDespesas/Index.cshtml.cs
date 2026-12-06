using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages.LimitesDespesas
{
    public class IndexModel : PageModel
    {
        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        public IList<LimiteDespesas> Limites { get; set; }
            = new List<LimiteDespesas>();

        public IList<MovimentacaoFinanceira> Movimentacoes { get; set; }
            = new List<MovimentacaoFinanceira>();

        [BindProperty]
        public LimiteDespesas Limite { get; set; } = new();

        public Dictionary<int, decimal> TotaisDespesas { get; set; }
            = new();

        public Dictionary<int, bool> LimitesUltrapassados { get; set; }
            = new();

        public async Task OnGetAsync()
        {
            await CarregarDados();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CarregarDados();
                return Page();
            }

            if (!Limite.ValidarLimite())
            {
                ModelState.AddModelError(string.Empty,
                    "Informe um valor positivo e um período válido.");

                await CarregarDados();
                return Page();
            }

            Limite.IdUsuario = 1;

            _context.LimitesDespesas.Add(Limite);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var limite = await _context.LimitesDespesas.FindAsync(id);

            if (limite != null)
            {
                _context.LimitesDespesas.Remove(limite);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task CarregarDados()
        {
            Limites = await _context.LimitesDespesas
                .OrderByDescending(l => l.DataInicio)
                .ToListAsync();

            Movimentacoes = await _context.MovimentacoesFinanceiras
                .ToListAsync();

            foreach (var limite in Limites)
            {
                var total = Movimentacoes
                    .Where(m => m.Tipo == "Despesa"
                        && m.DataVencimento >= limite.DataInicio
                        && m.DataVencimento <= limite.DataFim)
                    .Sum(m => m.Valor);

                TotaisDespesas[limite.IdLimite] = total;

                LimitesUltrapassados[limite.IdLimite] =
                    !limite.VerificarLimite(total);
            }
        }
    }
}