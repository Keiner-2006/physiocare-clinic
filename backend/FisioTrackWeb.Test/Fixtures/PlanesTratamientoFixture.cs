using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture con datos de prueba para el módulo de PlanesTratamiento
    /// </summary>
    public static class PlanesTratamientoFixture
    {
        public static PlanTratamientoDto CreatePlanTratamientoDto()
        {
            return new PlanTratamientoDto
            {
                Id = 1,
                PacienteId = 1,
                TiposTerapiaId = 1,
                EstadoPlanTratamientoId = 1,
                FisioterapeutaResponsableId = 1,
                NombreFisioterapeutaResponsable = "Dr. Juan Pérez",
                PermiteOtrosProfesionales = true,
                EsCasoComplejo = false,
                SesionesAntesReevaluacion = 10,
                SesionesProgramadas = 20,
                FrecuenciaSemanal = 3,
                FechaInicio = DateTime.Now.AddDays(-10),
                FechaProyeccionFin = DateTime.Now.AddDays(50),
                FechaFinalizacion = null,
                FechaRealCierre = null,
                SesionesRealizadas = 5,
                ProximaReevaluacion = DateTime.Now.AddDays(20),
                RequiereReevaluacion = true,
                ValorTotal = 1000000m,
                SaldoPendiente = 750000m,
                EstadoPago = "Parcial"
            };
        }

        public static CreatePlanTratamientoDto CreateCreatePlanTratamientoDto()
        {
            return new CreatePlanTratamientoDto
            {
                PacienteId = 1,
                TiposTerapiaId = 1,
                PermiteOtrosProfesionales = true,
                EsCasoComplejo = false,
                SesionesAntesReevaluacion = 10,
                SesionesProgramadas = 20,
                FrecuenciaSemanal = 3,
                FechaInicio = DateTime.Now,
                FechaProyeccionFin = DateTime.Now.AddDays(60)
            };
        }

        public static UpdatePlanTratamientoDto CreateUpdatePlanTratamientoDto()
        {
            return new UpdatePlanTratamientoDto
            {
                Id = 1,
                PermiteOtrosProfesionales = false,
                EsCasoComplejo = true,
                SesionesAntesReevaluacion = 5
            };
        }

        public static UpdatePlanTratamientoDto CreateCerrarPlanDto()
        {
            return new UpdatePlanTratamientoDto
            {
                Id = 1,
                FechaRealCierre = DateTime.Now,
                NotasCierre = "Tratamiento completado exitosamente"
            };
        }

        public static IEnumerable<PlanTratamientoDto> CreateMultiplePlanTratamientoDto()
        {
            return new List<PlanTratamientoDto>
            {
                new PlanTratamientoDto
                {
                    Id = 1,
                    PacienteId = 1,
                    TiposTerapiaId = 1,
                    EstadoPlanTratamientoId = 1,
                    SesionesProgramadas = 20,
                    SesionesRealizadas = 5,
                    ValorTotal = 1000000m,
                    EstadoPago = "Parcial"
                },
                new PlanTratamientoDto
                {
                    Id = 2,
                    PacienteId = 1,
                    TiposTerapiaId = 2,
                    EstadoPlanTratamientoId = 2,
                    SesionesProgramadas = 15,
                    SesionesRealizadas = 15,
                    ValorTotal = 750000m,
                    EstadoPago = "Pagado"
                }
            };
        }

        public static PlanTratamientoDto CreatePlanParaReevaluacionDto()
        {
            return new PlanTratamientoDto
            {
                Id = 1,
                PacienteId = 1,
                TiposTerapiaId = 1,
                EstadoPlanTratamientoId = 1,
                SesionesProgramadas = 20,
                SesionesRealizadas = 10,
                ProximaReevaluacion = DateTime.Now,
                RequiereReevaluacion = true,
                ValorTotal = 1000000m,
                EstadoPago = "Pagado"
            };
        }
    }
}
