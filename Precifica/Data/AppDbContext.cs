using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Precifica.Data
{
    // O DbContext é o "cérebro" do banco de dados
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Esta linha diz: "Crie uma tabela chamada Produtos baseada na classe Produto"
        public DbSet<Produto> Produtos { get; set; }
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
    }
}