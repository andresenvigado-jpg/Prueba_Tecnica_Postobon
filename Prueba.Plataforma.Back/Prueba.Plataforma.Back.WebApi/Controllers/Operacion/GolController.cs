using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Operacion
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GolController : ControllerBase
    {
        private readonly IGolService _golService;

        public GolController(IGolService golService)
        {
            _golService = golService;
        }

        [HttpGet("partido/{partidoId:int}")]
        public async Task<IActionResult> GetByPartido(int partidoId)
            => Ok(await _golService.GetByPartido(partidoId));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var gol = await _golService.GetById(id);
            return gol == null ? NotFound() : Ok(gol);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] GolViewModel entidad)
        {
            var (ok, error) = await _golService.Save(entidad);
            if (!ok) return error == null ? NotFound() : BadRequest(error);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] GolViewModel entidad)
        {
            var (ok, error) = await _golService.Update(entidad);
            if (!ok) return error == null ? NotFound() : BadRequest(error);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _golService.Delete(id);
            return ok ? Ok() : NotFound();
        }
    }
}
