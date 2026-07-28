using FisioTrackWeb.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FisioTrackWeb.Model.Extensiones
{
    public static class HistorialClinicoExtension
    {
        /// <summary>
        /// Proyección del historial clínico del paciente.
        /// - Datos básicos del paciente
        /// - Historia base y diagnóstico actual
        /// - Alergias con observaciones
        /// - Documentos clínicos subidos
        /// </summary>
        /// <param name="historiales">DbSet de Historial_Estatico_Paciente</param>
        /// <param name="context">DbContext para subconsultas relacionadas</param>
        /// <param name="pacienteId">Opcional: filtrar por paciente específico</param>
        /// <returns>IQueryable con la proyección solicitada</returns>
        public static IQueryable<object> ProyeccionHistorialClinico(
             this DbSet<Historial_Estatico_Paciente> historiales,
             ConeccionContext context,
             int pacienteId)
        {
            return historiales
                .Where(h => h.PacienteId == pacienteId)
                .Select(h => new
                {
                    HistorialId = h.Id,
                    h.PacienteId,

                    Paciente = new
                    {
                        h.Paciente.Id,
                        h.Paciente.Primer_Nombre,
                        h.Paciente.Segundo_Nombre,
                        h.Paciente.Primer_Apellido,
                        h.Paciente.Segundo_Apellido,
                        h.Paciente.Numero_Documento,
                        TipoDocumento = h.Paciente.TipoDocumento.TipoDocumento,
                        Genero = h.Paciente.Genero.Nombre_Genero,
                        EstadoCivil = h.Paciente.Estado_Civil.EstadoCivil,
                        TipoDeSangre = h.Paciente.TipoDeSangre != null ? h.Paciente.TipoDeSangre.NombreTipo : null,
                        h.Paciente.Telefono,
                        h.Paciente.CorreoElectronico,
                        h.Paciente.ContactoEmergencia,
                        h.Paciente.Direccion,
                        h.Paciente.FechaNacimiento
                    },

                    h.HistoriaBase,
                    h.DiagnosticoActual,

                    // Documentos clínicos
                    DocumentosClinicos = context.DocumentosClinicosPacientes
                        .Where(d => d.PacienteId == h.PacienteId)
                        .Select(d => new
                        {
                            d.Id,
                            d.NombreArchivo,
                            d.RutaDocumento,
                            d.Descripcion,
                            d.FechaSubidaDocumento,
                            TipoDocumentoClinico = context.TiposDocumentosClinicos
                                .Where(t => t.Id == d.TipoDocumentoClinico)
                                .Select(t => t.NombreDocumento)
                                .FirstOrDefault(),
                            d.SubidoPorUsuarioId
                        }).ToList(),

                    // Plan de tratamiento
                    PlanTratamiento = context.PlanesTratamiento
                        .Where(pt => pt.PacienteId == h.PacienteId)
                        .OrderByDescending(pt => pt.FechaInicio)
                        .Select(pt => new
                        {
                            pt.Id,
                            pt.FechaInicio,
                            pt.FechaFin,
                            pt.FechaFinalizacion,
                            pt.SesionesProgramadas,
                            pt.FrecuenciaSemanal,
                            Estado = pt.EstadoPlanTratamiento != null ? pt.EstadoPlanTratamiento.NombreEstadoTratamientos : null,
                            TipoTerapia = pt.TiposTerapia != null ? pt.TiposTerapia.NombreTerapia : null,
                            DescripcionTerapia = pt.TiposTerapia != null ? pt.TiposTerapia.Descripcion : null,
                            DuracionEstandar = pt.TiposTerapia != null ? pt.TiposTerapia.Duracion_Estandar : (TimeSpan?)null
                        })
                        .FirstOrDefault()
                });
        }
    }
}
