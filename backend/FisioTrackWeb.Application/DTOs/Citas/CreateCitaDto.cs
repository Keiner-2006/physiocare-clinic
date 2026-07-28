namespace FisioTrackWeb.Application.DTOs.Citas
{
    public class CreateCitaDto
    {
        public int PacienteId { get; set; }
        public int FisioterapeutaId { get; set; }
        public DateTimeOffset FechaHoraInicio { get; set; }
        public DateTimeOffset FechaHoraFin { get; set; }
        public int EstadoCitaId { get; set; }
        public string? Notas { get; set; }
        
        // Nuevo campo para tipo de cita
        public int TipoCitaId { get; set; }
        public int? SalaId { get; set; }
    }
}
