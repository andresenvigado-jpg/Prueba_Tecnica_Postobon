using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;
using Prueba.Plataforma.Back.Service.Interfaces.Seguridad;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Seguridad
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _usuarioService.GetAll());

        [HttpGet("{usuarioLogin}")]
        public async Task<IActionResult> GetByLogin(string usuarioLogin)
        {
            var usuario = await _usuarioService.GetByLogin(usuarioLogin);
            return usuario == null ? NotFound() : Ok(usuario);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UsuarioViewModel entidad)
        {
            var ok = await _usuarioService.Save(entidad);
            return ok ? Ok() : Conflict("El usuario ya existe");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UsuarioViewModel entidad)
        {
            var ok = await _usuarioService.Update(entidad);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{usuarioLogin}/pass")]
        public async Task<IActionResult> CambiarPass(string usuarioLogin, [FromBody] string nuevaPass)
        {
            var ok = await _usuarioService.CambiarPass(usuarioLogin, nuevaPass);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{usuarioLogin}/inactivar")]
        public async Task<IActionResult> Inactivar(string usuarioLogin)
        {
            var ok = await _usuarioService.Inactivar(usuarioLogin);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{usuarioLogin}/activar")]
        public async Task<IActionResult> Activar(string usuarioLogin)
        {
            var ok = await _usuarioService.Activar(usuarioLogin);
            return ok ? Ok() : NotFound();
        }
    }
}