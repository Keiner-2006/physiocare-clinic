using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Common;
using System;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Pagos
{
    public class RegistrarPagoUseCase : IRegistrarPagoUseCase
    {
        private readonly ITransaccionPagoRepository _pagoRepository;
        private readonly IPlanTratamientoRepository _planRepository;
        private readonly IMapper _mapper;
        private readonly IAuditoriaService _auditoriaService;

        public RegistrarPagoUseCase(
            ITransaccionPagoRepository pagoRepository,
            IPlanTratamientoRepository planRepository,
            IMapper mapper,
            IAuditoriaService auditoriaService)
        {
            _pagoRepository = pagoRepository;
            _planRepository = planRepository;
            _mapper = mapper;
            _auditoriaService = auditoriaService;
        }

        public async Task<TransaccionPagoDto> ExecuteAsync(CreateTransaccionPagoDto dto, int usuarioId = 0)
        {
            var plan = await _planRepository.GetByIdAsync(dto.PlanTratamientoId);
            if (plan == null) throw new Exception("Plan de tratamiento no encontrado");

            // Crear transacción
            var pago = _mapper.Map<TransaccionPago>(dto);
            pago.FechaPago = DateTime.UtcNow;
            
            // Actualizar plan
            plan.SaldoPendiente -= dto.Monto;
            
            if (plan.SaldoPendiente <= 0)
            {
                plan.SaldoPendiente = 0;
                plan.EstadoPago = EstadoPago.Pagado;
            }
            else if (plan.SaldoPendiente < plan.ValorTotal)
            {
                plan.EstadoPago = EstadoPago.Parcial;
            }

            await _planRepository.UpdateAsync(plan);
            var created = await _pagoRepository.AddAsync(pago);
            
            // Registrar auditoría
            if (usuarioId > 0)
            {
                await _auditoriaService.RegistrarAccion("Pago", "PlanTratamiento", plan.Id, usuarioId, 
                    $"Pago registrado por ${dto.Monto}");
            }
            
            return _mapper.Map<TransaccionPagoDto>(created);
        }
    }
}
