using Prueba.Plataforma.Back.Datos.Models.Operacion;

namespace Prueba.Plataforma.Back.Tests.Helpers
{
    internal static class PartidoBuilder
    {
        public static Partido Jugado(int id, int localId, int visitanteId, int golesLocal, int golesVisitante) =>
            new()
            {
                Id = id,
                LocalTeamId = localId,
                VisitanteTeamId = visitanteId,
                LocalScore = golesLocal,
                VisitanteScore = golesVisitante,
                Estado = EstadoPartido.Jugado,
                Fecha = DateTime.UtcNow,
                FechaRegistro = DateTime.UtcNow,
                Eliminado = false
            };

        public static Partido Programado(int id, int localId, int visitanteId) =>
            new()
            {
                Id = id,
                LocalTeamId = localId,
                VisitanteTeamId = visitanteId,
                Estado = EstadoPartido.Programado,
                Fecha = DateTime.UtcNow.AddDays(7),
                FechaRegistro = DateTime.UtcNow,
                Eliminado = false
            };
    }
}
