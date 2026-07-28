using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Recepcionistas
    /// </summary>
    public class RecepcionistasDtoTests
    {
        [Fact]
        public void RecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = RecepcionistasFixture.CreateRecepcionistaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("1234567890", dto.Numero_Documento);
            Assert.Equal("Maria", dto.Primer_Nombre);
            Assert.Equal("Eugenia", dto.Segundo_Nombre);
            Assert.Equal("Garcia", dto.Primer_Apellido);
            Assert.Equal("Lopez", dto.Segundo_Apellido);
            Assert.Equal("3001234567", dto.Telefono);
            Assert.Equal("maria.garcia@fisiotrack.com", dto.CorreoElectronico);
            Assert.Equal(new DateTime(1990, 5, 15), dto.FechaNacimiento);
            Assert.Equal("Calle 123 # 45-67", dto.Direccion);
            Assert.NotNull(dto.Genero);
        }

        [Fact]
        public void CreateRecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = RecepcionistasFixture.CreateCreateRecepcionistaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.TipoDocumentoId);
            Assert.Equal("1234567890", dto.Numero_Documento);
            Assert.Equal("Maria", dto.Primer_Nombre);
            Assert.Equal("Eugenia", dto.Segundo_Nombre);
            Assert.Equal("Garcia", dto.Primer_Apellido);
            Assert.Equal("Lopez", dto.Segundo_Apellido);
            Assert.Equal("3001234567", dto.Telefono);
            Assert.Equal(1, dto.EstadoCivilId);
            Assert.Equal(1, dto.TipoDeSangreId);
            Assert.Equal("maria.garcia@fisiotrack.com", dto.CorreoElectronico);
            Assert.Equal("Juan Garcia - 3101234567", dto.ContactoEmergencia);
            Assert.Equal(new DateTime(1990, 5, 15), dto.FechaNacimiento);
            Assert.Equal("Calle 123 # 45-67", dto.Direccion);
            Assert.Equal(1, dto.GeneroId);
            Assert.Equal(4, dto.RolId);
        }

        [Fact]
        public void UpdateRecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = RecepcionistasFixture.CreateUpdateRecepcionistaDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Perez", dto.Segundo_Apellido); // Updated value
            Assert.Equal("3009876543", dto.Telefono); // Updated value
        }

        [Fact]
        public void MultipleRecepcionistas_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = RecepcionistasFixture.CreateMultipleRecepcionistaDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void RecepcionistaDto_SegundoNombre_CanBeNull()
        {
            // Arrange & Act
            var dto = new RecepcionistaDto
            {
                Id = 1,
                Numero_Documento = "1234567890",
                Primer_Nombre = "Maria",
                Primer_Apellido = "Garcia",
                Telefono = "3001234567",
                CorreoElectronico = "maria.garcia@test.com",
                FechaNacimiento = new DateTime(1990, 5, 15)
            };

            // Assert
            Assert.Null(dto.Segundo_Nombre);
            Assert.Null(dto.Segundo_Apellido);
            Assert.Null(dto.Direccion);
        }

        [Fact]
        public void CreateRecepcionistaDto_DefaultRolId_IsFour()
        {
            // Arrange & Act
            var dto = new CreateRecepcionistaDto();

            // Assert
            Assert.Equal(4, dto.RolId);
        }

        [Fact]
        public void RecepcionistaDto_FechaNacimiento_IsValid()
        {
            // Arrange
            var dto = RecepcionistasFixture.CreateRecepcionistaDto();

            // Assert
            Assert.True(dto.FechaNacimiento < DateTime.Now);
            Assert.True(dto.FechaNacimiento > DateTime.Now.AddYears(-100));
        }
    }
}
