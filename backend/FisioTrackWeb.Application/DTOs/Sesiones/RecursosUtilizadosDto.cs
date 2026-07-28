using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Application.DTOs.Sesiones
{
    public class RecursoUtilizadoDto
    {
        public int Id { get; set; }
        public int RecursoTerapiaId { get; set; }
        public string? NombreRecurso { get; set; }
        public int CantidadUtilizada { get; set; }
    }

    public class CreateRecursoUtilizadoDto
    {
        public int RecursoTerapiaId { get; set; }
        public int CantidadUtilizada { get; set; }
    }

    public class SesionConRecursosDto
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public int PlanTratamientoId { get; set; }
        public int FisioterapeutaId { get; set; }
        public string? NotasSesion { get; set; }
        public string? ProgresoRealizado { get; set; }
        public string? Recomendaciones { get; set; }
        public DateTime FechaHora { get; set; }
        
        // Nuevos campos normativos y de seguimiento
        public DateTime? FechaHoraReal { get; set; }
        public string? CodigoProcedimiento { get; set; }  // Código CUPS
        public string? CodigoDiagnostico { get; set; }    // Código CIE-10
        public string? Estado { get; set; }
        public DateTime? FechaHoraAtencion { get; set; }
        public string? EvolucionPaciente { get; set; }
        public string? MotivoNoAsistencia { get; set; }

        public int SalaId { get; set; }
        public bool Realizada { get; set; }
        public List<RecursoUtilizadoDto>? RecursosUtilizados { get; set; }
    }
}
