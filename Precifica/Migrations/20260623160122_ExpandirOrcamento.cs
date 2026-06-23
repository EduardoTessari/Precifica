using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class ExpandirOrcamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FilamentoId",
                table: "OrcamentosSalvos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HorasImpressao",
                table: "OrcamentosSalvos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaquinaId",
                table: "OrcamentosSalvos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinutosImpressao",
                table: "OrcamentosSalvos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "QuantidadeGramas",
                table: "OrcamentosSalvos",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "OrcamentoAcessorios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrcamentoSalvoId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdutoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantidade = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrcamentoAcessorios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrcamentoAcessorios_OrcamentosSalvos_OrcamentoSalvoId",
                        column: x => x.OrcamentoSalvoId,
                        principalTable: "OrcamentosSalvos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrcamentoMaoDeObras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrcamentoSalvoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoriaMaoDeObraId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrcamentoMaoDeObras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrcamentoMaoDeObras_OrcamentosSalvos_OrcamentoSalvoId",
                        column: x => x.OrcamentoSalvoId,
                        principalTable: "OrcamentosSalvos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrcamentoAcessorios_OrcamentoSalvoId",
                table: "OrcamentoAcessorios",
                column: "OrcamentoSalvoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrcamentoMaoDeObras_OrcamentoSalvoId",
                table: "OrcamentoMaoDeObras",
                column: "OrcamentoSalvoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrcamentoAcessorios");

            migrationBuilder.DropTable(
                name: "OrcamentoMaoDeObras");

            migrationBuilder.DropColumn(
                name: "FilamentoId",
                table: "OrcamentosSalvos");

            migrationBuilder.DropColumn(
                name: "HorasImpressao",
                table: "OrcamentosSalvos");

            migrationBuilder.DropColumn(
                name: "MaquinaId",
                table: "OrcamentosSalvos");

            migrationBuilder.DropColumn(
                name: "MinutosImpressao",
                table: "OrcamentosSalvos");

            migrationBuilder.DropColumn(
                name: "QuantidadeGramas",
                table: "OrcamentosSalvos");
        }
    }
}
