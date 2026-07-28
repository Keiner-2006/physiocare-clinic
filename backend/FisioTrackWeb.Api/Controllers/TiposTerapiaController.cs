using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiposTerapiaController : ControllerBase
    {
        private readonly IGetAllTiposTerapiaUseCase _getAllTiposTerapiaUseCase;
        private readonly ICreateTipoTerapiaUseCase _createTipoTerapiaUseCase;
        private readonly IUpdateTipoTerapiaUseCase _updateTipoTerapiaUseCase;
        private readonly ITiposTerapiaRepository _tiposTerapiaRepository;

        public TiposTerapiaController(
            IGetAllTiposTerapiaUseCase getAllTiposTerapiaUseCase,
            ICreateTipoTerapiaUseCase createTipoTerapiaUseCase,
            IUpdateTipoTerapiaUseCase updateTipoTerapiaUseCase,
            ITiposTerapiaRepository tiposTerapiaRepository)
        {
            _getAllTiposTerapiaUseCase = getAllTiposTerapiaUseCase;
            _createTipoTerapiaUseCase = createTipoTerapiaUseCase;
            _updateTipoTerapiaUseCase = updateTipoTerapiaUseCase;
            _tiposTerapiaRepository = tiposTerapiaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoTerapiaDto>>> GetAll()
        {
            var tipos = await _getAllTiposTerapiaUseCase.ExecuteAsync();
            return Ok(tipos);
        }

        [HttpPost]
        public async Task<ActionResult<TipoTerapiaDto>> Create([FromBody] CreateTipoTerapiaDto dto)
        {
            var result = await _createTipoTerapiaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TipoTerapiaDto>> Update(int id, [FromBody] UpdateTipoTerapiaDto dto)
        {
            if (id != dto.Id) return BadRequest(new { message = "El ID de la ruta no coincide con el cuerpo." });

            try
            {
                var result = await _updateTipoTerapiaUseCase.ExecuteAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoTerapiaDto>> GetById(int id)
        {
            var tipo = await _tiposTerapiaRepository.GetByIdAsync(id);
            if (tipo == null) return NotFound();

            return Ok(new TipoTerapiaDto
            {
                Id = tipo.Id,
                NombreTerapia = tipo.NombreTerapia,
                Descripcion = tipo.Descripcion,
                Duracion_Estandar = tipo.Duracion_Estandar,
                CostoBase = tipo.CostoBase
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tipo = await _tiposTerapiaRepository.GetByIdAsync(id);
            if (tipo == null) return NotFound();

            await _tiposTerapiaRepository.DeleteAsync(tipo);
            return NoContent();
        }
    }
}
