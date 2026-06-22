using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTarjetasPartido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AmarillasLocal",
                table: "partidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AmarillasVisitante",
                table: "partidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RojasLocal",
                table: "partidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RojasVisitante",
                table: "partidos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmarillasLocal",
                table: "partidos");

            migrationBuilder.DropColumn(
                name: "AmarillasVisitante",
                table: "partidos");

            migrationBuilder.DropColumn(
                name: "RojasLocal",
                table: "partidos");

            migrationBuilder.DropColumn(
                name: "RojasVisitante",
                table: "partidos");
        }
    }
}
