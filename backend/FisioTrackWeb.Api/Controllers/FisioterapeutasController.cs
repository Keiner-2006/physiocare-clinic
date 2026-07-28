using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FisioterapeutasController : ControllerBase
    {
        private readonly IGetAllFisioterapeutasUseCase _getAllFisioterapeutasUseCase;
        private readonly IGetFisioterapeutaByIdUseCase _getFisioterapeutaByIdUseCase;
        private readonly ICreateFisioterapeutaUseCase _createFisioterapeutaUseCase;
        private readonly IFisioterapeutaRepository _fisioterapeutaRepository;

        public FisioterapeutasController(
            IGetAllFisioterapeutasUseCase getAllFisioterapeutasUseCase,
            IGetFisioterapeutaByIdUseCase getFisioterapeutaByIdUseCase,
            ICreateFisioterapeutaUseCase createFisioterapeutaUseCase,
            IFisioterapeutaRepository fisioterapeutaRepository)
        {
            _getAllFisioterapeutasUseCase = getAllFisioterapeutasUseCase;
            _getFisioterapeutaByIdUseCase = getFisioterapeutaByIdUseCase;
            _createFisioterapeutaUseCase = createFisioterapeutaUseCase;
            _fisioterapeutaRepository = fisioterapeutaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FisioterapeutaDto>>> GetFisioterapeutas()
        {
            var fisioterapeutas = await _getAllFisioterapeutasUseCase.ExecuteAsync();
            return Ok(fisioterapeutas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FisioterapeutaDto>> GetFisioterapeuta(int id)
        {
            var f = await _getFisioterapeutaByIdUseCase.ExecuteAsync(id);
            if (f == null) return NotFound();
            return Ok(f);
        }

        [HttpPost]
        public async Task<ActionResult<FisioterapeutaDto>> Create([FromBody] CreateFisioterapeutaDto dto)
        {
            var result = await _createFisioterapeutaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetFisioterapeuta), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateFisioterapeutaDto dto)
        {
            var existing = await _fisioterapeutaRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Primer_Nombre = dto.Primer_Nombre;
            existing.Segundo_Nombre = dto.Segundo_Nombre;
            existing.Primer_Apellido = dto.Primer_Apellido;
            existing.Segundo_Apellido = dto.Segundo_Apellido;
            existing.Telefono = dto.Telefono;
            existing.CorreoElectronico = dto.CorreoElectronico;

            await _fisioterapeutaRepository.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _fisioterapeutaRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _fisioterapeutaRepository.DeleteAsync(existing);
            return NoContent();
        }
    }
}
