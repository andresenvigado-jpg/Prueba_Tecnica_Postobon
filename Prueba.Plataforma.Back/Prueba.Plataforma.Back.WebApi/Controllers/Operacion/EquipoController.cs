using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prueba.Plataforma.Back.Domain.ViewModels.Operacion;
using Prueba.Plataforma.Back.Service.Interfaces.Operacion;

namespace Prueba.Plataforma.Back.WebApi.Controllers.Operacion
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EquipoController : ControllerBase
    {
        private readonly IEquipoService _equipoService;

        public EquipoController(IEquipoService equipoService)
        {
            _equipoService = equipoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _equipoService.GetAll());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var equipo = await _equipoService.GetById(id);
            return equipo == null ? NotFound() : Ok(equipo);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] EquipoViewModel entidad)
        {
            var ok = await _equipoService.Save(entidad);
            return ok ? Ok() : Conflict("Ya existe un equipo activo con ese nombre");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EquipoViewModel entidad)
        {
            var ok = await _equipoService.Update(entidad);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{id:int}/inactivar")]
        public async Task<IActionResult> Inactivar(int id)
        {
            var ok = await _equipoService.Inactivar(id);
            return ok ? Ok() : NotFound();
        }

        [HttpPatch("{id:int}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            var ok = await _equipoService.Activar(id);
            return ok ? Ok() : NotFound();
        }
    }
}
