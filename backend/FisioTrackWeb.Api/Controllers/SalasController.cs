using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalasController : ControllerBase
    {
        private readonly ISalaRepository _salaRepository;

        public SalasController(ISalaRepository salaRepository)
        {
            _salaRepository = salaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var salas = await _salaRepository.GetAllAsync();
            return Ok(salas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sala = await _salaRepository.GetByIdAsync(id);
            if (sala == null)
            {
                return NotFound();
            }
            return Ok(sala);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Sala sala)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var salaCreada = await _salaRepository.AddAsync(sala);
            return CreatedAtAction(nameof(GetById), new { id = salaCreada.Id }, salaCreada);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Sala sala)
        {
            if (id != sala.Id || !ModelState.IsValid)
            {
                return BadRequest();
            }

            var existingSala = await _salaRepository.GetByIdAsync(id);
            if (existingSala == null)
            {
                return NotFound();
            }

            existingSala.Nombre = sala.Nombre;
            existingSala.Tipo = sala.Tipo;
            existingSala.Estado = sala.Estado;
            existingSala.Ubicacion = sala.Ubicacion;

            await _salaRepository.UpdateAsync(existingSala);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sala = await _salaRepository.GetByIdAsync(id);
            if (sala == null)
            {
                return NotFound();
            }

            await _salaRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
