using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de PlanesTratamiento
    /// </summary>
    public class PlanesTratamientoDtoTests
    {
        [Fact]
        public void PlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreatePlanTratamientoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.TiposTerapiaId);
            Assert.Equal(1, dto.FisioterapeutaResponsableId);
            Assert.Equal("Dr. Juan Pérez", dto.NombreFisioterapeutaResponsable);
            Assert.True(dto.PermiteOtrosProfesionales);
            Assert.False(dto.EsCasoComplejo);
            Assert.Equal(10, dto.SesionesAntesReevaluacion);
            Assert.Equal(20, dto.SesionesProgramadas);
            Assert.Equal(3, dto.FrecuenciaSemanal);
            Assert.Equal(5, dto.SesionesRealizadas);
            Assert.True(dto.RequiereReevaluacion);
            Assert.Equal(1000000m, dto.ValorTotal);
            Assert.Equal(750000m, dto.SaldoPendiente);
            Assert.Equal("Parcial", dto.EstadoPago);
        }

        [Fact]
        public void CreatePlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreateCreatePlanTratamientoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.PacienteId);
            Assert.Equal(1, dto.TiposTerapiaId);
            Assert.True(dto.PermiteOtrosProfesionales);
            Assert.False(dto.EsCasoComplejo);
            Assert.Equal(10, dto.SesionesAntesReevaluacion);
            Assert.Equal(20, dto.SesionesProgramadas);
            Assert.Equal(3, dto.FrecuenciaSemanal);
        }

        [Fact]
        public void UpdatePlanTratamientoDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreateUpdatePlanTratamientoDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.False(dto.PermiteOtrosProfesionales);
            Assert.True(dto.EsCasoComplejo);
            Assert.Equal(5, dto.SesionesAntesReevaluacion);
        }

        [Fact]
        public void CerrarPlanDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreateCerrarPlanDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.NotNull(dto.FechaRealCierre);
            Assert.Equal("Tratamiento completado exitosamente", dto.NotasCierre);
        }

        [Fact]
        public void MultiplePlanesTratamiento_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = PlanesTratamientoFixture.CreateMultiplePlanTratamientoDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void PlanTratamientoDto_FechaInicio_IsBeforeFechaProyeccionFin()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreatePlanTratamientoDto();

            // Assert
            Assert.True(dto.FechaInicio < dto.FechaProyeccionFin);
        }

        [Fact]
        public void PlanTratamientoDto_SesionesRealizadas_CannotExceedSesionesProgramadas()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreatePlanTratamientoDto();

            // Assert
            Assert.True(dto.SesionesRealizadas <= dto.SesionesProgramadas);
        }

        [Fact]
        public void PlanTratamientoDto_SaldoPendiente_CannotExceedValorTotal()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreatePlanTratamientoDto();

            // Assert
            Assert.True(dto.SaldoPendiente <= dto.ValorTotal);
        }

        [Fact]
        public void PlanParaReevaluacionDto_RequiereReevaluacion_IsTrue()
        {
            // Arrange
            var dto = PlanesTratamientoFixture.CreatePlanParaReevaluacionDto();

            // Assert
            Assert.True(dto.RequiereReevaluacion);
            Assert.NotNull(dto.ProximaReevaluacion);
        }
    }
}
