using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcraKatibimHesapService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IcraDosyalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AsilAlacak = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FaizBaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FaizOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    FaizTuru = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcraDosyalari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Masraf",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tur = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IcraDosyasiId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masraf", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Masraf_IcraDosyalari_IcraDosyasiId",
                        column: x => x.IcraDosyasiId,
                        principalTable: "IcraDosyalari",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tahsilat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IcraDosyasiId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tahsilat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tahsilat_IcraDosyalari_IcraDosyasiId",
                        column: x => x.IcraDosyasiId,
                        principalTable: "IcraDosyalari",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Masraf_IcraDosyasiId",
                table: "Masraf",
                column: "IcraDosyasiId");

            migrationBuilder.CreateIndex(
                name: "IX_Tahsilat_IcraDosyasiId",
                table: "Tahsilat",
                column: "IcraDosyasiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Masraf");

            migrationBuilder.DropTable(
                name: "Tahsilat");

            migrationBuilder.DropTable(
                name: "IcraDosyalari");
        }
    }
}
