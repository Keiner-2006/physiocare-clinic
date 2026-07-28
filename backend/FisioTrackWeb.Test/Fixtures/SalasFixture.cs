using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class SalasFixture
    {
        public static object CreateSalaDto()
        {
            return new { Id = 1, Nombre = "Sala 1", Capacidad = 2, Disponible = true };
        }

        public static object CreateCreateSalaDto()
        {
            return new { Nombre = "Sala 1", Capacidad = 2 };
        }

        public static IEnumerable<object> CreateMultipleSalaDto()
        {
            return new List<object>
            {
                new { Id = 1, Nombre = "Sala 1", Capacidad = 2, Disponible = true },
                new { Id = 2, Nombre = "Sala 2", Capacidad = 1, Disponible = true }
            };
        }
    }
}
