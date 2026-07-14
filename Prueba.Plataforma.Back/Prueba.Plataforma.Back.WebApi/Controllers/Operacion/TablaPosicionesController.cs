using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Operacion
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TablaPosicionesController : ControllerBase
    {
        private readonly ITablaPosicionesService _tablaPosicionesService;

        public TablaPosicionesController(ITablaPosicionesService tablaPosicionesService)
        {
            _tablaPosicionesService = tablaPosicionesService;
        }

        [HttpGet]
        public async Task<IActionResult> Calcular()
            => Ok(await _tablaPosicionesService.Calcular());
    }
}
