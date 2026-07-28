using System.Collections.Generic;
using FisioTrackWeb.Application.DTOs.TiposCita;

namespace FisioTrackWeb.Application.DTOs.Citas
{
    public class CitaDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int FisioterapeutaId { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public int EstadoCitaId { get; set; }
        public string? Notas { get; set; }
        public string? MotivoCancelacion { get; set; }
        public List<RecursoPlanificadoDto>? RecursosPlanificados { get; set; }
        
        // Nuevos campos para tipos de cita
        public int TipoCitaId { get; set; }
        public TipoCitaDto? TipoCita { get; set; }
        public DateTime? FechaHoraDiagnostico { get; set; }
        public string? EstadoDiagnostico { get; set; }
        public int? SalaId { get; set; }
    }
}
