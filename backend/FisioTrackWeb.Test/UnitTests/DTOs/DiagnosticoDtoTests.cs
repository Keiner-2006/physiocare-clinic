using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Diagnostico
    /// </summary>
    public class DiagnosticoDtoTests
    {
        [Fact]
        public void DiagnosticoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = DiagnosticoFixture.CreateDiagnosticoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal("Juan Pérez", dto.PacienteNombre);
            Assert.True(dto.EstaActivo);
        }

        [Fact]
        public void CreateDiagnosticoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = DiagnosticoFixture.CreateCreateDiagnosticoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.CitaId);
            Assert.Equal("Dolor lumbar", dto.DescripcionPresuntiva);
        }

        [Fact]
        public void ConfirmarDiagnosticoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = DiagnosticoFixture.CreateConfirmarDiagnosticoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.DiagnosticoId);
            Assert.Equal("Lumbalgia crónica", dto.DescripcionConfirmada);
            Assert.Equal("M54.5", dto.CodigoCIE10);
        }

        [Fact]
        public void MultipleDiagnosticos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = DiagnosticoFixture.CreateMultipleDiagnosticosDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }
    }
}
