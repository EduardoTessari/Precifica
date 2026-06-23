using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarClienteNaVenda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NomeCliente",
                table: "Vendas",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NomeCliente",
                table: "Vendas");
        }
    }
}
