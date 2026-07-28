using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentosController : ControllerBase
    {
        private readonly IGetDocumentosByPacienteUseCase _getDocumentosByPacienteUseCase;
        private readonly ICreateDocumentoUseCase _createDocumentoUseCase;
        private readonly IDocumentosClinicosRepository _documentosClinicosRepository;

        public DocumentosController(
            IGetDocumentosByPacienteUseCase getDocumentosByPacienteUseCase,
            ICreateDocumentoUseCase createDocumentoUseCase,
            IDocumentosClinicosRepository documentosClinicosRepository)
        {
            _getDocumentosByPacienteUseCase = getDocumentosByPacienteUseCase;
            _createDocumentoUseCase = createDocumentoUseCase;
            _documentosClinicosRepository = documentosClinicosRepository;
        }

        [HttpGet("paciente/{id}")]
        public async Task<ActionResult<IEnumerable<DocumentoClinicoDto>>> GetByPaciente(int id)
        {
            var docs = await _getDocumentosByPacienteUseCase.ExecuteAsync(id);
            return Ok(docs);
        }

        [HttpPost]
        public async Task<ActionResult<DocumentoClinicoDto>> Create([FromBody] CreateDocumentoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var documento = await _createDocumentoUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetByPaciente), new { id = documento.PacienteId }, documento);
        }

        [HttpGet("Paciente/{pacienteId}/Documento/{tipoDocumentoId}")]
        public async Task<ActionResult<IEnumerable<DocumentoClinicoDto>>> GetByPacienteYTipo(int pacienteId, int tipoDocumentoId)
        {
            var docs = await _documentosClinicosRepository.GetByPacienteIdAsync(pacienteId);
            var filtrados = docs.Where(d => d.TipoDocumentoClinico == tipoDocumentoId);
            var result = filtrados.Select(d => new DocumentoClinicoDto
            {
                Id = d.Id,
                PacienteId = d.PacienteId,
                TipoDocumentoClinico = d.TipoDocumentoClinico,
                NombreArchivo = d.NombreArchivo,
                RutaDocumento = d.RutaDocumento,
                Descripcion = d.Descripcion,
                FechaSubidaDocumento = d.FechaSubidaDocumento,
                SubidoPorUsuarioId = d.SubidoPorUsuarioId
            });
            return Ok(result);
        }
    }
}
