using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class TiposTerapiaFixture
    {
        public static TipoTerapiaDto CreateTipoTerapiaDto()
        {
            return new TipoTerapiaDto
            {
                Id = 1,
                NombreTerapia = "Terapia Física",
                Descripcion = "Tratamiento de rehabilitación física",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Gel ultrasonido, electrodos",
                CostoBase = 50000m
            };
        }

        public static CreateTipoTerapiaDto CreateCreateTipoTerapiaDto()
        {
            return new CreateTipoTerapiaDto
            {
                NombreTerapia = "Terapia Física",
                Descripcion = "Tratamiento de rehabilitación física",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Gel ultrasonido, electrodos"
            };
        }

        public static IEnumerable<TipoTerapiaDto> CreateMultipleTipoTerapiaDto()
        {
            return new List<TipoTerapiaDto>
            {
                new TipoTerapiaDto { Id = 1, NombreTerapia = "Terapia Física", CostoBase = 50000m },
                new TipoTerapiaDto { Id = 2, NombreTerapia = "Masoterapia", CostoBase = 40000m }
            };
        }
    }
}
