using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Fisioterapeutas
    /// </summary>
    public class FisioterapeutaDtoTests
    {
        #region FisioterapeutaDto Tests

        [Fact]
        public void FisioterapeutaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = FisioterapeutaFixture.CreateFisioterapeutaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("12345678", dto.Numero_Documento);
            Assert.Equal("Juan", dto.Primer_Nombre);
            Assert.Equal("Pérez", dto.Primer_Apellido);
            Assert.Equal("3001234567", dto.Telefono);
            Assert.Equal("juan@fisiotrack.com", dto.CorreoElectronico);
        }

        [Fact]
        public void FisioterapeutaDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = FisioterapeutaFixture.CreateFisioterapeutaDto(
                id: 5, 
                numeroDocumento: "99999999",
                primerNombre: "Carlos",
                primerApellido: "López");

            // Assert
            Assert.Equal(5, dto.Id);
            Assert.Equal("99999999", dto.Numero_Documento);
            Assert.Equal("Carlos", dto.Primer_Nombre);
            Assert.Equal("López", dto.Primer_Apellido);
        }

        [Fact]
        public void FisioterapeutaDto_DefaultValues_AreCorrect()
        {
            // Arrange & Act
            var dto = new FisioterapeutaDto();

            // Assert
            Assert.Equal(0, dto.Id);
            Assert.Null(dto.Numero_Documento);
            Assert.Null(dto.Primer_Nombre);
            Assert.Null(dto.Primer_Apellido);
            Assert.Null(dto.Telefono);
            Assert.Null(dto.CorreoElectronico);
        }

        #endregion

        #region CreateFisioterapeutaDto Tests

        [Fact]
        public void CreateFisioterapeutaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = FisioterapeutaFixture.CreateCreateFisioterapeutaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.TipoDocumentoId);
            Assert.Equal("12345678", dto.Numero_Documento);
            Assert.Equal("Juan", dto.Primer_Nombre);
            Assert.Equal("Pérez", dto.Primer_Apellido);
            Assert.Equal("3001234567", dto.Telefono);
            Assert.Equal(2, dto.EspecialidadesIds.Count);
        }

        [Fact]
        public void CreateFisioterapeutaDto_WithEmptyEspecialidadesIds_SetsEmptyList()
        {
            // Arrange & Act
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                CorreoElectronico = "juan@fisiotrack.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                GeneroId = 1,
                EspecialidadesIds = new System.Collections.Generic.List<int>()
            };

            // Assert
            Assert.NotNull(dto.EspecialidadesIds);
            Assert.Empty(dto.EspecialidadesIds);
        }

        #endregion

        #region HorarioDisponibilidadDto Tests

        [Fact]
        public void HorarioDisponibilidadDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = FisioterapeutaFixture.CreateHorarioDisponibilidadDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.FisioterapeutaId);
            Assert.Equal("Juan Pérez", dto.NombreFisioterapeuta);
            Assert.Equal(DayOfWeek.Monday, dto.DiaSemana);
            Assert.Equal(new TimeSpan(8, 0, 0), dto.HoraInicio);
            Assert.Equal(new TimeSpan(17, 0, 0), dto.HoraFin);
            Assert.True(dto.Disponible);
        }

        [Fact]
        public void HorarioDisponibilidadDto_WithDifferentData_SetsCorrectly()
        {
            // Arrange & Act
            var dto = new HorarioDisponibilidadDto
            {
                Id = 5,
                FisioterapeutaId = 2,
                NombreFisioterapeuta = "María García",
                DiaSemana = DayOfWeek.Friday,
                HoraInicio = new TimeSpan(9, 0, 0),
                HoraFin = new TimeSpan(18, 0, 0),
                Disponible = false
            };

            // Assert
            Assert.Equal(5, dto.Id);
            Assert.Equal(2, dto.FisioterapeutaId);
            Assert.Equal(DayOfWeek.Friday, dto.DiaSemana);
            Assert.False(dto.Disponible);
        }

        #endregion

        #region CreateHorarioDto Tests

        [Fact]
        public void CreateHorarioDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = FisioterapeutaFixture.CreateCreateHorarioDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.FisioterapeutaId);
            Assert.Equal(DayOfWeek.Monday, dto.DiaSemana);
            Assert.Equal(new TimeSpan(8, 0, 0), dto.HoraInicio);
            Assert.Equal(new TimeSpan(17, 0, 0), dto.HoraFin);
            Assert.True(dto.Disponible);
        }

        #endregion

        #region Collection Tests

        [Fact]
        public void MultipleFisioterapeutaDtos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = FisioterapeutaFixture.CreateMultipleFisioterapeutaDtos();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void MultipleHorarioDisponibilidadDtos_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = FisioterapeutaFixture.CreateMultipleHorarioDisponibilidadDtos();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        #endregion
    }
}
