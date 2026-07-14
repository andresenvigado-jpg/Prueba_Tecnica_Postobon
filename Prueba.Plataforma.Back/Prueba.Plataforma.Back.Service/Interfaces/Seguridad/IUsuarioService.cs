using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;

namespace Prueba.Plataforma.Back.Service.Interfaces.Seguridad
{
    public interface IUsuarioService
    {
        Task<List<UsuarioViewModel>> GetAll();
        Task<UsuarioViewModel?> GetByLogin(string usuarioLogin);
        Task<UsuarioViewModel?> ValidarCredenciales(string usuarioLogin, string pass);
        Task<bool> ExisteLogin(string usuarioLogin);
        Task<bool> Save(UsuarioViewModel entidad);
        Task<bool> Update(UsuarioViewModel entidad);
        Task<bool> CambiarPass(string usuarioLogin, string nuevaPass);
        Task<bool> Inactivar(string usuarioLogin);
        Task<bool> Activar(string usuarioLogin);
    }
}
