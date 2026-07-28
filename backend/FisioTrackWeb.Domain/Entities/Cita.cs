using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Domain.Entities
{
    public class Cita : AuditableEntity
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }
        
        [Column("TerapeutaId")]
        public int FisioterapeutaId { get; set; } 
        public Fisioterapeuta? Fisioterapeuta { get; set; }
        
        public DateTimeOffset FechaHoraInicio { get; set; }
        public DateTimeOffset FechaHoraFin { get; set; }
        public string? MotivoCancelacion { get; set; }
        public string? Notas { get; set; }

        public int EstadoCitaId { get; set; }
        public Estado_Citas? EstadoCita { get; set; }

        // Nuevos campos para tipos de cita (Diagnóstico/Sesión)
        public int TipoCitaId { get; set; }
        public TipoCita? TipoCita { get; set; }
        
        public DateTime? FechaHoraDiagnostico { get; set; }
        public string? EstadoDiagnostico { get; set; } // "Pendiente" / "EnEspera" / "Diagnosticado"

        public int? SalaId { get; set; }
        public Sala? Sala { get; set; }

        public ICollection<Cita_Recursos>? RecursosPlanificados { get; set; }
    }
}
