using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablaPartido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "partidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadioId = table.Column<int>(type: "int", nullable: false),
                    EquipoLocalId = table.Column<int>(type: "int", nullable: false),
                    EquipoVisitanteId = table.Column<int>(type: "int", nullable: false),
                    Grupo = table.Column<int>(type: "int", nullable: true),
                    Fase = table.Column<int>(type: "int", nullable: true),
                    Etiqueta = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    GolesLocal = table.Column<int>(type: "int", nullable: true),
                    GolesVisitante = table.Column<int>(type: "int", nullable: true),
                    DefinicionPenales = table.Column<bool>(type: "bit", nullable: false),
                    VencedorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_partidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_partidos_equipos_EquipoLocalId",
                        column: x => x.EquipoLocalId,
                        principalTable: "equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_partidos_equipos_EquipoVisitanteId",
                        column: x => x.EquipoVisitanteId,
                        principalTable: "equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_partidos_equipos_VencedorId",
                        column: x => x.VencedorId,
                        principalTable: "equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_partidos_estadios_EstadioId",
                        column: x => x.EstadioId,
                        principalTable: "estadios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_partidos_EquipoLocalId",
                table: "partidos",
                column: "EquipoLocalId");

            migrationBuilder.CreateIndex(
                name: "IX_partidos_EquipoVisitanteId",
                table: "partidos",
                column: "EquipoVisitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_partidos_EstadioId",
                table: "partidos",
                column: "EstadioId");

            migrationBuilder.CreateIndex(
                name: "IX_partidos_VencedorId",
                table: "partidos",
                column: "VencedorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "partidos");
        }
    }
}
