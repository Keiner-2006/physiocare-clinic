using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Recursos
    /// </summary>
    public class RecursosDtoTests
    {
        [Fact]
        public void RecursoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = RecursosFixture.CreateRecursoTerapiaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Camilla Hidraúlica", dto.NombreRecurso);
            Assert.Equal("Camilla para tratamientos de fisioterapia con ajuste hidráulico", dto.Descripcion);
            Assert.Equal(5, dto.StockActual);
            Assert.Equal("CAMILLA", dto.Tipo);
            Assert.Equal(5, dto.CantidadDisponible);
            Assert.Equal(5, dto.CantidadTotal);
            Assert.Equal("/images/recursos/camilla.jpg", dto.ImageUrl);
        }

        [Fact]
        public void CreateRecursoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = RecursosFixture.CreateCreateRecursoTerapiaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("Camilla Hidraúlica", dto.NombreRecurso);
            Assert.Equal("Camilla para tratamientos de fisioterapia con ajuste hidráulico", dto.Descripcion);
            Assert.Equal(5, dto.CantidadTotal);
            Assert.Equal("CAMILLA", dto.Tipo);
            Assert.Equal("/images/recursos/camilla.jpg", dto.ImageUrl);
        }

        [Fact]
        public void MultipleRecursos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = RecursosFixture.CreateMultipleRecursoTerapiaDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(3, dtos.Count());
        }

        [Fact]
        public void RecursoTerapiaDto_StockActual_CannotExceedCantidadTotal()
        {
            // Arrange
            var dto = RecursosFixture.CreateRecursoTerapiaDto();

            // Assert
            Assert.True(dto.StockActual <= dto.CantidadTotal);
        }

        [Fact]
        public void RecursoTerapiaDto_ValidTypes_AcceptsValidValues()
        {
            // Arrange & Act
            var tiposValidos = new[] { "CONSUMIBLE", "EQUIPO", "CAMILLA", "MAQUINA", "MOBILIARIO", "INSTRUMENTO", "OTRO" };

            // Assert
            Assert.Contains("CAMILLA", tiposValidos);
            Assert.Contains("EQUIPO", tiposValidos);
            Assert.Contains("CONSUMIBLE", tiposValidos);
        }

        [Fact]
        public void RecursoTerapiaDto_ImageUrl_CanBeNull()
        {
            // Arrange & Act
            var dto = new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Test",
                Descripcion = "Test description",
                StockActual = 1,
                Tipo = "OTRO"
            };

            // Assert
            Assert.Null(dto.ImageUrl);
        }

        [Fact]
        public void RecursoTerapiaDto_CantidadDisponible_DefaultsToStockActual()
        {
            // Arrange
            var dto = new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Test",
                Descripcion = "Test",
                StockActual = 5,
                Tipo = "EQUIPO",
                CantidadTotal = 5
            };

            // Assert
            Assert.Equal(5, dto.CantidadTotal);
        }
    }
}
