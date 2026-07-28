using FisioTrackWeb.Application.DTOs.Recepcionistas;
using System;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    /// <summary>
    /// Fixture con datos de prueba para el módulo de Recepcionistas
    /// </summary>
    public static class RecepcionistasFixture
    {
        public static RecepcionistaDto CreateRecepcionistaDto()
        {
            return new RecepcionistaDto
            {
                Id = 1,
                Numero_Documento = "1234567890",
                Primer_Nombre = "Maria",
                Segundo_Nombre = "Eugenia",
                Primer_Apellido = "Garcia",
                Segundo_Apellido = "Lopez",
                Telefono = "3001234567",
                CorreoElectronico = "maria.garcia@fisiotrack.com",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Direccion = "Calle 123 # 45-67",
                Genero = new Application.DTOs.Catalogos.CatalogoDto { Id = 1, Nombre = "Femenino" }
            };
        }

        public static CreateRecepcionistaDto CreateCreateRecepcionistaDto()
        {
            return new CreateRecepcionistaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "1234567890",
                Primer_Nombre = "Maria",
                Segundo_Nombre = "Eugenia",
                Primer_Apellido = "Garcia",
                Segundo_Apellido = "Lopez",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "maria.garcia@fisiotrack.com",
                ContactoEmergencia = "Juan Garcia - 3101234567",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Direccion = "Calle 123 # 45-67",
                GeneroId = 1,
                RolId = 4
            };
        }

        public static UpdateRecepcionistaDto CreateUpdateRecepcionistaDto()
        {
            return new UpdateRecepcionistaDto
            {
                Id = 1,
                TipoDocumentoId = 1,
                Numero_Documento = "1234567890",
                Primer_Nombre = "Maria",
                Segundo_Nombre = "Eugenia",
                Primer_Apellido = "Garcia",
                Segundo_Apellido = "Perez", // Cambiado
                Telefono = "3009876543", // Cambiado
                EstadoCivilId = 2,
                TipoDeSangreId = 1,
                CorreoElectronico = "maria.perez@fisiotrack.com", // Cambiado
                ContactoEmergencia = "Carlos Garcia - 3201234567",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Direccion = "Carrera 45 # 67-89", // Cambiado
                GeneroId = 1,
                RolId = 4
            };
        }

        public static IEnumerable<RecepcionistaDto> CreateMultipleRecepcionistaDto()
        {
            return new List<RecepcionistaDto>
            {
                new RecepcionistaDto
                {
                    Id = 1,
                    Numero_Documento = "1234567890",
                    Primer_Nombre = "Maria",
                    Primer_Apellido = "Garcia",
                    Telefono = "3001234567",
                    CorreoElectronico = "maria.garcia@fisiotrack.com"
                },
                new RecepcionistaDto
                {
                    Id = 2,
                    Numero_Documento = "0987654321",
                    Primer_Nombre = "Laura",
                    Primer_Apellido = "Rodriguez",
                    Telefono = "3012345678",
                    CorreoElectronico = "laura.rodriguez@fisiotrack.com"
                }
            };
        }
    }
}
