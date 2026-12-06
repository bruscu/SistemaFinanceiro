using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages.Movimentacoes
{
    public class IndexModel : PageModel
    {
        public IList<TipoPagamento> TiposPagamento { get; set; } = new List<TipoPagamento>();

        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        public IList<MovimentacaoFinanceira> Movimentacoes { get; set; }
            = new List<MovimentacaoFinanceira>();

        public IList<Categoria> Categorias { get; set; }
            = new List<Categoria>();

        [BindProperty]
        public MovimentacaoFinanceira Movimentacao { get; set; } = new();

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

            Movimentacao.IdUsuario = 1;
            Movimentacao.IdStatus = 1;

            _context.MovimentacoesFinanceiras.Add(Movimentacao);

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var movimentacao = await _context.MovimentacoesFinanceiras
                .FindAsync(id);

            if (movimentacao != null)
            {
                _context.MovimentacoesFinanceiras.Remove(movimentacao);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostPagarAsync(int id)
        {
            var movimentacao = await _context.MovimentacoesFinanceiras.FindAsync(id);

            if (movimentacao != null && !movimentacao.DataPagamento.HasValue)
            {
                movimentacao.DataPagamento = DateTime.Now;
                movimentacao.IdStatus = 2;

                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task CarregarDados()
        {
            Categorias = await _context.Categorias
                .OrderBy(c => c.Nome)
                .ToListAsync();

            Movimentacoes = await _context.MovimentacoesFinanceiras
                .OrderByDescending(m => m.DataVencimento)
                .ToListAsync();

            foreach (var movimentacao in Movimentacoes)
            {
                if (!movimentacao.DataPagamento.HasValue
                    && movimentacao.DataVencimento.Date < DateTime.Today)
                {
                    movimentacao.IdStatus = 3;
                }
                else if (!movimentacao.DataPagamento.HasValue)
                {
                    movimentacao.IdStatus = 1;
                }
            }

            await _context.SaveChangesAsync();

            TiposPagamento = await _context.TiposPagamento
                .OrderBy(t => t.Nome)
                .ToListAsync();
        }
    }
}