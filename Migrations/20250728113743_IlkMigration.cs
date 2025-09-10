using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectBasics.Migrations
{
    /// <inheritdoc />
    public partial class IlkMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AltKategoriId",
                table: "Talepler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnaKategoriId",
                table: "Talepler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KategoriAdi",
                table: "Talepler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KategoriId",
                table: "Talepler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UstKategoriId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kategoriler_Kategoriler_UstKategoriId",
                        column: x => x.UstKategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_UstKategoriId",
                table: "Kategoriler",
                column: "UstKategoriId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropColumn(
                name: "AltKategoriId",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "AnaKategoriId",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "KategoriAdi",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "KategoriId",
                table: "Talepler");
        }
    }
}
