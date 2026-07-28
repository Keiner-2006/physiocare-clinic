using System;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Domain.Entities
{
    public class Diagnostico : AuditableEntity
    {
        public int Id { get; set; }
        
        // Relaciones
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }
        
        public int? PlanTratamientoId { get; set; }
        public PlanTratamiento? PlanTratamiento { get; set; }
        
        public int CitaId { get; set; }
        public Cita? Cita { get; set; }
        
        // Tipo de diagnóstico
        public TipoDiagnostico Tipo { get; set; }
        
        // Descripciones
        public string? DescripcionPresuntiva { get; set; }
        public string? DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
        
        // Evidencia/Exámenes
        public string? Evidencia { get; set; }
        public string? TipoExamen { get; set; }  // Radiografía, Resonancia, Laboratorio
        public DateTime? FechaExamen { get; set; }
        public string? RutaDocumento { get; set; }
        
        // Seguimiento
        public bool EstaActivo { get; set; } = true;
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaConfirmacion { get; set; }
        public string? Observaciones { get; set; }
    }

    public enum TipoDiagnostico
    {
        Presuntivo = 0,
        Confirmado = 1,
        Revision = 2
    }
}
