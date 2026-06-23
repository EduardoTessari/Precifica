using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class FotografiaVenda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CustoEnergiaUnidade",
                table: "ItensVenda",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CustoMaoDeObraUnidade",
                table: "ItensVenda",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CustoMaterialUnidade",
                table: "ItensVenda",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GramasUnidade",
                table: "ItensVenda",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustoEnergiaUnidade",
                table: "ItensVenda");

            migrationBuilder.DropColumn(
                name: "CustoMaoDeObraUnidade",
                table: "ItensVenda");

            migrationBuilder.DropColumn(
                name: "CustoMaterialUnidade",
                table: "ItensVenda");

            migrationBuilder.DropColumn(
                name: "GramasUnidade",
                table: "ItensVenda");
        }
    }
}
