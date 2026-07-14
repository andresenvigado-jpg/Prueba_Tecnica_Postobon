using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Operacion
{
    public class GolService : IGolService
    {
        private readonly PruebaDbContext _context;
        private readonly IMapper _mapper;

        public GolService(PruebaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GolViewModel>> GetByPartido(int partidoId)
        {
            return await _context.Gol
                .AsNoTracking()
                .Include(x => x.Equipo)
                .Where(x => x.PartidoId == partidoId && !x.Eliminado)
                .OrderBy(x => x.Minuto)
                .ProjectTo<GolViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<GolViewModel?> GetById(int id)
        {
            return await _context.Gol
                .AsNoTracking()
                .Include(x => x.Equipo)
                .Where(x => x.Id == id)
                .ProjectTo<GolViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<(bool ok, string? error)> Save(GolViewModel entidad)
        {
            var partido = await _context.Partido
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == entidad.PartidoId && !x.Eliminado);

            if (partido == null)
                return (false, "Partido no encontrado");

            if (partido.Estado == EstadoPartido.Cancelado)
                return (false, "No se pueden registrar goles en un partido cancelado");

            // El equipo debe ser local o visitante del partido
            if (entidad.EquipoId != partido.LocalTeamId && entidad.EquipoId != partido.VisitanteTeamId)
                return (false, "El equipo no participa en este partido");

            var model = _mapper.Map<Gol>(entidad);
            model.FechaRegistro = DateTime.UtcNow;
            model.Eliminado = false;

            await _context.Gol.AddAsync(model);
            return await _context.SaveChangesAsync() > 0
                ? (true, null)
                : (false, "No se pudo guardar el gol");
        }

        public async Task<(bool ok, string? error)> Update(GolViewModel entidad)
        {
            var entity = await _context.Gol
                .Include(x => x.Partido)
                .FirstOrDefaultAsync(x => x.Id == entidad.Id);

            if (entity == null) return (false, null);

            if (entity.Partido.Estado == EstadoPartido.Cancelado)
                return (false, "No se pueden modificar goles de un partido cancelado");

            if (entidad.EquipoId != entity.Partido.LocalTeamId && entidad.EquipoId != entity.Partido.VisitanteTeamId)
                return (false, "El equipo no participa en este partido");

            entity.EquipoId = entidad.EquipoId;
            entity.Minuto = entidad.Minuto;
            entity.Descripcion = entidad.Descripcion;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0
                ? (true, null)
                : (false, "No se pudo actualizar el gol");
        }

        public async Task<bool> Delete(int id)
        {
            var entity = await _context.Gol.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return false;

            entity.Eliminado = true;
            entity.FechaEliminacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
