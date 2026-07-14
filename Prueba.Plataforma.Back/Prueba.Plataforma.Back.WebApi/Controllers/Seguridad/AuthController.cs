using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Domain.ViewModels.Seguridad;
using Prueba.Plataforma.Back.Service.Interfaces.Seguridad;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Seguridad
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro.Usuario))
                return BadRequest("Usuario requerido");

            if (string.IsNullOrWhiteSpace(filtro.Pass))
                return BadRequest("Contraseña requerida");

            var resultado = await _authService.Login(filtro);

            if (resultado == null)
                return Unauthorized("Credenciales inválidas");

            return Ok(resultado);
        }
    }
}
