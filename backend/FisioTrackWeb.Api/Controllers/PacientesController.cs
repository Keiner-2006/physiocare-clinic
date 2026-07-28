using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IGetAllPacientesUseCase _getAllPacientesUseCase;
        private readonly IGetPacienteByIdUseCase _getPacienteByIdUseCase;
        private readonly ICreatePacienteUseCase _createPacienteUseCase;
        private readonly IUpdatePacienteUseCase _updatePacienteUseCase;
        private readonly IGetCitasByPacienteUseCase _getCitasByPacienteUseCase;
        private readonly IGetPlanesByPacienteUseCase _getPlanesByPacienteUseCase;
        private readonly IGetDocumentosByPacienteUseCase _getDocumentosByPacienteUseCase;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMarcarPacienteDiagnosticadoUseCase _marcarDiagnosticadoUseCase;

        public PacientesController(
            IGetAllPacientesUseCase getAllPacientesUseCase,
            IGetPacienteByIdUseCase getPacienteByIdUseCase,
            ICreatePacienteUseCase createPacienteUseCase,
            IUpdatePacienteUseCase updatePacienteUseCase,
            IGetCitasByPacienteUseCase getCitasByPacienteUseCase,
            IGetPlanesByPacienteUseCase getPlanesByPacienteUseCase,
            IGetDocumentosByPacienteUseCase getDocumentosByPacienteUseCase,
            IPacienteRepository pacienteRepository,
            IMarcarPacienteDiagnosticadoUseCase marcarDiagnosticadoUseCase)
        {
            _getAllPacientesUseCase = getAllPacientesUseCase;
            _getPacienteByIdUseCase = getPacienteByIdUseCase;
            _createPacienteUseCase = createPacienteUseCase;
            _updatePacienteUseCase = updatePacienteUseCase;
            _getCitasByPacienteUseCase = getCitasByPacienteUseCase;
            _getPlanesByPacienteUseCase = getPlanesByPacienteUseCase;
            _getDocumentosByPacienteUseCase = getDocumentosByPacienteUseCase;
            _pacienteRepository = pacienteRepository;
            _marcarDiagnosticadoUseCase = marcarDiagnosticadoUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PacienteDto>>> GetPacientes()
        {
            var pacientes = await _getAllPacientesUseCase.ExecuteAsync();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PacienteDto>> GetPaciente(int id)
        {
            var paciente = await _getPacienteByIdUseCase.ExecuteAsync(id);
            if (paciente == null) return NotFound();
            return Ok(paciente);
        }

        [HttpPost]
        public async Task<ActionResult<PacienteDto>> PostPaciente(CreatePacienteDto dto)
        {
            var created = await _createPacienteUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetPaciente), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPaciente(int id, UpdatePacienteDto dto)
        {
            if (id != dto.Id) return BadRequest();
            try
            {
                await _updatePacienteUseCase.ExecuteAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Obtiene todas las citas de un paciente específico.
        /// </summary>
        [HttpGet("{id}/citas")]
        public async Task<ActionResult<IEnumerable<CitaDto>>> GetCitasByPaciente(int id)
        {
            var citas = await _getCitasByPacienteUseCase.ExecuteAsync(id);
            return Ok(citas);
        }

        /// <summary>
        /// Obtiene todos los planes de tratamiento de un paciente específico.
        /// </summary>
        [HttpGet("{id}/planes")]
        public async Task<ActionResult<IEnumerable<PlanTratamientoDto>>> GetPlanesByPaciente(int id)
        {
            var planes = await _getPlanesByPacienteUseCase.ExecuteAsync(id);
            return Ok(planes);
        }

        /// <summary>
        /// Obtiene todos los documentos clínicos de un paciente específico.
        /// </summary>
        [HttpGet("{id}/documentos")]
        public async Task<ActionResult<IEnumerable<FisioTrackWeb.Application.DTOs.Pacientes.DocumentoClinicoDto>>> GetDocumentosByPaciente(int id)
        {
            var documentos = await _getDocumentosByPacienteUseCase.ExecuteAsync(id);
            return Ok(documentos);
        }

        [HttpPut("{id}/marcar-diagnosticado")]
        public async Task<IActionResult> MarcarDiagnosticado(int id)
        {
            try
            {
                await _marcarDiagnosticadoUseCase.ExecuteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("sin-diagnostico")]
        public async Task<ActionResult<IEnumerable<PacienteDto>>> GetSinDiagnostico()
        {
            var pacientes = await _pacienteRepository.FindAsync(p => !p.Diagnosticado);
            var result = pacientes.Select(p => new PacienteDto
            {
                Id = p.Id,
                Numero_Documento = p.Numero_Documento,
                Primer_Nombre = p.Primer_Nombre,
                Segundo_Nombre = p.Segundo_Nombre,
                Primer_Apellido = p.Primer_Apellido,
                Segundo_Apellido = p.Segundo_Apellido,
                Telefono = p.Telefono,
                CorreoElectronico = p.CorreoElectronico,
                FechaNacimiento = p.FechaNacimiento,
                Direccion = p.Direccion,
                Diagnosticado = p.Diagnosticado,
                Eps = p.Eps,
                TieneSeguro = p.TieneSeguro,
                NombreSeguro = p.NombreSeguro,
                ConsentimientoTratamiento = p.ConsentimientoTratamiento,
                ConsentimientoRIPS = p.ConsentimientoRIPS,
                ConsentimientoInteroperabilidad = p.ConsentimientoInteroperabilidad,
                FechaConsentimientos = p.FechaConsentimientos
            });
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            var paciente = await _pacienteRepository.GetByIdAsync(id);
            if (paciente == null) return NotFound();
            await _pacienteRepository.DeleteAsync(paciente);
            return NoContent();
        }

        [HttpGet("{id}/puede-agendar-sesion")]
        public async Task<ActionResult<object>> PuedeAgendarSesion(int id)
        {
            var paciente = await _pacienteRepository.GetByIdWithDetailsAsync(id);
            if (paciente == null) return NotFound();

            var puede = paciente.Diagnosticado;
            return Ok(new { puedeAgendar = puede, diagnosticado = paciente.Diagnosticado });
        }
    }
}
