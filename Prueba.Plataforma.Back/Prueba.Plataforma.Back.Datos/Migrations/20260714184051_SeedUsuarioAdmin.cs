using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prueba.Plataforma.Back.Datos.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsuarioAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM [Seguridad].[Usuario] WHERE [UsuarioLogin] = 'admin')
                BEGIN
                    INSERT INTO [Seguridad].[Usuario]
                        ([UsuarioLogin], [Pass], [Documento], [Correo], [Id], [Eliminado], [FechaRegistro])
                    VALUES
                        ('admin', 'Admin2024*', '0000000000', 'admin@prueba.com', 1, 0, '2024-01-01T00:00:00.000')
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Seguridad",
                table: "Usuario",
                keyColumn: "UsuarioLogin",
                keyValue: "admin");
        }
    }
}
