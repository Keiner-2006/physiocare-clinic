using AutoMapper;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.UseCases.Sesiones;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SesionesController : ControllerBase
    {
        private readonly ICreateSesionUseCase _createSesionUseCase;
        private readonly IGetSesionesByPlanUseCase _getSesionesByPlanUseCase;
        private readonly IUpdateSesionUseCase _updateSesionUseCase;
        private readonly IFinalizarSesionUseCase _finalizarSesionUseCase;
        private readonly ISesionRecursosService _sesionRecursosService;
        private readonly ISesionRepository _sesionRepository;
        private readonly IMapper _mapper;

        public SesionesController(
            ICreateSesionUseCase createSesionUseCase,
            IGetSesionesByPlanUseCase getSesionesByPlanUseCase,
            IUpdateSesionUseCase updateSesionUseCase,
            IFinalizarSesionUseCase finalizarSesionUseCase,
            ISesionRecursosService sesionRecursosService,
            ISesionRepository sesionRepository,
            IMapper mapper)
        {
            _createSesionUseCase = createSesionUseCase;
            _getSesionesByPlanUseCase = getSesionesByPlanUseCase;
            _updateSesionUseCase = updateSesionUseCase;
            _finalizarSesionUseCase = finalizarSesionUseCase;
            _sesionRecursosService = sesionRecursosService;
            _sesionRepository = sesionRepository;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<SesionDto>> PostSesion(CreateSesionDto dto)
        {
            var created = await _createSesionUseCase.ExecuteAsync(dto);
            return Ok(created);
        }

        [HttpGet("plan/{id}")]
        public async Task<ActionResult<IEnumerable<SesionDto>>> GetByPlan(int id)
        {
            var sesiones = await _getSesionesByPlanUseCase.ExecuteAsync(id);
            return Ok(sesiones);
        }

        /// <summary>
        /// Actualiza una sesión
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<SesionDto>> UpdateSesion(int id, UpdateSesionDto dto)
        {
            try
            {
                dto.Id = id;
                var result = await _updateSesionUseCase.ExecuteAsync(dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Finaliza una sesión, registrando los datos de la ejecución real
        /// </summary>
        [HttpPut("{id}/finalizar")]
        [Authorize]
        public async Task<ActionResult<SesionDto>> FinalizarSesion(int id, FinalizarSesionDto dto)
        {
            try
            {
                var usuarioId = GetUsuarioId();
                var result = await _finalizarSesionUseCase.ExecuteAsync(id, dto, usuarioId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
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

        // Endpoints para gestionar recursos utilizados en sesiones

        [HttpGet("{id}/recursos")]
        public async Task<ActionResult<IEnumerable<RecursoUtilizadoDto>>> GetRecursosUtilizados(int id)
        {
            try
            {
                var recursos = await _sesionRecursosService.GetRecursosBySesionAsync(id);
                return Ok(recursos);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/recursos")]
        public async Task<ActionResult<RecursoUtilizadoDto>> AddRecursoUtilizado(int id, CreateRecursoUtilizadoDto dto)
        {
            try
            {
                var recurso = await _sesionRecursosService.AddRecursoToSesionAsync(id, dto);
                return Ok(recurso);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/completa")]
        public async Task<ActionResult<SesionConRecursosDto>> GetSesionCompleta(int id)
        {
            try
            {
                var sesion = await _sesionRecursosService.GetSesionWithRecursosAsync(id);
                return Ok(sesion);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{sesionId}/recursos/{recursoId}")]
        public async Task<ActionResult> DeleteRecursoUtilizado(int sesionId, int recursoId)
        {
            try
            {
                await _sesionRecursosService.DeleteRecursoUtilizadoAsync(recursoId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SesionDto>>> GetAll()
        {
            var sesiones = await _sesionRepository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<SesionDto>>(sesiones);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SesionDto>> GetById(int id)
        {
            var sesion = await _sesionRepository.GetByIdAsync(id);
            if (sesion == null) return NotFound();
            var result = _mapper.Map<SesionDto>(sesion);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sesion = await _sesionRepository.GetByIdAsync(id);
            if (sesion == null) return NotFound();

            await _sesionRepository.DeleteAsync(sesion);
            return NoContent();
        }
    }
}
