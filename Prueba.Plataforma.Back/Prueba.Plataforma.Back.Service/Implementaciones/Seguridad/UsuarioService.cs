using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Prueba.Plataforma.Back.Datos.Context;
using Prueba.Plataforma.Back.Datos.Models.Seguridad;
using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;
using Prueba.Plataforma.Back.Service.Interfaces.Seguridad;

namespace Prueba.Plataforma.Back.Service.Implementaciones.Seguridad
{
    public class UsuarioService : IUsuarioService
    {
        private readonly PruebaDbContext _context;
        private readonly IMapper _mapper;

        public UsuarioService(PruebaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<UsuarioViewModel>> GetAll()
        {
            return await _context.Usuario
                .AsNoTracking()
                .Where(x => !x.Eliminado)
                .OrderBy(x => x.UsuarioLogin)
                .ProjectTo<UsuarioViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<UsuarioViewModel?> GetByLogin(string usuarioLogin)
        {
            return await _context.Usuario
                .AsNoTracking()
                .Where(x => x.UsuarioLogin == usuarioLogin)
                .ProjectTo<UsuarioViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<UsuarioViewModel?> ValidarCredenciales(string usuarioLogin, string pass)
        {
            var usuario = await _context.Usuario
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UsuarioLogin == usuarioLogin && !x.Eliminado);

            if (usuario == null) return null;
            if (usuario.Pass != pass) return null;

            return _mapper.Map<UsuarioViewModel>(usuario);
        }

        public async Task<bool> ExisteLogin(string usuarioLogin)
        {
            return await _context.Usuario.AnyAsync(x => x.UsuarioLogin == usuarioLogin);
        }

        public async Task<bool> Save(UsuarioViewModel entidad)
        {
            if (await ExisteLogin(entidad.UsuarioLogin)) return false;

            var model = _mapper.Map<Usuario>(entidad);
            model.Pass = entidad.Pass!;
            model.FechaRegistro = DateTime.UtcNow;
            model.Eliminado = false;

            await _context.Usuario.AddAsync(model);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Update(UsuarioViewModel entidad)
        {
            var entity = await _context.Usuario
                .FirstOrDefaultAsync(x => x.UsuarioLogin == entidad.UsuarioLogin);

            if (entity == null) return false;

            entity.Documento = entidad.Documento;
            entity.Correo = entidad.Correo;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CambiarPass(string usuarioLogin, string nuevaPass)
        {
            var entity = await _context.Usuario
                .FirstOrDefaultAsync(x => x.UsuarioLogin == usuarioLogin);

            if (entity == null) return false;

            entity.Pass = nuevaPass;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Inactivar(string usuarioLogin)
        {
            var entity = await _context.Usuario
                .FirstOrDefaultAsync(x => x.UsuarioLogin == usuarioLogin);

            if (entity == null) return false;

            entity.Eliminado = true;
            entity.FechaEliminacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Activar(string usuarioLogin)
        {
            var entity = await _context.Usuario
                .FirstOrDefaultAsync(x => x.UsuarioLogin == usuarioLogin);

            if (entity == null) return false;

            entity.Eliminado = false;
            entity.FechaUltimaModificacion = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}