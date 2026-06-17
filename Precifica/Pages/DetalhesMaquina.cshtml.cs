using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data;

namespace Precifica.Pages
{
    public class DetalhesMaquinaModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetalhesMaquinaModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Maquina Maquina { get; set; }

        // 1. CARREGAR A TELA
        public IActionResult OnGet(int id)
        {
            Maquina = _context.Maquinas.Find(id);

            if (Maquina == null)
            {
                return RedirectToPage("/ListaMaquinas");
            }

            return Page();
        }

        // 2. SALVAR AS EDIÇÕES
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Maquinas.Update(Maquina);
            _context.SaveChanges();

            return RedirectToPage("/ListaMaquinas");
        }

        // 3. EXCLUIR A MÁQUINA
        public IActionResult OnPostExcluir()
        {
            var maquinaParaExcluir = _context.Maquinas.Find(Maquina.Id);

            if (maquinaParaExcluir != null)
            {
                _context.Maquinas.Remove(maquinaParaExcluir);
                _context.SaveChanges();
            }

            return RedirectToPage("/ListaMaquinas");
        }
    }
}