using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Datos.Models.Operacion;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Operacion
{
    public class EquipoService : IEquipoService
    {
        private readonly PruebaDbContext _context;
        private readonly IMapper _mapper;

        public EquipoService(PruebaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EquipoViewModel>> GetAll()
        {
            return await _context.Equipo
                .AsNoTracking()
                .Where(x => !x.Eliminado)
                .OrderBy(x => x.Nombre)
                .ProjectTo<EquipoViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<EquipoViewModel?> GetById(int id)
        {
            return await _context.Equipo
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ProjectTo<EquipoViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteNombre(string nombre)
        {
            return await _context.Equipo.AnyAsync(x => x.Nombre == nombre && !x.Eliminado);
        }

        public async Task<bool> Save(EquipoViewModel entidad)
        {
            if (await ExisteNombre(entidad.Nombre)) return false;

            var model = _mapper.Map<Equipo>(entidad);
            model.FechaRegistro = DateTime.UtcNow;
            model.Eliminado = false;

            await _context.Equipo.AddAsync(model);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(EquipoViewModel entidad)
        {
            var entity = await _context.Equipo.FirstOrDefaultAsync(x => x.Id == entidad.Id);

            if (entity == null) return false;

            entity.Nombre = entidad.Nombre;
            entity.Ciudad = entidad.Ciudad;
            entity.EscudoUrl = entidad.EscudoUrl;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Inactivar(int id)
        {
            var entity = await _context.Equipo.FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null) return false;

            entity.Eliminado = true;
            entity.FechaEliminacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Activar(int id)
        {
            var entity = await _context.Equipo.FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null) return false;

            entity.Eliminado = false;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
