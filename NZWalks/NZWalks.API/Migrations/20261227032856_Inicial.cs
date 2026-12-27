using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dificuldades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dificuldades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Regioes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Sigla = table.Column<string>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    ImagemUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regioes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Caminhadas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    DistanciaEmKm = table.Column<double>(type: "REAL", nullable: false),
                    ImagemCaminhadaUrl = table.Column<string>(type: "TEXT", nullable: true),
                    DificuldadeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RegiaoId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caminhadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Caminhadas_Dificuldades_DificuldadeId",
                        column: x => x.DificuldadeId,
                        principalTable: "Dificuldades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Caminhadas_Regioes_RegiaoId",
                        column: x => x.RegiaoId,
                        principalTable: "Regioes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Dificuldades",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "Fácil" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "Moderada" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "Difícil" }
                });

            migrationBuilder.InsertData(
                table: "Regioes",
                columns: new[] { "Id", "ImagemUrl", "Nome", "Sigla" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), null, "Otago", "OTA" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), null, "Canterbury", "CAN" }
                });

            migrationBuilder.InsertData(
                table: "Caminhadas",
                columns: new[] { "Id", "Descricao", "DificuldadeId", "DistanciaEmKm", "ImagemCaminhadaUrl", "Nome", "RegiaoId" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), "Trecho à beira do lago Hayes.", new Guid("10000000-0000-0000-0000-000000000001"), 3.2000000000000002, null, "Lake Hayes Walkway", new Guid("20000000-0000-0000-0000-000000000001") },
                    { new Guid("30000000-0000-0000-0000-000000000002"), "Travessia do vale com vista para o Aoraki.", new Guid("10000000-0000-0000-0000-000000000002"), 10.0, null, "Hooker Valley Track", new Guid("20000000-0000-0000-0000-000000000002") },
                    { new Guid("30000000-0000-0000-0000-000000000003"), "Subida com vista para o lago Wānaka.", new Guid("10000000-0000-0000-0000-000000000003"), 16.0, null, "Roys Peak Track", new Guid("20000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Caminhadas_DificuldadeId",
                table: "Caminhadas",
                column: "DificuldadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Caminhadas_RegiaoId",
                table: "Caminhadas",
                column: "RegiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Regioes_Sigla",
                table: "Regioes",
                column: "Sigla",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Caminhadas");

            migrationBuilder.DropTable(
                name: "Dificuldades");

            migrationBuilder.DropTable(
                name: "Regioes");
        }
    }
}
