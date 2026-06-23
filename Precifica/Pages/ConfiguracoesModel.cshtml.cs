using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Precifica.Data;
using System.Globalization;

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
        public Configuracao Configuracao { get; set; } = new Configuracao();

        [BindProperty]
        public CategoriaMaoDeObra NovaCategoria { get; set; } = new CategoriaMaoDeObra();

        [BindProperty]
        public CanalVenda NovoCanal { get; set; } = new CanalVenda();

        public IList<CategoriaMaoDeObra> CategoriasDisponiveis { get; set; } = new List<CategoriaMaoDeObra>();
        public IList<CanalVenda> CanaisDisponiveis { get; set; } = new List<CanalVenda>();

        public async Task OnGetAsync()
        {
            Configuracao = await _context.Configuracoes.FirstOrDefaultAsync() ?? new Configuracao();
            CategoriasDisponiveis = await _context.CategoriasMaoDeObra.ToListAsync();
            CanaisDisponiveis = await _context.CanaisVenda.ToListAsync();
        }

        public async Task<IActionResult> OnPostSalvarGeralAsync()
        {
            var configDb = await _context.Configuracoes.FirstOrDefaultAsync();

            if (configDb == null)
            {
                _context.Configuracoes.Add(Configuracao);
            }
            else
            {
                // Usando os nomes corretos do seu banco de dados!
                configDb.CustoKwh = Configuracao.CustoKwh;
                configDb.MargemSegurancaPadrao = Configuracao.MargemSegurancaPadrao;
                configDb.FormulaDinamica = Configuracao.FormulaDinamica;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        // --- MÃO DE OBRA ---
        public async Task<IActionResult> OnPostAdicionarCategoriaAsync()
        {
            if (!string.IsNullOrWhiteSpace(NovaCategoria.Nome))
            {
                _context.CategoriasMaoDeObra.Add(NovaCategoria);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditarCategoriaAsync(int id, string nome, string valorAdicional)
        {
            var categoria = await _context.CategoriasMaoDeObra.FindAsync(id);
            if (categoria != null)
            {
                categoria.Nome = nome;

                // Converte a string do input (que pode vir com ponto ou vírgula) para decimal
                if (decimal.TryParse(valorAdicional.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var valor))
                {
                    categoria.ValorAdicional = valor;
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirCategoriaAsync(int id)
        {
            var categoria = await _context.CategoriasMaoDeObra.FindAsync(id);
            if (categoria != null)
            {
                _context.CategoriasMaoDeObra.Remove(categoria);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // --- CANAIS DE VENDA ---
        public async Task<IActionResult> OnPostAdicionarCanalAsync()
        {
            if (!string.IsNullOrWhiteSpace(NovoCanal.Nome))
            {
                _context.CanaisVenda.Add(NovoCanal);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditarCanalAsync(int id, string nome, string taxaFixa, string taxaPercentual)
        {
            var canal = await _context.CanaisVenda.FindAsync(id);
            if (canal != null)
            {
                canal.Nome = nome;

                if (decimal.TryParse(taxaFixa.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var fixa))
                    canal.TaxaFixa = fixa;

                if (decimal.TryParse(taxaPercentual.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var percentual))
                    canal.TaxaPercentual = percentual;

                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostExcluirCanalAsync(int id)
        {
            var canal = await _context.CanaisVenda.FindAsync(id);
            if (canal != null)
            {
                _context.CanaisVenda.Remove(canal);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}