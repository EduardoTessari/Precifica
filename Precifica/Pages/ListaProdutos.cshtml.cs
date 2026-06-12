using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data;
using System.Collections.Generic;
using System.Linq; // 1. Trazemos o Linq para poder usar o comando .Where()

namespace Precifica.Pages
{
    public class ListaProdutosModel : PageModel
    {
        private readonly AppDbContext _context;

        public ListaProdutosModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> Produtos { get; set; } = new List<Produto>();

        public void OnGet()
        {
            Produtos = _context.Produtos.ToList();
        }

        // NOVO: Método que recebe uma lista de números inteiros da tela
        public IActionResult OnPostExcluirEmMassa(List<int> idsSelecionados)
        {
            // 2. Verifica se a lista não está vazia (evita erro se o usuário clicar sem marcar nada)
            if (idsSelecionados != null && idsSelecionados.Count > 0)
            {
                // 3. Vai no banco e busca apenas os produtos cujos Ids estejam dentro da nossa lista
                var itensParaExcluir = _context.Produtos
                                               .Where(p => idsSelecionados.Contains(p.Id))
                                               .ToList();

                // 4. Manda apagar todos de uma vez e salva
                _context.Produtos.RemoveRange(itensParaExcluir);
                _context.SaveChanges();
            }

            // 5. Recarrega a própria página para a tabela atualizar
            return RedirectToPage("/ListaProdutos");
        }
    }
}