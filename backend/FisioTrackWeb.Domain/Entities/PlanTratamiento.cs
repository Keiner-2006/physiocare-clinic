using System;
using System.Collections.Generic;
using FisioTrackWeb.Domain.Common;

namespace FisioTrackWeb.Domain.Entities
{
    public class PlanTratamiento : AuditableEntity
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public int TiposTerapiaId { get; set; }
        public TiposTerapia? TiposTerapia { get; set; }

        public int EstadoPlanTratamientoId { get; set; }
        public Estado_PlanTratamiento? EstadoPlanTratamiento { get; set; }

        // Nuevos campos para el fisioterapeuta responsable y gestión del plan
        public int FisioterapeutaResponsableId { get; set; }
        public Fisioterapeuta? FisioterapeutaResponsable { get; set; }

        public bool PermiteOtrosProfesionales { get; set; } = false;
        public bool EsCasoComplejo { get; set; } = false;
        public int? SesionesAntesReevaluacion { get; set; }

        public int SesionesProgramadas { get; set; }
        public int FrecuenciaSemanal { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaProyeccionFin { get; set; }
        public DateTime? FechaFinalizacion { get; set; }

        // Nuevos campos para seguimiento y cierre del plan
        public DateTime? FechaRealCierre { get; set; }
        public int SesionesRealizadas { get; set; }
        public DateTime? ProximaReevaluacion { get; set; }
        public bool RequiereReevaluacion { get; set; } = false;

        public decimal ValorTotal { get; set; }
        public decimal SaldoPendiente { get; set; }
        public EstadoPago EstadoPago { get; set; }

        public ICollection<TransaccionPago>? Pagos { get; set; }
    }
}
