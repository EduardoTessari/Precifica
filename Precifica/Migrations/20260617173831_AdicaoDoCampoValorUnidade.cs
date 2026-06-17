using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class AdicaoDoCampoValorUnidade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ValorUnidade",
                table: "Produtos",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ValorUnidade",
                table: "Produtos");
        }
    }
}
