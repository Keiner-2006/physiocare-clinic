using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaEsperaDiagnosticoController : ControllerBase
    {
        private readonly IGetAllListaEsperaDiagnosticoUseCase _getAllListaEsperaUseCase;
        private readonly IGetListaEsperaByIdUseCase _getListaEsperaByIdUseCase;
        private readonly IGetListaEsperaByEstadoUseCase _getListaEsperaByEstadoUseCase;
        private readonly ICreateListaEsperaDiagnosticoUseCase _createListaEsperaUseCase;
        private readonly IAsignarFisioterapeutaListaEsperaUseCase _asignarFisioterapeutaUseCase;
        private readonly IDeleteListaEsperaDiagnosticoUseCase _deleteListaEsperaUseCase;

        public ListaEsperaDiagnosticoController(
            IGetAllListaEsperaDiagnosticoUseCase getAllListaEsperaUseCase,
            IGetListaEsperaByIdUseCase getListaEsperaByIdUseCase,
            IGetListaEsperaByEstadoUseCase getListaEsperaByEstadoUseCase,
            ICreateListaEsperaDiagnosticoUseCase createListaEsperaUseCase,
            IAsignarFisioterapeutaListaEsperaUseCase asignarFisioterapeutaUseCase,
            IDeleteListaEsperaDiagnosticoUseCase deleteListaEsperaUseCase)
        {
            _getAllListaEsperaUseCase = getAllListaEsperaUseCase;
            _getListaEsperaByIdUseCase = getListaEsperaByIdUseCase;
            _getListaEsperaByEstadoUseCase = getListaEsperaByEstadoUseCase;
            _createListaEsperaUseCase = createListaEsperaUseCase;
            _asignarFisioterapeutaUseCase = asignarFisioterapeutaUseCase;
            _deleteListaEsperaUseCase = deleteListaEsperaUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListaEsperaDiagnosticoDto>>> GetListaEspera()
        {
            var lista = await _getAllListaEsperaUseCase.ExecuteAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ListaEsperaDiagnosticoDto>> GetListaEsperaById(long id)
        {
            var lista = await _getListaEsperaByIdUseCase.ExecuteAsync(id);
            if (lista == null) return NotFound();
            return Ok(lista);
        }

        [HttpGet("estado/{estado}")]
        public async Task<ActionResult<IEnumerable<ListaEsperaDiagnosticoDto>>> GetListaEsperaByEstado(string estado)
        {
            var lista = await _getListaEsperaByEstadoUseCase.ExecuteAsync(estado);
            return Ok(lista);
        }

        [HttpPost]
        public async Task<ActionResult<ListaEsperaDiagnosticoDto>> PostListaEspera(CreateListaEsperaDiagnosticoDto dto)
        {
            var created = await _createListaEsperaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetListaEsperaById), new { id = created.Id }, created);
        }

        [HttpPut("{id}/asignar")]
        public async Task<ActionResult<ListaEsperaDiagnosticoDto>> AsignarFisioterapeuta(long id, AsignarFisioterapeutaDto dto)
        {
            var updated = await _asignarFisioterapeutaUseCase.ExecuteAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteListaEspera(long id)
        {
            var result = await _deleteListaEsperaUseCase.ExecuteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
