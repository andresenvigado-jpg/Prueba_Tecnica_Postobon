using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;

namespace Prueba.Plataforma.Back.Service.Interfaces.Operacion
{
    public interface ITablaPosicionesService
    {
        Task<List<TablaPosicionesViewModel>> Calcular();
    }
}
