using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace FisioTrackWeb.Model
{
    public class Cita
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        [ForeignKey("PacienteId")]
        public Paciente? Paciente { get; set; }
        public int TerapeutaId { get; set; }
        [ForeignKey("TerapeutaId")]
        public Terapeuta? Terapeuta { get; set; }
        public DateTimeOffset FechaHoraInicio { get; set; }
        public DateTimeOffset FechaHoraFin { get; set; }
        public string? MotivoCancelacion { get; set; }
        public string? Notas { get; set; }

        public int EstadoCitaId { get; set; }
        [ForeignKey("EstadoCitaId")]
        public Estado_Citas? EstadoCita { get; set; }

        public ICollection<Cita_Recursos>? RecursosPlanificados { get; set; }
    }
}
