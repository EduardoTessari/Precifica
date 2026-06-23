using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Precifica.Data;

namespace Precifica.Pages
{
    public class DetalhesOrcamentoModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetalhesOrcamentoModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty] public OrcamentoSalvo Orcamento { get; set; }

        // Recebe as listas modificadas no front-end
        [BindProperty] public List<MaoDeObraSelecionada> MaoDeObraSelecionadas { get; set; } = new List<MaoDeObraSelecionada>();
        [BindProperty] public List<AcessorioSelecionado> AcessoriosSelecionados { get; set; } = new List<AcessorioSelecionado>();

        // Listas para os Selects
        public List<Produto> FilamentosDisponiveis { get; set; }
        public List<Maquina> MaquinasDisponiveis { get; set; }
        public List<Produto> AcessoriosDisponiveis { get; set; }
        public List<CategoriaMaoDeObra> CategoriasMaoDeObra { get; set; }
        public decimal TarifaKwh { get; set; }
        public decimal MargemSeguranca { get; set; }
        public List<CanalVenda> CanaisDisponiveis { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            CarregarDadosBase();

            // Busca o orçamento trazendo os relacionamentos
            Orcamento = await _context.OrcamentosSalvos
                .Include(o => o.Acessorios)
                .Include(o => o.MaoDeObras)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (Orcamento == null) return RedirectToPage("/ListaOrcamentos");

            return Page();
        }

        public async Task<IActionResult> OnPostExcluirAsync(int id)
        {
            var orcamento = await _context.OrcamentosSalvos.FindAsync(id);
            if (orcamento != null)
            {
                _context.OrcamentosSalvos.Remove(orcamento);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("/ListaOrcamentos");
        }

        public async Task<IActionResult> OnPostAtualizarAsync()
        {
            var orcamentoBanco = await _context.OrcamentosSalvos
                .Include(o => o.Acessorios)
                .Include(o => o.MaoDeObras)
                .FirstOrDefaultAsync(o => o.Id == Orcamento.Id);

            if (orcamentoBanco == null) return RedirectToPage("/ListaOrcamentos");

            var config = await _context.Configuracoes.FirstOrDefaultAsync() ?? new Configuracao();

            // 1. Recalcular Filamento
            decimal quantidadeSeguranca = 0;
            decimal custoTotalFilamento = 0;
            var filamentoEscolhido = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == Orcamento.FilamentoId);
            if (filamentoEscolhido != null)
            {
                quantidadeSeguranca = Orcamento.QuantidadeGramas * (config.MargemSegurancaPadrao / 100m);
                custoTotalFilamento = (Orcamento.QuantidadeGramas + quantidadeSeguranca) * filamentoEscolhido.ValorUnidade;
            }

            // 2. Recalcular Máquina e Energia
            decimal custoTotalTempo = 0;
            decimal custoTotalEnergia = 0;
            var maquinaEscolhida = await _context.Maquinas.FirstOrDefaultAsync(m => m.Id == Orcamento.MaquinaId);
            if (maquinaEscolhida != null)
            {
                decimal tempoTotalEmHoras = Orcamento.HorasImpressao + (Orcamento.MinutosImpressao / 60.0m);
                custoTotalTempo = tempoTotalEmHoras * maquinaEscolhida.ManutencaoHora;
                custoTotalEnergia = ((maquinaEscolhida.ConsumoWatts * tempoTotalEmHoras) / 1000.0m) * config.CustoKwh;
            }

            // 3. Recalcular Acessórios
            decimal custoTotalAcessorios = 0;
            orcamentoBanco.Acessorios.Clear(); // Limpa os antigos
            if (AcessoriosSelecionados != null)
            {
                foreach (var item in AcessoriosSelecionados)
                {
                    var ac = await _context.Produtos.FirstOrDefaultAsync(p => p.Id == item.ProdutoId);
                    if (ac != null)
                    {
                        custoTotalAcessorios += item.Quantidade * ac.ValorUnidade;
                        orcamentoBanco.Acessorios.Add(new OrcamentoAcessorio { ProdutoId = item.ProdutoId, Quantidade = item.Quantidade });
                    }
                }
            }

            // 4. Recalcular Mão de Obra
            decimal custoTotalMaoObra = 0;
            orcamentoBanco.MaoDeObras.Clear(); // Limpa as antigas
            if (MaoDeObraSelecionadas != null)
            {
                foreach (var item in MaoDeObraSelecionadas)
                {
                    var categoria = await _context.CategoriasMaoDeObra.FirstOrDefaultAsync(c => c.Id == item.CategoriaId);
                    if (categoria != null)
                    {
                        custoTotalMaoObra += categoria.ValorAdicional;
                        orcamentoBanco.MaoDeObras.Add(new OrcamentoMaoDeObra { CategoriaMaoDeObraId = item.CategoriaId });
                    }
                }
            }

            // 5. Atualizar os dados do orçamento base
            orcamentoBanco.NomeProduto = Orcamento.NomeProduto;
            orcamentoBanco.FilamentoId = Orcamento.FilamentoId;
            orcamentoBanco.QuantidadeGramas = Orcamento.QuantidadeGramas;
            orcamentoBanco.MaquinaId = Orcamento.MaquinaId;
            orcamentoBanco.HorasImpressao = Orcamento.HorasImpressao;
            orcamentoBanco.MinutosImpressao = Orcamento.MinutosImpressao;

            orcamentoBanco.CustoMaterial = custoTotalFilamento;
            orcamentoBanco.CustoProducaoTempo = custoTotalTempo + custoTotalEnergia;
            orcamentoBanco.CustoAcessorios = custoTotalAcessorios;
            orcamentoBanco.CustoMaoDeObra = custoTotalMaoObra;
            orcamentoBanco.CustoTotalBase = custoTotalFilamento + custoTotalTempo + custoTotalEnergia + custoTotalAcessorios + custoTotalMaoObra;

            _context.OrcamentosSalvos.Update(orcamentoBanco);
            await _context.SaveChangesAsync();

            return RedirectToPage("/ListaOrcamentos");
        }

        private void CarregarDadosBase()
        {
            var configuracao = _context.Configuracoes.FirstOrDefault() ?? new Configuracao();
            TarifaKwh = configuracao.CustoKwh;
            MargemSeguranca = configuracao.MargemSegurancaPadrao;

            FilamentosDisponiveis = _context.Produtos.Where(p => p.Tipo == "Filamento").ToList();
            MaquinasDisponiveis = _context.Maquinas.ToList();
            AcessoriosDisponiveis = _context.Produtos.Where(p => p.Tipo == "Acessorio").ToList();
            CategoriasMaoDeObra = _context.CategoriasMaoDeObra.ToList();
            CanaisDisponiveis = _context.CanaisVenda.ToList();
        }
    }
}