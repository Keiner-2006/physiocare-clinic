using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    /// <summary>
    /// Tests para los DTOs del módulo de Sesiones
    /// </summary>
    public class SesionesDtoTests
    {
        [Fact]
        public void SesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = SesionesFixture.CreateSesionDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal(1, dto.CitaId);
            Assert.Equal(1, dto.PlanTratamientoId);
            Assert.Equal(1, dto.FisioterapeutaId);
            Assert.Equal("Sesión de evaluación inicial", dto.NotasSesion);
            Assert.Equal("Paciente presenta buena movilidad", dto.ProgresoRealizado);
            Assert.Equal("Realizar ejercicios de estiramiento", dto.Recomendaciones);
            Assert.Equal("T901", dto.CodigoProcedimiento);
            Assert.Equal("M540", dto.CodigoDiagnostico);
            Assert.Equal("Pendiente", dto.Estado);
            Assert.Equal(1, dto.SalaId);
            Assert.False(dto.Realizada);
        }

        [Fact]
        public void CreateSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = SesionesFixture.CreateCreateSesionDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.CitaId);
            Assert.Equal(1, dto.PlanTratamientoId);
            Assert.Equal(1, dto.FisioterapeutaId);
            Assert.Equal(1, dto.SalaId);
            Assert.Equal("Sesión de evaluación inicial", dto.NotasSesion);
            Assert.Equal("T901", dto.CodigoProcedimiento);
            Assert.Equal("M540", dto.CodigoDiagnostico);
        }

        [Fact]
        public void UpdateSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = SesionesFixture.CreateUpdateSesionDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Sesión completada", dto.NotasSesion);
            Assert.Equal("Mejora significativa en la movilidad", dto.ProgresoRealizado);
            Assert.Equal("Continuar con ejercicios en casa", dto.Recomendaciones);
            Assert.Equal("Evolución favorable", dto.EvolucionPaciente);
        }

        [Fact]
        public void FinalizarSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = SesionesFixture.CreateFinalizarSesionDto();

            // Assert
            Assert.NotNull(dto);
            Assert.Equal(1, dto.SesionId);
            Assert.True(dto.Realizada);
            Assert.NotNull(dto.RecursosUtilizados);
            Assert.Equal(1, dto.RecursosUtilizados.Count);
        }

        [Fact]
        public void MultipleSesiones_CreatedSuccessfully()
        {
            // Arrange & Act
            var dtos = SesionesFixture.CreateMultipleSesionDto();

            // Assert
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void SesionDto_Estado_CanBeNull()
        {
            // Arrange & Act
            var dto = new SesionDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                FechaHora = DateTime.Now,
                SalaId = 1
            };

            // Assert
            Assert.Null(dto.Estado);
            Assert.Null(dto.CodigoProcedimiento);
            Assert.Null(dto.CodigoDiagnostico);
        }

        [Fact]
        public void SesionDto_FechaHoraReal_IsSetAfterCompletion()
        {
            // Arrange
            var dto = SesionesFixture.CreateSesionCompletedDto();

            // Assert
            Assert.True(dto.Realizada);
            Assert.NotNull(dto.FechaHoraReal);
            Assert.Equal("Completada", dto.Estado);
        }

        [Fact]
        public void SesionDto_MotivoNoAsistencia_IsSetWhenNoAttendance()
        {
            // Arrange & Act
            var dto = new SesionDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                FechaHora = DateTime.Now,
                SalaId = 1,
                Realizada = false,
                MotivoNoAsistencia = "Paciente enfermo"
            };

            // Assert
            Assert.False(dto.Realizada);
            Assert.Equal("Paciente enfermo", dto.MotivoNoAsistencia);
        }
    }
}
