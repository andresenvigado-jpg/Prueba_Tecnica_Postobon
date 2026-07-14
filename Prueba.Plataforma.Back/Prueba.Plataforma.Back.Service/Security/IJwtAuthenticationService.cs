using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;

namespace Prueba.Plataforma.Back.Service.Security
{
    public interface IJwtAuthenticationService
    {
        (string Token, DateTime Expira) Authenticate(UserTokenViewModel usuario);
    }
}
