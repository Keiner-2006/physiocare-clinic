using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de ListaEsperaDiagnostico
    /// </summary>
    public class ListaEsperaDiagnosticoDtoTests
    {
        [Fact]
        public void ListaEsperaDiagnosticoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = ListaEsperaDiagnosticoFixture.CreateListaEsperaDiagnosticoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal("Pendiente", dto.Estado);
            Assert.Equal(1, dto.Prioridad);
        }

        [Fact]
        public void CreateListaEsperaDiagnosticoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = ListaEsperaDiagnosticoFixture.CreateCreateListaEsperaDiagnosticoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.Prioridad);
            Assert.Equal("Paciente requiere evaluación urgente", dto.Notas);
        }

        [Fact]
        public void AsignarFisioterapeutaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = ListaEsperaDiagnosticoFixture.CreateAsignarFisioterapeutaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.FisioterapeutaId);
        }

        [Fact]
        public void MultipleListaEsperaDiagnostico_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = ListaEsperaDiagnosticoFixture.CreateMultipleListaEsperaDiagnosticoDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void ListaEsperaDiagnosticoDto_DefaultEstado_IsPendiente()
        {
            // Arrange & Act
            var dto = new ListaEsperaDiagnosticoDto();

            // Assert
            Assert.Equal("Pendiente", dto.Estado);
        }
    }
}
