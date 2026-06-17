using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Precifica.Data;
using System.Collections.Generic;

namespace Precifica.Pages
{
    public class DetalhesProdutoModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetalhesProdutoModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Produto ProdutoView { get; set; }

        public List<SelectListItem> Medidas { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Gramas", Text = "Gramas (g)" },
            new SelectListItem { Value = "Quilo", Text = "Quilo (kg)" },
            new SelectListItem { Value = "Unidade", Text = "Unidade (un)" },
            new SelectListItem { Value = "Litro", Text = "Litro (l)" }
        };

        public List<SelectListItem> Tipos { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Filamento", Text = "Filamento" },
            new SelectListItem { Value = "Acessorio", Text = "Acessório" }
        };

        public IActionResult OnGet(int id)
        {
            ProdutoView = _context.Produtos.Find(id);

            if (ProdutoView == null)
            {
                return RedirectToPage("/ListaProdutos");
            }

            return Page();
        }

        // Método acionado pelo botão verde (Salvar)
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // RECALCULA O VALOR UNITÁRIO ANTES DE SALVAR!
            // Assim o C# garante que a matemática no banco fique perfeita após a edição.
            ProdutoView.ValorUnidade = ProdutoView.Quantidade > 0
                ? (ProdutoView.Medida == "Quilo" ? ProdutoView.Preco / (ProdutoView.Quantidade * 1000) : ProdutoView.Preco / ProdutoView.Quantidade)
                : 0;

            _context.Produtos.Update(ProdutoView);
            _context.SaveChanges();

            return RedirectToPage("/ListaProdutos");
        }

        // NOVO: Método acionado APENAS pelo botão vermelho (Excluir)
        public IActionResult OnPostExcluir()
        {
            // 1. Vai no banco e busca o produto original usando o Id que veio escondido na tela
            var produtoParaExcluir = _context.Produtos.Find(ProdutoView.Id);

            if (produtoParaExcluir != null)
            {
                // 2. Marca o produto para ser destruído
                _context.Produtos.Remove(produtoParaExcluir);

                // 3. Executa a deleção no banco de dados de fato
                _context.SaveChanges();
            }

            // 4. Chuta o usuário de volta pra lista, já que o produto não existe mais
            return RedirectToPage("/ListaProdutos");
        }
    }
}