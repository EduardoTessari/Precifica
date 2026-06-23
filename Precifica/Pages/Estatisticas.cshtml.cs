using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Precifica.Data;

namespace Precifica.Pages
{
    public class EstatisticasModel : PageModel
    {
        private readonly AppDbContext _context;

        public EstatisticasModel(AppDbContext context) => _context = context;

        [BindProperty(SupportsGet = true)] public DateTime? DataInicio { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? DataFim { get; set; }

        public List<Venda> VendasFiltradas { get; set; } = new List<Venda>();
        public decimal TotalFilamentoGrama { get; set; }
        public decimal TotalFilamentoCusto { get; set; }
        public decimal TotalEnergiaCusto { get; set; }
        public decimal TotalLucroMaoObra { get; set; }
        public decimal FaturamentoTotal { get; set; }

        public async Task OnGetAsync()
        {
            DataInicio ??= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DataFim ??= DateTime.Now.Date.AddHours(23).AddMinutes(59);

            VendasFiltradas = await _context.Vendas
                .Include(v => v.CanalVenda)
                .Include(v => v.Itens)
                    .ThenInclude(i => i.OrcamentoSalvo) // Mantemos para pegar o NomeProduto na tabela
                .Where(v => v.DataVenda >= DataInicio && v.DataVenda <= DataFim)
                .OrderByDescending(v => v.DataVenda)
                .ToListAsync();

            foreach (var venda in VendasFiltradas)
            {
                FaturamentoTotal += venda.ValorTotalReal;

                // Agora lemos os valores blindados que foram congelados no dia da venda
                foreach (var item in venda.Itens)
                {
                    TotalFilamentoGrama += (item.GramasUnidade * item.Quantidade);
                    TotalFilamentoCusto += (item.CustoMaterialUnidade * item.Quantidade);
                    TotalLucroMaoObra += (item.CustoMaoDeObraUnidade * item.Quantidade);
                    TotalEnergiaCusto += (item.CustoEnergiaUnidade * item.Quantidade);
                }
            }
        }
    }
}