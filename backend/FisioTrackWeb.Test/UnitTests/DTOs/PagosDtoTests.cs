using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Pagos
    /// </summary>
    public class PagosDtoTests
    {
        [Fact]
        public void TransaccionPagoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PagosFixture.CreateTransaccionPagoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.PlanTratamientoId);
            Assert.Equal(50000m, dto.Monto);
            Assert.Equal("Efectivo", dto.MetodoPago);
            Assert.Equal("Pago inicial del tratamiento", dto.Nota);
        }

        [Fact]
        public void CreateTransaccionPagoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PagosFixture.CreateCreateTransaccionPagoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.PlanTratamientoId);
            Assert.Equal(50000m, dto.Monto);
            Assert.Equal(1, dto.MetodoPago);
            Assert.Equal("Pago inicial del tratamiento", dto.Nota);
        }

        [Fact]
        public void MultipleTransaccionesPago_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = PagosFixture.CreateMultipleTransaccionPagoDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void TransaccionPagoDto_FechaPago_IsSetCorrectly()
        {
            // Arrange
            var dto = PagosFixture.CreateTransaccionPagoDto();

            // Assert
            Assert.True(dto.FechaPago <= DateTime.Now);
        }

        [Fact]
        public void TransaccionPagoDto_DefaultMetodoPago_IsEmpty()
        {
            // Arrange & Act
            var dto = new TransaccionPagoDto();

            // Assert
            Assert.Null(dto.MetodoPago);
        }

        [Fact]
        public void CreateTransaccionPagoDto_Monto_CanBeZero()
        {
            // Arrange & Act
            var dto = new CreateTransaccionPagoDto
            {
                PlanTratamientoId = 1,
                Monto = 0,
                MetodoPago = 0
            };

            // Assert
            Assert.Equal(0, dto.Monto);
        }

        [Fact]
        public void TransaccionPagoDto_WithLargeMonto_CreatesSuccessfully()
        {
            // Arrange & Act
            var dto = new TransaccionPagoDto
            {
                Id = 1,
                PlanTratamientoId = 1,
                Monto = 999999999.99m,
                FechaPago = DateTime.Now,
                MetodoPago = "Transferencia"
            };

            // Assert
            Assert.Equal(999999999.99m, dto.Monto);
        }
    }
}
