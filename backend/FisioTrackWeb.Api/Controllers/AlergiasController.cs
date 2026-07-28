using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Application.UseCases.Alergias;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlergiasController : ControllerBase
    {
        private readonly IGetAllAlergiasUseCase _getAllAlergiasUseCase;
        private readonly ICreateAlergiaPacienteUseCase _createAlergiaPacienteUseCase;

        public AlergiasController(
            IGetAllAlergiasUseCase getAllAlergiasUseCase,
            ICreateAlergiaPacienteUseCase createAlergiaPacienteUseCase)
        {
            _getAllAlergiasUseCase = getAllAlergiasUseCase;
            _createAlergiaPacienteUseCase = createAlergiaPacienteUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlergiaDto>>> GetAlergias()
        {
            var alergias = await _getAllAlergiasUseCase.ExecuteAsync();
            return Ok(alergias);
        }

        [HttpPost("paciente")]
        public async Task<ActionResult<AlergiaDto>> AddAlergiaPaciente([FromBody] CreateAlergiaPacienteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var resultado = await _createAlergiaPacienteUseCase.ExecuteAsync(dto);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " | Inner: " + ex.InnerException.Message;
                }
                return BadRequest(new { message = errorMessage });
            }
        }
    }
}
