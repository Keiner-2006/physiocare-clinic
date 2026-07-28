using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture para crear datos de prueba de Citas
    /// Reutilizable en múltiples tests
    /// </summary>
    public class CitaFixture
    {
        public static Cita CreateValidCita(
            int id = 1,
            int pacienteId = 1,
            int fisioterapeutaId = 1,
            int tipoCitaId = 1)
        {
            return new Cita
            {
                Id = id,
                PacienteId = pacienteId,
                FisioterapeutaId = fisioterapeutaId,
                TipoCitaId = tipoCitaId,
                FechaHoraInicio = DateTimeOffset.Now.AddDays(1),
                FechaHoraFin = DateTimeOffset.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1,
                Notas = "Cita de prueba"
            };
        }

        public static CitaDto CreateValidCitaDto(
            int id = 1,
            int pacienteId = 1,
            int fisioterapeutaId = 1,
            int tipoCitaId = 1)
        {
            return new CitaDto
            {
                Id = id,
                PacienteId = pacienteId,
                FisioterapeutaId = fisioterapeutaId,
                TipoCitaId = tipoCitaId,
                FechaHoraInicio = DateTime.Now.AddDays(1),
                FechaHoraFin = DateTime.Now.AddDays(1).AddMinutes(45),
                EstadoCitaId = 1,
                Notas = "Cita de prueba"
            };
        }

        public static List<Cita> CreateMultipleCitas(int count = 5)
        {
            var citas = new List<Cita>();
            for (int i = 1; i <= count; i++)
            {
                citas.Add(CreateValidCita(
                    id: i,
                    pacienteId: i,
                    fisioterapeutaId: (i % 3) + 1
                ));
            }
            return citas;
        }

        public static List<CitaDto> CreateMultipleCitasDto(int count = 5)
        {
            var citas = new List<CitaDto>();
            for (int i = 1; i <= count; i++)
            {
                citas.Add(CreateValidCitaDto(
                    id: i,
                    pacienteId: i,
                    fisioterapeutaId: (i % 3) + 1
                ));
            }
            return citas;
        }
    }
}
