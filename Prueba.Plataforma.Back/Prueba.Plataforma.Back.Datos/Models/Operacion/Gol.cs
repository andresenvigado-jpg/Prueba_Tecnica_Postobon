using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prueba.Plataforma.Back.Datos.Models.Base;

namespace Prueba.Plataforma.Back.Datos.Models.Operacion
{
    [Table("Gol", Schema = "Operacion")]
    public class Gol : Entity
    {
        [Required]
        public int PartidoId { get; set; }

        [Required]
        public int EquipoId { get; set; }

        public int? Minuto { get; set; }

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        [ForeignKey(nameof(PartidoId))]
        public Partido Partido { get; set; } = default!;

        [ForeignKey(nameof(EquipoId))]
        public Equipo Equipo { get; set; } = default!;
    }
}
