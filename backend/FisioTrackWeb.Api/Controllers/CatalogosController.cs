using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Catalogos;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogosController : ControllerBase
    {
        private readonly IGetCatalogosUseCase _getCatalogosUseCase;
        private readonly IGetAllTiposDocumentoClinicoUseCase _getTiposDocClinicoUseCase;

        public CatalogosController(
            IGetCatalogosUseCase getCatalogosUseCase,
            IGetAllTiposDocumentoClinicoUseCase getTiposDocClinicoUseCase)
        {
            _getCatalogosUseCase = getCatalogosUseCase;
            _getTiposDocClinicoUseCase = getTiposDocClinicoUseCase;
        }

        [HttpGet("generos")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetGeneros()
        {
            return Ok(await _getCatalogosUseCase.GetGenerosAsync());
        }

        [HttpGet("estados-civiles")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetEstadosCiviles()
        {
            return Ok(await _getCatalogosUseCase.GetEstadosCivilesAsync());
        }

        [HttpGet("tipos-sangre")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetTiposSangre()
        {
            return Ok(await _getCatalogosUseCase.GetTiposSangreAsync());
        }

        [HttpGet("tipos-documento-persona")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetTiposDocumentoPersona()
        {
            return Ok(await _getCatalogosUseCase.GetTiposDocumentoAsync());
        }

        [HttpGet("estados-citas")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetEstadosCitas()
        {
            return Ok(await _getCatalogosUseCase.GetEstadosCitasAsync());
        }

        [HttpGet("estados-plan")]
        public async Task<ActionResult<IEnumerable<CatalogoDto>>> GetEstadosPlan()
        {
            return Ok(await _getCatalogosUseCase.GetEstadosPlanAsync());
        }

        [HttpGet("tipos-documento-clinico")]
        public async Task<ActionResult<IEnumerable<TipoDocumentoClinicoDto>>> GetTiposDocumentoClinico()
        {
            return Ok(await _getTiposDocClinicoUseCase.ExecuteAsync());
        }

        [HttpGet("eps")]
        public ActionResult<IEnumerable<CatalogoDto>> GetEps()
        {
            var epsList = Enum.GetValues<Eps>()
                .Select(e => new CatalogoDto { Id = (int)e, Nombre = e.ToString() })
                .ToList();
            return Ok(epsList);
        }

        [HttpGet("cie10")]
        public ActionResult<IEnumerable<CatalogoDto>> GetCie10()
        {
            var cie10 = new List<CatalogoDto>
            {
                new() { Id = 1, Nombre = "M54.5 - Lumbago (Dolor lumbar bajo)" },
                new() { Id = 2, Nombre = "M54.4 - Lumbago con ciática" },
                new() { Id = 3, Nombre = "M54.2 - Cervicalgia" },
                new() { Id = 4, Nombre = "M51.2 - Hernia discal lumbar" },
                new() { Id = 5, Nombre = "M75.1 - Síndrome del manguito rotador" },
                new() { Id = 6, Nombre = "M23.2 - Lesión meniscal" },
                new() { Id = 7, Nombre = "M17.1 - Gonartrosis" },
                new() { Id = 8, Nombre = "M16.1 - Coxartrosis" },
                new() { Id = 9, Nombre = "M79.7 - Fibromialgia" },
                new() { Id = 10, Nombre = "S83.6 - Esguince de tobillo" },
                new() { Id = 11, Nombre = "M62.5 - Atrofia muscular" },
                new() { Id = 12, Nombre = "G82.2 - Paraplejía" },
                new() { Id = 13, Nombre = "I69.3 - Hemiplejía" },
                new() { Id = 14, Nombre = "M41.9 - Escoliosis" },
                new() { Id = 15, Nombre = "M48.0 - Estenosis espinal" },
            };
            return Ok(cie10);
        }

        [HttpGet("procedimientos")]
        public ActionResult<IEnumerable<CatalogoDto>> GetProcedimientos()
        {
            var procedimientos = new List<CatalogoDto>
            {
                new() { Id = 1, Nombre = "925110 - Terapia física general (30 min)" },
                new() { Id = 2, Nombre = "925111 - Terapia física general (45 min)" },
                new() { Id = 3, Nombre = "925112 - Terapia física general (60 min)" },
                new() { Id = 4, Nombre = "926110 - Electroterapia" },
                new() { Id = 5, Nombre = "926210 - Terapia manual / Masoterapia" },
                new() { Id = 6, Nombre = "926310 - Ejercicio terapéutico" },
                new() { Id = 7, Nombre = "927110 - Ultrasonido terapéutico" },
                new() { Id = 8, Nombre = "928110 - Crioterapia / Termoterapia" },
                new() { Id = 9, Nombre = "929110 - Reeducación postural global (RPG)" },
                new() { Id = 10, Nombre = "930110 - Vendaje neuromuscular / Kinesiotape" },
                new() { Id = 11, Nombre = "931110 - Punción seca" },
                new() { Id = 12, Nombre = "932110 - Evaluación física inicial" },
            };
            return Ok(procedimientos);
        }
    }
}
