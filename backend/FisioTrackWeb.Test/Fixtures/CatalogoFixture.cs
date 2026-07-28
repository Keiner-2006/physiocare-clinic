using FisioTrackWeb.Application.DTOs.Catalogos;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class CatalogoFixture
    {
        public static CatalogoDto CreateCatalogoDto(int id = 1, string nombre = "Masculino")
        {
            return new CatalogoDto
            {
                Id = id,
                Nombre = nombre
            };
        }

        public static IEnumerable<CatalogoDto> CreateMultipleCatalogosDto()
        {
            return new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Masculino" },
                new CatalogoDto { Id = 2, Nombre = "Femenino" },
                new CatalogoDto { Id = 3, Nombre = "Otro" }
            };
        }
    }
}
