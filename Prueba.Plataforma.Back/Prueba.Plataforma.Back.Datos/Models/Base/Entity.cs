using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prueba.Plataforma.Back.Datos.Models.Base
{
    public class Entity
    {
        public int Id { get; set; }

        [Required]
        public bool Eliminado { get; set; } = false;
        public int? UsuarioRegistra { get; set; }
        public int? UsuarioModifica { get; set; }
        public int? UsuarioElimina { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime")]
        public DateTime? FechaUltimaModificacion { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? FechaEliminacion { get; set; }
    }
}
