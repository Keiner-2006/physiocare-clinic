using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitasController : ControllerBase
    {
        private readonly IGetAllCitasUseCase _getAllCitasUseCase;
        private readonly ICreateCitaUseCase _createCitaUseCase;
        private readonly IGetCitaByIdUseCase _getCitaByIdUseCase;
        private readonly IUpdateCitaStatusUseCase _updateCitaStatusUseCase;
        private readonly IUpdateDiagnosticoUseCase _updateDiagnosticoUseCase;
        private readonly ICitaRecursosService _citaRecursosService;
        private readonly ICitaRepository _citaRepository;

        public CitasController(
            IGetAllCitasUseCase getAllCitasUseCase,
            ICreateCitaUseCase createCitaUseCase,
            IGetCitaByIdUseCase getCitaByIdUseCase,
            IUpdateCitaStatusUseCase updateCitaStatusUseCase,
            IUpdateDiagnosticoUseCase updateDiagnosticoUseCase,
            ICitaRecursosService citaRecursosService,
            ICitaRepository citaRepository)
        {
            _getAllCitasUseCase = getAllCitasUseCase;
            _createCitaUseCase = createCitaUseCase;
            _getCitaByIdUseCase = getCitaByIdUseCase;
            _updateCitaStatusUseCase = updateCitaStatusUseCase;
            _updateDiagnosticoUseCase = updateDiagnosticoUseCase;
            _citaRecursosService = citaRecursosService;
            _citaRepository = citaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CitaDto>>> GetCitas()
        {
            var citas = await _getAllCitasUseCase.ExecuteAsync();
            return Ok(citas);
        }

        [HttpPost]
        public async Task<ActionResult<CitaDto>> PostCita(CreateCitaDto dto)
        {
            try
            {
                var createdCita = await _createCitaUseCase.ExecuteAsync(dto);
                return CreatedAtAction(nameof(GetCita), new { id = createdCita.Id }, createdCita);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CitaDto>> GetCita(int id)
        {
            var cita = await _getCitaByIdUseCase.ExecuteAsync(id);
            if (cita == null) return NotFound();
            return Ok(cita);
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<CitaDto>> UpdateStatus(int id, UpdateCitaStatusDto dto)
        {
            var updated = await _updateCitaStatusUseCase.ExecuteAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPut("{id}/diagnostico")]
        public async Task<ActionResult<CitaDto>> UpdateDiagnostico(int id, UpdateDiagnosticoDto dto)
        {
            var updated = await _updateDiagnosticoUseCase.ExecuteAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // Endpoints para gestionar recursos planificados en citas

        [HttpGet("{id}/recursos")]
        public async Task<ActionResult<IEnumerable<RecursoPlanificadoDto>>> GetRecursosPlanificados(int id)
        {
            try
            {
                var recursos = await _citaRecursosService.GetRecursosByCitaAsync(id);
                return Ok(recursos);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/recursos")]
        public async Task<ActionResult<RecursoPlanificadoDto>> AddRecursoPlanificado(int id, CreateRecursoPlanificadoDto dto)
        {
            try
            {
                var recurso = await _citaRecursosService.AddRecursoToCitaAsync(id, dto);
                return Ok(recurso);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{citaId}/recursos/{recursoId}")]
        public async Task<ActionResult<RecursoPlanificadoDto>> UpdateRecursoPlanificado(int citaId, int recursoId, UpdateRecursoPlanificadoDto dto)
        {
            try
            {
                var recurso = await _citaRecursosService.UpdateRecursoPlanificadoAsync(recursoId, dto);
                return Ok(recurso);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{citaId}/recursos/{recursoId}")]
        public async Task<ActionResult> DeleteRecursoPlanificado(int citaId, int recursoId)
        {
            try
            {
                await _citaRecursosService.DeleteRecursoPlanificadoAsync(recursoId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cita = await _citaRepository.GetByIdAsync(id);
            if (cita == null) return NotFound();

            await _citaRepository.DeleteAsync(cita);
            return NoContent();
        }
    }
}
