using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using System;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class RecepcionistaDtoTests
    {
        [Fact]
        public void RecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new RecepcionistaDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juana",
                Segundo_Nombre = "María",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "Gómez",
                Telefono = "3001234567",
                CorreoElectronico = "juana.perez@test.com",
                FechaNacimiento = new DateTime(1990, 05, 10),
                Direccion = "Calle 123",
                Genero = new CatalogoDto { Id = 1, Nombre = "Femenino" }
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("123456789", dto.Numero_Documento);
            Assert.Equal("Juana", dto.Primer_Nombre);
            Assert.Equal("María", dto.Segundo_Nombre);
            Assert.Equal("Pérez", dto.Primer_Apellido);
            Assert.Equal("Gómez", dto.Segundo_Apellido);
            Assert.Equal("3001234567", dto.Telefono);
            Assert.Equal("juana.perez@test.com", dto.CorreoElectronico);
            Assert.Equal(new DateTime(1990, 05, 10), dto.FechaNacimiento);
            Assert.Equal("Calle 123", dto.Direccion);
            Assert.NotNull(dto.Genero);
            Assert.Equal("Femenino", dto.Genero.Nombre);
        }

        [Fact]
        public void CreateRecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateRecepcionistaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "987654321",
                Primer_Nombre = "Carlos",
                Primer_Apellido = "Rodriguez",
                Telefono = "3109876543",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "carlos.r@test.com",
                ContactoEmergencia = "3201234567",
                FechaNacimiento = new DateTime(1985, 11, 20),
                Direccion = "Avenida 456",
                GeneroId = 2,
                RolId = 4
            };

            // Assert
            Assert.Equal(1, dto.TipoDocumentoId);
            Assert.Equal("987654321", dto.Numero_Documento);
            Assert.Equal("Carlos", dto.Primer_Nombre);
            Assert.Equal("Rodriguez", dto.Primer_Apellido);
            Assert.Equal("3109876543", dto.Telefono);
            Assert.Equal(1, dto.EstadoCivilId);
            Assert.Equal(1, dto.TipoDeSangreId);
            Assert.Equal("carlos.r@test.com", dto.CorreoElectronico);
            Assert.Equal("3201234567", dto.ContactoEmergencia);
            Assert.Equal(new DateTime(1985, 11, 20), dto.FechaNacimiento);
            Assert.Equal("Avenida 456", dto.Direccion);
            Assert.Equal(2, dto.GeneroId);
            Assert.Equal(4, dto.RolId);
        }

        [Fact]
        public void UpdateRecepcionistaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new UpdateRecepcionistaDto
            {
                Id = 1,
                TipoDocumentoId = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juana",
                Primer_Apellido = "Pérez",
                Telefono = "3009998888", // Updated
                EstadoCivilId = 2, // Updated
                CorreoElectronico = "juana.perez@test.com",
                FechaNacimiento = new DateTime(1990, 05, 10),
                GeneroId = 1,
                RolId = 4
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("3009998888", dto.Telefono);
            Assert.Equal(2, dto.EstadoCivilId);
        }
    }
}
