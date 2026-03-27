using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace deneme_api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bilgisayarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Ram = table.Column<int>(type: "INTEGER", nullable: false),
                    Cpu = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Gpu = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Disk = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Fiyat = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bilgisayarlar", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Bilgisayarlar",
                columns: new[] { "Id", "Ad", "Cpu", "Disk", "Fiyat", "Gpu", "Ram" },
                values: new object[,]
                {
                    { 1, "Oyun Canavarı", "Ryzen 7 7800X3D", "1TB NVMe", 89000m, "RTX 4080", 32 },
                    { 2, "İş İstasyonu", "Intel i9-14900K", "2TB NVMe", 115000m, "RTX 4070", 64 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bilgisayarlar");
        }
    }
}
