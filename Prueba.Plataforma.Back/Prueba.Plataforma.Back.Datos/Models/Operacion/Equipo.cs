using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prueba.Plataforma.Back.Datos.Models.Base;

namespace Prueba.Plataforma.Back.Datos.Models.Operacion
{
    [Table("Equipo", Schema = "Operacion")]
    public class Equipo : Entity
    {
        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = default!;

        [MaxLength(100)]
        public string? Ciudad { get; set; }

        [MaxLength(500)]
        public string? EscudoUrl { get; set; }
    }
}
