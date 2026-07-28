using System;

namespace FisioTrackWeb.Domain.Entities
{
    public class ListaEsperaDiagnostico
    {
        public long Id { get; set; }
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Prioridad { get; set; } // 1=Normal, 2=Urgente
        public string? Notas { get; set; }
        public string Estado { get; set; } = "Pendiente"; // "Pendiente" / "Asignado" / "Cancelado"
        public int? FisioterapeutaAsignadoId { get; set; }
        public Fisioterapeuta? FisioterapeutaAsignado { get; set; }
        public DateTime? FechaAsignacion { get; set; }
    }
}
