using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Test.Fixtures;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Especialidades
    /// </summary>
    public class EspecialidadDtoTests
    {
        #region EspecialidadDto Tests

        [Fact]
        public void EspecialidadDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = EspecialidadFixture.CreateEspecialidadDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Fisioterapia Respiratoria", dto.NombreEspecialidad);
            Assert.Equal("Tratamiento de enfermedades respiratorias", dto.Descripcion);
        }

        [Fact]
        public void EspecialidadDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = EspecialidadFixture.CreateEspecialidadDto(
                id: 5, 
                nombreEspecialidad: "Fisioterapia Neurológica",
                descripcion: "Tratamiento neurológico");

            // Assert
            Assert.Equal(5, dto.Id);
            Assert.Equal("Fisioterapia Neurológica", dto.NombreEspecialidad);
            Assert.Equal("Tratamiento neurológico", dto.Descripcion);
        }

        [Fact]
        public void EspecialidadDto_DefaultValues_AreNullOrZero()
        {
            // Arrange & Act
            var dto = new EspecialidadDto();

            // Assert
            Assert.Equal(0, dto.Id);
            Assert.Null(dto.NombreEspecialidad);
            Assert.Null(dto.Descripcion);
        }

        #endregion

        #region CreateEspecialidadDto Tests

        [Fact]
        public void CreateEspecialidadDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = EspecialidadFixture.CreateCreateEspecialidadDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal("Fisioterapia Respiratoria", dto.NombreEspecialidad);
            Assert.Equal("Tratamiento de enfermedades respiratorias", dto.Descripcion);
        }

        [Fact]
        public void CreateEspecialidadDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = EspecialidadFixture.CreateCreateEspecialidadDto(
                nombreEspecialidad: "Fisioterapia Deportiva",
                descripcion: "Tratamiento de lesiones deportivas");

            // Assert
            Assert.Equal("Fisioterapia Deportiva", dto.NombreEspecialidad);
            Assert.Equal("Tratamiento de lesiones deportivas", dto.Descripcion);
        }

        [Fact]
        public void CreateEspecialidadDto_DefaultValues_AreNull()
        {
            // Arrange & Act
            var dto = new CreateEspecialidadDto();

            // Assert
            Assert.Null(dto.NombreEspecialidad);
            Assert.Null(dto.Descripcion);
        }

        #endregion

        #region Collection Tests

        [Fact]
        public void MultipleEspecialidadDtos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = EspecialidadFixture.CreateMultipleEspecialidadesDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(3, dtos.Count());
        }

        [Fact]
        public void MultipleEspecialidadDtos_HaveCorrectData()
        {
            // Arrange
            var dtos = EspecialidadFixture.CreateMultipleEspecialidadesDto().ToList();

            // Assert
            Assert.Equal("Fisioterapia Respiratoria", dtos[0].NombreEspecialidad);
            Assert.Equal("Fisioterapia Neurológica", dtos[1].NombreEspecialidad);
            Assert.Equal("Fisioterapia Deportiva", dtos[2].NombreEspecialidad);
        }

        #endregion
    }
}
