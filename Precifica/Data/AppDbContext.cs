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

    public class OrcamentoSalvo
    {
        public int Id { get; set; }
        public string NomeProduto { get; set; }
        public DateTime DataCriacao { get; set; }

        // Fotografia dos custos no momento que salvou
        public decimal CustoMaterial { get; set; }
        public decimal CustoProducaoTempo { get; set; } // Tempo de Máquina + Energia
        public decimal CustoAcessorios { get; set; }
        public decimal CustoMaoDeObra { get; set; }
        public decimal CustoTotalBase { get; set; }
    }
}
