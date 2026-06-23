using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Precifica.Data;

namespace Precifica.Pages
{
    public class DetalhesVendaModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetalhesVendaModel(AppDbContext context) => _context = context;

        public Venda VendaRealizada { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Busca a venda com todas as camadas: Canal e os Itens (com os nomes dos Orçamentos)
            VendaRealizada = await _context.Vendas
                .Include(v => v.CanalVenda)
                .Include(v => v.Itens)
                    .ThenInclude(i => i.OrcamentoSalvo)
                .FirstOrDefaultAsync(v => v.Id == id);

            // Se tentar acessar um ID que não existe, volta pra lista
            if (VendaRealizada == null) return RedirectToPage("/Estatisticas");

            return Page();
        }
    }
}