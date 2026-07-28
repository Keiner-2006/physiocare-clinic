using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Application.UseCases.TiposCita;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TiposCitaController : ControllerBase
    {
        private readonly IGetAllTiposCitaUseCase _getAllTiposCitaUseCase;
        private readonly IGetTipoCitaByIdUseCase _getTipoCitaByIdUseCase;
        private readonly ICreateTipoCitaUseCase _createTipoCitaUseCase;
        private readonly IUpdateTipoCitaUseCase _updateTipoCitaUseCase;
        private readonly IDeleteTipoCitaUseCase _deleteTipoCitaUseCase;

        public TiposCitaController(
            IGetAllTiposCitaUseCase getAllTiposCitaUseCase,
            IGetTipoCitaByIdUseCase getTipoCitaByIdUseCase,
            ICreateTipoCitaUseCase createTipoCitaUseCase,
            IUpdateTipoCitaUseCase updateTipoCitaUseCase,
            IDeleteTipoCitaUseCase deleteTipoCitaUseCase)
        {
            _getAllTiposCitaUseCase = getAllTiposCitaUseCase;
            _getTipoCitaByIdUseCase = getTipoCitaByIdUseCase;
            _createTipoCitaUseCase = createTipoCitaUseCase;
            _updateTipoCitaUseCase = updateTipoCitaUseCase;
            _deleteTipoCitaUseCase = deleteTipoCitaUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoCitaDto>>> GetTiposCita()
        {
            var tipos = await _getAllTiposCitaUseCase.ExecuteAsync();
            return Ok(tipos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoCitaDto>> GetTipoCita(int id)
        {
            var tipo = await _getTipoCitaByIdUseCase.ExecuteAsync(id);
            if (tipo == null) return NotFound();
            return Ok(tipo);
        }

        [HttpPost]
        public async Task<ActionResult<TipoCitaDto>> PostTipoCita(CreateTipoCitaDto dto)
        {
            var created = await _createTipoCitaUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetTipoCita), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TipoCitaDto>> PutTipoCita(int id, CreateTipoCitaDto dto)
        {
            var updated = await _updateTipoCitaUseCase.ExecuteAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTipoCita(int id)
        {
            var result = await _deleteTipoCitaUseCase.ExecuteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
