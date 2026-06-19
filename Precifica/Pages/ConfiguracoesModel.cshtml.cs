using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Precifica.Data;

namespace Precifica.Pages
{
    public class ConfiguracoesModel : PageModel
    {
        private readonly AppDbContext _context;
        public ConfiguracoesModel(AppDbContext context) => _context = context;

        [BindProperty] public Configuracao Configuracao { get; set; }
        public List<CategoriaMaoDeObra> CategoriasMaoDeObra { get; set; }

        public List<CanalVenda> CanaisVenda { get; set; }

        public void OnGet()
        {
            Configuracao = _context.Configuracoes.FirstOrDefault() ?? new Configuracao();
            CategoriasMaoDeObra = _context.CategoriasMaoDeObra.ToList();

            // Carregar canais
            CanaisVenda = _context.CanaisVenda.ToList();
        }

        public IActionResult OnPost()
        {
            var configExistente = _context.Configuracoes.FirstOrDefault();
            if (configExistente == null) _context.Configuracoes.Add(Configuracao);
            else
            {
                configExistente.CustoKwh = Configuracao.CustoKwh;
                configExistente.MargemSegurancaPadrao = Configuracao.MargemSegurancaPadrao;
                configExistente.FormulaDinamica = Configuracao.FormulaDinamica;
            }
            _context.SaveChanges();
            return RedirectToPage();
        }

        public IActionResult OnPostSalvarCategoria(string nome, decimal valor)
        {
            _context.CategoriasMaoDeObra.Add(new CategoriaMaoDeObra { Nome = nome, ValorAdicional = valor });
            _context.SaveChanges();
            return RedirectToPage();
        }

        public IActionResult OnPostSalvarCanal(string nome, decimal taxaFixa, decimal taxaPercentual)
        {
            _context.CanaisVenda.Add(new CanalVenda
            {
                Nome = nome,
                TaxaFixa = taxaFixa,
                TaxaPercentual = taxaPercentual
            });
            _context.SaveChanges();
            return RedirectToPage();
        }
    }
}