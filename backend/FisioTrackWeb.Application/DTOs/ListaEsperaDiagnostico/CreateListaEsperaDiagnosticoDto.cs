namespace FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico
{
    public class CreateListaEsperaDiagnosticoDto
    {
        public int PacienteId { get; set; }
        public int Prioridad { get; set; } = 1; // 1=Normal, 2=Urgente
        public string? Notas { get; set; }
    }
}
