using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data; // 1. Adicionamos a referência ao banco de dados aqui 
using System.Collections.Generic;
using System.Linq;

namespace Precifica.Pages
{
    public class ListaMaquinasModel : PageModel
    {
        private readonly AppDbContext _context; // 2. Criamos a variável que vai segurar a conexão com o banco

        public ListaMaquinasModel(AppDbContext context) // 3. O construtor injeta o banco automaticamente pra gente usar
        {
            _context = context;
        }

        public List<Maquina> Maquinas { get; set; } // 4. Criamos uma variável para segurar a lista de máquinas que vamos mostrar na tela
        public void OnGet()
        {
            Maquinas = _context.Maquinas.ToList(); // 5. Pegamos todas as máquinas do banco e guardamos na variável Maquinas
        }

        public IActionResult OnPostDeletarEmMassa(List<int> idsSelecionados)
        {

            if (idsSelecionados != null && idsSelecionados.Count > 0)
            {
                // 3. Vai no banco e busca apenas os produtos cujos Ids estejam dentro da nossa lista
                var itensParaExcluir = _context.Maquinas
                                               .Where(m => idsSelecionados.Contains(m.Id))
                                               .ToList();

                // 4. Manda apagar todos de uma vez e salva
                _context.Maquinas.RemoveRange(itensParaExcluir);
                _context.SaveChanges();
            }
                // 5. Recarrega a própria página para a tabela atualizar
                return RedirectToPage("/ListaMaquinas");
            
        }
    }
}
