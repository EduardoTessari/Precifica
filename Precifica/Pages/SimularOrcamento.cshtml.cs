using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using Precifica.Data;

namespace Precifica.Pages
{
    public class SimularOrcamentoModel : PageModel
    {
        private readonly AppDbContext _context;

        public SimularOrcamentoModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty] public string NomeProduto { get; set; }
        [BindProperty] public int FilamentoId { get; set; }
        [BindProperty] public decimal QuantidadeGramas { get; set; }
        [BindProperty] public int MaquinaId { get; set; }
        [BindProperty] public int HorasImpressao { get; set; }
        [BindProperty] public int MinutosImpressao { get; set; }

        // AQUI FOI ALTERADO: Agora é uma lista segura igual aos acessórios
        [BindProperty] public List<MaoDeObraSelecionada> MaoDeObraSelecionadas { get; set; } = new List<MaoDeObraSelecionada>();

        [BindProperty] public List<AcessorioSelecionado> AcessoriosSelecionados { get; set; } = new List<AcessorioSelecionado>();

        public decimal QuantidadeSeguranca { get; set; }
        public decimal CustoTotalFilamento { get; set; }
        public decimal CustoTotalTempo { get; set; }
        public decimal CustoTotalEnergia { get; set; }
        public decimal CustoTotalAcessorios { get; set; }
        public decimal CustoTotalGeral { get; set; }

        // Listas para os selects no HTML
        public List<Produto> FilamentosDisponiveis { get; set; }
        public List<Maquina> MaquinasDisponiveis { get; set; }
        public List<Produto> AcessoriosDisponiveis { get; set; }
        public List<CategoriaMaoDeObra> CategoriasMaoDeObra { get; set; }

        // Variáveis de Configuração
        public decimal TarifaKwh { get; set; }
        public decimal MargemSeguranca { get; set; }

        public List<CanalVenda> CanaisDisponiveis { get; set; }

        public void OnGet()
        {
            CarregarDadosDoBanco();
        }

        public IActionResult OnPost()
        {
            var config = _context.Configuracoes.FirstOrDefault() ?? new Configuracao();

            // 1. Cálculo do Filamento usando a Margem do Banco
            var filamentoEscolhido = _context.Produtos.FirstOrDefault(p => p.Id == FilamentoId);
            if (filamentoEscolhido != null)
            {
                QuantidadeSeguranca = QuantidadeGramas * (config.MargemSegurancaPadrao / 100m);
                CustoTotalFilamento = (QuantidadeGramas + QuantidadeSeguranca) * filamentoEscolhido.ValorUnidade;
            }

            // 2. Cálculo de Máquina e Energia
            var maquinaEscolhida = _context.Maquinas.FirstOrDefault(m => m.Id == MaquinaId);
            if (maquinaEscolhida != null)
            {
                decimal tempoTotalEmHoras = HorasImpressao + (MinutosImpressao / 60.0m);
                CustoTotalTempo = tempoTotalEmHoras * maquinaEscolhida.ManutencaoHora;
                CustoTotalEnergia = ((maquinaEscolhida.ConsumoWatts * tempoTotalEmHoras) / 1000.0m) * config.CustoKwh;
            }

            // 3. Cálculo de Acessórios
            CustoTotalAcessorios = 0;
            if (AcessoriosSelecionados != null)
            {
                foreach (var item in AcessoriosSelecionados)
                {
                    var ac = _context.Produtos.FirstOrDefault(p => p.Id == item.ProdutoId);
                    if (ac != null) CustoTotalAcessorios += item.Quantidade * ac.ValorUnidade;
                }
            }

            // 4. AQUI FOI ALTERADO: Cálculo seguro da Mão de Obra pelo Backend
            decimal CustoTotalMaoObra = 0;
            if (MaoDeObraSelecionadas != null)
            {
                foreach (var item in MaoDeObraSelecionadas)
                {
                    var categoria = _context.CategoriasMaoDeObra.FirstOrDefault(c => c.Id == item.CategoriaId);
                    if (categoria != null) CustoTotalMaoObra += categoria.ValorAdicional;
                }
            }

            // 5. Soma Final usando o valor que o próprio C# calculou
            CustoTotalGeral = CustoTotalFilamento + CustoTotalTempo + CustoTotalEnergia + CustoTotalAcessorios + CustoTotalMaoObra;

            // === NOVO: SALVAR NO BANCO DE DADOS COM TODOS OS INGREDIENTES ===
            var novoOrcamento = new OrcamentoSalvo
            {
                NomeProduto = string.IsNullOrWhiteSpace(NomeProduto) ? "Orçamento sem nome" : NomeProduto,
                DataCriacao = DateTime.Now,

                // Variáveis de entrada que acabamos de criar no banco
                FilamentoId = FilamentoId,
                QuantidadeGramas = QuantidadeGramas,
                MaquinaId = MaquinaId,
                HorasImpressao = HorasImpressao,
                MinutosImpressao = MinutosImpressao,

                // Totais
                CustoMaterial = CustoTotalFilamento,
                CustoProducaoTempo = CustoTotalTempo + CustoTotalEnergia,
                CustoAcessorios = CustoTotalAcessorios,
                CustoMaoDeObra = CustoTotalMaoObra,
                CustoTotalBase = CustoTotalGeral,

                // Listas Filhas (Acessórios e Mão de Obra)
                Acessorios = AcessoriosSelecionados?.Select(a => new OrcamentoAcessorio { ProdutoId = a.ProdutoId, Quantidade = a.Quantidade }).ToList() ?? new List<OrcamentoAcessorio>(),
                MaoDeObras = MaoDeObraSelecionadas?.Select(m => new OrcamentoMaoDeObra { CategoriaMaoDeObraId = m.CategoriaId }).ToList() ?? new List<OrcamentoMaoDeObra>()
            };

            _context.OrcamentosSalvos.Add(novoOrcamento);
            _context.SaveChanges();

            // Redireciona para a nova página de lista após salvar com sucesso
            return RedirectToPage("/ListaOrcamentos");
        } // Fim do OnPost

        // Método auxiliar para centralizar a busca de dados
        private void CarregarDadosDoBanco()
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

    public class AcessorioSelecionado
    {
        public int ProdutoId { get; set; }
        public decimal Quantidade { get; set; }
    }

    // AQUI FOI ALTERADO: Nova classe de apoio para receber a Mão de Obra do Front
    public class MaoDeObraSelecionada
    {
        public int CategoriaId { get; set; }
    }
}