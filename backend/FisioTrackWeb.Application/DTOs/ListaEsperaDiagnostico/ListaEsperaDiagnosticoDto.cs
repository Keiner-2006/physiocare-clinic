using FisioTrackWeb.Application.DTOs.Pacientes;

namespace FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico
{
    public class ListaEsperaDiagnosticoDto
    {
        public long Id { get; set; }
        public int PacienteId { get; set; }
        public PacienteDto? Paciente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Prioridad { get; set; }
        public string? Notas { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public int? FisioterapeutaAsignadoId { get; set; }
        public string? FisioterapeutaAsignadoNombre { get; set; }
        public DateTime? FechaAsignacion { get; set; }
    }
}
