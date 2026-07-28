using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecursosController : ControllerBase
    {
        private readonly IGetAllRecursosUseCase _getAllRecursosUseCase;
        private readonly ICreateRecursoTerapiaUseCase _createRecursoTerapiaUseCase;
        private readonly IUpdateRecursoTerapiaUseCase _updateRecursoTerapiaUseCase;
        private readonly IRecursoTerapiaRepository _recursoRepository;
        private readonly IMapper _mapper;

        public RecursosController(
            IGetAllRecursosUseCase getAllRecursosUseCase,
            ICreateRecursoTerapiaUseCase createRecursoTerapiaUseCase,
            IUpdateRecursoTerapiaUseCase updateRecursoTerapiaUseCase,
            IRecursoTerapiaRepository recursoRepository,
            IMapper mapper)
        {
            _getAllRecursosUseCase = getAllRecursosUseCase;
            _createRecursoTerapiaUseCase = createRecursoTerapiaUseCase;
            _updateRecursoTerapiaUseCase = updateRecursoTerapiaUseCase;
            _recursoRepository = recursoRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtiene todos los recursos o filtra por tipo
        /// </summary>
        /// <param name="tipo">Filtrar por tipo: CONSUMIBLE, EQUIPO, CAMILLA, MAQUINA, MOBILIARIO, INSTRUMENTO, OTRO (opcional)</param>
        /// <returns>Lista de recursos</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecursoTerapiaDto>>> GetRecursos([FromQuery] string tipo = null)
        {
            var recursos = await _getAllRecursosUseCase.ExecuteAsync(tipo);
            return Ok(recursos);
        }

        /// <summary>
        /// Crea un nuevo recurso
        /// </summary>
        /// <param name="dto">Datos del recurso a crear</param>
        /// <returns>Recurso creado</returns>
        [HttpPost]
        public async Task<ActionResult<RecursoTerapiaDto>> CreateRecurso([FromBody] CreateRecursoTerapiaDto dto)
        {
            var recurso = await _createRecursoTerapiaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetRecursos), new { id = recurso.Id }, recurso);
        }

        /// <summary>
        /// Actualiza un recurso existente
        /// </summary>
        /// <param name="id">ID del recurso</param>
        /// <param name="dto">Datos actualizados</param>
        /// <returns>Recurso actualizado</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<RecursoTerapiaDto>> UpdateRecurso(int id, [FromBody] CreateRecursoTerapiaDto dto)
        {
            try
            {
                var recurso = await _updateRecursoTerapiaUseCase.ExecuteAsync(id, dto);
                return Ok(recurso);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecursoTerapiaDto>> GetById(int id)
        {
            var recurso = await _recursoRepository.GetByIdAsync(id);
            if (recurso == null) return NotFound();
            var result = _mapper.Map<RecursoTerapiaDto>(recurso);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var recurso = await _recursoRepository.GetByIdAsync(id);
            if (recurso == null) return NotFound();

            await _recursoRepository.DeleteAsync(recurso);
            return NoContent();
        }

        [HttpGet("disponibles")]
        public async Task<ActionResult<IEnumerable<RecursoTerapiaDto>>> GetDisponibles()
        {
            var recursos = await _recursoRepository.FindAsync(r => r.CantidadDisponible > 0);
            var result = _mapper.Map<IEnumerable<RecursoTerapiaDto>>(recursos);
            return Ok(result);
        }
    }
}
