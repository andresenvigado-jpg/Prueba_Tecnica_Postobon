namespace Prueba.Plataforma.Back.Domain.ViewModels.Seguridad
{
    public class UsuarioViewModel
    {
        public int Id { get; set; }
        public string UsuarioLogin { get; set; } = default!;
        public string? Pass { get; set; }
        public string Documento { get; set; } = default!;
        public string Correo { get; set; } = default!;
        public bool Eliminado { get; set; }
    }
}