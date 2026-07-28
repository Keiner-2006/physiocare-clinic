using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Application.UseCases.Diagnostico;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosticoController : ControllerBase
    {
        private readonly ICreateDiagnosticoUseCase _createDiagnosticoUseCase;
        private readonly IConfirmarDiagnosticoUseCase _confirmarDiagnosticoUseCase;
        private readonly IGetDiagnosticosByPacienteUseCase _getDiagnosticosByPacienteUseCase;
        private readonly IGetUltimoDiagnosticoUseCase _getUltimoDiagnosticoUseCase;
        private readonly IDiagnosticoRepository _diagnosticoRepository;

        public DiagnosticoController(
            ICreateDiagnosticoUseCase createDiagnosticoUseCase,
            IConfirmarDiagnosticoUseCase confirmarDiagnosticoUseCase,
            IGetDiagnosticosByPacienteUseCase getDiagnosticosByPacienteUseCase,
            IGetUltimoDiagnosticoUseCase getUltimoDiagnosticoUseCase,
            IDiagnosticoRepository diagnosticoRepository)
        {
            _createDiagnosticoUseCase = createDiagnosticoUseCase;
            _confirmarDiagnosticoUseCase = confirmarDiagnosticoUseCase;
            _getDiagnosticosByPacienteUseCase = getDiagnosticosByPacienteUseCase;
            _getUltimoDiagnosticoUseCase = getUltimoDiagnosticoUseCase;
            _diagnosticoRepository = diagnosticoRepository;
        }

        [HttpGet("paciente/{pacienteId}")]
        public async Task<ActionResult<IEnumerable<DiagnosticoDto>>> GetDiagnosticosByPaciente(int pacienteId)
        {
            var diagnosticos = await _getDiagnosticosByPacienteUseCase.ExecuteAsync(pacienteId);
            return Ok(diagnosticos);
        }

        [HttpGet("paciente/{pacienteId}/ultimo")]
        public async Task<ActionResult<DiagnosticoDto>> GetUltimoDiagnostico(int pacienteId)
        {
            var diagnostico = await _getUltimoDiagnosticoUseCase.ExecuteAsync(pacienteId);
            if (diagnostico == null)
            {
                return NotFound(new { message = "No se encontró ningún diagnóstico para este paciente" });
            }
            return Ok(diagnostico);
        }

        [HttpPost]
        public async Task<ActionResult<DiagnosticoDto>> CreateDiagnostico(CreateDiagnosticoDto dto)
        {
            try
            {
                var created = await _createDiagnosticoUseCase.ExecuteAsync(dto);
                return CreatedAtAction(nameof(GetUltimoDiagnostico), new { pacienteId = created.PacienteId }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("confirmar")]
        public async Task<ActionResult<DiagnosticoDto>> ConfirmarDiagnostico(ConfirmarDiagnosticoDto dto)
        {
            try
            {
                var updated = await _confirmarDiagnosticoUseCase.ExecuteAsync(dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DiagnosticoDto>> GetById(int id)
        {
            var diagnostico = await _diagnosticoRepository.GetByIdAsync(id);
            if (diagnostico == null) return NotFound();

            return Ok(new DiagnosticoDto
            {
                Id = diagnostico.Id,
                PacienteId = diagnostico.PacienteId,
                Tipo = diagnostico.Tipo,
                DescripcionPresuntiva = diagnostico.DescripcionPresuntiva,
                DescripcionConfirmada = diagnostico.DescripcionConfirmada,
                CodigoCIE10 = diagnostico.CodigoCIE10,
                EstaActivo = diagnostico.EstaActivo,
                FechaRegistro = diagnostico.FechaRegistro,
                FechaConfirmacion = diagnostico.FechaConfirmacion,
                Observaciones = diagnostico.Observaciones
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DiagnosticoDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var existing = await _diagnosticoRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.DescripcionPresuntiva = dto.DescripcionPresuntiva;
            existing.DescripcionConfirmada = dto.DescripcionConfirmada;
            existing.CodigoCIE10 = dto.CodigoCIE10;
            existing.Observaciones = dto.Observaciones;

            await _diagnosticoRepository.UpdateAsync(existing);
            return NoContent();
        }
    }
}
