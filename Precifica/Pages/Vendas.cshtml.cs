using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Precifica.Data;

namespace Precifica.Pages
{
    public class VendasModel : PageModel
    {
        private readonly AppDbContext _context;

        public VendasModel(AppDbContext context) => _context = context;

        // Lista reduzida para a tela de faturamento (Top 5)
        public List<Venda> UltimasVendas { get; set; } = new List<Venda>();

        // Listas para o Formulário de Nova Venda
        public List<CanalVenda> CanaisDisponiveis { get; set; } = new List<CanalVenda>();
        public List<OrcamentoSalvo> OrcamentosDisponiveis { get; set; } = new List<OrcamentoSalvo>();

        [BindProperty] public Venda NovaVenda { get; set; } = new Venda();
        [BindProperty] public int MetaLucroPadrao { get; set; } = 50;
        [BindProperty] public List<ItemCarrinho> ItensSelecionados { get; set; } = new List<ItemCarrinho>();

        public async Task OnGetAsync()
        {
            // Traz apenas as 5 últimas vendas para não poluir a tela
            UltimasVendas = await _context.Vendas
                .Include(v => v.CanalVenda)
                .Include(v => v.Itens)
                .OrderByDescending(v => v.DataVenda)
                .Take(5)
                .ToListAsync();

            CanaisDisponiveis = await _context.CanaisVenda.ToListAsync();
            OrcamentosDisponiveis = await _context.OrcamentosSalvos.OrderByDescending(o => o.DataCriacao).ToListAsync();

            NovaVenda.DataVenda = DateTime.Now;
        }

        public async Task<IActionResult> OnPostSalvarVendaAsync()
        {
            if (ItensSelecionados == null || !ItensSelecionados.Any()) return RedirectToPage();

            decimal custoTotalPedido = 0;
            var config = await _context.Configuracoes.FirstOrDefaultAsync() ?? new Configuracao();

            foreach (var item in ItensSelecionados)
            {
                var orc = await _context.OrcamentosSalvos.FindAsync(item.OrcamentoId);
                if (orc != null)
                {
                    custoTotalPedido += orc.CustoTotalBase * item.Quantidade;

                    // Calcula a energia exata daquele momento
                    decimal custoEnergia = 0;
                    var maquina = await _context.Maquinas.FindAsync(orc.MaquinaId);
                    if (maquina != null)
                    {
                        decimal tempoHoras = orc.HorasImpressao + (orc.MinutosImpressao / 60.0m);
                        custoEnergia = ((maquina.ConsumoWatts * tempoHoras) / 1000.0m) * config.CustoKwh;
                    }

                    // Tira a fotografia e salva no ItemVenda
                    NovaVenda.Itens.Add(new ItemVenda
                    {
                        OrcamentoSalvoId = item.OrcamentoId,
                        Quantidade = item.Quantidade,
                        GramasUnidade = orc.QuantidadeGramas,
                        CustoMaterialUnidade = orc.CustoMaterial,
                        CustoMaoDeObraUnidade = orc.CustoMaoDeObra,
                        CustoEnergiaUnidade = custoEnergia
                    });
                }
            }

            NovaVenda.ValorTotalCusto = custoTotalPedido;

            _context.Vendas.Add(NovaVenda);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }

    public class ItemCarrinho
    {
        public int OrcamentoId { get; set; }
        public int Quantidade { get; set; }
    }
}