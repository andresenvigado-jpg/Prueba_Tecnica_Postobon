namespace Prueba.Plataforma.Back.Domain.ViewModels.Seguridad
{
    public class LoginViewModel
    {
        public string Usuario { get; set; } = default!;
        public string Pass { get; set; } = default!;
    }

    public class UserTokenViewModel
    {
        public string UserName { get; set; } = default!;
        public string Documento { get; set; } = default!;
        public string Correo { get; set; } = default!;
    }

    public class TokenResultViewModel
    {
        public string Token { get; set; } = default!;
        public DateTime Expira { get; set; }
    }
}