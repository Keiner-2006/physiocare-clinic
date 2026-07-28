using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Domain.Entities;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class RecursoTerapiaFixture
    {
        public static RecursoTerapia CreateValidRecursoTerapia()
        {
            return new RecursoTerapia
            {
                Id = 1,
                Nombre = "Camilla de Masaje",
                Descripcion = "Camilla portátil para masajes",
                CantidadDisponible = 5,
                CantidadTotal = 5,
                Tipo = 3, // CAMILLA
                imageUrl = "http://example.com/camilla.jpg"
            };
        }

        public static CreateRecursoTerapiaDto CreateValidCreateRecursoTerapiaDto()
        {
            return new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Camilla de Masaje",
                Descripcion = "Camilla portátil para masajes",
                CantidadTotal = 5,
                Tipo = "CAMILLA",
                ImageUrl = "http://example.com/camilla.jpg"
            };
        }

        public static RecursoTerapiaDto CreateValidRecursoTerapiaDto()
        {
            return new RecursoTerapiaDto
            {
                Id = 1,
                NombreRecurso = "Camilla de Masaje",
                Descripcion = "Camilla portátil para masajes",
                StockActual = 5,
                CantidadDisponible = 5,
                CantidadTotal = 5,
                Tipo = "CAMILLA",
                ImageUrl = "http://example.com/camilla.jpg"
            };
        }

        public static List<RecursoTerapia> CreateValidRecursosRestauradosList()
        {
            return new List<RecursoTerapia>
            {
                CreateValidRecursoTerapia(),
                new RecursoTerapia
                {
                    Id = 2,
                    Nombre = "Bandas Elásticas",
                    Descripcion = "Set de bandas de resistencia",
                    CantidadDisponible = 10,
                    CantidadTotal = 15,
                    Tipo = 2, // EQUIPO
                    imageUrl = "http://example.com/bandas.jpg"
                }
            };
        }
    }
}
