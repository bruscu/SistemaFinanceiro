using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages.Orcamentos
{
    public class IndexModel : PageModel
    {
        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        public IList<Orcamento> Orcamentos { get; set; }
            = new List<Orcamento>();

        public IList<Categoria> Categorias { get; set; }
            = new List<Categoria>();

        public IList<MovimentacaoFinanceira> Movimentacoes { get; set; }
            = new List<MovimentacaoFinanceira>();

        [BindProperty]
        public Orcamento Orcamento { get; set; } = new();

        public Dictionary<int, decimal> ValoresUtilizados { get; set; }
            = new();

        public Dictionary<int, decimal> ValoresDisponiveis { get; set; }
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

            if (!Orcamento.ValidarOrcamento())
            {
                ModelState.AddModelError(string.Empty,
                    "Informe um valor positivo e um período válido.");

                await CarregarDados();
                return Page();
            }

            Orcamento.IdUsuario = 1;

            _context.Orcamentos.Add(Orcamento);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var orcamento = await _context.Orcamentos.FindAsync(id);

            if (orcamento != null)
            {
                _context.Orcamentos.Remove(orcamento);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task CarregarDados()
        {
            Categorias = await _context.Categorias
                .OrderBy(c => c.Nome)
                .ToListAsync();

            Orcamentos = await _context.Orcamentos
                .OrderByDescending(o => o.DataInicio)
                .ToListAsync();

            Movimentacoes = await _context.MovimentacoesFinanceiras
                .ToListAsync();

            foreach (var orcamento in Orcamentos)
            {
                ValoresUtilizados[orcamento.IdOrcamento] =
                    orcamento.CalcularValorUtilizado(
                        Movimentacoes.ToList());

                ValoresDisponiveis[orcamento.IdOrcamento] =
                    orcamento.CalcularValorDisponivel(
                        Movimentacoes.ToList());
            }
        }
    }
}