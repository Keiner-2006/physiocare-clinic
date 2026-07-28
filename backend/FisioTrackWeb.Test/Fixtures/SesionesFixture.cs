using FisioTrackWeb.Application.DTOs.Sesiones;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture con datos de prueba para el módulo de Sesiones
    /// </summary>
    public static class SesionesFixture
    {
        public static SesionDto CreateSesionDto()
        {
            return new SesionDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                NotasSesion = "Sesión de evaluación inicial",
                ProgresoRealizado = "Paciente presenta buena movilidad",
                Recomendaciones = "Realizar ejercicios de estiramiento",
                FechaHora = DateTime.Now.AddHours(1),
                FechaHoraReal = null,
                CodigoProcedimiento = "T901",
                CodigoDiagnostico = "M540",
                Estado = "Pendiente",
                FechaHoraAtencion = null,
                EvolucionPaciente = null,
                MotivoNoAsistencia = null,
                SalaId = 1,
                Realizada = false
            };
        }

        public static CreateSesionDto CreateCreateSesionDto()
        {
            return new CreateSesionDto
            {
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                SalaId = 1,
                Fecha = DateTime.Now.AddDays(1),
                NotasSesion = "Sesión de evaluación inicial",
                CodigoProcedimiento = "T901",
                CodigoDiagnostico = "M540"
            };
        }

        public static UpdateSesionDto CreateUpdateSesionDto()
        {
            return new UpdateSesionDto
            {
                Id = 1,
                NotasSesion = "Sesión completada",
                ProgresoRealizado = "Mejora significativa en la movilidad",
                Recomendaciones = "Continuar con ejercicios en casa",
                EvolucionPaciente = "Evolución favorable",
                CodigoProcedimiento = "T901",
                CodigoDiagnostico = "M540"
            };
        }

        public static FinalizarSesionDto CreateFinalizarSesionDto()
        {
            return new FinalizarSesionDto
            {
                SesionId = 1,
                NotasSesion = "Sesión completada exitosamente",
                ProgresoRealizado = "El paciente mostró buena respuesta al tratamiento",
                Recomendaciones = "Aplicar hielo después de los ejercicios",
                EvolucionPaciente = "Evolución favorable",
                Realizada = true,
                CodigoProcedimiento = "T901",
                CodigoDiagnostico = "M540",
                RecursosUtilizados = new List<CreateRecursoUtilizadoDto>
                {
                    new CreateRecursoUtilizadoDto { RecursoTerapiaId = 1, CantidadUtilizada = 1 }
                }
            };
        }

        public static IEnumerable<SesionDto> CreateMultipleSesionDto()
        {
            return new List<SesionDto>
            {
                new SesionDto
                {
                    Id = 1,
                    CitaId = 1,
                    PlanTratamientoId = 1,
                    FisioterapeutaId = 1,
                    Estado = "Pendiente",
                    FechaHora = DateTime.Now.AddDays(1),
                    SalaId = 1,
                    Realizada = false
                },
                new SesionDto
                {
                    Id = 2,
                    CitaId = 2,
                    PlanTratamientoId = 1,
                    FisioterapeutaId = 1,
                    Estado = "Completada",
                    FechaHora = DateTime.Now,
                    FechaHoraReal = DateTime.Now,
                    SalaId = 1,
                    Realizada = true
                }
            };
        }

        public static SesionDto CreateSesionCompletedDto()
        {
            return new SesionDto
            {
                Id = 1,
                CitaId = 1,
                PlanTratamientoId = 1,
                FisioterapeutaId = 1,
                NotasSesion = "Sesión completada",
                ProgresoRealizado = "Buena evolución",
                Recomendaciones = "Continuar tratamiento",
                FechaHora = DateTime.Now.AddHours(1),
                FechaHoraReal = DateTime.Now,
                CodigoProcedimiento = "T901",
                CodigoDiagnostico = "M540",
                Estado = "Completada",
                FechaHoraAtencion = DateTime.Now,
                EvolucionPaciente = "Evolución favorable",
                SalaId = 1,
                Realizada = true
            };
        }
    }
}
