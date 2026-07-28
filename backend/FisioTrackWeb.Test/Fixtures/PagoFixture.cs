using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Domain.Entities;
using System;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class PagoFixture
    {
        public static TransaccionPago CreateValidTransaccionPago()
        {
            return new TransaccionPago
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = 50000m,
                FechaPago = DateTime.UtcNow,
                MetodoPago = MetodoPago.Transferencia,
                Nota = "Pago test"
            };
        }

        public static CreateTransaccionPagoDto CreateValidCreateTransaccionPagoDto()
        {
            return new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 50000m,
                MetodoPago = (int)MetodoPago.Transferencia,
                Nota = "Pago test"
            };
        }

        public static TransaccionPagoDto CreateValidTransaccionPagoDto()
        {
            return new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = 50000m,
                FechaPago = DateTime.UtcNow,
                MetodoPago = "Transferencia",
                Nota = "Pago test"
            };
        }

        public static PlanTratamiento CreateValidPlanTratamiento(decimal valorTotal = 150000m, decimal saldoPendiente = 150000m)
        {
            return new PlanTratamiento
            {
                Id = 1,
                PacienteId = 1,
                ValorTotal = valorTotal,
                SaldoPendiente = saldoPendiente,
                EstadoPago = saldoPendiente == 0 ? EstadoPago.Pagado : EstadoPago.Pendiente
            };
        }
    }
}
