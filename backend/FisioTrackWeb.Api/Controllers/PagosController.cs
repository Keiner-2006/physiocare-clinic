using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Application.UseCases.Pagos;
using FisioTrackWeb.Domain.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagosController : ControllerBase
    {
        private readonly IRegistrarPagoUseCase _registrarPagoUseCase;
        private readonly ITransaccionPagoRepository _pagoRepository;
        private readonly IMapper _mapper;

        public PagosController(
            IRegistrarPagoUseCase registrarPagoUseCase,
            ITransaccionPagoRepository pagoRepository,
            IMapper mapper)
        {
            _registrarPagoUseCase = registrarPagoUseCase;
            _pagoRepository = pagoRepository;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<TransaccionPagoDto>> PostPago(CreateTransaccionPagoDto dto)
        {
            try
            {
                var usuarioId = GetUsuarioId();
                var created = await _registrarPagoUseCase.ExecuteAsync(dto, usuarioId);
                return Ok(created);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransaccionPagoDto>>> GetAll()
        {
            var pagos = await _pagoRepository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<TransaccionPagoDto>>(pagos);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransaccionPagoDto>> GetById(int id)
        {
            var pago = await _pagoRepository.GetByIdAsync(id);
            if (pago == null) return NotFound();
            var result = _mapper.Map<TransaccionPagoDto>(pago);
            return Ok(result);
        }

        [HttpGet("historial")]
        public async Task<ActionResult<IEnumerable<TransaccionPagoDto>>> GetHistorial([FromQuery] int? planId)
        {
            IEnumerable<TransaccionPagoDto> result;

            if (planId.HasValue)
            {
                var pagos = await _pagoRepository.GetByPlanTratamientoIdAsync(planId.Value);
                result = _mapper.Map<IEnumerable<TransaccionPagoDto>>(pagos);
            }
            else
            {
                var pagos = await _pagoRepository.GetAllAsync();
                result = _mapper.Map<IEnumerable<TransaccionPagoDto>>(pagos);
            }

            return Ok(result);
        }

        private int GetUsuarioId()
        {
            var claim = User.FindFirst("UsuarioId");
            if (claim != null && int.TryParse(claim.Value, out int usuarioId))
            {
                return usuarioId;
            }
            return 0;
        }
    }
}
