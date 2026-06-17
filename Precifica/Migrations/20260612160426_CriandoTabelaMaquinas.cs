using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precifica.Migrations
{
    /// <inheritdoc />
    public partial class CriandoTabelaMaquinas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Maquinas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    PrecoCompra = table.Column<decimal>(type: "TEXT", nullable: false),
                    ConsumoWatts = table.Column<decimal>(type: "TEXT", nullable: false),
                    HorasVidaUtil = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maquinas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Maquinas");
        }
    }
}
