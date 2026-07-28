using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialEstaticoPacienteController : ControllerBase
    {
        private readonly IHistorialEstaticoPacienteRepository _historialRepository;

        public HistorialEstaticoPacienteController(IHistorialEstaticoPacienteRepository historialRepository)
        {
            _historialRepository = historialRepository;
        }

        [HttpGet("{pacienteId}")]
        public async Task<IActionResult> GetByPaciente(int pacienteId)
        {
            var historial = await _historialRepository.GetByPacienteIdAsync(pacienteId);
            if (historial == null)
                return NotFound(new { message = "No se encontró historial estático para este paciente" });

            return Ok(new
            {
                historial.Id,
                historial.PacienteId,
                historial.HistoriaBase,
                historial.DiagnosticoActual
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHistorialRequest request)
        {
            var historial = new Historial_Estatico_Paciente
            {
                PacienteId = request.PacienteId,
                HistoriaBase = request.HistoriaBase,
                DiagnosticoActual = request.DiagnosticoActual
            };
            await _historialRepository.AddAsync(historial);
            await _historialRepository.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByPaciente), new { pacienteId = request.PacienteId }, historial);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHistorialRequest request)
        {
            var historial = await _historialRepository.GetByIdAsync(id);
            if (historial == null) return NotFound();

            if (request.HistoriaBase != null)
                historial.HistoriaBase = request.HistoriaBase;
            if (request.DiagnosticoActual != null)
                historial.DiagnosticoActual = request.DiagnosticoActual;

            await _historialRepository.UpdateAsync(historial);
            return NoContent();
        }
    }

    public class CreateHistorialRequest
    {
        public int PacienteId { get; set; }
        public string? HistoriaBase { get; set; }
        public string DiagnosticoActual { get; set; }
    }

    public class UpdateHistorialRequest
    {
        public string? HistoriaBase { get; set; }
        public string? DiagnosticoActual { get; set; }
    }
}
