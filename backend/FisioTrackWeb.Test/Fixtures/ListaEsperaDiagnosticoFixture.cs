using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class ListaEsperaDiagnosticoFixture
    {
        public static ListaEsperaDiagnosticoDto CreateListaEsperaDiagnosticoDto(
            long id = 1,
            int pacienteId = 1)
        {
            return new ListaEsperaDiagnosticoDto
            {
                Id = id,
                PacienteId = pacienteId,
                FechaRegistro = DateTime.Now,
                Prioridad = 1,
                Estado = "Pendiente",
                Notas = "Paciente requiere evaluación"
            };
        }

        public static CreateListaEsperaDiagnosticoDto CreateCreateListaEsperaDiagnosticoDto(
            int pacienteId = 1)
        {
            return new CreateListaEsperaDiagnosticoDto
            {
                PacienteId = pacienteId,
                Prioridad = 1,
                Notas = "Paciente requiere evaluación urgente"
            };
        }

        public static AsignarFisioterapeutaDto CreateAsignarFisioterapeutaDto(
            int fisioterapeutaId = 1)
        {
            return new AsignarFisioterapeutaDto
            {
                FisioterapeutaId = fisioterapeutaId
            };
        }

        public static IEnumerable<ListaEsperaDiagnosticoDto> CreateMultipleListaEsperaDiagnosticoDto()
        {
            return new List<ListaEsperaDiagnosticoDto>
            {
                new ListaEsperaDiagnosticoDto { Id = 1, PacienteId = 1, FechaRegistro = DateTime.Now, Prioridad = 1, Estado = "Pendiente" },
                new ListaEsperaDiagnosticoDto { Id = 2, PacienteId = 2, FechaRegistro = DateTime.Now.AddDays(-1), Prioridad = 2, Estado = "Asignado", FisioterapeutaAsignadoId = 1 }
            };
        }
    }
}
