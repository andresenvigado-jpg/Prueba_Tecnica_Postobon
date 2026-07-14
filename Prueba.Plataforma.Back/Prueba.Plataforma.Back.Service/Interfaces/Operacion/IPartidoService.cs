using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;

namespace Prueba.Plataforma.Back.Service.Interfaces.Operacion
{
    public interface IPartidoService
    {
        Task<List<PartidoViewModel>> GetAll(PartidoFiltroViewModel? filtro = null);
        Task<PartidoViewModel?> GetById(int id);
        Task<(bool ok, string? error)> Save(PartidoViewModel entidad);
        Task<(bool ok, string? error)> Update(PartidoViewModel entidad);
        Task<(bool ok, string? error)> RegistrarResultado(int id, int localScore, int visitanteScore);
        Task<bool> Inactivar(int id);
        Task<bool> Activar(int id);
    }
}
