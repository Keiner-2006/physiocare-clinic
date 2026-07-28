using FisioTrackWeb.Application.DTOs.Recursos;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture con datos de prueba para el módulo de Recursos
    /// </summary>
    public static class RecursosFixture
    {
        public static RecursoTerapiaDto CreateRecursoTerapiaDto()
        {
            return new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Camilla Hidraúlica",
                Descripcion = "Camilla para tratamientos de fisioterapia con ajuste hidráulico",
                StockActual = 5,
                Tipo = "CAMILLA",
                CantidadDisponible = 5,
                CantidadTotal = 5,
                ImageUrl = "/images/recursos/camilla.jpg"
            };
        }

        public static CreateRecursoTerapiaDto CreateCreateRecursoTerapiaDto()
        {
            return new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Camilla Hidraúlica",
                Descripcion = "Camilla para tratamientos de fisioterapia con ajuste hidráulico",
                CantidadTotal = 5,
                Tipo = "CAMILLA",
                ImageUrl = "/images/recursos/camilla.jpg"
            };
        }

        public static IEnumerable<RecursoTerapiaDto> CreateMultipleRecursoTerapiaDto()
        {
            return new List<RecursoTerapiaDto>
            {
                new RecursoTerapiaDto
                {
                    Id = 1,
                    NombreRecurso = "Camilla Hidraúlica",
                    Descripcion = "Camilla con ajuste hidráulico",
                    StockActual = 5,
                    Tipo = "CAMILLA"
                },
                new RecursoTerapiaDto
                {
                    Id = 2,
                    NombreRecurso = "Electroestimulador",
                    Descripcion = "Equipo de electroterapia",
                    StockActual = 3,
                    Tipo = "EQUIPO"
                },
                new RecursoTerapiaDto
                {
                    Id = 3,
                    NombreRecurso = "Gel Ultrasonido",
                    Descripcion = "Gel conductor para ultrasonido",
                    StockActual = 10,
                    Tipo = "CONSUMIBLE"
                }
            };
        }

        public static IEnumerable<RecursoTerapiaDto> CreateRecursosByType(string tipo)
        {
            var allRecursos = CreateMultipleRecursoTerapiaDto();
            return allRecursos;
        }
    }
}
