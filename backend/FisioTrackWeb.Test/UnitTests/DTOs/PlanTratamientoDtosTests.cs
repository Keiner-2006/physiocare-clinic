using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using System;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class PlanTratamientoDtosTests
    {
        [Fact]
        public void PlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new PlanTratamientoDto
            {
                Id = 1,
                PacienteId = 2,
                TiposTerapiaId = 3,
                EstadoPlanTratamientoId = 1,
                FisioterapeutaResponsableId = 4,
                NombreFisioterapeutaResponsable = "Juan Perez",
                PermiteOtrosProfesionales = true,
                EsCasoComplejo = true,
                SesionesAntesReevaluacion = 5,
                SesionesProgramadas = 10,
                FrecuenciaSemanal = 2,
                FechaInicio = new DateTime(2026, 01, 01),
                FechaProyeccionFin = new DateTime(2026, 02, 01),
                FechaFinalizacion = null,
                FechaRealCierre = null,
                SesionesRealizadas = 3,
                ProximaReevaluacion = new DateTime(2026, 01, 15),
                RequiereReevaluacion = false,
                ValorTotal = 500000m,
                SaldoPendiente = 250000m,
                EstadoPago = "Parcial"
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal(2, dto.PacienteId);
            Assert.Equal("Juan Perez", dto.NombreFisioterapeutaResponsable);
            Assert.True(dto.PermiteOtrosProfesionales);
            Assert.True(dto.EsCasoComplejo);
            Assert.Equal(10, dto.SesionesProgramadas);
            Assert.Equal(2, dto.FrecuenciaSemanal);
            Assert.Equal(500000m, dto.ValorTotal);
            Assert.Equal("Parcial", dto.EstadoPago);
        }

        [Fact]
        public void CreatePlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreatePlanTratamientoDto
            {
                PacienteId = 2,
                TiposTerapiaId = 3,
                PermiteOtrosProfesionales = true,
                EsCasoComplejo = false,
                SesionesAntesReevaluacion = null,
                SesionesProgramadas = 12,
                FrecuenciaSemanal = 3,
                FechaInicio = new DateTime(2026, 03, 01),
                FechaProyeccionFin = new DateTime(2026, 04, 01)
            };

            // Assert
            Assert.Equal(2, dto.PacienteId);
            Assert.Equal(3, dto.TiposTerapiaId);
            Assert.True(dto.PermiteOtrosProfesionales);
            Assert.False(dto.EsCasoComplejo);
            Assert.Null(dto.SesionesAntesReevaluacion);
            Assert.Equal(12, dto.SesionesProgramadas);
            Assert.Equal(3, dto.FrecuenciaSemanal);
        }

        [Fact]
        public void UpdatePlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new UpdatePlanTratamientoDto
            {
                Id = 1,
                PermiteOtrosProfesionales = false,
                EsCasoComplejo = true,
                SesionesAntesReevaluacion = 4,
                FechaRealCierre = new DateTime(2026, 05, 01),
                NotasCierre = "Paciente dado de alta"
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.False(dto.PermiteOtrosProfesionales);
            Assert.True(dto.EsCasoComplejo);
            Assert.Equal(4, dto.SesionesAntesReevaluacion);
            Assert.Equal(new DateTime(2026, 05, 01), dto.FechaRealCierre);
            Assert.Equal("Paciente dado de alta", dto.NotasCierre);
        }
    }
}
