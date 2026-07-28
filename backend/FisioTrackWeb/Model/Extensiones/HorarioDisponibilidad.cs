using FisioTrackWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Model.Extensiones
{
    public static class HorarioDisponibilidad
    {
        /// <summary>
        /// Devuelve una proyección completa de terapeutas disponibles
        /// para un tipo de terapia específico, incluyendo sus especialidades
        /// y los horarios disponibles según el día de la semana.
        /// </summary>
        public static IQueryable<object> ProyeccionDisponibilidadPorTerapia(
            this DbSet<Horario_Disponibilidad> horarios,
            ConeccionContext context,
            int tipoTerapiaId,
            DayOfWeek? diaSemana = null)
        {
            // Relación TipoTerapia → Especialidades que pueden atenderla
            var especialidadesCompatibles = context.Set<TerapiaEspecialidad>()
                .Where(te => te.TipoTerapiaId == tipoTerapiaId)
                .Select(te => te.EspecialidadId);

            // Relación Especialidad → Terapeutas que la tienen
            var terapeutasCompatibles = context.Set<Terapeuta_Especialidad>()
                .Where(te => especialidadesCompatibles.Contains(te.EspecialidadId))
                .Select(te => te.TerapeutaId);

            // Consulta principal de horarios disponibles
            var query = horarios
                .Include(h => h.Terapeuta)
                    .ThenInclude(t => t.Terapeutas_Especialidades)
                        .ThenInclude(te => te.Especialidad)
                .Include(h => h.Terapeuta)
                    .ThenInclude(t => t.Genero)
                .Where(h =>
                    terapeutasCompatibles.Contains(h.TerapeutaId) &&
                    h.Disponible == true);

            // Filtrar por día de la semana si se especifica
            if (diaSemana.HasValue)
            {
                query = query.Where(h => h.DiaSemana == diaSemana.Value);
            }

            // Proyección final con datos útiles para el frontend
            return query.Select(h => new
            {
                // Información del horario
                HorarioId = h.Id,
                h.TerapeutaId,
                h.DiaSemana,
                h.HoraInicio,
                h.HoraFin,
                h.Disponible
            });
        }

        /// <summary>
        /// Permite obtener horarios disponibles filtrando por terapeuta, día y rango de horas.
        /// </summary>
        public static IQueryable<Horario_Disponibilidad> BuscarHorariosDisponibles(
            this DbSet<Horario_Disponibilidad> horarios,
            int? terapeutaId = null,
            DayOfWeek? diaSemana = null,
            TimeSpan? horaInicio = null,
            TimeSpan? horaFin = null)
        {
            var query = horarios.Where(h => h.Disponible == true);

            if (terapeutaId.HasValue)
                query = query.Where(h => h.TerapeutaId == terapeutaId.Value);

            if (diaSemana.HasValue)
                query = query.Where(h => h.DiaSemana == diaSemana.Value);

            if (horaInicio.HasValue && horaFin.HasValue)
                query = query.Where(h =>
                    h.HoraInicio >= horaInicio.Value &&
                    h.HoraFin <= horaFin.Value);

            return query.Include(h => h.Terapeuta);
        }
    }
}
