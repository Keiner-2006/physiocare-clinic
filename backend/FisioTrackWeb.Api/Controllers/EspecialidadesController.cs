using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Application.UseCases.Especialidades;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EspecialidadesController : ControllerBase
    {
        private readonly IGetAllEspecialidadesUseCase _getAllEspecialidadesUseCase;
        private readonly ICreateEspecialidadUseCase _createEspecialidadUseCase;
        private readonly IEspecialidadRepository _especialidadRepository;

        public EspecialidadesController(
            IGetAllEspecialidadesUseCase getAllEspecialidadesUseCase,
            ICreateEspecialidadUseCase createEspecialidadUseCase,
            IEspecialidadRepository especialidadRepository)
        {
            _getAllEspecialidadesUseCase = getAllEspecialidadesUseCase;
            _createEspecialidadUseCase = createEspecialidadUseCase;
            _especialidadRepository = especialidadRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EspecialidadDto>>> GetEspecialidades()
        {
            var especialidades = await _getAllEspecialidadesUseCase.ExecuteAsync();
            return Ok(especialidades);
        }

        [HttpPost]
        public async Task<ActionResult<EspecialidadDto>> Create([FromBody] CreateEspecialidadDto dto)
        {
            var result = await _createEspecialidadUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetEspecialidades), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateEspecialidadDto dto)
        {
            var existing = await _especialidadRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.NombreEspecialidad = dto.NombreEspecialidad;
            existing.Descripcion = dto.Descripcion;

            await _especialidadRepository.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _especialidadRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _especialidadRepository.DeleteAsync(existing);
            return NoContent();
        }
    }
}
