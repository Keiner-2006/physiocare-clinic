using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Application.DTOs.Diagnostico
{
    public class DiagnosticoDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public string? PacienteNombre { get; set; }
        public int? PlanTratamientoId { get; set; }
        public int CitaId { get; set; }
        public TipoDiagnostico Tipo { get; set; }
        public string? DescripcionPresuntiva { get; set; }
        public string? DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
        public string? Evidencia { get; set; }
        public string? TipoExamen { get; set; }
        public DateTime? FechaExamen { get; set; }
        public string? RutaDocumento { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaConfirmacion { get; set; }
        public string? Observaciones { get; set; }
    }

    public class CreateDiagnosticoDto
    {
        public int PacienteId { get; set; }
        public int? PlanTratamientoId { get; set; }
        public int CitaId { get; set; }
        public string? DescripcionPresuntiva { get; set; }
        public string? CodigoCIE10 { get; set; }
        public string? Observaciones { get; set; }
    }

    public class ConfirmarDiagnosticoDto
    {
        public int DiagnosticoId { get; set; }
        public string? DescripcionConfirmada { get; set; }
        public string? CodigoCIE10 { get; set; }
        public string? Evidencia { get; set; }
        public string? TipoExamen { get; set; }
        public DateTime? FechaExamen { get; set; }
        public string? RutaDocumento { get; set; }
        public string? Observaciones { get; set; }
    }
}
