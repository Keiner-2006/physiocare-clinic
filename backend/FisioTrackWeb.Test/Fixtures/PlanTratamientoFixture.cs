using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class PlanTratamientoFixture
    {
        public static PlanTratamiento CreateValidPlanTratamiento()
        {
            return new PlanTratamiento
            {
                Id = 1,
                PacienteId = 1,
                TiposTerapiaId = 1,
                EstadoPlanTratamientoId = 1, // Ej: Activo
                FisioterapeutaResponsableId = 1,
                PermiteOtrosProfesionales = false,
                EsCasoComplejo = false,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = new DateTime(2026, 01, 01),
                FechaProyeccionFin = new DateTime(2026, 02, 05),
                ValorTotal = 500000m,
                SaldoPendiente = 500000m,
                EstadoPago = EstadoPago.Pendiente
            };
        }

        public static CreatePlanTratamientoDto CreateValidCreatePlanTratamientoDto()
        {
            return new CreatePlanTratamientoDto
            {
                PacienteId = 1,
                TiposTerapiaId = 1,
                PermiteOtrosProfesionales = false,
                EsCasoComplejo = false,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = new DateTime(2026, 01, 01),
                FechaProyeccionFin = new DateTime(2026, 02, 05)
            };
        }

        public static PlanTratamientoDto CreateValidPlanTratamientoDto()
        {
            return new PlanTratamientoDto
            {
                Id = 1,
                PacienteId = 1,
                TiposTerapiaId = 1,
                EstadoPlanTratamientoId = 1,
                FisioterapeutaResponsableId = 1,
                NombreFisioterapeutaResponsable = "Juan Perez",
                PermiteOtrosProfesionales = false,
                EsCasoComplejo = false,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = new DateTime(2026, 01, 01),
                FechaProyeccionFin = new DateTime(2026, 02, 05),
                ValorTotal = 500000m,
                SaldoPendiente = 500000m,
                EstadoPago = "Pendiente"
            };
        }

        public static List<PlanTratamiento> CreateValidPlanTratamientoList()
        {
            return new List<PlanTratamiento>
            {
                CreateValidPlanTratamiento(),
                new PlanTratamiento
                {
                    Id = 2,
                    PacienteId = 2,
                    TiposTerapiaId = 2,
                    EstadoPlanTratamientoId = 2, // Ej: Finalizado
                    FisioterapeutaResponsableId = 2,
                    PermiteOtrosProfesionales = true,
                    EsCasoComplejo = true,
                    SesionesProgramadas = 20,
                    FrecuenciaSemanal = 3,
                    FechaInicio = new DateTime(2026, 02, 01),
                    FechaProyeccionFin = new DateTime(2026, 03, 15),
                    ValorTotal = 1000000m,
                    SaldoPendiente = 0m,
                    EstadoPago = EstadoPago.Pagado
                }
            };
        }
        
        public static TiposTerapia CreateValidTipoTerapia()
        {
            return new TiposTerapia
            {
                Id = 1,
                NombreTerapia = "Terapia Física General",
                Descripcion = "Rehabilitación base",
                Duracion_Estandar = TimeSpan.FromMinutes(45),
                Materiales_Fijos = "Camilla, bandas",
                CostoBase = 50000m
            };
        }
    }
}
