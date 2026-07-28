namespace FisioTrackWeb.Application.DTOs.Citas
{
    public class UpdateDiagnosticoDto
    {
        public string EstadoDiagnostico { get; set; } // "Pendiente", "EnEspera", "Diagnosticado"
        public DateTime? FechaHoraDiagnostico { get; set; }
    }
}
