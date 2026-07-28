using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Application.UseCases.Recepcionistas;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecepcionistasController : ControllerBase
    {
        private readonly ICreateRecepcionistaUseCase _createUseCase;
        private readonly IUpdateRecepcionistaUseCase _updateUseCase;
        private readonly IGetAllRecepcionistasUseCase _getAllUseCase;
        private readonly IRecepcionistaRepository _recepcionistaRepository;
        private readonly IMapper _mapper;

        public RecepcionistasController(
            ICreateRecepcionistaUseCase createUseCase,
            IUpdateRecepcionistaUseCase updateUseCase,
            IGetAllRecepcionistasUseCase getAllUseCase,
            IRecepcionistaRepository recepcionistaRepository,
            IMapper mapper)
        {
            _createUseCase = createUseCase;
            _updateUseCase = updateUseCase;
            _getAllUseCase = getAllUseCase;
            _recepcionistaRepository = recepcionistaRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllUseCase.ExecuteAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRecepcionistaDto dto)
        {
            try
            {
                var result = await _createUseCase.ExecuteAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRecepcionistaDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "El ID de la ruta y el cuerpo no coinciden." });
            }

            try
            {
                var result = await _updateUseCase.ExecuteAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recepcionista = await _recepcionistaRepository.GetByIdWithDetailsAsync(id);
            if (recepcionista == null) return NotFound();
            var result = _mapper.Map<RecepcionistaDto>(recepcionista);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _recepcionistaRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _recepcionistaRepository.DeleteAsync(existing);
            return NoContent();
        }
    }
}
