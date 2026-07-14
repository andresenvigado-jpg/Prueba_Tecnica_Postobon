using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Prueba.Plataforma.Back.Datos.Models.Base;

namespace Prueba.Plataforma.Back.Datos.Models.Operacion
{
    [Table("Partido", Schema = "Operacion")]
    public class Partido : Entity
    {
        [Required]
        [Column(TypeName = "datetime")]
        public DateTime Fecha { get; set; }

        [Required]
        public int LocalTeamId { get; set; }

        [Required]
        public int VisitanteTeamId { get; set; }

        public int? LocalScore { get; set; }

        public int? VisitanteScore { get; set; }

        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = EstadoPartido.Programado;

        [ForeignKey(nameof(LocalTeamId))]
        public Equipo LocalTeam { get; set; } = default!;

        [ForeignKey(nameof(VisitanteTeamId))]
        public Equipo VisitanteTeam { get; set; } = default!;
    }

    public static class EstadoPartido
    {
        public const string Programado = "programado";
        public const string Jugado = "jugado";
        public const string Suspendido = "suspendido";
        public const string Cancelado = "cancelado";

        public static readonly IReadOnlyList<string> Todos =
            [Programado, Jugado, Suspendido, Cancelado];
    }
}
