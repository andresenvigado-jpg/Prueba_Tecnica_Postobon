using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;

namespace Prueba.Plataforma.Back.Service.Interfaces.Operacion
{
    public interface IGolService
    {
        Task<List<GolViewModel>> GetByPartido(int partidoId);
        Task<GolViewModel?> GetById(int id);
        Task<(bool ok, string? error)> Save(GolViewModel entidad);
        Task<(bool ok, string? error)> Update(GolViewModel entidad);
        Task<bool> Delete(int id);
    }
}
