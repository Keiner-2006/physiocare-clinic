using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Domain.Common;
using System;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class TransaccionPagoDtosTests
    {
        [Fact]
        public void TransaccionPagoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 2,
                Monto = 150000m,
                FechaPago = new DateTime(2026, 01, 01),
                MetodoPago = "Efectivo",
                Nota = "Pago de la primera sesión"
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal(2, dto.PlanTratamientoId);
            Assert.Equal(150000m, dto.Monto);
            Assert.Equal(new DateTime(2026, 01, 01), dto.FechaPago);
            Assert.Equal("Efectivo", dto.MetodoPago);
            Assert.Equal("Pago de la primera sesión", dto.Nota);
        }

        [Fact]
        public void CreateTransaccionPagoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 3,
                Monto = 80000m,
                MetodoPago = (int)MetodoPago.Transferencia, // 1
                Nota = "Abono a la cuenta"
            };

            // Assert
            Assert.Equal(3, dto.PlanTratamientoId);
            Assert.Equal(80000m, dto.Monto);
            Assert.Equal(1, dto.MetodoPago);
            Assert.Equal("Abono a la cuenta", dto.Nota);
        }
    }
}
