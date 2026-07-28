using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Test.Fixtures;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Catalogos
    /// </summary>
    public class CatalogoDtoTests
    {
        [Fact]
        public void CatalogoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = CatalogoFixture.CreateCatalogoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Masculino", dto.Nombre);
        }

        [Fact]
        public void CatalogoDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = CatalogoFixture.CreateCatalogoDto(id: 5, nombre: "Femenino");

            // Assert
            Assert.Equal(5, dto.Id);
            Assert.Equal("Femenino", dto.Nombre);
        }

        [Fact]
        public void CatalogoDto_DefaultValues_AreCorrect()
        {
            // Arrange & Act
            var dto = new CatalogoDto();

            // Assert
            Assert.Equal(0, dto.Id);
            Assert.Null(dto.Nombre);
        }

        [Fact]
        public void MultipleCatalogos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = CatalogoFixture.CreateMultipleCatalogosDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(3, dtos.Count());
        }
    }
}
