using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prueba.Plataforma.Back.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Operacion");

            migrationBuilder.CreateTable(
                name: "Equipo",
                schema: "Operacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EscudoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Eliminado = table.Column<bool>(type: "bit", nullable: false),
                    UsuarioRegistra = table.Column<int>(type: "int", nullable: true),
                    UsuarioModifica = table.Column<int>(type: "int", nullable: true),
                    UsuarioElimina = table.Column<int>(type: "int", nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime", nullable: false),
                    FechaUltimaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipo", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Equipo",
                schema: "Operacion");
        }
    }
}
