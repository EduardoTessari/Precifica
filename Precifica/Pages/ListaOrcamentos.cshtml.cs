using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data;
using System.Collections.Generic;
using System.Linq;

namespace Precifica.Pages
{
    public class ListaOrcamentosModel : PageModel
    {
        private readonly AppDbContext _context;

        public ListaOrcamentosModel(AppDbContext context)
        {
            _context = context;
        }

        public List<OrcamentoSalvo> Orcamentos { get; set; }

        public void OnGet()
        {
            // Puxa todos os orçamentos, do mais novo para o mais antigo
            Orcamentos = _context.OrcamentosSalvos
                                 .OrderByDescending(o => o.DataCriacao)
                                 .ToList();
        }
    }
}