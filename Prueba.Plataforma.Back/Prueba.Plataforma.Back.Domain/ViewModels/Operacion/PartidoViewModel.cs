namespace Prueba.Plataforma.Back.Domain.ViewModels.Operacion
{
    public class PartidoViewModel
    {
        public int? Id { get; set; }
        public DateTime Fecha { get; set; }
        public int LocalTeamId { get; set; }
        public int VisitanteTeamId { get; set; }
        public int? LocalScore { get; set; }
        public int? VisitanteScore { get; set; }
        public string Estado { get; set; } = default!;
        public bool Eliminado { get; set; }

        // Solo lectura: nombres de los equipos
        public string? LocalTeamNombre { get; set; }
        public string? VisitanteTeamNombre { get; set; }
    }
}
