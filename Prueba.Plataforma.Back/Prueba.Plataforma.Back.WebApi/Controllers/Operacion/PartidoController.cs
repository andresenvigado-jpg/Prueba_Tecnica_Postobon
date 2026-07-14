using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Operacion
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PartidoController : ControllerBase
    {
        private readonly IPartidoService _partidoService;

        public PartidoController(IPartidoService partidoService)
        {
            _partidoService = partidoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? equipoId,
            [FromQuery] DateTime? fechaDesde,
            [FromQuery] DateTime? fechaHasta,
            [FromQuery] string? estado)
        {
            var filtro = new PartidoFiltroViewModel
            {
                EquipoId = equipoId,
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta,
                Estado = estado
            };
            return Ok(await _partidoService.GetAll(filtro));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var partido = await _partidoService.GetById(id);
            return partido == null ? NotFound() : Ok(partido);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] PartidoViewModel entidad)
        {
            var (ok, error) = await _partidoService.Save(entidad);
            if (!ok) return error == null ? NotFound() : BadRequest(error);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] PartidoViewModel entidad)
        {
            var (ok, error) = await _partidoService.Update(entidad);
            if (!ok) return error == null ? NotFound() : BadRequest(error);
            return Ok();
        }

        [HttpPatch("{id:int}/resultado")]
        public async Task<IActionResult> RegistrarResultado(int id, [FromBody] ResultadoViewModel resultado)
        {
            var (ok, error) = await _partidoService.RegistrarResultado(id, resultado.LocalScore, resultado.VisitanteScore);
            if (!ok) return error == null ? NotFound() : BadRequest(error);
            return Ok();
        }

        [HttpPatch("{id:int}/inactivar")]
        public async Task<IActionResult> Inactivar(int id)
        {
            var ok = await _partidoService.Inactivar(id);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{id:int}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            var ok = await _partidoService.Activar(id);
            return ok ? Ok() : NotFound();
        }
    }
}
