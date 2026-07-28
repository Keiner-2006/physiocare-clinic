using FisioTrackWeb.Application.DTOs.Sesiones;
using System;
using System.Collections.Generic;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class SesionDtosTests
    {
        [Fact]
        public void SesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new SesionDto
            {
                Id = 1,
                CitaId = 2,
                PlanTratamientoId = 3,
                FisioterapeutaId = 4,
                NotasSesion = "Sesión de evaluación inicial",
                ProgresoRealizado = "Mejoría en movilidad",
                Recomendaciones = "Ejercicios en casa",
                FechaHora = new DateTime(2026, 03, 01, 10, 0, 0),
                FechaHoraReal = new DateTime(2026, 03, 01, 10, 5, 0),
                CodigoProcedimiento = "93.11",
                CodigoDiagnostico = "M54.5",
                Estado = "Completada",
                FechaHoraAtencion = new DateTime(2026, 03, 01, 10, 5, 0),
                EvolucionPaciente = "Buena evolución",
                MotivoNoAsistencia = null,
                SalaId = 1,
                Realizada = true
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal(2, dto.CitaId);
            Assert.Equal(3, dto.PlanTratamientoId);
            Assert.Equal(4, dto.FisioterapeutaId);
            Assert.Equal("Sesión de evaluación inicial", dto.NotasSesion);
            Assert.Equal("Mejoría en movilidad", dto.ProgresoRealizado);
            Assert.Equal("Ejercicios en casa", dto.Recomendaciones);
            Assert.Equal("93.11", dto.CodigoProcedimiento);
            Assert.Equal("M54.5", dto.CodigoDiagnostico);
            Assert.Equal("Completada", dto.Estado);
            Assert.Equal("Buena evolución", dto.EvolucionPaciente);
            Assert.Null(dto.MotivoNoAsistencia);
            Assert.Equal(1, dto.SalaId);
            Assert.True(dto.Realizada);
        }

        [Fact]
        public void CreateSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateSesionDto
            {
                CitaId = 2,
                PlanTratamientoId = 3,
                FisioterapeutaId = 4,
                SalaId = 1,
                Fecha = new DateTime(2026, 03, 01),
                NotasSesion = "Primera sesión",
                CodigoProcedimiento = "93.11",
                CodigoDiagnostico = "M54.5"
            };

            // Assert
            Assert.Equal(2, dto.CitaId);
            Assert.Equal(3, dto.PlanTratamientoId);
            Assert.Equal(4, dto.FisioterapeutaId);
            Assert.Equal(1, dto.SalaId);
            Assert.Equal(new DateTime(2026, 03, 01), dto.Fecha);
            Assert.Equal("Primera sesión", dto.NotasSesion);
            Assert.Equal("93.11", dto.CodigoProcedimiento);
        }

        [Fact]
        public void UpdateSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new UpdateSesionDto
            {
                Id = 1,
                NotasSesion = "Notas actualizadas",
                ProgresoRealizado = "Mejoría notable",
                Recomendaciones = "Continuar tratamiento",
                EvolucionPaciente = "Positiva",
                CodigoProcedimiento = "93.12",
                CodigoDiagnostico = "M54.6",
                MotivoNoAsistencia = null
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("Notas actualizadas", dto.NotasSesion);
            Assert.Equal("Mejoría notable", dto.ProgresoRealizado);
            Assert.Equal("Continuar tratamiento", dto.Recomendaciones);
            Assert.Equal("Positiva", dto.EvolucionPaciente);
        }

        [Fact]
        public void FinalizarSesionDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new FinalizarSesionDto
            {
                SesionId = 1,
                NotasSesion = "Sesión completada con éxito",
                ProgresoRealizado = "Mejoría en rango de movimiento",
                Recomendaciones = "Aplicar hielo en casa",
                EvolucionPaciente = "Positiva",
                Realizada = true,
                CodigoProcedimiento = "93.11",
                CodigoDiagnostico = "M54.5",
                RecursosUtilizados = new List<CreateRecursoUtilizadoDto>
                {
                    new CreateRecursoUtilizadoDto { RecursoTerapiaId = 1, CantidadUtilizada = 2 },
                    new CreateRecursoUtilizadoDto { RecursoTerapiaId = 3, CantidadUtilizada = 1 }
                }
            };

            // Assert
            Assert.Equal(1, dto.SesionId);
            Assert.True(dto.Realizada);
            Assert.NotNull(dto.RecursosUtilizados);
            Assert.Equal(2, dto.RecursosUtilizados.Count);
            Assert.Equal(1, dto.RecursosUtilizados[0].RecursoTerapiaId);
            Assert.Equal(2, dto.RecursosUtilizados[0].CantidadUtilizada);
        }
    }
}
