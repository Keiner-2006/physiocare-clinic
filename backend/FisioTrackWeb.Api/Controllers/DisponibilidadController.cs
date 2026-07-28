using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisponibilidadController : ControllerBase
    {
        private readonly IGetAllHorariosDisponibilidadUseCase _getAllHorariosDisponibilidadUseCase;
        private readonly IGetHorarioDisponibilidadUseCase _getHorarioDisponibilidadUseCase;
        private readonly ICreateHorarioUseCase _createHorarioUseCase;
        private readonly IUpdateHorarioUseCase _updateHorarioUseCase;
        private readonly IHorarioDisponibilidadRepository _horarioRepository;

        public DisponibilidadController(
            IGetAllHorariosDisponibilidadUseCase getAllHorariosDisponibilidadUseCase,
            IGetHorarioDisponibilidadUseCase getHorarioDisponibilidadUseCase,
            ICreateHorarioUseCase createHorarioUseCase,
            IUpdateHorarioUseCase updateHorarioUseCase,
            IHorarioDisponibilidadRepository horarioRepository)
        {
            _getAllHorariosDisponibilidadUseCase = getAllHorariosDisponibilidadUseCase;
            _getHorarioDisponibilidadUseCase = getHorarioDisponibilidadUseCase;
            _createHorarioUseCase = createHorarioUseCase;
            _updateHorarioUseCase = updateHorarioUseCase;
            _horarioRepository = horarioRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorarioDisponibilidadDto>>> GetAll()
        {
            var horarios = await _getAllHorariosDisponibilidadUseCase.ExecuteAsync();
            return Ok(horarios);
        }

        [HttpGet("fisioterapeuta/{id}")]
        public async Task<ActionResult<IEnumerable<HorarioDisponibilidadDto>>> GetByFisioterapeuta(int id)
        {
            var horarios = await _getHorarioDisponibilidadUseCase.ExecuteAsync(id);
            return Ok(horarios);
        }

        [HttpPost]
        public async Task<ActionResult<HorarioDisponibilidadDto>> Post(CreateHorarioDto dto)
        {
            var created = await _createHorarioUseCase.ExecuteAsync(dto);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HorarioDisponibilidadDto>> Put(int id, HorarioDisponibilidadDto dto)
        {
            var updated = await _updateHorarioUseCase.ExecuteAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var horario = await _horarioRepository.GetByIdAsync(id);
            if (horario == null) return NotFound();

            await _horarioRepository.DeleteAsync(horario);
            return NoContent();
        }
    }
}
