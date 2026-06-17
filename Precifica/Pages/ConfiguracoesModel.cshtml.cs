using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data;
using System.Linq;

namespace Precifica.Pages
{
    public class ConfiguracoesModel : PageModel
    {
        private readonly AppDbContext _context;

        public ConfiguracoesModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Configuracao Configuracao { get; set; }

        public void OnGet()
        {
            // Busca a configuração existente ou cria uma nova zerada na memória
            Configuracao = _context.Configuracoes.FirstOrDefault() ?? new Configuracao();
        }

        public IActionResult OnPost()
        {
            if (Configuracao.Id == 0)
            {
                _context.Configuracoes.Add(Configuracao);
            }
            else
            {
                _context.Configuracoes.Update(Configuracao);
            }

            _context.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}