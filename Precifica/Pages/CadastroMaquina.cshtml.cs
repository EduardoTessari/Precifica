using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Precifica.Data; // 1. Adicionamos a referência ao banco de dados aqui

namespace Precifica.Pages
{
    public class CadastroMaquinaModel : PageModel
    {
        // 2. Criamos a variável que vai segurar a conexão com o banco
        private readonly AppDbContext _context;

        // 3. O construtor injeta o banco automaticamente pra gente usar
        public CadastroMaquinaModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MaquinaInput Input { get; set; }
      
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
            var novoItem = new Maquina
            {
                Nome = Input.Nome,
                PrecoCompra = Input.PrecoCompra,
                ConsumoWatts = Input.ConsumoWatts,
                HorasVidaUtil = Input.HorasVidaUtil,
                ManutencaoHora = Input.ManutencaoHora,
            };

            // 5. Adicionamos e salvamos no SQLite!
            _context.Maquinas.Add(novoItem);
            _context.SaveChanges();

           return RedirectToPage("./Index");
        }
    }

    public class MaquinaInput
    {
        [Required(ErrorMessage = "O nome da maquina é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O preço da maquina é obrigatório")]
        public decimal PrecoCompra { get; set; }

        [Required(ErrorMessage = "Informe a quantidade de Watts que a maquina consome")]
        public int ConsumoWatts { get; set; }

        [Required(ErrorMessage = "Informa a vida util da maquina")]
        public int HorasVidaUtil { get; set; }

        [Required(ErrorMessage = "Informe o custo de manutenção por hora da maquina")]
        public decimal ManutencaoHora { get; set; }
    }
}