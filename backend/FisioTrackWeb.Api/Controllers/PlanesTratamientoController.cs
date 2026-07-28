using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Domain.Ports;
using AutoMapper;
using System.Security.Claims;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanesTratamientoController : ControllerBase
    {
        private readonly ICreatePlanTratamientoUseCase _createPlanTratamientoUseCase;
        private readonly IUpdatePlanTratamientoUseCase _updatePlanTratamientoUseCase;
        private readonly IGetPlanesByPacienteUseCase _getPlanesByPacienteUseCase;
        private readonly IGetPlanesParaReevaluacionUseCase _getPlanesParaReevaluacionUseCase;
        private readonly IGetPlanesByFisioterapeutaUseCase _getPlanesByFisioterapeutaUseCase;
        private readonly IPlanTratamientoRepository _planRepository;
        private readonly IMapper _mapper;

        public PlanesTratamientoController(
            ICreatePlanTratamientoUseCase createPlanTratamientoUseCase,
            IUpdatePlanTratamientoUseCase updatePlanTratamientoUseCase,
            IGetPlanesByPacienteUseCase getPlanesByPacienteUseCase,
            IGetPlanesParaReevaluacionUseCase getPlanesParaReevaluacionUseCase,
            IGetPlanesByFisioterapeutaUseCase getPlanesByFisioterapeutaUseCase,
            IPlanTratamientoRepository planRepository,
            IMapper mapper)
        {
            _createPlanTratamientoUseCase = createPlanTratamientoUseCase;
            _updatePlanTratamientoUseCase = updatePlanTratamientoUseCase;
            _getPlanesByPacienteUseCase = getPlanesByPacienteUseCase;
            _getPlanesParaReevaluacionUseCase = getPlanesParaReevaluacionUseCase;
            _getPlanesByFisioterapeutaUseCase = getPlanesByFisioterapeutaUseCase;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetAll()
        {
            var planes = await _planRepository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<PlanTratamientoDto>>(planes);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<PlanTratamientoDto>> PostPlan(CreatePlanTratamientoDto dto, [FromQuery] int fisioterapeutaId = 158)
        {
            var usuarioId = GetUsuarioId();
            if (usuarioId == 0) usuarioId = fisioterapeutaId;
            var created = await _createPlanTratamientoUseCase.ExecuteAsync(dto, usuarioId);
            return Ok(created);
        }

        [HttpGet("paciente/{id}")]
        public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetByPaciente(int id)
        {
            var planes = await _getPlanesByPacienteUseCase.ExecuteAsync(id);
            return Ok(planes);
        }

        /// <summary>
        /// Actualizar un plan de tratamiento existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PlanTratamientoDto>> PutPlan(int id, UpdatePlanTratamientoDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("El ID del plan no coincide con el ID de la URL");
            }

            try
            {
                var usuarioId = GetUsuarioId();
                var updated = await _updatePlanTratamientoUseCase.ExecuteAsync(dto, usuarioId);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Obtener planes que requieren reevaluación
        /// </summary>
        [HttpGet("reevaluacion")]
        public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetPlanesParaReevaluacion()
        {
            var planes = await _getPlanesParaReevaluacionUseCase.ExecuteAsync();
            return Ok(planes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PlanTratamientoDto>> GetById(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null) return NotFound();
            var result = _mapper.Map<PlanTratamientoDto>(plan);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan == null) return NotFound();

            await _planRepository.DeleteAsync(plan);
            return NoContent();
        }

        /// <summary>
        /// Obtener planes de tratamiento de un fisioterapeuta específico
        /// </summary>
        [HttpGet("fisioterapeuta/{id}")]
        public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetByFisioterapeuta(int id)
        {
            var planes = await _getPlanesByFisioterapeutaUseCase.ExecuteAsync(id);
            return Ok(planes);
        }

        /// <summary>
        /// Cerrar un plan de tratamiento
        /// </summary>
        [HttpPut("{id}/cerrar")]
        public async Task<ActionResult<PlanTratamientoDto>> CerrarPlan(int id, UpdatePlanTratamientoDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("El ID del plan no coincide con el ID de la URL");
            }

            // Asegurar que se proporcione la fecha de cierre
            if (!dto.FechaRealCierre.HasValue)
            {
                return BadRequest(new { message = "La fecha de cierre es requerida" });
            }

            try
            {
                var usuarioId = GetUsuarioId();
                var closed = await _updatePlanTratamientoUseCase.ExecuteAsync(dto, usuarioId, true);
                return Ok(closed);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    private int GetUsuarioId()
        {
            var claim = User.FindFirst("UsuarioId");
            if (claim != null && int.TryParse(claim.Value, out int usuarioId))
            {
                return usuarioId;
            }
            return 0;
        }
    }
}
