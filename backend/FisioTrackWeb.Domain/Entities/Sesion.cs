using System;
using System.Collections.Generic;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Domain.Enums;

namespace FisioTrackWeb.Domain.Entities
{
    public class Sesion : AuditableEntity
    {
        public int Id { get; set; }

        public int CitaId { get; set; }
        public Cita? Cita { get; set; }
        
        public int PlanTratamientoId { get; set; }
        public PlanTratamiento? PlanTratamiento { get; set; }

        public int TerapeutaId { get; set; }
        public Fisioterapeuta? Fisioterapeuta { get; set; }

        public int SalaId { get; set; }
        public Sala? Sala { get; set; }

        public DateTime FechaHora { get; set; }

        // Campos de seguimiento normativo
        public DateTime? FechaHoraReal { get; set; }
        public string? CodigoProcedimiento { get; set; }  // Código CUPS
        public string? CodigoDiagnostico { get; set; }    // Código CIE-10
        public EstadoSesion Estado { get; set; } = EstadoSesion.Programada;
        public DateTime? FechaHoraAtencion { get; set; }
        public string? EvolucionPaciente { get; set; }
        public string? MotivoNoAsistencia { get; set; }

        // Campos existentes
        public string? NotasSesion { get; set; }
        public string? ProgresoRealizado { get; set; }
        public string? Recomendaciones { get; set; }
        public bool Realizada { get; set; }

        public ICollection<Sesion_Recursos>? RecursosUtilizados { get; set; }
    }
}
