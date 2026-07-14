namespace Prueba.Plataforma.Back.Domain.ViewModels.Operacion
{
    public class PartidoFiltroViewModel
    {
        /// <summary>Filtra partidos donde el equipo participa como local o visitante.</summary>
        public int? EquipoId { get; set; }

        /// <summary>Fecha mínima (inclusive) del partido.</summary>
        public DateTime? FechaDesde { get; set; }

        /// <summary>Fecha máxima (inclusive) del partido.</summary>
        public DateTime? FechaHasta { get; set; }

        /// <summary>Estado del partido: programado, jugado, suspendido, cancelado.</summary>
        public string? Estado { get; set; }
    }
}
