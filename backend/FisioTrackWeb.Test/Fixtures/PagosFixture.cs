using FisioTrackWeb.Application.DTOs.Pagos;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture con datos de prueba para el módulo de Pagos
    /// </summary>
    public static class PagosFixture
    {
        public static TransaccionPagoDto CreateTransaccionPagoDto()
        {
            return new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = 50000m,
                FechaPago = DateTime.Now,
                MetodoPago = "Efectivo",
                Nota = "Pago inicial del tratamiento"
            };
        }

        public static CreateTransaccionPagoDto CreateCreateTransaccionPagoDto()
        {
            return new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 50000m,
                MetodoPago = 1, // Efectivo
                Nota = "Pago inicial del tratamiento"
            };
        }

        public static IEnumerable<TransaccionPagoDto> CreateMultipleTransaccionPagoDto()
        {
            return new List<TransaccionPagoDto>
            {
                new TransaccionPagoDto
                {
                    Id = 1,
                    PlanTratamientoId = 1,
                    Monto = 50000m,
                    FechaPago = DateTime.Now,
                    MetodoPago = "Efectivo",
                    Nota = "Pago inicial"
                },
                new TransaccionPagoDto
                {
                    Id = 2,
                    PlanTratamientoId = 1,
                    Monto = 25000m,
                    FechaPago = DateTime.Now.AddDays(-15),
                    MetodoPago = "Tarjeta",
                    Nota = "Segunda cuota"
                }
            };
        }

        public static TransaccionPagoDto CreateTransaccionPagoDtoWithInvalidMonto()
        {
            return new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = -100m, // Invalid negative amount
                FechaPago = DateTime.Now,
                MetodoPago = "Efectivo"
            };
        }
    }
}
