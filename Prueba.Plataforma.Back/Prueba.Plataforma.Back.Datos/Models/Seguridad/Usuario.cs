using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prueba.Plataforma.Back.Datos.Models.Base;

namespace Prueba.Plataforma.Back.Datos.Models.Seguridad
{
    [Table("Usuario", Schema = "Seguridad")]
    public class Usuario : Entity
    {
        [Key]
        public string UsuarioLogin { get; set; } = default!;
        public string Pass { get; set; } = default!;
        public string Documento { get; set; } = default!;
        public string Correo { get; set; } = default!;
    }
}