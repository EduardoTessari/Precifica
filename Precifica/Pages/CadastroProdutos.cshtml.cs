using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Precifica.Data; // 1. Adicionamos a referência ao banco de dados aqui

namespace Precifica.Pages
{
    public class CadastroProdutosModel : PageModel
    {
        // 2. Criamos a variável que vai segurar a conexão com o banco
        private readonly AppDbContext _context;

        // 3. O construtor injeta o banco automaticamente pra gente usar
        public CadastroProdutosModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ProdutoInput Input { get; set; }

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

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 4. Transformamos o input da tela na classe oficial do banco
            var novoItem = new Produto
            {
                Nome = Input.Nome,
                Quantidade = Input.Quantidade,
                Medida = Input.Medida,
                Tipo = Input.Tipo,
                Preco = Input.Preco,
                // O "If" aninhado(Ternário dentro de Ternário)
    ValorUnidade = Input.Quantidade > 0
        ? (Input.Medida == "Quilo" ? Input.Preco / (Input.Quantidade * 1000) : Input.Preco / Input.Quantidade)
        : 0
            };

            // 5. Adicionamos e salvamos no SQLite!
            _context.Produtos.Add(novoItem);
            _context.SaveChanges();

            return RedirectToPage("./ListaProdutos");
        }
    }

    public class ProdutoInput
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        public decimal Quantidade { get; set; }

        [Required(ErrorMessage = "Selecione uma medida.")]
        public string Medida { get; set; }

        [Required(ErrorMessage = "Selecione o tipo do produto.")]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório.")]
        public decimal Preco { get; set; }
    }
}