using FisioTrackWeb.Application.DTOs.Sesiones;

namespace FisioTrackWeb.Application.DTOs.Sesiones
{
    public class SesionDto
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public int PlanTratamientoId { get; set; }
        public int FisioterapeutaId { get; set; }
        public string? NotasSesion { get; set; }
        public string? ProgresoRealizado { get; set; }
        public string? Recomendaciones { get; set; }
        public DateTime FechaHora { get; set; }
        
        // Nuevos campos normativos y de seguimiento
        public DateTime? FechaHoraReal { get; set; }
        public string? CodigoProcedimiento { get; set; }  // Código CUPS
        public string? CodigoDiagnostico { get; set; }    // Código CIE-10
        public string? Estado { get; set; }
        public DateTime? FechaHoraAtencion { get; set; }
        public string? EvolucionPaciente { get; set; }
        public string? MotivoNoAsistencia { get; set; }

        public int SalaId { get; set; }
        public bool Realizada { get; set; }
    }

    public class CreateSesionDto
    {
        public int CitaId { get; set; }
        public int PlanTratamientoId { get; set; }
        public int FisioterapeutaId { get; set; }
        public int SalaId { get; set; }
        public DateTime Fecha { get; set; }
        public string? NotasSesion { get; set; }
        
        // Nuevos campos
        public string? CodigoProcedimiento { get; set; }  // Código CUPS
        public string? CodigoDiagnostico { get; set; }    // Código CIE-10
    }

    /// <summary>
    /// DTO para actualizar una sesión
    /// </summary>
    public class UpdateSesionDto
    {
        public int Id { get; set; }
        
        /// <summary>
        /// Notas clínicas de la sesión
        /// </summary>
        public string? NotasSesion { get; set; }

        /// <summary>
        /// Progreso realizado durante la sesión
        /// </summary>
        public string? ProgresoRealizado { get; set; }

        /// <summary>
        /// Recomendaciones para el paciente
        /// </summary>
        public string? Recomendaciones { get; set; }

        /// <summary>
        /// Evolución del paciente
        /// </summary>
        public string? EvolucionPaciente { get; set; }

        /// <summary>
        /// Código del procedimiento realizado (CUPS)
        /// </summary>
        public string? CodigoProcedimiento { get; set; }

        /// <summary>
        /// Código del diagnóstico (CIE-10)
        /// </summary>
        public string? CodigoDiagnostico { get; set; }

        /// <summary>
        /// Motivo de no asistencia (si aplica)
        /// </summary>
        public string? MotivoNoAsistencia { get; set; }
    }

    /// <summary>
    /// DTO para finalizar una sesión - representa el registro de la ejecución real
    /// </summary>
    public class FinalizarSesionDto
    {
        /// <summary>
        /// ID de la sesión a finalizar
        /// </summary>
        public int SesionId { get; set; }

        /// <summary>
        /// Notas clínicas de la sesión (evaluación, hallazgos, etc.)
        /// </summary>
        public string? NotasSesion { get; set; }

        /// <summary>
        /// Progreso o evolución del paciente durante esta sesión
        /// </summary>
        public string? ProgresoRealizado { get; set; }

        /// <summary>
        /// Recomendaciones para el paciente para después de la sesión
        /// </summary>
        public string? Recomendaciones { get; set; }

        /// <summary>
        /// Evolución del paciente
        /// </summary>
        public string? EvolucionPaciente { get; set; }

        /// <summary>
        /// Indica si la sesión fue completada exitosamente
        /// </summary>
        public bool Realizada { get; set; }

        /// <summary>
        /// Código del procedimiento realizado (CUPS)
        /// </summary>
        public string? CodigoProcedimiento { get; set; }

        /// <summary>
        /// Código del diagnóstico (CIE-10)
        /// </summary>
        public string? CodigoDiagnostico { get; set; }

        /// <summary>
        /// Recursos/materiales utilizados durante la sesión
        /// </summary>
        public List<CreateRecursoUtilizadoDto>? RecursosUtilizados { get; set; }
    }
}
