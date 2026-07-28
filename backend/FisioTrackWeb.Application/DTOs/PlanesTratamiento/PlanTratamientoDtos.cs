using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Application.DTOs.PlanesTratamiento
{
    public class PlanTratamientoDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public int TiposTerapiaId { get; set; }
        public int EstadoPlanTratamientoId { get; set; }
        
        // Nuevos campos del fisioterapeuta responsable
        public int FisioterapeutaResponsableId { get; set; }
        public string? NombreFisioterapeutaResponsable { get; set; }
        
        // Nuevos campos de gestión del plan
        public bool PermiteOtrosProfesionales { get; set; }
        public bool EsCasoComplejo { get; set; }
        public int? SesionesAntesReevaluacion { get; set; }
        
        public int SesionesProgramadas { get; set; }
        public int FrecuenciaSemanal { get; set; }
        
        public DateTime FechaInicio { get; set; }
        public DateTime FechaProyeccionFin { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        
        // Nuevos campos de seguimiento y cierre
        public DateTime? FechaRealCierre { get; set; }
        public int SesionesRealizadas { get; set; }
        public DateTime? ProximaReevaluacion { get; set; }
        public bool RequiereReevaluacion { get; set; }
        
        public decimal ValorTotal { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string EstadoPago { get; set; }
    }

    public class CreatePlanTratamientoDto
    {
        public int PacienteId { get; set; }
        public int TiposTerapiaId { get; set; }
        
        // Nuevos campos de gestión del plan
        public bool PermiteOtrosProfesionales { get; set; }
        public bool EsCasoComplejo { get; set; }
        public int? SesionesAntesReevaluacion { get; set; }
        
        public int SesionesProgramadas { get; set; }
        public int FrecuenciaSemanal { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaProyeccionFin { get; set; }
    }

    public class UpdatePlanTratamientoDto
    {
        public int Id { get; set; }
        
        // Nuevos campos de gestión del plan (nullable para permiten actualización parcial)
        public bool? PermiteOtrosProfesionales { get; set; }
        public bool? EsCasoComplejo { get; set; }
        public int? SesionesAntesReevaluacion { get; set; }
        
        // Campos de cierre del plan
        public DateTime? FechaRealCierre { get; set; }
        public string? NotasCierre { get; set; }
    }
}
