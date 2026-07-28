using FisioTrackWeb.Application.DTOs.Recursos;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class RecursoTerapiaDtoTests
    {
        [Fact]
        public void RecursoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Camilla de Masaje",
                Descripcion = "Camilla portátil para masajes",
                StockActual = 5,
                Tipo = "CAMILLA",
                CantidadDisponible = 5,
                CantidadTotal = 5,
                ImageUrl = "http://example.com/camilla.jpg"
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("Camilla de Masaje", dto.NombreRecurso);
            Assert.Equal("Camilla portátil para masajes", dto.Descripcion);
            Assert.Equal(5, dto.StockActual);
            Assert.Equal("CAMILLA", dto.Tipo);
            Assert.Equal(5, dto.CantidadDisponible);
            Assert.Equal(5, dto.CantidadTotal);
            Assert.Equal("http://example.com/camilla.jpg", dto.ImageUrl);
        }

        [Fact]
        public void CreateRecursoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Bandas Elásticas",
                Descripcion = "Set de 5 bandas",
                CantidadTotal = 20,
                Tipo = "EQUIPO",
                ImageUrl = "http://example.com/bandas.jpg"
            };

            // Assert
            Assert.Equal("Bandas Elásticas", dto.NombreRecurso);
            Assert.Equal("Set de 5 bandas", dto.Descripcion);
            Assert.Equal(20, dto.CantidadTotal);
            Assert.Equal("EQUIPO", dto.Tipo);
            Assert.Equal("http://example.com/bandas.jpg", dto.ImageUrl);
        }
    }
}
