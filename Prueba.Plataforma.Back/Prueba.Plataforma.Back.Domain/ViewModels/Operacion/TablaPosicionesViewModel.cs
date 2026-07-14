namespace Prueba.Plataforma.Back.Domain.ViewModels.Operacion
{
    public class TablaPosicionesViewModel
    {
        public int Pos { get; set; }
        public int EquipoId { get; set; }
        public string Equipo { get; set; } = default!;
        public string? EscudoUrl { get; set; }
        public int PJ { get; set; }
        public int PG { get; set; }
        public int PE { get; set; }
        public int PP { get; set; }
        public int GF { get; set; }
        public int GC { get; set; }
        public int DG { get; set; }
        public int PTS { get; set; }
    }
}
