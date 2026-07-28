using FisioTrackWeb.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FisioTrackWeb.Model.Extensiones
{
    public static class CitasExtension
    {
        /// <summary>
        /// Proyección de citas agendadas para un terapeuta específico.
        /// Devuelve: número de documento del paciente, primer nombre + primer apellido,
        /// fechas, notas y estado de la cita.
        /// </summary>
        public static IQueryable<object> ProyeccionCitasPorTerapeuta(
            this DbSet<Cita> citas,
            int terapeutaId)
        {
            return citas
                .Where(c => c.TerapeutaId == terapeutaId)
                .Include(c => c.Paciente)
                .Include(c => c.EstadoCita)
                .Select(c => new
                {
                    c.Id,
                    NumeroDocumentoPaciente = c.Paciente != null ? c.Paciente.Numero_Documento : null,
                    NombrePaciente = c.Paciente != null ? (c.Paciente.Primer_Nombre + " " + c.Paciente.Primer_Apellido) : null,
                    c.Notas,
                    EstadoCita = c.EstadoCita != null ? c.EstadoCita.NombreEstado : null,
                     c.FechaHoraInicio,
                     c.FechaHoraFin
                });
        }
    }
}
