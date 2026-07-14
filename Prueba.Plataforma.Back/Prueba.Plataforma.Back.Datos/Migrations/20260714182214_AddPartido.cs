using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prueba.Plataforma.Back.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AddPartido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Partido",
                schema: "Operacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false),
                    LocalTeamId = table.Column<int>(type: "int", nullable: false),
                    VisitanteTeamId = table.Column<int>(type: "int", nullable: false),
                    LocalScore = table.Column<int>(type: "int", nullable: true),
                    VisitanteScore = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("PK_Partido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Partido_Equipo_LocalTeamId",
                        column: x => x.LocalTeamId,
                        principalSchema: "Operacion",
                        principalTable: "Equipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Partido_Equipo_VisitanteTeamId",
                        column: x => x.VisitanteTeamId,
                        principalSchema: "Operacion",
                        principalTable: "Equipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Partido_LocalTeamId",
                schema: "Operacion",
                table: "Partido",
                column: "LocalTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Partido_VisitanteTeamId",
                schema: "Operacion",
                table: "Partido",
                column: "VisitanteTeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Partido",
                schema: "Operacion");
        }
    }
}
