using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class PlanTratamiento
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }

        public int TiposTerapiaId { get; set; }
        [ForeignKey("TiposTerapiaId")]
        public TiposTerapia? TiposTerapia { get; set; }

        public int EstadoPlanTratamientoId { get; set; }
        [ForeignKey("EstadoPlanTratamientoId")]
        public Estado_PlanTratamiento? EstadoPlanTratamiento { get; set; }

        public int SesionesProgramadas { get; set; }
        public int FrecuenciaSemanal { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime? FechaFinalizacion { get; set; } // Puede ser null si aún no ha terminado
    }
}
