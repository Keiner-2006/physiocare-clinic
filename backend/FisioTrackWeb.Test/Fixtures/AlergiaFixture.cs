using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class AlergiaFixture
    {
        // Entidades
        public static Alergia CreateAlergia(int id = 1, string nombreAlergia = "Penicilina")
        {
            return new Alergia
            {
                Id = id,
                NombreAlergia = nombreAlergia
            };
        }

        public static IEnumerable<Alergia> CreateMultipleAlergias()
        {
            return new List<Alergia>
            {
                new Alergia { Id = 1, NombreAlergia = "Penicilina" },
                new Alergia { Id = 2, NombreAlergia = "Polen" },
                new Alergia { Id = 3, NombreAlergia = "Ácaros" }
            };
        }

        public static Historial_Alergias CreateHistorialAlergia(
            int id = 1,
            int historialEstaticoPacienteId = 1,
            int alergiaId = 1,
            string observaciones = "Alergia severa")
        {
            return new Historial_Alergias
            {
                Id = id,
                HistorialEstaticoPacienteId = historialEstaticoPacienteId,
                AlergiaId = alergiaId,
                Observaciones = observaciones,
                Alergia = CreateAlergia(alergiaId)
            };
        }

        public static Historial_Estatico_Paciente CreateHistorialEstaticoPaciente(
            int id = 1,
            int pacienteId = 1,
            string diagnosticoActual = "Paciente estable")
        {
            return new Historial_Estatico_Paciente
            {
                Id = id,
                PacienteId = pacienteId,
                DiagnosticoActual = diagnosticoActual
            };
        }

        // DTOs
        public static AlergiaDto CreateAlergiaDto(int id = 1, string nombreAlergia = "Penicilina", string descripcion = "Alergia severa")
        {
            return new AlergiaDto
            {
                Id = id,
                NombreAlergia = nombreAlergia,
                Descripcion = descripcion
            };
        }

        public static IEnumerable<AlergiaDto> CreateMultipleAlergiasDto()
        {
            return new List<AlergiaDto>
            {
                new AlergiaDto { Id = 1, NombreAlergia = "Penicilina", Descripcion = "Alergia a antibióticos" },
                new AlergiaDto { Id = 2, NombreAlergia = "Polen", Descripcion = "Alergia estacional" },
                new AlergiaDto { Id = 3, NombreAlergia = "Ácaros", Descripcion = "Alergia ambiental" }
            };
        }

        public static CreateAlergiaPacienteDto CreateCreateAlergiaPacienteDto(
            int pacienteId = 1,
            int alergiaId = 1,
            string? observaciones = "Observación de prueba")
        {
            return new CreateAlergiaPacienteDto
            {
                PacienteId = pacienteId,
                AlergiaId = alergiaId,
                Observaciones = observaciones
            };
        }

        // DTOs inválidos para testing de validación
        public static CreateAlergiaPacienteDto CreateCreateAlergiaPacienteDtoWithInvalidPacienteId()
        {
            return new CreateAlergiaPacienteDto
            {
                PacienteId = 0, // Inválido
                AlergiaId = 1,
                Observaciones = "Observación"
            };
        }

        public static CreateAlergiaPacienteDto CreateCreateAlergiaPacienteDtoWithInvalidAlergiaId()
        {
            return new CreateAlergiaPacienteDto
            {
                PacienteId = 1,
                AlergiaId = 0, // Inválido
                Observaciones = "Observación"
            };
        }
    }
}
