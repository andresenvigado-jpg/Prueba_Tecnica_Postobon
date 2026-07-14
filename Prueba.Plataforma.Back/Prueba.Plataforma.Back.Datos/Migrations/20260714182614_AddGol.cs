using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prueba.Plataforma.Back.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AddGol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gol",
                schema: "Operacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartidoId = table.Column<int>(type: "int", nullable: false),
                    EquipoId = table.Column<int>(type: "int", nullable: false),
                    Minuto = table.Column<int>(type: "int", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_Gol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gol_Equipo_EquipoId",
                        column: x => x.EquipoId,
                        principalSchema: "Operacion",
                        principalTable: "Equipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Gol_Partido_PartidoId",
                        column: x => x.PartidoId,
                        principalSchema: "Operacion",
                        principalTable: "Partido",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gol_EquipoId",
                schema: "Operacion",
                table: "Gol",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Gol_PartidoId",
                schema: "Operacion",
                table: "Gol",
                column: "PartidoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gol",
                schema: "Operacion");
        }
    }
}
