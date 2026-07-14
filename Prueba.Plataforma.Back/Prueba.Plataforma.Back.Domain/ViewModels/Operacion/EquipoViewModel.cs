namespace Prueba.Plataforma.Back.Domain.ViewModels.Operacion
{
    public class EquipoViewModel
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = default!;
        public string? Ciudad { get; set; }
        public string? EscudoUrl { get; set; }
        public bool Eliminado { get; set; }
    }
}
