using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class AgregarParametrosFixture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "parametrosFixture",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SemillaFixture = table.Column<int>(type: "int", nullable: false),
                    FechaInicioTorneo = table.Column<DateOnly>(type: "date", nullable: false),
                    MaxPartidosPorDia = table.Column<int>(type: "int", nullable: false),
                    SeparacionEntreFechas = table.Column<int>(type: "int", nullable: false),
                    MotorSimulacion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parametrosFixture", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "parametrosFixture");
        }
    }
}
