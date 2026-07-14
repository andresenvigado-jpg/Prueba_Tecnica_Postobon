using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;

namespace Prueba.Plataforma.Back.Service.Interfaces.Operacion
{
    public interface IEquipoService
    {
        Task<List<EquipoViewModel>> GetAll();
        Task<EquipoViewModel?> GetById(int id);
        Task<bool> ExisteNombre(string nombre);
        Task<bool> Save(EquipoViewModel entidad);
        Task<bool> Update(EquipoViewModel entidad);
        Task<bool> Inactivar(int id);
        Task<bool> Activar(int id);
    }
}
