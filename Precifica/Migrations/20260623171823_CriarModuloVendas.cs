using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class CriarModuloVendas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vendas_OrcamentosSalvos_OrcamentoSalvoId",
                table: "Vendas");

            migrationBuilder.DropIndex(
                name: "IX_Vendas_OrcamentoSalvoId",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "OrcamentoSalvoId",
                table: "Vendas");

            migrationBuilder.RenameColumn(
                name: "ValorVendido",
                table: "Vendas",
                newName: "ValorTotalSugerido");

            migrationBuilder.AddColumn<decimal>(
                name: "ValorTotalCusto",
                table: "Vendas",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorTotalReal",
                table: "Vendas",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ItensVenda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VendaId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrcamentoSalvoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensVenda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItensVenda_OrcamentosSalvos_OrcamentoSalvoId",
                        column: x => x.OrcamentoSalvoId,
                        principalTable: "OrcamentosSalvos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItensVenda_Vendas_VendaId",
                        column: x => x.VendaId,
                        principalTable: "Vendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItensVenda_OrcamentoSalvoId",
                table: "ItensVenda",
                column: "OrcamentoSalvoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensVenda_VendaId",
                table: "ItensVenda",
                column: "VendaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensVenda");

            migrationBuilder.DropColumn(
                name: "ValorTotalCusto",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "ValorTotalReal",
                table: "Vendas");

            migrationBuilder.RenameColumn(
                name: "ValorTotalSugerido",
                table: "Vendas",
                newName: "ValorVendido");

            migrationBuilder.AddColumn<int>(
                name: "OrcamentoSalvoId",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Vendas_OrcamentoSalvoId",
                table: "Vendas",
                column: "OrcamentoSalvoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vendas_OrcamentosSalvos_OrcamentoSalvoId",
                table: "Vendas",
                column: "OrcamentoSalvoId",
                principalTable: "OrcamentosSalvos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
