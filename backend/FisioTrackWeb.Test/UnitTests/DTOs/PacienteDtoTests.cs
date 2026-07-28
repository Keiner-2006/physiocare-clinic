using FisioTrackWeb.Application.DTOs.Pacientes;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para PacienteDto
    /// Demuestra cómo testear DTOs y validar sus propiedades
    /// </summary>
    public class PacienteDtoTests
    {
        [Fact]
        public void PacienteDto_WithValidData_CreatesSuccessfully()
        {
            // ARRANGE & ACT
            var paciente = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Segundo_Nombre = "Carlos",
                Primer_Apellido = "Pérez",
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = "Calle 123 #45-67",
                Diagnosticado = false,
                Eps = "EPS Salud",
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = true,
                FechaConsentimientos = DateTime.Now
            };

            // ASSERT
            Assert.NotNull(paciente);
            Assert.Equal(1, paciente.Id);
            Assert.Equal("Juan", paciente.Primer_Nombre);
            Assert.Equal("123456789", paciente.Numero_Documento);
            Assert.True(paciente.ConsentimientoTratamiento);
        }

        [Fact]
        public void PacienteDto_WithNullableFields_AllowsNullValues()
        {
            // ARRANGE & ACT
            var paciente = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Segundo_Nombre = null, // Nullable
                Primer_Apellido = "Pérez",
                Segundo_Apellido = null, // Nullable
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = null, // Nullable
                Genero = null, // Nullable
                TipoDocumento = null, // Nullable
                EstadoCivil = null, // Nullable
                Diagnosticado = false,
                Eps = null, // Nullable
                NombreSeguro = null, // Nullable
                FechaConsentimientos = null // Nullable
            };

            // ASSERT
            Assert.Null(paciente.Segundo_Nombre);
            Assert.Null(paciente.Direccion);
            Assert.Null(paciente.Genero);
            Assert.NotNull(paciente.Primer_Nombre);
        }

        [Fact]
        public void PacienteDto_CanBeModified()
        {
            // ARRANGE
            var paciente = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1)
            };

            // ACT
            paciente.Primer_Nombre = "Carlos";
            paciente.Telefono = "3009876543";

            // ASSERT
            Assert.Equal("Carlos", paciente.Primer_Nombre);
            Assert.Equal("3009876543", paciente.Telefono);
        }

        [Fact]
        public void PacienteDto_WithConsentimientos_ValidatesCorrectly()
        {
            // ARRANGE & ACT
            var paciente = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = false,
                ConsentimientoInteroperabilidad = true
            };

            // ASSERT
            Assert.True(paciente.ConsentimientoTratamiento);
            Assert.False(paciente.ConsentimientoRIPS);
            Assert.True(paciente.ConsentimientoInteroperabilidad);
        }

        [Fact]
        public void PacienteDto_WithDiagnostico_ValidatesCorrectly()
        {
            // ARRANGE & ACT
            var pacienteDiagnosticado = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Diagnosticado = true
            };

            var pacienteSinDiagnostico = new PacienteDto
            {
                Id = 2,
                Numero_Documento = "987654321",
                Primer_Nombre = "María",
                Primer_Apellido = "García",
                Telefono = "3009876543",
                CorreoElectronico = "maria@example.com",
                FechaNacimiento = new DateTime(1992, 5, 15),
                Diagnosticado = false
            };

            // ASSERT
            Assert.True(pacienteDiagnosticado.Diagnosticado);
            Assert.False(pacienteSinDiagnostico.Diagnosticado);
        }

        [Fact]
        public void PacienteDto_WithSeguro_ValidatesCorrectly()
        {
            // ARRANGE & ACT
            var pacienteConSeguro = new PacienteDto
            {
                Id = 1,
                Numero_Documento = "123456789",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida Plus"
            };

            var pacienteSinSeguro = new PacienteDto
            {
                Id = 2,
                Numero_Documento = "987654321",
                Primer_Nombre = "María",
                Primer_Apellido = "García",
                Telefono = "3009876543",
                CorreoElectronico = "maria@example.com",
                FechaNacimiento = new DateTime(1992, 5, 15),
                TieneSeguro = false,
                NombreSeguro = null
            };

            // ASSERT
            Assert.True(pacienteConSeguro.TieneSeguro);
            Assert.Equal("Seguro Vida Plus", pacienteConSeguro.NombreSeguro);
            Assert.False(pacienteSinSeguro.TieneSeguro);
            Assert.Null(pacienteSinSeguro.NombreSeguro);
        }
    }
}
