using FisioTrackWeb.Application.DTOs.Diagnostico;
using FisioTrackWeb.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class DiagnosticoFixture
    {
        public static DiagnosticoDto CreateDiagnosticoDto(
            int id = 1,
            int pacienteId = 1)
        {
            return new DiagnosticoDto
            {
                Id = id,
                PacienteId = pacienteId,
                PacienteNombre = "Juan Pérez",
                CitaId = 1,
                Tipo = Domain.Entities.TipoDiagnostico.Presuntivo,
                DescripcionPresuntiva = "Dolor lumbar",
                EstaActivo = true,
                FechaRegistro = DateTime.Now
            };
        }

        public static CreateDiagnosticoDto CreateCreateDiagnosticoDto(
            int pacienteId = 1)
        {
            return new CreateDiagnosticoDto
            {
                PacienteId = pacienteId,
                CitaId = 1,
                DescripcionPresuntiva = "Dolor lumbar",
                Observaciones = "Paciente refiere dolor hace 2 semanas"
            };
        }

        public static ConfirmarDiagnosticoDto CreateConfirmarDiagnosticoDto(
            int diagnosticoId = 1)
        {
            return new ConfirmarDiagnosticoDto
            {
                DiagnosticoId = diagnosticoId,
                DescripcionConfirmada = "Lumbalgia crónica",
                CodigoCIE10 = "M54.5"
            };
        }

        public static IEnumerable<DiagnosticoDto> CreateMultipleDiagnosticosDto()
        {
            return new List<DiagnosticoDto>
            {
                new DiagnosticoDto { Id = 1, PacienteId = 1, CitaId = 1, Tipo = Domain.Entities.TipoDiagnostico.Presuntivo, DescripcionPresuntiva = "Dolor lumbar", EstaActivo = true, FechaRegistro = DateTime.Now },
                new DiagnosticoDto { Id = 2, PacienteId = 1, CitaId = 2, Tipo = Domain.Entities.TipoDiagnostico.Confirmado, DescripcionPresuntiva = "Dolor lumbar", DescripcionConfirmada = "Lumbalgia", EstaActivo = true, FechaRegistro = DateTime.Now.AddDays(-5) }
            };
        }
    }
}
