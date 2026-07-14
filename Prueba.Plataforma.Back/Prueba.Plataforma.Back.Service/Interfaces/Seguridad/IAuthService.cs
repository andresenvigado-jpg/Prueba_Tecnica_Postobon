using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;

namespace Prueba.Plataforma.Back.Service.Interfaces.Seguridad
{
    public interface IAuthService
    {
        Task<TokenResultViewModel?> Login(LoginViewModel filtro);
    }
}