using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Operacion
{
    public class PartidoService : IPartidoService
    {
        private readonly PruebaDbContext _context;
        private readonly IMapper _mapper;

        public PartidoService(PruebaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PartidoViewModel>> GetAll(PartidoFiltroViewModel? filtro = null)
        {
            var query = _context.Partido
                .AsNoTracking()
                .Include(x => x.LocalTeam)
                .Include(x => x.VisitanteTeam)
                .Where(x => !x.Eliminado);

            if (filtro != null)
            {
                if (filtro.EquipoId.HasValue)
                    query = query.Where(x =>
                        x.LocalTeamId == filtro.EquipoId.Value ||
                        x.VisitanteTeamId == filtro.EquipoId.Value);

                if (filtro.FechaDesde.HasValue)
                    query = query.Where(x => x.Fecha >= filtro.FechaDesde.Value);

                if (filtro.FechaHasta.HasValue)
                    query = query.Where(x => x.Fecha <= filtro.FechaHasta.Value.Date.AddDays(1).AddTicks(-1));

                if (!string.IsNullOrWhiteSpace(filtro.Estado))
                    query = query.Where(x => x.Estado == filtro.Estado);
            }

            return await query
                .OrderByDescending(x => x.Fecha)
                .ProjectTo<PartidoViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<PartidoViewModel?> GetById(int id)
        {
            return await _context.Partido
                .AsNoTracking()
                .Include(x => x.LocalTeam)
                .Include(x => x.VisitanteTeam)
                .Where(x => x.Id == id)
                .ProjectTo<PartidoViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<(bool ok, string? error)> Save(PartidoViewModel entidad)
        {
            if (entidad.LocalTeamId == entidad.VisitanteTeamId)
                return (false, "El equipo local y el visitante no pueden ser el mismo");

            if (!EstadoPartido.Todos.Contains(entidad.Estado))
                return (false, $"Estado inválido. Valores permitidos: {string.Join(", ", EstadoPartido.Todos)}");

            var model = _mapper.Map<Partido>(entidad);
            model.FechaRegistro = DateTime.UtcNow;
            model.Eliminado = false;

            await _context.Partido.AddAsync(model);
            return await _context.SaveChangesAsync() > 0
                ? (true, null)
                : (false, "No se pudo guardar el partido");
        }

        public async Task<(bool ok, string? error)> Update(PartidoViewModel entidad)
        {
            if (entidad.LocalTeamId == entidad.VisitanteTeamId)
                return (false, "El equipo local y el visitante no pueden ser el mismo");

            if (!EstadoPartido.Todos.Contains(entidad.Estado))
                return (false, $"Estado inválido. Valores permitidos: {string.Join(", ", EstadoPartido.Todos)}");

            var entity = await _context.Partido.FirstOrDefaultAsync(x => x.Id == entidad.Id);
            if (entity == null) return (false, null);

            entity.Fecha = entidad.Fecha;
            entity.LocalTeamId = entidad.LocalTeamId;
            entity.VisitanteTeamId = entidad.VisitanteTeamId;
            entity.LocalScore = entidad.LocalScore;
            entity.VisitanteScore = entidad.VisitanteScore;
            entity.Estado = entidad.Estado;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0
                ? (true, null)
                : (false, "No se pudo actualizar el partido");
        }

        public async Task<(bool ok, string? error)> RegistrarResultado(int id, int localScore, int visitanteScore)
        {
            var entity = await _context.Partido.FirstOrDefaultAsync(x => x.Id == id && !x.Eliminado);

            if (entity == null) return (false, null);

            if (entity.Estado == EstadoPartido.Cancelado)
                return (false, "No se puede registrar resultado de un partido cancelado");

            if (entity.Estado == EstadoPartido.Suspendido)
                return (false, "No se puede registrar resultado de un partido suspendido");

            entity.LocalScore = localScore;
            entity.VisitanteScore = visitanteScore;
            entity.Estado = EstadoPartido.Jugado;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0
                ? (true, null)
                : (false, "No se pudo registrar el resultado");
        }

        public async Task<bool> Inactivar(int id)
        {
            var entity = await _context.Partido.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return false;

            entity.Eliminado = true;
            entity.FechaEliminacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Activar(int id)
        {
            var entity = await _context.Partido.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return false;

            entity.Eliminado = false;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
