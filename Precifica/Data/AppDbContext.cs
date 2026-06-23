using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;

namespace Precifica.Data
{
    // O DbContext é o "cérebro" do banco de dados
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Esta linha diz: "Crie uma tabela chamada Produtos baseada na classe Produto"
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Maquina> Maquinas { get; set; }
        public DbSet<Configuracao> Configuracoes { get; set; }

        public DbSet<CanalVenda> CanaisVenda { get; set; }
        public DbSet<CategoriaMaoDeObra> CategoriasMaoDeObra { get; set; }

        public DbSet<OrcamentoSalvo> OrcamentosSalvos { get; set; }

        public DbSet<OrcamentoAcessorio> OrcamentoAcessorios { get; set; }
        public DbSet<OrcamentoMaoDeObra> OrcamentoMaoDeObras { get; set; }

        public DbSet<Venda> Vendas { get; set; }
        public DbSet<ItemVenda> ItensVenda { get; set; }
    }

    // A classe do Produto que vai virar coluna no banco
    public class Produto
    {
        public int Id { get; set; } // O banco vai gerar esse número sozinho (1, 2, 3...)
        public string Nome { get; set; }
        public decimal Quantidade { get; set; }
        public string Medida { get; set; }
        public string Tipo { get; set; }
        public decimal Preco { get; set; }

        public decimal ValorUnidade { get; set; }
    }

    public class Maquina
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal PrecoCompra { get; set; }
        public decimal ConsumoWatts { get; set; }
        public int HorasVidaUtil { get; set; }
        public decimal ManutencaoHora { get; set; }
    }

    public class Configuracao
    {
        public int Id { get; set; }
        public decimal CustoKwh { get; set; }

        // Novas configurações globais
        public decimal MargemSegurancaPadrao { get; set; }

        public string FormulaDinamica { get; set; }
    }

    // Nova classe para a tabela de Mão de Obra
    public class CategoriaMaoDeObra
    {
        public int Id { get; set; }
        public string Nome { get; set; }      // "Fácil", "Médio", "Difícil"
        public decimal ValorAdicional { get; set; } // 2.00, 4.00, 10.00
    }

    public class CanalVenda
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal TaxaFixa { get; set; }
        public decimal TaxaPercentual { get; set; }
    }

    // Atualizamos a classe principal para guardar os "ingredientes"
    public class OrcamentoSalvo
    {
        public int Id { get; set; }
        public string NomeProduto { get; set; }
        public DateTime DataCriacao { get; set; }

        // --- NOVOS CAMPOS PARA PERMITIR A EDIÇÃO ---
        public int FilamentoId { get; set; }
        public decimal QuantidadeGramas { get; set; }
        public int MaquinaId { get; set; }
        public int HorasImpressao { get; set; }
        public int MinutosImpressao { get; set; }

        // --- TOTAIS (Mantemos para a tela de lista carregar rápido) ---
        public decimal CustoMaterial { get; set; }
        public decimal CustoProducaoTempo { get; set; }
        public decimal CustoAcessorios { get; set; }
        public decimal CustoMaoDeObra { get; set; }
        public decimal CustoTotalBase { get; set; }

        // --- LISTAS DE ITENS DO ORÇAMENTO ---
        public List<OrcamentoAcessorio> Acessorios { get; set; } = new List<OrcamentoAcessorio>();
        public List<OrcamentoMaoDeObra> MaoDeObras { get; set; } = new List<OrcamentoMaoDeObra>();

       
    }

    // NOVA TABELA: Guarda os acessórios escolhidos naquele orçamento
    public class OrcamentoAcessorio
    {
        public int Id { get; set; }
        public int OrcamentoSalvoId { get; set; }
        public int ProdutoId { get; set; }
        public decimal Quantidade { get; set; }
    }

    // NOVA TABELA: Guarda a mão de obra escolhida naquele orçamento
    public class OrcamentoMaoDeObra
    {
        public int Id { get; set; }
        public int OrcamentoSalvoId { get; set; }
        public int CategoriaMaoDeObraId { get; set; }
    }

    // Tabela 1: O Cabeçalho do Pedido (Dados Gerais)
    public class Venda
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; }
        public DateTime DataVenda { get; set; }

        public int CanalVendaId { get; set; }
        public CanalVenda CanalVenda { get; set; }

        public decimal ValorTotalCusto { get; set; } // Soma do custo de tudo que foi feito
        public decimal ValorTotalSugerido { get; set; } // Custo + Margem + Taxas
        public decimal ValorTotalReal { get; set; } // O que o cliente realmente pagou no final

        // Relacionamento com os itens do carrinho
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    }

    // Tabela 2: O Carrinho (Os produtos específicos vendidos)
    public class ItemVenda
    {
        public int Id { get; set; }
        public int VendaId { get; set; }
        public Venda Venda { get; set; }

        public int OrcamentoSalvoId { get; set; }
        public OrcamentoSalvo OrcamentoSalvo { get; set; }

        public int Quantidade { get; set; }

        // --- A FOTOGRAFIA DO MOMENTO DA VENDA ---
        public decimal GramasUnidade { get; set; }
        public decimal CustoMaterialUnidade { get; set; }
        public decimal CustoEnergiaUnidade { get; set; }
        public decimal CustoMaoDeObraUnidade { get; set; }
    }
}
