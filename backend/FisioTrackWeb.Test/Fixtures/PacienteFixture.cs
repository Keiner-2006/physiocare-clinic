using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture para crear datos de prueba de Pacientes
    /// Reutilizable en múltiples tests
    /// </summary>
    public class PacienteFixture
    {
        public static Paciente CreateValidPaciente(
            int id = 1,
            string numeroDocumento = "123456789",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new Paciente
            {
                Id = id,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Segundo_Nombre = "Carlos",
                Primer_Apellido = primerApellido,
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                CorreoElectronico = $"{primerNombre.ToLower()}@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = "Calle 123 #45-67",
                Eps = "EPS Salud",
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = true,
                FechaConsentimientos = DateTime.Now
            };
        }

        public static PacienteDto CreateValidPacienteDto(
            int id = 1,
            string numeroDocumento = "123456789",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new PacienteDto
            {
                Id = id,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Segundo_Nombre = "Carlos",
                Primer_Apellido = primerApellido,
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                CorreoElectronico = $"{primerNombre.ToLower()}@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = "Calle 123 #45-67",
                Eps = "EPS Salud",
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = true,
                FechaConsentimientos = DateTime.Now
            };
        }

        public static CreatePacienteDto CreateValidCreatePacienteDto(
            string numeroDocumento = "123456789",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new CreatePacienteDto
            {
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Segundo_Nombre = "Carlos",
                Primer_Apellido = primerApellido,
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                CorreoElectronico = $"{primerNombre.ToLower()}@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = "Calle 123 #45-67",
                Eps = "EPS Salud",
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = true
            };
        }

        public static UpdatePacienteDto CreateValidUpdatePacienteDto(
            int id = 1,
            string numeroDocumento = "123456789",
            string primerNombre = "Juan",
            string primerApellido = "Pérez")
        {
            return new UpdatePacienteDto
            {
                Id = id,
                Numero_Documento = numeroDocumento,
                Primer_Nombre = primerNombre,
                Segundo_Nombre = "Carlos",
                Primer_Apellido = primerApellido,
                Segundo_Apellido = "García",
                Telefono = "3001234567",
                CorreoElectronico = $"{primerNombre.ToLower()}@example.com",
                FechaNacimiento = new DateTime(1990, 1, 1),
                Direccion = "Calle 123 #45-67",
                Eps = "EPS Salud",
                TieneSeguro = true,
                NombreSeguro = "Seguro Vida",
                ConsentimientoTratamiento = true,
                ConsentimientoRIPS = true,
                ConsentimientoInteroperabilidad = true
            };
        }

        public static List<Paciente> CreateMultiplePacientes(int count = 5)
        {
            var pacientes = new List<Paciente>();
            for (int i = 1; i <= count; i++)
            {
                pacientes.Add(CreateValidPaciente(
                    id: i,
                    numeroDocumento: $"1234567{i:D2}",
                    primerNombre: $"Paciente{i}",
                    primerApellido: $"Apellido{i}"
                ));
            }
            return pacientes;
        }

        public static List<PacienteDto> CreateMultiplePacientesDto(int count = 5)
        {
            var pacientes = new List<PacienteDto>();
            for (int i = 1; i <= count; i++)
            {
                pacientes.Add(CreateValidPacienteDto(
                    id: i,
                    numeroDocumento: $"1234567{i:D2}",
                    primerNombre: $"Paciente{i}",
                    primerApellido: $"Apellido{i}"
                ));
            }
            return pacientes;
        }
    }
}
