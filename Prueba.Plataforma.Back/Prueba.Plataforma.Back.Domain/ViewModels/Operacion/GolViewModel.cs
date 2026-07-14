namespace Prueba.Plataforma.Back.Domain.ViewModels.Operacion
{
    public class GolViewModel
    {
        public int? Id { get; set; }
        public int PartidoId { get; set; }
        public int EquipoId { get; set; }
        public int? Minuto { get; set; }
        public string? Descripcion { get; set; }

        // Solo lectura
        public string? EquipoNombre { get; set; }
    }

    public class ResultadoViewModel
    {
        public int LocalScore { get; set; }
        public int VisitanteScore { get; set; }
    }
}
