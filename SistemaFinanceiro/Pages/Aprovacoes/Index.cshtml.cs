using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;

namespace SistemaFinanceiro.Pages.Aprovacoes
{
    public class IndexModel : PageModel
    {
        private readonly SistemaFinanceiroContext _context;

        public IndexModel(SistemaFinanceiroContext context)
        {
            _context = context;
        }

        public IList<AprovacaoDespesa> Aprovacoes { get; set; }
            = new List<AprovacaoDespesa>();

        public Dictionary<int, MovimentacaoFinanceira> Movimentacoes { get; set; }
            = new();

        [BindProperty]
        public string Justificativa { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            var despesas = await _context.MovimentacoesFinanceiras
                .Where(m => m.Tipo == "Despesa" && m.RequerAprovacao)
                .ToListAsync();

            foreach (var despesa in despesas)
            {
                var existe = await _context.AprovacoesDespesas
                    .AnyAsync(a => a.IdMovimentacao == despesa.IdMovimentacao);

                if (!existe)
                {
                    _context.AprovacoesDespesas.Add(new AprovacaoDespesa
                    {
                        IdMovimentacao = despesa.IdMovimentacao,
                        IdUsuario = 1
                    });
                }
            }

            await _context.SaveChangesAsync();

            await CarregarDados();
        }

        public async Task<IActionResult> OnPostAprovarAsync(int id)
        {
            var aprovacao = await _context.AprovacoesDespesas.FindAsync(id);

            if (aprovacao != null)
            {
                aprovacao.Aprovar();
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejeitarAsync(int id)
        {
            var aprovacao = await _context.AprovacoesDespesas.FindAsync(id);

            if (aprovacao != null && !string.IsNullOrWhiteSpace(Justificativa))
            {
                aprovacao.Rejeitar(Justificativa);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task CarregarDados()
        {
            Aprovacoes = await _context.AprovacoesDespesas
                .OrderByDescending(a => a.IdAprovacao)
                .ToListAsync();

            var movimentacoes = await _context.MovimentacoesFinanceiras
                .ToListAsync();

            Movimentacoes = movimentacoes.ToDictionary(
                m => m.IdMovimentacao);
        }
    }
}